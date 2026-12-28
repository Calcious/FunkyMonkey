using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Drop one in a scene and every combat effect works. Turns GameEvents into effects, shake, hitstop and
    /// flashes. It reads gameplay state but never changes it. Missing art or a missing camera is skipped.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    public class PresentationRoot : MonoBehaviour
    {
        [Header("Found automatically when empty")]
        public ArenaCamera arenaCamera;

        [Header("Shake (trauma 0..1)")]
        public float lightHitShake = 0.16f;
        public float heavyHitShake = 0.5f;
        public float playerHurtShake = 0.4f;
        public float guardShake = 0.12f;
        public float slamShake = 0.6f;
        public float actChangeShake = 0.75f;
        public float killShake = 1f;
        public float gateRumble = 0.35f, gateRumbleSeconds = 1.2f;

        [Header("Other feel")]
        public float dodgeTrailSeconds = 0.28f;
        public float evadeEffectGap = 0.3f;
        public float killHitstop = 0.12f;

        private const float SettingsInterval = 0.5f, BurstInterval = 0.28f;
        private const int DefeatBursts = 4;

        private SpriteFx fx;
        private TelegraphFx telegraphs;

        private GameObject player;
        private PlayerController playerController;
        private PlayerVitals playerVitals;
        private FighterFlash playerFlash;

        private GameObject boss;
        private BossController bossController;
        private BossHazardPool hazardPool;
        private FighterFlash bossFlash;
        private Action<BossHazard> onHazardSpawned;

        private int swing;
        private int lastFlasks = -1;
        private float sinceEvade = 1f;
        private float untilSettings;
        private int burstsLeft;
        private float untilBurst;
        private Vector2 burstCenter;

        // ---------------------------------------------------------------- wiring

        private void Awake()
        {
            fx = Child<SpriteFx>("Effects");
            telegraphs = Child<TelegraphFx>("Telegraphs");
            telegraphs.Bind(fx);
            onHazardSpawned = OnHazardSpawned;
        }

        private T Child<T>(string label) where T : Component
        {
            var existing = GetComponentInChildren<T>();
            if (existing != null) return existing;
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }

        private void OnEnable()
        {
            GameEvents.HitResolved += OnHitResolved;
            GameEvents.PlayerAttackStarted += OnPlayerAttackStarted;
            GameEvents.AttackActive += OnAttackActive;
            GameEvents.MoveTechUsed += OnMoveTechUsed;
            GameEvents.PlayerJumped += OnPlayerJumped;
            GameEvents.PlayerLanded += OnPlayerLanded;
            GameEvents.Footstep += OnFootstep;
            GameEvents.FlasksChanged += OnFlasksChanged;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.BossTelegraph += OnBossTelegraph;
            GameEvents.BossPhaseChanged += OnBossPhaseChanged;
            GameEvents.BossDied += OnBossDied;
            GameEvents.EncounterStateChanged += OnEncounterStateChanged;
            PresentationSettings.Refresh();
            HookHazards();
        }

        private void OnDisable()
        {
            GameEvents.HitResolved -= OnHitResolved;
            GameEvents.PlayerAttackStarted -= OnPlayerAttackStarted;
            GameEvents.AttackActive -= OnAttackActive;
            GameEvents.MoveTechUsed -= OnMoveTechUsed;
            GameEvents.PlayerJumped -= OnPlayerJumped;
            GameEvents.PlayerLanded -= OnPlayerLanded;
            GameEvents.Footstep -= OnFootstep;
            GameEvents.FlasksChanged -= OnFlasksChanged;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.BossTelegraph -= OnBossTelegraph;
            GameEvents.BossPhaseChanged -= OnBossPhaseChanged;
            GameEvents.BossDied -= OnBossDied;
            GameEvents.EncounterStateChanged -= OnEncounterStateChanged;
            UnhookHazards();
            burstsLeft = 0;
            telegraphs.CancelAll();
            fx.StopAll();
        }

        private void Start() => FindFighters();

        private void FindFighters()
        {
            if (arenaCamera == null && Camera.main != null) arenaCamera = Camera.main.GetComponent<ArenaCamera>();
            if (player == null)
            {
                var found = FindFirstObjectByType<PlayerController>();
                if (found != null) SetPlayer(found.gameObject);
            }
            if (boss == null)
            {
                var found = FindFirstObjectByType<BossController>();
                if (found != null) SetBoss(found.gameObject);
            }
            if (arenaCamera == null) return;
            if (arenaCamera.target == null && player != null) arenaCamera.target = player.transform;
            if (boss != null) arenaCamera.boss = boss.transform;
        }

        /// <summary>Optional. Events and Start find the fighters on their own.</summary>
        public void SetPlayer(GameObject fighter)
        {
            if (fighter == null || fighter == player) return;
            player = fighter;
            playerController = fighter.GetComponent<PlayerController>();
            playerVitals = fighter.GetComponent<PlayerVitals>();
            playerFlash = FighterFlash.For(fighter, playerController != null ? playerController.spriteRenderer : null);
            if (arenaCamera != null) arenaCamera.target = fighter.transform;
        }

        /// <summary>Optional. Events and Start find the fighters on their own.</summary>
        public void SetBoss(GameObject fighter)
        {
            if (fighter == null || fighter == boss) return;
            UnhookHazards();
            boss = fighter;
            bossController = fighter.GetComponent<BossController>();
            bossFlash = FighterFlash.For(fighter, bossController != null ? bossController.spriteRenderer : null);
            if (arenaCamera != null) arenaCamera.boss = fighter.transform;
            HookHazards();
        }

        private void HookHazards()
        {
            if (hazardPool != null || bossController == null || bossController.hazards == null) return;
            hazardPool = bossController.hazards;
            hazardPool.Spawned += onHazardSpawned;
        }

        private void UnhookHazards()
        {
            if (hazardPool != null) hazardPool.Spawned -= onHazardSpawned;
            hazardPool = null;
        }

        // ---------------------------------------------------------------- frame

        private void Update()
        {
            float real = Time.unscaledDeltaTime;
            sinceEvade += real;
            untilSettings -= real;
            if (untilSettings <= 0f)
            {
                untilSettings = SettingsInterval;
                PresentationSettings.Refresh();
            }

            if (playerFlash != null && playerVitals != null)
            {
                playerFlash.Evading = playerVitals.IsAlive && playerVitals.IsEvading;
                playerFlash.Protected = playerVitals.IsAlive && playerVitals.IsInvulnerable;
            }

            if (burstsLeft <= 0) return;
            untilBurst -= Time.deltaTime;
            if (untilBurst > 0f) return;
            untilBurst = BurstInterval;
            int n = DefeatBursts - burstsLeft--;
            // Fixed pattern: body, shoulder, hip, then a last one at the center.
            Vector2 shift = n == 1 ? new Vector2(-0.8f, 0.7f) : n == 2 ? new Vector2(0.9f, -0.5f) : Vector2.zero;
            fx.Play(n == 0 || n == DefeatBursts - 1 ? Vfx.DeathBurst : Vfx.HitHeavy, burstCenter + shift);
            Shake(0.3f);
        }

        // ---------------------------------------------------------------- combat

        private void OnHitResolved(DamageInfo hit, HitOutcome outcome, GameObject target)
        {
            bool onPlayer = hit.Team == Team.Boss;
            if (onPlayer) SetPlayer(target); else SetBoss(target);
            float direction = hit.Direction.x < 0f ? -1f : 1f;

            switch (outcome)
            {
                case HitOutcome.Hit:
                case HitOutcome.Killed:
                    bool heavy = hit.Heavy || outcome == HitOutcome.Killed;
                    fx.Play(heavy ? Vfx.HitHeavy : Vfx.HitLight, hit.Point, direction);
                    Shake(onPlayer ? (heavy ? heavyHitShake : playerHurtShake) : heavy ? heavyHitShake : lightHitShake);
                    FighterFlash flash = onPlayer ? playerFlash : bossFlash;
                    if (flash != null) flash.Flash(Palette.Cream);
                    HitstopController.Request(hit.Hitstop);
                    break;
                case HitOutcome.Guarded:
                    fx.Play(Vfx.Guard, hit.Point, -direction); // the guard's face points back at the attacker
                    Shake(guardShake);
                    HitstopController.Request(Mathf.Min(hit.Hitstop, 0.04f));
                    break;
                case HitOutcome.Evaded:
                    // A long swing can report an evade every physics step.
                    if (sinceEvade < evadeEffectGap || target == null) break;
                    sinceEvade = 0f;
                    fx.Play(Vfx.Evade, (Vector2)target.transform.position + new Vector2(0f, 0.9f), -direction);
                    break;
            }
        }

        private void OnPlayerAttackStarted(GameObject attacker, string moveId, ComboSlot slot)
        {
            SetPlayer(attacker);
            swing = 0;
        }

        private void OnAttackActive(GameObject attacker, string attackId, Vector2 center, float facing)
        {
            if (attacker == null) return;
            if (attacker == player || attacker.GetComponent<PlayerController>() != null)
            {
                SetPlayer(attacker);
                Slash(attacker.transform, attackId, center, facing, swing++);
                return;
            }
            SetBoss(attacker);
            telegraphs.AttackActive(attackId);
            BossStrike(attackId, attacker.transform.position, center, facing);
        }

        /// <summary>Arcs hang on Funky's own axis at the height of the hit, so they move with him.</summary>
        private void Slash(Transform attacker, string moveId, Vector2 center, float facing, int hitNumber)
        {
            string effect;
            int startFrame = 1; // the full smear, so hitstop freezes on it
            switch (moveId)
            {
                case MoveIds.QuickDraw: effect = Vfx.SlashQuickDraw; break;
                case MoveIds.Rake: effect = hitNumber % 2 == 0 ? Vfx.SlashRakeA : Vfx.SlashRakeB; break;
                case MoveIds.BananaBoogie: effect = Vfx.SlashBananaBoogie; break;
                case MoveIds.FunkyCyclone:
                    if (hitNumber > 0) return; // one whirl covers all of its hits
                    effect = Vfx.SlashCyclone;
                    break;
                case MoveIds.Execution:
                    effect = Vfx.SlashExecution;
                    startFrame = 0; // the hairline is held by hitstop, then the cut opens
                    break;
                default: return;
            }
            fx.Play(effect, new Vector2(attacker.position.x, center.y), facing, FxOrder.Slash, attacker, startFrame);
        }

        private void BossStrike(string attackId, Vector2 feet, Vector2 center, float facing)
        {
            float floor = bossController != null ? bossController.FloorY : feet.y;
            switch (attackId)
            {
                case "forge_hammer":
                case "apocalypse":
                    var impact = new Vector2(center.x, floor);
                    fx.Play(Vfx.DustSlam, impact, facing, FxOrder.Dust);
                    fx.Play(Vfx.EmberBurst, impact, facing);
                    Shake(attackId == "apocalypse" ? slamShake + 0.25f : slamShake);
                    break;
                case "horn_rush":
                    fx.Play(Vfx.DustDodge, new Vector2(feet.x, floor), facing, FxOrder.Dust);
                    fx.Play(Vfx.DustLand, new Vector2(feet.x, floor), facing, FxOrder.Dust);
                    Shake(0.25f);
                    break;
                case "iron_cleave":
                case "steel_tempest":
                    fx.Play(Vfx.DustLand, new Vector2(feet.x, floor), facing, FxOrder.Dust);
                    Shake(0.15f);
                    break;
            }
        }

        // ---------------------------------------------------------------- player

        private void OnMoveTechUsed(GameObject user, string techId)
        {
            SetPlayer(user);
            if (user == null || techId != MoveTechIds.Dodge) return;
            float facing = playerController != null ? playerController.Facing : 1f;
            fx.Play(Vfx.DustDodge, user.transform.position, facing, FxOrder.Dust);
            if (playerFlash != null) playerFlash.Trail(dodgeTrailSeconds);
        }

        private void OnPlayerJumped(GameObject user) => FootDust(user, Vfx.DustJump);
        private void OnPlayerLanded(GameObject user) => FootDust(user, Vfx.DustLand);
        private void OnFootstep(GameObject user) => FootDust(user, Vfx.DustStep);

        private void FootDust(GameObject user, string effect)
        {
            if (user == null) return;
            SetPlayer(user);
            fx.Play(effect, user.transform.position, playerController != null ? playerController.Facing : 1f, FxOrder.Dust);
        }

        private void OnFlasksChanged(int left, int max)
        {
            bool drank = lastFlasks > left && left >= 0;
            lastFlasks = left;
            if (drank && player != null) fx.Play(Vfx.Heal, player.transform.position, 1f, FxOrder.Spark, player.transform);
        }

        private void OnPlayerDied()
        {
            telegraphs.CancelAll();
            if (player != null) fx.Play(Vfx.DeathBurst, (Vector2)player.transform.position + new Vector2(0f, 0.8f));
            Shake(heavyHitShake);
            HitstopController.Request(killHitstop);
        }

        // ---------------------------------------------------------------- boss and encounter

        private void OnBossTelegraph(GameObject source, string attackId, float seconds)
        {
            SetBoss(source);
            telegraphs.Begin(source, attackId, seconds, player != null ? player.transform : null);
        }

        private void OnHazardSpawned(BossHazard hazard) =>
            telegraphs.HazardSpawned(hazard, bossController != null ? bossController.FloorY : 0f);

        private void OnBossPhaseChanged(string bossId, int act)
        {
            FindFighters();
            telegraphs.CancelAll();
            if (act < 2) return; // act 1 is only the start of the fight
            fx.Play(Vfx.PhaseRing, BossCenter(), 1f, FxOrder.Behind);
            Shake(actChangeShake);
            HitstopController.Request(killHitstop);
            if (arenaCamera != null) arenaCamera.PunchIn();
        }

        private void OnBossDied(string bossId)
        {
            telegraphs.CancelAll();
            burstCenter = BossCenter();
            burstsLeft = DefeatBursts;
            untilBurst = 0.2f;
            fx.Play(Vfx.FinisherFlash, burstCenter, 1f, FxOrder.Behind);
            Shake(killShake);
            HitstopController.Request(killHitstop);
            if (arenaCamera != null) arenaCamera.PunchIn();
        }

        private void OnEncounterStateChanged(string bossId, EncounterState state)
        {
            FindFighters();
            if (state != EncounterState.Fighting && state != EncounterState.PhaseTransition) telegraphs.CancelAll();
            if (arenaCamera == null) return;
            arenaCamera.SetEncounterState(state);
            if (state == EncounterState.GateOpening) arenaCamera.Rumble(gateRumble, gateRumbleSeconds);
        }

        private Vector2 BossCenter()
        {
            if (boss == null) return arenaCamera != null ? (Vector2)arenaCamera.transform.position : Vector2.zero;
            float height = bossController != null && bossController.definition != null ? bossController.definition.bodySize.y : 2.6f;
            return (Vector2)boss.transform.position + new Vector2(0f, height * 0.5f);
        }

        private void Shake(float trauma)
        {
            if (arenaCamera != null) arenaCamera.AddTrauma(trauma);
        }
    }
}

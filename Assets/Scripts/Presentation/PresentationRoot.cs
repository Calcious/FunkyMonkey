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
    public partial class PresentationRoot : MonoBehaviour
    {
        [Header("Found automatically when empty")]
        public ArenaCamera arenaCamera;

        [Header("Shake (trauma 0..1)")]
        [Tooltip("Landing a hit: Opener, Groove, Chorus, Solo, Closer.")] public float[] comboHitShake = { 0.18f, 0.22f, 0.32f, 0.28f, 0.62f };
        public float playerHurtShake = 0.5f, playerHeavyHurtShake = 0.68f;
        public float guardShake = 0.12f, deflectShake = 0.24f;
        public float swingShake = 0.15f;
        [Tooltip("Funky slamming the floor; his eruption shakes a little more.")] public float remixSlamShake = 0.3f;
        public float criticalShake = 0.55f;
        [Tooltip("Scraps thrown by a critical move: its first hit, then each further one.")] public int criticalConfetti = 24, criticalConfettiMore = 8;
        [Tooltip("The attack that spends an Iron Guard charge.")] public float chargedShake = 0.7f;
        [Tooltip("A blow stopped by a parry.")] public float parryShake = 0.45f, parryHitstop = 0.11f;
        [Tooltip("A word knocked back, and reaching him.")] public float wordShake = 0.24f, answerShake = 0.42f;
        public float shieldUpShake = 0.35f, shieldBreakShake = 0.55f;
        public float slamShake = 0.6f;
        public float actChangeShake = 0.75f;
        public float sceneryShake = 0.32f;
        public float killShake = 1f;
        public float gateRumble = 0.35f, gateRumbleSeconds = 1.2f;

        [Header("Hits")]
        [Tooltip("How far a struck picture jumps, by combo step.")] public float[] comboRecoil = { 0.6f, 0.7f, 1f, 0.8f, 1.6f };
        [Tooltip("Zoom on a landed Closer, as a share of the full punch.")] [Range(0f, 1f)] public float closerPunch = 0.45f;
        [Tooltip("One cut across the picture when a Closer lands.")] public bool closerCutLine = true;
        public Color bossAfterFlash = Palette.Ember;
        [Tooltip("Leans to magenta, away from the telegraph red.")] public Color hurtColor = new Color32(0xD4, 0x12, 0x3F, 255);

        [Header("Other feel")]
        public float dodgeTrailSeconds = 0.28f;
        [Tooltip("Attack speed at which Funky starts to leave images behind.")] public float speedTrailFrom = 1.12f;
        public float evadeEffectGap = 0.3f;
        public float killHitstop = 0.12f;

        private const float SettingsInterval = 0.5f, BurstInterval = 0.28f;
        private const float ReadyGlowInterval = 0.4f, ChargeWarning = 0.4f;
        private const int DefeatBursts = 4;

        private SpriteFx fx;
        private TelegraphFx telegraphs;
        private ShieldFx shield;
        private ScreenEdgeFx screenEdge;
        private ConfettiFx confetti;
        private ImageFx images;
        private AuraFx chargeAura, poisonAura, rushPlate, dazedStars, spotlight, disc, listening, underdog, dizzyStars;
        private int showtime;
        private bool showtimeFull;
        private bool phasing;   // waiting for the end of a Phase Shift
        private bool criticalShown, chargeShown;   // for the move in progress
        private readonly FlashBudget flashes = new FlashBudget();

        private GameObject player;
        private PlayerController playerController;
        private PlayerVitals playerVitals;
        private FighterFlash playerFlash;
        private HitReact playerReact;
        private FighterRim playerRim;

        private GameObject boss;
        private BossController bossController;
        private BossHazardPool hazardPool;
        private FighterFlash bossFlash;
        private HitReact bossReact;
        private Action<BossHazard> onHazardSpawned;

        private Vector2 crossAt;          // where the last neon X hangs
        private MoveStyle style;          // of the move Funky is using; null for his own
        private float untilReadyGlow, lastStar = -1f;
        private int swing;
        private ComboSlot comboSlot;
        private int lastFlasks = -1, scurryCharges = -1;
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
            shield = Child<ShieldFx>("Boss Shield");
            screenEdge = Child<ScreenEdgeFx>("Screen Edge");
            confetti = Child<ConfettiFx>("Confetti");
            images = Child<ImageFx>("Images");
            chargeAura = AuraFx.Create(transform, "Charge Aura");
            poisonAura = AuraFx.Create(transform, "Poison Aura");
            rushPlate = AuraFx.Create(transform, "Shoulder Plate");
            dazedStars = AuraFx.Create(transform, "Dazed Stars");
            spotlight = AuraFx.Create(transform, "Showtime");
            disc = AuraFx.Create(transform, "Record");
            listening = AuraFx.Create(transform, "Flow State");
            underdog = AuraFx.Create(transform, "Underdog");
            dizzyStars = AuraFx.Create(transform, "Dizzy Funky");
            CreateOwl();
            CreatePop();
            CreateShow();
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
            GameEvents.PlayerAirJumped += OnPlayerAirJumped;
            GameEvents.SceneryBroken += OnSceneryBroken;
            GameEvents.PlayerLanded += OnPlayerLanded;
            GameEvents.Footstep += OnFootstep;
            GameEvents.PlayerHealthChanged += OnPlayerHealthChanged;
            GameEvents.FlasksChanged += OnFlasksChanged;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.PlayerStaggered += OnPlayerStaggered;
            GameEvents.RemixAttackEnded += OnRemixAttackEnded;
            GameEvents.PlayerRegenerated += OnPlayerRegenerated;
            GameEvents.BossTelegraph += OnBossTelegraph;
            GameEvents.BossDashMarked += OnBossDashMarked;
            GameEvents.BossPhaseChanged += OnBossPhaseChanged;
            GameEvents.BossDied += OnBossDied;
            GameEvents.BossAbsorbed += OnBossAbsorbed;
            GameEvents.BossStaggered += OnBossStaggered;
            GameEvents.BossBlinked += OnBossBlinked;
            GameEvents.ShowtimeChanged += OnShowtimeChanged;
            GameEvents.AttackEchoed += OnAttackEchoed;
            GameEvents.MoveTechStruck += OnMoveTechStruck;
            GameEvents.PadBounced += OnPadBounced;
            GameEvents.WordReturned += OnWordReturned;
            GameEvents.WordAnswered += OnWordAnswered;
            GameEvents.VinylTurned += OnVinylTurned;
            GameEvents.LidBounced += OnLidBounced;
            GameEvents.BossCaught += OnBossCaught;
            GameEvents.PipeWarned += OnPipeWarned;
            GameEvents.FlaskTaken += OnFlaskTaken;
            GameEvents.FlaskDrunk += OnFlaskDrunk;
            GameEvents.EncounterStateChanged += OnEncounterStateChanged;
            HookOffHand();
            HookOwl();
            HookPop();
            HookHitmaker();
            HookMantis();
            HookShow();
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
            GameEvents.PlayerAirJumped -= OnPlayerAirJumped;
            GameEvents.SceneryBroken -= OnSceneryBroken;
            GameEvents.PlayerLanded -= OnPlayerLanded;
            GameEvents.Footstep -= OnFootstep;
            GameEvents.PlayerHealthChanged -= OnPlayerHealthChanged;
            GameEvents.FlasksChanged -= OnFlasksChanged;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.PlayerStaggered -= OnPlayerStaggered;
            GameEvents.RemixAttackEnded -= OnRemixAttackEnded;
            GameEvents.PlayerRegenerated -= OnPlayerRegenerated;
            GameEvents.BossTelegraph -= OnBossTelegraph;
            GameEvents.BossDashMarked -= OnBossDashMarked;
            GameEvents.BossPhaseChanged -= OnBossPhaseChanged;
            GameEvents.BossDied -= OnBossDied;
            GameEvents.BossAbsorbed -= OnBossAbsorbed;
            GameEvents.BossStaggered -= OnBossStaggered;
            GameEvents.BossBlinked -= OnBossBlinked;
            GameEvents.ShowtimeChanged -= OnShowtimeChanged;
            GameEvents.AttackEchoed -= OnAttackEchoed;
            GameEvents.MoveTechStruck -= OnMoveTechStruck;
            GameEvents.PadBounced -= OnPadBounced;
            GameEvents.WordReturned -= OnWordReturned;
            GameEvents.WordAnswered -= OnWordAnswered;
            GameEvents.VinylTurned -= OnVinylTurned;
            GameEvents.LidBounced -= OnLidBounced;
            GameEvents.BossCaught -= OnBossCaught;
            GameEvents.PipeWarned -= OnPipeWarned;
            GameEvents.FlaskTaken -= OnFlaskTaken;
            GameEvents.FlaskDrunk -= OnFlaskDrunk;
            GameEvents.EncounterStateChanged -= OnEncounterStateChanged;
            UnhookOffHand();
            UnhookOwl();
            UnhookPop();
            UnhookHitmaker();
            UnhookMantis();
            UnhookShow();
            UnhookHazards();
            burstsLeft = 0;
            telegraphs.CancelAll();
            shield.Hide();
            screenEdge.Clear();
            confetti.Clear();
            images.Clear();
            chargeAura.Hide();
            poisonAura.Hide();
            rushPlate.Hide();
            dazedStars.Hide();
            spotlight.Hide();
            disc.Hide();
            listening.Hide();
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
            screenEdge.Bind(arenaCamera != null ? arenaCamera.GetComponent<Camera>() : Camera.main);
            if (playerVitals != null) screenEdge.SetHealth(playerVitals.Health, playerVitals.maxHealth);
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
            playerBody = fighter.GetComponent<Rigidbody2D>();
            SpriteRenderer picture = playerController != null ? playerController.spriteRenderer : null;
            playerFlash = FighterFlash.For(fighter, picture);
            playerReact = HitReact.For(picture, fighter);
            playerRim = FighterRim.For(picture);
            KatanaInHand katana = KatanaInHand.For(playerController);
            if (katana != null) katana.Effects = fx;
            if (arenaCamera != null) arenaCamera.target = fighter.transform;
        }

        /// <summary>Optional. Events and Start find the fighters on their own.</summary>
        public void SetBoss(GameObject fighter)
        {
            if (fighter == null || fighter == boss) return;
            UnhookHazards();
            EndEcho();
            boss = fighter;
            bossController = fighter.GetComponent<BossController>();
            SpriteRenderer picture = bossController != null ? bossController.spriteRenderer : null;
            bossFlash = FighterFlash.For(fighter, picture);
            bossReact = HitReact.For(picture, fighter);
            shield.Bind(bossController, bossFlash, fx, flashes, OnShieldChanged);
            if (arenaCamera != null) arenaCamera.boss = fighter.transform;
            HookHazards();
        }

        private void HookHazards()
        {
            if (hazardPool != null || bossController == null || bossController.hazards == null) return;
            hazardPool = bossController.hazards;
            hazardPool.Spawned += onHazardSpawned;
            hazardPool.Launched += OnHazardLaunched;
        }

        private void UnhookHazards()
        {
            if (hazardPool != null) { hazardPool.Spawned -= onHazardSpawned; hazardPool.Launched -= OnHazardLaunched; }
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
                playerFlash.Evading = !showing && playerVitals.IsAlive && playerVitals.IsEvading;
                playerFlash.Protected = !showing && playerVitals.IsAlive && playerVitals.IsInvulnerable;
            }

            ShowMoveBrand();
            TickOffHand();
            TickOwl();
            TickPop();
            TickHitmaker();
            TickShow();
            if (phasing) ShowArrival();
            if (bossController != null && bossController.IsPoisoned) poisonAura.Show(Vfx.RelicPoison, boss.transform, BossCenter() - (Vector2)boss.transform.position, FxOrder.Shield);
            else poisonAura.Hide();

            if (bossController != null && bossController.IsStaggered)
                dazedStars.Show(Vfx.StaggerStars, boss.transform, new Vector2(0f, bossController.definition.bodySize.y + 0.5f), FxOrder.Spark);
            else dazedStars.Hide();
            if (playerController != null && playerController.State == PlayerState.Staggered) dizzyStars.Show(Vfx.StaggerStars, player.transform, new Vector2(0f, 2.3f), FxOrder.Spark);
            else dizzyStars.Hide();
            if (!showing && showtimeFull && player != null && playerVitals != null && playerVitals.IsAlive) spotlight.Show(Vfx.ShowtimeFull, player.transform, Vector2.zero, FxOrder.UnderFunky);
            else spotlight.Hide();
            if (playerController != null && playerController.State == PlayerState.Attacking && playerController.CurrentMoveId == MoveIds.ResonanceSpinRemix && swing > 0)
                disc.Show(Vfx.ResonanceDisc, player.transform, new Vector2(0f, 0.8f), FxOrder.Slash);
            else if (playerController != null && swing > 0 && swing < 5 && playerController.CurrentMoveId == MoveIds.FreestyleRemix)
                disc.Show(Vfx.FreeWindmill, player.transform, new Vector2(0f, 0.7f), FxOrder.Slash);
            else if (playerController != null && swing > 0 && swing < 4 && playerController.CurrentMoveId == MoveIds.FreestyleAirflare)
                disc.Show(Vfx.FreeFlare, player.transform, new Vector2(playerController.Facing * 0.3f, 0.9f), FxOrder.UnderFunky, 1f, playerController.Facing < 0f);
            else if (playerController != null && swing > 0 && swing < 4 && playerController.CurrentMoveId == MoveIds.DumpsterDiveRemix)
                disc.Show(Vfx.DiveWhirl, player.transform, new Vector2(0f, 1.5f), FxOrder.Slash, 1f, playerController.Facing < 0f);
            else disc.Hide();
            // The closer to the edge, the brighter it burns.
            float defiance = playerController != null && playerVitals != null && playerVitals.IsAlive ? playerController.UnderdogBonus : 0f;
            if (!showing && defiance >= 1f) underdog.Show(Vfx.UnderdogAura, player.transform, Vector2.zero, FxOrder.UnderFunky, Mathf.Clamp01(0.3f + defiance * 0.05f));
            else underdog.Hide();
            if (bossController is McBambooBoss panda && panda.IsListening) listening.Show(Vfx.FlowGuard, boss.transform, Vector2.zero, FxOrder.Behind);
            else if (bossController is McBambooBoss spinner && spinner.State == BossState.Attacking && spinner.CurrentAttackId == McBambooBoss.Headspin) listening.Show(Vfx.SpinWake, boss.transform, Vector2.zero, FxOrder.BossSlash, 1f, spinner.Facing < 0f);
            else listening.Hide();

            if (burstsLeft <= 0) return;
            untilBurst -= Time.deltaTime;
            if (untilBurst > 0f) return;
            untilBurst = BurstInterval;
            int n = DefeatBursts - burstsLeft--;
            // Fixed pattern: body, shoulder, hip, then a last one at the center.
            Vector2 shift = n == 1 ? new Vector2(-0.8f, 0.7f) : n == 2 ? new Vector2(0.9f, -0.5f) : Vector2.zero;
            Bright(n == 0 || n == DefeatBursts - 1 ? Vfx.DeathBurst : Vfx.HitHeavy, burstCenter + shift, FxOrder.Spark);
            fx.Play(Vfx.HitRing, burstCenter + shift);
            if (IsMetal) fx.Play(Vfx.ChipsMetal, burstCenter + shift, n % 2 == 0 ? 1f : -1f);
            Shake(0.3f);
        }

        /// <summary>Nobody may miss this one: he is open now.</summary>
        private void OnBossStaggered(GameObject source)
        {
            SetBoss(source);
            telegraphs.CancelAll();
            ClearOwl();
            ClearPop();
            Bright(Vfx.StaggerBreak, BossCenter(), FxOrder.Spark);
            fx.Play(Vfx.HitRing, BossCenter());
            if (bossFlash != null) bossFlash.Flash(Palette.Cream, Palette.Gold, flashes.Allow(Time.unscaledTime));
            Shake(shieldBreakShake);
            HitstopController.Request(killHitstop);
            if (arenaCamera != null) arenaCamera.PunchIn(closerPunch);
        }

        private void OnPlayerStaggered(GameObject user, float seconds)
        {
            SetPlayer(user);
            Bright(Vfx.StaggerBreak, (Vector2)user.transform.position + new Vector2(0f, 1f), FxOrder.Spark);
            Shake(playerHeavyHurtShake);
            HitstopController.Request(0.08f);
        }

        /// <summary>The show is over and the boss takes the blow.</summary>
        private void OnRemixAttackEnded(GameObject user, string remixId)
        {
            SetPlayer(user);
            if (boss == null) return;
            Vector2 middle = BossCenter(), feet = boss.transform.position;
            // The finisher is still burning from the show; these two leave something behind.
            if (remixId == RemixAttacks.DearDiary) BurstDiary(middle, feet);
            else if (remixId == RemixAttacks.CostumeChange) EndCostumeChange(feet);
            Bright(Vfx.FinisherFlash, middle, FxOrder.Behind);
            Shake(killShake);
            if (arenaCamera != null) arenaCamera.PunchIn();
        }

        private void OnBossBlinked(GameObject source, Vector2 from, Vector2 to)
        {
            SetBoss(source);
            fx.Play(Vfx.GlassBurst, from + new Vector2(0f, 1.4f), 1f, FxOrder.Behind);
            fx.Play(Vfx.GlassBurst, to + new Vector2(0f, 1.4f), -1f, FxOrder.Behind);
        }

        private void OnShowtimeChanged(int step, int steps, int percent)
        {
            bool full = steps > 0 && step >= steps;
            if (player != null && step > showtime && !full) fx.Play(Vfx.ShowtimeTick, (Vector2)player.transform.position + new Vector2((step - 3) * 0.35f, 2.3f), 1f, FxOrder.Spark, player.transform);
            if (player != null && step < showtime && steps > 0) fx.Play(Vfx.ShowtimeLost, player.transform.position, 1f, FxOrder.Dust);
            showtime = step;
            showtimeFull = full;
        }

        private void OnAttackEchoed(GameObject user, string moveId, Vector2 center, float facing)
        {
            fx.Play(Vfx.SlashRustEcho, center - new Vector2(facing * 1.1f, 0f), facing, FxOrder.UnderFunky, null, 1);
            fx.Play(Vfx.EchoPuff, center, facing, FxOrder.Dust);
        }

        private void OnMoveTechStruck(GameObject user, Vector2 at, float facing)
        {
            fx.Play(Vfx.LeapSlam, at, facing, FxOrder.UnderFunky, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.LeapSlam));
            fx.Play(Vfx.DustSlam, at, facing, FxOrder.Dust);
            Shake(remixSlamShake * 1.2f);
        }

        private void OnWordReturned(GameObject user, Vector2 at, float facing)
        {
            fx.Play(Vfx.WordReturn, at, facing, FxOrder.Spark, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.WordReturn));
            Shake(wordShake);
            HitstopController.Request(0.05f);
        }

        private void OnWordAnswered(Vector2 at)
        {
            Bright(Vfx.WordBreak, at, FxOrder.Spark);
            fx.Play(Vfx.HitRing, at);
            if (bossFlash != null) bossFlash.Flash(Palette.Cream, Palette.Lime, flashes.Allow(Time.unscaledTime));
            if (bossReact != null && boss != null) bossReact.Hit(at.x < boss.transform.position.x ? 1f : -1f, 1.2f);
            Shake(answerShake);
        }

        private void OnVinylTurned(Vector2 at)
        {
            fx.Play(Vfx.VinylScratch, at, 1f, FxOrder.Dust);
            Shake(0.1f);
        }

        private void OnLidBounced(Vector2 at)
        {
            fx.Play(Vfx.LidClang, at, 1f, FxOrder.Spark);
            Shake(0.1f);
        }

        /// <summary>Dragged out of a bin. The last one empties it over the whole street.</summary>
        private void OnBossCaught(GameObject source, Vector2 at, float share)
        {
            SetBoss(source);
            if (IsOwl) { fx.Play(Vfx.OwlFeathers, BossCenter(), 1f, FxOrder.Spark); return; }   // the bell does the rest
            Bright(Vfx.CaughtBurst, at + new Vector2(0f, 1.6f), FxOrder.Spark);
            fx.Play(Vfx.BinBurst, at, 1f, FxOrder.Dust);
            if (share >= 1f) fx.Play(Vfx.HitRing, BossCenter());
            Shake(share >= 1f ? shieldBreakShake : answerShake);
        }

        /// <summary>The lane hangs at the height he comes through, so a high one can be ducked under.</summary>
        private void OnPipeWarned(GameObject source, bool high, float seconds)
        {
            SetBoss(source);
            if (bossController == null) return;
            bool fromRight = bossController.Position.x > (bossController.MinX + bossController.MaxX) * 0.5f;
            float near = fromRight ? bossController.MaxX : bossController.MinX, far = fromRight ? bossController.MinX : bossController.MaxX, height = bossController.Position.y - bossController.FloorY;
            telegraphs.Dash(bossController, near, far, seconds, height);
            fx.Play(Vfx.TelGlint, new Vector2(near, bossController.Position.y + 0.8f), fromRight ? -1f : 1f, FxOrder.Glint);
        }

        private void OnFlaskTaken(Vector2 thief, bool back)
        {
            lastFlasks += back ? 1 : -1;   // neither a drink nor one he earned
            if (player == null) return;
            var hip = (Vector2)player.transform.position + new Vector2(0f, 1f);
            fx.Play(back ? Vfx.FlaskBack : Vfx.FlaskStolen, hip, thief.x >= hip.x ? 1f : -1f, FxOrder.Spark);
            if (playerFlash != null && back) playerFlash.Flash(Palette.Gold, Palette.Gold, false);
        }

        private void OnFlaskDrunk(GameObject source)
        {
            SetBoss(source);
            fx.Play(Vfx.Heal, source.transform.position, 1f, FxOrder.Spark, source.transform);
            if (bossFlash != null) bossFlash.Flash(Palette.Toxic, Palette.Toxic, false);
        }

        private void OnPadBounced(Vector2 at)
        {
            fx.Play(Vfx.PadBounce, at, 1f, FxOrder.Dust);
            Shake(0.12f);
        }

        /// <summary>The rim lasts exactly as long as the borrowed move, and stays faintly while the next attack is charged.</summary>
        private void ShowMoveBrand()
        {
            if (playerController == null || playerRim == null) return;
            IMoveTech tech = playerController.MoveTech;
            MoveStyle now = playerController.State == PlayerState.Attacking ? MoveStyles.For(playerController.CurrentMoveId)
                : playerController.State == PlayerState.MoveTech ? MoveStyles.For(tech.Id) : null;
            bool charged = tech != null && tech.IsCharged && playerController.State != PlayerState.Dead;
            float left = tech is IronGuardTech guard ? guard.ChargeLeft : tech is ParryTech parry ? parry.ChargeLeft : 0f;
            // The last moments blink: use it or lose it.
            bool blink = charged && left < ChargeWarning && Mathf.FloorToInt(Time.time * 14f) % 2 == 0;
            bool spending = playerController.IsCharged;
            playerRim.Color = spending || charged && !blink ? Palette.Lava : now != null ? now.Rim : Color.clear;
            if (spending || charged) chargeAura.Show(Vfx.IronGuardAura, player.transform, Vector2.zero, FxOrder.UnderFunky, blink ? 0.35f : 1f);
            else chargeAura.Hide();

            if (tech is ShoulderRushTech && tech.IsActive) rushPlate.Show(Vfx.RushArmor, player.transform, new Vector2(playerController.Facing * 0.55f, 0.95f), FxOrder.Spark, 1f, playerController.Facing < 0f);
            else rushPlate.Hide();

            int bolts = tech is ScurryTech scurry ? scurry.ChargesLeft : 0;
            if (bolts > scurryCharges && scurryCharges >= 0) fx.Play(Vfx.ScurryReady, (Vector2)player.transform.position + new Vector2(0f, 0.3f), playerController.Facing, FxOrder.Spark, player.transform);
            scurryCharges = tech is ScurryTech ? bolts : -1;

            untilReadyGlow -= Time.deltaTime;
            if (!charged || playerController.State == PlayerState.MoveTech || untilReadyGlow > 0f) return;
            untilReadyGlow = ReadyGlowInterval;
            fx.Play(Vfx.IronGuardReady, player.transform.position, playerController.Facing, FxOrder.Spark, player.transform);
        }

        private void ShowArrival()
        {
            PhaseShiftTech shift = playerController != null ? playerController.phaseShift : null;
            if (shift != null && shift.IsActive && !shift.Arrived) return;
            phasing = false;
            if (shift != null && player != null) fx.Play(Vfx.PhaseIn, player.transform.position, playerController.Facing, FxOrder.Spark, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.PhaseIn));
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
                    if (onPlayer) PlayerStruck(hit, direction);
                    else if (hit.Thrown) { ThrownStruck(hit, direction); break; }
                    else BossStruck(hit, direction, outcome == HitOutcome.Killed);
                    HitstopController.Request(hit.Hitstop);
                    break;
                case HitOutcome.Guarded:
                    if (hit.Thrown && !onPlayer)
                    {
                        if (shield.Active) shield.Deflect(hit.Point, -direction);
                        else if (!IsGrunge) fx.Play(Vfx.HandHit, hit.Point, -direction, FxOrder.Spark, null, fx.CalmStart(Vfx.HandHit));
                        break;
                    }
                    if (onPlayer)
                    {
                        fx.Play(Vfx.IronGuardHit, (Vector2)player.transform.position + new Vector2(0f, 0.9f), -direction);
                        Shake(guardShake);
                    }
                    else if (shield.Active)
                    {
                        shield.Deflect(hit.Point, -direction);
                        Shake(deflectShake);
                    }
                    else if (!IsGrunge)
                    {
                        fx.Play(Vfx.Guard, hit.Point, -direction); // the guard's face points back at the attacker
                        Shake(guardShake);
                    }
                    HitstopController.Request(Mathf.Min(hit.Hitstop, 0.04f));
                    break;
                case HitOutcome.Parried:
                    if (player == null) break;
                    var blade = (Vector2)player.transform.position + new Vector2(playerController != null ? playerController.Facing * 0.7f : 0f, 1f);
                    Bright(Vfx.ParryBurst, blade, FxOrder.Spark);
                    fx.Play(Vfx.HitSparks, blade, -direction);
                    if (playerFlash != null) playerFlash.Flash(Palette.Cream, Palette.Gold, flashes.Allow(Time.unscaledTime));
                    Shake(parryShake);
                    HitstopController.Request(parryHitstop);
                    if (arenaCamera != null) arenaCamera.PunchIn(closerPunch);
                    break;
                case HitOutcome.Evaded:
                    // A long swing can report an evade every physics step.
                    if (sinceEvade < evadeEffectGap || target == null) break;
                    sinceEvade = 0f;
                    fx.Play(Vfx.Evade, (Vector2)target.transform.position + new Vector2(0f, 0.9f), -direction);
                    break;
            }
        }

        /// <summary>Each combo step adds a layer: sparks, then chips, then a ring, then the cut across the picture.</summary>
        private void BossStruck(in DamageInfo hit, float direction, bool killed)
        {
            // A cut that opens late belongs to its own move, whatever he is doing by then.
            MoveStyle style = MoveStyles.For(hit.AttackId) ?? this.style;
            int step = Mathf.Clamp((int)comboSlot, 0, 4);
            bool closer = hit.Heavy || killed;
            if (closer) step = 4;
            if (hit.Airborne && playerController != null && playerController.HasAirPower) fx.Play(Vfx.RelicAir, player.transform.position, direction, FxOrder.UnderFunky, player.transform);

            bool bright = flashes.Allow(Time.unscaledTime);
            bool faint = MoveIds.IsTrue(hit.AttackId) && !trueImpacts.Allow(Time.time, closer);
            if (faint)
            {
                FaintImpact(hit, direction, step);
                return;
            }
            bool crowded = style != null && !closer && Time.time - lastStar < style.StarGap;
            if (!crowded) lastStar = Time.time;
            string star = crowded ? hit.AttackId == MoveIds.StarSpinRemix ? Vfx.StarSpinHit : Vfx.HitLight : style != null ? style.HitStar : closer ? Vfx.HitHeavy : Vfx.HitLight;
            fx.Play(star, hit.Point, direction, FxOrder.Spark, null, bright ? 0 : fx.CalmStart(star));
            fx.Play(Vfx.HitSparks, hit.Point, direction);
            if (step >= 1 && IsMetal) fx.Play(Vfx.ChipsMetal, hit.Point, direction);
            if (closer || step == (int)ComboSlot.Chorus || hit.Critical) fx.Play(Vfx.HitRing, hit.Point);
            if (hit.Critical) Celebrate(hit.Point, direction);
            if (hit.Charged && !chargeShown)
            {
                chargeShown = true;
                Bright(Vfx.IronGuardRelease, hit.Point, FxOrder.Spark);
                Shake(chargedShake);
                if (arenaCamera != null) arenaCamera.PunchIn(closerPunch);
            }

            if (bossFlash != null) bossFlash.Flash(Palette.Cream, style != null ? style.AfterFlash : IsNeon ? Palette.NeonPink : IsGrunge ? Palette.Rust : IsDub ? Palette.Aqua : IsRap ? Palette.Lime : IsPunk ? Palette.RiotPurple : IsOwl ? OwlColors.Violet : IsPop ? PopColors.Hot : IsMantis ? Palette.Gold : bossAfterFlash, bright);
            if (bossReact != null) bossReact.Hit(direction, Step(comboRecoil, step));
            Shake(Step(comboHitShake, step));
            if (!closer || killed) return; // a kill has its own, larger finish
            if (closerCutLine) fx.Play(Vfx.CutLine, hit.Point, direction, FxOrder.Behind, null, bright ? 0 : fx.CalmStart(Vfx.CutLine));
            if (arenaCamera != null) arenaCamera.PunchIn(closerPunch);
        }

        /// <summary>A further blow of the true style while the last large effect is still there: felt as much, but the boss stays visible.</summary>
        private void FaintImpact(in DamageInfo hit, float direction, int step)
        {
            fx.Play(Vfx.HitLight, hit.Point, direction, FxOrder.Spark, null, fx.CalmStart(Vfx.HitLight), Faint);
            fx.Play(Vfx.HitSparks, hit.Point, direction, FxOrder.Spark, null, 0, Faint);
            if (hit.Critical) confetti.Burst(hit.Point, criticalConfettiMore / 2, direction);
            if (bossReact != null) bossReact.Hit(direction, Step(comboRecoil, step));
            Shake(Step(comboHitShake, step));
        }

        /// <summary>A critical says so without words: a ring rolls out and colored scraps dance down for a second.</summary>
        private void Celebrate(Vector2 at, float direction)
        {
            confetti.Burst(at, criticalShown ? criticalConfettiMore : criticalConfetti, direction);
            if (criticalShown) return;
            criticalShown = true;
            Bright(Vfx.CriticalBurst, at, FxOrder.Spark);
            fx.Play(Vfx.CriticalWave, at, 1f, FxOrder.Behind);
            Shake(criticalShake);
        }

        private void PlayerStruck(in DamageInfo hit, float direction)
        {
            if (player == null) return;
            Vector2 body = (Vector2)player.transform.position + new Vector2(0f, 0.9f);
            bool bright = flashes.Allow(Time.unscaledTime, true);
            if (playerController != null && playerController.ArmorHeld) fx.Play(Vfx.RelicShell, body, direction, FxOrder.Spark, player.transform);
            fx.Play(Vfx.HurtBurst, body, direction, FxOrder.Spark, null, bright ? 0 : fx.CalmStart(Vfx.HurtBurst));
            fx.Play(Vfx.HurtBits, body, direction);
            if (playerFlash != null) playerFlash.Flash(Color.white, hurtColor, bright);
            if (playerReact != null) playerReact.Hit(direction, hit.Heavy ? 1.4f : 1f);
            screenEdge.Pulse(hit.Heavy ? 1f : 0.8f);
            Shake(hit.Heavy ? playerHeavyHurtShake : playerHurtShake);
        }

        private void OnShieldChanged(bool up)
        {
            if (up) { Shake(shieldUpShake); return; }
            Bright(Vfx.GoNow, BossCenter(), FxOrder.Spark);
            Shake(shieldBreakShake);
        }

        /// <summary>Plays a large, bright effect; if too many flashes happened lately it skips the brightest frames.</summary>
        private void Bright(string effect, Vector2 position, int order) =>
            fx.Play(effect, position, 1f, order, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(effect));

        private static float Step(float[] values, int step) => values == null || values.Length == 0 ? 0f : values[Mathf.Min(step, values.Length - 1)];

        private bool IsMetal => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.MetalGoat;

        private bool IsGrunge => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.KurtCrowbain;

        private bool IsDub => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.BassPeacock;

        private bool IsRap => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.McBamboo;

        private bool IsPunk => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.PunkRat;

        private bool IsNeon => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.SynthHawk;

        private void OnPlayerAttackStarted(GameObject attacker, string moveId, ComboSlot slot)
        {
            SetPlayer(attacker);
            swing = 0;
            criticalShown = chargeShown = false;
            comboSlot = slot;
            style = MoveStyles.For(moveId);
            BeginHitmaker(attacker, moveId);
            // The leap starts now, long before the blade comes down.
            if (attacker != null && (moveId == MoveIds.BananaBoogie || moveId == MoveIds.StarSpinRemix || moveId == MoveIds.SupernovaFinaleRemix || moveId == MoveIds.ForgeHammerRemix || moveId == MoveIds.PrismSpiralRemix || moveId == MoveIds.FinalTransmissionRemix || moveId == MoveIds.LastEncoreRemix || moveId == MoveIds.WubWubWaltzRemix || moveId == MoveIds.BarBreakerRemix || moveId == MoveIds.FreestyleAirflare || moveId == MoveIds.DumpsterDiveRemix || moveId == MoveIds.FallingFeatherRemix || moveId == MoveIds.MoonlitLamentRemix || moveId == MoveIds.MidnightWaltzRemix)) FootDust(attacker, Vfx.DustJump);
            if (attacker != null && playerController != null && moveId == MoveIds.BarBreakerRemix)
            {
                fx.Play(Vfx.VaultArc, (Vector2)attacker.transform.position + new Vector2(playerController.Facing * 2.3f, 0f), playerController.Facing, FxOrder.UnderFunky);
                if (playerFlash != null) playerFlash.Trail(0.45f);
            }
            if (attacker != null && playerController != null && moveId == MoveIds.FlowStateRemix)
            {
                fx.Play(Vfx.FlowLean, (Vector2)attacker.transform.position + new Vector2(0f, 0.8f), playerController.Facing, FxOrder.UnderFunky, attacker.transform);
                if (playerFlash != null) playerFlash.Trail(0.26f);
            }
            if (attacker != null) StampMark(attacker.transform, moveId);
            if (moveId == MoveIds.LaserDrawRemix && playerFlash != null) playerFlash.Trail(0.14f);
            else if (moveId == MoveIds.SilentWingRemix && playerFlash != null) playerFlash.Trail(0.26f);
            // Attack speed shows: from the second step on he leaves images of himself, longer ones the faster he gets.
            else if (playerFlash != null && playerController != null && playerController.AttackSpeed >= speedTrailFrom) playerFlash.Trail(0.12f + (playerController.AttackSpeed - 1f) * 0.4f);
        }

        /// <summary>The emblem of whoever this move came from, behind Funky.</summary>
        private void StampMark(Transform fighter, string moveId)
        {
            // Behind his back, below the move name: straight behind him the hat would cover its face.
            float back = playerController != null ? -playerController.Facing : -1f;
            BladeView view = fx.Swing = BladeView.Now;
            if (view == null) fx.Play(MoveStyles.MarkOf(moveId), (Vector2)fighter.position + new Vector2(back * 1.8f, 1.45f), 1f, FxOrder.Behind, fighter);
            // smaller, higher and without its flash in one color, so that the eye stays on the blade
            else fx.Play(MoveStyles.MarkOf(moveId), (Vector2)fighter.position + new Vector2(back * 1.5f, 2.1f), 1f, FxOrder.Behind, fighter, 1, null, 0f, default, 0f, view.MarkScale);
            fx.Swing = null;
        }

        private void OnAttackActive(GameObject attacker, string attackId, Vector2 center, float facing)
        {
            if (attacker == null) return;
            if (attacker == player || attacker.GetComponent<PlayerController>() != null)
            {
                SetPlayer(attacker);
                if (CameLate(attackId)) { OpenLateCut(attackId, center, facing); return; }
                fx.Swing = BladeView.Now;
                Slash(attacker.transform, attackId, center, facing, swing++);
                fx.Swing = null;
                return;
            }
            if (CopyKicks(attacker, center, facing)) return;
            SetBoss(attacker);
            telegraphs.AttackActive(attackId);
            BossStrike(attackId, attacker.transform.position, center, facing);
        }

        /// <summary>Arcs hang on Funky's own axis at the height of the hit, so they move with him.</summary>
        private void Slash(Transform attacker, string moveId, Vector2 center, float facing, int hitNumber)
        {
            if (hitNumber == 0 && moveId != MoveIds.BananaBoogie && moveId != MoveIds.TrueBananaBoogie && moveId != MoveIds.SilentWingRemix && playerController != null && playerController.IsGrounded)
                fx.Play(moveId == MoveIds.FunkyCyclone || moveId == MoveIds.TrueCyclone ? Vfx.DustLand : Vfx.DustKick, attacker.position, facing, FxOrder.Dust);

            if (style != null) { Remix(attacker, moveId, center, facing, hitNumber); return; }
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

        /// <summary>Effects of the moves learned from bosses. Floor effects start at the feet and stay where they broke out.</summary>
        private void Remix(Transform attacker, string moveId, Vector2 center, float facing, int hitNumber)
        {
            if (OwlRemix(attacker, moveId, center, facing, hitNumber)) return;
            if (PopRemix(attacker, moveId, center, facing, hitNumber)) return;
            if (HitmakerRemix(attacker, moveId, center, facing, hitNumber)) return;
            var side = new Vector2(attacker.position.x, center.y);
            Vector2 feet = attacker.position;
            switch (moveId)
            {
                case MoveIds.HornRushRemix:
                    fx.Play(Vfx.RemixHornRush, side, facing, FxOrder.UnderFunky, attacker, 1);
                    fx.Play(Vfx.DustDodge, feet, facing, FxOrder.Dust);
                    break;
                case MoveIds.IronCleaveRemix:
                    fx.Play(hitNumber == 0 ? Vfx.RemixIronCleave : Vfx.RemixIronCleaveEcho, side, facing, FxOrder.Slash, attacker, 1);
                    break;
                case MoveIds.ForgeHammerRemix:
                    if (hitNumber == 0) { fx.Play(Vfx.RemixForgeHammer, side, facing, FxOrder.Slash, attacker, 1); break; }
                    fx.Play(Vfx.RemixForgeShock, feet, facing, FxOrder.UnderFunky);
                    fx.Play(Vfx.DustSlam, feet, facing, FxOrder.Dust);
                    Shake(remixSlamShake);
                    break;
                case MoveIds.SteelTempestRemix:
                    if (hitNumber == 0) fx.Play(Vfx.RemixSteelTempest, side, facing, FxOrder.Slash, attacker);
                    break;
                case MoveIds.ApocalypseRemix:
                    if (hitNumber == 0) { fx.Play(Vfx.RemixStrum, side, facing, FxOrder.Slash, attacker); Shake(remixSlamShake * 0.5f); break; }
                    fx.Play(Vfx.RemixEruption, feet, facing, FxOrder.Slash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.RemixEruption));
                    fx.Play(Vfx.DustSlam, feet + new Vector2(facing * 2f, 0f), facing, FxOrder.Dust);
                    Shake(remixSlamShake * 1.4f);
                    break;
                case MoveIds.LaserDrawRemix:
                    fx.Play(Vfx.SlashLaserDraw, side, facing, FxOrder.UnderFunky);
                    fx.Play(Vfx.DustDodge, feet, facing, FxOrder.Dust);
                    break;
                case MoveIds.NeonCrossRemix:
                    if (hitNumber < 2) { fx.Play(hitNumber == 0 ? Vfx.SlashNeonCross1 : Vfx.SlashNeonCross2, side, facing, FxOrder.Slash); crossAt = side + new Vector2(facing * 1.125f, 0f); break; }
                    fx.Play(Vfx.CrossPop, crossAt, facing, FxOrder.Slash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.CrossPop));
                    Shake(remixSlamShake * 0.6f);
                    break;
                case MoveIds.AfterimageArrayRemix:
                    var copy = new Vector2(feet.x + facing * (0.5f + hitNumber * 0.8f), feet.y);
                    if (playerController != null) images.Show(playerController.spriteRenderer, feet, copy, facing, hitNumber == 1 ? Palette.NeonPink : Palette.NeonCyan, 0.02f);
                    fx.Play(Vfx.SlashAfterimage, new Vector2(copy.x, center.y), facing, FxOrder.Slash);
                    break;
                case MoveIds.PrismSpiralRemix:
                    if (hitNumber == 0) fx.Play(Vfx.PrismSpiral, side, facing, FxOrder.UnderFunky, attacker);
                    if (hitNumber == 3) fx.Play(Vfx.HitRing, side, facing, FxOrder.Dust, attacker);
                    break;
                case MoveIds.RustCutRemix:
                    if (hitNumber == 0) { fx.Play(Vfx.SlashRustCut, side, facing, FxOrder.Slash, attacker, 1); fx.Play(Vfx.DustDodge, feet, facing, FxOrder.Dust); break; }
                    fx.Play(Vfx.SlashRustEcho, side - new Vector2(facing * 0.6f, 0f), facing, FxOrder.UnderFunky, null, 1);
                    if (playerController != null) images.Show(playerController.spriteRenderer, feet, feet - new Vector2(facing * 0.9f, 0f), facing, Palette.Bone, 0.12f);
                    break;
                case MoveIds.FeedbackRemix:
                    fx.Play(hitNumber == 0 ? Vfx.FeedbackRing : Vfx.FeedbackRingBig, side, facing, FxOrder.UnderFunky, attacker);
                    Shake(remixSlamShake * (hitNumber == 0 ? 0.4f : 0.9f));
                    break;
                case MoveIds.BrokenChordRemix:
                    fx.Play(Vfx.ChordSlab, new Vector2(center.x, feet.y), facing, FxOrder.UnderFunky);
                    fx.Play(Vfx.DustKick, feet, facing, FxOrder.Dust);
                    Shake(remixSlamShake * (hitNumber < 2 ? 0.4f : 1f));
                    break;
                case MoveIds.MeltdownRemix:
                    fx.Play(hitNumber % 3 == 0 ? Vfx.SlashMeltdown1 : hitNumber % 3 == 1 ? Vfx.SlashMeltdown2 : Vfx.SlashMeltdown3, feet + new Vector2(0f, hitNumber % 3 == 2 ? 1.25f : 1.06f), hitNumber % 2 == 0 ? facing : -facing, FxOrder.Slash, attacker, 1);
                    if (hitNumber == 5) Shake(remixSlamShake);
                    break;
                case MoveIds.LastEncoreRemix:
                    var spot = new Vector2(center.x, feet.y);
                    fx.Play(hitNumber == 0 ? Vfx.EncoreSmash : Vfx.EncoreEcho, spot, facing, hitNumber == 0 ? FxOrder.Slash : FxOrder.UnderFunky, null, 1);
                    if (hitNumber == 0) fx.Play(Vfx.DustSlam, spot, facing, FxOrder.Dust);
                    else if (playerController != null) images.Show(playerController.spriteRenderer, feet, new Vector2(center.x - facing, feet.y), facing, Palette.Bone, 0.12f);
                    Shake(remixSlamShake * (hitNumber == 0 ? 1.5f : 0.7f));
                    break;
                case MoveIds.BassDropRemix:
                    fx.Play(hitNumber % 3 == 0 ? Vfx.SlashFan1 : hitNumber % 3 == 1 ? Vfx.SlashFan2 : Vfx.SlashFan3, side, facing, FxOrder.Slash, attacker);
                    // The roll gets louder with every cut.
                    Shake(remixSlamShake * (0.1f + hitNumber * 0.07f));
                    if (hitNumber == 7) fx.Play(Vfx.HitRing, side + new Vector2(facing, 0f), facing, FxOrder.Dust);
                    break;
                case MoveIds.SubwooferSwingRemix:
                    if (hitNumber == 0) { fx.Play(Vfx.SlashSubRise, feet, facing, FxOrder.Slash, null, 1); fx.Play(Vfx.DustJump, feet, facing, FxOrder.Dust); break; }
                    fx.Play(Vfx.SlashSubDive, new Vector2(feet.x, GroundUnder(feet)), facing, FxOrder.Slash, null, 1);
                    fx.Play(Vfx.DustSlam, new Vector2(feet.x, GroundUnder(feet)), facing, FxOrder.Dust);
                    Shake(remixSlamShake);
                    break;
                case MoveIds.WubWubWaltzRemix:
                    fx.Play(Vfx.WubWave, new Vector2(feet.x + facing * 0.3f, center.y), facing, FxOrder.UnderFunky);
                    Shake(remixSlamShake * (hitNumber == 2 ? 0.7f : 0.35f));
                    break;
                case MoveIds.ResonanceSpinRemix:
                    if (playerFlash != null && hitNumber == 0) playerFlash.Trail(0.6f);   // the record itself follows him, see Update
                    break;
                case MoveIds.EarthshakerRemix:
                    var under = new Vector2(feet.x, GroundUnder(feet));
                    fx.Play(Vfx.DropHush, side, facing, FxOrder.Behind);
                    fx.Play(Vfx.Earthshaker, under, facing, FxOrder.UnderFunky, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.Earthshaker));
                    fx.Play(Vfx.DustSlam, under, facing, FxOrder.Dust);
                    fx.Play(Vfx.DustSlam, under, -facing, FxOrder.Dust);
                    Shake(remixSlamShake * 1.8f);
                    break;
                case MoveIds.MicCheckRemix:
                    fx.Play(hitNumber == 0 ? Vfx.MicOut : Vfx.MicBack, new Vector2(attacker.position.x + facing * 0.8f, feet.y + 1.1f), facing, FxOrder.Slash, attacker);
                    if (hitNumber == 1) fx.Play(Vfx.DustDodge, feet, facing, FxOrder.Dust);
                    break;
                case MoveIds.FlowStateRemix:
                    fx.Play(hitNumber == 0 ? Vfx.FlowPalm : Vfx.FlowCut, side + new Vector2(facing * (hitNumber == 0 ? 0.9f : 0.5f), 0f), facing, FxOrder.Slash, attacker);
                    Shake(remixSlamShake * (hitNumber == 0 ? 0.7f : 0.3f));
                    break;
                case MoveIds.BarBreakerRemix:
                    var crack = new Vector2(feet.x + facing * 0.9f, GroundUnder(feet));
                    fx.Play(Vfx.VaultSmash, crack, facing, FxOrder.Slash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.VaultSmash));
                    fx.Play(Vfx.DustSlam, crack, facing, FxOrder.Dust);
                    Shake(remixSlamShake * 1.4f);
                    break;
                case MoveIds.FreestyleRemix:
                    if (hitNumber == 4) { fx.Play(Vfx.FreeFreeze, new Vector2(feet.x, GroundUnder(feet)), facing, FxOrder.UnderFunky); fx.Play(Vfx.DustSlam, feet, facing, FxOrder.Dust); }
                    Shake(remixSlamShake * (hitNumber == 4 ? 0.8f : 0.2f));
                    break;
                case MoveIds.FreestyleToprock:
                    fx.Play(hitNumber % 2 == 0 ? Vfx.FreeSwingA : Vfx.FreeSwingB, side + new Vector2(facing * 0.6f, 0f), facing, FxOrder.Slash, attacker);
                    if (hitNumber == 1) fx.Play(Vfx.FreeSwingB, side - new Vector2(facing * 0.6f, 0f), -facing, FxOrder.Slash, attacker);
                    fx.Play(Vfx.DustKick, feet, facing, FxOrder.Dust);
                    Shake(remixSlamShake * (hitNumber == 2 ? 0.8f : 0.3f));
                    break;
                case MoveIds.FreestyleAirflare:
                    if (hitNumber < 3) { Shake(remixSlamShake * 0.2f); break; }
                    var frozen = new Vector2(feet.x, GroundUnder(feet));
                    fx.Play(Vfx.FreeFreeze, frozen, facing, FxOrder.UnderFunky);
                    fx.Play(Vfx.DustSlam, frozen, facing, FxOrder.Dust);
                    Shake(remixSlamShake * 0.8f);
                    break;
                case MoveIds.FinalVerseRemix:
                    var stage = new Vector2(feet.x, GroundUnder(feet));
                    string boom = hitNumber == 0 ? Vfx.DropBoom1 : hitNumber == 1 ? Vfx.DropBoom2 : Vfx.DropBoom3;
                    fx.Play(boom, stage, facing, FxOrder.UnderFunky, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(boom));
                    fx.Play(Vfx.DustSlam, stage, facing, FxOrder.Dust);
                    Shake(remixSlamShake * (1f + hitNumber * 0.45f));
                    break;
                case MoveIds.CheapShotRemix:
                    if (hitNumber == 0) fx.Play(Vfx.DirtKick, feet + new Vector2(facing * 0.4f, 0.3f), facing, FxOrder.Dust);
                    else fx.Play(Vfx.SneakStab, side + new Vector2(facing * 0.9f, 0f), facing, FxOrder.Slash, attacker);
                    break;
                case MoveIds.GnawRemix:
                    if (hitNumber == 0) fx.Play(Vfx.GnawFlurry, side + new Vector2(facing * 0.9f, 0f), facing, FxOrder.Slash, attacker, 0, null, 0.33f);
                    if (hitNumber % 2 == 0) fx.Play(Vfx.DustStep, feet, facing, FxOrder.Dust);
                    Shake(remixSlamShake * (hitNumber == 5 ? 0.5f : 0.12f));
                    break;
                case MoveIds.DumpsterDiveRemix:
                    if (hitNumber < 3) { Shake(remixSlamShake * 0.2f); break; }
                    var heap = new Vector2(feet.x, GroundUnder(feet));
                    fx.Play(Vfx.DiveCrash, heap, facing, FxOrder.UnderFunky);
                    fx.Play(Vfx.DustSlam, heap, facing, FxOrder.Dust);
                    Shake(remixSlamShake);
                    break;
                case MoveIds.StreetRiotRemix:
                    if (hitNumber < 2)
                    {
                        // The way back is the same dash the other way round.
                        fx.Play(hitNumber == 0 ? Vfx.RiotDashA : Vfx.RiotDashB, side, hitNumber == 0 ? facing : -facing, FxOrder.UnderFunky);
                        fx.Play(Vfx.DustDodge, feet, hitNumber == 0 ? facing : -facing, FxOrder.Dust);
                        if (playerFlash != null) playerFlash.Trail(0.2f);
                    }
                    else fx.Play(hitNumber == 2 ? Vfx.RiotSpin : Vfx.RiotButt, side + new Vector2(hitNumber == 2 ? 0f : facing * 1.1f, 0f), facing, FxOrder.Slash, attacker);
                    Shake(remixSlamShake * (hitNumber == 3 ? 1f : 0.3f));
                    break;
                case MoveIds.AnarchyRemix:
                    var bang = new Vector2(feet.x + facing * 3.5f, GroundUnder(feet));
                    if (hitNumber == 0) { fx.Play(Vfx.HatFuse, feet + new Vector2(facing * 1.3f, 0.95f), facing, FxOrder.Slash, null, 0, null, 0.42f, new Vector2(facing * 5.2f, 0f)); break; }
                    fx.Play(Vfx.HatBlast, bang, facing, FxOrder.UnderFunky, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.HatBlast));
                    fx.Play(Vfx.DustSlam, bang, facing, FxOrder.Dust);
                    Shake(remixSlamShake * 1.9f);
                    break;
                case MoveIds.FinalTransmissionRemix:
                    if (hitNumber == 0) { Shake(remixSlamShake * 0.5f); break; }
                    var tip = feet + new Vector2(facing * 1.22f, 0.91f);
                    fx.Play(Vfx.TransmissionBeam, tip, facing, FxOrder.Slash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.TransmissionBeam));
                    fx.Play(Vfx.BeamMuzzle, tip, facing, FxOrder.Slash + 1);
                    Shake(remixSlamShake * 1.4f);
                    break;
            }
        }

        private static float GroundUnder(Vector2 feet)
        {
            RaycastHit2D hit = Physics2D.Raycast(feet + Vector2.up * 0.3f, Vector2.down, 4f, (1 << 8) | (1 << 11));
            return hit.collider != null ? hit.point.y : feet.y;
        }

        private void BossStrike(string attackId, Vector2 feet, Vector2 center, float facing)
        {
            if (IsOwl && OwlStrike(attackId, feet, center, facing)) return;
            if (IsPop && PopStrike(attackId, feet, center, facing)) return;
            if (IsMantis && MantisStrike(attackId, feet, center, facing)) return;
            float floor = bossController != null ? bossController.FloorY : feet.y;
            // Swings sit behind both fighters: big and heavy, but never over Funky or a warning.
            var ground = new Vector2(feet.x, floor);
            Transform follow = boss != null ? boss.transform : null;
            switch (attackId)
            {
                case "forge_hammer":
                case "stage_dive":
                case "apocalypse":
                    var impact = new Vector2(center.x, floor);
                    bool leap = attackId != "forge_hammer";
                    if (leap) fx.Play(Vfx.HitRing, impact, facing, FxOrder.Dust);
                    else fx.Play(Vfx.AxeHammer, ground, facing, FxOrder.BossSlash, follow, 1);
                    fx.Play(Vfx.DustSlam, impact, facing, FxOrder.Dust);
                    fx.Play(Vfx.EmberBurst, impact, facing);
                    Shake(leap ? slamShake + 0.25f : slamShake);
                    break;
                case "horn_rush":
                    fx.Play(Vfx.RushWake, ground, facing, FxOrder.BossSlash, follow);
                    fx.Play(Vfx.DustDodge, ground, facing, FxOrder.Dust);
                    fx.Play(Vfx.DustLand, ground, facing, FxOrder.Dust);
                    Shake(0.3f);
                    break;
                case "iron_cleave":
                    fx.Play(Vfx.AxeCleave, ground, facing, FxOrder.BossSlash, follow, 1);
                    fx.Play(Vfx.DustKick, ground, facing, FxOrder.Dust);
                    Shake(swingShake + 0.08f);
                    break;
                case "hellgate":
                case MetalGoatBoss.WallOfDeath:
                    fx.Play(Vfx.DustSlam, ground, facing, FxOrder.Dust);
                    fx.Play(Vfx.EmberBurst, ground, facing);
                    Shake(slamShake);
                    break;
                case "spike_riff":
                case "power_chord":
                case "skull_riff":
                case "brimstone":
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    fx.Play(Vfx.HitSparks, center, facing);
                    Shake(swingShake);
                    break;
                case "stampede":
                    fx.Play(Vfx.RushWake, ground, facing, FxOrder.BossSlash, follow);
                    Shake(slamShake);
                    break;
                case "steel_tempest":
                    fx.Play(Vfx.AxeTempest, ground, facing, FxOrder.BossSlash, follow, 1);
                    fx.Play(Vfx.DustLand, ground, facing, FxOrder.Dust);
                    Shake(swingShake);
                    break;

                // Kurt Crowbain
                case "rust_cut":
                    fx.Play(Vfx.DustDodge, ground, facing, FxOrder.Dust);
                    Shake(swingShake + 0.08f);
                    break;
                case "meltdown":
                    fx.Play(Vfx.FeatherBurst, center, facing, FxOrder.Behind);
                    fx.Play(Vfx.DustKick, ground, facing, FxOrder.Dust);
                    Shake(swingShake + 0.1f);
                    break;
                case "feedback":
                    fx.Play(Vfx.FeatherBurst, center, facing, FxOrder.Behind);
                    Shake(slamShake);
                    break;
                case "carrion_drop":
                case "last_encore":
                    var landed = new Vector2(center.x, floor);
                    fx.Play(Vfx.DustSlam, landed, facing, FxOrder.Dust);
                    fx.Play(Vfx.FeatherBurst, landed + new Vector2(0f, 1f), facing, FxOrder.Behind);
                    if (attackId == "last_encore") fx.Play(Vfx.EncoreEcho, landed, facing, FxOrder.BossSlash);
                    Shake(attackId == "last_encore" ? slamShake + 0.3f : slamShake + 0.1f);
                    break;
                case "undertow":
                    fx.Play(Vfx.WaterSplash, ground, facing, FxOrder.Dust);
                    Shake(slamShake);
                    break;
                case "broken_chord":
                case "bleeding_chorus":
                case "falling_beam":
                case "murder":
                case KurtCrowbainBoss.Static:
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    Shake(swingShake);
                    break;

                // Bass Peacock
                case "fan_cut":
                    fx.Play(Vfx.PlumeBurst, center, facing, FxOrder.Behind);
                    fx.Play(Vfx.DustKick, ground, facing, FxOrder.Dust);
                    Shake(swingShake + 0.05f);
                    break;
                case "mirror_match":
                    fx.Play(Vfx.GlassBurst, center, facing, FxOrder.Behind);
                    Shake(swingShake);
                    break;
                case "freeze_frame":
                    if (bossFlash != null) bossFlash.Trail(0.3f);
                    fx.Play(Vfx.DustDodge, ground, facing, FxOrder.Dust);
                    fx.Play(Vfx.PlumeBurst, center, facing, FxOrder.Behind);
                    Shake(slamShake);
                    break;
                case "peacock_drop":
                    var down = new Vector2(center.x, floor);
                    fx.Play(Vfx.DustSlam, down, facing, FxOrder.Dust);
                    fx.Play(Vfx.PlumeBurst, down + new Vector2(0f, 1f), facing, FxOrder.Behind);
                    fx.Play(Vfx.HitRing, down, facing, FxOrder.Dust);
                    Shake(slamShake + 0.15f);
                    break;
                case "the_drop":
                    fx.Play(Vfx.DropHush, center, facing, FxOrder.Behind);
                    fx.Play(Vfx.DustJump, ground, facing, FxOrder.Dust);
                    break;
                case BassPeacockBoss.PlumeHalo:
                    fx.Play(Vfx.PlumeBurst, center, facing, FxOrder.Behind);
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    Shake(swingShake);
                    break;
                case "plume_volley":
                case "bass_line":
                case "wub_display":
                case "glass_rain":
                case "resonance":
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    Shake(swingShake);
                    break;

                // MC Bamboo
                case McBambooBoss.MicCheck:
                    bool sweep = bossController != null && bossController.StateTime > 0.7f;
                    fx.Play(sweep ? Vfx.StaffSweep : Vfx.DustKick, sweep ? feet + new Vector2(facing * 0.6f, 1.2f) : ground, facing, sweep ? FxOrder.BossSlash : FxOrder.Dust, sweep ? follow : null);
                    Shake(sweep ? swingShake + 0.2f : swingShake);
                    break;
                case McBambooBoss.FlowAnswer:
                    fx.Play(Vfx.StaffSweep, feet + new Vector2(0f, 1.3f), facing, FxOrder.BossSlash, follow);
                    fx.Play(Vfx.DustDodge, ground, facing, FxOrder.Dust);
                    Shake(slamShake);
                    break;
                case McBambooBoss.BarBreaker:
                case McBambooBoss.FinalVerse:
                    bool closing = attackId == McBambooBoss.FinalVerse;
                    var where = new Vector2(feet.x + (closing ? facing * 0.6f : 0f), feet.y);
                    fx.Play(Vfx.StaffSlam, where, facing, FxOrder.BossSlash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.StaffSlam));
                    fx.Play(Vfx.DustSlam, where, facing, FxOrder.Dust);
                    Shake(closing ? slamShake + 0.3f : slamShake + 0.1f);
                    break;
                case McBambooBoss.Headspin:
                    fx.Play(Vfx.DustDodge, ground, facing, FxOrder.Dust);
                    if (bossFlash != null) bossFlash.Trail(0.7f);
                    Shake(swingShake + 0.1f);
                    break;
                case McBambooBoss.LastTrain:
                    if (arenaCamera != null) arenaCamera.Rumble(gateRumble, 1.4f);
                    break;
                case McBambooBoss.MicDrop:
                    fx.Play(Vfx.PhaseRing, center, facing, FxOrder.Behind);
                    Shake(swingShake + 0.05f);
                    break;
                case McBambooBoss.TagWall:
                case McBambooBoss.MuralFist:
                case McBambooBoss.Scratch:
                case McBambooBoss.SpitBars:
                case McBambooBoss.DoubleTime:
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    Shake(swingShake);
                    break;

                // Punk Rat
                case PunkRatBoss.CheapShot:
                    if (bossFlash != null) bossFlash.Trail(0.2f);
                    fx.Play(Vfx.RatSlash, feet + new Vector2(facing * 0.6f, 0.8f), facing, FxOrder.BossSlash, follow);
                    fx.Play(Vfx.DustKick, ground, facing, FxOrder.Dust);
                    Shake(swingShake);
                    break;
                case PunkRatBoss.Gnaw:
                    fx.Play(Vfx.RatFlurry, feet + new Vector2(facing * 0.4f, 0.7f), facing, FxOrder.BossSlash, follow);
                    fx.Play(Vfx.DustDodge, ground, facing, FxOrder.Dust);
                    Shake(swingShake * 0.6f);
                    break;
                case PunkRatBoss.StreetRiot:
                    bool butt = bossController != null && bossController.StateTime > 1.4f;
                    if (butt) fx.Play(Vfx.RatSlam, feet + new Vector2(facing, 0f), facing, FxOrder.BossSlash);
                    else
                    {
                        if (bossFlash != null) bossFlash.Trail(0.22f);
                        fx.Play(Vfx.RatSlash, feet + new Vector2(0f, 0.8f), facing, FxOrder.BossSlash, follow);
                        fx.Play(Vfx.DustDodge, ground, facing, FxOrder.Dust);
                    }
                    Shake(butt ? slamShake : swingShake);
                    break;
                case PunkRatBoss.Anarchy when bossController != null && bossController.StateTime < 1.5f:
                    fx.Play(Vfx.RatSlash, feet + new Vector2(facing * 0.8f, 0.9f), facing, FxOrder.BossSlash, follow);
                    fx.Play(Vfx.DustKick, ground, facing, FxOrder.Dust);
                    Shake(swingShake);
                    break;
                case PunkRatBoss.DumpsterDive:
                case PunkRatBoss.SmokeOut:
                case PunkRatBoss.Anarchy:
                    bool last = attackId == PunkRatBoss.Anarchy;
                    fx.Play(Vfx.RatSlam, feet, facing, FxOrder.BossSlash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.RatSlam));
                    fx.Play(Vfx.DustSlam, feet, facing, FxOrder.Dust);
                    if (last) fx.Play(Vfx.HitRing, feet, facing, FxOrder.Dust);
                    Shake(last ? slamShake + 0.3f : slamShake + 0.1f);
                    break;
                case PunkRatBoss.PipeRun:
                    if (bossFlash != null) bossFlash.Trail(0.45f);
                    fx.Play(Vfx.SludgeSplash, feet, facing, FxOrder.Dust);
                    Shake(swingShake + 0.1f);
                    break;
                case PunkRatBoss.LidToss:
                case PunkRatBoss.CherryBomb:
                case PunkRatBoss.AnarchyCrash:
                    fx.Play(Vfx.DustKick, ground, facing, FxOrder.Dust);
                    Shake(swingShake);
                    break;
                case PunkRatBoss.BottleStorm:
                case PunkRatBoss.Billboard:
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    Shake(swingShake);
                    break;

                // Synth Hawk
                case "laser_draw":
                case "afterimage_array":
                case SynthHawkBoss.Hologram:
                    if (bossFlash != null) bossFlash.Trail(0.25f);
                    fx.Play(Vfx.DustDodge, ground, facing, FxOrder.Dust);
                    Shake(swingShake);
                    break;
                case "neon_cross":
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    Shake(swingShake);
                    break;
                case "neon_divebomb":
                    fx.Play(Vfx.NeonBlast, new Vector2(center.x, floor), facing, FxOrder.Dust, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.NeonBlast));
                    Shake(slamShake + 0.2f);
                    break;
                case "skyline_strafe":
                    if (bossFlash != null) bossFlash.Trail(2.4f);
                    fx.Play(Vfx.DustJump, ground, facing, FxOrder.Dust);
                    break;
                case "arpeggio":
                case "neon_grid":
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    break;
                case "prism_spiral":
                case "thunder_chord":
                    fx.Play(Vfx.HitRing, center, facing, FxOrder.Behind);
                    Shake(swingShake);
                    break;
                case "final_transmission":
                    fx.Play(Vfx.BeamMuzzle, center, facing, FxOrder.BossSlash);
                    Shake(slamShake + 0.2f);
                    break;
            }
        }

        // ---------------------------------------------------------------- player

        private void OnMoveTechUsed(GameObject user, string techId)
        {
            SetPlayer(user);
            if (user == null) return;
            if (techId == MoveTechIds.IronGuard)
            {
                style = MoveStyles.For(techId);
                StampMark(user.transform, techId);
                fx.Play(Vfx.IronGuardUp, user.transform.position, playerController != null ? playerController.Facing : 1f, FxOrder.Spark, user.transform);
                FootDust(user, Vfx.DustLand);
                return;
            }
            if (techId == MoveTechIds.PhaseShift)
            {
                style = MoveStyles.For(techId);
                StampMark(user.transform, techId);
                fx.Play(Vfx.PhaseOut, user.transform.position, playerController != null ? playerController.Facing : 1f, FxOrder.Spark);
                phasing = true;
                return;
            }
            if (techId == MoveTechIds.ShoulderRush)
            {
                float way = playerController != null ? playerController.Facing : 1f;
                style = MoveStyles.For(techId);
                StampMark(user.transform, techId);
                fx.Play(Vfx.RushTrail, user.transform.position, way, FxOrder.UnderFunky, user.transform);
                fx.Play(Vfx.DustDodge, user.transform.position, way, FxOrder.Dust);
                Shake(guardShake);
                return;
            }
            if (techId == MoveTechIds.BassLeap)
            {
                style = MoveStyles.For(techId);
                StampMark(user.transform, techId);
                fx.Play(Vfx.LeapTrail, user.transform.position, playerController != null ? playerController.Facing : 1f, FxOrder.UnderFunky);
                fx.Play(Vfx.DustJump, user.transform.position, 1f, FxOrder.Dust);
                if (playerFlash != null) playerFlash.Trail(0.6f);
                Shake(guardShake);
                return;
            }
            if (techId == MoveTechIds.Parry)
            {
                style = MoveStyles.For(techId);
                StampMark(user.transform, techId);
                float way = playerController != null ? playerController.Facing : 1f;
                fx.Play(Vfx.ParryReady, (Vector2)user.transform.position + new Vector2(way * 0.6f, 1f), way, FxOrder.Spark, user.transform);
                return;
            }
            if (techId == MoveTechIds.Scurry)
            {
                style = MoveStyles.For(techId);
                // Three bolts from one press: one emblem for all of them.
                if (playerController == null || !playerController.MoveTechGoesOn) StampMark(user.transform, techId);
                float way = playerController != null ? playerController.Facing : 1f;
                fx.Play(Vfx.ScurryBlur, (Vector2)user.transform.position + new Vector2(0f, 0.4f), way, FxOrder.UnderFunky);
                fx.Play(Vfx.DustDodge, user.transform.position, way, FxOrder.Dust);
                if (playerFlash != null) playerFlash.Trail(0.14f);
                return;
            }
            if (techId == MoveTechIds.ShadowGlide)
            {
                style = MoveStyles.For(techId);
                StampMark(user.transform, techId);
                fx.Play(Vfx.OwlFeathers, (Vector2)user.transform.position + new Vector2(0f, 0.9f), 1f, FxOrder.UnderFunky, null, fx.CalmStart(Vfx.OwlFeathers));
                return;   // the shadow itself follows him, see TickOwl
            }
            if (techId == MoveTechIds.SpotlightStep) { StepIntoTheLight(user); return; }
            if (techId == MoveTechIds.StandStill) { FreezeLikeALeaf(user); return; }
            if (techId != MoveTechIds.Dodge) return;
            float facing = playerController != null ? playerController.Facing : 1f;
            fx.Play(Vfx.DustDodge, user.transform.position, facing, FxOrder.Dust);
            fx.Play(Vfx.DustKick, user.transform.position, facing, FxOrder.Dust);
            if (playerFlash != null) playerFlash.Trail(dodgeTrailSeconds);
        }

        private void OnPlayerJumped(GameObject user)
        {
            FootDust(user, Vfx.DustJump);
            FootDust(user, Vfx.DustKick);
        }

        /// <summary>A ring under the feet: he kicks off the air itself.</summary>
        private void OnPlayerAirJumped(GameObject user)
        {
            if (user == null) return;
            SetPlayer(user);
            fx.Play(Vfx.HitRing, user.transform.position, 1f, FxOrder.Dust);
            fx.Play(Vfx.DustLand, user.transform.position, 1f, FxOrder.Dust);
        }

        private void OnSceneryBroken(Vector2 at)
        {
            if (IsNeon) fx.Play(Vfx.NeonBlast, at, 1f, FxOrder.Dust, null, fx.CalmStart(Vfx.NeonBlast));
            else if (IsDub)
            {
                fx.Play(Vfx.ConfettiPop, at + new Vector2(0f, 1.2f), 1f, FxOrder.Dust);
                fx.Play(Vfx.DustSlam, at, 1f, FxOrder.Dust);
            }
            else if (IsRap)
            {
                fx.Play(Vfx.PaintBurst, at + new Vector2(0f, 1.2f), 1f, FxOrder.Dust, null, fx.CalmStart(Vfx.PaintBurst));
                fx.Play(Vfx.DustSlam, at, 1f, FxOrder.Dust);
            }
            else if (IsPunk)
            {
                fx.Play(Vfx.BinBurst, at, 1f, FxOrder.Dust);
                fx.Play(Vfx.DustSlam, at, 1f, FxOrder.Dust);
            }
            else if (IsOwl)
            {
                fx.Play(Vfx.OwlFeathers, at + new Vector2(0f, 1.2f), 1f, FxOrder.Dust, null, fx.CalmStart(Vfx.OwlFeathers));
                fx.Play(Vfx.DustSlam, at, 1f, FxOrder.Dust);
            }
            else if (IsPop)
            {
                fx.Play(Vfx.PopHoloBreak, at + new Vector2(0f, 1.2f), 1f, FxOrder.Dust, null, fx.CalmStart(Vfx.PopHoloBreak));
                fx.Play(Vfx.DustSlam, at, 1f, FxOrder.Dust);
            }
            else if (IsMantis) fx.Play(Vfx.DustSlam, at, 1f, FxOrder.Dust);
            else if (IsGrunge)
            {
                fx.Play(Vfx.BeamDust, at, 1f, FxOrder.Dust);
                fx.Play(Vfx.DustSlam, at, 1f, FxOrder.Dust);
            }
            else
            {
                fx.Play(Vfx.DustSlam, at, 1f, FxOrder.Dust);
                fx.Play(Vfx.EmberBurst, at, 1f);
            }
            if (!IsNeon && !IsGrunge && !IsDub && !IsRap && !IsOwl && !IsPop && !IsMantis)
            {
                fx.Play(Vfx.ChipsMetal, at, 1f);
                fx.Play(Vfx.ChipsMetal, at, -1f);
            }
            Shake(sceneryShake);
        }

        private void OnPlayerLanded(GameObject user)
        {
            FootDust(user, Vfx.DustLand);
            if (user == null) return;
            fx.Play(Vfx.DustKick, user.transform.position, 1f, FxOrder.Dust);
            fx.Play(Vfx.DustKick, user.transform.position, -1f, FxOrder.Dust);
        }

        private void OnFootstep(GameObject user) => FootDust(user, Vfx.DustStep);

        private void FootDust(GameObject user, string effect)
        {
            if (user == null) return;
            SetPlayer(user);
            fx.Play(effect, user.transform.position, playerController != null ? playerController.Facing : 1f, FxOrder.Dust);
        }

        private void OnPlayerHealthChanged(float current, float max) => screenEdge.SetHealth(current, max);

        private void OnFlasksChanged(int left, int max)
        {
            bool drank = lastFlasks > left && left >= 0, regained = lastFlasks >= 0 && left == lastFlasks + 1 && left < max;
            lastFlasks = left;
            if (regained && player != null)
            {
                fx.Play(Vfx.Heal, player.transform.position, 1f, FxOrder.Spark, player.transform);
                if (playerFlash != null) playerFlash.Flash(Palette.Gold, Palette.Gold, false);
            }
            if (!drank || player == null) return;
            fx.Play(Vfx.Heal, player.transform.position, 1f, FxOrder.Spark, player.transform);
            if (playerFlash != null) playerFlash.Flash(Palette.Gold, Palette.BrightTeal, false);
        }

        private void OnPlayerRegenerated(GameObject user) { if (user != null) fx.Play(Vfx.RelicRegen, user.transform.position, 1f, FxOrder.Dust, user.transform); }

        private void OnPlayerDied()
        {
            telegraphs.CancelAll();
            ClearOwl();
            ClearPop();
            if (player != null) fx.Play(Vfx.DeathBurst, (Vector2)player.transform.position + new Vector2(0f, 0.8f), 1f, FxOrder.Spark, null, fx.CalmStart(Vfx.DeathBurst));
            Shake(playerHeavyHurtShake);
            HitstopController.Request(killHitstop);
        }

        // ---------------------------------------------------------------- boss and encounter

        private void OnHazardLaunched(BossHazard hazard)
        {
            BossHazardKind kind = hazard.Spec.Kind;
            PopHazardLaunched(kind);
            if (kind == BossHazardKind.Crash || kind == BossHazardKind.Billboard) Shake(slamShake + 0.3f);
            else if (kind == BossHazardKind.ArcH) Shake(slamShake * 0.8f);
            else if (kind == BossHazardKind.Ghost || kind == BossHazardKind.Dark) Shake(swingShake);
            else if (kind == BossHazardKind.Blast || kind == BossHazardKind.BinRat || kind == BossHazardKind.BinBomb) Shake(swingShake);
        }

        private void OnBossTelegraph(GameObject source, string attackId, float seconds)
        {
            SetBoss(source);
            if (attackId == PunkRatBoss.LidToss || attackId == PunkRatBoss.Billboard) fx.Play(Vfx.GumPop, BossCenter() + new Vector2(0f, 0.5f), 1f, FxOrder.Spark);
            telegraphs.Begin(source, attackId, seconds, attackId == MainstreamMantisBoss.FinalLanding && IsMantis ? MantisMiddle() : LandingTarget(attackId));
        }

        private void OnBossDashMarked(GameObject source, Vector2 from, Vector2 to, float seconds)
        {
            SetBoss(source);
            if (bossController == null) return;
            telegraphs.Dash(bossController, from.x, to.x, seconds, IsPop || IsMantis ? Mathf.Max(0f, from.y - bossController.FloorY - 0.65f) : 0f);   // she spins low or high
            images.Show(bossController.spriteRenderer, bossController.Position, to, to.x - from.x, IsDub ? Palette.Aqua : IsPunk ? Palette.RiotPurple : IsPop ? PopColors.Hot : IsMantis ? Palette.Gold : seconds % 0.9f < 0.45f ? Palette.NeonCyan : Palette.NeonPink, seconds);
        }

        private void OnHazardSpawned(BossHazard hazard)
        {
            telegraphs.HazardSpawned(hazard, bossController != null ? bossController.FloorY : 0f);
            PopHazardSpawned(hazard);
            BossHazardKind kind = hazard.Spec.Kind;
            if (kind != BossHazardKind.SignalLow && kind != BossHazardKind.SignalHigh || arenaCamera == null) return;
            // It waits off the screen, so its red outline shows at the edge at the height where it will come through.
            var lens = arenaCamera.GetComponent<Camera>();
            float edge = arenaCamera.transform.position.x + (lens != null ? lens.orthographicSize * lens.aspect : 10f) - 1.2f;
            for (int i = 0; i < 2; i++)
                images.Show(hazard.GetComponent<SpriteRenderer>(), hazard.Position, new Vector2(edge - i * 2.2f, hazard.Position.y), 1f, Palette.Danger, hazard.Spec.ArmDelay - i * 0.12f);
            fx.Play(Vfx.TelGlint, new Vector2(edge, hazard.Position.y), 1f, FxOrder.Glint);
        }

        private void OnBossPhaseChanged(string bossId, int act)
        {
            FindFighters();
            telegraphs.CancelAll();
            images.Clear();
            ClearOwl();
            ClearPop();
            if (act < 2) return; // act 1 is only the start of the fight
            fx.Play(Vfx.PhaseRing, BossCenter(), 1f, FxOrder.Behind);
            Shake(actChangeShake);
            HitstopController.Request(killHitstop);
            if (arenaCamera != null) arenaCamera.PunchIn();
        }

        /// <summary>The blow goes in and does not come out: noise runs towards him instead of away.</summary>
        private void OnBossAbsorbed(GameObject source, Vector2 at)
        {
            SetBoss(source);
            if (IsOwl) { fx.Play(Vfx.OwlFeathers, BossCenter(), 1f, FxOrder.Spark, source.transform, fx.CalmStart(Vfx.OwlFeathers)); return; }
            if (IsPop) { fx.Play(Vfx.PopRing, BossCenter(), 1f, FxOrder.Spark, source.transform, fx.CalmStart(Vfx.PopRing)); return; }
            if (IsRap) { Bright(Vfx.FlowCaught, BossCenter(), FxOrder.Spark); Shake(guardShake); return; }
            if (IsMetal)
            {
                // Nothing goes in at all: it rings on him like on plate.
                bool fromLeft = at.x <= source.transform.position.x;
                fx.Play(Vfx.IronHide, at, fromLeft ? 1f : -1f, FxOrder.Spark, null, fx.CalmStart(Vfx.IronHide));
                fx.Play(Vfx.ChipsMetal, at, fromLeft ? -1f : 1f);
                return;
            }
            fx.Play(Vfx.Absorb, BossCenter(), 1f, FxOrder.Spark, source.transform);
        }

        private void OnBossDied(string bossId)
        {
            telegraphs.CancelAll();
            images.Clear();
            ClearOwl();
            ClearPop();
            burstCenter = BossCenter();
            burstsLeft = DefeatBursts;
            untilBurst = 0.2f;
            Bright(Vfx.FinisherFlash, burstCenter, FxOrder.Behind);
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

using UnityEngine;
using FunkyMonkey.UI;
using UnityEngine.SceneManagement;

namespace FunkyMonkey
{
    /// <summary>
    /// Listens to gameplay and asks the AudioDirector for sounds. It never changes game state.
    /// Menus ask through UiSignals.SoundRequested, or call AudioDirector.Play directly.
    /// </summary>
    [RequireComponent(typeof(AudioDirector))]
    public class AudioEventRouter : MonoBehaviour
    {
        private const float BlipSeconds = 0.07f, CharactersPerBlip = 3f;
        private const int MaxBlips = 16;

        private AudioDirector director;
        private BossHazardPool hazards;
        private string bossVoice = "goat";
        private int act = 1;
        private int lastFlasks = -1;
        private string remixPlaying;
        private bool criticalHeard, chargeHeard; // once per move, however many hits it has
        private string blipId;
        private int blipsLeft;
        private float nextBlip;
        private bool uiTypes; // the dialogue box reports its own typing, so our timed blips stand down

        private void Awake() => director = GetComponent<AudioDirector>();

        private void OnEnable()
        {
            GameEvents.HitResolved += OnHit;
            GameEvents.AttackActive += OnAttackActive;
            GameEvents.MoveTechUsed += OnMoveTech;
            GameEvents.PlayerAttackStarted += OnPlayerAttack;
            GameEvents.PlayerJumped += OnJumped;
            GameEvents.PlayerAirJumped += OnAirJumped;
            GameEvents.SceneryBroken += OnSceneryBroken;
            GameEvents.PlayerLanded += OnLanded;
            GameEvents.Footstep += OnFootstep;
            GameEvents.FlasksChanged += OnFlasks;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.BossTelegraph += OnTelegraph;
            GameEvents.BossPhaseChanged += OnPhase;
            GameEvents.BossDied += OnBossDied;
            GameEvents.BossAbsorbed += OnBossAbsorbed;
            GameEvents.BossDashMarked += OnDashMarked;
            GameEvents.BossStaggered += OnStaggered;
            GameEvents.ShowtimeChanged += OnShowtime;
            GameEvents.AttackEchoed += OnEcho;
            GameEvents.MoveTechStruck += OnTechStruck;
            GameEvents.PadBounced += OnPad;
            GameEvents.WordReturned += OnWordReturned;
            GameEvents.VinylTurned += OnVinylTurned;
            GameEvents.SignalWarned += OnSignal;
            GameEvents.EncounterStateChanged += OnEncounter;
            GameEvents.DialogueLine += OnDialogue;
            UiSignals.SoundRequested += OnUiSound;
            UiSignals.MusicRequested += OnMusicRequested;
            UiSignals.GameSaved += OnSaved;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            GameEvents.HitResolved -= OnHit;
            GameEvents.AttackActive -= OnAttackActive;
            GameEvents.MoveTechUsed -= OnMoveTech;
            GameEvents.PlayerAttackStarted -= OnPlayerAttack;
            GameEvents.PlayerJumped -= OnJumped;
            GameEvents.PlayerAirJumped -= OnAirJumped;
            GameEvents.SceneryBroken -= OnSceneryBroken;
            GameEvents.PlayerLanded -= OnLanded;
            GameEvents.Footstep -= OnFootstep;
            GameEvents.FlasksChanged -= OnFlasks;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.BossTelegraph -= OnTelegraph;
            GameEvents.BossPhaseChanged -= OnPhase;
            GameEvents.BossDied -= OnBossDied;
            GameEvents.BossAbsorbed -= OnBossAbsorbed;
            GameEvents.BossDashMarked -= OnDashMarked;
            GameEvents.BossStaggered -= OnStaggered;
            GameEvents.ShowtimeChanged -= OnShowtime;
            GameEvents.AttackEchoed -= OnEcho;
            GameEvents.MoveTechStruck -= OnTechStruck;
            GameEvents.PadBounced -= OnPad;
            GameEvents.WordReturned -= OnWordReturned;
            GameEvents.VinylTurned -= OnVinylTurned;
            GameEvents.SignalWarned -= OnSignal;
            GameEvents.EncounterStateChanged -= OnEncounter;
            GameEvents.DialogueLine -= OnDialogue;
            UiSignals.SoundRequested -= OnUiSound;
            UiSignals.MusicRequested -= OnMusicRequested;
            UiSignals.GameSaved -= OnSaved;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            WatchHazards(null);
        }

        private void Update()
        {
            if (blipsLeft <= 0 || Time.unscaledTime < nextBlip) return;
            blipsLeft--;
            nextBlip = Time.unscaledTime + BlipSeconds;
            director.PlayOneShot(blipId);
        }

        // ---------------------------------------------------------------- scenes and encounter

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Additive) return;
            blipsLeft = 0;
            lastFlasks = -1;
            WatchHazards(null);
            string track = AudioRoutes.SceneMusic(scene.name);
            if (SceneFlow.StartInArena) track = null; // a retry skips the lounge; the duel track starts with the fight
            if (track == null || !director.PlayMusic(track)) director.StopMusic();
            director.PlayAmbience(AudioRoutes.SceneAmbience(scene.name));
        }

        private void OnEncounter(string bossId, EncounterState state)
        {
            bossVoice = AudioRoutes.BossVoice(bossId);
            switch (state)
            {
                case EncounterState.OuterArea:
                    director.PlayMusic(AudioRoutes.LoungeMusic(bossId));
                    break;
                case EncounterState.GateOpening:
                    director.StopMusic(0.8f);
                    director.PlayOneShot(bossId == BossIds.KurtCrowbain ? AudioRoutes.GarageOpen : AudioRoutes.GateOpen);
                    director.PlayOneShot(AudioRoutes.GateSting, 0.15f);
                    break;
                case EncounterState.Intro:
                    act = 1;
                    WatchHazards(FindFirstObjectByType<BossHazardPool>());
                    break;
                case EncounterState.Fighting:
                    if (hazards == null) WatchHazards(FindFirstObjectByType<BossHazardPool>());
                    director.PlayMusic(AudioRoutes.ActMusic(bossId, act), 0.05f);
                    break;
                case EncounterState.Victory:
                    director.StopMusic(0.5f);
                    director.PlayOneShot(AudioRoutes.VictorySting, 0.9f); // after the boss's last roar
                    break;
                case EncounterState.Defeat:
                    director.StopMusic(0.4f);
                    director.PlayOneShot(AudioRoutes.DefeatSting, 0.6f);
                    break;
            }
        }

        private void WatchHazards(BossHazardPool pool)
        {
            if (hazards == pool) return;
            if (!ReferenceEquals(hazards, null)) hazards.Launched -= OnHazardLaunched;
            hazards = pool;
            if (hazards != null) hazards.Launched += OnHazardLaunched;
        }

        // ---------------------------------------------------------------- combat

        private void OnHit(DamageInfo hit, HitOutcome outcome, GameObject target)
        {
            if (outcome == HitOutcome.Parried)
            {
                director.PlayOneShot(AudioRoutes.Remix(MoveTechIds.Parry) + "_hit");
                director.Duck();
                return;
            }
            string id = outcome == HitOutcome.Guarded && hit.Team == Team.Boss ? AudioRoutes.Remix(MoveTechIds.IronGuard) + "_hit" : AudioRoutes.Contact(outcome, hit.Heavy || hit.Critical);
            if (id == null) return;
            director.PlayOneShot(id);
            if (outcome == HitOutcome.Evaded) return;
            if (hit.Critical && !criticalHeard) { criticalHeard = true; director.PlayOneShot(AudioRoutes.Critical); }
            if (hit.Charged && !chargeHeard) { chargeHeard = true; director.PlayOneShot(AudioRoutes.ChargeSpent); }
            if (hit.Team == Team.Boss && outcome == HitOutcome.Hit) director.PlayOneShot(AudioRoutes.Hurt);
            if (hit.Heavy || outcome == HitOutcome.Killed) director.Duck();
        }

        private void OnAttackActive(GameObject attacker, string attackId, Vector2 center, float facing)
        {
            if (attackId != null && attackId.StartsWith(AudioRoutes.FunkyMovePrefix, System.StringComparison.Ordinal))
                director.PlayOneShot(AudioRoutes.Swing(attackId));
            else if (AudioRoutes.Remix(attackId) is string remix)
            {
                if (attackId != remixPlaying) director.PlayOneShot(remix); // one sound covers every hit of the move
                remixPlaying = attackId;
            }
            else
                director.PlayOneShot(AudioRoutes.BossAttack(bossVoice, attackId, false));
        }

        private void OnTelegraph(GameObject boss, string attackId, float seconds)
        {
            director.PlayOneShot(AudioRoutes.BossAttack(bossVoice, attackId, true));
            if (attackId == BassPeacockBoss.FreezeFrame) director.Duck(0.15f, 0.6f, 0.3f); // the record stops
        }

        private void OnBossAbsorbed(GameObject boss, Vector2 at) => director.PlayOneShot(AudioRoutes.BossSound(bossVoice, bossVoice == AudioRoutes.BossVoice(BossIds.McBamboo) ? "guard" : "absorb"));

        /// <summary>The peacock stands still for as long as he likes; this is the sound that gives him away.</summary>
        private void OnDashMarked(GameObject boss, Vector2 from, Vector2 to, float seconds)
        {
            if (bossVoice == AudioRoutes.BossVoice(BossIds.BassPeacock)) director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "gleam"));
        }

        private void OnStaggered(GameObject boss)
        {
            director.PlayOneShot(AudioRoutes.StaggerBreak);
            director.Duck();
        }

        private int showtime;

        private void OnShowtime(int step, int steps, int percent)
        {
            if (step > showtime) director.PlayOneShot(step >= steps ? AudioRoutes.ShowtimeFull : AudioRoutes.Showtime);
            else if (step < showtime && steps > 0) director.PlayOneShot(AudioRoutes.ShowtimeLost);
            showtime = step;
        }

        private void OnEcho(GameObject player, string moveId, Vector2 center, float facing) => director.PlayOneShot(AudioRoutes.Echo);
        private void OnTechStruck(GameObject player, Vector2 at, float facing) => director.PlayOneShot(AudioRoutes.Remix(MoveTechIds.BassLeap) + "_land");
        private void OnWordReturned(GameObject player, Vector2 at, float facing) => director.PlayOneShot(AudioRoutes.WordReturn);
        private void OnVinylTurned(Vector2 at) => director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "scratchback"));
        private void OnSignal(Vector2 at, bool high) => director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "signal_warn"));
        private void OnPad(Vector2 at) => director.PlayOneShot(AudioRoutes.BassPad);

        private void OnHazardLaunched(BossHazard hazard)
        {
            bool skull = hazard.Spec.Kind == BossHazardKind.Skull;
            director.PlayOneShot(AudioRoutes.Hazard(bossVoice, hazard.Spec.Kind));
            // Skulls ride on a guitar chord; the library's minimum interval keeps it to one per volley.
            if (skull && act == 2) director.PlayOneShot(AudioRoutes.BossAttack(bossVoice, hazard.Spec.Hit.AttackId, false));
        }

        private void OnPhase(string bossId, int act)
        {
            this.act = act;
            if (act < 2) return; // act 1 is announced whenever a boss resets
            string ambience = AudioRoutes.ActAmbience(bossId, act);
            if (ambience != null)
            {
                director.PlayAmbience(ambience);
                // Nobody cheers on the roof of a train.
                if (ambience != AudioRoutes.TrainAmbience) director.PlayOneShot(AudioRoutes.CrowdCheer, 1.6f);
            }
            director.PlayOneShot(AudioRoutes.BossSound(AudioRoutes.BossVoice(bossId), "act_change"));
            director.Duck(0.35f, 1f, 1.2f);
        }

        private void OnBossDied(string bossId) => director.PlayOneShot(AudioRoutes.BossSound(AudioRoutes.BossVoice(bossId), "defeat"));

        // ---------------------------------------------------------------- Funky

        private void OnMoveTech(GameObject player, string techId) => director.PlayOneShot(AudioRoutes.Remix(techId) ?? AudioRoutes.Dodge);
        private void OnPlayerAttack(GameObject player, string moveId, ComboSlot slot)
        {
            remixPlaying = null;
            criticalHeard = chargeHeard = false;
            string teacher = MoveIds.BossOf(moveId);
            if (teacher != BossIds.BassPeacock && teacher != BossIds.McBamboo) return;
            // His sounds are timed from the start of the move, silences included.
            director.PlayOneShot(AudioRoutes.Remix(moveId));
            remixPlaying = moveId;
        }
        private void OnJumped(GameObject player) => director.PlayOneShot(AudioRoutes.Jump);
        private void OnAirJumped(GameObject player) => director.PlayOneShot(AudioRoutes.AirJump);
        private void OnSceneryBroken(Vector2 at) => director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "crash"));
        private void OnLanded(GameObject player) => director.PlayOneShot(AudioRoutes.Land);
        private void OnFootstep(GameObject player) => director.PlayOneShot(AudioRoutes.Footstep);
        private void OnPlayerDied() => director.PlayOneShot(AudioRoutes.Death);

        private void OnFlasks(int left, int max)
        {
            if (lastFlasks >= 0 && left < lastFlasks) director.PlayOneShot(AudioRoutes.Flask);
            else if (lastFlasks == 0 && left == 1) director.PlayOneShot(AudioRoutes.FlaskRegained);
            lastFlasks = left;
        }

        private void OnMusicRequested(string id) => director.PlayMusic(id ?? AudioRoutes.SceneMusic(SceneManager.GetActiveScene().name), 0.6f);
        private void OnSaved() => director.PlayOneShot(AudioRoutes.UiSave);

        private void OnUiSound(string id)
        {
            if (id != UiSignals.SoundType)
            {
                director.PlayOneShot(id);
                return;
            }
            uiTypes = true; // a typed letter speaks in the voice of whoever is talking
            blipsLeft = 0;
            director.PlayOneShot(blipId);
        }

        private void OnDialogue(string speaker, string text)
        {
            blipsLeft = 0;
            if (string.IsNullOrEmpty(text)) return;
            bool funky = speaker != null && speaker.IndexOf("Funky", System.StringComparison.OrdinalIgnoreCase) >= 0;
            blipId = funky ? AudioRoutes.FunkyVoice : AudioRoutes.Dialogue(bossVoice);
            if (uiTypes) return;
            blipsLeft = Mathf.Clamp(Mathf.CeilToInt(text.Length / CharactersPerBlip), 2, MaxBlips);
            nextBlip = 0f;
        }
    }
}

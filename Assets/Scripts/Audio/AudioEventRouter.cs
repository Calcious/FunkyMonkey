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
    public partial class AudioEventRouter : MonoBehaviour
    {
        private const float BlipSeconds = 0.07f, CharactersPerBlip = 3f;
        private const int MaxBlips = 16;

        private AudioDirector director;
        private BossHazardPool hazards;
        private string bossVoice = "goat";
        private int act = 1;
        private int lastFlasks = -1;
        private string remixPlaying;
        private int blows;                       // of the move he is in
        private string thrown = OffHands.Dubplate;   // what he threw last: only that can come back
        private bool criticalHeard, chargeHeard; // once per move, however many hits it has
        private string blipId;
        private int blipsLeft;
        private float nextBlip;
        private string finishedBoss;   // whose result the finishing screen will show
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
            GameEvents.StillStruck += OnStillStruck;
            GameEvents.PadBounced += OnPad;
            GameEvents.WordReturned += OnWordReturned;
            GameEvents.VinylTurned += OnVinylTurned;
            GameEvents.SignalWarned += OnSignal;
            GameEvents.LidBounced += OnLidBounced;
            GameEvents.BossCaught += OnBossCaught;
            GameEvents.PipeWarned += OnPipeWarned;
            GameEvents.BossWinded += OnBossWinded;
            GameEvents.FlaskTaken += OnFlaskTaken;
            GameEvents.FlaskDrunk += OnFlaskDrunk;
            GameEvents.RemixAttackStarted += OnRemixStarted;
            GameEvents.RemixAttackImpact += OnRemixImpact;
            GameEvents.RemixAttackDenied += OnRemixDenied;
            GameEvents.PlayerStaggered += OnLostBalance;
            GameEvents.ComboFlowChanged += OnComboFlow;
            GameEvents.ComboRefrained += OnRefrain;
            GameEvents.DiscordChanged += OnDiscord;
            GameEvents.OffHandThrown += OnHandThrown;
            GameEvents.OffHandBurst += OnHandBurst;
            GameEvents.OffHandBounced += OnHandBounced;
            GameEvents.OffHandChanged += OnHandCharges;
            GameEvents.OffHandDenied += OnHandDenied;
            GameEvents.OffHandCaught += OnHandCaught;
            GameEvents.WallGrabbed += OnWallGrabbed;
            GameEvents.WallJumped += OnWallJumped;
            GameEvents.BossGrown += OnBossGrown;
            GameEvents.BossEchoed += OnBossEchoed;
            GameEvents.BossHeld += OnBossHeld;
            GameEvents.BossGlint += OnBossGlint;
            GameEvents.SilenceBroken += OnSilenceBroken;
            GameEvents.BellRung += OnBellRung;
            GameEvents.EyesOpened += OnEyesOpened;
            GameEvents.MothCut += OnMothCut;
            GameEvents.CandleSnuffed += OnCandleSnuffed;
            GameEvents.BinBlownOut += OnBinBlownOut;
            ListenToPop();
            ListenToMantis();
            ListenToFinish();
            ListenToShow();
            ListenToWheel();
            GameEvents.EncounterStateChanged += OnEncounter;
            GameEvents.DialogueLine += OnDialogue;
            UiSignals.SoundRequested += OnUiSound;
            UiSignals.MusicRequested += OnMusicRequested;
            UiSignals.QuietMusic += OnQuiet;
            UiSignals.QuietEffects += OnQuietEffects;
            GameEvents.TravelStarted += OnTravel;
            GameEvents.TravelEnded += OnArrived;
            GameEvents.RunSignal += OnRunSignal;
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
            GameEvents.StillStruck -= OnStillStruck;
            GameEvents.PadBounced -= OnPad;
            GameEvents.WordReturned -= OnWordReturned;
            GameEvents.VinylTurned -= OnVinylTurned;
            GameEvents.SignalWarned -= OnSignal;
            GameEvents.LidBounced -= OnLidBounced;
            GameEvents.BossCaught -= OnBossCaught;
            GameEvents.PipeWarned -= OnPipeWarned;
            GameEvents.BossWinded -= OnBossWinded;
            GameEvents.FlaskTaken -= OnFlaskTaken;
            GameEvents.FlaskDrunk -= OnFlaskDrunk;
            GameEvents.RemixAttackStarted -= OnRemixStarted;
            GameEvents.RemixAttackImpact -= OnRemixImpact;
            GameEvents.RemixAttackDenied -= OnRemixDenied;
            GameEvents.PlayerStaggered -= OnLostBalance;
            GameEvents.ComboFlowChanged -= OnComboFlow;
            GameEvents.ComboRefrained -= OnRefrain;
            GameEvents.DiscordChanged -= OnDiscord;
            GameEvents.OffHandThrown -= OnHandThrown;
            GameEvents.OffHandBurst -= OnHandBurst;
            GameEvents.OffHandBounced -= OnHandBounced;
            GameEvents.OffHandChanged -= OnHandCharges;
            GameEvents.OffHandDenied -= OnHandDenied;
            GameEvents.OffHandCaught -= OnHandCaught;
            GameEvents.WallGrabbed -= OnWallGrabbed;
            GameEvents.WallJumped -= OnWallJumped;
            GameEvents.BossGrown -= OnBossGrown;
            GameEvents.BossEchoed -= OnBossEchoed;
            GameEvents.BossHeld -= OnBossHeld;
            GameEvents.BossGlint -= OnBossGlint;
            GameEvents.SilenceBroken -= OnSilenceBroken;
            GameEvents.BellRung -= OnBellRung;
            GameEvents.EyesOpened -= OnEyesOpened;
            GameEvents.MothCut -= OnMothCut;
            GameEvents.CandleSnuffed -= OnCandleSnuffed;
            GameEvents.BinBlownOut -= OnBinBlownOut;
            LeavePop();
            LeaveMantis();
            LeaveFinish();
            LeaveShow();
            LeaveWheel();
            GameEvents.EncounterStateChanged -= OnEncounter;
            GameEvents.DialogueLine -= OnDialogue;
            UiSignals.SoundRequested -= OnUiSound;
            UiSignals.MusicRequested -= OnMusicRequested;
            UiSignals.QuietMusic -= OnQuiet;
            UiSignals.QuietEffects -= OnQuietEffects;
            GameEvents.TravelStarted -= OnTravel;
            GameEvents.TravelEnded -= OnArrived;
            GameEvents.RunSignal -= OnRunSignal;
            UiSignals.GameSaved -= OnSaved;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            WatchHazards(null);
        }

        private float techReady = 1f;

        private void Update()
        {
            float ready = UiServices.MoveTech != null ? UiServices.MoveTech.Ready : 1f;
            if (ready >= 1f && techReady < 1f) director.PlayOneShot(AudioRoutes.TechReady);
            techReady = ready;
            if (hand.TakeReturned()) director.PlayOneShot(AudioRoutes.HandCharge);
            // The library drops requests that come too soon, so asking every frame gives one steady scrape.
            if (climber != null && climber.IsSliding && Time.timeScale > 0f && climberBody.linearVelocity.y < SlideSpeed) director.PlayOneShot(AudioRoutes.WallSlide);
            if (breath.Tick(Time.deltaTime)) Say("hold");
            if (breath.IsHeld) director.Duck(HeldBreath.Depth, HeldBreath.Hold, HeldBreath.Release);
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
            hand.Fight(false);
            hand.Forget();
            WatchHazards(null);
            breath.End();
            rings = 0;
            onBridge = onParade = false;
            director.StepBack(1f, 0f);
            director.GuardOutput();
            string track = AudioRoutes.SceneMusic(scene.name);
            if (SceneFlow.StartInArena) track = null; // a retry skips the lounge; the duel track starts with the fight
            if (track == null || !director.PlayMusic(track)) director.StopMusic();
            director.PlayAmbience(AudioRoutes.SceneAmbience(scene.name));
        }

        private void OnEncounter(string bossId, EncounterState state)
        {
            bossVoice = AudioRoutes.BossVoice(bossId);
            finishedBoss = bossId;
            if (state != EncounterState.Fighting) breath.End();
            hand.Fight(state == EncounterState.Fighting || state == EncounterState.PhaseTransition);
            switch (state)
            {
                case EncounterState.OuterArea:
                    director.PlayMusic(AudioRoutes.LoungeMusic(bossId));
                    break;
                case EncounterState.GateOpening:
                    director.StopMusic(0.8f);
                    director.PlayOneShot(bossId == BossIds.KurtCrowbain ? AudioRoutes.GarageOpen : AudioRoutes.GateOpen);
                    director.PlayOneShot(AudioRoutes.Gate(bossId), 0.15f); // its third note falls as the door stands open
                    break;
                case EncounterState.Intro:
                    act = 1;
                    rings = 0;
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
            if (!ReferenceEquals(hazards, null)) { hazards.Launched -= OnHazardLaunched; hazards.Spawned -= OnHazardSpawned; }
            hazards = pool;
            if (hazards != null) { hazards.Launched += OnHazardLaunched; hazards.Spawned += OnHazardSpawned; }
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
            if (hit.Thrown && hit.Team != Team.Boss && AudioRoutes.Hand(hit.AttackId, "hit") is string thrown)
            {
                OnThrowLanded(hit, outcome, thrown, id);
                return;
            }
            director.PlayOneShot(id);
            if (outcome == HitOutcome.Evaded) return;
            if (hit.Critical && !criticalHeard) { criticalHeard = true; director.PlayOneShot(AudioRoutes.Critical); }
            if (hit.Charged && !chargeHeard) { chargeHeard = true; director.PlayOneShot(AudioRoutes.ChargeSpent); }
            if (hit.Team == Team.Boss && outcome == HitOutcome.Hit) director.PlayOneShot(AudioRoutes.Hurt);
            if (hit.Heavy || outcome == HitOutcome.Killed) director.Duck();
        }

        /// <summary>What Funky threw has arrived: on a boss who takes it, on one who is reeling already (a second, deeper blow), or on one it cannot hurt (it glances off).</summary>
        private void OnThrowLanded(in DamageInfo hit, HitOutcome outcome, string sound, string contact)
        {
            if (outcome != HitOutcome.Hit && outcome != HitOutcome.Killed)
            {
                director.PlayOneShot(outcome == HitOutcome.Guarded ? AudioRoutes.HandBlocked : contact);
                return;
            }
            bool goesOff = hand.HitIsBurst(hit.AttackId, Time.frameCount);
            if (!goesOff) director.PlayOneShot(sound);
            if (hit.OnStaggered) director.PlayOneShot(AudioRoutes.HandDazed);
            if (outcome == HitOutcome.Killed) director.Duck();
            else
            {
                var (depth, hold, release) = AudioRoutes.HandDuck(hit.AttackId, goesOff);
                director.Duck(depth, hold, release);
            }
        }

        private void OnAttackActive(GameObject attacker, string attackId, Vector2 center, float facing)
        {
            if (attackId != null && attackId.StartsWith(AudioRoutes.FunkyMovePrefix, System.StringComparison.Ordinal))
                director.PlayOneShot(AudioRoutes.TrueBeat(attackId, blows++) ?? AudioRoutes.Swing(attackId));
            else if (AudioRoutes.Remix(attackId) is string remix)
            {
                if (AudioRoutes.StartsWithTheMove(attackId)) return;       // it has been playing since the move began
                if (attackId != remixPlaying) director.PlayOneShot(remix); // one sound covers every hit of the move
                remixPlaying = attackId;
            }
            else
            {
                director.PlayOneShot(AudioRoutes.BossSwing(bossVoice, attackId, swings));
                swings++;
            }
        }

        private string announced;   // the last attack he wound up for
        private int swings;         // and how many blows of it there have been

        private void OnTelegraph(GameObject boss, string attackId, float seconds)
        {
            if (AudioRoutes.IsGlinted(attackId)) return;
            if (attackId != ElectroPopFlamingoBoss.NovaLanding && attackId != MainstreamMantisBoss.FinalLanding) swings = 0;   // that landing is the last blow of the attack that is still going on
            breath.End();
            director.PlayOneShot(AudioRoutes.Telegraph(bossVoice, attackId, announced));
            announced = attackId;
            if (attackId == BassPeacockBoss.FreezeFrame) director.Duck(0.15f, 0.6f, 0.3f); // the record stops
        }

        private void OnBossAbsorbed(GameObject boss, Vector2 at) => director.PlayOneShot(AudioRoutes.BossSound(bossVoice, bossVoice == AudioRoutes.BossVoice(BossIds.McBamboo) ? "guard" : "absorb"));

        /// <summary>The peacock stands still for as long as he likes; this is the sound that gives him away.</summary>
        private void OnDashMarked(GameObject boss, Vector2 from, Vector2 to, float seconds)
        {
            if (bossVoice == AudioRoutes.BossVoice(BossIds.BassPeacock)) director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "gleam"));
            else if (IsPop) OnSpinMarked(boss, from);
            else if (IsMantis) Say("mark");
        }

        private void OnStaggered(GameObject boss)
        {
            breath.End();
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
        private void OnStillStruck(GameObject player, Vector2 at, float facing) => director.PlayOneShot(AudioRoutes.Remix(MoveTechIds.StandStill) + "_strike");
        private void OnWordReturned(GameObject player, Vector2 at, float facing) => director.PlayOneShot(AudioRoutes.WordReturn);
        private void OnVinylTurned(Vector2 at) => director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "scratchback"));
        private void OnSignal(Vector2 at, bool high) => director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "signal_warn"));
        private void OnPad(Vector2 at) { if (!onParade) director.PlayOneShot(AudioRoutes.BassPad); }

        private void OnLidBounced(Vector2 at) => Say("clang");
        private void OnBossCaught(GameObject boss, Vector2 at, float share) { if (bossVoice != AudioRoutes.BossVoice(BossIds.EmoOwl)) Say("caught"); }   // the owl is caught by a bell, see OnBellRung
        private void OnPipeWarned(GameObject boss, bool high, float seconds) => Say(high ? "pipe_warn_high" : "pipe_warn_low");
        private void OnBossWinded(GameObject boss) => Say("pant");
        private void OnFlaskDrunk(GameObject boss) => Say("drink");
        private void Say(string name) => director.PlayOneShot(AudioRoutes.BossSound(bossVoice, name));

        // ---------------------------------------------------------------- the owl, and the last bin of the rat

        private readonly HeldBreath breath = new HeldBreath();
        private int rings;                      // bells that brought him down so far
        private float blownAt = -10f;

        private void OnBossHeld(GameObject boss, string attackId) => breath.Begin();

        private void OnBossGlint(GameObject boss, Vector2 at, float seconds)
        {
            breath.End();
            Say("glint");
        }

        private void OnSilenceBroken(GameObject boss, Vector2 at) => Say("silence_broken");   // he still strikes, so the music waits for the glint

        private void OnBellRung(Vector2 at, bool broughtDown)
        {
            if (!broughtDown) { Say("bell_dull"); return; }
            string bell = AudioRoutes.Bell(++rings);
            director.PlayOneShot(director.Library != null && director.Library.TryGet(bell, out _) ? bell : AudioRoutes.AnyBell);
            director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "deaf"), 0.05f);
            director.Duck(0.5f, 0.4f, 0.8f);
        }

        private void OnEyesOpened(GameObject boss, Vector2 at, float seconds) => Say("eyes");
        private void OnMothCut(Vector2 at) => Say("moth_die");
        private void OnCandleSnuffed(Vector2 at) => Say("candle");

        private void OnBinBlownOut(Vector2 at)
        {
            blownAt = Time.unscaledTime;
            director.PlayOneShot(AudioRoutes.BinBlowout);
            director.Duck(0.35f, 1.2f, 1f);
        }

        // ---------------------------------------------------------------- off-hand, walls, bosses that have been practicing

        private const float SlideSpeed = -0.5f;
        private readonly HandEars hand = new HandEars();
        private PlayerController climber;       // whoever touched a wall last
        private Rigidbody2D climberBody;

        private void OnHandThrown(GameObject player, string handId, Vector2 from, float facing)
        {
            thrown = handId;
            director.PlayOneShot(AudioRoutes.Hand(handId, "throw"));
        }

        private void OnHandBounced(string handId, Vector2 at) => director.PlayOneShot(AudioRoutes.Hand(handId, "bounce"));
        private void OnHandCharges(int left, int max, float next) => hand.Charges(left);
        private void OnHandDenied(GameObject player) => director.PlayOneShot(AudioRoutes.HandDenied);

        private void OnHandBurst(string handId, Vector2 at)
        {
            hand.Burst(handId, Time.frameCount);
            director.PlayOneShot(AudioRoutes.Hand(handId, "burst"));
        }

        private void OnHandCaught(GameObject player)
        {
            hand.Caught();
            director.PlayOneShot(AudioRoutes.Hand(thrown, "caught"));
        }

        private void OnWallGrabbed(GameObject player, float side)
        {
            if (climber == null || climber.gameObject != player)
            {
                climber = player.GetComponent<PlayerController>();
                climberBody = player.GetComponent<Rigidbody2D>();
            }
            director.PlayOneShot(AudioRoutes.WallGrab);
        }

        private void OnWallJumped(GameObject player, Vector2 at, float direction) => director.PlayOneShot(AudioRoutes.WallJump);
        private void OnBossGrown(GameObject boss, int level) => director.PlayOneShot(AudioRoutes.BossGrown);
        private void OnBossEchoed(GameObject boss, string attackId) => director.PlayOneShot(AudioRoutes.BossEchoed);

        // ---------------------------------------------------------------- the remix systems

        private bool sceneSounds;
        private float impactAt;
        private int comboPoints;

        private void OnRemixStarted(GameObject player, string remixId, float seconds, bool cinematic)
        {
            sceneSounds = cinematic;
            impactAt = Time.unscaledTime + seconds;
            if (!cinematic) return;
            director.StopAllEffects();
            director.Duck(0.06f, seconds + RemixPerformance.CinematicSeconds - RemixPerformance.CinematicImpact, 0.8f);   // the held breath needs silence, and the show takes over from here
            director.PlayOneShot(AudioRoutes.Special(remixId, true));
        }

        /// <summary>The scene carries its own impact. When it is skipped, or there was none, the finisher in the arena is only a frame away and needs no other blow beside it.</summary>
        private void OnRemixImpact(GameObject player, string remixId)
        {
            if (sceneSounds && Time.unscaledTime > impactAt - 0.15f) return;
            if (sceneSounds) director.StopAllEffects();
            if (RemixShows.Find(remixId) == null) director.PlayOneShot(AudioRoutes.Special(remixId, false));
        }

        private void OnRemixDenied(GameObject player) => director.PlayOneShot(AudioRoutes.RemixDenied);
        private void OnLostBalance(GameObject player, float seconds) => director.PlayOneShot(AudioRoutes.LostBalance);
        private void OnRefrain(GameObject player) => director.PlayOneShot(AudioRoutes.Refrain);
        private void OnDiscord(bool on) { if (on) director.PlayOneShot(AudioRoutes.Discord); }

        private void OnComboFlow(int volume, int tempo)
        {
            if (volume + tempo > comboPoints) director.PlayOneShot(AudioRoutes.VolumeUp);
            comboPoints = volume + tempo;
        }

        private void OnFlaskTaken(Vector2 thief, bool back)
        {
            lastFlasks += back ? 1 : -1;   // no gulp: nobody drank it
            if (back) director.PlayOneShot(AudioRoutes.FlaskBack);
            else Say("steal");
        }

        private void OnHazardSpawned(BossHazard hazard)
        {
            if (IsMantis) { if (AudioRoutes.MantisWarning(hazard.Spec.Kind) is string mine) director.PlayOneShot(mine); return; }
            if (AudioRoutes.HazardWarning(bossVoice, hazard.Spec.Kind, hazard.Spec.Hit.AttackId) is string warning) director.PlayOneShot(warning);
        }

        private void OnHazardLaunched(BossHazard hazard)
        {
            if (IsMantis) { if (AudioRoutes.MantisHazard(hazard.Spec.Kind, hazard.Spec.Hit.AttackId) is string blow) director.PlayOneShot(blow); return; }
            if (hazard.Spec.Kind == BossHazardKind.BinRat) director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "laugh"), 0.35f);
            if (hazard.Spec.Kind == BossHazardKind.Searchlight && hazard.Spec.Harmless) return;   // the outline that runs ahead of the light
            bool skull = hazard.Spec.Kind == BossHazardKind.Skull;
            director.PlayOneShot(AudioRoutes.Hazard(bossVoice, hazard.Spec.Kind));
            director.PlayOneShot(AudioRoutes.HazardExtra(bossVoice, hazard.Spec.Kind, hazard.Spec.Hit.AttackId));
            // Skulls ride on a guitar chord; the library's minimum interval keeps it to one per volley.
            if (skull && act == 2) director.PlayOneShot(AudioRoutes.BossAttack(bossVoice, hazard.Spec.Hit.AttackId, false));
        }

        private void OnPhase(string bossId, int act)
        {
            this.act = act;
            breath.End();
            rings = 0;
            if (act < 2) return; // act 1 is announced whenever a boss resets
            string ambience = AudioRoutes.ActAmbience(bossId, act);
            if (ambience != null)
            {
                director.PlayAmbience(ambience);
                if (AudioRoutes.IsCheered(ambience)) director.PlayOneShot(AudioRoutes.CrowdCheer, 1.6f);
            }
            director.PlayOneShot(AudioRoutes.BossSound(AudioRoutes.BossVoice(bossId), "act_change"), AudioRoutes.ActChangeDelay(bossId, act));
            OnMantisAct(bossId, act);
            director.Duck(0.35f, 1f, 1.2f);
        }

        private void OnBossDied(string bossId)
        {
            breath.End();
            director.PlayOneShot(AudioRoutes.BossSound(AudioRoutes.BossVoice(bossId), "defeat"));
            if (bossId == BossIds.EmoOwl) director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "page"), PageAfter);   // he has written his last line
        }
        private const float PageAfter = 2f;

        // ---------------------------------------------------------------- Funky

        private void OnMoveTech(GameObject player, string techId) => director.PlayOneShot(AudioRoutes.Remix(techId) ?? AudioRoutes.Dodge);
        private void OnPlayerAttack(GameObject player, string moveId, ComboSlot slot)
        {
            remixPlaying = null;
            blows = 0;
            criticalHeard = chargeHeard = false;
            if (AudioRoutes.StartsWithTheMove(moveId)) director.PlayOneShot(AudioRoutes.Remix(moveId));
        }
        private void OnJumped(GameObject player) => director.PlayOneShot(AudioRoutes.Jump);
        private void OnAirJumped(GameObject player) => director.PlayOneShot(AudioRoutes.AirJump);
        private void OnSceneryBroken(Vector2 at)
        {
            if (onParade && Time.frameCount != leftAt) return;   // only the wall she leaves through; the parade makes its own sounds
            director.PlayOneShot(onBridge ? AudioRoutes.BridgeCrumble : AudioRoutes.BossSound(bossVoice, "crash"));
        }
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
        private void OnQuietEffects() => director.StopAllEffects();
        private void OnQuiet() => director.StopMusic(0.3f);

        private void OnTravel(PassageKind kind)
        {
            if (Time.unscaledTime - blownAt > 1.5f) director.PlayOneShot(AudioRoutes.TravelStart(kind, bossVoice));   // the bin has torn the street open already
            string way = AudioRoutes.Travel(kind, bossVoice);
            if (way != null) director.PlayAmbience(way, 0.15f);
            onBridge = AudioRoutes.IsBridge(kind, bossVoice);
            onParade = AudioRoutes.IsParade(kind, bossVoice);
            leftAt = Time.frameCount;
            if (onParade) director.SetAmbienceLevel(way, 0f);   // the ball is not there yet; ParadeCourse says how near it is
            string song = AudioRoutes.RunMusic(kind, bossVoice);
            if (song != null) director.PlayMusic(song, 0.2f);   // until the next act begins to fight
        }

        private void OnArrived(PassageKind kind)
        {
            bool ran = kind == PassageKind.Run;
            if (ran && AudioRoutes.Travel(kind, bossVoice) == null) return;
            onBridge = onParade = false;
            if (!ran) director.PlayOneShot(AudioRoutes.TravelLand);
            string scene = SceneManager.GetActiveScene().name;
            director.PlayAmbience(AudioRoutes.ActAmbience(scene, act) ?? AudioRoutes.SceneAmbience(scene), 0.3f);
        }

        private bool onBridge;   // the owl's bridge is coming down behind Funky
        private bool onParade;   // the mirror ball is rolling behind him
        private int leftAt = -1; // the frame in which the last trip began

        private void OnRunSignal(int way) { if (way != 0) director.PlayOneShot(AudioRoutes.RunArrow); }
        private void OnSaved() { if (!WheelSaves) director.PlayOneShot(AudioRoutes.UiSave); }

        private void OnUiSound(string id)
        {
            if (WheelAnswers(id)) return;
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
            blipId = AudioRoutes.SpeakerVoice(speaker, bossVoice);
            if (uiTypes) return;
            blipsLeft = Mathf.Clamp(Mathf.CeilToInt(text.Length / CharactersPerBlip), 2, MaxBlips);
            nextBlip = 0f;
        }
    }
}

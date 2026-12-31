using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>
    /// Plays the tape: one track after the other, with nothing of it touching the player's progress. From the first moment lent
    /// progress lies in place of the real one (GameProgress.BeginSandbox) and nothing can be saved until the scene is gone.
    /// It owns the order of things; what a track teaches is in the track.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class TutorialDirector : MonoBehaviour
    {
        public const string SceneName = "Tutorial";
        public const float StruggleSeconds = 20f;
        private const string Funk = "Funky";

        [Header("Filled by SceneAssembler")]
        public PlayerController player;
        public TutorialDummy dummy;
        [Tooltip("Stays switched off. Every duel gets a fresh copy.")] public ShowtimeDummy samuraiTemplate;
        public TutorialRoom room;

        [Header("Pacing (seconds, provisional)")]
        public float cardSeconds = 1.7f;
        public float outroSeconds = 1.8f;

        public PlayerController Player => player;
        public TutorialDummy Dummy => dummy;
        public TutorialRoom Room => room;
        /// <summary>Only during the duel.</summary>
        public ShowtimeDummy Samurai { get; private set; }
        public TutorialUi Ui { get; private set; }
        public TutorialTrack[] Tracks { get; private set; }
        public int TrackIndex { get; private set; } = -1;
        public int StepIndex { get; private set; }
        public TutorialTrack Track => TrackIndex >= 0 && TrackIndex < Tracks.Length ? Tracks[TrackIndex] : null;
        public TutorialStep Current => Track != null && StepIndex < Track.Steps.Count ? Track.Steps[StepIndex] : null;
        /// <summary>The player has the controls and something to do.</summary>
        public bool Playing { get; private set; }
        public bool Finished { get; private set; }
        public bool DuelWon { get; private set; }
        public bool Duelling { get; private set; }
        /// <summary>How often the tape had to be rewound, for tests and tuning.</summary>
        public int Rewinds { get; private set; }
        /// <summary>True for the first contact of a swing, so a long swing is one dodge.</summary>
        public bool FirstTouchOfSwing { get; private set; }

        // The usual values, put back before every track and at the end.
        public int UsualFlasks { get; private set; }
        public bool UsualHold => GameplaySettings.HoldToAttack;
        private float usualBalance, usualRecovery;
        private Func<float> usualDice;

        private PlayerControls controls;
        private PlayerVitals vitals;
        private PresentationRoot stage;
        private bool attackingBefore, swingNear, swingTouched, swinging, advanced, leaving, counting;
        private float struggle;
        private DuelStats stats;
        private int flasksBefore;
        private bool sandboxed;

        // ---------------------------------------------------------------- the scene comes and goes

        private void Awake()
        {
            GameProgress.BeginSandbox(new ProgressData { remixAttack = "" });
            sandboxed = true;
            controls = new PlayerControls();
            vitals = player.GetComponent<PlayerVitals>();
            UsualFlasks = vitals.maxFlasks;
            usualBalance = vitals.balanceMax;
            usualRecovery = vitals.balanceRecovery;
            usualDice = GameServices.Dice;
            GameServices.Dice = RollDice;
            Ui = gameObject.AddComponent<TutorialUi>();
            Ui.Prepare(this);
            Tracks = TutorialTape.Record();
            foreach (TutorialTrack t in Tracks) t.Attach(this);
            samuraiTemplate.gameObject.SetActive(false);
        }

        private float RollDice()
        {
            Track?.OnDice();
            return usualDice();
        }

        private void OnEnable()
        {
            controls.Player.Enable();
            GameEvents.PlayerAttackStarted += OnAttack;
            GameEvents.MoveTechUsed += OnTech;
            GameEvents.OffHandThrown += OnThrown;
            GameEvents.HitResolved += OnHit;
            GameEvents.BossStaggered += OnStaggered;
            GameEvents.PlayerStaggered += OnFunkyStaggered;
            GameEvents.WallJumped += OnWallJumped;
            GameEvents.RemixAttackEnded += OnRemix;
            GameEvents.TraitFired += OnTrait;
            GameEvents.PlayerRegenerated += OnRegenerated;
            GameEvents.MoveTechStruck += OnTechStruck;
            GameEvents.BossTelegraph += OnTelegraph;
            GameEvents.AttackActive += OnActive;
            GameEvents.BossPhaseChanged += OnAct;
            GameEvents.BossDied += OnBossDied;
            GameEvents.FlasksChanged += OnFlasks;
            UiSignals.DialogueAdvanced += OnAdvanced;
        }

        private void OnDisable()
        {
            controls.Player.Disable();
            GameEvents.PlayerAttackStarted -= OnAttack;
            GameEvents.MoveTechUsed -= OnTech;
            GameEvents.OffHandThrown -= OnThrown;
            GameEvents.HitResolved -= OnHit;
            GameEvents.BossStaggered -= OnStaggered;
            GameEvents.PlayerStaggered -= OnFunkyStaggered;
            GameEvents.WallJumped -= OnWallJumped;
            GameEvents.RemixAttackEnded -= OnRemix;
            GameEvents.TraitFired -= OnTrait;
            GameEvents.PlayerRegenerated -= OnRegenerated;
            GameEvents.MoveTechStruck -= OnTechStruck;
            GameEvents.BossTelegraph -= OnTelegraph;
            GameEvents.AttackActive -= OnActive;
            GameEvents.BossPhaseChanged -= OnAct;
            GameEvents.BossDied -= OnBossDied;
            GameEvents.FlasksChanged -= OnFlasks;
            UiSignals.DialogueAdvanced -= OnAdvanced;
        }

        private void OnDestroy()
        {
            controls.Dispose();
            if (!sandboxed) return;
            GameServices.Dice = usualDice;
            GameProgress.EndSandbox();   // does nothing when a new game or Continue already took over
        }

        private void Start()
        {
            stage = FindFirstObjectByType<PresentationRoot>();
            var marks = FindFirstObjectByType<TelegraphFx>();
            if (marks != null)
            {
                marks.table.Add(new TelegraphEntry(TutorialDummy.Mallet, TelegraphShape.Impact, 1.3f, 2.6f));
                marks.table.Add(new TelegraphEntry(ShowtimeDummy.Bonk, TelegraphShape.Impact, 1.3f, 2.6f));
                marks.table.Add(new TelegraphEntry(ShowtimeDummy.Sweep, TelegraphShape.Impact, 0f, 5.6f));
                marks.table.Add(new TelegraphEntry(ShowtimeDummy.Express, TelegraphShape.Lane, 1.3f, 2.6f, 8f));
                marks.table.Add(new TelegraphEntry(ShowtimeDummy.Pogo, TelegraphShape.Landing, 0f, 2.4f));
                marks.table.Add(new TelegraphEntry(ShowtimeDummy.Encore, TelegraphShape.Impact, 0f, 4.4f));
            }
            vitals.LeastHealth = 1f;   // nobody falls in here
            Choose(TutorialMemory.FirstOpen(Tracks.Length));
        }

        // ---------------------------------------------------------------- what the pause menu asks for

        public void Choose(int index)
        {
            if (leaving) return;
            StopAllCoroutines();
            if (index >= Tracks.Length) { End(false); return; }
            Finished = false;
            TrackIndex = Mathf.Max(0, index);
            StartCoroutine(Play(TrackIndex));
        }

        public void Skip() => Choose(TrackIndex + 1);

        /// <summary>From here on only the next scene matters.</summary>
        public void Leave(Action where)
        {
            if (leaving) return;
            leaving = true;
            Playing = counting = false;
            StopAllCoroutines();
            Time.timeScale = 1f;
            where();
        }

        // ---------------------------------------------------------------- lending

        /// <summary>
        /// Puts something else into Funky's hands. Nothing given means his own. Bosses are only marked as beaten in the lent
        /// progress, so the menus show what is lent as learned.
        /// </summary>
        public void Lend(string[] bosses = null, string[] moves = null, string tech = null, string remix = null, string[] relics = null)
        {
            if (leaving) return;
            var lent = new ProgressData();
            if (bosses != null) lent.completedLevels.AddRange(bosses);
            if (moves != null) lent.comboLoadout = (string[])moves.Clone();
            if (tech != null) lent.equippedMoveTech = tech;
            lent.remixAttack = remix ?? "";   // his own waits as well: the meter has a track of its own
            if (relics != null) lent.unlockedRelics.AddRange(relics);
            GameProgress.BeginSandbox(lent);
            GameServices.AnnounceLent();
        }

        private void PutEverythingBack()
        {
            Playing = counting = Duelling = DuelWon = swinging = false;
            StepIndex = 0;
            player.Led = 0f;
            Ui.Clear();
            Song(AudioRoutes.TutorialMusic, 0.8f);
            GameEvents.DialogueLine?.Invoke("", "");
            vitals.maxFlasks = UsualFlasks;
            vitals.balanceMax = usualBalance;
            vitals.balanceRecovery = usualRecovery;
            player.HoldToAttack = UsualHold;
            Lend();
            vitals.RefillForEncounter();
            dummy.Calm();
            dummy.Relax();
            dummy.Show(false);
            if (Samurai != null)
            {
                Samurai.gameObject.SetActive(false);
                Destroy(Samurai.gameObject);
                Samurai = null;
                GameEvents.EncounterStateChanged?.Invoke(ShowtimeDummy.Id, EncounterState.Inactive);
            }
            if (stage != null) stage.SetBoss(dummy.gameObject);
            room.Clear();
        }

        // ---------------------------------------------------------------- a track

        private IEnumerator Play(int index)
        {
            TutorialTrack track = Tracks[index];
            PutEverythingBack();
            yield return null;   // everybody else in the scene has started
            yield return null;
            foreach (TutorialStep s in track.Steps) s.Reset();
            Sound("tape_play");
            Ui.ShowCard(index, track.Name);
            float started = Time.time;
            yield return Walk(track.StartX);
            while (!dummy.Hidden) yield return null;
            track.Setup();
            Ui.SetHud(track.Hud, track.ShowsStagger);
            while (!room.Settled || Time.time - started < cardSeconds) yield return null;
            Ui.HideCard();
            foreach (string line in track.Intro) yield return Say(line);
            GameEvents.DialogueLine?.Invoke("", "");

            for (StepIndex = 0; StepIndex < track.Steps.Count; StepIndex++)
            {
                TutorialStep step = track.Steps[StepIndex];
                yield return Do(track, step);
            }
            Playing = false;
            TutorialMemory.MarkDone(index);
            if (index == Tracks.Length - 1) { yield return Bow(); End(true); yield break; }
            Sound("track_done");
            Ui.ShowDone(track.Outro);
            yield return new WaitForSeconds(outroSeconds);
            Choose(index + 1);
        }

        private IEnumerator Do(TutorialTrack track, TutorialStep step)
        {
            Playing = false;
            struggle = 0f;
            remark = null;
            player.SetControlEnabled(true);
            step.Begin?.Invoke();
            Ui.ShowGoal(step);
            Playing = true;
            while (!step.Finished)
            {
                yield return null;
                if (vitals.Health <= vitals.LeastHealth + 0.01f) { yield return Rewind(track, step); continue; }
                if (Time.timeScale > 0f && step.Check != null && step.Check()) Count();
                if (UiScreen.BlocksGameplay) continue;
                struggle += Time.deltaTime;
                if (struggle > StruggleSeconds) Ui.ShowHint(step.Hint);
            }
            Playing = false;
            Sound("tick");
            Ui.ShowGoal(step);
            if (remark != null) Ui.ShowNote(remark);   // time to read the last one
            if (step.Linger > 0f) yield return new WaitForSeconds(step.Linger);
        }

        /// <summary>One more time. The step is done when it has been often enough.</summary>
        public void Count()
        {
            TutorialStep step = Current;
            if (!Playing || step == null || step.Finished) return;
            step.Count();
            struggle = 0f;
            if (step.Finished) return;
            Sound("tick");
            Ui.ShowGoal(step);
        }

        /// <summary>A word about what he is looking at, on the second line.</summary>
        public void Remark(string words) { remark = words; Ui.ShowNote(words); }
        private string remark;

        /// <summary>His health is all but gone. Nobody loses here: back to the start of what he was doing.</summary>
        private IEnumerator Rewind(TutorialTrack track, TutorialStep step)
        {
            Rewinds++;
            Playing = counting = false;
            player.SetControlEnabled(false);
            dummy.Relax();
            if (Duelling) Samurai.SetControlEnabled(false);
            Sound("tape_rewind");
            Ui.ShowRewind("Again, from the top.");
            yield return new WaitForSeconds(1.2f);
            vitals.RefillForEncounter();
            yield return Walk(Duelling ? Showtime.FunkyX : track.StartX);
            track.Rewound();
            player.SetControlEnabled(true);
            struggle = 0f;
            if (Duelling)
            {
                Samurai.SetControlEnabled(true);
                Samurai.Restart();
                counting = true;
                Ui.ShowDuelGoal(Samurai.Act);
            }
            else
            {
                step.Reset();
                step.Begin?.Invoke();
                Ui.ShowGoal(step);
            }
            Playing = true;
        }

        private IEnumerator Say(string line)
        {
            advanced = false;
            GameEvents.DialogueLine?.Invoke(Funk, line);
            while (!advanced) yield return null;
        }

        private void OnAdvanced() => advanced = true;

        /// <summary>He walks to his mark by himself while the room changes.</summary>
        private IEnumerator Walk(float x)
        {
            while (RemixPerformance.Playing) yield return null;
            player.SetControlEnabled(true);
            float limit = Time.time + 6f;
            while (Mathf.Abs(player.transform.position.x - x) > 0.25f && Time.time < limit)
            {
                player.Led = Mathf.Sign(x - player.transform.position.x);
                yield return new WaitForFixedUpdate();
            }
            player.Led = 0f;
            if (Time.time >= limit) player.transform.position = new Vector3(x, 0.05f, 0f);   // nothing in the room can hold him, but never stuck
            limit = Time.time + 3f;
            while (!player.IsGrounded && Time.time < limit) yield return null;
            player.SetControlEnabled(false);
            player.Face(1f);
        }

        // ---------------------------------------------------------------- the duel at the end

        public void BeginDuel()
        {
            Playing = false;
            Duelling = true;
            StartCoroutine(Enter());
        }

        private IEnumerator Enter()
        {
            yield return null;
            Playing = false;
            Ui.HideGoal();
            player.SetControlEnabled(false);
            GameEvents.EncounterStateChanged?.Invoke(ShowtimeDummy.Id, EncounterState.GateOpening);
            Song(AudioRoutes.TutorialDuelMusic, 0.3f);
            room.OpenGate();
            while (!room.GateOpen) yield return null;
            Samurai = Instantiate(samuraiTemplate);
            Samurai.name = ShowtimeDummy.DisplayName;
            Samurai.gameObject.SetActive(true);
            Samurai.Initialize();
            Samurai.MoveTo(new Vector2(28f, 0f), null);
            if (stage != null) stage.SetBoss(Samurai.gameObject);
            GameEvents.EncounterStateChanged?.Invoke(ShowtimeDummy.Id, EncounterState.Intro);
            Coroutine walk = StartCoroutine(Walk(Showtime.FunkyX));
            for (float x = 28f; x > Showtime.DummyX;)
            {
                x -= 5.5f * Time.deltaTime;
                Samurai.Carry(new Vector2(x, 0f), "walk", -1);
                yield return null;
            }
            yield return walk;
            Samurai.PlayIntro();
            Ui.Title.Show(ShowtimeDummy.DisplayName, "Straw, sake and no regrets");
            yield return new WaitForSeconds(1.7f);
            GameEvents.EncounterStateChanged?.Invoke(ShowtimeDummy.Id, EncounterState.Fighting);
            Ui.SetHud(TutorialHudMode.Duel, true);
            stats = new DuelStats { act = 1 };
            flasksBefore = vitals.Flasks;
            Samurai.StartFight();
            player.SetControlEnabled(true);
            Ui.ShowDuelGoal(1);
            struggle = 0f;
            counting = Playing = true;
        }

        private IEnumerator Bow()
        {
            counting = false;
            stats.seconds = Mathf.Max(1f, stats.seconds);
            GameEvents.EncounterStateChanged?.Invoke(ShowtimeDummy.Id, EncounterState.Victory);
            Ui.HideGoal();
            player.SetControlEnabled(false);
            player.SetLockedPose("victory");
            yield return new WaitForSeconds(2.2f);
            yield return Say("That's the whole tape. Now go be somebody.");
            GameEvents.DialogueLine?.Invoke("", "");
        }

        /// <param name="played">False when the last track was skipped: no grade.</param>
        private void End(bool played)
        {
            if (!played) PutEverythingBack();
            Song(AudioRoutes.TutorialMusic, 1f);   // the calm one again under the grade
            Finished = true;
            Playing = false;
            player.SetControlEnabled(false);
            DuelRun run = null;
            if (played)
            {
                int score = DuelGrading.Score(stats, Samurai.definition.targetSeconds);
                run = new DuelRun { stats = stats, score = score, grade = DuelGrading.Grade(score) };
            }
            Sound("cheer");
            Ui.ShowEnd(run);
        }

        // ---------------------------------------------------------------- what happens

        private void Update()
        {
            if (counting) stats.seconds += Time.deltaTime;
            if (Playing && !UiScreen.BlocksGameplay && controls.Player.Interact.WasPressedThisFrame()) Interact();
        }

        /// <summary>The Interact button. Also called by tests.</summary>
        public void Interact() { if (Playing && Track != null) Track.OnInteract(); }

        // Runs before Funky moves, so this is what he was doing when the button came.
        private void FixedUpdate()
        {
            attackingBefore = player.State == PlayerState.Attacking;
            if (Playing) Track.Tick(Time.fixedDeltaTime);
            if (!swinging || dummy.IsCommitted) return;
            swinging = false;
            if (Playing) Track.OnSwingOver(swingNear, swingTouched);
        }

        private void OnAttack(GameObject who, string moveId, ComboSlot slot) { if (Playing) Track.OnAttack(moveId, slot); }
        private void OnThrown(GameObject who, string hand, Vector2 at, float facing) { if (Playing) Track.OnThrow(attackingBefore); }
        private void OnWallJumped(GameObject who, Vector2 at, float way) { if (Playing) Track.OnWallJump(); }
        private void OnRemix(GameObject who, string id) { if (Playing) Track.OnRemix(); }
        private void OnTrait(GameObject who, string moveId) { if (Playing) Track.OnTrait(moveId); }
        private void OnRegenerated(GameObject who) { if (Playing) Track.OnRegenerated(); }
        private void OnTechStruck(GameObject who, Vector2 at, float facing) { if (Playing) Track.OnTechStruck(); }
        private void OnFunkyStaggered(GameObject who, float seconds) { if (counting) stats.timesStaggered++; if (Playing) Track.OnFunkyStaggered(); }
        private void OnStaggered(GameObject who) { if (counting) stats.staggers++; if (Playing && who == dummy.gameObject) Track.OnDummyStaggered(); }

        private bool dodgeCounted;
        private void OnTech(GameObject who, string techId)
        {
            dodgeCounted = false;
            if (Playing && !player.MoveTechGoesOn) Track.OnMoveTech(techId, attackingBefore);
        }

        private void OnHit(DamageInfo hit, HitOutcome outcome, GameObject target)
        {
            bool onFunky = hit.Team == Team.Boss;
            if (onFunky)
            {
                FirstTouchOfSwing = !swingTouched;
                swingTouched = true;
                if (counting && (outcome == HitOutcome.Hit || outcome == HitOutcome.Killed)) stats.hitsTaken++;
                if (counting && outcome == HitOutcome.Evaded && !dodgeCounted) { dodgeCounted = true; stats.perfectDodges++; }
            }
            if (Playing) Track.OnHit(hit, outcome, onFunky);
        }

        private void OnFlasks(int left, int max)
        {
            if (counting && left < flasksBefore) stats.flasksUsed += flasksBefore - left;
            if (counting && left > flasksBefore) stats.flasksRegained += left - flasksBefore;
            flasksBefore = left;
        }

        private void OnTelegraph(GameObject who, string attackId, float seconds)
        {
            Sound("mallet_warn");
            swinging = who == dummy.gameObject;
            swingNear = Mathf.Abs(player.transform.position.x - who.transform.position.x) < TutorialDummy.Reach + 0.6f;
            swingTouched = false;
        }

        private void OnActive(GameObject who, string attackId, Vector2 center, float facing)
        {
            if (who == dummy.gameObject || Samurai != null && who == Samurai.gameObject) Sound("mallet_hit");
        }

        private void OnAct(string bossId, int act)
        {
            if (bossId != ShowtimeDummy.Id || !Duelling) return;
            stats.act = act;
            if (counting) { Ui.ShowDuelGoal(act); Sound("tick"); }
        }

        private void OnBossDied(string bossId) { if (bossId == ShowtimeDummy.Id) DuelWon = true; }

        /// <summary>Goes on playing if it already does. A song that is not in the library is replaced by the one of the tape.</summary>
        private static void Song(string id, float fade)
        {
            AudioDirector tape = AudioDirector.Instance;
            if (tape != null && !tape.PlayMusic(id, fade)) tape.PlayMusic(AudioRoutes.TutorialMusic, fade);
        }

        private static void Sound(string name) => AudioDirector.Play(AudioRoutes.Tutorial(name));
    }
}

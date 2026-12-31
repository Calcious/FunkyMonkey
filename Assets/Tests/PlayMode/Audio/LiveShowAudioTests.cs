using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>The real game raises the cues, and what the AudioDirector really starts is written down: Remix Attacks, their meter, and the finishing screens.</summary>
    [Category("Quiet")]   // it listens to the running mix in real time
    public class LiveShowAudioTests
    {
        private readonly List<string> heard = new List<string>();
        private string save;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private Keyboard keys;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;

        private static AudioDirector Director => AudioDirector.Instance;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "live_show_audio.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            GameProgress.RememberGathering();
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            background = InputSystem.settings.backgroundBehavior;
            editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keys = InputSystem.AddDevice<Keyboard>("ShowAudioKeyboard");
            keys.MakeCurrent();
            RouterEars.AsAtTheStart();
            heard.Clear();
            AudioDirector.Played += Note;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            AudioDirector.Played -= Note;
            InputSystem.RemoveDevice(keys);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            Time.timeScale = 1f;
            yield return EmptyStage.Clear();
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private void Note(string id) => heard.Add(id);
        private string[] Heard(string prefix) => heard.Where(h => h.StartsWith(prefix, System.StringComparison.Ordinal)).ToArray();
        private static IEnumerator Wait(float seconds) { for (float t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null; }

        private IEnumerator Enter()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            GameProgress.SetRemixAttack(RemixAttacks.HellOfASolo);
            UiServices.Navigation.RetryBoss(BossIds.MetalGoat);
            yield return new WaitForSeconds(1f);
            EncounterDirector director = null;
            for (float t = 0f; t < 15f && (director == null || director.State != EncounterState.Fighting); t += Time.deltaTime)
            {
                director = Object.FindFirstObjectByType<EncounterDirector>();
                yield return null;
            }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            director.boss.enabled = false;
            Vector2 spot = (Vector2)director.boss.transform.position + new Vector2(-5f, 0.02f);
            player.transform.position = spot;
            player.GetComponent<Rigidbody2D>().position = spot;
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(0.8f);
        }

        private IEnumerator Begin(string id, bool pictures)
        {
            player.RemixCinematics = pictures;
            player.EquipRemixAttack(id);
            player.FillRemixMeter();
            yield return Wait(0.3f);
            heard.Clear();
            input.PressRemix();
            for (float t = 0f; t < 2f && !RemixPerformance.Playing; t += Time.unscaledDeltaTime) yield return null;
            Assert.IsTrue(RemixPerformance.Playing, id);
        }

        private static List<string> Expected(string id, bool whole)
        {
            RemixShow show = RemixShows.Find(id);
            var all = new List<string>();
            int pass = 0;
            foreach (ShowCue c in show.Cues.Where(c => c.Kind == ShowCueKind.Sound).OrderBy(c => c.At))
            {
                if (!whole && c.At < show.ShortFrom) continue;
                if (c.Name == "hawk.pass") pass++;
                all.Add(AudioRoutes.Show(c.Name, pass));
            }
            all.Add(AudioRoutes.ShowStruck(id));
            return all;
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator EveryPerformanceIsHeardWholeAndTheBandReturnsWithTheBlow()
        {
            var report = new List<string>();
            int blocks = 0;
            foreach (RemixAttack attack in RemixAttacks.All)
            {
                yield return Enter();   // a fresh boss every time
                MasterCeiling ceiling = Object.FindFirstObjectByType<MasterCeiling>();
            Assert.IsNotNull(ceiling, "the ceiling is behind the mix");
            ceiling.TakeHighest();
            ceiling.TakeLowestGain();
                yield return Begin(attack.Id, true);
                while (!RemixPerformance.OnStage) yield return null;
                float quietest = 1f, atStrike = -1f;
                string struck = AudioRoutes.ShowStruck(attack.Id);
                while (RemixPerformance.Playing)
                {
                    if (!heard.Contains(struck)) { quietest = Mathf.Min(quietest, Director.MusicShare); atStrike = Director.MusicShare; }
                    yield return null;
                }
                CollectionAssert.AreEqual(Expected(attack.Id, true), Heard("sfx.show."), attack.Name);
                Assert.IsEmpty(Heard("sfx.remix." + attack.Voice + ".special_hit"), "one blow, not two");
                Assert.Less(quietest, 0.1f, attack.Name);
                Assert.Less(atStrike, 0.1f, attack.Name + ": the band waits until the blow");
                yield return Wait(1f);
                Assert.Greater(Director.MusicShare, 0.55f, attack.Name + ": it is back");
                yield return Wait(1.2f);
                Assert.IsFalse(Director.IsSounding("sfx.show."), attack.Name + ": the fight has its sounds to itself");
                report.Add($"{attack.Name}: {string.Join(" ", Heard("sfx.show."))}; music at {quietest:0.00}, loudest sample {ceiling.TakeHighest():0.000}, turned down to {ceiling.TakeLowestGain():0.000}");
                blocks += ceiling.Blocks;
            }
            report.Add("blocks of sound through the ceiling: " + blocks);
            Debug.Log("PERFORMANCES HEARD\n" + string.Join("\n", report));
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator SkippedAndShortVersionsKeepTheFinisher()
        {
            RemixPerformance show;
            string id = RemixAttacks.GarbageDayId, struck = AudioRoutes.ShowStruck(id);

            yield return Enter();
            yield return Begin(id, true);               // skipped among the pictures
            show = player.GetComponent<RemixPerformance>();   // it comes with the first use
            yield return Wait(0.6f);
            Assert.IsFalse(RemixPerformance.OnStage);
            show.Skip();
            while (RemixPerformance.Playing) yield return null;
            CollectionAssert.AreEqual(new[] { struck }, Heard("sfx.show."));
            Assert.IsEmpty(Heard("sfx.remix.punk.special_hit"));
            yield return Wait(1.6f);
            Assert.Greater(Director.MusicShare, 0.8f, "the skip does not leave the music away");

            yield return Enter();
            yield return Begin(id, true);               // skipped on the stage
            show = player.GetComponent<RemixPerformance>();
            while (!RemixPerformance.OnStage || show.ShowTime < 0.5f) yield return null;
            show.Skip();
            while (RemixPerformance.Playing) yield return null;
            string[] all = Heard("sfx.show.");
            Assert.AreEqual(struck, all.Last());
            Assert.Less(all.Length, Expected(id, true).Count);
            Assert.AreEqual(1, all.Count(h => h == struck));
            yield return Wait(1.6f);

            foreach (RemixAttack attack in RemixAttacks.All)   // without scenes
            {
                yield return Enter();
                yield return Begin(attack.Id, false);
                while (RemixPerformance.Playing) yield return null;
                CollectionAssert.AreEqual(Expected(attack.Id, false), Heard("sfx.show.").Select(h => h.Replace(".fast", "")), attack.Name);
                Assert.IsNotEmpty(Heard("sfx.show.").Where(h => h.EndsWith(".fast")), attack.Name);
                Assert.IsEmpty(Heard("sfx.remix." + attack.Voice + ".special"), attack.Name);
                yield return Wait(0.6f);
            }
        }

        /// <summary>The event itself comes from the test; that a boss raises it is shown by RemixCarryTests.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator TheRestOfABlowIsOneSmallEcho()
        {
            yield return Enter();
            foreach (RemixAttack attack in RemixAttacks.All)
            {
                heard.Clear();
                GameEvents.RemixAftershock?.Invoke(player.gameObject, attack.Id, 40f, player.transform.position);
                string blow = "sfx.remix." + attack.Voice + ".special_hit";
                CollectionAssert.AreEqual(new[] { blow }, Heard("sfx."), attack.Name);
                AudioSource source = Director.GetComponentsInChildren<AudioSource>().First(s => s.isPlaying && s.clip != null && s.clip.name == blow);
                Assert.LessOrEqual(source.volume, ShowRests.AftershockGain + 0.001f, "quieter than the blow itself");
                yield return Wait(1.2f);
                Assert.IsFalse(Director.IsSounding(blow), attack.Name + " is short");
            }
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator TheFullMeterCallsOnce()
        {
            yield return Enter();
            heard.Clear();
            player.FillRemixMeter(0.95f);
            yield return Wait(0.3f);
            Assert.IsEmpty(Heard(AudioRoutes.RemixReady));
            player.FillRemixMeter();
            yield return Wait(1.5f);
            Assert.AreEqual(1, Heard(AudioRoutes.RemixReady).Length);
        }

        private static DuelResult Result(DuelGrade grade) => new DuelResult
        {
            Run = new DuelRun { stats = new DuelStats { seconds = 263f, hitsTaken = 2, perfectDodges = 12, flasksUsed = 3, act = 3 }, grade = grade, score = 80 }, NewBest = true
        };

        [UnityTest, Timeout(200000)]
        public IEnumerator EveryFinishingScreenIsHeard()
        {
            foreach (DuelGrade grade in new[] { DuelGrade.C, DuelGrade.B, DuelGrade.A, DuelGrade.S })
                foreach (bool skip in new[] { false, true })
                {
                    SceneManager.LoadScene("Hub");
                    yield return Wait(1f);
                    heard.Clear();
                    var screen = new GameObject("Finish").AddComponent<VictoryScreen>();
                    screen.Show(BossIds.MetalGoat, true, Result(grade), () => { });
                    FinishPlan plan = FinishPlan.For(VictoryScreen.LevelOf(grade), true, true);
                    if (skip)
                    {
                        while (screen.Clock < Mathf.Min(1f, plan.At(FinishCue.Grade) - 0.25f)) yield return null;
                        InputSystem.QueueStateEvent(keys, new KeyboardState(Key.J));
                        yield return null; yield return null;
                        InputSystem.QueueStateEvent(keys, new KeyboardState());
                    }
                    while (!screen.CanChoose) yield return null;
                    yield return null;
                    if (skip)
                    {
                        Assert.IsTrue(screen.Skipped);
                        Assert.AreEqual(1, Heard(AudioRoutes.Finish(FinishCue.Skipped, grade, 0)).Length, grade + " skipped");
                        Assert.IsEmpty(Heard(AudioRoutes.Finish(FinishCue.Grade, grade, 0)), grade + ": no second chord");
                    }
                    else
                    {
                        var wanted = plan.Beats.Where(b => b.Cue != FinishCue.Ready && b.Cue != FinishCue.Rain).Select(b => AudioRoutes.Finish(b.Cue, grade, b.Index));
                        CollectionAssert.AreEquivalent(wanted, Heard(AudioRoutes.FinishPrefix), grade.ToString());
                    }
                    Debug.Log($"FINISH HEARD {grade} skipped={skip}: {string.Join(" ", Heard(AudioRoutes.FinishPrefix))}");
                    Object.Destroy(screen.gameObject);
                    yield return null;
                }
        }

        // ---------------------------------------------------------------- a whole session, nothing repaired on the way

        private DuelResult result;
        private void OnDuel(string id, DuelResult r) => result = r;

        private IEnumerator Tap(Key key)
        {
            InputSystem.QueueStateEvent(keys, new KeyboardState(key));
            yield return null; yield return null;
            InputSystem.QueueStateEvent(keys, new KeyboardState());
            yield return null;
        }

        /// <summary>Beats the goat act by act, and reads his last words, until the real finishing screen is up.</summary>
        private IEnumerator Win(System.Action<VictoryScreen> use)
        {
            UiServices.Navigation.RetryBoss(BossIds.MetalGoat);
            EncounterDirector director = null;
            float end = Time.realtimeSinceStartup + 20f;
            while (director == null || director.State != EncounterState.Fighting)
            {
                Assert.Less(Time.realtimeSinceStartup, end, "the fight begins");
                yield return null;
                director = Object.FindFirstObjectByType<EncounterDirector>();
            }
            end = Time.realtimeSinceStartup + 200f;
            while (director.State != EncounterState.Victory)
            {
                Assert.Less(Time.realtimeSinceStartup, end, $"stuck in act {director.boss.Act}, {director.State}, {director.boss.State}");
                var funky = Object.FindFirstObjectByType<PlayerController>();
                funky.Vitals.RefillForEncounter();
                if (director.boss.Act == 3 && director.boss.State == BossState.Attacking)
                {
                    ChaseCourse hall = ((MetalGoatBoss)director.boss).chase;
                    funky.Carry(new Vector2(hall.WorldX(hall.length + 0.5f) - funky.transform.position.x, 0f));
                }
                director.boss.ReceiveHit(new DamageInfo { Amount = 80f, Source = funky.gameObject, Team = Team.Player, AttackId = "test" });
                Passage road = Object.FindFirstObjectByType<BossStages>()?.Under;
                InputSystem.QueueStateEvent(keys, road != null && road.kind == PassageKind.Run ? new KeyboardState(road.direction < 0 ? Key.A : Key.D) : new KeyboardState());
                yield return new WaitForSeconds(0.25f);
            }
            InputSystem.QueueStateEvent(keys, new KeyboardState());
            heard.Clear();
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (end = Time.realtimeSinceStartup + 40f; !screen.IsOpen;)
            {
                Assert.Less(Time.realtimeSinceStartup, end, "the finishing screen comes");
                yield return Tap(Key.Enter);
                for (float t = 0f; t < 0.35f && !screen.IsOpen; t += Time.unscaledDeltaTime) yield return null;
            }
            use(screen);
        }

        private IEnumerator BackToTheShrine(ResultScreen screen)
        {
            Assert.IsTrue(screen.CanChoose);
            float end = Time.realtimeSinceStartup + 20f;
            while (SceneManager.GetActiveScene().name != "Hub") { Assert.Less(Time.realtimeSinceStartup, end, "home"); yield return Tap(Key.Enter); yield return Wait(0.3f); }
            yield return Wait(1f);
        }

        /// <summary>Real duels with their real finishing screens. The first show is skipped, then he visits the closet, the wheel and the board, and wins again.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator APlayerNeverLosesTheFinishingScreens()
        {
            var state = new List<string>();
            Dictionary<string, int> start = RouterEars.All();
            void Same(string where)
            {
                state.Add(where + " " + RouterEars.OnFinish);
                Assert.AreEqual(1, RouterEars.OnFinish, where);
                CollectionAssert.AreEquivalent(start, RouterEars.All(), where);
            }
            GameEvents.DuelFinished += OnDuel;
            try
            {
                SceneManager.LoadScene("Hub");
                yield return Wait(1f);
                Same("Shrine");
                VictoryScreen screen = null;
                yield return Win(s => screen = s);
                Same("first finish");
                yield return Wait(0.8f);
                yield return Tap(Key.J);
                while (!screen.CanChoose) yield return null;
                yield return null;
                Assert.IsTrue(screen.Skipped);
                Assert.AreEqual(1, Heard(AudioRoutes.Finish(FinishCue.Open, result.Run.grade, 0)).Length);
                Assert.AreEqual(1, Heard(AudioRoutes.Finish(FinishCue.Skipped, result.Run.grade, 0)).Length);
                state.Add("[" + string.Join(" ", Heard(AudioRoutes.FinishPrefix)) + "]");
                yield return BackToTheShrine(screen);
                Same("home after the skip");

                var ui = Object.FindFirstObjectByType<ShrineUi>();
                ui.OpenCloset();
                yield return Wait(1f);
                ui.Closet.Close();
                yield return Wait(0.5f);
                Same("closet");
                ui.OpenKatanas();
                yield return Wait(1f);
                ui.Katanas.Browse(1);
                yield return Wait(1f);
                ui.Katanas.Close();
                yield return Wait(0.5f);
                Same("wheel");
                foreach (string scene in new[] { "LevelSelect", "MainMenu", "Hub", "LevelSelect" })
                {
                    if (!Application.CanStreamedLevelBeLoaded(scene)) { state.Add("(no scene " + scene + ")"); continue; }
                    SceneManager.LoadScene(scene);
                    yield return Wait(0.7f);
                    Same(scene);
                }

                yield return Win(s => screen = s);
                Same("second finish");
                while (!screen.CanChoose) yield return null;
                yield return null;
                Assert.IsFalse(screen.Skipped);
                FinishPlan plan = FinishPlan.For(VictoryScreen.LevelOf(result.Run.grade), false, result.NewBest || result.NewFastest);
                var wanted = plan.Beats.Where(b => b.Cue != FinishCue.Ready && b.Cue != FinishCue.Rain).Select(b => AudioRoutes.Finish(b.Cue, result.Run.grade, b.Index));
                CollectionAssert.AreEquivalent(wanted, Heard(AudioRoutes.FinishPrefix), "whole, grade " + result.Run.grade);
                state.Add("[" + string.Join(" ", Heard(AudioRoutes.FinishPrefix)) + "]");
                yield return BackToTheShrine(screen);
                Same("home again");
            }
            finally
            {
                GameEvents.DuelFinished -= OnDuel;
                Debug.Log("SESSION listeners to the finish: " + string.Join(", ", state));
            }
        }
    }
}

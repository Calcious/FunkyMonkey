using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>The whole tape with an automatic player, and proof that the saved game is the same byte for byte whatever happens in here.</summary>
    public class TutorialTests
    {
        private const string TracksKey = "tutorial.tracksDone";
        private string folder, save;
        private int tracksBefore;
        private Dictionary<string, byte[]> before;
        private TutorialDirector tape;
        private ScriptedPlayerInput input;
        private TapePilot pilot;
        private string warning = "";
        private float warningAt;
        private readonly HashSet<string> warned = new HashSet<string>();
        private readonly HashSet<int> acts = new HashSet<int>(), talked = new HashSet<int>();
        private void OnWarning(GameObject who, string id, float seconds) { if (warned.Add(id)) { warning = id; warningAt = Time.time + seconds * 0.75f; } }
        private List<string> stuck;   // the full run lists every track that cannot be finished

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Application.temporaryCachePath, "tutorial");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            Directory.CreateDirectory(folder);
            save = Path.Combine(folder, "save.json");
            tracksBefore = PlayerPrefs.GetInt(TracksKey, 0);
            PlayerPrefs.DeleteKey(TracksKey);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameEvents.BossTelegraph += OnWarning;
            warning = "";
            warned.Clear(); acts.Clear(); talked.Clear();
        }

        /// <summary>A game that has seen something: two rivals, another combo, a relic of its own.</summary>
        private void PlayABit()
        {
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.PunkRat);
            GameProgress.RecordVictory(BossIds.EmoOwl);
            GameProgress.SetMoveTech(MoveTechIds.Scurry);
            Remember();
        }

        private void Remember() => before = Files();
        private Dictionary<string, byte[]> Files() => Directory.GetFiles(folder).ToDictionary(f => f, File.ReadAllBytes);

        private void NothingChanged(string when)
        {
            Dictionary<string, byte[]> now = Files();
            CollectionAssert.AreEquivalent(before.Keys, now.Keys, when);
            foreach (string f in before.Keys) CollectionAssert.AreEqual(before[f], now[f], when + ": " + Path.GetFileName(f));
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.captureDeltaTime = 0f;
            GameEvents.BossTelegraph -= OnWarning;
            pilot?.Dispose();
            pilot = null;
            float end = Time.realtimeSinceStartup + 8f;
            while (RemixPerformance.Playing && Time.realtimeSinceStartup < end) yield return null;
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            PlayerPrefs.SetInt(TracksKey, tracksBefore);
            PlayerPrefs.Save();
        }

        private IEnumerator Enter()
        {
            SceneManager.LoadScene(TutorialDirector.SceneName);
            yield return null;
            yield return null;
            tape = Object.FindFirstObjectByType<TutorialDirector>();
            Assert.IsNotNull(tape);
            tape.Player.Input = input = new ScriptedPlayerInput();
            tape.Player.CriticalRoll = tape.Player.EchoRoll = () => 1f;
            Camera.main.aspect = 16f / 9f;
            pilot?.Dispose();
            pilot = new TapePilot(tape, input);
        }

        private IEnumerator Home()
        {
            tape.Leave(() => SceneManager.LoadScene("MainMenu"));
            yield return null;
            yield return null;
            Assert.IsFalse(GameProgress.IsSandbox, "the lent things stay in the room");
        }

        /// <summary>Clicks through what is said and does what is asked, until the condition holds.</summary>
        private IEnumerator Drive(Func<bool> until, float limit, bool pictures = false)
        {
            float end = Time.time + limit, spoke = 0f;
            string seen = "", shot = "";
            float shotAt = 0f;
            while (!until())
            {
                if (Time.time > end)
                {
                    string where = $"Stuck in {TutorialTape.Label(tape.TrackIndex)} {tape.Track?.Name}, step {tape.StepIndex} ({tape.Current?.Goal}), Funky at {(Vector2)tape.Player.transform.position} {tape.Player.State}, health {tape.Player.Vitals.Health}";
                    if (stuck == null) Assert.Fail(where);
                    stuck.Add(where);
                    yield return JourneyTests.Capture("TU_STUCK_" + TutorialTape.Label(tape.TrackIndex));
                    yield break;
                }
                if (tape.Playing && !UiScreen.BlocksGameplay) pilot.Tick(); else { input.Move = Vector2.zero; input.AttackHeld = false; }
                if (!tape.Playing && Time.time > spoke) { spoke = Time.time + 1f; if (!pictures || shot == "") UiSignals.DialogueAdvanced?.Invoke(); }
                if (tape.Ui.Loadout.IsOpen || tape.Ui.Relics.IsOpen) yield return UseTheMenu(pictures);
                if (pictures)
                {
                    string now = $"TU_{TutorialTape.Label(tape.TrackIndex)}_{tape.StepIndex}_{(tape.Playing ? "do" : "say")}";
                    if (now != seen) { seen = shot = now; shotAt = Time.time + (tape.Playing ? 0.45f : 1f); }
                    if (shot != "" && Time.time >= shotAt) { string name = shot; shot = ""; yield return JourneyTests.Capture(name); }
                }
                if (pictures && warning != "" && Time.time >= warningAt) { string w = warning; warning = ""; yield return JourneyTests.Capture("TU_W_" + w); }
                if (pictures && tape.Samurai != null && tape.Playing && acts.Add(tape.Samurai.Act)) { yield return new WaitForSeconds(0.4f); yield return JourneyTests.Capture("TU_ACT_" + tape.Samurai.Act); }
                if (pictures && !tape.Ui.Deck.ShowsCard && !tape.Playing && tape.StepIndex == 0 && tape.GetComponent<DialogueBox>().IsOpen && talked.Add(tape.TrackIndex)) { yield return new WaitForSeconds(2.5f); yield return JourneyTests.Capture("TU_TALK_" + TutorialTape.Label(tape.TrackIndex)); }
                yield return null;
            }
            input.Move = Vector2.zero;
        }

        private IEnumerator UseTheMenu(bool pictures)
        {
            yield return new WaitForSecondsRealtime(0.4f);
            if (pictures) yield return JourneyTests.Capture($"TU_{TutorialTape.Label(tape.TrackIndex)}_{tape.StepIndex}_menu");
            if (tape.Ui.Relics.IsOpen) UiServices.Relics.Toggle(RelicIds.Regeneration);
            else if (tape.StepIndex == 0) UiServices.Loadout.Assign(ComboSlot.Groove, MoveIds.IronCleaveRemix);
            else UiServices.Loadout.Randomize();
            yield return new WaitForSecondsRealtime(0.2f);
            if (pictures && tape.StepIndex == 0) yield return JourneyTests.Capture($"TU_{TutorialTape.Label(tape.TrackIndex)}_{tape.StepIndex}_chosen");
            tape.Ui.Loadout.Close();
            tape.Ui.Relics.Close();
            yield return null;
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator TheWholeTapeFromFrontToBack()
        {
            PlayABit();
            yield return Enter();
            Assert.IsTrue(GameProgress.IsSandbox);
            Assert.IsFalse(GameProgress.IsCleared(BossIds.PunkRat), "in here nobody is beaten yet");
            stuck = new List<string>();
            float started = Time.time;
            for (int i = 0; i < tape.Tracks.Length; i++)
            {
                int track = i;
                Assert.AreEqual(track, tape.TrackIndex);
                float from = Time.time;
                Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana, "a lent katana goes back before the next track");
                if (track == tape.Tracks.Length - 1 && AudioDirector.Instance != null && AudioDirector.Instance.CurrentMusic != null)
                {
                    yield return Drive(() => tape.Duelling, 60f, true);
                    yield return null;
                    Assert.AreEqual(AudioRoutes.TutorialDuelMusic, AudioDirector.Instance.CurrentMusic, "from the moment the gate opens");
                }
                yield return Drive(() => tape.TrackIndex > track || tape.Finished, track == tape.Tracks.Length - 1 ? 300f : 120f, true);
                if (tape.TrackIndex == track && !tape.Finished) { tape.Skip(); continue; }
                Debug.Log($"[tape] {TutorialTape.Label(track)} {tape.Tracks[track].Name}: {Time.time - from:0} s, rewinds so far {tape.Rewinds}");
                Assert.IsTrue(TutorialMemory.IsDone(track));
                Assert.IsTrue((tape.Player.State != PlayerState.Dead), "nobody falls in here");
                NothingChanged(tape.Tracks[track].Name);
            }
            Debug.Log($"[tape] all of it: {Time.time - started:0} s");
            List<string> all = stuck;
            stuck = null;
            Assert.IsEmpty(all, string.Join("\n", all));
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.IsTrue(tape.Ui.Ending.IsOpen);
            if (AudioDirector.Instance != null && AudioDirector.Instance.Library != null) Assert.AreEqual(AudioRoutes.TutorialMusic, AudioDirector.Instance.CurrentMusic, "the calm song under the grade");
            yield return JourneyTests.Capture("TU_Z_end");
            yield return Home();
            NothingChanged("after the end");
            Assert.IsTrue(GameProgress.IsCleared(BossIds.PunkRat));
            Assert.AreEqual(MoveTechIds.Scurry, GameProgress.EquippedMoveTech);
            NothingChanged("read again");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator LeavingInTheMiddleOfAnyTrackChangesNothing()
        {
            PlayABit();
            for (int i = 0; i < 12; i++)
            {
                yield return Enter();
                tape.Choose(i);
                float end = Time.time + 25f;
                float spoke = 0f;
                while (!tape.Playing)
                {
                    Assert.Less(Time.time, end, "track " + i + " never begins");
                    if (Time.time > spoke) { spoke = Time.time + 0.3f; UiSignals.DialogueAdvanced?.Invoke(); }
                    yield return null;
                }
                // Everything the game would write, all at once.
                UiServices.Loadout.Randomize();
                GameProgress.RecordVictory(BossIds.MetalGoat);
                GameProgress.RecordDuel(BossIds.MetalGoat, new DuelStats { seconds = 50f }, true, 100f);
                GameProgress.SetOutfit(OutfitIds.SaturdayNight);
                GameServices.WearKatana(KatanaIds.Goat);
                GameProgress.Save();
                NothingChanged("in track " + i);
                if (i % 2 == 0) yield return Home();
                else { SceneManager.LoadScene("MainMenu"); yield return null; yield return null; }   // the window is closed, or a load from outside
                Assert.IsFalse(GameProgress.IsSandbox);
                Assert.IsFalse(GameProgress.IsCleared(BossIds.MetalGoat));
                Assert.AreEqual(2, GameProgress.ClearedCount);
                NothingChanged("after track " + i);
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator AnErrorInTheMiddleChangesNothing()
        {
            PlayABit();
            yield return Enter();
            tape.Choose(1);
            bool thrown = false;
            void Break(GameObject who, string id, ComboSlot slot) { thrown = true; throw new InvalidOperationException("broken on purpose"); }
            GameEvents.PlayerAttackStarted += Break;
            LogAssert.Expect(LogType.Exception, new Regex("broken on purpose"));
            LogAssert.ignoreFailingMessages = true;
            yield return Drive(() => thrown, 40f);
            GameEvents.PlayerAttackStarted -= Break;
            GameProgress.Save();
            NothingChanged("right after the error");
            Object.Destroy(tape.gameObject);   // even without its director the room gives everything back
            yield return null;
            LogAssert.ignoreFailingMessages = false;
            Assert.IsFalse(GameProgress.IsSandbox);
            Assert.AreEqual(2, GameProgress.ClearedCount);
            NothingChanged("without the director");
            SceneManager.LoadScene("MainMenu");
            yield return null;
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator WithoutASaveThereIsStillNoneAndAnyTrackCanBeChosen()
        {
            Remember();
            Assert.IsEmpty(before);
            yield return Enter();
            Assert.AreEqual(0, tape.TrackIndex);
            tape.Skip();
            Assert.AreEqual(1, tape.TrackIndex);
            Assert.IsFalse(TutorialMemory.IsDone(0), "skipped is not done");
            tape.Choose(9);
            yield return Drive(() => tape.Playing, 25f);
            Assert.AreEqual(9, tape.TrackIndex);
            tape.Ui.Pause.Open();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(0f, Time.timeScale);
            yield return JourneyTests.Capture("TU_Y_pause");
            tape.Ui.Pause.Close();
            Assert.AreEqual(1f, Time.timeScale);
            tape.Choose(11);
            yield return Drive(() => tape.Playing, 25f);
            tape.Skip();
            yield return new WaitForSecondsRealtime(1f);
            Assert.IsTrue(tape.Finished);
            Assert.IsTrue(tape.Ui.Ending.IsOpen);
            yield return JourneyTests.Capture("TU_Z_end_new");
            Assert.IsEmpty(Files());
            yield return Home();
            Assert.IsEmpty(Files(), "still nothing to continue");
            Assert.IsFalse(GameProgress.HasSave);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator NobodyFallsTheTapeIsRewound()
        {
            PlayABit();
            yield return Enter();
            tape.Choose(2);
            yield return Drive(() => tape.Playing, 25f);
            float end = Time.time + 90f;
            tape.Player.Vitals.Spend(tape.Player.Vitals.Health - 4f);
            float spoke = 0f;
            while (tape.Rewinds == 0)   // stands there and takes it
            {
                Assert.Less(Time.time, end);
                float away = tape.Dummy.transform.position.x - tape.Player.transform.position.x;
                input.Move = tape.Playing && Mathf.Abs(away) > 1.5f ? new Vector2(Mathf.Sign(away), 0f) : Vector2.zero;
                yield return null;
            }
            input.Move = Vector2.zero;
            Assert.IsTrue((tape.Player.State != PlayerState.Dead));
            yield return new WaitForSeconds(0.4f);
            yield return JourneyTests.Capture("TU_X_rewind");
            yield return Drive(() => tape.Playing, 20f);
            Assert.AreEqual(tape.Player.Vitals.maxHealth, tape.Player.Vitals.Health);
            Assert.AreEqual(2, tape.TrackIndex);
            yield return Home();
            NothingChanged("after a rewind");
        }

        // ---------------------------------------------------------------- real buttons

        private Keyboard keyboard;
        private Gamepad pad;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;

        private void PlugIn()
        {
            background = InputSystem.settings.backgroundBehavior;
            editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>("TapeKeyboard");
            pad = InputSystem.AddDevice<Gamepad>("TapePad");
            keyboard.MakeCurrent();
            pad.MakeCurrent();
        }

        [TearDown]
        public void Unplug()
        {
            if (keyboard == null) return;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(pad);
            keyboard = null;
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
        }

        private IEnumerator Press(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return new WaitForSecondsRealtime(0.08f);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return new WaitForSecondsRealtime(0.12f);
        }

        private IEnumerator Press(GamepadButton button)
        {
            InputSystem.QueueStateEvent(pad, new GamepadState(button));
            yield return new WaitForSecondsRealtime(0.08f);
            InputSystem.QueueStateEvent(pad, new GamepadState());
            yield return new WaitForSecondsRealtime(0.12f);
        }

        private static string Lit()
        {
            UiTab[] lit = Object.FindObjectsByType<UiTab>(FindObjectsSortMode.None).Where(t => t.Focused).ToArray();
            Assert.AreEqual(1, lit.Length, "always exactly one tab is lit");
            return lit[0].Text;
        }

        private static IEnumerator Until(Func<bool> done, float limit, string what)
        {
            float end = Time.realtimeSinceStartup + limit;
            while (!done()) { if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out: " + what); yield return null; }
        }

        private static string Place => SceneManager.GetActiveScene().name;

        [UnityTest, Timeout(120000)]
        public IEnumerator KeysAndGamepadReachAllTenTabsAndStartTheTutorial()
        {
            string[] order = { "Continue", "Tutorial", "Records", "Options", "Controls", "Glossary", "Patch Notes", "Credits", "Quit", "New Game" };
            PlayABit();
            PlugIn();
            foreach (bool withPad in new[] { false, true })
            {
                SceneManager.LoadScene(GameServices.TitleScene);
                yield return null;
                yield return new WaitForSecondsRealtime(1f);
                Assert.AreEqual(order.Length, Object.FindObjectsByType<UiTab>(FindObjectsSortMode.None).Length);
                for (int i = 0; i < order.Length; i++)
                {
                    Assert.AreEqual(order[i], Lit(), withPad ? "gamepad" : "keyboard");
                    if (withPad) yield return Press(GamepadButton.DpadRight); else yield return Press(Key.RightArrow);
                }
                Assert.AreEqual(order[0], Lit(), "around the end");
                if (withPad) yield return Press(GamepadButton.DpadLeft); else yield return Press(Key.LeftArrow);
                Assert.AreEqual("New Game", Lit(), "and back");
                for (int i = 0; i < 2; i++) if (withPad) yield return Press(GamepadButton.DpadRight); else yield return Press(Key.RightArrow);
                Assert.AreEqual("Tutorial", Lit());
                Assert.AreEqual(withPad ? InputKind.Xbox : InputKind.KeyboardMouse, UiInput.Kind);
                if (withPad) yield return JourneyTests.Capture("T_1_menu_pad");
                if (withPad) yield return Press(GamepadButton.South); else yield return Press(Key.Enter);
                yield return Until(() => Place == TutorialDirector.SceneName, 12f, "the rehearsal room");
                yield return null;
                Assert.IsTrue(GameProgress.IsSandbox);
                if (withPad)
                {
                    tape = Object.FindFirstObjectByType<TutorialDirector>();
                    tape.Choose(8);   // the longest lines
                    float spoke = 0f;
                    yield return Until(() => { if (Time.time > spoke) { spoke = Time.time + 0.3f; UiSignals.DialogueAdvanced?.Invoke(); } return tape.Playing; }, 25f, "track B4");
                    yield return new WaitForSecondsRealtime(0.3f);
                    yield return JourneyTests.Capture("TU_PAD_B4");
                }
            }
            NothingChanged("after the menus");
        }

        private IEnumerator EndOfTheTape()
        {
            yield return Enter();
            tape.Choose(tape.Tracks.Length);
            yield return new WaitForSecondsRealtime(1.2f);
            Assert.IsTrue(tape.Ui.Ending.IsOpen);
        }

        private string LitButton() => Object.FindObjectsByType<UiButton>(FindObjectsSortMode.None).Single(b => b.Focused).Text;

        [UnityTest, Timeout(120000)]
        public IEnumerator ContinueAtTheEndLoadsTheUntouchedGame()
        {
            PlayABit();
            PlugIn();
            string[] combo = GameProgress.Loadout.ToArray();
            yield return EndOfTheTape();
            Assert.IsTrue(GameProgress.IsSandbox);
            Assert.AreEqual("Continue", LitButton());
            yield return Press(Key.Enter);
            yield return Until(() => Place == EncounterSession.ShrineScene, 12f, "the Shrine");
            yield return new WaitForSecondsRealtime(1f);
            Assert.IsFalse(GameProgress.IsSandbox);
            Assert.AreEqual(2, GameProgress.ClearedCount);
            Assert.IsTrue(GameProgress.IsCleared(BossIds.PunkRat));
            Assert.IsTrue(GameProgress.IsCleared(BossIds.EmoOwl));
            Assert.AreEqual(MoveTechIds.Scurry, GameProgress.EquippedMoveTech);
            CollectionAssert.AreEqual(combo, GameProgress.Loadout);
            NothingChanged("back in the Shrine");
        }

        [UnityTest, Timeout(180000)]
        public IEnumerator NewGameAtTheEndAsksFirstAndThenReallyStarts()
        {
            PlayABit();
            PlugIn();
            yield return EndOfTheTape();
            yield return Press(GamepadButton.DpadDown);
            Assert.AreEqual("New Game", LitButton());
            yield return Press(GamepadButton.South);
            yield return new WaitForSecondsRealtime(0.5f);
            yield return JourneyTests.Capture("TU_Z_sure");
            Assert.AreEqual("Keep it", LitButton(), "the safe answer is lit");
            yield return Press(GamepadButton.South);
            yield return new WaitForSecondsRealtime(1f);
            Assert.IsTrue(tape.Ui.Ending.IsOpen, "no: the choice is there again");
            Assert.AreEqual(TutorialDirector.SceneName, Place);
            NothingChanged("after no");

            yield return Press(GamepadButton.DpadDown);
            Assert.AreEqual("New Game", LitButton());
            yield return Press(GamepadButton.South);
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Press(GamepadButton.DpadLeft);
            Assert.AreEqual("Start over", LitButton());
            yield return Press(GamepadButton.South);
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.IsTrue(tape.GetComponent<StoryIntro>().IsOpen, "the story begins");
            NothingChanged("the old game is there until the story is over");
            float end = Time.realtimeSinceStartup + 60f;
            while (Place == TutorialDirector.SceneName) { Assert.Less(Time.realtimeSinceStartup, end, "the story never ends"); yield return Press(GamepadButton.South); }
            yield return Until(() => Place == EncounterSession.ShrineScene, 12f, "the Shrine");
            Assert.IsFalse(GameProgress.IsSandbox);
            Assert.AreEqual(0, GameProgress.ClearedCount);
            CollectionAssert.AreEqual(MoveIds.Starting, GameProgress.Loadout);
            Assert.IsTrue(GameProgress.HasSave);
        }
    }
}

using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>Tab and the View button with real devices: into the loadout and back, in the Shrine and in a duel.</summary>
    public class LoadoutKeyTests
    {
        private string save;
        private Func<bool> usual;
        private Keyboard keyboard;
        private Gamepad pad;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;
        private LoadoutScreen loadout;
        private PauseMenu pause;

        [SetUp]
        public void SetUp()
        {
            usual = ShrineGathering.CanEnter;
            ShrineGathering.CanEnter = () => true;
            save = Path.Combine(Application.temporaryCachePath, "loadout_key.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.EmoOwl);
            GameProgress.RememberGathering();
            background = InputSystem.settings.backgroundBehavior;
            editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>("LoadoutKeyboard");
            keyboard.MakeCurrent();
            pad = InputSystem.AddDevice<Gamepad>("LoadoutPad");
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(pad);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            ShrineGathering.CanEnter = usual;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static IEnumerator Until(Func<bool> done, float limit, string what)
        {
            for (float end = Time.realtimeSinceStartup + limit; !done() && Time.realtimeSinceStartup < end;) yield return null;
            Assert.IsTrue(done(), "Timed out: " + what);
        }

        private IEnumerator Press(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return new WaitForSecondsRealtime(0.25f);
        }

        private void Meet()
        {
            loadout = Object.FindFirstObjectByType<LoadoutScreen>();
            pause = Object.FindFirstObjectByType<PauseMenu>();
        }

        private bool ViewOnly => loadout.GetComponentsInChildren<PixelText>().Any(t => t.enabled && t.Text.StartsWith("View only"));

        [UnityTest, Timeout(60000)]
        public IEnumerator InTheShrineItOpensForChangesAndClosesAgain()
        {
            SceneManager.LoadScene("Hub");
            yield return null;
            yield return null;
            Meet();
            yield return new WaitForSecondsRealtime(1f);
            yield return Press(Key.LeftAlt, Key.Tab);
            Assert.IsFalse(loadout.IsOpen, "Alt+Tab only changes the window");
            yield return Press(Key.Tab);
            Assert.IsTrue(loadout.IsOpen && !pause.IsOpen);
            Assert.IsFalse(ViewOnly);
            Assert.AreEqual(0f, Time.timeScale);
            yield return Press(Key.Tab);
            Assert.IsFalse(loadout.IsOpen || pause.IsOpen);
            Assert.AreEqual(1f, Time.timeScale);
            yield return Press(Key.Tab);
            yield return Press(Key.Escape);
            Assert.IsFalse(loadout.IsOpen || pause.IsOpen, "Escape goes back to the game too, not to the pause menu");
            Assert.AreEqual(1f, Time.timeScale);

            // the View button of a pad does the same
            foreach (bool open in new[] { true, false })
            {
                InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.Select));
                yield return null;
                yield return null;
                InputSystem.QueueStateEvent(pad, new GamepadState());
                yield return new WaitForSecondsRealtime(0.25f);
                Assert.AreEqual(open, loadout.IsOpen);
                Assert.AreEqual(open ? 0f : 1f, Time.timeScale);
            }

            // from the pause menu it returns to the pause menu, and the game stays paused
            yield return Press(Key.Escape);
            yield return Press(Key.Tab);
            Assert.IsTrue(loadout.IsOpen && pause.IsOpen);
            yield return Press(Key.Tab);
            Assert.IsTrue(!loadout.IsOpen && pause.IsOpen);
            Assert.AreEqual(0f, Time.timeScale);
            yield return Press(Key.Escape);
            Assert.AreEqual(1f, Time.timeScale);

            // another menu keeps the key to itself
            var relics = Object.FindFirstObjectByType<RelicScreen>();
            relics.Show(false);
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Press(Key.Tab);
            Assert.IsTrue(relics.IsOpen && !loadout.IsOpen);
            relics.Close();
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator InADuelTheGameWaitsAndNothingCanBeChanged()
        {
            UiServices.Navigation.RetryBoss(BossIds.EmoOwl);
            yield return Until(() => Object.FindFirstObjectByType<EncounterDirector>() is { StartInArena: true }, 30f, "the duel");
            var director = Object.FindFirstObjectByType<EncounterDirector>();
            Meet();
            Object.FindFirstObjectByType<PlayerController>().Vitals.GrantSafety(1000f);
            for (float end = Time.realtimeSinceStartup + 40f; !director.boss.IsFighting && Time.realtimeSinceStartup < end;) { director.AdvanceDialogue(); yield return null; }
            Assert.IsTrue(director.boss.IsFighting);
            yield return Until(() => !UiScreen.BlocksGameplay && Time.timeScale == 1f, 5f, "nothing is open");
            yield return Press(Key.Tab);
            Assert.IsTrue(loadout.IsOpen && !pause.IsOpen);
            Assert.IsTrue(ViewOnly);
            Vector3 boss = director.boss.transform.position;
            float clock = Time.time;
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(clock, Time.time, "the game stands still");
            Assert.AreEqual(boss, director.boss.transform.position);
            yield return JourneyTests.Capture("loadout_key_duel");
            yield return Press(Key.Tab);
            Assert.IsFalse(loadout.IsOpen);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsTrue(director.boss.IsFighting, "and the duel goes on");
        }
    }
}

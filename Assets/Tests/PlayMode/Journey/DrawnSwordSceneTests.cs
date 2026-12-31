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
    /// <summary>Drawing and sheathing with the real buttons in the real Shrine and in a real duel, with menus, dialogue, a change of clothes and the win around it.</summary>
    public class DrawnSwordSceneTests
    {
        private string save;
        private Func<bool> usual;
        private PlayerController player;
        private SpriteAnimSet clothes;
        private Keyboard keyboard;
        private Gamepad pad;
        private Mouse mouse;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;
        private int clicks;

        [SetUp]
        public void SetUp()
        {
            usual = ShrineGathering.CanEnter;
            ShrineGathering.CanEnter = () => true;
            save = Path.Combine(Application.temporaryCachePath, "drawn_sword.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.EmoOwl);
            GameProgress.RememberGathering();
            background = InputSystem.settings.backgroundBehavior;
            editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>("SwordKeyboard");
            keyboard.MakeCurrent();
            pad = InputSystem.AddDevice<Gamepad>("SwordPad");
            mouse = InputSystem.AddDevice<Mouse>("SwordMouse");
            clicks = 0;
            GameEvents.SwordSheathed += Count;
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            GameEvents.SwordSheathed -= Count;
            if (clothes != null) Object.DestroyImmediate(clothes);
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(pad);
            InputSystem.RemoveDevice(mouse);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            ShrineGathering.CanEnter = usual;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private void Count(GameObject who) => clicks++;
        private string Clip => player.animator.Current;

        private static IEnumerator Until(Func<bool> done, float limit, string what)
        {
            for (float end = Time.realtimeSinceStartup + limit; !done() && Time.realtimeSinceStartup < end;) yield return null;
            Assert.IsTrue(done(), "Timed out: " + what);
        }

        private IEnumerator Middle()
        {
            InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Middle));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState());
            yield return new WaitForSecondsRealtime(0.1f);
        }

        private IEnumerator Stick()
        {
            InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.RightStick));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(pad, new GamepadState());
            yield return new WaitForSecondsRealtime(0.1f);
        }

        /// <summary>He is there and wears the clips of the drawn sword, also if they are not drawn yet.</summary>
        private void Meet()
        {
            player = Object.FindFirstObjectByType<PlayerController>();
            if (clothes != null) Object.DestroyImmediate(clothes);
            player.animator.Swap(clothes = SwordClips.Set());
        }

        private IEnumerator Visit()
        {
            SceneManager.LoadScene("Hub");
            yield return null;
            yield return null;
            Meet();
            yield return Until(() => player.State == PlayerState.Grounded && Clip == "idle", 5f, "he stands in the Shrine");
        }

        private IEnumerator Enter(string boss)
        {
            UiServices.Navigation.RetryBoss(boss);
            yield return Until(() => Object.FindFirstObjectByType<EncounterDirector>() is { StartInArena: true }, 30f, "the duel");
            Meet();
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator InTheShrineWithMouseAndPadButNotInAMenu()
        {
            yield return Visit();
            Assert.IsFalse(player.SwordOut);
            yield return Middle();
            Assert.IsTrue(player.SwordOut && player.IsFlourishing);
            Assert.AreEqual("flourish_funky", Clip);
            yield return JourneyTests.Capture("sword_flourish");
            yield return Until(() => !player.IsFlourishing, 4f, "the flourish ends");
            Assert.AreEqual("idle_drawn", Clip);
            yield return JourneyTests.Capture("sword_out");
            yield return Stick();
            Assert.IsFalse(player.SwordOut);
            yield return Until(() => clicks == 1, 3f, "the click");
            yield return Until(() => !player.IsFlourishing, 3f, "sheathed");

            var ui = Object.FindFirstObjectByType<ShrineUi>();
            ui.OpenLoadout();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.IsTrue(ui.Loadout.IsOpen);
            yield return Middle();
            yield return Stick();
            Assert.IsFalse(player.SwordOut, "not in a menu");
            ui.Loadout.Close();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.IsFalse(player.SwordOut, "nor when it closes");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator ThePauseMenuHoldsAFlourishAndSwallowsTheButton()
        {
            yield return Visit();
            yield return Middle();
            var pause = Object.FindFirstObjectByType<ShrineUi>().Pause;
            pause.Open();
            yield return null;
            Sprite shown = player.spriteRenderer.sprite;
            yield return Middle();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.AreSame(shown, player.spriteRenderer.sprite);
            Assert.IsTrue(player.IsFlourishing);
            pause.Close();
            yield return Until(() => !player.IsFlourishing, 5f, "it goes on");
            Assert.IsTrue(player.SwordOut);
            Assert.AreEqual("idle_drawn", Clip);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator AnotherKatanaOrOutfitInTheMiddleAndTheNextSceneStartsSheathed()
        {
            yield return Visit();
            yield return Middle();
            string owls = Katanas.All.First(k => k.Boss == BossIds.EmoOwl).Id;
            Assert.IsTrue(GameServices.WearKatana(owls));
            Assert.IsTrue(player.IsFlourishing, "the picture goes on with the new blade");
            SpriteAnimSet before = clothes;
            player.animator.Swap(clothes = SwordClips.Set());
            Object.DestroyImmediate(before);
            Assert.IsTrue(player.SwordOut);
            yield return Until(() => !player.IsFlourishing, 4f, "it ends as usual");
            Assert.AreEqual("idle_drawn", Clip, "and the twins are looked up in the new clothes");
            yield return Middle();
            yield return Until(() => !player.IsFlourishing, 4f, "sheathed");
            yield return Middle();
            Assert.AreEqual("flourish_owl", Clip);

            yield return Visit();
            Assert.IsFalse(player.SwordOut);
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator InADuelItComesOutWithTheFirstSwingAndGoesHomeWithTheWin()
        {
            yield return Enter(BossIds.PunkRat);
            var director = Object.FindFirstObjectByType<EncounterDirector>();
            while (director.State != EncounterState.Fighting)
            {
                if (director.State == EncounterState.Intro && player.State == PlayerState.Locked) yield return Middle();
                Assert.IsFalse(player.SwordOut, "not before the fight");
                yield return null;
            }
            // the button works here too
            yield return new WaitForSeconds(0.2f);
            player.Vitals.GrantSafety(1000f);   // the rat may not stagger him: that ends in the sheath
            yield return Until(() => player.State == PlayerState.Grounded, 5f, "he stands");
            yield return Stick();
            Assert.IsTrue(player.SwordOut);
            yield return Until(() => player.State == PlayerState.Grounded && !player.IsFlourishing, 8f, "back on his feet");
            for (int i = 0; i < 20 && player.SwordOut; i++) yield return Middle();
            Assert.IsFalse(player.SwordOut);

            InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
            yield return Until(() => player.State == PlayerState.Attacking, 5f, "a swing");
            InputSystem.QueueStateEvent(mouse, new MouseState());
            Assert.AreEqual("quick_draw", Clip);
            yield return Until(() => player.State == PlayerState.Grounded, 5f, "the swing is over");
            Assert.IsTrue(player.SwordOut);
            yield return JourneyTests.Capture("sword_duel");

            clicks = 0;
            float health = director.boss.Health;
            while (director.State != EncounterState.Victory)
            {
                director.boss.ReceiveHit(new DamageInfo { Amount = health, Source = player.gameObject, Team = Team.Player, AttackId = "test" });
                yield return new WaitForSeconds(0.1f);
            }
            float won = Time.time;
            yield return Until(() => PlayerController.IsClipOrTwin(Clip, "victory"), 3f, "he poses");
            Assert.IsTrue(player.SwordOut, "straight from the blade in his hand");
            yield return Until(() => !player.SwordOut, 3f, "the pose sheathes");
            Assert.AreEqual(1, clicks);
            Assert.Less(Time.time - won, director.victoryPause, "within the usual time");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TheControlsScreenHasRoomForTheRow()
        {
            yield return Visit();
            var screen = UiKit.Ensure<ControlsScreen>(new GameObject("Controls"));
            screen.Open();
            yield return new WaitForSecondsRealtime(0.6f);
            yield return JourneyTests.Capture("sword_controls");
            screen.Close();
            yield return new WaitForSecondsRealtime(0.4f);
            Object.Destroy(screen.gameObject);
        }
    }
}

using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>The katana rack of the real Shrine: what hangs there, the one show for new ones, and its screen.</summary>
    public class ShrineRackTests
    {
        private string save;
        private Func<bool> usual;
        private PlayerController player;
        private KatanaRack rack;
        private ShrineUi ui;
        private Keyboard keyboard;
        private Gamepad pad;
        private Mouse mouse;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;

        [SetUp]
        public void SetUp()
        {
            usual = ShrineGathering.CanEnter;
            ShrineGathering.CanEnter = () => true;
            save = Path.Combine(Application.temporaryCachePath, "rack.json");
            if (File.Exists(save)) File.Delete(save);
            Restart();
            GameProgress.NewGame();
            background = InputSystem.settings.backgroundBehavior;
            editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>("RackKeyboard");
            keyboard.MakeCurrent();
            pad = InputSystem.AddDevice<Gamepad>("RackPad");
            mouse = InputSystem.AddDevice<Mouse>("RackMouse");
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(pad);
            InputSystem.RemoveDevice(mouse);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            ShrineGathering.CanEnter = usual;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        /// <summary>The game is started again: everything comes from the file.</summary>
        private void Restart() => GameProgress.UseStore(new ProgressStore(save, save + ".none"));

        private static void Beat(int count)
        {
            foreach (string boss in Katanas.All.Where(k => k.Boss != null).Select(k => k.Boss).Take(count)) GameProgress.RecordVictory(boss);
            GameProgress.RememberGathering();   // the scene of the rivals is not the matter here
        }

        private IEnumerator Visit()
        {
            SceneManager.LoadScene("Hub");
            yield return null;
            yield return null;
            player = Object.FindFirstObjectByType<PlayerController>();
            rack = Object.FindFirstObjectByType<KatanaRack>();
            ui = Object.FindFirstObjectByType<ShrineUi>();
            player.Input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
        }

        private IEnumerator StepUp(float aside = 0f)
        {
            player.transform.position = new Vector3(rack.transform.position.x + aside, 0.05f);
            yield return new WaitForSeconds(0.3f);
        }

        /// <summary>What a click at this point of the screen would go to, asked the way the event system asks it.</summary>
        private static GameObject Met(Vector2 at)
        {
            var hits = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count == 0 ? null : ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
        }

        /// <summary>A click of a real mouse device: it goes through the input module and the canvas.</summary>
        private IEnumerator Click(Vector2 at)
        {
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at }.WithButton(MouseButton.Left));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            yield return null;
            yield return null;
        }

        private IEnumerator Press(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return new WaitForSecondsRealtime(0.1f);
        }

        private IEnumerator Press(GamepadButton button)
        {
            InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(button));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(pad, new GamepadState());
            yield return new WaitForSecondsRealtime(0.1f);
        }

        /// <param name="beaten">Bosses, not katanas: Funky's own is always there.</param>
        [UnityTest, Timeout(60000)]
        public IEnumerator ItShowsWhatHeOwnsAndNewOnesArriveOnce([Values(0, 4, 9)] int beaten)
        {
            Beat(beaten);
            yield return Visit();
            Assert.AreEqual(1, rack.Hanging, "only his own before he has walked up");
            Assert.AreEqual(beaten, rack.Waiting);
            yield return StepUp(-2.6f);
            if (beaten > 0) yield return JourneyTests.Capture($"katana_arrival_{beaten + 1}");
            yield return new WaitForSeconds(2.5f);
            Assert.AreEqual(beaten + 1, rack.Hanging);
            Assert.AreEqual(0, rack.Waiting);
            Assert.AreEqual(beaten > 0 ? 1 : 0, rack.Arrivals, "one show for all");
            Assert.AreEqual(10, rack.GetComponentsInChildren<SpriteRenderer>().Count(r => r.name == "Blade" && r.enabled && r.sprite != null), "a missing one leaves its outline");
            yield return JourneyTests.Capture($"katana_room_{beaten + 1}");

            Restart();
            yield return Visit();
            Assert.AreEqual(beaten + 1, rack.Hanging, "they hang there from the start now");
            yield return StepUp();
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(0, rack.Arrivals, "never a second time");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TheNextOneArrivesAlone()
        {
            Beat(2);
            yield return Visit();
            yield return StepUp();
            yield return new WaitForSeconds(2f);
            Beat(3);
            yield return Visit();
            Assert.AreEqual(3, rack.Hanging);
            Assert.AreEqual(1, rack.Waiting);
            yield return StepUp();
            Assert.AreEqual(4, rack.Hanging);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TheWheelTurnsWithTheChoiceAndTheChoiceSurvivesARestart()
        {
            Beat(4);
            yield return Visit();
            yield return StepUp(-3f);
            yield return new WaitForSeconds(2f);
            yield return StepUp(-2.4f);
            Assert.AreEqual(ShrineSpotKind.Katanas, ShrineSpot.Current?.kind);
            int turns = 0, settled = 0, taken = 0, refused = 0;
            void Turned(int way) => turns++;
            void Stood(Katana k) => settled++;
            void Took(Katana k) => taken++;
            void No(Katana k) => refused++;
            KatanaRack.Turning += Turned;
            KatanaRack.Settled += Stood;
            KatanaRack.Taken += Took;
            KatanaRack.Refused += No;
            try
            {
                ShrineSpot.Current.Use();
                yield return new WaitForSecondsRealtime(1.5f);
                KatanaScreen screen = ui.Katanas;
                Assert.IsTrue(screen.IsOpen && rack.InUse);
                Assert.AreEqual(KatanaIds.Funky, screen.Shown.Id, "opens at the one he wears");
                Assert.AreEqual(Katanas.All[0], rack.Chosen);
                Assert.AreEqual(rack.transform.position.x + rack.standAt, player.transform.position.x, 0.4f, "he stepped up to it");
                Assert.AreEqual(1f, player.Facing);
                Camera camera = Camera.main;
                Assert.Less(Mathf.Abs(camera.transform.position.x - (rack.transform.position.x + rack.viewAt)), 0.2f, "the view makes room for the plate");
                float half = camera.orthographicSize * camera.aspect, plate = (UiLayout.Katana.Plate.Right / 640f * 2f - 1f) * half + camera.transform.position.x;
                Assert.Less(plate, rack.Middle.x - 4.5f, "the plate leaves the wheel free");
                Assert.Less(rack.Middle.x + 4.6f, camera.transform.position.x + half);
                yield return JourneyTests.Capture("katana_screen_worn");

                yield return Press(Key.D);
                Assert.AreEqual(Katanas.All[1], screen.Shown, "keyboard");
                Assert.AreEqual(Katanas.All[1], rack.Chosen);
                Assert.IsFalse(rack.Resting, "it is on its way");
                yield return JourneyTests.Capture("katana_wheel_turning");
                yield return Until(() => rack.Resting, "the first turn");
                yield return Press(GamepadButton.DpadRight);
                Assert.AreEqual(Katanas.All[2], screen.Shown, "gamepad");
                yield return Until(() => rack.Resting, "the second turn");
                yield return new WaitForSecondsRealtime(0.3f);
                Assert.AreEqual(2, turns);
                Assert.AreEqual(2, settled);
                yield return JourneyTests.Capture("katana_screen_owned");
                yield return Press(GamepadButton.South);
                Assert.AreEqual(Katanas.All[2].Id, GameProgress.Katana, "equipped");
                Assert.AreEqual(1, taken);
                yield return JourneyTests.Capture("katana_screen_taken");
                yield return new WaitForSecondsRealtime(0.7f);

                // The mouse: every katana of the wheel, wherever it is now. First that the pointer really reaches them all, blade and hilt.
                UiPoint point = screen.GetComponentInChildren<UiPoint>();
                foreach (Katana k in Katanas.All)
                {
                    Transform hung = rack.transform.Find("Katana " + k.Art);
                    foreach (float along in new[] { -1f, 0f, 1f })
                        Assert.AreEqual(point.gameObject, Met(camera.WorldToScreenPoint(hung.position + hung.right * along)), "nothing lies in front of " + k.Name + " at " + along);
                }
                Assert.AreNotEqual(point.gameObject, Met(camera.WorldToScreenPoint(new Vector3(plate - 3f, rack.Middle.y, 0f))), "the plate is not the wheel");
                foreach (int k in new[] { 4, 3, 7, 0 })
                {
                    Transform blade = rack.transform.Find("Katana " + Katanas.All[k].Art);
                    yield return Click(camera.WorldToScreenPoint(blade.position));
                    Assert.AreEqual(Katanas.All[k], screen.Shown, "mouse on " + k);
                    yield return Until(() => rack.Resting, "the turn to " + k);
                    Assert.AreEqual(rack.Middle.x, blade.position.x, 0.02f, "it hangs straight down");
                    Assert.Less(blade.position.y, rack.Middle.y);
                }
                yield return Press(Key.A);
                Assert.AreEqual(Katanas.All[9], screen.Shown, "round the end");
                screen.Equip();
                yield return Press(Key.Enter);
                Assert.AreEqual(Katanas.All[2].Id, GameProgress.Katana, "a locked one cannot be worn");
                Assert.AreEqual(2, refused, "by code and by key");
                yield return Until(() => rack.Resting, "the last turn");
                yield return new WaitForSecondsRealtime(0.3f);
                yield return JourneyTests.Capture("katana_screen_locked");

                yield return Press(Key.Escape);
                yield return Until(() => !screen.IsOpen && rack.Resting, "closing");
                Assert.AreEqual(Katanas.All[2], rack.Chosen, "back to the one he wears");
                Assert.IsTrue(player.IsStanding, "he can move again");
                yield return new WaitForSeconds(1f);
                Assert.Less(Mathf.Abs(camera.transform.position.x - player.transform.position.x), 1f, "the view is with him again");
            }
            finally
            {
                KatanaRack.Turning -= Turned;
                KatanaRack.Settled -= Stood;
                KatanaRack.Taken -= Took;
                KatanaRack.Refused -= No;
            }

            Restart();
            Assert.AreEqual(Katanas.All[2].Id, GameProgress.Katana);
            yield return Visit();
            Assert.AreEqual(Katanas.All[2], rack.Chosen);
            ui.OpenKatanas();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(Katanas.All[2], ui.Katanas.Shown);
        }

        /// <summary>Hammering on the key: the plate and the wheel end at the same katana, soon.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator QuickPressesNeverLeaveTheWheelBehind()
        {
            yield return Visit();
            ui.OpenKatanas();
            yield return new WaitForSecondsRealtime(0.6f);
            for (int i = 0; i < 13; i++) { ui.Katanas.Browse(1); yield return null; }
            Assert.AreEqual(Katanas.All[3], ui.Katanas.Shown);
            float start = Time.realtimeSinceStartup;
            yield return Until(() => rack.Resting, "rest");
            Assert.Less(Time.realtimeSinceStartup - start, 1.5f);
            Assert.AreEqual(Katanas.All[3], rack.Chosen);
            // Closed in the middle of a turn, nothing stays locked.
            ui.Katanas.Browse(1);
            ui.Katanas.Close();
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(player.IsStanding);
            Assert.IsFalse(rack.InUse);
        }

        /// <summary>Three views side by side are the whole room: for the review, and nothing may stand in the way of anything.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator EveryDeviceHasFloorOfItsOwn()
        {
            Beat(5);
            yield return Visit();
            Assert.IsTrue(rack.pictures.HasBlades && rack.pictures.HasLight);
            float before = float.NegativeInfinity;
            foreach (ShrineSpot spot in Object.FindObjectsByType<ShrineSpot>(FindObjectsSortMode.None).OrderBy(s => s.transform.position.x))
            {
                Bounds area = spot.GetComponent<BoxCollider2D>().bounds;
                Assert.GreaterOrEqual(area.min.x, before - 0.01f, spot.kind + " begins where another still speaks");
                before = area.max.x;
            }
            foreach (float x in new[] { 10f, 30f, 50f })
            {
                player.transform.position = new Vector3(x, 0.05f);
                yield return new WaitForSeconds(3f);
                yield return JourneyTests.Capture("katana_whole_" + (int)x);
            }
        }

        /// <summary>Ten presses, fifteen in a second, one picture for every twelfth of a second.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator TenQuickPressesOnFilm()
        {
            Beat(9);
            yield return Visit();
            yield return StepUp(-2.6f);
            yield return new WaitForSeconds(2.5f);
            ui.OpenKatanas();
            yield return new WaitForSecondsRealtime(1.2f);
            float step = 0f, last = rack.Position;
            rack.Clock = () => step;
            for (int frame = 0; frame < 75; frame++)
            {
                if (frame % 4 == 0 && frame < 40) ui.Katanas.Browse(1);
                step = 1f / 60f;
                yield return null;
                step = 0f;
                if (!rack.Resting && frame < 40) Assert.GreaterOrEqual(rack.Position, last, "it never turns back while he presses on");
                last = rack.Position;
                if (frame % 5 == 4) yield return JourneyTests.Capture($"katana_film_{frame / 5:00}");
            }
            Assert.IsTrue(rack.Resting, "at rest half a second after the last press");
            Assert.AreEqual(Katanas.All[0], rack.Chosen, "once around");
        }

        /// <summary>The moon steps aside at the wheel and nowhere else.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator TheSkyOnlyDriftsAtTheWheel()
        {
            Beat(9);
            yield return Visit();
            SkyDrift sky = Object.FindFirstObjectByType<SkyDrift>();
            Assert.AreEqual(1f, sky.Share(rack.transform.position.x));
            foreach (ShrineSpotKind kind in new[] { ShrineSpotKind.Loadout, ShrineSpotKind.Music, ShrineSpotKind.Relics, ShrineSpotKind.Rematch, ShrineSpotKind.Mantis }) Assert.AreEqual(0f, sky.Share(JourneyTests.SpotX(kind)), kind.ToString());
            var picture = sky.GetComponent<SpriteRenderer>();
            for (float x = 10f; x <= 76f; x += 3f)
            {
                player.transform.position = new Vector3(x, 0.05f);
                yield return new WaitForSeconds(0.05f);
                Object.FindFirstObjectByType<ArenaCamera>().Snap();
                yield return null;
                yield return null;
                float half = Camera.main.orthographicSize * Camera.main.aspect, at = Camera.main.transform.position.x;
                Assert.LessOrEqual(picture.bounds.min.x, at - half, "sky on the left at " + x);
                Assert.GreaterOrEqual(picture.bounds.max.x, at + half, "sky on the right at " + x);
            }
        }

        private static IEnumerator Until(Func<bool> done, string what)
        {
            float end = Time.realtimeSinceStartup + 5f;
            while (!done()) { if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out: " + what); yield return null; }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TheClosetNamesTheBonusOfEveryOutfit()
        {
            yield return Visit();
            ui.OpenCloset();
            yield return new WaitForSecondsRealtime(0.6f);
            for (int i = 0; i < OutfitIds.All.Length; i++)
            {
                string bonus = OutfitBonuses.Find(OutfitIds.All[i])?.Bonus;
                Assert.IsFalse(string.IsNullOrEmpty(bonus), OutfitIds.All[i]);
                PixelText line = ui.Closet.GetComponentsInChildren<PixelText>().FirstOrDefault(t => t.Text == bonus);
                Assert.IsNotNull(line, OutfitIds.All[i] + " locked or not");
                if (i < 2) yield return JourneyTests.Capture("katana_closet_" + i);
                yield return Press(Key.D);
            }
        }
    }
}

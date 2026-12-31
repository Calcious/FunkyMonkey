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
            Assert.AreEqual(9, rack.GetComponentsInChildren<SpriteRenderer>().Count(r => r.name == "Blade" && r.enabled && r.sprite != null), "a missing one leaves its outline, and one is in his hand");
            Assert.IsTrue(Seen(0, "Hologram"), "its place is light");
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
                Assert.AreEqual(5.625f / 2f, camera.orthographicSize, 0.001f, "twice as near");
                Assert.IsTrue(rack.CloseUp && rack.IsNear);
                Assert.Less(Vector2.Distance(camera.transform.position, (Vector2)rack.transform.position + rack.viewAt), 0.01f, "the view makes room for the plate");
                Assert.Less(player.transform.position.x + 0.6f, rack.Middle.x - 0.2f, "he does not hide the chosen one");
                float half = camera.orthographicSize * camera.aspect, plate = (UiLayout.Katana.Plate.Right / 640f * 2f - 1f) * half + camera.transform.position.x;
                Assert.Less(plate, rack.Middle.x - 2.2f, "the plate leaves the wheel free");
                Assert.Less(rack.Middle.x + 2.3f, camera.transform.position.x + half);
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
                yield return new WaitForSeconds(0.25f);
                yield return JourneyTests.Capture("katana_screen_taken");
                yield return new WaitForSecondsRealtime(0.7f);

                // The mouse: every katana of the wheel, wherever it is now. First that the pointer really reaches them all, blade and hilt.
                UiPoint point = screen.GetComponentInChildren<UiPoint>();
                foreach (Katana k in Katanas.All)
                {
                    Transform hung = rack.transform.Find("Katana " + k.Art);
                    foreach (float along in new[] { -0.6f, 0f, 0.6f })
                        Assert.AreEqual(point.gameObject, Met(camera.WorldToScreenPoint(hung.position + hung.right * along)), "nothing lies in front of " + k.Name + " at " + along);
                }
                Assert.AreNotEqual(point.gameObject, Met(camera.WorldToScreenPoint(new Vector3(plate - 1.5f, rack.Middle.y, 0f))), "the plate is not the wheel");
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
        [UnityTest, Timeout(60000), Category("Quiet")]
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

        /// <summary>He walks to the right until the wall stops him: the wall, the view and the gate are where they belong, and the picture of the wall stays out of sight.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator TheHomeAreaEndsWithoutARim()
        {
            GameProgress.RecordVictory(Katanas.All[1].Boss);
            yield return Visit();
            yield return StepUp(2.4f);
            ((ScriptedPlayerInput)player.Input).Move = Vector2.right;
            yield return new WaitForSeconds(4f);
            float stopped = player.GetComponentsInChildren<Collider2D>().Where(c => !c.isTrigger && c.enabled).Max(c => c.bounds.max.x);
            Assert.AreEqual(60f, stopped, 0.1f, "the wall stops him where it always did, less the small gap he keeps");
            Camera camera = Camera.main;
            float edge = camera.transform.position.x + camera.orthographicSize * camera.aspect;
            Assert.AreEqual(60f, edge, 0.04f, "the view ends with the home area");
            Assert.AreEqual(56.5f, GameObject.Find("venture_gate").transform.position.x, 0.01f, "the gate");
            float wall = GameObject.Find("home_wall").transform.position.x;
            Assert.AreEqual(60.75f, wall, 0.01f, "its picture starts a quarter of a unit after its own edge, so just past the view");
            ((ScriptedPlayerInput)player.Input).Move = Vector2.zero;
            yield return new WaitForSeconds(1f);
            yield return JourneyTests.Capture("home_right_edge");
        }

        /// <summary>Everything Leave has to give back.</summary>
        private string State()
        {
            Camera camera = Camera.main;
            var view = camera.GetComponent<ArenaCamera>();
            var pixels = camera.GetComponent("PixelPerfectCamera") as Behaviour;   // by name: the tests do not reference the render pipeline
            string huds = string.Join(" ", Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.isRootCanvas && c.enabled && c.name != "SaveToast" && c.name != "AreaTitleCard").Select(c => c.name).OrderBy(n => n));
            return $"size {camera.orthographicSize:0.000} turned {camera.transform.eulerAngles.z:0.0} staged {view.IsStaged} lead {view.Lead} pixels {pixels != null && pixels.enabled} time {Time.timeScale} {player.State} led {player.Led} protected {player.Vitals.IsProtected} huds {huds}";
        }

        private IEnumerator Open(float aside)
        {
            yield return StepUp(aside);
            yield return Until(() => ShrineSpot.Current != null && ShrineSpot.Current.kind == ShrineSpotKind.Katanas, "the spot at " + aside);
            ShrineSpot.Current.Use();
        }

        /// <summary>He can step away at any moment, and the Shrine is as it was: camera, control, screens, wheel.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator HeCanLeaveAtAnyMoment([Values(0f, 0.2f, 0.44f, 0.6f, 1.6f)] float after, [Values(-2.6f, 2.4f)] float aside)
        {
            Beat(4);
            yield return Visit();
            yield return StepUp(aside);
            yield return new WaitForSeconds(2.5f);
            string before = State();
            yield return Open(aside);
            yield return null;
            ui.Katanas.Browse(1);   // a press while the camera is still on its way
            Assert.AreEqual(Katanas.All[1], rack.Chosen, "it counts");
            if (after > 0f) yield return new WaitForSeconds(after);
            ui.Katanas.Equip();
            Assert.AreEqual(Katanas.All[1], rack.InHand);
            yield return null;
            ui.Katanas.Close();   // with two swords in the air
            Assert.IsFalse(rack.InUse);
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(before, State());
            Assert.IsFalse(rack.CloseUp);
            Assert.IsTrue(rack.Resting && rack.Chosen == Katanas.All[1], "the wheel is home, at the new one");
            Assert.IsTrue(Seen(1, "Hologram") && !Seen(1, "Blade") && Seen(0, "Blade") && !Seen(0, "Hologram"), "his place is light, the old one is back");
            Assert.AreEqual(rack.transform.Find("Katana funky").position, rack.transform.Find("Katana funky/Blade").position, "at home");
            float x = player.transform.position.x;
            ((ScriptedPlayerInput)player.Input).Move = Vector2.left;
            yield return new WaitForSeconds(0.4f);
            Assert.Less(player.transform.position.x, x - 0.5f, "he walks");
        }

        private bool Seen(int katana, string part) => rack.transform.Find("Katana " + Katanas.All[katana].Art + "/" + part).GetComponent<SpriteRenderer>().enabled;

        /// <summary>Paused while the camera returns, opened again on its way back, and left with the whole scene.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator PauseReopeningAndASceneChangeLeaveNothingBehind()
        {
            Beat(4);
            yield return Visit();
            yield return StepUp(-2.6f);
            yield return new WaitForSeconds(2.5f);
            string before = State();
            yield return Open(-2.6f);
            yield return new WaitForSeconds(1.2f);
            Assert.IsTrue(rack.CloseUp && rack.IsNear);
            ui.Katanas.Close();
            yield return null;
            yield return null;
            ui.Pause.Open();
            yield return new WaitForSecondsRealtime(0.5f);
            ui.Pause.Close();
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(before, State(), "after a pause");

            yield return Open(rack.standAt);
            yield return new WaitForSeconds(1.2f);
            ui.Katanas.Close();
            yield return new WaitForSeconds(0.15f);
            ui.OpenKatanas();
            yield return null;
            Assert.Less(Camera.main.orthographicSize, 5f, "from where it was, no jump");
            yield return new WaitForSeconds(1.2f);
            Assert.IsTrue(rack.CloseUp && rack.IsNear);
            Assert.AreEqual(5.625f / 2f, Camera.main.orthographicSize, 0.001f);
            ui.Katanas.Equip();

            yield return Visit();   // the scene goes while he stands there
            yield return StepUp(-2.6f);
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(before, State(), "in a new scene");
            Assert.IsFalse(rack.InUse || rack.CloseUp);
        }

        /// <summary>A loadout may bring another katana while the wheel only stands there.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator TheWheelFollowsAChangeMadeElsewhere()
        {
            Beat(4);
            yield return Visit();
            yield return StepUp(-2.6f);
            yield return new WaitForSeconds(2.5f);
            KatanaShelf.Current.Wear(Katanas.All[3].Id);
            yield return null;
            Assert.IsTrue(rack.Resting && rack.Chosen == Katanas.All[3] && rack.InHand == Katanas.All[3]);
            Assert.IsTrue(Seen(3, "Hologram") && !Seen(3, "Blade") && Seen(0, "Blade"));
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

using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// Plays the real scenes with a simulated keyboard, start to finish, on a throwaway save.
    /// Screenshots go to Logs/shots/play when a graphics device is available.
    /// </summary>
    public class JourneyTests
    {
        private Keyboard keyboard;
        private string folder;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;

        private IDisposable options;

        [SetUp]
        public void SetUp()
        {
            options = SharedState.KeepOptions();
            folder = Path.Combine(Application.temporaryCachePath, "journey_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            GameProgress.UseStore(new ProgressStore(Path.Combine(folder, "progress.json"), Path.Combine(folder, "none.json")));
            background = InputSystem.settings.backgroundBehavior;
            editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>("JourneyKeyboard");
            keyboard.MakeCurrent();
            SceneManager.sceneLoaded += Widescreen;
        }

        [TearDown]
        public void TearDown()
        {
            options.Dispose();
            SceneManager.sceneLoaded -= Widescreen;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            Directory.Delete(folder, true);
        }

        [UnityTest, Timeout(170000)]
        public IEnumerator TitleToVictoryAndBack()
        {
            SceneManager.LoadScene("MainMenu");
            yield return Seconds(1f);
            yield return Shot("01_title");
            yield return Tap(Key.Enter);
            yield return Seconds(0.8f);
            yield return Shot("02_story");
            yield return TapUntil(Key.Enter, () => Scene("Hub"), 20f, "New Game should reach the Shrine");
            yield return Seconds(1.6f);
            yield return Shot("03_shrine");
            Assert.That(GameProgress.HasSave, "New Game should save");

            // Loadout altar at x = 6
            yield return Walk(6f);
            yield return Tap(Key.E);
            yield return Seconds(0.4f);
            Assert.That(UnityEngine.Object.FindFirstObjectByType<LoadoutScreen>().IsOpen, "Interact at the altar should open the loadout");
            yield return Shot("04_loadout");
            yield return Tap(Key.Escape);
            yield return Seconds(0.3f);
            Assert.That(!UiScreen.BlocksGameplay, "Escape should close the loadout");

            yield return Tap(Key.Escape);
            yield return Seconds(0.3f);
            Assert.That(Time.timeScale, Is.EqualTo(0f), "Escape should pause");
            yield return Shot("05_pause");
            yield return Tap(Key.Escape);
            yield return Seconds(0.3f);
            Assert.That(Time.timeScale, Is.EqualTo(1f), "Escape should resume");

            // To the Venture gate, wherever the room has it
            yield return Walk(SpotX(ShrineSpotKind.Venture));
            yield return Shot("06_venture");
            yield return Tap(Key.E);
            yield return Until(() => Scene("LevelSelect"), 12f, "The Venture gate should open boss select");
            yield return Seconds(1.6f);
            yield return Shot("07_boss_select");
            yield return TapUntil(Key.Enter, () => Scene("Metal"), 12f, "Choosing Metal Goat should load the encounter");
            yield return Seconds(1.6f);
            yield return Shot("08_lounge");

            var director = UnityEngine.Object.FindFirstObjectByType<EncounterDirector>();
            Hold(Key.D);
            yield return Until(() => director.State == EncounterState.GateOpening, 10f, "Walking right should reach the gate");
            yield return Seconds(0.8f);
            yield return Shot("09_gate");
            yield return Until(() => director.State == EncounterState.Intro, 12f, "Walking on should enter the arena");
            Release();
            yield return Seconds(1.2f);
            yield return Shot("10_intro");
            yield return TapUntil(Key.Enter, () => director.State == EncounterState.Fighting, 25f, "Dialogue should lead to the fight");

            // Real sword hits first
            float before = director.boss.Health;
            Transform player = Player().transform;
            float limit = Time.time + 15f;
            int shot = 0;
            while (director.boss.Health >= before && Time.time < limit)
            {
                float gap = director.boss.transform.position.x - player.position.x;
                if (Mathf.Abs(gap) > 1.8f) Hold(gap > 0f ? Key.D : Key.A); else yield return Tap(Key.J);
                yield return null;
            }
            Release();
            Assert.That(director.boss.Health, Is.LessThan(before), "Attacks should hurt the boss");
            for (int i = 0; i < 14; i++)
            {
                yield return Tap(Key.J);
                yield return Seconds(0.12f);
                if (i % 4 == 1 && shot < 4) yield return Shot("11_fight_" + shot++);
            }

            // Then finish quickly; the player is topped up so the result does not depend on luck
            float end = Time.time + 110f;
            bool sawActTwo = false;
            while (director.State != EncounterState.Victory && Time.time < end)
            {
                Player().Vitals.RefillForEncounter();
                if (director.boss.Act == 3 && director.boss.State == BossState.Attacking)
                {
                    // To the end of the hallway at once; FiveActTests runs the chase for real.
                    ChaseCourse hall = ((MetalGoatBoss)director.boss).chase;
                    Player().Carry(new Vector2(hall.WorldX(hall.length + 0.5f) - Player().transform.position.x, 0f));
                }
                if (director.State == EncounterState.PhaseTransition && !sawActTwo)
                {
                    sawActTwo = true;
                    yield return Seconds(0.8f);
                    yield return Shot("12_act_two");
                }
                director.boss.ReceiveHit(new DamageInfo { Amount = 40f, Source = Player().gameObject, Team = Team.Player, AttackId = "test" });
                // Where a wall broke, he has to run through by himself.
                Passage road = UnityEngine.Object.FindFirstObjectByType<BossStages>()?.Under;
                if (road != null && road.kind == PassageKind.Run) Hold(road.direction < 0 ? Key.A : Key.D); else Release();
                yield return Seconds(0.25f);
            }
            Release();
            if (director.State != EncounterState.Victory)
            {
                BossStages where = UnityEngine.Object.FindFirstObjectByType<BossStages>();
                yield return Shot("12_stuck");
                Assert.Fail($"Stuck in act {director.boss.Act}, {director.boss.State}, busy {where.Busy}, on {where.Under}, Funky {Player().transform.position} {Player().State}, boss {director.boss.Position}");
            }
            Assert.That(sawActTwo, "Act 2 should happen");
            Assert.That(((MetalGoatBoss)director.boss).hazards != null, "The goat needs its projectiles");
            Assert.That(GameProgress.IsCleared(BossIds.MetalGoat), "Victory should be saved");
            yield return Seconds(1f);
            yield return Shot("13_victory");
            yield return TapUntil(Key.Enter, () => { VictoryScreen v = UnityEngine.Object.FindFirstObjectByType<VictoryScreen>(); return v != null && v.IsOpen; }, 30f, "The victory screen should appear");
            yield return ShowOver(UnityEngine.Object.FindFirstObjectByType<VictoryScreen>());
            yield return Shot("14_result");
            yield return TapUntil(Key.Enter, () => Scene("Hub"), 15f, "The result should return to the Shrine");

            // The clear survives a reload from disk and shows on the board
            GameProgress.Continue();
            Assert.That(GameProgress.ClearedCount, Is.EqualTo(1));
            SceneManager.LoadScene("LevelSelect");
            yield return Seconds(1f);
            yield return Shot("15_board_cleared");
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator DefeatReturnsToShrineWithoutAClear()
        {
            SceneManager.LoadScene("Metal");
            yield return Seconds(0.5f);
            var director = UnityEngine.Object.FindFirstObjectByType<EncounterDirector>();
            Hold(Key.D);
            yield return Until(() => director.State == EncounterState.Intro, 20f, "arena");
            Release();
            yield return TapUntil(Key.Enter, () => director.State == EncounterState.Fighting, 25f, "fight");
            float end = Time.time + 20f;
            while (director.State != EncounterState.Defeat && Time.time < end)
            {
                Player().Vitals.ReceiveHit(new DamageInfo { Amount = 500f, Source = director.boss.gameObject, Team = Team.Boss, AttackId = "test" });
                yield return Seconds(0.2f);
            }
            Assert.That(director.State, Is.EqualTo(EncounterState.Defeat));
            yield return TapUntil(Key.Enter, () => { DefeatScreen d = UnityEngine.Object.FindFirstObjectByType<DefeatScreen>(); return d != null && d.IsOpen; }, 30f, "The defeat screen should appear");
            yield return Seconds(1.2f);
            yield return Shot("16_defeat");
            yield return TapUntil(Key.S, () => UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name.Contains("Shrine"), 5f, "Down should reach Return to Shrine");
            yield return TapUntil(Key.Enter, () => Scene("Hub"), 15f, "Defeat should return to the Shrine");
            Assert.That(GameProgress.IsCleared(BossIds.MetalGoat), Is.False);
        }

        /// <summary>Every menu opens over the title and shows its content.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator TitleMenusOpen()
        {
            PlayerPrefs.DeleteKey("ui.patchNotesSeen");
            SceneManager.LoadScene("MainMenu");
            yield return Seconds(2.5f);
            yield return Shot("20_title_new");
            yield return Menu(UnityEngine.Object.FindFirstObjectByType<OptionsMenu>(), "21_options");
            yield return Menu(UnityEngine.Object.FindFirstObjectByType<TitleScreen>().gameObject.AddComponent<ControlsScreen>(), "22_controls");
            yield return Menu(UnityEngine.Object.FindFirstObjectByType<PatchNotesScreen>(), "23_patch_notes");
            yield return Menu(UnityEngine.Object.FindFirstObjectByType<CreditsScreen>(), "24_credits");
        }

        private IEnumerator Menu(UiScreen screen, string shot)
        {
            Assert.That(screen, Is.Not.Null, shot);
            screen.Open();
            yield return Seconds(0.5f);
            // Open is not enough: it must be opaque and in front of everything but the fade curtain.
            Canvas front = null;
            foreach (Canvas c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c.isRootCanvas && c.name != "TransitionCanvas" && (front == null || c.sortingOrder > front.sortingOrder)) front = c;
            Assert.That(front.name, Is.EqualTo(screen.GetType().Name), "in front during " + shot);
            Assert.That(front.GetComponent<CanvasGroup>().alpha, Is.EqualTo(1f), shot);
            yield return Shot(shot);
            yield return Tap(Key.Escape);
            yield return Seconds(0.3f);
            Assert.That(screen.IsOpen, Is.False, "Esc should close " + shot);
        }

        /// <summary>The move name stays over Funky on every frame of a combo, wherever he runs.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator CalloutsStayOverFunky()
        {
            SceneFlow.Load("Metal", true);
            yield return Until(() => UnityEngine.Object.FindFirstObjectByType<EncounterDirector>() is { State: EncounterState.Fighting }, 12f, "fight");
            int seen = 0;
            for (int i = 0; i < 12; i++)
            {
                yield return Tap(Key.J);
                for (int f = 0; f < 12; f++)
                {
                    yield return null;
                    GameObject host = GameObject.Find("MoveCallout");
                    if (host == null) continue; // built on the first attack
                    RectTransform top = null;
                    foreach (Transform t in host.transform) if (t.name == "Shout" && t.gameObject.activeSelf) top = (RectTransform)t;
                    if (top == null) continue;
                    Vector2 canvas = ((RectTransform)top.parent).rect.size;
                    float x = Camera.main.WorldToViewportPoint(Player().transform.position).x * canvas.x;
                    float wanted = MoveCallout.Clamp(new Vector2(x, 0f), top.sizeDelta, canvas).x;
                    Assert.That(top.anchoredPosition.x, Is.EqualTo(wanted).Within(40f), "press " + i + " frame " + f + " canvas " + canvas);
                    seen++;
                }
            }
            Assert.That(seen, Is.GreaterThan(60));
        }

        /// <summary>Retry opens in the arena with full health, no walk and no dialogue; a normal visit afterwards does not.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator RetryGoesStraightBackToTheBoss()
        {
            SceneManager.LoadScene("Metal");
            yield return Seconds(0.5f);
            UiServices.Navigation.RetryBoss(BossIds.MetalGoat);
            yield return Until(() => UnityEngine.Object.FindFirstObjectByType<EncounterDirector>() is { StartInArena: true }, 8f, "the retry scene");
            var director = UnityEngine.Object.FindFirstObjectByType<EncounterDirector>();
            yield return Until(() => director.State == EncounterState.Fighting, 6f, "A retry should reach the fight without any input");
            Assert.That(director.IsDialoguePlaying, Is.False);
            Assert.That(Player().Vitals.Health, Is.EqualTo(Player().Vitals.maxHealth));
            Assert.That(Mathf.Abs(Player().transform.position.x - director.boss.transform.position.x), Is.LessThan(20f));
            yield return Seconds(0.5f);
            yield return Shot("17_retry");

            SceneFlow.Load("Metal");
            yield return Until(() => UnityEngine.Object.FindFirstObjectByType<EncounterDirector>() is { StartInArena: false }, 8f, "a normal visit");
        }

        /// <summary>Confirming while a scene is still fading in must work, not lock the menu.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator ImpatientPlayerIsNeverLockedOut()
        {
            GameProgress.NewGame();
            SceneManager.LoadScene("MainMenu");
            yield return Seconds(0.5f);
            foreach (string next in new[] { "Hub", "LevelSelect", "Metal" })
            {
                SceneFlow.Load(next);
                yield return Until(() => Scene(next), 6f, "load " + next);
                yield return null;
                if (next == "LevelSelect") { yield return TapFast(Key.Enter, 8); yield return Until(() => Scene("Metal"), 6f, "Enter pressed during the fade-in should start the duel"); break; }
            }
            yield return Seconds(0.2f);
            GameServicesTitle();
            yield return Until(() => Scene("MainMenu"), 6f, "title");
            yield return null;
            yield return TapFast(Key.Enter, 8);   // Continue has focus
            yield return Until(() => Scene("Hub"), 6f, "Continue pressed during the fade-in should work");
        }

        private static void GameServicesTitle() => UiServices.Navigation.GoToTitle();

        private IEnumerator TapFast(Key key, int times)
        {
            for (int i = 0; i < times; i++) yield return Tap(key);
        }

        // ---------------------------------------------------------------- helpers

        /// <summary>A headless window is 4:3; players see 16:9.</summary>
        private static void Widescreen(Scene scene, LoadSceneMode mode) { if (Camera.main != null) Camera.main.aspect = 16f / 9f; }

        private static bool Scene(string name) => SceneManager.GetActiveScene().name == name;
        private static PlayerController Player() => UnityEngine.Object.FindFirstObjectByType<PlayerController>();
        private void Hold(Key key) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
        private void Release() => InputSystem.QueueStateEvent(keyboard, new KeyboardState());

        private IEnumerator Tap(Key key)
        {
            Hold(key);
            yield return null;
            yield return null;
            Release();
            yield return null;
        }

        private static IEnumerator Seconds(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        private static IEnumerator Until(Func<bool> done, float seconds, string message)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done())
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out: " + message);
                yield return null;
            }
        }

        private IEnumerator TapUntil(Key key, Func<bool> done, float seconds, string message)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done())
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out: " + message);
                yield return Tap(key);
                yield return Seconds(0.35f);
            }
        }

        /// <summary>Where a device of the Shrine stands. Tests ask the room, so that moving furniture breaks none.</summary>
        public static float SpotX(ShrineSpotKind kind)
        {
            foreach (ShrineSpot spot in UnityEngine.Object.FindObjectsByType<ShrineSpot>(FindObjectsSortMode.None)) if (spot.kind == kind) return spot.transform.position.x;
            Assert.Fail("No " + kind + " in this Shrine");
            return 0f;
        }

        private IEnumerator Walk(float x)
        {
            Transform player = Player().transform;
            float end = Time.realtimeSinceStartup + 16f;
            while (Mathf.Abs(player.position.x - x) > 0.4f)
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail($"Could not walk to {x}, stuck at {player.position}");
                Hold(player.position.x < x ? Key.D : Key.A);
                yield return null;
            }
            Release();
            yield return Seconds(0.3f);
        }

        public static IEnumerator Capture(string name) => Shot(name);

        /// <summary>Waits until the show of a result screen is over and its button works. How long that takes depends on the grade.</summary>
        public static IEnumerator ShowOver(VictoryScreen screen)
        {
            for (float end = Time.realtimeSinceStartup + 12f; !screen.CanChoose && Time.realtimeSinceStartup < end;) yield return null;
            Assert.IsTrue(screen.CanChoose, $"the choice is open after the show ({screen.Level}, clock {screen.Clock:0.0})");
            Debug.Log($"RESULT {TestContext.CurrentContext.Test.Name}: grade {screen.Level}, choice after {screen.Clock:0.0} s, skipped {screen.Skipped}");
        }

        /// <summary>Headless runs have no screen, so menus are drawn through the camera for the picture.</summary>
        private static IEnumerator Shot(string name)
        {
            Camera cam = Camera.main;
            if (cam == null || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) yield break;
            var target = new RenderTexture(1280, 720, 24);
            Canvas[] canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            cam.targetTexture = target;
            var changed = new System.Collections.Generic.Dictionary<Canvas, int>();
            foreach (Canvas c in canvases)
                if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) { changed[c] = c.sortingOrder; c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 1f; c.sortingOrder += 2000; if (c.TryGetComponent(out UnityEngine.UI.CanvasScaler s)) s.scaleFactor = 2f; }
            yield return null;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active = target;
            var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            Directory.CreateDirectory("Logs/shots/play");
            File.WriteAllBytes($"Logs/shots/play/{name}.png", image.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            foreach (var pair in changed)
                if (pair.Key != null) { pair.Key.renderMode = RenderMode.ScreenSpaceOverlay; pair.Key.sortingOrder = pair.Value; }
        }
    }
}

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
    /// <summary>Films the finishing screens of every grade and presses real keys on them.</summary>
    public class FinishTourTests
    {
        private const string Shots = "Logs/shots/play/";
        private string save;
        private System.IDisposable options;
        private Keyboard keys;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;
        private readonly List<string> cues = new List<string>();
        private int chosen;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "finish_tour.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            options = SharedState.KeepOptions();
            background = InputSystem.settings.backgroundBehavior;
            editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keys = InputSystem.AddDevice<Keyboard>("FinishKeyboard");
            keys.MakeCurrent();
            cues.Clear(); chosen = 0;
        }

        [TearDown]
        public void TearDown()
        {
            options.Dispose();
            InputSystem.RemoveDevice(keys);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            UiSignals.FinishCued -= Cue;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private void Cue(FinishCue cue, DuelGrade grade, int index) => cues.Add(cue + (index > 0 ? index.ToString() : ""));

        private static void Reduce(bool on) { PlayerPrefs.SetInt(PresentationSettings.ReducedFlashingKey, on ? 1 : 0); PresentationSettings.Refresh(); }

        private static IEnumerator Wait(float seconds) { for (float t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null; }

        private IEnumerator Tap(Key key)
        {
            InputSystem.QueueStateEvent(keys, new KeyboardState(key));
            yield return null; yield return null;
            InputSystem.QueueStateEvent(keys, new KeyboardState());
            yield return null;
        }

        private static DuelResult Result(DuelGrade grade, bool best) => new DuelResult
        {
            Run = new DuelRun { stats = new DuelStats { seconds = 263f, hitsTaken = 2, perfectDodges = 12, flasksUsed = 3, flasksRegained = 1, act = 3 }, grade = grade, score = grade == DuelGrade.S ? 96 : grade == DuelGrade.A ? 82 : grade == DuelGrade.B ? 64 : 41 },
            PreviousBest = best ? null : new DuelRun { stats = new DuelStats { seconds = 238f }, grade = DuelGrade.S, score = 97 }, NewBest = best
        };

        private IEnumerator Open(string boss, bool first, DuelResult result, System.Action<VictoryScreen> use)
        {
            SceneManager.LoadScene("Hub");
            yield return Wait(1f);
            UiSignals.FinishCued -= Cue; UiSignals.FinishCued += Cue;   // never "=": the sound listens to it as well
            var screen = new GameObject("Finish").AddComponent<VictoryScreen>();
            screen.Show(boss, first, result, () => chosen++);
            use(screen);
        }

        [UnityTest, Timeout(240000)]
        public IEnumerator FilmEveryGrade()
        {
            var takes = new (DuelGrade grade, string boss, bool first, bool best, string outfit)[]
            {
                (DuelGrade.C, BossIds.MetalGoat, false, false, null), (DuelGrade.B, BossIds.EmoOwl, true, true, null),
                (DuelGrade.A, BossIds.SynthHawk, false, true, null), (DuelGrade.S, BossIds.MainstreamMantis, true, true, null)
            };
            const int columns = 6;
            var sheet = new Texture2D(columns * 640, takes.Length * 360, TextureFormat.RGB24, false);
            for (int row = 0; row < takes.Length; row++)
            {
                var take = takes[row];
                VictoryScreen screen = null;
                cues.Clear();
                yield return Open(take.boss, take.first, Result(take.grade, take.best), s => screen = s);
                FinishPlan plan = FinishPlan.For(VictoryScreen.LevelOf(take.grade), take.first, take.best);
                float hit = plan.At(FinishCue.Grade);
                float[] times = { plan.Ready * .1f, plan.Ready * .32f, plan.Ready * .52f, hit - .1f, hit + .1f, plan.Ready + 1.5f };
                for (int i = 0; i < columns; i++)
                {
                    while (screen.Clock < times[i]) yield return null;
                    string name = $"FS_{take.grade}_{i}";
                    yield return JourneyTests.Capture(name);
                    if (File.Exists(Shots + name + ".png")) Half(Shots + name + ".png", sheet, i * 640, (takes.Length - 1 - row) * 360);
                }
                Assert.IsTrue(screen.CanChoose, take.grade + " is ready after its show");
                CollectionAssert.AreEquivalent(plan.Beats.Select(b => b.Cue + (b.Index > 0 ? b.Index.ToString() : "")), cues, "every moment was announced once");
                Assert.AreEqual("Ready", cues.Last());
            }
            Directory.CreateDirectory(Shots);
            File.WriteAllBytes(Shots + "FS_sheet.png", sheet.EncodeToPNG());
            Object.Destroy(sheet);
        }

        /// <summary>Every interface pixel is two screen pixels wide here, so nothing gets lost; and the panel must lie exactly on that grid.</summary>
        private static void Half(string file, Texture2D sheet, int left, int bottom)
        {
            var shot = new Texture2D(2, 2);
            shot.LoadImage(File.ReadAllBytes(file));
            Color32[] from = shot.GetPixels32(), to = new Color32[640 * 360];
            for (int y = 0; y < 360; y++) for (int x = 0; x < 640; x++) to[y * 640 + x] = from[y * 2 * 1280 + x * 2];
            sheet.SetPixels32(left, bottom, 640, 360, to);
            UiRect p = UiLayout.Result.Panel;
            int off = 0;
            for (int y = 360 - p.Bottom + 12; y < 360 - p.Y - 12; y++)
                for (int x = p.X + 12; x < p.Right - 12; x++)
                    if (!Same(from[y * 2 * 1280 + x * 2], from[(y * 2 + 1) * 1280 + x * 2 + 1])) off++;
            if (file.Contains("_5.")) Assert.Less(off, p.W * p.H / 100, "off the pixel grid in " + file);
            Object.Destroy(shot);
        }

        private static bool Same(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 12;

        [UnityTest, Timeout(90000)]
        public IEnumerator OnePressSkipsAnotherChooses()
        {
            VictoryScreen screen = null;
            yield return Open(BossIds.MetalGoat, true, Result(DuelGrade.S, true), s => screen = s);
            // Left over from the fight: attack, and the key that also confirms.
            yield return Tap(Key.J);
            yield return Tap(Key.Enter);
            Assert.IsFalse(screen.Skipped);
            Assert.AreEqual(0, chosen);
            while (screen.Clock < 1f) yield return null;
            yield return Tap(Key.J);
            Assert.IsTrue(screen.Skipped);
            Assert.AreEqual(0, chosen);
            Assert.That(cues, Has.Member("Skipped"));
            Assert.That(cues, Has.No.Member("Grade"), "a skipped show stays silent");
            yield return JourneyTests.Capture("FS_skipped");
            float from = screen.Clock;
            while (!screen.CanChoose) { Assert.Less(screen.Clock, from + 1f); yield return null; }
            yield return null;
            yield return Tap(Key.J);
            Assert.AreEqual(0, chosen, "attack never chooses");
            yield return Tap(Key.Enter);
            Assert.AreEqual(1, chosen);
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator HammeringEnterDoesNotRushThroughTheScreen()
        {
            VictoryScreen screen = null;
            yield return Open(BossIds.PunkRat, false, Result(DuelGrade.A, false), s => screen = s);
            float skipped = -1f;
            while (chosen == 0 && screen.Clock < 5f)
            {
                yield return Tap(Key.Enter);
                if (skipped < 0f && screen.Skipped) skipped = screen.Clock;
                yield return Wait(.06f);
            }
            Assert.AreEqual(1, chosen);
            Assert.Greater(screen.Clock - skipped, FinishGate.LongestWait - .1f, "the finished picture could be seen");
        }

        [UnityTest, Timeout(90000), Category("Quiet")]
        public IEnumerator ReducedFlashingAndTheOtherScreens()
        {
            Reduce(true);
            foreach (string boss in BossIds.Standard) GameProgress.RecordVictory(boss);
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            UiServices.Wardrobe.Wear(OutfitIds.Hitmaker);
            Assert.AreEqual(OutfitIds.Hitmaker, UiServices.Wardrobe.Worn);
            VictoryScreen screen = null;
            yield return Open(BossIds.ElectroPopFlamingo, true, Result(DuelGrade.S, true), s => screen = s);
            while (screen.Clock < 3.95f) yield return null;
            Sprite clothes = Object.FindObjectsByType<UnityEngine.UI.Image>(FindObjectsSortMode.None).Select(i => i.sprite).First(s => s != null && s.texture.name.Contains("_victory"));
            StringAssert.Contains("hitmaker", clothes.texture.name, "he celebrates in the clothes he wears");
            yield return JourneyTests.Capture("FS_calm_grade");
            while (screen.Clock < 6f) yield return null;
            yield return JourneyTests.Capture("FS_calm_done");
            Object.Destroy(screen.gameObject);
            Reduce(false);
            yield return null;

            var lost = new GameObject("Lost").AddComponent<DefeatScreen>();
            int retries = 0;
            float opened = Time.unscaledTime;
            lost.Show(Result(DuelGrade.None, false), () => retries++, () => { });
            while (!lost.CanChoose) yield return null;
            Assert.Less(Time.unscaledTime - opened, .8f, "no slower than before");
            yield return null;
            yield return Tap(Key.Enter);
            Assert.AreEqual(1, retries);
            yield return Wait(.6f);
            yield return JourneyTests.Capture("FS_defeat");
            Object.Destroy(lost.gameObject);
            yield return null;

            var end = new GameObject("Tape").AddComponent<TutorialEnd>();
            end.Show(Result(DuelGrade.B, false).Run, true, () => { }, () => { }, () => { });
            yield return Wait(1f);
            yield return JourneyTests.Capture("FS_tutorial");
            Object.Destroy(end.gameObject);
            yield return null;
            end = new GameObject("Tape skipped").AddComponent<TutorialEnd>();
            end.Show(null, true, () => { }, () => { }, () => { });
            yield return Wait(1f);
            yield return JourneyTests.Capture("FS_tutorial_skipped");
            Object.Destroy(end.gameObject);
        }
    }
}

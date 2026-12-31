using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using FunkyMonkey.UI;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>The timetable of the finishing screens: bigger with every grade, never long, never blinding.</summary>
    public class FinishShowTests
    {
        private static readonly FinishLevel[] Grades = { FinishLevel.C, FinishLevel.B, FinishLevel.A, FinishLevel.S };
        private static FinishScene Scene(FinishLevel level, bool calm = false) => new FinishScene(FinishView.Atlas, FinishPlan.For(level, true, true), 0xFFC83D, calm);

        [Test]
        public void EveryGradeHasItsOwnBiggerShow()
        {
            float length = 0f; int kinds = 0, pieces = 0;
            foreach (FinishLevel level in Grades)
            {
                FinishPlan plan = FinishPlan.For(level);
                Assert.Greater(plan.Ready, length, level + " takes longer than the grade below");
                Assert.LessOrEqual(plan.Ready, 5f, level + " must not keep the player waiting");
                int now = plan.Beats.Count;
                Assert.Greater(now, kinds, level + " has more moments");
                FinishScene scene = Scene(level);
                scene.Step(plan.At(FinishCue.Grade) + .3f, false, false);
                int drawn = scene.Back.Quads.Count + scene.Front.Quads.Count;
                Assert.Greater(drawn, pieces + 15, level + " has visibly more on the screen");
                length = plan.Ready; kinds = now; pieces = drawn;
            }
            Assert.AreEqual(0f, FinishPlan.For(FinishLevel.Defeat).Ready, "a retry waits for nothing");
        }

        [Test]
        public void EveryDuelGradeLeadsToItsOwnShow()
        {
            var levels = new[] { DuelGrade.C, DuelGrade.B, DuelGrade.A, DuelGrade.S }.Select(VictoryScreen.LevelOf).ToArray();
            CollectionAssert.AreEqual(Grades, levels);
            Assert.AreEqual(5, Enum.GetValues(typeof(DuelGrade)).Length, "a new grade needs a show of its own");
        }

        [Test]
        public void FirstWinAndBestRunAddTheirTouch([Values(FinishLevel.C, FinishLevel.B, FinishLevel.A, FinishLevel.S)] FinishLevel level)
        {
            FinishPlan plain = FinishPlan.For(level), both = FinishPlan.For(level, true, true);
            Assert.AreEqual(0, plain.Count(FinishCue.BestRun) + plain.Count(FinishCue.FirstWin));
            Assert.AreEqual(2, both.Count(FinishCue.BestRun) + both.Count(FinishCue.FirstWin));
            Assert.AreEqual(plain.Ready, both.Ready, "without a longer wait");
            foreach (FinishBeat b in both.Beats) Assert.LessOrEqual(b.At, both.Ready);
        }

        [Test]
        public void GoldKeepsFallingOnlyAtTheTop()
        {
            foreach (FinishLevel level in Grades)
            {
                var plan = FinishPlan.For(level);
                var scene = new FinishScene(FinishView.Atlas, plan, 0xFFC83D, false);
                var seen = new HashSet<int>();
                for (float t = 60f; t < 62f; t += .1f) { scene.Step(t, false, true); seen.Add(scene.Back.Quads.Sum(q => q.To.X * 31 + q.To.Y)); }
                if (level == FinishLevel.S) Assert.Greater(seen.Count, 10, "a minute later it still rains gold");
                scene.Step(61f, true, true);
                Assert.AreEqual(3, scene.GradeScale);
                Assert.AreEqual(0, scene.PanelX + scene.StripY + scene.TitleY + scene.FunkyUp, "everything is in its place");
            }
        }

        [Test]
        public void ASkippedShowIsTheFinishedPicture([Values(FinishLevel.C, FinishLevel.B, FinishLevel.A, FinishLevel.S)] FinishLevel level)
        {
            FinishScene scene = Scene(level);
            scene.Step(.7f, true, false);
            Assert.AreEqual(0, scene.PanelX + scene.StripY + scene.TitleY + scene.FunkyUp);
            Assert.AreEqual(2, scene.TitleScale);
            Assert.AreEqual(3, scene.GradeScale);
            Assert.AreEqual(1f, scene.SlashShare);
            Assert.That(scene.GradeShown && scene.VerdictShown);
            for (int i = 0; i < 6; i++) Assert.AreEqual(1f, scene.Counted(i, 6));
            Assert.AreEqual(0f, scene.Flash);
            scene.Shake(1f, out int x, out int y);
            Assert.AreEqual(0, Mathf.Abs(x) + Mathf.Abs(y));
        }

        /// <summary>A flash is a pair of opposite changes of a tenth of the full brightness (WCAG 2.3.1); measured over the painted light plus the white cover.</summary>
        private static int MostFlashesInASecond(FinishLevel level, bool calm)
        {
            const float step = 1f / 30f;
            FinishScene scene = Scene(level, calm);
            var lights = new FinishLights(UiLayout.Width, UiLayout.Height, UiLayout.Result.RecordX, UiLayout.Result.RecordY, 0xFFC83D, 0xFFF0B0);
            var bright = new List<float>();
            float wall = 0f;
            for (int i = 0; i * step < scene.Plan.Ready + 3f; i++)
            {
                scene.Step(i * step, false, false);
                if (i % 2 == 0)
                {
                    lights.Paint(scene.Light());
                    double sum = 0; int n = 0;
                    for (int p = 0; p < lights.Pixels.Length; p += 37) { uint c = lights.Pixels[p]; sum += .2126 * Linear(c & 255) + .7152 * Linear(c >> 8 & 255) + .0722 * Linear(c >> 16 & 255); n++; }
                    wall = (float)(sum / n);
                }
                bright.Add(wall + (1f - wall) * scene.Flash);
            }
            var ends = new List<int>(); // where a rise or fall of a tenth is complete
            float low = bright[0], high = bright[0]; int way = 0;
            for (int i = 1; i < bright.Count; i++)
            {
                low = Mathf.Min(low, bright[i]); high = Mathf.Max(high, bright[i]);
                if (way <= 0 && bright[i] - low >= .1f) { ends.Add(i); way = 1; high = bright[i]; }
                else if (way >= 0 && high - bright[i] >= .1f) { ends.Add(i); way = -1; low = bright[i]; }
            }
            int most = 0;
            foreach (int from in ends) most = Mathf.Max(most, ends.Count(e => e >= from && e < from + 30));
            return (most + 1) / 2;
        }

        private static double Linear(uint part) { double v = part / 255.0; return v <= .04045 ? v / 12.92 : Math.Pow((v + .055) / 1.055, 2.4); }

        [Test]
        public void ThreeFlashesASecondAtMost([Values(FinishLevel.C, FinishLevel.B, FinishLevel.A, FinishLevel.S)] FinishLevel level)
        {
            int normal = MostFlashesInASecond(level, false), calm = MostFlashesInASecond(level, true);
            TestContext.WriteLine($"{level}: {normal} flashes in the busiest second, {calm} with reduced flashing");
            Assert.LessOrEqual(normal, 3);
            Assert.AreEqual(0, calm);
        }

        [Test]
        public void ReducedFlashingKeepsLightsAndRaysStill()
        {
            FinishScene scene = Scene(FinishLevel.S, true);
            float turn = -1f;
            for (float t = 0f; t < 8f; t += .05f)
            {
                scene.Step(t, false, false);
                Assert.AreEqual(0f, scene.Flash);
                FinishLight l = scene.Light();
                if (turn >= 0f) Assert.AreEqual(turn, l.Turn);
                turn = l.Turn;
            }
        }

        // ---------------------------------------------------------------- presses

        [Test]
        public void TheBlowThatWonNeitherSkipsNorChooses()
        {
            var gate = new FinishGate(4.8f);
            for (float t = 0f; t < FinishGate.Guard - .02f; t += .1f) gate.Step(t, true);
            Assert.IsFalse(gate.Over || gate.Open);
        }

        [Test]
        public void OnePressEndsTheShowAndAnotherOneChooses()
        {
            var gate = new FinishGate(4.8f);
            gate.Step(.5f, false); gate.Step(1f, true);
            Assert.That(gate.Skipped && gate.Over);
            Assert.IsFalse(gate.Open, "the same press must not choose");
            gate.Step(1.05f, false);
            Assert.IsFalse(gate.Open);
            gate.Step(1f + FinishGate.Quiet + .01f, false);
            Assert.IsTrue(gate.Open);
        }

        [Test]
        public void HammeringNeverOpensInTheFrameOfAPress()
        {
            var gate = new FinishGate(4.8f);
            float opened = -1f;
            for (int i = 0; i < 300 && opened < 0f; i++)
            {
                bool press = i % 8 == 0;    // seven and a half presses a second
                gate.Step(i / 60f, press);
                if (gate.Open) { Assert.IsFalse(press); opened = i / 60f; }
            }
            Assert.That(opened, Is.InRange(FinishGate.Guard + FinishGate.Quiet, FinishGate.Guard + FinishGate.LongestWait + .2f), "and nobody is locked out");
        }

        [Test]
        public void WithoutAPressTheChoiceComesWithTheEndOfTheShow([Values(FinishLevel.C, FinishLevel.B, FinishLevel.A, FinishLevel.S)] FinishLevel level)
        {
            float ready = FinishPlan.For(level).Ready;
            var gate = new FinishGate(ready);
            for (float t = 0f; t < ready - .02f; t += 1f / 60f) gate.Step(t, false);
            Assert.IsFalse(gate.Open);
            gate.Step(ready, false);
            Assert.That(gate.Open && !gate.Skipped);
        }

        [Test]
        public void HeBreathesInHisPoseInsteadOfStartingOver()
        {
            for (float t = 0f; t < 60f; t += .05f)
            {
                int f = FinishDancer.VictoryFrame(t, 11f, 18, 0);
                Assert.That(f, Is.InRange(0, 17));
                if (t > 1.8f) Assert.GreaterOrEqual(f, FinishDancer.Standing);
            }
            Assert.AreEqual(FinishDancer.Airborne, FinishDancer.VictoryFrame(-1f, 11f, 18, 0));
        }
    }

    public class FinishScreenTests
    {
        private GameObject host;
        private UiPreviewData data;

        [SetUp]
        public void SetUp()
        {
            typeof(UiScreen).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
            data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data; UiServices.MoveTech = data;
            host = new GameObject("Finishing screen test");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null; UiServices.MoveTech = null;
        }

        private static DuelResult Result(DuelGrade grade, bool best = true) =>
            new DuelResult { Run = new DuelRun { stats = new DuelStats { seconds = 263f, hitsTaken = 2, perfectDodges = 12, flasksUsed = 3, flasksRegained = 1, act = 3 }, grade = grade, score = 94 }, NewBest = best };

        private static string[] AllBosses => BossCatalog.Bosses.Select(b => b.Id).Append(BossIds.MainstreamMantis).ToArray();

        private static void Fits(string text, UiRect r, bool wrap = false)
        {
            PixelFont font = UiTheme.Body;
            Assert.LessOrEqual(wrap ? text.Split(' ', '\n').Max(font.Measure) : font.Measure(text), r.W, text);
            Assert.LessOrEqual(font.MeasureHeight(text, wrap ? r.W : 0), r.H, text);
        }

        [TestCaseSource(nameof(AllBosses))]
        public void TheLongestTextsOfEveryBossFit(string boss)
        {
            UiTheme.EnsureLoaded();
            string words = VictoryScreen.Words(boss, new GameServices().RewardText(boss));
            StringAssert.Contains("Learned", words);
            Fits(words, UiLayout.Result.Line, true);
            Fits(VictoryScreen.Words(boss, ""), UiLayout.Result.ShortLine, true);
            Fits(BossCatalog.Find(boss).ShortName, UiLayout.Result.PortraitName);
        }

        [Test]
        public void NumbersAndVerdictsFit()
        {
            UiTheme.EnsureLoaded();
            foreach (string s in new[] { "Perfect dodges", "Flasks regained", "Phase reached" }) Fits(s, UiLayout.Result.Stat);
            foreach (string s in new[] { "100 of 100", "88:88", "888" }) Fits(s, UiLayout.Result.StatValue);
            foreach (string s in new[] { "First record!", "New best run!", "Fastest win!", "Best: A  88:88" }) Fits(s, UiLayout.Result.GradeNote);
            foreach (string s in new[] { "Dummy Samurai has been outplayed.\nYour saved game was not touched.", "You know enough. The rest is style.\nYour saved game was not touched." }) Fits(s, UiLayout.Result.ShortLine, true);
            foreach (string s in new[] { "Victory", "Defeated", "End of the Tape" }) Assert.LessOrEqual(UiTheme.Display.Measure(s) * (s == "Victory" ? 2 : 1), UiLayout.Result.Banner.W - 80, s);
            foreach (string s in new[] { "That's the tape.", "Go be somebody." }) Assert.LessOrEqual(UiTheme.Display.Measure(s), UiLayout.Tutorial.EndFirst.W, s);
        }

        [Test]
        public void EveryGradeShowsItsLetterAndAllNumbers([Values(DuelGrade.C, DuelGrade.B, DuelGrade.A, DuelGrade.S)] DuelGrade grade, [Values(true, false)] bool first)
        {
            host.AddComponent<VictoryScreen>().Show(BossIds.MainstreamMantis, first, Result(grade), null);
            string[] words = host.GetComponentsInChildren<PixelText>(true).Select(t => t.Text).ToArray();
            foreach (string s in new[] { "Victory", "Mantis", "Time", "Hits taken", "Perfect dodges", "Flasks used", "Flasks regained", "Score", grade.ToString(), "First record!" }) CollectionAssert.Contains(words, s);
        }

        [Test]
        public void TheWinWaitsForTheShowAndTheLossDoesNot()
        {
            var won = host.AddComponent<VictoryScreen>();
            won.Show(BossIds.MetalGoat, false, Result(DuelGrade.S), null);
            Assert.IsFalse(won.CanChoose);
            Assert.AreEqual(0, host.GetComponentsInChildren<UiButton>(false).Length, "no button to hit by accident");
            won.Close();
            var lost = host.AddComponent<DefeatScreen>();
            lost.Show(Result(DuelGrade.None), null, null);
            Assert.AreEqual(2, host.GetComponentsInChildren<UiButton>(false).Length, "retry is there at once");
            var guard = typeof(UiScreen).GetProperty("InputGuard", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.LessOrEqual((float)guard.GetValue(lost), .6f, "as quick as before");
        }

        [Test]
        public void EverythingStandsOnWholePixels()
        {
            host.AddComponent<VictoryScreen>().Show(BossIds.EmoOwl, true, Result(DuelGrade.B), null);
            foreach (RectTransform t in host.GetComponentsInChildren<RectTransform>(true))
            {
                if (t.parent == host.transform || t.anchorMin != t.anchorMax) continue;
                Assert.AreEqual(Mathf.Round(t.anchoredPosition.x), t.anchoredPosition.x, t.name);
                Assert.AreEqual(Mathf.Round(t.anchoredPosition.y), t.anchoredPosition.y, t.name);
                Assert.AreEqual(Mathf.Round(t.localScale.x), t.localScale.x, t.name);
            }
        }
    }
}

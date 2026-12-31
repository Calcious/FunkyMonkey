using System;
using System.Collections.Generic;
using System.Linq;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FunkyMonkey.Tests
{
    public class PixelFontTests
    {
        // Every letter is 4 wide and advances 5; the space advances 3.
        private static PixelFont Font()
        {
            string map = "font 10 8\n32 0 0 0 0 3\n";
            foreach (char c in "?ABCDEFGHIJ") map += (int)c + " 0 0 4 8 5\n";
            return PixelFont.Parse(map);
        }

        [Test] public void MeasureLeavesOutTheTrailingGap() => Assert.AreEqual(9, Font().Measure("AB"));
        [Test] public void LowercaseFallsBackToCapitals() => Assert.AreEqual(4, Font().Get('a').W);
        [Test] public void UnknownCharactersUseTheQuestionMark() => Assert.AreEqual(4, Font().Get('\u4E00').W);
        [Test] public void IncompleteMapIsRejected() => Assert.Throws<FormatException>(() => PixelFont.Parse("font 10 8"));

        [TestCase("AB CD", 12, 2)]
        [TestCase("AB CD", 40, 1)]
        [TestCase("A\n\nB", 40, 3)]
        [TestCase("ABCDEF", 14, 2)] // a word longer than the line still breaks
        public void WrapsLines(string text, int width, int lines) => Assert.AreEqual(lines, Font().LineCount(text, width));

        [Test]
        public void WrappedGlyphsStayInsideTheBox()
        {
            List<PlacedGlyph> placed = Font().Layout("ABC DEF GHI J", 24, 60, TextAlign.Center, TextAlign.Start, true);
            Assert.AreEqual(10, placed.Count);
            Assert.IsTrue(placed.All(g => g.X >= 0 && g.X + g.Glyph.W <= 24));
        }

        [Test]
        public void SourceIndexCountsSpacesForTheTypewriter() =>
            Assert.AreEqual(3, Font().Layout("AB CD", 100, 10, TextAlign.Start, TextAlign.Start, false)[2].SourceIndex);
    }

    public class UiCatalogTests
    {
        [Test]
        public void BoardHoldsEveryStandardBossAroundTheShrine()
        {
            Assert.AreSame(BossCatalog.Shrine, BossCatalog.Cell(4));
            string[] ids = Enumerable.Range(0, 9).Where(i => i != 4).Select(i => BossCatalog.Cell(i).Id).ToArray();
            CollectionAssert.AreEquivalent(BossIds.Standard, ids);
        }

        [TestCase(1280, 720, 2f)]
        [TestCase(1920, 1080, 3f)]
        [TestCase(2560, 1440, 4f)]
        [TestCase(1366, 768, 2f)]
        [TestCase(3440, 1440, 4f)]
        public void ScaleIsAWholeNumber(int w, int h, float expected) => Assert.AreEqual(expected, UiPixelScaler.ScaleFor(w, h));

        [Test]
        public void ArtExistsForEveryIconAndGlyph()
        {
            for (int i = 0; i < 9; i++)
                foreach (int size in new[] { 15, 48, 96 }) Assert.IsTrue(UiTheme.Has(BossCatalog.Cell(i).Icon + "_" + size), BossCatalog.Cell(i).Icon);
            foreach (InputKind kind in new[] { InputKind.Xbox, InputKind.PlayStation })
                foreach (PromptAction action in Enum.GetValues(typeof(PromptAction))) Assert.IsTrue(UiTheme.Has(ControlsGuide.Hint(action, kind).Sprite(kind)), action + " " + kind);
        }

        [Test]
        public void FontsCoverPrintableAscii()
        {
            UiTheme.EnsureLoaded();
            for (char c = ' '; c <= '~'; c++) Assert.IsTrue(UiTheme.Body.Has(c), "Body font lacks '" + c + "'");
        }
    }

    public class UiScreenBuildTests
    {
        private GameObject host;
        private const string SeenKey = "ui.patchNotesSeen";   // opening the patch notes marks them as read
        private string seen;

        [SetUp]
        public void SetUp()
        {
            seen = PlayerPrefs.HasKey(SeenKey) ? PlayerPrefs.GetString(SeenKey) : null;
            var data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data;
            host = new GameObject("UI test");
        }

        [TearDown]
        public void TearDown()
        {
            if (seen != null) PlayerPrefs.SetString(SeenKey, seen); else PlayerPrefs.DeleteKey(SeenKey);
            UnityEngine.Object.DestroyImmediate(host);
            foreach (EventSystem system in UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) UnityEngine.Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null;
            Time.timeScale = 1f;
        }

        [TestCase(typeof(BossSelectScreen))]
        [TestCase(typeof(StoryIntro))]
        [TestCase(typeof(OptionsMenu))]
        [TestCase(typeof(LoadoutScreen))]
        [TestCase(typeof(CreditsScreen))]
        [TestCase(typeof(PauseMenu))]
        [TestCase(typeof(BattleHud))]
        [TestCase(typeof(VictoryScreen))]
        [TestCase(typeof(DefeatScreen))]
        [TestCase(typeof(ControlsScreen))]
        [TestCase(typeof(PatchNotesScreen))]
        [TestCase(typeof(RecordsScreen))]
        [TestCase(typeof(RematchScreen))]
        [TestCase(typeof(JukeboxScreen))]
        [TestCase(typeof(GlossaryScreen))]
        [TestCase(typeof(DamageNumbers))]
        [TestCase(typeof(ClosetScreen))]
        [TestCase(typeof(RelicScreen))]
        [TestCase(typeof(SavedCombosScreen))]
        [TestCase(typeof(RemixCinema))]
        [TestCase(typeof(MoveCallout))]
        public void ScreenBuildsOpensAndCloses(Type type)
        {
            var screen = (UiScreen)host.AddComponent(type);
            screen.Open();
            Assert.IsTrue(screen.IsOpen);
            Assert.IsNotNull(host.GetComponentInChildren<PixelText>(true)); // the HUD hides its labels until a fight
            screen.Close();
            Assert.IsFalse(screen.IsOpen);
        }

        [Test]
        public void PauseStopsTimeAndResumeRestoresIt()
        {
            var pause = host.AddComponent<PauseMenu>();
            pause.Open();
            Assert.AreEqual(0f, Time.timeScale);
            pause.Close();
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void DefeatOffersRetryFirstThenTheShrine()
        {
            var screen = host.AddComponent<DefeatScreen>();
            screen.Show(null, () => { }, () => { });
            string[] names = host.GetComponentsInChildren<UiButton>(true).Select(b => b.Text).ToArray();
            CollectionAssert.AreEqual(new[] { "Retry", "Return to Shrine" }, names);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void DefeatRunsOnlyTheFirstChoiceOnce(bool retryFirst)
        {
            int retries = 0, leaves = 0;
            var screen = host.AddComponent<DefeatScreen>();
            screen.Show(null, () => retries++, () => leaves++);
            if (retryFirst) { screen.Retry(); screen.Retry(); screen.Leave(); } else { screen.Leave(); screen.Leave(); screen.Retry(); }
            Assert.AreEqual(retryFirst ? 1 : 0, retries);
            Assert.AreEqual(retryFirst ? 0 : 1, leaves);
        }
    }
}

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>The switch beside the dice and the keyword filter of the loadout.</summary>
    public class ShuffleUiTests
    {
        private GameObject host;
        private UiPreviewData data;

        [SetUp]
        public void SetUp()
        {
            typeof(UiScreen).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
            data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data; UiServices.MoveTech = data;
            host = new GameObject("Shuffle UI test");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null; UiServices.MoveTech = null;
        }

        private static void Press(UiControl control)
        {
            Assert.IsFalse(control.Locked, control.name);
            control.GetType().GetMethod("Confirm", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(control, null);
        }

        private string[] Words() => host.GetComponentsInChildren<PixelText>().Where(t => t.enabled).Select(t => t.Text).ToArray();
        private UiControl Control(string name) => host.GetComponentsInChildren<UiControl>().Single(c => c.name == name);
        private static bool Inside(UiRect r, UiRect box) => r.X >= box.X && r.Y >= box.Y && r.X + r.W <= box.X + box.W && r.Y + r.H <= box.Y + box.H;

        [Test]
        public void TheNewPartsFitAndStayApart()
        {
            UiTheme.EnsureLoaded();
            Assert.LessOrEqual(UiLayout.Loadout.Dice.X + UiLayout.Loadout.Dice.W, UiLayout.Loadout.Mode.X);
            Assert.LessOrEqual(UiLayout.Loadout.Mode.X + UiLayout.Loadout.Mode.W, UiLayout.Loadout.Saves.X);
            Assert.IsTrue(Inside(UiLayout.Loadout.Filter, UiLayout.Loadout.ListPanel));
            Assert.LessOrEqual(UiLayout.Loadout.Filter.Y + UiLayout.Loadout.Filter.H, UiLayout.Loadout.List.Y);
            Assert.IsTrue(Inside(UiLayout.Keywords.Panel, UiLayout.Full));
            Assert.LessOrEqual(UiTheme.Body.Measure("Random"), UiLayout.Loadout.ModeRandom.W);
            Assert.LessOrEqual(UiTheme.Body.Measure("Suggested"), UiLayout.Loadout.ModeSuggested.W);
            List<(Term term, int owned, int all)> terms = LoadoutList.KeywordsInUse(data);
            Assert.LessOrEqual(terms.Count, UiLayout.Keywords.Columns * UiLayout.Keywords.Rows, "a place for every keyword");
            for (int i = 0; i < terms.Count; i++)
            {
                Term term = terms[i].term;
                Assert.LessOrEqual(UiTheme.Body.Measure(term.Name), UiLayout.Keywords.Cell(i).W - 8, term.Name);
                Assert.LessOrEqual(UiTheme.Body.Measure(LoadoutScreen.FilterButton.Words(term.Name)), UiLayout.Loadout.Filter.W - 8, term.Name);
                Assert.LessOrEqual(UiTheme.Body.MeasureHeight(term.Text, UiLayout.Keywords.Text.W), UiLayout.Keywords.Text.H, term.Name);
            }
        }

        [Test]
        public void TheSwitchDecidesWhatTheDiceDo()
        {
            host.AddComponent<LoadoutScreen>().Show(false);
            Assert.IsFalse(data.SuggestedShuffle, "random unless somebody asks for more");
            Press(Control("Button Shuffle"));
            CollectionAssert.DoesNotContain(Words(), "Suggested build");
            Press(Control("Shuffle mode"));
            Assert.IsTrue(data.SuggestedShuffle);
            Press(Control("Button Shuffle"));
            CollectionAssert.Contains(Words(), "Suggested build");
            Press(Control("Shuffle mode"));
            Assert.IsFalse(data.SuggestedShuffle);
        }

        [Test]
        public void ElevenSetsFillTheRow()
        {
            UiRect last = UiLayout.Loadout.Set(10);
            Assert.AreEqual(UiLayout.Loadout.ListPanel.X + UiLayout.Loadout.ListPanel.W, last.X + last.W);
            UiTheme.EnsureLoaded();
            Assert.AreEqual(last.W, (int)UiTheme.Get("set_idle").rect.width, "drawn for this size");
            host.AddComponent<LoadoutScreen>().Show(false);
            Control("Set True Funky").OnSelect(null);
            CollectionAssert.IsSubsetOf(new[] { "All five of his true style", "Beat Mainstream Mantis to learn these moves." }, Words());
        }

        [Test]
        public void AwayFromTheShrineThereIsNothingToSwitch()
        {
            host.AddComponent<LoadoutScreen>().Show(true);
            Assert.IsFalse(host.GetComponentsInChildren<UiControl>().Any(c => c.name == "Shuffle mode"));
            Assert.IsNotNull(Control("Keyword filter"), "looking is allowed");
        }

        [Test]
        public void AKeywordLimitsTheListUntilItIsCleared()
        {
            var screen = host.AddComponent<LoadoutScreen>();
            screen.Show(false);
            CollectionAssert.Contains(Words(), "Keyword: any");
            Press(Control("Keyword filter"));
            var picker = host.GetComponentInChildren<KeywordScreen>();
            Assert.IsTrue(picker.IsOpen);
            int volume = LoadoutList.KeywordsInUse(data).FindIndex(k => k.term.Name == "Volume");
            Press(Control("Keyword " + volume));
            Assert.IsFalse(picker.IsOpen);
            CollectionAssert.Contains(Words(), "Only Volume  x");
            Press(Control("Keyword filter"));
            CollectionAssert.Contains(Words(), "Keyword: any");
        }

        [Test]
        public void TheFilterIsGoneAfterLeaving()
        {
            var screen = host.AddComponent<LoadoutScreen>();
            screen.Show(false);
            Press(Control("Keyword filter"));
            Press(Control("Keyword 0"));
            Assert.IsTrue(Words().Any(w => w.StartsWith("Only ")));
            screen.Close();
            screen.Show(false);
            CollectionAssert.Contains(Words(), "Keyword: any");
        }

        [Test]
        public void EveryFilteredListIsExactlyTheMovesWithThatWord([Values(true, false)] bool allBeaten)
        {
            WithSave(() => CheckLists(allBeaten));
        }

        /// <summary>The real services with a save of their own.</summary>
        private static void WithSave(System.Action test)
        {
            string file = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            GameProgress.UseStore(new ProgressStore(file, file + ".none"));
            try { GameProgress.NewGame(); test(); }
            finally { GameProgress.UseStore(null); File.Delete(file); }
        }

        private static void CheckLists(bool allBeaten)
        {
            GameProgress.NewGame();
            if (allBeaten) foreach (string boss in BossIds.Standard.Append(BossIds.MainstreamMantis)) GameProgress.RecordVictory(boss);
            var data = new GameServices();
            foreach (var (term, owned, all) in LoadoutList.KeywordsInUse(data))
            {
                Assert.Greater(all, 0);
                Assert.LessOrEqual(owned, all);
                int seen = 0;
                for (int slot = 0; slot < 5; slot++)
                {
                    var whole = new LoadoutList(data);
                    whole.Fill(slot);
                    var some = new LoadoutList(data) { Keyword = term };
                    some.Fill(slot);
                    string[] expected = Enumerable.Range(0, whole.Count).Select(i => whole[i]).Where(e => Uses(e, term)).Select(Key).ToArray();
                    CollectionAssert.AreEqual(expected, Enumerable.Range(0, some.Count).Select(i => Key(some[i])).ToArray(), term.Name + " " + slot);
                    seen += some.Count;
                }
                Assert.AreEqual(all, seen, term.Name + " is counted as it is listed");
            }
        }

        private static string Key(LoadoutList.Entry e) => e.Move != null ? e.Move.Id : e.Locked.BossId;
        private static bool Uses(LoadoutList.Entry e, Term term) => LoadoutList.Keywords(e.Move ?? e.Locked.Lesson).Contains(term);

        [Test]
        public void TheFilterKnowsEveryBonusThatHasAWord()
        {
            string[] names = null;
            WithSave(() => names = LoadoutList.KeywordsInUse(new GameServices()).Select(k => k.term.Name).ToArray());
            foreach (BuildBonusRule rule in BuildBonuses.Rules)
                foreach (var (stat, _) in rule.PerMove)
                    if (SuggestedWords.WordOf(stat) is string word) CollectionAssert.Contains(names, Glossary.Parse(word).First(p => p.Term != null).Term.Name, stat.ToString());
            Assert.IsTrue(MoveKeywords.Of(MoveIds.NeonCrossRemix, "").Contains(Glossary.Find("Attack speed")));
        }

        [Test]
        public void EveryLineStandsUnderAWord()
        {
            string[] roomy = { MoveIds.RustCutRemix, MoveIds.FeedbackRemix, MoveIds.BrokenChordRemix, MoveIds.StarSpinRemix, MoveIds.SupernovaFinaleRemix };
            string[] tight = { MoveIds.RustCutRemix, MoveIds.FlashDanceRemix, MoveIds.AfterimageArrayRemix, MoveIds.PrismSpiralRemix, MoveIds.ApocalypseRemix };
            host.AddComponent<LoadoutScreen>().Show(false);
            int hidden = 0;
            foreach (string[] combo in new[] { roomy, tight, roomy, tight, MoveIds.EmoOwl })
            {
                for (int i = 0; i < 5; i++) data.Assign((ComboSlot)i, combo[i]);
                Control("Slot 0").OnDeselect(null);
                Control("Slot 0").OnSelect(null);
                foreach (UiTerms terms in host.GetComponentsInChildren<UiTerms>())
                {
                    var label = terms.GetComponent<PixelText>();
                    int[] lines = terms.GetComponentsInChildren<Image>().Where(i => i.name == "white").Select(i => Mathf.RoundToInt(i.rectTransform.anchoredPosition.x + ((RectTransform)i.transform.parent).anchoredPosition.x) * 1000 + Mathf.RoundToInt(i.rectTransform.rect.width)).ToArray();
                    int[] words = label.enabled ? label.FindTerms(terms.Without).Select(b => b.Box.X * 1000 + b.Box.W).ToArray() : new int[0];
                    CollectionAssert.AreEquivalent(words, lines, label.enabled + " " + label.Text);
                    if (!label.enabled && Glossary.Parse(label.Text).Any(p => p.Term != null)) hidden++;
                }
            }
            Assert.Greater(hidden, 0, "a hidden label with a word in it was really among them");
        }

        [Test]
        public void BonusWordsFitTheirLines()
        {
            UiTheme.EnsureLoaded();
            foreach (BuildBonusRule rule in BuildBonuses.Rules)
            {
                BonusLine full = BonusText.Lines(MoveIds.SetOf(rule.Boss))[0], two = BonusText.Lines(MoveIds.SetOf(rule.Boss).Take(2).ToArray())[0];
                Assert.LessOrEqual(UiTheme.Body.Measure(full.First), UiLayout.Loadout.BonusFirst.W, full.First);
                Assert.LessOrEqual(UiTheme.Body.Measure(full.Second), UiLayout.Loadout.BonusSecond.W, full.Second);
                Assert.LessOrEqual(UiTheme.Body.Measure(two.Short), UiLayout.Loadout.TightText.W, two.Short);
                Assert.LessOrEqual(UiTheme.Body.Measure(BonusText.PerMove(rule.Boss)), UiLayout.Loadout.InfoBonus.W, BonusText.PerMove(rule.Boss));
            }
        }

        [Test]
        public void NoNoteCoversTheLoadout()
        {
            var note = host.AddComponent<SaveToast>();
            var screen = host.AddComponent<LoadoutScreen>();
            screen.Show(false);
            note.Show();
            Assert.IsFalse(note.IsOpen);
            Press(Control("Keyword filter"));
            note.Show();
            Assert.IsFalse(note.IsOpen, "nor what opens on top of it");
            host.GetComponentInChildren<KeywordScreen>().Close();
            screen.Close();
            note.Show();
            Assert.IsTrue(note.IsOpen, "everywhere else it stays");
        }

        [Test]
        public void TheSwitchIsRemembered()
        {
            const string key = "loadout.suggestedShuffle";
            bool had = PlayerPrefs.HasKey(key), before = GameplaySettings.SuggestedShuffle;
            try
            {
                GameplaySettings.SuggestedShuffle = true;
                Assert.IsTrue(new GameServices().SuggestedShuffle);
                new GameServices().SuggestedShuffle = false;
                Assert.IsFalse(GameplaySettings.SuggestedShuffle);
            }
            finally { if (had) GameplaySettings.SuggestedShuffle = before; else PlayerPrefs.DeleteKey(key); }
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Katana and outfit bonus in the loadout, the saved combos, the victory screen and the glossary.</summary>
    public class KatanaUiTests
    {
        private sealed class Shelf : KatanaShelf
        {
            public string On = KatanaIds.Funky;
            public readonly HashSet<string> Mine = new HashSet<string> { KatanaIds.Funky };
            public override string Worn => On;
            public override bool Owns(string id) => Mine.Contains(id);
            public override void Wear(string id) => On = id;
            public override bool IsNew(string id) => false;
            public override void Remember(string id) { }
        }

        private GameObject host;
        private UiPreviewData data;
        private Shelf shelf;

        [SetUp]
        public void SetUp()
        {
            typeof(UiScreen).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
            UiTheme.EnsureLoaded();
            data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data; UiServices.MoveTech = data;
            KatanaShelf.Current = shelf = new Shelf();
            host = new GameObject("Katana UI test");
        }

        [TearDown]
        public void TearDown()
        {
            KatanaShelf.Current = null;
            Object.DestroyImmediate(host);
            foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null; UiServices.MoveTech = null;
        }

        private static IEnumerable<string[]> Combos() => BuildBonuses.Rules.Select(r => MoveIds.SetOf(r.Boss));
        private string[] Words() => host.GetComponentsInChildren<PixelText>().Where(t => t.enabled && t.Text != "").Select(t => t.Text).ToArray();

        /// <summary>Every katana with every outfit and every set, with and without the relics that change the numbers.</summary>
        [Test]
        public void TheLinesFitAndShowWhatTheFightUses()
        {
            int width = UiLayout.Loadout.Gear.W;
            foreach (string[] combo in Combos())
                foreach (Katana k in Katanas.All)
                    foreach (OutfitBonus o in OutfitBonuses.All)
                        foreach (bool off in new[] { false, true })
                            foreach (int cap in new[] { 0, 2 })
                            {
                                var sum = new BuildTotals(combo, k.Id, o.Outfit, cap);
                                List<GearLine> lines = BonusText.Gear(k.Id, o.Outfit, sum, sum, off, UiTheme.Body, width);
                                Assert.AreEqual(2, lines.Count);
                                for (int i = 0; i < 2; i++)
                                {
                                    GearLine line = lines[i];
                                    var (stat, percent) = i == 0 ? k.Stats[0] : o.Stats[0];
                                    string what = line.Label + " " + line.Words + " " + line.Total;
                                    int wide = UiTheme.Body.Measure(line.Label) + BonusText.GearGap + UiTheme.Body.Measure(line.Words) + (line.Total == "" ? 0 : BonusText.GearGap + UiTheme.Body.Measure(line.Total));
                                    Assert.LessOrEqual(wide, width, what);
                                    if (off && stat == BonusStat.CriticalChance) { StringAssert.StartsWith("No criticals", line.Words); Assert.AreEqual("", line.Total); continue; }
                                    StringAssert.Contains(percent + "%", line.Words, what);
                                    Assert.AreEqual(sum[stat] == percent ? "" : "Total " + sum[stat] + "%", line.Total, what);
                                }
                            }
        }

        [Test]
        public void TheirOwnSentenceIsUsedWhereItFits()
        {
            var sum = new BuildTotals(MoveIds.MetalGoat, KatanaIds.Funky, OutfitIds.Classic);
            List<GearLine> lines = BonusText.Gear(KatanaIds.Funky, OutfitIds.Classic, sum, sum, false, UiTheme.Body, UiLayout.Loadout.Gear.W);
            Assert.AreEqual("Soul Cutter", lines[0].Label);
            Assert.AreEqual(Katanas.Find(KatanaIds.Funky).Bonus.TrimEnd('.'), lines[0].Words);
            Assert.AreEqual(OutfitBonuses.Find(OutfitIds.Classic).Bonus.TrimEnd('.'), lines[1].Words);
            Assert.IsEmpty(BonusText.Gear("katana.nobody", null, sum, sum, false, UiTheme.Body, 264));
        }

        [Test]
        public void ThePartsOfThePanelStayApart()
        {
            UiRect last = UiLayout.Loadout.Gear.Row(1, UiLayout.Loadout.GearStep);
            Assert.LessOrEqual(UiLayout.Loadout.BonusTop + UiLayout.Loadout.RoomyRows * UiLayout.Loadout.RoomyStep, UiLayout.Loadout.Gear.Y);
            Assert.LessOrEqual(UiLayout.Loadout.BonusTop + UiLayout.Loadout.BonusRows * UiLayout.Loadout.TightStep, UiLayout.Loadout.Gear.Y);
            Assert.LessOrEqual(UiLayout.Loadout.BonusPie.Bottom, UiLayout.Loadout.Gear.Y);
            Assert.LessOrEqual(last.Bottom, UiLayout.Loadout.Bonus.H - 2);
            Assert.LessOrEqual(UiLayout.Saves.Step.Row(8, UiLayout.Saves.StepStep).Bottom, UiLayout.Saves.Note.Y);
        }

        [Test]
        public void TheLoadoutNamesTheWornKatanaAndAddsUp()
        {
            var screen = host.AddComponent<LoadoutScreen>();
            screen.Show(false);
            string[] words = Words();
            CollectionAssert.Contains(words, "Soul Cutter");
            CollectionAssert.Contains(words, "Outfit");
            var fight = new BuildTotals(MoveIds.Starting, KatanaIds.Funky, OutfitIds.Classic);
            Assert.Greater(fight[BonusStat.CriticalChance], 8);
            CollectionAssert.Contains(words, "Total " + fight[BonusStat.CriticalChance] + "%");
            screen.Close();
            shelf.On = KatanaIds.Goat;
            screen.Show(false);
            CollectionAssert.Contains(Words(), "Hellforged");
            CollectionAssert.DoesNotContain(Words(), "Soul Cutter");
        }

        [Test]
        public void SavedCombosNameTheirKatana()
        {
            shelf.Mine.Add(KatanaIds.Owl);
            data.SaveTo(0);
            data.Saved(0).katana = KatanaIds.Owl;
            var screen = host.AddComponent<SavedCombosScreen>();
            screen.Show(false);
            CollectionAssert.Contains(Words(), "Katana");
            CollectionAssert.Contains(Words(), "Last Quill");
            Assert.IsFalse(SavedCombosScreen.HasUnknown(data.Saved(0)));
            screen.Close();

            data.Saved(0).katana = KatanaIds.Mantis;   // not his any more, as after a new game
            Assert.IsTrue(SavedCombosScreen.HasUnknown(data.Saved(0)));
            screen.Show(false);
            CollectionAssert.Contains(Words(), "That step keeps what you have now.");
            screen.Close();

            data.Saved(0).katana = null;               // saved before there were katanas
            Assert.IsFalse(SavedCombosScreen.HasUnknown(data.Saved(0)));
            screen.Show(false);
            CollectionAssert.Contains(Words(), "Stays as it is");
        }

        private static string[] AllBosses => BossCatalog.Bosses.Select(b => b.Id).Append(BossIds.MainstreamMantis).ToArray();

        [TestCaseSource(nameof(AllBosses))]
        public void AFirstWinNamesAndShowsItsKatana(string boss)
        {
            StringAssert.Contains("New katana: " + Katanas.OfBoss(boss).Name + ".", new GameServices().RewardText(boss));
            var result = new DuelResult { Run = new DuelRun { stats = new DuelStats { seconds = 100f }, grade = DuelGrade.B, score = 70 }, NewBest = true };
            var screen = host.AddComponent<VictoryScreen>();
            screen.Show(boss, true, result, null);
            Sprite big = KatanaPictures.Load().Find(Katanas.OfBoss(boss).Art).big;
            Assert.IsNotNull(big);
            Image picture = host.GetComponentsInChildren<Image>(true).Single(i => i.sprite == big);
            Assert.IsFalse(picture.enabled, "it comes in with the show");
            screen.Close();
            screen.Show(boss, false, result, null);
            Assert.IsFalse(host.GetComponentsInChildren<Image>(true).Any(i => i.sprite == big), "nothing new in a rematch");
        }

        [Test]
        public void TheFloatingKatanaCoversNoWords()
        {
            UiRect k = UiLayout.Result.Katana;
            Assert.LessOrEqual(k.Right, UiLayout.Result.Panel.X);
            Assert.LessOrEqual(k.Bottom, UiLayout.Result.FootY - 180, "above his hat");
        }

        /// <summary>A suggestion speaks about what moves give. Bonuses of katana and outfit are never claimed and never leave a gap.</summary>
        [Test]
        public void ASuggestionNeverHasAnEmptyWord()
        {
            var fromMoves = new HashSet<BonusStat>(BuildBonuses.Rules.SelectMany(r => r.PerMove).Select(p => p.stat));
            foreach (BonusStat stat in System.Enum.GetValues(typeof(BonusStat)))
            {
                string word = SuggestedWords.WordOf(stat);
                bool protects = stat == BonusStat.BossDamage || stat == BonusStat.StageDamage;
                if (fromMoves.Contains(stat) && !protects) Assert.IsNotNull(word, stat + " can be the idea of a build");
                if (word != null) Assert.IsTrue(Glossary.Parse(word).Any(p => p.Term != null), word);
            }
            foreach (OutfitBonus outfit in OutfitBonuses.All)
            {
                data.Wear(outfit.Outfit);
                Suggestion found = data.Suggest(null);
                Assert.IsNotNull(found, outfit.Outfit);
                Assert.IsNotEmpty(SuggestedWords.Line(found), outfit.Outfit);
                if (found.Idea?.Stat != null) Assert.IsNotNull(SuggestedWords.WordOf(found.Idea.Stat.Value), outfit.Outfit);
            }
        }

        [Test]
        public void ThePreviewShowsWhatTheGameHas()
        {
            Assert.AreEqual(RemixAttacks.FunkyExplosion, data.OwnedRemixes[0].Id);
            var fresh = new UiPreviewData(false);
            CollectionAssert.AreEqual(new[] { RemixAttacks.FunkyExplosion }, fresh.OwnedRemixes.Select(r => r.Id));
            Assert.AreEqual(RemixAttacks.FunkyExplosion, fresh.EquippedRemix);
            Assert.IsFalse(fresh.Katanas.Owns(KatanaIds.Goat));
            data.Katanas.Wear(KatanaIds.Goat);
            data.SaveTo(0);
            Assert.AreEqual(KatanaIds.Goat, data.Saved(0).katana);
            data.Katanas.Wear(KatanaIds.Funky);
            data.LoadFrom(0);
            Assert.AreEqual(KatanaIds.Goat, data.Katanas.Worn);
            foreach (OutfitView o in data.Outfits) Assert.IsNotNull(OutfitBonuses.Find(o.Id), o.Id);
        }

        [Test]
        public void TheGlossaryKnowsThem()
        {
            Assert.IsNotNull(Glossary.Find("Katana"));
            Assert.IsNotNull(Glossary.Find("Outfit bonus"));
            StringAssert.Contains("from the start", Glossary.Find("Remix Attack").Text);
            foreach (Katana k in Katanas.All)
                foreach (Term t in Glossary.All.Where(t => t.Group == TermGroup.Bonuses && k.Bonus.StartsWith(t.Name + ":")))
                    StringAssert.Contains(k.Name, t.Text, "the term says where else it comes from");
        }
    }
}

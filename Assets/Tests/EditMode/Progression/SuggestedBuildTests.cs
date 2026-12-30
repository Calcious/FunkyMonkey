using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>The suggested shuffle: only what he owns, always something else, better than blind luck, and honest about why.</summary>
    public class SuggestedBuildTests
    {
        private string folder;
        private Func<float> dice;
        private System.Random random;
        private GameServices services;
        private MoveLibrary library;
        private BuildShuffle shuffle;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "funky-tests-" + Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            GameProgress.UseStore(new ProgressStore(Path.Combine(folder, "progress.json"), Path.Combine(folder, "gamesave.json")));
            dice = GameServices.Dice;
            random = new System.Random(7);
            GameServices.Dice = () => (float)random.NextDouble();
            library = MoveLibrary.CreateStarting();
            shuffle = new BuildShuffle(library);
            services = new GameServices();
        }

        [TearDown]
        public void TearDown()
        {
            GameServices.Dice = dice;
            GameProgress.UseStore(null);
            UnityEngine.Object.DestroyImmediate(library);
            Directory.Delete(folder, true);
        }

        private void Beat(params string[] bosses)
        {
            GameProgress.NewGame();
            foreach (string boss in bosses) GameProgress.RecordVictory(boss);
        }

        private ShufflePool Pool(params string[] relics) => new ShufflePool
        {
            Moves = services.OwnedMoves, Techs = services.OwnedTechs, Remixes = services.OwnedRemixes, OffHands = services.OwnedOffHands, Relics = relics, Equipped = GameProgress.Loadout
        };

        private string[] Blind(IReadOnlyList<MoveView> owned) => Enumerable.Range(0, 5).Select(i =>
        {
            string[] fit = owned.Where(m => services.CanAssign((ComboSlot)i, m.Id)).Select(m => m.Id).ToArray();
            return fit[random.Next(fit.Length)];
        }).ToArray();

        private static IEnumerable<string[]> Collections()
        {
            yield return new string[0];
            foreach (string boss in BossIds.Standard) yield return new[] { boss };
            yield return new[] { BossIds.PunkRat, BossIds.SynthHawk, BossIds.BassPeacock };
            yield return BossIds.Standard;
            yield return BossIds.Standard.Append(BossIds.MainstreamMantis).ToArray();
        }

        [Test]
        public void OnlyWhatHeOwnsAndWhereItBelongs()
        {
            foreach (string[] beaten in Collections())
            {
                Beat(beaten);
                for (int press = 0; press < 30; press++)
                {
                    Suggestion found = services.Suggest(null);
                    CollectionAssert.AreEqual(found.Moves, GameProgress.Loadout);
                    for (int i = 0; i < 5; i++) Assert.IsTrue(services.CanAssign((ComboSlot)i, found.Moves[i]), found.Moves[i]);
                    Assert.IsTrue(GameProgress.Knows(services.EquippedTech));
                    Assert.AreEqual(found.Tech, services.EquippedTech);
                    Assert.IsTrue(GameProgress.OwnsOffHand(services.EquippedOffHand));
                    if (beaten.Length > 0) Assert.IsTrue(GameProgress.OwnsRemix(services.EquippedRemix)); else Assert.IsNull(services.EquippedRemix);
                }
            }
        }

        [Test]
        public void RelicsAreReadAndNeverChanged()
        {
            Beat(BossIds.Standard);
            GameProgress.RecordDuel(BossIds.MetalGoat, new DuelStats { seconds = 60f, closers = 100, act = 1 }, false, 300f);
            Assert.IsTrue(GameProgress.EquipRelic(RelicIds.Poison));
            for (int press = 0; press < 60; press++)
            {
                Suggestion found = services.Suggest(null);
                Assert.AreNotEqual("Critical", found.Idea?.Term.Name, "that relic takes criticals away");
            }
            CollectionAssert.AreEqual(new[] { RelicIds.Poison }, GameProgress.EquippedRelics);
        }

        [Test]
        public void EveryPressIsAnotherBuild()
        {
            foreach (string[] beaten in Collections().Skip(1))
            {
                Beat(beaten);
                var seen = new HashSet<string>();
                var used = new HashSet<string>();
                string last = string.Join(",", GameProgress.Loadout);
                for (int press = 0; press < 200; press++)
                {
                    string now = string.Join(",", services.Suggest(null).Moves);
                    Assert.AreNotEqual(last, now, "never the combo he already has");
                    seen.Add(last = now);
                    used.UnionWith(GameProgress.Loadout);
                }
                TestContext.WriteLine((beaten.Length > 8 ? "and Mantis" : beaten.Length > 3 ? "all eight" : string.Join(" ", beaten)) + ": " + seen.Count + " different builds, " + used.Count + " of " + services.OwnedMoves.Count + " moves");
                Assert.GreaterOrEqual(seen.Count, beaten.Length > 1 ? 25 : 4, string.Join(" ", beaten));
                Assert.GreaterOrEqual(used.Count, services.OwnedMoves.Count * 0.75f, string.Join(" ", beaten));
            }
        }

        [Test]
        public void WithOnlyHisOwnMovesHeKeepsThem()
        {
            Beat();
            Suggestion found = services.Suggest(null);
            CollectionAssert.AreEqual(MoveIds.Starting, found.Moves);
            Assert.IsNotEmpty(found.Line);
        }

        [Test]
        public void SuggestedBuildsBeatBlindOnes()
        {
            foreach (string[] beaten in Collections().Skip(1))
            {
                Beat(beaten);
                SuggestedBuild judge = shuffle.For(Pool());
                float suggested = 0f, blind = 0f;
                for (int i = 0; i < 200; i++)
                {
                    suggested += judge.Score(services.Suggest(null).Moves) / 200f;
                    blind += judge.Score(Blind(services.OwnedMoves)) / 200f;
                }
                TestContext.WriteLine((beaten.Length > 8 ? "and Mantis" : beaten.Length > 3 ? "all eight" : string.Join(" ", beaten)) + ": suggested " + suggested.ToString("0.00") + ", blind " + blind.ToString("0.00"));
                Assert.Greater(suggested, blind * (beaten.Length > 3 ? 2f : 1.15f), string.Join(" ", beaten));
            }
        }

        [Test]
        public void TheLineOnlySaysWhatIsReallyThere()
        {
            var tuning = new PlayerTuning();
            foreach (string[] beaten in Collections())
                foreach (string[] relics in new[] { new string[0], new[] { RelicIds.AirPower, RelicIds.StaggerPower } })
                {
                    Beat(beaten);
                    var forecast = new ComboForecast(relics);
                    for (int press = 0; press < 40; press++)
                    {
                        Suggestion found = shuffle.Roll(Pool(relics), null, GameServices.Dice);
                        BuildIdea idea = found.Idea;
                        if (idea == null) { StringAssert.Contains(BuildConfigs.Name(BuildConfigs.Of(found.Moves)), found.Line); continue; }
                        string about = found.Line + " " + found.How + " " + string.Join(", ", found.Moves);
                        Assert.IsTrue(Glossary.Parse(found.Line).Any(p => p.Term == idea.Term), "the word lights up: " + about);
                        forecast.Load(found.Moves.Select(id => MoveFacts.Of(library.Find(id), tuning)).ToArray());
                        float full = forecast.Rate(ComboForecast.All);
                        foreach (int giver in idea.Givers)
                        {
                            Assert.Less(forecast.Rate(ComboForecast.All & ~ComboForecast.Bit(giver)), full, "it does something: " + about);
                            StringAssert.Contains(MoveBrand.Headline(library.Find(found.Moves[giver]).displayName), found.How);
                            if (idea.Payoff < 0) continue;
                            Assert.Less(giver, idea.Payoff, "first the need, then the payoff: " + about);
                            if (!SuggestedWords.Meters.TryGetValue(idea.Term.Name, out ComboMeter meter)) continue;
                            float without = forecast.Meter(meter, idea.Payoff);
                            forecast.Rate(ComboForecast.All);
                            Assert.Greater(forecast.Meter(meter, idea.Payoff), without, "it reaches the payoff: " + about);
                        }
                        if (idea.Stat != null) Assert.Less(forecast.Rate(ComboForecast.All & ~ComboForecast.StatBit(idea.Stat.Value)), full, about);
                        if (idea.Relic != null) CollectionAssert.Contains(relics, idea.Relic);
                        if (idea.Payoff < 0) continue;
                        Assert.IsTrue(Glossary.Parse(MoveTraits.Of(found.Moves[idea.Payoff]).Text).Any(p => p.Term == idea.Term), "the payoff names it: " + about);
                        Assert.Less(forecast.Rate(ComboForecast.All & ~ComboForecast.Bit(idea.Payoff)), full, about);
                    }
                }
        }

        [Test]
        public void EveryWordFitsTheScreen()
        {
            UiTheme.EnsureLoaded();
            Beat(BossIds.Standard.Append(BossIds.MainstreamMantis).ToArray());
            foreach (Term keyword in LoadoutList.KeywordsInUse(services).Select(k => k.term).Append(null))
                for (int press = 0; press < 25; press++)
                {
                    Suggestion found = shuffle.Roll(Pool(), keyword, GameServices.Dice);
                    Assert.LessOrEqual(UiTheme.Body.Measure(found.Line), UiLayout.Loadout.InfoText.W, found.Line);
                    string how = BonusText.Fit(found.How, UiTheme.Body, UiLayout.Loadout.TraitText.W, 2);
                    Assert.IsFalse(how.EndsWith("..."), found.How);
                    string fits = BonusText.Fit(found.Fits, UiTheme.Body, UiLayout.Loadout.InfoBonus.W, 1);
                    Assert.IsFalse(fits.EndsWith("..."), found.Fits);
                }
        }

        [Test]
        public void AKeywordIsWhatTheBuildIsAbout()
        {
            Beat(BossIds.Standard.Append(BossIds.MainstreamMantis).ToArray());
            foreach (var (keyword, owned, all) in LoadoutList.KeywordsInUse(services))
            {
                int about = 0;
                Assert.AreEqual(all, owned, "he knows everything");
                for (int press = 0; press < 15; press++)
                {
                    Suggestion found = services.Suggest(keyword);
                    if (found.Idea?.Term == keyword) about++;
                    int users = found.Moves.Count(id => LoadoutList.Keywords(services.OwnedMoves.First(m => m.Id == id)).Contains(keyword));
                    Assert.Greater(users, 0, keyword.Name + ": " + found.Line);
                    Assert.IsTrue(found.Idea?.Term == keyword || found.How.StartsWith(keyword.Name + ": "), keyword.Name + ": " + found.How);
                }
                TestContext.WriteLine(keyword.Name + ": the idea of " + about + " of 15");
                if (new[] { "Volume", "Tempo", "Discord", "Critical", "Stagger" }.Contains(keyword.Name)) Assert.GreaterOrEqual(about, 11, keyword.Name);
            }
        }

        [Test]
        public void AKeywordNobodyKnowsIsLeftAside()
        {
            Beat();
            Assert.IsNotNull(services.Suggest(Glossary.Find("Discord")));
            CollectionAssert.AreEqual(MoveIds.Starting, GameProgress.Loadout);
        }

        [Test]
        public void TheForecastFollowsTheRules()
        {
            var tuning = new PlayerTuning();
            var forecast = new ComboForecast(new string[0]);
            foreach (string[] combo in new[] { MoveIds.Starting, MoveIds.McBamboo, new[] { MoveIds.LaserDrawRemix, MoveIds.NeonCrossRemix, MoveIds.BrokenChordRemix, MoveIds.StreetRiotRemix, MoveIds.EarthshakerRemix } })
            {
                forecast.Load(combo.Select(id => MoveFacts.Of(library.Find(id), tuning)).ToArray());
                forecast.Rate(ComboForecast.All);
                foreach (BonusStat stat in Enum.GetValues(typeof(BonusStat))) Assert.AreEqual(BuildBonuses.Total(combo, stat), forecast.Stat(stat), stat.ToString());
            }
            string[] many = { MoveIds.HornRushRemix, MoveIds.IronCleaveRemix, MoveIds.ForgeHammerRemix, MoveIds.SwarmRemix, MoveIds.FinalVerseRemix };
            var capped = new ComboForecast(new[] { RelicIds.Royalties });
            int cap = Relics.Find(RelicIds.Royalties).Effects.BonusCap;
            Assert.Greater(cap, 0);
            capped.Load(many.Select(id => MoveFacts.Of(library.Find(id), tuning)).ToArray());
            capped.Rate(ComboForecast.All);
            foreach (BonusStat stat in Enum.GetValues(typeof(BonusStat))) Assert.AreEqual(BuildBonuses.Total(many, stat, cap), capped.Stat(stat), "with a limit: " + stat);
            capped.Rate(ComboForecast.All & ~ComboForecast.Bit(ComboForecast.RelicPart));
            Assert.AreEqual(BuildBonuses.Total(many, BonusStat.BossDamage), capped.Stat(BonusStat.BossDamage), "without the relic there is no limit");
            Assert.LessOrEqual(ComboForecast.StatPart + Enum.GetValues(typeof(BonusStat)).Length, ComboForecast.ConfigPart, "every bonus has its own bit");
        }

        [Test]
        public void ItIsQuickEnoughForAPress()
        {
            Beat(BossIds.Standard);
            services.Suggest(null);
            GameProgress.RecordVictory(BossIds.PunkRat);
            var fresh = new GameServices();
            var watch = Stopwatch.StartNew();
            fresh.Suggest(null);
            double first = watch.Elapsed.TotalMilliseconds, most = 0;
            watch.Restart();
            for (int i = 0; i < 50; i++)
            {
                double before = watch.Elapsed.TotalMilliseconds;
                fresh.Suggest(null);
                most = Math.Max(most, watch.Elapsed.TotalMilliseconds - before);
            }
            TestContext.WriteLine("first press " + first.ToString("0") + " ms, later ones " + (watch.Elapsed.TotalMilliseconds / 50).ToString("0.0") + " ms, slowest " + most.ToString("0") + " ms");
            Assert.Less(first, 400);
            Assert.Less(watch.Elapsed.TotalMilliseconds / 50, 100);
        }

        /// <summary>For people to judge: Logs/suggested_builds.txt.</summary>
        [Test]
        public void ShowExamples()
        {
            var text = new StringBuilder();
            foreach (string[] beaten in new[] { BossIds.Standard, BossIds.Standard.Append(BossIds.MainstreamMantis).ToArray(), new[] { BossIds.MetalGoat }, new[] { BossIds.PunkRat } })
            {
                Beat(beaten);
                text.AppendLine(beaten.Length > 8 ? "WITH MAINSTREAM MANTIS" : beaten.Length > 1 ? "ALL EIGHT" : "ONLY " + BossCatalog.Find(beaten[0]).Name);
                for (int i = 0; i < 10; i++)
                {
                    Suggestion s = services.Suggest(null);
                    text.AppendLine(s.Score.ToString("0.00") + "  " + string.Join(" | ", s.Moves.Select(m => MoveBrand.Headline(library.Find(m).displayName))) + "  +  "
                        + services.OwnedTechs.First(t => t.Id == s.Tech).Name + ", " + RemixAttacks.Find(s.Remix).Name + ", " + OffHands.Find(s.OffHand).Name);
                    text.AppendLine("      " + s.Line + "  " + s.How + "  " + s.Fits);
                }
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/suggested_builds.txt", text.ToString());
        }
    }
}

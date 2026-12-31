using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Katanas and outfit bonuses as data, in the save and in the sums. What they do in a fight is in GearBonusPlayTests.</summary>
    public class KatanaTests
    {
        private string folder, file;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "funky-tests-" + Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            file = Path.Combine(folder, "progress.json");
            Restart();
        }

        [TearDown]
        public void TearDown()
        {
            GameProgress.UseStore(null);
            Directory.Delete(folder, true);
        }

        private void Restart() => GameProgress.UseStore(new ProgressStore(file, Path.Combine(folder, "gamesave.json")));
        private void Load(string json) { File.WriteAllText(file, json); Restart(); }
        private static readonly string[] Everybody = BossIds.Standard.Append(BossIds.MainstreamMantis).ToArray();

        // ---------- Data ----------

        [Test]
        public void EveryBossLeavesOneKatanaAndOneIsHisOwn()
        {
            Assert.AreEqual(10, Katanas.All.Length);
            Assert.That(Katanas.All.Select(k => k.Id), Is.Unique);
            Assert.That(Katanas.All.Select(k => k.Name), Is.Unique);
            CollectionAssert.AreEqual(new[] { "funky", "goat", "hawk", "crow", "dub", "rap", "punk", "owl", "pop", "mantis" }, Katanas.All.Select(k => k.Art));
            foreach (Katana k in Katanas.All) Assert.AreEqual("katana." + k.Art, k.Id);
            CollectionAssert.AreEquivalent(Everybody, Katanas.All.Where(k => k.Boss != null).Select(k => k.Boss));
            foreach (string boss in Everybody) Assert.AreEqual(boss, Katanas.BossOf(Katanas.OfBoss(boss).Id));
            Assert.IsNull(Katanas.OfBoss(null));
            Assert.IsNull(Katanas.BossOf(KatanaIds.Funky));
            Assert.IsNull(Katanas.Find("katana.nobody"));
            Assert.IsNull(Katanas.Find(null));
        }

        [Test]
        public void EveryOutfitGivesSomething() => CollectionAssert.AreEqual(OutfitIds.All, OutfitBonuses.All.Select(b => b.Outfit));

        [Test]
        public void TheWordsNameTheNumbers()
        {
            foreach (var (text, stats) in Katanas.All.Select(k => (k.Bonus, k.Stats)).Concat(OutfitBonuses.All.Select(b => (b.Bonus, b.Stats))))
            {
                Assert.AreEqual(1, stats.Length, text);
                StringAssert.Contains(stats[0].percent + "%", text);
                StringAssert.EndsWith(".", text);
            }
            foreach (Katana k in Katanas.All) Assert.AreEqual(1, k.Story.Count(c => c == '.'), k.Name + " has one sentence");
        }

        [Test]
        public void KatanasAttackAndOutfitsProtect()
        {
            var attack = Katanas.All.SelectMany(k => k.Stats).Select(s => s.stat);
            Assert.That(attack, Is.Unique, "every katana gives something else");
            Assert.That(OutfitBonuses.All.SelectMany(b => b.Stats).Select(s => s.stat), Is.Unique);
        }

        // ---------- The save ----------

        [Test]
        public void ANewGameHasHisOwnKatanaOnly()
        {
            GameProgress.NewGame();
            Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana);
            foreach (Katana k in Katanas.All) Assert.AreEqual(k.Boss == null, GameProgress.OwnsKatana(k.Id), k.Id);
            Assert.IsFalse(GameProgress.SetKatana(KatanaIds.Goat), "not his yet");
            Assert.IsFalse(GameProgress.SetKatana("katana.nobody"));
            Assert.IsFalse(GameProgress.SetKatana(null));
            Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana);
            Assert.IsFalse(GameProgress.KatanaIsNew(KatanaIds.Funky), "it always hung there");
        }

        [Test]
        public void TheFirstWinBringsItOnceAndTheArrivalPlaysOnce()
        {
            GameProgress.NewGame();
            Assert.IsTrue(GameProgress.RecordVictory(BossIds.MetalGoat));
            Assert.IsTrue(GameProgress.OwnsKatana(KatanaIds.Goat));
            Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana, "nothing is swapped behind his back");
            Assert.IsTrue(GameProgress.KatanaIsNew(KatanaIds.Goat));
            GameProgress.RememberKatana(KatanaIds.Hawk);   // not his: nothing happens
            GameProgress.RememberKatana(KatanaIds.Goat);
            GameProgress.RememberKatana(KatanaIds.Goat);
            Assert.IsFalse(GameProgress.RecordVictory(BossIds.MetalGoat), "a rematch brings nothing");
            Restart();
            Assert.IsFalse(GameProgress.KatanaIsNew(KatanaIds.Goat));
            Assert.AreEqual(2, Katanas.All.Count(k => GameProgress.OwnsKatana(k.Id)));
            GameProgress.RecordVictory(BossIds.SynthHawk);
            Assert.IsTrue(GameProgress.KatanaIsNew(KatanaIds.Hawk));
        }

        [Test]
        public void OlderSavesGetTheKatanasOfTheirBossesAndHisRemixAttack([Values(1, 2, 3, 4, 5, 6)] int version)
        {
            Load("{\"version\":" + version + ",\"completedLevels\":[\"" + BossIds.SynthHawk + "\",\"" + BossIds.MainstreamMantis + "\"],\"remixAttack\":\"\"}");
            Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana);
            CollectionAssert.AreEquivalent(new[] { KatanaIds.Funky, KatanaIds.Hawk, KatanaIds.Mantis }, Katanas.All.Where(k => GameProgress.OwnsKatana(k.Id)).Select(k => k.Id));
            Assert.AreEqual(RemixAttacks.FunkyExplosion, GameProgress.RemixAttack);
            GameProgress.Save();
            StringAssert.Contains("\"version\": 7", File.ReadAllText(file).Replace("\"version\":7", "\"version\": 7"));
        }

        [Test]
        public void APrototypeSaveComesAlongToo()
        {
            File.WriteAllText(Path.Combine(folder, "gamesave.json"), "{\"completedLevels\":[\"" + BossIds.MetalGoat + "\"]}");
            Restart();
            Assert.IsTrue(GameProgress.OwnsKatana(KatanaIds.Goat));
            Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana);
            Assert.AreEqual(RemixAttacks.FunkyExplosion, GameProgress.RemixAttack);
        }

        [Test]
        public void AChosenRemixAttackStays()
        {
            Load("{\"version\":6,\"completedLevels\":[\"" + BossIds.SynthHawk + "\"],\"remixAttack\":\"" + RemixAttacks.MidnightConvertible + "\"}");
            Assert.AreEqual(RemixAttacks.MidnightConvertible, GameProgress.RemixAttack);
        }

        [Test]
        public void UnknownAndUnearnedIdsFallBack([Values("katana.nobody", "katana.goat", "")] string katana)
        {
            Load("{\"version\":7,\"completedLevels\":[\"" + BossIds.SynthHawk + "\"],\"katana\":\"" + katana + "\",\"remixAttack\":\"special.nobody\",\"seenKatanas\":[\"katana.hawk\",\"katana.hawk\",\"katana.goat\",\"x\",\"\"]}");
            Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana);
            Assert.AreEqual(RemixAttacks.FunkyExplosion, GameProgress.RemixAttack);
            Assert.IsFalse(GameProgress.KatanaIsNew(KatanaIds.Hawk));
            GameProgress.RecordVictory(BossIds.MetalGoat);
            Assert.IsTrue(GameProgress.KatanaIsNew(KatanaIds.Goat), "what the file claimed about a katana he did not own is forgotten");
        }

        [Test]
        public void TheSaveCleansItsListOfSeenKatanas()
        {
            var data = new ProgressData { completedLevels = { BossIds.SynthHawk }, seenKatanas = new List<string> { KatanaIds.Hawk, KatanaIds.Hawk, KatanaIds.Funky, null, "x" } };
            data.Sanitize();
            CollectionAssert.AreEqual(new[] { KatanaIds.Hawk }, data.seenKatanas);
            data.seenKatanas = null;
            data.Sanitize();
            Assert.IsEmpty(data.seenKatanas);
        }

        [Test]
        public void SavedCombosRememberTheKatanaAndOlderOnesLeaveItAlone()
        {
            Load("{\"version\":6,\"completedLevels\":[\"" + BossIds.SynthHawk + "\"],\"savedLoadouts\":[{\"slot\":3,\"moves\":[" + string.Join(",", MoveIds.Starting.Select(m => "\"" + m + "\"")) + "]}]}");
            var services = new GameServices();
            int changed = 0, saved = 0;
            void Changed() => changed++;
            void Saved() => saved++;
            GameServices.KatanaChanged += Changed;
            UiSignals.GameSaved += Saved;
            try
            {
                Assert.IsTrue(GameServices.WearKatana(KatanaIds.Hawk));
                Assert.IsFalse(GameServices.WearKatana(KatanaIds.Hawk), "worn already");
                Assert.IsFalse(GameServices.WearKatana(KatanaIds.Goat), "not his");
                Assert.AreEqual(1, changed);
                Assert.AreEqual(1, saved);
                services.SaveTo(0);
                Assert.IsTrue(services.LoadFrom(3), "an old combo");
                Assert.AreEqual(KatanaIds.Hawk, GameProgress.Katana);
                Assert.AreEqual(1, changed);
                GameServices.WearKatana(KatanaIds.Funky);
                Restart();
                Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana);
                Assert.IsTrue(services.LoadFrom(0));
                Assert.AreEqual(KatanaIds.Hawk, GameProgress.Katana);
                Assert.AreEqual(3, changed, "whoever draws it hears of it");
            }
            finally { GameServices.KatanaChanged -= Changed; UiSignals.GameSaved -= Saved; }
        }

        // ---------- The sums ----------

        [Test]
        public void MovesKatanaAndOutfitAddUp()
        {
            var totals = new BuildTotals(MoveIds.McBamboo, KatanaIds.Goat, OutfitIds.GoldenEra);
            Assert.AreEqual(48 + 30 + 15, totals[BonusStat.Stagger]);
            Assert.AreEqual(6 + 8, new BuildTotals(MoveIds.Starting, KatanaIds.Funky, OutfitIds.Classic)[BonusStat.CriticalChance]);
            Assert.AreEqual(72 + 40, new BuildTotals(MoveIds.EmoOwl, KatanaIds.Owl, null)[BonusStat.LastWords], "extra damage has no ceiling");
            foreach (BonusStat stat in Enum.GetValues(typeof(BonusStat)))
            {
                Assert.AreEqual(BuildBonuses.Total(MoveIds.Starting, stat), new BuildTotals(MoveIds.Starting, null, null)[stat], stat.ToString());
                Assert.AreEqual(BuildBonuses.Total(MoveIds.Starting, stat), new BuildTotals(MoveIds.Starting, "katana.nobody", "rags")[stat], stat.ToString());
            }
        }

        [Test]
        public void TheRelicThatLimitsMovesLeavesKatanaAndOutfitAlone()
        {
            Assert.AreEqual(2 * 8 + 30 + 15, new BuildTotals(new[] { MoveIds.MicCheckRemix, MoveIds.FlowStateRemix, MoveIds.BarBreakerRemix, MoveIds.FunkyCyclone, MoveIds.Execution }, KatanaIds.Goat, OutfitIds.GoldenEra, 2)[BonusStat.Stagger]);
        }

        [Test]
        public void TheForecastReadsTheSameNumbersAsTheFight()
        {
            MoveLibrary library = MoveLibrary.CreateStarting();
            var tuning = new PlayerTuning();
            try
            {
                foreach (string[] combo in new[] { MoveIds.Starting, MoveIds.EmoOwl, new[] { MoveIds.HornRushRemix, MoveIds.IronCleaveRemix, MoveIds.ForgeHammerRemix, MoveIds.SwarmRemix, MoveIds.FinalVerseRemix } })
                    foreach (string relic in new[] { null, RelicIds.Royalties })
                        foreach (Katana k in Katanas.All)
                            foreach (string outfit in OutfitIds.All)
                            {
                                string[] worn = relic == null ? new string[0] : new[] { relic };
                                var forecast = new ComboForecast(worn, k.Id, outfit);
                                forecast.Load(combo.Select(id => MoveFacts.Of(library.Find(id), tuning)).ToArray());
                                forecast.Rate(ComboForecast.All);
                                var fight = new BuildTotals(combo, k.Id, outfit, Relics.Total(worn).BonusCap);
                                foreach (BonusStat stat in Enum.GetValues(typeof(BonusStat))) Assert.AreEqual(fight[stat], forecast.Stat(stat), k.Name + ", " + outfit + ", " + stat);
                            }
            }
            finally { UnityEngine.Object.DestroyImmediate(library); }
        }

        [Test]
        public void EveryKatanaThatStrikesHarderIsWorthMoreInTheForecast()
        {
            MoveLibrary library = MoveLibrary.CreateStarting();
            var tuning = new PlayerTuning();
            float Rate(string katana, string outfit, params string[] relics)
            {
                var forecast = new ComboForecast(relics, katana, outfit);
                forecast.Load(MoveIds.Starting.Select(id => MoveFacts.Of(library.Find(id), tuning)).ToArray());
                return forecast.Rate(ComboForecast.All);
            }
            try
            {
                float bare = Rate(null, null);
                foreach (Katana k in Katanas.All.Where(k => k.Id != KatanaIds.Rap)) Assert.Greater(Rate(k.Id, null), bare * 1.005f, k.Name);
                Assert.AreEqual(bare, Rate(KatanaIds.Rap, null), 1e-3f, "the meter is no damage of the combo");
                foreach (string outfit in new[] { OutfitIds.Hitmaker, OutfitIds.GoldenEra, OutfitIds.MainStage }) Assert.Greater(Rate(null, outfit), bare, outfit);
                foreach (string outfit in new[] { OutfitIds.Classic, OutfitIds.TourShirt, OutfitIds.NeonRider, OutfitIds.Nocturne }) Assert.AreEqual(bare, Rate(null, outfit), 1e-3f, outfit);
                Assert.AreEqual(Rate(null, null, RelicIds.Poison), Rate(KatanaIds.Funky, null, RelicIds.Poison), 1e-3f, "that relic takes criticals away");
            }
            finally { UnityEngine.Object.DestroyImmediate(library); }
        }

        [Test]
        public void ASuggestionNeverSwapsKatanaOrOutfit()
        {
            foreach (string boss in Everybody) GameProgress.RecordVictory(boss);
            GameServices.WearKatana(KatanaIds.Pop);
            GameProgress.SetOutfit(OutfitIds.MainStage);
            var services = new GameServices();
            Func<float> dice = GameServices.Dice;
            var random = new Random(3);
            GameServices.Dice = () => (float)random.NextDouble();
            try
            {
                for (int i = 0; i < 5; i++) { Assert.IsNotNull(services.Suggest(null)); services.Randomize(); }
            }
            finally { GameServices.Dice = dice; }
            Assert.AreEqual(KatanaIds.Pop, GameProgress.Katana);
            Assert.AreEqual(OutfitIds.MainStage, GameProgress.Outfit);
        }

        [Test]
        public void HisOwnRemixAttackIsFirstInTheMenu()
        {
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.MetalGoat);
            CollectionAssert.AreEqual(new[] { RemixAttacks.FunkyExplosion, RemixAttacks.HellOfASolo }, new GameServices().OwnedRemixes.Select(r => r.Id));
            Assert.IsNull(RemixAttacks.OfBoss(null));
        }
    }
}

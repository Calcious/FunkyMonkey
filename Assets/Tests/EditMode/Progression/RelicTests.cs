using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    public class RelicTests
    {
        private string folder, file;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "funky-relics-" + Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            file = Path.Combine(folder, "progress.json");
            Restart();
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            GameProgress.UseStore(null);
            Directory.Delete(folder, true);
        }

        private void Restart() => GameProgress.UseStore(new ProgressStore(file, file + ".none"));
        private static void Fight(int dodges, int flasks, int closers, bool won = false) =>
            GameProgress.RecordDuel(BossIds.MetalGoat, new DuelStats { seconds = 60f, perfectDodges = dodges, flasksRegained = flasks, closers = closers, act = 1 }, won, 300f);

        [Test]
        public void ChallengesAddUpOverLostAndWonFightsAndSurviveRestart()
        {
            Fight(60, 1, 99);
            Assert.IsFalse(GameProgress.HasRelic(RelicIds.Speed));
            Assert.IsFalse(GameProgress.EquipRelic(RelicIds.Speed), "locked");
            Restart();
            Fight(40, 1, 1, true);
            Assert.IsTrue(GameProgress.HasRelic(RelicIds.Speed));
            Assert.IsTrue(GameProgress.HasRelic(RelicIds.Poison));
            Assert.IsFalse(GameProgress.HasRelic(RelicIds.Regeneration));
            Assert.IsTrue(GameProgress.EquipRelic(RelicIds.Speed));
            Restart();
            CollectionAssert.AreEqual(new[] { RelicIds.Speed }, GameProgress.EquippedRelics);
            Assert.IsTrue(GameProgress.RemoveRelic(RelicIds.Speed));
            GameProgress.NewGame();
            Assert.IsFalse(GameProgress.HasRelic(RelicIds.Speed));
        }

        [Test]
        public void EveryChallengeCountsSomethingOfItsOwn()
        {
            var fight = new DuelStats { perfectDodges = 1, flasksRegained = 2, closers = 3, flasksUsed = 4, staggers = 5, airHits = 6, staggeredHits = 7, remixes = 8, timesStaggered = 9, damageDealt = 10.4f };
            var counts = new ChallengeCounts();
            counts.Add(fight);
            counts.Add(fight);
            var seen = Relics.All.Where(r => r.Boss == null).Select(r => counts.Of(r.Challenge)).ToArray();
            CollectionAssert.IsSubsetOf(new[] { 2, 4, 6, 8, 10, 12, 14, 16, 18, 20 }, seen);   // two relics ask for staggers
        }

        [Test]
        public void SiphonIsEarnedWithDamageOverManyFights()
        {
            for (int i = 0; i < 4; i++)
            {
                Assert.IsFalse(GameProgress.HasRelic(RelicIds.Siphon));
                Restart();
                GameProgress.RecordDuel(BossIds.MetalGoat, new DuelStats { seconds = 60f, damageDealt = 3999.6f, act = 1 }, false, 300f);
            }
            Assert.AreEqual(4 * 3999, GameProgress.ChallengeCount(RelicChallenge.DamageDealt), 4);
            Assert.IsTrue(GameProgress.HasRelic(RelicIds.Siphon));
        }

        [Test]
        public void ASaveFromBeforeDamageWasCountedKeepsItsOtherCounts()
        {
            File.WriteAllText(file, "{\"version\":6,\"completedLevels\":[],\"challenges\":{\"closers\":120,\"staggers\":7}}");
            Restart();
            Assert.AreEqual(120, GameProgress.ChallengeCount(RelicChallenge.ClosersLanded));
            Assert.AreEqual(0, GameProgress.ChallengeCount(RelicChallenge.DamageDealt));
        }

        [Test]
        public void AnOlderSaveLoadsWithoutRelicsAndABadOneIsRepaired()
        {
            File.WriteAllText(file, "{\"version\":3,\"completedLevels\":[\"" + BossIds.MetalGoat + "\"]}");
            Restart();
            Assert.IsTrue(GameProgress.IsCleared(BossIds.MetalGoat));
            Assert.IsEmpty(GameProgress.EquippedRelics);
            var data = new ProgressData();
            data.equippedRelics.AddRange(new[] { "nonsense", RelicIds.Poison });
            data.Sanitize();
            Assert.IsEmpty(data.equippedRelics, "not unlocked, so not worn");
        }

        [Test]
        public void EveryRelicGivesAndTakes()
        {
            foreach (RelicDefinition r in Relics.All)
            {
                Assert.IsNotEmpty(r.Gain);
                Assert.IsNotEmpty(r.Cost);
                Assert.IsNotEmpty(r.Condition);
                Assert.Greater(r.Target, 0);
            }
            RelicEffects all = Relics.Total(Relics.All.Select(r => r.Id));
            Assert.IsTrue(all.NoCriticals);
            Assert.AreEqual(0.05f, all.Poison, 1e-5f);
            Assert.AreEqual(10f, all.PoisonSeconds);
            Assert.AreEqual(0.01f, all.Regeneration, 1e-5f);
            Assert.AreEqual(-0.1f, all.MaxHealth, 1e-5f);
            Assert.AreEqual(0.1f, all.Speed, 1e-5f);
            Assert.AreEqual(1.1f, all.DamageTaken, 1e-5f);
            Assert.AreEqual(1, all.ExtraRefills);
            Assert.AreEqual(0.5f, all.FlaskHeal);
            Assert.AreEqual(-0.25f, all.DamageTakenAttacking, 1e-5f);
            Assert.AreEqual(0.15f, all.DamageTakenIdle, 1e-5f);
            Assert.AreEqual(0.25f, all.AirDamage, 1e-5f);
            Assert.AreEqual(0.25f, all.AirDamageTaken, 1e-5f);
            Assert.AreEqual(0.2f, all.Stagger, 1e-5f);
            Assert.AreEqual(-0.4f, all.Damage, 1e-5f);
            Assert.AreEqual(0.1f, all.Siphon, 1e-5f);
            Assert.AreEqual(0.5f, all.RemixDamage, 1e-5f);
            Assert.AreEqual(-0.5f, all.RemixGain, 1e-5f);
            Assert.AreEqual(1, all.FlasksOnStagger);
            Assert.AreEqual(-0.25f, all.StaggerTaken, 1e-5f);
            Assert.AreEqual(0.25f, all.StaggeredLonger, 1e-5f);
        }

        [Test]
        public void BossOutfitsAreEarned()
        {
            GameProgress.SetOutfit(OutfitIds.TourShirt);
            Assert.AreEqual(OutfitIds.Classic, GameProgress.Outfit);
            GameProgress.RecordVictory(BossIds.MetalGoat);
            GameProgress.SetOutfit(OutfitIds.TourShirt);
            Assert.AreEqual(OutfitIds.TourShirt, GameProgress.Outfit);
            Assert.IsFalse(GameProgress.OwnsOutfit(OutfitIds.NeonRider));
            GameProgress.RecordVictory(BossIds.SynthHawk);
            Assert.IsTrue(GameProgress.OwnsOutfit(OutfitIds.NeonRider));
        }

        [Test]
        public void FullscreenIsOnUnlessTurnedOff()
        {
            const string key = "display.fullscreen";
            bool had = PlayerPrefs.HasKey(key);
            int before = PlayerPrefs.GetInt(key, 1);
            try
            {
                PlayerPrefs.DeleteKey(key);
                Assert.IsTrue(DisplaySettings.Fullscreen);
                DisplaySettings.Fullscreen = false;
                Assert.IsFalse(DisplaySettings.Fullscreen);
            }
            finally { if (had) PlayerPrefs.SetInt(key, before); else PlayerPrefs.DeleteKey(key); }
        }
    }
}

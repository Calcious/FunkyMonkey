using System.Collections.Generic;
using System.IO;
using System.Linq;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>What beating Mainstream Mantis gives, and that it gives it once.</summary>
    public class MantisRewardTests
    {
        private MoveLibrary library;
        private string save;

        [SetUp]
        public void SetUp()
        {
            library = MoveLibrary.CreateStarting();
            save = Path.Combine(Application.temporaryCachePath, "mantis_rewards.json");
            if (File.Exists(save)) File.Delete(save);
            Restart();
            GameProgress.NewGame();
        }

        private void Restart() => GameProgress.UseStore(new ProgressStore(save, save + ".none"));

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(library);
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        // ---------- Moves ----------

        [Test]
        public void TheTenMovesKeepTheTimesOfTheirPictures()
        {
            var beats = new[]
            {
                new[] { 0.16f }, new[] { 0.25f, 0.295f, 0.341f }, new[] { 0.46f }, Enumerable.Range(0, 10).Select(i => 0.116f + i * 0.0698f).Append(0.814f).ToArray(), new[] { 0.711f, 0.763f, 0.816f },
                new[] { 0.07f, 0.22f }, new[] { 0.09f, 0.23f, 0.36f }, new[] { 0.2f, 0.37f }, new[] { 0.12f, 0.26f, 0.4f, 0.52f }, new[] { 0.42f, 0.6f }
            };
            var seconds = new[] { 0.42f, 0.636f, 0.72f, 0.977f, 1.105f };
            string[] ids = MoveIds.Mantis.Concat(MoveIds.True).ToArray();
            for (int i = 0; i < 10; i++)
            {
                MoveDefinition m = library.Find(ids[i]);
                Assert.IsTrue(m.Validate(out string error), error);
                Assert.IsTrue(m.IsEligible((ComboSlot)(i % 5)) && m.eligibleSlots.Count == 1, m.id);
                Assert.AreEqual(beats[i].Length, m.hits.Count, m.id);
                for (int h = 0; h < beats[i].Length; h++) Assert.AreEqual(beats[i][h], m.hits[h].time, 1e-3f, m.id);
                if (i < 5) Assert.AreEqual(seconds[i], m.Duration, 2e-3f, m.id);
                Assert.AreEqual(1, m.hits.Count(h => h.heavy) + (i % 5 == 4 ? 0 : 1), m.id);
            }
        }

        [Test]
        public void TheTrueStyleIsTheSameIdeaWithOneMoreBeat()
        {
            for (int i = 0; i < 5; i++)
            {
                MoveDefinition old = library.Find(MoveIds.Starting[i]), now = library.Find(MoveIds.True[i]);
                Assert.AreEqual(old.clip, now.clip);
                Assert.AreEqual(old.hits.Count + 1, now.hits.Count, now.id);
                for (int h = 0; h < old.hits.Count; h++) Assert.AreEqual(old.hits[h].time, now.hits[h].time, 1e-4f);
                Assert.Greater(now.hits.Sum(h => h.damage), old.hits.Sum(h => h.damage));
                Assert.LessOrEqual(now.Duration, old.Duration + 0.02f, now.id);
                Assert.IsNull(MoveIds.BossOf(now.id), "they are his own");
                Assert.AreEqual(BossIds.MainstreamMantis, MoveIds.UnlockedBy(now.id));
            }
        }

        [Test]
        public void TheSetsAreMeasuredLikeTheOthers()
        {
            float PerSecond(string[] set) => set.Sum(id => library.Find(id).hits.Sum(h => h.damage)) / set.Sum(id => library.Find(id).CancelTime);
            float[] others = BossIds.Standard.Select(b => PerSecond(MoveIds.SetOf(b))).Append(PerSecond(MoveIds.Starting)).ToArray();
            Assert.That(PerSecond(MoveIds.Mantis), Is.InRange(others.Min() * 0.95f, others.Max() * 1.1f));
            Assert.That(PerSecond(MoveIds.True), Is.GreaterThan(PerSecond(MoveIds.Starting)).And.LessThan(others.Max() * 1.35f), "a reward for the last boss, not a cheat");
        }

        // ---------- Bonus and relic ----------

        [Test]
        public void StillnessIsHisBonusAndNoStagger()
        {
            Assert.AreEqual(30, BuildBonuses.Total(MoveIds.Mantis, BonusStat.Stillness));
            Assert.AreEqual(0, BuildBonuses.Total(MoveIds.Mantis, BonusStat.Stagger), "that belongs to MC Bamboo");
            Assert.AreEqual(1f, Relics.Total(new[] { RelicIds.Royalties }).Stagger + 1f, 1e-6f);
            StringAssert.Contains("30%", BonusText.Lines(MoveIds.Mantis)[0].First);
        }

        [Test]
        public void RoyaltiesPaysForThreeTeachersAndCountsTwoMovesAtMost()
        {
            RelicEffects paid = Relics.Total(new[] { RelicIds.Royalties });
            Assert.AreEqual(0.15f, paid.TeachersDamage, 1e-5f);
            Assert.AreEqual(2, paid.BonusCap);
            Assert.AreEqual(3, BuildBonuses.Teachers(new[] { MoveIds.SignHereRemix, MoveIds.RustCutRemix, MoveIds.IronCleaveRemix, MoveIds.Rake, MoveIds.TrueExecution }), "Funky himself is no teacher");
            string[] goat = { MoveIds.HornRushRemix, MoveIds.IronCleaveRemix, MoveIds.ForgeHammerRemix, MoveIds.FunkyCyclone, MoveIds.Execution };
            Assert.AreEqual(15, BuildBonuses.Total(goat, BonusStat.BossDamage));
            Assert.AreEqual(10, BuildBonuses.Total(goat, BonusStat.BossDamage, 2));
            Assert.AreEqual(15, BuildBonuses.Total(goat, BonusStat.BossDamage, 0), "0 is no limit");
        }

        // ---------- Unlocks ----------

        [Test]
        public void NothingOfHisIsThereBefore()
        {
            foreach (string id in MoveIds.Mantis.Concat(MoveIds.True).Append(MoveTechIds.StandStill)) Assert.IsFalse(GameProgress.Knows(id), id);
            Assert.IsFalse(GameProgress.OwnsRemix(RemixAttacks.GreatestHits));
            Assert.IsFalse(GameProgress.OwnsOffHand(OffHands.GoldRecord));
            Assert.IsFalse(GameProgress.OwnsOutfit(OutfitIds.Hitmaker));
            Assert.IsFalse(GameProgress.HasRelic(RelicIds.Royalties));
        }

        [Test]
        public void HisVictoryGivesEverythingOnceAndItSurvivesARestart()
        {
            foreach (string b in BossIds.Standard) GameProgress.RecordVictory(b);
            int rivals = GameProgress.Rivals(BossIds.MetalGoat);
            Assert.IsTrue(GameProgress.RecordVictory(BossIds.MainstreamMantis, out List<string> relics));
            CollectionAssert.AreEqual(new[] { RelicIds.Royalties }, relics);
            Assert.IsFalse(GameProgress.RecordVictory(BossIds.MainstreamMantis, out relics), "a rematch is no first victory");
            Assert.IsEmpty(relics ?? new List<string>());
            Restart();
            GameProgress.Continue();
            foreach (string id in MoveIds.Mantis.Concat(MoveIds.True).Append(MoveTechIds.StandStill)) Assert.IsTrue(GameProgress.Knows(id), id);
            Assert.IsTrue(GameProgress.OwnsRemix(RemixAttacks.GreatestHits));
            Assert.IsTrue(GameProgress.OwnsOffHand(OffHands.GoldRecord));
            Assert.IsTrue(GameProgress.OwnsOutfit(OutfitIds.Hitmaker));
            Assert.IsTrue(GameProgress.HasRelic(RelicIds.Royalties));
            Assert.AreEqual(rivals, GameProgress.Rivals(BossIds.MetalGoat), "he is nobody's rival");
            Assert.AreEqual(BossIds.Standard.Length, GameProgress.ClearedCount, "the count of the eight stays as it was");
        }

        [Test]
        public void HisThingsCanBeEquippedAndStayEquipped()
        {
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            var services = new GameServices();
            Assert.IsTrue(services.OwnsSet(BossIds.MainstreamMantis) && services.OwnsSet(MoveIds.TrueStyle));
            Assert.IsTrue(services.EquipSet(BossIds.MainstreamMantis));
            CollectionAssert.AreEqual(MoveIds.Mantis, GameProgress.Loadout);
            Assert.IsTrue(services.EquipSet(MoveIds.TrueStyle));
            Assert.IsTrue(GameProgress.SaveLoadout(0), "it can be kept as a preset");
            services.EquipTech(MoveTechIds.StandStill);
            services.EquipRemix(RemixAttacks.GreatestHits);
            services.EquipOffHand(OffHands.GoldRecord);
            services.Wear(OutfitIds.Hitmaker);
            Assert.IsTrue(services.Toggle(RelicIds.Royalties));
            Assert.AreEqual(2, services.BonusCap);
            Restart();
            GameProgress.Continue();
            CollectionAssert.AreEqual(MoveIds.True, GameProgress.Loadout);
            Assert.AreEqual(MoveTechIds.StandStill, GameProgress.EquippedMoveTech);
            Assert.AreEqual(RemixAttacks.GreatestHits, GameProgress.RemixAttack);
            Assert.AreEqual(OffHands.GoldRecord, GameProgress.OffHand);
            Assert.AreEqual(OutfitIds.Hitmaker, GameProgress.Outfit);
            CollectionAssert.Contains(GameProgress.EquippedRelics, RelicIds.Royalties);
        }

        [Test]
        public void TheMenusKnowHimBeforeAndAfter()
        {
            var services = new GameServices();
            Assert.AreEqual("Stand Still", services.LockedTechs.Last().Name);
            Assert.AreEqual(9, services.LockedMoves(ComboSlot.Solo).Count, "one from everybody; the true style is a surprise");
            Assert.IsFalse(RematchScreen.Beaten(services).Contains(BossCatalog.Mantis));
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            Assert.AreEqual(8, services.LockedMoves(ComboSlot.Solo).Count);
            Assert.AreEqual(BossCatalog.Mantis, RematchScreen.Beaten(services).Last());
            foreach (Track t in TrackCatalog.Of(BossIds.MainstreamMantis)) Assert.AreEqual(t.Name, TrackCatalog.NameOf(t.Id));
            int rows = TrackCatalog.Of(BossIds.MainstreamMantis).Length + 1;
            Assert.LessOrEqual(UiLayout.Jukebox.TrackRow(rows - 1, rows).Bottom, UiLayout.Jukebox.Tracks.Bottom);
            Assert.GreaterOrEqual(UiLayout.Jukebox.Shelf(10).X, 24);
            Assert.GreaterOrEqual(UiLayout.Arcade.Rival(0, 9).X, 24);
        }

        // ---------- Attributes ----------

        [Test]
        public void HisAttributesDoWhatTheySay()
        {
            var flow = new ComboFlow { Roll = () => 0.99f };
            var fresh = new FunkyNow { HealthShare = 1f };
            void Play(string id, ComboSlot slot, int hits) { flow.Begin(id, slot, fresh); for (int i = 0; i < hits; i++) flow.Land(10f, false); }
            Play(MoveIds.SignHereRemix, ComboSlot.Opener, 1);
            Assert.AreEqual(ComboRules.AdvanceVolume, flow.Volume);
            Assert.AreEqual(ComboRules.AdvanceTempo, flow.Tempo);
            Play(MoveIds.FinePrintRemix, ComboSlot.Groove, 2);
            Play(MoveIds.LeafSwayRemix, ComboSlot.Chorus, 0);
            Assert.IsFalse(flow.SureCritical, "two of three are not enough");
            flow.End();
            Play(MoveIds.QuickDraw, ComboSlot.Opener, 0);
            Play(MoveIds.FinePrintRemix, ComboSlot.Groove, 3);
            int before = flow.Volume;
            Play(MoveIds.LeafSwayRemix, ComboSlot.Chorus, 1);
            Assert.IsTrue(flow.SureCritical);
            Assert.AreEqual(before + ComboRules.MedleyVolume, flow.Volume, "one other style: his own");
            Play(MoveIds.SwarmRemix, ComboSlot.Solo, 0);
            float first = flow.DamageTimes(false, false);
            for (int i = 0; i < 4; i++) flow.Land(1f, false);
            Assert.AreEqual(first * 1.2f, flow.DamageTimes(false, false), 1e-3f);
            flow.End();
            Play(MoveIds.FinalCutRemix, ComboSlot.Closer, 0);
            Assert.AreEqual(1f, flow.DamageTimes(false, false), 1e-4f);
            flow.StoreVolume(ComboRules.TopperVolume);
            flow.End();
            flow.StoreVolume(ComboRules.TopperVolume);
            Play(MoveIds.SignHereRemix, ComboSlot.Opener, 1);
            Play(MoveIds.FinalCutRemix, ComboSlot.Closer, 0);
            Assert.AreEqual(1.5f, flow.DamageTimes(false, false), 1e-4f);
        }
    }
}

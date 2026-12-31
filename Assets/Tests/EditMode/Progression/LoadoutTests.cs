using System.IO;
using System.Linq;
using NUnit.Framework;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Remix Attacks in the save, the dice and the ten saved combos.</summary>
    public class LoadoutTests
    {
        private string folder, file, legacy;
        private System.Func<float> dice;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "funky-tests-" + Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            file = Path.Combine(folder, "progress.json");
            legacy = Path.Combine(folder, "gamesave.json");
            dice = GameServices.Dice;
            Restart();
        }

        [TearDown]
        public void TearDown()
        {
            GameServices.Dice = dice;
            GameProgress.UseStore(null);
            Directory.Delete(folder, true);
        }

        private void Restart() => GameProgress.UseStore(new ProgressStore(file, legacy));

        [Test]
        public void OneRemixAttackIsHisOwnAndEveryBossTeachesOne()
        {
            GameProgress.NewGame();
            Assert.AreEqual(RemixAttacks.FunkyExplosion, GameProgress.RemixAttack, "known from the start and equipped");
            Assert.IsFalse(GameProgress.SetRemixAttack(RemixAttacks.Unplugged));
            GameProgress.RecordVictory(BossIds.KurtCrowbain);
            Assert.AreEqual(RemixAttacks.FunkyExplosion, GameProgress.RemixAttack, "nothing is swapped behind his back");
            Assert.IsTrue(GameProgress.SetRemixAttack(RemixAttacks.Unplugged));
            GameProgress.RecordVictory(BossIds.MetalGoat);
            Assert.AreEqual(RemixAttacks.Unplugged, GameProgress.RemixAttack);
            Assert.IsTrue(GameProgress.SetRemixAttack(RemixAttacks.HellOfASolo));
            Restart();
            Assert.AreEqual(RemixAttacks.HellOfASolo, GameProgress.RemixAttack);
            CollectionAssert.AllItemsAreUnique(RemixAttacks.All.Select(a => a.Boss));
        }

        [Test]
        public void AnOlderSaveOwnsTheRemixAttacksOfItsBosses()
        {
            File.WriteAllText(file, "{\"version\":4,\"completedLevels\":[\"" + BossIds.SynthHawk + "\"]}");
            Restart();
            Assert.IsTrue(GameProgress.OwnsRemix(RemixAttacks.MidnightConvertible));
            Assert.AreEqual(RemixAttacks.FunkyExplosion, GameProgress.RemixAttack);
        }

        [Test]
        public void KunaiAreHisOwnAndEveryBossAddsAThrow()
        {
            GameProgress.NewGame();
            Assert.AreEqual(OffHands.Kunai, GameProgress.OffHand);
            Assert.IsFalse(GameProgress.SetOffHand(OffHands.Cowbell));
            GameProgress.RecordVictory(BossIds.MetalGoat);
            Assert.AreEqual(OffHands.Kunai, GameProgress.OffHand, "nothing is swapped behind his back");
            Assert.IsTrue(GameProgress.SetOffHand(OffHands.Cowbell));
            Assert.IsTrue(GameProgress.SaveLoadout(0));
            Assert.IsTrue(GameProgress.SetOffHand(OffHands.Kunai));
            Restart();
            Assert.AreEqual(OffHands.Kunai, GameProgress.OffHand);
            Assert.IsTrue(GameProgress.LoadLoadout(0));
            Assert.AreEqual(OffHands.Cowbell, GameProgress.OffHand);
            CollectionAssert.AllItemsAreUnique(OffHands.All.Select(h => h.Id));
            CollectionAssert.AllItemsAreUnique(OffHands.All.Select(h => h.Boss));
        }

        [Test]
        public void AnOlderSaveGetsKunaiAndLeavesThemAloneWhenAnOldComboIsLoaded()
        {
            File.WriteAllText(file, "{\"version\":5,\"completedLevels\":[\"" + BossIds.SynthHawk + "\"],\"offHand\":\"hand.cowbell\"}");
            Restart();
            Assert.AreEqual(OffHands.Kunai, GameProgress.OffHand, "the cowbell is not his yet");
            Assert.IsTrue(GameProgress.OwnsOffHand(OffHands.LaserDisc));
        }

        [Test]
        public void RivalsNeverCountTheBossHimself()
        {
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.MetalGoat);
            GameProgress.RecordVictory(BossIds.MetalGoat);
            GameProgress.RecordVictory(BossIds.PunkRat);
            Assert.AreEqual(1, GameProgress.Rivals(BossIds.MetalGoat));
            Assert.AreEqual(2, GameProgress.Rivals(BossIds.SynthHawk));
            Assert.AreEqual(0, BossGrowth.Level(1));
            Assert.AreEqual(1, BossGrowth.Level(3));
            Assert.AreEqual(2, BossGrowth.Level(5));
            Assert.AreEqual(3, BossGrowth.Level(6));
            Assert.AreEqual(1.2f, BossGrowth.HealthTimes(5), 1e-4f);
        }

        [Test]
        public void TenCombosAreKeptAndComeBack()
        {
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.MetalGoat);
            var services = new GameServices();
            Assert.AreEqual(10, services.SavedSlots);
            GameProgress.SetLoadout(MoveIds.MetalGoat);
            GameProgress.SetMoveTech(MoveTechIds.IronGuard);
            services.SaveTo(9);
            services.SaveTo(10);
            GameProgress.SetLoadout(MoveIds.Starting);
            GameProgress.SetMoveTech(MoveTechIds.Dodge);
            Restart();
            Assert.IsNull(services.Saved(0));
            Assert.IsNull(services.Saved(10), "there is no eleventh");
            services.LoadFrom(9);
            CollectionAssert.AreEqual(MoveIds.MetalGoat, GameProgress.Loadout);
            Assert.AreEqual(MoveTechIds.IronGuard, services.EquippedTech);
            services.Delete(9);
            Restart();
            Assert.IsNull(services.Saved(9));
            CollectionAssert.AreEqual(MoveIds.MetalGoat, GameProgress.Loadout, "deleting leaves the equipped combo alone");
        }

        [Test]
        public void OneEmblemEquipsAllFiveMovesAndNothingElse()
        {
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.MetalGoat);
            GameProgress.RecordVictory(BossIds.PunkRat);
            var services = new GameServices();
            GameProgress.SetMoveTech(MoveTechIds.IronGuard);
            GameProgress.SetOffHand(OffHands.Cowbell);
            GameProgress.SetRemixAttack(RemixAttacks.HellOfASolo);
            string[] relics = ((IRelicsView)services).Worn.ToArray();
            int changed = 0, saved = 0;
            void Changed() => changed++;
            void Saved() => saved++;
            GameServices.LoadoutChanged += Changed;
            UiSignals.GameSaved += Saved;
            try
            {
                Assert.IsTrue(services.OwnsSet(BossIds.PunkRat));
                Assert.IsTrue(services.EquipSet(BossIds.PunkRat));
                CollectionAssert.AreEqual(MoveIds.PunkRat, GameProgress.Loadout);
                Assert.AreEqual(1, changed, "the fighter hears of it once");
                Assert.AreEqual(1, saved, "saved once, not five times");
            }
            finally { GameServices.LoadoutChanged -= Changed; UiSignals.GameSaved -= Saved; }
            Assert.AreEqual(MoveTechIds.IronGuard, services.EquippedTech);
            Assert.AreEqual(OffHands.Cowbell, services.EquippedOffHand);
            Assert.AreEqual(RemixAttacks.HellOfASolo, services.EquippedRemix);
            CollectionAssert.AreEqual(relics, ((IRelicsView)services).Worn);
            Restart();
            CollectionAssert.AreEqual(MoveIds.PunkRat, GameProgress.Loadout, "it is in the save");
            Assert.IsTrue(services.EquipSet(null), "Funky's own moves are a set too");
            CollectionAssert.AreEqual(MoveIds.Starting, GameProgress.Loadout);
        }

        [Test]
        public void MovesOfABossWhoIsNotBeatenCannotBeEquippedAsASet()
        {
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.MetalGoat);
            var services = new GameServices();
            foreach (string boss in BossIds.Standard.Where(b => b != BossIds.MetalGoat))
            {
                Assert.IsFalse(services.OwnsSet(boss), boss);
                Assert.IsFalse(services.EquipSet(boss), boss);
            }
            CollectionAssert.AreEqual(MoveIds.Starting, GameProgress.Loadout);
            foreach (string boss in BossIds.Standard) Assert.AreEqual(5, MoveIds.SetOf(boss).Length, boss);
        }

        [Test]
        public void TheDiceOnlyPickWhatFunkyKnowsAndWhereItBelongs()
        {
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.PunkRat);
            var services = new GameServices();
            foreach (float roll in new[] { 0f, 0.3f, 0.7f, 0.9999f, 1f })
            {
                GameServices.Dice = () => roll;
                services.Randomize();
                for (int i = 0; i < 5; i++)
                {
                    string id = GameProgress.Loadout[i];
                    Assert.IsTrue(GameProgress.Knows(id), id);
                    Assert.AreEqual(i, System.Array.IndexOf(MoveTraits.All, MoveTraits.Of(id)) / (MoveTraits.All.Length / 5), id);
                }
                Assert.IsTrue(GameProgress.Knows(services.EquippedTech));
                Assert.AreEqual(roll < 0.5f ? RemixAttacks.FunkyExplosion : RemixAttacks.GarbageDayId, services.EquippedRemix, "his own comes first");
            }
        }
    }
}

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
        public void EveryBossTeachesOneRemixAttack()
        {
            GameProgress.NewGame();
            Assert.IsTrue(string.IsNullOrEmpty(GameProgress.RemixAttack));
            Assert.IsFalse(GameProgress.SetRemixAttack(RemixAttacks.Unplugged));
            GameProgress.RecordVictory(BossIds.KurtCrowbain);
            Assert.AreEqual(RemixAttacks.Unplugged, GameProgress.RemixAttack, "the first is equipped by itself");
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
            Assert.AreEqual(RemixAttacks.MidnightConvertible, GameProgress.RemixAttack);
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
                    Assert.AreEqual(i, System.Array.IndexOf(MoveTraits.All, MoveTraits.Of(id)) / 7, id);
                }
                Assert.IsTrue(GameProgress.Knows(services.EquippedTech));
                Assert.AreEqual(RemixAttacks.GarbageDayId, services.EquippedRemix);
            }
        }
    }
}

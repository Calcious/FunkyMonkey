using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    /// <summary>How much a boss has practiced for a rematch, chosen at the cabinet.</summary>
    public class RematchHeatTests
    {
        [SetUp, TearDown] public void Clean() => RematchHeat.Forget();

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(2, 1)]
        [TestCase(3, 1)]
        [TestCase(5, 2)]
        [TestCase(7, 3)]
        public void StartsAtTheStepAtOrBelowToday(int rivals, int step)
        {
            Assert.AreEqual(step, RematchHeat.Nearest(rivals));
            Assert.LessOrEqual(RematchHeat.RivalsAt(step), rivals);
        }

        [Test]
        public void EveryStepIsOneWhereABossGrows()
        {
            for (int i = 0; i < RematchHeat.Count; i++) Assert.AreEqual(i, BossGrowth.Level(RematchHeat.RivalsAt(i)), RematchHeat.Names[i]);
            Assert.AreEqual(RematchHeat.Names.Length, RematchHeat.Count);
        }

        [Test]
        public void CountsForItsBossOnlyAndUntilAnotherSceneLoads()
        {
            RematchHeat.Choose(BossIds.MetalGoat, 3);
            Assert.AreEqual(7, RematchHeat.Rivals(BossIds.MetalGoat, 1));
            Assert.AreEqual(1, RematchHeat.Rivals(BossIds.PunkRat, 1));
            RematchHeat.Entering("Hub");
            Assert.AreEqual(1, RematchHeat.Rivals(BossIds.MetalGoat, 1));
        }

        [Test]
        public void CanMakeABossEasierThanToday()
        {
            RematchHeat.Choose(BossIds.MetalGoat, 0);
            Assert.AreEqual(0, RematchHeat.Rivals(BossIds.MetalGoat, 7));
        }
    }
}

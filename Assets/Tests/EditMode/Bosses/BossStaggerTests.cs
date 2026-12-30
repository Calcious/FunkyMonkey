using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>The rules that keep staggers from being chained, and what the blows of the bosses do to Funky.</summary>
    public class BossStaggerTests
    {
        private BossTestRig rig;
        [SetUp] public void SetUp() { rig = new BossTestRig(); rig.Boss.StartFight(); }
        [TearDown] public void TearDown() => rig.Dispose();

        [Test]
        public void AfterAStaggerNothingBuildsUpForFiveSeconds()
        {
            rig.Hit(1f, 1000f);
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.IsStaggered, 30f));
            Assert.IsTrue(rig.RunUntil(() => !rig.Boss.IsStaggered, 6f));
            Assert.AreEqual(1f, rig.Boss.ImmunityShare, 0.02f, "the five seconds start when he is up");
            rig.Hit(1f, 50f);
            Assert.AreEqual(0f, rig.Boss.StaggerBuildup);
            rig.Run(BossController.StaggerImmunity + 0.1f);
            Assert.AreEqual(0f, rig.Boss.ImmunityShare);
            rig.Hit(1f, 50f);
            Assert.AreEqual(50f, rig.Boss.StaggerBuildup, 0.01f);
        }

        [Test]
        public void BuildupFadesAQuarterFasterThanBefore()
        {
            foreach (System.Action<BossDefinition> fill in new System.Action<BossDefinition>[] { MetalGoatContent.Fill, SynthHawkContent.Fill, KurtCrowbainContent.Fill, BassPeacockContent.Fill, McBambooContent.Fill, PunkRatContent.Fill, EmoOwlContent.Fill, ElectroPopFlamingoContent.Fill })
            {
                var boss = ScriptableObject.CreateInstance<BossDefinition>();
                fill(boss);
                Assert.AreEqual(3.75f, boss.staggerDecayPerSecond, 1e-4f, boss.id);
                Object.DestroyImmediate(boss);
            }
        }

        [Test]
        public void TheBiggestBlowsFloorHim()
        {
            Assert.IsTrue(BossBlows.Floors(MetalGoatBoss.Apocalypse));
            Assert.IsFalse(BossBlows.Floors(MetalGoatBoss.IronCleave));
            Assert.IsTrue(BossBlows.Floors(PunkRatBoss.Anarchy, 1.4f));
            Assert.IsFalse(BossBlows.Floors(PunkRatBoss.Anarchy), "only the slam at the end");
            Assert.Greater(BossBlows.Stagger(BossIds.MetalGoat, 10f, false), BossBlows.Stagger(BossIds.PunkRat, 10f, false));
        }
    }
}

using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>The practice dummy without a scene: it takes hits like a boss, and that is all it does.</summary>
    public class PracticeDummyTests
    {
        private BossTestRig rig;
        private PracticeDummy Dummy => (PracticeDummy)rig.Fighter;

        [SetUp]
        public void SetUp()
        {
            rig = new BossTestRig(fill: PracticeDummy.Fill);
            Dummy.StartFight();
        }

        [TearDown] public void TearDown() => rig.Dispose();

        [Test]
        public void NoBlowFellsItAndItIsWholeAgain()
        {
            Assert.AreEqual(HitOutcome.Hit, rig.Hit(1e9f));
            Assert.IsTrue(Dummy.IsAlive);
            rig.Run(0.1f);
            Assert.AreEqual(Dummy.definition.maxHealth, Dummy.Health);
        }

        [Test]
        public void ItLosesItsBalanceAndFindsItAgain()
        {
            rig.Hit(1f, Dummy.definition.staggerMax + 1f);
            Assert.IsTrue(rig.RunUntil(() => Dummy.IsStaggered, 0.5f));
            Assert.IsTrue(rig.RunUntil(() => !Dummy.IsStaggered, Dummy.definition.staggerSeconds + 0.2f));
            Assert.IsTrue(Dummy.IsAlive);
        }

        [Test]
        public void ItNeverMovesOrStrikes()
        {
            Vector3 place = Dummy.transform.position;
            rig.Run(20f);
            Assert.AreEqual(place, Dummy.transform.position);
            Assert.AreEqual(0, rig.Player.struck);
            Assert.AreEqual(BossState.Idle, Dummy.State);
        }

        [Test]
        public void ItIsMarkedAsPracticeAndBossesAreNot()
        {
            Assert.IsTrue(((IFoe)Dummy).IsPractice);
            var goat = new BossTestRig();
            Assert.IsFalse(((IFoe)goat.Boss).IsPractice);
            goat.Dispose();
        }
    }
}

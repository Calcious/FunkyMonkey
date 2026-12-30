using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>What a boss really loses: the numbers on screen, and what Siphon and the counters live on.</summary>
    public class BossDamageTests
    {
        private BossTestRig rig;
        private readonly List<(float amount, DamageKind kind)> shown = new List<(float, DamageKind)>();

        [SetUp]
        public void SetUp()
        {
            rig = new BossTestRig();
            shown.Clear();
            GameEvents.DamageShown += (who, amount, at, kind) => { if (who == rig.Fighter.gameObject) shown.Add((amount, kind)); };
            rig.Fighter.StartFight();
        }

        [TearDown] public void TearDown() => rig.Dispose();

        [Test]
        public void ABlowShowsWhatHeLost()
        {
            float before = rig.Fighter.Health;
            rig.Hit(12f);
            Assert.AreEqual(1, shown.Count);
            Assert.AreEqual(before - rig.Fighter.Health, shown[0].amount, 1e-3f);
            Assert.AreEqual(DamageKind.Dealt, shown[0].kind);
            rig.Fighter.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Player, Amount = 5f, Critical = true });
            rig.Fighter.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Player, Amount = 5f, Echo = true });
            Assert.AreEqual(DamageKind.Critical, shown[1].kind);
            Assert.AreEqual(DamageKind.Small, shown[2].kind);
        }

        [Test]
        public void AnOversizedBlowShowsOnlyWhatWasThere()
        {
            float before = rig.Fighter.Health;
            rig.Hit(100000f);
            Assert.AreEqual(before - rig.Fighter.Health, shown.Sum(s => s.amount), 0.01f);
        }

        [Test]
        public void PoisonShowsAtMostTwoNumbersASecond()
        {
            float before = rig.Fighter.Health;
            rig.Fighter.Poison(30f, 3f);
            rig.Run(4f);
            Assert.That(shown.Count, Is.InRange(3, 8));
            Assert.AreEqual(before - rig.Fighter.Health, shown.Sum(s => s.amount), 0.05f);
            Assert.AreEqual(30f, shown.Sum(s => s.amount), 0.5f);
        }
    }
}

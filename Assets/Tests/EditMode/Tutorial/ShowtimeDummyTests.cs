using System.Collections.Generic;
using FunkyMonkey.Tests.BossEdit;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>The dummy samurai without a scene: which attacks belong to which act, and that each one comes and ends.</summary>
    public class ShowtimeDummyTests
    {
        private BossTestRig rig;
        private readonly HashSet<string> struck = new HashSet<string>();

        [SetUp]
        public void SetUp()
        {
            rig = new BossTestRig(fill: ShowtimeDummy.Fill);
            struck.Clear();
            GameEvents.AttackActive += (who, id, at, facing) => struck.Add(id);
            rig.Fighter.StartFight();
        }

        [TearDown] public void TearDown() => rig.Dispose();

        private void Fight(float seconds)
        {
            for (float t = 0f; t < seconds; t += 4f)
            {
                // Now near, now far, so every attack has its chance.
                float x = rig.Fighter.transform.position.x + (((int)(t / 4f) & 1) == 0 ? -1.8f : 6f);
                rig.Player.transform.position = new Vector3(Mathf.Clamp(x, rig.Arena.minX, rig.Arena.maxX), 0f);
                rig.Run(4f);
            }
        }

        [Test]
        public void EveryActAddsItsAttacks()
        {
            Assert.IsInstanceOf<ShowtimeDummy>(rig.Fighter);
            Fight(40f);
            CollectionAssert.AreEquivalent(new[] { ShowtimeDummy.Bonk, ShowtimeDummy.Sweep }, struck);

            rig.Hit(rig.Definition.maxHealth * 0.34f);
            Assert.IsTrue(rig.RunUntil(() => rig.Fighter.Act == 2, 3f));
            struck.Clear();
            Fight(80f);
            CollectionAssert.IsSubsetOf(new[] { ShowtimeDummy.Express, ShowtimeDummy.Pogo }, struck);
            CollectionAssert.DoesNotContain(struck, ShowtimeDummy.Encore);

            Assert.IsTrue(rig.RunUntil(() => !rig.Fighter.IsInvulnerable, 3f));
            rig.Hit(rig.Definition.maxHealth * 0.34f);
            Assert.IsTrue(rig.RunUntil(() => rig.Fighter.Act == 3, 3f));
            struck.Clear();
            Assert.IsTrue(rig.RunUntil(() => struck.Contains(ShowtimeDummy.Encore), 40f));
            Assert.IsTrue(rig.RunUntil(() => rig.Fighter.IsStaggered, 4f), "dizzy after the big spin");
            float x = rig.Fighter.transform.position.x;
            Assert.That(x, Is.InRange(rig.Arena.minX - 0.01f, rig.Arena.maxX + 0.01f));
        }

        [Test]
        public void StartingOverMendsItAndKeepsTheAct()
        {
            rig.Hit(rig.Definition.maxHealth * 0.34f);
            Assert.IsTrue(rig.RunUntil(() => rig.Fighter.Act == 2, 3f));
            rig.Run(2f);
            rig.Hit(200f);
            float before = rig.Fighter.Health;
            ((ShowtimeDummy)rig.Fighter).Restart();
            Assert.Greater(rig.Fighter.Health, before);
            Assert.AreEqual(2, rig.Fighter.Act);
            Assert.IsTrue(rig.Fighter.IsAlive);
        }
    }
}

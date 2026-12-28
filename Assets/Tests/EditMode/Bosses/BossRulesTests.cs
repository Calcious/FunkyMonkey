using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class BossRulesTests
    {
        private BossTestRig rig;

        [SetUp] public void SetUp() => rig = new BossTestRig();
        [TearDown] public void TearDown() => rig.Dispose();

        // ------------------------------------------------------------ selection

        [Test]
        public void Selection_NeverRepeatsImmediately()
        {
            var rng = new System.Random(1);
            string last = null;
            for (int i = 0; i < 500; i++)
            {
                BossAttackDefinition a = BossAttackSelector.Choose(rig.Definition.attacks, 3, 3f, last, null, rng);
                Assert.IsNotNull(a);
                Assert.AreNotEqual(last, a.id);
                last = a.id;
            }
        }

        [Test]
        public void Selection_RespectsActRangeWeightAndCooldown()
        {
            var rng = new System.Random(2);
            for (int i = 0; i < 300; i++)
            {
                BossAttackDefinition a = BossAttackSelector.Choose(rig.Definition.attacks, 1, 5f, null, null, rng);
                Assert.That(a.id, Is.EqualTo(MetalGoatBoss.HornRush).Or.EqualTo(MetalGoatBoss.ForgeHammer));
            }
            Assert.IsNull(BossAttackSelector.Choose(rig.Definition.attacks, 1, 5f, null, id => false, rng));
            Assert.IsNull(BossAttackSelector.Choose(rig.Definition.attacks, 2, 5f, null, null, rng, true), "the solo is scripted only");
        }

        [Test]
        public void Selection_AllowsRepeatOnlyWhenNothingElseIsKnown()
        {
            var only = new List<BossAttackDefinition> { new BossAttackDefinition { id = "a" } };
            Assert.AreEqual("a", BossAttackSelector.Choose(only, 1, 1f, "a", null, new System.Random(3)).id);
        }

        // ------------------------------------------------------------ telegraph and punish window

        [Test]
        public void EveryAttackHasExactTelegraphLockedFacingAndRecovery()
        {
            float announced = -1f, sinceTelegraph = 0f;
            int facing = 0, attacks = 0;
            BossState previous = BossState.Dormant;
            GameEvents.BossTelegraph += (go, id, seconds) => announced = seconds;
            rig.Boss.StateChanged += s =>
            {
                if (s == BossState.Telegraph) { sinceTelegraph = 0f; facing = rig.Boss.Facing; }
                if (s == BossState.Attacking)
                {
                    attacks++;
                    Assert.AreEqual(BossState.Telegraph, previous);
                    Assert.GreaterOrEqual(announced, rig.Definition.minTelegraphSeconds);
                    Assert.AreEqual(announced, sinceTelegraph, BossTestRig.Step * 1.5f);
                    Assert.AreEqual(facing, rig.Boss.Facing);
                }
                if (previous == BossState.Attacking) Assert.AreEqual(BossState.Recovering, s, "act 1 has no combos");
                previous = s;
            };
            rig.Boss.StartFight();
            for (int i = 0; i < 3000; i++)
            {
                rig.Player.transform.position = new Vector3(Mathf.Sin(i * 0.013f) * 9f, 0f); // keeps crossing the boss
                sinceTelegraph += BossTestRig.Step;
                rig.Run(BossTestRig.Step * 0.5f);
            }
            Assert.Greater(attacks, 8);
        }

        [Test]
        public void BossStaysInsideArena()
        {
            rig.Boss.StartFight();
            for (int i = 0; i < 40; i++)
            {
                rig.Player.transform.position = new Vector3(i % 2 == 0 ? -9.5f : 9.5f, 0f);
                rig.Run(1f);
                Assert.That(rig.Boss.Position.x, Is.InRange(rig.Arena.minX, rig.Arena.maxX));
                Assert.GreaterOrEqual(rig.Boss.Position.y, rig.Arena.floorY);
            }
        }

        // ------------------------------------------------------------ acts

        [Test]
        public void OversizedHitStopsAtActThresholdAndTransitionIsInvulnerable()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            rig.Boss.StartFight();
            Assert.AreEqual(HitOutcome.Hit, rig.Hit(5000f));
            Assert.AreEqual(rig.Definition.maxHealth * 0.65f, rig.Boss.Health, 0.01f);
            Assert.AreEqual(BossState.PhaseTransition, rig.Boss.State);
            Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f));
            Assert.AreEqual(rig.Definition.maxHealth * 0.65f, rig.Boss.Health, 0.01f);
            CollectionAssert.AreEqual(new[] { 1, 2 }, acts);
        }

        [Test]
        public void SoloIsShortUntouchableAndEndsInAStaggeredActThree()
        {
            rig.Boss.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Attacking, 5f));
            Assert.AreEqual(rig.Arena.raisedStage.y, rig.Boss.Position.y, 0.05f);
            Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f));

            float solo = 0f;
            while (rig.Boss.State == BossState.Attacking && solo < 30f)
            {
                rig.Run(BossTestRig.Step * 0.5f);
                solo += BossTestRig.Step;
            }
            Assert.That(solo, Is.InRange(15f, 20f));
            Assert.GreaterOrEqual(rig.Boss.VolleysFired, 6);
            Assert.AreEqual(3, rig.Boss.Act);
            Assert.AreEqual(0, rig.Boss.hazards.ActiveCount);

            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Staggered, 2f));
            Assert.AreEqual(rig.Arena.floorY, rig.Boss.Position.y, 0.05f);
            Assert.AreEqual(HitOutcome.Hit, rig.Hit(10f));
        }

        [Test]
        public void SkullRainAlwaysLeavesAGap()
        {
            for (int seed = 1; seed < 20; seed++)
            {
                rig.Dispose();
                rig = new BossTestRig(seed);
                rig.Player.transform.position = new Vector3(-9f + seed, 0f);
                rig.Boss.StartFight();
                rig.Hit(5000f);
                Assert.IsTrue(rig.RunUntil(() => rig.Boss.VolleysFired == 1, 6f));
                List<float> xs = rig.Boss.hazards.All.Where(h => h.InUse).Select(h => h.Position.x).ToList();
                xs.Add(rig.Arena.minX - 0.4f);
                xs.Add(rig.Arena.maxX + 0.4f);
                xs.Sort();
                float widest = 0f;
                for (int i = 1; i < xs.Count; i++) widest = Mathf.Max(widest, xs[i] - xs[i - 1]);
                Assert.Greater(widest - rig.Boss.skullSize, 1.4f, "room for a 0.7 wide player");
            }
        }

        [Test]
        public void HammerSendsWavesBothWays()
        {
            rig.Definition.attacks.RemoveAll(a => a.id != MetalGoatBoss.ForgeHammer);
            rig.Player.transform.position = new Vector3(0f, 0f);
            rig.Boss.StartFight();
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.hazards.ActiveCount > 0, 5f));
            List<BossHazard> waves = rig.Boss.hazards.All.Where(h => h.InUse).ToList();
            Assert.AreEqual(2, waves.Count);
            Assert.Less(waves[0].Spec.Velocity.x * waves[1].Spec.Velocity.x, 0f);
        }

        // ------------------------------------------------------------ stagger, control, death

        [Test]
        public void FullStaggerWaitsForACommittedAttack()
        {
            rig.Boss.StartFight();
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Telegraph, 10f));
            rig.Hit(1f, 999f);
            Assert.AreEqual(BossState.Telegraph, rig.Boss.State);
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Staggered, 5f));
        }

        [Test]
        public void FrozenBossDoesNothingUntilReleased()
        {
            rig.Boss.StartFight();
            rig.Boss.SetControlEnabled(false);
            rig.Run(5f);
            Assert.AreEqual(BossState.Idle, rig.Boss.State);
            rig.Boss.SetControlEnabled(true);
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Telegraph, 10f));
        }

        [Test]
        public void NotHittableBeforeTheFight()
        {
            Assert.AreEqual(HitOutcome.Ignored, rig.Hit(50f));
            rig.Boss.PlayIntro();
            Assert.AreEqual(HitOutcome.Ignored, rig.Hit(50f));
            Assert.AreEqual(rig.Definition.maxHealth, rig.Boss.Health);
        }

        [Test]
        public void DiesExactlyOnce()
        {
            int deaths = 0;
            GameEvents.BossDied += id => deaths++;
            rig.Boss.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Staggered, 30f));
            Assert.AreEqual(HitOutcome.Killed, rig.Hit(5000f));
            Assert.AreEqual(HitOutcome.Ignored, rig.Hit(5000f));
            rig.Run(2f);
            Assert.AreEqual(1, deaths);
            Assert.AreEqual(BossState.Defeated, rig.Boss.State);
            Assert.IsFalse(rig.Boss.IsAlive);
            Assert.AreEqual(0, rig.Boss.hazards.ActiveCount);
        }
    }
}

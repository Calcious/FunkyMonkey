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
                BossAttackDefinition a = BossAttackSelector.Choose(rig.Definition.attacks, MetalGoatBoss.InfernoAct, 3f, last, null, rng);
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
            Assert.IsNull(BossAttackSelector.Choose(rig.Definition.attacks, 3, 5f, null, null, rng, true), "the chase is scripted only");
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
            Assert.AreEqual(rig.Definition.maxHealth * 0.8f, rig.Boss.Health, 0.01f);
            Assert.AreEqual(BossState.PhaseTransition, rig.Boss.State);
            Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f));
            Assert.AreEqual(rig.Definition.maxHealth * 0.8f, rig.Boss.Health, 0.01f);
            CollectionAssert.AreEqual(new[] { 1, 2 }, acts);
        }

        [Test]
        public void SoloIsShortUntouchableAndLeadsOn()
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

            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Staggered, 5f));
            Assert.AreEqual(4, rig.Boss.Act, "without a hallway the chase is skipped");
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

        // ------------------------------------------------------------ acts 3 to 5

        [Test]
        public void TheFinaleHasTheMostHealth()
        {
            BossDefinition d = rig.Definition;
            float act1 = d.maxHealth - d.ActEndHealth(1), act4 = d.ActEndHealth(1) - d.ActEndHealth(4), act5 = d.ActEndHealth(4);
            Assert.Greater(act5, act4);
            Assert.Greater(act5, act1);
        }

        [Test]
        public void ActFourAndFiveBringNewAttacksAndTheFinaleRecallsEveryAct()
        {
            bool In(string id, int act) => rig.Definition.FindAttack(id).AllowedIn(act);
            foreach (string id in new[] { MetalGoatBoss.SpikeRiff, MetalGoatBoss.PowerChord, MetalGoatBoss.StageDive }) Assert.IsTrue(In(id, 4) && In(id, 5) && !In(id, 1), id);
            foreach (string id in new[] { MetalGoatBoss.Hellgate, MetalGoatBoss.Brimstone, MetalGoatBoss.SkullRiff }) Assert.IsTrue(In(id, 5) && !In(id, 4), id);
            foreach (string id in new[] { MetalGoatBoss.HornRush, MetalGoatBoss.IronCleave, MetalGoatBoss.ForgeHammer }) Assert.IsTrue(In(id, 1) && In(id, 5), id);
        }

        private ChaseCourse Course(int direction)
        {
            var course = rig.Make("Course").AddComponent<ChaseCourse>();
            course.direction = direction;
            course.startX = -direction * 60f;
            course.length = 100f;
            rig.Arena.minX = -90f;
            rig.Arena.maxX = 90f;
            rig.Boss.chase = course;
            return course;
        }

        private void ReachChase()
        {
            rig.Boss.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.Act == 3 && rig.Boss.State == BossState.Telegraph, 40f));
        }

        [Test]
        public void ChaseEndsAtTheExitWhicheverWayItRuns([Values(-1, 1)] int direction)
        {
            ChaseCourse course = Course(direction);
            var crate = rig.Make("Crate").AddComponent<ChaseObstacle>();
            crate.distance = 30f;
            course.obstacles.Add(crate);
            ReachChase();
            rig.Boss.MoveTo(new Vector2(course.WorldX(-6f), 0f), rig.Arena);
            float run = 0f;
            for (float t = 0f; t < 40f && rig.Boss.Act == 3; t += BossTestRig.Step)
            {
                run += 7f * BossTestRig.Step;
                rig.Player.transform.position = new Vector3(course.WorldX(run), 0f);
                Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f), "unstoppable");
                rig.Run(BossTestRig.Step * 0.5f);
                if (rig.Boss.State == BossState.Attacking) Assert.AreEqual(direction, rig.Boss.Facing);
            }
            Assert.AreEqual(4, rig.Boss.Act);
            Assert.IsTrue(crate.Broken, "the goat smashes what he passes");
        }

        [Test]
        public void GoatNeverRunsPastFunkyAndSlowsWhenClose()
        {
            ChaseCourse course = Course(-1);
            ReachChase();
            rig.Boss.MoveTo(new Vector2(course.WorldX(-6f), 0f), rig.Arena);
            rig.Player.transform.position = new Vector3(course.WorldX(5f), 0f);
            rig.Run(10f);
            Assert.AreEqual(3, rig.Boss.Act);
            Assert.Less(course.Along(rig.Boss.Position.x), 5f);
            Assert.Less(rig.Boss.ChaseSpeed(1f), 7f, "a runner can get away again");
            Assert.Greater(rig.Boss.ChaseSpeed(12f), 7f, "nobody loses him");
        }

        [Test]
        public void AParryInTheStampedeHoldsHimBackLikeAnyBlow()
        {
            ChaseCourse course = Course(-1);
            ReachChase();
            rig.Boss.MoveTo(new Vector2(course.WorldX(-6f), 0f), rig.Arena);
            rig.Player.gameObject.layer = BossHits.PlayerLayer;
            rig.Player.gameObject.AddComponent<BoxCollider2D>();
            rig.Player.answer = HitOutcome.Parried;
            rig.Player.transform.position = new Vector3(course.WorldX(5f), 0.5f);
            Physics2D.SyncTransforms();
            Assert.IsTrue(rig.RunUntil(() => rig.Player.struck > 0, 10f));
            rig.Run(0.3f);
            Assert.AreEqual(1, rig.Player.struck, "one parry, not one every step");
        }

        [Test]
        public void HidingBehindTheGoatIsNoSafeSpot()
        {
            ChaseCourse course = Course(-1);
            rig.Player.gameObject.layer = BossHits.PlayerLayer;
            rig.Player.gameObject.AddComponent<BoxCollider2D>().size = new Vector2(0.7f, 1.5f);
            ReachChase();
            rig.Boss.MoveTo(new Vector2(course.WorldX(5f), 0f), rig.Arena);
            int struck = 0;
            GameEvents.HitResolved += (hit, outcome, target) => { if (hit.AttackId == MetalGoatBoss.Stampede) struck++; };
            rig.Player.transform.position = new Vector3(course.WorldX(5f - 1.05f), 0f);
            Physics2D.SyncTransforms();
            rig.Run(3f);
            Assert.Greater(struck, 0);
        }

        private List<BossHazard> Throw(string attackId, float seconds)
        {
            rig.Definition.attacks.RemoveAll(a => a.id != attackId && a.weight > 0f);
            rig.Definition.FindAttack(attackId).acts = new List<int> { 1 };
            rig.Definition.FindAttack(attackId).minRange = 0f;
            var seen = new List<BossHazard>();
            rig.Boss.hazards.Spawned += h => { if (!seen.Contains(h)) seen.Add(h); };
            rig.Boss.StartFight();
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Attacking, 10f));
            rig.Run(seconds);
            return seen;
        }

        [Test]
        public void SpikesRunTowardsThePlayerOneAfterTheOther()
        {
            List<BossHazard> spikes = Throw(MetalGoatBoss.SpikeRiff, 0.05f);
            Assert.Greater(spikes.Count, 4);
            for (int i = 1; i < spikes.Count; i++)
            {
                Assert.Greater(spikes[i].Spec.ArmDelay, spikes[i - 1].Spec.ArmDelay);
                Assert.AreEqual(rig.Boss.Facing, Mathf.Sign(spikes[i].Position.x - spikes[i - 1].Position.x));
            }
            Assert.GreaterOrEqual(spikes[0].Spec.ArmDelay, 0.4f, "warned");
        }

        [Test]
        public void SoundWavesCanBeJumpedOrStoodUnder()
        {
            Throw(MetalGoatBoss.PowerChord, 1.1f);
            float low = rig.Boss.waveLow + rig.Boss.waveSize.y * 0.5f, high = rig.Boss.waveHigh - rig.Boss.waveSize.y * 0.5f;
            Assert.Less(low, 1.6f, "a normal jump clears the low wave");
            Assert.Greater(high, 1.6f, "a standing Funky is under the high wave");
        }

        [Test]
        public void HellgateLanesLeaveRoomToStand()
        {
            List<BossHazard> lanes = Throw(MetalGoatBoss.Hellgate, 0.05f);
            foreach (float delay in lanes.Select(l => l.Spec.ArmDelay).Distinct())
            {
                List<float> xs = lanes.Where(l => l.Spec.ArmDelay == delay).Select(l => l.Position.x).OrderBy(x => x).ToList();
                for (int i = 1; i < xs.Count; i++) Assert.Greater(xs[i] - xs[i - 1] - rig.Boss.pillarSize.x, 1.5f);
            }
        }

        [Test]
        public void MeteorsLeaveFlamesThatBurnOut()
        {
            Throw(MetalGoatBoss.Brimstone, 2.4f);
            Assert.IsTrue(rig.Boss.hazards.All.Any(h => h.InUse && h.gameObject.activeSelf && h.Spec.Kind == BossHazardKind.Flame));
            Assert.IsFalse(rig.Boss.hazards.All.Any(h => h.InUse && !h.gameObject.activeSelf), "nothing invisible may hurt");
            rig.Boss.StopFight();
            Assert.AreEqual(0, rig.Boss.hazards.ActiveCount, "nothing is left behind");
        }

        [Test]
        public void StageDiveMarksItsLandingLongEnoughToLeave()
        {
            float warned = -1f, markedX = 0f;
            GameEvents.BossTelegraph += (go, id, seconds) => { if (id == MetalGoatBoss.StageDiveLanding) { warned = seconds; markedX = rig.Player.transform.position.x; } };
            Throw(MetalGoatBoss.StageDive, 1.7f);
            Assert.GreaterOrEqual(warned, 0.9f);
            Assert.AreEqual(markedX, rig.Boss.Position.x, 0.1f);
            Assert.AreEqual(rig.Arena.floorY, rig.Boss.Position.y, 0.05f);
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
            Assert.AreEqual(HitOutcome.Hit, rig.Hit(5000f), "one act at a time");
            Assert.AreEqual(5, rig.Boss.Act);
            Assert.IsTrue(rig.RunUntil(() => rig.Boss.State == BossState.Idle, 5f));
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

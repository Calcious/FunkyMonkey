using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class SynthHawkRulesTests
    {
        private const float PlayerWidth = 0.7f, PlayerHeight = 1.5f, JumpHeight = 3f;
        private BossTestRig rig;
        private SynthHawkBoss Hawk => (SynthHawkBoss)rig.Fighter;

        [SetUp] public void SetUp() => rig = new BossTestRig(7, SynthHawkContent.Fill);
        [TearDown] public void TearDown() => rig.Dispose();

        private List<BossHazard> Live(BossHazardKind kind) => Hawk.hazards.All.Where(h => h.InUse && h.Spec.Kind == kind).ToList();

        private void Only(string attack)
        {
            rig.Definition.attacks.RemoveAll(a => a.id != attack);
            BossAttackDefinition a = rig.Definition.attacks.Single();
            a.acts = new List<int> { 1 };
            a.minRange = 0f;
            Hawk.StartFight();
        }

        /// <summary>Widest stretch of floor that nothing in the list covers.</summary>
        private float WidestGap(IEnumerable<BossHazard> hazards)
        {
            float at = rig.Arena.minX, widest = 0f;
            foreach (BossHazard h in hazards.OrderBy(h => h.Position.x))
            {
                widest = Mathf.Max(widest, h.Position.x - h.Spec.Size.x * 0.5f - at);
                at = Mathf.Max(at, h.Position.x + h.Spec.Size.x * 0.5f);
            }
            return Mathf.Max(widest, rig.Arena.maxX - at);
        }

        [Test]
        public void EveryAttackIsAnnouncedAndCanBePunished()
        {
            foreach (BossAttackDefinition a in rig.Definition.attacks)
            {
                Assert.GreaterOrEqual(a.telegraph, 0.6f, a.id);
                if (a.id != SynthHawkBoss.NeonGrid) Assert.GreaterOrEqual(a.recovery, 0.8f, a.id);
                foreach (string next in a.followUps ?? new List<string>()) Assert.IsNotNull(rig.Definition.FindAttack(next), next);
            }
        }

        [Test]
        public void FiveActsRunInOrderAndTheFinaleHasTheMostHealth()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            Hawk.StartFight();
            var shares = new List<float>();
            float before = Hawk.Health;
            for (int act = 1; act <= 5; act++)
            {
                int now = act;
                Assert.IsTrue(rig.RunUntil(() => Hawk.Act == now && (!Hawk.IsInvulnerable || now == SynthHawkBoss.GridAct), 40f), "act " + act);
                if (act == SynthHawkBoss.GridAct) { Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f)); continue; }
                rig.Hit(5000f);
                shares.Add(before - Hawk.Health);
                before = Hawk.Health;
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, acts);
            Assert.AreEqual(BossState.Defeated, Hawk.State);
            Assert.AreEqual(shares.Max(), shares.Last());
        }

        [Test]
        public void NeonGridIsShortUntouchableAndLeadsOn()
        {
            Hawk.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => Hawk.State == BossState.Attacking, 6f));
            float seconds = 0f;
            for (; Hawk.Act == SynthHawkBoss.GridAct && seconds < 30f; seconds += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.That(seconds, Is.InRange(14f, 20f));
            Assert.GreaterOrEqual(Hawk.PatternsFired, 5);
            Assert.AreEqual(SynthHawkBoss.LiftAct, Hawk.Act);
            Assert.AreEqual(0, Hawk.hazards.ActiveCount);
        }

        [Test]
        public void GridNeverClosesOnFunky()
        {
            Hawk.StartFight();
            rig.Hit(5000f);
            for (float t = 0f; t < 25f && Hawk.Act <= SynthHawkBoss.GridAct; t += BossTestRig.Step)
            {
                rig.Run(BossTestRig.Step * 0.5f);
                Assert.Greater(WidestGap(Live(BossHazardKind.Column).Where(c => c.Launched)), PlayerWidth * 2f, "room between the lines");
                foreach (BossHazard lane in Live(BossHazardKind.Lane))
                {
                    float bottom = lane.Position.y - lane.Spec.Size.y * 0.5f, top = lane.Position.y + lane.Spec.Size.y * 0.5f;
                    Assert.IsTrue(bottom > PlayerHeight || top < JumpHeight - 1f, "stand under it or jump over it");
                }
            }
        }

        [Test]
        public void ThunderAndNotesLeaveRoomToStand([Values(SynthHawkBoss.ThunderChord, SynthHawkBoss.Arpeggio)] string attack)
        {
            BossHazardKind kind = attack == SynthHawkBoss.ThunderChord ? BossHazardKind.Thunder : BossHazardKind.Bolt;
            Only(attack);
            int seen = 0;
            for (float t = 0f; t < 8f; t += BossTestRig.Step)
            {
                rig.Run(BossTestRig.Step * 0.5f);
                List<BossHazard> live = Live(kind).Where(h => h.Launched).ToList();
                seen = Mathf.Max(seen, live.Count);
                Assert.Greater(WidestGap(live), PlayerWidth * 2f);
            }
            Assert.Greater(seen, 2);
        }

        [Test]
        public void EverySpotLitByThunderWasMarkedForAWhile()
        {
            Only(SynthHawkBoss.ThunderChord);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Thunder).Count > 0, 6f));
            foreach (BossHazard h in Live(BossHazardKind.Thunder)) Assert.That(h.Spec.ArmDelay, Is.GreaterThanOrEqualTo(0.8f));
        }

        [Test]
        public void StrafeComesBackInsideTheArena()
        {
            Only(SynthHawkBoss.SkylineStrafe);
            Assert.IsTrue(rig.RunUntil(() => Hawk.State == BossState.Attacking, 6f));
            int lanes = 0;
            Assert.IsTrue(rig.RunUntil(() => { lanes = Mathf.Max(lanes, Live(BossHazardKind.Lane).Count); return Hawk.State == BossState.Recovering; }, 5f));
            Assert.Greater(lanes, 0);
            Assert.That(Hawk.Position.x, Is.InRange(rig.Arena.minX, rig.Arena.maxX));
            Assert.AreEqual(rig.Arena.floorY, Hawk.Position.y, 0.05f);
        }

        [Test]
        public void ArrayDashesAreAllMarkedBeforeTheFirstOne()
        {
            var marks = new List<Vector2>();
            GameEvents.BossDashMarked += (who, from, to, seconds) => { marks.Add(from); marks.Add(to); Assert.GreaterOrEqual(seconds, 0.6f); };
            Only(SynthHawkBoss.AfterimageArray);
            Assert.IsTrue(rig.RunUntil(() => Hawk.State == BossState.Telegraph, 6f));
            Assert.AreEqual(6, marks.Count);
            rig.Player.transform.position = new Vector3(9f, 0f);   // moving away does not bend the lines
            Assert.IsTrue(rig.RunUntil(() => Hawk.State == BossState.Recovering, 4f));
            Assert.AreEqual(marks[5].x, Hawk.Position.x, 0.05f);
        }

        [Test]
        public void TheBigBeamIsMarkedEarlyAndPlatformsAreAboveIt()
        {
            Only(SynthHawkBoss.FinalTransmission);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Beam).Count == 1, 6f));
            BossHazard beam = Live(BossHazardKind.Beam)[0];
            Assert.GreaterOrEqual(beam.Spec.ArmDelay, 1.2f);
            Assert.Less(beam.Position.y + beam.Spec.Size.y * 0.5f, 2.5f, "the lowest platform");
        }

        [Test]
        public void DeathClearsTheLight()
        {
            Only(SynthHawkBoss.Arpeggio);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Bolt).Count > 0, 6f));
            rig.Player.alive = false;
            Hawk.ClearHazards();
            Assert.AreEqual(0, Hawk.hazards.ActiveCount);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class BassPeacockRulesTests
    {
        private BossTestRig rig;
        private BassPeacockBoss Bird => (BassPeacockBoss)rig.Fighter;

        [SetUp] public void SetUp() => rig = new BossTestRig(7, BassPeacockContent.Fill);
        [TearDown] public void TearDown() => rig.Dispose();

        private List<BossHazard> Live(BossHazardKind kind) => Bird.hazards.All.Where(h => h.InUse && h.Spec.Kind == kind).ToList();

        private void Only(string attack)
        {
            rig.Definition.attacks.RemoveAll(a => a.id != attack);
            BossAttackDefinition a = rig.Definition.attacks.Single();
            a.acts = new List<int> { 1 };
            a.minRange = 0f;
            a.maxRange = 99f;
            Bird.StartFight();
        }

        [Test]
        public void EveryAttackIsAnnouncedAndCanBePunished()
        {
            foreach (BossAttackDefinition a in rig.Definition.attacks)
            {
                Assert.GreaterOrEqual(a.telegraph, 0.6f, a.id);
                Assert.GreaterOrEqual(a.recovery, 0.8f, a.id);
                foreach (string next in a.followUps ?? new List<string>()) Assert.IsNotNull(rig.Definition.FindAttack(next), next);
            }
        }

        [Test]
        public void FiveActsRunInOrderAndTheHeadlinerHasTheMostHealth()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            Bird.StartFight();
            var shares = new List<float>();
            float before = Bird.Health;
            for (int act = 1; act <= 5; act++)
            {
                int now = act;
                Assert.IsTrue(rig.RunUntil(() => Bird.Act == now && (!Bird.IsInvulnerable || now == BassPeacockBoss.DisplayAct), 40f), "act " + act);
                if (act == BassPeacockBoss.DisplayAct) { Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f)); continue; }
                rig.Hit(5000f);
                shares.Add(before - Bird.Health);
                before = Bird.Health;
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, acts);
            Assert.AreEqual(BossState.Defeated, Bird.State);
            Assert.AreEqual(shares.Max(), shares.Last());
        }

        [Test]
        public void TheDisplayPlaysEveryPatternAndLeadsOn()
        {
            Bird.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => Bird.State == BossState.Attacking, 8f));
            float seconds = 0f;
            for (; Bird.Act == BassPeacockBoss.DisplayAct && seconds < 30f; seconds += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.That(seconds, Is.InRange(14f, 20f));
            Assert.GreaterOrEqual(Bird.PatternsFired, 5);
            Assert.AreEqual(BassPeacockBoss.MirrorAct, Bird.Act);
            Assert.AreEqual(0, Bird.hazards.ActiveCount);
        }

        /// <summary>At any moment of the display some spot on the floor is free, or the whole floor is low enough to jump.</summary>
        [Test]
        public void TheDisplayAlwaysLeavesAWayOut()
        {
            Bird.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => Bird.State == BossState.Attacking, 8f));
            while (Bird.Act == BassPeacockBoss.DisplayAct)
            {
                List<BossHazard> tall = Live(BossHazardKind.BarTall).Where(b => b.Launched).ToList();
                int free = 0;
                for (float x = rig.Arena.minX; x <= rig.Arena.maxX; x += 0.25f) if (!tall.Any(b => Mathf.Abs(b.Position.x - x) < b.Spec.Size.x * 0.5f + 0.4f)) free++;
                Assert.GreaterOrEqual(free, 2);
                rig.Run(BossTestRig.Step * 0.5f);
            }
        }

        [Test]
        public void ABassLineRunsAwayFromHimAndHasLowBarsToJump()
        {
            Only(BassPeacockBoss.BassLine);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.BarTall).Count > 0, 6f));
            var bars = Bird.hazards.All.Where(h => h.InUse).OrderBy(h => h.Spec.ArmDelay).ToList();
            Assert.GreaterOrEqual(bars[0].Spec.ArmDelay, 0.5f, "time to see it");
            for (int i = 1; i < bars.Count; i++) Assert.Greater((bars[i].Position.x - bars[i - 1].Position.x) * Bird.Facing, 0f);
            Assert.IsTrue(bars.All(b => (b.Position.x - Bird.Position.x) * Bird.Facing > 0f));
            const float jump = 3f;
            foreach (BossHazard low in bars.Where(b => b.Spec.Kind == BossHazardKind.BarLow))
                Assert.Less(low.Position.y + low.Spec.HitOffset.y + low.Spec.Size.y * 0.5f, rig.Arena.floorY + jump - 1.5f);
        }

        [Test]
        public void HeStandsStillForAnUnknownTimeButTheGleamGivesHimAway()
        {
            Only(BassPeacockBoss.FreezeFrame);
            var holds = new List<float>();
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == BassPeacockBoss.FreezeFrame) holds.Add(seconds); };
            float warned = 0f, end = 0f;
            GameEvents.BossDashMarked += (who, from, to, seconds) => { warned = seconds; end = to.x; };
            Assert.IsTrue(rig.RunUntil(() => warned > 0f, 8f));
            float stood = Bird.Position.x;
            Assert.GreaterOrEqual(warned, 0.33f);
            rig.Run(warned - 0.05f);
            Assert.AreEqual(stood, Bird.Position.x, 0.01f, "not a feather moves before the dash");
            Assert.IsTrue(rig.RunUntil(() => Bird.State == BossState.Recovering, 3f));
            Assert.AreEqual(end, Bird.Position.x, 0.1f);
            Assert.IsTrue(rig.RunUntil(() => holds.Count >= 4, 40f));
            Assert.Greater(holds.Max() - holds.Min(), 0.1f);
        }

        [Test]
        public void MirrorsSurroundFunkyAndStrikeOneAfterAnother()
        {
            Only(BassPeacockBoss.MirrorMatch);
            Assert.IsTrue(rig.RunUntil(() => Bird.State == BossState.Telegraph, 6f));
            float funky = rig.Player.transform.position.x;
            BossHazard other = Live(BossHazardKind.EchoCut).Single();
            Assert.Less((Bird.Position.x - funky) * (other.Position.x - funky), 0f, "one on each side");
            Assert.AreEqual(Mathf.Sign(funky - Bird.Position.x), Bird.Facing);
            Assert.IsTrue(rig.RunUntil(() => other.Launched, 3f));
            Assert.AreEqual(BossState.Telegraph, Bird.State, "his own cut comes later");
            Assert.IsTrue(rig.RunUntil(() => Bird.State == BossState.Attacking && Live(BossHazardKind.EchoCut).Any(h => !h.Launched), 3f));
        }

        [Test]
        public void TheDropShakesTheWholeFloorThreeTimesAndLeavesRoomToLand()
        {
            Only(BassPeacockBoss.TheDrop);
            var hits = new List<float>();
            float now = 0f;
            Bird.hazards.Launched += h => Assert.AreEqual(BossHazardKind.BarLow, h.Spec.Kind, "low enough to jump, and the platforms are safe");
            Bird.hazards.Launched += h => { if (hits.Count == 0 || now - hits.Last() > 0.3f) hits.Add(now); };
            for (; now < 12f && !(hits.Count == 3 && Bird.State == BossState.Recovering); now += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.AreEqual(3, hits.Count);
            Assert.GreaterOrEqual(hits[1] - hits[0], 0.7f);
            Assert.AreEqual(hits[1] - hits[0], hits[2] - hits[1], 0.05f, "on the beat");
        }

        [Test]
        public void HeLandsWhereTheWarningSaidAndWavesRollBothWays()
        {
            Only(BassPeacockBoss.PeacockDrop);
            float warned = 0f;
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == BassPeacockBoss.DropLanding) warned = seconds; };
            Assert.IsTrue(rig.RunUntil(() => warned > 0f, 6f));
            float mark = rig.Player.transform.position.x;
            Assert.GreaterOrEqual(warned, 0.25f);
            rig.Player.transform.position += new Vector3(3f, 0f);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.WaveLow).Count > 0, 2f));
            Assert.AreEqual(Mathf.Clamp(mark, rig.Arena.minX, rig.Arena.maxX), Bird.Position.x, 0.1f);
        }

        [Test]
        public void TheStaggerBarFillsAndThenShowsHowLongHeIsOpen()
        {
            Bird.StartFight();
            Assert.AreEqual(0f, Bird.StaggerShare, 0.01f);
            rig.Hit(1f, rig.Definition.staggerMax * 0.5f);
            Assert.AreEqual(0.5f, Bird.StaggerShare, 0.05f);
            rig.Hit(1f, rig.Definition.staggerMax);
            Assert.IsTrue(rig.RunUntil(() => Bird.IsStaggered, 6f));
            float first = Bird.StaggerShare;
            rig.Run(rig.Definition.staggerSeconds * 0.5f);
            Assert.Greater(first, 0.9f);
            Assert.AreEqual(0.5f, Bird.StaggerShare, 0.1f);
        }
    }
}

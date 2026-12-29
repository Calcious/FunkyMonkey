using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class KurtCrowbainRulesTests
    {
        private BossTestRig rig;
        private KurtCrowbainBoss Kurt => (KurtCrowbainBoss)rig.Fighter;

        [SetUp] public void SetUp() => rig = new BossTestRig(7, KurtCrowbainContent.Fill);
        [TearDown] public void TearDown() => rig.Dispose();

        private List<BossHazard> Live(BossHazardKind kind) => Kurt.hazards.All.Where(h => h.InUse && h.Spec.Kind == kind).ToList();

        private void Only(string attack)
        {
            rig.Definition.attacks.RemoveAll(a => a.id != attack);
            BossAttackDefinition a = rig.Definition.attacks.Single();
            a.acts = new List<int> { 1 };
            a.minRange = 0f;
            a.maxRange = 99f;
            Kurt.StartFight();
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
        public void FiveActsRunInOrderAndTheFinaleHasTheMostHealth()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            Kurt.StartFight();
            var shares = new List<float>();
            float before = Kurt.Health;
            for (int act = 1; act <= 5; act++)
            {
                int now = act;
                Assert.IsTrue(rig.RunUntil(() => Kurt.Act == now && (!Kurt.IsInvulnerable || now == KurtCrowbainBoss.ChorusAct), 40f), "act " + act);
                if (act == KurtCrowbainBoss.ChorusAct) { Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f)); continue; }
                rig.Hit(5000f);
                shares.Add(before - Kurt.Health);
                before = Kurt.Health;
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, acts);
            Assert.AreEqual(BossState.Defeated, Kurt.State);
            Assert.AreEqual(shares.Max(), shares.Last());
        }

        [Test]
        public void TheChorusIsShortUntouchableAndLeadsOn()
        {
            Kurt.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => Kurt.State == BossState.Attacking, 8f));
            float seconds = 0f;
            for (; Kurt.Act == KurtCrowbainBoss.ChorusAct && seconds < 30f; seconds += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.That(seconds, Is.InRange(14f, 20f));
            Assert.GreaterOrEqual(Kurt.PatternsFired, 4);
            Assert.AreEqual(KurtCrowbainBoss.UndertowAct, Kurt.Act);
            Assert.AreEqual(0, Kurt.hazards.ActiveCount);
        }

        [Test]
        public void HisCutComesBackOnTheSameSpotLater()
        {
            Only(KurtCrowbainBoss.RustCut);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.EchoCut).Count > 0, 6f));
            BossHazard echo = Live(BossHazardKind.EchoCut).Single();
            Assert.GreaterOrEqual(echo.Spec.ArmDelay, 0.8f, "time to step away");
            Vector2 at = echo.Position;
            Assert.IsTrue(rig.RunUntil(() => echo.Launched, 2f));
            Assert.AreEqual(at.x, echo.Position.x, 0.001f);
            Assert.AreEqual(Kurt.Facing, Mathf.Sign(echo.Spec.HitOffset.x));
        }

        [Test]
        public void FeedingHimMakesTheRingGrowAndHurtsHimLess()
        {
            Only(KurtCrowbainBoss.Feedback);
            Assert.IsTrue(rig.RunUntil(() => Kurt.State == BossState.Telegraph, 6f));
            BossHazard ring = Live(BossHazardKind.Ring).Single();
            float width = ring.Spec.Size.x, damage = ring.Spec.Hit.Amount, health = Kurt.Health;
            Assert.AreEqual(HitOutcome.Guarded, rig.Hit(20f));
            Assert.AreEqual(health - 20f * Kurt.absorbShare, Kurt.Health, 0.01f);
            Assert.Greater(ring.Spec.Size.x, width);
            Assert.Greater(ring.Spec.Hit.Amount, damage);
            for (int i = 0; i < 20; i++) rig.Hit(10f);
            Assert.LessOrEqual(ring.Spec.Size.x, Kurt.ringRadiusMax * 2f + 0.001f);
            Assert.LessOrEqual(ring.Spec.Hit.Amount, Kurt.ringDamageMax);
        }

        [Test]
        public void NobodyFeedingHimLeavesHimOpenLonger()
        {
            Only(KurtCrowbainBoss.Feedback);
            float Rest(bool feed)
            {
                Assert.IsTrue(rig.RunUntil(() => Kurt.State == BossState.Telegraph, 20f));
                if (feed) rig.Hit(5f);
                Assert.IsTrue(rig.RunUntil(() => Kurt.State == BossState.Recovering, 5f));
                float rest = 0f;
                for (; Kurt.State == BossState.Recovering && rest < 9f; rest += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
                return rest;
            }
            Assert.AreEqual(Kurt.unfedRecovery, Rest(false) - Rest(true), 0.05f);
        }

        [Test]
        public void ChordsComeLowHighLow()
        {
            Only(KurtCrowbainBoss.BrokenChord);
            var order = new List<BossHazardKind>();
            GameEventsHazards(h => order.Add(h.Spec.Kind));
            Assert.IsTrue(rig.RunUntil(() => order.Count >= 3, 8f));
            CollectionAssert.AreEqual(new[] { BossHazardKind.WaveLow, BossHazardKind.WaveHigh, BossHazardKind.WaveLow }, order.Take(3));
            const float standing = 1.5f, jump = 3f;
            Assert.Greater(Kurt.waveHigh - Kurt.waveSize.y * 0.5f, standing, "the high one passes over his head");
            Assert.Less(Kurt.waveLow + Kurt.waveSize.y * 0.5f, jump - 1f, "the low one can be jumped");
        }

        private void GameEventsHazards(System.Action<BossHazard> seen) => Kurt.hazards.Launched += seen;

        [Test]
        public void TheSurgeStartsFarFromFunkyAndStaysLow()
        {
            Only(KurtCrowbainBoss.Undertow);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Surge).Count > 0, 6f));
            BossHazard surge = Live(BossHazardKind.Surge).Single();
            float near = Mathf.Abs(rig.Player.transform.position.x - surge.Position.x);
            Assert.GreaterOrEqual(near, (rig.Arena.maxX - rig.Arena.minX) * 0.5f);
            Assert.LessOrEqual(surge.Position.y + surge.Spec.Size.y * 0.5f, rig.Arena.floorY + 2.4f, "a beam is high enough");
        }

        [Test]
        public void HeLandsWhereTheWarningSaid()
        {
            Only(KurtCrowbainBoss.CarrionDrop);
            float warned = 0f;
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == KurtCrowbainBoss.DropLanding) warned = seconds; };
            Assert.IsTrue(rig.RunUntil(() => warned > 0f, 6f));
            float mark = rig.Player.transform.position.x;
            Assert.GreaterOrEqual(warned, 0.25f);
            rig.Player.transform.position += new Vector3(3f, 0f);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.EchoSlam).Count > 0, 2f));
            Assert.AreEqual(Mathf.Clamp(mark, rig.Arena.minX, rig.Arena.maxX), Kurt.Position.x, 0.1f);
            Assert.AreEqual(rig.Arena.floorY, Kurt.Position.y, 0.05f);
        }

        [Test]
        public void BirdsGoForWhereFunkyIsWhenTheyLeave()
        {
            Only(KurtCrowbainBoss.Murder);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Bird).Any(b => b.Launched), 6f));
            BossHazard bird = Live(BossHazardKind.Bird).First(b => b.Launched);
            Vector2 to = (Vector2)rig.Player.transform.position + new Vector2(0f, 0.8f) - bird.Position;
            Assert.Greater(Vector2.Dot(to.normalized, bird.Spec.Velocity.normalized), 0.97f);
            Assert.AreEqual(Kurt.birdSpeed, bird.Spec.Velocity.magnitude, 0.01f);
        }

        [Test]
        public void ABeamShakesFirstThenFallsThenComesBack()
        {
            var go = new GameObject("Beam", typeof(BoxCollider2D));
            var beam = go.AddComponent<CollapsingPlatform>();
            var top = go.GetComponent<Collider2D>();
            beam.Break(0.8f);
            for (float t = 0f; t < 0.7f; t += 0.02f) beam.Tick(0.02f);
            Assert.IsTrue(top.enabled, "it holds during the warning");
            for (float t = 0f; t < 0.3f; t += 0.02f) beam.Tick(0.02f);
            Assert.IsFalse(top.enabled);
            Assert.IsFalse(beam.Standing);
            for (float t = 0f; t < 7f; t += 0.02f) beam.Tick(0.02f);
            Assert.IsTrue(beam.Standing && top.enabled);
            Assert.AreEqual(0f, go.transform.position.y, 0.001f);
            Object.DestroyImmediate(go);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class McBambooRulesTests
    {
        private BossTestRig rig;
        private McBambooBoss Panda => (McBambooBoss)rig.Fighter;

        [SetUp] public void SetUp() => rig = new BossTestRig(7, McBambooContent.Fill);
        [TearDown] public void TearDown() => rig.Dispose();

        private List<BossHazard> Live(BossHazardKind kind) => Panda.hazards.All.Where(h => h.InUse && h.Spec.Kind == kind).ToList();

        private void Only(string attack)
        {
            rig.Definition.attacks.RemoveAll(a => a.id != attack && a.id != McBambooBoss.FlowAnswer);
            BossAttackDefinition a = rig.Definition.attacks.Single(x => x.id == attack);
            a.acts = new List<int> { 1 };
            a.minRange = 0f;
            a.maxRange = 99f;
            Panda.StartFight();
        }

        private static void Strike(BossHazard word, float staggerTimes = 1f) =>
            ((IDamageable)word).ReceiveHit(new DamageInfo { Team = Team.Player, Amount = 5f, StaggerTimes = staggerTimes, AttackId = "test" });

        private void ToTheCypher()
        {
            Panda.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => Panda.Act == McBambooBoss.CypherAct && Panda.State == BossState.Attacking, 10f));
        }

        [Test]
        public void EveryAttackIsAnnouncedAndCanBePunished()
        {
            foreach (BossAttackDefinition a in rig.Definition.attacks)
            {
                Assert.GreaterOrEqual(a.telegraph, 0.5f, a.id);
                Assert.GreaterOrEqual(a.recovery, 0.8f, a.id);
                foreach (string next in a.followUps ?? new List<string>()) Assert.IsNotNull(rig.Definition.FindAttack(next), next);
            }
            Assert.AreEqual(rig.Definition.attacks.Max(a => a.recovery), rig.Definition.FindAttack(McBambooBoss.FinalVerse).recovery, "the biggest attack leaves the biggest opening");
        }

        [Test]
        public void FiveActsRunInOrderAndTheVerseHasTheMostHealth()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            Panda.StartFight();
            var shares = new List<float>();
            float before = Panda.Health;
            for (int act = 1; act <= 5; act++)
            {
                int now = act;
                Assert.IsTrue(rig.RunUntil(() => Panda.Act == now && Panda.State != BossState.PhaseTransition, 40f), "act " + act);
                if (act == McBambooBoss.CypherAct) { Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f)); continue; }
                Assert.IsTrue(rig.RunUntil(() => !Panda.IsListening, 5f));
                rig.Hit(5000f);
                shares.Add(before - Panda.Health);
                before = Panda.Health;
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, acts);
            Assert.AreEqual(BossState.Defeated, Panda.State);
            Assert.AreEqual(shares.Max(), shares.Last());
        }

        [Test]
        public void TheCypherEndsWithItsTrackWhenNobodyAnswers()
        {
            ToTheCypher();
            float seconds = 0f;
            int words = 0, pulses = 0;
            Panda.hazards.Spawned += h => { if (h.Spec.Kind == BossHazardKind.Word) words++; else if (h.Spec.Kind == BossHazardKind.WaveLow) pulses++; };
            for (; Panda.Act == McBambooBoss.CypherAct && seconds < 30f; seconds += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.That(seconds, Is.InRange(15f, 20f));
            Assert.GreaterOrEqual(words, 10, "more than enough to answer six");
            Assert.GreaterOrEqual(pulses, 10);
            Assert.AreEqual(McBambooBoss.TrainAct, Panda.Act);
            Assert.AreEqual(0, Panda.hazards.ActiveCount);
            Assert.IsTrue(rig.RunUntil(() => Panda.State != BossState.PhaseTransition, 6f));
            Assert.IsFalse(Panda.IsStaggered);
        }

        [Test]
        public void SixAnswersKnockHimOffTheSign()
        {
            ToTheCypher();
            float health = Panda.Health, seconds = 0f;
            Assert.IsTrue(Panda.ShowsStagger, "the bar counts the answers");
            for (; Panda.Act == McBambooBoss.CypherAct && seconds < 18f; seconds += BossTestRig.Step)
            {
                foreach (BossHazard word in Live(BossHazardKind.Word)) if (word.CanReturn) Strike(word);
                Assert.AreEqual(Panda.Answers / 6f, Panda.StaggerShare, 0.01f);
                rig.Run(BossTestRig.Step * 0.5f);
            }
            Assert.Less(seconds, 12f);
            Assert.AreEqual(health, Panda.Health, "answered, not hurt");
            Assert.IsTrue(rig.RunUntil(() => Panda.IsStaggered, 6f), "he starts the next phase on his back");
            Assert.AreEqual(McBambooBoss.TrainAct, Panda.Act);
        }

        [Test]
        public void AWordComesBackOnceAndHurtsHim()
        {
            Only(McBambooBoss.SpitBars);
            BossHazard word = null;
            Assert.IsTrue(rig.RunUntil(() => (word = Live(BossHazardKind.Word).FirstOrDefault()) != null, 6f));
            float health = Panda.Health, bar = Panda.StaggerShare;
            int returned = 0;
            GameEvents.WordReturned += (who, at, facing) => returned++;
            Strike(word, 1.4f);
            Strike(word);
            Assert.AreEqual(1, returned);
            Assert.IsTrue(rig.RunUntil(() => Panda.Health < health, 2f));
            Assert.AreEqual(health - Panda.answerDamage, Panda.Health, 0.01f);
            Assert.AreEqual(bar + Panda.answerStagger * 1.4f / rig.Definition.staggerMax, Panda.StaggerShare, 0.03f, "Funky's stagger bonus counts");
        }

        [Test]
        public void WhoeverSwingsWhileHeListensGetsAnAnswer()
        {
            Only(McBambooBoss.FlowState);
            Assert.IsTrue(rig.RunUntil(() => Panda.IsListening, 6f));
            float health = Panda.Health;
            rig.Hit(50f, 50f);
            Assert.AreEqual(health, Panda.Health);
            Assert.AreEqual(0f, Panda.StaggerShare, 0.01f);
            Assert.IsTrue(rig.RunUntil(() => Panda.CurrentAttackId == McBambooBoss.FlowAnswer && Panda.State == BossState.Telegraph, 1f));
        }

        [Test]
        public void LeftAloneHeNodsOffAndIsOpen()
        {
            Only(McBambooBoss.FlowState);
            Assert.IsTrue(rig.RunUntil(() => Panda.IsListening, 6f));
            Assert.IsTrue(rig.RunUntil(() => !Panda.IsListening, 3f));
            float health = Panda.Health;
            rig.Hit(20f);
            Assert.AreEqual(health - 20f, Panda.Health, 0.01f);
            Assert.IsTrue(rig.RunUntil(() => Panda.State == BossState.Recovering, 1f));
        }

        [Test]
        public void RecordsRollOutStopAndComeBack()
        {
            Only(McBambooBoss.Scratch);
            BossHazard record = null;
            Assert.IsTrue(rig.RunUntil(() => (record = Live(BossHazardKind.Vinyl).FirstOrDefault()) != null, 6f));
            int turned = 0;
            GameEvents.VinylTurned += at => turned++;
            float out0 = Mathf.Sign(record.Spec.Velocity.x);
            Assert.IsTrue(rig.RunUntil(() => record.Spec.Velocity == Vector2.zero, 2f));
            Assert.GreaterOrEqual(turned, 1);
            Assert.IsTrue(rig.RunUntil(() => record.InUse && record.Spec.Velocity.x * out0 < 0f, 1f));
        }

        /// <summary>Low ones pass under a jump, high ones over a standing Funky, and the bell comes first.</summary>
        [Test]
        public void SignalsOnTheTrainAreFair()
        {
            ToTheCypher();
            Assert.IsTrue(rig.RunUntil(() => Panda.Act == McBambooBoss.TrainAct && Panda.State != BossState.PhaseTransition, 30f));
            int warned = 0;
            GameEvents.SignalWarned += (at, high) => warned++;
            var seen = new HashSet<BossHazardKind>();
            Panda.hazards.Spawned += h =>
            {
                if (h.Spec.Kind != BossHazardKind.SignalLow && h.Spec.Kind != BossHazardKind.SignalHigh) return;
                seen.Add(h.Spec.Kind);
                Assert.GreaterOrEqual(h.Spec.ArmDelay, 0.8f);
                if (h.Spec.Kind == BossHazardKind.SignalLow) Assert.Less(h.Position.y + h.Spec.Size.y * 0.5f, rig.Arena.floorY + 1.5f);
                else Assert.Greater(h.Position.y - h.Spec.Size.y * 0.5f, rig.Arena.floorY + 1.9f);
            };
            rig.Run(16f);
            Assert.AreEqual(2, seen.Count);
            Assert.GreaterOrEqual(warned, 3);
        }

        [Test]
        public void HeLandsWhereTheWarningSaidAndPulsesRollBothWays()
        {
            Only(McBambooBoss.BarBreaker);
            float warned = 0f;
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == McBambooBoss.BreakerLanding) warned = seconds; };
            Assert.IsTrue(rig.RunUntil(() => warned > 0f, 6f));
            float mark = rig.Player.transform.position.x;
            Assert.GreaterOrEqual(warned, 0.25f);
            rig.Player.transform.position += new Vector3(3f, 0f);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.WaveLow).Count == 2, 2f));
            Assert.AreEqual(Mathf.Clamp(mark, rig.Arena.minX, rig.Arena.maxX), Panda.Position.x, 0.1f);
        }

        [Test]
        public void AParryCanKnockHimOffBalance()
        {
            Panda.StartFight();
            ((IStaggerable)Panda).Unbalance(rig.Definition.staggerMax * 0.5f);
            Assert.AreEqual(0.5f, Panda.StaggerShare, 0.03f);
            Assert.AreEqual(rig.Definition.maxHealth, Panda.Health);
        }
    }
}

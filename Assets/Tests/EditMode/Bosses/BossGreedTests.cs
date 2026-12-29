using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>Taking too much out of one opening gets an answer, and only then.</summary>
    public class BossGreedTests
    {
        private BossTestRig rig;

        [TearDown] public void TearDown() => rig.Dispose();

        private void Open(System.Action<BossDefinition> fill)
        {
            rig = new BossTestRig(7, fill);
            foreach (BossAttackDefinition a in rig.Definition.attacks) a.followUps = new System.Collections.Generic.List<string>();
            rig.Definition.minRecoverySeconds = 2f;
            rig.Fighter.StartFight();
            Assert.IsTrue(rig.RunUntil(() => rig.Fighter.State == BossState.Recovering, 20f));
        }

        private void Strike(string move, bool echo = false) =>
            rig.Fighter.ReceiveHit(new DamageInfo { AttackId = move, Team = Team.Player, Amount = 1f, Echo = echo });

        private BossState AfterTheOpening()
        {
            Assert.IsTrue(rig.RunUntil(() => rig.Fighter.State != BossState.Recovering, 6f));
            return rig.Fighter.State;
        }

        private static readonly System.Action<BossDefinition>[] Bosses = { SynthHawkContent.Fill, KurtCrowbainContent.Fill, McBambooContent.Fill };

        [Test]
        public void ThreeMovesAreAnsweredAtOnce([Values(0, 1, 2)] int who)
        {
            Open(Bosses[who]);
            // The answer has to be ready, whichever attack came before.
            rig.Definition.attacks.ForEach(a => a.cooldown = 0f);
            rig.RunUntil(() => rig.Fighter.State != BossState.Recovering, 6f);
            rig.RunUntil(() => rig.Fighter.State == BossState.Recovering && rig.Fighter.CurrentAttackId != rig.Definition.answerId, 40f);
            foreach (string move in new[] { "a", "b", "c" }) Strike(move);
            Assert.AreEqual(BossState.Telegraph, AfterTheOpening());
            Assert.AreEqual(rig.Definition.answerId, rig.Fighter.CurrentAttackId);
        }

        [Test]
        public void OneMoveWithManyHitsIsNotGreed([Values(0, 1, 2)] int who)
        {
            Open(Bosses[who]);
            for (int i = 0; i < 6; i++) Strike("flurry");
            Strike("b");
            Strike("c", echo: true);
            Assert.AreEqual(BossState.Idle, AfterTheOpening());
        }

        [Test]
        public void TheAnswerNeedsItsRestToo()
        {
            Open(McBambooContent.Fill);
            string answer = rig.Definition.answerId;
            rig.Definition.FindAttack(answer).cooldown = 60f;
            foreach (string move in new[] { "a", "b", "c" }) Strike(move);
            Assert.AreEqual(BossState.Telegraph, AfterTheOpening());
            Assert.AreEqual(answer, rig.Fighter.CurrentAttackId);
            Assert.IsTrue(rig.RunUntil(() => rig.Fighter.State == BossState.Recovering, 20f));
            foreach (string move in new[] { "a", "b", "c" }) Strike(move);
            Assert.AreEqual(BossState.Idle, AfterTheOpening(), "he cannot be kept answering forever");
        }
    }
}

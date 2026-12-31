using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>What the end of an act cuts off a Remix Attack arrives in the next act with health. Plays the acts of all nine bosses with their own numbers.</summary>
    public class RemixCarryTests
    {
        /// <summary>A boss whose acts without health end at once: only the rules of BossController count.</summary>
        private sealed class Quick : BossController
        {
            protected override void OnActStarted()
            {
                if (Act <= definition.actThresholds.Count && definition.ActEndHealth(Act) <= 0f) BeginNextAct();
                else base.OnActStarted();
            }
        }

        public static readonly string[] Bosses = { "goat", "hawk", "crow", "peacock", "bamboo", "rat", "owl", "flamingo", "mantis" };

        private static void Fill(string name, BossDefinition d)
        {
            switch (name)
            {
                case "goat": MetalGoatContent.Fill(d); break;
                case "hawk": SynthHawkContent.Fill(d); break;
                case "crow": KurtCrowbainContent.Fill(d); break;
                case "peacock": BassPeacockContent.Fill(d); break;
                case "bamboo": McBambooContent.Fill(d); break;
                case "rat": PunkRatContent.Fill(d); break;
                case "owl": EmoOwlContent.Fill(d); break;
                case "flamingo": ElectroPopFlamingoContent.Fill(d); break;
                default: MainstreamMantisContent.Fill(d); break;
            }
        }

        private readonly List<UnityEngine.Object> made = new List<UnityEngine.Object>();
        private readonly List<float> rests = new List<float>();

        [SetUp]
        public void SetUp()
        {
            GameEvents.ResetAll();
            rests.Clear();
            GameEvents.RemixAftershock += (boss, id, amount, at) => rests.Add(amount);
        }

        [TearDown] public void TearDown() { Clear(); GameEvents.ResetAll(); }

        private void Clear()
        {
            foreach (UnityEngine.Object o in made) if (o != null) UnityEngine.Object.DestroyImmediate(o);
            made.Clear();
        }

        private Quick Begin(string name)
        {
            var d = ScriptableObject.CreateInstance<BossDefinition>();
            Fill(name, d);
            d.attacks.Clear();
            var go = new GameObject("Quick");
            var target = new GameObject("Target");
            made.Add(d); made.Add(go); made.Add(target);
            var boss = go.AddComponent<Quick>();
            boss.definition = d;
            boss.seed = 1;
            boss.Initialize();
            boss.SetTarget(target);
            boss.StartFight();
            return boss;
        }

        private static void Blow(BossController boss, float amount, bool remix = true, bool echo = false) =>
            boss.ReceiveHit(new DamageInfo { AttackId = RemixAttacks.FunkyExplosion, Team = Team.Player, Amount = amount, Remix = remix, Echo = echo });

        private static void RunUntilReachable(BossController boss) { for (int i = 0; i < 3000 && !boss.CanBeReached; i++) boss.Tick(0.02f); }
        private static void RunUntilPaid(BossController boss) { for (int i = 0; i < 3000 && (!boss.CanBeReached || boss.Carried > 0f); i++) boss.Tick(0.02f); }

        /// <summary>Takes him to this health with small blows, through every act on the way.</summary>
        private static void BringTo(BossController boss, float health)
        {
            for (int i = 0; i < 100000 && boss.Health > health + 0.01f; i++)
            {
                if (boss.CanBeReached) Blow(boss, Mathf.Min(20f, boss.Health - health), false);
                boss.Tick(0.02f);
            }
            RunUntilReachable(boss);
        }

        [Test]
        public void TheRestArrivesInTheNextActWithHealthAndTakesAtMostHalfOfIt([ValueSource(nameof(Bosses))] string name)
        {
            BossDefinition d = Begin(name).definition;
            for (int act = 1; act <= d.actThresholds.Count; act++)
            {
                float end = d.ActEndHealth(act);
                if (end <= 0f) continue;
                float next = 0f;
                for (int later = act + 1; later <= d.actThresholds.Count && next <= 0f; later++) next = d.ActEndHealth(later);
                rests.Clear();
                Quick boss = Begin(name);
                BringTo(boss, end + 10f);
                Assert.AreEqual(act, boss.Act);
                Blow(boss, RemixAttacks.Damage);
                Assert.AreEqual(end, boss.Health, 0.1f, "no act is skipped");
                Assert.AreEqual(RemixAttacks.Damage - 10f, boss.Carried, 0.1f);
                RunUntilPaid(boss);
                float expected = Mathf.Min(RemixAttacks.Damage - 10f, (end - next) * RemixAttacks.CarryLimit);
                Assert.AreEqual(1, rests.Count, "one number");
                Assert.AreEqual(expected, rests[0], 0.1f, $"{name}, after act {act}");
                Assert.AreEqual(end - expected, boss.Health, 0.1f);
                for (int i = 0; i < 250; i++) boss.Tick(0.02f);
                Assert.AreEqual(1, rests.Count, "it is paid once");
            }
        }

        [Test]
        public void OnlyTheBlowOfARemixAttackIsCarried()
        {
            foreach (bool beat in new[] { false, true })
            {
                Quick boss = Begin("hawk");
                BringTo(boss, boss.definition.ActEndHealth(1) + 10f);
                Blow(boss, 400f, beat, beat);
                Assert.AreEqual(0f, boss.Carried, beat ? "an extra beat" : "a move");
            }
        }

        [Test]
        public void NothingIsLeftAfterTheFightOrTheLastAct()
        {
            Quick boss = Begin("hawk");
            BringTo(boss, boss.definition.ActEndHealth(1) + 10f);
            Blow(boss, 400f);
            Assert.Greater(boss.Carried, 0f);
            boss.StopFight();
            Assert.AreEqual(0f, boss.Carried);
            boss = Begin("hawk");
            BringTo(boss, 20f);
            Blow(boss, 400f);
            Assert.IsFalse(boss.IsAlive);
            Assert.AreEqual(0f, boss.Carried);
        }

        [Test]
        public void TwoRemixAttacksShareOneLimit()
        {
            Quick boss = Begin("hawk");
            BossDefinition d = boss.definition;
            BringTo(boss, d.ActEndHealth(1) + 10f);
            Blow(boss, 400f);
            RunUntilReachable(boss);
            Blow(boss, 2000f);   // before the first rest has arrived
            RunUntilPaid(boss);
            Assert.AreEqual(1, rests.Count);
            Assert.AreEqual((d.ActEndHealth(3) - d.ActEndHealth(4)) * RemixAttacks.CarryLimit, rests[0], 0.1f);
        }

        /// <summary>For the documents: what one Remix Attack takes on average, at a moment picked evenly over his health.</summary>
        [Test]
        public void ItTakesMoreThanWithoutTheRest([ValueSource(nameof(Bosses))] string name)
        {
            float max = Begin(name).definition.maxHealth, step = max / 60f, before = 0f, cut = 0f, now = 0f;
            int n = 0;
            for (float health = max; health > 1f; health -= step, n++)
            {
                Quick boss = Begin(name);
                BringTo(boss, health);
                float start = boss.Health;
                before += boss.RemixLoss(RemixAttacks.Damage * 0.5f);
                cut += boss.RemixLoss(RemixAttacks.Damage);
                Blow(boss, RemixAttacks.Damage);
                if (boss.IsAlive) RunUntilPaid(boss);
                now += start - boss.Health;
                Clear();
            }
            Debug.Log($"[carry] {name}: health {max:0}, 225 cut {before / n:0}, 450 cut {cut / n:0}, 450 carried {now / n:0}, times {now / before:0.00}");
            Assert.Greater(now, cut);
        }
    }
}

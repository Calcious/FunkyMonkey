using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class EmoOwlRulesTests
    {
        private BossTestRig rig;
        private EmoOwlBoss Owl => (EmoOwlBoss)rig.Fighter;

        [SetUp] public void SetUp() => rig = new BossTestRig(7, EmoOwlContent.Fill);
        [TearDown] public void TearDown() => rig.Dispose();

        private List<BossHazard> Live(BossHazardKind kind) => Owl.hazards.All.Where(h => h.InUse && h.Spec.Kind == kind).ToList();

        private void Only(string attack)
        {
            rig.Definition.attacks.RemoveAll(a => a.id != attack && a.id != EmoOwlBoss.SilentHunt);
            BossAttackDefinition a = rig.Definition.attacks.Single(x => x.id == attack);
            a.acts = new List<int> { 1 };
            a.minRange = 0f;
            a.maxRange = 99f;
            Owl.StartFight();
        }

        private void ToTheBelfry()
        {
            Owl.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => Owl.Act == EmoOwlBoss.BelfryAct && Owl.State == BossState.Attacking, 10f));
        }

        private BelfryBell Bell()
        {
            var bell = rig.Make("Bell").AddComponent<BelfryBell>();
            bell.Owl = Owl;
            return bell;
        }

        [Test]
        public void EveryAttackIsAnnouncedAndCanBePunished()
        {
            foreach (BossAttackDefinition a in rig.Definition.attacks)
            {
                Assert.GreaterOrEqual(a.telegraph, 0.45f, a.id);
                Assert.GreaterOrEqual(a.recovery, 0.8f, a.id);
                foreach (string next in a.followUps ?? new List<string>()) Assert.IsNotNull(rig.Definition.FindAttack(next), next);
                foreach (BossHitWindow w in a.windows) Assert.LessOrEqual(w.end, a.active, a.id);
            }
            Assert.AreEqual(rig.Definition.attacks.Max(a => a.recovery), rig.Definition.FindAttack(EmoOwlBoss.LastSong).recovery, "the biggest attack leaves the biggest opening");
        }

        [Test]
        public void FiveActsRunInOrderAndTheEclipseHasTheMostHealth()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            Owl.StartFight();
            var shares = new List<float>();
            float before = Owl.Health;
            for (int act = 1; act <= 5; act++)
            {
                int now = act;
                Assert.IsTrue(rig.RunUntil(() => Owl.Act == now && Owl.State != BossState.PhaseTransition, 50f), "act " + act);
                if (act == EmoOwlBoss.BelfryAct) continue;
                rig.Hit(5000f);
                shares.Add(before - Owl.Health);
                before = Owl.Health;
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, acts);
            Assert.AreEqual(BossState.Defeated, Owl.State);
            Assert.AreEqual(shares.Max(), shares.Last());
        }

        /// <summary>The heart of the fight: the wait is unknown, the glint never lies.</summary>
        [TestCase(EmoOwlBoss.SilentWing)]
        [TestCase(EmoOwlBoss.MoonlitLament)]
        [TestCase(EmoOwlBoss.FinalGoodbye)]
        [TestCase(EmoOwlBoss.FallingFeather)]
        [TestCase(EmoOwlBoss.MidnightWaltz)]
        [TestCase(EmoOwlBoss.LastSong)]
        public void TheGlintComesAlwaysAsLongBeforeTheBlow(string attack)
        {
            float clock = 0f, glint = -1f, promised = 0f;
            int blows = 0;
            var waits = new List<float>();
            GameEvents.BossGlint += (who, at, seconds) => { glint = clock; promised = seconds; };
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == attack) waits.Add(seconds); };
            GameEvents.AttackActive += (who, id, at, facing) =>
            {
                if (who != Owl.gameObject || id != attack || glint < 0f) return;
                Assert.AreEqual(EmoOwlBoss.Glint, promised, 0.03f);
                Assert.AreEqual(EmoOwlBoss.Glint, clock - glint, 0.045f);
                glint = -1f;
                blows++;
            };
            Only(attack);
            for (; clock < 45f; clock += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.GreaterOrEqual(blows, 4);
            if (attack == EmoOwlBoss.LastSong || attack == EmoOwlBoss.FallingFeather || attack == EmoOwlBoss.MidnightWaltz) return;
            Assert.GreaterOrEqual(waits.Distinct().Count(), 3, "no two waits alike");
            for (int i = 1; i < waits.Count; i++) Assert.AreNotEqual(waits[i - 1], waits[i]);
        }

        [Test]
        public void ABlowInThePauseShakesHimThreeTimesAsMuch()
        {
            int broken = 0;
            GameEvents.SilenceBroken += (who, at) => broken++;
            Only(EmoOwlBoss.SilentWing);
            Assert.IsTrue(rig.RunUntil(() => Owl.IsHolding, 6f));
            rig.Hit(1f, 10f);
            Assert.AreEqual(30f, Owl.StaggerBuildup, 0.5f);
            rig.Hit(1f, 40f);
            Assert.IsTrue(Owl.IsStaggered, "he drops the swing at once");
            Assert.AreEqual(1, broken);
        }

        [Test]
        public void ABellBringsHimDownOnlyWhileHeFlies()
        {
            ToTheBelfry();
            BelfryBell bell = Bell();
            Assert.IsFalse(Owl.CanBeRungDown);
            bell.Strike();
            Assert.IsFalse(bell.Cracked);
            Assert.IsTrue(bell.Resting, "it has to come to rest first");
            Assert.AreEqual(0, Owl.Rings);
            Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f));
            BelfryBell next = Bell();
            Assert.IsTrue(rig.RunUntil(() => Owl.CanBeRungDown, 6f));
            next.Strike();
            Assert.IsTrue(next.Cracked);
            Assert.AreEqual(1, Owl.Rings);
            float health = Owl.Health;
            rig.Run(1f);
            Assert.AreEqual(HitOutcome.Hit, rig.Hit(50f), "on the floor he can be hurt");
            Assert.Less(Owl.Health, health);
        }

        [Test]
        public void ThreeBellsEndTheBelfryAndHeStartsTheNaveOnTheFloor()
        {
            ToTheBelfry();
            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(rig.RunUntil(() => Owl.CanBeRungDown, 9f), "bell " + i);
                Bell().Strike();
                rig.Run(0.8f);
                rig.Hit(5000f);
            }
            Assert.IsTrue(rig.RunUntil(() => Owl.Act == EmoOwlBoss.NaveAct, 2f));
            Assert.Greater(Owl.Health, rig.Definition.ActEndHealth(EmoOwlBoss.NaveAct) + 100f, "the nave is not skipped");
            Assert.IsTrue(rig.RunUntil(() => Owl.IsStaggered, 6f));
        }

        [Test]
        public void ThrownThingsReachHimInTheBelfryOnceHeIsDown()
        {
            ToTheBelfry();
            Assert.IsFalse(Owl.CanBeReached);
            Assert.IsTrue(rig.RunUntil(() => Owl.CanBeRungDown, 6f));
            Bell().Strike();
            rig.Run(1f);
            Assert.IsTrue(Owl.CanBeReached);
            Assert.IsFalse(Owl.CanBeRemixed, "a Remix Attack has no room there");
        }

        [Test]
        public void EveryFlightIsAnnouncedByHisEyes()
        {
            ToTheBelfry();
            float clock = 0f, opened = -1f;
            int flights = 0;
            GameEvents.EyesOpened += (who, at, seconds) => { opened = clock; Assert.GreaterOrEqual(seconds, 0.75f); };
            GameEvents.AttackActive += (who, id, at, facing) =>
            {
                if (id != EmoOwlBoss.SilentHunt) return;
                Assert.GreaterOrEqual(clock - opened, 0.74f);
                opened = -9f;
                flights++;
            };
            for (; Owl.Act == EmoOwlBoss.BelfryAct && clock < 40f; clock += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.That(clock, Is.InRange(22f, 30f), "it ends by itself");
            Assert.GreaterOrEqual(flights, 6);
        }

        /// <summary>One part keeps its light, and it is always the next one.</summary>
        [Test]
        public void TheLightIsAlwaysNextToFunky()
        {
            rig.Arena.minX = -13.8f;
            rig.Arena.maxX = 13.8f;
            int rounds = 0;
            Owl.hazards.Spawned += h =>
            {
                if (h.Spec.Kind != BossHazardKind.Dark || Live(BossHazardKind.Dark).Count(d => d.SecondsToLaunch > 0.9f) != 4) return;
                rounds++;
                float x = (Owl.LitPart - 2) * Owl.partWidth, me = rig.Player.transform.position.x;
                Assert.IsTrue(Live(BossHazardKind.Dark).Where(d => d.SecondsToLaunch > 0f).All(d => Mathf.Abs(d.Position.x - x) > 5f));
                Assert.That(Mathf.Abs(x - me), Is.InRange(2.9f, 9.1f), "reachable, but not where he stands");
                rig.Player.transform.position = new Vector3(x, 0f);
            };
            Only(EmoOwlBoss.CandlesOut);
            rig.Run(25f);
            Assert.GreaterOrEqual(rounds, 4);
        }

        [Test]
        public void MothsFollowAndDieToAnything()
        {
            int cut = 0;
            GameEvents.MothCut += at => cut++;
            Only(EmoOwlBoss.Moths);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Moth).Count == 4, 8f));
            rig.Player.transform.position = new Vector3(-6f, 0f);
            rig.Run(2.5f);
            List<BossHazard> moths = Live(BossHazardKind.Moth);
            Assert.AreEqual(4, moths.Count);
            Assert.Less(moths.Average(m => m.Position.x), 3f);
            foreach (BossHazard m in moths) ((IDamageable)m).ReceiveHit(new DamageInfo { Team = Team.Player, Amount = 1f, Thrown = true });
            Assert.AreEqual(4, cut);
            Assert.IsEmpty(Live(BossHazardKind.Moth));
        }

        [Test]
        public void TheCrossGoesThroughFunkyAndTheEclipseDrawsOneMore()
        {
            rig.Definition.FindAttack(EmoOwlBoss.BleedingMoon);
            var spots = new List<Vector2>();
            Owl.hazards.Spawned += h =>
            {
                if (h.Spec.Kind == BossHazardKind.ArcV) { Assert.AreEqual(rig.Player.transform.position.x, h.Position.x, 0.01f); spots.Add(h.Position); }
                if (h.Spec.Kind == BossHazardKind.ArcH) Assert.That(h.Position.y, Is.InRange(0.85f, 1f));
                Assert.GreaterOrEqual(h.Spec.ArmDelay, 0.7f);
            };
            Only(EmoOwlBoss.BleedingMoon);
            Assert.IsTrue(rig.RunUntil(() => Owl.State == BossState.Recovering, 9f));
            Assert.AreEqual(2, spots.Count);
        }

        [Test]
        public void QuillsHangAndThenFlyOneAfterAnother()
        {
            var launches = new List<float>();
            float clock = 0f;
            Owl.hazards.Launched += h => { if (h.Spec.Kind == BossHazardKind.Quill) launches.Add(clock); };
            Only(EmoOwlBoss.QuillRain);
            for (; clock < 7f && launches.Count < 9; clock += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.AreEqual(9, launches.Count);
            for (int i = 1; i < 9; i++) Assert.That(launches[i] - launches[i - 1], Is.InRange(0.1f, 0.18f));
        }
    }
}

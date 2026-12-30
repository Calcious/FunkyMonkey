using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class SlowedPlayer : MonoBehaviour, ISlowable
    {
        public int times;
        public void Slow(float share, float seconds) => times++;
    }

    public class ElectroPopFlamingoRulesTests
    {
        private const float BodyHalf = 0.35f, Height = 1.5f, OneStep = BossTestRig.Step * 0.5f;
        private BossTestRig rig;
        private ElectroPopFlamingoBoss Diva => (ElectroPopFlamingoBoss)rig.Fighter;
        private float Funky { get => rig.Player.transform.position.x; set => rig.Player.transform.position = new Vector3(value, 0f); }

        [SetUp] public void SetUp() => rig = new BossTestRig(7, ElectroPopFlamingoContent.Fill);

        [TearDown]
        public void TearDown()
        {
            foreach (PopHologram copy in Diva.Copies) if (copy != null) Object.DestroyImmediate(copy.gameObject);
            if (Diva.definition != rig.Definition) Object.DestroyImmediate(Diva.definition);
            rig.Dispose();
        }

        private List<BossHazard> Live(BossHazardKind kind) => Diva.hazards.All.Where(h => h.InUse && h.Spec.Kind == kind).ToList();

        /// <summary>She knows only this attack, already in the first act.</summary>
        private void Only(string attack, int rivals = 0)
        {
            Diva.Grow(rivals);
            BossDefinition d = Diva.definition;
            d.attacks.RemoveAll(a => a.id != attack && a.id != ElectroPopFlamingoBoss.FollowSpot);
            BossAttackDefinition only = d.attacks.Single(x => x.id == attack);
            only.acts = new List<int> { 1 };
            only.minRange = 0f;
            only.maxRange = 99f;
            only.followUps = new List<string>();
            Diva.StartFight();
        }

        private void Begins(string attack) => Assert.IsTrue(rig.RunUntil(() => Diva.State == BossState.Attacking && Diva.CurrentAttackId == attack, 12f), attack);

        private void WideStage()
        {
            rig.Arena.minX = -13.8f;
            rig.Arena.maxX = 13.8f;
        }

        private void ToTheFloor()
        {
            rig.Arena.minX = -11.8f;
            rig.Arena.maxX = 11.8f;
            rig.Arena.raisedStage = new Vector2(0f, 5f);
            Diva.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => Diva.IsConducting, 10f));
        }

        [Test]
        public void EveryAttackIsAnnouncedAndCanBePunished()
        {
            foreach (BossAttackDefinition a in rig.Definition.attacks)
            {
                Assert.GreaterOrEqual(a.telegraph, 0.45f, a.id);
                Assert.GreaterOrEqual(a.recovery, 0.8f, a.id);
                foreach (string next in a.followUps) Assert.IsNotNull(rig.Definition.FindAttack(next), next);
                foreach (BossHitWindow w in a.windows) Assert.LessOrEqual(w.end, a.active, a.id);
            }
            Assert.AreEqual(rig.Definition.attacks.Max(a => a.recovery), rig.Definition.FindAttack(ElectroPopFlamingoBoss.SupernovaFinale).recovery, "the biggest attack leaves the biggest opening");
        }

        [Test]
        public void FiveActsRunInOrderAndTheEncoreHasTheMostHealth()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            Diva.StartFight();
            var shares = new List<float>();
            float before = Diva.Health;
            for (int act = 1; act <= 5; act++)
            {
                int now = act;
                Assert.IsTrue(rig.RunUntil(() => Diva.Act == now && Diva.State != BossState.PhaseTransition, 50f), "act " + act);
                if (act == ElectroPopFlamingoBoss.FloorAct) continue;
                rig.Hit(5000f);
                shares.Add(before - Diva.Health);
                before = Diva.Health;
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, acts);
            Assert.AreEqual(BossState.Defeated, Diva.State);
            Assert.AreEqual(shares.Max(), shares.Last());
        }

        [Test]
        public void TheStepLandsBehindFunkyAndTheKickIsAlwaysAsFarAway()
        {
            float clock = 0f, marked = -1f;
            int kicks = 0;
            GameEvents.StepMarked += (who, spot, seconds) =>
            {
                marked = clock;
                Assert.AreEqual(ElectroPopFlamingoBoss.StepLock, seconds, 1e-4f);
                Assert.AreEqual(Diva.stepBehind, Mathf.Abs(spot.x - Funky), 0.01f);
                Assert.That(spot.x, Is.InRange(Diva.MinX, Diva.MaxX));
            };
            GameEvents.AttackActive += (who, id, at, facing) =>
            {
                if (id != ElectroPopFlamingoBoss.SpotlightStep) return;
                Assert.AreEqual(ElectroPopFlamingoBoss.StepLock, clock - marked, 0.045f);
                Assert.Greater((Funky - Diva.Position.x) * facing, 0f, "she kicks towards him");
                kicks++;
            };
            Only(ElectroPopFlamingoBoss.SpotlightStep);
            for (; clock < 25f; clock += BossTestRig.Step) rig.Run(OneStep);
            Assert.GreaterOrEqual(kicks, 4);
        }

        /// <summary>The acts in which she steps twice: she has only this attack, and the fight is brought there.</summary>
        private void OnlyLate(string attack, int act)
        {
            BossAttackDefinition a = rig.Definition.FindAttack(attack);
            foreach (BossAttackDefinition other in rig.Definition.attacks) if (other != a && other.id != ElectroPopFlamingoBoss.FollowSpot) other.acts = new List<int> { 1 };
            a.acts = new List<int> { 3, 4, 5 };
            a.minRange = 0f;
            a.maxRange = 99f;
            a.cooldown = 0f;
            a.followUps = new List<string>();
            rig.Arena.raisedStage = new Vector2(0f, 5f);
            Diva.StartFight();
            for (int now = 1; now < act; now++)
            {
                if (Diva.Act != ElectroPopFlamingoBoss.FloorAct) rig.Hit(5000f);
                int next = now + 1;
                Assert.IsTrue(rig.RunUntil(() => Diva.Act == next && Diva.State != BossState.PhaseTransition, 50f), "act " + next);
            }
        }

        [TestCase(3, 2)]
        [TestCase(4, 2)]
        [TestCase(5, 3)]
        public void FromTheThirdActOnSheStepsAgainAndEveryStepIsMarked(int act, int count)
        {
            OnlyLate(ElectroPopFlamingoBoss.SpotlightStep, act);
            var marks = new List<float>();
            var kicks = new List<float>();
            float clock = 0f;
            GameEvents.StepMarked += (who, spot, seconds) => marks.Add(clock);
            GameEvents.AttackActive += (who, id, at, facing) => { if (id == ElectroPopFlamingoBoss.SpotlightStep) kicks.Add(clock); };
            Begins(ElectroPopFlamingoBoss.SpotlightStep);
            for (; Diva.State == BossState.Attacking; clock += BossTestRig.Step) rig.Run(OneStep);
            Assert.AreEqual(count, kicks.Count);
            Assert.AreEqual(count, marks.Count);
            for (int i = 1; i < count; i++)
            {
                Assert.AreEqual(ElectroPopFlamingoBoss.StepLock, kicks[i] - marks[i], 0.045f);
                Assert.Greater(kicks[i] - kicks[i - 1], 0.6f, "time for another dodge");
            }
        }

        [TestCase(3, 3)]
        [TestCase(5, 4)]
        public void InTheLastActSheAddsAMarkedBeatToTheCopies(int act, int count)
        {
            OnlyLate(ElectroPopFlamingoBoss.Copycat, act);
            float clock = 0f, marked = -1f, last = -1f;
            int kicks = 0;
            GameEvents.StepMarked += (who, spot, seconds) => marked = clock;
            GameEvents.AttackActive += (who, id, at, facing) =>
            {
                if (marked < 0f) return;   // the number begins, nobody has kicked yet
                kicks++;
                Assert.AreEqual(ElectroPopFlamingoBoss.StepLock, clock - marked, 0.045f);
                if (last >= 0f) Assert.Greater(clock - last, 0.6f);
                last = clock;
            };
            Begins(ElectroPopFlamingoBoss.Copycat);
            for (; Diva.State == BossState.Attacking; clock += BossTestRig.Step) rig.Run(OneStep);
            Assert.AreEqual(count, kicks);
        }

        [TestCase(4, 1)]
        [TestCase(5, 2)]
        public void SheOnlyStepsIntoHerLightsWhereNoLightIsNear(int act, int most)
        {
            WideStage();
            OnlyLate(ElectroPopFlamingoBoss.Searchlights, act);
            int steps = 0, inAll = 0;
            GameEvents.StepMarked += (who, spot, seconds) => { steps++; inAll++; };
            for (int times = 0; times < 4; times++)
            {
                Begins(ElectroPopFlamingoBoss.Searchlights);
                steps = 0;
                while (Diva.State == BossState.Attacking)
                {
                    int before = steps;
                    Funky = Mathf.Clamp(Funky + (times % 2 == 0 ? 0.05f : -0.05f), Diva.MinX, Diva.MaxX);
                    rig.Run(OneStep);
                    if (steps == before) continue;
                    float half = Diva.beamWidth * 0.5f + BodyHalf;
                    foreach (BossHazard light in Live(BossHazardKind.Searchlight)) Assert.Greater(Mathf.Abs(light.Position.x - Funky), half);
                }
                Assert.LessOrEqual(steps, most);
                rig.RunUntil(() => Diva.State == BossState.Idle, 6f);
            }
            Assert.Greater(inAll, 0, "she does join in");
        }

        [Test]
        public void GreedIsAnsweredByAMarkedStep()
        {
            Assert.AreEqual(3, rig.Definition.patience);
            BossAttackDefinition answer = rig.Definition.FindAttack(rig.Definition.answerId);
            Assert.AreEqual(ElectroPopFlamingoBoss.SpotlightStep, answer.id);
            foreach (int act in new[] { 1, 3, 4, 5 }) CollectionAssert.Contains(answer.acts, act);
        }

        [Test]
        public void TheHighKickPassesOverSomebodyWhoStandsAndTheLowOnesCanBeJumped()
        {
            foreach (string id in new[] { ElectroPopFlamingoBoss.FlashDance, ElectroPopFlamingoBoss.SupernovaFinale })
            {
                List<BossHitWindow> w = rig.Definition.FindAttack(id).windows;
                Assert.Less(w[0].offset.y + w[0].size.y * 0.5f, 1.2f, id);
                Assert.Greater(w[1].offset.y - w[1].size.y * 0.5f, Height + 0.2f, id);
                Assert.Less(w[2].offset.y + w[2].size.y * 0.5f, 1.2f, id);
                Assert.Greater(w[2].start - w[1].start, (w[1].start - w[0].start) * 1.3f, "quick, quick, slow");
            }
        }

        [Test]
        public void EveryStarBurstIsAnnouncedAndLeavesRoomBetween()
        {
            WideStage();
            var bursts = new List<float>();
            Diva.hazards.Spawned += h =>
            {
                if (h.Spec.Kind == BossHazardKind.Star) Assert.IsTrue(h.Spec.Harmless, "a star that flies hurts nobody");
                if (h.Spec.Kind != BossHazardKind.StarBurst) return;
                Assert.GreaterOrEqual(h.Spec.ArmDelay, 0.9f);
                if (h.Position.y < 1.5f) bursts.Add(h.Position.x - Diva.Position.x);
            };
            Only(ElectroPopFlamingoBoss.GlitterBurst);
            Begins(ElectroPopFlamingoBoss.GlitterBurst);
            rig.Run(0.6f);
            float inner = bursts.Where(x => x > 0f).Min(), outer = Diva.starSpots.Max(s => s.x);
            Assert.Greater(outer - inner - Diva.burstSize.x, BodyHalf * 2f + 0.3f, "room between the stars on the floor");
        }

        [Test]
        public void GrownStarsComeHomeFirst()
        {
            WideStage();
            var bursts = new List<float>();
            Diva.hazards.Spawned += h =>
            {
                if (h.Spec.Kind != BossHazardKind.StarBurst) return;
                Assert.GreaterOrEqual(h.Spec.ArmDelay, 0.9f);
                bursts.Add(Mathf.Abs(h.Position.x - Diva.Position.x));
            };
            Only(ElectroPopFlamingoBoss.GlitterBurst, 2);
            Begins(ElectroPopFlamingoBoss.GlitterBurst);
            rig.Run(0.7f);
            Assert.IsEmpty(bursts);
            rig.Run(0.8f);
            Assert.IsNotEmpty(bursts);
            Assert.Less(bursts.Max(), 2.5f);
        }

        [Test]
        public void AStaggerPutsOutTheStars()
        {
            Only(ElectroPopFlamingoBoss.GlitterBurst, 2);
            Begins(ElectroPopFlamingoBoss.GlitterBurst);
            rig.Hit(1f, 9999f);
            int late = 0;
            Assert.IsTrue(rig.RunUntil(() => Diva.IsStaggered, 4f));
            Assert.AreEqual(0, Diva.hazards.ActiveCount);
            Diva.hazards.Spawned += h => late++;
            rig.Run(1.5f);
            Assert.AreEqual(0, late);
        }

        [Test]
        public void BetweenTheRaysThereIsRoomToStand()
        {
            Vector2 near = Diva.FloorSpan(1, Height), far = Diva.FloorSpan(2, Height);
            Assert.Greater(far.x - near.y, BodyHalf * 2f + 0.4f);
            Assert.Greater(Diva.fanAt.y + 0.5f * Mathf.Tan(Diva.rayAngles[3] * Mathf.Deg2Rad), Height, "the upper rays are for those in the air");
        }

        [Test]
        public void TheRaysBurnOneAfterAnother()
        {
            var burns = new List<float>();
            float clock = 0f;
            Diva.hazards.Spawned += h => { if (h.Spec.Kind == BossHazardKind.Ray) Assert.GreaterOrEqual(h.Spec.ArmDelay, 0.55f); };
            Diva.hazards.Launched += h => { if (h.Spec.Kind == BossHazardKind.Ray) burns.Add(clock); };
            Only(ElectroPopFlamingoBoss.PrismFan);
            for (; clock < 8f && burns.Count < 5; clock += BossTestRig.Step) rig.Run(OneStep);
            Assert.AreEqual(5, burns.Count);
            for (int i = 1; i < 5; i++) Assert.That(burns[i] - burns[i - 1], Is.InRange(0.1f, 0.18f));
        }

        [Test]
        public void TheSpinGoesToBothEdgesAtTwoHeights()
        {
            WideStage();
            var lines = new List<(Vector2 from, Vector2 to, float seconds)>();
            GameEvents.BossDashMarked += (who, a, b, seconds) => lines.Add((a, b, seconds));
            Only(ElectroPopFlamingoBoss.StarSpin);
            Begins(ElectroPopFlamingoBoss.StarSpin);
            Assert.IsTrue(rig.RunUntil(() => Diva.State != BossState.Attacking, 3.7f));
            Assert.AreEqual(2, lines.Count);
            Assert.AreNotEqual(lines[0].from.y, lines[1].from.y);
            foreach (var line in lines)
            {
                Assert.GreaterOrEqual(line.seconds, 0.38f);
                float low = line.from.y - Diva.spinSize.y * 0.5f, high = line.from.y + Diva.spinSize.y * 0.5f;
                Assert.IsTrue(high < 1.5f || low > Height + 0.3f, "jump it or stay down");
            }
            Assert.AreEqual(Mathf.Abs(lines[0].to.x), Mathf.Abs(lines[1].to.x), 0.1f);
            Assert.AreEqual(lines[1].to.x, Diva.Position.x, 0.1f);
        }

        /// <summary>The heart of the second act: every light can be reached, and none is where he already stands.</summary>
        [TestCase(true)]
        [TestCase(false)]
        public void EveryLightCanBeReached(bool dances)
        {
            ToTheFloor();
            float last = float.NaN;
            int lights = 0;
            GameEvents.SpotMoved += (at, seconds) =>
            {
                lights++;
                float way = Mathf.Max(0f, Mathf.Abs(at.x - Funky) - Diva.panelWidth * 0.5f);
                Assert.LessOrEqual(way, seconds * 7f - 0.4f, "in time at running speed");
                Assert.GreaterOrEqual(seconds, 1.04f);
                if (!float.IsNaN(last))
                {
                    Assert.AreNotEqual(last, at.x);
                    Assert.LessOrEqual(Mathf.Abs(last - at.x), 3f * Diva.panelWidth + 0.01f);
                }
                last = at.x;
                // Somebody clumsy: always at the far edge, and only every other time in the light.
                if (dances && lights % 2 == 0) Funky = at.x + Diva.panelWidth * 0.45f;
                else if (!dances && lights % 3 == 0) Funky = lights % 2 == 0 ? Diva.MinX : Diva.MaxX;
            };
            for (float t = 0f; t < 32f && Diva.Act == ElectroPopFlamingoBoss.FloorAct; t += BossTestRig.Step) rig.Run(OneStep);
            Assert.GreaterOrEqual(lights, 8);
            Assert.AreEqual(ElectroPopFlamingoBoss.PrismAct, Diva.Act);
        }

        [Test]
        public void TheFloorEndsByItselfWhenNobodyDances()
        {
            ToTheFloor();
            Funky = Diva.MinX;
            float clock = 0f;
            int misses = 0;
            GameEvents.SpotFlashed += (at, lit, hits) => { if (!lit) misses++; };
            for (; Diva.Act == ElectroPopFlamingoBoss.FloorAct && clock < 40f; clock += BossTestRig.Step)
            {
                if (Diva.HasSpot && Mathf.Abs(Diva.SpotX - Funky) < 2f) Funky = Diva.SpotX > 0f ? Diva.MinX : Diva.MaxX;
                rig.Run(OneStep);
            }
            Assert.That(clock, Is.InRange(26f, 30f));
            Assert.GreaterOrEqual(misses, 5);
            Assert.IsTrue(rig.RunUntil(() => Diva.State != BossState.PhaseTransition, 6f));
            Assert.IsFalse(Diva.IsStaggered, "nobody brought her down");
        }

        [Test]
        public void SixFlashesInTheLightBringHerDownDizzy()
        {
            ToTheFloor();
            var cheers = new List<int>();
            GameEvents.SpotFlashed += (at, lit, hits) => { if (lit) cheers.Add(hits); };
            Assert.IsFalse(Diva.CanBeReached);
            Assert.IsFalse(Diva.CanBeRemixed);
            Assert.AreEqual(HitOutcome.Guarded, rig.Hit(50f));
            float health = Diva.Health;
            Assert.IsTrue(rig.RunUntil(() =>
            {
                if (Diva.HasSpot) Funky = Diva.SpotX;
                return Diva.Act == ElectroPopFlamingoBoss.PrismAct;
            }, 27f));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, cheers);
            Assert.IsTrue(rig.RunUntil(() => Diva.IsStaggered, 6f));
            Assert.AreEqual(health, Diva.Health, "the dance itself costs her nothing");
            Assert.AreEqual(Diva.FloorY, Diva.Position.y, 0.05f);
        }

        [Test]
        public void ACutBreaksACopyAndBothOfThemMakeHerStumble()
        {
            int appeared = 0, broken = 0;
            GameEvents.CopyAppeared += (who, at) => appeared++;
            GameEvents.CopyBroken += (who, at) => broken++;
            Only(ElectroPopFlamingoBoss.Copycat);
            Begins(ElectroPopFlamingoBoss.Copycat);
            Assert.AreEqual(2, appeared);
            Assert.AreEqual(2, Diva.Copies.Select(c => c.Turn).Distinct().Count());
            var early = (IDamageable)Diva.Copies[0];
            early.ReceiveHit(new DamageInfo { Team = Team.Player, Amount = 1f });
            Assert.AreEqual(0, broken, "a cut meant for her does not break them while they step out");
            rig.Run(0.4f);
            foreach (PopHologram copy in Diva.Copies.ToList())
            {
                Assert.IsFalse(copy is IFoe);
                Assert.IsTrue(copy.GetComponent<Collider2D>().isTrigger, "blocks nobody");
                Assert.IsFalse(Diva.IsStaggered);
                Assert.AreEqual(HitOutcome.Ignored, ((IDamageable)copy).ReceiveHit(new DamageInfo { Team = Team.Player, Amount = 1f }));
                Assert.IsFalse(((IDamageable)copy).IsAlive);
            }
            Assert.AreEqual(2, broken);
            Assert.IsTrue(Diva.IsStaggered);
            Assert.AreEqual(Diva.stumbleSeconds, Diva.StateDuration, 1e-4f);
        }

        [Test]
        public void AllThreeKickOneAfterAnotherEachAnnounced()
        {
            float clock = 0f, marked = -1f;
            var kicks = new List<float>();
            GameEvents.StepMarked += (who, spot, seconds) => marked = clock;
            GameEvents.AttackActive += (who, id, at, facing) =>
            {
                if (marked < 0f) return;
                Assert.AreEqual(ElectroPopFlamingoBoss.StepLock, clock - marked, 0.045f);
                kicks.Add(clock);
            };
            Only(ElectroPopFlamingoBoss.Copycat);
            Begins(ElectroPopFlamingoBoss.Copycat);
            for (; Diva.State == BossState.Attacking; clock += BossTestRig.Step) rig.Run(OneStep);
            Assert.AreEqual(3, kicks.Count);
            Assert.IsTrue(Diva.Copies.All(c => !c.IsThere), "they are gone when the number is over");
        }

        [Test]
        public void HologramsVanishWithTheAct()
        {
            Only(ElectroPopFlamingoBoss.Copycat);
            Begins(ElectroPopFlamingoBoss.Copycat);
            rig.Run(0.5f);
            int broken = 0;
            GameEvents.CopyBroken += (who, at) => broken++;
            rig.Hit(99999f);
            Assert.AreEqual(BossState.PhaseTransition, Diva.State);
            Assert.IsTrue(Diva.Copies.All(c => !c.IsThere));
            Assert.AreEqual(0, broken);
        }

        [TestCase(0f)]
        [TestCase(-13.5f)]
        [TestCase(13.5f)]
        public void TheThreeStandApartAndTheNextOneIsLit(float place)
        {
            WideStage();
            Only(ElectroPopFlamingoBoss.Copycat);
            Assert.IsTrue(rig.RunUntil(() => Diva.State == BossState.Telegraph, 12f));
            Diva.transform.position = new Vector3(place, Diva.FloorY);
            Begins(ElectroPopFlamingoBoss.Copycat);
            float mine = Diva.transform.position.x;
            rig.Run(0.4f);
            float[] all = Diva.Copies.Select(c => c.Feet.x).Append(mine).OrderBy(x => x).ToArray();
            for (int i = 1; i < 3; i++) Assert.GreaterOrEqual(all[i] - all[i - 1], 3f);
            Assert.GreaterOrEqual(all[0], Diva.MinX);
            Assert.LessOrEqual(all[2], Diva.MaxX);
            foreach (PopHologram copy in Diva.Copies) Assert.AreEqual(copy.Turn == 1, copy.Count.IsNext);
            PopHologram first = Diva.Copies.OrderBy(c => c.Turn).First();
            if (first.Turn != 1) return;
            first.Break();
            Assert.AreEqual(Diva.Copies.Any(c => c.IsThere && c.Turn == 2), Diva.Copies.Any(c => c.IsThere && c.Count.IsNext), "the next one is lit at once");
        }

        [Test]
        public void ABrokenCopyDisappearsEvenIfTheActIsOver()
        {
            Only(ElectroPopFlamingoBoss.Copycat);
            Begins(ElectroPopFlamingoBoss.Copycat);
            rig.Run(0.5f);
            rig.Hit(99999f);
            Assert.AreEqual(BossState.PhaseTransition, Diva.State);
            foreach (PopHologram copy in Diva.Copies)
            {
                Assert.IsTrue(copy.gameObject.activeSelf, "it still breaks");
                for (int i = 0; i < 20; i++) copy.Fade(BossTestRig.Step);
                Assert.IsFalse(copy.gameObject.activeSelf);
            }
        }

        [Test]
        public void PoisonWaitsWhileSheIsOutOfThePicture()
        {
            WideStage();
            Only(ElectroPopFlamingoBoss.SupernovaFinale);
            Begins(ElectroPopFlamingoBoss.SupernovaFinale);
            Assert.IsTrue(rig.RunUntil(() => Diva.IsGone, 3f));
            float health = Diva.Health;
            Diva.Poison(500f, 0.2f);
            while (Diva.IsGone)
            {
                Assert.AreEqual(health, Diva.Health);
                rig.Run(OneStep);
            }
            rig.Run(0.8f);   // poison bites twice a second
            Assert.Less(Diva.Health, health, "it goes on when she is back");
        }

        [Test]
        public void TheMarkFillsWithLightWhenItStops()
        {
            WideStage();
            BossHazard mark = null;
            float locked = -1f, told = -1f, clock = 0f;
            Diva.hazards.Spawned += h => { if (h.Spec.Kind == BossHazardKind.NovaMark) mark = h; };
            Diva.hazards.Launched += h => { if (h == mark) locked = clock; };
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == ElectroPopFlamingoBoss.NovaLanding) told = clock; };
            Only(ElectroPopFlamingoBoss.SupernovaFinale);
            Begins(ElectroPopFlamingoBoss.SupernovaFinale);
            for (; Diva.State == BossState.Attacking; clock += BossTestRig.Step) rig.Run(OneStep);
            Assert.Greater(told, 0f);
            Assert.AreEqual(told, locked, 0.045f);
        }

        /// <summary>Somebody who walks along with a gap is never forced through the light.</summary>
        [Test]
        public void TheGapsBetweenTheSearchlightsNeverClose()
        {
            WideStage();
            Only(ElectroPopFlamingoBoss.Searchlights);
            Begins(ElectroPopFlamingoBoss.Searchlights);
            rig.Run(0.4f);
            Assert.AreEqual(6, Live(BossHazardKind.Searchlight).Count);
            var seen = new Queue<float[]>();
            while (Diva.State == BossState.Attacking)
            {
                float[] lines = Live(BossHazardKind.Searchlight).Where(h => h.Spec.Harmless).Select(h => h.Position.x).OrderBy(x => x).ToArray();
                float[] lights = Live(BossHazardKind.Searchlight).Where(h => !h.Spec.Harmless).Select(h => h.Position.x).OrderBy(x => x).ToArray();
                if (lights.Length == 3)
                {
                    float free = Diva.beamWidth * 0.5f + BodyHalf * 2f + 0.5f;
                    Assert.Greater(lights[0] - Diva.MinX, free);
                    Assert.Greater(Diva.MaxX - lights[2], free);
                    for (int i = 1; i < 3; i++) Assert.Greater(lights[i] - lights[i - 1], 2f * free);
                }
                seen.Enqueue(lines);
                if (seen.Count > 25 && lights.Length == 3)
                {
                    float[] promised = seen.Dequeue();
                    for (int i = 0; i < 3; i++) Assert.AreEqual(promised[i], lights[i], 0.25f, "where the outline was half a second ago");
                }
                rig.Run(OneStep);
            }
            Assert.IsEmpty(Live(BossHazardKind.Searchlight));
        }

        [Test]
        public void ThreeWavesRollToBothSides()
        {
            var waves = new List<float>();
            Diva.hazards.Spawned += h =>
            {
                if (h.Spec.Kind != BossHazardKind.Petals) return;
                Assert.Less(h.Spec.Size.y, 1.2f, "low enough to jump");
                waves.Add(Mathf.Sign(h.Spec.Velocity.x));
            };
            Only(ElectroPopFlamingoBoss.StarlightCascade);
            Begins(ElectroPopFlamingoBoss.StarlightCascade);
            rig.Run(2f);
            Assert.AreEqual(3, waves.Count(w => w > 0f));
            Assert.AreEqual(3, waves.Count(w => w < 0f));
        }

        [Test]
        public void SlowMotionNeverComesTwiceInARow()
        {
            var slowed = rig.Player.gameObject.AddComponent<SlowedPlayer>();
            int told = 0;
            GameEvents.FunkySlowed += (who, seconds) => told++;
            Diva.StartFight();
            rig.Run(0.1f);
            Assert.IsTrue(Diva.SlowFunky(1.6f));
            Assert.IsFalse(Diva.SlowFunky(1.6f));
            rig.Run(4.4f);
            Assert.IsFalse(Diva.SlowFunky(1.6f), "three seconds after it is over");
            rig.Run(0.4f);
            Assert.IsTrue(Diva.SlowFunky(1.6f));
            Assert.AreEqual(2, slowed.times);
            Assert.AreEqual(2, told);
        }

        [Test]
        public void TheNovaLeavesTimeToRunAndSheIsOutOfReachAboveThePicture()
        {
            WideStage();
            float promised = 0f, clock = 0f, told = -1f, slam = -1f;
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == ElectroPopFlamingoBoss.NovaLanding) { promised = seconds; told = clock; } };
            GameEvents.AttackActive += (who, id, at, facing) => { if (told >= 0f && slam < 0f && id == ElectroPopFlamingoBoss.SupernovaFinale) slam = clock; };
            Only(ElectroPopFlamingoBoss.SupernovaFinale);
            Begins(ElectroPopFlamingoBoss.SupernovaFinale);
            rig.RunUntil(() => Diva.IsGone, 3f);
            Assert.IsTrue(Diva.IsGone);
            Assert.IsFalse(Diva.CanBeReached);
            Assert.IsFalse(Diva.CanBeRemixed);
            Assert.Greater(Diva.Position.y, 11f);
            for (; Diva.State == BossState.Attacking; clock += BossTestRig.Step)
            {
                if (told >= 0f && slam < 0f && promised > 0f && Live(BossHazardKind.NovaRay).Count > 0)
                {
                    List<BossHazard> rays = Live(BossHazardKind.NovaRay).OrderBy(r => Mathf.Abs(r.Position.x - Diva.LandingX)).ToList();
                    for (int i = 1; i < rays.Count; i++) Assert.GreaterOrEqual(rays[i].SecondsToLaunch, rays[0].SecondsToLaunch, "outwards");
                    BossHitWindow w = rig.Definition.FindAttack(ElectroPopFlamingoBoss.SupernovaFinale).windows[3];
                    Assert.Less(w.size.x * 0.5f + BodyHalf, promised * 7f - 0.4f, "he can run out of it");
                }
                rig.Run(OneStep);
            }
            Assert.AreEqual(0.7f, promised, 0.03f);
            Assert.AreEqual(promised, slam - told, 0.045f);
            Assert.IsFalse(Diva.IsGone);
            Assert.AreEqual(Diva.FloorY, Diva.Position.y, 0.05f);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PosingIsSafeAndMovingIsNot(bool holds)
        {
            var taken = new List<bool>();
            float announced = -1f, clock = 0f;
            var cameras = new List<float>();
            GameEvents.PoseCalled += seconds => cameras.Add(seconds);
            GameEvents.PoseTaken += (who, still, seconds) =>
            {
                if (seconds > 0f) { announced = clock; Assert.GreaterOrEqual(seconds, 0.55f); return; }
                Assert.GreaterOrEqual(clock - announced, 0.54f);
                taken.Add(still);
            };
            Only(ElectroPopFlamingoBoss.Paparazzi, 4);
            Begins(ElectroPopFlamingoBoss.Paparazzi);
            Assert.IsTrue(Diva.IsPosing);
            for (; Diva.State == BossState.Attacking; clock += BossTestRig.Step)
            {
                if (!holds) Funky += 0.1f * (Mathf.Repeat(clock, 1f) < 0.5f ? 1f : -1f);
                rig.Run(OneStep);
            }
            CollectionAssert.AreEqual(new[] { holds, holds, holds }, taken);
            Assert.AreEqual(2, cameras.Count);
            Assert.AreEqual(0f, cameras.Last());
            Assert.IsFalse(Diva.IsPosing);
        }

        [Test]
        public void HerSpotlightGoesOutWhenSheIsStaggered()
        {
            var lights = new List<float>();
            GameEvents.BossSpotlit += (who, seconds) => lights.Add(seconds);
            Only(ElectroPopFlamingoBoss.SpotlightStep, 6);
            Assert.IsTrue(rig.RunUntil(() => Diva.IsSpotlit, 8f));
            rig.Hit(1f, 9999f);
            Assert.IsTrue(rig.RunUntil(() => Diva.IsStaggered, 3f));
            Assert.IsFalse(Diva.IsSpotlit);
            Assert.AreEqual(Diva.spotlitSeconds, lights.First());
            Assert.AreEqual(0f, lights.Last());
        }

        [Test]
        public void WithoutSixRivalsNoLightStaysOnHer()
        {
            Only(ElectroPopFlamingoBoss.SpotlightStep, 5);
            Assert.IsFalse(rig.RunUntil(() => Diva.IsSpotlit, 12f));
        }

        [Test]
        public void OneOfTheHologramPlatformsIsAlwaysThere()
        {
            var pair = rig.Make("Pair").AddComponent<HoloPlatforms>();
            pair.surfaces = new Collider2D[] { rig.Make("A").AddComponent<BoxCollider2D>(), rig.Make("B").AddComponent<BoxCollider2D>() };
            int gone = 0;
            GameEvents.HoloPlatform += (at, solid) => { if (!solid) gone++; };
            var blinked = new float[2];
            for (float t = 0f; t < 30f; t += BossTestRig.Step)
            {
                pair.Tick(BossTestRig.Step);
                Assert.IsTrue(pair.surfaces.Any(s => s.enabled));
                for (int i = 0; i < 2; i++)
                {
                    HoloPlatforms.Look look = pair.LookAt(i, pair.Clock);
                    Assert.AreEqual(look != HoloPlatforms.Look.Gone, pair.surfaces[i].enabled);
                    if (look == HoloPlatforms.Look.Blinking) blinked[i] += BossTestRig.Step;
                    else if (look == HoloPlatforms.Look.Solid) blinked[i] = 0f;
                    else Assert.GreaterOrEqual(blinked[i], 0.95f, "a second of warning");
                }
            }
            Assert.AreEqual(8, gone);
        }
    }
}

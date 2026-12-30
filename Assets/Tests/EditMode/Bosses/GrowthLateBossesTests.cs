using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>What Bass Peacock, MC Bamboo and Punk Rat learn when their rivals fall.</summary>
    public class GrowthLateBossesTests
    {
        private const float FunkyHeight = 1.5f, OneStep = BossTestRig.Step * 0.5f;
        private BossTestRig rig;
        private BossController Boss => rig.Fighter;
        private BassPeacockBoss Bird => (BassPeacockBoss)rig.Fighter;
        private McBambooBoss Panda => (McBambooBoss)rig.Fighter;
        private PunkRatBoss Rat => (PunkRatBoss)rig.Fighter;

        [TearDown]
        public void TearDown()
        {
            if (rig == null) return;
            BossDefinition own = Boss.definition;
            if (own != rig.Definition) Object.DestroyImmediate(own);
            rig.Dispose();
            rig = null;
        }

        private static System.Action<BossDefinition> Fill(string id) =>
            id == BossIds.BassPeacock ? BassPeacockContent.Fill : id == BossIds.McBamboo ? McBambooContent.Fill : id == BossIds.EmoOwl ? EmoOwlContent.Fill : id == BossIds.ElectroPopFlamingo ? ElectroPopFlamingoContent.Fill : (System.Action<BossDefinition>)PunkRatContent.Fill;

        private void Meet(string id, int rivals)
        {
            rig = new BossTestRig(7, Fill(id));
            Boss.Grow(rivals);
        }

        /// <summary>He knows only this attack, in these acts, and the fight begins.</summary>
        private void Only(string attack, params int[] acts)
        {
            Boss.definition.attacks.RemoveAll(a => a.id != attack);
            BossAttackDefinition a = Boss.definition.attacks.Single();
            a.acts = acts.Length > 0 ? acts.ToList() : new List<int> { 1 };
            a.minRange = 0f;
            a.maxRange = 99f;
            Boss.StartFight();
        }

        private List<BossHazard> Live(BossHazardKind kind) => Boss.hazards.All.Where(h => h.InUse && h.Spec.Kind == kind).ToList();
        private int Waiting(BossHazardKind kind) => Live(kind).Count(h => !h.Launched);
        private float Funky => rig.Player.transform.position.x;

        private void Unbalance()
        {
            rig.Hit(1f, 9999f);
            Assert.IsTrue(rig.RunUntil(() => Boss.IsStaggered, 4f));
            rig.Run(0.05f);
        }

        /// <summary>The act ends in the middle of it: everything is gone and nothing comes after it.</summary>
        private void EndTheAct()
        {
            rig.Hit(99999f);
            Assert.AreEqual(BossState.PhaseTransition, Boss.State);
            int late = 0;
            Boss.hazards.Spawned += h => late++;
            Assert.AreEqual(0, Boss.hazards.ActiveCount);
            rig.Run(1f);
            Assert.AreEqual(0, late);
        }

        // ---------------------------------------------------------------- all three

        [TestCase(BossIds.BassPeacock)]
        [TestCase(BossIds.McBamboo)]
        [TestCase(BossIds.PunkRat)]
        [TestCase(BossIds.EmoOwl)]
        [TestCase(BossIds.ElectroPopFlamingo)]
        public void OneRivalOnlyMakesHimTougher(string id)
        {
            Meet(id, 1);
            Assert.AreEqual(0, Boss.GrowthLevel);
            Assert.AreEqual(Mathf.Round(rig.Definition.maxHealth * 1.04f), Boss.Health);
            Boss.definition.maxHealth = rig.Definition.maxHealth;
            Assert.AreEqual(JsonUtility.ToJson(rig.Definition), JsonUtility.ToJson(Boss.definition));
        }

        [TestCase(BossIds.BassPeacock)]
        [TestCase(BossIds.McBamboo)]
        [TestCase(BossIds.PunkRat)]
        [TestCase(BossIds.EmoOwl)]
        [TestCase(BossIds.ElectroPopFlamingo)]
        public void GrowingLeavesTheSharedDefinitionAlone(string id)
        {
            Meet(id, 0);
            string before = JsonUtility.ToJson(rig.Definition);
            float health = rig.Definition.maxHealth;
            Boss.Grow(6);
            Assert.AreEqual(3, Boss.GrowthLevel);
            Assert.AreEqual(Mathf.Round(health * 1.24f), Boss.Health);
            Assert.AreEqual(before, JsonUtility.ToJson(rig.Definition));
        }

        [TestCase(BossIds.BassPeacock, BassPeacockBoss.PlumeHalo)]
        [TestCase(BossIds.McBamboo, McBambooBoss.DoubleTime)]
        [TestCase(BossIds.PunkRat, PunkRatBoss.SmokeOut)]
        [TestCase(BossIds.EmoOwl, EmoOwlBoss.NightTerror)]
        public void TheNewAbilityIsMetInTheOpeningDuelAndFinishes(string id, string ability)
        {
            Meet(id, 4);
            BossAttackDefinition a = Boss.definition.FindAttack(ability);
            Assert.IsNull(rig.Definition.FindAttack(ability));
            CollectionAssert.AreEqual(new[] { 1, 4, 5 }, a.acts, "never in his special acts");
            Assert.GreaterOrEqual(a.telegraph, 0.6f);
            Assert.GreaterOrEqual(a.cooldown, 8f);
            Boss.StartFight();
            // Someone who keeps his distance; right in his face MC Bamboo has better things to do than rap.
            Assert.IsTrue(rig.RunUntil(() =>
            {
                float middle = (Boss.MinX + Boss.MaxX) * 0.5f;
                if (Boss.State == BossState.Idle) rig.Player.transform.position = new Vector3(Boss.Position.x > middle ? Boss.MinX + 1f : Boss.MaxX - 1f, 0f);
                return Boss.CurrentAttackId == ability && Boss.State == BossState.Attacking;
            }, 90f), "met reliably");
            Assert.IsTrue(rig.RunUntil(() => Boss.CurrentAttackId != ability, 4f), "finishes");
            Assert.That(Boss.Position.x, Is.InRange(Boss.MinX, Boss.MaxX));
        }

        [TestCase(BossIds.BassPeacock, BassPeacockBoss.PlumeHalo)]
        [TestCase(BossIds.McBamboo, McBambooBoss.DoubleTime)]
        [TestCase(BossIds.PunkRat, PunkRatBoss.SmokeOut)]
        [TestCase(BossIds.EmoOwl, EmoOwlBoss.NightTerror)]
        public void ThreeRivalsAreNotEnoughForTheAbility(string id, string ability)
        {
            Meet(id, 3);
            Assert.AreEqual(1, Boss.GrowthLevel);
            Assert.IsNull(Boss.definition.FindAttack(ability));
            foreach (BossAttackDefinition a in Boss.definition.attacks) CollectionAssert.DoesNotContain(a.followUps, ability);
        }

        // ---------------------------------------------------------------- Bass Peacock

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(2, 2)]
        public void FreezeFrameCrossesBackFromTwoRivalsOn(int rivals, int dashes)
        {
            Meet(BossIds.BassPeacock, rivals);
            var ways = new List<Vector2>();
            GameEvents.BossDashMarked += (who, from, to, seconds) =>
            {
                ways.Add(new Vector2(from.x, to.x));
                Assert.GreaterOrEqual(seconds, 0.33f, "time to see the gleam");
            };
            Only(BassPeacockBoss.FreezeFrame);
            Assert.IsTrue(rig.RunUntil(() => Boss.State == BossState.Recovering, 10f));
            Assert.AreEqual(dashes, ways.Count);
            Assert.AreEqual(ways.Last().y, Boss.Position.x, 0.1f);
            if (dashes < 2) return;
            Assert.AreEqual(ways[0].y, ways[1].x, 0.1f, "from where he stopped");
            Assert.Less((ways[0].y - ways[0].x) * (ways[1].y - ways[1].x), 0f, "the other way");
        }

        [Test]
        public void AmongTheMirrorsHeDashesOnlyOnce()
        {
            Meet(BossIds.BassPeacock, 2);
            int marked = 0;
            Only(BassPeacockBoss.FreezeFrame, 1, BassPeacockBoss.MirrorAct);
            rig.Hit(99999f);
            Assert.IsTrue(rig.RunUntil(() => Boss.Act == BassPeacockBoss.MirrorAct && Boss.State == BossState.Attacking, 15f));
            GameEvents.BossDashMarked += (who, from, to, seconds) => marked++;
            Assert.IsTrue(rig.RunUntil(() => Boss.State == BossState.Recovering, 5f));
            Assert.AreEqual(1, marked);
        }

        [Test]
        public void SevenFeathersHangAndLeaveOneByOneAimedAtFunky()
        {
            Meet(BossIds.BassPeacock, 4);
            Only(BassPeacockBoss.PlumeHalo);
            var left = new List<float>();
            float now = 0f;
            Boss.hazards.Launched += h =>
            {
                left.Add(now);
                Vector2 way = (Vector2)rig.Player.transform.position + new Vector2(0f, 0.8f) - h.Position;
                Assert.Greater(Vector2.Dot(way.normalized, h.Spec.Velocity.normalized), 0.99f);
            };
            Assert.IsTrue(rig.RunUntil(() => Waiting(BossHazardKind.Feather) == 7, 4f));
            Assert.AreEqual(BossState.Telegraph, Boss.State, "they hang there before anything happens");
            for (; now < 5f && Boss.State != BossState.Recovering; now += BossTestRig.Step)
            {
                rig.Player.transform.position = new Vector3(-3f + 3f * Mathf.Sin(now), 0f);
                rig.Run(OneStep);
            }
            Assert.AreEqual(7, left.Count);
            Assert.GreaterOrEqual(left[0], 1f, "time to see them");
            for (int i = 1; i < left.Count; i++) Assert.GreaterOrEqual(left[i] - left[i - 1], 0.25f);
            Assert.AreEqual(0, Waiting(BossHazardKind.Feather));
        }

        [Test]
        public void NoFeatherStaysBehind()
        {
            Meet(BossIds.BassPeacock, 4);
            Only(BassPeacockBoss.PlumeHalo);
            Assert.IsTrue(rig.RunUntil(() => Boss.State == BossState.Attacking, 5f));
            Unbalance();
            Assert.AreEqual(0, Waiting(BossHazardKind.Feather));
            Assert.IsTrue(rig.RunUntil(() => Waiting(BossHazardKind.Feather) > 0, 20f));
            EndTheAct();
        }

        [Test]
        public void HisShowtimeGrowsUntilABlowLands()
        {
            Meet(BossIds.BassPeacock, 6);
            Only(BassPeacockBoss.PlumeHalo);
            Assert.IsTrue(rig.RunUntil(() => Waiting(BossHazardKind.Feather) == 7, 4f));
            Assert.Less(Live(BossHazardKind.Feather)[0].Spec.Hit.Amount, Bird.haloDamage * 1.09f);
            Assert.IsTrue(rig.RunUntil(() => Bird.Showtime == 5, 6f));
            Assert.IsTrue(rig.RunUntil(() => Waiting(BossHazardKind.Feather) == 7, 20f));
            Assert.AreEqual(Bird.haloDamage * 1.2f, Live(BossHazardKind.Feather).First(h => !h.Launched).Spec.Hit.Amount, 0.01f, "a fifth at most");
            rig.Hit(1f);
            Assert.AreEqual(0, Bird.Showtime);
        }

        [Test]
        public void BelowSixRivalsHeHasNoShowtime()
        {
            Meet(BossIds.BassPeacock, 5);
            Boss.StartFight();
            rig.Run(4f);
            Assert.AreEqual(0, Bird.Showtime);
        }

        // ---------------------------------------------------------------- MC Bamboo

        [TestCase(0, 2)]
        [TestCase(1, 2)]
        [TestCase(2, 4)]
        public void RecordsRollASecondTimeFromTwoRivalsOn(int rivals, int records)
        {
            Meet(BossIds.McBamboo, rivals);
            var seen = new List<BossHazardSpec>();
            Boss.hazards.Spawned += h => { if (h.Spec.Kind == BossHazardKind.Vinyl) seen.Add(h.Spec); };
            Only(McBambooBoss.Scratch);
            Assert.IsTrue(rig.RunUntil(() => seen.Count > 0, 5f));
            rig.Run(7f);
            Assert.AreEqual(records, seen.Count);
            for (int i = 2; i < seen.Count; i++)
            {
                Assert.GreaterOrEqual(seen[i].ArmDelay, 0.4f, "it stands still first");
                Assert.Greater(seen[i].Velocity.x * seen[0].Velocity.x, 0f, "out again");
                Assert.That(seen[i].Position.x, Is.InRange(Boss.MinX - 1.01f, Boss.MaxX + 1.01f));
            }
            Assert.AreEqual(0, Live(BossHazardKind.Vinyl).Count);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NoRecordRollsAgainAfterAStaggerOrAnAct(bool stagger)
        {
            Meet(BossIds.McBamboo, 2);
            int seen = 0;
            Boss.hazards.Spawned += h => { if (h.Spec.Kind == BossHazardKind.Vinyl) seen++; };
            Only(McBambooBoss.Scratch);
            Assert.IsTrue(rig.RunUntil(() => seen == 3, 8f));
            if (!stagger) { EndTheAct(); return; }
            Unbalance();
            Assert.AreEqual(0, Waiting(BossHazardKind.Vinyl));
            int now = seen;
            rig.Run(2f);
            Assert.AreEqual(now, seen);
        }

        [Test]
        public void DoubleTimeIsFiveWordsLowAndHighAndAllCanBeAnswered()
        {
            Meet(BossIds.McBamboo, 4);
            Only(McBambooBoss.DoubleTime);
            var heights = new List<float>();
            var at = new List<float>();
            float now = 0f;
            int back = 0;
            GameEvents.WordReturned += (who, where, facing) => back++;
            Boss.hazards.Spawned += h =>
            {
                if (h.Spec.Kind != BossHazardKind.Word) return;
                heights.Add(h.Position.y - Boss.FloorY);
                at.Add(now);
            };
            for (; now < 6f; now += BossTestRig.Step)
            {
                foreach (BossHazard word in Live(BossHazardKind.Word))
                    if (word.CanReturn) ((IDamageable)word).ReceiveHit(new DamageInfo { Team = Team.Player, Amount = 5f, StaggerTimes = 1f, AttackId = "test" });
                rig.Run(OneStep);
            }
            Assert.AreEqual(5, heights.Count);
            Assert.AreEqual(5, back);
            float half = Panda.wordSize.y * 0.5f;
            for (int i = 0; i < heights.Count; i++)
            {
                if (i % 2 == 0) Assert.Less(heights[i] + half, FunkyHeight + 0.1f, "low enough to jump");
                else Assert.Greater(heights[i] - half, FunkyHeight + 0.2f, "over his head when he stays down");
                if (i > 0) Assert.GreaterOrEqual(at[i] - at[i - 1], 0.36f, "time to come down in between");
            }
        }

        [TestCase(5, 1f)]
        [TestCase(6, 1.4f)]
        public void HisBlowsShakeFunkyMoreAtSix(int rivals, float times)
        {
            Meet(BossIds.McBamboo, rivals);
            Only(McBambooBoss.SpitBars);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Word).Count > 0, 5f));
            DamageInfo hit = Live(BossHazardKind.Word)[0].Spec.Hit;
            Assert.AreEqual(BossBlows.Stagger(BossIds.McBamboo, Panda.wordDamage, false) * times, hit.Stagger, 0.01f);
            Assert.AreEqual(Panda.wordDamage, hit.Amount, 0.01f, "only his balance");
        }

        /// <summary>Needs BossHazard.ReceiveHit to look at Thrown.</summary>
        [Test]
        public void AThrownThingCannotAnswerAWord()
        {
            Meet(BossIds.McBamboo, 0);
            Only(McBambooBoss.SpitBars);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Word).Count > 0, 5f));
            BossHazard word = Live(BossHazardKind.Word)[0];
            Assert.AreEqual(HitOutcome.Ignored, ((IDamageable)word).ReceiveHit(new DamageInfo { Team = Team.Player, Amount = 7f, Thrown = true, AttackId = "test" }));
            Assert.IsFalse(word.Returned);
        }

        // ---------------------------------------------------------------- Punk Rat

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(2, true)]
        public void CrackersRollTowardsFunkyFromTwoRivalsOn(int rivals, bool roll)
        {
            Meet(BossIds.PunkRat, rivals);
            var thrown = new List<float>();
            var blasts = new List<BossHazardSpec>();
            Boss.hazards.Spawned += h =>
            {
                if (h.Spec.Kind == BossHazardKind.Cracker && thrown.Count < 3) thrown.Add(h.Position.x);
                if (h.Spec.Kind == BossHazardKind.Blast) blasts.Add(h.Spec);
            };
            Only(PunkRatBoss.CherryBomb);
            Assert.IsTrue(rig.RunUntil(() => blasts.Count == 3, 6f));
            List<float> from = thrown.OrderBy(x => x).ToList();
            blasts = blasts.OrderBy(b => b.Position.x).ToList();
            for (int i = 0; i < 3; i++)
            {
                float before = Mathf.Abs(from[i] - Funky), after = Mathf.Abs(blasts[i].Position.x - Funky);
                if (!roll) Assert.AreEqual(from[i], blasts[i].Position.x, 0.01f);
                else if (before > 0.5f) Assert.Less(after, before - 1f);
                else Assert.LessOrEqual(after, before + 0.01f);
                Assert.GreaterOrEqual(blasts[i].ArmDelay, 0.7f, "the ring shows where, in time");
            }
            // From the very middle he can still run out of all three.
            float reach = blasts.Max(b => Mathf.Abs(b.Position.x - Funky)) + Rat.bombSize.x * 0.5f + 0.35f;
            Assert.Greater((Rat.bombFlight + Rat.bombFuse) * 7f, reach);
            rig.Run(2f);
            Assert.AreEqual(3, blasts.Count);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NoCrackerGoesOffAfterAStaggerOrAnAct(bool stagger)
        {
            Meet(BossIds.PunkRat, 2);
            Only(PunkRatBoss.CherryBomb);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Cracker).Count > 0, 6f));
            if (!stagger) { EndTheAct(); return; }
            int bangs = 0;
            Unbalance();
            Boss.hazards.Launched += h => { if (h.Spec.Kind == BossHazardKind.Blast) bangs++; };
            Assert.AreEqual(0, Waiting(BossHazardKind.Blast) + Waiting(BossHazardKind.Cracker));
            rig.Run(1.5f);
            Assert.AreEqual(0, bangs);
        }

        [TestCase(-3f)]
        [TestCase(-9.5f)]
        public void TwoTrailsLeaveTheSmokeAndHeLeapsOutOfOne(float funky)
        {
            Meet(BossIds.PunkRat, 4);
            rig.Player.transform.position = new Vector3(funky, 0f);
            Only(PunkRatBoss.SmokeOut);
            float warned = 0f;
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == PunkRatBoss.DiveLanding) warned = seconds; };
            Assert.IsTrue(rig.RunUntil(() => Boss.State == BossState.Attacking, 4f));
            Assert.IsTrue(Rat.IsHidden);
            List<BossHazard> trails = Live(BossHazardKind.Cracker).Where(h => h.Spec.Velocity.x != 0f).ToList();
            Assert.AreEqual(2, trails.Count);
            Assert.IsTrue(trails.All(t => t.Spec.Harmless));
            List<float> ends = trails.Select(t => t.Spec.Position.x + t.Spec.Velocity.x * PunkRatBoss.SmokeSeconds).ToList();
            Assert.Greater(Mathf.Abs(ends[0] - ends[1]), 2f);
            foreach (float end in ends)
            {
                Assert.Greater(Mathf.Abs(end - funky), 1.5f, "never right under his feet");
                Assert.That(end, Is.InRange(Boss.MinX - 0.01f, Boss.MaxX + 0.01f));
            }
            Assert.IsTrue(rig.RunUntil(() => warned > 0f, 2f));
            Assert.IsFalse(Rat.IsHidden);
            Assert.GreaterOrEqual(warned, 0.45f);
            Assert.Less(ends.Min(e => Mathf.Abs(e - Boss.Position.x)), 0.6f, "out of one of the trails");
            rig.Player.transform.position += new Vector3(4f, 0f);
            Assert.IsTrue(rig.RunUntil(() => Boss.State == BossState.Recovering, 2f));
            Assert.AreEqual(Mathf.Clamp(funky, Boss.MinX, Boss.MaxX), Boss.Position.x, 0.1f, "where the warning said");
            Assert.AreEqual(0f, Boss.Position.y - Boss.FloorY, 0.01f);
            Assert.AreEqual(0, Boss.hazards.ActiveCount);
        }

        [Test]
        public void AnActThatEndsInTheSmokeBringsHimBack()
        {
            Meet(BossIds.PunkRat, 4);
            Only(PunkRatBoss.SmokeOut);
            Assert.IsTrue(rig.RunUntil(() => Boss.State == BossState.Attacking && Rat.IsHidden, 4f));
            EndTheAct();
            Assert.IsFalse(Rat.IsHidden);
        }

        [TestCase(5, 0.5f, 1f)]
        [TestCase(6, 0f, 1f)]
        [TestCase(6, 0.5f, 1.125f)]
        [TestCase(6, 0.999f, 1.25f)]
        public void TheUnderdogHitsHarderTheWorseHeIsOff(int rivals, float lost, float times)
        {
            Meet(BossIds.PunkRat, rivals);
            Boss.definition.actThresholds = new List<float> { 0f, 0f, 0f, 0f };
            Only(PunkRatBoss.CherryBomb);
            if (lost > 0f) rig.Hit(Boss.definition.maxHealth * lost);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Blast).Count > 0, 6f));
            float hurts = Live(BossHazardKind.Blast)[0].Spec.Hit.Amount;
            Assert.AreEqual(Rat.bombDamage * times, hurts, 0.02f);
            Assert.LessOrEqual(hurts, Rat.bombDamage * 1.25f + 0.001f);
        }

        [Test]
        public void AThrownThingDoesNotCatchHimInHisBin()
        {
            Meet(BossIds.PunkRat, 0);
            Boss.StartFight();
            rig.Hit(99999f);
            Assert.IsTrue(rig.RunUntil(() => Boss.Act == PunkRatBoss.BinsAct && Boss.State == BossState.Attacking, 10f));
            Assert.IsTrue(rig.RunUntil(() => !Rat.IsHidden, 6f));
            var knife = new DamageInfo { AttackId = OffHands.Kunai, Team = Team.Player, Amount = 7f, Thrown = true };
            float health = Boss.Health;
            Assert.AreEqual(HitOutcome.Guarded, Boss.ReceiveHit(knife));
            Assert.AreEqual(0, Rat.Catches);
            Assert.AreEqual(health, Boss.Health);
            rig.Hit(1f);
            Assert.AreEqual(1, Rat.Catches);
        }
    }
}

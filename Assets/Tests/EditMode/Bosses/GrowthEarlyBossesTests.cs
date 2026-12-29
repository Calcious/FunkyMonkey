using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>What Metal Goat, Synth Hawk and Kurt Crowbain learn while their rivals fall.</summary>
    public class GrowthEarlyBossesTests
    {
        private const float StandingHeight = 1.5f, JumpHeight = 3f;
        private static readonly string[] Bosses = { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain };

        private BossTestRig rig;
        private BossDefinition Own => rig.Fighter.definition;

        [TearDown]
        public void TearDown()
        {
            if (rig == null) return;
            BossDefinition own = rig.Fighter != null ? Own : null, shared = rig.Definition;
            rig.Dispose();
            if (own != null && own != shared) UnityEngine.Object.DestroyImmediate(own);
            rig = null;
        }

        private static Action<BossDefinition> Fill(string boss) =>
            boss == BossIds.MetalGoat ? MetalGoatContent.Fill : boss == BossIds.SynthHawk ? SynthHawkContent.Fill : (Action<BossDefinition>)KurtCrowbainContent.Fill;

        private static string Ability(string boss) =>
            boss == BossIds.MetalGoat ? MetalGoatBoss.WallOfDeath : boss == BossIds.SynthHawk ? SynthHawkBoss.Hologram : KurtCrowbainBoss.Static;

        private void Meet(string boss, int rivals)
        {
            TearDown();
            rig = new BossTestRig(7, Fill(boss));
            rig.Fighter.Grow(rivals);
        }

        /// <summary>He knows nothing but this, uses it in act 1 from any distance, and the fight begins.</summary>
        private void Only(string attack)
        {
            Own.attacks.RemoveAll(a => a.id != attack);
            BossAttackDefinition a = Own.attacks.Single();
            a.acts = new List<int> { 1 };
            a.minRange = 0f;
            a.maxRange = 99f;
            rig.Fighter.StartFight();
        }

        private void Until(BossState state, float limit = 10f) => Assert.IsTrue(rig.RunUntil(() => rig.Fighter.State == state, limit), state.ToString());

        private List<BossHazard> Left(string blow) =>
            rig.Fighter.hazards.All.Where(h => h.InUse && h.Spec.Hit.AttackId.StartsWith(blow, StringComparison.Ordinal)).ToList();

        // ------------------------------------------------------------ for all three

        [Test]
        public void WithFewRivalsHeFightsAsAlways([ValueSource(nameof(Bosses))] string boss, [Values(0, 1)] int rivals)
        {
            Meet(boss, rivals);
            Assert.AreEqual(0, rig.Fighter.GrowthLevel);
            Assert.AreEqual(rig.Definition.attacks.Count, Own.attacks.Count);
            for (int i = 0; i < Own.attacks.Count; i++) Assert.AreEqual(JsonUtility.ToJson(rig.Definition.attacks[i]), JsonUtility.ToJson(Own.attacks[i]));
        }

        [Test]
        public void HealthRisesWithEveryRival([ValueSource(nameof(Bosses))] string boss, [Values(1, 2, 4, 6)] int rivals)
        {
            Meet(boss, rivals);
            Assert.AreEqual(rig.Definition.maxHealth * (1f + 0.04f * rivals), rig.Fighter.Health, 0.51f);
            Assert.AreEqual(rig.Fighter.Health, Own.maxHealth);
        }

        [Test]
        public void TheAbilityComesWithTheFourthRivalAndStaysOutOfTheShows([ValueSource(nameof(Bosses))] string boss)
        {
            Meet(boss, 3);
            Assert.IsNull(Own.FindAttack(Ability(boss)));
            Meet(boss, 4);
            Assert.IsNull(rig.Definition.FindAttack(Ability(boss)), "the shared definition stays as it is");
            BossAttackDefinition ability = Own.FindAttack(Ability(boss));
            Assert.IsNotNull(ability);
            Assert.GreaterOrEqual(ability.telegraph, 0.6f);
            Assert.GreaterOrEqual(ability.recovery, 0.8f);
            Assert.IsTrue(ability.AllowedIn(1) && ability.AllowedIn(4) && ability.AllowedIn(5));
            Assert.IsFalse(ability.AllowedIn(2));
            if (boss != BossIds.KurtCrowbain) Assert.IsFalse(ability.AllowedIn(3), "the stampede and the lift");
            foreach (BossAttackDefinition a in Own.attacks)
                foreach (string next in a.followUps) Assert.IsNotNull(Own.FindAttack(next), next);
        }

        [Test]
        public void TheAbilityIsMetButNotAllTheTimeAndEnds([ValueSource(nameof(Bosses))] string boss)
        {
            Meet(boss, 4);
            string ability = Ability(boss);
            int met = 0, ended = 0;
            bool busy = false;
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == ability) met++; };
            rig.Fighter.StateChanged += s =>
            {
                if (s == BossState.Attacking && rig.Fighter.CurrentAttackId == ability) busy = true;
                else if (s == BossState.Recovering && busy) { busy = false; ended++; }
            };
            rig.Fighter.StartFight();
            rig.Run(120f);
            Assert.That(met, Is.InRange(2, Mathf.CeilToInt(120f / Own.FindAttack(ability).cooldown)));
            Assert.That(ended, Is.InRange(met - 1, met));
        }

        [Test]
        public void NothingOfTheAbilityIsLeftAfterAStagger([ValueSource(nameof(Bosses))] string boss)
        {
            Meet(boss, 4);
            Only(Ability(boss));
            Until(BossState.Telegraph);
            rig.Hit(1f, 999f);
            Until(BossState.Attacking);
            Assert.IsTrue(rig.RunUntil(() => Left(Ability(boss)).Count > 0, 1f));
            Until(BossState.Staggered);
            rig.Run(0.05f);
            Assert.AreEqual(0, Left(Ability(boss)).Count);
        }

        [Test]
        public void NothingOfTheAbilityIsLeftAfterAnAct([ValueSource(nameof(Bosses))] string boss)
        {
            Meet(boss, 4);
            Only(Ability(boss));
            Until(BossState.Attacking);
            Assert.IsTrue(rig.RunUntil(() => Left(Ability(boss)).Count > 0, 1f));
            rig.Hit(5000f);
            Assert.AreEqual(2, rig.Fighter.Act);
            for (int i = 0; i < 50; i++)
            {
                Assert.AreEqual(0, rig.Fighter.hazards.ActiveCount);
                rig.Run(BossTestRig.Step * 0.5f);
            }
        }

        // ------------------------------------------------------------ Metal Goat

        private List<string> HammerWaves(int rivals)
        {
            Meet(BossIds.MetalGoat, rivals);
            rig.Player.transform.position = Vector3.zero;
            var waves = new List<string>();
            rig.Fighter.hazards.Spawned += h => waves.Add(h.Spec.Hit.AttackId);
            Only(MetalGoatBoss.ForgeHammer);
            Until(BossState.Attacking);
            return waves;
        }

        [Test]
        public void TheGroundAnswersTheHammer([Values(1, 2)] int rivals)
        {
            List<string> waves = HammerWaves(rivals);
            rig.Run(0.45f);
            Assert.AreEqual(2, waves.Count, "first only his own");
            rig.Run(0.25f);
            Assert.AreEqual(rivals == 2 ? 4 : 2, waves.Count);
            if (rivals < 2) return;
            List<BossHazard> answer = Left(MetalGoatBoss.HammerAnswer);
            Assert.AreEqual(2, answer.Count);
            Assert.Less(answer[0].Spec.Velocity.x * answer[1].Spec.Velocity.x, 0f);
            Assert.GreaterOrEqual(answer[0].Spec.ArmDelay, 0.3f, "seen before it hurts");
        }

        [Test]
        public void TheGroundStaysQuietOnceHeIsStaggered()
        {
            Meet(BossIds.MetalGoat, 2);
            rig.Player.transform.position = Vector3.zero;
            var waves = new List<string>();
            rig.Fighter.hazards.Spawned += h => waves.Add(h.Spec.Hit.AttackId);
            Only(MetalGoatBoss.ForgeHammer);
            Until(BossState.Telegraph);
            rig.Hit(1f, 999f);
            Until(BossState.Staggered);
            rig.Run(1f);
            CollectionAssert.DoesNotContain(waves, MetalGoatBoss.HammerAnswer);
        }

        [Test]
        public void TheGroundStaysQuietOnceTheActIsOver()
        {
            List<string> waves = HammerWaves(2);
            rig.Run(0.1f);
            rig.Hit(5000f);
            rig.Run(1f);
            CollectionAssert.DoesNotContain(waves, MetalGoatBoss.HammerAnswer);
            Assert.AreEqual(0, rig.Fighter.hazards.ActiveCount);
        }

        [Test]
        public void TheWallsStandAtBothEndsAndRunAtEachOther()
        {
            Meet(BossIds.MetalGoat, 4);
            Only(MetalGoatBoss.WallOfDeath);
            Until(BossState.Telegraph);
            List<BossHazard> walls = Left(MetalGoatBoss.WallOfDeath).OrderBy(h => h.Position.x).ToList();
            Assert.AreEqual(2, walls.Count);
            Assert.Less(walls[0].Position.x, rig.Boss.MinX);
            Assert.Greater(walls[1].Position.x, rig.Boss.MaxX);
            Assert.Greater(walls[0].Spec.Velocity.x, 0f);
            Assert.Less(walls[1].Spec.Velocity.x, 0f);
            foreach (BossHazard wall in walls)
            {
                Assert.GreaterOrEqual(wall.Spec.ArmDelay, 1f);
                Assert.Less(wall.Position.y + wall.Spec.Size.y * 0.5f, JumpHeight * 0.5f, "easy to jump");
            }
            float left = walls[0].Position.x;
            Until(BossState.Attacking);
            Assert.AreEqual(left, walls[0].Position.x, 0.4f, "it waits for his horns");
            rig.Run(0.5f);
            Assert.Greater(walls[0].Position.x, left + 3f);
            Assert.IsTrue(rig.RunUntil(() => Left(MetalGoatBoss.WallOfDeath).Count == 0, 5f));
        }

        [Test]
        public void HisHideIsThickUnlessHeIsStaggered()
        {
            Meet(BossIds.MetalGoat, 6);
            int signs = 0;
            GameEvents.BossAbsorbed += (who, at) => signs++;
            rig.Fighter.StartFight();
            float before = rig.Fighter.Health;
            rig.Hit(40f);
            rig.Hit(40f);
            Assert.AreEqual(before - 68f, rig.Fighter.Health, 0.01f);
            Assert.AreEqual(1, signs, "seen, but not at every blow");
            rig.Hit(0f, 999f);
            Assert.IsTrue(rig.Fighter.IsStaggered);
            before = rig.Fighter.Health;
            rig.Hit(40f);
            Assert.AreEqual(before - 40f, rig.Fighter.Health, 0.01f);
        }

        [Test]
        public void WithoutThePassiveHisHideIsAsAlways()
        {
            Meet(BossIds.MetalGoat, 5);
            rig.Fighter.StartFight();
            float before = rig.Fighter.Health;
            rig.Hit(40f);
            Assert.AreEqual(before - 40f, rig.Fighter.Health, 0.01f);
        }

        // ------------------------------------------------------------ Synth Hawk

        [Test]
        public void HeComesBackAlongTheLine([Values(1, 2)] int rivals)
        {
            Meet(BossIds.SynthHawk, rivals);
            var marks = new List<Vector2>();
            float warned = 0f;
            GameEvents.BossDashMarked += (who, from, to, seconds) => { marks.Add(from); marks.Add(to); warned = seconds; };
            Only(SynthHawkBoss.LaserDraw);
            Until(BossState.Attacking);
            float start = rig.Fighter.Position.x;
            Until(BossState.Recovering);
            if (rivals < 2)
            {
                Assert.AreEqual(0, marks.Count);
                Assert.Greater(Mathf.Abs(start - rig.Fighter.Position.x), 5f);
                return;
            }
            Assert.AreEqual(2, marks.Count);
            Assert.Greater(Mathf.Abs(marks[0].x - marks[1].x), 5f);
            Assert.AreEqual(start, marks[1].x, 0.01f);
            Assert.AreEqual(start, rig.Fighter.Position.x, 0.05f);
            Assert.GreaterOrEqual(warned, 0.45f);
        }

        [Test]
        public void HologramLeavesLightWhereHeWasAndEndsBesideFunky([Values(-9.5f, 0f, 9.5f)] float funky)
        {
            Meet(BossIds.SynthHawk, 4);
            rig.Player.transform.position = new Vector3(funky, 0f);
            var from = new List<float>();
            var columns = new List<BossHazardSpec>();
            GameEvents.BossBlinked += (who, a, b) =>
            {
                from.Add(a.x);
                Assert.Greater(Mathf.Abs(a.x - b.x), 0.3f, "never the same spot");
                Assert.That(b.x, Is.InRange(rig.Arena.minX, rig.Arena.maxX));
            };
            rig.Fighter.hazards.Spawned += h => columns.Add(h.Spec);
            Only(SynthHawkBoss.Hologram);
            Until(BossState.Attacking);
            Until(BossState.Recovering);
            Assert.AreEqual(3, from.Count);
            Assert.AreEqual(3, columns.Count);
            for (int i = 0; i < 3; i++)
            {
                Assert.AreEqual(BossHazardKind.Column, columns[i].Kind);
                Assert.AreEqual(from[i], columns[i].Position.x, 0.01f);
                Assert.GreaterOrEqual(columns[i].ArmDelay, 0.6f);
            }
            SynthHawkBoss hawk = (SynthHawkBoss)rig.Fighter;
            Assert.AreEqual(hawk.blinkReach, Mathf.Abs(hawk.Position.x - funky), 0.05f);
            Assert.Greater(Mathf.Abs(columns[2].Position.x - hawk.Position.x), 1f, "the light does not guard him");
        }

        [Test]
        public void EveryAttackOfAChainIsWoundUpFaster([Values(5, 6)] int rivals)
        {
            Meet(BossIds.SynthHawk, rivals);
            Own.attacks.RemoveAll(a => a.id != SynthHawkBoss.NeonCross && a.id != SynthHawkBoss.LaserDraw);
            BossAttackDefinition cross = Own.FindAttack(SynthHawkBoss.NeonCross), laser = Own.FindAttack(SynthHawkBoss.LaserDraw);
            cross.followUps = new List<string> { laser.id };
            laser.followUps = new List<string> { cross.id };
            foreach (BossAttackDefinition a in Own.attacks) { a.minRange = 0f; a.maxRange = 99f; }
            Own.actTuning[0].comboChance = 1f;
            Own.actTuning[0].chain = 5;
            var shares = new List<float>();
            GameEvents.BossTelegraph += (who, id, seconds) =>
            {
                shares.Add(seconds / Own.FindAttack(id).telegraph);
                Assert.GreaterOrEqual(seconds, Own.minTelegraphSeconds);
            };
            rig.Fighter.StartFight();
            Assert.IsTrue(rig.RunUntil(() => shares.Count >= 6, 30f));
            float[] expected = rivals >= 6 ? new[] { 1f, 0.9f, 0.8f, 0.7f, 0.7f, 1f } : new[] { 1f, 1f, 1f, 1f, 1f, 1f };
            for (int i = 0; i < expected.Length; i++) Assert.AreEqual(expected[i], shares[i], 0.01f, "attack " + (i + 1));
        }

        // ------------------------------------------------------------ Kurt Crowbain

        [Test]
        public void AFourthWaveComesHighAfterAPause([Values(1, 2)] int rivals)
        {
            Meet(BossIds.KurtCrowbain, rivals);
            var order = new List<BossHazardKind>();
            var at = new List<float>();
            float last = 0f;
            rig.Fighter.hazards.Launched += h => { order.Add(h.Spec.Kind); at.Add(rig.Fighter.StateTime); last = h.Spec.ArmDelay; };
            Only(KurtCrowbainBoss.BrokenChord);
            Until(BossState.Attacking);
            Until(BossState.Recovering);
            var expected = new List<BossHazardKind> { BossHazardKind.WaveLow, BossHazardKind.WaveHigh, BossHazardKind.WaveLow };
            if (rivals >= 2) expected.Add(BossHazardKind.WaveHigh);
            CollectionAssert.AreEqual(expected, order);
            if (rivals < 2) return;
            Assert.Greater(at[3] - at[2], at[2] - at[1] + 0.2f, "a real pause");
            Assert.GreaterOrEqual(last, 0.3f, "it hangs in the air first");
        }

        [Test]
        public void TheLowWallReachesFunkyFirst([Values(-8f, -1f, 0f, 1f, 8f)] float funky)
        {
            Meet(BossIds.KurtCrowbain, 4);
            rig.Player.transform.position = new Vector3(funky, 0f);
            Only(KurtCrowbainBoss.Static);
            Until(BossState.Attacking);
            List<BossHazard> walls = Left(KurtCrowbainBoss.Static);
            Assert.AreEqual(2, walls.Count, "both at once");
            BossHazardSpec low = walls.Single(w => w.Spec.Kind == BossHazardKind.WaveLow).Spec, high = walls.Single(w => w.Spec.Kind == BossHazardKind.WaveHigh).Spec;
            float Arrival(BossHazardSpec s)
            {
                Assert.Greater((funky - s.Position.x) * s.Velocity.x, 0f, "it runs towards him");
                return s.ArmDelay + Mathf.Abs(funky - s.Position.x) / Mathf.Abs(s.Velocity.x);
            }
            Assert.Greater(Arrival(high) - Arrival(low), 0.5f, "time to land again");
            Assert.GreaterOrEqual(low.ArmDelay, 0.5f);
            Assert.Less(low.Position.y + low.Size.y * 0.5f, JumpHeight * 0.5f);
            Assert.Greater(high.Position.y - high.Size.y * 0.5f, StandingHeight);
        }

        [Test]
        public void HeDoesAnAttackAgainButNeverTwice()
        {
            Meet(BossIds.KurtCrowbain, 6);
            var crow = (KurtCrowbainBoss)rig.Fighter;
            Assert.AreEqual(0.2f, crow.repeatChance, 0.001f);
            crow.repeatChance = 1f;
            string story = "";
            GameEvents.BossEchoed += (who, id) => { story += "E"; Assert.AreEqual(KurtCrowbainBoss.RustCut, id); };
            GameEvents.BossTelegraph += (who, id, seconds) =>
            {
                if (story.EndsWith("E")) Assert.AreEqual(crow.repeatWarning, seconds, 0.001f, "short, but there");
                story += "T";
            };
            Only(KurtCrowbainBoss.RustCut);
            Assert.IsTrue(rig.RunUntil(() => story.Length >= 8, 40f));
            StringAssert.StartsWith("TETTETTE", story);
        }

        [Test]
        public void BeforeThePassiveNothingIsDoneAgain()
        {
            Meet(BossIds.KurtCrowbain, 5);
            ((KurtCrowbainBoss)rig.Fighter).repeatChance = 1f;
            int again = 0;
            GameEvents.BossEchoed += (who, id) => again++;
            Only(KurtCrowbainBoss.RustCut);
            rig.Run(10f);
            Assert.AreEqual(0, again);
        }

        [Test]
        public void AStaggerGoesBeforeARepeat()
        {
            Meet(BossIds.KurtCrowbain, 6);
            var crow = (KurtCrowbainBoss)rig.Fighter;
            crow.repeatChance = 1f;
            int again = 0;
            GameEvents.BossEchoed += (who, id) => again++;
            Only(KurtCrowbainBoss.RustCut);
            Until(BossState.Telegraph);
            rig.Hit(1f, 999f);
            Until(BossState.Staggered);
            Assert.AreEqual(0, again);
            Assert.IsFalse(crow.IsRepeating);
        }
    }
}

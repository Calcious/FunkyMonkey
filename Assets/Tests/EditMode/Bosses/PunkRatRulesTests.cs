using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class PunkRatRulesTests
    {
        private BossTestRig rig;
        private PunkRatBoss Rat => (PunkRatBoss)rig.Fighter;

        [SetUp] public void SetUp() => rig = new BossTestRig(7, PunkRatContent.Fill);
        [TearDown] public void TearDown() => rig.Dispose();

        private List<BossHazard> Live(BossHazardKind kind) => Rat.hazards.All.Where(h => h.InUse && h.Spec.Kind == kind).ToList();

        private void Only(string attack)
        {
            rig.Definition.attacks.RemoveAll(a => a.id != attack && a.id != PunkRatBoss.HideAndSeek);
            BossAttackDefinition a = rig.Definition.attacks.Single(x => x.id == attack);
            a.acts = new List<int> { 1 };
            a.minRange = 0f;
            a.maxRange = 99f;
            Rat.StartFight();
        }

        private void ToTheBins()
        {
            Rat.StartFight();
            rig.Hit(5000f);
            Assert.IsTrue(rig.RunUntil(() => Rat.Act == PunkRatBoss.BinsAct && Rat.State == BossState.Attacking, 10f));
        }

        private void ToTheSewer()
        {
            ToTheBins();
            Assert.IsTrue(rig.RunUntil(() => Rat.Act == PunkRatBoss.SewerAct && Rat.State != BossState.PhaseTransition, 40f));
        }

        private PlayerVitals Pockets()
        {
            var vitals = rig.Player.gameObject.AddComponent<PlayerVitals>();
            vitals.RefillForEncounter();
            rig.Player.gameObject.layer = BossHits.PlayerLayer;
            rig.Player.gameObject.AddComponent<BoxCollider2D>().size = new Vector2(1f, 3f);
            return vitals;
        }

        [Test]
        public void EveryAttackIsAnnouncedAndCanBePunished()
        {
            foreach (BossAttackDefinition a in rig.Definition.attacks)
            {
                Assert.GreaterOrEqual(a.telegraph, 0.45f, a.id);
                Assert.GreaterOrEqual(a.recovery, 0.7f, a.id);
                foreach (string next in a.followUps ?? new List<string>()) Assert.IsNotNull(rig.Definition.FindAttack(next), next);
            }
            Assert.AreEqual(rig.Definition.attacks.Max(a => a.recovery), rig.Definition.FindAttack(PunkRatBoss.Anarchy).recovery, "the biggest attack leaves the biggest opening");
        }

        [Test]
        public void FiveActsRunInOrderAndTheRiotHasTheMostHealth()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            Rat.StartFight();
            var shares = new List<float>();
            float before = Rat.Health;
            for (int act = 1; act <= 5; act++)
            {
                int now = act;
                Assert.IsTrue(rig.RunUntil(() => Rat.Act == now && Rat.State != BossState.PhaseTransition, 40f), "act " + act);
                if (act == PunkRatBoss.BinsAct) continue;
                Assert.IsTrue(rig.RunUntil(() => !Rat.IsHidden, 6f));
                rig.Hit(5000f);
                shares.Add(before - Rat.Health);
                before = Rat.Health;
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, acts);
            Assert.AreEqual(BossState.Defeated, Rat.State);
            Assert.AreEqual(shares.Max(), shares.Last());
        }

        [Test]
        public void ChainsGetLongerAndLeaveHimOutOfBreath()
        {
            rig.Definition.actThresholds = new List<float> { 0f, 0f, 0f, 0f };
            foreach (BossActTuning t in rig.Definition.actTuning) t.comboChance = 1f;
            int row = 0, longest = 0, winded = 0;
            GameEvents.BossWinded += who => winded++;
            GameEvents.BossTelegraph += (who, id, seconds) =>
            {
                if (id.EndsWith("_land")) return;
                row++;
                longest = Mathf.Max(longest, row);
                Assert.GreaterOrEqual(seconds, 0.36f, id);
            };
            Rat.StartFight();
            for (float t = 0f; t < 40f; t += BossTestRig.Step)
            {
                if (Rat.State == BossState.Recovering && row > 1) Assert.GreaterOrEqual(Rat.StateDuration, 1f, "worth waiting for");
                if (Rat.State != BossState.Telegraph && Rat.State != BossState.Attacking) row = 0;
                rig.Run(BossTestRig.Step * 0.5f);
            }
            Assert.AreEqual(3, longest, "three in the opening duel");
            Assert.GreaterOrEqual(winded, 3);
        }

        [Test]
        public void ACheapShotStealsAFlaskAndBlowsGetItBack()
        {
            PlayerVitals funky = Pockets();
            Only(PunkRatBoss.CheapShot);
            int full = funky.Flasks;
            Physics2D.SyncTransforms();
            Assert.IsTrue(rig.RunUntil(() => Rat.HasFlask, 12f));
            Assert.AreEqual(full - 1, funky.Flasks);
            rig.Hit(Rat.dropDamage * 0.5f);
            Assert.IsTrue(Rat.HasFlask);
            rig.Hit(Rat.dropDamage * 0.6f);
            Assert.IsFalse(Rat.HasFlask);
            Assert.AreEqual(full, funky.Flasks);
        }

        [Test]
        public void HeDrinksWhatHeKeepsButNeverPastTheStartOfTheAct()
        {
            PlayerVitals funky = Pockets();
            Only(PunkRatBoss.CheapShot);
            int full = funky.Flasks, drunk = 0;
            GameEvents.FlaskDrunk += who => drunk++;
            Physics2D.SyncTransforms();
            rig.Hit(30f);
            Assert.IsTrue(rig.RunUntil(() => drunk > 0, 30f));
            Assert.AreEqual(rig.Definition.maxHealth, Rat.Health);
            Assert.Less(funky.Flasks, full);
        }

        [Test]
        public void ANewActAlwaysReturnsTheFlask()
        {
            PlayerVitals funky = Pockets();
            Only(PunkRatBoss.CheapShot);
            int full = funky.Flasks;
            Physics2D.SyncTransforms();
            Assert.IsTrue(rig.RunUntil(() => Rat.HasFlask, 12f));
            rig.Definition.actThresholds[0] = Rat.Health / rig.Definition.maxHealth - 0.001f;
            rig.Hit(20f);
            Assert.IsTrue(rig.RunUntil(() => Rat.Act == 2, 4f));
            Assert.AreEqual(full, funky.Flasks);
            Assert.IsFalse(Rat.HasFlask);
        }

        [Test]
        public void FourCatchesDragHimOutOfTheBins()
        {
            rig.Arena.raisedStage = new Vector2(0f, 3.5f);   // the whole row inside the narrow test arena
            ToTheBins();
            float health = Rat.Health, seconds = 0f;
            var bins = new List<float>();
            Rat.hazards.Spawned += h => { if (h.Spec.Kind == BossHazardKind.BinRat) bins.Add(Rat.Position.x); };
            for (; Rat.Act == PunkRatBoss.BinsAct && seconds < 30f; seconds += BossTestRig.Step)
            {
                if (Rat.IsHidden) Assert.AreEqual(HitOutcome.Guarded, rig.Hit(1f), "nothing to hit");
                else if (rig.Hit(1f) != HitOutcome.Guarded && Rat.Act == PunkRatBoss.BinsAct) Assert.AreEqual(Rat.Catches / 4f, Rat.StaggerShare, 0.01f);
                rig.Run(BossTestRig.Step * 0.5f);
            }
            Assert.Less(seconds, 16f);
            Assert.AreEqual(health, Rat.Health, "caught, not hurt");
            for (int i = 1; i < bins.Count; i++) Assert.AreNotEqual(bins[i - 1], bins[i], "never the same bin twice");
            Assert.IsTrue(rig.RunUntil(() => Rat.IsStaggered, 8f));
            Assert.AreEqual(PunkRatBoss.SewerAct, Rat.Act);
        }

        [Test]
        public void TheBinsEndByThemselvesWhenNobodyCatchesHim()
        {
            ToTheBins();
            float seconds = 0f;
            for (; Rat.Act == PunkRatBoss.BinsAct && seconds < 40f; seconds += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.That(seconds, Is.InRange(18f, 26f));
            Assert.AreEqual(0, Rat.hazards.ActiveCount);
            Assert.IsTrue(rig.RunUntil(() => Rat.State != BossState.PhaseTransition, 8f));
            Assert.IsFalse(Rat.IsStaggered);
        }

        /// <summary>Whatever bin goes off, there is a place to stand.</summary>
        [Test]
        public void TheBinsAlwaysLeaveRoom()
        {
            ToTheBins();
            for (float t = 0f; t < 18f && Rat.Act == PunkRatBoss.BinsAct; t += BossTestRig.Step)
            {
                List<BossHazard> hot = Rat.hazards.All.Where(h => h.InUse && (h.Spec.Kind == BossHazardKind.BinBomb || h.Spec.Kind == BossHazardKind.BinRat)).ToList();
                bool free = false;
                for (float x = Rat.MinX; x <= Rat.MaxX && !free; x += 0.25f) free = hot.All(h => Mathf.Abs(h.Position.x - x) > h.Spec.Size.x * 0.5f + 0.5f);
                Assert.IsTrue(free);
                foreach (BossHazard h in hot) Assert.GreaterOrEqual(h.Spec.ArmDelay, 0.8f);
                rig.Run(BossTestRig.Step * 0.5f);
            }
        }

        [Test]
        public void EveryBinHasItsOwnFuseAndHeThrowsWhileHeHides()
        {
            rig.Arena.raisedStage = new Vector2(0f, 3.5f);
            ToTheBins();
            var fuses = new List<float>();
            int thrown = 0;
            Rat.hazards.Spawned += h =>
            {
                if (h.Spec.Kind == BossHazardKind.BinBomb) fuses.Add(h.Spec.ArmDelay);
                if (h.Spec.Kind != BossHazardKind.Scrap && h.Spec.Kind != BossHazardKind.Bottle) return;
                thrown++;
                Assert.IsTrue(Rat.IsHidden, "out of the bin he sits in");
                Assert.AreEqual(Rat.Position.x, h.Spec.Position.x, 0.01f);
            };
            for (float t = 0f; t < 14f && Rat.Act == PunkRatBoss.BinsAct; t += BossTestRig.Step) rig.Run(BossTestRig.Step * 0.5f);
            Assert.GreaterOrEqual(thrown, 3);
            Assert.GreaterOrEqual(fuses.Count, 3);
            Assert.AreEqual(fuses.Count, fuses.Distinct().Count());
            Assert.Greater(fuses.Max() - fuses.Min(), 0.2f);
            Assert.That(fuses, Has.All.InRange(0.85f, 2.1f));
        }

        [Test]
        public void TheLastBinBlowsTheStreetOpenAtOnce()
        {
            rig.Arena.raisedStage = new Vector2(0f, 3.5f);
            ToTheBins();
            int blown = 0;
            GameEvents.BinBlownOut += at => blown++;
            for (float t = 0f; t < 30f && Rat.Act == PunkRatBoss.BinsAct; t += BossTestRig.Step) { rig.Hit(1f); rig.Run(BossTestRig.Step * 0.5f); }
            Assert.AreEqual(4, Rat.Catches);
            Assert.AreEqual(1, blown, "with the very blow that caught him");
        }

        [Test]
        public void PipesAreAnnouncedAndPassLowOrHigh()
        {
            ToTheSewer();
            rig.Definition.attacks.RemoveAll(a => a.id != PunkRatBoss.PipeRun);
            var heights = new List<bool>();
            float left = 0f;
            GameEvents.PipeWarned += (who, high, seconds) => { heights.Add(high); left = seconds; Assert.IsTrue(Rat.IsHidden); };
            GameEvents.AttackActive += (who, id, at, facing) =>
            {
                if (who != Rat.gameObject) return;
                Assert.IsFalse(Rat.IsHidden, "what strikes can be seen");
                Assert.AreEqual(heights.Last() ? Rat.pipeHigh : 0f, Rat.Position.y - Rat.FloorY, 0.05f);
            };
            Assert.IsTrue(rig.RunUntil(() => heights.Count >= 6, 40f));
            Assert.GreaterOrEqual(left, 0.6f);
            Assert.AreEqual(2, heights.Distinct().Count());
            Assert.IsTrue(rig.RunUntil(() => Rat.State == BossState.Recovering, 8f));
            Assert.AreEqual(0f, Rat.Position.y - Rat.FloorY, 0.05f);
            Assert.That(Rat.Position.x, Is.InRange(Rat.MinX, Rat.MaxX));
        }

        [Test]
        public void GeysersKeepTheirClockAndWarnFirst()
        {
            ToTheSewer();
            var at = new List<float>();
            Rat.hazards.Spawned += h => { if (h.Spec.Kind == BossHazardKind.Geyser) { at.Add(h.Position.x); Assert.GreaterOrEqual(h.Spec.ArmDelay, 1f); } };
            rig.Run(16f);
            Assert.GreaterOrEqual(at.Count, 8);
            Assert.GreaterOrEqual(at.Distinct().Count(), 4);
        }

        [Test]
        public void WithoutHisLidHeCannotThrowIt()
        {
            Only(PunkRatBoss.LidToss);
            BossHazard lid = null;
            int bounced = 0;
            GameEvents.LidBounced += where => bounced++;
            Assert.IsTrue(rig.RunUntil(() => (lid = Live(BossHazardKind.Lid).FirstOrDefault()) != null, 6f));
            Assert.IsFalse(Rat.HasLid);
            Assert.IsTrue(rig.RunUntil(() => Rat.HasLid, 12f));
            Assert.GreaterOrEqual(bounced, 1);
        }

        [Test]
        public void EveryRowOfBottlesHasAGapHeCanReach()
        {
            Only(PunkRatBoss.BottleStorm);
            Assert.IsTrue(rig.RunUntil(() => Rat.State == BossState.Attacking, 6f));
            var rows = new List<List<float>>();
            int step = 0, last = -9;
            Rat.hazards.Spawned += h =>
            {
                if (h.Spec.Kind != BossHazardKind.Bottle) return;
                if (step != last) rows.Add(new List<float>());
                last = step;
                rows[rows.Count - 1].Add(h.Position.x);
            };
            for (float t = 0f; t < 2.3f; t += BossTestRig.Step) { step++; rig.Run(BossTestRig.Step * 0.5f); }
            Assert.AreEqual(3, rows.Count);
            float before = float.NaN;
            foreach (List<float> row in rows)
            {
                float gap = 0f, wide = 0f;
                for (float x = Rat.MinX + 0.5f; x < Rat.MaxX - 0.5f; x += 0.1f)
                {
                    float room = row.Min(b => Mathf.Abs(b - x));
                    if (room > wide) { wide = room; gap = x; }
                }
                Assert.Greater(wide, 1.2f);
                if (!float.IsNaN(before)) Assert.Less(Mathf.Abs(gap - before), 5.5f, "in reach of a run");
                before = gap;
            }
        }

        /// <summary>The two biggest things on the screen can be walked out of from their very middle.</summary>
        [Test]
        public void TheBigOnesCanBeOutrun()
        {
            Assert.Greater((Rat.crashFlight + Rat.crashFuse) * 7f, Rat.crashSize.x * 0.5f + 0.5f);
            BossAttackDefinition fall = rig.Definition.FindAttack(PunkRatBoss.Billboard);
            Assert.Greater((fall.telegraph * 0.88f + Rat.billboardWarning) * 7f, Rat.billboardSize.x * 0.5f);
        }

        [Test]
        public void HeLandsWhereTheWarningSaid()
        {
            Only(PunkRatBoss.DumpsterDive);
            float warned = 0f;
            GameEvents.BossTelegraph += (who, id, seconds) => { if (id == PunkRatBoss.DiveLanding) warned = seconds; };
            Assert.IsTrue(rig.RunUntil(() => warned > 0f, 6f));
            float mark = rig.Player.transform.position.x;
            Assert.GreaterOrEqual(warned, 0.25f);
            rig.Player.transform.position += new Vector3(3f, 0f);
            Assert.IsTrue(rig.RunUntil(() => Live(BossHazardKind.Scrap).Count >= 4, 2f));
            Assert.AreEqual(Mathf.Clamp(mark, rig.Arena.minX, rig.Arena.maxX), Rat.Position.x, 0.1f);
        }
    }
}

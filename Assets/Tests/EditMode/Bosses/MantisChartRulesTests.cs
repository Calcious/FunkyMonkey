using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>Act 6 of Mainstream Mantis: the way up, the numbers and the rules of the round. Climbing itself is in MantisChartTests.</summary>
    public class MantisChartRulesTests
    {
        private const float Tick = BossTestRig.Step;
        private BossTestRig rig;
        private MantisChart chart;
        private MainstreamMantisBoss Mantis => (MainstreamMantisBoss)rig.Fighter;

        [SetUp]
        public void SetUp()
        {
            rig = new BossTestRig(7, MainstreamMantisContent.Fill);
            rig.Arena.minX = 0f;
            rig.Arena.maxX = 26f;
            rig.Player.transform.position = new Vector3(4f, 0f);
            chart = MantisChart.Assemble(rig.Make("Stage").transform, Vector2.zero, new MantisChartArt());
            Mantis.chart = chart;
        }

        [TearDown] public void TearDown() => rig.Dispose();

        /// <summary>Exactly one step. rig.Run counts in floats and may take one more.</summary>
        private void Step()
        {
            Mantis.Tick(Tick);
            Mantis.hazards.Tick(Tick);
        }

        private void ToTheChart()
        {
            Mantis.StartFight();
            foreach (int act in new[] { 1, 2, 4, 5 })
            {
                Assert.IsTrue(rig.RunUntil(() => Mantis.Act == act && Mantis.State != BossState.PhaseTransition, 10f));
                rig.Hit(9000f);
            }
            Assert.IsTrue(rig.RunUntil(() => chart.IsShown, 10f));
        }

        private void Sit() => Assert.IsTrue(rig.RunUntil(() => chart.IsOpen, 4f), "he sits down");

        [Test]
        public void ANormalJumpGoesWellOverTheHighestStep()
        {
            var tuning = new PlayerTuning();
            float feet = MantisChartRules.JumpHeight(tuning.jumpVelocity, tuning.gravity, 0.02f);
            Assert.That(feet, Is.InRange(2.8f, 3.07f), "what the jump really does at 50 steps a second");
            Assert.That(feet, Is.GreaterThan(MantisChartRules.SafeReach + 0.5f), "without the second jump, and with room for a late press");
            Assert.That(tuning.airJumps, Is.GreaterThanOrEqualTo(1));
            Assert.That(feet + MantisChartRules.JumpHeight(tuning.airJumpVelocity, tuning.gravity, 0.02f), Is.GreaterThan(MantisChartRules.SurgeReach + 1f), "with it, after a surge");
        }

        [Test]
        public void FromEveryBarNumberOneCanBeReachedInEveryLayout()
        {
            foreach (int[] l in MantisChartRules.Layouts) Assert.IsTrue(MantisChartRules.Climbable(l, MantisChartRules.SafeReach), string.Join(",", l));
            for (int seat = 0; seat < 8; seat++)
            {
                List<int[]> all = MantisChartRules.Surges(seat);
                Debug.Log($"MantisChart: {all.Count} layouts with him on bar {seat}");
                Assert.That(all.Count, Is.GreaterThan(50));
                foreach (int[] l in all)
                {
                    Assert.AreEqual(8, l.Distinct().Count());
                    Assert.AreEqual(seat, MantisChartRules.Leader(l));
                    Assert.IsTrue(MantisChartRules.Climbable(l, MantisChartRules.SurgeReach), string.Join(",", l));
                }
            }
        }

        [Test]
        public void ASurgeThrowsTheBarsFarUpAndDown()
        {
            var rng = new System.Random(5);
            float here = 0f, all = 0f, far = 0f;
            int count = 0;
            foreach (int[] start in MantisChartRules.Layouts)
                for (int funky = 0; funky < 8; funky++)
                {
                    int[] l = start;
                    if (MantisChartRules.Leader(l) == funky) continue;
                    for (int i = 0; i < 10; i++, count++)
                    {
                        int[] next = MantisChartRules.Surge(rng, l, funky);
                        float[] by = Enumerable.Range(0, 8).Select(c => Mathf.Abs(MantisChartRules.HeightOf(next[c]) - MantisChartRules.HeightOf(l[c]))).ToArray();
                        here += by[funky];
                        all += by.Sum() / 7f;
                        far += by.Max();
                        l = next;
                    }
                }
            Debug.Log($"MantisChart surge: the bar under Funky {here / count:0.00}, all {all / count:0.00}, the furthest {far / count:0.00} units");
            Assert.That(here / count, Is.GreaterThan(2.2f));
            Assert.That(all / count, Is.GreaterThan(2f));
            Assert.That(far / count, Is.GreaterThan(3.7f));
        }

        [Test]
        public void NoBarEverBlocksARecord([Values(0, 8)] int rivals, [Values(1, 2, 3, 4)] int seed)
        {
            Mantis.seed = seed;
            Mantis.Grow(rivals);
            ToTheChart();
            var last = new Dictionary<BossHazard, Vector2>();
            int flights = 0, landed = 0;
            for (float t = 0f; t < 28f && !chart.Finished; t += Tick)
            {
                Step();
                var now = new Dictionary<BossHazard, Vector2>();
                foreach (BossHazard h in Mantis.hazards.All.Where(h => h.InUse && h.Spec.Hit.AttackId == MantisChart.RecordId))
                {
                    now[h] = h.Position;
                    int column = MantisChartRules.ColumnAt(h.Position.x);
                    Assert.That(h.Position.y, Is.GreaterThanOrEqualTo(chart.Height(column) + chart.recordSize * 0.5f - 0.01f), "in no bar");
                    if (!last.TryGetValue(h, out Vector2 before) || before == h.Position || Mathf.Abs(h.Position.x - before.x) > 1f) continue;
                    flights++;
                    Assert.That(Mathf.Abs(h.Position.x - before.x), Is.EqualTo(chart.recordSpeed * (1f + chart.grownFaster * Mantis.GrowthLevel) * Tick).Within(0.01f), $"never held up, at {t:0.00}");
                    if (MantisChartRules.ColumnAt(before.x) != column)
                        Assert.That(before.y - chart.recordSize * 0.5f, Is.GreaterThan(chart.Height(column) - 0.05f), $"over the edge of bar {column}, not through it, at {t:0.00}");
                    if (h.Position.y - chart.recordSize * 0.5f < chart.Height(column) + 0.01f) landed++;
                }
                last = now;
            }
            Assert.Greater(flights, 500);
            Assert.Greater(landed, 20);
        }

        [Test]
        public void TheWayUpIsNeverAPlainStaircase()
        {
            for (int top = 0; top < 8; top++) Assert.AreEqual(1, MantisChartRules.Layouts.Count(l => MantisChartRules.Leader(l) == top), "one layout with him on bar " + top);
            foreach (int[] l in MantisChartRules.Layouts)
            {
                int top = MantisChartRules.Leader(l), jumps = 0, valleys = 0, way = top >= 4 ? 1 : -1;
                for (int at = way > 0 ? 0 : 7; at != top; at += way) if (l[at + way] < l[at]) jumps++; else valleys++;
                Assert.That(jumps, Is.GreaterThanOrEqualTo(2), "a climb: " + string.Join(",", l));
                Assert.That(valleys, Is.GreaterThanOrEqualTo(1), "and a detour: " + string.Join(",", l));
            }
            Assert.That(MantisChartRules.StepPerRank, Is.GreaterThan(0.3f), "no step can be walked");
            Assert.That(MantisChartRules.HeightOf(1), Is.LessThanOrEqualTo(5.6f), "he stays in the picture");
            Assert.That(MantisChartRules.HeightOf(8), Is.GreaterThan(0.3f));
        }

        [Test]
        public void HeIsAlwaysFarAwayNextTime()
        {
            var rng = new System.Random(3);
            for (int funky = 0; funky < 8; funky++)
                for (int last = -1; last < 8; last++)
                    for (int i = 0; i < 20; i++)
                    {
                        int top = MantisChartRules.Leader(MantisChartRules.Pick(rng, funky, last));
                        Assert.AreNotEqual(last, top);
                        Assert.That(Mathf.Abs(top - funky), Is.GreaterThanOrEqualTo(3));
                    }
        }

        [Test]
        public void TheNumbersAlwaysMatchTheHeightsAndNothingMovesUnannounced()
        {
            ToTheChart();
            var lit = new float[8];
            var old = new float[8];
            int moved = 0, hits = 0;
            float sat = 0f;
            for (float t = 0f; t < 28f && !chart.Finished; t += Tick)
            {
                for (int i = 0; i < 8; i++) old[i] = chart.Height(i);
                Step();
                int[] byHeight = Enumerable.Range(0, 8).OrderByDescending(i => chart.Height(i)).ToArray();
                for (int k = 0; k < 7; k++)
                    if (chart.Height(byHeight[k]) - chart.Height(byHeight[k + 1]) > 0.001f) Assert.Less(chart.Rank(byHeight[k]), chart.Rank(byHeight[k + 1]), $"at {t:0.00}");
                CollectionAssert.AreEquivalent(Enumerable.Range(1, 8), Enumerable.Range(0, 8).Select(chart.Rank));
                for (int i = 0; i < 8; i++)
                {
                    float by = chart.Height(i) - old[i];
                    if (Mathf.Abs(by) > 0.0001f)
                    {
                        moved++;
                        Assert.That(lit[i], Is.GreaterThan(0.6f), $"bar {i} at {t:0.00} was announced");
                        Assert.That(Mathf.Abs(by), Is.LessThan(0.24f), "smoothly");
                    }
                    lit[i] = chart.Moves(i) != 0 ? lit[i] + Tick : 0f;
                }
                if (chart.IsOpen) Assert.AreEqual(1, chart.Rank(chart.Seat), "he sits on number one");
                sat = chart.IsOpen ? sat + Tick : 0f;
                if (sat > 7f && hits < 2) { rig.Hit(10f); hits++; }
            }
            Assert.Greater(moved, 100);
            Assert.AreEqual(2, chart.Hits);
        }

        [Test]
        public void ThreeHitsEndItAndOneMoveCountsOnce()
        {
            ToTheChart();
            rig.Hit(10f);
            Assert.AreEqual(0, chart.Hits, "not before he sits");
            int last = -1;
            for (int i = 1; i <= 3; i++)
            {
                Sit();
                Assert.AreEqual(MainstreamMantisBoss.ChartAct, Mantis.Act);
                Assert.AreNotEqual(last, chart.Seat, "each time somewhere else");
                last = chart.Seat;
                Assert.AreEqual(MantisChartRules.Top, Mantis.Position.y, 0.01f);
                Mantis.ReceiveHit(new DamageInfo { AttackId = "late", Team = Team.Player, Amount = 5f, Echo = true });
                Assert.AreEqual(i - 1, chart.Hits, "an echo is not a visit");
                rig.Hit(40f);
                rig.Hit(40f);
                Assert.AreEqual(i, chart.Hits);
            }
            Assert.IsTrue(rig.RunUntil(() => Mantis.Act == MainstreamMantisBoss.FinaleAct, 2f));
        }

        [Test]
        public void ABlowFindsHimWhereHeSitsAndLaterWhereHeStands()
        {
            var box = Mantis.GetComponent<BoxCollider2D>();
            Vector2 size = box.size, middle = box.offset;
            ToTheChart();
            Assert.AreEqual(size, box.size);
            Sit();
            rig.Run(Tick);
            Assert.AreEqual(chart.seatedSize, box.size);
            Assert.AreEqual(-0.3f * Mantis.Facing, box.offset.x, 0.001f);
            rig.Hit(10f);
            Assert.IsTrue(rig.RunUntil(() => chart.IsMoving, 2f));
            Assert.AreEqual(size, box.size, "in the air");
            Sit();
            rig.Run(Tick);
            Mantis.StopFight();
            Assert.AreEqual(size, box.size);
            Assert.AreEqual(middle, box.offset);
        }

        [Test]
        public void AfterThirtySecondsItIsOverAnyway()
        {
            ToTheChart();
            float t = 0f;
            for (; t < 40f && Mantis.Act == MainstreamMantisBoss.ChartAct; t += Tick) Step();
            Assert.AreEqual(MainstreamMantisBoss.FinaleAct, Mantis.Act);
            Assert.That(t, Is.InRange(29f, 30.5f));
        }

        [Test]
        public void HoweverItEndsTheFloorIsAFloorAgain([Values("win", "lost", "removed", "paused")] string how)
        {
            ToTheChart();
            Sit();
            Assert.IsTrue(rig.RunUntil(() => chart.RecordCount > 0, 5f), "he throws");
            if (how == "paused")
            {
                Mantis.SetControlEnabled(false);
                float[] held = Enumerable.Range(0, 8).Select(chart.Height).ToArray();
                Vector2 record = chart.RecordAt(0);
                rig.Run(4f);
                CollectionAssert.AreEqual(held, Enumerable.Range(0, 8).Select(chart.Height));
                Assert.AreEqual(record, chart.RecordAt(0));
                Mantis.SetControlEnabled(true);
                Mantis.StopFight();
            }
            else if (how == "lost") Mantis.StopFight();
            else if (how == "removed")
            {
                UnityEngine.Object.DestroyImmediate(Mantis.gameObject);
                typeof(MantisChart).GetMethod("FixedUpdate", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(chart, null);
            }
            else
            {
                for (int i = 0; i < 3; i++) { Sit(); rig.Hit(10f); }
                Assert.IsTrue(rig.RunUntil(() => Mantis.Act == MainstreamMantisBoss.FinaleAct, 3f));
            }
            for (float t = 0f; t < 1.2f; t += Tick) chart.Sink(Tick);
            Assert.IsFalse(chart.IsShown);
            Assert.AreEqual(0, chart.RecordCount);
            Assert.IsEmpty(chart.GetComponentsInChildren<SpriteRenderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy));
            Assert.IsEmpty(chart.GetComponentsInChildren<Collider2D>().Where(c => c.enabled && c.gameObject.activeInHierarchy));
            if (how == "lost" || how == "paused") Assert.IsFalse(Mantis.hazards.All.Any(h => h.InUse));
        }

        [Test]
        public void ItCanBePlayedAgain()
        {
            ToTheChart();
            Sit();
            rig.Hit(10f);
            chart.Begin(Mantis);
            Assert.AreEqual(0, chart.Hits);
            Assert.IsFalse(chart.Finished);
            Sit();
            rig.Hit(10f);
            Assert.AreEqual(1, chart.Hits);
        }

        [Test]
        public void ARecordIsAnnouncedAndHopsFromBarToBar()
        {
            float glint = -1f, clock = 0f;
            ToTheChart();
            Sit();
            GameEvents.BossGlint += (who, at, seconds) => { if (glint < 0f) glint = clock + seconds; };
            bool flying = false;
            float shown = 0f, rise = 0f;
            int bounces = 0;
            for (; clock < 6f; clock += Tick)
            {
                Step();
                if (chart.RecordCount == 0) { if (flying) break; continue; }
                Vector2 v = chart.RecordVelocity(0), at = chart.RecordAt(0);
                if (v == Vector2.zero) { shown += Tick; continue; }
                if (!flying) Assert.AreEqual(clock, glint, 0.05f, "with the glint before it");
                else if (v.y > rise) bounces++;
                flying = true;
                rise = v.y;
                Assert.That(at.y, Is.GreaterThanOrEqualTo(chart.Height(MantisChartRules.ColumnAt(at.x)) + chart.recordSize * 0.5f - 0.01f), "over the bars, never in one");
            }
            Assert.That(shown, Is.GreaterThan(0.6f));
            Assert.That(bounces, Is.GreaterThanOrEqualTo(3));
        }

        [Test]
        public void TheSceneBuilderFindsAllPictures()
        {
            Type builder = Type.GetType("FunkyMonkey.EditorTools.MantisChartBuilder, Assembly-CSharp-Editor");
            Assert.IsNotNull(builder);
            var built = (MantisChart)builder.GetMethod("Build", new[] { typeof(Transform), typeof(Vector2) }).Invoke(null, new object[] { rig.Make("Area").transform, new Vector2(5f, 1f) });
            Assert.AreEqual(5f + 23.5f, built.XOf(7), 0.001f);
            foreach (Sprite[] strip in new[] { built.art.body, built.art.cap, built.art.capLit, built.art.capLitDown, built.art.plate, built.art.marker })
            {
                Assert.AreEqual(8, strip.Length);
                foreach (Sprite s in strip) Assert.AreEqual(32f, s.pixelsPerUnit);
            }
            Assert.AreEqual(8f, built.art.cap[0].rect.height - built.art.cap[0].pivot.y, 0.01f, "the standing line");
        }
    }
}

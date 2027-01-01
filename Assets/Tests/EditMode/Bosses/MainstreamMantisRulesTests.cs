using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class MainstreamMantisRulesTests
    {
        private const float Tick = BossTestRig.Step;
        private BossTestRig rig;
        private MainstreamMantisBoss Mantis => (MainstreamMantisBoss)rig.Fighter;

        [SetUp] public void SetUp() => Fresh(7);
        [TearDown] public void TearDown() => rig.Dispose();

        private void Fresh(int seed, float half = 15f)
        {
            rig = new BossTestRig(seed, MainstreamMantisContent.Fill);
            rig.Arena.minX = -half;
            rig.Arena.maxX = half;
        }

        /// <summary>Act 1 with this one attack. What he starts by script stays.</summary>
        private void Only(string attack, float distance = 6f)
        {
            foreach (BossAttackDefinition other in rig.Definition.attacks) if (other.id != attack) other.weight = 0f;
            BossAttackDefinition a = rig.Definition.FindAttack(attack);
            a.acts = new List<int> { 1 };
            a.weight = 1f;
            a.cooldown = 0f;
            a.followUps.Clear();
            a.minRange = 0f;
            a.maxRange = 99f;
            rig.Player.transform.position = new Vector3(rig.Fighter.transform.position.x - distance, 0f);
            Mantis.StartFight();
        }

        private DamageInfo Cut(string move, bool echo = false) => new DamageInfo { AttackId = move, Team = Team.Player, Amount = 10f, Echo = echo };

        private static IEnumerable<string> Own => new[]
        {
            MainstreamMantisBoss.SignHere, MainstreamMantisBoss.FinePrint, MainstreamMantisBoss.Pounce, MainstreamMantisBoss.ExclusiveDeal, MainstreamMantisBoss.Swarm, MainstreamMantisBoss.FinalCut
        };
        private static IEnumerable<string> Covers => MainstreamMantisBoss.SideA.Concat(MainstreamMantisBoss.SideB);

        /// <summary>Which attacks he announces in the first seconds when only the goat's cover is open to him.</summary>
        private List<string> AfterACover(int rivals, float distance)
        {
            rig.Dispose();
            Fresh(7);
            Mantis.Grow(rivals);
            BossDefinition own = Mantis.definition;
            foreach (BossAttackDefinition a in own.attacks) if (a.id != MainstreamMantisBoss.CoverGoat) a.weight = 0f;
            own.FindAttack(MainstreamMantisBoss.CoverGoat).acts = new List<int> { 1 };
            rig.Player.transform.position = new Vector3(rig.Fighter.transform.position.x - distance, 0f);
            var seen = new List<string>();
            Mantis.StateChanged += s => { if (s == BossState.Telegraph) seen.Add(Mantis.CurrentAttackId); };
            Mantis.StartFight();
            for (float t = 0f; t < 20f && !(seen.Count > 1 && Mantis.State == BossState.Recovering); t += Tick) Mantis.Tick(Tick);
            Assert.AreEqual(BossState.Recovering, Mantis.State);
            return seen;
        }

        [TestCase(0, 0)]
        [TestCase(2, 1)]
        [TestCase(8, 1)]
        public void WhoHeardOfTwoRivalsPlaysAnEncoreAndBowsAfterIt(int rivals, int encores)
        {
            List<string> seen = AfterACover(rivals, 3f);
            Assert.AreEqual(2 + encores, seen.Count, string.Join(", ", seen));
            Assert.AreEqual(MainstreamMantisBoss.CoverGoat, seen[0]);
            Assert.AreEqual(MainstreamMantisBoss.Hook, seen[1]);
            if (encores > 0) CollectionAssert.Contains(new[] { MainstreamMantisBoss.SignHere, MainstreamMantisBoss.FinePrint }, seen[2]);
            Assert.GreaterOrEqual(Mantis.StateDuration, 1.6f, "the bow is as long as ever");
        }

        [TestCase(0, 7000f, false, 1f)]
        [TestCase(2, 7350f, false, 1f)]
        [TestCase(4, 7700f, true, 1f)]
        [TestCase(8, 8400f, true, 1.15f)]
        public void HeTakesSomethingFromEveryRival(int rivals, float health, bool medleyOnSideB, float damage)
        {
            BossAttackDefinition shared = rig.Definition.FindAttack(MainstreamMantisBoss.Medley);
            Mantis.Grow(rivals);
            Assert.AreEqual(health, Mantis.Health, 1f);
            Assert.AreEqual(medleyOnSideB, Mantis.definition.FindAttack(MainstreamMantisBoss.Medley).AllowedIn(MainstreamMantisBoss.SideBAct));
            Assert.IsTrue(Mantis.definition.FindAttack(MainstreamMantisBoss.Medley).AllowedIn(MainstreamMantisBoss.FinaleAct));
            Assert.IsFalse(shared.AllowedIn(MainstreamMantisBoss.SideBAct), "the shared data stays as it is");
            Assert.AreEqual(damage, Mantis.GrowthLevel >= BossGrowth.Passive ? Mantis.royalties : 1f, 0.001f);
        }

        [Test]
        public void EveryAttackIsAnnouncedAndCanBePunished()
        {
            foreach (BossAttackDefinition a in rig.Definition.attacks)
            {
                if (a.id != MainstreamMantisBoss.LeafStrike) Assert.GreaterOrEqual(a.telegraph, 0.45f, a.id);
                Assert.GreaterOrEqual(a.recovery, 0.8f, a.id);
                foreach (string next in a.followUps) Assert.IsNotNull(rig.Definition.FindAttack(next), next);
                foreach (BossHitWindow w in a.windows) Assert.LessOrEqual(w.end, a.active, a.id);
                foreach (float strike in MainstreamMantisBoss.Strikes(a)) Assert.LessOrEqual(MainstreamMantisBoss.Glint - strike, a.telegraph, a.id + " has no time for its glint");
            }
            Assert.AreEqual(rig.Definition.attacks.Max(a => a.recovery), rig.Definition.FindAttack(MainstreamMantisBoss.FinalCut).recovery, "the biggest attack leaves the biggest opening");
        }

        [Test]
        public void SevenActsRunInOrderAndTheUnbuiltOnesAreSkipped()
        {
            var acts = new List<int>();
            GameEvents.BossPhaseChanged += (id, act) => acts.Add(act);
            Mantis.StartFight();
            var shares = new List<float>();
            float before = Mantis.Health;
            foreach (int act in new[] { 1, 2, 4, 5, 7 })
            {
                Assert.IsTrue(rig.RunUntil(() => Mantis.Act == act && Mantis.State != BossState.PhaseTransition, 10f), "act " + act);
                rig.Hit(9000f);
                shares.Add(before - Mantis.Health);
                before = Mantis.Health;
            }
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, acts);
            Assert.AreEqual(BossState.Defeated, Mantis.State);
            Assert.AreEqual(shares.Max(), shares.Last(), "the longest act is the last one");
        }

        private sealed class Chart : MantisGimmick
        {
            public int hits; public bool begun;
            public override void Begin(MainstreamMantisBoss boss) => begun = true;
            public override void Tick(float dt) { }
            public override bool Finished => hits >= 3;
            public override void Struck(in DamageInfo hit) => hits++;
        }

        [Test]
        public void AChartCanBePluggedInAndEndsItsActAfterThreeHits()
        {
            var chart = rig.Make("Chart").AddComponent<Chart>();
            Mantis.chart = chart;
            Mantis.StartFight();
            foreach (int act in new[] { 1, 2, 4, 5 }) { rig.RunUntil(() => Mantis.Act == act && Mantis.State != BossState.PhaseTransition, 10f); rig.Hit(9000f); }
            Assert.IsTrue(rig.RunUntil(() => chart.begun, 10f));
            Assert.AreEqual(MainstreamMantisBoss.ChartAct, Mantis.Act);
            for (int i = 0; i < 3; i++) { rig.Hit(500f); rig.Run(0.1f); }
            Assert.IsTrue(rig.RunUntil(() => Mantis.Act == MainstreamMantisBoss.FinaleAct, 5f));
            Assert.Greater(Mantis.Health, rig.Definition.maxHealth * 0.25f, "the last act keeps its size");
        }

        /// <summary>His whole language: whatever he does himself, the glint comes equally long before it.</summary>
        [TestCase(MainstreamMantisBoss.SignHere)]
        [TestCase(MainstreamMantisBoss.Pounce)]
        [TestCase(MainstreamMantisBoss.Swarm)]
        [TestCase(MainstreamMantisBoss.FinalCut)]
        [TestCase(MainstreamMantisBoss.FinePrint)]
        [TestCase(MainstreamMantisBoss.ExclusiveDeal)]
        [TestCase(MainstreamMantisBoss.CoverOwl)]
        [TestCase("stolen_quick_draw")]
        public void TheGlintComesAlwaysAsLongBeforeTheBlow(string attack)
        {
            Only(attack);
            float clock = 0f;
            var glints = new List<float>();
            var blows = new List<float>();
            string counts = attack == MainstreamMantisBoss.CoverOwl ? MainstreamMantisBoss.Hook : attack;
            BossHazardKind? thrown = attack == MainstreamMantisBoss.FinePrint ? BossHazardKind.Print : (BossHazardKind?)null;
            GameEvents.BossGlint += (who, at, seconds) => { glints.Add(clock); Assert.AreEqual(MainstreamMantisBoss.Glint, seconds, 0.021f); };
            GameEvents.AttackActive += (who, id, at, side) => { if (MainstreamMantisBoss.IsStolen(id) || id == counts && rig.Definition.FindAttack(id).windows.Count > 0) blows.Add(clock); };
            Mantis.hazards.Launched += h => { if (h.Spec.Kind == thrown) blows.Add(clock); };
            for (; clock < 24f; clock += Tick) rig.Run(Tick * 0.5f);
            // After a cover he owes something of his own, and here he has nothing else: one hook and no more.
            Assert.GreaterOrEqual(glints.Count, MainstreamMantisBoss.IsCover(attack) ? 1 : 2);
            foreach (float glint in glints.Where(g => g < 23f)) Assert.IsTrue(blows.Any(b => Mathf.Abs(b - glint - MainstreamMantisBoss.Glint) < 0.045f), $"glint at {glint:0.00} without its blow");
        }

        [Test]
        public void AfterACoverTheHookComesSixTenthsAfterTheLastBeat([ValueSource(nameof(Covers))] string cover)
        {
            Only(cover);
            float clock = 0f, began = -1f, hook = -1f;
            Mantis.StateChanged += s => { if (s == BossState.Attacking && Mantis.CurrentAttackId == cover && began < 0f) began = clock; };
            GameEvents.AttackActive += (who, id, at, side) => { if (id == MainstreamMantisBoss.Hook && hook < 0f) hook = clock; };
            for (; clock < 12f && hook < 0f; clock += Tick) rig.Run(Tick * 0.5f);
            Assert.AreEqual(MainstreamMantisBoss.LastBeat(cover) + MainstreamMantisBoss.HookAfter, hook - began, 0.07f);
            float[] beats = MainstreamMantisBoss.Beats(cover);
            for (int i = 2; i < beats.Length && cover != MainstreamMantisBoss.CoverBamboo; i++) Assert.AreEqual(beats[1] - beats[0], beats[i] - beats[i - 1], 0.001f, "polished means even");
        }

        [TestCase(MainstreamMantisBoss.SideAAct)]
        [TestCase(MainstreamMantisBoss.SideBAct)]
        public void EverybodyIsHeardBeforeAnybodyIsHeardTwice(int act)
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                rig.Dispose();
                Fresh(seed);
                var heard = new List<string>();
                GameEvents.MantisRecordShown += (who, boss, at, seconds) => heard.Add(boss);
                Mantis.StartFight();
                for (int guard = 0; Mantis.Act < act && guard < 9; guard++) { rig.RunUntil(() => Mantis.State != BossState.PhaseTransition, 9f); rig.Hit(9000f); rig.Run(0.1f); }
                rig.Run(110f);
                Assert.GreaterOrEqual(heard.Count, 8, "seed " + seed);
                string[] side = (act == MainstreamMantisBoss.SideAAct ? MainstreamMantisBoss.SideA : MainstreamMantisBoss.SideB).Select(MainstreamMantisBoss.Original).ToArray();
                CollectionAssert.AreEquivalent(side, heard.Take(4));
                CollectionAssert.AreEquivalent(side, heard.Skip(4).Take(4));
            }
        }

        [Test]
        public void ACoverMovesLikeTheOriginal()
        {
            var goat = rig.Make("g").AddComponent<MetalGoatBoss>();
            var hawk = rig.Make("h").AddComponent<SynthHawkBoss>();
            var crow = rig.Make("c").AddComponent<KurtCrowbainBoss>();
            var dub = rig.Make("d").AddComponent<BassPeacockBoss>();
            var rap = rig.Make("r").AddComponent<McBambooBoss>();
            var punk = rig.Make("p").AddComponent<PunkRatBoss>();
            var owl = rig.Make("o").AddComponent<EmoOwlBoss>();
            var pop = rig.Make("f").AddComponent<ElectroPopFlamingoBoss>();
            MainstreamMantisBoss m = Mantis;
            Assert.AreEqual((goat.skullSize, goat.rainWarning, goat.rainSpeed, goat.rainSpacing, goat.rainHeight, goat.rainGapColumns), (m.skullSize, m.rainWarning, m.rainSpeed, m.rainSpacing, m.rainHeight, m.rainGapColumns));
            Assert.AreEqual((goat.rollerWarning, goat.rollerSpeed, goat.fanWarning, goat.fanSpeed, goat.fanStepDegrees, goat.fanCount), (m.rollerWarning, m.rollerSpeed, m.fanWarning, m.fanSpeed, m.fanStepDegrees, m.fanCount));
            Assert.AreEqual((hawk.diveHeight, hawk.columnWidth, hawk.rippleSpeed, hawk.rippleWarning, hawk.rippleLife, hawk.rippleSize), (m.diveHeight, m.columnWidth, m.rippleSpeed, m.rippleWarning, m.rippleLife, m.rippleSize));
            Assert.AreEqual((crow.waveLow, crow.waveHigh, crow.rippleSpeed, crow.rippleWarning, crow.waveSize), (m.waveLow, m.waveHigh, m.waveSpeed, m.waveWarning, m.waveSize));
            Assert.AreEqual((dub.barWidth, dub.tallHeight, dub.displayWarning, dub.barLife, dub.tallHit), (m.barWidth, m.barHeight, m.barWarning, m.barLife, m.barHit));
            Assert.AreEqual((rap.pulseSpeed, rap.wordSpeed, rap.pulseSize, rap.wordSize), (m.pulseSpeed, m.wordSpeed, m.pulseSize, m.wordSize));
            Assert.AreEqual((punk.crashFlight, punk.crashSize.y), (m.crashFlight, m.crashSize.y));
            Assert.AreEqual((owl.arcWarning, owl.arcThick), (m.arcWarning, m.arcThick));
            Assert.AreEqual((pop.petalSpeed, pop.petalWarning, pop.petalSize), (m.petalSpeed, m.petalWarning, m.petalSize));
        }

        // ---------------------------------------------------------------- nothing is unavoidable

        private void AssertAvoidable(string label, float seconds, System.Func<bool> started)
        {
            float from = rig.Player.transform.position.x;
            Assert.IsTrue(rig.RunUntil(started, 6f), label + " never came");
            var solver = new DodgeSolver();
            for (float t = 0f; t < seconds && Mantis.State != BossState.Recovering; t += Tick) { rig.Run(Tick * 0.5f); solver.Watch(Mantis); }
            Assert.Greater(solver.Dangers, 0, label);
            float end = solver.LongestLife(from, rig.Arena.minX + 0.35f, rig.Arena.maxX - 0.35f);
            Assert.Less(end, 0f, $"{label}: nobody lives longer than {end:0.00} s");
        }

        [Test]
        public void EveryAttackCanBeAvoidedByRunningAndJumping()
        {
            foreach (string attack in Own.Concat(Covers))
                foreach (int seed in new[] { 3, 8 })
                    foreach (float distance in new[] { 2.5f, 7f, 16f })
                    {
                        rig.Dispose();
                        Fresh(seed);
                        Only(attack, distance);
                        AssertAvoidable($"{attack}, seed {seed}, {distance} away", 14f, () => Mantis.State == BossState.Telegraph);
                    }
        }

        [Test]
        public void NoMedleyNeedsFunkyInTwoPlacesAtOnce([NUnit.Framework.Range(0, 4)] int index)
        {
            MainstreamMantisBoss.Pair pair = MainstreamMantisBoss.Medleys[index];
            CollectionAssert.Contains(MainstreamMantisBoss.SideA, pair.A);
            CollectionAssert.Contains(MainstreamMantisBoss.SideB, pair.B);
            int played = 0;
            for (int seed = 1; seed <= 40 && played < 6; seed++)
                foreach (float distance in new[] { 2.5f, 7f, 14f })
                {
                    rig.Dispose();
                    Fresh(seed, 16f);
                    Only(MainstreamMantisBoss.Medley, distance);
                    var shown = new List<string>();
                    GameEvents.MantisRecordShown += (who, boss, at, seconds) => shown.Add(boss);
                    rig.RunUntil(() => shown.Count > 0, 6f);
                    if (shown[0] != MainstreamMantisBoss.Original(pair.A) || shown[1] != MainstreamMantisBoss.Original(pair.B)) break;
                    played++;
                    AssertAvoidable($"{pair.A} with {pair.B}, seed {seed}, {distance} away", 14f, () => true);
                }
            Assert.Greater(played, 2);
        }

        [Test]
        public void TheSearchNoticesWhenThereIsNoWayOut()
        {
            Mantis.StartFight();
            var hit = new DamageInfo { Team = Team.Boss, Amount = 1f };
            Mantis.hazards.Spawn(new BossHazardSpec { Kind = BossHazardKind.Print, Position = new Vector2(0f, 2f), Size = new Vector2(60f, 8f), Life = 1f, Bounds = new Rect(-50f, -50f, 100f, 100f), Hit = hit });
            var solver = new DodgeSolver();
            for (float t = 0f; t < 0.5f; t += Tick) { Mantis.hazards.Tick(Tick); solver.Watch(Mantis); }
            Assert.GreaterOrEqual(solver.LongestLife(0f, -14f, 14f), 0f);
        }

        [Test]
        public void EveryBossIsInAMedley() =>
            CollectionAssert.IsSubsetOf(Covers.Where(c => c != MainstreamMantisBoss.CoverRat), MainstreamMantisBoss.Medleys.SelectMany(p => new[] { p.A, p.B }).ToList());

        // ---------------------------------------------------------------- the leaf, the contracts

        [Test]
        public void WhoCutsTheSwayingLeafIsStruckFromBehind()
        {
            Only(MainstreamMantisBoss.LeafSway, 2f);
            Assert.IsTrue(rig.RunUntil(() => Mantis.IsSwaying, 5f));
            float health = Mantis.Health, me = rig.Player.transform.position.x, before = Mantis.Position.x;
            Assert.AreEqual(HitOutcome.Guarded, Mantis.ReceiveHit(Cut("test")));
            Assert.AreEqual(health, Mantis.Health);
            Assert.Less((Mantis.Position.x - me) * (before - me), 0f, "he is on the other side");
            Assert.AreEqual(MainstreamMantisBoss.LeafStrike, Mantis.CurrentAttackId);
            Assert.AreEqual(me > Mantis.Position.x ? 1 : -1, Mantis.Facing);
        }

        [Test]
        public void WhoLeavesTheLeafAloneFindsHimOpen()
        {
            Only(MainstreamMantisBoss.LeafSway, 2f);
            rig.RunUntil(() => Mantis.IsSwaying, 5f);
            rig.RunUntil(() => Mantis.State == BossState.Attacking && !Mantis.IsSwaying, 3f);
            Assert.AreEqual(HitOutcome.Hit, rig.Hit(10f), "the hand at the tie is an opening");
            Assert.IsTrue(rig.RunUntil(() => Mantis.State == BossState.Recovering, 2f));
        }

        [Test]
        public void ALateEchoIsNoMistake()
        {
            Only(MainstreamMantisBoss.LeafSway, 2f);
            rig.RunUntil(() => Mantis.IsSwaying, 5f);
            Assert.AreEqual(HitOutcome.Hit, Mantis.ReceiveHit(Cut("test", true)));
            Assert.AreEqual(MainstreamMantisBoss.LeafSway, Mantis.CurrentAttackId);
        }

        private sealed class Slowed : MonoBehaviour, ISlowable { public int times; public void Slow(float share, float seconds) => times++; }

        [Test]
        public void ContractsSlowWhoStandsOnThemAndOneCutTearsThem()
        {
            var feet = rig.Player.gameObject.AddComponent<Slowed>();
            int torn = 0;
            GameEvents.MantisContractTorn += at => torn++;
            Only(MainstreamMantisBoss.ExclusiveDeal);
            BossHazard sheet = null;
            Assert.IsTrue(rig.RunUntil(() => (sheet = Mantis.hazards.All.FirstOrDefault(h => h.InUse && h.Spec.Kind == BossHazardKind.Contract && h.Launched)) != null, 6f));
            rig.Player.transform.position = new Vector3(sheet.Position.x + 1.8f, 0f);
            int before = feet.times;
            rig.Run(0.1f);
            Assert.AreEqual(before, feet.times, "beside it nothing happens");
            rig.Player.transform.position = new Vector3(sheet.Position.x, 0f);
            rig.Run(0.1f);
            Assert.Greater(feet.times, before);
            ((IDamageable)sheet).ReceiveHit(Cut("test"));
            Assert.IsFalse(sheet.InUse);
            Assert.AreEqual(1, torn);
        }

        // ---------------------------------------------------------------- act 5

        [Test]
        public void HisVersionsHaveTheReachAndTheRhythmOfFunkysMoves()
        {
            for (int i = 0; i < 5; i++)
            {
                var move = ScriptableObject.CreateInstance<MoveDefinition>();
                StartingMoves.Fill(move, MainstreamMantisBoss.StolenFrom[i]);
                BossAttackDefinition his = rig.Definition.FindAttack(MainstreamMantisBoss.StolenOrder[i]);
                CollectionAssert.AreEqual(move.hits.Select(h => (h.time, h.offset, h.size)), his.windows.Select(w => (w.start, w.offset, w.size)), his.id);
                Assert.AreEqual(move.startup + move.active + move.recovery, his.active, 0.001f);
                Object.DestroyImmediate(move);
            }
        }

        [TestCase(HitOutcome.Evaded, true)]
        [TestCase(HitOutcome.Hit, false)]
        public void AllFiveComeInOrderAndMissingAllLeavesHimOpen(HitOutcome outcome, bool longer)
        {
            Only(MainstreamMantisBoss.StolenOrder[0], 4f);
            var order = new List<string>();
            GameEvents.BossTelegraph += (who, id, seconds) => order.Add(id);
            // The fake player has no collider, so the answer is told to him directly.
            var answered = typeof(MainstreamMantisBoss).GetMethod("OnSwingAnswered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            rig.RunUntil(() => Mantis.CurrentAttackId == MainstreamMantisBoss.StolenOrder[2], 9f);
            answered.Invoke(Mantis, new object[] { rig.Definition.FindAttack(MainstreamMantisBoss.StolenOrder[2]), outcome });
            Assert.IsTrue(rig.RunUntil(() => Mantis.State == BossState.Recovering, 9f));
            CollectionAssert.AreEqual(MainstreamMantisBoss.StolenOrder, order);
            Assert.AreEqual(longer ? 2.8f : 1.2f, Mantis.StateDuration, 0.01f);
        }

        [Test]
        public void TheOriginalBeatsTheCopyOnlyInActFive()
        {
            float Loss(string move) { float before = Mantis.Health; Mantis.ReceiveHit(Cut(move)); return before - Mantis.Health; }
            Mantis.StartFight();
            Assert.AreEqual(10f, Loss(MoveIds.Rake), 0.01f);
            foreach (int act in new[] { 1, 2, 4 }) { rig.RunUntil(() => Mantis.Act == act && Mantis.State != BossState.PhaseTransition, 10f); rig.Hit(9000f); }
            Assert.IsTrue(rig.RunUntil(() => Mantis.Act == MainstreamMantisBoss.CoverAct && Mantis.State != BossState.PhaseTransition, 10f));
            Assert.AreEqual(12.5f, Loss(MoveIds.Rake), 0.01f);
            Assert.AreEqual(10f, Loss("test"), 0.01f);
        }
    }
}

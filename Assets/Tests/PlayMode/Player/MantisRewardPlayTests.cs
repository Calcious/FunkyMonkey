using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>What Funky learned from Mainstream Mantis, in play: every move, Stand Still wherever the boss stands, Greatest Hits, the Gold Record.</summary>
    public class MantisRewardPlayTests
    {
        private sealed class Foe : MonoBehaviour, IDamageable, IFoe
        {
            public readonly List<DamageInfo> Hits = new List<DamageInfo>();
            public readonly List<float> When = new List<float>();
            public bool Ready = true, Alive = true;
            public Team Team => Team.Boss;
            public bool IsAlive => Alive;
            public bool IsCommitted => false;
            public float StaggerShare => 0f;
            public bool CanBeRemixed => Ready;
            public HitOutcome ReceiveHit(in DamageInfo hit) { Hits.Add(hit); When.Add(Time.time); return HitOutcome.Hit; }
        }

        private readonly List<GameObject> spawned = new List<GameObject>();
        private PlayerController player;
        private ScriptedPlayerInput input;
        private Foe foe;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return EmptyStage.Clear();
            SharedState.DropTestHandlers();
            Block("Floor", 8, new Vector2(0f, -0.5f), new Vector2(60f, 1f));
            var go = new GameObject("Player");
            spawned.Add(go);
            go.transform.position = new Vector3(0f, 0.02f);
            player = PlayerFactory.Configure(go, null, null);
            player.CriticalRoll = player.EchoRoll = () => 1f;
            player.Flow.Roll = () => 0.99f;   // no Refrain by chance
            player.Input = input = new ScriptedPlayerInput();
            foe = Block("Boss", 10, new Vector2(2f, 1f), new Vector2(1f, 2f)).AddComponent<Foe>();
            yield return Until(() => player.State == PlayerState.Grounded, 1f, "he stands");
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            foreach (GameObject go in spawned) if (go != null) Object.DestroyImmediate(go);
            spawned.Clear();
            SharedState.DropTestHandlers();
        }

        private GameObject Block(string name, int layer, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name) { layer = layer };
            go.transform.position = position;
            go.AddComponent<BoxCollider2D>().size = size;
            spawned.Add(go);
            return go;
        }

        private static IEnumerator Until(Func<bool> done, float limit, string what)
        {
            float end = Time.time + limit;
            while (!done()) { if (Time.time > end) Assert.Fail("Timed out: " + what); yield return null; }
        }

        private void PutFoe(float x, float y = 1f) { foe.transform.position = new Vector3(x, y); Physics2D.SyncTransforms(); }

        private HitOutcome Blow() => player.Vitals.ReceiveHit(new DamageInfo { AttackId = "blow", Team = Team.Boss, Amount = 20f, Stagger = 60f, Direction = Vector2.left, Knockback = 2f, Point = player.transform.position });

        // ---------- The ten moves ----------

        [UnityTest]
        public IEnumerator EveryBlowOfTheTenMovesLands([ValueSource(nameof(Sets))] string set, [Values(1f, -1f)] float side)
        {
            string[] moves = MoveIds.SetOf(set);
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])moves.Clone() }, out string error), error);
            PutFoe(1.6f * side);
            player.Face(side);
            var begun = new List<string>();
            GameEvents.PlayerAttackStarted += (who, id, slot) => begun.Add(id);
            for (int i = 0; i < 5; i++)
            {
                foe.Hits.Clear();
                float before = Time.time;
                while (begun.Count <= i && Time.time < before + 1.5f) { input.PressAttack(); yield return null; }
                Assert.AreEqual(moves[i], begun[i]);
                yield return Until(() => player.State != PlayerState.Attacking || foe.Hits.Count >= player.library.Find(moves[i]).hits.Count, 2f, moves[i]);
                yield return null;
                Assert.AreEqual(player.library.Find(moves[i]).hits.Count, foe.Hits.Count(h => h.AttackId == moves[i]), moves[i] + " lands every blow");
                Assert.IsTrue(foe.Hits.All(h => h.Direction.x == side), moves[i]);
            }
        }
        public static IEnumerable<string> Sets() => new[] { BossIds.MainstreamMantis, MoveIds.TrueStyle };

        [UnityTest]
        public IEnumerator SwarmHangsInTheAirAndCanBeSteered()
        {
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = new[] { MoveIds.QuickDraw, MoveIds.Rake, MoveIds.BananaBoogie, MoveIds.SwarmRemix, MoveIds.Execution } }, out _));
            PutFoe(20f);
            string now = null;
            GameEvents.PlayerAttackStarted += (who, id, slot) => now = id;
            float limit = Time.time + 6f;
            while (now != MoveIds.SwarmRemix && Time.time < limit) { input.PressAttack(); yield return null; }
            float x = player.transform.position.x, top = 0f;
            input.Move = Vector2.left;
            while (player.CurrentMoveId == MoveIds.SwarmRemix) { top = Mathf.Max(top, player.transform.position.y); yield return null; }
            input.Move = Vector2.zero;
            Assert.Greater(top, 0.4f);
            Assert.Less(player.transform.position.x, x - 2f);
        }

        // ---------- Stillness and Royalties ----------

        [UnityTest]
        public IEnumerator AMomentOfCalmMakesTheWholeComboStronger()
        {
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.Mantis.Clone() }, out _));
            PutFoe(1.6f);
            yield return new WaitForSeconds(1.1f);
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 1, 1f, "the Opener");
            Assert.AreEqual(30, player.StillnessBonus);
            float calm = foe.Hits[0].Amount;
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 2, 1f, "the Groove");
            Assert.AreEqual(30, player.StillnessBonus, "until the combo ends");
            yield return Until(() => player.State == PlayerState.Grounded, 2f, "he stands");
            yield return new WaitForSeconds(0.75f);   // the combo is over, but not yet a second of calm
            Assert.AreEqual(0, player.StillnessBonus);
            foe.Hits.Clear();
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 1, 1f, "another Opener");
            float own = player.library.Find(MoveIds.SignHereRemix).hits[0].damage;
            Assert.AreEqual(own * 0.3f, calm - foe.Hits[0].Amount, 0.05f);
        }

        [UnityTest]
        public IEnumerator RoyaltiesPayOnlyForThreeTeachers()
        {
            IEnumerator One(string[] moves)
            {
                Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = moves }, out _));
                yield return Until(() => player.State == PlayerState.Grounded, 2f, "he stands");
                yield return new WaitForSeconds(0.8f);
                foe.Hits.Clear();
                input.PressAttack();
                yield return Until(() => foe.Hits.Count == 1, 1f, "the Opener");
            }
            PutFoe(1.6f);
            player.ApplyRelics(Relics.Total(new[] { RelicIds.Royalties }));
            yield return One(new[] { MoveIds.QuickDraw, MoveIds.IronCleaveRemix, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.ApocalypseRemix });
            Assert.AreEqual(8f, foe.Hits[0].Amount, 0.05f);
            yield return One(new[] { MoveIds.QuickDraw, MoveIds.IronCleaveRemix, MoveIds.BrokenChordRemix, MoveIds.StarSpinRemix, MoveIds.Execution });
            Assert.AreEqual(8f * 1.15f, foe.Hits[0].Amount, 0.05f);
        }

        // ---------- Stand Still ----------

        private struct Slip { public bool Happened, Moved; public Vector2 From, To; }

        private IEnumerator StandStill(Action<Slip> done, float blowAt = 0.15f)
        {
            player.EquipMoveTech(MoveTechIds.StandStill);
            var slip = new Slip();
            GameEvents.StoodStill += (who, from, to, way, moved) => slip = new Slip { Happened = true, Moved = moved, From = from, To = to };
            yield return null;
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f, "he freezes");
            yield return new WaitForSeconds(blowAt);
            float health = player.Vitals.Health;
            HitOutcome outcome = Blow();
            for (int i = 0; i < 3; i++) yield return new WaitForFixedUpdate();
            if (slip.Happened)
            {
                Assert.AreEqual(HitOutcome.Evaded, outcome, "nothing is parried");
                Assert.AreEqual(health, player.Vitals.Health);
                Assert.AreNotEqual(HitOutcome.Hit, Blow(), "he is safe for a moment");
                Assert.IsFalse(Buried(), "never inside something solid");
            }
            done(slip);
        }

        private bool Buried()
        {
            Bounds b = player.bodyCollider.bounds;
            return Physics2D.OverlapBox(b.center, (Vector2)b.size * 0.96f, 0f, 1 << 8) != null;
        }

        [UnityTest]
        public IEnumerator ABlowCutsALeafAndHeStrikesFromBehind([Values(2f, -2f)] float x)
        {
            PutFoe(x);
            player.Face(x);
            Slip slip = default;
            yield return StandStill(s => slip = s);
            Assert.IsTrue(slip.Moved);
            Assert.Greater(player.transform.position.x * Mathf.Sign(x), Mathf.Abs(x) + 1f, "behind him");
            Assert.AreEqual(-Mathf.Sign(x), player.Facing, "and looking at him");
            yield return Until(() => foe.Hits.Count == 1, 0.5f, "the strike");
            Assert.AreEqual(player.standStill.strike.damage * 1.05f, foe.Hits[0].Amount, 0.01f, "with the bonus of his starting moves");
            Assert.AreEqual(MoveTechIds.StandStill, foe.Hits[0].AttackId);
            yield return Until(() => player.State == PlayerState.Grounded, 1f, "it ends");
            Assert.AreEqual(1, foe.Hits.Count);
            input.PressMoveTech();
            yield return new WaitForSeconds(0.2f);
            Assert.AreNotEqual(PlayerState.MoveTech, player.State, "then it rests");
        }

        [UnityTest]
        public IEnumerator WithTheBossAtTheWallHeStaysOnThisSideOfIt([Values(0.6f, 1.2f, 1.6f)] float gap)
        {
            PutFoe(3f);
            Block("Wall", 8, new Vector2(3.5f + gap + 0.5f, 5f), new Vector2(1f, 12f));
            Slip slip = default;
            yield return StandStill(s => slip = s);
            Assert.IsTrue(slip.Happened);
            Assert.Less(player.transform.position.x, 3.5f + gap, "not in the wall and not beyond it");
            yield return Until(() => foe.Hits.Count == 1, 0.5f, "he strikes all the same");
        }

        [UnityTest]
        public IEnumerator AWallBetweenThemIsNeverCrossed()
        {
            PutFoe(4f);
            Block("Wall", 8, new Vector2(2f, 5f), new Vector2(0.5f, 12f));
            Slip slip = default;
            yield return StandStill(s => slip = s);
            Assert.IsTrue(slip.Happened);
            Assert.IsFalse(slip.Moved);
            Assert.Less(player.transform.position.x, 1.75f);
        }

        [UnityTest]
        public IEnumerator BesideAnAbyssHeComesOutWhereThereIsFloor()
        {
            spawned[0].transform.position = new Vector3(-27f, -0.5f);   // the floor ends at x = 3
            PutFoe(2.4f);
            Physics2D.SyncTransforms();
            Slip slip = default;
            yield return StandStill(s => slip = s);
            Assert.IsTrue(slip.Happened);
            Assert.Less(player.transform.position.x, 3f);
            yield return new WaitForSeconds(0.8f);
            Assert.Greater(player.transform.position.y, -0.2f, "he still stands");
        }

        [UnityTest]
        public IEnumerator OnAPlatformHeStaysOnThePlatform()
        {
            Block("Platform", 11, new Vector2(3f, 3f), new Vector2(4f, 0.4f));   // from 1 to 5, top at 3.2
            PutFoe(3f, 4.2f);
            Slip slip = default;
            yield return StandStill(s => slip = s);
            Assert.IsTrue(slip.Moved, "from the floor up to him");
            Assert.AreEqual(3.2f, slip.To.y, 0.1f);
            Assert.That(slip.To.x, Is.InRange(1.2f, 4.8f));
            yield return new WaitForSeconds(0.3f);
            Assert.Greater(player.transform.position.y, 3f);
        }

        [UnityTest]
        public IEnumerator ABossInTheAirIsStruckInTheAir()
        {
            PutFoe(2f, 5f);
            Slip slip = default;
            yield return StandStill(s => slip = s);
            Assert.IsTrue(slip.Moved);
            Assert.Greater(slip.To.y, 3f);
            yield return Until(() => foe.Hits.Count == 1, 0.5f, "the strike");
            Assert.IsTrue(foe.Hits[0].Airborne);
            yield return Until(() => player.State == PlayerState.Grounded, 2f, "and he comes down");
        }

        [UnityTest]
        public IEnumerator WithNobodyToStrikeHeIsOnlyUnharmed()
        {
            foe.Ready = false;
            Slip slip = default;
            yield return StandStill(s => slip = s);
            Assert.IsTrue(slip.Happened);
            Assert.IsFalse(slip.Moved);
            yield return Until(() => player.State == PlayerState.Grounded, 1f, "it ends");
            Assert.IsEmpty(foe.Hits);
        }

        [UnityTest]
        public IEnumerator TooLateIsTooLate()
        {
            Slip slip = default;
            yield return StandStill(s => slip = s, 0.42f);
            Assert.IsFalse(slip.Happened);
            Assert.Less(player.Vitals.Health, player.Vitals.maxHealth);
            yield return Until(() => player.State == PlayerState.Grounded, 2f, "he recovers");
        }

        // ---------- Greatest Hits ----------

        [UnityTest]
        public IEnumerator GreatestHitsPlaysOneBeatOfEachRival()
        {
            player.RemixCinematics = false;
            player.EquipRemixAttack(RemixAttacks.GreatestHits);
            player.FillRemixMeter();
            var styles = new List<string>();
            GameEvents.EncoreBeat += (who, boss, at) => styles.Add(boss);
            input.PressRemix();
            yield return Until(() => foe.Hits.Count == 3, 3f, "the first beats");
            foe.Ready = false;
            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(3, foe.Hits.Count, "it waits while he is out of reach");
            foe.Ready = true;
            yield return Until(() => foe.Hits.Count == 9, 3f, "the rest");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(9, foe.Hits.Count);
            CollectionAssert.AreEqual(BossIds.Standard, styles);
            for (int i = 1; i < 9; i++) Assert.AreEqual(RemixAttacks.HitDamage, foe.Hits[i].Amount, 0.01f);
            Assert.IsTrue(foe.Hits.All(h => h.Remix));
            Assert.AreEqual(0f, player.RemixMeter, 0.02f, "it does not pay for the next one");
        }

        // ---------- The Gold Record ----------

        [UnityTest]
        public IEnumerator TheGoldRecordChartsThreeTimes([Values(5f, -5f, 1.4f)] float x)
        {
            player.EquipOffHand(OffHands.GoldRecord);
            PutFoe(x);
            player.Face(x);
            int bursts = 0;
            GameEvents.OffHandBurst += (id, at) => bursts++;
            input.PressOffHand();
            yield return Until(() => foe.Hits.Count == 3, 3f, "three hits");
            Assert.AreEqual(1, bursts);
            Assert.AreEqual(0, player.InTheAir);
            Assert.IsTrue(foe.Hits.All(h => h.Thrown && h.AttackId == OffHands.GoldRecord));
            Assert.Greater(foe.When[1] - foe.When[0], OffHands.RicochetSeconds * 0.9f);
        }

        [UnityTest]
        public IEnumerator TheGoldRecordComesBackEvenWithAWallBehindHim()
        {
            player.EquipOffHand(OffHands.GoldRecord);
            PutFoe(4f);
            Block("Wall", 8, new Vector2(-2f, 5f), new Vector2(1f, 12f));
            Block("Ceiling", 8, new Vector2(0f, 4f), new Vector2(30f, 1f));
            input.PressOffHand();
            yield return Until(() => foe.Hits.Count == 3, 4f, "three hits");
        }

        [UnityTest]
        public IEnumerator TheGoldRecordEndsAtAWallOrWithoutABoss()
        {
            player.EquipOffHand(OffHands.GoldRecord);
            PutFoe(-20f);
            Block("Wall", 8, new Vector2(6f, 5f), new Vector2(1f, 12f));
            player.Face(1f);
            input.PressOffHand();
            yield return Until(() => player.InTheAir == 1, 1f, "it flies");
            yield return Until(() => player.InTheAir == 0, 1f, "it breaks on the wall");
            Assert.IsEmpty(foe.Hits);
        }
    }
}

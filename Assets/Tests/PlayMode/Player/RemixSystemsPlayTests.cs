using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>Funky's balance and his Remix Attacks, in play.</summary>
    public class RemixSystemsPlayTests
    {
        /// <summary>A target that can be the victim of a Remix Attack.</summary>
        private sealed class Foe : MonoBehaviour, IDamageable, IFoe, IStaggerable
        {
            public readonly List<DamageInfo> Hits = new List<DamageInfo>();
            public bool Ready = true;
            public Team Team => Team.Boss;
            public bool IsAlive => true;
            public bool IsCommitted => false;
            public float StaggerShare => 0f;
            public bool CanBeRemixed => Ready;
            public bool IsStaggered { get; set; }
            public void Unbalance(float amount) { }
            public HitOutcome ReceiveHit(in DamageInfo hit) { Hits.Add(hit); return HitOutcome.Hit; }
        }

        private readonly List<GameObject> spawned = new List<GameObject>();
        private PlayerController player;
        private ScriptedPlayerInput input;
        private Foe foe;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            GameEvents.ResetAll();
            Block("Floor", 8, new Vector2(0f, -0.5f), new Vector2(60f, 1f));
            var go = new GameObject("Player");
            spawned.Add(go);
            go.transform.position = new Vector3(0f, 0.02f);
            player = PlayerFactory.Configure(go, null, null);
            player.CriticalRoll = player.EchoRoll = () => 1f;
            player.Input = input = new ScriptedPlayerInput();
            foe = Block("Boss", 10, new Vector2(4f, 1f), new Vector2(1f, 2f)).AddComponent<Foe>();
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in spawned) if (go != null) Object.DestroyImmediate(go);
            spawned.Clear();
            GameEvents.ResetAll();
            Assert.IsFalse(RemixPerformance.Playing);
            Assert.AreEqual(1f, Time.timeScale, "the clock runs again");
        }

        private GameObject Block(string name, int layer, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name) { layer = layer };
            go.transform.position = position;
            go.AddComponent<BoxCollider2D>().size = size;
            spawned.Add(go);
            return go;
        }

        private static IEnumerator Until(Func<bool> done, float limit)
        {
            float end = Time.realtimeSinceStartup + limit;
            while (!done()) { if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out"); yield return null; }
        }

        private HitOutcome Blow(float stagger, bool floors = false, bool stage = false) => player.Vitals.ReceiveHit(new DamageInfo
        {
            AttackId = "blow", Team = Team.Boss, Amount = 5f, Stagger = stagger, Floors = floors, FromStage = stage, Direction = Vector2.left, Point = player.transform.position
        });

        [UnityTest]
        public IEnumerator BlowsAddUpUntilHeIsStaggeredThenHeIsSafeForAWhile()
        {
            float told = 0f;
            GameEvents.PlayerStaggered += (who, seconds) => told = seconds;
            Blow(60f);
            Assert.AreEqual(0.6f, player.Vitals.BalanceLost, 0.01f);
            Assert.AreNotEqual(PlayerState.Staggered, player.State);
            yield return new WaitForSeconds(0.9f);
            Blow(60f);
            Assert.AreEqual(PlayerState.Staggered, player.State);
            Assert.AreEqual(1.4f, told, 1e-4f);
            input.PressAttack();
            input.PressMoveTech();
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(PlayerState.Staggered, player.State, "nothing gets him out early");
            yield return Until(() => player.State == PlayerState.Grounded, 1.5f);
            Blow(0f, true);
            Assert.AreNotEqual(PlayerState.Staggered, player.State, "not twice in a row");
            Assert.AreEqual(0f, player.Vitals.BalanceLost);
        }

        [UnityTest]
        public IEnumerator TheBiggestBlowsFloorHimAtOnceAndBalanceComesBack()
        {
            Blow(40f, false, true);
            Assert.AreEqual(0.2f, player.Vitals.BalanceLost, 0.01f, "traps count half");
            yield return new WaitForSeconds(3.4f);
            Assert.AreEqual(0f, player.Vitals.BalanceLost, 0.01f);
            Blow(1f, true);
            Assert.AreEqual(PlayerState.Staggered, player.State);
            player.Vitals.RefillForEncounter();
        }

        [UnityTest]
        public IEnumerator SteadyFeetSoftenBlowsButKeepHimDownLonger()
        {
            player.ApplyRelics(Relics.Total(new[] { RelicIds.SteadyFeet }));
            float told = 0f;
            GameEvents.PlayerStaggered += (who, seconds) => told = seconds;
            Blow(100f);
            Assert.AreEqual(0.75f, player.Vitals.BalanceLost, 0.01f);
            yield return new WaitForSeconds(0.9f);
            Blow(1f, true);
            Assert.AreEqual(1.4f * 1.25f, told, 1e-3f);
        }

        [UnityTest]
        public IEnumerator ASecondBlowDoesNotEndAStaggerEarly()
        {
            Blow(1f, true);
            yield return new WaitForSeconds(0.95f);
            Assert.AreEqual(HitOutcome.Hit, Blow(1f), "he is no longer safe");
            Assert.AreEqual(PlayerState.Staggered, player.State);
            yield return new WaitForSeconds(0.32f);
            Assert.AreEqual(PlayerState.Staggered, player.State, "a flinch would be over by now");
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
        }

        [UnityTest]
        public IEnumerator NothingHurtsHimOnceARemixAttackHasBegun()
        {
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            player.FillRemixMeter();
            input.PressRemix();
            yield return Until(() => player.RemixMeter == 0f, 1f);
            Assert.AreNotEqual(HitOutcome.Hit, Blow(1f, true));
            Object.FindFirstObjectByType<RemixPerformance>().Skip();
            yield return Until(() => !RemixPerformance.Playing, 4f);
        }

        [UnityTest]
        public IEnumerator AStolenFlaskNeverMakesFourOfThree()
        {
            player.Vitals.LoseFlask(Vector2.zero);
            Assert.IsTrue(player.Vitals.RefillFlask());
            player.Vitals.ReturnFlask(Vector2.zero);
            Assert.AreEqual(3, player.Vitals.Flasks);
            yield break;
        }

        [UnityTest]
        public IEnumerator WithoutAFullMeterNothingHappens()
        {
            int denied = 0;
            GameEvents.RemixAttackDenied += who => denied++;
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            input.PressRemix();
            yield return Until(() => denied == 1, 1f);
            Assert.IsFalse(RemixPerformance.Playing);
            player.FillRemixMeter();
            foe.Ready = false;
            input.PressRemix();
            yield return Until(() => denied == 2, 1f);
            Assert.AreEqual(1f, player.RemixMeter, "the meter is not wasted");
        }

        [UnityTest]
        public IEnumerator HitsFillTheMeterAndDamageDrainsIt()
        {
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            foe.transform.position = new Vector3(1.5f, 1f);
            Physics2D.SyncTransforms();
            input.PressAttack();
            yield return Until(() => foe.Hits.Count > 0, 1f);
            float gained = player.RemixMeter;
            Assert.AreEqual(foe.Hits[0].Amount / RemixAttacks.DamagePerPoint / 100f, gained, 1e-3f);
            player.Vitals.ReceiveHit(new DamageInfo { AttackId = "blow", Team = Team.Boss, Amount = 2f });
            Assert.AreEqual(Mathf.Max(0f, gained - 2f * RemixAttacks.LostPerDamage / 100f), player.RemixMeter, 1e-3f);
        }

        [UnityTest]
        public IEnumerator TheSceneStopsTheWorldAndCanBeSkipped()
        {
            player.EquipRemixAttack(RemixAttacks.LastWord);
            player.FillRemixMeter();
            float announced = 0f;
            bool ended = false;
            GameEvents.RemixAttackStarted += (who, id, seconds, scene) => announced = scene ? seconds : -1f;
            GameEvents.RemixAttackEnded += (who, id) => ended = true;
            input.PressRemix();
            yield return Until(() => RemixPerformance.Playing, 1f);
            Assert.AreEqual(RemixPerformance.CinematicImpact, announced);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsEmpty(foe.Hits);
            yield return new WaitForSecondsRealtime(0.6f);
            float before = Time.realtimeSinceStartup;
            input.PressAttack();
            yield return Until(() => ended, 1.5f);
            Assert.Less(Time.realtimeSinceStartup - before, 1.2f, "skipping saves the rest of the scene");
            Assert.AreEqual(1, foe.Hits.Count);
            Assert.IsTrue(foe.Hits[0].Remix);
            Assert.AreEqual(RemixAttacks.Damage, foe.Hits[0].Amount, 0.01f);
            Assert.AreEqual(100f, foe.Hits[0].Stagger, 0.01f);
            Assert.AreEqual(0f, player.RemixMeter, 0.05f);
        }

        [UnityTest]
        public IEnumerator WithoutScenesItDoesTheSameInAMoment()
        {
            player.RemixCinematics = false;
            player.ApplyRelics(Relics.Total(new[] { RelicIds.RemixPower }));
            player.EquipRemixAttack(RemixAttacks.Unplugged);
            player.FillRemixMeter();
            float start = Time.realtimeSinceStartup;
            input.PressRemix();
            yield return Until(() => foe.Hits.Count == 1, 1.5f);
            Assert.Less(Time.realtimeSinceStartup - start, 1f);
            Assert.AreEqual(270f, foe.Hits[0].Amount, 0.01f, "half again with the relic");
            yield return Until(() => foe.Hits.Count == 2, 3f);
            Assert.AreEqual(270f * RemixAttacks.ScreamShare, foe.Hits[1].Amount, 0.01f, "the scream comes back");
        }

        [UnityTest]
        public IEnumerator RiskyRecoveryPaysOneFlaskPerStagger()
        {
            player.ApplyRelics(Relics.Total(new[] { RelicIds.RiskyRecovery }));
            float health = player.Vitals.Health;
            Blow(0f);
            Assert.AreEqual(health - 10f, player.Vitals.Health, 0.01f, "double damage");
            player.Vitals.LoseFlask(Vector2.zero);
            player.Vitals.LoseFlask(Vector2.zero);
            foe.transform.position = new Vector3(1.5f, 1f);
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(0.6f);
            player.GetComponent<Rigidbody2D>().position = new Vector2(0f, player.transform.position.y);
            player.Face(1f);
            yield return new WaitForFixedUpdate();
            input.PressAttack();
            yield return Until(() => foe.Hits.Count > 0, 1f);
            int flasks = player.Vitals.Flasks;
            foe.IsStaggered = true;
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(flasks + 1, player.Vitals.Flasks);
        }

        [UnityTest]
        public IEnumerator ScurryRunsThreeTimesInARow()
        {
            player.EquipMoveTech(MoveTechIds.Scurry);
            int used = 0;
            GameEvents.MoveTechUsed += (who, id) => used++;
            float from = player.transform.position.x;
            foe.transform.position = new Vector3(-20f, 1f);
            input.Move = Vector2.right;
            for (float t = 0f; t < 1f; t += Time.deltaTime) { input.PressMoveTech(); yield return null; }
            Assert.AreEqual(3, used, "three charges, then a rest");
            Assert.Greater(player.transform.position.x - from, 6f);
        }

        [UnityTest]
        public IEnumerator RatComboLandsEveryHit()
        {
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.PunkRat.Clone() }, out string error), error);
            foe.transform.position = new Vector3(2.5f, 1f);
            Physics2D.SyncTransforms();
            var used = new List<string>();
            GameEvents.PlayerAttackStarted += (who, id, slot) => used.Add(id);
            float end = Time.time + 9f;
            while (used.Count < 5 && Time.time < end) { input.PressAttack(); yield return null; }
            CollectionAssert.AreEqual(MoveIds.PunkRat, used.GetRange(0, 5));
            yield return new WaitForSeconds(1.2f);
            foreach (string id in MoveIds.PunkRat)
                Assert.AreEqual(player.library.Find(id).hits.Count, foe.Hits.FindAll(h => h.AttackId == id).Count, id);
        }
    }
}

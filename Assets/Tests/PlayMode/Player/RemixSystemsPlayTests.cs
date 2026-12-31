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
            yield return EmptyStage.Clear();
            SharedState.DropTestHandlers();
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
            SharedState.DropTestHandlers();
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
            yield return Until(() => !RemixPerformance.Playing, 8f);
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

        private void Hurt(float amount, bool stage = false) => player.Vitals.ReceiveHit(new DamageInfo { AttackId = "blow", Team = Team.Boss, Amount = amount, Stagger = 200f, FromStage = stage, Point = player.transform.position });

        [UnityTest]
        public IEnumerator AFullMeterIsLockedUntilHePlaysIt([Values(false, true)] bool fromTheStage)
        {
            int calls = 0;
            GameEvents.RemixMeterReady += who => calls++;
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            player.FillRemixMeter();
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(1, calls);
            for (int i = 0; i < 2; i++)
            {
                float health = player.Vitals.Health;
                Hurt(20f, fromTheStage);
                Assert.Less(player.Vitals.Health, health, "it did hurt");
                Assert.AreEqual(1f, player.RemixMeter, "a blow takes nothing");
                yield return Until(() => (player.State == PlayerState.Grounded || player.State == PlayerState.Airborne) && !player.Vitals.IsInvulnerable, 5f);
            }
            foe.Ready = false;
            input.PressRemix();
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(1f, player.RemixMeter, "a refused press takes nothing");
            Assert.AreEqual(1, calls, "it calls once per filling, never again after a blow");
            foe.Ready = true;
            player.RemixCinematics = false;
            input.PressRemix();
            yield return Until(() => RemixPerformance.Playing, 1f);
            Assert.AreEqual(0f, player.RemixMeter, "playing it empties it");
            yield return Until(() => !RemixPerformance.Playing, 3f);
            player.FillRemixMeter();
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(2, calls, "and the next filling calls again");
        }

        [UnityTest]
        public IEnumerator BelowFullABlowLowersTheMeter()
        {
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            player.FillRemixMeter(0.99f);
            Hurt(20f);
            Assert.AreEqual(0.99f - 20f * RemixAttacks.LostPerDamage / 100f, player.RemixMeter, 1e-3f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheLastPointWinsAgainstABlowInTheSameStep([Values(false, true)] bool blowFirst)
        {
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            player.FillRemixMeter(0.98f);
            yield return new WaitForFixedUpdate();
            if (blowFirst) Hurt(20f);
            player.FillRemixMeter(0.03f);
            if (!blowFirst) Hurt(20f);
            Assert.AreEqual(1f, player.RemixMeter);
        }

        [UnityTest]
        public IEnumerator ABlowOfAnEarlierStepIsNotForgiven()
        {
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            player.FillRemixMeter(0.98f);
            Hurt(20f);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            player.FillRemixMeter(0.03f);
            Assert.AreEqual(0.89f, player.RemixMeter, 1e-3f);
        }

        [Test]
        public void ManySmallSharesReachExactlyFull()
        {
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            for (int i = 0; i < 300; i++) player.FillRemixMeter(1f / 300f);
            Assert.AreEqual(1f, player.RemixMeter);
        }

        [UnityTest, Category("Quiet")]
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

        [UnityTest, Category("Quiet")]
        public IEnumerator WithoutScenesItDoesTheSameInAMoment()
        {
            player.RemixCinematics = false;
            player.ApplyRelics(Relics.Total(new[] { RelicIds.RemixPower }));
            player.EquipRemixAttack(RemixAttacks.Unplugged);
            player.FillRemixMeter();
            float start = Time.realtimeSinceStartup;
            input.PressRemix();
            yield return Until(() => foe.Hits.Count == 1, 1.5f);
            Assert.Less(Time.realtimeSinceStartup - start, 1.4f, "about 0.85 s, plus slow frames");
            Assert.AreEqual(675f, foe.Hits[0].Amount, 0.01f, "half again with the relic");
            yield return Until(() => foe.Hits.Count == 2, 3f);
            Assert.AreEqual(675f * RemixAttacks.ScreamShare, foe.Hits[1].Amount, 0.01f, "the scream comes back");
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

        private void MoveFoe(float x, float y = 1f)
        {
            foe.transform.position = new Vector3(x, y);
            Physics2D.SyncTransforms();
        }

        private void Wear(string[] moves) => Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])moves.Clone() }, out string error), error);

        [UnityTest]
        public IEnumerator ScurryRunsThreeTimesInARow()
        {
            player.EquipMoveTech(MoveTechIds.Scurry);
            int used = 0, again = 0;
            GameEvents.MoveTechUsed += (who, id) => { used++; if (player.MoveTechGoesOn) again++; };
            float from = player.transform.position.x;
            MoveFoe(-20f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f);
            yield return Until(() => player.State != PlayerState.MoveTech, 2f);
            Assert.AreEqual(3, used, "every bolt is seen and heard");
            Assert.AreEqual(2, again, "but it is one use");
            Assert.That(player.transform.position.x - from, Is.InRange(7.9f, 9.5f));
            Assert.Less(player.MoveTech.Ready, 0.5f);
            input.PressMoveTech();
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(3, used, "then it needs a rest");
        }

        [UnityTest]
        public IEnumerator ScurryFollowsTheStickAndAnAttackEndsIt()
        {
            player.EquipMoveTech(MoveTechIds.Scurry);
            int used = 0;
            GameEvents.MoveTechUsed += (who, id) => { if (++used == 1) input.Move = Vector2.left; };
            MoveFoe(-20f);
            input.PressMoveTech();
            yield return Until(() => used == 2, 1f);
            Assert.AreEqual(-1f, player.Facing);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.3f);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(2, used, "the third bolt never comes");
        }

        [UnityTest]
        public IEnumerator ScurryKeepsItsHeightAndEndsWhenControlIsTaken()
        {
            player.EquipMoveTech(MoveTechIds.Scurry);
            MoveFoe(-20f);
            input.PressJump();
            yield return new WaitForSeconds(0.2f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f);
            yield return new WaitForFixedUpdate();
            float height = player.GetComponent<Rigidbody2D>().position.y;
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(height, player.GetComponent<Rigidbody2D>().position.y, 0.1f);
            player.SetControlEnabled(false);
            Assert.IsFalse(player.MoveTech.IsActive);
            Assert.AreEqual(PlayerState.Locked, player.State);
            Assert.AreEqual(0f, player.MoveTech.Ready, 0.01f);
            player.SetControlEnabled(true);
        }

        [UnityTest]
        public IEnumerator ABlowEndsScurry()
        {
            player.EquipMoveTech(MoveTechIds.Scurry);
            MoveFoe(-20f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f);
            yield return Until(() => !player.Vitals.IsEvading, 1f);
            Assert.AreEqual(HitOutcome.Hit, Blow(0f));
            Assert.IsFalse(player.MoveTech.IsActive);
            Assert.AreEqual(PlayerState.Hurt, player.State);
        }

        [UnityTest]
        public IEnumerator OneScurryIsOnePerfectDodgeAtMost()
        {
            player.EquipMoveTech(MoveTechIds.Scurry);
            var host = new GameObject("Tracker");
            spawned.Add(host);
            DuelTracker tracker = host.AddComponent<DuelTracker>();
            GameEvents.EncounterStateChanged?.Invoke(BossIds.EmoOwl, EncounterState.Intro);
            GameEvents.EncounterStateChanged?.Invoke(BossIds.EmoOwl, EncounterState.Fighting);
            int bolts = 0;
            GameEvents.MoveTechUsed += (who, id) =>
            {
                bolts++;
                GameEvents.HitResolved?.Invoke(new DamageInfo { Team = Team.Boss, Amount = 5f }, HitOutcome.Evaded, player.gameObject);
            };
            MoveFoe(-20f);
            input.PressMoveTech();
            yield return Until(() => bolts == 3, 2f);
            Assert.AreEqual(1, tracker.Current.perfectDodges);
        }

        [UnityTest]
        public IEnumerator ShadowGlidePassesThroughTheBoss()
        {
            player.EquipMoveTech(MoveTechIds.ShadowGlide);
            MoveFoe(3f);
            input.Move = new Vector2(1f, 1f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f);
            Assert.AreEqual(HitOutcome.Evaded, Blow(10f));
            yield return Until(() => player.State != PlayerState.MoveTech, 1f);
            Assert.That(player.transform.position.x, Is.InRange(5.7f, 7.2f));
            Assert.That(player.transform.position.y, Is.InRange(2.3f, 3.4f));
            Assert.AreEqual(1f, player.Facing);
        }

        // ---------- Emo Owl ----------

        [UnityTest]
        public IEnumerator OwlComboLandsEveryHit()
        {
            Wear(MoveIds.EmoOwl);
            MoveFoe(1.8f);
            var used = new List<string>();
            GameEvents.PlayerAttackStarted += (who, id, slot) => used.Add(id);
            float end = Time.time + 9f;
            while (used.Count < 5 && Time.time < end) { input.PressAttack(); yield return null; }
            CollectionAssert.AreEqual(MoveIds.EmoOwl, used.GetRange(0, 5));
            yield return new WaitForSeconds(1.2f);
            foreach (string id in MoveIds.EmoOwl)
                Assert.AreEqual(player.library.Find(id).hits.Count, foe.Hits.FindAll(h => h.AttackId == id).Count, id);
        }

        [UnityTest]
        public IEnumerator SilentWingCutsWhereHeWentThrough()
        {
            Wear(MoveIds.EmoOwl);
            MoveFoe(1.8f);
            input.PressAttack();
            yield return Until(() => player.transform.position.x > 2.9f, 1f);
            Assert.IsEmpty(foe.Hits, "not a sound yet");
            yield return Until(() => foe.Hits.Count == 1, 1f);
            Assert.Greater(player.transform.position.x, 2.4f, "he is behind him");
            Assert.AreEqual(1f, foe.Hits[0].Direction.x, "the cut goes the way he went");
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(1, foe.Hits.Count);
            Assert.AreEqual(-1f, player.Facing, "he has turned to him");
        }

        [UnityTest]
        public IEnumerator TheLateCutComesEvenIfHeHasMovedOn()
        {
            Wear(MoveIds.EmoOwl);
            player.EquipMoveTech(MoveTechIds.ShadowGlide);
            MoveFoe(1.8f);
            input.PressAttack();
            yield return Until(() => player.transform.position.x > 2.9f, 1f);
            yield return new WaitForSeconds(0.06f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 0.2f);
            Assert.AreEqual(1, player.CutsToCome);
            Assert.AreEqual(ComboSlot.Groove, player.NextSlot, "the move counts, its cut is made");
            Assert.IsEmpty(foe.Hits);
            yield return Until(() => foe.Hits.Count == 1, 0.5f);
            Assert.AreEqual(MoveIds.SilentWingRemix, foe.Hits[0].AttackId);
            Assert.IsFalse(foe.Hits[0].Echo);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(1, foe.Hits.Count, "once");
            Assert.AreEqual(0, player.CutsToCome);
        }

        [UnityTest]
        public IEnumerator ABlowBeforeItOpensStopsTheLateCut([Values(false, true)] bool afterMovingOn)
        {
            Wear(MoveIds.EmoOwl);
            player.EquipMoveTech(MoveTechIds.Scurry);
            MoveFoe(1.8f);
            input.PressAttack();
            yield return Until(() => player.transform.position.x > 2.9f, 1f);
            yield return new WaitForSeconds(0.06f);
            if (afterMovingOn)
            {
                input.PressMoveTech();
                yield return Until(() => player.CutsToCome == 1, 0.2f);
                player.MoveTech.Cancel();
                player.Vitals.IsEvading = false;
            }
            Assert.AreEqual(HitOutcome.Hit, Blow(0f));
            Assert.AreEqual(0, player.CutsToCome);
            yield return new WaitForSeconds(0.5f);
            Assert.IsEmpty(foe.Hits);
        }

        [UnityTest]
        public IEnumerator FinalGoodbyeStrikesBehindHisBack()
        {
            var moves = (string[])MoveIds.Starting.Clone();
            moves[4] = MoveIds.FinalGoodbyeRemix;
            Wear(moves);
            MoveFoe(1.6f);
            float started = 0f, left = 0f;
            GameEvents.PlayerAttackStarted += (who, id, slot) => { if (slot == ComboSlot.Closer) { started = Time.fixedTime; left = player.transform.position.x; } };
            float end = Time.time + 9f;
            while (started == 0f && Time.time < end) { input.PressAttack(); yield return null; }
            List<DamageInfo> Cuts() => foe.Hits.FindAll(h => h.AttackId == MoveIds.FinalGoodbyeRemix);
            yield return Until(() => Cuts().Count == 2, 1f);
            yield return Until(() => Cuts().Count == 3, 1f);
            Assert.That(Time.fixedTime - started, Is.InRange(0.7f, 0.95f));
            Assert.Greater(Mathf.Abs(player.transform.position.x - left), 0.9f, "he has walked away");
            Assert.IsTrue(Cuts()[2].Heavy);
        }

        [UnityTest]
        public IEnumerator MidnightWaltzFloatsAndCanBeLed()
        {
            var moves = (string[])MoveIds.Starting.Clone();
            moves[3] = MoveIds.MidnightWaltzRemix;
            Wear(moves);
            MoveFoe(-20f);
            bool dancing = false;
            GameEvents.PlayerAttackStarted += (who, id, slot) => { if (slot == ComboSlot.Solo) dancing = true; };
            float end = Time.time + 9f;
            while (!dancing && Time.time < end) { input.PressAttack(); yield return null; }
            input.Move = Vector2.left;
            yield return new WaitForSeconds(0.3f);
            float from = player.transform.position.x;
            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(MoveIds.MidnightWaltzRemix, player.CurrentMoveId);
            Assert.IsFalse(player.IsGrounded);
            Assert.That(player.transform.position.x - from, Is.InRange(-2.5f, -1.6f));
        }

        [UnityTest]
        public IEnumerator TheOwlSetBuildsUpToFamousLastWords()
        {
            Wear(MoveIds.EmoOwl);
            MoveFoe(1.8f);
            player.HoldToAttack = true;
            input.AttackHeld = true;
            yield return Until(() => foe.Hits.Exists(h => h.AttackId == MoveIds.FinalGoodbyeRemix), 9f);
            input.AttackHeld = false;
            const float solo = 1f + BuildConfigs.SoloActDamage;
            HitWindow Data(int slot) => player.library.Find(MoveIds.EmoOwl[slot]).hits[0];
            DamageInfo First(int slot) => foe.Hits.Find(h => h.AttackId == MoveIds.EmoOwl[slot]);
            Assert.AreEqual(Data(0).damage * solo, First(0).Amount, 0.05f, "nothing asks him to wait any more");
            float loud = solo + ComboRules.HushVolume * ComboRules.PerVolume;
            Assert.AreEqual(Data(1).damage * loud, First(1).Amount, 0.05f, "Hush");
            Assert.AreEqual(Data(2).damage * loud * 1.35f, First(2).Amount, 0.05f, "Suspension");
            int volume = ComboRules.HushVolume + 4 * 2;   // Hush, and four times Rubato
            Assert.AreEqual(Data(4).damage * (solo + volume * ComboRules.PerVolume + 0.72f), First(4).Amount, 0.05f, "Famous Last Words");
        }

        [UnityTest]
        public IEnumerator DearDiaryHealsHalfOfWhatHeLostLately()
        {
            player.RemixCinematics = false;
            player.EquipRemixAttack(RemixAttacks.DearDiary);
            Blow(0f);
            yield return new WaitForSeconds(0.9f);
            Blow(0f);
            Assert.AreEqual(5f, player.Vitals.LostLately(0.5f), 0.01f, "only the last one");
            Assert.AreEqual(10f, player.Vitals.LostLately(RemixAttacks.DiarySeconds), 0.01f);
            yield return Until(() => player.State == PlayerState.Grounded, 1.5f);
            player.FillRemixMeter();
            input.PressRemix();
            yield return Until(() => foe.Hits.Count == 1, 2f);
            Assert.AreEqual(95f, player.Vitals.Health, 0.01f);
            Assert.AreEqual(0f, player.Vitals.LostLately(RemixAttacks.DiarySeconds), "written down once");
        }

        private static string[] EveryRemixAttack() => Array.ConvertAll(RemixAttacks.All, a => a.Id);

        [UnityTest]
        public IEnumerator EveryRemixAttackReallyHurts([ValueSource(nameof(EveryRemixAttack))] string id)
        {
            player.RemixCinematics = false;
            player.EquipRemixAttack(id);
            player.FillRemixMeter();
            input.PressRemix();
            yield return Until(() => foe.Hits.Count > 0, 2f);
            DamageInfo blow = foe.Hits[0];
            Assert.IsTrue(blow.Remix);
            Assert.AreEqual(RemixAttacks.Damage, blow.Amount, 0.01f);
            Assert.AreEqual(450f, RemixAttacks.Damage, "twice the 225 it was");
            yield return Until(() => player.State == PlayerState.Grounded, 3f);
        }

        [UnityTest]
        public IEnumerator DearDiarysFeathersHangAndThenFindTheBossOneByOne()
        {
            player.RemixCinematics = false;
            player.EquipRemixAttack(RemixAttacks.DearDiary);
            player.EquipOffHand(OffHands.RavenQuill);
            player.FillRemixMeter();
            var when = new List<float>();
            int charges = player.OffHandCharges;
            input.PressRemix();
            yield return Until(() => foe.Hits.Count == 1, 2f);
            Assert.AreEqual(RemixAttacks.Feathers, player.InTheAir);
            MoveFoe(-6f, 3f);
            float impact = Time.time;
            int seen = 1;
            while (when.Count < RemixAttacks.Feathers && Time.time < impact + 6f)
            {
                for (; seen < foe.Hits.Count; seen++) when.Add(Time.time - impact);
                yield return null;
            }
            Assert.AreEqual(RemixAttacks.Feathers, when.Count, "wherever he went");
            Assert.Greater(when[0], RemixAttacks.FeatherHang * 0.7f, "they hang first");
            Assert.Greater(when[5] - when[0], RemixAttacks.FeatherEvery * 3f, "one after another");
            for (int i = 1; i < foe.Hits.Count; i++)
            {
                Assert.AreEqual(RemixAttacks.FeatherDamage, foe.Hits[i].Amount, 0.01f);
                Assert.IsTrue(foe.Hits[i].Remix);
            }
            Assert.AreEqual(charges, player.OffHandCharges);
            Assert.AreEqual(0f, player.RemixMeter, 0.02f, "they do not fill the meter again");
            yield return Until(() => player.InTheAir == 0, 1f);
        }

        [UnityTest]
        public IEnumerator CostumeChangeMakesHimStrongerForAWhile()
        {
            player.RemixCinematics = false;
            player.EquipRemixAttack(RemixAttacks.CostumeChange);
            MoveFoe(1.6f);
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 1, 1f);
            float plain = foe.Hits[0].Amount;
            yield return new WaitForSeconds(1.5f);
            player.FillRemixMeter();
            input.PressRemix();
            yield return Until(() => foe.Hits.Exists(h => h.Remix), 2f);
            yield return Until(() => player.State == PlayerState.Grounded, 3f);
            foe.Hits.Clear();
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 1, 1f);
            // Bonuses add up; his own five moves already give one.
            const float solo = 1f + BuildConfigs.SoloActDamage;
            Assert.AreEqual(plain / solo * (solo + RemixAttacks.CostumeDamage), foe.Hits[0].Amount, 0.02f);
            yield return new WaitForSeconds(RemixAttacks.CostumeSeconds);
            foe.Hits.Clear();
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 1, 1f);
            Assert.AreEqual(plain, foe.Hits[0].Amount, 0.02f);
        }

        [UnityTest]
        public IEnumerator SpotlightStepEndsBehindTheBossAndTheComboGoesOnTowardsHim()
        {
            Wear(MoveIds.Flamingo);
            player.EquipMoveTech(MoveTechIds.SpotlightStep);
            var lit = new List<float>();
            GameEvents.PlayerSpotlit += (seconds, percent) => lit.Add(seconds);
            var slots = new List<ComboSlot>();
            GameEvents.PlayerAttackStarted += (who, id, slot) => slots.Add(slot);
            MoveFoe(2f);
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 1, 1f);
            float plain = foe.Hits[0].Amount;
            input.Move = Vector2.right;   // the stick still points the old way
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f);
            Assert.AreNotEqual(HitOutcome.Hit, Blow(0f));
            yield return Until(() => player.transform.position.x > foe.transform.position.x + 1f, 1f);
            input.PressAttack();
            yield return Until(() => slots.Count == 2, 1f);
            Assert.AreEqual(ComboSlot.Groove, slots[1], "the combo goes on");
            Assert.AreEqual(-1f, player.Facing, "he looks at the boss");
            yield return Until(() => foe.Hits.Count == 2, 1f);
            Assert.AreEqual(BuildBonuses.SpotlightSeconds, lit[0], 1e-3f);
            float expected = player.library.Find(MoveIds.FlashDanceRemix).hits[0].damage * (1f + BuildConfigs.SoloActDamage + 0.24f);
            Assert.AreEqual(expected, foe.Hits[1].Amount, 0.05f);
            Assert.AreEqual(player.library.Find(MoveIds.SpotlightStepRemix).hits[0].damage * (1f + BuildConfigs.SoloActDamage), plain, 0.05f);
            input.Move = Vector2.zero;
            yield return Until(() => lit.Count == 2 && lit[1] == 0f, 6f);
        }

        /// <summary>Mic Check calls, Final Goodbye answers, and everything is echoed. Leaving the move early must not cost any of it.</summary>
        [UnityTest]
        public IEnumerator ACancelledFinalGoodbyeKeepsItsBonusAndItsEcho()
        {
            Wear(new[] { MoveIds.MicCheckRemix, MoveIds.FeedbackRemix, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.FinalGoodbyeRemix });
            player.EquipMoveTech(MoveTechIds.PhaseShift);
            player.EchoRoll = () => 0f;
            player.HoldToAttack = true;
            MoveFoe(1.8f);
            string current = null;
            GameEvents.PlayerAttackStarted += (who, id, slot) => current = id;
            var results = new List<List<DamageInfo>>();
            foreach (bool leave in new[] { false, true })
            {
                player.GetComponent<Rigidbody2D>().position = new Vector2(0f, player.transform.position.y);
                player.Face(1f);
                yield return new WaitForSeconds(0.2f);
                current = null;
                foe.Hits.Clear();
                input.AttackHeld = true;
                yield return Until(() => current == MoveIds.FinalGoodbyeRemix, 9f);
                input.AttackHeld = false;
                yield return new WaitForSeconds(0.45f);
                Assert.AreEqual(2, foe.Hits.FindAll(h => h.AttackId == MoveIds.FinalGoodbyeRemix && !h.Echo).Count, "the feathers are still to come");
                if (leave) input.PressMoveTech();
                yield return new WaitForSeconds(0.1f);
                Assert.AreEqual(leave, player.State != PlayerState.Attacking);
                yield return new WaitForSeconds(6f);
                results.Add(foe.Hits.FindAll(h => h.AttackId == MoveIds.FinalGoodbyeRemix));
            }
            foreach (List<DamageInfo> hits in results)
            {
                Assert.AreEqual(3, hits.FindAll(h => !h.Echo).Count);
                Assert.AreEqual(3, hits.FindAll(h => h.Echo).Count, "echoes");
            }
            foreach (bool echo in new[] { false, true })
                Assert.AreEqual(results[0].FindLast(h => h.Echo == echo).Amount, results[1].FindLast(h => h.Echo == echo).Amount, 0.05f, "the last cut, echo " + echo);
        }
        [UnityTest]
        public IEnumerator SiphonDrinksInSipsAndKeepsNothingWhenHeIsFull()
        {
            player.ApplyRelics(Relics.Total(new[] { RelicIds.Siphon }));
            var shown = new List<(float amount, DamageKind kind)>();
            GameEvents.DamageShown += (who, amount, at, kind) => { if (who == player.gameObject) shown.Add((amount, kind)); };
            player.Vitals.Dealt(200f);
            yield return new WaitForSeconds(0.2f);
            Assert.IsEmpty(shown, "nothing to heal");
            for (int i = 0; i < 4; i++) { Blow(0f); yield return new WaitForSeconds(1f); }
            Assert.AreEqual(80f, player.Vitals.Health, 0.01f);
            Assert.AreEqual(4, shown.Count);
            Assert.AreEqual(DamageKind.Taken, shown[0].kind);
            Assert.AreEqual(5f, shown[0].amount, 0.01f);
            shown.Clear();
            for (int i = 0; i < 10; i++) { player.Vitals.Dealt(10f); yield return new WaitForSeconds(0.1f); }
            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(90f, player.Vitals.Health, 0.01f, "a tenth of it");
            Assert.LessOrEqual(shown.Count, 4, "gathered into a few numbers");
            Assert.IsTrue(shown.TrueForAll(s => s.kind == DamageKind.Healed));
        }

        [UnityTest]
        public IEnumerator PlungingMakesNoStepsAndEndsWithTheTravelling()
        {
            int steps = 0;
            GameEvents.Footstep += who => steps++;
            player.Travelling = player.Plunging = true;
            input.Move = Vector2.left;
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(0, steps);
            Assert.Less(player.transform.position.x, -1f, "he can still steer");
            player.Travelling = false;
            Assert.IsFalse(player.Plunging);
            yield return Until(() => steps > 0, 1f);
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

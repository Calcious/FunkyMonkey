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
        public IEnumerator ALongPauseMakesTheFirstHitBigAndTheSetBuildsOnIt()
        {
            Wear(MoveIds.EmoOwl);
            MoveFoe(1.8f);
            Assert.IsFalse(player.LongPauseReady);
            yield return new WaitForSeconds(1.1f);
            Assert.IsTrue(player.LongPauseReady);
            input.PressOffHand();
            yield return Until(() => foe.Hits.Count == 1, 1f);
            Assert.Less(foe.Hits[0].Amount, 10f, "a thrown thing does not get it");
            Assert.IsTrue(player.LongPauseReady, "and does not break it");
            foe.Hits.Clear();
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 1, 1f);
            Assert.IsFalse(player.LongPauseReady);
            const float solo = 1f + BuildConfigs.SoloActDamage;
            float Base(int slot) => player.library.Find(MoveIds.EmoOwl[slot]).hits[0].damage;
            Assert.AreEqual(Base(0) * (solo + 1f), foe.Hits[0].Amount, 0.05f, "twice as hard with five");
            float loud = solo + 4 * ComboRules.PerVolume;   // Hush
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 2, 1.5f);
            Assert.AreEqual(Base(1) * loud, foe.Hits[1].Amount, 0.05f);
            Assert.IsTrue(foe.Hits[1].Airborne);
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 3, 1.5f);
            Assert.AreEqual(Base(2) * loud * 1.35f, foe.Hits[2].Amount, 0.05f, "Suspension");
        }

        [UnityTest]
        public IEnumerator OnlyTheFirstHitOfAMoveGetsTheLongPauseAndACancelledMoveKeepsIt()
        {
            var moves = (string[])MoveIds.Starting.Clone();
            moves[0] = MoveIds.MicCheckRemix;
            moves[4] = MoveIds.FinalGoodbyeRemix;
            Wear(moves);
            MoveFoe(1.4f);
            yield return new WaitForSeconds(1.1f);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
            input.PressMoveTech();
            yield return Until(() => player.State != PlayerState.Attacking, 0.5f);
            Assert.IsTrue(player.LongPauseReady, "it never began");
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            player.Face(1f);
            MoveFoe(player.transform.position.x + 2.5f);
            yield return new WaitForFixedUpdate();
            foe.Hits.Clear();
            input.PressAttack();
            MoveDefinition opener = player.library.Find(moves[0]);
            yield return Until(() => foe.Hits.Count == opener.hits.Count, 1.5f);
            Assert.AreEqual(0.2f, foe.Hits[0].Amount / opener.hits[0].damage - foe.Hits[1].Amount / opener.hits[1].damage, 0.05f);
        }

        [UnityTest]
        public IEnumerator WithoutAnOwlMoveThereIsNoLongPause()
        {
            yield return new WaitForSeconds(1.2f);
            Assert.IsFalse(player.LongPauseReady);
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

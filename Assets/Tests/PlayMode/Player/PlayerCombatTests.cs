using System;
using System.Collections;
using System.Collections.Generic;
using FunkyMonkey;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    public class TargetDummy : MonoBehaviour, IDamageable, IFoe
    {
        public readonly List<DamageInfo> Hits = new List<DamageInfo>();
        public Action OnHit;
        public Team Team => Team.Boss;
        public bool IsAlive => true;
        public bool IsCommitted => false;
        public float StaggerShare => 0f;
        public bool CanBeRemixed => true;

        public HitOutcome ReceiveHit(in DamageInfo hit)
        {
            Hits.Add(hit);
            OnHit?.Invoke();
            return HitOutcome.Hit;
        }
    }

    public class PlayerCombatTests
    {
        private readonly List<GameObject> spawned = new List<GameObject>();
        private readonly List<string> attacks = new List<string>();
        private PlayerController player;
        private ScriptedPlayerInput input;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return EmptyStage.Clear();
            SharedState.DropTestHandlers();
            attacks.Clear();
            Block("Floor", 8, new Vector2(0f, -0.5f), new Vector2(60f, 1f));
            var go = new GameObject("Player");
            spawned.Add(go);
            go.transform.position = new Vector3(0f, 0.02f);
            player = PlayerFactory.Configure(go, null, null);
            player.CriticalRoll = player.EchoRoll = () => 1f; // luck stays out of these tests
            input = new ScriptedPlayerInput();
            player.Input = input;
            GameEvents.PlayerAttackStarted += (p, id, slot) => attacks.Add(id);
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
        }

        [TearDown]
        public void TearDown()
        {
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

        private TargetDummy Dummy(float x) => Block("Boss", 10, new Vector2(x, 1f), new Vector2(1f, 2f)).AddComponent<TargetDummy>();

        [UnityTest]
        public IEnumerator HoldingAttackCyclesTheComboOnlyWhenTheOptionIsOn()
        {
            input.AttackHeld = true;
            yield return new WaitForSeconds(0.4f);
            Assert.IsEmpty(attacks, "Option off: holding does nothing by itself");

            player.HoldToAttack = true;
            yield return Until(() => attacks.Count >= 6, 8f);
            CollectionAssert.AreEqual(MoveIds.Starting, attacks.GetRange(0, 5));
            Assert.AreEqual(MoveIds.QuickDraw, attacks[5], "The combo starts over after the Closer");

            input.AttackHeld = false;
            int count = attacks.Count;
            yield return Until(() => player.State == PlayerState.Grounded, 3f);
            Assert.AreEqual(count, attacks.Count, "Letting go stops the combo");
        }

        [UnityTest]
        public IEnumerator DoubleJumpWorksOncePerFlight()
        {
            int air = 0;
            GameEvents.PlayerAirJumped += p => air++;
            input.JumpHeld = true;
            input.PressJump();
            yield return Until(() => player.State == PlayerState.Airborne, 1f);
            yield return new WaitForSeconds(0.25f);
            float before = player.transform.position.y;
            input.PressJump();
            yield return Until(() => air == 1, 1f);
            yield return new WaitForSeconds(0.2f);
            Assert.Greater(player.transform.position.y, before + 1.5f);
            input.PressJump();
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(1, air, "only one extra jump");
            yield return Until(() => player.IsGrounded, 3f);
            input.PressJump();
            yield return Until(() => player.State == PlayerState.Airborne, 1f);
            yield return new WaitForSeconds(0.2f);
            input.PressJump();
            yield return Until(() => air == 2, 1f); // landing gives it back
        }

        [UnityTest]
        public IEnumerator HeldAttackGivesWayToJumpDashAndHeal()
        {
            player.HoldToAttack = true;
            input.AttackHeld = true;
            yield return Until(() => player.State == PlayerState.Attacking, 1f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f);
            yield return Until(() => player.State == PlayerState.Attacking, 1f);
            yield return new WaitForSeconds(0.03f);
            input.PressJump(); // one press, early in the move
            yield return Until(() => player.State == PlayerState.Airborne, 1f);
        }

        [UnityTest]
        public IEnumerator OneHealPressDuringAHeldComboDrinksAFlask()
        {
            player.Vitals.ReceiveHit(new DamageInfo { Amount = 60f, Team = Team.Boss, AttackId = "test" });
            yield return Until(() => player.State == PlayerState.Grounded, 2f);
            int flasks = player.Vitals.Flasks;
            player.HoldToAttack = true;
            input.AttackHeld = true;
            yield return Until(() => player.CurrentMoveId == MoveIds.Rake, 2f);
            input.PressHeal();
            yield return Until(() => player.Vitals.Flasks == flasks - 1, 2f);
            yield return Until(() => player.State == PlayerState.Attacking, 1f); // the held combo carries on afterwards
        }

        [UnityTest]
        public IEnumerator HeldAttackWaitsForAReleaseAfterControlReturns()
        {
            player.HoldToAttack = true;
            player.SetControlEnabled(false);
            input.AttackHeld = true;
            yield return null;
            player.SetControlEnabled(true);
            yield return new WaitForSeconds(0.3f);
            Assert.IsEmpty(attacks);
            input.AttackHeld = false;
            yield return new WaitForSeconds(0.1f);
            input.AttackHeld = true;
            yield return Until(() => attacks.Count > 0, 1f);
        }

        private static IEnumerator Until(Func<bool> done, float timeout)
        {
            float end = Time.time + timeout;
            while (!done() && Time.time < end) yield return new WaitForFixedUpdate();
            Assert.IsTrue(done(), "Timed out");
        }

        private HitOutcome Hurt(float amount = 10f) => player.Vitals.ReceiveHit(new DamageInfo
            { AttackId = "test", Team = Team.Boss, Amount = amount, Direction = Vector2.left, Knockback = 3f });

        [UnityTest]
        public IEnumerator MashingPerformsTheComboInOrder()
        {
            float end = Time.time + 6f;
            while (attacks.Count < 5 && Time.time < end)
            {
                input.PressAttack();
                yield return new WaitForFixedUpdate();
            }
            CollectionAssert.AreEqual(MoveIds.Starting, attacks);
        }

        [UnityTest]
        public IEnumerator OnePressDuringAMoveIsBuffered()
        {
            input.PressAttack();
            yield return Until(() => attacks.Count == 1, 0.5f);
            input.PressAttack();
            yield return Until(() => attacks.Count == 2, 0.6f);
            Assert.AreEqual(MoveIds.Rake, attacks[1]);
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(2, attacks.Count);
        }

        [UnityTest]
        public IEnumerator ComboResetsAfterTheContinueWindow()
        {
            input.PressAttack();
            yield return Until(() => attacks.Count == 1, 0.5f);
            yield return new WaitForSeconds(1.1f);
            input.PressAttack();
            yield return Until(() => attacks.Count == 2, 0.5f);
            Assert.AreEqual(MoveIds.QuickDraw, attacks[1]);
        }

        [UnityTest]
        public IEnumerator EachWindowHitsATargetOnce()
        {
            TargetDummy dummy = Dummy(1.2f);
            dummy.gameObject.AddComponent<CircleCollider2D>(); // two colliders, one target
            input.PressAttack();
            yield return Until(() => attacks.Count == 1, 0.5f);
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            Assert.AreEqual(1, dummy.Hits.Count);

            input.PressAttack();
            yield return Until(() => attacks.Count == 2, 0.5f);
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            Assert.AreEqual(3, dummy.Hits.Count, "Rake has two windows");
        }

        [UnityTest]
        public IEnumerator DodgeCancelsAnAttackBeforeItHits()
        {
            TargetDummy dummy = Dummy(1.2f);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 0.1f);
            Assert.AreEqual(ComboSlot.Opener, player.NextSlot, "An unswung attack does not advance the combo");
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            Assert.AreEqual(0, dummy.Hits.Count);
        }

        [UnityTest]
        public IEnumerator DodgeEvadesThenBecomesVulnerable()
        {
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 0.5f);
            Assert.AreEqual(HitOutcome.Evaded, Hurt());
            Assert.AreEqual(100f, player.Vitals.Health);
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            Assert.AreEqual(HitOutcome.Hit, Hurt());
        }

        [UnityTest]
        public IEnumerator DodgePassesTheBossButNotAWall()
        {
            Dummy(1.4f);
            Block("Wall", 8, new Vector2(4.5f, 2f), new Vector2(1f, 6f)); // face at x = 4
            for (int i = 0; i < 3; i++)
            {
                input.PressMoveTech();
                yield return Until(() => player.State == PlayerState.MoveTech, 0.5f);
                yield return Until(() => player.State == PlayerState.Grounded, 1f);
                if (i == 0) Assert.Greater(player.transform.position.x, 2.5f, "Should pass through the boss");
                yield return new WaitForSeconds(0.4f);
            }
            Assert.Less(player.transform.position.x, 3.75f);
            Assert.Greater(player.transform.position.x, 3.4f);
        }

        [UnityTest]
        public IEnumerator HurtInterruptsTheAttackAndResetsTheCombo()
        {
            TargetDummy dummy = Dummy(1.2f);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
            Assert.AreEqual(HitOutcome.Hit, Hurt());
            Assert.AreEqual(PlayerState.Hurt, player.State);
            Assert.AreEqual(ComboSlot.Opener, player.NextSlot);
            Assert.AreEqual(HitOutcome.Ignored, Hurt(), "Brief invulnerability after a hit");
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            Assert.AreEqual(0, dummy.Hits.Count);
        }

        [UnityTest]
        public IEnumerator BeingHitByTheTargetsReactionIsSafe()
        {
            TargetDummy dummy = Dummy(1.2f);
            dummy.OnHit = () => Hurt();
            input.PressAttack();
            yield return Until(() => dummy.Hits.Count == 1, 1f);
            Assert.AreEqual(PlayerState.Hurt, player.State);
        }

        [UnityTest]
        public IEnumerator DeathIsRaisedOnceAndRefillRevives()
        {
            int deaths = 0;
            GameEvents.PlayerDied += () => deaths++;
            Assert.AreEqual(HitOutcome.Killed, Hurt(500f));
            Assert.AreEqual(HitOutcome.Ignored, Hurt(500f));
            input.PressAttack();
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(1, deaths);
            Assert.AreEqual(PlayerState.Dead, player.State);
            Assert.AreEqual(0, attacks.Count);

            player.Vitals.RefillForEncounter();
            yield return Until(() => player.State == PlayerState.Grounded, 0.5f);
            Assert.AreEqual(100f, player.Vitals.Health);
        }

        [UnityTest]
        public IEnumerator FlaskHealsAndIsKeptWhenInterrupted()
        {
            PlayerVitals vitals = player.Vitals;
            input.PressHeal();
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(PlayerState.Grounded, player.State, "No drinking at full health");

            Hurt(90f);
            yield return new WaitForSeconds(1f);
            input.PressHeal();
            yield return Until(() => player.State == PlayerState.Healing, 0.5f);
            Hurt(5f);
            Assert.AreEqual(3, vitals.Flasks);
            Assert.AreEqual(5f, vitals.Health, 0.01f);

            yield return new WaitForSeconds(1f);
            input.PressHeal();
            yield return Until(() => player.State == PlayerState.Healing, 0.5f);
            yield return Until(() => player.State == PlayerState.Grounded, 1.5f);
            Assert.AreEqual(2, vitals.Flasks);
            Assert.AreEqual(80f, vitals.Health, 0.01f);

            vitals.RefillForEncounter();
            Assert.AreEqual(3, vitals.Flasks);
        }

        [UnityTest]
        public IEnumerator HittingTheBossRefillsUpToOneFlaskAsOftenAsNeeded()
        {
            PlayerVitals vitals = player.Vitals;
            vitals.flaskEarnDamage = 20f;
            Dummy(1.4f);
            input.PressAttack();
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(3, vitals.Flasks);

            int charges = 0;
            GameEvents.FlaskCharge += (fraction, available) => { if (available && fraction > 0f) charges++; };
            for (int i = 0; i < 3; i++) { vitals.GetType().GetProperty("Health").SetValue(vitals, 10f); Assert.IsTrue(vitals.FinishDrink()); }
            Assert.AreEqual(0, vitals.Flasks);
            Assert.IsTrue(vitals.CanEarnFlask);
            for (float t = 0f; t < 4f && vitals.Flasks == 0; t += Time.deltaTime) { input.PressAttack(); yield return null; }
            Assert.AreEqual(1, vitals.Flasks);
            Assert.Greater(charges, 0);

            vitals.GetType().GetProperty("Health").SetValue(vitals, 10f);
            Assert.IsTrue(vitals.FinishDrink());
            for (float t = 0f; t < 4f && vitals.Flasks == 0; t += Time.deltaTime) { input.PressAttack(); yield return null; }
            Assert.AreEqual(1, vitals.Flasks, "It works again after the earned flask is gone");
            for (float t = 0f; t < 2f; t += Time.deltaTime) { input.PressAttack(); yield return null; }
            Assert.AreEqual(1, vitals.Flasks, "Never more than one");
            vitals.RefillForEncounter();
            Assert.AreEqual(3, vitals.Flasks);
        }

        [UnityTest]
        public IEnumerator IronGuardShrugsOffAHitAndTheNextAttackStaggersMore()
        {
            player.EquipMoveTech(MoveTechIds.IronGuard);
            TargetDummy dummy = Dummy(1.4f);
            float x = player.transform.position.x;
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 0.5f);
            Assert.AreEqual(HitOutcome.Guarded, Hurt(20f));
            Assert.AreEqual(96f, player.Vitals.Health, 0.01f);
            Assert.AreEqual(PlayerState.MoveTech, player.State, "A guarded hit does not interrupt");
            yield return new WaitForSeconds(0.2f);
            input.PressAttack();
            yield return Until(() => dummy.Hits.Count > 0, 1f);
            Assert.AreEqual(5f * player.ironGuard.staggerMultiplier, dummy.Hits[0].Stagger, 0.01f, "Pressing attack breaks the guard into a charged hit");
            Assert.AreEqual(x, player.transform.position.x, 0.6f);
            yield return new WaitForSeconds(0.4f);
            dummy.Hits.Clear();
            input.PressAttack();
            yield return Until(() => dummy.Hits.Count > 0, 1f);
            Assert.Less(dummy.Hits[0].Stagger, 10f, "Only the first attack is charged");
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(HitOutcome.Hit, Hurt(20f), "Off guard, a hit is a hit");
            Assert.AreEqual(76f, player.Vitals.Health, 0.01f);
        }

        [UnityTest]
        public IEnumerator GoatMovesSoftenHitsAndStageDamage()
        {
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.MetalGoat.Clone() }, out string error), error);
            Hurt(20f);
            Assert.AreEqual(86f, player.Vitals.Health, 0.01f, "five goat moves: 30% less from the boss");
            yield return new WaitForSeconds(1f);
            player.Vitals.ReceiveHit(new DamageInfo { Amount = 20f, Team = Team.Boss, FromStage = true });
            Assert.AreEqual(78f, player.Vitals.Health, 0.01f, "60% less from fire and traps");
        }

        [UnityTest]
        public IEnumerator LuckyMovesDealDoubleDamageOnAnyMove()
        {
            TargetDummy dummy = Dummy(1.4f);
            Assert.AreEqual(6, player.CriticalChance);
            input.PressAttack();
            yield return Until(() => dummy.Hits.Count > 0, 1f);
            float normal = dummy.Hits[0].Amount;
            Assert.IsFalse(dummy.Hits[0].Critical);
            yield return new WaitForSeconds(2f);

            player.CriticalRoll = () => 0.03f; // lucky at 4%, not at 3%
            var mix = new ComboLoadout();
            mix[ComboSlot.Opener] = MoveIds.HornRushRemix;
            Assert.IsTrue(player.SetLoadout(mix, out string error), error);
            Assert.AreEqual(4, player.CriticalChance);
            dummy.Hits.Clear();
            input.PressAttack();
            yield return Until(() => dummy.Hits.Count > 0, 1f);
            Assert.IsTrue(dummy.Hits[0].Critical, "The chance also covers a goat move");
            Assert.AreEqual(player.library.Find(MoveIds.HornRushRemix).hits[0].damage * 2f * (1f + BuildConfigs.GuestDamage), dummy.Hits[0].Amount, 0.01f, "lucky, and the guest of the combo");
            Assert.Greater(normal, 0f);
        }

        [UnityTest]
        public IEnumerator RemixedComboLandsEveryHitAndMixesWithFunkysOwnMoves()
        {
            var combo = new ComboLoadout { moveIds = (string[])MoveIds.MetalGoat.Clone() };
            Assert.IsTrue(player.SetLoadout(combo, out string error), error);
            TargetDummy dummy = Dummy(1.5f);
            float end = Time.time + 8f;
            while (attacks.Count < 5 && Time.time < end) { input.PressAttack(); yield return null; }
            CollectionAssert.AreEqual(MoveIds.MetalGoat, attacks.GetRange(0, 5));
            yield return new WaitForSeconds(1.6f);
            foreach (string id in MoveIds.MetalGoat)
                Assert.AreEqual(player.library.Find(id).hits.Count, dummy.Hits.FindAll(h => h.AttackId == id).Count, id);

            combo[ComboSlot.Opener] = MoveIds.QuickDraw;
            Assert.IsTrue(player.SetLoadout(combo, out _));
            attacks.Clear();
            end = Time.time + 3f;
            while (attacks.Count < 2 && Time.time < end) { input.PressAttack(); yield return null; }
            CollectionAssert.AreEqual(new[] { MoveIds.QuickDraw, MoveIds.IronCleaveRemix }, attacks.GetRange(0, 2));
        }

        [UnityTest]
        public IEnumerator OnlyOneJumpAndLockedIgnoresInputAndHits()
        {
            int jumps = 0;
            GameEvents.PlayerJumped += p => jumps++;
            input.PressJump();
            yield return Until(() => jumps == 1, 0.5f);
            yield return new WaitForSeconds(0.2f);
            input.PressJump();
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(1, jumps);
            yield return Until(() => player.State == PlayerState.Grounded, 2f);

            player.SetControlEnabled(false);
            input.PressAttack();
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(PlayerState.Locked, player.State);
            Assert.AreEqual(HitOutcome.Ignored, Hurt());
            Assert.AreEqual(0, attacks.Count);
            player.SetControlEnabled(true);
            Assert.AreEqual(PlayerState.Grounded, player.State);
        }

        private void Platform(float top)
        {
            GameObject platform = Block("Platform", 11, new Vector2(0f, top - 0.1f), new Vector2(4f, 0.2f));
            platform.GetComponent<BoxCollider2D>().usedByEffector = true;
            platform.AddComponent<PlatformEffector2D>().useOneWay = true;
        }

        private IEnumerator StandAt(float y)
        {
            player.GetComponent<Rigidbody2D>().position = new Vector2(0f, y + 0.05f);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(PlayerState.Grounded, player.State);
            Assert.AreEqual(y, player.transform.position.y, 0.1f);
        }

        [UnityTest]
        public IEnumerator DownDropsOnePlatformPerPressAndNeverTheGround()
        {
            Platform(3f);
            Platform(6f);
            yield return StandAt(6f);
            input.Move = Vector2.down;
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(3f, player.transform.position.y, 0.1f, "a held button stops at the next platform");
            input.Move = Vector2.zero;
            yield return new WaitForSeconds(0.1f);
            input.Move = Vector2.down;
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(0f, player.transform.position.y, 0.1f);
            input.Move = Vector2.zero;
            yield return new WaitForSeconds(0.1f);
            input.Move = Vector2.down;
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(PlayerState.Grounded, player.State);
            Assert.AreEqual(0f, player.transform.position.y, 0.1f, "solid ground holds");
        }

        [UnityTest]
        public IEnumerator DownWithJumpStillOnlyDrops()
        {
            int jumps = 0;
            GameEvents.PlayerJumped += p => jumps++;
            GameEvents.PlayerAirJumped += p => jumps++;
            Platform(3f);
            yield return StandAt(3f);
            input.Move = Vector2.down;
            yield return new WaitForSeconds(0.08f);
            input.PressJump();
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(0f, player.transform.position.y, 0.1f);
            Assert.AreEqual(0, jumps);
        }

        [UnityTest]
        public IEnumerator DownDuringASwingDropsAfterIt()
        {
            Platform(3f);
            yield return StandAt(3f);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
            input.Move = Vector2.down;
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(0f, player.transform.position.y, 0.1f);
        }

        [UnityTest]
        public IEnumerator HawkMovesPlayEachStepFasterAndStillLandEveryHit()
        {
            player.library = MoveLibrary.CreateStarting();
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.SynthHawk.Clone() }, out string error), error);
            var speeds = new List<float>();
            var starts = new List<float>();
            GameEvents.PlayerAttackStarted += (p, id, slot) => { speeds.Add(BuildBonuses.SpeedAt(12, slot) + 2 * ComboRules.PerTempo); starts.Add(Time.fixedTime); };
            for (float t = 0f; t < 6f && starts.Count < 5; t += Time.deltaTime) { input.PressAttack(); yield return null; }
            Assert.AreEqual(5, starts.Count);
            Assert.AreEqual(1.66f, player.AttackSpeed, 1e-3f);   // 60% from five hawk moves, 6% from two points of Tempo
            for (int i = 0; i < 4; i++)
            {
                MoveDefinition move = player.library.Find(MoveIds.SynthHawk[i]);
                Assert.AreEqual(move.CancelTime / speeds[i], starts[i + 1] - starts[i], 0.06f, move.id);
            }
        }

        [UnityTest]
        public IEnumerator AnEchoRepeatsTheMoveOnTheSameSpotWithEveryHit()
        {
            player.EchoRoll = () => 0f;
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.KurtCrowbain.Clone() }, out _));
            Assert.AreEqual(12, player.EchoChance);
            TargetDummy dummy = Dummy(1.5f);
            input.PressAttack();
            int hits = player.library.Find(MoveIds.RustCutRemix).hits.Count;
            yield return Until(() => dummy.Hits.Count >= hits, 2f);
            yield return Until(() => dummy.Hits.Count >= hits * 2, 2f);
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(hits, dummy.Hits.FindAll(h => h.Echo).Count);
            Assert.AreEqual(hits, dummy.Hits.FindAll(h => !h.Echo).Count);
            for (int i = 0; i < hits; i++) Assert.AreEqual(dummy.Hits.FindAll(h => !h.Echo)[i].Amount, dummy.Hits.FindAll(h => h.Echo)[i].Amount, 0.01f);

            Assert.IsTrue(player.SetLoadout(new ComboLoadout(), out _));
            dummy.Hits.Clear();
            yield return new WaitForSeconds(1f);
            input.PressAttack();
            yield return Until(() => dummy.Hits.Count > 0, 1f);
            yield return new WaitForSeconds(0.8f);
            Assert.IsFalse(dummy.Hits.Exists(h => h.Echo), "no crow moves, no echo");
        }

        [UnityTest]
        public IEnumerator ShowtimeGrowsASecondAtATimeAndAHitEndsIt()
        {
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.BassPeacock.Clone() }, out _));
            Assert.AreEqual(0, player.ShowtimeStep);
            yield return new WaitForSeconds(2.2f);
            Assert.AreEqual(2, player.ShowtimeStep);
            Assert.AreEqual(12, player.ShowtimeBonus);
            yield return new WaitForSeconds(4f);
            Assert.AreEqual(5, player.ShowtimeStep, "five seconds at most");
            TargetDummy dummy = Dummy(1.5f);
            input.PressAttack();
            yield return Until(() => dummy.Hits.Count > 0, 1f);
            Assert.AreEqual(player.library.Find(MoveIds.BassDropRemix).hits[0].damage * 1.35f, dummy.Hits[0].Amount, 0.01f);
            Hurt(5f);
            Assert.AreEqual(0, player.ShowtimeStep);
        }

        [UnityTest]
        public IEnumerator PeacockComboLandsEveryHit()
        {
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.BassPeacock.Clone() }, out string error), error);
            TargetDummy dummy = Dummy(3f);
            float end = Time.time + 9f;
            while (attacks.Count < 5 && Time.time < end) { input.PressAttack(); yield return null; }
            CollectionAssert.AreEqual(MoveIds.BassPeacock, attacks.GetRange(0, 5));
            yield return new WaitForSeconds(0.6f);
            foreach (string id in MoveIds.BassPeacock)
            {
                int landed = dummy.Hits.FindAll(h => h.AttackId == id).Count, all = player.library.Find(id).hits.Count;
                // The record is past the boss when it turns around.
                if (id == MoveIds.ResonanceSpinRemix) Assert.That(landed, Is.InRange(3, all), id);
                else Assert.AreEqual(all, landed, id);
            }
        }

        [UnityTest]
        public IEnumerator TheRecordFliesOutThroughTheBossAndComesBack()
        {
            var combo = new ComboLoadout();
            combo[ComboSlot.Solo] = MoveIds.ResonanceSpinRemix;
            Assert.IsTrue(player.SetLoadout(combo, out _));
            while (player.CurrentMoveId != MoveIds.ResonanceSpinRemix || player.State != PlayerState.Attacking) { input.PressAttack(); yield return null; }
            float from = player.transform.position.x, far = from;
            Dummy(from + 2.5f);
            while (player.State == PlayerState.Attacking && player.CurrentMoveId == MoveIds.ResonanceSpinRemix) { far = Mathf.Max(far, player.transform.position.x); yield return null; }
            Assert.AreEqual(6f, far - from, 0.7f);
            Assert.AreEqual(from, player.transform.position.x, 0.5f);
        }

        [UnityTest]
        public IEnumerator BassLeapGoesUpUntouchedAndLandsWithAShock()
        {
            player.EquipMoveTech(MoveTechIds.BassLeap);
            TargetDummy dummy = Dummy(2f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 0.5f);
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(player.MoveTech.IsEvading);
            float top = 0f;
            while (player.State == PlayerState.MoveTech) { top = Mathf.Max(top, player.transform.position.y); yield return null; }
            Assert.AreEqual(5f, top, 0.6f);
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(player.IsGrounded);
            Assert.AreEqual(1, dummy.Hits.Count);
            Assert.AreEqual(MoveTechIds.BassLeap, dummy.Hits[0].AttackId);
        }

        private HitOutcome Blow(GameObject source, bool fromStage = false) => player.Vitals.ReceiveHit(new DamageInfo
        {
            AttackId = "blow", Team = Team.Boss, Amount = 20f, Direction = Vector2.left, Point = player.transform.position, Source = source, FromStage = fromStage
        });

        private sealed class Balance : MonoBehaviour, IStaggerable { public float Got; public bool IsStaggered => false; public void Unbalance(float amount) => Got += amount; }

        [UnityTest]
        public IEnumerator AParryInTimeStopsTheBlowAndPaysBack()
        {
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.McBamboo.Clone() }, out _));
            player.EquipMoveTech(MoveTechIds.Parry);
            var foe = Dummy(1.6f).gameObject.AddComponent<Balance>();
            float health = player.Vitals.Health;
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 0.5f);
            Assert.AreEqual(HitOutcome.Parried, Blow(foe.gameObject));
            Assert.AreEqual(health, player.Vitals.Health);
            Assert.AreEqual(player.parry.bossStagger * 1.48f, foe.Got, 0.01f, "his bonus counts here too");
            input.PressAttack();
            TargetDummy dummy = foe.GetComponent<TargetDummy>();
            yield return Until(() => dummy.Hits.Count > 0, 1f);
            HitWindow first = player.library.Find(MoveIds.MicCheckRemix).hits[0];
            Assert.AreEqual(first.stagger * 1.48f * player.parry.staggerMultiplier, dummy.Hits[0].Stagger, 0.01f);
        }

        [UnityTest]
        public IEnumerator AParryTooEarlyOrTooLateDoesNothing()
        {
            player.EquipMoveTech(MoveTechIds.Parry);
            float health = player.Vitals.Health;
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 0.5f);
            yield return new WaitForSeconds(player.parry.window + 0.06f);
            Assert.AreEqual(PlayerState.MoveTech, player.State, "still committed");
            Assert.AreEqual(HitOutcome.Hit, Blow(null));
            Assert.Less(player.Vitals.Health, health);
        }

        [UnityTest]
        public IEnumerator FlowStateLeansUnderBlows()
        {
            var combo = new ComboLoadout();
            combo[ComboSlot.Groove] = MoveIds.FlowStateRemix;
            Assert.IsTrue(player.SetLoadout(combo, out _));
            while (player.CurrentMoveId != MoveIds.FlowStateRemix) { input.PressAttack(); yield return null; }
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(HitOutcome.Evaded, Blow(null));
        }

        [UnityTest]
        public IEnumerator BarBreakerVaultsOverTheBossAndStrikesFromBehind()
        {
            var combo = new ComboLoadout();
            combo[ComboSlot.Chorus] = MoveIds.BarBreakerRemix;
            Assert.IsTrue(player.SetLoadout(combo, out _));
            while (player.CurrentMoveId != MoveIds.BarBreakerRemix) { input.PressAttack(); yield return null; }
            float from = player.transform.position.x;
            TargetDummy dummy = Dummy(from + 1.8f);
            while (player.CurrentMoveId == MoveIds.BarBreakerRemix) yield return null;
            Assert.Greater(player.transform.position.x, dummy.transform.position.x, "he is on the other side");
            Assert.AreEqual(-1f, Mathf.Sign(player.Facing), "and faces back");
            Assert.AreEqual(1, dummy.Hits.FindAll(h => h.AttackId == MoveIds.BarBreakerRemix).Count);
        }

        [UnityTest]
        public IEnumerator BambooComboLandsAndFreestyleNeverRepeats()
        {
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])MoveIds.McBamboo.Clone() }, out string error), error);
            TargetDummy dummy = Dummy(2.2f);
            float end = Time.time + 24f;
            while (attacks.Count < 20 && Time.time < end) { input.PressAttack(); yield return null; }
            yield return new WaitForSeconds(1f);
            Assert.GreaterOrEqual(attacks.Count, 20);
            CollectionAssert.AreEqual(MoveIds.McBamboo, attacks.GetRange(0, 5).ConvertAll(MoveIds.Shown));
            List<string> solos = attacks.FindAll(id => MoveIds.Shown(id) == MoveIds.FreestyleRemix);
            for (int i = 1; i < solos.Count; i++) Assert.AreNotEqual(solos[i - 1], solos[i]);
            foreach (string id in new[] { MoveIds.MicCheckRemix, MoveIds.FlowStateRemix, MoveIds.BarBreakerRemix, MoveIds.FinalVerseRemix })
                Assert.GreaterOrEqual(dummy.Hits.FindAll(h => h.AttackId == id).Count, 3 * player.library.Find(id).hits.Count, id);
            foreach (string id in new HashSet<string>(solos)) Assert.GreaterOrEqual(dummy.Hits.FindAll(h => h.AttackId == id).Count, player.library.Find(id).hits.Count - 1, id);
        }

        [UnityTest]
        public IEnumerator ABassPadThrowsHimHighAndThenRests()
        {
            var go = new GameObject("Pad");
            spawned.Add(go);
            go.AddComponent<BassPad>();
            float top = 0f;
            for (float t = 0f; t < 0.9f; t += Time.deltaTime) { top = Mathf.Max(top, player.transform.position.y); yield return null; }
            Assert.That(top, Is.InRange(5f, 6.5f));
        }

        [UnityTest]
        public IEnumerator StaggerPowerTradesDamageForStagger()
        {
            TargetDummy dummy = Dummy(1.2f);
            player.ApplyRelics(Relics.Total(new[] { RelicIds.StaggerPower }));
            input.PressAttack();
            yield return Until(() => dummy.Hits.Count > 0, 1f);
            HitWindow plain = player.library.Find(MoveIds.QuickDraw).hits[0];
            Assert.AreEqual(plain.damage * 0.75f, dummy.Hits[0].Amount, 0.01f);
            Assert.AreEqual(plain.stagger * 1.2f, dummy.Hits[0].Stagger, 0.01f);
        }

        [UnityTest]
        public IEnumerator NewRelicsChangeFlasksAndDamage()
        {
            PlayerVitals vitals = player.Vitals;
            player.ApplyRelics(Relics.Total(new[] { RelicIds.ExtraRefill }));
            Assert.AreEqual(0.5f, vitals.FlaskHeal);

            float Loss()
            {
                vitals.RefillForEncounter();
                float before = vitals.Health;
                Hurt(20f);
                return before - vitals.Health;
            }
            player.ApplyRelics(Relics.Total(new[] { RelicIds.AttackArmor }));
            Assert.AreEqual(23f, Loss(), 0.01f, "standing");
            yield return new WaitForSeconds(1.5f);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
            Assert.AreEqual(15f, Loss(), 0.01f, "attacking");

            player.ApplyRelics(Relics.Total(new[] { RelicIds.AirPower }));
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(20f, Loss(), 0.01f, "on the ground");
            yield return new WaitForSeconds(1.5f);
            TargetDummy boss = Dummy(1.2f);
            // The blows above pushed him away.
            void StepUp() { player.GetComponent<Rigidbody2D>().position = new Vector2(0f, player.transform.position.y); player.Face(1f); }
            StepUp();
            yield return new WaitForFixedUpdate();
            input.PressAttack();
            yield return Until(() => boss.Hits.Count > 0, 1f);
            float grounded = boss.Hits[0].Amount;
            yield return new WaitForSeconds(1.5f);
            boss.Hits.Clear();
            StepUp();
            boss.transform.position = new Vector3(1.2f, 2f);   // the cut meets him however early in the jump it comes
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            input.PressJump();
            yield return Until(() => player.State == PlayerState.Airborne, 0.5f);
            input.PressAttack();
            yield return Until(() => boss.Hits.Count > 0, 1f);
            Assert.IsTrue(boss.Hits[0].Airborne);
            Assert.AreEqual(grounded / 1.05f * 1.3f, boss.Hits[0].Amount, 0.01f);
            Assert.AreEqual(25f, Loss(), 0.01f, "in the air");
        }
    }
}

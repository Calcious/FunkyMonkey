using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>Throwing and wall moves in a small room: walls at 0 and 14, the floor at 0.</summary>
    public class OffHandAndWallTests
    {
        private sealed class Foe : MonoBehaviour, IDamageable, IFoe
        {
            public readonly List<DamageInfo> Hits = new List<DamageInfo>();
            public bool Ready = true;
            public bool IsCommitted => false;
            public float StaggerShare => 0f;
            public bool CanBeRemixed => Ready;
            public Team Team => Team.Boss;
            public bool IsAlive => true;
            public HitOutcome ReceiveHit(in DamageInfo hit) { Hits.Add(hit); return HitOutcome.Hit; }
        }

        /// <summary>Something of the boss that can be struck, like a bell, but is not him.</summary>
        private sealed class Thing : MonoBehaviour, IDamageable
        {
            public int Struck;
            public Team Team => Team.Boss;
            public bool IsAlive => true;
            public HitOutcome ReceiveHit(in DamageInfo hit) { Struck++; return HitOutcome.Ignored; }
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
            Block("Floor", 8, new Vector2(7f, -1f), new Vector2(18f, 2f));
            Block("Left", 8, new Vector2(-0.5f, 10f), new Vector2(1f, 24f));
            Block("Right", 8, new Vector2(14.5f, 10f), new Vector2(1f, 24f));
            var go = new GameObject("Player");
            spawned.Add(go);
            go.transform.position = new Vector3(3f, 0.02f);
            player = PlayerFactory.Configure(go, null, null);
            player.CriticalRoll = player.EchoRoll = () => 1f;
            player.Input = input = new ScriptedPlayerInput();
            foe = Block("Boss", 10, new Vector2(8f, 1f), new Vector2(1f, 2f)).AddComponent<Foe>();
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

        private static IEnumerator Until(Func<bool> done, float limit)
        {
            float end = Time.time + limit;
            while (!done()) { if (Time.time > end) Assert.Fail("Timed out"); yield return null; }
        }

        private void Place(float x, float y)
        {
            player.transform.position = new Vector3(x, y);
            player.GetComponent<Rigidbody2D>().position = new Vector2(x, y);
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }

        private IEnumerator Grab(float y = 6f)
        {
            Place(0.6f, y);
            input.Move = Vector2.left;
            yield return Until(() => player.State == PlayerState.OnWall, 1f);
        }

        // ---------- Off-hand ----------

        [UnityTest]
        public IEnumerator ThreeKunaiThenNothingUntilTwoMovesLand()
        {
            int denied = 0;
            GameEvents.OffHandDenied += who => denied++;
            Assert.AreEqual(3, player.OffHandCharges);
            for (int i = 0; i < 3; i++)
            {
                input.PressOffHand();
                yield return new WaitForSeconds(0.3f);
            }
            yield return Until(() => foe.Hits.Count == 3, 1f);
            Assert.IsTrue(foe.Hits.TrueForAll(h => h.Thrown && h.AttackId == OffHands.Kunai && !h.Critical));
            Assert.AreEqual(0, player.OffHandCharges);
            input.PressOffHand();
            yield return Until(() => denied == 1, 1f);

            Place(6.8f, 0.02f);
            input.Move = Vector2.zero;
            yield return new WaitForSeconds(0.1f);
            input.PressAttack();
            yield return Until(() => foe.Hits.Count == 4, 1f);
            Assert.AreEqual(0, player.OffHandCharges, "one move is not enough");
            input.PressAttack();                                    // Rake: two cuts, one move
            yield return Until(() => player.OffHandCharges == 1, 1.5f);
            Assert.AreEqual(1, player.OffHandCharges);
        }

        [UnityTest]
        public IEnumerator AThrowDoesNotDisturbTheCombo()
        {
            Place(6.8f, 0.02f);
            yield return new WaitForSeconds(0.1f);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 1f);
            input.PressOffHand();
            yield return Until(() => player.OffHandCharges == 2, 0.3f);
            Assert.AreEqual(PlayerState.Attacking, player.State);
            Assert.AreEqual(ComboSlot.Groove, player.NextSlot);
            input.PressAttack();
            yield return Until(() => player.CurrentMoveId == MoveIds.Rake, 1f);
        }

        [UnityTest]
        public IEnumerator EveryOffHandHitsAndIsGoneInTheEnd([ValueSource(nameof(AllHands))] string id)
        {
            OffHand hand = OffHands.Find(id);
            player.EquipOffHand(id);
            float reach = hand.Kind == OffHandKind.Lob ? 8.2f : hand.Kind == OffHandKind.Bomb ? 7.5f : 4.4f;
            Place(8f - reach, 0.02f);
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(hand.Charges, player.OffHandCharges);
            int bursts = 0;
            GameEvents.OffHandBurst += (which, at) => bursts++;
            input.PressOffHand();
            yield return Until(() => foe.Hits.Count > 0, 3f);
            yield return Until(() => player.InTheAir == 0, 8f);
            int expected = hand.Kind == OffHandKind.Sticky ? 2 : hand.Kind == OffHandKind.Hover ? OffHands.Pulses : hand.Kind == OffHandKind.Return || hand.Kind == OffHandKind.Bounce ? 2 : 1;
            Assert.GreaterOrEqual(foe.Hits.Count, expected);
            Assert.LessOrEqual(foe.Hits.Count, 3 + (hand.Kind == OffHandKind.Hover ? 1 : 0));
            if (hand.Kind == OffHandKind.Return) Assert.AreEqual(1, player.OffHandCharges, "caught again");
            if (hand.Kind == OffHandKind.Bomb || hand.Kind == OffHandKind.Sticky) Assert.AreEqual(1, bursts);
        }

        [UnityTest]
        public IEnumerator RavenQuillHangsThenFindsTheBossWhereverHeIs()
        {
            player.EquipOffHand(OffHands.RavenQuill);
            Place(1f, 0.02f);
            Thing bell = Block("Bell", 10, new Vector2(8f, 3.5f), Vector2.one).AddComponent<Thing>();
            foe.transform.position = new Vector3(12f, 6f);
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(0.1f);
            int left = 0;
            GameEvents.OffHandBurst += (id, at) => left++;
            input.PressOffHand();
            yield return new WaitForSeconds(0.6f);
            Assert.IsEmpty(foe.Hits, "it hangs in the air");
            foe.Ready = false;
            foe.transform.position = new Vector3(2f, 7f);
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(0, left, "it waits while he is out of reach");
            foe.Ready = true;
            yield return Until(() => foe.Hits.Count == 1, 1f);
            Assert.AreEqual(1, left);
            Assert.AreEqual(9f, foe.Hits[0].Amount, 1f);
            Assert.AreEqual(0, bell.Struck, "a bell is nobody to look for");
            yield return Until(() => player.InTheAir == 0, 1f);
        }

        [UnityTest]
        public IEnumerator AThrownThingRingsABellAndFliesOn()
        {
            Thing bell = Block("Bell", 10, new Vector2(5.5f, 1f), Vector2.one).AddComponent<Thing>();
            input.PressOffHand();
            yield return Until(() => foe.Hits.Count == 1, 1f);
            Assert.AreEqual(1, bell.Struck);
        }

        [UnityTest]
        public IEnumerator CatchingTheDubplateAgainAndAgainNeedsTheSwordInBetween()
        {
            player.EquipOffHand(OffHands.Dubplate);
            input.PressOffHand();
            yield return Until(() => player.OffHandCharges == 0, 1f);
            yield return Until(() => player.OffHandCharges == 1, 3f);
            input.PressOffHand();
            yield return Until(() => player.OffHandCharges == 0, 1f);
            int caught = 0;
            GameEvents.OffHandCaught += who => caught++;
            yield return Until(() => caught == 1, 3f);
            Assert.AreEqual(0, player.OffHandCharges);
            Place(6.8f, 0.02f);
            yield return new WaitForSeconds(0.1f);
            input.PressAttack();
            yield return Until(() => player.OffHandCharges == 1, 1f);
        }

        [UnityTest]
        public IEnumerator NothingIsThrownThroughAWall()
        {
            player.EquipOffHand(OffHands.LaserDisc);
            Place(13.6f, 0.02f);
            player.Face(1f);
            int bounced = 0;
            GameEvents.OffHandBounced += (id, at) => { bounced++; Assert.Less(at.x, 14.05f); };
            yield return new WaitForSeconds(0.1f);
            input.PressOffHand();
            yield return Until(() => foe.Hits.Count > 0, 2f);
            Assert.GreaterOrEqual(bounced, 1);
        }

        [UnityTest]
        public IEnumerator NobodyHangsOnTheWayToTheNextPlace()
        {
            player.Travelling = true;
            Place(0.6f, 8f);
            input.Move = Vector2.left;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime) { Assert.AreNotEqual(PlayerState.OnWall, player.State); yield return null; }
        }

        private static IEnumerable<string> AllHands => Array.ConvertAll(OffHands.All, h => h.Id);

        [UnityTest]
        public IEnumerator LosingControlTakesThrownThingsAwayAndANewFightFillsUp()
        {
            player.EquipOffHand(OffHands.MirrorBall);
            input.PressOffHand();
            yield return Until(() => player.InTheAir == 1, 1f);
            player.SetControlEnabled(false);
            Assert.AreEqual(0, player.InTheAir);
            player.SetControlEnabled(true);
            Assert.AreEqual(0, player.OffHandCharges);
            player.Vitals.RefillForEncounter();
            Assert.AreEqual(1, player.OffHandCharges);
        }

        // ---------- Walls ----------

        [UnityTest]
        public IEnumerator HeHangsThenSlidesToTheFloor()
        {
            yield return Grab(7f);
            float y = player.transform.position.y;
            Assert.AreEqual(1f, player.Facing, "he looks out");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(y, player.transform.position.y, 0.05f, "hangs");
            Assert.IsFalse(player.IsSliding);
            yield return new WaitForSeconds(0.6f);
            Assert.IsTrue(player.IsSliding);
            Assert.Less(player.transform.position.y, y - 0.5f);
            yield return Until(() => player.State == PlayerState.Grounded, 4f);
        }

        [UnityTest]
        public IEnumerator WallJumpsCarryHimAwayAndGetWeakerOnTheSameWall()
        {
            var heights = new List<float>();
            yield return Grab(18f);
            for (int i = 0; i < 2; i++)
            {
                float from = player.transform.position.y, top = from, far = 0f;
                input.JumpHeld = true;
                input.PressJump();
                yield return Until(() => player.State == PlayerState.Airborne, 0.5f);
                yield return Until(() =>
                {
                    top = Mathf.Max(top, player.transform.position.y);
                    far = Mathf.Max(far, player.transform.position.x);
                    return player.State == PlayerState.OnWall || player.State == PlayerState.Grounded;
                }, 3f);
                Assert.Greater(far, 0.9f);
                heights.Add(top - from);
                if (player.State == PlayerState.Grounded) break;
                Assert.IsTrue(player.IsSliding, "no second hang on the same wall");
            }
            Assert.Greater(heights.Count, 1);
            Assert.Greater(heights[0], 2f);
            for (int i = 1; i < heights.Count; i++) Assert.Less(heights[i], heights[i - 1]);
        }

        [UnityTest]
        public IEnumerator NobodyClimbsForever()
        {
            yield return Grab(3f);
            float top = 0f, end = Time.time + 8f;
            input.JumpHeld = true;
            while (Time.time < end)
            {
                input.PressJump();
                top = Mathf.Max(top, player.transform.position.y);
                yield return null;
            }
            Assert.Less(top, 13f);
        }

        [UnityTest]
        public IEnumerator HeAttacksAndThrowsOutwardsFromTheWall()
        {
            yield return Grab();
            input.PressOffHand();
            yield return Until(() => player.OffHandCharges == 2, 0.5f);
            Assert.AreEqual(PlayerState.OnWall, player.State);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
            Assert.AreEqual(1f, player.Facing);
        }

        [UnityTest]
        public IEnumerator DownLetsGoAndTheFloorIsNoPlaceToHang()
        {
            yield return Grab();
            input.Move = Vector2.down;
            yield return Until(() => player.State == PlayerState.Airborne, 0.5f);
            yield return Until(() => player.State == PlayerState.Grounded, 2f);
            input.Move = Vector2.left;
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(PlayerState.Grounded, player.State);
            Block("Crate", 8, new Vector2(5f, 0.5f), new Vector2(1f, 1f));
            Place(4f, 1.2f);
            input.Move = Vector2.right;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime) { Assert.AreNotEqual(PlayerState.OnWall, player.State, "a crate is not a wall"); yield return null; }
        }

        [UnityTest]
        public IEnumerator ABlowOrALockTakesHimOffTheWall()
        {
            yield return Grab();
            player.Vitals.ReceiveHit(new DamageInfo { AttackId = "blow", Team = Team.Boss, Amount = 5f, Direction = Vector2.right, Knockback = 4f, Point = player.transform.position });
            Assert.AreEqual(PlayerState.Hurt, player.State);
            yield return Grab(12f);
            player.SetControlEnabled(false);
            yield return new WaitForSeconds(1.5f);
            Assert.Less(player.transform.position.y, 0.2f, "he falls like anyone else");
        }
    }
}

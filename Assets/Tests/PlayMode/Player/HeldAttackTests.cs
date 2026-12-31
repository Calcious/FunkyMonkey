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
    /// <summary>
    /// The auto-combo must not cost anything: every move lands the same blows for the same damage, whether attack is held or
    /// pressed anew each time a move is over. Each move is played twice: among its own set, and among strangers.
    /// </summary>
    public class HeldAttackTests
    {
        private const float Speed = 3f;             // the clock runs faster, the physics steps stay the same

        private readonly List<GameObject> spawned = new List<GameObject>();
        private readonly List<string> begun = new List<string>();
        private PlayerController player;
        private ScriptedPlayerInput input;
        private TargetDummy dummy;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return EmptyStage.Clear();
            SharedState.DropTestHandlers();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            Clear();
            SharedState.DropTestHandlers();
        }

        private void Clear()
        {
            foreach (GameObject go in spawned) if (go != null) Object.DestroyImmediate(go);
            spawned.Clear();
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

        private static readonly string[][] Owners =
        {
            MoveIds.Starting, MoveIds.MetalGoat, MoveIds.SynthHawk, MoveIds.KurtCrowbain, MoveIds.BassPeacock, MoveIds.McBamboo, MoveIds.PunkRat, MoveIds.EmoOwl, MoveIds.Flamingo, MoveIds.Mantis, MoveIds.True
        };

        public static IEnumerable<string> Combos()
        {
            for (int i = 0; i < Owners.Length; i++) yield return string.Join(" ", Owners[i]);
            for (int i = 0; i < Owners.Length; i++)
            {
                int first = i;
                yield return string.Join(" ", Enumerable.Range(0, 5).Select(slot => Owners[(first + slot * 2) % Owners.Length][slot]));
            }
        }

        [Test]
        public void TheseCombosHoldEveryMoveTwice()
        {
            string[] all = Combos().SelectMany(c => c.Split(' ')).ToArray();
            foreach (string id in MoveIds.All) Assert.AreEqual(2, all.Count(m => m == id), id);
        }

        private IEnumerator Play(string[] moves, bool held, List<DamageInfo> into)
        {
            Clear();
            begun.Clear();
            Block("Floor", 8, new Vector2(0f, -0.5f), new Vector2(80f, 1f));
            var go = new GameObject("Player");
            spawned.Add(go);
            go.transform.position = new Vector3(0f, 0.02f);
            player = PlayerFactory.Configure(go, null, null);
            player.CriticalRoll = () => 1f;
            player.EchoRoll = player.RoutineRoll = () => 0f;   // whatever can echo does
            player.Flow.Roll = () => 0.99f;
            player.Input = input = new ScriptedPlayerInput();
            dummy = Block("Boss", 10, new Vector2(1.9f, 1.2f), new Vector2(1.4f, 2.4f)).AddComponent<TargetDummy>();
            Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = (string[])moves.Clone() }, out string error), error);
            GameEvents.PlayerAttackStarted -= Begin; GameEvents.PlayerAttackStarted += Begin;
            Time.timeScale = 10f;
            yield return new WaitForSeconds(6.5f);   // Showtime and Showboat have to be the same for both
            Time.timeScale = Speed;
            player.HoldToAttack = held;
            input.AttackHeld = held;
            for (int i = 0; i < moves.Length; i++)
            {
                int number = i;
                if (!held)
                {
                    yield return Until(() => player.State != PlayerState.Attacking, 3f, "the end of move " + number);
                    input.PressAttack();
                }
                yield return Until(() => begun.Count > number, 3f, "move " + number);
            }
            input.AttackHeld = false;
            yield return Until(() => player.State != PlayerState.Attacking, 3f, "the end");
            yield return new WaitForSeconds(1f);
            into.AddRange(dummy.Hits);
        }

        private void Begin(GameObject who, string id, ComboSlot slot) => begun.Add(id);

        private static string Tell(List<DamageInfo> hits) => string.Join("\n", hits.GroupBy(h => (h.Echo ? "echo of " : "") + h.AttackId).OrderBy(g => g.Key)
            .Select(g => g.Key + ": " + string.Join(", ", g.Select(h => h.Amount.ToString("0.0")))));

        [UnityTest]
        public IEnumerator HoldingAttackLosesNothing([ValueSource(nameof(Combos))] string combo)
        {
            string[] moves = combo.Split(' ');
            List<DamageInfo> pressed = new List<DamageInfo>(), held = new List<DamageInfo>();
            yield return Play(moves, false, pressed);
            yield return Play(moves, true, held);
            Assert.AreEqual(Tell(pressed), Tell(held));
            foreach (string id in moves)
            {
                int blows = player.library.Find(id).hits.Count;
                int struck = held.Count(h => !h.Echo && MoveIds.Shown(h.AttackId) == id);
                Assert.That(struck, Is.InRange(blows - 1, blows), id);   // a move that springs back can miss once, pressed or held
                if (player.EchoChance > 0) Assert.AreEqual(struck, held.Count(h => h.Echo && MoveIds.Shown(h.AttackId) == id), "echo of " + id);
            }
        }
    }
}

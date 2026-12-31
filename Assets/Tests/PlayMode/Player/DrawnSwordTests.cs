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
    /// <summary>Funky's pictures with every clip of the drawn sword, also before the artist has drawn them: a missing one borrows the usual pictures.</summary>
    internal static class SwordClips
    {
        private static readonly string[] Twins = { "idle", "run", "jump", "air_jump", "fall", "land", "quick_draw", "execution" };

        public static SpriteAnimSet Set(bool complete = true)
        {
            SpriteAnimSet real = OutfitLibrary.Load().Find(OutfitIds.Classic), set = ScriptableObject.CreateInstance<SpriteAnimSet>();
            set.clips.AddRange(real.clips);
            if (!complete)
            {
                set.clips.RemoveAll(c => c.name.EndsWith(PlayerController.DrawnClip) || c.name.StartsWith(PlayerController.FlourishPrefix) || c.name == PlayerController.SheatheClip);
                return set;
            }
            foreach (string clip in Twins) Borrow(set, clip + PlayerController.DrawnClip, clip);
            foreach (string clip in new[] { "flourish_funky", "flourish_owl", "flourish_punk", PlayerController.SheatheClip }) Borrow(set, clip, "idle_fidget");
            return set;
        }

        private static void Borrow(SpriteAnimSet set, string name, string from)
        {
            if (set.Find(name) != null) return;
            SpriteClip usual = set.Find(from);
            set.clips.Add(new SpriteClip { name = name, frames = usual.frames, fps = usual.fps, loop = usual.loop });
        }
    }

    /// <summary>Drawing and sheathing the katana by button, on an empty floor. It is style: the fight must not notice.</summary>
    public class DrawnSwordTests
    {
        private readonly List<Object> spawned = new List<Object>();
        private PlayerController player;
        private ScriptedPlayerInput input;
        private int clicks, drawn;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return EmptyStage.Clear();
            SharedState.DropTestHandlers();
            Block("Floor", 8, new Vector2(0f, -0.5f), new Vector2(200f, 1f));
            clicks = drawn = 0;
            GameEvents.SwordDrawn += who => { drawn++; if (player.IsFlourishing) Assert.IsFalse(Pose() is { Sheathed: true }, "the picture shows the blade already"); };
            GameEvents.SwordSheathed += who => clicks++;
            yield return NewFunky(SwordClips.Set());
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;
            foreach (Object o in spawned) if (o != null) Object.DestroyImmediate(o);
            spawned.Clear();
            SharedState.DropTestHandlers();
            Assert.AreEqual(1f, Time.timeScale);
        }

        private IEnumerator NewFunky(SpriteAnimSet set)
        {
            if (player != null) Object.DestroyImmediate(player.gameObject);
            var go = new GameObject("Player");
            spawned.Add(go);
            if (set != null) spawned.Add(set);
            go.transform.position = new Vector3(0f, 0.02f);
            player = PlayerFactory.Configure(go, null, set);
            player.CriticalRoll = player.EchoRoll = player.RoutineRoll = player.Flow.Roll = () => 0.999f;
            player.Input = input = new ScriptedPlayerInput();
            yield return Until(() => player.State == PlayerState.Grounded && (set == null || Clip == "idle"), 1f);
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
        private string Clip => player.animator.Current;
        private KatanaPose? Pose() => KatanaFrames.Load().TryFind(player.animator.set, player.spriteRenderer.sprite, out KatanaPose pose) ? pose : (KatanaPose?)null;

        private static IEnumerator Until(Func<bool> done, float timeout)
        {
            for (float end = Time.time + timeout; !done() && Time.time < end;) yield return new WaitForFixedUpdate();
            Assert.IsTrue(done(), "Timed out");
        }

        private HitOutcome Hurt() => player.Vitals.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 10f, Direction = Vector2.left, Knockback = 3f });

        private IEnumerator Draw()
        {
            input.PressSword();
            yield return Until(() => player.IsFlourishing, 0.5f);
        }

        [UnityTest]
        public IEnumerator TheButtonDrawsWithAFlourishAndSheathesWithAClick()
        {
            Assert.IsFalse(player.SwordOut, "every scene starts sheathed");
            yield return Draw();
            Assert.AreEqual("flourish_funky", Clip);
            Assert.IsTrue(player.SwordOut);
            Assert.AreEqual(0, drawn, "not before one sees the blade");
            yield return Until(() => Pose() is { Sheathed: false }, 2f);
            yield return new WaitForSeconds(0.05f);
            Assert.AreEqual(1, drawn, "with that picture");
            yield return Until(() => !player.IsFlourishing, 4f);
            Assert.AreEqual(1, drawn);
            Assert.AreEqual("idle_drawn", Clip);
            Assert.AreEqual(0, clicks);

            input.PressSword();
            yield return Until(() => player.IsFlourishing, 0.5f);
            Assert.AreEqual(PlayerController.SheatheClip, Clip);
            yield return Until(() => !player.IsFlourishing, 4f);
            Assert.AreEqual("idle", Clip);
            Assert.IsFalse(player.SwordOut);
            Assert.AreEqual(1, clicks);
        }

        [UnityTest]
        public IEnumerator EveryKatanaHasItsFlourishOrFunkysOwn()
        {
            foreach (Katana katana in Katanas.All)
            {
                player.EquipGear(katana.Id, null);
                input.PressSword();
                yield return Until(() => player.SwordOut, 0.5f);
                string own = PlayerController.FlourishPrefix + katana.Art;
                Assert.AreEqual(player.animator.set.Find(own) != null ? own : "flourish_funky", Clip);
                input.PressSword();
                yield return Until(() => !player.SwordOut, 0.5f);
            }
        }

        [UnityTest]
        public IEnumerator EverythingHeCanDoCutsItShortAtOnce([Values("attack", "jump", "tech", "throw", "heal", "hit", "walk", "remix")] string what, [Values] bool drawing)
        {
            Dummy(6f);
            if (what == "heal") { Hurt(); yield return Until(() => player.State == PlayerState.Grounded && Clip == "idle", 2f); }
            if (what == "remix") { player.EquipRemixAttack(RemixAttacks.FunkyExplosion); player.RemixCinematics = false; player.FillRemixMeter(); }
            yield return Draw();
            if (!drawing)
            {
                input.PressSword();
                yield return Until(() => !player.SwordOut, 0.5f);
            }
            Assert.IsTrue(player.IsFlourishing);
            string shown = Clip;
            int thrown = 0;
            GameEvents.OffHandThrown += (who, id, at, way) => thrown++;
            Func<bool> acts = null;
            switch (what)
            {
                case "attack": input.PressAttack(); acts = () => player.State == PlayerState.Attacking; break;
                case "jump": input.PressJump(); acts = () => player.State == PlayerState.Airborne; break;
                case "tech": input.PressMoveTech(); acts = () => player.State == PlayerState.MoveTech; break;
                case "throw": input.PressOffHand(); acts = () => thrown > 0; break;
                case "heal": input.PressHeal(); acts = () => player.State == PlayerState.Healing; break;
                case "remix": input.PressRemix(); acts = () => player.IsPerforming; break;
                case "walk": input.Move = Vector2.right; acts = () => !player.IsFlourishing; break;
                case "hit":
                    Hurt();
                    Assert.AreEqual(PlayerState.Hurt, player.State);
                    Assert.IsFalse(player.IsFlourishing, "with the blow itself");
                    acts = () => true;
                    break;
            }
            for (float end = Time.time + 0.3f; !acts() && Time.time < end;)
            {
                Assert.IsTrue(player.IsFlourishing, "nothing but the act itself ends it");
                yield return new WaitForFixedUpdate();
            }
            Assert.IsTrue(acts(), "he acts as if he had only stood there");
            Assert.IsFalse(player.IsFlourishing, "in the same step");
            Assert.AreNotEqual(shown, Clip);
            if (what == "walk") Assert.Less(player.transform.position.x, 0.1f, "with his first step");
            if (what != "attack" && what != "remix") Assert.AreEqual(drawing, player.SwordOut, "cut short while drawing it is out, while sheathing it is in");
            Assert.AreEqual(0, clicks, "a sheathing that was cut short does not click");
            Assert.AreEqual(0, drawn, "nor does a flourish that was cut short before the blade was out");
            input.Move = Vector2.zero;
            if (what == "remix") for (float end = Time.realtimeSinceStartup + 8f; player.IsPerforming && Time.realtimeSinceStartup < end;) yield return null;
        }

        [UnityTest]
        public IEnumerator TheFirstSwingLeavesItOutAndExecutionPutsItAway()
        {
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
            Assert.AreEqual("quick_draw", Clip, "from the sheath");
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            Assert.IsTrue(player.SwordOut);
            Assert.AreEqual(0, drawn, "an attack has its own sounds");
            Assert.IsFalse(player.IsFlourishing, "no flourish in a fight");
            Assert.AreEqual("idle_drawn", Clip);
            yield return new WaitForSeconds(1f);

            var clips = new List<string>();
            GameEvents.PlayerAttackStarted += (who, id, slot) => clips.Add(Clip);
            for (float end = Time.time + 6f; clips.Count < 5 && Time.time < end;) { input.PressAttack(); yield return new WaitForFixedUpdate(); }
            CollectionAssert.AreEqual(new[] { "quick_draw_drawn", "rake", "banana_boogie", "cyclone", "execution_drawn" }, clips);
            Assert.IsTrue(player.SwordOut);
            // the presses are still in the buffer, but they end long before he may cancel
            yield return Until(() => player.State == PlayerState.Grounded, 2f);
            Assert.IsFalse(player.SwordOut, "Execution ends in the sheath");
            Assert.AreEqual("idle", Clip);
            Assert.AreEqual(0, clicks);
        }

        [UnityTest]
        public IEnumerator AnExecutionBrokenOffKeepsItOut()
        {
            for (float end = Time.time + 6f; player.CurrentMoveId != MoveIds.Execution && Time.time < end;) { input.PressAttack(); yield return new WaitForFixedUpdate(); }
            yield return new WaitForSeconds(0.55f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 0.2f);
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            Assert.IsTrue(player.SwordOut, "the blade was in the air when he dodged");
        }

        [UnityTest]
        public IEnumerator WithTheBladeOutHeMovesWithTheBladeOut()
        {
            yield return Draw();
            input.Move = Vector2.right;
            yield return Until(() => Clip == "run_drawn", 0.5f);
            input.Move = Vector2.zero;
            input.PressJump();
            yield return Until(() => Clip == "jump_drawn", 0.5f);
            input.PressJump();
            yield return Until(() => Clip == "air_jump_drawn", 0.5f);
            yield return Until(() => Clip == "fall_drawn", 2f);
            yield return Until(() => Clip == "land_drawn", 2f);
            yield return Until(() => Clip == "idle_drawn", 1f);
        }

        [UnityTest]
        public IEnumerator OnTheMoveItIsSimplyOutOrInAndInTheAirNothingHappens()
        {
            input.Move = Vector2.right;
            yield return Until(() => Clip == "run", 0.5f);
            input.PressSword();
            yield return Until(() => player.SwordOut, 0.3f);
            Assert.IsFalse(player.IsFlourishing);
            Assert.AreEqual(1, drawn, "at once");
            yield return Until(() => Clip == "run_drawn", 0.1f);
            input.PressSword();
            yield return Until(() => !player.SwordOut, 0.3f);
            Assert.AreEqual(1, clicks);
            input.Move = Vector2.zero;
            input.PressJump();
            yield return Until(() => player.State == PlayerState.Airborne, 0.3f);
            input.PressSword();
            yield return Until(() => player.State == PlayerState.Grounded, 3f);
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(player.SwordOut);
        }

        [UnityTest]
        public IEnumerator WithoutTheNewClipsHeLooksAsBefore()
        {
            yield return NewFunky(SwordClips.Set(false));
            input.PressSword();
            yield return Until(() => player.SwordOut, 0.5f);
            Assert.IsFalse(player.IsFlourishing);
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual("idle", Clip);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
            Assert.AreEqual("quick_draw", Clip);
            yield return Until(() => player.State == PlayerState.Grounded, 1f);
            input.PressSword();
            yield return Until(() => !player.SwordOut, 0.5f);
            Assert.AreEqual(1, clicks);
        }

        [UnityTest]
        public IEnumerator WithoutAnyPicturesTheFightGoesOn()
        {
            yield return NewFunky(null);
            input.PressSword();
            yield return Until(() => player.SwordOut, 0.5f);
            input.PressAttack();
            yield return Until(() => player.State == PlayerState.Attacking, 0.5f);
        }

        [UnityTest]
        public IEnumerator LockedTheButtonDoesNothingAndAPoseWithoutTheBladePutsItAwayFirst()
        {
            player.SetControlEnabled(false);
            input.PressSword();
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(player.SwordOut);
            player.SetControlEnabled(true);
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(player.SwordOut, "nor afterwards");

            yield return Draw();
            player.SetControlEnabled(false);
            Assert.IsFalse(player.IsFlourishing, "a scene ends it");
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual("idle_drawn", Clip);
            player.SetLockedPose("look_up");
            yield return Until(() => Clip == PlayerController.SheatheClip, 0.2f);
            yield return Until(() => Clip == "look_up", 3f);
            Assert.IsFalse(player.SwordOut);
            Assert.AreEqual(1, clicks);
        }

        [UnityTest]
        public IEnumerator TheWinSheathesByItselfAndClicksWithThatPicture([Values] bool bladeOut)
        {
            if (bladeOut)
            {
                yield return Draw();
                yield return Until(() => !player.IsFlourishing, 4f);
            }
            player.SetControlEnabled(false);
            yield return new WaitForSeconds(0.1f);
            player.SetLockedPose("victory");
            yield return Until(() => PlayerController.IsClipOrTwin(Clip, "victory"), 0.1f);
            Assert.AreEqual(bladeOut, Pose() is { Sheathed: false }, "it begins as he stands there");
            yield return Until(() => Pose() is { Sheathed: false }, 1f);
            while (Pose() is { Sheathed: false })
            {
                Assert.AreEqual(0, clicks, "not while the blade is out");
                Assert.IsTrue(PlayerController.IsClipOrTwin(Clip, "victory"));
                yield return null;
            }
            yield return new WaitForSeconds(0.06f);
            Assert.AreEqual(1, clicks);
            Assert.IsFalse(player.SwordOut);
            yield return Until(() => player.animator.Finished, 3f);
            Assert.IsTrue(PlayerController.IsClipOrTwin(Clip, "victory"), "he holds the end of the pose");
            Assert.AreEqual(1, clicks);
        }

        [UnityTest]
        public IEnumerator PauseHoldsTheFlourish()
        {
            yield return Draw();
            yield return new WaitForSeconds(0.2f);
            Time.timeScale = 0f;
            yield return null;
            Sprite shown = player.spriteRenderer.sprite;
            yield return new WaitForSecondsRealtime(0.5f);
            Sprite later = player.spriteRenderer.sprite;
            Time.timeScale = 1f;
            Assert.AreSame(shown, later);
            Assert.IsTrue(player.IsFlourishing);
            yield return Until(() => !player.IsFlourishing, 4f);
            Assert.AreEqual("idle_drawn", Clip);
        }

        [UnityTest]
        public IEnumerator DeathAndANewStartPutItAway()
        {
            yield return Draw();
            player.Vitals.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 9999f, Direction = Vector2.left });
            Assert.AreEqual(PlayerState.Dead, player.State);
            Assert.IsFalse(player.IsFlourishing);
            input.PressSword();
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(PlayerState.Dead, player.State);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(player.SwordOut);
            Assert.AreEqual("idle", Clip);
        }

        [UnityTest]
        public IEnumerator AFlourishGivesNothing()
        {
            float health = player.Vitals.Health;
            yield return Draw();
            Assert.IsFalse(player.Vitals.IsEvading);
            Assert.AreEqual(1f, player.Vitals.DamageTaken);
            Hurt();
            Assert.AreEqual(health - 10f, player.Vitals.Health, 0.01f);
        }

        // ---------- The fight does not notice ----------

        private static readonly string[][] Combos = { MoveIds.Starting, MoveIds.MetalGoat, MoveIds.SynthHawk, MoveIds.KurtCrowbain, MoveIds.BassPeacock, MoveIds.McBamboo, MoveIds.PunkRat, MoveIds.EmoOwl, MoveIds.Flamingo,
            new[] { MoveIds.SignHereRemix, MoveIds.FinePrintRemix, MoveIds.LeafSwayRemix, MoveIds.SwarmRemix, MoveIds.FinalCutRemix },
            new[] { MoveIds.TrueQuickDraw, MoveIds.TrueRake, MoveIds.TrueBananaBoogie, MoveIds.TrueCyclone, MoveIds.TrueExecution } };

        /// <summary>The same presses in the same steps, once from the sheath and once with the blade out: every step of the fight has to be the same.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator EveryStepOfEveryAttackIsTheSameWithTheBladeInAndOut([Values(0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10)] int which)
        {
            string[] combo = Combos[which];
            var runs = new List<string>[2];
            for (int run = 0; run < 2; run++)
            {
                Time.captureDeltaTime = Time.fixedDeltaTime;
                yield return NewFunky(SwordClips.Set());
                Assert.IsTrue(player.SetLoadout(new ComboLoadout { moveIds = combo }, out string error), error);
                // The buffers run on the real clock, which is never the same twice. Here a press counts for exactly the next step.
                player.tuning.attackBuffer = player.tuning.jumpBuffer = player.tuning.moveTechBuffer = 1e-6f;
                TargetDummy dummy = Dummy(2f);
                // Both runs begin equally long after he appeared (some moves count the time he stood still) and in the middle of a step, so that every picture has exactly one step.
                if (run == 1) input.PressSword();
                for (int i = 0; i < 200; i++) yield return new WaitForFixedUpdate();
                yield return null;
                Time.captureDeltaTime = Time.fixedDeltaTime * 1.5f - (float)(Time.timeAsDouble - Time.fixedTimeAsDouble);
                yield return null;
                Time.captureDeltaTime = Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
                Assert.IsFalse(player.IsFlourishing);
                Assert.AreEqual(run == 1, player.SwordOut);
                var log = runs[run] = new List<string>();
                int step = 0, hits = 0;
                Action<GameObject, string, ComboSlot> started = (who, id, slot) => log.Add($"{step} starts {id}");
                Action<GameObject, string, Vector2, float> active = (who, id, at, way) => log.Add($"{step} strikes {id} at {at.x:F3} {at.y:F3} {way}");
                GameEvents.PlayerAttackStarted += started;
                GameEvents.AttackActive += active;
                // first whole combos with buffered presses, then one that a Move Tech and a jump cut into, then a pause that lets it run out
                for (; step < 700; step++)
                {
                    if (step < 420 && step % 3 == 0 || step >= 470 && step < 560 && step % 7 == 0) input.PressAttack();
                    if (step == 505) input.PressMoveTech();
                    if (step == 540) input.PressJump();
                    yield return new WaitForFixedUpdate();
                    for (; hits < dummy.Hits.Count; hits++) log.Add($"{step} hits {dummy.Hits[hits].AttackId} {dummy.Hits[hits].Amount:F3} {dummy.Hits[hits].Stagger:F3} {dummy.Hits[hits].Hitstop:F3} {dummy.Hits[hits].Knockback:F3}");
                    log.Add($"{step} {player.State} {player.CurrentMoveId} {player.NextSlot} {player.transform.position.x:F3} {player.transform.position.y:F3} {player.Vitals.IsEvading}");
                }
                GameEvents.PlayerAttackStarted -= started;
                GameEvents.AttackActive -= active;
                Object.DestroyImmediate(dummy.gameObject);
            }
            Assert.Greater(runs[0].Count(l => l.Contains(" hits ")), 5);
            foreach (string id in combo) Assert.IsTrue(runs[0].Any(l => l.EndsWith("starts " + id)) || id == MoveIds.FreestyleRemix, id);
            for (int i = 0; i < Mathf.Min(runs[0].Count, runs[1].Count); i++) Assert.AreEqual(runs[0][i], runs[1][i], "before it: " + string.Join(" | ", runs[0].Skip(i - 4).Take(4)) + " and " + string.Join(" | ", runs[1].Skip(i - 4).Take(4)));
            Assert.AreEqual(runs[0].Count, runs[1].Count);
        }
    }
}

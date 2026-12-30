using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>The run over the falling bridge in the real scene: with skill, without it, and without doing anything at all.</summary>
    public class OwlBridgeTests
    {
        private string save;
        private EmoOwlBoss owl;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BridgeCourse course;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "owl_bridge.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static IEnumerator Until(System.Func<bool> done, float limit, string what)
        {
            for (float t = 0f; t < limit; t += Time.deltaTime)
            {
                if (done()) yield break;
                yield return null;
            }
            Assert.Fail("Timed out: " + what);
        }

        /// <summary>Straight to the third act, then the blow that breaks the window.</summary>
        private IEnumerator ToTheBridge()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.RetryBoss(BossIds.EmoOwl);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            owl = (EmoOwlBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            var bells = new OwlPilot(1f);
            for (float t = 0f; t < 140f && OwlBridgePilot.On(owl) == null; t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                input.Move = Vector2.zero;
                if (owl.Act == EmoOwlBoss.BelfryAct && !owl.stages.Busy) bells.Step(player, owl, input);
                else if (!owl.stages.Busy) owl.ReceiveHit(new DamageInfo { Amount = 5000f, Source = player.gameObject, Team = Team.Player, AttackId = "test" });
                yield return null;
            }
            bells.Dispose();
            course = OwlBridgePilot.On(owl);
            Assert.That(course, Is.Not.Null, "the bridge");
            input.Move = Vector2.zero;
            player.Vitals.RefillForEncounter();
        }

        /// <summary>Where he was in the last second, for the log when something goes wrong.</summary>
        private readonly System.Collections.Generic.Queue<string> steps = new System.Collections.Generic.Queue<string>();
        private int falls, catches;
        private float health, gaps, frames;

        private void Follow()
        {
            float at = course.Along(player.transform.position.x), gap = at - course.Edge;
            if (at > 5f && at < course.length && !course.Carrying) { gaps += gap; frames++; }
            steps.Enqueue($"{Time.time:0.00}: {at:0.0}/{player.transform.position.y - course.transform.position.y:0.0}{(player.IsGrounded ? "g" : "")} v{player.GetComponent<Rigidbody2D>().linearVelocity.y:0} edge {gap:0.0} dt {Time.deltaTime * 1000f:0}");
            while (steps.Count > 45) steps.Dequeue();
            if (player.Vitals.Health < health - 0.1f) Debug.Log($"Bridge: {health - player.Vitals.Health:0.0} health lost at {at:0.0}, gap {gap:0.0}, falls {course.Falls}, caught {course.Catches}");
            health = player.Vitals.Health;
            if (course.Falls + course.Catches > falls + catches) Debug.Log("Bridge: before it\n" + string.Join(" | ", steps));
            falls = course.Falls;
            catches = course.Catches;
        }

        /// <summary>Until the fourth act begins. What the player does is up to the test.</summary>
        private IEnumerator Cross(System.Action act, float limit, string shot)
        {
            int taken = 0;
            for (float t = 0f; t < limit && owl.stages.Busy; t += Time.deltaTime)
            {
                act();
                Follow();
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control on the way");
                Assert.That(player.Vitals.IsAlive, "the bridge never kills");
                if (shot != null && t > taken * 1.5f && taken < 24) yield return JourneyTests.Capture($"{shot}_{taken++:00}");
                yield return null;
            }
            input.Move = Vector2.zero;
            Assert.IsFalse(owl.stages.Busy, $"stuck at {course.Along(player.transform.position.x):0.0}");
            Assert.IsTrue(course.Finished);
        }

        private IEnumerator TheFourthActBegins()
        {
            yield return Until(() => owl.Act == EmoOwlBoss.SpireAct && owl.State != BossState.PhaseTransition, 8f, "act 4");
            Assert.That(player.transform.position.x, Is.InRange(owl.arena.minX - 2f, owl.arena.maxX + 2f), "Funky is in the spire");
            Assert.That(player.transform.position.y, Is.GreaterThan(owl.FloorY - 0.5f));
            Assert.That(owl.transform.position.x, Is.InRange(owl.arena.minX - 0.1f, owl.arena.maxX + 0.1f), "and so is the owl");
            Assert.That(player.Rush, Is.EqualTo(1f));
            Assert.That(owl.stages.view.Lead, Is.EqualTo(0f));
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Moonlit Spire"));
            float before = owl.Health;
            yield return Until(() => { owl.ReceiveHit(new DamageInfo { Amount = 5f, Source = player.gameObject, Team = Team.Player, AttackId = "test" }); return owl.Health < before; }, 6f, "he can be hurt again");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator ASimplePilotGetsAcross()
        {
            yield return ToTheBridge();
            float start = Time.time, health = player.Vitals.Health, owlHealth = owl.Health;
            yield return Cross(() => OwlBridgePilot.Step(player, course, input), 60f, "W4_course");
            float seconds = Time.time - start, lost = health - player.Vitals.Health;
            Debug.Log($"Owl's bridge: {seconds:0.0}s, {course.Falls} falls, caught {course.Catches} times, {lost:0} health lost, the collapse {gaps / Mathf.Max(1f, frames):0.0} behind him");
            Assert.That(seconds, Is.InRange(24f, 42f));
            Assert.That(course.Falls + course.Catches, Is.LessThanOrEqualTo(2), "every jump can be made");
            Assert.That(owl.Health, Is.GreaterThanOrEqualTo(owlHealth), "the owl cannot be hurt on the way");
            yield return TheFourthActBegins();
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator StandingStillIsCarriedAlongAndNeverKilled()
        {
            yield return ToTheBridge();
            player.Vitals.Spend(player.Vitals.Health - 12f);
            yield return Cross(() => input.Move = Vector2.zero, 90f, null);
            Assert.That(course.Catches, Is.GreaterThanOrEqualTo(3));
            Assert.That(player.Vitals.Health, Is.InRange(0.5f, 11.9f), "it costs health, never the last of it");
            yield return TheFourthActBegins();
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator JustRunningFallsAndIsSetBackOnSolidGround()
        {
            yield return ToTheBridge();
            float health = player.Vitals.Health;
            bool carried = false;
            int landings = 0;
            yield return Cross(() =>
            {
                input.Move = Vector2.right;
                if (carried && !course.Carrying)
                {
                    landings++;
                    float at = course.Along(player.transform.position.x);
                    Assert.IsTrue(at >= course.length || course.spans.Exists(s => at > s.start && at < s.to), $"set down on solid ground, not at {at:0.0}");
                    Assert.IsTrue(player.Vitals.IsInvulnerable, "with a moment to breathe");
                }
                carried = course.Carrying;
            }, 90f, null);
            Assert.That(course.Falls, Is.GreaterThanOrEqualTo(5));
            Assert.That(landings, Is.GreaterThanOrEqualTo(5));
            Assert.That(health - player.Vitals.Health, Is.GreaterThan(10f), "falling hurts");
            yield return TheFourthActBegins();
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator RunningBackLeadsNowhereElse()
        {
            yield return ToTheBridge();
            float start = Time.time, health = player.Vitals.Health;
            yield return Cross(() => input.Move = Vector2.left, 90f, null);
            Debug.Log($"Bridge, running back: {Time.time - start:0.0}s, {health - player.Vitals.Health:0} health lost");
            Assert.That(Time.time - start, Is.GreaterThan(BridgeLayout.Length / 7f + 4f), "falling is not faster than running");
            Assert.That(health - player.Vitals.Health, Is.GreaterThan(30f), "and it costs");
            yield return TheFourthActBegins();
        }

        /// <summary>Uses the technique whenever it is ready, on the ground and over every gap.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator AMoveTechNeitherSkipsNorSticks([Values(MoveTechIds.PhaseShift, MoveTechIds.ShadowGlide)] string tech)
        {
            yield return ToTheBridge();
            player.EquipMoveTech(tech);
            float start = Time.time, last = course.Along(player.transform.position.x), still = 0f, longest = 0f, where = 0f;
            int seen = 0, used = 0;
            System.Action<GameObject, Vector2, float> glint = (_, _, _) => seen++;
            System.Action<GameObject, string> use = (_, _) => used++;
            GameEvents.BossGlint += glint;
            GameEvents.MoveTechUsed += use;
            yield return Cross(() =>
            {
                OwlBridgePilot.Step(player, course, input);
                if (player.State != PlayerState.MoveTech) input.PressMoveTech();
                float at = course.Along(player.transform.position.x);
                bool onward = Mathf.Abs(at - last) > 0.05f;
                still = onward ? 0f : still + Time.deltaTime;
                if (onward) last = at;
                if (still > longest)
                {
                    longest = still;
                    where = at;
                }
            }, 60f, null);
            GameEvents.BossGlint -= glint;
            GameEvents.MoveTechUsed -= use;
            float seconds = Time.time - start;
            Debug.Log($"Bridge with {tech}: {seconds:0.0}s, used {used} times, {course.Falls} falls, caught {course.Catches} times, {seen} dives, stood still at most {longest:0.0}s, at {where:0.0}");
            Assert.That(used, Is.GreaterThan(8));
            Assert.That(seen, Is.GreaterThanOrEqualTo(3), "the owl still gets his dives");
            Assert.That(seconds, Is.GreaterThan(BridgeLayout.Length / 9f), "nothing is skipped");
            Assert.That(longest, Is.LessThan(1f), "nothing holds him");
            yield return TheFourthActBegins();
        }
    }
}

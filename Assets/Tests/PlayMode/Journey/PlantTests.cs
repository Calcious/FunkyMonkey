using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Act 3 of Mainstream Mantis in the real scene, the pressing plant: with skill, without it, and without doing anything at all.</summary>
    public class PlantTests
    {
        private string save;
        private MainstreamMantisBoss mantis;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private PlantCourse course;
        private CalmOption calm;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "plant.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            calm?.Dispose();
            calm = null;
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

        /// <summary>Through the first two acts, until he runs out of the awards.</summary>
        /// <param name="stand">Where he stands in the awards when it begins, from 0 on the left to 1 on the right. Below 0 wherever he is.</param>
        private IEnumerator ToThePlant(float stand = -1f)
        {
            MainstreamMantisTests.Load();
            yield return null;
            yield return null;
            var director = Object.FindFirstObjectByType<EncounterDirector>();
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            input.Move = Vector2.right;
            yield return Until(() => director.State == EncounterState.Intro, 20f, "the introduction");
            input.Move = Vector2.zero;
            yield return Until(() => { director.SkipDialogue(); return director.State == EncounterState.Fighting; }, 12f, "the fight");
            mantis = (MainstreamMantisBoss)director.boss;
            for (float t = 0f; t < 40f && PlantPilot.On(mantis) == null; t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                input.Move = Vector2.zero;
                if (stand >= 0f && mantis.Act == MainstreamMantisBoss.SideAAct && !mantis.stages.Busy)
                {
                    float away = Mathf.Lerp(mantis.arena.minX + 0.5f, mantis.arena.maxX - 0.5f, stand) - player.transform.position.x;
                    if (Mathf.Abs(away) > 0.3f) { input.Move = new Vector2(Mathf.Sign(away), 0f); yield return null; continue; }
                }
                if (!mantis.stages.Busy) mantis.ReceiveHit(new DamageInfo { Amount = 9000f, Source = player.gameObject, Team = Team.Player, AttackId = "test" });
                yield return null;
            }
            course = PlantPilot.On(mantis);
            Assert.That(course, Is.Not.Null, "the plant");
            player.Vitals.RefillForEncounter();
            health = player.Vitals.Health;
            blows = 0;   // the same object runs all tests
            gaps = frames = 0f;
        }

        /// <summary>Where he was in the last second, for the log when something goes wrong.</summary>
        private readonly Queue<string> steps = new Queue<string>();
        private int falls, catches, blows;
        private float health, gaps, frames;

        private void Follow()
        {
            float at = course.Along(player.transform.position.x), gap = at - course.Edge;
            if (at > 5f && at < course.length && !course.Carrying) { gaps += gap; frames++; }
            steps.Enqueue($"{Time.time:0.00}: {at:0.0}/{player.transform.position.y - course.transform.position.y:0.0}{(player.IsGrounded ? "g" : "")} v{player.GetComponent<Rigidbody2D>().linearVelocity} move {input.Move.x:0.0} {player.State} edge {gap:0.0}");
            while (steps.Count > 40) steps.Dequeue();
            if (player.Vitals.Health < health - 0.1f) { blows++; Debug.Log($"Plant: {health - player.Vitals.Health:0.0} health lost at {at:0.0}, gap {gap:0.0}, falls {course.Falls}, caught {course.Catches}\nbefore it " + string.Join(" | ", steps)); }
            health = player.Vitals.Health;
            falls = course.Falls;
            catches = course.Catches;
        }

        /// <summary>Until he stands in the dock. What the player does is up to the test.</summary>
        private IEnumerator Cross(System.Action act, float limit, string shot)
        {
            int taken = 0;
            for (float t = 0f; t < limit && !course.Finished; t += Time.deltaTime)
            {
                act();
                Follow();
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control on the way");
                Assert.That(player.Vitals.IsAlive, "the plant never kills");
                if (shot != null && t > taken * 1.2f && taken < 34) yield return JourneyTests.Capture($"{shot}_{taken++:00}");
                yield return null;
            }
            input.Move = Vector2.zero;
            Assert.IsTrue(course.Finished, $"stuck at {course.Along(player.transform.position.x):0.0}");
        }

        /// <summary>Out of the dock with the lift, and the fight goes on.</summary>
        private IEnumerator TheFourthActBegins(string shot = null)
        {
            int taken = 0;
            for (float t = 0f; t < 15f && !(mantis.Act == MainstreamMantisBoss.SideBAct && mantis.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                if (shot != null && t > taken * 0.6f && taken < 10) yield return JourneyTests.Capture($"{shot}_{taken++:00}");
                yield return null;
            }
            Assert.That(mantis.Act, Is.EqualTo(MainstreamMantisBoss.SideBAct));
            Assert.That(player.transform.position.x, Is.InRange(mantis.arena.minX - 2f, mantis.arena.maxX + 2f), "Funky is on the roof");
            Assert.That(player.transform.position.y, Is.GreaterThan(mantis.FloorY - 0.5f));
            Assert.That(mantis.transform.position.x, Is.InRange(mantis.arena.minX - 0.1f, mantis.arena.maxX + 0.1f), "and so is he");
            Assert.That(player.Rush, Is.EqualTo(1f));
            float before = mantis.Health;
            yield return Until(() => { mantis.ReceiveHit(new DamageInfo { Amount = 5f, Source = player.gameObject, Team = Team.Player, AttackId = "test" }); return mantis.Health < before; }, 8f, "he can be hurt again");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator ASimplePilotGetsAcross()
        {
            yield return ToThePlant();
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Pressing Plant"), "the act has its name from the first step");
            float start = Time.time, his = mantis.Health;
            yield return Cross(() => PlantPilot.Step(player, course, input), 70f, "M3_plant");
            float seconds = Time.time - start;
            Debug.Log($"Plant: {seconds:0.0}s, {course.Falls} falls, caught {course.Catches} times, {blows} blows, {course.Stamps} stamps, {course.Rolled} rolled, {course.Dropped} dropped, {course.Struck} claws, the machines {gaps / Mathf.Max(1f, frames):0.0} behind him");
            Assert.That(seconds, Is.InRange(26f, 42f));
            Assert.That(course.Falls + course.Catches, Is.LessThanOrEqualTo(1), "every jump can be made");
            Assert.That(blows, Is.LessThanOrEqualTo(3), "every danger can be answered");
            Assert.That(course.Rolled, Is.EqualTo(PlantLayout.Rolls.Count));
            Assert.That(course.Struck, Is.EqualTo(PlantLayout.Strikes.Count));
            Assert.That(mantis.Health, Is.GreaterThanOrEqualTo(his), "he cannot be hurt on the way");
            yield return TheFourthActBegins("M3_dock");
        }

        /// <summary>After a real fight he comes from anywhere in the awards. The way in is safe for whoever simply runs, and the pilot is not hit at all.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TheWayInIsSafe([Values(0f, 0.35f, 0.7f, 1f)] float stand, [Values(false, true)] bool pilot)
        {
            Time.captureDeltaTime = 1f / 60f;
            var struck = new List<string>();
            void Hit(DamageInfo hit, HitOutcome outcome, GameObject target)
            {
                if (hit.Team != Team.Boss || course == null || outcome == HitOutcome.Ignored) return;
                float at = course.Along(player.transform.position.x);
                PlantPress near = course.presses[0];
                foreach (PlantPress p in course.presses) if (Mathf.Abs(p.distance - at) < Mathf.Abs(near.distance - at)) near = p;
                struck.Add($"{hit.AttackId} {outcome} at {at:0.0}, press {near.distance:0.0} beat {course.BeatOf(near):0.00}, {player.State}, before it " + string.Join(" | ", steps));
            }
            try
            {
                yield return ToThePlant(stand);
                GameEvents.HitResolved += Hit;
                float limit = pilot ? course.length : PlantLayout.Presses[0].At + 3f;
                for (float t = 0f; t < 70f && !course.Finished && course.Along(player.transform.position.x) < limit; t += Time.deltaTime)
                {
                    if (pilot) PlantPilot.Step(player, course, input); else input.Move = Vector2.right;
                    Follow();
                    yield return null;
                }
            }
            finally { GameEvents.HitResolved -= Hit; Time.captureDeltaTime = 0f; }
            Assert.That(course.Along(player.transform.position.x), Is.GreaterThan(PlantLayout.Presses[0].At + 2f), "he got through");
            Assert.IsEmpty(struck, string.Join("\n", struck));
        }

        /// <summary>With Reduced flashing no press blazes white, and the warning before a stamp stays.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator ReducedFlashingKeepsTheWarningWithoutTheBlaze()
        {
            calm = new CalmOption();
            yield return ToThePlant();
            int blazes = 0, warned = 0;
            yield return Cross(() =>
            {
                PlantPilot.Step(player, course, input);
                foreach (PlantPress p in course.presses)
                {
                    if (p.head.sprite == course.headFrames[2] || p.mark.sprite == course.markFrames[2]) blazes++;
                    if (p.head.sprite == course.headFrames[1]) warned++;
                }
            }, 70f, "M3_calm");
            Assert.That(course.Stamps, Is.GreaterThan(8));
            Assert.That(blazes, Is.EqualTo(0));
            Assert.That(warned, Is.GreaterThan(0));
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator StandingStillIsCarriedAlongAndNeverKilled()
        {
            yield return ToThePlant();
            player.Vitals.Spend(player.Vitals.Health - 12f);
            health = player.Vitals.Health;
            yield return Cross(() => input.Move = Vector2.zero, 120f, null);
            Assert.That(course.Catches, Is.GreaterThanOrEqualTo(3));
            Assert.That(player.Vitals.Health, Is.InRange(0.5f, 11.9f), "it costs health, never the last of it");
            yield return TheFourthActBegins();
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator JustRunningIsPunishedAndSetBackOnSolidGround()
        {
            yield return ToThePlant();
            bool carried = false;
            yield return Cross(() =>
            {
                input.Move = Vector2.right;
                if (carried && !course.Carrying)
                {
                    float at = course.Along(player.transform.position.x);
                    Assert.IsTrue(at >= course.length || course.spans.Exists(s => at > s.start && at < s.to), $"set down on solid ground, not at {at:0.0}");
                    Assert.IsTrue(player.Vitals.IsInvulnerable, "with a moment to breathe");
                }
                carried = course.Carrying;
            }, 90f, null);
            Debug.Log($"Plant, only running: {course.Falls} falls, caught {course.Catches} times, {blows} blows");
            Assert.That(course.Falls, Is.GreaterThanOrEqualTo(2));
            Assert.That(blows, Is.GreaterThanOrEqualTo(6), "it is not a walk");
            yield return TheFourthActBegins();
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator RunningBackLeadsNowhereElse()
        {
            yield return ToThePlant();
            float start = Time.time;
            yield return Cross(() => input.Move = Vector2.left, 120f, null);
            Debug.Log($"Plant, running back: {Time.time - start:0.0}s, {blows} blows");
            Assert.That(Time.time - start, Is.GreaterThan(35f), "mistakes are not faster than running");
            Assert.That(blows, Is.GreaterThan(5), "and they cost");
            yield return TheFourthActBegins();
        }

        /// <summary>Uses the technique whenever it is ready, on the ground and over every gap.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator AMoveTechNeitherSkipsNorSticks([Values(MoveTechIds.Dodge, MoveTechIds.IronGuard, MoveTechIds.PhaseShift, MoveTechIds.ShoulderRush, MoveTechIds.BassLeap, MoveTechIds.Parry, MoveTechIds.Scurry, MoveTechIds.ShadowGlide, MoveTechIds.SpotlightStep)] string tech)
        {
            yield return ToThePlant();
            player.EquipMoveTech(tech);
            float start = Time.time, best = course.Along(player.transform.position.x), still = 0f, longest = 0f, where = 0f;
            int used = 0;
            System.Action<GameObject, string> use = (_, _) => used++;
            GameEvents.MoveTechUsed += use;
            yield return Cross(() =>
            {
                PlantPilot.Step(player, course, input);
                if (player.State != PlayerState.MoveTech) input.PressMoveTech();
                float at = course.Along(player.transform.position.x);
                bool onward = at > best + 0.05f;   // belts and presses may hold him for a bar, nothing longer
                still = onward ? 0f : still + Time.deltaTime;
                if (onward) best = at;
                if (still > longest) { longest = still; where = at; }
            }, 110f, null);
            GameEvents.MoveTechUsed -= use;
            float seconds = Time.time - start;
            Debug.Log($"Plant with {tech}: {seconds:0.0}s, used {used} times, {course.Falls} falls, caught {course.Catches} times, {blows} blows, {course.Struck} claws, no step forward for at most {longest:0.0}s, at {where:0.0}");
            Assert.That(used, Is.GreaterThan(8));
            Assert.That(seconds, Is.GreaterThan(PlantLayout.Length / 9f), "nothing is skipped");
            Assert.That(longest, Is.LessThan(5f), "nothing holds him");
            yield return TheFourthActBegins();
        }
    }
}

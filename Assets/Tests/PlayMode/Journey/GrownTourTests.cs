using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FunkyMonkey.Tests
{
    /// <summary>Every boss in his real arena after six rivals: the twist and the new ability are played and filmed. Funky hangs on both walls and throws everything.</summary>
    public class GrownTourTests
    {
        private string save;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "grown_tour.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat, BossIds.EmoOwl }) GameProgress.RecordVictory(id);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.captureDeltaTime = 0f;
            SceneFlow.Load("Hub");   // the next test must not begin in an arena
            yield return Until(() => SceneManager.GetActiveScene().name == "Hub", 15f, "home again");
            yield return new WaitForSecondsRealtime(1.3f);
            Time.timeScale = 1f;
            Time.captureDeltaTime = 0f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static IEnumerator Until(System.Func<bool> done, float limit, string what)
        {
            float end = Time.time + limit;
            while (!done()) { if (Time.time > end) Assert.Fail("Timed out: " + what); yield return null; }
        }

        /// <summary>Straight into the arena, with the picture fully faded in.</summary>
        private static IEnumerator Enter(string scene)
        {
            Time.captureDeltaTime = 0f;
            EncounterDirector before = Object.FindFirstObjectByType<EncounterDirector>();
            if (before != null) Object.Destroy(before.gameObject);
            yield return null;
            SceneFlow.Load(scene, true);
            yield return Until(() => SceneManager.GetActiveScene().name == scene && Object.FindFirstObjectByType<EncounterDirector>() is { State: EncounterState.Fighting }, 25f, "the duel begins");
            for (float t = 0f; t < 0.6f; t += Time.unscaledDeltaTime) yield return null;
        }

        [UnityTest, Timeout(170000)]
        public IEnumerator GrownBossInHisArena([Values("Metal:forge_hammer:wall_of_death", "Synth:laser_draw:hologram", "Grunge:broken_chord:static", "Dub:freeze_frame:plume_halo", "Rap:scratch:double_time", "Punk:cherry_bomb:smoke_out", "Emo:falling_feather:night_terror", "Pop:glitter_burst:paparazzi")] string duel)
        {
            string[] part = duel.Split(':');
            string scene = part[0];
            yield return Enter(scene);
            var player = Object.FindFirstObjectByType<PlayerController>();
            BossController boss = Object.FindFirstObjectByType<EncounterDirector>().boss;
            var input = new ScriptedPlayerInput();
            player.Input = input;
            Time.captureDeltaTime = 1f / 60f;
            Assert.AreEqual(3, boss.GrowthLevel);
            yield return JourneyTests.Capture("G_" + scene + "_start");

            // The walls first, with the boss standing by.
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side < 0f ? boss.MinX - 0.5f : boss.MaxX + 0.5f;
                player.GetComponent<Rigidbody2D>().position = new Vector2(x, boss.FloorY + 5f);
                player.transform.position = new Vector3(x, boss.FloorY + 5f);
                player.Vitals.GrantSafety(6f);
                input.Move = new Vector2(side, 0f);
                yield return Until(() => player.State == PlayerState.OnWall, 3f, $"grabs the wall at side {side} in {scene}, he is at {player.transform.position}");
                yield return null;
                yield return JourneyTests.Capture($"G_{scene}_wall_{(side < 0f ? "left" : "right")}");
                input.PressOffHand();
                yield return Until(() => player.InTheAir > 0, 1f, "throws");
                input.PressJump();
                yield return Until(() => player.State == PlayerState.Airborne, 1f, "jumps off");
                input.Move = Vector2.zero;
                for (float t = 0f; t < 0.12f; t += Time.deltaTime) yield return null;
                if (side < 0f) yield return JourneyTests.Capture($"G_{scene}_wall_jump");
                yield return Until(() => player.State == PlayerState.Grounded, 3f, "lands");
            }

            foreach (string attack in new[] { part[1], part[2] })
            {
                boss.definition.attacks.RemoveAll(a => a.id != part[1] && a.id != part[2]);
                foreach (BossAttackDefinition a in boss.definition.attacks) { a.weight = a.id == attack ? 100f : 0.001f; a.minRange = 0f; a.maxRange = 99f; a.followUps.Clear(); if (a.id == attack) a.cooldown = 0.5f; }
                yield return Until(() =>
                {
                    player.Vitals.GrantSafety(1f);
                    return boss.CurrentAttackId == attack && boss.State == BossState.Telegraph;
                }, 25f, attack + " begins");
                int shot = 0;
                for (float t = 0f, next = 0.4f; t < 3.4f; t += Time.deltaTime)
                {
                    player.Vitals.GrantSafety(1f);
                    if (t >= next) { next += 0.45f; yield return JourneyTests.Capture($"G_{scene}_{attack}_{shot++}"); }
                    yield return null;
                }
                yield return Until(() => boss.CurrentAttackId != attack || boss.State == BossState.Telegraph, 6f, attack + " ends");
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator EverythingHeThrows()
        {
            yield return Enter("Metal");
            var player = Object.FindFirstObjectByType<PlayerController>();
            var input = new ScriptedPlayerInput();
            player.Input = input;
            Time.captureDeltaTime = 1f / 60f;
            foreach (OffHand hand in OffHands.All)
            {
                player.EquipOffHand(hand.Id);
                yield return Until(() => { player.Vitals.GrantSafety(3f); return player.State == PlayerState.Grounded; }, 3f, "stands");
                input.PressOffHand();
                yield return Until(() => player.InTheAir > 0, 1f, hand.Name);
                int shot = 0;
                foreach (float moment in new[] { 0.06f, 0.2f, 0.75f })
                {
                    for (float t = 0f; t < moment; t += Time.deltaTime) yield return null;
                    yield return JourneyTests.Capture($"T_{hand.Art}_{shot++}");
                }
                yield return Until(() => { player.Vitals.GrantSafety(3f); return player.InTheAir == 0; }, 9f, hand.Name + " is gone in the end");
            }
        }
    }
}

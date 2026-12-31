using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays each remixed move in the real arena and photographs its hits, then a mixed combo and Iron Guard.</summary>
    public class RemixTourTests
    {
        private string save;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "remix_tour.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.MetalGoat);
            GameProgress.RecordVictory(BossIds.SynthHawk);
            GameProgress.SetLoadout(new[] { MoveIds.HornRushRemix, MoveIds.Rake, MoveIds.ForgeHammerRemix, MoveIds.FunkyCyclone, MoveIds.ApocalypseRemix });
            GameProgress.SetMoveTech(MoveTechIds.IronGuard);
        }

        [TearDown]
        public void TearDown()
        {
            SharedState.DropTestHandlers();
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        [UnityTest, Timeout(220000)]
        public IEnumerator EveryRemixPlaysInTheArena()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.RetryBoss(BossIds.MetalGoat);
            EncounterDirector director = null;
            for (float t = 0f; t < 12f && (director == null || director.State != EncounterState.Fighting); t += Time.deltaTime)
            {
                director = Object.FindFirstObjectByType<EncounterDirector>();
                yield return null;
            }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
            var player = Object.FindFirstObjectByType<PlayerController>();
            Assert.That(player.MoveTech.Id, Is.EqualTo(MoveTechIds.IronGuard), "The saved Move Tech is equipped");
            Assert.That(player.Loadout[ComboSlot.Opener], Is.EqualTo(MoveIds.HornRushRemix));
            var input = new ScriptedPlayerInput();
            player.Input = input;
            Camera.main.aspect = 16f / 9f;
            var goat = director.boss;
            goat.enabled = false; // he only stands there

            string started = null;
            int swings = 0;
            GameEvents.PlayerAttackStarted += (p, id, slot) => { started = id; swings = 0; };
            GameEvents.AttackActive += (who, id, at, facing) => { if (player != null && who == player.gameObject) swings++; };
            for (int pass = 0; pass < 10; pass++)
            {
                if (pass > 0) Assert.That(player.SetLoadout(new ComboLoadout { moveIds = (string[])(pass == 1 ? MoveIds.MetalGoat : pass == 2 ? MoveIds.SynthHawk : pass == 3 ? MoveIds.KurtCrowbain : pass == 4 ? MoveIds.BassPeacock : pass == 8 ? MoveIds.PunkRat : pass == 9 ? MoveIds.EmoOwl : MoveIds.McBamboo).Clone() }, out _));
                float roll = pass == 7 ? 0.99f : 0f;   // each of the last three passes improvises something else
                player.RoutineRoll = () => roll;
                Vector3 spot = goat.transform.position + Vector3.left * 3f;
                player.transform.position = spot;
                player.GetComponent<Rigidbody2D>().position = spot;
                player.Face(1f);
                yield return new WaitForSeconds(1.2f);
                for (int slot = 0; slot < 5; slot++)
                {
                    string expected = player.Loadout[(ComboSlot)slot];
                    started = null;
                    for (float t = 0f; t < 2.5f && MoveIds.Shown(started) != expected; t += Time.deltaTime) { input.PressAttack(); yield return null; }
                    Assert.That(MoveIds.Shown(started), Is.EqualTo(expected));
                    if (expected == MoveIds.FreestyleRemix) Assert.That(started, Is.EqualTo(pass == 5 ? expected : MoveIds.Routines[pass - 6]));
                    int hits = player.library.Find(started).hits.Count;
                    for (int h = 1; h <= hits; h++)
                    {
                        for (float t = 0f; t < 2f && swings < h; t += Time.deltaTime) yield return null;
                        yield return null;
                        yield return null;
                        Time.timeScale = 0f;
                        yield return JourneyTests.Capture($"{(pass > 4 ? "R" + (pass - 5) : pass == 4 ? "D" : pass == 3 ? "9" : pass == 2 ? "6" : "5" + pass)}_{slot}_{h}");
                        Time.timeScale = 1f;
                    }
                }
                yield return new WaitForSeconds(1.5f);
            }

            input.PressMoveTech();
            for (float t = 0f; t < 1f && player.State != PlayerState.MoveTech; t += Time.deltaTime) yield return null;
            yield return new WaitForSeconds(0.12f);
            var blow = new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 20f, Direction = Vector2.left, Point = player.transform.position };
            HitOutcome outcome = player.Vitals.ReceiveHit(blow);
            GameEvents.HitResolved?.Invoke(blow, outcome, player.gameObject);
            Assert.That(outcome, Is.EqualTo(HitOutcome.Guarded));
            yield return new WaitForSeconds(0.05f);
            yield return JourneyTests.Capture("52_guard");
            yield return new WaitForSeconds(0.9f);
            yield return JourneyTests.Capture("53_charged");
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Synth Hawk in the real scene: every act and every attack, photographed, through to the reward.</summary>
    public class SynthHawkTests
    {
        private string save;
        private SynthHawkBoss hawk;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BossDefinition full;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "synth_hawk.json");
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

        private IEnumerator Begin()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.RetryBoss(BossIds.SynthHawk);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            hawk = (SynthHawkBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            full = hawk.definition;
            hawk.definition = Object.Instantiate(full);
        }

        private void Hit(float amount) => hawk.ReceiveHit(new DamageInfo { Amount = amount, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        /// <summary>Makes him use one attack and photographs the warning and the moments given, in seconds after it starts.</summary>
        private IEnumerator Show(int act, string attack, params float[] moments)
        {
            hawk.definition.attacks = full.attacks.Where(a => a.id == attack).Select(a => { a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a)); a.minRange = 0f; a.maxRange = 99f; a.cooldown = 0f; return a; }).ToList();
            yield return Until(() => hawk.State == BossState.Telegraph && hawk.CurrentAttackId == attack, 14f, attack + " in act " + act);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(hawk.definition.attacks[0].telegraph * 0.6f);
            yield return JourneyTests.Capture($"7{act}_{attack}_0");
            yield return Until(() => hawk.State == BossState.Attacking, 4f, attack + " starts");
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - start < moments[i]) { player.Vitals.RefillForEncounter(); yield return null; }
                yield return JourneyTests.Capture($"7{act}_{attack}_{i + 1}");
            }
            yield return Until(() => hawk.State == BossState.Recovering || hawk.State == BossState.PhaseTransition || hawk.State == BossState.Idle, 20f, attack + " ends");
        }

        private IEnumerator Change(int act, string shot)
        {
            hawk.definition.attacks = full.attacks.ToList();
            var stages = Object.FindFirstObjectByType<BossStages>();
            bool covered = false;
            float next = 0f;
            int taken = 0;
            for (float t = 0f; t < 15f && !(hawk.Act == act && hawk.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control on the way");
                covered |= stages.Under != null;
                if (stages.Busy && taken < 12 && t >= next) { next = t + 0.45f; yield return JourneyTests.Capture($"{shot}_{taken++:00}"); }
                yield return null;
            }
            Assert.That(hawk.Act, Is.EqualTo(act));
            Assert.That(covered, Is.EqualTo(act != SynthHawkBoss.OverloadAct), "a passage joins the places");
            Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked));
            BossArena arena = hawk.arena;
            Assert.That(player.transform.position.x, Is.InRange(arena.minX - 2f, arena.maxX + 2f), "Funky came along");
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator AllFiveActsPlayToVictory()
        {
            yield return Begin();
            yield return Show(1, SynthHawkBoss.LaserDraw, 0.05f, 0.2f);
            yield return Show(1, SynthHawkBoss.NeonCross, 0.05f, 0.2f, 0.5f);
            yield return Show(1, SynthHawkBoss.AfterimageArray, 0.12f, 0.6f, 1.1f);
            yield return Show(1, SynthHawkBoss.NeonDivebomb, 0.3f, 0.8f, 1.25f, 1.45f);
            hawk.definition.attacks = full.attacks.ToList();
            Hit(5000f);
            yield return Until(() => hawk.Act == SynthHawkBoss.GridAct && hawk.State == BossState.Attacking, 8f, "the grid");
            for (int i = 0; i < 12; i++)
            {
                player.Vitals.RefillForEncounter();
                yield return new WaitForSeconds(1.05f);
                yield return JourneyTests.Capture($"72_grid_{i:00}");
            }
            for (float t = 0f; t < 8f && hawk.Act == SynthHawkBoss.GridAct; t += Time.deltaTime) { player.Vitals.RefillForEncounter(); yield return null; }
            yield return Change(SynthHawkBoss.LiftAct, "73_fall");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("Express Elevator"));
            yield return Show(3, SynthHawkBoss.SkylineStrafe, 0.6f, 1.02f, 1.55f, 2.15f);
            yield return Show(3, SynthHawkBoss.Arpeggio, 0.4f, 1.1f, 1.7f);
            yield return Show(3, SynthHawkBoss.LaserDraw, 0.1f);
            yield return Until(() => !hawk.IsInvulnerable, 4f, "an opening");
            Hit(5000f);
            yield return Change(SynthHawkBoss.SpireAct, "74_launch");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Spire Show"));
            yield return Show(4, SynthHawkBoss.PrismSpiral, 0.15f, 0.45f, 0.9f);
            yield return Show(4, SynthHawkBoss.AfterimageArray, 0.6f);
            Hit(5000f);
            yield return Change(SynthHawkBoss.OverloadAct, "75_storm");
            yield return Show(5, SynthHawkBoss.ThunderChord, 0.2f, 0.95f, 1.3f);
            yield return Show(5, SynthHawkBoss.FinalTransmission, 0.1f, 0.5f, 0.95f);
            yield return Show(5, SynthHawkBoss.NeonDivebomb, 1.25f);
            Hit(5000f);
            yield return Until(() => director.State == EncounterState.Victory, 3f, "victory");
            yield return new WaitForSeconds(0.4f);
            yield return JourneyTests.Capture("76_defeat");
            Assert.That(GameProgress.IsCleared(BossIds.SynthHawk));
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(screen.IsOpen);
            yield return new WaitForSecondsRealtime(1.8f);
            yield return JourneyTests.Capture("77_victory");
        }

        /// <summary>Three quick dashes while the floor is about to break must not leave him behind.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator DashingAwayFromTheBreakingFloorStillFallsAlong()
        {
            yield return Begin();
            Hit(5000f);
            var stages = Object.FindFirstObjectByType<BossStages>();
            for (float t = 0f; t < 50f && stages.Under == null; t += Time.deltaTime) { player.Vitals.RefillForEncounter(); yield return null; }
            Assert.That(stages.Under, Is.Not.Null, "the fall begins");
            player.Carry(new Vector2(hawk.arena.minX + 2f - player.transform.position.x, 0f));
            for (int i = 0; i < 3; i++) { yield return new WaitForSeconds(0.14f); player.Carry(new Vector2(3.4f, 0f)); }
            float lowest = 0f;
            while (stages.Busy) { lowest = Mathf.Min(lowest, player.transform.position.y); yield return null; }
            Assert.That(lowest, Is.GreaterThan(-1f), "he had something to stand on all the way");
            yield return new WaitForSeconds(0.5f);
            Assert.That(player.transform.position.y, Is.InRange(hawk.arena.floorY - 0.5f, hawk.arena.floorY + 6f));
            Assert.That(player.transform.position.x, Is.InRange(hawk.arena.minX - 2f, hawk.arena.maxX + 2f));
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator TheLoungeLeadsToTheRoofAndTheIntroPlays()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.StartBoss(BossIds.SynthHawk);
            yield return Until(() => SceneManager.GetActiveScene().name == "Synth", 8f, "the lounge");
            yield return new WaitForSeconds(0.8f);
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            director = Object.FindFirstObjectByType<EncounterDirector>();
            Camera.main.aspect = 16f / 9f;
            yield return JourneyTests.Capture("70_lounge");
            input.Move = Vector2.right;
            yield return Until(() => director.State == EncounterState.Intro, 25f, "walking right starts the duel");
            input.Move = Vector2.zero;
            yield return new WaitForSeconds(1.5f);
            yield return JourneyTests.Capture("70_intro");
            for (float t = 0f; t < 30f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
            Assert.That(Object.FindObjectsByType<ScrollingLayer>(FindObjectsInactive.Include, FindObjectsSortMode.None), Is.Not.Empty);
        }

        /// <summary>New Shrine screens and the reward gear, for the eye.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator RewardsRelicsAndPhaseShift()
        {
            GameProgress.RecordVictory(BossIds.MetalGoat);
            GameProgress.RecordVictory(BossIds.SynthHawk);
            GameProgress.RecordDuel(BossIds.SynthHawk, new DuelStats { seconds = 200f, perfectDodges = 100, flasksRegained = 10, closers = 40, act = 5 }, true, 270f);
            GameProgress.SetMoveTech(MoveTechIds.PhaseShift);
            GameProgress.SetLoadout(new[] { MoveIds.SynthHawk[0], MoveIds.MetalGoat[1], MoveIds.Starting[2], MoveIds.SynthHawk[3], MoveIds.Starting[4] });
            Assert.That(GameProgress.EquipRelic(RelicIds.Regeneration));
            Assert.That(GameProgress.EquipRelic(RelicIds.Speed));
            GameProgress.SetOutfit(OutfitIds.NeonRider);
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.8f);
            Camera.main.aspect = 16f / 9f;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Assert.That(player.Vitals.maxHealth, Is.EqualTo(90f).Within(0.01f));
            Assert.That(player.MoveTech.Id, Is.EqualTo(MoveTechIds.PhaseShift));
            yield return JourneyTests.Capture("80_neon_rider");
            float from = player.transform.position.x;
            player.Face(1f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f, "phase shift");
            yield return new WaitForSeconds(0.1f);
            yield return JourneyTests.Capture("80_phase");
            yield return Until(() => player.State != PlayerState.MoveTech, 1f, "arrival");
            Assert.That(player.transform.position.x - from, Is.EqualTo(4f).Within(0.35f));
            input.PressMoveTech();
            input.Move = Vector2.up;
            yield return new WaitForSeconds(0.7f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f, "straight up");
            yield return new WaitForSeconds(0.2f);
            Assert.That(player.transform.position.y, Is.GreaterThan(2f));
            input.Move = Vector2.zero;
            foreach (var (type, shot) in new[] { (typeof(RelicScreen), "81_relics"), (typeof(LoadoutScreen), "82_loadout"), (typeof(ClosetScreen), "83_closet"), (typeof(PauseMenu), "84_pause") })
            {
                var host = new GameObject("Menu");
                var menu = (UiScreen)host.AddComponent(type);
                menu.Open();
                yield return new WaitForSecondsRealtime(0.6f);
                yield return JourneyTests.Capture(shot);
                menu.Close();
                Object.Destroy(host);
                yield return null;
            }
            Time.timeScale = 1f;
            var toast = new GameObject("Toast").AddComponent<RelicToast>();
            toast.Show(RelicIds.Speed);
            yield return new WaitForSecondsRealtime(0.7f);
            yield return JourneyTests.Capture("85_toast");
            SceneManager.LoadScene("LevelSelect");
            yield return new WaitForSeconds(1f);
            yield return JourneyTests.Capture("86_select");
        }
    }
}

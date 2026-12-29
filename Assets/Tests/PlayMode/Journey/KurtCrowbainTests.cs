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
    /// <summary>Kurt Crowbain in the real scene: every act and every attack, photographed, through to the reward.</summary>
    public class KurtCrowbainTests
    {
        private string save;
        private KurtCrowbainBoss kurt;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BossDefinition full;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "kurt_crowbain.json");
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
            UiServices.Navigation.RetryBoss(BossIds.KurtCrowbain);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            kurt = (KurtCrowbainBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            full = kurt.definition;
            kurt.definition = Object.Instantiate(full);
        }

        private void Hit(float amount) => kurt.ReceiveHit(new DamageInfo { Amount = amount, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        /// <summary>Makes him use one attack and photographs the warning and the moments given, in seconds after it starts.</summary>
        private IEnumerator Show(int act, string attack, params float[] moments)
        {
            kurt.definition.attacks = full.attacks.Where(a => a.id == attack).Select(a => { a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a)); a.minRange = 0f; a.maxRange = 99f; a.cooldown = 0f; return a; }).ToList();
            yield return Until(() => kurt.State == BossState.Telegraph && kurt.CurrentAttackId == attack, 14f, attack + " in act " + act);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(kurt.definition.attacks[0].telegraph * 0.6f);
            yield return JourneyTests.Capture($"A{act}_{attack}_0");
            yield return Until(() => kurt.State == BossState.Attacking, 4f, attack + " starts");
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - start < moments[i]) { player.Vitals.RefillForEncounter(); yield return null; }
                yield return JourneyTests.Capture($"A{act}_{attack}_{i + 1}");
            }
            yield return Until(() => kurt.State == BossState.Recovering || kurt.State == BossState.PhaseTransition || kurt.State == BossState.Idle, 20f, attack + " ends");
        }

        private IEnumerator Change(int act, string shot)
        {
            kurt.definition.attacks = full.attacks.ToList();
            var stages = Object.FindFirstObjectByType<BossStages>();
            bool covered = false;
            float next = 0f;
            int taken = 0;
            for (float t = 0f; t < 15f && !(kurt.Act == act && kurt.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                Assert.That(stages.curtain.enabled, Is.False, "No fade to black");
                covered |= stages.shatter.enabled || stages.wreckage.enabled;
                if (stages.Busy && taken < 4 && t >= next) { next = t + 0.3f; yield return JourneyTests.Capture($"{shot}_{taken++}"); }
                yield return null;
            }
            Assert.That(kurt.Act, Is.EqualTo(act));
            Assert.That(covered, Is.EqualTo(act != KurtCrowbainBoss.EncoreAct), "wreckage covers the way between places");
            Assert.That(stages.shatter.enabled, Is.False);
            Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked));
            BossArena arena = kurt.arena;
            Assert.That(player.transform.position.x, Is.InRange(arena.minX - 2f, arena.maxX + 2f), "Funky came along");
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator AllFiveActsPlayToVictory()
        {
            yield return Begin();
            yield return Show(1, KurtCrowbainBoss.RustCut, 0.1f, 0.25f);
            yield return JourneyTests.Capture("A1_echo_warning");
            yield return new WaitForSeconds(0.75f);
            yield return JourneyTests.Capture("A1_echo_cut");
            yield return Show(1, KurtCrowbainBoss.Feedback, 0.05f, 0.2f);
            yield return Show(1, KurtCrowbainBoss.BrokenChord, 0.2f, 0.9f, 1.4f);
            yield return Show(1, KurtCrowbainBoss.CarrionDrop, 0.3f, 0.55f, 0.76f);
            yield return new WaitForSeconds(0.7f);
            yield return JourneyTests.Capture("A1_echo_slam");
            kurt.definition.attacks = full.attacks.ToList();
            Hit(5000f);
            for (int i = 0; i < 4; i++) { yield return new WaitForSeconds(0.45f); yield return JourneyTests.Capture("A2_drain_" + i); }
            yield return Until(() => kurt.Act == KurtCrowbainBoss.ChorusAct && kurt.State == BossState.Attacking, 8f, "the chorus");
            yield return new WaitForSeconds(0.2f);
            Assert.That(player.IsSlowed, "the drained world drags at him");
            for (int i = 0; i < 12; i++)
            {
                player.Vitals.RefillForEncounter();
                yield return new WaitForSeconds(1.05f);
                yield return JourneyTests.Capture($"A2_chorus_{i:00}");
            }
            for (float t = 0f; t < 8f && kurt.Act == KurtCrowbainBoss.ChorusAct; t += Time.deltaTime) { player.Vitals.RefillForEncounter(); yield return null; }
            yield return Change(KurtCrowbainBoss.UndertowAct, "A3_fall");
            Assert.That(player.IsSlowed, Is.False);
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Undertow"));
            yield return Show(3, KurtCrowbainBoss.Undertow, 0.4f, 1f);
            yield return Show(3, KurtCrowbainBoss.FallingBeam, 0.1f, 0.4f);
            Assert.That(Object.FindObjectsByType<CollapsingPlatform>(FindObjectsSortMode.None).Count(p => !p.Standing), Is.EqualTo(1));
            Hit(5000f);
            yield return Change(KurtCrowbainBoss.DockAct, "A4_walls");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Quiet Crowd"));
            yield return Show(4, KurtCrowbainBoss.Murder, 0.5f, 1.2f, 1.9f);
            yield return Show(4, KurtCrowbainBoss.Meltdown, 0.15f, 0.65f, 1.4f);
            yield return Show(4, KurtCrowbainBoss.BrokenChord, 0.9f);
            Hit(5000f);
            yield return Change(KurtCrowbainBoss.EncoreAct, "A5_ignite");
            yield return Show(5, KurtCrowbainBoss.LastEncore, 0.5f, 0.78f, 1.4f, 2f);
            yield return Show(5, KurtCrowbainBoss.FallingBeam, 0.7f, 1.2f);
            yield return Show(5, KurtCrowbainBoss.BleedingChorus, 0.9f, 2f);
            Hit(5000f);
            yield return Until(() => director.State == EncounterState.Victory, 3f, "victory");
            yield return new WaitForSeconds(0.4f);
            yield return JourneyTests.Capture("A6_defeat");
            Assert.That(GameProgress.IsCleared(BossIds.KurtCrowbain));
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(screen.IsOpen);
            yield return new WaitForSecondsRealtime(1.8f);
            yield return JourneyTests.Capture("A7_victory");
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator TheLoungeLeadsToTheHavenAndTheIntroWaits()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.StartBoss(BossIds.KurtCrowbain);
            yield return Until(() => SceneManager.GetActiveScene().name == "Grunge", 8f, "the lounge");
            yield return new WaitForSeconds(0.8f);
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            director = Object.FindFirstObjectByType<EncounterDirector>();
            Camera.main.aspect = 16f / 9f;
            yield return JourneyTests.Capture("A0_lounge");
            input.Move = Vector2.right;
            yield return Until(() => director.State == EncounterState.Intro, 25f, "walking right starts the duel");
            input.Move = Vector2.zero;
            yield return Until(() => director.IsDialoguePlaying, 8f, "the first line");
            string line = null;
            int lines = 0;
            GameEvents.DialogueLine += (who, text) => { line = text; lines++; };
            yield return new WaitForSeconds(6f);
            Assert.That(lines, Is.Zero, "nobody talks on by himself");
            Assert.That(director.State, Is.EqualTo(EncounterState.Intro));
            yield return JourneyTests.Capture("A0_intro");
            director.AdvanceDialogue();
            yield return null;
            Assert.That(lines, Is.EqualTo(1), line);
            for (float t = 0f; t < 30f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
        }

        /// <summary>The reward gear and the new relics, for the eye.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator RewardsRelicsAndShoulderRush()
        {
            foreach (string id in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain }) GameProgress.RecordVictory(id);
            GameProgress.RecordDuel(BossIds.KurtCrowbain, new DuelStats { seconds = 200f, perfectDodges = 100, flasksRegained = 10, closers = 40, flasksUsed = 30, act = 5, staggers = 25, airHits = 150 }, true, 280f);
            GameProgress.SetMoveTech(MoveTechIds.ShoulderRush);
            GameProgress.SetLoadout(new[] { MoveIds.KurtCrowbain[0], MoveIds.KurtCrowbain[1], MoveIds.SynthHawk[2], MoveIds.SynthHawk[3], MoveIds.MetalGoat[4] });
            Assert.That(GameProgress.EquipRelic(RelicIds.ExtraRefill));
            Assert.That(GameProgress.EquipRelic(RelicIds.AirPower));
            GameProgress.SetOutfit(OutfitIds.FlannelDrifter);
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.8f);
            Camera.main.aspect = 16f / 9f;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Assert.That(player.MoveTech.Id, Is.EqualTo(MoveTechIds.ShoulderRush));
            yield return JourneyTests.Capture("B0_flannel");
            float from = player.transform.position.x;
            player.Face(1f);
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f, "shoulder rush");
            yield return new WaitForSeconds(0.1f);
            yield return JourneyTests.Capture("B0_rush");
            Assert.That(player.MoveTech.DamageTaken, Is.LessThan(0.5f));
            Assert.That(player.MoveTech.IsEvading, Is.False);
            yield return Until(() => player.State != PlayerState.MoveTech, 1f, "the end of it");
            Assert.That(player.transform.position.x - from, Is.EqualTo(4.2f).Within(0.4f));
            foreach (var (type, shot) in new[] { (typeof(RelicScreen), "B1_relics"), (typeof(LoadoutScreen), "B2_loadout"), (typeof(ClosetScreen), "B3_closet"), (typeof(PauseMenu), "B4_pause") })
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
        }
    }
}

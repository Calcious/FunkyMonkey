using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Bass Peacock in the real scene: every act and every attack, photographed, through to the reward.</summary>
    public class BassPeacockTests
    {
        private string save;
        private BassPeacockBoss bird;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BossDefinition full;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "bass_peacock.json");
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
            UiServices.Navigation.RetryBoss(BossIds.BassPeacock);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            bird = (BassPeacockBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            full = bird.definition;
            bird.definition = Object.Instantiate(full);
        }

        private void Hit(float amount, float stagger = 0f) => bird.ReceiveHit(new DamageInfo { Amount = amount, Stagger = stagger, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        /// <summary>Makes him use one attack and photographs the warning and the moments given, in seconds after it starts.</summary>
        private IEnumerator Show(int act, string attack, params float[] moments)
        {
            bird.definition.attacks = full.attacks.Where(a => a.id == attack).Select(a => { a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a)); a.minRange = 0f; a.maxRange = 99f; a.cooldown = 0f; return a; }).ToList();
            yield return Until(() => bird.State == BossState.Telegraph && bird.CurrentAttackId == attack, 14f, attack + " in act " + act);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(bird.definition.attacks[0].telegraph * 0.6f);
            yield return JourneyTests.Capture($"D{act}_{attack}_0");
            yield return Until(() => bird.State == BossState.Attacking, 4f, attack + " starts");
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - start < moments[i]) { player.Vitals.RefillForEncounter(); yield return null; }
                yield return JourneyTests.Capture($"D{act}_{attack}_{i + 1}");
            }
            yield return Until(() => bird.State == BossState.Recovering || bird.State == BossState.PhaseTransition || bird.State == BossState.Idle, 20f, attack + " ends");
        }

        private IEnumerator Change(int act, string shot)
        {
            bird.definition.attacks = full.attacks.ToList();
            var stages = Object.FindFirstObjectByType<BossStages>();
            bool covered = false;
            float next = 0f;
            int taken = 0;
            for (float t = 0f; t < 15f && !(bird.Act == act && bird.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                Assert.That(stages.curtain.enabled, Is.False, "No fade to black");
                covered |= stages.shatter.enabled;
                if (stages.Busy && taken < 4 && t >= next) { next = t + 0.3f; yield return JourneyTests.Capture($"{shot}_{taken++}"); }
                yield return null;
            }
            Assert.That(bird.Act, Is.EqualTo(act));
            Assert.That(covered, Is.EqualTo(act != BassPeacockBoss.HeadlineAct), "the lift covers the way between places");
            Assert.That(stages.shatter.enabled, Is.False);
            Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked));
            Assert.That(player.transform.position.x, Is.InRange(bird.arena.minX - 2f, bird.arena.maxX + 2f), "Funky came along");
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheFirstThreeActs()
        {
            yield return Begin();
            yield return Show(1, BassPeacockBoss.FanCut, 0.12f, 0.5f);
            yield return Show(1, BassPeacockBoss.PlumeVolley, 0.35f, 0.65f);
            yield return Show(1, BassPeacockBoss.PeacockDrop, 0.3f, 0.6f, 0.83f, 1.1f);
            yield return Show(1, BassPeacockBoss.BassLine, 0.4f, 0.8f, 1.1f);
            yield return Show(1, BassPeacockBoss.FreezeFrame, 0.95f, 1.35f, 1.7f);
            Hit(1f, 500f);
            yield return Until(() => bird.IsStaggered, 8f, "stagger");
            yield return new WaitForSeconds(0.12f);
            yield return JourneyTests.Capture("D1_stagger_0");
            Assert.That(Object.FindFirstObjectByType<StaggerCallout>().Showing);
            yield return new WaitForSeconds(0.9f);
            yield return JourneyTests.Capture("D1_stagger_1");
            yield return Until(() => !bird.IsStaggered, 4f, "back on his feet");
            bird.definition.attacks = full.attacks.ToList();
            Hit(5000f);
            for (int i = 0; i < 4; i++) { yield return new WaitForSeconds(0.45f); yield return JourneyTests.Capture("D2_dark_" + i); }
            yield return Until(() => bird.Act == BassPeacockBoss.DisplayAct && bird.State == BossState.Attacking, 8f, "the display");
            for (int i = 0; i < 14; i++)
            {
                player.Vitals.RefillForEncounter();
                yield return new WaitForSeconds(0.95f);
                yield return JourneyTests.Capture($"D2_display_{i:00}");
            }
            for (float t = 0f; t < 8f && bird.Act == BassPeacockBoss.DisplayAct; t += Time.deltaTime) { player.Vitals.RefillForEncounter(); yield return null; }
            yield return Change(BassPeacockBoss.MirrorAct, "D3_fall");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("Hall of Mirrors"));
            yield return Show(3, BassPeacockBoss.MirrorMatch, 0.1f, 0.3f, 0.82f);
            yield return Show(3, BassPeacockBoss.GlassRain, 0.6f, 1.1f);
            yield return Show(3, BassPeacockBoss.FreezeFrame, 1.35f);
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheFestivalToVictory()
        {
            yield return Begin();
            // Straight to the festival: the first acts have their own test.
            Hit(5000f);
            yield return Until(() => bird.Act == BassPeacockBoss.DisplayAct && bird.State == BossState.Attacking, 8f, "the display");
            Time.timeScale = 4f;
            for (float t = 0f; t < 30f && bird.Act == BassPeacockBoss.DisplayAct; t += Time.deltaTime) { player.Vitals.RefillForEncounter(); yield return null; }
            Time.timeScale = 1f;
            yield return Change(BassPeacockBoss.MirrorAct, "D3_again");
            Hit(5000f);
            yield return Change(BassPeacockBoss.FestivalAct, "D4_launch");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Festival"));
            BassPad pad = Object.FindObjectsByType<BassPad>(FindObjectsSortMode.None).First();
            player.GetComponent<Rigidbody2D>().position = pad.transform.position + Vector3.up * 0.02f;
            yield return Until(() => player.transform.position.y > 3f, 2f, "the pad throws him");
            yield return JourneyTests.Capture("D4_pad");
            yield return Show(4, BassPeacockBoss.Resonance, 0.4f, 1f, 1.5f);
            yield return Show(4, BassPeacockBoss.PlumeVolley, 0.75f);
            Hit(5000f);
            yield return Change(BassPeacockBoss.HeadlineAct, "D5_ignite");
            yield return Show(5, BassPeacockBoss.TheDrop, 0.45f, 0.95f, 1.75f, 2.5f);
            yield return Show(5, BassPeacockBoss.BassLine, 0.8f);
            yield return Show(5, BassPeacockBoss.WubDisplay, 1f, 2f);
            Hit(5000f);
            yield return Until(() => director.State == EncounterState.Victory, 3f, "victory");
            yield return new WaitForSeconds(1.2f);
            yield return JourneyTests.Capture("D6_defeat");
            Assert.That(GameProgress.IsCleared(BossIds.BassPeacock));
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(screen.IsOpen);
            yield return new WaitForSecondsRealtime(1.8f);
            yield return JourneyTests.Capture("D7_victory");
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator TheLoungeLeadsToThePavilion()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.StartBoss(BossIds.BassPeacock);
            yield return Until(() => SceneManager.GetActiveScene().name == "Dub", 8f, "the lounge");
            yield return new WaitForSeconds(0.8f);
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            director = Object.FindFirstObjectByType<EncounterDirector>();
            Camera.main.aspect = 16f / 9f;
            yield return JourneyTests.Capture("D0_lounge");
            input.Move = Vector2.right;
            yield return Until(() => director.State == EncounterState.GateOpening, 25f, "the gate");
            yield return new WaitForSeconds(0.6f);
            yield return JourneyTests.Capture("D0_gate");
            yield return Until(() => director.State == EncounterState.Intro, 25f, "walking right starts the duel");
            input.Move = Vector2.zero;
            yield return Until(() => director.IsDialoguePlaying, 8f, "the first line");
            yield return new WaitForSeconds(1f);
            yield return JourneyTests.Capture("D0_intro");
            for (float t = 0f; t < 30f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
        }

        /// <summary>The reward gear, for the eye.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator RewardsShowtimeAndBassDrop()
        {
            foreach (string id in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock }) GameProgress.RecordVictory(id);
            GameProgress.RecordDuel(BossIds.BassPeacock, new DuelStats { seconds = 200f, perfectDodges = 40, staggers = 25, staggeredHits = 100, act = 5 }, true, 280f);
            GameProgress.SetMoveTech(MoveTechIds.BassLeap);
            GameProgress.SetLoadout(new[] { MoveIds.BassPeacock[0], MoveIds.KurtCrowbain[1], MoveIds.SynthHawk[2], MoveIds.Starting[3], MoveIds.MetalGoat[4] });
            Assert.That(GameProgress.EquipRelic(RelicIds.StaggerPower));
            GameProgress.SetOutfit(OutfitIds.MainStage);
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.8f);
            Camera.main.aspect = 16f / 9f;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            yield return JourneyTests.Capture("D8_stage");
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f, "bass drop");
            yield return new WaitForSeconds(0.12f);
            yield return JourneyTests.Capture("D8_leap");
            yield return Until(() => player.State != PlayerState.MoveTech, 2f, "the landing");
            yield return new WaitForSeconds(0.06f);
            yield return JourneyTests.Capture("D8_slam");
            foreach (var (type, shot) in new[] { (typeof(RelicScreen), "D9_relics"), (typeof(LoadoutScreen), "D9_loadout"), (typeof(ClosetScreen), "D9_closet") })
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

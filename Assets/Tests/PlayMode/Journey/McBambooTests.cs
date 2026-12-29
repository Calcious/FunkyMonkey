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
    /// <summary>MC Bamboo in the real scene: every act and every attack, photographed, through to the reward.</summary>
    public class McBambooTests
    {
        private string save;
        private McBambooBoss panda;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BossDefinition full;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "mc_bamboo.json");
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
            UiServices.Navigation.RetryBoss(BossIds.McBamboo);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            panda = (McBambooBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            full = panda.definition;
            panda.definition = Object.Instantiate(full);
        }

        private HitOutcome Hit(float amount, float stagger = 0f) => panda.ReceiveHit(new DamageInfo { Amount = amount, Stagger = stagger, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        private IEnumerator Fell()
        {
            yield return Until(() => !panda.IsListening && (Hit(5000f) is HitOutcome.Hit or HitOutcome.Killed), 6f, "a blow that lands");
        }

        /// <summary>Makes him use one attack and photographs the warning and the moments given, in seconds after it starts.</summary>
        private IEnumerator Show(int act, string attack, params float[] moments)
        {
            panda.definition.attacks = full.attacks.Where(a => a.id == attack || a.id == McBambooBoss.FlowAnswer).Select(a => { a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a)); a.minRange = 0f; a.maxRange = 99f; a.cooldown = 0f; return a; }).ToList();
            yield return Until(() => panda.State == BossState.Telegraph && panda.CurrentAttackId == attack, 14f, attack + " in act " + act);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(panda.definition.FindAttack(attack).telegraph * 0.6f);
            yield return JourneyTests.Capture($"R{act}_{attack}_0");
            yield return Until(() => panda.State == BossState.Attacking, 4f, attack + " starts");
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - start < moments[i]) { player.Vitals.RefillForEncounter(); yield return null; }
                yield return JourneyTests.Capture($"R{act}_{attack}_{i + 1}");
            }
            yield return Until(() => panda.State == BossState.Recovering || panda.State == BossState.PhaseTransition || panda.State == BossState.Idle, 20f, attack + " ends");
        }

        private IEnumerator Change(int act, string shot)
        {
            panda.definition.attacks = full.attacks.ToList();
            var stages = Object.FindFirstObjectByType<BossStages>();
            bool covered = false;
            float next = 0f;
            int taken = 0;
            for (float t = 0f; t < 15f && !(panda.Act == act && panda.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control on the way");
                covered |= stages.Under != null;
                if (stages.Busy && taken < 12 && t >= next) { next = t + 0.45f; yield return JourneyTests.Capture($"{shot}_{taken++:00}"); }
                yield return null;
            }
            Assert.That(panda.Act, Is.EqualTo(act));
            Assert.That(covered, Is.EqualTo(act != McBambooBoss.VerseAct), "a passage joins the places");
            Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked));
            Assert.That(player.transform.position.x, Is.InRange(panda.arena.minX - 2f, panda.arena.maxX + 2f), "Funky came along");
        }

        /// <summary>Six words, struck by real swings of the sword.</summary>
        private IEnumerator AnswerTheCypher(string shot)
        {
            yield return Until(() => panda.Act == McBambooBoss.CypherAct && panda.State == BossState.Attacking, 9f, "the Cypher");
            var pilot = new BambooPilot(1f);
            int taken = 0, seen = 0;
            for (float t = 0f; t < 18f && panda.Act == McBambooBoss.CypherAct; t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                input.Move = Vector2.zero;
                pilot.Step(player, panda, input);
                if (shot != null && panda.Answers > seen) { seen = panda.Answers; yield return JourneyTests.Capture($"{shot}_answer_{seen}"); }
                else if (shot != null && t > taken * 1.1f && taken < 10) yield return JourneyTests.Capture($"{shot}_{taken++:00}");
                yield return null;
            }
            input.Move = Vector2.zero;
            Assert.That(panda.Answers, Is.EqualTo(6), "swings of the sword send words back");
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheFirstThreeActs()
        {
            yield return Begin();
            yield return Show(1, McBambooBoss.MicCheck, 0.12f, 0.42f, 0.7f, 0.9f);
            yield return Show(1, McBambooBoss.SpitBars, 0.3f, 0.7f, 1.05f);
            yield return Show(1, McBambooBoss.BarBreaker, 0.3f, 0.6f, 0.83f, 1.1f);
            yield return Show(1, McBambooBoss.FlowState, 0.6f, 1.6f);
            yield return Show(1, McBambooBoss.Scratch, 0.4f, 1f, 1.4f);
            yield return Until(() => panda.State != BossState.Recovering, 4f, "ready again");
            yield return Until(() => panda.IsListening || panda.State != BossState.Attacking, 4f, "no attack in the way");
            Hit(1f, 500f);
            yield return Until(() => panda.IsStaggered, 10f, "stagger");
            yield return new WaitForSeconds(0.3f);
            yield return JourneyTests.Capture("R1_stagger");
            yield return Until(() => !panda.IsStaggered, 4f, "back on his feet");
            panda.definition.attacks = full.attacks.ToList();
            yield return Fell();
            for (int i = 0; i < 4; i++) { yield return new WaitForSeconds(0.45f); yield return JourneyTests.Capture("R2_dark_" + i); }
            yield return AnswerTheCypher("R2_cypher");
            yield return Change(McBambooBoss.TrainAct, "R3_train");
            Assert.That(panda.IsStaggered, "he fell off the sign");
            yield return JourneyTests.Capture("R3_fallen");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Night Express"));
            for (int i = 0; i < 12; i++) { yield return new WaitForSeconds(0.4f); player.Vitals.RefillForEncounter(); yield return JourneyTests.Capture($"R3_signals_{i:00}"); }
            yield return Show(3, McBambooBoss.TagWall, 0.5f, 1.1f);
            yield return Show(3, McBambooBoss.MicCheck, 0.9f);
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheRingToVictory()
        {
            yield return Begin();
            yield return Fell();
            yield return AnswerTheCypher(null);
            yield return Change(McBambooBoss.TrainAct, "R3_again");
            yield return Fell();
            yield return Change(McBambooBoss.RingAct, "R4_crash");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Ring"));
            yield return Show(4, McBambooBoss.Headspin, 0.3f, 0.8f, 1.4f);
            yield return Show(4, McBambooBoss.LastTrain, 0.5f, 1.15f, 1.35f);
            yield return Show(4, McBambooBoss.Scratch, 0.6f, 1.3f);
            yield return Show(4, McBambooBoss.TagWall, 0.9f, 1.4f);
            yield return Fell();
            yield return Change(McBambooBoss.VerseAct, "R5_ignite");
            yield return Show(5, McBambooBoss.MuralFist, 0.5f, 0.9f, 1.4f);
            yield return Show(5, McBambooBoss.FinalVerse, 0.3f, 0.75f, 1.45f, 2.7f, 3.2f);
            yield return Show(5, McBambooBoss.MicDrop, 1f, 2f);
            yield return Fell();
            yield return Until(() => director.State == EncounterState.Victory, 3f, "victory");
            yield return new WaitForSeconds(1.2f);
            yield return JourneyTests.Capture("R6_defeat");
            Assert.That(GameProgress.IsCleared(BossIds.McBamboo));
            Assert.That(GameProgress.Knows(MoveTechIds.Parry));
            Assert.That(GameProgress.OwnsOutfit(OutfitIds.GoldenEra));
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(screen.IsOpen);
            yield return new WaitForSecondsRealtime(1.8f);
            yield return JourneyTests.Capture("R7_victory");
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator TheAlleyLeadsToTheDojo()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.StartBoss(BossIds.McBamboo);
            yield return Until(() => SceneManager.GetActiveScene().name == "Rap", 8f, "the alley");
            yield return new WaitForSeconds(0.8f);
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            director = Object.FindFirstObjectByType<EncounterDirector>();
            Camera.main.aspect = 16f / 9f;
            yield return JourneyTests.Capture("R0_alley");
            input.Move = Vector2.right;
            yield return Until(() => director.State == EncounterState.GateOpening, 25f, "the gate");
            yield return new WaitForSeconds(0.6f);
            yield return JourneyTests.Capture("R0_gate");
            yield return Until(() => director.State == EncounterState.Intro, 25f, "walking right starts the duel");
            input.Move = Vector2.zero;
            yield return Until(() => director.IsDialoguePlaying, 8f, "the first line");
            yield return new WaitForSeconds(1f);
            yield return JourneyTests.Capture("R0_intro");
            for (float t = 0f; t < 30f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
        }

        /// <summary>The reward gear and the jukebox, for the eye. The song outlives the screen.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator RewardsAndTheJukebox()
        {
            foreach (string id in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo }) GameProgress.RecordVictory(id);
            GameProgress.RecordDuel(BossIds.McBamboo, new DuelStats { seconds = 200f, act = 5 }, true, 290f);
            GameProgress.SetMoveTech(MoveTechIds.Parry);
            GameProgress.SetLoadout(MoveIds.McBamboo);
            GameProgress.SetOutfit(OutfitIds.GoldenEra);
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.8f);
            Camera.main.aspect = 16f / 9f;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            yield return JourneyTests.Capture("R8_golden");
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f, "parry");
            var blow = new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 20f, Direction = Vector2.left, Point = player.transform.position };
            HitOutcome outcome = player.Vitals.ReceiveHit(blow);
            GameEvents.HitResolved?.Invoke(blow, outcome, player.gameObject);
            Assert.That(outcome, Is.EqualTo(HitOutcome.Parried));
            yield return new WaitForSeconds(0.06f);
            yield return JourneyTests.Capture("R8_parry");
            foreach (var (type, shot) in new[] { (typeof(LoadoutScreen), "R9_loadout"), (typeof(ClosetScreen), "R9_closet") })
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
            var ui = Object.FindFirstObjectByType<ShrineUi>();
            ui.OpenRematches();
            RematchScreen jukebox = ui.Rematch;
            yield return new WaitForSecondsRealtime(0.6f);
            yield return JourneyTests.Capture("R9_jukebox");
            while (jukebox.Shown.Id != BossIds.McBamboo) jukebox.Browse(1);
            jukebox.Listen();
            yield return new WaitForSecondsRealtime(0.8f);
            yield return JourneyTests.Capture("R9_listen");
            jukebox.PlayTrack("music.rap.express");
            yield return new WaitForSecondsRealtime(0.4f);
            jukebox.Close();
            Assert.That(AudioDirector.Instance.CurrentMusic, Is.EqualTo("music.rap.express"), "it plays on in the Shrine");
            yield return null;
            ui.OpenRematches();
            Assert.That(jukebox.PlayingTrack, Is.EqualTo("music.rap.express"), "the jukebox remembers");
            jukebox.StopTrack();
            Assert.That(AudioDirector.Instance.CurrentMusic, Is.EqualTo(AudioRoutes.ShrineMusic));
            jukebox.Close();
        }
    }
}

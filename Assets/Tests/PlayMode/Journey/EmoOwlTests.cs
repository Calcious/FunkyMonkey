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
    /// <summary>Emo Owl in the real scene: every act and every attack, photographed, through to the reward.</summary>
    public class EmoOwlTests
    {
        private string save;
        private EmoOwlBoss owl;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BossDefinition full;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "emo_owl.json");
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
            UiServices.Navigation.RetryBoss(BossIds.EmoOwl);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            owl = (EmoOwlBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            full = owl.definition;
            owl.definition = Object.Instantiate(full);
        }

        private HitOutcome Hit(float amount, float stagger = 0f) => owl.ReceiveHit(new DamageInfo { Amount = amount, Stagger = stagger, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        private IEnumerator Fell()
        {
            yield return Until(() => Hit(5000f) is HitOutcome.Hit or HitOutcome.Killed, 6f, "a blow that lands");
        }

        /// <summary>Makes him use one attack and photographs the warning and the moments given, in seconds after it starts.</summary>
        private IEnumerator Show(int act, string attack, params float[] moments)
        {
            owl.definition.attacks = full.attacks.Where(a => a.id == attack || a.id == EmoOwlBoss.SilentHunt).Select(a => { a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a)); a.minRange = 0f; a.maxRange = 99f; a.cooldown = 0f; return a; }).ToList();
            yield return Until(() => owl.State == BossState.Telegraph && owl.CurrentAttackId == attack, 16f, attack + " in act " + act);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(owl.definition.FindAttack(attack).telegraph * 0.6f);
            yield return JourneyTests.Capture($"W{act}_{attack}_0");
            yield return Until(() => owl.State == BossState.Attacking, 4f, attack + " starts");
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - start < moments[i]) { player.Vitals.RefillForEncounter(); yield return null; }
                yield return JourneyTests.Capture($"W{act}_{attack}_{i + 1}");
            }
            yield return Until(() => owl.State != BossState.Attacking && owl.State != BossState.Telegraph, 20f, attack + " ends");
        }

        private IEnumerator Change(int act, string shot)
        {
            owl.definition.attacks = full.attacks.ToList();
            var stages = Object.FindFirstObjectByType<BossStages>();
            float next = 0f;
            int taken = 0;
            for (float t = 0f; t < (act == EmoOwlBoss.SpireAct ? 60f : 15f) && !(owl.Act == act && owl.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control on the way");
                if (stages.Busy && taken < 12 && t >= next) { next = t + 0.45f; yield return JourneyTests.Capture($"{shot}_{taken++:00}"); }
                yield return null;
            }
            Assert.That(owl.Act, Is.EqualTo(act));
            Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked));
            Assert.That(player.transform.position.x, Is.InRange(owl.arena.minX - 2f, owl.arena.maxX + 2f), "Funky came along");
        }

        /// <summary>The belfry, played with real swings at the bells.</summary>
        private IEnumerator RingThem(string shot)
        {
            yield return Until(() => owl.Act == EmoOwlBoss.BelfryAct && owl.State == BossState.Attacking, 9f, "the hunt");
            var pilot = new OwlPilot(1f);
            int taken = 0, seen = 0;
            for (float t = 0f; t < 75f && owl.Act == EmoOwlBoss.BelfryAct; t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                input.Move = Vector2.zero;
                pilot.Step(player, owl, input);
                if (shot != null && owl.Rings > seen) { seen = owl.Rings; yield return JourneyTests.Capture($"{shot}_ring_{seen}"); }
                else if (shot != null && t > taken * 0.7f && taken < 18) yield return JourneyTests.Capture($"{shot}_{taken++:00}");
                yield return null;
            }
            pilot.Dispose();
            input.Move = Vector2.zero;
            Assert.That(owl.Rings, Is.GreaterThanOrEqualTo(1), "bells can be reached and rung");
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheFirstThreeActs()
        {
            yield return Begin();
            yield return Show(1, EmoOwlBoss.SilentWing, 0.05f, 0.14f, 0.3f);
            yield return Show(1, EmoOwlBoss.FallingFeather, 0.3f, 0.7f, 0.92f, 1.1f);
            yield return Show(1, EmoOwlBoss.MoonlitLament, 0.2f, 0.48f, 0.76f);
            yield return Show(1, EmoOwlBoss.QuillRain, 0.5f, 1.1f, 1.6f, 2.2f);
            yield return Until(() => owl.State != BossState.Attacking && owl.State != BossState.Telegraph, 6f, "no attack in the way");
            Hit(1f, 500f);
            yield return Until(() => owl.IsStaggered, 10f, "stagger");
            yield return new WaitForSeconds(0.3f);
            yield return JourneyTests.Capture("W1_stagger");
            yield return Until(() => !owl.IsStaggered, 5f, "back on his feet");
            owl.definition.attacks = full.attacks.ToList();
            yield return Fell();
            yield return Change(EmoOwlBoss.BelfryAct, "W2_updraft");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Belfry"));
            yield return RingThem("W2_belfry");
            yield return Change(EmoOwlBoss.NaveAct, "W3_toll");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Silent Nave"));
            yield return JourneyTests.Capture("W3_landed");
            yield return Show(3, EmoOwlBoss.CandlesOut, 0.5f, 1.2f, 1.6f, 3.2f);
            yield return Show(3, EmoOwlBoss.Moths, 0.4f, 0.9f);
            yield return Show(3, EmoOwlBoss.MidnightWaltz, 0.2f, 0.45f, 1.15f, 2.65f);
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheSpireToVictory()
        {
            yield return Begin();
            yield return Fell();
            yield return RingThem(null);
            yield return Change(EmoOwlBoss.NaveAct, "W3_again");
            yield return Fell();
            var running = player.StartCoroutine(RunRight());
            yield return Change(EmoOwlBoss.SpireAct, "W4_bridge");
            player.StopCoroutine(running);
            input.Move = Vector2.zero;
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Moonlit Spire"));
            yield return JourneyTests.Capture("W4_landed");
            yield return Show(4, EmoOwlBoss.FinalGoodbye, 0.2f, 0.8f, 1.4f);
            yield return Show(4, EmoOwlBoss.BleedingMoon, 0.7f, 1.2f, 1.9f);
            yield return Fell();
            yield return Change(EmoOwlBoss.EclipseAct, "W5_ignite");
            yield return Show(5, EmoOwlBoss.LastSong, 0.35f, 1.3f, 2.2f, 3f, 3.65f, 4f);
            yield return Fell();
            yield return Until(() => director.State == EncounterState.Victory, 3f, "victory");
            yield return new WaitForSeconds(1.2f);
            yield return JourneyTests.Capture("W6_defeat");
            Assert.That(GameProgress.IsCleared(BossIds.EmoOwl));
            Assert.That(GameProgress.Knows(MoveTechIds.ShadowGlide));
            Assert.That(GameProgress.OwnsOutfit(OutfitIds.Nocturne));
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(screen.IsOpen);
            yield return new WaitForSecondsRealtime(1.8f);
            yield return JourneyTests.Capture("W7_victory");
        }

        private IEnumerator RunRight()
        {
            while (true)
            {
                input.Move = Vector2.zero;
                if (OwlBridgePilot.On(owl) != null) OwlBridgePilot.Step(player, OwlBridgePilot.On(owl), input);
                yield return null;
            }
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator TheAtticLeadsToTheRoof()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.StartBoss(BossIds.EmoOwl);
            yield return Until(() => SceneManager.GetActiveScene().name == "Emo", 8f, "the attic");
            yield return new WaitForSeconds(0.8f);
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            director = Object.FindFirstObjectByType<EncounterDirector>();
            Camera.main.aspect = 16f / 9f;
            yield return JourneyTests.Capture("W0_yard");
            input.Move = Vector2.right;
            yield return Until(() => director.State == EncounterState.GateOpening, 25f, "the gate");
            yield return new WaitForSeconds(0.6f);
            yield return JourneyTests.Capture("W0_gate");
            yield return Until(() => director.State == EncounterState.Intro, 25f, "walking right starts the duel");
            input.Move = Vector2.zero;
            yield return Until(() => director.IsDialoguePlaying, 8f, "the first line");
            yield return new WaitForSeconds(1f);
            yield return JourneyTests.Capture("W0_intro");
            for (float t = 0f; t < 30f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
        }

        /// <summary>The reward gear and the jukebox, for the eye. The song outlives the screen.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator RewardsAndTheJukebox()
        {
            foreach (string id in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.EmoOwl }) GameProgress.RecordVictory(id);
            GameProgress.RecordDuel(BossIds.EmoOwl, new DuelStats { seconds = 200f, act = 5 }, true, 290f);
            GameProgress.SetMoveTech(MoveTechIds.ShadowGlide);
            GameProgress.SetLoadout(MoveIds.EmoOwl);
            GameProgress.SetOutfit(OutfitIds.Nocturne);
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.8f);
            Camera.main.aspect = 16f / 9f;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            yield return JourneyTests.Capture("W8_nocturne");
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f, "glide");
            yield return JourneyTests.Capture("W8_glide");
            foreach (var (type, shot) in new[] { (typeof(LoadoutScreen), "W9_loadout"), (typeof(ClosetScreen), "W9_closet") })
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
            ui.OpenMusic();
            JukeboxScreen jukebox = ui.Jukebox;
            yield return new WaitForSecondsRealtime(0.6f);
            yield return JourneyTests.Capture("W9_jukebox");
            while (jukebox.Shown.Id != BossIds.EmoOwl) jukebox.Browse(1);
            yield return new WaitForSecondsRealtime(0.8f);
            yield return JourneyTests.Capture("W9_listen");
            jukebox.PlayTrack("music.owl.nave");
            yield return new WaitForSecondsRealtime(0.4f);
            jukebox.Close();
            Assert.That(AudioDirector.Instance.CurrentMusic, Is.EqualTo("music.owl.nave"), "it plays on in the Shrine");
            yield return null;
            ui.OpenMusic();
            Assert.That(jukebox.PlayingTrack, Is.EqualTo("music.owl.nave"), "the jukebox remembers");
            jukebox.StopTrack();
            Assert.That(AudioDirector.Instance.CurrentMusic, Is.EqualTo(AudioRoutes.ShrineMusic));
            jukebox.Close();
        }
    }
}

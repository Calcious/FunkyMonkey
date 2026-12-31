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
    /// <summary>Punk Rat in the real scene: every act and every attack, photographed, through to the reward.</summary>
    public class PunkRatTests
    {
        private string save;
        private PunkRatBoss rat;
        private PlayerController player;
        private EncounterDirector director;
        private ScriptedPlayerInput input;
        private BossDefinition full;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "punk_rat.json");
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
            UiServices.Navigation.RetryBoss(BossIds.PunkRat);
            yield return Until(() => (director = Object.FindFirstObjectByType<EncounterDirector>()) != null && director.State == EncounterState.Fighting, 12f, "the fight");
            rat = (PunkRatBoss)director.boss;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            full = rat.definition;
            rat.definition = Object.Instantiate(full);
        }

        private HitOutcome Hit(float amount, float stagger = 0f) => rat.ReceiveHit(new DamageInfo { Amount = amount, Stagger = stagger, Source = player.gameObject, Team = Team.Player, AttackId = "test" });

        private IEnumerator Fell()
        {
            yield return Until(() => Hit(5000f) is HitOutcome.Hit or HitOutcome.Killed, 6f, "a blow that lands");
        }

        /// <summary>Makes him use one attack and photographs the warning and the moments given, in seconds after it starts.</summary>
        private IEnumerator Show(int act, string attack, params float[] moments)
        {
            rat.definition.attacks = full.attacks.Where(a => a.id == attack || a.id == PunkRatBoss.HideAndSeek).Select(a => { a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a)); a.minRange = 0f; a.maxRange = 99f; a.cooldown = 0f; return a; }).ToList();
            yield return Until(() => rat.State == BossState.Telegraph && rat.CurrentAttackId == attack, 16f, attack + " in act " + act);
            player.Vitals.RefillForEncounter();
            yield return new WaitForSeconds(rat.definition.FindAttack(attack).telegraph * 0.6f);
            yield return JourneyTests.Capture($"P{act}_{attack}_0");
            yield return Until(() => rat.State == BossState.Attacking, 4f, attack + " starts");
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - start < moments[i]) { player.Vitals.RefillForEncounter(); yield return null; }
                yield return JourneyTests.Capture($"P{act}_{attack}_{i + 1}");
            }
            yield return Until(() => rat.State != BossState.Attacking && rat.State != BossState.Telegraph, 20f, attack + " ends");
        }

        private IEnumerator Change(int act, string shot)
        {
            rat.definition.attacks = full.attacks.ToList();
            var stages = Object.FindFirstObjectByType<BossStages>();
            float next = 0f;
            int taken = 0;
            for (float t = 0f; t < 15f && !(rat.Act == act && rat.State != BossState.PhaseTransition); t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked), "Funky keeps control on the way");
                if (stages.Busy && taken < 12 && t >= next) { next = t + 0.45f; yield return JourneyTests.Capture($"{shot}_{taken++:00}"); }
                yield return null;
            }
            Assert.That(rat.Act, Is.EqualTo(act));
            Assert.That(player.State, Is.Not.EqualTo(PlayerState.Locked));
            Assert.That(player.transform.position.x, Is.InRange(rat.arena.minX - 2f, rat.arena.maxX + 2f), "Funky came along");
        }

        /// <summary>Hide and seek, played with real swings of the sword.</summary>
        private IEnumerator CatchHim(string shot)
        {
            yield return Until(() => rat.Act == PunkRatBoss.BinsAct && rat.State == BossState.Attacking, 9f, "hide and seek");
            var pilot = new RatPilot(1f);
            int taken = 0, seen = 0;
            for (float t = 0f; t < 75f && rat.Act == PunkRatBoss.BinsAct; t += Time.deltaTime)
            {
                player.Vitals.RefillForEncounter();
                input.Move = Vector2.zero;
                pilot.Step(player, rat, input);
                if (shot != null && rat.Catches > seen) { seen = rat.Catches; yield return JourneyTests.Capture($"{shot}_catch_{seen}"); }
                else if (shot != null && t > taken * 0.8f && taken < 14) yield return JourneyTests.Capture($"{shot}_{taken++:00}");
                yield return null;
            }
            pilot.Dispose();
            input.Move = Vector2.zero;
            Assert.That(rat.Catches, Is.GreaterThanOrEqualTo(1), "swings of the sword catch him");   // all four depend on where he pops up; the rules are tested in PunkRatRulesTests
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheFirstThreeActs()
        {
            yield return Begin();
            yield return Show(1, PunkRatBoss.CheapShot, 0.05f, 0.14f);
            yield return Show(1, PunkRatBoss.Gnaw, 0.15f, 0.4f, 0.65f);
            yield return Show(1, PunkRatBoss.LidToss, 0.3f, 0.8f, 1.2f);
            yield return Until(() => rat.HasLid, 6f, "the lid is back");
            yield return Show(1, PunkRatBoss.CherryBomb, 0.4f, 1f, 1.35f);
            yield return Show(1, PunkRatBoss.DumpsterDive, 0.4f, 0.82f, 1f);
            yield return Until(() => rat.State != BossState.Attacking && rat.State != BossState.Telegraph, 6f, "no attack in the way");
            Hit(1f, 500f);
            yield return Until(() => rat.IsStaggered, 10f, "stagger");
            yield return new WaitForSeconds(0.3f);
            yield return JourneyTests.Capture("P1_stagger");
            yield return Until(() => !rat.IsStaggered, 5f, "back on his feet");
            Hit(1f, 500f);
            Assert.That(rat.StaggerBuildup, Is.Zero, "nothing builds up right after a stagger");
            rat.definition.attacks = full.attacks.ToList();
            yield return Fell();
            yield return Change(PunkRatBoss.BinsAct, "P2_drain");
            yield return CatchHim("P2_bins");
            yield return Change(PunkRatBoss.SewerAct, "P3_fall");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Underground Pits"));
            yield return JourneyTests.Capture("P3_landed");
            for (int i = 0; i < 8; i++) { yield return new WaitForSeconds(0.45f); player.Vitals.RefillForEncounter(); yield return JourneyTests.Capture($"P3_sewer_{i:00}"); }
            yield return Show(3, PunkRatBoss.PipeRun, 0.6f, 1.2f, 1.35f, 2.4f);
            yield return Show(3, PunkRatBoss.StreetRiot, 0.25f, 0.7f, 1.15f, 1.62f);
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator ThePitToVictory()
        {
            yield return Begin();
            yield return Fell();
            yield return CatchHim(null);
            yield return Change(PunkRatBoss.SewerAct, "P3_again");
            yield return Fell();
            yield return Change(PunkRatBoss.PitAct, "P4_launch");
            Assert.That(Object.FindFirstObjectByType<LocationLabel>().Place, Is.EqualTo("The Pit"));
            yield return JourneyTests.Capture("P4_landed");
            yield return Show(4, PunkRatBoss.BottleStorm, 0.5f, 1.2f, 2f);
            yield return Show(4, PunkRatBoss.AnarchyCrash, 0.3f, 1f, 1.85f, 2f);
            yield return Until(() => rat.HasLid, 8f, "the lid is back");
            yield return Fell();
            yield return Change(PunkRatBoss.RiotAct, "P5_ignite");
            yield return Show(5, PunkRatBoss.Billboard, 0.5f, 1.1f, 1.3f, 1.6f);
            yield return Show(5, PunkRatBoss.Anarchy, 0.25f, 0.9f, 1.9f, 2.25f, 3f);
            yield return Fell();
            yield return Until(() => director.State == EncounterState.Victory, 3f, "victory");
            yield return new WaitForSeconds(1.2f);
            yield return JourneyTests.Capture("P6_defeat");
            Assert.That(GameProgress.IsCleared(BossIds.PunkRat));
            Assert.That(GameProgress.Knows(MoveTechIds.Scurry));
            Assert.That(GameProgress.OwnsOutfit(OutfitIds.RiotGear));
            Assert.That(GameProgress.OwnsRemix(RemixAttacks.GarbageDayId));
            Assert.That(GameProgress.RemixAttack, Is.EqualTo(RemixAttacks.FunkyExplosion), "nothing is swapped behind his back");
            Assert.That(GameProgress.KatanaIsNew(KatanaIds.Punk));
            var screen = Object.FindFirstObjectByType<VictoryScreen>();
            for (float t = 0f; t < 40f && !screen.IsOpen; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(screen.IsOpen);
            yield return JourneyTests.ShowOver(screen);
            yield return JourneyTests.Capture("P7_victory");
        }

        [UnityTest, Timeout(90000)]
        public IEnumerator TheYardLeadsToTheRuins()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.5f);
            UiServices.Navigation.StartBoss(BossIds.PunkRat);
            yield return Until(() => SceneManager.GetActiveScene().name == "Punk", 8f, "the yard");
            yield return new WaitForSeconds(0.8f);
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            director = Object.FindFirstObjectByType<EncounterDirector>();
            Camera.main.aspect = 16f / 9f;
            yield return JourneyTests.Capture("P0_yard");
            input.Move = Vector2.right;
            yield return Until(() => director.State == EncounterState.GateOpening, 25f, "the gate");
            yield return new WaitForSeconds(0.6f);
            yield return JourneyTests.Capture("P0_gate");
            yield return Until(() => director.State == EncounterState.Intro, 25f, "walking right starts the duel");
            input.Move = Vector2.zero;
            yield return Until(() => director.IsDialoguePlaying, 8f, "the first line");
            yield return new WaitForSeconds(1f);
            yield return JourneyTests.Capture("P0_intro");
            for (float t = 0f; t < 30f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
        }

        /// <summary>The reward gear and the jukebox, for the eye. The song outlives the screen.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator RewardsAndTheJukebox()
        {
            foreach (string id in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat }) GameProgress.RecordVictory(id);
            GameProgress.RecordDuel(BossIds.PunkRat, new DuelStats { seconds = 200f, act = 5 }, true, 290f);
            GameProgress.SetMoveTech(MoveTechIds.Scurry);
            GameProgress.SetLoadout(MoveIds.PunkRat);
            GameProgress.SetOutfit(OutfitIds.RiotGear);
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(0.8f);
            Camera.main.aspect = 16f / 9f;
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            yield return JourneyTests.Capture("P8_riot");
            input.PressMoveTech();
            yield return Until(() => player.State == PlayerState.MoveTech, 1f, "scurry");
            yield return JourneyTests.Capture("P8_scurry");
            foreach (var (type, shot) in new[] { (typeof(LoadoutScreen), "P9_loadout"), (typeof(ClosetScreen), "P9_closet") })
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
            yield return JourneyTests.Capture("P9_jukebox");
            while (jukebox.Shown.Id != BossIds.PunkRat) jukebox.Browse(1);
            yield return new WaitForSecondsRealtime(0.8f);
            yield return JourneyTests.Capture("P9_listen");
            jukebox.PlayTrack("music.punk.sewer");
            yield return new WaitForSecondsRealtime(0.4f);
            jukebox.Close();
            Assert.That(AudioDirector.Instance.CurrentMusic, Is.EqualTo("music.punk.sewer"), "it plays on in the Shrine");
            yield return null;
            ui.OpenMusic();
            Assert.That(jukebox.PlayingTrack, Is.EqualTo("music.punk.sewer"), "the jukebox remembers");
            jukebox.StopTrack();
            Assert.That(AudioDirector.Instance.CurrentMusic, Is.EqualTo(AudioRoutes.ShrineMusic));
            jukebox.Close();
        }
    }
}

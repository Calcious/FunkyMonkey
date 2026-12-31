using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Films what is only seen for a few seconds: the showcase of every boss, every Remix Attack, and the loadout screens.</summary>
    public class SceneTourTests
    {
        private static readonly string[] Bosses = { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat, BossIds.EmoOwl };
        private string save;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "scene_tour.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string boss in Bosses) GameProgress.RecordVictory(boss);
            GameProgress.RememberGathering();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static IEnumerator Wait(float seconds) { for (float t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null; }

        [UnityTest, Timeout(120000)]
        public IEnumerator EveryBossIsIntroduced()
        {
            SceneManager.LoadScene("Hub");
            yield return Wait(1f);
            foreach (string boss in BossIds.Standard)
            {
                var show = new GameObject("Showcase").AddComponent<BossShowcase>();
                int over = 0;
                show.Play(BossCatalog.Find(boss), () => over++);
                Assert.That(over, Is.Zero, boss + " has a showcase");
                Assert.That(show.IsOpen);
                float at = 0f;
                int shot = 0;
                foreach (float moment in new[] { .5f, 1.1f, 1.45f, 2.3f })
                {
                    yield return Wait(moment - at);
                    at = moment;
                    yield return JourneyTests.Capture("I_" + boss + "_" + shot++);
                }
                Assert.That(show.BossFrame, Is.GreaterThanOrEqualTo(6), "he holds his pose");
                yield return Wait(BossShowcase.Length - at + .3f);
                Assert.That(over, Is.EqualTo(1), "the duel loads once");
                Object.Destroy(show.gameObject);
                yield return null;
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator EveryRemixAttackHasItsScene()
        {
            SceneManager.LoadScene("Hub");
            yield return Wait(1f);
            GameObject funky = GameObject.FindGameObjectWithTag("Player");
            foreach (RemixAttack attack in RemixAttacks.All)
            {
                var cinema = new GameObject("Cinema").AddComponent<RemixCinema>();
                GameEvents.RemixAttackStarted?.Invoke(funky, attack.Id, RemixPerformance.CinematicImpact, true);
                Assert.That(cinema.ShowsScene, attack.Name);
                float at = 0f;
                int shot = 0;
                foreach (float moment in new[] { .5f, 1.1f, 1.8f })
                {
                    yield return Wait(moment - at);
                    at = moment;
                    yield return JourneyTests.Capture("C_" + attack.Art + "_" + shot++);
                }
                yield return Wait(RemixPerformance.CinematicImpact - at);
                GameEvents.RemixAttackImpact?.Invoke(funky, attack.Id);
                yield return Wait(.2f);
                Assert.That(cinema.Struck);
                yield return JourneyTests.Capture("C_" + attack.Art + "_" + shot++);
                GameEvents.RemixAttackEnded?.Invoke(funky, attack.Id);
                yield return Wait(.5f);
                Assert.That(cinema.IsOpen, Is.False, "it makes room for the fight");
                Object.Destroy(cinema.gameObject);
                yield return null;
            }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TheLoadoutAndItsShelves()
        {
            SceneManager.LoadScene("Hub");
            yield return Wait(1f);
            var loadout = Object.FindFirstObjectByType<LoadoutScreen>(FindObjectsInactive.Include);
            Assert.That(loadout, Is.Not.Null);
            loadout.Open();
            yield return Wait(.5f);
            yield return JourneyTests.Capture("L_loadout");
            loadout.Close();
            GameProgress.RecordDuel(BossIds.EmoOwl, new DuelStats { seconds = 263f, hitsTaken = 7, flasksUsed = 1, act = 5 }, true, 290f);
            foreach (System.Type type in new[] { typeof(SavedCombosScreen), typeof(RelicScreen), typeof(ClosetScreen), typeof(KatanaScreen), typeof(BossSelectScreen), typeof(RematchScreen), typeof(JukeboxScreen), typeof(GlossaryScreen) })
            {
                var screen = (UiScreen)Object.FindFirstObjectByType(type, FindObjectsInactive.Include) ?? (UiScreen)new GameObject(type.Name).AddComponent(type);
                screen.Open();
                yield return Wait(.5f);
                yield return JourneyTests.Capture("L_" + type.Name);
                screen.Close();
                yield return null;
            }
            GameObject.FindGameObjectWithTag("Player").transform.position = new Vector3(37.5f, 0.1f);
            yield return Wait(1.5f);
            yield return JourneyTests.Capture("L_devices");
            GameProgress.RecordVictory(BossIds.ElectroPopFlamingo);
            var board = new GameObject("Board").AddComponent<BossSelectScreen>();
            board.Open();
            yield return Wait(.5f);
            yield return JourneyTests.Capture("L_all_beaten");
        }

        /// <summary>The introduction must be seen above the cabinet that opened it.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator ARematchShowsItsIntroduction()
        {
            SceneManager.LoadScene("Hub");
            yield return Wait(1f);
            var ui = Object.FindFirstObjectByType<ShrineUi>();
            ui.OpenRematches();
            yield return Wait(.5f);
            Object.FindFirstObjectByType<RematchScreen>().Play();
            yield return Wait(2.2f);
            yield return JourneyTests.Capture("L_rematch_intro");
            Assert.That(Object.FindFirstObjectByType<BossShowcase>().IsOpen);
            yield return Wait(4f);
            Assert.That(SceneManager.GetActiveScene().name, Is.Not.EqualTo("Hub"), "and then the duel loads");
        }
    }
}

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
    /// <summary>The menus and the real player in the Shrine have to tell the same story about katana and outfit.</summary>
    public class KatanaMenuTests
    {
        private string save;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "katana_menus.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            GameProgress.RememberGathering();
        }

        [TearDown]
        public void TearDown()
        {
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static string[] Words(Component screen) => screen.GetComponentsInChildren<PixelText>().Where(t => t.enabled).Select(t => t.Text).ToArray();

        [UnityTest, Timeout(90000)]
        public IEnumerator TheLoadoutShowsWhatThePlayerReallyHas()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSecondsRealtime(1f);
            var player = Object.FindFirstObjectByType<PlayerController>();
            var loadout = Object.FindFirstObjectByType<LoadoutScreen>(FindObjectsInactive.Include);

            // Two of his own moves and his own katana: both give critical chance.
            GameProgress.SetLoadout(new[] { MoveIds.QuickDraw, MoveIds.Rake, MoveIds.EmoOwl[2], MoveIds.EmoOwl[3], MoveIds.KurtCrowbain[4] });
            GameProgress.SaveLoadout(0);
            GameServices.WearKatana(KatanaIds.Crow);
            UiServices.Wardrobe.Wear(OutfitIds.Nocturne);
            GameProgress.SaveLoadout(1);
            UiServices.Loadout.LoadFrom(0);
            Assert.AreEqual(KatanaIds.Funky, GameProgress.Katana, "a saved combo brings its katana along");
            loadout.Show(false);
            yield return new WaitForSecondsRealtime(.6f);
            Assert.Greater(player.CriticalChance, 8);
            CollectionAssert.Contains(Words(loadout), "Total " + player.CriticalChance + "%");
            yield return JourneyTests.Capture("KM_loadout_funky");
            loadout.Close();

            UiServices.Loadout.LoadFrom(1);
            loadout.Show(false);
            yield return new WaitForSecondsRealtime(.6f);
            Assert.Greater(player.EchoChance, 10);
            CollectionAssert.Contains(Words(loadout), "Rusted Hymn");
            CollectionAssert.Contains(Words(loadout), "Total " + player.EchoChance + "%");
            yield return JourneyTests.Capture("KM_loadout_crow");
            loadout.Close();

            GameProgress.SetLoadout(new[] { MoveIds.QuickDraw, MoveIds.MetalGoat[1], MoveIds.EmoOwl[2], MoveIds.PunkRat[3], MoveIds.SynthHawk[4] });
            GameServices.WearKatana(KatanaIds.Dub);
            loadout.Show(false);
            yield return new WaitForSecondsRealtime(.6f);
            CollectionAssert.Contains(Words(loadout), "Thousand Eyes");
            yield return JourneyTests.Capture("KM_loadout_five");
            loadout.Close();

            var saved = loadout.gameObject.AddComponent<SavedCombosScreen>();
            saved.Show(false);
            yield return new WaitForSecondsRealtime(.6f);
            CollectionAssert.Contains(Words(saved), "Soul Cutter");
            yield return JourneyTests.Capture("KM_saved");
            saved.Close();
        }

        /// <summary>Mirror and finishing screen: he holds the katana he wears, also when a new one floats above him.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator ThePicturesOfFunkyHoldTheWornKatana()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSecondsRealtime(1f);
            GameServices.WearKatana(KatanaIds.Hawk);
            UiServices.Wardrobe.Wear(OutfitIds.Nocturne);
            var closet = new GameObject("Closet").AddComponent<ClosetScreen>();
            closet.Open();
            yield return new WaitForSecondsRealtime(.6f);
            Assert.IsTrue(Sword(closet), "in the mirror");
            yield return JourneyTests.Capture("KM_closet_hawk");
            closet.Close();
            Object.Destroy(closet.gameObject);
            yield return null;

            var stats = new DuelStats { seconds = 180f, hitsTaken = 2, perfectDodges = 9, act = 5 };
            foreach (bool first in new[] { false, true })
            {
                var won = new GameObject("Victory").AddComponent<VictoryScreen>();
                won.Show(BossIds.PunkRat, first, new DuelResult { Run = new DuelRun { stats = stats, grade = DuelGrade.A, score = 82 }, NewBest = true }, null);
                yield return JourneyTests.ShowOver(won);
                yield return new WaitForSecondsRealtime(.5f);
                Assert.IsTrue(Sword(won), "on the stage");
                yield return JourneyTests.Capture(first ? "KM_victory_first" : "KM_victory_hawk");
                won.Close();
                Object.Destroy(won.gameObject);
                yield return null;
            }
        }

        private static bool Sword(Component screen) => screen.GetComponentsInChildren<UnityEngine.UI.RawImage>().Any(i => i.name == "Katana" && i.enabled);

        [UnityTest, Timeout(60000)]
        public IEnumerator TheGlossaryPagesAboutThem()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSecondsRealtime(1f);
            var glossary = new GameObject("Glossary").AddComponent<GlossaryScreen>();
            glossary.Open();
            yield return new WaitForSecondsRealtime(.4f);
            var select = typeof(GlossaryScreen).GetMethod("Select", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            foreach (string name in new[] { "Katana", "Outfit bonus", "Remix Attack", "Showtime", "Stillness" })
            {
                select.Invoke(glossary, new object[] { System.Array.FindIndex(GlossaryPages.All.ToArray(), e => e.Term != null && e.Term.Name == name) });
                Assert.AreEqual(name, glossary.Current.Name);
                yield return new WaitForSecondsRealtime(.2f);
                yield return JourneyTests.Capture("KM_glossary_" + name.Replace(' ', '_'));
            }
            glossary.Close();
        }
    }
}

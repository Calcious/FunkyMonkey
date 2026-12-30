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
    /// <summary>Uses the switch, the dice and the keyword filter in the real Shrine and films them.</summary>
    public class ShuffleTourTests
    {
        private string save;
        private bool mode;

        [SetUp]
        public void SetUp()
        {
            mode = GameplaySettings.SuggestedShuffle;
            GameplaySettings.SuggestedShuffle = false;
            save = Path.Combine(Application.temporaryCachePath, "shuffle_tour.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string boss in BossIds.Standard) if (boss != BossIds.EmoOwl) GameProgress.RecordVictory(boss);
        }

        [TearDown]
        public void TearDown()
        {
            GameplaySettings.SuggestedShuffle = mode;
            PlayerPrefs.Save();
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static IEnumerator Wait(float seconds) { for (float t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, .05f)) yield return null; }
        private static UiControl Control(string name) => Object.FindObjectsByType<UiControl>(FindObjectsSortMode.None).Single(c => c.name == name);

        private static IEnumerator Press(string name)
        {
            UiControl control = Control(name);
            control.Select();
            yield return Wait(.2f);
            control.OnSubmit(null);
            yield return Wait(.7f);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator SwitchDiceAndKeywords()
        {
            SceneManager.LoadScene("Hub");
            yield return Wait(1f);
            var loadout = Object.FindFirstObjectByType<LoadoutScreen>(FindObjectsInactive.Include);
            loadout.Open();
            yield return Wait(.5f);
            yield return JourneyTests.Capture("K_open");
            yield return Press("Shuffle mode");
            Assert.That(GameplaySettings.SuggestedShuffle);
            yield return JourneyTests.Capture("K_switch");
            for (int i = 0; i < 3; i++)
            {
                yield return Press("Button Shuffle");
                yield return JourneyTests.Capture("K_suggested_" + i);
            }
            yield return Press("Keyword filter");
            Assert.That(Object.FindFirstObjectByType<KeywordScreen>().IsOpen);
            yield return JourneyTests.Capture("K_picker");
            int volume = LoadoutList.KeywordsInUse(UiServices.Loadout).FindIndex(k => k.term.Name == "Volume");
            yield return Press("Keyword " + volume);
            yield return JourneyTests.Capture("K_filtered");
            Control("Slot 1").Select();
            yield return Wait(.3f);
            yield return JourneyTests.Capture("K_filtered_slot");
            yield return Press("Button Shuffle");
            yield return JourneyTests.Capture("K_themed");
            yield return Press("Keyword filter");
            yield return JourneyTests.Capture("K_cleared");
            loadout.Close();
            GameProgress.RecordVictory(BossIds.EmoOwl);
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            loadout.Open();
            yield return Press("Set True Funky");
            CollectionAssert.AreEqual(MoveIds.True, GameProgress.Loadout);
            yield return JourneyTests.Capture("K_true");
            yield return Press("Set Synth Hawk");
            yield return JourneyTests.Capture("K_hawk");
            string[] roomy = { MoveIds.RustCutRemix, MoveIds.FeedbackRemix, MoveIds.BrokenChordRemix, MoveIds.StarSpinRemix, MoveIds.SupernovaFinaleRemix };
            string[] tight = { MoveIds.SilentWingRemix, MoveIds.FlashDanceRemix, MoveIds.AfterimageArrayRemix, MoveIds.PrismSpiralRemix, MoveIds.LastEncoreRemix };
            foreach (string[] combo in new[] { roomy, tight })
            {
                GameProgress.SetLoadout(combo);
                Control("Slot 1").Select();
                yield return Wait(.2f);
                Control("Slot 0").Select();
                yield return Wait(.2f);
                yield return JourneyTests.Capture(combo == roomy ? "K_roomy" : "K_tight");
            }
            yield return Press("Keyword filter");
            yield return JourneyTests.Capture("K_picker_all");
            yield return Press("Keyword " + LoadoutList.KeywordsInUse(UiServices.Loadout).FindIndex(k => k.term.Name == "Famous Last Words"));
            yield return JourneyTests.Capture("K_last_words");
            yield return Press("Keyword filter");
            Control("Set Funky").Select();
            yield return Wait(.3f);
            yield return JourneyTests.Capture("K_first_style");
            yield return Press("Button Shuffle");
            yield return JourneyTests.Capture("K_all");
            loadout.Close();
        }
    }
}

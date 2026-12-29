using System.Collections;
using System.IO;
using System.Linq;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FunkyMonkey.Tests
{
    /// <summary>The first thing anybody sees: the poster arriving, the menu at rest and with another button lit, and the story.</summary>
    public class TitleTests
    {
        private string save;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "title.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TheMenuAndTheStory()
        {
            SceneManager.LoadScene("MainMenu");
            yield return null;
            yield return new WaitForSecondsRealtime(0.4f);
            yield return JourneyTests.Capture("T_0_arrives");
            yield return new WaitForSecondsRealtime(2.2f);
            yield return JourneyTests.Capture("T_1_menu");
            UiTab[] tabs = Object.FindObjectsByType<UiTab>(FindObjectsSortMode.None);
            Assert.That(tabs.Length, Is.GreaterThanOrEqualTo(6));
            UiTab options = tabs.First(t => t.Text == "Options");
            options.OnPointerEnter(new PointerEventData(EventSystem.current));
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(options.Focused, "the mouse lights the whole button");
            Assert.That(tabs.Count(t => t.Focused), Is.EqualTo(1));
            yield return JourneyTests.Capture("T_2_hover");
            var story = Object.FindFirstObjectByType<StoryIntro>();
            story.Open();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return JourneyTests.Capture("T_3_story");
        }
    }
}

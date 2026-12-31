using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>The katana wheel of the real Shrine: what the AudioDirector really starts.</summary>
    [Category("Quiet")]   // it listens to the running mix in real time
    public class LiveKatanaAudioTests
    {
        private readonly List<string> heard = new List<string>();
        private string save;
        private Func<bool> usual;
        private KatanaRack rack;
        private ShrineUi ui;

        [SetUp]
        public void SetUp()
        {
            usual = ShrineGathering.CanEnter;
            ShrineGathering.CanEnter = () => true;
            save = Path.Combine(Application.temporaryCachePath, "live_katana_audio.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            RouterEars.AsAtTheStart();
            heard.Clear();
            AudioDirector.Played += Note;
        }

        [TearDown]
        public void TearDown()
        {
            AudioDirector.Played -= Note;
            Time.timeScale = 1f;
            ShrineGathering.CanEnter = usual;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private void Note(string id) => heard.Add(id);
        private int Times(string prefix) => heard.Count(h => h.StartsWith(prefix, StringComparison.Ordinal));

        private IEnumerator Visit()
        {
            SceneManager.LoadScene("Hub");
            yield return null;
            yield return null;
            rack = Object.FindFirstObjectByType<KatanaRack>();
            ui = Object.FindFirstObjectByType<ShrineUi>();
            var player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = new ScriptedPlayerInput();
            player.transform.position = new Vector3(rack.transform.position.x - 2.4f, 0.05f);
            yield return new WaitForSeconds(2.5f);
        }

        private IEnumerator Rest()
        {
            float end = Time.realtimeSinceStartup + 5f;
            while (!rack.Resting) { Assert.Less(Time.realtimeSinceStartup, end); yield return null; }
            yield return new WaitForSecondsRealtime(0.4f);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator EveryKatanaOfTheWheelIsHeard()
        {
            foreach (string boss in Katanas.All.Where(k => k.Boss != null).Select(k => k.Boss)) GameProgress.RecordVictory(boss);
            GameProgress.RememberGathering();
            yield return Visit();
            Assert.AreEqual(1, Times(AudioRoutes.KatanasArrive), "nine arrive together");
            Assert.AreEqual(0, Times(AudioRoutes.RelicUnlocked));
            ui.OpenKatanas();
            yield return new WaitForSecondsRealtime(1f);
            for (int i = 1; i <= Katanas.All.Length; i++)
            {
                Katana katana = Katanas.All[i % Katanas.All.Length];
                heard.Clear();
                ui.Katanas.Browse(1);
                yield return Rest();
                ui.Katanas.Equip();
                yield return new WaitForSecondsRealtime(0.3f);
                CollectionAssert.AreEqual(new[] { AudioRoutes.KatanaTurnForward, AudioRoutes.KatanaSettled, AudioRoutes.KatanaHum(katana.Art), AudioRoutes.KatanaDraw(katana.Art) },
                    heard.Where(h => h.StartsWith("sfx.katana.") || h.StartsWith("sfx.ui.")).ToArray(), katana.Name);
            }
            heard.Clear();
            ui.Katanas.Browse(-1);
            yield return null;
            Assert.AreEqual(1, Times(AudioRoutes.KatanaTurnBack));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator EmptyPlacesClickAndRefuseAndTwentyPressesStayOneSound()
        {
            yield return Visit();
            Assert.AreEqual(0, Times(AudioRoutes.KatanasArrive), "nothing new");
            ui.OpenKatanas();
            yield return new WaitForSecondsRealtime(1f);
            ui.Katanas.Browse(1);
            yield return Rest();
            Assert.AreEqual(0, Times(AudioRoutes.KatanaHumPrefix), "no light, no hum");
            ui.Katanas.Equip();
            Assert.AreEqual(1, Times(AudioRoutes.KatanaRefused));
            Assert.AreEqual(0, Times(AudioRoutes.KatanaDrawPrefix));

            heard.Clear();
            int most = 0;
            for (int i = 0; i < 20; i++)
            {
                ui.Katanas.Browse(1);
                for (float t = 0f; t < 0.1f; t += Time.unscaledDeltaTime)
                {
                    most = Mathf.Max(most, AudioDirector.Instance.GetComponentsInChildren<AudioSource>().Count(s => s.isPlaying && s.clip != null && s.clip.name.StartsWith("sfx.katana.turn")));
                    yield return null;
                }
            }
            Assert.That(Times(AudioRoutes.KatanaTurnPrefix), Is.InRange(10, 20));
            Assert.LessOrEqual(most, 2, "one that ends and one that begins");
            Assert.LessOrEqual(Times(AudioRoutes.KatanaSettled), 1, "it never came to rest");
            yield return Rest();
            Assert.AreEqual(1, Times(AudioRoutes.KatanaSettled));
        }

        /// <summary>His own button in the Shrine: one ring when one sees the blade, one click when it is home, the same pair for every katana. A swing brings the blade out without them.</summary>
        [UnityTest, Timeout(90000)]
        public IEnumerator TheButtonRingsAndClicksOnceAndASwingDoesNot()
        {
            GameProgress.RecordVictory(BossIds.MetalGoat);
            yield return Visit();
            var player = Object.FindFirstObjectByType<PlayerController>();
            var input = (ScriptedPlayerInput)player.Input;
            int drawn = 0, sheathed = 0;
            void Drawn(GameObject who) => drawn++;
            void Sheathed(GameObject who) => sheathed++;
            GameEvents.SwordDrawn += Drawn;
            GameEvents.SwordSheathed += Sheathed;
            try
            {
                foreach (string katana in new[] { null, KatanaIds.Goat })
                {
                    if (katana != null) { Assert.IsTrue(GameServices.WearKatana(katana), katana); yield return new WaitForSeconds(0.5f); }
                    heard.Clear(); drawn = sheathed = 0;
                    input.PressSword();
                    for (float t = 0f; t < 4f && (drawn == 0 || player.IsFlourishing); t += Time.deltaTime) yield return null;
                    Assert.AreEqual(1, drawn);
                    CollectionAssert.AreEqual(new[] { AudioRoutes.SwordDrawn }, Blade(), katana);
                    input.PressSword();
                    for (float t = 0f; t < 4f && (sheathed == 0 || player.IsFlourishing); t += Time.deltaTime) yield return null;
                    Assert.AreEqual(1, sheathed);
                    CollectionAssert.AreEqual(new[] { AudioRoutes.SwordDrawn, AudioRoutes.SwordSheathed }, Blade(), katana);
                }
                heard.Clear(); drawn = 0;
                input.PressAttack();
                for (float t = 0f; t < 2f && !player.SwordOut; t += Time.deltaTime) yield return null;
                Assert.IsTrue(player.SwordOut);
                yield return new WaitForSeconds(0.3f);
                Assert.AreEqual(0, drawn);
                Assert.IsEmpty(Blade(), "a swing has its own sound");
                Assert.IsNotEmpty(heard);
            }
            finally
            {
                GameEvents.SwordDrawn -= Drawn;
                GameEvents.SwordSheathed -= Sheathed;
            }
        }

        private string[] Blade() => heard.Where(h => h.StartsWith("sfx.katana.", StringComparison.Ordinal)).ToArray();
    }
}

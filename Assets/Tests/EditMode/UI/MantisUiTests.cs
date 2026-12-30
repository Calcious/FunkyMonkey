using System.Linq;
using System.Reflection;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>What the HUD, the speech panel and the relic note do for the final boss, and that nothing changes for the others.</summary>
    public class MantisUiTests
    {
        private GameObject host;

        [SetUp]
        public void SetUp()
        {
            var data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data;
            host = new GameObject("Mantis UI test");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (UiScreen screen in host.GetComponents<UiScreen>()) Call(screen, "OnDisable");
            Object.DestroyImmediate(host);
            foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null;
        }

        private static void Call(MonoBehaviour target, string message) => target.GetType().GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(target, null);

        private T Screen<T>() where T : UiScreen
        {
            T screen = host.AddComponent<T>();
            Call(screen, "OnEnable");
            screen.Open();
            return screen;
        }

        private Image[] Lamps() => host.GetComponentsInChildren<Image>(true).Where(i => i.enabled && i.sprite != null && (i.sprite.name == "act_on" || i.sprite.name == "act_off")).ToArray();
        private PixelText Word(string text) => host.GetComponentsInChildren<PixelText>(true).First(t => t.Text == text);

        [TestCase(BossIds.MainstreamMantis, 7)]
        [TestCase(BossIds.MetalGoat, 5)]
        [TestCase(BossIds.EmoOwl, 5)]
        public void ThereIsALampForEveryAct(string boss, int acts)
        {
            Screen<BattleHud>();
            GameEvents.EncounterStateChanged?.Invoke(boss, EncounterState.Fighting);
            GameEvents.BossPhaseChanged?.Invoke(boss, 3);
            Image[] lamps = Lamps();
            Assert.AreEqual(acts, lamps.Length);
            Assert.AreEqual(3, lamps.Count(l => l.sprite.name == "act_on"));
            Assert.AreEqual(acts, lamps.Select(l => l.rectTransform.position.x).Distinct().Count(), "side by side");
            UiRect first = UiLayout.Hud.ActLamp(0, acts), last = UiLayout.Hud.ActLamp(acts - 1, acts), name = UiLayout.Hud.BossName;
            Assert.AreEqual(UiLayout.Hud.ActLamp(4, 5).X, last.X, "they end where they always end");
            Assert.Greater(first.X, name.X + UiTheme.Body.Measure(BossCatalog.Find(boss).Name) + 4, "clear of his name");
        }

        [Test]
        public void TheSmallWordsHaveInkAroundThemOnlyInTheWhiteAct()
        {
            Screen<BattleHud>();
            Screen<LocationLabel>().Show("Cover Version");
            GameEvents.EncounterStateChanged?.Invoke(BossIds.MainstreamMantis, EncounterState.Fighting);
            string[] words = { "Stagger", BossCatalog.Mantis.Name, "Cover Version" };
            for (int act = 1; act <= 7; act++)
            {
                GameEvents.BossPhaseChanged?.Invoke(BossIds.MainstreamMantis, act);
                foreach (string word in words) Assert.AreEqual(act == MainstreamMantisBoss.CoverAct, Word(word).Outline, $"{word} in act {act}");
            }
            GameEvents.BossPhaseChanged?.Invoke(BossIds.MetalGoat, 5);
            foreach (string word in words) Assert.IsFalse(Word(word).Outline, word);
        }

        [Test]
        public void TheRelicNoteStaysClearOfWhoeverTalks()
        {
            UiRect low = UiLayout.RelicNote.Lower, panel = UiLayout.Dialogue.Panel, face = UiLayout.Dialogue.Portrait;
            Assert.GreaterOrEqual(low.Y, Mathf.Max(panel.Y + panel.H, face.Y + face.H));
            Screen<RelicToast>();
            var box = (RectTransform)host.GetComponentsInChildren<RectTransform>(true).First(t => t.name == "Note");
            float usual = box.position.y;
            GameEvents.EncounterStateChanged?.Invoke(BossIds.MainstreamMantis, EncounterState.Victory);
            Assert.Less(box.position.y, usual, "before the first word");
            float lower = box.position.y;
            GameEvents.DialogueLine?.Invoke("Mainstream Mantis", "Forty number ones...");
            Assert.AreEqual(lower, box.position.y, 0.01f, "it does not move while it is read");
            GameEvents.DialogueLine?.Invoke("", "");
            GameEvents.EncounterStateChanged?.Invoke(BossIds.MainstreamMantis, EncounterState.Leaving);
            Assert.AreEqual(usual, box.position.y, 0.01f);
        }

        [Test]
        public void TheTruePortraitExists()
        {
            var library = Resources.Load<PortraitLibrary>(PortraitLibrary.ResourcePath);
            Sprite suit = library.Find(BossIds.MainstreamMantis, 96), bare = library.Find(BossIds.MainstreamMantis + DialogueBox.TrueForm, 96);
            Assert.IsNotNull(suit);
            Assert.IsNotNull(bare);
            Assert.AreNotSame(suit, bare);
            Assert.IsTrue(UiTheme.Has(BossCatalog.Mantis.Icon + "_15") && UiTheme.Has(BossCatalog.Mantis.Icon + "_48"), "his own badge");
        }

        [Test]
        public void HeCanBeFoughtAgain() => Assert.IsTrue(new GameServices().IsAvailable(BossIds.MainstreamMantis));
    }
}

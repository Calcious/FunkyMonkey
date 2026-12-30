using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FunkyMonkey.Tests
{
    /// <summary>The words of the game, and the texts that use them.</summary>
    public class GlossaryTests
    {
        private static string[] Found(string text) => Glossary.Parse(text).Where(p => p.Term != null).Select(p => p.Term.Name).ToArray();

        /// <summary>Everything a player can read about gear, moves and bonuses.</summary>
        private static IEnumerable<string> Texts()
        {
            foreach (MoveTrait t in MoveTraits.All) yield return t.Text;
            foreach (RemixAttack a in RemixAttacks.All) { yield return a.Text; yield return a.Extra; }
            foreach (OffHand h in OffHands.All) yield return h.Text;
            foreach (RelicDefinition r in Relics.All) { yield return r.Gain; yield return r.Cost; yield return r.Condition; }
            foreach (BuildConfig c in System.Enum.GetValues(typeof(BuildConfig))) yield return BonusText.Config(c);
            foreach (Term t in Glossary.All) yield return t.Text;
        }

        [Test]
        public void EveryTermAndSpellingIsThereOnce()
        {
            Assert.That(Glossary.All.Select(t => t.Name), Is.Unique);
            Assert.That(Glossary.All.SelectMany(t => t.Words), Is.Unique);
            foreach (Term t in Glossary.All) Assert.IsTrue(Glossary.Parse(t.Name).Any(p => p.Term == t), t.Name + " is not found under its own name");
        }

        [Test]
        public void TheWordsTheOwnerAskedAboutAreExplained()
        {
            foreach (string word in new[] { "Hit", "Combo", "Stagger", "Volume", "Tempo", "Discord", "Echo", "Poison", "Critical", "Closer", "Move Tech" })
                Assert.IsNotNull(Glossary.Find(word), word);
        }

        [Test]
        public void TheLongestTermWinsAndCountsOnce()
        {
            CollectionAssert.AreEqual(new[] { "Remix Attack" }, Found("Your Remix Attack beats another Remix Attack."));
            CollectionAssert.AreEqual(new[] { "Hit" }, Found("Three hits. Another hit."));
        }

        [Test]
        public void OnlyWholeWordsCount()
        {
            Assert.IsEmpty(Found("A white pit."));
            Assert.IsEmpty(Found("Spotlight Step. Hell of a Solo."), "names of moves are not terms");
            Assert.IsEmpty(Glossary.Parse(""));
            Assert.IsEmpty(Glossary.Parse(null));
        }

        [Test]
        public void PartsPutTheTextBackTogether()
        {
            foreach (string text in Texts()) Assert.AreEqual(text ?? "", string.Concat(Glossary.Parse(text).Select(p => p.Text)));
        }

        [Test]
        public void NobodyHasToGuessWhichHitIsMeant()
        {
            foreach (string text in Texts()) StringAssert.DoesNotMatch(@"(?i)\bfirst hit\b", text ?? "");
        }
    }

    public class TermLayoutTests
    {
        [SetUp] public void SetUp() => UiTheme.EnsureLoaded();

        [Test]
        public void ACardIsWholeAndNeverCoversItsWord()
        {
            foreach (Term t in Glossary.All)
            {
                int h = TermLayout.CardHeight(UiTheme.Body, t);
                for (int y = 2; y < 350; y += 12)
                    for (int x = 2; x < 580; x += 48)
                    {
                        var word = new UiRect(x, y, 56, 8);
                        UiRect card = TermLayout.Card(word, UiLayout.TermCard.Width, h);
                        Assert.IsTrue(card.X >= 0 && card.Y >= 0 && card.Right <= UiLayout.Width && card.Bottom <= UiLayout.Height, t.Name + " " + x + "," + y);
                        Assert.IsFalse(card.X < word.Right && word.X < card.Right && card.Y < word.Bottom && word.Y < card.Bottom, t.Name + " covers its word at " + x + "," + y);
                    }
            }
        }
    }

    /// <summary>The explanations and the damage numbers as they appear on a screen.</summary>
    public class ClarityScreensTests
    {
        private GameObject host;
        private UiPreviewData data;

        [SetUp]
        public void SetUp()
        {
            data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data;
            host = new GameObject("Clarity test");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (DamageNumbers n in host.GetComponents<DamageNumbers>()) Call(n, "OnDisable");
            Object.DestroyImmediate(host);
            foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null;
        }

        private static void Call(MonoBehaviour target, string message)
        {
            MethodInfo method = null;
            for (System.Type t = target.GetType(); t != null && method == null; t = t.BaseType) method = t.GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(target, null);
        }

        private string[] Words() => host.GetComponentsInChildren<PixelText>().Select(t => t.Text).ToArray();
        private UiControl Control(string name) => host.GetComponentsInChildren<UiControl>().Single(c => c.name == name);
        private string[] Combo() => Enumerable.Range(0, 5).Select(i => data.MoveIn((ComboSlot)i)).ToArray();

        private DamageNumbers Numbers()
        {
            var numbers = host.AddComponent<DamageNumbers>();
            Call(numbers, "OnEnable");
            return numbers;
        }

        [Test]
        public void OneButtonWalksThroughTheWordsOfALoadout()
        {
            var screen = host.AddComponent<LoadoutScreen>();
            screen.Show(false);
            var seen = new List<Term>();
            while (screen.TermCard.Step() && screen.TermCard.Shown != null && seen.Count < 50)
            {
                Assert.IsTrue(screen.TermCard.Pinned);
                seen.Add(screen.TermCard.Shown);
            }
            Assert.IsNotEmpty(seen);
            Assert.Less(seen.Count, 50, "after the last word the card closes");
            Assert.IsNull(screen.TermCard.Shown);
            screen.TermCard.Step();
            Assert.IsTrue(screen.TermCard.Unpin(), "back closes the card first");
            Assert.IsFalse(screen.TermCard.Unpin());
            Assert.IsTrue(screen.IsOpen);
        }

        [Test]
        public void PressingASetFillsTheComboAndALockedOneDoesNot()
        {
            var screen = host.AddComponent<LoadoutScreen>();
            screen.Show(false);
            Assert.AreEqual(BossIds.Standard.Length + 3, host.GetComponentsInChildren<UiControl>().Count(c => c.name.StartsWith("Set ")), "Funky, every boss and his true style");
            UiControl goat = Control("Set Metal Goat"), rat = Control("Set Punk Rat");
            goat.OnSelect(null);
            CollectionAssert.AreEqual(MoveIds.Starting, Combo(), "looking changes nothing");
            Call(goat, "Confirm");
            CollectionAssert.AreEqual(MoveIds.MetalGoat, Combo());
            Assert.AreEqual(MoveTechIds.Dodge, data.EquippedTech);
            Call(rat, "Confirm");
            CollectionAssert.AreEqual(MoveIds.MetalGoat, Combo(), "nobody learned those yet");
        }

        [Test]
        public void SetsCanOnlyBeLookedAtDuringAFight()
        {
            host.AddComponent<LoadoutScreen>().Show(true);
            foreach (UiControl set in host.GetComponentsInChildren<UiControl>().Where(c => c.name == "Set Metal Goat")) Call(set, "Confirm");
            CollectionAssert.AreEqual(MoveIds.Starting, Combo());
        }

        [Test]
        public void TheGlossaryOpensAtItsFirstTermAndShowsItsText()
        {
            var screen = host.AddComponent<GlossaryScreen>();
            screen.Open();
            Assert.AreSame(Glossary.All[0], screen.Current);
            Assert.IsTrue(Words().Contains(screen.Current.Text), screen.Current.Name);
        }

        [Test]
        public void EveryPictureExists()
        {
            UiTheme.EnsureLoaded();
            foreach (string s in new[] { "set_idle", "set_glow", "panel_card", "arcade_frame", "arcade_pick", "arcade_start", "arcade_start_on", "spark" }) Assert.IsTrue(UiTheme.Has(s), s);
            foreach (char c in "0123456789+-") Assert.IsTrue(UiTheme.Has(NumberText.Sprite(c)), c.ToString());
        }

        [Test]
        public void NumbersSayWhatWasLostAndWon()
        {
            DamageNumbers numbers = Numbers();
            GameEvents.DamageShown?.Invoke(host, 17.6f, Vector2.zero, DamageKind.Dealt);
            GameEvents.DamageShown?.Invoke(host, 24f, Vector2.zero, DamageKind.Taken);
            GameEvents.DamageShown?.Invoke(host, 75f, Vector2.zero, DamageKind.Healed);
            GameEvents.DamageShown?.Invoke(host, 0f, Vector2.zero, DamageKind.Blocked);
            CollectionAssert.AreEquivalent(new[] { NumberText.Write(18, DamageKind.Dealt), NumberText.Write(24, DamageKind.Taken), NumberText.Write(75, DamageKind.Healed), "Blocked" }, numbers.Showing);
        }

        [Test]
        public void SmallAmountsAddUpUntilTheyCount()
        {
            DamageNumbers numbers = Numbers();
            for (int i = 0; i < 4; i++) GameEvents.DamageShown?.Invoke(host, .1f, Vector2.zero, DamageKind.Healed);
            Assert.IsEmpty(numbers.Showing);
            GameEvents.DamageShown?.Invoke(host, .3f, Vector2.zero, DamageKind.Healed);
            Assert.AreEqual(1, numbers.Showing.Count);
        }

        [Test]
        public void NumbersCanBeSwitchedOff()
        {
            DamageNumbers numbers = Numbers();
            data.DamageNumbers = false;
            GameEvents.DamageShown?.Invoke(host, 20f, Vector2.zero, DamageKind.Dealt);
            Assert.IsEmpty(numbers.Showing);
        }
    }
}

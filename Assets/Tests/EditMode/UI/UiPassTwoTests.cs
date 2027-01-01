using System.Collections.Generic;
using System.IO;
using System.Linq;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FunkyMonkey.Tests
{
    public class ControlsGuideTests
    {
        private static IEnumerable<ControlPiece> Pieces()
        {
            foreach (ControlRow row in ControlsGuide.Rows)
                foreach (ControlPiece p in row.Keyboard.Concat(row.Gamepad)) if (p.Word == null && p.Key != "Tab" && p.Key != "View") yield return p;   // menu buttons, LoadoutKeyTests presses them
            foreach (InputKind kind in new[] { InputKind.KeyboardMouse, InputKind.Xbox })
                foreach (PromptAction a in new[] { PromptAction.Heal, PromptAction.Dash, PromptAction.Interact, PromptAction.Pause }) yield return ControlsGuide.Hint(a, kind);
        }

        private static void AssertBound(InputActionAsset asset, string source)
        {
            foreach (ControlPiece piece in Pieces())
            {
                string label = source + ": " + (piece.Key ?? piece.Xbox);
                Assert.IsNotNull(piece.Action, label + " names no action");
                Assert.IsNotEmpty(piece.Paths, label + " names no binding");
                InputAction action = asset.FindAction("Player/" + piece.Action);
                Assert.IsNotNull(action, label + ": no action " + piece.Action);
                foreach (string path in piece.Paths)
                    Assert.IsTrue(action.bindings.Any(b => b.effectivePath == path), label + ": " + path + " is not bound to " + piece.Action);
            }
        }

        [Test]
        public void EveryShownKeyIsBoundInTheInputAsset()
        {
            InputActionAsset asset = InputActionAsset.FromJson(File.ReadAllText(Path.Combine(Application.dataPath, "InputSystem_Actions.inputactions")));
            try { AssertBound(asset, "inputactions"); }
            finally { Object.DestroyImmediate(asset); }
        }

        [Test]
        public void EveryShownKeyIsBoundInTheGameplayControls()
        {
            var controls = new PlayerControls();
            try { AssertBound(controls.asset, "PlayerControls"); }
            finally { Object.DestroyImmediate(controls.asset); }
        }

        [Test]
        public void EveryPadGlyphHasArt()
        {
            foreach (ControlPiece p in Pieces().Where(p => p.Key == null))
            {
                Assert.IsTrue(UiTheme.Has(p.Xbox), p.Xbox);
                Assert.IsTrue(UiTheme.Has(p.PlayStation), p.PlayStation);
            }
        }
    }

    public class LoadoutListTests
    {
        private UiPreviewData data;
        private LoadoutList list;

        [SetUp] public void SetUp() { data = new UiPreviewData(true); list = new LoadoutList(data); }

        [Test]
        public void LockedEntriesFollowOwnedOnes([Values(0, LoadoutList.TechSlot)] int slot)
        {
            list.Fill(slot);
            int owned = slot == LoadoutList.TechSlot ? data.OwnedTechs.Count : data.OwnedMoves.Count;
            int locked = slot == LoadoutList.TechSlot ? data.LockedTechs.Count : data.LockedMoves((ComboSlot)slot).Count;
            Assert.AreEqual(owned + locked, list.Count);
            for (int i = 0; i < list.Count; i++) Assert.AreEqual(i >= owned, list[i].Locked != null, "entry " + i);
        }

        [Test]
        public void LockedEntriesCannotBeEquipped([Values(0, 4, LoadoutList.TechSlot)] int slot)
        {
            list.Fill(slot);
            string before = list.EquippedId(slot);
            for (int i = 0; i < list.Count; i++) if (list[i].Locked != null) Assert.IsFalse(list.TryEquip(i));
            Assert.AreEqual(before, list.EquippedId(slot));
        }

        [Test]
        public void OutOfRangeIsRefused()
        {
            list.Fill(0);
            Assert.IsFalse(list.TryEquip(-1));
            Assert.IsFalse(list.TryEquip(list.Count));
        }

        [Test]
        public void WindowReachesAllThirteenEntriesAndStops()
        {
            var window = new ListWindow(6);
            window.Reset(13);
            var seen = new HashSet<int>();
            do for (int row = 0; row < 6; row++) seen.Add(window.At(row)); while (window.Scroll(1));
            CollectionAssert.AreEquivalent(Enumerable.Range(0, 13), seen);
            Assert.AreEqual(7, window.Offset);
            Assert.AreEqual(0, window.Reveal(0));
            Assert.AreEqual(5, window.Reveal(12));
        }

        [Test]
        public void ShortListHasNoScrollAndEmptyRows()
        {
            var window = new ListWindow(6);
            window.Reset(2);
            Assert.IsFalse(window.Scroll(1));
            Assert.AreEqual(1, window.At(1));
            Assert.AreEqual(-1, window.At(2));
        }
    }

    public class PatchNotesTests
    {
        [Test]
        public void ReadsVersionsSectionsAndBullets()
        {
            List<PatchVersion> v = PatchNotesParser.Parse("# 0.2 | Second | 2 May 2026\r\n> Summary here\r\n\r\n## Fights\r\n- One\r\n- Two\r\n## Menus\r\n- Three\r\n\r\n# 0.1 | First | 1 May 2026\r\n## All\r\n- Four\r\n");
            Assert.AreEqual(2, v.Count);
            Assert.AreEqual("0.2", v[0].Number);
            Assert.AreEqual("Second", v[0].Title);
            Assert.AreEqual("2 May 2026", v[0].Date);
            Assert.AreEqual("Summary here", v[0].Summary);
            CollectionAssert.AreEqual(new[] { "Fights", "Menus" }, v[0].Sections.Select(s => s.Title));
            CollectionAssert.AreEqual(new[] { "One", "Two" }, v[0].Sections[0].Bullets);
            Assert.AreEqual("", v[1].Summary);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("\n \r\n")]
        [TestCase("just some words\n- a stray bullet\n## A stray section\n> stray")]
        [TestCase("#\n- bullet under a nameless version")]
        public void NothingUsableGivesNoVersions(string text) => Assert.IsEmpty(PatchNotesParser.Parse(text));

        [Test]
        public void SurvivesMissingParts()
        {
            List<PatchVersion> v = PatchNotesParser.Parse("\uFEFF# 0.3\n- bullet before any section\n##\n-\nwords\n# | no number\n- lost");
            Assert.AreEqual(1, v.Count);
            Assert.AreEqual("", v[0].Title);
            Assert.AreEqual("bullet before any section", v[0].Sections.Single().Bullets.Single());
        }

        [Test]
        public void ShippedFileParses()
        {
            var file = Resources.Load<TextAsset>("PatchNotes");
            Assert.IsNotNull(file);
            List<PatchVersion> v = PatchNotesParser.Parse(file.text);
            Assert.GreaterOrEqual(v.Count, 1);
            Assert.IsTrue(v.All(x => x.Title.Length > 0 && x.Sections.Any(s => s.Bullets.Count > 0)));
        }
    }

    public class MoveCalloutTests
    {
        [TestCase(-50f, 200f)]
        [TestCase(900f, 200f)]
        [TestCase(320f, 0f)]
        [TestCase(320f, 500f)]
        public void StaysBetweenTheHealthBarsAndTheFloor(float x, float y)
        {
            Vector2 size = new Vector2(240f, 70f), at = MoveCallout.Clamp(new Vector2(x, y), size, new Vector2(640f, 360f));
            Assert.GreaterOrEqual(at.x - size.x / 2f, 0f);
            Assert.LessOrEqual(at.x + size.x / 2f, 640f);
            Assert.GreaterOrEqual(at.y, UiLayout.Callout.BottomMargin);
            Assert.LessOrEqual(at.y + size.y, 360f - UiLayout.Callout.TopMargin);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FunkyMonkey.Tests
{
    /// <summary>The rules of the tape that need no scene: its words, its buttons, what it lends, and that nothing of it is ever saved.</summary>
    public class TutorialRulesTests
    {
        private TutorialTrack[] tape;
        private static readonly InputKind[] Kinds = (InputKind[])Enum.GetValues(typeof(InputKind));

        [SetUp]
        public void SetUp()
        {
            var room = new GameObject("Tape").AddComponent<TutorialDirector>();   // edit mode: no Awake
            tape = TutorialTape.Record();
            foreach (TutorialTrack t in tape) t.Attach(room);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (TutorialDirector d in UnityEngine.Object.FindObjectsByType<TutorialDirector>(FindObjectsSortMode.None)) UnityEngine.Object.DestroyImmediate(d.gameObject);
        }

        [Test]
        public void TwelveTracksWithNamesOfTheirOwn()
        {
            Assert.AreEqual(12, tape.Length);
            Assert.AreEqual(12, tape.Select(t => t.Name).Distinct().Count());
            Assert.AreEqual("A1", TutorialTape.Label(0));
            Assert.AreEqual("A5", TutorialTape.Label(4));
            Assert.AreEqual("B1", TutorialTape.Label(5));
            Assert.AreEqual("B7", TutorialTape.Label(11));
        }

        [Test]
        public void FunkyIsBriefAndEveryStepHasHelp()
        {
            foreach (TutorialTrack t in tape)
            {
                Assert.That(t.Intro.Length, Is.InRange(1, 2), t.Name);
                Assert.IsNotEmpty(t.Steps, t.Name);
                foreach (TutorialStep s in t.Steps)
                    if (!(t is Showtime && s == t.Steps.Last())) Assert.IsNotEmpty(s.Hint, t.Name + ": " + s.Goal);
            }
        }

        private IEnumerable<string> Lines()
        {
            foreach (TutorialTrack t in tape)
                foreach (TutorialStep s in t.Steps) { yield return s.Goal; yield return s.Note; yield return s.Hint; }
            for (int act = 1; act <= 3; act++) { yield return Showtime.Goal(act); yield return Showtime.Note(act); }
        }

        [Test]
        public void EveryLineFitsWithTheButtonsOfEveryDevice()
        {
            int most = UiLayout.Tutorial.Goal.W - UiLayout.Tutorial.Chip.W - 44;
            var tooLong = new List<string>();
            foreach (InputKind kind in Kinds)
                foreach (string line in Lines())
                {
                    int width = TutorialText.Width(line, kind);
                    if (width > most) tooLong.Add($"{kind} {width}/{most}: {line}");
                }
            foreach (TutorialTrack t in tape)
                foreach (InputKind kind in Kinds)
                    foreach (TutorialStep s in t.Steps)
                        if (s.Need > 1 && TutorialText.Width(s.Goal, kind) + s.Need * UiLayout.Tutorial.TickStep + 10 > most) tooLong.Add($"{kind} with ticks: {s.Goal}");
            Assert.IsEmpty(tooLong, string.Join("\n", tooLong));
        }

        [Test]
        public void EveryButtonShownIsReallyInTheInputAsset()
        {
            string path = AssetDatabase.FindAssets("t:InputActionAsset", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).First(p => AssetDatabase.LoadAssetAtPath<InputActionAsset>(p).FindActionMap("Player") != null);
            InputActionMap map = AssetDatabase.LoadAssetAtPath<InputActionAsset>(path).FindActionMap("Player");
            var shown = new HashSet<PromptAction>();
            foreach (string line in Lines())
                foreach (TutorialText.Piece p in TutorialText.Parse(line)) if (p.IsButton) shown.Add(p.Action);
            Assert.That(shown.Count, Is.GreaterThanOrEqualTo(8));
            foreach (PromptAction action in shown)
                foreach (InputKind kind in Kinds)
                {
                    ControlPiece piece = ControlsGuide.Hint(action, kind);
                    Assert.IsTrue(piece.Key != null || UiTheme.Has(piece.Sprite(kind)), action + " " + kind);
                    if (piece.Action == null || action == PromptAction.Dice) continue;   // the dice are a button of the loadout screen itself
                    InputAction real = map.FindAction(piece.Action);
                    Assert.IsNotNull(real, action + " " + kind);
                    foreach (string binding in piece.Paths) Assert.IsTrue(real.bindings.Any(b => b.effectivePath == binding), $"{action} on {kind} promises {binding}");
                }
        }

        [Test]
        public void TheCombosItLendsFitTheirParts()
        {
            var library = AssetDatabase.LoadAssetAtPath<MoveLibrary>("Assets/Data/Moves/MoveLibrary.asset");
            foreach (string[] set in new[] { TurnItUp.VolumeSet, TurnItUp.TempoSet, TurnItUp.DiscordSet })
                for (int i = 0; i < set.Length; i++)
                    Assert.IsTrue(library.Find(set[i]).IsEligible((ComboSlot)i), set[i]);
        }

        [Test]
        public void TheTutorialNamesTheTechniquesAsTheGameDoes()
        {
            GameProgress.BeginSandbox(new ProgressData { completedLevels = { BossIds.SynthHawk, BossIds.MetalGoat, BossIds.BassPeacock } });
            try
            {
                var steps = tape.OfType<BorrowedSteps>().Single().Steps;
                string[] ids = { MoveTechIds.PhaseShift, MoveTechIds.IronGuard, MoveTechIds.BassLeap };
                IReadOnlyList<MoveView> techs = new GameServices().OwnedTechs;
                for (int i = 0; i < ids.Length; i++) StringAssert.StartsWith(techs.Single(t => t.Id == ids[i]).Name + ":", steps[i].Goal);
            }
            finally { GameProgress.EndSandbox(); }
        }

        // ---------------------------------------------------------------- the save

        [Test]
        public void NothingDoneWithLentThingsIsEverWritten()
        {
            string file = Path.Combine(Application.temporaryCachePath, "tutorial_rules.json");
            string[] all = { file, file + ".bak", file + ".tmp" };
            foreach (string f in all) File.Delete(f);
            try
            {
                GameProgress.UseStore(new ProgressStore(file, file + ".none"));
                GameProgress.NewGame();
                GameProgress.RecordVictory(BossIds.PunkRat);
                var before = all.Select(f => File.Exists(f) ? File.ReadAllBytes(f) : null).ToArray();
                string[] combo = GameProgress.Loadout.ToArray();

                GameProgress.BeginSandbox(new ProgressData());
                Assert.IsTrue(GameProgress.IsSandbox);
                Assert.IsFalse(GameProgress.IsCleared(BossIds.PunkRat), "his real victories are not in there");
                foreach (string boss in BossIds.Standard) GameProgress.RecordVictory(boss);
                GameProgress.SetLoadout(TurnItUp.TempoSet);
                GameProgress.SetMoveTech(MoveTechIds.PhaseShift);
                GameProgress.SaveLoadout(0);
                Assert.IsTrue(GameProgress.HasSave, "the real save is still seen");
                for (int i = 0; i < all.Length; i++) CollectionAssert.AreEqual(before[i], File.Exists(all[i]) ? File.ReadAllBytes(all[i]) : null);

                GameProgress.EndSandbox();
                Assert.IsFalse(GameProgress.IsSandbox);
                CollectionAssert.AreEqual(combo, GameProgress.Loadout);
                Assert.IsTrue(GameProgress.IsCleared(BossIds.PunkRat));
                Assert.IsFalse(GameProgress.IsCleared(BossIds.MetalGoat));
                for (int i = 0; i < all.Length; i++) CollectionAssert.AreEqual(before[i], File.Exists(all[i]) ? File.ReadAllBytes(all[i]) : null);
            }
            finally
            {
                GameProgress.UseStore(null);
                foreach (string f in all) File.Delete(f);
            }
        }
    }
}

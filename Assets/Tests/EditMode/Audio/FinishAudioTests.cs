using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    public class FinishAudioTests
    {
        private static HashSet<string> RenderedIds() => new HashSet<string>(
            Directory.GetFiles(Path.Combine(Application.dataPath, "Audio/Sfx"), "sfx.finish.*.wav").Select(f => Regex.Replace(Path.GetFileNameWithoutExtension(f), @"_\d+$", "")));

        private static readonly DuelGrade[] Grades = { DuelGrade.C, DuelGrade.B, DuelGrade.A, DuelGrade.S };

        [Test]
        public void EveryMomentOfEveryShowIsHeardAndNoSoundIsLeftOver()
        {
            HashSet<string> ids = RenderedIds();
            var used = new HashSet<string> { AudioRoutes.FinishRain, AudioRoutes.Finish(FinishCue.Defeat, DuelGrade.None, 0) };
            foreach (DuelGrade grade in Grades)
            {
                foreach (FinishBeat b in FinishPlan.For(VictoryScreen.LevelOf(grade), true, true).Beats)
                    if (b.Cue != FinishCue.Ready && b.Cue != FinishCue.Rain) used.Add(AudioRoutes.Finish(b.Cue, grade, b.Index));
                used.Add(AudioRoutes.Finish(FinishCue.Skipped, grade, 0));
            }
            Assert.That(ids, Is.EquivalentTo(used));
        }

        [Test]
        public void EveryGradeHasItsOwnBlowAndItsOwnWayOut()
        {
            Assert.AreEqual(4, Grades.Select(g => AudioRoutes.Finish(FinishCue.Grade, g, 0)).Distinct().Count());
            Assert.AreEqual(4, Grades.Select(g => AudioRoutes.Finish(FinishCue.Skipped, g, 0)).Distinct().Count());
            Assert.AreEqual(AudioRoutes.Finish(FinishCue.Grade, DuelGrade.C, 0), AudioRoutes.Finish(FinishCue.Grade, DuelGrade.None, 0), "a win without a grade");
        }

        [Test]
        public void EveryLampIsAStepHigher()
        {
            int lamps = FinishPlan.For(FinishLevel.S).Count(FinishCue.Lamp);
            Assert.AreEqual(lamps, Enumerable.Range(0, lamps).Select(i => AudioRoutes.Finish(FinishCue.Lamp, DuelGrade.S, i)).Distinct().Count());
        }

        [Test]
        public void TheLibraryKeepsThemInTuneAndLetsOnlyTheGoldLeafLoop()
        {
            var library = Resources.Load<AudioLibrary>("AudioLibrary");
            foreach (string id in RenderedIds())
            {
                Assert.IsTrue(library.TryGet(id, out AudioEntry e), id);
                Assert.AreEqual(0f, e.pitchVariation, id);
                Assert.AreEqual(id == AudioRoutes.FinishRain, e.loop, id);
            }
        }

        /// <summary>The router subscribes once. Game code that assigns a signal with = would silence it for the rest of the session.</summary>
        [Test]
        public void NoGameCodeTakesASignalFromTheOthers()
        {
            var taken = Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories)
                .SelectMany(f => File.ReadLines(f).Where(l => Regex.IsMatch(l, @"\b(UiSignals|GameEvents)\.(\w+\s*=[^=>]|Reset\w+\()")).Select(l => Path.GetFileName(f) + ": " + l.Trim()));
            Assert.IsEmpty(taken);
        }
    }
}

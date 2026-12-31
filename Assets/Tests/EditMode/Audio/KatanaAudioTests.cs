using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    public class KatanaAudioTests
    {
        private static HashSet<string> Rendered() => new HashSet<string>(
            Directory.GetFiles(Path.Combine(Application.dataPath, "Audio/Sfx"), "sfx.katana.*.wav").Select(f => Regex.Replace(Path.GetFileNameWithoutExtension(f), @"_\d+$", "")));

        [Test]
        public void EveryKatanaHumsAndIsDrawnInItsOwnVoiceAndNoSoundIsLeftOver()
        {
            var used = new List<string> { AudioRoutes.KatanaTurnForward, AudioRoutes.KatanaTurnBack, AudioRoutes.KatanaSettled, AudioRoutes.KatanaRefused, AudioRoutes.KatanasArrive, AudioRoutes.SwordDrawn, AudioRoutes.SwordSheathed };
            foreach (Katana k in Katanas.All) { used.Add(AudioRoutes.KatanaHum(k.Art)); used.Add(AudioRoutes.KatanaDraw(k.Art)); }
            Assert.That(Rendered(), Is.EquivalentTo(used));
        }

        [Test]
        public void TheLibraryKeepsThemInTuneAndTheTurnsVary()
        {
            var library = Resources.Load<AudioLibrary>("AudioLibrary");
            foreach (string id in Rendered())
            {
                Assert.IsTrue(library.TryGet(id, out AudioEntry e), id);
                Assert.AreEqual(0f, e.pitchVariation, id);
                Assert.IsFalse(e.loop, id);
                if (id.StartsWith("sfx.katana.turn")) { Assert.AreEqual(4, e.clips.Length, id); Assert.LessOrEqual(e.maxSimultaneous, 2, id); }
            }
        }

        [Test]
        public void AQuickHandSoundsHigherAndSofterButWithinReason()
        {
            Assert.AreEqual(1f, WheelTouch.Pitch(0, 1));
            Assert.AreEqual(1f, WheelTouch.Gain(0));
            Assert.AreEqual(WheelTouch.Pitch(0, 3), WheelTouch.Pitch(0, -3));
            for (int row = 1; row < 30; row++)
            {
                Assert.GreaterOrEqual(WheelTouch.Pitch(row, 1), WheelTouch.Pitch(row - 1, 1));
                Assert.LessOrEqual(WheelTouch.Gain(row), WheelTouch.Gain(row - 1));
                Assert.That(WheelTouch.Pitch(row, 5), Is.InRange(1f, 1.3f));
                Assert.That(WheelTouch.Gain(row), Is.InRange(0.55f, 1f));
            }
        }
    }
}

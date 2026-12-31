using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace FunkyMonkey.Tests
{
    /// <summary>Remix Attacks in the arena, as they sound.</summary>
    public class ShowAudioTests
    {
        private static HashSet<string> Rendered() => new HashSet<string>(
            Directory.GetFiles(Path.Combine(Application.dataPath, "Audio/Sfx"), "sfx.show.*.wav").Select(Path.GetFileNameWithoutExtension));

        private static IEnumerable<ShowCue> Sounds(RemixShow show) => show.Cues.Where(c => c.Kind == ShowCueKind.Sound).OrderBy(c => c.At);

        [Test]
        public void TheSoundsWereWrittenForTheseTimes()
        {
            Assert.AreEqual(RemixShows.All.Count(), ShowScore.All.Length);
            foreach (ShowScore score in ShowScore.All)
            {
                RemixShow show = RemixShows.All.First(s => RemixAttacks.Find(s.Id).Voice == score.Voice);
                Assert.AreEqual(RemixAttacks.Find(show.Id).Name, score.Title);
                Assert.AreEqual(score.Strike, show.Strike, 0.001, score.Title);
                Assert.AreEqual(score.Length, show.Length, 0.001, score.Title);
                Assert.AreEqual(score.ShortFrom, show.ShortFrom, 0.001, score.Title);
                ShowCue[] cues = Sounds(show).ToArray();
                CollectionAssert.AreEqual(score.Cues.Select(c => c.Name), cues.Select(c => c.Name), score.Title);
                for (int i = 0; i < cues.Length; i++) Assert.AreEqual(score.Cues[i].At, cues[i].At, 0.011, cues[i].Name);
            }
        }

        [Test]
        public void EveryMomentIsHeardAndNoSoundIsLeftOver()
        {
            HashSet<string> ids = Rendered();
            var used = new HashSet<string>();
            foreach (RemixShow show in RemixShows.All)
            {
                int pass = 0;
                foreach (ShowCue c in Sounds(show))
                {
                    if (c.Name == "hawk.pass") pass++;
                    used.Add(AudioRoutes.Show(c.Name, pass));
                    if (c.At >= show.ShortFrom && ids.Contains(AudioRoutes.ShowHurried(c.Name, pass))) used.Add(AudioRoutes.ShowHurried(c.Name, pass));
                }
                used.Add(AudioRoutes.ShowStruck(show.Id));
            }
            Assert.That(ids, NUnit.Framework.Is.EquivalentTo(used));
            Assert.AreEqual(10, RemixShows.All.Select(s => AudioRoutes.ShowStruck(s.Id)).Distinct().Count(), "ten finishers");
        }

        [Test]
        public void TheLibraryKeepsThemInTuneAndTheFinishersLoudest()
        {
            var library = Resources.Load<AudioLibrary>("AudioLibrary");
            foreach (string id in Rendered())
            {
                Assert.IsTrue(library.TryGet(id, out AudioEntry e), id);
                Assert.AreEqual(0f, e.pitchVariation, id);
                Assert.IsFalse(e.loop, id);
                Assert.AreEqual(0f, e.minInterval, id);
                Assert.AreEqual(id.EndsWith(".struck") ? 1f : 0.9f, e.volume, 0.001f, id);
            }
        }

        // ---------------------------------------------------------------- the safety ceiling

        private static float[] Tone(float level, int frames, int channels)
        {
            var x = new float[frames * channels];
            var r = new System.Random(5);
            for (int i = 0; i < x.Length; i++) x[i] = level * (0.6f * Mathf.Sin(i * 0.013f) + 0.4f * (float)(r.NextDouble() * 2 - 1));
            return x;
        }

        [Test]
        public void WhatStaysBelowTheCeilingPassesBitForBit([NUnit.Framework.Values(1, 2, 6)] int channels)
        {
            float[] x = Tone(0.89f, 20000, channels), y = (float[])x.Clone();
            new SafetyCeiling(48000).Process(y, channels);
            int late = SafetyCeiling.Delay * channels;
            for (int i = late; i < x.Length; i++) if (x[i - late] != y[i]) Assert.Fail("sample " + i);
        }

        [Test]
        public void NothingLeavesAboveItAndAfterwardsItIsTransparentAgain()
        {
            var ceiling = new SafetyCeiling(48000);
            float[] loud = Tone(3f, 48000, 2), quiet = Tone(0.5f, 96000, 2), sent = (float[])quiet.Clone();
            ceiling.Process(loud, 2);
            Assert.LessOrEqual(loud.Max(v => Mathf.Abs(v)), SafetyCeiling.Ceiling * 1.0001f);
            Assert.Less(ceiling.TakeLowest(), 0.5f);
            ceiling.Process(sent, 2);
            int late = SafetyCeiling.Delay * 2;
            for (int i = sent.Length / 2; i < sent.Length; i++) if (quiet[i - late] != sent[i]) Assert.Fail("a second later it still does something");
        }

        [Test]
        public void TheAudioThreadNeverAllocates()
        {
            var ceiling = new SafetyCeiling(48000);
            float[] block = Tone(2f, 1024, 2);
            ceiling.Process(block, 2);
            Assert.That(() => ceiling.Process(block, 2), Is.Not.AllocatingGCMemory());
        }
    }
}

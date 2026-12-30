using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>The riff at the gate. That it is still the same five notes for every boss is checked where it is made: SoundForge selftest, "gate riff".</summary>
    public class GateStingTests
    {
        private static AudioLibrary Library() => Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);

        [Test]
        public void EveryBossHasAGateRiffOfTheirOwn()
        {
            AudioLibrary library = Library();
            Assert.IsNotNull(library);
            Assert.IsTrue(library.TryGet(AudioRoutes.GateSting, out AudioEntry plain));
            var heard = new HashSet<AudioClip>(plain.clips);
            foreach (string boss in BossIds.Standard.Append(BossIds.MainstreamMantis))
            {
                string id = AudioRoutes.Gate(boss);
                Assert.AreEqual("sting.gate." + AudioRoutes.BossVoice(boss), id);
                Assert.IsTrue(library.TryGet(id, out AudioEntry e), id);
                Assert.AreEqual(1, e.clips.Length, id);
                Assert.IsNotNull(e.clips[0], id);
                Assert.IsTrue(heard.Add(e.clips[0]), id + " shares its clip");
                Assert.AreEqual(plain.clips[0].length, e.clips[0].length, 0.1f, id);
                Assert.AreEqual(plain.volume, e.volume, 1e-4f, id);
                Assert.AreEqual(AudioBus.Music, e.bus, id);
                Assert.AreEqual(0f, e.pitchVariation, id);
                Assert.IsFalse(e.loop, id);
            }
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("Nobody")]
        public void ABossWithoutAVersionGetsThePlainRiff(string boss) => Assert.AreEqual(AudioRoutes.GateSting, AudioRoutes.Gate(boss));

        /// <summary>SoundForge puts the third note on the moment the door stands open (Songs.DoorOpen = 1.4 s less the 0.15 s delay). If this fails, render the riffs again for the new door.</summary>
        [Test]
        public void TheDoorStillTakesAsLongAsTheRiffExpects()
        {
            var go = new GameObject("gate");
            try { Assert.AreEqual(1.4f, go.AddComponent<BossGate>().openSeconds, 1e-4f); }
            finally { Object.DestroyImmediate(go); }
        }
    }
}

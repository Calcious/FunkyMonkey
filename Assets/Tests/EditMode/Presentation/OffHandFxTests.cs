using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Reads the lists the forges write, so a missing or misshapen picture is found before anybody plays.</summary>
    public class OffHandFxTests
    {
        [Serializable] private class Sheet { public List<Picture> effects = new List<Picture>(); }
        [Serializable] private class Picture { public string name, file; public int frames, frameWidth, frameHeight, pivotX, pivotY; public float fps; public bool loop; }
        [Serializable] private class Clips { public int frameWidth, frameHeight; public List<Clip> clips = new List<Clip>(); }
        [Serializable] private class Clip { public string name, file; public int frames; public float fps; public bool loop; }

        private const string VfxFolder = "Assets/Art/VFX/", Characters = "Assets/Art/Characters";

        private static Picture Find(string name) => JsonUtility.FromJson<Sheet>(File.ReadAllText(VfxFolder + "vfx.json")).effects.Find(e => e.name == name);

        [Test]
        public void EveryOffHandHasAPictureThatFliesInALoop()
        {
            foreach (OffHand hand in OffHands.All)
            {
                Picture p = Find("hand_" + hand.Art);
                Assert.IsNotNull(p, hand.Id);
                Assert.IsTrue(p.loop, hand.Id);
                Assert.IsTrue(File.Exists(VfxFolder + p.file), hand.Id);
                Assert.AreEqual(p.frameWidth * 0.5f, p.pivotX, hand.Id == OffHands.GoldRecord ? 2.5f : 1.5f, hand.Id);   // the record pulls a short trail behind it
            }
        }

        [Test]
        public void EveryEffectAskedForExists()
        {
            var names = new List<string> { Vfx.HandFlash, Vfx.HandHit, Vfx.WallDust, Vfx.WallKick, Vfx.IronHide, Vfx.SmokeOut };
            foreach (OffHand hand in OffHands.All) { names.Add(OffHandFx.Burst(hand.Id)); names.Add(OffHandFx.Bounce(hand.Id)); }
            for (int level = 1; level <= OffHandFx.FireLevels; level++) names.Add(OffHandFx.Fire(level));
            foreach (string name in names)
            {
                Picture p = Find(name);
                Assert.IsNotNull(p, name);
                Assert.IsFalse(p.loop, name);
            }
        }

        [Test]
        public void BlastAndPulseAreAsWideAsTheyHit()
        {
            Assert.AreEqual(OffHands.Find(OffHands.MirrorBall).Size, Find(Vfx.MirrorPulse).frameWidth / PixelMath.PixelsPerUnit, 0.3f);
            Assert.GreaterOrEqual(Find(Vfx.CherryBlast).frameWidth / PixelMath.PixelsPerUnit, OffHands.Find(OffHands.CherryBomb).Size);
        }

        [Test]
        public void FireGrowsWithTheBossAndStopsAtTheTop()
        {
            Assert.IsNull(OffHandFx.Fire(0));
            Assert.Less(Find(OffHandFx.Fire(1)).frameHeight, Find(OffHandFx.Fire(2)).frameHeight);
            Assert.Less(Find(OffHandFx.Fire(2)).frameHeight, Find(OffHandFx.Fire(3)).frameHeight);
            Assert.AreEqual(OffHandFx.Fire(3), OffHandFx.Fire(9));
        }

        /// <summary>An unknown attack gets a red mark in front of the boss, where nothing will happen.</summary>
        [Test]
        public void LearnedAttacksDrawNoFalseMark()
        {
            var made = new GameObject("Telegraphs");
            var table = made.AddComponent<TelegraphFx>().table;
            foreach (string id in new[] { MetalGoatBoss.WallOfDeath, SynthHawkBoss.Hologram, KurtCrowbainBoss.Static, BassPeacockBoss.PlumeHalo, McBambooBoss.DoubleTime, PunkRatBoss.SmokeOut })
            {
                TelegraphEntry entry = table.Find(e => e.attackId == id);
                Assert.IsNotNull(entry, id);
                Assert.AreEqual(TelegraphShape.Glint, entry.shape, id);
            }
            UnityEngine.Object.DestroyImmediate(made);
        }

        [Test]
        public void UnknownOffHandShowsNothing()
        {
            Assert.IsNull(OffHandFx.Burst("hand.nope"));
            Assert.IsNull(OffHandFx.Bounce(null));
            Assert.AreEqual(0f, OffHandFx.HitShake(OffHands.Kunai));
        }

        [Test]
        public void EveryOutfitCanHangSlideJumpAndThrow()
        {
            string[] looks = Directory.GetDirectories(Characters, "funky*");
            Assert.GreaterOrEqual(looks.Length, 8);
            foreach (string folder in looks)
            {
                string id = Path.GetFileName(folder);
                var set = JsonUtility.FromJson<Clips>(File.ReadAllText(folder + "/" + id + ".anims.json"));
                Check("wall_hang", true, 0f);
                Check("wall_slide", true, 0f);
                Check("wall_jump", false, 0.3f);
                Check("throw", false, 0.2f);
                Check("throw_air", false, 0.2f);
                Check("wall_throw", false, 0.2f);

                void Check(string name, bool loop, float seconds)
                {
                    Clip c = set.clips.Find(x => x.name == name);
                    Assert.IsNotNull(c, id + " " + name);
                    Assert.AreEqual(loop, c.loop, id + " " + name);
                    if (seconds > 0f) Assert.AreEqual(seconds, c.frames / c.fps, 0.01f, id + " " + name);
                    Assert.IsTrue(File.Exists(folder + "/" + c.file), id + " " + name);
                }
            }
        }
    }
}

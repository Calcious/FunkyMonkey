using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>The table that says where Funky holds his sword has to fit the pictures of every outfit.</summary>
    public class KatanaFramesTests
    {
        private static IEnumerable<OutfitLibrary.Entry> Outfits => OutfitLibrary.Load().entries;

        [Test]
        public void EveryPictureOfEveryOutfitIsInTheTable()
        {
            KatanaFrames frames = KatanaFrames.Load();
            Assert.IsNotNull(frames);
            foreach (OutfitLibrary.Entry outfit in Outfits)
            {
                int swords = 0;
                foreach (SpriteClip clip in outfit.animations.clips)
                {
                    KatanaPose?[] poses = frames.Poses(clip.name);
                    Assert.IsNotNull(poses, outfit.id + " " + clip.name);
                    Assert.AreEqual(clip.frames.Length, poses.Length, outfit.id + " " + clip.name);
                    for (int i = 0; i < poses.Length; i++)
                    {
                        bool found = frames.TryFind(outfit.animations, clip.frames[i], out KatanaPose pose);
                        Assert.AreEqual(poses[i].HasValue, found, outfit.id + " " + clip.name + " " + i);
                        if (found) { swords++; Assert.That(pose.Blade, Is.InRange(0f, 1.2f)); }
                    }
                }
                Assert.Greater(swords, 1600, outfit.id);
            }
        }

        [Test]
        public void EveryOutfitCanLookUp()
        {
            foreach (OutfitLibrary.Entry outfit in Outfits)
            {
                SpriteClip clip = outfit.animations.Find("look_up");
                Assert.IsNotNull(clip, outfit.id);
                Assert.IsTrue(clip.loop && clip.frames.Length == 16 && clip.frames.All(f => f != null), outfit.id);
            }
        }

        [Test]
        public void EveryKatanaHasItsOwnLook()
        {
            KatanaFrames frames = KatanaFrames.Load();
            var wires = new HashSet<Color>();
            foreach (string id in new[] { KatanaIds.Funky, KatanaIds.Goat, KatanaIds.Hawk, KatanaIds.Crow, KatanaIds.Dub, KatanaIds.Rap, KatanaIds.Punk, KatanaIds.Owl, KatanaIds.Pop, KatanaIds.Mantis })
            {
                KatanaLook look = frames.Look(Katanas.Find(id).Art);
                Assert.AreEqual(Katanas.Find(id).Art, look.Art);
                Assert.IsNotNull(look.Sword, id);
                Assert.AreEqual(8, look.Motes.Count(m => m != null), id);
                Assert.IsTrue(wires.Add(look.Wire), id);
            }
        }

        [Test]
        public void UnknownKatanasLookLikeFunkys()
        {
            KatanaFrames frames = KatanaFrames.Load();
            Assert.AreEqual("funky", frames.Look("no such katana").Art);
            Assert.AreEqual("funky", frames.Look(null).Art);
        }
    }
}

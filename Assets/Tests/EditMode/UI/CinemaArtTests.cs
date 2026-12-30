using System.IO;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>The painted showcases and Remix Attack scenes: every picture is there, in the size the screens cut it into.</summary>
    public sealed class CinemaArtTests
    {
        private static readonly string[] Introduced = { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat, BossIds.EmoOwl, BossIds.ElectroPopFlamingo, BossIds.MainstreamMantis };

        [Test]
        public void EveryShowcaseHasItsPictures([ValueSource(nameof(Introduced))] string boss)
        {
            string folder = "Assets/Art/Intros/" + AudioRoutes.BossVoice(boss) + "/";
            Size(folder + "back.png", 640, 360);
            Size(folder + "front.png", 640, 360);
            Size(folder + "boss.png", 8 * 320, 320);
            Size(folder + "flash.png", 4 * 640, 360);
        }

        [Test]
        public void EveryRemixSceneHasItsPictures()
        {
            foreach (RemixAttack attack in RemixAttacks.All)
            {
                string folder = "Assets/Art/Remix/" + attack.Art + "/";
                Size(folder + "back.png", 640, 272);
                Size(folder + "front.png", 640, 272);
                Size(folder + "funky.png", 6 * 240, 240);
                Size(folder + "burst.png", 6 * 640, 272);
            }
        }

        [Test]
        public void ShowcaseFollowsTheTimetable()
        {
            Assert.AreEqual(0, BossShowcase.FrameAt(0f));
            Assert.AreEqual(2, BossShowcase.FrameAt(BossShowcase.BuildAt - .01f));
            Assert.AreEqual(3, BossShowcase.FrameAt(BossShowcase.BuildAt + .01f));
            Assert.AreEqual(5, BossShowcase.FrameAt(BossShowcase.PoseAt - .01f));
            Assert.AreEqual(6, BossShowcase.FrameAt(BossShowcase.PoseAt), "the pose comes on the beat");
        }

        private static void Size(string path, int width, int height)
        {
            Assert.IsTrue(File.Exists(path), path);
            var picture = new Texture2D(2, 2);
            picture.LoadImage(File.ReadAllBytes(path));
            Assert.AreEqual(new Vector2Int(width, height), new Vector2Int(picture.width, picture.height), path);
            Object.DestroyImmediate(picture);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

namespace FunkyMonkey.Tests
{
    /// <summary>One outfit takes about 180 MB. The game may only load the one he wears.</summary>
    public class OutfitLoadingTests
    {
        private const string List = "Assets/Resources/OutfitLibrary.asset";
        private static string File(string id, string ending = "") => "Assets/Resources/" + OutfitLibrary.Folder + id + ending + ".asset";
        private static List<string> Pictures(string asset) => AssetDatabase.GetDependencies(asset, true).Where(p => p.EndsWith(".png")).ToList();

        [Test]
        public void TheListItselfLoadsNoPictures()
        {
            Assert.IsEmpty(Pictures(List));
            Assert.AreEqual(11, OutfitLibrary.Load().entries.Count);
        }

        [Test]
        public void EveryOutfitBringsOnlyItsOwnPictures()
        {
            foreach (OutfitLibrary.Entry outfit in OutfitLibrary.Load().entries)
            {
                List<string> pictures = Pictures(File(outfit.id));
                Assert.Greater(pictures.Count, 50, outfit.id);
                Assert.AreEqual(1, pictures.Select(System.IO.Path.GetDirectoryName).Distinct().Count(), outfit.id);
                Assert.AreEqual(1, Pictures(File(outfit.id, OutfitLibrary.MirrorEnding)).Count, outfit.id + " in the mirror");
                long bytes = pictures.Sum(p => Profiler.GetRuntimeMemorySizeLong(AssetDatabase.LoadAssetAtPath<Texture2D>(p)));
                TestContext.WriteLine($"{outfit.id}: {pictures.Count} pictures, {bytes / 1048576} MB");
            }
        }

        [Test]
        public void TheMirrorShowsWhatHeWouldWear()
        {
            OutfitLibrary outfits = OutfitLibrary.Load();
            foreach (OutfitLibrary.Entry outfit in outfits.entries)
            {
                SpriteAnimSet mirror = outfits.Mirror(outfit.id);
                Assert.IsNotNull(mirror, outfit.id);
                CollectionAssert.AreEqual(outfits.Find(outfit.id).Find("idle").frames, mirror.Find("idle").frames, outfit.id);
                Assert.IsTrue(KatanaFrames.Load().TryFind(mirror, mirror.Find("idle").frames[0], out _), outfit.id + " has a sword in the mirror");
            }
        }

        [Test]
        public void AnUnknownOutfitChangesNothing()
        {
            Assert.IsNull(OutfitLibrary.Load().Find("no such outfit"));
            Assert.IsNotNull(OutfitLibrary.Load().Find(OutfitIds.Classic));
        }
    }
}

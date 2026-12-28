using System.IO;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    public class TitleArtTests
    {
        private const string Folder = "Assets/Art/Title/Resources/Title/title_", KeyArt = "Assets/Sprites/UI/MainMenuBackground.png";

        private static Color32[] Read(string path, out int width, out int height)
        {
            Assert.IsTrue(File.Exists(path), path + " is missing. Run: dotnet run --project Tools/TitleForge -c Release");
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Assert.IsTrue(texture.LoadImage(File.ReadAllBytes(path)), path);
            width = texture.width; height = texture.height;
            Color32[] pixels = texture.GetPixels32();
            Object.DestroyImmediate(texture);
            return pixels;
        }

        [Test]
        public void EveryTextureLoadsTheWayTheGameLoadsIt()
        {
            foreach (string name in TitleMotion.Layers) Assert.IsNotNull(Resources.Load<Texture2D>(TitleBackdrop.ResourceFolder + name), name);
            foreach (string name in new[] { "neon", "glow", "beam", "haze", "lens", "bass", "fx" }) Assert.IsNotNull(Resources.Load<Texture2D>(TitleBackdrop.ResourceFolder + name), name);
        }

        [Test]
        public void LayersAtRestRebuildTheKeyArt()
        {
            Color32[] original = Read(KeyArt, out int w, out int h), stack = new Color32[w * h];
            foreach (string name in TitleMotion.Layers)
            {
                Color32[] layer = Read(Folder + name + ".png", out int lw, out int lh);
                Assert.AreEqual(w, lw, name); Assert.AreEqual(h, lh, name);
                for (int i = 0; i < stack.Length; i++) if (layer[i].a > 0) stack[i] = Color32.Lerp(stack[i], layer[i], layer[i].a / 255f);
            }
            int wrong = 0;
            for (int i = 0; i < stack.Length; i++)
                if (Mathf.Abs(stack[i].r - original[i].r) + Mathf.Abs(stack[i].g - original[i].g) + Mathf.Abs(stack[i].b - original[i].b) > 6) wrong++;
            Assert.Less(wrong / (float)stack.Length, .001f);
        }

        [Test]
        public void LayersNeverSlidePastTheSpareEdge()
        {
            float spare = TitleMotion.ReferenceWidth * (TitleMotion.Zoom - 1f) * .5f;
            for (int i = 0; i < TitleMotion.Layers.Length; i++)
                Assert.LessOrEqual(Mathf.Abs(TitleMotion.OffsetX(i, 1f)) * TitleMotion.Zoom, spare, TitleMotion.Layers[i]);
            for (float t = 0f; t < 300f; t += .25f)
                foreach (float look in new[] { -5f, 0f, 5f })
                {
                    Assert.LessOrEqual(Mathf.Abs(TitleMotion.Blend(TitleMotion.DriftX(t), look)), 1f);
                    Assert.LessOrEqual(Mathf.Abs(TitleMotion.Blend(TitleMotion.DriftY(t), look)), 1f);
                }
            Assert.LessOrEqual(Mathf.Abs(TitleMotion.OffsetY(0, 1f)) * TitleMotion.Zoom, TitleMotion.Lift, "top of the sky");
        }

        [Test]
        public void NeonNeverFlashesMoreThanThreeTimesASecond()
        {
            const int rate = 200;
            var dips = new System.Collections.Generic.Queue<float>();
            bool dark = false, any = false;
            for (int f = 0; f < rate * 120; f++)
            {
                float t = f / (float)rate, dim = 0f;
                for (int i = 0; i < TitleMotion.LetterCount; i++)
                {
                    dim = Mathf.Max(dim, TitleMotion.Dim(i, t, false));
                    if (TitleMotion.Dim(i, t, true) != 0f) Assert.Fail("Reduced flashing must stop the flicker.");
                }
                if (dim > .1f && !dark) { dips.Enqueue(t); any = true; }
                dark = dim > .1f;
                while (dips.Count > 0 && dips.Peek() < t - 1f) dips.Dequeue();
                if (dips.Count > 3) Assert.Fail("Too many flashes near " + t);
            }
            Assert.IsTrue(any, "the sign should flicker sometimes");
            Assert.Less(1f / TitleMotion.Beat, 3f, "beat pulse");
        }
    }
}

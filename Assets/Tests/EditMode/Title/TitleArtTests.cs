using System.IO;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    public class TitleArtTests
    {
        private const string Folder = "Assets/Art/Title/Resources/Title/title_";
        private const int Rate = 100, Seconds = 120;

        private static Vector2Int Size(string name)
        {
            string path = Folder + name + ".png";
            Assert.IsTrue(File.Exists(path), path + " is missing. Run: dotnet run --project Tools/TitleForge -c Release");
            byte[] head = File.ReadAllBytes(path); // width and height stand at fixed places in a PNG
            return new Vector2Int(head[18] << 8 | head[19], head[22] << 8 | head[23]);
        }

        [Test]
        public void EveryTextureLoadsTheWayTheGameLoadsIt()
        {
            foreach (string[] group in new[] { TitleMotion.Layers, TitleMotion.Glints, TitleBackdrop.Extras, new[] { "poster" } })
                foreach (string name in group) Assert.IsNotNull(Resources.Load<Texture2D>(TitleBackdrop.ResourceFolder + name), name);
        }

        [Test]
        public void TexturesAreAsLargeAsTheirPlaceOnThePoster()
        {
            for (int i = 0; i < TitleMotion.Layers.Length; i++)
                Assert.AreEqual(new Vector2Int((int)TitleMotion.Cut[i].W, (int)TitleMotion.Cut[i].H), Size(TitleMotion.Layers[i]), TitleMotion.Layers[i]);
            for (int i = 0; i < TitleMotion.Glints.Length; i++)
                Assert.AreEqual(new Vector2Int((int)TitleMotion.GlintBox[i].W, (int)TitleMotion.GlintBox[i].H), Size(TitleMotion.Glints[i]), TitleMotion.Glints[i]);
            Assert.AreEqual(new Vector2Int(1280, 720), Size("poster"));
        }

        [TestCase(640f, 360f)]
        [TestCase(640f, 400f)]
        public void TheSkyAlwaysCoversTheScreen(float width, float height)
        {
            TitleMotion.Box sky = TitleMotion.Cut[TitleMotion.Sky];
            foreach (float arrive in new[] { 0f, 1f })
                foreach (float amount in new[] { -1f, 1f })
                {
                    float fit = TitleMotion.Fit(width, height) * TitleMotion.Zoom(arrive), x = TitleMotion.OffsetX(TitleMotion.Sky, amount), y = TitleMotion.OffsetY(TitleMotion.Sky, amount, arrive);
                    Assert.LessOrEqual((sky.X + x - TitleMotion.Width * .5f) * fit, -width * .5f);
                    Assert.GreaterOrEqual((sky.X + sky.W + x - TitleMotion.Width * .5f) * fit, width * .5f);
                    Assert.LessOrEqual((sky.Y + y - TitleMotion.Height * .5f) * fit, -height * .5f);
                    Assert.GreaterOrEqual((sky.Y + sky.H + y - TitleMotion.Height * .5f) * fit, height * .5f);
                }
        }

        [Test]
        public void DriftAndLookStayInsideTheirLimits()
        {
            for (float t = 0f; t < 300f; t += .25f)
                foreach (float look in new[] { -5f, 0f, 5f })
                {
                    Assert.LessOrEqual(Mathf.Abs(TitleMotion.Blend(TitleMotion.DriftX(t), look)), 1f);
                    Assert.LessOrEqual(Mathf.Abs(TitleMotion.Blend(TitleMotion.DriftY(t), look)), 1f);
                }
        }

        [Test]
        public void NothingFlashesQuickly()
        {
            for (int i = 0; i < TitleMotion.Glints.Length; i++) { int n = i; MostStartsInASecond(t => TitleMotion.Glint(n, t, false, out _, out _), TitleMotion.Glints[i]); }
            for (int i = 0; i < TitleMotion.Stars; i++) { int n = i; MostStartsInASecond(t => TitleMotion.StarStrength(n, t, false), "star " + i); }
            foreach (TitleMotion.Light light in TitleMotion.Lights) Assert.GreaterOrEqual(light.Seconds, 3f);
        }

        private static void MostStartsInASecond(System.Func<float, float> strength, string name)
        {
            float last = -10f; bool on = false, any = false;
            for (int f = 0; f < Rate * Seconds; f++)
            {
                float t = f / (float)Rate; bool now = strength(t) > .1f;
                if (now && !on) { Assert.Greater(t - last, 1f, name + " near " + t); last = t; any = true; }
                on = now;
            }
            Assert.IsTrue(any, name + " should shine sometimes");
        }

        [Test]
        public void ReducedFlashingStopsGlintsAndCalmsLights()
        {
            for (int f = 0; f < Rate * Seconds; f++)
            {
                float t = f / (float)Rate;
                for (int i = 0; i < TitleMotion.Glints.Length; i++) if (TitleMotion.Glint(i, t, true, out _, out _) != 0f) Assert.Fail("glint " + i);
                for (int i = 0; i < TitleMotion.Stars; i++) if (TitleMotion.StarStrength(i, t, true) != 0f) Assert.Fail("star " + i);
                for (int i = 0; i < TitleMotion.Lights.Length; i++) if (Mathf.Abs(TitleMotion.LightAlpha(i, t, true) - TitleMotion.LightAlpha(i, t + .1f, true)) > .03f) Assert.Fail("light " + i);
            }
        }
    }
}

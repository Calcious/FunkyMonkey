using System.IO;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    public class TitleArtTests
    {
        private const string Folder = "Assets/Art/Title/Resources/Title/title_";
        private const int Rate = 60, Seconds = 120;

        private static Vector2Int Size(string name)
        {
            string path = Folder + name + ".png";
            Assert.IsTrue(File.Exists(path), path + " is missing. Run: dotnet run --project Tools/TitleForge -c Release");
            byte[] head = File.ReadAllBytes(path); // width and height stand at fixed places in a PNG
            return new Vector2Int(head[18] << 8 | head[19], head[22] << 8 | head[23]);
        }

        private static void Loads(string name)
        {
            var art = Resources.Load<Texture2D>(TitleBackdrop.ResourceFolder + name);
            Assert.IsNotNull(art, name);
            Assert.AreEqual(FilterMode.Point, art.filterMode, name + " must keep hard pixels");
        }

        [Test]
        public void EveryTextureLoadsTheWayTheGameLoadsIt()
        {
            foreach (string name in TitleMotion.Layers) if (name != null) Loads(name);
            foreach (TitleMotion.Strip strip in TitleMotion.Strips) Loads(strip.Name);
            foreach (string name in TitleBackdrop.Extras) Loads(name);
            foreach (string name in new[] { "story_1", "story_2", "story_3" }) Loads(name);
        }

        [Test]
        public void TexturesHaveOnePixelForEveryMenuPixel()
        {
            for (int i = 0; i < TitleMotion.LayerCount; i++)
                if (TitleMotion.Layers[i] != null) Assert.AreEqual(new Vector2Int((int)TitleMotion.Cut[i].W, (int)TitleMotion.Cut[i].H), Size(TitleMotion.Layers[i]), TitleMotion.Layers[i]);
            foreach (TitleMotion.Strip s in TitleMotion.Strips) Assert.AreEqual(new Vector2Int(s.W * s.Columns, s.H * s.Rows), Size(s.Name), s.Name);
            Assert.AreEqual(new Vector2Int((int)TitleMotion.Cut[TitleMotion.Logo].W, (int)TitleMotion.Cut[TitleMotion.Logo].H), Size("letters"));
            Assert.AreEqual(new Vector2Int((int)TitleMotion.SheetWidth, (int)TitleMotion.SheetHeight), Size("fx"));
            for (int i = 1; i <= 3; i++) Assert.AreEqual(new Vector2Int(UiLayout.Story.Picture.W, UiLayout.Story.Picture.H), Size("story_" + i));
        }

        private const int Spare = 48; // the tip of a wing may leave a 16:9 screen

        [Test]
        public void TheWholeCrewIsInTheFrameWithFeetAboveTheMenu()
        {
            foreach (string name in new[] { "funky", "goat", "hawk", "crow", "dub", "rap", "punk", "owl", "pop" })
            {
                int i = System.Array.FindIndex(TitleMotion.Strips, s => s.Name == name);
                Assert.GreaterOrEqual(i, 0, name + " is missing");
                TitleMotion.Strip strip = TitleMotion.Strips[i];
                Assert.GreaterOrEqual(strip.X, -Spare, name);
                Assert.LessOrEqual(strip.X + strip.W, TitleMotion.Width + Spare, name);
                Assert.GreaterOrEqual(strip.Y, 40, name + " would hide behind the logo");
                if (name == "funky") continue; // his shoulders end in the mist, behind the buttons
                Assert.LessOrEqual(strip.Y + strip.H, TitleMotion.Height - UiLayout.Title.BarHeight, name + " would stand behind the buttons");
            }
        }

        [TestCase(640f, 360f)]
        [TestCase(640f, 400f)]
        [TestCase(640f, 512f)]
        [TestCase(800f, 450f)]
        [TestCase(860f, 360f)]
        [TestCase(1280f, 360f)]
        [TestCase(1279f, 719f)]
        public void TheSkyAlwaysCoversTheScreen(float width, float height)
        {
            TitleMotion.Box sky = TitleMotion.Cut[TitleMotion.Sky];
            float fit = TitleMotion.Fit(width, height);
            foreach (float arrive in new[] { 0f, 1f })
                foreach (float amount in new[] { -1f, 1f })
                {
                    float x = TitleMotion.OffsetX(TitleMotion.Sky, amount), y = TitleMotion.OffsetY(TitleMotion.Sky, amount, arrive);
                    Assert.LessOrEqual((sky.X + x - TitleMotion.Width * .5f) * fit, -width * .5f);
                    Assert.GreaterOrEqual((sky.X + sky.W + x - TitleMotion.Width * .5f) * fit, width * .5f);
                    Assert.GreaterOrEqual((TitleMotion.Height - sky.Y - y) * fit, height);
                    Assert.GreaterOrEqual(sky.Y + sky.H + y, TitleMotion.Height);
                }
        }

        [TestCase(1280, 720)]
        [TestCase(1366, 768)]
        [TestCase(1600, 900)]
        [TestCase(1920, 1080)]
        [TestCase(1920, 1200)]
        [TestCase(2560, 1080)]
        [TestCase(3440, 1440)]
        [TestCase(3840, 2160)]
        public void ArtPixelsStayWholeOnUsualScreens(int width, int height)
        {
            float scale = UiPixelScaler.ScaleFor(width, height);
            Assert.AreEqual(1f, TitleMotion.Fit(width / scale, height / scale));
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
            MostStartsInASecond(t => TitleMotion.Sheen(t, false, out _), "sheen");
            for (int i = 0; i < TitleMotion.Stars; i++) { int n = i; MostStartsInASecond(t => TitleMotion.StarCell(n, t, false) >= 0, "star " + i); }
        }

        private static void MostStartsInASecond(System.Func<float, bool> shows, string name)
        {
            float last = -10f; bool on = false, any = false;
            for (int f = 0; f < Rate * Seconds; f++)
            {
                float t = f / (float)Rate; bool now = shows(t);
                if (now && !on) { Assert.Greater(t - last, 1f, name + " near " + t); last = t; any = true; }
                on = now;
            }
            Assert.IsTrue(any, name + " should shine sometimes");
        }

        [Test]
        public void ReducedFlashingStopsSparklesAndSceneryButNotTheCrew()
        {
            var moved = new bool[TitleMotion.Strips.Length];
            for (int f = 0; f < Rate * 10; f++)
            {
                float t = f / (float)Rate;
                if (TitleMotion.Sheen(t, true, out _)) Assert.Fail("sheen");
                for (int i = 0; i < TitleMotion.Stars; i++) if (TitleMotion.StarCell(i, t, true) >= 0) Assert.Fail("star " + i);
                for (int i = 0; i < moved.Length; i++) moved[i] |= TitleMotion.Frame(i, t, true) != TitleMotion.Frame(i, 0f, true);
            }
            for (int i = 0; i < moved.Length; i++) Assert.AreEqual(!TitleMotion.IsScenery(TitleMotion.Strips[i]), moved[i], TitleMotion.Strips[i].Name);
        }
    }
}

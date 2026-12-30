using System;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Timing and placement for the living title picture. No Unity types, so Tools/TitleForge draws its layers and previews from the same numbers.
    /// Positions are menu pixels (y down): 0, 0 to 640, 360 is always on screen, the rest is spare for wider and taller screens. Time is unscaled seconds.
    /// </summary>
    public static class TitleMotion
    {
        public const float Width = 640f, Height = 360f;
        private const float Tau = MathF.PI * 2f;

        public struct Box { public float X, Y, W, H; public Box(float x, float y, float w, float h) { X = x; Y = y; W = w; H = h; } }

        // ---- Layers, back to front ----
        public const int Sky = 0, Far = 1, Back = 2, Hero = 3, Front = 4, Logo = 5;
        public const int LayerCount = 6;
        /// <summary>The picture of each layer. Those of the hero and the front are dark mist that parts them from what stands behind.</summary>
        public static readonly string[] Layers = { "sky", "far", "back", "hero", "front", "logo" };
        /// <summary>The place each layer's picture covers.</summary>
        public static readonly Box[] Cut =
        {
            new Box(-328f, -160f, 1296f, 532f), new Box(-328f, 40f, 1296f, 240f), new Box(-328f, -40f, 1296f, 420f),
            new Box(-328f, 180f, 1296f, 200f), new Box(-328f, 240f, 1296f, 140f), new Box(80f, 0f, 480f, 100f)
        };
        private static readonly float[] depth = { -1.5f, 1f, 2f, 3f, 5f, 0f }, rise = { 0f, 8f, 24f, 44f, 70f, -46f };

        /// <summary>The picture stands on the lower edge of the screen at the size of the menu's own pixels. Only a shape beyond the spare room makes it larger.</summary>
        public static float Fit(float screenWidth, float screenHeight) => MathF.Max(1f, MathF.Max(screenWidth / (Cut[Sky].W - 8f), screenHeight / (Height - Cut[Sky].Y - 4f)));
        /// <summary>On taller screens the title keeps its distance to the upper edge.</summary>
        public static float LogoLift(float screenHeight) => MathF.Floor(MathF.Max(0f, screenHeight / Fit(0f, screenHeight) - Height));
        public static float DriftX(float t) => .6f * MathF.Sin(t * .23f) + .4f * MathF.Sin(t * .13f + 1.3f);
        public static float DriftY(float t) => .6f * MathF.Sin(t * .17f + 2f) + .4f * MathF.Sin(t * .11f);
        /// <summary>Half the travel is drift and half is the player, so the total stays inside -1 to 1.</summary>
        public static float Blend(float drift, float look) => .5f * drift - .5f * Math.Clamp(look, -1f, 1f);
        /// <summary>Arrive is 1 when the menu opens and 0 once the picture has settled: the crew steps up from below, the nearest last.</summary>
        public static float OffsetX(int layer, float amount) => depth[layer] * amount;
        public static float OffsetY(int layer, float amount, float arrive) => depth[layer] * .4f * amount + rise[layer] * arrive;

        // ---- Everybody and everything that moves on the spot ----
        /// <summary>A loop on one sheet: frames in rows, each W by H, drawn at X, Y. TitleForge checks these numbers against the art and prints them when they change.</summary>
        public readonly struct Strip
        {
            public readonly string Name; public readonly int Layer, X, Y, W, H, Columns, Frames; public readonly float Fps;
            public Strip(string name, int layer, int x, int y, int w, int h, int columns, int frames, float fps) { Name = name; Layer = layer; X = x; Y = y; W = w; H = h; Columns = columns; Frames = frames; Fps = fps; }
            public int Rows => (Frames + Columns - 1) / Columns;
        }
        public static readonly Strip[] Strips =
        {
            new Strip("moon", Sky, 194, 50, 252, 252, 5, 24, 6f),
            new Strip("hawk", Back, -36, 47, 187, 192, 4, 10, 7f),
            new Strip("owl", Back, 485, 41, 175, 168, 4, 10, 6f),
            new Strip("goat", Back, 73, 65, 190, 182, 4, 10, 5f),
            new Strip("dub", Back, 340, 66, 181, 175, 4, 10, 6f),
            new Strip("crow", Front, -40, 126, 204, 201, 4, 10, 6f),
            new Strip("punk", Front, 111, 126, 168, 179, 4, 10, 9f),
            new Strip("pop", Front, 485, 114, 176, 189, 4, 10, 7f),
            new Strip("rap", Front, 406, 130, 173, 175, 4, 10, 5f),
            new Strip("funky", Hero, 156, 76, 325, 270, 6, 36, 6f),
        };
        /// <summary>With calm lights the scenery stands still. The crew keeps breathing.</summary>
        public static int Frame(int strip, float t, bool calm)
        {
            Strip s = Strips[strip];
            return calm && IsScenery(s) ? 0 : (int)(t * s.Fps + strip * 2.6f) % s.Frames;
        }
        public static bool IsScenery(Strip s) => s.Name == "moon";

        // ---- The light that runs over the letters ----
        public const int SheenWidth = 22, SheenSlope = 2; // it leans one pixel for every two rows
        private const float SheenEvery = 12f, SheenDelay = 1.6f, SheenTime = 1.4f;
        public const float SheenAlpha = .7f;
        /// <summary>Left edge of the band on the lowest row, in whole pixels of the logo picture. False while there is none.</summary>
        public static bool Sheen(float t, bool calm, out int left)
        {
            float s = Repeat(t - SheenDelay, SheenEvery) / SheenTime, lean = Cut[Logo].H / SheenSlope;
            left = (int)MathF.Floor(-lean - SheenWidth + s * (Cut[Logo].W + lean + SheenWidth));
            return !calm && t >= SheenDelay && s < 1f;
        }

        // ---- Sparkles on glasses, blades and gold ----
        private static readonly int[] starLayer = { Hero, Hero, Back, Back, Front, Front, Front };
        private static readonly float[] starX = { 304f, 384f, 58f, 437f, 122f, 550f, 589f }, starY = { 191f, 184f, 93f, 106f, 133f, 157f, 137f },
            starEvery = { 7f, 9f, 10.3f, 12.7f, 8.1f, 9.7f, 11.9f }, starAt = { 2.6f, 4f, 6f, 8.5f, 5f, 7.3f, 10.4f };
        public const int StarSize = 15, StarCells = 4;
        private const float StarTime = .7f;
        public static int Stars => starX.Length;
        public static int StarLayer(int i) => starLayer[i];
        public static Box Star(int i) => new Box(starX[i] - StarSize / 2, starY[i] - StarSize / 2, StarSize, StarSize);
        /// <summary>Which drawing of the sparkle to show, or -1 for none. It grows and shrinks once.</summary>
        public static int StarCell(int i, float t, bool calm)
        {
            if (calm || t < starAt[i]) return -1;
            float s = Repeat(t - starAt[i], starEvery[i]) / StarTime;
            return s >= 1f ? -1 : Math.Min(StarCells - 1, (int)(MathF.Sin(s * MathF.PI) * StarCells));
        }

        // ---- Embers and petals ----
        public struct Mote { public float X, Y; public int Size, Tint, Cell; public bool Petal; }
        public const int FarMotes = 34, NearMotes = 22;
        private const float MoteLeft = -320f, MoteSpan = 1280f;
        /// <summary>Embers rise behind the crew; petals cross in front. Whole pixels only.</summary>
        public static Mote GetMote(bool near, int i, float t)
        {
            int k = near ? 100 + i : i; bool petal = near && i % 4 != 0;
            float life = near ? 11f + 8f * Hash(k, 1) : 14f + 9f * Hash(k, 1), age = t / life + Hash(k, 2), p = age - MathF.Floor(age), lane = Hash(k, 3 + (int)age % 7);
            float sway = MathF.Sin(t * (.5f + Hash(k, 11)) + k) * (near ? 13f : 8f);
            var m = new Mote { Petal = petal, Tint = petal ? k % 2 : 2 + k % 3, Cell = (int)(t * (2f + 2f * Hash(k, 12)) + k) % 4 };
            m.X = MathF.Floor(MoteLeft + (petal ? 1.15f - p * .3f - lane * .95f : lane + .03f * p) * MoteSpan + sway);
            m.Y = MathF.Floor(petal ? -30f + p * 410f : 380f - p * 400f);
            m.Size = petal ? PetalSize : p > .75f || Hash(k, 13) < .5f ? 1 : 2;
            return m;
        }

        // Cells of title_fx.png, y down: four sparkles, four turns of a petal, and a white square for embers.
        public const float SheetWidth = 64f, SheetHeight = 32f;
        public const int PetalSize = 7;
        public static Box StarBox(int cell) => new Box(cell * 16f, 0f, StarSize, StarSize);
        public static Box PetalBox(int cell) => new Box(cell * 8f, 16f, PetalSize, PetalSize);
        public static readonly Box EmberBox = new Box(40f, 18f, 2f, 2f);

        private static float Repeat(float v, float length) => v - MathF.Floor(v / length) * length;
        private static float Hash(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263 + 974711); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; } }
    }
}

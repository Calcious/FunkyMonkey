using System;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Timing and placement for the living title poster. No Unity types, so Tools/TitleForge cuts its layers and renders its previews from the same numbers.
    /// Positions are poster pixels (y down); 0, 0 to 1280, 720 is always on screen and the rest is spare for other screen shapes.
    /// Offsets are poster pixels too. Time is unscaled seconds.
    /// </summary>
    public static class TitleMotion
    {
        public const float Width = 1280f, Height = 720f;
        private const float Tau = MathF.PI * 2f;

        public struct Box { public float X, Y, W, H; public Box(float x, float y, float w, float h) { X = x; Y = y; W = w; H = h; } }
        public struct Mote { public float X, Y, Size, Alpha, Turn; public int Tint; }

        // ---- Layers, back to front ----
        public const int Sky = 0, Back = 1, Middle = 2, Hero = 3, Near = 4, Logo = 5;
        public static readonly string[] Layers = { "sky", "back", "middle", "hero", "near", "logo" };
        /// <summary>The part of the poster that each layer's texture covers.</summary>
        public static readonly Box[] Cut =
        {
            new Box(-240f, -60f, 1760f, 840f), new Box(-240f, -60f, 1760f, 840f), new Box(-60f, 80f, 1400f, 700f),
            new Box(410f, 120f, 520f, 660f), new Box(-240f, 540f, 1760f, 240f), new Box(160f, 0f, 960f, 200f)
        };
        private static readonly float[] depth = { -5f, 3f, 9f, 15f, 24f, 2f }, breath = { 0f, .0025f, .0035f, .0045f, 0f, 0f }, breathSeconds = { 1f, 5.3f, 4.4f, 3.7f, 1f, 1f };
        private const float DownShare = .32f, BreathFoot = 720f;

        /// <summary>How much larger than the screen's units the poster is drawn, so that all of it is always seen.</summary>
        public static float Fit(float screenWidth, float screenHeight) => MathF.Min(screenWidth / Width, screenHeight / Height);
        public static float DriftX(float t) => .6f * MathF.Sin(t * .23f) + .4f * MathF.Sin(t * .13f + 1.3f);
        public static float DriftY(float t) => .6f * MathF.Sin(t * .17f + 2f) + .4f * MathF.Sin(t * .11f);
        /// <summary>Half the travel is drift and half is the player, so the total stays inside -1 to 1.</summary>
        public static float Blend(float drift, float look) => .5f * drift - .5f * Math.Clamp(look, -1f, 1f);
        /// <summary>Arrive is 1 when the menu opens and 0 once the picture has settled: the crew steps up from below, the nearest last.</summary>
        public static float OffsetX(int layer, float amount) => depth[layer] * amount;
        public static float OffsetY(int layer, float amount, float arrive) => depth[layer] * DownShare * amount + (layer == Logo ? -70f : layer == Sky ? 0f : depth[layer] * 5f) * arrive;
        public static float Zoom(float arrive) => 1f + .06f * arrive;
        public static float BreathScale(int layer, float t) => 1f + breath[layer] * (.5f + .5f * MathF.Sin(t * Tau / breathSeconds[layer] + layer * 1.7f));

        // ---- The sun that is a record ----
        public const float SunX = 646f, SunY = 352f, SunSize = 520f, RaySize = 1700f;
        public const int RayFade = 60; // the rays end softly at the top and bottom of the painted sky
        /// <summary>Degrees, clockwise on screen. One turn takes minutes for the rays; the shine on the record follows a slow hand.</summary>
        public static float RayTurn(float t) => t * 1.3f;
        public static float ShineTurn(float t) => t * 7f;
        public static float RayAlpha(float t, bool calm) => .30f + (calm ? .02f : .06f) * MathF.Sin(t * .8f);
        public const float ShineAlpha = .5f;

        // ---- Haze between the rows ----
        public static readonly Box HazeFar = new Box(-240f, 330f, 1760f, 300f), HazeNear = new Box(-240f, 500f, 1760f, 260f);
        public const float HazeFarAlpha = .30f, HazeNearAlpha = .26f;
        public static float HazeScroll(int i, float t) => i == 0 ? Repeat(t * .008f, 1f) : Repeat(-t * .013f, 1f);

        // ---- Lights that swell slowly: eyes and energy blades ----
        public struct Light { public int Layer; public float X, Y, W, H, Seconds, Alpha; public byte R, G, B; public Light(int layer, float x, float y, float w, float h, float seconds, float alpha, byte r, byte g, byte b) { Layer = layer; X = x; Y = y; W = w; H = h; Seconds = seconds; Alpha = alpha; R = r; G = g; B = b; } }
        public static readonly Light[] Lights =
        {
            new Light(Back, 371f, 261f, 46f, 34f, 4.1f, .60f, 255, 122, 26), new Light(Back, 415f, 257f, 46f, 34f, 4.1f, .60f, 255, 122, 26),
            new Light(Back, 922f, 266f, 52f, 46f, 5.7f, .45f, 158, 110, 255), new Light(Middle, 268f, 333f, 170f, 90f, 3.3f, .30f, 92, 240, 255),
            new Light(Middle, 961f, 493f, 34f, 28f, 3.7f, .45f, 255, 46, 110), new Light(Middle, 1210f, 515f, 120f, 90f, 4.6f, .30f, 108, 244, 255)
        };
        public static float LightAlpha(int i, float t, bool calm) => Lights[i].Alpha * (.55f + (calm ? .12f : .45f) * MathF.Sin(t * Tau / Lights[i].Seconds + i * 1.3f));

        // ---- Glints ----
        // A bright slice, soft at both edges, slides over a painted mask; a star pops where it ends.
        public const int Lens = 0, Blade = 1, Title = 2;
        public static readonly string[] Glints = { "lens", "blade", "letters" };
        public static readonly int[] GlintLayer = { Hero, Hero, Logo };
        public static readonly Box[] GlintBox = { new Box(604f, 256f, 120f, 56f), new Box(604f, 356f, 296f, 160f), new Box(160f, 0f, 960f, 200f) };
        private static readonly float[] glintSlice = { 44f, 120f, 230f }, glintEvery = { 7f, 9f, 13f }, glintDelay = { 2f, 3.2f, .9f }, glintTime = { .9f, 1.1f, 2.2f }, glintAlpha = { .9f, .8f, .7f };
        /// <summary>Left edge and width of the bright slice as fractions of its mask.</summary>
        public static float Glint(int i, float t, bool calm, out float from, out float size)
        {
            size = glintSlice[i] / GlintBox[i].W;
            float s = Repeat(t - glintDelay[i], glintEvery[i]) / glintTime[i];
            from = MathF.Min(1f, s) * (1f - size);
            return calm || t < glintDelay[i] || s >= 1f ? 0f : MathF.Sin(s * MathF.PI) * glintAlpha[i];
        }

        private static readonly int[] starLayer = { Hero, Hero, Middle, Back, Middle, Middle, Back };
        private static readonly float[] starX = { 716f, 890f, 440f, 392f, 226f, 1236f, 1094f }, starY = { 268f, 366f, 484f, 324f, 192f, 512f, 285f },
            starSize = { 62f, 84f, 46f, 40f, 54f, 60f, 40f }, starEvery = { 7f, 9f, 10.3f, 12.7f, 8.1f, 9.7f, 11.9f }, starAt = { 2.6f, 4f, 6f, 8.5f, 5f, 7.3f, 10.4f };
        public static int Stars => starX.Length;
        public static int StarLayer(int i) => starLayer[i];
        public static Box Star(int i) => new Box(starX[i] - starSize[i] * .5f, starY[i] - starSize[i] * .5f, starSize[i], starSize[i]);
        public static float StarStrength(int i, float t, bool calm)
        {
            if (calm || t < starAt[i]) return 0f;
            float s = Repeat(t - starAt[i], starEvery[i]) / .8f;
            return s >= 1f ? 0f : MathF.Sin(s * MathF.PI);
        }

        // ---- Embers and petals ----
        public const int FarMotes = 44, NearMotes = 18;
        private const float MoteLeft = -220f, MoteSpan = 1720f; // wide enough for the widest screens
        /// <summary>Embers rise behind the crew; petals and a few large embers cross in front.</summary>
        public static Mote GetMote(bool near, int i, float t)
        {
            int k = near ? 100 + i : i; bool petal = near && i % 3 != 0;
            float life = near ? 10f + 7f * Hash(k, 1) : 13f + 9f * Hash(k, 1), age = t / life + Hash(k, 2), p = age - MathF.Floor(age), lane = Hash(k, 3 + (int)age % 7);
            float sway = MathF.Sin(t * (.5f + Hash(k, 11)) + k) * (near ? 26f : 16f);
            var m = new Mote { Tint = petal ? 0 : 1 + k % 3, Turn = petal ? t * (.6f + Hash(k, 12)) + k : 0f };
            m.X = MoteLeft + (petal ? 1.15f - p * .45f - lane * .85f : lane + .03f * p) * MoteSpan + sway;
            m.Y = petal ? -50f + p * 800f : 760f - p * 780f;
            m.Size = petal ? 10f + 6f * Hash(k, 13) : near ? 5f + 4f * Hash(k, 13) : 2.5f + 3f * Hash(k, 13);
            m.Alpha = MathF.Min(1f, MathF.Sin(p * MathF.PI) * 1.8f) * (near ? .85f : .55f + .25f * MathF.Sin(t * 1.3f + k * 2f));
            return m;
        }

        // Cells of title_fx.png, 64x64, y down.
        public const float Sheet = 64f;
        public static readonly Box FxStar = new Box(0f, 0f, 32f, 32f), FxEmber = new Box(0f, 40f, 8f, 8f), FxPetal = new Box(16f, 40f, 16f, 16f), FxGlow = new Box(32f, 0f, 32f, 32f);

        private static float Repeat(float v, float length) => v - MathF.Floor(v / length) * length;
        private static float Hash(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263 + 974711); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; } }
    }
}

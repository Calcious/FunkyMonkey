using System;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Timing and placement for the living title picture. No Unity types, so Tools/TitleForge renders its previews from the same numbers.
    /// Positions are key-art pixels (1024 wide, y down). Offsets are canvas units on a 640 wide screen. Time is unscaled seconds.
    /// </summary>
    public static class TitleMotion
    {
        public const float ArtSize = 1024f, ReferenceWidth = 640f;
        public const float Zoom = 1.04f, Lift = 3f; // spare picture outside the screen, so moving layers never show an edge
        public const float BreathPivot = 700f;      // breathing stretches upward from this row
        public const float Beat = 60f / 104f;       // music.title, Tools/SoundForge/Songs.cs
        private const float Tau = MathF.PI * 2f;

        public static readonly string[] Layers = { "sky", "back", "middle", "front", "foreground" };
        private static readonly float[] depth = { -3f, 0f, 3.5f, 7.5f, 11f }, breath = { 0f, .0030f, .0042f, .0055f, .0040f }, breathSeconds = { 1f, 5.3f, 4.4f, 3.7f, 4.9f };

        public struct Box { public float X, Y, W, H; public Box(float x, float y, float w, float h) { X = x; Y = y; W = w; H = h; } }
        public struct Mote { public float X, Y, Size, Alpha, Turn; public int Tint; } // X, Y are 0-1 across the visible picture

        // ---- Layers ----
        public static float DriftX(float t) => .6f * MathF.Sin(t * .23f) + .4f * MathF.Sin(t * .13f + 1.3f);
        public static float DriftY(float t) => .6f * MathF.Sin(t * .17f + 2f) + .4f * MathF.Sin(t * .11f);
        /// <summary>Half the travel is drift and half is the player, so the total stays inside -1 to 1.</summary>
        public static float Blend(float drift, float look) => .5f * drift - .5f * Math.Clamp(look, -1f, 1f);
        public static float OffsetX(int layer, float amount) => depth[layer] * amount;
        public static float OffsetY(int layer, float amount) => depth[layer] * .4f * amount;
        public static float BreathScale(int layer, float t) => 1f + breath[layer] * (.5f + .5f * MathF.Sin(t * Tau / breathSeconds[layer] + layer * 1.7f));

        // ---- Neon lettering (sky layer) ----
        public static readonly Box Neon = new Box(0f, 0f, 1024f, 256f), Glow = new Box(0f, 0f, 1024f, 320f);
        private static readonly float[] letterLeft = { 56f, 131f, 208f, 290f, 331f, 470f, 572f, 652f, 733f, 812f, 883f }, letterRight = { 131f, 208f, 290f, 331f, 446f, 572f, 652f, 733f, 812f, 883f, 1000f };
        public static int LetterCount => letterLeft.Length;
        public static Box Letter(int i) => new Box(letterLeft[i], 0f, letterRight[i] - letterLeft[i], 256f);

        private const float FlickerEvery = 4.3f;
        /// <summary>How far a letter has gone out, 0 to 1. One letter at a time, two dips .45 s apart, so never near 3 flashes a second.</summary>
        public static float Dim(int letter, float t, bool calm)
        {
            if (calm) return 0f;
            int turn = (int)(t / FlickerEvery);
            if ((int)(Hash(turn, 5) * LetterCount) != letter) return 0f;
            float s = t - turn * FlickerEvery - 1.2f;
            return MathF.Max(Dip(s, .16f), .7f * Dip(s - .45f, .3f));
        }
        private static float Dip(float s, float length) => s <= 0f || s >= length ? 0f : MathF.Min(1f, 2.5f * MathF.Sin(s / length * MathF.PI)) * .72f;

        /// <summary>Soft swell on every beat (1.7 a second).</summary>
        public static float Pulse(float t, bool calm)
        {
            if (calm) return .3f + .15f * MathF.Sin(t * .7f);
            float s = t / Beat; s -= MathF.Floor(s);
            return MathF.Exp(-3.2f * s) * MathF.Min(1f, s * 12f);
        }
        public const float GlowAlpha = .30f;

        public const float ScanHeight = 40f, ScanAlpha = .75f;
        private const float ScanEvery = 5.6f, ScanTime = 2.8f;
        /// <summary>Top of the bright scan band. It waits outside the lettering between passes.</summary>
        public static float ScanY(float t) { float s = Repeat(t, ScanEvery); return s > ScanTime ? -ScanHeight : 8f + 226f * s / ScanTime; }
        public static float ScanStrength(float t, bool calm) { float s = Repeat(t, ScanEvery); return s > ScanTime ? 0f : ScanAlpha * MathF.Sin(s / ScanTime * MathF.PI) * (calm ? .4f : 1f); }

        // ---- Stage lights, bars and haze behind the crew ----
        public const int Beams = 4;
        public const float BeamWidth = 210f, BeamLength = 600f, BeamY = 500f;
        public static float BeamX(int i) => 150f + i * 240f;
        /// <summary>Degrees, clockwise on screen.</summary>
        public static float BeamAngle(int i, float t) => (i - 1.5f) * 9f + 17f * MathF.Sin(t * Tau / (11f + i * 2.3f) + i * 1.9f);
        public static float BeamAlpha(int i, float t) => .46f + .12f * MathF.Sin(t * Tau / (7f + i) + i * 2.4f);

        public const int Bars = 76;
        public const float BarFloor = 440f, BarHeight = 260f, BarAlpha = .42f;
        /// <summary>Height of an equaliser bar, 0 to 1.</summary>
        public static float Bar(int i, float t, bool calm)
        {
            float beats = calm ? t * .12f : t / Beat, a = Hash(i, 1), arch = .55f + .45f * MathF.Sin((i + .5f) / Bars * MathF.PI * 5f + 1f);
            float slow = .5f + .5f * MathF.Sin(Tau * (beats * .25f + a)), quick = .5f + .5f * MathF.Sin(Tau * (beats * (i % 2 == 0 ? .5f : 1f) + Hash(i, 2)));
            return .2f + .8f * arch * (.45f * slow + .55f * quick * quick);
        }

        public static readonly Box HazeFar = new Box(-40f, 150f, 1104f, 340f), HazeNear = new Box(-40f, 250f, 1104f, 330f);
        public const float HazeFarAlpha = .46f, HazeNearAlpha = .38f;
        public static float HazeScroll(int i, float t) => i == 0 ? Repeat(t * .011f, 1f) : Repeat(-t * .017f, 1f);

        // ---- Glints ----
        // A bright slice, soft at both edges, slides over a painted mask; a star pops where it ends.
        public static readonly Box Lens = new Box(474f, 342f, 86f, 32f), Bass = new Box(784f, 424f, 206f, 226f);
        public const float LensSlice = 26f, BassSlice = 80f;
        /// <summary>Progress of the slice across its mask, 0 to 1. Strength fades at both ends.</summary>
        public static float Sweep(float t, float every, float delay, float length, out float strength)
        {
            float s = (Repeat(t - delay, every)) / length;
            strength = t < delay || s >= 1f ? 0f : MathF.Sin(s * MathF.PI);
            return MathF.Min(1f, s);
        }
        public const float LensAlpha = .9f, BassAlpha = .5f;
        public const float LensEvery = 6.5f, LensDelay = 2f, LensTime = .9f, BassEvery = 9f, BassDelay = 4.5f, BassTime = 1.5f;

        public const int Stars = 4;
        private static readonly int[] starLayer = { 3, 2, 2, 1 };
        private static readonly float[] starX = { 551f, 957f, 917f, 297f }, starY = { 349f, 438f, 264f, 190f }, starSize = { 44f, 52f, 34f, 34f }, starEvery = { LensEvery, BassEvery, 7.7f, 11f }, starAt = { LensDelay + .55f, BassDelay + 1f, 6f, 8.5f };
        public static int StarLayer(int i) => starLayer[i];
        public static Box Star(int i) => new Box(starX[i] - starSize[i] * .5f, starY[i] - starSize[i] * .5f, starSize[i], starSize[i]);
        public static float StarStrength(int i, float t, bool calm)
        {
            if (calm || t < starAt[i]) return 0f;
            float s = Repeat(t - starAt[i], starEvery[i]) / .75f;
            return s >= 1f ? 0f : MathF.Sin(s * MathF.PI);
        }

        // ---- Embers, dust and petals ----
        public const int FarMotes = 34, NearMotes = 16;
        /// <summary>Embers and dust rise far away; petals and a few large embers cross in front.</summary>
        public static Mote GetMote(bool near, int i, float t)
        {
            int k = near ? 100 + i : i; bool petal = near && i % 2 == 0;
            float life = near ? 9f + 6f * Hash(k, 1) : 13f + 9f * Hash(k, 1), age = t / life + Hash(k, 2), p = age - MathF.Floor(age), lane = Hash(k, 3 + (int)age % 7);
            float sway = MathF.Sin(t * (.5f + Hash(k, 11)) + k) * (near ? .02f : .012f);
            var m = new Mote { Tint = petal ? 0 : 1 + k % 3, Turn = petal ? t * (.6f + Hash(k, 12)) + k : 0f };
            m.X = petal ? 1.05f - p * .5f - lane * .75f + sway : lane + sway + (near ? .05f * p : .03f * p);
            m.Y = petal ? -.05f + p * 1.1f : 1.03f - p * (near ? 1.1f : .95f);
            m.Size = petal ? 9f + 4f * Hash(k, 13) : near ? 5f + 3f * Hash(k, 13) : 2.5f + 2.5f * Hash(k, 13);
            m.Alpha = MathF.Min(1f, MathF.Sin(p * MathF.PI) * 1.8f) * (near ? .8f : .5f + .25f * MathF.Sin(t * 1.3f + k * 2f));
            return m;
        }

        // Cells of title_fx.png, 64x64, y down.
        public static readonly Box FxBar = new Box(0f, 0f, 8f, 64f), FxStar = new Box(16f, 0f, 32f, 32f), FxEmber = new Box(16f, 40f, 8f, 8f), FxPetal = new Box(32f, 40f, 16f, 16f);

        private static float Repeat(float v, float length) => v - MathF.Floor(v / length) * length;
        private static float Hash(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263 + 974711); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; } }
    }
}

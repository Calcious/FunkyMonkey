using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>Iron, fire and rock pieces shared by the two Metal locations.</summary>
public static class Metal
{
    public static readonly Rgba[] Crag = Ramp("0F0B13 1A131D 261B29 352536 493243");
    public static readonly Rgba[] Iron = Ramp("121017 1F1D27 2F2D3A 474657 6D7285");
    public static readonly Rgba[] Hide = Ramp("170C13 28111A 3C1822 55222B 733237");
    public static readonly Rgba[] Fire = Ramp("5A1A18 A8361A DB5E1E FF8A24 FFC24A FFE9A0");
    public static readonly Rgba Ink = CorePalette.Ink, Ember = CorePalette.Ember, Lava = CorePalette.Lava, Bone = Rgba.Hex("B8A796");

    public static void RockFill(PixelCanvas c, int x0, int y0, int x1, int y1, double size, int seed, double gain = 1, Rgba[] ramp = null, Func<int, int, bool> where = null)
    {
        ramp ??= Crag;
        c.Shade(x0, y0, x1, y1, (x, y) => { if (where != null && !where(x, y)) return Rgba.Clear; double n = Kit.Rock(x, y, size, seed, .8); return n < 0 ? ramp[0] : Pick(ramp, n * gain, x, y, .35); });
    }

    public static void Rivets(PixelCanvas c, int x0, int x1, int y, int step) { for (int x = x0; x <= x1; x += step) { c.Set(x, y, Iron[4]); c.Set(x + 1, y, Iron[3]); c.Set(x, y + 1, Iron[1]); } }

    /// <summary>One curved ridged horn; bend moves the tip.</summary>
    public static void Horn(PixelCanvas c, Pt a, Pt mid, Pt tip, double r, Rgba[] m)
    {
        Pt prev = a; const int n = 14;
        for (int i = 1; i <= n; i++)
        {
            double t = (double)i / n; Pt p = a * ((1 - t) * (1 - t)) + mid * (2 * t * (1 - t)) + tip * (t * t); double r0 = r * (1 - (i - 1.0) / n) + .6, r1 = r * (1 - t) + .6; bool ridge = i % 2 == 0;
            c.Limb(prev, p, r0, r1, (_, s) => s < -.55 ? m[ridge ? 3 : 4] : s > .5 ? m[0] : m[ridge ? 1 : 2]); prev = p;
        }
    }

    /// <summary>Horned skull crest. s is the scale in pixels of half the face width.</summary>
    public static void Skull(PixelCanvas c, double x, double y, double s, Rgba[] m, Rgba eye, bool horns = true)
    {
        if (horns) foreach (int k in new[] { -1, 1 }) Horn(c, new(x + k * s * .6, y - s * .5), new(x + k * s * 2.6, y - s * 1.7), new(x + k * s * 2.7, y + s * .6), s * .5, m);
        c.Poly(new Pt[] { new(x - s, y - s * .8), new(x + s, y - s * .8), new(x + s * .85, y + s * .3), new(x + s * .45, y + s * 1.7), new(x - s * .45, y + s * 1.7), new(x - s * .85, y + s * .3) }, (px, py) => py < y - s * .5 ? m[4] : px < x - s * .3 ? m[3] : px > x + s * .5 ? m[1] : m[2]);
        foreach (int k in new[] { -1, 1 }) c.Poly(new Pt[] { new(x + k * s * .25, y + s * .15), new(x + k * s * .8, y - s * .25), new(x + k * s * .7, y + s * .25) }, eye);
        c.Rect((int)(x - s * .22), (int)(y + s * 1.15), Math.Max(1, (int)(s * .18)), Math.Max(1, (int)(s * .3)), m[0]); c.Rect((int)(x + s * .1), (int)(y + s * 1.15), Math.Max(1, (int)(s * .18)), Math.Max(1, (int)(s * .3)), m[0]);
    }

    /// <summary>Animated gate. Doors swing inward onto a blaze.</summary>
    public static PixelCanvas Gate(bool idle = false) => PixelCanvas.Strip(Frames(idle ? 8 : 12, 128, 192, (c, i, t) =>
    {
        double phase = idle ? 11 * .8 + t * Tau : i * .8; if (idle) i = 11;
        const int g = 192; int[] ow = { 42, 42, 42, 42, 42, 38, 31, 23, 15, 10, 8, 8 }; int dw = ow[i], jx = i is 2 or 4 ? 1 : i == 3 ? -1 : 0; double heat = Math.Min(1, i / 4.0); int l = 22, r = 106;
        bool In(int x, int y) { double u = (x + .5 - 64) / 42.0; return Math.Abs(u) <= 1 && y >= 46 + 26 * u * u && y < g; }
        // Blaze behind the doors, with a far stage silhouette for depth
        c.Shade(l, 46, r, g - 1, (x, y) =>
        {
            if (!In(x, y)) return Rgba.Clear; double dx = (x - 64) / 42.0, dy = (y - 150) / 110.0, a = Math.Atan2(y - 176, x - 64); double ray = Math.Sin(a * 22 + phase) > .45 ? .1 : 0;
            if (y > 162 && y > 176 - Math.Abs(x - 64) / 4) return C("4A1A1C"); return Pick(LavaRamp, .98 - Math.Sqrt(dx * dx * .5 + dy * dy) * .85 + ray - (i > 9 ? .04 : 0), x, y, .8);
        });
        if (i >= 6) { for (int k = 0; k < 4; k++) { double w = 42 - k * 9; c.Shade((int)(64 - w), g - 4 - k * 4, (int)(64 + w), g - 1 - k * 4, (x, y) => In(x, y) ? C(k % 2 == 0 ? "6B2420" : "8A3222") : Rgba.Clear); } }
        // Door leaves
        foreach (int s in new[] { -1, 1 })
        {
            c.Shade(l, 40, r, g - 1, (x, y) =>
            {
                double fromHinge = s < 0 ? x - l + .5 : r - .5 - x; if (fromHinge < 0 || fromHinge > dw || !In(x, y)) return Rgba.Clear; double u = fromHinge / dw * 42; if (u > 40.6 && i > 0) return Pick(Fire, .3 + heat * .6, x, y, .3);
                int px = (int)u, py = y - 46; bool band = py % 36 < 7; double sh = i >= 5 ? .16 * (1 - dw / 42.0) : 0;
                if (band) return px % 9 == 4 && py % 36 == 3 ? Iron[4] : py % 36 == 0 ? Iron[4] : py % 36 == 6 ? Iron[0] : Iron[3];
                if (px % 14 == 0) return i > 1 && Hash(px, py / 3, 7) < heat * .5 ? Fire[2] : Iron[0]; return Pick(Iron, .28 + (px % 14 == 1 ? .2 : 0) + (Noise(x / 5.0, y / 9.0, 3) - .5) * .25 - sh, x, y, .3);
            });
        }
        // Chain and lock, broken from frame 4
        if (i < 4) { for (int k = -3; k <= 3; k++) { c.Ellipse(new(64 + k * 8 + jx, 122 + Math.Abs(k) * -2 + 6), 4, 3, Iron[4]); c.Ellipse(new(64 + k * 8 + jx, 122 + Math.Abs(k) * -2 + 6), 2, 1, Iron[0]); } Box(c, 56 + jx, 122, 16, 18, Iron, 3); c.Rect(62 + jx, 128, 4, 7, i > 1 ? Lava : Ink); }
        else if (i < 7) for (int k = 0; k < 8; k++) { double a = k * Tau / 8 + .3, d = 10 + (i - 4) * 13; c.Rect((int)(64 + Math.Cos(a) * d), (int)(130 + Math.Sin(a) * d * .8 + (i - 4) * 9), 3, 2, k % 2 == 0 ? Lava : Iron[4]); }
        // Arch: rock and iron frame
        c.Shade(0, 20, 127, g - 1, (x, y) =>
        {
            if (In(x, y)) return Rgba.Clear; double u = (x + .5 - 64) / 58.0; if (Math.Abs(u) > 1 || y < 28 + 30 * u * u) return Rgba.Clear; double inner = (x + .5 - 64) / 42.0; double depth = Math.Abs(inner) <= 1 ? 46 + 26 * inner * inner - y : (Math.Abs(x + .5 - 64) - 42);
            if (depth < 2) return heat > .2 ? Pick(Fire, .15 + heat * .55, x, y, .3) : Iron[3]; if (depth < 5) return Iron[1]; if (y % 24 == 0) return Iron[0]; if (y % 24 == 1) return Iron[4]; return x < 14 ? Iron[3] : x > 114 ? Iron[1] : Iron[2];
        });
        for (int y = 74; y < g - 12; y += 24) { Rivets(c, 11, 11, y, 9); Rivets(c, 113, 113, y, 9); }
        foreach (int x in new[] { 0, 104 }) { Box(c, x, g - 14, 24, 14, Iron, 2); c.Rect(x, g - 14, 24, 2, Iron[4]); }
        foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double sx = 64 + s * (34 + k * 9), sy = 40 + k * 9; c.Limb(new(sx, sy), new(sx + s * (3 + k * 2), sy - 15), 3, .5, Iron[3]); }
        Skull(c, 64, 26 + (i is 2 or 3 or 4 ? 1 : 0), 12, Ramp("2A2028 5A4A50 85756E B09E8C D8C6A8"), i == 0 ? Ink : heat > .8 ? Lava : Ember);
        c.Outline(Ink);
        if (i >= 5) { double k = Math.Min(1, (i - 4) / 4.0); for (int y = 60; y < g; y++) for (int x = 0; x < 128; x++) if (!In(x, y) && c.Get(x, y).A == 255 && Math.Abs(x - 64) < 42 + 14 * k && y > 74) c.Px[y * 128 + x] = Rgba.Lerp(c.Get(x, y), Ember, .24 * k); }
    }));

    public static PixelCanvas Brazier() => PixelCanvas.Strip(Frames(8, 56, 96, (c, i, t) =>
    {
        c.Rect(26, 58, 4, 34, Iron[2]); c.Rect(26, 58, 1, 34, Iron[4]); foreach (int s in new[] { -1, 1 }) c.Limb(new(28, 82), new(28 + s * 10, 95), 2, 1.5, Iron[2]);
        for (int y = 0; y < 46; y++) for (int x = 0; x < 56; x++) { double v = (46 - y) / 40.0, dx = (x + .5 - 28 - Math.Sin(t * Tau + v * 5) * 3 * v) / (14 * (1 - v * .7)); double n = Noise(x / 5.0, ((y + t * 40) % 40 + 40) % 40 / 8.0, 11, 0, 5); double f = 1.15 - Math.Abs(dx) - v * .75 + (n - .5) * .55; if (f > .3 && v < 1.05) c.Set(x, y + 6, Pick(Fire, .1 + f * .75, x, y, .3)); }
        c.Poly(new Pt[] { new(12, 48), new(44, 48), new(38, 60), new(18, 60) }, (x, y) => y < 50 ? Iron[4] : x < 22 ? Iron[3] : Iron[1]); foreach (int x in new[] { 13, 21, 34, 42 }) c.Limb(new(x, 49), new(x, 41), 1.6, .4, Iron[3]);
        c.Outline(Ink); Halo(c, 28, 34, 27, Ember, 64);
    }));

    public static (PixelCanvas, PixelCanvas, PixelCanvas) SpeakerPlatform()
    {
        PixelCanvas S(int e)
        {
            var c = new PixelCanvas(32, 26); c.Rect(0, 0, 32, 1, C("FFD27A")); c.Rect(0, 1, 32, 1, C("D0783A")); c.Rect(0, 2, 32, 4, Iron[3]); c.Rect(0, 5, 32, 1, Iron[0]);
            c.Rect(0, 6, 32, 18, Iron[1]); c.Shade(0, 7, 31, 22, (x, y) => (x + y) % 4 == 0 && (x - y) % 4 == 0 ? Iron[2] : Rgba.Clear); Cone(c, 16, 15, 8, Iron, C("A8361A")); c.Rect(0, 23, 32, 1, Iron[2]); c.Rect(0, 24, 32, 1, Iron[0]);
            Rivets(c, 3, 30, 3, 8);
            if (e != 0) { int x = e < 0 ? 0 : 27; c.Rect(x, 2, 5, 23, Iron[3]); c.Rect(x, 2, 1, 23, Iron[4]); c.Rect(x + 4, 2, 1, 23, Iron[1]); Rivets(c, x + 2, x + 2, 9, 4); Rivets(c, x + 2, x + 2, 19, 4); }
            return c;
        }
        return (S(-1), S(0), S(1));
    }

    public static PixelCanvas ChainLong() { var c = new PixelCanvas(12, 320); Chain(c, 5, 0, 312, Iron); c.Rect(2, 311, 7, 3, Iron[4]); c.Rect(3, 314, 5, 6, Iron[3]); c.Outline(Ink); return c; }

    public static PixelCanvas Edge(int seed)
    {
        var c = new PixelCanvas(64, 416); RockFill(c, 0, 0, 55, 415, 26, seed, .8);
        for (int y = 8; y < 416; y += 96) { Box(c, 40, y, 16, 60, Iron, 2); Rivets(c, 43, 52, y + 4, 8); Rivets(c, 43, 52, y + 54, 8); }
        c.Rect(54, 0, 2, 416, C("6A3A3A")); return c;
    }
}

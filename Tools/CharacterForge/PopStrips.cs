using ForgeCore;
using static CharacterForge.FlamingoLook;
namespace CharacterForge;

/// <summary>What the Flamingo throws, points and paints with light. A warning is a hair-thin line; danger is wide with a white heart; gold with stars in it is safe.</summary>
public static class PopStrips
{
    static int Noise(int a, int b) => FlamingoClips.Noise(a, b);
    static readonly Rgba Violet = Rgba.Hex("6A2CE0"), Amber = Rgba.Hex("E89A18"), Cream = Rgba.Hex("FFF6C8");
    // The manifest knows only a pivot in the middle of the width, so footY is the height of the pivot; the ray has its pivot at the left (see px).
    public static (string id, int w, int h, int foot, int n, int fps, Func<int, PixelCanvas> draw)[] All() => new (string, int, int, int, int, int, Func<int, PixelCanvas>)[]
    {
        ("pop_star", 32, 32, 16, 4, 12, Shard), ("pop_star_burst", 96, 96, 48, 8, 16, Pop), ("pop_ray", 384, 32, 16, 8, 14, Ray), ("pop_petals", 64, 64, 0, 6, 14, Petals), ("pop_beam", 128, 384, 0, 8, 12, Beam), ("pop_column", 64, 384, 0, 8, 14, Column),
        ("pop_panel", 112, 24, 0, 8, 12, Panel), ("pop_light", 112, 384, 0, 4, 8, Cone), ("pop_perch", 192, 96, 96, 4, 8, Perch), ("pop_floorstar", 32, 32, 16, 4, 14, FloorStar), ("pop_target", 64, 24, 12, 4, 12, Target), ("pop_nova_mark", 240, 400, 44, 14, 9, NovaMark), ("pop_count", 28, 28, 14, 2, 1, Count)
    };
    public static void Save(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "pop", "fx"); Directory.CreateDirectory(dir); Parallel.ForEach(All(), a =>
        {
            var f = Enumerable.Range(0, a.n).Select(a.draw).ToList(); if (f.Any(c => c.Width != a.w || c.Height != a.h)) throw new Exception(a.id); PixelCanvas.Strip(f).SavePng(Path.Combine(dir, a.id + ".png")); File.WriteAllText(Path.Combine(dir, a.id + ".anims.json"), Props.Json(a.id, a.w, a.h, a.foot, a.fps, a.n));
            int up = a.w * a.n > 1000 || a.h > 300 ? a.w > 300 ? 3 : 2 : a.w > 90 ? 3 : 8, cols = a.w > 300 ? 1 : a.n; var o = new PixelCanvas((a.w + 4) * cols, (a.h + 4) * ((a.n + cols - 1) / cols)); for (int i = 0; i < a.n; i++) { var t = new PixelCanvas(a.w + 4, a.h + 4); t.Fill(i % 2 == 0 ? Night : Deep); t.Blit(f[i], 2, 2); o.Blit(t, i % cols * (a.w + 4), i / cols * (a.h + 4)); } o.Upscale(up).SavePng(Path.Combine(prev, a.id + "_look.png"));
        });
    }
    static void StarAt(PixelCanvas c, Pt m, double r, double rot, Rgba outer, Rgba body, Rgba heart) { c.Poly(Star5(m, r, rot), outer); if (r > 4) c.Poly(Star5(m, r * .78, rot), body); if (r > 6) c.Poly(Star5(m, r * .42, rot), heart); }

    static PixelCanvas Shard(int k)
    {
        var c = new PixelCanvas(32, 32); Pt m = new(16, 16.5); double rot = k * 18, r = 12.5; var s = Star5(m, r, rot);
        // cut like a gem: every arm has a light and a dark half
        for (int i = 0; i < 10; i++) c.Poly(new[] { m, s[i], s[(i + 1) % 10] }, (i + k) % 10 is 0 or 1 or 2 ? White : i % 2 == 0 ? (i % 4 == 0 ? Aqua : Pink) : i % 4 == 1 ? Hot : Blue); c.Poly(Star5(m, 4.4, rot + 36), White); c.Outline(Ink);
        foreach (var (x, y) in new[] { (3, 6), (28, 9), (5, 26), (27, 27) }) if ((x + k) % 4 < 2) { c.Set(x, y, White); c.Set(x - 1, y, Pink); c.Set(x + 1, y, Pink); c.Set(x, y - 1, Aqua); c.Set(x, y + 1, Aqua); } return c;
    }
    static PixelCanvas Pop(int k)
    {
        var c = new PixelCanvas(96, 96); Pt m = new(48, 50);
        if (k < 4) { var a = Star5(m, 42, 0); for (int i = 0; i < 10; i++) { Pt p = a[i], q = a[(i + 1) % 10]; int n = (int)(q - p).Length; for (int j = 0; j <= n; j++) if ((j + k * 3) % 8 < 6) { Pt z = Geo.Mix(p, q, j / (double)n); c.Set((int)z.X, (int)z.Y, (i + k) % 2 == 0 ? Pink : White); } } double r = new[] { 12.0, 9, 7, 5 }[k]; StarAt(c, m, r, k * 18, Hot, Blush, White); return c; }
        int f = k - 4; double[] rad = { 40, 46, 46, 44 }, hole = { 0, 10, 24, 34 }; c.Poly(Star5(m, rad[f], 0, .52), f < 3 ? Hot : Violet); c.Poly(Star5(m, rad[f] * .84, 0, .52), f == 0 ? Blush : f == 1 ? GoldC : Pink); if (f < 2) c.Poly(Star5(m, rad[f] * .6, 0, .52), White);
        if (hole[f] > 0) { var cut = new PixelCanvas(96, 96); cut.Poly(Star5(m, hole[f], 0, .6), White); for (int i = 0; i < cut.Px.Length; i++) if (cut.Px[i].A > 0) c.Px[i] = Rgba.Clear; } if (f == 3) for (int i = 0; i < c.Px.Length; i++) if (Noise(i % 96 / 3, i / 96 / 3) > 120) c.Px[i] = Rgba.Clear;
        for (int i = 0; i < 10; i++) { double d = 16 + f * 9 + Noise(i, 3) / 18.0; Pt p = m + Geo.Dir(i * 36 + 18, d); if (p.X is > 6 and < 90 && p.Y is > 6 and < 90) StarAt(c, p, 4.6 - f * .7, i * 30, i % 2 == 0 ? Aqua : White, White, White); } return c;
    }
    static PixelCanvas Ray(int k)
    {
        var c = new PixelCanvas(384, 32); if (k < 4) { for (int x = 2; x < 382; x++) { if ((x - k * 6 + 600) % 24 < 3) continue; c.Set(x, 16, (x - k * 6 + 600) % 24 is > 9 and < 16 ? White : Aqua); } for (int i = 0; i < 6; i++) { int x = 24 + i * 62 + k * 6; c.Set(x, 15, Pink); c.Set(x, 17, Pink); } return c; }
        int f = k - 4; double[] fat = { 9, 13, 12, 7 }; for (int x = 1; x < 383; x++) { double u = x / 383.0, h = fat[f] * (.35 + .65 * Math.Min(1, u * 5)) * Math.Min(1, (383 - x) / 26.0) + Math.Sin(x * .13 + k * 1.6) * .8; for (int y = 1; y < 31; y++) { double d = (y + .5 - 16) / Math.Max(.5, h); if (Math.Abs(d) > 1) continue; int facet = ((x + y * 2 + k * 11) % 46 + 46) % 46; double e = Math.Abs(d); c.Set(x, y, e < .34 ? White : d < -.72 ? Hot : d < -.34 ? (facet < 6 ? White : Pink) : d > .72 ? Violet : facet < 6 ? White : d > .52 ? Blue : Aqua); } } return c;
    }
    // Rolls to the right: petals of light fold over each other like a wave.
    static PixelCanvas Petals(int k)
    {
        var c = new PixelCanvas(64, 64); double t = k / 6.0; Rgba[] band = { Hot, Rgba.Hex("FF8A3C"), GoldC, Rgba.Hex("50F0B0"), Aqua, Purple }; var g = new Fig(64, 64);
        for (int i = 0; i < 11; i++)
        {
            double u = (i + t * 2) % 11 / 11.0, a = 196 + u * 158, rad = 27 + Math.Sin((u + t) * 6.3) * 2; Pt root = new Pt(32, 60) + Geo.Dir(a, rad * .35) + new Pt(0, 0), tip = new Pt(32, 60) + new Pt(Math.Cos(a / 57.3) * rad, Math.Sin(a / 57.3) * (rad * 1.75)) + new Pt(3, 0); int col = (int)((i + 11 - k * 0) % 6); var r = band[col]; Pt m = Geo.Mix(root, tip, .55);
            g.Add(Mat.Fx, Ink, p => { p.C.Poly(Geo.Ribbon(new[] { root, m, tip }, 2.6, 6.4, .6), r); p.C.Poly(Geo.Ribbon(new[] { Geo.Mix(root, tip, .2), Geo.Mix(root, tip, .6), Geo.Mix(root, tip, .9) }, 1.2, 3, .3), Rgba.Lerp(r, White, .55)); p.C.Line(Geo.Mix(root, tip, .3), Geo.Mix(root, tip, .85), White); });
        }
        g.C.Poly(new Pt[] { new(8, 63), new(14, 54), new(32, 50), new(50, 54), new(56, 63) }, White); g.C.Poly(new Pt[] { new(12, 63), new(18, 57), new(32, 54), new(46, 57), new(52, 63) }, Blush); g.C.Outline(Ink); for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) if (g.C.Get(x, y).A > 0 && x is > 0 and < 63 && y > 0) c.Set(x, y, g.C.Get(x, y));
        for (int i = 0; i < 6; i++) { int x = 6 + Noise(i, k) * 50 / 255, y = 3 + Noise(i, k + 9) * 18 / 255; if (c.Get(x, y).A == 0) { c.Set(x, y, White); c.Set(x + 1, y, band[i]); } } return c;
    }
    // A cone from a lamp far above, narrow at the top.
    static PixelCanvas Beam(int k)
    {
        const int w = 128, h = 384; var c = new PixelCanvas(w, h); int f = k - 4; for (int y = 1; y < h - 1; y++)
        {
            double v = y / (double)h, half = 12 + v * 46, floor = 0; if (y > h - 9) half *= Math.Sqrt(Math.Max(0, 1 - Math.Pow((y - (h - 9)) / 8.5, 2))) * .15 + .85; for (int x = 1; x < w - 1; x++)
            {
                double d = Math.Abs(x + .5 - 64) / half; if (d > 1) continue; double px = (1 - d) * half; if (k < 4) { if (px < 1.4 && (y + k * 8) % 30 < 24) c.Set(x, y, (y + k * 8) % 30 is > 9 and < 15 ? White : Pink); else if (y >= h - 3 && (x + k * 2) % 6 < 4) c.Set(x, y, Pink); continue; }
                byte a = (byte)(d < .3 ? 205 : d < .62 ? 170 : 135); Rgba q = px < 2 ? White : px < 4 ? Hot : d < .3 ? White : d < .62 ? Blush : Pink; if (px >= 4 && (x * 3 + y + f * 31) % 97 < 5) q = White; c.Px[y * w + x] = q.WithAlpha(px < 4 ? (byte)255 : a); _ = floor;
            }
        }
        if (k >= 4) { for (int i = 0; i < 12; i++) { double y = (Noise(i, 4) / 255.0 + f * .25) % 1 * 360 + 12, half = 10 + y / h * 40; StarAt(c, new(64 + (Noise(i, 6) / 127.5 - 1) * half * .8, y), 3.6, i * 30 + f * 20, White, White, White); } c.Ellipse(new(64, h - 6), 57, 4.4, White); c.Ellipse(new(64, h - 6), 48, 2.6, Blush); } return c;
    }
    static PixelCanvas Column(int k)
    {
        const int w = 64, h = 384; var c = new PixelCanvas(w, h); if (k < 4) { for (int y = 2; y < h - 2; y++) if ((y + k * 7) % 28 < 23) { c.Set(32, y, (y + k * 7) % 28 is > 8 and < 14 ? White : Aqua); if (y > h - 60 && (y + k) % 2 == 0) { c.Set(31, y, Pink); c.Set(33, y, Pink); } } StarAt(c, new(32, h - 12), 8 + k % 2 * 2, k * 18, Hot, Blush, White); return c; }
        int f = k - 4; double[] fat = { 16, 27, 24, 12 }; double top = f == 0 ? 60 : 2; for (int y = 2; y < h - 1; y++) for (int x = 1; x < w - 1; x++) { if (y < top) continue; double v = y / (double)h, half = fat[f] * (.72 + .28 * v) + Math.Sin(y * .11 + k * 2) * 1.6; if (y < top + 26) half *= (y - top) / 26; double d = (x + .5 - 32) / Math.Max(.5, half), e = Math.Abs(d); if (e > 1 || f == 3 && Noise(x / 3, y / 5) > 170) continue; int facet = ((y * 1 + x * 2 - f * 23) % 70 + 140) % 70; c.Set(x, y, e < .36 ? White : e < .58 ? (facet < 9 ? White : GoldC) : e < .82 ? (d < 0 ? Pink : Aqua) : d < 0 ? Hot : Violet); }
        for (int i = 0; i < 7; i++) { double a = 180 + i * 30, l = 24 - Math.Abs(i - 3) * 1.4 - f * 3; Pt p = new(32, h - 3), q = p + Geo.Dir(a, l); c.Line(p, q, White); c.Line(p + new Pt(1, 0), q + new Pt(1, 0), i % 2 == 0 ? GoldC : Pink); } return c;
    }
    // Safe: gold, stars in it.
    static PixelCanvas Panel(int k)
    {
        var c = new PixelCanvas(112, 24); Pt[] edge = { new(8, 9), new(103, 9), new(110, 21), new(1, 21) }; for (int i = 0; i < 4; i++) for (int j = 0; j < 2; j++) c.Line(edge[i] + new Pt(0, j), edge[(i + 1) % 4] + new Pt(0, j), j == 0 ? Cream : GoldC);
        double fill = k < 4 ? new[] { .06, .32, .58, .84 }[k] : 1; for (int y = 11; y < 21; y++) { double l = 8 - (y - 9) * .58 + 2, r = 103 + (y - 9) * .58 - 2, m = 56, half = (r - l) / 2; for (int x = (int)l; x <= r; x++) { double d = Math.Abs(x + .5 - m) / half; if (d > fill) continue; bool front = k < 4 && d > fill - .035; c.Set(x, y, front ? White : k >= 6 ? (d < .7 ? White : Cream) : k >= 4 ? ((x + y + k * 6) % 26 < 5 ? White : GoldC) : (x + y) % 2 == 0 ? GoldC.WithAlpha(210) : Amber.WithAlpha(210)); } }
        for (int i = 0; i < 5; i++) { double x = 16 + i * 20, d = Math.Abs(x - 56) / 52; if (d <= fill || k >= 4) { Pt m = new(x, 16); for (int y = -4; y <= 4; y++) for (int z = -6; z <= 6; z++) { double a = Math.Abs(z) / 1.5, b = Math.Abs(y); if (a + b < 3.3 && (a < 1 || b < 1.1)) c.Set((int)x + z, 16 + y, k >= 6 ? GoldC : White); } } }
        if (k >= 6) for (int i = 0; i < 16; i++) { int x = 6 + i * 7 - k % 2 * 2, l = 3 + Noise(i, k) / 42; for (int y = 0; y < l; y++) c.Set(x, 8 - y, y > l - 3 ? GoldC : White); } return c;
    }
    static PixelCanvas Cone(int k)
    {
        const int w = 112, h = 384; var c = new PixelCanvas(w, h); for (int y = 1; y < h - 1; y++) { double v = y / (double)h, half = 18 + v * 36; for (int x = 1; x < w - 1; x++) { double d = Math.Abs(x + .5 - 56) / half; if (d > 1) continue; double a = (1 - d * d) * (.18 + v * .34) + (d > .95 ? .16 : 0); int step = (int)(a * 12 + PixelCanvas.Bayer(x, y) * .9); if (step > 0) c.Px[y * w + x] = (d < .4 ? Cream : GoldC).WithAlpha((byte)Math.Min(150, step * 21)); } }
        for (int i = 0; i < 11; i++) { double u = (Noise(i, 4) / 255.0 + k / 4.0 * (1 + i % 2)) % 1, y = h - 16 - u * 330, half = 14 + y / h * 34; Pt p = new(56 + (Noise(i, 6) / 127.5 - 1) * half * .8, y); StarAt(c, p, i % 3 == 0 ? 5 : 3.2, u * 180, i % 2 == 0 ? White : GoldC, Cream, White); } return c;
    }
    /// <summary>The star she conducts from. She sits on the bench at y 68, so her foot line is the lower edge of the picture.</summary>
    internal static PixelCanvas Perch(int k)
    {
        var g = new Fig(192, 96); foreach (int x in new[] { 34, 158 }) for (int y = 0; y < 66; y++) { g.C.Set(x, y, y % 4 < 2 ? Rgba.Hex("C8D0F0") : Rgba.Hex("5A5A90")); g.C.Set(x + 1, y, Rgba.Hex("3A3468")); }
        Pt m = new(96, 52); var chrome = Ramp.Of("1C0A24", "5A3CB0", "A0A8F0", "E8F4FF", "FFFFFF"); g.Add(Mat.Metal, Ink, t => { var s = Star5(m, 48, 0, .5); for (int i = 0; i < 10; i++) t.C.Poly(new[] { m, s[i], s[(i + 1) % 10] }, i % 2 == 0 ? Rgba.Hex("8A2CC8") : Rgba.Hex("5A1CA0")); }); var rim = Star5(m, 44, 0, .5);
        for (int i = 0; i < 10; i++) { Pt a = rim[i], b = rim[(i + 1) % 10]; int n = 4; for (int j = 0; j < n; j++) { Pt p = Geo.Mix(a, b, (j + .5) / n); bool lit = (i * n + j + k) % 4 < 2; g.C.Ellipse(p, 1.9, 1.9, lit ? GoldC : Amber); if (lit) g.C.Ellipse(p, 1, 1, White); } }
        // bench
        g.Add(Mat.Metal, Ink, t => t.Shape(new Pt[] { new(24, 69), new(168, 69), new(162, 77), new(30, 77) }).Form(chrome, 1, 2, 1)); g.Add(Mat.Cloth, Ink, t => { t.Shape(new Pt[] { new(48, 68), new(144, 68), new(146, 72), new(46, 72) }).Form(Plume, 1, 1); for (int x = 56; x < 140; x += 12) t.Dot(new(x, 70), GoldC); }); for (int i = 0; i < 9; i++) { Pt p = new(38 + i * 14.5, 82 + Math.Sin(i * .9 + k * 1.57) * 1.4); g.C.Line(new(p.X, 77), p, Rgba.Hex("5A5A90")); StarAt(g.C, p + new Pt(0, 4), 4.4, k * 12 - 18, (i + k) % 2 == 0 ? Hot : Blue, White, White); } return g.C;
    }
    static PixelCanvas FloorStar(int k)
    {
        var c = new PixelCanvas(32, 32); Pt m = new(16, 17); double rot = k * 18; c.Poly(Star5(m, 14, rot, .5), Hot); c.Poly(Star5(m, 10.4, rot, .5), Pink); c.Poly(Star5(m, 6, rot, .5), White); c.Outline(Ink); for (int i = 0; i < 4; i++) { int y = 26 - i * 5, l = 3 + (i + k) % 3 * 2; for (int x = 0; x < l; x++) if (c.Get(x + 1, y).A == 0) c.Set(x + 1, y, x > l / 2 ? White : Purple); } return c;
    }
    // Flat on the floor: her mark, so it is pink with a dark heart, never gold.
    static PixelCanvas Target(int k)
    {
        var c = new PixelCanvas(64, 24); double p = new[] { 1, .92, .84, .92 }[k]; for (int i = 0; i < 48; i++) { double a = i * 7.5 + k * 7.5; if (i % 6 == 5) continue; for (double s = 0; s < 7; s += .8) { Pt q = new(32 + Math.Cos((a + s) / 57.3) * 29.5, 12 + Math.Sin((a + s) / 57.3) * 10); c.Set((int)q.X, (int)q.Y, i % 6 < 2 ? White : Hot); } } Pt F(Pt q) => new(32 + q.X * p, 12 + q.Y * .36 * p); foreach (var (r, col) in new[] { (25.0, Hot), (19, Pink), (11, White) }) c.Poly(Star5(new(0, 0), r, 0, .45).Select(F).ToArray(), col); return c;
    }
    /// <summary>Where she comes down after her leap: a star that lies on the floor and grows to the size of the blow, under a beam from above. Frames 0 to 9 grow, 10 to 13 are locked and filled.</summary>
    static PixelCanvas NovaMark(int k)
    {
        const int w = 240, h = 400, floor = 356; var c = new PixelCanvas(w, h); bool locked = k >= 10; int f = k - 10; double r = locked ? 112 : 30 + k * 8.6; Pt m = new(120, floor);
        double foot = r * (locked ? .5 : .42), top = locked ? 20 : 8;
        for (int y = 1; y < floor; y++)
        {
            double v = y / (double)floor, half = top + (foot - top) * v; for (int x = 1; x < w - 1; x++)
            {
                double d = Math.Abs(x + .5 - 120), px = half - d; if (px < 0) continue;
                if (!locked) { if (px < 2.2 && (y - k * 9 + 900) % 30 < 22) c.Set(x, y, (y - k * 9 + 900) % 30 is > 8 and < 14 ? White : Hot); else if (px >= 2.2) c.Px[y * w + x] = Pink.WithAlpha((byte)(26 + v * 44)); continue; }
                if (px < 4) { c.Set(x, y, px < 2 ? White : Hot); continue; }
                // arrows of light run down inside the beam
                bool arrow = ((y + (int)(d * .8) - f * 14) % 56 + 56) % 56 < 12; c.Px[y * w + x] = arrow ? White.WithAlpha(215) : (d < half * .4 ? Blush : Pink).WithAlpha((byte)(95 + v * 60));
            }
        }
        Pt Flat(Pt q) => new(120 + (q.X - 120), floor + (q.Y - floor) * .34); List<Pt> S(double size) => Star5(m, size, 0, .52).Select(Flat).ToList();
        if (locked) { c.Poly(S(r), f % 2 == 0 ? White : Hot); c.Poly(S(r * .93), f % 2 == 0 ? Hot : White); c.Poly(S(r * .84), Hot); c.Poly(S(r * .6), Pink); c.Poly(S(r * .38), White); }
        else { c.Poly(S(r), Ink); c.Poly(S(r * .95), k % 2 == 0 ? White : Pink); c.Poly(S(r * .84), Hot); c.Poly(S(r * .7), Rgba.Hex("5A1060")); c.Poly(S(r * .3), White); }
        return c;
    }
    /// <summary>The stars that count who kicks when: gold is the next one, the small dark one has to wait.</summary>
    static PixelCanvas Count(int k)
    {
        var c = new PixelCanvas(28, 28); Pt m = new(14, 14.5); if (k == 0) { c.Poly(Star5(m, 12, 0, .52), GoldC); c.Poly(Star5(m, 7, 0, .52), Cream); } else { c.Poly(Star5(m, 9.5, 0, .52), Rgba.Hex("B9AEEC")); c.Poly(Star5(m, 5.5, 0, .52), Rgba.Hex("4A3A80")); } c.Outline(Ink); return c;
    }
}

using ForgeCore;
using static CharacterForge.OwlLook;
namespace CharacterForge;

/// <summary>What Emo Owl throws and leaves in the air: quills, moths, moon cuts, his ghost, the dark. A warning is one thin quiet line; danger is wide with a white heart.</summary>
public static class OwlStrips
{
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static double Smooth(double x, int seed) { int i = (int)Math.Floor(x); double u = x - i; u = u * u * (3 - 2 * u); return (Noise(i, seed) * (1 - u) + Noise(i + 1, seed) * u) / 255; }

    public static void Save(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "owl", "fx"); Directory.CreateDirectory(dir);
        Parallel.ForEach(All(), a =>
        {
            var f = Enumerable.Range(0, a.n).Select(a.draw).ToList(); PixelCanvas.Strip(f).SavePng(Path.Combine(dir, a.id + ".png")); File.WriteAllText(Path.Combine(dir, a.id + ".anims.json"), Props.Json(a.id, a.w, a.h, a.h / 2, a.fps, a.n)); Look(a.w, a.h, f).SavePng(Path.Combine(prev, $"{a.id}_look.png"));
        });
    }
    public static (string id, int w, int h, int n, int fps, Func<int, PixelCanvas> draw)[] All() => new (string, int, int, int, int, Func<int, PixelCanvas>)[]
    {
        ("owl_quill", 40, 16, 4, 14, Quill), ("owl_moth", 32, 32, 4, 14, Moth), ("owl_arc_h", 960, 64, 8, 14, k => Arc(k, false)), ("owl_arc_v", 64, 384, 8, 14, k => Arc(k, true)),
        ("owl_ghost", 192, 160, 8, 14, Ghost), ("owl_dark", 192, 384, 8, 14, Dark), ("owl_shade", 128, 24, 4, 10, Shade), ("owl_page", 32, 32, 4, 10, Page)
    };
    /// <summary>The frames on both of his backgrounds, enlarged.</summary>
    public static PixelCanvas Look(int w, int h, List<PixelCanvas> f)
    {
        int up = w > 400 ? 2 : w > 60 ? 2 : 8, cols = w > 400 ? 1 : f.Count, rows = (f.Count + cols - 1) / cols; var o = new PixelCanvas((w + 4) * cols, (h + 4) * rows); for (int i = 0; i < f.Count; i++) { var t = new PixelCanvas(w + 4, h + 4); t.Fill(i % 2 == 0 ? Dusk : Night); t.Blit(f[i], 2, 2); o.Blit(t, i % cols * (w + 4), i / cols * (h + 4)); } return o.Upscale(up);
    }

    // ---- small things that fly ---------------------------------------------------------------------------------------
    /// <summary>A feather as sharp as a pen, point to the right, with a drop of light on the nib.</summary>
    static PixelCanvas Quill(int k)
    {
        var c = new PixelCanvas(40, 16); double w = new[] { 0, 1, 0, -1 }[k];
        for (int x = 2; x < 30; x++) { double u = (x - 2) / 28.0, h = 5.2 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, u * .82 + .14)), .8), mid = 8 + w * (1 - u) * 1.2; for (int y = 1; y < 15; y++) { double d = y + .5 - mid; if (Math.Abs(d) > h) continue; if ((x + (int)Math.Abs(d) + k) % 8 == 0 && Math.Abs(d) > 1.6) continue; c.Set(x, y, Math.Abs(d) > h - 1.1 ? (d < 0 ? Moon : Violet) : d < 0 ? Violet : Deep); } }
        c.Line(new(3, 8 + w), new(30, 8), White); c.Poly(new Pt[] { new(28, 6), new(38, 8), new(28, 10.4) }, Moon); c.Line(new(30, 8), new(38, 8), White); c.Outline(Ink); return c;
    }
    static PixelCanvas Moth(int k)
    {
        var c = new PixelCanvas(32, 32); Rgba wing = Rgba.Hex("E8DFC8"), dust = Rgba.Hex("B8A98C"), dark = Rgba.Hex("6E5E50"); double up = new[] { -7.0, -2, 6, 1 }[k], span = new[] { 9.0, 13, 10, 13 }[k];
        foreach (int s in new[] { -1, 1 }) { Pt P(double x, double y) => new(16 + s * x, 16 + y); c.Poly(new[] { P(0, 1), P(span * .7, 5 + up * .3), P(span * .6, 10 + up * .1), P(2, 7) }, dust); c.Poly(new[] { P(0, -3), P(span * .7, -5 + up), P(span, up - 1), P(span * .75, 4 + up * .5), P(1, 4) }, wing); c.Line(P(1, -2), P(span * .8, -3 + up), White); c.Ellipse(P(span * .62, up * .7), 2, 2, dark); c.Set((int)P(span * .62, 0).X, (int)(16 + up * .7), Violet); }
        c.Ellipse(new(16, 17), 2.2, 5.4, dark); c.Ellipse(new(15.6, 15), 1.6, 2.6, dust); c.Set(14, 12, Violet); c.Set(17, 12, Violet); c.Line(new(15, 11), new(12, 7), wing); c.Line(new(17, 11), new(20, 7), wing); c.Outline(Rgba.Hex("241C28")); for (int i = 0; i < 4; i++) c.Set(5 + Noise(i, k) * 22 / 255, 25 + Noise(i, k + 9) * 5 / 255, wing); return c;
    }
    static PixelCanvas Page(int k)
    {
        var c = new PixelCanvas(32, 32); double[] deg = { -14, 20, 62, 24 }, wide = { 9, 6.5, 9, 4 }; Pt P(double x, double y) => new Pt(16, 16) + new Pt(x * wide[k] / 9, y).Rotate(deg[k]); var v = new[] { P(-9, -10), P(6, -11), P(8, -8), P(9, 0), P(8, 9), P(4, 8), P(1, 11), P(-3, 9), P(-8, 11), P(-9.5, 2) }; c.Poly(v, Moon); c.Poly(v.Select(q => q - new Pt(1, 1)).ToArray(), (x, y) => c.Get(x, y).A > 0 ? White : Rgba.Clear);
        for (int j = 0; j < 5; j++) for (double x = -6; x < 5 - j % 2 * 3; x += .6) if (Noise((int)(x * 2 + 40), j) > 60) { Pt q = P(x, -6 + j * 3.2 + Math.Sin(x * 2.4) * .5); if (c.Get((int)q.X, (int)q.Y).A > 0) c.Set((int)q.X, (int)q.Y, j == 4 ? Plum : Slate); } c.Outline(Ink); return c;
    }
    /// <summary>His shadow on the floor, wings and all. That is all one sees of him.</summary>
    static PixelCanvas Shade(int k)
    {
        var c = new PixelCanvas(128, 24); double flap = new[] { 1, .92, .84, .92 }[k]; for (int y = 0; y < 24; y++) for (int x = 0; x < 128; x++) { double dx = Math.Abs(x + .5 - 64), u = dx / (60 * flap), v = (y + .5 - 12) / 9; if (u > 1) continue; double wing = .5 * Math.Pow(1 - u, .45), finger = u > .3 && (int)(dx / 5) % 2 == 0 ? .3 : 0, top = dx < 9 ? -1 + (dx is > 3 and < 7 ? -.2 : 0) : -wing * .7, low = dx < 9 ? 1.1 - dx * .05 : wing * .8 + finger; if (v < top || v > low) continue; double e = Math.Min(v - top, low - v); c.Px[y * 128 + x] = e < .16 ? Violet.WithAlpha(200) : e < .3 ? Deep.WithAlpha(170) : Abyss.WithAlpha(170); }
        return c;
    }

    // ---- the bleeding moon --------------------------------------------------------------------------------------------------
    /// <summary>One cut across the whole room. 0-3 a trembling hair of light, 4-7 the crescent: opens, stands, bleeds, dies.</summary>
    static PixelCanvas Arc(int k, bool up)
    {
        int len = up ? 384 : 960, wide = 64; var c = new PixelCanvas(up ? 64 : 960, up ? 384 : 64); void Put(int a, int b, Rgba q) { if (b < 1 || b > wide - 2 || a < 1 || a > len - 2) return; if (up) c.Set(b, a, q); else c.Set(a, b, q); }
        double Mid(double u) => 38 - 20 * Math.Sin(Math.PI * u);
        if (k < 4) { for (int a = 4; a < len - 4; a++) { double u = a / (double)len, y = Mid(u) + Math.Sin(a * .16 + k * 1.7) * .9 * Math.Sin(Math.PI * u); bool gap = (a + k * 9) % 34 < 4; if (gap) continue; Put(a, (int)y, a % 34 is > 14 and < 24 ? White : BloodHi); if (k % 2 == 1 || a % 3 == 0) Put(a, (int)y + 1, Blood); } for (int i = 0; i < 7; i++) { int a = (int)(len * (i + .5 + k * .12) / 7.4), y = (int)Mid(a / (double)len); for (int s = -2; s <= 2; s++) { Put(a + s, y, White); Put(a, y + s, White); } } return c; }
        int f = k - 4; double[] fat = { 24, 20, 13, 6 }; for (int a = 2; a < len - 2; a++)
        {
            double u = a / (double)len, m = Mid(u), h = fat[f] * Math.Pow(Math.Sin(Math.PI * u), .55), torn = (Smooth(a / 9.0, 3) - .5) * h * .28; for (int b = 1; b < wide - 1; b++)
            { double d = b + .5 - m; double t = d < 0 ? -d / Math.Max(1, h * .32) : d / Math.Max(1, h + torn); if (t > 1) continue; if (f == 3 && Noise(a / 4, b / 2) > 150) continue; Put(a, b, d < 0 ? t > .6 ? BloodHi : White : t < .24 ? (f < 2 ? White : Moon) : t < .42 ? Moon : t < .66 ? BloodHi : t < .88 ? Blood : Rgba.Hex("6A1030")); }
        }
        for (int i = 0; i < len / 22; i++) { int a = 10 + i * 22 + Noise(i, 5) / 20; double u = a / (double)len, y = Mid(u) + fat[f] * Math.Pow(Math.Sin(Math.PI * u), .55) * .8; int l = 3 + f * 4 + Noise(i, 7) / 32; for (int j = 0; j < l; j++) if (up) { Put(a + j, (int)y + 1, j > l - 3 ? BloodHi : Blood); } else { Put(a, (int)y + j, j > l - 3 ? BloodHi : Blood); if (j > l - 3) Put(a + 1, (int)y + j, Blood); } }
        return c;
    }

    // ---- what hangs in the air after goodbye --------------------------------------------------------------------------------------
    /// <summary>Two lines of feathers in an X that fall late: 0-3 they hang, 4-7 they cut.</summary>
    static PixelCanvas Ghost(int k)
    {
        var c = new PixelCanvas(192, 160); Pt m = new(96, 80);
        foreach (int s in new[] { -1, 1 })
        {
            Pt a = new(18, s < 0 ? 142 : 18), b = new(174, s < 0 ? 18 : 142), d = b - a, bow = new(0, s * 9); Pt At(double u) => a + d * u + bow * Math.Sin(Math.PI * u); double dir = Geo.Ang(a, b);
            if (k < 4) { for (int i = 0; i < 9; i++) { double u = (i + .5) / 9; Pt p = At(u) + new Pt(Math.Sin(i * 2 + k * 1.57), Math.Cos(i * 3 + k * 1.57)) * 1.4; Plume(c, p, dir + Math.Sin(i + k * 1.57) * 12, 17, k == 3); } continue; }
            int f = k - 4; double fat = new[] { 11.0, 9, 5, 2 }[f]; for (double u = 0; u <= 1; u += .002) { Pt p = At(u), n = new Pt(-d.Y, d.X) * (1 / d.Length); double h = fat * Math.Pow(Math.Sin(Math.PI * u), .7); for (double q = -h; q <= h; q += .5) { double e = Math.Abs(q) / Math.Max(.5, h); if (f == 3 && Noise((int)(u * 60), (int)q) > 140) continue; Pt z = p + n * q; Rgba col = e < .36 ? White : e < .6 ? Moon : e < .84 ? Violet : Deep; if (c.Get((int)z.X, (int)z.Y) != White) c.Set((int)z.X, (int)z.Y, col); } }
            for (int i = 0; i < 10; i++) { double u = (i + .5) / 10; Pt p = At(u) + Geo.Dir(dir + (i % 2 == 0 ? 90 : -90), 8 + f * 7); if (p.X is > 12 and < 180 && p.Y is > 12 and < 148) Plume(c, p, dir + i * 40 + f * 25, 10, true); }
        }
        if (k is 4 or 5) { int r = k == 4 ? 14 : 8; for (int i = -r; i <= r; i++) { c.Set((int)m.X + i, (int)m.Y, White); c.Set((int)m.X, (int)m.Y + i, White); if (Math.Abs(i) < r / 2) { c.Set((int)m.X + i, (int)m.Y + i, White); c.Set((int)m.X + i, (int)m.Y - i, White); } } }
        return c;
    }
    static void Plume(PixelCanvas c, Pt at, double deg, double len, bool lit)
    { Pt u = Geo.Dir(deg), n = new(-u.Y, u.X); Rgba body = lit ? Violet : Haze, edge = lit ? White : Rgba.Hex("9C88E0"), dark = lit ? Deep : Rgba.Hex("3A2A78"); for (double t = -.5; t <= .5; t += .4 / len) { double h = len * .19 * Math.Sqrt(Math.Max(0, 1 - 4 * t * t)); for (double s = -h; s <= h; s += .5) { Pt p = at + u * (t * len) + n * s; c.Set((int)p.X, (int)p.Y, s < -h + 1 ? edge : s > h - 1 ? dark : body); } } c.Line(at - u * (len * .62), at + u * (len * .4), edge); }

    // ---- lights out -----------------------------------------------------------------------------------------------------------------------
    /// <summary>A column of darkness. 0-3 it comes down like a curtain with a bright hem, 4-7 it is shut and full of cuts. Funky can be seen through it.</summary>
    static PixelCanvas Dark(int k)
    {
        const int w = 192, h = 384; var c = new PixelCanvas(w, h); double down = k < 4 ? new[] { .3, .6, .86, 1 }[k] * h : h; byte veil = (byte)(k < 4 ? 118 : new[] { 165, 165, 140, 90 }[k - 4]);
        for (int x = 2; x < w - 2; x++)
        {
            double fold = .5 + .5 * Math.Sin(x * .21 + Math.Sin(x * .05) * 2), hem = k >= 3 ? h - 2 : Math.Min(h - 2, down - 10 + fold * 9 + Smooth(x / 6.0 + k * 3, 4) * 8); int side = Math.Min(x - 2, w - 3 - x); for (int y = 2; y < hem; y++)
            {
                bool border = side < 3, inner = side < 7 && PixelCanvas.Bayer(x, y) > side / 8.0, edge = y > hem - 3 && hem < h - 3; Rgba q = border ? (side == 0 || (y / 5 + k) % 6 == 0 ? Moon : Violet) : edge ? (y > hem - 2 ? Moon : Violet) : inner ? Deep.WithAlpha(200) : (fold > .72 ? Raven : fold < .2 ? Abyss : Night).WithAlpha(veil); c.Px[y * w + x] = q;
            }
        }
        if (k < 4) { for (int i = 0; i < 10; i++) { double y = (Noise(i, 2) / 255.0 + k * .11) % 1 * down * .9; Plume(c, new(14 + i * 18, Math.Max(12, y)), 70 + i * 47 + k * 20, 11, false); } return c; }
        int f = k - 4; for (int i = 0; i < 9; i++)
        {
            Pt m = new(96 + (Noise(i, f + 20) - 128) * .22, 26 + i * 41); double a = (i % 2 == 0 ? -1 : 1) * (18 + Noise(i, f + 30) / 7.0), l = 62 + Noise(i, f + 40) / 14.0, fat = new[] { 6.0, 5, 3, 1.4 }[f]; Pt u = Geo.Dir(a), n = new(-u.Y, u.X); for (double t = -1; t <= 1; t += .008) { double b = fat * (1 - t * t); Pt p = m + u * (t * l) + n * (t * t * 9); for (double s = -b; s <= b; s += .5) { Pt z = p + n * s; if (z.X > 5 && z.X < w - 6 && z.Y > 3 && z.Y < h - 4) c.Px[(int)z.Y * w + (int)z.X] = Math.Abs(s) < b * .4 ? White : Math.Abs(s) < b * .7 ? Moon : Violet; } }
        }
        return c;
    }
}

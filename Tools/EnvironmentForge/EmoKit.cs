using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Shared hand of the six Emo Owl places: black slate, pointed arches, wax, handwriting nobody can read.
/// The lane (y 0 to 4) is mist in a cool mid tone, so that a black owl and a teal monkey both stand out from it.
/// Blood Moon red is for the roof, the spire and the eclipse only; every other place is violet, slate and candle light.
/// </summary>
public static class Emo
{
    public static readonly Rgba Ink = C("0B0B12"), Night = C("1A1626"), Raven = C("2B2240"), Dusk = C("423359"), Plum = C("6B4C7F"), Violet = C("A78BFF"), Moon = C("D8D4E6"), Mist = C("8A92A6"), Blood = C("C2183A"), Rose = C("E8506A"), Lip = C("BDB8D6"), LipLow = C("625E82"), Lane = C("4C4C6C");
    public static readonly Rgba[] Slate = Ramp("0B0B12 14131E 1F1E2E 2E2E44 40425C 585C78 7A8099 A6ACC0 D8D4E6");
    public static readonly Rgba[] Haze = Ramp("0B0B12 15121F 221B34 33284C 473A64 5E4E80 7F6CA4 A898C8 D8D4E6");
    public static readonly Rgba[] Red = Ramp("12060E 260A18 470F24 72152E 9C1834 C2183A D6405A E8748A F6C4CC");
    public static readonly Rgba[] Wax = Ramp("2A1614 57301F 8E5426 C88838 F0B85A FBE09A FFF8DC");
    public static readonly Rgba[] Timber = Ramp("0C0A12 18131C 281F2A 3C2F38 554248 74605A 9C8872");
    public static readonly Rgba[] Bronze = Ramp("0F0C12 211A22 3A2E34 5A4A46 82705E B09C80 E6DCC0");
    public static readonly Rgba[] Paper = Ramp("37313F 5C5460 877D84 B4AAA6 D8CEBE EFE8DA");
    public static readonly Rgba[] Iron = Ramp("0B0B12 171822 262834 3A3F4F 565C70 7C8498 AEB4C6");

    public static int X(double w) => Location.X(w);
    public static int Y(double w) => Location.Y(w);
    public static double Frac(double v) => v - Math.Floor(v);
    public static int Wrap(int a, int m) => ((a % m) + m) % m;
    public static double Soft(double a, double b, double v) { v = Math.Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }

    // ---------- stone ----------
    /// <summary>Dressed blocks in courses: bevelled, stained, a few pushed back.</summary>
    public static Rgba Blocks(int x, int y, double tone, int seed, Rgba[] m = null, int bw = 34, int bh = 16)
    {
        m ??= Slate; int row = (int)Math.Floor(y / (double)bh), b = Wrap(y, bh), wide = bw + (int)(Hash(row, 1, seed) * bw * .4), off = (int)(Hash(row, 2, seed) * wide), i = (int)Math.Floor((x + off) / (double)wide), a = Wrap(x + off, wide);
        double t = tone + (Hash(i, row, seed) - .5) * .13 + (Fbm(x / 26.0, y / 20.0, seed + 3, 3) - .5) * .26; if (a == 0 || b == 0) t -= .2; else if (b == 1) t += .1; else if (a == 1) t += .05; else if (b == bh - 1 || a == wide - 1) t -= .07;
        return Pick(m, t, x, y, .45);
    }
    /// <summary>Signed distance to a pointed opening. dy is measured from the spring line, negative above it. point 0 is a round arch, 1 a steep one.</summary>
    public static double Arch(double dx, double dy, double hw, double point = 1) { dx = Math.Abs(dx); if (dy >= 0) return dx - hw; double k = hw * point; return Math.Sqrt((dx + k) * (dx + k) + dy * dy) - hw - k; }
    public static double Rise(double hw, double point = 1) => hw * Math.Sqrt(1 + 2 * point);

    /// <summary>Pier made of thin shafts, with capital and base. lit: side the light comes from.</summary>
    public static void Pier(PixelCanvas c, double cx, int top, int foot, int hw, double tone, int lit, Rgba[] m = null, int cap = 14, int seed = 1)
    {
        m ??= Slate; c.Shade((int)cx - hw, top, (int)cx + hw - 1, foot - 1, (x, y) => { double u = (x + .5 - cx) / hw, s = Frac((u + 1) * 1.5), t = tone + Math.Sin(s * Math.PI) * .2 - .1 + u * lit * .14 - (s < .1 || s > .92 ? .16 : 0) + (Fbm(x / 7.0, y / 30.0, seed, 2) - .5) * .14; return Pick(m, t, x, y, .4); });
        void Ring(int y, int h, int w, double add) => c.Shade((int)cx - w, y, (int)cx + w - 1, y + h - 1, (x, yy) => Pick(m, tone + add + (x - cx) / w * lit * .16 - (yy - y) / (double)h * .22, x, yy, .3));
        if (cap > 0) { Ring(top, 4, hw + 6, .28); Ring(top + 4, cap - 6, hw + 3, .1); for (int k = -2; k <= 2; k++) c.Ellipse(new(cx + k * hw * .5, top + cap * .6), hw * .26, cap * .34, (u, v) => Pick(m, tone + .16 - v * .2 - Math.Abs(u) * .1, (int)(cx + u * 9), top + (int)(v * 5), 0)); Ring(top + cap - 3, 3, hw + 4, .2); }
        Ring(foot - 14, 4, hw + 3, .2); Ring(foot - 10, 10, hw + 6, .12);
    }
    /// <summary>Thin spire with crockets and a finial.</summary>
    public static void Pinnacle(PixelCanvas c, double cx, int foot, double hw, int h, Func<double, int, int, Rgba> shade)
    {
        int body = (int)(h * .4), top = foot - h; for (int y = top; y < foot; y++) { double w = y >= foot - body ? hw : Math.Max(.6, hw * 1.05 * (y - top) / (h - body)); for (int x = (int)Math.Floor(cx - w); x < cx + w; x++) c.Set(x, y, shade((x + .5 - cx) / Math.Max(1, w), x, y)); }
        for (int s = -1; s <= 1; s += 2) c.Poly(new Pt[] { new(cx - hw * 1.3, foot - body + 2), new(cx, foot - body - hw * 2.2), new(cx + hw * 1.3, foot - body + 2) }, (x, y) => shade(s * .3, x, y));
        for (int k = 1; k < 6; k++) { int y = top + (h - body) * k / 6; double w = hw * (y - top) / (h - body); foreach (int g in new[] { -1, 1 }) c.Rect((int)(cx + g * (w + 1)) - (g < 0 ? 1 : 0), y, 2, 2, shade(g, (int)cx, y)); } c.Rect((int)cx - 2, top - 2, 4, 2, shade(-.5, (int)cx, top)); c.Rect((int)cx, top - 6, 1, 6, shade(-.5, (int)cx, top));
    }
    /// <summary>Bell tower with tall open lancets. lit: side of the moon. The openings show what lies behind the picture.</summary>
    public static void Tower(PixelCanvas c, double cx, int foot, int hw, int h, Rgba[] m, int lit, int seed, double spire = .42)
    {
        int top = foot - h, roof = (int)(h * spire); Rgba S(double u, int x, int y) => Pick(m, .34 + u * lit * .34 + (Hash(x / 5, y / 5, seed) - .5) * .07 + (u * lit > .9 ? .3 : 0), x, y, .5);
        for (int y = top; y < top + roof; y++) { double w = (hw - 6) * Math.Pow((y - top) / (double)roof, 1.12); for (int x = (int)(cx - w); x < cx + w; x++) { double u = (x + .5 - cx) / Math.Max(1, w); int band = Wrap(y - top, 11); c.Set(x, y, Pick(m, .28 + u * lit * .34 + (band == 0 ? -.14 : 0) + (Math.Abs(u) < .06 ? .14 : 0), x, y, .5)); } if (Wrap(y - top, 16) == 8 && w > 4) foreach (int g in new[] { -1, 1 }) c.Rect((int)(cx + g * w) - 1, y - 2, 3, 3, S(g, (int)cx, y)); }
        c.Rect((int)cx, top - 9, 1, 10, m[^3]); c.Ellipse(new(cx, top - 14), 6, 6, (u, v) => (u - .4) * (u - .4) + (v + .3) * (v + .3) > .62 ? m[^3] : Rgba.Clear); int y0 = top + roof; int oh = (int)((h - roof) * .46), gap = hw / 2;
        c.Shade((int)cx - hw, y0, (int)cx + hw - 1, foot, (x, y) =>
        {
            double u = (x + .5 - cx) / hw; int b = y - y0; foreach (int g in new[] { -1, 1 }) { double a = Arch(x + .5 - cx - g * gap, b - oh * .42, hw * .23); if (b < oh && a < 0) return a > -2 ? Pick(m, .12, x, y) : b > oh * .4 && Wrap(b, 9) < 3 ? Pick(m, .2, x, y) : Rgba.Clear; if (b < oh + 3 && a < 2.4) return S(g * -.2 + .5 * lit, x, y); }
            double t = .32 + u * lit * .26 + (Hash((x + b / 7 * 5) / 11, b / 7, seed) - .5) * .09; if (b < 3 || Math.Abs(b - oh - 8) < 2 || Math.Abs(b - oh - 52) < 2) t += .2; if (Math.Abs(b - oh - 11) < 1 || b == 4) t -= .2; if (Math.Abs(u) > .8) t += (u * lit > 0 ? .16 : -.12); if (b > oh + 18 && b < oh + 44 && Wrap(x - (int)cx + 100, 14) is > 4 and < 10) t -= .2; return Pick(m, t, x, y, .5);
        });
        foreach (int g in new[] { -1, 1 }) Pinnacle(c, cx + g * (hw - 4), y0 + 4, 5, 46, (u, x, y) => S(u * .8, x, y));
    }
    /// <summary>Low wall of pointed openings that runs behind the lane.</summary>
    public static void Balustrade(PixelCanvas c, int x0, int x1, int top, int foot, double tone, int seed, Func<int, bool> gone = null, int step = 30)
    {
        int hh = foot - top; c.Shade(x0, top - 5, x1, foot - 1, (x, y) =>
        {
            if (gone != null && gone(x) && y < foot - 5 - Noise(x / 5.0, 2, seed) * hh * .5) return Rgba.Clear; int b = y - top; if (b < 0) return Pick(Slate, tone + (b == -5 ? .26 : .1) + (Hash(x / 46, 1, seed) - .5) * .07 - (Wrap(x, 46) == 0 ? .2 : 0), x, y, .4); if (b < 3) return Pick(Slate, tone - .2, x, y); if (y > foot - 7) return Pick(Slate, tone + (y == foot - 7 ? .16 : -.02), x, y, .4);
            double dx = Wrap(x, step) - step / 2.0 + .5, a = Arch(dx, b - hh * .42, step * .33, .8); if (a < 0) return Rgba.Clear; return Pick(Slate, tone + (a < 1.6 ? .12 : 0) + (dx < 0 ? .05 : -.05) + (Fbm(x / 9.0, y / 9.0, seed, 2) - .5) * .14, x, y, .4);
        });
    }

    // ---------- glass ----------
    /// <summary>What the windows show: 0 crescent moon, 1 feather, 2 moth, 3 full moon with a feather. s is the half size.</summary>
    public static int Motif(int kind, double x, double y, double s)
    {
        x /= s; y /= s; if (kind == 0) { double d = Math.Sqrt(x * x + y * y), e = Math.Sqrt((x - .42) * (x - .42) + (y + .12) * (y + .12)); return d < .95 && e > .78 ? 1 : 0; }
        if (kind == 1 || kind == 3) { Pt q = new Pt(x, y).Rotate(-24); double w = .3 * Math.Sqrt(Math.Max(0, 1 - q.Y * q.Y)) * (q.Y > .5 ? 1.5 - q.Y : 1); if (Math.Abs(q.X) < .035 && q.Y is > -1 and < 1.25) return 3; if (Math.Abs(q.X) < w) return Frac(q.Y * 3.2 + Math.Abs(q.X) * 2.2) < .16 ? 3 : q.X < 0 ? 1 : 2; return kind == 3 && x * x + y * y < .62 ? 4 : 0; }
        double ax = Math.Abs(x); if (ax < .08 && y is > -.5 and < .6) return 3; bool In(double cx, double cy, double rx, double ry, double deg) { Pt q = new Pt(ax - cx, y - cy).Rotate(deg); return q.X * q.X / rx / rx + q.Y * q.Y / ry / ry < 1; } if (In(.5, -.26, .54, .3, 28)) return In(.6, -.3, .13, .13, 0) ? 4 : 1; return In(.36, .32, .36, .24, -38) ? 2 : ax is > .04 and < .4 && Math.Abs(y + .5 + ax * .9) < .05 ? 3 : 0;
    }
    static readonly Rgba[] Pane = Ramp("2E2A62 3A3F86 4E3C8E 6448A8 41609A 7A62C4 5A86B4 8E7AD8"), Bright = Ramp("D8D4E6 A78BFF 14121E F2EAD0");
    /// <summary>Pieces of colored glass in lead. light 0..1.</summary>
    public static Rgba Stained(int x, int y, double mx, double my, double s, int kind, int seed, double light, Rgba[] pane = null)
    {
        pane ??= Pane; int m = Motif(kind, x + .5 - mx, y + .5 - my, s); if (m != Motif(kind, x + 1.5 - mx, y + .5 - my, s) || m != Motif(kind, x + .5 - mx, y + 1.5 - my, s)) return C("0D0B16");
        double glow = light * (.62 + .5 * Math.Max(0, 1 - Math.Sqrt((x - mx) * (x - mx) + (y - my) * (y - my)) / (s * 3))) + (Noise(x / 5.0, y / 5.0, seed) - .5) * .16; if (m > 0) return Rgba.Lerp(Ink, Bright[m - 1], Math.Clamp(Rust.Step(glow * 1.15, x, y, 8), 0, 1));
        double size = 12, gx = x / size, gy = y / size; int cx = (int)Math.Floor(gx), cy = (int)Math.Floor(gy); double d1 = 9, d2 = 9; int id = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { double px = cx + i + Hash(cx + i, cy + j, seed), py = cy + j + Hash(cx + i, cy + j, seed + 1), d = (px - gx) * (px - gx) + (py - gy) * (py - gy); if (d < d1) { d2 = d1; d1 = d; id = (cx + i) * 31 + (cy + j) * 17; } else if (d < d2) d2 = d; }
        if (Math.Sqrt(d2) - Math.Sqrt(d1) < .1) return C("0D0B16"); return Rgba.Lerp(Ink, pane[(int)(Hash(id, 3, seed) * pane.Length)], Math.Clamp(Rust.Step(glow, x, y, 8), 0, 1));
    }
    /// <summary>Tall window with a stone frame, one mullion and a round light in its head.</summary>
    public static void Window(PixelCanvas c, double cx, int spring, int foot, int hw, int kind, int seed, double light, double tone, Rgba[] m = null)
    {
        m ??= Slate; int rise = (int)Rise(hw), my = spring - (int)(hw * .28); double r = hw * .66; c.Shade((int)cx - hw - 9, spring - rise - 14, (int)cx + hw + 9, foot + 7, (x, y) =>
        {
            double dx = x + .5 - cx, a = Arch(dx, y + .5 - spring, hw); if (y >= foot) return Math.Abs(dx) < hw + 9 ? Pick(m, tone + (y == foot ? .3 : .02 - (y - foot) * .03), x, y, .3) : Rgba.Clear; if (a > 8.5) return Rgba.Clear; if (a > 0) return Pick(m, tone + (a > 7 ? .22 : a > 4 ? .02 : a > 2.6 ? -.2 : .12) + (dx > 0 ? -.05 : .05), x, y, .4); if (a > -1.4) return Ink;
            double ro = Math.Sqrt(dx * dx + Math.Pow(y + .5 - my, 2)); if (ro < r) return Stained(x, y, cx, my, r * .86, kind, seed, light); if (ro < r + 3) return Pick(m, tone + .1 - (ro - r) * .06, x, y, .3);
            if (y > my) { double k = Math.Abs(dx) - hw * .5, l = Arch(k, y - my - r - 6, hw * .42, .7); if (l > 0) return y > my + r * .4 && (Math.Abs(dx) < 2.2 || l < 2.6) ? Pick(m, tone + .08, x, y, .3) : Stained(x, y, -999, -999, 9, 0, seed + 5, light * .7); if (Wrap(y - foot, 34) < 2) return C("0D0B16"); return Stained(x, y, cx + (dx < 0 ? -.5 : .5) * hw, foot - (foot - spring) * .52, hw * .34, (kind + 1) % 3, seed + 9, light); }
            return Stained(x, y, -999, -999, 9, 0, seed + 5, light * .7);
        });
    }

    // ---------- moons and skies ----------
    public sealed record Heaven(double X, double Y, double R, int Kind, double Reach, double Cover, double Stars, int Seed);
    /// <summary>Night with torn clouds that catch the light of the moon. Kind 0: blood moon, 1: pale and enormous with blood creeping in, 2: eclipse.</summary>
    public static PixelCanvas Sky(Location L, double p, Heaven h)
    {
        var c = L.NewLayer(p); double mx = (h.X + 1) * 32, my = Y(h.Y), r = h.R; var cool = h.Kind == 2 ? Ramp("0C060E 1C0814 340C1E 58122A 821A34 A82A42 CC5064 F0A0A8") : h.Kind == 1 ? Ramp("0A0B1A 10122A 191B3C 262852 38386C 545290 7E78B4 B8B0DC") : Ramp("0A0914 131022 1F1834 30234A 45315E 614474 8C5C88 C08CA0");
        var warm = h.Kind == 1 ? Ramp("12102A 1E1A40 322A5E 50407E 7A64A4 A890C8 D2C4E4 F2ECF6") : h.Kind == 2 ? Ramp("16060C 340A18 621228 921A34 C02C48 DC5C6E F0989E FCDCD8") : Ramp("14081A 2A0C22 4C122C 761A36 A42640 CC4860 E88090 F8C8CC");
        c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double dx = x + .5 - mx, dy = y + .5 - my, d = Math.Sqrt(dx * dx + dy * dy), sx = x / 84.0, sy = y / 25.0 + Math.Sin(x / 140.0) * .5; double n = Fbm(sx, sy, h.Seed, 5), to = Fbm(sx - dx / Math.Max(1, d) * .1, sy - dy / Math.Max(1, d) * .22, h.Seed, 5), veil = Soft(.6 - h.Cover, .78 - h.Cover, n + (y - 120) / 1400.0), edge = Math.Max(0, n - to) * 5;
            double fall = Math.Pow(Math.Max(0, 1 - Math.Max(0, d - r) / h.Reach), 2.1), low = Math.Pow(y / 415.0, 2) * .3, t = .1 + low + fall * .42 + veil * (.08 + fall * .16) + edge * veil * (.3 + fall * 1.3) - (1 - veil) * .03;
            if (d < r) { var q = Disc(h, dx / r, dy / r, d / r, x, y); double hide = h.Kind == 2 ? 0 : Rust.Step(veil * Soft(-.1, .9, dy / r) * .9, x, y, 6); return Rgba.Lerp(q, Pick(warm, .34 + edge * 1.2 + fall * .1, x, y, .6), hide); }
            if (h.Kind == 2) { double ang = Math.Atan2(dy, dx), ray = Fbm(ang * 7 + 40, d / 260, 5, 3, 44); double cor = Math.Pow(Math.Max(0, 1 - (d - r) / (54 + 190 * Math.Pow(ray, 2))), 2.6); t += cor * .62; if (d < r + 2.5) t = 1; }
            else if (d < r + 7) t += .14 * (1 - (d - r) / 7);
            var a = Pick(cool, t, x, y, .8); var b = Pick(warm, t, x, y, .8); var o = Rgba.Lerp(a, b, Rust.Step(Math.Min(1, fall * 1.7), x, y, 9)); double s = Hash(x, y, h.Seed + 7); if (s > 1 - h.Stars * .004 && veil < .3 && fall < .5) o = Rgba.Lerp(o, Moon, .25 + .75 * Hash(y, x, 3)); return o;
        });
        if (h.Kind == 2) for (int k = 0; k < 15; k++)
        {   // it bleeds: runs that leave the rim and thin out
            double u = (k + .5) / 15 * 1.84 - .92, x0 = mx + u * r, y0 = my + Math.Sqrt(1 - u * u) * r - 1, len = 26 + 96 * Hash(k, 3, 6); for (int j = 0; j < len; j++) { double w = j > len - 5 ? 1.2 : 1.1 - .8 * j / len; for (int i = (int)(x0 - w); i <= x0 + w; i++) c.Set(i, (int)y0 + j, Rgba.Lerp(Red[5], Red[7], j > len - 6 && i < x0 ? .7 : 0).WithAlpha((byte)(235 - 90 * j / len))); }
        }
        return c;
    }
    static Rgba Disc(Heaven h, double u, double v, double d, int x, int y)
    {
        if (h.Kind == 2) return d > .965 ? Red[7] : d > .93 ? Red[5] : Pick(Ramp("060409 0C060E 160812 2A0A18"), .1 + Math.Pow(d, 5) * .8 + (Fbm(u * 4, v * 4, 8, 3) - .5) * .4, x, y, .6);
        double z = 1 / Math.Sqrt(1.2 - Math.Min(1, d * d)), sea = Fbm(u * z * 1.5 + 9, v * z * 1.5 + 4, h.Seed + 2, 4), light = .8 - d * d * .22 - (u * .16 + v * .2); double t = light - Soft(.5, .6, sea) * .24 + (Fbm(u * 9, v * 9, h.Seed + 4, 3) - .5) * .16;
        for (int k = 0; k < 11; k++) { double a = Hash(k, 1, h.Seed) * Tau, q = Math.Sqrt(Hash(k, 2, h.Seed)) * .86, cr = .035 + .085 * Hash(k, 3, h.Seed); double ex = u - Math.Cos(a) * q, ey = v - Math.Sin(a) * q, e = Math.Sqrt(ex * ex + ey * ey) / cr; if (e < 1) t += e > .76 ? (ex + ey < 0 ? -.12 : .13) : -.07 + (ex + ey) / cr * .06; else if (e < 2.4 && Noise(Math.Atan2(ey, ex) * 4, k, 5) > .6) t += .05 * (2.4 - e); }
        if (h.Kind == 0) return Pick(Ramp("5A1028 7E1430 A01834 C2183A D23450 E0586C EC8A94 F6BCBE"), t, x, y, .55);
        double blood = Soft(-.1, 1.15, (u * .5 + v * .86) + (Fbm(u * 3 + 5, v * 3, 12, 3) - .5) * .9); return Rgba.Lerp(Pick(Ramp("6E6698 8A82B0 A8A0C8 C4BEDA D8D4E6 ECE8F2 FAF8FC"), t, x, y, .55), Pick(Ramp("5A1028 8A1632 B01A38 C83450 DC6478 EC98A2"), t, x, y, .55), Rust.Step(blood, x, y, 9));
    }

    // ---------- clouds seen from above ----------
    /// <summary>Sea of clouds without a seam from left to right. m from shadow to light.</summary>
    public static PixelCanvas CloudTile(int w, int h, double size, Rgba[] m, int seed, int alpha = 255)
    {
        var c = new PixelCanvas(w, h); int n = Math.Max(4, (int)(w / (size * .6))); double step = w / (double)n; for (int row = 0; row < 3; row++)
        {
            double foot = size * (.95 + row * .55); for (int x = 0; x < w; x++) for (int y = (int)(foot + size * .2); y < h; y++) c.Px[y * w + x] = Pick(m, .3 - row * .05 - (y - foot) / h * .3, x, y, .7).WithAlpha((byte)alpha);
            for (int i = 0; i < n; i++) { double x = (i + Hash(i, row, seed)) * step, q = size * (.36 + .5 * Hash(i, row, seed + 2)), y = foot + size * .1 - q * .3 * Hash(i, row, seed + 1); foreach (int o in new[] { -w, 0, w }) if (x + o + q > 0 && x + o - q < w) for (int yy = (int)(y - q * .7); yy < y + q * .7; yy++) for (int xx = (int)Math.Max(0, x + o - q); xx < Math.Min(w, x + o + q); xx++) { double u = (xx + .5 - x - o) / q, v = (yy + .5 - y) / (q * .7), puff = Noise(xx / 7.0, yy / 6.0, seed + 5, w / 7) * .22; if (u * u + v * v > 1 - puff || yy < 0 || yy >= h) continue; c.Px[yy * w + xx] = Pick(m, .84 - row * .12 - (v + 1) * .3 - u * .06 + (Fbm(xx / 11.0, yy / 7.0, seed + 6, 2) - .5) * .34, xx, yy, .5).WithAlpha((byte)alpha); } }
        }
        return c;
    }
    /// <summary>Low mist over the lane: every picture behind the fighters sinks into the same cool mid tone.</summary>
    public static void Veil(PixelCanvas c, double top, double full, double keep, Rgba? to = null) => Neon.Calm(c, top, full, keep, to ?? Lane);

    // ---------- small things ----------
    public static void Feather(PixelCanvas c, double x, double y, double s, double deg, Rgba dark, Rgba mid, Rgba shaft)
    {
        Pt P(double u, double v) => new Pt(x, y) + new Pt(u * s, v * s).Rotate(deg); c.Poly(PixelCanvas.Smooth(new[] { P(-1, .02), P(-.55, -.24), P(.2, -.25), P(1, 0), P(.3, .2), P(-.5, .2) }, 4), (a, b) => { Pt q = (new Pt(a + .5, b + .5) - new Pt(x, y)).Rotate(-deg) * (1 / s); return Frac(q.X * 3 - Math.Abs(q.Y) * 3) < .14 ? dark : q.Y < 0 ? mid : dark; }); c.Line(P(-1.25, .03), P(.85, 0), shaft);
    }
    /// <summary>Lines of handwriting nobody can read.</summary>
    public static void Hand(PixelCanvas c, int x, int y, int w, int lines, int gap, Rgba q, int seed) { for (int l = 0; l < lines; l++) { int end = w - (int)(Hash(l, 1, seed) * w * .4); for (int i = 0; i < end; i++) if (Hash((x + i) / 5, l, seed + 2) > .2) c.Set(x + i, y + l * gap + (int)(Math.Round((Noise(i / 1.7, l, seed) - .5) * Math.Min(3, gap - 1))), q); } }
    /// <summary>A written page, 12 to 26 px, pinned at its top.</summary>
    public static void Page(PixelCanvas c, int x, int y, int w, int h, int seed, double tone = 1) { double lean = (Hash(seed, 1, 5) - .5) * .3; c.Shade(x - 4, y - 1, x + w + 5, y + h + 1, (a, b) => { double u = a - x - (b - y) * lean, v = b - y - (u - w / 2.0) * lean * .3; if (u < 0 || u >= w || v < 0 || v >= h - (w - u + (h - v) < 0 ? 1 : 0)) return Rgba.Clear; if (u + v > w + h - 5) return Rgba.Lerp(Ink, Paper[2], tone); double line = v - 4; bool ink = line > 0 && v < h - 3 && u > 2 && u < w - 2 - Hash((int)(line / 3), 1, seed) * w * .4 && (int)line % 3 == 0 && Hash((int)u / 2, (int)line, seed) > .25; return Rgba.Lerp(Ink, ink ? Paper[1] : Pick(Paper, .86 - v / h * .16, a, b, .3), tone); }); c.Set(x + w / 2, y + 1, Rgba.Lerp(Ink, Violet, tone)); }
    static readonly Rgba FlameCore = C("FFF8DC");
    /// <summary>One flame, about 4 x 9 px at size 1.</summary>
    public static void Flame(PixelCanvas c, double x, double y, double s, double t, double phase) { double sway = Math.Sin((t + phase) * Tau) * .9 * s, tall = (8 + 1.6 * Math.Sin((t * 2 + phase * 3) * Tau)) * s; for (int j = 0; j < tall; j++) { double v = j / tall, w = 2.1 * s * Math.Sin(Math.PI * Math.Pow(1 - v, .7) * .94 + .1); int cx = (int)Math.Round(x + sway * v * v); for (int i = (int)Math.Floor(-w); i <= w; i++) c.Set(cx + i, (int)y - j, Math.Abs(i) > w - .7 || v > .8 ? Wax[4] : v < .12 ? C("7C78C8") : v < .62 ? FlameCore : Wax[5]); } }
    /// <summary>Candle with runs of wax. y is its foot.</summary>
    public static void Candle(PixelCanvas c, int x, int y, int w, int h, int seed, double tone = 1) { var m = Ramp("4A3E50 7E6C74 B09A8E D8C4A4 F2E4C4"); c.Shade(x, y - h, x + w - 1, y - 1, (a, b) => Rgba.Lerp(Ink, Pick(m, 1.05 - (a - x) / (double)w * .55 - (b - y + h) / (double)Math.Max(12, h) * .4, a, b, .2), tone)); for (int k = 0; k < 2; k++) { int a = x + (k == 0 ? -1 : w), l = 2 + (int)(Hash(seed, k, 4) * h * .6); c.Rect(a, y - h + 1, 1, l, Rgba.Lerp(Ink, m[k == 0 ? 3 : 1], tone)); } c.Set(x + w / 2, y - h - 1, Ink); }
    /// <summary>Bank of candles on steps, 12 frames. Every one has its own flame.</summary>
    public static PixelCanvas Candles(int w, int h, int n, int seed, double tone = 1, int halo = 46, int tall = 24) => PixelCanvas.Strip(Frames(12, w, h, (c, _, t) =>
    {
        var all = Enumerable.Range(0, n).Select(k => (x: 9 + (int)((k + .2 + .6 * Hash(k, 1, seed)) * (w - 20) / n), back: (int)(Hash(k, 2, seed) * 3), k)).OrderByDescending(q => q.back).ToArray();
        foreach (var (x, back, k) in all) { int cw = 3 + (int)(Hash(k, 3, seed) * 3), ch = 6 + (int)(Hash(k, 4, seed) * tall) + back * 3, foot = h - back * 3; Candle(c, x, foot, cw, ch, k + seed, tone * (1 - back * .12)); Flame(c, x + cw / 2.0, foot - ch - 2, .7 + cw * .06, t, Hash(k, 5, seed)); }
        if (halo > 0) foreach (var (x, back, k) in all) if (k % 2 == 0) Halo(c, x + 2, h - 14 - tall * .5 - back * 3, 26 + 2 * Math.Sin((t + Hash(k, 5, seed)) * Tau), C("F0B85A"), halo, 4);
    }));

    /// <summary>Water that pours from a stone mouth. The loop closes.</summary>
    public static PixelCanvas Spout(int w, int h, int seed, int throwX) => PixelCanvas.Strip(Frames(8, w, h, (c, _, t) =>
    {
        for (int y = 0; y < h - 3; y++) { double v = y / (double)h, cx = 5 + throwX * Math.Sqrt(v), hw = 1.4 + v * 2.2; for (int x = (int)(cx - hw); x <= cx + hw; x++) { double n = Noise(x * .9, v * 14 - t * 7, seed, 0, 7); if (n < .3 + v * .16) continue; c.Set(x, y, (n > .72 ? Moon : n > .5 ? Mist : Slate[5]).WithAlpha((byte)(190 - v * 60))); } } for (int k = 0; k < 9; k++) { double a = Frac(t + Hash(k, 1, seed)); c.Set((int)(5 + throwX + (Hash(k, 2, seed) - .5) * 22 * (.3 + a)), (int)(h - 2 - Math.Sin(a * Math.PI) * 8), Moon.WithAlpha((byte)(170 * (1 - a)))); }
    }));

    /// <summary>Rain as a tile that repeats downwards. tint by column.</summary>
    public static PixelCanvas RainTile(int w, int drops, int len, double slant, int seed, Func<int, Rgba> tint, int alpha) { const int h = 416; var c = new PixelCanvas(w, h); for (int i = 0; i < drops; i++) { double x = Hash(i, 1, seed) * w, y = Hash(i, 2, seed) * h; int l = (int)(len * (.6 + .7 * Hash(i, 3, seed))); for (int j = 0; j < l; j++) { int px = Wrap((int)(x + j * slant), w), py = Wrap((int)y - j, h); c.Px[py * w + px] = tint(px).WithAlpha((byte)(alpha * (1 - j / (double)l * .8) * (.6 + .4 * Hash(i, 4, seed)))); } } return c; }

    // ---------- floor, walls, decks ----------
    /// <summary>Polished or wet slabs that mirror what stands behind, a clear edge to walk on, and the masonry below it. planks: boards instead of slabs.</summary>
    public static PixelCanvas Ground(PixelCanvas src, int seed, double wet, double gain, Rgba[] m, Func<int, int, Rgba> front, bool planks = false, Rgba? lip = null, Action<PixelCanvas> marks = null)
    {
        var c = new PixelCanvas(src.Width, 80); int w = c.Width, fy = Y(0); var smear = new Rgba[w, 30]; for (int d = 0; d < 30; d++) for (int x = 0; x < w; x++) { int a = 3 + d * 8, wob = (int)Math.Round(Math.Sin(d * .9 + x * .05) * (.7 + d * .03)); double r = 0, g = 0, b = 0; for (int j = 0; j < 12; j += 2) { var p = src.Get(Math.Clamp(x + wob, 0, w - 1), Math.Max(0, fy - a - j)); r += p.R; g += p.G; b += p.B; } smear[x, d] = new((byte)Math.Min(255, r / 6 * gain), (byte)Math.Min(255, g / 6 * gain), (byte)Math.Min(255, b / 6 * gain)); }
        c.Shade(0, 2, w - 1, 31, (x, y) =>
        {
            double v = (y - 2) / 28.0; int sk = (int)(x + (x - w / 2.0) * v * .1) + 4000; double t = .42 - v * .1 + (Fbm(x / 36.0, y / 9.0, seed, 3) - .5) * .3;
            if (planks) { int row = y < 7 ? 0 : y < 14 ? 1 : y < 22 ? 2 : 3, y0 = new[] { 2, 7, 14, 22 }[row], a = Wrap(sk + row * 57, 118); if (y == y0) t -= .2; else if (y == y0 + 1) t += .08; if (a == 0) t -= .24; t += (Noise(sk / 24.0, y * 1.3, seed + 2) - .5) * .22 + (Hash(sk / 118, row, seed) - .5) * .1; }
            else { int row = y < 11 ? 0 : 1, tw = 64 + row * 8, a = Wrap(sk + row * 30, tw); if (a == 0 || y == 11) t -= .22; else if (a == 1 || y == 12) t += .1; t += (Hash((sk + row * 30) / tw, row, seed) - .5) * .12; }
            var dry = Pick(m, t, x, y, .5); var mir = smear[x, Math.Min(29, y - 2)]; double pud = Fbm(x / 60.0, y / 9.0, seed + 40, 3) + wet - Math.Abs(v - .5) * .16 - .5; if (pud < 0) return Rgba.Lerp(dry, mir, planks ? .22 : .34); if (pud < .014) return Rgba.Lerp(mir, Mist, .4); return Rgba.Lerp(mir, Ink, .06 + v * .16);
        });
        marks?.Invoke(c); var top = lip ?? Lip; for (int x = 0; x < w; x++) { c.Px[x] = Noise(x / 6.0, 1, seed + 3) > .8 ? Rgba.Lerp(top, LipLow, .5) : top; c.Px[w + x] = Rgba.Lerp(top, LipLow, .8); c.Px[30 * w + x] = m[5]; c.Px[31 * w + x] = m[2]; c.Px[32 * w + x] = Ink; } c.Shade(0, 33, w - 1, 79, front); return c;
    }
    /// <summary>
    /// The wall at each end, face exactly at column 52. A real wall to hang on and slide down: big blocks, joints to dig into, a clear lit edge.
    /// kind 0 wet slate, 1 squared timber and stone, 2 polished pier, 3 weathered ruin.
    /// </summary>
    public static PixelCanvas Edge(int kind, int seed, Rgba light, double tone = .44)
    {
        var c = new PixelCanvas(64, 416); const int face = 52; bool wood = kind == 1; c.Shade(0, 0, face - 1, 415, (x, y) =>
        {
            int row = (y + seed * 13) / 26, b = (y + seed * 13) % 26, a = face - 1 - x; int bite = kind == 2 ? 0 : (b is 0 or 25 ? 2 : b is 1 or 24 ? 1 : 0) + (Hash(row, 4, seed) > .7 && b is > 9 and < 14 ? 1 : 0); if (a < bite) return b is 0 or 25 ? Ink : Rgba.Clear; a -= bite;
            if (wood) { int j = (y + 40) / 104, k = (y + 40) % 104; if (k < 14) return Pick(Iron, k is 0 or 13 ? .1 : .5 - a * .012 + (k == 1 ? .2 : 0) + (k is 6 or 7 && x % 11 == 4 ? .35 : 0), x, y, .3); double g = Noise(x / 2.2, y / 38.0, seed + j) - .5; return a < 1 ? Timber[6] : Pick(Timber, tone + .1 + g * .36 - Math.Max(0, a - 14) * .011 + (a is 15 ? -.25 : 0), x, y, .4); }
            if (kind == 2) { int s = a % 13; double r = Math.Sin((s + .5) / 13 * Math.PI) * .24; int k = y % 138; return a < 1 ? Slate[7] : Pick(Slate, tone - .08 + r - a * .007 + (k < 2 ? .18 : k is 2 or 3 or 12 ? -.22 : k < 12 ? .1 : 0) + (Fbm(x / 6.0, y / 26.0, seed, 2) - .5) * .16, x, y, .4); }
            int off = (int)(Hash(row, 2, seed) * 18), i = (a + off) / 27; double t = tone + (Hash(i, row, seed) - .5) * .14 - a * .007 + (Fbm(x / 11.0, y / 9.0, seed + 3, 3) - .5) * .32; if (b == 0 || (a + off) % 27 == 0 && a > 4) return Ink; if (b < 3) t += .16; if (b > 23) t -= .14; if (a < 1) return Slate[kind == 3 ? 7 : 6]; if (a == 1) t += .16; if (kind == 0 && Noise(x / 2.4, y / 60.0, seed + 8) > .74) t += .14; return Pick(Slate, t, x, y, .4);
        });
        if (kind == 3) for (int k = 0; k < 5; k++) { double y = 40 + k * 84 + Hash(k, 1, seed) * 30; for (int j = 0; j < 26; j++) { double s = Math.Sin(j / 4.0 + k) * 3; c.Set((int)(38 + s), (int)y + j, Haze[5]); if (j % 4 == 0) c.Ellipse(new(38 + s + (j % 8 == 0 ? 3 : -3), y + j), 2, 1.4, Haze[4]); } }
        Glow(c, 56, 120, 34, 190, light, .3, .5); return c;
    }

    public static void Walls(Location L, double w, int kind, int seed, Rgba light, double tone = .44) { L.Save("edge_wall.png", Edge(kind, seed, light, tone)); L.Prop("wall_left", "edge_wall.png", -.4, -2.5, 20); L.Prop("wall_right", "edge_wall.png", w + .4, -2.5, 20, flip: true); }

    /// <summary>Three slices of a deck. 0 stone ledge, 1 oak beam with iron straps, 2 wheel of the great chandelier, 3 broken masonry, 4 attic boards.</summary>
    public static (PixelCanvas, PixelCanvas, PixelCanvas) Deck(int kind, Rgba? lip = null)
    {
        PixelCanvas S(int e)
        {
            int h = kind == 4 ? 14 : kind == 3 ? 40 : 28; var c = new PixelCanvas(32, h); int T(int x) => e < 0 ? x : 31 - x;
            if (kind == 0) c.Shade(0, 2, 31, h - 1, (x, y) => { int inset = e == 0 ? 0 : y < 9 ? 0 : y < 14 ? 3 : y < 20 ? 7 : 11; if (e != 0 && T(x) < inset) return Rgba.Clear; bool end = e != 0 && T(x) == inset; if (y < 9) return Pick(Slate, .62 - y * .025 + (end ? .16 : 0) + (x is 0 && e != -1 ? -.2 : 0) + (Hash(x / 4, y / 3, 3 + e) - .5) * .08, x, y, .3); if (y is 9 or 14 or 20) return Slate[1]; if (y < 14) return Pick(Slate, .52 - (y - 9) * .05, x, y, .3); if (y < 20) { int k = x % 8; return k is 0 ? Slate[1] : Pick(Slate, .44 + (k < 3 ? .12 : 0) - (y - 14) * .03, x, y, .2); } return y > 25 ? Slate[1] : Pick(Slate, .3 - (y - 20) * .02, x, y, .3); });
            if (kind == 1) { c.Shade(0, 2, 31, 22, (x, y) => { double t = .74 - (y - 2) * .026 + (Noise((x + e * 32) / 9.0, y / 1.8, 4) - .5) * .3; if (e != 0 && T(x) < 1) return Timber[6]; if (y is 21 or 22) return Timber[0]; return Pick(Timber, t, x, y, .3); }); if (e != 0) c.Shade(e < 0 ? 6 : 17, 2, e < 0 ? 14 : 25, 24, (x, y) => { int k = x - (e < 0 ? 6 : 17); return k is 0 or 8 ? Iron[1] : y is 7 or 17 && k is 3 or 4 ? Iron[6] : Pick(Iron, .62 - y * .014, x, y, .2); }); else c.Ellipse(new(16, 12), 2.4, 2.4, Iron[4]); }
            if (kind == 2) { c.Rect(0, 2, 32, 7, Iron[3]); c.Rect(0, 2, 32, 2, Iron[5]); c.Rect(0, 8, 32, 1, Iron[0]); c.Shade(0, 9, 31, 20, (x, y) => { double u = Wrap(x, 16) - 7.5, v = y - 14.5, d = Math.Sqrt(u * u + v * v); return Math.Abs(d - 5) < 1.1 ? Iron[y < 14 ? 5 : 4] : Math.Abs(u) < .8 && Math.Abs(v) < 5 ? Iron[4] : Rgba.Clear; }); c.Rect(0, 20, 32, 4, Iron[3]); c.Rect(0, 20, 32, 1, Iron[5]); c.Rect(0, 24, 32, 1, Iron[0]); foreach (int x in new[] { 7, 23 }) { c.Rect(x - 3, 24, 7, 2, Wax[2]); c.Rect(x, 26, 1, 2, Iron[4]); } if (e != 0) { c.Rect(T(0), 1, 1, 24, Iron[6]); c.Rect(Math.Min(T(1), T(3)), 2, 3, 22, Iron[4]); } }
            if (kind == 3) c.Shade(0, 2, 31, h - 1, (x, y) => { double end = e == 0 ? 99 : T(x), low = 17 + Noise((x + e * 32) / 6.0, 2, 7) * 13 + (e == 0 ? 4 : -Math.Max(0, 14 - end) * .9); if (y > low || end < Noise(y / 4.0, 3, 5) * 5 * Soft(4, 14, y)) return Rgba.Clear; if (y > low - 1.5) return Slate[0]; int row = y < 9 ? 0 : y < 20 ? 1 : 2, a = Wrap(x + e * 32 + row * 11 + 96, 24); double t = .64 - y * .014 + (a == 0 || y is 9 or 20 ? -.26 : a == 1 ? .1 : 0) + (Fbm((x + e * 32) / 7.0, y / 6.0, 6, 2) - .5) * .28; return Pick(Slate, t, x, y, .4); });
            if (kind == 4) { c.Shade(0, 2, 31, 8, (x, y) => Pick(Timber, .82 - (y - 2) * .05 + (x is 15 ? -.35 : 0) + (Noise(x / 7.0, y / 1.6, 3 + e) - .5) * .3, x, y, .3)); c.Rect(0, 9, 32, 1, Timber[0]); c.Rect(e < 0 ? 4 : 0, 10, e == 0 ? 32 : 28, 3, Timber[3]); c.Rect(e < 0 ? 4 : 0, 13, e == 0 ? 32 : 28, 1, Timber[1]); if (e != 0) c.Rect(T(0), 2, 1, 7, Timber[6]); }
            var top = lip ?? Lip; c.Rect(0, 0, 32, 1, top); c.Rect(0, 1, 32, 1, Rgba.Lerp(top, LipLow, .7)); return c;
        }
        return (S(-1), S(0), S(1));
    }

    /// <summary>Winged stone beast that leans out from under a ledge. Looks to the right; the mouth is at (74, 27).</summary>
    public static PixelCanvas Gargoyle()
    {
        var c = new PixelCanvas(86, 62); Rgba S(double t, int x, int y) => Pick(Slate, t + (Hash(x / 2, y / 2, 5) - .5) * .1, x, y, .3);
        c.Poly(PixelCanvas.Smooth(new Pt[] { new(4, 2), new(30, 0), new(40, 14), new(26, 40), new(6, 58), new(12, 30) }, 5), (x, y) => S(.3 + (Wrap(x + y / 2, 9) < 2 ? -.14 : 0) - y / 200.0, x, y)); // folded wing
        c.Limb(new(18, 14), new(48, 22), 13, 10, (t, s) => Slate[s < -.5 ? 6 : s < .2 ? 5 : s < .7 ? 4 : 2]); c.Limb(new(28, 24), new(34, 44), 6, 4, (t, s) => Slate[s < 0 ? 4 : 3]); c.Limb(new(34, 44), new(46, 50), 4, 3, (t, s) => Slate[s < 0 ? 5 : 3]); for (int k = 0; k < 3; k++) c.Limb(new(45 + k * 3, 49 + k), new(51 + k * 3, 55), 1.6, .8, Slate[5]);
        c.Limb(new(46, 21), new(58, 18), 9, 8, (t, s) => Slate[s < -.4 ? 6 : s < .4 ? 5 : 3]); c.Limb(new(58, 18), new(73, 21), 6, 3, (t, s) => Slate[s < -.2 ? 6 : 4]); c.Limb(new(58, 25), new(70, 31), 3.4, 2, Slate[3]); c.Poly(new Pt[] { new(60, 24), new(75, 24), new(70, 29), new(61, 27) }, Ink); for (int k = 0; k < 3; k++) c.Rect(64 + k * 4, 24, 1, 2, Slate[7]);
        foreach (var (a, b, t) in new[] { (52.0, 40.0, 1.0), (57, 48, .8) }) c.Limb(new(a, 12), new(b, 1), 2.6 * t, .8, (q, s) => Slate[s < 0 ? 6 : 4]); c.Rect(59, 15, 4, 2, Ink); c.Set(60, 15, Violet); c.Outline(Ink); return c;
    }
    /// <summary>The bell, drawn around its yoke. deg: swing, open: how far the clapper lags. glow 0..1: it can be rung.</summary>
    public static void Bell(PixelCanvas c, double x, double y, double s, double deg, double clap, double glow, bool cracked = false)
    {
        Pt P(double u, double v) => new Pt(x, y) + new Pt(u * s, v * s).Rotate(deg); double Hw(double v) => v < 14 ? 13 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((14 - v) / 9, 2))) : 13 + 3.5 * Math.Pow((v - 14) / 40, 1) + 12 * Math.Pow((v - 14) / 50, 3.2);
        Pt k0 = P(0, 40), k1 = k0 + new Pt(0, 27 * s).Rotate(deg + clap); c.Limb(k0, k1, 1.6 * s, 2 * s, Bronze[2]); c.Ellipse(k1, 5 * s, 5 * s, (u, v) => u + v < -.4 ? Rgba.Lerp(Bronze[5], Moon, glow) : Rgba.Lerp(Bronze[3], Violet, glow * .6));
        double R = 70 * s; c.Shade((int)(x - R), (int)(y - 6 * s), (int)(x + R), (int)(y + R), (px, py) =>
        {
            Pt q = (new Pt(px + .5, py + .5) - new Pt(x, y)).Rotate(-deg) * (1 / s); double v = q.Y; if (v < 5 || v > 64) return Rgba.Clear; double w = Hw(v), u = q.X / w; if (Math.Abs(u) > 1) return Rgba.Clear; if (v > 62 + 2 * Math.Sqrt(1 - u * u)) return Rgba.Clear;
            double crack = q.X - 8 - 4 * Math.Sin(v * .5) - (v - 60) * .24 - 2.5 * Math.Sin(v * 1.3); if (cracked && v > 18 && Math.Abs(crack) < .4 + (v - 18) * .055) return Ink;
            double t = .5 - u * .3 - Math.Pow(Math.Abs(u), 4) * .22 + Math.Exp(-Math.Pow((u + .42) / .13, 2)) * .34 - (v > 58 ? .12 : 0); if (Math.Abs(v - 19) < .8 || Math.Abs(v - 23) < .8 || Math.Abs(v - 50) < .9 || Math.Abs(v - 56) < 1) t += .2; if (Math.Abs(v - 20.6) < .7 || Math.Abs(v - 57.8) < .8) t -= .2;
            double fx = Frac(Math.Asin(Math.Clamp(u, -1, 1)) / 1.05 + .5) * 24 - 12; if (Motif(0, fx, v - 37, 8) == 1) t += .24; else if (Motif(0, fx + 1, v - 36, 8) == 1) t -= .16; t += (Fbm(q.X / 6 + 20, v / 6, 4, 2) - .5) * .18; var m = Fbm(q.X / 9 + 9, v / 14, 7, 3) > .58 ? Ramp("0E0E16 1C2230 2E3A4A 48596A 66808C 8EA8AE D0DCDC") : Bronze; if (cracked && Math.Abs(crack) < 1.6 + (v - 18) * .055) t += .18;
            var z = Pick(m, t, px, py, .3); return glow > 0 ? Rgba.Lerp(z, Pick(Ramp("3A2C66 5C48A0 8C74E0 A78BFF C8B8FF D8D4E6 FFFFFF"), t + .12 + v / 420, px, py, .3), Rust.Step(glow * (.38 + .5 * v / 64), px, py, 8)) : z;
        });
        c.Poly(new[] { P(-19, -3), P(19, -3), P(16, 6), P(-16, 6) }, (px, py) => { Pt q = (new Pt(px + .5, py + .5) - new Pt(x, y)).Rotate(-deg) * (1 / s); return q.Y < -1.4 ? Timber[6] : q.Y > 4 ? Timber[1] : Math.Abs(Math.Abs(q.X) - 9) < 2 ? Iron[5] : Timber[4]; });
    }
}

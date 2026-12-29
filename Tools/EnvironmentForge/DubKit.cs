using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Shared hand of the six Bass Peacock places: round shapes, feather eyes, speaker cones, lacquer and pearl.
/// His warnings are columns of light dots and dotted circles, so loose dots are only drawn above y 4 and rings in the lane are solid and dim.
/// </summary>
public static class Dub
{
    public static readonly Rgba Abyss = C("06050F"), Night = C("0D0B1E"), Pearl = C("F3ECFF"), Aqua = C("4FE8E0"), Emerald = C("1FC98B"), Ultra = C("A45CFF"), Amber = C("F2B63C"), Lip = C("CDEEE4"), LipLow = C("4C8791");
    public static readonly Rgba[] Shell = Ramp("06050F 0D0B1E 14122E 1E1B42 2C2A5C 45437F 6E6CAE A9A7DA E4E0FA");
    public static readonly Rgba[] Teal = Ramp("050B16 081A26 0B2F3D 0E4B58 0E7C86 17A58F 1FC98B 7DEFC4 DDFFF0");
    public static readonly Rgba[] Violet = Ramp("0A0718 160E2C 2A1846 44247A 6B35C9 8A4AE8 A45CFF D3B0FF F3ECFF");
    public static readonly Rgba[] Gold = Ramp("150D10 2E1C18 573A1E 8E6426 C78F2E F2B63C FFDC86 FFF4CF");
    static readonly Rgba[] Hues = Ramp("6B35C9 8A4AE8 4F6FE0 1E9FC0 17B59A 1FC98B 3FD8CC 3F86E0");

    public static int X(double w) => Location.X(w);
    public static int Y(double w) => Location.Y(w);
    public static double Frac(double v) => v - Math.Floor(v);
    public static double Step(double v, int x, int y, int n = 8) => Rust.Step(v, x, y, n);
    public static void Put(PixelCanvas c, int x, int y, Rgba q) => Rust.Put(c, x, y, q);
    /// <summary>Mother-of-pearl color wheel. t runs around it once per 1, v goes from black over full color to pearl.</summary>
    public static Rgba Irid(double t, double v)
    {
        t = Frac(t) * Hues.Length; int i = (int)t % Hues.Length; var q = Rgba.Lerp(Hues[i], Hues[(i + 1) % Hues.Length], t - Math.Floor(t)); v = Math.Clamp(v, 0, 1);
        return v < .5 ? Rgba.Lerp(Abyss, q, v * 2) : Rgba.Lerp(q, Pearl, (v - .5) * 2);
    }
    public static Rgba Shine(double t, double v, int x, int y, int n = 9) => Irid(Math.Round(t * 32) / 32, Step(v, x, y, n));

    /// <summary>Lamps out: everything sinks into blue-black, shapes stay just readable.</summary>
    public static void Out(PixelCanvas c, double keep)
    {
        for (int i = 0; i < c.Px.Length; i++) { var p = c.Px[i]; if (p.A == 0) continue; double g = p.R * .3 + p.G * .5 + p.B * .2; var m = new Rgba((byte)(g * .55), (byte)(g * .55), (byte)Math.Min(255, g * 1.05 + 8), p.A); c.Px[i] = Rgba.Lerp(Abyss.WithAlpha(p.A), Rgba.Lerp(m, p, .35), keep); }
    }

    /// <summary>One light dot, 2x2, with a small bloom.</summary>
    public static void Led(PixelCanvas c, double x, double y, Rgba q, double k = 1, bool bloom = true)
    {
        int a = (int)Math.Floor(x), b = (int)Math.Floor(y); if (k <= .04) return; c.Rect(a, b, 2, 2, Rgba.Lerp(Abyss, q, Math.Min(1, k))); if (k > .8) c.Set(a, b, Rgba.Lerp(q, Pearl, .7)); if (!bloom || k < .45) return;
        var h = q.WithAlpha((byte)(90 * k)); foreach (var (i, j) in new[] { (-1, 0), (-1, 1), (2, 0), (2, 1), (0, -1), (1, -1), (0, 2), (1, 2) }) c.Set(a + i, b + j, h); var f = q.WithAlpha((byte)(38 * k)); foreach (var (i, j) in new[] { (-1, -1), (2, -1), (-1, 2), (2, 2), (-2, 0), (-2, 1), (3, 0), (3, 1), (0, -2), (1, -2), (0, 3), (1, 3) }) c.Set(a + i, b + j, f);
    }

    // ---------- feathers ----------
    /// <summary>Color of a feather eye at u,v in -1..1, tip at v = -1. Clear outside.</summary>
    public static Rgba EyeAt(double u, double v, double lit)
    {
        double o = Math.Sqrt(u * u / .68 + v * v); if (o > 1) return Rgba.Clear; double w = v + .1, d = Math.Sqrt(u * u / .68 + w * w); double notch = Math.Abs(u) - Math.Max(0, -w - .05) * .45;
        var q = d > .84 ? ((int)Math.Floor((Math.Atan2(u, -v) + 7) * 9) % 2 == 0 ? C("0E7C5E") : C("1FA87C")) : d > .68 ? C("F2B63C") : d > .55 ? C("138A86") : d > .36 ? (w < -.1 ? C("4FE8E0") : C("2AB8C8")) : notch < 0 && w < 0 ? C("4FE8E0") : d > .2 ? C("5A2BB4") : C("2A1468");
        return lit <= 1 ? Rgba.Lerp(Abyss, q, lit) : Rgba.Lerp(q, Pearl, lit - 1);
    }
    public static void Eye(PixelCanvas c, double cx, double cy, double r, double deg, double lit)
        => c.Ellipse(new(cx, cy), r * .84, r, (u, v) => { var q = EyeAt(u * .82, v, lit); return q; }, deg);

    /// <summary>Whole tail feather: barbs that lean to the tip, a pale quill and the eye. deg 0 points up.</summary>
    public static void Feather(PixelCanvas c, Pt root, double deg, double len, double w, double lit)
    {
        Pt dir = new Pt(0, -1).Rotate(deg), tip = root + dir * len; c.Limb(root, tip, w * .22, w * .74, (t, s) =>
        {
            double comb = Frac((t * len - Math.Abs(s) * w * .9) / 5.0), v = .3 + t * .32 + (comb < .4 ? .14 : -.1) - Math.Abs(s) * .16; if (Math.Abs(s) > .8 && comb > .5) return Rgba.Clear;
            return Rgba.Lerp(Abyss, Math.Abs(s) < .09 ? C("C9B27A") : Teal[Math.Clamp((int)(v * 9), 1, 6)], lit * (.45 + t * .5));
        }); Eye(c, tip.X, tip.Y, w, deg, lit);
    }

    /// <summary>Open tail from the longest feathers to the shortest.</summary>
    public static void Fan(PixelCanvas c, double cx, double cy, double r, double spread, int n, double w, double lit, int rows = 3, Func<int, int, double> glow = null)
    {
        for (int k = 0; k < rows; k++) { int m = n - k * 2; double len = r * (1 - k * .27); for (int i = 0; i < m; i++) { double a = m == 1 ? 0 : (i / (m - 1.0) - .5) * 2 * spread * (1 - k * .04); Feather(c, new(cx, cy), a, len, w * (1 - k * .13), lit * (glow?.Invoke(k, i) ?? 1) * (.8 + k * .1)); } }
    }

    /// <summary>The feather wheel of the big screen at a point in polar space. rho 1 is the outer edge.</summary>
    public static Rgba WheelAt(double dx, double dy, double t, double gain, bool full)
    {
        double rho = Math.Sqrt(dx * dx + dy * dy), th = Math.Atan2(dx, -dy); if (rho > 1.02) return Rgba.Clear; double p = .5 + .5 * Math.Cos(Tau * (rho * 1.25 - t)), lit = gain * (.56 + .44 * p);
        if (rho < .17) { double d = rho / .17; var h = d > .84 ? C("F2B63C") : EyeAt(dx / .17, dy / .17, 1); return Rgba.Lerp(Abyss, h, Math.Min(1, gain * 1.05)); }
        int row = 0; foreach (var (rk, n, er) in new[] { (.33, 10, .105), (.575, 15, .125), (.85, 20, .145) })
        {
            double off = row % 2 * .5, a = th / Tau * n + off, da = (a - Math.Round(a)) / n * Tau, u = rho * Math.Sin(da) / er, v = -(rho * Math.Cos(da) - rk) / er; var q = EyeAt(u, v, 1); if (q.A > 0) return Rgba.Lerp(Abyss, q, Math.Min(1, lit * (row == 2 && !full ? .8 : 1)));
            if (v > 0 && rho > rk - .26 && Math.Abs(u) < .09) return Rgba.Lerp(Abyss, C("D8BE78"), lit * .7);
            if (v > 0 && rho > rk - .24 && Math.Abs(u) < .72) { double comb = Frac(rho * 26 - Math.Abs(u) * 1.3); return Rgba.Lerp(Abyss, comb < .5 ? (full ? C("C78F2E") : C("17A58F")) : C("0B3A4A"), lit * .7); } row++;
        }
        return Rgba.Lerp(Abyss, Irid(.05 + rho * .3, .32), lit * .5);
    }

    /// <summary>Overlapping round scales, like the breast of the bird. d 0 center to 1 rim, u v inside the scale.</summary>
    public static (double d, double u, double v, int i, int j) Scale(double x, double y, double size)
    {
        double h = size * .46, r = size * .6; int row = (int)Math.Floor(y / h); for (int j = row - 1; j <= row + 1; j++) { double off = (j & 1) * size / 2; int i = (int)Math.Round((x - off) / size); double dx = x + .5 - i * size - off, dy = y + .5 - j * h, d = Math.Sqrt(dx * dx + dy * dy) / r; if (d <= 1) return (d, dx / r, dy / r, i, j); } return (1, 0, 0, 0, row);
    }
    public static Rgba Scales(int x, int y, double size, Rgba[] m, double tone, int seed, double eye = 0)
    {
        var (d, u, v, i, j) = Scale(x, y, size); double t = tone + (Hash(i, j, seed) - .5) * .09 - d * .12 + v * .12; if (d > .95) t -= .1; else if (d > .83) t += .13; else if ((int)Math.Floor((Math.Atan2(u, Math.Max(.01, v + .25)) + 9) * size * .32) % 2 == 0 && d > .3) t -= .045;
        if (eye > 0) { var q = EyeAt(u / .34, -(v - .5) / .34, 1); if (q.A > 0) return Rgba.Lerp(Pick(m, t, x, y, .5), q, eye); } return Pick(m, t, x, y, .5);
    }

    // ---------- sound ----------
    /// <summary>Round speaker with a brushed cone: rim, light ring, rubber lip, cone with two sheens, dust cap.</summary>
    public static void Speaker(PixelCanvas c, double cx, double cy, double r, double push, double tone, Rgba ring, double glow = .6, double squash = 1)
        => c.Ellipse(new(cx, cy), r, r * squash, (u, v) =>
        {
            int px = (int)(cx + u * r), py = (int)(cy + v * r * squash); double d = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u), cap = .3 + push * .05; double px1 = 1 / r; Rgba q;
            if (d > 1 - 1.6 * px1) q = Pick(Shell, .52 - v * .28, px, py, .4); else if (d > .9 - px1) q = Rgba.Lerp(Shell[1], ring, glow); else if (d > .72) { double b = Math.Sin((d - .72) / .18 * Math.PI); q = Pick(Shell, .1 + b * (.2 - v * .2), px, py, .4); }
            else if (d > cap) { double sheen = Math.Pow(Math.Abs(Math.Cos(a - 2.25)), 9) * .34 + Math.Pow(Math.Abs(Math.Cos(a - .62)), 22) * .12; q = Pick(Shell, .1 + sheen * (.6 + push * .25) + (d - cap) * .16 + v * .05 - ((int)(d * r) % 4 == 0 && r > 12 ? .05 : 0), px, py, .4); }
            else { double k = d / cap, l = .5 - (u * .5 + v * .9) / cap * .3 - k * .12; q = k > .9 ? Shell[1] : Pick(Shell, l, px, py, .4); if (Math.Abs(u / cap + .35) < .2 && Math.Abs(v / cap + .42) < .16) q = Shell[7]; }
            return Rgba.Lerp(Abyss, q, tone);
        });

    /// <summary>Box with rounded corners. The shader gets the distance to the edge in pixels.</summary>
    public static void Round(PixelCanvas c, int x, int y, int w, int h, double rad, Func<int, int, double, Rgba> f) => c.Shade(x, y, x + w - 1, y + h - 1, (i, j) => { double e = Edge(i - x, j - y, w, h, rad); return e < 0 ? Rgba.Clear : f(i, j, e); });
    static double Edge(double a, double b, double w, double h, double rad) { a += .5; b += .5; double dx = Math.Max(rad - a, a - (w - rad)), dy = Math.Max(rad - b, b - (h - rad)); return dx > 0 && dy > 0 ? rad - Math.Sqrt(dx * dx + dy * dy) : Math.Min(Math.Min(a, w - a), Math.Min(b, h - b)); }

    /// <summary>Lacquered cabinet with n speakers in a row.</summary>
    public static void Cab(PixelCanvas c, int x, int y, int w, int h, int n, double push, double tone, Rgba ring, double glow = .5)
    {
        Round(c, x, y, w, h, 6, (i, j, e) => { double t = e < 1.2 ? (j < y + h / 2 ? .56 : .14) : e < 2.4 ? .1 : .24 - (j - y) / (double)h * .08 + (i < x + 4 ? .08 : 0); return Rgba.Lerp(Abyss, Pick(Shell, t, i, j, .4), tone); });
        double r = Math.Min((w - 8) / (2.0 * n), (h - 8) / 2.0) - .5; for (int k = 0; k < n; k++) Speaker(c, x + w / 2.0 + (k - (n - 1) / 2.0) * (w - 6) / n, y + h / 2.0, r, push, tone, ring, glow);
    }

    // ---------- floor ----------
    /// <summary>Black lacquer that mirrors the picture behind it, a gold nosing, and the row of bass speakers the whole stage stands on. pads: middles of the sunk bass pads.</summary>
    public static PixelCanvas Floor(PixelCanvas src, double gain, double keep, int seed, bool dark = false, params double[] pads)
    {
        var c = new PixelCanvas(src.Width, 80); int w = c.Width, fy = Location.Y(0); var smear = new Rgba[w, 30];
        for (int d = 0; d < 30; d++) for (int x = 0; x < w; x++) { int a = 3 + d * 9, wob = (int)Math.Round(Math.Sin(d * .8 + x * .04) * (.6 + d * .03)); double r = 0, g = 0, b = 0; for (int j = 0; j < 14; j += 2) { var p = src.Get(Math.Clamp(x + wob, 0, w - 1), Math.Max(0, fy - a - j)); r += p.R; g += p.G; b += p.B; } smear[x, d] = new((byte)(r / 7), (byte)(g / 7), (byte)(b / 7)); }
        c.Shade(0, 0, w - 1, 79, (x, y) =>
        {
            if (y == 0) return dark ? C("8FB8BC") : Lip; if (y == 1) return dark ? C("2F5A68") : LipLow;
            if (y < 30)
            {
                double v = (y - 2) / 28.0; int sk = (int)(x + (x - w / 2.0) * v * .1), k = Neon.Wrap(sk, 96); var mir = smear[x, Math.Min(29, y - 2)]; mir = new((byte)Math.Min(255, mir.R * gain), (byte)Math.Min(255, mir.G * gain), (byte)Math.Min(255, mir.B * gain));
                var q = Rgba.Lerp(Pick(Shell, .2 - v * .08 + (Noise(x / 40.0, y / 2.0, seed) - .5) * .07, x, y, .6), mir, keep * (1 - v * .45)); if (k == 0) q = Rgba.Lerp(q, Abyss, .5); else if (k == 1) q = Rgba.Lerp(q, Shell[5], .16);
                // ripples inlaid in the lacquer
                double rx = Neon.Wrap(sk + 48, 384) - 192, e = Math.Sqrt(rx * rx / 9 + Math.Pow((y - 15) * 2.4, 2)); if (e < 60 && Neon.Wrap((int)e, 15) == 0) q = Rgba.Lerp(q, Teal[4], dark ? .16 : .24); return q;
            }
            if (y < 33) return y == 30 ? (dark ? Gold[2] : Gold[4]) : y == 31 ? (dark ? Gold[1] : Gold[2]) : Abyss; double t = .15 - (y - 33) / 400.0; int bay = Neon.Wrap(x, 64); if (bay is 0 or 63) return Abyss; if (bay == 1) return Shell[3]; return y == 33 ? Shell[3] : Pick(Shell, t, x, y, .5);
        });
        for (int x = 32; x < w; x += 64) { bool lit = Hash(x, 3, seed) > .3; Speaker(c, x, 56, 20, 0, dark ? .5 : .78, Irid(x / 700.0, .5), lit ? (dark ? .75 : .5) : .15); }
        foreach (double p in pads) { double cx = X(p); c.Ellipse(new(cx, 0), 47, 11, (u, v) => { double d = Math.Sqrt(u * u + v * v); int px = (int)(cx + u * 47), py = (int)(v * 11); if (v < 0) return Rgba.Clear; return d > .93 ? Shell[5] : d > .84 ? C("2BA9A8") : d > .7 ? Shell[1] : Pick(Shell, .12 + Math.Pow(Math.Abs(u), 3) * .3, px, py); }); for (int x = (int)cx - 47; x < cx + 47; x++) { c.Set(x, 0, C("7DEFE6")); c.Set(x, 1, C("1D7F88")); } }
        return c;
    }

    /// <summary>Bass pad: a round speaker lying in the floor, seen from the side. 0 rest, 1 pressed, 2 thrown up, 3 settling.</summary>
    public static PixelCanvas Pad() => PixelCanvas.Strip(Frames(4, 96, 24, (c, i, _) =>
    {
        double[] rise = { 6, 1.6, 19, 10 }; double h = rise[i], glow = i switch { 0 => .85, 1 => .6, 2 => 1.25, _ => 1 }; var aq = glow > 1 ? C("BFFFF8") : Rgba.Lerp(Abyss, Aqua, glow);
        if (i == 2) for (int k = 0; k < 2; k++) for (int x = 6; x < 90; x++) { double u = (x + .5 - 48) / (42 - k * 6); if (Math.Abs(u) > 1) continue; int y = (int)(24 - 3 - 20 * Math.Sqrt(1 - u * u) + k * 4); if (y >= 0 && k == 0) c.Set(x, y, Aqua.WithAlpha(70)); }
        // membrane: rubber lip, then the dome of the cone, dust cap on top
        for (int x = 7; x < 89; x++) { double u = (x + .5 - 48) / 41, dome = Math.Pow(Math.Max(0, 1 - u * u), i == 2 ? .8 : .55) * h; for (int y = (int)Math.Round(21 - dome); y < 22; y++) { double d = (y - (21 - dome)) / Math.Max(1, dome), sheen = Math.Pow(Math.Max(0, 1 - Math.Abs(u + .38) * 3.4), 1.5) * .34 + Math.Pow(Math.Max(0, 1 - Math.Abs(u - .5) * 5), 1.5) * .16; c.Set(x, y, y == (int)Math.Round(21 - dome) ? (i == 2 ? C("9FF5EE") : Shell[6]) : Math.Abs(Math.Abs(u) - .72) < .025 ? Shell[1] : Pick(Shell, .2 + sheen + (1 - d) * .14, x, y, .5)); } }
        double cap = 21 - h * .97; c.Ellipse(new(48, cap + (i == 1 ? 1.4 : 0)), 13, i == 1 ? 1.6 : 3.6, (u, v) => v < -.45 ? Shell[7] : v < .15 ? Shell[5] : Shell[3]);
        // metal rim with the light ring
        for (int x = 0; x < 96; x++) { double u = Math.Abs(x + .5 - 48) / 48, cut = u > .96 ? 2 : u > .92 ? 1 : 0; for (int y = 19 + (int)cut; y < 24; y++) c.Set(x, y, y == 19 ? Shell[7] : y == 20 ? Shell[4] : y is 21 or 22 ? (y == 21 && glow > .8 ? Rgba.Lerp(aq, Pearl, .35) : aq) : Shell[2]); }
        foreach (int x in new[] { 3, 91 }) c.Rect(x, 21, 2, 2, Gold[5]);
    }));

    // ---------- moving light ----------
    /// <summary>Moving-head lamp: a round pod on a yoke with one soft beam, swinging slowly. The beam is gone before it reaches the fighters.</summary>
    public static PixelCanvas Lamp(int w, int h, int drop, int frames, double deg, double lean, double wide, int alpha, Rgba col) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        Pt o = new(w / 2.0, drop + 9), dir = new Pt(0, 1).Rotate(-lean - Math.Sin(t * Tau) * deg), n = new(dir.Y, -dir.X); double len = h - drop - 12; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            Pt q = new Pt(x + .5, y + .5) - o; double al = q.X * dir.X + q.Y * dir.Y - 7, side = Math.Abs(q.X * n.X + q.Y * n.Y); if (al < 0) continue; double u = side / (5 + al * wide), v = al / len; if (u > 1 || v > 1) continue; double s = Step(Math.Pow(1 - v, 1.25) * (u < .45 ? 1 : (1 - u) / .55 * .75 + .1), x, y, 7); if (s > 0) c.Set(x, y, col.WithAlpha((byte)(alpha * s)));
        }
        c.Rect(w / 2 - 1, 0, 2, drop, Shell[3]); c.Rect(w / 2 - 1, 0, 1, drop, Shell[5]); foreach (int s in new[] { -8, 7 }) c.Rect(w / 2 + s, drop + 1, 2, 9, Shell[4]); c.Rect(w / 2 - 8, drop, 17, 2, Shell[5]);
        c.Ellipse(o, 6.5, 6.5, (u, v) => { double f = u * dir.X + v * dir.Y; return f > .62 ? Rgba.Lerp(col, Pearl, .75) : f > .42 ? Gold[4] : u * -.5 - v > .35 ? Shell[6] : v < .3 ? Shell[4] : Shell[2]; });
    }));

    /// <summary>Pearl balloon with a colored rim light. hue as in Irid.</summary>
    public static void Balloon(PixelCanvas c, double x, double y, double r, double hue, double lit)
    {
        c.Ellipse(new(x, y), r * .94, r, (u, v) =>
        {
            int px = (int)(x + u * r), py = (int)(y + v * r); double n = Math.Sqrt(Math.Max(0, 1 - u * u - v * v)), l = .2 + .3 * (-.55 * u - .75 * v + .3 * n), rim = n < .5 && u + v > .3 ? .2 : 0; if (Math.Pow(u + .38, 2) * 1.6 + Math.Pow(v + .45, 2) < .035) return Rgba.Lerp(Abyss, Pearl, Math.Min(1, lit * 1.15)); return Rgba.Lerp(Abyss, Shine(hue + (u - v) * .09, l + rim, px, py, 10), lit);
        }); c.Rect((int)x - 1, (int)(y + r), 2, 2, Rgba.Lerp(Abyss, Gold[4], lit));
    }
    /// <summary>A bunch of balloons on strings, breathing up and down.</summary>
    public static PixelCanvas Balloons(int w, int h, int seed, double lit, params (double x, double y, double r, double hue)[] all) => PixelCanvas.Strip(Frames(16, w, h, (c, _, t) =>
    {
        int k = 0; foreach (var (x, y, r, hue) in all) { double p = Hash(k++, 1, seed), dx = Math.Sin((t + p) * Tau) * 1.6, dy = Math.Cos((t + p) * Tau) * 2.4; double bx = x + dx, by = y + dy + 1.5; for (double j = by + r + 2; j < h; j++) { double s = (j - by - r) / (h - by - r); c.Set((int)(bx + (w / 2.0 - bx) * s * s + Math.Sin(j * .08 + p * 9 + t * Tau) * 1.6 * s * (1 - s)), (int)j, Shell[5].WithAlpha(150)); } Balloon(c, bx, by, r, hue, lit); }
    }));

    /// <summary>Lacquered column at both ends of a place; the inner 16 px are visible at the camera limit.</summary>
    public static PixelCanvas EdgePost(bool dark = false)
    {
        var c = new PixelCanvas(64, 416); c.Rect(0, 0, 40, 416, Abyss); c.Shade(20, 0, 54, 415, (x, y) => { double u = (x - 20) / 34.0, k = .06 + .3 * Math.Sin(u * Math.PI * .82); int b = Neon.Wrap(y - 30, 104); if (b < 7) return b is 0 or 6 ? Gold[1] : Pick(Gold, .16 + k * 1.3 - b * .02, x, y, .4); return Scales(x, y, 17, Teal, k * .95, 3); }); c.Rect(54, 0, 1, 416, Teal[3]); if (dark) Out(c, .4); return c;
    }

    // ---------- walkable tops ----------
    /// <summary>Three slices of a walkable deck. kind 0: lacquer booth with petals, 1: riser, 2: mirror slab, 3: speaker stack, 4: light bridge.</summary>
    public static (PixelCanvas, PixelCanvas, PixelCanvas) Deck(int kind, bool dark = false, bool hot = false)
    {
        PixelCanvas S(int e)
        {
            var c = new PixelCanvas(32, 26); int T(int x) => e < 0 ? x : 31 - x; double on = dark ? .85 : hot ? 1 : .7;
            void Cap(int w, int y1) { if (e != 0) for (int k = 0; k < w; k++) c.Rect(T(k), 2, 1, y1 - 2 - Math.Max(0, 3 - k), k == 0 ? Gold[5] : k == w - 1 ? Gold[1] : Gold[k < 3 ? 4 : 3]); }
            if (kind == 0)
            {
                c.Rect(0, 2, 32, 3, Shell[4]); c.Rect(0, 5, 32, 1, Gold[4]); c.Rect(0, 6, 32, 1, Gold[2]); c.Shade(0, 7, 31, 20, (x, y) => { double u = (Neon.Wrap(x, 16) - 7.5) / 8, v = (y - 7) / 13.0, d = Math.Sqrt(u * u + v * v); return d > 1 ? Rgba.Clear : d > .84 ? Teal[5] : d > .7 ? Teal[2] : Pick(Teal, .26 + (1 - d) * .1 - u * .08, x, y, .5); }); foreach (int x in new[] { 7, 23 }) { c.Rect(x - 1, 11, 4, 4, Gold[3]); c.Rect(x, 12, 2, 2, Rgba.Lerp(Abyss, Aqua, on)); } Cap(5, 14);
            }
            if (kind == 1) { c.Rect(0, 2, 32, 10, Shell[2]); c.Rect(0, 2, 32, 2, Shell[4]); c.Rect(0, 12, 32, 1, Gold[3]); c.Rect(0, 13, 32, 1, Abyss); c.Rect(2, 7, 28, 2, Rgba.Lerp(Abyss, C("2A8FA8"), on * .8)); c.Rect(4, 7, 24, 1, Rgba.Lerp(Abyss, C("7ADFE0"), on * .8)); Cap(5, 13); }
            if (kind == 2)
            {
                c.Shade(0, 2, 31, 11, (x, y) => { int g = Neon.Wrap(x + y * 2, 32); return g is < 6 or (> 9 and < 12) ? C("9FD9DC") : Pick(Ramp("1B2A55 2A4A78 3A7C98 5FB0B4"), .8 - (y - 2) / 13.0, x, y); }); c.Rect(0, 12, 32, 2, Gold[4]); c.Rect(0, 13, 32, 1, Gold[2]);
                foreach (int x in new[] { 8, 24 }) { c.Poly(new Pt[] { new(x, 14), new(x - 3, 19), new(x, 25), new(x + 3, 19) }, (a, b) => a < x ? C("8FD8DC") : C("4B4FA8")); c.Set(x - 1, 18, Pearl); } Cap(5, 14);
            }
            if (kind == 3) { c.Rect(0, 2, 32, 12, Shell[2]); c.Rect(0, 2, 32, 2, Shell[5]); c.Rect(0, 4, 32, 1, Shell[1]); c.Rect(0, 13, 32, 1, Gold[2]); for (int x = 4; x < 32; x += 8) { c.Rect(x, 7, 3, 3, Shell[0]); c.Set(x + 1, 8, hot ? Gold[6] : Teal[6]); } Cap(6, 14); }
            if (kind == 4)
            {   // round tubes, so it never looks like the straight lattice of the other stages
                c.Rect(0, 2, 32, 3, Shell[4]); c.Rect(0, 2, 32, 1, Shell[6]); c.Rect(0, 17, 32, 3, Shell[3]); c.Rect(0, 17, 32, 1, Shell[5]); foreach (double x in new[] { 0.0, 16, 32 }) c.Ellipse(new(x, 11), 8, 7, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .78 ? (v < 0 ? Shell[5] : Shell[3]) : d > .62 ? Shell[1] : Rgba.Clear; }); foreach (int x in new[] { 7, 23 }) { c.Rect(x - 2, 20, 6, 3, Shell[2]); c.Rect(x - 1, 22, 4, 2, hot ? Gold[6] : C("A8F0E8")); } Cap(5, 20);
            }
            c.Rect(0, 0, 32, 1, dark ? C("8FB8BC") : Lip); c.Rect(0, 1, 32, 1, dark ? C("2F5A68") : LipLow); return c;
        }
        return (S(-1), S(0), S(1));
    }

    // ---------- people ----------
    /// <summary>Festival crowd seen from the stage: round heads, feathers in the hair, light sticks swaying together. wild: everybody jumps, hands up. Nothing crosses the strip edge, so tiles may overlap.</summary>
    public static PixelCanvas Crowd(int row, bool wild)
    {
        const int w = 320; int h = new[] { 58, 82, 112 }[row]; double s = new[] { .5, .82, 1.24 }[row], gap = new[] { 14.0, 25, 41 }[row], dim = new[] { .34, .5, .62 }[row]; int n = (int)(286 / gap); var rim = wild ? C("C9A24A") : C("2FA79E");
        Rgba[][] cloth = { Violet, Teal, Shell, Ramp("0A0718 1A0F2E 351C4E 5B2E6E 8A4A92 B070B0"), Gold }; Rgba[] light = { C("4FE8E0"), C("A45CFF"), C("F2B63C"), C("1FC98B"), C("8FB8FF") };
        return PixelCanvas.Strip(Frames(8, w, h, (c, i, t) =>
        {
            foreach (int back in new[] { 1, 0 }) for (int j = 0; j < n; j++)
            {
                int id = j * 2 + back + row * 70; double x = 17 + (j + .5) * gap + (back == 1 ? gap * .5 : 0) + (Hash(id, 1, 6) - .5) * gap * .3, k = (.88 + Hash(id, 2, 6) * .22) * s, ph = Hash(id, 3, 6) * .25; if (x > w - 15 * s - 5) continue;
                double hop = wild ? Math.Abs(Math.Sin((t + ph * .6) * Tau)) * 5 * s : Math.Abs(Math.Sin((t + ph) * Math.PI)) * 1.4 * s, sway = Math.Sin((t + ph) * Tau); double top = h - (back == 1 ? 41 : 33) * k - hop; x += sway * .9 * s; Pt P(double u, double v) => new(x + u * k, top + v * k);
                var m = cloth[(int)(Hash(id, 4, 6) * 4.35)]; Rgba D(int z) => Rgba.Lerp(m[z], Night, dim + back * .12); var skin = Rgba.Lerp(C(Hash(id, 5, 6) < .5 ? "7A5648" : "4E3A48"), Night, dim + back * .1); var hair = Rgba.Lerp(new[] { C("1A1430"), C("2A3E5E"), C("3E2A5E"), C("16343A") }[(int)(Hash(id, 6, 6) * 4)], Night, dim * .8);
                bool arm = Hash(id, 7, 6) < (wild ? .72 : .6), two = wild && Hash(id, 8, 6) < .16; int side = Hash(id, 9, 6) < .5 ? -1 : 1;
                c.Poly(PixelCanvas.Smooth(new[] { P(-3, 13), P(-11, 17), P(-14, 28), P(-14, 70), P(14, 70), P(14, 28), P(11, 17), P(3, 13) }, 4), (a, b) => { double u = (a - x) / k; return u < -8 ? D(3) : u > 8 ? D(1) : D(2); }); c.Rect((int)(x - 2 * k), (int)(top + 11 * k), Math.Max(1, (int)(4 * k)), (int)Math.Max(1, 4 * k), skin);
                double hz = Hash(id, 10, 6); if (hz < .11) for (int f = -1; f <= 1; f++) { c.Limb(P(f * 2, -2), P(f * 6, -13), 1.2 * k, 2 * k, Rgba.Lerp(Teal[5], Night, dim)); if (k > .7) c.Ellipse(P(f * 6, -13), 1.5 * k, 1.8 * k, Rgba.Lerp(Amber, Night, dim)); } else if (hz < .4) foreach (int f in new[] { -1, 1 }) c.Ellipse(P(f * 5.5, -1.5), 3.6 * k, 3.6 * k, hair); else if (hz < .5) c.Ellipse(P(0, -3.5), 3.6 * k, 3.4 * k, hair);
                c.Ellipse(P(0, 6), 6.4 * k, 7.4 * k, (u, v) => v < .15 + Math.Abs(u) * .5 ? hair : skin); if (hz > .72) c.Rect((int)(x - 7 * k), (int)(top + 4 * k), Math.Max(2, (int)(14 * k)), Math.Max(1, (int)(1.6 * k)), Rgba.Lerp(light[id % 5], Night, dim));
                for (int a = (int)(x - 15 * k); a <= x + 15 * k; a++) for (int b = (int)(top - 14 * k); b < top + 30 * k; b++) if (c.Inside(a, b) && b > 0 && c.Get(a, b).A == 255 && c.Get(a, b - 1).A == 0) c.Px[b * w + a] = Rgba.Lerp(c.Get(a, b), rim, .5 - dim * .35);
                foreach (int sd in two ? new[] { -1, 1 } : new[] { side })
                {
                    if (!arm) continue; double an = sway * (wild ? 24 : 17) + sd * 9; Pt el = P(sd * 13, 6), hand = P(sd * 14 + sway * 3, -7 - Hash(id, 11, 6) * 5); c.Limb(P(sd * 10, 21), el, 3 * k, 2.4 * k, D(2)); c.Limb(el, hand, 2.3 * k, 1.8 * k, skin); if (Hash(id, 12, 6) > .8 && !wild) continue;
                    var q = light[(int)(Hash(id + sd, 13, 6) * (wild ? 5 : 4.4))]; Pt tip = hand + new Pt(0, -13 * k).Rotate(an); double g = 5 + 6 * k; for (int b = (int)(tip.Y - g); b <= hand.Y + g; b++) for (int a = (int)(Math.Min(tip.X, hand.X) - g); a <= Math.Max(tip.X, hand.X) + g; a++) { if (!c.Inside(a, b)) continue; Pt z = tip - hand, p0 = new Pt(a + .5, b + .5) - hand; double tt = Math.Clamp((p0.X * z.X + p0.Y * z.Y) / Math.Max(1, z.X * z.X + z.Y * z.Y), 0, 1), dd = (p0 - z * tt).Length / g; if (dd >= 1) continue; double e = Step((1 - dd) * .3, a, b, 6); if (e <= 0) continue; var o = c.Get(a, b); c.Px[b * w + a] = o.A < 255 ? q.WithAlpha((byte)Math.Max(o.A, 170 * e)) : Rgba.Lerp(o, q, e * .7); }
                    c.Limb(hand, tip, Math.Max(.75, 1.25 * k), Math.Max(.75, 1.25 * k), Rgba.Lerp(q, Night, dim * (wild ? .62 : .45))); if (k > .6) c.Line(hand + new Pt(0, -2), tip, Rgba.Lerp(Rgba.Lerp(q, Pearl, .5), Night, dim * (wild ? .6 : .42)));
                }
            }
        }));
    }

    /// <summary>Wide animated picture cut into two files that run in step. The builder keeps ids starting with "lava" in step, so the ids carry that prefix.</summary>
    public static void Wide(Location L, string name, double x, double y, int order, double parallax, int frames, double fps, int w, int h, Action<PixelCanvas, double> draw)
    {
        int half = w / 2; var all = Frames(frames, w, h, (c, _, t) => draw(c, t)); foreach (int s in new[] { 0, 1 }) { L.Save($"{name}_{"ab"[s]}.png", PixelCanvas.Strip(all.Select(a => { var o = new PixelCanvas(half, h); for (int j = 0; j < h; j++) Array.Copy(a.Px, j * w + s * half, o.Px, j * half, half); return o; }).ToArray())); L.Prop($"lava_{name}_{"ab"[s]}", $"{name}_{"ab"[s]}.png", x + (s - .5) * half / 32.0, y, order, frames, fps, parallax: parallax); }
    }

    /// <summary>Night sky from zenith to horizon with stars and thin round-edged veils.</summary>
    public static void Sky(PixelCanvas c, Rgba[] m, int hz, int seed, double stars, double veil)
    {
        c.Shade(0, 0, c.Width, 415, (x, y) => { double v = Math.Clamp(y / (double)hz, 0, 1), n = Fbm(x / 95.0 + Math.Sin(y / 40.0) * .3, y / 34.0, seed, 4); return Pick(m, Math.Pow(v, 1.55) * .92 + (n - .5) * veil, x, y, .95); });
        for (int i = 0; i < stars * c.Width / 4; i++) { int x = (int)(Hash(i, 1, seed) * c.Width), y = (int)(Math.Pow(Hash(i, 2, seed), 1.4) * hz * .8); double b = Hash(i, 3, seed); var q = Rgba.Lerp(c.Get(x, y), b > .7 ? Pearl : C("9FC8E8"), .35 + b * .5); c.Set(x, y, q); if (b > .93) { foreach (var (a, d) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) c.Set(x + a, y + d, Rgba.Lerp(c.Get(x + a, y + d), Pearl, .3)); } }
    }

    /// <summary>Ribbed petal, root at the bottom, for shells and canopies. deg 0 points up.</summary>
    public static void Petal(PixelCanvas c, Pt root, double deg, double len, double w, Rgba[] m, double tone, int seed, Rgba? trim = null)
    {
        Pt d = new Pt(0, -1).Rotate(deg), n = new(-d.Y, d.X); double r = len + 4; c.Shade((int)(root.X - r), (int)(root.Y - r), (int)(root.X + r), (int)(root.Y + r), (x, y) =>
        {
            Pt q = new Pt(x + .5, y + .5) - root; double t = (q.X * d.X + q.Y * d.Y) / len, s = q.X * n.X + q.Y * n.Y; if (t < 0 || t > 1) return Rgba.Clear; double hw = w * Math.Pow(Math.Sin(Math.Pow(t, .72) * Math.PI * .94 + .06), .8) * Math.Min(1, Math.Sqrt((1 - t) * 11)); if (Math.Abs(s) > hw) return Rgba.Clear; double u = s / hw, e = hw - Math.Abs(s); if (e < 1.3) return trim ?? m[Math.Min(m.Length - 1, (int)(tone * m.Length) + 3)];
            double rib = Math.Abs(Frac((u + 1) * 3) - .5); return Pick(m, tone + t * .16 - u * .13 + (rib < .06 ? -.12 : rib > .44 ? .05 : 0) + (Noise(t * 14, u * 5, seed) - .5) * .06 - (Math.Abs(u) < .05 ? -.1 : 0), x, y, .6);
        });
    }
}

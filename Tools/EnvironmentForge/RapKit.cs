using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Shared hand of the six MC Bamboo places: brick, poured concrete, subway tile, bamboo and spray paint.
/// Shapes are fat outlined letters, drips, arrows, record grooves and bamboo segments. All writing is invented.
/// </summary>
public static class Rap
{
    public static readonly Rgba Ink = C("0B0909"), Night = C("14110F"), Cream = C("FFF3D6"), Lime = C("B6E34A"), Leaf = C("7FB03A"), Jade = C("2F7D4F"), GoldC = C("F2B63C"), Brass = C("B07A24"), Sky = C("4FB8F0"), Tang = C("FF8A3D"), Lip = C("EADDB8"), LipLow = C("8C7748");
    public static readonly Rgba[] Brick = Ramp("0E0A0B 1C1113 2E191A 462520 61352A 80493A A46A52 C99A7C");
    public static readonly Rgba[] Conc = Ramp("0A0C10 12151A 1C2028 282D36 3B404B 555C69 7D8796 AEB6C0 DDE0DC");
    public static readonly Rgba[] Bam = Ramp("0A110C 122318 1B3823 2F5A34 4E7F33 7FB03A B6E34A E8F7B0");
    public static readonly Rgba[] Gold = Ramp("120C08 2A1B10 503517 80591F B07A24 F2B63C FFD98A FFF3D6");
    public static readonly Rgba[] Wood = Ramp("0D0A09 1B1411 2F2219 4A3523 6B4D31 8F6B45 B8936A");
    public static readonly Rgba[] Steel = Ramp("0B0B0E 15161B 21232B 31343F 474C59 666D7C 959DAA CBD0D3");
    public static readonly Rgba[] Paper = Ramp("2A170C 5A3216 96591F D0893A F0B860 FFDC9A FFF3D6");

    public static int X(double w) => Location.X(w);
    public static int Y(double w) => Location.Y(w);
    public static double Frac(double v) => v - Math.Floor(v);
    public static int Wrap(int a, int m) => ((a % m) + m) % m;
    public static double Lum(Rgba q) => (q.R * .3 + q.G * .56 + q.B * .14) / 255;
    static void Put(PixelCanvas c, int x, int y, Rgba q) => Rust.Put(c, x, y, q);

    /// <summary>Lights out: warm black, shapes just readable, colors nearly gone.</summary>
    public static PixelCanvas Out(PixelCanvas s, double keep, double sat = .4)
    {
        var o = new PixelCanvas(s.Width, s.Height); for (int i = 0; i < s.Px.Length; i++) { var p = s.Px[i]; if (p.A == 0) continue; double g = p.R * .3 + p.G * .55 + p.B * .15; var m = new Rgba((byte)(g * .72), (byte)(g * .78), (byte)Math.Min(255, g * .98), p.A); o.Px[i] = Rgba.Lerp(C("08080B").WithAlpha(p.A), Rgba.Lerp(m, p, sat), keep); }
        return o;
    }
    public static void Outline(PixelCanvas c, Rgba q, int times = 1) { for (int i = 0; i < times; i++) c.Outline(q, i % 2 == 1); }

    // ---------- letters ----------
    static readonly Dictionary<char, (double w, string s)> Font = new()
    {
        ['A'] = (.9, "0,1 .28,.06 .62,.06 .9,1|.16,.66 .74,.66"), ['B'] = (.8, "0,0 0,1 .55,1 .8,.78 .52,.5 .74,.24 .5,0 0,0|0,.5 .5,.5"), ['C'] = (.8, ".8,.14 .5,0 .16,.08 0,.36 0,.66 .18,.94 .5,1 .8,.86"), ['D'] = (.85, "0,0 0,1 .5,1 .82,.74 .82,.28 .5,0 0,0"),
        ['E'] = (.72, ".72,0 0,0 0,1 .72,1|0,.5 .56,.5"), ['G'] = (.85, ".8,.12 .5,0 .14,.1 0,.4 .04,.76 .3,1 .66,.96 .82,.6 .48,.58"), ['H'] = (.8, "0,0 0,1|.8,0 .8,1|0,.5 .8,.5"), ['I'] = (.18, ".09,0 .09,1"), ['J'] = (.7, ".7,0 .7,.72 .46,1 .14,.94 0,.72"), ['K'] = (.82, "0,0 0,1|.78,0 .06,.54 .82,1"),
        ['L'] = (.66, "0,0 0,1 .66,1"), ['M'] = (1.05, "0,1 .06,0 .52,.62 .98,0 1.05,1"), ['N'] = (.85, "0,1 0,0 .85,1 .85,0"), ['O'] = (.9, ".45,0 .1,.16 0,.5 .1,.84 .45,1 .8,.84 .9,.5 .8,.16 .45,0"), ['P'] = (.76, "0,1 0,0 .52,0 .76,.26 .52,.54 0,.54"), ['R'] = (.8, "0,1 0,0 .52,0 .76,.25 .52,.52 0,.52|.36,.54 .8,1"),
        ['S'] = (.8, ".78,.12 .46,0 .1,.08 .06,.36 .4,.5 .76,.64 .74,.9 .4,1 0,.88"), ['T'] = (.8, "0,0 .8,0|.4,0 .4,1"), ['U'] = (.8, "0,0 0,.7 .2,1 .6,1 .8,.7 .8,0"), ['W'] = (1.05, "0,0 .14,1 .52,.4 .9,1 1.05,0"), ['Y'] = (.8, "0,0 .4,.5 .8,0|.4,.5 .4,1"), ['Z'] = (.8, "0,0 .8,0 0,1 .8,1"),
        ['5'] = (.72, ".7,0 .06,0 .02,.44 .5,.4 .72,.68 .5,1 0,.9"), ['9'] = (.72, ".7,.4 .34,.54 .02,.3 .3,0 .7,.14 .66,.7 .4,1"), ['4'] = (.76, ".58,1 .58,0 0,.68 .76,.68"), ['-'] = (.4, "0,.5 .4,.5"), ['>'] = (.7, "0,.5 .7,.5|.4,.2 .7,.5 .4,.8"), [' '] = (.3, ""),
    };
    static List<Pt[]> Glyph(char ch) => Font[ch].s.Split('|', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Split(' ').Select(q => { var a = q.Split(','); return new Pt(double.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture)); }).ToArray()).ToList();
    static double Dist(Pt p, List<Pt[]> strokes)
    {
        double best = 1e9; foreach (var s in strokes) for (int i = 0; i + 1 < s.Length; i++) { Pt d = s[i + 1] - s[i], q = p - s[i]; double t = Math.Clamp((q.X * d.X + q.Y * d.Y) / Math.Max(1e-6, d.X * d.X + d.Y * d.Y), 0, 1), e = (q - d * t).Length; if (e < best) best = e; }
        return best;
    }
    /// <summary>Hands out every straight piece of a letter in a unit box.</summary>
    public static void Glyphs(char ch, Action<Pt, Pt> f) { foreach (var s in Glyph(ch)) for (int i = 0; i + 1 < s.Length; i++) f(s[i], s[i + 1]); }
    public static double TextWidth(string text, double h, double gap = .3) => text.Sum(ch => (Font[ch].w + gap) * h) - gap * h;

    /// <summary>Colors of one painted piece: face from top to bottom, outline, second outline, 3D block and shine.</summary>
    public record Can(string top, string low, string line = "14110F", string halo = "FFF3D6", string block = "2A1B10", string shine = "FFF3D6");
    public static readonly Can Limey = new("E8F7B0", "4E9A3A", block: "1B3823"), Skyey = new("BDEBFF", "2C78C8", block: "152A52"), Tangy = new("FFD98A", "E0602A", block: "4A1C20", halo: "BDEBFF"), Goldy = new("FFF3D6", "C8842A", block: "3A2210"), Creamy = new("FFF3D6", "8FB8C8", block: "20323C", halo: "FF8A3D"), Jadey = new("9BE08A", "1F6A5A", block: "102A2C", halo: "F2B63C"), Plum = new("F2A8C8", "7A3A9A", block: "2A1438", halo: "B6E34A");

    /// <summary>Bubble-letter piece: overlapping fat letters, 3D block, two outlines, shine and drips. x is the left end, y the top, h the height of the letters.</summary>
    public static void Piece(PixelCanvas c, string text, double x, double y, double h, Can can, int seed, double fat = .19, double blockDx = -.16, double blockDy = .18, bool arrow = true, bool drips = true, double wild = 1)
    {
        var letters = new List<(List<Pt[]> s, double x0, double y0, double x1, double y1)>(); double pen = x, th = h * fat; int n = text.Length;
        for (int i = 0; i < n; i++)
        {
            var g = Font[text[i]]; double k = 1 + (Hash(i, 1, seed) - .5) * .22 * wild + (i == 0 || i == n - 1 ? .1 * wild : 0), rot = (Hash(i, 2, seed) - .5) * 16 * wild, lift = (Hash(i, 3, seed) - .5) * h * .16 * wild, skew = (Hash(i, 4, seed) - .5) * .2 * wild; Pt mid = new(pen + g.w * h / 2, y + h / 2 + lift);
            var s = Glyph(text[i]).Select(p => p.Select(q => mid + new Pt((q.X - g.w / 2 - (q.Y - .5) * skew) * h * k, (q.Y - .5) * h * k).Rotate(rot)).ToArray()).ToList();
            if (arrow && i == n - 1) { Pt a = s[^1][^1], b = a + new Pt(h * .42, -h * .1), e = a + new Pt(h * .72, -h * .42); s.Add(new[] { a, b, e }); s.Add(new[] { e + new Pt(-h * .3, h * .02), e, e + new Pt(h * .05, h * .32) }); }
            if (s.Count > 0) { var all = s.SelectMany(p => p).ToArray(); letters.Add((s, all.Min(p => p.X), all.Min(p => p.Y), all.Max(p => p.X), all.Max(p => p.Y))); }
            pen += (g.w + .3 - .06 * wild) * h;
        }
        double line = Math.Max(1.2, h * .045), halo = line + Math.Max(1.4, h * .06), pad = th + halo + 2; Rgba top = C(can.top), low = C(can.low), lc = C(can.line), hc = C(can.halo), bc = C(can.block), sh = C(can.shine); int steps = (int)Math.Max(3, h * .2);
        void Each(Action<int, int, double, List<Pt[]>, int> f, double dx, double dy) { for (int i = 0; i < letters.Count; i++) { var l = letters[i]; for (int b = (int)(l.y0 + dy - pad); b <= l.y1 + dy + pad; b++) for (int a = (int)(l.x0 + dx - pad); a <= l.x1 + dx + pad; a++) if (c.Inside(a, b)) f(a, b, Dist(new Pt(a + .5 - dx, b + .5 - dy), l.s), l.s, i); } }
        double R(int b) => th * (.86 + .3 * Math.Clamp((b - y) / h, 0, 1));
        // halo around everything, then the block, then the faces
        for (int k = steps; k >= 0; k -= 2) { double q = k / (double)steps; Each((a, b, d, _, _) => { if (d < R(b) + halo) Put(c, a, b, hc); }, blockDx * h * q, blockDy * h * q); }
        for (int k = steps; k >= 0; k--) { double q = k / (double)steps; Each((a, b, d, _, _) => { if (d < R(b) + line * .8) Put(c, a, b, k == steps ? lc : (a + b) % 5 == 0 ? Rgba.Lerp(bc, low, .28) : bc); }, blockDx * h * q, blockDy * h * q); }
        Each((a, b, d, s, i) =>
        {
            double r = R(b); if (d >= r + line) return; if (d >= r) { Put(c, a, b, lc); return; }
            double v = Math.Clamp((b - y) / h, 0, 1), wave = v + Math.Sin(a * 7 / h + i) * .07; var q = wave < .3 ? top : wave < .4 ? Rgba.Lerp(top, low, (a + b) % 2 == 0 ? .2 : .5) : wave < .66 ? Rgba.Lerp(top, low, .55) : wave < .74 ? Rgba.Lerp(top, low, (a + b) % 2 == 0 ? .6 : .95) : low;
            double gx = Dist(new Pt(a + 1.5, b + .5), s) - d, gy = Dist(new Pt(a + .5, b + 1.5), s) - d; bool lit = -gx * .55 - gy * .85 > .55; if (h > 16 && lit && d > r * .5 && d < r * .5 + Math.Max(1.1, h * .045)) q = sh; else if (gx * .5 + gy * .85 > .5 && d > r * .72) q = Rgba.Lerp(low, lc, .4);
            if (h > 26 && v > .62) { double bx = Wrap(a + (b / 5 % 2) * 3, 6) - 2.5, by = b % 5 - 2; if (bx * bx + by * by < (v - .6) * 9) q = Rgba.Lerp(q, top, .4); } Put(c, a, b, q);
        }, 0, 0);
        if (drips) for (int k = 0; k < n * 2; k++)
        {
            int a = (int)(x + Hash(k, 7, seed) * (pen - x)), b0 = -1; for (int b = (int)(y + h * 1.5); b > y; b--) if (c.Inside(a, b) && c.Get(a, b).A > 0) { b0 = b; break; } if (b0 < 0) continue; var q = Hash(k, 9, seed) < .5 ? hc : bc; int len = (int)(h * (.14 + .5 * Math.Pow(Hash(k, 8, seed), 2))); for (int j = 0; j < len; j++) Put(c, a, b0 + j, q); if (len > 6) { Put(c, a + 1, b0 + len - 2, q); Put(c, a + 1, b0 + len - 1, q); }
        }
    }

    /// <summary>One-line handstyle in a single color with an underline, sometimes a crown or a star.</summary>
    public static void Tag(PixelCanvas c, string text, double x, double y, double h, Rgba q, int seed, double th = .8, bool extras = true)
    {
        double pen = x; var all = new List<Pt[]>(); for (int i = 0; i < text.Length; i++) { var g = Font[text[i]]; double k = i == 0 ? 1.35 : .8 + Hash(i, 1, seed) * .35, dy = (Hash(i, 2, seed) - .5) * h * .25; foreach (var s in Glyph(text[i])) all.Add(s.Select(p => new Pt(pen + (p.X + (1 - p.Y) * .35) * h * k * .8, y + dy + p.Y * h * k - (k - 1) * h * .5)).ToArray()); pen += (g.w * k * .8 + .2) * h; }
        if (extras) { all.Add(new[] { new Pt(pen, y + h * 1.05), new Pt(x - h * .1, y + h * 1.38), new Pt(pen + h * .3, y + h * 1.3) }); if (Hash(3, 3, seed) > .5) { double cx = x + (pen - x) * .4, cy = y - h * .55; all.Add(new[] { new Pt(cx - h * .4, cy), new Pt(cx - h * .5, cy - h * .5), new Pt(cx - h * .2, cy - h * .2), new Pt(cx, cy - h * .65), new Pt(cx + h * .2, cy - h * .2), new Pt(cx + h * .5, cy - h * .5), new Pt(cx + h * .4, cy), new Pt(cx - h * .4, cy) }); } }
        foreach (var s in all) for (int i = 0; i + 1 < s.Length; i++) c.Limb(s[i], s[i + 1], th, th * .8, q);
        for (int k = 0; k < 2; k++) { int a = (int)(x + Hash(k, 5, seed) * (pen - x)); if (th > .9) c.Rect(a, (int)(y + h * 1.1), 1, (int)(h * (.3 + Hash(k, 6, seed) * .8)), q); }
    }

    /// <summary>Paint thrown at a surface: core, spikes, drops and runs.</summary>
    public static void Splat(PixelCanvas c, double cx, double cy, double r, Rgba q, int seed, double squash = 1, bool runs = true)
    {
        c.Shade((int)(cx - r * 2), (int)(cy - r * 2 * squash), (int)(cx + r * 2), (int)(cy + r * 2 * squash), (x, y) => { double dx = x + .5 - cx, dy = (y + .5 - cy) / squash, a = Math.Atan2(dy, dx) / Tau, d = Math.Sqrt(dx * dx + dy * dy); double e = .64 + .95 * Math.Pow(Noise((a + 1) * 19, 1, seed, 19), 3.4) + (Noise((a + 1) * 6, 2, seed, 6) - .5) * .24; return d < r * e ? (d < r * e * .8 && dx + dy < -r * .35 && d > r * .3 ? Rgba.Lerp(q, Cream, .3) : q) : Rgba.Clear; });
        for (int k = 0; k < 9; k++) { double a = Hash(k, 1, seed) * Tau, d = r * (1.15 + Hash(k, 2, seed) * .9), z = r * (.05 + .1 * Hash(k, 3, seed)); c.Ellipse(new(cx + Math.Cos(a) * d, cy + Math.Sin(a) * d * squash), Math.Max(.7, z), Math.Max(.7, z * squash), q); }
        if (runs) for (int k = 0; k < 3; k++) { int a = (int)(cx + (Hash(k, 4, seed) - .5) * r * 1.3); c.Rect(a, (int)cy, r > 9 ? 2 : 1, (int)(r * (1 + Hash(k, 5, seed) * 1.5)), q); }
    }

    /// <summary>Three-pointed crown, the mark of his crew.</summary>
    public static void Crown(PixelCanvas c, double cx, double cy, double s, Rgba q, Rgba line)
    {
        var o = new PixelCanvas((int)(s * 3) + 6, (int)(s * 2) + 6); double x = o.Width / 2.0, y = o.Height - 4; o.Poly(new Pt[] { new(x - s, y), new(x - s * 1.25, y - s * 1.1), new(x - s * .5, y - s * .55), new(x, y - s * 1.5), new(x + s * .5, y - s * .55), new(x + s * 1.25, y - s * 1.1), new(x + s, y) }, q); foreach (double u in new[] { -1.25, 0, 1.25 }) o.Ellipse(new(x + s * u, y - s * (u == 0 ? 1.55 : 1.15)), s * .16 + .6, s * .16 + .6, q); Outline(o, line, 1); c.Blit(o, (int)(cx - x), (int)(cy - y));
    }

    /// <summary>Painted arrow along a bow.</summary>
    public static void Arrow(PixelCanvas c, Pt a, Pt m, Pt b, double w, Rgba q, Rgba line)
    {
        var o = new PixelCanvas(c.Width, c.Height); Pt p = a; for (int i = 1; i <= 14; i++) { double t = i / 14.0 * .9; Pt z = a * ((1 - t) * (1 - t)) + m * (2 * t * (1 - t)) + b * (t * t); o.Limb(p, z, w * (.4 + t * .6), w * (.4 + t * .6), q); p = z; } Pt d = b - p; d *= 1 / Math.Max(.01, d.Length); Pt n = new(-d.Y, d.X); o.Poly(new[] { p + n * (w * 2.6), b + d * (w * 2), p - n * (w * 2.6) }, q); Outline(o, line, 2); c.Blit(o, 0, 0);
    }

    // ---------- paint on walls ----------
    /// <summary>Puts paint on a wall so that joints, grain and light of the wall stay visible.</summary>
    public static void PaintOn(PixelCanvas wall, PixelCanvas paint, double strength, double level = 1)
    {
        for (int y = 0; y < wall.Height; y++) for (int x = 0; x < wall.Width; x++)
        {
            var p = paint.Get(x, y); if (p.A == 0) continue; var w = wall.Get(x, y); if (w.A == 0) continue; double l = 0; int n = 0; foreach (var (a, b) in new[] { (0, 0), (-5, 0), (5, 0), (0, -4), (0, 4), (3, 3), (-3, -3) }) { var z = wall.Get(x + a, y + b); if (z.A == 0) continue; l += Lum(z); n++; }
            double k = Math.Clamp((Lum(w) + .03) / (l / n + .03), .62, 1.22) * level; if (Hash(x / 2, y / 2, 5) > .985) k *= .7; byte F(byte v) => (byte)Math.Min(255, v * k); Put(wall, x, y, Rgba.Lerp(w, new(F(p.R), F(p.G), F(p.B)), strength * p.A / 255.0));
        }
    }

    /// <summary>The same paint as light: strong colors shine, black lines stay dark, and a soft bloom lies around it. Transparent elsewhere.</summary>
    public static PixelCanvas Lit(PixelCanvas paint, int radius, double bloom, double floorY = 1e9)
    {
        int w = paint.Width, h = paint.Height; var f = new double[4][]; for (int k = 0; k < 4; k++) f[k] = new double[w * h];
        for (int i = 0; i < w * h; i++) { var p = paint.Px[i]; if (p.A == 0) continue; int mx = Math.Max(p.R, Math.Max(p.G, p.B)), mn = Math.Min(p.R, Math.Min(p.G, p.B)); double s = Math.Pow(mx / 255.0, 1.6) * (.45 + .55 * (mx - mn) / Math.Max(1.0, mx)) * p.A / 255; f[0][i] = p.R * s; f[1][i] = p.G * s; f[2][i] = p.B * s; f[3][i] = s; }
        for (int pass = 0; pass < 2; pass++) for (int k = 0; k < 4; k++)
        {
            var g = new double[w * h]; for (int y = 0; y < h; y++) { double s = 0; for (int x = -radius; x < w; x++) { if (x + radius < w) s += f[k][y * w + x + radius]; if (x - radius - 1 >= 0) s -= f[k][y * w + x - radius - 1]; if (x >= 0) g[y * w + x] = s / (2 * radius + 1); } }
            var e = new double[w * h]; for (int x = 0; x < w; x++) { double s = 0; for (int y = -radius; y < h; y++) { if (y + radius < h) s += g[(y + radius) * w + x]; if (y - radius - 1 >= 0) s -= g[(y - radius - 1) * w + x]; if (y >= 0) e[y * w + x] = s / (2 * radius + 1); } } f[k] = e;
        }
        var o = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int i = y * w + x; var p = paint.Px[i]; double a = f[3][i]; if (y > floorY) continue;
            if (p.A > 0) { double l = Math.Max(p.R, Math.Max(p.G, p.B)) / 255.0; if (l > .42) { byte B(byte v) => (byte)Math.Min(255, v * 1.06 + 8); o.Px[i] = new(B(p.R), B(p.G), B(p.B), (byte)(p.A * Math.Min(1, .45 + l * .55))); continue; } }
            double q = Rust.Step(Math.Min(1, a * bloom), x, y, 7); if (q <= 0 || a < 1e-4) continue; o.Px[i] = new((byte)Math.Min(255, f[0][i] / a), (byte)Math.Min(255, f[1][i] / a), (byte)Math.Min(255, f[2][i] / a), (byte)(150 * q));
        }
        return o;
    }

    // ---------- surfaces ----------
    public static Rgba Bricks(int x, int y, double tone, int seed, int bw = 12, int bh = 6)
    {
        int j = (int)Math.Floor(y / (double)bh), a = Wrap(x + Wrap(j, 2) * bw / 2, bw), b = Wrap(y, bh), i = (int)Math.Floor((x + Wrap(j, 2) * bw / 2) / (double)bw); double t = tone + (Fbm(x / 52.0, y / 40.0, seed, 3) - .5) * .4; if (a == 0 || b == 0) return Pick(Brick, t * .42, x, y, .3); double z = Hash(i, j, seed); t += (z - .5) * .13; if (b == 1) t += .07; if (b == bh - 1) t -= .05; if (z > .965) t -= .14; return Pick(Brick, t, x, y, .35);
    }
    /// <summary>Glazed running-bond wall tile; some are gone and show the mortar bed.</summary>
    public static Rgba Tiles(int x, int y, double tone, int seed, Rgba[] m, int tw = 12, int th = 7, double gone = .05)
    {
        int j = (int)Math.Floor(y / (double)th), o = Wrap(j, 2) * tw / 2, a = Wrap(x + o, tw), b = Wrap(y, th), i = (int)Math.Floor((x + o) / (double)tw); double z = Hash(i, j, seed), big = Fbm(x / 60.0, y / 44.0, seed + 3, 3), t = tone + (big - .5) * .36; if (z < gone * (big > .55 ? 5 : .4)) return Pick(Conc, t * .55 + (Hash(x, y, seed) - .5) * .07, x, y, .5); if (a == 0 || b == 0) return Pick(m, t - .15, x, y, .2); t += (z - .5) * .07; if (b == 1 && a > 1) t += .09; if (a == 1) t += .05; if (b == th - 1) t -= .05; double run = Noise(x / 2.4, y / 90.0, seed + 6) * Noise(x / 15.0, y / 60.0, seed + 8); return Pick(m, t - Math.Max(0, run - .36) * .7, x, y, .3);
    }

    // ---------- bamboo, lanterns, sound ----------
    /// <summary>Bamboo cane with knots. lit 0..1; joints every len pixels.</summary>
    public static void Cane(PixelCanvas c, Pt a, Pt b, double r, Rgba[] m, double lit, int seed = 1, double len = 26)
    {
        double all = (b - a).Length; c.Limb(a, b, r, r, (t, s) => { double p = Wrap((int)(t * all + seed * 7), (int)len), v = .5 + s * -.32 + (p < 1 ? .3 : p < 2 ? -.35 : p > len - 2.5 ? .12 : 0) - Math.Abs(s) * .14; return Pick(m, v * lit, (int)(t * all), (int)(s * 8), .2); });
        Pt d = (b - a) * (1 / Math.Max(.01, all)), n = new(-d.Y, d.X); for (double p = len - seed * 7 % len; p < all; p += len) { Pt q = a + d * p; c.Limb(q - n * (r + .6), q + n * (r + .6), .7, .7, m[Math.Clamp((int)(lit * 5), 1, m.Length - 2)]); }
    }
    public static void Leaves(PixelCanvas c, double x, double y, int n, double len, Rgba[] m, double lit, int seed, double sway = 0)
    {
        for (int k = 0; k < n; k++) { double a = (Hash(k, 1, seed) - .5) * 210 + 90 * Math.Sign(Hash(k, 2, seed) - .5) * .4 + sway * (3 + 5 * Hash(k, 4, seed)); Pt s = new(x + (Hash(k, 3, seed) - .5) * len * .5, y + (Hash(k, 5, seed) - .5) * len * .4), d = new Pt(0, 1).Rotate(a), e = s + d * (len * (.6 + .5 * Hash(k, 6, seed))), h = s + d * (len * .35); double w = len * .085 + .3; var q = Pick(m, lit * (.45 + .5 * Hash(k, 7, seed)), k, k, 0); c.Limb(s, h, .5, w, q); c.Limb(h, e, w, .2, q); }
    }

    /// <summary>Paper lantern on a cord with a painted mark and tassel. glow 0..1.</summary>
    public static void Lantern(PixelCanvas c, double x, double y, double r, double glow, Rgba mark, int kind, double swing = 0, double tall = 1.15)
    {
        Pt o = new(x + swing, y); double R = r * tall; c.Ellipse(o, r, R, (u, v) => { double e = Math.Sqrt(u * u + v * v), rib = Frac((v * .5 + .5) * 6); double t = glow * (1.05 - e * e * .62) + (rib < .16 ? -.13 : 0) - Math.Max(0, u) * .12; return Pick(Paper, t, (int)(o.X + u * r), (int)(o.Y + v * R), .5); });
        void M(double u, double v, double w, double h) { for (int b = (int)(o.Y + (v - h) * R); b <= o.Y + (v + h) * R; b++) for (int a = (int)(o.X + (u - w) * r); a <= o.X + (u + w) * r; a++) if (c.Get(a, b).A > 0) Put(c, a, b, Rgba.Lerp(mark, Ink, .5 - glow * .35)); }
        if (kind == 0) { M(-.32, 0, .1, .42); M(0, -.05, .1, .5); M(.32, 0, .1, .42); M(0, .38, .42, .07); } else if (kind == 1) c.Ellipse(o, r * .5, r * .5, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .3 && (d < .62 || d > .8) ? Rgba.Lerp(mark, Ink, .4 - glow * .3) : Rgba.Clear; }); else { M(0, -.2, .4, .08); M(0, .2, .4, .08); M(0, 0, .08, .55); }
        int cw = (int)Math.Max(2, r * .55); c.Rect((int)(o.X - cw), (int)(o.Y - R - 1), cw * 2, 3, Wood[2]); c.Rect((int)(o.X - cw), (int)(o.Y - R - 1), cw * 2, 1, Wood[4]); c.Rect((int)(o.X - cw), (int)(o.Y + R - 1), cw * 2, 3, Wood[1]); c.Rect((int)o.X, (int)(o.Y + R + 2), 1, (int)(r * .6), Gold[4]); c.Rect((int)o.X - 1, (int)(o.Y + R + 2 + r * .6), 3, (int)Math.Max(2, r * .45), Gold[3]);
    }
    /// <summary>Lantern on a cord as a loop: hangs from the top edge, sways a little, its flame breathes.</summary>
    public static PixelCanvas LanternLoop(int w, int h, int cord, double r, Rgba mark, int kind, double glow = .9, int seed = 1) => PixelCanvas.Strip(Frames(16, w, h, (c, i, t) =>
    {
        double s = Math.Sin(t * Tau) * 1.7, g = glow * (.95 + .05 * Math.Sin(t * Tau * 2 + seed) + .03 * Math.Sin(t * Tau * 3)); double y = cord + r * 1.15; for (int j = 0; j < cord + 2; j++) c.Set((int)(w / 2.0 + s * j / cord), j, Wood[2]); Lantern(c, w / 2.0, y, r, g, mark, kind, s); Halo(c, w / 2.0 + s, y, r * 2.1, C("F0A850"), (int)(62 * g), 4);
    }));

    /// <summary>Boom box: two cones, tape window, tuner, buttons and a handle. push moves the cones, meter 0..1 lights the bars, on turns its lights up.</summary>
    public static void Box(PixelCanvas c, int x, int y, int w, int h, double push, double meter, double tone, Rgba glow, double on = 1, int seed = 0)
    {
        var m = Steel; int top = h / 4; for (int k = 0; k < 2; k++) { c.Rect(x + w / 6, y - h / 5 + k, w * 2 / 3, 1, Rgba.Lerp(Ink, k == 0 ? m[6] : m[3], tone)); } foreach (int s in new[] { w / 6, w * 5 / 6 - 2 }) c.Rect(x + s, y - h / 5, 2, h / 5 + 1, Rgba.Lerp(Ink, m[4], tone));
        c.Shade(x, y, x + w - 1, y + h - 1, (a, b) => { int e = Math.Min(Math.Min(a - x, x + w - 1 - a), Math.Min(b - y, y + h - 1 - b)); if (e == 0 && (a == x || a == x + w - 1) && (b == y || b == y + h - 1)) return Rgba.Clear; double t = e == 0 ? (b == y || a == x ? .72 : .2) : e == 1 ? .42 : .34 - (b - y) / (double)h * .1; return Rgba.Lerp(Ink, Pick(m, t, a, b, .3), tone); });
        double r = Math.Min((h - top) / 2.0 - 1.5, w * .235); double cy = y + top + (h - top) / 2.0 - .5; foreach (double cx in new[] { x + r + 3, x + w - r - 3 }) c.Ellipse(new(cx, cy), r, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); int a = (int)(cx + u * r), b = (int)(cy + v * r); var q = d > 1 - 1.5 / r ? m[v < 0 ? 6 : 3] : d > (r < 11 ? .64 : .74) ? Rgba.Lerp(m[1], glow, .16 + .76 * on * (.5 + .5 * push)) : d > .34 + push * .06 ? Pick(m, .1 + .16 * push + Math.Pow(Math.Max(0, -u * .6 - v * .8), 2) * .3, a, b, .3) : u + v < -.1 ? m[5] : m[3]; return Rgba.Lerp(Ink, q, tone); });
        int mx = x + (int)(2 * r) + 5, mw = w - (int)(4 * r) - 10; if (mw > 5) { int my = y + top + 2, mh = h - top - 6; c.Rect(mx, my, mw, mh, Rgba.Lerp(Ink, m[1], tone)); int dh = mh / 2; c.Rect(mx + 1, my + 1, mw - 2, dh - 1, Rgba.Lerp(Ink, Rgba.Lerp(Gold[2], glow, .25 * on), tone)); foreach (int s in new[] { mw / 3, mw * 2 / 3 }) { c.Rect(mx + s - 1, my + dh / 2, 2, 2, Rgba.Lerp(Ink, Cream, tone * .8)); } for (int k = 0; k * 3 < mw - 2; k++) { int bh = (int)((mh - dh - 1) * Math.Clamp(meter * (.5 + .8 * Hash(k, seed, 4)), .15, 1)); c.Rect(mx + 1 + k * 3, my + mh - bh, 2, bh, Rgba.Lerp(Ink, Rgba.Lerp(m[2], k % 3 == 2 ? GoldC : glow, on), Math.Min(1, tone + .1))); } }
        c.Rect(x + 4, y + 3, w - 8, top - 4, Rgba.Lerp(Ink, m[1], tone)); c.Rect(x + 5, y + 4, w / 2 - 6, Math.Max(1, top - 6), Rgba.Lerp(Ink, Rgba.Lerp(Gold[2], GoldC, .75 * on), tone)); for (int k = 0; k < 4; k++) c.Rect(x + w / 2 + 3 + k * 5, y + 4, 3, Math.Max(1, top - 6), Rgba.Lerp(Ink, k == 1 ? Tang : m[5], tone * .8));
    }
    /// <summary>Beat of the boxes over a loop: boom, bap, boom boom, bap, the third a hair late.</summary>
    public static double Beat(double t) { double v = 0; foreach (double b in new[] { 0, .25, .56, .645, .77 }) { double d = Frac(t - b); v = Math.Max(v, Math.Exp(-d * 16)); } return v; }
    public static PixelCanvas BoxLoop(int w, int h, Rgba glow, double tone, int seed, bool halo = false) => PixelCanvas.Strip(Frames(16, w + (halo ? 48 : 8), h + h / 5 + (halo ? 26 : 4), (c, i, t) => { double b = Beat(t), base0 = halo ? .82 : .55; int ox = (c.Width - w) / 2, oy = c.Height - h - 1; Box(c, ox, oy, w, h, b, .35 + .6 * b, tone, glow, base0 + (1 - base0) * b, seed); c.Outline(Ink); if (halo) Halo(c, c.Width / 2.0, oy + h * .55, w * .8, glow, (int)(104 + 70 * b), 6); }));

    /// <summary>Record seen from above at an angle, spinning. a is the turn in 0..1.</summary>
    public static void Disc(PixelCanvas c, double cx, double cy, double rx, double ry, double a, Rgba label, double tone = 1) => c.Ellipse(new(cx, cy), rx, ry, (u, v) =>
    {
        double d = Math.Sqrt(u * u + v * v), th = Math.Atan2(v, u) / Tau; if (d < .07) return Ink; if (d < .34) return Rgba.Lerp(Ink, Frac(th - a) < .16 ? Cream : d > .29 ? Rgba.Lerp(label, Ink, .3) : label, tone); double s = Math.Pow(Math.Abs(Math.Cos((th + .12) * Tau)), 14) * .42; double g = (int)(d * rx) % 3 == 0 ? .05 : .13; return Rgba.Lerp(Ink, Pick(Steel, d > .95 ? .34 : g + s * (.7 + .3 * Math.Sin((th * 3 - a * 3) * Tau)), (int)(u * rx), (int)(v * ry), .3), tone);
    });

    public static void Crate(PixelCanvas c, int x, int y, int w, int h, int seed, double tone = 1, bool records = true)
    {   // milk-crate lattice with sleeves standing in it
        if (records) for (int k = 0; k < w / 3; k++) { int a = x + 2 + k * 3, up = 3 + (int)(Hash(k, 1, seed) * 5); var q = new[] { Tang, Sky, Leaf, GoldC, Cream, Conc[6], Brick[5] }[(int)(Hash(k, 2, seed) * 7)]; c.Rect(a, y - up, 2, up, Rgba.Lerp(Ink, q, tone * .62)); c.Rect(a + 2, y - up + 1, 1, up, Ink); }
        var m = new[] { Bam, Steel, Gold, Brick }[seed % 4]; c.Shade(x, y, x + w - 1, y + h - 1, (a, b) => { int i = a - x, j = b - y; bool e = i < 2 || j < 3 || i >= w - 2 || j >= h - 2; if (e) return Rgba.Lerp(Ink, Pick(m, j == 0 ? .72 : i == 0 ? .6 : .42, a, b, .2), tone); bool g = (i - 2) % 6 < 2 || (j - 3) % 5 < 1; return Rgba.Lerp(Ink, g ? m[2] : m[0], tone); });
    }
    public static void SprayCan(PixelCanvas c, int x, int foot, Rgba q, double tone = 1) { c.Rect(x, foot - 9, 4, 9, Rgba.Lerp(Ink, q, tone * .8)); c.Rect(x, foot - 9, 1, 9, Rgba.Lerp(Ink, Rgba.Lerp(q, Cream, .5), tone * .8)); c.Rect(x + 3, foot - 9, 1, 9, Rgba.Lerp(Ink, q, tone * .5)); c.Rect(x, foot - 6, 4, 2, Rgba.Lerp(Ink, Cream, tone * .7)); c.Rect(x + 1, foot - 11, 2, 2, Rgba.Lerp(Ink, Steel[6], tone)); }

    // ---------- light ----------
    /// <summary>Old theatre can on a yoke with one fixed cone. The cone thins out before it reaches the fighters unless full is set.</summary>
    public static PixelCanvas Spot(int w, int h, double lean, double wide, Rgba col, int alpha, double swing = 0, int frames = 1, bool full = false) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        double deg = lean + Math.Sin(t * Tau) * swing; Pt o = new(w / 2.0, 14), d = new Pt(0, 1).Rotate(-deg), n = new(d.Y, -d.X); double len = h - 16; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            Pt q = new Pt(x + .5, y + .5) - o; double al = q.X * d.X + q.Y * d.Y - 9, sd = Math.Abs(q.X * n.X + q.Y * n.Y); if (al < 0) continue; double u = sd / (6 + al * wide), v = al / len; if (u > 1 || v > 1) continue; double dust = .82 + .36 * Fbm(x / 23.0 + Math.Cos(t * Tau) * .5, y / 17.0 + Math.Sin(t * Tau) * .5, 6, 2); double s = Rust.Step((full ? 1 - v * .5 : Math.Pow(1 - v, 1.1)) * (u < .7 ? 1 : (1 - u) / .3) * dust * .9, x, y, 8); if (s > 0) c.Set(x, y, col.WithAlpha((byte)(alpha * s)));
        }
        c.Rect(w / 2 - 1, 0, 2, 6, Steel[3]); c.Limb(o - d * 7, o + d * 6, 5, 6.5, (a, s) => a > .86 ? Cream : Pick(Steel, .34 - s * .22 + (Frac(a * 4) < .25 ? -.12 : 0), 0, 0)); c.Limb(o + d * 7 - n * 7, o + d * 10 - n * 9, .8, .8, Steel[4]); c.Limb(o + d * 7 + n * 7, o + d * 10 + n * 9, .8, .8, Steel[2]);
    }));

    // ---------- floors ----------
    /// <summary>Walkable ground seen a little from above. kind 0: wet asphalt, 1: station platform, 2: broken terminal floor. paint: marks lying flat on it; glow: middle of the pool of light, or -1.</summary>
    public static PixelCanvas Ground(PixelCanvas src, int kind, int seed, double wet, Action<PixelCanvas> marks, Func<int, int, Rgba> front, double tone = 1)
    {
        var c = new PixelCanvas(src.Width, 80); int w = c.Width, fy = Y(0); var smear = new Rgba[w, 30]; var m = kind == 0 ? Ramp("0C0A0C 141115 1E1A1F 2A262B 3A353A 4E484B 6A6262") : kind == 1 ? Ramp("0D0E12 171A20 232730 31363F 444A54 5E6570 808893") : Ramp("0F0C0B 1B1614 2A221F 3A302B 4E423A 685A4E 8A7866");
        for (int d = 0; d < 30; d++) for (int x = 0; x < w; x++) { int a = 3 + d * 8, wob = (int)Math.Round(Math.Sin(d * .9 + x * .05) * (.7 + d * .03)); double r = 0, g = 0, b = 0; for (int j = 0; j < 12; j += 2) { var p = src.Get(Math.Clamp(x + wob, 0, w - 1), Math.Max(0, fy - a - j)); r += p.R; g += p.G; b += p.B; } smear[x, d] = new((byte)(r / 6), (byte)(g / 6), (byte)(b / 6)); }
        c.Shade(0, 2, w - 1, 29, (x, y) =>
        {
            double v = (y - 2) / 28.0; int sk = (int)(x + (x - w / 2.0) * v * .1); double t = .5 - v * .2 + (Fbm(x / 40.0, y / 9.0, seed, 3) - .5) * .4; Rgba dry;
            if (kind == 0) { t += (Hash(x, y, seed) - .5) * .12; double cr = Math.Abs(Fbm(x / 26.0, y / 9.0, seed + 9, 3) - .5); if (cr < .012) t -= .2; }
            else if (kind == 1) { int row = y < 7 ? 0 : y < 14 ? 1 : 2, tw = 26 + row * 6, a = Wrap(sk + row * 13, tw); if (a == 0 || y is 7 or 14 or 23) t -= .2; else if (a == 1 || y is 8 or 15 or 24) t += .07; t += (Hash((sk + row * 13) / tw, row, seed) - .5) * .12; }
            else { int row = y < 9 ? 0 : 1, tw = 40 + row * 8, a = Wrap(sk + row * 20, tw); bool alt = Wrap((sk + row * 20) / tw + row, 2) == 0; t += alt ? .05 : -.09; if (a == 0 || y == 9) t -= .18; double cr = Math.Abs(Fbm(x / 30.0, y / 10.0, seed + 9, 3) - .5); if (cr < .014) t -= .3; }
            dry = Pick(m, t, x, y, .5); var mir = smear[x, Math.Min(29, y - 2)]; double pud = Fbm(x / 60.0, y / 9.0, seed + 40, 3) + wet - Math.Abs(v - .5) * .16 - .5; if (pud < 0) return Rgba.Lerp(dry, mir, kind == 1 ? .3 : .22); if (pud < .014) return Rgba.Lerp(mir, Conc[7], .28); return Rgba.Lerp(mir, C("101218"), .12 + v * .2);
        });
        marks?.Invoke(c); if (tone < 1) for (int i = 0; i < c.Px.Length; i++) c.Px[i] = Rgba.Lerp(Ink, c.Px[i], tone);
        for (int x = 0; x < w; x++) { bool chip = Noise(x / 6.0, 1, seed + 3) > .82; c.Px[x] = chip ? C("B8A880") : Lip; c.Px[w + x] = LipLow; c.Px[30 * w + x] = kind == 1 ? Conc[6] : m[5]; c.Px[31 * w + x] = m[2]; c.Px[32 * w + x] = Ink; } c.Shade(0, 33, w - 1, 79, front); return c;
    }
    /// <summary>Cardboard laid out for dancing: flattened boxes taped together, seen from above at an angle.</summary>
    public static void Mat(PixelCanvas c, double x, double w, double y0 = 5, double y1 = 25, int seed = 1, double tone = .62)
    {
        double a = X(x), b = X(x + w), mid = c.Width / 2.0; var m = Ramp("1E140E 3A281A 5A3F28 7A5838 9A7450 B89470"); c.Shade((int)a - 20, (int)y0, (int)b + 20, (int)y1, (px, py) => { double v = (py - y0) / (y1 - y0), k = 1 + (py - 2) / 28.0 * .1, sx = mid + (px - mid) / k; double e = Math.Sin(py * .8 + seed) * .8; if (sx < a + e || sx > b + e) return Rgba.Clear; double u = (sx - a) / (b - a); double t = .46 - v * .08 + (Fbm(px / 30.0, py / 6.0, seed, 2) - .5) * .25; int f = (int)(u * 3); double fu = Frac(u * 3); if (fu * (b - a) / 3 < 1.2) t -= .24; if (py == (int)y1 || py == (int)y0) t += py == (int)y0 ? .16 : -.2; bool tape = Math.Abs(fu - .5) < .02 + f * .002 && v > .1; if (tape) t += .15; if (Wrap((int)sx, 4) == 0) t -= .03; return Rgba.Lerp(Ink, Pick(m, t, px, py, .4), tone); });
    }
    public static void FloorText(PixelCanvas c, string s, double x, double y, double h, Rgba q, double alpha, int seed, double squash = .4) { var o = new PixelCanvas((int)(TextWidth(s, h) + h * 2), (int)(h * 3)); Tag(o, s, h * .5, h * .9, h, q, seed, Math.Max(1, h * .1)); for (int j = 0; j < o.Height * squash; j++) for (int i = 0; i < o.Width; i++) { var p = o.Get(i, (int)(j / squash)); int py = (int)y + j; if (p.A > 0 && py is > 2 and < 29) c.Set(X(x) + i, py, q.WithAlpha((byte)(255 * alpha))); } }

    // ---------- walkable tops ----------
    /// <summary>Three slices of a walkable deck. 0: fire escape, 1: dumpster lid, 2: bamboo scaffold, 3: car roof, 4: station sign, 5: crash catwalk.</summary>
    public static (PixelCanvas, PixelCanvas, PixelCanvas) Deck(int kind, double tone = 1, Rgba[] body = null)
    {
        PixelCanvas S(int e)
        {
            var c = new PixelCanvas(32, 26); int T(int x) => e < 0 ? x : 31 - x; Rgba Q(Rgba q) => Rgba.Lerp(Ink, q, tone);
            if (kind == 0) { c.Rect(0, 2, 32, 3, Q(Steel[3])); c.Rect(0, 5, 32, 1, Q(Ink)); for (int x = 1; x < 32; x += 4) c.Rect(x, 6, 2, 4, Q(Steel[2])); c.Rect(0, 10, 32, 3, Q(Steel[4])); c.Rect(0, 10, 32, 1, Q(Steel[5])); c.Rect(0, 12, 32, 1, Q(Steel[1])); if (e != 0) { for (int k = 0; k < 4; k++) c.Rect(T(k), 2, 1, 12, Q(Steel[k == 0 ? 5 : 3])); for (int k = 0; k < 12; k++) c.Rect(T(4 + k), 13, 1, Math.Max(0, 11 - k), Q(Steel[k == 0 ? 3 : 2])); } }
            if (kind == 1) { c.Rect(0, 2, 32, 4, Q(Bam[3])); c.Rect(0, 2, 32, 1, Q(Bam[4])); c.Rect(0, 6, 32, 2, Q(Bam[1])); if (e != 0) for (int k = 0; k < 3; k++) c.Rect(T(k), 2, 1, 6, Q(Bam[k == 0 ? 4 : 2])); foreach (int x in new[] { 8, 24 }) c.Rect(x - 2, 4, 5, 2, Q(Bam[1])); }
            if (kind == 2) { for (int k = 0; k < 3; k++) { double y = 4 + k * 3.4; c.Shade(0, (int)y - 2, 31, (int)y + 1, (x, b) => Q(Pick(Wood, .62 - k * .16 - (b - y) * .09 + (Wrap(x + k * 9, 32) is 0 ? -.3 : 0) + (Noise(x / 7.0, k, 3) - .5) * .2, x, b, .3))); } c.Limb(new(0, 14), new(32, 14), 2.4, 2.4, Q(Bam[3])); c.Rect(0, 12, 32, 1, Q(Bam[5])); foreach (int x in new[] { 5, 26 }) { c.Rect(x, 11, 2, 6, Q(Bam[6])); c.Rect(x + 2, 11, 1, 6, Q(Bam[1])); } if (e != 0) { for (int y = 2; y < 26; y++) for (int k = 4; k < 9; k++) c.Rect(T(k), y, 1, 1, Q(y % 17 == 3 ? Bam[6] : Bam[k == 4 ? 5 : k == 8 ? 2 : 3])); c.Rect(e < 0 ? 2 : 21, 11, 9, 5, Q(Wood[4])); c.Rect(e < 0 ? 2 : 21, 13, 9, 1, Q(Wood[2])); } }
            if (kind == 3) { var m = body ?? Steel; c.Shade(0, 2, 31, 10, (x, y) => { if (e != 0 && T(x) < Math.Max(0, 5 - y) * 1.4) return Rgba.Clear; double t = .62 - (y - 2) * .06 + (x % 16 == 0 ? -.2 : x % 16 == 1 ? .1 : 0); return Q(Pick(m, t, x, y, .3)); }); c.Rect(0, 11, 32, 1, Q(Ink)); c.Rect(0, 12, 32, 2, Q(m[4])); c.Rect(0, 14, 32, 1, Q(m[1])); for (int x = 7; x < 32; x += 16) c.Rect(x, 6, 4, 1, Q(m[2])); }
            if (kind == 4) { c.Rect(0, 2, 32, 4, Q(Steel[4])); c.Rect(0, 2, 32, 1, Q(Steel[6])); c.Rect(0, 5, 32, 1, Q(Steel[2])); c.Rect(0, 6, 32, 2, Q(Ink)); if (e != 0) for (int k = 0; k < 4; k++) c.Rect(T(k), 2, 1, 6, Q(Steel[k == 0 ? 6 : 3])); }
            if (kind == 5) { c.Rect(0, 2, 32, 4, Q(Steel[4])); c.Rect(0, 2, 32, 1, Q(Steel[6])); for (int x = 0; x < 32; x++) { int k = x % 16, d = k < 8 ? k : 15 - k; c.Rect(x, 7 + d, 1, 2, Q(Steel[3])); } c.Rect(0, 15, 32, 3, Q(Steel[3])); c.Rect(0, 15, 32, 1, Q(Steel[5])); foreach (int x in new[] { 3, 19 }) { c.Poly(new Pt[] { new(x, 18), new(x + 11, 18), new(x + 5.5, 25) }, Q(x == 3 ? Gold[4] : Bam[4])); c.Poly(new Pt[] { new(x + 3, 18), new(x + 8, 18), new(x + 5.5, 21) }, Q(Ink)); } if (e != 0) for (int k = 0; k < 5; k++) c.Rect(T(k), 2, 1, 16, Q(Gold[k == 0 ? 6 : k == 4 ? 2 : 4])); }
            int cut = e != 0 && kind == 3 ? 3 : 0; for (int x = 0; x < 32; x++) { if (T(x) < cut && e != 0) continue; c.Px[x] = Rgba.Lerp(Ink, Lip, tone < 1 ? .3 + tone * .7 : 1); c.Px[32 + x] = Rgba.Lerp(Ink, LipLow, tone < 1 ? .3 + tone * .7 : 1); } return c;
        }
        return (S(-1), S(0), S(1));
    }

    /// <summary>Bamboo-clad post at both ends of a place; the inner 16 px are visible at the camera limit.</summary>
    public static PixelCanvas EdgePost(double tone = 1)
    {
        var c = new PixelCanvas(64, 416); c.Rect(0, 0, 26, 416, Ink); for (int k = 0; k < 4; k++) Cane(c, new(24 + k * 8.4, -4), new(24 + k * 8.4 + (k - 1.5), 420), 4.2, Bam, .52 + .06 * (k % 2), k * 3 + 1, 58); for (int y = 40; y < 416; y += 120) { c.Shade(18, y, 54, y + 11, (x, j) => Pick(Wood, .55 - ((j - y) % 4 == 3 ? .3 : 0) + (x + j) % 6 * .02, x, j, .3)); } for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(Ink, c.Px[i], .8 * tone); return c;
    }
}

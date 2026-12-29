using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Shared hand of the six Punk Rat places: scrap, sooty brick, wet setts, torn bills and spray paint.
/// Riot Purple and pink belong to the rat, so they stay out of the lane; down there only rust, straw, cold blue-green and Toxic light are used.
/// Writing: the circled A, NO MASTERS NO MERCY, BURN THE SYSTEM, and scrawls nobody can read.
/// </summary>
public static class Punk
{
    public static readonly Rgba Ink = C("08090C"), Coal = C("1A1A20"), Ash = C("C7C7D1"), Straw = C("F0E68C"), Toxic = C("00FF7A"), Purple = C("A020F0"), Lilac = C("C875FF"), RustC = C("B5532A"), Lip = C("C9C39A"), LipLow = C("6E6A50"), Murk = C("0A0F12");
    public static readonly Rgba[] Tin = Ramp("08090C 121318 1A1A20 2B2B34 3D3D46 5C5C6A 7E7E8F C7C7D1");
    public static readonly Rgba[] Scrap = Ramp("0D0908 1C120E 33201A 57301F 86422A B5532A D9834A F0C080");
    public static readonly Rgba[] Brick = Ramp("0A0B0E 131418 201F24 332C2E 4B3B39 674E46 87695A AC8F78");
    public static readonly Rgba[] Plaster = Ramp("0B0E10 141A1C 20292B 303C3C 455250 5F6D67 82907F A9B296");
    public static readonly Rgba[] Teal = Ramp("070C10 0C151A 132228 1C343A 2A4C4E 416A66 648F80 98B898");
    public static readonly Rgba[] Sludge = Ramp("04120E 07231A 0C3B28 125C38 1B8A4C 2EC766 7CF29A D8FFD0");
    public static readonly Rgba[] Flame = Ramp("2A0F0C 5A1E12 94361A C8602A EE9440 F6C864 F0E68C FFFBE0");
    public static readonly Rgba[] Wood = Ramp("0B0A09 191512 2B231C 42352A 5E4C3A 7D674E A08A68");
    public static readonly Rgba[] Bill = Ramp("1E1D1C 3A3834 5C584E 86806E B0A98E D4CDA8");

    public static int X(double w) => Location.X(w);
    public static int Y(double w) => Location.Y(w);
    public static double Frac(double v) => v - Math.Floor(v);
    public static int Wrap(int a, int m) => ((a % m) + m) % m;
    public static void Put(PixelCanvas c, int x, int y, Rgba q) => Rust.Put(c, x, y, q);
    static readonly System.Globalization.CultureInfo Inv = System.Globalization.CultureInfo.InvariantCulture;

    // ---------- spray paint ----------
    /// <summary>One brutal stroke: blunt ends, torn edges, dry towards its end.</summary>
    static void Stroke(PixelCanvas c, Pt a, Pt b, double w, Rgba q, int seed, double dry = .5)
    {
        Pt d = b - a; double len = Math.Max(.01, d.Length); d *= 1 / len; Pt n = new(-d.Y, d.X); double over = w * .7, r = w * 1.6 + 2;
        c.Shade((int)(Math.Min(a.X, b.X) - r - over), (int)(Math.Min(a.Y, b.Y) - r - over), (int)(Math.Max(a.X, b.X) + r + over), (int)(Math.Max(a.Y, b.Y) + r + over), (x, y) =>
        {
            Pt p = new Pt(x + .5, y + .5) - a; double al = p.X * d.X + p.Y * d.Y, s = p.X * n.X + p.Y * n.Y, t = al / len; double torn = (Noise(s * .9, seed, 7) - .5) * w * 1.5; if (al < -over + torn || al > len + over + torn) return Rgba.Clear;
            double wd = w * (.78 + .5 * Noise(al / 7, seed, 3) - .22 * Math.Max(0, t)); if (Math.Abs(s) > wd) return Rgba.Clear; if (w > 1.6 && t > 1 - dry && Noise(s * 1.4 + 50, al / 22, seed + 2) > .92 - (t - 1 + dry) * .5) return Rgba.Clear;
            return s * (n.Y < 0 ? 1 : -1) > wd * .45 ? Rgba.Lerp(q, Ink, .3) : s * (n.Y < 0 ? 1 : -1) < -wd * .55 ? Rgba.Lerp(q, C("FFFFFF"), .16) : q;
        });
    }
    static void Mist(PixelCanvas c, double cx, double cy, double rx, double ry, Rgba q, int seed, double much = .16) => c.Shade((int)(cx - rx), (int)(cy - ry), (int)(cx + rx), (int)(cy + ry), (x, y) => { if (c.Get(x, y).A > 0) return Rgba.Clear; double u = (x - cx) / rx, v = (y - cy) / ry, d = u * u + v * v; return d < 1 && Hash(x, y, seed) < (1 - d) * much ? q : Rgba.Clear; });
    static void Runs(PixelCanvas c, double x0, double x1, double y0, double y1, double most, double w, Rgba q, int n, int seed)
    {
        for (int k = 0; k < n; k++) { int a = (int)(x0 + Hash(k, 1, seed) * (x1 - x0)), b = -1; for (int y = (int)y1; y > y0; y--) if (c.Get(a, y).A > 200) { b = y; break; } if (b < 0) continue; int len = (int)(most * (.2 + .8 * Math.Pow(Hash(k, 2, seed), 2))); int tw = w > 2.2 ? 2 : 1; c.Rect(a, b, tw, len, Rgba.Lerp(q, Ink, .12)); c.Rect(a - (tw > 1 ? 0 : 0), b + len, tw, 2, q); if (tw > 1) c.Rect(a - 1, b + len - 1, 4, 3, q); }
    }

    /// <summary>Slashed capitals in one color, sprayed fast. x is the left end, y the top, h the height.</summary>
    public static void Words(PixelCanvas c, string s, double x, double y, double h, Rgba q, int seed, double w = .1, double wild = 1, double gap = .24)
    {
        double pen = x; for (int i = 0; i < s.Length; i++)
        {
            double k = 1 + (Hash(i, 1, seed) - .5) * .26 * wild, rot = (Hash(i, 2, seed) - .5) * 13 * wild, lift = (Hash(i, 3, seed) - .5) * h * .17 * wild, gw = Rap.TextWidth(s[i].ToString(), 1, 0); Pt mid = new(pen + gw * h / 2, y + h / 2 + lift); int j = 0;
            Rap.Glyphs(s[i], (a, b) => { Pt T(Pt p) => mid + new Pt((p.X - gw / 2 - (p.Y - .5) * .12) * h * k, (p.Y - .5) * h * k).Rotate(rot); Stroke(c, T(a), T(b), h * w, q, seed + i * 31 + j++); }); pen += (gw + gap) * h;
        }
        Runs(c, x, pen - h * gap, y, y + h * 1.25, h * .8, h * w, q, s.Length + 2, seed + 5); Mist(c, (x + pen) / 2, y + h * .5, (pen - x) * .56, h * .85, q, seed + 6, .09);
    }

    /// <summary>The circled A, one breath of a spray can.</summary>
    public static void CircleA(PixelCanvas c, double cx, double cy, double r, Rgba q, int seed, double w = .11, bool runs = true)
    {
        Pt last = default; for (int k = 0; k <= 30; k++) { double a = -1.9 + k / 28.0 * Tau, z = r * (.93 + .09 * Math.Sin(a * 2 + seed) + k * .003); Pt p = new(cx + Math.Cos(a) * z, cy + Math.Sin(a) * z * .97); if (k > 0) Stroke(c, last, p, r * w, q, seed + k, k > 26 ? 1 : 0); last = p; }
        Stroke(c, new(cx - r * .72, cy + r * 1.12), new(cx + r * .04, cy - r * 1.2), r * w * 1.1, q, seed + 50, .3); Stroke(c, new(cx + r * .02, cy - r * 1.2), new(cx + r * .68, cy + r * 1.16), r * w * 1.1, q, seed + 51, .4); Stroke(c, new(cx - r * 1.16, cy + r * .34), new(cx + r * 1.24, cy + r * .2), r * w, q, seed + 52, .6);
        if (runs) Runs(c, cx - r, cx + r, cy, cy + r * 1.3, r * .75, r * w, q, 6, seed + 60); if (runs) Mist(c, cx, cy, r * 1.4, r * 1.3, q, seed + 61, .1);
    }

    /// <summary>A name nobody can read: one nervous line with a slash under it.</summary>
    public static void Scrawl(PixelCanvas c, double x, double y, double w, double h, Rgba q, int seed, double th = .9)
    {
        Pt last = new(x, y + h * .6); int n = (int)Math.Max(5, w / h * 3.2); for (int k = 1; k <= n; k++) { double u = k / (double)n; Pt p = new(x + u * w + (Hash(k, 1, seed) - .5) * h * .5, y + h * (k % 2 == 0 ? .75 + Hash(k, 2, seed) * .35 : Hash(k, 3, seed) * .35)); c.Limb(last, p, th, th * .8, q); last = p; }
        c.Limb(last, new(x - h * .2, y + h * 1.4), th * .8, th * .7, q); c.Limb(new(x - h * .2, y + h * 1.4), new(x + w * .9, y + h * 1.25), th * .8, th * .5, q); if (Hash(1, 9, seed) > .5) { c.Limb(new(x + w * 1.06, y), new(x + w * 1.16, y + h), th * .8, th * .5, q); c.Limb(new(x + w * 1.16, y), new(x + w * 1.05, y + h), th * .8, th * .5, q); }
    }
    public static void Paint(PixelCanvas wall, PixelCanvas paint, double strength, double level = 1) => Rap.PaintOn(wall, paint, strength, level);

    /// <summary>The paint as fire: it shines, blooms, and ragged tongues in its own color lick upwards from every stroke. Weak inside the lane.</summary>
    public static PixelCanvas Burning(PixelCanvas paint, int tall = 20)
    {
        int w = paint.Width, h = paint.Height; var solid = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { if (paint.Px[y * w + x].A == 0) continue; int near = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) if (paint.Get(x + i, y + j).A > 0) near++; if (near > 3) solid.Px[y * w + x] = paint.Px[y * w + x]; }   // loose specks do not burn
        paint = solid; var o = Rap.Lit(paint, 9, 1.9); for (int x = 0; x < w; x++)
        {
            int d = 999; Rgba q = default; for (int y = h - 1; y >= 0; y--)
            {
                var p = paint.Get(x, y); if (p.A > 160 && Hash(x, y, 1) > .02) { d = 0; q = p; if (y > 0 && paint.Get(x, y - 1).A == 0) { double hot = Noise(x / 2.0, y / 3.0, 8); Put(o, x, y, Rgba.Lerp(q, C("FFFFFF"), .35 + .35 * hot)); } continue; } if (++d > tall) continue;
                double tongue = tall * Math.Pow(Noise((x + Math.Sin(y * .35) * 1.6) / 3.2, y / 60.0, 21), 1.5) * 1.5; if (d >= tongue) continue; double v = 1 - d / tongue; Put(o, x, y, Rgba.Lerp(q, v > .6 ? C("FFFFFF") : q, v > .6 ? .3 : 0).WithAlpha((byte)(60 + 170 * Rust.Step(v, x, y, 4))));
            }
        }
        RapDojo.Fade(o, 4.8, 2.6, .25); return o;
    }

    // ---------- surfaces ----------
    /// <summary>Sooty brick with fallen plaster. plaster 0..1: how much of the coat is left.</summary>
    public static Rgba Bricks(int x, int y, double tone, int seed, double plaster = .3, int bw = 12, int bh = 6)
    {
        double coat = Fbm(x / 44.0, y / 34.0, seed + 30, 4), edge = coat - (1 - plaster) * .5 - .25; double big = (Fbm(x / 60.0, y / 48.0, seed, 3) - .5) * .42, run = Noise(x / 2.4, y / 90.0, seed + 6) * Noise(x / 17.0, y / 60.0, seed + 8);
        if (edge > 0) { double t = tone + .05 + big * .8 + (Hash(x, y, seed) - .5) * .06 - Math.Max(0, run - .36) * .6; if (edge < .012) t += .2; double cr = Math.Abs(Fbm(x / 30.0, y / 30.0, seed + 12, 3) - .5); if (cr < .006) t -= .2; return Pick(Plaster, t, x, y, .5); }
        if (edge > -.014) return Brick[0]; int j = (int)Math.Floor(y / (double)bh), a = Wrap(x + Wrap(j, 2) * bw / 2, bw), b = Wrap(y, bh), i = (int)Math.Floor((x + Wrap(j, 2) * bw / 2) / (double)bw); double k = tone + big - Math.Max(0, run - .36) * .5; if (a == 0 || b == 0) return Pick(Brick, k * .4, x, y, .3);
        double z = Hash(i, j, seed); k += (z - .5) * .16; if (b == 1) k += .08; if (b == bh - 1) k -= .05; if (z > .955) k -= .2; return Pick(Brick, k, x, y, .35);
    }
    /// <summary>Corrugated or flat sheet metal eaten by rust.</summary>
    public static Rgba Sheet(int x, int y, double tone, int seed, int pitch = 7, double rust = .5)
    {
        int k = Wrap(x, pitch); double rib = k == 0 ? -.18 : k < 3 ? .1 : k < 5 ? .02 : -.07, r = Fbm(x / 15.0, y / 26.0, seed, 3) + Noise(x / 2.0, y / 40.0, seed + 5) * .12; double t = tone + rib + (Fbm(x / 34.0, y / 30.0, seed + 2, 2) - .5) * .2; return r > 1.06 - rust ? Pick(Scrap, t + .04, x, y, .5) : Pick(Tin, t + .06, x, y, .4);
    }
    /// <summary>Wire mesh. Returns clear between the wires.</summary>
    public static Rgba Mesh(int x, int y, Rgba lit, Rgba low, int cell = 8) { int a = Wrap(x + y, cell), b = Wrap(x - y, cell); return a == 0 && b == 0 ? lit : a == 0 ? lit : b == 0 ? low : Rgba.Clear; }

    public static void Pipe(PixelCanvas c, Pt a, Pt b, double r, double tone, int seed, double joint = 0)
    {
        double len = (b - a).Length; bool flat = Math.Abs(b.X - a.X) > Math.Abs(b.Y - a.Y); c.Limb(a, b, r, r, (t, s) =>
        {
            double q = flat ? (b.X > a.X ? s : -s) : (b.Y > a.Y ? -s : s), v = tone + (q > 0 ? .34 * (1 - Math.Abs(q - .45) * 1.6) : -.22 * -q * 1.4 * .7 - .1); int l = (int)(t * len); if (joint > 0) { double j = l % joint; if (j < 2) v += .16; else if (j < 3) v -= .28; } int gx = (int)(a.X + (b.X - a.X) * t), gy = (int)(a.Y + (b.Y - a.Y) * t + s * r);
            return Fbm(l / 9.0, s * r / 6 + seed, seed, 3) > .56 ? Pick(Scrap, v + .06, gx, gy, .4) : Pick(Tin, v + .06, gx, gy, .3);
        });
    }

    /// <summary>Peeling photocopied bill: a scrawl, a blot and torn corners. No readable words.</summary>
    public static void Poster(PixelCanvas c, double x, double y, int w, int h, int seed, double tone = .6)
    {
        var o = new PixelCanvas(w + 6, h + 8); int kind = (int)(Hash(1, 1, seed) * 5); var ground = Hash(2, 2, seed) < .3 ? Teal : Hash(2, 2, seed) < .45 ? Scrap : Bill;
        o.Shade(2, 2, w + 1, h + 1, (a, b) => { double e = Math.Min(Math.Min(a - 2, w + 1 - a), Math.Min(b - 2, h + 1 - b)); if (e < Noise(a / 3.0, b / 3.0, seed) * 3.4 - 1.3) return Rgba.Clear; if (a - 2 + b - 2 < Hash(3, 3, seed) * 9 || w + 1 - a + h + 1 - b < Hash(4, 4, seed) * 11) return Rgba.Clear; double t = .74 + (Hash(a, b, seed) - .5) * .14 + (Fbm(a / 9.0, b / 9.0, seed, 2) - .5) * .3 - b / (double)h * .1; return Pick(ground, t, a, b, .4); });
        var ink = ground == Bill ? C("1C1B1E") : Bill[5]; var p = new PixelCanvas(o.Width, o.Height); double m = Math.Min(w, h);
        if (kind == 0) { CircleA(p, o.Width / 2.0, h * .42, m * .3, ink, seed, .12, false); Scrawl(p, 5, h * .8, w - 6, h * .1, ink, seed, .6); }
        else if (kind == 1) { p.Rect(2, (int)(h * .18), w, (int)(h * .42), ink); for (int k = 0; k < 3; k++) Scrawl(p, 5, h * (.68 + k * .1), w - 8, h * .05, ink, seed + k, .5); Head(p, o.Width / 2.0, h * .44, m * .22, seed % 3, Bill[4], ink); }
        else if (kind == 2) { for (int k = 0; k < 5; k++) Stroke(p, new(3, h * (.15 + k * .18)), new(w, h * (.08 + k * .18)), 1.7, ink, seed + k); }
        else if (kind == 3) { Head(p, o.Width / 2.0, h * .4, m * .32, (seed + 1) % 3, ink, ground[4]); Scrawl(p, 4, h * .78, w - 6, h * .12, ink, seed, .8); }
        else { p.Ellipse(new(o.Width / 2.0, h * .4), m * .34, m * .34, (u, v) => { double a = Math.Atan2(v, u) / Tau * 12, d = Math.Sqrt(u * u + v * v); return d < .3 || Frac(a) < .5 && d > .42 ? ink : Rgba.Clear; }); Scrawl(p, 4, h * .82, w - 6, h * .1, ink, seed, .7); }
        for (int i = 0; i < o.Px.Length; i++) if (o.Px[i].A > 0) { if (p.Px[i].A > 0) o.Px[i] = Rgba.Lerp(o.Px[i], p.Px[i], .85); o.Px[i] = Rgba.Lerp(Ink, o.Px[i], tone); } for (int b = 0; b < o.Height; b++) for (int a = 0; a < o.Width; a++) { if (o.Get(a, b).A == 0 && o.Get(a - 1, b - 1).A > 0) c.Set((int)x + a, (int)y + b, Ink.WithAlpha(130)); c.Set((int)x + a, (int)y + b, o.Get(a, b)); }
    }

    // ---------- animals ----------
    /// <summary>Stencil heads from the front. 0 rat with a crest, 1 opossum, 2 hyena.</summary>
    public static void Head(PixelCanvas c, double cx, double cy, double s, int kind, Rgba q, Rgba hole)
    {
        Pt P(double u, double v) => new(cx + u * s, cy + v * s); foreach (int g in new[] { -1, 1 }) { double e = kind == 2 ? .42 : kind == 1 ? .26 : .46; c.Ellipse(P(g * (kind == 1 ? .66 : .82), kind == 1 ? -.62 : -.58), s * e, s * e, q); if (s > 7) c.Ellipse(P(g * (kind == 1 ? .66 : .82), kind == 1 ? -.6 : -.55), s * e * .55, s * e * .55, hole); }
        c.Poly(PixelCanvas.Smooth(new[] { P(-.8, -.4), P(0, -.78), P(.8, -.4), P(.62, .3), P(.2, 1.0), P(-.2, 1.0), P(-.62, .3) }, 4), q); foreach (int g in new[] { -1, 1 }) c.Poly(new[] { P(g * .16, .06), P(g * .62, -.3), P(g * .56, .08) }, hole); c.Ellipse(P(0, .9), s * .15, s * .13, hole);
        if (kind == 0) for (int k = -2; k <= 2; k++) c.Poly(new[] { P(k * .13 - .14, -.6), P(k * .3, -1.65 + Math.Abs(k) * .2), P(k * .13 + .14, -.6) }, q); if (kind == 2) for (int k = -3; k <= 3; k++) c.Poly(new[] { P(k * .12 - .1, -.64), P(k * .2, -1.12 + Math.Abs(k) * .08), P(k * .12 + .1, -.64) }, q);
        c.Rect((int)(cx - s * .16), (int)(cy + s * .55), Math.Max(1, (int)(s * .13)), Math.Max(1, (int)(s * .2)), hole);
    }

    /// <summary>Row of his crowd: rats, opossums and hyenas. Half of them is in the air while the other half lands; one loop is two beats at 176 BPM (12 frames, 17.6 fps).</summary>
    public static PixelCanvas Crowd(int row, bool hot, Rgba rim, double keep = 1)
    {
        const int w = 320; int h = new[] { 60, 86, 118 }[row]; double z = new[] { .5, .8, 1.16 }[row], gap = new[] { 15.0, 25, 38 }[row], dim = new[] { .44, .6, .72 }[row]; int n = (int)(286 / gap); var night = hot ? C("120A08") : C("080C0F"); string[] cloth = { "3A3A44", "4A3A2A", "2E4A46", "5A4030", "4E4E5C", "6A5A34" }, crest = { "B5532A", "F0E68C", "3FA878", "C7C7D1", "7AA0A0" };
        return PixelCanvas.Strip(Frames(12, w, h, (c, _, t) =>
        {
            foreach (int back in new[] { 1, 0 }) for (int j = 0; j < n; j++)
            {
                int id = j * 2 + back + row * 90; double k = z * (.88 + Hash(id, 2, 8) * .24), x = 19 + (j + .5) * gap + back * gap * .5 + (Hash(id, 1, 8) - .5) * gap * .34; if (x > w - 18 * z - 5) continue;
                double ph = Frac(t + (Hash(id, 3, 8) < .5 ? 0 : .5) + (Hash(id, 4, 8) - .5) * .12), jump = Math.Max(0, Math.Sin(ph * Tau)) * (hot ? 8 : 6) * k * (.5 + .6 * Hash(id, 5, 8)), squat = Math.Max(0, -Math.Sin(ph * Tau)) * 1.6 * k, top = h - (back == 1 ? 42 : 33) * k - jump + squat; int f = Hash(id, 6, 8) < .5 ? -1 : 1;
                double dd = Math.Min(.93, dim + back * .1); Pt P(double u, double v) => new(x + u * k * f, top + v * k); Rgba D(string q, double l = 1) => Rgba.Lerp(Rgba.Lerp(night, C(q), l), night, dd); int kind = (int)(Hash(id, 7, 8) * 3); var coat = cloth[(int)(Hash(id, 8, 8) * 6)]; var fur = kind == 0 ? D("8A8A9A") : kind == 1 ? D("C8C8C4") : D("A08458"); var dark = D("3A3034", .8);
                c.Poly(PixelCanvas.Smooth(new[] { P(-4, 12), P(-11, 15), P(-14, 27), P(-14, 84), P(14, 84), P(14, 27), P(11, 15), P(4, 12) }, 4), (a, b) => (a - x) / k < -7 ? D(coat, 1.0) : (a - x) / k > 8 ? D(coat, .5) : D(coat, .75)); if (k > .7 && Hash(id, 9, 8) < .5) foreach (double u in new[] { -9.0, -6, 6, 9 }) c.Set((int)P(u, 17).X, (int)P(u, 17).Y, D("C7C7D1"));
                // head turned three quarters, muzzle towards f
                foreach (int g in new[] { -1, 1 }) { double e = kind == 2 ? 3.6 : kind == 1 ? 2.3 : 3.8; c.Ellipse(P(g * 5.6 - 1, -1.4), e * k, e * k, g < 0 ? dark : fur); } c.Ellipse(P(0, 4.5), 6.6 * k, 6.4 * k, fur); c.Limb(P(3, 6), P(kind == 2 ? 9 : 11.5, 8), 4 * k, (kind == 2 ? 2.6 : 1.3) * k, fur); c.Ellipse(P(kind == 2 ? 10.6 : 12.4, 7.6), 1.1 * k, 1.1 * k, dark); c.Rect((int)P(3.4, 3).X, (int)P(0, 3).Y, Math.Max(1, (int)(1.5 * k)), Math.Max(1, (int)(1.4 * k)), hot ? D("F6C864") : D("D8E8B0"));
                if (Frac(ph + .1) < .5) c.Limb(P(6, 9.5), P(9.6, 10.4), 1.2 * k, .7 * k, dark);
                if (Hash(id, 10, 8) < .56) { var cr = D(crest[(int)(Hash(id, 11, 8) * 5)]); for (int g = -2; g <= 2; g++) c.Poly(new[] { P(g * 2.2 - 2, -.6 + Math.Abs(g) * .5), P(g * 3.0 - 1.2, -10.5 + Math.Abs(g) * 1.6 - jump * .15), P(g * 2.2 + 1.4, -.6 + Math.Abs(g) * .5) }, cr); }
                double arm = Hash(id, 12, 8); if (arm < (hot ? .72 : .5)) foreach (int g in arm < .18 ? new[] { -1, 1 } : new[] { arm * 50 % 1 < .5 ? -1 : 1 })
                { Pt el = P(g * 13, 6), hand = P(g * 11.5, -11 - Hash(id, 13, 8) * 5 - jump * .3); c.Limb(P(g * 10, 20), el, 3 * k, 2.6 * k, D(coat, .8)); c.Limb(el, hand, 2.4 * k, 1.7 * k, fur); c.Ellipse(hand, 2.7 * k, 2.8 * k, fur); if (Hash(id, 14, 8) < .4 && k > .6) { c.Limb(hand + new Pt(-1.5 * k, -1), hand + new Pt(-2.4 * k, -5.4 * k), .9 * k, .7 * k, fur); c.Limb(hand + new Pt(1.6 * k, -1), hand + new Pt(2.4 * k, -5.4 * k), .9 * k, .7 * k, fur); } }
                for (int a = (int)(x - 20 * k); a <= x + 20 * k; a++) for (int e = Math.Max(1, (int)(top - 20 * k)); e < top + 30 * k; e++) if (c.Inside(a, e) && c.Get(a, e).A == 255 && c.Get(a, e - 1).A == 0) c.Px[e * w + a] = Rgba.Lerp(c.Get(a, e), rim, .56 - dim * .42);
            }
            if (keep < 1) for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(night.WithAlpha(c.Px[i].A), c.Px[i], keep);
        }));
    }

    /// <summary>A long tail slips out of sight into a hole at the foot of a wall. The hole itself belongs to the picture.</summary>
    public static PixelCanvas TailHole(double tone = 1) => PixelCanvas.Strip(Frames(32, 64, 26, (c, i, t) =>
    {
        c.Ellipse(new(12, 26), 9, 13, Rgba.Lerp(Ink, Tin[4], tone)); c.Ellipse(new(12, 26), 7.4, 11.4, C("030405")); double u = i < 6 ? 0 : i > 20 ? 1 : (i - 6) / 14.0; double len = 46 * (1 - u); if (len < 1) { if (i is 26 or 27 or 29) { c.Set(9, 20, Straw); c.Set(13, 20, Straw); } return; }
        Pt p = new(9, 23); for (int k = 1; k <= 24; k++) { double a = k / 24.0; Pt q = new(9 + a * len, 23 - Math.Sin(a * 5 - t * Tau * 3) * 2.6 * a - (1 - a) * 1); c.Limb(p, q, 1.9 - a * 1.2, 1.8 - a * 1.2, Rgba.Lerp(Ink, k % 4 == 0 ? C("5E4644") : C("9C7A74"), tone)); p = q; }
    }));

    // ---------- fire, light, air ----------
    /// <summary>Flames that lick upwards in hard bands. The loop closes. edge 0..1: how ragged the outline is; low flames for wide strips.</summary>
    public static PixelCanvas Fire(int w, int h, int frames, int seed, double gain = 1, double keep = 1, bool wide = false) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double up = 1 - (y + .5) / h, yy = ((y + t * h) % h + h) % h, sway = Math.Sin(up * 4 + t * Tau) * 2.2 * up, dx = (x + .5 - w / 2.0 - sway) / (w / 2.0), n = Fbm((x - sway) / 5.2, yy * 4 / h, seed, 2, 0, 4); double body = wide ? 1 - Math.Pow(Math.Abs(dx), 8) - up * (.75 + .7 * Noise(x / 11.0, 3, seed)) : 1.12 - Math.Abs(dx) * (1 + up * 1.7) - up * .78;
            double v = (body + (n - .5) * 1.25) * gain; if (v < .24) continue; c.Set(x, y, Rgba.Lerp(Ink, Pick(Flame, Math.Min(1, .1 + v * .86), x, y, .25), keep));
        }
    }));
    public static PixelCanvas Overlay(PixelCanvas strip, int frames, int w, int h, int fx, int fy, Action<PixelCanvas, int> under, Action<PixelCanvas, int> over = null)
    {
        int fw = strip.Width / frames; return PixelCanvas.Strip(Enumerable.Range(0, frames).Select(i => { var c = new PixelCanvas(w, h); under?.Invoke(c, i); for (int y = 0; y < strip.Height; y++) for (int x = 0; x < fw; x++) c.Set(fx + x, fy + y, strip.Get(i * fw + x, y)); over?.Invoke(c, i); return c; }).ToArray());
    }

    /// <summary>Oil drum with a fire in it, punched holes that glow, and its own pool of light. 72x92, 12 frames.</summary>
    public static PixelCanvas Drum(int seed, double tone = .8) => Overlay(Fire(30, 46, 12, seed), 12, 72, 92, 21, 6, null, (c, i) =>
    {
        c.Shade(20, 44, 51, 90, (x, y) => { double u = (x - 35.5) / 16, e = 2.4 * Math.Sqrt(Math.Max(0, 1 - u * u)); if (y < 46 - e || y > 87 + e) return Rgba.Clear; double t = .5 - Math.Abs(u + .3) * .34; int b = y - 46; if (b is 12 or 13 or 28 or 29) t += .16; if (b is 14 or 30) t -= .2; if (b < 3) t += .14; bool r = Fbm(x / 7.0, y / 11.0, seed, 3) > .46; return Rgba.Lerp(Ink, Pick(r ? Scrap : Tin, t, x, y, .4), tone); });
        for (int k = 0; k < 9; k++) { int x = 24 + k % 3 * 9 + k / 3 * 2, y = 53 + k / 3 * 13; double g = .7 + .3 * Math.Sin(i / 12.0 * Tau + k * 2); c.Rect(x, y, 3, 4, Rgba.Lerp(Flame[3], Flame[5], g)); c.Rect(x, y, 3, 1, Flame[2]); } Halo(c, 35.5, 34, 35, C("EE9440"), 74 + (int)(8 * Math.Sin(i / 12.0 * Tau)), 5);
    });

    /// <summary>Grey smoke that rises and thins out. The loop closes.</summary>
    public static PixelCanvas Smoke(int w, int h, Rgba q, int alpha, int seed, int frames = 16) => Steam(w, h, frames, q, alpha, seed);
    public static PixelCanvas Sparks(int w, int h, int n, int frames, int seed) => Embers(w, h, n, frames, seed, Flame[2..]);

    /// <summary>Caged lamp on a cable, swinging slowly. The cone ends above the fighters' heads. 32 frames.</summary>
    public static PixelCanvas SwingLamp(int w, int h, int cable, double deg, Rgba col, int alpha, bool dead = false) => PixelCanvas.Strip(Frames(32, w, h, (c, i, t) =>
    {
        double a = Math.Sin(t * Tau) * deg, on = dead ? 0 : i is 13 or 15 ? .8 : i == 14 ? .65 : 1; Pt top = new(w / 2.0, 0), d = new Pt(0, 1).Rotate(-a), n = new(d.Y, -d.X), l = top + d * cable; if (!dead) for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        { Pt q = new Pt(x + .5, y + .5) - l; double al = q.X * d.X + q.Y * d.Y - 8, sd = Math.Abs(q.X * n.X + q.Y * n.Y); if (al < 0) continue; double u = sd / (8 + al * .5), v = al / (h - cable - 8); if (u > 1 || v > 1) continue; double s = Rust.Step((1 - v) * (1 - v * .3) * (u < .65 ? 1 : (1 - u) / .35), x, y, 7); if (s > 0) c.Set(x, y, col.WithAlpha((byte)(alpha * on * s))); }
        c.Line(top, l, Tin[4]); Pt P(double u, double v) => l + n * u + d * v; c.Poly(new[] { P(-3, -3), P(3, -3), P(11, 6), P(-11, 6) }, (x, y) => (new Pt(x, y) - l).X < -2 ? Tin[6] : Tin[3]); c.Ellipse(P(0, 8), 4, 4, dead ? Tin[2] : Rgba.Lerp(col, C("FFFFFF"), .55 * on)); foreach (int g in new[] { -5, 0, 5 }) c.Line(P(g, 6), P(g * .6, 13), Tin[2]); c.Line(P(-4, 11), P(4, 11), Tin[2]); if (!dead) Halo(c, P(0, 8).X, P(0, 8).Y, 24, col, (int)(96 * on), 4);
    }));

    /// <summary>Soft beam as part of a painted layer.</summary>
    public static void Beam(PixelCanvas c, Pt o, double deg, double len, double wide, double start, Rgba col, double strength, Func<int, int, bool> where = null)
    {
        Pt d = new Pt(0, -1).Rotate(deg), n = new(-d.Y, d.X); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { var p = c.Px[y * c.Width + x]; if (p.A == 0 || where != null && !where(x, y)) continue; Pt q = new Pt(x + .5, y + .5) - o; double al = q.X * d.X + q.Y * d.Y; if (al < 0 || al > len) continue; double u = Math.Abs(q.X * n.X + q.Y * n.Y) / (start + al * wide); if (u > 1) continue; double k = strength * (1 - al / len) * (u < .6 ? 1 : (1 - u) / .4) * (.8 + .4 * Fbm(x / 30.0, y / 20.0, 9, 2)); c.Px[y * c.Width + x] = Rgba.Lerp(p, col.WithAlpha(p.A), Rust.Step(k, x, y, 14)); }
    }

    /// <summary>Lights out: everything sinks into cold blue-green, shapes stay readable.</summary>
    public static PixelCanvas Moonlit(PixelCanvas s, double keep, double sat = .22)
    {
        var o = new PixelCanvas(s.Width, s.Height); for (int i = 0; i < s.Px.Length; i++) { var p = s.Px[i]; if (p.A == 0) continue; double g = p.R * .3 + p.G * .55 + p.B * .15; var m = new Rgba((byte)(g * .52), (byte)Math.Min(255, g * .9), (byte)Math.Min(255, g * 1.02), p.A); o.Px[i] = Rgba.Lerp(C("05080B").WithAlpha(p.A), Rgba.Lerp(m, p, sat), keep); }
        return o;
    }

    // ---------- wrecks ----------
    /// <summary>Stripped car from the side. top: row of the roof; roof0 and roof1: ends of the flat roof as a share of the width. sag bends it.</summary>
    public static void Car(PixelCanvas c, int x0, int top, int w, int h, Rgba[] m, int seed, double tone, double roof0 = .2, double roof1 = .8, double sag = 1, bool wheels = false)
    {
        double hood = h * .44, bodyH = h * (wheels ? .86 : .97); double Prof(double u) { double r = roof0 - .1, q = roof1 + .1; return u < r ? hood * (1.02 - u / r * .08) + (u < .03 ? 3 : 0) : u < roof0 ? hood * (.94 - (u - r) / .1 * .94) : u <= roof1 ? 0 : u < q ? hood * .96 * (u - roof1) / .1 : hood * (.96 + (u - q) * .3) + (u > .97 ? 3 : 0); }
        c.Shade(x0, top, x0 + w - 1, top + h - 1, (x, y) =>
        {
            double u = (x + .5 - x0) / w, dent = (Noise(x / 13.0, seed, 5) - .5) * 5 * sag, p = Prof(u) + (u > roof0 && u < roof1 ? 0 : Math.Max(0, dent)), b = y - top; if (b < p) return Rgba.Clear; double low = bodyH + (Noise(x / 9.0, seed, 9) - .5) * 2; if (b > low) return Rgba.Clear;
            foreach (double wx in new[] { .17, .81 }) { double dx = (u - wx) * w, dy = b - bodyH; if (dx * dx + dy * dy < h * h * .055) return wheels ? Rgba.Clear : dx * dx + dy * dy > h * h * .04 ? m[1] : Ink; }
            double cab0 = roof0 - .1 + .1 * Math.Clamp(1 - (b - 2) / hood, 0, 1), cab1 = roof1 + .1 - .1 * Math.Clamp(1 - (b - 2) / hood, 0, 1); bool win = b > h * .1 && b < hood * .92 && u > cab0 + .022 && u < cab1 - .022; double mid = (roof0 + roof1) / 2; if (win && Math.Abs(u - mid) > .013) { double j = Hash((int)((u - cab0) * 5), 1, seed); double tooth = Noise(x / 2.6, 1, seed + 3) * h * .16; if (b > hood * .92 - tooth && j > .3) return Rgba.Lerp(Ink, Teal[5], tone * .8); return (x + y) % 23 < 2 && j > .6 ? Rgba.Lerp(Ink, Teal[4], tone) : Rgba.Lerp(Ink, m[1], .35); }
            double t = b - p < 1.5 ? .78 : b < hood ? .5 : b < hood + 2 ? .66 : b < hood + 3 ? .24 : .48 - (b - hood) / h * .4; if (Math.Abs(u - mid) < .005 || Math.Abs(u - roof0 + .06) < .004 || Math.Abs(u - roof1 - .05) < .004) t -= .24; if (b > h * .72 && b < h * .75) t -= .14; t += (Fbm(x / 13.0, y / 9.0, seed, 3) - .5) * .36 * sag; bool r = Fbm(x / 11.0, y / 10.0, seed + 4, 3) + (b / h - .5) * .16 > .55; return Rgba.Lerp(Ink, Pick(r ? Scrap : m, t, x, y, .4), tone);
        });
        void Dot(double u, double v, double r, Rgba q) => c.Ellipse(new(x0 + u * w, top + v * h), r, r, q); Dot(.02, .58, h * .06, Rgba.Lerp(Ink, Tin[6], tone)); Dot(.985, .58, h * .05, Rgba.Lerp(Ink, Scrap[4], tone)); int hx = x0 + (int)(((roof0 + roof1) / 2 + .03) * w); c.Rect(hx, top + (int)(h * .53), (int)(w * .05), 2, Rgba.Lerp(Ink, Tin[6], tone));
        if (wheels) foreach (double wx in new[] { .17, .81 }) { double r = h * .19; Pt o = new(x0 + wx * w, top + h - r); c.Ellipse(o, r, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); return Rgba.Lerp(Ink, d > .62 ? (d > .9 ? Tin[3] : Tin[1]) : d > .5 ? Tin[5] : Fbm(u * 3, v * 3, seed, 2) > .5 ? Scrap[3] : Tin[2], tone); }); c.Rect((int)(o.X - r), top + h - 2, (int)(r * 2), 2, Rgba.Lerp(Ink, Tin[1], tone)); }
    }
    public static readonly Rgba[][] Cars = { Ramp("0A0E10 121B1E 1C2C30 2A4448 3C6062 588480 86AC9C B8D0B4"), Ramp("0E0D0A 1C1A13 312C1C 4F4628 756638 A08C4C C8B868 F0E68C"), Ramp("0C0C0F 16161B 24242B 383842 50505C 6E6E7E 9494A4 C7C7D1"), Ramp("0E0A08 1E130E 38211A 5E3422 88492A B0623A CC8656 E8B088") };

    /// <summary>Heap of scrap metal: plates, tubes, tyres, springs. top gives the ridge row per column.</summary>
    public static void Heap(PixelCanvas c, int x0, int x1, Func<double, double> top, int seed, double tone, Rgba back)
    {
        for (int x = x0; x < x1; x++) for (int y = Math.Max(0, (int)top(x)); y < c.Height; y++) { double r = Rock(x, y, 13, seed, .62); c.Set(x, y, Rgba.Lerp(Ink, r < 0 ? Tin[0] : Fbm(x / 20.0, y / 14.0, seed, 2) > .5 ? Pick(Scrap, r * .7, x, y, .3) : Pick(Tin, r * .8, x, y, .3), tone)); }
        int n = (x1 - x0) / 8; for (int k = 0; k < n; k++) { double x = x0 + 6 + Hash(k, 1, seed) * (x1 - x0 - 12), y = top(x) + Hash(k, 2, seed) * 46 - 3, r = 4 + Hash(k, 3, seed) * 7, a = Hash(k, 4, seed) * 180; int kind = (int)(Hash(k, 5, seed) * 5); Rgba Q(Rgba q) => Rgba.Lerp(Ink, q, tone); Pt o = new(x, y), d = new Pt(r * 1.8, 0).Rotate(a);
            if (kind == 0) { c.Ellipse(o, r, r * .8, (u, v) => { double e = u * u + v * v; return e < .28 ? Ink : e > .8 ? Q(Tin[4]) : Q(Tin[2]); }); } else if (kind == 1) c.Limb(o - d, o + d, 1.6, 1.6, (_, s) => Q(s > 0 ? Tin[3] : Tin[6])); else if (kind == 2) c.Poly(new[] { o + new Pt(-r, -r * .5).Rotate(a), o + new Pt(r, -r * .7).Rotate(a), o + new Pt(r * .8, r * .6).Rotate(a), o + new Pt(-r * .9, r * .4).Rotate(a) }, (p, q) => Q(q < y - r * .3 ? Scrap[5] : Scrap[3])); else if (kind == 3) for (int s = 0; s < 6; s++) c.Line(o + new Pt(s * 2 - 6, -3), o + new Pt(s * 2 - 5, 3), Q(Tin[5])); else { c.Limb(o - d * .8, o + d * .8, r * .4, r * .4, (t, s) => Q(s > .3 ? Teal[2] : s < -.4 ? Teal[5] : Teal[3])); } }
    }

    // ---------- floors ----------
    /// <summary>Walkable ground from slightly above, with puddles that mirror what stands behind. kind 0: worn setts, 1: sewer slabs, 2: broken concrete, 3: oily dirt.</summary>
    public static PixelCanvas Ground(PixelCanvas src, int kind, int seed, double wet, Action<PixelCanvas> marks, Func<int, int, Rgba> front)
    {
        var c = new PixelCanvas(src.Width, 80); int w = c.Width, fy = Y(0); var smear = new Rgba[w, 30]; var m = kind == 1 ? Plaster : kind == 3 ? Ramp("0A0A0A 151311 211C18 302922 42382D 574A3A 72624C") : Ramp("0A0B0E 13151A 1D2026 2A2D34 3B3F46 51555A 6D706E");
        for (int d = 0; d < 30; d++) for (int x = 0; x < w; x++) { int a = 3 + d * 8, wob = (int)Math.Round(Math.Sin(d * .9 + x * .05) * (.7 + d * .03)); double r = 0, g = 0, b = 0; for (int j = 0; j < 12; j += 2) { var p = src.Get(Math.Clamp(x + wob, 0, w - 1), Math.Max(0, fy - a - j)); r += p.R; g += p.G; b += p.B; } smear[x, d] = new((byte)(r / 6), (byte)(g / 6), (byte)(b / 6)); }
        c.Shade(0, 2, w - 1, 31, (x, y) =>
        {
            double v = (y - 2) / 28.0; int sk = (int)(x + (x - w / 2.0) * v * .1); double t = .46 - v * .16 + (Fbm(x / 40.0, y / 9.0, seed, 3) - .5) * .4;
            if (kind == 0) { int row = y < 6 ? 0 : y < 11 ? 1 : y < 17 ? 2 : y < 24 ? 3 : 4, y0 = new[] { 2, 6, 11, 17, 24 }[row], hh = new[] { 4, 5, 6, 7, 8 }[row], sw = 12 + row * 2, a = Wrap(sk + row % 2 * sw / 2, sw), i = (sk + row % 2 * sw / 2 + 9000) / sw; if (a == 0 || y == y0 + hh - 1) t -= .24; else { t += (Hash(i, row, seed) - .5) * .22; if (y == y0) t += .14; if (a == 1) t += .06; } }
            else if (kind == 1) { int row = y < 10 ? 0 : 1, tw = 52 + row * 8, a = Wrap(sk + row * 24, tw); if (a == 0 || y is 10) t -= .24; else if (a == 1 || y == 11) t += .1; }
            else if (kind == 2) { t += (Hash(x, y, seed) - .5) * .1; double cr = Math.Abs(Fbm(x / 28.0, y / 9.0, seed + 9, 3) - .5); if (cr < .014) t -= .28; else if (cr < .022) t += .1; if (Wrap(sk, 150) == 0) t -= .25; }
            else { t += (Hash(x, y, seed) - .5) * .16; double rut = Math.Sin(y * .8 + Fbm(x / 50.0, 1, seed, 2) * 4) * .06; t += rut; if (Hash(x / 2, y, seed + 3) > .985) return Pick(Scrap, .6, x, y); if (Hash(x / 3, y, seed + 4) > .99) return Tin[5]; }
            var dry = Pick(m, t, x, y, .5); var mir = smear[x, Math.Min(29, y - 2)]; double pud = Fbm(x / 60.0, y / 9.0, seed + 40, 3) + wet - Math.Abs(v - .5) * .16 - .5; if (pud < 0) return Rgba.Lerp(dry, mir, .2); if (pud < .014) return Rgba.Lerp(mir, Plaster[6], .3); return Rgba.Lerp(mir, Murk, .1 + v * .2);
        });
        marks?.Invoke(c); for (int x = 0; x < w; x++) { bool chip = Noise(x / 6.0, 1, seed + 3) > .78; c.Px[x] = chip ? C("8F8A6C") : Lip; c.Px[w + x] = LipLow; c.Px[30 * w + x] = m[5]; c.Px[31 * w + x] = m[2]; c.Px[32 * w + x] = Ink; } c.Shade(0, 33, w - 1, 79, front); return c;
    }

    // ---------- walkable tops ----------
    /// <summary>Three slices of a deck. 0: scaffold planks (thin, so a bin fits below), 1: car roof, 2: hanging sheet, 3: sewer pipe, 4: billboard catwalk, 5: charred planks.</summary>
    public static (PixelCanvas, PixelCanvas, PixelCanvas) Deck(int kind, double tone = 1, Rgba[] body = null)
    {
        PixelCanvas S(int e)
        {
            int h = kind is 0 or 5 ? 14 : 26; var c = new PixelCanvas(32, h); int T(int x) => e < 0 ? x : 31 - x; Rgba Q(Rgba q) => Rgba.Lerp(Ink, q, tone); var wood = kind == 5 ? Ramp("070606 100D0C 1C1512 2C1F18 402A1E 5A3A26 7A5234") : Wood;
            if (kind is 0 or 5) { c.Shade(0, 2, 31, 6, (x, y) => Q(Pick(wood, .66 - (y - 2) * .1 + (x is 15 or 16 ? -.3 : 0) + (Noise(x / 6.0, y / 2.0, 3 + e) - .5) * .3, x, y, .3))); c.Rect(0, 7, 32, 1, Q(Ink)); if (kind == 5) for (int x = 0; x < 32; x++) if (Noise(x / 2.5, e + 3, 6) > .6) c.Set(x, 6, Flame[4]); if (e != 0) { c.Shade(e < 0 ? 0 : 27, 2, e < 0 ? 4 : 31, 13, (x, y) => Q(Pick(Tin, .8 - Math.Abs(T(x) - 1.2) * .14, x, y, .2))); c.Rect(e < 0 ? 0 : 22, 7, 10, 3, Q(Tin[4])); c.Rect(e < 0 ? 0 : 22, 7, 10, 1, Q(Tin[6])); c.Rect(T(8), 6, 2, 5, Q(Scrap[5])); } }
            if (kind == 1) { var m = body ?? Cars[0]; c.Shade(0, 2, 31, 11, (x, y) => { if (e != 0 && T(x) < Math.Max(0, 5 - y) * 1.5) return Rgba.Clear; double t = .66 - (y - 2) * .06; return Q(Fbm(x / 7.0 + e * 5, y / 5.0, 9, 2) > .56 ? Pick(Scrap, t, x, y, .4) : Pick(m, t, x, y, .3)); }); c.Rect(0, 11, 32, 1, Q(Ink)); if (e != 0) c.Rect(T(0), 2, 1, 1, Rgba.Clear); }
            if (kind == 2) { for (int x = 0; x < 32; x++) { int k = Wrap(x, 8), dip = k is 0 or 7 ? 1 : k is 3 or 4 ? -1 : 0; for (int y = 2; y < 9 + dip; y++) c.Set(x, y, Q(Sheet(x + e * 32, y, .62 - (y - 2) * .05, 14, 8, .58))); c.Set(x, 9 + dip, Q(Ink)); } if (e != 0) { c.Rect(e < 0 ? 1 : 25, 0, 6, 12, Q(Tin[4])); c.Rect(e < 0 ? 1 : 25, 0, 6, 1, Q(Tin[7])); c.Ellipse(new(e < 0 ? 4 : 28, 8), 2, 2, Q(Tin[1])); } }
            if (kind == 3) { c.Shade(0, 2, 31, 25, (x, y) => { double v = (y - 2) / 23.0, t = .74 - v * .62 + (v > .82 ? .18 : 0); bool f = e != 0 && T(x) < 7; if (!f && (y < 4 || y > 23)) return y < 4 ? Q(Pick(Tin, .5, x, y)) : Rgba.Clear; if (f) t += T(x) is 0 ? .14 : T(x) == 6 ? -.26 : .05; else if (T(x) == 7 && e != 0) t -= .3; if (f && T(x) is 3 && y % 6 == 0) return Q(Tin[7]); var q = Fbm((x + e * 32) / 8.0, y / 7.0, 5, 3) > .54 ? Pick(Scrap, t, x, y, .4) : Pick(Plaster, t, x, y, .3); return Q(v > .8 ? Rgba.Lerp(q, Sludge[5], .34) : q); }); }
            if (kind == 4) { c.Rect(0, 2, 32, 4, Q(Tin[4])); c.Rect(0, 2, 32, 1, Q(Tin[6])); for (int x = 0; x < 32; x += 3) c.Rect(x, 3, 1, 2, Q(Tin[1])); for (int x = 0; x < 32; x++) { int k = x % 16, d = k < 8 ? k : 15 - k; c.Rect(x, 7 + d, 1, 2, Q(Tin[4])); } c.Rect(0, 15, 32, 3, Q(Scrap[3])); c.Rect(0, 15, 32, 1, Q(Scrap[5])); foreach (int x in new[] { 6, 22 }) { c.Rect(x, 18, 5, 4, Q(Tin[3])); c.Rect(x + 1, 21, 3, 1, Q(Straw)); } if (e != 0) for (int k = 0; k < 4; k++) c.Rect(T(k), 2, 1, 16, Q(Tin[k == 0 ? 7 : k == 3 ? 2 : 5])); }
            for (int x = 0; x < 32; x++) { if (kind == 1 && e != 0 && T(x) < 3) continue; c.Px[x] = Rgba.Lerp(Ink, kind == 5 ? C("D9B070") : Lip, tone < 1 ? .3 + tone * .7 : 1); c.Px[32 + x] = Rgba.Lerp(Ink, LipLow, tone < 1 ? .3 + tone * .7 : 1); } return c;
        }
        return (S(-1), S(0), S(1));
    }

    /// <summary>Steel tubes, clamps and cross braces of a scaffold, drawn behind the fighters. w and h in pixels, the deck lies on top.</summary>
    public static PixelCanvas Scaffold(int w, int h, int seed, double tone, int legs = 2, bool rail = true, int up = 34)
    {
        var c = new PixelCanvas(w, h + up); void P(double x0, double y0, double x1, double y1, double r, double t, int s) => Pipe(c, new(x0, y0), new(x1, y1), r, t * tone, s); double gap = (w - 14.0) / (legs - 1); P(7, up + 14, 7 + gap, h + up - 10, 1.3, .3, seed + 1); if (legs > 2) P(w - 7, up + 14, w - 7 - gap, h + up - 10, 1.3, .3, seed + 2);
        P(2, up + h * .56, w - 2, up + h * .56, 1.5, .36, seed + 3); for (int k = 0; k < legs; k++) { double x = 7 + gap * k; P(x, rail ? 2 : up, x, h + up - 3, 2.1, .42, seed + 5 + k); c.Rect((int)x - 5, h + up - 3, 11, 3, Rgba.Lerp(Ink, Tin[4], tone)); c.Rect((int)x - 3, up + (int)(h * .56) - 3, 7, 6, Rgba.Lerp(Ink, Scrap[4], tone)); c.Rect((int)x - 3, up + (int)(h * .56) - 3, 7, 1, Rgba.Lerp(Ink, Scrap[6], tone)); }
        if (rail) { P(3, 5, w - 3, 5, 1.4, .36, seed + 9); P(3, 19, w - 3, 19, 1.1, .3, seed + 10); } return c;
    }

    /// <summary>Post of welded scrap at both ends of a place; the inner 16 px are visible at the camera limit.</summary>
    public static PixelCanvas EdgePost(int seed, double tone = .8, Rgba? glow = null)
    {
        var c = new PixelCanvas(64, 416); c.Rect(0, 0, 40, 416, Ink); c.Shade(20, 0, 51, 415, (x, y) => { int p = (y + seed * 40) / 76, e = (y + seed * 40) % 76; double edge = 49 + (Hash(p, 1, seed) - .5) * 6; if (x > edge) return Rgba.Clear; if (e < 2 || x > edge - 1.5) return Tin[5]; if (e > 73) return Ink; if (e is 6 or 68 && x % 12 == 5) return Tin[6]; return p % 3 == 0 ? Bricks(x, y, .34, seed, .4) : Sheet(p % 3 == 1 ? x : y, p % 3 == 1 ? y : x, .4, seed + p, 8, .6); });
        Pipe(c, new(45, -4), new(45, 420), 3.2, .4, seed, 70); for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(Ink, c.Px[i], tone); if (glow is Rgba g) Glow(c, 52, 330, 50, 150, g, .4); return c;
    }

    /// <summary>Black shapes right in front of the camera get a thin edge of light.</summary>
    public static PixelCanvas FrontShapes(Location L, Rgba rim, Action<PixelCanvas, Rgba> draw) { var c = L.NewLayer(-.25); draw(c, C("040507")); c.Rim(0, -1, rim); return c; }
}

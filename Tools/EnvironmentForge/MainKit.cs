using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Shared hand of the Mainstream Mantis places: cold marble, gold, records and himself, always himself.
/// White and gold belong ABOVE the lane. Behind the fighters (y 0 to 4) every place keeps one cool middle or dark tone, so that his white suit and the maroon monkey both stand out.
/// </summary>
public static class Hit
{
    public static readonly Rgba Ink = C("0C1018"), White = C("FFFFFF"), Ivory = C("FFF8E7"), Champagne = C("F5D9A0"), GoldC = C("FFC83D"), Glass = C("15151C");
    public static readonly Rgba[] Cold = Ramp("1A2233 2C3850 465672 667892 8A9BB4 AEBCD0 CDD8E6 E8EFF7 FDFEFF");
    public static readonly Rgba[] Gilt = Ramp("22180F 4A3216 7A5620 B8862B E2A834 FFC83D FFE08A FFF6D6");
    /// <summary>Gold far away or in shadow: never brighter than a fighter.</summary>
    public static readonly Rgba[] Old = Ramp("171512 2E261A 4C3C22 6E562C 94743A B8944E D8B672 F0D8A0");
    public static readonly Rgba[] Slate = Ramp("0A0E1A 131A2C 1E2840 2B3854 3C4B6C 546588 7486A8 9FB0CC D0DCEC");
    public static readonly Rgba[] Bottle = Ramp("07110F 0D1D1A 142C27 1D3E36 2A5448 3D6E5E 5C9180 8FBCAA D0ECDF");
    public static readonly Rgba[] Skin = Ramp("16301C 2F5D33 4C8C3C 7BC950 B4EC8C E6FFD0");
    public static readonly Rgba[] Suit = Ramp("6C6A7C A09AA0 CFC6B8 E8E2D0 FFF8E7 FFFFFF");
    public static readonly Rgba[] Shade = Ramp("05060A 0E0F16 15151C 2A2C3A 50566C A8B4CC FFFFFF");

    public static int X(double w) => Location.X(w);
    public static int Y(double w) => Location.Y(w);
    public static double Frac(double v) => v - Math.Floor(v);
    public static int Wrap(int a, int m) => ((a % m) + m) % m;
    public static Rgba Dim(Rgba q, double k, Rgba? to = null) => Rgba.Lerp((to ?? Ink).WithAlpha(q.A), q, k);
    public static void Mix(PixelCanvas c, int x, int y, Rgba q, double k) => Pop.Mix(c, x, y, q, k);
    public static Rgba[] Toward(Rgba[] m, Rgba to, double k) => m.Select(q => Rgba.Lerp(q, to, k)).ToArray();
    /// <summary>Polished metal across a rounded profile: v from -1 to 1.</summary>
    public static Rgba Metal(double v, int x, int y, Rgba[] m = null, double gain = 1) => Pop.Chrome(v, x, y, gain, m ?? Gilt);

    // ---------- stone ----------
    /// <summary>Tone of a marble slab with long thin veins, -0.2 to 0.1. Add it to the light of the wall.</summary>
    public static double Vein(double x, double y, int seed)
    {
        double w = Fbm(x / 90, y / 70, seed, 4), a = Math.Abs(Fbm((x + y * .7 + w * 130) / 74, (y - x * .22) / 120, seed + 5, 4) - .5), b = Math.Abs(Fbm((x - y * .5 + w * 90) / 38, y / 60, seed + 9, 3) - .5);
        return (w - .5) * .10 - (a < .010 ? .17 : a < .024 ? .07 : 0) - (b < .008 ? .06 : 0);
    }
    /// <summary>Column of marble with a gold foot and head. x0..x1 in pixels.</summary>
    public static void Pillar(PixelCanvas c, int x0, int x1, int top, int bottom, Rgba[] m, Rgba[] g, double tone, int seed)
    {
        double w = x1 - x0; c.Shade(x0, top, x1 - 1, bottom, (x, y) =>
        {
            double u = (x + .5 - x0) / w; double flute = Math.Abs(Frac(u * 7) - .5) * 2; double t = tone + .22 - Math.Pow(u, 1.2) * .46 + (flute < .28 ? -.09 : .02) + Vein(x, y, seed) * .5; return Pick(m, t, x, y, .4);
        });
        foreach (int e in new[] { top, bottom - 13 }) { c.Shade(x0 - 5, e, x1 + 4, e + 13, (x, y) => { int j = y - e, cut = j is < 3 or > 10 ? 0 : 3; if (x < x0 - 5 + cut || x > x1 + 4 - cut) return Rgba.Clear; return Metal((x + .5 - (x0 + x1) / 2.0) / (w / 2 + 5), x, y, e == top ? g : m, (j is 3 or 10 ? .45 : .95) * (e == top ? 1 : .86)); }); }
    }

    // ---------- records ----------
    /// <summary>A record that catches the light in two opposite fans. squeeze below 1 turns it away.</summary>
    public static void Record(PixelCanvas c, double cx, double cy, double r, Rgba[] m, Rgba[] label, double tone = .5, double turn = 0, double squeeze = 1, double gain = 1)
    {
        c.Ellipse(new(cx, cy), Math.Max(.6, r * squeeze), r, (u, v) =>
        {
            double d = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u); int x = (int)(cx + u * r), y = (int)(cy + v * r); if (d < Math.Max(.045, .8 / r)) return m[0]; if (d < .3) return Pick(label, .62 - v * .25 + (d > .25 ? -.25 : 0), x, y, .2); if (d < .345) return m[1];
            double s = Math.Pow(Math.Abs(Math.Cos(a + .85 + turn)), 7), s2 = Math.Pow(Math.Abs(Math.Cos(a - .5 + turn)), 26); int ring = (int)(d * r); double g = r < 9 ? 0 : ring % 3 == 0 ? -.13 : 0; if (d > .955) return Pick(m, tone + .32 - v * .2, x, y, .1); if (Math.Abs(d - .62) < .9 / r) g -= .14; return Pick(m, (tone - .1 + s * .46 + s2 * .2 + g - v * .04) * gain, x, y, .3);
        });
    }
    /// <summary>Gold record in its frame with a little plate below. The whole industry on one nail.</summary>
    public static void Framed(PixelCanvas c, int x, int y, int w, int h, Rgba[] mat, Rgba[] g, double tone, int seed, double turn = 0)
    {
        c.Shade(x, y, x + w - 1, y + h - 1, (i, j) => { int a = i - x, b = j - y, e = Math.Min(Math.Min(a, b), Math.Min(w - 1 - a, h - 1 - b)); if (e == 0) return g[1]; if (e < 3) return b < 3 || a < 3 ? g[6] : g[3]; if (e == 3) return Dim(mat[1], .8); return Pick(mat, .3 - b / (double)h * .12 + (Wrap(a + b, 90) < 9 ? .08 : 0), i, j, .4); });
        double r = Math.Min(w * .36, (h - 16) * .42); Record(c, x + w / 2.0, y + 5 + (h - 14) * .47, r, g, seed % 3 == 0 ? Skin : seed % 3 == 1 ? Suit : Shade[2..], tone, turn); int py = y + h - 11; c.Rect(x + w / 2 - w / 5, py, w / 5 * 2, 5, g[5]); c.Rect(x + w / 2 - w / 5 + 2, py + 2, w / 5 * 2 - 4, 1, g[2]);
    }

    // ---------- himself ----------
    public enum Pose { Fold, Point, Wide, Watch }
    public record Look(Rgba[] skin, Rgba[] suit, Rgba[] gold, Rgba[] dark, Rgba line);
    public static readonly Look Real = new(Skin, Suit, Gilt, Shade, Ink);
    public static Look Mono(Rgba[] m, double lo, double hi) { Rgba[] R(double a, double b) => Enumerable.Range(0, 6).Select(i => m[(int)Math.Round(Math.Clamp(a + (b - a) * i / 5, 0, 1) * (m.Length - 1))]).ToArray(); double s = hi - lo; return new(R(lo, lo + s * .8), R(lo + s * .3, hi), R(lo + s * .2, lo + s * .9), R(lo, lo + s * .5), m[0]); }

    /// <summary>Mainstream Mantis for portraits, statues and as a stand-in: tall and thin, white suit with gold lapels, records on the shoulders, claws folded. h: foot to head in pixels.</summary>
    public static void Mantis(PixelCanvas dst, Pose pose, double cx, double foot, double h, Look k, bool flip = false)
    {
        int W = (int)(h * 1.5) + 8, H = (int)(h * 1.28) + 8; var c = new PixelCanvas(W, H); double ox = W * .42, oy = H - 4; Pt P(double x, double y) => new(ox + x * h, oy - y * h); double S(double v) => Math.Max(.75, v * h);
        void L(double x0, double y0, double x1, double y1, double a, double b, Rgba[] m, double t = .62, double k2 = .24) => c.Limb(P(x0, y0), P(x1, y1), S(a), S(b), (u, v) => Pick(m, t - v * k2 * Math.Sign(y0 - y1 + 1e-6) , (int)(u * 40), (int)(v * 6), .15));
        void Q(Rgba[] m, double t, params (double x, double y)[] p) { double x0 = p.Min(q => q.x), x1 = p.Max(q => q.x); c.Poly(p.Select(q => P(q.x, q.y)).ToArray(), (x, y) => Pick(m, t - ((x - ox) / h - x0) / (x1 - x0) * .3 + .1, x, y, .2)); }
        void Claw(double sx, double sy, double ex, double ey, double wx, double wy, double tx, double ty, bool back)
        {   // sleeve, forearm, and the folding blade with its teeth
            double t = back ? .36 : .62; L(sx, sy, ex, ey, .036, .028, k.suit, t); L(ex, ey, ex + (wx - ex) * .45, ey + (wy - ey) * .45, .030, .027, k.suit, t); double mx = ex + (wx - ex) * .45, my = ey + (wy - ey) * .45; L(mx - (wx - ex) * .04, my - (wy - ey) * .04, mx, my, .034, .034, k.gold, t + .1); L(mx, my, wx, wy, .022, .024, k.skin, t);
            L(wx, wy, tx, ty, .022, .004, k.skin, t + .1); if (h > 60) for (int i = 1; i < 5; i++) { double u = i / 5.0; Pt a = P(wx + (tx - wx) * u, wy + (ty - wy) * u), d = P(tx, ty) - P(wx, wy), n = new Pt(d.Y, -d.X) * (1 / d.Length); if (n.X * (mx - wx) - n.Y * (my - wy) < 0) n = n * -1; c.Limb(a, a + n * S(.032 * (1 - u * .4)), S(.007), .5, k.gold[^2]); }
        }
        // behind: far claw, coat tails, far leg
        if (pose == Pose.Wide) Claw(-.10, .72, -.25, .70, -.31, .93, -.17, 1.03, true); else if (pose == Pose.Watch) Claw(-.09, .72, -.19, .56, -.10, .48, -.03, .46, true); else Claw(.06, .71, .10, .54, .17, .72, .20, .57, true);
        Q(k.suit, .3, (-.05, .5), (-.17, .16), (-.10, .19), (-.03, .12), (.06, .20), (.07, .5)); L(-.03, .44, -.055, .22, .046, .036, k.suit, .36); L(-.055, .22, -.045, .03, .034, .022, k.suit, .34);
        L(.03, .44, .065, .23, .05, .038, k.suit, .7); L(.065, .23, .055, .03, .036, .024, k.suit, .66); foreach (double x in new[] { -.045, .055 }) { L(x - .01, .012, x + .055, .008, .018, .012, k.dark, .45); if (h > 50) L(x - .012, .035, x + .012, .035, .024, .024, k.gold, .5); }
        // armor skirt, waist, chest
        Q(k.suit, .62, (-.075, .5), (-.105, .33), (-.035, .31), (-.02, .5)); Q(k.suit, .74, (.012, .5), (.03, .32), (.115, .34), (.072, .5)); if (h > 70) for (int i = 1; i < 4; i++) { L(-.08 - i * .006, .5 - i * .045, -.025, .497 - i * .045, .004, .004, k.gold, .5); L(.016 + i * .004, .497 - i * .045, .078 + i * .009, .5 - i * .045, .004, .004, k.gold, .6); }
        Q(k.suit, .74, (-.062, .48), (.066, .48), (.066, .56), (.128, .76), (.03, .80), (-.03, .80), (-.122, .76), (-.062, .56)); Q(k.dark, .4, (-.004, .55), (-.034, .785), (.052, .785), (.022, .55)); Q(k.skin, .3, (.004, .57), (.0, .77), (.02, .77), (.022, .60)); L(-.045, .79, .0, .56, .012, .009, k.gold, .7); L(.062, .79, .016, .56, .012, .009, k.gold, .8);
        c.Shade((int)(ox - .07 * h), (int)(oy - .515 * h), (int)(ox + .072 * h), (int)(oy - .47 * h), (x, y) => c.Get(x, y).A == 0 ? Rgba.Clear : Pick(k.gold, .7 - (x - ox) / h * 3, x, y, .2)); if (h > 60) c.Ellipse(P(.012, .492), S(.022), S(.022), k.gold[^1]);
        // neck and head: a triangle that hangs from two huge dark lenses
        L(.006, .77, .022, .87, .024, .021, k.skin, .5); Q(k.suit, .5, (-.04, .80), (.0, .775), (.055, .79), (.06, .825), (.01, .80), (-.035, .83));
        c.Poly(new[] { P(-.072, .985), P(-.03, 1.005), P(.06, 1.005), P(.112, .975), P(.10, .93), P(.058, .845), P(.034, .835), P(.012, .85), P(-.05, .925) }, (x, y) => Pick(k.skin, .72 - ((x - ox) / h) * 1.6 - (1.0 - (oy - y) / h) * 1.2, x, y, .2));
        c.Limb(P(-.052, .953), P(-.006, .943), S(.030), S(.026), (u, v) => k.dark[1]); c.Limb(P(.054, .943), P(.100, .951), S(.028), S(.028), (u, v) => k.dark[1]); L(-.075, .972, .115, .970, .007, .007, k.gold, .8); if (h > 40) { L(-.055, .962, -.03, .945, .006, .004, k.dark, 1, 0); L(.064, .960, .078, .948, .005, .004, k.dark, .8, 0); } if (h > 80) L(.03, .868, .062, .876, .004, .003, k.dark, .3, 0);
        foreach (var (x, y, a, b, e, g) in new[] { (-.01, 1.0, -.10, 1.055, -.27, 1.015), (.02, 1.003, -.05, 1.085, -.22, 1.075) }) { L(x, y, a, b, .008, .007, k.skin, .35); L(a, b, e, g, .007, .002, k.skin, .45); }
        // shoulder plates
        foreach (var (x, y, sq, t) in new[] { (-.125, .735, .8, .42), (.128, .735, .9, .56) }) { Pt p = P(x, y); c.Ellipse(p, S(.074 * sq) + 1, S(.074) + 1, k.line); Record(c, p.X, p.Y, S(.072), k.gold, k.suit, t, 0, sq); }
        if (pose == Pose.Point) Claw(.10, .72, .27, .69, .43, .75, .60, .70, false); else if (pose == Pose.Wide) Claw(.12, .72, .27, .68, .35, .93, .20, 1.06, false); else if (pose == Pose.Watch) Claw(.10, .72, .19, .57, .07, .55, -.05, .60, false); else Claw(.10, .71, .185, .54, .235, .76, .275, .585, false);
        c.Outline(k.line); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) dst.Set((int)Math.Round(cx + (flip ? -1 : 1) * (x - ox)), (int)Math.Round(foot - oy + y), c.Get(x, y));
    }

    /// <summary>Picture of him in a frame. kind 0 to 3 changes pose, crop and paper.</summary>
    public static void Portrait(PixelCanvas c, int x, int y, int w, int h, int kind, Rgba[] g, double keep = 1, Rgba? to = null, bool frame = true)
    {
        var o = new PixelCanvas(w, h); var paper = new[] { Bottle, Slate, Old, Cold }[kind % 4]; double cx = w * .5, cy = h * .42; o.Shade(0, 0, w - 1, h - 1, (a, b) =>
        {
            double u = (a - cx) / w, v = (b - cy) / w; if (kind % 2 == 0) { double d = Math.Sqrt(u * u + v * v); return Pick(paper, .5 - d * .42 + ((int)(d * w) % 7 == 0 ? -.08 : 0), a, b, .3); } double ray = Frac(Math.Atan2(v, u) / Tau * 16); return Pick(paper, ray < .5 ? .46 : .32, a, b, .2);
        });
        if (kind % 4 == 1) o.Ellipse(new(cx, cy), w * .36, w * .36, (u, v) => Pick(Gilt, .7 - v * .2, (int)(u * 50), (int)(v * 50), .4));
        switch (kind % 4) { case 0: Mantis(o, Pose.Fold, w * .47, h * 1.62, h * 1.42, Real); break; case 1: Mantis(o, Pose.Point, w * .40, h * .97, Math.Min(h * .8, w * 1.2), Real); break; case 2: Mantis(o, Pose.Fold, w * .44, h * 2.35, h * 2.2, Real); break; default: Mantis(o, Pose.Wide, w * .5, h * 1.25, h * 1.02, Real); break; }
        for (int i = 0; i < o.Px.Length; i++) o.Px[i] = Rgba.Lerp(to ?? Ink, o.Px[i], keep); if (frame) for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { int e = Math.Min(Math.Min(i, j), Math.Min(w - 1 - i, h - 1 - j)); if (e < 4) o.Px[j * w + i] = e == 3 ? g[1] : e == 0 ? g[2] : i < 4 || j < 4 ? g[6] : g[4]; } c.Blit(o, x, y);
    }

    // ---------- floor, walls, decks ----------
    /// <summary>Polished floor that mirrors what stands behind it, with a bright lip where the fighters stand. top(x, row) is the material, front the face below the edge.</summary>
    public static PixelCanvas Ground(PixelCanvas src, Func<int, int, Rgba> top, Func<int, int, Rgba> front, Rgba lip, Rgba lip2, double mirror = .4, double gain = .9)
    {
        var c = new PixelCanvas(src.Width, 80); int w = c.Width, fy = Y(0); c.Shade(0, 2, w - 1, 31, (x, y) =>
        {
            int d = y - 2, a = 3 + d * 6; double r = 0, g = 0, b = 0; for (int j = 0; j < 12; j += 3) { var p = src.Get(x, Math.Max(0, fy - a - j)); r += p.R; g += p.G; b += p.B; } var mir = new Rgba((byte)Math.Min(255, r / 4 * gain), (byte)Math.Min(255, g / 4 * gain), (byte)Math.Min(255, b / 4 * gain)); return Rgba.Lerp(top(x, d), mir, mirror * (1 - d / 60.0));
        });
        c.Shade(0, 32, w - 1, 79, front); for (int x = 0; x < w; x++) { c.Px[x] = lip; c.Px[w + x] = lip2; } return c;
    }
    /// <summary>The wall at each end; its face is column 52. Shade gets the distance from the face and the row.</summary>
    public static void Walls(Location L, double w, Func<int, int, int, Rgba> shade) { var c = new PixelCanvas(64, 416); c.Shade(0, 0, 51, 415, (x, y) => shade(51 - x, x, y)); L.Save("edge_wall.png", c); L.Prop("wall_left", "edge_wall.png", -.4, -2.5, 20); L.Prop("wall_right", "edge_wall.png", w + .4, -2.5, 20, flip: true); }
    /// <summary>Platform in three slices. e is -1, 0, 1; the shader gets the distance from the outer end (99 in the middle piece), a running x without seams and the row.</summary>
    public static void Deck(Location L, string id, int h, Rgba lip, Rgba lip2, Func<int, int, int, Rgba> shade, Action<PixelCanvas, int> more = null)
    {
        PixelCanvas S(int e) { var c = new PixelCanvas(32, h); c.Shade(0, 2, 31, h - 1, (x, y) => shade(e == 0 ? 99 : e < 0 ? x : 31 - x, x + e * 32 + 32, y)); more?.Invoke(c, e); c.Rect(0, 0, 32, 1, lip); c.Rect(0, 1, 32, 1, lip2); return c; } L.Slices(id, S(-1), S(0), S(1));
    }
    public static void Sign(PixelCanvas c, string s, double cx, double y, double h, Rgba face, Rgba side, double gap = .4, double th = .1) { double w = Rap.TextWidth(s, h, gap); RapAlley.Plain(c, s, cx - w / 2 + 1, y + 1, h, side, gap, th); RapAlley.Plain(c, s, cx - w / 2, y, h, face, gap, th); }
    /// <summary>Slow light that slides over gold: a few glints, long pauses.</summary>
    public static PixelCanvas Glints(int w, int h, int n, int frames, int seed, int size = 4) => Pop.Glints(w, h, n, frames, seed, size, Champagne);
}

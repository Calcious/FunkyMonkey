using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Pop;
namespace EnvironmentForge;

/// <summary>Hall of prisms: one stands inside a kaleidoscope. Crystals tall as houses, mirrors that all show her, and light that falls apart into bands.</summary>
public static class PopPrism
{
    const double W = 30, Mid = 15, D = .6, P = .22;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);

    public static Location Build(string root)
    {
        var L = new Location(root, "pop_prism", "Hall of Prisms", W) { MaxRise = 5.2 }; PixelCanvas deep = Kaleidoscope(L), wall = Crystals(L), near = Near(L);
        L.Layer("deep", D, -100, deep); L.Save("turning.png", Turning()); L.Prop("turning", "turning.png", At(Mid, D), Cy, -98, 24, 4, "center", parallax: D); L.Layer("wall", P, -70, wall); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (deep, D), (wall, P), (near, 0)), Seams(0, 3, W), 1.35, i => .2 + i % 2 * .06, Below)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("bands.png", Bands(230, 210)); foreach (var (x, y, i) in new[] { (6.6, 9.9, 0), (23.4, 9.9, 1) }) L.Prop("bands_" + i, "bands.png", x, y, -45, 32, 4 + i * .6, "top-center", flip: i == 1);
        L.Save("prism.png", Turner()); foreach (var (x, y, i) in new[] { (6.6, 10.3, 0), (23.4, 10.3, 1), (11.2, 10.7, 2), (18.8, 10.7, 3) }) L.Prop("prism_" + i, "prism.png", x, y, -28, 24, 6 + i * .5, "top-center", flip: i % 2 == 1);
        L.Save("glints.png", Glints(288, 200, 14, 24, 3, 6)); foreach (var (x, y, i) in new[] { (5.0, 6.4, 0), (15.0, 7.4, 1), (25.0, 6.4, 2) }) L.Prop("glints_" + i, "glints.png", x, y, -26, 24, 5 + i * .7, "center", flip: i == 1); L.Save("motes.png", Rust.Dust(224, 200, 22, 7, Ice)); L.Prop("motes_a", "motes.png", 9, 1.2, -13, 24, 4); L.Prop("motes_b", "motes.png", 21, 1.2, -13, 24, 3.5, flip: true);
        Walls(L, W, 1, 4, Aqua); var (a, b, c) = Deck(3); L.Slices("glass", a, b, c); L.Platform("floor", 0, 0, W, null); L.Platform("glass_middle", 12, 5.2, 6, "glass"); L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid);
        L.Light(Mid, 6.6, "#FFB6E8", 6, .4); L.Light(6.6, 7, "#00FFFF", 6, .45); L.Light(23.4, 7, "#00FFFF", 6, .45); L.Light(3, 2, "#A020F0", 5, .4); L.Light(27, 2, "#A020F0", 5, .4); L.Light(Mid, 1.6, "#6080FF", 7, .35); L.WriteJson(); return L;
    }
    const double Cy = 7.35; const int Fold = 12;
    /// <summary>One slice of the pattern, r and a folded: a facet and its color.</summary>
    static Rgba Slice(double r, double a, int x, int y, double shift, double gain)
    {
        double u = r * Math.Cos(a), v = r * Math.Sin(a); var (id, e) = Facet(u + 700 + shift, v + 300, 34, 9); double h = Hash(id, 1, 5), l = .2 + h * .34 - r / 2600; if (e < .8) return Navy[6]; var m = Hash(id, 2, 5) switch { < .38 => Navy, < .72 => Violet, < .86 => Sea, < .93 => Warm, _ => Gilt }; return Rgba.Lerp(Navy[2], Pick(m, l + .08 + (e < 3 ? .1 : 0), x, y, .3), gain);
    }
    static PixelCanvas Kaleidoscope(Location L)
    {
        var c = L.NewLayer(D); double cx = Px(Mid, D), cy = Y(Cy); c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy), an = Math.Atan2(dx, -dy) / Tau * Fold; int s = (int)Math.Floor(an); double f = an - s; if (Wrap(s, 2) == 1) f = 1 - f; double a = f * Tau / Fold; var q = Slice(r, a, x, y, 0, r < 250 ? .74 : .56);
            // her image, again and again round the middle, every second one mirrored
            double an2 = Math.Atan2(dx, -dy) / Tau * 6 + .5; int s2 = (int)Math.Floor(an2); double a2 = (an2 - s2 - .5) * Tau / 6; double lx = r * Math.Sin(a2), ly = r * Math.Cos(a2); if (Wrap(s2, 2) == 1) lx = -lx; var (p, l) = Diva.At(Diva.Pose.Kick, lx / 128 + .52, 1 - (ly - 74) / 128); if (p != Diva.Part.None) { var d = Diva.Real(p, l * .9, x, y); q = Rgba.Lerp(q, Rgba.Lerp(Navy[3], Math.Abs(s2) > 1 ? Pick(Violet, .2 + l * .5, x, y, .3) : d, .72), 1); }
            double seam = Math.Min(f, 1 - f) * Tau / Fold * r; return seam < 1 ? Navy[1] : q;
        });
        global::EnvironmentForge.Neon.Calm(c, 4.4, 2.0, .3, Lane); return c;
    }
    /// <summary>The middle of the pattern turns through its colors. 140 x 140, 24 frames.</summary>
    static PixelCanvas Turning() => PixelCanvas.Strip(Frames(24, 140, 140, (c, _, t) =>
    {
        c.Shade(0, 0, 139, 139, (x, y) => { double dx = x - 69.5, dy = y - 69.5, r = Math.Sqrt(dx * dx + dy * dy); double n = r / 69; if (n > 1) return Rgba.Clear; if (n > .92) return n > .985 || n < .935 ? Navy[1] : Chrome((n - .96) * 40, x, y, .8); double an = Math.Atan2(dx, -dy) / Tau * 10; int s = (int)Math.Floor(an); double f = an - s; if (Wrap(s, 2) == 1) f = 1 - f; double a = f * Tau / 10; double u = r * Math.Cos(a) + 26 * Math.Cos(t * Tau), v = r * Math.Sin(a) + 26 * Math.Sin(t * Tau); var (id, e) = Facet(u + 200, v + 200, 21, 6); if (e < .8 || Math.Min(f, 1 - f) * Tau / 10 * r < .7) return Navy[2]; var m = Hash(id, 2, 7) switch { < .28 => Violet, < .5 => Warm, < .72 => Sea, < .86 => Gilt, _ => Steel }; return Pick(m, .34 + Hash(id, 1, 7) * .34, x, y, .3); }); for (int q = 0; q < c.Px.Length; q++) if (c.Px[q].A > 0) c.Px[q] = Rgba.Lerp(Navy[3], c.Px[q], .74); Gem(c, 69.5, 69.5, 17, 0, Steel, .6);
    }));

    static void Crystal(PixelCanvas c, double x, double foot, double w, double h, double lean, int seed, Rgba[] m, double tone, double keep = 1)
    {   // a hexagonal pillar seen from the side: three faces, a cut point, veins of light
        double tip = w * .9; c.Shade((int)(x - w - Math.Abs(lean) - 4), (int)(foot - h - 2), (int)(x + w + Math.Abs(lean) + 4), (int)foot, (px, py) =>
        {
            double v = foot - py - .5; if (v < 0 || v > h) return Rgba.Clear; double u = (px + .5 - x - lean * v / h) / w; double top = v > h - tip ? (h - v) / tip : 1; if (Math.Abs(u) > top) return Rgba.Clear; double a = -.36 * top, b = .5 * top; int face = u < a ? 0 : u < b ? 1 : 2; if (Math.Abs(u) > top - 1.3 / w) return Dim(Ice, keep, Navy[3]); if (Math.Min(Math.Abs(u - a), Math.Abs(u - b)) < .9 / w || Math.Abs(v - (h - tip)) < .7) return Dim(m[^2], keep, Navy[3]); double n = Frac((v + u * w * 1.4 + seed * 17) / 74.0); double l = tone + (face == 0 ? .2 : face == 1 ? .02 : -.12) + (n < .12 ? .14 : n < .16 ? .24 : 0) + (v > h - tip ? .1 : 0) - v / h * .02; return Dim(Pick(m, l, px, py, .4), keep, Navy[2]);
        });
    }
    static PixelCanvas Crystals(Location L)
    {
        var c = L.NewLayer(P); double cx = Px(Mid, P); int fy = Y(-.4); foreach (int g in new[] { -1, 1 })
        {
            foreach (var (d, w, h, lean, m, s) in new[] { (15.6, 46, 400, 10.0, Violet, 1), (12.9, 36, 372, 30, Navy, 2), (10.6, 40, 330, -16, Sea, 3), (14.2, 24, 250, -30, Warm, 4), (8.3, 26, 268, 26, Violet, 5), (9.6, 20, 170, 22, Navy, 6), (6.9, 16, 150, -14, Sea, 7), (11.9, 20, 160, 26, Violet, 8) }) Crystal(c, cx + g * d * 32, fy, w, h, -g * lean, s, m, m == Warm ? .24 : m == Sea ? .2 : .34);
            foreach (var (d, w, h) in new[] { (9.0, 20, 130), (12.4, 26, 170), (15.0, 18, 110), (7.6, 14, 84) }) { double x = cx + g * d * 32; c.Shade((int)(x - w), 0, (int)(x + w), h, (px, py) => { double u = (px + .5 - x) / w, top = 1 - py / (double)h; if (Math.Abs(u) > top) return Rgba.Clear; return Math.Abs(u) > top - .06 ? Ice : Math.Abs(u + .2 * top) < .04 ? Violet[6] : Pick(d < 10 ? Violet : Navy, u < -.2 * top ? .6 : .38, px, py, .3); }); }
        }
        global::EnvironmentForge.Neon.Calm(c, 4.4, 1.6, .4, Lane); return c;
    }
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0);
        // tall mirrors on feet; in each of them she does something else
        foreach (var (x, k, mh) in new[] { (2.6, Diva.Pose.Kick, 4.1), (8.6, Diva.Pose.Bow, 3.5), (12.6, Diva.Pose.Spin, 3.0), (17.4, Diva.Pose.Bow, 3.0), (21.4, Diva.Pose.Kick, 3.5), (27.4, Diva.Pose.Spin, 4.1) })
        {
            double px = X(x), h = mh * 32, hw = 27 + mh * 3, top = fy - h; bool flip = x > 15; c.Shade((int)(px - hw - 5), (int)top - 6, (int)(px + hw + 5), fy - 4, (a, b) => { double u = Math.Abs(a + .5 - px), v = b - top; double cut = Math.Max(0, 16 - v); if (u > hw - cut + 5 || v < -5) return Rgba.Clear; if (u > hw - cut || v < 0 || b > fy - 9) return Chrome((u - hw + cut - 2.5) / 2.5, a, b, .85); double st = Wrap((int)(a + b * .7 + x * 40), 90); return Pick(flip ? Violet : Navy, .36 - v / h * .1 + (st is < 14 or > 20 and < 25 ? .12 : 0), a, b, .4); });
            var o = new PixelCanvas((int)(hw * 2), (int)h - 14); Diva.Put(o, k, hw, o.Height - 2, h * .84, Diva.Mono(Violet, .1, .62), flip); for (int i = 0; i < o.Px.Length; i++) if (o.Px[i].A > 0) c.Set((int)(px - hw) + i % o.Width, (int)top + 4 + i / o.Width, o.Px[i]); Gem(c, px, top - 4, 10, 0, Steel, .6); foreach (int g in new[] { -1, 1 }) c.Poly(new Pt[] { new(px + g * hw * .5, fy - 8), new(px + g * (hw + 12), fy), new(px + g * hw * .7, fy) }, Steel[3]);
        }
        foreach (var (x, s) in new[] { (.5, 1.0), (5.6, .8), (10.6, .7), (19.4, .7), (24.5, .8), (29.5, 1.0) }) for (int k = 0; k < 5; k++) Crystal(c, X(x) + (k - 2) * 11 * s, fy, (7 - Math.Abs(k - 2)) * s, (46 - Math.Abs(k - 2) * 13 + Hash(k, (int)x, 3) * 8) * s, (k - 2) * 8 * s, k, k % 2 == 0 ? Violet : Navy, .4);
        global::EnvironmentForge.Neon.Calm(c, 3.8, 1.4, .58, Lane);
        // where the light platforms come from: a chrome rod with a lens, exactly over x 4.5 and 25.5
        foreach (double x in new[] { 4.5, 25.5 }) { int px = X(x); c.Rect(px - 1, 0, 3, Y(6.0), Steel[4]); c.Rect(px - 1, 0, 1, Y(6.0), Steel[6]); c.Shade(px - 13, Y(6.0), px + 13, Y(6.0) + 9, (a, b) => Chrome((b - Y(6.0)) / 4.5 - 1, a, b)); c.Shade(px - 9, Y(6.0) + 10, px + 9, Y(6.0) + 17, (a, b) => Math.Abs(a - px) > 9 - (b - Y(6.0) - 10) * .5 ? Rgba.Clear : b > Y(6.0) + 15 ? Aqua : Sea[3]); Gem(c, px + .5, Y(6.0) + 4, 8, 0, Gilt, .64); }
        foreach (double x in new[] { 12.35, 17.65 }) { c.Rect(X(x), 0, 1, Y(5.2), Steel[6]); c.Rect(X(x) + 1, 0, 1, Y(5.2), Navy[2]); Gem(c, X(x) + .5, Y(7.2), 7, 0, Steel, .66); } return c;
    }
    /// <summary>White light goes into the cut glass and comes out in seven bands. 230 x 210, 32 frames.</summary>
    static PixelCanvas Bands(int w, int h) => PixelCanvas.Strip(Frames(32, w, h, (c, _, t) => { double sway = Math.Sin(t * Tau) * 4; c.Shade(0, 24, w - 1, h - 1, (x, y) => { double dx = x + .5 - w / 2.0, dy = y - 4, deg = Math.Atan2(dx, dy) * 180 / Math.PI - 4 - sway, k = (deg + 21) / 6; if (k < 0 || k >= 7) return Rgba.Clear; double f = Frac(k), a = Rust.Step(Math.Pow(1 - y / (double)h, 1.1), x, y, 6); return a <= 0 ? Rgba.Clear : Split[(int)k].WithAlpha((byte)((f is < .12 or > .88 ? 60 : 108) * a)); }); }));
    /// <summary>A long cut crystal on a wire that turns. 40 x 96, 24 frames.</summary>
    static PixelCanvas Turner() => PixelCanvas.Strip(Frames(24, 40, 96, (c, i, t) => { c.Rect(19, 0, 2, 26, Steel[5]); const int n = 6; for (int k = 0; k < n; k++) { double a0 = (k + t) / n * Tau, a1 = (k + 1 + t) / n * Tau; if (Math.Cos((a0 + a1) / 2) <= 0) continue; double x0 = 20 + Math.Sin(a0) * 14, x1 = 20 + Math.Sin(a1) * 14; if (x1 < x0) (x0, x1) = (x1, x0); double l = .5 - Math.Sin((a0 + a1) / 2) * .32; var m = k % 3 == 0 ? Sea : k % 3 == 1 ? Violet : Warm; c.Poly(new Pt[] { new(x0, 42), new(x1, 42), new(x1, 66), new(x0, 66) }, (x, y) => Pick(m, l + .08, x, y, .2)); c.Poly(new Pt[] { new(20, 24), new(x1, 42), new(x0, 42) }, (x, y) => Pick(m, l + .22, x, y, .2)); c.Poly(new Pt[] { new(20, 92), new(x1, 66), new(x0, 66) }, (x, y) => Pick(m, l - .08, x, y, .2)); foreach (double x in new[] { x0, x1 }) { c.Line(new(x, 42), new(x, 66), Ice); } } c.Outline(Navy[1]); if (i is > 9 and < 14) Glint(c, 15, 44, 7 - Math.Abs(i - 11), C("FFFFFF"), Ice); }));

    static Rgba Below(int x, int y) { if (y < 39) return Chrome((y - 33) / 3.0 - 1, x, y, .7); var (id, e) = Facet(x + 90, y + 50, 40, 12); return e < .9 ? Navy[5] : Pick(id % 3 == 0 ? Violet : Navy, .12 + Hash(id, 1, 4) * .2, x, y, .4); }
    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("06081E"); for (int k = 0; k * 84 < w; k++) for (int j = 0; j < 4; j++) { double x = k * 84 + j * 17 + Hash(k, j, 3) * 8, h = 12 + Hash(k, j, 4) * 26, ln = (j - 1.5) * 7; c.Poly(new Pt[] { new(x - 7, 416), new(x - 6 + ln, 416 - h), new(x + ln * 1.3, 406 - h), new(x + 6 + ln, 417 - h), new(x + 8, 416) }, q); } c.Rim(0, -1, Navy[5]); return c;
    }
}

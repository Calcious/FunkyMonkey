using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>The roof of his tower at night. Lamps shine up at pictures of him; the scaffolding that holds them is where one can stand. The billboard in the middle is a prop: it falls over the fighters and becomes the next place.</summary>
public static class MainRoof
{
    const double W = 30, Mid = 15;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Night = Ramp("060A18 0B1228 121C3A 1C2A50 2A3C68 3E5484 6078A4 96A8C4 E0D8C0");
    static readonly Rgba[] Far = Ramp("15203E 1E2C50 283A62 364A76 4A5E8A"), Middle = Ramp("0E1730 162240 1F2E52 2C3E66 3C507A"), Win = Ramp("6C6A70 A89068 E8C888 FFF0C0");
    static readonly Rgba Calm = C("2A3A5E");

    public static Location Build(string root)
    {
        var L = new Location(root, "main_roof", "Mainstream Tower, Roof", W); PixelCanvas sky = Sky(L), far = City(L, .8, 0), mid = City(L, .6, 1), boards = Boards(L), near = Near(L);
        L.Layer("sky", .94, -100, sky); L.Layer("city_far", .8, -90, far); L.Layer("city_mid", .6, -80, mid); L.Layer("boards", .15, -60, boards); L.Layer("near", 0, -40, near);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, .94), (far, .8), (mid, .6), (boards, .15), (near, 0)), Slabs, Below, C("E8E2D0"), Slate[5], .3, .9)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("search_a.png", Pop.Search(220, 300, 32, -14, 9, 26, C("DCE6F8"), 58)); L.Save("search_b.png", Pop.Search(220, 300, 32, 12, 11, 24, C("FFE9B0"), 52)); foreach (var (x, a, i) in new[] { (5.6, true, 0), (12.2, false, 1), (18.4, true, 2), (25.0, false, 3) }) L.Prop("search_" + i, a ? "search_a.png" : "search_b.png", At(x, .7), 2.6, -85, 32, 3 + i * .35, parallax: .7, flip: i > 1);
        L.Save("billboard.png", Big()); L.Prop("billboard", "billboard.png", Mid, 5.42, -55);
        L.Save("haze.png", Haze()); L.SideScrollLayer("haze", -75, L.Art("haze.png"), .16);
        L.Save("beacon.png", PixelCanvas.Strip(Frames(16, 24, 24, (c, i, t) => { double k = .3 + .7 * Math.Pow(.5 + .5 * Math.Cos(t * Tau), 2); c.Rect(10, 12, 4, 10, Slate[3]); Halo(c, 12, 10, 11, C("FFE9B0"), (int)(150 * k)); c.Rect(10, 8, 4, 4, Rgba.Lerp(Old[4], C("FFF6D6"), k)); }))); foreach (double x in new[] { 1.4, 28.6 }) L.Prop("beacon_" + (x < 9 ? "l" : "r"), "beacon.png", x, 7.02, -38, 16, 5);
        Walls(L, W, (a, x, y) => { int t = Wrap(y, 64), dg = t < 32 ? t : 63 - t; if (a < 6) return a == 0 ? Slate[7] : Pick(Slate, .62 - a * .07, x, y, .2); if (a is > 34 and < 41) return Pick(Slate, .5 - (a - 34) * .05, x, y, .2); if (a < 35 && Math.Abs(a - 6 - dg * .9) < 2.4) return Slate[Math.Abs(a - 6 - dg * .9) < .9 ? 5 : 3]; if (t < 4) return Slate[t == 0 ? 6 : 3]; return Pick(Slate, .14 + (a > 40 ? .04 : 0), x, y, .3); });
        Deck(L, "scaffold", 24, Ivory, Old[5], (e, x, y) => { if (y < 7) return e < 1 ? Slate[6] : Wrap(x, 32) is 0 or 1 ? Slate[1] : Pick(Ramp("3A3440 5C5058 8A7A74 B8A490"), .62 - (y - 2) * .08 + (Fbm(x / 14.0, y, 4, 2) - .5) * .5, x, y, .3); if (y == 7) return Ink; if (y < 11) return Metal((y - 7) / 1.8 - 1, x, y, Slate, .9); int k = Wrap(x, 24), d = k < 12 ? k : 23 - k; if (y > 20) return Metal((y - 20) / 1.8 - 1, x, y, Slate, .8); return Math.Abs(d - (y - 10)) < 1.4 ? Slate[5] : Rgba.Clear; });
        L.Platform("floor", 0, 0, W, null); L.Platform("scaffold_left", 3, 2.6, 5, "scaffold"); L.Platform("scaffold_right", 22, 2.6, 5, "scaffold"); L.Platform("scaffold_top", 12, 5.2, 6, "scaffold");
        L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); L.Light(Mid, 7.6, "#FFE9B0", 6, .5); L.Light(5.4, 6.4, "#FFE9B0", 5, .4); L.Light(24.6, 6.4, "#FFE9B0", 5, .4); L.Light(Mid, 1.5, "#7486A8", 8, .3); L.WriteJson(); return L;
    }
    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.94); double mx = Px(9.4, .94), my = Y(8.3); c.Shade(0, 0, c.Width - 1, 415, (x, y) => { double v = Math.Clamp((y - Y(10)) / (double)(Y(3) - Y(10)), 0, 1.2), r = Math.Sqrt((x - mx) * (x - mx) + (y - my) * (y - my)); if (r < 25) return Pick(Cold, .86 - Fbm(x / 9.0, y / 9.0, 3, 2) * .3, x, y, .4); double t = .10 + v * .38 + (Fbm(x / 90.0, y / 18.0, 8, 4) - .5) * .34 + Math.Max(0, 1 - r / 130) * .18; if (v < .6 && Hash(x, y, 4) > .9982) return Night[7]; return Pick(Night, t, x, y, .8); }); return c;
    }
    static PixelCanvas City(Location L, double p, int row)
    {
        var c = L.NewLayer(p); int x = -8, k = 0; while (x < c.Width) { int w = 24 + (int)(Hash(k, 1, row + 13) * 40); double hy = (row == 0 ? 3.4 : 1.9) + Math.Pow(Hash(k, 2, row + 13), 2) * (row == 0 ? 2.6 : 2.0); Neon.Tower(c, x, w, Y(hy), 415, row == 0 ? Far : Middle, k + row * 70 + 9, row == 0 ? .26 : .2, 4, 6, 2, 3, (int)(Hash(k, 3, row + 5) * 4), Win); if (Hash(k, 4, row) > .75) c.Rect(x + w / 2, Y(hy) - 14, 1, 14, Far[2]); x += w - 1 + (int)(Hash(k, 5, row) * 8); k++; }
        Neon.Calm(c, 3.4, .8, .5, Calm); return c;
    }
    static PixelCanvas Haze() { const int w = 1088; var c = new PixelCanvas(w, 416); c.Shade(0, Y(3.4), w - 1, Y(-.2), (x, y) => { double v = (y - Y(3.4)) / 115.0, n = Fbm(x * 16.0 / w, y / 26.0, 6, 3, 16); double k = Rust.Step((n - .42) * 2.6 * Math.Sin(Math.Clamp(v, 0, 1) * Math.PI), x, y, 5); return k > 0 ? C("6078A4").WithAlpha((byte)(110 * k)) : Rgba.Clear; }); return c; }

    /// <summary>A poster wall with lamps below. what: 0 his face, 1 pointing, 2 his record.</summary>
    static PixelCanvas Panel(int w, int h, int what)
    {
        var o = new PixelCanvas(w, h); var paper = what == 0 ? Toward(Cold, C("4C5C80"), .25) : what == 1 ? Gilt : Bottle; double cx = w * (what == 1 ? .62 : .5), cy = h * .52; o.Shade(0, 0, w - 1, h - 1, (x, y) => { double dx = x - cx, dy = y - cy, r = Math.Sqrt(dx * dx + dy * dy), ray = Frac(Math.Atan2(dy, dx) / Tau * 18); return what == 2 ? Pick(paper, .42 - r / w * .3 + ((int)r % 9 == 0 ? -.06 : 0), x, y, .4) : Pick(paper, (what == 0 ? .74 : .60) - (ray < .5 ? .10 : 0) - r / w * .22, x, y, .3); });
        if (what == 0) { Record(o, w * .5, h * .56, h * .46, Gilt, Skin, .5); Mantis(o, Pose.Fold, w * .47, h * 2.02, h * 1.86, Real); }
        if (what == 1) { Mantis(o, Pose.Point, w * .34, h * 1.42, h * 1.3, Real); Sign(o, "HITS", w * .76, h * .70, h * .15, Ink, Gilt[7], .4, .13); }
        if (what == 2) { Record(o, w * .33, h * .5, h * .38, Gilt, Skin, .56); Mantis(o, Pose.Fold, w * .74, h * 2.05, h * 1.9, Real, true); }
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int e = Math.Min(Math.Min(x, y), Math.Min(w - 1 - x, h - 1 - y)); if (e < 4) o.Px[y * w + x] = e == 3 ? Ink : e == 0 ? Slate[2] : y < 4 ? Slate[7] : Slate[4]; else { double lit = .64 + .28 * Math.Clamp((y - h * .1) / (h * .8), 0, 1); o.Px[y * w + x] = Rgba.Lerp(Night[2], o.Px[y * w + x], lit); if (Wrap(x, 64) == 0) o.Px[y * w + x] = Dim(o.Px[y * w + x], .88); } } return o;
    }
    static void Legs(PixelCanvas c, int x0, int x1, int top, int bottom)
    {
        foreach (int x in new[] { x0, (x0 + x1) / 2, x1 }) c.Shade(x - 3, top, x + 3, bottom, (a, b) => Metal((a - x) / 3.5, a, b, Slate, .75)); for (int y = top; y < bottom - 20; y += 44) { foreach (var (a, b) in new[] { (x0, (x0 + x1) / 2), ((x0 + x1) / 2, x1) }) { c.Limb(new(a, y), new(b, y + 44), 1.2, 1.2, Slate[3]); c.Limb(new(b, y), new(a, y + 44), 1.2, 1.2, Slate[2]); } c.Rect(x0, y, x1 - x0, 2, Slate[4]); }
    }
    static void Lamps(PixelCanvas c, int x0, int x1, int y, int n) { for (int k = 0; k < n; k++) { int x = x0 + (int)((k + .5) / n * (x1 - x0)); c.Limb(new(x, y + 12), new(x, y + 4), 1, 1, Slate[4]); c.Poly(new Pt[] { new(x - 5, y + 6), new(x - 8, y), new(x + 8, y), new(x + 5, y + 6) }, Slate[3]); c.Rect(x - 7, y - 1, 15, 2, C("FFF6D6")); } }
    /// <summary>The two side boards on their steel. The big one in the middle is a prop.</summary>
    static PixelCanvas Boards(Location L)
    {
        var c = L.NewLayer(.15); foreach (var (x, what) in new[] { (5.2, 1), (24.8, 2) }) { int cx = Px(x, .15), w = 224, h = 132, y = Y(8.6); Legs(c, cx - 88, cx + 88, y + h, Y(-.1)); c.Blit(Panel(w, h, what), cx - w / 2, y); c.Rect(cx - w / 2, y + h + 12, w, 3, Slate[4]); Lamps(c, cx - w / 2, cx + w / 2, y + h + 1, 4); }
        Neon.Calm(c, 3.6, 1.6, .6, Calm); return c;
    }
    /// <summary>The biggest picture of him: 256 x 126, pivot bottom center. The end of the act tips it forward.</summary>
    static PixelCanvas Big() { var c = new PixelCanvas(256, 126); c.Blit(Panel(256, 106, 0), 0, 0); c.Rect(0, 117, 256, 3, Slate[4]); Lamps(c, 0, 256, 107, 5); return c; }
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int fy = Y(0), w = c.Width;
        // steel that carries the middle board and the platforms
        foreach (double x in new[] { 11.6, 18.4 }) { c.Shade(X(x) - 5, Y(5.6), X(x) + 5, fy - 1, (a, b) => b > fy - 6 ? Slate[4] : Metal((a - X(x)) / 5.5, a, b, Slate, .72)); }
        foreach (double x in new[] { 11.6, 18.4 }) for (double y = 5.0; y > .8; y -= 1.4) { c.Rect(X(x) - 7, Y(y), 15, 3, Slate[4]); } c.Limb(new(X(11.6), Y(1.0)), new(X(18.4), Y(4.4)), 1.4, 1.4, Slate[3]); c.Limb(new(X(18.4), Y(1.0)), new(X(11.6), Y(4.4)), 1.4, 1.4, Slate[3]);
        foreach (var (a, b) in new[] { (3.0, 8.0), (22.0, 27.0) }) foreach (double x in new[] { a + .4, b - .4 }) c.Shade(X(x) - 3, Y(2.6) + 12, X(x) + 3, fy - 1, (i, y) => y > fy - 5 ? Slate[5] : Metal((i - X(x)) / 3.5, i, y, Slate, .85)); foreach (var (a, b) in new[] { (3.4, 7.6), (22.4, 26.6) }) c.Limb(new(X(a), Y(.3)), new(X(b), Y(1.9)), 1.2, 1.2, Slate[3]);
        // parapet, air ducts, a water tank on each side
        c.Shade(0, Y(.62), w - 1, fy - 1, (x, y) => { int j = y - Y(.62); return j < 2 ? Old[5] : j < 4 ? Slate[4] : Wrap(x, 72) < 2 ? Slate[1] : Pick(Slate, .30 - j * .004 + Vein(x, y, 6) * .5, x, y, .4); });
        foreach (double x in new[] { 9.6, 20.4 }) { int a = X(x); c.Shade(a - 22, Y(1.35), a + 22, fy - 1, (i, y) => { int j = y - Y(1.35); if (j < 2) return Slate[6]; return i == a - 22 || i == a + 22 ? Slate[1] : j is > 7 and < 32 && Math.Abs(i - a) < 17 ? j % 4 == 0 ? Slate[4] : Slate[1] : Pick(Slate, .38, i, y, .3); }); }
        foreach (double x in new[] { 1.4, 28.6 }) { int a = X(x); foreach (int g in new[] { -18, 18 }) c.Shade(a + g - 2, Y(4.9), a + g + 2, fy - 1, (i, y) => Slate[i < a + g ? 4 : 2]); c.Limb(new(a - 18, Y(4.6)), new(a + 18, Y(.8)), 1, 1, Slate[3]); c.Shade(a - 25, Y(6.9), a + 25, Y(4.8), (i, y) => { double u = (i + .5 - a) / 25; int j = y - Y(6.9); if (j < 12 && Math.Abs(u) > .1 + j / 13.0) return Rgba.Clear; return j is 12 or 38 or 62 ? Old[4] : Pick(Slate, .5 - u * .22 - (Wrap(i - a, 7) == 0 ? .14 : 0), i, y, .3); }); }
        Neon.Calm(c, 3.6, 1.8, .72, Calm); return c;
    }
    static Rgba Slabs(int x, int d) { double k = 1 + d * .014, u = (x - X(Mid)) / k / 80; int id = (int)Math.Floor(u); return Frac(u) * 80 < 1.2 || d == 14 ? Slate[1] : Pick(Slate, .40 + (Hash(id, d / 15, 4) - .5) * .08 - d * .003 + (Fbm(x / 13.0, d / 4.0, 6, 3) - .5) * .16, x, d, .5); }
    static Rgba Below(int x, int y)
    {   // the face of the tower: gold edge, then windows down into the dark
        if (y < 39) return Metal((y - 32) / 3.5 - 1, x, y, Old); if (y == 39) return Ink; int a = Wrap(x, 40), b = y - 42; if (a < 3 || b is < 0 or > 30) return Slate[a == 0 ? 3 : 1]; int id = x / 40; return Hash(id, 2, 9) > .55 ? Pick(Win, .5 - b * .008 - (a > 34 ? .2 : 0), x, y, .4) : Pick(Slate, .18 + (Wrap(x + y, 40) < 8 ? .1 : 0), x, y, .3);
    }
    static PixelCanvas Fore(Location L) { var c = L.NewLayer(-.25); int w = c.Width; var q = C("070B18"); for (int x = 0; x < w; x++) { c.Rect(x, Y(-1.42), 1, 4, q); c.Rect(x, Y(-1.86), 1, 2, q); } for (int x = 24; x < w; x += 96) { c.Rect(x - 2, Y(-1.42), 5, 60, q); c.Ellipse(new(x + .5, Y(-1.42) - 2), 5, 5, q); } c.Rim(0, -1, Old[4]); return c; }
}

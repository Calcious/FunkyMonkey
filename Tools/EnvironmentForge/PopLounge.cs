using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Pop;
namespace EnvironmentForge;

/// <summary>Prism Lounge: a pavilion cut like a gem that floats in the clouds at dusk. The walls are glass and change their color, the stairs are mirrors, and every picture on them is of her.</summary>
public static class PopLounge
{
    const double W = 26, Mid = 13, P = .18;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Far = Ramp("4A2888 7034A0 A848A8 E070A8 FF9C98 FFCCA0 FFF2D4"), Middle = Ramp("2C1E68 4A2C8C 7440A8 AC58B4 E486B4 FFBCB0 FFEAD4"), Close = Ramp("1A1A54 2A2874 40389C 6450B8 9470CC CCA0DC FFDCEC");

    public static Location Build(string root)
    {
        var L = new Location(root, "pop_lounge", "Prism Lounge", W); PixelCanvas sky = Sky(L), isles = Isles(L), wall = Wall(L), near = Near(L);
        L.Layer("sky", .92, -100, sky); var far = Emo.CloudTile(1088, 250, 78, Far, 5); var mid = Emo.CloudTile(1088, 190, 60, Middle, 9); var close = Emo.CloudTile(1088, 130, 74, Close, 14);
        Drift(L, "clouds_far", -90, far, .1, -1.4); L.Layer("isles", .8, -85, isles); Drift(L, "clouds_mid", -80, mid, .22, -1.6); Drift(L, "clouds_near", -75, close, .4, -1.2);
        L.Save("shimmer.png", Shimmer()); int n = 0; foreach (var (x, y) in new[] { (1.0, 6.9), (9.0, 6.9), (17.0, 6.9), (25.0, 6.9) }) L.Prop("shimmer_" + n, "shimmer.png", At(x, P), y, -71, 16, 1.5 + n * .17, "center", parallax: P, flip: n++ % 2 == 1);
        L.Layer("wall", P, -70, wall); L.Layer("near", 0, -40, near); var still = L.NewLayer(0); still.Blit(far, 0, Y(-1.4) - 250); still.Blit(mid, 0, Y(-1.6) - 190); still.Blit(close, 0, Y(-1.2) - 130);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, .92), (still, 0), (wall, P), (near, 0)), Seams(0, 2, W), 1.15, i => .26 + i % 2 * .05, Below)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("star_gate.png", Gate(false)); L.Save("star_gate_idle.png", Gate(true)); L.Prop("arena", "star_gate.png", 22.4, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "star_gate_idle.png");
        L.Save("mirror_star.png", MirrorStar()); L.Prop("mirror_star", "mirror_star.png", 13, 10.6, -18, 24, 8, "top-center"); L.Save("star_small.png", SmallStar()); foreach (var (x, y, i) in new[] { (4.4, 9.9, 0), (8.6, 10.4, 1), (19.5, 10.4, 2), (21.6, 10.2, 3) }) L.Prop("star_" + i, "star_small.png", x, y, -19, 24, 6 + i * .7, "top-center", flip: i % 2 == 1);
        L.Save("drink_a.png", Drink(0)); L.Save("drink_b.png", Drink(1)); L.Save("drink_c.png", Drink(2)); foreach (var (x, f, i) in new[] { (2.6, "drink_a.png", 0), (4.1, "drink_b.png", 1), (5.6, "drink_c.png", 2) }) L.Prop("drink_" + i, f, x, 1.42, -12, 16, 7 + i, flip: i == 1);
        L.Save("holo.png", Holo(76, 124, Diva.Pose.Bow, Diva.Pose.Spin, 24, 4, .8)); L.Prop("holo", "holo.png", 11.2, 6.3, -14, 24, 8); L.Save("glints.png", Glints(256, 200, 12, 24, 4, 4)); L.Prop("glints_a", "glints.png", 6, 5.4, -13, 24, 7, "center"); L.Prop("glints_b", "glints.png", 16.5, 6, -13, 24, 6, "center", flip: true);
        L.Save("petals.png", Petals(180, 300, 9, 4)); L.Prop("petals_a", "petals.png", 9, .2, -9, 32, 4.4); L.Prop("petals_b", "petals.png", 18.4, .2, -9, 32, 3.7, flip: true);
        Walls(L, W, 0, 3, Blue); var (a, b, d) = Deck(0); L.Slices("glass", a, b, d); (a, b, d) = Deck(4); L.Slices("step", a, b, d); L.Platform("floor", 0, 0, W, null); L.Platform("stair_1", 8.5, 1.3, 2, "step"); L.Platform("stair_2", 10.5, 2.6, 2, "step"); L.Platform("walk_mid", 12.5, 3.9, 5, "glass"); L.Platform("walk_left", 2, 3.6, 5, "glass"); L.Platform("walk_high", 7.5, 6.3, 5, "glass"); L.Platform("walk_right", 16, 6.3, 4, "glass");
        L.Doc.spawns = new() { ["player"] = new(1.8, 0), ["gate"] = new(22.4, 0), ["gateTrigger"] = new(20.8, 0), ["exit"] = new(.6, 0) };
        L.Light(4, 2, "#00BFFF", 5, .5); L.Light(13, 8.6, "#FFB6E8", 6, .5); L.Light(13, 4.8, "#FF9C98", 8, .35); L.Light(18.8, 2, "#FFD700", 4, .4); L.Light(22.4, 4, "#A020F0", 5, .5); L.Light(5, 5.6, "#A78BFF", 5, .4); L.WriteJson(); return L;
    }
    internal static void Drift(Location L, string id, int order, PixelCanvas tile, double speed, double y) { L.SideScrollLayer(id, order, tile, speed); int i = L.Doc.layers.FindIndex(l => l.id == id); L.Doc.layers[i] = L.Doc.layers[i] with { y = y }; }

    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.92); var m = Ramp("141252 221A70 3A248C 6030A0 9040A8 CC58A8 FF8098 FFB490 FFDCA8 FFF4D4"); double cx = Px(Mid, .92); c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double v = (y - Y(9.6)) / (double)(Y(2.8) - Y(9.6)), dx = (x - cx) / 420.0; double t = Math.Clamp(v, 0, 1) * .86 - dx * dx * .16 * v + (Fbm(x / 120.0, y / 14.0, 6, 3) - .5) * .16; var q = Pick(m, t, x, y, .8); if (v < .42 && Hash(x, y, 9) > .9972) return Rgba.Lerp(q, Ice, .8 - v); return q;
        });
        Glint(c, Px(7.4, .92), Y(8.1), 7, C("FFFFFF"), Blush); Glint(c, Px(19.2, .92), Y(8.8), 4, C("FFFFFF"), Ice);
        // long thin veils of cloud, like ribbons
        for (int k = 0; k < 7; k++) { double y0 = Y(8.6 - k * .85), a = Hash(k, 1, 4) * 6; for (int x = 0; x < c.Width; x++) { double y = y0 + Math.Sin(x / 130.0 + a) * 11 + Math.Sin(x / 43.0 + a * 2) * 3, h = 3.6 * Math.Max(0, Math.Sin(x / 210.0 + a * 3) + .25); for (int j = 0; j < h; j++) Mix(c, x, (int)y + j, Pick(Far, .5 + k * .07 - j * .04, x, j, .5), .6); } } return c;
    }

    /// <summary>Other gems, far away on their own clouds, each with her star over the door.</summary>
    static PixelCanvas Isles(Location L)
    {
        var c = L.NewLayer(.8); foreach (var (x, y, s, i) in new[] { (5.6, 4.7, 40.0, 0), (20.6, 5.2, 52.0, 1), (17.0, 3.9, 22.0, 2) })
        {
            double cx = Px(x, .8), cy = Y(y); c.Poly(new Pt[] { new(cx - s, cy), new(cx - s * .62, cy - s * .7), new(cx, cy - s * 1.15), new(cx + s * .62, cy - s * .7), new(cx + s, cy), new(cx, cy + s * .5) }, (a, b) => { var (id, e) = Facet(a, b, s * .38, 4 + i); return e < .7 ? Far[5] : Pick(id % 3 == 0 ? Middle : Far, .3 + Hash(id, 1, 3) * .4 + (a > cx ? .16 : 0), a, b, .3); });
            for (int k = 0; k < 5; k++) { double u = (k + .5) / 5; c.Rect((int)(cx - s * .8 + u * s * 1.6), (int)cy - 4, 2, 4, C("FFF4C0")); } if (s > 30) { Gem(c, cx, cy - s * 1.15 - 9, 10, 0, Gilt, .7); } var puff = Emo.CloudTile((int)(s * 3), (int)(s * 1.1), s * .5, Far, 7 + i); c.Shade((int)(cx - s * 1.5), (int)cy, (int)(cx + s * 1.5), (int)(cy + s * 1.1), (a, b) => { double u = (a - cx) / (s * 1.4), v = (b - cy) / (s * .9); return u * u + v * v > 1 - Noise(a / 6.0, b / 5.0, 4) * .3 ? Rgba.Clear : puff.Get((int)(a - cx + s * 1.5), b - (int)cy); });
        }
        return c;
    }

    // ribs of the pavilion: distance from the middle at the apex, the upper ring, the lower ring
    static readonly double[] Upper = { 0, 3.0, 6.4, 10.0, 14.0 }, Lower = { 0, 3.6, 7.4, 11.2, 15.4 };
    const double Apex = 11.2, RingA = 7.4, RingB = 3.7;
    static double Rib(int i, double y) => i == 4 ? Rib(3, y) + 14 : y > RingA ? Upper[i] * Math.Clamp((Apex - y) / (Apex - RingA), 0, 1) : y > RingB ? Upper[i] + (Lower[i] - Upper[i]) * (RingA - y) / (RingA - RingB) : Lower[i];
    /// <summary>Glass from floor to roof between ribs of chrome. The panes are open to the sky; low ones are dark, so the lane stays calm.</summary>
    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(P); double cx = Px(Mid, P); var tint = new[] { Blue, Purple, Rose, Gold, Aqua, C("5060FF") }; c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double wy = Location.Top - y / 32.0, u = Math.Abs(x + .5 - cx) / 32, side = x < cx ? -1 : 1; int i = 0; while (i < 3 && u > Rib(i + 1, wy)) i++; double a = Rib(i, wy), b = Rib(i + 1, wy), d = Math.Min(u - a, b - u) * 32; bool mid = i == 0 && u - a < b - u; if (mid && wy < RingA + 9) d = (b - u) * 32;
            int row = wy > RingA ? 0 : wy > RingB ? 1 : 2; double ring = Math.Min(Math.Abs(wy - RingA), Math.Abs(wy - RingB)) * 32; if (ring < 3.4) return Chrome((wy > RingA - .2 ? wy - RingA : wy - RingB) * -32 / 3.4, x, y, .95); if (d < 3) return Chrome((u - a < b - u ? -(u - a) : b - u) * 32 / 3 * side, x, y, .9); if (ring < 4.6 || d < 4.2) return Navy[1];
            // each pane is cut once across
            double f = (u - a) / (b - a), g = row == 0 ? (wy - RingA) / (Apex - RingA) : row == 1 ? (wy - RingB) / (RingA - RingB) : wy / RingB; bool cut = (i + row) % 2 == 0 ? f > g : f > 1 - g; double line = Math.Abs((i + row) % 2 == 0 ? f - g : f - 1 + g) * (b - a) * 22; int id = i * 2 + row * 3 + (cut ? 1 : 0) + (side > 0 ? 7 : 0);
            if (row == 2) { bool st = Wrap(x + y, 120) is < 16 or (> 22 and < 26); return line < 1 ? Navy[5].WithAlpha(235) : Pick(cut ? Navy : LowGlass, (st ? .4 : .31) + g * .06, x, y, .5).WithAlpha(242); }
            if (line < 1.1) return Ice.WithAlpha(210); bool streak = Wrap(x + y * 2, 150) is < 20 or (> 28 and < 33); return Rgba.Lerp(tint[id % 6], Navy[3], .35).WithAlpha((byte)(streak ? 104 : 74));
        });
        foreach (int g in new[] { -1, 1 }) for (int i = 1; i < 4; i++) foreach (double r in new[] { RingA, RingB }) if (i > 0) { double x = cx + g * Rib(i, r) * 32; Gem(c, x, Y(r), r > 5 ? 12 : 10, 0, i % 2 == 0 ? Gilt : Steel, .64); }
        return c;
    }
    static readonly Rgba[] LowGlass = Navy.Select((q, i) => Rgba.Lerp(q, Violet[i], .45)).ToArray();
    /// <summary>The light in the panes wanders through her colors, facet by facet, slowly. 256 x 232, 16 frames.</summary>
    static PixelCanvas Shimmer() { const int w = 256, h = 232; var map = new (int id, double e)[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) map[y * w + x] = Facet(x + 300, y + 300, 46, 8); return PixelCanvas.Strip(Frames(16, w, h, (c, _, t) => c.Shade(0, 0, w - 1, h - 1, (x, y) => { var (id, e) = map[y * w + x]; double a = .5 - .5 * Math.Cos((t + Hash(id, 1, 3)) * Tau), rim = Math.Min(Math.Min(x, w - 1 - x), Math.Min(y, h - 1 - y)) / 30.0; double k = Rust.Step(a * Math.Min(1, rim), x, y, 6); return k <= 0 ? Rgba.Clear : Band(Hash(id, 2, 3)).WithAlpha((byte)(78 * k)); }))); }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int fy = Y(0);
        // the bar: floating shelves full of light, a counter of cut glass
        foreach (var (y, x0, x1) in new[] { (2.35, 1.5, 6.5), (3.02, 2.1, 5.9) }) { int a = X(x0), b = X(x1); int x = a + 6; int k = 0; while (x < b - 10) { double h = Hash(k, (int)(y * 10), 6); int bw = 5 + (int)(h * 4), bh = 9 + (int)(Hash(k, 2, (int)(y * 9)) * 8); var q = Band(Hash(k, 3, (int)(y * 7))); if (h < .3) Gem(c, x + 5, Y(y) - 7, 7, 0, Steel, .6); else { c.Rect(x, Y(y) - bh, bw, bh, Dim(q, .55, Navy[2])); c.Rect(x + 1, Y(y) - bh + 1, 1, bh - 2, Dim(q, .95, Navy[2])); c.Rect(x + bw / 2 - 1, Y(y) - bh - 4, 3, 4, Dim(q, .4, Navy[2])); c.Rect(x + bw / 2 - 1, Y(y) - bh - 5, 3, 1, Steel[5]); } x += bw + 6; k++; } c.Rect(a, Y(y), b - a, 2, Ice); c.Rect(a, Y(y) + 2, b - a, 2, Blue); c.Rect(a, Y(y) + 4, b - a, 1, Navy[1]); }
        c.Shade(X(1.0), Y(1.42), X(6.9), fy - 1, (x, y) => { int j = y - Y(1.42), a = x - X(1.0), w = X(6.9) - X(1.0); if (j < 6) return Chrome(j / 3.0 - 1, x, y); int cut = Math.Max(0, 14 - j / 2); if (a < cut || a > w - cut) return Rgba.Clear; if (j < 9) return j == 7 ? Aqua : Dim(Blue, .7); var (id, e) = Facet(x, y, 26, 12); return e < .8 ? Navy[5] : Pick(id % 3 == 0 ? Violet : Navy, .24 + Hash(id, 1, 4) * .24, x, y, .3); }); Gem(c, X(3.95), Y(.7), 15, 0, Steel, .5);
        foreach (double x in new[] { 1.9, 3.3, 4.7, 6.1 }) { c.Rect(X(x) - 1, Y(.72), 3, 20, Steel[4]); c.Rect(X(x) - 9, Y(.78), 19, 4, Violet[4]); c.Rect(X(x) - 9, Y(.78), 19, 1, Violet[6]); c.Rect(X(x) - 7, fy - 3, 15, 3, Steel[3]); }
        // herself in chrome, larger than life
        int px = X(14.9); c.Shade(px - 34, Y(.62), px + 34, fy - 1, (x, y) => { int j = y - Y(.62), cut = j < 4 ? 0 : j < 14 ? 5 : 1; return Math.Abs(x - px) > 34 - cut ? Rgba.Clear : j < 3 ? Steel[6] : Chrome((x - px) / 34.0, x, y, .62); }); Diva.Put(c, Diva.Pose.Kick, px + 2, Y(.6), 92, Diva.Mono(Steel, .02, .86));
        Wardrobe(c, X(17.1), Y(3.35), 104, fy - Y(3.35));
        // posters on wires
        foreach (var (x, y, w, h, k) in new[] { (3.0, 6.5, 54, 74, 0), (5.3, 6.15, 44, 62, 1), (15.4, 5.95, 46, 62, 3), (17.1, 9.2, 58, 78, 4), (7.7, 5.35, 38, 50, 2) }) { foreach (int e in new[] { 5, w - 6 }) c.Rect(X(x) + e, 0, 1, Y(y), Steel[4]); Poster(c, X(x), Y(y), w, h, k, .8); }
        foreach (double x in new[] { 9.5, 11.5 }) { double y = x < 10 ? .7 : 2.0; c.Shade(X(x) - 3, Y(y), X(x) + 3, fy - 1, (a, b) => Chrome((a - X(x)) / 3.0, a, b, .8)); c.Rect(X(x) - 12, fy - 3, 25, 3, Steel[4]); }
        // wires of the walkways
        foreach (var (a, b, y) in new[] { (12.5, 17.5, 3.9), (2.0, 7.0, 3.6), (7.5, 12.5, 6.3), (16.0, 20.0, 6.3) }) foreach (double x in new[] { a + .3, b - .3 }) { c.Rect(X(x), 0, 1, Y(y), Steel[5]); c.Rect(X(x) + 1, 0, 1, Y(y), Navy[2]); }
        global::EnvironmentForge.Neon.Calm(c, 3.5, 1.4, .56, Lane); return c;
    }

    /// <summary>A wardrobe with two mirrors facing each other: the same coats again and again, until they are too small to see.</summary>
    static void Wardrobe(PixelCanvas c, int x0, int y0, int w, int h)
    {
        var o = new PixelCanvas(w, h); double cx = w / 2.0, cy = h * .44; o.Shade(0, 0, w - 1, h - 1, (x, y) => { double n = Math.Max(Math.Abs(x - cx) / cx, Math.Abs(y - cy) / (y < cy ? cy : h - cy)); int lv = n < .06 ? 9 : (int)(Math.Log(n) / Math.Log(.74)); return Pick(y > cy && (y - cy) / (h - cy) >= n - .001 ? Violet : Navy, .2 + lv * .035 + (Frac(Math.Log(Math.Max(.01, n)) / Math.Log(.74)) < .08 ? .2 : 0), x, y, .4); });
        o.Ellipse(new(cx, cy), 6, 6, C("FFFBE8")); Glow(o, cx, cy, 34, 34, Gold, .7); var cloth = new[] { White, Warm, Gilt, Sea, Violet, Warm }; for (int i = 8; i >= 0; i--) { double s = Math.Pow(.74, i); foreach (int g in new[] { -1, 1 }) { double x = cx + g * 38 * s, y = cy - 34 * s, len = (62 - Hash(i, g + 2, 3) * 16) * s, hw = 11 * s; var m = cloth[(i + (g > 0 ? 3 : 0)) % 6]; double keep = .95 - i * .075; o.Rect((int)x, (int)(y - 6 * s), Math.Max(1, (int)(2 * s)), (int)(7 * s) + 1, Steel[5]); o.Shade((int)(x - hw * 1.8), (int)y, (int)(x + hw * 1.8), (int)(y + len), (a, b) => { double v = (b - y) / len, wd = hw * (v < .16 ? 1.25 : .8 + v * .6), u = (a + .5 - x) / wd; if (Math.Abs(u) > 1) return Rgba.Clear; bool trim = Math.Abs(u) < .12 && v > .1 || v > .94; double fold = Math.Sin(u * 7 + i) * .12; return Rgba.Lerp(Navy[2], trim ? Gold : Pick(m, .62 - u * g * .14 + fold - v * .14 + (v < .16 ? .2 : 0), a, b, .3), keep); }); } }
        for (int g = -1; g <= 1; g += 2) o.Line(new(cx + g * 44, cy - 42), new(cx, cy), Steel[5]); for (int i = 0; i < 5; i++) { for (int x = i; x < w - i; x++) { o.Set(x, i, Chrome(i / 2.5 - 1, x, i)); } for (int y = i; y < h; y++) { o.Set(i, y, Chrome(i / 2.5 - 1, i, y)); o.Set(w - 1 - i, y, Chrome(1 - i / 2.5, i, y)); } } for (int k = 0; k < 12; k++) Bulb(o, 6 + k * (w - 12) / 11.0, 9, 1, C("FFE9A8")); c.Blit(o, x0, y0); Gem(c, x0 + cx, y0 + 1, 13, 0, Gilt, .66);
    }
    static readonly Rgba[] White = Ramp("5C5488 9A92C0 D8D0EC FFFFFF");

    /// <summary>A star tall as three monkeys, five leaves of chrome and glass that slide out one after another. 256 x 240, 12 frames.</summary>
    static PixelCanvas Gate(bool idle) => PixelCanvas.Strip(Frames(12, 256, 240, (c, f, t) =>
    {
        const double cx = 128, cy = 137, R = 124, In = .87, rf = .56; double all = idle ? 1 : f / 11.0; var slide = Enumerable.Range(0, 5).Select(k => Soft(0, 1, all * 2.1 - k * .27) * R * .92).ToArray(); var dir = Enumerable.Range(0, 5).Select(k => new Pt(0, -1).Rotate(k * 72)).ToArray(); c.Shade(0, 0, 255, 239, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, n = Star(dx, dy, rf) / R; if (n > 1) return Rgba.Clear; if (n > In) { double v = (n - In) / (1 - In) * 2 - 1; int ray = Ray(dx, dy); return n > .985 || n < In + .012 ? Ink : Chrome(v * (ray % 2 == 0 ? 1 : -1), x, y, ray is 9 or 0 or 7 or 8 ? 1 : .84); }
            for (int k = 0; k < 5; k++)
            {   // a leaf is the kite between two inner corners, moved towards its tip
                double qx = dx - dir[k].X * slide[k], qy = dy - dir[k].Y * slide[k]; int r = Ray(qx, qy); if ((r + 1) / 2 % 5 != k) continue; double e = Star(qx, qy, rf) / R, along = qx * dir[k].X + qy * dir[k].Y, across = Math.Abs(qx * -dir[k].Y + qy * dir[k].X); if (slide[k] < 1 && e > In) continue; bool left = r == Wrap(2 * k - 1, 10); double limit = along * Math.Tan(Math.PI / 5) - across; if (limit < 1.2) return Ink; if (limit < 3.4 || across < 1) return Steel[left ? 5 : 7]; bool glass = along > 22 && along < 84 && limit > 9; if (glass) { bool streak = Wrap((int)(along + across * 2), 40) < 9; return streak ? Sea[6] : Pick(left ? Violet : Navy, .52 + along / 400, x, y, .3); } return Pick(Steel, (left ? .42 : .66) + (along < 14 ? .12 : 0) - (y - cy) / 700, x, y, .3);
            }
            // behind: the studio, dark, with its lights already on
            double open = all; var q = Pick(Navy, .2 + Math.Max(0, .3 - Math.Sqrt(dx * dx + (dy - 10) * (dy - 10)) / 260), x, y, .6); foreach (var (a, col) in new[] { (-26.0, Blue), (0, Gold), (26, Purple) }) { double u = Math.Abs(dx - a * .4 - (dy + 90) * Math.Tan(a * Math.PI / 180) * .7) / (8 + (dy + 90) * .12); if (dy > -90 && u < 1) q = Rgba.Lerp(q, col, Rust.Step((1 - u) * .5 * open, x, y, 5)); } if (dy > 46) q = Rgba.Lerp(q, Violet[5], .3); return q;
        });
        // mirrored steps between the two feet
        c.Shade(70, 203, 186, 239, (x, y) => { int st = (y - 203) / 12, j = (y - 203) % 12; if (Math.Abs(x + .5 - cx) > 26 + st * 9 || Star(x + .5 - cx, y + .5 - cy, rf) / R < 1 && y < 206) return Rgba.Clear; return j < 2 ? Ice : j == 2 ? Ink : Pick(Steel, .5 - j * .02 + (Wrap(x + y, 30) < 7 ? .2 : 0), x, y, .3); });
        int i0 = 0; foreach (var (p, i) in Along(cx, cy, R * .935, 0, 4, rf)) { double on = idle ? .45 + .55 * Math.Pow(.5 + .5 * Math.Cos((t - i / 8.0) * Tau), 2) : Math.Clamp(all * 3 - i / 40.0 * 1.6, .3, 1); Bulb(c, p.X, p.Y, on, Gold, 2); i0++; }
        if (!idle && f < 4) Diva.Line(c, Diva.Pose.Bird, cx, cy + 44, 84, Rgba.Lerp(Blush, Violet[3], f / 4.0), Pink, 1.4, 5, 130 - f * 30, parts: false);
    }));

    /// <summary>The big mirror star over the bar, turning on its wire. 132 x 150, 24 frames.</summary>
    static PixelCanvas MirrorStar() => PixelCanvas.Strip(Frames(24, 132, 150, (c, i, t) => { double s = Math.Cos(t * Tau); c.Rect(65, 0, 2, 30, Steel[5]); foreach (int g in new[] { 1, 0 }) Gem(c, 66 + g * 5 * Math.Sin(t * Tau), 88, 60, 0, g == 1 ? Violet : Steel, g == 1 ? .4 : .62 + .1 * s, .46, Math.Abs(s) < .1 ? .1 * Math.Sign(s + .001) : s, .06); if (Math.Abs(s) > .92) Glint(c, 48, 62, 9, C("FFFFFF"), Ice); if (Math.Abs(s) < .3) Glint(c, 66, 50, 6, C("FFFFFF"), Gold); }));
    static PixelCanvas SmallStar() => PixelCanvas.Strip(Frames(24, 44, 78, (c, i, t) => { double s = Math.Sin(t * Tau); c.Rect(21, 0, 1, 48, Steel[4]); Gem(c, 22, 58, 17, 0, Gilt, .6 + .1 * s, .46, Math.Abs(s) < .12 ? .12 : s, .1); if (Math.Abs(s) > .9) Glint(c, 17, 51, 4, C("FFFFFF"), Ice); }));
    /// <summary>A drink made of light: outline of a glass, and what is in it turns. 48 x 58, 16 frames.</summary>
    static PixelCanvas Drink(int kind) => PixelCanvas.Strip(Frames(16, 48, 58, (c, i, t) =>
    {
        var q = kind == 0 ? Aqua : kind == 1 ? Gold : Rose; double Hw(double y) => kind == 0 ? (y < 34 ? 13 * (34 - y) / 20.0 : y > 50 ? 9 : 1) : kind == 1 ? (y < 44 ? 6 + (44 - y) * .1 : y > 50 ? 8 : 1) : (y < 38 ? 10 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((y - 24) / 15.0, 2))) : y > 50 ? 8 : 1); c.Shade(4, 14, 44, 53, (x, y) => { if ((y + i / 2) % 5 == 4) return Rgba.Clear; double w = Hw(y), u = Math.Abs(x + .5 - 24); if (u > w) return Rgba.Clear; bool body = y < (kind == 1 ? 44 : 34); double lvl = 22 + Math.Sin(x * .4 + t * Tau) * 1.2; return u > w - 1.3 || !body ? C("FFFFFF").WithAlpha(210) : y > lvl ? Rgba.Lerp(q, C("FFFFFF"), y < lvl + 1.4 ? .7 : 0).WithAlpha(170) : q.WithAlpha(50); });
        Gem(c, 24, 9, 7, 0, kind == 1 ? Steel : Gilt, .7, .46, Math.Cos(t * Tau) is var s && Math.Abs(s) < .15 ? .15 : Math.Cos(t * Tau)); for (int k = 0; k < 4; k++) { double a = Frac(t + k / 4.0); c.Rect((int)(24 + Math.Sin(k * 2 + a * 5) * 5), (int)(33 - a * 14), 1, 1, C("FFFFFF")); } c.Ellipse(new(24, 55), 13, 2.4, q.WithAlpha(150)); c.Ellipse(new(24, 55), 8, 1.3, C("FFFFFF").WithAlpha(180));
    }));
    /// <summary>Pink petals that rock down. 32 frames.</summary>
    internal static PixelCanvas Petals(int w, int h, int n, int seed) => PixelCanvas.Strip(Frames(32, w, h, (c, _, t) => { for (int k = 0; k < n; k++) { double a = Frac(t + Hash(k, 1, seed)), s = Math.Sin((a * 2 + Hash(k, 2, seed)) * Tau), x = 16 + Hash(k, 3, seed) * (w - 32) + s * 10, y = 4 + a * (h - 10); byte al = (byte)(210 * Math.Min(1, Math.Sin(a * Math.PI) * 4)); Pt o = new(x, y), d = new Pt(4.2, 0).Rotate(s * 50 + k * 40), e = new(-d.Y * .42 * (1.2 - Math.Abs(s) * .6), d.X * .42 * (1.2 - Math.Abs(s) * .6)); c.Poly(new[] { o - d, o + e, o + d, o - e }, (k % 3 == 0 ? Blush : k % 3 == 1 ? Rose : Violet[6]).WithAlpha(al)); } }));

    static Rgba Below(int x, int y)
    {   // a glass floor: girders, and the clouds under them
        if (y < 40) return Chrome((y - 33) / 3.5 - 1, x, y, .62); int k = Wrap(x + 32, 128); if (k < 7) return Chrome(k / 3.5 - 1, x, y, .6); if (Math.Abs(k - 7 - (y - 40) * 1.5) < 2 || Math.Abs(127 - k - (y - 40) * 1.5) < 2) return Steel[2]; double n = Fbm(x / 34.0, y / 13.0, 5, 3); return Pick(Close, .16 + (y - 40) / 130.0 + (n - .5) * .7, x, y, .7);
    }
    static PixelCanvas Fore(Location L)
    {   // star posts with a soft rope between them
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("060720"); const int step = 176; for (int k = 0; k * step < w + step; k++) { int x = k * step + 40; for (int i = 0; i < step; i++) { double u = i / (double)step; int y = (int)(Y(-1.42) + 26 * 4 * u * (1 - u)); c.Rect(x + i, y, 1, 5, q); } c.Rect(x - 2, Y(-1.4), 5, 60, q); Gem(c, x + .5, Y(-1.18), 11, 0, new[] { q, q }, 0); } c.Rim(0, -1, Violet[4]); return c;
    }
}

using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Pop;
namespace EnvironmentForge;

/// <summary>The stage above the clouds, a statue of her higher than a house behind it. For the encore every lamp goes on, balloons and airships full of people come, and the paper rains upwards.</summary>
public static class PopSky
{
    const double W = 30, Mid = 15, S = .92, C1 = .62, T = .34;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Night = Ramp("080A28 12164A 222A72 3A48A0 6478CC A4B8F0 DCE8FF"), Glory = Ramp("120A34 281456 4C2280 8438A0 D060B0 FFA8B8 FFECC8");
    static readonly Rgba[] Paper = { Gold, Rose, Blush, Aqua, C("FFFFFF"), C("B070FF") };

    public static Location Build(string root) => Make(root, "pop_sky", "Stage Above the Clouds", false);
    public static Location Encore(string root) => Make(root, "pop_encore", "Encore", true);

    static Location Make(string root, string id, string name, bool hot)
    {
        var L = new Location(root, id, name, W) { MaxRise = 5.2 }; PixelCanvas sky = Sky(L, hot), statue = Statue(L, hot), towers = Towers(L, hot), near = Near(L, hot); var m = hot ? Glory : Night;
        L.Layer("sky", S, -100, sky); L.Save("burst_a.png", Firework(176, 20, 1, hot ? Gold : Aqua, hot ? Rose : Purple, 3)); L.Save("burst_b.png", Firework(144, 20, 0, hot ? Rose : Blue, hot ? Gold : Rose, 7)); int k = 0; foreach (var (x, y, a, fps) in hot ? new[] { (2.0, 6.6, true, 9.0), (6.8, 8.4, false, 7.5), (10.6, 7.4, true, 6.2), (19.6, 8.2, false, 8.3), (23.2, 6.8, true, 6.8), (27.6, 8.2, false, 7.9), (15.0, 9.2, false, 5.6) } : new[] { (3.4, 7.8, true, 5.2), (25.4, 8.2, false, 4.6), (21.0, 7.0, true, 3.9) }) { L.Prop("burst_" + k, a ? "burst_a.png" : "burst_b.png", At(x, .8), y, -96, 20, fps, "center", parallax: .8, flip: k % 2 == 1); k++; }
        var low = Emo.CloudTile(1152, 190, 82, m, 21); var mid = Emo.CloudTile(1152, 160, 58, m, 25); Sink(low, 4.74, hot); Sink(mid, 3.1, hot); PopLounge.Drift(L, "clouds_far", -90, low, .16, -1.2); if (hot) Flyers(L);
        L.Layer("statue", C1, -80, statue); if (hot) { L.Save("crown.png", Crown()); L.Prop("crown", "crown.png", At(Mid, C1), 6.0, -81, 20, 6, "center", parallax: C1); }
        PopLounge.Drift(L, "clouds_mid", -75, mid, .34, -1.9); L.Save("search_a.png", Search(220, 256, 32, 14, 9, 22, hot ? Gold : C("A8C8FF"), hot ? 100 : 84)); L.Save("search_b.png", Search(220, 256, 32, -8, 12, 20, hot ? Rose : C("B090FF"), hot ? 92 : 74)); foreach (var (x, y, a, i) in new[] { (2.3, 6.35, true, 0), (27.7, 6.35, true, 1), (7.4, 4.75, false, 2), (22.6, 4.75, false, 3) }) L.Prop("search_" + i, a ? "search_a.png" : "search_b.png", At(x, T), y, -66, 32, 4 + i * .5, parallax: T, flip: i % 2 == 1);
        L.Layer("towers", T, -60, towers); L.Layer("near", 0, -40, near); var still = L.NewLayer(0); still.Blit(low, 0, Y(-1.2) - 190); still.Blit(mid, 0, Y(-1.9) - 160); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, S), (still, 0), (statue, C1), (towers, T), (near, 0)), Seams(0, 2.5, W), hot ? 1.2 : 1.3, i => .19 + i % 2 * .06, (x, y) => Below(x, y, hot), marks: Marks)); L.Layer("foreground", -.25, 50, Fore(L, hot));
        L.Save("glints.png", Glints(288, 200, hot ? 18 : 10, 24, 5, hot ? 6 : 4)); foreach (var (x, i) in new[] { (5.0, 0), (15.0, 1), (25.0, 2) }) L.Prop("glints_" + i, "glints.png", x, 6.6, -26, 24, 5 + i * .7, "center", flip: i == 1);
        if (hot) { L.Save("rising_a.png", Rising(224, 330, 26, 3)); L.Save("rising_b.png", Rising(224, 330, 22, 8)); for (int i = 0; i < 5; i++) L.Prop("rising_" + i, i % 2 == 0 ? "rising_a.png" : "rising_b.png", 3 + i * 6, .1, -25, 32, 9 + i * .6, flip: i > 2); L.Save("jet.png", Jet()); foreach (var (x, i) in new[] { (1.2, 0), (28.8, 1) }) L.Prop("jet_" + i, "jet.png", x, .1, -24, 16, 12 + i, flip: i == 1); }
        else { L.Save("petals.png", PopLounge.Petals(200, 330, 8, 9)); for (int i = 0; i < 3; i++) L.Prop("petals_" + i, "petals.png", 5 + i * 10, .1, -25, 32, 3.6 + i * .4, flip: i == 1); }
        Walls(L, W, 2, 6, hot ? Gold : C("8CB4FF")); var (a1, b1, c1) = Deck(3, hot); L.Slices("glass", a1, b1, c1); L.Platform("floor", 0, 0, W, null); L.Platform("glass_middle", 12, 5.2, 6, "glass"); L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid);
        L.Light(Mid, 6.4, hot ? "#FFD700" : "#A8C8FF", 8, hot ? .55 : .4); L.Light(3, 5, hot ? "#FF69BA" : "#8090FF", 6, .4); L.Light(27, 5, hot ? "#FF69BA" : "#8090FF", 6, .4); L.Light(Mid, 1.4, "#6080FF", 8, .3); L.WriteJson(); return L;
    }

    /// <summary>Clouds lose their light on the way down, so that nothing bright lies behind the fighters. top: world height of the upper edge.</summary>
    static void Sink(PixelCanvas c, double top, bool hot) { var to = hot ? C("241C62") : Lane; for (int y = 0; y < c.Height; y++) { double wy = top - y / 32.0, k = Soft(4.4, 2.7, wy) * (hot ? .84 : .78); for (int x = 0; x < c.Width; x++) { var q = c.Get(x, y); if (q.A > 0) c.Set(x, y, Rgba.Lerp(q, to.WithAlpha(q.A), Rust.Step(k, x, y, 24))); } } }
    static PixelCanvas Sky(Location L, bool hot)
    {
        var c = L.NewLayer(S); int w = c.Width; double cx = Px(Mid, S); var m = hot ? Ramp("0C0830 1A0E4C 341468 60208C 9C3098 D85098 FF8C90 FFCC90") : Ramp("04051C 080A30 0E1248 182064 283088 4450B0 7080D8"); c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double v = (y - Y(10.4)) / (double)(Y(1.5) - Y(10.4)), dx = (x - cx) / 380; if (Hash(x, y, 11) > .9955 - (hot ? -.002 : 0) && v < .8) return Hash(x, y, 12) > .8 ? C("FFFFFF") : Night[5]; double n = Fbm(x / 70.0, y / 40.0, 4, 6) - .5; return Pick(m, v * (hot ? .74 : .6) + n * .18 - dx * dx * .08, x, y, .8);
        });
        // ribbons of light across the sky
        for (int k = 0; k < 3; k++) for (int x = 0; x < w; x++) { double y = Y(8.9 - k * 1.15) + Math.Sin(x / 92.0 + k * 1.9) * 30 + Math.Sin(x / 37.0 + k) * 6, tw = Math.Cos(x / 92.0 + k * 1.9), h = 4 + 20 * Math.Abs(tw); var q = hot ? new[] { Gold, Rose, Blush }[k] : new[] { Blue, Purple, Aqua }[k]; for (int j = 0; j < h; j++) Mix(c, x, (int)(y + j), q, Rust.Step((.42 - j / h * .34) * (hot ? 1 : .8), x, j, 6)); Mix(c, x, (int)y, C("FFFFFF"), .4); }
        // the city, very far down: streets like strings of beads
        for (int k = 0; k < 900; k++) { double u = Hash(k, 1, 7), v = Hash(k, 2, 7); int y = Y(1.9) + (int)(v * v * 118), x = (int)(cx + (Math.Round((u - .5) * 26) + Hash(k, 3, 7) * .16) * (12 + v * 24)); c.Set(x, y, Dim(k % 5 == 0 ? Rose : k % 3 == 0 ? Aqua : C("FFE0A0"), .45 + Hash(k, 4, 7) * .5, m[2])); } for (int k = 0; k < 9; k++) for (int x = 0; x < w; x += 3) c.Set(x, Y(1.8) + k * k + k * 4, Dim(C("FFE0A0"), .5 + .3 * Hash(x, k, 3), m[2])); global::EnvironmentForge.Neon.Calm(c, 4.2, 2.4, hot ? .3 : .7, Lane); return c;
    }
    /// <summary>Her head in chrome, high as a house, over the clouds.</summary>
    static PixelCanvas Statue(Location L, bool hot)
    {
        var c = L.NewLayer(C1); double cx = Px(Mid, C1); var steel = hot ? Ramp("180A38 3A1660 7A2C80 D05C94 FFA070 FFD87C FFF6D0") : Ramp("080A28 141A50 28347C 4860B0 7C9CDC B8D4FC F4FAFF"); double foot = Y(1.0), size = 262; Diva.Put(c, Diva.Pose.Bust, cx - 6, foot, size, Diva.Mono(steel, .04, .92)); c.Rim(-1, -1, steel[^1]); c.Outline(steel[0]); if (hot) Diva.Line(c, Diva.Pose.Bust, cx - 6, foot, size, C("FFFBE8"), Pink, 1.4, 6, 130, parts: false);
        // the pedestal stands in the clouds
        c.Shade(0, (int)foot - 4, c.Width - 1, 415, (x, y) => { double hw = 62 + Math.Max(0, y - foot - 16) * .36, u = (x + .5 - cx) / hw; if (Math.Abs(u) > 1) return Rgba.Clear; int j = (int)(y - foot) + 4; if (j < 10) return Chrome(j / 5.0 - 1, x, y, .85, steel); return Pick(steel, .42 - Math.Abs(u) * .3 + (Wrap(j, 40) < 3 ? .16 : 0) - (u > 0 ? .06 : 0), x, y, .4); }); for (int k = -3; k < 4; k++) Bulb(c, cx + k * 15, foot + 13, hot ? 1 : .5, hot ? Gold : C("A8C8FF"));
        var air = hot ? C("4A1C70") : C("141A50"); for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A == 255) c.Px[i] = Rgba.Lerp(air, c.Px[i], .8); global::EnvironmentForge.Neon.Calm(c, 5.4, 2.6, .34, Lane); return c;
    }
    /// <summary>A halo of tubes behind her head and back: only for the encore. 20 frames.</summary>
    static PixelCanvas Crown() => PixelCanvas.Strip(Frames(20, 330, 330, (c, i, t) => { Gem(c, 165, 165, 158, 0, Ramp("2A1050 4C1A70 7C2C88 B04490"), .5, .5); for (int r = 0; r < 4; r++) foreach (var (p, k) in Along(165, 165, 156 - r * 26, 0, 7 - r, .5)) Bulb(c, p.X, p.Y, Wrap(k + (r % 2 == 0 ? i : -i) / 2, 5) < 2 ? 1 : .3, r % 2 == 0 ? Gold : Rose, r == 0 ? 2 : 1); }));

    static PixelCanvas Towers(Location L, bool hot)
    {
        var c = L.NewLayer(T); var st = hot ? Steel : Steel[..7]; foreach (var (x, y, w) in new[] { (2.3, 5.9, 34), (27.7, 5.9, 34), (7.4, 4.4, 24), (22.6, 4.4, 24) })
        {
            int px = Px(x, T), y0 = Y(y); Truss(c, px - w / 2, y0, w, 416 - y0, st[..6], true); c.Shade(px - w / 2 - 7, y0 - 7, px + w / 2 + 7, y0 - 1, (a, b) => Chrome((b - y0 + 4) / 3.5, a, b)); c.Shade(px - 13, y0 - 25, px + 13, y0 - 8, (a, b) => Chrome((a - px) / 13.0, a, b, .9)); c.Ellipse(new(px, y0 - 25), 13, 4, hot ? C("FFF4C0") : C("DCE8FF")); Halo(c, px, y0 - 27, 26, hot ? Gold : C("A8C8FF"), 130); Gem(c, px + .5, y0 + 22, w * .46, 0, hot ? Gilt : Steel, .62);
            for (int k = 0; k < 6; k++) Bulb(c, px + (k % 2 == 0 ? -1 : 1) * w / 2.0, y0 + 48 + k * 22, hot ? 1 : .3, hot ? Gold : C("8CB4FF"), hot ? 2 : 1);
        }
        // strings of pennants and lamps between the towers
        foreach (var (a, b, ya, yb) in new[] { (2.3, 7.4, 5.7, 4.3), (22.6, 27.7, 4.3, 5.7) }) { double x0 = Px(a, T), x1 = Px(b, T); for (int k = 0; k <= 60; k++) { double u = k / 60.0, x = x0 + (x1 - x0) * u, y = Y(ya + (yb - ya) * u) + 26 * 4 * u * (1 - u) * .6; c.Rect((int)x, (int)y, 3, 1, Steel[4]); if (k % 6 == 3) Gem(c, x, y + 6, 6, 0, hot ? (k % 12 == 3 ? Gilt : Warm) : Steel, .6); } }
        global::EnvironmentForge.Neon.Calm(c, 4.2, 1.2, .46, Lane); return c;
    }
    /// <summary>The back edge of the round stage: a low wall of glass with star lamps, monitors, and the masts of the glass platform.</summary>
    static PixelCanvas Near(Location L, bool hot)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); double cx = X(Mid); int Top(double x) => (int)(Y(.62) - 15 * Math.Pow(1 - Math.Pow(Math.Clamp((x - cx) / 540, -1, 1), 2), .5)); c.Shade(0, Y(1.4), w - 1, fy - 1, (x, y) => { int j = y - Top(x); if (j < 0) return Rgba.Clear; if (j < 5) return Chrome(j / 2.5 - 1, x, y, .85); if (j == 5) return Ink; if (j == 9) return Dim(hot ? Gold : Blue, .55, Navy[2]); int k = Wrap(x, 40); return k < 2 ? Navy[5] : Pick(Navy, .3 - j * .005 + (Wrap(x + y, 40) is > 16 and < 23 ? .09 : 0), x, y, .4); }); for (int k = 0; k * 80 < w; k++) { double x = 36 + k * 80; Gem(c, x, Top(x) + 21, 8, 0, hot ? Gilt : Steel, .6); }
        global::EnvironmentForge.Neon.Calm(c, 2.2, .7, .66, Lane);
        foreach (double x in new[] { 4.5, 25.5 }) { int px = X(x); c.Shade(px - 4, Y(.62) - 30, px + 4, fy - 1, (a, b) => Chrome((a - px) / 4.0, a, b, .75)); c.Shade(px - 14, Y(.62) - 38, px + 14, Y(.62) - 30, (a, b) => Chrome((b - Y(.62) + 34) / 4.0, a, b, .8)); c.Rect(px - 9, Y(.62) - 40, 19, 2, Aqua); }
        foreach (int g in new[] { -1, 1 }) { double x = cx + g * 78; c.Shade((int)x - 3, Y(5.1), (int)x + 3, fy - 1, (a, b) => Wrap(b, 60) < 4 ? Navy[1] : Dim(Chrome((a - x) / 3.0, a, b, .8), Math.Clamp(1 - (b - Y(5.1)) / 260.0, .5, 1), Lane)); } return c;
    }
    /// <summary>Two airships with her face on a screen, four balloons with baskets full of people.</summary>
    static void Flyers(Location L)
    {
        var ship = Ship(); L.Save("airship.png", ship); L.Prop("airship_l", "airship.png", At(6.2, .7), 7.9, -86, 16, 7, "center", parallax: .7); L.Prop("airship_r", "airship.png", At(24.6, .7), 6.5, -86, 16, 6, "center", parallax: .7, flip: true);
        L.Save("balloon_a.png", Balloon(true)); L.Save("balloon_b.png", Balloon(false)); foreach (var (x, y, a, i) in new[] { (3.0, 4.9, true, 0), (10.3, 7.4, false, 1), (20.6, 8.5, true, 2), (27.6, 4.6, false, 3) }) L.Prop("balloon_" + i, a ? "balloon_a.png" : "balloon_b.png", At(x, .5), y, -78, 24, 5 + i * .5, "center", parallax: .5, flip: i > 1);
    }
    static PixelCanvas Ship() => PixelCanvas.Strip(Frames(16, 256, 118, (c, i, t) =>
    {
        int bob = (int)Math.Round(Math.Sin(t * Tau) * 2); double cy = 50 + bob; foreach (int g in new[] { -1, 1 }) c.Poly(new Pt[] { new(216, cy + g * 8), new(248, cy + g * 34), new(252, cy + g * 30), new(236, cy) }, Gilt[g < 0 ? 4 : 2]); c.Ellipse(new(122, cy), 116, 38, (u, v) => { double seam = Frac(Math.Asin(Math.Clamp(v / Math.Max(.05, Math.Sqrt(1 - u * u)), -1, 1)) / Math.PI * 5); return seam < .06 ? Warm[2] : Pick(Warm, .52 - v * .36 - u * .08, (int)(u * 116), (int)(v * 38), .3); }); c.Shade(66, (int)cy - 24, 178, (int)cy + 24, (x, y) => x is < 68 or > 176 || Math.Abs(y - cy) > 22 ? Steel[6] : Pick(Violet, .36, x, y, .4)); var face = new PixelCanvas(108, 44); if (i < 11) { Diva.Put(face, Diva.Pose.Bust, 40, 62, 72, Diva.Real); Gem(face, 84, 22, 17, 0, Gilt, .6 + .1 * Math.Sin(t * Tau * 2)); } else for (int k = 0; k < 7; k++) Gem(face, 10 + k * 15, 22 + (k + i) % 2 * 6, 8, 0, k % 2 == 0 ? Gilt : Warm, .66); for (int q = 0; q < face.Px.Length; q++) if (face.Px[q].A > 0) c.Set(68 + q % 108, (int)cy - 22 + q / 108, q / 108 % 3 == 2 ? Dim(face.Px[q], .8, Violet[2]) : face.Px[q]);
        c.Shade(88, (int)cy + 37, 158, (int)cy + 52, (x, y) => { int j = y - (int)cy - 37; return Math.Abs(x - 123) > 35 - Math.Max(0, j - 9) ? Rgba.Clear : j is > 3 and < 9 && Wrap(x, 8) < 5 ? C("FFF4C0") : Pick(Steel, .5 - j * .02, x, y, .2); }); for (int k = 0; k < 22; k++) { double a = k / 22.0 * Tau; Bulb(c, 122 + Math.Cos(a) * 112, cy + Math.Sin(a) * 35, (k + i / 2) % 4 == 0 ? 1 : .4); } c.Outline(Violet[1]);
    }));
    static PixelCanvas Balloon(bool star) => PixelCanvas.Strip(Frames(24, 86, 132, (c, i, t) =>
    {
        double bob = Math.Round(Math.Sin(t * Tau) * 3), cy = 44 + bob; c.Shade(4, 0, 82, 96, (x, y) => { double u = (x + .5 - 43) / 38, v = (y + .5 - cy) / 38; double w = v < 0 ? Math.Sqrt(Math.Max(0, 1 - v * v)) : v < 1.18 ? Math.Cos(v * 1.12) : 0; if (Math.Abs(u) > w || w < .14) return Rgba.Clear; double s = Math.Asin(Math.Clamp(u / w, -1, 1)) / Math.PI + .5; int k = (int)(s * 6); return Pick(star ? (k % 2 == 0 ? Gilt : Warm) : (k % 2 == 0 ? Violet : Sea), .62 - u * .22 - v * .12 + (Frac(s * 6) < .08 ? -.2 : 0), x, y, .3); }); if (star) Gem(c, 43, cy - 2, 18, 0, Steel, .7); else Diva.Put(c, Diva.Pose.Bird, 43, cy + 26, 50, Diva.Real);
        foreach (int g in new[] { -1, 1 }) c.Line(new(43 + g * 9, cy + 40), new(43 + g * 12, cy + 62), Steel[5]); for (int k = 0; k < 4; k++) { double x = 33 + k * 7, y = cy + 58 - Math.Abs(Math.Sin((t * 2 + k * .3) * Math.PI)) * 3; c.Ellipse(new(x, y), 3.4, 3.6, C("0C0A30")); c.Limb(new(x + 2, y + 2), new(x + 4 * Math.Sin(t * Tau * 2 + k), y - 9), 1, .8, C("0C0A30")); c.Rect((int)(x + 4 * Math.Sin(t * Tau * 2 + k)), (int)y - 13, 2, 4, Paper[k]); } c.Shade(29, (int)cy + 62, 57, (int)cy + 80, (x, y) => (x + y) % 4 == 0 ? Gilt[1] : Pick(Gilt, .44, x, y, .3)); c.Rect(28, (int)cy + 61, 31, 2, Gilt[4]); if (i % 8 < 4) c.Ellipse(new(43, cy + 46), 3, 5, C("FFE9A0")); c.Outline(Violet[1]);
    }));
    /// <summary>Stars and paper that fly up from the edge of the stage. 32 frames.</summary>
    static PixelCanvas Rising(int w, int h, int n, int seed) => PixelCanvas.Strip(Frames(32, w, h, (c, _, t) =>
    {
        for (int k = 0; k < n; k++) { double a = Frac(t + Hash(k, 1, seed)), x = 14 + Hash(k, 2, seed) * (w - 28) + Math.Sin((a * 2 + Hash(k, 3, seed)) * Tau) * 7, y = h - 8 - a * (h - 16), s = Math.Sin((a * 4 + Hash(k, 4, seed)) * Tau); double low = y > h - 130 ? .45 : 1; byte al = (byte)(235 * low * Math.Min(1, Math.Sin(a * Math.PI) * 5)); var q = Paper[k % Paper.Length].WithAlpha(al); if (k % 3 == 0) c.Shade((int)x - 5, (int)y - 5, (int)x + 5, (int)y + 5, (i, j) => Star((i + .5 - x) / Math.Max(.25, Math.Abs(s)), j + .5 - y) < 4.6 ? q : Rgba.Clear); else { Pt d = new Pt(2.6, 0).Rotate(k * 50 + a * 200), e = new(-d.Y * .7 * Math.Max(.2, Math.Abs(s)), d.X * .7 * Math.Max(.2, Math.Abs(s))); Pt o = new(x, y); c.Poly(new[] { o - d - e, o + d - e, o + d + e, o - d + e }, q); } }
    }));
    /// <summary>A fountain of golden sparks at the edge of the stage. 64 x 190, 16 frames.</summary>
    static PixelCanvas Jet() => PixelCanvas.Strip(Frames(16, 64, 190, (c, _, t) => { c.Shade(24, 180, 40, 189, (x, y) => Chrome((x - 32) / 8.0, x, y, .8)); for (int k = 0; k < 110; k++) { double a = Frac(t + Hash(k, 1, 6)), v = .6 + .4 * Hash(k, 2, 6), x = 32 + (Hash(k, 3, 6) - .5) * 52 * a, y = 180 - v * 172 * (1 - Math.Pow(1 - a, 2)) + a * a * 26; c.Rect((int)x, (int)y, a < .5 ? 2 : 1, a < .6 ? 3 : 1, (a < .3 ? C("FFFBE0") : a < .7 ? Gold : Rose).WithAlpha((byte)(230 * (1 - a * .7)))); } }));

    static void Marks(PixelCanvas c) { Gem(c, X(Mid) + .5, 17, 11, 0, Navy, .62); foreach (double x in new[] { 5.0, 10, 20, 25 }) Gem(c, X(x) + .5, 17, 6, 0, Navy, .56); }
    static Rgba Below(int x, int y, bool hot)
    {   // the drum the stage stands on: a row of round lamps, then folds of cloth
        if (y < 38) return Chrome((y - 33) / 2.5 - 1, x, y, .8, hot ? Gilt : null); if (y < 54) { int k = Wrap(x, 32); double d = Math.Sqrt((k - 16) * (k - 16) + (y - 46) * (y - 46)); return d < 4.4 ? (hot ? C("FFF0B0") : C("A8C0FF")) : d < 6 ? (hot ? Gilt[3] : Steel[4]) : Pick(Violet, .24, x, y, .4); } if (y < 56) return hot ? Gilt[4] : Steel[4]; double f = Math.Sin(x / 6.0 + Math.Sin(x / 23.0)); return Pick(hot ? Violet : Navy, .26 + f * .1 - (y - 56) * .003, x, y, .4);
    }
    static PixelCanvas Fore(Location L, bool hot)
    {   // stage lamps and wisps of cloud at the very front
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("06071C"); for (int k = 0; k * 128 < w; k++) { int x = k * 128 + 40; c.Poly(new Pt[] { new(x - 17, Y(-1.95)), new(x + 17, Y(-1.95)), new(x + 11, 416), new(x - 11, 416) }, q); c.Ellipse(new(x, Y(-1.95)), 17, 4, q); foreach (int g in new[] { -1, 1 }) c.Rect(x + g * 21 - 2, Y(-2.0), 4, 30, q); } c.Rim(0, -1, hot ? Gilt[3] : Navy[5]); return c;
    }
}

using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Emo;
namespace EnvironmentForge;

/// <summary>Midnight Attic: where he writes. Candles, sloping beams, thousands of pages nobody was meant to read, and a tall round window that opens on the red moon.</summary>
public static class EmoAttic
{
    const double W = 24, Mid = 12, P = .2;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Board = Ramp("0E0B12 1A1520 2A2130 3E3042 56424F 74585C 9C7A6C C8A286"), Cloth = Ramp("161022 261A38 3E2A58 5C4080 7E5CA8 A78BFF");

    public static Location Build(string root)
    {
        var L = new Location(root, "owl_attic", "Midnight Attic", W); PixelCanvas wall = Wall(L), near = Near(L);
        L.Layer("wall", P, -70, wall); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (wall, P), (near, 0)), 4, -.12, 1.2, Board, Below, planks: true, lip: C("DCC4A8"), marks: Rug)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("window_gate.png", Gate(false)); L.Save("window_gate_idle.png", Gate(true)); L.Prop("arena", "window_gate.png", 21, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "window_gate_idle.png");
        L.Save("sky_rain.png", Neon.Rain(118, 64, 26, 8, 12, .2, 5, C("D88A98"), 120)); L.Prop("sky_rain", "sky_rain.png", At(11.6, P), 7.72, -68, 8, 13, parallax: P); L.Save("red_glow.png", Rust.ShaftSprite(240, 270, 84, 176, .16, 24, C("C86478"), 44, 6)); L.Prop("red_glow", "red_glow.png", 11.3, 0, -15);
        L.Save("piano.png", Piano()); L.Prop("piano", "piano.png", 7.4, 0, -13); L.Save("cat.png", Cat()); L.Prop("cat", "cat.png", 8.55, 1.88, -9, 32, 7); L.Save("music.png", Candles(40, 44, 3, 8, .95, 70, 10)); L.Prop("piano_candles", "music.png", 6.35, 1.88, -12, 12, 9);
        L.Save("ladder.png", Ladder(38, 128)); L.Prop("ladder_a", "ladder.png", 2.7, 0, -14); L.Save("ladder_high.png", Ladder(36, 84)); L.Prop("ladder_b", "ladder_high.png", 6.45, 3.8, -14, flip: true); L.Save("desk.png", Desk()); L.Prop("desk", "desk.png", 14.9, 0, -13); L.Save("quill_candle.png", Candles(36, 44, 2, 15, .95, 76, 12)); L.Prop("desk_candle", "quill_candle.png", 16.0, 1.42, -12, 12, 8); L.Save("quill.png", Quill()); L.Prop("quill", "quill.png", 14.6, 1.42, -11, 24, 6);
        L.Save("guitars.png", Guitars()); L.Prop("guitars", "guitars.png", 11.6, 0, -14); L.Save("trunk.png", Trunk()); L.Prop("trunk", "trunk.png", 18.0, 0, -14); L.Save("candle_row.png", Candles(84, 54, 8, 11, .9, 66, 16)); L.Prop("candles_floor", "candle_row.png", 18.0, .98, -13, 12, 8); L.Prop("candles_shelf", "candle_row.png", At(2.0, P), 4.55, -66, 12, 9, parallax: P); L.Prop("candles_far", "candle_row.png", At(17.6, P), 5.35, -66, 12, 7.4, parallax: P, flip: true);
        L.Save("paper_lantern.png", PaperLantern(0)); L.Save("paper_lantern_b.png", PaperLantern(1)); foreach (var (x, y, k, i) in new[] { (5.0, 8.6, 0, 0), (9.2, 9.9, 1, 1), (13.4, 9.9, 0, 2), (16.9, 8.9, 1, 3), (1.6, 7.9, 1, 4) }) L.Prop("lantern_" + i, k == 0 ? "paper_lantern.png" : "paper_lantern_b.png", x, y, -16, 32, 6 + i * .5, "top-center", flip: i % 2 == 1);
        L.Save("pages_line.png", PagesLine()); L.Prop("pages_line_a", "pages_line.png", 4.6, 6.7, -17, 16, 7, "top-center"); L.Prop("pages_line_b", "pages_line.png", 15.6, 7.6, -17, 16, 6, "top-center", flip: true); L.Save("page_fall.png", PageFall()); L.Prop("page_fall", "page_fall.png", 12.7, .1, -8, 32, 4.2); L.Save("dust.png", Rust.Dust(224, 180, 22, 5, C("F0D8A8"))); L.Prop("dust_a", "dust.png", 6, 1.6, -11, 24, 4); L.Prop("dust_b", "dust.png", 16, 2.2, -11, 24, 3.6, flip: true); L.Save("moth.png", Moth()); L.Prop("moth", "moth.png", 13.4, 7.5, -10, 32, 11, "center");
        Walls(L, W, 1, 4, Wax[4], .44); var (a, b, d) = Deck(4, C("DCC4A8")); L.Slices("boards", a, b, d); (a, b, d) = Deck(1, C("DCC4A8")); L.Slices("rafter", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("piano_lid", 6, 1.9, 3, "boards"); L.Platform("rafter_left", 2, 3.8, 4, "rafter"); L.Platform("rafter_high", 7, 6.2, 5, "rafter"); L.Platform("rafter_right", 13, 4.0, 4, "rafter");
        L.Doc.spawns = new() { ["player"] = new(2, 0), ["gate"] = new(21, 0), ["gateTrigger"] = new(19.6, 0), ["exit"] = new(.6, 0) };
        L.Light(6.4, 2.8, "#F0B85A", 5, .6); L.Light(16, 2.4, "#F0B85A", 5, .55); L.Light(5, 7.6, "#F0C88A", 5, .5); L.Light(13.4, 8.8, "#F0C88A", 5, .45); L.Light(11.6, 8.6, "#C86478", 5, .4); L.Light(21, 3.4, "#C2183A", 4, .35); L.WriteJson(); return L;
    }

    /// <summary>The steep underside of the roof with its rafters, a skylight, shelves, and pages wherever a pin would hold.</summary>
    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width; double cx = Px(Mid, P); double RoofY(double x) => Y(11.4) + Math.Abs(x - cx) * .42; c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double r = RoofY(x + .5); if (y < r + 96)
            {   // shingle battens and rafters of the slope
                double along = y - (x < cx ? -1 : 1) * (x - cx) * .42; int b = Wrap((int)along, 13); double t = .24 + (b == 0 ? -.14 : b == 1 ? .08 : 0) + (Noise(x / 26.0, along / 2.2, 4) - .5) * .18 - Math.Max(0, (r + 40 - y) / 300); int k = Wrap((int)(x - cx) + 32, 86); if (k < 13) t = .42 - k * .014 + (k == 0 ? .14 : k > 10 ? -.2 : 0) + (Noise(x / 2.0, y / 34.0, 6) - .5) * .2; return Pick(Board, t, x, y, .4);
            }
            if (y < r + 106) return Pick(Board, y < r + 98 ? .7 : .4, x, y, .3); int q = Wrap(x, 27), i = (x + 270) / 27; return Pick(Board, .4 + (Hash(i, 1, 7) - .5) * .09 + (q == 0 ? -.24 : q == 1 ? .07 : 0) + (Noise(x / 2.0, y / 44.0, i) - .5) * .18, x, y, .4);
        });
        // skylight: red night, bars, a crack
        int sx = Px(11.6, P), sy = Y(9.75), sh = 66; c.Rect(sx - 67, sy - 6, 134, sh + 14, Timber[1]); c.Shade(sx - 62, sy, sx + 61, sy + sh, (x, y) => { int a = Wrap(x - sx + 62, 41); if (a < 3 && x > sx - 60 || y - sy is 32 or 33) return Timber[4]; double t = .34 + (Fbm(x / 30.0, y / 10.0, 5, 3) - .5) * .8 + (y - sy) / 260.0; double d = Math.Sqrt(Math.Pow(x - sx - 40, 2) + Math.Pow(y - sy - 60, 2)); return Pick(Ramp("1A0A1C 340F28 5C1630 8E2440 C2485C E89098"), t + Math.Max(0, .5 - d / 120), x, y, .7); }); c.Rect(sx - 67, sy + sh + 1, 134, 7, Timber[4]); c.Rect(sx - 67, sy + sh + 1, 134, 1, Timber[6]); Glow(c, sx, sy + 40, 170, 120, C("C86478"), .3);
        // shelves with books, ink bottles and rolled songs
        foreach (var (wx, wy, len) in new[] { (2.0, 4.55, 128), (17.6, 5.35, 136), (1.7, 2.75, 104), (19.0, 3.1, 90) }) { int x0 = Px(wx, P) - len / 2, y0 = Y(wy); int x = x0 + 4; int k = 0; while (x < x0 + len - 9) { double h = Hash(k, (int)(wy * 10), 5); int bw = 4 + (int)(h * 5), bh = 15 + (int)(Hash(k, 2, (int)(wy * 7)) * 13); if (Hash(k, 3, (int)(wy * 9)) > .76) { x += 12; k++; continue; } var m = h < .4 ? Cloth : h < .7 ? Slate : Board; c.Rect(x, y0 - bh, bw, bh, m[3]); c.Rect(x, y0 - bh, 1, bh, m[4]); c.Rect(x, y0 - bh + 4, bw, 1, Wax[2]); c.Rect(x + bw - 1, y0 - bh, 1, bh, m[1]); x += bw + 1; k++; } c.Rect(x0, y0, len, 5, Board[5]); c.Rect(x0, y0, len, 1, Board[7]); c.Rect(x0, y0 + 5, len, 3, Board[0]); foreach (int e in new[] { 8, len - 12 }) c.Rect(x0 + e, y0 + 5, 4, 12, Board[3]); }
        // pages, thick around the desk and the window, thin elsewhere
        for (int k = 0; k < 74; k++) { double u = Hash(k, 1, 9), wx = k < 40 ? 13 + u * 6.4 : .4 + u * 12.4, wy = 2.0 + Hash(k, 2, 9) * 4.6; int x = Px(wx, P), y = Y(wy); if (y < RoofY(x) + 112) continue; if (wx < 4.4 && wy is > 4.3 and < 5.9 || wx > 15.2 && wy is > 5.2 and < 6.6) continue; Page(c, x, y, 13 + k % 3 * 3, 17 + k % 4 * 3, k, .5 + .24 * Hash(k, 3, 9)); }
        // a big drawing of a feather and the moon among the pages
        int dx = Px(9.4, P), dy = Y(5.2); c.Shade(dx - 36, dy - 30, dx + 36, dy + 34, (x, y) => { int m = Motif(3, x - dx, y - dy, 26); return x == dx - 36 || x == dx + 36 || y == dy - 30 || y == dy + 34 ? Paper[1] : m == 0 ? Rgba.Lerp(Ink, Paper[3], .74 + (Noise(x / 9.0, y / 9.0, 4) - .5) * .2) : m == 4 ? Paper[4] : m == 3 ? Ink : m == 1 ? Cloth[4] : Cloth[3]; });
        foreach (var (x, y, r) in new[] { (5.0, 7.0, 170), (13.4, 8.2, 170), (2.0, 5.2, 130), (17.6, 6, 130), (6.4, 2.6, 190), (15.8, 2.4, 190) }) Glow(c, Px(x, P), Y(y), r, r * .8, Wax[4], .4); Veil(c, 3.4, .6, .74, C("5A4A5E")); return c;
    }

    /// <summary>The frame of the attic: tie beams, king posts, and the wall of stone around the window.</summary>
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); Rgba Oak(double t, int x, int y, bool up) => Pick(Board, t + (Noise(up ? x / 1.8 : x / 40.0, up ? y / 40.0 : y / 1.8, 5) - .5) * .24, x, y, .4);
        // gable stone on the right with a round-topped recess for the gate
        int x0 = X(18.2); double gx = X(21); c.Shade(x0, 0, w, fy - 1, (x, y) => { double e = x0 + (y / 18 % 2) * 9 + Noise(y / 9.0, 2, 4) * 5; if (x < e) return Rgba.Clear; double dx = x + .5 - gx, dy = y + .5 - Y(3.35), v = Math.Max(0, Math.Abs(dy) - 38), r = Math.Sqrt(dx * dx + v * v); if (r < 76) return Rgba.Clear; if (r < 92) return Pick(Slate, .56 - (r - 76) * .01 + (r < 78 ? .2 : r > 90 ? -.3 : 0) + (Frac(Math.Atan2(dy, dx) * 5) < .08 ? -.22 : 0), x, y, .4); return Blocks(x, y, .42 + (x < e + 2 ? .2 : 0), 14, Slate, 32, 16); });
        for (int k = 0; k < 12; k++) Page(c, X(18.7 + Hash(k, 1, 4) * 4.4), Y(6.6 + Hash(k, 2, 4) * 2.4), 13 + k % 3 * 2, 18 + k % 2 * 4, 90 + k, .72); 
        void Bar(double a, double b, double y, int h, double t) => c.Shade(X(a), Y(y), X(b), Y(y) + h - 1, (x, yy) => Oak(t + (yy == Y(y) ? .26 : yy > Y(y) + h - 3 ? -.24 : 0), x, yy, false)); void Post(double x, double top, double foot, int hw, double t) => c.Shade(X(x) - hw, Y(top), X(x) + hw - 1, Y(foot) - 1, (a, y) => Oak(t + (a < X(x) - hw + 2 ? .22 : a > X(x) + hw - 3 ? -.2 : 0), a, y, true));
        foreach (var (a, b, d, e) in new[] { (-1.0, 6.6, 6.5, 10.6), (12.4, 10.6, 18.6, 7.4) }) c.Limb(new(X(a), Y(b)), new(X(d), Y(e)), 7, 7, (t, s) => Board[s * (a < 0 ? 1 : 1) < -.6 ? 5 : s > .5 ? 1 : 3]); Bar(-1, 18.6, 8.75, 17, .5); Post(1.0, 8.4, 0, 8, .46); Post(12.4, 8.4, 0, 9, .48); foreach (var (x, g) in new[] { (12.4, -1), (12.4, 1), (1.0, 1) }) c.Limb(new(X(x) + g * 6, Y(7.0)), new(X(x + g * 1.5), Y(8.3)), 4, 4, (t, s) => Board[s < -.5 ? 5 : s > .5 ? 1 : 3]);
        foreach (double x in new[] { 1.0, 12.4 }) for (int k = 0; k < 7; k++) Page(c, X(x) - 9 + (int)(Hash(k, (int)x, 3) * 8), Y(5.8 - k * .62), 11, 15, 60 + k + (int)x, .7);
        // skirting with loose heaps of paper
        c.Shade(0, Y(.42), x0 + 8, fy - 1, (x, y) => Pick(Board, y == Y(.42) ? .72 : .36, x, y, .3)); for (int k = 0; k < 60; k++) { double x = Hash(k, 1, 13) * 18, h = Hash(k, 2, 13) * 5; c.Poly(new Pt[] { new(X(x), fy - 2 - h), new(X(x) + 11, fy - 4 - h), new(X(x) + 15, fy - 1 - h), new(X(x) + 4, fy - h) }, Rgba.Lerp(Ink, Paper[3], .5 + .2 * Hash(k, 3, 13))); }
        foreach (var (x, y, r) in new[] { (5.0, 7.6, 130), (13.4, 8.8, 130), (16.4, 8, 120), (1.6, 7, 100) }) Glow(c, X(x), Y(y), r, r * .8, Wax[4], .4); Veil(c, 3.0, .6, .78, C("5A4A5E")); return c;
    }

    /// <summary>The tall round window with its shutters. 192 x 224, 12 frames; both leaves swing outwards, away from us, and the red moon stands in the rain behind.</summary>
    static PixelCanvas Gate(bool idle) => PixelCanvas.Strip(Frames(12, 192, 224, (c, i, t) =>
    {
        double open = idle ? 1 : Soft(0, 1, i / 11.0); const double cx = 96, cy = 224 - 3.35 * 32; double Sd(double x, double y) { double v = Math.Max(0, Math.Abs(y - cy) - 38); return Math.Sqrt((x - cx) * (x - cx) + v * v); }
        c.Shade(12, 0, 179, 222, (x, y) =>
        {
            double r = Sd(x + .5, y + .5); if (r > 77) return Rgba.Clear; if (r > 68) return Pick(Timber, .66 - (r - 68) * .05 + (r < 70 ? .2 : 0) + (Noise(x / 5.0, y / 5.0, 3) - .5) * .2, x, y, .4);
            // outside: moon, clouds, roofs, rain
            double mx = x - 104, my = y - 78, d = Math.Sqrt(mx * mx + my * my); var q = d < 40 ? Pick(Ramp("7E1430 A01834 C2183A D23450 E0586C EC8A94 F6BCBE"), .72 - d / 120 - (Fbm(x / 13.0, y / 13.0, 5, 3) > .54 ? .22 : 0) - mx / 220, x, y, .5) : Pick(Ramp("180A1C 320F28 561830 822240 B03850 D86C7C"), .3 + Math.Max(0, .5 - (d - 40) / 110) + (Fbm(x / 34.0, y / 11.0, 6, 3) - .5) * .6, x, y, .7);
            double b1 = Math.Abs(Frac(x / 44.0) - .5) * 44, roof = Math.Min(190 - (Hash(x / 44, 1, 3)) * 22, 128 + Hash(x / 44, 2, 3) * 20 + b1 * 9 + (b1 < 1 ? -5 : 0)); if (y > roof) q = Pick(Ramp("120C1A 1E1628 322440 6A3A54"), y < roof + 2 ? 1 : .4 - (y - roof) / 160, x, y, .5); double drop = Frac(Hash(x, 3, 6) + (y / 224.0) * 1.6 - t * 2); if (Hash(x, 4, 6) > .72 && drop > .93) q = Rgba.Lerp(q, C("F0B8C0"), .5); return Rgba.Lerp(Ink, q, .3 + .7 * open);
        });
        for (int g = -1; g <= 1; g += 2)
        {   // one leaf: hinged at the frame, its free edge moves from the middle outwards
            double width = 68 * (1 - open * .8), depth = open * 13; for (int y = 0; y < 224; y++) for (int k = 0; k < width; k++)
            {
                double u = k / width, x = cx + g * (68 - k), sx = 68 * (1 - u); double yy = cy + (y - cy) / (1 - u * depth / 90); if (Sd(cx + g * sx, yy) > 67.5) continue; double board = Frac(u * 4), tone = .5 - open * .2 * u + (board < .07 ? -.26 : board < .14 ? .1 : 0) + (Noise(u * 22, y / 30.0, 5 + g) - .5) * .2; bool strap = Math.Abs(yy - cy + 58) < 5 || Math.Abs(yy - cy - 58) < 5; double hole = Motif(0, (sx - 34) * -g, yy - cy, 13);
                Rgba q = strap ? Pick(Iron, .6 - Math.Abs(Math.Abs(yy - cy) - 58) * .05, (int)x, y, .3) : Pick(Timber, tone, (int)x, y, .4); if (hole == 1) q = Rgba.Lerp(C("E0586C"), C("F6BCBE"), .3); if (u > .97) q = open < .1 ? Rgba.Lerp(Timber[5], Red[6], .6) : Timber[5]; c.Set((int)x, y, q);
            }
        }
        c.Shade(20, 218, 171, 223, (x, y) => Pick(Slate, y == 218 ? .8 : .5, x, y, .3)); for (int y = 0; y < 224; y++) for (int x = 12; x < 180; x++) { double r = Sd(x + .5, y + .5); if (r is < 68 and > 62 && c.Get(x, y).A > 0) c.Px[y * 192 + x] = Rgba.Lerp(c.Px[y * 192 + x], Ink, Rust.Step(.5 * (r - 62) / 6, x, y, 4)); }
    }));

    static PixelCanvas Piano()
    {
        var c = new PixelCanvas(112, 62); Rgba O(double t, int x, int y) => Pick(Cloth[..5], t + (Noise(x / 20.0, y / 2.0, 5) - .5) * .12, x, y, .3); c.Shade(6, 3, 105, 57, (x, y) => { double t = .46 - (x - 6) / 420.0; if (y < 6) t += .2; if (y is 24 or 25) t -= .2; if (x is 6 or 105) t -= .2; if (y is > 9 and < 22 && x is > 12 and < 100) t += (y == 10 || x == 13) ? -.18 : -.06; if (y > 34 && x is > 14 and < 98) t += y == 35 || x == 15 ? -.2 : -.08; return O(t, x, y); });
        c.Shade(2, 24, 109, 32, (x, y) => y < 26 ? O(.8, x, y) : x is < 8 or > 103 ? O(.6, x, y) : y < 30 ? Hash((x - 8) / 4, 1, 6) > .94 ? Ink : (x - 8) % 4 == 3 ? Paper[1] : y < 28 && ((x - 8) / 4 % 7) is 0 or 1 or 3 or 4 or 5 && (x - 8) % 4 is 2 or 3 ? Ink : Paper[4] : O(.36, x, y)); foreach (int x in new[] { 4, 101 }) { c.Rect(x, 33, 6, 27, Cloth[2]); c.Rect(x, 33, 1, 27, Cloth[4]); c.Rect(x - 1, 58, 8, 3, Cloth[1]); } foreach (int x in new[] { 50, 57 }) c.Rect(x, 53, 5, 2, Bronze[4]); Page(c, 42, 7, 14, 17, 7, .95); Page(c, 57, 6, 14, 18, 8, .9); c.Outline(Ink); return c;
    }

    /// <summary>Black cat, fast asleep: it breathes, an ear turns, the tip of the tail dreams. 56 x 28, 32 frames.</summary>
    static PixelCanvas Cat() => PixelCanvas.Strip(Frames(32, 56, 28, (c, i, t) =>
    {
        double br = 1.1 * Math.Sin(t * Tau * 2); var b = C("17141F"); c.Ellipse(new(26, 20 - br * .5), 17, 8.6 + br * .5, (u, v) => v < -.72 + u * .1 ? C("3A3348") : b); c.Ellipse(new(38, 21), 8, 6.4, (u, v) => v < -.7 ? C("3A3348") : b); double ear = i is 11 or 12 or 14 ? 2 : 0; c.Poly(new Pt[] { new(32, 18), new(32 - ear, 10), new(37, 15) }, b); c.Poly(new Pt[] { new(39, 15), new(44, 10), new(45, 18) }, b); c.Set(33, 13, Plum); c.Set(43, 13, Plum); c.Line(new(35, 21), new(37, 22), Haze[6]); c.Line(new(41, 22), new(43, 21), Haze[6]); c.Set(39, 24, Plum); c.Rect(30, 24, 2, 3, Violet); c.Set(31, 26, Moon);
        double tip = i is > 18 and < 27 ? Math.Sin((i - 18) * 1.1) * 3 : 0; Pt q = new(12, 24); foreach (var (x, y) in new[] { (7.0, 24.0), (5.0, 21.0), (6.0 , 18.0 - tip) }) { c.Limb(q, new(x, y), 2.1, 1.8, b); q = new(x, y); } c.Rect(20, 26, 22, 2, b);
    }));

    static PixelCanvas Ladder(int w, int h) { var c = new PixelCanvas(w, h); for (int y = 8; y < h; y += 15) { c.Rect(4, y, w - 8, 4, Board[5]); c.Rect(4, y, w - 8, 1, Board[7]); c.Rect(4, y + 3, w - 8, 1, Board[2]); } foreach (int x in new[] { 2, w - 7 }) { c.Rect(x, 0, 5, h, Board[4]); c.Rect(x, 0, 1, h, Board[6]); c.Rect(x + 4, 0, 1, h, Board[1]); } c.Outline(Ink); return c; }

    /// <summary>His desk: an open book, ink, crumpled songs, a chair pushed back in a hurry.</summary>
    static PixelCanvas Desk()
    {
        var c = new PixelCanvas(136, 64); c.Shade(6, 18, 112, 24, (x, y) => Pick(Board, .84 - (y - 18) * .07 + (Noise(x / 14.0, y / 1.6, 4) - .5) * .2, x, y, .3)); foreach (int x in new[] { 10, 102 }) { c.Rect(x, 25, 6, 38, Board[4]); c.Rect(x, 25, 1, 38, Board[6]); } c.Shade(70, 25, 101, 50, (x, y) => (y - 25) % 13 == 0 || x is 70 or 101 ? Board[1] : Pick(Board, .5, x, y, .4)); foreach (int y in new[] { 31, 44 }) c.Rect(84, y, 5, 2, Bronze[5]);
        c.Poly(new Pt[] { new(30, 17), new(34, 11), new(47, 14), new(60, 11), new(64, 17) }, (x, y) => Math.Abs(x - 47) < 1 ? Paper[1] : y > 14 ? Paper[4] : Paper[5]); Hand(c, 35, 14, 10, 2, 2, Paper[0], 3); Hand(c, 50, 14, 10, 2, 2, Paper[0], 4); c.Rect(72, 11, 7, 7, Slate[2]); c.Rect(74, 9, 3, 2, Slate[4]); for (int k = 0; k < 6; k++) c.Ellipse(new(18 + k * 17 + Hash(k, 1, 5) * 8, k < 2 ? 15 : 60), 3.4, 3, (u, v) => u + v < -.2 ? Paper[4] : Paper[2]);
        c.Rect(118, 26, 4, 37, Board[4]); c.Rect(132, 44, 3, 19, Board[3]); c.Rect(117, 42, 18, 4, Cloth[3]); c.Rect(117, 42, 18, 1, Cloth[4]); foreach (int y in new[] { 28, 34 }) c.Rect(115, y, 9, 2, Board[5]); c.Outline(Ink); return c;
    }
    /// <summary>A quill that writes a line by itself. 40 x 40, 24 frames.</summary>
    static PixelCanvas Quill() => PixelCanvas.Strip(Frames(24, 40, 40, (c, i, t) => { double x = 12 + 11 * Frac(t * 2) + Math.Sin(t * Tau * 8) * 1, y = 34 + Math.Cos(t * Tau * 8) * .8 - (Frac(t * 2) > .9 ? 3 : 0); Feather(c, x + 6, y - 14, 12, -66, C("2B2240"), C("6B4C7F"), Moon); c.Line(new(x, y), new(x + 2, y - 4), Moon); }));

    static PixelCanvas Guitars()
    {
        var c = new PixelCanvas(118, 112); void G(double x, double lean, Rgba[] m, int strings, bool sharp) { Pt o = new(x, 88); Pt P2(double a, double b) => o + new Pt(a, b).Rotate(lean); var body = sharp ? new[] { P2(-15, -14), P2(-4, -6), P2(3, -8), P2(14, -20), P2(13, 4), P2(19, 21), P2(0, 16), P2(-19, 21), P2(-13, 4) } : PixelCanvas.Smooth(new[] { P2(-9, -20), P2(9, -20), P2(12, -12), P2(9, -4), P2(17, 8), P2(12, 21), P2(-12, 21), P2(-17, 8), P2(-9, -4), P2(-12, -12) }, 4).ToArray(); c.Poly(body, (a, b) => { Pt q = (new Pt(a, b) - o).Rotate(-lean); return q.X < -8 ? m[4] : q.X > 8 ? m[2] : m[3]; }); c.Limb(P2(0, -14), P2(0, -70), 2.6, 2, Board[4]); c.Poly(new[] { P2(-4, -70), P2(4, -70), P2(6, -84), P2(-2, -82) }, m[3]); if (!sharp) c.Ellipse(P2(0, -2), 5, 5, Ink); else foreach (int k in new[] { -6, 2 }) c.Limb(P2(-5, k), P2(5, k), 1.4, 1.4, Iron[5]); c.Limb(P2(-6, 12), P2(6, 12), 1.2, 1.2, Iron[5]); for (int s = 0; s < strings; s++) c.Line(P2(-2 + s * 1.3, 12), P2(-1.6 + s, -70), s == 1 ? Iron[4] : Moon); Pt last = P2(2, -70); if (strings < 4) for (int k = 1; k < 9; k++) { Pt n = P2(3 + k * 1.6, -70 + k * k * .9); c.Line(last, n, Iron[6]); last = n; } }
        G(30, -9, Cloth, 3, false); G(82, 8, Slate, 4, true); c.Outline(Ink); return c;
    }
    static PixelCanvas Trunk() { var c = new PixelCanvas(96, 34); c.Shade(4, 3, 91, 32, (x, y) => y is 13 or 14 ? Ink : x % 29 is 7 or 8 or 9 ? Pick(Iron, .6, x, y) : Pick(Cloth[..5], y < 13 ? .56 - (y - 3) * .01 + (y == 3 ? .24 : 0) : .4, x, y, .4)); c.Rect(44, 11, 8, 8, Bronze[4]); c.Rect(47, 14, 2, 3, Ink); c.Outline(Ink); return c; }

    /// <summary>Paper lantern with handwriting on it. 72 x 110, 32 frames.</summary>
    static PixelCanvas PaperLantern(int kind) => PixelCanvas.Strip(Frames(32, 72, 110, (c, i, t) =>
    {
        double a = Math.Sin(t * Tau) * 4.5, cord = kind == 0 ? 34 : 22; Pt d = new Pt(0, 1).Rotate(a), n = new(d.Y, -d.X), top = new(36, 0), o = top + d * (cord + 20); c.Line(top, top + d * cord, Board[2]); double hw = kind == 0 ? 15 : 12, hh = kind == 0 ? 18 : 21, f = .94 + .06 * Math.Sin(t * Tau * 5); c.Shade(6, 10, 66, 100, (x, y) =>
        {
            Pt q = new Pt(x + .5, y + .5) - o; double u = (q.X * n.X + q.Y * n.Y) / hw, v = (q.X * d.X + q.Y * d.Y) / hh; if (Math.Abs(v) > 1) return Rgba.Clear; double w = kind == 0 ? Math.Pow(1 - Math.Pow(Math.Abs(v), 2.6), .5) : .9 + .1 * v; if (Math.Abs(u) > w) return Rgba.Clear; if (Math.Abs(v) > .92) return Timber[2]; double e = u / Math.Max(.1, w); double g = (1.02 - Math.Sqrt(e * e * .5 + (v - .2) * (v - .2) * .7) * .62) * f; bool rib = Frac(v * 3.4) < .12, ink = Math.Abs(e) < .5 && Frac(v * 4.2) > .6 && Hash((int)(u * hw / 2), (int)(v * 9), 4 + kind) > .4; return Pick(kind == 0 ? Ramp("6A3A2A 9A5C34 CE8C48 F0BC70 FBE09A FFF4D0") : Ramp("4A3460 6E4E86 9C78B4 CCA8D0 F0D4D8 FFF4E4"), g - (rib ? .2 : 0) - (ink ? .34 : 0), x, y, .3);
        }); Halo(c, o.X, o.Y, 34 + Math.Sin(t * Tau * 5), kind == 0 ? Wax[4] : C("C8A0D8"), 78, 5);
    }));
    /// <summary>Pages on a string, moving in the draught. 176 x 52, 16 frames.</summary>
    static PixelCanvas PagesLine() => PixelCanvas.Strip(Frames(16, 176, 52, (c, _, t) =>
    {
        double S(double x) => 2 + 14 * Math.Sin(x / 175 * Math.PI); for (int x = 0; x < 176; x++) c.Set(x, (int)S(x), Board[6]); for (int k = 0; k < 7; k++) { int x0 = 10 + k * 23, w = 14 + k % 2 * 2, h = 19 + k % 3 * 3; double sw = Math.Sin(t * Tau + k * 1.1) * 2.4; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int px = (int)Math.Round(x0 + x + sw * y / h), py = (int)(S(x0 + x) + y + 1); bool ink = y > 3 && y < h - 3 && y % 3 == 0 && x > 1 && x < w - 2 && Hash(x / 2, y, k) > .28; c.Set(px, py, ink ? Paper[1] : Pick(Paper, .92 - y / (double)h * .22 + sw * .03 * (x / (double)w - .5), px, py, .3)); } c.Rect(x0 + w / 2, (int)S(x0 + w / 2) - 1, 2, 4, Timber[5]); }
    }));
    /// <summary>One page lets go and rocks down to the floor. 120 x 240, 32 frames.</summary>
    static PixelCanvas PageFall() => PixelCanvas.Strip(Frames(32, 120, 240, (c, i, t) =>
    {
        double v = Math.Min(1, t * 1.25), s = Math.Sin(v * Tau * 2.5), y = 14 + v * 218, x = 60 + s * 36 * (1 - v * .3), a = v >= 1 ? 0 : Math.Cos(v * Tau * 2.5) * 26; byte al = (byte)(t > .9 ? 255 * (1 - t) * 10 : t < .06 ? 255 * t / .06 : 255); Pt P2(double p, double q) => new Pt(x, y) + new Pt(p, q).Rotate(a); double flat = v >= 1 ? .3 : .42 + .4 * Math.Abs(s); c.Poly(new[] { P2(-9, -8 * flat), P2(8, -8 * flat), P2(9, 8 * flat), P2(-8, 8 * flat) }, Paper[4].WithAlpha(al)); for (int k = -1; k < 2; k++) c.Line(P2(-6, k * 4 * flat), P2(5 - k, k * 4 * flat), Paper[1].WithAlpha(al));
    }));
    /// <summary>Pale moth that circles a lantern. 72 x 48, 32 frames.</summary>
    static PixelCanvas Moth() => PixelCanvas.Strip(Frames(32, 72, 48, (c, i, t) => { double x = 36 + Math.Cos(t * Tau) * 25, y = 24 + Math.Sin(t * Tau * 2) * 13, w = i % 2 == 0 ? 5 : 2.4; foreach (int g in new[] { -1, 1 }) { c.Poly(new Pt[] { new(x, y), new(x + g * w, y - 4), new(x + g * (w + 1), y + 1) }, Moon); c.Poly(new Pt[] { new(x, y), new(x + g * w * .8, y + 1), new(x + g * w * .5, y + 4) }, Mist); } c.Rect((int)x, (int)y - 2, 1, 5, Dusk); }));

    static void Rug(PixelCanvas c) { double mx = X(14.6); for (int y = 5; y < 28; y++) { double v = (y - 5) / 22.0, hw = 104 + v * 26; for (int x = (int)(mx - hw); x < mx + hw; x++) { double u = Math.Abs(x - mx) / hw; bool edge = u > .95 || y is 5 or 27, line = u is > .86 and < .89 || y is 9 or 23; if (u > .98 && y % 2 == 0) continue; var q = edge ? Cloth[2] : line ? Wax[2] : Motif(0, ((x - mx) / 1.7), (y - 16) * 2.0, 14) == 1 ? Haze[7] : Frac((x - mx) / 26 + y / 14.0) < .5 ? Cloth[2] : Cloth[3]; c.Set(x, y, Rgba.Lerp(q, Ink, .24)); } } }
    static Rgba Below(int x, int y)
    {   // joists, and a crack of light from the room below
        if (y < 44) return Pick(Board, y == 33 ? .74 : y == 43 ? .06 : .4 - (y - 33) * .014 + (Noise(x / 40.0, y / 1.7, 9) - .5) * .2, x, y, .4); int a = Wrap(x + 20, 88); if (a < 22) return Pick(Board, a < 2 ? .55 : a > 19 ? .08 : .3 + (Noise(x / 2.0, y / 20.0, 9) - .5) * .2, x, y, .4); return Pick(Ramp("0B0910 17111C 2A1C28 4A3030"), .2 + (y - 44) / 70.0 + (Fbm(x / 14.0, y / 7.0, 5, 2) - .5) * .4, x, y, .7);
    }
    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("08070C"); for (int k = 0; k * 150 < w; k++) { double x = k * 150 + 40 + Hash(k, 1, 4) * 40; int y = Y(-1.78); if (k % 3 == 0) for (int j = 0; j < 4; j++) c.Rect((int)(x + (Hash(j, k, 3) - .5) * 9), y - 6 + j * 6, 44 - j % 2 * 6, 6, q); else if (k % 3 == 1) { c.Rect((int)x, y - 10, 7, 40, q); c.Ellipse(new(x + 3.5, y - 14), 1.8, 4, Wax[4]); c.Rect((int)x + 12, y, 7, 40, q); c.Ellipse(new(x + 15.5, y - 4), 1.8, 4, Wax[4]); } else Feather(c, x, y - 4, 26, -58, q, q, q); } c.Rect(0, Y(-2.05), w, 60, q); c.Rim(0, -1, Wax[2], (x, y) => c.Get(x, y) == q); return c;
    }
}

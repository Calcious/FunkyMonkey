using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Pop;
namespace EnvironmentForge;

/// <summary>The dance floor, deep under the studio: a round hall with a mirror ball as big as a house, balconies full of people, a glow stick in every hand, and seven dark panels that wait for the music.</summary>
public static class PopFloor
{
    const double W = 26, Mid = 13, F = .72, P = .22;
    /// <summary>Panels are 3.4 units wide; number 4 of 7 lies in the middle. The game lights them, so the seams are exact.</summary>
    public const double PanelW = 3.4; public static double Seam(double n) => Mid + (n - 3.5) * PanelW;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Sticks = { Rose, Aqua, Gold, C("B070FF"), C("8CF0A8") };

    public static Location Build(string root)
    {
        var L = new Location(root, "pop_floor", "The Dance Floor", W); PixelCanvas hall = Hall(L), wall = Wall(L), near = Near(L); var seams = Enumerable.Range(0, 8).Select(n => X(Seam(n))).ToArray();
        for (int n = 0; n < 8; n++) if (Math.Abs(seams[n] - (Seam(n) + 1) * 32) > .51 || n > 0 && seams[n] - seams[n - 1] is < 108 or > 109) throw new Exception("pop_floor: panel seam " + n);
        L.Layer("hall", F, -100, hall); PopLounge.Drift(L, "specks", -95, Specks(), .55, -2.5); L.Save("great_ball.png", GreatBall()); L.Prop("great_ball", "great_ball.png", At(Mid, .5), 10.5, -90, 24, 5, "top-center", parallax: .5);
        L.Layer("wall", P, -70, wall); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (hall, F), (wall, P), (near, 0)), seams, .8, i => i is 0 or 8 ? .08 : .15 + i % 2 * .03, Below, marks: Numbers, lip: C("B8C8F8"))); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("ball_a.png", BallLoop(22, 44, 24, 3, .5, 11, Blue, Rose)); L.Save("ball_b.png", BallLoop(14, 74, 24, 5, .56, 8, Purple, Aqua)); foreach (var (x, f, y, i) in new[] { (3.2, "ball_a.png", 10.6, 0), (6.9, "ball_b.png", 10.6, 1), (19.2, "ball_b.png", 10.2, 2), (22.7, "ball_a.png", 10.9, 3), (1.2, "ball_b.png", 9.9, 4), (24.9, "ball_b.png", 9.8, 5) }) L.Prop("ball_" + i, f, x, y, -30, 24, 6 + i * .5, "top-center", flip: i % 2 == 1);
        L.Save("ray_a.png", Rays(190, 250, 9, Blue)); L.Save("ray_b.png", Rays(190, 250, -8, C("B070FF"))); foreach (var (x, a, i) in new[] { (3.2, true, 0), (22.7, true, 1), (8.4, false, 2), (17.6, false, 3) }) L.Prop("ray_" + i, a ? "ray_a.png" : "ray_b.png", x, 9.0, -34, 32, 5 + i * .4, "top-center", flip: i % 2 == 1);
        L.Save("crowd_back.png", Crowd(224, 62, 11, .74, 4, C("0C0E34"), C("4656B4"), Sticks, .75, keep: .62)); L.Save("crowd_front.png", Crowd(250, 78, 9, 1.0, 9, C("080A28"), C("3C4AA0"), Sticks, .7, keep: .75)); foreach (var (x, f, y, i) in new[] { (3.0, "crowd_back.png", .5, 0), (23.0, "crowd_back.png", .5, 1), (9.4, "crowd_back.png", .42, 2), (16.6, "crowd_back.png", .42, 3) }) L.Prop("crowd_" + i, f, x, y, -38, 16, 9 + i * .4, flip: i % 2 == 1); L.Prop("front_l", "crowd_front.png", 2.2, -.1, -36, 16, 9.5); L.Prop("front_r", "crowd_front.png", 23.8, -.1, -36, 16, 8.7, flip: true);
        L.Save("rail.png", Rail(260)); L.Prop("rail_l", "rail.png", 3.2, 0, -32); L.Prop("rail_r", "rail.png", 22.8, 0, -32, flip: true); L.Save("cones.png", Cones()); foreach (var (x, y, i) in new[] { (.95, 1.0, 0), (25.05, 1.0, 1), (.95, 3.1, 2), (25.05, 3.1, 3) }) L.Prop("cone_" + i, "cones.png", x, y, -33, 12, 11, flip: i % 2 == 1);
        L.Save("glints.png", Glints(256, 160, 12, 24, 8, 4)); L.Prop("glints_a", "glints.png", 7, 7, -28, 24, 6, "center"); L.Prop("glints_b", "glints.png", 19, 7, -28, 24, 5, "center", flip: true);
        Walls(L, W, 0, 7, C("B070FF")); L.Platform("floor", 0, 0, W, null); L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); L.Light(Mid, 7.4, "#E4F0FF", 7, .55); L.Light(3.4, 2, "#00BFFF", 5, .4); L.Light(22.6, 2, "#00BFFF", 5, .4); L.Light(8, 6, "#A020F0", 6, .45); L.Light(18, 6, "#A020F0", 6, .45); L.WriteJson(); return L;
    }

    /// <summary>The far side of the round hall: three balconies in a curve, a dome of ribs, a crowd too large to count.</summary>
    static PixelCanvas Hall(Location L)
    {
        var c = L.NewLayer(F); double cx = Px(Mid, F); c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double u = (x + .5 - cx) / 380, wy = Location.Top - y / 32.0, bow = u * u; if (wy > 8.3 + bow * 2.2) { double a = Math.Atan2(x - cx, Y(12.6) - y - 40), r = Math.Sqrt((x - cx) * (x - cx) + Math.Pow((y - Y(12.6)) * 1.8, 2)); return Math.Abs(Frac(a * 7) - .5) < .06 ? Navy[4] : Frac(r / 44) < .08 ? Violet[4] : Pick(Violet, .16 + (wy - 8.3) * .03, x, y, .5); }
            for (int k = 2; k >= 0; k--)
            {   // balcony front, people over it, dark behind them
                double b = 7.5 - (2 - k) * 1.75 + bow * (1.2 + k * .5), d = (b - wy) * 32; if (d < -34 && k > 0 || d > 22) continue; if (d >= 0) return d < 2 ? Navy[6] : d < 4 ? Ink : d > 19 ? Rgba.Lerp(k == 1 ? Rose : Blue, Navy[2], .35) : Wrap((int)(x - cx) + 4000, 34) is var q && Star(q - 17, d - 11) < 6 ? Pick(Gilt, .5, x, y, .2) : Pick(Violet, .4 - d * .008 - bow * .1, x, y, .4);
                if (d >= -34) { double head = -(7 + 5 * Hash((int)Math.Floor(x / 6.0), k, 5)), hx = Wrap(x, 6) - 2.5; if (d > head && Math.Abs(hx) < 2.6 || d > head + 5) return Pick(Navy, .13 + (d < head + 1.2 ? .22 : 0), x, y, .3); if (Hash((int)Math.Floor(x / 6.0), k, 8) > .45 && Math.Abs(hx) < .8 && d > head - 7 && d < head) return Dim(Sticks[(int)(Hash((int)Math.Floor(x / 6.0), k, 9) * 5)], .72, Navy[2]); return Pick(Navy, .2 + (34 + d) * .003, x, y, .6); }
            }
            return Pick(Navy, .2 - Math.Max(0, 3 - wy) * .02, x, y, .6);
        });
        global::EnvironmentForge.Neon.Calm(c, 4.2, 1.4, .5, Lane); return c;
    }
    /// <summary>Points of light from the ball that wander over the whole hall. Soft and few.</summary>
    static PixelCanvas Specks()
    {
        const int w = 1024; var c = new PixelCanvas(w, 416); for (int row = 0; row < 9; row++) { int n = 16 + row % 3 * 2; double y0 = 14 + row * 25; for (int k = 0; k < n; k++) { double x = (k + .5 * (row % 2)) * w / n, y = y0 + 7 * Math.Sin(x / w * Tau * 2), s = 2.6 + 2.4 * Hash(k, row, 3); var q = Band(Hash(k, row, 5)); byte a = (byte)(110 - row * 6); c.Shade((int)(x - s * 2), (int)(y - s), (int)(x + s * 2), (int)(y + s), (i, j) => { double e = Math.Abs(i + .5 - x) / (s * 1.7) + Math.Abs(j + .5 - y) / s; return e > 1 ? Rgba.Clear : q.WithAlpha((byte)(e < .5 ? a : a / 2)); }); } } return c;
    }
    static PixelCanvas GreatBall()
    {
        const int r = 92; return PixelCanvas.Strip(Frames(24, 220, 262, (c, i, t) => { double cx = 110, cy = 158; Halo(c, cx, cy, 108, C("8CA8FF"), 70); foreach (int g in new[] { -1, 1 }) c.Limb(new(cx + g * 3, 40), new(cx + g * 44, 0), 1.6, 1.6, Steel[4]); c.Shade(96, 48, 124, 70, (x, y) => Chrome((x - 110) / 14.0, x, y, .9)); c.Rect(108, 0, 4, 50, Steel[4]); Ball(c, cx, cy, r, t, Steel, .38, 11, 20, Blue, Rose); for (int q = 0; q < c.Px.Length; q++) if (c.Px[q].A == 255) c.Px[q] = Rgba.Lerp(Navy[3], c.Px[q], .66); foreach (var (x, y, k) in new[] { (78, 104, 0), (138, 128, 1), (66, 158, 2), (120, 196, 3) }) { double a = Math.Sin(Frac(t * 2 + k * .27) * Math.PI); if (a > .55) Glint(c, x, y, (int)(a * 13), C("FFFFFF"), Ice); } }));
    }
    static PixelCanvas Rays(int w, int h, double lean, Rgba col) => PixelCanvas.Strip(Frames(32, w, h, (c, _, t) => { for (int k = -1; k < 2; k++) Beam(c, w / 2.0, 0, lean + k * 15 + Math.Sin(t * Tau + k) * 5, h, 2, 13, col, 44, .8); }));

    /// <summary>Two towers of speakers, and between them pillars of light that carry the balconies.</summary>
    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(P); double cx = Px(Mid, P); foreach (int g in new[] { -1, 1 })
        {
            int px = (int)(cx + g * 5.9 * 32); c.Shade(px - 17, 0, px + 17, 415, (x, y) => { double u = (x + .5 - px) / 17.0, v = Frac((y + u * u * 9) / 78.0); return v < .05 ? Ink : v < .11 ? Gilt[3] : Math.Abs(u) is > .34 and < .44 ? Violet[6] : Pick(Violet, .44 - Math.Abs(u) * .3 + (u < 0 ? .08 : -.04), x, y, .3); }); Glow(c, px, Y(6), 60, 160, Purple, .3);
            // the tower: big cone, two small ones, again and again
            int sx = (int)(cx + g * 10.9 * 32); for (int k = 0; k < 5; k++) { int y0 = Y(9.2) + k * 78, hw = 60 - k % 2 * 4; c.Shade(sx - hw, y0, sx + hw, y0 + 75, (x, y) => { int e = Math.Min(Math.Min(x - sx + hw, sx + hw - x), Math.Min(y - y0, y0 + 75 - y)); return e == 0 ? Ink : e < 3 ? Steel[y - y0 < 4 ? 5 : 3] : Pick(Navy, .2 + (Hash(x, y, 3) - .5) * .05, x, y, .4); }); void Cone(double x, double y, double r) => c.Ellipse(new(x, y), r, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? Steel[v < 0 ? 6 : 4] : d > .8 ? Ink : d > .34 ? Pick(Violet, .2 + d * .18 + v * .12, (int)(x + u * r), (int)(y + v * r), .3) : Pick(Steel, .3 - v * .3, (int)(x + u * r), (int)(y + v * r), .2); }); Cone(sx - 18, y0 + 38, 29); Cone(sx + 32, y0 + 22, 15); Cone(sx + 32, y0 + 55, 12); }
        }
        foreach (int g in new[] { -1, 1 }) { double bx = cx + g * 7.6 * 32; int y0 = Y(9.6); c.Shade((int)bx - 34, y0, (int)bx + 34, y0 + 98, (x, y) => Math.Abs(x - bx) > 32 || y < y0 + 2 || y > y0 + 95 ? Steel[4] : Navy[1]); Diva.Line(c, g < 0 ? Diva.Pose.Kick : Diva.Pose.Bird, bx, y0 + 90, 84, C("FFE4F4"), Pink, 1.2, 5, 130, g > 0, false); }
        global::EnvironmentForge.Neon.Calm(c, 4.4, 1.4, .46, Lane); return c;
    }
    /// <summary>The dark edge of the pit and the frame the panels hang in.</summary>
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0), y0 = Y(.55); c.Shade(0, y0, w - 1, fy - 1, (x, y) => { int j = y - y0; return j == 0 ? Navy[6] : j < 3 ? Navy[4] : j == 3 ? Ink : Wrap(x, 54) < 2 ? Ink : Pick(Navy, .22 - j * .004 + (Wrap(x + y, 54) is > 20 and < 27 ? .06 : 0), x, y, .4); }); for (int k = 0; k * 27 < w; k++) Bulb(c, 14 + k * 27, y0 + 10, k % 2 == 0 ? .5 : .2, C("8CA8FF")); return c;
    }
    static PixelCanvas Rail(int w) { var c = new PixelCanvas(w, 40); for (int x = 4; x < w; x += 42) c.Shade(x, 3, x + 3, 39, (a, b) => Chrome((a - x) / 2.0 - 1, a, b, .8)); foreach (int y in new[] { 2, 18 }) c.Shade(0, y, w - 1, y + (y == 2 ? 4 : 2), (a, b) => Chrome((b - y) / 2.0 - 1, a, b, .85)); for (int x = 25; x < w; x += 42) Gem(c, x, 19, 9, 0, Steel, .5); return c; }
    /// <summary>The cones of the last tower breathe with the beat. 58 x 66, 12 frames.</summary>
    static PixelCanvas Cones() => PixelCanvas.Strip(Frames(12, 58, 66, (c, i, t) => { double p = Math.Pow(1 - t, 3); c.Shade(0, 0, 57, 65, (x, y) => { int e = Math.Min(Math.Min(x, 57 - x), Math.Min(y, 65 - y)); return e == 0 ? Ink : e < 3 ? Steel[3] : Navy[2]; }); double r = 23 + p * 1.6; c.Ellipse(new(29, 33), r, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? Steel[v < 0 ? 5 : 3] : d > .8 ? Ink : d > .36 ? Pick(Violet, .22 + d * .2 + v * .12 + p * .16, (int)(u * 20), (int)(v * 20), .3) : Pick(Steel, .34 - v * .3 + p * .16, (int)(u * 20), (int)(v * 20), .2); }); }));
    static void Numbers(PixelCanvas c) { for (int n = 0; n < 7; n++) Gem(c, X(Seam(n + .5)) + .5, 24, 4.4, 0, Navy, .5); }

    static Rgba Below(int x, int y)
    {   // steel frame under the panels, cables of light hanging down
        double n = (x / 32.0 - 1 - Seam(0)) / PanelW; bool post = n > -.02 && n < 7.02 && Math.Abs(n - Math.Round(n)) * PanelW * 32 < 5; if (y < 40) return Chrome((y - 33) / 3.5 - 1, x, y, .6); if (post) return Chrome((n - Math.Round(n)) * PanelW * 32 / 5, x, y, .6); int k = Wrap(x, 12); return k == 5 && Hash(x / 12, 1, 4) > .3 && y < 48 + Hash(x / 12, 2, 4) * 40 ? Dim(Hash(x / 12, 3, 4) > .5 ? Blue : Purple, .5) : Pick(Navy, .1 + (48 - y) * .001, x, y, .4);
    }
    /// <summary>The people right in front of the camera: heads, ears, hands.</summary>
    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("05061A"); for (int k = 0; k * 37 < w; k++) { double x = k * 37 + 10 + Hash(k, 1, 3) * 14, y = Y(-1.72) + Hash(k, 2, 3) * 12; c.Ellipse(new(x, y), 11, 12, q); c.Limb(new(x, y + 14), new(x, y + 50), 15, 18, q); int kind = (int)(Hash(k, 3, 3) * 4); foreach (int g in new[] { -1, 1 }) if (kind == 0) c.Poly(new Pt[] { new(x + g * 2, y - 8), new(x + g * 10, y - 21), new(x + g * 11, y - 1) }, q); else if (kind == 1) c.Ellipse(new(x + g * 9, y - 10), 5.5, 5.5, q); else if (kind == 2) c.Limb(new(x + g * 4, y - 8), new(x + g * 6, y - 26), 3.4, 2.6, q); if (Hash(k, 4, 3) > .8) { c.Limb(new(x + 16, y + 20), new(x + 19, y - 12), 4, 3, q); c.Limb(new(x + 19, y - 12), new(x + 21, y - 24), 1.6, 1.6, Dim(Sticks[k % 5], .7)); } } c.Rim(0, -1, Violet[4], (a, b) => c.Get(a, b) == q); return c;
    }
}

using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Pop;
namespace EnvironmentForge;

/// <summary>Hologlam Studio: the show goes out live. A set built around one star, cameras on wheels, holograms of her on both sides, a control room full of her face, and hundreds of seats in the dark.</summary>
public static class PopStudio
{
    const double W = 28, Mid = 14, D = .5, P = .2;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);

    public static Location Build(string root)
    {
        var L = new Location(root, "pop_studio", "Hologlam Studio", W); PixelCanvas set = Set(L), wall = Wall(L), near = Near(L);
        L.Layer("set", D, -100, set); L.Layer("wall", P, -70, wall); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (set, D), (wall, P), (near, 0)), Seams(0, 2, W), 1.5, i => .2 + (i % 3 == 1 ? .07 : i % 3 == 2 ? .03 : 0), Below, marks: Tape)); L.Layer("foreground", -.25, 50, Seats(L));
        L.Save("set_bulbs.png", SetBulbs()); L.Prop("set_bulbs", "set_bulbs.png", At(Mid, D), 6.15, -99, 10, 5, "center", parallax: D);
        L.Save("holo_a.png", Holo(100, 176, Diva.Pose.Kick, Diva.Pose.Bow, 24, 4, 1)); L.Save("holo_b.png", Holo(84, 150, Diva.Pose.Spin, Diva.Pose.Kick, 24, 7, 1, true)); foreach (var (x, y, f, i) in new[] { (7.9, 4.05, "holo_a.png", 0), (20.1, 4.05, "holo_a.png", 1), (3.9, 4.4, "holo_b.png", 2), (24.1, 4.4, "holo_b.png", 3) }) L.Prop("holo_" + i, f, At(x, P), y, -62, 24, 6 + i * .6, parallax: P, flip: i % 2 == 1);
        L.Save("monitors.png", Monitors()); L.Prop("monitors_l", "monitors.png", At(1.2, P), 6.6, -61, 16, 2.2, parallax: P); L.Prop("monitors_r", "monitors.png", At(26.8, P), 6.6, -61, 16, 1.8, parallax: P, flip: true);
        L.Save("camera.png", Camera()); L.Prop("camera_l", "camera.png", 9.3, 0, -14, 24, 6); L.Prop("camera_r", "camera.png", 18.9, 0, -14, 24, 5, flip: true);
        L.Save("light_a.png", Light(150, 250, -9, 5, Blue)); L.Save("light_b.png", Light(150, 250, 7, 6, C("B070FF"))); foreach (var (x, y, a, i) in new[] { (3.6, 2.0, true, 0), (6.4, 2.0, false, 1), (21.6, 2.0, false, 2), (24.4, 2.0, true, 3) }) L.Prop("beam_" + i, a ? "light_a.png" : "light_b.png", x, 9.7, -17, 32, 5 + i * .5, "top-center", flip: i > 1);
        L.Save("key_light.png", Light(230, 330, 0, 3, C("FFE9B0"), 46)); L.Prop("key_light", "key_light.png", 14, 10.3, -18, 32, 4, "top-center"); L.Save("live.png", Live()); L.Prop("live", "live.png", 14, 9.72, -15, 16, 6, "top-center");
        L.Save("glints.png", Glints(256, 180, 10, 24, 6, 4)); L.Prop("glints_a", "glints.png", 8, 6.3, -16, 24, 6, "center"); L.Prop("glints_b", "glints.png", 20, 6.3, -16, 24, 5, "center", flip: true); L.Save("dust.png", Rust.Dust(224, 200, 24, 5, Ice)); L.Prop("dust_a", "dust.png", 7, 1.4, -13, 24, 4); L.Prop("dust_b", "dust.png", 21, 1.4, -13, 24, 3.6, flip: true);
        L.Save("crane.png", Crane()); L.Prop("crane_arm", "crane.png", 14, 0, -16);
        Walls(L, W, 2, 5, Gold); var (a1, b1, c1) = Deck(1); L.Slices("rail", a1, b1, c1); (a1, b1, c1) = Deck(2); L.Slices("crane", a1, b1, c1); L.Platform("floor", 0, 0, W, null); L.Platform("lamp_left", 2.5, 2.6, 5, "rail"); L.Platform("lamp_right", 20.5, 2.6, 5, "rail"); L.Platform("crane", 11.5, 5.2, 5, "crane");
        L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); L.Light(Mid, 6, "#A020F0", 7, .5); L.Light(Mid, 2, "#FFE9B0", 5, .3); L.Light(5, 2, "#00BFFF", 5, .45); L.Light(23, 2, "#00BFFF", 5, .45); L.Light(8, 6.6, "#00FFFF", 4, .35); L.Light(20, 6.6, "#00FFFF", 4, .35); L.WriteJson(); return L;
    }
    const double StarY = 6.15, StarR = 128;

    /// <summary>The set at the back: a round of light bands, her shadow ten times her size, and steps that lead up to it.</summary>
    static PixelCanvas Set(Location L)
    {
        var c = L.NewLayer(D); double cx = Px(Mid, D), cy = Y(StarY); c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy), n = Star(dx, dy) / StarR; if (n < 1) { int k = Ray(dx, dy); return Pick(Violet, .36 + (k % 2 == 0 ? .05 : -.03) + (1 - n) * .2 - dy / 900, x, y, .5); }
            // starbursts of cloth around it, each ring turned a little further, like petals
            double q = n; int ring = (int)Math.Floor((q - 1) / .34); double f = Frac((q - 1) / .34); double fold = .5 + .5 * Math.Sin(Math.Atan2(dx, -dy) * 60); return Pick(ring % 2 == 0 ? Navy : Violet, .3 - ring * .028 + (f < .05 ? .24 : f > .93 ? -.12 : 0) + fold * .05 * f, x, y, .5);
        });
        Diva.Put(c, Diva.Pose.Kick, cx - 4, cy + 104, 212, (p, l, x, y) => Pick(Navy, .1 + l * .12 + (p is Diva.Part.Jacket or Diva.Part.Boot ? .1 : p is Diva.Part.Gold or Diva.Part.Blade ? .26 : 0), x, y, .5)); Diva.Line(c, Diva.Pose.Kick, cx - 4, cy + 104, 212, Violet[6], Purple, 1.2, 6, 120, parts: false);
        // show stairs
        for (int s = 0; s < 6; s++) { int y = Y(2.7) + s * 15; double hw = 116 + s * 26; c.Shade((int)(cx - hw), y, (int)(cx + hw), y + 15, (x, yy) => { int j = yy - y; double u = Math.Abs(x + .5 - cx) / hw; if (u > 1) return Rgba.Clear; return j == 0 ? Navy[6] : j < 4 ? Pick(Navy, .5 - j * .04, x, yy, .3) : j == 4 ? Ink : Pick(Violet, .24 + (Wrap((int)(x - cx) + 4000, 22) is 10 or 11 ? .22 : 0), x, yy, .4); }); }
        global::EnvironmentForge.Neon.Calm(c, 3.6, 1.4, .5, Lane); return c;
    }
    static PixelCanvas SetBulbs() => PixelCanvas.Strip(Frames(10, 288, 288, (c, i, _) => { foreach (var (p, k) in Along(144, 144, StarR, 0, 5)) Bulb(c, p.X, p.Y, Wrap(k + i, 5) < 2 ? 1 : .3, C("FFD75A"), 2); foreach (var (p, k) in Along(144, 144, StarR * .72, 0, 4)) Bulb(c, p.X, p.Y, Wrap(k - i, 5) < 2 ? .9 : .2, Blue, 1); }));

    /// <summary>Walls of the hall: sound panels, two glass boxes for the crew, a grid of rails under the roof with sleeping lamps.</summary>
    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width; double cx = Px(Mid, P); c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double u = Math.Abs(x + .5 - cx), open = 178 + Math.Max(0, Y(8.2) - y) * -.5 + 14 * Math.Pow(Math.Max(0, y - Y(5)) / 150.0, 2); if (u < open && y > Y(9.5)) return Rgba.Clear; if (u < open + 7 && y > Y(9.5)) return Chrome((u - open) / 3.5 - 1, x, y, .8); if (u < open + 13 && y > Y(9.5)) return Wrap(y, 11) < 7 ? Violet[4] : Navy[1];
            // quilted sound panels: small pyramids
            int a = Wrap(x, 32), b = Wrap(y, 32); if (a == 0 || b == 0) return Navy[0]; double px = a - 16, py = b - 16; double t = Math.Abs(px) > Math.Abs(py) ? (px < 0 ? .3 : .16) : py < 0 ? .36 : .1; return Pick(Navy, t + .04 + (Hash(x / 32, y / 32, 5) - .5) * .05, x, y, .5);
        });
        foreach (int g in new[] { -1, 1 })
        {   // control room
            int x0 = (int)(cx + g * 12.8 * 32) - 82, y0 = Y(9.0); c.Rect(x0 - 5, y0 - 5, 174, 92, Navy[0]); c.Shade(x0 - 4, y0 - 4, x0 + 167, y0 + 85, (x, y) => x < x0 || x > x0 + 163 || y < y0 || y > y0 + 80 ? Chrome((y - y0) / 45.0 - .8, x, y, .7) : Pick(Violet, .3 - (y - y0) / 400.0 + (Wrap(x + y, 70) < 12 ? .08 : 0), x, y, .5));
            for (int k = 0; k < 3; k++) { double hx = x0 + 34 + k * 48; c.Ellipse(new(hx, y0 + 52), 7, 8, Navy[1]); c.Limb(new(hx, y0 + 62), new(hx, y0 + 82), 11, 13, Navy[1]); foreach (int e in new[] { -1, 1 }) c.Ellipse(new(hx + e * 7, y0 + 53), 2.6, 4, k == 1 ? Gold : Blue); c.Rim(0, -1, Navy[5], (x, y) => c.Get(x, y) == Navy[1] && y > y0 + 40 && y < y0 + 80 && x > x0 && x < x0 + 163); } for (int k = 0; k < 24; k++) Bulb(c, x0 + 10 + k * 6.2, y0 + 77 - k % 2 * 3, .7, Split[k % 7]);
        }
        // rails under the roof
        foreach (var (y, n) in new[] { (9.75, 0), (8.95, 1) }) { if (n == 1) continue; Truss(c, 0, Y(y) - 12, w, 12, Steel[..5]); } for (int k = 0; k < 18; k++) { double x = 20 + k * (w - 40) / 17.0; if (Math.Abs(x - cx) < 60) continue; Can(c, x, Y(9.75) + 16, (x < cx ? -1 : 1) * (12 + 18 * Hash(k, 1, 4)), .9, k % 3 == 0 ? Gold : k % 3 == 1 ? Blue : Violet[6], .55); }
        for (int k = 0; k < 9; k++) { double x = k * w / 8.0; c.Shade((int)x - 2, 0, (int)x + 2, Y(9.75) - 12, (a, b) => Steel[a < x ? 3 : 2]); }
        global::EnvironmentForge.Neon.Calm(c, 4.6, 1.2, .5, Lane); return c;
    }

    /// <summary>What stands about: cases, cables, a mirror with bulbs, a chair with her star on it.</summary>
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); c.Shade(0, Y(.5), w - 1, fy - 1, (x, y) => { int j = y - Y(.5); return j == 0 ? Navy[5] : j < 3 ? Navy[4] : Pick(Navy, .26 + (Wrap(x, 64) < 2 ? -.14 : 0), x, y, .4); });
        void Case(double x, double y, int cw, int ch, int s) { int a = X(x), b = Y(y) - ch; c.Shade(a, b, a + cw - 1, b + ch - 1, (p, q) => p == a || p == a + cw - 1 || q == b || q == b + ch - 1 ? Steel[4] : p - a < 4 || a + cw - 1 - p < 4 || q - b < 3 ? Steel[3] : q == b + ch / 3 ? Ink : Pick(s % 2 == 0 ? Violet : Navy, .36 - (q - b) / 200.0, p, q, .4)); Gem(c, a + cw / 2.0, b + ch * .64, ch * .24, 0, Steel, .5); }
        Case(.5, 0, 62, 44, 0); Case(1.0, 1.38, 46, 32, 1); Case(25.7, 0, 58, 40, 1); Case(26.0, 1.25, 40, 28, 0);
        // make-up mirror
        foreach (double x in new[] { 11.3 }) { int a = X(x) - 26, b = Y(2.2); c.Rect(a, b, 52, 46, Steel[4]); c.Shade(a + 4, b + 4, a + 47, b + 41, (p, q) => Pick(Navy, .42 + (Wrap(p + q, 40) < 9 ? .2 : 0) - (q - b) / 160.0, p, q, .4)); for (int k = 0; k < 6; k++) { Bulb(c, a + 2, b + 5 + k * 7.4, .9, C("FFE9A8")); Bulb(c, a + 50, b + 5 + k * 7.4, .9, C("FFE9A8")); } c.Rect(a - 8, Y(.78), 68, 4, Steel[5]); c.Rect(a - 4, Y(.78) + 4, 3, 21, Steel[3]); c.Rect(a + 53, Y(.78) + 4, 3, 21, Steel[3]); }
        // her chair
        { int a = X(16.1); c.Limb(new(a, fy - 1), new(a + 30, fy - 30), 1.5, 1.5, Steel[4]); c.Limb(new(a + 30, fy - 1), new(a, fy - 30), 1.5, 1.5, Steel[5]); c.Rect(a - 3, fy - 33, 37, 5, Violet[4]); c.Rect(a - 3, fy - 33, 37, 1, Violet[6]); foreach (int e in new[] { -2, 31 }) c.Rect(a + e, fy - 66, 3, 34, Steel[4]); c.Rect(a - 3, fy - 64, 37, 17, Violet[3]); Gem(c, a + 15.5, fy - 55, 8, 0, Gilt, .6); }
        for (int k = 0; k < 9; k++) PassageTunnels.Cable(c, X(k * 3.2 - .6), fy - 3 - k % 2 * 4, X(k * 3.2 + 2.9), fy - 2, -3 + k % 3 * 3, 2, Navy[1], Navy[4]);
        global::EnvironmentForge.Neon.Calm(c, 3.4, 1.2, .62, Lane); return c;
    }

    /// <summary>The arm that carries the highest place to stand: it comes from behind, out of a heavy foot. 250 x 172.</summary>
    static PixelCanvas Crane()
    {
        const int w = 260, h = 176; var c = new PixelCanvas(w, h); int top = h - (int)(5.2 * 32) + 20; c.Shade(118, h - 26, 176, h - 1, (x, y) => Chrome((y - h + 26) / 13.0 - 1, x, y, .7)); c.Limb(new(147, h - 28), new(147, h - 74), 7, 5.5, (t, s) => Chrome(s, 147 + (int)(s * 7), (int)(t * 46), .8)); Pt o = new(147, h - 76); foreach (var (a, b) in new[] { (new Pt(214, h - 58), new Pt(128, top + 2)) }) { c.Limb(a, b, 6, 3.6, (t, s) => s is > -.2 and < .3 && Frac(t * 9) < .72 ? Navy[1] : Chrome(s, (int)(t * 100), (int)(s * 6), .9)); c.Shade((int)a.X - 6, (int)a.Y - 14, (int)a.X + 24, (int)a.Y + 14, (x, y) => Wrap(x - (int)a.X, 10) < 2 ? Ink : Pick(Steel, .5 - (y - a.Y) * .014, x, y, .3)); } c.Ellipse(o + new Pt(3, -12), 8, 8, (u, v) => u * u + v * v < .2 ? Ink : Chrome(v, (int)(u * 8), (int)(v * 8))); c.Rect(120, top - 4, 20, 8, Steel[4]);
        global::EnvironmentForge.Neon.Calm(c, 5.0, 1.0, .66, Lane, h / 32.0); return c;
    }
    /// <summary>Camera on its pedestal. It looks up and down, the lens turns, the gold lamp on top says: live. 112 x 112, 24 frames.</summary>
    static PixelCanvas Camera() => PixelCanvas.Strip(Frames(24, 112, 112, (c, i, t) =>
    {
        double deg = Math.Sin(t * Tau) * 7; Pt o = new(46, 44); Pt Q(double a, double b) => o + new Pt(a, b).Rotate(deg); c.Limb(new(46, 54), new(46, 96), 4.5, 6, (a, s) => Chrome(s, 46, (int)(a * 40), .8)); c.Rect(37, 72, 18, 3, Steel[2]); c.Shade(24, 96, 68, 105, (x, y) => Chrome((y - 96) / 4.5 - 1, x, y, .7)); foreach (int x in new[] { 28, 46, 64 }) c.Ellipse(new(x, 107), 4, 4, Steel[2]);
        void Box(double x0, double y0, double x1, double y1, double tone) => c.Poly(new[] { Q(x0, y0), Q(x1, y0), Q(x1, y1), Q(x0, y1) }, (x, y) => { Pt q = (new Pt(x + .5, y + .5) - o).Rotate(-deg); return q.Y < y0 + 1.6 ? Steel[6] : Pick(Steel, tone - (q.Y - y0) / (y1 - y0) * .24, x, y, .2); }); Box(-30, -17, 20, 11, .56); Box(-24, -11, 6, 5, .3); Gem(c, Q(-9, -3).X, Q(-9, -3).Y, 7, deg, Gilt, .6); Box(20, -13, 34, 7, .44); Box(34, -16, 41, 10, .3); c.Ellipse(Q(41, -3), 3, 11, (u, v) => u * u + v * v > .7 ? Steel[6] : Rgba.Lerp(Navy[2], Blue, .5 - v * .5), deg); c.Ellipse(Q(41, -7 + 2 * Math.Sin(t * Tau)), 1.4, 2.4, C("FFFFFF")); Box(-20, -26, 2, -19, .5); c.Limb(Q(-30, 3), Q(-42, 14), 1.6, 1.6, Steel[4]); if (i % 12 < 7) { Pt b = Q(-9, -28); c.Rect((int)b.X - 3, (int)b.Y - 3, 6, 4, C("FFF4C0")); Halo(c, b.X, b.Y - 1, 10, Gold, 120); } else { Pt b = Q(-9, -28); c.Rect((int)b.X - 3, (int)b.Y - 3, 6, 4, Gilt[2]); } c.Outline(Ink); for (int k = 0; k < c.Px.Length; k++) if (c.Px[k].A == 255) c.Px[k] = Rgba.Lerp(Lane, c.Px[k], .56);
    }));
    /// <summary>Wall of screens: every camera shows her, now and then all of them the star. 150 x 82, 16 frames, slow.</summary>
    static PixelCanvas Monitors() => PixelCanvas.Strip(Frames(16, 150, 82, (c, i, t) =>
    {
        for (int k = 0; k < 6; k++) { int x = 2 + k % 3 * 49, y = 1 + k / 3 * 40, s = Wrap(i / 2 + k * 3, 8); c.Shade(x, y, x + 46, y + 37, (a, b) => a - x < 2 || x + 46 - a < 2 || b - y < 2 || y + 37 - b < 2 ? Steel[b == y ? 5 : 3] : Pick(s % 2 == 0 ? Navy : Violet, .5 - (b - y) / 100.0, a, b, .5)); var o = new PixelCanvas(42, 33); if (s < 5) Diva.Put(o, new[] { Diva.Pose.Bust, Diva.Pose.Kick, Diva.Pose.Bow, Diva.Pose.Spin, Diva.Pose.Bust }[s], 21, s is 0 or 4 ? 40 : 33, s is 0 or 4 ? 44 : 34, Diva.Real, k % 2 == 1); else if (s == 5) Gem(o, 21, 17, 15, 0, Gilt, .6); else for (int j = 0; j < 7; j++) o.Rect(j * 6, 0, 6, 33, Split[j]); for (int q = 0; q < o.Px.Length; q++) if (o.Px[q].A > 0) o.Px[q] = Rgba.Lerp(Navy[3], o.Px[q], (q / 42) % 2 == 0 ? .72 : .6); c.Blit(o, x + 2, y + 2); }
    }));
    static PixelCanvas Light(int w, int h, double lean, double sway, Rgba col, int alpha = 52) => PixelCanvas.Strip(Frames(32, w, h, (c, _, t) => { double deg = lean + Math.Sin(t * Tau) * sway; Beam(c, w / 2.0, 18, deg, h - 20, 6, w * .2, col, alpha, .8); Can(c, w / 2.0, 14, deg, 1, col); }));
    /// <summary>The sign everybody waits for.</summary>
    static PixelCanvas Live() { var word = Word("ON AIR", 15, C("FFF8DC"), Gold, 150, .34, .1, 5); return PixelCanvas.Strip(Frames(16, 132, 52, (c, i, _) => { c.Rect(20, 0, 2, 12, Steel[4]); c.Rect(110, 0, 2, 12, Steel[4]); c.Shade(6, 12, 125, 48, (x, y) => x is < 9 or > 122 || y is < 15 or > 45 ? Steel[y < 15 ? 6 : 4] : Navy[1]); c.Blit(word, 66 - word.Width / 2, 14); for (int k = 0; k < 13; k++) { Bulb(c, 12 + k * 9, 13.5, (k + i / 2) % 4 == 0 ? 1 : .35); Bulb(c, 12 + k * 9, 47, (k + i / 2) % 4 == 2 ? 1 : .35); } })); }

    static void Tape(PixelCanvas c) { foreach (double x in new[] { 5.0, 14, 22 }) { int a = X(x); foreach (int g in new[] { -1, 1 }) c.Line(new(a - 7 * g, 9), new(a + 7 * g, 15), C("FFE078").WithAlpha(150)); } }
    static Rgba Below(int x, int y)
    {   // front of the stage: lamps behind cut stars
        if (y < 38) return Chrome((y - 33) / 2.5 - 1, x, y, .7); double dx = Wrap(x, 64) - 32, dy = y - 57, n = Star(dx, dy) / 15; int k = Wrap(x, 64); if (n < 1) return Pick(Wrap(x / 64, 2) == 0 ? Sea : Violet, .46 + (1 - n) * .3, x, y, .4); if (n < 1.16) return Navy[5]; return k < 2 ? Ink : Pick(Navy, .2 - (y - 38) / 500.0 + (y == 39 ? .2 : 0), x, y, .4);
    }
    /// <summary>First rows of the audience: seat backs with a star button, and a few heads that came early.</summary>
    static PixelCanvas Seats(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("05061A"); for (int k = 0; k * 44 < w; k++) { int x = k * 44 + 6, y = Y(-1.5); if (Hash(k, 1, 8) > .7) { c.Ellipse(new(x + 18, y - 8), 9, 10, q); int kind = (int)(Hash(k, 2, 8) * 3); foreach (int g in new[] { -1, 1 }) if (kind == 0) c.Poly(new Pt[] { new(x + 18 + g * 2, y - 14), new(x + 18 + g * 9, y - 26), new(x + 18 + g * 10, y - 8) }, q); else if (kind == 1) c.Ellipse(new(x + 18 + g * 8, y - 16), 5, 5, q); else c.Limb(new(x + 18 + g * 4, y - 14), new(x + 18 + g * 6, y - 30), 3, 2.4, q); } c.Shade(x, y, x + 36, y + 60, (a, b) => { double u = Math.Min(a - x, x + 36 - a), v = b - y; return u < 5 && v < 5 && (5 - u) * (5 - u) + (5 - v) * (5 - v) > 26 ? Rgba.Clear : q; }); } c.Rim(0, -1, Violet[4], (a, b) => c.Get(a, b) == q); for (int k = 0; k * 44 < w; k++) Bulb(c, k * 44 + 24, Y(-1.5) + 9, .2, Violet[5]); return c;
    }
}

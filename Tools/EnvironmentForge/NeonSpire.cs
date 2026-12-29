using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Neon;
namespace EnvironmentForge;

/// <summary>The stage on top of the Spire, twice: hawk_spire above moonlit clouds, and hawk_overload, the same place in a lightning storm. Collision and spawns are shared on purpose.</summary>
public static class NeonSpire
{
    const double W = 30, Mid = 15;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;

    sealed record Look(bool Storm, Rgba[] Sky, Rgba[] CloudFar, Rgba[] CloudNear, Rgba[] Pod, Rgba Light, Rgba Light2);
    static readonly Look Calm0 = new(false, Ramp("06071A 0A0C2A 111540 1C2260 2E3488 4A4CB0"), Ramp("10123C 1A1E58 2B3280 4A56AE 7E8CD8 C4CCF8"), Ramp("0A0B28 10113A 1A1C54 2A2E78 4850A4 7C84CC"), Ramp("0E0E2C 1A1B44 2C2F66 565C98"), C("9ADCF4"), C("F070BC"));
    static readonly Look Wild = new(true, Ramp("080616 10092A 1E0F42 341660 562080 8A2E9C"), Ramp("0E0828 1A0F40 2E185E 4C2480 7A38A0 B85CC0"), Ramp("09061C 100A2C 1C1042 32195F 54287E 8444A0"), Ramp("0E0A24 1C1238 321E54 60408A"), C("C9A8FF"), C("FF7AC4"));

    public static Location Spire(string root) => Build(root, "hawk_spire", "The Spire Show", Calm0);
    public static Location Overload(string root) => Build(root, "hawk_overload", "Final Transmission", Wild);

    static Location Build(string root, string id, string name, Look k)
    {
        var L = new Location(root, id, name, W); bool f = k.Storm;
        L.Layer("sky", .92, -100, Sky(L, k)); L.Layer("far", .7, -80, Far(L, k)); L.Layer("mid", .4, -60, MidClouds(L, k)); L.Layer("near", 0, -40, Near(L, k)); L.Layer("ground", 0, -5, Ground(L, k)); L.Layer("foreground", -.25, 50, Fore(L, k));
        L.Save("hologram.png", Hologram(k)); L.Prop("hologram", "hologram.png", At(Mid, .55), 1.75, -70, 8, f ? 11 : 8, parallax: .55);
        // The audience: three rows of drones, near rows darker. Nothing crosses a strip edge, so tiles may overlap.
        for (int r = 0; r < 3; r++)
        {
            double p = new[] { .55, .35, .15 }[r], y = new[] { 3.15, 1.9, .75 }[r], end = 21 + 10 * (1 - p); int order = new[] { -64, -57, -52 }[r], n = 0; string file = $"drones_{r + 1}.png"; L.Save(file, Drones(r, k));
            for (double x = -1.5; x < end; x += 9.4) L.Prop($"drones_{r + 1}_{n++}", file, x + 5, y, order, 8, (f ? 11 : 7) + r, parallax: p, flip: n % 2 == 0);
        }
        L.Save("searchlight.png", NeonRoof.FlipY(Sweep(256, 288, 24, f ? C("B060F0") : C("8AA0FF"), 22, f ? 50 : 72))); foreach (var (x, i) in new[] { (5.0, 0), (10.0, 1), (20.0, 2), (25.0, 3) }) L.Prop("searchlight_" + i, "searchlight.png", At(x, .6), 3.0, -75, 24, (f ? 8 : 4) + i % 3, parallax: .6, flip: i % 2 == 1);
        L.Save("screen_a.png", Board(160, 104, 0, 8, .82, f)); L.Save("screen_b.png", Board(160, 104, 2, 8, .82, f)); L.Prop("screen_l", "screen_a.png", At(4.7, .3), 4.7, -55, 8, f ? 11 : 8, parallax: .3); L.Prop("screen_r", "screen_b.png", At(25.3, .3), 4.7, -55, 8, f ? 12 : 8, parallax: .3, flip: f);
        L.Save("equalizer.png", Equalizer(k)); for (int i = 0; i < 4; i++) L.Prop("equalizer_" + i, "equalizer.png", 3 + i * 8, .95, -45, 12, f ? 14 : 10);
        L.Save("beacon.png", Beacon(Pink)); foreach (var (x, y, i) in new[] { (2.0, 9.0, 0), (28.0, 9.0, 1) }) L.Prop("beacon_" + i, "beacon.png", x, y, -39, 12, f ? 14 : 7, "center");
        L.Save("hover_light.png", Hover(C(f ? "C050E0" : "E050B0"))); foreach (var (x, y, i) in new[] { (4.0, 1.86, 0), (7.0, 1.86, 1), (23.0, 1.86, 2), (26.0, 1.86, 3), (13.5, 4.36, 4), (16.5, 4.36, 5) }) L.Prop("hover_" + i, "hover_light.png", x, y, -11, 6, f ? 14 : 8, "top-center");
        L.Save("edge_wall.png", Edge(71)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        L.Save("motes.png", Embers(160, 160, f ? 16 : 9, 20, 27, Ramp(f ? "FFE4F6 E08AF0 9A5CF0 4A2A88" : "D6FBFF 9AB8F0 6A6CD0 33337A"))); for (int i = 0; i < 4; i++) L.Prop("motes_" + i, "motes.png", 4 + i * 7.3, 3.6 + i % 2, -33, 20, 6 + i % 3, flip: i % 2 == 0);
        if (f)
        {
            L.Save("bolt_a.png", Bolt(3)); L.Save("bolt_b.png", Bolt(8)); L.Prop("bolt_0", "bolt_a.png", At(8.6, .8), 3.5, -92, 24, 12, parallax: .8); L.Prop("bolt_1", "bolt_b.png", At(21.6, .8), 3.6, -92, 24, 11, parallax: .8); L.Prop("bolt_2", "bolt_b.png", At(3.2, .8), 3.7, -92, 24, 9, parallax: .8, flip: true); L.Prop("bolt_3", "bolt_a.png", At(27.0, .8), 3.5, -92, 24, 10, parallax: .8, flip: true);
            L.Save("rain_far.png", Rain(256, 416, 80, 8, 18, .34, 13, C("A08AD8"), 80)); L.Save("rain_near.png", Rain(256, 416, 20, 6, 34, .34, 19, C("C4B4F0"), 80)); L.Save("splash.png", Splash(256, 22, 15));
            for (int i = 0; i < 4; i++) { L.Prop("rain_far_" + i, "rain_far.png", 3 + i * 8, -2.5, -48, 8, 14 + i % 2, parallax: .05); L.Prop("rain_near_" + i, "rain_near.png", 3 + i * 8, -2.5, 30, 6, 17 + i % 2); L.Prop("splash_" + i, "splash.png", 3 + i * 8, 0, -4, 8, 13 + i % 3); }
            L.Save("sparks.png", Sparks()); foreach (var (x, y, i) in new[] { (8.0, 1.9, 0), (22.0, 1.9, 1), (17.3, 4.4, 2) }) L.Prop("sparks_" + i, "sparks.png", x, y, -12, 16, 13 + i, "top-center", flip: i == 1);
        }
        var (a, b, c) = Deck(2, f); L.Slices("ring", a, b, c);
        L.Platform("floor", 0, 0, W, null); L.Platform("ring_left", 3, 2.5, 5, "ring"); L.Platform("ring_right", 22, 2.5, 5, "ring"); L.Platform("ring_top", 12.5, 5, 5, "ring");
        L.Doc.spawns = new() { ["player"] = new(6, 0), ["boss"] = new(22, 0), ["bossStage"] = new(15, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        string main = f ? "#A050E0" : "#7A8CFF"; L.Light(15, 6.5, main, 9, .5); L.Light(5, 6.2, main, 6, .45); L.Light(25, 6.2, main, 6, .45); L.Light(15, 2.2, f ? "#C060C0" : "#6A6CE0", 10, .35);
        L.WriteJson(); return L;
    }

    static PixelCanvas Sky(Location L, Look k)
    {
        var c = L.NewLayer(.92); double cx = Px(Mid, .92);
        c.Shade(0, 0, c.Width, 415, (x, y) => { double n = Fbm(x / 60.0 + y / 160.0, y / 22.0, 71, 4), e = Math.Abs(x - cx) / 420.0; return Pick(k.Sky, y / 230.0 * .7 + (n - .5) * (k.Storm ? .85 : .28) + .02 - e * .1, x, y); });
        if (k.Storm) return c;
        for (int i = 0; i < 170; i++) { int x = (int)(Hash(i, 0, 9) * c.Width), y = (int)(Hash(i, 1, 9) * 190); double b = Hash(i, 2, 9); c.Set(x, y, b > .9 ? C("D6E4FF") : b > .6 ? C("7A84C8") : C("3E4488")); if (b > .96) { c.Set(x - 1, y, C("5A64A8")); c.Set(x + 1, y, C("5A64A8")); c.Set(x, y - 1, C("5A64A8")); c.Set(x, y + 1, C("5A64A8")); } }
        // Moon, off centre so the hologram keeps a dark sky behind it
        double mx = cx + 196, my = 88, r = 40; Glow(c, mx, my, 130, 110, C("8A9CF0"), .5, 1); c.Ellipse(new(mx, my), r, r, (u, v) => { int px = (int)(mx + u * r), py = (int)(my + v * r); double n = Fbm(px / 13.0, py / 13.0, 19, 3); return Pick(Ramp("7C88D0 A4B0E8 C8D4FA E8F2FF"), .85 - u * .22 - v * .18 - (n > .56 ? .34 : 0), px, py, .5); });
        for (int s = 0; s < 3; s++) { int y = (int)my + 6 + s * 13; for (int x = (int)mx - 66; x < mx + 60; x++) { double t = (x - mx + 66) / 126.0, h = Math.Sin(t * Math.PI) * (2.6 - s * .5) * (.5 + Noise(x / 12.0, s, 5)); for (int j = (int)-h; j <= h; j++) if (h > .6) c.Set(x + s * 9 - 8, y + j, C(j < 0 ? "3A4090" : "2A2E74")); } }
        return c;
    }

    static PixelCanvas Far(Location L, Look k)
    {
        var c = L.NewLayer(.7); double cx = Px(Mid, .7); var m = k.CloudFar;
        // Only the tallest towers reach through the clouds.
        foreach (var (o, w, y, r) in new[] { (-318, 26, 5.6, 3), (-262, 18, 6.6, 1), (-196, 24, 5.3, 2), (190, 20, 5.8, 1), (236, 28, 5.1, 3), (300, 20, 6.5, 2) }) { int top = Location.Y(y); Neon.Tower(c, (int)(cx + o), w, top, 300, new[] { k.Sky[1], k.Sky[2], k.Sky[3], m[4] }, o + 900, .6, 4, 5, 2, 2, r, k.Storm ? Ramp("8A5CD0 C44AA8 5A3A9A") : null); c.Rect((int)(cx + o + w / 2), top - 16, 1, 18, k.Sky[3]); }
        Clouds(c, 206, 34, 38, m, 7, 4, k.Storm ? .66 : .86); if (!k.Storm) Glow(c, cx + 170, 196, 190, 46, C("D0DCFF"), .35, 1); else Glow(c, cx, 200, 260, 60, C("E070E0"), .25, 1); Calm(c, 4.9, 3.1, .4); return c;
    }

    static PixelCanvas MidClouds(Location L, Look k)
    {
        var c = L.NewLayer(.4); Clouds(c, 256, 32, 58, k.CloudNear, 23, 3, k.Storm ? .52 : .62); Calm(c, 3.8, 1.8, .45);
        // Masts that carry the screens
        foreach (double x in new[] { 4.7, 25.3 }) foreach (int o in new[] { -52, 52 }) { int px = (int)Px(x, .4) + o; Truss(c, px - 5, 0, 10, 330, new[] { Steel[0], Steel[1], Steel[1], Steel[2] }, true); } return c;
    }

    /// <summary>Synth Hawk as a light show the size of a building.</summary>
    static PixelCanvas Hologram(Look k)
    {
        const int w = 512, h = 252; double cx = w / 2.0, hy = 90, s = 40; bool f = k.Storm;
        return PixelCanvas.Strip(Frames(8, w, h, (c, i, t) =>
        {
            var g = new PixelCanvas(w, h); double breathe = Math.Sin(t * Tau); Pt P(int d, double x, double y) => new(cx + d * x * s, hy + y * s);
            foreach (int d in new[] { -1, 1 })
            {
                if (f && d == 1 && i is 2 or 5) continue;   // one wing drops out in the storm
                for (int n = 7; n >= 0; n--)
                {   // feathers like organ pipes, long to short
                    double a = (-62 + n * 13.5 - breathe * (2.5 - n * .2)) * Math.PI / 180, len = 4.9 - n * .36; Pt b = P(d, 1.35 - n * .02, 1.25 + n * .13), dir = new(d * Math.Cos(a), Math.Sin(a)), nrm = new(-dir.Y, dir.X); Pt tip = b + dir * (len * s), m = b + dir * (len * s * .72); double q = .27 * s; bool pink = (n + i / 2) % 4 == 0;
                    c0(g, new[] { b - nrm * q * .5, m - nrm * q, tip, m + nrm * q * .8, b + nrm * q * .5 }, pink ? C("7A2A78") : C("1F4688"), pink ? C("4C1C5C") : C("182C66"), b, nrm); g.Line(b, tip, pink ? C("E050B0") : C("3E9CCC")); g.Line(m - nrm * q, tip, pink ? C("E86ABC") : C("4FB4DC")); g.Line(m + nrm * q * .8, tip, pink ? C("9A3490") : C("2C6CA8"));
                }
                g.Poly(new[] { P(d, .5, 1.05), P(d, 1.0, .72), P(d, 1.85, .95), P(d, 2.1, 1.5), P(d, 1.5, 1.85), P(d, .7, 1.7) }, (x, y) => y < hy + 1.1 * s ? C("5A8CC8") : C("2A4C90")); g.Line(P(d, 1.0, .72), P(d, 1.85, .95), C("A0E4F4")); g.Line(P(d, 1.85, .95), P(d, 2.1, 1.5), C("6AC0E0"));
                g.Poly(new[] { P(d, 0, 1.2), P(d, .55, .95), P(d, .95, 1.7), P(d, .7, 3.9), P(d, 0, 4.05) }, (x, y) => d < 0 ? C("1E3676") : C("182860")); g.Line(P(d, .55, .95), P(d, .06, 2.7), C("E050B0")); g.Line(P(d, .62, 1.0), P(d, .14, 2.8), C("8A3488"));
            }
            Head(g, cx, hy + 2, s * 1.12, t, .82);
            // Backing so that nothing bright shows between shoulders, chest and wings
            var solid = new PixelCanvas(w, h); solid.Poly(new[] { P(-1, .3, 1.1), P(1, .3, 1.1), P(1, 1.75, 1.5), P(1, 1.3, 2.6), P(1, .7, 4.05), P(-1, .7, 4.05), P(-1, 1.3, 2.6), P(-1, 1.75, 1.5) }, C("162456")); solid.Blit(g, 0, 0); g = solid;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                int sx = x, band = y / 6; double hit = Hash(band, i, 31); if (f && hit < .3) sx = x + (int)((Hash(band, i, 32) - .5) * 44); if (f && hit > .93) continue;
                var p = g.Get(sx, y); double fade = Math.Clamp((h - 6 - y) / 70.0, 0, 1);
                if (f) { var l = g.Get(sx - 5, y); var r = g.Get(sx + 5, y); if (p.A == 0) { if (l.A > 0 && y % 3 != 0) p = C("8A2C84").WithAlpha(120); else if (r.A > 0 && y % 3 != 0) p = C("2C6AC0").WithAlpha(120); } }
                if (p.A == 0 || PixelCanvas.Bayer(x, y) > fade) continue; int swp = Wrap(y - (int)(t * h), h); double al = (y % 3 == 0 ? .5 : .86) * (swp < 10 ? 1.16 : 1); c.Set(x, y, (swp < 10 ? Rgba.Lerp(p, C("A8E8F8").WithAlpha(p.A), .3) : p).WithAlpha((byte)Math.Min(255, p.A * al)));
            }
            // Projector rays from the clouds
            for (int y = h - 90; y < h; y++) for (int x = 0; x < w; x++) { double v = (h - y) / 90.0, u = Math.Abs(x + .5 - cx) / (14 + v * 120); if (u < 1 && (1 - v) * (1 - u) * .5 > PixelCanvas.Bayer(x, y) && c.Get(x, y).A == 0) c.Set(x, y, C(f ? "A050E0" : "5A7CE0").WithAlpha(90)); }
        }));
        static void c0(PixelCanvas g, Pt[] p, Rgba a, Rgba b, Pt o, Pt n) => g.Poly(p, (x, y) => (x - o.X) * n.X + (y - o.Y) * n.Y < 0 ? a : b);
    }

    static PixelCanvas Drones(int row, Look k)
    {
        const int w = 320; int h = new[] { 56, 72, 80 }[row]; double r = new[] { 3.6, 6, 9.5 }[row], gap = new[] { 15.0, 25, 42 }[row]; var pod = k.Pod.Select(q => Rgba.Lerp(q, Dark, row * .24)).ToArray(); int n = (int)(288 / gap);
        return PixelCanvas.Strip(Frames(8, w, h, (c, i, t) =>
        {
            foreach (int back in new[] { 1, 0 }) for (int j = 0; j < n; j++)
            {
                int id = j * 2 + back + row * 50; double x = 18 + (j + .5) * gap + (back == 1 ? gap * .5 : 0) + (Hash(id, 1, 4) - .5) * gap * .3; if (x > w - r * 2 - 3) continue; double y = h * (.62 - back * .24) + (Hash(id, 2, 4) - .5) * r * 1.6 + Math.Sin(t * Tau + id * 1.7) * r * (k.Storm ? .8 : .4), tilt = Math.Sin(t * Tau + id) * r * (k.Storm ? .45 : .18);
                bool pink = Hash(id, 3, 4) < .4; var eye = Rgba.Lerp(pink ? k.Light2 : k.Light, Dark, .12 + row * .2 + back * .16); if (k.Storm && Hash(id, i / 2, 6) < .22) eye = Rgba.Lerp(eye, Dark, .7); Neon.Drone(c, x, y, r, pod, eye, tilt);
                if (id % 3 != 1) { int s = id % 2 == 0 ? 1 : -1; double a = Math.Sin(t * Tau + id * .8) * .5; Pt p = new(x + s * r * 1.2, y - r * .6), q = p + new Pt(Math.Sin(a) * r * 1.5, -Math.Cos(a) * r * 1.5); c.Limb(p, q, Math.Max(.6, r * .13), Math.Max(.6, r * .13), Rgba.Lerp(id % 5 < 3 ? k.Light2 : C("9A7CF0"), Dark, .15 + row * .24)); }
            }
        }));
    }

    static PixelCanvas Equalizer(Look k) => PixelCanvas.Strip(Frames(12, 256, 72, (c, i, t) =>
    {
        for (int b = 0; b < 16; b++) { double v = Math.Abs(Math.Sin(b * 1.9 + t * Math.PI * (1 + b % 3))) * .7 + Math.Abs(Math.Sin(b * .7 - t * Math.PI)) * .3; int q = 2 + (int)(v * (k.Storm ? 9 : 7)); for (int s = 0; s < 14; s++) { int y = 69 - s * 5; bool on = s < q; if (!on && s > 9) continue; c.Rect(b * 16 + 2, y, 12, 3, on ? C(s > 6 ? "6A2C74" : s > 3 ? "45286E" : "2A2060") : C("12113A")); if (on && s == q - 1) c.Rect(b * 16 + 2, y, 12, 1, C(s > 4 ? "8A3E8C" : "4E3C98")); } }
    }));

    static PixelCanvas Bolt(int seed) => PixelCanvas.Strip(Frames(24, 160, 200, (c, i, _) =>
    {
        if (i is > 5 and not (9 or 10)) return; double k = i switch { 0 => 1, 1 => .55, 2 => .9, 3 => .6, 4 => .35, 5 => .18, 9 => .5, _ => .25 }; var seg = new List<(Pt, Pt)>(); Pt p = new(80, 0); for (int s = 0; s < 13; s++) { Pt q = new(Math.Clamp(p.X + (Hash(s, seed, 1) - .5) * 36, 28, 132), p.Y + 11 + Hash(s, seed, 2) * 8); seg.Add((p, q)); if (Hash(s, seed, 3) > .62) { Pt b = p; double d = Hash(s, seed, 4) < .5 ? -1 : 1; for (int j = 0; j < 4; j++) { Pt e = b + new Pt(d * (5 + Hash(s, j, seed) * 9), 7 + Hash(j, s, seed) * 7); seg.Add((b, e)); b = e; } } p = q; }
        Tube(c, seg, k > .5 ? 1.4 : .8, Rgba.Lerp(C("6A34A8"), C("F4E8FF"), k), Rgba.Lerp(C("4A2488"), C("C08AF8"), k), C("8A4AE0"), 13 * k + 2, (int)(130 * k)); Halo(c, 80, 12, 78, C("7A3AD0"), (int)(80 * k), 5);
    }));

    static PixelCanvas Sparks() => PixelCanvas.Strip(Frames(16, 48, 56, (c, i, _) => { if (i > 9) return; for (int k = 0; k < 9; k++) { double vx = (Hash(k, 1, 3) - .5) * 5, vy = -1.5 + Hash(k, 2, 3) * 2, x = 24 + vx * i, y = 6 + vy * i + .42 * i * i; var q = i < 4 ? C("FFE4F6") : i < 7 ? C("E08AF0") : C("7A4AC0"); c.Set((int)x, (int)y, q); if (i < 7) c.Set((int)(x - vx * .4), (int)(y - 1), q.WithAlpha(150)); } }));

    static PixelCanvas Near(Location L, Look k)
    {
        var c = L.NewLayer(0); int Y(double w) => Location.Y(w); int w = c.Width; var m = k.Storm ? Ramp("08061A 100B28 1A1338 2C2050 4A3478") : Ramp("08091C 0E102C 171A3E 262B5A 3E467E"); var hot = C(k.Storm ? "6A3A8E" : "4A4C96");
        c.Rect(0, Y(.95), w, 31, m[1]); for (int x = 0; x < w; x += 40) { c.Poly(new Pt[] { new(x + 5, Y(.95) + 9), new(x + 35, Y(.95) + 9), new(x + 29, Y(.95) + 26), new(x + 11, Y(.95) + 26) }, m[0]); c.Rect(x, Y(.95) + 5, 1, 26, m[2]); } c.Rect(0, Y(.95), w, 5, m[2]); c.Rect(0, Y(.95), w, 1, hot);
        // Swept steel wings of the Spire rise at both ends and carry the beacons.
        foreach (int s in new[] { -1, 1 })
        {
            double e = s < 0 ? 0 : w; Pt Q(double x, double y) => new(e - s * x, Location.Y(y)); for (int n = 0; n < 4; n++) { bool snap = k.Storm && s > 0 && n == 0; c.Poly(snap ? new[] { Q(0, 6.4), Q(48, 7.4), Q(58, 7.0), Q(66, 7.3), Q(72, 6.2), Q(56, 0), Q(0, 0) } : new[] { Q(0, 6.4 - n * 1.5), Q(70 - n * 7, 8.5 - n * 1.9), Q(98 - n * 9, 9.1 - n * 2.1), Q(84 - n * 8, 7.2 - n * 1.9), Q(62 - n * 8, 0), Q(0, 0) }, (x, y) => (x + y * 2) % 26 == 0 ? m[0] : n % 2 == 0 ? m[2] : m[1]); if (!snap) { c.Line(Q(0, 6.4 - n * 1.5), Q(70 - n * 7, 8.5 - n * 1.9), m[4]); c.Line(Q(70 - n * 7, 8.5 - n * 1.9), Q(98 - n * 9, 9.1 - n * 2.1), m[4]); } }
            if (k.Storm && s > 0) foreach (var (x, y) in new[] { (50.0, 7.3), (62.0, 7.1) }) c.Limb(Q(x, y), Q(x + 3, y - 1.2), 1, 1, m[0]);
        }
        Calm(c, 5.2, 3, .75); return c;
    }

    static PixelCanvas Ground(Location L, Look k)
    {
        var c = new PixelCanvas(L.NewLayer(0).Width, 80); bool f = k.Storm;
        c.Shade(0, 0, c.Width, 79, (x, y) =>
        {
            if (y == 0) return Lip; if (y == 1) return LipLow; int q = x % 64;
            if (y < 14) { if (f && Math.Abs((q + x / 64 * 23) % 64 - 20 - y * .7 + 5 * Hash(y / 3, x / 64, 3)) < .8 && x / 64 % 3 == 1) return C("9A4AC8"); return q == 0 || y == 13 ? Steel[0] : q == 1 ? Steel[3] : Pick(Ramp(f ? "1A1236 281A4E 40286E" : "16183E 22265A 343A7C"), .75 - y / 18.0 + (Noise(x / 11.0, 3, 6) - .5) * .5, x, y, .7); }
            if (y < 17) return Ink; if (y < 21) return y == 17 ? Steel[4] : Steel[2]; if (y is > 24 and < 30) { int z = x % 32; return z is > 3 and < 28 ? f && Hash(x / 32, 1, 9) < .4 ? C("3A1A54") : y == 26 ? C("F08AC8") : C("A83290") : Steel[0]; } if (y < 33) return Steel[1];
            // Hull tapers into turbines
            int b = x % 160; double hull = 33 + 44 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((b - 80) / 80.0, 2))); if (y > hull) return C(f ? "160C30" : "10133A"); if (y > hull - 2 && Math.Abs(b - 80) < 70) return Steel[4]; return (b + 4) % 20 < 2 ? Steel[0] : y % 11 == 0 ? Steel[2] : Steel[1];
        }); return c;
    }

    /// <summary>Front row of drones seen from behind, below the stage lip.</summary>
    static PixelCanvas Fore(Location L, Look k)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var b = C("060614"); var f = new PixelCanvas(w, Location.H); for (int i = 0; i * 46 < w + 40; i++) { double x = i * 46 + Hash(i, 1, 55) * 18, y = Location.Y(-1.7) + Hash(i, 2, 55) * 10; Neon.Drone(f, x, y, 11, new[] { b, b, b, b }, b, (Hash(i, 3, 5) - .5) * 5); if (i % 3 != 1) f.Limb(new(x + 14, y - 5), new(x + 15 + Hash(i, 4, 5) * 5, y - 18), 1.6, 1.4, b); }
        f.Rim(0, -1, C(k.Storm ? "5A3488" : "3A4288")); c.Blit(f, 0, 0); return c;
    }
}

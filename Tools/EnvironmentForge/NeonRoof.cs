using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Neon;
namespace EnvironmentForge;

/// <summary>Neon Skyrise: a rain-soaked roof across from the Spire, the tower with raised steel wings.</summary>
public static class NeonRoof
{
    const double W = 28, Mid = 14;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;

    public static Location Build(string root)
    {
        var L = new Location(root, "hawk_roof", "Neon Skyrise", W);
        L.Layer("sky", .92, -100, Sky(L)); L.Layer("far", .7, -80, Far(L)); L.Layer("mid", .4, -60, City(L)); L.Layer("near", 0, -40, Near(L)); L.Layer("ground", 0, -5, Ground(L)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("searchlight.png", FlipY(Sweep(224, 256, 24, C("8A6CF0"), 20, 66))); foreach (var (x, i) in new[] { (6.0, 0), (21.5, 1) }) L.Prop("searchlight_" + i, "searchlight.png", At(x, .8), 3.6, -90, 24, 4 + i, parallax: .8, flip: i == 1);
        L.Save("spire_sign.png", Sign()); L.Prop("spire_sign", "spire_sign.png", At(Mid, .7), 6.55, -79, 12, 8, "center", parallax: .7);
        L.Save("traffic.png", Traffic()); for (int i = 0; i < 3; i++) L.Prop("traffic_" + i, "traffic.png", 4 + i * 10, 4.7, -70, 8, 8, parallax: .55);
        L.Save("blimp.png", Blimp()); L.Prop("blimp", "blimp.png", At(8.4, .8), 8.0, -85, 8, 6, "center", parallax: .8);
        L.Save("beacon.png", Beacon(Pink)); foreach (var (x, y, i) in new[] { (1.55, 8.32, 0), (10.35, 6.88, 1), (19.6, 6.4, 2), (26.05, 8.4, 3) }) L.Prop("beacon_" + i, "beacon.png", At(x, .4), y, -59, 12, 7 + i, "center", parallax: .4);
        L.Save("sign_strip.png", Strip()); L.Prop("sign_strip_a", "sign_strip.png", At(9.6, .4), 4.25, -58, 8, 6, parallax: .4); L.Prop("sign_strip_b", "sign_strip.png", At(18.8, .4), 4.0, -58, 8, 5, parallax: .4, flip: true);
        L.Save("board_a.png", Board(168, 112, 3, 12, .8)); L.Save("board_b.png", Board(168, 112, 1, 12, .72)); L.Prop("board_a", "board_a.png", 5.5, 3.0, -35, 12, 8); L.Prop("board_b", "board_b.png", 22.5, 3.0, -35, 12, 8);
        L.Save("vent_steam.png", Steam(48, 96, 12, C("7A78B0"), 50, 15)); L.Prop("steam_a", "vent_steam.png", 10.0, .95, -38, 12, 7); L.Prop("steam_b", "vent_steam.png", 18.35, .95, -38, 12, 6, flip: true);
        L.Save("fan.png", Fan()); foreach (var (x, i) in new[] { (1.75, 0), (26.25, 1) }) L.Prop("fan_" + i, "fan.png", x, 1.55, -37, 6, 12, "center");
        L.Save("rain_far.png", Rain(256, 416, 70, 8, 14, .2, 3, C("8A88D0"), 90)); L.Save("rain_near.png", Rain(256, 416, 22, 6, 30, .2, 9, C("B4B8E8"), 90)); L.Save("splash.png", Splash(256, 26, 5));
        for (int i = 0; i < 4; i++) { L.Prop("rain_far_" + i, "rain_far.png", 3 + i * 8, -2.5, -45, 8, 13 + i % 2, parallax: .1); L.Prop("rain_near_" + i, "rain_near.png", 3 + i * 8, -2.5, 30, 6, 15 + i % 2); L.Prop("splash_" + i, "splash.png", 2 + i * 8, 0, -4, 8, 12 + i % 3); }
        L.Save("hover_light.png", Hover(C("8A6CFF"))); foreach (var (x, i) in new[] { (11.9, 0), (16.1, 1) }) L.Prop("hover_" + i, "hover_light.png", x, 4.44, -11, 6, 8, "top-center");
        L.Save("edge_wall.png", Edge(31)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, c) = Deck(0); L.Slices("walkway", a, b, c); (a, b, c) = Deck(1); L.Slices("glass", a, b, c);
        L.Platform("floor", 0, 0, W, null); L.Platform("billboard_left", 3, 2.6, 5, "walkway"); L.Platform("billboard_right", 20, 2.6, 5, "walkway"); L.Platform("glass_top", 11, 5, 6, "glass");
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(20, 0), ["bossStage"] = new(14, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(14, 6.5, "#7A6CF0", 9, .45); L.Light(5.5, 4.6, "#8A7CF0", 4.5, .5); L.Light(22.5, 4.6, "#E050B0", 4.5, .5); L.Light(14, 2, "#5B4BC4", 10, .35);
        L.WriteJson(); return L;
    }

    internal static PixelCanvas FlipY(PixelCanvas s) { var o = new PixelCanvas(s.Width, s.Height); for (int y = 0; y < s.Height; y++) Array.Copy(s.Px, y * s.Width, o.Px, (s.Height - 1 - y) * s.Width, s.Width); return o; }

    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.92); double cx = Px(Mid, .92); var r = Ramp("070818 0B0C26 14123C 221A5A 3A2280 6A2C94 A83A98");
        c.Shade(0, 0, c.Width, 415, (x, y) => { double n = Fbm(x / 64.0 + y / 150.0, y / 20.0, 12, 4), e = Math.Abs(x - cx) / 420.0; return Pick(r, Math.Pow(y / 250.0, 1.3) * .72 + (n - .5) * .6 - e * .14 + .03, x, y); });
        // A few torn slits of leftover sunset, low between the towers
        foreach (var (a, b, y0, th) in new[] { (-300, -90, 171, 2.2), (-230, 40, 180, 3.0), (-60, 290, 188, 3.4), (90, 320, 174, 1.8), (-330, 330, 199, 4.2) }) for (int x = Math.Max(0, (int)cx + a); x < Math.Min(c.Width, cx + b); x++) { double h = th * Math.Sin((x - cx - a) / (b - a) * Math.PI) * (.35 + Noise(x / 14.0, y0, 5)); for (int y = (int)(y0 - h); y < y0 + h * .5; y++) c.Set(x, y, th > 4 && y > y0 - 1 ? C("C45A7C") : C("8A3888")); }
        return c;
    }

    static PixelCanvas Far(Location L)
    {
        var c = L.NewLayer(.7); double cx = Px(Mid, .7); var m = Ramp("0E0D30 17143F 231C58 5A3A9C"); int x = -8, i = 0;
        while (x < c.Width) { int w = 15 + (int)(Hash(i, 1, 61) * 24); double d = Math.Min(1, Math.Abs(x + w / 2.0 - cx) / 260); int h = (int)(110 + Hash(i, 2, 61) * 66 + d * 36); Neon.Tower(c, x, w, 336 - h, 415, m, 300 + i, .45, 4, 5, 2, 2, i % 4); if (i % 3 == 1) c.Rect(x + w / 2, 336 - h - 14, 1, 16, m[2]); x += w + 1; i++; }
        // The Spire: a tapering body between two swept wings, seen from the front.
        var s = Ramp("100F36 1C1950 2C2874 45409C 7A78D0"); foreach (int k in new[] { -1, 1 }) for (int f = 0; f < 5; f++)
        {
            double y0 = 214 - f * 9, ox = 118 - f * 17, ty = 44 + f * 25 - (f == 0 ? 0 : 4); c.Poly(new Pt[] { new(cx + k * 16, y0), new(cx + k * (ox * .72), y0 - 66 + f * 8), new(cx + k * ox, ty), new(cx + k * (ox + 5), ty + 12), new(cx + k * (ox * .8 + 6), y0 - 44 + f * 7), new(cx + k * 16, y0 + 24) }, (a, b) => { double u = Math.Abs(a - cx); return (int)(u - b * .5 + 900) % 9 == 0 ? s[0] : k < 0 ? s[2] : s[1]; });
            c.Line(new(cx + k * (ox * .72), y0 - 66 + f * 8), new(cx + k * ox, ty), s[4]); c.Line(new(cx + k * 16, y0), new(cx + k * (ox * .72), y0 - 66 + f * 8), s[4]);
        }
        c.Shade((int)cx - 60, 60, (int)cx + 60, 415, (a, b) => { double u = Math.Abs(a + .5 - cx), hw = 15 + Math.Pow((b - 60) / 200.0, 1.6) * 24; if (u > hw) return Rgba.Clear; if (u > hw - 1.2) return s[4]; int q = (b - 60) % 7; if (u < 2) return s[0]; return q < 2 ? s[1] : Hash((int)(u / 3), (b - 60) / 7, 7) < .5 && (int)u % 3 != 0 ? (Hash((int)(u / 3), (b - 60) / 7, 8) < .2 ? C("C44AA8") : C("6A58C8")) : a < cx ? s[2] : s[1]; });
        c.Poly(new Pt[] { new(cx - 15, 62), new(cx, 34), new(cx + 15, 62) }, (a, b) => a < cx ? s[3] : s[1]); c.Rect((int)cx, 12, 1, 24, s[3]);
        Glow(c, cx, 126, 150, 110, C("7A6CFF"), .28, 1); Calm(c, 4.8, 2.6, .5); return c;
    }

    static PixelCanvas Sign() => PixelCanvas.Strip(Frames(12, 144, 112, (c, i, t) => { double k = i == 8 ? .45 : 1; Rgba Q(string h) => Rgba.Lerp(C("1C1950"), C(h), k); Tube(c, Hawk(72, 58, 33), 1.3, Q("C8F4FF"), Q("35C4E8"), C("2C5AD0"), k < 1 ? 0 : 8, 84 + (int)(18 * Math.Sin(t * Tau))); }));

    /// <summary>Closer towers, dark, with the centre left open for the Spire.</summary>
    static PixelCanvas City(Location L)
    {
        var c = L.NewLayer(.4); var m = Ramp("090A22 0D0D2C 15143E 3E3480");
        foreach (var (x, w, y, r) in new[] { (.2, 3.0, 7.3, 0), (3.4, 2.2, 5.7, 2), (5.8, 2.6, 6.9, 1), (8.6, 2.1, 5.9, 0), (17.6, 2.2, 5.4, 0), (20.0, 2.7, 6.8, 2), (22.9, 2.1, 5.6, 1), (25.0, 3.4, 7.4, 0) }) { Neon.Tower(c, (int)Px(x, .4), (int)(w * 32), Location.Y(y), 415, m, (int)(x * 10), .4, 7, 8, 4, 3, r, Ramp("4A3A9A 6A4BC8 9A3C8C 4C68B8")); }
        foreach (var (x, y) in new[] { (1.55, 7.3), (10.35, 5.9), (19.6, 5.4), (26.05, 7.4) }) { int px = (int)Px(x, .4), py = Location.Y(y); c.Rect(px - 1, py - 32, 2, 32, m[2]); c.Rect(px - 5, py - 14, 10, 1, m[2]); c.Rect(px - 4, py - 21, 8, 1, m[2]); }
        // Water tank and dishes break the roof lines
        int tx = (int)Px(3.9, .4), ty = Location.Y(5.7); c.Rect(tx, ty - 20, 26, 16, m[1]); c.Poly(new Pt[] { new(tx - 2, ty - 20), new(tx + 13, ty - 29), new(tx + 28, ty - 20) }, m[2]); foreach (int o in new[] { 2, 22 }) c.Rect(tx + o, ty - 4, 2, 4, m[1]);
        // Haze from the streets
        c.Shade(0, 210, c.Width, 415, (x, y) => c.Get(x, y).A > 0 && (y - 210) / 150.0 * .55 > PixelCanvas.Bayer(x, y) ? C("241A52") : Rgba.Clear); Calm(c, 4.6, 2.4, .5); return c;
    }

    static PixelCanvas Strip() => PixelCanvas.Strip(Frames(8, 28, 72, (c, i, t) =>
    {
        c.Rect(2, 2, 24, 68, Steel[0]); c.Rect(2, 2, 24, 1, Steel[3]); for (int k = 0; k < 5; k++) { bool on = (k + i) % 8 < 5; var q = on ? C(k % 2 == 0 ? "C83C98" : "7A5CE0") : C("2A1C54"); int y = 6 + k * 13; if (k % 3 == 0) { c.Poly(new Pt[] { new(14, y), new(21, y + 5), new(14, y + 10), new(7, y + 5) }, q); c.Rect(12, y + 4, 4, 2, Steel[0]); } else if (k % 3 == 1) for (int b = 0; b < 4; b++) c.Rect(7 + b * 4, y + 8 - new[] { 4, 8, 6, 2 }[(b + i / 2) % 4], 3, new[] { 4, 8, 6, 2 }[(b + i / 2) % 4] + 2, q); else { c.Poly(new Pt[] { new(7, y), new(14, y + 5), new(21, y), new(21, y + 4), new(14, y + 9), new(7, y + 4) }, q); } }
    }));

    static PixelCanvas Blimp() => PixelCanvas.Strip(Frames(8, 104, 48, (c, i, t) =>
    {
        var m = Ramp("14123C 201C58 322C7C 5A50A8"); int b = (int)Math.Round(Math.Sin(t * Tau)); foreach (int s in new[] { -1, 1 }) c.Poly(new Pt[] { new(12, 20 + b), new(2, 20 + b + s * 15), new(18, 20 + b + s * 9) }, m[1]); c.Ellipse(new(54, 20 + b), 46, 13, (u, v) => v < -.55 ? m[3] : v < 0 ? m[2] : v < .6 ? m[1] : m[0]); c.Rect(44, 33 + b, 22, 5, m[1]); c.Rect(46, 34 + b, 18, 1, C("9A7CF0"));
        for (int x = 0; x < 48; x++) { double h = Math.Abs(Math.Sin((x / 4) * 1.3 + t * Tau)) * 8; if (x % 4 != 3) c.Rect(32 + x, 25 + b - (int)h, 1, (int)h + 1, C("B84A9C")); } if (i < 2) c.Rect(100, 20 + b, 2, 1, C("FFD0EC"));
    }));

    static PixelCanvas Fan() => PixelCanvas.Strip(Frames(6, 40, 40, (c, i, t) => { c.Ellipse(new(20, 20), 17, 17, C("0A0A22")); for (int k = 0; k < 5; k++) { double a = (k + t) * Tau / 5; c.Limb(new(20, 20), new(20 + Math.Cos(a) * 14, 20 + Math.Sin(a) * 14), 2, 4, C("1C1C42")); } c.Ellipse(new(20, 20), 3, 3, C("2E2E60")); for (int k = 0; k < 40; k++) { double a = k * Tau / 40; c.Set((int)(20 + Math.Cos(a) * 17), (int)(20 + Math.Sin(a) * 17), C("33336A")); } }));

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int X(double w) => Location.X(w); int Y(double w) => Location.Y(w); int w = c.Width; var m = Ramp("080818 0D0E26 151636 20224C 333868");
        // Parapet: low, dark and continuous
        c.Rect(0, Y(.95), w, 31, m[1]); for (int x = 0; x < w; x += 48) { c.Rect(x, Y(.95) + 6, 1, 25, m[0]); c.Rect(x + 1, Y(.95) + 6, 1, 25, m[2]); for (int k = 0; k < 4; k++) c.Rect(x + 10, Y(.95) + 11 + k * 4, 28, 2, m[0]); } c.Rect(0, Y(.95), w, 5, m[2]); c.Rect(0, Y(.95), w, 1, C("45407E")); c.Rect(0, Y(.95) + 5, w, 1, m[0]);
        // Billboard frames: legs stand behind the lane, the boards start above it.
        foreach (double x in new[] { 3.0, 20.0 })
        {
            foreach (double o in new[] { .45, 2.35, 4.25 }) { int a = X(x + o); c.Rect(a, Y(6.4), 9, Y(0) - Y(6.4), m[2]); c.Rect(a, Y(6.4), 1, Y(0) - Y(6.4), m[4]); c.Rect(a + 8, Y(6.4), 1, Y(0) - Y(6.4), m[0]); }
            for (int k = 0; k < 2; k++) { double a = X(x + .6 + k * 1.9), b = a + 60; c.Limb(new(a, Y(.2)), new(b, Y(2.3)), 1.6, 1.6, m[2]); c.Limb(new(b, Y(.2)), new(a, Y(2.3)), 1.6, 1.6, m[1]); } c.Rect(X(x) - 6, Y(6.75), 172, 6, m[3]); c.Rect(X(x) - 6, Y(6.75), 172, 1, m[4]);
            foreach (double o in new[] { .8, 2.5, 4.2 }) { int a = X(x + o); c.Rect(a - 1, Y(6.75) - 9, 2, 10, m[3]); c.Rect(a - 5, Y(6.75) - 11, 10, 4, m[4]); c.Rect(a - 4, Y(6.75) - 7, 8, 1, C("C9B8FF")); }
        }
        // Air plants, pipes and a dish between them
        void Unit(double x, int uw, int uh) { int a = X(x), y = Y(0) - uh; c.Rect(a, y, uw, uh, m[2]); c.Rect(a, y, uw, 2, m[4]); c.Rect(a, y, 1, uh, m[3]); c.Rect(a + uw - 3, y + 2, 3, uh - 2, m[1]); for (int k = 6; k < uh - 6; k += 4) c.Rect(a + uw - 26, y + k, 20, 2, m[0]); }
        Unit(.55, 76, 78); Unit(8.75, 62, 48); Unit(17.6, 54, 52); Unit(25.05, 76, 78);
        int d = X(12.6); c.Rect(d + 12, Y(1.5), 3, 50, m[2]); c.Ellipse(new(d + 14, Y(1.75)), 17, 13, (u, v) => u + v < -.9 ? m[4] : u < 0 ? m[3] : m[2], -30); c.Line(new(d + 14, Y(1.75)), new(d + 26, Y(1.75) - 14), m[4]); c.Rect(d + 25, Y(1.75) - 16, 3, 3, C("B84A9C"));
        for (int k = 0; k < 3; k++) { int y = Y(.55) + k * 5; c.Rect(X(10.8), y, X(17.6) - X(10.8), 3, m[2]); c.Rect(X(10.8), y, X(17.6) - X(10.8), 1, m[3]); }
        // Stair houses close both ends
        foreach (int s in new[] { -1, 1 }) { int a = s < 0 ? 0 : X(W) - 14, ww = 46; c.Rect(a, Y(4.4), ww, Y(0) - Y(4.4), m[1]); c.Rect(a, Y(4.4), ww, 4, m[3]); c.Rect(a, Y(4.4), ww, 1, m[4]); for (int k = 0; k < 12; k++) c.Rect(a, Y(4.1) + k * 11, ww, 1, m[0]); }
        foreach (var (x, col) in new[] { (5.5, "8A7CF0"), (22.5, "D050B0") }) { Glow(c, X(x), Y(3.2), 130, 90, C(col), .4); } return c;
    }

    static PixelCanvas Ground(Location L)
    {
        var c = new PixelCanvas(L.NewLayer(0).Width, 80); int X(double w) => Location.X(w);
        c.Shade(0, 0, c.Width, 79, (x, y) =>
        {
            if (y == 0) return Lip; if (y == 1) return LipLow;
            if (y < 15)
            {   // Wet slab: vertical smears of the lights above
                int k = x % 96; if (k == 0 || y == 14) return Steel[0]; double n = Noise(x / 5.0, 1, 7) * .6 + Noise(x / 17.0, 4, 8) * .6; double a = Math.Exp(-Math.Pow((x - X(5.5)) / 80.0, 2)), b = Math.Exp(-Math.Pow((x - X(22.5)) / 80.0, 2)), z = Math.Exp(-Math.Pow((x - X(14)) / 120.0, 2)); double f = (1 - y / 17.0) * n; return Rgba.Lerp(Pick(Ramp("12122E 1C1C44 2A2A60"), f, x, y), a > b ? C(z > a ? "4A48A8" : "4A5AB0") : C(z > b ? "4A48A8" : "A03C8C"), Math.Round(Math.Clamp(Math.Max(a, Math.Max(b, z * .7)) * f * 1.3, 0, .8) * 5) / 5);
            }
            if (y < 18) return Ink; int q = x % 64; if (y < 24) return y == 18 ? Steel[3] : Steel[1];   // cornice, then the facade below
            if (q < 6) return q == 0 ? Steel[3] : Steel[1]; int wy = (y - 26) % 22, wx = (q - 9) % 18; if (y > 26 && wy < 16 && q > 8 && q < 62 && wx < 15) { double h = Hash(x / 64 * 3 + (q - 9) / 18, (y - 26) / 22, 14); var col = h > .82 ? C("4C3A92") : h > .66 ? C("5E2662") : h > .5 ? C("262A66") : C("111030"); return wy < 2 && h > .5 ? Rgba.Lerp(col, Ice, .25) : wx == 7 ? Steel[0] : col; } return Steel[0];
        }); return c;
    }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var d = Ramp("050510 0B0B20 1A1840 383070");
        foreach (var (a, b, sag) in new[] { (-20, 330, 34), (250, 700, 26), (620, 1130, 38) }) for (int x = Math.Max(0, a); x < Math.Min(w, b); x++) { double t = (x - a) / (double)(b - a); c.Rect(x, (int)(34 + 4 * t * (1 - t) * sag), 1, 2, d[0]); }
        foreach (int s in new[] { 0, 1 }) { int x = s == 0 ? 10 : w - 22; Truss(c, x, 0, 12, 150, d, true); c.Rect(x - 12, 60, 36, 3, d[1]); c.Rect(x - 8, 84, 28, 3, d[1]); c.Rect(x + 5, 150, 2, 22, d[1]); }
        for (int x = 0; x < w; x++) { int h = x % 210 < 60 ? 14 : 8; c.Rect(x, 416 - h, 1, h, d[0]); c.Set(x, 416 - h, d[2]); } return c;
    }
}

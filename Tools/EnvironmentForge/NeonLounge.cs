using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Neon;
namespace EnvironmentForge;

/// <summary>Skyline Solo: Synth Hawk's penthouse, with the last sunset under a lid of rain.</summary>
public static class NeonLounge
{
    const double WX0 = 6.0, WX1 = 17.0, WY0 = 2.4, WY1 = 8.0;

    public static Location Build(string root)
    {
        var L = new Location(root, "hawk_lounge", "Skyline Solo", 24);
        L.Layer("sky", .92, -100, Sky(L)); L.Layer("far", .7, -80, Far(L)); L.Layer("mid", .4, -60, Mid(L)); L.Layer("near", 0, -40, Near(L)); L.Layer("ground", 0, -5, Ground(L)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("arena_gate.png", Gate()); L.Save("arena_gate_idle.png", Gate(true)); L.Save("traffic.png", Traffic()); L.Save("beacon.png", Beacon(Pink)); L.Save("window_rain.png", WindowRain()); L.Save("bar.png", Bar()); L.Save("sofa.png", Sofa()); L.Save("keytar_rack.png", Rack()); L.Save("synth_stack.png", Synths()); L.Save("holo_table.png", Holo()); L.Save("floor_lamp.png", Lamp()); L.Save("pendant.png", Pendant()); L.Save("palm.png", Palm()); L.Save("neon_wing.png", WingSign()); L.Save("edge_wall.png", Edge(11));
        for (int i = 0; i < 3; i++) L.Save($"poster_{i + 1}.png", Poster(i));
        var (a, b, c) = Deck(4); L.Slices("walkway", a, b, c);
        for (int i = 0; i < 2; i++) L.Prop("traffic_" + i, "traffic.png", 8.5 + i * 10, 4.35, -70, 8, 8, parallax: .55);
        foreach (var (x, y, i) in new[] { (5.55, 6.5, 0), (13.9, 6.75, 1) }) L.Prop("beacon_" + i, "beacon.png", x, y, -59, 12, 8, "center", parallax: .4);
        L.Prop("window_rain", "window_rain.png", (WX0 + WX1) / 2, WY0, -41, 8, 14);
        L.Prop("arena_gate", "arena_gate.png", 21, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "arena_gate_idle.png");
        L.Prop("bar", "bar.png", 2.6, 0, -24, 4, 5); L.Prop("neon_wing", "neon_wing.png", 2.6, 4.1, -30, 12, 8); L.Prop("poster_1", "poster_1.png", 5.0, 3.0, -30); L.Prop("poster_2", "poster_2.png", 18.0, 3.9, -30); L.Prop("poster_3", "poster_3.png", .1, 3.6, -30);
        L.Prop("sofa", "sofa.png", 7.4, 0, -24); L.Prop("keytar_rack", "keytar_rack.png", 11.2, 0, -24); L.Prop("holo_table", "holo_table.png", 14.4, 0, -23, 8, 8); L.Prop("synth_stack", "synth_stack.png", 16.9, 0, -24, 8, 9); L.Prop("palm", "palm.png", 5.0, 0, -25);
        L.Prop("floor_lamp_l", "floor_lamp.png", 18.55, 0, -22, 8, 8); L.Prop("floor_lamp_r", "floor_lamp.png", 23.45, 0, -22, 8, 8);
        L.Prop("pendant_a", "pendant.png", 3.6, 9.2, -26, 6, 5, "top-center"); L.Prop("pendant_b", "pendant.png", 18.0, 9.2, -26, 6, 5, "top-center");
        L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", 24.5, -2.5, 20, flip: true);
        L.Platform("floor", 0, 0, 24, null); L.Platform("catwalk", 8, 2.5, 6, "walkway");
        L.Doc.spawns = new() { ["player"] = new(2, 0), ["gate"] = new(21, 0), ["gateTrigger"] = new(19.6, 0), ["exit"] = new(.6, 0) };
        L.Light(11.4, 5, "#C060E0", 8, .45); L.Light(2.6, 3.6, "#FF3DA5", 4, .5); L.Light(18.55, 2.2, "#8A7CFF", 3.2, .6); L.Light(23.45, 2.2, "#8A7CFF", 3.2, .6); L.Light(3.6, 7.6, "#C9B8FF", 3, .3); L.Light(21, 5.6, "#35E6FF", 3, .3);
        L.WriteJson(); return L;
    }

    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.92); double cx = 372, hz = 232; var r = Ramp("0A0B24 14123C 2A1A62 562484 9C2E94 E0489A FF7A8C");
        c.Shade(0, 0, c.Width, 415, (x, y) => Pick(r, Math.Pow(Math.Clamp(y / hz, 0, 1), 1.5) * .95 + (Fbm(x / 60.0, y / 14.0, 3) - .5) * .12, x, y));
        // Striped sun, half sunk behind the towers.
        const double R = 66, sy = 190; c.Ellipse(new(cx, sy), R, R, (u, v) => { int py = (int)(sy + v * R); return v > -.35 && Wrap(py, 9) < 1 + (v + .35) * 5 ? Rgba.Clear : Pick(Ramp("FFB08C FF86A0 FF62A8 F0409F B02C98"), (v + 1) * .5, (int)(cx + u * R), py, .5); });
        Glow(c, cx, sy, 190, 130, C("FF6AA0"), .3, 1);
        // Rain lid with a torn lower edge
        for (int x = 0; x < c.Width; x++) { double e = 62 + Fbm(x / 60.0, 3, 21, 4) * 58; for (int y = 0; y < e; y++) c.Set(x, y, e - y < 2 ? C("6A2C8C") : e - y < 5 ? C("3A1E68") : Pick(Ramp("0A0B24 120F36 1C1650 2C1C66"), .1 + (1 - (e - y) / 90) * .5 + (Fbm(x / 40.0, y / 13.0, 22, 3) - .5) * .7, x, y)); }
        return c;
    }

    static PixelCanvas Far(Location L)
    {
        var c = L.NewLayer(.7); var m = Ramp("160F42 201553 2E1C6C C04A9E"); int x = -6, i = 0;
        while (x < c.Width) { int w = 16 + (int)(Hash(i, 1, 41) * 26); double mid = Math.Abs(x + w / 2.0 - 366) / 90; int h = (int)(96 + Hash(i, 2, 41) * 50 + Math.Min(1, mid * mid) * 44); Neon.Tower(c, x, w, 336 - h, 415, m, i, .5, 4, 5, 2, 2, i % 4, Ramp("7A52C8 C44AA8 F08AC0 9A8CF0")); if (i % 3 == 0) c.Rect(x + w / 2, 336 - h - 16, 1, 18, m[1]); x += w + (int)(Hash(i, 3, 41) * 5) - 2; i++; }
        return c;
    }

    static PixelCanvas Mid(Location L)
    {
        var c = L.NewLayer(.4); var m = Ramp("0A0A26 0E0D30 171444 4A3A9A");
        foreach (var (x, w, h, r) in new[] { (170, 62, 192, 2), (240, 44, 150, 1), (296, 34, 118, 0), (436, 50, 200, 3), (492, 66, 156, 0), (120, 48, 170, 0), (566, 60, 184, 2), (640, 70, 140, 1), (20, 90, 160, 0), (720, 80, 170, 1) }) Neon.Tower(c, x, w, 336 - h, 415, m, x, .42, 6, 7, 3, 3, r, Ramp("4C389A 6A4BC8 A03C90 5A6AC0"));
        c.Rect(210, 122, 1, 22, m[2]); c.Rect(461, 118, 1, 20, m[2]); return c;
    }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int X(double w) => Location.X(w); int Y(double w) => Location.Y(w); int x0 = X(WX0), x1 = X(WX1), y0 = Y(WY1), y1 = Y(WY0), W = c.Width; const int ch = 58;
        var wall = Ramp("0A0A22 11102E 19173E 242152 352F70");
        c.Shade(0, 0, W, Y(0), (x, y) => { int a = x % 48, b = (y + 8) % 64; double n = (Noise(x / 30.0, y / 40.0, 4) - .5) * .2; return a == 0 || b == 0 ? wall[0] : a == 1 || b == 1 ? wall[3] : Pick(wall, .36 + n, x, y, .4); });
        // Three racing stripes run the wall and kink upward at the window.
        foreach (var (o, col) in new[] { (0, "8A2C84"), (7, "5B2BC4"), (14, "3C4AA8") }) { int sy = Y(4.7) + o; void Band(int a, int b, int y) => c.Rect(a, y, b - a, 4, C(col)); Band(0, X(5.1), sy); Band(X(17.6), X(18.2) - o, sy); for (int k = 0; k < 90; k++) c.Rect(X(18.2) - o + k, sy - k, 4, 4, C(col)); Band(X(18.2) - o + 90, W, sy - 90); }
        // Fluted dado: the calm band behind the fighters
        c.Shade(0, Y(1.9), W, Y(0) - 1, (x, y) => (x % 8) switch { 0 => C("0A0920"), 1 => C("231C50"), < 5 => C("18143C"), _ => C("120F30") }); c.Rect(0, Y(1.9) - 6, W, 8, Steel[2]); c.Rect(0, Y(1.9) - 6, W, 1, Steel[5]); c.Rect(0, Y(1.9) - 5, W, 1, Steel[3]); c.Rect(0, Y(1.9) + 2, W, 2, Steel[0]); c.Rect(0, Y(1.9) - 2, W, 2, C("9A3490")); c.Rect(0, Y(.22), W, 7, Steel[1]); c.Rect(0, Y(.22), W, 1, Steel[3]);
        // Panorama window, chamfered like a cassette deck.
        bool In(int x, int y, int g) { if (x < x0 - g || x >= x1 + g || y < y0 - g || y >= y1 + g) return false; int d = Math.Min(x - x0 + g, x1 - 1 + g - x) + (y - y0 + g); return d >= ch + g * .6; }
        for (int y = y0 - 16; y < y1 + 14; y++) for (int x = x0 - 16; x < x1 + 16; x++)
        {
            if (!c.Inside(x, y)) continue; if (In(x, y, 0)) { c.Erase(x, y); continue; }
            Rgba? q = In(x, y, 1) ? Steel[0] : In(x, y, 3) ? C("FF7AC4") : In(x, y, 4) ? C("A83290") : In(x, y, 5) ? Steel[0] : In(x, y, 6) ? Steel[6] : In(x, y, 9) ? Steel[4] : In(x, y, 11) ? Steel[3] : In(x, y, 12) ? Steel[1] : null; if (q is Rgba z) c.Px[y * W + x] = z;
        }
        foreach (double f in new[] { .27, .73 }) { int x = x0 + (int)((x1 - x0) * f); for (int y = y0; y < y1; y++) { c.Rect(x - 2, y, 5, 1, Steel[2]); c.Set(x - 2, y, Steel[4]); c.Set(x + 2, y, Steel[0]); } }
        for (int k = 0; k < 5; k++) { int gx = x0 + 30 + k * 70; for (int y = y0; y < y1; y++) for (int o = 0; o < (k % 2 == 0 ? 12 : 5); o++) { int x = gx + o + (y1 - y) / 2; if (x < x1 && In(x, y, 0) && c.Get(x, y).A == 0) c.Px[y * W + x] = C("C9B8FF").WithAlpha(16); } }
        // Ceiling: stepped cove with a hidden tube.
        c.Rect(0, 0, W, Y(9.05), C("08081C")); c.Rect(0, Y(9.05), W, 5, Steel[1]); c.Rect(0, Y(9.05) + 5, W, 1, Steel[4]); for (int x = 0; x < W; x++) { if (x % 96 < 82) { c.Rect(x, Y(9.05) + 7, 1, 2, C("B06AF0")); c.Set(x, Y(9.05) + 7, C("E4D0FF")); } }
        Glow(c, W / 2, Y(8.9), W * .8, 46, C("8A5CF0"), .4);
        foreach (double p in new[] { 5.35, 17.45 }) { int x = X(p); for (int k = -6; k <= 6; k++) c.Rect(x + k, Y(8.6), 1, Y(1.9) - 6 - Y(8.6), k == -6 ? Steel[5] : k < -2 ? Steel[3] : k < 3 ? Steel[2] : Steel[1]); for (int y = Y(8.4); y < Y(2.2); y += 32) { c.Rect(x - 6, y, 13, 2, Steel[0]); } }
        Glow(c, (x0 + x1) / 2.0, Y(4.6), 270, 180, C("E060C0"), .3); Glow(c, X(2.6), Y(4.6), 110, 90, C("FF5AB4"), .4); Glow(c, X(21), Y(3), 120, 130, C("7A8CFF"), .3); foreach (double p in new[] { 3.6, 18.0 }) Glow(c, X(p), Y(7.4), 90, 90, C("C9B8FF"), .4);
        return c;
    }

    static PixelCanvas Ground(Location L)
    {
        var c = new PixelCanvas(L.NewLayer(0).Width, 80); int W = c.Width;
        c.Shade(0, 0, W, 79, (x, y) =>
        {
            if (y == 0) return Lip; if (y == 1) return LipLow; if (y < 13) { int k = x % 64; double r = Math.Abs(x - 384) / 330.0, pk = Math.Max(0, .5 - r * .4) * (1 - y / 14.0); return k == 0 || y == 12 ? Steel[0] : k == 1 ? Steel[3] : Pick(Ramp("16153A 221E52 3E2A78 7A3A98 C04AA0"), .22 + pk + (Noise(x / 9.0, 2, 3) - .5) * .3, x, y, .7); } if (y < 16) return Ink;
            // Cut-away floor: cable trays and a sub floor with a sleeping light grid
            int b = x % 96; if (b < 6) return b == 0 ? Steel[3] : Steel[1]; if (y is 17 or 18) return Steel[2]; if (y is > 28 and < 36) return (x / 2 + y) % 6 < 2 ? Steel[2] : Steel[1]; if (y == 36) return Steel[0]; int gx = (b - 6) / 9, gy = (y - 42) / 9; if (y > 42 && (b - 6) % 9 is > 0 and < 8 && (y - 42) % 9 is > 0 and < 8) { double h = Hash(gx + x / 96 * 10, gy, 8); return h > .86 ? C("6A2C84") : h > .7 ? C("33268A") : C("131236"); } return C("0C0B24");
        }); return c;
    }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var d = Ramp("050510 0B0A1E 17143A 2E2460");
        c.Rect(0, 0, w, 40, d[0]); for (int x = 0; x < w; x += 1) if (x % 120 < 60) c.Set(x, 40, d[2]);
        for (int x = 0; x < w; x++) { int y = 392 + (x / 40 % 2) * 4; c.Rect(x, y, 1, 24, d[0]); c.Set(x, y, d[2]); }
        // Big palm fronds lean in from both corners.
        foreach (int s in new[] { 1, -1 }) { double bx = s == 1 ? -4 : w + 4; foreach (var (dx, dy, l) in new[] { (70, 30, 5), (58, 64, 5), (30, 88, 4) }) { Pt a = new(bx, 34), b = new(bx + s * dx, 34 + dy), m = new(bx + s * dx * .7, 34 + dy * .2); for (int k = 1; k <= 14; k++) { double t = k / 14.0; Pt p = a * ((1 - t) * (1 - t)) + m * (2 * t * (1 - t)) + b * (t * t); c.Limb(p, p + new Pt(s * 5, 17 - t * 8), 2.2, .5, d[0]); c.Limb(p, p + new Pt(s * 10, 4), 2, .5, d[0]); c.Rect((int)p.X, (int)p.Y - 1, 2, 1, d[2]); } } }
        return c;
    }

    static PixelCanvas WindowRain()
    {
        int w = (int)((WX1 - WX0) * 32), h = (int)((WY1 - WY0) * 32); var far = Rain(w, h, 60, 8, 16, .22, 5, C("B0A8F0"), 80);
        for (int i = 0; i < 8; i++) for (int k = 0; k < 30; k++) { int x = 6 + (int)(Hash(k, 1, 6) * (w - 12)), y = (int)((Hash(k, 2, 6) + (k % 3 == 0 ? i / 8.0 : 0)) % 1 * h); if (y < 60) continue; far.Set(i * w + x, y, C("E4D8FF").WithAlpha(120)); far.Set(i * w + x, y + 1, C("E4D8FF").WithAlpha(70)); if (k % 3 == 0) for (int j = 1; j < 9; j++) far.Set(i * w + x, y - j, C("C0B0FF").WithAlpha((byte)(60 - j * 6))); }
        for (int i = 0; i < 8; i++) for (int y = 0; y < 62; y++) for (int x = 0; x < w; x++) if (Math.Min(x, w - 1 - x) + y < 58) far.Erase(i * w + x, y); return far;
    }

    // ---------- furniture ----------
    static PixelCanvas Bar() => PixelCanvas.Strip(Frames(4, 96, 112, (c, i, t) =>
    {
        c.Rect(6, 4, 84, 60, Steel[1]); c.Rect(6, 4, 84, 1, Steel[4]); c.Rect(9, 7, 78, 54, C("1A1244")); c.Shade(9, 7, 86, 60, (x, y) => Pick(Ramp("1A1244 34206E 6A2C90"), 1 - Math.Abs((y - 7) % 27 - 24) / 20.0, x, y));
        foreach (int s in new[] { 31, 58 }) { c.Rect(9, s, 78, 3, Steel[3]); c.Rect(9, s, 78, 1, C("FF9AD2")); string[] g = { "3C8AB8", "B03A90", "6A4BC8", "8FA3C8", "3E4FB0", "D05A9E" }; for (int k = 0; k < 9; k++) { int x = 13 + k * 8, h = 9 + (int)(Hash(k, s, 3) * 8); var q = C(g[(int)(Hash(k, s, 4) * 6)]); c.Rect(x, s - h, 5, h, q); c.Rect(x, s - h, 1, h, Rgba.Lerp(q, Ice, .5)); c.Rect(x + 1, s - h - 4, 2, 4, Rgba.Lerp(q, Dark, .3)); if ((k + i) % 7 == 0) c.Set(x + 1, s - h + 2, Ice); } }
        c.Rect(2, 70, 92, 5, Steel[4]); c.Rect(2, 70, 92, 1, Steel[6]); c.Rect(2, 75, 92, 2, Steel[1]); c.Rect(6, 77, 84, 34, C("1C1648")); for (int x = 6; x < 90; x += 7) { c.Rect(x, 77, 1, 34, C("0E0C2C")); c.Rect(x + 1, 77, 1, 34, C("2E2468")); } c.Rect(6, 104, 84, 2, C("C23A92")); c.Rect(6, 109, 84, 2, Steel[0]);
        c.Poly(new Pt[] { new(22, 60), new(34, 60), new(28, 66) }, C("D05A9E")); c.Rect(27, 65, 2, 4, Steel[5]); c.Rect(24, 69, 8, 1, Steel[5]); c.Rect(62, 62, 6, 8, C("5E86D8")); c.Rect(62, 62, 6, 2, Ice); c.Outline(Ink);
    }));

    static PixelCanvas Sofa()
    {
        var c = new PixelCanvas(116, 50); var m = Ramp("2A1A4C 45265E 6A3478 95488E C878AC");
        c.Rect(8, 8, 100, 26, m[2]); for (int k = 0; k < 4; k++) { c.Rect(8 + k * 25, 8, 25, 2, m[4]); c.Rect(8 + k * 25, 10, 25, 3, m[3]); c.Rect(8 + k * 25, 8, 1, 26, m[0]); for (int j = 1; j < 3; j++) c.Rect(9 + k * 25, 9 + j * 8, 24, 1, m[1]); }
        c.Rect(8, 28, 100, 9, m[3]); c.Rect(8, 28, 100, 2, m[4]); c.Rect(58, 28, 1, 9, m[1]); c.Rect(6, 37, 104, 6, m[1]); foreach (int x in new[] { 3, 104 }) { Box(c, x, 18, 9, 25, m, 3); c.Rect(x, 18, 9, 2, m[4]); } c.Rect(6, 43, 104, 2, Steel[5]); foreach (int x in new[] { 10, 102 }) c.Rect(x, 45, 3, 5, Steel[4]);
        c.Poly(new Pt[] { new(20, 28), new(24, 14), new(38, 17), new(34, 30) }, C("35488E")); c.Line(new(24, 14), new(38, 17), C("6A86D0")); c.Poly(new Pt[] { new(80, 29), new(77, 16), new(90, 14), new(94, 28) }, C("1E1A50")); c.Line(new(79, 20), new(91, 18), C("C23A92")); c.Outline(Ink); return c;
    }

    static PixelCanvas Rack()
    {
        var c = new PixelCanvas(104, 84); c.Rect(4, 76, 96, 5, Steel[2]); c.Rect(4, 76, 96, 1, Steel[5]); foreach (int x in new[] { 6, 94 }) { c.Rect(x, 20, 4, 60, Steel[2]); c.Rect(x, 20, 1, 60, Steel[5]); } c.Rect(6, 26, 92, 3, Steel[2]); c.Rect(6, 26, 92, 1, Steel[5]);
        void Keytar(int x, Rgba a, Rgba b, Rgba hi) { Pt P(double u, double v) => new Pt(x, 46) + new Pt(u, v).Rotate(14); c.Poly(new[] { P(-3, -40), P(3, -40), P(4, -6), P(-4, -6) }, b); for (int k = 0; k < 5; k++) c.Line(P(-2, -36 + k * 6), P(2, -36 + k * 6), hi); c.Poly(new[] { P(-5, -8), P(9, -4), P(12, 30), P(2, 34), P(-10, 28), P(-9, 0) }, (px, py) => px < x - 4 ? hi : a); c.Poly(new[] { P(1, -2), P(8, 0), P(9, 26), P(2, 28) }, C("DCDCFA")); for (int k = 0; k < 7; k++) { c.Line(P(1, 1 + k * 4), P(8, 2 + k * 3.7), C("565A92")); if (k % 3 != 2) c.Line(P(1, 3 + k * 4), P(5, 3.6 + k * 3.8), Ink); } }
        Keytar(24, C("7A2C84"), C("4A2068"), C("D05AAC")); Keytar(52, C("2C4A98"), C("1E2A68"), C("6A9AE0")); Keytar(80, C("5A6488"), C("343A62"), C("B4C0E0")); c.Outline(Ink); return c;
    }

    static PixelCanvas Synths() => PixelCanvas.Strip(Frames(8, 76, 112, (c, i, t) =>
    {
        // Modular wall on top, two keyboards on a chrome A-frame
        Box(c, 6, 4, 64, 46, Steel, 2); c.Rect(9, 7, 58, 40, C("100F2E")); for (int r = 0; r < 2; r++) for (int k = 0; k < 7; k++) { c.Rect(11 + k * 8, 9 + r * 6, 5, 4, Steel[3]); c.Set(13 + k * 8, 9 + r * 6, Steel[6]); }
        for (int b = 0; b < 9; b++) { int q = 1 + (int)(5.9 * Math.Abs(Math.Sin(b * 1.3 + t * Math.PI * (1 + b % 2)))); for (int s = 0; s < 6; s++) c.Rect(12 + b * 6, 43 - s * 4, 4, 2, s >= q ? C("1E1A4C") : s > 3 ? C("FF6AB8") : s > 1 ? C("9A4AD8") : C("5A78E0")); }
        foreach (int s in new[] { -1, 1 }) c.Limb(new(38 - s * 26, 110), new(38 + s * 20, 52), 1.8, 1.8, Steel[4]);
        foreach (int y in new[] { 58, 80 }) { Box(c, 2, y, 72, 13, Steel, 2); c.Rect(2, y, 72, 1, Steel[5]); c.Rect(6, y + 2, 20, 2, C((i + y) % 4 < 2 ? "FF6AB8" : "7A2C84")); c.Rect(30, y + 2, 12, 2, C("6A9AE0")); c.Rect(5, y + 6, 66, 6, C("C9CCEE")); for (int k = 0; k < 16; k++) { c.Rect(5 + k * 4, y + 6, 1, 6, C("565A92")); if (k % 7 is 0 or 1 or 3 or 4 or 5) c.Rect(7 + k * 4, y + 6, 3, 3, Ink); } int p = (i * 5 + y) % 16; c.Rect(6 + p * 4, y + 9, 3, 3, C("E88AC8")); }
        c.Outline(Ink);
    }));

    static PixelCanvas Holo() => PixelCanvas.Strip(Frames(8, 72, 80, (c, i, t) =>
    {
        c.Ellipse(new(36, 63), 24, 5, Steel[2]); c.Ellipse(new(36, 61), 24, 5, Steel[4]); c.Ellipse(new(36, 61), 20, 3.4, C("1C1650")); c.Poly(new Pt[] { new(31, 66), new(41, 66), new(39, 75), new(33, 75) }, Steel[3]); c.Ellipse(new(36, 76), 13, 3, Steel[2]); c.Outline(Ink); c.Ellipse(new(36, 61), 9, 2, C("8A7CFF"));
        double k = Math.Cos(t * Tau), a = Math.Abs(k) < .18 ? .18 : Math.Abs(k); var h = new PixelCanvas(72, 80); foreach (var (p, q) in Hawk(0, 0, 17)) Tube(h, new[] { (new Pt(36 + p.X * a, 34 + p.Y), new Pt(36 + q.X * a, 34 + q.Y)) }, .8, C("A8DCF8"), C("5AA8E0"), C("5B6BE0"), 0, 0);
        for (int y = 0; y < 60; y++) for (int x = 0; x < 72; x++) { if (h.Get(x, y).A > 0 && y % 3 != 0) c.Set(x, y, h.Get(x, y).WithAlpha(215)); else if (y > 12 && Math.Abs(x - 36) < 6 + (60 - y) * .42 && PixelCanvas.Bayer(x, y) < .2 && c.Get(x, y).A == 0) c.Set(x, y, C("7A7CFF").WithAlpha(60)); }
    }));

    static PixelCanvas Lamp() => PixelCanvas.Strip(Frames(8, 56, 96, (c, i, t) =>
    {
        c.Rect(18, 88, 20, 6, Steel[3]); c.Rect(18, 88, 20, 1, Steel[6]); c.Rect(21, 18, 14, 70, Steel[1]); c.Rect(21, 18, 1, 70, Steel[5]); c.Rect(34, 18, 1, 70, Steel[3]); c.Rect(19, 14, 18, 5, Steel[4]); c.Rect(19, 14, 18, 1, Steel[6]);
        int on = 5 + (int)Math.Round(4 * Math.Sin(t * Tau) + 2 * Math.Sin(t * 2 * Tau + 1)); for (int s = 0; s < 13; s++) { bool l = s < on; int y = 83 - s * 5; c.Rect(24, y, 8, 3, l ? C(s > 8 ? "FF6AB8" : s > 4 ? "A85AE0" : "6A78E8") : C("1E1A4C")); if (l) c.Rect(24, y, 8, 1, C(s > 8 ? "FFC8E8" : "C0B4FF")); }
        c.Outline(Ink); Halo(c, 28, 56, 27, C("8A6CFF"), 50);
    }));

    static PixelCanvas Pendant() => PixelCanvas.Strip(Frames(6, 64, 76, (c, i, t) =>
    {
        c.Rect(31, 0, 2, 26, Steel[2]); c.Ellipse(new(32, 40), 13, 13, (u, v) => { double d = u * .6 + v; return d < -.7 ? Steel[6] : d < -.3 ? Steel[5] : d < .1 ? Steel[4] : d < .5 ? Steel[2] : Steel[1]; }); c.Rect(19, 40, 26, 3, C("1A1244")); int g = 19 + (int)(t * 26); for (int x = 19; x < 45; x++) c.Rect(x, 41, 1, 1, Math.Abs(x - g) < 4 ? Ice : C("E060B0")); c.Ellipse(new(32, 53), 6, 2, C("E4D8FF")); c.Outline(Ink); Halo(c, 32, 54, 22, C("B8A0FF"), 60);
    }));

    static PixelCanvas Palm()
    {
        var c = new PixelCanvas(84, 128); var g = Ramp("10224A 1C3E68 2E6488 5A8CB0"); Pt top = new(42, 46); c.Limb(new(42, 104), top, 2.6, 2, (t, s) => ((int)(t * 18)) % 2 == 0 ? C("45265E") : C("2E1A48"));
        foreach (var (dx, dy) in new[] { (-30, 26), (30, 26), (-37, 4), (37, 4), (-27, -18), (27, -18), (-8, -32), (10, -30) }) for (int k = 1; k <= 11; k++) { 
            Pt F(double t) => top + new Pt(dx * t, dy * t * t - 12 * Math.Sin(t * Math.PI)); double t = k / 11.0; Pt p = F(t), q = F(t - 1 / 11.0); foreach (double e in new[] { 0, .5 }) { Pt o = q + (p - q) * e; double l = 9 - t * 5; c.Line(o, o + new Pt(Math.Sign(dx) * l * .7 + dx * .02, l * .75), g[1]); c.Line(o + new Pt(1, 0), o + new Pt(Math.Sign(dx) * l * .2, l), g[0]); } c.Limb(q, p, 1.3 - t * .5, 1.2 - t * .5, g[dx < 0 ? 3 : 2]);
        }
        c.Poly(new Pt[] { new(28, 102), new(56, 102), new(52, 127), new(32, 127) }, (x, y) => x < 32 ? Steel[5] : x < 40 ? Steel[4] : x < 48 ? Steel[2] : Steel[1]); c.Rect(28, 106, 28, 2, C("C23A92")); c.Rect(27, 101, 30, 2, Steel[5]); c.Outline(Ink); return c;
    }

    static PixelCanvas WingSign() => PixelCanvas.Strip(Frames(12, 128, 88, (c, i, t) =>
    {
        bool dip = i is 7; Tube(c, Hawk(64, 44, 32), 1.3, dip ? C("8A5A9A") : C("FFE4F6"), dip ? C("5A2C70") : C("FF5AB4"), C("C02E9C"), dip ? 0 : 7, 90); Tube(c, Path((8, 82), (120, 82)), 1.2, C("D8D0FF"), C("8A6CF0"), C("5B2BC4"), 5, 90);
    }));

    static PixelCanvas Poster(int k)
    {
        var c = new PixelCanvas(46, 64); Box(c, 1, 1, 44, 62, Steel, 3); int W = 40, H = 58; var v = new PixelCanvas(W, H); v.Shade(0, 0, W, H, (x, y) => Pick(Ramp(k == 0 ? "1A1450 5A2490 C03A98" : k == 1 ? "101038 1E2A6E 3A5AB0" : "240F44 5A1E70 8A2C84"), y / 58.0, x, y));
        if (k == 0) { v.Ellipse(new(20, 26), 13, 13, (a, b) => b > 0 && (int)(26 + b * 13) % 4 == 0 ? Rgba.Clear : C("F080A8")); v.Rect(0, 40, W, 18, C("140F40")); for (int q = -4; q <= 4; q++) v.Line(new(20 + q * 3, 40), new(20 + q * 13, 58), C("8A3AC0")); foreach (int y in new[] { 40, 43, 48, 55 }) v.Rect(0, y, W, 1, C("C04AB0")); }
        if (k == 1) Head(v, 20, 33, 15, .1, .95); if (k == 2) { for (int q = 0; q < 6; q++) v.Limb(new(6 + q * 2, 44 - q * 2), new(34, 6 + q * 8), 2.4, .6, C(q % 2 == 0 ? "FF7AC0" : "8A9CF0")); }
        for (int x = 5; x < 35; x++) v.Rect(x, 51, 1, x % 4 == 3 ? 0 : 1 + (int)(4 * Hash(x / 4, k, 5)), C("E4E0FF")); c.Blit(v, 3, 3); return c;
    }

    // ---------- the elevator ----------
    /// <summary>Chrome lift doors. The neon hawk flickers on, the floor lights climb, then he splits down the middle.</summary>
    static PixelCanvas Gate(bool idle = false) => PixelCanvas.Strip(Frames(idle ? 8 : 12, 128, 192, (c, i, t) =>
    {
        double ring = idle ? t : (i / 8.0) % 1; if (!idle && i == 11) ring = 7 / 8.0; if (idle) i = 11; const int g = 192, l = 22, r = 106, top = 48; int[] ow = { 42, 42, 42, 42, 42, 37, 29, 20, 13, 9, 8, 8 }; int dw = ow[i]; double[] pw = { .12, .55, .2, .8, 1, 1, 1, 1, 1, 1, 1, 1 }; double lit = pw[i];
        bool In(int x, int y) => x >= l && x < r && y >= top && y < g && Math.Min(x - l, r - 1 - x) + (y - top) >= 16;
        // Shaft of light: square rings rushing towards the player
        c.Shade(l, top, r - 1, g - 1, (x, y) =>
        {
            if (!In(x, y)) return Rgba.Clear; double u = (x + .5 - 64) / 42, v = (y - 122) / 70.0; if (y > 170 && y > 178 - Math.Abs(x + .5 - 64) * .1) { return (y - 170) % 5 == 0 ? C("8A7CFF") : Pick(Ramp("1C1650 3A2A94 6A5AD8"), 1 - Math.Abs(u), x, y); }
            double d = Math.Max(Math.Abs(u), Math.Abs(v)), z = Math.Log(Math.Max(.06, d)) * 2.2 - ring, f = z - Math.Floor(z), diag = Math.Abs(Math.Abs(u) - Math.Abs(v)); double tone = .98 - d * .72 + (f < .16 ? .24 : 0) - (diag < .05 ? .12 : 0); return Pick(Beam, tone, x, y, .7);
        });
        // Leaves slide into the frame, each with half a hawk
        foreach (int s in new[] { -1, 1 })
        {
            var d = new PixelCanvas(42, g); d.Shade(0, top, 41, g - 1, (x, y) =>
            {
                int e = s < 0 ? 41 - x : x; if (e == 0) return i > 3 ? Ice : Steel[0]; if (e == 1) return Steel[6]; if (y is 150 or 72) return Steel[0]; if (y is 151 or 73) return Steel[5];
                double sheen = .42 + .3 * Math.Sin((x + (s < 0 ? 0 : 42)) * .11 + y * .05) + (Hash(x, 1, 3) - .5) * .12; return Pick(new[] { Steel[1], Steel[2], Steel[3], Steel[4] }, sheen, x, y, .5);
            });
            Rgba Q(string a) => Rgba.Lerp(Steel[1], C(a), lit); Tube(d, Hawk(s < 0 ? 42 : 0, 112, 25, s), 1.5, Q("F0FDFF"), Q("35E6FF"), C("2C7AD8"), lit > .5 ? 7 : 0, (int)(120 * lit));
            for (int y = top; y < g; y++) for (int x = 0; x < dw; x++) { int sx = s < 0 ? 42 - dw + x : x, px = s < 0 ? l + x : r - dw + x; if (In(px, y)) c.Set(px, y, d.Get(sx, y)); }
        }
        // Stepped chrome frame
        c.Shade(0, 14, 127, g - 1, (x, y) =>
        {
            if (In(x, y)) return Rgba.Clear; int e = Math.Min(x, 127 - x), k = y < 26 ? 24 : y < 38 ? 14 : 5; if (e < k || e == k && y < 14) return Rgba.Clear; if (e == k || y is 14 or 26 or 38 && e < (y == 14 ? 64 : y == 26 ? 24 : 14)) return Steel[6];
            int inner = Math.Max(Math.Max(l - x, x - r + 1), Math.Max(top - y, 16 - Math.Min(x - l, r - 1 - x) - (y - top))); if (inner <= 1) return Steel[0]; if (inner <= 3) return i > 0 ? Rgba.Lerp(C("5A2468"), inner == 2 ? C("FFB4E0") : C("FF3DA5"), lit) : C("3A1C50"); if (inner == 4) return Steel[0];
            int q = (e + 2) % 6; return e < 14 && y > 40 ? (q == 0 ? Steel[1] : q < 3 ? Steel[4] : Steel[3]) : Pick(new[] { Steel[2], Steel[3], Steel[4] }, .8 - (y - 14) / 60.0, x, y, .6);
        });
        // Floor indicator: climbs as the doors wake up; a chrome hawk mask above it
        c.Rect(38, 34, 52, 9, Ink); for (int k = 0; k < 9; k++) { bool on = k < (i == 0 ? 1 : i * 2) || i >= 5; bool chase = i == 11 && k == (int)(ring * 9); c.Rect(41 + k * 5 + (k > 3 ? 1 : 0), 37, 3, 3, chase ? Ice : on ? C(k == 8 ? "FF7AC4" : "9A86FF") : C("241C54")); }
        c.Poly(new Pt[] { new(64, 32), new(50, 20), new(36, 8), new(52, 12), new(58, 4), new(64, 0), new(70, 4), new(76, 12), new(92, 8), new(78, 20) }, (x, y) => x < 64 ? (y < 12 ? Steel[6] : Steel[5]) : y < 12 ? Steel[4] : Steel[3]); c.Poly(new Pt[] { new(52, 14), new(76, 14), new(72, 20), new(56, 20) }, Rgba.Lerp(Steel[0], C("FF5AB4"), lit)); if (lit > .5) c.Rect(56, 15, 16, 1, C("FFD0EC")); c.Poly(new Pt[] { new(60, 21), new(68, 21), new(64, 31) }, Steel[6]);
        foreach (int x in new[] { 0, 104 }) { Box(c, x, g - 12, 24, 12, Steel, 3); c.Rect(x, g - 12, 24, 1, Steel[6]); }
        c.Outline(Ink);
        if (i >= 5) { double k = Math.Min(1, (i - 4) / 4.0); for (int y = 44; y < g; y++) for (int x = 0; x < 128; x++) if (!In(x, y) && c.Get(x, y).A == 255 && Math.Abs(x + .5 - 64) < 42 + 13 * k) c.Px[y * 128 + x] = Rgba.Lerp(c.Get(x, y), C("8AB8FF"), .24 * k); }
    }));
}

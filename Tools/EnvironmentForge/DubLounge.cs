using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Dub;
namespace EnvironmentForge;

/// <summary>Featherlight Festival: the lounge of Bass Peacock. A moon gate opens on a pool that mirrors the festival grounds; his turntables stand above the bar floor.</summary>
public static class DubLounge
{
    const double GX = 11, GY = 4.85, GR = 4.3, Sill = .92, Shore = 3.25;   // moon gate; Shore: far edge of the pool

    public static Location Build(string root)
    {
        var L = new Location(root, "dub_lounge", "Featherlight Festival", 24); PixelCanvas sky = SkyLayer(L), far = Grounds(L), mid = Pool(L, sky, far), near = Wall(L);
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Floor(Rust.Behind(12, (sky, .92), (far, .7), (mid, .4), (near, 0)), 1.0, .62, 7, false, 17.1)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("petal_wheel.png", PetalWheel()); L.Prop("petal_wheel", "petal_wheel.png", At(8.2, .7), 5.35, -79, 16, 5, "center", parallax: .7);
        L.Save("balloons_far.png", Balloons(120, 150, 4, .82, (24, 60, 12, .1), (54, 34, 16, .55), (88, 62, 13, .8))); L.Prop("balloons_far", "balloons_far.png", At(13.7, .55), 4.1, -70, 16, 5, parallax: .55);
        L.Save("glints.png", Glints()); L.Prop("glints", "glints.png", 11.2, 1.0, -55, 16, 7, parallax: .4);
        L.Save("lotus.png", Lotus()); foreach (var (x, y, i) in new[] { (8.7, 1.32, 0), (13.2, 1.18, 1), (11.3, 1.9, 2) }) L.Prop("lotus_" + i, "lotus.png", x, y, -54, 16, 5, parallax: .3, flip: i == 1);
        L.Save("arena_gate.png", Gate()); L.Save("arena_gate_idle.png", Gate(true)); L.Prop("arena_gate", "arena_gate.png", 21, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "arena_gate_idle.png");
        L.Save("pad.png", Pad()); L.Prop("pad_try", "pad.png", 17.1, 0, -3, 4, 12, loop: false, autoplay: false);
        L.Save("feather_fan.png", LedFan(256, 150, 7, 62, 112, 15)); L.Prop("feather_fan", "feather_fan.png", 3.3, 2.75, -30, 16, 6); L.Save("feather_small.png", LedFan(150, 96, 5, 48, 70, 11)); L.Prop("feather_small", "feather_small.png", 17.1, 4.35, -30, 16, 5);
        L.Save("sofa.png", Sofa(168, 1)); L.Prop("sofa", "sofa.png", 3.3, 0, -24); L.Save("table.png", Table()); L.Prop("table", "table.png", 6.35, 0, -23, 16, 6); L.Save("pouf.png", Sofa(76, 2)); L.Prop("pouf", "pouf.png", 15.15, 0, -24);
        L.Save("decks.png", Decks()); L.Prop("decks", "decks.png", 11, 2.5, -11, 16, 10); L.Save("booth_legs.png", BoothLegs()); L.Prop("booth_legs", "booth_legs.png", 11, 0, -12);
        L.Save("lamp.png", Lamp(180, 220, 16, 24, 17, 6, .2, 88, C("8FE0DC"))); L.Prop("lamp_l", "lamp.png", 6.2, 9.6, -13, 24, 4, "top-center"); L.Save("lamp_violet.png", Lamp(180, 220, 10, 24, 15, 4, .2, 96, C("B48CFF"))); L.Prop("lamp_r", "lamp_violet.png", 15.9, 9.6, -13, 24, 3.5, "top-center", flip: true);
        L.Save("tulip.png", Tulip()); L.Prop("tulip_a", "tulip.png", 1.6, 9.9, -28, 16, 5, "top-center"); L.Prop("tulip_b", "tulip.png", 18.35, 9.9, -28, 16, 4, "top-center"); L.Prop("tulip_c", "tulip.png", 23.3, 9.9, -28, 16, 5, "top-center");
        L.Save("balloons.png", Balloons(110, 170, 9, 1, (30, 48, 17, .02), (66, 26, 20, .42), (84, 70, 15, .7))); L.Prop("balloons", "balloons.png", 7.15, 3.75, -14, 16, 6, parallax: 0);
        L.Save("motes.png", Rust.Dust(224, 160, 20, 3, C("BFF5EA"))); L.Prop("motes", "motes.png", 11, 3.6, -15, 24, 4);
        L.Save("edge_wall.png", EdgePost()); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", 24.5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(0); L.Slices("booth", a, b, d); L.Platform("floor", 0, 0, 24, null); L.Platform("catwalk", 8, 2.5, 6, "booth");
        L.Doc.spawns = new() { ["player"] = new(2, 0), ["gate"] = new(21, 0), ["gateTrigger"] = new(19.6, 0), ["exit"] = new(.6, 0) };
        L.Light(11, 5.4, "#4FB8C4", 8, .4); L.Light(3.3, 4.8, "#5FE0B4", 4.5, .45); L.Light(17.1, 5.4, "#9A6CFF", 4, .4); L.Light(21, 3.4, "#7FE8E0", 4, .45); L.Light(11, 3.4, "#F2C66C", 3, .35);
        L.WriteJson(); return L;
    }
    static double At(double x, double p) => x - 2 * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;

    static PixelCanvas SkyLayer(Location L) { var c = L.NewLayer(.92); Dub.Sky(c, Ramp("0A0920 12123A 1A2258 1B3F78 1C6690 2A968F 6CC8A8 C8E8C0"), Y(Shore), 4, .9, .3); Glow(c, Px(14.4, .92), Y(Shore), 230, 90, C("BDF0D0"), .4, 1); return c; }

    /// <summary>Round hills with shell tents, lamp flowers and strings of light.</summary>
    static PixelCanvas Grounds(Location L)
    {
        var c = L.NewLayer(.7); int w = c.Width, hz = Y(Shore); Rgba[] hill; hill = Ramp("0F1434 16224C 1E3661 2C5878");
        double H(int x, int r) => r == 0 ? 18 + 16 * Math.Sin(x / 74.0 + 1) + 7 * Math.Sin(x / 31.0) : 9 + 9 * Math.Sin(x / 58.0 + 4) + 4 * Math.Sin(x / 22.0 + 2);
        void Hill(int r) { for (int x = 0; x < w; x++) { int top = hz - (int)H(x, r); for (int y = top; y < 416; y++) c.Set(x, y, y - top < 1 ? hill[3] : Pick(hill, (r == 0 ? .5 : .24) - (y - top) / 90.0, x, y, .8)); } }
        void Tent(double wx, double r, Rgba[] m, double hue) { double cx = Px(wx, .7), by = hz - H((int)cx, 0) + 7; for (int k = -3; k <= 3; k++) Petal(c, new(cx + k * r * .1, by), k * 24, r * (1.12 - Math.Abs(k) * .1), r * .36, m, .34 + (k + 3) * .025, k + 9, Irid(hue + k * .04, .62)); c.Ellipse(new(cx, by - r * .16), r * .17, r * .24, (u, v) => Rgba.Lerp(C("E8A850"), C("FFF4CF"), .75 - Math.Abs(u) * .8)); Glow(c, cx, by - r * .2, r * 1.2, r * .9, C("FFD890"), .35, 1); }
        void Bloom(double wx, double h, double r, double hue) { double cx = Px(wx, .7), by = hz - H((int)cx, 0) + 5; for (int j = 0; j < h; j++) c.Rect((int)(cx + Math.Sin(j / h * 2.4) * 4), (int)(by - j), 2, 1, hill[3]); double ty = by - h, tx = cx + Math.Sin(2.4) * 4; for (int k = 0; k < 13; k++) { double a = k * Tau / 13; c.Line(new(tx, ty), new(tx + Math.Cos(a) * r, ty + Math.Sin(a) * r), Irid(hue, .3)); } Glow(c, tx, ty, r * 2.4, r * 2.4, Irid(hue, .6), .5, 1); for (int k = 0; k < 13; k++) { double a = k * Tau / 13; Led(c, tx + Math.Cos(a) * r, ty + Math.Sin(a) * r, Irid(hue + k * .02, .6), .9); } c.Ellipse(new(tx, ty), 3, 3, Pearl); }
        Hill(0); Tent(14.6, 44, Violet, .55); Tent(5.4, 27, Teal, .3); Tent(17.5, 24, Teal, .05); Bloom(10.7, 58, 11, .62); Bloom(12.1, 36, 7, .1); Bloom(17.0, 54, 9, .4); Bloom(6.7, 44, 8, .2); Hill(1);
        // strings of lamps
        foreach (var (a, b, s, y) in new[] { (4.0, 8.4, 14, 4.45), (8.4, 12.8, 16, 4.5), (12.8, 17.4, 13, 4.55), (17.4, 20.0, 9, 4.4) }) { int x0 = (int)Px(a, .7), x1 = (int)Px(b, .7); c.Rect(x0, Y(y), 1, hz - Y(y), hill[3]); for (int x = x0; x <= x1; x++) { double t = (x - x0) / (double)(x1 - x0); int yy = Y(y) + (int)(4 * t * (1 - t) * s); c.Set(x, yy, hill[2]); if ((x - x0) % 9 == 4) { c.Rect(x, yy + 1, 2, 2, C("FFDC9A")); c.Set(x, yy + 3, C("8E6426")); } } }
        for (int k = 0; k < 90; k++) { int x = (int)(Hash(k, 1, 8) * w), y = hz - (int)(Hash(k, 2, 8) * H(x, 1)) + 2; c.Set(x, y, Rgba.Lerp(hill[2], new[] { C("FFDC9A"), Aqua, Ultra }[k % 3], .75)); } return c;
    }

    /// <summary>The pool: a true mirror of sky and grounds, broken by long ripples, with a pale tiled rim.</summary>
    static PixelCanvas Pool(Location L, PixelCanvas sky, PixelCanvas far)
    {
        var c = L.NewLayer(.4); int w = c.Width, hz = Y(Shore), end = Y(.7); var all = Rust.Behind(12, (sky, .92), (far, .7), (c, .4));
        c.Shade(0, hz, w, 415, (x, y) =>
        {
            double d = y - hz; if (d < 3) return d < 1 ? C("8FC9BE") : C("2A4A66"); if (y >= end) return Shell[1]; double wob = Math.Sin(y * .55 + Math.Sin(x * .02) * 2) * (1 + d * .06) + (Noise(x / 30.0, y / 2.0, 5) - .5) * d * .16; var p = all.Get(Math.Clamp((int)(x + wob), 0, w - 1), Math.Max(0, (int)(hz - 3 - d * 1.75))); double k = d / (end - hz); bool line = Noise(x / 24.0, y / 1.3, 9) > .74 - k * .06; p = Rgba.Lerp(p, C("0C2038"), .22 + k * .3); return line ? Rgba.Lerp(p, C("5FBEC0"), .3) : p;
        }); return c;
    }

    static double Moon(double x, double y) => Math.Sqrt(Math.Pow(x + .5 - X(GX), 2) + Math.Pow(y + .5 - Y(GY), 2)) / 32;

    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); c.Shade(0, 0, w, fy, (x, y) => Scales(x, y, 46, Ramp("0A0A1E 0F1430 142045 182E56 1D4268 236078"), .4, 3, 0));
        Glow(c, X(3.3), Y(4.8), 150, 140, C("2FB79C"), .42, 1); Glow(c, X(17.1), Y(5.4), 110, 110, C("8A5CF0"), .4, 1); Glow(c, X(GX), Y(GY), 205, 200, C("3FA8B8"), .3, 1); Glow(c, X(21), Y(3), 130, 150, C("6A5CE0"), .3, 1);
        // Cornice: a row of round lamps in gold cups
        c.Shade(0, 0, w, Y(9.35), (x, y) => Pick(Shell, .16 + y / 200.0, x, y, .5)); c.Rect(0, Y(9.35), w, 2, Gold[4]); c.Rect(0, Y(9.35) + 2, w, 2, Gold[2]); for (int x = 14; x < w; x += 28) { c.Ellipse(new(x, Y(9.35) + 4), 9, 7, (u, v) => v < 0 ? Rgba.Clear : Math.Sqrt(u * u + v * v) > .72 ? Gold[3] : Teal[2]); Led(c, x - 1, Y(9.35) + 6, Hash(x, 1, 4) > .5 ? C("9FF0E4") : C("C8A8FF"), .85); }
        // Moon gate: hole, light ring, gold rim, petals all around
        for (int k = 0; k < 40; k++) { double a = k * 9 + 4.5; Pt d = new Pt(0, -1).Rotate(a), p = new Pt(X(GX), Y(GY)) + d * (GR * 32 + 5); if (p.Y < Y(.9)) Petal(c, p, a, 25, 11, Teal, .3 + .08 * (k % 2), k, k % 2 == 0 ? Gold[3] : Teal[5]); }
        for (int y = 0; y < Y(Sill); y++) for (int x = X(GX - 5); x < X(GX + 5); x++) { double d = Moon(x, y); if (d < GR) c.Erase(x, y); else if (d < GR + .32) { double e = (d - GR) * 32, up = (Y(GY) - y) / (GR * 32); Put(c, x, y, e < 1 ? Shell[1] : e < 3 ? Rgba.Lerp(C("8FF2E4"), C("2F8F9C"), Math.Clamp(.55 - up * .6, 0, 1)) : e < 4 ? Shell[1] : e < 9 ? Pick(Gold, .62 + up * .24 - (e - 4) * .05, x, y, .4) : Gold[1]); } }
        for (int k = 0; k < 44; k++) { double a = k * Tau / 44; double y = Y(GY) - Math.Cos(a) * (GR * 32 + 6.5); if (y < Y(4)) Led(c, X(GX) + Math.Sin(a) * (GR * 32 + 6.5) - 1, y - 1, C("FFE9B0"), .8, false); }
        // Dado: velvet panels under a gold rail
        c.Shade(0, Y(1.62), w, fy, (x, y) => { if (Moon(x, y) < GR && y < Y(Sill)) return Rgba.Clear; int d = y - Y(1.62), u = Neon.Wrap(x, 40); if (d == 0) return Moon(x, y) < GR + .32 ? Rgba.Clear : Gold[5]; if (d < 3) return Moon(x, y) < GR + .32 ? Rgba.Clear : Gold[d == 1 ? 3 : 1]; if (Moon(x, y) < GR + .32 && y < Y(Sill)) return Rgba.Clear; double v = Math.Sin((u + .5) / 40 * Math.PI); return Pick(Violet, .13 + v * .1 - d / 600.0 - (u == 0 ? .1 : 0), x, y, .6); });
        int sy = Y(Sill); for (int x = 0; x < w; x++) if (Moon(x, sy - 1) < GR + .1) { Put(c, x, sy, Gold[5]); Put(c, x, sy + 1, Gold[3]); Put(c, x, sy + 2, Shell[3]); Put(c, x, sy + 3, Abyss); }
        c.Rect(0, fy - 7, w, 7, Shell[1]); c.Rect(0, fy - 7, w, 1, Gold[3]);
        // Slim round columns
        foreach (double p in new[] { 18.95 }) { int x0 = X(p) - 9; c.Shade(x0, Y(9.3), x0 + 17, fy, (x, y) => { double k = Math.Sin((x - x0 + .5) / 18 * Math.PI); int b = Neon.Wrap(y, 80); return b < 5 ? Pick(Gold, .2 + k * .5 - b * .04, x, y, .4) : Scales(x, y, 12, Teal, .06 + k * .3, 5); }); }
        Neon.Calm(c, 3.6, 1.2, .74, Night); return c;
    }

    // ---------- props ----------
    /// <summary>Observation wheel with eight petals; one loop turns it by one petal.</summary>
    static PixelCanvas PetalWheel() => PixelCanvas.Strip(Frames(16, 144, 144, (c, _, t) =>
    {
        Pt o = new(72, 72); foreach (int s in new[] { -1, 1 }) c.Limb(o, new(72 + s * 22, 143), 1.5, 2, C("22406A")); for (int k = 0; k < 8; k++) { double a = (k + t) * 45; Petal(c, o, a, 58, 13, Ramp("10163A 1A2E5C 22507A 2A8A98 52C4B4 BFF5E4"), .3 + .1 * (k % 2), k, C("3F9FA8")); Pt p = o + new Pt(0, -62).Rotate(a); c.Rect((int)p.X, (int)p.Y, 1, 5, C("3F6A90")); c.Ellipse(p + new Pt(0, 7), 4.4, 4, (u, v) => v < -.2 ? Irid(k * .125, .62) : C("FFD890")); }
        for (int k = 0; k < 40; k++) { Pt p = o + new Pt(0, -61).Rotate((k + t * 5) * 9); Led(c, p.X, p.Y, k % 5 == 0 ? C("FFDC9A") : Aqua, .75, false); } Eye(c, 72, 72, 11, 0, 1);
    }));

    static PixelCanvas Glints() => PixelCanvas.Strip(Frames(16, 360, 62, (c, i, t) => { for (int k = 0; k < 110; k++) { double ph = Hash(k, 1, 6), y = Math.Pow(Hash(k, 2, 6), 1.2) * 60, z = 1 - y / 62, a = Math.Pow(Math.Max(0, Math.Sin((t + ph) * Tau)), 2); int l = (int)(3 + z * 11 * a), x = (int)(8 + Hash(k, 3, 6) * 330 + Math.Sin((t + ph) * Tau) * 3); if (a < .15) continue; c.Rect(x, 61 - (int)y, l, 1, (k % 5 == 0 ? C("FFDC9A") : k % 3 == 0 ? C("B79CFF") : C("A8F0E4")).WithAlpha((byte)(170 * a))); } }));

    static PixelCanvas Lotus() => PixelCanvas.Strip(Frames(16, 72, 36, (c, _, t) =>
    {
        double k = .82 + .18 * Math.Sin(t * Tau), bob = Math.Round(Math.Sin(t * Tau) * .8); Pt o = new(36, 25 + bob); Halo(c, 36, 20, 17, C("BFA0FF"), (int)(70 * k), 4); for (int x = 10; x < 62; x++) if (Math.Abs(x - 36) < 24 - (x % 3)) c.Set(x, 27 + (x * 7 % 5) / 2 + (int)bob, C("D8C4FF").WithAlpha((byte)(110 * k * (1 - Math.Abs(x - 36) / 26.0)))); foreach (int s in new[] { -3, 3, -2, 2, -1, 1, 0 }) Petal(c, o, s * 25, 17 - Math.Abs(s) * 1.4, 5, Ramp("2A1846 4A3A90 7A68D0 B49CF4 E0D0FF FFF8FF"), .42 + .22 * k - Math.Abs(s) * .05, s + 5, C("F3ECFF")); c.Ellipse(o + new Pt(0, -5), 3, 4, C("FFE9B0")); c.Ellipse(o + new Pt(0, 1), 13, 2.4, Teal[4]);
    }));

    /// <summary>Wall feathers made of light; a slow wave of brightness runs from quill to tip.</summary>
    static PixelCanvas LedFan(int w, int h, int n, double spread, double r, double fw) => PixelCanvas.Strip(Frames(16, w, h, (c, _, t) =>
    {
        double cx = w / 2.0, cy = h - 12; Fan(c, cx, cy, r, spread, n, fw, 1, 2, (k, i) => .6 + .4 * Math.Pow(.5 + .5 * Math.Cos(Tau * (t - k * .3 - Math.Abs(i - (n - 1 - k * 2) / 2.0) * .09)), 1.5)); c.Outline(C("0A0F24")); Speaker(c, cx, cy, 11, 0, 1, Aqua, .8);
    }));

    static PixelCanvas Sofa(int w, int kind)
    {   // Round tufted sofa on gold balls
        int h = kind == 1 ? 58 : 30; var c = new PixelCanvas(w, h); double cx = w / 2.0; var m = Ramp("081520 0C2632 10394A 155064 1C6C7C 2F9496 6CC8B8");
        if (kind == 1)
        {
            c.Shade(0, 0, w, h - 6, (x, y) => { double u = (x + .5 - cx) / (cx - 3); if (Math.Abs(u) > 1) return Rgba.Clear; double top = 3 + 17 * Math.Pow(Math.Abs(u), 2.6); if (y < top) return Rgba.Clear; double ch = (x + .5 - cx) / 17 + 40.5, f = Frac(ch) - .5, d = y - top; if (d < 6) return Pick(m, .74 - Math.Abs(d - 2) * .06 - u * .1, x, y, .4); double row = d / 13, bx = Frac(ch + ((int)row % 2) * .5) - .5, by = Frac(row) - .5; if (Math.Abs(bx) < .06 && Math.Abs(by) < .1) return Gold[5]; double q = Math.Abs(Math.Abs(bx) + Math.Abs(by) - .5); return Pick(m, .4 - (q < .06 ? .2 : 0) - by * .14 - bx * .1 - u * .08 - d / 220, x, y, .5); });
            c.Shade(0, 30, w, h - 6, (x, y) => { double u = (x + .5 - cx) / (cx - 1), lim = 31 + 3 * u * u; if (Math.Abs(u) > 1 || y < lim) return Rgba.Clear; double d = y - lim; if (d < 1) return m[6]; if (d < 9) return Pick(m, .66 - d * .03 - Math.Abs(u) * .1, x, y, .4); if (d < 10) return m[0]; return Pick(m, .34 - Math.Abs(u) * .12 - (Math.Abs(Frac(u * 5) - .5) > .46 ? .2 : 0), x, y, .5); });
            foreach (var (x, y, r, q) in new[] { (32, 24, 10, Violet), (54, 27, 8, Gold), (w - 36, 24, 10, Violet) }) c.Ellipse(new(x, y), r, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d < .16 ? q[1] : Pick(q, .48 - v * .16 - u * .1 - (((int)Math.Floor(Math.Atan2(v, u) * 3.2 + 12) % 2 == 0) ? .06 : 0) - (d > .85 ? .12 : 0), (int)(x + u * r), (int)(y + v * r), .4); });
        }
        else c.Shade(0, 0, w, h - 6, (x, y) => { double u = (x + .5 - cx) / (cx - 1), lim = 2 + 3 * u * u; if (Math.Abs(u) > 1 || y < lim) return Rgba.Clear; double d = y - lim; return d < 1 ? Violet[6] : d < 8 ? Pick(Violet, .5 - d * .025 - Math.Abs(u) * .1, x, y, .4) : d < 9 ? Violet[0] : Pick(Violet, .3 - Math.Abs(u) * .1 - (Math.Abs(Frac(u * 4) - .5) > .45 ? .15 : 0), x, y, .5); });
        c.Rect(4, h - 7, w - 8, 1, Gold[4]); foreach (double x in new[] { 10.0, w - 10, cx }) c.Ellipse(new(x, h - 3), 3, 3, (u, v) => u + v < -.5 ? Gold[6] : Gold[3]); for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], Night, .2); return c;
    }

    /// <summary>Small round table: two glasses and a glowing egg lamp.</summary>
    static PixelCanvas Table() => PixelCanvas.Strip(Frames(16, 60, 58, (c, _, t) =>
    {
        double k = .8 + .2 * Math.Sin(t * Tau); Halo(c, 30, 17, 16, C("7DEFC4"), (int)(76 * k), 4); c.Ellipse(new(30, 18), 6.5, 9, (u, v) => { double d = u * u + v * v; return Rgba.Lerp(C("1FA88C"), C("E8FFF4"), (1 - d) * k); }); c.Rect(26, 26, 9, 2, Gold[4]);
        c.Ellipse(new(30, 30), 25, 3.6, (u, v) => v < -.3 ? Shell[7] : v < .4 ? Shell[5] : Shell[3]); c.Rect(28, 33, 5, 20, Shell[3]); c.Rect(28, 33, 1, 20, Shell[6]); c.Ellipse(new(30, 55), 14, 3, (u, v) => v < 0 ? Gold[5] : Gold[2]); foreach (int x in new[] { 13, 44 }) { c.Rect(x, 20, 5, 5, C(x < 20 ? "B48CFF" : "F2C66C")); c.Rect(x, 20, 5, 1, Pearl); c.Rect(x + 2, 25, 1, 4, C("BFD8E8")); c.Rect(x, 29, 5, 1, C("BFD8E8")); }
    }));

    /// <summary>His desk: two platters that really turn, a mixer with lit caps, a front of feather scales.</summary>
    internal static PixelCanvas Decks(bool dark = false) => PixelCanvas.Strip(Frames(16, 156, 50, (c, i, t) =>
    {
        Round(c, 8, 16, 140, 34, 10, (x, y, e) => e < 1.2 ? Gold[4] : e < 2.2 ? Gold[1] : Scales(x - 1, y, 20, Teal, .3 - Math.Abs(x - 78) / 900.0, 6, .3)); Speaker(c, 78, 34, 14, .5 + .5 * Math.Sin(t * Tau * 2), 1, Aqua, .85);
        Round(c, 2, 11, 152, 8, 4, (x, y, e) => y < 13 ? Shell[7] : y < 15 ? Shell[5] : Shell[3]);
        foreach (var (cx, s) in new[] { (34, 1), (122, -1) }) { c.Ellipse(new(cx, 9), 23, 5.4, Shell[1]); c.Ellipse(new(cx, 8), 22, 4.8, (u, v) => { double a = Math.Atan2(v, u) - t * Tau * s, d = Math.Sqrt(u * u + v * v); return d > .93 ? Shell[6] : d < .3 ? (Math.Cos(a) > 0 ? Amber : C("8E6426")) : Pick(Shell, .12 + Math.Pow(Math.Abs(Math.Cos(a)), 7) * .42 + ((int)(d * 9) % 2) * .03, (int)(cx + u * 22), (int)(8 + v * 5), .3); }); c.Limb(new(cx + s * 24, 4), new(cx + s * 9, 7), 1, .8, Gold[6]); }
        Round(c, 62, 4, 32, 9, 3, (x, y, e) => e < 1 ? Shell[6] : Shell[3]); for (int k = 0; k < 6; k++) { c.Rect(65 + k * 5, 6, 2, 2, Irid(k * .13 + t, .5)); c.Rect(65 + k * 5, 9 + (int)(Hash(k, 1, 3) * 2), 3, 1, Shell[8]); }
    }));

    /// <summary>The booth stands on round speakers like on drums.</summary>
    static PixelCanvas BoothLegs()
    {
        var c = new PixelCanvas(192, 76); foreach (int x in new[] { 2, 146 }) { Cab(c, x, 8, 44, 34, 1, 0, .8, Teal[5], .35); Cab(c, x, 42, 44, 34, 1, 0, .72, Violet[5], .3); } c.Shade(40, 0, 151, 15, (x, y) => { double u = (x - 95.5) / 56; return y < 14 * u * u ? Teal[y == (int)(14 * u * u) ? 4 : 1] : Rgba.Clear; }); return c;
    }

    static PixelCanvas Tulip() => PixelCanvas.Strip(Frames(16, 60, 92, (c, _, t) =>
    {
        double a = Math.Sin(t * Tau) * 2.5, k = .9 + .1 * Math.Sin(t * Tau); Pt o = new(30, 0), q = o + new Pt(0, 40).Rotate(a); c.Line(o, q, Gold[3]); Halo(c, q.X, q.Y + 24, 26, C("FFDCA0"), (int)(60 * k), 5); foreach (int s in new[] { -1, 1, 0 }) Petal(c, q + new Pt(0, -2), 180 + s * 24 + a, 33, 9, Ramp("2A1846 4A2A7A 8A5AC8 C89CF0 F0D8FF FFF4E0"), .46 - Math.Abs(s) * .1, s + 4, C("F2D8C8")); c.Ellipse(q + new Pt(0, 28), 4, 4, C("FFF4CF")); c.Ellipse(q, 5, 4, (u, v) => u + v < -.3 ? Gold[6] : Gold[4]);
    }));

    // ---------- the speaker door ----------
    /// <summary>A bass speaker as tall as the room. The cone kicks, then its eight petals fold back one after another.</summary>
    static PixelCanvas Gate(bool idle = false) => PixelCanvas.Strip(Frames(idle ? 8 : 12, 128, 192, (c, i, t) =>
    {
        double loop = idle ? t : i / 8.0 % 1; if (idle) i = 11; const double cx = 64, cy = 131, R = 50; double kick = i switch { 1 => -1.4, 2 => 2.4, 3 => 1, _ => 0 }, glow = i switch { 0 => .35, 1 => .55, 2 => 1, _ => .9 + .1 * Math.Sin(loop * Tau) }; double Open(int k) => Math.Clamp((i - 2.5) / 1.6 - k * .56, 0, 1);
        bool In(int x, int y, double r) => (x + .5 - cx) * (x + .5 - cx) + (y + .5 - cy) * (y + .5 - cy) < r * r;
        // crest of light feathers over the door
        double lit = i == 0 ? .5 : i < 3 ? .8 : .88 + .12 * Math.Sin(loop * Tau); foreach (int k in new[] { -2, 2, -1, 1, 0 }) Feather(c, new(cx, 84), k * 19, 62 - Math.Abs(k) * 7, 10, lit * (1 - Math.Abs(k) * .06));
        // housing: round shoulders, gold keyline
        c.Shade(0, 66, 127, 191, (x, y) => { double d = Math.Sqrt(Math.Pow(x + .5 - cx, 2) + Math.Pow(y + .5 - cy, 2)); bool body = d < 63.5 || y > cy && x is >= 1 and <= 126; if (!body) return Rgba.Clear; double e = y > cy ? Math.Min(63.5 - Math.Abs(x + .5 - cx), 99) : 63.5 - d; if (e < 1.2) return Gold[y > cy ? 3 : 5]; if (e < 2.4) return Abyss; return Pick(Shell, .3 - (y - 66) / 700.0 + (x < cx ? .05 : -.03) - (e < 4 ? .1 : 0), x, y, .5); });
        foreach (var (x, y) in new[] { (12, 172), (110, 172) }) Speaker(c, x + 3, y + 7, 9, i == 2 ? 2 : 0, .9, Aqua, glow * .7);
        // Beyond: a path of light to the pavilion
        c.Shade(8, 76, 119, 191, (x, y) =>
        {
            if (!In(x, y, R)) return Rgba.Clear; double u = (x + .5 - cx) / R; if (y > 158) { double z = (y - 158) / 34.0, path = Math.Exp(-Math.Pow(u / (.14 + z * .42), 2)), n = Noise(x / 5.0, y / 1.5 + (int)(loop * 8), 5); return Pick(Ramp("0B1A34 10304E 176074 24A096 8FF0D0 F4FFE8"), .12 + path * (.5 + .4 * n), x, y, .6); }
            double dome = 158 - 34 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((x + .5 - cx) / 33, 2))); if (Math.Abs(x + .5 - cx) < 33 && y > dome) { double p = Frac((Math.Atan2(x + .5 - cx, 162 - y) / Math.PI + .5) * 9); return y - dome < 1.5 || p < .1 ? C("7DEFC4") : Math.Abs(x + .5 - cx) < 10 && y > 140 + Math.Abs(x - cx) * .4 ? C("FFF4CF") : Pick(Teal, .3 + p * .16, x, y, .5); }
            double g = Math.Exp(-(u * u * 1.6 + Math.Pow((y - 150) / 46.0, 2))); return Pick(Ramp("12123A 1A2C62 1C5A88 26908F 7CD0B0 D8F4CC"), .1 + g * .74 + (Noise(x / 20.0, y / 8.0, 6) - .5) * .14, x, y, .8);
        });
        if (i > 4) for (int k = 0; k < 12; k++) { double p = Frac(Hash(k, 1, 7) + loop), x = cx + (Hash(k, 2, 7) - .5) * 80, y = 160 - p * 70; if (In((int)x, (int)y, R - 2)) Led(c, x, y, Irid(k * .13, .65), Math.Sin(p * Math.PI) * .9, false); }
        // cone in eight petals; each folds back to a stub at the rim
        c.Shade(8, 76, 119, 191, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, d = Math.Sqrt(dx * dx + dy * dy); if (d >= R) return Rgba.Clear; double rho = d / R, a = Frac(Math.Atan2(dx, -dy) / Tau + rho * .085 + 1) * 8; int k = (int)a; double f = a - k, o = Open(k); double tip = Math.Pow(Math.Abs(f - .5) * 2, 2) * .2, lim = o <= 0 ? -1 : o * (.76 + tip); if (rho < lim || rho < .3 && i > 3) return Rgba.Clear;
            if (o > 0 && rho < lim + .035) return o < 1 ? Rgba.Lerp(Aqua, Pearl, .35) : Gold[5]; double line = Math.Min(f, 1 - f) * rho * R * Tau / 8; if (line < .75 && rho > .3) return i >= 2 && o < 1 ? Rgba.Lerp(Abyss, Aqua, glow * .8) : Abyss;
            double r2 = rho + kick * .02; if (rho < .3 + kick * .015 && o <= 0) { if (Open(0) > 0 && rho > .2) return Shell[1]; double v = dy / R / .3, u = dx / R / .3; var q = EyeAt(u * .82, v, .55 + glow * .45); return q.A > 0 ? q : Gold[3]; }
            double sheen = Math.Pow(Math.Max(0, Math.Cos((f - .32) * 4.4)), 3) * .3; return Pick(Shell, .13 + sheen + rho * .12 + kick * .035 - ((int)(r2 * R) % 7 == 0 ? .07 : 0) + o * .12, x, y, .5);
        });
        // light ring
        for (int y = 74; y < 192; y++) for (int x = 6; x < 122; x++) { double d = Math.Sqrt(Math.Pow(x + .5 - cx, 2) + Math.Pow(y + .5 - cy, 2)); if (d is < R or > R + 6) continue; double e = d - R; Put(c, x, y, e < 1 ? Abyss : e < 3.4 ? Rgba.Lerp(Shell[2], Shine(.55 + Math.Atan2(x - cx, cy - y) / Tau * .5 + loop, .66, x, y), glow) : e < 4.4 ? Gold[5] : Gold[2]); }
        c.Rect(0, 188, 128, 4, Shell[4]); c.Rect(0, 188, 128, 1, Gold[5]); if (i >= 4) for (int x = 20; x < 108; x++) c.Set(x, 188, C("DDFFF0"));
    }));

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var f = new PixelCanvas(w, Location.H); var d = C("04040B"); for (int x = 0; x < w; x++) { f.Rect(x, 0, 1, (int)(16 + 9 * Math.Abs(Math.Sin(x * Math.PI / 74))), d); f.Rect(x, 409, 1, 7, d); }
        f.Rim(0, -1, C("1A3440")); c.Blit(f, 0, 0); return c;
    }
}

using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Metal;
namespace EnvironmentForge;

/// <summary>Infernal Green Room: backstage cavern with a lava view behind glass.</summary>
public static class Lounge
{
    const double WX0 = 6.2, WX1 = 16.6, WY0 = 2.5, WY1 = 7.6;

    public static Location Build(string root)
    {
        var L = new Location(root, "metal_lounge", "Infernal Green Room", 24);
        L.Layer("sky", .92, -100, Sky(L)); L.Layer("far", .7, -80, Far(L)); L.Layer("mid", .4, -60, Mid(L)); L.Layer("near", 0, -40, Near(L)); L.Layer("ground", 0, -5, Ground(L)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("arena_gate.png", Gate()); L.Save("arena_gate_idle.png", Gate(true)); L.Save("lava_fall.png", LavaFall(40, 160, .68)); L.Save("lava_surface.png", LavaSurface(128, 40, .68)); L.Save("amp_stack.png", Amp()); L.Save("road_case.png", Case()); L.Save("couch.png", Couch());
        L.Save("vanity.png", Vanity()); L.Save("guitar_rack.png", Rack()); L.Save("brazier.png", Brazier()); L.Save("steam.png", Steam(48, 96, 12, C("8A7A86"), 46, 5)); L.Save("embers.png", Embers(128, 128, 9, 16, 5, Ramp("FFC24A FF8A24 C24A1E 6B1A18"))); L.Save("edge_wall.png", Edge(91));
        for (int i = 0; i < 3; i++) L.Save($"poster_{i + 1}.png", Poster(i)); L.Save("cage_lamp.png", Lamp());
        var (a, b, c) = Catwalk(); L.Slices("catwalk", a, b, c);
        // Lava view, clipped by the window opening in the near layer.
        L.Prop("fall_a", "lava_fall.png", 7.4, 2.9, -79, 8, 10, parallax: .7); L.Prop("fall_b", "lava_fall.png", 12.9, 3.3, -79, 8, 9, parallax: .7);
        for (int i = 0; i < 4; i++) L.Prop("lava_" + i, "lava_surface.png", 4 + i * 4, 2.2, -61, 8, 6, parallax: .55);
        L.Prop("arena_gate", "arena_gate.png", 21, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "arena_gate_idle.png");
        L.Prop("vanity", "vanity.png", 2.6, 0, -24, 4, 5); L.Prop("poster_1", "poster_1.png", 4.95, 3.0, -30); L.Prop("poster_2", "poster_2.png", 17.8, 3.9, -30); L.Prop("poster_3", "poster_3.png", .7, 3.2, -30);
        L.Prop("couch", "couch.png", 7.4, 0, -24); L.Prop("guitar_rack", "guitar_rack.png", 11.0, 0, -24); L.Prop("amp_stack", "amp_stack.png", 16.9, 0, -24, 4, 6); L.Prop("road_case", "road_case.png", 14.5, 0, -23);
        L.Prop("brazier_l", "brazier.png", 18.55, 0, -22, 8, 10); L.Prop("brazier_r", "brazier.png", 23.45, 0, -22, 8, 10);
        L.Prop("steam_a", "steam.png", 4.7, 0, -21, 12, 7); L.Prop("steam_b", "steam.png", 13.2, 0, -31, 12, 6); L.Prop("embers_a", "embers.png", 8.5, 2.6, -39, 16, 7); L.Prop("embers_b", "embers.png", 14.5, 2.6, -39, 16, 6); L.Prop("embers_gate", "embers.png", 21, 1, -19, 16, 7);
        L.Prop("lamp_a", "cage_lamp.png", 3.6, 8.6, -26, 4, 4, "top-center"); L.Prop("lamp_b", "cage_lamp.png", 18.0, 8.6, -26, 4, 4, "top-center");
        L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", 24.5, -2.5, 20, flip: true);
        L.Platform("floor", 0, 0, 24, null); L.Platform("catwalk", 8, 2.5, 6, "catwalk");
        L.Doc.spawns = new() { ["player"] = new(2, 0), ["gate"] = new(21, 0), ["gateTrigger"] = new(19.6, 0), ["exit"] = new(.6, 0) };
        L.Light(11.4, 4.6, "#FF7A1A", 8, .6); L.Light(2.6, 2.2, "#FFC24A", 3, .6); L.Light(18.55, 2.2, "#FF7A1A", 3.2, .8); L.Light(23.45, 2.2, "#FF7A1A", 3.2, .8); L.Light(3.6, 7.2, "#F0227A", 3, .3);
        L.WriteJson(); return L;
    }

    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.92); c.Shade(0, 0, c.Width, 415, (x, y) => Pick(Ramp("170D16 24101A 38151D 52201F 7A3020 A24A24"), y / 330.0 + (Fbm(x / 70.0, y / 40.0, 3) - .5) * .35 - .06, x, y)); return c;
    }

    static PixelCanvas Far(Location L)
    {
        var c = L.NewLayer(.7); var m = Ramp("1C0F18 2A141C 3E1B21 5A2824");
        for (int x = 0; x < c.Width; x++)
        {
            double top = 96 + Fbm(x / 26.0, 1, 5, 4) * 110 - Math.Pow(Math.Abs(Math.Sin(x / 41.0)), 6) * -40, bot = 300 - Fbm(x / 34.0, 9, 6, 4) * 120;
            for (int y = 0; y < 416; y++) if (y < top || y > bot) { double e = Math.Min(Math.Abs(y - top), Math.Abs(y - bot)), n = Kit.Rock(x, y, 22, 14, 1.6); c.Set(x, y, y > bot && e < 1.5 ? C("A24A24") : n < 0 ? m[0] : Pick(m, n * .55 + (y > bot ? .2 : 0) - e / 260, x, y, .5)); }
        }
        return c;
    }

    static PixelCanvas Mid(Location L)
    {
        var c = L.NewLayer(.4);
        // Foundry silhouettes: horn-shaped spires, an iron bridge, chains.
        foreach (var (x, h, s) in new[] { (60, 150, 1), (190, 104, -1), (300, 150, 1), (520, 120, -1), (640, 168, 1), (740, 120, -1) }) Horn(c, new(x, 330), new(x + s * 22, 330 - h * .6), new(x - s * 26, 330 - h), 26, Ramp("130B12 1A0E16 22121A 381A1E 6B2C22"));
        Truss(c, 0, 176, c.Width, 12, Ramp("130B12 22121A 2C171D 5A2824")); foreach (int x in new[] { 120, 260, 420, 580, 700 }) { Chain(c, x, 0, 176, Ramp("130B12 22121A 2C171D 4A221F")); }
        return c;
    }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int X(double w) => Location.X(w); int Y(double w) => Location.Y(w); int x0 = X(WX0), x1 = X(WX1), y0 = Y(WY1), y1 = Y(WY0); double cx = (x0 + x1) / 2.0, hw = (x1 - x0) / 2.0;
        double ArchTop(double x) { double u = Math.Abs(x + .5 - cx) / hw; return y0 + 58 * Math.Pow(u, 2.4); }
        RockFill(c, 0, 0, c.Width, Y(0), 34, 21, .72);
        // Oxblood padding: the calm band behind fighters.
        c.Shade(0, Y(1.9), c.Width, Y(0) - 1, (x, y) => { int a = ((x + y) % 20 + 20) % 20, b = ((x - y) % 20 + 20) % 20; return a == 0 || b == 0 ? Hide[0] : a == 1 || b == 19 ? Hide[2] : Hide[1]; });
        c.Rect(0, Y(1.9) - 5, c.Width, 7, Iron[2]); c.Rect(0, Y(1.9) - 5, c.Width, 1, Iron[4]); c.Rect(0, Y(1.9) + 1, c.Width, 2, Iron[0]); Rivets(c, 6, c.Width, Y(1.9) - 2, 24); c.Rect(0, Y(.22), c.Width, 7, Iron[1]); c.Rect(0, Y(.22), c.Width, 1, Iron[3]);
        // Panorama window: heavy frame, mullions with spear tips, glass streaks.
        for (int y = y0 - 14; y < y1 + 12; y++) for (int x = x0 - 12; x < x1 + 12; x++)
        {
            double t = ArchTop(Math.Clamp(x, x0, x1 - 1)); bool inside = x >= x0 && x < x1 && y >= t && y < y1; double d = inside ? -1 : Math.Max(Math.Max(x0 - x, x - x1 + 1), Math.Max(t - y, y - y1 + 1));
            if (inside) c.Erase(x, y); else if (d <= 11 && c.Inside(x, y)) c.Px[y * c.Width + x] = d < 2 ? C("A8522A") : d < 4 ? Iron[1] : d < 5 ? Iron[4] : d < 10 ? Iron[2] : Iron[0];
        }
        for (int k = 1; k < 5; k++) { int x = x0 + (x1 - x0) * k / 5; int t = (int)ArchTop(x); c.Rect(x - 2, t, 5, y1 - t, Iron[1]); c.Rect(x - 2, t, 1, y1 - t, C("8A4226")); c.Rect(x + 2, t, 1, y1 - t, C("8A4226")); c.Poly(new Pt[] { new(x + .5, t + 6), new(x + 8, t + 22), new(x + .5, t + 34), new(x - 7, t + 22) }, (a, b) => a < x ? Iron[3] : Iron[1]); }
        c.Rect(x0, Y(5.3), x1 - x0, 4, Iron[1]); c.Rect(x0, Y(5.3), x1 - x0, 1, C("8A4226"));
        for (int k = 0; k < 5; k++) { int gx = x0 + 14 + k * 66; for (int y = y0; y < y1; y++) for (int o = 0; o < (k % 2 == 0 ? 11 : 5); o++) { int x = gx + o + (y1 - y) / 3; if (c.Inside(x, y) && c.Get(x, y).A == 0 && y > ArchTop(x) && x < x1 && x > x0) c.Px[y * c.Width + x] = C("FFB070").WithAlpha(20); } }
        for (int i = 0; i < 60; i += 9) Rivets(c, x0 + i * 6, x0 + i * 6, y1 + 6, 9);
        // Ceiling: stalactites, lighting truss, slack cables.
        for (int x = 0; x < c.Width; x++) { double h = 44 + Fbm(x / 12.0, 3, 8, 3) * 20 + Math.Pow(Noise(x / 17.0, 7, 4), 4) * 52; for (int y = 0; y < h; y++) c.Set(x, y, h - y < 1.5 ? Crag[2] : C("0C090F")); }
        Truss(c, 0, Y(8.75), c.Width, 14, Iron);
        for (int k = 0; k < 6; k++) { double a = k * 150 - 20, b = a + 170; for (int s = 0; s < 80; s++) { double t = s / 79.0; int px = (int)(a + (b - a) * t), py = (int)(Y(8.4) + 4 * t * (1 - t) * (14 + k % 3 * 9)); c.Rect(px, py, 2, 2, k % 2 == 0 ? Crag[0] : Hide[1]); } }
        // Gate alcove and pillars.
        foreach (double p in new[] { 5.6, 18.55 }) { int x = X(p); if (p > 10) x = X(17.05) + 38; Box(c, x - 7, Y(8.4), 13, Y(1.9) - Y(8.4), Iron, 1); c.Rect(x - 5, Y(8.4), 2, Y(1.9) - Y(8.4), Iron[2]); Rivets(c, x, x, Y(7), 9); Rivets(c, x, x, Y(4.4), 9); }
        Glow(c, cx, Y(4.6), 260, 170, C("FF8A3A"), .38, .8); Glow(c, X(2.6), Y(2.4), 80, 74, C("FFC27A"), .5); Glow(c, X(21), Y(2.6), 125, 130, C("FF7A2A"), .42); Glow(c, X(3.6), Y(7.2), 90, 80, C("FFB070"), .35); Glow(c, X(18), Y(7.2), 80, 80, C("FFB070"), .35);
        return c;
    }

    static PixelCanvas Ground(Location L)
    {
        var c = new PixelCanvas(L.NewLayer(0).Width, 80);
        c.Shade(0, 0, c.Width, 79, (x, y) =>
        {
            if (y == 0) return C("F0B070"); if (y == 1) return C("A85A38"); if (y < 13) { int k = x % 64; return k == 0 || y == 12 ? Iron[0] : k == 1 || y == 2 ? Iron[4] : (x + (y / 3 % 2) * 4) % 8 < 3 && y % 3 == 1 && y < 11 ? Iron[3] : Iron[2]; } if (y < 16) return Ink;
            double n = Kit.Rock(x, y, 21, 44, .7), hot = Fbm(x / 30.0, y / 14.0, 9, 2); return n < 0 ? hot > .6 ? Pick(LavaRamp, Math.Min(.4, .02 + (hot - .58) * 1.6), x, y, .3) : Crag[0] : Pick(Crag, n * .72 - (y - 16) / 190.0, x, y, .35);
        });
        for (int x = 6; x < c.Width; x += 64) Rivets(c, x, x + 52, 7, 52); return c;
    }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); var d = Ramp("08060A 120D14 201720"); int w = c.Width;
        for (int x = 0; x < w; x++) { double e = Math.Min(x, w - x) / 150.0; double h = 34 + Math.Max(0, 1 - e) * 54 + Noise(x / 9.0, 2, 3) * 12 + Math.Pow(Noise(x / 14.0, 5, 6), 3) * 26 * Math.Max(.2, 1 - e); for (int y = 0; y < h; y++) c.Set(x, y, h - y < 1.5 ? d[2] : d[0]); }
        foreach (int x in new[] { 26, 44, w - 30 }) Chain(c, x, 40, 150 + x % 40, Ramp("08060A 120D14 201720 33242E"));
        Columns(c, x => 390 - Noise(x / 16.0, 2, 8) * 10, (x, y, q) => q < 1 ? d[2] : d[0]); return c;
    }

    internal static PixelCanvas Amp() => PixelCanvas.Strip(Frames(4, 76, 112, (c, i, t) =>
    {
        double p = new[] { .8, .2, -.3, .3 }[i]; Cabinet(c, 3, 66, 70, 45, Iron, C("8E1B1B"), C("7A2A22"), new[] { 16.0 }, p); Cabinet(c, 3, 22, 70, 44, Iron, C("8E1B1B"), C("7A2A22"), new[] { 16.0 }, -p);
        Box(c, 8, 6, 60, 16, Iron, 2); c.Rect(11, 9, 54, 5, C("B07A3A")); for (int k = 0; k < 7; k++) { c.Rect(13 + k * 6, 10, 3, 3, Ink); c.Set(14 + k * 6, 10, Lava); } for (int k = 0; k < 8; k++) c.Rect(13 + k * 4, 17, 2, 2, k < 3 + (i * 3) % 5 ? (k > 5 ? Ember : C("C2541E")) : Iron[0]); c.Rect(58, 9, 5, 4, i % 2 == 0 ? Lava : Ember); c.Outline(Ink);
    }));

    internal static PixelCanvas Case()
    {
        var c = new PixelCanvas(68, 44); Box(c, 2, 4, 64, 34, Hide, 2); c.Rect(2, 14, 64, 3, Iron[3]); c.Rect(2, 17, 64, 1, Iron[0]); foreach (int x in new[] { 2, 61 }) c.Rect(x, 4, 5, 34, Iron[3]); c.Rect(2, 4, 64, 2, Iron[4]); c.Rect(2, 36, 64, 2, Iron[1]);
        foreach (int x in new[] { 18, 46 }) { c.Rect(x, 12, 6, 8, Iron[4]); c.Rect(x + 2, 15, 2, 3, Ink); } Skull(c, 34, 26, 4, Ramp("3C1822 733237 8A4A42 A86A52 B8A796"), Ink); foreach (int x in new[] { 8, 54 }) c.Ellipse(new(x + 3, 41), 3, 3, Iron[1]); c.Outline(Ink); return c;
    }

    static PixelCanvas Couch()
    {
        var c = new PixelCanvas(116, 50); c.Poly(PixelCanvas.Smooth(new Pt[] { new(10, 44), new(8, 16), new(18, 5), new(58, 8), new(98, 5), new(108, 16), new(106, 44) }), (x, y) => { int a = (x + y) % 14, b = ((x - y) % 14 + 14) % 14; return a == 0 || b == 0 ? Hide[1] : a == 1 ? Hide[4] : Hide[3]; });
        c.Rect(14, 27, 88, 10, Hide[3]); c.Rect(14, 27, 88, 2, C("93463F")); c.Rect(57, 27, 1, 10, Hide[1]); c.Rect(10, 37, 96, 6, Hide[1]);
        foreach (int x in new[] { 8, 107 }) { c.Limb(new(x, 24), new(x, 42), 6.5, 6.5, (t, s) => t < .15 ? C("93463F") : Hide[2]); c.Ellipse(new(x, 23), 4, 4, Hide[4]); c.Ellipse(new(x, 23), 1.5, 1.5, C("C89048")); }
        foreach (int x in new[] { 14, 98 }) c.Limb(new(x, 43), new(x, 48), 2.5, 1, C("A87A38")); c.Poly(new Pt[] { new(24, 26), new(27, 13), new(41, 15), new(39, 28) }, (x, y) => y < 17 ? Iron[4] : Iron[3]); c.Outline(Ink); return c;
    }

    static PixelCanvas Vanity() => PixelCanvas.Strip(Frames(4, 96, 112, (c, i, t) =>
    {
        c.Rect(16, 6, 64, 62, Iron[2]); c.Rect(16, 6, 64, 1, Iron[4]); c.Rect(24, 14, 48, 46, C("241A2A")); c.Shade(24, 14, 71, 59, (x, y) => (x + y) % 46 is < 7 or (> 10 and < 13) ? C("5A4654") : y > 42 && Math.Abs(x - 48) < 16 - (59 - y) / 3 ? C("35263A") : Rgba.Clear);
        for (int k = 0; k < 12; k++) { int x = k < 4 ? 20 : k < 8 ? 76 : 32 + (k - 8) * 11, y = k < 8 ? 14 + k % 4 * 14 : 10; bool off = k == 5 && i % 2 == 0; c.Ellipse(new(x, y), 3, 3, off ? C("7A4A2C") : C("FFC86A")); if (!off) c.Set(x - 1, y - 1, C("FFF0C0")); }
        c.Rect(8, 72, 80, 6, Hide[4]); c.Rect(8, 72, 80, 1, C("B0604A")); c.Rect(8, 78, 80, 2, Hide[1]); c.Rect(10, 80, 26, 31, Hide[2]); c.Rect(60, 80, 26, 31, Hide[2]); for (int k = 0; k < 2; k++) foreach (int x in new[] { 13, 63 }) { c.Rect(x, 83 + k * 14, 20, 11, Hide[3]); c.Rect(x + 8, 88 + k * 14, 4, 2, C("C89048")); }
        c.Rect(30, 62, 5, 10, C("3C7A6E")); c.Rect(31, 58, 2, 4, C("3C7A6E")); c.Rect(40, 66, 9, 6, Bone); c.Limb(new(58, 70), new(68, 63), 2, 1, Iron[4]); c.Outline(Ink); Halo(c, 48, 36, 47, C("FFB05A"), 44);
    }));

    internal static PixelCanvas Rack()
    {
        var c = new PixelCanvas(104, 84);
        void Axe(int x, Rgba[] m, int kind)
        {
            c.Rect(x - 1, 14, 3, 38, C("5A3A2C")); c.Rect(x - 1, 14, 1, 38, C("8E6244")); for (int y = 18; y < 48; y += 5) c.Rect(x - 1, y, 3, 1, C("C8B89A")); c.Poly(new Pt[] { new(x - 3, 14), new(x - 5, 4), new(x + 1, 8), new(x + 6, 3), new(x + 4, 14) }, m[3]);
            Pt[] b = kind == 0 ? new Pt[] { new(x - 3, 46), new(x - 15, 38), new(x - 11, 58), new(x - 17, 76), new(x, 68), new(x + 17, 76), new(x + 11, 58), new(x + 15, 38), new(x + 3, 46) } : kind == 1 ? new Pt[] { new(x - 2, 48), new(x - 13, 74), new(x - 6, 78), new(x, 62), new(x + 6, 78), new(x + 13, 74), new(x + 2, 48) } : new Pt[] { new(x - 4, 44), new(x - 14, 50), new(x - 9, 60), new(x - 13, 74), new(x + 12, 77), new(x + 9, 60), new(x + 15, 42), new(x + 4, 50) };
            c.Poly(b, (px, py) => px < x - 7 ? m[4] : px > x + 6 ? m[1] : m[3]); c.Rect(x - 3, 54, 7, 2, Iron[4]); c.Rect(x - 3, 60, 7, 2, Iron[4]);
        }
        c.Rect(4, 76, 96, 5, Iron[2]); c.Rect(4, 76, 96, 1, Iron[4]); foreach (int x in new[] { 6, 94 }) { c.Rect(x, 24, 4, 58, Iron[2]); c.Rect(x, 24, 1, 58, Iron[4]); } c.Rect(6, 28, 92, 4, Iron[2]); c.Rect(6, 28, 92, 1, Iron[4]);
        Axe(24, Hide, 0); Axe(52, Iron, 1); Axe(80, Ramp("1A1016 3A2420 5A3A24 8A5A2C B0803A"), 2); c.Outline(Ink); return c;
    }

    internal static PixelCanvas Poster(int k)
    {
        var c = new PixelCanvas(46, 64); var paper = new[] { C("8A7660"), C("5E2430"), C("2E3440") }[k]; var ink = new[] { C("2A1820"), C("D09A5A"), C("A89A8A") }[k];
        c.Rect(2, 2, 42, 60, paper); c.Shade(2, 2, 43, 61, (x, y) => Hash(x / 2, y / 2, k) > .93 ? Rgba.Lerp(paper, Ink, .25) : Rgba.Clear);
        if (k == 0) { c.Ellipse(new(23, 24), 15, 15, C("9E3A26")); Skull(c, 23, 24, 6, Ramp("2A1820 2A1820 3A2228 2A1820 3A2228"), paper); }
        if (k == 1) { c.Poly(new Pt[] { new(28, 6), new(11, 28), new(21, 28), new(15, 46), new(35, 21), new(25, 21) }, ink); foreach (int x in new[] { 9, 36 }) c.Limb(new(x, 44), new(x, 28), 3, .5, C("9E3A26")); }
        if (k == 2) { for (int i = 0; i < 12; i++) { double a = i * Tau / 12; c.Line(new(23, 26), new(23 + Math.Cos(a) * 19, 26 + Math.Sin(a) * 19), C("5A3A40")); } c.Limb(new(23, 44), new(23, 30), 5, 5, ink); c.Rect(17, 22, 12, 10, ink); c.Rect(17, 11, 3, 12, ink); c.Rect(26, 11, 3, 12, ink); }
        for (int x = 7; x < 39; x++) { double h = 2 + 4 * Hash(x / 3, k, 5); c.Rect(x, 53 - (int)h / 2, 1, x % 3 == 2 ? 1 : (int)h, ink); }
        c.Rect(18, 1, 8, 4, C("B8A98A")); for (int i = 0; i < 7; i++) for (int j = 0; j < 7 - i; j++) c.Erase(43 - j, 61 - i); c.Line(new(37, 61), new(43, 55), Rgba.Lerp(paper, Bone, .5)); return c;
    }

    internal static PixelCanvas Lamp() => PixelCanvas.Strip(Frames(4, 56, 76, (c, i, t) =>
    {
        Chain(c, 28, 0, 22, Iron); c.Poly(new Pt[] { new(22, 22), new(35, 22), new(42, 34), new(15, 34) }, (x, y) => x < 22 ? Iron[4] : x < 32 ? Iron[2] : Iron[1]); c.Ellipse(new(28.5, 38), 7, 8, i == 2 ? C("E89A4A") : C("FFD27A")); c.Ellipse(new(28.5, 39), 3, 4, C("FFF0C0")); foreach (int x in new[] { 20, 24, 28, 32, 36 }) c.Rect(x, 34, 1, 13, Iron[1]); c.Rect(20, 40, 17, 1, Iron[1]); c.Rect(21, 46, 15, 2, Iron[2]); c.Outline(Ink); Halo(c, 28, 42, i == 2 ? 24 : 27, C("FFB05A"), 60);
    }));

    static (PixelCanvas, PixelCanvas, PixelCanvas) Catwalk()
    {
        PixelCanvas S(int e) { var c = new PixelCanvas(32, 20); c.Rect(0, 0, 32, 1, C("F0B070")); c.Rect(0, 1, 32, 1, C("A85A38")); c.Rect(0, 2, 32, 4, Iron[3]); for (int x = 1; x < 32; x += 4) c.Rect(x, 3, 2, 2, Iron[1]); Truss(c, 0, 6, 32, 9, Iron); c.Rect(0, 15, 32, 1, Iron[0]); if (e != 0) { int x = e < 0 ? 0 : 27; Box(c, x, 2, 5, 15, Iron, 3); Rivets(c, x + 1, x + 1, 5, 9); Rivets(c, x + 1, x + 1, 12, 9); } return c; }
        return (S(-1), S(0), S(1));
    }
}

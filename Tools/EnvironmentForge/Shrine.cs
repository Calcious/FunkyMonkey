using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>Funky Shrine: moonlit torii, speaker stacks, and a warm listening lounge.</summary>
public static class Shrine
{
    static readonly Rgba[] Sky = Ramp("08131A 0A1920 0C2128 0F2A30 133537 1A4041 2B3F4C 43395A 5E3462 7A3364");
    static readonly Rgba[] Moon = Ramp("7E4A2E A06432 BC813C D09A4A E2B466");
    static readonly Rgba[] Teal = Ramp("0A171C 0E2126 142E31 1D4243 2C5E5B");
    static readonly Rgba[] Wood = Ramp("120F18 21161F 35202A 503038 744A40");
    static readonly Rgba[] Red = Ramp("1E0E20 3B1431 621B45 922456 C93A72");
    static readonly Rgba[] Cab = Ramp("0C1218 172028 22303A 3D5560");
    static readonly Rgba[] Stone = Ramp("0D171D 15242A 20343A 30494D 48686A");
    static readonly Rgba[] Warm = Ramp("3A1E28 6B3530 A9582F DE8A35 F7BC52 FCE3A0");
    static readonly Rgba Gold = CorePalette.Gold, Mag = CorePalette.Magenta, Cream = CorePalette.Cream, Ink = CorePalette.Ink;

    /// <summary>From left to right: altar, practice mat, jukebox, relic shelf, arcade cabinet, closet, katana rack, gate. Every one has three units of floor of its own.</summary>
    const double HomeEnd = 60, Width = 86, DoorX = 72, RackX = 49, DummyX = 15, ToriiX = 27, JukeX = 28, ShelfX = 35.6, ArcadeX = 39.3, ClosetX = 43, GateX = 56.5, PoleX = 37.45, EndX = 59.3;
    /// <summary>The practice mat between the lounge and the speakers. The dummy stands in its middle.</summary>
    const double MatLeft = 9.9, MatRight = 20.1;

    public static Location Build(string root)
    {
        var L = new Location(root, "shrine", "Funky Shrine", Width);
        L.Layer("sky", .92, -100, SkyLayer(L)); L.Layer("far", .7, -80, Far(L)); L.Layer("mid", .4, -60, Mid(L)); L.Layer("near", 0, -40, Near(L));
        L.Layer("ground", 0, -5, Ground(L), -2.5); L.Layer("foreground", -.25, 50, Foreground(L));

        L.Save("torii.png", Torii()); L.Save("speaker_stack.png", Stack()); L.Save("lantern.png", Lantern()); L.Save("banner.png", Banner());
        L.Save("mirror_ball.png", MirrorBall()); L.Save("loadout_altar.png", Altar()); L.Save("venture_gate.png", Gate()); L.Save("venture_gate_idle.png", Gate(true)); L.Save("lava_lamp.png", LavaLamp());
        L.Save("stone_lantern.png", StoneLantern()); L.Save("fireflies.png", Embers(160, 96, 9, 16, 77, Ramp("F7E08A C8D86A 6FA85A 35705A"))); L.Save("edge_wall.png", Edge()); L.Save("platform_post.png", Post()); L.Save("incense.png", Steam(24, 48, 10, C("9FC4BE"), 60, 3));
        var (a, b, c) = Deck(); L.Slices("deck", a, b, c);

        L.Prop("torii", "torii.png", ToriiX, 0, -30);
        L.Prop("speakers_left", "speaker_stack.png", 21.9, 0, -28, 4, 8); L.Prop("speakers_right", "speaker_stack.png", 32.1, 0, -28, 4, 8, flip: true);
        L.Prop("mirror_ball", "mirror_ball.png", 7.0, 6.1, -25, 8, 8, "top-center");
        L.Prop("loadout_altar", "loadout_altar.png", 6, 0, -20, 6, 8, interact: "loadout"); L.Prop("altar_incense", "incense.png", 7.05, 1.5, -21, 10, 8);
        L.Prop("venture_gate", "venture_gate.png", GateX, 0, -20, 12, 14, loop: false, autoplay: false, interact: "venture", idle: "venture_gate_idle.png");
        L.Prop("lava_lamp", "lava_lamp.png", 3.2, 0, -21, 8, 6);
        // Music: x 31 belongs to the speaker stack; 28 is the only free floor between 28 and 34.
        L.Save("rival_jukebox.png", Jukebox()); L.Prop("rival_jukebox", "rival_jukebox.png", JukeX, 0, -20, 6, 6, interact: "music");
        L.Save("relic_shelf.png", RelicShelf()); L.Prop("relic_shelf", "relic_shelf.png", ShelfX, 0, -20, 8, 7, interact: "relics");
        L.Save("arcade.png", Arcade()); L.Prop("arcade", "arcade.png", ArcadeX, 0, -20, 12, 8, interact: "rematch");
        // Ten katanas on a wheel between the closet and the gate. The game hangs and turns them (KatanaRack).
        KatanaWheel.Save(L, root); L.Prop("katana_rack", "katana_wheel.png", RackX, 0, -20, interact: "katanas"); L.Save("katana_halo.png", BladeGlow()); L.Save("katana_mote.png", Spark());
        // Outfit closet, under the hanging lantern.
        L.Save("closet.png", Closet()); L.Prop("closet", "closet.png", ClosetX, 0, -20, 6, 6, interact: "closet");
        foreach (var (x, y, i) in new[] { (1.6, 6.0, 0), (4.6, 6.0, 1), (ClosetX, 6.9, 3), (EndX, 6.4, 4), (PoleX, 6.6, 5) }) L.Prop("lantern_" + i, "lantern.png", x, y, -26, 6, 7, "top-center");
        L.Prop("banner", "banner.png", EndX, 0, -22, 6, 7);
        L.Prop("stone_lantern_a", "stone_lantern.png", 24.7, 0, -24); L.Prop("stone_lantern_b", "stone_lantern.png", 29.3, 0, -24, flip: true);
        L.Prop("fireflies_a", "fireflies.png", 25, .8, -23, 16, 4); L.Prop("fireflies_b", "fireflies.png", 34, 2, -23, 16, 3);
        L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", Width + .5, -2.5, 20, flip: true); L.Prop("home_wall", "edge_wall.png", HomeEnd + .5, -2.5, 21, flip: true);
        L.Platform("floor", 0, 0, Width, null); L.Platform("loft", 1, 2.5, 4, "deck");
        foreach (var (x, i) in new[] { (1.3, 0), (4.7, 1) }) L.Prop("post_" + i, "platform_post.png", x, 0, -12);

        L.Doc.spawns = new() { ["player"] = new(24, 0), ["dummy"] = new(DummyX, 0), ["loadout"] = new(6, 0), ["venture"] = new(GateX, 0), ["exit"] = new(GateX, 0), ["returnFromBoss"] = new(31.5, 0), ["music"] = new(JukeX, 0), ["relics"] = new(ShelfX, 0), ["rematch"] = new(ArcadeX, 0), ["closet"] = new(ClosetX, 0), ["katanas"] = new(RackX, 0), ["mantisDoor"] = new(DoorX, 0) };
        // Behind the home wall: seen only once all eight are beaten. The game puts these over the night.
        L.Save("dusk_sky.png", SkyLayer(L, true)); L.Save("dusk_far.png", Far(L, true)); L.Save("mantis_door.png", MantisDoor(1)); L.Save("mantis_door_rise.png", MantisDoor(0)); L.Save("mantis_door_idle.png", MantisDoor(2));
        L.Light(ToriiX, 5.6, "#ECC174", 7, .55); L.Light(DummyX, 4.2, "#F7BC52", 5.5, .7); L.Light(6, 3.4, "#F7BC52", 5.5, .8); L.Light(7, 4.8, "#F0227A", 3, .4); L.Light(GateX, 2.6, "#F0227A", 4, .6);
        L.Light(ClosetX, 5.9, "#F2B134", 3, .6); L.Light(EndX, 5.4, "#F2B134", 3, .6); L.Light(ClosetX, 1.7, "#F7BC52", 2.5, .5);
        L.Light(PoleX, 5.6, "#F2B134", 3, .6); L.Light(ShelfX, 1.8, "#7FE0C8", 2.5, .5); L.Light(ArcadeX, 2, "#6FB8FF", 2.5, .5);
        L.Light(RackX, 1.4, "#F7BC52", 2.8, .6); L.Light(RackX, 4.6, "#F7BC52", 5.5, .35); foreach (int side in new[] { -1, 1 }) L.Light(RackX + side * 4.1, 5.9, "#F7BC52", 3, .5);   // the blade he can reach, the whole wheel, its lanterns
        L.WriteJson(); return L;
    }

    static PixelCanvas SkyLayer(Location L, bool dusk = false)
    {
        var c = L.NewLayer(.92); int w = c.Width; c = new PixelCanvas(w + 192, c.Height);   // six units more on the right, for the drift at the katana wheel (SkyDrift)
        double mx = 396, my = 146, r = 94;
        c.Shade(0, 0, c.Width, 415, (x, y) => Pick(Sky, Math.Clamp(y / 330.0, 0, 1) * .98 + (Fbm(x / 90.0, y / 26.0, 4, 3) - .5) * .14, x, y));
        for (int i = 0; i < 150; i++) { int x = (int)(Hash(i, 0, 9) * w), y = (int)(Hash(i, 1, 9) * 210); c.Set(x, y, i % 9 == 0 ? C("C9D9C4") : C(i % 2 == 0 ? "35605F" : "254B4D")); if (i % 27 == 0) { c.Set(x - 1, y, C("4F807A")); c.Set(x + 1, y, C("4F807A")); c.Set(x, y - 1, C("4F807A")); c.Set(x, y + 1, C("4F807A")); } }
        for (int i = 0; i < 32; i++) c.Set(w + (int)(Hash(i, 0, 19) * 192), (int)(Hash(i, 1, 19) * 210), i % 9 == 0 ? C("C9D9C4") : C(i % 2 == 0 ? "35605F" : "254B4D"));
        Glow(c, mx, my, 190, 170, C("D98A4A"), .42, 1);
        // The moon is a record: grooves, two light wedges, a magenta label.
        c.Ellipse(new(mx, my), r, r, (u, v) =>
        {
            double d = Math.Sqrt(u * u + v * v) * r, a = Math.Atan2(v, u); int px = (int)(mx + u * r), py = (int)(my + v * r);
            if (d < 3) return Sky[2]; if (d < 20) return d > 18 ? C("5A1B3E") : d is > 9 and < 10.2 ? C("8E2858") : v * r + u * 6 < -2 ? C("C23A72") : C("9E2C60");
            if (d > r - 2) return Moon[4]; if (d < 23) return Moon[1];
            double wedge = Math.Pow(Math.Abs(Math.Cos(a - .85)), 9), t = .34 + wedge * .6 - v * .1; bool groove = (int)d % 4 == 0; bool gap = d is > 50 and < 53 || d is > 72 and < 75;
            return gap ? Moon[0] : Pick(Moon, t - (groove ? .25 : 0), px, py, .7);
        });
        // Flat woodblock clouds drift across the disc.
        void Cloud(double x, double y, double len, Rgba a, Rgba b) { for (int i = 0; i < 4; i++) { double l = len * (1 - i * .2), ox = (Hash(i, (int)x, 3) - .5) * 34; c.Limb(new(x - l / 2 + ox, y + i * 6 - 9), new(x + l / 2 + ox, y + i * 6 - 9), 4, 4, (t, s) => s > .45 ? b : a); } }
        Cloud(299, 128, 90, C("173138"), C("2A5254")); Cloud(493, 186, 130, C("1A3A41"), C("2F5C5C")); Cloud(90, 120, 130, C("112A31"), C("1B3E42")); Cloud(640, 130, 150, C("112A31"), C("1B3E42")); Cloud(560, 238, 170, C("25424C"), C("3D5F66")); Cloud(150, 226, 160, C("25424C"), C("3D5F66"));
        if (dusk) Dusk(c, true);
        return c;
    }

    static PixelCanvas Far(Location L, bool dusk = false)
    {
        var c = L.NewLayer(.7);
        double M(int x, double s, int seed, double amp) => (Fbm(x / s, .5, seed, 4) - .5) * amp;
        Columns(c, x => 258 - Math.Abs(Math.Sin(x / 128.0 + .6)) * 46 + M(x, 34, 21, 60), (x, y, d) => d < 1.5 ? C("5A4A70") : Pick(Ramp("3A3355 2E2F4B 24303F"), d / 90, x, y));
        Columns(c, x => 288 - Math.Abs(Math.Sin(x / 92.0 + 2.2)) * 34 + M(x, 22, 33, 44), (x, y, d) => d < 1.5 ? C("35565F") : Pick(Ramp("1F3A44 1A3039 15262E"), d / 70, x, y));
        // Pagoda, off the moon's axis.
        void Pagoda(int cx, int by, int tiers, double s)
        {
            var m = Ramp("0E1D24 142A31 1D3B41 2F565A");
            for (int i = 0; i < tiers; i++) { int hw = (int)((34 - i * 4.5) * s), y = by - (int)((i + 1) * 27 * s); c.Rect(cx - (int)(hw * .55), y + 8, (int)(hw * 1.1), (int)(24 * s), m[0]); for (int k = -1; k <= 1; k++) c.Rect(cx + (int)(k * hw * .34) - 2, y + (int)(16 * s), 4, 5, C(k == 0 ? "D98A3A" : "9A5A35")); Roof(c, cx, y, hw, (int)(10 * s), m, m[3], .3, 5); }
            int ty = by - (int)(tiers * 27 * s); c.Rect(cx, ty - 30, 2, 28, m[2]); for (int i = 0; i < 4; i++) c.Rect(cx - 3 + i / 2, ty - 12 - i * 4, 8 - i / 2 * 2, 1, m[3]);
        }
        Pagoda(311, 318, 5, 1.1); Pagoda(755, 320, 3, 1); Pagoda(905, 322, 4, .8); Pagoda(96, 321, 3, .8);
        // Town lights in the valley keep the lower band alive.
        for (int i = 0; i < 90; i++) { int x = (int)(Hash(i, 3, 41) * c.Width), y = 304 + (int)(Hash(i, 4, 41) * 28); c.Rect(x, y, 2, 1 + i % 2, C(i % 7 == 0 ? "B03A68" : i % 3 == 0 ? "B4743A" : "6A4A3C")); }
        if (dusk) Dusk(c, false);
        return c;
    }

    static PixelCanvas Mid(Location L)
    {
        const int Shift = 230; // keeps the hall behind the torii
        var c = L.NewLayer(.4); var m = Ramp("0B181D 10252A 173539 21494A");
        void Pine(double x, double by, double h, int seed)
        {
            c.Limb(new(x, by), new(x + 3, by - h * .9), 4, 1, m[0]);
            for (int i = 0; i < 9; i++)
            {
                double f = i / 8.0, y = by - h * (.24 + f * .76), hw = h * .27 * (1 - f * .82);
                for (int xx = (int)-hw; xx <= hw; xx++) { double u = Math.Abs(xx) / hw, y0 = y + u * u * 11 - 5 * (1 - u), n = Hash((int)(x + xx) / 2, i, seed) * 5; for (int yy = (int)y0; yy < y0 + 9 * (1 - u * .6) + n; yy++) c.Set((int)(x + xx), yy, yy - y0 < 1.5 ? m[3] : yy - y0 < 4 ? m[2] : m[1]); }
            }
        }
        foreach (var (x, h, s) in new[] { (-206, 190, 14), (-146, 150, 15), (-88, 226, 16), (-32, 170, 17), (30, 210, 1), (92, 160, 2), (150, 236, 3), (214, 150, 4), (268, 118, 5), (650, 128, 6), (706, 170, 7), (768, 240, 8), (830, 180, 9), (880, 226, 10), (940, 170, 11), (992, 232, 12), (1040, 190, 13) }) Pine(x + Shift, 340, h, s);
        // Main hall silhouette far behind the torii: the path's destination.
        var hall = Ramp("0D1A20 13272D 1C383D 2E5557");
        c.Rect(372 + Shift, 262, 152, 80, hall[0]);
        for (int i = 0; i < 6; i++) { int x = 380 + Shift + i * 24; c.Shade(x, 268, x + 16, 323, (a, b) => (a - x) % 6 == 5 || (b - 268) % 10 == 9 ? C("3A2430") : Pick(Ramp("4A2A30 74402F 9A5C36"), 1 - Math.Abs(b - 288) / 36.0, a, b)); }
        Roof(c, 448 + Shift, 226, 112, 32, hall, C("3D6A68"), .34, 12); c.Rect(364 + Shift, 330, 168, 12, hall[2]); c.Rect(364 + Shift, 330, 168, 1, hall[3]);
        // Low mist separates this layer from the lounge.
        c.Shade(0, 296, c.Width, 415, (x, y) => (y - 296) / 60.0 + (Fbm(x / 40.0, y / 9.0, 8, 3) - .5) * .7 > PixelCanvas.Bayer(x, y) * .9 + .25 ? C("1B3B40") : Rgba.Clear);
        return c;
    }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int X(double w) => Location.X(w); int Y(double w) => Location.Y(w);
        // Shrine fence: one quiet dark band behind every fighter.
        bool Path(int x) => x > X(24.9) && x < X(29.1); // the fence opens under the torii
        for (int x = 0; x < c.Width; x++) for (int y = Y(1.75); y < Y(0); y++)
        {
            if (Path(x)) continue;
            int k = x % 16; bool plank = k < 12; int topc = Y(1.75) + (k is 0 or 11 ? 2 : k is 1 or 10 ? 1 : 0); if (!plank || y < topc) continue;
            c.Set(x, y, k == 0 ? Teal[2] : k == 11 ? Teal[0] : (y + (x / 16) * 7) % 23 == 0 ? Teal[0] : y < topc + 1 ? Teal[3] : Teal[1]);
        }
        foreach (double h in new[] { 1.45, .5 }) c.Shade(0, Y(h), c.Width, Y(h) + 5, (x, y) => Path(x) ? Rgba.Clear : y == Y(h) ? Teal[3] : y == Y(h) + 5 ? Teal[0] : Teal[1]);
        foreach (int x in new[] { X(24.9) - 4, X(29.1) - 4 }) { c.Rect(x, Y(2), 9, Y(0) - Y(2), Teal[1]); c.Rect(x, Y(2), 2, Y(0) - Y(2), Teal[3]); c.Rect(x - 1, Y(2), 11, 3, Teal[2]); c.Rect(x - 1, Y(2), 11, 1, C("8E6E3C")); }
        // Stone path climbing to the hall
        for (int k = 0; k < 4; k++) { double hw = 62 - k * 9; int y = Y(0) - 7 - k * 6, pcx = X(ToriiX); c.Rect((int)(pcx - hw), y, (int)(hw * 2), 7, Stone[1]); c.Rect((int)(pcx - hw), y, (int)(hw * 2), 1, Stone[3]); for (int i = (int)(pcx - hw) + 11 + k * 5; i < pcx + hw; i += 27) c.Rect(i, y + 1, 1, 5, Stone[0]); }
        // Hedge and grass at the foot.
        Columns(c, x => Y(.42) + (Fbm(x / 7.0, 2, 14, 3) - .5) * 17, (x, y, d) => y >= Y(0) || Math.Abs(x - X(ToriiX)) < 64 ? Rgba.Clear : d < 1.2 ? Teal[3] : Hash(x / 2, y / 2, 5) > .82 ? Teal[2] : Teal[0]);
        Lounge(c, X, Y); Dojo(c, X, Y); Terrace(c, X, Y);
        // String lights link lounge, torii and gate.
        void Wire(double x0, double y0, double x1, double y1, double sag, int n)
        {
            Pt P(double t) => new(X(x0) + (X(x1) - X(x0)) * t, Y(y0) + (Y(y1) - Y(y0)) * t + sag * 4 * t * (1 - t));
            for (int i = 0; i < 60; i++) c.Line(P(i / 60.0), P((i + 1) / 60.0), Teal[0]);
            for (int i = 1; i < n; i++) { var p = P((double)i / n); var q = i % 3 == 0 ? C("C2407A") : i % 3 == 1 ? C("D89A3C") : C("3C9488"); c.Rect((int)p.X - 1, (int)p.Y + 1, 3, 4, q); c.Set((int)p.X, (int)p.Y + 2, Rgba.Lerp(q, Cream, .6)); }
        }
        Wire(9.6, 6.6, 23.2, 6.3, 16, 14); Wire(30.8, 6.3, PoleX, 6.7, 24, 13); Wire(PoleX, 6.7, ClosetX, 7.0, 20, 11); Wire(ClosetX, 7.0, EndX + .1, 6.6, 26, 21);
        // Poles hold the lanterns between the devices and by the gate.
        foreach (double px in new[] { PoleX, ClosetX, EndX + .1 }) { c.Rect(X(px) - 2, Y(7.2), 5, Y(0) - Y(7.2), Wood[1]); c.Rect(X(px) - 2, Y(7.2), 1, Y(0) - Y(7.2), Wood[3]); c.Rect(X(px) - 12, Y(7.0), 25, 4, Wood[2]); c.Rect(X(px) - 12, Y(7.0), 25, 1, Wood[4]); }
        Glow(c, X(ClosetX), Y(5.9), 78, 90, C("F2B134"), .5); Glow(c, X(PoleX), Y(5.6), 78, 90, C("F2B134"), .5); Glow(c, X(EndX), Y(5.4), 78, 90, C("F2B134"), .5); Glow(c, X(ShelfX), Y(1.6), 80, 70, C("5FC8B4"), .3); Glow(c, X(ArcadeX), Y(1.8), 80, 70, C("5AA0F0"), .3); Glow(c, X(GateX), Y(1.5), 120, 70, Mag, .35); Glow(c, X(RackX), Y(2.6), 150, 100, C("D98A4A"), .3);
        return c;
    }

    /// <summary>Open listening pavilion at the left end: wallpaper, record shelves, sofa.</summary>
    static void Lounge(PixelCanvas c, Func<double, int> X, Func<double, int> Y)
    {
        int l = X(-1), r = X(9), t = Y(6.3), b = Y(0);
        // 70s ring wallpaper, low contrast.
        c.Shade(l, t, r - 1, b - 1, (x, y) => { int gx = ((x % 32) + 32) % 32 - 16, gy = (y - t + (x / 32 % 2) * 16) % 32 - 16; double d = Math.Sqrt(gx * gx + gy * gy); return d < 4 ? C("5A2E38") : d < 8 ? C("33202E") : d < 12 ? C("48283A") : C("2B1C2A"); });
        c.Rect(l, Y(1.3), r - l, b - Y(1.3), Wood[1]); c.Rect(l, Y(1.3), r - l, 2, Wood[3]);
        for (int x = l; x < r; x += 20) { c.Rect(x + 3, Y(1.3) + 7, 14, 26, Wood[0]); c.Rect(x + 3, Y(1.3) + 33, 14, 1, Wood[2]); }
        // Shoji window, softly lit from behind.
        int sx = X(5.1), sy = Y(5.0); c.Rect(sx - 3, sy - 3, 102, 70, Wood[0]);
        c.Shade(sx, sy, sx + 95, sy + 63, (x, y) => (x - sx) % 24 is 22 or 23 || (y - sy) % 16 == 15 ? Wood[2] : Pick(Ramp("5A3033 7E4636 A8683C C08A4C"), .95 - Math.Sqrt(Math.Pow((x - sx - 48) / 70.0, 2) + Math.Pow((y - sy - 24) / 60.0, 2)), x, y));
        for (int i = 0; i < 3; i++) c.Limb(new(sx + 60 + i * 9, sy + 64), new(sx + 66 + i * 11, sy + 14 + i * 9), 1, .6, C("5E3536")); // bamboo shadow
        // Record shelves above and below the loft.
        void Shelf(int x, int y, int w, int seed)
        {
            c.Rect(x, y - 22, w, 24, Wood[0]); c.Rect(x, y, w, 3, Wood[3]); c.Rect(x, y, w, 1, Wood[4]);
            string[] cols = { "6E2A4C", "2C5A58", "8A5A34", "4A2348", "9A7440", "2B3F52" };
            for (int i = x + 1; i < x + w - 2; i += 3) { int h = 17 + (int)(Hash(i, seed, 2) * 4); var q = C(cols[(int)(Hash(i, seed, 1) * 6)]); c.Rect(i, y - h, 2, h, q); c.Set(i, y - h + 3, Rgba.Lerp(q, Cream, .4)); }
        }
        Shelf(X(.6), Y(4.0), 118, 1); Shelf(X(.6), Y(5.05), 118, 2); Shelf(X(.9), Y(1.55), 60, 3);
        // Framed gold record.
        foreach (double gx in new[] { 8.5 }) { int x = X(gx), y = Y(3.9); c.Rect(x - 11, y - 14, 22, 28, Wood[4]); c.Rect(x - 9, y - 12, 18, 24, Wood[0]); c.Ellipse(new(x, y - 1), 8, 8, (u, v) => u * v > .12 ? C("E0A94A") : C("A87434")); c.Ellipse(new(x, y - 1), 2.5, 2.5, C("7A2450")); }
        // Curved plum sofa.
        int fx = X(1.0), fy = Y(0);
        c.Poly(PixelCanvas.Smooth(new Pt[] { new(fx, fy), new(fx - 4, fy - 26), new(fx + 8, fy - 34), new(fx + 50, fy - 33), new(fx + 60, fy - 24), new(fx + 58, fy) }), (x, y) => y < fy - 29 ? C("7A3560") : (x - fx) % 13 == 0 ? C("341A34") : C("55264A"));
        c.Rect(fx - 4, fy - 15, 66, 11, C("6A2E56")); c.Rect(fx - 4, fy - 15, 66, 2, C("8E4068")); c.Rect(fx - 1, fy - 4, 4, 4, Wood[4]); c.Rect(fx + 54, fy - 4, 4, 4, Wood[4]);
        c.Rect(fx + 8, fy - 25, 13, 11, C("B07A38")); c.Rect(fx + 8, fy - 25, 13, 2, C("D09A4C")); c.Rect(fx + 40, fy - 25, 12, 11, C("2C625E")); c.Rect(fx + 40, fy - 25, 12, 2, C("3F857C"));
        // Posts and the curved roof.
        foreach (double p in new[] { .15, 4.95, 8.95 }) { int x = X(p); c.Rect(x - 5, t, 10, b - t, Red[1]); c.Rect(x - 5, t, 2, b - t, Red[3]); c.Rect(x + 3, t, 2, b - t, Red[0]); c.Rect(x - 6, b - 12, 12, 12, Ink); c.Rect(x - 6, b - 13, 12, 1, C("8E6430")); }
        c.Rect(l, t, r - l + 10, 9, Red[2]); c.Rect(l, t, r - l + 10, 2, Red[3]); c.Rect(l, t + 9, r - l + 10, 3, Red[0]);
        for (int x = l + 6; x < r; x += 26) c.Rect(x, t + 3, 6, 4, C("8E6430"));
        Glow(c, X(6), Y(3.6), 190, 130, C("F2A03C"), .5); Glow(c, X(1.6), Y(5), 90, 80, C("F2A03C"), .4);
        c.Shade(l, t + 12, r, t + 26, (x, y) => (t + 26 - y) / 15.0 > PixelCanvas.Bayer(x, y) ? C("180F1B") : Rgba.Clear); // eave shadow
        Roof(c, X(3.6), Y(8.3), 208, 58, Ramp("0C171D 13262C 1C393E 2D5A5C"), C("A87A38"), .34, 22);
    }

    /// <summary>Woven straw with a hemmed edge, laid flush into the planks.</summary>
    static Rgba Mat(int fromLeft, int fromRight, int y)
    {
        int end = Math.Min(fromLeft, fromRight); if (end < 1 || y == 11) return Ink;
        if (end < 7) return y == 0 ? C("F06AA0") : y > 8 || end is 1 or 6 ? C("6A1A44") : (fromLeft + y) % 5 == 0 ? C("D89A3C") : C("A8285E");
        int k = fromLeft % 54; if (y == 0) return C("F0E2AC"); if (y == 1) return C("BFA45C"); if (k is 0 or 1) return C("3A3A26");
        return (fromLeft / 2 + y / 2) % 2 == 0 ? C(y > 8 ? "5A5630" : "767040") : C(y > 8 ? "4A4628" : "646036");
    }

    /// <summary>The practice corner: a folding screen with a seventies sunrise, a curtain over it, a sign, and wooden swords.</summary>
    static void Dojo(PixelCanvas c, Func<double, int> X, Func<double, int> Y)
    {
        int l = X(11), r = X(19), t = Y(4.35), b = Y(0), mid = X(DummyX), sun = Y(.55);
        var arcs = new[] { "57283C", "44224A", "2F2A4A", "223A4A", "1D3F42", "1B2C34" };
        c.Rect(l - 2, t - 2, r - l + 4, b - t + 2, Wood[0]);
        c.Shade(l, t, r - 1, b - 1, (x, y) =>
        {
            int fold = (x - l) % 64; if (fold is 0 or 63) return Wood[1]; if (y < t + 3 || y > b - 7) return Wood[2];
            double d = Math.Sqrt(Math.Pow(x + .5 - mid, 2) + Math.Pow(y + .5 - sun, 2)); int band = (int)((d - 34) / 13);
            var q = d < 34 ? C("6A2E3A") : band < arcs.Length ? ((d - 34) % 13 < 1.2 ? C("241826") : C(arcs[band])) : C("241C2C");
            return (x - l) / 64 % 2 == 0 ? q : Rgba.Lerp(q, Ink, .22);
        });
        // Posts, beam and a short curtain.
        foreach (double p in new[] { 10.75, 19.25 }) { int x = X(p); c.Rect(x - 4, Y(5.75), 8, b - Y(5.75), Red[1]); c.Rect(x - 4, Y(5.75), 2, b - Y(5.75), Red[3]); c.Rect(x + 2, Y(5.75), 2, b - Y(5.75), Red[0]); c.Rect(x - 5, b - 11, 10, 11, Ink); c.Rect(x - 5, b - 12, 10, 1, C("8E6430")); }
        c.Rect(X(10.4), Y(5.6), X(19.6) - X(10.4), 7, Red[2]); c.Rect(X(10.4), Y(5.6), X(19.6) - X(10.4), 2, Red[3]); c.Rect(X(10.4), Y(5.6) + 6, X(19.6) - X(10.4), 1, Red[0]);
        int top = Y(5.6) + 7, wide = (X(19.1) - X(10.9)) / 8;
        for (int k = 0; k < 8; k++)
        {
            if (k is 3 or 4) continue; // room for the sign
            int x0 = X(10.9) + k * wide; c.Shade(x0, top, x0 + wide - 3, top + 26, (x, y) => { double v = y - top + 3 * Math.Sin((x - x0) / (wide - 3.0) * Math.PI); return v > 26 ? Rgba.Clear : v > 22 ? C("8A5A34") : v > 17 ? C("8E3A34") : v > 12 ? C("7A2450") : x - x0 < 2 ? C("4A2440") : C("3A2038"); });
        }
        // Sign: two crossed wooden swords under a star.
        int sx = mid - 32, sy = top + 5; foreach (int x in new[] { mid - 22, mid + 21 }) c.Rect(x, top, 1, 6, C("8E6430"));
        c.Rect(sx, sy, 64, 30, Ink); c.Rect(sx + 1, sy + 1, 62, 28, Wood[3]); c.Rect(sx + 1, sy + 1, 62, 1, Wood[4]); c.Rect(sx + 3, sy + 3, 58, 24, Wood[1]);
        foreach (int s in new[] { -1, 1 }) { c.Limb(new(mid - s * 20, sy + 24), new(mid + s * 20, sy + 7), 1.6, 1.2, C("C98C45")); c.Limb(new(mid - s * 20, sy + 24), new(mid - s * 12, sy + 20.6), 1.8, 1.8, C("A8285E")); }
        c.Poly(Enumerable.Range(0, 10).Select(k => { double a = k * Math.PI / 5, d = k % 2 == 0 ? 9 : 4.2; return new Pt(mid + Math.Sin(a) * d, sy + 14 - Math.Cos(a) * d); }).ToList(), C("E0A94A"));
        // Wooden swords in a rack beside the screen.
        int rx = X(19.95); c.Rect(rx - 9, Y(1.5), 30, 3, Wood[3]); c.Rect(rx - 9, Y(.55), 30, 3, Wood[3]);
        for (int k = 0; k < 4; k++) { int x = rx - 6 + k * 7; c.Rect(x, Y(2.2) + k % 2 * 3, 3, Y(.2) - Y(2.2), k % 2 == 0 ? C("8A5A36") : C("6E4430")); c.Rect(x, Y(2.2) + k % 2 * 3, 1, Y(.2) - Y(2.2), C("AE7A48")); c.Rect(x, Y(.9), 3, 2, C("8E2858")); }
        Glow(c, mid, Y(2.4), 170, 100, C("F2A03C"), .12);
    }

    /// <summary>The same picture an hour before night: every shade keeps its place and gets a warm one instead.</summary>
    static void Dusk(PixelCanvas c, bool sky)
    {
        var warm = Ramp(sky ? "3A1E3C 5A2A46 84384A B0523F D9803C F2B04E FCDC92 FFF3CC" : "2E1B34 4A2742 6E3546 9C4C44 C97844 E9AE62 FBE0A6");
        c.Shade(0, 0, c.Width - 1, c.Height - 1, (x, y) =>
        {
            var q = c.Get(x, y); if (q.A == 0) return Rgba.Clear;
            double l = (q.R * .32 + q.G * .52 + q.B * .16) / 255.0, low = sky ? Math.Clamp(y / 330.0, 0, 1) * .42 : .04;
            return Pick(warm, Math.Clamp(l * (sky ? .92 : 1.25) + low, 0, 1), x, y, .5).WithAlpha(q.A);
        });
    }

    /// <summary>The terrace past the gate: where the eight gather, and where his door comes out of the ground.</summary>
    static void Terrace(PixelCanvas c, Func<double, int> X, Func<double, int> Y)
    {
        int b = Y(0), mid = X(DoorX);
        // Broad steps under the door.
        for (int k = 0; k < 3; k++) { int hw = 118 - k * 16, y = b - 6 - k * 6; c.Rect(mid - hw, y, hw * 2, 6, Stone[2]); c.Rect(mid - hw, y, hw * 2, 1, Stone[4]); for (int i = mid - hw + 14 + k * 7; i < mid + hw; i += 33) c.Rect(i, y + 1, 1, 5, Stone[0]); }
        // Two poles carry a line with a pennant for each of the eight.
        double[] poles = { DoorX - 11.1, DoorX - 2.65, DoorX + 2.65, DoorX + 12.9 }; foreach (double p in poles) { int x = X(p); c.Rect(x - 3, Y(6.9), 6, b - Y(6.9), Red[1]); c.Rect(x - 3, Y(6.9), 2, b - Y(6.9), Red[3]); c.Rect(x - 5, Y(6.9) - 3, 10, 4, C("A87A38")); c.Rect(x - 5, b - 9, 10, 9, Ink); }
        string[] colors = { "FF7A1A", "2EF58A", "C98A4B", "E8688A", "FF9AC8", "9B6CFF", "8CCB3F", "3FA9F5" }; double[] places = { -8.8, -6.8, -5.1, -3.35, 3.35, 5.1, 7.2, 9.1 };   // as in ShrineGathering.Rivals
        foreach (var (x0, x1, first) in new[] { (poles[0], poles[1], 0), (poles[2], poles[3], 4) })
        {
            Pt P(double t) => new(X(x0) + (X(x1) - X(x0)) * t, Y(6.7) + 60 * t * (1 - t)); for (int i = 0; i < 60; i++) c.Line(P(i / 60.0), P((i + 1) / 60.0), Teal[0]);
            for (int i = 0; i < 4; i++)
            {
                double at = DoorX + places[first + i]; var p = P((at - x0) / (x1 - x0)); var q = Rgba.Lerp(C(colors[first + i]), Ink, .42); int px = (int)p.X, py = (int)p.Y;
                c.Shade(px - 11, py, px + 11, py + 44, (x, y) => { double v = y - py, u = Math.Abs(x - px); return v > 44 - u * 1.1 ? Rgba.Clear : v < 2 ? C("A87A38") : u > 9 ? Rgba.Lerp(q, Ink, .45) : v is > 34 and < 37 ? Rgba.Lerp(q, Cream, .35) : q; });
                c.Ellipse(new(px, py + 18), 6.5, 6.5, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d < .2 ? q : d < .45 ? Rgba.Lerp(q, Cream, .55) : d is > .66 and < .76 ? Rgba.Lerp(q, Ink, .55) : Rgba.Lerp(q, Ink, .72); });
            }
        }
        // Low stone lamps between the guests and the steps.
        foreach (double p in new[] { DoorX - 2.5, DoorX + 2.5 }) Glow(c, X(p), Y(1.2), 60, 50, C("F2B134"), .3);
    }

    /// <summary>His door: marble and gold, straight out of the lobby. 160 x 224, twelve frames. 0: it comes out of the ground, 1: it opens, 2: it stands open.</summary>
    static PixelCanvas MantisDoor(int mode) => PixelCanvas.Strip(Frames(mode == 2 ? 8 : 12, 160, 224, (c, f, t) =>
    {
        double u = f / 11.0, open = mode == 2 ? 1 : mode == 0 ? 0 : Pop.Soft(0, 1, Math.Max(0, (f - 1.5) / 9.5)); int sunk = mode == 0 ? (int)Math.Round((1 - u * u * (3 - 2 * u)) * 216) : 0;
        const int x0 = 26, x1 = 134, y0 = 62, foot = 216; var d = new PixelCanvas(160, 224); int slide = (int)(open * 46);
        d.Shade(0, 0, 159, 223, (x, y) =>
        {
            int m = Math.Min(x, 159 - x); if (y >= foot) return m < 4 ? Rgba.Clear : y == foot ? Hit.White : Pick(Hit.Cold, .74 - (y - foot) * .05, x, y, .3);
            if (x >= x0 && x < x1 && y >= y0)
            {
                bool left = x < 80; int lx = left ? x + slide : x - slide; bool leaf = left ? lx < 80 : lx >= 80;
                if (!leaf)
                {   // light, and nothing to be seen in it
                    double v = (y - y0) / (double)(foot - y0), w = Math.Abs(x + .5 - 80) / 54; double ray = Math.Sin(Math.Atan2(y - y0 + 30, x - 80) * 22 + (mode == 2 ? t * Math.Tau : 0)) * .05; return Pick(Hit.Gilt, .99 - w * .26 - v * .14 + ray, x, y, .6);
                }
                int e = left ? 79 - lx : lx - 80; if (e == 0) return Hit.Gilt[1]; if (e < 3) return Hit.Gilt[7];
                double dx = lx + .5 - 80, dy = y + .5 - 138, r = Math.Sqrt(dx * dx + dy * dy), an = Math.Atan2(dy, dx);
                if (r < 40) { if (r > 38) return Hit.Gilt[7]; if (r > 36) return Hit.Gilt[1]; if (r < 12) return r > 10 ? Hit.Gilt[1] : r < 2 ? Hit.Gilt[0] : Pick(Ramp("2F5D33 4E8A3E 7BC950 A8E37C"), .62 - dy * .03, x, y, .2); return Pick(Hit.Gilt, .44 + Math.Pow(Math.Abs(Math.Cos(an + .85)), 6) * .5 + ((int)r % 3 == 0 ? -.16 : 0), x, y, .3); }
                int px = Math.Min(e, 53 - e), py = Math.Min(y - y0, foot - 1 - y); int q = Math.Min(px, py); if (q is > 6 and < 9) return Hit.Gilt[q == 7 ? 6 : 3];
                return Pick(Hit.Cold, .86 - (y - y0) * .0011 - (q < 7 ? .06 : 0), x, y, .3);
            }
            if (y >= y0 - 8)
            {   // frame
                if (m < 4) return Rgba.Clear; int j = m - 4; if (y < y0) return Hit.Metal((y - y0 + 4) / 4.0, x, y);
                return j < 1 ? Hit.White : j < 11 ? Pick(Hit.Cold, .86 - j * .022 - ((y / 26) % 2 == 0 ? .03 : 0) - (y % 26 == 0 ? .2 : 0), x, y, .3) : j == 11 ? Hit.Cold[2] : j < 20 ? Hit.Metal((j - 16) / 4.0, x, y) : Hit.Gilt[1];
            }
            // The fan above: two folded claws of gold meet over a green half record.
            double fx = x + .5 - 80, fy = y0 - 8 - (y + .5), fd = Math.Sqrt(fx * fx / 2.1 + fy * fy); if (fd > 52) return Rgba.Clear; if (fd > 47) return Hit.Metal((fd - 49.5) / 2.5, x, y); if (fd < 13) return fd > 11 ? Hit.Gilt[1] : Pick(Ramp("2F5D33 4E8A3E 7BC950 A8E37C"), .8 - fd * .04, x, y, .2);
            double a2 = Math.Atan2(fy, fx / 1.45) / Math.PI * 12; double fr = a2 - Math.Floor(a2); return fr < .12 ? Hit.Gilt[2] : Pick(Hit.Cold, fr < .55 ? .88 : .72, x, y, .2);
        });
        d.Outline(Ink);
        for (int y = 0; y < 224 - sunk; y++) for (int x = 0; x < 160; x++) { var q = d.Get(x, y); if (q.A > 0) c.Set(x, y + sunk, q); }
        if (mode == 0 && f < 11) for (int i = 0; i < 26; i++) { double a = Hash(i, f, 3); int px = 8 + (int)(Hash(i, 1, 5) * 144), h = 2 + (int)(a * 9); c.Rect(px, 224 - h - (int)(Hash(i, f, 9) * 10), 2 + i % 2, 2, i % 3 == 0 ? Hit.Gilt[6] : i % 3 == 1 ? Stone[3] : Stone[4]); }
    }));

    static PixelCanvas Ground(Location L)
    {
        var c = new PixelCanvas(L.NewLayer(0).Width, 80);
        int m0 = Location.X(MatLeft), m1 = Location.X(MatRight);
        c.Shade(0, 0, c.Width, 79, (x, y) =>
        {
            if (x >= m0 && x < m1 && y < 12) return Mat(x - m0, m1 - 1 - x, y);
            if (y < 2) return y == 0 ? C("F4CF86") : C("C98C45");
            if (y < 12) { int k = x % 40; return k == 0 ? Wood[0] : y == 2 ? Wood[4] : y > 9 ? Wood[1] : (Fbm(x / 26.0, y / 1.6 + x / 40 * 5, 6, 2) > .55 ? Wood[3] : Wood[2]); }
            if (y < 15) return Ink;
            if (y < 29)
            {   // Inlaid dance-floor tiles, dimmed so they read as trim.
                int k = x % 32, id = x / 32 % 4; if (k < 3 || k > 28 || y is 15 or 28) return Stone[0]; var q = new[] { "7E2450", "8C6230", "245E5A", "4E2A50" }[id]; bool e = k == 3 || y == 16;
                return e ? Rgba.Lerp(C(q), Cream, .35) : (k + y) % 9 == 0 ? Rgba.Lerp(C(q), Cream, .12) : k > 26 || y > 25 ? Rgba.Lerp(C(q), Ink, .4) : C(q);
            }
            int row = (y - 29) / 17, bx = (x + row * 21) % 42, by = (y - 29) % 17;
            if (bx == 0 || by == 0) return Stone[0]; double fade = (y - 29) / 60.0; double n = Hash((x + row * 21) / 42, row, 3) * .3 + Fbm(x / 9.0, y / 5.0, 12, 2) * .3;
            return by == 1 ? Pick(Stone, .55 - fade * .5, x, y, 0) : Pick(Stone, .2 + n - fade * .5, x, y, .4);
        });
        return c;
    }

    static PixelCanvas Foreground(Location L)
    {
        var c = L.NewLayer(-.25); var d = Ramp("060D11 0A161B 10242A"); int w = c.Width;
        // Pine boughs hang from the top corners; grass stays under the floor line.
        void Bough(double x0, double y0, double x1, double y1, int seed)
        {
            c.Limb(new(x0, y0), new(x1, y1), 6, 2, (t, s) => s < -.3 ? d[2] : d[0]);
            for (int i = 0; i < 9; i++) { double t = .15 + i * .1, px = x0 + (x1 - x0) * t, py = y0 + (y1 - y0) * t + (Hash(i, seed, 1) - .4) * 18; double rw = 16 + Hash(i, seed, 2) * 12; for (int k = 0; k < 30; k++) { double a = Math.PI + k * Math.PI / 29; c.Line(new(px, py + 5), new(px + Math.Cos(a) * rw, py + 5 + Math.Sin(a) * rw * .55), k % 4 == 0 ? d[2] : k % 2 == 0 ? d[1] : d[0]); } }
        }
        Bough(-10, 34, 150, 74, 1); Bough(-10, 80, 74, 104, 2); Bough(w + 10, 30, w - 170, 70, 3); Bough(w + 10, 84, w - 70, 112, 4);
        Columns(c, x => 392 - 14 * Math.Pow(Fbm(x / 60.0, 1, 3, 2), 1) - Hash(x / 2, 0, 4) * 10 * Fbm(x / 25.0, 1, 8, 2), (x, y, q) => q < 1 ? d[2] : d[0]);
        return c;
    }

    static PixelCanvas Torii()
    {
        var c = new PixelCanvas(384, 250); double cx = 192; int g = 250;
        void Post(double xt, double xb) => c.Shade(0, 40, 383, g - 1, (x, y) =>
        {
            double t = (y - 40) / (g - 41.0), px = xt + (xb - xt) * t, hw = 9 + t * 2, s = (x + .5 - px) / hw; if (Math.Abs(s) > 1) return Rgba.Clear;
            if (y > g - 26) return s < -.6 ? C("1F3038") : Ink; if (y > g - 29) return Gold;
            return Math.Abs(s) > .84 ? Red[4] : Pick(Red, .62 - Math.Abs(s + .15) * .45, x, y, 0);
        });
        Post(80, 72); Post(304, 312);
        // Lower beam with wedges
        c.Rect(44, 76, 296, 14, Red[2]); c.Rect(44, 76, 296, 2, Red[4]); c.Rect(44, 87, 296, 3, Red[0]);
        foreach (int x in new[] { 60, 92, 284, 316 }) { c.Rect(x, 73, 8, 20, Ink); c.Rect(x, 73, 8, 1, Gold); }
        foreach (int x in new[] { 44, 334 }) c.Rect(x, 76, 6, 14, C("B9853A"));
        // Curved double lintel
        c.Shade(0, 0, 383, 60, (x, y) =>
        {
            double u = Math.Abs(x + .5 - cx) / 186; if (u > 1) return Rgba.Clear; double lift = 16 * Math.Pow(u, 2.6), y0 = 24 - lift, v = y - y0; if (v < 0 || v > 28 - u * 2) return Rgba.Clear;
            if (u > .965) return Gold; return v < 2 ? C("4F7A7A") : v < 9 ? C("14242B") : v < 11 ? Gold : v < 14 ? Red[4] : v < 22 ? Red[3] : v < 26 ? Red[2] : Red[0];
        });
        // Rope and paper streamers
        for (int x = 84; x < 300; x++) { double u = (x - 192) / 108.0, y = 96 + 13 * (1 - u * u), th = 3 + 2.5 * (1 - u * u); for (int k = (int)-th; k <= th; k++) c.Set(x, (int)y + k, ((x + k * 2) % 9 + 9) % 9 < 2 ? C("6B4A34") : k < 0 ? C("E2BE83") : C("AF8452")); }
        foreach (int x in new[] { 108, 146, 238, 276 }) { double u = (x - 192) / 108.0; int y = (int)(96 + 13 * (1 - u * u)) + 5; for (int i = 0; i < 3; i++) { c.Rect(x - 5 + i * 3, y + i * 7, 8, 8, i % 2 == 0 ? Cream : C("C9BFA8")); c.Rect(x - 5 + i * 3, y + i * 7 + 7, 8, 1, C("7E8A84")); } }
        return c;
    }

    static PixelCanvas Stack() => PixelCanvas.Strip(Frames(4, 80, 144, (c, i, t) =>
    {
        double p = new[] { 1, .5, 0, .25 }[i];
        Cabinet(c, 2, 74, 76, 70, Cab, Gold, C("C93A72"), new[] { 28.0 }, p);
        Cabinet(c, 6, 28, 68, 46, Cab, Gold, C("D89A3C"), new[] { 15.0 }, -p);
        Cabinet(c, 14, 6, 52, 22, Cab, Gold, C("3C9488"), new[] { 6.0 }, 0);
        c.Outline(Ink);
    }));

    static PixelCanvas Lantern() => PixelCanvas.Strip(Frames(6, 64, 72, (c, i, t) =>
    {
        double f = new[] { 0, .05, -.04, .07, .01, -.06 }[i];
        c.Rect(31, 0, 2, 14, Ink); c.Rect(25, 13, 14, 4, Ink); c.Rect(25, 13, 14, 1, Gold);
        c.Ellipse(new(32, 32), 14, 16, (u, v) => { int y = (int)(v * 16 + 32); double k = .92 + f - (u * u * .6 + v * v * .35); return y % 4 == 0 ? Pick(Warm, k - .2, 0, 0, 0) : Pick(Warm, k, (int)(u * 14 + 40), y, .3); });
        c.Ellipse(new(32, 32), 5, 5, (u, v) => { double d = u * u + v * v; return d < .12 ? Warm[4] : C("9A2350"); });
        c.Rect(25, 47, 14, 4, Ink); c.Rect(25, 47, 14, 1, Gold); c.Rect(31, 51, 2, 3, Gold); c.Rect(30, 54, 4, 9 + i % 2, Mag); c.Rect(30, 54, 1, 9, C("8E1B52"));
        c.Outline(Ink); Halo(c, 32, 33, 31 + f * 30, C("F2A03C"), 74);
    }));

    static PixelCanvas Banner() => PixelCanvas.Strip(Frames(6, 40, 112, (c, i, t) =>
    {
        c.Rect(4, 2, 2, 110, Wood[3]); c.Rect(6, 2, 1, 110, Wood[1]); c.Rect(3, 0, 4, 3, Gold); c.Rect(4, 5, 28, 2, Wood[4]);
        for (int y = 7; y < 92; y++)
        {
            double a = (y - 7) / 85.0; int o = (int)Math.Round(Math.Sin(t * Tau - a * 5) * 3 * a);
            for (int x = 0; x < 24; x++)
            {
                double fold = Math.Sin(t * Tau - a * 5 + x * .25); var q = fold > .5 ? C("C22A68") : fold < -.6 ? C("761C48") : C("9E2459"); int yy = y - 7;
                double dx = x - 11.5, dy = yy - 22, d = Math.Sqrt(dx * dx + dy * dy); if (d < 9) q = d < 2 ? Ink : d < 4 ? Mag : C("E6A83A"); else if (yy is > 40 and < 72 && ((yy + (int)Math.Abs(dx)) % 11) < 3 && Math.Abs(dx) < 9) q = C("E6A83A"); else if (x is 1 or 22 || yy > 80) q = C("D9A04A");
                if (yy > 80 && (x % 6 > 3)) continue; c.Set(7 + x + o, y, q);
            }
        }
        c.Outline(Ink);
    }));

    static PixelCanvas MirrorBall() => PixelCanvas.Strip(Frames(8, 72, 76, (c, i, t) =>
    {
        c.Rect(35, 0, 2, 20, C("8A6A3A")); c.Rect(32, 18, 8, 4, Gold);
        c.Ellipse(new(36, 42), 21, 21, (u, v) =>
        {
            double z = Math.Sqrt(Math.Max(0, 1 - u * u - v * v)), lat = Math.Asin(Math.Clamp(v, -1, 1)), lon = Math.Atan2(u, z) + t * Tau / 14; int a = (int)Math.Floor(lon / (Tau / 14)), b = (int)Math.Floor(lat / (Math.PI / 9));
            double fa = lon / (Tau / 14) - a, fb = lat / (Math.PI / 9) - b; if (fa < .13 || fb < .13) return C("10222B");
            double lit = .35 - v * .35 - u * .18 + z * .1 + (Hash(((a - (int)0) % 14 + 14) % 14, b, 3) - .5) * .5; if (Hash(((a % 14) + 14) % 14, b * 3 + i, 8) > .93) return C("FFF6DC");
            return Pick(Ramp("16303A 24505A 3F8088 86B8B0 E3E3C6"), lit, 0, 0, 0);
        });
        for (int k = 0; k < 3; k++) if ((i + k * 3) % 8 < 2) { int x = 24 + k * 11, y = 33 + k * 7 % 12, r = (i + k * 3) % 8 == 0 ? 5 : 3; c.Rect(x - r, y, r * 2 + 1, 1, C("FFF6DC")); c.Rect(x, y - r, 1, r * 2 + 1, C("FFF6DC")); }
        c.Outline(Ink); Halo(c, 36, 42, 34, C("E58AB0"), 46);
    }));

    static PixelCanvas Altar() => PixelCanvas.Strip(Frames(6, 112, 96, (c, i, t) =>
    {
        // Sword rest with a katana
        c.Rect(30, 26, 4, 30, Wood[3]); c.Rect(78, 26, 4, 30, Wood[3]); c.Rect(27, 28, 5, 5, Gold); c.Rect(80, 28, 5, 5, Gold);
        for (int x = 14; x < 98; x++) { int y = 24 - (int)(6 * Math.Sin((x - 14) / 84.0 * Math.PI) * .7); if (x < 36) { c.Rect(x, y - 1, 1, 5, (x / 3) % 2 == 0 ? Mag : C("7A1D48")); } else { c.Rect(x, y - 1, 1, 5, C("12242B")); c.Set(x, y - 1, C("4F8A88")); if (x is 60 or 61 or 92 or 93) c.Rect(x, y - 1, 1, 5, Gold); } }
        c.Rect(35, 16, 3, 10, Gold);
        // DJ altar table
        c.Rect(6, 54, 100, 9, Wood[3]); c.Rect(6, 54, 100, 2, C("E0A85A")); c.Rect(6, 61, 100, 2, Wood[1]);
        c.Rect(12, 63, 88, 33, Red[1]); c.Rect(12, 63, 88, 2, Red[0]); for (int k = 0; k < 3; k++) { c.Rect(17 + k * 28, 69, 22, 21, Red[2]); c.Rect(17 + k * 28, 69, 22, 1, Red[3]); c.Rect(17 + k * 28, 89, 22, 1, Red[0]); }
        c.Ellipse(new(56, 79), 7, 7, (u, v) => u * u + v * v < .16 ? Mag : Gold); c.Rect(8, 91, 96, 5, Wood[2]); c.Rect(8, 91, 96, 1, Wood[4]);
        // Decks tilted to the viewer
        foreach (int dx in new[] { 32, 80 })
        {
            c.Rect(dx - 20, 49, 40, 6, C("2C4048")); c.Rect(dx - 20, 49, 40, 1, C("6D8F92"));
            c.Ellipse(new(dx - 2, 47), 17, 4.5, (u, v) => { double a = Math.Atan2(v, u) + t * Math.PI; double d = u * u + v * v; return d < .1 ? Mag : Math.Abs(Math.Cos(a)) > .93 ? C("5E7C82") : d > .8 ? C("2A3A42") : C("111A20"); });
            c.Line(new(dx + 17, 42), new(dx + 6, 47), C("E3E3C6")); c.Rect(dx + 16, 41, 3, 6, Gold);
        }
        c.Rect(50, 47, 12, 8, C("1B2A32")); for (int k = 0; k < 4; k++) { int h = 1 + (int)(Hash(k, i, 6) * 5); c.Rect(52 + k * 2 + k / 2, 53 - h, 1, h, k == 3 ? Mag : C("35B5A2")); }
        foreach (int x in new[] { 8, 102 }) { c.Rect(x - 1, 46, 4, 8, Cream); c.Rect(x + 1, 46, 2, 8, C("B9A98C")); int h = 5 + (i * (x == 8 ? 1 : 2)) % 3; c.Limb(new(x + 1, 45), new(x + 1 + (i % 2), 45 - h), 2, .5, C("F7BC52")); c.Set(x + 1, 43, C("FFF6DC")); }
        c.Outline(Ink);
    }));

    /// <summary>Relics: a small house of three shelves. Each treasure breathes in its own light.</summary>
    static PixelCanvas RelicShelf() => PixelCanvas.Strip(Frames(8, 92, 108, (c, i, t) =>
    {
        double Pulse(int k) => .5 + .5 * Math.Sin((t + k * .29) * Tau); Rgba jade = C("7FE0C8"), sky = C("8FC4FF"), rose = C("FF8FC0");
        // Case, back wall, shelves
        c.Rect(12, 26, 68, 72, Wood[3]); c.Rect(12, 26, 2, 72, Wood[4]); c.Rect(78, 26, 2, 72, Wood[1]); c.Shade(17, 30, 74, 90, (x, y) => Pick(Ramp("0E1A22 13262E 1B3840 275058"), .75 - Math.Abs(x - 45.5) / 60 - (y - 30) % 21 / 60.0, x, y, .5));
        foreach (int y in new[] { 50, 71, 91 }) { c.Rect(15, y, 62, 3, Wood[3]); c.Rect(15, y, 62, 1, Gold); c.Rect(15, y + 3, 62, 1, Ink); }
        void Shine(int x, int y, int k, Rgba q) => Glow(c, x, y, 13, 11, q, .35 + .4 * Pulse(k), .9);
        Shine(27, 42, 0, jade); Shine(46, 41, 1, Gold); Shine(65, 42, 2, rose); Shine(27, 63, 3, Gold); Shine(46, 62, 4, sky); Shine(65, 63, 5, jade); Shine(33, 84, 6, rose); Shine(59, 84, 7, sky);
        void Stand(int x, int y) { c.Rect(x - 5, y - 2, 11, 2, Red[1]); c.Rect(x - 5, y - 2, 11, 1, Red[3]); }
        foreach (var (x, y) in new[] { (27, 50), (46, 50), (65, 50), (27, 71), (46, 71), (65, 71), (33, 91), (59, 91) }) Stand(x, y);
        // Drop in a flask, crown, heart of glass
        c.Ellipse(new(27.5, 43), 4.5, 4.5, (u, v) => v > -.1 ? (u < -.3 ? C("BFF5E6") : C("35B5A2")) : C("2C5E5B")); c.Rect(26, 35, 3, 4, C("86B8B0")); c.Rect(25, 34, 5, 1, Gold);
        c.Rect(40, 43, 13, 5, Gold); c.Rect(40, 47, 13, 1, C("A06A2C")); foreach (int x in new[] { 40, 46, 52 }) { c.Rect(x, 38, 1, 5, Gold); c.Set(x, 37, x == 46 ? Mag : Cream); } c.Rect(43, 41, 1, 2, Gold); c.Rect(49, 41, 1, 2, Gold);
        c.Ellipse(new(62.8, 41), 3, 3, C("E0508C")); c.Ellipse(new(67.2, 41), 3, 3, C("C22A68")); c.Poly(new Pt[] { new(59.6, 42), new(70.4, 42), new(65, 48.4) }, (x, _) => x < 65 ? C("E0508C") : C("C22A68")); c.Rect(62, 39, 2, 1, Cream);
        // Coin, feather, ring with a stone
        c.Ellipse(new(27.5, 63.5), 5, 5, Gold); c.Ellipse(new(27.5, 63.5), 3.4, 3.4, C("A06A2C")); c.Rect(27, 61, 1, 5, Cream);
        c.Limb(new(42, 68), new(50, 56), 1.8, 1.2, C("5E8FD0")); c.Line(new(41, 69), new(51, 55), Cream);
        c.Ellipse(new(65.5, 65), 4.4, 4.4, Gold); c.Ellipse(new(65.5, 65), 2.8, 2.8, C("173138")); c.Poly(new Pt[] { new(65.5, 56), new(69, 59.5), new(65.5, 62), new(62, 59.5) }, jade);
        // Tape and a little bell
        c.Rect(26, 80, 15, 9, C("C93A72")); c.Rect(26, 80, 15, 1, C("FF8FC0")); c.Rect(29, 83, 9, 4, Ink); c.Rect(30, 84, 2, 2, Cream); c.Rect(35, 84, 2, 2, Cream);
        c.Ellipse(new(59.5, 83), 4, 4, (u, _) => u < -.2 ? C("CFE4FF") : C("7FA8D8")); c.Rect(55, 83, 9, 4, C("7FA8D8")); c.Rect(54, 87, 11, 1, C("CFE4FF")); c.Rect(59, 88, 2, 1, Gold); c.Rect(59, 77, 1, 2, Gold);
        // One spark wanders from piece to piece
        foreach (var (k, x, y) in new[] { (0, 30, 39), (2, 50, 38), (4, 62, 60), (6, 42, 57), (1, 30, 60), (5, 56, 80) }) if (i == k) { c.Rect(x - 2, y, 5, 1, Cream); c.Rect(x, y - 2, 1, 5, Cream); }
        // Foot and roof
        c.Rect(8, 95, 76, 5, Wood[2]); c.Rect(8, 95, 76, 1, Gold); foreach (int x in new[] { 11, 72 }) { c.Rect(x, 100, 9, 7, Wood[1]); c.Rect(x, 100, 9, 1, Wood[3]); }
        Roof(c, 46, 11, 43, 13, Ramp("0C171D 13262C 1C393E 2D5A5C"), Gold, .3, 6); c.Ellipse(new(46, 20), 4, 4, Gold); c.Ellipse(new(46, 20), 2, 2, jade);
        c.Outline(Ink);
    }));


    static PixelCanvas Spark() { var c = new PixelCanvas(3, 3); c.Rect(0, 1, 3, 1, Hit.White.WithAlpha(150)); c.Rect(1, 0, 1, 3, Hit.White.WithAlpha(150)); c.Set(1, 1, Hit.White); return c; }

    /// <summary>A burst of light along one blade, pointed at both ends, white: the game gives it the colour of the boss. 112 x 32.</summary>
    static PixelCanvas BladeGlow()
    {
        var c = new PixelCanvas(112, 32);
        c.Shade(0, 0, 111, 31, (x, y) => { double u = Math.Abs(x - 55.5) / 56, v = Math.Abs(y - 15.5) / 12, q = 1 - Math.Pow(u, 1.6) - v; return q <= 0 ? Rgba.Clear : Hit.White.WithAlpha((byte)(Math.Ceiling(q * 5) / 5 * 220)); });
        return c;
    }

    /// <summary>Rematch: an arcade cabinet that plays an old fight again and again.</summary>
    static PixelCanvas Arcade() => PixelCanvas.Strip(Frames(12, 64, 108, (c, i, t) =>
    {
        // Sides and front
        c.Poly(new Pt[] { new(8, 8), new(56, 8), new(58, 30), new(54, 62), new(58, 70), new(58, 104), new(6, 104), new(6, 70), new(10, 62), new(6, 30) }, (x, _) => x < 10 ? C("3C9488") : x > 53 ? C("134A48") : C("1F5A58"));
        // Lit sign: two crossed blades
        bool on = i % 6 != 5; c.Rect(9, 9, 46, 15, Gold); c.Rect(10, 10, 44, 13, on ? C("C22A68") : C("8E1B52")); c.Rect(10, 10, 44, 1, C("FF8FC0"));
        foreach (int s in new[] { -1, 1 }) { c.Limb(new(32 - s * 10, 21), new(32 + s * 9, 12), 1.2, .8, Cream); c.Limb(new(32 - s * 8, 17.6), new(32 - s * 5.6, 21.4), .9, .9, Gold); }
        for (int k = 0; k < 7; k++) { var q = (k + i) % 3 == 0 ? Cream : C("8E6430"); c.Rect(10 + k * 7, 25, 2, 2, q); }
        // Screen: moon, floor, two tiny fighters who go at each other
        c.Rect(11, 29, 42, 33, Ink); c.Shade(13, 31, 50, 59, (x, y) => y > 54 ? C("5E3462") : y == 54 ? C("FF8FC0") : Pick(Ramp("14234A 1D3A6E 2C5E9A 4A90C8"), (y - 31) / 26.0, x, y, .6)); c.Ellipse(new(32, 40), 6, 6, C("F7E3A0"));
        int step = i % 12; double go = step < 3 ? step / 3.0 : step < 7 ? 1 : Math.Max(0, 1 - (step - 6) / 4.0); int a = (int)(18 + go * 7), b = (int)(45 - go * 7), hop = step is 8 or 9 ? 4 : 0;
        void Fighter(int x, int y, int side, Rgba body, Rgba trim, bool cut) { c.Rect(x - 1, y - 9, 4, 3, trim); c.Rect(x - 1, y - 6, 4, 4, body); c.Rect(x - 1, y - 2, 1, 2, body); c.Rect(x + 2, y - 2, 1, 2, body); if (cut) c.Rect(side > 0 ? x + 3 : x - 6, y - 6, 5, 1, Cream); else c.Line(new(x + (side > 0 ? 3 : -2), y - 5), new(x + (side > 0 ? 6 : -5), y - 10), Cream); }
        Fighter(a, 54, 1, C("35B5A2"), C("F2B134"), step is >= 3 and < 7); Fighter(b, 54 - hop, -1, C("2A1430"), C("FF6FA8"), step is 4 or 5);
        if (step is 3 or 5) { c.Rect(29, 47, 7, 1, C("FFF6DC")); c.Rect(32, 44, 1, 7, C("FFF6DC")); c.Rect(30, 45, 5, 5, C("FFE48A")); }
        c.Rect(14, 32, 15, 3, Ink); c.Rect(35, 32, 15, 3, Ink); c.Rect(15, 33, 12, 1, Gold); c.Rect(37 + (step > 4 ? 5 : 2), 33, step > 4 ? 7 : 10, 1, Mag);
        for (int y = 32; y < 60; y += 3) for (int x = 13; x < 51; x++) c.Set(x, y, Rgba.Lerp(c.Get(x, y), Ink, .16)); c.Line(new(15, 37), new(20, 32), C("9CC8F0"));
        // Panel: stick and buttons
        c.Poly(new Pt[] { new(9, 63), new(55, 63), new(59, 73), new(5, 73) }, Wood[3]); c.Rect(9, 63, 46, 1, Wood[4]); c.Rect(5, 73, 54, 2, Gold); int lean = step < 3 ? 1 : step is > 6 and < 10 ? -1 : 0;
        c.Limb(new(18, 69), new(18 + lean, 63), 1, 1, C("B9B4A8")); c.Ellipse(new(18.5 + lean, 61.5), 2.6, 2.6, Mag); foreach (var (x, y, k) in new[] { (32, 67, 3), (39, 66, 5), (46, 67, 8), (35, 70, 4), (43, 70, 9) }) { c.Rect(x, y, 4, 2, k == step ? Cream : k % 2 == 0 ? C("35B5A2") : Gold); }
        // Coin door
        c.Rect(18, 80, 28, 19, Ink); c.Rect(19, 81, 26, 17, C("22303A")); c.Rect(19, 81, 26, 1, C("6D8F92")); foreach (int x in new[] { 24, 36 }) { c.Rect(x, 84, 5, 7, C("8E1B52")); c.Rect(x + 2, 85, 1, 4, i % 6 < 3 ? Gold : C("8E6430")); } c.Rect(28, 94, 9, 2, C("6D8F92"));
        c.Rect(12, 77, 2, 25, C("C93A72")); c.Rect(50, 77, 2, 25, C("C93A72")); c.Rect(4, 102, 56, 4, Wood[1]); c.Rect(4, 102, 56, 1, Gold);
        c.Outline(Ink);
    }));

    /// <summary>Music: a jukebox whose records are the rivals already beaten.</summary>
    static PixelCanvas Jukebox() => PixelCanvas.Strip(Frames(6, 48, 96, (c, i, t) =>
    {
        double Half(int y) => y < 32 ? Math.Sqrt(Math.Max(0, 1 - Math.Pow((32 - y) / 25.0, 2))) * 22 : 22;
        c.Shade(0, 7, 47, 91, (x, y) =>
        {
            double d = Half(y) - Math.Abs(x + .5 - 24); if (y < 32) d = Math.Min(d, (1 - Math.Sqrt(Math.Pow((x + .5 - 24) / 22, 2) + Math.Pow((32 - y) / 25.0, 2))) * 22); if (d < 0) return Rgba.Clear;
            if (d < 2) return Wood[4]; if (d < 6 && y < 78) { double run = ((y + (x < 24 ? 0 : 40)) / 80.0 + t) % 1; return d < 3 || d >= 5 ? (run < .5 ? C("B01A5C") : C("B9762A")) : run < .12 ? C("FFF6DC") : run < .5 ? Mag : Gold; } return d < 7 ? Wood[0] : Red[1];
        });
        // Glass: a record with the rival's horned face, struck through once beaten
        c.Shade(9, 15, 38, 46, (x, y) => Half(y) - Math.Abs(x + .5 - 24) > 7.5 ? C("2A1430") : Rgba.Clear);
        c.Ellipse(new(24, 31), 13, 13, (u, v) => { double d = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u) + t * Math.PI; return d > .92 ? C("3D5560") : Math.Abs(Math.Cos(a)) > .95 ? C("5E7C82") : (int)(d * 13) % 3 == 0 ? C("1D2A34") : C("111A20"); });
        c.Ellipse(new(24, 31), 8, 8, Gold); foreach (int s in new[] { -1, 1 }) { c.Limb(new(24 + s * 2, 28), new(24 + s * 6, 26), 1.6, 1, Ink); c.Limb(new(24 + s * 6, 26), new(24 + s * 6, 30), 1, .5, Ink); }
        c.Poly(new Pt[] { new(21, 27), new(27, 27), new(26, 34), new(24, 37), new(22, 34) }, Ink); c.Set(22, 30, Gold); c.Set(25, 30, Gold); c.Limb(new(15, 39), new(33, 23), 1.1, 1.1, Mag);
        // Selector keys: one per rival
        c.Rect(7, 49, 34, 11, C("22303A")); c.Rect(7, 49, 34, 1, C("6D8F92")); for (int k = 0; k < 8; k++) c.Rect(9 + k % 4 * 8, 51 + k / 4 * 4, 6, 3, k == i ? Cream : k % 3 == 0 ? Gold : k % 3 == 1 ? C("35B5A2") : C("C93A72"));
        // Speaker grille
        c.Rect(9, 62, 30, 22, Ink); for (int x = 10; x < 38; x += 4) c.Rect(x, 63, 2, 20, Red[2]); c.Ellipse(new(24, 73), 7, 7, Gold); c.Ellipse(new(24, 73), 5.5, 5.5, Red[1]); c.Ellipse(new(24, 73), i % 3 == 0 ? 3 : 2.2, i % 3 == 0 ? 3 : 2.2, Mag);
        c.Rect(2, 86, 44, 9, Wood[2]); c.Rect(2, 86, 44, 1, Gold); c.Rect(2, 92, 44, 3, Wood[0]); c.Rect(20, 3, 8, 5, Gold); c.Rect(22, 1, 4, 3, C("FCE3A0"));
        c.Outline(Ink);
    }));

    /// <summary>Outfit change: a carved wardrobe with a karahafu gable, doors open on a warm-lit rail of clothes.</summary>
    static PixelCanvas Closet() => PixelCanvas.Strip(Frames(6, 76, 108, (c, i, t) =>
    {
        double pulse = new[] { 0, .04, .07, .05, .01, -.02 }[i]; int sway = i is 2 or 3 or 4 ? 1 : 0;
        Rgba teal = C("35B5A2"), tealMid = C("1F7A70"), tealDark = C("134A48"), goldDark = C("A06A2C");
        // Case and warm interior: brightest behind the clothes, falling off to the corners
        c.Rect(16, 31, 44, 68, Wood[3]); c.Rect(16, 31, 2, 68, Wood[4]); c.Rect(58, 31, 2, 68, Wood[1]);
        c.Shade(20, 34, 55, 85, (x, y) => Pick(Warm, .94 + pulse - Math.Abs(x - 37.5) / 52 - Math.Abs(y - 50) / 80.0, x, y, .4));
        c.Rect(20, 34, 36, 1, Wood[0]); c.Rect(19, 34, 1, 52, Gold); c.Rect(56, 34, 1, 52, goldDark);
        // Hat shelf: wide-brimmed player's hat with a feather
        c.Rect(20, 49, 36, 2, Wood[2]); c.Rect(20, 49, 36, 1, Wood[4]); c.Rect(20, 51, 36, 1, Warm[1]);
        c.Poly(new Pt[] { new(30, 37), new(33, 35.5), new(37, 37.5), new(41, 35.5), new(44, 37), new(46, 46), new(28, 46) }, Red[1]); c.Rect(30, 37, 2, 6, Red[4]); c.Rect(32, 37, 2, 6, Red[2]); c.Rect(28, 43, 18, 2, Mag);
        c.Limb(new(24, 47), new(50, 47), 1.6, 1.6, Red[0]); c.Rect(23, 46, 28, 1, Red[4]); c.Limb(new(44, 43), new(50, 37), 1.8, .6, tealMid); c.Line(new(44, 43), new(50, 37), teal);
        // Rail and garments, back to front
        c.Rect(20, 54, 36, 1, C("FCE3A0")); c.Rect(20, 55, 36, 1, goldDark);
        void Garment(int x, int w, int bottom, Rgba lit, Rgba mid, Rgba dark, Rgba trim)
        {
            for (int y = 57; y < bottom; y++) { int inset = Math.Max(0, 3 - (y - 57)); for (int k = inset; k < w - inset; k++) c.Set(x + k, y, k == inset ? lit : k >= w - inset - 2 ? dark : k % 4 == 3 ? dark : mid); }
            c.Rect(x + w / 2, 55, 1, 2, Ink); c.Rect(x, bottom - 2, w, 2, trim); c.Rect(x + w, 60, 1, bottom - 60, Ink);
        }
        Garment(48, 7, 82, Cream, C("D9C39C"), C("9A7F68"), Mag); Garment(40, 7, 79, C("C9803A"), C("9A5A35"), C("5E3230"), Gold); Garment(32, 7, 82, Red[4], Red[3], Red[1], Gold);
        for (int k = 0; k < 5; k++) c.Set(41 + k * 3 % 5, 61 + k * 4, (k + i) % 3 == 0 ? C("FFF6DC") : Gold); // sequins
        // Funky's teal robe, one wide sleeve hanging out over the sill
        Garment(21, 10, 84, teal, tealMid, tealDark, Gold); for (int y = 58; y < 72; y++) c.Rect(29 - (y - 58) / 4, y, 2, 1, Cream);
        // Drawer and plinth
        c.Rect(16, 86, 44, 13, Wood[2]); c.Rect(16, 86, 44, 1, Wood[4]); c.Rect(19, 89, 38, 8, Red[1]); c.Rect(19, 89, 38, 1, Red[3]); c.Rect(19, 96, 38, 1, Red[0]);
        c.Ellipse(new(38, 93), 3, 3, Gold); c.Set(37, 92, Mag); c.Set(38, 92, Mag); c.Rect(26, 92, 4, 2, Gold); c.Rect(46, 92, 4, 2, Gold);
        c.Rect(12, 99, 52, 5, Wood[2]); c.Rect(12, 99, 52, 1, Gold); c.Rect(12, 103, 52, 1, Wood[0]); foreach (int x in new[] { 13, 55 }) { c.Rect(x, 104, 8, 3, Wood[1]); c.Rect(x, 104, 8, 1, Wood[3]); }
        // Doors swung toward the viewer: the far edge is taller. Left is carved, right carries the mirror.
        foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 13; k++)
        {
            int x = s < 0 ? 15 - k : 60 + k, y0 = 33 - k / 4, y1 = 97 + k / 3;
            for (int y = y0; y <= y1; y++)
            {
                double v = (y - y0) / (double)(y1 - y0); bool frame = k < 2 || k > 10 || v < .035 || v > .965 || Math.Abs(v - .62) < .02;
                c.Set(x, y, k == 0 ? Warm[3] : k == 12 ? (s < 0 ? Mag : Wood[1]) : y == y0 ? Wood[4] : frame ? Wood[3] : s < 0 ? Red[2] : Red[1]);
            }
        }
        c.Ellipse(new(66.5, 84), 3.5, 5.5, Gold); c.Ellipse(new(66.5, 84), 2, 3.5, Red[1]); c.Rect(66, 83, 1, 2, Mag);
        for (int k = 0; k < 3; k++) { c.Ellipse(new(9.5, 43 + k * 10), 3.5, 4, Gold); c.Ellipse(new(9.5, 44 + k * 10), 2, 2.6, Red[1]); } // stacked seigaiha scales
        c.Ellipse(new(66.5, 53), 4.5, 12, Gold); c.Ellipse(new(66.5, 53), 3.2, 10.4, (u, v) => { double g = u * .5 + v + 1 - t * 2.4; return Math.Abs(g) < .14 ? C("FFF6DC") : u * .4 + v < -.1 ? C("86B8B0") : C("3F8088"); });
        c.Limb(new(22, 62), new(14 - sway * .5, 74), 3, 4, (u, v) => v < -.3 ? teal : v > .5 ? tealDark : tealMid); c.Limb(new(14 - sway * .5, 74), new(13 - sway, 83), 4, 5, (u, v) => v < -.3 ? teal : v > .5 ? tealDark : tealMid);
        c.Rect(8 - sway, 86, 11, 2, Gold);
        // Karahafu gable
        for (int x = 7; x < 69; x++)
        {
            double u = Math.Abs(x + .5 - 38) / 31, y0 = 27 - 9 * Math.Pow(Math.Cos(Math.Min(1, u * 1.35) * Math.PI / 2), 2) - 3 * Math.Pow(u, 6); int y = (int)Math.Round(y0);
            c.Rect(x, y, 1, 32 - y + (u > .82 ? -2 : 0), Red[1]); c.Rect(x, y, 1, 1, Red[4]); c.Rect(x, y + 1, 1, 3, Red[2]); c.Rect(x, y + 4, 1, 1, Gold);
        }
        c.Rect(15, 31, 46, 1, Gold); c.Ellipse(new(38, 27), 3, 3, Gold); c.Rect(37, 26, 2, 2, Mag);
        // Sign: a lit coat hanger on a dark board
        c.Rect(22, 1, 32, 17, Gold); c.Rect(23, 2, 30, 15, C("2A1430")); foreach (var (x, y) in new[] { (22, 1), (53, 1), (22, 17), (53, 17) }) c.Erase(x, y);
        var neon = i == 5 ? C("F7BC52") : C("FCE3A0");
        c.Rect(37, 3, 3, 1, neon); c.Rect(40, 4, 1, 2, neon); c.Set(39, 6, neon); c.Rect(38, 7, 1, 2, neon); c.Set(36, 4, neon); c.Set(36, 5, neon);
        c.Line(new(38, 8), new(27, 13), neon); c.Line(new(38, 8), new(49, 13), neon); c.Rect(27, 14, 23, 1, neon); c.Line(new(37, 10), new(30, 13), Mag); c.Line(new(39, 10), new(46, 13), Mag);
        c.Outline(Ink);
    }));

    static PixelCanvas LavaLamp() => PixelCanvas.Strip(Frames(8, 32, 56, (c, i, t) =>
    {
        c.Rect(4, 40, 24, 3, Wood[4]); c.Rect(6, 43, 3, 13, Wood[3]); c.Rect(23, 43, 3, 13, Wood[3]);
        double Hw(int y) => y < 12 ? 3 : 3 + 4.5 * Math.Sin((y - 10) / 26.0 * Math.PI * .72);
        for (int y = 9; y < 34; y++) { double hw = Hw(y); for (int x = (int)(16 - hw); x < 16 + hw; x++) { double v = 0; for (int k = 0; k < 3; k++) { double by = 21 + 10 * Math.Sin(t * Tau + k * 2.1), bx = 16 + 2 * Math.Sin(k * 3 + t * Tau); v += 9 / (Math.Pow(x - bx, 2) + Math.Pow(y - by, 2) + 1); } c.Set(x, y, v > 1.4 ? C("FFB45A") : v > .8 ? Mag : x < 16 - hw + 1.5 ? C("9A3A78") : C("5A1F55")); } }
        c.Rect(13, 5, 7, 4, Gold); c.Rect(10, 33, 13, 7, Gold); c.Rect(10, 38, 13, 2, C("A06A2C")); c.Outline(Ink); Halo(c, 16, 22, 16, Mag, 60, 3);
    }));

    static PixelCanvas StoneLantern()
    {
        var c = new PixelCanvas(36, 64);
        c.Rect(6, 57, 24, 7, Stone[1]); c.Rect(6, 57, 24, 1, Stone[3]); c.Rect(14, 36, 8, 21, Stone[1]); c.Rect(14, 36, 2, 21, Stone[3]); c.Rect(8, 32, 20, 5, Stone[2]); c.Rect(8, 32, 20, 1, Stone[4]);
        c.Rect(10, 19, 16, 13, Stone[1]); c.Rect(13, 21, 10, 9, Warm[3]); c.Rect(15, 23, 6, 6, Warm[4]); c.Rect(17, 21, 1, 9, Stone[0]); Roof(c, 18, 10, 16, 8, Stone, Stone[3], .25, 4); c.Rect(16, 3, 4, 5, Stone[3]);
        c.Outline(Ink); return c;
    }

    static (PixelCanvas, PixelCanvas, PixelCanvas) Deck()
    {
        PixelCanvas S(int end)
        {
            var c = new PixelCanvas(32, 20); c.Rect(0, 0, 32, 1, C("F4CF86")); c.Rect(0, 1, 32, 1, C("C98C45")); c.Rect(0, 2, 32, 5, Wood[3]); c.Rect(0, 6, 32, 1, Wood[1]); c.Rect(15, 2, 1, 4, Wood[1]);
            c.Rect(0, 7, 32, 6, Red[2]); c.Rect(0, 7, 32, 1, Red[3]); c.Rect(0, 12, 32, 1, Red[0]); foreach (int x in new[] { 4, 20 }) { c.Rect(x, 13, 8, 5, Wood[2]); c.Rect(x, 13, 8, 1, Wood[4]); c.Rect(x + 1, 17, 6, 1, Wood[0]); }
            c.Ellipse(new(16, 10), 2, 2, Gold);
            int e = end < 0 ? 0 : 27; if (end != 0) { c.Rect(e, 2, 5, 11, Gold); c.Rect(e, 11, 5, 2, C("A06A2C")); for (int y = 13; y < 20; y++) c.Erase(end < 0 ? 0 : 31, y); }
            c.Rect(0, 19, 32, 1, Rgba.Clear); return c;
        }
        return (S(-1), S(0), S(1));
    }

    static PixelCanvas Post() { var c = new PixelCanvas(16, 64); c.Rect(4, 0, 8, 64, Red[1]); c.Rect(4, 0, 2, 64, Red[3]); c.Rect(10, 0, 2, 64, Red[0]); c.Rect(1, 0, 14, 5, Wood[3]); c.Rect(1, 0, 14, 1, Wood[4]); c.Rect(3, 56, 10, 8, Ink); c.Rect(3, 55, 10, 1, Gold); return c; }

    static PixelCanvas Edge()
    {
        var c = new PixelCanvas(64, 416);
        // Stacked shrine wall with bamboo leaning in front; flat inner face at x = 56.
        c.Shade(0, 0, 55, 415, (x, y) => { double n = Rock(x + 400, y, 24, 61, .7); return x > 53 ? Teal[4] : n < 0 ? Teal[0] : Pick(Teal, n * .62, x, y, .3); });
        foreach (var (x, s) in new[] { (12, 0), (30, 13), (46, 27) }) { c.Shade(x - 4, 0, x + 4, 415, (i, y) => (y + s) % 46 < 2 ? Teal[4] : (y + s) % 46 == 2 ? Teal[0] : i < x - 2 ? C("2F6A5C") : i > x + 2 ? Teal[0] : C("1A443F")); }
        return c;
    }

    /// <summary>Moon-gate with sliding shoji doors onto a spinning-record portal.</summary>
    static PixelCanvas Gate(bool idle = false) => PixelCanvas.Strip(Frames(idle ? 8 : 12, 160, 176, (c, i, t) =>
    {
        double spin = idle ? 11 * .42 + t * Math.PI : i * .42; if (idle) i = 11;
        double open = i < 2 ? 0 : Math.Min(1, 1 - Math.Pow(1 - (i - 2) / 7.0, 2.2)); if (i > 9) open = 1; int g = 176; double cx = 80, cy = 104, R = 52;
        // Side walls and sill
        c.Shade(8, 58, 151, g - 1, (x, y) => { double n = Rock(x, y, 17, 71, .7); return n < 0 ? Stone[0] : Pick(Stone, n * .75, x, y, .3); });
        c.Rect(4, g - 10, 152, 10, Stone[1]); c.Rect(4, g - 10, 152, 1, Stone[4]);
        // Opening: portal then doors, both clipped by the ring (flat at the floor)
        bool In(int x, int y) => y < g - 10 && ((x + .5 - cx) * (x + .5 - cx) + (y + .5 - cy) * (y + .5 - cy) < R * R || (y > cy && Math.Abs(x + .5 - cx) < 40));
        c.Shade(20, 40, 140, g - 11, (x, y) =>
        {
            if (!In(x, y)) return Rgba.Clear; double dx = x - cx, dy = y - cy, d = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) + d * .035 - spin; double off = Math.Abs(dx) / R;
            if (off < open)
            {
                if (d < 4) return Ink; if (d < 16) return d > 14 ? C("F7BC52") : Mag;
                double s = Math.Pow(Math.Abs(Math.Cos(a)), 6); return Pick(Ramp("1A0F26 3A1640 6E1D5A B02470 F0227A FF86B0 FFE0C0"), .12 + s * .62 + (i > 6 ? .12 : 0) - ((int)d % 5 == 0 ? .14 : 0), x, y, .5);
            }
            double sx = off - open; if (sx < .05) return Wood[0]; int gx = (int)(Math.Abs(dx) - open * R), gy = y % 15; bool bar = gx % 13 == 12 || gy == 0; double lk = i is 1 or 2 ? .2 : 0;
            return bar ? Wood[2] : Pick(Warm, .74 + lk - d / 100, x, y, .5);
        });
        // Ring frame
        c.Shade(20, 40, 140, g - 11, (x, y) => { double dx = x + .5 - cx, dy = y + .5 - cy, d = Math.Sqrt(dx * dx + dy * dy); if (y > cy + 34) return Math.Abs(Math.Abs(dx) - 43.5) < 4.5 ? (Math.Abs(dx) < 41 ? Gold : Red[2]) : Rgba.Clear; return d >= R && d < R + 9 ? d < R + 2 ? Gold : d < R + 3 ? Red[0] : dy < -20 ? Red[3] : Red[2] : Rgba.Clear; });
        foreach (int x in new[] { 14, 146 }) { c.Rect(x - 6, 44, 12, g - 44, Red[1]); c.Rect(x - 6, 44, 2, g - 44, Red[3]); c.Rect(x + 4, 44, 2, g - 44, Red[0]); c.Rect(x - 7, g - 16, 14, 16, Ink); c.Rect(x - 7, g - 17, 14, 1, Gold); }
        Roof(c, 80, 16, 79, 24, Ramp("0F1D23 182F35 24494C 3F7774"), Gold, .34, 12);
        c.Ellipse(new(80, 43), 9, 9, (u, v) => u * u + v * v < .12 ? Ink : u * u + v * v < .4 ? Mag : Gold);
        c.Outline(Ink);
        if (open > 0) { for (int y = g - 10; y < g; y++) for (int x = (int)(80 - 52 * open); x < 80 + 52 * open; x++) if (PixelCanvas.Bayer(x, y) < .55) c.Px[y * 160 + x] = C("B02470"); }
    }));
}

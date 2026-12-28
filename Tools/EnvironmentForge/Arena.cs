using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Metal;
namespace EnvironmentForge;

/// <summary>Hell Stage: a concert deck over a lava sea, facing a horned volcano.</summary>
public static class Arena
{
    public static Location Build(string root)
    {
        var L = new Location(root, "metal_arena", "Hell Stage", 24);
        L.Layer("sky", .92, -100, Sky(L)); L.Layer("far", .7, -80, Far(L)); L.Layer("mid", .4, -60, Mid(L)); L.Layer("near", 0, -40, Near(L)); L.Layer("ground", 0, -5, Ground(L)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("crowd.png", Crowd()); L.Save("lava_surface.png", LavaSurface(128, 48, .84)); L.Save("spotlight.png", Sweep(224, 288, 24, C("FFB070"), 16, 74)); L.Save("spotlight_core.png", Sweep(224, 224, 24, C("FFDCA0"), 9, 58));
        L.Save("embers.png", Embers(160, 160, 13, 20, 19, Ramp("FFE9A0 FFC24A FF8A24 C24A1E 6B1A18"))); L.Save("brazier.png", Brazier()); L.Save("chain.png", ChainLong()); L.Save("edge_wall.png", Edge(133)); L.Save("flame_jet.png", Jet()); L.Save("boss_stage.png", BossStage()); L.Save("light_can.png", Can());
        var (a, b, c) = SpeakerPlatform(); L.Slices("speaker", a, b, c);
        for (int i = 0; i < 4; i++) L.Prop("crowd_" + i, "crowd.png", 2.2 + i * 8, .6, -55, 8, 10, parallax: .4);
        L.Prop("boss_stage", "boss_stage.png", 12, 0, -35);
        L.Prop("jet_l", "flame_jet.png", 7.9, 0, -34, 10, 12, loop: false, autoplay: false, interact: "pyro"); L.Prop("jet_r", "flame_jet.png", 16.1, 0, -34, 10, 12, loop: false, autoplay: false, interact: "pyro");
        foreach (var (x, i) in new[] { (4.0, 0), (20.0, 1) }) { L.Prop("spot_" + i, "spotlight.png", x, 8.3, -37, 24, i == 0 ? 6 : 5, "top-center", flip: i == 1); }
        L.Prop("spot_c0", "spotlight_core.png", 10, 8.3, -36, 24, 6, "top-center"); L.Prop("spot_c1", "spotlight_core.png", 14, 8.3, -36, 24, 6, "top-center", flip: true);
        foreach (var (x, i) in new[] { (4.0, 0), (7, 1), (10.0, 2), (14.0, 3), (17, 4), (20.0, 5) }) L.Prop("can_" + i, "light_can.png", x, 8.75, -32, pivot: "top-center");
        L.Prop("brazier_l", "brazier.png", 1.3, 0, -22, 8, 10); L.Prop("brazier_r", "brazier.png", 22.7, 0, -22, 8, 10);
        for (int i = 0; i < 7; i++) L.Prop("lava_" + i, "lava_surface.png", 1 + i * 4, -2.5, -7, 8, 7);
        L.Prop("embers_a", "embers.png", 5, 0, -33, 20, 9); L.Prop("embers_b", "embers.png", 12, 3.4, -38, 20, 8); L.Prop("embers_c", "embers.png", 19, .4, -33, 20, 9);
        foreach (var (x, y, i) in new[] { (3.25, 2.5, 0), (6.75, 2.5, 1), (17.25, 2.5, 2), (20.75, 2.5, 3), (10.25, 5.0, 4), (13.75, 5.0, 5) }) L.Prop("chain_" + i, "chain.png", x, y - .05, -11);
        L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", 24.5, -2.5, 20, flip: true);
        L.Platform("floor", 0, 0, 24, null); L.Platform("speaker_left", 3, 2.5, 4, "speaker"); L.Platform("speaker_right", 17, 2.5, 4, "speaker"); L.Platform("speaker_top", 10, 5, 4, "speaker");
        L.Doc.spawns = new() { ["player"] = new(4, 0), ["boss"] = new(17, 0), ["bossStage"] = new(12, 1.25), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(12, 5, "#FF7A1A", 9, .5); L.Light(1.3, 2.2, "#FF7A1A", 3.4, .8); L.Light(22.7, 2.2, "#FF7A1A", 3.4, .8); L.Light(12, -1.8, "#FFC24A", 13, .5); L.Light(12, 3, "#8E1B1B", 6, .5);
        L.WriteJson(); return L;
    }

    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.92); var r = Ramp("140B14 1E0E18 2C121C 41181F 5C2322 7E3324 A34C28");
        c.Shade(0, 0, c.Width, 415, (x, y) => { double b = y / 330.0, n = Fbm(x / 80.0 + y / 160.0, y / 24.0, 12, 4), e = Math.Abs(x - 357) / 360.0; return Pick(r, b * .72 + (n - .5) * .62 + .1 - e * .16, x, y); }); return c;
    }

    static PixelCanvas Far(Location L)
    {
        var c = L.NewLayer(.7); var m = Ramp("180D15 22111A 301720 45201F 6A3022"); double cx = 371;
        Columns(c, x => 270 - Fbm(x / 40.0, 4, 3) * 60 - Math.Pow(Math.Abs(Math.Sin(x / 60.0)), 8) * 34, (x, y, d) => d < 1.5 ? C("8A3E26") : Pick(Ramp("4A2020 3A1A1E 2A141B"), d / 80, x, y));
        // Plume
        for (int i = 0; i < 26; i++) { double t = i / 25.0, y = 112 - t * 112, x = cx + Math.Sin(t * 5) * 14 + (Hash(i, 1, 3) - .5) * 40 * t, r = 12 + t * 34; c.Ellipse(new(x, y), r, r * .7, (u, v) => v > .25 - t * .2 && t < .75 ? C(t < .3 ? "B0562A" : "6A2C24") : C(t < .3 ? "5C2322" : "33161D")); }
        // Horns first, then the cone overlaps their roots.
        foreach (int s in new[] { -1, 1 }) Horn(c, new(cx + s * 74, 236), new(cx + s * 178, 130), new(cx + s * 104, 58), 27, Ramp("1C0F17 27131B 351820 4A2222 A34C28"));
        c.Shade(0, 104, c.Width, 415, (x, y) =>
        {
            double d = Math.Abs(x + .5 - cx), hw = 30 + Math.Pow((y - 108) / 200.0, 1.45) * 250 + (Fbm(y / 14.0, x > cx ? 3 : 8, 5) - .5) * 16; if (y < 112 + (Hash(x / 4, 2, 2)) * 6 || d > hw) return Rgba.Clear; if (d > hw - 2) return C("A34C28");
            double n = Kit.Rock(x + (x - cx) * (y - 112) * -.002, y, 26, 9, 1.7); return n < 0 ? m[0] : Pick(m, n * .62 + (1 - (y - 108) / 200.0) * .14, x, y, .5);
        });
        // Lava rivers in slow zigzags
        foreach (var (off, k, len) in new[] { (4.0, .12, 196), (-15.0, -.62, 92), (13.0, .74, 150) }) for (int y = 112; y < 112 + len; y++) { double t = (y - 112.0) / len, x = cx + off + (y - 112) * k + (Math.Abs((y / 13.0 + off + 20) % 2 - 1) - .5) * 13 * (.3 + t), w = 4.6 - t * 2.4; for (int i = (int)-w; i <= w; i++) c.Set((int)x + i, y, Math.Abs(i) > w - 1.5 ? C("A8361A") : t < .4 ? C("FFB040") : C("E8702A")); }
        c.Ellipse(new(cx, 113), 28, 4, C("FFC24A")); c.Ellipse(new(cx, 112), 20, 2, C("FFE9A0")); Glow(c, cx, 118, 130, 90, C("FF8A3A"), .5, 1); return c;
    }

    static PixelCanvas Mid(Location L)
    {
        var c = L.NewLayer(.4); int w = c.Width; var m = Ramp("120B12 1C1119 281821 3C2329"); double cx = 390;
        // Line-array towers left and right: the eye is pushed to the centre.
        foreach (int s in new[] { -1, 1 }) foreach (var (o, h, ww) in new[] { (168, 196, 54), (262, 236, 62), (356, 210, 60) }) { int x = (int)(cx + s * o) - ww / 2, y = 336 - h; Truss(c, x - 6, y - 10, ww + 12, 10, m); for (int k = 0; k < h / 34; k++) { c.Rect(x, y + k * 34, ww, 32, m[1]); c.Rect(x, y + k * 34, ww, 1, C("6A3022")); c.Rect(s < 0 ? x + ww - 1 : x, y + k * 34, 1, 32, C("7E3324")); foreach (int q in new[] { -1, 1 }) { double ex = x + ww / 2.0 + q * ww * .23; c.Ellipse(new(ex, y + k * 34 + 16), 11, 11, m[2]); c.Ellipse(new(ex, y + k * 34 + 16), 9, 9, m[0]); c.Ellipse(new(ex, y + k * 34 + 16), 3.5, 3.5, m[3]); } } }
        // Heat haze where the crowd stands
        c.Shade(0, 268, w, 415, (x, y) => (y - 268) / 60.0 > PixelCanvas.Bayer(x, y) ? C(y > 320 ? "5C2322" : "4A1C1F") : Rgba.Clear); return c;
    }

    static PixelCanvas Crowd() => PixelCanvas.Strip(Frames(8, 256, 80, (c, i, t) =>
    {
        void Fan(double x, double y, double r, int id, Rgba body, Rgba rim)
        {
            for (int wrap = -1; wrap <= 1; wrap++)
            {
                double px = x + wrap * 256; if (px < -40 || px > 296) continue; var f = new PixelCanvas(256, 80); int kind = id % 5;
                f.Ellipse(new(px, y), r, r * 1.1, body); f.Limb(new(px, y + r * 1.6), new(px, y + 60), r * 1.7, r * 2, body);
                if (kind is 0 or 3) foreach (int s in new[] { -1, 1 }) { f.Limb(new(px + s * r * .6, y - r * .5), new(px + s * r * 1.5, y - r * 1.3), r * .38, r * .28, body); f.Limb(new(px + s * r * 1.5, y - r * 1.3), new(px + s * r * 1.3, y - r * 2.2), r * .28, .4, body); }
                if (kind == 1) for (int k = -2; k <= 2; k++) f.Limb(new(px + k * r * .3, y - r * .7), new(px + k * r * .45, y - r * 1.8), 1.3, .3, body);
                if (kind is 2 or 3 or 4) { int s = id % 2 == 0 ? 1 : -1; double hx = px + s * r * 1.9, hy = y - r * 2.1; f.Limb(new(px + s * r * 1.4, y + r * 1.4), new(hx, hy), r * .5, r * .38, body); f.Rect((int)(hx - r * .5), (int)(hy - r * .6), (int)(r * 1.1), (int)(r * .9), body); f.Rect((int)(hx - r * .5), (int)(hy - r * 1.6), 2, (int)(r * 1.1), body); f.Rect((int)(hx + r * .5) - 1, (int)(hy - r * 1.6), 2, (int)(r * 1.1), body); }
                f.Rim(0, -1, rim); c.Blit(f, 0, 0);
            }
        }
        for (int k = 0; k < 11; k++) Fan(k * 23.27 + 6, 33 + Hash(k, 1, 4) * 6 + Math.Round(Math.Sin(t * Tau + k % 3) * 1.6), 5.5, k + 1, C("3E1A1E"), C("B0562E"));
        for (int k = 0; k < 8; k++) Fan(k * 32 + 14, 46 + Hash(k, 2, 4) * 6 + Math.Round(Math.Sin(t * Tau + k % 2 * 2) * 2.4), 8, k * 3 + 2, C("190D14"), C("8A3A28"));
    }));

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int X(double w) => Location.X(w); int Y(double w) => Location.Y(w); int W = c.Width;
        // Barricade: low, dark, continuous. Keeps legs readable.
        c.Rect(0, Y(.95), W, 31, Iron[0]); for (int x = 0; x < W; x += 32) { Box(c, x, Y(.95) + 3, 31, 27, Iron, 1); c.Line(new(x + 3, Y(.95) + 26), new(x + 27, Y(.95) + 6), Iron[2]); c.Line(new(x + 3, Y(.95) + 6), new(x + 27, Y(.95) + 26), Iron[2]); } c.Rect(0, Y(.95), W, 4, Iron[2]); c.Rect(0, Y(.95), W, 1, C("8A4632"));
        // Overhead rig
        Truss(c, 0, Y(9.15), W, 16, Iron); Truss(c, X(6.5), Y(9.9), X(17.5) - X(6.5), 12, Iron); foreach (double x in new[] { 6.5, 17.2 }) Truss(c, X(x), Y(10.4), 10, 40, Iron, true); for (int x = 0; x < W; x += 5) c.Set(x, Y(9.15) + 16, C("8A4632"));
        for (int k = 0; k < 7; k++) { double a = k * 130 - 30, b = a + 130; for (int s = 0; s < 70; s++) { double t = s / 69.0; c.Rect((int)(a + (b - a) * t), (int)(Y(8.65) + 4 * t * (1 - t) * 13), 2, 1, Iron[0]); } }
        // Spiked pillars frame both ends.
        foreach (double p in new[] { -.1, 24.1 })
        {
            int x = X(p), s = p < 5 ? 1 : -1; RockFill(c, x - 30, 0, x + 30, Y(0), 28, 55, .72, null, (a, b) => Math.Abs(a - x) < 24 + Noise(b / 13.0, 3, 6) * 7); for (int k = 0; k < 4; k++) { int y = Y(8.2 - k * 2); c.Rect(x - 31, y, 62, 9, Iron[2]); c.Rect(x - 31, y, 62, 1, Iron[4]); c.Rect(x - 31, y + 8, 62, 1, Iron[0]); Rivets(c, x - 26, x + 28, y + 3, 13); c.Limb(new(x + s * 30, y + 4), new(x + s * 45, y - 2), 4, .5, Iron[3]); }
        }
        Glow(c, X(1.3), Y(2), 90, 100, C("FF8A3A"), .5); Glow(c, X(22.7), Y(2), 90, 100, C("FF8A3A"), .5); return c;
    }

    /// <summary>Raised centre stage. Walk line for the boss is 40 px above the floor.</summary>
    static PixelCanvas BossStage()
    {
        const int w = 256, h = 200, top = h - 40; var c = new PixelCanvas(w, h);
        // Amp wall with a horned crest; centre kept dark for the boss silhouette.
        for (int col = 0; col < 5; col++) { int n = col is 0 or 4 ? 2 : 3; for (int r = 0; r < n; r++) Cabinet(c, 28 + col * 40, top - 38 - r * 38, 40, 38, Ramp("120E15 1D1820 2A232D 40333B"), C("5A2824"), C("52211F"), new[] { 13.0 }); }
        // Riser
        c.Rect(4, top, w - 8, 40, Iron[1]); c.Rect(2, top, w - 4, 1, C("F0A050")); c.Rect(2, top + 1, w - 4, 1, C("9A4A2C")); c.Rect(2, top + 2, w - 4, 5, Iron[2]); c.Rect(2, top + 7, w - 4, 1, Iron[0]); Rivets(c, 8, w - 8, top + 4, 16);
        for (int x = 8; x < w - 12; x += 40) { c.Rect(x, top + 11, 36, 25, Iron[0]); c.Shade(x + 2, top + 13, x + 33, top + 33, (a, b) => (b - top) % 5 == 0 ? Iron[2] : Pick(Ramp("15101A 1E1219 2E1719"), (b - top - 12) / 24.0, a, b)); }
        Skull(c, 128, top + 17, 8, Ramp("1A141C 2C2430 40353F 574A54 766466"), C("C2541E"));
        c.Outline(Ink); return c;
    }

    static PixelCanvas Ground(Location L)
    {
        var c = new PixelCanvas(L.NewLayer(0).Width, 80);
        c.Shade(0, 0, c.Width, 79, (x, y) =>
        {
            if (y == 0) return C("FFD27A"); if (y == 1) return C("D0783A"); if (y < 14) { int k = x % 48; return k == 0 || y == 13 ? Iron[0] : k == 1 || y == 2 ? Iron[4] : k % 6 == 3 && y is > 4 and < 11 ? Iron[1] : Iron[2]; }
            if (y < 17) return Ink; if (y < 24) return y == 17 ? Iron[3] : Iron[1]; if (y < 42) { int k = x % 36, q = k < 18 ? k : 35 - k; return q == y - 24 || q == y - 25 || q == y - 23 ? (q == y - 24 ? Iron[2] : Iron[1]) : x % 144 < 9 ? (x % 144 == 0 ? Iron[3] : Iron[1]) : Rgba.Clear; } if (y < 46) return y == 42 ? C("8A4632") : Iron[1];
            return x % 144 < 9 ? (x % 144 == 8 ? C("8A4632") : Iron[0]) : Rgba.Clear;
        });
        for (int x = 5; x < c.Width; x += 48) Rivets(c, x, x + 38, 11, 38); return c;
    }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); var d = Ramp("08060A 120D14 201720 3A2226"); int w = c.Width;
        foreach (int s in new[] { 0, 1 }) { double x = s == 0 ? 0 : w, k = s == 0 ? 1 : -1; Horn(c, new(x - k * 6, 20), new(x + k * 96, 34), new(x + k * 62, 128), 20, Ramp("08060A 0C080E 120D14 1A1219 3A2226")); Chain(c, (int)(x + k * 20), 50, 190, d); }
        for (int x = 0; x < w; x++) { double h = 19 + Noise(x / 10.0, 2, 3) * 7; for (int y = 0; y < h; y++) c.Set(x, y, d[0]); } return c;
    }

    internal static PixelCanvas Can() { var c = new PixelCanvas(28, 34); c.Rect(12, 0, 4, 10, Iron[3]); c.Rect(6, 9, 16, 3, Iron[2]); c.Rect(7, 12, 14, 13, Iron[1]); c.Rect(7, 12, 3, 13, Iron[3]); c.Rect(5, 25, 18, 4, Iron[2]); c.Rect(7, 29, 14, 2, C("FFDCA0")); c.Outline(Ink); return c; }

    internal static PixelCanvas Jet() => PixelCanvas.Strip(Frames(10, 40, 144, (c, i, t) =>
    {
        double k = new[] { 0, .3, .75, 1, .95, 1, .8, .5, .25, .1 }[i]; for (int y = 0; y < 136; y++) for (int x = 0; x < 40; x++) { double v = (136 - y) / (130 * k); if (!(v <= 1)) continue; double hw = .5 + (4 + 9 * Math.Sin(v * Math.PI * .8)) * (1 - Math.Pow(v, 4)), dx = Math.Abs(x + .5 - 20 - Math.Sin(v * 6 + i) * 2 * v) / hw, f = 1.1 - dx - v * .4 + (Noise(x / 4.0, y / 9.0 + i * 1.3, 4) - .5) * .7; if (f > .25) c.Set(x, y, Pick(Fire, .1 + f * .8, x, y, .3)); }
        Box(c, 11, 134, 18, 9, Iron, 2); c.Outline(Ink);
    }));
}

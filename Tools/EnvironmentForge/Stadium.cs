using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Metal;
namespace EnvironmentForge;

/// <summary>The giant concert, twice: metal_concert, and metal_inferno, the same place on fire. Collision and spawns are shared on purpose.</summary>
public static class Stadium
{
    const double W = 30, Mid = 15;

    /// <summary>Colors that differ between the two states. Crowd rows run far to near and get darker, so the fighting lane stays calm.</summary>
    sealed record Look(bool Fire, Rgba[] Sky, Rgba[] Stand, Rgba[] Skull, Rgba Eye, Rgba Lip, Rgba LipLow, Rgba[] Body, Rgba[] Rim, Rgba Beam, Rgba Core, Rgba[] Panel);
    static readonly Look Show = new(false, Ramp("0A0A14 100F1E 18152C 241D3E 352850 4C3766"), Ramp("0D0B15 15121F 211B2E 32284A 4C3D6A"), Ramp("100E18 1D1A28 302B40 4A4460 746C8E A9A0C0"), C("FFC24A"), C("E6D8FF"), C("8A78B4"),
        Ramp("30284A 231D36 1A1526 110E19"), Ramp("8A72B0 6E5A98 554678 3E345C"), C("B8A0FF"), C("FFE2A8"), Ramp("14101E 2A2042 5A4490 A488E0 F0E4FF"));
    static readonly Look Burn = new(true, Ramp("240D12 45141A 742218 A83A1A D8601E F59030"), Ramp("140A0E 260F14 42191A 6E2A1C A8461E"), Ramp("120A0E 221317 3A2022 5E3228 96502E D88A40"), C("FFE9A0"), C("FFD27A"), C("D0783A"),
        Ramp("4A1C1C 32151A 221014 150C10"), Ramp("D0662A A84C22 7A3620 542618"), C("FF9A4A"), C("FFDCA0"), Ramp("14090C 3A1416 7A2C1A D0662A FFD890"));

    /// <summary>Pixel column in a parallax layer that sits at world x when the camera is centred.</summary>
    static double Px(double x, double p) => (At(x, p) + 1) * 32;
    static double At(double x, double p) => x - (Mid - 10) * p;

    public static Location Concert(string root) => Build(root, "metal_concert", "The Big Show", Show);
    public static Location Inferno(string root) => Build(root, "metal_inferno", "Encore in Flames", Burn);

    static Location Build(string root, string id, string name, Look k)
    {
        var L = new Location(root, id, name, W); bool f = k.Fire;
        L.Layer("sky", .92, -100, Sky(L, k)); L.Layer("far", .7, -80, Far(L, k)); L.Layer("mid", .4, -60, Towers(L, k)); L.Layer("near", 0, -40, Near(L, k)); L.Layer("ground", 0, -5, Ground(L, k)); L.Layer("foreground", -.25, 50, Fore(L, k));

        // Crowd: four rows on their own depths. Tiles overlap by a unit, so independent start frames never show a seam.
        for (int r = 0; r < 4; r++)
        {
            double p = new[] { .55, .4, .25, .12 }[r], y = new[] { 2.35, 1.5, .75, .1 }[r] + (f ? .2 : 0), step = 9, x0 = -1.5; int order = new[] { -62, -57, -54, -50 }[r];
            string file = $"crowd_{r + 1}.png"; L.Save(file, Crowd(r, k)); double end = 21 + 10 * (1 - p); int n = 0;
            for (double x = x0; x < end; x += step) L.Prop($"crowd_{r + 1}_{n++}", file, x + 5, y, order, 8, (f ? 12 : 9) + r % 2, parallax: p, flip: n % 2 == 0);
        }
        L.Save("lighters.png", Lighters(k)); foreach (var (x, i) in new[] { (4.0, 0), (15, 1), (26.0, 2) }) L.Prop("lighters_" + i, "lighters.png", At(x, .7), 3.4, -79, 8, 6, parallax: .7, flip: i == 1);

        L.Save("searchlight.png", FlipY(Sweep(256, 288, 24, k.Beam, 22, f ? 44 : 96))); foreach (var (x, i) in new[] { (5.5, 0), (11.0, 1), (19.0, 2), (24.5, 3) }) if (!f || i is 0 or 3) L.Prop("searchlight_" + i, "searchlight.png", At(x, .8), 3.4, -90, 24, 4 + i % 3, parallax: .8, flip: i % 2 == 1);
        L.Save("screen.png", Screen(k)); L.Prop("screen_l", "screen.png", At(5.2, .4), 4.55, -59, 8, 8, parallax: .4); L.Prop("screen_r", "screen.png", At(24.8, .4), 4.55, -59, 8, 7, parallax: .4, flip: true);
        L.Save("flag.png", Flag(k)); foreach (var (x, y, i) in new[] { (3.0, 1.6, 0), (9.2, 2.0, 1), (20.4, 1.9, 2), (27.4, 1.5, 3), (12.2, 1.7, 4) }) L.Prop("flag_" + i, "flag.png", At(x, .3), y, -55, 8, 8 + i % 3, parallax: .3, flip: i % 2 == 1);
        L.Save("surfer.png", Surfer(k)); L.Prop("surfer_a", "surfer.png", At(10.4, .25), 2.55, -53, 8, 8, parallax: .25); if (f) L.Prop("surfer_b", "surfer.png", At(21.3, .25), 2.7, -53, 8, 10, parallax: .25, flip: true);

        L.Save("spotlight.png", Sweep(256, 288, 24, k.Beam, 20, f ? 44 : 84)); L.Save("spotlight_core.png", Sweep(224, 256, 24, k.Core, 12, f ? 48 : 84)); L.Save("light_can.png", Arena.Can());
        foreach (var (x, i) in new[] { (4.5, 0), (9.5, 1), (20.5, 2), (25.5, 3) }) if (!f || i is 0 or 3) L.Prop("spot_" + i, "spotlight.png", x, 8.3, -48, 24, 5 + i % 3, "top-center", flip: i > 1);
        L.Prop("spot_c0", "spotlight_core.png", 12.5, 8.3, -47, 24, 6, "top-center"); if (!f) L.Prop("spot_c1", "spotlight_core.png", 17.5, 8.3, -47, 24, 6, "top-center", flip: true);
        foreach (var (x, i) in new[] { (4.5, 0), (9.5, 1), (12.5, 2), (17.5, 3), (20.5, 4), (25.5, 5) }) if (!f || i is not (3 or 4)) L.Prop("can_" + i, "light_can.png", x, 8.75, -32, pivot: "top-center");
        L.Save("banner.png", Banner(k)); foreach (var (x, i) in new[] { (1.7, 0), (28.3, 1) }) L.Prop("banner_" + i, "banner.png", x, 9.0, -38, 6, 6 + i, "top-center", flip: i == 1);

        L.Save("flame_jet.png", Arena.Jet()); foreach (var (x, i) in new[] { (2.0, 0), (10.2, 1), (19.8, 2), (28.0, 3) }) L.Prop("jet_" + i, "flame_jet.png", x, 0, -34, 10, 12, loop: false, autoplay: false, interact: "pyro");
        L.Save("chain.png", ChainLong()); foreach (var (x, y, i) in new[] { (3.25, 2.5, 0), (7.75, 2.5, 1), (22.25, 2.5, 2), (26.75, 2.5, 3), (12.75, 5.0, 4), (17.25, 5.0, 5) }) L.Prop("chain_" + i, "chain.png", x, y - .05, -11);
        L.Save("edge_wall.png", Edge(f ? 171 : 133)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        L.Save("embers.png", Embers(160, 160, f ? 22 : 8, 20, 23, Ramp("FFE9A0 FFC24A FF8A24 C24A1E 6B1A18")));
        for (int i = 0; i < (f ? 5 : 2); i++) L.Prop("embers_" + i, "embers.png", f ? 3 + i * 6 : 8 + i * 14, i % 2 * 3.2, -33, 20, 8 + i % 3, flip: i % 2 == 1);
        if (f)
        {
            L.Save("flame_wall.png", FlameWall(256, 96)); for (int i = 0; i < 4; i++) L.Prop("flames_" + i, "flame_wall.png", -1 + 4 + i * 8, 2.6, -58, 8, 9 + i % 2, parallax: .4);
            L.Save("ash.png", Reverse(Embers(160, 192, 16, 20, 51, Ramp("6B1A18 C24A1E FF8A24 FFC24A FFE9A0")), 20)); for (int i = 0; i < 4; i++) L.Prop("ash_" + i, "ash.png", 4 + i * 7.3, 3.4, -31, 20, 8 + i % 3, flip: i % 2 == 0);
            L.Save("rig_fire.png", FlameWall(64, 40, true)); foreach (var (x, y, i) in new[] { (3.2, 8.65, 0), (7.2, 8.65, 1), (13.4, 9.0, 4), (24.4, 8.65, 2), (27.2, 8.65, 3) }) L.Prop("rig_fire_" + i, "rig_fire.png", x, y - .1, -39, 8, 9 + i % 3);
        }
        var (a, b, c) = Riser(k); L.Slices("riser", a, b, c);
        L.Platform("floor", 0, 0, W, null); L.Platform("riser_left", 3, 2.5, 5, "riser"); L.Platform("riser_right", 22, 2.5, 5, "riser"); L.Platform("riser_top", 12.5, 5, 5, "riser");
        L.Doc.spawns = new() { ["player"] = new(6, 0), ["boss"] = new(22, 0), ["bossStage"] = new(15, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        string main = f ? "#FF7A1A" : "#8E7AD8"; L.Light(15, 6.5, main, 9, .5); L.Light(5, 6.5, main, 6, .5); L.Light(25, 6.5, main, 6, .5); L.Light(15, 2.5, f ? "#FFC24A" : "#FFC27A", 9, .4); if (f) { L.Light(3, 1.5, "#FF7A1A", 5, .6); L.Light(27, 1.5, "#FF7A1A", 5, .6); }
        L.WriteJson(); return L;
    }

    static PixelCanvas FlipY(PixelCanvas s) { var o = new PixelCanvas(s.Width, s.Height); for (int y = 0; y < s.Height; y++) Array.Copy(s.Px, y * s.Width, o.Px, (s.Height - 1 - y) * s.Width, s.Width); return o; }
    static PixelCanvas Reverse(PixelCanvas s, int n) { int w = s.Width / n; var o = new PixelCanvas(s.Width, s.Height); for (int i = 0; i < n; i++) for (int y = 0; y < s.Height; y++) Array.Copy(s.Px, y * s.Width + i * w, o.Px, y * s.Width + (n - 1 - i) * w, w); return o; }

    static PixelCanvas Sky(Location L, Look k)
    {
        var c = L.NewLayer(.92); double cx = Px(Mid, .92);
        c.Shade(0, 0, c.Width, 415, (x, y) => { double n = Fbm(x / 70.0 + y / 200.0, y / 26.0, 31, 4), e = Math.Abs(x - cx) / 380.0; return Pick(k.Sky, y / 260.0 * .75 + (n - .5) * (k.Fire ? .95 : .6) + .04 - e * .12, x, y); });
        if (!k.Fire) for (int i = 0; i < 60; i++) c.Set((int)(Hash(i, 0, 9) * c.Width), (int)(Hash(i, 1, 9) * 120), C("4C4468")); return c;
    }

    /// <summary>Stadium bowl packed with thousands of heads, and the horned colossus rising out of it.</summary>
    static PixelCanvas Far(Location L, Look k)
    {
        var c = L.NewLayer(.7); double cx = Px(Mid, .7); var s = k.Stand;
        double Top(double x) { double u = Math.Abs(x - cx) / 330.0; return 206 - 104 * Math.Pow(Math.Min(1.15, u), 1.5); }
        for (int x = 0; x < c.Width; x++)
        {
            double top = Top(x); for (int y = (int)top; y < 416; y++)
            {
                double d = y - top, tier = d / (30 + d * .12); int band = (int)tier; double q = tier - band;
                if (y > 262) { c.Set(x, y, s[y > 300 ? 0 : 1]); continue; }
                if (d < 2) { c.Set(x, y, s[4]); continue; } if (q < .09) { c.Set(x, y, s[3]); continue; } if (q < .2) { c.Set(x, y, s[0]); continue; }
                int hx = x / 4, hy = (int)(d / 4); double h = Hash(hx, hy, 5); int ix = x % 4, iy = (int)d % 4; bool head = ix is > 0 and < 3 && iy is > 0 and < 3 || h > .7 && ix == 1;
                bool aisle = (int)((x - cx + 2000) / (1 + d * .001)) % 74 < 5; c.Set(x, y, aisle ? s[0] : head ? (h > .985 ? C("FFC24A") : s[h > .55 ? 3 : 2]) : s[1]);
            }
        }
        // Light masts on the rim of the bowl
        foreach (double o in new[] { -300, -205, 205, 300 }) { int x = (int)(cx + o), t = (int)Top(x); c.Rect(x - 2, t - 46, 4, 46, s[1]); c.Rect(x - 13, t - 62, 26, 18, s[1]); for (int i = 0; i < 4; i++) for (int j = 0; j < 2; j++) c.Rect(x - 11 + i * 6, t - 60 + j * 8, 4, 5, k.Fire && (i + j) % 3 != 0 ? s[2] : C(k.Fire ? "FFC24A" : "E8DEFF")); }
        Colossus(c, cx, 142, 52, k);
        if (k.Fire) for (int x = 0; x < c.Width; x++) { double fade = Math.Min(1, (Math.Abs(x - cx) - 60) / 90.0), h = 12 + 46 * Math.Pow(Fbm(x / 22.0, 4, 77, 3), 2) + Noise(x / 4.0, 8, 78) * 12, t = Top(x); if (fade <= 0) continue; h *= fade; for (int y = (int)(t - h); y < t + 3; y++) { double v = (t + 3 - y) / (h + 3); c.Set(x, y, Pick(Fire, 1 - v * .95, x, y, .5)); } }
        Glow(c, cx, 150, 210, 150, k.Fire ? C("FF8A3A") : C("9A80FF"), k.Fire ? .34 : .22, 1); return c;
    }

    /// <summary>Iron goat skull the size of a building. s = half the face width.</summary>
    static void Colossus(PixelCanvas c, double x, double y, double s, Look k)
    {
        var m = k.Skull; bool f = k.Fire;
        foreach (int d in new[] { -1, 1 })
        {
            if (f && d == 1) { Horn(c, new(x + s * .7, y - s * .4), new(x + s * 1.5, y - s * 1.1), new(x + s * 2.1, y - s * 1.0), s * .5, m); c.Poly(new Pt[] { new(x + s * 1.55, y - s * 1.32), new(x + s * 2.0, y - s * 1.42), new(x + s * 1.84, y - s * 1.16), new(x + s * 2.16, y - s * 1.1), new(x + s * 1.86, y - s * .96), new(x + s * 1.98, y - s * .74), new(x + s * 1.5, y - s * .84) }, (px, py) => px > x + s * (1.78 + .12 * Hash(py / 3, 1, 4)) ? C("DB5E1E") : m[2]); }
            else { Horn(c, new(x + d * s * .7, y - s * .4), new(x + d * s * 3.5, y - s * 2.3), new(x + d * s * 2.9, y + s * .9), s * .5, m); }
            c.Limb(new(x + d * s * .9, y - s * .1), new(x + d * s * 1.75, y + s * .3), s * .22, s * .05, m[2]);
        }
        var face = new Pt[] { new(x - s * .75, y - s * .85), new(x, y - s), new(x + s * .75, y - s * .85), new(x + s * 1.05, y - s * .1), new(x + s * .72, y + s * .45), new(x + s * .5, y + s * 1.7), new(x + s * .3, y + s * 1.95), new(x - s * .3, y + s * 1.95), new(x - s * .5, y + s * 1.7), new(x - s * .72, y + s * .45), new(x - s * 1.05, y - s * .1) };
        c.Poly(face, (px, py) =>
        {
            double u = (px - x) / s, v = (py - y) / s, tone = .62 - Math.Abs(u) * .34 - v * .15 + (Math.Abs(u) < .16 ? .14 : 0) + (Fbm(px / 9.0, py / 9.0, 61, 2) - .5) * .28;
            if (py % 26 == 0 || Math.Abs(px - x) is > 30 and < 31.5 && v > -.8) return m[0]; if (py % 26 == 1) tone += .12; if (px % 13 == 5 && py % 26 == 5) return m[5]; return Pick(m, tone, px, py, .5);
        });
        foreach (int d in new[] { -1, 1 })
        {
            Pt[] E(double g) => new Pt[] { new(x + d * s * (.24 - g), y + s * (.28 + g)), new(x + d * s * (.5), y - s * (.12 + g)), new(x + d * s * (.9 + g), y - s * (.3 + g)), new(x + d * s * (.8 + g), y + s * (.16 + g)), new(x + d * s * .5, y + s * (.38 + g)) };
            c.Poly(E(.06), m[0]); c.Poly(E(0), f ? C("DB5E1E") : C("7A4A1E")); c.Ellipse(new(x + d * s * .57, y + s * .06), s * .17, s * .13, k.Eye);
            c.Poly(new Pt[] { new(x + d * s * .06, y + s * 1.05), new(x + d * s * .26, y + s * 1.2), new(x + d * s * .16, y + s * 1.48) }, m[0]);
            c.Limb(new(x + d * s * .15, y - s * .22), new(x + d * s * 1.0, y - s * .48), s * .1, s * .05, m[4]);
        }
        for (int i = -3; i <= 3; i++) c.Rect((int)(x + i * s * .13) - 2, (int)(y + s * 1.7), 5, (int)(s * .22), i % 2 == 0 ? m[4] : m[3]);
        if (f) { Pt p = new(x - s * .2, y - s); foreach (var (a, b) in new[] { (-.05, -.7), (-.25, -.5), (-.05, -.3), (-.16, 0), (.05, .25), (-.05, .6) }) { Pt q = new(x + a * s, y + b * s); c.Limb(p, q, 2.4, 1.8, C("DB5E1E")); c.Line(p, q, C("FFC24A")); p = q; } }
    }

    static PixelCanvas Lighters(Look k) => PixelCanvas.Strip(Frames(8, 320, 112, (c, i, t) =>
    {
        for (int j = 0; j < 60; j++) { double b = Math.Sin((t + Hash(j, 3, 8)) * Tau); if (b < -.2) continue; int x = 2 + (int)(Hash(j, 1, 8) * 314), y = 4 + (int)(Hash(j, 2, 8) * 104); c.Set(x, y, b > .4 ? C("FFE9A0") : C("C8843A")); if (b > .8) { c.Set(x, y - 1, C("FFC24A")); } }
    }));

    /// <summary>PA towers left and right that carry the screens.</summary>
    static PixelCanvas Towers(Location L, Look k)
    {
        var c = L.NewLayer(.4); var m = k.Fire ? Ramp("10090C 1E1014 321A1C 54281E") : Ramp("0C0A13 171423 252038 3A3256"); int Y(double y) => Location.Y(y);
        foreach (int s in new[] { -1, 1 })
        {
            double x = Px(Mid + s * 9.8, .4); foreach (int o in new[] { -86, 86 }) Truss(c, (int)x + o - 7, 0, 14, 336, m, true); Truss(c, (int)x - 100, Y(8.6), 200, 14, m); Truss(c, (int)x - 93, Y(4.45), 186, 12, m);
            // Line arrays hang on the inner side
            int ax = (int)(x - s * 118) - 17; Chain(c, ax + 17, 0, Y(8.3), m); for (int i = 0; i < 6; i++) { int sh = i * i / 5; Box(c, ax - s * sh, Y(8.3) + i * 19, 34, 18, m, 1); c.Rect(ax - s * sh, Y(8.3) + i * 19, 34, 1, m[3]); foreach (int q in new[] { 9, 25 }) { c.Ellipse(new(ax - s * sh + q, Y(8.3) + i * 19 + 9.5), 6, 6, m[0]); c.Ellipse(new(ax - s * sh + q, Y(8.3) + i * 19 + 9.5), 2, 2, m[3]); } }
        }
        return c;
    }

    static PixelCanvas Screen(Look k) => PixelCanvas.Strip(Frames(8, 176, 112, (c, i, t) =>
    {
        var p = k.Panel; bool f = k.Fire; Box(c, 1, 1, 174, 110, f ? Ramp("120A0D 24141A 3C2224 6A3626") : Ramp("0E0C16 1E1A2C 322C48 5A4E80"), 2);
        var v = new PixelCanvas(164, 100); v.Fill(p[0]); double beat = Math.Abs(Math.Sin(t * Tau)); int jit = f ? (int)(Hash(i, 2, 3) * 9) - 4 : 0;
        v.Shade(0, 0, 163, 99, (x, y) => { double a = Math.Atan2(y - 44, x - 82); return Math.Sin(a * 9 + t * Tau) > .3 ? p[1] : p[0]; });
        Skull(v, 82 + jit, 38 - beat * 3, 22, new[] { p[0], p[1], p[2], p[3], p[4] }, C("FFC24A"));
        for (int b = 0; b < 27; b++) { int h = 3 + (int)(16 * Math.Abs(Math.Sin(b * 1.7 + t * Tau * (1 + b % 2)))); v.Rect(1 + b * 6, 98 - h, 4, h, b % 3 == 0 ? p[3] : p[2]); }
        for (int y = 0; y < 100; y += 3) for (int x = 0; x < 164; x++) v.Set(x, y, p[0].WithAlpha(110));
        if (f)
        {
            v.Shade(0, 0, 163, 99, (x, y) => { double n = Hash(x / 3, y / 2 + i * 31, 12); int band = (y + i * 13) % 50; return band < 9 && n > .4 ? (n > .8 ? p[3] : p[1]) : x > 112 && y > 34 && (x - 112) + (y - 34) * .9 > 40 + 9 * Hash(x / 9, y / 9, 4) ? p[0] : Rgba.Clear; });
            foreach (double a in new[] { .3, 1.2, 2.2, 3.3, 4.4, 5.5 }) { Pt q = new(118, 42); for (int g = 1; g < 5; g++) { Pt z = new(118 + Math.Cos(a + Hash(g, (int)(a * 10), 6) * .5) * g * 19, 42 + Math.Sin(a + Hash(g, (int)(a * 10), 6) * .5) * g * 19); v.Line(q, z, C("FFD890")); q = z; } }
        }
        c.Blit(v, 6, 6); foreach (int x in new[] { 3, 170 }) for (int y = 4; y < 110; y += 13) c.Rect(x, y, 2, 2, p[3]);
    }));

    /// <summary>One depth row of metalheads. No body crosses the strip edge, so tiles may overlap freely.</summary>
    static PixelCanvas Crowd(int row, Look k)
    {
        const int w = 320; int h = new[] { 72, 88, 104, 120 }[row]; double r = new[] { 3.4, 5.2, 8, 11.5 }[row] * (k.Fire ? 1.12 : 1), gap = new[] { 9.0, 13.1, 19.2, 28.8 }[row]; int n = (int)Math.Round(288 / gap); var body = k.Body[row]; var rim = k.Rim[row]; double jump = r * (k.Fire ? .75 : .42);
        return PixelCanvas.Strip(Frames(8, w, h, (c, i, t) =>
        {
            foreach (int back in new[] { 1, 0 }) for (int j = 0; j < n; j++)
            {
                int id = j * 2 + back + row * 40; double hash = Hash(id, 1, 14), x = 16 + (j + .5) * gap + (back == 1 ? gap * .45 : 0) + (hash - .5) * gap * .3; if (x > w - 15) continue;
                double y = h * .52 - back * r * 1.1 + (Hash(id, 2, 14) - .5) * r * 1.2 - Math.Max(0, Math.Sin(t * Tau + id % 3 * 1.4)) * jump, bang = Math.Sin(t * Tau * (id % 4 == 0 ? 2 : 1) + id) * r * .3; int kind = (int)(Hash(id, 3, 14) * 8), d = id % 2 == 0 ? 1 : -1;
                var f = new PixelCanvas(w, h); var b = back == 1 ? Rgba.Lerp(body, rim, .16) : body;
                f.Limb(new(x, y + r * 1.7), new(x, h + 10), r * 1.45, r * 1.7, b); f.Ellipse(new(x + bang, y), r * .9, r * 1.1, b); f.Limb(new(x + bang, y), new(x, y + r * 1.9), r * 1.05, r * 1.2, b);   // body, head, long hair
                if (kind == 0) foreach (int s in new[] { -1, 1 }) { f.Limb(new(x + bang + s * r * .7, y - r * .4), new(x + bang + s * r * 1.6, y - r * .9), r * .32, r * .24, b); f.Limb(new(x + bang + s * r * 1.6, y - r * .9), new(x + bang + s * r * 1.5, y - r * 1.9), r * .24, .4, b); }
                if (kind == 1) for (int q = -2; q <= 2; q++) f.Limb(new(x + bang + q * r * .25, y - r * .7), new(x + bang + q * r * .5, y - r * 1.8), Math.Max(.8, r * .16), .3, b);
                void Arm(int s, double up)
                {
                    double hx = x + s * r * 1.75 + Math.Sin(t * Tau + id) * r * .25, hy = y - r * up; f.Limb(new(x + s * r * 1.15, y + r * 1.9), new(hx, hy + r * .3), r * .44, r * .32, b);
                    int a = Math.Max(1, (int)Math.Round(r * .24)), fw = Math.Max(3, (int)Math.Round(r * .95)), fx = (int)(hx - fw / 2.0), fy = (int)hy; f.Rect(fx, fy, fw, Math.Max(2, (int)(r * .75)), b); int horn = Math.Max(2, (int)(r * .8)); f.Rect(fx, fy - horn, a, horn, b); f.Rect(fx + fw - a, fy - horn, a, horn, b);
                }
                if (kind >= 3 || k.Fire) Arm(d, 1.7 + hash * .6); if (kind is 5 or 6 || k.Fire && kind % 2 == 0) Arm(-d, 1.5 + hash * .8);
                f.Rim(0, -1, rim); if (row >= 2) f.Rim(d, 0, Rgba.Lerp(body, rim, .5));
                if (kind == 7 && row < 3) { int fx = (int)(x + d * r * 1.75 + Math.Sin(t * Tau + id) * r * .25), fy = (int)(y - r * 3.1); f.Rect(fx, fy, 1 + row / 2, 2 + (i + id) % 2, C("FFC24A")); f.Set(fx, fy, C("FFE9A0")); }
                c.Blit(f, 0, 0);
            }
        }));
    }

    static PixelCanvas Surfer(Look k) => PixelCanvas.Strip(Frames(8, 72, 44, (c, i, t) =>
    {
        var b = k.Body[2]; double y = 26 + Math.Sin(t * Tau) * 3, a = Math.Sin(t * Tau) * 4;
        c.Limb(new(20, y), new(44, y + 1), 5, 5, b); c.Limb(new(44, y), new(56, y - 7 - a), 4, 3, b); c.Limb(new(44, y + 2), new(60, y + 1 + a), 4, 3, b); c.Ellipse(new(13, y - 1), 5, 5, b); c.Limb(new(12, y), new(8, y + 8), 4, 1.5, b);
        c.Limb(new(24, y - 2), new(17, y - 14 + a), 2.4, 2, b); c.Rect(14, (int)(y - 18 + a), 6, 5, b); c.Rect(14, (int)(y - 22 + a), 2, 5, b); c.Rect(18, (int)(y - 22 + a), 2, 5, b); foreach (int x in new[] { 20, 34, 48 }) c.Limb(new(x, 43), new(x + a * .3, y + 5), 2.4, 2, b);
        c.Rim(0, -1, k.Rim[2]);
    }));

    static PixelCanvas Flag(Look k) => PixelCanvas.Strip(Frames(8, 80, 112, (c, i, t) =>
    {
        var m = k.Fire ? Ramp("1A0C10 34161A 55221E 7E3622") : Ramp("120E1C 241C38 3A2D58 584680"); double sway = Math.Sin(t * Tau) * 2; c.Limb(new(12, 111), new(12 + sway, 6), 1.2, 1, m[3]);
        for (int x = 0; x < 58; x++) { double wv = Math.Sin(x * .13 - t * Tau) * 4 * x / 58.0; for (int y = 0; y < 38; y++) { if (x > 46 && Math.Abs(y - 19) < (x - 46) * 1.4) continue; if (k.Fire && x + Hash(x / 3, y / 3, 9) * 16 > 54) continue; double sh = Math.Cos(x * .13 - t * Tau); c.Set((int)(13 + sway + x), (int)(8 + y + wv), y is 0 or 37 ? m[3] : sh > .5 ? m[2] : m[1]); } }
        Skull(c, 34 + sway, 24 + Math.Sin(21 * .13 - t * Tau) * 1.5, 6, new[] { m[3], m[3], k.Rim[0], k.Rim[0], k.Rim[0] }, m[0]);
    }));

    static PixelCanvas Banner(Look k) => PixelCanvas.Strip(Frames(6, 64, 176, (c, i, t) =>
    {
        var m = k.Fire ? Ramp("12090C 2A1216 46191B 6E2A1E") : Ramp("0E0B16 1E182E 30264A 4C3E70"); int len = k.Fire ? 112 : 164; var gold = C(k.Fire ? "B0602A" : "B08A48"); c.Rect(2, 0, 60, 4, Iron[3]); c.Rect(2, 0, 60, 1, Iron[4]);
        for (int x = 0; x < 52; x++) { double tail = k.Fire ? len - 26 * Noise(x / 7.0, 3, 5) - 10 * Hash(x / 2, 1, 5) : len - 18 + 16 * Math.Abs(x - 25.5) / 26.0; for (int y = 4; y < tail; y++) { double wv = Math.Sin(y * .05 - t * Tau) * 3 * y / 164.0, sh = Math.Sin(x * .3 + Math.Sin(y * .03 - t * Tau) * .8); bool hot = k.Fire && y > tail - 4; c.Set((int)(6 + x + wv), y, hot ? Pick(Fire, 1 - (tail - y) / 5, x, y) : x is 2 or 49 ? gold : sh > .6 ? m[2] : sh < -.7 ? m[0] : m[1]); } }
        Skull(c, 32 + Math.Sin(2.5 - t * Tau), 48, 9, new[] { m[0], gold, gold, gold, gold }, m[0]); c.Limb(new(32, 74), new(32, k.Fire ? 92 : 122), 1.5, 1.5, gold); if (!k.Fire) { c.Poly(new Pt[] { new(32, 96), new(18, 90), new(16, 112), new(32, 108), new(48, 112), new(46, 90) }, gold); }
    }));

    /// <summary>Periodic wall of fire; tiles seamlessly in x and loops in time. dome tapers both ends for a single blaze.</summary>
    public static PixelCanvas FlameWall(int w, int h, bool dome = false, int frames = 8) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        int px = w / 8, py = 8; double cell = h / 8.0;
        for (int x = 0; x < w; x++) { double hh = h * (.45 + .5 * Noise(x / 16.0, 5, 41, w / 16) + .1 * Math.Sin(t * Tau + x * Tau * 3 / w)) * (dome ? Math.Sqrt(Math.Sin((x + .5) * Math.PI / w)) : 1); for (int y = 0; y < h; y++) { double v = (h - y) / hh; if (v > 1.15) continue; double n = Fbm(x / 8.0, (y + t * h) / cell, 42, 2, px, py), q = 1.08 - v + (n - .5) * .9; if (q > .22) c.Set(x, y, Pick(Fire, (q - .15) * .85, x, y, .35)); } }
    }));

    /// <summary>Truss between any two points, for the collapsing rig.</summary>
    static void TrussLine(PixelCanvas c, Pt a, Pt b, double th, Rgba[] m)
    {
        Pt d = b - a, u = d * (1 / d.Length), n = new(-u.Y, u.X); int steps = Math.Max(1, (int)(d.Length / th)); for (int i = 0; i < steps; i++) { Pt p = a + u * (i * th), q = p + u * th; c.Limb(i % 2 == 0 ? p : p + n * th, i % 2 == 0 ? q + n * th : q, 1.3, 1.3, m[2]); }
        c.Limb(a, b, 1.8, 1.8, m[4]); c.Limb(a + n * th, b + n * th, 1.8, 1.8, m[3]);
    }

    static PixelCanvas Near(Location L, Look k)
    {
        var c = L.NewLayer(0); int X(double w) => Location.X(w); int Y(double w) => Location.Y(w); int w = c.Width; var rail = k.Fire ? C("8A4632") : C("5A4E80");
        // Barricade in front of the crowd: low, dark, continuous.
        c.Rect(0, Y(.95), w, 31, Iron[0]); for (int x = 0; x < w; x += 32) { Box(c, x, Y(.95) + 3, 31, 27, Ramp("0E0C13 17151E 211F2A 2F2D3A"), 1); c.Line(new(x + 3, Y(.95) + 26), new(x + 27, Y(.95) + 6), Iron[1]); c.Line(new(x + 3, Y(.95) + 6), new(x + 27, Y(.95) + 26), Iron[1]); } c.Rect(0, Y(.95), w, 4, Iron[2]); c.Rect(0, Y(.95), w, 1, rail);
        if (!k.Fire)
        {
            Truss(c, 0, Y(9.15), w, 16, Iron); Truss(c, X(8), Y(9.95), X(22) - X(8), 12, Iron); foreach (double x in new[] { 8, 21.7 }) Truss(c, X(x), Y(10.5), 10, 44, Iron, true); for (int x = 0; x < w; x += 5) c.Set(x, Y(9.15) + 16, rail);
            for (int i = 0; i < 8; i++) { double a = i * 130 - 30; for (int s = 0; s < 70; s++) { double t = s / 69.0; c.Rect((int)(a + 130 * t), (int)(Y(8.65) + 4 * t * (1 - t) * 13), 2, 1, Iron[0]); } }
        }
        else
        {
            var m = Ramp("0E090C 1E1418 342024 5C3428 9A5A34"); Truss(c, 0, Y(9.15), X(8.2), 16, m); Truss(c, X(23.4), Y(9.15), w - X(23.4), 16, m); Truss(c, X(11), Y(9.5), X(14.6) - X(11), 14, m);
            // The rig has snapped: two arms hang into view, above the fighting lane.
            TrussLine(c, new(X(8.2), Y(9.0)), new(X(10.6), Y(6.3)), 13, m); TrussLine(c, new(X(23.4), Y(9.0)), new(X(20.2), Y(7.2)), 13, m); TrussLine(c, new(X(20.2), Y(7.2)), new(X(19.5), Y(5.7)), 11, m);
            foreach (var (x, a, b) in new[] { (X(10.7), 6.5, 5.0), (X(19.6), 5.9, 4.3), (X(14.4), 9.2, 7.6), (X(11.3), 9.2, 8.1) }) for (int y = Y(a); y < Y(b); y++) c.Rect(x + (int)(Math.Sin(y * .09) * 3), y, 2, 1, m[0]);
            foreach (var (x, y) in new[] { (10.6, 6.3), (19.5, 5.7), (8.2, 9.0), (23.4, 9.0) }) { c.Ellipse(new(X(x), Y(y)), 3, 3, C("DB5E1E")); c.Ellipse(new(X(x), Y(y)), 1.5, 1.5, C("FFE9A0")); }
        }
        // PA stacks frame both ends.
        foreach (int s in new[] { -1, 1 }) { int x = s < 0 ? X(-1) : X(W) - 40; for (int r = 0; r < 5; r++) Cabinet(c, x, Y(0) - 50 - r * 50, 72, 50, Ramp("0F0D14 1A1822 282533 3E3A4C"), C(k.Fire ? "6A3022" : "4A4070"), C(k.Fire ? "8A3A1E" : "3E3560"), new[] { 17.0 }); if (k.Fire) Glow(c, x + 36, Y(3), 90, 170, C("FF8A3A"), .4); }
        return c;
    }

    static (PixelCanvas, PixelCanvas, PixelCanvas) Riser(Look k)
    {
        PixelCanvas S(int e)
        {
            var c = new PixelCanvas(32, 26); c.Rect(0, 0, 32, 1, k.Lip); c.Rect(0, 1, 32, 1, k.LipLow); c.Rect(0, 2, 32, 4, Iron[3]); c.Rect(0, 5, 32, 1, Iron[0]); c.Rect(0, 6, 32, 18, Iron[1]);
            c.Poly(new Pt[] { new(16, 8), new(24, 15), new(16, 22), new(8, 15) }, Iron[0]); c.Poly(new Pt[] { new(16, 10), new(21, 15), new(16, 20), new(11, 15) }, C(k.Fire ? "C2541E" : "7A62B8")); c.Rect(15, 12, 2, 5, C(k.Fire ? "FFC24A" : "D8C8FF")); foreach (int x in new[] { 1, 28 }) { c.Rect(x, 9, 3, 12, Iron[2]); c.Rect(x, 9, 3, 1, Iron[3]); }
            if (k.Fire) { c.Rect(4, 6, 2, 9, Iron[0]); c.Line(new(24, 23), new(29, 12), Iron[0]); } c.Rect(0, 23, 32, 1, Iron[2]); c.Rect(0, 24, 32, 1, Iron[0]); Rivets(c, 3, 30, 3, 8);
            if (e != 0) { int x = e < 0 ? 0 : 27; c.Rect(x, 2, 5, 23, Iron[3]); c.Rect(x, 2, 1, 23, Iron[4]); c.Rect(x + 4, 2, 1, 23, Iron[1]); Rivets(c, x + 2, x + 2, 9, 4); Rivets(c, x + 2, x + 2, 19, 4); }
            return c;
        }
        return (S(-1), S(0), S(1));
    }

    static PixelCanvas Ground(Location L, Look k)
    {
        var c = new PixelCanvas(L.NewLayer(0).Width, 80); bool f = k.Fire;
        c.Shade(0, 0, c.Width, 79, (x, y) =>
        {
            if (y == 0) return k.Lip; if (y == 1) return k.LipLow; if (y < 14) { int q = x % 64; return q == 0 || y == 13 ? Iron[0] : q == 1 || y == 2 ? Iron[3] : (x / 2 + y / 2) % 6 == 0 && y is > 4 and < 12 ? Iron[1] : Iron[2]; } if (y < 17) return Ink;
            if (f) { double n = Kit.Rock(x, y, 25, 90, .8), hot = Fbm(x / 34.0, y / 16.0, 19, 2); if (n < 0 && hot > .47) return Pick(LavaRamp, Math.Min(.85, .25 + (hot - .45) * 3), x, y, .3); }
            int b = x % 96; if (b < 8) return b is 0 or 7 ? Iron[0] : y == 17 ? Iron[3] : Iron[2]; if (y < 21) return y == 17 ? Iron[3] : Iron[1];
            int lx = (b - 12) / 5, on = (int)(Hash(x / 96, lx, 3) * 9) + 2; if (b is > 11 and < 92 && y is > 24 and < 64) { int row = (63 - y) / 4; return (b - 12) % 5 == 4 || (63 - y) % 4 == 3 ? Iron[0] : row < on ? (f ? C(row < 3 ? "5A2418" : "3A181A") : C(row < 3 ? "4A3A78" : "2C2446")) : C("15131C"); } return Iron[1];
        });
        return c;
    }

    /// <summary>Front rows of the audience, hands up under the stage lip. Never reaches the floor line.</summary>
    static PixelCanvas Fore(Location L, Look k)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var b = C(k.Fire ? "0C0709" : "08070C"); var rim = C(k.Fire ? "6A2E1C" : "382E54"); int lim = Location.Y(-.55); var f = new PixelCanvas(w, Location.H);
        for (int i = 0; i * 30 < w + 30; i++)
        {
            double x = i * 30 + Hash(i, 1, 55) * 14, y = Location.Y(-1.75) + Hash(i, 2, 55) * 9; f.Ellipse(new(x, y), 9, 11, b); f.Limb(new(x, y), new(x, y + 40), 11, 19, b);
            if (i % 3 != 1) { int s = i % 2 == 0 ? 1 : -1; double hx = x + s * 14, hy = Math.Max(lim + 10, y - 17 - Hash(i, 3, 55) * 10); f.Limb(new(x + s * 11, y + 22), new(hx, hy + 3), 4.5, 3.4, b); f.Rect((int)hx - 5, (int)hy - 2, 10, 8, b); f.Rect((int)hx - 5, (int)hy - 9, 3, 8, b); f.Rect((int)hx + 2, (int)hy - 9, 3, 8, b); }
        }
        f.Rim(0, -1, rim); c.Blit(f, 0, 0); return c;
    }
}

using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Emo;
namespace EnvironmentForge;

/// <summary>The highest place there is: a round floor over a sea of clouds. First only the moon and the wind; then the eclipse, and the stones let go of the ground.</summary>
public static class EmoSpire
{
    const double W = 30, Mid = 15, F = .7, M = .42;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    public static Location Spire(string root) => Build(root, false);
    public static Location Eclipse(string root) => Build(root, true);

    static Location Build(string root, bool e)
    {
        var L = new Location(root, e ? "owl_eclipse" : "owl_spire", e ? "Eclipse" : "The Moonlit Spire", W); double mx = At(Mid, .95); PixelCanvas sky = Sky(L, .95, new(mx, e ? 6.4 : 5.9, e ? 118 : 138, e ? 2 : 1, e ? 330 : 270, e ? .1 : .07, e ? .25 : 1, e ? 47 : 33)), far = Peaks(L, e), mid = Close(L, e), near = Near(L, e);
        var cf = e ? Ramp("2A0C1E 45142C 641E3C 8A2E4C B4506A DC8492 F4BEC0") : Ramp("22244A 343766 4C5084 6E72A6 989CC6 C4C6E0 ECEAF6"); var cn = e ? Ramp("1E0E1E 341830 502444 6C345A 925074 BC7C94 E4B4BE") : Ramp("1E2042 2E3158 444872 60658F 868AB0 B0B4D0 DCDCEC");
        double low = e ? -.95 : -.1; var farTile = Sink(Full(CloudTile(1088, 190, 58, cf, 5)), low, e); var midTile = Sink(Full(CloudTile(1088, 150, 84, cn, 9)), -1.1, e);
        L.Layer("sky", .95, -100, sky); L.SideScrollLayer("clouds_far", -90, farTile, .22); L.Layer("far", F, -80, far); L.SideScrollLayer("clouds_mid", -70, midTile, .5); L.Layer("mid", M, -60, mid); L.SideScrollLayer("clouds_near", -50, Sink(CloudTile(1152, 112, 96, cn, 14), -2.0, e), .95);
        // the floor sits on top of a round tower, so the tiles start low
        foreach (var (id, y) in new[] { ("clouds_far", low), ("clouds_mid", -1.1), ("clouds_near", -2.0) }) { int i = L.Doc.layers.FindIndex(l => l.id == id); L.Doc.layers[i] = L.Doc.layers[i] with { y = y }; }
        L.Layer("near", 0, -40, near); var still = L.NewLayer(0); still.Blit(farTile, 0, Y(low) - 190); still.Blit(midTile, 0, Y(-1.1) - 150);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, .95), (still, 0), (far, F), (mid, M), (near, 0)), 7, e ? .1 : .06, 1.2, Slate, (x, y) => Drum(x, y, e), marks: c => Ring(c, e))); L.SideScrollLayer("clouds_front", 45, CloudTile(1088, 56, 30, cn, 21, 215), 1.7); { int i = L.Doc.layers.FindIndex(l => l.id == "clouds_front"); L.Doc.layers[i] = L.Doc.layers[i] with { y = -3.0 }; }
        var (a, b, d) = Deck(3); L.Slices("ruin", a, b, d); L.Platform("floor", 0, 0, W, null); L.Platform("ruin_left", 3, 2.6, 5, "ruin"); L.Platform("ruin_right", 22, 2.6, 5, "ruin"); L.Platform("ruin_top", 12, 5.2, 6, "ruin");
        if (!e)
        {
            L.Save("low_arch.png", RuinArch(148, 84, 52)); L.Prop("low_arch_l", "low_arch.png", 5.5, 0, -13); L.Prop("low_arch_r", "low_arch.png", 24.5, 0, -13, flip: true); L.Save("high_arch.png", RuinArch(188, 168, 72)); L.Prop("high_arch", "high_arch.png", 15, 0, -14);
            L.Save("wind.png", Wind()); L.Prop("wind_a", "wind.png", 6, 3.4, -20, 24, 9); L.Prop("wind_b", "wind.png", 22, 6.4, -20, 24, 7); L.Save("banner.png", Banner(false)); L.Prop("banner_l", "banner.png", 9.55, 3.3, -15, 16, 9, "top-center"); L.Prop("banner_r", "banner.png", 20.45, 3.3, -15, 16, 8, "top-center", flip: true);
            L.Save("feather.png", Rust.Feather(140, 300, 3)); L.Prop("feather_a", "feather.png", 10.6, .4, -16, 32, 3.4); L.Prop("feather_b", "feather.png", 19.6, .8, -16, 32, 4.2, flip: true); L.Save("raven.png", EmoRoof.Raven(Moon)); L.Prop("raven", "raven.png", 1.5, 6.1, -12, 32, 6);
        }
        else
        {   // everything lighter than grief goes up
            L.ScrollLayer("rising_far", -45, Rising((int)(W + 2) * 32, 70, 1, 5), -.7); L.ScrollLayer("rising_near", 11, Rising((int)(W + 2) * 32, 15, 2, 8), -1.5);
            for (int k = 0; k < 3; k++) L.Save($"stone_{k}.png", FloatStone(k)); int n = 0; foreach (var (x, y, k, p) in new[] { (1.6, 7.6, 0, .3), (8.6, 8.4, 1, .42), (21.6, 8.2, 2, .42), (28.2, 7.2, 1, .3), (10.3, 5.0, 2, .5), (19.9, 5.4, 0, .5), (4.4, 4.9, 1, .5), (25.8, 5.0, 2, .5) }) { L.Prop("stone_" + n, $"stone_{k}.png", At(x, p), y, p > .45 ? -64 : p > .4 ? -56 : -42, 32, 6.5 + n * .37 % 2, "center", parallax: p, flip: n % 2 == 1); n++; }
            L.Save("rubble.png", Hover(150, 60, 9, 3)); L.Prop("rubble_l", "rubble.png", 5.5, .2, -13, 32, 7); L.Prop("rubble_r", "rubble.png", 24.5, .2, -13, 32, 8, flip: true); L.Save("rubble_top.png", Hover(180, 96, 13, 6)); L.Prop("rubble_top", "rubble_top.png", 15, 1.9, -14, 32, 6); L.Save("banner.png", Banner(true)); L.Prop("banner_l", "banner.png", 9.55, 3.6, -15, 16, 6); L.Prop("banner_r", "banner.png", 20.45, 3.6, -15, 16, 7, flip: true);
        }
        Walls(L, W, 3, 12, e ? Blood : Moon, .46); L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); L.Light(Mid, 6, e ? "#C2183A" : "#D8D4E6", 10, e ? .8 : .7); L.Light(Mid, 1, e ? "#8A4060" : "#8A92C0", 12, .35); L.Light(4, 4, "#A78BFF", 7, .25); L.Light(26, 4, "#A78BFF", 7, .25); L.WriteJson(); return L;
    }

    /// <summary>The same clouds once more behind themselves, moved aside: no gap shows the sky below the horizon.</summary>
    static PixelCanvas Full(PixelCanvas c) { var d = new PixelCanvas(c.Width, c.Height); for (int y = 9; y < c.Height; y++) for (int x = 0; x < c.Width; x++) d.Px[y * c.Width + x] = c.Px[(y - 9) * c.Width + (x + 173) % c.Width]; d.Blit(c, 0, 0); return d; }

    /// <summary>Clouds lose light and contrast on their way down into the lane. y: lower edge of the tile in the world.</summary>
    static PixelCanvas Sink(PixelCanvas c, double y0, bool e) { var to = e ? C("543A56") : C("50557A"); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { var p = c.Px[y * c.Width + x]; double wy = y0 + (c.Height - y) / 32.0; if (p.A > 0) c.Px[y * c.Width + x] = Rgba.Lerp(p, to.WithAlpha(p.A), Rust.Step(.2 + .62 * (1 - Soft(1.6, 4.6, wy)), x, y, 9)); } return c; }

    /// <summary>Other towers, far below, that only just reach through the clouds.</summary>
    static PixelCanvas Peaks(Location L, bool e)
    {
        var c = L.NewLayer(F); var m = e ? Ramp("1A0A18 2A1024 401830 5C2440 80385A B05C78 E09AA4") : Ramp("1A1C3C 262A52 383C6A 50558A 7278AC A0A6CE D8D8EC"); foreach (var (x, y, h, hw) in new[] { (5.4, 2.4, 92, 9.0), (7.0, 2.2, 60, 6), (9.0, 2.0, 38, 5), (21.4, 2.2, 74, 7), (23.2, 2.4, 112, 10), (25.2, 2.1, 50, 6), (19.6, 2.0, 30, 4) }) { int s = x < Mid ? 1 : -1; Pinnacle(c, Px(x, F), Y(y) + 60, hw, h + 60, (u, a, b) => Pick(m, .4 + u * s * .3 + (Wrap(b, 9) == 0 ? -.1 : 0) - (b - Y(y)) / 300.0, a, b, .5)); }
        return c;
    }
    /// <summary>What is left of the ring of arches around the platform, on its far side.</summary>
    static PixelCanvas Close(Location L, bool e)
    {
        var c = L.NewLayer(M); var m = e ? Ramp("140A16 241226 3A1E38 543050 744A6C 9E6C88 D8A0AC") : Ramp("14152C 20233F 323656 4A4F74 6A7096 949AC0 D0D2E8"); (double x, double top)[] piers = { (2.2, 7.6), (5.6, 8.3), (9.2, 6.0), (20.8, 5.2), (24.4, 8.0), (27.8, 7.2) }; int foot = Y(.2); for (int i = 0; i < piers.Length; i++)
        {
            var (x, top) = piers[i]; double px = Px(x, M); int s = x < Mid ? 1 : -1; Pier(c, px, Y(top) , foot, 12, .36, s, m, 12, i); void Half(double toX, double cut) { double a0 = px, a1 = Px(toX, M), hw = Math.Abs(a1 - a0) / 2, cx = (a0 + a1) / 2; int sp = Y(top) + 2; for (int y = 0; y < sp; y++) for (int xx = (int)Math.Min(a0, a1); xx <= Math.Max(a0, a1); xx++) { double d = Arch(xx + .5 - cx, y + .5 - sp, hw - 8, .5); double along = Math.Abs(xx - a0) / (2 * hw); if (d < 0 || d > 17 || along > cut + (Noise(y / 5.0, i, 4) - .5) * .14) continue; c.Set(xx, y, Pick(m, .42 + (d < 2 ? .16 : d > 15 ? .24 : 0) + (Frac(Math.Atan2(y - sp, xx - cx) * 6) < .08 ? -.2 : 0) + s * .03, xx, y, .4)); } }
            if (i is 0 or 4) Half(piers[i + 1].x, 1.1); if (i == 1) Half(piers[2].x, .42); if (i == 3) Half(piers[4].x, .3); if (i == 2) Half(12.6, .22);
        }
        Glow(c, Px(Mid, M), Y(5.6), 330, 190, e ? Rose : Moon, .22, .7); Veil(c, 3.8, .6, .62, e ? C("503850") : C("4E5276")); return c;
    }

    static PixelCanvas Near(Location L, bool e)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); Balustrade(c, 0, w, Y(1.15), fy, .46, 11, x => { double u = (x / 32.0 - 1); return u is > 9.9 and < 13.4 || u is > 17.2 and < 19.4 || u is > 2.6 and < 4 || u > 27.6 && !e || e && u is > 20.6 and < 23.2; }, 26);
        foreach (double x in new[] { 1.5, 9.55, 20.45, 28.5 }) { double h = x is 1.5 ? 6.0 : x is 28.5 ? 4.6 : 3.7; Pier(c, X(x), Y(h), fy, 13, .42, x < Mid ? 1 : -1, Slate, 14, (int)x); if (x > 28) c.Shade(X(x) - 20, Y(h) - 1, X(x) + 20, Y(h) + 16, (a, b) => Noise(a / 5.0, b / 5.0, 4) > .5 ? Slate[4] : Rgba.Clear); }
        for (int k = 0; k < 20; k++) { double x = X(Hash(k, 1, 6) * W), r = 3 + 5 * Hash(k, 3, 6); PassageTunnels.Chunk(c, x, fy - r * .4, r, Slate[2..6], k + 5); } Glow(c, X(Mid), Y(3), 420, 150, e ? Rose : Moon, .16, .7); Veil(c, 4.2, .8, .7, e ? C("543A54") : C("50557A")); return c;
    }
    /// <summary>Piece of the old ring that stands free and carries a broken course of stone.</summary>
    static PixelCanvas RuinArch(int w, int h, double hw)
    {
        var c = new PixelCanvas(w, h); double cx = w / 2.0; int spring = h - (int)(h - 16 - Rise(hw, 0)) + 0; c.Shade(0, 0, w - 1, h - 1, (x, y) =>
        {
            double dx = x + .5 - cx, a = Arch(dx, y - spring, hw, 0), edge = w / 2.0 - 3 - Noise(y / 6.0, 2, 5) * 3; if (a < 0 || Math.Abs(dx) > edge || y > spring && a > 18) return Rgba.Clear; double t = .48 + (a < 2 ? .2 : a < 4 ? -.16 : 0) + (dx < 0 ? .05 : -.05) + (Fbm(x / 8.0, y / 8.0, 6, 2) - .5) * .26; if (y > spring) { if (Wrap(y - spring, 22) == 0) t -= .22; } else if (a < 16) t += Frac(Math.Atan2(y - spring, dx) * 5.6) < .08 ? -.24 : 0; else if (Wrap(x + y / 12 * 9, 22) == 0 || y % 12 == 0) t -= .2; return Pick(Slate, t, x, y, .4);
        }); foreach (int g in new[] { -1, 1 }) c.Shade((int)(cx + g * (hw + 9)) - 12, h - 8, (int)(cx + g * (hw + 9)) + 12, h - 1, (x, y) => Slate[y == h - 8 ? 6 : 4]); Neon.Calm(c, 3.4, .6, .76, C("50557A"), h / 32.0); return c;
    }
    /// <summary>The floor is a ring of wedge stones with a crescent of inlay in the middle.</summary>
    static void Ring(PixelCanvas c, bool e) { int w = c.Width; double mx = X(Mid); for (int y = 3; y < 30; y++) for (int x = 0; x < w; x++) { double v = (y - 3) / 26.0, u = (x + .5 - mx) / (150 + v * 60), d = Math.Sqrt(u * u + Math.Pow((v - .5) * 1.9, 2)); if (d is > .9 and < .99) c.Set(x, y, (e ? Red[6] : Haze[7]).WithAlpha(120)); else if (d < .74 && Math.Sqrt(Math.Pow(u - .3, 2) + Math.Pow((v - .42) * 1.9, 2)) > .62) c.Set(x, y, (e ? Red[5] : Haze[7]).WithAlpha(100)); } }
    /// <summary>Drum of the tower under the floor: it curves away to both sides.</summary>
    static Rgba Drum(int x, int y, bool e)
    {
        double u = (x - X(Mid)) / (15.6 * 32.0), round = Math.Sqrt(Math.Max(0, 1 - u * u)); if (y < 41) return Pick(Slate, (y == 33 ? .74 : .46 - (y - 33) * .02) * (.5 + .5 * round), x, y, .3); double s = Math.Asin(Math.Clamp(u, -1, 1)) * 640, dx = Frac(s / 52) * 52 - 26, a = Arch(dx, y - 62, 15); if (a < 0) return a > -2 ? Slate[1] : Pick(e ? Ramp("12060E 2A0E1E 521C30 8A3048") : Ramp("12132A 20244A 3A4070 6068A0"), .2 + (y - 46) / 60.0, x, y, .7); return Blocks((int)s, y, (.36 - (y - 40) / 300.0) * (.45 + .55 * round) + (a < 2 ? .14 : 0), 9, Slate, 30, 12);
    }

    // ---------- moving things ----------
    /// <summary>Thin threads of wind with a curl at the end. 256 x 48, 24 frames.</summary>
    static PixelCanvas Wind() => PixelCanvas.Strip(Frames(24, 256, 48, (c, _, t) =>
    {
        for (int k = 0; k < 3; k++) { double at = Frac(t + k * .37), y0 = 12 + k * 13; for (int i = 0; i < 70; i++) { double s = at * 1.5 - i / 210.0; if (s is < .02 or > .98) continue; double x = 8 + s * 238, y = y0 + Math.Sin(s * 7 + k) * 5, a = Math.Sin(i / 70.0 * Math.PI) * Math.Sin(s * Math.PI); c.Set((int)x, (int)y, Moon.WithAlpha((byte)(120 * a))); } }
    }));
    /// <summary>Torn violet banner. In the wind it streams sideways, in the eclipse it floats upwards. 72 x 96, 16 frames.</summary>
    static PixelCanvas Banner(bool up) => PixelCanvas.Strip(Frames(16, 72, 96, (c, _, t) =>
    {
        for (int s = 0; s < 84; s++) { double v = s / 84.0, sway = Math.Sin(v * 6 - t * Tau) * 7 * v + 16 * v * v, half = 9 - v * 2.5; double y = up ? 92 - s : 3 + s * .92; for (double i = -half; i <= half; i++) { if (v > .74 && Noise(i / 2.6 + 20, 3, 5) * .5 + .62 < v) continue; double x = 30 + i + (up ? sway * .8 : sway); double fold = Math.Cos(v * 6 - t * Tau) * .2 + i / half * .1; c.Set((int)x, (int)y, Math.Abs(i) > half - 1.4 ? Haze[6] : Motif(0, i, s - 32, 8) == 1 ? Haze[7] : Pick(Haze, .46 + fold, (int)x, (int)y, .3)); } }
    }));
    /// <summary>Dust, pebbles and small feathers on their way up. A tile without a seam.</summary>
    static PixelCanvas Rising(int w, int n, double s, int seed)
    {
        const int h = 416; var c = new PixelCanvas(w, h); for (int k = 0; k < n; k++) { double x = 16 + Hash(k, 1, seed) * (w - 32), y = 16 + Hash(k, 2, seed) * (h - 32); int kind = (int)(Hash(k, 3, seed) * 4); if (kind == 0) Feather(c, x, y, (3.4 + 2 * Hash(k, 4, seed)) * s, Hash(k, 5, seed) * 180, C("1E1430"), C("3E2A54"), Red[6]); else if (kind == 1) PassageTunnels.Chunk(c, x, y, (1.4 + 2 * Hash(k, 4, seed)) * s, new[] { C("2A1A2C"), C("5A3A54"), C("C87888") }, k + seed); else c.Rect((int)x, (int)y, (int)Math.Ceiling(s * .8), 1 + (int)s, Red[kind == 2 ? 7 : 6].WithAlpha(190)); } return c;
    }
    /// <summary>Block of the ruin that hangs in the air and bobs. 128 x 112, 32 frames.</summary>
    static PixelCanvas FloatStone(int kind)
    {
        var s = new PixelCanvas(120, 90); var m = Ramp("120A16 22142A 38223E 523656 725272 9C748E D8A2AE"); if (kind == 0) { Pier(s, 60, 6, 60, 13, .42, 1, m, 14, 5); s.Shade(30, 60, 90, 84, (x, y) => Math.Abs(x - 60) < 28 - (y - 60) * 1.1 + Noise(x / 4.0, y / 4.0, 4) * 6 ? Pick(m, .4 - (y - 60) * .012 + (y < 62 ? .3 : 0), x, y, .4) : Rgba.Clear); }
        else if (kind == 1) s.Shade(4, 14, 116, 84, (x, y) => { double u = (x - 60) / 54.0, top = 22 + Noise(x / 9.0, 2, 3) * 4, low = 26 + 50 * (1 - u * u) * (.6 + .5 * Noise(x / 8.0, 4, 7)); return Math.Abs(u) > 1 || y < top || y > low ? Rgba.Clear : Pick(m, y < top + 2 ? .95 : .5 - (y - top) * .007 + (Wrap(x + y / 12 * 13, 26) == 0 || Wrap(y, 12) == 0 ? -.2 : 0) - u * .08, x, y, .4); });
        else { s.Shade(0, 0, 119, 89, (x, y) => { double a = Arch(x - 60, y - 60, 32, .5); return a < 0 || a > 17 || y > 60 + Noise(x / 4.0, 3, 5) * 26 || x > 74 && y < 44 + Noise(x / 4.0, 2, 6) * 12 ? Rgba.Clear : Pick(m, .46 + (a < 2 ? .2 : a > 15 ? .3 : 0) + (Frac(Math.Atan2(y - 60, x - 60) * 5) < .1 ? -.2 : 0), x, y, .4); }); }
        s.Outline(C("0E0812")); return PixelCanvas.Strip(Frames(32, 128, 112, (c, _, t) => { c.Blit(s, 4, (int)Math.Round(8 + 4 * Math.Sin(t * Tau))); for (int k = 0; k < 7; k++) { double x = 20 + k * 14, y = 84 + Hash(k, 1, kind) * 14 + 3 * Math.Sin((t + Hash(k, 2, kind)) * Tau), r = 1.6 + 2.4 * Hash(k, 3, kind); PassageTunnels.Chunk(c, x, y, r, new[] { m[1], m[3], m[5] }, k + kind * 9); } }));
    }
    /// <summary>Broken pieces that hang in the air under a slab instead of carrying it. 32 frames.</summary>
    static PixelCanvas Hover(int w, int h, int n, int seed) => PixelCanvas.Strip(Frames(32, w, h, (c, _, t) =>
    {
        for (int k = 0; k < n; k++) { double u = (k + .5) / n, x = 12 + u * (w - 24), r = 4 + 8 * Hash(k, 3, seed), y = 12 + Hash(k, 1, seed) * (h - 28) + 2.6 * Math.Sin((t + Hash(k, 2, seed)) * Tau); PassageTunnels.Chunk(c, x, y, r, new[] { C("38304A"), C("565070"), C("9088AC") }, k + seed); } for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], C("543A54"), .3);
    }));
}

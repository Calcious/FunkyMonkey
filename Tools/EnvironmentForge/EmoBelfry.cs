using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Emo;
namespace EnvironmentForge;

/// <summary>The Belfry: inside the tower at night. The great dial seen from behind, wheels that turn without a sound, and bells in the dark all the way up.</summary>
public static class EmoBelfry
{
    const double W = 26, Mid = 13, D = .5, P = .22;
    /// <summary>Where the bells of the game hang: the middle of the bell. The headstock above it starts Hang higher.</summary>
    public static readonly (double x, double y)[] Bells = { (4, 5.2), (13, 7.4), (22, 5.2) };
    const double Hang = 1.25;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Stone = Ramp("0C0B15 151424 201F34 2E2D48 40405E 565878 747A98 A4AAC4"), Glass = Ramp("16142A 262444 3A3A62 545884 7680AA A2ACCC D0D4E8 F0F0FA");
    static readonly Rgba Beam = C("B4BCE0");

    public static Location Build(string root)
    {
        var L = new Location(root, "owl_belfry", "The Belfry", W); PixelCanvas dial = Dial(L), wall = Wall(L), near = Near(L);
        L.Layer("dial", D, -100, dial); L.Layer("wall", P, -70, wall); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (dial, D), (wall, P), (near, 0)), 5, .0, 1.1, Timber.Select((q, i) => Rgba.Lerp(q, Stone[i], .55)).ToArray(), Below, planks: true)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("gear_big.png", Gear(208, 18, 8, 6, .44)); L.Save("gear_mid.png", Gear(136, 12, 8, 5, .5)); L.Save("gear_small.png", Gear(76, 9, 8, 4, .56)); void G(string id, string f, double x, double y, double fps, bool flip = false, int order = -66) => L.Prop(id, f, At(x, P), y, order, 8, fps, "center", parallax: P, flip: flip);
        G("gear_a", "gear_big.png", 8.0, 8.9, 5); G("gear_b", "gear_mid.png", 4.0, 9.4, 7.5, true); G("gear_c", "gear_small.png", 5.4, 7.3, 10, true, -65); G("gear_d", "gear_big.png", 18.0, 9.0, 5, true); G("gear_e", "gear_mid.png", 22.2, 9.0, 7.5); G("gear_f", "gear_small.png", 20.3, 7.0, 10, false, -65);
        L.Save("moonbeam.png", Rust.ShaftSprite(330, 290, 214, 300, -.62, 15, Beam, 58, 4)); L.Prop("beam_l", "moonbeam.png", 5.2, 0, -15); L.Prop("beam_r", "moonbeam.png", 20.8, 0, -15, flip: true); L.Save("dust.png", Rust.Dust(224, 200, 26, 5, Moon)); L.Prop("dust_l", "dust.png", 6, 1.2, -14, 24, 4); L.Prop("dust_m", "dust.png", 13, 2, -14, 24, 3.5, flip: true); L.Prop("dust_r", "dust.png", 20, 1.4, -14, 24, 4.5);
        L.Save("rope.png", Rope()); foreach (var (x, i) in new[] { (8.55, 0), (17.45, 1) }) L.Prop("rope_" + i, "rope.png", x, 10.4, -13, 32, 7 + i, "top-center", flip: i == 1); L.Save("feather.png", Rust.Feather(110, 320, 4)); L.Prop("feather_a", "feather.png", 10.4, .2, -16, 32, 4.5); L.Prop("feather_b", "feather.png", 18.9, .2, -16, 32, 3.6, flip: true); L.Save("raven.png", EmoRoof.Raven(Mist)); L.Prop("raven", "raven.png", 16.6, 9.61, -12, 32, 6, flip: true);
        L.Save("candle_nook.png", Candles(56, 46, 5, 6, .8, 60, 12)); L.Prop("candles_l", "candle_nook.png", .95, 1.9, -13, 12, 9); L.Prop("candles_r", "candle_nook.png", 25.05, 1.9, -13, 12, 8, flip: true);
        Walls(L, W, 0, 8, Mist, .42); var (a, b, d) = Deck(1); L.Slices("beam", a, b, d); L.Platform("floor", 0, 0, W, null); L.Platform("beam_left", 1.5, 2.6, 5, "beam"); L.Platform("beam_right", 19.5, 2.6, 5, "beam"); L.Platform("beam_top", 9.5, 4.6, 7, "beam");
        L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); L.Light(Mid, 6.3, "#A9B2E0", 7, .55); L.Light(4, 6, "#B4BCE0", 5, .35); L.Light(22, 6, "#B4BCE0", 5, .35); L.Light(Mid, 1.4, "#68708A", 9, .3); L.Light(.95, 2.8, "#F0B85A", 3, .45); L.Light(25.05, 2.8, "#F0B85A", 3, .45); L.WriteJson(); return L;
    }

    /// <summary>The clock face from inside: cold light in milky glass, minute marks and hands as shadows. Its middle stays empty for the bell in front of it.</summary>
    static PixelCanvas Dial(Location L)
    {
        var c = L.NewLayer(D); double cx = Px(Mid, D), cy = Y(6.1); const double R = 164; c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy), a = Frac(Math.Atan2(dy, dx) / Tau + 1.25); if (r > R + 14) return Blocks(x, y, .3 + Math.Max(0, 1 - (r - R - 14) / 80) * .16, 5, Stone, 30, 15); if (r > R) return Pick(Stone, .34 + (r > R + 12 ? .25 : 0) + (Wrap((int)(a * 60), 5) == 0 && r < R + 9 && r > R + 4 ? .3 : 0) - dy / R * .1, x, y, .4);
            double t = .64 - r / R * .22 - (dx + dy) / R * .08 + (Fbm(x / 30.0, y / 30.0, 6, 3) - .5) * .22; bool ring = r is > 157 or (> 122 and < 125) or (> 76 and < 78); double min = Frac(a * 60 + .5), five = Frac(a * 12 + .5), arc = Math.Abs(five - .5) / 12 * Tau * r, arcm = Math.Abs(min - .5) / 60 * Tau * r;
            if (ring) return Stone[2]; if (r > 125 && arcm < 1.1 && r > 148) return Stone[2]; if (r is > 128 and < 146 && arc < 3.4) return Stone[1]; if (r is > 78 and < 122 && arc < 1.3) return Stone[3]; if (r < 76 && Frac(a * 6 + .25) is var s && Math.Abs(s - .5) / 6 * Tau * r < 1.1) t -= .1;
            return Pick(Glass, t, x, y, .7);
        });
        void Hand2(double deg, double len, double w) { Pt d = new Pt(0, -1).Rotate(deg), o = new(cx, cy); c.Limb(o, o + d * len, w, w * .5, Stone[1]); Pt e = o + d * (len * .74); c.Ellipse(e, w * 2.4, w * 3.4, (u, v) => u * u + v * v > .34 ? Stone[1] : Rgba.Clear, deg); } Hand2(-38, 92, 4); Hand2(52, 140, 3); c.Ellipse(new(cx, cy), 9, 9, Stone[1]); Veil(c, 4.4, 1.6, .5, C("484C70")); return c;
    }

    /// <summary>Tower wall with the round opening to the dial, and louvred windows that slice the moonlight.</summary>
    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width; double mx = Px(Mid, P), my = Y(5.9); c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double dx = x + .5 - mx, r = y < my ? Math.Sqrt(dx * dx + (y - my) * (y - my)) : Math.Abs(dx); const double R = 146; if (r < R) return Rgba.Clear; if (r < R + 18) { double k = Frac(Math.Atan2(Math.Min(0, y - my), dx) * 7.4), q = y > my ? Wrap(y, 20) / 20.0 : k; return Pick(Stone, .5 - (r - R) * .008 + (r < R + 2 ? .24 : r > R + 16 ? -.24 : 0) + (q < .07 ? -.24 : 0) + (Fbm(x / 7.0, y / 7.0, 4, 2) - .5) * .2, x, y, .4); }
            return Blocks(x, y, .4 - Math.Max(0, (Y(7.0) - y) / 240.0), 17, Stone, 36, 17);
        });
        foreach (double wx in new[] { 4.4, 21.6 }) { double cx = Px(wx, P); int spring = Y(5.2), foot = Y(2.0); c.Shade((int)cx - 46, spring - 80, (int)cx + 46, foot + 7, (x, y) => { double a = Arch(x + .5 - cx, y + .5 - spring, 34, .7); if (y >= foot) return Pick(Stone, y == foot ? .74 : .46, x, y); if (a > 10) return Rgba.Clear; if (a > 0) return Pick(Stone, .5 + (a > 8.6 ? .16 : a < 2 ? -.24 : 0), x, y, .4); if (Math.Abs(x + .5 - cx) < 2) return Stone[1]; int b = Wrap(y, 13); double g = .5 + (spring - y) / 420.0 + (Fbm(x / 20.0, y / 14.0, 3, 2) - .5) * .3; return b < 5 ? Pick(Glass, g, x, y, .6) : b < 7 ? Stone[6] : b < 11 ? Stone[3] : Stone[1]; }); Glow(c, cx, Y(4.6), 130, 150, Beam, .3); }
        // bells of the upper floors, further and further up in the dark
        foreach (var (y, s, k0) in new[] { (9.95, .52, 0), (8.35, .74, 1) }) { int by = Y(y); c.Shade(0, by - 7, w - 1, by, (x, yy) => Math.Abs(x - mx) < 150 && y < 9 ? Rgba.Clear : Pick(Timber, .34 - (yy - by + 7) * .02, x, yy, .4)); for (int k = 0; k < 14; k++) { double x = 26 + k * (w - 52) / 13.0 + k0 * 18; if (Math.Abs(x - mx) < 172 && y < 9) continue; var b = new PixelCanvas(80, 80); Bell(b, 40, 6, s, 0, 0, 0); for (int i = 0; i < b.Px.Length; i++) if (b.Px[i].A > 0) b.Px[i] = Rgba.Lerp(Stone[1], b.Px[i], .3 + k0 * .16); c.Blit(b, (int)x - 40, by - 3); } }
        Neon.Calm(c, 11, 7.5, 1); Veil(c, 4.4, 1.2, .5, C("4C5072")); return c;
    }

    /// <summary>The oak frame the bells hang in: a post on each side, a headstock right above every bell, braces and pegs.</summary>
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); Rgba Oak(double t, int x, int y, bool up) => Pick(Timber, t + (Noise(up ? x / 1.8 : x / 40.0, up ? y / 40.0 : y / 1.8, 5) - .5) * .26, x, y, .4);
        void Post(double wx, double top, int hw, double tone) { int x0 = X(wx) - hw; c.Shade(x0, Y(top), x0 + hw * 2, fy - 1, (x, y) => Oak(tone + (x - x0 < 2 ? .26 : x - x0 > hw * 2 - 3 ? -.2 : 0), x, y, true)); foreach (double y in new[] { .5, 3.1 }) { c.Rect(x0 - 1, Y(y), hw * 2 + 3, 8, Iron[3]); c.Rect(x0 - 1, Y(y), hw * 2 + 3, 1, Iron[5]); c.Set(x0 + 3, Y(y) + 4, Iron[6]); c.Set(x0 + hw * 2 - 3, Y(y) + 4, Iron[6]); } }
        void Bar(double x0, double x1, double y, int h, double tone) { c.Shade(X(x0), Y(y) - h, X(x1), Y(y) - 1, (x, yy) => { int b = yy - Y(y) + h; return Oak(tone + (b < 2 ? .26 : b > h - 3 ? -.24 : 0), x, yy, false); }); foreach (double e in new[] { x0 + .12, x1 - .12 }) c.Rect(X(e) - 1, Y(y) - h / 2 - 1, 3, 3, Timber[1]); }
        void Brace(double x0, double y0, double x1, double y1) => c.Limb(new(X(x0), Y(y0)), new(X(x1), Y(y1)), 5, 5, (t, s) => Timber[s < -.6 ? 5 : s > .5 ? 1 : 3]);
        // braces first, then posts, then the headstocks
        Brace(9.05, 7.4, 10.6, 8.8); Brace(16.95, 7.4, 15.4, 8.8); Brace(6.9, 5.4, 5.8, 6.6); Brace(19.1, 5.4, 20.2, 6.6); Post(6.95, 9.0, 8, .42); Post(19.05, 9.0, 8, .42); Post(9.0, 11, 9, .46); Post(17.0, 11, 9, .46);
        Bar(-1, 7.25, 5.2 + Hang, 18, .5); Bar(18.75, 27, 5.2 + Hang, 18, .5); Bar(8.6, 17.4, 7.4 + Hang, 20, .56); Bar(-1, 27, 9.9, 16, .34); foreach (var (x, y) in Bells) { int bx = X(x), by = Y(y + Hang); foreach (int g in new[] { -1, 1 }) { c.Rect(bx + g * 15 - 4, by - 21, 8, 21, Iron[3]); c.Rect(bx + g * 15 - 4, by - 21, 8, 1, Iron[5]); c.Rect(bx + g * 15 - 4, by - 21, 1, 21, Iron[5]); foreach (int j in new[] { 5, 13 }) c.Set(bx + g * 15, by - 21 + j, Iron[6]); } }
        // stone foot of the wall with a niche for candles
        c.Shade(0, Y(1.05), w, fy - 1, (x, y) => { int b = y - Y(1.05); return b < 5 ? Pick(Stone, b == 0 ? .78 : .56, x, y, .3) : Blocks(x, y, .4, 23, Stone, 40, 15); }); foreach (double x in new[] { .95, 25.05 }) { c.Shade(X(x) - 34, Y(1.9), X(x) + 34, Y(1.05), (a, y) => y < Y(1.9) + 5 ? Pick(Stone, y == Y(1.9) ? .82 : .56, a, y) : Blocks(a, y, .42, 25, Stone, 22, 12)); }
        Veil(c, 4.0, 1.0, .66, C("4E5274")); return c;
    }

    /// <summary>Iron wheel. The loop turns it by one tooth.</summary>
    static PixelCanvas Gear(int size, int teeth, int frames, int spokes, double tone) => PixelCanvas.Strip(Frames(frames, size, size, (c, _, t) =>
    {
        double o = size / 2.0, R = o - 2, tooth = Math.Max(6, size * .055), turn = t / teeth; int n = spokes; c.Shade(0, 0, size - 1, size - 1, (x, y) =>
        {
            double dx = x + .5 - o, dy = y + .5 - o, r = Math.Sqrt(dx * dx + dy * dy); if (r > R) return Rgba.Clear; double a = Math.Atan2(dy, dx) / Tau - turn, f = Math.Abs(Frac(a * teeth) - .5) * 2; if (r > R - tooth && f < .42 + (r - R + tooth) / tooth * .16) return Rgba.Clear; double rim = R - tooth, w = size * .085, light = -(dx + dy) / r * .16;
            if (r > rim - w) { double k = (r - rim + w) / w; return Pick(Iron, tone + light + (k > .9 && r < rim ? .14 : k < .12 ? -.2 : 0) + (Fbm(x / 8.0, y / 8.0, 3, 2) - .5) * .12, x, y, .4); } if (r < size * .1) return r < size * .035 ? Iron[0] : Pick(Iron, tone + .1 + light, x, y, .3);
            // spokes must look the same after one tooth, so there are as many as fit the wheel: a pierced disc between them
            double s = Math.Abs(Frac(a * teeth) - .5) * 2, wide = r / rim; return s > .55 + wide * .12 || r < size * .17 ? Pick(Iron, tone - .12 + light, x, y, .4) : Rgba.Clear;
        });
        for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(Stone[2], c.Px[i], .74);
    }));

    /// <summary>Bell rope with a soft grip, swaying. 48 x 236, 32 frames.</summary>
    static PixelCanvas Rope() => PixelCanvas.Strip(Frames(32, 48, 236, (c, _, t) =>
    {
        double Sx(double v) => 24 + Math.Sin(t * Tau) * 7 * v * v + Math.Sin(t * Tau + v * 5) * 1.6 * v; for (int y = 0; y < 230; y++) { double v = y / 230.0; int x = (int)Math.Round(Sx(v)); bool grip = y is > 168 and < 206; c.Rect(x - (grip ? 3 : 1), y, grip ? 6 : 3, 1, grip ? (y / 5 % 2 == 0 ? Plum : Dusk) : (y + 0) % 5 < 2 ? Bronze[3] : Bronze[4]); c.Set(x - (grip ? 3 : 1), y, grip ? Haze[6] : Bronze[5]); } int e = (int)Math.Round(Sx(1)); for (int k = -2; k <= 2; k++) c.Rect(e + k, 226, 1, 6 + Math.Abs(k) % 2 * 3, Bronze[4]);
    }));

    static Rgba Below(int x, int y)
    {   // the floor below shows between the joists
        if (y < 42) return y is 33 or 41 ? Timber[y == 33 ? 4 : 0] : Pick(Timber, .38 - (y - 33) * .012 + (Noise(x / 40.0, y / 1.7, 9) - .5) * .24, x, y, .4); int a = Wrap(x + 20, 96); if (a < 20) return Pick(Timber, a < 2 ? .5 : a > 17 ? .08 : .28 + (Noise(x / 2.0, y / 20.0, 9) - .5) * .2, x, y, .4); return Pick(Stone, .1 + (y - 42) / 190.0 + (Fbm(x / 14.0, y / 7.0, 5, 2) - .5) * .2, x, y, .7);
    }
    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("07070C"); c.Rect(0, Y(-1.9), w, 40, q); for (int k = 0; k * 230 < w; k++) { double x = k * 230 + 60; for (int a = 0; a < 26; a++) { double g = a / 26.0 * Math.PI; c.Limb(new(x + Math.Cos(g) * 40, Y(-2.1) - Math.Sin(g) * 40 + 8), new(x + Math.Cos(g) * 48, Y(-2.1) - Math.Sin(g) * 48 + 8), a % 2 == 0 ? 3 : .1, a % 2 == 0 ? 3 : .1, q); } c.Ellipse(new(x, Y(-2.1) + 8), 41, 41, q); } c.Rim(0, -1, Haze[4]); return c;
    }

    /// <summary>Strip for the game: 128 x 128, 8 frames, the bell sits in the middle of the frame (pivot center) and swings from its headstock. 0 still, 1 to 3 swinging, 4 to 7 glowing softly: ring it.</summary>
    public static PixelCanvas BellStrip()
    {
        double[] deg = { 0, 15, 0, -15 }, clap = { 0, -16, 13, 16 }, glow = { .5, .78, 1, .78 }; return PixelCanvas.Strip(Enumerable.Range(0, 8).Select(i => { var c = new PixelCanvas(128, 128); if (i < 4) Bell(c, 64, 28, 1.12, deg[i], clap[i], 0); else Bell(c, 64, 28, 1.12, 0, 0, glow[i - 4]); c.Outline(Ink); if (i > 3) Halo(c, 64, 67, 52 + 4 * glow[i - 4], Violet, (int)(110 * glow[i - 4]), 6); return c; }).ToArray());
    }
}

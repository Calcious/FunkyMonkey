using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Emo;
namespace EnvironmentForge;

/// <summary>The Silent Nave: a thousand candles for nobody. Warm wax light below, cold glass above, and moonlight through the hole they fell in by.</summary>
public static class EmoNave
{
    const double W = 30, Mid = 15, D = .5, P = .22;
    /// <summary>Candle stands behind the fighters, one for each part of the nave that can go dark.</summary>
    public static readonly double[] Stands = { 3, 9, 15, 21, 27 };
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Stone = Ramp("0D0B14 171423 252036 372F4C 4C4262 685C7C 8C809C B8AEC0 E4DCE0"), Warm = Ramp("120C14 21151E 38222C 54343A 744C48 9A6C56 C4946A E8C48C FBE6B8");

    public static Location Build(string root)
    {
        var L = new Location(root, "owl_nave", "The Silent Nave", W); PixelCanvas deep = Deep(L), wall = Wall(L), near = Near(L);
        L.Layer("deep", D, -100, deep); L.Layer("wall", P, -70, wall); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (deep, D), (wall, P), (near, 0)), 9, .09, 1.35, Stone, Below)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("candles_a.png", Candles(150, 74, 15, 4, .82)); L.Save("candles_b.png", Candles(110, 66, 11, 29, .82)); L.Save("candles_low.png", Quiet(Candles(150, 60, 9, 13, .7, 0, 14))); int n = 0; foreach (var (x, y, a) in new[] { (1.6, 1.62, true), (5.7, 1.62, false), (9.2, 1.62, true), (20.8, 1.62, true), (5.4, 2.5, true), (9.5, 2.5, false), (20.5, 2.5, false), (24.6, 2.5, true), (24.3, 1.62, false), (28.4, 1.62, true), (3.4, 2.5, false), (7.4, 2.5, true), (22.6, 2.5, true), (26.6, 2.5, false) }) { L.Prop("candles_" + n, y < 2 ? "candles_low.png" : a ? "candles_a.png" : "candles_b.png", At(x, P), y, y > 2 ? -62 : -61, 12, 8 + n * .4 % 2.4, parallax: P, flip: n % 2 == 1); n++; }
        L.Save("stand.png", Stand(true)); L.Save("stand_out.png", Stand(false)); for (int i = 0; i < 5; i++) L.Prop("stand_" + i, "stand.png", Stands[i], 0, -14, 12, 8.5 + i * .45, flip: i % 2 == 1);
        L.Save("great_bell.png", GreatBell()); L.Prop("great_bell", "great_bell.png", At(18.1, .12), .1, -35, parallax: .12); L.Save("moonshaft.png", Rust.ShaftSprite(330, 330, 112, 216, .02, 0, C("C4C8EC"), 74, 6)); L.Prop("moonshaft", "moonshaft.png", 15, .1, -15); L.Save("dust.png", Rust.Dust(200, 260, 30, 5, Moon)); L.Prop("dust", "dust.png", 15, .8, -13, 24, 4);
        L.Save("chandelier_chain.png", Chains()); L.Prop("chandelier_chain", "chandelier_chain.png", 15, 4.3, -13); L.Save("chandelier_lights.png", ChandelierLights()); L.Prop("chandelier_lights", "chandelier_lights.png", 15, 4.25, -12, 12, 9);
        L.Save("warm_motes.png", Embers(224, 150, 12, 24, 8, Wax[3..])); L.Prop("motes_l", "warm_motes.png", 5, 2, -16, 24, 5); L.Prop("motes_r", "warm_motes.png", 25, 2, -16, 24, 4.4, flip: true); L.Save("feather.png", Rust.Feather(120, 320, 7)); L.Prop("feather", "feather.png", 13.4, .2, -12, 32, 4);
        Walls(L, W, 2, 5, Wax[4], .5); var (a1, b1, c1) = Deck(0, C("E8D8C0")); L.Slices("ledge", a1, b1, c1); (a1, b1, c1) = Deck(2, C("E8D8C0")); L.Slices("ring", a1, b1, c1); L.Platform("floor", 0, 0, W, null); L.Platform("ledge_left", 2, 2.6, 5, "ledge"); L.Platform("chandelier", 12, 4.4, 6, "ring"); L.Platform("ledge_right", 23, 2.6, 5, "ledge");
        L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); foreach (double x in Stands) L.Light(x, 2.4, "#F0B85A", 4.4, .5); L.Light(15, 5, "#F0B85A", 5, .5); L.Light(15, 9, "#C4C8EC", 6, .5); L.Light(5.5, 6, "#8E7AD8", 5, .35); L.Light(24.5, 6, "#8E7AD8", 5, .35); L.WriteJson(); return L;
    }

    /// <summary>The nave runs away from us, arch behind arch, to a round window with the moon in it.</summary>
    static PixelCanvas Deep(Location L)
    {
        var c = L.NewLayer(D); double cx = Px(Mid, D), eye = Y(2.7); const double Hw = 210, Spring = 104, Foot = 100; double end = .27;
        c.Shade(0, 0, c.Width - 1, 415, (x, y) => { double dx = x + .5 - cx, dy = y + .5 - eye; return Blocks(x, y, .34 - Math.Abs(dx) / 1500, 5, Stone, 20, 9); });
        // end wall: rose window above, three lancets below
        double ry = eye - 78; c.Shade((int)cx - 62, (int)eye - 150, (int)cx + 62, (int)eye + 30, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - ry, r = Math.Sqrt(dx * dx + dy * dy); if (r < 46) { if (r > 42.5) return Stone[5]; if (r > 41) return Ink; if (r < 20) return Stained(x, y, cx, ry, 17, 0, 3, 1.02); if (r < 22) return Stone[4]; double a = Frac(Math.Atan2(dy, dx) / Tau * 12 + .5), arc = Math.Abs(a - .5) / 12 * Tau * r; if (r > 34 ? Math.Sqrt(Math.Pow((r - 34) * 1, 2) + Math.Pow((.5 - Math.Abs(a - .5)) / 12 * Tau * r, 2)) < 1.4 : (.5 - Math.Abs(a - .5)) / 12 * Tau * r < 1.2) return Stone[4]; return Stained(x, y, -999, -999, 9, 0, 14 + (int)(Frac(Math.Atan2(dy, dx) / Tau + 1 + 1 / 24.0) * 12), .95); }
            foreach (int k in new[] { -1, 0, 1 }) { double l = Arch(dx - k * 23, y - (eye - 18), 8.5); if (y < eye + 16 && l < 2) return l > 0 ? Stone[5] : Stained(x, y, cx + k * 23, eye - 6, 8, k == 0 ? 1 : 2, 8 + k, .92); } return Rgba.Clear;
        }); Glow(c, cx, ry, 170, 150, C("8E8AE0"), .5);
        for (int i = 6; i >= 0; i--)
        {   // from the end towards us
            double z = 1 + i * .47, s = 1 / z, far = 1 / (z + .47); double haze = i / 6.0; c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
            {
                double dx = x + .5 - cx, dy = y + .5 - eye; if (dy > Foot * s) return Rgba.Clear; double a = Arch(dx, dy + Spring * s, Hw * s, .25); double th = 24 * s + 2; if (a < 0) return Rgba.Clear; bool pier = dy > -Spring * s; double tone = .3 + haze * .2;
                if (a < th) { double r = Math.Sin(Frac(a / th * 2.99 / 1) * Math.PI); double lit = Math.Clamp((dy + 26 * s) / (90 * s), 0, 1); var q = Pick(Stone, tone + r * .15 + (a < 1.5 ? .16 : 0) - (dy < -Spring * s - 60 * s ? .05 : 0), x, y, .5); return Rgba.Lerp(q, Pick(Warm, tone + .2 + r * .14, x, y, .5), Rust.Step(lit * .75, x, y, 6)); } if (a < th + 3 * s) return Stone[1];
                return Blocks(x, y, tone - .06, 30 + i, Stone, (int)(34 * s) + 4, (int)(16 * s) + 3);
            });
            // candles in rows along both sides
            for (int g = -1; g <= 1; g += 2) for (int k = 0; k < 9; k++) { double u = (k + .5) / 9, sz = s + (far - s) * u, x = cx + g * (Hw - 26) * sz, y = eye + Foot * sz; int hh = Math.Max(2, (int)((9 + 15 * Hash(k, i, 6)) * sz)); c.Rect((int)x, (int)(y - hh), Math.Max(1, (int)(4 * sz)), hh, Rgba.Lerp(Wax[5], Stone[4], .45)); c.Rect((int)x, (int)(y - hh - 4 * sz - 1), Math.Max(1, (int)(3 * sz)), Math.Max(1, (int)(5 * sz)), Wax[5]); if (k % 3 == 1) Glow(c, x, y - hh, 44 * sz + 8, 34 * sz + 8, Wax[4], .34); }
        }
        // floor with a carpet of light
        c.Shade(0, (int)eye, c.Width - 1, 415, (x, y) => { double dy = y + .5 - eye, dx = x + .5 - cx; if (dy < Foot * end || Math.Abs(dx) > (Hw - 8) * dy / Foot) return Rgba.Clear; double z = Foot / dy, u = dx * z; bool joint = Frac(z * 5) < .07 || Wrap((int)(u + 4000), 52) < 2; double red = Math.Abs(u) < 44 ? 1 : 0; double t = .42 + (joint ? -.1 : 0) + Math.Exp(-u * u / 2600) * .16 * Math.Min(1, z / 2) + (Fbm(u / 20, z * 6, 5, 2) - .5) * .12; return red > 0 ? Pick(Ramp("1A1230 2B2240 3E2F5C 5A447C 8068A4 A898C8"), t + (Math.Abs(u) > 38 ? .16 : -.02), x, y, .5) : Pick(Stone, t, x, y, .5); });
        // the hole: the bell came down here
        c.Shade((int)cx - 130, 0, (int)cx + 130, 92, (x, y) => { double h = 88 - Math.Abs(x - cx) - Math.Max(0, y - 30) * .9 - Noise(x / 9.0, y / 8.0, 6) * 32; if (h <= 0) return h > -8 ? Pick(Stone, .62 + h * .03, x, y) : Rgba.Clear; if (h < 5) return Stone[0]; return Pick(Ramp("1A1C38 2A2E54 3E4470 5E6494 8E94BC C4C8E4"), .4 + (Fbm(x / 30.0, y / 12.0, 8, 3) - .5) * .8 + y / 200.0, x, y, .8); }); foreach (var (dx, y0, len) in new[] { (-70.0, 20.0, 44.0), (-40, 48, 30), (44, 40, 38), (74, 16, 40) }) c.Limb(new(cx + dx, y0), new(cx + dx * .86, y0 + len), 3, 1.4, (t, s) => Timber[s < 0 ? 4 : 2]);
        Glow(c, cx, 30, 210, 130, C("C4C8EC"), .4); Veil(c, 3.0, .4, .62, C("54465E")); return c;
    }

    /// <summary>Side walls of the crossing: one great opening in the middle, tall colored windows left and right, ribs that meet above.</summary>
    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width; double cx = Px(Mid, P); int spring = Y(5.0); const double Hw = 176; c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double dx = x + .5 - cx, a = Arch(dx, y + .5 - spring, Hw, .12); if (a < 0) return Rgba.Clear; if (a < 26) { double k = a / 26, r = Math.Sin(Frac(k * 2.98) * Math.PI); return Pick(Stone, .36 + r * .24 + (a < 1.6 ? .16 : 0) + (dx < 0 ? .03 : -.03), x, y, .4); } if (a < 29) return Stone[1]; double t = .36 - Math.Max(0, (Y(8.4) - y) / 420.0); return Blocks(x, y, t, 17, Stone, 40, 18);
        });
        foreach (int g in new[] { -1, 1 })
        {
            Window(c, Px(Mid + g * 9.4, P), Y(6.9), Y(3.1), 46, g < 0 ? 2 : 3, 21 + g, 1.0, .44, Stone); Window(c, Px(Mid + g * 14.2, P), Y(6.9), Y(3.1), 34, g < 0 ? 1 : 0, 25 + g, .9, .42, Stone); foreach (double u in new[] { 9.4, 14.2 }) Glow(c, Px(Mid + g * u, P), Y(5.6), 110, 150, C("8E7AD8"), .32);
            foreach (double u in new[] { 6.65, 12.05 }) { double x = Px(Mid + g * u, P); Pier(c, x, Y(7.6), Y(.2), 15, .4, -g, Stone, 18, 3); foreach (int k in new[] { -1, 1 }) { for (int i = 0; i < 120; i++) { double t = i / 120.0; double px = x + k * (10 + 92 * t * t), py = Y(7.6) - 100 * Math.Sin(t * 1.5); c.Rect((int)px - 3, (int)py, 7, 3, Pick(Stone, .5 - t * .24, (int)px, (int)py, .4)); c.Rect((int)px - 3, (int)py, 2, 3, Pick(Stone, .7 - t * .3, (int)px, (int)py, .4)); } } }
        }
        // steps for the candles, warm from their own light
        foreach (var (y, h) in new[] { (2.5, 30), (1.62, 60) }) c.Shade(0, Y(y), w - 1, Y(y) + h, (x, b) => { double d = Math.Abs(x + .5 - cx); if (d < Hw + 14) return Rgba.Clear; int j = b - Y(y); return j < 4 ? Pick(Warm, j == 0 ? .8 : .6, x, b, .3) : Blocks(x, b, .44, 60, Warm, 44, 15); });
        foreach (int g in new[] { -1, 1 }) for (int k = 0; k < 5; k++) Glow(c, Px(Mid + g * (6.4 + k * 2.2), P), Y(2.5), 100, 90, Wax[4], .36);
        Veil(c, 2.8, 1.65, .36, C("54486A")); return c;
    }

    /// <summary>Pews shoved aside, rubble under the hole, loose pages.</summary>
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); void Pew(double x, double y, double deg, int len, int s) { Pt o = new(X(x), Y(y)); Pt P2(double a, double b) => o + new Pt(a, b).Rotate(deg); void Board(double x0, double y0, double x1, double y1, double t) => c.Poly(new[] { P2(x0, y0), P2(x1, y0), P2(x1, y1), P2(x0, y1) }, (a, b) => Pick(Timber, t + (Noise(a / 14.0, b / 2.0, s) - .5) * .24, a, b, .4)); Board(0, -44, len, -20, .46); Board(0, -46, len, -43, .7); Board(0, -18, len, -12, .62); Board(2, -12, len - 2, -2, .3); foreach (double e in new[] { 0.0, len - 9 }) { Board(e, -50, e + 9, 0, .5); Board(e, -52, e + 9, -49, .76); Pt q = P2(e + 4, -34); c.Ellipse(q, 3, 3, Timber[2]); } }
        Pew(.4, .1, 0, 74, 3); Pew(1.0, 1.42, 9, 70, 4); Pew(26.7, .1, 0, 76, 5); Pew(27.4, 1.5, -12, 66, 6); Pew(9.9, .1, 0, 62, 7); Pew(6.9, .1, 0, 50, 8);
        for (int k = 0; k < 34; k++) { double u = (Hash(k, 1, 6) + Hash(k, 2, 6) - 1) * 3.4, r = 3 + 9 * Hash(k, 3, 6) * (1 - Math.Abs(u) / 4); double x = X(15.4 + u), y = fy - r * .4 - Math.Max(0, 1.4 - Math.Abs(u)) * 8 * Hash(k, 4, 6); PassageTunnels.Chunk(c, x, y, r, Stone[2..6], k + 3); } for (int k = 0; k < 9; k++) { double x = X(13.2 + Hash(k, 1, 8) * 4.6); c.Limb(new(x, fy - 2), new(x + (Hash(k, 2, 8) - .5) * 50, fy - 6 - Hash(k, 3, 8) * 22), 1.8, .9, Timber[4]); }
        for (int k = 0; k < 16; k++) { int x = (int)(Hash(k, 1, 12) * w); c.Poly(new Pt[] { new(x, fy - 3), new(x + 9, fy - 5), new(x + 14, fy - 1), new(x + 4, fy) }, Paper[2]); }
        Veil(c, 2.4, .6, .66, C("544660")); return c;
    }

    /// <summary>The bell that broke the vault: cracked, tilted, half sunk into the floor.</summary>
    static PixelCanvas GreatBell()
    {
        var c = new PixelCanvas(190, 146); Bell(c, 128, 8, 1.95, 27, 0, 0, true); for (int k = 0; k < 26; k++) { double x = 20 + k * 6.2, r = 4 + 9 * Hash(k, 3, 4); PassageTunnels.Chunk(c, x, 143 - r * .5 - Hash(k, 4, 4) * 5, r, Stone[2..6], k + 11); } c.Outline(Stone[1]); Neon.Calm(c, 4.6, .2, .5, C("5A4A60"), 146 / 32.0); for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], C("544864"), .46); return c;
    }

    /// <summary>The lower rows stand behind the fighters and must not compete with them.</summary>
    static PixelCanvas Quiet(PixelCanvas c) { for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], C("6A5670").WithAlpha(c.Px[i].A), .5); return c; }

    /// <summary>Iron stand with seven candles. 80 x 92, 12 frames burning; the second picture is the same stand gone out, with one thread of smoke.</summary>
    static PixelCanvas Stand(bool lit) => PixelCanvas.Strip(Frames(12, 80, 92, (c, _, t) =>
    {
        c.Rect(39, 34, 3, 52, Iron[4]); c.Rect(39, 34, 1, 52, Iron[6]); c.Ellipse(new(40.5, 58), 4, 4, Iron[4]); c.Ellipse(new(40.5, 70), 3, 3, Iron[4]); foreach (int g in new[] { -1, 1 }) { c.Limb(new(40.5, 80), new(40.5 + g * 14, 90), 1.8, 1.4, Iron[4]); } c.Limb(new(40.5, 80), new(40.5, 90), 1.6, 1.4, Iron[3]);
        for (int k = -3; k <= 3; k++) { double x = 40.5 + k * 10; int cup = 30 + Math.Abs(k) * 3; if (k != 0) for (int i = 0; i <= 20; i++) { double a = i / 20.0; c.Rect((int)(40.5 + k * 10 * a), (int)(48 + Math.Abs(k) * 2 - (48 + Math.Abs(k) * 2 - cup) * a * a), 2, 2, Iron[4]); } c.Rect((int)x - 4, cup, 9, 2, Iron[6]); c.Rect((int)x - 3, cup + 2, 7, 2, Iron[3]); int ch = 7 + (int)(Hash(k + 5, 1, 4) * 9); Candle(c, (int)x - 2, cup, 4, ch, k + 9, lit ? .95 : .62); if (lit) Flame(c, x, cup - ch - 2, .82, t, Hash(k + 5, 2, 4)); }
        if (lit) for (int k = -3; k <= 3; k += 3) Halo(c, 40.5 + k * 10, 18 + Math.Abs(k) * 3, 27 + 1.6 * Math.Sin((t + k * .21) * Tau), Wax[4], 66, 5); else for (int j = 0; j < 20; j++) { double a = Frac(t + j / 20.0); c.Set((int)(40 + Math.Sin(a * 6 + 1) * 4 * a), (int)(20 - a * 20), Mist.WithAlpha((byte)(150 * (1 - a)))); }
    }));

    /// <summary>Chains of the wheel, up to the dark. 224 x 200, foot on the wheel.</summary>
    static PixelCanvas Chains()
    {
        var c = new PixelCanvas(224, 200); foreach (int g in new[] { -1, 1 }) for (int i = 0; i < 128; i++) { double t = i / 128.0; int x = (int)(112 + g * 92 * (1 - t)), y = (int)(198 - 118 * t); bool link = i % 9 < 5; c.Rect(x - (link ? 1 : 0), y, link ? 4 : 2, 1, Iron[link ? 5 : 3]); } Chain(c, 112, 0, 78, Iron[2..6]); c.Ellipse(new(112, 80), 7, 7, (u, v) => u * u + v * v > .36 ? Iron[5] : Rgba.Clear); return c;
    }
    /// <summary>Candles along the back of the wheel. 200 x 48, 12 frames.</summary>
    static PixelCanvas ChandelierLights() => PixelCanvas.Strip(Frames(12, 200, 48, (c, _, t) =>
    {
        for (int k = 0; k < 9; k++) { int x = 12 + k * 22, h = 9 + (int)(Hash(k, 1, 7) * 8); Candle(c, x - 2, 46, 5, h, k + 40, .92); Flame(c, x + .5, 44 - h, .95, t, Hash(k, 2, 7)); } for (int k = 0; k < 9; k += 2) Halo(c, 12 + k * 22, 28, 24 + 2 * Math.Sin((t + k * .3) * Tau), Wax[4], 70, 4);
    }));

    static Rgba Below(int x, int y)
    {   // the crypt: small lights behind low arches
        if (y < 40) return Pick(Stone, y == 33 ? .7 : .34 - (y - 33) * .02, x, y, .3); double dx = Wrap(x + 10, 84) - 42, a = Arch(dx, y - 70, 31, .3); if (a < -3) { double g = Math.Max(0, 1 - Math.Sqrt(dx * dx + Math.Pow(y - 76, 2)) / 26); return Pick(Warm, .12 + g * .6, x, y, .7); } if (a < 1) return Stone[4]; return Blocks(x, y, .24, 9, Stone, 26, 11);
    }
    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("08070C"); c.Rect(0, Y(-1.92), w, 40, q); for (int k = 0; k * 38 < w; k++) { int x = k * 38 + (int)(Hash(k, 1, 5) * 24), h = 4 + (int)(Hash(k, 2, 5) * 14); c.Rect(x, Y(-1.92) - h, 6, h, q); c.Ellipse(new(x + 3, Y(-1.92) - h - 4), 1.6, 3.6, Wax[4]); } c.Rim(0, -1, Wax[2], (x, y) => c.Get(x, y) == q); return c;
    }
}

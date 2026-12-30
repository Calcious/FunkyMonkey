using ForgeCore;
using FunkyMonkey;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Pop;
using static EnvironmentForge.PassageTunnels;
namespace EnvironmentForge;

/// <summary>
/// What the flamingo's parade is built of: tiles of light that go dark, roads of glass, confetti cannons, star drums, star lifts, walls of screens,
/// the giant mirror ball, three layers of screens and people behind it all, and the torn walls at both ends. ParadeBuilder puts it together.
/// </summary>
static class PopParade
{
    static int Y(double w) => Location.Y(w);
    const int Lift = 8, Bay = 240, BallSize = 160;

    public static void Make(string root, string prev, Func<int, double> rl, Func<int, double> rr)
    {
        var s = new Dictionary<string, PixelCanvas>
        {
            ["screens"] = Screens(), ["crowd"] = Crowds(), ["pillars"] = Pillars(),
            ["tile"] = PixelCanvas.Strip(Enumerable.Range(0, 27).Select(Tile).ToArray()), ["glass"] = PixelCanvas.Strip(Enumerable.Range(0, 9).Select(Glass).ToArray()),
            ["cannon"] = PixelCanvas.Strip(new[] { Cannon(false), Cannon(true) }), ["drum"] = PixelCanvas.Strip(new[] { Drum(false), Drum(true) }), ["lift"] = PixelCanvas.Strip(new[] { Star(false), Star(true) }),
            ["screen"] = Wall(), ["ball"] = PixelCanvas.Strip(Enumerable.Range(0, 24).Select(k => Mirror(k * 15)).ToArray()), ["rubble"] = Shards(), ["glitter"] = Glitter(), ["confetti"] = Paper(), ["mask_open"] = Open()
        };
        (s["rim_left"], s["mask_left"]) = Rim(false, rl, 7); (s["rim_right"], s["mask_right"]) = Rim(true, rr, 11);
        foreach (var (name, c) in s)
        {
            if (c.Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36)) throw new Exception($"pop_float {name}: telegraph red");
            Passages.Save(root, "pop_float", name + ".png", c);
        }
        Review(root, prev, s);
    }

    // ---------- behind it ----------
    static PixelCanvas Ring(Action<PixelCanvas, int> draw) { var c = new PixelCanvas(W, 416); foreach (int o in new[] { -W, 0, W }) draw(c, o); return c; }
    static PixelCanvas Crop384(PixelCanvas big) => Cut(big, 0, Crop, W, H);

    /// <summary>The far wall: screens with her on them, and below the way a shaft of light going down.</summary>
    static PixelCanvas Screens()
    {
        var c = new PixelCanvas(W, 416); int fy = Y(0);
        c.Shade(0, 0, W - 1, 415, (x, y) => { double down = Soft(Y(1.8), 416, y); return Pick(Navy, .2 - down * .16 + (Wrap(x, 24) < 1 ? .07 : 0) + (Wrap(y, 24) < 1 ? .05 : 0), x, y, .4); });
        for (int b = 0; b < 6; b++) { int x0 = b * Bay; PassageTunnelsPop.Screen(c, x0 + 26, Y(8.6), 132, 146, b % 5, b); PassageTunnelsPop.Screen(c, x0 + 170, Y(8.6), 56, 70, b % 2 == 0 ? 5 : 6, b + 3); PassageTunnelsPop.Screen(c, x0 + 170, Y(8.6) + 76, 56, 70, (b + 2) % 5, b + 5); }
        // far away: a little darker and bluer than what is played on
        for (int y = 0; y < 416; y++) for (int x = 0; x < W; x++) c.Px[y * W + x] = Rgba.Lerp(c.Px[y * W + x], Lane, y < fy - 110 ? .3 : .42);
        for (int k = 0; k < 24; k++) { int x = k * 60 + 30; c.Shade(x - 9, Y(1.6), x + 8, 415, (a, y) => Rgba.Lerp(c.Get(a, y), k % 3 == 0 ? Purple : Blue, .16 * Soft(Y(1.6), Y(-.5), y) * (1 - Math.Abs(a - x) / 10.0))); }
        return Crop384(c);
    }

    /// <summary>People on a balcony along the way. Under it nothing but the depth.</summary>
    static PixelCanvas Crowds()
    {
        var c = new PixelCanvas(W, 416); int rail = Y(1.4); var row = PassageTunnelsPop.People(W); c.Blit(row, 0, rail - 74);
        c.Shade(0, rail, W - 1, rail + 33, (x, y) => { int j = y - rail; return j < 5 ? Chrome(j / 2.5 - 1, x, y, .55) : j == 5 || j > 31 ? Ink : Wrap(x, 48) < 2 ? Ink : Pick(Violet, .26 - j * .004 + (Pop.Star(Wrap(x, 48) - 25, j - 18) < 8 ? .14 : 0), x, y, .3); });
        for (int y = 0; y < 416; y++) for (int x = 0; x < W; x++) { var q = c.Get(x, y); if (q.A > 0) c.Px[y * W + x] = Rgba.Lerp(q, LaneLow, .35).WithAlpha(q.A); }
        return Crop384(c);
    }

    /// <summary>Lamp posts with stars that carry the roof.</summary>
    static PixelCanvas Pillars() => Crop384(Ring((c, o) =>
    {
        c.Shade(Math.Max(0, o), 0, Math.Min(W - 1, o + W - 1), Y(9.7), (x, y) => y > Y(9.7) - 5 ? Chrome((y - Y(9.7) + 2.5) / 2.5, x, y, .6) : Pick(Navy, .12 + (Wrap(x + y, 40) < 5 ? .08 : 0), x, y, .3));
        for (int b = 0; b < 4; b++)
        {
            double x = o + b * 360 + 60; c.Shade((int)x - 11, 0, (int)x + 11, 415, (a, y) => { double u = (a + .5 - x) / 11; double deep = Soft(Y(.5), 416, y); return Rgba.Lerp(Math.Abs(u) > .92 ? Ink : Math.Abs(u) < .34 ? Pick(Violet, .34, a, y, .3) : Chrome(u, a, y, .5), Ink, .25 + deep * .55); });
            for (int k = 0; k < 13; k++) Bulb(c, x, 40 + k * 21, (k + b) % 3 == 0 ? .7 : .25, b % 2 == 0 ? Gold : Rose, 2); Gem(c, x, Y(8.9), 24, 0, b % 2 == 0 ? Gilt : Warm, .46);
        }
        for (int k = 0; k < 24; k++) Can(c, o + k * 60 + 34, Y(9.7) + 6, k % 2 == 0 ? 16 : -16, .7, k % 3 == 0 ? Gold : k % 3 == 1 ? Rose : Blue, .6);
    }));

    // ---------- the way ----------
    static readonly Rgba[][] Colors = { Violet, Sea, Warm };
    static bool Rounded(int cap, int x, int y, int r) { int a = cap == 1 ? x : cap == 2 ? 63 - x : 99; if (a >= r || y >= r) return false; double dx = r - a - .5, dy = r - y - .5; return dx * dx + dy * dy > r * r; }

    /// <summary>One panel of the dance floor: color (0 to 2) x state (at rest, he stands on it, switched off) x end (middle, left, right).</summary>
    static PixelCanvas Tile(int n)
    {
        int cap = n % 3, state = n / 3 % 3, color = n / 9; var m = Colors[color]; var c = new PixelCanvas(64, 80); double on = state == 0 ? .34 : state == 1 ? .66 : .1;
        c.Shade(0, Lift, 63, 79, (x, y) =>
        {
            int j = y - Lift; if (Rounded(cap, x, j, 7)) return Rgba.Clear; bool off = state == 2;
            if (j == 0) return off ? Navy[5] : Lip; if (j == 1) return off ? Navy[4] : LipLow; if (j == 2) return Ink;
            int edge = Math.Min(x, 63 - x);
            if (j < 26)
            {   // glass with a lamp under it, brightest in the middle
                if (edge < 2) return Ink; if (edge == 2 || j == 3) return Pick(m, on + .2, x, y, .3); if (j > 23) return Ink;
                double u = (x - 31.5) / 30, v = (j - 13) / 13.0, glow = 1 - Math.Min(1, u * u + v * v * .6); if (off && Math.Abs(Fbm(x / 13.0, j / 9.0, n, 2) - .5) < .03) return Navy[4];
                return Pick(m, on - .1 + glow * (off ? .04 : .24) + (Wrap(x + j * 2, 64) is > 10 and < 18 ? .08 : 0), x, y, .5);
            }
            if (j < 32) return Chrome((j - 29) / 3.0, x, y, off ? .35 : .7); if (j == 32) return Ink;
            // a skirt of petals, as on a parade float
            double a = Wrap(x, 32) - 15.5, hem = 36 + 20 * Math.Sqrt(Math.Max(0, 1 - a * a / 272.0)); if (j > hem) return Rgba.Clear; if (j > hem - 1.5) return off ? Navy[5] : color == 2 ? Gold : Blush;
            return Pick(off ? Navy : (x < 32) == (color != 1) ? Violet : Warm, .44 - (j - 32) * .008 - Math.Abs(a) * .006, x, y, .3);
        });
        return c;
    }

    /// <summary>A road of glass high up: thin, clear, held by light. State x end.</summary>
    static PixelCanvas Glass(int n)
    {
        int cap = n % 3, state = n / 3; var c = new PixelCanvas(64, 40); double on = state == 0 ? .5 : state == 1 ? .8 : .16;
        c.Shade(0, Lift, 63, Lift + 15, (x, y) =>
        {
            int j = y - Lift; if (Rounded(cap, x, j, 7) || Rounded(cap, x, 15 - j, 7)) return Rgba.Clear; bool off = state == 2; int edge = cap == 1 ? x : cap == 2 ? 63 - x : 99;
            if (j == 0) return off ? Navy[5] : Lip; if (j == 1) return off ? Navy[4] : LipLow; if (j is 2 or 15 || edge == 0) return Ink; if (j == 14) return Pick(Sea, on + .1, x, y, .3); if (Wrap(x, 32) == 0) return Navy[2];
            return Pick(Sea, on - .12 - j * .014 + (Wrap(x + j * 2, 32) is > 6 and < 12 ? .16 : 0), x, y, .5);
        });
        if (state != 2) for (int k = 0; k < 2; k++) for (int j = 0; j < 14; j++) c.Rect(15 + k * 32 - j / 5, Lift + 16 + j, 3 + j / 5 * 2, 1, Aqua.WithAlpha((byte)((state == 1 ? 120 : 70) * (1 - j / 14.0))));
        return c;
    }

    // ---------- what moves him ----------
    /// <summary>A short fat cannon behind the last tile, its star mouth up and forward. The plate on the floor shows where it fires.</summary>
    static PixelCanvas Cannon(bool fires)
    {
        const int w = 96, h = 64; var c = new PixelCanvas(w, h); Pt a = new(37, 46), b = new(62, 20); Pt d = (b - a) * (1 / (b - a).Length), n = new(-d.Y, d.X);
        if (fires) { Halo(c, 68, 14, 26, Gold, 120, 4); Gem(c, 70, 12, 17, 12, Gilt, .8); }
        Pt P(double along, double across) => a + d * along + n * across;
        c.Poly(new[] { P(-9, -12), P(-9, 12), P(32, 15), P(32, -15) }, Ink); c.Poly(new[] { P(-7, -10), P(-7, 10), P(30, 13), P(30, -13) }, (x, y) => { double v = ((x + .5 - a.X) * n.X + (y + .5 - a.Y) * n.Y) / 13, u = (x + .5 - a.X) * d.X + (y + .5 - a.Y) * d.Y; return u is > 4 and < 8 or > 22 and < 25 ? Pick(Gilt, .62 - v * .3, x, y, .3) : Pick(Warm, .5 - v * .34, x, y, .3); });
        c.Ellipse(P(31, 0), 5, 15, Ink, 44); c.Ellipse(P(31, 0), 3.4, 13, (u, v) => fires ? C("FFFBE8") : Pick(Gilt, .55 - v * .3, (int)(v * 9) + 20, 8, .3), 44); c.Ellipse(P(31.5, 0), 1.8, 9.5, fires ? Gold : Navy[1], 44);
        c.Ellipse(new(36, 49), 12, 12, Ink); Gem(c, 36, 49, 11, fires ? 18 : 0, Gilt, .6);
        // the plate: chrome, with arrows of light pointing up
        c.Shade(15, h - 9, 80, h - 1, (x, y) => { int j = y - h + 9, e = Math.Min(x - 15, 80 - x); if (e < 6 - j) return Rgba.Clear; if (j == 0) return Lip; if (j == 1 || j == 8 || e < 7 - j) return j == 1 ? LipLow : Ink; return Wrap(x + Math.Abs(j - 4), 12) < 4 ? fires ? C("FFFBE8") : Gold : Pick(Navy, .3, x, y, .3); });
        return c;
    }

    /// <summary>A drum with a star on its skin; the arrows on its side say up.</summary>
    static PixelCanvas Drum(bool hit)
    {
        const int w = 64, h = 40; var c = new PixelCanvas(w, h); int top = hit ? h - 12 : h - 17;
        c.Shade(7, top, 56, h - 1, (x, y) => { double u = (x + .5 - 32) / 25; int j = y - top; if (x is 7 or 56 || y == h - 1) return Ink; int v = (int)(j + Math.Abs(Wrap(x, 17) - 8) * .9); return y > h - 4 ? Chrome(u, x, y, .8) : v is 7 or 8 ? hit ? C("FFFFFF") : Aqua : Pick(Warm, .5 - Math.Abs(u) * .3, x, y, .3); });
        c.Ellipse(new(32, top), 25, 6, Ink); c.Ellipse(new(32, top), 24, 5, (u, v) => Pick(Steel, .82 - v * .1 - Math.Abs(u) * .12, (int)(u * 24) + 32, (int)(v * 5) + 9, .3)); c.Ellipse(new(32, top), 12, 2.6, hit ? C("FFFBE8") : Gold);
        if (hit) for (int k = 0; k < 5; k++) Glint(c, 8 + k * 12, 14 - (k % 2) * 6, 3, C("FFFFFF"), Aqua);
        return c;
    }

    /// <summary>A flat deck of three units on a star. It lights up when it takes him along.</summary>
    static PixelCanvas Star(bool on)
    {
        var c = new PixelCanvas(128, 64); Halo(c, 64, 36, on ? 26 : 18, on ? Gold : Rose, on ? 130 : 70, 4); Gem(c, 64, 38, 24, 0, on ? Gilt : Warm, on ? .74 : .52);
        c.Shade(16, Lift, 111, Lift + 14, (x, y) => { int j = y - Lift, e = Math.Min(x - 16, 111 - x); if (e < 5 && (5 - e) * (5 - e) + (j < 7 ? 5 - j : j - 9) * (j < 7 ? 5 - j : j - 9) > 30 && (j < 5 || j > 9)) return Rgba.Clear; if (j == 0) return Lip; if (j == 1) return LipLow; if (j is 2 or 14 || e == 0) return Ink; return Chrome((j - 8) / 6.0, x, y, .9); });
        for (int k = 0; k < 8; k++) Bulb(c, 25 + k * 11.2, Lift + 9, on ? 1 : k % 2 == 0 ? .7 : .3, Gold, 2);
        for (int g = -1; g <= 1; g += 2) for (int j = 0; j < 3; j++) { int y = Lift + 20 + j * 7 - (on ? 0 : 2), x = 64 + g * 38; for (int i = 0; i < 6; i++) { var q = (on ? Gold : Aqua).WithAlpha((byte)(210 - j * 60)); c.Rect(x - i, y + i, 2, 2, q); c.Rect(x + i, y + i, 2, 2, q); } }
        return c;
    }

    /// <summary>Two screens on a cart across the way. The top is a line one can stand on.</summary>
    static PixelCanvas Wall()
    {
        var c = new PixelCanvas(64, 88 + Lift); int foot = c.Height; c.Shade(8, Lift, 55, foot - 1, (x, y) => { int j = y - Lift; return j == 0 ? Lip : j == 1 ? LipLow : j == 2 || x is 8 or 55 ? Ink : x == 9 ? Steel[6] : Pick(Steel, .32, x, y, .3); });
        PassageTunnelsPop.Screen(c, 11, Lift + 5, 42, 42, 2, 4); PassageTunnelsPop.Screen(c, 11, Lift + 48, 42, 26, 5, 3);
        c.Rect(8, foot - 13, 48, 1, Ink); foreach (int x in new[] { 18, 45 }) { c.Ellipse(new(x, foot - 6), 6, 6, Ink); c.Ellipse(new(x, foot - 6), 4.4, 4.4, Steel[5]); c.Ellipse(new(x, foot - 6), 1.6, 1.6, Ink); }
        for (int k = 0; k < 4; k++) Bulb(c, 15 + k * 11.4, foot - 11, .8, Rose, 1); return c;
    }

    // ---------- the ball ----------
    /// <summary>It rolls: the mirrors turn with it, the light on it stays where it is.</summary>
    static PixelCanvas Mirror(double deg)
    {
        const double R = 76.8; var c = new PixelCanvas(BallSize, BallSize); double q = -deg * Math.PI / 180, cs = Math.Cos(q), sn = Math.Sin(q); const int rows = 17;
        c.Ellipse(new(80, 80), R, R, (u, v) =>
        {
            double d = Math.Sqrt(u * u + v * v); if (d > .975) return Ink; int px = (int)(80 + u * R), py = (int)(80 + v * R); double a = u * cs - v * sn, b = u * sn + v * cs;
            double la = Math.Asin(Math.Clamp(b, -1, 1)), cl = Math.Cos(la), lo = Math.Asin(Math.Clamp(a / Math.Max(.02, cl), -1, 1)), fr = (la / Math.PI + .5) * rows; int row = (int)fr, n = Math.Max(4, (int)(rows * 2 * Math.Cos((row + .5) / rows * Math.PI - Math.PI / 2)));
            double fc = (lo / Tau + 1) * n; int col = (int)Math.Floor(fc); double ex = Math.Min(fc - col, 1 - fc + col) * Tau * R * cl / n * Math.Max(.1, Math.Cos(lo)), ey = Math.Min(fr - row, 1 - fr + row) * Math.PI * R / rows * Math.Max(.1, cl); if (Math.Min(ex, ey) < .8) return Navy[2];
            double h = Hash(col + 3, row, 5), l = .52 + (-u * .3 - v * .5) * .62 + (h - .5) * .36 - d * d * .14; if (h > .94) return Rgba.Lerp(Navy[3], C("FFFFFF"), Math.Clamp(l + .35, 0, 1)); if (h < .08) return Rgba.Lerp(Navy[2], Rose, Math.Clamp(l + .2, 0, 1)); if (h < .16) return Rgba.Lerp(Navy[2], Aqua, Math.Clamp(l + .2, 0, 1)); return Pick(Steel, l, px, py, .2);
        });
        Glint(c, 52, 40, 9, C("FFFFFF"), Ice); Glint(c, 98, 30, 5, C("FFFFFF"), Ice); return c;
    }

    static PixelCanvas Shards() => PixelCanvas.Strip(Enumerable.Range(0, 4).Select(k => { var c = new PixelCanvas(32, 32); if (k == 3) Gem(c, 16, 17, 11, 14, Gilt, .6); else Chunk(c, 16, 16, 7 + k * 1.6, k == 1 ? Sea[2..7] : Steel[2..7], 70 + k); return c; }).ToArray());
    static PixelCanvas Glitter() => PixelCanvas.Strip(Enumerable.Range(0, 6).Select(k =>
    {
        var c = new PixelCanvas(64, 64); double grow = .5 + .5 * Math.Sqrt(k / 5.0); var m = Ramp("5A4CA0 8478CC B4AEF0 E8E4FF");
        foreach (var (x, y, r) in new[] { (32, 36, 14.0), (20, 39, 9), (45, 38, 10), (27, 25, 8), (40, 24, 7) }) c.Ellipse(new(32 + (x - 32) * grow, 34 + (y - 34) * grow), r * grow, r * grow, (u, v) => { int px = (int)(x + u * r), py = (int)(y + v * r); return Fbm(px / 6.0, py / 6.0, 50 + k, 2) < (k < 2 ? .16 : .1 + k * .1) ? Rgba.Clear : Pick(m, .6 - v * .4 - u * .1, px, py, .4).WithAlpha((byte)(k < 3 ? 215 : 195 - (k - 3) * 45)); });
        for (int i = 0; i < 5; i++) { double a = Hash(i, 1, 9) * Tau, r = (10 + 16 * Hash(i, 2, 9)) * grow; Glint(c, (int)(32 + Math.Cos(a) * r), (int)(32 + Math.Sin(a) * r), 3 - k / 3, C("FFFFFF"), i % 2 == 0 ? Gold : Rose); }
        return c;
    }).ToArray());
    static PixelCanvas Paper() => PixelCanvas.Strip(new[] { Pink, Gold, Aqua, Blush, C("A050FF"), C("8CF0A8") }.Select((q, k) => { var c = new PixelCanvas(8, 8); if (k % 2 == 0) c.Rect(2, 1, 3, 5, q); else c.Rect(1, 3, 5, 3, q); c.Set(2, k % 2 == 0 ? 1 : 3, C("FFFFFF")); return c; }).ToArray());
    static PixelCanvas Open() { var c = new PixelCanvas(32, 32); c.Fill(new(255, 255, 255)); return c; }

    // ---------- both ends ----------
    /// <summary>The torn wall alone, and the hole in it. The same cut as on the owl's bridge, in steel and glass.</summary>
    static (PixelCanvas rim, PixelCanvas mask) Rim(bool right, Func<int, double> torn, int seed)
    {
        var rim = new PixelCanvas(EndW, H); var mask = new PixelCanvas(EndW, H);
        for (int y = 0; y < Floor; y++) { double e = Math.Clamp(torn(y), 66, 152); for (int a = 0; a < e; a++) mask.Px[y * EndW + (right ? a : EndW - 1 - a)] = new(255, 255, 255); }
        for (int y = 0; y < Floor; y++) for (int x = 0; x < EndW; x++)
        {
            if (mask.Px[y * EndW + x].A == 0) continue; double d = 99; for (int j = -14; j <= 14; j++) for (int i = -14; i <= 14; i++) { int p = x + i, q = y + j; if (p < 0 || p >= EndW || q < 0 || q >= Floor || mask.Px[q * EndW + p].A > 0) continue; d = Math.Min(d, Math.Sqrt(i * i + j * j)); }
            if (d < 14) rim.Px[y * EndW + x] = d < 1.5 ? Ink : d > 12.6 ? Ink : d > 11 ? Ice : Wrap(y, 26) < 3 ? Navy[2] : Pick(Steel, .54 - d * .014, x, y, .3);
        }
        Bars(rim, right, y => Math.Clamp(torn(y), 66, 152) - 10, seed, 7, 40, 290, 22, 1.7, Steel[6], Navy[1]); return (rim, mask);
    }

    // ---------- review ----------
    static void Review(string root, string prev, Dictionary<string, PixelCanvas> s)
    {
        var funky = Actor(root, "funky/funky_run.png", 192, 2); var diva = Actor(root, "pop/pop_walk.png", 256, 1);
        PixelCanvas View(double v)
        {
            var c = new PixelCanvas(640, 384); int X(double d) => (int)Math.Round((d - v) * 32 + 320); int YY(double h) => Floor - (int)Math.Round(h * 32);
            void Layer(string n, double f) { double middle = 92 + (v - 92) * f; for (int k = 0; k < 5; k++) c.Blit(s[n], X(middle) + (int)((k - 2.5) * W), 0); }
            Layer("screens", .65); Layer("crowd", .45); Layer("pillars", .25); double edge = v - 7.6;
            for (int g = 0; g < ParadeLayout.Spans.Count; g++) { var span = ParadeLayout.Spans[g]; int n = (int)(span.Width / 2); for (int i = 0; i < n; i++) { double at = span.From + i * 2; if (at + 2 < edge) continue; int cap = i == 0 ? 1 : i == n - 1 ? 2 : 0, st = at < edge + 2 ? 2 : Math.Abs(at + 1 - v + 3) < 1 ? 1 : 0; c.Blit(span.High ? Cut(s["glass"], (st * 3 + cap) * 64, 0, 64, 40) : Cut(s["tile"], (((g + i) % 3 * 3 + st) * 3 + cap) * 64, 0, 64, 80), X(at), YY(span.Top) - Lift); } }
            foreach (var p in ParadeLayout.Pieces)
            {
                void Put(string f, int w, int y) => c.Blit(Cut(s[f], 0, 0, w, s[f].Height), X(p.At) - w / 2, y);
                if (p.Kind == BridgePieceKind.Lift) Put("lift", 128, YY(p.Top) - Lift); else if (p.Kind == BridgePieceKind.Wall) Put("screen", 64, Floor - s["screen"].Height); else if (p.Kind == BridgePieceKind.Cannon) Put("cannon", 96, Floor - 64); else Put("drum", 64, Floor - 40);
            }
            c.Blit(Cut(s["ball"], 0, 0, 160, 160), X(edge - 1.7) - 80, YY(2.4) - 80); c.Blit(diva, X(edge - 1.7) - 128, YY(4.7) - diva.Height + 8); c.Blit(funky, X(v - 3) - 96, Floor - funky.Height + 8); return Cut(c, 0, 24, 640, 360);
        }
        foreach (var (n, v) in new[] { ("a", 24.0), ("b", 41), ("c", 70), ("d", 90), ("e", 134), ("f", 166) }) View(v).SavePng(Path.Combine(prev, $"parade_{n}.png"));
        var sheet = new PixelCanvas(700, 300); sheet.Fill(C("2E3366")); int at = 6; foreach (string n in new[] { "cannon", "drum", "lift", "screen" }) { sheet.Blit(s[n], at, 6); at += s[n].Width + 6; }
        sheet.Blit(Cut(s["tile"], 0, 0, 576, 80), 6, 122); sheet.Blit(s["glass"], 6, 206); sheet.Blit(s["rubble"], 6, 252); sheet.Blit(s["glitter"], 140, 240); sheet.Blit(s["confetti"], 560, 260); sheet.Upscale(2).SavePng(Path.Combine(prev, "parade_sheet.png"));
    }
    static PixelCanvas Actor(string root, string file, int w, int frame) { var p = Path.Combine(root, "Assets", "Art", "Characters", file); if (!File.Exists(p)) return new(w, 160); var q = Sheet.PngRead(p); return Cut(q, w * frame, 0, w, q.Height); }
}

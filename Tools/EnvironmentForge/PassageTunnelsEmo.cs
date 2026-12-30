using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Emo;
using static EnvironmentForge.PassageTunnels;
namespace EnvironmentForge;

/// <summary>The bridge from the burst window to the highest spire: flying arches over a sea of clouds, coming apart while he runs.</summary>
public static class PassageTunnelsEmo
{
    [System.Runtime.CompilerServices.ModuleInitializer] internal static void Register() => Passages.Add("owl_bridge", Bridge);
    const int Bay = 240;
    static int Y(double w) => Location.Y(w);

    static void Bridge(string root, string prev)
    {
        var c = Wide(); int w = c.Width, fy = Y(0); double mx = 930, my = Y(6.7); const double R = 74; var night = Ramp("0A0B1A 10122A 191B3C 262852 38386C 545290 7E78B4 B8B0DC"); var pale = Ramp("6E6698 8A82B0 A8A0C8 C4BEDA D8D4E6 ECE8F2");
        c.Shade(0, 0, w - 1, 415, (x0, y) =>
        {
            int x = x0 % W; double dx = Math.Min(Math.Abs(x + .5 - mx), W - Math.Abs(x + .5 - mx)), dy = y + .5 - my, d = Math.Sqrt(dx * dx + dy * dy), n = Fbm(x / 90.0, y / 24.0, 9, 4, 16), to = Fbm(x / 90.0, (y + 6) / 24.0, 9, 4, 16), veil = Soft(.5, .72, n); if (d < R) { double sea = Fbm(x / 40.0, y / 40.0, 12, 4); return Rgba.Lerp(Pick(pale, .92 - d / R * .2 - Soft(.5, .6, sea) * .28 + (Fbm(x / 8.0, y / 8.0, 5, 2) - .5) * .14, x, y, .5), night[5], Rust.Step(veil * Soft(0, 60, dy) * .8, x, y, 6)); }
            double fall = Math.Pow(Math.Max(0, 1 - (d - R) / 300), 2); var q = Pick(night, .16 + y / 1500.0 + fall * .42 + veil * .16 + (n - to) * veil * 1.4, x, y, .8); return veil < .3 && fall < .4 && Hash(x, y, 7) > .9965 ? Rgba.Lerp(q, Moon, .7) : q;
        });
        void Ring(PixelCanvas t, double y) { for (int o = 0; o < w; o += W) c.Blit(t, o, Y(y)); } var m1 = Ramp("22244A 343766 4C5084 6E72A6 989CC6 C4C6E0"); var m2 = Ramp("1E2042 2E3158 444872 60658F 868AB0 B0B4D0"); Ring(CloudTile(W, 200, 60, m1, 31), 4.7);
        // towers far away
        foreach (var (x, h, hw) in new[] { (150, 150, 10.0), (196, 96, 6), (520, 120, 8), (1240, 170, 11), (1290, 90, 6) }) Three(o => Pinnacle(c, o + x, Y(1.6), hw, h, (u, a, b) => Pick(m1, .3 + u * (x < mx ? .2 : -.2), a, b, .5))); Ring(CloudTile(W, 170, 84, m2, 37), 3.4);
        // two rows of flying arches: a far one and the one that carries the way
        for (int b = 0; b < 6; b++) Three(o => { double cx = o + b * Bay + 120; Row(c, cx, b, Y(6.2), .3, m2, 70, 18, 10); });
        Veil(c, 4.4, 1.0, .46, C("4E5276")); for (int b = 0; b < 6; b++) Three(o => Near(c, o + b * Bay, b));
        // parapet, half of it gone
        for (int b = 0; b < 12; b++) Three(o => { int x0 = o + b * 120 + 8; if (b % 4 == 2) return; c.Shade(x0, Y(1.1), x0 + 104, fy - 1, (x, y) => { int j = y - Y(1.1), a = x - x0; if (b % 4 == 3 && a > 50 + Noise(y / 5.0, b, 4) * 22 || b % 4 == 1 && a < 28 + Noise(y / 5.0, b, 5) * 22) return Rgba.Clear; double d = Arch(Wrap(a, 26) - 12.5, j - 16, 8, .8); if (j > 5 && j < 30 && d < 0) return Rgba.Clear; return Pick(Slate, .44 + (j == 0 ? .26 : j < 5 ? .08 : j == 5 ? -.2 : 0) + (Fbm(a / 9.0, j / 9.0, b, 2) - .5) * .16, x, y, .4); }); });
        for (int k = 0; k < 46; k++) { double x = Hash(k, 1, 5) * W, r = 3 + 6 * Hash(k, 2, 5); Three(o => Chunk(c, o + x, fy - r * .4, r, Slate[2..6], k + 3)); }
        for (int k = 0; k < 26; k++) { double x = Hash(k, 1, 15) * W, y = Y(1.6) - Hash(k, 2, 15) * 190, r = 3 + 7 * Hash(k, 3, 15); Three(o => { Chunk(c, o + x, y, r, Slate[2..6], k + 40); c.Rect((int)(o + x), (int)(y - r - 12), 1, 8, Mist.WithAlpha(90)); }); }
        Veil(c, 3.4, .8, .78, C("50557A")); Way(c, w); var tile = Tile(c, 44, 0); var night2 = C("C4C6E0");
        var rl = Torn(25, 84, 50, 17, 56); var rr = Torn(29, 78, 60, 21, 50); Rgba Rim(int x, int y, double d) => d > 15 ? Ink : d > 13 ? Slate[7] : y % 15 == 0 ? Slate[1] : Pick(Slate, .52 - d * .012, x, y, .3); var le = End(tile, false, rl, 17, Rim, C("8E7AD8"), .3); Shards(le, rl, 7); Bars(le, false, rl, 6, 6, 40, 290, 24, 1.6, Iron[5], Iron[1]); var re = End(tile, true, rr, 17, Rim, night2, .2);
        var deb = DebrisStrip(d => d.Poly(new Pt[] { new(7, 15), new(29, 7), new(42, 21), new(35, 40), new(13, 37) }, (x, y) => y < 21 - (x - 24) * .1 ? Slate[7] : x > 32 ? Slate[3] : Slate[5]), d => { d.Poly(new Pt[] { new(8, 12), new(40, 8), new(26, 41) }, (x, y) => Stained(x, y, 24, 20, 11, 0, 5, 1.0)); }, d => { for (int y = 6; y < 43; y++) d.Shade(6, y, 42, y, (x, _) => { double a = Arch(x - 24, y - 30, 11, .4); return a < 0 || a > 7 || y > 40 - (x > 24 ? 10 : 0) ? Rgba.Clear : Slate[a < 1.5 ? 7 : a > 5 ? 3 : 5]; }); }, d => Feather(d, 25, 24, 18, -30, C("1A1626"), C("423359"), Moon), d => { d.Rect(9, 14, 30, 7, Slate[6]); d.Rect(9, 14, 30, 2, Slate[8]); d.Rect(13, 21, 22, 6, Slate[4]); d.Rect(16, 27, 16, 13, Slate[5]); d.Rect(16, 27, 3, 13, Slate[7]); d.Rect(29, 27, 3, 13, Slate[3]); }, d => { d.Poly(new Pt[] { new(12, 9), new(37, 17), new(33, 40), new(9, 30) }, (x, y) => Stained(x, y, -99, -99, 9, 0, 9, .95)); });
        bool own = File.Exists(Path.Combine(root, "Assets", "Art", "Characters", "owl", "owl_walk.png")); Finish(root, prev, new("owl_bridge", tile, le, re, deb), "owl_nave", "owl_spire", own ? "owl/owl_walk.png" : "goat/goat_walk.png", own ? 256 : 160, false); OwlBridgeCourse.Make(root, prev, rl, rr);
    }

    /// <summary>One distant arch on two thin piers.</summary>
    internal static void Row(PixelCanvas c, double cx, int b, int spring, double tone, Rgba[] m, double hw, int th, int pier) => c.Shade((int)(cx - 120), spring - 130, (int)(cx + 119), 415, (x, y) => { double dx = x + .5 - cx, a = Arch(dx, y - spring, 120 - pier, .3); if (a < 0) return Rgba.Clear; if (y < spring && a > th && y < spring - 96) return Rgba.Clear; if (b % 3 == 1 && y < spring - 40 && dx > -20 + Noise(y / 7.0, b, 4) * 30 && dx < 60) return Rgba.Clear; return Pick(m, tone + (a < 2 ? .2 : 0) + (y == spring - 96 ? .3 : 0) + (Wrap(y, 17) == 0 ? -.1 : 0), x, y, .5); });
    /// <summary>Pier of the bridge with a flyer that leaps to the next one, or what is left of it.</summary>
    internal static void Near(PixelCanvas c, int x0, int b, int foot = -1)
    {
        int top = Y(b % 2 == 0 ? 7.4 : 6.6), fy = foot < 0 ? Y(0) : foot; Pier(c, x0, top, fy, 15, .44, 1, Slate, 15, b); Pinnacle(c, x0, top + 2, 8, 66, (u, x, y) => Pick(Slate, .46 + u * .22, x, y, .4)); double reach = b % 3 == 0 ? 1.1 : b % 3 == 1 ? .46 : .26; int sp = top + 4; double cx = x0 + Bay / 2.0; const double hw = Bay / 2.0 - 14;
        c.Shade(x0 + 8, 0, x0 + Bay - 8, sp + 2, (x, y) => { double dx = x + .5 - cx, a = Arch(dx, y - sp, hw, -.32), along = (x - x0) / (double)Bay; if (a < 0 || a > 19) return Rgba.Clear; double cut = reach + (Noise(y / 5.0, b, 4) - .5) * .08; if (along > cut && along < 1.12 - reach * .2 - (b % 3 == 0 ? 1 : 0)) return Rgba.Clear; double q = Frac(Math.Atan2(y - sp, dx) * 8); return Pick(Slate, .46 + (a < 2 ? .2 : a > 17 ? .26 : 0) + (q < .08 ? -.24 : 0) + (Fbm(x / 8.0, y / 8.0, b, 2) - .5) * .2, x, y, .4); });
    }
    /// <summary>The way itself: big slabs, gaps bitten out of the front edge, and arches below with clouds behind them.</summary>
    static void Way(PixelCanvas c, int w)
    {
        int fy = Y(0); var cloud = Ramp("2E3158 444872 60658F 868AB0 B0B4D0"); c.Shade(0, fy, w - 1, 415, (x0, y) =>
        {
            int x = x0 % W, j = y - fy; if (j == 0) return Lip; if (j == 1) return LipLow; double bite = 27 + (Hash(x / 9, 1, 6) - .5) * 4 + (Hash(x / 72, 2, 6) > .6 ? 9 * Math.Sin((x % 72) / 72.0 * Math.PI) * (.6 + .8 * Hash(x / 6, 3, 6)) : 0); if (j < bite) { int a = x % 80; double t = .5 - j * .007 + (a == 0 ? -.3 : a == 1 ? .12 : 0) + (Hash(x / 80, 1, 5) - .5) * .12 + (Fbm(x / 20.0, j / 6.0, 4, 3, 72) - .5) * .3; double crack = Math.Abs(Fbm(x / 24.0, j / 9.0, 9, 2, 60) - .5); return Pick(Slate, crack < .016 ? t - .3 : t, x, y, .4); } if (j < bite + 2) return Ink;
            double dx = x % 120 - 60, d = Arch(dx, j - 62, 43, .1); if (d < 0) { double n = Fbm(x / 30.0, j / 12.0, 5, 3, 48); return Pick(cloud, .2 + j / 150.0 + (n - .5) * .9, x, y, .6); } return Pick(Slate, .34 - j * .002 + (d < 2 ? .22 : 0) + (Wrap(j, 13) == 0 || Wrap(x + j / 13 * 9, 24) == 0 ? -.14 : 0), x, y, .4);
        });
    }
    /// <summary>Pieces of the colored window still sit in the torn wall of the nave.</summary>
    static void Shards(PixelCanvas c, Func<int, double> reach, int seed) { for (int k = 0; k < 11; k++) { int y = 22 + k * 25 + (int)(Hash(k, 1, seed) * 10); double a = Math.Min(150, reach(y)) - 3, l = 10 + 22 * Hash(k, 2, seed), h = 7 + 8 * Hash(k, 3, seed); double x = EndW - 1 - a; c.Poly(new Pt[] { new(x + 4, y - h), new(x + 5, y + h), new(Math.Max(3, x - l), y + (Hash(k, 4, seed) - .5) * 16) }, (p, q) => Stained(p, q, -99, -99, 9, 0, 6, 1.05)); } }
}

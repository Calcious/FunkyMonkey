using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Pop;
using static EnvironmentForge.PassageTunnels;
namespace EnvironmentForge;

/// <summary>The parade: a float on star wheels rolls through a tunnel of screens, people on both sides, and she waves from every picture.</summary>
public static class PassageTunnelsPop
{
    [System.Runtime.CompilerServices.ModuleInitializer] internal static void Register() => Passages.Add("pop_float", Float);
    const int Bay = 240;
    static int Y(double w) => Location.Y(w);

    static void Float(string root, string prev)
    {
        var c = Wide(); int w = c.Width, fy = Y(0); c.Shade(0, 0, w - 1, 415, (x0, y) => { int x = x0 % W; return Pick(Navy, .16 + (Wrap(x, 24) < 1 ? .08 : 0) + (Wrap(y, 24) < 1 ? .06 : 0), x, y, .4); });
        for (int b = 0; b < 6; b++) Three(o =>
        {   // a wall of screens: a large one, two small ones, an arch of lamps between the bays
            int x0 = o + b * Bay; if (x0 > w || x0 + Bay < 0) return; Screen(c, x0 + 26, Y(8.3), 132, 146, b % 5, b); Screen(c, x0 + 164, Y(8.3), 56, 70, b % 2 == 0 ? 5 : 6, b + 3); Screen(c, x0 + 164, Y(8.3) + 76, 56, 70, (b + 2) % 5, b + 5);
        });
        // people behind a rail, then the arches
        c.Blit(People(w), 0, fy - 112); c.Shade(0, fy - 34, w - 1, fy - 1, (x0, y) => { int x = x0 % W, j = y - fy + 34; return j < 5 ? Chrome(j / 2.5 - 1, x, y, .7) : j == 5 ? Ink : Wrap(x, 48) < 2 ? Ink : Pick(Violet, .28 - j * .004 + (Star(Wrap(x, 48) - 25, j - 19) < 8 ? .16 : 0), x, y, .3); });
        for (int b = 0; b < 6; b++) Three(o => { double x = o + b * Bay + 4; if (x < -40 || x > w + 40) return; c.Shade((int)x - 13, 0, (int)x + 13, fy - 1, (a, y) => { double u = (a + .5 - x) / 13; return Math.Abs(u) > .94 ? Ink : Math.Abs(u) < .34 ? Pick(Violet, .4, a, y, .3) : Chrome(u, a, y, .62); }); for (int k = 0; k < 15; k++) Bulb(c, x, 24 + k * 21, (k + b) % 3 == 0 ? .9 : .35, b % 2 == 0 ? Gold : Rose, 2); Gem(c, x, Y(8.5), 27, 0, b % 2 == 0 ? Gilt : Warm, .52); });
        // rails with lamps under the ceiling, garlands from arch to arch
        c.Shade(0, 0, w - 1, Y(9.4), (x0, y) => { int x = x0 % W; return y > Y(9.4) - 5 ? Chrome((y - Y(9.4) + 2.5) / 2.5, x, y, .7) : Pick(Navy, .14 + (Wrap(x + y, 40) < 5 ? .1 : 0), x, y, .3); }); for (int k = 0; k < 24; k++) Three(o => Can(c, o + k * 60 + 34, Y(9.4) + 6, k % 2 == 0 ? 16 : -16, .8, k % 3 == 0 ? Gold : k % 3 == 1 ? Rose : Blue, .7));
        Neon.Calm(c, 4.6, 1.6, .5, Lane); Way(c, w); var tile = Tile(c, 61, 0); var rl = Torn(31, 88, 44, 19, 46); var rr = Torn(37, 82, 52, 17, 50); Rgba Rim(int x, int y, double d) => d > 14 ? Ink : d > 12 ? Ice : Wrap(y, 26) < 3 ? Navy[2] : Pick(Steel, .52 - d * .014, x, y, .3); var le = End(tile, false, rl, 16, Rim, C("9C88FF"), .22); var re = End(tile, true, rr, 16, Rim, C("C08CFF"), .26); Bars(le, false, rl, 4, 7, 40, 290, 24, 1.7, Steel[6], Navy[1]); Bars(re, true, rr, 8, 7, 40, 290, 26, 1.7, Steel[6], Navy[1]);
        var deb = DebrisStrip(d => Gem(d, 24, 25, 18, 20, Gilt, .6), d => d.Poly(new Pt[] { new(7, 13), new(39, 8), new(42, 32), new(12, 39) }, (x, y) => y < 16 - (x - 7) * .16 ? Ice : Wrap(x + y, 22) < 6 ? Navy[6] : Navy[4]), d => { Pt p = new(7, 24); for (int k = 1; k < 30; k++) { Pt q = new(7 + k * 1.15, 24 + Math.Sin(k * .5) * 11); d.Limb(p, q, 3, 3, k % 8 < 4 ? Pink : Blush); p = q; } }, d => d.Shade(8, 9, 40, 37, (x, y) => x is < 11 or > 37 || y is < 12 or > 34 ? Steel[y < 12 ? 6 : 3] : Split[(x - 11) / 4 % 7]), d => { d.Ellipse(new(24, 24), 17, 17, (u, v) => Pick(Wrap((int)(u * 17) + 40, 7) < 1 || Wrap((int)(v * 17) + 40, 7) < 1 ? Navy : Steel, .6 - u * .2 - v * .3, (int)(u * 17), (int)(v * 17), .2)); }, d => Gem(d, 24, 25, 17, -12, Warm, .6));
        bool own = File.Exists(Path.Combine(root, "Assets", "Art", "Characters", "pop", "pop_idle.png")); Finish(root, prev, new("pop_float", tile, le, re, deb, Car()), "pop_floor", "pop_prism", own ? "pop/pop_idle.png" : "dub/dub_idle.png", 256, false); PopParade.Make(root, prev, rl, rr);
    }

    /// <summary>A row of fans in the dark, 100 px high, their heads rimmed with light. Repeats after a tile.</summary>
    internal static PixelCanvas People(int w)
    {
        var row = new PixelCanvas(w, 100); for (int k = 0; k < 60; k++) { double x = k * 24 + Hash(k, 1, 4) * 10; int kind = (int)(Hash(k, 2, 4) * 4); double y = 44 + Hash(k, 3, 4) * 12; var q = C("0C0E34"); var st = Dim(new[] { Rose, Aqua, Gold, C("B070FF") }[k % 4], .66, Navy[2]); Three(o => { double a = o + x; if (a < -30 || a > w + 30) return; row.Ellipse(new(a, y), 8, 8.4, q); row.Limb(new(a, y + 12), new(a, 104), 10, 13, q); foreach (int g in new[] { -1, 1 }) if (kind == 0) row.Poly(new Pt[] { new(a + g * 2, y - 5), new(a + g * 8, y - 16), new(a + g * 8, y) }, q); else if (kind == 1) row.Limb(new(a + g * 3, y - 6), new(a + g * 4, y - 20), 2.4, 2, q); else if (kind == 2) row.Ellipse(new(a + g * 7, y - 7), 4, 4, q); if (k % 3 != 0) { row.Limb(new(a + 9, y + 12), new(a + 13, y - 12), 3, 2.4, q); row.Limb(new(a + 13, y - 12), new(a + 16, y - 24), 1.6, 1.6, st); } }); }
        row.Rim(0, -1, Navy[5], (x, y) => row.Get(x, y) == C("0C0E34")); return row;
    }

    internal static void Screen(PixelCanvas c, int x0, int y0, int w, int h, int kind, int seed)
    {
        var o = new PixelCanvas(w - 8, h - 8); int ow = o.Width, oh = o.Height; if (kind < 5) Diva.Put(o, (Diva.Pose)kind, ow / 2.0, kind == 2 ? oh * 1.14 : oh - 2, kind == 2 ? oh * 1.2 : Math.Min(ow * 1.1, oh * .95), Diva.Real, seed % 2 == 1); else if (kind == 5) Gem(o, ow / 2.0, oh / 2.0 + 2, Math.Min(ow, oh) * .42, 0, Gilt, .58); else for (int k = 0; k < 7; k++) o.Rect(0, k * oh / 7, ow, oh / 7 + 1, Split[k]);
        c.Shade(x0, y0, x0 + w - 1, y0 + h - 1, (x, y) => { int e = Math.Min(Math.Min(x - x0, x0 + w - 1 - x), Math.Min(y - y0, y0 + h - 1 - y)); if (e < 3) return e == 0 ? Ink : Steel[y - y0 < 3 ? 6 : 4]; if (e == 3) return Ink; var q = o.Get(x - x0 - 4, y - y0 - 4); var b = Pick(seed % 2 == 0 ? Violet : Navy, .42 - (y - y0) / 600.0 + (kind < 5 && Frac(Math.Atan2(x - x0 - w / 2.0, y0 + h * .6 - y) / Tau * 12) < .5 ? .09 : 0), x, y, .4); bool line = (y - y0) % 3 == 2; return q.A == 0 ? line ? Dim(b, .85) : b : Rgba.Lerp(Navy[2], q, line ? .56 : .72); });
    }
    /// <summary>The road: dark glass with arrows of light that point the way.</summary>
    static void Way(PixelCanvas c, int w)
    {
        int fy = Y(0); c.Shade(0, fy, w - 1, 415, (x0, y) => { int x = x0 % W, j = y - fy; if (j == 0) return Lip; if (j == 1) return LipLow; if (j < 30) { int a = Wrap(x - Math.Abs(j - 15) * -1, 120); return j is 2 or 29 ? Ink : a is > 50 and < 58 or > 64 and < 72 && j is > 5 and < 26 ? Pick(Sea, .42, x, y, .3) : Wrap(x, 120) < 2 ? Ink : Pick(Navy, .3 - j * .003 + (Wrap(x + j * 2, 120) < 14 ? .08 : 0), x, y, .4); } if (j < 34) return Chrome((j - 32) / 2.0, x, y, .6); return Wrap(x, 40) < 3 ? Steel[3] : Pick(Violet, .16, x, y, .4); });
    }

    /// <summary>The float: a long deck with a skirt of petals, star wheels, a tail of blades behind and her head in chrome in front.</summary>
    static PixelCanvas Car() => PixelCanvas.Strip(Frames(4, CarW, CarH, (c, f, t) =>
    {
        const int L0 = 56, R0 = 712; foreach (int k in new[] { 0, 1, 2, 3, 4, 5, 6 }) { double deg = -88 + k * 19; Pt o = new(66, 70), tip = o + new Pt(0, -1).Rotate(deg) * (52 + 10 * Math.Sin(k * 1.1)); if (tip.X > 66) tip = new(66, tip.Y); Pt n = (tip - o); n = new Pt(-n.Y, n.X) * (1 / n.Length * 7); Pt m = o + (tip - o) * .62; c.Poly(new[] { o, m + n, tip, m - n }, (x, y) => k % 2 == 0 ? Pick(Warm, .64 - (y - tip.Y) / 200, x, y, .3) : Pick(Steel, .72 - (y - tip.Y) / 200, x, y, .3)); c.Line(o, tip, k % 2 == 0 ? Blush : C("FFFFFF")); }
        Diva.Put(c, Diva.Pose.Bust, 733, 92, 68, Diva.Mono(Steel, .12, .9));
        foreach (double x in new[] { 132.0, 300, 468, 636 }) { c.Ellipse(new(x, 86), 27, 27, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .92 ? Ink : d > .78 ? Chrome(v, (int)(u * 27), (int)(v * 27)) : d > .72 ? Ink : Navy[2]; }); Gem(c, x, 86, 21, f * 18, Gilt, .62); c.Ellipse(new(x, 86), 3.4, 3.4, Steel[6]); }
        c.Shade(L0, PassageTunnels.Deck, R0, PassageTunnels.Deck + 44, (x, y) => { int j = y - PassageTunnels.Deck; if (j < 14) return j < 1 ? Lip : j is 2 or 13 ? Ink : j < 2 ? LipLow : Chrome((j - 7.5) / 5.5, x, y); double a = Wrap(x - L0, 42) - 21, edge = 14 + 26 * Math.Sqrt(Math.Max(0, 1 - a * a / 441.0)); foreach (double wx in new[] { 132.0, 300, 468, 636 }) if ((x - wx) * (x - wx) + (y - 86) * (y - 86) < 31 * 31) return Rgba.Clear; if (j > edge) return Rgba.Clear; bool odd = Wrap((x - L0) / 42, 2) == 1; return j > edge - 1.5 ? C("FFFFFF") : j > edge - 4 ? (odd ? Blush : Gold) : Pick(odd ? Warm : Violet, .6 - j * .008 - Math.Abs(a) * .006, x, y, .3); });
        for (int k = 0; k < 36; k++) Bulb(c, L0 + 14 + k * 17.9, PassageTunnels.Deck + 8, (k + f) % 4 < 1 ? 1 : .4, Gold, 2); Gem(c, 712, 74, 22, 0, Gilt, .66);
        for (int x = 72; x < CarW - 72; x++) { for (int y = 0; y < PassageTunnels.Deck; y++) c.Erase(x, y); c.Set(x, PassageTunnels.Deck, Lip); }
    }));
}

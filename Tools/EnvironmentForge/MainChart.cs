using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>
/// Number One: a tall dark room in which the chart itself is the way up. The room is one tile that runs down forever (layer room, 28 x 26 units, seamless top to bottom); set its speed to 0 to stand still.
/// Eight bars, 3 units wide, middles at x 2.5, 5.5 ... 23.5. Loose pieces, not in the layout: bar_body (32 px high, stacks), bar_cap (walkable top is row 8), plate, throne, marker. All of them sort behind the ground (order below -5), so a low bar sinks into the floor.
/// </summary>
public static class MainChart
{
    const double W = 26; public const int Bars = 8; public const double First = 2.5, Step = 3; const int Tall = 832;
    static readonly Rgba[] Mint = Ramp("0C2A2E 14484A 1F6E68 34A08C 6CDCB4 C8FFE4");
    /// <summary>Rank 8 is cool, rank 1 is gold.</summary>
    static Rgba[] Tone(int rank) { double k = (8 - rank) / 7.0; return Enumerable.Range(0, 6).Select(i => k < .5 ? Rgba.Lerp(Ramp("16284C 24427A 3C68B0 5C94DC 98C8FF E4F4FF")[i], Mint[i], k * 2) : Rgba.Lerp(Mint[i], new[] { Gilt[0], Gilt[1], Gilt[3], Gilt[5], Gilt[6], Gilt[7] }[i], k * 2 - 1)).ToArray(); }

    public static Location Build(string root)
    {
        var L = new Location(root, "main_chart", "Number One", W); L.ScrollLayer("room", -100, Room(), 3); L.ScrollLayer("rails", -80, Rails(), 7);
        var near = L.NewLayer(0); L.Layer("near", 0, -40, Side(near)); var g = new PixelCanvas(near.Width, 80); g.Shade(0, 0, g.Width - 1, 79, (x, y) => { if (y == 0) return Ivory; if (y == 1) return Gilt[4]; if (y < 32) { int k = Wrap(x - X(First - 1.5), 96); return k < 2 ? Slate[0] : k is 2 or 95 ? Slate[4] : Pick(Slate, .26 - y * .003 + (Wrap(x - y * 2, 96) < 12 ? .06 : 0), x, y, .3); } if (y < 38) return Metal((y - 32) / 3.0 - 1, x, y, Old); if (y == 38) return Ink; int b = Wrap(x, 24); return b < 14 && y > 46 + (int)(Hash(x / 24, 1, 5) * 22) ? Slate[y % 4 == 0 ? 1 : 3] : Slate[1]; }); L.Layer("ground", 0, -5, g);
        L.Save("bar_body.png", PixelCanvas.Strip(Enumerable.Range(1, 8).Select(Body).ToArray())); L.Save("bar_cap.png", PixelCanvas.Strip(Enumerable.Range(1, 8).Select(r => Cap(r, false)).ToArray())); L.Save("bar_cap_lit.png", PixelCanvas.Strip(Enumerable.Range(1, 8).Select(r => Cap(r, true)).ToArray())); L.Save("bar_cap_lit_down.png", PixelCanvas.Strip(Enumerable.Range(1, 8).Select(r => Cap(r, true, true)).ToArray())); L.Save("plate.png", PixelCanvas.Strip(Enumerable.Range(1, 8).Select(Plate).ToArray())); L.Save("throne.png", Throne()); L.Save("marker.png", Marker());
        L.Save("motes.png", Pop.Glints(256, 300, 12, 24, 5, 3, Mint[4])); L.Prop("motes_a", "motes.png", 7, 5, -70, 24, 6, "center"); L.Prop("motes_b", "motes.png", 19, 5, -70, 24, 5, "center", flip: true);
        Walls(L, W, (a, x, y) => a < 1 ? Gilt[6] : a < 3 ? Gilt[3] : a is > 9 and < 13 ? (Wrap(y, 32) < 24 ? Mint[a == 11 ? 5 : 3] : Slate[1]) : Pick(Slate, .30 - a * .002 + (Wrap(y, 64) < 2 ? -.14 : 0), x, y, .4));
        L.Platform("floor", 0, 0, W, null); L.Doc.spawns = EmoRun.Spawns(First, First + 7 * Step, W / 2); L.Light(13, 8, "#FFE08A", 8, .4); L.Light(13, 2, "#6CDCB4", 9, .3); L.WriteJson(); return L;
    }

    /// <summary>Back wall, 896 x 832, wraps from top to bottom: ruled like a chart, with one curve that climbs forever.</summary>
    static PixelCanvas Room()
    {
        const int w = 896; var c = new PixelCanvas(w, Tall); c.Shade(0, 0, w - 1, Tall - 1, (x, y) =>
        {
            int gx = Wrap(x - 32, 96), gy = Wrap(y, 104); double n = Fbm(x / 60.0, y * 8.0 / Tall, 4, 3, 0, 8), side = Math.Abs(x - w / 2.0) / (w / 2.0); double t = .20 + (n - .5) * .12 + side * side * .07; if (gy < 2) return Pick(Slate, .52, x, y, .2); if (gy % 26 == 0) return Pick(Slate, .32, x, y, .2); if (gx < 1) return Pick(Slate, .30, x, y, .2); return Pick(Slate, t, x, y, .6);
        });
        // columns of an old chart, only shades; the wall repeats every 208 rows so that nothing marks the seam
        for (int k = 0; k < 9; k++) for (int j = 0; j < 4; j++) { int x = 40 + k * 96, h = 30 + (int)(Hash(k, 2, 9) * 130), y1 = (j + 1) * 208; for (int y = y1 - h; y < y1; y++) for (int i = 0; i < 72; i++) if (y >= 0) Mix(c, x + i, y, y == y1 - h ? Slate[6] : Slate[4], .34 * (1 - (y1 - y) / 260.0)); }
        for (int x = 0; x < w; x++) foreach (int o in new[] { -Tall, 0, Tall }) { double u = x / (double)w, y = Tall * (1 - u) + Math.Sin(u * Tau * 5) * 34 + Math.Sin(u * Tau * 11) * 12 + o; for (int j = -5; j < 6; j++) { int yy = (int)y + j; if (yy < 0 || yy >= Tall) continue; Mix(c, x, yy, Math.Abs(j) < 2 ? Mint[4] : Mint[2], Math.Abs(j) < 2 ? .42 : .16); } }
        return c;
    }
    /// <summary>Two ladders of light at the sides that run faster than the wall. 896 x 832.</summary>
    static PixelCanvas Rails()
    {
        var c = new PixelCanvas(896, Tall); foreach (int x0 in new[] { 36, 836 }) c.Shade(x0, 0, x0 + 24, Tall - 1, (x, y) => { int u = x - x0, k = Wrap(y, 52); if (u is < 3 or > 21) return Metal((u < 3 ? u - 1 : u - 23) / 2.0, x, y, Slate, .8); return k < 6 ? (k is 0 or 5 ? Slate[2] : Old[5]) : Rgba.Clear; }); return c;
    }
    static PixelCanvas Side(PixelCanvas c) { c.Shade(0, Y(.24), c.Width - 1, Y(0) - 1, (x, y) => y == Y(.24) ? Slate[5] : Slate[2]); return c; }

    /// <summary>One slice of a bar, 96 x 32, stacks without a seam: dark glass with lit segments, brighter edges.</summary>
    static PixelCanvas Body(int rank)
    {
        var m = Tone(rank); var c = new PixelCanvas(96, 32); c.Shade(0, 0, 95, 31, (x, y) => { int e = Math.Min(x, 95 - x), k = Wrap(y, 16); if (e == 0) return Ink; if (e < 3) return x < 48 ? m[4] : m[3]; if (e == 3) return Ink; if (k > 12) return Rgba.Lerp(Ink, m[0], .7); return Pick(m, .34 - Math.Abs(x - 40) * .003 + (k == 0 ? .16 : 0) + (Wrap(x + y * 2, 64) < 9 ? .07 : 0), x, y, .3); }); return c;
    }
    /// <summary>Top of a bar, 96 x 40, one stands on row 8. lit: it is about to move, up or down.</summary>
    static PixelCanvas Cap(int rank, bool lit, bool down = false)
    {
        var m = Tone(rank); var c = new PixelCanvas(96, 40); if (lit) for (int y = 0; y < 8; y++) for (int x = 2; x < 94; x++) { double k = Rust.Step(y / 8.0 * .8, x, y, 4); if (k > 0) c.Set(x, y, m[4].WithAlpha((byte)(190 * k))); }
        c.Shade(0, 8, 95, 39, (x, y) => { int j = y - 8, e = Math.Min(x, 95 - x); if (j == 0) return White; if (j == 1) return m[5]; if (e == 0 || j is 2 or 17) return Ink; if (j < 17) return lit ? Pick(m, .92 - j * .012, x, y, .2) : Pick(m, .74 - j * .02 + (Wrap(x + j, 48) < 7 ? .14 : 0), x, y, .2); if (e < 3) return x < 48 ? m[4] : m[3]; if (e == 3) return Ink; return Wrap(j - 18, 16) > 12 ? Rgba.Lerp(Ink, m[0], .7) : Pick(m, .38 - Math.Abs(x - 40) * .003, x, y, .3); });
        if (lit) foreach (int x in new[] { 24, 48, 72 }) c.Poly(new Pt[] { new(x - 6, down ? 13 : 21), new(x, down ? 21 : 13), new(x + 6, down ? 13 : 21) }, Ink); return c;
    }
    static readonly string[] Digits = { "", ".2,.2 .45,0 .45,1", "0,.2 .2,0 .5,0 .7,.24 0,1 .72,1", "0,.08 .3,0 .66,.2 .3,.46 .7,.74 .36,1 0,.9", ".56,1 .56,0 0,.68 .76,.68", ".68,0 .06,0 .02,.44 .5,.4 .72,.68 .5,1 0,.9", ".62,.04 .2,.2 0,.62 .2,1 .56,1 .72,.7 .5,.46 .06,.6", "0,0 .72,0 .26,1", ".36,.46 .08,.26 .2,0 .52,0 .64,.26 .36,.46 .04,.72 .16,1 .56,1 .7,.72 .36,.46" };
    /// <summary>Number plate for the front of a bar, 48 x 48, center.</summary>
    static PixelCanvas Plate(int n)
    {
        var c = new PixelCanvas(48, 48); var m = Tone(n); c.Ellipse(new(24, 24), 22, 22, Ink); c.Ellipse(new(24, 24), 20.5, 20.5, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? (u + v < 0 ? m[5] : m[3]) : d > .82 ? Ink : Pick(Slate, .22 - v * .06, (int)(u * 20) + 24, (int)(v * 20) + 24, .3); }); var p = Digits[n].Split(' ').Select(q => { var a = q.Split(','); return new Pt(double.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture)); }).ToArray(); double x0 = (p.Min(q => q.X) + p.Max(q => q.X)) / 2; for (int i = 0; i + 1 < p.Length; i++) { Pt T(Pt q) => new(24 + (q.X - x0) * 20, 14 + q.Y * 20); c.Limb(T(p[i]), T(p[i + 1]), 2.1, 2.1, n == 1 ? Gilt[7] : m[5]); } return c;
    }
    /// <summary>His seat on number one: a record as a back, two claws as arms. 112 x 128, pivot bottom center.</summary>
    static PixelCanvas Throne()
    {
        var c = new PixelCanvas(112, 128); Record(c, 56, 46, 42, Gilt, Skin, .5); c.Shade(24, 66, 88, 127, (x, y) => { int j = y - 66, e = Math.Min(x - 24, 88 - x); if (j is > 30 && e is > 12 && j > 38) return Graph(x, y); if (j is > 26 and < 34) return Metal((j - 30) / 4.0, x, y); return e < 8 ? Metal((e - 4) / 4.5, x, y) : Pick(Suit, .5 - j * .004 - (Wrap(x - 56, 12) == 0 ? .2 : 0), x, y, .3); });
        foreach (int g in new[] { -1, 1 }) { Pt P(double x, double y) => new(56 + g * x, y); c.Limb(P(30, 126), P(36, 92), 6, 5, (t, v) => Metal(v, (int)(t * 30), 4)); c.Limb(P(36, 92), P(47, 70), 5, 4, (t, v) => Metal(v, (int)(t * 30), 4)); c.Limb(P(47, 70), P(30, 82), 4, .8, Gilt[6]); for (int k = 1; k < 4; k++) c.Limb(P(47 - k * 4.4, 72 + k * 3), P(45 - k * 4.4, 78 + k * 3), 1.3, .4, Gilt[7]); } c.Outline(Ink); return c;
        static Rgba Graph(int x, int y) => Pick(Slate, .24, x, y, .3);
    }
    /// <summary>Arrow over a bar: up in frames 0 to 3, down in 4 to 7. 32 x 32, center.</summary>
    static PixelCanvas Marker() => PixelCanvas.Strip(Enumerable.Range(0, 8).Select(i => { var c = new PixelCanvas(32, 32); bool down = i > 3; double o = new[] { 0, 1.5, 3, 1.5 }[i % 4]; Pt P(double x, double y) => new(16 + x, down ? 16 + y + o : 16 - y - o); foreach (double k in new[] { -7.0, 1 }) c.Poly(new[] { P(-9, k - 3), P(0, k + 5), P(9, k - 3), P(9, k + 1), P(0, k + 9), P(-9, k + 1) }, k > 0 ? White : Mint[4]); c.Outline(Ink); return c; }).ToArray());

    /// <summary>Review only: the chart as the game would stand it up.</summary>
    internal static void Stand(Location l, PixelCanvas s, Func<double, int> SX, Func<double, int> SY, double[] tops, int lit)
    {
        PixelCanvas F(string n, int i, int w) => PassageTunnels.Cut(l.Art(n), i * w, 0, w, l.Art(n).Height); var rank = Enumerable.Range(0, 8).OrderByDescending(i => tops[i]).ToList(); for (int i = 0; i < 8; i++) { int r = rank.IndexOf(i), x = SX(First + i * Step) - 48, y0 = SY(tops[i]); for (int y = y0 + 32; y < SY(0); y += 32) { var b = F("bar_body.png", r, 96); for (int j = 0; j < 32 && y + j < SY(0); j++) for (int k = 0; k < 96; k++) s.Set(x + k, y + j, b.Get(k, j)); } s.Blit(F(i == lit ? "bar_cap_lit.png" : "bar_cap.png", r, 96), x, y0 - 8); { var q = F("plate.png", r, 48); for (int j = 0; j < 48 && y0 + 22 + j < SY(0); j++) for (int k = 0; k < 48; k++) s.Set(x + 24 + k, y0 + 22 + j, q.Get(k, j)); } if (r == 0) s.Blit(l.Art("throne.png"), x - 8, y0 - 128); if (i == lit) s.Blit(F("marker.png", 1, 32), x + 32, y0 - 44); }
    }
}

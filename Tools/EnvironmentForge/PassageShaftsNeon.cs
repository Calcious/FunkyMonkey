using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Neon;
namespace EnvironmentForge;

public static partial class PassageShafts
{
    static readonly Rgba[] Hull = Ramp("060614 0B0C26 131238 1E1C4C 2C2A66 47409A 7F74C8 DCDCFA");
    /// <summary>Light line with a soft fringe, wrapped. Horizontal when h is small.</summary>
    static void Bar(PixelCanvas t, int x, int y, int w, int h, Rgba q, double k = 1, int glow = 34) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) t.Px[Wy(y + j) * W + x + i] = Rgba.Lerp(Ink, j == h / 2 && h > 2 || i == w / 2 && w > 2 && h > w ? Rgba.Lerp(q, Ice, .6) : q, k); if (glow > 0) Shine(t, x + w / 2.0, y + h / 2.0, w / 2.0 + glow, h / 2.0 + glow, q, .4 * k); }
    static Rgba Panel(int x, int y, double tone, int pw, int ph) { int a = Wrap(x, pw), b = Wrap(y, ph); return a < 2 || b < 2 ? Hull[0] : a == 2 || b == 2 ? Pick(Hull, tone + .14, x, y, 0) : Pick(Hull, tone + (a + b < (pw + ph) * .32 ? .05 : 0), x, y, .2); }

    /// <summary>Elevator shaft of the tower: storeys with closed doors, guide rails and arrows that all point down.</summary>
    static Plan HawkDrop() => new("hawk_drop", "hawk_roof", "hawk_lift", () =>
    {
        var t = Fill((x, y) => Inner(x) ? Panel(x - 180, y, .3, 100, 90) : Panel(x + 20, y, .46, 50, 60)); for (int s = 0; s < 4; s++)
        {
            int y = s * 180 + 34; var hue = s % 2 == 0 ? Pink : Violet; // doors of one storey
            foreach (int cx in new[] { 330, 630 }) { t.Rect(cx - 47, y, 94, 146, Hull[0]); t.Shade(cx - 42, y + 5, cx + 41, y + 145, (x, j) => x == cx ? Ink : Pick(Hull, .27 + (Math.Abs(x - cx) < 4 ? .12 : 0) + (Wrap(x - j, 90) < 16 ? .07 : 0), x, j, .2)); t.Rect(cx - 47, y, 94, 3, Rgba.Lerp(hue, Ink, .35)); if (Hash(s, cx, 7) > .4) { t.Rect(cx - 30, y + 26, 24, 60, Rgba.Lerp(Windows[s], Ink, .62)); t.Rect(cx + 7, y + 26, 24, 60, Rgba.Lerp(Windows[s], Ink, .62)); } }
            for (int k = 0; k < 3; k++) foreach (int g in new[] { -1, 1 }) t.Limb(new(Mid, y + 56 + k * 26), new(Mid + g * 26, y + 36 + k * 26), 4, 4, Rgba.Lerp(k == s % 3 ? Pink : Violet, Ink, k == s % 3 ? .3 : .45));
        }
        Hush(t, C("080920"), .26); Corner(t, Ink, LipLow);
        for (int s = 0; s < 4; s++) { int y = s * 180 - 14; bool pink = s % 2 == 0; Floor(t, y, 30, (x, j) => { bool w = !Inner(x); return j < 2 ? (w ? Lip : LipLow) : j > 27 ? Ink : j is > 9 and < 16 && Wrap(x, 60) is > 8 and < 52 ? Rgba.Lerp(pink ? Pink : Violet, Ink, w ? .05 : .28) : Pick(Hull, (w ? .56 : .42) - j * .006, x, j, .2); }, Ink); Shine(t, Mid, y + 13, 330, 46, pink ? Pink : C("7A4CF0"), .3); }
        foreach (int x in new[] { 246, 702 }) { for (int y = 0; y < H; y++) { t.Rect(x, y, 12, 1, Hull[4]); t.Rect(x + 1, y, 2, 1, Hull[6]); t.Rect(x + 11, y, 1, 1, Ink); if ((y + 30) % 60 < 7) t.Rect(x - 4, y, 20, 1, y % 60 == 30 ? Hull[7] : y % 60 == 36 ? Ink : Hull[5]); } }
        for (int s = 0; s < 4; s++) foreach (int x in new[] { 150, 798 }) Bar(t, x, s * 180 + 56, 10, 74, s % 2 == 0 ? Pink : C("7A4CF0"), .95, 40); return t;
    }, new((x, d, v) => d < 10 ? Pick(Hull, .6, x, d, .2) : v < .55 ? Pick(Hull, .36, x, d, .2) : Wrap(x, 40) < 24 ? Rgba.Lerp(Windows[1], Ink, .5) : Hull[2], Lip, C("7A6CE0"), .4, 14, 41, c => { for (int k = 0; k < 13; k++) { double x = 212 + k * 45, u = Math.Abs(x - Mid); int s = x < Mid ? 1 : -1; double len = 14 + u * .11 + Hash(k, 1, 6) * 14; c.Poly(new Pt[] { new(x - 15, 0), new(x + 14, 0), new(x + s * 9, len) }, (a, b) => Wrap(a + b, 23) < 6 ? C("C4CCFF") : C("56628F")); c.Line(new(x + 14, 0), new(x + s * 9, len), Ice); } }),
       new((x, d, v) => Pick(Hull, .5 - v * .2 + (Wrap(x, 64) < 2 ? -.3 : 0), x, d, .2), C("8FA3C8"), C("7A4CF0"), .34, 10, 42, c => Cables(c, 5)), NeonBits, (c, f, t) =>
    {   // slab of the glass roof on its steel frame, broken tubes still sparking
        foreach (var (x, dx, len) in new[] { (58, -8, 40), (118, 10, 58), (196, -4, 48), (268, 14, 60), (330, 6, 38) }) { Rod(c, x, 78, dx, len, x % 4 == 0 ? Hull[5] : C("A02C78"), 1.6); }
        foreach (var (x, w) in new[] { (30, 26), (92, 18), (160, 30), (232, 20), (300, 28) }) c.Poly(new Pt[] { new(x, 80), new(x + w, 80), new(x + w * .7, 104 + w * .6) }, (a, b) => Wrap(a + b, 23) < 6 ? C("C4CCFF") : C("56628F"));
        Truss(c, 28, 70, 328, 16, new[] { Ink, Hull[4], Hull[5], Hull[6] }); Raft(c, 24, 7, 5, Lip, (x, j, v) => j < 9 ? Pick(Hull, .62, x, j, 0) : j < 11 ? Ink : j < 17 && Wrap(x, 60) < 44 ? (x < 130 && f % 2 == 1 ? Violet : x > 260 ? C("3A2260") : Pink) : Pick(Hull, .34, x, j, 0));
        foreach (var (x, y) in new[] { (110, 122), (282, 128) }) { int s = f + (x > 200 ? 2 : 0); for (int k = 0; k < 5; k++) { double a = (Hash(k, s % 4, 8) + .1) * Math.PI, r = 5 + 11 * Hash(k, s % 4, 9); c.Limb(new(x, y), new(x + Math.Cos(a) * r, y + Math.Sin(a) * r), .8, .5, k % 2 == 0 ? Ice : Cyan); } } Crumbs(c, t, 6, (k, q) => k % 3 == 0 ? Ice : k % 3 == 1 ? C("7F90D8") : Hull[5]);
    });
    static void Cables(PixelCanvas c, int seed, bool top = false, Rgba? one = null, Rgba? two = null) { for (int k = 0; k < 10; k++) { double x = 160 + k * 71; if (Math.Abs(x - Mid) < (top ? 235 : 110)) continue; Rod(c, x, top ? 50 : Eave(x), (Hash(k, 1, seed) - .5) * 30, Math.Min(28 + Hash(k, 2, seed) * 26, top ? 99 : 153 - Eave(x)), k % 2 == 0 ? one ?? Hull[5] : two ?? C("A02C78"), 1.6); } }

    static readonly Action<PixelCanvas, int>[] NeonBits = {
        (c, _) => c.Poly(new Pt[] { new(7, 10), new(41, 18), new(20, 42) }, (x, y) => Wrap(x + y, 22) < 7 ? Ice : C("6C7CC8")), (c, _) => c.Poly(new Pt[] { new(20, 4), new(34, 22), new(24, 44), new(13, 25) }, (x, y) => x < 23 ? C("A9B6F0") : C("4A5698")),
        (c, _) => { c.Limb(new(9, 36), new(38, 13), 5, 5, Hull[5]); c.Limb(new(11, 34), new(35, 15), 2, 2, Pink); }, (c, _) => c.Poly(new Pt[] { new(6, 14), new(38, 8), new(43, 30), new(12, 40) }, (x, y) => y < 17 ? Hull[7] : Wrap(x, 12) < 2 ? Hull[2] : Hull[5]),
        (c, _) => { c.Limb(new(7, 12), new(24, 30), 2.5, 2.5, Hull[6]); c.Limb(new(24, 30), new(40, 25), 2.5, 2.5, Hull[5]); c.Ellipse(new(41, 25), 4, 4, Cyan); }, (c, _) => { c.Rect(11, 14, 27, 21, Hull[4]); c.Rect(11, 14, 27, 2, Hull[7]); c.Rect(15, 20, 19, 9, Violet); c.Rect(15, 23, 19, 2, Ice); } };

    /// <summary>Core of the spire: hull ribs like folded wings, all pointing up, ever more cyan.</summary>
    static Plan HawkRise() => new("hawk_rise", "hawk_spire", "hawk_lift", () =>
    {
        var t = Fill((x, y) => { double u = Math.Abs(x + .5 - Mid); if (u >= 300) return Panel(x + 20, y, .44, 90, 60); double v = y + u * .72; int k = Wrap((int)Math.Floor(v), 180); double plate = k < 4 ? -.3 : k < 8 ? .2 : k < 90 ? .06 : 0; return Pick(Hull, .3 + plate + (u < 3 ? -.2 : 0) + (k >= 90 && k < 93 ? -.18 : 0), x, y, .2); });
        // chevrons: wings of light
        for (int k = -2; k < 6; k++) { int y = k * 180 + 60; bool cy = k % 2 == 0; foreach (int g in new[] { -1, 1 }) for (int d = 34; d < 292; d++) { int x = Mid + g * d, yy = (int)(y + d * .72), h = 9 + d / 20; if (yy < 0 || yy >= H + 20) continue; for (int j = 0; j < h; j++) if (yy + j < H && yy + j >= 0) { double fade = .7 - d / 290.0 * .5; t.Px[(yy + j) * W + x] = Rgba.Lerp(j == 1 ? Ice : cy ? Cyan : C("7A4CF0"), Hull[1], Math.Clamp(fade + (Wrap(d, 62) < 5 ? .3 : 0), 0, 1)); } } }
        foreach (int g in new[] { -1, 1 }) for (int k = 0; k < 4; k++) Shine(t, Mid + g * 250, k * 180 + 60, 120, 90, k % 2 == 0 ? Cyan : C("7A4CF0"), .3); Hush(t, C("080A22"), .2); Corner(t, Ink, C("8FE0F0"), 44);
        // rings of the spire with its pink dashes
        for (int s = 0; s < 2; s++) Floor(t, s * 360 - 18, 36, (x, j) => { bool w = !Inner(x); return j < 2 ? (w ? Lip : LipLow) : j > 33 ? Ink : j is > 13 and < 22 ? (Wrap(x + 16, 64) < 48 ? Rgba.Lerp(j < 16 ? C("FF9AD0") : C("C4359A"), Ink, w ? 0 : .22) : Ink) : Pick(Hull, (w ? .54 : .4) - j * .005, x, j, .2); }, Ink); for (int s = 0; s < 2; s++) Shine(t, Mid, s * 360, 420, 44, Pink, .22);
        for (int s = 0; s < 4; s++) foreach (int x in new[] { 146, 800 }) Bar(t, x, s * 180 + 44, 14, 100, s % 2 == 0 ? Cyan : C("7A4CF0"), .9, 44); return t;
    }, new((x, d, v) => d < 12 ? Pick(Hull, .52, x, d, .2) : d is > 15 and < 22 && Wrap(x, 48) < 34 ? C("C4359A") : Pick(Hull, .24, x, d, .2), Lip, C("8C9CF0"), .46, 12, 51, c => { Cables(c, 9, true); foreach (int g in new[] { -1, 1 }) Shard(c, Mid + g * 250, 40, 84, 22, g * -28, (x, y) => Pick(Hull, .46, x, y, .2), Lip); }),
       new((x, d, v) => Pick(Hull, .5 - v * .2 + (Wrap(x, 64) < 2 ? -.3 : 0), x, d, .2), C("8FA3C8"), C("7A4CF0"), .34, 10, 52, c => Cables(c, 8)), NeonBits, (c, f, t) =>
    {   // the torn-off elevator deck with four burning brakes under it
        const double cx = VW / 2.0; foreach (double x in new[] { 74.0, 152, 232, 310 }) { double len = 58 + 12 * Math.Sin(t * Tau + x); for (int y = Deck + 38; y < Deck + 38 + len; y++) { double v = (y - Deck - 38) / len, hw = 13 * Math.Sqrt(1 - v) + 1.2 * Math.Sin(y * .22 - t * Tau); for (int i = (int)(x - hw); i < x + hw; i++) { double e = Math.Abs(i + .5 - x) / Math.Max(1, hw); c.Set(i, y, e < .35 && v < .6 ? Ice : e < .7 ? Cyan : C("5B5BF0")); } } }
        for (int x = 16; x < VW - 16; x++) { double u = Math.Abs(x + .5 - cx) / 176.5, d = 40 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(u, 4))); for (int j = 0; j < d; j++) { var q = j == 0 ? Lip : j < 3 ? LipLow : j > d - 2 ? Ink : j is > 6 and < 12 && Wrap(x - j, 22) < 7 ? Hull[6] : j is > 6 and < 12 ? Hull[3] : j is > 18 and < 24 ? (Wrap(x + (int)(t * 40), 40) < 26 ? Pink : Hull[1]) : Pick(Hull, .56 - j * .008 + (Wrap(x, 48) < 2 ? -.25 : 0), x, j, .2); c.Set(x, Deck + j, q); } }
        foreach (double x in new[] { 74.0, 152, 232, 310 }) { c.Rect((int)x - 15, Deck + 32, 30, 9, Hull[5]); c.Rect((int)x - 15, Deck + 32, 30, 2, Hull[7]); c.Rect((int)x - 11, Deck + 41, 22, 2, Ink); } foreach (int g in new[] { -1, 1 }) { int x = (int)cx + g * 158; for (int k = 0; k < 3; k++) { double a = Frac(t + k / 3.0); c.Rect((int)(x + g * (6 + a * 10)), (int)(Deck + 10 + a * 60), 2, 7, Rgba.Lerp(Cyan, Violet, a)); } }
    });
}

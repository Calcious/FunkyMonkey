using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Dub;
namespace EnvironmentForge;

public static partial class PassageShafts
{
    static Rgba Rail(int x, int j, int h, bool w, Rgba[] m) => j < 2 ? (w ? Gold[6] : Gold[4]) : j < 6 ? (w ? Gold[4] : Gold[3]) : j < 8 ? Abyss : j > h - 3 ? Abyss : j > h - 6 ? (w ? Gold[4] : Gold[2]) : Pick(m, w ? .4 : .28, x, j, 0);
    static PixelCanvas Mirror(int r, double tone) => Art(r * 2 + 12, r * 2 + 12, c => { double m = r + 6; c.Ellipse(new(m, m), r + 5, r + 5, Abyss); c.Ellipse(new(m, m), r + 3, r + 3, (u, v) => u + v < -.5 ? Gold[6] : u + v < .5 ? Gold[4] : Gold[2]); c.Ellipse(new(m, m), r - 4, r - 4, Abyss); c.Ellipse(new(m, m), r - 6, r - 6, (u, v) => { double s = u * .7 + v; return Rgba.Lerp(Abyss, s is > -.5 and < -.28 or > -.16 and < -.08 ? C("9AD0E8") : C("2C4C9A"), tone * (1 - .3 * v)); }); });
    static void Dots(PixelCanvas t, int y, int step, Func<int, Rgba> q) { for (int x = step / 2; x < W; x += step) { bool w = !Inner(x); foreach (var (a, b) in new[] { (0, 0), (1, 0), (2, 0), (3, 0), (0, 1), (1, 1), (2, 1), (3, 1), (0, 2), (1, 2), (2, 2), (3, 2) }) t.Px[Wy(y + b) * W + x + a] = Rgba.Lerp(q(x), Abyss, w ? 0 : .25); } }
    static readonly Action<PixelCanvas, int>[] DubBits = {
        (c, _) => c.Poly(new Pt[] { new(6, 12), new(40, 8), new(27, 42) }, (x, y) => Neon.Wrap(x + y, 24) < 8 ? Pearl : C("5E8CD0")), (c, _) => Kit.Cone(c, 24, 24, 18, Shell[2..], Ultra), (c, _) => { c.Limb(new(8, 38), new(38, 12), 4, 4, Gold[3]); c.Limb(new(9, 36), new(37, 11), 1.5, 1.5, Gold[6]); c.Ellipse(new(39, 11), 6, 6, Gold[5]); },
        (c, _) => Feather(c, new(12, 42), 35, 38, 15, .95), (c, _) => { c.Rect(9, 9, 30, 30, Shell[4]); c.Rect(9, 9, 30, 2, Aqua); for (int k = 0; k < 9; k++) c.Rect(13 + k % 3 * 9, 14 + k / 3 * 8, 5, 5, k % 2 == 0 ? Emerald : Violet[5]); }, (c, _) => c.Poly(new Pt[] { new(22, 4), new(37, 25), new(23, 45), new(12, 23) }, (x, y) => x < 23 ? C("CFF4F0") : Dub.Teal[5]) };

    /// <summary>A throat of mirrors and speaker cones. It goes dark above and glitters below.</summary>
    static Plan DubDrop() => new("dub_drop", "dub_blackout", "dub_mirrors", () =>
    {
        var t = Fill((x, y) => Inner(x) ? Scales(x, y, 60, Violet, .24, 4) : Scales(x, y, 45, Dub.Teal, .36, 5));
        for (int s = 0; s < 4; s++) { int y = s * 180 + 98; bool cone = s % 2 == 0; if (cone) Speaker(t, Mid, y, 74, .4, .8, s == 0 ? Aqua : Ultra, .5); else Stamp(t, Mirror(66, .62), Mid - 72, y - 72); foreach (int g in new[] { -1, 1 }) if (cone) Stamp(t, Mirror(46, .8), Mid + g * 186 - 52, y - 52); else Speaker(t, Mid + g * 186, y, 54, .4, .9, s == 1 ? Emerald : Aqua, .6); }
        Hush(t, C("090818"), .3); Corner(t, Abyss, Gold[5]);
        for (int s = 0; s < 4; s++) { int y = s * 180 - 10; Floor(t, y, 28, (x, j) => Rail(x, j, 28, !Inner(x), Shell), Abyss); var hue = new[] { Ultra, Aqua, Emerald, Aqua }[s]; Dots(t, y + 13, 20, _ => hue); Shine(t, Mid, y + 14, 420, 40, hue, .24); }
        for (int s = 0; s < 4; s++) foreach (int x in new[] { 96, 864 }) { if (s % 2 == 0) Stamp(t, Mirror(50, 1), x - 56, s * 180 + 98 - 56); else Speaker(t, x, s * 180 + 98, 56, .4, 1.1, Ultra, .8); } return t;
    }, new((x, d, v) => d < 9 ? Pick(Shell, .4, x, d, .2) : d < 12 ? Gold[3] : Pick(Shell, .24 + (Neon.Wrap(x, 64) < 2 ? -.2 : 0), x, d, .2), Lip, C("6A4AD0"), .4, 14, 71, c => { Cables(c, 14, true, Dub.Teal[4], Gold[3]); foreach (int g in new[] { -1, 1 }) Shard(c, Mid + g * 248, 44, 80, 24, g * -26, (x, y) => Pick(Shell, .4, x, y, .2), Lip); }),
       new((x, d, v) => v > .72 ? Gold[4] : v > .6 ? Gold[2] : Scales(x, d, 24, Violet, .34, 8), Gold[6], C("4F8CE0"), .4, 8, 72, c => { for (int k = 0; k < 11; k++) { int x = 170 + k * 62; if (Math.Abs(x - Mid) < 70) continue; int y = 84 + (int)(44 * Math.Pow(Math.Abs(x - Mid) / 300.0, 2)); int n = 1 + k % 3; for (int i = 0; i < n; i++) c.Poly(new Pt[] { new(x, y + i * 14), new(x + 5, y + 7 + i * 14), new(x, y + 15 + i * 14), new(x - 5, y + 7 + i * 14) }, (a, b) => a < x ? Pearl : C("5E8CD0")); } }), DubBits, (c, f, t) =>
    {   // dance floor tiles over the speakers that carried them
        foreach (var (x, dx, len) in new[] { (50, 10, 44), (106, -12, 64), (170, 8, 50), (228, -6, 66), (290, 12, 56), (340, -8, 40) }) Rod(c, x, 74, dx, len, x % 4 == 0 ? Gold[3] : Dub.Teal[4], 1.8);
        foreach (var (x, q) in new[] { (96, Aqua), (192, Ultra), (288, Emerald) }) { c.Rect(x - 38, 62, 76, 46, Abyss); c.Rect(x - 36, 62, 72, 44, Shell[3]); c.Rect(x - 36, 104, 72, 2, Gold[3]); Speaker(c, x, 85, 18, f % 2 * .6, 1.1, q, f % 2 == 0 ? .9 : .45); }
        Raft(c, 21, 7, 7, Lip, (x, j, v) => { int a = Neon.Wrap(x - 16, 44), k = (x - 16) / 44; if (a < 2 || j is > 15 and < 18) return Abyss; if (j >= 18) return Gold[3]; bool on = (k + f) % 4 == 0; var q = k % 3 == 0 ? Aqua : k % 3 == 1 ? Ultra : Emerald; return j < 4 ? Shell[6] : Rgba.Lerp(q, Shell[2], on ? .3 : .78); });
        foreach (var (x, y) in new[] { (94, 137), (222, 139) }) if (f % 2 == x / 94 % 2) { c.Ellipse(new(x, y), 5, 5, Aqua); c.Ellipse(new(x, y), 2.5, 2.5, Pearl); } Crumbs(c, t, 7, (k, q) => k % 3 == 0 ? Aqua : k % 3 == 1 ? Shell[6] : Gold[4]);
    });

    /// <summary>A tower of speakers: cabinet on cabinet, one bass note in all of them.</summary>
    static Plan DubRise() => new("dub_rise", "dub_festival", "dub_mirrors", () =>
    {
        var t = Fill((x, y) => { if (!Inner(x)) return Scales(x, y, 45, x / 45 % 2 == 0 ? Dub.Teal : Violet, .4, 5); int s = y / 240; int cell = s % 3 == 1 ? 300 : 200, a = Neon.Wrap(x - 180, cell); return a < 4 ? Abyss : a < 7 ? Shell[4] : a > cell - 4 ? Shell[1] : Pick(Shell, .25 + (Neon.Wrap(x, 12) < 2 && Neon.Wrap(y, 12) < 2 ? -.12 : 0), x, y, .2); });
        var ring = new[] { Aqua, Emerald, Ultra }; for (int s = 0; s < 3; s++) { int y = s * 240 + 124; if (s == 1) foreach (int g in new[] { -1, 1 }) { Speaker(t, Mid + g * 150, y, 92, 1, .9, ring[s], .7); foreach (int k in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) t.Ellipse(new(Mid + g * 150 + k * 126, y + j * 84), 6, 6, Gold[3]); } else foreach (int g in new[] { -1, 0, 1 }) { Speaker(t, Mid + g * 200, y + 18, 72, 1, .9, ring[s], .7); t.Rect(Mid + g * 200 - 66, y - 88, 132, 18, Abyss); for (int k = 0; k < 9; k++) t.Rect(Mid + g * 200 - 62 + k * 14, y - 84, 10, 10, Rgba.Lerp(k < 5 ? ring[s] : k < 7 ? Amber : Shell[3], Abyss, .3)); } }
        Hush(t, C("090818"), .3); Corner(t, Abyss, Gold[5], 40); for (int s = 0; s < 3; s++) { int y = s * 240 - 11; Floor(t, y, 30, (x, j) => Rail(x, j, 30, !Inner(x), Shell), Abyss); Dots(t, y + 14, 24, x => (x / 24) % 3 == 0 ? Amber : ring[(s + 2) % 3]); Shine(t, Mid, y + 15, 420, 42, ring[(s + 2) % 3], .26); }
        for (int s = 0; s < 6; s++) foreach (int g in new[] { -1, 1 }) { double x = Mid + g * 316; Petal(t, new(x, s * 120 + 100), g < 0 ? -60 : 60, 86, 40, s % 2 == 0 ? Dub.Teal : Violet, .7, s, s % 2 == 0 ? Emerald : Ultra); } return t;
    }, new((x, d, v) => d < 9 ? Pick(Shell, .42, x, d, .2) : d < 12 ? Gold[4] : Pick(Shell, .24 + (Neon.Wrap(x, 64) < 2 ? -.2 : 0), x, d, .2), Lip, C("3FC8B8"), .4, 14, 81, c => { Cables(c, 19, true, Dub.Teal[4], Gold[3]); foreach (int g in new[] { -1, 1 }) Shard(c, Mid + g * 250, 44, 84, 24, g * -28, (x, y) => Pick(Shell, .42, x, y, .2), Lip); }),
       new((x, d, v) => v > .72 ? Gold[4] : v > .6 ? Gold[2] : Scales(x, d, 24, Violet, .34, 8), Gold[6], C("4F8CE0"), .4, 8, 82), DubBits, (c, f, t) =>
    {   // top cabinet of the tower, riding on its own sound
        const double cx = VW / 2.0; double push = new[] { 1, .5, .1, .6 }[f]; for (int k = 0; k < 3; k++) { double a = Frac(t + k / 3.0), y = Deck + 72 + a * 36, rx = 96 + a * 70; for (int x = (int)(cx - rx); x < cx + rx; x++) { double u = (x + .5 - cx) / rx, yy = y + (1 - Math.Sqrt(Math.Max(0, 1 - u * u))) * -14; var q = Rgba.Lerp(k == 1 ? Ultra : Aqua, Pearl, .3 * (1 - a)).WithAlpha((byte)(230 * (1 - a) * (1 - a * .3))); c.Rect(x, (int)yy, 1, 4 - (int)(a * 3), q); } }
        c.Shade(16, Deck, VW - 17, Deck + 71, (x, y) => { int j = y - Deck, e = Math.Min(x - 16, VW - 17 - x); if (j < 2) return j == 0 ? Gold[7] : Gold[6]; if (e < 0 || j - 60 > e) return Rgba.Clear; if (e < 4 || j is < 6 or > 66) return e < 1 || j > 69 ? Abyss : j < 6 ? Gold[4] : Gold[3]; return Pick(Shell, .42 - j * .002, x, y, .2); });
        foreach (int g in new[] { -1, 0, 1 }) Speaker(c, cx + g * 100, Deck + 37, 28, push, 1.15, g == 0 ? Aqua : Ultra, .9); foreach (int g in new[] { -1, 1 }) for (int k = 0; k < 4; k++) c.Rect((int)cx + g * 50 - 5, Deck + 54 - k * 12, 10, 8, k < 1 + push * 3 ? (k == 3 ? Amber : Emerald) : Shell[1]);
    });
}

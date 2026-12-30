using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>The portraits of Headliner. The shared bust gives face and hat; coat, feathers, star glasses and plume are laid over it here, so Portraits.cs does not need to know this outfit.</summary>
public static partial class Portraits
{
    /// <summary>All three sizes, and one enlarged sheet to look at.</summary>
    public static void SaveHeadliner(string art, string prev)
    {
        FunkyLook l = FunkyLook.Headliner; string at = Path.Combine(art, "Portraits"); var (big, mid, small) = (GalaBust(l), GalaHead(l, false), GalaHead(l, true));
        big.SavePng(Path.Combine(at, "funky_headliner.png")); mid.SavePng(Path.Combine(at, "funky_headliner_48.png")); small.SavePng(Path.Combine(at, "funky_headliner_32.png"));
        var o = new PixelCanvas(176, 192); o.Rect(0, 0, 176, 96, CorePalette.Midnight); o.Rect(0, 96, 176, 96, Rgba.Hex("14131A")); foreach (int y in new[] { 0, 96 }) { o.Blit(big, 0, y); o.Blit(mid, 96, y + 24); o.Blit(small, 144, y + 32); } o.Upscale(6).SavePng(Path.Combine(prev, "funky_headliner_portraits_6x.png"));
    }
    static Pt[] StarPts(double x, double y, double rx, double ry, double inner, double deg = 0) { var q = new Pt[10]; for (int i = 0; i < 10; i++) { Pt d = Dir(-90 + deg + i * 36, i % 2 == 0 ? 1 : inner); q[i] = new(x + d.X * rx, y + d.Y * ry); } return q; }
    /// <summary>One star-shaped pane: gold rim, pink glass that gets lighter downwards, a pale glint.</summary>
    static void StarLens(Bust b, FunkyLook L, double x, double y, double rx, double ry, double deg)
    {
        b.F.Add(Mat.Gold, Ink, t => { t.Shape(StarPts(x, y, rx, ry, .56, deg)).Form(Gold, 1, 1); t.C.Poly(StarPts(x, y, rx - 2.6, ry - 2.6, .58, deg), (_, py) => py > y + ry * .34 ? L.LensLowest : py > y + ry * .02 ? L.LensLow : L.Lens); });
        b.Line(White, x - rx * .42, y + ry * .08, x - rx * .06, y - ry * .4).Line(White, x - rx * .42 + 1, y + ry * .08, x - rx * .06 + 1, y - ry * .4).Line(L.LensGlint, x - rx * .1, y + ry * .16, x + rx * .16, y - ry * .2);
    }
    static PixelCanvas GalaBust(FunkyLook L)
    {
        var b = new Bust(); Ramp f = L.Feather, o = Ramp.Of("5A0A3C", "C81480", "FF3CA4", "FF8CCB", "FFE0F4");
        // plume behind the hat: locks along a curve that falls over backwards
        var spine = Curve(new Pt[] { new(33, 20), new(28, 13), new(20, 10), new(12, 13), new(9, 21) }, 8);
        b.F.Add(Mat.Hair, Ink, t =>
        {
            for (int i = 3; i < spine.Count - 1; i += 3) { Pt u = spine[i + 1] - spine[i - 1]; u *= 1 / Math.Max(.01, u.Length); Pt n = new(-u.Y, u.X); double len = 4.5 + 2.5 * Math.Sin((double)i / spine.Count * Math.PI); foreach (int s in new[] { -1, 1 }) t.Ribbon(new[] { spine[i], spine[i] + n * (s * len * .7) + u * len * .3, spine[i] + n * (s * len) + u * len }, 2, 2.2, .5); }
            t.Ribbon(new[] { spine[0], spine[8], spine[16], spine[24], spine[^1] }, 2, 3.4, 4.2, 4, 1.6).Form(o, 2, 2, 1); t.Stroke(o.Hi, spine.Skip(3).ToArray());
        });
        Unline(Funky(L), b.F.C);
        // white coat over black sequins, pink satin lapels with a gold edge
        b.Hard(L.Shirt, 1, 2, 0, 40, 82, 56, 84, 70, 80, 68, 97, 44, 97); foreach (var (x, y, k) in new[] { (50, 90, L.CheckLit), (55, 95, L.Shirt.Hi), (59, 90, L.Patch), (63, 94, L.CheckLit), (52, 95, L.Patch), (62, 87, L.Shirt.Hi), (47, 88, L.Shirt.Hi) }) b.Dots(k, x, y);
        b.Hard(L.Haori, 3, 3, 1, 10, 97, 13, 86, 23, 78, 36, 72, 44, 78, 54, 97).Hard(L.HaoriFar, 1, 3, 0, 62, 97, 66, 78, 74, 74, 82, 82, 86, 97);
        b.Hard(L.Lining, 2, 2, 1, 36, 71, 43, 72, 57, 97, 46, 97, 44, 90, 38, 89).Line(Gold.Mid, 36, 73, 39, 88, 45, 89, 47, 97).Hard(L.Lining, 0, 2, 0, 67, 74, 73, 74, 73, 86, 69, 87, 67, 97, 61, 97).Line(Gold.Dark, 73, 75, 73, 86);
        // feathers over both shoulders, the lowest first
        void Lock(double x, double y, double u, double v, double w, bool far) => b.F.Add(Mat.Hair, f.Line, t => { Pt a = new(x, y), e = new(u, v), m = Mix(a, e, .55) + new Pt(0, -1.6); t.Ribbon(new[] { a, m, e }, w * .7, w, .5).Form(far ? new Ramp(f.Line, f.Line, f.Dark, f.Mid, f.Light) : f, 2, 2, 1); t.Stroke(far ? f.Dark : White, a, m); t.Stroke(f.Dark, Mix(m, e, .5), e); });
        foreach (var (x, y, u, v) in new[] { (74.0, 80.0, 86.0, 96.0), (75, 78, 93, 90), (74, 75, 93, 81) }) Lock(x, y, u, v, 4, true);
        foreach (var (x, y, u, v) in new[] { (33.0, 80.0, 28.0, 97.0), (30, 79, 17, 97), (28, 77, 7, 94), (27, 74, 2, 86), (29, 71, 5, 77) }) Lock(x, y, u, v, 4.8, false);
        // a gold star on the chest
        b.Line(Gold.Mid, 46, 77, 52, 84, 57, 87).Line(Gold.Dark, 69, 77, 63, 84, 58, 87); b.F.Add(Mat.Gold, Ink, t => { t.Shape(StarPts(57.5, 89, 6.6, 6.6, .46)).Form(Gold, 2, 1, 1); });
        // the round glasses come off: skin over both rims, then the stars
        Ramp skin = FunkyLook.Skin; b.Flat(skin.Mid, 42, 43, 49, 40, 60, 41, 66, 39, 72, 38, 77, 42, 78, 50, 74, 55, 65, 53, 58, 58, 47, 58, 41, 52);
        b.Flat(FunkyLook.Fur.Dark, 41, 39, 58, 40, 60, 43, 41, 43).Flat(FunkyLook.Fur.Dark, 64, 38, 70, 37, 77, 39, 77, 41, 65, 41).Line(Gold.Dark, 32, 49, 42, 48).Line(Gold.Mid, 32, 48, 42, 47);
        StarLens(b, L, 71.5, 48, 9.6, 9.6, 4); StarLens(b, L, 51, 50, 12.6, 11.6, -4); b.Line(Gold.Mid, 61, 48, 64, 47).Line(Gold.Light, 61, 47, 64, 46);
        // brim again over the tips of the stars, gold band, a pink star on it
        b.Line(FunkyLook.Fur.Line, 42, 37, 76, 41);
        b.Flat(Gold.Mid, 26, 14, 37, 14, 50, 16, 64, 15, 74, 23, 60, 28, 44, 27, 30, 25, 18, 21).Bend(Gold.Hi, 26, 15, 37, 15, 50, 17, 64, 16).Bend(Gold.Dark, 19, 22, 30, 25, 44, 27, 60, 28, 73, 23).Bend(L.Accent, 3, 29, 12, 31, 26, 33, 46, 36, 66, 39, 84, 41, 93, 40);
        b.F.Add(Mat.Metal, L.Lining.Line, t => { t.Shape(StarPts(52, 21.6, 6.4, 6, .46)).Form(L.Lining, 1, 1, 1); t.Dot(new Pt(51, 21), White); });
        return b.Done(L.Rim);
    }

    /// <summary>The plume of the small heads: a hook behind the cone with a few loose locks, sized for the free corner beside the hat.</summary>
    static void SmallPlume(Fig g, bool small)
    {
        double z = small ? 32 / 48.0 : 1; Pt P(double x, double y) => new(x * z, y * z); Ramp o = Ramp.Of("5A0A3C", "C81480", "FF3CA4", "FF8CCB", "FFE0F4");
        g.Add(Mat.Hair, Ink, t =>
        {
            foreach (var (x, y, u, v) in new[] { (14.0, 6.0, 16.0, 2.0), (10, 6, 9, 2), (7, 8, 3, 5), (6, 11, 2, 12), (7, 12, 6, 17), (10, 10, 11, 14) }) t.Ribbon(new[] { P(x, y), P(u, v) }, 1.8 * z, .5);
            t.Ribbon(new[] { P(18, 11), P(14, 6.4), P(9, 7), P(6.4, 12) }, 1.6 * z, 2.4 * z, 2.6 * z, 1.2 * z).Form(o, 1, 1); t.Stroke(o.Hi, P(16, 8), P(13, 6), P(9, 6.6), P(7, 10));
        });
    }
    static PixelCanvas GalaHead(FunkyLook L, bool small)
    {
        int n = small ? 32 : 48; var g = new Fig(n, n); SmallPlume(g, small); Unline(HeadStudy(L, small), g.C); Ramp f = L.Feather; Rgba p = L.Lens, d = Rgba.Hex("C80E78"), w = White;
        void Put(int x0, int y0, params string[] rows) { for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (rows[y][x] != '.') g.C.Set(x0 + x, y0 + y, rows[y][x] switch { 'p' => p, 'P' => d, 'w' => w, 'S' => FunkyLook.Skin.Light, 'D' => FunkyLook.Fur.Dark, 'k' => Ink, _ => Gold.Mid }); }
        if (small)
        {
            Put(12, 17, "DDDSSSDDDD", "SSSSSSSSSS", "SSSSSSSSSS", "SSSSSSSSSS", ".SSSSSSSSS"); Put(10, 18, "gg"); Put(18, 18, "g");
            Put(11, 16, "...p...", "..ppp..", "ppwpppp", ".pwppP.", ".ppppP.", "pp...PP"); Put(18, 17, "..p..", "pwppP", ".ppP.", "pp.PP");
        }
        else
        {
            Put(16, 26, "DDDDDDDDDSSSDDDDDDD.", "SSSSSSSSSSSSSSSSSSSS", "SSSSSSSSSSSSSSSSSSSS", "SSSSSSSSSSSSSSSSSSSS", "SSSSSSSSSSSSSSSSSSSS", "SSSSSSSSSSSSSSSSSSSS", "SSSSSSSSSSSSSSSSSSS.", ".SSSSSSSSSSSSSSSSS.."); Put(12, 27, "ggggg"); Put(26, 27, "gg");
            Put(14, 24, "......p......", ".....ppp.....", ".....ppp.....", "ppppwwppppppP", ".pppwwpppppP.", "..pwwpppppP..", "...pppppPP...", "..ppppppppP..", "..pppPPpppP..", ".pp.......PP."); Put(27, 25, "....p....", "...ppp...", "pppwpppPP", ".pwwpppP.", "..wppPP..", ".ppppppP.", ".pp...PP.");
        }
        // feathers close the picture at the bottom
        var tips = small ? new[] { (11.0, 26.0, 4.0, 25.6), (11, 27, 5, 29.4), (14, 27, 11, 31), (20, 26, 26, 27), (20, 27, 24, 30), (17, 27, 17, 31) } : new[] { (14.0, 42.0, 5.0, 40.0), (15, 43, 7, 47), (20, 44, 15, 48), (32, 42, 41, 42), (31, 43, 38, 47), (26, 44, 27, 48) };
        foreach (var (x, y, u, v) in tips) g.Add(Mat.Hair, f.Line, t => { Pt a = new(x, y), e = new(u, v); t.Ribbon(new[] { a, Mix(a, e, .55), e }, small ? 1.5 : 2.2, small ? 1.9 : 2.8, .5).Form(f, 1, 1); });
        g.Finish(Ink); return g.C;
    }
}

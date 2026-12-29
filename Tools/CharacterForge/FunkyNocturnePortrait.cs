using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>The portraits of Nocturne. The shared bust gives face, glasses and hat; coat, scarf, strand and feather are laid over it here, so Portraits.cs does not need to know this outfit.</summary>
public static partial class Portraits
{
    /// <summary>All three sizes, and one enlarged sheet to look at.</summary>
    public static void SaveNocturne(string art, string prev)
    {
        FunkyLook l = FunkyLook.Nocturne; string at = Path.Combine(art, "Portraits"); var (big, mid, small) = (NightBust(l), NightHead(l, false), NightHead(l, true));
        big.SavePng(Path.Combine(at, "funky_nocturne.png")); mid.SavePng(Path.Combine(at, "funky_nocturne_48.png")); small.SavePng(Path.Combine(at, "funky_nocturne_32.png"));
        var o = new PixelCanvas(176, 192); o.Rect(0, 0, 176, 96, CorePalette.Midnight); o.Rect(0, 96, 176, 96, Rgba.Hex("14131A")); foreach (int y in new[] { 0, 96 }) { o.Blit(big, 0, y); o.Blit(mid, 96, y + 24); o.Blit(small, 144, y + 32); } o.Upscale(6).SavePng(Path.Combine(prev, "funky_nocturne_portraits_6x.png"));
    }
    /// <summary>Takes the outline off a finished picture, so more can be drawn on it and outlined again.</summary>
    static void Unline(PixelCanvas from, PixelCanvas to)
    {
        for (int y = 0; y < from.Height; y++) for (int x = 0; x < from.Width; x++) if (from.Get(x, y).A > 0 && !(from.Get(x, y) == Ink && (Open(x - 1, y) || Open(x + 1, y) || Open(x, y - 1) || Open(x, y + 1)))) to.Set(x, y, from.Get(x, y));
        bool Open(int x, int y) => from.Inside(x, y) && from.Get(x, y).A == 0;
    }
    /// <summary>A long feather along a curve, with a quill and two splits.</summary>
    static void LongFeather(Fig f, Ramp r, double w, params Pt[] q) => f.Add(Mat.Hair, Ink, t =>
    {
        t.Ribbon(q, w * .25, w, w * 1.05, .3).Form(r, 1, 2, 1); t.Stroke(r.Hi, q); foreach (double k in new[] { .5, .74 }) { var c = Curve(q, 10); int i = (int)(k * (c.Count - 1)); Pt u = c[i] - c[i - 1]; u *= 1 / Math.Max(.01, u.Length); Pt n = new(u.Y, -u.X); t.Cut(new[] { c[i] - n * w * .4, c[i] - n * w * 1.5 + u * w * .5, c[i] - n * w * 1.5 + u * w * 1.1 }); }
    });

    static PixelCanvas NightBust(FunkyLook L)
    {
        var b = new Bust(); Ramp s = L.Scarf, vane = Ramp.Of("150F24", "4A3490", "8A6CE8", "C4B2FF", "FFFFFF");
        LongFeather(b.F, vane, 5, new(33, 22), new(24, 12), new(13, 6), new(2, 9)); // behind the hat
        Unline(Funky(L), b.F.C);
        // coat: shoulders of overlapping feathers, an open lapel with plum
        b.Hard(L.Haori, 3, 3, 1, 8, 97, 12, 85, 23, 77, 36, 74, 48, 78, 58, 97).Hard(L.HaoriFar, 1, 3, 0, 57, 97, 64, 76, 74, 74, 83, 82, 88, 97);
        foreach (var (x, y, u, v) in new[] { (24.0, 80.0, 10.0, 92.0), (30, 80, 17, 96), (36, 80, 25, 98), (76, 79, 88, 93), (70, 80, 81, 98) }) b.F.Add(Mat.Cloth, L.Haori.Line, t => { Pt a = new(x, y), e = new(u, v); t.Ribbon(new[] { a, Mix(a, e, .5), e }, 2, 4.4, .6).Form(L.Haori, 2, 1, 1); t.Stroke(L.Haori.Dark, a, e); });
        b.Hard(L.Lining, 2, 2, 0, 38, 82, 46, 80, 57, 97, 47, 97).Line(L.Lining.Hi, 39, 82, 48, 97).Hard(L.Lining, 0, 2, 0, 66, 80, 72, 82, 68, 97, 63, 97);
        b.Flat(FunkyLook.Fur.Dark, 33, 67, 46, 70, 44, 80, 34, 77).Flat(FunkyLook.Fur.Dark, 63, 71, 72, 69, 72, 76, 63, 79); // no beads under it
        // scarf in three folds, up to the jaw, one torn end over the shoulder
        b.F.Add(Mat.Cloth, s.Line, t => { t.Shape(new Pt[] { new(33, 72), new(20, 80), new(9, 93), new(13, 93), new(12, 97), new(18, 94), new(19, 97), new(25, 92), new(38, 82) }).Form(s, 2, 2, 1); t.Stroke(s.Dark, new Pt(31, 77), new Pt(16, 92)); t.Stroke(s.Dark, new Pt(34, 80), new Pt(21, 93)); });
        b.Soft(s, 2, 3, 1, 31, 76, 40, 82, 56, 86, 70, 81, 76, 73, 78, 80, 72, 89, 56, 94, 40, 90, 31, 84);
        b.Soft(s, 3, 3, 1, 27, 66, 34, 71, 46, 77, 58, 78, 70, 74, 77, 68, 80, 74, 75, 82, 58, 87, 42, 84, 30, 77);
        b.Bend(s.Dark, 31, 73, 42, 80, 57, 82, 73, 77).Bend(s.Dark, 36, 84, 46, 88, 58, 90, 70, 86).Bend(s.Hi, 31, 70, 40, 76, 50, 79).Bend(s.Light, 40, 87, 48, 90, 56, 91);
        // silver moon that holds it
        b.F.Add(Mat.Gold, Ink, t => { t.Disc(new Pt(61, 86), 5, 5); var cut = new List<Pt>(); for (int i = 0; i < 16; i++) cut.Add(new Pt(63.4, 84.4) + Dir(i * 22.5, 3.9)); t.Cut(cut); t.Form(Ramp.Of("14161E", "8A92A6", "C8C4DA", "F1EAFF", "FFFFFF"), 1, 1, 1); });
        // the strand: from under the brim across the near lens down to the cheek
        Ramp fur = Ramp.Of("1A0A10", "5E1F2C", "8E3644", "B8605E", "E0907E");
        b.F.Add(Mat.Fur, fur.Line, t => { t.Ribbon(new Pt[] { new(62, 37), new(53, 42), new(46, 50), new(44, 59), new(48, 67) }, 2.6, 2.5, 2.1, 1.6, .3).Form(fur, 1, 1, 0); t.Stroke(fur.Hi, new Pt(59, 38), new Pt(51, 43), new Pt(45, 51), new Pt(43, 58)); });
        b.F.Add(Mat.Fur, fur.Line, t => t.Ribbon(new Pt[] { new(56, 37), new(47, 42), new(41, 50), new(39, 57) }, 1.8, 1.6, 1.2, .3).Form(fur, 1, 1));
        // band of violet, pale edge
        b.Flat(L.Accent, 26, 14, 37, 14, 50, 16, 64, 15, 74, 23, 60, 28, 44, 27, 30, 25, 18, 21).Bend(L.AccentHi, 26, 15, 37, 15, 50, 17, 64, 16).Bend(L.AccentDark, 19, 22, 30, 25, 44, 27, 60, 28, 73, 23).Bend(Rgba.Hex("6B4C9F"), 3, 29, 12, 31, 26, 33, 46, 36, 66, 39, 84, 41, 93, 40);
        return b.Done(L.Rim);
    }

    static PixelCanvas NightHead(FunkyLook L, bool small)
    {
        int n = small ? 32 : 48; var g = new Fig(n, n); Unline(HeadStudy(L, small), g.C); double k = small ? .66 : 1; Pt P(double x, double y) => new(x * k, y * k); Rgba a = FunkyLook.Fur.Hi, c = FunkyLook.Fur.Mid;
        g.Add(Mat.Fur, FunkyLook.Fur.Line, t => t.Ribbon(new[] { P(28, 23), P(23, 26), P(19, 31), P(19.5, 37) }, 1.7 * k, 1.6 * k, 1.3 * k, .4).Form(new Ramp(FunkyLook.Fur.Line, c, FunkyLook.Fur.Light, a, a), 1, 1));
        // the scarf closes the picture at the bottom
        g.Add(Mat.Cloth, L.Scarf.Line, t => { t.Shape(small ? new Pt[] { new(6, 24), new(11, 27), new(18, 27), new(23, 24), new(25, 28), new(21, 31), new(9, 31), new(4, 28) } : new Pt[] { new(8, 40), new(16, 43.5), new(27, 43.5), new(36, 39), new(39, 44), new(34, 48), new(10, 48), new(5, 45) }).Form(L.Scarf, 1, 1, 1); });
        g.Finish(Ink); return g.C;
    }
}

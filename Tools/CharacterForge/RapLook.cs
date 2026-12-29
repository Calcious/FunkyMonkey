using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum RapFace { Cool, Shut, Talk, Shout, Wide, Laugh, Puff, Back }

/// <summary>MC Bamboo's colors and the pixel drawings that must be exact: his head and nothing else.</summary>
public static class RapLook
{
    public static readonly Rgba Ink = CorePalette.Ink, Night = Rgba.Hex("14110F"), Concrete = Rgba.Hex("3B404B"), Fog = Rgba.Hex("7D8796"), Green = Rgba.Hex("7FB03A"), Lime = Rgba.Hex("B6E34A"), Jade = Rgba.Hex("2F7D4F"),
        GoldC = Rgba.Hex("F2B63C"), BrassC = Rgba.Hex("B07A24"), Cream = Rgba.Hex("FFF3D6"), Sky = Rgba.Hex("4FB8F0"), Tang = Rgba.Hex("FF8A3D"), White = Rgba.Hex("FFFFFF");
    public static readonly Ramp Fur = Ramp.Of("3A3034", "B7A9A2", "F1E3C9", "FFF8E6", "FFFFFF");
    public static readonly Ramp Coal = Ramp.Of("0A0C12", "191B24", "2B2E3A", "474C5E", "76809A");
    public static readonly Ramp CoalFar = Ramp.Of("0A0C12", "12141B", "20222C", "33374A", "4C5468");
    public static readonly Ramp Coat = Ramp.Of("08090D", "17161B", "26252D", "3B3A47", "5A5B6E");
    public static readonly Ramp CoatFar = Ramp.Of("08090D", "100F14", "1B1A21", "2A2933", "3B3A47");
    public static readonly Ramp Pants = Ramp.Of("0B0908", "1E1A1C", "322B2B", "4C4138", "6E5C42");
    public static readonly Ramp PantsFar = Ramp.Of("0B0908", "151214", "231E20", "352D2A", "4C4138");
    public static readonly Ramp Gold = Ramp.Of("4A2C12", "B07A24", "F2B63C", "FFD978", "FFF3D6");
    public static readonly Ramp Brass = Ramp.Of("2E1C10", "6E4818", "B07A24", "D99A30", "F2B63C");
    public static readonly Ramp Cane = Ramp.Of("16260F", "3F6A22", "7FB03A", "B6E34A", "E8F8A0");
    public static readonly Ramp CaneFar = Ramp.Of("101C10", "234A26", "3F6A22", "5F8A2E", "7FB03A");
    public static readonly Ramp Mesh = Ramp.Of("20242C", "56606E", "98A2B0", "D8DDE0", "FFFFFF");
    public static readonly Ramp Wood = Ramp.Of("1E1210", "4E3020", "8A5A34", "BC8850", "E4BC80");
    public static readonly Rgba Pad = Rgba.Hex("B88C80"), PadD = Rgba.Hex("7E5A58"), Mouth = Rgba.Hex("6E1E2A"), Tongue = Rgba.Hex("D86A62");

    /// <summary>The neck in the head drawing.</summary>
    public static readonly Pt NeckAt = new(28, 45);
    static readonly Dictionary<RapFace, Stamp> heads = Enum.GetValues<RapFace>().ToDictionary(f => f, f => new Stamp(NeckAt, MakeHead(f)));
    public static Stamp Head(RapFace f) => heads[f];

    static PixelCanvas MakeHead(RapFace f)
    {
        var g = new Fig(58, 54); bool back = f == RapFace.Back; var c = g.C;
        void Ear(double x, double y, double r, Ramp k) => g.Add(Mat.Hair, k.Line, t => { t.Disc(new(x, y), r, r).Form(k, 2, 3, 1); if (!back) { t.C.Ellipse(new(x + 1, y + 1.5), r * .52, r * .55, k.Dark); } });
        Ear(43.5, 12.5, 7, back ? Coal : CoalFar); Ear(12.5, 12.5, 7.8, Coal);
        g.Add(Mat.Fur, Fur.Line, t =>
        {
            // wide, low, heavy in the cheeks, with a ragged cheek tuft at the back
            t.Shape(new Pt[] { new(6, 30), new(8, 20), new(16, 12), new(28, 9.5), new(40, 12), new(48, 20), new(51, 30), new(48, 39), new(38, 45), new(20, 45.5), new(9, 40) }, true);
            t.Shape(new Pt[] { new(8, 30), new(2.5, 36), new(7, 36.5), new(4.5, 41.5), new(11, 41), new(12, 45), new(20, 44) }); if (back) t.Shape(new Pt[] { new(49, 30), new(54.5, 36), new(50, 36.5), new(52, 41.5), new(46, 41), new(45, 45), new(36, 44) });
            t.Form(Fur, 3, 5, 1);
            foreach (var (x, y) in back ? new[] { (18, 34), (40, 34), (24, 39), (34, 39) } : new[] { (13, 33), (15, 39), (22, 42) }) { t.Stroke(Fur.Dark, new(x, y), new(x - 1, y + 2)); }
        });
        if (back) return c;
        // eye patches slope down and out: sleepy
        c.Ellipse(new(25, 27.5), 6, 8.2, Coal.Dark, 32); c.Ellipse(new(25.4, 26.6), 4.6, 6.6, Coal.Mid, 32); c.Ellipse(new(44, 26.5), 3.9, 6.8, Coal.Dark, -22);
        // muzzle
        bool open = f is RapFace.Talk or RapFace.Shout or RapFace.Laugh; double drop = f is RapFace.Shout or RapFace.Laugh ? 3 : f == RapFace.Talk ? 1.5 : 0;
        if (open) { c.Ellipse(new(38, 39 + drop * .6), 7 + drop * .5, 4 + drop, Fur.Dark); c.Ellipse(new(38.5, 38 + drop * .7), 6.2 + drop * .3, 2.6 + drop, Mouth); c.Ellipse(new(38, 40 + drop * 1.1), 3.6, 1.2 + drop * .35, Tongue); }
        c.Ellipse(new(39, 34.5), f == RapFace.Puff ? 10 : 9.6, 5.2, Fur.Dark); c.Ellipse(new(38.6, 34), 9.4, 4.8, Fur.Light); c.Ellipse(new(37, 32.6), 5, 2.2, White);
        c.Poly(new Pt[] { new(37, 29), new(45, 29), new(46, 30.5), new(43.5, 33.6), new(39.5, 33.6), new(36.6, 31) }, Ink); c.Rect(39, 30, 3, 1, Coal.Hi); c.Rect(41, 34, 1, 2, Ink);
        void Dots(Rgba q, params int[] v) { for (int i = 0; i < v.Length; i += 2) c.Set(v[i], v[i + 1], q); }
        if (open) Dots(Ink, 31, 36, 32, 37, 33, 37, 34, 38, 35, 38, 36, 38, 37, 38, 38, 37, 39, 37, 40, 36, 42, 36, 43, 37, 44, 37, 45, 37, 46, 36, 47, 35); // upper lip rides over the open mouth
        else if (f == RapFace.Puff) { c.Ellipse(new(42, 38), 2, 1.8, Ink); c.Set(42, 38, Mouth); }
        else if (f == RapFace.Wide) { c.Ellipse(new(41, 38.5), 2.6, 2.4, Ink); c.Ellipse(new(41, 39), 1.4, 1.2, Mouth); }
        // the smile lives in one corner: up at the front, flat at the back
        else Dots(Ink, 36, 37, 37, 38, 38, 38, 39, 38, 40, 38, 41, 37, 42, 37, 43, 38, 44, 38, 45, 38, 46, 37, 47, 36, 48, 35, 49, 34, 49, 33, 48, 32);
        if (f is RapFace.Cool or RapFace.Talk or RapFace.Shout or RapFace.Puff)
        {
            // half shut: heavy lid, a slit of white, the pupil hanging from the lid
            c.Rect(22, 25, 6, 2, Coal.Light); c.Rect(23, 24, 4, 1, Coal.Light); c.Rect(21, 27, 8, 1, Ink); c.Rect(22, 28, 7, 2, White); c.Set(28, 29, Fur.Dark); c.Rect(23, 30, 5, 1, Fur.Dark); c.Rect(25, 28, 3, 2, Ink); c.Set(25, 28, BrassC);
            c.Rect(42, 24, 4, 2, Coal.Light); c.Rect(41, 26, 6, 1, Ink); c.Rect(42, 27, 4, 2, White); c.Rect(44, 27, 2, 2, Ink); c.Rect(42, 29, 3, 1, Fur.Dark);
        }
        else if (f == RapFace.Shut) { Dots(Fur.Mid, 20, 28, 21, 29, 22, 30, 23, 30, 24, 30, 25, 30, 26, 30, 27, 29, 28, 28, 42, 28, 43, 29, 44, 29, 45, 29, 46, 28); c.Rect(22, 25, 6, 2, Coal.Light); c.Rect(42, 25, 4, 2, Coal.Light); }
        else if (f == RapFace.Laugh) Dots(Fur.Light, 20, 30, 21, 29, 22, 28, 23, 27, 24, 27, 25, 27, 26, 27, 27, 28, 28, 29, 28, 30, 21, 30, 22, 29, 27, 29, 41, 29, 42, 28, 43, 27, 44, 27, 45, 28, 46, 29);
        else { c.Ellipse(new(25, 27.5), 3.6, 3.8, White); c.Rect(25, 27, 2, 2, Ink); c.Ellipse(new(44, 26.5), 2.4, 3.2, White); c.Rect(44, 26, 2, 2, Ink); c.Rect(21, 19, 6, 1, Coal.Mid); }
        return c;
    }
}

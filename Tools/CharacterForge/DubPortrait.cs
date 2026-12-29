using ForgeCore;
using static CharacterForge.DubLook;
using static CharacterForge.Geo;
namespace CharacterForge;

public static partial class Portraits
{
    /// <summary>Bass Peacock, the same bird as the fight sprite: pearl mask, mirrored visor on the brow, five plumes with lights, high violet collar.</summary>
    internal static PixelCanvas Peacock()
    {
        var b = new Bust(); Ramp gold = DubLook.Gold; Rgba heart = Rgba.Hex("2A1478");
        for (int i = 0; i < 9; i++)
        {
            double a = -178 + i * 22; bool big = i % 2 == 0; Pt c = new(47, 62), u = Dir(a), n = Dir(a + 90), tip = c + u * (big ? 55 : 49), m = c + u * 38; if (tip.Y < 2) tip = tip with { Y = 2 }; Ramp r = big ? FeatherGreen : FeatherViolet;
            b.F.Add(Mat.Metal, r.Line, t => { t.Shape(new[] { c, m + n * 9, tip + n * 4, tip + u * 2, tip - n * 4, m - n * 9 }).Form(r, 2, 2, 1); for (int j = 12; j < 54; j += 4) { t.Stroke(r.Dark, c + u * j, c + u * (j + 7) + n * 8); t.Stroke(r.Dark, c + u * j, c + u * (j + 7) - n * 8); } t.Stroke(r.Hi, c + u * 14, c + u * 38); });
            Pt e = c + u * (big ? 45 : 40); b.Spot(gold.Mid, e.X, e.Y, 5.6, 5.6).Spot(FeatherGreen.Dark, e.X, e.Y, 4.5, 4.5).Spot(Aqua, e.X, e.Y, 3.5, 3.5).Spot(heart, e.X, e.Y, 1.9, 1.9).Dots(White, (int)e.X - 2, (int)e.Y - 2);
        }
        b.Hard(RobeFar, 0, 2, 0, 24, 97, 20, 62, 34, 68, 60, 66, 80, 57, 76, 97).Line(gold.Mid, 20, 63, 34, 69, 60, 67, 80, 58);
        b.Flat(RobeFar.Dark, 28, 62, 44, 62, 44, 74, 28, 74);
        b.Hard(Robe, 2, 3, 1, 4, 97, 10, 84, 24, 75, 46, 78, 50, 97).Hard(RobeFar, 1, 3, 0, 58, 97, 64, 78, 82, 80, 90, 97);
        b.Hard(Breast, 1, 3, 1, 36, 97, 38, 84, 48, 78, 62, 80, 68, 90, 68, 97); for (int y = 0; y < 4; y++) for (int x = 0; x < 6; x++) b.Dots(Breast.Hi, 41 + x * 5 + y % 2 * 2, 84 + y * 4).Dots(Breast.Dark, 40 + x * 5 + y % 2 * 2, 85 + y * 4, 41 + x * 5 + y % 2 * 2, 86 + y * 4, 42 + x * 5 + y % 2 * 2, 85 + y * 4);
        b.Tube(Body, [11, 10.5, 9.5, 11], 2, 4, 50, 86, 51, 74, 49, 62, 48, 50); for (int y = 0; y < 6; y++) for (int x = 0; x < 5; x++) b.Dots(x > 2 ? Emerald : Body.Light, 42 + x * 4 + y % 2 * 2, 61 + y * 4).Dots(Body.Dark, 42 + x * 4 + y % 2 * 2, 62 + y * 4, 43 + x * 4 + y % 2 * 2, 62 + y * 4);
        b.Hard(Robe, 1, 3, 1, 8, 97, 14, 80, 11, 58, 25, 64, 36, 76, 47, 97).Line(gold.Mid, 11, 59, 25, 65, 36, 77, 46, 97).Line(gold.Light, 11, 58, 25, 64); b.Line(Robe.Dark, 20, 70, 26, 97); for (int i = 0; i < 6; i++) b.Dots(Aqua, 16 + i * 4, 66 + i * 5);
        // five plumes, a light on every tip
        foreach (var (x, y, k) in new[] { (25, 14, 0), (34, 8, 1), (44, 5, 2), (54, 6, 3), (63, 11, 4) }) { b.Line(FeatherTeal.Light, 43 + k * 2, 28, x, y).Line(FeatherTeal.Dark, 44 + k * 2, 28, x + 1, y); b.Disc(k % 2 == 0 ? FeatherViolet : FeatherGreen, 1, 1, 0, x, y, 3.8, 3.8).Spot(Aqua, x, y, 1.7, 1.7).Dots(White, x - 1, y - 1); }
        b.Soft(Body, 3, 4, 2, 29, 46, 32, 32, 45, 24, 60, 26, 69, 35, 69, 48, 61, 59, 44, 62, 32, 57);
        b.Soft(Ramp.Of("2A2A4A", "B9A8E8", "E4DCFA", "FFFFFF", "FFFFFF"), 0, 2, 0, 36, 46, 47, 45, 50, 37, 60, 34, 69, 37, 69, 50, 61, 56, 50, 54);
        // eye: heavy violet lid, long lash
        b.Flat(White, 52, 43, 65, 42, 63, 48, 55, 49).Spot(gold.Mid, 60.5, 45, 2.8, 3).Spot(Ink, 61, 45, 1.3, 1.8).Dots(White, 60, 44).Flat(Robe.Mid, 49, 39, 58, 36, 67, 39, 66, 43, 52, 44).Line(Robe.Light, 51, 39, 58, 37).Line(Ink, 44, 41, 51, 44, 66, 43).Line(Ink, 44, 40, 51, 43).Line(Lilac, 55, 50, 63, 49);
        b.Hard(DubLook.Beak, 1, 2, 1, 66, 41, 74, 42, 84, 47, 91, 55, 90, 59, 83, 55, 66, 54).Line(Ink, 67, 51, 78, 51, 87, 55).Line(Ink, 73, 46, 76, 47).Hard(DubLook.Beak, 0, 1, 0, 65, 54, 80, 55, 78, 58, 66, 58);
        // the visor, pushed up where everybody can see it
        b.F.Add(Mat.Metal, Ink, t => { Pt[] v = { new(45, 27), new(63, 27), new(76, 36), new(75, 41), new(70, 41), new(60, 35), new(46, 34) }; t.C.Poly(v, (x, y) => { double d = y - 27 - Math.Max(0, x - 63) * .69; int g = (x + y) % 23; return d < 2 ? gold.Mid : g < 3 ? White : g is 5 ? Aqua : d < 4 ? Rgba.Hex("E4DCFF") : d < 6.5 ? Rgba.Hex("B4ACE2") : Ultra; }); });
        b.Line(gold.Mid, 45, 30, 31, 38).Line(gold.Dark, 45, 31, 31, 39);
        return b.Done(Body.Hi);
    }
}

using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>The pieces of the big portrait that only Golden Era wears.</summary>
public static partial class Portraits
{
    /// <summary>A gold hem with a stitched pattern, along a line.</summary>
    static void Hem(Bust b, FunkyLook L, bool far, params double[] v)
    {
        for (int i = 0; i + 3 < v.Length; i += 2)
        {
            Pt a = new(v[i], v[i + 1]), e = new(v[i + 2], v[i + 3]); Pt d = e - a; double len = d.Length; d *= 1 / len; Pt n = new(-d.Y, d.X);
            for (double s = 0; s < len; s += .5) for (double w = -2.5; w <= 2.5; w += .5) { Pt q = a + d * s + n * w; int x = (int)q.X, y = (int)q.Y; if (x is < 0 or > 95 || y is < 0 or > 95 || b.F.C.Get(x, y).A == 0) continue; bool diamond = Math.Abs(w) + Math.Abs(s % 7 - 3.5) < 2; b.F.C.Set(x, y, diamond ? L.Accent : Math.Abs(w) > 2 ? Gold.Dark : far ? Gold.Dark : w < 0 ? Gold.Light : Gold.Mid); }
        }
    }
    /// <summary>Hood behind the neck, brocade down both edges, split bamboo tied over the near shoulder.</summary>
    static void GoldenFront(Bust b, FunkyLook L)
    {
        // gold lining of the hood, seen as a crescent
        b.Hard(L.Haori, 3, 3, 1, 35, 60, 24, 63, 15, 71, 13, 80, 22, 84, 34, 80, 44, 78, 44, 66).Bend(Gold.Mid, 37, 63, 26, 66, 19, 73, 18, 79).Bend(Gold.Dark, 37, 64, 27, 67, 20, 74, 19, 79);
        b.Hard(L.HaoriFar, 1, 2, 0, 64, 68, 74, 69, 84, 76, 82, 82, 71, 78, 67, 97, 60, 97);
        b.Hard(L.Haori, 2, 2, 1, 33, 72, 43, 68, 56, 97, 38, 97); Hem(b, L, false, 41, 69, 53, 97); Hem(b, L, true, 69, 71, 64, 97);
        Ramp k = L.Plate;
        foreach (var q in new[] { new[] { 1.0, 97, 5, 90, 31, 88, 35, 97 }, new[] { 4.0, 91, 8, 83, 31, 81, 33, 90 }, new[] { 9.0, 85, 15, 76, 30, 74, 32, 83 } })
        {
            b.Hard(k, 2, 2, 1, q); double x = q[4] - 6, y = q[5] + 2; b.Line(k.Dark, q[2] + 5, q[3] + 1, q[2] + 3, q[3] + 6).Line(k.Line, q[2] + 6, q[3] + 1, q[2] + 4, q[3] + 6);
            b.Line(Gold.Dark, x + 2, y - 1, x + 2, y + 4).Line(Gold.Mid, x, y - 1, x, y + 4).Line(Gold.Light, x + 1, y - 1, x + 1, y + 4);
        }
    }
    /// <summary>Broad black band between gold cords, a gold crown pinned on it, gold round the brim.</summary>
    static void GoldenHat(Bust b, FunkyLook L)
    {
        b.Flat(L.Haori.Mid, 26, 14, 37, 14, 50, 16, 64, 15, 73, 22, 60, 27, 44, 26, 30, 24, 19, 21).Line(L.Haori.Light, 27, 15, 37, 16, 50, 18, 63, 17);
        b.Bend(Gold.Mid, 26, 14, 37, 14, 50, 16, 64, 15).Bend(Gold.Mid, 19, 21, 30, 24, 44, 26, 60, 27, 73, 22).Bend(Gold.Dark, 20, 22, 30, 25, 44, 27, 60, 28, 72, 23);
        b.Flat(Gold.Light, 41, 24, 40, 17, 43, 20, 46, 15, 49, 20, 52, 18, 51, 25).Line(Gold.Dark, 41, 24, 51, 25).Line(Gold.Hi, 46, 16, 46, 19).Dots(L.Accent, 43, 22, 46, 22, 49, 23);
        b.Bend(Gold.Mid, 3, 29, 12, 31, 26, 33, 46, 36, 66, 39, 84, 41, 93, 40).Bend(Gold.Dark, 12, 32, 26, 34, 46, 37, 66, 40, 84, 42);
    }
}

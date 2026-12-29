using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>The pieces of the big portrait that only the Flannel Drifter wears.</summary>
public static partial class Portraits
{
    /// <summary>Checks over whatever flannel is already there, following the slope of the shoulder.</summary>
    static void Weave(Bust b, FunkyLook L, Ramp r, bool far, double deg, double ox = 0, double oy = 0)
    {
        const double s = 5;
        for (int y = 0; y < 96; y++) for (int x = 0; x < 96; x++)
        {
            Rgba c = b.F.C.Get(x, y); int tone = c == r.Dark ? 0 : c == r.Mid ? 1 : c == r.Light || c == r.Hi ? 2 : -1; if (tone < 0 || b.F.M[y * 96 + x] != Mat.Cloth) continue;
            Pt u = new Pt(x + .5 - ox, y + .5 - oy).Rotate(-deg); int n = ((int)Math.Floor(u.X / s) & 1) + ((int)Math.Floor(u.Y / s) & 1);
            if (n == 1) b.F.C.Set(x, y, tone == 2 && !far ? L.CheckLit : tone == 0 ? Rgba.Lerp(L.CheckMid, L.CheckDark, .5) : L.CheckMid); else if (n == 2) b.F.C.Set(x, y, tone == 2 && !far ? L.CheckMid : L.CheckDark);
        }
    }
    static void FlannelCoat(Bust b, FunkyLook L)
    {
        b.Hard(L.HaoriFar, 0, 3, 0, 60, 97, 66, 72, 75, 75, 84, 83, 88, 97); Weave(b, L, L.HaoriFar, true, 18);
        b.Hard(L.Haori, 3, 3, 1, 6, 97, 10, 86, 21, 76, 36, 71, 46, 72, 46, 97); Weave(b, L, L.Haori, false, -20);
        b.Line(L.Haori.Line, 21, 83, 24, 97).Line(L.Haori.Line, 81, 86, 80, 97);
    }
    /// <summary>Stretched tee under an open collar.</summary>
    static void FlannelFront(Bust b, FunkyLook L)
    {
        b.Hard(L.Tee, 2, 3, 0, 40, 76, 46, 84, 56, 88, 65, 83, 70, 74, 74, 80, 72, 97, 42, 97).Bend(L.Tee.Dark, 43, 82, 49, 89, 57, 91, 65, 87, 71, 79);
        b.Hard(L.HaoriFar, 1, 2, 0, 69, 67, 77, 71, 80, 84, 74, 80, 71, 97, 78, 97, 80, 84); 
        b.Hard(L.Haori, 2, 2, 1, 35, 66, 27, 72, 25, 85, 36, 82, 41, 97, 48, 97, 44, 82, 39, 72).Line(L.CheckMid, 28, 74, 27, 83, 36, 80, 40, 90); Weave(b, L, L.Haori, false, -20);
    }
    /// <summary>Bites out of the brim, loose straws, and the feather tucked in the band.</summary>
    static void FlannelHat(Bust b, FunkyLook L)
    {
        Ramp s = L.Straw;
        foreach (var n in new[] { new[] { 14.0, 34, 17, 29, 20, 34 }, new[] { 52.0, 42, 55, 36, 58, 42 }, new[] { 86.0, 44, 88, 38, 91, 42 } }) { b.Flat(FunkyLook.Fur.Line, n); }
        foreach (var l in new[] { new[] { 5, 30, 3, 35 }, new[] { 12, 32, 13, 37 }, new[] { 24, 33, 22, 38 }, new[] { 38, 35, 39, 40 }, new[] { 64, 39, 65, 43 }, new[] { 78, 41, 80, 45 }, new[] { 92, 40, 94, 44 } }) b.Line(s.Light, l[0], l[1], l[2], l[3]).Line(s.Dark, l[0] + 1, l[1], l[2] + 1, l[3]);
        b.F.Add(Mat.Hair, Ink, t =>
        {
            var q = new Pt[] { new(33, 21), new(23, 13), new(14, 8), new(3, 5) }; t.Ribbon(q, 1, 4.2, 4.6, .5).Form(new Ramp(Ink, Rgba.Hex("10131A"), Rgba.Hex("1C212C"), Rgba.Hex("3C4658"), Rgba.Hex("7C8CA0")), 1, 2);
            var c = Curve(q, 6); t.Stroke(Rgba.Hex("7C8CA0"), c.ToArray()); for (int i = 5; i < c.Count - 3; i += 4) t.Stroke(Rgba.Hex("0B0E14"), c[i], c[i] + new Pt(-3, 4)); 
        });
    }
}

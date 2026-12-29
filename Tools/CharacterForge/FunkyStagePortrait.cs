using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>The pieces of the big portrait that only Main Stage wears.</summary>
public static partial class Portraits
{
    static void Plume(Bust b, Ramp r, double x, double y, double deg, double len, double w, bool eye)
    {
        Pt a = new(x, y), e = a + Dir(deg, len); b.F.Add(Mat.Hair, r.Line, t => { t.Ribbon(new[] { a, Mix(a, e, .5), e }, w * .6, w, .6).Form(r, 2, 2); t.Stroke(r.Dark, a, Mix(a, e, .5)); });
        if (!eye) return; Pt c = Mix(a, e, .68); b.F.C.Ellipse(c, w * .72, w * .72, Gold.Mid); b.F.C.Ellipse(c, w * .4, w * .4, Rgba.Hex("2E1A62")); b.Dots(Gold.Hi, (int)(c.X - w * .5), (int)(c.Y - w * .5));
    }
    /// <summary>Gold-edged kimono with a line of lights down the lapel, and feathers fanned over both shoulders.</summary>
    static void StageFront(Bust b, FunkyLook L)
    {
        b.Hard(L.Haori, 2, 2, 1, 35, 70, 43, 67, 57, 97, 46, 97).Line(Gold.Mid, 43, 68, 57, 97).Hard(L.HaoriFar, 1, 2, 0, 65, 69, 71, 73, 69, 97, 62, 97).Line(Gold.Dark, 65, 70, 62, 96);
        for (int i = 0; i < 4; i++) b.F.C.Rect(41 + i * 3, 76 + i * 6, 2, 2, i % 2 == 0 ? L.Lamp : White);
        Ramp f = L.Feather, far = new(f.Line, f.Line, f.Dark, f.Mid, f.Light);
        foreach (var (x, y, d, n) in new[] { (68.0, 70.0, 8.0, 19.0), (69.0, 74.0, 32.0, 19.0), (68.0, 78.0, 58.0, 17.0) }) Plume(b, far, x, y, d, n, 4, false);
        foreach (var (x, y, d, n) in new[] { (33.0, 66.0, 192.0, 24.0), (32.0, 70.0, 172.0, 27.0), (33.0, 73.0, 150.0, 27.0), (35.0, 75.0, 126.0, 24.0), (38.0, 75.0, 104.0, 20.0) }) Plume(b, f, x, y, d, n, 4.8, true);
    }
    /// <summary>The lights round the brim.</summary>
    static void StageHat(Bust b, FunkyLook L)
    {
        b.Bend(L.Haori.Dark, 3, 29, 12, 31, 26, 33, 46, 36, 66, 39, 84, 41, 93, 40); var q = Curve(new Pt[] { new(4, 28), new(12, 30), new(26, 32), new(46, 35), new(66, 38), new(84, 40), new(92, 39) }, 12);
        for (int i = 2; i < q.Count; i += 7) b.F.C.Rect((int)q[i].X, (int)q[i].Y, 2, 2, i / 7 % 2 == 0 ? L.Lamp : White);
    }
}

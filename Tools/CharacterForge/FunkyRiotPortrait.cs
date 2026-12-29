using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>The pieces of the big portrait that only Riot Gear wears.</summary>
public static partial class Portraits
{
    static readonly Ramp Steel = FunkyLook.Stud;
    /// <summary>A cone stud lying on leather.</summary>
    static void Rivet(Bust b, double x, double y) => b.Spot(Steel.Line, x + .5, y + .5, 2.4, 2.4).Spot(Steel.Mid, x, y, 1.9, 1.9).Spot(Steel.Light, x - .4, y - .4, 1.2, 1.2).Dots(Steel.Hi, (int)(x - 1), (int)(y - 1));
    /// <summary>A long spike standing on a line.</summary>
    static void Spine(Bust b, double x, double y, double deg, double len) { Pt o = new(x, y), n = Dir(deg + 90, 3.2), e = o + Dir(deg, len); b.Hard(Steel, 1, 2, 0, o.X - n.X, o.Y - n.Y, e.X, e.Y, o.X + n.X, o.Y + n.Y); }
    /// <summary>Bare shoulders out of ripped armholes, popped collar with purple inside, two rows of studs.</summary>
    static void RiotFront(Bust b, FunkyLook L)
    {
        Ramp fur = FunkyLook.Fur; b.Soft(fur, 3, 3, 1, 4, 100, 6, 88, 14, 80, 28, 78, 32, 100).Soft(fur, 0, 4, 0, 70, 78, 82, 80, 90, 88, 92, 100, 70, 100);
        foreach (var (x, y, a, l) in new[] { (15.0, 80.0, -128.0, 13.0), (22.0, 76.0, -112.0, 14.0), (30.0, 73.0, -100.0, 12.0) }) Spine(b, x, y, a, l); Spine(b, 80, 79, -62, 11);
        // leather, ripped at the shoulder
        b.Hard(L.HaoriFar, 1, 3, 0, 62, 97, 66, 72, 74, 72, 84, 80, 81, 84, 85, 88, 80, 90, 82, 97);
        b.Hard(L.Haori, 3, 3, 2, 54, 97, 47, 82, 42, 70, 30, 72, 12, 81, 16, 85, 10, 89, 18, 90, 14, 97);
        // the collar stands up behind the jaw
        b.Hard(L.Lining, 1, 3, 0, 40, 76, 26, 72, 17, 54, 30, 58, 42, 66).Hard(L.Haori, 2, 2, 1, 26, 74, 12, 66, 13, 50, 20, 56, 27, 68, 42, 78, 40, 83);
        b.Hard(L.Haori, 2, 2, 1, 40, 72, 47, 82, 55, 97, 43, 97, 32, 84).Line(L.Lining.Mid, 41, 72, 48, 82, 56, 97).Line(L.Lining.Light, 42, 72, 49, 82, 57, 97).Line(L.Lining.Dark, 70, 73, 64, 97);
        foreach (var (x, y) in new[] { (22.0, 82.0), (29, 79), (22, 91), (30, 88), (38, 82), (42, 91), (75, 79), (73, 88), (18, 62), (23, 70) }) Rivet(b, x, y);
    }
    /// <summary>Two runs of heavy links and a brass padlock.</summary>
    static void RiotChain(Bust b, FunkyLook L)
    {
        foreach (var run in new[] { new[] { (37, 73), (41, 79), (46, 84), (51, 87) }, new[] { (71, 72), (69, 78), (65, 83), (60, 87) } })
            for (int i = 0; i < run.Length; i++) { var (x, y) = run[i]; bool wide = i % 2 == 0; b.Disc(Steel, 1, 1, 1, x, y, wide ? 4 : 2.6, wide ? 3 : 4).Spot(FunkyLook.Ink, x, y, wide ? 1.8 : .8, wide ? 1 : 1.8); }
        b.F.Add(Mat.Metal, Ink, t => { t.Ribbon(new Pt[] { new(52, 92), new(52, 86), new(55.5, 83), new(59, 86), new(59, 92) }, 1.4, 1.4, 1.4).Form(Steel, 1, 1); });
        b.F.Add(Mat.Gold, Ink, t => { t.Shape(new Pt[] { new(48, 89), new(63, 89), new(63, 97), new(48, 97) }).Form(Gold, 2, 2, 1); t.C.Ellipse(new Pt(55.5, 93), 1.6, 1.6, Ink); t.Free(Ink, new Pt(55.5, 93), new Pt(55.5, 96)); });
    }
    static void SafetyPin(Bust b, double x, double y, double u, double v)
    {
        Pt a = new(x, y), e = new(u, v), d = e - a; d *= 1 / d.Length; Pt n = new Pt(-d.Y, d.X) * 5;
        b.F.Add(Mat.Metal, Ink, t => { t.Ribbon(new[] { a, e }, 1, 1).Ribbon(new[] { a + n, e + n }, 1, 1).Ribbon(new[] { a, a - d * 3 + n * .5, a + n }, 1, 1, 1).Form(Steel, 1, 0); });
        b.F.Add(Mat.Gold, Ink, t => { Pt o = e + n * .5; t.Shape(new[] { o - n * .9 - d * 2, o + n * .9 - d * 2, o + n * .7 + d * 3, o - n * .7 + d * 3 }).Form(Gold, 1, 1, 1); });
    }
    /// <summary>Broad purple band, a leather patch in big stitches, two safety pins, black rim.</summary>
    static void RiotHat(Bust b, FunkyLook L)
    {
        b.Flat(L.Accent, 26, 14, 37, 14, 50, 16, 64, 15, 74, 23, 60, 28, 44, 27, 30, 25, 18, 21).Bend(L.AccentHi, 26, 15, 37, 15, 50, 17, 64, 16).Bend(L.AccentDark, 19, 22, 30, 25, 44, 27, 60, 28, 73, 23);
        b.Hard(L.Haori, 1, 2, 0, 60, 26, 74, 22, 83, 32, 70, 38); foreach (var (x, y, u, v) in new[] { (58, 28, 63, 28), (64, 23, 66, 27), (70, 21, 72, 25), (76, 26, 80, 24), (80, 31, 85, 30), (74, 35, 77, 39), (67, 33, 63, 35) }) b.Line(Ink, x, y + 1, u, v + 1).Line(FunkyLook.Bone.Light, x, y, u, v);
        SafetyPin(b, 26, 16, 14, 5); SafetyPin(b, 13, 31, 9, 45);
        b.Bend(L.Haori.Mid, 3, 29, 12, 31, 26, 33, 46, 36, 66, 39, 84, 41, 93, 40);
    }
}

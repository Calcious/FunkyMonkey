using ForgeCore;
using static TitleForge.Geo;
using static TitleForge.Kit;
namespace TitleForge;

/// <summary>Electro Pop Flamingo at the top of her kick. Kicks to the right; the origin is her hip.</summary>
public static class Flamingo
{
    static readonly Tone Pink = Tone.Of(.1, "3E0830", "861450", "CA2C78", "F8569C", "FF8CBE", "FFC4DE", "FFF4FA"), Hot = Tone.Of(.1, "3C0634", "800E5C", "C41A80", "FF3AA2", "FF82C6", "FFC8E6"), Violet = Tone.Of(0, "200A50", "44208C", "7644C8", "A878F4", "D4B4FF", "F8ECFF"), White = Tone.Of(.3, "3E2C54", "78648E", "B4A2C0", "E8DCEA", "FFF8FC", "FFFFFF"), Black = Tone.Of(.5, "0C0818", "221A34", "3E3454", "665884", "A496C4", "E8E0FA"), Cyan = Tone.Flat("6CF4FF"), Ice = Tone.Flat("F2FFFF"), Star = Tone.Of(0, "4A2AD8", "7A4CFF", "B06CFF", "5CD8FF", "C8FFFF");

    static List<Pt> StarPts(double x, double y, double r, double inner = .48, double deg = -90) => Enumerable.Range(0, 10).Select(i => P(x, y) + Dir(deg + i * 36, i % 2 == 0 ? r : r * inner)).ToList();
    public static void Draw(Fig f)
    {
        Ring(f, true); WingArm(f, true); Tail(f); Stand(f); Kick(f); Body(f); Head(f); WingArm(f, false); Ring(f, false);
    }
    static void Ring(Fig f, bool back)
    {
        // the light her blade leaves behind
        var c = Enumerable.Range(0, 40).Select(i => { double a = (back ? -150 + i * 3.0 : -30 - 6 + i * 4.2) * Math.PI / 180; return P(6 + Math.Cos(a) * 158, -30 + Math.Sin(a) * 122); }).ToList(); double[] w = back ? [.4, 2.6] : [4, .3];
        f.Glow("FF3AA2", .7, 12, s => s.Tube(back ? [1, 6] : [6, 1], c)); f.Glow("6CF4FF", .7, 4, s => s.Tube(back ? [.6, 3.6] : [4.4, .6], c)); f.Add(Ice, 0, s => s.Tube(w, c), null, shadow: 0, seam: 0);
    }
    static void WingArm(Fig f, bool far)
    {
        Pt s = far ? P(4, -72) : P(-24, -70); double deg = far ? -64 : 158;
        Pt e = s + Dir(deg, 34);
        for (int row = 0; row < 3; row++) { if (row == 1) f.Add(White, 11, q => q.Tube([13, 13, 11], Flat([s, Mix(s, e, .5), e])), p => { if (far) p.Shade(-.16, 0, q => q.Ell(0, 0, 400, 400)); Pt n = Norm(Unit(e - s)); p.Line(-.18, 1, Flat([Mix(s, e, .1) + n * 3, Mix(s, e, .8) + n * 5])); }); for (int i = 0; i < 9 - row; i++) { double a = deg - 40 + i * (11 + row) + row * 5, l = 104 - row * 28 - Math.Abs(i - 4) * 3; Feather(f, row == 0 ? (i % 2 == 0 ? Violet : Hot) : row == 1 ? Hot : Pink, s + Dir(a, row == 0 ? 8 : 22), s + Dir(a, l), 9.4 - row, 4, (far ? -.14 : 0) + row * .05, point: .4); } }
        // white jacket shoulder with a gold cuff
        f.In(Mix(s, e, .72), deg, () => f.Add(Gold, 4, q => q.Blob(-3, -14, 3, -13, 6, 0, 3, 13, -3, 14, 0, 0), p => { if (far) p.Shade(-.16, 0, q => q.Ell(0, 0, 400, 400)); }));
    }
    static void Tail(Fig f) { for (int i = 0; i < 9; i++) Feather(f, i % 2 == 0 ? Hot : Pink, P(-10, -8), P(-10, -8) + Dir(130 + i * 12, 62 - Math.Abs(i - 4) * 4), 9, 3, -.08, point: .4); }
    static void Boot(Fig f, Pt knee, Pt ankle, double toe, bool blade)
    {
        Pt u = Unit(ankle - knee), n = Norm(u); Pt top = Mix(knee, ankle, .22);
        if (blade) { Pt a = ankle + Dir(toe, 26); f.Glow("6CF4FF", 1, 10, s => s.Tube([4, 2], Flat([Mix(knee, ankle, .3) + n * 13, ankle + n * 12, a + u * 30]))); f.Add(Ice, 0, s => s.Poly([top + n * 11, ankle + n * 11, a + Dir(toe, 40), ankle + n * 17, top + n * 17]), p => p.Mark(Cyan, s => s.Poly([top + n * 15, ankle + n * 15, a + Dir(toe, 40), ankle + n * 19, top + n * 19])), shadow: .3); }
        f.Add(White, 10, s => s.Tube([12, 10.4, 8], Flat([top, Mix(knee, ankle, .6), ankle])), p => { foreach (double q in new[] { .4, .56, .72, .88 }) p.Band(Gold, 1.1, Flat([Mix(knee, ankle, q) - n * 13 + u * 3, Mix(knee, ankle, q) + n * 13 - u * 3])); p.Mark(Hot, s => s.Poly(StarPts(Mix(knee, ankle, .32).X, Mix(knee, ankle, .32).Y, 5.4))); });
        f.In(top, Ang(knee, ankle), () => f.Add(Gold, 4, s => s.Blob(-4, -14, 5, -13, 8, 0, 5, 13, -4, 14, -1, 0)));
        f.In(ankle, toe, () => { f.Add(Gold, 3, s => s.Poly(-9, -2, -2, 4, -7, 24, -11, 24)); f.Add(White, 7, s => s.Blob(-10, -9, 4, -9, 20, -1, 36, 4, 35, 10, 14, 9, -8, 8), p => p.Mark(Hot, s => s.Blob(24, -1, 40, 4, 37, 12, 24, 10)).Band(Gold, 1, -2, -9, 4, 8)); f.Add(Gold, 1.6, s => s.Tube([1.6, 1.6], -6, 9, 16, 10, 35, 10)); });
    }
    static void Stand(Fig f) { Pt h = P(-4, 6), k = P(4, 66), a = P(-2, 124); f.Add(Pink, 11, s => s.Tube([17, 14, 9, 8], Flat([h, Mix(h, k, .4), k, Mix(k, a, .4)])), p => p.Shade(-.12, 6, s => s.Tube([6, 4], 12, 10, 14, 60)).Line(.16, 1.2, -10, 16, -5, 56)); Boot(f, k, a, 28, false); }
    static void Kick(Fig f) { Pt h = P(6, 0), k = P(64, -44), a = P(118, -92); f.Add(Pink, 12, s => s.Tube([19, 15, 10, 9], Flat([h, Mix(h, k, .45), k, Mix(k, a, .4)])), p => p.Line(.16, 1.3, 14, -14, 56, -48).Shade(-.14, 6, s => s.Tube([6, 4], 20, 6, 66, -32))); Boot(f, k, a, -34, true); }
    static void Body(Fig f)
    {
        f.Add(Black, 16, s => s.Blob(-22, -78, 8, -80, 14, -52, 8, -30, 16, 0, 6, 14, -14, 14, -24, 0, -16, -30, -26, -52), p => { for (int i = 0; i < 46; i++) p.Set(.75 + Rnd(i, 3) * .25, s => s.Ell(-24 + Rnd(i, 1) * 40, -76 + Rnd(i, 2) * 86, 1.1, 1.1)); }); f.In(-3, -24, -3, 1, false, () => { f.Add(Gold, 4, s => s.Poly(-16, -5, 16, -5, 17, 5, -17, 5)); f.Add(Gold, 4, s => s.Poly(StarPts(2, 0, 11)), p => p.Mark(Hot, s => s.Poly(StarPts(2, 0, 6)))); });
        f.Add(White, 9, s => s.Blob(-24, -84, -12, -86, -12, -56, -16, -34, -34, -40, -36, -64), p => p.Band(Gold, 1.5, -12, -86, -11, -56, -16, -33).Line(-.18, 1, -26, -74, -24, -42)); f.Add(White, 8, s => s.Blob(4, -86, 14, -82, 24, -62, 20, -38, 6, -36, 5, -58), p => p.Band(Gold, 1.5, 4, -86, 5, -58, 7, -35));
        for (int i = 0; i < 13; i++) { double q = i / 12.0; Pt c = P(-36 + q * 60, -78 + Math.Sin(q * Math.PI) * 15); f.Add(Violet, 8, s => s.Tufts(9, 9, 4, 0, 5 + i, Flat(Enumerable.Range(0, 9).Select(j => c + Dir(j * 45, 5)))).Ell(c.X, c.Y, 9, 9), p => p.Hair(20, 6, .6, .16, i, (a, b) => Ang(c, P(a, b)), 40)); }
    }
    static void Head(Fig f)
    {
        f.Add(Pink, 10, s => s.Tube([13, 9.6, 9, 9.4, 11], -8, -78, -24, -108, -14, -136, 0, -152, 8, -166), p => p.Hair(90, 8, .5, .1, 4, (a, b) => 100).Line(.18, 1.2, -18, -90, -29, -110, -20, -136));
        f.In(18, -176, -6, 1.32, false, () =>
        {
            foreach (var (a, l) in new[] { (-172.0, 46.0), (-152, 56), (-132, 58), (-112, 50), (-94, 40), (170, 36) }) Feather(f, Hot, P(-6, -10), P(-6, -10) + Dir(a, l), 7.6, 3, .02, point: .1);
            f.Add(Pink, 16, s => s.Blob(-24, 2, -20, -18, 0, -25, 18, -18, 25, -2, 18, 14, -2, 20, -18, 14), p => p.Hair(90, 7, .5, .1, 5, (a, b) => Ang(P(26, 0), P(a, b)))); f.Add(White, 7, s => s.Blob(12, -9, 28, -8, 40, 2, 44, 12, 30, 14, 14, 11), p => p.Line(-.3, .9, 16, 7, 30, 7, 42, 14)); f.Add(Black, 7, s => s.Blob(32, -3, 44, 2, 53, 16, 51, 36, 44, 46, 41, 32, 38, 18, 32, 14), p => p.Line(.3, .9, 40, 2, 48, 14, 48, 30));
            f.Add(Gold, 3, s => s.Tube([2.6, 2.6, 2.6], -24, -8, -4, -20, 18, -18), p => p.Line(-.3, .6, -22, -7, -4, -19, 18, -17));
            // star glasses
            foreach (var (x, y, r) in new[] { (21.0, -6.0, 11.5), (0, -4, 15.5) }) { f.Add(Gold, 3, s => s.Poly(StarPts(x, y, r, .52, -84))); f.Add(Star, 0, s => s.Poly(StarPts(x, y, r * .74, .54, -84)), p => { for (int i = 0; i < 12; i++) p.Set(i / 11.0, s => s.Poly(x - 20, y - 12 + i * 2, x + 20, y - 12 + i * 2, x + 20, y - 9.9 + i * 2, x - 20, y - 9.9 + i * 2)); p.Mark(Ice, s => s.Poly(x - 1, y - 14, x + 3, y - 14, x - 5, y + 12, x - 9, y + 12)); }, shadow: .3); }
            f.Glow("6CF4FF", .6, 4, s => s.Poly(StarPts(-16, 10, 5))); f.Add(Cyan, 0, s => s.Poly(StarPts(-16, 10, 5.4)), null, shadow: .3);
        });
    }
}

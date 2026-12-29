using ForgeCore;
using static TitleForge.Geo;
using static TitleForge.Kit;
namespace TitleForge;

/// <summary>MC Bamboo: a round, calm rock with a golden microphone staff. The origin is between his eyes.</summary>
public static class Panda
{
    static readonly Tone Cream = Tone.Of(0, "3E3440", "7E6C6C", "B8A596", "E2D3B8", "F9F0DA", "FFFFF6", "FFFFFF"), Night = Tone.Of(0, "06070D", "0E1019", "1C202E", "303648", "4E5870", "8090A8", "D0DCEA"), Jacket = Tone.Of(0, "050609", "0B0D13", "161922", "262A36", "3E4352", "6C7284", "B8BECC"),
        Bam = Tone.Of(.15, "0C1E0A", "1C3E10", "357018", "5CA226", "92D038", "CEF070", "FAFFD0"), Eye = Tone.Of(0, "3A1606", "7A3C0A", "C67A16", "F6B23A", "FFE690"), Mesh = Tone.Of(.4, "1A1E28", "3C4452", "6E7888", "A6B0BC", "DCE4EA", "FFFFFF"), Sky = Tone.Flat("4FB8F0"), Orange = Tone.Flat("FF8A3C"), Lime = Tone.Flat("B6F04A"), Rope = Tone.Of(0, "3A2410", "7A5222", "BA8A3E", "E6BE6C", "FFE8AC");

    public static void Draw(Fig f)
    {
        Legs(f); Body(f); f.In(0, 0, -5, 1, false, () => Head(f)); Staff(f); ArmFar(f); ArmNear(f);
    }
    static void Legs(Fig f)
    {
        foreach (double d in new[] { 1.0, -1 }) { f.Add(Jacket, 16, s => s.Blob(d * 4, 150, d * 50, 146, d * 62, 176, d * 56, 204, d * 20, 206, d * 6, 180), p => p.Line(-.2, 1.4, d * 20, 160, d * 34, 180, d * 30, 204).Line(.16, 1, d * 24, 158, d * 39, 180, d * 35, 204)); f.Add(Bam, 9, s => s.Blob(d * 16, 198, d * 58, 194, d * 56, 240, d * 20, 240), p => { for (int i = 0; i < 5; i++) p.Line(-.3, 1, d * (20 + i * 9), 194, d * (21 + i * 8.4), 242); p.Band(Gold, 1.4, d * 14, 216, d * 60, 212); }); }
    }
    static void Body(Fig f)
    {
        f.Add(Jacket, 30, s => s.Blob(-66, 58, -34, 40, 34, 40, 68, 58, 78, 100, 74, 146, 60, 172, 0, 178, -60, 172, -76, 146, -78, 100));
        f.Add(Cream, 34, s => s.Blob(-24, 44, 26, 44, 42, 92, 44, 132, 24, 164, -22, 164, -44, 132, -42, 92), p => p.Hair(260, 9, .5, .07, 3, (a, b) => 90 + a * .4).Shade(-.24, 12, s => s.Ell(0, 48, 44, 20)).Shade(-.14, 10, s => s.Tube([6, 10, 6], -34, 144, 0, 162, 34, 144)).Line(-.3, 1.2, -2, 128, 0, 132, 3, 128));
        f.Add(Rope, 7, s => s.Tube([7.4, 7.8, 7.4], -52, 146, 0, 164, 52, 144), p => { for (int i = 0; i < 16; i++) p.Line(-.34, 1.1, -52 + i * 7, 140 + Math.Sin(i / 15.0 * 3.14) * 15, -46 + i * 7, 158 + Math.Sin(i / 15.0 * 3.14) * 15); });
        foreach (double d in new[] { -1.0, 1 }) f.Add(Jacket, 14, s => s.Blob(d * 22, 42, d * 58, 54, d * 78, 96, d * 82, 150, d * 72, 190, d * 48, 192, d * 40, 150, d * 40, 96), p => { p.Band(Gold, 2.2, d * 22, 44, d * 38, 92, d * 39, 150, d * 47, 194); p.Line(-.2, 1.6, d * 58, 84, d * 62, 130, d * 58, 190).Line(.14, 1.2, d * 54, 84, d * 57, 130, d * 53, 190); });
        f.Add(Lime, 0, s => s.Tube([1.8], -66, 168, -58, 152, -54, 164, -46, 146));
        // gold chain with a record on it
        for (int i = 0; i < 17; i++) { double q = i / 16.0; f.In(-26 + q * 54, 58 + Math.Sin(q * Math.PI) * 38, Math.Cos(q * Math.PI) * 60, 1, false, () => f.Add(Gold, 2, s => s.Ell(0, 0, 4.4, 2.9).Cut.Ell(0, 0, 1.8, .9), shadow: .6)); }
        f.Add(Gold, 5, s => s.Ell(1, 104, 13, 13), p => { p.Mark(Jacket, s => s.Ell(1, 104, 10.4, 10.4)); foreach (double r in new[] { 9.0, 7, 5 }) p.Shade(.2, 0, s => s.Ell(1, 104, r, r).Cut.Ell(1, 104, r - .7, r - .7)); p.Mark(Lime, s => s.Ell(1, 104, 3.6, 3.6)); });
    }
    static void Shoulder(Fig f, double x, double y, double deg, bool flip, Tone spray) => f.In(x, y, deg, 1, flip, () => f.Add(Bam, 15, s => s.Poly(PixelCanvas.Smooth(Pts(-28, -22, 0, -32, 26, -20, 36, 8, 30, 14, 31, 28, 20, 20, 14, 34, 4, 22, -6, 36, -14, 22, -24, 30, -28, 14, -36, 10), 3)), p =>
    {
        for (int i = 0; i < 6; i++) { double q = (i - 2.5) * 11; p.Line(-.34, 1.2, q * .7, -32, q, -6, q * 1.1, 34).Line(.16, .9, q * .7 + 2.4, -32, q + 2.6, -6, q * 1.1 + 2.6, 34); } p.Line(-.34, 1.2, -34, -4, 0, -10, 34, -6).Line(.22, 1, -34, -1.6, 0, -7.6, 34, -3.6); p.Band(Gold, 1.6, -30, -17, 0, -25, 28, -16);
        p.Band(spray, 2, -26, 8, -18, 2, -12, 12, -4, 2, 4, 12, 12, 2, 20, 10, 28, 4).Band(spray, 1, -12, 12, -12, 22).Band(spray, 1, 4, 12, 4, 19);
    }));
    static void Staff(Fig f) => f.In(8, 100, Slant, 1, false, () =>
    {
        f.Add(Gold, 6, s => s.Tube([5.6, 5.8, 7], -150, 0, 40, 0, 108, 0), p => { foreach (double x in new[] { -120.0, -84, -48, -12, 24, 60 }) p.Shade(-.4, 0, s => s.Poly(x, -8, x + 2, -8, x + 2, 8, x, 8)).Shade(.3, 0, s => s.Poly(x + 2, -8, x + 4, -8, x + 4, 8, x + 2, 8)); });
        f.Add(Gold, 6, s => s.Blob(98, -8, 116, -14, 120, 0, 116, 14, 98, 8)); f.Glow("FFF0B0", .3, 8, s => s.Ell(134, 0, 20, 20));
        f.Add(Mesh, 21, s => s.Ell(134, 0, 22, 21), p => { for (int i = -5; i <= 5; i++) p.Shade(-.26, 0, s => s.Tube([.6], 134 + i * 5 - 12, -24, 134 + i * 5 + 12, 24).Tube([.6], 134 + i * 5 + 12, -24, 134 + i * 5 - 12, 24)); }); f.Add(Gold, 3, s => s.Poly(131, -22, 137, -22, 139, 0, 137, 22, 131, 22, 133, 0));
        // painted wraps
        f.Add(Bam, 4, s => s.Poly(-34, -7, -20, -7, -20, 7, -34, 7), p => p.Line(-.3, .8, -30, -8, -26, 8).Line(-.3, .8, -25, -8, -21, 8));
    });
    const double Slant = -57;
    static Pt OnStaff(double t) => P(8, 100) + Dir(Slant, t);
    static void ArmFar(Fig f)
    {
        f.Add(Night, 16, s => s.Tube([20, 19, 15], 62, 74, 84, 104, 46, 92), p => p.Hair(120, 8, .5, .1, 5, (a, b) => 60)); f.In(55, 95, 196, 1, false, () => f.Add(Gold, 4, s => s.Blob(-4, -16, 4, -16, 6, 0, 4, 16, -4, 16, -2, 0))); Shoulder(f, 64, 62, 16, false, Orange);
        Pt h = OnStaff(32); Grip(f, Night, P(h.X + 3, h.Y + 3), Slant + 180, 1.6, false, false);
    }
    static void ArmNear(Fig f)
    {
        f.Add(Night, 17, s => s.Tube([22, 21, 19, 16], -66, 78, -94, 108, -84, 144, -40, 138), p => p.Hair(160, 8, .5, .1, 6, (a, b) => 60).Line(-.2, 1, -98, 116, -92, 130, -80, 138)); f.In(-46, 139, -4, 1, false, () => f.Add(Gold, 4, s => s.Blob(-5, -17, 4, -17, 7, 0, 4, 17, -5, 17, -2, 0)));
        Shoulder(f, -66, 66, -14, true, Sky); Grip(f, Night, P(OnStaff(-46).X, OnStaff(-46).Y - 4), Slant, 1.75);
    }
    static void Head(Fig f)
    {
        foreach (var (x, y) in new[] { (-50.0, -50.0), (48, -52) }) f.Add(Night, 13, s => s.Ell(x, y, 20, 19), p => p.Shade(-.2, 4, s => s.Ell(x + 2, y + 4, 10, 10)).Hair(70, 6, .5, .12, 4, (a, b) => Ang(P(0, 0), P(a, b))));
        f.Add(Cream, 40, s => { s.Blob(-60, 6, -58, -26, -38, -52, 0, -61, 38, -52, 58, -26, 60, 6, 50, 32, 26, 48, 0, 52, -26, 48, -50, 32); s.Tufts(6, 14, 5, 180, 3, -61, 2, -56, 24, -40, 42); s.Tufts(6, 14, 5, 180, 7, 40, 42, 56, 24, 61, 2); }, p => p.Hair(460, 9, .55, .07, 5, (a, b) => Ang(P(0, 10), P(a, b)), 18).Shade(-.16, 10, s => s.Tube([5, 9, 5], -44, 34, 0, 48, 44, 34)).Line(-.2, .9, -6, -58, -4, -48).Line(-.2, .9, 2, -59, 2, -48).Line(-.2, .9, 9, -58, 8, -50));
        foreach (double d in new[] { -1.0, 1 })
        {
            f.Add(Night, 9, s => s.Blob(d * 12, -8, d * 22, -19, d * 36, -16, d * 44, 0, d * 40, 15, d * 28, 18, d * 14, 9), p => p.Shade(-.1, 0, s => s.Ell(d * 26, 0, 40, 40)), shadow: .3);
            double x = d * 25; f.Add(Cream, 0, s => s.Blob(x - 9.5, 2, x - 5, -3, x + 5, -3, x + 9.5, 2, x + 5, 7.6, x - 5, 7.6), p => p.Set(.72, s => s.Ell(x, 0, 20, 20)).Mark(Eye, s => s.Ell(x + 1.6, 1.4, 5.6, 6.2)).Shade(.2, 1, s => s.Ell(x + 2, 5, 4, 3)).Mark(Black, s => s.Ell(x + 1.8, 1.4, 2.9, 3.5)).Mark(White, s => s.Ell(x - .6, -.8, 1.5, 1.3)), shadow: .2);
            f.Add(Night, 5, s => s.Blob(x - 12, 2.4, x - 8, -7, x + 4, -9, x + 12, -4, x + 11, 2, x + 3, 0, x - 5, -.4), p => p.Line(.2, .7, x - 10, .4, x, -2, x + 10, .6), shadow: .5); // sleepy lids
        }
        f.Add(Cream, 13, s => s.Blob(-19, 20, -8, 12, 8, 12, 19, 20, 20, 32, 8, 41, -8, 41, -20, 32), p => p.Shade(.1, 6, s => s.Ell(-3, 20, 12, 6)), shadow: .35, seam: .4);
        f.Add(Night, 6, s => s.Blob(-9, 13, 0, 11, 9, 13, 7, 20, 0, 24, -7, 20), p => p.Shade(.34, 1, s => s.Ell(-2.6, 14.6, 3.6, 1.3)));
        f.Add(Black, 0, s => s.Tube([.9, 1, .9], 0, 23, 0, 29).Tube([.5, 1.2, .8], -17, 30, -9, 34.6, 0, 29).Tube([.8, 1.2, .5], 0, 29, 9, 34.6, 19, 27.4), shadow: 0, seam: 0);
        // bamboo sprig in the corner of the mouth
        f.In(0, 0, 0, 1, true, () => {
        f.Add(Bam, 2, s => s.Tube([1.7, 1.8, 1.4], 13, 33, 32, 39, 50, 36)); foreach (var (a, b, g, l) in new[] { (34.0, 38.0, -50.0, 26.0), (44, 37, -24, 28), (40, 38, 34, 24), (50, 36, 10, 22) }) Feather(f, Bam, P(a, b), P(a, b) + Dir(g, l), 5.2, 2, .06, point: .1); });
    }
}

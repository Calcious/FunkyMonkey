using ForgeCore;
using static TitleForge.Geo;
using static TitleForge.Kit;
namespace TitleForge;

/// <summary>Metal Goat: a mountain of iron behind the crew. The origin is between his eyes.</summary>
public static class Goat
{
    static readonly Tone Fur = Tone.Of(0, "1A141E", "40343F", "71626A", "A3948F", "CFC2B4", "F0E6D2", "FFFDF0"), Horn = Tone.Of(.1, "160C10", "38221F", "63423A", "8E6852", "B9936C", "E2C498", "FFF0CC"), Steel = Tone.Of(.3, "0A0B12", "1C1E2A", "383B4B", "5B6076", "888FA6", "C2CAD8", "F6FAFF"),
        Paint = Tone.Of(0, "050308", "0A070E", "120D16", "1E1722", "302634", "4A3E4C"), Hot = Tone.Of(0, "5A0E08", "A02408", "E24A0E", "FF7A1A", "FFA838", "FFE07A", "FFFBD8"), Skin = Tone.Of(.1, "1E0E14", "3E2630", "6A4A52", "927074", "BC9A94", "E2C8B8"), Wood = Tone.Of(.3, "1C0608", "4A0E10", "841A16", "B83220", "E4582C", "FF9850", "FFD8A0"), Tooth = Tone.Of(.2, "5A4634", "9A8464", "D2BE94", "F2E6C2", "FFFBEA");

    public static void Draw(Fig f)
    {
        Axe(f); Pauldron(f, true); Collar(f); Pauldron(f, false);
        f.In(0, 0, -5, 1, false, () => { HornOne(f, true); HornOne(f, false); Head(f); });
    }

    static void HornOne(Fig f, bool right)
    {
        f.In(0, 0, 0, 1, !right, () =>
        {
            double[] v = right ? [22, -44, 50, -62, 84, -58, 106, -82, 104, -122, 88, -150] : [22, -44, 52, -58, 88, -50, 116, -70, 122, -108, 110, -142]; var c = Curve(Pts(v), 14);
            f.Add(Horn, 15, s => s.Tube([17, 19, 17, 13.5, 9, 1.4], v), p =>
            {
                for (int i = 0; i < 26; i++) { double q = .06 + i * .034, w = 24 - q * 16; Pt a = On(c, q), d = Unit(On(c, q + .02) - On(c, q - .02)), n = Norm(d); p.Line(-.26, 1.5, Flat([a - n * w - d * 4, a + d * 3, a + n * w - d * 4])).Line(.16, 1.1, Flat([a - n * w - d * .8, a + d * 6, a + n * w - d * .8])); }
                p.Hair(120, 10, .4, .08, 3, (x, y) => 0, 60);
            });
            if (!right) for (int i = 0; i < 2; i++) { Pt a = On(c, .43 + i * .055), b = On(c, .46 + i * .055); f.In(a, Ang(a, b), () => f.Add(Gold, 3.4, s => s.Blob(-3, -17, 3, -17, 5.4, 0, 3, 17, -3, 17, 0, 0))); }
        });
    }

    static void Head(Fig f)
    {
        foreach (bool r in new[] { true, false }) f.In(0, 0, 0, 1, !r, () => f.Add(Fur, 9, s => s.Blob(30, -30, 48, -36, 70, -30, 88, -14, 70, -12, 50, -12, 34, -16), p => p.Mark(Skin, s => s.Blob(42, -27, 60, -26, 80, -16, 60, -17, 44, -19), -.1).Hair(80, 8, .5, .12, 5, (a, b) => 10)));
        // long skull
        f.Add(Fur, 26, s => { s.Blob(-34, -50, -14, -64, 14, -64, 34, -50, 43, -24, 38, 2, 29, 26, 27, 50, 21, 68, 0, 76, -21, 68, -27, 50, -29, 26, -38, 2, -43, -24); s.Tufts(7, 13, 4, 10, 3, -24, -56, 0, -66, 24, -56); }, p =>
        {
            p.Hair(420, 9, .55, .1, 7, (a, b) => 90 + a * .5, 24); p.Shade(.16, 7, s => s.Tube([5, 6, 8], 0, -40, 0, 0, 0, 36)); p.Shade(-.18, 6, s => s.Blob(-30, 8, -20, 14, -18, 40, -26, 46).Blob(30, 8, 20, 14, 18, 40, 26, 46));
            // war paint
            foreach (double d in new[] { -1.0, 1 }) p.Mark(Paint, s => s.Poly(PixelCanvas.Smooth(Pts(d * 7, -12, d * 16, -24, d * 27, -42, d * 28, -28, d * 42, -34, d * 37, -18, d * 41, -4, d * 33, 4, d * 31, 22, d * 26, 40, d * 23, 20, d * 19, 30, d * 16, 8, d * 9, 2), 3)));
            p.Mark(Paint, s => s.Poly(-5, -62, 0, -34, 5, -62)); p.Line(-.2, .8, -6, 6, -5, 26, -9, 40).Line(-.2, .8, 6, 6, 5, 26, 9, 40).Line(-.24, .9, -13, -20, -5, -14, 0, -18, 5, -14, 13, -20);
        });
        foreach (double d in new[] { -1.0, 1 })
        {
            f.Glow("FF6A10", .8, 10, s => s.Ell(d * 23, -11, 9, 5, d * 16), true);
            f.Add(Hot, 0, s => s.Blob(d * 11, -8, d * 19, -17, d * 31, -17.6, d * 34, -13, d * 27, -7, d * 17, -5), p => p.Set(.62, s => s.Ell(d * 22, -12, 40, 40)).Set(.9, s => s.Ell(d * 23.6, -12, 5.6, 5.2)).Set(1, s => s.Ell(d * 20.6, -14.4, 2, 1.7)).Mark(Paint, s => s.Ell(d * 24.4, -11.6, 4.2, 1.7)), shadow: .3);
            f.Add(Paint, 4, s => s.Blob(d * 6, -9, d * 12, -17, d * 24, -25, d * 40, -25, d * 37, -19, d * 24, -17, d * 13, -9)); // heavy lid
        }
        // muzzle, nostrils, the ring, clenched teeth
        f.Add(Fur, 15, s => s.Blob(-25, 38, -12, 28, 0, 26, 12, 28, 25, 38, 27, 54, 20, 66, 0, 70, -20, 66, -27, 54), p => p.Hair(120, 6, .45, .1, 9, (a, b) => 90 + a * 1.6).Mark(Skin, s => s.Blob(-14, 37, 0, 33, 14, 37, 12, 48, 0, 54, -12, 48)).Shade(-.5, 0, s => s.Ell(-8, 43, 4.6, 2.6, 28).Ell(8, 43, 4.6, 2.6, -28)).Line(-.4, .8, 0, 50, 0, 58));
        f.Add(Paint, 0, s => s.Blob(-21, 61, -8, 57, 0, 59.4, 8, 57, 21, 61, 17, 72, 0, 77, -17, 72), p => p.Set(.2, s => s.Ell(0, 66, 40, 20)));
        for (int i = 0; i < 7; i++) { double x = -15 + i * 5; f.Add(Tooth, 2.4, s => s.Blob(x - 2.3, 60.4 - Math.Abs(i - 3) * -.2, x + 2.3, 60.4, x + 2, 67, x - 2, 67), shadow: .4); f.Add(Tooth, 2.4, s => s.Blob(x + .2, 68, x + 4.2, 68, x + 4.2, 74 - Math.Abs(i - 2.5) * .8, x + .4, 74 - Math.Abs(i - 2.5) * .8), shadow: .4); }
        f.Add(Gold, 2, s => s.Ell(0, 55, 7.4, 8.2).Cut.Ell(0, 54, 4.6, 5.6).Cut.Poly(-5, 40, 5, 40, 5, 48.6, -5, 48.6));
        f.Add(Fur, 9, s => { s.Blob(-17, 71, 0, 77, 17, 71, 14, 88, 6, 100, 3, 122, -4, 106, -12, 90); }, p => p.Hair(120, 10, .6, .16, 13, (a, b) => 90 - a * .8)); f.In(0, 98, 4, 1, false, () => f.Add(Gold, 4, s => s.Blob(-8, -4, 8, -4, 7.4, 5, -7, 5), p => p.Line(-.3, .6, -8, .6, 8, .6)));
    }

    static void Collar(Fig f)
    {
        f.Add(Ink, 30, s => s.Blob(-100, 90, -50, 40, 50, 40, 110, 90, 118, 250, -110, 250), p => { p.Band(Hot, 1.4, -70, 150, -20, 172, 20, 172, 80, 150); p.Band(Hot, 1.4, 0, 110, 2, 172, 0, 250); p.Line(.2, 1, -66, 146, -20, 167, 20, 167, 76, 146); });
        f.Add(Fur, 16, s => { s.Blob(-66, 40, -30, 24, 30, 24, 70, 40, 78, 80, 50, 108, 10, 124, -20, 120, -58, 104, -74, 76); s.Tufts(15, 30, 7, 180, 6, -76, 62, -56, 102, 0, 124, 56, 104, 80, 62); }, p => p.Hair(520, 15, .8, .15, 15, (a, b) => 90 - a * .55, 26).Shade(-.24, 14, s => s.Ell(0, 60, 40, 40)));
        for (int i = 0; i < 13; i++) { double q = i / 12.0, x = -74 + q * 152, y = 118 + Math.Sin(q * Math.PI) * 46; f.In(x, y, Math.Cos(q * Math.PI) * 38 + (i % 2) * 6, 1, false, () => { if (i % 2 == 0) f.Add(Steel, 3, s => s.Ell(0, 0, 9.4, 6.4).Cut.Ell(0, 0, 5, 2.4)); else f.Add(Steel, 3, s => s.Tube([2.6, 2.6], -8, 0, 8, 0)); }); }
    }

    static void Pauldron(Fig f, bool far) => f.In(far ? 118 : -112, far ? 104 : 112, far ? 14 : -10, far ? .86 : 1.04, far, () =>
    {
        foreach (var (x, y, d, l) in new[] { (-46.0, -26.0, 212.0, 48.0), (-18, -46, 248, 58), (16, -50, 280, 46), (-58, 6, 186, 44), (-54, 40, 168, 36) }) Spike(f, Steel, x, y, d, l, 11);
        for (int i = 2; i >= 1; i--) f.Add(Steel, 10, s => s.Blob(-64 + i * 3, 4 + i * 20, -40, 24 + i * 21, 0, 32 + i * 21, 42, 22 + i * 20, 58 - i * 2, 0 + i * 16, 40, -10, -40, -10), p => p.Band(Hot, 1.5, -62 + i * 3, 10 + i * 20, -40, 28 + i * 21 - 4, 0, 27 + i * 21, 42, 17 + i * 20, 57 - i * 2, i * 16 - 3).Hair(60, 14, .4, .08, 4 + i, (a, b) => 20, 80));
        f.Add(Steel, 34, s => s.Blob(-62, 8, -52, -30, -20, -52, 18, -54, 48, -34, 60, 2, 40, 22, 0, 32, -40, 26), p =>
        {
            p.Line(-.34, 1.4, -56, -8, -20, 2, 20, 0, 58, -14).Line(.18, 1, -56, -5.6, -20, 4.6, 20, 2.4, 58, -11.6).Line(-.34, 1.4, -6, -54, 2, -26, 2, 2, 0, 32).Hair(150, 16, .4, .1, 5, (a, b) => 30, 100);
            foreach (var (x, y) in new[] { (-40.0, -18.0), (-20, -34), (-20, -10), (18, -36), (20, -12), (40, -20), (-36, 12), (-12, 18), (14, 18), (38, 8) }) p.Shade(-.4, 1.4, s => s.Ell(x + 1, y + 1.4, 3.4, 3.4)).Set(.86, s => s.Ell(x, y, 2.2, 2.2));
            p.Line(-.3, 1, -44, -34, -34, -24, -38, -12).Line(-.3, 1, 24, 6, 34, 14, 30, 22); // battle scars
        });
    });

    static void Axe(Fig f) => f.In(-122, -10, -16, 1, false, () =>
    {
        f.Add(Wood, 6, s => s.Tube([6.4, 6.4], 0, -86, 0, 230), p => { for (int i = 0; i < 16; i++) p.Line(-.3, .9, -7, -70 + i * 18, 7, -72 + i * 18); });
        foreach (double d in new[] { -1.0, 1 }) f.Add(Steel, 13, s => s.Blob(PixelCanvas.Smooth(Pts(d * 8, -34, d * 26, -44, d * 44, -70, d * 60, -88, d * 73, -50, d * 76, -6, d * 70, 36, d * 58, 62, d * 44, 40, d * 26, 20, d * 8, 14), 3)), p =>
        {
            p.Set(.95, s => s.Tube([.8, 2.4, .8], d * 60, -87, d * 74.6, -48, d * 77, -6, d * 71, 36, d * 58, 61)).Line(-.24, 1.6, d * 50, -70, d * 62, -40, d * 63, -6, d * 58, 26, d * 50, 46);
            p.Band(Hot, 1.6, d * 16, -10, d * 30, -22, d * 36, -8, d * 52, -22).Band(Hot, 1.5, d * 30, -22, d * 38, -44).Band(Hot, 1.4, d * 36, -8, d * 46, 12); p.Hair(120, 14, .4, .1, 6, (a, b) => 90, 60);
        });
        f.Add(Wood, 10, s => s.Blob(-17, -50, 0, -58, 17, -50, 15, -26, 11, -10, 20, 14, 18, 36, 0, 44, -18, 36, -20, 14, -11, -10, -15, -26), p => p.Band(Gold, 1, -13, -46, 0, -53, 13, -46).Mark(Paint, s => s.Ell(0, 10, 7, 7)));
        for (int i = 0; i < 4; i++) f.Add(Steel, .8, s => s.Tube([.7], -4.5 + i * 3, -84, -4.5 + i * 3, 30), shadow: .5); f.Add(Steel, 2, s => s.Poly(-9, 26, 9, 26, 9, 31, -9, 31)); Spike(f, Steel, 0, -82, 270, 34, 9);
    });
}

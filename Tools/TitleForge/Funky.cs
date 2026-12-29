using ForgeCore;
using static TitleForge.Geo;
namespace TitleForge;

/// <summary>The hero. Body measures start at the base of the neck; the head uses the measures of his dialogue portrait.</summary>
public static class Funky
{
    public static readonly Tone Fur = Tone.Of(0, "14060E", "30101A", "521B26", "7A2E38", "A64C4E", "D88068", "FFC79A"), Skin = Tone.Of(.12, "2C0F18", "642A34", "A25A50", "D28E74", "F0BA94", "FFE0B8", "FFF6E0"),
        Haori = Tone.Of(0, "05171C", "0A2C32", "115053", "1A7A74", "2BAA9A", "6ADBC2", "D2FBE2"), Lining = Tone.Of(0, "1C0A1C", "3A1230", "6A1A48", "A02060", "E0307E", "FF7AA8", "FFC2CC"),
        Hakama = Tone.Of(0, "3A1C2C", "744452", "AC7E74", "D8B796", "F3E0BC", "FFF4DA", "FFFFF4"), Trim = Tone.Of(0, "3A1018", "84281C", "C24A22", "EC7A2C", "FFA944", "FFD680", "FFF3C4"),
        Gold = Tone.Of(.5, "3A1810", "7C3E14", "BC741E", "EEB034", "FFD56C", "FFF0B4", "FFFFEE"), Straw = Tone.Of(0, "3A1A12", "74401F", "AC7030", "DCA24A", "F6CA76", "FFE9AE", "FFFBE0"), Magenta = Tone.Of(0, "3A0826", "78103E", "BC1660", "F0227A", "FF5E9C", "FFA0BE", "FFE0E6"),
        Bead = Tone.Of(.55, "280C0A", "5E2212", "9C4A1C", "D8782C", "F8A648", "FFD48A", "FFF4D0"), Steel = Tone.Of(0, "1A2438", "3E5470", "7C98AC", "B8D0D8", "E6F4F2", "FFFFFF", "FFFFFF"), Ink = Tone.Of(0, "05060C", "0A0C16", "141625", "24263A", "3E3E58", "68647E", "A8A0B4");
    static readonly Tone Lens = Tone.Of(0, "2A0428", "6A0A48", "B8106A", "F0227A", "FF4E8E", "FF8A8A", "FFD08A");

    public static void Draw(Fig f, double x, double y, double k) => f.In(x, y, 0, k, false, () =>
    {
        Legs(f); Skirt(f); Torso(f); FarArm(f, true); f.In(-54, -71.5, 0, 1, false, () => Head(f)); Beads(f); Katana(f); NearArm(f); FarArm(f, false);
    });

    /// <summary>Painted apart from him, so that others can stand in front of it.</summary>
    public static void Tail(Fig f, double x, double y, double k) => f.In(x, y, 0, k, false, () =>
    {
        f.Add(Fur, 6, s => s.Tube([6, 6.4, 6.2, 5.6, 4.8, 3], -14, 74, -44, 88, -70, 72, -72, 44, -58, 28, -62, 14, -72, 10), p => p.Hair(420, 9, .5, .11, 3, (a, b) => Ang(P(-46, 56), P(a, b)) - 90));
        Cuff(f, P(-71.6, 49), 268, Gold, 1.7, 7.2); Cuff(f, P(-69.6, 42), 288, Trim, 1.3, 7.2);
    });

    static void Legs(Fig f)
    {
        foreach (bool far in new[] { true, false })
        {
            double[] o = far ? [2, 58, 22, 58, 34, 74, 48, 104, 58, 142, 14, 142, 8, 104, 0, 78] : [-26, 58, 6, 58, 8, 80, 0, 108, -8, 142, -66, 142, -56, 108, -40, 78];
            f.Add(Hakama, 13, s => s.Blob(o), p =>
            {
                double d = far ? 1 : -1, cx = far ? 14 : -10; if (far) p.Shade(-.14, 0, s => s.Poly(-40, 50, 80, 50, 80, 150, -40, 150));
                // deep pleats that open from the sash
                foreach (var (a, b, w) in far ? new[] { (8.0, 22.0, 1.6), (14, 34, 1.2), (20, 46, 1.4), (4, 14, 1.2) } : new[] { (-20.0, -56.0, 1.4), (-14, -42, 1.8), (-7, -28, 1.3), (-1, -14, 1.7), (-23, -62, 1) })
                {
                    p.Shade(-.2, 2.4, s => s.Tube([.4, w * 1.8, w * 2.6], a, 62, a + (b - a) * .45, 96, b, 142)); p.Line(-.2, w * .6, a, 64, a + (b - a) * .45, 96, b, 142); p.Shade(.12, 1.6, s => s.Tube([.3, w, w * 1.8], a + 3, 66, a + 3 + (b - a) * .45, 98, b + 5, 142));
                }
                p.Shade(-.3, 5, s => s.Poly(-40, 52, 40, 52, 40, 70, 0, 78, -40, 70));
                p.Line(-.16, .8, cx + d * 14, 92, cx + d * 22, 98, cx + d * 34, 98).Line(-.13, .7, cx + d * 16, 104, cx + d * 26, 108, cx + d * 38, 106);
            });
        }
    }

    static void Skirt(Fig f)
    {
        f.Add(Haori, 7, s => s.Blob(6, 56, 24, 56, 36, 72, 50, 84, 40, 96, 26, 90, 12, 78), p => { p.Shade(-.14, 0, s => s.Poly(0, 50, 60, 50, 60, 110, 0, 110)); p.Line(-.16, 1, 14, 62, 26, 78, 34, 94).Line(-.12, .8, 20, 60, 34, 74, 44, 86).Band(Trim, 1.5, 12, 78, 26, 90, 40, 96, 50, 84); }, flat: .8);
        f.Add(Lining, 7, s => s.Blob(-20, 60, -6, 60, -12, 82, -30, 100, -52, 98, -34, 80), p => p.Shade(-.18, 0, s => s.Poly(-60, 50, 0, 50, 0, 110, -60, 110)));
        f.Add(Haori, 9, s => s.Blob(-31, 54, -4, 56, -10, 74, -26, 90, -44, 96, -66, 88, -78, 92, -60, 76, -42, 68), p =>
        {
            p.Line(-.2, 1.4, -14, 60, -22, 76, -42, 94).Line(-.16, 1.2, -24, 60, -34, 74, -58, 88).Line(.16, 1, -18, 60, -28, 76, -48, 92).Line(.13, .8, -28, 60, -42, 74, -66, 86);
            p.Band(Trim, 1.9, -9, 76, -26, 91, -44, 97, -66, 89, -79, 93).Band(Gold, .7, -12, 73, -27, 87, -44, 92.5, -65, 85, -76, 88);
        }, flat: .8);
    }

    static void Torso(Fig f)
    {
        f.Add(Fur, 11, s => s.Blob(-16, -10, 14, -10, 20, 12, 15, 40, 12, 66, -14, 66, -18, 30), p =>
        {
            p.Shade(-.26, 5, s => s.Poly(-20, -14, 20, -14, 18, 6, 0, 14, -16, 6)); p.Shade(.1, 4, s => s.Ell(-5, 24, 6, 7).Ell(8, 25, 5, 6.5)); p.Shade(-.16, 2, s => s.Tube([1, 1.4, .8], 2, 16, 2, 32, 1, 52)); p.Hair(260, 7, .45, .1, 5, (a, b) => 90 + (a - 1) * 1.6);
        });
        f.Add(Haori, 9, s => s.Blob(12, -7, 21, -2, 30, 6, 32, 20, 29, 44, 27, 64, 6, 64, 12, 36, 15, 14), p => { p.Shade(-.16, 0, s => s.Poly(0, -20, 50, -20, 50, 80, 0, 80)); p.Line(-.16, 1, 26, 22, 22, 40, 22, 62).Line(-.12, .8, 19, 18, 17, 40, 14, 62).Line(.12, .8, 24, 24, 20, 42, 20, 62); });
        f.Add(Trim, 3, s => s.Tube([3.6, 3.8, 3.4], 13, -7, 15.5, 10, 12, 34, 5, 58), p => p.Shade(-.12, 0, s => s.Poly(0, -20, 40, -20, 40, 80, 0, 80)).Band(Gold, .6, 15, -7, 17.6, 10, 14, 34, 7, 58));
        f.Add(Haori, 10, s => s.Blob(-12, -9, -22, -4, -32, 4, -37, 16, -36, 38, -30, 64, 3, 64, 2, 42, -5, 18, -9, -2), p =>
        {
            p.Shade(-.2, 3, s => s.Tube([1, 3, 2], -24, 22, -20, 42, -22, 64)); p.Line(-.18, 1.2, -23, 20, -17, 42, -18, 63).Line(-.14, .9, -11, 12, -5, 38, -6, 60).Line(-.14, 1, -31, 34, -26, 50, -25, 63).Line(.14, .9, -20, 22, -14, 42, -15, 62).Line(.1, .8, -8, 12, -2, 38, -3, 58);
            // family crest on the breast
            p.Mark(Gold, s => s.Ell(-17, 19, 4.2, 4.2).Cut.Ell(-17, 19, 3.1, 3.1), .1).Mark(Gold, s => s.Ell(-17, 17.6, 1, 1).Ell(-18.3, 20, 1, 1).Ell(-15.7, 20, 1, 1), .1);
        });
        f.Add(Trim, 3, s => s.Tube([3.8, 4.4, 4.2], -12, -9, -8, 8, -1, 30, 4, 58), p => p.Band(Gold, .7, -14.4, -8, -10.6, 9, -3.6, 31, 1.2, 58).Line(-.12, .6, -9.6, -8, -5.8, 8, 1, 29, 6, 58));
        // sash with a big knot
        f.Add(Trim, 7, s => s.Blob(-31, 49, -12, 53, 10, 53, 28, 49, 27.5, 64, 10, 68, -12, 68, -30.5, 64), p =>
        {
            foreach (double b in new[] { 53.5, 57.6, 62 }) p.Line(-.2, .8, -32, b - 3.5, -10, b, 10, b, 29, b - 3.5); p.Line(.16, .7, -32, 51.4, -10, 55, 10, 55, 29, 51.4); p.Band(Gold, .8, -32, 57, -10, 60.4, 10, 60.4, 29, 57);
        });
        f.Add(Trim, 3, s => s.Poly(PixelCanvas.Smooth(Pts(4, 58, 12, 58, 18, 78, 25, 92, 15, 96, 8, 80), 6)), p => p.Line(-.18, .8, 8, 62, 13, 78, 19, 93).Band(Gold, .8, 12, 89, 25, 86)); f.Add(Trim, 3, s => s.Blob(2, 58, 9, 58, 8, 76, 4, 90, -5, 88, 0, 74), p => p.Line(-.18, .8, 5, 62, 4, 78, 0, 88).Band(Gold, .8, -4, 84, 6, 86));
        f.Add(Trim, 5, s => s.Blob(0, 53, 8, 51.5, 14, 55, 14.5, 62, 8, 66.5, 0, 64, -2, 58), p => p.Line(-.24, .9, 1, 57, 7, 60, 13, 57).Line(-.18, .7, 2, 62, 7, 61, 12, 64).Line(.16, .6, 2, 55, 7, 57.6, 12, 55.4));
    }

    static void Ball(Fig f, double x, double y, double r, Tone t) => f.Add(t, r * 1.05, s => s.Ell(x, y, r, r), p => p.Shade(.35, 0, s => s.Ell(x - r * .38, y - r * .42, r * .2, r * .16, -40)).Shade(.14, r * .3, s => s.Ell(x + r * .3, y + r * .45, r * .5, r * .3, -30)));
    static void Beads(Fig f)
    {
        foreach (var (a, b) in new[] { (-17.5, 1.0), (-17, 8.4), (-13.6, 15), (-8, 20.4), (19, 0), (18.6, 7.4), (15.8, 14.4), (10.8, 20) }) Ball(f, a, b, 4.7, Bead);
        f.Add(Magenta, 2.5, s => s.Poly(-1.4, 30, 4.4, 30, 7, 47, -4.4, 47), p => p.Line(-.25, .5, .4, 32, -1.8, 46).Line(-.25, .5, 2.4, 32, 3.4, 46).Line(.2, .5, 1.4, 32, .8, 46)); f.Add(Gold, 2, s => s.Poly(-2, 29, 5, 29, 5.6, 33, -2.6, 33)); Ball(f, 1.5, 24.4, 6.6, Bead);
    }

    // ---------------------------------------------------------------- sword and arms
    public static readonly Pt Guard = new(-15, 57.5); public const double Blade = -21.5, Length = 113;
    static void Katana(Fig f) => f.In(Guard, Blade, () =>
    {
        // y down is the cutting edge
        f.Glow("FFE6B0", .34, 5, s => s.Tube([2, 2, 1], Edge(0)));
        var top = Edge(-2.7); var low = Edge(2.9, 0, .955); low.Reverse(); top.AddRange(low); f.Add(Steel, 0, s => s.Poly(top), p =>
        {
            p.Set(.44, s => s.Poly(top)).Set(.2, s => s.Tube([1.1, 1, .7], Edge(-1.9))).Set(.62, s => s.Tube([.5, .5, .3], Edge(-.5))).Set(.95, s => s.Tube([1.5, 1.4, 1], Edge(2.3)));
            for (int i = 0; i < 15; i++) p.Set(.86, s => s.Ell(3 + i * 7.3, 1.3 - Math.Pow((3 + i * 7.3) / Length, 1.6) * 11, 2.7, 1.1, -4)); p.Shade(.6, 1.6, s => s.Poly(40, -9, 50, -9, 45, 6, 35, 6)).Shade(.5, .6, s => s.Poly(54, -9, 56.4, -9, 52, 6, 49.6, 6)).Shade(.6, 1.6, s => s.Poly(84, -14, 92, -14, 87, 2, 79, 2));
        }, seam: 1.4);
        f.Add(Gold, 1.5, s => s.Poly(0, -3.4, 4.4, -3.6, 4.4, 3.2, 0, 3.4));
        f.Add(Magenta, 3, s => s.Tube([3.5, 3.3, 3.6], 0, 0, -18, .4, -35, 2), p => { for (int i = 0; i < 7; i++) { double a = -4.6 - i * 4.8, b = -a * .05; p.Mark(Hakama, s => s.Poly(a - 2, b, a, b - 2.7, a + 2, b, a, b + 2.7)).Shade(-.3, 0, s => s.Tube([.35], a - 2.4, b - 3.4, a + 2.4, b + 3.4).Tube([.35], a - 2.4, b + 3.4, a + 2.4, b - 3.4)); } });
        f.Add(Gold, 2.5, s => s.Ell(-36, 2, 2.6, 4.1, -4));
        f.Add(Gold, 1.6, s => s.Ell(0, 0, 2.3, 8.4, 4), p => p.Line(-.3, .4, .2, -7, .6, 7));
    });

    static List<Pt> Edge(double off, double a = 0, double b = 1) => Enumerable.Range(0, 25).Select(i => { double q = a + (b - a) * i / 24; return new Pt(q * Length, off - Math.Pow(q, 1.6) * 11); }).ToList();
    public static void BladeMask(Fig f) => f.In(Guard, Blade, () => { var a = Edge(-2.7, .05); var b = Edge(2.9, .05, .955); b.Reverse(); a.AddRange(b); f.Add(Tone.Flat("FFFFFF"), 0, s => s.Poly(a), null, 0, 0); });
    public static void LensMask(Fig f) => f.In(-54, -71.5, 0, 1, false, () => f.In(54, 71, -3, 1, false, () => f.In(-54, -71, 0, 1, false, () => { foreach (var (a, b, rx, ry) in Lenses) f.Add(Tone.Flat("FFFFFF"), 0, s => s.Ell(a, b, rx - 2, ry - 2, -4).Cut.Poly(30, 20, 90, 20, 90, 41, 30, 41), null, 0, 0); })));

    static void Finger(Fig f, Tone t, double w, params double[] v) => f.Add(t, w * 1.05, s => s.Tube([w * .96, w, w * .86], v), p => { int n = v.Length; p.Shade(.18, .4, s => s.Ell(v[n - 2], v[n - 1], w * .5, w * .45)); }, shadow: .7);
    static void Cuff(Fig f, Pt at, double deg, Tone t, double w, double half) => f.In(at, deg, () => f.Add(t, w, s => s.Blob(-w, -half, w, -half * 1.02, w * 1.5, 0, w, half * 1.02, -w, half, -w * .4, 0), p => p.Line(.2, .3, 0, -half, w * .6, 0, 0, half)));

    static void NearArm(Fig f)
    {
        // hairy forearm with rings, coming out of the wide sleeve
        f.Add(Lining, 5, s => s.Blob(-64, 40, -46, 34, -36, 44, -42, 60, -54, 70, -66, 66, -67, 54), p => p.Shade(-.24, 0, s => s.Poly(-80, 20, 0, 20, 0, 90, -80, 90)));
        f.Add(Fur, 7, s => s.Tube([8.6, 9.4, 8, 6], -53, 41, -49, 49, -41, 56, -33, 59), p => p.Hair(170, 7, .5, .13, 8, (a, b) => 38).Line(-.12, .8, -52, 52, -44, 58, -36, 62));
        Cuff(f, P(-38.4, 57.4), 28, Gold, 1.7, 7); Cuff(f, P(-43.6, 54.4), 34, Trim, 1.4, 7.6);
        // grip: back of the hand above the hilt, fingers folded over it
        f.In(-27.4, 62.4, Blade, 1, false, () =>
        {
            f.Add(Skin, 6, s => s.Blob(-9, -9, -2, -10.6, 7, -7.6, 8.6, -2, 6, 3, -7, 4, -10, -2), p => p.Shade(-.1, 1.4, s => s.Tube([.7], -4, -9, -4.6, -4).Tube([.7], 0, -9.4, -.4, -4).Tube([.7], 4, -8.6, 3.8, -4)));
            for (int i = 0; i < 4; i++) { double a = -7.4 + i * 4.3; Finger(f, Skin, 2.35, a + .4, -5, a - .3, -.4, a + .5, 4.6); f.Glow("FFE8C8", .0, 1, s => s.Ell(a, -5, 1, 1), true); }
            Finger(f, Skin, 2.5, 2, -8.4, 8, -7.2, 12.4, -3.4);
        });
        f.Add(Haori, 11, s => s.Blob(-20, -4, -31, 1, -41, 13, -53, 28, -63, 42, -71, 60, -67, 74, -61, 64, -55, 50, -44, 42, -30, 36, -19, 20), p =>
        {
            p.Shade(-.2, 3, s => s.Tube([1, 3, 1], -30, 32, -42, 36, -56, 52)); p.Line(-.2, 1.3, -24, 22, -36, 27, -50, 41, -58, 58).Line(-.16, 1, -26, 12, -38, 18, -48, 30).Line(.17, 1.1, -25, 18, -37, 23, -52, 38, -61, 56).Line(-.13, .9, -28, 34, -40, 38, -48, 46);
            p.Band(Trim, 1.9, -72, 61, -67, 73.6, -61.4, 64, -55, 50.6, -44, 42.4).Band(Gold, .7, -69, 59, -66.4, 66, -62, 58, -56, 47.4, -46, 39.8);
        });
    }

    static void FarArm(Fig f, bool behind)
    {
        if (behind) // sleeve and arm are behind the hat, the fingers come over its brim
        {
            f.Add(Lining, 5, s => s.Blob(52, 0, 70, -2, 74, 12, 76, 28, 66, 33, 56, 22), p => p.Shade(-.16, 0, s => s.Poly(40, -20, 90, -20, 90, 50, 40, 50)));
            f.Add(Fur, 7, s => s.Tube([8, 8.8, 7.4, 5.6], 62, 10, 62.5, -2, 56, -13, 48.6, -22), p => p.Hair(170, 7, .5, .13, 11, (a, b) => 236).Line(-.13, .8, 69, 0, 62, -14, 54, -22));
            Cuff(f, P(53.6, -16.2), 230, Gold, 1.7, 6.8); Cuff(f, P(57.6, -11), 236, Trim, 1.4, 7.6);
            f.Add(Haori, 10, s => s.Blob(18, 0, 28, 2, 40, 1, 54, -3, 66, -6, 74, 2, 79, 16, 81, 31, 73, 35, 64, 28, 52, 24, 38, 27, 28, 32, 20, 22), p =>
            {
                p.Shade(-.08, 0, s => s.Poly(0, -20, 90, -20, 90, 60, 0, 60)); p.Line(-.2, 1.2, 26, 12, 42, 11, 58, 7, 70, 8).Line(-.17, 1, 30, 24, 44, 18, 58, 17, 70, 28).Line(.17, 1, 28, 8, 42, 7, 58, 3, 68, 2).Line(-.14, .9, 62, 6, 70, 18, 76, 34);
                p.Band(Trim, 2, 66, -6, 74, 2, 79, 16, 81, 31, 73, 35).Band(Gold, .7, 64, -3, 70.6, 4, 75, 17, 76.8, 29.4, 72, 31.6);
            });
            f.Add(Skin, 5, s => s.Blob(50, -21, 45.6, -25, 41, -31, 43, -39, 50, -40, 55, -33, 55, -25), p => p.Line(-.16, .5, 49, -37, 51, -31, 51, -26)); Finger(f, Skin, 2.5, 47, -26, 41, -26.4, 34, -27.6);
            return;
        }
        for (int i = 3; i >= 0; i--) { double b = -31.6 - i * 2.9, a = 47 - i * .8; Finger(f, Skin, 2.25, a + 2, b - 1.6, a - 4, b - 2.4, a - 11 + i * .9, b + 1.4 - i * .7); }
    }

    // ---------------------------------------------------------------- head
    static void Head(Fig f)
    {
        f.In(54, 71, -3, 1, false, () => f.In(-54, -71, 0, 1, false, () =>
        {
            // mane like a lion's, blowing to the left
            f.Add(Fur, 9, s => { s.Blob(32, 28, 22, 40, 20, 56, 26, 72, 40, 80, 58, 82, 72, 76, 74, 50, 70, 30); s.Tufts(11, 17, 3.4, 8, 3, 34, 26, 22, 40, 20, 58, 28, 74, 42, 81); s.Tufts(7, 9, 2.8, 0, 9, 42, 80, 58, 83, 73, 76); }, p =>
            {
                p.Hair(520, 13, .7, .13, 12, (a, b) => Ang(P(60, 40), P(a, b)) + 14, 26); p.Shade(-.24, 5, s => s.Poly(36, 60, 52, 74, 74, 70, 74, 90, 40, 90)); foreach (var (a, b, c, d) in new[] { (34, 38, 14, 48), (32, 50, 12, 62), (36, 62, 20, 78), (44, 70, 36, 88) }) p.Line(-.2, .9, a, b, (a + c) / 2.0, (b + d) / 2.0 - 1, c, d).Line(.2, .7, a + 1, b - 2, (a + c) / 2.0 + 1, (b + d) / 2.0 - 3, c + 1, d - 2);
            });
            f.Add(Fur, 10, s => s.Blob(34, 42, 38, 24, 52, 19, 68, 22, 74, 36, 73, 52, 66, 64, 50, 67, 38, 58), p => p.Hair(170, 5, .45, .1, 4, (a, b) => Ang(P(58, 48), P(a, b)), 20));
            // ear with a gold ring
            f.Add(Skin, 4, s => s.Blob(31, 38, 26, 41, 24.6, 48, 27, 55, 32, 56, 36, 50, 36, 42), p => p.Shade(-.26, 1, s => s.Blob(31, 41.6, 28.4, 45, 29, 51, 32.6, 52, 33.6, 46)).Line(.16, .6, 27, 43, 25.8, 48, 28, 54)); f.Add(Gold, 1.4, s => s.Ell(28.6, 58.4, 3.4, 3.8).Cut.Ell(28.6, 58, 1.7, 2));
            // brow and cheeks
            f.Add(Skin, 6, s => s.Blob(41, 45, 44, 35, 54, 33.6, 61, 37, 68, 33, 75, 37, 76.6, 48, 72, 56, 58, 60, 46, 57), p => { p.Shade(-.16, 4, s => s.Poly(36, 26, 80, 26, 80, 40, 60, 41, 38, 41)); p.Shade(-.16, 1.6, s => s.Tube([1, 1.6, .8], 60, 40, 61, 48, 58, 54)); p.Line(-.16, .5, 44, 57, 46, 60, 45.4, 64); });
            // muzzle
            f.Add(Skin, 9, s => s.Blob(47, 61, 50, 54, 58, 50.6, 67, 50, 75, 51.4, 80.4, 56, 81, 63, 76.6, 69.6, 66, 74, 54, 72, 48, 67), p =>
            {
                p.Shade(.12, 3, s => s.Ell(65, 57, 12, 6)); p.Shade(.3, 3, s => s.Blob(54, 69, 66, 71, 78, 65, 80, 60, 82, 66, 72, 74, 60, 75)); p.Shade(-.13, 1.2, s => s.Tube([.6, 1, .4], 50, 57, 52, 62, 51, 67));
                // broad flat nose
                p.Shade(-.14, 1, s => s.Blob(61, 55, 67, 53.6, 74, 55, 75, 59, 68, 61, 61, 59.6)).Shade(-.52, .5, s => s.Ell(64.4, 58.2, 1.9, 1.2, -12).Ell(72, 57.6, 1.7, 1.2, 14)); p.Line(.2, .5, 62, 55.6, 65, 54.4, 67.4, 55.4).Line(.2, .5, 69.6, 55, 72, 53.8, 74.4, 55);
                // sly smile, one corner high
                p.Shade(-.6, 0, s => s.Tube([.3, .62, .72, .5], 52.4, 65.6, 59, 68, 67, 67.8, 74, 65, 78, 60.4)); p.Line(-.3, .6, 76.8, 57.4, 79.2, 60, 78.6, 63.4).Line(-.2, .6, 51.4, 63.4, 50.8, 66, 53, 67.6); p.Line(.18, .8, 57, 70, 65, 70.4, 73, 68); p.Line(-.2, .6, 60, 72.4, 66, 73, 72, 71);
                p.Hair(26, 2, .2, .07, 6, (a, b) => 60);
            });
            f.Add(Fur, 1.6, s => s.Blob(39, 41, 44, 36.4, 52, 36.6, 59, 40.6, 60, 43.4, 52, 40.8, 45, 40.4)); f.Add(Fur, 1.6, s => s.Blob(64, 39.6, 69, 33.6, 76, 32.4, 78, 35, 71, 36.8, 66, 42));
            Glasses(f); Hat(f);
        }));
    }

    static readonly (double x, double y, double rx, double ry)[] Lenses = [(72, 47, 8.4, 8.6), (51.4, 48.6, 10.6, 9.4)];
    static void Glasses(Fig f)
    {
        f.Add(Gold, .9, s => s.Tube([.9], 32, 47.4, 42, 46.6)); f.Add(Gold, 1, s => s.Tube([1.1], 60, 45.4, 62.6, 43.6, 65, 44.6));
        foreach (var (a, b, rx, ry) in Lenses)
        {
            f.Add(Gold, 1.6, s => s.Ell(a, b, rx, ry, -4)); f.Add(Lens, 0, s => s.Ell(a, b, rx - 1.7, ry - 1.7, -4), p =>
            {
                p.Set(.08, s => s.Ell(a, b, 20, 20)); p.Shade(.62, 3.4, s => s.Ell(a + 1, b + ry * .75, rx, ry * .55)); p.Shade(.2, 2, s => s.Ell(a - rx * .5, b, 3, 6));
                p.Set(1, s => s.Poly(a - rx * .62, b + 1.2, a - rx * .2, b - ry * .74, a + rx * .1, b - ry * .78, a - rx * .36, b + 3)).Set(1, s => s.Poly(a + rx * .16, b - ry * .1, a + rx * .38, b - ry * .66, a + rx * .46, b - ry * .62, a + rx * .24, b));
            }, shadow: .5, seam: .8);
        }
    }

    static void Hat(Fig f)
    {
        // dark underside first
        f.Add(Straw, 0, s => s.Blob(2, 29, 26, 27, 60, 31, 94, 40, 86, 44.6, 66, 43.4, 44, 41, 22, 37, 9, 33), p => p.Set(.09, s => s.Poly(-10, 0, 110, 0, 110, 60, -10, 60)).Band(Magenta, 1.2, 4, 30.6, 24, 37, 46, 41, 68, 43.4, 88, 43.6));
        f.Add(Straw, 8, s => s.Blob(PixelCanvas.Smooth(Pts(.6, 28.6, 9, 22, 20, 16, 32, 8, 42, .8, 47, -1.6, 52, .4, 62, 11, 74, 21, 86, 31, 95.4, 40.4, 84, 42.2, 66, 40.2, 46, 37.2, 26, 34, 11, 31.4), 2)), p =>
        {
            p.Shade(-.3, 9, s => s.Poly(60, -4, 110, -4, 110, 50, 78, 46, 60, 20)); p.Shade(.14, 7, s => s.Poly(40, 0, 16, 22, 30, 32, 46, 10));
            for (int i = 0; i < 15; i++) { double q = i / 14.0, ex = 2 + q * 92, ey = 30 + 10.5 * Math.Pow(q, .8) + Math.Sin(q * 3.14) * 1.6; p.Line(-.15, .42, 47 + (q - .5) * 5, 1, 47 + (ex - 47) * .5 + (q - .5) * -4, 1 + (ey - 1) * .5 - 1, ex, ey); }
            for (int r = 0; r < 9; r++) { double q = .16 + r * .098; var c = new List<Pt>(); for (int i = 0; i <= 8; i++) { double w = i / 8.0, ex = 2 + w * 92, ey = 30 + 10.5 * Math.Pow(w, .8) + Math.Sin(w * 3.14) * 2.4; c.Add(P(47 + (ex - 47) * q, 0 + ey * q + Math.Sin(w * 3.14) * 1.2)); } p.Shade(r % 2 == 0 ? -.13 : .1, 0, s => s.Tube([.4], c)); }
            p.Hair(420, 4, .32, .13, 21, (a, b) => 12 + (a - 47) * .2, 30);
            // band and its gold stud
            p.Mark(Magenta, s => s.Blob(21.4, 18.6, 31, 18, 46, 20, 60, 19.6, 70.4, 21.4, 75, 26.4, 62, 26.6, 46, 26.6, 30, 24.6, 17, 22.4)).Line(-.24, .5, 18, 22, 31, 23.6, 46, 25.6, 62, 25.6, 74, 25.6).Line(.24, .6, 23, 19.4, 32, 19, 45, 21).Line(-.16, .5, 33, 20, 34, 24).Line(-.16, .5, 60, 20.6, 60.6, 25);
            p.Band(Magenta, 1.3, 2, 30, 26, 34.6, 46, 38, 66, 41, 84, 42.6, 95, 40.6);
        });
        f.Add(Gold, 3.4, s => s.Ell(46.4, 23, 4.6, 4.6), p => p.Line(-.3, .5, 43.6, 24, 46.4, 21, 49.4, 24).Line(-.3, .4, 46.4, 20, 46.4, 26));
    }
}

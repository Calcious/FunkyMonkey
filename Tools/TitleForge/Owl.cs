using ForgeCore;
using static TitleForge.Geo;
using static TitleForge.Kit;
namespace TitleForge;

/// <summary>Emo Owl: white face in the dark, running make-up, two thin blades. The origin is between his eyes.</summary>
public static class Owl
{
    static readonly Tone Raven = Tone.Of(0, "08060F", "15101F", "2A2140", "453764", "6A5690", "A08CCB", "E0D4FF"), Face = Tone.Of(0, "4A4266", "857CA2", "BDB5D0", "E2DCEE", "EEEAF6", "FFFFFF"), Eye = Tone.Of(0, "2A1064", "4C22A4", "7B46E4", "A78BFF", "D4C6FF", "FFFFFF"), Beak = Tone.Of(.5, "14121C", "2C2836", "4C4656", "7C7482", "BAB0B4", "F2EADF"),
        Scarf = Tone.Of(0, "160A20", "32153F", "562A62", "7C4488", "A768AE", "DCA2DA", "FFE4FF"), Coat = Tone.Of(.1, "05050A", "0D0C16", "1B1928", "2F2C42", "4C4866", "7E7A9C", "C8C4E0"), Smear = Tone.Of(0, "0A0614", "160E24", "281B3C", "3E2C58", "5E4A7C"), Heart = Tone.Of(.7, "2A0628", "5E1258", "A02A92", "DC58C4", "FF9CE6", "FFE6FA"), Light = Tone.Of(0, "5B34C8", "8E62F4", "BBA0FF", "E4DAFF", "FFFFFF");

    public static void Draw(Fig f)
    {
        Wings(f); Blade(f, 84, 96, -73, 188, true); Coats(f); Head(f); ScarfOn(f); Blade(f, -64, 142, -38, 196, false); Hands(f);
    }
    static void Wings(Fig f)
    {
        foreach (bool r in new[] { false, true }) f.In(r ? 46 : -46, 62, 0, 1, !r, () =>
        {
            for (int i = 0; i < 9; i++) { double a = -66 + i * 15, l = 158 - Math.Abs(i - 2) * 9; Feather(f, Raven, P(8, i * 5), P(8, i * 5) + Dir(a, l), 13, 8, -.1 + i * -.01, (p, At) => p.Mark(Eye, s => s.Tube([.7, .5], Flat([At(.4, .96), At(.7, .9), At(.96, .2)])))); }
            for (int i = 0; i < 7; i++) { double a = -60 + i * 18, l = 92 - Math.Abs(i - 2) * 5; Feather(f, Raven, P(4, i * 5), P(4, i * 5) + Dir(a, l), 12, 6, -.02); }
        });
    }
    static void Coats(Fig f)
    {
        f.Add(Coat, 28, s => s.Blob(-52, 60, -30, 46, 30, 46, 54, 60, 82, 92, 92, 150, 88, 250, -88, 250, -92, 150, -80, 92), p => { p.Line(-.2, 1.4, -44, 90, -54, 140, -50, 250).Line(-.2, 1.4, 46, 90, 56, 140, 52, 250).Line(.16, 1, -41, 90, -51, 140, -47, 250); p.Hair(160, 12, .5, .08, 3, (a, b) => 90); });
        foreach (bool r in new[] { false, true }) for (int i = 0; i < 9; i++) { double d = r ? 1 : -1; Pt a = P(d * (50 + i % 3 * 12), 66 + i / 3 * 20); Feather(f, Raven, a, a + Dir(90 - d * (34 - i * 2), 36), 10, 0, .02); }
        f.Add(Coat, 6, s => s.Blob(-10, 90, 6, 92, 10, 170, 8, 250, -12, 250, -12, 170), p => p.Shade(-.1, 0, s => s.Poly(-30, 60, 30, 60, 30, 260, -30, 260)));
        for (int i = 0; i < 4; i++) f.In(0, 128 + i * 26, -4, 1, false, () => { f.Add(Coat, 3, s => s.Poly(-26, -5, 26, -5, 26, 5, -26, 5), p => p.Shade(.12, 0, s => s.Poly(-30, -8, 30, -8, 30, 8, -30, 8))); f.Add(Beak, 2, s => s.Poly(-7, -7, 7, -7, 7, 7, -7, 7).Cut.Poly(-4, -4, 4, -4, 4, 4, -4, 4)); });
        // high collar
        foreach (double d in new[] { -1.0, 1 }) f.Add(Coat, 8, s => s.Poly(PixelCanvas.Smooth(Pts(d * 12, 86, d * 34, 60, d * 56, 26, d * 66, 34, d * 62, 72, d * 40, 104, d * 18, 112), 4)), p => p.Band(Eye, 1, d * 56, 27, d * 66, 35, d * 62, 72, d * 40, 104, d * 18, 112));
    }
    static void Head(Fig f)
    {
        f.In(0, 0, 4, 1, false, () =>
        {
            // ear tufts, sharp as horns
            foreach (bool r in new[] { false, true }) f.In(0, 0, 0, 1, !r, () => { f.Add(Raven, 12, s => s.Blob(PixelCanvas.Smooth(Pts(14, -44, 34, -60, 60, -92, 82, -106, 74, -78, 62, -48, 50, -22, 30, -24), 2)), p => p.Hair(150, 16, .8, .16, 4, (a, b) => -50)); Feather(f, Raven, P(26, -36), P(66, -82), 10, -5, .08, point: .05); Feather(f, Raven, P(42, -22), P(80, -60), 9, -4, -.04, point: .05); });
            f.Add(Raven, 26, s => { s.Blob(-56, 2, -54, -28, -34, -54, 0, -60, 34, -54, 54, -28, 56, 2, 48, 34, 26, 58, 0, 64, -26, 58, -48, 34); s.Tufts(9, 20, 9, 160, 4, -57, 4, -48, 34, -26, 58, 0, 64, 26, 58, 48, 34, 57, 4); }, p => p.Hair(420, 9, .7, .14, 6, (a, b) => Ang(default, P(a, b)), 20));
            // heart-shaped face
            f.Add(Face, 20, s => s.Blob(0, -24, 12, -40, 32, -41, 48, -23, 49, 4, 39, 28, 20, 46, 0, 58, -20, 46, -39, 28, -49, 4, -48, -23, -32, -41, -12, -40), p =>
            {
                p.Hair(460, 8, .5, .1, 8, (a, b) => Ang(P(a < 0 ? -20 : 20, -4), P(a, b)), 16); p.Shade(-.22, 6, s => s.Tube([3, 5, 2], 0, -22, 0, -6, 0, 8)); p.Shade(-.16, 7, s => s.Tube([3, 6, 3], -40, 14, -22, 36, 0, 48, 22, 36, 40, 14));
                // dark make-up that runs
                foreach (double d in new[] { -1.0, 1 }) p.Mark(Smear, s => s.Blob(d * 4, -6, d * 10, -17, d * 24, -22, d * 37, -15, d * 39, 0, d * 31, 11, d * 20, 13, d * 8, 7).Tube([2.4, 1.8, 1], d * 15, 10, d * 14.4, 22, d * 15.6, 33).Tube([2.2, 1.6, .8], d * 24, 10, d * 25, 24, d * 24, 42).Tube([1.8, 1], d * 31, 8, d * 32, 23));
            });
            foreach (double d in new[] { -1.0, 1 })
            {
                double x = d * 21; f.Glow("8A5CFF", .75, 9, s => s.Ell(x, -3, 11, 10), true);
                f.Add(Eye, 0, s => s.Ell(x, -3, 11.4, 11.4), p => { p.Set(.16, s => s.Ell(x, -3, 12, 12)).Set(.5, s => s.Ell(x, -2, 9.8, 9.8)); p.Shade(.32, 3, s => s.Ell(x, 4.6, 8.4, 4)); for (int i = 0; i < 14; i++) p.Line(i % 2 == 0 ? .14 : -.1, .4, Flat([P(x, -2.4) + Dir(i * 25.7, 5), P(x, -2.4) + Dir(i * 25.7, 9.6)])); p.Mark(Black, s => s.Ell(x - d * 1.4, -2.6, 5, 5.6)).Mark(White, s => s.Ell(x - 4.4, -7, 2.7, 2.2).Ell(x + 3.6, 2.4, 1.2, 1.2)); }, shadow: .4);
                f.Add(Smear, 3, s => s.Blob(d * 6, 0, d * 9, -10, d * 21, -14.6, d * 34, -6, d * 38, -10, d * 32, -18, d * 21, -21, d * 9, -15)); // tired lids, sad outside corners
            }
            f.Add(Beak, 6, s => s.Blob(-8, 4, 0, -4, 8, 4, 8.6, 15, 4, 25, .6, 33, -4, 25, -8.6, 15), p => p.Line(.24, .8, -1.6, 0, -1.8, 12, -.2, 28).Shade(-.5, 0, s => s.Ell(-4, 7, 1.3, .9, 30).Ell(4.4, 7, 1.3, .9, -30)).Line(-.24, .7, -8, 16, -4, 19, -3, 25));
            // one long fringe over the eye on his left
            foreach (var (ax, ay, bx, by, w, bend, dv) in new[] { (-10.0, -52.0, -52.0, -8.0, 8.0, 9.0, -.06), (-2, -55, -46, 2, 8, 10, -.02), (6, -56, -38, 16, 7.4, 11, 0.0), (14, -55, -28, 8, 5.4, 9, .05), (18, -53, -14, -20, 5, 6, .03), (24, -50, 40, -32, 5, -4, -.03) }) Feather(f, Raven, P(ax, ay), P(bx, by), w, bend, dv);
            Feather(f, Scarf, P(9, -55), P(-34, 22), 3, 11, .16);
        });
    }
    static void ScarfOn(Fig f)
    {
        void Tail(int seed, params double[] v) { var c = Curve(Pts(v)); f.Add(Scarf, 9, s => { s.Tube([12, 13, 12, 10], v); var e = c[^1]; double g = Ang(c[^6], e); for (int i = 0; i < 5; i++) { Pt b = e + Dir(g + 90, -9 + i * 4.5); s.Poly([b + Dir(g + 90, -2.6), b + Dir(g, 14 + Rnd(i, seed) * 16), b + Dir(g + 90, 2.6)]); } }, p => { p.Line(-.22, 1.4, Flat(c.Where((_, i) => i % 6 == 0).Select(q => q + P(1, -4)))).Line(.16, 1.1, Flat(c.Where((_, i) => i % 6 == 0).Select(q => q + P(0, 1)))).Line(-.16, 1, Flat(c.Where((_, i) => i % 6 == 0).Select(q => q + P(-1, 6)))); }); }
        Tail(3, 30, 80, 72, 92, 112, 76, 148, 94, 176, 82);
        f.Add(Scarf, 12, s => s.Blob(-48, 50, -26, 62, 0, 67, 26, 62, 48, 50, 56, 66, 44, 84, 18, 96, -8, 98, -36, 90, -56, 70), p => { p.Line(-.26, 1.8, -52, 62, -24, 76, 8, 80, 50, 62).Line(.18, 1.2, -50, 58, -24, 72, 8, 76, 50, 58).Line(-.22, 1.5, -46, 78, -18, 88, 12, 90, 44, 76).Line(.14, 1, -40, 54, -14, 64, 14, 66, 42, 54).Line(-.18, 1.1, 20, 66, 34, 74, 38, 84); });
        f.Add(Beak, 3, s => s.Ell(-20, 96, 12, 11)); f.Add(Heart, 7, s => s.Blob(-20, 106, -29, 97, -28, 90, -23, 89, -20, 92.6, -17, 89, -12, 90, -11, 97), p => p.Shade(.4, 0, s => s.Ell(-25, 93, 1.8, 1.4)));
        for (int i = 0; i < 9; i++) Stud(f, Beak, -10 + i * 6, 104 + Math.Sin(i / 8.0 * Math.PI) * 12, 1.8);
    }
    static void Blade(Fig f, double x, double y, double deg, double len, bool far) => f.In(x, y, deg, 1, far, () =>
    {
        if (far) f.X = f.X.Then(Xf.At(0, 0, 0, 1)); List<Pt> Row(double o, double b = 1) => Enumerable.Range(0, 25).Select(i => { double q = i / 24.0 * b; return P(q * len, o * (1 - q * .25) - Math.Pow(q, 1.6) * 15); }).ToList();
        f.Glow("8A5CFF", .9, 8, s => s.Tube([2.6, 2.6, 1], Row(1.6))); var t = Row(-3); var u = Row(3.4, .95); u.Reverse(); t.AddRange(u);
        f.Add(Coat, 0, s => s.Poly(t), p => { p.Set(.2, s => s.Poly(t)).Set(.62, s => s.Tube([.6, .5], Row(-2))).Mark(Light, s => s.Tube([2, 1.8, 1.2], Row(2.6))).Set(.75, s => s.Tube([1.7, 1.6, 1], Row(2.4))).Set(1, s => s.Tube([.8, .7, .5], Row(2.8))); });
        f.Add(Scarf, 3.4, s => s.Tube([3.6, 3.4], 0, 0, -40, 0), p => { for (int i = 0; i < 9; i++) p.Shade(i % 2 == 0 ? -.3 : .2, 0, s => s.Tube([.8], -3 - i * 4.4, -5, -6 - i * 4.4, 5)); }); f.Add(Beak, 2, s => s.Blob(-2, -10, 2.4, -8, 3, 0, 2.4, 8, -2, 10, -3, 0));
    });
    static void Hands(Fig f)
    {
        Tone claw = Tone.Of(.1, "0C0A14", "1C1828", "332C46", "544A6C", "8074A0", "BCB0D8", "F0E8FF");
        f.Add(Coat, 11, s => s.Tube([17, 15, 11], -76, 110, -106, 148, -86, 164), p => p.Line(-.2, 1.2, -90, 118, -110, 146, -96, 160).Line(.16, 1, -84, 110, -100, 132, -98, 146)); f.In(-84, 160, -38, 1, false, () => f.Add(Beak, 3, s => s.Poly(-3, -11, 3, -11, 3, 11, -3, 11)));
        Grip(f, claw, P(-77, 152), -38, 1.35);
    }
}

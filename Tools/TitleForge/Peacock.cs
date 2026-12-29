using ForgeCore;
using static TitleForge.Geo;
using static TitleForge.Kit;
namespace TitleForge;

/// <summary>Bass Peacock: the fan is his halo and he knows it. Faces right; the origin is his eye.</summary>
public static class Peacock
{
    static readonly Tone Teal = Tone.Of(.12, "041420", "08303E", "0E5562", "178086", "2AB2A8", "78E8CC", "E6FFF0"), Green = Tone.Of(0, "04140E", "0A3224", "125A3C", "1E8E56", "3CC878", "9CF4B0", "F0FFE4"), Purple = Tone.Of(.1, "0C0420", "220C44", "401A78", "6430B0", "9058E2", "C49CFF", "F4E8FF"),
        Pearl = Tone.Of(.3, "2C2248", "5E4E84", "988AB8", "CCC2E0", "EFE9FA", "FFFFFF"), Aqua = Tone.Flat("5CF6E8"), Deep = Tone.Flat("1C1464"), Violet = Tone.Flat("9A54FF"), Amber = Tone.Flat("FFC23C"), Mint = Tone.Flat("C8FFE0");

    static void EyeFeather(Fig f, Pt root, double deg, double len, double w, double dv)
    {
        Pt tip = root + Dir(deg, len); Feather(f, Green, root, tip, w, 0, dv, shadow: 1.1, point: 2); Pt c = root + Dir(deg, len - w * 1.05); double r = w * .74;
        f.In(c, deg, () => { f.Add(Gold, r, s => s.Ell(0, 0, r * 1.12, r), p => { p.Shade(dv, 0, s => s.Ell(0, 0, 60, 60)); p.Mark(Violet, s => s.Ell(0, 0, r * .92, r * .8)).Mark(Aqua, s => s.Ell(r * .06, 0, r * .72, r * .62)).Mark(Deep, s => s.Ell(-r * .02, 0, r * .42, r * .4)).Mark(Mint, s => s.Ell(r * .12, -r * .14, r * .15, r * .13)); if (dv < 0) p.Shade(dv, 0, s => s.Ell(0, 0, 60, 60)); }, shadow: .6); });
    }
    public static void Draw(Fig f)
    {
        f.Glow("7A3CFF", .5, 30, s => s.Ell(-10, 40, 150, 150));
        for (int i = 0; i < 17; i++) EyeFeather(f, P(-8, 66), -204 + i * 14.3, 186, 17, -.16);
        for (int i = 0; i < 16; i++) EyeFeather(f, P(-8, 66), -197 + i * 14.3, 150, 15, -.05);
        for (int i = 0; i < 15; i++) EyeFeather(f, P(-8, 66), -190 + i * 14.3, 114, 13, .06);
        Body(f); Fan(f, 96, 118, -46); Fan(f, -104, 128, -128); Head(f); Hands(f);
    }
    static void Fan(Fig f, double x, double y, double deg)
    {
        for (int i = 0; i < 9; i++) { double a = deg - 60 + i * 15; Feather(f, i % 2 == 0 ? Pearl : Purple, P(x, y), P(x, y) + Dir(a, 78), 9.5, 0, .04, (p, At) => p.Mark(Violet, s => s.Ell(At(.8, 0).X, At(.8, 0).Y, 4.4, 4.4)).Mark(Aqua, s => s.Ell(At(.8, 0).X, At(.8, 0).Y, 2.4, 2.4)), point: 1.4); }
        for (int i = 0; i < 9; i++) { double a = (deg - 60 + i * 15) * Math.PI / 180; f.Add(Gold, 1.2, s => s.Tube([1.2, .7], x, y, x + Math.Cos(a) * 46, y + Math.Sin(a) * 46), shadow: .4); } Stud(f, Gold, x, y, 6);
    }
    static void Body(Fig f)
    {
        f.Add(Purple, 26, s => s.Blob(-70, 118, -40, 88, 40, 88, 70, 118, 86, 180, 84, 280, -90, 280, -88, 180), p => p.Line(-.2, 1.4, -56, 130, -62, 190, -56, 280).Line(-.2, 1.4, 54, 130, 58, 190, 52, 280));
        f.Add(Teal, 24, s => s.Blob(-26, 70, 26, 70, 38, 130, 24, 200, 0, 230, -24, 200, -38, 130), Scales(64, 220, 38));
        foreach (double d in new[] { -1.0, 1 }) f.Add(Purple, 10, s => s.Blob(PixelCanvas.Smooth(Pts(d * 60, 12, d * 66, 50, d * 60, 110, d * 38, 160, d * 14, 226, d * 6, 228, d * 20, 150, d * 26, 96, d * 38, 52), 2)), p => { p.Band(Gold, 2, d * 59, 13, d * 39, 52, d * 27, 96, d * 21, 150, d * 7, 228); p.Line(-.2, 1.2, d * 58, 40, d * 50, 90, d * 34, 140); for (int i = 0; i < 7; i++) p.Set(.98, s => s.Ell(d * (56 - i * 3), 60 + i * 13, 1.5, 1.5)); });
        // thick chain with an amp plate
        for (int i = 0; i < 15; i++) { double q = i / 14.0; f.In(-30 + q * 60, 104 + Math.Sin(q * Math.PI) * 50, Math.Cos(q * Math.PI) * 58, 1, false, () => f.Add(Gold, 3, s => s.Ell(0, 0, 6.6, 4.3).Cut.Ell(0, 0, 3, 1.5), shadow: .8)); }
    }
    static Action<Part> Scales(double top, double bottom, double half) => p =>
    {
        for (double y = top; y < bottom; y += 7) for (double x = -half; x < half; x += 9) { double o = (int)((y - top) / 7) % 2 * 4.5; p.Shade(-.2, 0, s => s.Tube([.5, .8, .5], x + o - 4.5, y, x + o, y + 5, x + o + 4.5, y)).Shade(.12, 0, s => s.Tube([.4, .7, .4], x + o - 3.4, y - 1, x + o, y + 3.4, x + o + 3.4, y - 1)); }
    };
    static void Head(Fig f)
    {
        // crown of five glowing pearls
        for (int i = 0; i < 5; i++) { double a = -128 + i * 21; Pt r = P(-14, -26), t = r + Dir(a, 46 + (i == 2 ? 6 : 0)); f.Add(Teal, 1.6, s => s.Tube([1.3, 1.6], r.X, r.Y, t.X, t.Y)); f.Glow(i % 2 == 0 ? "5CF6E8" : "A45CFF", .5, 5, s => s.Ell(t.X, t.Y, 7, 7)); f.Add(i % 2 == 0 ? Teal : Purple, 7, s => s.Ell(t.X, t.Y, 7.6, 7.6), p => p.Set(.95, s => s.Ell(t.X - 2.4, t.Y - 3, 2.3, 2))); }
        f.Add(Teal, 21, s => s.Tube([25, 21, 24, 32], -12, 6, -14, 40, -8, 70, -2, 104), Scales(30, 120, 44));
        f.Add(Teal, 24, s => s.Blob(-46, -2, -42, -26, -18, -36, 10, -32, 26, -16, 28, 4, 20, 22, -4, 32, -32, 26), p => p.Hair(260, 7, .6, .12, 5, (a, b) => Ang(P(30, 0), P(a, b)), 20));
        f.Add(Pearl, 7, s => s.Blob(-10, 6, 4, 2, 22, 4, 28, 12, 18, 22, 2, 22, -14, 15), p => p.Hair(60, 5, .4, .1, 3, (a, b) => 180));
        f.Add(Gold, 4, s => s.Blob(-36, -28, -8, -30, 20, -20, 30, -12, 28, -6, 6, -16, -14, -21, -36, -20), p => p.Line(-.25, .7, -34, -25, -8, -25, 16, -16)); f.Add(Pearl, 4, s => s.Blob(-14, -19, 4, -17, 24, -9, 30, -3, 14, -6, -4, -9, -18, -12));
        // small hard beak, held high
        f.Add(Pearl, 9, s => s.Blob(18, -8, 34, -10, 52, 0, 62, 16, 60, 28, 52, 20, 40, 15, 20, 14), p => p.Line(-.32, 1, 20, 9, 38, 9, 52, 17).Shade(-.5, .5, s => s.Ell(32, -2, 3, 1.5, 10)).Line(.2, .8, 24, -5, 38, -5, 50, 3)); f.Add(Pearl, 5, s => s.Blob(18, 14, 38, 16, 50, 21, 40, 25, 20, 23), p => p.Shade(-.18, 0, s => s.Poly(0, 0, 80, 0, 80, 40, 0, 40)));
        // half closed, painted eye
        f.Add(Ink, 3, s => s.Blob(-16, -2, -6, -9, 8, -8, 16, 0, 8, 6, -6, 6)); f.Add(White, 0, s => s.Blob(-11, 0, -3, -3, 7, -3, 13, 1, 5, 5, -5, 5), null, shadow: 0); f.Add(Gold, 0, s => s.Ell(4, .6, 4.6, 4.2), p => p.Set(.62, s => s.Ell(4, 0, 9, 9)).Mark(Black, s => s.Ell(4.6, .8, 2.1, 2.7)).Mark(White, s => s.Ell(2.6, -.8, 1.1, 1)), shadow: 0);
        f.Add(Purple, 5, s => s.Blob(-20, 0, -12, -12, 4, -14, 18, -5, 17, -.6, 4, -2.6, -8, -2), p => p.Line(.24, .8, -12, -7, 2, -9.6, 14, -4)); f.Add(Violet, 0, s => s.Poly(-14, 2, -30, -2, -26, 2, -34, 6, -12, 5), shadow: 0);
    }
    static void Hands(Fig f)
    {
        foreach (bool r in new[] { true, false })
        {
            Pt h = r ? P(96, 120) : P(-104, 130); double d = r ? 1 : -1;
            f.Add(Purple, 14, s => s.Blob(d * 44, 96, d * 66, 104, d * 92, 134, d * 120, 144, d * 128, 176, d * 108, 206, d * 90, 176, d * 62, 156), p => { p.Line(-.2, 1.2, d * 60, 116, d * 84, 146, d * 106, 158, d * 112, 190).Line(.16, 1, d * 64, 114, d * 88, 142, d * 110, 154); p.Band(Gold, 2, d * 120, 144, d * 128, 176, d * 108, 206); });
            f.Add(Teal, 6, s => s.Tube([9, 8], h.X + d * 14, h.Y + 28, h.X + d * 2, h.Y + 6)); f.In(h.X + d * 9, h.Y + 18, d * 28, 1, false, () => f.Add(Gold, 5, s => s.Blob(-11, -6, 11, -6, 12, 7, -12, 7), p => p.Line(-.3, .8, -12, 0, 12, 0)));
            Grip(f, Teal, h, r ? -46 : 226, 1.15, !r);
        }
    }
}

using ForgeCore;
using static TitleForge.Geo;
using static TitleForge.Kit;
namespace TitleForge;

/// <summary>Synth Hawk in his dive: chrome, neon and one straight line of light. Flies to the right; the origin is his chest.</summary>
public static class Hawk
{
    static readonly Tone Navy = Tone.Of(.2, "060822", "101648", "1E2A7C", "3048B8", "4C78E8", "8CC0FF", "E8FAFF"), Night = Tone.Of(.2, "06061A", "0E1030", "1A1E50", "2C3478", "4858AC", "8096E0", "D8E8FF"), Pink = Tone.Of(.2, "3A0630", "7C0E54", "C01E78", "FF3DA5", "FF80C4", "FFC4E4", "FFF0FA"), Chrome = Tone.Of(.5, "10142A", "2C3860", "5C70A0", "98B0D4", "D0E4F6", "FFFFFF"),
        Beak = Tone.Of(.5, "4A1C08", "94480C", "DC8A14", "FFBC30", "FFE07C", "FFF8D4"), Breast = Tone.Of(0, "1E2656", "46589A", "8CA2D8", "CADAF6", "F4FAFF", "FFFFFF"), Cyan = Tone.Flat("5CF0FF"), Hot = Tone.Flat("F4FFFF"), Key = Tone.Flat("F6FAFF");
    static readonly Tone Visor = Tone.Of(0, "FF3DA5", "FF5E9C", "FF8A7A", "B060FF", "5AA8FF", "4CF0FF", "E4FFFF");

    public static void Draw(Fig f)
    {
        Wing(f, P(24, -26), -84, true); Leg(f, true); Leg(f, false); Body(f); ArmFar(f); Head(f); Keytar(f); Wing(f, P(-4, -14), -148, false); ArmNear(f);
    }
    static void Wing(Fig f, Pt at, double deg, bool far)
    {
        double k = far ? .88 : 1, dv = far ? -.12 : 0;
        for (int i = 0; i < 9; i++) { double a = deg - 14 + i * 9.5, l = (168 - i * 9) * k; Tone t = i % 4 == 2 ? Pink : i % 2 == 0 ? Navy : Night; f.Glow(i % 4 == 2 ? "FF3DA5" : "35E6FF", .16, 5, s => s.Tube([3, 2], at.X, at.Y, (at + Dir(a, l)).X, (at + Dir(a, l)).Y)); Feather(f, t, at + Dir(a, 26 * k), at + Dir(a, l), 10 * k, -5, dv, (p, At) => p.Mark(i % 4 == 2 ? Hot : Cyan, s => s.Tube([.8, .9, .5], Flat([At(.35, .95), At(.7, .92), At(1, .05)]))), point: .1); }
        for (int i = 0; i < 7; i++) { double a = deg - 8 + i * 11; Feather(f, i % 3 == 1 ? Pink : Navy, at + Dir(a, 8), at + Dir(a, (88 - i * 4) * k), 9.5 * k, -3, dv + .06, point: .1); }
        // chrome arm of the wing
        f.Add(Chrome, 8, s => s.Tube([9, 8, 6.5, 2], Flat([at, at + Dir(deg - 4, 34 * k), at + Dir(deg - 14, 66 * k), at + Dir(deg - 20, 100 * k)])), p => { if (far) p.Shade(-.2, 0, s => s.Ell(at.X, at.Y, 200, 200)); p.Band(Cyan, 1, Flat([at, at + Dir(deg - 4, 34 * k), at + Dir(deg - 14, 66 * k), at + Dir(deg - 20, 96 * k)])); }); if (!far) f.Add(Chrome, 10, s => s.Ell(at.X, at.Y, 12, 12), p => p.Mark(Night, s => s.Ell(at.X, at.Y, 6, 6)).Mark(Cyan, s => s.Ell(at.X, at.Y, 3.4, 3.4)));
    }
    static void Leg(Fig f, bool far)
    {
        double o = far ? 14 : 0, dv = far ? -.14 : 0; Pt h = P(-30 + o, 34 - o * .6), k = P(-66 + o * 1.4, 74 - o), a = P(-104 + o * 2.4, 66 + o * .2);
        f.Add(Navy, 13, s => { s.Tube([18, 17, 11], Flat([h, Mix(h, k, .5), k])); s.Tufts(6, 14, 4, 0, 4, k.X - 14, k.Y + 6, k.X - 2, k.Y + 14); }, p => p.Shade(dv, 0, s => s.Ell(0, 0, 300, 300)).Hair(80, 10, .7, .14, 4, (x, y) => 130)); f.Add(Chrome, 6, s => s.Tube([6.6, 5.4], Flat([k, a])), p => p.Shade(dv, 0, s => s.Ell(0, 0, 300, 300)).Band(Cyan, .9, Flat([k, a]))); f.Add(Chrome, 7, s => s.Ell(k.X, k.Y, 8, 8));
        foreach (double d in new[] { 150.0, 182, 214 }) { Pt m = a + Dir(d, 15), e = m + Dir(d + 34, 13); f.Add(Chrome, 4, s => s.Tube([4.4, 3.6, .6], Flat([a, m, e])), p => p.Shade(dv, 0, s => s.Ell(0, 0, 300, 300))); f.Glow("35E6FF", .4, 2, s => s.Ell(e.X, e.Y, 2, 2)); }
    }
    static void Body(Fig f)
    {
        for (int i = 0; i < 5; i++) Feather(f, i % 2 == 0 ? Navy : Pink, P(-34, 34), P(-34, 34) + Dir(158 + i * 11, 70 - Math.Abs(i - 2) * 6), 8, 0, -.06, point: .1);
        f.Add(Navy, 24, s => s.Blob(34, -34, 46, -10, 34, 22, 4, 46, -30, 54, -42, 36, -28, 6, 0, -26), p => p.Hair(160, 11, .9, .13, 5, (a, b) => 135)); f.Add(Breast, 16, s => { s.Blob(40, -26, 46, -4, 34, 20, 8, 38, 6, 20, 22, -4); s.Tufts(5, 14, 4, 0, 6, 34, 22, 8, 38); }, p => p.Hair(90, 9, .7, .1, 3, (a, b) => 130));
        f.In(4, 8, -42, 1, false, () => f.Add(Chrome, 7, s => s.Poly(-34, -7, 34, -7, 34, 4, -34, 4), p => p.Band(Cyan, 1, -34, -1.6, 34, -1.6)));
    }
    static void ArmFar(Fig f) { f.Add(Navy, 10, s => s.Tube([13, 11], 34, -14, 70, 2), p => p.Shade(-.14, 0, s => s.Ell(0, 0, 300, 300))); f.Add(Chrome, 6, s => s.Tube([8, 6], 70, 2, 96, 34), p => p.Shade(-.1, 0, s => s.Ell(0, 0, 300, 300))); }
    static void Keytar(Fig f) => f.In(72, 32, 22, 1, false, () =>
    {
        f.Glow("35E6FF", .95, 13, s => s.Tube([5, 5, 2], 40, 0, 168, -3)); f.Glow("FF3DA5", .4, 20, s => s.Tube([4, 4, 2], 40, 0, 160, -3));
        f.Add(Hot, 0, s => s.Poly(34, -9, 140, -8, 176, -1, 142, 4, 34, 9), p => p.Mark(Cyan, s => s.Poly(34, 2, 146, -1, 176, -1, 142, 5, 34, 10)).Mark(Visorish, s => s.Poly(34, -10, 140, -9, 146, -6.4, 34, -6)), shadow: 0);
        f.Add(Violet, 6, s => s.Poly(-44, -15, 34, -13, 44, -4, 40, 13, -40, 15, -50, 4), p => p.Band(Cyan, 1, -44, -13, 34, -11)); f.Add(Key, 0, s => s.Poly(-32, -8, 26, -7, 26, 6, -32, 7), p => { for (int i = 0; i < 9; i++) p.Mark(Ink, s => s.Poly(-26.5 + i * 6, -9, -25.5 + i * 6, -9, -25.5 + i * 6, 9, -26.5 + i * 6, 9)); foreach (int i in new[] { 0, 1, 3, 4, 5, 7, 8 }) p.Mark(Ink, s => s.Poly(-28 + i * 6, -9, -24 + i * 6, -9, -24 + i * 6, 1, -28 + i * 6, 1)); }); f.Add(Chrome, 4, s => s.Poly(34, -12, 41, -13, 43, 12, 36, 13)); f.Add(Chrome, 4, s => s.Tube([4.4, 4, 6], -48, 0, -70, 3, -78, 6));
    });
    static readonly Tone Visorish = Tone.Flat("FF7CC8"), Violet = Tone.Of(.3, "1C0840", "3A1480", "5B2BC4", "8A5CF0", "C4A4FF", "F4ECFF");
    static void ArmNear(Fig f)
    {
        f.Add(Navy, 13, s => s.Tube([16, 14, 11], 4, 4, 26, 34, 38, 40), p => p.Hair(70, 9, .7, .13, 4, (a, b) => 50)); f.Add(Chrome, 7, s => s.Tube([9, 8, 7], 34, 38, 48, 38, 60, 32), p => p.Band(Cyan, 1, 34, 38, 48, 38, 60, 32)); f.Add(Chrome, 11, s => s.Blob(-14, -20, 10, -26, 28, -8, 24, 16, 2, 18, -14, 4), p => p.Band(Cyan, 1.1, -12, 2, 4, 13, 24, 12).Line(-.3, 1, -8, -12, 8, -14, 22, 0)); Spike(f, Chrome, -8, -12, 205, 34, 8);
        Grip(f, Chrome, P(64, 28), 22, 1.15);
    }
    static void Head(Fig f) => f.In(58, -58, 14, 1.18, false, () =>
    {
        foreach (var (a, l, t) in new[] { (184.0, 74.0, Navy), (168, 60, Pink), (200, 84, Navy), (216, 70, Pink), (228, 76, Navy), (150, 46, Navy) }) Feather(f, t, P(-8, -6), P(-8, -6) + Dir(a, l), 8.5, 3, 0, (p, At) => p.Mark(t == Pink ? Hot : Cyan, s => s.Tube([.7, .4], Flat([At(.3, .95), At(.7, .9), At(1, 0)]))), point: .05);
        f.Add(Navy, 20, s => s.Blob(-32, 2, -30, -22, -8, -34, 18, -30, 30, -14, 28, 8, 14, 26, -10, 28, -28, 18), p => p.Hair(160, 9, .7, .12, 5, (a, b) => Ang(P(34, 0), P(a, b)))); f.Add(Breast, 9, s => { s.Blob(-14, 8, 6, 2, 24, 6, 20, 20, 4, 28, -14, 24); s.Tufts(4, 9, 3, 180, 3, -14, 12, -12, 26, 2, 30); });
        f.Add(Beak, 10, s => s.Blob(20, -6, 38, -8, 54, 0, 64, 16, 62, 30, 54, 20, 42, 13, 22, 12), p => p.Line(-.34, 1.1, 22, 8, 40, 7, 54, 16).Shade(-.5, .5, s => s.Ell(34, -1, 3, 1.6, 10))); f.Add(Beak, 5, s => s.Blob(20, 11, 38, 14, 48, 19, 38, 24, 20, 20), p => p.Shade(-.2, 0, s => s.Ell(0, 0, 100, 100)));
        // the visor: one band of sunset
        f.Glow("4CF0FF", .5, 7, s => s.Poly(-26, -20, 38, -16, 36, -2, -26, -4)); f.Add(Visor, 0, s => s.Blob(PixelCanvas.Smooth(Pts(-30, -21, 0, -22, 34, -18, 43, -13, 38, -2, 24, 2, -4, 0, -30, -4), 2)), p => { for (int i = 0; i < 26; i++) p.Set(1 - i / 25.0, s => s.Poly(-40, -23 + i, 60, -23 + i, 60, -21.8 + i, -40, -21.8 + i)); p.Mark(Hot, s => s.Poly(6, -24, 12, -24, 4, 4, -2, 4).Poly(16, -24, 18, -24, 10, 4, 8, 4)); }, seam: 1.3);
    });
}

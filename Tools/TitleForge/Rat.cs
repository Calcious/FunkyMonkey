using ForgeCore;
using static TitleForge.Geo;
using static TitleForge.Kit;
namespace TitleForge;

/// <summary>Punk Rat in mid-leap: rusty katana up, bin lid in front, all teeth. Faces right; the origin is his chest.</summary>
public static class Rat
{
    static readonly Tone Fur = Tone.Of(0, "14131C", "2E2D3A", "545463", "82828F", "B2B2BE", "DEDEE8", "FFFFFF"), Pink = Tone.Of(.1, "3A1018", "743240", "AE5E68", "DA8E90", "F6BEB4", "FFE8DA"), Hawk = Tone.Of(.1, "4A0428", "940C4C", "DA1C68", "FF3E86", "FF86AE", "FFCADA", "FFF4F8"), Leather = Tone.Of(.35, "05050A", "0C0C14", "181822", "2C2C3C", "4C4C64", "8888A6", "D8D8F0"),
        Purple = Tone.Of(0, "1A0438", "3C0C78", "6A1CB4", "A020F0", "C868FF", "ECBCFF"), Jean = Tone.Of(0, "0A0C18", "181E34", "2C3650", "46547A", "6E80A6", "A8B8D4"), Tin = Tone.Of(.35, "101218", "2A2E3A", "505664", "7E8694", "AEB6C2", "DEE4EA", "FFFFFF"), Rust = Tone.Of(.1, "2A120A", "5E2C14", "9A5020", "CC7C3A"), Tooth = Tone.Of(.2, "6A5432", "B09A62", "E6D8A0", "FFFAE0"), Toxic = Tone.Flat("2CFF8C"), Wrap = Tone.Of(0, "2E2A2A", "625A54", "9C9284", "CEC4B0", "F2EAD8"), Red = Tone.Flat("FF2E6E"), Mouth = Tone.Of(0, "1C0410", "5A0E22", "A8283C", "EC6A70");

    public static void Draw(Fig f)
    {
        Tail(f); Leg(f, true); Arm(f, true); Body(f); Leg(f, false); Sword(f); Head(f); Lid(f); Arm(f, false);
    }
    static void Tail(Fig f) { double[] v = [-26, 48, -66, 62, -98, 40, -96, 2, -122, -14, -140, 6]; var c = Curve(Pts(v)); f.Add(Pink, 8, s => s.Tube([9, 8, 6.6, 5, 3.4, 1], v), p => { for (int i = 0; i < 40; i++) { Pt a = On(c, i / 40.0), n = Unit(Norm(On(c, i / 40.0 + .02) - On(c, i / 40.0 - .02))); p.Line(-.22, .7, Flat([a - n * 10, a + n * 10])); } }); }
    static void Leg(Fig f, bool far)
    {
        Pt h = far ? P(14, 46) : P(-14, 48), k = far ? P(66, 52) : P(-36, 96), a = far ? P(58, 100) : P(-84, 116); double dv = far ? -.14 : 0, toe = far ? 14 : 62;
        f.Add(Jean, 14, s => s.Tube([20, 18, 14, 11], Flat([h, Mix(h, k, .55), k, Mix(k, a, .6)])), p => { p.Shade(dv, 0, s => s.Ell(0, 0, 400, 400)); Pt u = Unit(k - h), n = Norm(u); p.Line(-.22, 1.2, Flat([Mix(h, k, .2) + n * 8, Mix(h, k, .6) + n * 10, k + n * 5])).Line(-.2, 1.1, Flat([Mix(h, k, .3) - n * 6, Mix(h, k, .7) - n * 8, k])).Line(.18, 1, Flat([Mix(h, k, .2) + n * 2, Mix(h, k, .7) + n * 2])); p.Mark(Pink, s => s.Ell(k.X + 3, k.Y, 9, 6, Ang(h, k) + 90), dv); for (int i = -1; i < 2; i++) p.Mark(Wrap, s => s.Tube([.8], Flat([k + P(3 + i * 4, -8), k + P(4 + i * 4, 8)]))); });
        f.Add(Wrap, 8, s => s.Tube([10, 8], Flat([Mix(k, a, .55), a])), p => { p.Shade(dv, 0, s => s.Ell(0, 0, 400, 400)); Pt n = Norm(Unit(a - k)); for (int i = 0; i < 5; i++) { Pt q = Mix(k, a, .55 + i * .1); p.Line(-.26, .9, Flat([q - n * 12, q + n * 12 + Unit(a - k) * 3])); } });
        f.In(a, toe, () => { f.Add(Leather, 9, s => s.Blob(-14, -8, 4, -10, 20, -2, 34, 2, 36, 12, 14, 14, -14, 13), p => p.Shade(dv, 0, s => s.Ell(0, 0, 90, 90)).Mark(Wrap, s => s.Blob(24, 0, 36, 2, 38, 13, 24, 13)).Band(Wrap, 1, 0, -6, 8, 2).Band(Wrap, 1, 6, -8, 14, 0)); f.Add(Wrap, 2, s => s.Poly(-15, 12, 37, 11, 37, 16, -15, 17), p => p.Shade(dv, 0, s => s.Ell(0, 0, 90, 90))); });
    }
    static void Body(Fig f)
    {
        f.Add(Fur, 20, s => s.Blob(-24, -30, 10, -36, 30, -14, 30, 24, 16, 54, -20, 56, -34, 24), p => p.Hair(120, 8, .6, .12, 4, (a, b) => 90)); f.Add(Wrap, 14, s => s.Blob(-2, -24, 20, -24, 28, 10, 18, 48, -2, 48), p => { p.Line(-.2, 1, 6, -20, 10, 10, 6, 46).Line(-.16, 1, 16, -18, 20, 8, 14, 40); p.Band(Purple, 2, 4, 0, 12, -12, 20, 2).Band(Purple, 2, 3, -4, 12, -2, 22, -6); });
        f.Add(Leather, 14, s => { s.Blob(-30, -34, -6, -36, 4, -14, 2, 20, -4, 52, -30, 58, -46, 30, -42, -8); s.Tufts(6, 13, 4, 180, 5, -46, 34, -34, 60, -6, 56); }, p => { p.Line(-.2, 1.2, -26, -10, -22, 20, -26, 52).Line(.2, 1, -22, -12, -18, 18, -22, 50); p.Band(Purple, 1.8, -5, -35, 4, -14, 2, 20, -4, 52); foreach (var (x, y) in new[] { (-14.0, -22.0), (-10, -8), (-10, 8), (-12, 24), (-16, 40), (-36, 34) }) p.Set(.98, s => s.Ell(x, y, 2.2, 2.2)); p.Band(Toxic, 1.1, -34, 8, -28, -2, -22, 10).Band(Toxic, 1.1, -34, 4, -21, 5); }); f.Add(Leather, 9, s => s.Blob(12, -34, 28, -26, 36, 0, 30, 40, 24, 40, 24, 4), p => p.Band(Purple, 1.6, 12, -34, 24, 4, 24, 40));
        f.Add(Leather, 5, s => s.Tube([5.4, 5.4, 5.4], -32, 44, -4, 53, 26, 44), p => { for (int i = 0; i < 9; i++) p.Set(.95, s => s.Ell(-28 + i * 6.6, 45.6 + Math.Sin(i / 8.0 * 3.14) * 7, 2, 2)); });
        for (int i = 0; i < 9; i++) { double q = i / 8.0; f.In(-20 + q * 40, 54 + Math.Sin(q * 3.14) * 16, Math.Cos(q * 3.14) * 44, 1, false, () => f.Add(Tin, 1.5, s => s.Ell(0, 0, 4, 2.6).Cut.Ell(0, 0, 1.7, .8), shadow: .4)); }
    }
    static void Arm(Fig f, bool far)
    {
        Pt s0 = far ? P(20, -20) : P(-30, -18), e = far ? P(52, 4) : P(-74, -54), h = far ? P(82, -8) : P(-44, -104); double dv = far ? -.12 : 0;
        f.Add(Leather, 11, s => s.Tube([14, 13, 11], Flat([s0, Mix(s0, e, .5), e])), p => p.Shade(dv, 0, s => s.Ell(0, 0, 400, 400)).Line(.2, 1, Flat([Mix(s0, e, .2) + P(0, -5), Mix(s0, e, .8) + P(0, -4)]))); f.Add(Fur, 9, s => s.Tube([10, 9.4, 7], Flat([e, Mix(e, h, .5), h])), p => p.Shade(dv, 0, s => s.Ell(0, 0, 400, 400)).Hair(80, 7, .6, .14, 4, (a, b) => Ang(e, h)));
        f.In(Mix(e, h, .62), Ang(e, h), () => { f.Add(Leather, 4, s => s.Blob(-6, -11, 6, -10, 8, 0, 6, 10, -6, 11, -4, 0)); for (int i = 0; i < 3; i++) Spike(f, Tin, 0, -8 + i * 8, far ? 60 : -70 + i * 12, 11, 3); });
        if (!far) { f.In(-30, -24, -16, 1, false, () => { foreach (double a in new[] { 170.0, 205, 240, 275 }) Spike(f, Tin, Math.Cos(a * Math.PI / 180) * 15, Math.Sin(a * Math.PI / 180) * 14, a, 20, 5.5); f.Add(Tin, 14, s => s.Ell(0, 0, 21, 19), p => { p.Shade(-.2, 0, s => s.Ell(0, 0, 14, 12.6).Cut.Ell(0, 0, 12.6, 11)).Mark(Purple, s => s.Ell(0, 0, 7, 6.4)).Mark(Rust, s => s.Ell(12, 8, 6, 4, 30)); }); }); Grip(f, Pink, P(-38, -112), Tilt, 1.35); }
    }
    const double Tilt = -42;
    static void Sword(Fig f) => f.In(-38, -112, Tilt, 1, false, () =>
    {
        f.Glow("C0FFE0", .3, 6, s => s.Tube([3, 1], 14, 0, 140, -8)); f.Add(Tin, 3.4, s => s.Poly(12, -5, 60, -6.4, 66, -3.6, 72, -7.4, 118, -10, 148, -14, 132, 0, 98, 2.4, 92, -.6, 86, 3.6, 40, 5, 12, 5), p => { for (int i = 0; i < 14; i++) p.Mark(Rust, s => s.Ell(16 + Rnd(i, 1) * 110, -7 + Rnd(i, 2) * 10, 3 + Rnd(i, 3) * 7, 1.4 + Rnd(i, 4) * 2.4, -4)); p.Set(1, s => s.Tube([.9, .7], 14, 4, 84, 2.6)).Set(1, s => s.Tube([.8, .4], 98, 1.4, 132, -1.4)); });
        f.Add(Wrap, 3.4, s => s.Tube([4, 4], 8, 0, -26, 0), p => { for (int i = 0; i < 7; i++) p.Line(-.35, .8, 6 - i * 5, -5, 2 - i * 5, 5); }); f.Add(Rust, 3, s => s.Blob(8, -10, 13, -9, 13, 9, 8, 10));
    });
    static void Lid(Fig f) => f.In(100, -4, 12, 1, false, () =>
    {
        for (int i = 0; i < 10; i++) { double a = i * 36 + 10; Spike(f, Tin, Math.Cos(a * Math.PI / 180) * 30, Math.Sin(a * Math.PI / 180) * 38, a, 19, 5); }
        f.Add(Tin, 18, s => s.Ell(0, 0, 33, 42), p => { foreach (double r in new[] { .84, .62 }) p.Shade(-.26, 0, s => s.Ell(0, 0, 33 * r, 42 * r).Cut.Ell(0, 0, 33 * r - 1.8, 42 * r - 1.8)).Shade(.2, 0, s => s.Ell(0, 0, 33 * r - 1.8, 42 * r - 1.8).Cut.Ell(0, 0, 33 * r - 3.2, 42 * r - 3.2)); p.Mark(Purple, s => s.Ell(0, 0, 24, 31).Cut.Ell(0, 0, 20.6, 27)); foreach (double x in new[] { -9.0, 0, 9 }) p.Mark(Toxic, s => s.Tube([1, 2, .8], x + 8, -18, x, 0, x - 7, 19)); p.Mark(Rust, s => s.Ell(-22, 22, 7, 4, 50).Ell(18, -30, 5, 3, 50)); p.Hair(80, 9, .4, .14, 5, (a, b) => 40, 180); });
    });
    static void Head(Fig f) => f.In(26, -66, -4, 1, false, () =>
    {
        // far ear, crest of glue and dye
        f.Add(Pink, 7, s => s.Ell(6, -34, 12, 14, 10), p => p.Shade(-.16, 0, s => s.Ell(0, 0, 100, 100)));
        foreach (var (x, y, a, l) in new[] { (22.0, -24.0, -56.0, 40.0), (12, -30, -72, 52), (0, -33, -88, 60), (-13, -31, -106, 60), (-25, -23, -126, 54), (-33, -10, -148, 46), (-36, 4, -168, 36) }) f.In(x, y, a, 1, false, () => f.Add(Hawk, 8, s => s.Poly(PixelCanvas.Smooth(Pts(-6, -10, l * .5, -6, l, 0, l * .5, 6, -6, 10), 3)), p => p.Line(-.22, .9, 0, -3, l * .4, -2, l * .85, 0).Line(.2, .8, 0, 2, l * .4, 2, l * .85, 0).Line(-.2, .8, 0, 6, l * .4, 4, l * .8, 1)));
        // open lower jaw
        f.Add(Fur, 8, s => s.Blob(-4, 12, 14, 18, 40, 22, 54, 20, 52, 30, 34, 36, 10, 34, -8, 26), p => p.Hair(40, 6, .5, .1, 4, (a, b) => 180)); f.Add(Mouth, 5, s => s.Blob(8, 4, 40, 8, 60, 10, 56, 22, 34, 27, 12, 22), p => p.Shade(-.24, 0, s => s.Ell(0, 0, 100, 100))); f.Add(Mouth, 4, s => s.Blob(18, 20, 36, 15, 52, 18, 50, 24, 32, 28), p => p.Shade(.24, 0, s => s.Ell(30, 20, 60, 60)));
        f.Add(Fur, 19, s => { s.Blob(-36, 2, -32, -20, -12, -32, 12, -28, 32, -16, 56, -6, 74, 0, 76, 9, 60, 14, 34, 13, 14, 14, -2, 24, -22, 24); s.Tufts(5, 13, 4, 180, 3, -36, 0, -32, 18, -18, 28); }, p =>
        {
            p.Hair(260, 8, .6, .13, 5, (a, b) => 182 + b * .8, 20).Shade(-.18, 5, s => s.Tube([3, 5, 2], 22, 6, 44, 8, 66, 9)).Line(-.24, .9, 36, -8, 42, -3, 40, 3).Line(-.22, .8, 46, -5, 51, -1, 49, 4); p.Line(-.3, 1, -8, -26, -2, -16, -6, -8).Mark(Pink, s => s.Tube([1], -4, -26, 2, -14, -3, -6), .1);
        });
        f.Add(Pink, 6, s => s.Ell(77, 2, 6.6, 5.6, 10), p => p.Shade(-.5, 0, s => s.Ell(79, 4, 1.8, 1.2)));
        foreach (var (x, y, w, l) in new[] { (62.0, 11.0, 5.2, 19.0), (53, 12, 5, 17) }) f.Add(Tooth, 4, s => s.Blob(x - w, y, x + w, y - 1, x + w * .8, y + l, x - w * .8, y + l), p => p.Line(-.16, .6, x, y + 2, x, y + l - 3)); foreach (var (x, u) in new[] { (42.0, 1), (34, 1), (26, 1), (20, 1), (38, -1), (46, -1), (30, -1) }) f.Add(Tooth, 2, s => { if (u > 0) s.Poly(x - 4, 12, x + 4, 12, x, 20); else s.Poly(x - 3.4, 27, x + 3.4, 26, x + .4, 18); }, shadow: .4);
        // near ear, torn and ringed
        f.Add(Pink, 10, s => s.Ell(-18, -26, 19, 21, -14).Cut.Poly(-44, -40, -27, -34, -42, -27), p => p.Shade(-.36, 2, s => s.Ell(-15, -24, 11.5, 13.5, -14)).Shade(.16, 2, s => s.Ell(-13, -20, 6, 7, -14)).Line(-.2, .7, -20, -34, -17, -26, -19, -16)); f.Add(Gold, 1.6, s => s.Ell(-33, -14, 5, 5).Cut.Ell(-33, -14, 2.8, 2.8)); f.Add(Gold, 1.6, s => s.Ell(-37, -22, 4.4, 4.4).Cut.Ell(-37, -22, 2.4, 2.4));
        // mad eye under a black brow
        f.Glow("FF2E6E", .7, 6, s => s.Ell(17, -9, 7, 6), true); f.Add(Leather, 0, s => s.Blob(2, -10, 12, -18, 28, -12, 31, -4, 20, 1, 8, -1), p => p.Set(.05, s => s.Ell(0, 0, 100, 100)), shadow: .2); f.Add(White, 0, s => s.Ell(18, -8, 8.4, 6.6, 14), null, shadow: 0); f.Add(Red, 0, s => s.Ell(20, -7.6, 4.8, 4.8).Cut.Ell(20.6, -7.4, 1.6, 2), null, shadow: 0, seam: .4); f.Add(Black, 0, s => s.Ell(20.6, -7.4, 1.6, 2), null, shadow: 0, seam: 0); f.Add(Leather, 3, s => s.Blob(0, -20, 14, -20, 34, -9, 33, -5, 16, -13, 2, -14));
        foreach (var (y, l) in new[] { (6.0, -10.0), (9, 4), (4, -24) }) f.Add(White, 0, s => s.Tube([.6, .2], 58, y, 78, y + l * .5, 96, y + l), null, shadow: 0, seam: 0);
        f.In(-14, 32, 24, 1, false, () => { f.Add(Leather, 5, s => s.Blob(-20, -6, 0, -3, 20, -7, 21, 4, 0, 8, -20, 5)); for (int i = 0; i < 5; i++) Spike(f, Tin, -16 + i * 8, 2, 90 - (i - 2) * 9, 12, 3.4); });
    });
}

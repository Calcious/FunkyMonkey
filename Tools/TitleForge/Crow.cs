using ForgeCore;
using static TitleForge.Geo;
using static TitleForge.Kit;
namespace TitleForge;

/// <summary>Kurt Crowbain: a grunge vulture in the middle of a scream. Faces right; the origin is his eye.</summary>
public static class Crow
{
    static readonly Tone Skin = Tone.Of(.12, "2A1014", "5A2A2C", "8E4E48", "BC7A68", "DDA68C", "F6D2B4", "FFF2DC"), Bone = Tone.Of(.35, "1E1A18", "443C34", "766A5A", "A89A80", "D4C8A6", "F2EACC", "FFFFF0"), Hair = Tone.Of(.1, "2C160C", "5E3414", "96602A", "C98E44", "EABB68", "FFE2A0", "FFFAD8"),
        Wool = Tone.Of(0, "0A120C", "1A2A18", "324626", "536B38", "7C9250", "AEBE7C", "E2E8BC"), Ruff = Tone.Of(0, "26241F", "545044", "8A8470", "B8B296", "DED8BC", "FCF8E2"), Plank = Tone.Of(.1, "1C0C08", "46200F", "7A3C1A", "AC602E", "D48C4C", "F2BC80", "FFE8C0"),
        Rust = Tone.Of(.25, "1A120E", "42291C", "7A4428", "A8683E", "BFA08A", "DCD4C4", "FFFFFA"), Steel = Tone.Of(.3, "12161A", "2C3638", "546262", "869290", "B6C0B8", "E2E8DC", "FFFFFA"), Plaid = Tone.Of(0, "16060A", "3C1014", "701C20", "A03230", "CC5A48", "EE967C"), Mouth = Tone.Of(.1, "1A0408", "4A0E16", "8E2028", "CC4A48", "F08A78"), Wing = Tone.Of(0, "08090A", "12161A", "222A2E", "38444A", "586870", "8A9CA2");

    public static void Draw(Fig f)
    {
        Wings(f); Body(f); Neck(f); Head(f); Guitar(f); Arms(f);
    }
    static void Wings(Fig f) { for (int i = 0; i < 9; i++) { double a = 196 + i * 11, l = 150 - Math.Abs(i - 4) * 10; Feather(f, Wing, P(-50, 130), P(-50, 130) + Dir(a, l), 14, 8, -.04); } for (int i = 0; i < 6; i++) Feather(f, Wing, P(-50, 134), P(-50, 134) + Dir(200 + i * 15, 92), 13, 5, .06); }
    static void Guitar(Fig f) => f.In(20, 236, Slant, 1, false, () =>
    {
        // rusty red body with one horn missing, two pickups, tape
        f.Add(Paintwork, 16, s => s.Blob(-52, -34, -30, -48, -4, -40, 10, -22, 30, -34, 46, -24, 36, -8, 38, 10, 52, 30, 28, 38, 4, 28, -22, 46, -50, 36, -60, 2), p => { for (int i = 0; i < 16; i++) p.Mark(Rust, s => s.Ell(-52 + Rnd(i, 1) * 96, -40 + Rnd(i, 2) * 80, 2 + Rnd(i, 3) * 8, 2 + Rnd(i, 4) * 4, Rnd(i, 5) * 90)); p.Hair(120, 9, .5, .12, 4, (a, b) => 20, 100).Mark(Bone, s => s.Blob(-34, 8, 0, 6, 22, 14, 2, 26, -26, 34)); });
        foreach (double x in new[] { -22.0, 0 }) f.Add(Steel, 3, s => s.Poly(x - 5, -13, x + 5, -13, x + 5, 13, x - 5, 13), p => { for (int i = 0; i < 4; i++) p.Set(.95, s => s.Ell(x, -8 + i * 5.4, 1.4, 1.4)); }); f.Add(Steel, 3, s => s.Poly(-46, -11, -40, -11, -40, 11, -46, 11)); Stud(f, Bone, -30, 28, 4); Stud(f, Bone, -14, 30, 4);
    });
    static readonly Tone Paintwork = Tone.Of(.3, "2A0A08", "5C1A10", "983218", "CC5628", "EE8A4C", "FFC48C", "FFF0D0");
    const double Slant = -121;
    static Pt OnNeck(double t) => P(20, 236) + Dir(Slant, t);
    static void Blade(Fig f) => f.In(OnNeck(34).X, OnNeck(34).Y, Slant, 1, false, () =>
    {
        // the neck is a rusted saw of a blade
        f.Glow("D8E8A0", .25, 8, s => s.Tube([6, 6, 3], 0, 0, 230, 0)); var up = new List<Pt> { P(-10, -10) }; for (int i = 0; i < 12; i++) { up.Add(P(10 + i * 17, -10 + i * .1)); up.Add(P(20 + i * 17, -15 + Rnd(i, 4) * 3)); } up.AddRange([P(226, -9), P(252, 2), P(222, 9), P(-10, 11)]);
        f.Add(Steel, 7, s => s.Poly(up), p =>
        {
            for (int i = 0; i < 34; i++) p.Mark(Rust, s => s.Ell(Rnd(i, 1) * 230, -14 + Rnd(i, 2) * 25, 3 + Rnd(i, 3) * 7, 2 + Rnd(i, 5) * 3, Rnd(i, 6) * 60)); p.Hair(220, 10, .4, .13, 5, (a, b) => 0, 50); p.Set(.95, s => s.Tube([.8, .8], -6, 9.6, 222, 7.6));
            for (int i = 0; i < 11; i++) p.Shade(-.36, 0, s => s.Poly(14 + i * 19, -9, 16 + i * 19, -9, 16 + i * 19, 9, 14 + i * 19, 9)); for (int i = 0; i < 3; i++) p.Shade(.32, 0, s => s.Tube([.6], -6, -4 + i * 4, 224, -3 + i * 3));
        });
        for (int i = 0; i < 3; i++) { Stud(f, Bone, 182 + i * 15, -17, 4); Stud(f, Bone, 186 + i * 13, 13, 4); }
    });
    static void Body(Fig f)
    {
        f.Add(Wool, 30, s => s.Blob(-84, 118, -50, 88, 0, 92, 46, 96, 78, 122, 92, 170, 90, 270, -100, 270, -104, 176), p =>
        {
            for (int i = 0; i < 24; i++) p.Line(-.12, 1, -100 + i * 8.4, 96, -104 + i * 8.8, 180, -102 + i * 9, 270); p.Hair(420, 6, .5, .12, 4, (a, b) => 90, 60);
        });
        f.Add(Plaid, 12, s => s.Blob(-4, 108, 34, 108, 40, 180, 30, 270, -20, 270, -16, 180), p => { for (int i = 0; i < 6; i++) p.Shade(-.26, 0, s => s.Poly(-20, 122 + i * 26, 46, 120 + i * 26, 46, 131 + i * 26, -20, 133 + i * 26)); foreach (double x in new[] { -4.0, 12, 28 }) p.Shade(-.2, 0, s => s.Tube([4, 4], x, 100, x - 2, 270)); foreach (double x in new[] { 4.0, 20 }) p.Shade(.3, 0, s => s.Tube([.7, .7], x, 100, x - 2, 270)); });
        // plank armour on the near shoulder, tied with rope
        f.In(-66, 122, -24, 1, false, () =>
        {
            for (int i = 0; i < 4; i++) f.In(0, 34 - i * 17, -3 + i * 4, 1, false, () => f.Add(Plank, 8, s => s.Poly(-46 + i * 4, -10, -20, -13, 24, -12, 44 - i * 3, -8, 42 - i * 3, 9, 10, 12, -30, 11, -48 + i * 4, 8), p => { p.Hair(130, 22, .6, .17, 7 + i, (a, b) => 0, 12); p.Line(-.3, 1, -30, -4, -4, -2, 22, -5).Shade(-.4, 0, s => s.Ell(-24, 2, 3, 2)); Set(p, -36, 0); Set(p, 32, 0); }));
            foreach (double x in new[] { -22.0, 20 }) f.Add(Hair, 3, s => s.Tube([3.2, 3.2, 3.2], x - 3, -28, x - 6, 6, x, 46), p => { for (int i = 0; i < 12; i++) p.Line(-.3, .7, x - 9, -26 + i * 6.4, x + 4, -30 + i * 6.4); });
        });
        static void Set(Part p, double x, double y) => p.Shade(-.4, 1, s => s.Ell(x + 1, y + 1, 3, 3)).Set(.9, s => s.Ell(x, y, 1.9, 1.9));
        f.Add(Ruff, 14, s => { s.Blob(-52, 78, -20, 62, 24, 66, 50, 86, 44, 110, 6, 118, -40, 110); s.Tufts(17, 34, 6, 180, 9, -54, 86, -40, 116, 4, 126, 44, 112, 54, 88); }, p => p.Hair(320, 14, .7, .15, 5, (a, b) => 90 - a * .7, 24).Shade(-.26, 10, s => s.Ell(-4, 74, 26, 14)));
    }
    static void Neck(Fig f) => f.Add(Skin, 18, s => s.Tube([26, 21, 21, 25], -14, 8, -28, 40, -18, 66, -2, 96), p => { for (int i = 0; i < 8; i++) p.Line(-.22, 1.2, -52, 26 + i * 9, -26, 33 + i * 9, 6, 27 + i * 9).Line(.14, 1, -50, 29 + i * 9, -26, 36 + i * 9, 6, 30 + i * 9); p.Shade(-.2, 8, s => s.Tube([5, 5, 5], 6, 22, 0, 48, 14, 84)); });

    static void Lock(Fig f, double w, double dv, params double[] v) => f.Add(Hair, w, s => s.Tube([w * .7, w, w * .8, .6], v), p => { var c = Curve(Pts(v)); p.Shade(dv, 0, s => s.Poly(-300, -300, 300, -300, 300, 300, -300, 300)); foreach (double o in new[] { -.45, 0, .45 }) p.Shade(o == 0 ? .16 : -.15, 0, s => s.Tube([.5, .8, .3], c.Select((q, i) => q + Unit(Norm(c[Math.Min(c.Count - 1, i + 1)] - c[Math.Max(0, i - 1)])) * (o * w)).ToList())); });
    static void Head(Fig f)
    {
        // hair torn back by his own noise
        foreach (var (w, dv, v) in new (double, double, double[])[] { (9, -.16, [-22, -34, -60, -50, -92, -34, -128, -44]), (9, -.14, [-26, -26, -62, -26, -88, -4, -120, -4]), (10, -.12, [-30, -12, -58, 2, -76, 30, -104, 40]), (9, -.14, [-10, -42, -40, -76, -74, -80, -102, -100]), (8, -.1, [2, -44, -14, -84, -44, -102, -60, -130]), (9, -.12, [-32, 0, -50, 24, -58, 52, -82, 74]) }) Lock(f, w, dv, v);
        // lower beak, tongue, throat
        f.Add(Mouth, 10, s => s.Blob(6, 2, 40, 0, 58, 20, 44, 44, 12, 40), p => p.Shade(-.3, 0, s => s.Poly(-20, -20, 90, -20, 90, 70, -20, 70))); f.Add(Mouth, 5, s => s.Blob(14, 32, 34, 24, 56, 28, 66, 36, 48, 38, 22, 42), p => p.Shade(.16, 0, s => s.Poly(-20, -20, 90, -20, 90, 70, -20, 70)).Line(-.25, .8, 20, 35, 40, 30, 60, 34));
        f.Add(Bone, 8, s => s.Blob(2, 26, 16, 34, 40, 42, 64, 42, 78, 38, 70, 52, 46, 60, 18, 56, 0, 44), p => p.Line(.2, 1, 10, 36, 40, 45, 72, 42).Hair(60, 10, .5, .12, 5, (a, b) => 8));
        f.Add(Skin, 22, s => s.Blob(-38, -4, -34, -30, -10, -42, 14, -36, 26, -18, 24, 4, 14, 24, 12, 40, -10, 42, -30, 24), p => { p.Hair(120, 7, .5, .08, 3, (a, b) => 40, 60); p.Line(-.24, 1, -18, 14, -4, 22, 8, 18).Line(-.2, 1, -22, 22, -6, 32, 8, 28).Line(-.24, 1, 6, -24, 16, -18, 24, -20); });
        // the great hooked beak
        f.Add(Bone, 17, s => s.Blob(8, -16, 30, -30, 62, -32, 92, -16, 108, 10, 108, 42, 100, 60, 92, 40, 82, 22, 58, 12, 30, 12, 10, 14), p =>
        {
            p.Line(-.3, 1.3, 14, 8, 44, 4, 74, 12, 92, 34).Shade(-.16, 4, s => s.Tube([3, 5, 3], 84, 2, 98, 22, 100, 50)).Shade(-.66, .6, s => s.Ell(36, -13, 6.4, 3, -10)).Line(.24, .9, 28, -18, 38, -20, 46, -17); p.Hair(130, 12, .5, .1, 8, (a, b) => a > 80 ? 60 : 4).Line(-.26, .8, 62, -24, 66, -14, 62, -6).Line(-.2, .8, 78, -20, 84, -8, 82, 0);
        });
        // a wet, tired, furious eye
        f.Add(Paint, 4, s => s.Blob(-14, -6, -4, -15, 10, -13, 16, -2, 8, 9, -6, 9)); f.Glow("C8F0A0", .5, 6, s => s.Ell(0, -2, 6, 6), true);
        f.Add(White, 0, s => s.Ell(1, -2, 8.6, 7.6, 10), null, shadow: .2); f.Add(EyeT, 0, s => s.Ell(3, -2, 5, 5.4), p => p.Set(.55, s => s.Ell(3, -2, 9, 9)).Mark(Black, s => s.Ell(4, -2, 2, 2.4)).Mark(White, s => s.Ell(1, -4.6, 1.5, 1.3)), shadow: 0);
        f.Add(Skin, 3, s => s.Blob(-15, -4, -7, -11, 6, -8, 20, 4, 21, -8, 9, -21, -8, -22, -18, -13), p => p.Shade(-.18, 0, s => s.Poly(-30, -30, 30, -30, 30, 10, -30, 10)));
        foreach (var (w, dv, v) in new (double, double, double[])[] { (9, .0, [-4, -44, -30, -44, -50, -18, -52, 14, -70, 40]), (9, .04, [-8, -46, -44, -56, -76, -40, -100, -62]), (8, .02, [0, -46, -30, -72, -66, -64, -90, -80]), (8, .06, [4, -45, -12, -70, -40, -88, -46, -116]), (7, .03, [8, -42, 4, -72, -16, -92, -14, -116]), (7, .08, [2, -45, -24, -38, -34, -14, -30, 14, -40, 34]), (5, .1, [12, -40, 30, -56, 34, -78, 48, -92]), (5, .05, [6, -43, 22, -32, 22, -18, 32, -6]) }) Lock(f, w, dv, v);
    }
    static readonly Tone Paint = Tone.Of(0, "14060A", "2C1216", "4C2426", "6E3A38", "965A50"), EyeT = Tone.Of(0, "1C3A24", "3E7A4C", "86C878", "D8F8B0");
    static void Arms(Fig f)
    {
        Blade(f);
        f.Add(Wool, 16, s => s.Tube([24, 23, 18], -78, 140, -112, 178, -62, 150), p => { for (int i = 0; i < 6; i++) p.Line(-.16, 1.2, -96 + i * 5, 148 + i * 5, -104 + i * 6, 170 + i * 2, -92 + i * 7, 188 - i * 4); p.Hair(140, 6, .5, .12, 4, (a, b) => 60, 60); });
        Pt h = OnNeck(118); Grip(f, Skin, h, Slant, 1.8);
        // the other hand beats the strings
        f.Add(Wool, 16, s => s.Tube([24, 23, 18], 74, 146, 112, 200, 76, 232), p => { for (int i = 0; i < 5; i++) p.Line(-.16, 1.2, 90 + i * 4, 156 + i * 10, 108, 186 + i * 8, 84, 208 + i * 6); });
        f.In(48, 232, 168, 1, false, () => { f.Add(Skin, 9, s => s.Blob(-18, -11, -4, -14, 10, -11, 14, 0, 9, 11, -6, 13, -18, 9)); for (int i = 0; i < 4; i++) { double y = -9 + i * 6; Finger(f, Skin, 3.4, 8, y, 21, y + 2 - i, 28, y + 9 - i); } Finger(f, Skin, 3.6, -4, -11, 8, -18, 18, -16); });
    }
}

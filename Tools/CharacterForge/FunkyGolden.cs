using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Golden Era, the outfit for beating MC Bamboo: a black haori with a hood and a wide gold brocade hem, gold prayer beads as thick as a ship's rope,
/// one shoulder plate split from bamboo, and very wide cream hakama with a gold stripe.
/// The brocade is counted along the hem in whole pixels, so the pattern travels with the cloth and never crawls.
/// </summary>
public sealed partial class FunkyRig
{
    /// <summary>A band of gold between two points with a dark stitch every third pixel, inner edge darker.</summary>
    void Brocade(Part t, Pt a, Pt b, Pt inward, bool far, int wide = 3)
    {
        Pt u = inward * (1 / Math.Max(.01, inward.Length)); int n = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))));
        for (int w = wide - 1; w >= 0; w--) for (int i = 0; i <= n; i++) { Pt q = Mix(a, b, (double)i / n) + u * w; t.Dot(q, w == 1 && i % 3 == 1 ? (far ? HaoriFar.Dark : Look.Accent) : far ? Gold.Dark : w == 0 ? Gold.Mid : w == 1 ? Gold.Light : Gold.Dark); }
    }
    /// <summary>Haori tails: long and square, heavy with gold at the bottom.</summary>
    void GoldenTails(bool far, Func<double, double, double, Pt> at)
    {
        if (far) { g.Add(Mat.Cloth, HaoriFar.Line, t => { Pt a = at(9.6, 9, .9), b = at(5, 8, .9); t.Shape(new[] { at(3, -3, 0), at(6.6, -3, 0), at(9, 3, .4), a, b }).Form(HaoriFar, 0, 1); Brocade(t, a, b, new Pt(0, -1).Rotate(p.Roll), true, 2); }); return; }
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            Pt a = at(-.6, 10.5, .95), b = at(-6, 14.5, 1.15), c = at(-13.4, 13, 1.3), up = new Pt(0, -1).Rotate(p.Roll);
            t.Shape(new[] { at(-5, -4, 0), at(1.2, -3, 0), at(.8, 4, .5), a, b, c, at(-9, 3.6, .6) }).Form(Haori, 2, 1); t.Stroke(Haori.Dark, at(-2.4, -2, 0), at(-3.6, 5, .5)); t.Stroke(Haori.Light, at(-5.4, 0, 0), at(-8.6, 8, .9));
            Brocade(t, a, b, up, false); Brocade(t, b, c, up, false);
        });
    }
    void GoldenHaori()
    {
        // the hood lies on his back, gold inside
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(1, -21), T(-4, -21.6), T(-9, -18.4 - p.Lift * .15), T(-10.4 - p.Drag * .12, -13 - p.Lift * .2), T(-7, -11.4), T(-3, -14) }).Form(Haori, 2, 1); t.Free(Gold.Mid, T(-.5, -20.8), T(-4.4, -20.4), T(-7.6, -17.6)); });
        g.Add(Mat.Fur, Fur.Line, t => t.Shape(new[] { T(-2, -18), T(4, -20), T(7, -16.5), T(7.5, -10), T(5.5, 0), T(-3, 0) }).Form(Fur, 1, 2));
        g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { T(6, -18), T(8.4, -16), T(9, -9), T(6.8, -1), T(5.2, -1), T(7.4, -9) }).Form(HaoriFar, 0, 1); t.Free(Gold.Dark, T(6, -18), T(7.4, -9), T(5.2, -1)); });
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5, -16), T(-2.5, -19.4), T(-.6, -19), T(1, -13), T(1.4, -6), T(1, 0), T(-4.6, 0), T(-5.8, -8) }).Form(Haori, 2, 1); Pt s = new Pt(-1, 0).Rotate(Turn); Brocade(t, T(1, -13), T(1.2, -4), s, false, 2); Brocade(t, T(-.6, -19), T(1, -13), s, false, 2); });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-4.8, -4), T(6, -4), T(5.8, .2), T(-4.8, .2) }).Form(Obi, 1, 1); t.Stroke(Gold.Mid, T(-4.8, -2), T(6, -2)); });
        // beads like cannon balls, down to the belt
        double sw = -p.Drag * .3; Pt low = T(4.6, -5.6) + new Pt(sw * .5, 0);
        foreach (Pt b in new[] { T(-2.2, -17.4), T(-1.6, -13.6), T(.2, -10), T(8.8, -13.8), T(8, -10), T(1.8, -6.8) }) Bead(b, 2.5, Look.Bead); Bead(low, 3, Look.Master);
    }
    void GoldenBack()
    {
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5.8, -16), T(0, -18.4), T(5.8, -16), T(5.4, -8), T(5, 1), T(-5, 1), T(-5.4, -8) }).Form(Haori, 1, 1); });
        g.Stamp(Look.Crown, T(0, -7.4), Snap(Turn), Mat.Cloth, Rgba.Clear);
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5.6, -19), T(5.6, -19), T(4.4, -13.6), T(0, -11.4), T(-4.4, -13.6) }).Form(Haori, 1, 1); t.Stroke(Gold.Mid, T(-4.6, -17.4), T(-3, -14.4), T(0, -13), T(3, -14.4), T(4.6, -17.4)); });
    }
    /// <summary>Wide sleeve to the elbow with a brocade edge, bare forearm, one fat gold cuff.</summary>
    void GoldenSleeve(Pt s, Pt e, Pt h, bool far, Ramp r)
    {
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { e, h }, 2, 1.7).Form(Fur, 1, 1));
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X);
        g.Add(Mat.Gold, Ink, t => { Pt a = h - u * 6, b = h - u * 3; t.Shape(new[] { a - n * 2.4, a + n * 2.4, b + n * 2.4, b - n * 2.4 }).Form(far ? new Ramp(Ink, Gold.Dark, Gold.Dark, Gold.Mid, Gold.Mid) : Gold, 1, 1); });
        Pt v = (e - s) * (1 / Math.Max(1, (e - s).Length)), m = new(-v.Y, v.X); if (m.X > 0) m *= -1;
        g.Add(Mat.Cloth, r.Line, t =>
        {
            Pt a = e + v * 1.4 - m * 2.8, b = e + v * 1.6 + m * 4 + new Pt(-p.Drag * .45, 2.6 - p.Lift * .45);
            t.Ribbon(new[] { s, Mix(s, e, .5), e }, 3.5, 3.3, 3).Shape(new[] { Mix(s, e, .3) + m * 2, Mix(s, e, .4) - m * 2.4, a, b }).Form(r, far ? 1 : 2, 1); t.Stroke(r.Dark, Mix(s, e, .4), Mix(e, b, .4)); Brocade(t, a, b, v * -1, far, far ? 1 : 2);
        });
        if (far == p.Back) Plate(s, v, m, far);
    }
    /// <summary>Three slats of split bamboo, tied with gold, on one shoulder only.</summary>
    void Plate(Pt s, Pt v, Pt m, bool far)
    {
        Ramp k = far ? new Ramp(Look.Plate.Line, Look.Plate.Line, Look.Plate.Dark, Look.Plate.Mid, Look.Plate.Mid) : Look.Plate;
        for (int i = 2; i >= 0; i--)
        {
            Pt c = s + v * (i * 2.9 - 2.4); double half = 3.8 + (i == 1 ? .7 : i == 2 ? .2 : 0);
            g.Add(Mat.Leather, k.Line, t => { t.Shape(new[] { c - m * (half - .8) - v * 1.3, c + m * half - v * 1.3, c + m * (half + .6) + v * 1.5, c - m * (half - .2) + v * 1.5 }).Form(k, 1, 0); t.Stroke(k.Hi, c + m * (half - 1) - v * .8, c + m * .6 - v * .8); t.Dot(c - m * 1.6, far ? Gold.Dark : Gold.Mid); t.Dot(c - m * 1.6 + v, far ? Gold.Dark : Gold.Mid); });
        }
    }
    /// <summary>Hakama as wide as sacks, gathered low on the shin, one gold stripe from hip to cuff.</summary>
    void Wide(bool far, Ramp r, Pt hip, Pt knee, Pt ankle)
    {
        Pt sag = new(-1.4 - p.Drag * .24, 1.6 - p.Lift * .3), ax = ankle - knee, n = new Pt(-ax.Y, ax.X) * (1 / Math.Max(1, ax.Length)), cuff = Mix(knee, ankle, .68), k = knee + sag * .7, mid = Mix(hip, knee, .5) + sag * .5, bag = Mix(k, cuff, .55) + sag * .8;
        g.Add(far ? Mat.Leather : Mat.Pants, r.Line, t =>
        {
            t.Ribbon(new[] { hip + (hip - knee) * (1 / Math.Max(1, (hip - knee).Length)), mid, k, bag, cuff }, 3.8, 5.2, 5.8, 5.6, 3).Form(r, 2, 1, 1);
            t.Stroke(r.Dark, Mix(hip, knee, .3) + n * 1.6, k + n * 2.4, Mix(k, cuff, .8) + n * 1.4); t.Stroke(r.Dark, bag + n * 3.4, cuff + n * 1.5);
            Pt w = n * -1.4; t.Stroke(far ? Gold.Dark : Gold.Mid, hip + w, mid + w, k + w, bag + w, cuff + w); if (!far) t.Stroke(Gold.Light, hip + w - n, mid + w - n, k + w - n, bag + w - n, cuff + w - n);
        });
        g.Add(Mat.Gold, Rgba.Clear, t => t.Free(far ? Gold.Dark : Gold.Mid, cuff - n * 2.6, cuff + n * 2.6));
    }
}
public sealed partial class FunkyLook
{
    /// <summary>Black haori with hood and gold brocade, rope of gold beads, bamboo shoulder plate, wide cream hakama.</summary>
    public bool Golden; public Ramp Plate = Ramp.Of("16240E", "4C7424", "7FB03A", "A6D644", "E2F79A"); public Stamp Crown;
    static FunkyLook MakeGolden()
    {
        var l = new FunkyLook
        {
            Golden = true, Haori = Ramp.Of("08080C", "15141C", "25232F", "43404F", "7C7690"), HaoriFar = Ramp.Of("060609", "0F0E14", "1A1922", "2D2B38", "4A4658"),
            Hakama = Ramp.Of("5A3A2A", "CDAA82", "F0DCB6", "FFF3D6", "FFFDF2"), HakamaFar = Ramp.Of("3E2620", "8A6A50", "B8987A", "D6BC98", "F0DCB6"),
            Obi = Ramp.Of("0E1C14", "1E4E34", "2F7D4F", "4FA86E", "9FE0B0"), Saya = Ramp.Of("0E1C14", "1A4430", "2F7D4F", "4FA86E", "9FE0B0"),
            Bead = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0"), Master = Ramp.Of("5E2A1E", "D08A24", "FFD873", "FFF3C0", "FFFFFF"),
            Accent = Rgba.Hex("2F7D4F"), AccentDark = Rgba.Hex("1E4E34"), AccentHi = Rgba.Hex("7FD08A"), Rim = Rgba.Hex("FFD873"), Trim = Rgba.Hex("F2B134"), TrimFar = Rgba.Hex("B0621F"),
            LensGlint = Rgba.Hex("D8A03A"), LensLow = Rgba.Hex("4A3414"), LensLowest = Rgba.Hex("7A5A20"), LensEdge = Rgba.Hex("F2C860"), Buckle = Rgba.Hex("F2B134"), BuckleFar = Rgba.Hex("B0621F"),
        }.Cut();
        l.Crown = new(new Pt(3.5, 2.5), new() { ['g'] = Gold.Mid, ['G'] = Gold.Hi, ['o'] = Gold.Dark }, "G..G..G", "gg.g.gg", "ggggggg", "gogogog", ".o...o.");
        return l;
    }
    /// <summary>A broad black band between two gold cords, and a gold edge on the brim.</summary>
    void GoldenHat(Part t, Func<double, double, Pt> H)
    {
        t.Paint(new[] { H(-6.4, -6.4), H(-2, -5.4), H(2, -5.4), H(6.4, -6.4), H(12, -2.4), H(4, -.8), H(-4, -.8), H(-12, -2.4) }, Haori.Mid);
        t.Stroke(Gold.Mid, H(-7, -5.6), H(-2.4, -4.8), H(2.4, -4.8), H(7, -5.6)); t.Stroke(Gold.Mid, H(-11.4, -2.2), H(-4, -1), H(4, -1), H(11.4, -2.2));
        t.Stroke(Gold.Light, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
    }
}

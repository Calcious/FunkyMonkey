using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Hitmaker, the outfit for beating Mainstream Mantis: his white jacket, far too long for a monkey, so Funky only hangs it over his shoulders and lets the sleeves swing.
/// One gold record is still on the shoulder. Under it a black silk shirt with rolled sleeves, his own beads and his own magenta sash, trousers of gold lamé in his own baggy cut,
/// and the straw hat pressed from a gold record, with two gold wires in the band that remember the antennae.
/// </summary>
public sealed partial class FunkyRig
{
    /// <summary>A point of the hanging jacket: above the hip it follows the body, below it follows the wind. k says how freely it hangs.</summary>
    Pt Hang(double x, double y, double k) { Pt q = T(x, Math.Min(0, y)) + new Pt(-p.Drag * k, Math.Max(0, y) - p.Lift * k).Rotate(p.Roll); return q with { Y = Math.Min(q.Y, Ground - 2) }; }
    /// <summary>Behind the legs: the back of the jacket down to the knee, the teal lining where it opens.</summary>
    void HitBack()
    {
        Ramp lin = Look.Lining;
        g.Add(Mat.Leather, lin.Line, t => t.Shape(new[] { Hang(-3, -10, .1), Hang(4, -4, .1), Hang(3, 7, .6), Hang(-.5, 17, 1.05), Hang(-8, 19, 1.1) }).Form(lin, 0, 1));
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            var q = new[] { Hang(-1, -17, 0), Hang(-6, -16.8, 0), Hang(-11, -9.6, .15), Hang(-13.6, 0, .45), Hang(-17, 11, .95), Hang(-19.4, 20.6, 1.35), Hang(-12, 22.6, 1.25), Hang(-4.4, 20, 1.1), Hang(-2, 8, .6), Hang(-1, -4, 0) };
            t.Shape(q).Form(Haori, 2, 2, 1); t.Stroke(Haori.Dark, Hang(-8, -5, .15), Hang(-10, 5, .5), Hang(-12, 21, 1.2)); t.Free(Look.Trim, q[5], q[6], q[7]); t.Stroke(Look.TrimFar, q[7], q[8]);
        });
    }
    /// <summary>The empty sleeve: from the shoulder down the back, gold cuff, always a moment late.</summary>
    void HitEmpty()
    {
        double w = .35 + .25; Pt a = Hang(-5.6, -14.6, 0), b = Hang(-10.4, -7, .3), c = Hang(-13, 1, .8), d = Hang(-14, 8.6, w + .75), u = d - c; u *= 1 / Math.Max(1, u.Length); Pt n = new(-u.Y, u.X);
        g.Add(Mat.Cloth, Haori.Line, t => { t.Ribbon(new[] { a, b, c, d }, 3, 3, 2.8, 3).Form(Haori, 1, 1, 1); t.Free(Gold.Mid, d - n * 3, d + n * 3); t.Free(Gold.Light, d - n * 2.6 - u, d + n * 1.4 - u); });
    }
    void HitTrousers(bool far, Ramp r, Pt hip, Pt knee, Pt ankle)
    {
        Pt sag = new(-1.3 - p.Drag * .22, 1.2 - p.Lift * .28), ax = ankle - knee, k = knee + sag * .6; ax *= 1 / Math.Max(1, ax.Length); Pt n = new(-ax.Y, ax.X), cuff = Mix(knee, ankle, .62), top = hip + (hip - knee) * (1 / Math.Max(1, (hip - knee).Length));
        g.Add(far ? Mat.Leather : Mat.Hair, r.Line, t =>
        {
            t.Ribbon(new[] { top, Mix(hip, knee, .5) + sag * .5, k, Mix(k, cuff, .6), cuff }, 3.8, 4.9, 4.8, 4.4, 3).Form(r, 1, 2, 1);
            // lamé: bands of light across the leg that belong to the bones
            foreach (double q in new[] { .3, .72 }) { Pt m = Mix(hip, knee, q) + sag * .4; t.Stroke(far ? r.Light : r.Hi, m + new Pt(-2.6, 1.2), m + new Pt(1.6, -.6)); t.Stroke(r.Dark, m + new Pt(-2.4, 3), m + new Pt(2.6, 1)); }
            Pt s = Mix(k, cuff, .45); t.Stroke(far ? r.Light : r.Hi, s - n * 1.4, s + n * 1.6); t.Stroke(r.Dark, s - n * 1.8 + ax * 1.6, s + n * 1.2 + ax * 1.6);
        });
        g.Add(Mat.Cloth, Rgba.Clear, t => { t.Free(far ? HaoriFar.Dark : Haori.Mid, cuff - n * 2.8, cuff + n * 2.8); t.Free(far ? HaoriFar.Dark : Haori.Light, cuff - n * 2.6 - ax, cuff + n * 2.6 - ax); });
    }
    /// <summary>Gold record worn as a shoulder plate: grooves, a magenta label, one light that stays put while he turns.</summary>
    void HitRecord(Pt c, double r)
    {
        g.Add(Mat.Gold, Ink, t => t.C.Ellipse(c, r, r, (u, v) =>
        {
            double d = Math.Sqrt(u * u + v * v); if (d < .3) return Look.Accent; bool shine = Math.Abs(u + v) < .42 * d;
            return shine ? Gold.Hi : d > .8 ? Gold.Mid : u + v < 0 ? Gold.Light : Gold.Mid;
        }));
    }
    void HitFront()
    {
        // open black shirt over fur, both edges of the jacket, his sash
        g.Add(Mat.Fur, Fur.Line, t => t.Shape(new[] { T(-2, -18), T(4, -20), T(7, -16.5), T(7.5, -10), T(5.5, 0), T(-3, 0) }).Form(Fur, 1, 2));
        g.Add(Mat.Leather, Look.Shirt.Line, t => { t.Shape(new[] { T(-3, -18.6), T(-.4, -19.4), T(3.6, -9.6), T(7.6, -17), T(8.4, -14), T(7.6, -8), T(6, 0), T(-3.6, 0) }).Form(Look.Shirt, 1, 1, 1); t.Stroke(Look.Shirt.Hi, T(-.6, -18.6), T(3.4, -9.8)); foreach (double y in new[] { -7.4, -5.2 }) t.Dot(T(4, y), Gold.Light); });
        g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { T(6.6, -19), T(9.6, -16.6), T(10.4, -8), T(9.8, 0), T(8, .6), T(8.2, -9) }).Form(HaoriFar, 0, 1); t.Free(Gold.Dark, T(6.8, -18), T(8, -9), T(7.8, 0)); });
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            t.Shape(new[] { T(-6.4, -15.6), T(-3.4, -20), T(-.8, -19.6), T(-1.2, -12), T(-2, -4), T(-2.2, 1.6), T(-6, 1.6), T(-7, -7) }).Form(Haori, 2, 1, 1); t.Free(Gold.Mid, T(-.8, -19.6), T(-1.2, -12), T(-2, -4), T(-2.2, 1.6));
        });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-3, -4.2), T(6, -4.2), T(5.8, .4), T(-3, .4) }).Form(Obi, 1, 1, 1); t.Stroke(Obi.Dark, T(-2, -1.4), T(5, -1.8)); });
        g.Add(Mat.Gold, Rgba.Clear, t => { t.Disc(T(3.2, -1.8), 1.8, 1.8).Form(Gold, 1, 1); });
        double sw = -p.Drag * .35; Pt low = T(4.2, -9.4) + new Pt(sw * .4, 0); foreach (Pt b in new[] { T(-1, -17.4), T(-.2, -14.2), T(1.8, -11.4), T(7.2, -12.4), T(7.8, -15.8) }) Bead(b, 1.9, Look.Bead); Bead(low, 2.3, Look.Master);
    }
    void HitBehind()
    {
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-6.6, -16), T(0, -19), T(6.6, -16), T(7, -7), Hang(7.4, 3, .5), Hang(6.8, 12, 1), Hang(0, 13.6, 1), Hang(-6.8, 12, 1), Hang(-7.4, 3, .5), T(-7, -7) }).Form(Haori, 2, 2, 1); t.Stroke(Haori.Dark, Hang(0, -2, 0), Hang(0, 13, 1)); t.Free(Look.Trim, Hang(6.8, 12, 1), Hang(0, 13.6, 1), Hang(-6.8, 12, 1)); });
        HitRecord(T(0, -9.6), 5);
    }
    /// <summary>Rolled black silk, bare forearm, two gold bangles; the jacket and its record lie over the near shoulder.</summary>
    void HitSleeve(Pt s, Pt e, Pt h, bool far)
    {
        Ramp r = Look.Shirt; Pt v = (e - s) * (1 / Math.Max(1, (e - s).Length)), m = new(-v.Y, v.X), u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X), roll = Mix(s, e, .92);
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { Mix(s, e, .8), e, h }, 2.3, 2.1, 1.7).Form(far ? new Ramp(Fur.Line, Fur.Line, Fur.Dark, Fur.Mid, Fur.Light) : Fur, 1, 1));
        g.Add(Mat.Leather, r.Line, t => { t.Ribbon(new[] { s, Mix(s, e, .5), roll }, 3.1, 3, 2.9).Form(r, far ? 0 : 1, 1, far ? 0 : 1); t.Free(far ? Look.AccentDark : Look.Accent, roll - m * 2.8, roll + m * 2.8); });
        g.Add(Mat.Gold, Rgba.Clear, t => { foreach (double k in new[] { 2.8, 4.8 }) { Pt q = h - u * k; t.Free(far ? Gold.Dark : k < 3 ? Gold.Light : Gold.Mid, q - n * 1.9, q + n * 1.9); } });
        if (far || p.Back) return;
        g.Add(Mat.Cloth, Haori.Line, t => { Pt o = T(-5.4, -8.6); t.Shape(new[] { T(-3.4, -19), T(-6.2, -16.4), o, Mix(s, e, .42) - m * 1 + new Pt(-1.4, 0), Mix(s, e, .36) + new Pt(1.8, 0), T(.4, -17) }).Form(Haori, 2, 1, 1); });
        HitRecord(T(-4, -15.2), 5.2);
    }
}

public sealed partial class FunkyLook
{
    /// <summary>The jacket of a star hung over the shoulders, a gold record for a hat.</summary>
    public bool Hit;
    static FunkyLook MakeHit()
    {
        var l = new FunkyLook
        {
            Hit = true, Haori = Ramp.Of("4A3A34", "B8A794", "EEE6D4", "FFFFFF", "FFFFFF"), HaoriFar = Ramp.Of("322624", "7C6C62", "AEA294", "D0C6B6", "EEE6D4"),
            Hakama = Ramp.Of("4E2410", "A8621A", "E6A22C", "FFD15A", "FFF6C8"), HakamaFar = Ramp.Of("36180C", "70400F", "A8681C", "CC8C28", "E6A22C"),
            Obi = Ramp.Of("4A0A2A", "A81458", "F0227A", "FF7DB0", "FFC4DC"), Saya = Ramp.Of("1A1216", "3A2A2C", "F4EBDA", "FFFFFF", "FFFFFF"), Straw = Ramp.Of("4E2410", "A8621A", "EDB030", "FFDC6E", "FFF8D4"),
            Lining = Ramp.Of("0C2226", "174244", "1F5A57", "2C8A80", "35B5A2"), Shirt = Ramp.Of("07070B", "12111A", "211F2C", "3A3748", "625E76"),
            Accent = CorePalette.Magenta, AccentDark = Rgba.Hex("8E1E4A"), AccentHi = Rgba.Hex("FF8FBC"), Rim = Rgba.Hex("FFD873"), Trim = Gold.Mid, TrimFar = Gold.Dark, Hem = Gold.Light,
            LensGlint = Rgba.Hex("FFE9A8"), LensLow = Rgba.Hex("3A2C1E"), LensLowest = Rgba.Hex("6A4A22"), LensEdge = Gold.Light, Buckle = Rgba.Hex("F0227A"), BuckleFar = Rgba.Hex("8E1E4A"),
        }.Cut();
        // the gold bar over both lenses, as on the glasses of the last owner
        foreach (var f in new[] { l.Sly, l.Smirk, l.Fierce, l.Hurt, l.Cackle, l.Tongue })
            for (int x = 4; x < 18; x++) for (int y = 4; y < 8; y++) { Rgba c = f.C.Get(x, y); if (c != l.Lens && c != l.LensGlint) continue; f.C.Set(x, y, x < 8 ? Gold.Light : Gold.Mid); break; }
        return l;
    }
    /// <summary>Two gold wires stuck in the band, slicked back like antennae.</summary>
    void HitWires(Fig g, Func<double, double, Pt> H, double k) => g.Add(Mat.Metal, Ink, t =>
    {
        Pt In(Pt q) => new(Math.Clamp(q.X, 2, g.W - 3), Math.Clamp(q.Y, 2, g.H - 2));
        if (g.W <= 48) { foreach (var (x, y, u, v) in new[] { (-5.0, -12.6, -11.0, -11.4), (-8, -8.6, -14.4, -6) }) t.Free(Gold.Light, Curve(new[] { H(-2, -7), H(x, y), H(u, v) }, 5).Select(In).ToArray()); return; }
        t.Free(Gold.Mid, Curve(new[] { H(-2, -7), H(-7, -14), H(-14, -16.6), H(-21, -14.6) }, 5).Select(In).ToArray()); t.Free(Gold.Light, Curve(new[] { H(-4, -6), H(-10, -10.6), H(-17, -11), H(-23.4, -7.4) }, 5).Select(In).ToArray());
    });
    /// <summary>Grooves round the cone, a light that runs down it, the magenta label at the top.</summary>
    void HitHat(Part t, Func<double, double, Pt> H)
    {
        t.Paint(new[] { H(-19, 5), H(-19, 1), H(-1.6, -12), H(1.2, -12), H(19, 1), H(19, 5) }, Straw.Mid);
        t.Paint(new[] { H(-1, -11), H(-12, -2.4), H(-19, 2), H(-15, 5), H(-8, 5) }, Straw.Light); t.Paint(new[] { H(1.4, -11), H(6, -7), H(19, 2), H(14, 6), H(9, 5) }, Straw.Dark); t.Paint(new[] { H(1, -11), H(5, -7), H(13, 0), H(10, 5), H(6, 5.4) }, Straw.Mid);
        foreach (var (w, y) in new[] { (8.4, -4.0), (12.4, -.8), (16, 2.2) }) { var arc = Enumerable.Range(0, 9).Select(i => { double a = (i - 4) / 4.0; return H(a * w, y + 1.9 * (1 - a * a)); }).ToArray(); t.Stroke(Straw.Dark, arc); t.Stroke(Rgba.Hex("7A4412"), arc.Skip(6).ToArray()); }
        t.Stroke(Straw.Hi, H(-1.6, -9.4), H(-5, -3), H(-8, 4)); t.Stroke(Straw.Hi, H(-2.6, -8.4), H(-6.4, -2.6), H(-10, 3.6));
        t.Paint(new[] { H(-4.6, -7.4), H(0, -6.2), H(4.8, -7.4), H(1.2, -12), H(-1.6, -12) }, Accent); t.Stroke(AccentHi, H(-3.4, -8), H(-1, -10.4)); t.Stroke(Gold.Hi, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
    }
}

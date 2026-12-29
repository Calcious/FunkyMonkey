using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Nocturne, the outfit for beating Emo Owl: a long black coat-haori that ends in feathers, plum inside, a plum scarf with two torn ends that never hang still,
/// striped arm warmers, slim dark hakama with buckles, a straw hat dyed black with a violet band and one tall feather, and a strand of mane across his glasses.
/// </summary>
public sealed partial class FunkyRig
{
    static readonly Rgba Silver = Rgba.Hex("D8D4E6");

    /// <summary>One feather of the hem.</summary>
    void HemFeather(Pt a, Pt m, Pt e, Ramp r, double w)
    {
        Pt Low(Pt q) => q with { Y = Math.Min(q.Y, Ground - 2) };
        g.Add(Mat.Cloth, r.Line, t => { t.Ribbon(new[] { a, Low(m), Low(e) }, w * .8, w, w * .8, .2).Form(r, 1, 1); t.Stroke(r.Dark, m, Mix(Low(m), Low(e), .7)); });
    }
    /// <summary>Down to the shins. Behind: the plum lining. In front: coat, then two rows of feathers.</summary>
    void NightTails(bool far, Func<double, double, double, Pt> at)
    {
        Ramp lin = Look.Lining;
        if (far)
        {
            g.Add(Mat.Leather, lin.Line, t => t.Shape(new[] { at(3, -3, 0), at(6.6, -3, 0), at(9, 6, .7), at(9.6, 14, 1.3), at(5, 13, 1.3) }).Form(new Ramp(lin.Line, lin.Line, lin.Dark, lin.Mid, lin.Mid), 1, 1));
            HemFeather(at(6.4, 9, .9), at(7, 14, 1.3), at(6.4, 19, 1.7), HaoriFar, 1.8); HemFeather(at(8, 8, .8), at(9.4, 13, 1.2), at(10, 18, 1.6), HaoriFar, 1.8);
            g.Add(Mat.Cloth, HaoriFar.Line, t => t.Shape(new[] { at(4.6, -3, 0), at(7, -3, 0), at(9.8, 9, .9), at(6.6, 10, 1) }).Form(HaoriFar, 0, 1)); return;
        }
        g.Add(Mat.Leather, lin.Line, t => t.Shape(new[] { at(-3, -3, 0), at(1.8, -2, 0), at(2.4, 8, .8), at(1.4, 17, 1.4), at(-3, 15, 1.4), at(-8, 14, 1.5) }).Form(lin, 1, 2));
        foreach (var (x, y, w) in new[] { (-11.8, 21.0, 2.0), (-7.4, 23.0, 2.1), (-3.0, 21.0, 2.0) }) HemFeather(at(x * .7, 9, .9), at(x, 15, 1.4), at(x - 1.6, y, 1.9), HaoriFar, w);
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { at(-5, -4, 0), at(1.4, -3, 0), at(.4, 5, .5), at(-.6, 12, 1.1), at(-6, 13, 1.2), at(-12, 11.6, 1.3), at(-9, 3, .6) }).Form(Haori, 2, 1, 1); t.Stroke(Haori.Dark, at(-2.4, -2, 0), at(-3.4, 11, 1)); });
        foreach (var (x, y, w) in new[] { (-13.0, 17.6, 2.0), (-9.4, 19.4, 2.2), (-5.2, 19.6, 2.2), (-1.4, 17.4, 2.0) }) HemFeather(at(x * .86, 8, .9), at(x, 13, 1.25), at(x - 1, y, 1.65), Haori, w);
    }
    /// <summary>The scarf ends fly behind him. They swing with the tail, so they move whenever anything moves.</summary>
    void ScarfEnds()
    {
        Ramp s = Look.Scarf, dim = new(s.Line, s.Line, s.Dark, s.Mid, s.Mid); double wave = Math.Sin(p.Curl / 75) * 12, blow = Math.Clamp(p.Drag * 5 + p.Lift * 3, -40, 62), side = p.Back ? -1 : 1;
        foreach (var (len, dy, k) in new[] { (27.0, 0.0, dim), (22.0, -1.5, s) })
        {
            double a = 118 + blow + (len < 25 ? 14 : 0) + wave * .5; if (p.Back) a = 90 - (a - 90) * .5; Pt o = p.Back ? T(2, -15) : T(-4, -17 + dy), m = o + Dir(a, len * .5), e = m + Dir(a - wave * 1.6 * side, len * .5), u = Dir(a - wave * 1.6 * side), n = new(-u.Y, u.X);
            if (m.Y > Ground - 3) m = m with { Y = Ground - 3 }; if (e.Y > Ground - 5) e = e with { Y = Ground - 5 };
            g.Add(Mat.Cloth, k.Line, t => { t.Ribbon(new[] { o, m, e }, 2.2, 2.4, 2.8).Shape(new[] { e - n * 2.8, e + u * 4 - n * 2, e + u * 1 - n * .4, e + u * 5 + n * 1, e + u * 1.6 + n * 1.6, e + u * 3 + n * 2.8, e + n * 2.6 }).Form(k, 1, 1); t.Stroke(k.Dark, Mix(o, m, .3), m, e); Pt b = Mix(m, e, .55); t.Stroke(k.Dark, b - n * 4, b + n * 4); });
        }
    }
    /// <summary>Fat soft folds up to the chin, and a small silver moon that holds them.</summary>
    void Scarf()
    {
        Ramp s = Look.Scarf;
        g.Add(Mat.Cloth, s.Line, t => { t.Shape(new[] { T(-7, -14.6), T(-7.6, -18.4), T(-4.4, -19), T(1, -15.8), T(8.6, -15.8), T(10.2, -13), T(6.6, -10), T(-1, -10.4) }, true).Form(s, 2, 2, 1); t.Stroke(s.Dark, T(-6, -16.6), T(0, -13.8), T(9, -14)); t.Stroke(s.Dark, T(-4, -13.4), T(2, -11.8), T(8, -12)); t.Stroke(s.Light, T(-5, -15.6), T(0, -12.8), T(7, -13)); });
        Pt m = T(6.2, -11.6); g.Stamp(Look.Moon, m, 0, Mat.Gold, Ink);
    }
    void NightCoat()
    {
        // shirt, far lapel, coat with a plum edge, a silver buckle on the belt
        g.Add(Mat.Leather, Look.Shirt.Line, t => t.Shape(new[] { T(-2, -18), T(5, -19), T(7.4, -16), T(7.4, -9), T(5.6, 0), T(-3, 0) }).Form(Look.Shirt, 0, 1));
        g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { T(6, -18), T(8.8, -16), T(9, -9), T(7, 0), T(5.4, 0), T(7, -9) }).Form(HaoriFar, 0, 1); t.Free(Look.TrimFar, T(6, -17), T(7, -9), T(5.4, -1)); });
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5.2, -16), T(-2.5, -19.4), T(-.4, -19), T(1.4, -13), T(2, -6), T(1.4, 0), T(-4.8, 0), T(-5.8, -8) }).Form(Haori, 2, 1, 1); t.Free(Look.Trim, T(-.2, -18), T(1.6, -13), T(2.2, -6), T(1.8, -1)); });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-4.8, -3.6), T(6, -3.6), T(5.8, 0), T(-4.8, 0) }).Form(Obi, 1, 1); t.Free(Silver, T(2.4, -3.4), T(4.6, -3.4), T(4.6, -.6), T(2.4, -.6), T(2.4, -3.4)); });
    }
    void NightBack()
    {
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5.8, -16), T(0, -18.4), T(5.8, -16), T(5.2, -8), T(5, 1), T(-5, 1), T(-5.2, -8) }).Form(Haori, 1, 1, 1); });
        g.Stamp(Look.Wings, T(0, -7), Snap(Turn), Mat.Cloth, Rgba.Clear); ScarfEnds();
        g.Add(Mat.Cloth, Look.Scarf.Line, t => { t.Shape(new[] { T(-6, -19.6), T(0, -21), T(6, -19.6), T(6.4, -15.6), T(0, -13.6), T(-6.4, -15.6) }).Form(Look.Scarf, 1, 1); t.Stroke(Look.Scarf.Dark, T(-6, -17.4), T(0, -16), T(6, -17.4)); });
    }
    /// <summary>Coat sleeve to the elbow, then a knitted warmer in stripes that are counted from the wrist. The fingers stay free.</summary>
    void NightSleeve(Pt s, Pt e, Pt h, bool far, Ramp r)
    {
        Pt d = h - e; double len = Math.Max(1, d.Length); Pt u = d * (1 / len), n = new(-u.Y, u.X), w = h - u * 1.8; Ramp a = far ? new Ramp(Look.Knit.Line, Look.Knit.Line, Look.Knit.Dark, Look.Knit.Mid, Look.Knit.Mid) : Look.Knit;
        g.Add(Mat.Cloth, Ink, t =>
        {
            t.Ribbon(new[] { e - u, Mix(e, w, .5), w }, 2.5, 2.3, 2.7).Form(a, 1, 1);
            for (int y = 0; y < Height; y++) for (int x = 0; x < Width; x++) { if (!t.In(x, y)) continue; Pt q = h - new Pt(x + .5, y + .5); if ((int)Math.Floor((q.X * u.X + q.Y * u.Y + 40) / 2.2) % 2 == 0) t.C.Set(x, y, t.C.Get(x, y) == a.Light ? Haori.Mid : Haori.Line); }
        });
        Pt v = (e - s) * (1 / Math.Max(1, (e - s).Length)), m = new(-v.Y, v.X); if (m.X > 0) m *= -1;
        g.Add(Mat.Cloth, r.Line, t =>
        {
            Pt a = e + v * 1.2 - m * 2.8, b = e + v * 2 + m * 4.6 + new Pt(-p.Drag * .5, 3.4 - p.Lift * .5), c = Mix(a, b, .5) + v * -1.4;
            t.Ribbon(new[] { s, Mix(s, e, .5), e }, 3.5, 3.2, 2.9).Shape(new[] { Mix(s, e, .3) + m * 2, Mix(s, e, .4) - m * 2.4, a, c, b }).Form(r, far ? 1 : 2, 1, far ? 0 : 1); t.Stroke(r.Dark, Mix(s, e, .4), Mix(e, b, .4)); t.Free(far ? Look.TrimFar : Look.Trim, a, c, b);
        });
    }
    /// <summary>Slim leg with two straps and silver buckles, wrapped to the ankle.</summary>
    void Slim(bool far, Ramp r, Pt hip, Pt knee, Pt ankle)
    {
        Pt sag = new(-.6 - p.Drag * .12, .6 - p.Lift * .15), k = knee + sag * .5, end = Mix(knee, ankle, .68), top = hip + (hip - knee) * (1 / Math.Max(1, (hip - knee).Length));
        g.Add(far ? Mat.Leather : Mat.Pants, r.Line, t =>
        {
            t.Ribbon(new[] { top, Mix(hip, knee, .5) + sag * .4, k, end }, 3.4, 3.8, 3.3, 2.5).Form(r, 1, 1, 1);
            foreach (var (a, b, at) in new[] { (hip, k, .62), (k, end, .5) }) { Pt d = b - a; d *= 1 / Math.Max(1, d.Length); Pt n = new(-d.Y, d.X), c = Mix(a, b, at); if (n.X < 0) n *= -1; t.Stroke(Ink, c - n * 5, c + n * 5); t.Stroke(r.Dark, c - n * 5 + d, c + n * 5 + d); t.Stroke(far ? Look.BuckleFar : Silver, c + n * .6, c + n * 2.4); t.Stroke(far ? Look.BuckleFar : Look.Buckle, c + n * .6 + d, c + n * 2.4 + d); }
        });
    }
    /// <summary>One long strand falls out of the hat, across the near lens, down to the jaw.</summary>
    void Strand() => g.Add(Mat.Fur, Rgba.Clear, t =>
    {
        double s = p.LookBack ? -1 : 1, sw = -p.Drag * .12; var q = new[] { OnHead(5 * s, -13), OnHead(1.4 * s, -10.4), OnHead((-1 + sw) * s, -6.4), OnHead((.4 + sw) * s, -2) };
        t.Ribbon(q, 1.1, 1, .9, .3).Form(new Ramp(Fur.Line, Fur.Light, Fur.Hi, Fur.Hi, Fur.Hi), 0, 1);
    });
}

public sealed partial class FunkyLook
{
    /// <summary>Long feathered coat, scarf, arm warmers, buckles, black hat with a feather, a strand of mane over the glasses.</summary>
    public bool Night; public Ramp Scarf = Ramp.Of("1E0A24", "4E1C5C", "7E3290", "B058BE", "E6A2EC"), Knit = Ramp.Of("1E1630", "6B4C9F", "A78BFF", "D2C2FF", "FFFFFF"); public Stamp Moon, Wings;
    static FunkyLook MakeNight()
    {
        var l = new FunkyLook
        {
            Night = true, Haori = Ramp.Of("07060C", "161222", "282139", "463B64", "8E7AC4"), HaoriFar = Ramp.Of("050409", "0E0B16", "181424", "2A2340", "4A3E6C"),
            Hakama = Ramp.Of("08080F", "1C1D2C", "30334A", "4E5474", "8A92B4"), HakamaFar = Ramp.Of("06060C", "12131E", "202232", "30334A", "4E5474"),
            Lining = Ramp.Of("1E0A24", "4E1C5C", "7E3290", "B058BE", "E6A2EC"), Shirt = Ramp.Of("050409", "0E0B16", "1A1626", "2B2240", "423359"),
            Obi = Ramp.Of("0C0814", "2B2240", "423359", "6B4C7F", "A78BFF"), Saya = Ramp.Of("0B0B12", "2B2240", "4A3A78", "7A62C0", "C4B2FF"), Straw = Ramp.Of("06050B", "14101E", "2A2338", "4A3F62", "9A86CC"),
            Accent = Rgba.Hex("8A5CF0"), AccentDark = Rgba.Hex("4A2C94"), AccentHi = Rgba.Hex("C4AEFF"), Rim = Rgba.Hex("A78BFF"), Trim = Rgba.Hex("B058BE"), TrimFar = Rgba.Hex("6A2A7A"), Hem = Rgba.Hex("2B2240"),
            LensGlint = Rgba.Hex("C4AEFF"), LensLow = Rgba.Hex("2E2258"), LensLowest = Rgba.Hex("5A44A0"), LensEdge = Rgba.Hex("D8C8FF"), Buckle = Rgba.Hex("8A92A6"), BuckleFar = Rgba.Hex("565A6C"),
        }.Cut();
        var k = new Dictionary<char, Rgba> { ['w'] = Rgba.Hex("F1EAFF"), ['s'] = Rgba.Hex("B8B4CC"), ['v'] = Rgba.Hex("A78BFF"), ['p'] = Rgba.Hex("6B4C9F") };
        l.Moon = new(new Pt(2, 2), k, ".ww.", "ww..", "ws..", ".ss.");
        l.Wings = new(new Pt(4.5, 3), k, "v.......v", "vv.....vv", "pvv.w.vvp", ".pvvwvvp.", "..ppvpp..", "....p...."); // a crescent of two wings
        return l;
    }
    static readonly Ramp Vane = Ramp.Of("150F24", "4A3490", "8A6CE8", "C4B2FF", "FFFFFF");
    /// <summary>The tall feather stands behind the cone and bends back.</summary>
    void NightFeather(Fig g, Func<double, double, Pt> H, double k) => g.Add(Mat.Metal, Ink, t =>
    {
        var q = new[] { H(-5, -3), H(-8.4, -10), H(-13.4, -16), H(-21, -19.6) }.Select(o => o with { Y = Math.Max(o.Y, 4) }).ToArray(); t.Ribbon(q, .7 * k, 2.6 * k, 3 * k, .4).Form(Vane, 1, 1); t.Stroke(Vane.Hi, q[0], q[1], q[2], Mix(q[2], q[3], .6)); t.Cut(new[] { H(-13, -12), H(-14.6, -15.6), H(-15.6, -12) });
    });
    static Pt Mix(Pt a, Pt b, double t) => Geo.Mix(a, b, t);
    /// <summary>Broad violet band and a thin violet edge on black straw.</summary>
    void NightHat(Part t, Func<double, double, Pt> H)
    {
        t.Paint(new[] { H(-6.8, -5.8), H(-2, -4.8), H(2, -4.8), H(6.8, -5.8), H(10.6, -3), H(4, -1.4), H(-4, -1.4), H(-10.6, -3) }, Accent); t.Stroke(AccentHi, H(-7.6, -4.6), H(-3, -3.6), H(3, -3.6), H(8, -4.6)); t.Stroke(AccentDark, H(-10.5, -2.6), H(-4, -1.4), H(4, -1.4), H(10.5, -2.6));
        t.Stroke(Rgba.Hex("6B4C9F"), H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
    }
}

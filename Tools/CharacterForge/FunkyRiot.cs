using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Riot Gear, the outfit for beating Punk Rat: a sleeveless black leather haori full of studs with a torn purple lining, wide hakama in a red and black tartan with zips and a strap
/// from knee to hip, one wristband of long spikes, a chain with a padlock instead of the prayer beads, and safety pins through the straw hat.
/// The tartan is counted along and across each leg, so the pattern bends with the knee and never crawls.
/// </summary>
public sealed partial class FunkyRig
{
    static readonly Ramp StudFar = new(Stud.Line, Stud.Line, Stud.Dark, Stud.Mid, Stud.Light);
    static readonly Rgba Ash = Rgba.Hex("C7C7D1"), Iron = Rgba.Hex("5C5C6A"), Coal = Rgba.Hex("1A1A20");

    /// <summary>Repaints a toned leg as tartan: black bands both ways, one thin straw line.</summary>
    void Plaid(Part t, Ramp r, bool far, Pt hip, Pt knee, Pt hem)
    {
        Pt a = knee - hip, b = hem - knee; double la = Math.Max(1, a.Length), lb = Math.Max(1, b.Length); a *= 1 / la; b *= 1 / lb; Pt m = a + b; m = m.Length < .1 ? a : m; // the bisector says which bone a pixel follows
        for (int y = 0; y < Height; y++) for (int x = 0; x < Width; x++)
        {
            Rgba c = t.C.Get(x, y); if (c.A == 0) continue; Pt q = new Pt(x + .5, y + .5) - knee; bool shin = q.X * m.X + q.Y * m.Y > 0; Pt u = shin ? b : a;
            double along = la + 30 + q.X * u.X + q.Y * u.Y, across = 30.5 - q.X * u.Y + q.Y * u.X; int i = (int)Math.Floor(along) % 8, j = (int)Math.Floor(across) % 6;
            int tone = c == r.Dark ? 0 : c == r.Mid ? 1 : 2, bands = (i < 2 ? 1 : 0) + (j < 2 ? 1 : 0);
            t.C.Set(x, y, bands == 2 ? Coal : bands == 1 ? tone == 2 && !far ? Look.CheckLit : tone == 0 ? Look.CheckDark : Look.CheckMid : i == 5 && !far && tone > 0 && j != 5 ? Look.Patch : tone == 0 ? r.Dark : tone == 1 ? r.Mid : r.Light);
        }
    }
    /// <summary>Hakama cut off above the ankle, as wide as a bell, with a frayed hem and a long zip.</summary>
    void Tartan(bool far, Ramp r, Pt hip, Pt knee, Pt ankle)
    {
        Pt sag = new(-1.2 - p.Drag * .22, 1.2 - p.Lift * .28), ax = ankle - knee; ax *= 1 / Math.Max(1, ax.Length); Pt n = new(-ax.Y, ax.X), hem = knee + ax * 11 + sag * .6, k = knee + sag * .4, top = hip + (hip - knee) * (1 / Math.Max(1, (hip - knee).Length)), mid = Mix(hip, knee, .5) + sag * .4;
        if (!far && !p.FootTop) Strap(hip, knee);
        g.Add(far ? Mat.Leather : Mat.Pants, r.Line, t =>
        {
            t.Ribbon(new[] { top, mid, k, Mix(k, hem, .55), hem }, 3.8, 5, 5, 5.6, 6.6); foreach (int i in new[] { -5, -2, 1, 4 }) t.Free(Rgba.Hex("FF00FF"), hem + n * i, hem + n * i + ax * (i % 2 == 0 ? 2.2 : 1.2)); // rags
            t.Form(r, 1, 2); Plaid(t, r, far, hip, knee, hem);
        });
        // the zip: teeth of steel down the outside, with a puller
        g.Add(Mat.Metal, Rgba.Clear, t => { Pt o = n * (far ? -1.5 : 1.6), a = Mix(top, mid, .7) + o, e = k + o; t.Dash(far ? Iron : Ash, Coal, 1, a, e); if (!far) { t.Dot(e, Stud.Hi); t.Dot(e + new Pt(0, 1), Stud.Light); t.Dot(e + new Pt(0, 2), Stud.Light); } });
    }
    /// <summary>One strap hangs in a loop behind the leg and swings with the coat.</summary>
    void Strap(Pt hip, Pt knee)
    {
        Pt a = T(-4.5, 0), b = knee + new Pt(-3, 1).Rotate(p.Roll), low = Mix(a, b, .55) + new Pt(-7 - p.Drag * .7, 6 - p.Lift * .7).Rotate(Math.Abs(p.Roll) > 90 ? 180 : 0); if (low.Y > Ground - 3) low = low with { Y = Ground - 3 };
        g.Add(Mat.Leather, Ink, t => { var c = Curve(new[] { a, low, b }, 8); for (int i = 0; i + 1 < c.Count; i++) { t.Free(Obi.Mid, c[i], c[i + 1]); t.Free(Obi.Dark, c[i] + new Pt(0, 1), c[i + 1] + new Pt(0, 1)); } t.Dot(c[8], Stud.Hi); t.Dot(c[8] + new Pt(0, 1), Stud.Mid); t.Dot(c[4], Stud.Light); t.Dot(c[12], Stud.Light); });
    }

    /// <summary>Long tails ripped into points. The lining shows wherever the leather is gone.</summary>
    void RiotTails(bool far, Func<double, double, double, Pt> at)
    {
        Ramp lin = Look.Lining;
        if (far)
        {
            g.Add(Mat.Leather, lin.Line, t => t.Shape(new[] { at(4, -3, 0), at(8, 2, .4), at(12, 9, 1), at(9, 8.5, .9), at(9.5, 13, 1.1), at(6, 8, .8) }).Form(new Ramp(lin.Line, lin.Line, lin.Dark, lin.Mid, lin.Mid), 1, 1));
            g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { at(3, -3, 0), at(6.8, -3, 0), at(8.6, 5, .5), at(6.6, 4.4, .5), at(6, 7.5, .7), at(4.4, 4, .5) }).Form(HaoriFar, 0, 1); t.Dot(at(7, 3, .5), Stud.Mid); }); return;
        }
        g.Add(Mat.Leather, lin.Line, t => { t.Shape(new[] { at(-4, -3, 0), at(1, -2, 0), at(1.5, 5, .5), at(-.6, 13, 1), at(-3, 9, .9), at(-5, 18, 1.3), at(-8.4, 11.5, 1.1), at(-13.5, 17, 1.45), at(-13, 9.5, 1.25), at(-17, 9, 1.5), at(-9, 1, .6) }).Form(lin, 2, 1, 1); });
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            Pt a = at(-1.4, 7, .7), b = at(-4.6, 10.6, 1), c = at(-10, 10.4, 1.2); t.Shape(new[] { at(-5, -4, 0), at(1.2, -3, 0), at(0, 3, .5), a, at(-3, 5.6, .7), b, at(-7, 6.6, .9), c, at(-8.6, 2, .5) }).Form(Haori, 2, 1, 1); t.Stroke(Haori.Dark, at(-2.4, -2, 0), at(-3.6, 4, .5));
            foreach (Pt q in new[] { at(-1.4, 4.6, .6), at(-4.7, 8, .9), at(-9.2, 8, 1.1), at(-7.6, 3.4, .6), at(-4.8, 3.4, .5) }) Boss(t, q, false);
        });
    }
    /// <summary>A stud: one bright pixel and its shade.</summary>
    void Boss(Part t, Pt q, bool far) { if (t.In((int)Math.Floor(q.X), (int)Math.Floor(q.Y))) { t.Dot(q, far ? Stud.Mid : Stud.Hi); if (t.In((int)Math.Floor(q.X), (int)Math.Floor(q.Y) + 1)) t.Dot(q + new Pt(0, 1), far ? Stud.Dark : Stud.Mid); } }
    /// <summary>Spike that breaks the outline.</summary>
    void Thorn(Pt at, double deg, double len, double half, bool far) => g.Add(Mat.Metal, Ink, t => { Pt n = Dir(deg + 90, half); Ramp k = far ? StudFar : Stud; t.Shape(new[] { at - n, at + Dir(deg, len), at + n }).Form(k, 1, 0); t.Dot(at + Dir(deg, len - .6), k.Hi); });

    void RiotVest()
    {
        // popped collar behind the neck, purple inside
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-1, -15), T(-6, -16), T(-8.6, -24 - p.Lift * .1), T(-3.4, -21.4), T(1, -20) }).Form(Haori, 1, 1); t.Paint(new[] { T(-1.4, -16), T(-4.6, -17.6), T(-6.4, -21.6), T(-2, -19.6), T(1, -18) }, Look.Lining.Mid); });
        g.Add(Mat.Fur, Fur.Line, t => t.Shape(new[] { T(-2, -18), T(4, -20), T(7, -16.5), T(7.8, -10), T(5.6, 0), T(-3, 0) }).Form(Fur, 1, 2));
        g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { T(6, -18.4), T(9, -16.4), T(9.6, -9), T(7, 0), T(5.6, 0), T(7.8, -9) }).Form(HaoriFar, 0, 1); t.Free(Look.TrimFar, T(6, -18), T(7.8, -9), T(5.6, -1)); });
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            t.Shape(new[] { T(-5, -16), T(-2.5, -19.6), T(-.8, -19), T(1, -13), T(1.6, -6), T(1.2, 0), T(-4.8, 0), T(-6, -8) }).Form(Haori, 2, 1, 1); t.Free(Look.Lining.Mid, T(-.6, -19), T(1.2, -13), T(1.9, -6), T(1.5, -3)); t.Free(Look.Lining.Light, T(-.6, -18), T(1, -13));
            foreach (var (x, y) in new[] { (-3.6, -5.4), (-1.0, -5.4), (-.8, -8.4), (-1.2, -11.4) }) Boss(t, T(x, y), false);
        });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-4.8, -3.6), T(6, -3.6), T(5.8, .2), T(-4.8, .2) }).Form(Obi, 1, 1); foreach (double x in new[] { -3.6, -1.4, .8, 4.8 }) t.Dot(T(x, -1.8), Stud.Hi); t.Free(Stud.Light, T(2, -3), T(3.6, -3), T(3.6, -.6), T(2, -.6), T(2, -3)); });
        // the chain, and a padlock nobody has a key for
        double sw = -p.Drag * .3; Pt low = T(4.6, -10.6) + new Pt(sw * .4, 0);
        g.Add(Mat.Metal, Ink, t => { foreach (var c in new[] { new[] { T(-1.6, -17.4), T(.8, -13.4), low }, new[] { T(8.4, -16.4), T(7.6, -12.8), low } }) for (int i = 0; i + 1 < c.Length; i++) { t.Dash(Stud.Hi, Stud.Mid, 1, c[i], c[i + 1]); t.Dash(Stud.Mid, Stud.Light, 1, c[i] + new Pt(0, 1), c[i + 1] + new Pt(0, 1)); } });
        double a = Math.Abs(p.Roll) > 90 ? 180 : 0; Pt k = low + new Pt(sw * .5, 0); g.Stamp(Look.Lock, k, a, Mat.Gold, Ink);
    }
    void RiotBack()
    {
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-6, -16), T(0, -18.4), T(6, -16), T(5.6, -8), T(5, 1), T(-5, 1), T(-5.6, -8) }).Form(Haori, 1, 1, 1); foreach (int i in new[] { -4, -2, 0, 2, 4 }) Boss(t, T(i, -14.6), false); });
        g.Stamp(Look.Fang, T(0, -8), Snap(Turn), Mat.Cloth, Rgba.Clear);
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5, -20.6), T(5, -20.6), T(4, -16.4), T(-4, -16.4) }).Form(Haori, 1, 1); t.Stroke(Look.Lining.Mid, T(-4.6, -20), T(4.6, -20)); });
    }
    /// <summary>Bare arm out of a torn armhole. Near one: a cuff of long spikes. Far one: a strip of tartan tied round the wrist.</summary>
    void RiotArm(Pt s, Pt e, Pt h, bool far)
    {
        Ramp f = far ? new Ramp(Fur.Line, Fur.Line, Fur.Dark, Fur.Mid, Fur.Light) : Fur, r = far ? HaoriFar : Haori;
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { s, Mix(s, e, .5), e }, 3, 2.7, 2.1).Form(f, 1, 1)); g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { e, h }, 2.2, 1.7).Form(f, 1, 1));
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X), v = (e - s) * (1 / Math.Max(1, (e - s).Length)), m = new(-v.Y, v.X); if (m.X > 0) m *= -1;
        Pt a = h - u * 7.4, b = h - u * 2.8; double at = Ang(e, h);
        if (!far) foreach (int i in new[] { -1, 1 }) foreach (double k in new[] { .18, .82 }) Thorn(Mix(a, b, k) + n * (i * 1.8), at + 90 * i, 4.6, 1.5, false);
        g.Add(Mat.Leather, Ink, t => { t.Shape(new[] { a - n * 2.5, a + n * 2.5, b + n * 2.4, b - n * 2.4 }).Form(far ? HakamaFar : Haori, 1, 0); if (far) t.Stroke(Coal, Mix(a, b, .5) - n * 3, Mix(a, b, .5) + n * 3); else { t.Dot(Mix(a, b, .2), Stud.Hi); t.Dot(Mix(a, b, .8), Stud.Hi); } });
        // shoulder: leather with ripped ends, then two spikes
        if (!far) { double up = Ang(s, e) + 180; Thorn(s - v * 1.6 + m * 1.2, up - 16, 6, 1.7, false); Thorn(s - v * .4 + m * 2.6, up - 62, 5.4, 1.6, false); }
        g.Add(Mat.Cloth, r.Line, t =>
        {
            t.Shape(new[] { s - v * 3 - m * 1.6, s - v * 2.6 + m * 2.4, s + v * 1 + m * 4.4, s + v * 4.6 + m * 4, s + v * 3 + m * 1.6, s + v * 5.8, s + v * 3 - m * 1.6, s + v * 4.2 - m * 3.2, s - v * 1 - m * 3.2 }).Form(r, far ? 1 : 2, 1, far ? 0 : 1); Boss(t, s + v * 1.4 + m * 2, far); Boss(t, s + v * 1.2 - m * 1, far);
        });
    }
}

public sealed partial class FunkyLook
{
    /// <summary>Studded leather, torn purple lining, red tartan, spikes, chain and padlock, pins in the hat.</summary>
    public bool Riot; public Ramp Lining = Ramp.Of("240A3E", "5E16A0", "A020F0", "C66AFF", "EBC8FF"); public Stamp Lock, Fang;
    static FunkyLook MakeRiot()
    {
        var l = new FunkyLook
        {
            Riot = true, Haori = Ramp.Of("08080C", "17171E", "2B2B34", "555564", "A9A9BC"), HaoriFar = Ramp.Of("060609", "101016", "1E1E26", "3D3D46", "5C5C6A"),
            Hakama = Ramp.Of("24060E", "7E1226", "C4203C", "EC4A5C", "FF9A98"), HakamaFar = Ramp.Of("18050C", "4A0C1A", "7E1428", "9E1C34", "C4203C"),
            CheckLit = Rgba.Hex("6A1426"), CheckMid = Rgba.Hex("4A0E1E"), CheckDark = Rgba.Hex("24080F"), Patch = Rgba.Hex("F0E68C"),
            Obi = Ramp.Of("1C0830", "5E16A0", "9A28E4", "C66AFF", "EBC8FF"), Saya = Ramp.Of("101014", "2B2B34", "5C5C6A", "9A9AAC", "E4E4EC"),
            Accent = Rgba.Hex("A020F0"), AccentDark = Rgba.Hex("5E16A0"), AccentHi = Rgba.Hex("D28CFF"), Rim = Rgba.Hex("C66AFF"), Trim = Rgba.Hex("A020F0"), TrimFar = Rgba.Hex("5E16A0"), Hem = Rgba.Hex("2B2B34"),
            LensGlint = Rgba.Hex("B45CF0"), LensLow = Rgba.Hex("3A1A5E"), LensLowest = Rgba.Hex("6A2AA8"), LensEdge = Rgba.Hex("D8A0FF"), Buckle = Rgba.Hex("C7C7D1"), BuckleFar = Rgba.Hex("7E7E8F"),
        }.Cut();
        var k = new Dictionary<char, Rgba> { ['s'] = Stud.Light, ['S'] = Stud.Hi, ['d'] = Stud.Mid, ['g'] = Gold.Mid, ['G'] = Gold.Hi, ['o'] = Gold.Dark, ['k'] = Ink, ['p'] = Rgba.Hex("A020F0"), ['P'] = Rgba.Hex("C66AFF") };
        l.Lock = new(new Pt(2.5, 1), k, ".SSs.", ".s.d.", "GGggg", "Ggkgo", "ggkgo", ".ooo.");
        l.Fang = new(new Pt(4.5, 3.5), k, "P..P..P..", ".P.PP.P..", "PPPPPPPPp", ".PkkPkkp.", "..PPPPp..", "..PkPkp..", "...p.p..."); // a grinning skull with a mohawk, sprayed on
        return l;
    }
    /// <summary>Broad purple band, a tartan patch on the front of the cone, black edge.</summary>
    void RiotHat(Part t, Func<double, double, Pt> H)
    {
        t.Paint(new[] { H(-6.8, -5.8), H(-2, -4.8), H(2, -4.8), H(6.8, -5.8), H(11, -2.8), H(4, -1.2), H(-4, -1.2), H(-11, -2.8) }, Accent); t.Stroke(AccentHi, H(-7.6, -4.6), H(-3, -3.6), H(3, -3.6), H(8, -4.6)); t.Stroke(AccentDark, H(-10.5, -2.6), H(-4, -1.4), H(4, -1.4), H(10.5, -2.6));
        t.Paint(new[] { H(4.4, -1), H(11, -2), H(13.4, 2.4), H(6, 3.8) }, Haori.Light); t.Stroke(Haori.Mid, H(6, 3.4), H(13.2, 2.2)); foreach (var (x, y) in new[] { (4.6, -.6), (7.6, -1.2), (10.6, -1.6), (12.2, .4), (5.6, 1.6) }) t.Dot(H(x, y), Bone.Light);
        t.Stroke(Rgba.Hex("2B2B34"), H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
    }
    /// <summary>Two big safety pins: one hangs from the back of the brim, one stands up through the cone.</summary>
    void RiotPins(Fig g, Func<double, double, Pt> H)
    {
        void Pin(double x, double y, double u, double v, double w) => g.Add(Mat.Metal, Ink, t => { Pt a = H(x, y), b = H(u, v), d = b - a; d *= 1 / Math.Max(.1, d.Length); Pt n = new Pt(-d.Y, d.X) * w; Pt m = n * .5; t.Free(Stud.Hi, a, b); t.Free(Stud.Light, a + n, b + n); t.Free(Stud.Mid, b + d + m, b + d * 1.6 + m); for (double i = 0; i < 1.4; i += .5) t.Free(i < .6 ? Gold.Light : Gold.Mid, b + d * i, b + d * i + n); });
        Pin(-14.4, 3.6, -15.8, 10.4, 3); Pin(-6.6, -5, -11.6, -11.6, 3);
    }

    /// <summary>The two faces he learned from the rat: laughing out loud, and the tongue.</summary>
    void CutPunk()
    {
        K['q'] = Rgba.Hex("E2506E"); K['Q'] = Rgba.Hex("FF8FA0");
        Cackle = Face(
        "FffffkkkDDDDkkk...",
        "SSffkLLLLLgLLLLL..",
        "SzgggccLLLgccLL...",
        "SzsffcLLLLScLLL...",
        ".zsffLLLLlSLLLl...",
        ".gffDzLllzSzLlz...",
        ".fffDzSSSSzSzSs...",
        ".FfffDkwwwwwwwkS..",
        "FffffDkkkkkkkkkS..",
        ".FfffDzkqQQqkks...",
        "FffffDDzkkkkkSs...");
        Tongue = Face(
        "FffffkkkDDDDkkk...",
        "SSffkLLLLLgLLLLL..",
        "SzgggccLLLgccLL...",
        "SzsffcLLLLScLLL...",
        ".zsffLLLLlSLLLl...",
        ".gffDzLllzSzLlz...",
        ".fffDzSSSSSSSSs...",
        ".FfffDsSSSSzSzSs..",
        "FffffDskkkkkkkkS..",
        ".FfffDzSSkqQQqk...",
        "FffffDDzskqqqqk...");
    }
}

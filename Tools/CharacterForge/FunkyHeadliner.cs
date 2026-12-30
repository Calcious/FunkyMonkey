using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Headliner, the outfit for beating Electro Pop Flamingo: a white tailcoat cut off at the waist with two long tails, gold star buttons and feathered shoulders, a hot pink sash,
/// a black hakama full of sequins, a white straw hat with a gold band and a pink plume, and pink glasses in the shape of stars.
/// The sequins are counted along and across each leg, so they bend with the knee and never crawl.
/// </summary>
public sealed partial class FunkyRig
{
    /// <summary>A gold star of five pixels with a dark side.</summary>
    void StarButton(Pt q, bool far = false) => g.Add(Mat.Gold, Rgba.Clear, t => { int x = (int)Math.Floor(q.X), y = (int)Math.Floor(q.Y); foreach (var (dx, dy, k) in new[] { (0, -1, Gold.Hi), (-1, 0, Gold.Light), (0, 0, Gold.Light), (1, 0, Gold.Mid), (0, 1, Gold.Dark) }) t.C.Set(x + dx, y + dy, far ? Gold.Dark : k); });
    /// <summary>A short soft feather: pale at the root, pink at the point.</summary>
    void Down(Pt a, double deg, double len, double w, bool far) => g.Add(Mat.Hair, Look.Feather.Line, t =>
    {
        Ramp r = far ? new(Look.Feather.Line, Look.Feather.Line, Look.Feather.Dark, Look.Feather.Mid, Look.Feather.Light) : Look.Feather; Pt e = a + Dir(deg, len), m = Mix(a, e, .55) + Dir(deg + 90, .8); t.Ribbon(new[] { a, m, e }, w * .8, w, .4).Form(r, 1, 1);
        if (!far) { t.Stroke(Look.Haori.Light, a, Mix(a, m, .8)); t.Dot(e - Dir(deg, 1.5), Look.Accent); }
    });
    /// <summary>One coat tail: long, slim, pointed, gold along the edge. The lining shows on the side that is open.</summary>
    void CoatTail(Func<double, double, double, Pt> at, double x, double wide, double len, bool far)
    {
        Ramp r = far ? HaoriFar : Haori, lin = Look.Lining; Pt Low(Pt q) => q with { Y = Math.Min(q.Y, Ground - 2) };
        Pt a = at(x - wide * .5, -3, 0), b = at(x + wide * .5, -3, 0), c = Low(at(x + wide * .1, len * .55, .8)), d = Low(at(x - wide * 1.3, len, 1.5)), e = Low(at(x - wide * 1.35, len * .5, .9));
        if (!far) g.Add(Mat.Leather, lin.Line, t => t.Shape(new[] { b, c + (c - e) * .35, d + (c - e) * .2, d }).Form(lin, 0, 1));
        g.Add(Mat.Cloth, r.Line, t => { t.Shape(new[] { a, b, c, d, e }).Form(r, far ? 1 : 2, 1, far ? 0 : 1); t.Stroke(r.Dark, Mix(a, b, .5), Mix(c, e, .5), Mix(c, d, .7)); t.Free(far ? Look.TrimFar : Look.Trim, b, c, d); });
    }
    void GalaTails(bool far, Func<double, double, double, Pt> at)
    {
        if (far) { CoatTail(at, 4.6, 4, 15, true); return; }
        CoatTail(at, -2.4, 6.4, 21, false);
        // the ends of the sash hang over the hip
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { at(1.6, -3, 0), at(4.4, -3, 0), at(4.2, 5, .6), at(3.2, 10, 1), at(1.8, 7.6, .9), at(.2, 9, 1) }).Form(Obi, 1, 1); t.Free(Gold.Mid, at(3.6, 8.4, .95), at(3.2, 10, 1)); });
    }
    /// <summary>Repaints the lit leg with sequins on a slanted grid that belongs to the bones.</summary>
    void Sequins(Part t, Ramp r, bool far, Pt hip, Pt knee, Pt hem)
    {
        Pt a = knee - hip, b = hem - knee; double la = Math.Max(1, a.Length), lb = Math.Max(1, b.Length); a *= 1 / la; b *= 1 / lb; Pt m = a + b; m = m.Length < .1 ? a : m;
        for (int y = 0; y < Height; y++) for (int x = 0; x < Width; x++)
        {
            Rgba c = t.C.Get(x, y); if (c.A == 0) continue; Pt q = new Pt(x + .5, y + .5) - knee; bool shin = q.X * m.X + q.Y * m.Y > 0; Pt u = shin ? b : a;
            int i = (int)Math.Floor(la + 30 + q.X * u.X + q.Y * u.Y), j = (int)Math.Floor(30.5 - q.X * u.Y + q.Y * u.X); if (i % 3 != 0 || (j + i / 3 * 2) % 4 != 0) continue; int n = (i * 7 + j * 5) % 11;
            t.C.Set(x, y, far ? n < 4 ? Look.CheckMid : r.Light : n == 0 ? White : n < 4 ? Look.CheckLit : n < 6 ? Look.Patch : r.Hi);
        }
    }
    static readonly Rgba White = Rgba.Hex("FFFFFF");
    void Glam(bool far, Ramp r, Pt hip, Pt knee, Pt ankle)
    {
        Pt sag = new(-1.1 - p.Drag * .22, 1 - p.Lift * .28), ax = ankle - knee; double len = Math.Max(1, ax.Length); ax *= 1 / len; Pt n = new(-ax.Y, ax.X), hem = knee + ax * Math.Min(11, len * .72) + sag * .5, k = knee + sag * .4, top = hip + (hip - knee) * (1 / Math.Max(1, (hip - knee).Length));
        g.Add(far ? Mat.Leather : Mat.Hair, r.Line, t => { t.Ribbon(new[] { top, Mix(hip, knee, .5) + sag * .4, k, Mix(k, hem, .6), hem }, 3.7, 4.7, 4.6, 4.8, 5.4).Form(r, 1, 1, 1); t.Stroke(r.Line, Mix(hip, knee, .35), Mix(hip, knee, .9) + new Pt(1, 1)); Sequins(t, r, far, hip, knee, hem); });
        g.Add(Mat.Gold, Rgba.Clear, t => { t.Free(far ? Gold.Dark : Gold.Mid, hem - n * 4.6, hem + n * 4.6); if (!far) t.Free(Gold.Light, hem - n * 4.6 - ax, hem - n * .6 - ax); });
    }

    void GalaCoat()
    {
        // black sequinned shirt, far half of the coat, near half cut off above the sash, pink satin lapel
        g.Add(Mat.Leather, Look.Shirt.Line, t => { t.Shape(new[] { T(-2, -18), T(4, -20), T(7.2, -16.5), T(7.6, -10), T(5.6, 0), T(-3, 0) }).Form(Look.Shirt, 0, 1); foreach (var (x, y) in new[] { (3.4, -15.0), (5.4, -12.6), (3.6, -10.4), (5.6, -8.0), (3.4, -6.4) }) t.Dot(T(x, y), y < -12 ? Look.CheckLit : Look.Shirt.Hi); });
        g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { T(6, -18.4), T(8.8, -16), T(9.2, -9), T(8, -4.6), T(6.2, -5.4), T(7, -11) }).Form(HaoriFar, 0, 1); t.Free(Look.AccentDark, T(6, -17.6), T(6.9, -11.4)); });
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            t.Shape(new[] { T(-5.2, -16), T(-2.5, -19.6), T(-.6, -19), T(1.8, -12.6), T(2.8, -5.4), T(-1, -3.6), T(-5, -3.8), T(-6, -9) }).Form(Haori, 2, 1, 1); t.Free(Look.Trim, T(2.8, -5.6), T(-1, -3.8), T(-5, -4));
            t.Paint(new[] { T(-2, -19.6), T(-.4, -19.4), T(2.6, -12), T(2.4, -9.6), T(-.4, -13.4) }, Look.Accent); t.Stroke(Look.AccentHi, T(-1, -18), T(1.4, -12.6));
        });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-4.8, -4), T(6, -4), T(5.8, .4), T(-4.8, .4) }).Form(Obi, 1, 1, 1); t.Stroke(Obi.Dark, T(-4, -1.4), T(5, -1.8)); t.Disc(T(3, -1.8), 2.2, 2.2).Form(Obi, 1, 1); });
        StarButton(T(.6, -7.6)); StarButton(T(-2.4, -6.6));
        Down(T(7, -17), -20 + Turn - p.Lift, 6, 1.9, true); Down(T(7, -15.6), 16 + Turn - p.Lift, 6.4, 1.9, true);
        // a star on a chain where the beads used to be
        Pt low = T(5, -12.4) + new Pt(-p.Drag * .1, 0); g.Add(Mat.Gold, Rgba.Clear, t => { t.Dash(Gold.Light, Gold.Dark, 1, T(.2, -17), T(2.4, -14), low); t.Dash(Gold.Light, Gold.Dark, 1, T(7.6, -16), low); }); StarButton(low);
        double w = p.Drag * .8, l = p.Lift * .7; Down(T(-2.4, -17.6), 214 + Turn + l * .5 - w, 8, 2.1, false); Down(T(-3, -16.4), 184 + Turn + l - w, 8.6, 2.1, false);
    }
    void GalaBack()
    {
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-6, -16), T(0, -18.4), T(6, -16), T(5.6, -8), T(5, -3), T(-5, -3), T(-5.6, -8) }).Form(Haori, 1, 1, 1); t.Free(Look.Trim, T(-5, -3.6), T(5, -3.6)); });
        g.Stamp(Look.BigStar, T(0, -10), Snap(Turn), Mat.Gold, Rgba.Clear);
        foreach (var (x, d) in new[] { (-4.6, 208), (4.6, -28), (-4.8, 176), (4.8, 4) }) Down(T(x, -16.4), d + Turn, 7.6, 2, false);
        g.Add(Mat.Cloth, Look.Lining.Line, t => t.Shape(new[] { T(-3.6, -20), T(3.6, -20), T(4.4, -16.6), T(-4.4, -16.6) }).Form(Look.Lining, 1, 1));
    }
    /// <summary>Slim white sleeve down to the wrist, a turned pink cuff with a gold star, and the feathers of the shoulder on top.</summary>
    void GalaSleeve(Pt s, Pt e, Pt h, bool far, Ramp r)
    {
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X), w = h - u * 2.4, c = h - u * 5.4;
        g.Add(Mat.Cloth, r.Line, t => t.Ribbon(new[] { e, w }, 2.7, 2.3).Form(r, 1, 1));
        g.Add(Mat.Cloth, r.Line, t => { t.Ribbon(new[] { s, Mix(s, e, .5), e }, 3.5, 3.2, 2.8).Form(r, far ? 1 : 2, 1, far ? 0 : 1); t.Stroke(r.Dark, Mix(s, e, .55), e); });
        g.Add(Mat.Cloth, Look.Lining.Line, t => { t.Shape(new[] { c - n * 3.1, c + n * 3.1, w + n * 2.6, w - n * 2.6 }).Form(Look.Lining, far ? 0 : 1, far ? 2 : 1); t.Free(far ? Gold.Dark : Gold.Light, w - n * 2.4, w + n * 2.4); });
        if (far || p.Back) return; double l = p.Lift * .8; foreach (var (x, d, len) in new[] { (-2.4, 146.0, 8.0), (.2, 112.0, 8.4), (2.6, 76.0, 7.4) }) Down(s + new Pt(x, -2).Rotate(Turn), d + Turn + l, len, 2.1, false);
    }
}

public sealed partial class FunkyLook
{
    /// <summary>White tailcoat, feathers, sequins, star glasses, a pink plume on a white hat.</summary>
    public bool Gala; public Stamp BigStar;
    static FunkyLook MakeGala()
    {
        var l = new FunkyLook
        {
            Gala = true, Haori = Ramp.Of("4C2A52", "BC92C2", "EDD9F0", "FFFFFF", "FFFFFF"), HaoriFar = Ramp.Of("341C3E", "7E5C8C", "AE8CB8", "D2B8DA", "EDD9F0"),
            Hakama = Ramp.Of("08070D", "14121E", "262334", "423C58", "7A7098"), HakamaFar = Ramp.Of("06050A", "0E0C16", "1A1826", "2C283C", "423C58"),
            Obi = Ramp.Of("4A0630", "B00E68", "FF1493", "FF69BA", "FFC4E6"), Saya = Ramp.Of("30061E", "8A0C54", "E01A86", "FF69BA", "FFC4E6"), Straw = Ramp.Of("4E3A52", "BFA4C0", "F0E4EE", "FFFFFF", "FFFFFF"),
            Lining = Ramp.Of("4A0630", "B00E68", "FF1493", "FF69BA", "FFC4E6"), Shirt = Ramp.Of("08070D", "14121E", "262334", "423C58", "9A8CBC"), Feather = Ramp.Of("5A1448", "E0509C", "FF9AD0", "FFD4EC", "FFFFFF"),
            CheckLit = Rgba.Hex("FF69BA"), CheckMid = Rgba.Hex("8A2A64"), Patch = Rgba.Hex("35C8FF"),
            Accent = Rgba.Hex("FF1493"), AccentDark = Rgba.Hex("B00E68"), AccentHi = Rgba.Hex("FFB6E8"), Rim = Rgba.Hex("FF8CCB"), Trim = Gold.Mid, TrimFar = Gold.Dark, Hem = Gold.Light,
            Lens = Rgba.Hex("FF1493"), LensSheen = Rgba.Hex("D01080"), LensGlint = Rgba.Hex("FFD6F0"), LensLow = Rgba.Hex("FF4CB0"), LensLowest = Rgba.Hex("FF8CD0"), LensEdge = Rgba.Hex("FFFFFF"), Buckle = Rgba.Hex("FFD873"), BuckleFar = Rgba.Hex("B0621F"),
        }.Cut();
        // the star glasses: the round ones come off, then one star over each eye
        string[] near = { "...p...", "..ppp..", "ppwpppp", ".pwppP.", ".ppppP.", "pp...PP" }, away = { "..p..", ".ppp.", "pwppP", ".pppP", "pp.PP" }; var k = new Dictionary<char, Rgba> { ['p'] = l.Lens, ['P'] = Rgba.Hex("C80E78"), ['w'] = Rgba.Hex("FFFFFF") };
        foreach (var f in new[] { l.Sly, l.Smirk, l.Fierce, l.Hurt, l.Cackle, l.Tongue })
        {
            int drop = f == l.Hurt ? 1 : 0;
            for (int y = 5; y < 11; y++) for (int x = 3; x < 16; x++) { Rgba c = f.C.Get(x, y); if (c == l.Lens || c == l.LensGlint || c == l.LensSheen || c == Gold.Mid) f.C.Set(x, y, x < 5 ? Fur.Mid : y == 5 ? Fur.Dark : x == 5 && y > 7 ? Skin.Mid : Skin.Light); }
            f.C.Set(3, 7, Gold.Mid); f.C.Set(2, 7, Gold.Mid); f.C.Set(11, 7, Gold.Light);
            for (int y = 0; y < 6; y++) for (int x = 0; x < 7; x++) if (near[y][x] != '.') f.C.Set(4 + x, 5 + y + drop, k[near[y][x]]); for (int y = 0; y < 5; y++) for (int x = 0; x < 5; x++) if (away[y][x] != '.') f.C.Set(12 + x, 5 + y, k[away[y][x]]);
        }
        var s = new Dictionary<char, Rgba> { ['g'] = Gold.Mid, ['G'] = Gold.Light, ['W'] = Gold.Hi, ['o'] = Gold.Dark };
        l.BigStar = new(new Pt(4.5, 4), s, "....W....", "....G....", "...GGg...", "GGGWGgggo", ".GGGgggo.", "..GGggo..", "..Gg.go..", ".Gg...go.");
        return l;
    }
    static readonly Ramp Ostrich = Ramp.Of("5A0A3C", "C81480", "FF3CA4", "FF8CCB", "FFE0F4");
    /// <summary>A fat curly plume that stands up behind the cone and falls over backwards. Every lock is its own small feather.</summary>
    void GalaPlume(Fig g, Func<double, double, Pt> H, double k)
    {
        Pt In(Pt q) => new(Math.Clamp(q.X, 6, g.W - 7), Math.Clamp(q.Y, 6, g.H - 1)); var spine = Curve(new[] { H(-4, -4), H(-7.6, -12), H(-14, -16.6), H(-21, -15), H(-25, -8.4) }, 6);
        g.Add(Mat.Metal, Ink, t =>
        {
            for (int i = 3; i < spine.Count - 1; i += 3) { Pt u = spine[i + 1] - spine[i - 1]; u *= 1 / Math.Max(.01, u.Length); Pt n = new(-u.Y, u.X); double s = (double)i / spine.Count, len = (3.4 + 3.4 * Math.Sin(s * Math.PI)) * k; foreach (int side in new[] { -1, 1 }) t.Ribbon(new[] { In(spine[i]), In(spine[i] + n * (side * len * .7) + u * len * .3), In(spine[i] + n * (side * len) + u * len) }, 1.5 * k, 1.6 * k, .4); }
            t.Ribbon(spine.Where((_, i) => i % 6 == 0).Select(In).ToArray(), .8 * k, 2 * k, 2.6 * k, 2.8 * k, 1.2 * k).Form(Ostrich, 1, 1, 1); t.Stroke(Ostrich.Hi, spine.Skip(2).Select(In).ToArray());
        });
    }
    /// <summary>Gold band with a star in front, gold edge.</summary>
    void GalaHat(Part t, Func<double, double, Pt> H)
    {
        t.Paint(new[] { H(-6.8, -5.8), H(-2, -4.8), H(2, -4.8), H(6.8, -5.8), H(10.6, -3), H(4, -1.4), H(-4, -1.4), H(-10.6, -3) }, Gold.Mid); t.Stroke(Gold.Hi, H(-7.6, -4.6), H(-3, -3.6), H(3, -3.6), H(8, -4.6)); t.Stroke(Gold.Dark, H(-10.5, -2.6), H(-4, -1.4), H(4, -1.4), H(10.5, -2.6));
        Pt c = H(5, -2.8); foreach (var (x, y) in new[] { (0, 0), (1, 0), (-1, 0), (0, -1), (0, 1) }) t.Stroke(Accent, c + new Pt(x, y), c + new Pt(x, y)); t.Dot(c, Rgba.Hex("FFFFFF"));
        t.Stroke(Accent, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
    }
}

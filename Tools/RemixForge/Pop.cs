using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Costume Change. Five spotlights, five outfits in five beats: every one of them hangs in his own wardrobe. Then one pose, and the whole stage goes off.</summary>
public sealed class Pop : Scene
{
    static readonly Rgba Nk = Rgba.Hex("0E0616"), Hot = Rgba.Hex("FF1493"), Pink = Rgba.Hex("FF69BA"), Blush = Rgba.Hex("FFB6E8"), Purple = Rgba.Hex("A020F0"), Blue = Rgba.Hex("00BFFF"), Aqua = Rgba.Hex("00FFFF"), GoldC = Rgba.Hex("FFD700"), White = Rgba.Hex("FFFFFF"), Wine = Rgba.Hex("7A0E50"), Lamp0 = Rgba.Hex("FFF0C8");
    static readonly Rgba[] Velvet = Stage.Pal("0C040E", "1E0618", "3A0A2A", "5E0E3E", "8A1254", "C01A74", "F04CA0"), Floor = Stage.Pal("08040E", "12091E", "20102E", "341A44", "52285E", "7E3E82", "C070B4", "FFC0E8"), Wood = Stage.Pal("0A0408", "1E0E12", "3A1C1C", "5E3226", "8E5434", "C88A4C", "FFD890"), Gild = Stage.Pal("1E0E08", "5A2E0E", "A06416", "E0A028", "FFD85A", "FFF6C8"), Glass = Stage.Pal("0A0818", "161434", "28285A", "4A4C8E", "8A90D0", "E0E8FF"), Tube = Stage.Pal("4A0A3A", "C40A70", "FF1493", "FF69BA", "FFB6E8", "FFFFFF"), Dark = Stage.Pal("040208", "0A0514", "160C26", "2A1840", "4E2C6A", "A04CA8", "FF9CD4");

    // ---------------------------------------------------------------- the wardrobe, colors as in the sprites
    sealed record Suit(Ramp Coat, Ramp CoatFar, Ramp Pants, Ramp Sash, Ramp Hat, Rgba Band, Rgba BandDark, Rgba BandHi, Rgba Lens, Rgba LensMid, Rgba LensLow, Rgba Glint, Rgba Spot);
    static Ramp R(string a, string b, string c, string d, string e) => Ramp.Of(a, b, c, d, e); static Rgba X(string h) => Rgba.Hex(h);
    static readonly Ramp Gala = R("4C2A52", "BC92C2", "EDD9F0", "FFFFFF", "FFFFFF"), Feather = R("5A1448", "E0509C", "FF9AD0", "FFD4EC", "FFFFFF"), Ostrich = R("5A0A3C", "C81480", "FF3CA4", "FF8CCB", "FFE0F4"), Black = R("08070D", "14121E", "262334", "423C58", "9A8CBC"), Sash = R("4A0630", "B00E68", "FF1493", "FF69BA", "FFC4E6");
    static readonly Suit[] Suits =
    [
        new(R("5A3A30", "BE9F84", "EBDCBE", "FFF3D8", "FFFFFF"), R("4A2E28", "8E7058", "BE9F84", "DCC8A8", "FFF3D8"), R("5A3A30", "B4947A", "DDCAA8", "F6E8CA", "FFFBEE"), R("3A0A12", "7E1220", "BE1E38", "E24A5A", "FF9088"), R("4A342A", "BFA27E", "EADBBC", "FFF5DE", "FFFFFF"), X("BE1E38"), X("7E1220"), X("FF9088"), X("5A2206"), X("BC5A0A"), X("F09A30"), X("FFE0A0"), Lamp0),
        new(R("0A0C12", "1B1E28", "2C303E", "59627A", "9AA6BE"), R("07080C", "12141C", "1B1E28", "2C303E", "59627A"), R("16233C", "35537C", "4E78AA", "7CA6D4", "BCDCF4"), R("0E0A0C", "2C1A1C", "4A2A28", "6E4238", "9A6450"), R("0E0A0C", "2A2028", "443842", "6A5C68", "A898A4"), X("FF7A1A"), X("A03C0A"), X("FFC080"), X("14080A"), X("8A2A0E"), X("FF7A1A"), X("FFD0A0"), X("FF9A50")),
        new(R("0C1434", "23468C", "3C74C4", "82B8F2", "E2F6FF"), R("080E26", "182E60", "23468C", "3C74C4", "82B8F2"), R("0A0C26", "191C48", "272C68", "454EA0", "7C8CE0"), R("30082C", "8E1460", "E42C8C", "FF72B8", "FFC4E2"), R("0A0C26", "23306C", "3A4E9C", "6C8CD8", "C4E4FF"), X("35E6FF"), X("1A7AA8"), X("E2FFFF"), X("35E6FF"), X("1A9AD0"), X("E42C8C"), White, X("60D8FF")),
        new(R("120A2C", "2E1A62", "4A2C94", "6E48C6", "A98AF0"), R("0C0720", "1E1144", "2E1A62", "4A2C94", "6E48C6"), R("4A2412", "A8681E", "DCA038", "F4CC68", "FFEDB0"), R("08302E", "0F7A66", "1FC98B", "6CEBB0", "C8FFE0"), R("1C0E3A", "4A2C94", "7A50D0", "AC84F4", "E4D0FF"), X("7CF6EC"), X("2AA09A"), X("E8FFFC"), X("1A0A3A"), X("6E2AC0"), X("A45CFF"), X("E8D0FF"), X("B870FF")),
        new(Gala, R("341C3E", "7E5C8C", "AE8CB8", "D2B8DA", "EDD9F0"), R("08070D", "14121E", "262334", "423C58", "7A7098"), Sash, R("4E3A52", "BFA4C0", "F0E4EE", "FFFFFF", "FFFFFF"), X("FFC81E"), X("B87414"), X("FFFBD8"), Hot, X("FF4CB0"), X("FF8CD0"), White, Pink),
    ];
    static Rgba Swap(Rgba c, Ramp a, Ramp b) => c == a.Line ? b.Line : c == a.Dark ? b.Dark : c == a.Mid ? b.Mid : c == a.Light ? b.Light : c == a.Hi ? b.Hi : c;
    /// <summary>Recolors what the doll wears by default. Fur, skin and gold stay his.</summary>
    static void Dress(Doll d, Suit s)
    {
        Ramp h = Doll.HakamaFar, far = new(s.Pants.Line, s.Pants.Line.To(s.Pants.Dark, .5), s.Pants.Dark, s.Pants.Dark.To(s.Pants.Mid, .5), s.Pants.Mid);
        d.Grade((x, y, c, m) => m switch
        {
            Mat.Pants => Swap(Swap(c, h, far) is var q && q != c ? q : c, Doll.Hakama, s.Pants),
            Mat.Straw => c == Doll.Accent ? s.Band : c == Doll.AccentDark ? s.BandDark : c == Doll.AccentHi ? s.BandHi : Swap(c, Doll.Straw, s.Hat),
            Mat.Gold => c == X("10141C") ? s.Lens : c == X("2A5C62") ? s.LensMid : c == X("3F8288") ? s.LensLow : c == X("8FC8C4") || c == Doll.White ? s.Glint : c,
            Mat.Cloth or Mat.Prop => Swap(Swap(Swap(c, Doll.Obi, s.Sash) is var o && o != c ? o : c, Doll.Haori, s.Coat), Doll.HaoriFar, s.CoatFar),
            _ => c
        });
    }

    // ---------------------------------------------------------------- what the doll has no part for
    static void Star(Doll d, Pt c, double r, Ramp k, double deg = 0) => d.Add(Mat.Metal, k.Line, t => t.Shape(IntroPop.Star5(c, r, deg)).Vol(k, 3));
    static readonly Ramp Gold = R("4A2408", "B87414", "FFC81E", "FFE874", "FFFBD8");
    static void Chain(Doll d, Rgba a, Rgba b, params double[] v) { var c = Curve([.. Pts(v).Select(p => d.B(p.X, p.Y))], 8); d.Add(Mat.Metal, Nk, t => { for (int i = 0; i < c.Count; i += 2) t.C.Ellipse(c[i], 1.8, 1.8, i % 4 == 0 ? a : b); }); }
    static Pt[] Bs(Doll d, params double[] v) => [.. Pts(v).Select(p => d.B(p.X, p.Y))]; static Pt[] Hs(Doll d, params double[] v) => [.. Pts(v).Select(p => d.Hd(p.X, p.Y))];
    /// <summary>A sleeveless arm: shoulder, elbow, wrist with studded leather.</summary>
    static void Bare(Doll d, bool far, Pt target, double bend, Hand hand, double deg, bool up = true)
    {
        Pt s = far ? d.ShF : d.ShN; var (e, h) = Ik(s, target, 39, 40, bend); Ramp f = far ? Doll.Fur.Down : Doll.Fur; Pt u = Unit(h - e), n = Norm(u);
        d.Add(Mat.Fur, Doll.Fur.Line, t => { t.Ribbon([s, Mix(s, e, .45), e, Mix(e, h, .4), h], 11, 9.6, 8, 7.4, 5.4).Vol(f, 7); for (int i = 0; i < 9; i++) { Pt q = i < 5 ? Mix(s, e, .25 + i * .16) : Mix(e, h, .1 + (i - 5) * .13); q += P((Rnd(i, 3) - .5) * 9, (Rnd(i, 4) - .5) * 9); t.Stroke(i % 2 == 0 ? f.Light : f.Dark, q, q + u * 6); } });
        d.Add(Mat.Metal, Nk, t => { Pt q = h - u * 11, z = h - u * 3; t.Shape([q - n * 8, q + n * 8, z + n * 7, z - n * 7]).Vol(Black, 4); foreach (double k in new[] { -4.6, 0, 4.6 }) t.Spot(Mix(q, z, .5) + n * k, 1.6, 1.6, X("E4EEF0")); }); d.Palm(h, deg, hand, far, up);
    }
    static void Plumes(Doll d, bool far) { Pt s = far ? d.ShF : d.ShN; int k = far ? 1 : -1; foreach (var (a, l) in new[] { (88.0, 25.0), (62, 30), (36, 33), (-44, 24), (10, 35), (-18, 31) }) d.Grow(far ? Feather.Down with { Mid = Feather.Dark.To(Feather.Mid, .5) } : Feather, s + P(-k * 5, -6), (k > 0 ? a : 180 - a) + d.Lean, l, 7, k * 16, (int)a + 90, k, Hot); d.Add(Mat.Metal, Gold.Line, t => t.Disc(s + P(-k * 4, -8), 8, 5, d.Lean).Vol(Gold, 4)); }

    static void Saturday(Doll d)
    {
        d.Add(Mat.Metal, Black.Line, t => t.Shape(Bs(d, -12, -8, 14, -8, 12, 12, 3, 44, -4, 30, -10, 8)).Vol(Black, 6, 9)); d.Add(Mat.Metal, Doll.Fur.Line, t => t.Shape(Bs(d, -6, -8, 9, -8, 7, 6, 2, 20, -3, 8)).Vol(Doll.Fur, 4, 9));
        var w = Suits[0].Coat; foreach (var v in new[] { new[] { 13.0, -8, 21, -3, 26, 10, 19, 14, 22, 18, 5, 48, 8, 26, 12, 8 }, new[] { -11.0, -9, -21, -4, -28, 10, -20, 14, -24, 19, 3, 50, -3, 28, -9, 8 } }) d.Add(Mat.Metal, w.Line, t => { t.Shape(Bs(d, v)).Vol(w, 5); t.Stroke(w.Dark, Bs(d, v[8], v[9], v[6], v[7])); });
        Chain(d, Gold.Light, Gold.Dark, -9, -4, -3, 14, 3, 20, 7, 12, 11, -4); Star(d, d.B(3, 23), 7, Gold);
    }
    static void Tour(Doll d)
    {
        d.Add(Mat.Metal, Black.Line, t => { t.Shape(Bs(d, -10, -8, 13, -8, 17, 20, 15, 53, -6, 53, -8, 18)).Vol(Black, 7, 9); Rgba b = X("E8E0D0"), o = X("FF7A1A"); t.Spot(d.B(4, 23), 10, 9, o).Spot(d.B(4, 22), 8, 7.4, b).Paint(Bs(d, -1, 26, 9, 26, 8, 34, 0, 34), b).Spot(d.B(0.4, 22.6), 2.6, 2.6, Black.Line).Spot(d.B(7.4, 22.6), 2.6, 2.6, Black.Line).Paint(Bs(d, 4, 25.6, 5.6, 28.4, 2.4, 28.4), Black.Line); foreach (double x in new[] { 1.4, 4, 6.6 }) t.Stroke(Black.Line, Bs(d, x, 30, x, 34)); t.Stroke(o, Bs(d, -5, 41, 14, 41)).Stroke(o, Bs(d, -3, 45, 12, 45)); });
        foreach (var (x, y) in new[] { (-22.0, 2.0), (-26, 9), (-28, 17), (-28, 26), (-27, 35), (20, 6), (22, 14), (22, 23) }) d.Add(Mat.Metal, Nk, t => t.Shape([d.B(x - 3, y + 2), d.B(x, y - 4), d.B(x + 3, y + 2)]).Vol(Doll.Steel, 2));
    }
    static void Horns(Doll d) { foreach (int s in new[] { -1, 1 }) d.Add(Mat.Metal, Nk, t => { Pt[] p = s < 0 ? Hs(d, 31, 14, 20, 6, 17, -6, 24, -13) : Hs(d, 61, 14, 74, 8, 79, -3, 74, -12); t.Ribbon(p, 6.4, 5.4, 3.6, .6).Vol(R("2A2018", "8A7458", "D0BC98", "F2E6CC", "FFFFFF"), 4); foreach (double q in new[] { .2, .4, .6 }) { var c = Curve(p); Pt m = c[(int)(c.Count * q)]; t.Bend(X("6A5640"), m + P(-6, -1), m + P(0, 2), m + P(6, -1)); } }); }
    static void Rider(Doll d, bool head)
    {
        Rgba n = X("35E6FF"), z = X("E2FFFF");
        if (!head) { d.Add(Mat.Metal, Rgba.Clear, t => { foreach (var v in new[] { Bs(d, -26, 8, -22, 24, -14, 34, -13, 54), Bs(d, 24, 10, 22, 26, 16, 38, 16, 54) }) { for (int i = 0; i < 3; i++) t.C.Limb(v[i], v[i + 1], 1.6, 1.6, X("1A7AA8")); for (int i = 0; i < 3; i++) t.C.Limb(v[i], v[i + 1], .8, .8, n); } }); Star(d, d.B(3, 28), 9, R("30082C", "8E1460", "E42C8C", "FF72B8", "FFC4E2")); return; }
        d.Add(Mat.Metal, Nk, t => { t.Shape(Hs(d, 38, 41, 58, 40, 80, 38, 81, 49, 74, 55, 64, 52, 58, 57, 44, 56, 38, 49)); t.Tint((x, y, _) => { double v = (y - d.Hd(60, 38).Y) / 18; v += (PixelCanvas.Bayer(x, y) - .5) * .16; return v < .16 ? z : v < .5 ? n : v < .74 ? X("1A9AD0") : X("E42C8C"); }); foreach (double q in new[] { 46.0, 50 }) t.Band(White, q > 48 ? .6 : 1.4, Hs(d, q + 4, 41, q - 2, 55)); });
    }
    static void Purple4(Doll d) { Ramp m = Suits[3].Sash; foreach (var v in new[] { new[] { 13.0, -7, 14, 12, 10, 34, 5, 54 }, new[] { -12.0, -8, -9, 10, -2, 30, 3, 54 } }) d.Add(Mat.Metal, m.Line, t => { var p = Bs(d, v); t.Ribbon(p, 4.4, 5, 4.6).Vol(m, 3); var c = Curve(p, 4); for (int i = 1; i < c.Count; i += 2) t.Spot(c[i], 1.8, 1.8, i % 4 == 1 ? X("E8FFFC") : GoldC); }); }
    static void Gown(Doll d)
    {
        d.Add(Mat.Metal, Black.Line, t => { t.Shape(Bs(d, -10, -8, 13, -8, 15, 14, 9, 54, -2, 54, -7, 18)).Vol(Black, 6, 9); for (int i = 0; i < 40; i++) t.Paint([d.B(-8 + Rnd(i, 1) * 24, -4 + Rnd(i, 2) * 56) is var q ? q : q, q + P(1.6, 0), q + P(1.6, 1.6), q + P(0, 1.6)], i % 4 == 0 ? Pink : i % 5 == 0 ? Blue : Black.Hi); });
        foreach (var v in new[] { new[] { 12.0, -9, 18, -5, 20, 10, 12, 32, 9, 52, 7, 50, 9, 24 }, new[] { -11.0, -9, -19, -5, -20, 12, -9, 34, -2, 54, 1, 50, -5, 22 } }) d.Add(Mat.Metal, Sash.Line, t => t.Shape(Bs(d, v)).Vol(Sash, 5)); foreach (var (x, y) in new[] { (-17.0, 34.0), (-14, 46) }) Star(d, d.B(x, y), 5, Gold); Chain(d, Gold.Light, Gold.Dark, -8, -4, 0, 12, 4, 15, 8, 9, 11, -4); Star(d, d.B(4, 18), 6.4, Gold);
    }
    static void Tails(Doll d, double w) { foreach (int k in new[] { 0, 1 }) d.Add(Mat.Metal, Gala.Line, t => { Pt[] p = [d.B(-26 + k * 14, 58), d.B(-10 + k * 14, 58), d.B(-22 + k * 10 + w, 104), d.B(-38 + k * 10 + w * 1.5, 128), d.B(-36 + k * 12 + w, 96)]; t.Shape(p).Vol(k == 0 ? Gala.Down with { Dark = Gala.Dark, Line = Gala.Line } : Gala, 6); t.Band(Gold.Mid, 1.2, p[1], p[2], p[3]); }); }
    static void Sequins(Doll d) { int n = 0; for (int y = 4; y < 240; y += 5) for (int x = 2 + y / 5 % 2 * 3; x < 240; x += 6) { int k = y * 240 + x; n++; if (d.M[k] != Mat.Pants || d.C.Px[k] == Suits[4].Pants.Line) continue; Rgba c = (n * 7 % 9) switch { 0 => White, 1 or 2 => Pink, 3 => Blue, _ => X("7A7098") }; d.C.Px[k] = c; if (n * 7 % 9 < 3 && d.M[k + 1] == Mat.Pants) d.C.Px[k + 1] = c; } }
    static void StarGlasses(Doll d) { foreach (var (x, y, r) in new[] { (50.5, 49.0, 13.6), (72.0, 47.0, 11.0) }) { Pt c = d.Hd(x, y); d.Add(Mat.Metal, Nk, t => { t.Shape(IntroPop.Star5(c, r, d.HeadRot, .52)).Flat(White); t.Paint(IntroPop.Star5(c, r - 3, d.HeadRot, .52), Hot).Paint([.. IntroPop.Star5(c, r - 3, d.HeadRot, .52).Skip(4).Take(4)], X("FF8CD0")); t.Band(White, .8, c + P(-3, 0), c + P(0, -4)); }); } }
    static void HatPlume(Doll d) { var s = Curve(Hs(d, 38, 18, 24, 2, 5, -4, -9, 9), 7); d.Add(Mat.Metal, Ostrich.Line, t => { for (int i = 1; i < s.Count - 1; i++) { Pt u = Unit(s[i + 1] - s[i - 1]), n = Norm(u); double q = i / (double)s.Count, l = 7 + 8 * Math.Sin(q * 3.1); foreach (int k in new[] { -1, 1 }) t.Ribbon([s[i], s[i] + n * k * l * .7 + u * l * .3, s[i] + n * k * l + u * l * .9], 2.4, 2.4, .6); } t.Vol(Ostrich, 5); for (int i = 2; i < s.Count - 2; i += 2) { Pt u = Unit(s[i + 1] - s[i - 1]), n = Norm(u); foreach (int k in new[] { -1, 1 }) t.Bend(Ostrich.Dark, s[i], s[i] + n * k * 6 + u * 3, s[i] + n * k * 9 + u * 9); } t.Bend(Ostrich.Hi, [.. s]); }); }

    static void Cone(PixelCanvas o, double from, double x, double half, Rgba c, double a)
    {
        for (int y = 0; y < 236; y++) for (int i = 0; i < 240; i++) { double t = y / 232.0, m = from + (x - from) * t, h = 14 + (half - 14) * t, q = Math.Abs(i - m) / h; if (q < 1) Lamp.Lay(o, i, y, c, a * (q > .86 ? .5 : 1) * (.6 + t * .4), 5, false); }
        for (int y = 218; y < 240; y++) for (int i = 0; i < 240; i++) { double u = (i - x) / (half * 1.08), v = (y - 230) / 11.0; if (u * u + v * v < 1) Lamp.Lay(o, i, y, u * u + v * v < .6 ? White : c, a * 1.4, 5, false); }
    }

    public override PixelCanvas Frame(int i)
    {
        int n = Math.Min(i, 4); var s = Suits[n]; bool hit = i == 5; var d = new Doll { K = 1, Light = hit ? Unit(P(.1, -.95)) : Unit(P(-.35, -.9)), Wind = new double[] { -3, -5, -2, -4, 0, -13 }[i], Lift = hit ? 12 : 0, Coat = Doll.Haori }; const double G = 224;
        void Coat() { d.Skirt(26); }
        void Head() { d.Head(); }
        switch (i)
        {
            case 0: // the finger goes up. Of course it does.
                d.Neck = P(110, 92); d.Lean = -7; d.HeadRot = -8; d.Tail(96, 164, 62, 176, 44, 164, 34, 146, 22, 150); d.Arm(true, P(178, 42), 1, Hand.Point, -58); d.Leg(true, P(160, G), -1); d.Leg(false, P(92, G), 1); d.Torso(); Coat(); Saturday(d); Head(); d.Arm(false, d.B(-24, 58), 1, Hand.Fist, 20); break;
            case 1: // both hands know what to do
                d.Neck = P(116, 96); d.Lean = 5; d.HeadRot = 4; d.Lips = Mouth.Shout; d.Brow = 3; d.Tail(98, 168, 60, 178, 40, 190, 28, 174, 20, 180); Bare(d, true, P(188, 62), -1, Hand.Horns, -66); d.Leg(true, P(172, G), -1); d.Leg(false, P(76, G), 1); d.Torso(); Tour(d); Horns(d); Head(); Bare(d, false, P(44, 70), 1, Hand.Horns, -112, false); break;
            case 2: // very cool, and he can hardly see a thing
                d.Neck = P(112, 92); d.Lean = -3; d.HeadRot = 6; d.Lips = Mouth.Flat; d.Tail(96, 166, 60, 184, 40, 178, 30, 160, 18, 166); d.Arm(true, d.Hd(98, 58), -1, Hand.Pinch, 196, false); d.Leg(true, P(152, G), -1); d.Leg(false, P(104, G), -1); d.Torso(); Coat(); Rider(d, false); Head(); Rider(d, true); d.Arm(false, d.B(-22, 58), 1, Hand.Fist, 20); break;
            case 3: // arms wide: yes, all of this
                d.Neck = P(116, 94); d.Lean = 2; d.HeadRot = -10; d.Brow = -2; d.Tail(100, 166, 64, 178, 44, 194, 30, 180, 20, 188); d.Arm(true, P(192, 100), -1, Hand.Open, -24); d.Leg(true, P(166, G), -1); d.Leg(false, P(90, G), 1); d.Torso(); Coat(); Purple4(d); Head(); d.Arm(false, P(42, 106), 1, Hand.Open, 200, false); break;
            case 4: // the last one. Hat down. Hold it. Hold it.
                d.Neck = P(118, 107); d.Lean = 0; d.HeadRot = 14; d.HeadOff = P(2, 4); Tails(d, 0); d.Tail(104, 168, 70, 184, 48, 180, 38, 162, 28, 168); d.Arm(true, d.B(28, 62), -1, Hand.Fist, 150); d.Leg(true, P(140, G), -1); d.Leg(false, P(108, G), -1); d.Torso(); Gown(d); Plumes(d, true); HatPlume(d); Head(); StarGlasses(d); d.Arm(false, d.Hd(74, 30), 1, Hand.Pinch, -30); Plumes(d, false); break;
            default: // he has seen how she does it
                d.Neck = P(92, 98); d.Lean = -16; d.HeadRot = -10; d.HeadOff = P(2, 0); d.Lips = Mouth.Shout; d.Brow = -3; Tails(d, -10); d.Tail(92, 172, 60, 190, 36, 188, 24, 168, 12, 172); d.Arm(true, P(150, 40), 1, Hand.Point, -72); d.Leg(false, P(108, G), -1); d.Torso(); Gown(d); Plumes(d, true); d.Leg(true, P(208, 108), -1, -64, 1.12); HatPlume(d); Head(); StarGlasses(d); d.Arm(false, P(33, 110), 1, Hand.Open, 196, false); Plumes(d, false); break;
        }
        Dress(d, s); if (n == 4) Sequins(d);
        if (i == 4) d.Grade((x, y, c, m) => c.Mul(.62, .5, .74)); else d.Grade((x, y, c, m) => c.To(s.Spot, Math.Clamp((90 - y) / 200.0, 0, 1) * .16).To(X("3A1060"), Math.Clamp((y - 150) / 90.0, 0, 1) * .16));
        Rgba rim = hit ? White : s.Spot; d.Rim(0, -1, rim.To(White, .4), 1); d.Rim(-1, 0, rim, 1); d.Rim(1, 0, hit ? Blush : rim.To(Purple, .4), hit ? 2 : 1); d.Ink(Nk);
        var o = new PixelCanvas(240, 240); if (!hit) Cone(o, 120, 124, 96, s.Spot, i == 4 ? .3 : .4);
        else for (int k = 0; k < 26; k++) { Pt q = P(118, 120) + Dir(k * 13.8 + Rnd(k, 3) * 9, 84 + Rnd(k, 4) * 40); if (q.X is < 9 or > 230 || q.Y is < 9 or > 230) continue; Rgba c = (k % 4) switch { 0 => GoldC, 1 => Aqua, 2 => Pink, _ => Blush }; o.Poly(IntroPop.Star5(q, 7.4, k * 31), Wine); o.Poly(IntroPop.Star5(q, 5.6, k * 31), c); }
        d.Behind(o); return d.C;
    }

    // ---------------------------------------------------------------- the stage
    static void Hung(Stage s, double x, double y, Rgba[] coat, Rgba[] trim, double t)
    {   // one outfit on a hanger
        s.Bend(Gild, t + .1, .5, x, y - 9, x + 3, y - 12, x + 3, y - 7, x, y - 4); s.Line(Gild, t, .8, x - 13, y + 3, x, y - 4, x + 13, y + 3); s.Poly(coat, (i, j) => t + Math.Sin((i - x) * .7) * .08 - (i - x) * .008, x - 5, y, x - 15, y + 5, x - 21, y + 36, x - 13, y + 39, x - 11, y + 22, x - 14, y + 66, x + 14, y + 66, x + 11, y + 22, x + 13, y + 39, x + 21, y + 36, x + 15, y + 5, x + 5, y); s.Line(trim, t + .3, 1.2, x - 4, y, x, y + 24, x, y + 64); s.Line(trim, t + .3, 1.2, x + 4, y, x, y + 24); s.Rect(x - 13, y + 38, 26, 5, trim, t + .16); s.Line(trim, t + .1, 1, x - 21, y + 35, x - 13, y + 38);
    }
    static Rgba[] Of(Ramp r) => [r.Line, r.Dark, r.Mid, r.Light, r.Hi];
    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 };
        // velvet, floor to ceiling, and her star on it
        s.Field(0, 0, 640, 212, Velvet, (x, y) => { double f = Math.Sin(x * .19 + Math.Sin(x * .037) * 2.2 + Math.Sin(y * .02) * .3); return .3 + f * .15 + (f > .86 ? .1 : 0) - y * .0004; }); for (int k = 0; k < 9; k++) s.Disc(k * 80, -14, 52, 50, Velvet, (u, v) => .4 + Math.Sin(v * 13 + Math.Abs(u) * 5) * .13 - Math.Abs(u) * .12); for (int k = 0; k < 160; k++) { double q = k * 4 % 80 - 40, x = k * 4, y = 35 * Math.Sqrt(Math.Max(0, 1 - q * q / 2704)) + 1; s.Line(Gild, .5 + k % 2 * .24, .8, x, y, x, y + 7); }
        s.Z = .9; Pt c = P(320, 122); s.Shape(Velvet, (_, _) => .12, IntroPop.Star5(c, 104, 0, .48)); void Bulbs(double r, double inner, int per) { var p = IntroPop.Star5(c, r, 0, inner); for (int k = 0; k < 10; k++) { Pt a = p[k], b = p[(k + 1) % 10]; s.Line(Tube, .5, 2.4, a.X, a.Y, b.X, b.Y); s.Line(Tube, .8, .8, a.X, a.Y, b.X, b.Y); for (int q = 0; q < per; q++) { Pt m = Mix(a, b, q / (double)per); s.Disc(m.X, m.Y, 3, 3, Gild, (u, v) => u * u + v * v < .5 ? 1 : .7); } } } Bulbs(104, .48, 5);
        // two rails with the whole wardrobe
        s.Z = .7; foreach (double x in new[] { 28.0, 452 }) { s.Rect(x, 104, 160, 3, Gild, .6); s.Rect(x, 106, 160, 1, Gild, .3); foreach (double q in new[] { x, x + 157 }) { s.Rect(q, 104, 3, 112, Gild, .5); s.Disc(q + 1.5, 218, 4, 4, Dark, (_, _) => .3); } s.Rect(x, 200, 160, 3, Gild, .4); }
        var bright = Stage.Pal("1E0A24", "6A3A72", "C48CC8", "F0D8F0", "FFFFFF"); (Rgba[], Rgba[])[] rack = [(Of(Doll.Haori), Of(Doll.Obi)), (Of(Suits[0].Coat), Of(Suits[0].Sash)), (Of(R("1E0E0C", "6E2A1E", "A6422C", "C8603E", "EC9C70")), Of(R("1A2012", "3E4A28", "5E6B3A", "8A9A4C", "C9D69A"))), (Of(Suits[1].Coat), Of(Suits[1].Pants)), (Of(Suits[2].Coat), Of(Suits[2].Sash)), (Of(R("08080C", "15141C", "25232F", "43404F", "7C7690")), Of(R("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0"))), (Of(R("08080C", "17171E", "2B2B34", "555564", "A9A9BC")), Of(R("24060E", "7E1226", "C4203C", "EC4A5C", "FF9A98"))), (Of(Suits[3].Coat), Of(Suits[3].Sash)), (Of(R("07060C", "161222", "282139", "463B64", "8E7AC4")), Of(R("1E0A24", "4E1C5C", "7E3290", "B058BE", "E6A2EC"))), (bright, Of(Sash))];
        for (int k = 0; k < 10; k++) Hung(s, (k < 5 ? 50 : 474) + k % 5 * 29, 118, rack[k].Item1, rack[k].Item2, .5);
        // boards, polished, with five stars to stand on
        s.Z = .4; s.Field(0, 212, 640, 60, Floor, (x, y) => { double q = y - 204, wx = (x - 320) / q * 6 + 60; return y < 214 ? .8 : .36 + (Rnd((int)Math.Floor(wx), 5) - .5) * .12 + (Fbm(wx * 2, y * .2, 4) - .5) * .12 - (wx - Math.Floor(wx) < .06 ? .14 : 0); }); foreach (double x in new[] { 60.0, 190, 320, 450, 580 }) s.Shape(Gild, (_, _) => .66, [.. IntroPop.Star5(P(0, 0), 20).Select(p => P(x + p.X, 236 + p.Y * .34))]);
        s.Shift((x, y, z) => -.2 * Math.Pow(Math.Abs(x - 320) / 320.0, 1.6)); var o = s.Resolve();
        o.Glow(320, 122, 190, 140, Hot, .32); foreach (var (x, k, a) in new[] { (60.0, Lamp0, .3), (190, X("FF9A50"), .3), (450, X("60D8FF"), .3), (580, X("B870FF"), .34), (320, Pink, .3) }) { o.Beam(P(x, -30), P(x - 54, 246), P(x + 54, 246), k, a, .25); o.Glow(x, 238, 58, 13, k, .7); } return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(); s.Z = .3; foreach (double x in new[] { 60.0, 190, 320, 450, 580 }) { s.Rect(x - 2, -2, 4, 6, Dark, .3); s.Poly(Dark, .24, x - 7, 2, x + 7, 2, x + 11, 15, x - 11, 15); s.Rect(x - 11, 14, 22, 3, Gild, .9); }
        // photographers, hats on, elbows out
        void Man(double x, double y, double k, int m) { s.Disc(x, y, 13 * k, 14 * k, Dark, (_, _) => .16); s.Poly(Dark, .14, x - 34 * k, 274, x - 27 * k, y + 20 * k, x - 8 * k, y + 11 * k, x + 8 * k, y + 11 * k, x + 27 * k, y + 20 * k, x + 34 * k, 274); s.Poly(Dark, .2, x - 20 * k, y - 5 * k, x - 11 * k, y - 8 * k, x - 9 * k, y - 18 * k, x + 9 * k, y - 18 * k, x + 11 * k, y - 8 * k, x + 20 * k, y - 5 * k); s.Rect(x - 9 * k, y - 10 * k, 18 * k, 3 * k, Tube, .24); double cx = x + m * 15 * k; s.Line(Dark, .14, 5 * k, x + m * 24 * k, y + 24 * k, cx + m * 8, y + 6 * k); s.Box(cx - 9 * k, y - 4 * k, 18 * k, 12 * k, Dark, .3, .2); s.Disc(cx, y - 11 * k, 7 * k, 7 * k, Glass, (u, v) => .7 - u * .2 - v * .3); s.Rect(cx - 1, y - 6 * k, 3, 3, Dark, .4); }
        Man(38, 236, 1.1, 1); Man(100, 254, .85, 1); Man(606, 232, 1.15, -1); Man(542, 254, .85, -1); s.Edge(0, -1, .4, 0, 1); s.Edge(1, 0, .16, 0, 1); s.Edge(-1, 0, .16, 0, 1); return s.Resolve();
    }

    public override PixelCanvas Burst(int i)
    {
        // a star of light out of the pose, then hats, satin and glitter by the bucket
        var o = new PixelCanvas(640, 272); Pt c = P(318, 150); double grow = new[] { 330.0, 560, 760, 0, 0, 0 }[i], hole = new[] { 0.0, 150, 520, 0, 0, 0 }[i];
        double Edge(double a) { double q = ((a + 90) % 72 + 72) % 72; q = Math.Min(q, 72 - q) / 36; return .5 / (.5 + q * .5) * (1 - .12 * Math.Sin(q * Math.PI)); } // 1 at a tip, a half in a notch
        if (grow > 0) for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            Pt q = P(x + .5, y + .5) - c; double e = Edge(Math.Atan2(q.Y, q.X) * 57.2958 + i * 6), r = q.Length / e; if (r > grow || r < hole) continue; double t = (r - hole) / (grow - hole) + (PixelCanvas.Bayer(x, y) - .5) * .05; if (hole > 0) t = Math.Abs(t - .45) * 1.8;
            o.Px[y * 640 + x] = t < .4 ? White : t < .56 ? Blush : t < .72 ? Pink : t < .88 ? Hot : Purple;
        }
        int n = new[] { 90, 240, 330, 260, 140, 46 }[i];
        for (int k = 0; k < n; k++)
        {
            double a = Rnd(k, 41) * 360, z = Rnd(k, 42), far = (50 + Math.Sqrt(Rnd(k, 43)) * 390) * new[] { .4, .74, 1, 1.08, 1.13, 1.16 }[i]; Pt p = c + P(Math.Cos(a / 57.3) * far * 1.05, Math.Sin(a / 57.3) * far * .56 + Math.Pow(Math.Max(0, i - 1), 1.4) * (10 + z * 16)); Rgba q = (k % 6) switch { 0 => GoldC, 1 => Aqua, 2 => Pink, 3 => Hot, 4 => Blush, _ => Blue }; double w = 3 + z * z * 12, turn = Rnd(k, 44) * 360 + i * 34;
            if (k % 3 == 0) { o.Poly(IntroPop.Star5(p, w + 2, turn), Wine); o.Poly(IntroPop.Star5(p, w, turn), q); if (w > 6) o.Poly(IntroPop.Star5(p, w * .5, turn), White); }
            else if (k % 7 == 1) { Pt u = Dir(turn), m = Norm(u); double l = 9 + z * 16; for (int j = 0; j < 40; j++) { double t = j / 39.0, f = Math.Cos(t * 7 + k + i * .7); Pt b = p + u * (l * 2 * (t - .5)) + m * Math.Sin(t * 6 + i) * 4; o.Limb(b + m * (2.6 * f), b - m * (2.6 * f), 1, 1, f > 0 ? q : q.To(Nk, .4)); } }
            else if (k % 11 == 2) o.Star(p, 3 + (int)(z * 6), White, q);
            else { Pt u = Dir(turn), m = Norm(u) * (Math.Cos(turn / 20 + i) * .8 + .2); double l = 2 + z * 3.4; o.Poly([p - u * l - m * l, p + u * l - m * l, p + u * l + m * l, p - u * l + m * l], q); }
        }
        // the hats he did not need any more
        if (i < 5) for (int k = 0; k < 5; k++) { double a = -160 + k * 35, far = 90 + i * 50; Pt p = c + P(Math.Cos(a / 57.3) * far * 1.25, Math.Sin(a / 57.3) * far * .6 - 10 + Math.Pow(Math.Max(0, i - 1), 1.7) * 20); double turn = (k - 2) * 24 + i * (k % 2 == 0 ? 26 : -26); Ramp h = k == 2 ? Doll.Straw : Suits[k > 2 ? k - 1 : k].Hat; Rgba b = k == 2 ? Doll.Accent : Suits[k > 2 ? k - 1 : k].Band; Pt H(double x, double y) => p + P(x, y).Rotate(turn); Pt[] f = [H(-22, 5), H(-3, -13), H(3, -13), H(22, 5), H(0, 9)]; for (int j = 0; j < 5; j++) o.Limb(f[j], f[(j + 1) % 5], 1.6, 1.6, Nk); o.Poly(f, h.Mid); o.Poly([H(-3, -13), H(0, 9), H(-22, 5)], h.Light); o.Poly([H(-11, -5), H(11, -5), H(14, -2), H(0, 0), H(-14, -2)], b); o.Line(H(-22, 5), H(0, 9), h.Dark); o.Line(H(0, 9), H(22, 5), h.Dark); }
        return o;
    }
}

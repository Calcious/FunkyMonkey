using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Dear Diary. Rain, one candle, one line. He means every word of it. Then he closes the book, and it does not stay closed.</summary>
public sealed class Owl : Scene
{
    static readonly Rgba Ink = Rgba.Hex("0B0B12"), Night = Rgba.Hex("1A1626"), Raven = Rgba.Hex("2B2240"), Dusk = Rgba.Hex("423359"), Plum = Rgba.Hex("6B4C7F"), Violet = Rgba.Hex("A78BFF"), MoonC = Rgba.Hex("D8D4E6"), Paper = Rgba.Hex("F2E6CC"), Flame = Rgba.Hex("FFC860"), Amber = Rgba.Hex("F08A30"), Hot = Rgba.Hex("FFF4D0"), Tear = Rgba.Hex("BFE8FF");
    static readonly Rgba[] Wall = Stage.Pal("08070D", "0F0D17", "181424", "231C34", "332848", "4A3A5E", "7A5C6C", "C08C60"), Wood = Stage.Pal("08060A", "120D12", "20161C", "342228", "523638", "7E5442", "B88050", "F0C070"), Sky = Stage.Pal("0A0B16", "121526", "1A2038", "28304E", "3C4870", "5E6E98", "98A8C8", "D8E0F0"), Page = Stage.Pal("2A2234", "4A3E50", "7A6A70", "AC9888", "D8C4A4", "F2E6CC"), Cat = Stage.Pal("06060A", "0B0B12", "14121E", "241E32", "3A3050", "A78BFF");
    static readonly Ramp Desk = Ramp.Of("120A0C", "3A2226", "5E3A34", "8A5A40", "C89058"), Leather = Ramp.Of("0B0B12", "2A1838", "4A2E5E", "6B4C7F", "A078B8"), Leaf = Ramp.Of("5A4638", "B89C7C", "E0CCA8", "F6EAD0", "FFFFFF"), Scarf = Ramp.Of("1E1028", "4A2E5E", "6B4C7F", "8E68A6", "BC98D0"), Wax = Ramp.Of("6A4A30", "C8A880", "EEDCB8", "FFF4DC", "FFFFFF"), Quill = Ramp.Of("0B0B12", "1A1626", "2B2240", "423359", "A78BFF"), Brass = Ramp.Of("2A1608", "7A5020", "B8842E", "E8BC58", "FFF0B0");

    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 };
        s.Field(0, 0, 640, 218, Wall, (x, y) => .32 + ((int)(x / 9) % 2 == 0 ? .03 : 0) + (Fbm(x * .02, y * .03, 4) - .5) * .12 + (((int)x % 36 is > 14 and < 22) && ((int)(y + (int)(x / 36) % 2 * 18) % 36 is > 12 and < 20) ? .07 - Math.Abs((int)x % 36 - 18) * .012 : 0)); s.Rect(0, 196, 640, 3, Wall, .56); s.Rect(0, 199, 640, 19, Wall, .24);
        // the window: rooftops, one lamp far away, and all the rain there is
        s.Z = .95; const int X0 = 118, X1 = 402; s.Rect(X0 - 10, -2, X1 - X0 + 20, 182, Wood, .4); s.Field(X0, 0, X1 - X0, 170, Sky, (x, y) => .2 + y * .0016 + (Fbm(x * .012, y * .03, 7) - .5) * .34);
        for (int i = 0; i < 17; i++) { double x = X0 + i * 17, h = 30 + Rnd(i, 4) * 34, y = 170 - h; double w = Math.Min(18, X1 - x); s.Rect(x, y, w, h, Sky, .1 + Rnd(i, 5) * .05); if (i % 3 == 0) s.Poly(Sky, .1, x - 2, y, x + 9, y - 12, Math.Min(X1, x + 20), y); if (i % 4 == 1) s.Rect(x + 4, y - 10, 5, 11, Sky, .1); if (Rnd(i, 6) > .5) s.Rect(x + 5, y + 10, 3, 5, Wood, .84); }
        s.Disc(160, 40, 19, 19, Sky, (u, v) => .86 - (u + v) * .06); s.Field(X0, 26, 80, 30, Sky, (x, y) => Fbm(x * .04, y * .16, 9) > .52 ? .34 : double.NaN);
        for (int k = 0; k < 190; k++) { double x = X0 + Rnd(k, 1) * (X1 - X0 - 6), y = Rnd(k, 2) * 164, l = 5 + Rnd(k, 3) * 15; for (int q = 0; q < l; q++) if (y + q < 170) s.Put((int)(x + (l - q) * .3), (int)(y + q), Sky, .4 + q / l * .28); }
        // drops that found each other and run down the glass
        for (int k = 0; k < 30; k++) { double x = X0 + 4 + Rnd(k, 11) * (X1 - X0 - 8), y = Rnd(k, 12) * 120, l = 12 + Rnd(k, 13) * 46; for (int q = 0; q < l && y + q < 168; q++) { x += (Rnd(k, q, 14) - .5) * .9; if (x > X0 && x < X1) s.Put((int)x, (int)(y + q), Sky, .46 + q / l * .16); } if (y + l < 166) s.Rect(x - 1, y + l, 2, 3, Sky, .92); }
        s.Z = .9; foreach (double x in new[] { X0, 188.0, 260, 332, X1 - 5 }) { s.Rect(x, 0, 5, 172, Wood, .34); s.Rect(x, 0, 1, 172, Wood, .56); } foreach (double y in new[] { 0.0, 82 }) { s.Rect(X0, y, X1 - X0, 5, Wood, .34); s.Rect(X0, y, X1 - X0, 1, Wood, .52); } s.Box(X0 - 16, 170, X1 - X0 + 32, 10, Wood, .5, .16);
        // the cat on the sill has heard it all before
        s.Z = .85; const double C = -176; s.Disc(372 + C, 158, 24, 13, Cat, (u, v) => .3); s.Disc(352 + C, 156, 11, 10, Cat, (u, v) => .3); s.Poly(Cat, .3, 342 + C, 150, 343 + C, 139, 350 + C, 147); s.Poly(Cat, .3, 354 + C, 146, 361 + C, 138, 362 + C, 150); s.Bend(Cat, .3, 3, 394 + C, 162, 402 + C, 168, 392 + C, 178, 396 + C, 190, 388 + C, 194); s.Line(Cat, .99, .5, 346 + C, 157, 350 + C, 158); s.Line(Cat, .99, .5, 355 + C, 158, 359 + C, 157); s.Rect(344 + C, 164, 16, 2, Cat, .95); s.Edge(0, -1, .34, .84, .86);
        // curtains
        s.Z = .8; foreach (var (x, w, m) in new[] { (64.0, 58.0, 1.0), (400, 58, -1) }) s.Field(x, 0, w, 216, Wall, (i, j) => { double q = m > 0 ? (i - x) / w : 1 - (i - x) / w, pin = 1 - .46 * Math.Exp(-Math.Pow((j - 132) / 46, 2)); return q > pin ? double.NaN : .44 + Math.Sin(q / pin * 21) * .13 + (q > pin - .05 ? .1 : 0); }); foreach (double x in new[] { 64.0, 426 }) s.Rect(x, 129, 32, 5, Wood, .84); s.Rect(50, 0, 422, 4, Wood, .7);
        // pages, pinned up. nobody can read them, he least of all
        s.Z = .82; int no = 0; foreach (var (x, y, d) in new[] { (12.0, 40.0, -6.0), (38, 78, 5), (6, 112, 3), (34, 140, -8), (484, 28, 5), (524, 52, -7), (566, 24, 3), (602, 60, 8), (492, 92, -4), (546, 104, 6), (590, 118, -5) })
        { int id = no++; Pt c = P(x + 13, y + 16); Pt R(double a, double b) => c + P(a, b).Rotate(d); s.Shape(Page, (_, _) => .5, [R(-13, -16), R(13, -16), R(13, 16), R(-13, 16)]); for (int q = 0; q < 6; q++) if (id % 4 != 2 || q > 3) for (int e = -9; e < 9 - (int)(Rnd(id, q) * 8); e++) if (Rnd(e, q, id) > .24) { Pt m = R(e, -10 + q * 4 + Math.Sin(e * 1.7 + q) * .9); s.Put((int)m.X, (int)m.Y, Page, .12); } if (id % 4 == 2) { s.Line(Page, .1, 1, R(0, 0).X, R(0, 0).Y, R(-6, -7).X, R(-6, -7).Y, R(-3, -10).X, R(-3, -10).Y, R(0, -7).X, R(0, -7).Y, R(3, -10).X, R(3, -10).Y, R(6, -7).X, R(6, -7).Y, R(0, 0).X, R(0, 0).Y); s.Line(Page, .5, .5, R(0, -8).X, R(0, -8).Y, R(-2, -5).X, R(-2, -5).Y, R(1, -4).X, R(1, -4).Y, R(-1, 0).X, R(-1, 0).Y); } s.Rect(R(0, -14).X, R(0, -14).Y, 2, 2, Wood, .9); }
        // floor, and every version of this line that was not good enough
        s.Z = .5; s.Field(0, 218, 640, 54, Wood, (x, y) => { double d = y - 206, wx = (x - 320) / d * 5; return .36 + (Rnd((int)Math.Floor(wx), 9) - .5) * .1 + (Fbm(wx * 3, y * .3, 4) - .5) * .14 - (Math.Abs(wx - Math.Round(wx)) < .1 ? .14 : 0); });
        s.Z = .4; void Ball(double x, double y, double r, int k) { s.Disc(x + 1, y + r * .8, r * 1.2, r * .3, Wood, (_, _) => .08); s.Disc(x, y, r, r * .9, Page, (u, v) => .52 - v * .22 - u * .1 + (Fbm(u * 2.4 + k, v * 2.4, 5) > .54 ? .16 : -.1)); }
        for (int k = 0; k < 40; k++) { double x = Rnd(k, 51) * 640, y = 222 + Rnd(k, 52) * 42; Ball(x, y, 4 + (y - 222) * .09 + Rnd(k, 53) * 2, k); } for (int k = 0; k < 16; k++) { double row = k < 7 ? 0 : k < 12 ? 1 : k < 15 ? 2 : 3; double x = 500 + (k - new[] { 0, 7, 12, 15 }[(int)row]) * 15 + row * 8; Ball(x, 236 - row * 11, 8, k + 60); }
        s.Light(408, 176, 280, 210, .26, .3, 1, 1.3); s.Shift((x, y, z) => -.16 * Math.Pow(Math.Abs(x - 330) / 330.0, 1.4)); var o = s.Resolve();
        o.Glow(160, 40, 70, 60, MoonC, .24); o.Glow(408, 172, 190, 130, Amber, .3); o.Glow(408, 240, 170, 36, Flame, .22); return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(); var K = Stage.Pal("06050A", "0B0B12", "141020", "221A30", "3E2E50", "7A5C80", "F0B060"); s.Z = .1;
        // a tower of finished diaries on the left, a cold cup of tea on top
        double y = 262; for (int i = 0; i < 6; i++) { double w = 74 - Rnd(i, 3) * 14, x = 18 + Rnd(i, 4) * 12, h = 15; s.Box(x, y - h, w, h, K, .24, .1); s.Rect(x + w - 6, y - h + 3, 6, h - 6, K, .62); s.Rect(x + 8, y - h, 2, h, K, .44); y -= h; }
        s.Box(38, y - 17, 24, 17, K, .3, .2); s.Bend(K, .3, 1.6, 62, y - 13, 70, y - 11, 62, y - 4); s.Rect(-4, 260, 180, 14, K, .14);
        // paper on the right that never made it to the bin
        foreach (var (x, yy, r) in new[] { (612.0, 262.0, 26.0), (576, 268, 18), (636, 236, 16), (548, 274, 12) }) s.Disc(x, yy, r, r * .85, K, (u, v) => .2 + (Fbm(u * 2 + x, v * 2, 6) > .54 ? .12 : 0));
        s.Edge(0, -1, .46, 0, 1); s.Edge(1, 0, .3, 0, .2); s.Edge(-1, 0, .3, 0, .2); return s.Resolve();
    }

    // ---------------------------------------------------------------- the desk and what is on it
    const double Top = 178; static readonly Pt Candle = P(212, 176);
    static void Table(Doll d)
    {
        foreach (double x in new[] { 70.0, 218 }) d.Add(Mat.Prop, Doll.Ink0, t => t.Ribbon([P(x, 200), P(x + (x < 100 ? 3 : -3), 218), P(x, 246)], 5, 3.4, 4.4).Vol(Desk.Down, 4));
        d.Add(Mat.Prop, Doll.Ink0, t => { t.Shape(Pts(60, 196, 230, 196, 228, 212, 62, 212)).Vol(Desk.Down, 5); t.Stroke(Desk.Dark, Pts(118, 200, 172, 200, 172, 209, 118, 209, 118, 200)); t.Spot(P(145, 205), 3, 2.4, Brass.Light); });
        d.Add(Mat.Prop, Doll.Ink0, t => { t.Shape(Pts(66, Top, 222, Top, 236, 198, 54, 198)).Vol(Desk, 5, 9); foreach (var (x, y, l) in new[] { (74, 184, 40), (150, 187, 44), (96, 192, 60), (190, 182, 24) }) t.Stroke(Desk.Dark, P(x, y), P(x + l, y)); t.Stroke(Desk.Hi, P(56, 197), P(234, 197)); });
    }
    static void Light(Doll d, int i, bool lit)
    {
        Pt c = Candle; d.Add(Mat.Gold, Doll.Ink0, t => t.Disc(c + P(0, 11), 13, 4.4).Vol(Brass, 3)); d.Add(Mat.Prop, Doll.Ink0, t => { t.Shape([c + P(-5, -16), c + P(5, -17), c + P(5.6, 9), c + P(-5.6, 9)]).Ribbon([c + P(-5, -12), c + P(-6.4, -4), c + P(-6, 4)], 2, 2.2, 3).Vol(Wax, 4); }); d.Add(Mat.Prop, Rgba.Clear, t => t.C.Line(c + P(0, -17), c + P(0, -21), Ink));
        if (!lit) { d.Add(Mat.Glow, Rgba.Clear, t => { var q = Curve([c + P(0, -23), c + P(-5, -32), c + P(3, -42), c + P(-8, -54), c + P(-18, -60)], 9); for (int k = 0; k + 1 < q.Count; k++) if (k % 5 != 4) t.C.Limb(q[k], q[k + 1], 1.1, 1.1, Rgba.Hex("8A92A6")); }); return; }
        double sway = new[] { 0.0, 1.6, -1, .6, 0, 0 }[i], h = i == 4 ? 12 : 17; void F(Rgba k, double w, double l) { Pt b = c + P(0, -19); d.Add(Mat.Glow, Rgba.Clear, t => t.C.Poly(PixelCanvas.Smooth([b + P(-w, -l * .3), b + P(0, 1), b + P(w, -l * .3), b + P(sway + w * .3, -l * .7), b + P(sway * 1.6, -l), b + P(sway - w * .4, -l * .66)]), k)); }
        F(Amber, 5, h); F(Flame, 3.8, h * .8); F(Hot, 2.2, h * .5);
    }
    static void OpenBook(Doll d, bool written)
    {
        d.Add(Mat.Prop, Doll.Ink0, t => t.Shape(Pts(112, 182, 184, 182, 190, 196, 104, 196)).Vol(Leather, 3)); foreach (int s in new[] { -1, 1 }) d.Add(Mat.Prop, Leaf.Line, t => { t.Shape([P(147, 180), P(147 + s * 16, 177), P(147 + s * 33, 180), P(147 + s * 39, 193), P(147 + s * 18, 190), P(147, 194)]).Vol(Leaf, 3); for (int k = 0; k < (s < 0 ? 3 : written ? 1 : 0); k++) for (int e = 0; e < 22; e++) if (Rnd(e, k, 3) > .2) t.Dot(P(147 + s * 7 + s * e + (s < 0 ? -k : 0), 181 + k * 3.4 + Math.Sin(e * 1.9) * .8), Plum); });
    }
    static void ShutBook(Doll d, double gap)
    {
        d.Add(Mat.Prop, Doll.Ink0, t => t.Shape(Pts(116, 190, 184, 190, 184, 197, 116, 197)).Vol(Leather, 3)); d.Add(Mat.Prop, Leaf.Line, t => { t.Shape(Pts(119, 185 - gap, 186, 185 - gap, 186, 193, 119, 193)).Vol(Leaf, 3); for (int k = 0; k < 3; k++) t.Stroke(Leaf.Dark, P(121, 187.5 + k * 2), P(184, 187.5 + k * 2)); });
        d.Add(Mat.Prop, Doll.Ink0, t => { t.Shape(Pts(114, 187 - gap, 122, 178 - gap * 1.4, 188, 178 - gap * 1.4, 185, 187 - gap)).Vol(Leather, 3); t.Paint(Pts(150, 186 - gap, 146, 182.6 - gap, 148, 180.6 - gap, 151, 182 - gap, 154, 180.6 - gap, 157, 182.6 - gap), Violet); });
    }
    /// <summary>The feather he writes with. It is far too long, and he would not have a shorter one.</summary>
    static void Pen(Doll d, Pt nib, double deg, double len = 96, double bend = -26) { d.Grow(Quill, nib + Dir(deg, 14), deg, len - 14, 9.5, bend, 3, 1, Violet); d.Add(Mat.Prop, Ink, t => { t.C.Limb(nib + Dir(deg, 16), nib + Dir(deg, 4), 1.4, 1.2, MoonC); t.C.Limb(nib + Dir(deg, 4), nib, 1, .5, Ink); }); }
    static void Drop(Doll d, Pt p, double r) { var o = d.C; o.Ellipse(p + P(0, r * .3), r + 1.2, r * 1.1 + 1.2, Rgba.Hex("1A2A48")); o.Poly([p + P(-r * .8 - 1.4, 0), p + P(0, -r * 2 - 2), p + P(r * .8 + 1.4, 0)], Rgba.Hex("1A2A48")); { o.Ellipse(p + P(0, r * .3), r, r * 1.1, Rgba.Hex("6EB4E8")); o.Poly([p + P(-r * .8, 0), p + P(0, -r * 2), p + P(r * .8, 0)], Rgba.Hex("6EB4E8")); o.Ellipse(p + P(-r * .1, r * .3), r * .7, r * .8, Tear); o.Rect((int)(p.X - r * .5), (int)(p.Y - r * .2), 2, 2, Doll.White); } }
    static void Trail(Doll d, params Pt[] v) { var c = Curve(v); for (int k = 0; k + 1 < c.Count; k++) d.C.Limb(c[k], c[k + 1], 1.7, 1.7, Rgba.Hex("4A8AC8")); for (int k = 0; k + 1 < c.Count; k++) d.C.Limb(c[k], c[k + 1], .8, .8, Tear); }
    static void Neckwear(Doll d, double blow)
    {
        d.Add(Mat.Cloth, Scarf.Line, t => { Pt a = d.B(-14, 4); Pt[] p = [a, a + P(-12 + blow * -.6, 20 - blow * .5), a + P(-10 - blow * 1.8, 42 - blow * 1.6), a + P(-15 - blow * 3, 58 - blow * 2.6)]; t.Ribbon(p, 5.4, 6, 6, 6.6); Pt u = Unit(p[3] - p[2]), n = Norm(u); foreach (double q in new[] { -5.0, -1.6, 1.8, 5 }) t.Shape([p[3] + n * (q - 2.2) - u * 4, p[3] + n * q + u * (11 + Rnd((int)(q * 10), 2) * 9), p[3] + n * (q + 2.2) - u * 4]); t.Vol(Scarf.Down, 5); t.Bend(Scarf.Dark, p); }); d.Add(Mat.Cloth, Scarf.Line, t => { t.Ribbon([d.B(-19, -2), d.B(-6, 11), d.B(8, 12), d.B(20, 0)], 8, 9.4, 9, 7).Vol(Scarf, 7); t.Bend(Scarf.Dark, d.B(-17, 2), d.B(-4, 14), d.B(9, 14), d.B(19, 5)).Bend(Scarf.Dark, d.B(-13, -3), d.B(-4, 6), d.B(3, 8)); });
    }
    /// <summary>One strand over the left lens. It took him an hour.</summary>
    static void Strand(Doll d) { foreach (var v in new[] { new[] { 44.0, 33, 43, 42, 40, 52, 42, 63 }, new[] { 58.0, 33, 55, 41, 49, 50, 48, 62 }, new[] { 51.0, 32, 49, 42, 44, 52, 45, 67 } }) d.Add(Mat.Fur, Doll.Fur.Line, t => { var p = Pts(v).Select(q => d.Hd(q.X, q.Y)).ToArray(); t.Ribbon(p, 3, 2.8, 2, .5).Vol(Doll.Fur, 2); t.Bend(Doll.Fur.Light, [.. p.Take(3)]); }); }

    public override PixelCanvas Frame(int i)
    {
        bool hit = i == 5; var d = new Doll { Light = hit ? Unit(P(.3, .9)) : Unit(P(.8, -.45)), K = 1, Wind = hit ? -14 : -1, Lift = hit ? 14 : 0 };
        double[] nx = [ 100, 112, 106, 106, 105, 98 ], ny = [ 106, 112, 108, 109, 110, 104 ], lean = [ -3, 13, 5, 6, 8, -5 ], head = [ -16, 19, 4, 14, 24, -20 ];
        d.Neck = P(nx[i], ny[i]); d.Lean = lean[i]; d.HeadRot = head[i]; d.HeadOff = P(i is 1 or 4 ? 5 : 0, i is 1 or 4 ? 3 : 0); d.Brow = new double[] { -4, -1, -5, -4, -4, -6 }[i]; d.Lips = i == 2 ? Mouth.Small : Mouth.Flat;
        d.Tail(d.Hip.X - 6, 186, 58, 200, 40, 216, 22, 206, hit ? 10 : 18, hit ? 170 : 186);
        d.Leg(true, P(158, 232), -1, 0); d.Leg(false, P(122, 234), -1, 6); d.Torso(74);
        Pt chest = d.B(4, 26); Neckwear(d, hit ? 12 : 0); d.Head(); Strand(d); Table(d); Light(d, i, !hit);
        Pt eye = d.Hd(68, 55), cheek = d.Hd(68, 63), chin = d.Hd(65, 74); Action cry = null;
        switch (i)
        {
            case 0: // he looks out at the rain. it understands
                OpenBook(d, false); d.Arm(true, P(178, 186), -1, Hand.Drape, 8); Pen(d, d.Hd(72, 74), -52, 92); d.Arm(false, d.Hd(66, 80), 1, Hand.Pinch, -46); break;
            case 1: // one line
                OpenBook(d, true); d.Arm(true, P(182, 184), -1, Hand.Drape, 20); Pen(d, P(166, 184), -70, 104); d.Arm(false, P(150, 176), 1, Hand.Pinch, 12); break;
            case 2: // it is a good line
                OpenBook(d, true); d.Arm(true, P(182, 184), -1, Hand.Drape, 20); Pen(d, P(172, 176), -58, 100); d.Arm(false, P(156, 172), 1, Hand.Pinch, 4); cry = () => { Trail(d, eye, cheek); Drop(d, cheek + P(1, 4), 4.6); }; break;
            case 3: // gently
                ShutBook(d, 6); d.Arm(true, P(178, 172), -1, Hand.Drape, 24); d.Arm(false, P(134, 172), 1, Hand.Drape, 12); cry = () => { Trail(d, eye, cheek, chin); Drop(d, chin + P(1, 6), 5); }; break;
            case 4: // a hand on the book, a hand on his heart
                ShutBook(d, 0); d.Arm(true, P(166, 178), -1, Hand.Drape, 14); d.Arm(false, chest, 1, Hand.Open, -24); cry = () => { Trail(d, eye, cheek, chin); Drop(d, P(chin.X + 9, 160), 5.4); }; foreach (var (x, a, l) in new[] { (124.0, 200.0, 20.0), (189, -14, 24), (187, 16, 15) }) d.Grow(Quill, P(x, 189), a, l, 4, 16, 2, 1); break;
            default: // the book has more to say. he does not even look
                d.Arm(true, P(196, 182), -1, Hand.Fist, 20); OpenBook(d, false); d.Arm(false, chest, 1, Hand.Fist, -30); cry = () => { Trail(d, eye, cheek, chin); Drop(d, chin + P(0, 5), 4.4); }; break;
        }
        d.Grade((x, y, c, m) => { if (hit) return c.Mul(.82, .74, 1.0).Plus(Violet, .1); double l = 1.08 - Math.Clamp(Math.Sqrt(Math.Pow((x - Candle.X) / 230.0, 2) + Math.Pow((y - 158) / 190.0, 2)), 0, 1) * .66; if (i == 4) l *= .82; return c.Mul(l * 1.04, l * .92, l * .88).Plus(Raven, .16); });
        if (hit) { d.Rim(1, 0, Violet, 3); d.Rim(-1, 0, Violet, 2); d.Rim(0, -1, MoonC, 1); d.Rim(0, 1, Violet, 1); } else { d.Rim(1, 0, Flame, i == 4 ? 1 : 2); d.Rim(0, -1, i == 4 ? Plum : Amber, 1); d.Rim(-1, 0, Rgba.Hex("5E6E98"), 1); } d.Ink(Doll.Ink0); cry?.Invoke();
        if (hit)
        {
            var o = new PixelCanvas(240, 240); for (int k = 0; k < 46; k++) { double a = -90 + (Rnd(k, 1) - .5) * 100, r = 6 + Math.Pow(Rnd(k, 2), .8) * 190; Pt p = P(148, 182) + Dir(a, r); if (p.Y < 4 || p.X < 4 || p.X > 232) continue; Plume.Draw(o, p, a + (Rnd(k, 3) - .5) * 60, 14 + r * .1 + Rnd(k, 4) * 10, 4 + r * .016, 26, k, Ink, Night, Raven, k % 3 == 0 ? Violet : Plum); } d.Behind(o);
            foreach (var (x, y, a, l) in new[] { (150.0, 182.0, -72.0, 34.0), (156, 184, -40, 36), (142, 184, -116, 28), (172, 160, -60, 30), (186, 138, -30, 26), (128, 206, 150, 22), (204, 172, -10, 24) }) Plume.Draw(d.C, P(x, y), a, l, 7, 22, (int)l, Ink, Raven, Dusk, Violet);
        }
        return d.C;
    }

    public override PixelCanvas Burst(int i)
    {
        // one page of light, then nothing but feathers, a thousand of them, and they take their time to fall
        var o = new PixelCanvas(640, 272); Pt c = P(348, 196); double[] page = [ 1, .74, .3, 0, 0, 0 ];
        if (page[i] > 0) for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            double dx = x - c.X, dy = (y - c.Y) * 1.2, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) * 57.2958, beam = Math.Pow(Math.Abs(Math.Sin(a * .11 + i)), 3) * 120 + Around(a, 5, i, 21) * 160, q = r / (page[i] * 520 + beam * page[i]); if (q > 1) continue;
            double t = q + (PixelCanvas.Bayer(x, y) - .5) * .12; o.Px[y * 640 + x] = t < .26 ? Hot : t < .4 ? Paper : t < .58 ? MoonC : t < .8 ? Violet : Rgba.Hex("6A46D8");
        }
        int n = new[] { 260, 620, 1000, 620, 260, 70 }[i];
        for (int k = 0; k < n; k++)
        {
            // each has its own way: out of the book first, down in the end
            double depth = Rnd(k, 31), a = -90 + (Rnd(k, 32) - .5) * 300, far = (60 + Rnd(k, 33) * 430) * new[] { .34, .72, 1, 1.12, 1.2, 1.26 }[i]; Pt p = c + P(Math.Cos(a / 57.3) * far * 1.1, Math.Sin(a / 57.3) * far * .62 + Math.Max(0, i - 2) * (26 + depth * 34) - 20);
            if (i >= 2) p = P(((p.X + Math.Sin(i * 1.3 + k) * 12) % 660 + 660) % 660 - 10, i == 2 ? ((p.Y % 290) + 290) % 290 - 8 : p.Y); double l = (12 + depth * depth * 44) * (i == 0 ? .8 : 1), turn = i < 2 ? a + (Rnd(k, 34) - .5) * 70 : Rnd(k, 35) * 360 + i * 24;
            bool lit = k % 23 == 0; Plume.Draw(o, p, turn, l, l * .19, 28, k, lit ? Rgba.Hex("6A46D8") : Ink, lit ? Violet : Ink, lit ? MoonC : Night, lit ? Rgba.Hex("FFFFFF") : k % 4 == 0 ? Violet : Dusk, l > 24 ? 1.2 : .8);
        }
        return o;
    }
}

using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Midnight Convertible. He drives by, sword out of the window, and does not even look. The line of light arrives later.</summary>
public sealed class Hawk : Scene
{
    static readonly Rgba Cyan = Rgba.Hex("35E6FF"), Pink = Rgba.Hex("FF3CA8"), Ice = Rgba.Hex("E2FBFF"), Violet = Rgba.Hex("5A2CC8");
    static readonly Rgba[] Sky = Stage.Pal("0A0822", "140E36", "24144E", "431A6A", "74207E", "B02A8A", "EE4A8A", "FF8A7A", "FFC88A"), Sun = Stage.Pal("8E1E7A", "D42A8A", "FF4A86", "FF7A5E", "FFAA4E", "FFD65E", "FFF3A8"), Ridge = Stage.Pal("070616", "0E0A28", "1A103E", "2C1658", "4A2078", "7A2C98", "C04AB8"),
        Floor = Stage.Pal("06051A", "0C0826", "160E3A", "28145A", "4A1E7E", "8A2C9A", "E84AA8", "FF9ACA"), Road = Stage.Pal("06051A", "0B0920", "12102E", "1C1842", "302860", "5C3E90", "A85AB8", "FFB0C8");

    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 }; const double hz = 158, sx = 372, sy = 122;
        s.Field(0, 0, 640, 272, Sky, (x, y) => .02 + .82 * Math.Pow(Math.Min(1, y / hz), 1.7) + .16 * Math.Max(0, 1 - Math.Sqrt(Math.Pow((x - sx) / 300, 2) + Math.Pow((y - sy) / 170, 2))) + (Fbm(x * .008, y * .05, 3) > .58 && y > 40 ? .07 : 0));
        s.Z = .95; s.Disc(sx, sy, 96, 96, Sun, (u, v) => { double y = sy + v * 96, b = (y - 74) / 11.5; int k = (int)Math.Floor(b); return y > 74 && b - k < .1 + k * .062 ? double.NaN : 1.02 - (v + 1) * .5; });
        for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++) { double u = (x + .5 - sx) / 96, v = (y + .5 - sy) / 96, b = (y - 74) / 11.5; int k = (int)Math.Floor(b); if (u * u + v * v <= 1 && y > 74 && b - k < .1 + k * .062) s.Put(x, y, Sky, .02 + .82 * Math.Pow(Math.Min(1, y / hz), 1.7) + .08); }
        // wire mountains and a sleeping city
        s.Z = .85; double[] far = Enumerable.Range(0, 18).Select(i => 40 * Math.Pow(Math.Abs(i * 38 - 372) / 372.0, .7) + Rnd(i, 4) * 22 + (i % 2) * 14).ToArray();
        for (int i = 0; i < 17; i++) { double a = i * 38, b = a + 38, m = a + 19 + Rnd(i, 5) * 8, ya = hz - far[i], yb = hz - far[i + 1], ym = hz - Math.Max(far[i], far[i + 1]) * (.42 + Rnd(i, 6) * .1); s.Poly(Ridge, .22, a, hz, a, ya, m, ym, b, yb, b, hz); s.Poly(Ridge, .36, a, ya, m, ym, a, hz); s.Poly(Ridge, .12, b, yb, m, ym, b, hz); foreach (var l in new[] { new[] { a, ya, m, ym, b, yb }, new[] { a, ya, b, yb }, new[] { m, ym, m, hz }, new[] { a, hz, m, ym, b, hz } }) s.Line(Ridge, .8, .4, l); }
        s.Z = .75; for (int i = 0; i < 46; i++) { double x = i * 14 + Rnd(i, 8) * 6 - 4, d = Math.Abs(x - 372) / 372, hgt = 8 + Rnd(i, 9) * 26 * d + (Rnd(i, 10) > .8 ? 30 * d : 0), w = 9 + Rnd(i, 11) * 9; if (d < .28) hgt *= .4; s.Rect(x, hz - hgt, w, hgt, Ridge, .06 + Rnd(i, 12) * .08); s.Rect(x, hz - hgt, 1, hgt, Ridge, .5); for (int q = 0; q < hgt * w / 26; q++) s.Rect(x + 2 + (int)(Rnd(i, q, 1) * (w - 3)), hz - hgt + 2 + (int)(Rnd(i, q, 2) * (hgt - 3)), 1, 1, Rnd(i, q, 3) > .5 ? Sun : Stage.Pal("2E5AA0", "35E6FF"), .8); }
        // endless grid, with a road through it
        s.Z = .5; s.Field(0, hz, 640, 272 - hz, Floor, (x, y) => { double d = y - hz + 1, q = 640 / d, f = .0021, wx = (x - sx) * q * f, wz = 300 / d; double lx = Math.Abs(wx - Math.Round(wx)) / (q * f), lz = Math.Abs(wz - Math.Round(wz)) * d * d / 300; bool line = d > 5 && (lx < .6 || lz < .6); double glow = Math.Max(0, 1 - Math.Abs(x - sx) / (90 + d * 1.2)) * .26; return line ? .58 + .26 * Math.Max(0, 1 - d / 60) + glow * .6 : .1 + glow + .42 * Math.Max(0, 1 - d / 22); });
        s.Z = .3; s.Field(0, 214, 640, 58, Road, (x, y) => { double d = y - 214; if (d < 3) return .82 - d * .16; if (d is >= 22 and < 26 && ((x + y * .8) % 96 + 96) % 96 < 52) return .95; return .2 + (Fbm(x * .02, y * .3, 5) - .5) * .22 + Math.Max(0, 1 - Math.Abs(x - sx) / 200) * .2 * (((int)y * 7 % 5) < 3 ? 1 : .3); });
        var o = s.Resolve();
        for (int i = 0; i < 130; i++) { int x = (int)(Rnd(i, 21) * 640), y = (int)(Math.Pow(Rnd(i, 22), 1.4) * 96); if (Math.Pow(x - sx, 2) + Math.Pow(y - sy, 2) < 104 * 104) continue; o.Set(x, y, Rnd(i, 23) > .6 ? Ice : Rgba.Hex("B07AE8")); if (i % 17 == 0) o.Star(P(x, y), 3, Ice, Rgba.Hex("7A5AD8")); }
        o.Glow(sx, sy, 210, 150, Pink, .42); o.Glow(sx, hz, 330, 26, Rgba.Hex("FFB0A0"), .75); o.Glow(sx, 220, 200, 34, Pink, .4);
        // palms, black against the sky
        void Palm(double x, double y, double h, double lean, double k)
        {
            Rgba dark = Rgba.Hex("080518"), lit = Rgba.Hex("56207E"), hot = Rgba.Hex("FF5AA8"); Pt top = P(x + lean, y - h); var tr = Curve([P(x, y), P(x + lean * .2, y - h * .5), top], 14); for (int i = 0; i + 1 < tr.Count; i++) { double r = (3.4 - i * .06) * k; o.Limb(tr[i], tr[i + 1], r, r, dark); o.Line(tr[i] + P(x < sx ? r - 1 : -r, 0), tr[i + 1] + P(x < sx ? r - 1 : -r, 0), i % 3 == 0 ? hot : lit); }
            for (int f = 0; f < 9; f++)
            {
                double a = -190 + f * 25, dr = Math.Abs(f - 4) / 4.0; Pt e = top + Dir(a, 44 * k) + P(0, (12 + 20 * dr) * k), m = top + Dir(a, 26 * k) + P(0, -9 * k); var c = Curve([top, m, e], 11); var leaf = new List<Pt>(c);
                for (int i = c.Count - 1; i > 0; i--) { double q = i / (double)c.Count, l = Math.Sin(Math.PI * Math.Min(1, q * .86 + .12)) * 15 * k * (i % 2 == 0 ? 1 : .66); Pt u = Unit(c[i] - c[i - 1]); leaf.Add(c[i] + P(u.X * l * .5, l * .9)); }
                o.Poly(leaf, dark); for (int i = 1; i < c.Count; i++) { o.Line(c[i - 1], c[i], (c[i].X - top.X) * (sx - x) > 0 && i < 3 ? hot : lit);  }
            }
        }
        Palm(70, 214, 168, 18, 1.25); Palm(132, 210, 112, -10, .85); Palm(560, 212, 150, -20, 1.15); Palm(612, 214, 184, 8, 1.35); Palm(222, 180, 58, 6, .5); Palm(520, 182, 62, -5, .5);
        return o;
    }

    public override PixelCanvas Front()
    {
        // guard rail with reflectors, and the speed itself
        var s = new Stage(); var M = Stage.Pal("05041A", "100C30", "221A54", "46307E", "8A44A8", "F06AB8", "FFD0E0", "FFFFFF"); s.Z = .3;
        for (int i = -1; i < 6; i++) { double x = 18 + i * 128; s.Rect(x, 252, 13, 20, M, .2); s.Rect(x, 252, 2, 20, M, .7); s.Rect(x + 11, 252, 2, 20, M, .05); }
        s.Z = .2; s.Field(0, 251, 640, 21, M, (x, y) => { double v = y - 251; return v < 1 ? .92 : v < 3 ? .66 : v < 7 ? .34 : v < 11 ? .14 : v < 13 ? .52 : v < 18 ? .28 : v < 21 ? .12 : .02; });
        for (int i = -1; i < 6; i++) { double x = 22 + i * 128; s.Box(x, 257, 6, 8, Stage.Pal("8E1460", "35E6FF", "E2FBFF"), .8, .2); foreach (double b in new[] { 90.0, 100 }) s.Rect(x + b, 260, 2, 2, M, .8); }
        for (int i = 0; i < 24; i++) { double y = 268 + Rnd(i, 1) * 4, x = Rnd(i, 2) * 660 - 40; s.Rect(x, y, 30 + Rnd(i, 3) * 90, 1, M, .3 + Rnd(i, 4) * .4); }
        var o = s.Resolve(); for (int i = 0; i < 6; i++) o.Glow(25 + i * 128 - 128, 261, 26, 12, Cyan, .8);
        // a palm trunk at the edge, too near to be sharp
        for (int y = 0; y < 272; y++) { double cx = 612 + Math.Sin(y * .008) * 14, r = 13 + y * .02 + (y % 17 < 3 ? 2.5 : 0); for (int x = (int)(cx - r); x < cx + r; x++) o.Set(x, y, x < cx - r + 2 ? Pink : x < cx - r + 5 ? Rgba.Hex("5A2078") : (y % 17 < 2) ? Rgba.Hex("1A103E") : Rgba.Hex("080618")); }
        return o;
    }

    static readonly Ramp Paint = Ramp.Of("0C0A2A", "2A1460", "7A1E8E", "E42C8C", "FFA4D0"), Dark = Ramp.Of("05041A", "0B0922", "151236", "2A2458", "5A4A98"), Chrome = Ramp.Of("0C1434", "3A4A8A", "7C8CE0", "BFE4FF", "FFFFFF"), Seat = Ramp.Of("120A2C", "2E1A62", "4A2C94", "6E48C6", "A98AF0");
    static void CarBack(Doll d, double y)
    {
        d.Add(Mat.Prop, Doll.Ink0, t => t.Shape([P(56, 178 + y), P(54, 140 + y), P(62, 132 + y), P(82, 132 + y), P(88, 142 + y), P(92, 178 + y)], false).Vol(Seat, 7).Stroke(Seat.Dark, P(62, 146 + y), P(84, 146 + y)).Stroke(Seat.Dark, P(62, 158 + y), P(87, 158 + y)));
        // steering wheel, thin and flat
        d.Add(Mat.Prop, Doll.Ink0, t => t.Ribbon([P(150, 176 + y), P(164, 184 + y)], 3, 3).Vol(Dark, 3)); d.Add(Mat.Prop, Doll.Ink0, t => { t.Disc(P(149, 164 + y), 7, 18, -22); t.Vol(Dark, 4); });
    }
    static void Car(Doll d, double y, int turn, bool lit)
    {
        Pt[] Y(params double[] v) => Pts(v).Select(p => p + P(0, y)).ToArray();
        // raked glass with one long reflection
        d.Add(Mat.Glow, Rgba.Clear, t => t.Shape(Y(158, 139, 163, 139, 190, 177, 180, 177)).Flat(Rgba.Hex("35E6FF") with { A = 90 })); d.Add(Mat.Metal, Doll.Ink0, t => t.Ribbon(Y(157, 137, 187, 178), 1.8, 2.2).Vol(Chrome, 3)); d.Add(Mat.Metal, Doll.Ink0, t => t.Ribbon(Y(152, 140, 158, 137), 1.8, 1.8).Vol(Chrome, 3));
        // wheel wells first, then the body as one wedge
        d.Add(Mat.Prop, Doll.Ink0, t => t.Shape(Y(10, 206, 228, 206, 226, 222, 12, 222)).Flat(Dark.Line));
        d.Add(Mat.Prop, Doll.Ink0, t =>
        {
            t.Shape(Y(3, 180, 14, 172, 58, 170, 66, 176, 178, 176, 208, 181, 235, 194, 237, 204, 230, 214, 208, 214, 204, 202, 194, 195, 180, 195, 170, 202, 166, 216, 74, 216, 70, 202, 60, 195, 46, 195, 36, 202, 32, 214, 8, 214, 3, 200)).Vol(Paint, 9, .7, .2, -.15);
            t.Paint(Y(3, 190, 236, 199, 236, 201, 3, 193), Cyan).Stroke(Rgba.Hex("0E1230"), Y(74, 178, 72, 212)).Stroke(Rgba.Hex("0E1230"), Y(158, 178, 164, 212)).Stroke(Paint.Hi, Y(18, 173, 56, 171)).Stroke(Paint.Hi, Y(182, 178, 206, 183, 230, 194)); t.Paint(Y(140, 184, 152, 184, 152, 187, 140, 187), Chrome.Light);
            for (int i = 0; i < 4; i++) t.Paint(Y(12 + i * 8, 178, 17 + i * 8, 178, 15 + i * 8, 186, 10 + i * 8, 186), Dark.Dark);
            t.Paint(Y(66, 176, 178, 176, 176, 179, 68, 179), Dark.Mid);
        });
        d.Add(Mat.Glow, Doll.Ink0, t => t.Shape(Y(224, 191, 236, 196, 236, 201, 225, 198)).Flat(Rgba.Hex("FFF3A8"))); d.Add(Mat.Glow, Doll.Ink0, t => t.Shape(Y(3, 181, 8, 179, 8, 188, 3, 189)).Flat(CorePalette.Magenta));
        foreach (double x in new[] { 53.0, 187 }) { Pt c = P(x, 217); d.Add(Mat.Prop, Doll.Ink0, t => t.Disc(c, 18, 18).Vol(Dark, 5).Spot(c, 12.5, 12.5, Doll.Ink0).Spot(c, 11.5, 11.5, Chrome.Mid)); d.Add(Mat.Metal, Rgba.Clear, t => { t.Disc(c, 11.5, 11.5).Vol(Chrome, 5); for (int k = 0; k < 6; k++) { double a = k * 60 + turn * 23; t.Paint([c + Dir(a - 13, 4), c + Dir(a - 17, 10.6), c + Dir(a + 17, 10.6), c + Dir(a + 13, 4)], Doll.Ink0); } t.Spot(c, 2.6, 2.6, Cyan); }); }
        if (lit) d.Add(Mat.Glow, Rgba.Clear, t => t.Shape(Pts(16, 236, 226, 236, 214, 239, 28, 239)).Flat(Cyan));
    }

    public override PixelCanvas Frame(int i)
    {
        double y = new[] { 0.0, 2, -1, 1, 0, 0 }[i];
        var d = new Doll { Light = Unit(P(.6, -.55)), K = 1.0, Neck = P(98, 116 + y), Wind = -13, Lift = 5, Lean = -9, HeadRot = -3 };
        bool hit = i == 5; CarBack(d, y);
        d.Tail(82, 176 + y, 60, 150, 36, 158 + (i % 2) * 8, 20, 142 - i % 3 * 6, 4, 150 - i % 2 * 14);
        switch (i) { case 1: d.HeadRot = 9; d.Lean = -5; break; case 2: d.HeadRot = 0; d.Brow = -2; break; case 3: d.HeadRot = -11; d.Lean = -13; break; case 4: d.HeadRot = 6; d.Glint = .45; d.Lips = Mouth.Flat; d.Wind = -5; break; case 5: d.HeadRot = -8; d.Glint = .8; d.Wind = -20; d.Lift = 12; d.Brow = -2; d.Lean = -12; break; }
        d.HatRot = -6; d.Arm(true, P(149, 150 + y), 1, Hand.Fist, -60); d.Torso(); d.Beads(-5); d.Head(); Car(d, y, i, true);
        Pt hand; void Blade(double deg, double len) { d.Katana(hand + Dir(deg, 4), deg, len, Cyan, 6, 24); }
        switch (i)
        {
            case 0: d.Arm(false, P(114, 186 + y), -1, Hand.Drape, 78, false); break; // elbow out, hand down the door
            case 1: d.Arm(false, P(50, 152), -1, Hand.Fist, 215); hand = P(42, 146); Blade(-150, 44); d.Palm(P(51, 151), 210, Hand.Fist, false, false); break;
            case 2: d.Arm(false, P(44, 128), -1, Hand.Fist, -140); hand = P(37, 120); Blade(-128, 62); d.Palm(P(45, 128), -138, Hand.Fist, false, false); break;
            case 3: d.Arm(false, P(37, 122), -1, Hand.Fist, -100); hand = P(36, 112); Blade(-97, 108); d.Palm(P(37, 121), -98, Hand.Fist, false, false); break;
            case 4: d.Arm(false, P(37, 124), -1, Hand.Fist, -100); hand = P(36, 114); Blade(-90, 108); d.Palm(P(37, 123), -98, Hand.Fist, false, false); break;
            default: d.Arm(false, P(34, 92), -1, Hand.Peace, -98, false); break;
        }
        d.Grade((px, py, c, m) => i == 4 ? c.Mul(.42, .4, .62) : hit ? c.Mul(.92, .9, 1.1).Plus(Violet, .3) : c.Mul(.86, .8, 1.02).To(Rgba.Hex("2A1460"), .14));
        d.Rim(1, 0, hit ? Ice : Pink, 2); d.Rim(0, -1, hit ? Ice : Rgba.Hex("FF9A8A"), hit ? 2 : 1, .4); d.Rim(-1, 0, Cyan, hit ? 3 : 2, .45); d.Ink(Doll.Ink0);
        if (i == 4) { for (int q = 0; q < 104; q += 1) d.C.Rect(35 - (int)(q * .02), 112 - q, 2, 1, q % 9 < 6 ? Ice : Cyan); d.C.Star(P(33, 8), 7, Ice, Cyan); d.C.Star(P(35, 60), 3, Ice, Cyan); }
        // wind past the car
        var w = new PixelCanvas(240, 240); for (int k = 0; k < (i == 4 ? 0 : 9); k++) { int wy = (int)(70 + Rnd(k, i, 1) * 150), wx = (int)(Rnd(k, i, 2) * 110); w.Rect(wx, wy, 18 + (int)(Rnd(k, i, 3) * 40), 1, k % 3 == 0 ? Cyan : Rgba.Hex("B02A8A")); } d.Behind(w);
        return d.C;
    }

    public override PixelCanvas Burst(int i)
    {
        // one straight line of light, and the whole evening comes apart along it
        var o = new PixelCanvas(640, 272); const double cy = 128; double[] gone = [ 0, 0, .24, .52, .8, .97 ];
        Rgba[] band = [ Ice, Rgba.Hex("9AF4FF"), Cyan, Rgba.Hex("3C8CFF"), Violet, Rgba.Hex("B02A9A"), Pink, Rgba.Hex("74207E"), Rgba.Hex("2A1460"), Rgba.Hex("140E36") ];
        for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            int slat = (int)Math.Floor((y - cy + (x - 320) * .04) / 15 + 100); double f = (y - cy + (x - 320) * .04) / 15 + 100 - slat, slip = i < 1 ? 0 : (Rnd(slat, 3) - .5) * i * 90, xx = x + slip; bool right = slat % 2 == 0;
            // every slat narrows and leaves sideways
            if (i > 1) { double open = gone[i]; if (Math.Abs(f - .5) > .5 * (1 - open * .7)) continue; double lead = right ? x : 640 - x; if (lead < 640 * (open * 1.15 + Rnd(slat, 7) * .4 - .25) + (f - .5) * 26) continue; }
            double v = Math.Abs(y - cy - (xx - 320) * .02), core = 7 - i * 2 + 3 * Noise(xx * .03, i, 5); if (i < 3 && v < core) { o.Px[y * 640 + x] = v < core * .55 ? Rgba.Hex("FFFFFF") : Ice; continue; }
            double q = Math.Pow(v / 150, .62) * 9.4 + (Fbm(xx * .004, y * .03, i + 11) - .5) * 2.6 + i * .35; int b = Math.Clamp((int)q, 0, 9); Rgba c = band[b]; if (q - b > .72 && b < 9 && (x + y) % 2 == 0) c = band[b + 1];
            double d = v + 2, wx = (xx - 320) * 9 / d, wz = 260 / d + i * .4; if (Math.Abs(wx - Math.Round(wx)) < 9 / d * .8 || Math.Abs(wz - Math.Round(wz)) < 260 / (d * d) * .7) c = b > 5 ? Pink : b > 3 ? Cyan : Ice;
            o.Px[y * 640 + x] = c;
        }
        // splinters of glass
        for (int n = 0; n < 46 - i * 7; n++)
        {
            double a = Rnd(n, 1) * 360, r = 30 + Rnd(n, 2) * 170 + i * 55; Pt c = P(320 + Math.Cos(a / 57.3) * r * 1.8, cy + Math.Sin(a / 57.3) * r * .8); double k = (9 + Rnd(n, 3) * 24) * (1 - i * .14), t = a + (Rnd(n, 4) - .5) * 40; Pt p0 = c + Dir(t, k * 1.7), p1 = c + Dir(t + 130, k * .6), p2 = c + Dir(t - 130, k * .6);
            Pt[] big = [c + (p0 - c) * 1.22, c + (p1 - c) * 1.35, c + (p2 - c) * 1.35]; o.Poly(big, Rgba.Hex("0A0822")); o.Poly([p0, p1, p2], n % 3 == 0 ? Pink : n % 3 == 1 ? Cyan : Violet); o.Poly([p0, p1, c], n % 3 == 0 ? Rgba.Hex("FFA4D0") : Ice);
        }
        return o;
    }
}

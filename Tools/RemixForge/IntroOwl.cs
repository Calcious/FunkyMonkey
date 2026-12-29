using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Emo Owl. One black feather falls out of the dark, unfolds into him before the moon, and on the beat his wings burst open.</summary>
public sealed class IntroOwl : Intro
{
    static readonly Rgba Nk = Rgba.Hex("0B0B12"), Night = Rgba.Hex("1A1626"), Raven = Rgba.Hex("2B2240"), Dusk = Rgba.Hex("423359"), Plum = Rgba.Hex("6B4C7F"), Violet = Rgba.Hex("A78BFF"), Deep = Rgba.Hex("6A46D8"), MoonC = Rgba.Hex("D8D4E6"), Mist = Rgba.Hex("8A92A6"), Slate = Rgba.Hex("68708A"), Iron = Rgba.Hex("3A3F4F"), White = Rgba.Hex("FFFFFF"), Lilac = Rgba.Hex("D9CCFF");
    static readonly Ramp Wing = Ramp.Of("0B0B12", "1A1626", "2B2240", "423359", "6B4C7F"), Covert = Ramp.Of("0B0B12", "2B2240", "3A2D54", "564474", "8468A4"), Coat = Ramp.Of("0B0B12", "14121E", "221C32", "3A2F50", "68708A"), Lining = Ramp.Of("0B0B12", "2E1E40", "4A335E", "6B4C7F", "9878B0"), Head = Ramp.Of("0B0B12", "221B33", "352A4C", "524170", "8468A4"), Face = Ramp.Of("423359", "8A84A6", "C4BED8", "E6E2F0", "FFFFFF"),
        Scarf = Ramp.Of("1E1028", "4A2E5E", "6B4C7F", "8E68A6", "BC98D0"), Pants = Ramp.Of("0B0B12", "1A1A26", "2B2C3A", "3A3F4F", "68708A"), Boot = Ramp.Of("07070C", "121119", "201E2A", "3A3F4F", "8A92A6"), Beak = Ramp.Of("0B0B12", "1E1C28", "3A3F4F", "68708A", "D8D4E6"), Steel = Ramp.Of("0B0B12", "3A3F4F", "68708A", "A8AEC0", "FFFFFF"), Claw = Ramp.Of("0B0B12", "4A4E60", "7A8098", "A8AEC0", "E6E2F0"), Glove = Ramp.Of("0B0B12", "1A1A26", "2E2E3E", "4A4E60", "8A92A6"), Heart = Ramp.Of("1E1028", "6A46D8", "A78BFF", "C9B8FF", "FFFFFF");

    sealed class Bird : Boss
    {
        public Pt Root = P(160, 226), HeadD = P(0, 0), HandL = P(92, 226), HandR = P(228, 226), FootL = P(130, 304), FootR = P(192, 304);
        public double Lean = 0, HeadRot = 0, BladeL = 142, BladeR = 38, Flare = 1, Wind = -4, Lift = 0, ScarfP = 0, Len = 104, BendL = 1, BendR = -1; public double Reach = 1; public int Eye = 1; public bool HasL = true, HasR = true;
        Boss Bd() => At(Root, Lean); public Pt T(double x, double y) { Bd(); return X(x, y); }

        /// <summary>One open wing. up and fore are the angles of its two bones, from 0 (outward) to -90 (up); the fan goes from tip to root.</summary>
        public void WingOpen(int s, double up, double fore, double tip, double root, double len, int seed)
        {
            Pt D(double d, double l) { Pt q = Dir(d, l); return P(q.X * s, q.Y); } double A(double d) => s > 0 ? d : 180 - d;
            Pt sh = T(s * 16, -56), el = sh + D(up, 46 * Reach), wr = el + D(fore, 52 * Reach);
            Pt On(double t) => t < .5 ? Mix(wr, el, t * 2) : Mix(el, sh, t * 2 - 1);
            void Row(Ramp k, int n, double from, double to, double l0, double l1, double w, double t0, double t1, Rgba? glow, int sd) { for (int i = n - 1; i >= 0; i--) { double q = i / (n - 1.0), d = from + (to - from) * Math.Pow(q, .92); this.Grow(k, On(t0 + (t1 - t0) * Math.Max(0, q * 1.35 - .35)), A(d), l0 + (l1 - l0) * q + Math.Sin(q * 3.14) * len * .1 + (Rnd(i, sd) - .5) * 5, w, s * 14, i + sd, s, glow); } }
            Row(Wing, 14, tip, root, len, len * .72, 11.6, 0, .95, Violet, seed); Row(Covert, 12, tip + 4, root + 4, len * .57, len * .44, 9, 0, .95, null, seed + 20); Row(Wing, 10, tip + 8, root + 4, len * .32, len * .27, 7.4, 0, .95, null, seed + 40);
            Add(Mat.Cloth, Covert.Line, t => t.Ribbon([sh, el, wr, wr + D(tip, 12)], 9, 8, 6.4, 2.4).Vol(Covert, 7)); for (int i = 0; i < 9; i++) { Pt q = On(i / 9.0); this.Grow(Covert, q + D(fore - 90, 3), A(fore + 105 - i * 4), 13, 4.6, 0, i, s); }
        }
        /// <summary>The wings closed round him like a coat. part opens them in the middle.</summary>
        public void Wrap(double part, double sag = 0)
        {
            foreach (int s in new[] { 1, -1 })
            {
                double A(double d) => s > 0 ? d : 180 - d;
                for (int row = 0; row < 4; row++) for (int i = 0; i < 6; i++)
                {
                    double q = i / 5.0, x = s * (34 - q * (34 - part * .5) - (1 - q) * row * -1.5), y = -52 + row * 24 + q * 10 + sag; double l = row == 3 ? 66 - q * 8 : 48;
                    this.Grow(row % 2 == 0 ? Wing : Covert, T(x, y - 8), A(96 - q * (10 - part * .3) - (1 - q) * 14 - part * .5) + Lean, l, 10.5, s * (row == 3 ? -10 : 6), i + row * 7, s, row == 3 ? Violet : null);
                }
                Add(Mat.Cloth, Covert.Line, t => t.Ribbon([T(s * (4 + part * .3), -64 + sag), T(s * 26, -60 + sag), T(s * 39, -40 + sag), T(s * 41, -14 + sag)], 8, 11, 9, 4).Vol(Covert, 8)); for (int i = 0; i < 6; i++) this.Grow(Covert, T(s * (12 + i * 5), -64 + i * i * 1.3 + sag), A(80 - i * 2) + Lean, 19, 6, 0, i, s);
            }
        }
        public void ScarfTails()
        {
            foreach (var (n, l, dy, w) in new[] { (0, 86.0, 0.0, 9.0), (1, 62, 12, 7.6) })
            {
                Pt a = T(-20, -64 + dy * .4); var p = new List<Pt> { a }; for (int i = 1; i <= 6; i++) { double q = i / 6.0; p.Add(a + P(-l * q * (1 + Wind * -.02), dy * q + 16 * q + Math.Sin(q * 5.4 + ScarfP + n * 1.3) * 9 * q - Lift * q * 2)); }
                Pt e = p[^1], u = Unit(e - p[^2]), v = Norm(u); Add(Mat.Cloth, Scarf.Line, t => { t.Ribbon(p, w * .8, w, w * 1.1); for (int k = 0; k < 4; k++) { Pt b = e + v * (k * 5.4 - 8.1) * (w / 9); t.Shape([b - v * 3.2 - u * 7, b + u * (9 + Rnd(k, n) * 12) + v * 1, b + v * 3.2 - u * 7]); } t.Vol(n == 0 ? Scarf : Scarf.Down, 6); t.Bend(Scarf.Dark, [.. p.Select(q => q + P(0, 3))]); t.Bend(Scarf.Hi, [.. p.Skip(1).Select(q => q - P(0, w * .55))]); });
            }
        }
        public void CoatBack()
        {
            Bd(); Hard(Lining, 9, -28, -40, 28, -40, 36 + Flare * 5, 40, 22, 52, 8, 44, -8, 50, -24, 44, -36 - Flare * 5, 42);
            for (int i = 0; i < 9; i++) { double q = i / 8.0 * 2 - 1; this.Grow(Wing, T(q * 24, -8), 90 - q * 24 * Flare + Wind * -.6, 72 - Math.Abs(q) * 2 + Rnd(i, 3) * 6 - Lift, 10, q * -16, i, q > 0 ? 1 : -1, Violet); }
        }
        public void Leg(bool right)
        {
            Pt hip = T(right ? 10 : -10, 0), f = right ? FootR : FootL, ank = f - P(0, 17); int s = right ? 1 : -1; var (kn, _) = Ik(hip, ank, 33, 31, right ? -1 : 1); Pt u = Unit(ank - kn), n = Norm(u);
            Add(Mat.Pants, Pants.Line, t => { t.Ribbon([hip, Mix(hip, kn, .5), kn, ank], 13, 12.4, 10, 8.4).Vol(Pants, 9); t.Bend(Pants.Dark, kn - n * 9, kn + u * 3, kn + n * 9).Bend(Pants.Dark, kn - n * 8 + u * 6, kn + u * 8, kn + n * 6 + u * 5); });
            At(f); Is = Mat.Cloth; Hard(Boot, 7, -9, -36, 9, -36, 10, -14, 9 + s * 5, -9, 9 + s * 6, 0, -9 + s * 6, 0, -9 + s * 5, -9, -10, -14); Hard(Steel.Down, 3, -11 + s * 6, -3, 11 + s * 6, -3, 11 + s * 6, 0, -11 + s * 6, 0);
            foreach (double y in new[] { -31.0, -22, -13 }) { Band(Nk, 2, -10, y, 0, y + 1.6, 10, y); Is = Mat.Metal; Hard(Steel, 2, s * 3 - 3, y - 2.6, s * 3 + 3.4, y - 2.6, s * 3 + 3.4, y + 3.4, s * 3 - 3, y + 3.4); Spot(Nk, s * 3, y + .4, 1.3, 1.3); Is = Mat.Cloth; }
            Is = Mat.Skin; foreach (double k in new[] { -7.0, 0, 7 }) { double x = s * 6 + k; Hard(Claw, 3, x - 3, -7, x + 2.6, -7, x + 3 + s, -2, x + s * 2.4, 2, x - 2.6, -2); }
        }
        public void Body()
        {
            Bd(); Is = Mat.Cloth; Hard(Coat, 9, -22, -64, 22, -64, 20, -20, 18, 6, -18, 6, -20, -20);
            for (int i = 0; i < 7; i++) Line(Slate, -9 + i * .4, -46 + i * 6, -3, -43 + i * 6, 3, -43 + i * 6, 9 - i * .4, -46 + i * 6); // laced shirt
            Is = Mat.Cloth; Hard(Boot, 3, -20, -8, 20, -8, 20, 0, -20, 0); foreach (double x in new[] { -14.0, -10, 12, 16 }) Spot(Mist, x, -4, 1.3, 1.3); Is = Mat.Metal; Hard(Steel, 3, -7, -11, 8, -11, 8, 3, -7, 3); Flat(Nk, -3.4, -7.4, 4.4, -7.4, 4.4, -.6, -3.4, -.6); Hard(Steel, 1, -.5, -5, 7, -5, 7, -3, -.5, -3);
            foreach (int s in new[] { -1, 1 })
            {
                double f = Flare, w = Wind * .5; Is = Mat.Cloth;
                for (int i = 0; i < 5; i++) { double q = i / 4.0; this.Grow(i % 2 == 0 ? Wing : Covert, T(s * (15 + q * 13), -14 + q * 2), (s > 0 ? 1 : -1) * -(q * 26 * f + 4) + 90 - w * 2, 66 - q * 3 + i % 2 * -10 - Lift * .5, 9, s * -8, i + 30, s, i % 2 == 0 ? Violet : null); }
                Add(Mat.Cloth, Coat.Line, t => { t.Shape([T(s * 8, -66), T(s * 27, -62), T(s * 33, -48), T(s * 28, -22), T(s * 26, -6), T(s * 34, 14), T(s * 18, 24), T(s * 13, -8), T(s * 13, -34)]).Vol(Coat, 9); t.Bend(Coat.Light, T(s * 23, -44), T(s * 21, -20), T(s * 22, 8)).Bend(Coat.Line, T(s * 26, -40), T(s * 24, -16), T(s * 27, 10)); t.Band(Plum, 1.2, T(s * 9, -64), T(s * 14, -34), T(s * 14, -8), T(s * 19, 22)); });
                foreach (double y in new[] { -34.0, -20 }) { Pt q = T(s * 20, y); Add(Mat.Metal, Nk, t => t.Shape([q + P(-6, -2), q + P(6, -2), q + P(6, 2), q + P(-6, 2)]).Vol(Steel, 2)); }
            }
        }
        public void Arm(bool right)
        {
            int s = right ? 1 : -1; Pt a = T(s * 27, -54), h = right ? HandR : HandL; Pt e; (e, h) = Ik(a, h, 38, 36, right ? BendR : BendL); if (right) HandR = h; else HandL = h; Pt u = Unit(h - e), n = Norm(u); if (n.Y < 0) n *= -1; double deg = Ang(e, h);
            Add(Mat.Cloth, Coat.Line, t => { t.Ribbon([a, Mix(a, e, .5), e], 13, 12, 10).Vol(Coat, 8); t.Bend(Coat.Line, Mix(a, e, .6) - n * 8, Mix(a, e, .7), Mix(a, e, .65) + n * 8); });
            Add(Mat.Cloth, Coat.Line, t => { Pt c = Mix(e, h, .74); t.Ribbon([e, Mix(e, h, .4), c], 10, 10.4, 11).Vol(Coat, 7); t.Bend(Coat.Light, Mix(e, h, .1) - n * 5, Mix(e, h, .6) - n * 6); });
            for (int i = 0; i < 5; i++) this.Grow(i % 2 == 0 ? Covert : Wing, Mix(e, h, .28 + i * .05) + n * 5, deg + (n.X * u.Y - n.Y * u.X > 0 ? -1 : 1) * (62 - i * 9), 24, 5.4, 0, i, 1); // feathers of the cuff
            foreach (double k in new[] { .5, .68 }) { Pt m = Mix(e, h, k); Add(Mat.Cloth, Nk, t => t.Ribbon([m - n * 10.4, m + n * 10.4], 2.2, 2.2).Vol(Boot, 2)); Add(Mat.Metal, Nk, t => t.Shape([m - u * 3 - n * 3, m + u * 3 - n * 3, m + u * 3 + n * 3, m - u * 3 + n * 3]).Vol(Steel, 2).Spot(m, 1.4, 1.4, Nk)); }
            if (right ? HasR : HasL) Blade(h, right ? BladeR : BladeL, s); double g = right ? BladeR : BladeL; Pt b = Dir(g), v = Norm(b);
            Add(Mat.Skin, Nk, t => t.Disc(h, 8.6, 8).Vol(Glove, 5)); Pt side = v * ((v.X * u.X + v.Y * u.Y) > 0 ? 1 : -1); for (int i = 0; i < 4; i++) { Pt q = h + b * (i * 4.4 - 6.6) + side * 4.6; Add(Mat.Skin, Nk, t => t.Disc(q, 3.2, 2.8).Vol(i % 2 == 0 ? Claw : Claw.Down, 2)); }
        }
        static double Barb(double t) => 12.5 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .06 + Math.Pow(t, .8) * .94)), .7);
        /// <summary>A slim black katana. Its edge is a feather of violet light, its grip is wound with guitar strings.</summary>
        public void Blade(Pt h, double deg, int s)
        {
            Pt d = Dir(deg), n = Norm(d) * s; Pt O(double t, double q) => h + d * (9 + Len * t) + n * (q - Math.Sin(t * 1.9) * 9 + 0);
            var edge = new List<Pt>(); for (int i = 0; i <= 18; i++) { double t = i / 18.0, w = Barb(t); edge.Add(O(t, w)); if (i is 5 or 9 or 12 or 15) { edge.Add(O(t + .004, w * .5)); edge.Add(O(t + .03, w * .98)); } } edge.Add(O(1.05, 0)); for (int i = 18; i >= 0; i--) edge.Add(O(i / 18.0, 0));
            Add(Mat.Metal, Nk, t => { t.Shape(edge); t.Tint((x, y, _) => { Pt p = P(x + .5, y + .5) - h; double a = ((p.X * d.X + p.Y * d.Y) - 9) / Len, q = p.X * n.X + p.Y * n.Y + Math.Sin(a * 1.9) * 9, w = Barb(Math.Clamp(a, 0, 1)); double k = q / Math.Max(1, w), v = ((a * Len + q * -1.1) % 7 + 7) % 7; return k < .26 ? White : k < .42 ? Lilac : v < 1.5 && k > .5 ? Deep : k < .78 ? Violet : v < 4 ? Lilac : Violet; }); });
            Add(Mat.Metal, Nk, t => { var c = new List<Pt>(); for (int i = 0; i <= 14; i++) c.Add(O(i / 14.0, -3.6 * (1 - i / 15.0))); for (int i = 14; i >= 0; i--) c.Add(O(i / 14.0, 1.4)); t.Shape(c).Flat(Night); for (int i = 0; i < 14; i++) t.Stroke(Slate, O(i / 14.0, -2.4 * (1 - i / 15.0)), O((i + 1) / 14.0, -2.4 * (1 - (i + 1) / 15.0))); });
            Pt g = h - d * 21; Add(Mat.Cloth, Nk, t => { t.Ribbon([h + d * 6, g], 3.6, 3.2).Vol(Boot, 3); for (int i = 0; i < 7; i++) t.Stroke(i % 2 == 0 ? MoonC : Plum, h + d * (4 - i * 4) - n * 4, h + d * (1 - i * 4) + n * 4); });
            foreach (int k in new[] { -1, 1 }) Add(Mat.Metal, Nk, t => t.Ribbon([g, g - d * 6 + n * k * 3, g - d * 13 + n * k * 1 + P(-3, 3), g - d * 17 + n * k * 5 + P(-6, 8)], .9, .7, .6).Flat(k > 0 ? Plum : MoonC)); // loose ribbon ends
            Add(Mat.Metal, Nk, t => t.Ribbon([h + d * 7 - n * 8 + d * 3, h + d * 8, h + d * 7 + n * 8 + d * 3], 1.4, 2.6, 1.4).Vol(Steel, 2));
        }
        public void ScarfWrap()
        {
            Bd(); Is = Mat.Cloth; Tube(Scarf.Down, 6, [8, 9.4, 8], -24, -68, 0, -57, 25, -68); Tube(Scarf, 6, [7, 9, 7], -23, -76, 2, -66, 25, -76); Bend(Scarf.Dark, -22, -73, 0, -62, 22, -72); Bend(Scarf.Hi, -20, -80, 0, -72, 20, -80); Bend(Scarf.Dark, -18, -62, 2, -52, 20, -60); Bend(Scarf.Dark, -8, -76, -2, -66, -10, -58);
            // heart brooch and its chain
            Is = Mat.Metal; foreach (double q in new[] { 9.0, 15 }) Add(Mat.Metal, Nk, t => { var c = Curve([T(-17, -48), T(0, -44 + q), T(17, -48)], 9); for (int i = 0; i < c.Count - 1; i += 2) t.Disc(c[i], 1.2, 1.2); t.Flat(Mist); });
            Hard(Steel, 3, 0, -34, -10, -45, -10, -51, -5, -54, 0, -50.6, 5, -54, 10, -51, 10, -45); Is = Mat.Gold; Hard(Heart, 5, 0, -37.4, -7, -45, -7, -49.6, -4.4, -51, 0, -47, 4.4, -51, 7, -49.6, 7, -45); Dots(White, 2, -4.6, -49);
        }
        /// <summary>His head, turned a little to the right. Eye: 0 closed, 1 half open, 2 wide open.</summary>
        public void HeadPart()
        {
            Pt c = T(3, -104) + HeadD; double r = HeadRot; void Hd() => At(c, r); Pt H(double x, double y) { Hd(); return X(x, y); }
            // ears: three feathers each
            foreach (var (x, y, d, l, w) in new[] { (-30.0, -14.0, -140.0, 26.0, 6.4), (-26, -18, -130, 38, 7), (-20, -20, -120, 50, 7.6), (33, -14, -40, 24, 6), (29, -18, -50, 36, 7), (23, -21, -60, 47, 7.6) }) this.Grow(Head, H(x, y), d + r, l, w, d < -90 ? -14 : 14, (int)l, d < -90 ? -1 : 1);
            for (int i = 0; i < 15; i++) { double a = -14 + i * 14.8; this.Grow(Head, H(1, -2) + Dir(a + r, 26), a + r + (a < 90 ? 10 : -10), i is > 3 and < 11 ? 20 : 17, 7, 0, i, 1); } // ruff
            Hd(); Is = Mat.Fur; Soft(Head, 14, -37, 0, -34, -20, -20, -32, 2, -35, 24, -31, 36, -18, 38, 2, 32, 20, 18, 30, 0, 33, -20, 28, -33, 18);
            for (int i = 0; i < 13; i++) { double x = -28 + Rnd(i, 2) * 56, y = -29 + Rnd(i, 4) * 9 + Math.Abs(x) * .16; Bend(Head.Dark, x - 3, y, x, y + 3, x + 3, y); }
            // the white heart of the face
            Soft(Face, 7, 9, -15, 0, -27, -18, -27, -30, -13, -30, 6, -20, 21, -4, 30, 8, 37, 20, 30, 32, 20, 37, 5, 38, -11, 31, -26, 17, -26);
            foreach (var (x, y, d) in new[] { (-26.0, 8.0, 100.0), (-22, 14, 80), (-17, 20, 70), (-10, 25, 60), (33, 9, 80), (29, 15, 100), (24, 22, 110), (18, 27, 120), (-28, 1, 100), (35, 2, 80) }) { Pt q = Dir(d, 5); Line(Face.Dark, x, y, x + q.X, y + q.Y); }
            // make-up, and it runs
            Blob(Dusk, -23, 0, -17, -10, -7, -11, 3, -4, 5, 4, -2, 10, -13, 11, -21, 7).Blob(Dusk, 33, 0, 29, -10, 21, -11, 14, -4, 13, 4, 18, 10, 26, 10, 32, 6).Blob(Nk, -21, 0, -16, -8, -7, -9, 1, -3, 2, 3, -4, 8, -13, 9, -19, 6).Blob(Nk, 32, 0, 28, -8, 21, -9, 16, -3, 15, 3, 19, 8, 26, 8, 30, 5);
            foreach (var (x, y, l) in new[] { (-15.0, 8.0, 9.0), (-10, 9, 14), (-5, 8, 7), (20, 8, 8), (24, 8, 13), (28, 6, 6) }) { Band(Nk, .7, x, y, x + .5, y + l * .6, x, y + l); Spot(Nk, x, y + l, 1.2, 1.6); }
            foreach (var (x, y, k) in new[] { (-8.0, 0.0, 1.0), (23, 0, .9) })
                if (Eye == 0) { Blob(Dusk, x - 9 * k, y - 1, x - 5 * k, y - 7, x + 5 * k, y - 7, x + 9 * k, y - 1, x + 5 * k, y + 5, x - 5 * k, y + 5).Blob(Plum, x - 6 * k, y - 4, x, y - 7, x + 6 * k, y - 4, x, y - 2); Band(Nk, 1.3, x - 9 * k, y + 1, x, y + 5.4, x + 9 * k, y + 1).Bend(Violet, x - 7 * k, y + .4, x, y + 3.6, x + 7 * k, y + .4); foreach (double q in new[] { -5.0, 0, 5 }) Band(Nk, .7, x + q * k, y + 5, x + q * 1.5 * k, y + 9); }
                else { Spot(Lilac, x, y + .4, 7.4 * k, 7).Spot(Violet, x, y + .8, 6.6 * k, 6.2).Spot(Deep, x, y - 1.6, 5.6 * k, 3.4).Spot(Nk, x + .8, y + .6, 3 * k, 3.8).Dots(White, 2, x - 4 * k, y - 2.6).Dots(Lilac, 1, x + 3, y + 4); if (Eye == 1) Flat(Nk, x - 10 * k, y - 10, x + 10 * k, y - 10, x + 10 * k, y - (x > 9 ? 4.4 : 1.6), x - 10 * k, y - (x > 9 ? 1.6 : 4.4)); }
            // brow feathers run into the beak
            Hard(Head, 5, 10, 6, 7, -4, -5, -11, -19, -17, -36, -30, -17, -30, 2, -26, 10, -17, 17, -26, 29, -30, 45, -31, 35, -18, 24, -11, 13, -4); Line(Head.Hi, 9, -3, 1, -14, -14, -22).Line(Head.Hi, 11, -3, 19, -15, 33, -24);
            Is = Mat.Metal; Hard(Beak, 5, 4, 3, 10, 0, 16, 3, 18, 10, 14.6, 17, 11, 26, 7, 18, 2.6, 10); Line(Beak.Hi, 8, 4, 6.4, 11).Dots(Nk, 1, 7, 9, 13, 9).Line(Nk, 4, 13, 9, 16, 16, 13);
            // the fringe, over one eye of course
            foreach (var (x, y, d, l, w, b) in new[] { (14.0, -34.0, 172.0, 40.0, 7.0, -44.0), (16, -34, 158, 52, 8.4, -54), (18, -33, 146, 58, 8, -50), (14, -36, 184, 30, 6.4, -30) }) this.Grow(b == -50 ? Lining : Head, H(x, y), d + r, l, w, b, (int)l, -1, b == -54 ? Violet : null);
        }
    }

    static void Loose(PixelCanvas o, Pt c, int n, double r0, double r1, int seed, double from = 0, double to = 360, double size = 1) { for (int i = 0; i < n; i++) { double a = from + (to - from) * (i + Rnd(i, seed)) / n; Pt p = c + Dir(a, r0 + (r1 - r0) * Rnd(i, seed + 1)); p = P(Math.Clamp(p.X, 16, 304), Math.Clamp(p.Y, 14, 290)); Plume.Draw(o, p, Rnd(i, seed + 2) * 360, (16 + Rnd(i, seed + 3) * 14) * size, 5 * size, 30, i, Nk, Raven, Dusk, i % 3 == 0 ? Violet : Plum); } }

    public override PixelCanvas Frame(int i)
    {
        if (i < 3) return Feather(i);
        var g = new Bird { Light = Unit(P(-.45, -.85)) }; Action<PixelCanvas> back = null;
        void Lower() { g.Leg(false); g.Leg(true); }
        switch (i)
        {
            case 3: // a feather no longer: he stands there, folded shut
                g.HeadD = P(-2, 14); g.HeadRot = 13; g.Eye = 0; g.Flare = .5; g.FootL = P(144, 304); g.FootR = P(176, 304); g.ScarfP = 1; g.ScarfTails(); g.CoatBack(); Lower(); g.Wrap(0); g.ScarfWrap(); g.HeadPart(); back = o => Loose(o, P(160, 180), 9, 90, 140, 3); break;
            case 4: // he raises his head, both hands find their grips
                g.HeadD = P(0, 5); g.HeadRot = 4; g.Eye = 0; g.Flare = .7; g.FootL = P(140, 304); g.FootR = P(182, 304); g.ScarfP = 2; g.ScarfTails(); g.CoatBack(); Lower(); g.Body(); g.Wrap(34); g.HandL = P(133, 224); g.HandR = P(187, 224); g.BendL = 1; g.BendR = -1; g.BladeL = 110; g.BladeR = 70; g.Len = 72; g.ScarfWrap(); g.Arm(true); g.Arm(false); g.HeadPart(); back = o => Loose(o, P(160, 190), 7, 100, 140, 8); break;
            case 5: // down low, blades crossed, eyes open: the moment before
                g.Root = P(160, 240); g.HeadD = P(2, 8); g.HeadRot = -3; g.Eye = 1; g.Flare = 1.3; g.FootL = P(124, 304); g.FootR = P(200, 304); g.ScarfP = 3; g.Lift = 6; g.WingOpen(-1, -8, 58, 30, 88, 62, 1); g.WingOpen(1, -8, 58, 30, 88, 62, 1); g.ScarfTails(); g.CoatBack(); Lower(); g.Body(); g.ScarfWrap(); g.HeadPart(); g.HandL = P(140, 232); g.HandR = P(182, 226); g.BendL = 1; g.BendR = -1; g.BladeL = -32; g.BladeR = 212; g.Len = 96; g.Arm(true); g.Arm(false); back = o => Loose(o, P(160, 200), 6, 110, 145, 15, 180, 360); break;
            default:
                bool b = i == 7; g.HeadD = P(b ? 1 : 0, b ? 1 : -3); g.HeadRot = b ? 5 : -4; g.Eye = 1; g.Lift = b ? 0 : 8; g.Wind = b ? -4 : -8; g.ScarfP = b ? .9 : 0; g.FootL = P(126, 304); g.FootR = P(194, 304); g.Flare = b ? 1.1 : 1.4;
                foreach (int s in new[] { -1, 1 }) g.WingOpen(s, b ? -26 : -34, b ? -56 : -66, b ? -70 : -80, 42, b ? 82 : 92, 1); g.ScarfTails(); g.CoatBack(); Lower(); g.Body(); g.Len = 86; g.HandL = P(88, b ? 230 : 224); g.HandR = P(232, b ? 230 : 224); g.BladeL = b ? 134 : 143; g.BladeR = b ? 46 : 37; g.ScarfWrap(); g.Arm(false); g.Arm(true); g.HeadPart(); break;
        }
        g.Grade((x, y, c, m) => c.To(Night, Math.Clamp((y - 210) / 110.0, 0, 1) * .3)); g.Rim(-1, 0, Violet, 1); g.Rim(1, 0, Violet, 1); g.Rim(0, -1, MoonC, 1); g.Ink(Nk); g.Floor(); if (back != null) g.After(back); return g.C;
    }
    static PixelCanvas Feather(int i)
    {
        var o = new PixelCanvas(320, 320); void Big(Pt root, double deg, double len, double w, double bend, int seed) { Plume.Draw(o, root, deg, len, w, bend, seed, Violet, Night, Raven, Plum, 2.4); Plume.Draw(o, root, deg, len, w, bend, seed, Nk, Raven, Dusk, Violet, 1.4); }
        switch (i)
        {
            case 0: for (int k = 0; k < 26; k++) { double t = k / 26.0; if (k % 3 != 2) o.Rect((int)(132 + Math.Sin(t * 5) * 46 + t * 20), (int)(6 + t * 44), 2, 2, t > .5 ? Violet : Plum); } Big(P(204, 62), 158, 98, 15, 34, 2); break;
            case 1: for (int k = 0; k < 44; k++) { double t = k / 44.0; if (k % 3 != 2) o.Rect((int)(160 + Math.Sin(t * 7) * 56), (int)(20 + t * 110), 2, 2, t > .5 ? Violet : Plum); } Big(P(98, 156), 18, 134, 21, 34, 3); break;
            default:
                // on its tip now, and it is not one feather, it is all of them, shut like a bud
                var g = new Bird { Light = Unit(P(-.45, -.85)) };
                for (int k = 9; k >= 0; k--) foreach (int s in new[] { -1, 1 }) { double q = k / 9.0; g.Grow(k % 2 == 0 ? Wing : Covert, P(160 + s * (2 + q * 9), 304), -90 + s * (4 + q * 27), 224 - q * 112 - k % 2 * 10, 15, s * (k < 5 ? -8 : -2), k, -s, Violet); }
                foreach (int s in new[] { 1, -1 }) for (int k = 3; k >= 0; k--) g.Grow(k % 2 == 1 ? Covert : Wing, P(160 + s * (2 + k * 3), 304), -90 + s * (4 + k * 8), 176 - k * 34, 14, s * -8, k + 3, s, Violet);
                g.Rim(-1, 0, Violet, 1); g.Rim(1, 0, Violet, 1); g.Rim(0, -1, MoonC, 1); g.Ink(Nk); g.Floor(); g.After(b => Loose(b, P(160, 170), 7, 100, 135, 31, 180, 360)); return g.C;
        }
        return o;
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H); var Sky = Stage.Pal("0B0B12", "13101E", "1A1626", "231C34", "2B2240", "36294E", "423359", "5A4674", "7C62A0"); var Mn = Stage.Pal("6B5C8A", "8A7EA8", "A89EC4", "C4BED8", "D8D4E6", "ECE9F4", "FFFFFF"); var St = Stage.Pal("08080E", "0F0D17", "171322", "211B30", "2E2642", "42385A", "68608A", "9A92BC"); var Win = Stage.Pal("2A1A4A", "5A3AA0", "8A66E0", "B8A0FF", "E8DCFF");
        s.Z = 1; s.Field(0, 0, W, 300, Sky, (x, y) => .16 + .62 * Math.Max(0, 1 - Math.Sqrt(Math.Pow((x - 220) / 330, 2) + Math.Pow((y - 150) / 260, 2))) + (Fbm(x * .008, y * .026, 3) - .5) * .34);
        for (int k = 0; k < 90; k++) { double x = Rnd(k, 1) * W, y = Rnd(k, 2) * 220; if (Math.Pow(x - 220, 2) + Math.Pow(y - 150, 2) > 150 * 150) s.Rect(x, y, 1, 1, Mn, Rnd(k, 3) * .7); }
        // the moon: he will need all of it
        s.Z = .96; double[][] seas = [ [ -.34, -.3, .3, .24 ], [ .1, -.42, .22, .15 ], [ .38, -.08, .26, .3 ], [ -.1, .16, .2, .14 ], [ -.46, .24, .18, .2 ], [ .2, .44, .3, .16 ], [ -.62, -.06, .1, .12 ] ];
        s.Disc(220, 148, 134, 134, Mn, (u, v) => { double t = .62 - (u * .1 + v * .12) + (Fbm(u * 5 + 9, v * 5 + 9, 6) - .5) * .22, d = Math.Sqrt(u * u + v * v); foreach (var q in seas) { double e = Math.Sqrt(Math.Pow((u - q[0]) / q[2], 2) + Math.Pow((v - q[1]) / q[3], 2)) + (Fbm(u * 7, v * 7, 8) - .5) * .7; if (e < 1) t -= .24 * Math.Min(1, (1 - e) * 3); } return d > .965 ? t + .1 : t; });
        foreach (var (u, v, r) in new[] { (-.2, -.62, .07), (.52, .36, .09), (.02, .7, .06), (-.7, .3, .05), (.62, -.42, .06), (-.3, .52, .08) }) { s.Disc(220 + u * 134, 148 + v * 134, r * 134, r * 134, Mn, (a, b) => a + b > .5 ? .82 : a + b < -.4 ? .3 : .5); }
        // long clouds across it
        s.Z = .94; foreach (var (cx, cy, rx, ry, t) in new[] { (96.0, 214.0, 130.0, 9.0, .5), (330, 232, 150, 10, .46), (360, 70, 90, 5, .5), (60, 96, 70, 5, .46) }) s.Disc(cx, cy, rx, ry, Sky, (u, v) => u * u + v * v < .55 + (Fbm(u * 6 + cx, v * 2, 5) - .3) ? t - v * .16 : double.NaN);
        // cathedral towers on both sides
        void Tower(double x, double w, double top, double t, int seed)
        {
            s.Field(x, top, w, 300 - top, St, (i, j) => t + (i < x + 2 ? .12 : i > x + w - 3 ? -.06 : 0) + ((int)j % 9 == 0 ? -.05 : 0) + (Rnd((int)(i / 9 + (int)(j / 9) * .5), (int)(j / 9), seed) - .5) * .05); s.Poly(St, t + .03, x - 3, top + 1, x + w / 2, top - w * 1.7, x + w + 3, top + 1); s.Line(St, t + .2, .5, x - 3, top, x + w / 2, top - w * 1.7); s.Rect(x - 4, top, w + 8, 5, St, t + .1); foreach (double q in new[] { x - 3, x + w + 1 }) s.Poly(St, t + .04, q - 3, top + 2, q + 1, top - 22, q + 5, top + 2);
            for (double y = top + 20; y < 250; y += 58) { double cx = x + w / 2, ww = w * .2; s.Rect(cx - ww - 2, y, ww * 2 + 4, 36, St, t + .1); s.Poly(St, t + .1, cx - ww - 2, y, cx, y - ww * 2.2 - 3, cx + ww + 2, y); double dim = x > 460 ? .3 : 1; bool lit = Rnd(seed, (int)y) > .35; s.Rect(cx - ww, y, ww * 2, 34, lit ? Win : St, lit ? .5 * dim : .04); s.Poly(lit ? Win : St, lit ? .62 * dim : .04, cx - ww, y, cx, y - ww * 2, cx + ww, y); s.Rect(cx - .5, y - 6, 1, 40, St, t); s.Rect(cx - ww, y + 14, ww * 2, 1, St, t); }
        }
        s.Z = .85; Tower(60, 22, 150, .3, 4); Tower(382, 24, 128, .3, 5); s.Z = .8; Tower(-6, 48, 108, .22, 1); Tower(424, 40, 92, .2, 2); Tower(470, 26, 170, .2, 7); s.Z = .75; Tower(520, 60, 120, .13, 3); Tower(592, 60, 60, .11, 6);
        // the ridge he stands on: wet stone, a low parapet with arches
        s.Z = .5; s.Field(0, 262, W, 34, St, (x, y) => { double q = (x + 4) % 34, cx = Math.Abs(q - 17), a = 10 - Math.Max(0, 274 - y) * Math.Max(0, 274 - y) * .12; return y < 267 ? .42 : cx < a && y < 292 ? double.NaN : .24 + (cx < a + 1.5 ? .1 : 0); }); s.Rect(0, 261, W, 1, St, .7);
        s.Z = .4; s.Field(0, 292, W, 68, St, (x, y) => { double d = y - 286, wx = (x - 220) / d * 9, row = Math.Log(d) * 5; return .32 + (Rnd((int)Math.Floor(wx + (int)row % 2 * .5), (int)row) - .5) * .12 - (Math.Abs(wx + (int)row % 2 * .5 - Math.Round(wx + (int)row % 2 * .5)) < .05 ? .14 : 0) - (row - (int)row < .12 ? .1 : 0) + (y < 294 ? .2 : 0) + (Fbm(x * .03, y * .16, 9) > .58 ? .14 : 0) + .3 * Math.Max(0, 1 - Math.Abs(x - 220) / 120) * (((int)y * 7 + (int)x / 9) % 5 < 2 ? 1 : .35); });
        s.Shift((x, y, z) => -.3 * Smooth(420, 540, x) * (z > .9 ? .8 : .6)); var o = s.Resolve(); o.Glow(220, 148, 230, 210, Violet, .2); o.Glow(220, 320, 130, 40, Lilac, .24); return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(W, H); var K = Stage.Pal("06060A", "0B0B12", "141020", "231B36", "423359", "6A46D8", "A78BFF"); s.Z = .3;
        // an iron fence with spear points, and what grows through it
        for (int k = 0; k < 24; k++) { double x = k * 28 - 6, y = 328 + (x is > 110 and < 330 ? 12 : 0) + (x > 430 ? 6 : 0) + k % 2 * 5; s.Rect(x - 1.5, y, 3, 60, K, .2); s.Poly(K, .24, x - 4, y + 1, x, y - 12, x + 4, y + 1); s.Rect(x - 4, y + 3, 8, 2, K, .3); } s.Rect(0, 350, W, 3, K, .22);
        // a gargoyle on the left who has seen this before
        s.Poly(K, .16, -4, 360, -4, 286, 12, 280, 20, 266, 14, 246, 22, 252, 30, 246, 44, 250, 52, 240, 52, 258, 64, 266, 66, 272, 54, 276, 50, 284, 66, 296, 76, 318, 84, 330, 82, 338, 60, 336, 62, 360); s.Rect(48, 260, 5, 3, K, .95); s.Bend(K, .3, 1, 18, 290, 34, 306, 36, 334);
        // a bare branch above, one feather still caught in it
        s.Z = .2; s.Bend(K, .18, 4, -6, 26, 50, 34, 96, 22, 140, 28); s.Bend(K, .18, 2, 60, 32, 84, 48, 104, 50); s.Bend(K, .18, 1.6, 100, 22, 118, 8, 136, 6); s.Bend(K, .18, 1.2, 84, 47, 92, 60, 90, 68); s.Bend(K, .18, 3, 646, 12, 600, 22, 560, 16, 530, 24); s.Bend(K, .18, 1.4, 590, 21, 572, 34, 556, 36);
        // thorns along the lower edge
        for (int q = 0; q < 2; q++) { double Y(double x) => 352 + Math.Sin(x * .03 + q * 2) * 7; var v = new List<double>(); for (double x = -10; x < 660; x += 18) { v.Add(x); v.Add(Y(x)); } s.Bend(K, .2, 1.6, [.. v]); for (int k = 0; k < 40; k++) { double x = k * 17 + q * 8, y = Y(x); s.Poly(K, .24, x - 2.4, y, x + (k % 2 * 6 - 3), y - 8, x + 2.4, y); } }
        s.Edge(0, -1, .3, 0, 1); s.Edge(1, 0, .12, 0, 1); var o = s.Resolve(); Plume.Draw(o, P(91, 66), 96, 30, 7, 20, 2, Nk, Night, Raven, Plum); return o;
    }

    public override PixelCanvas Flash(int i)
    {
        // Two crescents of light close into a ring behind him, and every feather he has flies out of it.
        var o = new PixelCanvas(W, H); Pt c = P(220, 158);
        void Crescent(double r, double thick, double turn, double shift, Rgba edge, Rgba mid, Rgba core) { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { Pt q = (P(x + .5, y + .5) - c).Rotate(-turn); double a = q.Length, b = (q - P(shift, 0)).Length, d = Math.Min(r - a, b - (r - thick)); if (d < 0) continue; o.Px[y * W + x] = d > thick * .3 ? core : d > thick * .14 ? mid : edge; } }
        void Ray(int n, double r0, double r1, double l, double w, int seed, bool light) { for (int k = 0; k < n; k++) { double a = (k + Rnd(k, seed) * .7) * 360 / n; Pt p = c + Dir(a, r0 + (r1 - r0) * Rnd(k, seed + 1)); double z = l * (.7 + Rnd(k, seed + 2) * .6); if (light && k % 3 == 0) Plume.Draw(o, p, a + (Rnd(k, seed + 3) - .5) * 40, z, w * z / l, 24, k, Deep, Violet, Lilac, White, 1.6); else Plume.Draw(o, p, a + (Rnd(k, seed + 3) - .5) * 40, z, w * z / l, 24, k, Nk, Dusk, Plum, Lilac, 1.4); } }
        switch (i)
        {
            case 0: for (int k = 0; k < 28; k++) { double a = k * 360.0 / 28 + Rnd(k, 2) * 6, l = 170 + Rnd(k, 3) * 90; Pt n = Dir(a + 90, 7 + Rnd(k, 4) * 6); o.Poly([c - n, c + Dir(a, l), c + n], k % 2 == 0 ? Violet : Lilac); } o.Ellipse(c, 146, 146, Violet); o.Ellipse(c, 138, 138, Lilac); o.Ellipse(c, 128, 128, White); break;
            case 1: Ray(30, 128, 150, 66, 13, 5, true); Crescent(168, 58, -28, 52, Deep, Violet, White); Crescent(168, 58, 152, 52, Deep, Violet, Lilac); break;
            case 2: Crescent(184, 26, -28, 26, Deep, Violet, Lilac); Crescent(184, 26, 152, 26, Deep, Violet, Violet); Ray(34, 150, 210, 46, 10, 9, true); break;
            default: Ray(26, 150, 270, 28, 7, 14, false); break;
        }
        for (int y = 0; y < H; y++) for (int x = 410; x < W; x++) if (1 - Smooth(410, 476, x) <= PixelCanvas.Bayer(x, y)) o.Px[y * W + x] = Rgba.Clear; return o;
    }
}

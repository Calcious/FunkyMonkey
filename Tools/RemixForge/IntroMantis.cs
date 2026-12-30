using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Mainstream Mantis. A wall of gold records, every one of them somebody else's song. He does not hurry: the tie, the cuffs, a bow of the head, then both claws open. The glasses glint last.</summary>
public sealed class IntroMantis : Intro
{
    static readonly Rgba Nk = Rgba.Hex("14100C"), White = Rgba.Hex("FFFFFF"), Ivory = Rgba.Hex("FFF8E7"), GoldC = Rgba.Hex("FFC83D"), Pale = Rgba.Hex("FFE488"), Deep = Rgba.Hex("B8862B"), Brown = Rgba.Hex("4C300C"), Champ = Rgba.Hex("F5D9A0"), Glass = Rgba.Hex("15151C"), Night = Rgba.Hex("120E16"), Leaf = Rgba.Hex("7BC950"), Moss = Rgba.Hex("2F5D33");

    /// <summary>A gold record: grooves, a sheen in two directions, a label.</summary>
    static Rgba Disc(double u, double v, double rad, double sheen, Ramp r, Rgba label)
    {
        double d = Math.Sqrt(u * u + v * v); if (d > 1) return Rgba.Clear; if (d * rad < 1.4) return Nk; if (d < .36) return d > .32 ? r.Dark : d < .16 && d > .12 ? r.Mid : label;
        double a = Math.Abs(((Math.Atan2(v, u) * 57.29578 - sheen) % 180 + 270) % 180 - 90); if (d > 1 - 1.6 / rad) return a < 34 ? r.Hi : r.Dark; bool groove = (int)(d * rad) % 3 == 0; return a < 9 ? r.Hi : a < 24 ? (groove ? r.Mid : r.Light) : groove ? r.Dark : r.Mid;
    }
    static readonly Ramp Gold = Ramp.Of("4C300C", "B8862B", "FFC83D", "FFE488", "FFFBE0"), GoldFar = Ramp.Of("3A240A", "87601E", "C4942E", "E8BC50", "FFE488");

    /// <summary>His body: colors and proportions of the sprite, two and a half times as large, the head as in his portrait.</summary>
    public sealed class Mogul : Boss
    {
        static readonly Ramp Suit = Ramp.Of("4A4436", "B7BBAA", "E8E2D0", "FFF8E7", "FFFFFF"), SuitFar = Ramp.Of("3A382E", "858C80", "B4B3A3", "D6D0BC", "F0E8D2"), Skin = Ramp.Of("173A20", "3F8A3E", "7BC950", "AEE874", "E2FFAE"), SkinFar = Ramp.Of("12301C", "2F5D33", "4F9440", "78BC54", "AEE874"), Shell = Ramp.Of("10291A", "24492B", "2F5D33", "4F9440", "7BC950"), Dark = Ramp.Of("08080C", "0F0F15", "1E1E28", "3C3C4C", "8A8AA0");
        const double K = 2.45, Up = 1.17 * K;
        public Pt Hip = P(146, 184), FootN = P(126, 304), FootF = P(182, 304), HandN = P(90, 150), HandF = P(220, 150), HeadD = P(0, 0); public double Lean = -4, HeadRot = 0, ClawN = 100, ClawF = 80, CurlN = 1, CurlF = 1, ElbowN = 1, ElbowF = -1, Wind = 0, Feel = 0, Size = 1; public bool Glint;
        public Pt T(double x, double y) => Hip + P(x * K, y < 0 ? y * Up : y * K).Rotate(Lean); Pt[] Ts(params double[] v) => [.. Pts(v).Select(q => T(q.X, q.Y))];
        public Pt Nape => T(2.4, -34) + P(2, -16) + HeadD; public Pt ShN => T(-5.8, -28); public Pt ShF => T(6.6, -28); public Pt Eye1, Eye2, TipN, TipF;

        public void Tails(bool far)
        {
            foreach (var (x, y, d, l) in far ? new[] { (-1.0, -1.0, 116.0, 100.0), (1, 0, 104, 88) } : new[] { (-4.6, -3.0, 126.0, 116.0), (-3.4, -1, 113, 104) })
            {
                Ramp r = far ? SuitFar : Suit; Pt a = T(x, y), b = a + Dir(d + Lean * .4 + Wind * .5, l * .45), c = b + Dir(d - 10 + Wind, l * .55); Pt u = Unit(c - b), n = Norm(u);
                Add(Mat.Cloth, r.Line, t => { t.Ribbon([a, Mix(a, b, .5), b, Mix(b, c, .5), c], 7, 10.5, 11, 8.4, .8).Vol(r, 8, far ? 9 : .62); t.Band(far ? GoldFar.Mid : Gold.Mid, 1, a - n * 6, b - n * 10, Mix(b, c, .5) - n * 7.6, c); t.Bend(r.Dark, a, b, Mix(b, c, .8)); t.Bend(r.Hi, a + n * 4, b + n * 6, Mix(b, c, .7) + n * 4); });
            }
        }
        public void Leg(bool far)
        {
            Ramp r = far ? SuitFar : Suit, s = far ? SkinFar : Skin, gd = far ? GoldFar : Gold; Pt hip = T(far ? 2.8 : -2.8, 0), foot = far ? FootF : FootN; var (kn, an) = Ik(hip, foot + P(-6, -14), 26 * K, 25 * K, -1); foot = an - P(-6, -14); Pt d = Unit(an - kn), n = Norm(d);
            Add(Mat.Skin, s.Line, t => t.Ribbon([Mix(kn, an, .5), Mix(kn, an, .8), an + d * 3], 5, 4.4, 4).Vol(s, 4));
            At(foot); Is = Mat.Gold; Hard(r, 5, -13, 0, -14, -8, -12, -14, -3, -15, 6, -9, 18, -6, 31, -3, 30, 0); Flat(gd.Mid, 15, -8, 34, -5, 34, 1, 14, 1).Line(gd.Hi, 18, -5, 27, -3).Line(gd.Dark, 14, -7, 13, 0).Line(Glass, -13, -1, -5, -1).Line(r.Dark, -4, -1, 12, -1).Bend(r.Dark, -11, -9, -4, -11, 4, -8);
            Pt hem = Mix(kn, an, .66); Add(Mat.Pants, r.Line, t => { t.Ribbon([hip, Mix(hip, kn, .5), kn, Mix(kn, hem, .5), hem], 12.4, 11.6, 8.4, 8.2, 10).Vol(r, 9, far ? 9 : .62); t.Stroke(r.Dark, Mix(hip, kn, .2) - n * 1, kn - n, hem - n); t.Stroke(r.Hi, Mix(hip, kn, .25) + n, kn + n * .6, hem + n); t.Bend(r.Dark, kn - n * 9, kn + d * 3, kn + n * 5 + d * 7); t.Band(gd.Mid, 1.6, hem - n * 14 - d * 3, hem + n * 14 - d * 3); t.Stroke(gd.Dark, hem - n * 14 - d, hem + n * 14 - d); });
        }
        /// <summary>Plates cut like the skirt of a jacket, laced in gold.</summary>
        public void Plates()
        {
            foreach (var (x, far) in new[] { (7.0, true), (1.6, false), (-4.8, false) })
            {
                Ramp r = far ? SuitFar : Suit, gd = far ? GoldFar : Gold; At(T(x, -1), Lean - x * 2.4, K); Is = Mat.Cloth; Hard(r, 6, -3.1, -1, 3.1, -1, 4.6, 9.4, 0, 13, -4.6, 9.4); foreach (double y in new[] { 2.4, 5.6 }) { Line(r.Dark, -4, y + 1, 4, y + 1); Dots(gd.Mid, 2, -2.4, y, -.4, y, 1.6, y); } Band(gd.Mid, .42, -4.3, 8.4, 0, 11.7, 4.3, 8.4); Line(r.Hi, -2.4, 0, -3.2, 7);
            }
        }
        public void Trunk()
        {
            Is = Mat.Cloth; Add(Mat.Cloth, Suit.Line, t =>
            {
                t.Shape(Ts(-3, -34, -8, -30.4, -7.8, -20, -5, -9, -6.4, 1, 6.6, 1, 5.2, -9, 8, -20, 8, -30, 4.4, -34)).Vol(Suit, 13);
                t.Paint(Ts(-1.6, -35.4, 5.8, -35.4, 4.2, -13), Glass); t.Paint(Ts(5, -34.6, 7.6, -27, 6.2, -25, 4.2, -13, 3.8, -20), SuitFar.Light); t.Paint(Ts(-2.4, -34.6, -5.4, -26.6, -3, -25, 3.8, -12.4, .4, -26), Suit.Light);
                t.Band(Gold.Mid, .9, Ts(-5.4, -26.6, -3, -25)); t.Stroke(Gold.Mid, Ts(-3, -25, 3.6, -12.6)); t.Stroke(Gold.Light, Ts(-2.7, -25, 3.9, -12.6)); t.Stroke(Gold.Dark, Ts(-2.4, -34, .4, -26, 3.8, -13)); t.Stroke(Gold.Mid, Ts(7.6, -27, 6.2, -25, 4.4, -12.6)); t.Stroke(Suit.Dark, Ts(-2.8, -34, -5.6, -27));
                foreach (double y in new[] { -11.0, -7.4, -3.8 }) { t.Bend(Suit.Dark, Ts(-8, y, 1, y + 1.2, 8, y)); t.Bend(Suit.Hi, Ts(-8, y + .5, 1, y + 1.7, 8, y + .5)); for (double x = -5; x < 6.4; x += 1.9) t.Dot(T(x, y - 1), Gold.Mid, 2); }
                t.Bend(Suit.Dark, Ts(-6, -24, -5, -17, -3.4, -13)); t.Bend(Suit.Dark, Ts(6.8, -22, 5.6, -14)); t.Dot(T(-5, -22.6), Gold.Light, 3);
            });
            // the belt, its buckle a small record
            Add(Mat.Gold, Gold.Line, t => t.Ribbon(Ts(-6.2, -.6, 0, .6, 6.8, -.6), 3.8, 4.4, 3.8).Vol(Gold, 4)); Pt c = T(1.8, .3); Add(Mat.Gold, Gold.Line, t => t.C.Ellipse(c, 9, 9, (u, v) => Disc(u, v, 9, 40, Gold, Glass)));
            Pt a = T(2.2, -29), b = T(3, -20) + P(Wind * .1, 0), e = T(3.2, -12.4) + P(Wind * .25, 0); Add(Mat.Gold, Gold.Line, t => { t.Shape([a + P(-4, -5), a + P(5, -5), a + P(2.6, 4), a + P(-2, 4)]).Vol(Gold, 3); }); Add(Mat.Gold, Gold.Line, t => { Pt n = Norm(Unit(e - a)); t.Shape([a + P(-1.6, 4), a + P(2.4, 4), b - n * 6, e - n * 7, e + P(0, 9), e + n * 7, b + n * 6]).Vol(Gold, 6); foreach (double q in new[] { .3, .55, .8 }) t.Stroke(Gold.Dark, Mix(a, e, q) + n * 7 - P(0, 3), Mix(a, e, q) - n * 7 + P(0, 3)); });
        }
        public void Record(bool far)
        {
            Pt c = (far ? ShF : ShN) + P(far ? 8 : -7, -6).Rotate(Lean); double rx = far ? 16 : 24, ry = far ? 22 : 25; Add(Mat.Gold, Gold.Line, t => t.C.Ellipse(c, rx, ry, (u, v) => Disc(u, v, ry, -125 + Lean * 2, far ? GoldFar : Gold, far ? Shell.Dark : Moss), Lean));
        }
        public void NeckPart()
        {
            Pt a = T(1.6, -30), e = Nape + P(0, -6); Add(Mat.Skin, Skin.Line, t => { t.Ribbon([a, Mix(a, e, .5) + P(1, 0), e], 9, 6.6, 7.4).Vol(Skin, 6); foreach (double q in new[] { .35, .55, .75 }) { Pt m = Mix(a, e, q); t.Bend(Skin.Dark, m + P(-9, -1), m + P(0, 2), m + P(9, -1)); } });
            Add(Mat.Cloth, SuitFar.Line, t => t.Shape(Ts(3, -30, 4.4, -38, 7.6, -36, 6.6, -30)).Vol(SuitFar, 4)); Add(Mat.Cloth, Suit.Line, t => { t.Shape(Ts(1.2, -28.4, -1.6, -39, -5.6, -36.4, -4.2, -30)).Vol(Suit, 5); t.Band(Gold.Mid, .9, Ts(-5.4, -36.4, -1.6, -38.7)); });
        }
        /// <summary>A scythe hinged at the wrist: curved, toothed on the inside, dipped in gold.</summary>
        void Scythe(Pt h, double deg, double curl, Ramp k, bool far)
        {
            double l = 84 * Size; Pt u = Dir(deg), n = Norm(u) * curl; Pt S(double t, double w) => h + u * (l * t) + n * (Math.Sin(t * Math.PI) * l * .15 - t * t * l * .1 + w); var path = Enumerable.Range(0, 9).Select(i => S(i / 8.0, 0)).ToArray(); if (far) TipF = path[8]; else TipN = path[8];
            for (int i = 0; i < 8; i++) { double t = .2 + i * .085; Pt a = S(t, -6.4 + i * .4), b = S(t + .05, -6.2 + i * .45), c = S(t + .05, -14 + i * .8); Add(Mat.Skin, k.Line, q => q.Shape([a, c, b, S(t + .02, 0)]).Flat(i % 2 == 0 ? k.Light : k.Mid)); }
            Add(Mat.Skin, k.Line, t =>
            {
                t.Ribbon(path, 5.4, 8.6, 9.4, 8, 5, .7).Vol(k, 7); t.Bend(k.Hi, S(.08, 3), S(.4, 5), S(.8, 2)); t.Bend(k.Dark, S(.06, -2), S(.4, -2.4), S(.78, -1));
                t.Tint((x, y, c) => { Pt q = P(x + .5, y + .5) - h; double g = (q.X * u.X + q.Y * u.Y) / l + (PixelCanvas.Bayer(x, y) - .5) * .05; if (g < .7) return c; return c == k.Hi ? Gold.Hi : c == k.Light ? Gold.Light : c == k.Mid ? Gold.Mid : Gold.Dark; });
            });
        }
        public void Arm(bool far)
        {
            Pt s = far ? ShF : ShN; Ramp r = far ? SuitFar : Suit, k = far ? SkinFar : Skin, gd = far ? GoldFar : Gold; var (e, h) = Ik(s, far ? HandF : HandN, 19 * K * Size, 23 * K * Size, far ? ElbowF : ElbowN); Pt u = Unit(h - e), v = Unit(e - s), n = Norm(u), m = Norm(v); double curl = far ? CurlF : CurlN, ang = far ? ClawF : ClawN;
            Scythe(h, ang, curl, k, far);
            Add(Mat.Skin, k.Line, t => { t.Ribbon([e, Mix(e, h, .4), Mix(e, h, .75), h], 8, 10, 8, 6).Vol(k, 7); t.Bend(k.Dark, Mix(e, h, .5), h); });
            foreach (var (q, w) in new[] { (3.0, 2.8), (0, 3), (-3, 2.6) }) { Pt a = h + n * q, b = a + Dir(Ang(e, h) + curl * -28 + q * 4, 9), c = b + Dir(Ang(e, h) + curl * 24, 8); Add(Mat.Skin, k.Line, t => t.Ribbon([a, b, c], w, w, 1.2).Vol(k, 2)); } // three small fingers beside the hinge
            Add(Mat.Metal, Gold.Line, t => t.Disc(h, 5, 5).Vol(gd, 4));
            Add(Mat.Cloth, r.Line, t => { t.Ribbon([s, Mix(s, e, .5), e], 11.4, 11, 9.4).Vol(r, 9, far ? 9 : .62); t.Bend(r.Dark, Mix(s, e, .3) - m * 9, Mix(s, e, .55), Mix(s, e, .8) + m * 5); t.Bend(r.Dark, Mix(s, e, .7) - m * 9, e - v * 2, e + m * 6); });
            Pt z = Mix(e, h, .56); Add(Mat.Cloth, r.Line, t => { t.Disc(e, 9.4, 9.4).Ribbon([e, Mix(e, z, .5), z], 9.4, 10.6, 12).Vol(r, 9, far ? 9 : .62); t.Bend(r.Dark, e - n * 7, e + u * 4, e + n * 7 + u * 2); t.Bend(r.Dark, e + u * 8 - n * 8, z - n * 2); t.Band(gd.Mid, 2.2, z - n * 14 - u * 3, z + n * 14 - u * 3); t.Stroke(gd.Hi, z - n * 14 - u * 4.6, z + n * 14 - u * 4.6); });
        }
        public void HeadPart()
        {
            void Hd() => At(Nape, HeadRot + Lean * .3, 1, P(50, 64)); Hd(); Is = Mat.Skin; double f = Feel;
            Tube(Shell, 3, [3.2, 2.8, 2.2, 1.6, 1], 60, 23, 44, 6 - f * .3, 16, -6 - f * .7, -18, -4 - f, -48, 12 - f); Bend(Skin.Dark, 58, 21, 44, 5 - f * .3, 16, -7 - f * .7, -18, -5 - f); Hd();
            Hard(SkinFar, 5, 44, 68, 56, 68, 53.6, 80, 46.6, 80);
            Hard(Skin, 11, 9, 34, 10, 25, 17, 20, 30, 22, 42, 24, 56, 24, 70, 21, 83, 18, 90, 23, 91, 33, 84, 45, 70, 56, 60, 66, 55, 75, 45, 75, 40, 66, 30, 57, 15, 46);
            Line(Skin.Light, 49, 50, 49, 60).Line(Skin.Hi, 48, 51, 48, 57).Line(Skin.Dark, 37, 59, 44, 70).Line(Skin.Dark, 63, 58, 56, 69).Line(Skin.Light, 19, 22, 34, 24, 48, 26, 62, 24, 80, 20).Line(Skin.Hi, 24, 22, 36, 24).Dots(Skin.Line, 2, 45, 65, 53, 65).Line(Skin.Dark, 47, 72, 53, 72); foreach (var (x, y) in new[] { (44, 27), (52, 27), (30, 53), (70, 51), (26, 51) }) Dots(Skin.Dark, 1, x, y, x + 2, y + 1);
            Line(Skin.Line, 40, 59, 46, 62.4, 53, 62.6, 59, 59.4, 64, 52).Line(Skin.Line, 41, 60, 46, 63.4, 53, 63.4, 59, 60).Line(Skin.Hi, 45, 65, 53, 65.4).Dots(Skin.Line, 2, 64, 51); // the smile: one corner only
            foreach (var v in new[] { new double[] { 8, 28, 42, 29, 42, 40, 36, 49, 22, 48, 11, 41 }, new double[] { 55, 29, 91, 26, 90, 38, 81, 47, 66, 48, 57, 41 } })
            {
                Hard(Dark, 4, v); double x0 = v[0]; if (!Glint) { Band(Rgba.Hex("6E7898"), 1.1, x0 + 8, 45, x0 + 20, 32).Line(Rgba.Hex("454C66"), x0 + 14, 46, x0 + 26, 33).Line(Rgba.Hex("454C66"), x0 + 15, 46, x0 + 27, 33).Dots(White, 2, x0 + 17, 33); continue; }
                Pt o = X(x0, 28), ux = Unit(X(x0 + 10, 28) - o), uy = Norm(ux); var m = new PixelCanvas(W, H); m.Poly(Q(v), White); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (m.Get(x, y).A > 0) { Pt q = P(x, y) - o; double g = q.X * ux.X + q.Y * ux.Y + (q.X * uy.X + q.Y * uy.Y) * .9; C.Px[y * W + x] = g is > 9 and < 25 or > 29 and < 33 ? White : g is > 25 and < 45 ? Ivory : Champ; }
            }
            Hard(Gold, 2.4, 6, 25.4, 42, 26.4, 48, 28, 55, 26.6, 92, 23.4, 92, 28, 56, 31.4, 48, 32.4, 42, 31.4, 7, 30.4); Line(Gold.Hi, 12, 27, 38, 28).Line(Gold.Hi, 60, 28, 86, 25.4); Eye1 = X(24, 35); Eye2 = X(74, 33);
            Is = Mat.Skin; Tube(Shell, 3, [3.6, 3.2, 2.4, 1.8, 1], 40, 23, 24, 8 - f * .4, -4, 2 - f * .8, -34, 8 - f, -58, 28 - f); Bend(Skin.Mid, 38, 21, 23, 6.6 - f * .4, -4, .6 - f * .8, -32, 6 - f); Is = Mat.Gold; Hard(Gold, 2, 29, 9 - f * .3, 33, 14 - f * .3, 30, 17 - f * .3, 26, 12 - f * .3);
        }
        public void All(bool nearOver = true, bool farOver = false)
        {
            Tails(true); if (!farOver) { Arm(true); } Tails(false); Leg(true); Leg(false); Plates(); Trunk(); Record(true); NeckPart(); if (!nearOver) { Arm(false); Record(false); } HeadPart(); if (farOver) Arm(true); if (nearOver) { Arm(false); Record(false); }
        }
    }

    static void Dust(PixelCanvas o, Pt c, int n, double r0, double r1, int seed) { for (int i = 0; i < n; i++) { Pt p = c + Dir(Rnd(i, seed) * 360, r0 + (r1 - r0) * Rnd(i, seed + 1)); if (p.X < 8 || p.X > 311 || p.Y < 8 || p.Y > 296) continue; if (i % 4 == 0) o.Star(p, 3, White, GoldC); else o.Rect((int)p.X, (int)p.Y, i % 3 == 0 ? 2 : 1, i % 3 == 0 ? 2 : 1, i % 2 == 0 ? Pale : GoldC); } }

    public override PixelCanvas Frame(int i)
    {
        var g = new Mogul { Light = Unit(P(-.45, -.9)) }; Action<PixelCanvas> back = null; bool dark = i < 2; Pt star = default;
        switch (i)
        {
            case 0: case 1: // he was here already. Hands folded, as if in prayer; the prayer is a contract.
                g.HeadRot = i == 0 ? 24 : 6; g.HeadD = i == 0 ? P(9, 12) : P(2, 4); g.Hip = P(146, 187); g.HandN = P(166, i == 0 ? 152 : 148); g.ElbowN = 1; g.ClawN = -52; g.CurlN = -1; g.HandF = P(196, 142); g.ElbowF = 1; g.ClawF = -64; g.CurlF = -1; g.Feel = i == 0 ? -14 : -8; g.All(); break;
            case 2: // the light comes on, and first of all the tie
                g.Lean = -6; g.HeadRot = -5; g.HandN = P(116, 146); g.ElbowN = 1; g.ClawN = -44; g.CurlN = -1; g.HandF = P(214, 176); g.ElbowF = -1; g.ClawF = 128; g.CurlF = -1; g.HeadD = P(0, 6); g.Feel = -12; g.Wind = 4; g.All(); star = g.TipN; break;
            case 3: // then the cuffs. There is time. There is always time when one owns the clock.
                g.Lean = -3; g.HeadRot = 9; g.HeadD = P(4, 8); g.HandF = P(236, 112); g.ElbowF = -1; g.ClawF = -100; g.CurlF = -1; g.HandN = P(178, 134); g.ElbowN = 1; g.ClawN = 18; g.CurlN = -1; g.Feel = -12; g.All(); break;
            case 4: // look at them. Every one of them is mine.
                g.Lean = -9; g.HeadRot = -13; g.HeadD = P(-4, 0); g.HandN = P(80, 184); g.ElbowN = 1; g.ClawN = -108; g.CurlN = -1; g.HandF = P(226, 158); g.ElbowF = -1; g.ClawF = -22; g.CurlF = -1; g.Feel = 2; g.Wind = 8; g.All(); break;
            case 5: // a bow, claws shut before the face: the moment before
                g.Hip = P(142, 206); g.Lean = 14; g.HeadRot = 13; g.HeadD = P(4, 8); g.FootN = P(104, 304); g.FootF = P(196, 304); g.HandN = P(134, 184); g.ElbowN = 1; g.ClawN = -28; g.CurlN = -1; g.HandF = P(226, 184); g.ElbowF = -1; g.ClawF = -140; g.CurlF = 1; g.Feel = -8; g.Wind = 22; g.All(true, true); break;
            default: // and open. He is smiling. The glasses come last.
                bool b = i == 7; g.Hip = P(148, 190); g.Lean = -10; g.HeadRot = b ? -7 : -10; g.HeadD = P(b ? -1 : -3, b ? 1 : 0); g.FootN = P(108, 304); g.FootF = P(202, 304); g.Size = 1.08; g.HandN = P(56, b ? 168 : 164); g.ElbowN = 1; g.ClawN = b ? 121 : 118; g.CurlN = 1; g.HandF = P(236, b ? 92 : 88); g.ElbowF = -1; g.ClawF = b ? -58 : -62; g.CurlF = 1; g.Feel = b ? 8 : 16; g.Wind = b ? 12 : 20; g.Glint = b; g.All(); back = o => Dust(o, P(160, 150), 40, 96, 170, 7); break;
        }
        if (dark) { double k = i == 0 ? .16 : .3; g.Grade((x, y, c, m) => c.Mul(k * 1.1, k * .92, k * .9).To(Night, .35)); }
        else g.Grade((x, y, c, m) => c.To(Rgba.Hex("6A3E1A"), Math.Clamp((y - 200) / 110.0, 0, 1) * .16).To(Champ, Math.Clamp((90 - y) / 120.0, 0, 1) * .08));
        g.Rim(-1, 0, dark ? GoldC : White, dark ? 2 : 1); g.Rim(1, 0, dark ? Deep : Pale, 1); g.Rim(0, -1, dark ? Pale : White, 1); g.Ink(Nk); g.Floor(); if (back != null) g.After(back);
        if (i == 2) g.C.Star(star, 8, White, Pale); if (i == 6) { g.C.Star(g.TipN, 7, White, Pale); g.C.Star(g.TipF, 7, White, Pale); }
        if (i == 7) foreach (var (p, r) in new[] { (g.Eye1, 12), (g.Eye2 + P(4, -3), 24) }) { for (int q = 0; q < 4; q++) g.C.Limb(p, p + Dir(q * 90, r), 2.4, .5, Pale); for (int q = 0; q < 4; q++) g.C.Limb(p, p + Dir(q * 90, r * .8), 1.5, .4, White); g.C.Ellipse(p, 3.4, 3.4, White); }
        return g.C;
    }

    // ---------------------------------------------------------------- the office, forty floors up
    static readonly Rgba[] Wall = Stage.Pal("0C0A0C", "1A1412", "2E2218", "4A3620", "6E522E", "9A7640", "C8A05A", "F0CE88"), Stone = Stage.Pal("14100E", "2C241E", "50443A", "80705E", "B4A48C", "DCD0B8", "FFF8E7"), Brass = Stage.Pal("140C06", "3A240A", "6E4A14", "B8862B", "FFC83D", "FFE488", "FFFBE0"), Black = Stage.Pal("060508", "0E0C12", "1A161E", "2E2832", "4E4450", "8A7A70", "F5D9A0"), Green = Stage.Pal("0A160E", "173A20", "2F5D33", "4F9440", "7BC950", "AEE874");
    /// <summary>One gold record in its frame, a small lamp above it.</summary>
    static void Hung(Stage s, double x, double y, double r, double t, int k)
    {
        s.Box(x - r - 6, y - r - 6, 2 * r + 12, 2 * r + 20, Brass, t * .62, .2); s.Rect(x - r - 3, y - r - 3, 2 * r + 6, 2 * r + 14, Black, .16 + t * .12); Vinyl(s, x, y, r, t, -40 - k * 11, k % 3 == 0 ? Green : Black); s.Rect(x - r * .5, y + r + 4, r, 4, Brass, t * .9); s.Rect(x - r * .4, y + r + 5, r * .8, 1, Brass, t * .4); s.Rect(x - 5, y - r - 11, 10, 3, Brass, t * 1.1);
    }
    static void Vinyl(Stage s, double x, double y, double r, double t, double sheen, Rgba[] label) { s.Disc(x, y, r, r, Brass, (u, v) => { double d = Math.Sqrt(u * u + v * v), a = Math.Abs(((Math.Atan2(v, u) * 57.3 - sheen) % 180 + 270) % 180 - 90); return t * ((d > .96 ? .95 : (int)(d * r) % 3 == 0 ? .5 : .66) + (a < 8 ? .42 : a < 24 ? .22 : a > 70 ? -.1 : 0)); }); s.Disc(x, y, r * .34, r * .34, label, (u, v) => { double d = u * u + v * v; return d < .02 ? 0 : d > .8 ? t * .3 : d is > .4 and < .52 ? t * .9 : t * .55; }); }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H) { Z = 1 }; const double cx = 214, cy = 148; double Dim(double x) => 1 - .62 * Smooth(380, 600, x);
        s.Field(0, 0, W, 296, Wall, (x, y) => { double q = x % 80, d = Math.Sqrt(Math.Pow((x - cx) / 330, 2) + Math.Pow((y - cy) / 260, 2)); return (.2 + .42 * Math.Max(0, 1 - d) + (Fbm(x * .05, y * .5, 3) - .5) * .08 + (q < 1.5 ? -.12 : q < 3 ? .1 : 0)) * Dim(x); });
        // the wall of records, row upon row up into the dark; the one behind him is as large as a rose window
        s.Z = .9; int n = 0; for (int row = 0; row < 4; row++) for (int col = 0; col < 11; col++) { double x = -2 + col * 65 + row % 2 * 0, y = 26 + row * 74, d = Math.Sqrt(Math.Pow(x - cx, 2) + Math.Pow((y - cy) * 1.05, 2)); n++; if (d < 158) continue; Hung(s, x, y, 22, (.98 - Math.Max(0, d - 160) / 700) * Dim(x), n); }
        s.Z = .8; s.Disc(cx, cy, 146, 146, Black, (_, _) => .12); for (int k = 0; k < 72; k++) { Pt a = P(cx, cy) + Dir(k * 5, 141); s.Disc(a.X, a.Y, 2.4, 2.4, Brass, (u, v) => k % 2 == 0 ? 1 : .66); } s.Disc(cx, cy, 136, 136, Brass, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .985 ? .3 : .92 - v * .2; }); Vinyl(s, cx, cy, 130, .86, -52, Green); for (int k = 0; k < 32; k++) { Pt a = P(cx, cy) + Dir(k * 11.25, 30), b = P(cx, cy) + Dir(k * 11.25, k % 2 == 0 ? 40 : 36); s.Line(Brass, .9, .8, a.X, a.Y, b.X, b.Y); }
        // two pillars, pale stone with gold rings
        s.Z = .6; foreach (double x in new[] { 34.0, 376 }) { double t = Dim(x); s.Field(x - 13, 0, 26, 296, Stone, (i, y) => { double u = (i + .5 - x) / 13; return (.62 - u * .24 + (Math.Abs(u * 3.5 - Math.Round(u * 3.5)) < .14 ? -.18 : 0)) * t; }); foreach (var (y, h, w) in new[] { (0.0, 10.0, 20.0), (12, 4, 16), (268, 6, 16), (276, 20, 21) }) s.Box(x - w, y, 2 * w, h, Brass, .62 * t, .2); }
        // polished marble that holds the gold
        s.Z = .4; s.Field(0, 294, W, H - 294, Stone, (x, y) => { double d = y - 288, wx = (x - cx) / (d + 24) * 1.7 + 100.5, wz = 190 / (d + 24); int a = (int)Math.Floor(wx), b = (int)Math.Floor(wz); double fx = wx - a, vein = Math.Abs(Fbm(wx * 1.4, wz * 1.8, 6) - .5); if (y < 296) return .95 * Dim(x); double far = Smooth(2, 14, d), t = .5 + ((a + b) % 2 == 0 ? .2 : -.2) * far - (vein < .025 ? .16 : 0) - .3 * Smooth(150, 400, Math.Abs(x - cx)); return t * Dim(x); });
        for (int k = 0; k < 60; k++) { double x = cx - 170 + Rnd(k, 31) * 340, y = 298 + Rnd(k, 32) * 58, l = 6 + Rnd(k, 33) * 30; s.Line(Brass, .6 + Rnd(k, 34) * .35, .5, x, y, x + l, y); }
        var o = s.Resolve(); o.Glow(cx, cy, 240, 210, GoldC, .3); o.Glow(cx, 318, 180, 40, Champ, .5); foreach (var (x, a, b, k) in new[] { (60.0, 96.0, 190.0, .3), (366, 238, 332, .3), (214, 150, 278, .22) }) o.Beam(P(x, -14), P(a, 340), P(b, 340), Champ, k, .7); return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(W, H) { Z = .3 };
        // the edge of his desk: a name plate, a stack of contracts with the pen ready, prizes, champagne
        s.Field(0, 345, W, 15, Black, (x, y) => y < 346 ? .9 : y < 348 ? .34 : .2 + (Fbm(x * .02, y * .5, 5) - .5) * .14); 
        double D(double x) => x > 410 ? .55 : 1; void Prize(double x, double h, int kind) { double t = D(x), y = 345 - h; s.Box(x - 9, 335, 18, 10, Black, .3, .2); s.Rect(x - 6, 339, 12, 3, Brass, .8 * t); s.Line(Brass, .6 * t, 2, x, 334, x, y + 14); if (kind == 0) Vinyl(s, x, y + 6, 13, .95 * t, -40, Black); else { s.Poly(Brass, (i, _) => (.8 - (i - x) * .03) * t, x - 11, y - 4, x + 11, y - 4, x + 7, y + 12, x, y + 18, x - 7, y + 12); s.Line(Brass, .7 * t, 1, x - 11, y, x - 16, y + 3, x - 9, y + 10); s.Line(Brass, .7 * t, 1, x + 11, y, x + 16, y + 3, x + 9, y + 10); s.Rect(x - 11, y - 5, 22, 2, Brass, t); } }
        void Flute(double x, double h) { double t = D(x), y = 345 - h; s.Rect(x - 5, 343, 11, 2, Stone, .8 * t); s.Rect(x, y + 16, 1, h - 17, Stone, .9 * t); s.Poly(Brass, (_, j) => (j < y + 4 ? .4 : .86) * t, x - 4, y, x + 5, y, x + 3.4, y + 14, x, y + 18, x - 2.4, y + 14); s.Rect(x - 3, y + 3, 1, 9, Brass, t); for (int k = 0; k < 4; k++) s.Rect(x - 1 + k % 3, y + 5 + k * 2.4, 1, 1, Stone, 1); }
        Prize(20, 58, 0); Prize(52, 40, 1); Flute(80, 34); Flute(92, 30); Prize(392, 44, 1); Prize(424, 62, 0); Flute(452, 32); Prize(566, 44, 0); Prize(604, 66, 1);
        for (int k = 0; k < 5; k++) s.Box(480 + k % 2 * 2, 342 - k * 2, 58, 3, Stone, .5 - k * .02, .1); s.Poly(Stone, .56, 482, 333, 536, 333, 544, 336, 478, 336); s.Line(Brass, .6, 1.4, 500, 330, 532, 322);
        s.Box(168, 346, 92, 12, Brass, .7, .24); s.Rect(171, 348, 86, 8, Black, .14); foreach (var (x, w) in new[] { (178.0, 8.0), (189, 4), (196, 9), (208, 6), (217, 9), (229, 4), (236, 12) }) s.Rect(x, 350, w, 4, Brass, .9);
        // a heavy curtain at the left edge
        s.Field(0, 0, 26, 345, Stone, (x, y) => { double e = 20 - y * .012 + Math.Sin(y * .016) * 3; if (x > e) return double.NaN; return .16 + .2 * (Math.Sin(x * .95 + Math.Sin(y * .011) * 2) * .5 + .5) + (x > e - 1.4 ? .4 : 0); }); s.Rect(0, 208, 21, 6, Brass, .7);
        s.Edge(0, -1, .22, 0, 1); return s.Resolve();
    }

    public override PixelCanvas Flash(int i)
    {
        // A sun of gold bars out of the great record; his records fly out of the wall like coins; then only gold leaf comes down.
        var o = new PixelCanvas(W, H); Pt c = P(214, 148);
        void Rays(int n, double r0, double r1, double half, double turn, Func<int, Rgba> k) { for (int j = 0; j < n; j++) { double a = turn + j * 360.0 / n, l = r1 * (j % 2 == 0 ? 1 : .72); o.Poly([c + Dir(a - half * .3, r0), c + Dir(a - half, l), c + Dir(a, l + 16), c + Dir(a + half, l), c + Dir(a + half * .3, r0)], k(j)); } }
        void Ring(double r, double th, Rgba k) { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { double d = (P(x + .5, y + .5) - c).Length; if (d < r && d > r - th) o.Px[y * W + x] = k; } }
        void Coins(int n, double r0, double r1, double size, int seed, double fall) { for (int k = 0; k < n; k++) { Pt p = c + Dir(k * 360.0 / n + Rnd(k, seed) * 16, r0 + (r1 - r0) * Rnd(k, seed + 1)) + P(0, fall * Rnd(k, seed + 2)); double z = size * (.6 + Rnd(k, seed + 3) * .7), flat = .3 + .7 * Math.Abs(Math.Cos(k * 1.7 + i)), rot = Rnd(k, seed + 4) * 180; o.Ellipse(p, z + 2, z * flat + 2, Nk, rot); o.Ellipse(p, z, z * flat, (u, v) => Disc(u, v, z, -60 + k * 9, Gold, k % 3 == 0 ? Leaf : Glass), rot); } }
        void Foil(int n, double r0, double r1, int seed, double fall) { for (int k = 0; k < n; k++) { Pt p = c + Dir(Rnd(k, seed) * 360, r0 + (r1 - r0) * Math.Sqrt(Rnd(k, seed + 1))) + P(0, fall * Rnd(k, seed + 2)), u = Dir(Rnd(k, seed + 3) * 360, 2 + Rnd(k, seed + 4) * 4), m = Norm(u) * .6; o.Poly([p - u - m, p + u - m, p + u + m, p - u + m], (k % 5) switch { 0 => White, 1 => Pale, 2 => Deep, 3 => Champ, _ => GoldC }); } }
        switch (i)
        {
            case 0: Rays(32, 60, 300, 4.4, 0, j => (j % 4) switch { 0 => White, 1 => GoldC, 2 => Pale, _ => Deep }); Ring(184, 40, Deep); Ring(178, 34, GoldC); Ring(168, 24, Pale); Ring(158, 158, White); break;
            case 1: Rays(24, 150, 330, 3.2, 6, j => j % 2 == 0 ? GoldC : Champ); Ring(228, 30, Deep); Ring(222, 20, GoldC); Ring(212, 6, White); Coins(16, 150, 235, 19, 5, 0); Foil(60, 130, 260, 11, 0); break;
            case 2: Ring(300, 12, Deep); Ring(296, 5, Pale); Coins(18, 170, 290, 16, 5, 40); Foil(130, 120, 310, 21, 30); break;
            default: Coins(8, 180, 290, 11, 15, 70); Foil(130, 110, 310, 21, 90); break;
        }
        for (int y = 0; y < H; y++) for (int x = 410; x < W; x++) if (1 - Smooth(410, 476, x) <= PixelCanvas.Bayer(x, y)) o.Px[y * W + x] = Rgba.Clear; return o;
    }
}

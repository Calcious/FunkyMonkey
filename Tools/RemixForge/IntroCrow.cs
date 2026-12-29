using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Kurt Crowbain. He would rather not be here. Then one eye finds you, and one wing goes up.</summary>
public sealed class IntroCrow : Intro
{
    static readonly Rgba Nk = Rgba.Hex("0B0C0A"), Soot = Rgba.Hex("14130F"), Fog = Rgba.Hex("8C9690"), Tube = Rgba.Hex("C9D69A"), Rust = Rgba.Hex("B4602D"), Bone = Rgba.Hex("E4DCC4"), Pale = Rgba.Hex("F2F0D8");
    static readonly Ramp Skin = Ramp.Of("2A1618", "74433F", "A8705F", "CC9A82", "E6C2A8"), Hair = Ramp.Of("2A190C", "74502A", "B07C42", "D6A863", "F2DCA0"), Beak = Ramp.Of("1E1A14", "6A5E48", "A89A7A", "D6CBAC", "F2ECD8"), Ruff = Ramp.Of("24221C", "7C7868", "B4AD96", "DAD2BA", "F2ECDA"), Wool = Ramp.Of("14180D", "333C20", "56643A", "7B8850", "A6B074"), WoolFar = Ramp.Of("0E110A", "20271A", "38422A", "4E5B38", "66744A"), Shirt = Ramp.Of("2A2A24", "80806F", "AEAC98", "CFCBB6", "E8E2CC"),
        Denim = Ramp.Of("0E161D", "24384A", "3E5568", "5F7E90", "94B0B8"), DenimFar = Ramp.Of("0A1016", "182632", "2A3C4C", "3E5568", "56707F"), Red = Ramp.Of("1C0A09", "4A1A18", "7E2F2A", "A44A3A", "C87458"), Iron = Ramp.Of("1A0E08", "5E2E18", "9A4E26", "C8743A", "E8A868"), Steel = Ramp.Of("14181A", "4A5150", "7E8883", "B4BCB0", "E4E2D0"), Claw = Ramp.Of("16130E", "554A3A", "857A62", "B0A486", "D8CEB0"), ClawFar = Ramp.Of("100E0A", "38322A", "5A5244", "787060", "948A74"),
        WingN = Ramp.Of("0B0C0A", "1E211E", "343A37", "566059", "87928A"), WingF = Ramp.Of("0A0B09", "171A18", "272C2A", "3C4441", "566059"), PlateR = Ramp.Of("170C07", "4A2616", "7E4122", "AC5E2E", "D89458"), Silver = Ramp.Of("14181A", "555F5C", "87928A", "B2BAAC", "D8DAC8");

    sealed class Crow : Boss
    {
        public const double K = 2.6; public Pt Hip = new(146, 210), HeadD = new(56, -10), FootN = new(112, 301), FootF = new(176, 301), HandN = new(100, 214), HandF = new(196, 214);
        public double Lean = 10, Hunch = 30, Bow = 30, HeadRot = 14, Jaw = 0, EN = 1, EF = -1, Wild = 0, HA = 90, Sway = 0, Drag = 0, TiltN = 0, TiltF = 0, KneeN = -1, KneeF = -1; public int Eye = 1;
        public double NW = 118, NO = 0, NP = 97, NS = 88, FW = 74, FO = 0, FP = 84, FS = 92;
        Boss LowB() => At(Hip, Lean, K); public Pt T(double x, double y) { LowB(); return X(x, y); } Boss UpB() => At(T(1, -13), Lean + Hunch, K); public Pt U(double x, double y) { UpB(); return X(x, y); }
        Pt ShN => U(-9, -10); Pt ShF => U(9, -12); Pt Neck => U(2, -17); Pt Skull => Neck + HeadD;

        public void Wing(bool far, double sc = 1.9)
        {
            double a = far ? FW : NW, o = far ? FO : NO, dp = far ? FP : NP, ds = far ? FS : NS, S = K + (sc - K) * o; Ramp r = far ? WingF : WingN, sil = far ? WingN : Silver; Pt root = far ? U(7, -9) : U(-8, -9), wrist = root + Dir(a, (8 + 27 * o) * S), side = P(far ? 1 : -1, 0);
            void Feather(Pt b, double d, double l, double w, int k, bool pale) => Add(Mat.Fur, r.Line, t =>
            {
                Pt u = Dir(d), n = Dir(d + 90); double bend = (k % 3 - 1) * 1.6 * S; Pt F(double s, double c) => b + u * (l * s * S) + n * (c * w * S + bend * s * s * 2);
                t.Shape([F(0, -.5), F(.3, -.95), F(.52, -1), F(.55, -.6), F(.6, -1), F(.7, -1), F(.86, -.62), F(1, .1), F(.93, .3), F(.9, .75), F(.87, .1), F(.8, .95), F(.62, 1), F(.58, .4), F(.5, 1), F(.36, 1), F(.33, .5), F(.25, .9), F(0, .5)]).Vol(r, 6);
                if (pale) { t.Paint([F(.08, -1.1), F(.64, -1.1), F(.7, -.3), F(.67, .4), F(.62, 1.1), F(.08, 1.1)], sil.Mid); t.Band(sil.Light, 1.4, F(.12, -.62), F(.6, -.7)); t.Paint([F(.12, .5), F(.6, .55), F(.6, 1.1), F(.12, 1.1)], sil.Dark); }
                for (int q = 0; q < 8; q++) { double s = .16 + q * .1; t.Stroke(pale && s < .66 ? sil.Dark : r.Dark, F(s, 0), F(s + .09, .9)); if (q % 2 == 0) t.Stroke(pale && s < .66 ? sil.Hi : r.Light, F(s, -.1), F(s + .08, -.9)); }
                t.Band(r.Line, .9, F(.06, 0), F(.94, 0)); t.Stroke(pale ? sil.Hi : r.Light, F(.06, 0), F(.94, 0));
            });
            for (int i = 6; i >= 0; i--) { double u = i / 6.0; Pt b = Mix(wrist, root, .12 + u * .88) + side * ((1 - o) * (8 - i * 2.3) * S); Feather(b, ds + (dp - ds) * (1 - u) * .3 * o + ((i * 5) % 7 - 3) * (1 + o * 1.4), 33 - i * .8 + (1 - o) * 12 - i % 3 * 2, 3.5 + o * 1.6, i, o > .45); }
            for (int i = 5; i >= 0; i--) { if (!far && i == 3 && o > .5) continue; double u = i / 5.0; Feather(wrist + side * ((1 - o) * (10 - i * 2.9) * S) + Dir(a, -2 * i * o * S), dp + (ds - dp) * u * (.35 + .5 * o), 42 + 5 * o - Math.Abs(i - 1.5) * 2.2 + (1 - o) * (4 - i), 3.1 + o * 1.6, i + 1, o > .45); }
            for (int q = 0; q < 3; q++) for (int i = 6 - q % 2; i >= 0; i--)
            {
                Pt b = Mix(wrist, root, (i + q % 2 * .5) / 6.0) + side * ((1 - o) * (4.5 - i * 1.4) * S); double d = ds + (dp - ds) * .25 * o + (i % 2 * 9 - 4), l = (new[] { 18, 12, 6 }[q] + i % 3) * S, w = 3 * S; Pt u = Dir(d), n = Dir(d + 90);
                Add(Mat.Fur, r.Line, t => { t.Shape([b - n * w - u * 5, b + u * l * .7 - n * w, b + u * l - n * w * .3, b + u * l * .8 + n * w * .1, b + u * l * .96 + n * w * .5, b + u * l * .6 + n * w, b + n * w - u * 5]).Vol(r, 4); t.Stroke(r.Dark, b, b + u * l * .85); t.Dot(b + u * (l - 5), r.Hi, 2); });
            }
            if (o > .25) Add(Mat.Fur, r.Line, t => { t.Ribbon([root, Mix(root, wrist, .5) - Dir(ds, 2 * o * S), wrist, wrist + Dir(a + (dp - a) * .4, 9 * S)], 4.4 * S, 3.8 * S, 3.6 * S, 1.2).Vol(r, 7); for (int i = 0; i < 8; i++) { Pt m = Mix(root, wrist, i / 7.0); t.Bend(r.Hi, m - Dir(ds, 3 * S), m + Dir(a + 60, 1.4 * S), m + Dir(ds, 2 * S)); } });
        }

        void Foot(Pt at, double rot, bool far)
        {
            Ramp r = far ? ClawFar : Claw; Is = Mat.Skin; At(at, rot, K);
            void Toe(double w, params double[] v) { Tube(r, 5, [w, w * .95, .5], v); Line(Nk, (v[2] + v[4]) / 2, (v[3] + v[5]) / 2 + .5, v[4], v[5]); Line(r.Line, v[2] - .6, v[3] - 1.6, v[2], v[3] + 1.4); }
            Toe(1.9, -1, -3, -5, -2.6, -9, 1); Toe(2.4, 0, -3, 8, -4, 14, 1); Toe(2.4, 0, -3, 4, -2.4, 9, 1); Tube(r, 5, [2.5, 2.4, 3], -1, -13, 0, -7, 0, -2); Line(r.Dark, -3, -8, 2, -7).Line(r.Dark, -3, -5, 3, -4.6);
        }
        public void Leg(bool far)
        {
            Ramp r = far ? DenimFar : Denim; Pt hip = T(far ? 5 : -4, -1), foot = far ? FootF : FootN; double rot = far ? TiltF : TiltN; Foot(foot, rot, far); var (k, a) = Ik(hip, foot + new Pt(-1 * K, -8 * K).Rotate(rot), 17.5 * K, 17.5 * K, far ? KneeF : KneeN); Pt u = Unit(a - k), n = Norm(u), dr = P(-Drag * .7 * K, 0);
            Add(Mat.Pants, r.Line, t =>
            {
                t.Ribbon([hip, k, a - u * 5 + dr * .6], 7.7 * K, 8.2 * K, 9.6 * K); for (int i = 0; i < 9; i++) { double s = -8.6 + i * 2.15, l = 2 + Rnd(i, far ? 4 : 3) * 5; t.Shape([a + n * ((s - 1.4) * K) - u * 8 + dr * .6, a + n * (s * K) + u * (l * K) + dr, a + n * ((s + 1.4) * K) - u * 8 + dr * .6]); }
                t.Vol(r, 15, far ? 9 : .66); foreach (double s in new[] { -5.0, -2.4, 2.6, 5.4 }) t.Bend(r.Dark, Mix(hip, k, .3) + n * (s * K * .8), k + n * (s * K), a + n * (s * 1.2 * K) + dr); foreach (double s in new[] { -.6, 4 }) t.Bend(r.Light, k + n * (s * K), a + n * (s * K) + dr * .7); Pt sd = n * (7 * K); t.Bend(r.Line, Mix(hip, k, .4) + sd, k + sd, a + sd + dr); for (int i = 0; i < 8; i++) t.Dot(Mix(k, a, i / 8.0) + n * (6.2 * K), Iron.Light);
                for (int i = 0; i < 8; i++) { Pt q = a + n * ((-7 + i * 2) * K) + dr; t.Stroke(i % 2 == 0 ? Fog : r.Light, q - u * 3, q + u * 7); }
                if (!far) { t.Paint([k - n * 15 - P(0, 6), k - n * 2 - P(0, 10), k + n * 8 - P(0, 4), k + n * 4 + P(0, 7), k - n * 12 + P(0, 9)], Skin.Dark); t.Paint([k - n * 11 - P(0, 1), k + n * 1 - P(0, 5), k + n * 2 + P(0, 4), k - n * 9 + P(0, 5)], Skin.Mid); for (int i = 0; i < 5; i++) { Pt q = P(0, -7 + i * 3.6); t.Stroke(i % 2 == 0 ? Bone : Fog, k - n * 15 + q, k + n * 8 + q + P(0, 1)); } }
            });
        }
        void Plaid(Part t) { int ox = (int)Hip.X, oy = (int)Hip.Y; t.Tint((x, y, c) => { int i = ((x - ox + (y - oy) / 5) % 15 + 15) % 15, j = ((y - oy) % 15 + 15) % 15; bool v = i < 5, h = j < 5; bool lit = c == Red.Light || c == Red.Hi, dk = c == Red.Dark; if (v && h) return Red.Line; if (v || h) return dk ? Red.Dark.To(Red.Line, .5) : Red.Dark; if (i == 9 || j == 9) return dk ? Red.Mid : Red.Hi; return dk ? Red.Dark : lit ? Red.Light : Red.Mid; }); }
        public void FlapBack() { double s = -Drag * K; Add(Mat.Cloth, Red.Line, t => { t.Shape([T(-9, -5), T(8, -5), T(6, 3) + P(s * .6, 32), T(1, 3) + P(s, 56), T(-3, 3) + P(s, 42), T(-8, 3) + P(s * 1.2, 58), T(-13, 3) + P(s * 1.2, 38)]).Vol(Red, 9); Plaid(t); }); }
        public void Waist()
        {
            double s = -Drag * .8; Add(Mat.Cloth, Red.Line, t => { t.Shape([T(-11, -6), T(0, -4.5), T(11, -6), T(11.5, .6), T(0, 2.6), T(-11.5, .6)]).Vol(Red, 7); Plaid(t); }); Pt k = T(6, -2);
            foreach (var (dx, len) in new[] { (6.0, 17.0), (-2.0, 22.0) }) Add(Mat.Cloth, Red.Line, t => { Pt e = k + P((dx + s) * K, len * K); t.Ribbon([k, k + P((dx * .6 + s * .4) * K, len * .5 * K), e], 2.2 * K, 3 * K, 3.8 * K).Vol(Red, 6); Plaid(t); t.Band(Red.Line, 1, e - P(12, 1), e + P(12, -2)); });
            Add(Mat.Cloth, Red.Line, t => { t.Disc(k, 3.6 * K, 3 * K).Vol(Red, 5); t.Stroke(Red.Dark, k - P(5, 4), k + P(4, 5)); });
        }
        public void Torso()
        {
            Add(Mat.Skin, Shirt.Line, t => { t.Shape([T(-6, 0), T(-6, -14), U(-6, -14), U(6, -17), U(12, -10), U(12, -1), T(11, -9), T(9.5, 0)]).Vol(Shirt, 14, 9); foreach (double q in new[] { 0, 1.0 }) t.Band(q == 0 ? Red.Light : Red.Mid, 1.2, U(-4, -5 + q * 1.4), U(4, -5 + q * 1.6), U(12, -6 + q * 1.4)); t.Paint([T(4, -10), T(9, -13), T(7, -8), T(9, -6), T(5, -6)], Skin.Dark); t.Bend(Shirt.Dark, T(2, -12), T(5, -5), T(9, -3)); t.Bend(Shirt.Dark, U(3, -12), T(7, -11), T(10, -9)); });
            double s = -Drag * .6 * K; Add(Mat.Cloth, WoolFar.Line, t => { t.Shape([U(9, -14), U(13, -9), U(14, 0), T(13, -8), T(12.5, 3) + P(s, 5), T(9, 4) + P(s, 5), T(9, -8), U(9, -2)]).Vol(WoolFar, 7, 9); });
            Add(Mat.Cloth, Wool.Line, t =>
            {
                double d = 8 * K; t.Shape([U(-9, -14), U(-2, -17.5), U(4, -16.5), U(3.5, -6), T(2, -14), T(1, -4), T(2, 1) + P(s, d), T(0, 2) + P(s, d - 9), T(-2, 2) + P(s, d - 4), T(-6, 2) + P(s * 1.2, d), T(-11.5, 2) + P(s * 1.2, d - 3), T(-11, -8), U(-14, -4), U(-13, -10)]).Vol(Wool, 15);
                for (int i = 0; i < 7; i++) { Pt a = U(-11 + i * 2, -12 + i % 2 * 2), b = T(-9.5 + i * 1.6, -9), c = T(-10 + i * 1.7, 1) + P(s, d - 5); t.Bend(Wool.Dark, a, b, c); for (int q = 0; q < 9; q++) t.Dot(Mix(b, c, q / 9.0) + P(1, 0), Wool.Light, 1); }
                t.Band(Wool.Dark, 1.6, U(3, -15), U(2.6, -6), T(.8, -13), T(.2, -4), T(1, 1) + P(s, d - 3)); t.Bend(Wool.Hi, U(2.2, -15), U(1.8, -6), T(0, -13), T(-.6, -4), T(.2, 1) + P(s, d - 3)); t.Paint([T(-7.6, -5), T(-4, -6.4), T(-4.5, -2.6), T(-6.6, -3)], Shirt.Dark); t.Paint([T(-9, 5) + P(s, 0), T(-6.4, 4) + P(s, 0), T(-7, 7) + P(s, 0)], Denim.Dark);
            });
            foreach (Pt b in new[] { U(1.4, -8), T(-1.4, -9), T(-1.6, -2.4) }) Add(Mat.Gold, Wool.Line, t => t.Disc(b, 3.4, 3.4).Vol(Iron, 3));
            Add(Mat.Cloth, Red.Line, t => { t.Ribbon([U(-7, -16), U(4, -7), T(9, -7)], 2.2 * K, 2.4 * K, 2 * K).Vol(Red, 4); Plaid(t); });
        }

        public void Arm(bool far, int hand = 0)
        {
            Pt s = far ? ShF : ShN; Ramp r = far ? WoolFar : Wool; var (e, h) = Ik(s, far ? HandF : HandN, 16 * K, 16 * K, far ? EF : EN); Pt u = Unit(h - e), n = Norm(u); double dr = Drag * .4 * K; if (hand >= 0) Hand(h, Ang(e, h), far, hand);
            Add(Mat.Cloth, r.Line, t =>
            {
                t.Ribbon([s, Mix(s, e, .5), e], 5.8 * K, 5.6 * K, 5.2 * K); Pt c = h - u * (3.4 * K); t.Ribbon([e, Mix(e, h, .4), c], 5.2 * K, 5.2 * K, 5 * K); t.Shape([Mix(e, h, .35) + P(0, 3), c + u * 2, c + P(-1.5 * K - dr, 8 * K), c + P(-4 * K - dr, 4.4 * K), c + P(-6 * K - dr, 7 * K), Mix(e, h, .3) + P(-5, 10)]); t.Vol(r, 11);
                foreach (double q in new[] { -4.4, -2, .4, 2.8 }) { Pt nn = Norm(Unit(e - s)); t.Bend(r.Dark, Mix(s, e, .3) + nn * (q * K), e + (nn + n) * (q * .5 * K), c + n * (q * K)); } t.Band(r.Dark, 1.6, c - n * 14, c + n * 14); for (int i = -5; i < 6; i++) t.Stroke(r.Light, c + n * (i * 2.6) - u * 2, c + n * (i * 2.6) + u * 2);
                if (!far) { t.Paint([e + P(-8, -6), e + P(4, -8), e + P(7, 4), e + P(-3, 8)], Shirt.Mid); t.Stroke(Shirt.Dark, e + P(-6, -2), e + P(5, 1)); }
            });
        }
        public void Hand(Pt h, double a, bool far, int kind)
        {
            Ramp r = far && kind == 0 ? ClawFar : Claw; Is = Mat.Skin; At(h, a, K); if (kind == 1) foreach (var (d, l) in new[] { (-48.0, 9.0), (-16.0, 13.0), (12.0, 13.0), (50.0, 9) }) { Pt q = Dir(d, 1.5), m = Dir(d, l * .6), c = Dir(d + 12, l); Tube(r, 4, [1.8, 1.7, .4], q.X, q.Y, m.X, m.Y, c.X, c.Y); Line(Nk, (m.X + c.X) / 2, (m.Y + c.Y) / 2, c.X, c.Y); Line(r.Line, m.X - 1, m.Y - 1, m.X + 1, m.Y + 1); }
            Ball(r, 7, 0, 0, 4.4, 4); if (kind == 0) for (int i = 0; i < 4; i++) Tube(r, 4, [1.4, 1.3], 1.4, -3.6 + i * 2.3, 4.6, -2.8 + i * 1.9);
        }
        public void Plate()
        {
            var (e, _) = Ik(ShN, HandN, 16 * K, 16 * K, EN); double tilt = Math.Clamp(Ang(ShN, e) - 90, -80, 80) * .5 + (Lean + Hunch) * .15; Is = Mat.Metal;
            for (int i = 2; i >= 0; i--) { At(ShN, tilt, K); double y = -4 + i * 4.6, w = 8 + i; double z = i == 0 ? 1 : 0, zz = i == 0 ? 4.8 : 1; Hard(PlateR, 8, -w, y - z, -w * .5, y - zz, w * .5, y - zz, w, y - z, w + .6, y + 4.6, i == 1 ? 3 : 1, y + 5.8, i == 1 ? 1 : -1, y + 4.8, -w - .6, y + 5); Flat(PlateR.Line, w * .3, y + 5.6, w * .5, y + 2.6, w * .62, y + 5.4); foreach (var (q, c) in new[] { (-.7, Steel.Mid), (-.2, Iron.Hi), (.5, Steel.Dark) }) Line(c, w * q, y + 1, w * q + 3, y + .6); Line(Iron.Line, -w, y + 3.6, w, y + 3.2); foreach (double q in new[] { -4.0, 4 }) Band(Hair.Mid, .5, q, y + 2.4, q, y + 5); Dots(Iron.Line, 2, -w * .8, y + 1.6, w * .8, y + 1.4); Dots(PlateR.Hi, 2, -w * .4, y - .4, w * .1, y - .8); }
        }
        public void RuffPart(bool back)
        {
            double tilt = (Lean + Hunch) * .5; Pt c = Neck + P(-2, 5); Is = Mat.Skin; At(c, tilt, K * 1.05); if (back) { Hard(Ruff, 8, -13, 2, -16, -4, -10, -3, -9, -9, -4, -5, 1, -10, 4, -4.6, 10, -7, 11, 0, 6, 5, -8, 5); return; }
            for (int q = 0; q < 3; q++) for (int i = 0; i < 7 - q; i++) { double x = -12 + i * 3.8 + q * 1.8, l = 13 - q * 3.4 - Math.Abs(x) * .22 + i % 2 * 2.4; Hard(Ruff, 5, x - 2.6, -1.5, x + 2.6, -1.5, x + 2.4 + x * .16, l * .55, x + 1 + x * .24, l * .6, x + x * .28, l, x - 1 + x * .2, l * .66, x - 2.4 + x * .16, l * .7); Line(Ruff.Dark, x, 1, x + x * .22, l * .8); }
        }
        const double S = 1.3; Boss Hd() => At(Skull, HeadRot, S, new(48, 52)); Pt HP(double x, double y) { Hd(); return X(36 + (x - 6.5) * 1.66, 20 + (y - 9.5) * 1.72); }
        static readonly (double x, double y, double o, double l, double w)[] BackHair = [ (8.5, 24, 172, 17, 2.3), (7.4, 21, 178, 20, 2.4), (7, 18, 188, 22, 2.6), (8, 14, 205, 25, 2.8), (9, 12.4, 216, 21, 2.4), (11, 11, 228, 27, 2.7) ], FrontHair = [ (10, 11.6, 222, 28, 2.1), (12, 10.5, 240, 24, 2.3), (14, 10, 250, 27, 2.2), (16, 9.5, 262, 24, 2.0), (18, 9.5, 288, 14, 2.1), (21, 10.6, 316, 19, 1.9), (15.5, 10, 300, 10, 2.0) ];
        void Strand((double x, double y, double o, double l, double w) s, int i, bool face)
        {
            Pt root = HP(s.x, s.y); double o = s.o + HeadRot; Pt outw = Dir(o); double hang = HA + Sway * (.6 + i % 3 * .35) + (face ? (i - 2) * -4 : (i - 1) * -3), w = Wild; Pt dir = Dir(hang), wd = Dir(o + Sway * 2 + (i % 2 == 0 ? 12 : -14)); Pt d = Unit(P(dir.X * (1 - w) + wd.X * w, dir.Y * (1 - w) + wd.Y * w));
            double len = s.l * K * (1 + w * (-.12 + i * 3 % 4 * .12)), wd2 = s.w * K * (1 - w * .3); Pt side = Norm(d) * ((i % 2 == 0 ? -1 : 1) * len * (.05 + w * .12)), a = root + outw * ((2.2 + 3 * w) * K), m = a + (outw * .35 + d * .75) * (len * .45) + side, e = m + d * (len * .6) - side * .6 + P(0, w * 8);
            Add(Mat.Fur, Hair.Line, t => { t.Ribbon([root - outw * 3, a, m, e], wd2 * .8, wd2 * 1.1, wd2 * .9, .5).Vol(Hair, 5); Pt q = Norm(d) * (wd2 * .5); t.Bend(Hair.Dark, a + q, m + q, Mix(m, e, .8)); t.Bend(Hair.Light, a - q, m - q, Mix(m, e, .7)); t.Bend(i % 2 == 0 ? Hair.Hi : Hair.Dark, a, m, Mix(m, e, .5)); });
        }
        public void Head()
        {
            Pt nk = Neck, hd = HP(12, 22), d = hd - nk, n = Unit(P(d.Y, -d.X)), m1 = nk + d * .3 + n * Bow, m2 = nk + d * .74 + n * (Bow * .72);
            Add(Mat.Fur, Skin.Line, t => { Pt[] path = [nk - d * .08, m1, m2, hd]; t.Ribbon(path, 6.4 * K, 5.2 * K, 4.8 * K, 5.4 * K).Vol(Skin, 11); var c = Curve(path, 10); for (int i = 3; i < c.Count - 3; i += 3) { Pt u = Unit(c[i + 1] - c[i - 1]), k = Norm(u); t.Bend(Skin.Dark, c[i] - k * 12, c[i] + u * 3, c[i] + k * 13); t.Bend(Skin.Light, c[i] - k * 11 + u * 2, c[i] + u * 5, c[i] + k * 4 + u * 3); } });
            for (int i = 0; i < BackHair.Length; i++) Strand(BackHair[i], i, false);
            // jaw, skull, hooked beak
            Hd(); double op = Jaw * 26, up = -Jaw * 8; Pt hinge = P(60, 49); double[] R(double g, params double[] v) { var o = new double[v.Length]; for (int i = 0; i < v.Length; i += 2) { Pt q = hinge + (P(v[i], v[i + 1]) - hinge).Rotate(g); o[i] = q.X; o[i + 1] = q.Y; } return o; }
            Is = Mat.Skin; if (Jaw > .1) { Hard(Ramp.Of("1A0608", "2A0C0E", "3A1214", "4A181A", "5A2022"), 9, [58, 44, .. R(up, 80, 50), .. R(op, 78, 52), 58, 56]); Line(Rgba.Hex("9A4440"), [60, 51, .. R(op, 74, 50.6)]).Band(Rgba.Hex("9A4440"), 1, [60, 51.4, .. R(op, 72, 51)]); }
            Hard(Beak, 5, R(op, 57, 50, 77, 50, 81, 53, 75, 57, 58, 58)); Is = Mat.Fur; Soft(Skin, 11, 36, 42, 38, 27, 49, 19, 62, 19, 71, 27, 73, 40, 67, 51, 54, 57, 42, 53); Bend(Skin.Dark, 45, 49, 52, 53, 61, 51).Bend(Skin.Dark, 41, 42, 44, 47, 48, 49).Bend(Skin.Light, 47, 46, 53, 49, 60, 47).Bend(Skin.Dark, 56, 24, 62, 26, 68, 30);
            Is = Mat.Skin; Soft(Beak, 9, R(up, 63, 34, 74, 30, 87, 35, 94, 46, 93, 62, 89, 65, 86, 54, 77, 49, 64, 49)); Bend(Beak.Dark, R(up, 66, 45, 77, 45, 87, 51)); Bend(Beak.Dark, R(up, 72, 31, 74, 38, 72, 45)); Bend(Beak.Hi, R(up, 75, 33, 86, 37, 91, 46)); Flat(Nk, R(up, 77, 38, 82, 39.4, 81, 42, 77, 41)); Line(Beak.Line, R(up, 88, 57, 91, 60));
            // the one tired eye
            Spot(Skin.Dark, 58, 36.4, 7.6, 7).Spot(Skin.Line, 58, 37, 6, 5);
            if (Eye == 0) Bend(Nk, 51, 37, 57, 40, 64, 37).Bend(Skin.Mid, 51, 34, 57, 33, 64, 35);
            else if (Eye == 1) { Flat(Bone, 52, 37.4, 63, 36.6, 62, 41, 54, 41.4); Spot(Rgba.Hex("4E7A5E"), 59, 38.6, 2.6, 2.4).Spot(Nk, 59.4, 38.4, 1.2, 1.4).Dots(Pale, 2, 60, 37.2); Flat(Skin.Mid, 50, 32, 64, 32, 65, 36.6, 51, 37.6); Line(Nk, 51, 37.6, 64, 36.6); Bend(Skin.Light, 52, 34, 58, 33, 64, 34); }
            else { Spot(Bone, 58, 37, 5.6, 5).Spot(Rgba.Hex("4E7A5E"), 60, 37, 2.8, 3).Spot(Nk, 60.4, 37, 1.3, 1.6).Dots(Pale, 2, 61, 35.4); Flat(Skin.Dark, 50, 29, 66, 32, 65, 35.4, 58, 33.4, 51, 34); Line(Nk, 51, 34, 58, 33, 66, 35.6).Bend(Rgba.Hex("9A4440"), 53, 38, 55, 38.6, 57, 38); }
            Bend(Skin.Line, 52, 44, 57, 45.6, 63, 43).Bend(Skin.Dark, 53, 46.4, 58, 47.4, 63, 45.6);
            for (int i = 0; i < FrontHair.Length; i++) Strand(FrontHair[i], i, true);
        }

        /// <summary>The guitar-blade: rusted body left, chipped blade right. Origin is the grip.</summary>
        public void Guitar(Pt at, double d, double s = 2.1)
        {
            At(at, d, s); Is = Mat.Metal; foreach (var (x, y) in new[] { (47.0, -6.4), (53, -6.4), (44, 6.4), (56, 5.8) }) Ball(Beak, 3, x, y, 1.8, 1.8);
            Hard(Steel, 6, 0, -4, 12, -4.4, 13.5, -2.6, 15, -4.4, 25, -4.6, 26, -3.6, 27.4, -4.6, 33, -4.6, 34.5, -3, 36, -4.6, 56, -4.2, 68, 1.6, 58, 4.2, 45, 4.6, 43.5, 2.4, 41, 4.6, 27, 4.6, 25.6, 3, 24, 4.6, 0, 4.2); Line(Steel.Hi, 2, 3.4, 24, 3.7, 41, 3.8, 58, 3.4, 67, 1.6);
            foreach (var (x, y, w) in new[] { (6.0, -4.0, 4.0), (18, 1, 3), (22, -4, 5), (31, 2, 4), (38, -4, 3), (49, 1, 5), (11, 2, 3), (55, -3, 2) }) Flat(Iron.Mid, x, y, x + w, y - .2, x + w - .6, y + 1.4, x + 1, y + 1.8).Line(Iron.Dark, x + .6, y + 1.8, x + w - .6, y + 1.5); for (int x = 5; x < 50; x += 5) Line(Steel.Dark, x, -3.6, x, 3).Line(Steel.Light, x + .5, -3.6, x + .5, 3);
            foreach (var (y, e) in new[] { (-1.8, 55.0), (-.4, 54), (1.0, 51) }) Line(y < 0 ? Bone : Shirt.Dark, -2, y, e, y); Add(Mat.Glow, default, t => t.Free(Bone, [.. Curve(Q(51, 1, 54, 6, 59, 6, 60, 11))]));
            Is = Mat.Cloth; Soft(Iron, 10, -25, 0, -24, -8, -17, -11, -11, -8.6, -7, -8, 1, -13.4, 6, -11.4, 1, -5, 3, 0, 1, 5, 8, 10.4, 4, 13.4, -4, 10.5, -9, 9, -15, 12.5, -22, 9.5); Flat(Iron.Light, -23, -3, -19, -9, -15, -8, -20, 0).Flat(Iron.Dark, -13, 8, -17, 11, -21, 6, -17, 5).Flat(Steel.Mid, -2, -10, 3, -11.6, 0, -7).Flat(Steel.Light, -1, -9.6, 2, -10.8, 0, -8); foreach (var (x, y) in new[] { (-22.0, 3.0), (-9, -7), (-18, 8), (4, 11), (-13, -9) }) Dots(Iron.Line, 2, x, y);
            Flat(Shirt.Mid, -14, 2, 2, 2, 3, 8, -4, 8, -12, 7).Line(Shirt.Dark, -8, 3, -6, 5, -5, 8).Line(Shirt.Light, -13, 2.6, 1, 2.6); foreach (double x in new[] { -13.0, -6 }) Flat(Nk, x, -4, x + 3.4, -4, x + 3.4, 4, x, 4).Band(Steel.Light, .5, x + 1.6, -3, x + 1.6, 3); Flat(Steel.Dark, -20, -3.4, -17, -3.4, -17, 3.4, -20, 3.4).Line(Steel.Light, -19, -3, -19, 3); foreach (double y in new[] { -1.8, -.4, 1.0 }) Line(y < 0 ? Bone : Shirt.Dark, -19, y, 0, y); Ball(Beak, 2, -15, 7.6, 1.3, 1.3).Ball(Beak, 2, -10.6, 8, 1.3, 1.3);
        }
    }

    public override PixelCanvas Frame(int i)
    {
        var g = new Crow { Light = Unit(P(.35, -.85)) }; Action<PixelCanvas> fx = null; Pt sw; double sd;
        // everything hangs: the usual order, wings as a coat, blade dragged behind
        void Slouch() { g.Wing(true); g.Wing(false); g.Guitar(sw, sd); g.FlapBack(); g.Arm(true); g.Leg(true); g.Leg(false); g.Torso(); g.Waist(); g.RuffPart(true); g.Head(); g.RuffPart(false); g.Arm(false); g.Plate(); }
        switch (i)
        {
            case 0: // he comes in the way he comes into every room
                g.Hip = P(126, 214); g.Lean = 16; g.Hunch = 38; g.HeadD = P(46, 12); g.HeadRot = 30; g.Bow = 30; g.Eye = 0; g.FootN = P(82, 298); g.TiltN = 24; g.FootF = P(164, 301); g.HandN = P(90, 212); g.HandF = P(170, 224); g.Drag = 3; g.Sway = 8; g.NO = 0; sw = P(92, 214); sd = 126; Slouch(); break;
            case 1:
                g.Hip = P(132, 212); g.Lean = 14; g.Hunch = 36; g.HeadD = P(50, 6); g.HeadRot = 26; g.Bow = 30; g.Eye = 0; g.FootN = P(134, 299); g.FootF = P(122, 299); g.TiltF = 16; g.HandN = P(92, 214); g.HandF = P(178, 220); g.Drag = 1; g.Sway = -6; sw = P(93, 216); sd = 132; Slouch(); break;
            case 2: // stops. sinks a little further
                g.Hip = P(148, 216); g.Lean = 14; g.Hunch = 40; g.HeadD = P(48, 18); g.HeadRot = 40; g.Bow = 32; g.Eye = 0; g.FootN = P(116, 301); g.FootF = P(174, 301); g.HandN = P(106, 222); g.HandF = P(192, 230); g.Sway = 3; sw = P(106, 224); sd = 136; Slouch(); break;
            case 3: // one eye through the hair
                g.Hip = P(148, 212); g.Lean = 12; g.Hunch = 32; g.HeadD = P(56, -6); g.HeadRot = 8; g.Bow = 32; g.Eye = 1; g.FootN = P(114, 301); g.FootF = P(178, 301); g.HandN = P(104, 216); g.HandF = P(198, 222); g.Sway = -4; sw = P(104, 218); sd = 136; Slouch(); break;
            case 4: // the wing starts to come up, he changes hands
                g.Hip = P(148, 210); g.Lean = 8; g.Hunch = 24; g.HeadD = P(48, -26); g.HeadRot = 4; g.Bow = 24; g.Eye = 1; g.FootN = P(110, 301); g.FootF = P(184, 301); g.HandN = P(106, 224); g.HandF = P(214, 208); g.EF = -1; g.Sway = 8; g.NW = 172; g.NO = .5; g.NP = 128; g.NS = 98;
                g.Wing(true); g.Wing(false); g.FlapBack(); g.Leg(true); g.Leg(false); g.Torso(); g.Waist(); g.RuffPart(true); g.Head(); g.RuffPart(false); g.Arm(true, -1); g.Guitar(P(214, 208), 62, 1.7); g.Hand(P(214, 208), 90, true, 0); g.Arm(false, 1); g.Plate(); break;
            case 5: // breath in: everything draws back
                g.Hip = P(156, 210); g.Lean = 0; g.Hunch = 12; g.HeadD = P(30, -40); g.HeadRot = 26; g.Bow = 14; g.Eye = 0; g.FootN = P(106, 301); g.FootF = P(188, 301); g.HandN = P(112, 214); g.HandF = P(232, 176); g.EF = -1; g.Sway = 10; g.Wild = .25; g.NW = 220; g.NO = .85; g.NP = 196; g.NS = 118; g.Drag = -1;
                g.Wing(true); g.Wing(false); g.FlapBack(); g.Leg(true); g.Leg(false); g.Torso(); g.Waist(); g.RuffPart(true); g.Head(); g.RuffPart(false); g.Arm(true, -1); g.Guitar(P(232, 176), -30, 1.25); g.Hand(P(232, 176), 0, true, 0); g.Arm(false, 1); g.Plate(); break;
            default: // and out it comes
                bool b = i == 7; g.Hip = P(162, 208); g.Lean = b ? 0 : -4; g.Hunch = b ? 14 : 8; g.HeadD = b ? P(36, -34) : P(30, -31); g.HeadRot = b ? 6 : -14; g.Bow = b ? 20 : 14; g.Eye = b ? 1 : 2; g.Jaw = b ? 0 : 1.1; g.FootN = P(116, 301); g.FootF = P(206, 301); g.HandN = b ? P(104, 222) : P(102, 214); g.HandF = P(248, 178); g.EF = -1; g.Wild = b ? .3 : .85; g.Sway = b ? 10 : 4; g.NW = b ? 220 : 226; g.NO = 1; g.NP = b ? 236 : 243; g.NS = b ? 136 : 146; g.Drag = b ? -1 : 2; g.FW = 60; g.FP = 76; g.FS = 84; g.FO = .1;
                g.Wing(true); g.Wing(false, 2.35); g.FlapBack(); g.Leg(true); g.Leg(false); g.Torso(); g.Waist(); g.RuffPart(true); g.Head(); g.RuffPart(false); g.Arm(true, -1); g.Guitar(P(250, 178), b ? -70 : -74, 2.0); g.Hand(P(249, 180), -30, true, 0); g.Arm(false, 1); g.Plate();
                fx = o => { for (int n = 0; n < 13; n++) { double x = 16 + Rnd(n, i) * 288, y = 70 + Rnd(n, i + 5) * 220; Plume(o, P(x, y), Rnd(n, i + 9) * 360, 9 + Rnd(n, 3) * 12, n % 3 == 0 ? Rgba.Hex("566059") : Rgba.Hex("1E211E"), Rgba.Hex("87928A")); } }; break;
        }
        g.Floor(); double k = i < 3 ? .72 : i < 5 ? .86 : 1; g.Grade((x, y, c, m) => { double u = Math.Clamp((y - 140) / 180.0, 0, 1); c = c.Mul(.98 * k, 1.0 * k, .96 * k); return c.To(Rgba.Hex("10191A"), .04 + u * .2); });
        g.Rim(-1, 0, i >= 5 ? Tube : Rgba.Hex("8FA088"), 2, .45); g.Rim(1, 0, i >= 5 ? Pale : Rgba.Hex("9EB0A0"), 1); g.Rim(0, -1, i >= 5 ? Pale : Rgba.Hex("B4C2A4"), 1); g.Ink(Nk); g.Floor(); if (fx != null) g.After(fx); return g.C;
    }
    /// <summary>One loose feather, split at the edge.</summary>
    static void Plume(PixelCanvas o, Pt c, double deg, double l, Rgba col, Rgba shaft)
    {
        Pt u = Dir(deg), n = Norm(u); double w = l * .24; o.Poly([c - u * l, c - u * l * .4 - n * w, c + u * l * .5 - n * w, c + u * l, c + u * l * .6 + n * w, c + u * l * .2 + n * w * .3, c + u * l * .1 + n * w, c - u * l * .5 + n * w * .9], col); o.Line(c - u * l * 1.25, c + u * l * .8, shaft);
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H); var Con = Stage.Pal("060807", "0D1211", "161E1D", "23282A", "343C3A", "4A5150", "6A746C", "96A088"); var Sky = Stage.Pal("1C2624", "34443E", "56685A", "82946E", "B4C28C", "DDE6B8", "F6F8DC"); var Ir = Stage.Pal("060605", "100C0A", "20150F", "38220F", "5C3418", "8A4C22", "B4602D");
        s.Z = 1; s.Field(0, 0, W, 292, Con, (x, y) => { double v = .3 + (Fbm(x * .016, y * .02, 3) - .5) * .26; if ((int)y % 58 is 0 or 1) v -= .12; if ((int)(x + (int)(y / 58) % 2 * 40) % 92 < 2) v -= .1; double run = Fbm(x * .11, y * .008, 9); return v - Math.Max(0, run - .56) * .8; });
        foreach (var (x, y) in new[] { (30.0, 30.0), (490, 88), (582, 30), (582, 146) }) s.Disc(x, y, 3, 3, Con, (u, v) => .14 + (u + v) * .1);
        // one enormous broken window right behind him, the only light there is
        double WX(double x) => (x - 220) / 128; s.Z = .97; s.Field(80, 16, 280, 246, Ir, (x, y) => { double a = 144 - (y < 120 ? 144 - 144 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((120 - y) / 104, 2))) : 0); return Math.Abs(x - 220) < a - 4 ? .26 : double.NaN; });
        s.Z = .98; s.Field(88, 24, 264, 232, Sky, (x, y) =>
        {
            double a = 132 * (y < 120 ? Math.Sqrt(Math.Max(0, 1 - Math.Pow((120 - y) / 96, 2))) : 1); if (Math.Abs(x - 220) >= a) return double.NaN; double gx = ((x - 220) / 33 % 1 + 1) % 1, gy = ((y - 24) / 40 % 1 + 1) % 1; if (gx < .1 || gy < .08) return double.NaN; int cx = (int)Math.Floor((x - 220) / 33), cy = (int)((y - 24) / 40);
            double q = Rnd(cx, cy, 5); double v = .42 + .4 * Math.Max(0, 1 - Math.Sqrt(Math.Pow((x - 220) / 150, 2) + Math.Pow((y - 120) / 130, 2))) + (Fbm(x * .03, y * .05, 6) - .5) * .24 + (q - .5) * .12; if (q > .82) { double e = Math.Atan2(gy - .5, gx - .5) * 57.3 + 180, seg = 360 / 9.0; int n = (int)(e / seg); double f = e / seg - n, r0 = .1 + Rnd(cx * 7 + n % 9, cy, 9) * .42, r1 = .1 + Rnd(cx * 7 + (n + 1) % 9, cy, 9) * .42; double dd = Math.Sqrt(Math.Pow(gx - .5, 2) + Math.Pow(gy - .5, 2)); if (dd < r0 + (r1 - r0) * f) return .2; if (dd < r0 + (r1 - r0) * f + .05) return .95; } return v - (Rnd((int)x, (int)(y / 7 + x)) > .93 ? .16 : 0);
        });
        // beams, chains, a dead tube lamp
        s.Z = .8; s.Rect(0, 0, W, 12, Ir, .22); s.Rect(0, 11, W, 2, Ir, .44); for (int i = 0; i < 26; i++) s.Rect(i * 26 + 6, 5, 2, 2, Ir, .5); s.Poly(Ir, .24, 398, 0, 418, 0, 446, 292, 426, 292); s.Poly(Ir, .4, 398, 0, 401, 0, 429, 292, 426, 292); for (int i = 0; i < 11; i++) s.Rect(406 + i * 2.6, 14 + i * 26, 3, 3, Ir, .5);
        s.Z = .7; foreach (var (x, l) in new[] { (58.0, 108), (380, 70), (560, 96) }) for (int k = 0; k < l / 8; k++) if (k % 2 == 0) s.Line(Ir, .4, .9, x - 2.5, 12 + k * 8, x - 2.5, 20 + k * 8, x + 2.5, 20 + k * 8, x + 2.5, 12 + k * 8, x - 2.5, 12 + k * 8); else s.Rect(x - 1, 11 + k * 8, 2, 10, Ir, .3);
        // dead amplifiers under a tarpaulin of dust, left; crates right, deep in the dark
        void Amp(double x, double y, double w, double h, double t) { s.Box(x, y, w, h, Con, t, .1); s.Field(x + 4, y + 4, w - 8, h - 8, Con, (a, b) => t - .08 + ((int)a + (int)b) % 2 * .04); s.Disc(x + w / 2, y + h / 2, w * .36, h * .36, Con, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .86 ? t + .12 - v * .1 : t - .14 + (d < .3 ? .16 : 0) + (Math.Abs(u - v * .4) < .05 ? -.1 : 0); }); }
        s.Z = .6; Amp(-14, 222, 72, 74, .26); Amp(-6, 160, 60, 62, .24); Amp(58, 246, 48, 50, .28); Amp(4, 116, 40, 44, .22); foreach (var (x, y, w, h) in new[] { (470.0, 236.0, 60.0, 60.0), (530, 210, 72, 86), (602, 244, 60, 52), (548, 166, 44, 44) }) { s.Box(x, y, w, h, Con, .16, .06); s.Line(Con, .1, 1, x + 3, y + 3, x + w - 4, y + h - 4); s.Line(Con, .1, 1, x + w - 4, y + 3, x + 3, y + h - 4); }
        // wet floor with the window lying in it
        s.Z = .3; s.Field(0, 292, W, 68, Con, (x, y) => { double d = (y - 292) / 68; bool pud = Fbm(x * .012 + 3, y * .06, 12) + (1 - Math.Abs(x - 220) / 260) * .22 > .58; double m = Math.Max(0, 1 - Math.Abs(x - 220 + Math.Sin(y * .7) * 5) / (124 + d * 30)); bool bar = ((x - 220) / 33 % 1 + 1) % 1 < .1; return y < 294 ? .1 : pud ? .2 + m * .6 - (bar ? .14 : 0) - d * .12 + ((int)y % 4 == 0 ? .05 : 0) : .26 + m * .12 + (Fbm(x * .07, y * .2, 4) - .5) * .16; });
        for (int i = 0; i < 26; i++) { double x = Rnd(i, 1) * 460, y = 304 + Rnd(i, 2) * 50; s.Disc(x, y, 5 + Rnd(i, 3) * 6, 1.6, Con, (u, v) => u * u + v * v > .5 ? .8 : double.NaN); }
        s.Light(220, 140, 230, 210, .2, .5, .96); s.Edge(1, 0, .12, .5, .85); s.Shift((x, y, z) => -.12 * Smooth(380, 560, x) * (z > .9 && z < .96 ? 0 : 1)); var o = s.Resolve();
        for (int i = 0; i < 4; i++) { double x = 128 + i * 52; o.Beam(P(220 + (x - 220) * .8, 60), P(x - 70 + i * 6, 330), P(x - 20 + i * 14, 340), Tube, .16, .7); } o.Glow(220, 130, 200, 160, Tube, .24);
        for (int i = 0; i < 120; i++) { double x = 94 + Rnd(i, 7) * 250, y = 24 + Rnd(i, 8) * 226; Rgba c = o.Get((int)x, (int)y); if (c.R + c.G > 220) o.Line(P(x, y), P(x - 3, y + 9), Rgba.Hex("566A5E")); } return o;
    }
    public override PixelCanvas Front()
    {
        var s = new Stage(W, H); var K = Stage.Pal("040504", "0A0D0C", "121716", "1E2624", "3A443E", "7A8A70", "C9D69A");
        // cables hanging in, one plug, an overturned stool, wet grass of wire along the floor
        s.Z = .4; s.Bend(K, .2, 3, -8, 30, 40, 74, 96, 62, 140, 18, 168, -8); s.Bend(K, .2, 2.4, -8, 8, 26, 30, 60, 26, 84, -6); s.Bend(K, .2, 2.6, 520, -8, 552, 34, 604, 40, 648, 6); s.Line(K, .2, 2, 60, 66, 60, 96); s.Rect(56, 94, 9, 16, K, .3); s.Rect(58, 110, 5, 8, K, .7);
        s.Bend(K, .2, 3.4, -10, 350, 50, 344, 100, 354, 170, 350, 250, 356, 330, 350, 400, 356, 480, 346, 560, 354, 650, 348); s.Bend(K, .2, 3, 392, 356, 420, 334, 470, 334, 484, 350, 452, 360, 410, 358);
        s.Z = .2; s.Poly(K, .16, -6, 366, -6, 286, 14, 280, 40, 284, 48, 366); s.Disc(20, 284, 27, 6, K, (u, v) => .26 + v * .1); foreach (double y in new[] { 306.0, 334 }) s.Rect(-6, y, 54, 3, K, .3); s.Edge(0, -1, .5, 0, 1); s.Edge(1, 0, .4, 0, .3); var o = s.Resolve();
        for (int i = 0; i < 74; i++) { double x = Rnd(i, 1) * 680, y = Rnd(i, 2) * 350, l = 12 + Rnd(i, 3) * 20; if (x > 420 && i % 3 != 0) continue; o.Line(P(x, y), P(x - l * .3, y + l), Rgba.Hex(i % 3 == 0 ? "9EAE98" : "5E6E66")); } return o;
    }
    public override PixelCanvas Flash(int i)
    {
        // Feedback: a hand-scratched splash of sick light, torn open from the middle, and every feather in the room.
        var o = new PixelCanvas(W, H); Pt c = P(222, 180); double[] R = [ 128, 176, 214, 250 ], hole = [ -1, 78, 160, 226 ];
        if (i < 3) for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            double dx = x - c.X, dy = (y - c.Y) * 1.12, d = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) * 57.3; double spike = Math.Pow(Around(a, 9, 0, 21), 2) * 150 + (Around(a, 26, 0, 7) - .5) * 60, e = R[i] - 40 + spike - d, q = d - hole[i] - (Around(a, 7, 0, 33) - .5) * 70; if (e < 0 || q < 0) continue;
            // dry brush: rays of missing paint
            double dry = Around(a, 40, d * .004, 55); if (dry > .56 + (i == 0 ? .1 : 0) - i * .05 && d > 60) continue; o.Set(x, y, e < 7 ? Soot : e < 20 - i * 3 ? Rust : i == 0 ? (e < 44 ? Tube : Pale) : i == 1 ? (e < 40 ? Tube : Bone) : Fog);
        }
        // scratched rings
        for (int k = 0; k < 3; k++) { double r = 70 + k * 34 + i * 46; if (i == 3 && k > 0) break; Pt p = default; for (int n = 0; n <= 90; n++) { double a = n * 4; Pt q = c + new Pt(Dir(a, r + (Rnd(n, k, i) - .5) * 26).X, Dir(a, r + (Rnd(n, k, i) - .5) * 26).Y); if (n > 0 && Rnd(n / 5, k, i + 7) > .3 && q.X < 440) o.Limb(p, q, i == 3 ? .5 : 1.4 - k * .3, i == 3 ? .5 : 1.2 - k * .3, k == 1 ? Rust : i == 0 ? Soot : Bone); p = q; } }
        for (int n = 0; n < 34; n++) { double a = n * 137.5, r = 60 + Rnd(n, 1) * 60 + i * (44 + Rnd(n, 2) * 26); Pt p = c + Dir(a, r) + P(0, i * i * 5); if (p.X > 446 || p.Y > 346) continue; Plume(o, p, a + (Rnd(n, 3) - .5) * 70 + i * 24, 11 + Rnd(n, 4) * 16 - i, n % 4 == 0 ? Rgba.Hex("566059") : Soot, n % 4 == 0 ? Bone : Rgba.Hex("566059")); }
        return o;
    }
}

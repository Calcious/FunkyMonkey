using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Electro Pop Flamingo. The stage is dark, one spotlight, and only a leg walks into it. She snaps, the lights come on, and on the beat she kicks as high as her own star.</summary>
public sealed class IntroPop : Intro
{
    static readonly Rgba Nk = Rgba.Hex("1C0A24"), Night = Rgba.Hex("120C30"), Hot = Rgba.Hex("FF1493"), Pink = Rgba.Hex("FF69BA"), Blush = Rgba.Hex("FFB6E8"), Purple = Rgba.Hex("A020F0"), Blue = Rgba.Hex("00BFFF"), Aqua = Rgba.Hex("00FFFF"), GoldC = Rgba.Hex("FFD700"), White = Rgba.Hex("FFFFFF"), Wine = Rgba.Hex("7A0E50"), Lid = Rgba.Hex("2E7CFF");

    /// <summary>Her body. Colors are those of her sprite. Lengths are the sprite's, a little over three times as large.</summary>
    public sealed class Diva : Boss
    {
        static readonly Ramp Skin = Ramp.Of("5A0A40", "C23486", "F25CAC", "FF92CE", "FFD0EE"), SkinFar = Ramp.Of("4A0838", "94246E", "C8408E", "E86CB0", "FF9CD4"), Plume = Ramp.Of("5C0844", "C01078", "FF2C9C", "FF74C0", "FFC4EC"), PlumeB = Ramp.Of("5C0844", "A41488", "E038B8", "FF7CDC", "FFC8F4"), PlumeFar = Ramp.Of("42083E", "86106C", "BC2090", "E044AC", "FF80CC"),
            Tip = Ramp.Of("3A0850", "6C16A8", "A030E8", "C868FF", "ECB8FF"), Crest = Ramp.Of("5A0638", "C40A70", "FF1E94", "FF6CB8", "FFC0E8"), Jacket = Ramp.Of("3A2038", "B49CC8", "EEE2F4", "FFFFFF", "FFFFFF"), JacketFar = Ramp.Of("2E1830", "8E78A8", "C4B2D4", "E8DCF0", "FFFFFF"), Gold = Ramp.Of("4A2408", "B87414", "FFC81E", "FFE874", "FFFBD8"),
            Sequin = Ramp.Of("0C0812", "17121F", "2A2333", "463C54", "8E80A4"), Beak = Ramp.Of("3A1838", "D49AB8", "FFE0EC", "FFFFFF", "FFFFFF"), BeakTip = Ramp.Of("0C0812", "14101A", "241E2C", "5A5068", "B8B0C8"), Boot = Ramp.Of("3A2038", "B8A0CC", "F2E8F8", "FFFFFF", "FFFFFF"), BootFar = Ramp.Of("2E1830", "8A78A4", "BCACD0", "E4D8EE", "FFFFFF");
        public Pt Hip = P(150, 182), HeadD = P(0, 0), HandN = P(80, 130), HandF = P(214, 130), AnkN = P(140, 278), AnkF = P(168, 278);
        public double Lean = 0, HeadRot = 0, FootN = 0, FootF = 0, PointN = 0, PointF = 0, ElbowN = 1, ElbowF = -1, KneeN = -1, KneeF = -1, Glow = .3, Wind = 0, Reach = 1; public int Eye = 1; public bool Open;
        public Pt T(double x, double y) => Hip + P(x, y).Rotate(Lean);
        public Pt Neck => T(5, -56); public Pt Nape => Neck + P(-6, -41) + HeadD; public Pt ShN => T(-20, -45); public Pt ShF => T(23, -45);

        /// <summary>One plume, its end dipped in violet.</summary>
        void Quill(Ramp k, Pt root, double deg, double len, double w, double bend, int seed, int side, bool dip = true)
        {
            var s = RemixForge.Plume.Shaft(root, deg, len, bend); int n = s.Length - 1; Pt e = s[n], u = Unit(e - s[n - 3]);
            Add(Mat.Cloth, k.Line, t =>
            {
                t.Shape(RemixForge.Plume.Vane(s, w, seed, len > 50 ? 2 : 0, .7, -.12, side)).Vol(k, w * .8);
                for (int i = 2; i < n - 1; i += 2) { Pt d = Unit(s[i + 1] - s[i - 1]), m = Norm(d) * side; t.Stroke(k.Dark, s[i], s[i] - m * (w * .7) + d * (w * .7)); }
                if (dip) t.Tint((x, y, c) => { Pt q = P(x + .5, y + .5) - e; double a = -(q.X * u.X + q.Y * u.Y) / len; if (a > .3 || a > .2 && PixelCanvas.Bayer(x, y) < (a - .2) * 10) return c; return c == k.Dark ? Tip.Dark : c == k.Mid ? Tip.Mid : c == k.Light ? Tip.Light : Tip.Hi; });
                t.Stroke(k.Hi, [.. s.Take(n - 1)]);
            });
        }
        (Pt e, Pt h) Bones(bool far) => far ? Ik(ShF, HandF, 37 * Reach, 38 * Reach, ElbowF) : Ik(ShN, HandN, 37 * Reach, 38 * Reach, ElbowN);
        /// <summary>The sleeve of plumes. The fan runs from the angle at the hand to the angle at the shoulder.</summary>
        public void Wing(bool far, double tip, double root, double len, int side, int seed = 1, bool dim = false)
        {
            Pt sh = far ? ShF : ShN; var (el, wr) = Bones(far); Pt On(double t) => t < .5 ? Mix(wr, el, t * 2) : Mix(el, sh, t * 2 - 1);
            void Row(int n, double l0, double l1, double w, int sd, Func<int, Ramp> k, bool dip) { for (int i = n - 1; i >= 0; i--) { double q = i / (n - 1.0); Quill(k(i), On(Math.Max(0, q * 1.12 - .12)), tip + (root - tip) * Math.Pow(q, .9) + (Rnd(i, sd) - .5) * 5 + Wind, l0 + (l1 - l0) * q + Math.Sin(q * 3.14) * len * .12 + (Rnd(i, sd + 1) - .5) * 7, w, side * 16, i + sd, side, dip); } }
            Row(13, len, len * .74, 9.6, seed, i => dim ? PlumeFar : i % 2 == 0 ? Plume : PlumeB, true); Row(11, len * .62, len * .5, 7.8, seed + 20, i => dim ? PlumeFar : i % 2 == 0 ? PlumeB : Plume, false); Row(10, len * .34, len * .3, 6, seed + 40, _ => dim ? SkinFar : Skin, false);
        }
        public void Star(Pt c, double r, double deg = 0, Ramp k = null, double vol = 3) { var p = Star5(c, r, deg); k ??= Gold; Add(Mat.Gold, k.Line, t => t.Shape(p).Vol(k, vol)); }
        /// <summary>Slim arm, short white sleeve, bracelets, three long feather fingers. pose: 0 open, 1 fist, 2 snap.</summary>
        public void Arm(bool far, double deg, int pose = 0, bool dim = false, bool flip = false)
        {
            Pt s = far ? ShF : ShN; var (e, h) = Bones(far); Ramp r = dim ? SkinFar : Skin, j = dim ? JacketFar : Jacket; Pt u = Unit(h - e), n = Norm(u), v = Unit(e - s), m = Norm(v);
            Add(Mat.Skin, r.Line, t => { t.Ribbon([s, Mix(s, e, .5), e, Mix(e, h, .5), h], 8, 7.2, 6, 5.4, 4).Vol(r, 6); });
            Hand(h, deg, pose, r, flip);
            foreach (double q in new[] { 6.0, 11 }) Add(Mat.Gold, Gold.Line, t => { Pt c = h - u * q; t.Shape([c - n * 6 - u, c + n * 6 - u, c + n * 6 + u * 1.6, c - n * 6 + u * 1.6]).Vol(Gold, 3); });
            Add(Mat.Cloth, j.Line, t => { Pt c = Mix(s, e, .78); t.Ribbon([s, Mix(s, e, .4), c], 10.6, 10.4, 10); t.Vol(j, 7); t.Bend(j.Dark, Mix(s, e, .3) - m * 8, Mix(s, e, .45), Mix(s, e, .36) + m * 8); t.Band(Gold.Mid, 1.8, c - m * 12 - v, c + m * 12 - v); t.Stroke(Gold.Hi, c - m * 12 - v * 2, c + m * 12 - v * 2); });
        }
        void Hand(Pt h, double deg, int pose, Ramp r, bool flip)
        {
            Pt H(double x, double y) => h + P(x, flip ? -y : y).Rotate(deg); void F(double w, params double[] v) => Add(Mat.Skin, r.Line, t => t.Ribbon(Pts(v).Select(p => H(p.X, p.Y)).ToArray(), w, w * .86, w * .35).Vol(r, 3));
            void Palm() => Add(Mat.Skin, r.Line, t => t.Shape([H(-3, -4.6), H(5, -6), H(11, -4), H(11, 4.4), H(4, 6), H(-3, 4.4)], true).Vol(r, 4));
            if (pose == 0) { F(2.9, 6, 4, 14, 8, 22, 8); F(3, 8, .6, 18, 2, 28, -1); F(3, 7, -3, 17, -5, 26, -11); Palm(); F(2.6, 2, -4, 7, -11, 13, -15); }
            else if (pose == 1) { Palm(); for (int i = 0; i < 3; i++) F(2.9, 8, -4 + i * 4, 14, -4 + i * 4, 8, -2 + i * 4); }
            else { F(2.8, 6, 4, 12, 7, 8, 8); Palm(); F(3, 8, -2, 18, -5, 25, -1); F(2.8, 3, -5, 12, -12, 22, -9); }
        }
        public void Tuft(bool far, bool dim = false)
        {
            Pt s = (far ? ShF : ShN) + P(0, -4).Rotate(Lean); int d = far ? 1 : -1; Ramp k = dim ? JacketFar : Jacket;
            foreach (var (a, l) in new[] { (92.0, 27.0), (66, 32), (40, 36), (-58, 26), (14, 38), (-34, 30), (-10, 36) }) this.Grow(k, s - Dir(d > 0 ? a : 180 - a, 6), (d > 0 ? a : 180 - a) + Lean, l, 7.4, d * 14, (int)a + 100, d, Blush);
            Add(Mat.Gold, Gold.Line, t => t.Disc(s, 8, 5.4, Lean).Vol(Gold, 4)); Star(s, 5, Lean, Ramp.Of("5A0638", "C40A70", "FF1493", "FF69BA", "FFFFFF"), 2);
        }
        /// <summary>Endless leg, white boot to below the knee, gold stiletto, the blade of light on the shin.</summary>
        public void Leg(bool far, bool dim = false)
        {
            Ramp s = dim ? SkinFar : Skin, b = dim ? BootFar : Boot; Pt hip = T(far ? 10 : -9, 4), ank = far ? AnkF : AnkN; Pt kn; (kn, ank) = Ik(hip, ank, 55, 53, far ? KneeF : KneeN); double Glow = far ? this.Glow : Math.Min(this.Glow, .3), shin = Ang(kn, ank) - 90, rot = far ? FootF : FootN, point = far ? PointF : PointN;
            Pt d = Unit(ank - kn), u = Unit(kn - hip), n = Norm(u);
            Add(Mat.Skin, s.Line, t => { t.Ribbon([hip, Mix(hip, kn, .4) + n * -1.4, kn, Mix(kn, ank, .4)], 13.4, 12.4, 8.6, 7.6).Vol(s, 9); t.Bend(s.Hi, Mix(hip, kn, .2) - n * -5, Mix(hip, kn, .8) - n * -4); t.Bend(s.Dark, kn - n * 5 + d * 2, kn + d * 5, kn + n * 5 + d * 2); });
            // the foot turns on its own: flat on the floor, or pointed like a dancer's
            double fr = double.IsNaN(rot) ? shin + point : rot; At(ank, fr); Is = Mat.Gold; Hard(Gold, 2, -12.6, 2, -8, 8, -8.4, 25.6, -11, 25.6, -12.2, 12);
            Is = Mat.Cloth; Hard(b, 6, -9, -8, 7, -9, 12, 0, 20, 9, 32, 17, 36.6, 23, 36, 26, 24, 26, 14, 21.4, 5, 13, -2, 9, -12.6, 9, -13, 1); Flat(dim ? s.Light : Pink, 25, 11, 40, 20, 40, 24, 27, 23, 20, 17).Line(dim ? s.Dark : Hot, 14, 20.6, 25, 25, 36, 25).Line(b.Dark, 0, 6, 8, 11, 16, 19).Line(Gold.Mid, -12, 8.4, -2, 8.4, 6, 13, 14, 21, 24, 25.6); Band(Gold.Mid, 1.6, 9, -3, 3, 3, -8, 6).Dots(Gold.Hi, 1, 3, 2, 7, -2, -2, 4);
            At(ank, shin); Is = Mat.Cloth; Hard(b, 8, -12, -37, 12, -37, 10.4, -18, 8.6, 0, 6, 5, -7, 5, -9, -2, -11, -20); foreach (double y in new[] { -22.0, -8 }) { Band(Gold.Mid, 1.5, -13, y, 0, y + 2, 13, y).Line(Gold.Hi, -6, y, 2, y + 1); } foreach (var (x, y) in new[] { (-3.0, -15.0), (3, -14), (-2, -2), (3, -1), (-4, -28), (5, -27) }) Dots(x > 0 ? Pink : Blue, 2, x, y);
            Is = Mat.Gold; Hard(Gold, 4, -13.6, -43, 13.6, -43, 12.6, -35, 0, -33, -12.6, -35); Line(Gold.Hi, -11, -41, 10, -41); Star(X(1, -38.6), 6, shin, Ramp.Of("5A0638", "C40A70", "FF1493", "FF69BA", "FFFFFF"), 2);
            At(ank, shin); double l = 6 + Glow * 40, w = 4 + Glow * 7; Is = Mat.Metal; Pt a = X(11, -44), e = X(11 + Glow * 5, l); Add(Mat.Metal, dim ? s.Line : Wine, t => { t.Shape(Q(9, -46, 12, -38, 11 + w, -26, 11 + w, l * .4 - 10, 12 + Glow * 6, l, 9.4, l * .5, 9, -4, 11, -20)); Pt z = Unit(e - a), q = Norm(z) * -1; double len = (e - a).Length; t.Tint((x, y, _) => { Pt p = P(x + .5, y + .5) - a; double g = (p.X * z.X + p.Y * z.Y) / len, c = p.X * q.X + p.Y * q.Y; if (Glow > .4 && c > w * .2 && c < w * .55) return White; g += (PixelCanvas.Bayer(x, y) - .5) * .12; return g < .28 ? Aqua : g < .5 ? Blue : g < .62 ? Blush : g < .82 ? Pink : Hot; }); });
            Is = Mat.Gold; At(ank, shin); Hard(Gold, 2, 8, -33, 16, -31, 16, -27, 8, -28); Hard(Gold, 2, 7, -7, 14, -6, 14, -2, 7, -3);
        }
        public void Skirt(double flare = 1)
        {
            foreach (var (x, a, l, far) in new[] { (12.0, 30.0, 60.0, true), (9, 48, 58, true), (4, 66, 50, true), (-14, 158, 74, false), (-12, 142, 72, false), (-9, 126, 64, false), (-4, 108, 54, false) }) Quill(far ? PlumeFar : l > 70 ? Plume : PlumeB, T(x, 0), 90 + (a - 90) * flare + Lean + Wind, l, 9, far ? 10 : -14, (int)a, far ? 1 : -1);
        }
        public void Trunk()
        {
            At(Hip, Lean); Is = Mat.Cloth; Hard(Sequin, 9, -11, -54, -21, -45, -19, -31, -13, -18, -18.6, -4, -20, 5, -9, 8, -2, 18, 5, 18, 11, 8, 20, 4, 19, -5, 14.4, -18, 21, -32, 22, -45, 14, -54);
            Flat(Skin.Light, -4, -58, 15, -58, 13, -44, 6, -35, 0, -43).Line(Skin.Dark, 6, -46, 6, -37).Line(Gold.Mid, -5, -57, -1, -43, 6, -34, 13, -43, 16, -57);
            for (int i = 0; i < 90; i++) { double x = -19 + Rnd(i, 1) * 39, y = -42 + Rnd(i, 2) * 56; if (y < -30 && x is > -6 and < 16) continue; Dots(i % 9 == 0 ? Aqua : i % 5 == 0 ? Pink : i % 7 == 0 ? GoldC : i % 2 == 0 ? Sequin.Hi : Sequin.Light, i % 9 == 0 ? 2 : 1, x, y); }
            Is = Mat.Gold; Hard(Gold, 3, -16, -17, 0, -13.6, 16, -17, 17, -11, 0, -7.6, -17, -11); foreach (double x in new[] { -11.0, 13 }) Dots(Hot, 2, x, -14); Star(T(2, -11), 11, Lean + 4); Star(T(2, -11), 5, Lean + 4, Ramp.Of("0A2A7A", "0A5AD0", "00BFFF", "00FFFF", "FFFFFF"), 2);
        }
        /// <summary>White cropped jacket: two halves, gold edges, star buttons.</summary>
        public void Coat()
        {
            Is = Mat.Cloth; At(Hip, Lean); Hard(JacketFar, 7, 14, -56, 27, -48, 30, -32, 28, -20, 19, -18, 17, -34); Band(Gold.Mid, 1.4, 14, -56, 17, -36, 19, -18).Band(Gold.Mid, 1.4, 19, -18, 28, -20);
            Hard(Jacket, 9, -5, -57, -25, -50, -30, -36, -29, -15, -11, -12, -7, -30, -2, -42); Line(Jacket.Dark, -22, -40, -19, -24, -21, -15).Line(Jacket.Dark, -14, -44, -12, -30); Band(Gold.Mid, 1.7, -5, -56, -3, -42, -8, -30, -12, -12).Band(Gold.Mid, 1.7, -29, -16, -12, -13).Line(Gold.Hi, -5, -53, -4, -43, -9, -30); Star(T(-18, -31), 7, Lean, Ramp.Of("5A0638", "C40A70", "FF1493", "FF69BA", "FFFFFF"), 3); foreach (var (x, y) in new[] { (-13.0, -20.0), (-8, -42) }) Star(T(x, y), 3.6, Lean, null, 2);
        }
        public void NeckPart()
        {
            Pt a = T(5, -48), e = Nape + P(3, 2), b = Mix(a, e, .3) + P(9, 0), c = Mix(a, e, .72) + P(-9, 0);
            Add(Mat.Skin, Skin.Line, t => { t.Ribbon([a, b, c, e], 13, 10.6, 8.6, 9.6).Vol(Skin, 8); var q = Curve([a, b, c, e], 6); for (int i = 3; i < 16; i += 2) { Pt u = Unit(q[i + 1] - q[i - 1]), n = Norm(u); t.Bend(i % 4 == 1 ? Skin.Dark : Skin.Light, q[i] - n * 4, q[i] - u * 3, q[i] + n * 4); } });
            foreach (int s in new[] { 1, -1 }) { At(Hip, Lean); Is = Mat.Cloth; Hard(Sequin, 4, 5 + s * 5, -46, 5 + s * 11, -65, 5 + s * 22, -60, 5 + s * 18, -47); Line(Gold.Mid, 5 + s * 11, -65, 5 + s * 22, -60).Line(Gold.Light, 5 + s * 11, -64, 5 + s * 22, -59); } // stand-up collar
        }
        /// <summary>Her head in the units of the sprite's drawing. Eye: 0 shut, 1 cool, 2 wide awake, 3 wink.</summary>
        public void HeadPart()
        {
            void Hd() => At(Nape, HeadRot, 2.55, P(14, 26)); Pt H(double x, double y) { Hd(); return X(x, y); } double r = HeadRot;
            foreach (var (x, y, d, l) in new[] { (10.0, 21.4, 164.0, 30.0), (9.8, 18.6, -176, 36), (10, 16.6, -162, 41), (22, 13, -54, 20), (11.4, 14.4, -146, 44), (20.8, 12.6, -68, 28), (13, 13, -130, 44), (18.8, 12, -84, 34), (15, 12, -114, 43), (17, 11.8, -99, 39) }) this.Grow(Crest, H(x, y + 2), d + r + Wind * .4, l, 8, d < -100 || d > 0 ? -16 : 12, (int)l, d < -95 || d > 0 ? -1 : 1);
            foreach (var (x, y, d, l) in new[] { (12.0, 17.0, -150.0, 26.0), (14, 15, -124, 29), (17, 14, -100, 28), (20, 14.4, -76, 21) }) this.Grow(Plume, H(x, y), d + r, l, 6.4, -8, (int)l, -1);
            Hd(); Is = Mat.Metal; double o = Open ? 3.4 : 0; Hard(Beak, 3, 22, 21.4, 28, 22 + o * .6, 32, 25 + o, 31, 27.6 + o, 27, 26.4 + o, 22, 24.8); if (Open) Flat(Wine, 23, 21.4, 31, 22, 31.4, 25, 24, 23.4); Tipped(43.6, o);
            Is = Mat.Skin; Soft(Skin, 12, 9, 18, 10.4, 13.4, 15, 11, 20.6, 11.6, 24, 15, 24.4, 20, 21.4, 24.4, 17, 26.8, 12, 26.6, 9.4, 23);
            for (int i = 0; i < 9; i++) { double x = 11 + Rnd(i, 7) * 7, y = 21 + Rnd(i, 8) * 4; Bend(Skin.Dark, x - .8, y, x, y + .8, x + .8, y); } Spot(Skin.Hi, 20.6, 23.2, 1.5, .8, 20);
            Hd(); Is = Mat.Metal; Hard(Beak, 6, 21.4, 16.2, 23.4, 14.9, 26, 14.8, 30, 16.2, 34, 19.2, 36.4, 23.6, 36.4, 28.4, 34.6, 32, 33.2, 28, 30.6, 23.8, 26, 22.4, 21.8, 22.6); Tipped(43.6, 0); Hd(); Line(Wine, 22, 21.8, 26, 21.9, 30, 23).Spot(Wine, 27, 18.2, 1.1, .5, 20).Line(BeakTip.Hi, 32.4, 19.6, 34.6, 22.4, 35.2, 25).Line(White, 24, 16, 28, 16.2);
            // make-up: blue out to the temple, a white line, lashes for the last row
            double ex = 18.6, ey = 18; Blob(Lid, ex - 5.6, ey - 2.8, ex - 2, ey - 4.4, ex + 2.6, ey - 3.4, ex + 4, ey - .4, ex + 2, ey + 1, ex - 3, ey + .6).Blob(Blue, ex - 5, ey - 2.8, ex - 1.6, ey - 3.9, ex + 2, ey - 3, ex + 3, ey - 1, ex - 2, ey - 1).Line(Aqua, ex - 4.6, ey - 2.9, ex - 1.4, ey - 3.6, ex + 1.8, ey - 2.8).Line(Blush, ex - 3, ey - 4.8, ex, ey - 5, ex + 2.8, ey - 4);
            if (Eye is 0 or 3) { Band(Nk, .5, ex - 3.6, ey - .4, ex, ey + 1.7, ex + 3, ey - .2); foreach (double q in new[] { -3.0, -1.4, .4 }) Line(Nk, ex + q, ey + .8, ex + q - .9, ey + 2.5); }
            else
            {
                double w = Eye == 2 ? .5 : 0; Blob(Nk, ex - 3.9, ey - .8, ex - .4, ey - 2 - w, ex + 2.8, ey - 1 - w * .5, ex + 3.4, ey + .7, ex + .4, ey + 2, ex - 2.4, ey + 1.5).Blob(White, ex - 3, ey - .2, ex - .2, ey - 1.2 - w, ex + 2.4, ey - .4, ex + 2.7, ey + .5, ex + .3, ey + 1.4, ex - 2, ey + 1);
                Spot(Blue, ex + .7, ey + .1, 1.5, 1.4).Spot(Aqua, ex + .7, ey + .7, 1, .7).Spot(Nk, ex + .8, ey, .75, .85).Dots(White, 2, ex + .1, ey - .8); if (Eye == 1) Flat(Lid, ex - 4.2, ey - 2.4, ex + 3.4, ey - 2.4, ex + 3.2, ey - .5, ex, ey - .7, ex - 3.4, ey - .5).Line(Nk, ex - 4, ey - .5, ex, ey - .7, ex + 3.2, ey - .4);
                Band(Nk, .3, ex - 3.4, ey - .7, ex - 5.4, ey - 1.8, ex - 6.2, ey - 3.2); Band(Nk, .25, ex - 3, ey - 1.1, ex - 4.6, ey - 2.6, ex - 5, ey - 3.8);
            }
            // tiara and star, star on the ear
            Is = Mat.Gold; Hd(); Tube(Gold, 3, [.8, 1, 1, .8], 9.2, 17, 12.6, 13.6, 17.6, 12.4, 23, 14); foreach (var (x, y) in new[] { (11.0, 15.2), (14.6, 13.2), (18, 12.6) }) Spot(Hot, x, y, .55, .55); Star(H(21.6, 11.8), 12, r + 6, null, 5); Star(H(21.6, 11.8), 5, r + 6, Ramp.Of("0A2A7A", "0A5AD0", "00BFFF", "00FFFF", "FFFFFF"), 2);
            Pt ear = H(11.2, 21); Star(ear, 9.4, r, null, 4); Add(Mat.Gold, Gold.Line, t => t.Disc(ear, 2.6, 2.6).Flat(Blue).Dot(ear + P(-1, -1), Aqua, 2)); Add(Mat.Gold, Gold.Line, t => t.Ribbon([ear + P(0, 9), ear + P(Wind * .1, 15), ear + P(Wind * .2, 20)], .9, 1.6, 2.6).Vol(Gold, 3));
        }
        void Tipped(double from, double drop) { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { Rgba c = C.Px[y * W + x]; if (c != Beak.Mid && c != Beak.Dark && c != Beak.Light) continue; Pt q = ((P(x, y) - Nape) * (1 / 2.55)).Rotate(-HeadRot) + P(14, 26); if (q.X < 21 || q.X > 39 || q.Y < 13 || q.Y > 35 + drop) continue; double k = q.X + (q.Y - drop) * .55 - from; if (k > 0) C.Px[y * W + x] = k < .7 ? BeakTip.Light : c == Beak.Dark ? BeakTip.Dark : c == Beak.Light && k < 5 ? BeakTip.Light : BeakTip.Mid; } }
    }
    public static Pt[] Star5(Pt c, double r, double deg = 0, double inner = .45) => [.. Enumerable.Range(0, 10).Select(i => c + Dir(-90 + deg + i * 36, i % 2 == 0 ? r : r * inner))];

    /// <summary>A cone of light and its pool on the floor.</summary>
    static void Spot(PixelCanvas o, double from, double x, double half, Rgba c, double strength)
    {
        for (int y = 0; y < 306; y++) for (int i = 0; i < 320; i++) { double t = y / 304.0, m = from + (x - from) * t, h = 9 + (half - 9) * t, d = Math.Abs(i - m) / h; if (d < 1) Lamp.Lay(o, i, y, c, strength * (d > .8 ? .55 : 1) * (.55 + t * .45), 5, false); }
        for (int y = 294; y < 318; y++) for (int i = 0; i < 320; i++) { double u = (i - x) / (half * 1.06), v = (y - 304) / 11.0, d = u * u + v * v; if (d < 1) Lamp.Lay(o, i, y, d < .6 ? White : c, strength * 1.5, 5, false); }
    }
    static void Glitter(PixelCanvas o, Pt c, int n, double r0, double r1, int seed) { for (int i = 0; i < n; i++) { Pt p = c + Dir(Rnd(i, seed) * 360, r0 + (r1 - r0) * Rnd(i, seed + 1)); if (p.X < 8 || p.X > 311 || p.Y < 8 || p.Y > 298) continue; Rgba k = i % 4 == 0 ? Aqua : i % 4 == 1 ? GoldC : i % 4 == 2 ? Pink : White; if (i % 5 == 0) { o.Poly(Star5(p, 6, i * 30), Wine); o.Poly(Star5(p, 4.6, i * 30), k); } else if (i % 3 == 0) o.Star(p, 3, White, k); else o.Rect((int)p.X, (int)p.Y, 2, 2, k); } }

    public override PixelCanvas Frame(int i)
    {
        var g = new Diva { Light = Unit(P(-.4, -.9)) }; Action<PixelCanvas> back = null; Func<int, int, double> lit = null;
        void All(double tipN, double rootN, double lenN, double tipF, double rootF, double lenF, double handN, double handF, int poseN = 0, int poseF = 0, bool nearLegFirst = false, double flare = 1, bool armFront = true)
        {
            g.Wing(true, tipF, rootF, lenF, 1, 3, true); g.Arm(true, handF, poseF, true, false); g.Skirt(flare); if (nearLegFirst) { g.Leg(false, true); } else g.Leg(true, true); if (!armFront) { g.Wing(false, tipN, rootN, lenN, -1); } if (!nearLegFirst) g.Leg(false); g.Trunk(); if (nearLegFirst) g.Leg(true); g.Coat(); g.NeckPart(); g.Tuft(true); if (armFront) g.Wing(false, tipN, rootN, lenN, -1); g.Arm(false, handN, poseN, false, true); g.Tuft(false); g.HeadPart();
        }
        switch (i)
        {
            case 0: case 1: // the leg first. Everybody else may wait.
                bool put = i == 1; g.Hip = P(put ? 122 : 104, 176); g.Lean = -6; g.HeadD = P(2, 2); g.HeadRot = 6; g.Eye = 0; g.AnkF = P(put ? 184 : 178, put ? 278 : 258); g.FootF = put ? 0 : -24; g.AnkN = P(put ? 104 : 88, 278); g.HandN = P(put ? 90 : 72, 178); g.HandF = P(put ? 152 : 134, 176); g.ElbowN = 1; g.ElbowF = 1; g.Glow = .16; All(112, 128, 56, 78, 100, 52, 100, 80, 1, 1, true, .7);
                lit = (x, y) => { double t = y / 304.0, m = 214 - 26 * t, h = 9 + 39 * t; return Math.Abs(x - m) < h * .92 ? 1 : 0; }; back = o => Spot(o, 214, 188, 48, Blush, .42); break;
            case 2: // one hand goes up. Snap.
                g.Hip = P(148, 173); g.Lean = -4; g.HeadD = P(0, 0); g.HeadRot = 4; g.Eye = 0; g.AnkN = P(136, 278); g.AnkF = P(176, 278); g.HandN = P(118, 170); g.ElbowN = 1; g.HandF = P(222, 92); g.ElbowF = -1; g.Glow = .2; All(150, 128, 62, 34, 92, 62, 20, -78, 1, 2, true, .8);
                lit = (x, y) => Math.Abs(x - (214 - 54 * (y / 304.0))) < 14 + 56 * (y / 304.0) ? 1 : 0; back = o => { Spot(o, 214, 160, 72, Blush, .42); foreach (var (d, l) in new[] { (-150.0, 11.0), (-110, 14), (-70, 15), (-30, 14), (10, 11) }) { Pt c = P(230, 60), u = Dir(d); o.Limb(c + u * 9, c + u * (9 + l), 1.4, .6, GoldC); } }; break;
            case 3: // lights. Hand on the hip, chin up, let them look.
                g.Hip = P(152, 174); g.Lean = 5; g.HeadD = P(-6, 0); g.HeadRot = -6; g.Eye = 1; g.AnkN = P(142, 278); g.AnkF = P(192, 278); g.HandN = P(124, 174); g.ElbowN = 1; g.HandF = P(228, 162); g.ElbowF = -1; g.Glow = .4; All(158, 118, 74, 46, 96, 70, 30, 30, 1, 0, true, 1); back = o => Glitter(o, P(160, 150), 34, 90, 160, 4); break;
            case 4: // she folds herself up, one knee high
                g.Hip = P(146, 176); g.Lean = 8; g.HeadD = P(4, 6); g.HeadRot = 16; g.Eye = 0; g.AnkN = P(140, 278); g.AnkF = P(174, 232); g.FootF = double.NaN; g.PointF = 24; g.HandN = P(178, 138); g.ElbowN = -1; g.HandF = P(134, 134); g.ElbowF = 1; g.Glow = .6; g.Skirt(.8); g.Wing(true, 60, 40, 74, 1, 3, true); g.Leg(false, true); g.Trunk(); g.Coat(); g.NeckPart(); g.Tuft(true); g.Leg(true); g.Arm(true, 200, 0, true, true); g.HeadPart(); g.Wing(false, 104, 136, 74, -1); g.Arm(false, -14, 0); g.Tuft(false); back = o => Glitter(o, P(160, 160), 30, 90, 150, 9); break;
            case 5: // low, coiled, the leg drawn right up to the chest: the moment before
                g.Hip = P(140, 202); g.Lean = -10; g.HeadD = P(4, 8); g.HeadRot = 2; g.Eye = 1; g.AnkN = P(142, 278); g.AnkF = P(196, 176); g.FootF = double.NaN; g.PointF = 26; g.HandN = P(76, 176); g.ElbowN = 1; g.HandF = P(196, 118); g.ElbowF = -1; g.Glow = .8; All(170, 108, 70, -38, 40, 64, 168, -20, 0, 0, true, 1.2); back = o => Glitter(o, P(150, 160), 30, 100, 155, 15); break;
            default: // higher than anybody asked for
                bool b = i == 7; g.Hip = P(166, 168); g.Lean = b ? -13 : -15; g.HeadD = P(b ? 3 : 0, b ? 4 : 2); g.HeadRot = b ? -2 : -8; g.Eye = b ? 3 : 2; g.Open = !b; g.AnkN = P(162, 278); g.AnkF = P(b ? 258 : 254, b ? 100 : 91); g.FootF = double.NaN; g.PointF = b ? 26 : 34; g.HandN = P(76, b ? 110 : 98); g.ElbowN = 1; g.HandF = P(b ? 202 : 200, b ? 62 : 58); g.ElbowF = 1; g.Glow = 1; g.Reach = 1.05; g.Wind = b ? -3 : 2; All(b ? 182 : 188, 104, b ? 74 : 77, -84, -30, b ? 56 : 60, b ? 196 : 206, -80, 0, 0, true, b ? 1.1 : 1.35); break;
        }
        if (lit != null) g.Grade((x, y, c, m) => lit(x, y) > 0 ? c.To(White, .06) : c.Mul(.3, .22, .5).To(Night, .62)); else g.Grade((x, y, c, m) => c.To(Rgba.Hex("5A1A9A"), Math.Clamp((y - 190) / 120.0, 0, 1) * .16));
        g.Rim(-1, 0, lit == null ? Blush : Rgba.Hex("5A2A9A"), 1); g.Rim(1, 0, lit == null ? Rgba.Hex("6AD8FF") : Purple, 1); if (lit == null) g.Rim(0, -1, White, 1); g.Ink(Nk); g.Floor(); if (back != null) g.After(back); return g.C;
    }

    // ---------------------------------------------------------------- the stage
    static readonly Rgba[] Wall = Stage.Pal("07040E", "0E0820", "170D32", "221248", "32185F", "48207E", "66309E", "8E4CC4"), Tube = Stage.Pal("4A0A3A", "7A0E50", "C40A70", "FF1493", "FF69BA", "FFB6E8", "FFFFFF"), Cool = Stage.Pal("0A1A4A", "0A3A8A", "0A7AD8", "00BFFF", "00FFFF", "E0FFFF"), Lilac = Stage.Pal("240A4A", "4A1690", "7A20D0", "A020F0", "C868FF", "ECC8FF"), Dark = Stage.Pal("05030A", "0C0716", "160E28", "24173E", "3A2660", "5C3E8C", "9A78C8"), Brass = Stage.Pal("2A1408", "6A3A0C", "B87414", "FFC81E", "FFE874", "FFFBD8");
    /// <summary>A neon tube: colored glass with a white-hot middle.</summary>
    static void Neon(Stage s, Rgba[] p, double t, double r, bool closed, params Pt[] v) { var q = closed ? [.. v, v[0]] : v; double[] f = [.. q.SelectMany(a => new[] { a.X, a.Y })]; s.Line(p, t * .5, r + 1.4, f); s.Line(p, t * .8, r, f); if (r > 1) s.Line(p, t * 1.15, r * .45, f); }
    static void Bird(Stage s, Rgba[] p, double x, double y, double k, double t, bool flip = false)
    {
        Pt A(double a, double b) => P(x + (flip ? -a : a) * k, y + b * k); void L(params double[] v) => Neon(s, p, t, 1, false, [.. Curve([.. Pts(v).Select(q => A(q.X, q.Y))], 6)]);
        L(-14, -62, -20, -70, -13, -78, -5, -72, -7, -60, -15, -48, -16, -36, -6, -28, 8, -30, 22, -24, 30, -16, 16, -12, 2, -12, -10, -18, -14, -30); L(-19, -70, -26, -66, -26, -58); L(4, -12, 4, 14, 2, 40); L(2, 40, 12, 40); L(8, -12, 18, 4, 5, 10);
    }
    static void Palm(Stage s, double x, double y, double h, double t) { Neon(s, Tube, t, 1, false, [.. Curve(Pts(x, y, x + 5, y - h * .5, x + 1, y - h), 6)]); foreach (var (d, l) in new[] { (-170.0, .5), (-140, .46), (-96, .36), (-46, .46), (-12, .5) }) { Pt a = P(x + 1, y - h), e = a + Dir(d, h * l), m = Mix(a, e, .55) + P(0, -h * .1); Neon(s, Cool, t, 1, false, [.. Curve([a, m, e + P(0, h * .13)], 6)]); } }
    static void Mirror(Stage s, double x, double y, double r, double t)
    {
        s.Line(Dark, .7, .5, x, 0, x, y - r); s.Disc(x, y, r, r, Lilac, (u, v) => { double z = Math.Sqrt(Math.Max(0, 1 - u * u - v * v)), lat = Math.Asin(Math.Clamp(v, -1, 1)) * 5.2, lon = Math.Asin(Math.Clamp(u / Math.Max(.05, Math.Sqrt(1 - v * v)), -1, 1)) * 5.2; int a = (int)Math.Floor(lat + 20), b = (int)Math.Floor(lon + 20); double seam = Math.Min(lat - Math.Floor(lat), lon - Math.Floor(lon)); return seam < .16 ? .04 : t * (.24 + (-u * .5 - v * .6 + z * .3) * .5 + Rnd(a, b, 3) * .5); });
        foreach (var (u, v) in new[] { (-.4, -.5), (.1, -.2), (-.55, .1), (.35, .4) }) s.Rect(x + u * r, y + v * r, 3, 3, Tube, t * 1.05);
    }
    static void Speakers(Stage s, double x, double y, double w, double h, double t)
    {
        s.Box(x, y, w, h, Dark, t, .22); double r = w * .36; s.Disc(x + w / 2, y + h - r - 5, r, r, Dark, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .86 ? t + .3 : d > .4 ? t * .5 + d * .1 - v * .06 : t + .2 - v * .2; }); s.Disc(x + w / 2, y + r * .6 + 5, r * .55, r * .55, Dark, (u, v) => u * u + v * v > .7 ? t + .26 : t * .4);
        for (int k = 0; k <= 24; k++) { double a = k * 15; Pt p = P(x + w / 2, y + h - r - 5) + Dir(a, r + 1.5); s.Rect(p.X, p.Y, 1.5, 1.5, k % 2 == 0 ? Tube : Lilac, t * 1.6); }
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H); const double cx = 214, cy = 146; s.Z = 1;
        // a back wall of cut-glass facets that catch the light round the star
        s.Field(0, 0, W, 300, Wall, (x, y) => { double u = x / 38, v = y / 33 + ((int)Math.Floor(u) % 2 == 0 ? 0 : .5); int a = (int)Math.Floor(u), b = (int)Math.Floor(v); double fu = u - a, fv = v - b; int part = fu + fv < 1 ? 0 : 1; double d = Math.Sqrt(Math.Pow((x - cx) / 300, 2) + Math.Pow((y - cy) / 230, 2)); return .1 + .56 * Math.Max(0, 1 - d) + (Rnd(a * 2 + part, b, 4) - .5) * .2 + (Math.Min(Math.Min(fu, fv), Math.Abs(1 - fu - fv)) < .035 ? .07 : 0); });
        // her star, twice, in glass tubes
        s.Z = .9; var big = Star5(P(cx, cy + 8), 158, 0, .47); s.Shape(Wall, (x, y) => .3 + .5 * Math.Max(0, 1 - Math.Sqrt(Math.Pow(x - cx, 2) + Math.Pow(y - cy, 2)) / 150) + (Rnd(x / 6, y / 6, 8) - .5) * .06, big); Neon(s, Tube, .72, 3, true, big); Neon(s, Lilac, .7, 1.4, true, Star5(P(cx, cy + 8), 132, 0, .47)); Neon(s, Cool, .62, 1, true, Star5(P(cx, cy + 8), 176, 0, .5));
        s.Z = .85; Palm(s, 34, 268, 104, .6); Palm(s, 74, 274, 72, .5); Bird(s, Tube, 520, 222, 1.5, .3, true); Palm(s, 604, 268, 90, .24);
        s.Z = .7; Speakers(s, 0, 176, 46, 56, .3); Speakers(s, 0, 232, 46, 60, .34); Speakers(s, 48, 240, 40, 52, .28); Speakers(s, 372, 240, 40, 52, .24); Speakers(s, 412, 196, 44, 46, .18); Speakers(s, 412, 242, 44, 50, .2); Speakers(s, 588, 214, 52, 78, .12);
        s.Z = .6; Mirror(s, 92, 62, 32, 1); Mirror(s, 398, 38, 18, .7); Mirror(s, 562, 58, 24, .38);
        // the dance floor: polished tiles that hold the neon
        s.Z = .4; double hz = 290; s.Field(0, hz, W, H - hz, Wall, (x, y) => { double d = y - hz + 5, wx = (x - cx) / d * 9 + 100.5, row = 62 / d * 4; int a = (int)Math.Floor(wx), b = (int)Math.Floor(row); double fx = wx - a, fy = row - b; if (y < hz + 1.5) return .95; double t = .2 + (Rnd(a, b, 6) - .5) * .22 + .34 * Math.Max(0, 1 - Math.Abs(x - cx) / 210); return Math.Min(fx, 1 - fx) < .04 || fy < .08 ? t + .16 : t; });
        for (int k = 0; k < 70; k++) { double x = cx - 190 + Rnd(k, 31) * 380, y = hz + 4 + Rnd(k, 32) * 62, l = 6 + Rnd(k, 33) * 24; s.Line(k % 3 == 0 ? Cool : k % 3 == 1 ? Tube : Lilac, .34 + Rnd(k, 34) * .3, .5, x, y, x + l, y); }
        s.Shift((x, y, z) => -(z > .95 ? .16 : .3) * Smooth(360, z > .95 ? 640 : 520, x)); var o = s.Resolve();
        o.Glow(cx, cy, 250, 210, Hot, .3); o.Glow(cx, 322, 190, 50, Pink, .6); o.Glow(40, 220, 100, 100, Purple, .25);
        foreach (var (x, a, b, c, k) in new[] { (128.0, 60.0, 120.0, Aqua, .32), (300, 306, 372, Aqua, .3), (176, 130, 172, Pink, .26), (254, 262, 304, Pink, .26), (20, 96, 176, Purple, .4), (420, 262, 340, Purple, .4) }) o.Beam(P(x, 6), P(a, 340), P(b, 340), c, k, .8); return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(W, H); var K = Stage.Pal("040208", "0A0514", "140A26", "24123E", "4A2080", "8A30D0", "FF69BA"); s.Z = .3;
        // lighting rig along the top
        s.Rect(0, 3, W, 2, K, .5); s.Rect(0, 15, W, 2, K, .4); for (int x = -8; x < W; x += 16) { s.Line(K, .34, .8, x, 16, x + 8, 4); s.Line(K, .34, .8, x + 8, 4, x + 16, 16); }
        foreach (var (x, d, c) in new[] { (20.0, 60.0, Lilac), (128, 72, Cool), (176, 80, Tube), (254, 98, Tube), (300, 108, Cool), (420, 122, Lilac), (520, 110, Lilac), (600, 118, Tube) }) { Pt a = P(x, 18), u = Dir(d), n = Norm(u); s.Shape(K, (_, _) => .2, [a - n * 5, a + n * 5, a + n * 8 + u * 15, a - n * 8 + u * 15]); double t = x > 410 ? .45 : 1; s.Line(c, .8 * t, 1.6, (a - n * 7 + u * 16).X, (a - n * 7 + u * 16).Y, (a + n * 7 + u * 16).X, (a + n * 7 + u * 16).Y); s.Line(K, .4, .8, x - 6, 14, x, 22, x + 6, 14); }
        // velvet at the left edge
        s.Field(0, 0, 30, H, Tube, (x, y) => { double e = 22 - y * .03 + Math.Sin(y * .02) * 4; if (x > e) return double.NaN; double f = Math.Sin((x + Math.Sin(y * .013) * 3) * .9); return .06 + .16 * (f * .5 + .5) + (x > e - 1.4 ? .3 : 0); });
        // the first rows, arms in the air
        void Fan(double x, double y, double k, int seed) { s.Disc(x, y, 9 * k, 10 * k, K, (_, _) => .12); s.Poly(K, .1, x - 17 * k, H + 2, x - 14 * k, y + 13 * k, x - 4 * k, y + 8 * k, x + 4 * k, y + 8 * k, x + 14 * k, y + 13 * k, x + 17 * k, H + 2); if (seed % 3 == 0) foreach (int q in new[] { -1, 1 }) s.Poly(K, .12, x + q * 8 * k, y - 4 * k, x + q * 9 * k, y - 16 * k, x + q * 2 * k, y - 8 * k); else if (seed % 3 == 1) s.Poly(K, .12, x - 6 * k, y - 7 * k, x - 5 * k, y - 18 * k, x, y - 9 * k, x + 4 * k, y - 19 * k, x + 7 * k, y - 6 * k); }
        void Hand(double x, double y, double h, double lean, int kind) { s.Line(K, .12, 3.4, x, y, x + lean, y - h); s.Disc(x + lean, y - h - 3, 4, 5, K, (_, _) => .12); if (kind > 0) { var c = kind == 1 ? Cool : kind == 2 ? Tube : Lilac; s.Line(c, .55, 2, x + lean, y - h - 5, x + lean * 1.5, y - h - 22); s.Line(c, 1, .7, x + lean, y - h - 6, x + lean * 1.5, y - h - 21); } }
        Hand(44, 352, 40, -6, 1); Hand(86, 356, 28, 7, 2); Hand(330, 358, 24, -5, 1); Hand(376, 356, 36, 6, 2); Hand(452, 356, 30, -6, 3); Hand(12, 350, 60, 5, 3); Hand(560, 356, 34, 5, 0);
        foreach (var (x, y, k, d) in new[] { (28.0, 330.0, 1.3, 0), (66, 340, 1.1, 1), (102, 350, .9, 2), (136, 356, .8, 1), (312, 356, .8, 0), (350, 348, .95, 1), (388, 340, 1.1, 2), (430, 334, 1.2, 0), (478, 342, 1.1, 1), (520, 336, 1.2, 2), (566, 340, 1.2, 1), (614, 330, 1.35, 0) }) Fan(x, y, k, d);
        s.Edge(0, -1, .34, 0, 1); s.Edge(-1, 0, .1, 0, 1); s.Edge(1, 0, .1, 0, 1); return s.Resolve();
    }

    public override PixelCanvas Flash(int i)
    {
        // Her star explodes out of the kick: whole, then as an outline with satin tearing loose, then as falling glitter.
        var o = new PixelCanvas(W, H); Pt c = P(214, 156);
        void Ring(double r, double thick, double deg, Rgba a, Rgba b, Rgba d) { foreach (var (q, k) in new[] { (r, a), (r - thick * .3, b), (r - thick * .55, d) }) o.Poly(Star5(c, q, deg, .5), k); var hole = new PixelCanvas(W, H); hole.Poly(Star5(c, r - thick, deg, .5), White); for (int k = 0; k < o.Px.Length; k++) if (hole.Px[k].A > 0) o.Px[k] = Rgba.Clear; }
        void Satin(double deg, double r0, double r1, double turn, double w, Rgba a, Rgba b, Rgba d) { for (int pass = 0; pass < 2; pass++) { Pt last = default; for (int k = 0; k <= 420; k++) { double t = k / 420.0; Pt p = c + Dir(deg + turn * t, r0 + (r1 - r0) * t); double f = Math.Cos(t * 9 + deg), z = Math.Max(1, w * Math.Sin(Math.PI * Math.Min(1, t * .9 + .08)) * (.2 + .8 * Math.Abs(f))); if (k > 0) { Pt n = Norm(Unit(p - last)); if (pass == 0) { o.Limb(p + n * (z + 1.6), p - n * (z + 1.6), 1, 1, Wine); } else { o.Limb(p + n * z, p, 1, 1, f > 0 ? a : d); o.Limb(p, p - n * z, 1, 1, f > 0 ? d : a); o.Limb(p + n * z * .35, p, .8, .8, f > 0 ? White : b); } } last = p; } } }
        void Bits(int n, double r0, double r1, double size, int seed) { for (int k = 0; k < n; k++) { Pt p = c + Dir(k * 360.0 / n + Rnd(k, seed) * 14, r0 + (r1 - r0) * Rnd(k, seed + 1)); double z = size * (.5 + Rnd(k, seed + 2) * .7); Rgba q = (k % 5) switch { 0 => Aqua, 1 => GoldC, 2 => Pink, 3 => Hot, _ => Blush }; if (k % 2 == 0) { o.Poly(Star5(p, z + 2, k * 40), Wine); o.Poly(Star5(p, z, k * 40), q); o.Poly(Star5(p, z * .45, k * 40), White); } else o.Star(p, (int)Math.Max(2, z * .8), White, q); } }
        switch (i)
        {
            case 0: for (int k = 0; k < 30; k++) { double a = k * 12 + Rnd(k, 2) * 5, l = 190 + Rnd(k, 3) * 90; Pt n = Dir(a + 90, 6 + Rnd(k, 4) * 6); o.Poly([c - n, c + Dir(a, l), c + n], (k % 3) switch { 0 => Hot, 1 => Pink, _ => Aqua }); } foreach (var (r, k) in new[] { (206.0, Wine), (200, Hot), (186, Pink), (172, Blush), (156, White) }) o.Poly(Star5(c, r, 0, .5), k); break;
            case 1: for (int k = 0; k < 6; k++) Satin(k * 60 + 20, 120, 290, k % 2 == 0 ? 42 : -36, 11, k % 2 == 0 ? Pink : Blue, k % 2 == 0 ? Blush : Aqua, k % 2 == 0 ? Hot : Purple); Ring(236, 66, 0, Hot, Pink, White); Bits(26, 130, 250, 11, 5); break;
            case 2: Ring(296, 34, 0, Purple, Hot, Pink); for (int k = 0; k < 6; k++) Satin(k * 60 + 46, 200, 320, k % 2 == 0 ? 26 : -24, 7, k % 2 == 0 ? Hot : Blue, Blush, Purple); Bits(40, 140, 290, 9, 9); break;
            default: Bits(44, 130, 300, 6, 14); break;
        }
        for (int y = 0; y < H; y++) for (int x = 410; x < W; x++) if (1 - Smooth(410, 476, x) <= PixelCanvas.Bayer(x, y)) o.Px[y * W + x] = Rgba.Clear; return o;
    }
}

using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Bass Peacock. He keeps his back to you and looks at himself. Then the whole wheel snaps open.</summary>
public sealed class IntroDub : Intro
{
    static readonly Rgba Nk = Rgba.Hex("0A0818"), Night = Rgba.Hex("0D0B1E"), Violet = Rgba.Hex("6B35C9"), Ultra = Rgba.Hex("A45CFF"), Peacock = Rgba.Hex("0E7C86"), Emerald = Rgba.Hex("1FC98B"), Aqua = Rgba.Hex("4FE8E0"), GoldC = Rgba.Hex("F2B63C"), GoldD = Rgba.Hex("A8682A"), Pearl = Rgba.Hex("F3ECFF"), Lilac = Rgba.Hex("B9A8E8"), White = Rgba.Hex("FFFFFF"), Heart = Rgba.Hex("2A1478");
    static readonly Ramp Body = Ramp.Of("071B30", "0B3F66", "0F6E96", "1FA6BE", "7CF0E6"), Breast = Ramp.Of("07222E", "0A5260", "12848E", "2FC0B4", "A6F6DC"), Robe = Ramp.Of("180B36", "41208A", "6B35C9", "8F55EE", "C79BFF"), RobeFar = Ramp.Of("120828", "2C1660", "45248A", "5E36B0", "8458D8"), Hakama = Ramp.Of("0A0719", "1E1440", "332362", "4E3A8C", "7A62C0"), HakamaFar = Ramp.Of("080614", "160F30", "251A4A", "38296A", "54429A"), Gold = Ramp.Of("2E1608", "A8682A", "F2B63C", "FFDC7A", "FFF6CC"),
        Claw = Ramp.Of("16102C", "5E5480", "9A8EC0", "CFC4EA", "F3ECFF"), ClawFar = Ramp.Of("100B22", "40385E", "6A608E", "9488B8", "B9A8E8"), Mirror = Ramp.Of("150E30", "5E54A8", "B4ACE2", "EEE8FF", "FFFFFF"), MirrorFar = Ramp.Of("110A26", "443A80", "8A80C4", "C0B8EA", "D8CEF6"), Beak = Ramp.Of("1C1636", "7A709E", "BDB4D8", "E9E2F8", "FFFFFF"), Mask = Ramp.Of("2A2A4A", "B9A8E8", "E4DCFA", "FFFFFF", "FFFFFF"), FeG = Ramp.Of("04201F", "0A5048", "138066", "1FC98B", "A8F58E"), FeT = Ramp.Of("051C2C", "0A4660", "0E7C86", "2CB4B4", "8CF4E4"), FeV = Ramp.Of("140A2E", "3A1E7C", "5E32B4", "8C54E6", "CFA4FF");

    sealed class Bird : Boss
    {
        public const double K = 2.3; public Pt Hip = new(160, 220), HeadD = new(8, -32), FootN = new(140, 302), FootF = new(182, 302), HandN = new(96, 170), HandF = new(224, 170); public double Lean = -4, HeadRot = -4, Bow = 8, EN = 1, EF = -1, Drag = 0, Jaw = 0, TiltN = 0, TiltF = 0; public int Eye = 1;
        public double TDir = 270, TSpread = 200, TCurl = 0, TLen = 1, TW = 1, Pulse = 0, Amp = .8, Crest = 0, CrestW = 1; public Pt TOff = default;
        Boss Bd() => At(Hip, Lean, K); public Pt T(double x, double y) { Bd(); return X(x, y); } Pt ShN => T(-9, -16.5); Pt ShF => T(12, -16); Pt Neck => T(1, -20); Pt Skull => Neck + HeadD; Pt Root => T(-3, -6) + TOff;

        // ---- the tail: always the same feathers, lying as a train or standing as a wheel
        public void Tail()
        {
            double q = Math.Clamp(TW, 0, 1); int id = 0; var rows = new (int n, double len, double w, double eye)[] { (15, 162, 17.5, 12), (14, 131, 16.5, 11), (12, 100, 15.4, 9.6), (10, 70, 13.6, 8) };
            for (int row = 0; row < 4; row++)
            {
                var (n, len, w, eye) = rows[row]; Ramp r = new[] { FeG, FeT, FeG, FeV }[row];
                foreach (int i in Enumerable.Range(0, n).OrderByDescending(i => Math.Abs(i - (n - 1) / 2.0)))
                {
                    int k = id++; double u = i / (n - 1.0) * 2 - 1, hash = (k * 37 % 11 - 5) / 5.0, a = TDir + u * TSpread / 2 + hash * (1 - q) * 2.5; double up = Math.Max(0, -Math.Sin(a * Math.PI / 180)), l = len * TLen * (1 + q * .3 * up * up) * (1 + (1 - q) * ((k * 17 % 13) / 13.0 * .5 - .36));
                    double wave = Math.Pow(Math.Max(0, Math.Cos((Pulse - row * .22 - Math.Abs(u) * .12) * Math.PI * 2)), 3), glow = Amp * wave; if (q < .5) glow = Math.Max(glow, k % 9 == (int)(Pulse * 9) % 9 ? 1 : 0); l += glow * q * 5;
                    Plume(Path(Root, a, l, TCurl + hash * 5 * (1 - q), (1 - q) * (k * 5 % 7) * 4), (.5 + .5 * q) * w, (.58 + .42 * q) * eye, r, glow, k);
                }
            }
            if (q > .5) for (int ring = 2; ring >= 0; ring--) for (int i = 0; i < 9 + ring * 2; i++) { Pt c = Root + Dir(TDir - TSpread / 2 + TSpread * i / (8.0 + ring * 2), (15 + ring * 15) * TLen); Ramp r = ring == 1 ? FeV : Breast; Add(Mat.Fur, r.Line, t => t.Disc(c, 9, 8).Vol(r, 6).Dot(c + P(0, 2), r.Dark, 2)); }
            // the busy feathers right behind his head step back into shade, so the head reads first
            if (q > .5) { Pt h = Skull + P(2, -14); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int j = y * W + x; if (C.Px[j].A == 0) continue; double v = 1 - Smooth(34, 84, Math.Sqrt((x - h.X) * (x - h.X) + (y - h.Y) * (y - h.Y))); double st = Math.Floor(v * 3 + PixelCanvas.Bayer(x, y) * .999) / 3; C.Px[j] = C.Px[j].To(Rgba.Hex("12103A"), st * .62); } }
        }
        static Pt[] Path(Pt from, double dir, double len, double curl, double lift)
        {
            const int N = 12; var o = new Pt[N + 1]; o[0] = from; double d = dir, floor = Ground - 12 - lift;
            for (int i = 0; i < N; i++) { Pt nx = o[i] + Dir(d, len / N); if (nx.Y > floor && from.Y < floor) { double s = Math.Cos(d * Math.PI / 180) >= 0 ? 1 : -1; nx = new(o[i].X + s * len / N * .97, floor); d = s < 0 ? 180 : 0; } o[i + 1] = nx; d += curl / N; } return o;
        }
        void Plume(Pt[] c, double w, double eye, Ramp r, double glow, int id)
        {
            var s = Curve(c, 3); int n = s.Count; double len = 0; for (int i = 1; i < n; i++) len += (s[i] - s[i - 1]).Length; Pt e = s[^1], back = Unit(s[Math.Max(0, n - 4)] - e), heart = e + back * (w * .95);
            double Wd(double t) => t < .12 ? 1.6 : t < .8 ? 1.6 + (w - 1.6) * Math.Pow((t - .12) / .68, 1.25) : w * Math.Sqrt(Math.Max(0, 1 - Math.Pow((t - .8) / .2, 2.4)));
            int x0 = (int)Math.Max(0, s.Min(q => q.X) - w - 2), x1 = (int)Math.Min(W - 1, s.Max(q => q.X) + w + 2), y0 = (int)Math.Max(0, s.Min(q => q.Y) - w - 2), y1 = (int)Math.Min(H - 1, s.Max(q => q.Y) + w + 2), bw = x1 - x0 + 1, bh = y1 - y0 + 1; if (bw <= 0 || bh <= 0) return; var bd = new double[bw * bh]; var ba = new double[bw * bh]; var bs = new double[bw * bh]; Array.Fill(bd, 1e9);
            for (int i = 0; i + 1 < n; i++)
            {
                Pt d = s[i + 1] - s[i]; double l2 = Math.Max(1e-6, d.X * d.X + d.Y * d.Y), m = w + 4;
                for (int y = (int)Math.Max(y0, Math.Min(s[i].Y, s[i + 1].Y) - m); y <= Math.Min(y1, Math.Max(s[i].Y, s[i + 1].Y) + m); y++) for (int x = (int)Math.Max(x0, Math.Min(s[i].X, s[i + 1].X) - m); x <= Math.Min(x1, Math.Max(s[i].X, s[i + 1].X) + m); x++)
                { Pt v = new Pt(x + .5, y + .5) - s[i]; double t = Math.Clamp((v.X * d.X + v.Y * d.Y) / l2, 0, 1); Pt o = v - d * t; double dd = o.X * o.X + o.Y * o.Y; int z = (y - y0) * bw + x - x0; if (dd < bd[z]) { bd[z] = dd; ba[z] = (i + t) / (n - 1); bs[z] = d.X * v.Y - d.Y * v.X; } }
            }
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                int b = (y - y0) * bw + x - x0; if (bd[b] > 1e8) continue; double dist = Math.Sqrt(bd[b]), at = ba[b], wd = Wd(at); Pt hv = new Pt(x + .5, y + .5) - heart; double h = hv.Length; int j = y * W + x; bool inEye = h < eye + .8;
                if (dist > wd && !inEye) { if (dist < wd + 1.05 && C.Px[j].A > 0) C.Px[j] = r.Line; continue; }
                double run = at * len - dist * .9 + 400; int barb = (int)Math.Floor(run) % 6; if (!inEye && at > .16 && at < .9 && dist > wd * .66 && barb == 0) { if (C.Px[j].A > 0) C.Px[j] = r.Line; continue; }
                Rgba k;
                if (inEye)
                {
                    double z = h / eye, notch = hv.X * back.X + hv.Y * back.Y; bool ul = hv.X + hv.Y < 0; bool cut = notch > eye * .16 && Math.Abs(hv.X * back.Y - hv.Y * back.X) < eye * .11;
                    k = z > .99 ? r.Line : z > .84 ? (ul ? Gold.Light : GoldC) : z > .78 ? GoldD : z > .64 ? (ul ? Emerald : Rgba.Hex("0A5048")) : z > .38 ? (hv.X + hv.Y < -eye * .4 ? Pearl : ul ? Aqua : Rgba.Hex("2FB8C8")) : cut ? Aqua : z < .16 && ul ? Violet : Heart;
                    if (glow > .35) k = z > .99 ? r.Line : z > .8 ? Gold.Hi : z > .66 ? Rgba.Hex("7CF0B0") : z > .36 ? (glow > .7 ? White : Rgba.Hex("B8FFF4")) : z > .18 ? Aqua : Violet;
                }
                else { bool lit = bs[b] < 0; k = dist < 1.1 ? (at < .55 ? GoldD : r.Hi) : dist < 2 ? r.Line : dist > wd - 1.6 ? (lit ? r.Light : r.Dark) : barb is 1 ? r.Dark : lit && barb is 3 or 4 ? r.Light : barb == 3 ? r.Mid : lit ? r.Mid : r.Dark.To(r.Mid, .6); if (at < .4 && dist >= 1.1) k = barb < 3 ? r.Dark : r.Dark.To(r.Mid, .5); if (glow > .4 && at > .5 && barb is 3) k = r.Hi; }
                C.Px[j] = k; M[j] = Mat.Fur;
            }
        }

        // ---- fans: ribs are mirrored feather blades
        public void Fan(bool far, double dir, double open, double s = 2.0)
        {
            Pt at = far ? HandF : HandN; const double L = 39; Ramp m = far ? MirrorFar : Mirror, cl = far ? RobeFar : Robe; int n = open < .12 ? 2 : 8; double spread = 7 + open * 134;
            if (n > 2) { var sec = new List<Pt> { at }; for (int i = 0; i <= 24; i++) sec.Add(at + Dir(dir - spread / 2 + spread * i / 24, 28 * s)); Add(Mat.Cloth, cl.Line, t => { t.Shape(sec); t.Tint((x, y, _) => { Pt v = new Pt(x + .5, y + .5) - at; double rad = v.Length / s, a = ((Ang(default, v) - dir + spread / 2) % 360 + 360) % 360, f = a / spread * 14 % 2; return rad > 26.4 ? GoldC : rad is > 21 and < 22.6 && (int)(a * rad / 57.3 * 1.2) % 4 < 2 ? Aqua : rad is > 13 and < 13.8 ? GoldD : f < 1 ? cl.Dark : f < 1.3 ? cl.Light : cl.Mid; }); }); }
            for (int i = 0; i < n; i++)
            {
                double a = dir - spread / 2 + spread * i / (n - 1); Pt u = Dir(a), v = Dir(a + 90); Pt Fp(double q, double c) => at + u * (L * s * q) + v * (c * s); bool lit = v.X + v.Y > 0;
                Add(Mat.Metal, m.Line, t =>
                {
                    t.Shape([Fp(-.08, -.6), Fp(.46, -.8), Fp(.66, -4.2), Fp(.82, -4.8), Fp(.95, -2.6), Fp(1.02, 0), Fp(.95, 2.6), Fp(.82, 4.8), Fp(.66, 4.2), Fp(.46, .8), Fp(-.08, .6)]);
                    t.Tint((x, y, _) => { Pt w = new Pt(x + .5, y + .5) - at; double q = (w.X * u.X + w.Y * u.Y) / s, c = (w.X * v.X + w.Y * v.Y) / s; bool up = lit ? c < 0 : c > 0; double glare = ((q + c * 1.4 + i * 5) % 13 + 13) % 13; return q < 19 ? (Math.Abs(c) < .3 ? far ? GoldC : Gold.Light : far ? GoldD : GoldC) : Math.Abs(c) < .35 ? m.Mid : glare < 1.8 ? far ? Peacock : Aqua : glare < 2.6 ? m.Hi : Math.Abs(c) > 3.6 - Math.Max(0, q - 32) * .4 ? (up ? m.Hi : m.Mid) : up ? m.Light : m.Dark; });
                    Pt e = Fp(.78, 0); t.Spot(e, 2.3 * s, 2.3 * s, Nk).Spot(e, 1.9 * s, 1.9 * s, far ? GoldD : GoldC).Spot(e, 1.2 * s, 1.2 * s, Aqua).Spot(e, .7 * s, .7 * s, Heart); if (!far) t.Dot(Fp(.97, 0), White, 2);
                });
            }
            Add(Mat.Gold, Nk, t => t.Disc(at, 2.8 * s, 2.8 * s).Vol(Gold, 4)); 
        }
        public void HandMirror(double d) { Pt h = HandF; Add(Mat.Gold, Nk, t => t.Ribbon([h - Dir(d, 8), h + Dir(d, 14), h + Dir(d, 24)], 3, 2.6, 4).Vol(Gold, 3)); Pt c = h + Dir(d, 40); Add(Mat.Gold, Nk, t => { t.Disc(c, 18, 21, d + 90).Vol(Gold, 5); t.Spot(c, 14, 17, Nk, d + 90).Spot(c, 13, 16, Lilac, d + 90); t.Paint([c + P(-20, -6), c + P(6, -26), c + P(12, -20), c + P(-16, 6)], White); t.Paint([c + P(-12, 14), c + P(16, -10), c + P(18, -6), c + P(-8, 18)], Aqua); }); for (int i = 0; i < 8; i++) { Pt q = c + Dir(d + 90 + i * 45, 18); Add(Mat.Glow, default, t => t.Disc(q, 1.6, 1.6).Flat(Aqua)); } }

        // ---- legs
        public void Leg(bool far)
        {
            Ramp r = far ? HakamaFar : Hakama, cw = far ? ClawFar : Claw; Pt foot = far ? FootF : FootN, hip = T(far ? 4 : -3, 0); double rot = far ? TiltF : TiltN; Is = Mat.Skin; At(foot, rot, K); void Toe(double w, params double[] v) { Tube(cw, 5, [w, w * .95, .5], v); Dots(far ? GoldD : GoldC, 3, v[4] - 1.4, v[5] - 1); Line(cw.Line, v[2], v[3] - 1.4, v[2] + .5, v[3] + 1.4); }
            Toe(1.8, -1, -3, -4, -2.4, -8, .6); Toe(2.2, 0, -3, 7, -3.6, 13, .8); Toe(2.1, 0, -3, 3.4, -2.2, 8, .8); Tube(cw, 4, [2.2, 2.1, 2.7], -1, -13, 0, -8, 0, -2); Is = Mat.Gold; Hard(Gold, 3, -2.6, -7.6, 2.4, -7.6, 2.6, -5.4, -2.6, -5.4);
            var (k, a) = Ik(hip, foot + new Pt(-1 * K, -9.5 * K).Rotate(rot), 14.6 * K, 14.6 * K, -1); Pt u = Unit(a - k), n = Norm(u), dr = P(-Drag * .8 * K, 0);
            Add(Mat.Pants, r.Line, t =>
            {
                { Pt fl = Unit(P(1, n.Y * n.X > 0 ? .1 : -.1)); t.Shape([hip - P(15, 6), hip + P(15, -6), Mix(hip, k, .6) + P(19, 0), k + P(23, 0) + dr * .3, a + P(31, 0) + dr, a + P(16, 5) + dr, a + P(0, 6) + dr, a + P(-16, 5) + dr, a + P(-31, 0) + dr, k + P(-23, 0) + dr * .3, Mix(hip, k, .6) - P(19, 0)]); } t.Vol(r, 13, far ? 9 : .66);
                foreach (double s in new[] { -9.0, -6, -3, 0, 3, 6, 9 }) { t.Bend(r.Dark, hip + n * (s * .4 * K), k + P(s * .85 * K, 0) + dr * .3, a + P(s * 1.3 * K, 3) + dr); if (!far) t.Bend(r.Light, hip + n * ((s * .4 + .6) * K), k + P((s * .85 + .8) * K, 0) + dr * .3, a + P((s * 1.3 + 1) * K, 3) + dr); }
                Pt h0 = a + dr - P(31, 0), h1 = a + dr + P(31, 0); t.Band(far ? GoldD : GoldC, 1, h0 - P(-1, 9), a + dr - P(0, 3), h1 - P(1, 9)); for (int i = 0; i < 15; i++) { double z = i / 14.0; t.Dot(Mix(h0 + P(2, 0), h1 - P(2, 0), z) + P(-1, Math.Sin(z * Math.PI) * 5 - 3), i % 3 == 0 ? Pearl : far ? Peacock : Aqua, 2); }
            });
        }
        // ---- body
        void Dotted(Part t, Pt a, Pt b, double step = 7) { int n = (int)((b - a).Length / step); for (int i = 0; i <= n; i++) t.Dot(Mix(a, b, (double)i / Math.Max(1, n)), i % 2 == 0 ? Pearl : Aqua, 2); }
        public void Torso()
        {
            Pt s = P(-Drag * K, 0); Add(Mat.Cloth, RobeFar.Line, t => { t.Shape([T(7, -19), T(13, -14), T(14, -5), T(12, 3), T(15, 13) + s, T(8, 14) + s, T(7, 0)]).Vol(RobeFar, 9, 9); t.Band(GoldD, 1, T(8.6, 13) + s, T(7.8, 0)); });
            Bd(); Is = Mat.Skin; Soft(Breast, 14, -4, 1, -5, -16, 1, -22, 8, -20.5, 15, -14, 13.6, -6, 8.6, 1); for (int row = 0; row < 7; row++) for (int i = 0; i < 6; i++) { double x = -1 + i * 2.8 + row % 2 * 1.4, y = -19 + row * 2.6; Bend(Breast.Dark, x - 1.3, y - .4, x, y + 1, x + 1.3, y - .4); if (row < 4) Dots(Breast.Hi, 1, x, y - .4); }
            Is = Mat.Gold; Mute(Gold, 6, -8.6, -4.8, 1, -3, 11, -5, 10.8, 1.6, 1, 3, -8.6, 1.8); foreach (double y in new[] { -2.0, .4 }) Bend(GoldD, -8.4, y - .8, 1, y + .8, 10.8, y - 1); Ball(Gold, 6, 6, -1, 4.4, 4.4); Spot(FeG.Dark, 6, -1, 3.4, 3.4).Spot(Aqua, 6, -1, 2.7, 2.7).Spot(Heart, 6, -.8, 1.4, 1.4).Dots(White, 2, 4.8, -2.6);
            Add(Mat.Cloth, Robe.Line, t =>
            {
                Pt a = T(-14, 14) + s * 1.5, b = T(-1, 16) + s * 1.2; t.Shape([T(-9, -19), T(-1, -21), T(2.6, -16), T(1, -8), T(-1, -2), T(1.4, 4) + s * .5, b, T(-6, 13.4) + s * 1.3, a, T(-11.8, 0) + s * .4, T(-10, -10), T(-12, -15)]).Vol(Robe, 12);
                t.Bend(Robe.Dark, T(-6, -8), T(-7, 2) + s * .5, T(-9, 13) + s * 1.3).Bend(Robe.Dark, T(-9, -4), T(-10, 4) + s * .5, T(-12, 12) + s * 1.3).Bend(Robe.Light, T(-3, -4), T(-3, 4) + s * .6, T(-3.4, 13) + s * 1.2); t.Band(GoldC, 1.2, T(1.6, -16), T(0, -8), T(-1.8, -2), T(.4, 4) + s * .5, b); t.Band(GoldC, .9, a - P(0, 7), T(-6, 11) + s * 1.3, b - P(0, 8)); Dotted(t, a - P(0, 2), b - P(1, 3)); foreach (Pt c in new[] { T(-7, 6) + s, T(-3.6, -11) }) t.Spot(c, 6.6, 6.6, GoldC).Spot(c, 5, 5, FeG.Mid).Spot(c, 3.8, 3.8, Aqua).Spot(c, 2, 2, Heart);
            });
        }
        public void TorsoBack()
        {
            Pt s = P(-Drag * K, 0); Add(Mat.Cloth, Robe.Line, t => { Pt a = T(-14, 14) + s, b = T(14, 14) + s; t.Shape([T(-11, -18), T(0, -21), T(11, -18), T(10, -8), T(11, 2), b, T(4, 12.6) + s, T(0, 15) + s, T(-4, 12.6) + s, a, T(-11, 2), T(-10, -8)]).Vol(Robe, 15); t.Bend(Robe.Dark, T(-6, -2), a + P(14, 0)).Bend(Robe.Dark, T(6, -2), b - P(14, 0)).Bend(Robe.Dark, T(0, 0), T(0, 14) + s).Bend(Robe.Light, T(-8, -16), T(-7, -6)); t.Band(GoldC, .9, a - P(0, 7), T(0, 11) + s, b - P(0, 7)); Dotted(t, a - P(0, 2), b - P(0, 2)); Pt c = T(0, -11); t.Spot(c, 17, 17, Robe.Line).Spot(c, 15.6, 15.6, GoldC).Spot(c, 12.6, 12.6, FeG.Dark).Spot(c, 11.4, 11.4, Emerald).Spot(c, 8.6, 8.6, Aqua).Spot(c, 4.6, 4.6, Heart).Spot(c - P(4, 4), 2, 2, White); for (int i = 0; i < 12; i++) t.Dot(c + Dir(i * 30, 22) - P(1, 1), i % 2 == 0 ? Aqua : Lilac, 2); });
            Bd(); Is = Mat.Gold; Mute(Gold, 6, -11, -5.4, 11, -5.4, 11, .8, -11, .8); Line(GoldD, -11, -3, 11, -3).Line(GoldD, -11, -1, 11, -1); Hard(Gold, 5, 0, -2.6, -8, -8, -10, -2, -7, 2.4).Hard(Gold, 5, 0, -2.6, 8, -8, 10, -2, 7, 2.4); Ball(Gold, 4, 0, -2.4, 2.8, 2.8);
        }
        public void CollarBack() { Bd(); Is = Mat.Cloth; Mute(RobeFar, 7, -6, -17, -9, -33, -2, -28, 7, -26, 14, -31, 12, -17); Band(GoldC, .5, -8.6, -32, -2, -27.4, 7, -25.4, 13.6, -30.2); }
        public void CollarFront() { Bd(); Is = Mat.Cloth; Hard(Robe, 7, -11, -16, -14, -32, -7.5, -28, -2.4, -21, 3, -14.5, 0, -11); Band(GoldC, .6, -13.6, -31, -7.5, -27, -2.4, -20, 2.6, -14.4); for (int i = 0; i < 4; i++) Dots(Aqua, 2, -11 + i * 3, -26 + i * 2.6 + Math.Max(0, i - 1)); Bend(Robe.Dark, -10, -27, -7, -18, -4, -13); }
        const double S = 1.08; Boss Hd() => At(Skull, HeadRot, S, new(47, 58));
        public void NeckHead()
        {
            Hd(); Pt e = X(47, 52), d = e - Neck, n = Unit(P(d.Y, -d.X)), m1 = Neck + d * .32 - n * Bow, m2 = Neck + d * .74 + n * (Bow * .6);
            for (int i = 0; i < 5; i++) // crest
            { int k = new[] { 0, 4, 1, 3, 2 }[i]; Hd(); double a = 270 + HeadRot + (k - 2) * 19 * CrestW + Crest * (.6 + k * .1); Pt r0 = X(42 + k * 3, 29), m = r0 + Dir(a, 14), t0 = r0 + Dir(a - Crest * .3, 31 - Math.Abs(k - 2) * 2.4); bool lit = Amp > 0 && Math.Cos(Pulse * 6.283) > .2 || k == (int)(Pulse * 5) % 5; Ramp q = k % 2 == 0 ? FeV : FeG; Add(Mat.Fur, Nk, t => t.Ribbon([r0, m, t0], 1.6, 1.5, 3).Vol(FeT, 3)); Add(Mat.Fur, Nk, t => { t.Disc(t0, 7, 7).Vol(q, 5).Spot(t0, 3.6, 3.6, Aqua); if (lit) t.Spot(t0, 3, 3, White); else t.Dot(t0 - P(2, 2), White, 2); }); }
            Add(Mat.Fur, Body.Line, t => { Pt[] path = [Neck + P(0, 8), m1, m2, e]; t.Ribbon(path, 7.6 * K, 6.6 * K, 5.2 * K, 5.8 * K).Vol(Body, 11); var c = Curve(path, 10); for (int i = 2; i < c.Count - 2; i += 2) { Pt q = Unit(c[i + 1] - c[i - 1]), z = Norm(q); for (int j = -3; j <= 3; j++) { Pt w = c[i] + z * (j * 5 + i / 2 % 2 * 2.5); t.Bend(Body.Dark, w - z * 2.4 + q, w - q * 2, w + z * 2.4 + q); t.Dot(w + q, j > 0 ? Emerald : Body.Light); } } });
            Hd(); double op = Jaw * 22, up = -Jaw * 7; Pt hg = P(64, 53); double[] R(double g, params double[] v) { var o = new double[v.Length]; for (int i = 0; i < v.Length; i += 2) { Pt q = hg + (P(v[i], v[i + 1]) - hg).Rotate(g); o[i] = q.X; o[i + 1] = q.Y; } return o; }
            Is = Mat.Skin; if (Jaw > .1) Hard(Ramp.Of("240A2C", "3A1040", "4A1550", "6A2070", "8A3090"), 6, [62, 50, .. R(up, 80, 53), .. R(op, 78, 55), 62, 58]); Hard(Beak, 4, R(op, 64, 54, 80, 55, 78, 58.6, 65, 59));
            Is = Mat.Fur; Soft(Body, 11, 29, 46, 32, 32, 45, 24, 60, 26, 69, 35, 69, 48, 61, 59, 44, 62, 32, 57); for (int i = 0; i < 7; i++) Bend(Body.Light, 34 + i % 3 * 4, 36 + i * 3, 36 + i % 3 * 4, 38 + i * 3, 38 + i % 3 * 4, 36 + i * 3); Is = Mat.Skin; Add(Is, default, t => t.Shape(Q(34, 47, 47, 45, 50, 37, 60, 34, 69, 37, 69, 50, 61, 57, 50, 54)).Vol(Mask, 7));
            Flat(White, 52, 43, 65, 42, 63, 48, 55, 49.4); if (Eye > 0) Spot(GoldC, 60.5, 45, 3.2, 3.4).Spot(Nk, 61, 45, 1.5, 2).Dots(White, 2, 59, 43); Flat(Robe.Mid, 48, 38, 58, 35, 68, 38, 67, 42.6, 52, 43.4); if (Eye == 0) Flat(Robe.Mid, 50, 42, 66, 41, 64, 48.6, 54, 49).Bend(Nk, 50, 46, 57, 50, 66, 46); Line(Robe.Light, 50, 38, 58, 36, 67, 38.6); Band(Nk, .7, 43, 40.4, 51, 43.6, 66, 42.6); Line(Nk, 42, 43, 50, 45).Line(Nk, 45, 37.6, 51, 42).Line(Lilac, 55, 51, 63, 50).Dots(GoldC, 2, 50, 51, 53, 53);
            Hard(Beak, 7, R(up, 66, 40, 75, 41, 85, 46.6, 92, 55, 91, 60, 83, 55, 66, 54)); Line(Beak.Dark, R(up, 67, 51, 78, 51, 87, 55)).Band(Nk, .5, R(up, 74, 46, 77, 47));
            Add(Mat.Metal, Nk, t => { t.Shape(Q(44, 27, 63, 26, 77, 36, 76, 42, 70, 42, 60, 35, 45, 34)); t.Tint((x, y, _) => { double an = -HeadRot * Math.PI / 180, dx = x - Skull.X, dy = y - Skull.Y, hx = (dx * Math.Cos(an) - dy * Math.Sin(an)) / S + 47, hy = (dx * Math.Sin(an) + dy * Math.Cos(an)) / S + 58, v = hy - 27 - Math.Max(0, hx - 63) * .69; double g = ((hx + hy) % 22 + 22) % 22; return v < 1.6 ? GoldC : g < 3.4 ? White : g is > 5 and < 6.6 ? Aqua : v < 4 ? Rgba.Hex("E4DCFF") : v < 6 ? Rgba.Hex("B4ACE2") : Ultra; }); }); Band(GoldC, .7, 45, 31, 31, 39);
        }
        public void Arm(bool far, bool holds = true)
        {
            Pt s = far ? ShF : ShN; Ramp r = far ? RobeFar : Robe; var (e, h) = Ik(s, far ? HandF : HandN, 15.5 * K, 15.5 * K, far ? EF : EN); Pt u = Unit(h - e), n = Norm(u); if (n.Y < 0) n *= -1; Pt dr = P(-Drag * .7 * K, 0);
            Add(Mat.Fur, Body.Line, t => t.Ribbon([e, h], 3.2 * K, 2.8 * K).Vol(Body, 5)); Ramp hr = far ? Body.Down : Body; Add(Mat.Fur, Nk, t => t.Disc(h, 4 * K, 3.7 * K).Vol(hr, 6)); if (holds) for (int i = 0; i < 4; i++) { Pt f = h + Norm(u) * ((i - 1.5) * 4.4) + u * 3; Add(Mat.Fur, Body.Line, t => t.Disc(f, 3.4, 2.8).Vol(hr, 3)); }
            foreach (double q in new[] { 11.5, 17 }) { Pt b = h - u * q; Add(Mat.Gold, Nk, t => t.Ribbon([b - u * 1.6, b + u * 1.6], 9, 9).Vol(Gold, 4)); }
            Add(Mat.Cloth, r.Line, t =>
            {
                Pt c = h - u * (8.6 * K), low = c + P(-2.5 * K, 14 * K) + dr, low2 = Mix(e, h, .1) + P(-3 * K, 11 * K) + dr; if (Math.Abs(u.X) < .45) { double sg = far ? 1 : -1; low = c + P(sg * 10 * K, (u.Y > 0 ? 2.5 : 10) * K) + dr; low2 = Mix(e, h, .1) + P(sg * 8 * K, (u.Y > 0 ? 3 : 9) * K) + dr; } else if (far) { low = c + P(2.5 * K, 14 * K) + dr; low2 = Mix(e, h, .1) + P(3 * K, 11 * K) + dr; }
                t.Shape([Mix(e, h, .1) - n * 10, c - n * 10, c + n * 7, low, low2, e + n * 10]); t.Ribbon([s, Mix(s, e, .5), e, Mix(e, c, .6)], 5 * K, 4.8 * K, 4.6 * K, 4 * K); t.Vol(r, 11, far ? 9 : .62); t.Bend(r.Dark, Mix(s, e, .5), e, Mix(low, low2, .6)).Bend(r.Dark, Mix(s, e, .8), Mix(e, c, .3), Mix(low, low2, .3)).Bend(r.Light, e + u * 4, Mix(low, low2, .45)); t.Band(far ? GoldD : GoldC, 1.3, c - n * 9, c + n * 7, low); Dotted(t, c - u * 5, low - u * 4, 6);
            });
        }
    }

    public override PixelCanvas Frame(int i)
    {
        var g = new Bird { Light = Unit(P(-.5, -.8)) }; Action<PixelCanvas> fx = null;
        void FromBehind(bool mirror, double md) { if (mirror) g.HandMirror(md); else g.Fan(true, md, 0); g.Arm(true); g.Leg(true); g.Leg(false); g.CollarBack(); g.TorsoBack(); g.NeckHead(); g.Arm(false, false); g.Tail(); }
        void Facing(double nd, double no, double fd, double fo, double s, bool fansFirst) { g.Tail(); if (fansFirst) { g.Fan(true, fd, fo, s); g.Arm(true); g.Fan(false, nd, no, s); g.Arm(false); } g.CollarBack(); g.Leg(true); g.Leg(false); g.Torso(); g.NeckHead(); g.CollarFront(); if (!fansFirst) { g.Arm(true); g.Fan(true, fd, fo, s); g.Fan(false, nd, no, s); g.Arm(false); } }
        switch (i)
        {
            case 0: // back turned. he has not noticed you, or says so
                g.HandF = P(226, 150); g.EF = -1; g.HandN = P(128, 216); g.EN = 1; g.HeadRot = -10; g.TDir = 128; g.TSpread = 34; g.TCurl = 40; g.TLen = .92; g.TW = .16; g.Pulse = .1; g.Amp = 0; g.TOff = P(4, 12); g.Eye = 0; FromBehind(true, -58); break;
            case 1: // the mirror agrees with him
                g.HandF = P(222, 140); g.EF = -1; g.HandN = P(126, 212); g.HeadRot = 2; g.TDir = 126; g.TSpread = 36; g.TCurl = 42; g.TLen = .92; g.TW = .16; g.Pulse = .5; g.Amp = 0; g.TOff = P(4, 12); g.Crest = 4; FromBehind(true, -66); fx = o => o.Star(P(250, 86), 12, White, Aqua); break;
            case 2: // a look over the shoulder, and round he goes
                g.Hip = P(168, 224); g.Lean = -8; g.HeadRot = -4; g.HandF = P(232, 186); g.HandN = P(114, 176); g.TDir = 150; g.TSpread = 44; g.TCurl = 36; g.TLen = .86; g.TW = .22; g.Pulse = .3; g.Amp = 0; g.Drag = 2; g.Crest = -14; g.FootN = P(144, 302); g.FootF = P(190, 302); Facing(206, .0, -20, .12, 1.7, false); break;
            case 3: // shut like a jewel box, fans crossed over his face
                g.Hip = P(164, 230); g.Lean = 6; g.HeadD = P(12, -22); g.HeadRot = 14; g.Eye = 0; g.HandN = P(168, 184); g.EN = 1; g.HandF = P(150, 178); g.EF = 1; g.TDir = 222; g.TSpread = 34; g.TLen = .95; g.TW = .5; g.Pulse = .1; g.Amp = .5; g.CrestW = .4; Facing(-58, .34, -122, .34, 1.7, false); break;
            case 4: // the light runs up the closed tail
                g.Hip = P(164, 236); g.Lean = 8; g.HeadD = P(12, -18); g.HeadRot = 20; g.Eye = 0; g.HandN = P(170, 194); g.HandF = P(148, 188); g.EF = 1; g.TDir = 256; g.TSpread = 40; g.TLen = 1.02; g.TW = .62; g.Pulse = 0; g.Amp = 1; g.CrestW = .3; Facing(-50, .4, -130, .4, 1.7, false); break;
            case 5: // half a wheel, one eye over the edge
                g.Hip = P(160, 226); g.Lean = 0; g.HeadD = P(8, -28); g.HeadRot = 6; g.HandN = P(104, 196); g.HandF = P(218, 196); g.TSpread = 116; g.TLen = 1; g.TW = .9; g.Pulse = .2; g.Amp = 1; Facing(196, .6, -16, .6, 1.7, false); break;
            default: // the wheel
                bool b = i == 7; g.HeadD = b ? P(8, -32) : P(4, -36); g.HeadRot = b ? 2 : -12; g.Lean = b ? -3 : -6; g.HandN = b ? P(88, 164) : P(86, 156); g.HandF = b ? P(234, 164) : P(234, 156); g.EN = 1; g.EF = -1; g.TSpread = 214; g.TLen = .87; g.TW = 1; g.Pulse = b ? .22 : 0; g.Amp = 1; g.CrestW = b ? 1.1 : 1.3; g.Jaw = 0; g.Drag = b ? 0 : .6; g.FootN = P(136, 302); g.FootF = P(186, 302); Facing(b ? 218 : 226, .9, b ? -38 : -46, .9, 1.72, false); break;
        }
        g.Floor(); double k = i < 3 ? .8 : 1; g.Grade((x, y, c, m) => { double u = Math.Clamp((y - 180) / 160.0, 0, 1); return c.Mul(k, k, k).To(Rgba.Hex("180C38"), u * .24); });
        g.Rim(-1, 0, i >= 5 ? Pearl : Aqua, 1); g.Rim(1, 0, Ultra, 2); g.Rim(0, -1, i >= 5 ? White : Aqua, 1); g.Ink(Nk); g.Floor(); if (fx != null) { var o = new PixelCanvas(320, 320); fx(o); g.C.Blit(o, 0, 0); } return g.C;
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H); var Dk = Stage.Pal("05040E", "0B0818", "140E28", "21173E", "33245C", "4C388A", "7A62C0", "B9A8E8"); var Tl = Stage.Pal("05040E", "071A24", "0A3440", "0E5C68", "149A98", "4FE8E0", "D8FFF8"); var Vi = Stage.Pal("05040E", "160C30", "2A1846", "45248A", "6B35C9", "A45CFF", "E4D0FF"); var Go = Stage.Pal("140A08", "4A2A14", "A8682A", "F2B63C", "FFF6CC");
        s.Z = 1; s.Field(0, 0, W, 300, Vi, (x, y) => { double d = Math.Sqrt(Math.Pow((x - 220) / 300, 2) + Math.Pow((y - 190) / 220, 2)); return .08 + .42 * Math.Pow(Math.Max(0, 1 - d), 1.4) + (Fbm(x * .01, y * .02, 5) - .5) * .12; });
        // an LED wall of dots, every ring a little brighter, like one feather eye the size of a house
        s.Z = .95; for (int r = 1; r < 26; r++) { double rad = 14 + r * 11; int n = (int)(rad * 6.283 / 11); for (int k = 0; k < n; k++) { double a = k * 6.2832 / n, x = 220 + Math.Cos(a) * rad, y = 176 + Math.Sin(a) * rad; if (y > 290 || x > 440 || y < 6) continue; int band = r % 7; var p = band < 3 ? Tl : band < 5 ? Vi : band == 5 ? Go : Vi; double t = (band == 1 ? .74 : band == 5 ? .62 : .42) * (1 - r / 34.0); s.Disc(x, y, 2.9, 2.9, p, (u, v) => t - (u + v) * .08); } }
        // truss arch with round lamps
        s.Z = .8; for (int k = 0; k < 2; k++) for (int n = 0; n <= 80; n++) { double a = Math.PI + n * Math.PI / 80, rx = 236 - k * 16, ry = 196 - k * 16; double x = 220 + Math.Cos(a) * rx, y = 206 + Math.Sin(a) * ry; s.Disc(x, y, 3, 3, Dk, (u, v) => .5 - v * .16); if (k == 0 && n % 3 == 0) { double b = a + .04; s.Line(Dk, .38, .8, x, y, 220 + Math.Cos(b) * (rx - 16), 206 + Math.Sin(b) * (ry - 16)); s.Line(Dk, .38, .8, x, y, 220 + Math.Cos(b - .08) * (rx - 16), 206 + Math.Sin(b - .08) * (ry - 16)); } }
        s.Rect(-20, 200, 12, 100, Dk, .4); s.Rect(438, 200, 5, 100, Dk, .4); s.Rect(450, 200, 5, 100, Dk, .4); for (int y = 204; y < 300; y += 12) s.Line(Dk, .34, .8, 440, y, 453, y + 10);
        // stacks of round speakers
        void Cab(double x, double y, double w, double h, double t) { s.Box(x, y, w, h, Dk, t, .12); double r = Math.Min(w, h) * .42; s.Disc(x + w / 2, y + h / 2, r, r, Dk, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .88 ? t + .22 - (u + v) * .1 : d > .36 ? t - .06 + (u + v) * .1 + ((int)(d * 16) % 3 == 0 ? .05 : 0) : t + .1 - (u + v) * .14; }); if (t > .2) for (int k = 0; k < 16; k++) s.Disc(x + w / 2 + Math.Cos(k * .3927) * r * .96, y + h / 2 + Math.Sin(k * .3927) * r * .96, 1.4, 1.4, k % 2 == 0 ? Tl : Vi, (_, _) => .8); }
        s.Z = .6; for (int r = 0; r < 4; r++) { Cab(-26, 296 - (r + 1) * 58, 58, 58, .28); if (r < 2) Cab(34, 296 - (r + 1) * 46, 46, 46, .26); Cab(566, 296 - (r + 1) * 58, 58, 58, .15); if (r < 3) Cab(508, 296 - (r + 1) * 58, 58, 58, .15); if (r < 2) Cab(462, 296 - (r + 1) * 46, 46, 46, .15); }
        // round podium, dotted light in rings
        s.Z = .3; s.Field(0, 296, W, 64, Dk, (x, y) => .2 + (y - 296) * .001 + (y < 298 ? .2 : 0)); foreach (var (rx, ry, y) in new[] { (208.0, 30.0, 340.0), (166, 22, 336) }) { s.Disc(220, y + 9, rx, ry, Dk, (u, v) => .14 - Math.Abs(u) * .06); s.Disc(220, y, rx, ry, Vi, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .95 ? .66 : .36 + (1 - d) * .16 + ((int)(d * 18) % 4 == 0 ? .08 : 0); }); int n = (int)(rx / 2.6); for (int k = 0; k < n; k++) { double a = k * 6.2832 / n; s.Disc(220 + Math.Cos(a) * rx * .97, y + Math.Sin(a) * ry * .97, 2, 1.4, k % 3 == 0 ? Go : Tl, (_, _) => .86); } }
        s.Light(220, 190, 260, 200, .14, .5, .96); s.Edge(0, -1, .14, .5, .7); s.Shift((x, y, z) => -.1 * Smooth(420, 580, x)); var o = s.Resolve();
        foreach (var (x, a, c) in new[] { (60.0, 62.0, Aqua), (108, 74, Ultra), (332, 106, Ultra), (380, 118, Aqua), (10, 48, Violet) }) { double y = 206 - 196 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((x - 220) / 236, 2))); o.Beam(P(x, y), P(x, y) + Dir(a - 5, 360), P(x, y) + Dir(a + 5, 360), c, .3, .8); o.Ellipse(P(x, y), 6, 6, c); o.Ellipse(P(x, y), 3.4, 3.4, White); }
        o.Glow(220, 200, 220, 170, Ultra, .22); o.Glow(220, 338, 200, 26, Aqua, .3); return o;
    }
    public override PixelCanvas Front()
    {
        var s = new Stage(W, H); var K = Stage.Pal("05040E", "0B0818", "150E2A", "2A1846", "6B35C9", "4FE8E0", "D8FFF8"); s.Z = .4; double[] V(params Pt[] p) => [.. p.SelectMany(q => new[] { q.X, q.Y })];
        for (int i = 0; i < 40; i++) { double x = i * 17 - 8 + Rnd(i, 1) * 8, y = 354 + Rnd(i, 2) * 6; s.Disc(x, y + 7, 11, 13, K, (u, v) => .2 + (v < -.66 ? .22 : 0)); }
        var tips = new List<(Pt a, Pt b, int c)>(); foreach (var (x, y, t, c) in new[] { (18.0, 312.0, -8.0, 0), (46, 326, 10, 1), (74, 336, -6, 2), (352, 338, 8, 1), (386, 330, -10, 0), (424, 338, 6, 2), (470, 330, -6, 0), (512, 336, 12, 1), (552, 326, -8, 2), (592, 330, 6, 0), (624, 314, -10, 1) }) { Pt a = P(x, y), d = Dir(-90 + t); s.Line(K, .22, 5, V(a - d * 60, a)); s.Disc(x, y, 6, 6, K, (u, v) => .22 + (v < -.4 ? .2 : 0)); tips.Add((a + d * 6, a + d * 30, c)); }
        s.Edge(0, -1, .3, 0, 1); var o = s.Resolve(); foreach (var (a, b, c) in tips) { var (o1, o2) = c == 0 ? (Peacock, Aqua) : c == 1 ? (Violet, Ultra) : (GoldD, GoldC); if (a.X > 430) (o1, o2) = (Rgba.Hex("2A1846"), o1); o.Limb(a, b, 3.4, 3.4, o1); o.Limb(a, b, 2, 2, o2); if (a.X < 430) o.Limb(a + (b - a) * .1, a + (b - a) * .9, .8, .8, White); }
        // confetti, all of it round
        for (int i = 0; i < 46; i++) { double x = Rnd(i, 5) * (i % 4 == 0 ? 640 : 420), y = Rnd(i, 6) * 330; if (x is > 110 and < 330 && y > 40) continue; double r = 1.4 + Rnd(i, 7) * 2; o.Ellipse(P(x, y), r, r * (.5 + Rnd(i, 8) * .5), new[] { Emerald, Aqua, Violet, GoldC, Lilac }[i % 5]); } return o;
    }
    public override PixelCanvas Flash(int i)
    {
        // The drop: thick rings of bass, dots riding on them, feather eyes thrown to the edge.
        var o = new PixelCanvas(W, H); Pt c = P(220, 176); void Ring(double r, double w, Rgba col) { for (int y = Math.Max(0, (int)(c.Y - r - w)); y < Math.Min(H, c.Y + r + w + 1); y++) for (int x = Math.Max(0, (int)(c.X - r - w)); x < Math.Min(W, c.X + r + w + 1); x++) { double d = Math.Sqrt((x - c.X) * (x - c.X) + (y - c.Y) * (y - c.Y)); if (Math.Abs(d - r) <= w) o.Px[y * W + x] = col; } }
        void Dots(double r, int n, double size, double off, params Rgba[] cs) { for (int k = 0; k < n; k++) { Pt p = c + Dir(k * 360.0 / n + off, r); o.Ellipse(p, size + 1.4, size + 1.4, Night); o.Ellipse(p, size, size, cs[k % cs.Length]); if (size > 3) o.Ellipse(p - P(size * .3, size * .3), size * .34, size * .34, White); } }
        void Eye(Pt p, double r) { o.Ellipse(p, r + 2, r + 2, Night); o.Ellipse(p, r, r, GoldC); o.Ellipse(p, r * .8, r * .8, FeG.Mid); o.Ellipse(p, r * .62, r * .62, Aqua); o.Ellipse(p, r * .32, r * .32, Heart); o.Ellipse(p - P(r * .36, r * .36), r * .14, r * .14, White); }
        switch (i)
        {
            case 0: foreach (var (r, col) in new[] { (186.0, Night), (182, Violet), (160, Night), (156, GoldC), (146, Emerald), (128, Aqua), (104, White) }) o.Ellipse(c, r, r, col); Dots(171, 40, 5, 0, Aqua, Pearl); break;
            case 1: Ring(196, 15, Night); Ring(196, 12, Ultra); Ring(196, 4, White); Ring(164, 7, Night); Ring(164, 5, Aqua); Dots(228, 44, 5, 3, GoldC, Aqua, Ultra); for (int k = 0; k < 12; k++) Eye(c + Dir(k * 30 + 15, 254), 13); break;
            case 2: Ring(236, 7, Night); Ring(236, 5, Violet); Ring(206, 3, Aqua); Dots(262, 48, 4, 0, Aqua, Pearl, GoldC); Dots(180, 44, 2.6, 4, Emerald, Ultra); for (int k = 0; k < 12; k++) Eye(c + Dir(k * 30, 292 + k % 2 * 14), 10); break;
            default: Dots(204, 56, 1.8, 2, Aqua, Ultra); Dots(246, 60, 2.2, 0, GoldC, Violet, Aqua); Dots(290, 66, 1.8, 3, Emerald, Lilac); break;
        }
        for (int y = 0; y < H; y++) for (int x = 400; x < W; x++) if (1 - Smooth(400, 470, x) <= PixelCanvas.Bayer(x, y)) o.Px[y * W + x] = Rgba.Clear; return o;
    }
}

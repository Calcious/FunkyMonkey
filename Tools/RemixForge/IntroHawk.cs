using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Synth Hawk. A line of light, two folded wings, then all of them at once, and the keytar.</summary>
public sealed class IntroHawk : Intro
{
    static readonly Rgba Nk = Rgba.Hex("080A1A"), Night = Rgba.Hex("0A0B24"), Pink = Rgba.Hex("FF3DA5"), Cyan = Rgba.Hex("35E6FF"), Ice = Rgba.Hex("D6FBFF"), White = Rgba.Hex("FFFFFF"), DeepCyan = Rgba.Hex("1A8FC8"), Violet = Rgba.Hex("5B2BC4");
    static readonly Ramp Blue = Ramp.Of("0C1030", "1C2260", "2E3C96", "4C6AD0", "8FD8FF"), Dark = Ramp.Of("080A1A", "10143A", "1C2456", "2E3C96", "4C6AD0"), Vio = Ramp.Of("120C34", "2A1A74", "4A2BA8", "7A52E0", "C4A8FF"), Rose = Ramp.Of("3A0A3C", "8A1A78", "E0369C", "FF7AC8", "FFD0EC"), Pale = Ramp.Of("2A2A5A", "8A98CC", "C4D4F0", "EAF4FF", "FFFFFF"),
        Chrome = Ramp.Of("10142C", "46547E", "8FA3C8", "CFE0F4", "FFFFFF"), ChromeFar = Ramp.Of("0C1024", "26304E", "46547E", "7486B0", "A4B8DC"), Glove = Ramp.Of("080A1A", "161A38", "2A3058", "4A5488", "8FA3C8"), Beak = Ramp.Of("4A2410", "B0621F", "F2B134", "FFD873", "FFF3C0"), Claw = Ramp.Of("0C1030", "1A8FC8", "35E6FF", "D6FBFF", "FFFFFF");

    sealed class Hawk : Boss
    {
        public const double K = 2.6; public Pt Hip = new(152, 196), Head = new(178, 100), FootN = new(128, 300), FootF = new(188, 300), HandN = new(130, 214), HandF = new(200, 190); public double Lean = 4, HeadRot = 0, EN = 1, EF = 1, Glow = .5, Drag = 0, Crest = 0, CrestOpen = 0, TiltN = 0, TiltF = 0;
        /// <summary>Wing: leading edge, fan, length.</summary>
        public double NW = 122, NF = -24, NL = 1, FW = 112, FF = -18, FL = .92, Lit = -9; public bool Cry;
        Rgba Laser => Glow < .3 ? DeepCyan : Glow < .8 ? Cyan : Ice;
        public Boss Body() => At(Hip, Lean, K); public Pt T(double x, double y) { Body(); return X(x, y); }
        Pt ShN => T(-9, -23); Pt ShF => T(12, -24); Pt Neck => T(5, -28);

        public void Wing(bool far, double sc = 1.85)
        {
            double a = far ? FW : NW, fan = far ? FF : NF, len = far ? FL : NL, open = Math.Min(1, Math.Abs(fan) / 80); Pt root = far ? T(6, -23) : T(-8, -22); double sg = Math.Sign(fan), S = sc; Pt wrist = root + Dir(a - sg * open * 14, (8 + 20 * open) * len * S); Ramp main = far ? Dark : Blue, cov = far ? Dark : Vio; const int n = 10; Is = Mat.Fur;
            for (int i = n - 1; i >= 0; i--)
            {
                double u = i / (n - 1.0), d = a + fan * Math.Pow(u, .9), l = (54 - i * 2.7 - (i == 0 ? 3 : 0)) * len * (1 - open * .04) * S; Pt b = Mix(wrist, root, u * .85), dir = Dir(d), nn = Dir(d + 90); double w = (2.7 + open * 1.9) * S; bool pink = i % 3 == 2; double lit = 1 - Math.Min(1, Math.Abs(Lit - i) / 1.4); Ramp r = pink ? far ? Vio : Rose : main;
                Add(Mat.Fur, main.Line, t =>
                {
                    t.Shape([b - nn * w * .5, b + dir * l * .55 - nn * w, b + dir * (l * .86) - nn * w * .9, b + dir * l, b + dir * (l * .74) + nn * w, b + dir * l * .4 + nn * w * .9, b + nn * w * .5]).Vol(r, 5);
                    for (int q = 0; q < 7; q++) { Pt m = b + dir * l * (.4 + q * .075); t.Stroke(r.Dark, m, m + dir * 7 + nn * w); t.Stroke(r.Dark, m, m + dir * 6 - nn * w); }
                    t.Paint([b + dir * l * .5 - nn * w * .5, b + dir * l * .62 - nn * w * .15, b + dir * l * .56 - nn * w], main.Line);
                    Rgba shaft = lit > .6 ? White : lit > .1 ? Ice : pink ? far ? Vio.Light : Rose.Hi : far ? DeepCyan : Glow > .7 ? Cyan : DeepCyan; t.Band(lit > .1 ? Cyan : r.Line, 1.3, b + dir * l * .3, b + dir * l * .96); t.Stroke(shaft, b + dir * l * .3, b + dir * (l * .96)); if (!far) t.Stroke(shaft, b + dir * l * .3 + P(0, 1), b + dir * (l * .9) + P(0, 1));
                    t.Paint([b + dir * l * .9 - nn * w, b + dir * l, b + dir * l * .86 + nn * w * .8, b + dir * l * .93], pink ? far ? Rose.Dark : White : far ? DeepCyan : lit > .1 ? White : Cyan);
                });
            }
            for (int row = 0; row < 2; row++) for (int i = 6; i >= 0; i--)
            {
                double u = i / 6.0, d = a + fan * (.06 + u * .82), l = ((row == 0 ? 27 : 16) - i * 1.6) * len * S; Pt b = Mix(wrist, root, u * .9), dir = Dir(d), nn = Dir(d + 90); double w = (2.4 + open * 1.7) * S; Ramp r = row == 0 ? cov : far ? Dark : Blue;
                Add(Mat.Fur, r.Line, t => { t.Shape([b - nn * w * .7, b + dir * l * .7 - nn * w, b + dir * l, b + dir * l * .7 + nn * w, b + nn * w * .7]).Vol(r, 4); t.Stroke(r.Dark, b + dir * l * .3, b + dir * l * .9); t.Dot(b + dir * (l - 4), row == 0 ? far ? Vio.Light : Pink : far ? DeepCyan : Cyan, 2); });
            }
            Ramp ch = far ? ChromeFar : Chrome; Add(Mat.Metal, Nk, t => { Pt e = wrist + Dir(a, 14 * len * S); Pt m = Mix(root, wrist, .6) + Dir(a - sg * 90, 1.5 * open * S); t.Ribbon([root, m, wrist, e], 3.4 * S, 3.2 * S, 3 * S, .8).Vol(ch, 5); t.Band(far ? DeepCyan : Laser, .8, Mix(root, wrist, .25), m, wrist, Mix(wrist, e, .5)); t.Disc(wrist, 3.6 * S, 3.6 * S).Spot(wrist, 3.4 * S, 3.4 * S, ch.Mid).Spot(wrist - P(1, 1), 2.4 * S, 2.4 * S, ch.Light).Spot(wrist, 1.2 * S, 1.2 * S, far ? DeepCyan : Laser); });
        }

        public void Leg(bool far)
        {
            Ramp th = far ? Dark : Blue, ch = far ? ChromeFar : Chrome; Pt hip = T(far ? 6 : -4, 0), foot = far ? FootF : FootN; double rot = far ? TiltF : TiltN; Pt F(double x, double y) => foot + new Pt(x * K, y * K).Rotate(rot); var (knee, ank) = Ik(hip, F(-5, -15), 18.5 * K, 18.5 * K, -1); Rgba g = far ? DeepCyan : Laser;
            void Toe(double w, Pt a, Pt b, Pt c) { Add(Mat.Metal, Nk, t => { t.Ribbon([a, b, c], w * K, w * .9 * K, 1).Vol(ch, 5); Pt n = Mix(a, b, .5); t.Stroke(ch.Line, n - P(0, 5), n + P(2, 5)); t.Paint([Mix(b, c, .15) - P(0, 5), c, Mix(b, c, .1) + P(0, 5)], g); t.Stroke(White, Mix(b, c, .3) - P(0, 1), Mix(b, c, .8) - P(0, 1)); }); }
            Toe(1.9, F(-1, -2), F(-5, -3), F(-10, 1.4)); Toe(2.3, F(0, -2), F(8, -4), F(14, 1.4)); Toe(2.3, F(0, -2), F(4, -3), F(8, 1.4));
            Add(Mat.Metal, Nk, t => { Pt c = F(0, -1); t.Ribbon([ank, Mix(ank, c, .5), c], 3.4 * K, 2.4 * K, 3 * K).Vol(ch, 6); t.Band(g, .8, Mix(ank, c, .25), Mix(ank, c, .75)); Pt n = Norm(Unit(c - ank)); foreach (double q in new[] { .2, .8 }) t.Stroke(ch.Line, Mix(ank, c, q) - n * 9, Mix(ank, c, q) + n * 9); });
            Add(Mat.Pants, Nk, t => { t.Ribbon([knee, Mix(knee, ank, .5), ank], 5.2 * K, 4.4 * K, 3.2 * K).Vol(Dark, 9); t.Band(far ? Vio.Dark : Pink, .9, Mix(knee, ank, .15) + P(4, 0), Mix(knee, ank, .85) + P(3, 0)); Pt n = Norm(Unit(ank - knee)); foreach (double q in new[] { .45, .7 }) t.Stroke(Dark.Light, Mix(knee, ank, q) - n * 14, Mix(knee, ank, q) + n * 14); });
            Add(Mat.Metal, Nk, t => t.Disc(ank, 3.8 * K, 3.6 * K).Vol(ch, 7).Spot(ank, 1.4 * K, 1.4 * K, ch.Line).Spot(ank, .8 * K, .8 * K, g));
            Add(Mat.Fur, th.Line, t =>
            {
                Pt u = Unit(knee - hip), n = Norm(u); if (n.X > 0) n *= -1; Pt E(double s, double k) => knee + u * (k * K) + n * (s * K);
                t.Shape([hip + n * 22, Mix(hip, knee, .5) + n * 23, E(8.8, 0), E(8, 6), E(5, 2.4), E(4, 8), E(1.4, 3), E(-1, 7.4), E(-3, 2.4), E(-5, 5.4), E(-6.8, -2), Mix(hip, knee, .4) - n * 21, hip - n * 19]).Vol(th, 13);
                for (int r = 0; r < 3; r++) for (int c = 0; c < 4; c++) { Pt m = Mix(hip, knee, .32 + r * .24) + n * ((c - 1.5 + r % 2 * .5) * 10); t.Bend(th.Dark, m - n * 5 - u * 4, m + u * 4, m + n * 5 - u * 4); t.Stroke(th.Light, m - n * 4 - u * 6, m + u * 1); }
            });
        }
        public void Skirt()
        {
            for (int i = 3; i >= 0; i--)
            {
                double x = -12 + i * 6, sw = -Drag * (.6 + (2 - i) * .2) + (i - 1) * 1.8, len = i == 0 ? 24 : i == 3 ? 21 : 15; Pt a = T(x, -3), b = T(x + 7.4, -3), o = P(sw * K, 0); Ramp r = i == 3 ? Dark : Blue; Pt q = a + o + P(-3, len * .72 * K), e = Mix(a, b, .35) + o * 1.2 + P(0, len * K), f = b + o + P(1, len * .7 * K);
                Add(Mat.Cloth, Dark.Line, t => { t.Shape([a, b, f, e, q]).Vol(r, 8, 9); t.Band(i is 1 or 2 ? Pink : Cyan, .9, q - P(0, 2), e - P(0, 3), e - P(0, 3), f - P(0, 2)); t.Stroke(r.Dark, Mix(a, b, .4), Mix(a, e, .8)); t.Stroke(r.Light, Mix(a, b, .5), Mix(b, e, .8)); });
            }
        }
        public void Torso()
        {
            Body(); Is = Mat.Cloth; Mute(Blue, 15, -9, 2, -10, -8, -14, -20, -10, -29, 2, -32, 14, -29, 18, -19, 14, -9, 10.5, 2); Line(Blue.Dark, -8, -4, -6, -14, -10, -20).Line(Blue.Light, -5, -4, -3, -13, -6, -22).Line(Dark.Dark, -9, -12, -3, -9);
            Is = Mat.Skin; Hard(Pale, 10, 0, -32, 13, -30, 17, -20, 13, -10, 8, -3, 3, -14); for (int r = 0; r < 4; r++) for (int c = 0; c < 3; c++) { double x = 5 + c * 4 + r % 2 * 2 - r * .3, y = -25 + r * 5; if (y > -8 && c != 1) continue; Bend(Pale.Dark, x - 2, y - 1.6, x, y + 1, x + 2, y - 1.6); }
            Band(Cyan, .5, 0, -31, 3, -14, 8, -4).Band(Violet, .4, 17, -20, 13, -10, 8, -4); Line(White, 1, -28, 3.4, -15);
            Is = Mat.Metal; Mute(Glove, 6, -10.5, -5.5, 12.5, -5.5, 12, .6, -10.4, .6); Line(Cyan, -10, -3.8, -1, -3.8).Line(Cyan, 11, -3.8, 12, -3.8);
            Hard(Chrome, 5, 0, -7, 11, -7, 11, 2, 0, 2); Flat(Night, 1, -6, 10, -6, 10, 1, 1, 1); for (int i = 0; i < 5; i++) { double h = 1 + Rnd(i, (int)(Lit * 3) + 40) * 5; Flat(i > 2 ? Pink : Cyan, 1.6 + i * 1.7, 1 - h, 2.7 + i * 1.7, 1 - h, 2.7 + i * 1.7, .8, 1.6 + i * 1.7, .8); }
        }
        public void Arm(bool far, int hand = 0, double handDeg = double.NaN)
        {
            Pt s = far ? ShF : ShN; Ramp sl = far ? Dark : Blue, ch = far ? ChromeFar : Chrome; var (e, h) = Ik(s, far ? HandF : HandN, 15.5 * K, 15.5 * K, far ? EF : EN); Pt u = Unit(h - e), n = Norm(u); double sd = far ? -1 : 1;
            Add(Mat.Cloth, sl.Line, t => { t.Ribbon([s, Mix(s, e, .5), e], 5.8 * K, 5.4 * K, 4.4 * K).Vol(sl, 9); Pt v = Norm(Unit(e - s)); foreach (double q in new[] { .5, .75 }) t.Bend(sl.Dark, Mix(s, e, q) - v * 14, Mix(s, e, q + .06), Mix(s, e, q) + v * 14); });
            Add(Mat.Metal, Nk, t => { t.Shape([e - u * 3 + n * sd * 8, e - u * 22 + n * sd * 19, Mix(e, h, .5) + n * sd * 11]); t.Ribbon([e - u * 3, Mix(e, h, .4), h - u * 5], 4.8 * K, 5.2 * K, 3.6 * K).Vol(ch, 8); t.Band(far ? DeepCyan : Laser, .9, Mix(e, h, .12), Mix(e, h, .7)); foreach (double q in new[] { .3, .8 }) t.Stroke(ch.Line, Mix(e, h, q) - n * 15, Mix(e, h, q) + n * 15); t.Dot(Mix(e, h, .5) + n * 7, ch.Line, 2); });
            if (hand >= 0) Hand(h, double.IsNaN(handDeg) ? Ang(e, h) : handDeg, far, hand);
        }
        /// <summary>0 fist, 1 open talons, 2 on the keys.</summary>
        public void Hand(Pt h, double a, bool far, int kind)
        {
            Ramp r = far ? Dark : Glove; At(h, a, K); if (kind > 0) foreach (var (d, l) in kind == 1 ? new[] { (-46.0, 9.0), (-14.0, 12.0), (18.0, 11.0), (50, 8) } : [ (-30.0, 7), (-6.0, 8.6), (18, 8.4), (42, 7) ]) { Pt p1 = Dir(d, 2), p2 = Dir(d, l * .6), p3 = Dir(d + (kind == 1 ? 14 : 34), l); Is = Mat.Metal; Tube(far && kind == 1 ? Claw : Claw, 3, [1.8, 1.6, .5], p1.X, p1.Y, p2.X, p2.Y, p3.X, p3.Y); }
            Is = Mat.Skin; Ball(r, 7, 0, 0, 5, 4.4); if (kind == 0) for (int i = 0; i < 4; i++) Tube(r, 4, [1.4, 1.3], 1 + i * .3, -3.6 + i * 2.3, 4.4, -3 + i * 2); foreach (double y in new[] { -2.0, 0, 2 }) Spot(far ? Cyan : Laser, -1, y, .7, .7);
        }
        public void Plate(bool far)
        {
            Pt s = far ? ShF : ShN; Ramp r = far ? ChromeFar : Chrome; double dx = ((far ? HandF : HandN) - s).X / K; At(s, far ? Lean * .4 : Lean * .7 + Math.Clamp(dx * .4, -14, 14), K * (far ? .6 : .86), default, far); Is = Mat.Metal;
            Mute(far ? Dark : Vio, 6, -9, 1, -14, 7, -3, 11, 7, 9, 9, 1); Band(far ? Vio.Mid : Pink, .5, -12, 6, -3, 9, 7, 7);
            Hard(r, 8, -9, 4, -22, -9, -7, -10, 4, -9, 11, -1, 9, 4, -1, 6); Flat(r.Dark, -21, -8.6, -9, -2, 9, 2, 9, 4, -1, 6, -9, 4); Flat(r.Mid, -15, -5, -9, -2, 9, 2, 8.6, 3.4, -1, 4.6, -8, 2.6); Band(far ? DeepCyan : Laser, .5, -14, -6, -2, -3, 9, 0); Line(r.Hi, -20, -8.6, -7, -9, 4, -8, 9, -2);
        }
        public void Throat() { Is = Mat.Fur; Body(); Pt a = Neck + P(-3, 8), b = Mix(Neck, Head, .55), c = Head + P(3, -6); Add(Is, Blue.Line, t => { t.Ribbon([a, b, c], 8.6 * K, 7.4 * K, 7 * K).Vol(Blue, 14); for (int i = 0; i < 5; i++) { Pt q = Mix(a, c, .2 + i * .15); t.Bend(Blue.Dark, q - P(14, 2), q + P(0, 5), q + P(14, 0)); } }); }
        public void Skull()
        {
            Throat(); const double S = 1.12; Boss Hd() => At(Head, HeadRot, S, new(50, 60)); double op = CrestOpen; Is = Mat.Fur;
            var bl = new (double x, double y, double d, double l, bool pink)[] { (36, 52, 164, 34, true), (32, 44, 180, 42, false), (34, 36, 194, 47, true), (40, 28, 206, 56, false), (54, 24, 212, 52, false), (62, 22, 222, 40, true) };
            for (int i = 0; i < bl.Length; i++)
            {
                var (x, y, d, l, pink) = bl[i]; if (i == 5 && op < .5) continue; double dd = d + Crest * (.5 + i * .15) + op * (4 + i * 9); Hd(); Pt b = X(x, y), tip = X(x + Dir(dd, l).X, y + Dir(dd, l).Y), u = Unit(tip - b), n = Norm(u) * 8; Ramp r = pink ? Rose : Blue;
                Add(Is, r.Line, t => { t.Shape([b - n - u * 8, Mix(b, tip, .35) - n * .95, tip, Mix(b, tip, .35) + n * .95, b + n - u * 8]).Vol(r, 5); t.Stroke(r.Line, Mix(b, tip, .2), Mix(b, tip, .75)); t.Stroke(pink ? Rose.Hi : Cyan, Mix(b, tip, .5), tip); t.Stroke(r.Dark, Mix(b, tip, .3), Mix(b, tip, .55) + n * .6); });
            }
            Hd(); Soft(Blue, 11, 28, 42, 33, 26, 46, 15, 62, 15, 74, 24, 77, 36, 72, 50, 62, 62, 46, 70, 33, 62); Bend(Blue.Dark, 44, 18, 50, 22, 60, 24).Bend(Blue.Light, 40, 22, 48, 26, 58, 27).Bend(Blue.Dark, 32, 48, 36, 58, 42, 65);
            Is = Mat.Skin; Soft(Pale, 9, 42, 48, 60, 46, 73, 46, 68, 59, 54, 68, 42, 66, 38, 57); foreach (var (x, y) in new[] { (46.0, 56.0), (53, 60), (52, 53), (60, 56) }) Bend(Pale.Dark, x - 3, y - 1, x, y + 2, x + 3, y - 1);
            Is = Mat.Prop; double j = Cry ? 7 : 0;
            if (Cry) { Hard(Beak, 5, 62, 54, 74, 58, 82, 66, 76, 70, 66, 66, 60, 60); Flat(Rose.Dark, 64, 50, 80, 52, 80, 64, 72, 61, 64, 58).Flat(Rose.Mid, 66, 55, 76, 57, 78, 62, 70, 60); } else Hard(Beak, 4, 66, 54, 76, 54, 84, 57, 76, 61, 66, 60);
            Hard(Beak, 7, 64, 36, 76, 33 - j * .3, 88, 40 - j * .5, 94, 53 - j * .4, 90, 65 - j * .7, 84, 55 - j * .4, 74, 53, 64, 53); Line(Beak.Line, 66, 52, 76, 51, 85, 53 - j * .3); Spot(Nk, 78, 41, 1.6, 1.1); Line(Beak.Hi, 70, 37, 79, 36, 87, 43);
            // visor: scanline sunset, or pure light when it is on
            Add(Mat.Metal, Nk, t => { t.Shape(Q(28, 31, 46, 27, 81, 25, 79, 39, 68, 44, 46, 45, 31, 41)); double an = HeadRot * Math.PI / 180; t.Tint((x, y, _) => { double v = (-(x - Head.X) * Math.Sin(an) + (y - Head.Y) * Math.Cos(an)) / S + 60, h = ((x - Head.X) * Math.Cos(an) + (y - Head.Y) * Math.Sin(an)) / S; bool shine = Math.Abs(h - 6 + (v - 35) * .5) < 2.4 || Math.Abs(h - 13 + (v - 35) * .5) < 1; if (Glow > .85) return shine || v < 32 ? White : v < 36 ? Ice : v < 40 ? Cyan : DeepCyan; return shine ? White : v < 31 ? Cyan : v < 33.5 ? Rgba.Hex("8A6CF0") : (int)(v * 1.1) % 3 == 0 ? Rgba.Hex("7A1553") : v < 39 ? Rgba.Hex("E0369C") : Rgba.Hex("FF8A5C"); }); });
            Line(White, 31, 32, 46, 28.4, 79, 26.4);
        }
        public void Collar() { Is = Mat.Cloth; Body(); Mute(Blue, 8, -9, -24, -10, -41, 1, -34, 5, -24, 4, -18); Band(Cyan, .5, -9.4, -40, 1, -33, 4.4, -24, 4, -19); Line(Blue.Dark, -6, -36, -3, -24); Mute(Dark, 5, 12, -25, 14, -33, 22, -37, 20, -23, 14, -17); Band(DeepCyan, .4, 13, -25, 14, -32, 21, -36); }

        /// <summary>The keytar sword. Origin is the grip on the neck, x towards the point.</summary>
        public void Keytar(Pt at, double d, double s = 2.35, double slide = 0)
        {
            At(at, d, s, new(17 + slide, 0)); Is = Mat.Metal; bool hot = Glow > .7;
            Hard(Chrome, 6, 48, -6, 70, -5, 86, 4, 70, 5, 48, 6); Flat(Dark.Mid, 50, -2, 69, -1.4, 76, 2.4, 50, 2.4); Band(Pink, .4, 52, 0, 70, .6); foreach (double x in new[] { 56.0, 61, 66 }) Line(Dark.Line, x, -5.4, x + 2, -2);
            Band(Cyan, .8, 49, 5.4, 71, 4.6, 86, 3.8).Band(hot ? White : Ice, .4, 49, 5, 71, 4, 85, 3.4);
            Hard(Glove, 4, 7, -2.6, 31, -3, 31, 3, 7, 2.4); Line(Cyan, 10, 0, 29, 0); for (int i = 0; i < 6; i++) Line(Glove.Light, 11 + i * 3, -2.4, 11 + i * 3, 2); Hard(Chrome, 4, 9, -3, 1, -8, 3.4, -1, 0, 5, 9, 3); foreach (var (x, y) in new[] { (4.6, -4.6), (6.4, -2.8), (4, 2.6), (6, 2) }) Spot(Pink, x, y, .7, .7);
            Is = Mat.Cloth; Hard(Vio, 8, 28, -4, 33, -11, 58, -9, 52, 0, 58, 8, 48, 11.5, 38, 7, 28, 4.6); Band(Cyan, .4, 33, -10, 56, -8);
            for (int k = 0; k < 8; k++) { double x = 32.6 + k * 2.3; Flat(Pale.Line, x - .2, -8, x + 2.4, -8, x + 2.4, 1.4, x - .2, 1.4); Flat(White, x + .1, -7.8, x + 2, -7.8, x + 2, 1, x + .1, 1); Flat(Pale.Mid, x + .1, -.2, x + 2, -.2, x + 2, 1, x + .1, 1); } for (int k = 0; k < 7; k++) if (k % 7 is not (2 or 6)) { double x = 34.2 + k * 2.3; Flat(Nk, x - .3, -7.8, x + 1.5, -7.8, x + 1.5, -3, x - .3, -3); }
            foreach (var (x, c) in new[] { (36.0, Pink), (40, Cyan), (44, White), (48, Pink) }) Spot(c, x, 4.2 + (x - 36) * .1, 1.1, 1.1); Line(Vio.Hi, 37, 6.2, 47, 9.6); Flat(Night, 50, 3, 54, 4.4, 53, 6.6, 49.6, 6).Line(Cyan, 50.4, 5, 52, 4.6, 53.4, 5.6);
        }
    }

    public override PixelCanvas Frame(int i)
    {
        var g = new Hawk { Light = Unit(P(-.5, -.8)) }; Action<PixelCanvas> fx = null; if (i == 0) return Streak();
        void Rest() { g.Leg(true); g.Leg(false); g.Skirt(); g.Torso(); g.Skull(); g.Collar(); }
        switch (i)
        {
            case 1: // the light has a hawk in it: flat out, blade first
                g.Hip = P(128, 214); g.Lean = 52; g.Head = P(226, 176); g.HeadRot = 8; g.FootN = P(56, 280); g.TiltN = 50; g.FootF = P(116, 296); g.TiltF = 10; g.NW = 196; g.NF = -26; g.FW = 206; g.FF = -20; g.Crest = -10; g.HandN = P(196, 240); g.HandF = P(232, 214); g.EN = 1; g.Glow = 1; g.Lit = 2; g.Drag = 7;
                g.Wing(true, 1.75); g.Wing(false, 1.75); Rest(); g.Arm(true); g.Plate(true); g.Keytar(P(196, 240), -4, 1.75); g.Arm(false); g.Plate(false); break;
            case 2: // he stops dead: low, blade out behind him, wings still coming down
                g.Hip = P(150, 216); g.Lean = 20; g.Head = P(196, 134); g.HeadRot = 2; g.FootN = P(106, 300); g.FootF = P(204, 300); g.NW = 206; g.NF = -58; g.NL = .92; g.FW = 220; g.FF = -40; g.HandN = P(104, 222); g.EN = 1; g.HandF = P(228, 244); g.EF = 1; g.Glow = .9; g.Lit = 5; g.Drag = 3; g.Crest = -4;
                g.Wing(true); g.Wing(false); g.Arm(true, 1, 70); g.Plate(true); Rest(); g.Keytar(P(104, 222), 146, 1.75, 12); g.Arm(false); g.Plate(false); break;
            case 3: // wings shut around him like a coat
                g.Hip = P(156, 206); g.Lean = 0; g.Head = P(172, 120); g.HeadRot = 12; g.FootN = P(140, 300); g.FootF = P(176, 300); g.HandN = P(166, 190); g.HandF = P(180, 190); g.Glow = .5; g.Crest = 4;
                Rest(); g.Plate(true); g.Arm(false, -1); g.FW = 134; g.FF = -66; g.NW = 46; g.NF = 72; g.Wing(true, 2.62); g.Wing(false, 2.62); g.Plate(false); break;
            case 4: // the charge runs down the feathers
                g.Hip = P(156, 212); g.Lean = 0; g.Head = P(170, 134); g.HeadRot = 26; g.FootN = P(140, 300); g.FootF = P(176, 300); g.HandN = P(166, 190); g.HandF = P(180, 190); g.Glow = 1; g.Crest = 14; g.CrestOpen = .3; g.Lit = 4;
                Rest(); g.Plate(true); g.Arm(false, -1); g.FW = 130; g.FF = -58; g.NW = 50; g.NF = 64; g.Wing(true, 2.5); g.Wing(false, 2.5); g.Plate(false); fx = o => { for (int n = 0; n < 18; n++) { double a = n * 20 + 5, r = 126 + Rnd(n, 1) * 22; Pt c = P(158, 180), p = c + Dir(a, r); if (p.Y > 300) continue; o.Limb(p, c + Dir(a, r - 10 - Rnd(n, 2) * 16), 1, .5, n % 2 == 0 ? Cyan : Pink); } }; break;
            case 5: // half open, and there is the blade
                g.Hip = P(156, 204); g.Lean = 4; g.Head = P(180, 118); g.HeadRot = 10; g.FootN = P(126, 300); g.FootF = P(192, 300); g.NW = 170; g.NF = -62; g.FW = 12; g.FF = 62; g.HandN = P(118, 214); g.HandF = P(200, 226); g.EF = -1; g.Glow = 1; g.Lit = 7; g.CrestOpen = .5;
                g.Wing(true, 1.95); g.Wing(false, 1.95); Rest(); g.Arm(true, -1); g.Plate(true); g.Keytar(P(120, 208), 26, 2.3); g.Hand(P(196, 238), 96, true, 2); g.Arm(false, 0, 30); g.Plate(false); break;
            default: // everything
                bool b = i == 7; g.Hip = P(156, 200); g.Lean = b ? -5 : -9; g.Head = b ? P(174, 108) : P(167, 106); g.HeadRot = b ? 2 : -10; g.FootN = P(118, 300); g.FootF = P(206, 300); g.NW = b ? 222 : 229; g.NF = b ? -88 : -96; g.FW = b ? -38 : -45; g.FF = b ? 86 : 94; g.NL = 1; g.FL = 1; g.HandN = P(108, 212); g.HandF = b ? P(206, 184) : P(204, 176); g.EF = -1; g.Glow = 1; g.Lit = b ? 6 : 1; g.CrestOpen = b ? .85 : 1; g.Drag = b ? 1 : 2.4; g.Cry = !b;
                g.Wing(true, 2.1); g.Wing(false, 2.1); Rest(); g.Arm(true, -1); g.Plate(true); g.Keytar(P(111, 213), b ? -13 : -17, 2.75); g.Hand(b ? P(206, 180) : P(203, 172), 100, true, 2); g.Arm(false, 0, 0); g.Plate(false); break;
        }
        double dim = i is 3 ? .78 : 1; g.Grade((x, y, c, m) => { double u = Math.Clamp((y - 150) / 170.0, 0, 1); c = c.Mul(dim, dim, dim); return c.To(Rgba.Hex("3A1060"), u * .18); });
        if (i > 1) g.Floor(); g.Rim(1, 0, i >= 5 ? Pink : Rgba.Hex("9A3AB8"), 2); g.Rim(-1, 0, i >= 4 ? Ice : Cyan, 2, .4); g.Rim(0, -1, Cyan, 1); g.Ink(Nk); if (i > 1) g.Floor(); if (fx != null) g.After(fx);
        if (i == 1) return Tear(g.C); if (i == 2) return Ghost(g.C); return g.C;
    }
    /// <summary>First sight: a stroke of light straight across, splitting into scanlines.</summary>
    static PixelCanvas Streak()
    {
        var o = new PixelCanvas(320, 320); Pt a = P(4, 252), b = P(314, 176); foreach (var (w, c) in new[] { (15.0, Violet), (11, Pink), (7.5, Cyan), (4, Ice), (2, White) }) { Pt m = Mix(a, b, .7), n = Unit(Norm(b - a)); o.Poly([a, m + n * w, b, m - n * w], c); }
        for (int i = 0; i < 26; i++) { double q = Rnd(i, 1), y = (Rnd(i, 2) - .5) * 100; Pt p = Mix(a, b, .1 + q * .6) + P(0, y); double l = 14 + Rnd(i, 3) * 60; o.Limb(p, p + Unit(b - a) * l, .9, .5, i % 3 == 0 ? Pink : i % 3 == 1 ? Cyan : Violet); }
        o.Star(P(252, 191), 26, White, Cyan); return o;
    }
    /// <summary>Rows slip sideways and leave light behind.</summary>
    static PixelCanvas Tear(PixelCanvas c)
    {
        var o = new PixelCanvas(320, 320);
        for (int y = 0; y < 320; y++) { int band = y / 5; double r = Rnd(band, 7); int s = r > .74 ? (int)((Rnd(band, 8) - .5) * 26) : 0; int first = -1; for (int x = 0; x < 320; x++) { Rgba p = c.Get(x - s, y); if (p.A == 0) continue; if (first < 0) first = x; o.Set(x, y, p); } if (first > 0 && band % 3 == 0 && y % 5 < 2) { int l = 14 + (int)(Rnd(band, 9) * 50); for (int x = Math.Max(4, first - l); x < first; x++) o.Set(x, y, band % 2 == 0 ? Cyan : Pink); } }
        return o;
    }
    /// <summary>Two afterimages of scanlines, left where he came from.</summary>
    static PixelCanvas Ghost(PixelCanvas c)
    {
        var o = new PixelCanvas(320, 320); foreach (var (dx, col, m) in new[] { (-30, Violet, 4), (-15, Cyan, 3) }) for (int y = 0; y < 320; y++) if (y % m == 0) for (int x = 6; x < 320; x++) if (c.Get(x - dx, y).A > 0) o.Set(x, y, col); o.Blit(c, 0, 0); return o;
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H); var Sky = Stage.Pal("05061A", "0A0B24", "150F40", "2A1668", "4A2290", "8A2C9C", "D8409C", "FF8A9C"); var City = Stage.Pal("04051A", "080A22", "0E1034", "181A50", "2A2A7A", "4C4AB0", "8A8CF0"); var Grid = Stage.Pal("05061A", "0C0A2C", "1C1050", "3A1880", "7A2CB0", "E03CB0", "35E6FF", "D6FBFF");
        s.Z = 1; s.Field(0, 0, W, 280, Sky, (x, y) => { double d = Math.Sqrt(Math.Pow((x - 220) / 330, 2) + Math.Pow((y - 240) / 250, 2)); return .1 + .7 * Math.Pow(Math.Max(0, 1 - d), 1.5) + (Fbm(x * .008, y * .05, 3) - .5) * .12; });
        for (int i = 0; i < 90; i++) { int x = (int)(Rnd(i, 1) * W), y = (int)(Rnd(i, 2) * 150); s.Rect(x, y, 1, 1, City, .6 + Rnd(i, 3) * .4); }
        // the sun, cut into slats, is the wheel behind him
        var Sun = Stage.Pal("8A1A78", "E0369C", "FF5CA8", "FF8A8C", "FFC08C", "FFE8B0"); s.Z = .95; s.Disc(220, 164, 118, 118, Sun, (u, v) => { double y = 164 + v * 118; double k = (y - 150) / 17.0; return y > 150 && k % 1 < .14 + k * .075 ? double.NaN : .92 - (v + 1) * .44; });
        // wireframe mountains
        s.Z = .85; double Ridge(double x) => 262 - 58 * Math.Abs(Math.Sin(x * .021 + .6)) * (.35 + .65 * Smooth(90, 330, Math.Abs(x - 220))) - 20 * Noise(x * .06, 2, 4); s.Field(0, 160, W, 122, Grid, (x, y) => { double r = Ridge(x); if (y < r) return double.NaN; bool line = y < r + 1.5 || Math.Abs((x - 220) / 15 % 1) < .08 || (y - r) % 12 < 1; return line ? .52 - (y - r) * .002 : .1; });
        // towers left and right with lit windows
        s.Z = .7; double[] tx = [ -8, 26, 56, 420, 452, 492, 524, 566, 600 ], tw = [ 32, 28, 22, 28, 38, 30, 40, 32, 44 ], th = [ 176, 128, 84, 78, 126, 98, 152, 112, 178 ];
        for (int i = 0; i < tx.Length; i++) { double x = tx[i], w = tw[i], y = 284 - th[i]; double t = x > 400 ? .14 : .2; s.Box(x, y, w, th[i], City, t, .16); s.Rect(x + w * .4, y - 16, 2, 16, City, t + .2); for (int a = 0; a < (w - 6) / 5; a++) for (int b = 0; b < th[i] / 7 - 1; b++) if (Rnd(a, b, i) > .62) s.Rect(x + 4 + a * 5, y + 5 + b * 7, 2, 3, x > 400 ? City : Grid, x > 400 ? .42 + Rnd(a, b, i + 9) * .2 : Rnd(a, b, i + 9) > .5 ? .84 : .7); s.Rect(x, y, w, 1, Grid, x > 400 ? .5 : .82); }
        // the floor: a grid running to the horizon, mirror-dark
        s.Z = .3; s.Field(0, 282, W, 78, Grid, (x, y) => { double d = (y - 274) / 80; double gx = Math.Abs(((x - 220) / (d * 74) % 1 + 1) % 1 - .5), gz = 2.6 / d; bool l = gx > .5 - .012 / d - .012 || (gz % 1 + 1) % 1 < .05 / d * .32; double q = 1 - Smooth(300, 560, x) * .5; return y < 284 ? .86 * q : l ? (.5 + d * .24) * q : .12 + Math.Max(0, 1 - Math.Abs(x - 220) / 130) * .16; });
        s.Light(220, 300, 200, 60, .2, .2, .5); s.Shift((x, y, z) => -.1 * Smooth(380, 560, x) * (z < .9 ? 1 : .4)); var o = s.Resolve();
        o.Glow(220, 170, 210, 170, Rgba.Hex("E0369C"), .3); o.Glow(220, 284, 260, 26, Pink, .5); foreach (var (x, c) in new[] { (12.0, Cyan), (66, Pink) }) o.Glow(x, 190, 40, 90, c, .25); return o;
    }
    public override PixelCanvas Front()
    {
        var s = new Stage(W, H); var K = Stage.Pal("04051A", "0A0B24", "141238", "24206A", "5B2BC4", "35E6FF", "D6FBFF"); var R = Stage.Pal("04051A", "2A0C44", "8A1A78", "FF3DA5", "FFD0EC");
        // an equalizer along the lower edge, low in front of him and at the name
        s.Z = .4; for (int i = 0; i < 54; i++) { double x = i * 12 - 2, d = Math.Abs(x - 220) / 220; double h = 5 + (Math.Sin(i * .9) * .5 + .5) * 10 + (x < 90 ? (90 - x) * .5 : x > 340 ? Math.Min(18, (x - 340) * .1) : 0); for (int k = 0; k * 4 < h; k++) s.Rect(x, 356 - k * 4, 9, 3, k * 4 + 4 >= h ? R : K, k * 4 + 4 >= h ? .75 : .55 + (k % 2) * .08); }
        // palm fronds from the upper corners
        void Palm(double x, double y, double dir, double sc) { for (int n = 0; n < 7; n++) { double a = dir - 66 + n * 22; Pt p = P(x, y); for (int k = 0; k < 16; k++) { double q = k / 15.0; Pt c = P(x, y) + Dir(a, q * 104 * sc) + P(0, q * q * 46 * sc); s.Line(K, .3, 1, p.X, p.Y, c.X, c.Y); Pt u = Unit(c - p + P(.01, 0)); double l = (1 - Math.Abs(q - .4)) * 22 * sc; foreach (int m in new[] { -1, 1 }) { Pt e = c + u * l * .7 + Norm(u) * m * l * .7 + P(0, 4); s.Line(K, .28, .8, c.X, c.Y, e.X, e.Y); } p = c; } } }
        Palm(-14, 4, 40, .8); Palm(656, -8, 140, .85); s.Edge(0, -1, .42, 0, 1); return s.Resolve();
    }
    public override PixelCanvas Flash(int i)
    {
        // Neon triangles, one inside the other, thrown outward on a fan of laser lines.
        var o = new PixelCanvas(W, H); Pt c = P(220, 190);
        void Tri(double r, double w, double rot, params Rgba[] cols) { for (int k = 0; k < cols.Length; k++) { double ww = w * (1 - (double)k / cols.Length); for (int n = 0; n < 3; n++) { Pt a = c + Dir(-90 + rot + n * 120, r), b = c + Dir(30 + rot + n * 120, r); o.Limb(a, b, ww, ww, cols[k]); } } }
        double[] r0 = [ 60, 130, 210, 300 ]; int rays = 18; if (i < 3) for (int n = 0; n < rays; n++) { double a = -90 + n * 20 + 10, w = new[] { 3.4, 2.2, .8 }[i], l0 = r0[i] * .8, l1 = l0 + 190; Pt u = Dir(a), v = Norm(u); foreach (var (q, col) in new[] { (1.0, n % 2 == 0 ? Violet : Rgba.Hex("8A1A78")), (.6, n % 2 == 0 ? Cyan : Pink), (.24, White) }) o.Poly([c + u * l0 - v * w * q * .4, c + u * l1 - v * w * q * 2.2, c + u * l1 + v * w * q * 2.2, c + u * l0 + v * w * q * .4], col); }
        if (i == 0) { for (int k = 0; k < 4; k++) { double r = 190 - k * 26; o.Poly([c + Dir(-90, r), c + Dir(30, r), c + Dir(150, r)], new[] { Violet, Pink, Cyan, White }[k]); } }
        else { Tri(r0[i] + 40, 9 - i * 2, 0, Violet, Pink, White); Tri(r0[i] - 8, 8 - i * 2, 0, Violet, Cyan, White); if (i < 3) Tri(r0[i] - 54, 5 - i, 0, Rgba.Hex("8A1A78"), Pink); }
        // the light breaks into scanlines as it dies
        if (i > 0) for (int y = 0; y < H; y++) if (i == 1 ? y % 6 == 0 : i == 2 ? y % 3 == 0 : y % 3 != 0) for (int x = 0; x < W; x++) o.Px[y * W + x] = Rgba.Clear;
        for (int x = 0; x < W; x++) { double k = Smooth(470, 400, x); if (k < 1) for (int y = 0; y < H; y++) if (k <= PixelCanvas.Bayer(x, y)) o.Px[y * W + x] = Rgba.Clear; }
        for (int n = 0; n < 60; n++) { Pt p = c + Dir(Rnd(n, 1) * 360, 70 + Rnd(n, 2) * 90 + i * 45); if (p.X < 440) o.Rect((int)p.X, (int)p.Y, i < 2 ? 3 : 2, i < 2 ? 3 : 2, n % 3 == 0 ? White : n % 3 == 1 ? Cyan : Pink); } return o;
    }
}

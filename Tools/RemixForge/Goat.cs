using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Hell of a Solo. A wall of amps, a sword held like a guitar, one note.</summary>
public sealed class Goat : Scene
{
    static readonly Rgba Ember = CorePalette.Ember, Lava = CorePalette.Lava, Hot = Rgba.Hex("FFF0B8"), Red = Rgba.Hex("C8321A");
    internal static readonly Rgba[] Sky = Stage.Pal("0D0609", "1C080E", "360D12", "5C1613", "8E2A14", "C44A18", "F27A22", "FFB648", "FFE8A0"), Iron = Stage.Pal("07070B", "100F17", "1B1A25", "2B2A33", "44424E", "6D6470", "A07A6A", "E8A060"),
        Cloth = Stage.Pal("08070A", "120D11", "1F151A", "2F1F22", "4A2C28", "70402E", "A8602E", "F0A048"), Fire = Stage.Pal("5C1613", "C44A18", "FF7A1A", "FFC24A", "FFF0B8"), Rock = Stage.Pal("080609", "130D12", "21161A", "352124", "573029", "8A4428", "D07028", "FFC24A");

    /// <summary>One cabinet: rounded corners, piping, four cones breathing behind cloth.</summary>
    internal static void Cab(Stage s, double x, double y, double w, double h, double t, int seed)
    {
        s.Box(x, y, w, h, Iron, t, .14); s.Rect(x + 3, y + 3, w - 6, h - 6, Iron, t + .16); s.Field(x + 4, y + 4, w - 8, h - 8, Cloth, (i, j) => t + .05 + ((int)i + (int)j) % 2 * .05);
        double r = Math.Min(w, h) * .2; foreach (double u in new[] { .28, .72 }) foreach (double v in new[] { .28, .72 })
        { double cx = x + w * u, cy = y + h * v; s.Disc(cx, cy, r, r, Cloth, (a, b) => { double d = Math.Sqrt(a * a + b * b); return t + (d > .86 ? .2 - (a + b) * .06 : d > .34 ? .03 + (a * .6 + b) * .1 + (d > .6 ? .05 : 0) : .22 - (a + b) * .14); }); }
        foreach (double u in new[] { 1.0, w - 4 }) foreach (double v in new[] { 1.0, h - 4 }) s.Rect(x + u, y + v, 3, 3, Iron, t + .3);
    }
    internal static void AmpHead(Stage s, double x, double y, double w, double h, double t, int seed)
    {
        s.Box(x, y, w, h, Iron, t + .04, .16); s.Rect(x + 3, y + 3, w - 6, h - 9, Cloth, t + .1); s.Rect(x + 3, y + h - 6, w - 6, 4, Iron, t + .36);
        for (int i = 0; i < (w - 14) / 5; i++) s.Rect(x + 6 + i * 5, y + h - 5, 2, 2, i == 0 ? Fire : Iron, i == 0 ? .8 : t); s.Rect(x + w - 9, y + h - 5, 3, 2, Fire, .55); s.Rect(x + w * .4, y - 2, w * .2, 2, Iron, t + .3);
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(); s.Z = 1;
        // smoke lit from below, brightest behind his head
        s.Field(0, 0, 640, 272, Sky, (x, y) => { double d = Math.Sqrt(Math.Pow((x - 330) / 250, 2) + Math.Pow((y - 150) / 170, 2)); return .16 + .62 * Math.Pow(Math.Max(0, 1 - d), 1.15) + (Fbm(x * .013, y * .03, 4) - .5) * .5 + y * .0007; });
        // two horns of rock frame the light
        s.Z = .9; foreach (int m in new[] { -1, 1 })
        {
            Pt H(double x, double y) => P(330 + m * x, y); var rib = Ribbon([H(96, 190), H(150, 120), H(150, 62), H(96, 22), H(66, 34)], 26, 24, 18, 10, 1);
            s.Shape(Rock, (x, y) => .3 + .1 * Noise(x * .1, y * .1, 3) - (x - 330) * m * .0009 + ((int)(Math.Atan2(y - 90, (x - 330) * m - 90) * 9 + 40) % 2 == 0 ? .08 : 0), rib);
        }
        // the wall of amps, three rows deep, coming up crooked through the floor
        void Stack(double x, double top, double w, double t, double z, int n, int seed) { s.Z = z; double h = w * .92; AmpHead(s, x, top, w, w * .3, t, seed); for (int i = 0; i < n; i++) Cab(s, x, top + w * .3 + i * h, w, h, t - i * .01, seed + i); }
        double[] far = [ -10, 34, 78, 122, 166, 214, 398, 444, 490, 536, 580, 622 ]; double[] fy = [ 34, 58, 40, 74, 96, 122, 118, 92, 66, 48, 62, 30 ];
        for (int i = 0; i < far.Length; i++) Stack(far[i], fy[i], 44, .24, .8, 5, i * 9);
        double[] mid = [ -34, 28, 92, 154, 422, 486, 550, 612 ]; double[] my = [ 74, 104, 92, 146, 140, 98, 112, 70 ];
        for (int i = 0; i < mid.Length; i++) Stack(mid[i], my[i], 60, .3, .6, 4, 100 + i * 9);
        // stage floor, broken open, lava in the cracks
        s.Z = .3; s.Field(0, 218, 640, 54, Rock, (x, y) => .24 + (y - 218) * .002 + (Math.Abs((x - 320) / (y - 170) * 3 % 1) < .06 ? -.1 : 0) + ((int)(y - 218) is 0 or 1 ? .3 : 0) + (Fbm(x * .06, y * .16, 9) - .5) * .16);
        for (int i = 0; i < 26; i++) { double x = i * 26 + Rnd(i, 1) * 14 - 10, y = 219 - Rnd(i, 2) * 9, w = 14 + Rnd(i, 3) * 18; if (x is > 230 and < 390) continue; s.Poly(Rock, .3 + Rnd(i, 4) * .14, x, 226, x + w * .2, y, x + w * .8, y + 3 * Rnd(i, 5), x + w, 227); }
        for (int i = 0; i < 9; i++) { double x = 20 + i * 76 + Rnd(i, 6) * 30, y = 226 + Rnd(i, 7) * 10; var c = new List<double>(); for (int k = 0; k < 7; k++) { c.Add(x); c.Add(y); x += (Rnd(i, k + 20) - .45) * 30 + (x - 320) * .05; y += 4 + Rnd(i, k + 40) * 5; } s.Line(Fire, .45, 1.6, [.. c]); s.Line(Fire, .85, .5, [.. c]); }
        // light: fire behind him, fire under the floor
        s.Light(330, 160, 210, 190, .34, .5, .95); s.Light(320, 236, 420, 90, .3, .1, .85); s.Edge(0, -1, .2, .1, .85); s.Edge(1, 0, .16, .1, .85);
        s.Shift((x, y, z) => z < .95 ? -.22 * Math.Pow(Math.Abs(x - 320) / 320.0, 2) - (z > .5 ? Math.Max(0, 70 - y) * .0022 : 0) : -.1 * Math.Pow(Math.Abs(x - 320) / 320.0, 2));
        var o = s.Resolve();
        o.Glow(330, 128, 190, 140, Ember, .5); o.Glow(320, 232, 330, 44, Red, .5); foreach (double x in new[] { 92.0, 262, 404, 560 }) o.Glow(x, 226, 60, 60, Ember, .35);
        // rays between the horns
        for (int i = 0; i < 11; i++) { double a = -172 + i * 16.4; o.Beam(P(330, 134), P(330, 134) + Dir(a - 2.6, 250), P(330, 134) + Dir(a + 2.6, 250), Lava, .3, 1.2); }
        for (int i = 0; i < 120; i++) { double x = Rnd(i, 31) * 640, y = Rnd(i, 32) * 230; int q = Rnd(i, 33) > .8 ? 2 : 1; o.Rect((int)x, (int)y, q, q, Rnd(i, 34) > .5 ? Lava : Ember); if (q == 2) o.Set((int)x - 1, (int)y + 2, Red); }
        return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(); var K = Stage.Pal("060508", "0C0A10", "17131B", "2A1E24", "5A2E22", "C05A1E", "FFB040");
        // the front row: fists, horns and one lighter, black against the fire
        s.Z = .4; for (int i = 0; i < 40; i++) { double x = i * 17 + Rnd(i, 1) * 9 - 8, y = 252 + Rnd(i, 2) * 10 - 14 * Math.Pow(Math.Abs(x - 320) / 320, 1.5); s.Disc(x, y + 12, 11, 14, K, (u, v) => .16 + (v < -.6 ? .3 : 0)); }
        void HandUp(double x, double y, double tilt, bool horns, int seed)
        {
            Pt a = P(x, y), d = Dir(-90 + tilt), n = Norm(d); double[] V(params Pt[] p) => p.SelectMany(q => new[] { q.X, q.Y }).ToArray();
            s.Line(K, .2, 6.5, V(a - d * 60, a - d * 26)); s.Line(K, .2, 4, V(a - d * 30, a)); s.Line(K, .24, 6.4, V(a, a + d * 7)); foreach (double k in horns ? new[] { -5.0, 5 } : [ -5, -1.6, 1.8, 5 ]) s.Line(K, .24, 2.1, V(a + d * 8 + n * k, a + d * (horns ? 24 : 12) + n * k * (horns ? 1.7 : 1))); s.Line(K, .34, 1.6, V(a + d * 3 - n * 7, a + d * 9 - n * 1));
        }
        foreach (var (x, y, t, g) in new[] { (28.0, 196.0, 8.0, true), (76, 214, -10, false), (118, 206, 4, true), (166, 226, -6, true), (208, 238, 10, false), (438, 236, -8, false), (478, 222, 6, true), (528, 204, -6, true), (572, 216, 12, false), (612, 192, -8, true) }) HandUp(x, y, t, g, (int)x);
        s.Edge(0, -1, .5, 0, 1); s.Edge(0, -2, .3, 0, 1);
        // a cabinet at each end, close enough to touch
        foreach (double x in new[] { -58.0, 596 }) { s.Z = .1; Cab(s, x, 128, 102, 92, .1, 1); Cab(s, x - (x < 0 ? 0 : -4), 220, 102, 92, .1, 1); AmpHead(s, x + 4, 100, 94, 28, .12, 2); } s.Edge(1, 0, .4, 0, .2); s.Edge(-1, 0, .4, 0, .2); s.Edge(0, -1, .4, 0, .2);
        return s.Resolve();
    }

    // The wedge he puts his foot on.
    static void Monitor(Doll d)
    {
        var body = Ramp.Of("07070B", "14131B", "24232E", "3C3A48", "6D6470");
        d.Add(Mat.Prop, Doll.Ink0, t => t.Shape(Pts(150, 212, 214, 204, 236, 240, 144, 240)).Vol(body, 8)); d.Add(Mat.Prop, Doll.Ink0, t => { t.Shape(Pts(155, 216, 209, 209, 227, 238, 150, 238)).Vol(Ramp.Of("07070B", "0E0C12", "1A161C", "2C2024", "4A2C28"), 6); t.Tint((x, y, c) => (x + y) % 2 == 0 ? c.Mul(.75, .75, .75) : c); });
        foreach (var (x, y) in new[] { (172.0, 226.0), (204, 222) }) d.Add(Mat.Prop, Doll.Ink0, t => t.Disc(P(x, y), 11, 9).Vol(body, 5).Spot(P(x, y + 1), 6, 5, Rgba.Hex("0E0C12")).Spot(P(x, y), 3, 2.4, Rgba.Hex("3C3A48")));
    }

    public override PixelCanvas Frame(int i)
    {
        var d = new Doll { Light = Unit(P(.45, -.75)) };
        double sword = 0, len = 132; Pt guard = P(0, 0); Pt foot = P(186, 199);
        void Axe(Pt g, double deg) { guard = g; sword = deg; }
        void Body(Action behind = null) { behind?.Invoke(); d.Leg(false, P(84, 262), -.6, 0, 1.1); Monitor(d); d.Skirt(24); d.Torso(); d.Leg(true, foot, -1, -8); }
        void Tie(double f = 62) { d.Arm(true, guard + Dir(sword, f), -1, Hand.Fist, sword - 80, false); d.Katana(guard, sword, len, Ember, 6, 34); d.Palm(guard + Dir(sword + 6, f - 2) + Dir(sword + 90, 9), sword - 78, Hand.Fist, true, false); }
        switch (i)
        {
            case 0: // one foot up, pick hand high, no hurry at all
                d.Neck = P(108, 104); d.Lean = -4; d.HeadRot = -4; d.K = 1.02; Axe(P(110, 164), -24); d.Tail(92, 172, 56, 190, 26, 164, 22, 120, 44, 96); Body(); d.Beads(); d.Head(); Tie(); d.Arm(false, P(44, 66), -1, Hand.Pinch, -70); break;
            case 1: // down goes the head
                d.Neck = P(118, 116); d.Lean = 16; d.HeadRot = 40; d.HeadOff = P(8, 6); d.K = 1.02; d.Wind = -8; d.Lift = 6; Axe(P(104, 172), -18); d.HatRot = -16; d.HatUp = 12; d.Brow = 2; d.Tail(88, 180, 50, 186, 22, 150, 34, 104, 66, 92); Body(); d.Beads(6); Tie(); d.Arm(false, P(116, 176), 1, Hand.Pinch, 30); d.Head(); break;
            case 2: // up it comes, the hat does not
                d.Neck = P(106, 108); d.Lean = -12; d.HeadRot = -26; d.HeadOff = P(-4, 0); d.K = 1.02; d.Wind = -7; d.Lift = 2; d.Hat = false; d.Lips = Mouth.Grit; d.Brow = -2; Axe(P(106, 168), -34); d.Tail(88, 176, 46, 196, 18, 170, 12, 128, 34, 108); Body(); d.Beads(-5); d.Head(); Tie(); d.Arm(false, P(92, 186), 1, Hand.Pinch, 40); d.StrawHat(P(182, 32), 24, .8); break;
            case 3: // leaning into it, neck of the sword at the lights
                d.Neck = P(98, 116); d.Lean = -20; d.HeadRot = -34; d.HeadOff = P(-6, 0); d.K = 1.02; d.Wind = -4; d.Hat = false; d.Lips = Mouth.Shout; d.Brow = 2; Axe(P(118, 166), -58); d.Tail(92, 184, 56, 204, 24, 196, 8, 160, 20, 130); Body(); d.Beads(-7); d.Head(); Tie(); d.Arm(false, P(106, 182), 1, Hand.Pinch, 20); break;
            case 4: // everything stops. the hand goes up
                d.Neck = P(112, 112); d.Lean = 2; d.HeadRot = 12; d.K = 1.02; d.Hat = false; d.Lips = Mouth.Smirk; d.Brow = 1; d.Glint = .5; Axe(P(112, 172), -22); d.Tail(96, 178, 60, 194, 34, 168, 28, 128, 14, 104); Body(); d.Beads(); d.Head(); Tie(); d.Arm(false, P(42, 40), -.6, Hand.Pinch, -78); break;
            default: // the note
                d.Neck = P(112, 124); d.Lean = -16; d.HeadRot = -22; d.K = 1.02; d.Hat = false; d.Wind = -14; d.Lift = 14; d.Lips = Mouth.Shout; d.Brow = -2; d.Glint = .7; Axe(P(120, 176), -40); d.Tail(90, 190, 50, 190, 16, 160, 10, 116, 26, 84); Body(); d.Beads(-9); d.Head(); Tie(); d.Arm(false, P(76, 206), 1, Hand.Horns, 100); break;
        }
        bool hit = i == 5; double calm = i == 4 ? .62 : 1;
        d.Grade((x, y, c, m) => { double under = Math.Clamp((y - 120) / 160.0, 0, 1); c = c.Mul(1.02 * calm, (.86 - under * .1) * calm, (.84 - under * .16) * calm); return hit ? c.Plus(Ember, .22) : c.To(Rgba.Hex("1C080E"), .06 + under * .14); });
        d.Rim(1, 0, hit ? Hot : Lava, hit ? 3 : 2); d.Rim(-1, 0, hit ? Lava : Ember, 2); d.Rim(0, -1, hit ? Hot : Ember, 1); d.Ink(Doll.Ink0);
        if (hit) Flames(d, guard, sword, len); if (i == 4) d.C.Star(P(41, 13), 7, Hot, Lava);
        return d.C;
    }
    /// <summary>The blade burns.</summary>
    static void Flames(Doll d, Pt g, double deg, double len)
    {
        var o = new PixelCanvas(240, 240); foreach (var (c, k) in new[] { (Red, 1.0), (Ember, .74), (Lava, .5), (Hot, .24) }) for (int n = 0; n < 16; n++) { Pt b = g + Dir(deg, len * (.12 + n * .058)); double h = (16 + Rnd(n, 5) * 26) * k, w = 6.5 * k; o.Poly(PixelCanvas.Smooth([b + P(-w, 2), b + P(-w * .6 - 3, -h * .5), b + P(-6 - Rnd(n, 6) * 6, -h), b + P(w * .7, -h * .4), b + P(w, 3)]), c); }
        d.Behind(o);
    }

    public override PixelCanvas Burst(int i)
    {
        // The picture catches fire from the middle and burns away like film.
        var o = new PixelCanvas(640, 272); double[] hole = [ -.35, .0, .28, .54, .84, 1.13 ]; Pt c = P(330, 170);
        for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            double dx = (x - c.X) / 390, dy = (y - c.Y) / 300, d = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx);
            double n = Fbm(x * .022, y * .022 + i * .7, 21), tongue = Around(a * 57.3, 3.2, d * 2 - i * .8, 31), edge = d + (n - .5) * .5 + (tongue - .5) * .5 - hole[i]; if (edge < 0) continue;
            double lick = Fbm(x * .035 + Math.Sin(y * .03 + i) * .8, y * .012 + i * .9, 61);
            double heat = 1.02 - edge * (.95 + i * .28) + (Fbm(x * .03, y * .016 + i, 41) - .5) * .5 + (lick - .5) * .7 + (i == 0 ? .32 : 0);
            Rgba k = edge < .035 ? Rgba.Hex("FFF0B8") : heat > .93 ? Hot : heat > .7 ? Lava : heat > .46 ? Ember : heat > .24 ? Red : heat > .06 ? CorePalette.Blood : heat > -.12 ? Rgba.Hex("360D12") : Rgba.Hex("10080C");
            o.Px[y * 640 + x] = k;
        }
        // the note itself: jagged bolts thrown out along the strings
        if (i < 4) for (int n = 0; n < 11; n++) { double a = n * 32.7 + 9 + i * 4, r0 = 14 + i * 105; o.Bolt(c + Dir(a, r0), c + Dir(a, r0 + 300 - i * 30), 11 - i * 2, 15, n + i * 20, 8, Rgba.Hex("360D12"), Ember, Lava, Hot); }
        if (i == 0) for (int k = 0; k < 3; k++) { var st = new List<Pt>(); for (int n = 0; n < 36; n++) st.Add(c + Dir(n * 10 + 4, n % 2 == 0 ? (70 + Rnd(n, 61) * 50) * (1 - k * .22) : (34 + Rnd(n, 62) * 10) * (1 - k * .22))); o.Poly(st, k == 0 ? Rgba.Hex("360D12") : k == 1 ? Lava : Hot); }
        for (int n = 0; n < 150 - i * 20; n++) { double a = Rnd(n, 51) * 360, r = 40 + Rnd(n, 52) * 180 + i * 46; Pt p = c + Dir(a, r) + P(0, -i * 6); int q = Rnd(n, 53) > .7 && i < 5 ? 3 : i < 4 ? 2 : 1; o.Rect((int)p.X, (int)p.Y, q, q, Rnd(n, 54) > .5 ? Lava : Ember); }
        return o;
    }
}

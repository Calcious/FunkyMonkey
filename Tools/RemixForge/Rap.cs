using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Last Word. He takes the mic, thinks, shakes his head, and lets go of it.</summary>
public sealed class Rap : Scene
{
    static readonly Rgba Gold = CorePalette.Gold, Warm = Rgba.Hex("FFE2A0"), Jade = Rgba.Hex("4AC878"), Leaf = Rgba.Hex("1F7A4C"), Cold = Rgba.Hex("9AB8C8"), Black = Rgba.Hex("0C0A0C"), Cream = CorePalette.Cream, Orange = CorePalette.Orange;
    static readonly Rgba[] Brick = Stage.Pal("09070A", "150D10", "28151A", "42201F", "602E26", "864230", "B4643C", "E09A58", "FFD890"), Iron = Stage.Pal("070709", "0E1012", "191C1E", "272B2C", "3C4240", "5E6458", "94906C", "E0CC90"), Paint1 = Stage.Pal("0A1410", "10281E", "1A4632", "1F6A48", "2E9A62", "6CD08C", "C8F0B0"), Paint2 = Stage.Pal("1A0C0A", "3A1C10", "6E3A18", "A86420", "E09A2C", "FFC850", "FFF0B0"), Dusk = Stage.Pal("07080E", "0C0F1A", "141A2A", "1E2840", "2E3C5A", "4A5E80"), Wet = Stage.Pal("06060A", "0C0C12", "15151C", "22212A", "38323A", "5E4C44", "9A7650", "E0B870");
    static readonly Ramp MicGold = Ramp.Of("3A1E0C", "9A5E1C", "E0A030", "FFD25A", "FFF6C8"), Grip = Ramp.Of("07080A", "15181A", "262C2E", "465054", "8A989A");

    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 }; const double cx = 322;
        s.Field(0, 0, 640, 60, Dusk, (x, y) => .34 + y * .006 + (Fbm(x * .02, y * .06, 2) - .5) * .4);
        // brick, laid course by course; some of it older than the rest
        s.Z = .9; s.Field(0, 0, 640, 224, Brick, (x, y) => { if (y < 14 && x is > 250 and < 400) return double.NaN; int row = (int)y / 7, bx = (int)Math.Floor((x + row % 2 * 8) / 16); double u = (x + row % 2 * 8) % 16; if ((int)y % 7 == 0 || u < 1) return .2; return .36 + (Rnd(bx, row, 3) - .5) * .13 + ((int)y % 7 == 1 ? .06 : 0) + (Fbm(x * .015, y * .02, 9) - .5) * .25; });
        // murals: a crown, a star, an arrow that goes nowhere, two big throw-ups without a word in them
        s.Z = .88; void Blob(Rgba[] p, double t, params double[] v) { var q = PixelCanvas.Smooth(Pts(v)); var ring = q.Select((a, i) => (a, n: Unit(Norm(q[(i + 1) % q.Count] - q[(i + q.Count - 1) % q.Count])))).ToList(); s.Shape(Paint1, (_, _) => .02, ring.Select(k => k.a - k.n * 3.4).ToList()); s.Shape(p, (x, y) => t - (y % 40) * .005 + ((x + y * 2) % 23 < 2 ? .1 : 0) + ((int)y % 7 == 0 ? -.1 : 0), q); }
        Blob(Paint1, .62, 24, 112, 50, 92, 84, 104, 96, 88, 128, 92, 142, 116, 130, 140, 146, 158, 120, 180, 92, 170, 66, 184, 34, 172, 38, 146, 20, 134); s.Line(Paint2, .95, 1, 36, 112, 54, 102, 70, 108); s.Line(Paint1, .95, 1, 108, 100, 126, 102, 132, 116);
        Blob(Paint2, .56, 494, 98, 530, 84, 552, 102, 588, 90, 614, 108, 604, 134, 620, 160, 588, 176, 556, 164, 520, 178, 494, 160, 506, 132);  s.Line(Paint1, .98, 1, 508, 102, 528, 94, 542, 102); foreach (double x in new[] { 46.0, 118, 84, 522, 590, 560 }) s.Line(x < 320 ? Paint1 : Paint2, .5, 1, x, 170, x, 186 + Rnd((int)x, 2) * 16);
        s.Poly(Paint2, .85, 86, 84, 82, 62, 94, 72, 104, 56, 114, 72, 126, 62, 122, 84); s.Rect(86, 87, 37, 3, Paint2, .85); { var st = new List<double>(); for (int i = 0; i < 10; i++) { Pt q = P(462, 86) + Dir(-90 + i * 36, i % 2 == 0 ? 15 : 6.5); st.Add(q.X); st.Add(q.Y); } s.Poly(Paint1, .85, [.. st]); }
        // a painted record under the crown, a painted tape opposite
        s.Disc(103, 130, 41, 41, Paint1, (_, _) => .02); s.Disc(103, 130, 38, 38, Iron, (u, v) => { double d = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u); return Math.Abs(Math.Sin(a + .7)) < .14 ? .62 : (int)(d * 13) % 2 == 0 ? .2 : .32; }); s.Disc(103, 130, 14, 14, Paint2, (u, v) => .72 - v * .12); s.Disc(103, 130, 3, 3, Paint1, (_, _) => .05);
        s.Poly(Paint1, .02, 510, 101, 604, 95, 608, 157, 514, 163); s.Poly(Paint2, (x, y) => .76 - (y - 98) * .004 + ((int)y % 7 == 0 ? -.1 : 0), 514, 104, 601, 98, 604, 154, 517, 160); s.Poly(Paint1, .62, 521, 111, 594, 106, 596, 136, 523, 141); s.Poly(Iron, .1, 533, 117, 584, 113, 585, 129, 534, 133); foreach (double x in new[] { 543.0, 575 }) { double y = 125 - (x - 543) * .08; s.Disc(x, y, 9, 9, Paint2, (u, v) => u * u + v * v < .24 ? .05 : Math.Abs(Math.Sin(Math.Atan2(v, u) * 3)) < .34 ? .5 : .98); } s.Poly(Paint1, .04, 534, 147, 588, 143, 592, 154, 530, 158); s.Line(Paint2, .95, 1, 519, 107, 596, 102);
        s.Bend(Paint1, .9, 2, 164, 176, 190, 160, 182, 140, 204, 128); s.Line(Paint1, .9, 2, 192, 126, 205, 127, 202, 140);
        // fire escape on the left, a lit window on the right
        s.Z = .7; s.Box(516, 14, 62, 52, Iron, .3); s.Field(520, 18, 54, 44, Paint2, (x, y) => .66 - (y - 18) * .006 + (x is > 545 and < 549 || y is > 38 and < 41 ? -.6 : 0) + (x < 530 || x > 564 ? -.22 + Math.Sin(x) * .05 : 0)); s.Box(508, 66, 78, 5, Iron, .46);
        s.Z = .6; foreach (double y in new[] { 40.0 }) { s.Box(0, y, 160, 6, Iron, .34); for (int x = 4; x < 160; x += 9) s.Rect(x, y - 28, 2, 28, Iron, .3); s.Rect(0, y - 30, 160, 2, Iron, .46); } foreach (double x in new[] { 138.0, 152 }) s.Rect(x, 46, 2, 78, Iron, .34); for (int y = 52; y < 124; y += 8) s.Rect(138, y, 16, 2, Iron, .4); s.Rect(196, 0, 7, 222, Iron, .26); s.Rect(197, 0, 1, 222, Iron, .5); for (int y = 30; y < 220; y += 52) s.Rect(194, y, 11, 4, Iron, .36);
        // lanterns on a line
        s.Bend(Iron, .3, .5, 160, 18, 250, 40, 330, 46, 420, 40, 520, 12); foreach (var (x, y) in new[] { (214.0, 32.0), (262, 42), (392, 43), (446, 34) }) { s.Rect(x - 4, y, 8, 3, Iron, .3); s.Disc(x, y + 12, 9, 10, Paint2, (u, v) => .9 - (u * u) * .3 - ((int)((v + 1) * 5) % 2 == 0 ? .1 : 0)); s.Disc(x, y + 12, 3.4, 3.4, Paint1, (_, _) => .5); s.Rect(x - 3, y + 21, 6, 2, Iron, .3); s.Rect(x, y + 23, 1, 6, Paint2, .5); }
        // speakers and milk crates full of records
        s.Z = .5; void Crate(double x, double y, Rgba[] p) { for (int k = 0; k < 9; k++) s.Box(x + 3 + k * 4, y - 9 - Rnd(k, (int)x) * 4, 4, 16, k % 3 == 0 ? Paint2 : k % 3 == 1 ? Iron : Paint1, .4 + Rnd(k, 8) * .3); s.Box(x, y, 42, 26, p, .5); for (int a = 0; a < 6; a++) for (int b = 0; b < 3; b++) s.Rect(x + 4 + a * 6, y + 5 + b * 7, 4, 4, Iron, .06); }
        s.Box(20, 150, 58, 74, Iron, .28); foreach (double y in new[] { 172.0, 202 }) s.Disc(49, y, y > 180 ? 18 : 10, y > 180 ? 18 : 10, Iron, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .84 ? .5 : d > .34 ? .16 - (u + v) * .06 : .4; }); Crate(86, 198, Paint1); Crate(132, 198, Paint2); Crate(108, 172, Paint2); Crate(474, 198, Paint1); Crate(520, 198, Paint2);
        s.Box(566, 176, 64, 48, Iron, .3); s.Disc(598, 176, 24, 5, Iron, (u, v) => ((int)(Math.Sqrt(u * u + v * v) * 9) % 2 == 0 ? .1 : .24)); s.Disc(598, 176, 7, 2, Paint2, (_, _) => .7);
        // wet ground that keeps the light
        s.Z = .3; s.Field(0, 224, 640, 48, Wet, (x, y) => { double d = y - 224; bool pud = Fbm(x * .012, y * .05, 6) > .5; return (d < 2 ? .5 : .24) + (pud ? .14 + (Noise(x * .02, y * .9, 7) - .5) * .2 : (Rnd((int)x / 2, (int)y) - .5) * .12); });
        // one hard spotlight on the wall behind him
        s.Shift((x, y, z) => { double u = (x - cx) / 134, v = (y - 124) / 112.0, d = Math.Sqrt(u * u + v * v); return z < .55 && z > .35 ? -.06 : d < 1 && z > .55 ? .36 + (d < .92 ? .05 : -.08) : -.1 - .1 * Math.Abs(x - cx) / 320; }); s.Light(cx, 244, 210, 34, .5, .2, .4, 1.1); foreach (var (x, y) in new[] { (214.0, 44.0), (262, 54), (392, 55), (446, 46), (546, 50) }) s.Light(x, y, 60, 52, .24, .55, .95);
        var o = s.Resolve();
        o.Beam(P(cx + 40, -300), P(cx - 140, 262), P(cx + 140, 262), Warm, .2, .2); o.Glow(cx, 244, 150, 20, Warm, .5); foreach (var (x, y) in new[] { (214.0, 44.0), (262, 54), (392, 55), (446, 46) }) o.Glow(x, y, 34, 30, Gold, .7); o.Glow(546, 42, 60, 50, Gold, .35);
        // steam from the grating, snow that has not decided yet
        for (int y = 90; y < 232; y++) for (int x = 380; x < 540; x++) { double t = (232 - y) / 142.0, m = 462 + Math.Sin(y * .05) * 10 * t + t * 14, w = 12 + t * 40, d = Math.Abs(x - m) / w; if (d < 1) Lamp.Lay(o, x, y, Cold, (1 - d) * (1 - t) * .5 * (.3 + Fbm(x * .04, y * .05, 12)), 4); }
        for (int i = 0; i < 90; i++) o.Set((int)(Rnd(i, 61) * 640), (int)(Rnd(i, 62) * 230), i % 3 == 0 ? Cream : Cold);
        return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(); var K = Stage.Pal("060508", "0C0A0E", "171418", "282224", "4A3A30", "8A6434", "E0A848", "FFE8A8");
        // boombox, bottom left, close
        s.Z = .3; s.Line(K, .2, 3, 26, 196, 30, 178, 130, 178, 134, 196); s.Box(-8, 194, 176, 84, K, .2, .3); s.Box(-2, 200, 164, 14, K, .28, .1); for (int i = 0; i < 9; i++) s.Box(58 + i * 9, 203, 6, 7, K, i == 3 ? .9 : .4, .1); s.Box(56, 220, 54, 34, K, .12, .14); foreach (double x in new[] { 70.0, 96 }) s.Disc(x, 238, 7, 7, K, (u, v) => u * u + v * v < .2 ? .1 : .5);
        foreach (double x in new[] { 24.0, 138 }) s.Disc(x, 246, 27, 27, K, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? .74 : d > .8 ? .1 : d > .34 ? .16 + ((int)(d * 20) % 2 == 0 ? .07 : 0) - (u + v) * .05 : .42 - (u + v) * .2; }); s.Line(K, .6, .8, 150, 196, 182, 132); s.Edge(0, -1, .5, 0, 1); s.Edge(1, 0, .4, 0, 1);
        // hydrant on the right
        s.Z = .2; s.Rect(560, 214, 36, 60, K, .2); s.Disc(578, 214, 18, 15, K, (u, v) => .22 - u * .05); s.Rect(574, 193, 8, 8, K, .3); s.Rect(554, 212, 48, 7, K, .3); s.Rect(546, 228, 16, 14, K, .24); s.Rect(596, 228, 14, 14, K, .24); s.Disc(578, 236, 9, 9, K, (u, v) => u * u + v * v > .6 ? .5 : .2); s.Rect(552, 262, 52, 10, K, .26); s.Edge(-1, 0, .5, 0, .25); s.Edge(0, -1, .5, 0, .25);
        s.Bend(K, .2, 2.6, 160, 262, 240, 258, 300, 268, 400, 262, 480, 268, 560, 262); var o = s.Resolve();
        for (int i = 0; i < 26; i++) { double x = Rnd(i, 1) * 640, y = Rnd(i, 2) * 272; if (x is > 220 and < 430 && y is > 50 and < 190) continue; int q = 2 + (int)(Rnd(i, 3) * 2); o.Rect((int)x, (int)y, q, q, Cold); o.Rect((int)x, (int)y, q - 1, q - 1, Cream); }
        return o;
    }

    /// <summary>A golden stage microphone. at is the middle of the grille, deg points from the grille to the end of the handle.</summary>
    static void Mic(Doll d, Pt at, double deg, double k = 1.15)
    {
        Pt u = Dir(deg), n = Norm(u); d.Add(Mat.Prop, Doll.Ink0, t => { t.Ribbon([at + u * 7 * k, at + u * 44 * k], 5.4 * k, 3.6 * k).Vol(Grip, 4); t.Paint([at + u * 20 * k + n * 2, at + u * 25 * k + n * 2, at + u * 25 * k - n * 1, at + u * 20 * k - n * 1], Jade); });
        d.Add(Mat.Gold, Doll.Ink0, t => t.Ribbon([at + u * 7 * k, at + u * 10 * k], 7.6 * k, 7 * k).Vol(MicGold, 4)); d.Add(Mat.Gold, Doll.Ink0, t => { t.Disc(at, 9.6 * k, 9.6 * k).Vol(MicGold, 8); t.Tint((x, y, c) => ((x + y) % 4 == 0 || (x - y + 400) % 4 == 0) && c != MicGold.Hi ? c.Mul(.66, .6, .6) : c); t.Stroke(MicGold.Hi, at + n * 9 * k + u * 1, at - n * 9 * k + u * 1); });
    }
    static void Breath(Doll d, Pt p, double size, int seed)
    {
        var o = new PixelCanvas(240, 240); for (int i = 0; i < 9; i++) { double t = i / 8.0; Pt q = p + P(t * 42 * size, -t * 18 * size + (Rnd(i, seed) - .5) * 10); o.Ellipse(q, (4 + t * 9) * size, (3 + t * 7) * size, Cold); }
        for (int y = 0; y < 240; y++) for (int x = 0; x < 240; x++) if (o.Get(x, y).A > 0) { double t = (x - p.X) / (50 * size), a = .72 - t * .62; if (PixelCanvas.Bayer(x, y) < a) { bool top = o.Get(x, y - 2).A == 0; d.C.Set(x, y, top ? Cream : Cold); } }
    }

    public override PixelCanvas Frame(int i)
    {
        bool hit = i == 5; var d = new Doll { Light = Unit(P(.5, -.85)), K = 1.12, Neck = P(98, 108), Wind = -1 };
        double[] lean = [ 5, 10, -4, -2, -4, -7 ], head = [ 2, 12, -9, 16, 2, 10 ]; d.Lean = lean[i]; d.HeadRot = head[i]; d.Lips = new[] { Mouth.Smirk, Mouth.Shout, Mouth.Flat, Mouth.Flat, Mouth.Smirk, Mouth.Smirk }[i];
        if (i == 1) { d.Brow = 2; d.HeadOff = P(3, 1); } if (i == 2) { d.Brow = -5; d.Glint = .25; } if (i == 3) { d.Brow = 3; d.HeadOff = P(2, 2); d.Wind = -5; } if (i == 4) { d.Brow = -2; d.Glint = .55; } if (hit) { d.Wind = -9; d.Lift = 24; d.Glint = .85; }
        d.Tail(78, 200, 40, 214, 16, 188, 18, 148, i % 2 == 0 ? 40 : 34, i % 2 == 0 ? 128 : 122);
        if (i == 0) { d.Add(Mat.Metal, Doll.Ink0, t => t.Ribbon([P(192, 128), P(192, 240)], 2.6, 2.6).Vol(Grip, 3)); d.Add(Mat.Metal, Doll.Ink0, t => t.Ribbon([P(192, 126), P(182, 112)], 3, 4).Vol(Grip, 3)); }
        if (i >= 3) d.Arm(true, i == 3 ? P(204, 150) : P(210, 104), -1, i == 3 ? Hand.Fist : Hand.Drape, i == 3 ? 10 : 4, i != 3, 1.06);
        d.Leg(true, P(158, 300), -.8); d.Leg(false, P(72, 304), -.4); d.Skirt(30, 58); d.Torso(); d.Beads(i == 1 ? 3 : hit ? -5 : 0); d.Head();
        switch (i)
        {
            case 0: d.Arm(true, P(176, 140), -1, Hand.Fist, -40, false); Mic(d, P(178, 98), 74); d.Palm(P(170, 140), -30, Hand.Fist, true, false); d.Arm(false, P(48, 188), -1, Hand.Fist, 70, false); break;
            case 1: { Pt m = d.Hd(86, 72); d.Arm(true, m + P(16, 44), -1, Hand.Fist, -100, false); Mic(d, m, 66); d.Palm(m + P(16, 38), -118, Hand.Fist, true, false); d.Arm(false, P(28, 92), -1, Hand.Open, -120, false); break; }
            case 2: d.Arm(true, P(172, 168), -1, Hand.Fist, 30, false); Mic(d, P(196, 150), 126); d.Palm(P(170, 166), 20, Hand.Fist, true, false); d.Arm(false, d.Hd(46, 88), 1, Hand.Point, -34, true); break;
            case 3: Mic(d, P(222, 128), 98, 1.05); d.Palm(P(204, 150), 10, Hand.Fist, true, false); d.Arm(false, P(36, 98), -1, Hand.Open, -96, false); break;
            case 4: d.Arm(false, P(56, 190), -1, Hand.Drape, 84, false); break;
            default: d.Arm(false, d.Hd(16, 40), -.9, Hand.Pinch, -36); break;
        }
        if (i == 4) { Mic(d, P(214, 186), -68, 1.05); }
        d.Grade((x, y, c, m) => hit ? c.Mul(1.04, .98, .8).Plus(Gold, .14) : c.Mul(1, .92, .78).Mul(i == 4 ? .66 : 1, i == 4 ? .66 : 1, i == 4 ? .72 : 1).To(Rgba.Hex("1A1210"), Math.Clamp((y - 130) / 300.0, 0, .3)));
        d.Rim(1, 0, hit ? Rgba.Hex("FFF6C8") : Warm, hit ? 3 : 2); d.Rim(0, -1, hit ? Gold : Warm, 1); d.Rim(-1, 0, Jade, hit ? 3 : 2); if (hit) d.Rim(0, 1, Warm, 3); d.Ink(Doll.Ink0);
        if (i is 0 or 2) Breath(d, d.Hd(82, 66), i == 0 ? .7 : 1, i); if (i == 1) Breath(d, d.Hd(98, 60), .9, i); if (i == 3) Breath(d, d.Hd(82, 70), .8, i); if (i == 4) Breath(d, d.Hd(82, 66), .6, i);
        if (i == 4) for (int k = -1; k < 2; k++) for (int y = 130; y < 166 - Math.Abs(k) * 8; y++) if (y % 6 < 4) d.C.Set(212 + k * 7, y, k == 0 ? Cream : Gold);
        if (hit) for (int k = 0; k < 46; k++) { double x = Rnd(k, 71) * 240, y = 240 - Math.Pow(Rnd(k, 72), 1.6) * 90; if (d.C.Get((int)x, (int)y).A > 0) continue; int q = 1 + (int)(Rnd(k, 73) * 4); d.C.Rect((int)x, (int)y, q, q, k % 3 == 0 ? Orange : k % 3 == 1 ? Gold : Rgba.Hex("602E26")); }
        return d.C;
    }

    public override PixelCanvas Burst(int i)
    {
        // it lands. A comic-book blast in halftone, sprayed over with the colors of the wall
        var o = new PixelCanvas(640, 272); Pt c = P(414, 226); double[] keep = [ 1.6, 1.25, .92, .62, .36, .16 ];
        for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            double dx = x - c.X, dy = (y - c.Y) * 1.15, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) * 57.2958; const double S = 12;
            // the picture is made of dots, and the dots get smaller from the middle out
            double gx = x * .7071 + y * .7071, gy = -x * .7071 + y * .7071, fx = gx / S - Math.Floor(gx / S) - .5, fy = gy / S - Math.Floor(gy / S) - .5, dot = Math.Sqrt(fx * fx + fy * fy), left = keep[i] - Math.Max(0, 1 - r / (90 + i * 95)) * (i == 0 ? 0 : 1.5);
            if (dot > left * .72) continue; bool rim = left < .98 && dot > left * .72 - .12;
            double wedge = ((a + 720 + i * 3) / 15) % 2, w = r / 520; Rgba k = wedge < 1 ? (w < .42 ? Rgba.Hex("FFD25A") : w < .8 ? Gold : Rgba.Hex("D07A28")) : (w < .3 ? Cream : w < .62 ? Orange : Rgba.Hex("A8402A"));
            double shade = Math.Max(0, w - .12) * .62; if (dot < shade) k = wedge < 1 ? Rgba.Hex("B4502A") : Rgba.Hex("6E1E22"); if (Math.Abs(wedge - Math.Round(wedge)) < .7 / Math.Max(4, r * .262) * 2.4) k = Black;
            double groove = Math.Abs(r - 60 - i * 92); if (groove < 26 - i * 3) { k = ((int)(groove / 3) % 2 == 0) ? Black : Rgba.Hex("2A2026"); if (Math.Abs(Math.Sin((a + 40) / 57.3)) < .13) k = Rgba.Hex("8A7A6C"); } // a record's grooves as the shock wave
            o.Px[y * 640 + x] = rim ? Black : k;
        }
        void Star(Pt p, double r0, double r1, int n, double turn, Rgba q) { var v = new List<Pt>(); for (int k = 0; k < n * 2; k++) v.Add(p + Dir(turn + k * 180.0 / n, k % 2 == 0 ? r0 * (.82 + Rnd(k, n) * .4) : r1) is var z ? P(z.X, p.Y + (z.Y - p.Y) * .86) : p); o.Poly(v, q); }
        if (i < 3) { double g = 1 + i * .5; Star(c, 150 * g, 78 * g, 13, i * 9, Black); if (i < 2) { Star(c, 138 * g, 72 * g, 13, i * 9, Cream); Star(c, 104 * g, 54 * g, 13, i * 9 + 6, Gold); Star(c, 64 * g, 32 * g, 11, i * 9, Cream); } else for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++) { double q = Math.Sqrt(Math.Pow(x - c.X, 2) + Math.Pow((y - c.Y) * 1.15, 2)); if (q < 232 && o.Get(x, y) == Black && PixelCanvas.Bayer(x, y) < 1.1 - q / 300 + .3) o.Erase(x, y); } }
        // cracks in the ground
        if (i < 2) for (int n = 0; n < 9; n++) { double a = 176 + n * 23.5; Pt e = c + P(Math.Cos(a / 57.3) * (250 - i * 26), Math.Sin(a / 57.3) * (120 - i * 12)); o.Bolt(c + Dir(a, 10 + i * 34), e, 6.5 - i, 9, n + 60, 7, Black, Rgba.Hex("6E1E22")); }
        // spray cans had an opinion too
        for (int n = 0; n < 9 && i < 5; n++)
        {
            double a = 188 + n * 21, r = 120 + Rnd(n, 21) * 150 + i * 34; Pt p = c + P(Math.Cos(a / 57.3) * r * 1.35, Math.Sin(a / 57.3) * r * .8); double k = (26 + Rnd(n, 22) * 22) * (1 - i * .15); if (i > 1 && Math.Abs(p.X - 320) < 135 + k) continue; Rgba q = n % 3 == 0 ? Jade : n % 3 == 1 ? Leaf : CorePalette.Magenta; var v = new List<Pt>(); for (int m = 0; m < 26; m++) v.Add(p + Dir(m * 13.85, k * (m % 2 == 0 ? .58 + Rnd(n, m, 4) * .14 : .74 + Rnd(n, m, 5) * Rnd(n, m, 6) * 1.1))); var ink = v.Select(z => p + (z - p) * (1 + 3 / k)).ToList(); o.Poly(PixelCanvas.Smooth(ink), Black); o.Poly(PixelCanvas.Smooth(v), q);
            for (int m = 0; m < 2; m++) { double dx = (m - .5) * k * (.5 + Rnd(n, m, 12) * .3), l = k * (.35 + Rnd(n, m, 6) * .8) + i * 5; o.Limb(p + P(dx, k * .3), p + P(dx, k * .3 + l), 3.2, 3.6, Black); o.Limb(p + P(dx, k * .3), p + P(dx, k * .3 + l), 2, 2.4, q); } o.Ellipse(p + P(-k * .2, -k * .24), k * .16, k * .08, q.To(Cream, .7), -30); for (int m = 0; m < 10; m++) { Pt z = p + Dir(Rnd(n, m, 7) * 360, k * (1.2 + Rnd(n, m, 8) * .7)); int sz = 1 + (int)(Rnd(n, m, 9) * 3); o.Rect((int)z.X, (int)z.Y, sz, sz, q); }
        }
        return o;
    }
}

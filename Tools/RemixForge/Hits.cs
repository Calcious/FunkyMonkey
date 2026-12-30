using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Greatest Hits. Four record sleeves in four beats, two bosses on each, and Funky plays both of them at once. One beat of nothing. Then the sleeve with his own name on it.</summary>
public sealed class Hits : Scene
{
    static Rgba X(string h) => Rgba.Hex(h);
    static readonly Rgba Nk = X("0E0812"), White = X("FFFFFF"), Cream = X("FFF6D8"), GoldC = X("F2B134"), Pale = X("FFE08A"), Orange = X("F68A3C"), Mag = CorePalette.Magenta, Rose = X("FF7DB0"), Plum = X("6A1440"), Teal = X("2C8A80");
    /// <summary>Goat, Hawk, Crowbain, Peacock, Bamboo, Rat, Owl, Flamingo: main colour, dark, light.</summary>
    static readonly (Rgba A, Rgba B, Rgba C)[] Eight = [(X("FF6A1E"), X("3A0C10"), X("FFD23C")), (X("18D8F0"), X("1A1050"), X("FF4AC8")), (X("C8742E"), X("26241E"), X("C8B878")), (X("9A3CFF"), X("120A3A"), X("4AF0B0")), (X("F0C030"), X("1A3A24"), X("F6F0DC")), (X("7CF03C"), X("16181C"), X("FF4A8C")), (X("8E6AE0"), X("0E0C22"), X("DCD8F4")), (X("FF3CA4"), X("4A0A4E"), X("50E8FF"))];
    static readonly Rgba[] Wood = Stage.Pal("0A0608", "1C1010", "341E18", "573224", "835034", "B87C48", "F0C07C"), Brass = Stage.Pal("1C0E08", "4E280E", "96601A", "DCA030", "FFD868", "FFF6D0"), Vinyl0 = Stage.Pal("040306", "0C0A10", "18141E", "2C2634", "4C4458", "9088A0"), Neon0 = Stage.Pal("3A0A28", "7A1048", "D01E74", "FF4A9C", "FF9CC8", "FFFFFF"), Paper = Stage.Pal("1A1210", "4A3A30", "8E7A60", "CDB88E", "FFF0C8");

    // ---------------------------------------------------------------- a sleeve: two covers meet along the diagonal
    const int L = 20, T = 14, Sz = 200;
    static void Sleeve(PixelCanvas o, int a, int b)
    {
        for (int y = T; y < T + Sz; y++) for (int x = L; x < L + Sz; x++) { double u = (x + .5 - L) / Sz, v = (y + .5 - T) / Sz, d = u + v - 1; Rgba c = Math.Abs(d) < .011 ? White : Math.Abs(d) < .024 ? GoldC : Cover(d < 0 ? a : b, d < 0 ? u : 1 - u, d < 0 ? v : 1 - v, x, y, d > 0); if (u < .015 || v < .015 || u > .985 || v > .985) c = Cream; else if (u < .025 || v < .025 || u > .975 || v > .975) c = Nk; o.Set(x, y, c); }
    }
    /// <summary>One cover, as a pattern. (u, v) is 0,0 in the outer corner of its half and grows towards the diagonal; low is the half at the lower right.</summary>
    static Rgba Cover(int k, double u, double v, int x, int y, bool low)
    {
        var (A, B, C) = Eight[k]; double bay = PixelCanvas.Bayer(x, y), r = Math.Sqrt(u * u + v * v), an = Math.Atan2(v, u) * 57.2958; Rgba Two(double t, Rgba p, Rgba q) => t > bay ? q : p;
        double h = low ? 1 - v : v, w = low ? 1 - u : u; // the right way up again
        switch (k)
        {
            case 0: { double f = Fbm(w * 9, h * 5 + 2, 4) * .9 + h * .9; return f > 1.02 ? C : f > .84 ? A : f > .7 ? A.To(B, .5) : Two((f - .4) * 1.6, B, B.To(A, .25)); } // fire from below
            case 1: { double sx = w - .74, sy = h - .66, sr = Math.Sqrt(sx * sx + sy * sy); if (h > .82) { double p = (w - .6) / (h - .7); return Math.Abs(p * 2.2 - Math.Round(p * 2.2)) < .07 || (.1 / (h - .74)) % .28 < .05 ? A : B; } if (sr < .3 && !(h > .6 && (h * 28) % 2 < (h - .56) * 5)) return Two((h - .4) * 2.4, X("FFE24A"), C); return Two((h - .4) * .9, B, B.To(C, .5)); } // a sun with bars over a grid
            case 2: { double rain = Math.Abs((w * 23 + h * 7) % 1); int col = (int)Math.Floor(w * 23 + h * 7); if (rain < .16 && (h * 6 + Rnd(col, 3) * 4) % 1.6 < .8) return C; double st = Fbm(w * 7, h * 7, 9); return st > .6 ? A : st > .54 ? A.To(B, .45) : Two(st * .8, B, B.To(A, .22)); } // rust and rain
            case 3: { double b = (r * 9) % 1; int ring = (int)(r * 9); return b < .34 ? ring % 2 == 0 ? A : C : Two(1 - r * 1.2, B, B.To(A, .4)); } // bass, in rings
            case 4: { double bx = (h * 12) % 1, by = (w * 6 + (int)(h * 12) % 2 * .5) % 1; double tag = Math.Abs(Math.Sin(w * 15) * .1 + .36 - h); if (tag < .045) return A; if (tag < .062) return Nk; return bx < .13 || by < .06 ? B.To(Nk, .5) : Rnd((int)(h * 12), (int)(w * 6 + (int)(h * 12) % 2 * .5), 7) > .62 ? B.To(C, .22) : B.To(C, .1); } // bricks and a tag
            case 5: { double q = (w * 1.2 + h) * 7; bool st = q % 1 < .42; int cx = (int)(w * 5), cy = (int)(h * 5); double jag = Math.Abs(h - .72 + ((w * 11) % 1 < .5 ? (w * 11) % 1 : 1 - (w * 11) % 1) * .16); if (jag < .04) return C; return st ? A : Rnd(cx, cy, 4) > .7 ? B.To(White, .14) : B; } // torn stripes
            case 6: { double mx = w - .24, my = h - .28, mr = Math.Sqrt(mx * mx + my * my); if (mr < .19) return Fbm(w * 14, h * 14, 5) > .58 ? C.To(A, .35) : C; if (mr < .215) return A; double cl = Fbm(w * 5, h * 13, 8); return cl > .6 ? A.To(B, .4) : Two(1 - mr * 1.5, B, B.To(A, .45)); } // the moon, once
            default: { double q = an % 18; if (Hash(w, h)) return White; return q < 9 ? A : q < 10.4 ? White : (int)(an / 18) % 2 == 0 ? B.To(A, .3) : C; } // spotlights
        }
        static bool Hash(double a, double b) { double p = a * 7, q = b * 7; int i = (int)p, j = (int)q; double dx = Math.Abs(p - i - .5), dy = Math.Abs(q - j - .5); return Rnd(i, j, 12) > .72 && dx * dy < .006 && dx + dy < .34; }
    }

    // ---------------------------------------------------------------- what he holds
    static readonly Ramp Lid = Ramp.Of("14161A", "4A525A", "8A949C", "C4CCD0", "FFFFFF"), Mic = Ramp.Of("3A200A", "A8741A", "F0C030", "FFE888", "FFFFFF"), Mesh = Ramp.Of("101014", "3A3A46", "6E6E80", "B0B0C0", "FFFFFF"), Horn = Ramp.Of("3A2A1E", "A08A6A", "E0D0AC", "FFF6DC", "FFFFFF"), Visor = Ramp.Of("0A1A3A", "0A7AB8", "18D8F0", "A0FFFF", "FFFFFF"), Fan = Ramp.Of("5A0638", "C40A70", "FF3CA4", "FF8CCB", "FFE0F4"), Quill = Ramp.Of("06050C", "17132A", "2C2646", "5A4E86", "B0A0E8");
    static void Trash(Doll d, Pt c, double deg) { d.Add(Mat.Metal, Lid.Line, t => { t.Disc(c, 33, 29, deg).Vol(Lid, 9, .8); foreach (double q in new[] { 25.0, 15 }) for (int k = 0; k < 40; k++) t.Stroke(Lid.Dark, c + P(Math.Cos(k * .157) * q, Math.Sin(k * .157) * q * .88).Rotate(deg), c + P(Math.Cos((k + 1) * .157) * q, Math.Sin((k + 1) * .157) * q * .88).Rotate(deg)); t.Stroke(Lid.Line, c + P(12, -14), c + P(22, -4), c + P(16, 6)); t.Spot(c + P(-14, 10), 5, 3, Eight[5].A, -30); }); d.Add(Mat.Metal, Lid.Line, t => t.Ribbon([c + P(-8, 2).Rotate(deg), c + P(0, -7).Rotate(deg), c + P(8, 2).Rotate(deg)], 2.4, 2.4, 2.4).Vol(Lid, 2)); }
    static void Microphone(Doll d, Pt h, double deg) { Pt u = Dir(deg); d.Add(Mat.Gold, Mic.Line, t => t.Ribbon([h - u * 18, h + u * 14], 3.2, 4.6).Vol(Mic, 4)); d.Add(Mat.Metal, Mesh.Line, t => { t.Disc(h + u * 20, 8, 8).Vol(Mesh, 6); for (int k = -2; k < 3; k++) t.Stroke(Mesh.Dark, h + u * 20 + Dir(deg + 45, 9) + Norm(Dir(deg + 45)) * k * 3.4, h + u * 20 - Dir(deg + 45, 9) + Norm(Dir(deg + 45)) * k * 3.4); }); }

    public override PixelCanvas Frame(int i)
    {
        var d = new Doll { K = 1, Light = Unit(P(-.35, -.9)), Wind = new double[] { -8, -3, -5, -10, 0, -12 }[i], Lift = i == 5 ? 9 : i == 3 ? 6 : 0 }; const double G = 224; var o = new PixelCanvas(240, 240); int a = i * 2, b = i * 2 + 1; if (i < 4) Sleeve(o, a, b);
        switch (i)
        {
            case 0: // horns for the goat; the other arm is already in the convertible
                d.Neck = P(108, 98); d.Lean = -8; d.HeadRot = -8; d.Lips = Mouth.Shout; d.Brow = 3; d.Tail(96, 168, 60, 182, 40, 194, 26, 176, 18, 182); d.Arm(true, P(190, 104), -1, Hand.Point, -4); d.Leg(true, P(172, G), -1); d.Leg(false, P(76, G), 1); d.Torso(); d.Skirt(26); d.Beads(-2);
                foreach (var (s, x, y, tx, ty) in new[] { (-1, 30.0, 16.0, 20.0, -14.0), (1, 64, 14, 82, -12) }) { Pt p = d.Hd(x, y), q = d.Hd(x + s * 12, y - 6), r = d.Hd(tx + s * 4, ty); d.Add(Mat.Prop, Horn.Line, t => { t.Ribbon([p, q, r], 6.4, 5, .8).Vol(Horn, 5); foreach (double w in new[] { .25, .5 }) t.Stroke(Horn.Dark, Mix(p, q, w) + P(-6, 2), Mix(p, q, w) + P(6, -2)); }); } d.Head(); d.Arm(false, P(42, 66), 1, Hand.Horns, -108, false);
                Bar(d); foreach (double y in new[] { -9.0, -4, 1, 6 }) o.Limb(P(206, 103 + y), P(218, 103 + y * 1.5), 1.2, 1.2, White); break;
            case 1: // the cardigan is his, the finger is hers to press: one button, and the floor goes
                d.Cardigan = true; d.Coat = Ramp.Of("1E0E0C", "5A2418", "8E3A24", "B8603C", "E09468"); d.CoatFar = d.Coat.Down; d.Neck = P(110, 100); d.Lean = 5; d.HeadRot = 16; d.HeadOff = P(2, 3); d.Lips = Mouth.Flat; d.Brow = -2; d.Tail(96, 172, 62, 188, 44, 186, 34, 168, 24, 172); d.Leg(true, P(154, G), -1); d.Leg(false, P(92, G), 1); d.Torso(); d.Skirt(24); d.Head(); d.Arm(false, d.B(-20, 62), 1, Hand.Drape, 40); d.Arm(true, P(188, 146), -1, Hand.Point, 62);
                for (int k = 0; k < 3; k++) { double r = 9 + k * 8; for (int q = 0; q < 60; q++) { Pt p = P(204, 178) + P(Math.Cos(q * .105) * r * 1.2, Math.Sin(q * .105) * r * .42); if (p.X < 218) o.Limb(p, p, 1.4, 1.4, k == 0 ? White : k == 1 ? Eight[3].C : Eight[3].A); } } break;
            case 2: // he does take the mic this time, and brings a lid for the applause
                d.Neck = P(112, 96); d.Lean = -4; d.HeadRot = -4; d.Lips = Mouth.Shout; d.Brow = 4; d.Tail(98, 168, 62, 180, 42, 172, 30, 154, 18, 158); d.Leg(true, P(170, G), -1); d.Leg(false, P(84, G), 1); d.Torso(); d.Skirt(26); d.Beads(1); d.Head(); { Pt h = d.Arm(false, P(94, 118), 1, Hand.Fist, -34); Microphone(d, h + P(8, -6), -44); d.Palm(h, -34, Hand.Fist, false); } d.Arm(true, P(186, 96), 1, Hand.Fist, -40); Trash(d, P(194, 86), 14); break;
            case 3: // one blade low for the owl, one leg very high for the flamingo
                d.Neck = P(94, 102); d.Lean = -14; d.HeadRot = -6; d.HeadOff = P(2, 0); d.Lips = Mouth.Smirk; d.Brow = -2; d.Tail(92, 174, 60, 194, 38, 194, 26, 178, 14, 184); d.Arm(true, P(150, 44), 1, Hand.Open, -70); d.Leg(false, P(108, G), -1); d.Torso(); d.Skirt(24); d.Leg(true, P(204, 110), -1, -62, 1.12); d.Beads(-3); d.Head(); { Pt h = P(52, 140); d.Arm(false, h, 1, Hand.Fist, 120, true, 1, () => d.Katana(h + P(-2, 6), 108, 74)); }
                for (int k = 0; k < 7; k++) { Pt p = P(34 + Rnd(k, 3) * 60, 34 + Rnd(k, 4) * 120); Plume.Draw(o, p, 60 + Rnd(k, 5) * 70, 18 + Rnd(k, 6) * 12, 5, 24, k, Nk, Quill.Light, Eight[6].A, Eight[6].C); } for (int k = 0; k < 7; k++) { Pt p = P(150 + Rnd(k, 13) * 60, 130 + Rnd(k, 14) * 66); o.Poly(IntroPop.Star5(p, 8, k * 31), Plum); o.Poly(IntroPop.Star5(p, 6, k * 31), k % 2 == 0 ? White : Pale); } break;
            case 4: // and then nothing. Eight records wait for the ninth.
                d.Neck = P(118, 108); d.HeadRot = 16; d.HeadOff = P(2, 5); d.Lips = Mouth.Flat; d.Tail(104, 170, 72, 186, 50, 182, 40, 164, 30, 170); d.Arm(true, d.B(26, 62), -1, Hand.Fist, 150); d.Leg(true, P(142, G), -1); d.Leg(false, P(106, G), -1); d.Torso(); d.Skirt(26); d.Beads(); d.Head(); d.Arm(false, d.Hd(76, 32), 1, Hand.Pinch, -30); Round(o, P(120, 118), 92, 0, 15, .55); break;
            default: // his own. Nobody else has this one.
                d.Neck = P(112, 96); d.Lean = -9; d.HeadRot = -9; d.Lips = Mouth.Shout; d.Brow = -3; d.Glint = .5; d.Tail(98, 170, 62, 184, 40, 172, 34, 150, 20, 148); d.Arm(true, P(176, 34), 1, Hand.Point, -62); d.Leg(true, P(174, G), -1); d.Leg(false, P(74, G), 1); d.Torso(); d.Skirt(26); d.Beads(-3); d.Head(); { Pt h = P(48, 116); d.Arm(false, h, 1, Hand.Fist, 150, true, 1, () => d.Katana(h + P(-4, -4), 254, 94, null, 6, 26)); } Sun(o, P(120, 118)); Round(o, P(120, 118), 98, 22.5, 13, 1); break;
        }
        if (i < 4) { var (A, _, C) = Eight[a]; Rgba B2 = Eight[b].A; d.Grade((x, y, c, m) => { double s = (x + y - 210) / 90.0; return c.To(s < 0 ? A : B2, Math.Clamp(Math.Abs(s), 0, 1) * .15); }); d.Rim(0, -1, White, 1); d.Rim(-1, 0, Eight[a].C, 1); d.Rim(1, 0, B2, 1); }
        else if (i == 4) { d.Grade((x, y, c, m) => c.Mul(.5, .4, .56)); d.Rim(0, -1, Rose, 1); d.Rim(-1, 0, Mag, 1); d.Rim(1, 0, GoldC, 1); } else { d.Grade((x, y, c, m) => c.To(Mag, Math.Clamp((y - 150) / 90.0, 0, 1) * .14)); d.Rim(0, -1, White, 1); d.Rim(-1, 0, Pale, 2); d.Rim(1, 0, Rose, 2); }
        d.Ink(Nk); d.Behind(o); return d.C;
        void Bar(Doll q) { Pt[] V(params double[] v) => [.. Pts(v).Select(p => q.Hd(p.X, p.Y))]; q.Add(Mat.Metal, Visor.Line, t => { t.Shape(V(38, 42, 80, 39, 82, 47, 77, 54, 62, 52, 44, 56, 38, 51)).Vol(Visor, 6, .7); t.Stroke(White, V(42, 45, 76, 42)); t.Stroke(Eight[1].C, V(42, 53, 60, 50, 78, 51)); }); }
    }
    static void Disc(PixelCanvas o, Pt c, double r, int k, double sheen, double lit = 1)
    {
        Rgba A = k < 0 ? Mag : Eight[k].A, C = k < 0 ? GoldC : Eight[k].C; o.Ellipse(c, r + 2, r + 2, Nk); o.Ellipse(c, r, r, (u, v) =>
        {
            double d = Math.Sqrt(u * u + v * v); Rgba q; if (d * r < 1.5) q = Cream; else if (d < .42) q = d > .36 ? Cream : d is > .2 and < .26 ? C : A; else { double a = Math.Abs(((Math.Atan2(v, u) * 57.3 - sheen) % 180 + 270) % 180 - 90); q = d > .95 ? A : a < 10 ? X("E8E0F0") : a < 24 ? X("6E6480") : (int)(d * r) % 3 == 0 ? X("3A3246") : X("1A1622"); } return q.Mul(lit, lit, lit);
        });
    }
    static void Round(PixelCanvas o, Pt c, double r, double turn, double size, double lit) { for (int k = 0; k < 8; k++) Disc(o, c + Dir(-90 + turn + k * 45, r), size, k, -40 + k * 14, lit); }
    static void Sun(PixelCanvas o, Pt c) { for (int k = 0; k < 24; k++) { double a = k * 15, l = k % 3 == 0 ? 114 : 100; if (k % 3 == 0) o.Poly([c + Dir(a - 9, 70), c + Dir(a, l + 4), c + Dir(a + 9, 70)], Nk); o.Poly([c + Dir(a - 7, 70), c + Dir(a, l), c + Dir(a + 7, 70)], k % 3 == 0 ? GoldC : Mag); } o.Ellipse(c, 86, 86, Nk); foreach (var (r, k) in new[] { (84.0, Mag), (76, Orange), (68, GoldC), (60, Cream) }) o.Ellipse(c, r, r, k); }

    // ---------------------------------------------------------------- a record shop after closing time
    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 }; double Cx = 320, Cy = 128; s.Field(0, 0, 640, 214, Wood, (x, y) => .3 + (Fbm(x * .02, y * .4, 3) - .5) * .16 + (y % 38 < 2 ? -.14 : y % 38 < 3 ? .1 : 0));
        // shelves full of spines, all the music there is
        s.Z = .9; foreach (int x0 in new[] { 0, 468 }) for (int row = 0; row < 5; row++)
        {
            int y = 4 + row * 42; s.Rect(x0, y, 172, 38, Wood, .08); int x = x0 + 2, n = 0; while (x < x0 + 168) { int w = 2 + (int)(Rnd(x, row, 5) * 3), k = (int)(Rnd(x, row, 6) * 8), tilt = Rnd(x, row, 7) > .93 ? 3 : 0; double h = 32 - Rnd(x, row, 8) * 3; var p = new[] { Nk, Eight[k].B, Eight[k].A.To(Eight[k].B, .55), Eight[k].A.To(Eight[k].B, .2), Eight[k].C }; s.Rect(x, y + 36 - h, w, h, p, .36 + Rnd(x, row, 9) * .34); s.Rect(x, y + 36 - h, 1, h, p, .2); if (w > 2) s.Rect(x + 1, y + 12 + Rnd(x, row, 10) * 8, w - 1, 6, Paper, .7); x += w + tilt; n++; } s.Rect(x0, y + 36, 172, 5, Wood, .56); s.Rect(x0, y + 36, 172, 1, Wood, .86); s.Rect(x0, y + 41, 172, 2, Wood, .06);
        }
        // the eight, framed under their own lamps
        s.Z = .7; var spots = new List<(Pt, int)>(); for (int k = 0; k < 8; k++) { double x = (k < 4 ? 46 : 510) + k % 2 * 84, y = 58 + k % 4 / 2 * 92; spots.Add((P(x, y), k)); s.Box(x - 36, y - 36, 72, 72, Brass, .5, .22); s.Rect(x - 32, y - 32, 64, 64, Vinyl0, .1); s.Rect(x - 8, y - 45, 16, 4, Brass, .9); s.Rect(x - 1, y - 42, 2, 6, Brass, .5); }
        // his sign in the middle: a turning record of neon
        s.Z = .8; s.Disc(Cx, Cy, 122, 122, Vinyl0, (u, v) => { double d = Math.Sqrt(u * u + v * v), a = Math.Abs(((Math.Atan2(v, u) * 57.3 + 50) % 180 + 270) % 180 - 90); return ((int)(d * 122) % 4 == 0 ? .22 : .34) + (a < 10 ? .34 : a < 26 ? .16 : 0); }); void Ring(double r, double t, double w) { for (int k = 0; k < 180; k++) { Pt a = P(Cx, Cy) + Dir(k * 2, r), b = P(Cx, Cy) + Dir(k * 2 + 2, r); s.Line(Neon0, t * .55, w + 1.4, a.X, a.Y, b.X, b.Y); } for (int k = 0; k < 180; k++) { Pt a = P(Cx, Cy) + Dir(k * 2, r), b = P(Cx, Cy) + Dir(k * 2 + 2, r); s.Line(Neon0, t, w * .5, a.X, a.Y, b.X, b.Y); } } Ring(122, .9, 2); Ring(108, .6, 1); for (int k = 0; k < 40; k++) { Pt a = P(Cx, Cy) + Dir(k * 9, 115); s.Disc(a.X, a.Y, 2.2, 2.2, Brass, (_, _) => k % 2 == 0 ? 1 : .7); }
        // floor: warm boards
        s.Z = .4; s.Field(0, 214, 640, 58, Wood, (x, y) => { double q = y - 204, wx = (x - 320) / q * 5 + 60; return y < 216 ? .86 : .5 + (Rnd((int)Math.Floor(wx), 5) - .5) * .14 - (wx - Math.Floor(wx) < .06 ? .16 : 0); }); s.Shift((x, y, z) => -.16 * Math.Pow(Math.Abs(x - 320) / 320.0, 2)); var o = s.Resolve();
        foreach (var (p, k) in spots) { for (int y = -30; y < 30; y++) for (int x = -30; x < 30; x++) { double u = (x + 30.5) / 60, v = (y + 30.5) / 60; o.Set((int)p.X + x, (int)p.Y + y, Cover(k, u * .72, v * .72, (int)p.X + x, (int)p.Y + y, false)); } Disc(o, p, 21, k, -40 + k * 9); o.Beam(P(p.X, p.Y - 46), P(p.X - 40, p.Y + 40), P(p.X + 40, p.Y + 40), Cream, .26, .8); }
        o.Glow(Cx, Cy, 190, 150, Mag, .3); o.Glow(Cx, 236, 150, 26, Pale, .6); o.Beam(P(Cx, -30), P(Cx - 96, 256), P(Cx + 96, 256), Pale, .24, .4); return o;
    }
    public override PixelCanvas Front()
    {
        // crates in front, sleeves standing in them, one of them pulled half out
        var s = new Stage { Z = .3 }; void Crate(double x, double w, double y, int seed) { int n = (int)(w / 9); for (int k = 0; k < n; k++) { double h = 13 + Rnd(k, seed) * 7 + (k == n / 2 ? 12 : 0), a = x + 4 + k * (w - 10) / n; int e = (k + seed) % 8; var p = new[] { Nk, Eight[e].B, Eight[e].A.To(Eight[e].B, .5), Eight[e].A, Eight[e].C }; s.Poly(p, (i, j) => j < y - h + 2 ? .95 : .56, a, y - h, a + 13, y - h - 2, a + 13, y + 4, a, y + 4); } s.Box(x, y, w, 40, Wood, .44, .2); foreach (double q in new[] { 9.0, 19 }) s.Rect(x, y + q, w, 2, Wood, .1); foreach (double q in new[] { x + 2, x + w - 7 }) s.Rect(q, y, 5, 40, Wood, .6); s.Rect(x + w / 2 - 13, y + 4, 26, 4, Vinyl0, .1); }
        Crate(-14, 118, 246, 2); Crate(108, 74, 256, 5); Crate(462, 72, 256, 7); Crate(538, 118, 246, 4); s.Shift((x, y, z) => -.1); s.Edge(0, -1, .24, 0, 1); return s.Resolve();
    }

    public override PixelCanvas Burst(int i)
    {
        // one record made of the eight colours opens across the picture; what it leaves is magenta and gold, and sleeves in the air
        var o = new PixelCanvas(640, 272); Pt c = P(318, 146); double grow = new[] { 250.0, 440, 700, 0, 0, 0 }[i], hole = new[] { 0.0, 150, 420, 0, 0, 0 }[i];
        if (grow > 0) for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            Pt q = P(x + .5, y + .5) - c; double r = q.Length, a = Math.Atan2(q.Y, q.X) * 57.2958 + 360 + i * 14 - r * .06; if (r > grow || r < hole) continue; double t = (r - hole) / (grow - hole) + (PixelCanvas.Bayer(x, y) - .5) * .03; int k = (int)(a / 45) % 8; double seam = a % 45;
            Rgba e; if (hole == 0) e = t < .42 ? White : t < .5 ? Pale : t < .56 ? GoldC : t < .62 ? Mag : seam < 2 ? White : t > .95 ? Cream : (int)(r / 7) % 2 == 0 ? Eight[k].A : Eight[k].A.To(White, .3); else e = t < .08 ? White : t < .2 ? GoldC : t < .32 ? Mag : t > .94 ? Cream : seam < 1.6 ? White : (int)(r / 9) % 2 == 0 ? Eight[k].A : Eight[k].C; o.Px[y * 640 + x] = e;
        }
        double go = new[] { .34, .68, .92, 1.04, 1.1, 1.14 }[i]; double Fall(double z) => Math.Pow(Math.Max(0, i - 1), 1.5) * (8 + z * 12);
        if (i < 5) for (int k = 0; k < 24; k++)
        {
            double a = k * 15 + Rnd(k, 3) * 10, z = Rnd(k, 4), far = (150 + 230 * Rnd(k, 5)) * go; Pt p = c + P(Math.Cos(a / 57.3) * far * 1.1, Math.Sin(a / 57.3) * far * .56 + Fall(z)); double w = 11 + z * 12 - i, turn = Rnd(k, 6) * 180 + i * (k % 2 == 0 ? 24 : -24);
            if (k % 2 == 0) { Pt u = Dir(turn, w), m = Norm(u) * (.5 + .5 * Math.Abs(Math.Cos(i * .6 + k))); Pt[] f = [p - u - m, p + u - m, p + u + m, p - u + m]; for (int j = 0; j < 4; j++) o.Limb(f[j], f[(j + 1) % 4], 2, 2, Nk); o.Poly(f, Eight[k / 2 % 8].A); o.Poly([f[0], f[1], f[3]], Eight[(k / 2 + 1) % 8].C); for (int j = 0; j < 4; j++) o.Line(f[j], f[(j + 1) % 4], Cream); }
            else { double flat = .35 + .65 * Math.Abs(Math.Cos(i * .7 + k * 1.3)); Rgba A = Eight[k / 2 % 8].A; o.Ellipse(p, w + 2, w * flat + 2, Nk, turn); o.Ellipse(p, w, w * flat, (u, v) => { double q = u * u + v * v; return q < .02 ? Cream : q < .16 ? A : q > .9 ? A : Math.Abs(u + v) < .24 ? X("B0A8C0") : X("241E2E"); }, turn); }
        }
        int n = new[] { 60, 150, 220, 200, 120, 40 }[i]; for (int k = 0; k < n; k++) { double a = Rnd(k, 41) * 360, z = Rnd(k, 42), far = (50 + Math.Sqrt(Rnd(k, 43)) * 370) * go; Pt p = c + P(Math.Cos(a / 57.3) * far, Math.Sin(a / 57.3) * far * .56 + Fall(z)); Rgba q = (k % 5) switch { 0 => GoldC, 1 => Mag, 2 => Pale, 3 => Rose, _ => Teal }; if (k % 9 == 0) o.Star(p, 3 + (int)(z * 5), White, q); else { Pt u = Dir(Rnd(k, 44) * 360 + i * 40, 2 + z * 3), m = Norm(u) * .7; o.Poly([p - u - m, p + u - m, p + u + m, p - u + m], q); } }
        return o;
    }
}

using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Funky Explosion, his own. A dance floor in 1976, a mirror ball, a sword that wanders from hand to foot to tail. One finger up, one beat of nothing. Then all of it at once.</summary>
public sealed class Funk : Scene
{
    static Rgba X(string h) => Rgba.Hex(h);
    static readonly Rgba Nk = X("12060E"), White = X("FFFFFF"), Cream = X("FFF6D8"), GoldC = X("F2B134"), Pale = X("FFE08A"), Orange = X("F0702A"), Mag = CorePalette.Magenta, Rose = X("FF7DB0"), Plum = X("5A1240"), Teal = X("35B5A2");
    static readonly Rgba[] Wall = Stage.Pal("12060A", "26100E", "44200F", "6E3212", "A85018", "DC7E28", "F8B850", "FFE8A8"), Pinks = Stage.Pal("14040E", "320A24", "5E1040", "961A5C", "D02E7C", "FF6AAC", "FFC4DE"), Golds = Stage.Pal("1C0C08", "4A220C", "8C4E12", "CC8820", "F8C044", "FFE48C", "FFFFFF"), Greens = Stage.Pal("06100F", "0E2A2A", "144A48", "1F7A70", "35B5A2", "8CEAD4", "E8FFF6"), Glass = Stage.Pal("0E0A18", "2A2038", "5A4A70", "9A88A8", "DCC8D8", "FFF4E8", "FFFFFF"), Dark = Stage.Pal("08030A", "120812", "22101E", "3A1A2C", "6E2C44", "C85A50", "FFC070");

    /// <summary>A ball of small mirrors. Every one of them shows another part of the room.</summary>
    static void Ball(Action<int, int, Rgba> set, Pt c, double r, double turn, Rgba[] pal)
    {
        for (int y = (int)(c.Y - r); y <= c.Y + r; y++) for (int x = (int)(c.X - r); x <= c.X + r; x++)
        {
            double u = (x + .5 - c.X) / r, v = (y + .5 - c.Y) / r, q = u * u + v * v; if (q > 1) continue; double lat = Math.Asin(v), lon = Math.Asin(Math.Clamp(u / Math.Max(.05, Math.Cos(lat)), -1, 1)) + turn; double rows = Math.Max(6, r / 3.6), a = lat * rows / 1.6, b = lon * rows / 1.6 * Math.Cos(Math.Round(a) / rows * 1.6);
            int i = (int)Math.Floor(a + 50), j = (int)Math.Floor(b + 50); bool seam = r > 12 && (a + 50 - i < .2 || b + 50 - j < .2); double k = Rnd(i, j, 5), lit = .5 - u * .3 - v * .42 + (k - .5) * .6; if (seam) lit = .1; else if (k > .93) lit = 1; int n = Math.Clamp((int)(lit * pal.Length), 0, pal.Length - 1); Rgba e = pal[n]; if (!seam && k is > .3 and < .38) e = Mag; else if (!seam && k is > .4 and < .47) e = GoldC; set(x, y, q > .93 ? pal[1] : e);
        }
    }

    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 }; const double cx = 322, hy = 196;
        // the wall: thick stripes that run in, turn and rise, as every wall did that year
        s.Field(0, 0, 640, 214, Wall, (x, y) => .2 + (Fbm(x * .02, y * .02, 3) - .5) * .08);
        s.Field(0, 0, 640, 214, Wall, (x, y) => { double dx = Math.Abs(x - cx), r = Math.Sqrt(dx * dx + Math.Pow(y - 196, 2)); if (r is < 96 or > 246) return double.NaN; int k = (int)((r - 96) / 25); double f = (r - 96) % 25; return f < 2 ? .06 : new[] { .72, .5, .34, .6, .42, .28 }[k] - .1; });
        s.Field(0, 0, 640, 214, Pinks, (x, y) => { double dx = Math.Abs(x - cx), r = Math.Sqrt(dx * dx + Math.Pow(y - 196, 2)); return r is > 123 and < 146 or > 198 and < 221 ? .5 : double.NaN; });
        s.Field(0, 0, 640, 214, Golds, (x, y) => { double r = Math.Sqrt(Math.Pow(x - cx, 2) + Math.Pow(y - 196, 2)); return r < 96 ? .3 + .34 * (1 - r / 96) : double.NaN; });
        // bulbs along two of the stripes
        s.Z = .7; foreach (double r in new[] { 96.0, 172 }) for (int k = 0; k < (int)(r / 5); k++) { Pt p = P(cx, 196) + Dir(180 + k * 180.0 / ((int)(r / 5) - 1), r); s.Disc(p.X, p.Y, 3, 3, Golds, (u, v) => .95 - (u + v) * .15); }
        // towers of speakers with coloured cones
        s.Z = .5; foreach (int m in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double x = cx + m * 268 - 38, y = 10 + k * 64; s.Box(x, y, 76, 62, Wall, .24, .18); s.Rect(x + 4, y + 4, 68, 54, Dark, .2); s.Disc(x + 38, y + 31, 25, 25, k % 2 == 0 ? Pinks : Golds, (u, v) => { double q = Math.Sqrt(u * u + v * v); return q > .88 ? .85 : q > .8 ? .1 : q > .34 ? .28 + ((int)(q * 14) % 2) * .1 - (u + v) * .08 : .66 - (u + v) * .2; }); }
        // the floor: lit tiles in perspective
        s.Z = .3; s.Field(0, hy, 640, 272 - hy, Dark, (_, _) => .05);
        double Row(double y) => 52 / (y - hy + 12); double Col(double x, double y) => (x - cx) / (y - hy + 26) * 1.55;
        for (int y = (int)hy; y < 272; y++) for (int x = 0; x < 640; x++) { double a = Row(y) * 2.6, b = Col(x, y) + 40.5; int i = (int)Math.Floor(a), j = (int)Math.Floor(b); double f = a - i, g = b - j; double e = .05 + 1.2 / (y - hy + 10); if (f < e || f > 1 - e || g < .045 || g > .955) { s.Put(x, y, Dark, .1); continue; } int c = (int)(Rnd(i, j, 9) * 4); double mid = 1 - Math.Max(Math.Abs(f - .5), Math.Abs(g - .5)) * 1.3; s.Put(x, y, c switch { 0 => Pinks, 1 => Golds, 2 => Greens, _ => Wall }, .3 + mid * .45 - Math.Abs(x - cx) / 1500.0 + (Rnd(i, j, 4) > .75 ? .16 : 0)); }
        s.Rect(0, hy - 3, 640, 3, Golds, .7); s.Rect(0, hy - 1, 640, 1, Golds, .2);
        s.Shift((x, y, z) => -.2 * Math.Pow(Math.Abs(x - cx) / 320.0, 2.4) - (y < 40 ? (40 - y) * .003 : 0)); s.Light(cx, 120, 230, 170, .12, .4, 1); var o = s.Resolve();
        // the ball, and what it does to the room
        for (int k = 0; k < 150; k++) { double a = Rnd(k, 21) * 360, d = 60 + Rnd(k, 22) * 300; Pt p = P(cx, 44) + Dir(a, d); if (p.Y > 192 || p.Y < 2) continue; Rgba c = (k % 4) switch { 0 => Mag, 1 => Pale, 2 => Cream, _ => Orange }; double w = 2 + d / 80, h = 1.4 + d / 170; for (int y = (int)(p.Y - h); y <= p.Y + h; y++) for (int x = (int)(p.X - w); x <= p.X + w; x++) if (Math.Pow((x - p.X) / w, 2) + Math.Pow((y - p.Y) / h, 2) <= 1) Lamp.Lay(o, x, y, c, .6); }
        foreach (var (x, c) in new[] { (60.0, Mag), (190, GoldC), (454, Rose), (584, Orange) }) { o.Beam(P(x, -8), P(cx - 26, 60), P(cx + 26, 20), c, .3, .3); }
        o.Glow(cx, 44, 130, 90, Pale, .5); o.Rect((int)cx - 1, 0, 2, 12, X("8A7A66")); o.Ellipse(P(cx, 44), 37, 37, Nk); Ball((x, y, c) => o.Set(x, y, c), P(cx, 44), 35, .3, [.. Glass]); o.Star(P(cx - 14, 28), 9, White, Pale); o.Star(P(cx + 18, 52), 5, White, Rose);
        o.Glow(cx, 240, 180, 40, Pale, .5); return o;
    }

    public override PixelCanvas Front()
    {
        // everybody came, and everybody's hair came too
        var s = new Stage { Z = .3 }; foreach (var (x, y, r) in new[] { (18.0, 238.0, 31.0), (84, 254, 24), (136, 262, 20), (188, 268, 15), (460, 268, 15), (506, 260, 21), (560, 252, 25), (624, 236, 32) })
        {
            for (int k = 0; k < 22; k++) { Pt p = P(x, y) + Dir(k * 16.4, r * .86); s.Disc(p.X, p.Y, r * .24, r * .24, Dark, (_, _) => .16); } s.Disc(x, y, r * .95, r * .95, Dark, (_, _) => .16); s.Rect(x - r * .2, y + r * .5, r * .4, 60, Dark, .16); s.Poly(Dark, .16, x - r * 1.1, 290, x - r * .5, y + r * 1.15, x + r * .5, y + r * 1.15, x + r * 1.1, 290);
        }
        void Finger(double x, double y, double tilt) { Pt a = P(x, y), d = Dir(-90 + tilt), n = Norm(d); double[] V(params Pt[] p) => [.. p.SelectMany(q => new[] { q.X, q.Y })]; s.Line(Dark, .16, 5, V(a - d * 90, a)); s.Line(Dark, .16, 5.6, V(a, a + d * 7)); s.Line(Dark, .16, 2.1, V(a + d * 8 - n * 3, a + d * 24 - n * 3)); s.Line(Dark, .16, 1.8, V(a + n * 5, a + d * 6 + n * 9)); }
        Finger(52, 206, 12); Finger(112, 232, 8); Finger(530, 230, -8); Finger(590, 204, -14);
        s.Edge(0, -1, .62, 0, 1); s.Edge(1, 0, .4, 0, 1); s.Edge(-1, 0, .4, 0, 1); return s.Resolve();
    }

    public override PixelCanvas Frame(int i)
    {
        const double G = 224; var o = new PixelCanvas(240, 240); var d = new Doll { K = 1, Light = Unit(P(-.25, -.95)), Wind = new double[] { -3, -9, 0, 8, 0, -13 }[i], Lift = i is 1 or 3 ? 7 : i == 5 ? 12 : 0 };
        switch (i)
        {
            case 0: // he strolls in, sword on his shoulder, one finger on the brim
                d.Neck = P(116, 98); d.Lean = -5; d.HeadRot = 8; d.HeadOff = P(1, 2); d.Tail(102, 168, 70, 188, 46, 182, 40, 160, 24, 152); d.Leg(true, P(160, G), -1); d.Leg(false, P(94, G), 1); { Pt h = P(158, 128); d.Arm(true, h, -1, Hand.Fist, -60, true, 1, () => d.Katana(h + P(3, -8), -62, 104)); } d.Torso(); d.Skirt(26); d.Beads(1); d.Head(); d.Arm(false, d.Hd(16, 34), -.9, Hand.Point, -28); break;
            case 1: // the hat goes up, the hair comes out
                d.Hat = false; d.Neck = P(108, 102); d.Lean = -9; d.HeadRot = -8; d.Lips = Mouth.Shout; d.Brow = -3; d.Glint = .5; d.Tail(96, 170, 62, 190, 36, 186, 26, 164, 14, 162); d.Arm(true, P(184, 60), 1, Hand.Open, -70); d.Leg(true, P(182, G), -1); d.Leg(false, P(82, G), 1); d.Torso(); d.Skirt(26); d.Beads(-3); d.Head(); { Pt h = P(44, 120); d.Arm(false, h, 1, Hand.Fist, 130, true, 1, () => d.Katana(h + P(-3, 5), 118, 84)); } d.StrawHat(P(192, 30), 24, .78); break;
            case 2: // head down, legs up, and the sword is in his foot. Drawn standing, then turned over
                d.Hat = false; d.Light = Unit(P(.25, .95)); d.HeadRot = 4; d.Neck = P(122, 90); d.Tail(118, 158, 124, 192, 104, 214, 82, 222, 70, 208); d.Leg(true, P(162, 200), -1, -30, 1.02); d.Leg(false, P(52, 178), 1, 40, 1.05); d.Add(Mat.Pants, Doll.Hakama.Line, t => t.Disc(d.B(0, 70), 19, 13).Vol(Doll.Hakama, 9)); d.Torso(); d.Beads(0); d.Head(); d.Arm(true, P(178, 52), 1, Hand.Open, -88); d.Arm(false, P(66, 50), -1, Hand.Open, -96); d.Katana(P(172, 207), 6, 62, null, 5, 26); break;
            case 3: // and now it is in his tail, both hands are needed for the dance
                d.Hat = false; d.Neck = P(126, 102); d.Lean = 9; d.HeadRot = 6; d.Lips = Mouth.Shout; d.Brow = -2; d.Katana(P(34, 104), -84, 88); d.Tail(112, 170, 72, 190, 40, 172, 27, 140, 34, 112); d.Arm(true, P(196, 126), -1, Hand.Point, 34); d.Leg(true, P(178, G), -1); d.Leg(false, P(92, G), -1); d.Torso(); d.Skirt(26); d.Beads(4); d.Head(); d.Arm(false, P(82, 40), 1, Hand.Point, -100); break;
            case 4: // one finger. nothing else moves
                d.Hat = false; d.Neck = P(120, 110); d.HeadRot = 14; d.HeadOff = P(1, 4); d.Lips = Mouth.Flat; d.Tail(106, 172, 72, 188, 50, 184, 40, 164, 30, 168); d.Leg(true, P(146, G), -1); d.Leg(false, P(104, G), 1); d.Torso(); d.Skirt(26); d.Beads(); d.Head(); { Pt h = P(166, 160); d.Arm(true, h, -1, Hand.Fist, 70, true, 1, () => d.Katana(h + P(3, 6), 62, 70)); } d.Arm(false, P(62, 46), 1, Hand.Point, -90); break;
            default: // hip out, arm to the ceiling, and every hair stands on end
                d.Hat = false; d.Neck = P(112, 104); d.Lean = -11; d.HeadRot = -10; d.Lips = Mouth.Shout; d.Brow = -4; d.Glint = .5; d.Tail(98, 172, 62, 190, 38, 182, 28, 160, 14, 160); d.Leg(true, P(182, G), -1); d.Leg(false, P(82, G), 1); d.Torso(); d.Skirt(28); d.Beads(-5); Huge(d); d.Head(); { Pt h = P(48, 142); d.Arm(false, h, 1, Hand.Fist, 140, true, 1, () => d.Katana(h + P(-3, 4), 132, 70)); } d.Arm(true, P(190, 42), 1, Hand.Point, -58); Rays(o, d.Hd(48, 30)); break;
        }
        if (i == 4) { d.Grade((x, y, c, m) => c.Mul(.42, .3, .42).Plus(GoldC, .34 * Math.Max(0, 1 - Math.Sqrt(Math.Pow(x - 62, 2) + Math.Pow(y - 26, 2)) / 120))); d.Rim(0, -1, Pale, 2); d.Rim(-1, 0, GoldC, 1); d.Rim(1, 0, Mag, 2); }
        else { d.Grade((x, y, c, m) => c.To(i == 2 ? GoldC : Mag, Math.Clamp((i == 2 ? 90 - y : y - 150) / 90.0, 0, 1) * .16)); int up = i == 2 ? 1 : -1; d.Rim(0, up, i == 5 ? White : Pale, i == 5 ? 2 : 1); d.Rim(-1, 0, i % 2 == 0 ? GoldC : Rose, 2); d.Rim(1, 0, i % 2 == 0 ? Rose : GoldC, 2); }
        d.Ink(Nk); d.Behind(o); if (i != 2) return d.C;
        var t = new PixelCanvas(240, 240); for (int y = 0; y < 240; y++) for (int x = 0; x < 240; x++) t.Px[(239 - y) * 240 + 239 - x] = d.C.Px[y * 240 + x]; return Down(t);
    }
    /// <summary>Lets a turned figure stand on the floor line.</summary>
    static PixelCanvas Down(PixelCanvas c) { int low = 239; while (low > 0 && Enumerable.Range(0, 240).All(x => c.Px[low * 240 + x].A == 0)) low--; var o = new PixelCanvas(240, 240); o.Blit(c, 0, 236 - low); return o; }
    /// <summary>The hair of the finish, much bigger than physics allows; behind the real one.</summary>
    static void Huge(Doll d) { Pt c = d.Hd(46, 26); d.Add(Mat.Fur, Nk, t => { t.Disc(c, 54, 52); for (int k = 0; k < 24; k++) t.Disc(c + Dir(k * 15, 50 + Rnd(k, 3) * 6), 9 + Rnd(k, 4) * 4, 9 + Rnd(k, 4) * 4); t.Vol(Doll.Fur, 16, .5, .14, -.24); for (int k = 0; k < 260; k++) { Pt q = c + Dir(Rnd(k, 11) * 360, Math.Sqrt(Rnd(k, 12)) * 60); double a = Rnd(k, 13) * 360; t.Stroke(k % 3 == 0 ? Doll.Fur.Light : Doll.Fur.Dark, q, q + Dir(a, 3), q + Dir(a, 3) + Dir(a + 95, 2.4)); } }); }
    /// <summary>A star of light behind the hair. No ray leaves the picture.</summary>
    static void Rays(PixelCanvas o, Pt c) { for (int k = 0; k < 28; k++) { double a = k * 360 / 28.0 + 3; Pt d = Dir(a); double room = Math.Min(d.X > 0 ? (236 - c.X) / d.X : (4 - c.X) / Math.Min(-1e-6, d.X), d.Y > 0 ? (236 - c.Y) / d.Y : (4 - c.Y) / Math.Min(-1e-6, d.Y)), l = Math.Min(room, k % 2 == 0 ? 134 : 104); Rgba q = (k % 3) switch { 0 => GoldC, 1 => Mag, _ => Orange }; o.Poly([c + Dir(a - 7.4, 58), c + Dir(a, l + 3), c + Dir(a + 7.4, 58)], Nk); o.Poly([c + Dir(a - 6, 56), c + Dir(a, l), c + Dir(a + 6, 56)], q); o.Poly([c + Dir(a - 2.4, 56), c + Dir(a, l * .86), c + Dir(a + 2.4, 56)], q.To(White, .55)); } }

    public override PixelCanvas Burst(int i)
    {
        // an afro made of light: round lumps in every colour of the wall, tiles of the floor and mirrors flying out of it
        var o = new PixelCanvas(640, 272); Pt c = P(322, 140); Rgba[] col = [Cream, GoldC, Orange, Mag, Plum, Teal]; double R = new[] { 150.0, 300, 430, 520, 600, 660 }[i], hole = new[] { 0.0, 60, 230, 372, 500, 610 }[i];
        for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            Pt q = P(x + .5, y + .5) - c; double r = q.Length, a = Math.Atan2(q.Y, q.X) * 57.2958, puff = 0; foreach (var (n, s) in new[] { (18, 0.0), (18, 10.0) }) { double f = ((a + 360 + s + i * 4) % (360.0 / n)) / (360.0 / n) - .5; puff = Math.Max(puff, Math.Sqrt(Math.Max(0, .25 - f * f)) * 2); }
            double edge = R + (puff - 1) * 34, inner = hole + (puff - 1) * 28; if (r > edge || hole > 0 && r < inner) continue; double t = (edge - r) / 24; int k = (int)t; double g = t - k; if (i > 2 && PixelCanvas.Bayer(x, y) < (i - 2) * .16) continue;
            if (t < .12) { o.Px[y * 640 + x] = Nk; continue; } k = (k + 5 - i % 2) % 5; if (i == 0 && r < 78) o.Px[y * 640 + x] = r < 52 ? White : Cream; else o.Px[y * 640 + x] = g < .1 ? col[k].To(Nk, .4) : g > .86 ? col[k].To(White, .45) : col[k];
        }
        double go = new[] { .3, .62, .9, 1.06, 1.16, 1.22 }[i]; double Fall(double z) => Math.Pow(Math.Max(0, i - 1), 1.5) * (7 + z * 12);
        if (i < 5) for (int k = 0; k < 26; k++) { double a = k * 13.8 + Rnd(k, 3) * 9, z = Rnd(k, 4), far = (150 + 220 * Rnd(k, 5)) * go; Pt p = c + P(Math.Cos(a / 57.3) * far * 1.15, Math.Sin(a / 57.3) * far * .6 + Fall(z)); double w = 12 + z * 11 - i * 1.4; if (i > 0 && Math.Abs(p.X - 312) < 74 && p.Y < 150) continue; if (k % 4 == 0) { o.Ellipse(p, w + 2, w + 2, Nk); Ball((x, y, q) => o.Set(x, y, q), p, w, i * .4 + k, [.. Glass]); continue; } Pt u = Dir(Rnd(k, 6) * 180 + i * (k % 2 == 0 ? 26 : -26), w), m = Norm(u) * (.4 + .6 * Math.Abs(Math.Cos(i * .7 + k))); Pt[] f = [p - u - m, p + u - m, p + u + m, p - u + m]; for (int j = 0; j < 4; j++) o.Limb(f[j], f[(j + 1) % 4], 2, 2, Nk); Rgba b = col[1 + k % 5]; o.Poly(f, b); Pt[] h = [.. f.Select(v => Mix(p, v, .56))]; o.Poly(h, b.To(White, .55)); }
        int cnt = new[] { 60, 140, 200, 180, 110, 40 }[i]; for (int k = 0; k < cnt; k++) { double a = Rnd(k, 41) * 360, z = Rnd(k, 42), far = (50 + Math.Sqrt(Rnd(k, 43)) * 370) * go; Pt p = c + P(Math.Cos(a / 57.3) * far, Math.Sin(a / 57.3) * far * .56 + Fall(z)); if (k % 8 == 0) o.Star(p, 3 + (int)(z * 5), White, k % 3 == 0 ? Rose : Pale); else o.Rect((int)p.X, (int)p.Y, 2 + (int)(z * 3), 2 + (int)(z * 2), k % 3 == 0 ? Cream : k % 3 == 1 ? Pale : Rose); }
        return o;
    }
}

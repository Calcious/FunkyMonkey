using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Unplugged. A stool, one bulb, a cardigan far too big. Then every speaker screams at once.</summary>
public sealed class Crow : Scene
{
    static readonly Rgba Bulb = Rgba.Hex("FFE6A8"), Amber = Rgba.Hex("E8A050"), Rust = Rgba.Hex("B4502A"), Bone = Rgba.Hex("E8DCC0"), Acid = Rgba.Hex("C9D69A"), Black = Rgba.Hex("0B0A0C");
    static readonly Rgba[] Wall = Stage.Pal("060708", "0B0E0F", "12181A", "1C2624", "2C3630", "46483A", "6E6248", "A08A5C", "E0C080"), Wood = Stage.Pal("070605", "0E0B0A", "1A1310", "2A1C16", "42291C", "644026", "906036", "C08C50", "F0CC88"), Rug = Stage.Pal("0A0606", "1C0C0C", "34130F", "54201A", "7A3020", "A44A2C", "CC7844", "F0B878"), Rug2 = Stage.Pal("0A0806", "1A1610", "2E2A1C", "4A442C", "6E6640", "9A9058", "C9C084", "F0E4B4"), Gear = Stage.Pal("050607", "0A0C0E", "11161A", "1A2126", "2A3234", "444A44", "706A54", "B09868");
    static readonly Ramp Knit = Ramp.Of("221B12", "544C30", "82784C", "AEA06C", "DCCE98"), KnitFar = Ramp.Of("18130E", "383222", "544C30", "82784C", "AEA06C"), Seat = Ramp.Of("140C08", "3E2618", "6A4426", "9A6A3A", "D0A060");

    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 };
        // bare boards and one high window with rain on it
        s.Field(0, 0, 640, 206, Wall, (x, y) => .2 + (Fbm(x * .02, y * .05, 3) - .5) * .16 - ((int)(x + 6) % 34 == 0 ? .14 : (int)(x + 6) % 34 == 1 ? -.05 : 0) - (Fbm(x * .01, y * .008, 8) > .62 ? .05 : 0) + (Rnd((int)(x + 6) / 34, 5) - .5) * .06);
        for (int i = 0; i < 20; i++) { double bx = i * 34 - 6 + 5, by = 30 + Rnd(i, 2) * 140; s.Rect(bx, by, 2, 2, Wall, .04); s.Rect(bx + 24, by, 2, 2, Wall, .04); }
        var Night = Stage.Pal("0B1218", "16242E", "24404C", "3E6470", "7CA0A4"); s.Z = .95; s.Box(110, 26, 74, 72, Gear, .3); s.Field(114, 30, 66, 64, Night, (x, y) => .3 + (y - 30) * .004 + (Rnd((int)x / 2, (int)(y + x * 3) / 9) > .82 ? .4 : 0) + (Fbm(x * .06, y * .1, 5) - .5) * .4); s.Rect(145, 30, 3, 64, Gear, .28); s.Rect(114, 60, 66, 3, Gear, .28);
        // speakers standing round him in the dark, all facing his way
        void Cab(double x, double y, double w, double h, int seed)
        {
            s.Box(x, y, w, h, Gear, .3, .12); s.Field(x + 4, y + 4, w - 8, h - 8, Gear, (i, j) => .2 + ((int)i + (int)j) % 2 * .05);
            int n = h > w * 1.4 ? 2 : 1; for (int q = 0; q < n; q++) { double cy = y + h * (q + .5) / n, r = Math.Min(w, h / n) * .4; bool torn = Rnd(seed, q) > .55; s.Disc(x + w / 2, cy, r, r, Gear, (u, v) => { double d = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u); if (d > .88) return .44 - (u * Math.Sign(320 - x) * -.12 + v * .12); if (torn && Math.Abs(((a + 3.2) * 1.4 + d) % 2 - 1) < .07 + d * .05) return .02; return d > .32 ? .18 + (u * .1 + v * .14) + ((int)(d * 14) % 3 == 0 ? .04 : 0) : .36 - (u + v) * .14; }); }
            s.Rect(x + w - 10, y + 7, 2, 2, Stage.Pal("3A0E0A", "FF5A3A"), .9);
        }
        s.Z = .8; Cab(4, 96, 70, 112, 1); Cab(76, 128, 58, 82, 2); Cab(8, 34, 58, 62, 3); Cab(136, 158, 46, 52, 4); Cab(560, 84, 76, 124, 5); Cab(500, 122, 60, 88, 6); Cab(566, 22, 62, 62, 7); Cab(452, 156, 48, 54, 8); Cab(504, 72, 50, 50, 9);
        // floor, rug
        s.Z = .5; s.Field(0, 206, 640, 66, Wood, (x, y) => { double d = y - 206 + 8, wx = (x - 326) / d * 5; return .3 + (Rnd((int)Math.Floor(wx), 9) - .5) * .1 + (Fbm(wx * 3, y * .3, 4) - .5) * .14 - (Math.Abs(wx - Math.Round(wx)) < .04 * 30 / d ? .16 : 0) + (y < 208 ? -.2 : 0); });
        s.Z = .4; s.Disc(326, 246, 196, 25, Rug, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .94 ? .8 - (int)((Math.Atan2(v, u) + 4) * 40) % 2 * .3 : d > .86 ? .28 : .5; });
        s.Disc(326, 246, 158, 19, Rug2, (u, v) => { double a = Math.Atan2(v, u), d = Math.Sqrt(u * u + v * v); return .5 + (Math.Abs(((a + 4) * 3.8 % 1) - .5) * 2 < (d - .68) * 4 ? -.24 : 0); }); s.Disc(326, 246, 116, 14, Rug, (u, v) => { double a = Math.Atan2(v, u), d = Math.Sqrt(u * u + v * v); return .46 + (Math.Sin(a * 10) * .12 + d > .7 ? .14 : 0); });
        // things on the floor: a mug, sheets of paper, a cassette with its tape out
        s.Z = .3; s.Poly(Rug2, .78, 196, 246, 228, 240, 238, 250, 204, 256); s.Poly(Rug2, .66, 176, 238, 204, 234, 212, 242, 184, 246); for (int i = 0; i < 4; i++) s.Line(Rug2, .4, .4, 203 + i * 1.6, 247 + i * 2, 226 + i * 1.6, 243 + i * 2);
        s.Rect(452, 236, 13, 14, Rug2, .62); s.Rect(452, 236, 3, 14, Rug2, .84); s.Rect(462, 236, 3, 14, Rug2, .36); s.Disc(458.5, 236, 6.5, 2, Wood, (_, v) => v < 0 ? .1 : .3); s.Bend(Rug2, .6, 1, 465, 239, 470, 242, 465, 246);
        // the lamp: almost all of the room stays dark
        s.Light(326, 150, 230, 210, .3, .4, 1, 1.3); s.Light(326, 246, 230, 34, .42, .1, .55, 1.0); s.Edge(326 > 0 ? 1 : 0, 0, .1, .75, .85); s.Shift((x, y, z) => -.34 * Math.Pow(Math.Abs(x - 326) / 326.0, 1.1) - (y > 200 ? .1 * Math.Abs(x - 326) / 326.0 : 0));
        var o = s.Resolve();
        o.Beam(P(326, -6), P(196, 252), P(456, 252), Bulb, .34, .55); o.Beam(P(326, 0), P(244, 252), P(408, 252), Bulb, .26, .5); o.Glow(326, 246, 150, 22, Bulb, .4); o.Glow(326, 14, 120, 70, Amber, .55);
        for (int i = 0; i < 60; i++) { double y = 30 + Rnd(i, 41) * 190, x = 326 + (Rnd(i, 42) - .5) * (30 + y * .8); o.Set((int)x, (int)y, Rnd(i, 43) > .5 ? Rgba.Hex("C0A870") : Rgba.Hex("80704C")); }
        // the bulb itself, on a wire with a knot in it
        o.Line(P(320, 0), P(326, 8), Black); o.Rect(323, 0, 7, 10, Rgba.Hex("2A2218")); o.Rect(324, 0, 2, 10, Rgba.Hex("6E6248")); o.Ellipse(P(326.5, 17), 7, 8, Amber); o.Ellipse(P(326.5, 17), 5.6, 6.6, Bulb); o.Ellipse(P(326.5, 18), 3, 3.6, Rgba.Hex("FFFCEC"));
        return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(); var K = Stage.Pal("040506", "080A0C", "0F1316", "1A1E20", "3A3426", "7A6438", "D8B068");
        // a cable that is plugged into nothing, wandering across the boards
        s.Bend(K, .22, 3.4, -10, 258, 60, 264, 120, 252, 190, 262, 262, 266, 330, 262, 402, 267, 470, 256, 540, 263, 650, 254); s.Bend(K, .22, 3, 476, 256, 500, 240, 540, 240, 552, 254, 520, 264, 486, 262, 470, 250); s.Bend(K, .22, 3, 498, 248, 522, 236, 556, 244, 560, 260); s.Edge(0, -1, .55, 0, 1);
        s.Box(396, 260, 22, 9, K, .3, .3); s.Rect(418, 262, 9, 4, K, .8); s.Rect(427, 263, 6, 2, K, .95);
        // microphone stand on the left, a dead speaker on the right, so close they are only shapes
        s.Z = .1; s.Line(K, .16, 3.4, 58, 280, 58, 92); s.Line(K, .16, 3, 22, 122, 118, 74); s.Disc(58, 104, 7, 7, K, (u, v) => .3); s.Line(K, .16, 6, 116, 75, 134, 66); s.Disc(141, 62, 11, 11, K, (u, v) => .16 + (((int)(u * 9) + (int)(v * 9)) % 2 == 0 ? .1 : 0) + (u + v > .5 ? .2 : 0)); s.Line(K, .16, 3.6, 58, 262, 22, 276); s.Line(K, .16, 3.6, 58, 262, 98, 276);
        s.Poly(K, .1, 556, 272, 572, 96, 640, 82, 640, 272); s.Field(566, 100, 74, 172, K, (x, y) => s.Has((int)x, (int)y) && x > 578 - (y - 100) * .06 ? .14 + ((int)x + (int)y) % 2 * .04 : double.NaN); s.Disc(626, 180, 42, 56, K, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? .4 : d > .3 ? .08 + (d > .6 ? .07 : 0) - u * .08 : .22; });
        s.Edge(1, 0, .5, 0, .2); s.Edge(-1, 0, .5, 0, .2); s.Edge(0, -1, .3, 0, .2);
        return s.Resolve();
    }

    static void Stool(Doll d)
    {
        foreach (var l in new[] { new[] { 98.0, 188, 84, 238 }, new[] { 124.0, 188, 140, 238 }, new[] { 110.0, 188, 112, 240 } }) d.Add(Mat.Prop, Doll.Ink0, t => t.Ribbon([P(l[0], l[1]), P(l[2], l[3])], 3.6, 3).Vol(Seat, 3)); d.Add(Mat.Prop, Doll.Ink0, t => t.Ribbon([P(88, 222), P(136, 222)], 2.2, 2.2).Vol(Seat, 2)); d.Add(Mat.Prop, Doll.Ink0, t => t.Shape(Pts(84, 180, 140, 180, 138, 190, 86, 190)).Vol(Seat, 4));
    }

    public override PixelCanvas Frame(int i)
    {
        bool hit = i == 5; var d = new Doll { Light = P(hit ? -.7 : .1, hit ? -.5 : -1), K = .98, Cardigan = true, Coat = Knit, CoatFar = KnitFar, Wind = 0 };
        double[] nx = [ 110, 112, 109, 108, 106, 118 ], ny = [ 112, 116, 111, 107, 104, 110 ], lean = [ 9, 16, 3, 2, -5, 14 ], head = [ 26, 36, 9, -2, -13, -6 ];
        d.Neck = P(nx[i], ny[i]); d.Lean = lean[i]; d.HeadRot = head[i]; d.HeadOff = P(i < 3 ? 5 : 0, i < 3 ? 2 : 0);
        double sword = new[] { -10.0, -12, -9, -12, -14, -20 }[i]; Pt g = P(92, 164 - (i > 2 ? 1 : 0)); double f = 74 - (i == 1 ? 10 : 0);
        if (hit) { d.Wind = -16; d.Lift = 12; d.Hat = false; d.Lips = Mouth.Shout; d.Brow = 3; d.Glint = .75; } if (i < 3) d.Lips = i == 1 ? Mouth.Flat : Mouth.Smirk; if (i == 3) { d.Lips = Mouth.Flat; d.Brow = -3; d.Glint = .4; } if (i == 4) { d.Lips = Mouth.Small; d.Brow = -4; d.Glint = .62; }
        d.Tail(94, 184, 64, 196, 52, 218, 32, 226, hit ? 14 : 20, hit ? 196 : 212); Stool(d);
        d.Leg(true, P(182, 226), -1, 0); d.Torso(74); d.Leg(false, P(140, 222), -1, 10);
        d.Arm(true, g + Dir(sword, f) + P(4, 12), 1, Hand.Fist, sword - 80, false);
        if (hit) d.Beads(-6); else d.Beads(i < 3 ? 3 : 0); d.Head();
        d.Katana(g, sword, 128, Amber, 5, 30); d.Palm(g + Dir(sword + 4, f - 2) + Dir(sword + 90, 9), sword - 78, Hand.Fist, true, false);
        switch (i)
        {
            case 0: d.Arm(false, P(112, 158), 1, Hand.Pinch, 34); break; case 1: d.Arm(false, P(116, 172), 1, Hand.Pinch, 58); break; case 2: d.Arm(false, P(124, 156), 1, Hand.Open, -8); break;
            case 3: d.Arm(false, P(112, 160), 1, Hand.Drape, 18); break; case 4: d.Arm(false, P(62, 92), -.9, Hand.Pinch, -62); break; default: d.Arm(false, P(72, 196), .8, Hand.Open, 112); break;
        }
        if (hit) d.StrawHat(P(40, 26), -38, .72);
        d.Grade((x, y, c, m) =>
        {
            if (hit) return c.Mul(1.08, .94, .78).Plus(Rust, .2); double l = 1.12 - Math.Clamp((y - 60) / 190.0, 0, 1) * .62 - Math.Pow(Math.Abs(x - 122) / 150.0, 2) * .3; if (i == 4) l *= .6; return c.Mul(l * 1.04, l * .95, l * .78);
        });
        if (hit) { d.Rim(-1, 0, Acid, 3); d.Rim(1, 0, Rgba.Hex("FF9A4A"), 3); d.Rim(0, -1, Bone, 1); } else { d.Rim(0, -1, i == 4 ? Amber : Bulb, 2); d.Rim(1, -1, Amber, 1); d.Rim(-1, 0, Rgba.Hex("4A5A54"), 1); } d.Ink(Doll.Ink0);
        if (i == 0 || i == 1) for (int k = 0; k < 3; k++) { Pt p = P(134 + k * 13, 140 - k * 14 - i * 5); d.C.Rect((int)p.X, (int)p.Y, 2, 1, Amber); d.C.Set((int)p.X + 1, (int)p.Y - 1, Bulb); } // the note is hardly there
        return d.C;
    }

    public override PixelCanvas Burst(int i)
    {
        // photocopied noise: rings of scream, scratched ink, and it tears away like a poster in the rain
        var o = new PixelCanvas(640, 272); Pt c = P(336, 126); double[] gone = [ -.4, -.12, .16, .4, .68, 1.06 ]; Rgba[] ink = [ Bone, Amber, Rust, Rgba.Hex("6E2A20"), Rgba.Hex("2C1A1C"), Black ];
        for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            double dx = x - c.X, dy = (y - c.Y) * 1.25, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) * 57.2958, tear = r / 400 + (Fbm(x * .017, y * .017, 71) - .5) * .8 + (Fbm(x * .11, y * .11, 72) - .5) * .12 - gone[i]; if (tear < 0) continue;
            double jag = Math.Abs((a * .16 + 100) % 1 - .5) * 26 + Math.Abs((a * .43 + r * .01 + 100) % 1 - .5) * 12 + (Around(a, 4, i, 73) - .5) * 60, q = (r + jag - i * 26) / 27; int k = (int)Math.Floor(q); double f = q - k; int tone = (((k % 6) + 6) % 6) switch { 0 => 5, 1 => 2, 2 => 0, 3 => 5, 4 => 1, _ => 3 };
            if (r < 74 + jag * .8 - i * 14) tone = r < 44 + jag * .5 ? 0 : 1; Rgba col = ink[tone];
            // copier grain, dry-brush edges, dirt
            double grit = Fbm(x * .3, y * .05 + i * 3, 74); if (tone != 5 && grit > .63) col = ink[Math.Min(5, tone + 1)]; if (tone == 5 && grit < .33) col = ink[4]; if (f < .16 && Rnd(x, y, i) > .5) col = Black; if (r > 250 && PixelCanvas.Bayer(x, y) < (r - 250) / 420) col = ink[4];
            if (tear < .05) col = tear < .028 ? Rgba.Hex("F6EAD0") : Rgba.Hex("9A8676"); o.Px[y * 640 + x] = col;
        }
        // scratches made with a nail
        for (int n = 0; n < 34 - i * 6; n++)
        {
            double a = Rnd(n, 81, i) * 360, r0 = 60 + i * 40 + Rnd(n, 82, i) * 90; Pt p = c + Dir(a, r0); Rgba k = n % 4 == 0 ? Bone : n % 4 == 1 ? Acid : Black; double w = 1 + Rnd(n, 83, i) * 2.6;
            for (int m = 0; m < 9; m++) { Pt q = p + Dir(a + (m % 2 == 0 ? 34 : -30) + Rnd(n, m, i) * 20, 18 + Rnd(n, m, 9) * 18); double t0 = 1 - m / 9.0; o.Limb(p, q, w * t0 + .4, w * t0 + .2, k); p = q; }
        }
        // black feathers and splinters
        for (int n = 0; n < 26 - i * 3; n++) { double a = Rnd(n, 91) * 360, r = 70 + Rnd(n, 92) * 150 + i * 44; Pt p = c + P(Math.Cos(a / 57.3) * r * 1.5, Math.Sin(a / 57.3) * r * .8 + i * i * 3), u = Dir(a + 40 + i * 22, 9 + Rnd(n, 93) * 9), m = Norm(u) * .24; o.Poly(PixelCanvas.Smooth([p - u, p + m, p + u, p - m]), Black); o.Line(p - u, p + u, Rgba.Hex("56707A")); }
        return o;
    }
}

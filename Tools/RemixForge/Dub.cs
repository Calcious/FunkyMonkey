using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Guest List. A booth, ten thousand lights, silence. One finger, one button.</summary>
public sealed class Dub : Scene
{
    static readonly Rgba Teal = Rgba.Hex("7CF6EC"), Sea = Rgba.Hex("12909A"), Violet = Rgba.Hex("A45CFF"), Green = Rgba.Hex("1FC98B"), Pale = Rgba.Hex("E8FFFA"), Night = Rgba.Hex("0C0820"), Mag = CorePalette.Magenta;
    static readonly Rgba[] Air = Stage.Pal("060414", "0B0822", "150E38", "221450", "36206E", "4A2C94", "6E48C6", "A98AF0"), Gear = Stage.Pal("05040F", "0A0818", "141026", "201A3A", "322A56", "4C4280", "7A6CC0", "C8B8FF"), Plume = Stage.Pal("06121C", "0A2A34", "0E4A56", "0E6270", "12909A", "2CC8B4", "7CF6EC", "E8FFFA"), Eye = Stage.Pal("120A2C", "2E1A62", "6E48C6", "A45CFF", "D8B4FF");

    public override PixelCanvas Back()
    {
        var s = new Stage { Z = 1 }; const double cx = 322, cy = 168;
        s.Field(0, 0, 640, 272, Air, (x, y) => .06 + .4 * Math.Pow(Math.Max(0, 1 - Math.Sqrt(Math.Pow((x - cx) / 400, 2) + Math.Pow((y - 150) / 210, 2))), 1.2) + (Fbm(x * .012, y * .04, 2) - .5) * .16);
        // a bowl of people: only their lights can be seen
        s.Z = .9; for (int r = 0; r < 5; r++) { int rr = r; s.Field(0, 0, 640, 272, Air, (x, y) => { double top = 96 + rr * 26 - Math.Pow((x - cx) / 320, 2) * (46 - rr * 6); return y > top ? (y < top + 2 ? .36 : .17 - rr * .02 + Math.Max(0, 1 - Math.Abs(x - cx) / 360) * .1) : double.NaN; }); }
        // the great fan behind the booth, feathers made of lamps
        s.Z = .6; for (int pass = 0; pass < 2; pass++) for (int i = pass; i < 15; i += 2)
        {
            double a = -180 + i * 180.0 / 14, len = 152 - Math.Abs(i - 7) * 1.5 + (pass == 0 ? 0 : -26); Pt c = P(cx, cy), d = Dir(a), n = Norm(d), e = c + d * len;
            s.Shape(Plume, (x, y) => { Pt q = P(x, y) - c; double t = (q.X * d.X + q.Y * d.Y) / len, o = q.X * n.X + q.Y * n.Y; int bar = (int)(t * len + Math.Abs(o) * .9 + 300) % 6; return .16 + t * .26 + (bar < 2 ? .16 : 0) + (Math.Abs(o) < 1 ? .3 : 0) - Math.Abs(o) * .006; }, Ribbon([c + d * 24, c + d * (len * .55), e], 5, 10, 17, 12, 1));
            Pt eye = c + d * (len - 24); void Oval(double rx, double ry, Rgba[] p, double t) => s.Shape(p, (_, _) => t, Enumerable.Range(0, 20).Select(k => eye + d * (Math.Cos(k * .314) * rx) + n * (Math.Sin(k * .314) * ry)).ToList()); Oval(15, 11, Plume, .72); Oval(11.5, 8.4, Eye, .35); Oval(8, 6, Eye, .72); eye = eye + d * 2; Oval(4, 3, Plume, .95);
        }
        // truss with moving heads
        s.Z = .4; s.Rect(0, 14, 640, 2, Gear, .5); s.Rect(0, 26, 640, 2, Gear, .4); for (int x = 0; x < 640; x += 16) { s.Line(Gear, .42, .5, x, 15, x + 8, 26); s.Line(Gear, .32, .5, x + 8, 26, x + 16, 15); }
        for (int i = 0; i < 9; i++) { double x = 40 + i * 70; if (i == 4) continue; s.Box(x - 7, 27, 14, 7, Gear, .34); s.Poly(Gear, .28, x - 6, 34, x + 6, 34, x + 8, 45, x - 8, 45); s.Rect(x - 7, 44, 14, 3, Plume, .98); }
        // stage deck
        s.Z = .3; s.Field(0, 232, 640, 40, Gear, (x, y) => (y < 234 ? .7 : .22 + Math.Max(0, 1 - Math.Abs(x - cx) / 260) * .3 - (y - 232) * .003) + (Math.Abs((x - cx) / (y - 170) * 3 % 1) < .05 ? -.1 : 0));
        foreach (int m in new[] { -1, 1 }) for (int k = 0; k < 6; k++) { double x = cx + m * (246 + k * 4) - 30, y = 64 + k * 27; s.Box(x, y, 60, 25, Gear, .28 - k * .01, .14); s.Field(x + 4, y + 4, 52, 17, Gear, (i, j) => .12 + ((int)i + (int)j) % 2 * .07); foreach (double u in new[] { 17.0, 43 }) s.Disc(x + u, y + 12.5, 8, 8, Gear, (p, q) => { double r = p * p + q * q; return r > .74 ? .42 : r > .16 ? .14 + (p + q) * -.05 : .34; }); }
        s.Light(cx, 160, 250, 190, .14, .2, .7); s.Shift((x, y, z) => -.2 * Math.Pow(Math.Abs(x - cx) / 320.0, 2));
        var o = s.Resolve();
        // ten thousand lights
        for (int i = 0; i < 5200; i++) { double x = Rnd(i, 1) * 640, t = Math.Pow(Rnd(i, 2), .8), top = 100 - Math.Pow((x - cx) / 320, 2) * 46, y = top + t * (228 - top); if (Rnd(i, 3) < .35 + Math.Abs(x - cx) / 900) continue; Rgba was = o.Get((int)x, (int)y); if (was.G > was.B * .8 || was.R > 120) continue; Rgba c = Rnd(i, 4) > .86 ? Mag : Rnd(i, 4) > .5 ? Teal : Rnd(i, 4) > .2 ? Violet : Pale; o.Set((int)x, (int)y, c.To(Night, .5 - t * .3)); if (i % 37 == 0) o.Star(P(x, y), 2, Pale, c); }
        // beams: they all wait for the same thing
        for (int i = 0; i < 9; i++) { double x = 40 + i * 70, tx = cx + (i - 4) * 26; if (i == 4) continue; Pt a = P(x, 46), b = P(tx, 262), n = Unit(Norm(b - a)); o.Beam(a, b + n * 17, b - n * 17, i % 2 == 0 ? Teal : Violet, .34, .7); o.Glow(x, 47, 22, 14, i % 2 == 0 ? Teal : Violet, .8); }
        foreach (var (x0, y0, x1, y1, c) in new[] { (74.0, 60.0, 640.0, 190.0, Green), (566, 60, 0, 190, Green), (74, 60, 640, 120, Mag), (566, 60, 0, 120, Mag), (74, 60, 520, 0, Green), (566, 60, 120, 0, Green) }) { Pt a = P(x0, y0), b = P(x1, y1); int n = (int)(b - a).Length; for (int k = 0; k < n; k++) { Pt q = Mix(a, b, (double)k / n); if (Math.Abs(q.X - cx) < 74 && q.Y > 66) continue; o.Set((int)q.X, (int)q.Y, c.To(Night, .15)); if (PixelCanvas.Bayer((int)q.X, (int)q.Y) > .6) o.Set((int)q.X, (int)q.Y + 1, c.To(Night, .55)); } }
        o.Glow(cx, 150, 170, 110, Sea, .4); o.Glow(cx, 236, 260, 18, Violet, .5);
        return o;
    }

    public override PixelCanvas Front()
    {
        var s = new Stage(); var K = Stage.Pal("04030C", "080614", "0F0B22", "1C1440", "3A2A7A", "6E48C6", "7CF6EC", "E8FFFA"); double[] V(params Pt[] p) => p.SelectMany(q => new[] { q.X, q.Y }).ToArray();
        s.Z = .5; for (int i = 0; i < 44; i++) { double x = i * 15 + Rnd(i, 1) * 9 - 6, y = 262 + Rnd(i, 2) * 7 - 16 * Math.Pow(Math.Abs(x - 320) / 320, 2); s.Disc(x, y + 11, 9, 12, K, (_, _) => .15); }
        void Up(double x, double y, double tilt, int kind) // 0 open hand, 1 a phone held up, 2 one finger: they know the song
        {
            Pt a = P(x, y), d = Dir(-90 + tilt), n = Norm(d); s.Line(K, .15, 5.6, V(a - d * 60, a - d * 24)); s.Line(K, .15, 3.8, V(a - d * 30, a)); s.Line(K, .15, 5.4, V(a, a + d * 6));
            if (kind == 0) foreach (var (k, l) in new[] { (-6.0, 17.0), (-2, 20), (2, 20), (6, 17) }) s.Line(K, .15, 1.7, V(a + d * 6 + n * k * .8, a + d * l + n * k * 1.7)); if (kind == 0) s.Line(K, .15, 1.8, V(a + n * 5, a + d * 7 + n * 13)); if (kind == 2) s.Line(K, .15, 2, V(a + d * 8 - n * 3, a + d * 22 - n * 3));
            if (kind == 1) { Pt c = a + d * 12; s.Shape(K, (_, _) => .3, [c - n * 7 - d * 12, c + n * 7 - d * 12, c + n * 7 + d * 12, c - n * 7 + d * 12]); s.Shape(K, (px, py) => .86 + ((px / 3 + py / 4) % 3 == 0 ? -.16 : 0), [c - n * 5.4 - d * 10, c + n * 5.4 - d * 10, c + n * 5.4 + d * 10, c - n * 5.4 + d * 10]); }
        }
        foreach (var (x, y, t, k) in new[] { (22.0, 190.0, 10.0, 0), (62, 214, -6, 1), (104, 200, 8, 2), (146, 226, -8, 0), (184, 240, 6, 1), (454, 238, -6, 0), (494, 222, 8, 1), (536, 206, -10, 0), (578, 218, 6, 2), (616, 188, -8, 0) }) Up(x, y, t, k);
        s.Edge(0, -1, .42, 0, 1); s.Edge(1, 0, .3, 0, 1); s.Edge(-1, 0, .3, 0, 1); return s.Resolve();
    }

    static readonly Ramp Case = Ramp.Of("05040F", "100C24", "1E1838", "3A3064", "7A6CC0"), Metal = Ramp.Of("0C1024", "3A4468", "7C88B8", "C8D4F4", "FFFFFF"), Cup = Ramp.Of("0A0C1C", "1C2040", "343C6C", "6A78B4", "B8C8F8");
    static void Booth(Doll d, int i, double y)
    {
        bool down = i == 5, dark = i == 4; Pt[] Y(params double[] v) => Pts(v).Select(p => p + P(0, y)).ToArray();
        d.Add(Mat.Prop, Doll.Ink0, t => { t.Shape(Y(18, 182, 222, 182, 236, 200, 4, 200)).Vol(Case, 5).Stroke(Case.Hi, Y(18, 182, 222, 182)); });
        foreach (double x in new[] { 54.0, 188 })
        {
            Pt c = P(x, 190 + y); d.Add(Mat.Metal, Doll.Ink0, t => t.Disc(c + P(0, 2), 37, 8.6).Vol(Metal, 4)); d.Add(Mat.Prop, Rgba.Clear, t => { t.Disc(c, 34, 6.8); t.Tint((px, py, _) => { double u = (px - c.X) / 34, v = (py - c.Y) / 6.8, r = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u) + i * .9; return r < .3 ? (r < .08 ? Pale : Mag) : Math.Abs(Math.Sin(a)) < .16 ? Case.Light : (int)(r * 14) % 2 == 0 ? Case.Dark : Doll.Ink0; }); });
            d.Add(Mat.Metal, Doll.Ink0, t => t.Ribbon(x < 100 ? Y(88, 183, 84, 189, 70, 191) : Y(222, 183, 218, 189, 204, 191), 1.5, 1.2).Vol(Metal, 2));
        }
        // the front: a wall of level lights, all at zero until they are not
        d.Add(Mat.Prop, Doll.Ink0, t => { t.Shape(Y(4, 200, 236, 200, 232, 246, 8, 246)).Vol(Case, 6, 9).Stroke(Case.Light, Y(5, 201, 235, 201)); });
        d.Add(Mat.Glow, Doll.Ink0, t =>
        {
            t.Shape(Y(12, 206, 228, 206, 226, 244, 14, 244)).Flat(Rgba.Hex("0A0818")); for (int b = 0; b < 30; b++) { double h = down ? 9 : dark ? 1 : 1 + (int)(Rnd(b, i, 5) * 4 + 3 * Math.Abs(Math.Sin(b * .5 + i))); for (int k = 0; k < 9; k++) if (k < h) t.Paint(Y(15 + b * 7, 240 - k * 4, 20 + b * 7, 240 - k * 4, 20 + b * 7, 243 - k * 4, 15 + b * 7, 243 - k * 4), dark ? Rgba.Hex("2E1A62") : k > 6 ? Mag : k > 3 ? Violet : down ? Teal : Sea); }
        });
        foreach (var x in new[] { 98.0, 146 }) for (int k = 0; k < 3; k++) d.Add(Mat.Metal, Doll.Ink0, t => t.Disc(P(x + k * 2.2 * (x < 120 ? -1 : 1), 185 + k * 5 + y), 2.6, 2).Vol(Metal, 2));
        // THE button
        d.Add(Mat.Metal, Doll.Ink0, t => t.Disc(P(122, 192 + y), 19, 6).Vol(Metal, 4)); d.Add(Mat.Glow, Doll.Ink0, t => { t.Disc(P(122, 189 + y), 14, 4.6); if (!down) t.Shape(Y(108, 182, 136, 182, 136, 189, 108, 189)).Disc(P(122, 182 + y), 14, 4.8); t.Flat(Mag); t.Spot(P(120, (down ? 188 : 181) + y), 9, 2.6, down ? Pale : Rgba.Hex("FF9AC8")); });
    }
    /// <summary>Headphones worn over the ear, band under the hat.</summary>
    static void Phones(Doll d)
    {
        Pt c = d.Hd(31, 49); d.Add(Mat.Metal, Doll.Ink0, t => t.Ribbon([d.Hd(34, 30), d.Hd(31, 40), c], 2.6, 2.6).Vol(Cup, 3)); d.Add(Mat.Prop, Doll.Ink0, t => t.Disc(c, 9.5 * d.K, 11.5 * d.K, d.HeadRot).Vol(Cup, 6)); d.Add(Mat.Glow, Rgba.Clear, t => t.Disc(c, 6.4 * d.K, 8 * d.K, d.HeadRot).Flat(Teal).Spot(c, 4.8 * d.K, 6.2 * d.K, Cup.Dark, d.HeadRot).Spot(c, 1.8, 2.4, Teal));
    }

    public override PixelCanvas Frame(int i)
    {
        bool hit = i == 5, dark = i == 4; var d = new Doll { Light = Unit(P(-.5, -.8)), K = 1.1, Neck = P(106, 112), Wind = -1, Earring = false };
        double y = hit ? 3 : 0; double[] lean = [ 4, 9, -2, -5, 5, -10 ], head = [ 6, 20, -4, -12, 10, -14 ]; d.Lean = lean[i]; d.HeadRot = head[i]; if (i == 1) d.HeadOff = P(4, 3);
        if (i == 2) d.Glint = .55; if (i == 3) { d.Brow = -3; d.Glint = .3; } if (dark) { d.Lips = Mouth.Flat; d.Brow = 2; } if (hit) { d.Wind = -11; d.Lift = 20; d.HatUp = 9; d.HatRot = -10; d.Glint = .5; d.Brow = -4; }
        d.Tail(80, 196, 44, 176, 26, 140, 40, 104, i % 2 == 0 ? 22 : 30, 82);
        if (hit) d.Arm(true, P(196, 62), .7, Hand.Horns, -72); else if (i == 3) d.Arm(true, P(176, 166), -1, Hand.Drape, 40);
        d.Torso(); d.Beads(hit ? -7 : i == 1 ? 3 : 0); if (!hit && i != 3) d.Arm(true, P(i == 1 ? 158 : 180, i == 1 ? 172 : 174), -1, Hand.Drape, 34);
        d.Head(); Phones(d); if (d.Hat && !hit) d.StrawHat(d.Hd(48, 26), d.HeadRot + d.HatRot, d.K, d.HatUp); Booth(d, i, y);
        switch (i)
        {
            case 0: d.Arm(false, P(48, 170), -1, Hand.Drape, 60, false); break;
            case 1: d.Arm(false, d.Hd(18, 60), -.9, Hand.Open, -48); break;
            case 2: d.Arm(false, d.Hd(25, 68), -.9, Hand.Pinch, -50, false); break;
            case 3: d.Arm(false, P(34, 64), -.8, Hand.Point, -84); break;
            case 4: d.Arm(false, P(116, 146), 1, Hand.Point, 80, false); break;
            default: d.Arm(false, P(114, 166), 1, Hand.Point, 78, false); break;
        }
        d.Grade((x, py, c, m) =>
        {
            if (hit) return c.Mul(.9, 1.02, 1.12).Plus(Violet, .16); double r = Math.Sqrt(Math.Pow(x - 122, 2) + Math.Pow(py - 182, 2)); if (dark) return c.Mul(.3, .3, .44).Plus(Mag, .3 * Math.Max(0, 1 - r / 105)); return c.Mul(.84, .86, 1.04).To(Rgba.Hex("221450"), .12);
        });
        if (dark) { d.Rim(0, 1, Mag, 2); d.Rim(1, 0, Mag, 1); d.Rim(-1, 0, Rgba.Hex("4A2C94"), 2); d.Rim(0, -1, Rgba.Hex("4A2C94"), 1); } else { d.Rim(-1, 0, hit ? Pale : Teal, hit ? 3 : 2); d.Rim(1, 0, Violet, hit ? 3 : 2); d.Rim(0, -1, hit ? Pale : Teal, 1); } d.Ink(Doll.Ink0);
        if (i == 2) d.C.Star(d.Hd(74, 42), 6, Pale, Teal);
        if (hit) { var o = new PixelCanvas(240, 240); foreach (var (w, c) in new[] { (30.0, Rgba.Hex("4A2C94")), (20, Mag), (10, Rgba.Hex("FF9AC8")) }) o.Poly([P(122 - w * .5, 186), P(122 - w * 2.2, 0), P(122 + w * 2.2, 0), P(122 + w * .5, 186)], c); for (int k = 0; k < o.Px.Length; k++) if (o.Px[k].A > 0 && PixelCanvas.Bayer(k % 240, k / 240) > .95 - (186 - k / 240) / 178.0) o.Px[k] = Rgba.Clear; d.Behind(o); }
        return d.C;
    }

    public override PixelCanvas Burst(int i)
    {
        // bass you can see: level meters in a ring, every bar at maximum, then the bars run out
        var o = new PixelCanvas(640, 272); Pt c = P(322, 150); const int N = 56; Rgba[] col = [ Pale, Teal, Rgba.Hex("2CC8B4"), Green, Sea, Violet, Rgba.Hex("6E48C6"), Mag, Rgba.Hex("4A2C94"), Rgba.Hex("2E1A62") ]; double[] from = [ 0, 26, 92, 172, 262, 372 ];
        for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++)
        {
            double dx = x + .5 - c.X, dy = y + .5 - c.Y, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) / Math.Tau + .5; int sec = (int)(a * N) % N; double f = a * N - Math.Floor(a * N), gap = 2.2 / Math.Max(6, r * Math.Tau / N);
            double inner = from[i] + (i == 0 ? 0 : (Rnd(sec, i) - .3) * 70), outer = i < 3 ? 999 : 420 - (i - 3) * 30 + Rnd(sec, 40) * 60; if (r < inner || r > outer) continue;
            if (i > 2 && (f < gap || f > 1 - gap)) continue; // between the bars the room comes back
            double wob = (Rnd(sec, 7 + i) - .5) * 26; int ring = (int)((r + wob * .4 - i * 13 + 900) / 11); double g = (r + wob * .4 - i * 13 + 900) / 11 - ring; bool seam = g < .2 || f < gap || f > 1 - gap; if (i > 3 && g < .3) continue;
            double heat = r / 40 + Math.Abs(Math.Sin(sec * .45 + i)) * 2.4 + Rnd(sec, 3) * 1.2 - (i == 0 ? .8 : 0); int k = Math.Clamp((int)heat, 0, 9); if ((ring % 7) == 0 && r > 70) k = 0; Rgba q = col[k]; o.Px[y * 640 + x] = seam ? Night : g > .78 ? q.To(Night, .35) : g < .38 ? q.To(Pale, .35) : q;
        }
        // shock rings, thick as a finger
        if (i < 5) for (int n = 0; n < 3; n++) { double r = 40 + i * 74 + n * 58, w = 9 - i * 1.4 - n; for (int y = 0; y < 272; y++) for (int x = 0; x < 640; x++) { double d = Math.Abs(Math.Sqrt(Math.Pow(x - c.X, 2) + Math.Pow((y - c.Y) * 1.04, 2)) - r); if (d < w + 2) o.Px[y * 640 + x] = d > w ? Night : d < w * .45 ? Pale : n % 2 == 0 ? Teal : Mag; } }
        if (i == 0) foreach (var (r, q) in new[] { (32.0, Night), (29, Mag), (22, Pale) }) o.Ellipse(c, r, r, q);
        // peacock eyes flung out of the middle
        for (int n = 0; n < 13 && i < 5; n++) { double a = n * 27.7 + 8, r = (72 + Rnd(n, 21) * 60 + i * 62); Pt p = c + P(Math.Cos(a / 57.3) * r * 1.25, Math.Sin(a / 57.3) * r * .78); double k = 1.15 - i * .17; Pt u = Dir(a); foreach (var (rx, ry, q, s) in new[] { (25.0, 14.0, Night, -4.0), (22.5, 11.6, Teal, -4), (16, 9.4, Green, 0), (11.6, 7.4, Rgba.Hex("2E1A62"), 2), (7.6, 5.4, Violet, 3), (3.4, 2.6, Pale, 4) }) o.Ellipse(p + u * (s * k), rx * k, ry * k, q, a); }
        for (int n = 0; n < 90 - i * 14; n++) { double a = Rnd(n, 31) * 360, r = 60 + Rnd(n, 32) * 200 + i * 40; Pt p = c + P(Math.Cos(a / 57.3) * r * 1.3, Math.Sin(a / 57.3) * r * .7); int q = i < 4 ? 2 : 1; o.Rect((int)p.X, (int)p.Y, q, q, n % 3 == 0 ? Mag : Pale); }
        return o;
    }
}

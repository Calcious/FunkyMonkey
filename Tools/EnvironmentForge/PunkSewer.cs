using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Punk;
namespace EnvironmentForge;

/// <summary>The Underground Pits: brick vaults under the street, where he was cast out as a kid. Two lights fight here: Toxic from the sludge below, cold night through the hole they fell in by.</summary>
public static class PunkSewer
{
    const double W = 26, Mid = 13, P = .28, D = .55, MouthR = .8;
    public static readonly double[] Grates = { 5, 10.5, 15.5, 21 }, Mouths = { .9, 3.5 };
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);

    public static Location Build(string root)
    {
        var L = new Location(root, "punk_sewer", "The Underground Pits", W); PixelCanvas deep = Deep(L), vault = Vault(L), near = Near(L), flow = Flow();
        L.Layer("deep", D, -100, deep); L.Layer("vault", P, -70, vault); L.SideScrollLayer("sludge", -50, flow, 1.9); L.Layer("near", 0, -40, near);
        var still = L.NewLayer(0); for (int y = 0; y < flow.Height; y++) for (int x = 0; x < still.Width; x++) still.Set(x, 416 - flow.Height + y, flow.Get(x, y)); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (deep, D), (vault, P), (still, 0), (near, 0)), 1, 9, .05, GrateMarks, Foundation)); L.Layer("foreground", -.25, 50, Fore(L));
        // pipe mouths: he comes out of the dark opening (order -12) from behind the pipe itself (order 12)
        L.Save("mouth_open.png", Mouth(false)); L.Save("mouth_pipe.png", Mouth(true)); int n = 0; foreach (double y in Mouths) foreach (bool right in new[] { false, true }) { string id = (y < 2 ? "low" : "high") + (right ? "_r" : "_l"); double x = right ? W - .25 : .25; L.Prop("mouth_" + id, "mouth_open.png", x, y, -12, pivot: "center", flip: right); L.Prop("mouth_pipe_" + id, "mouth_pipe.png", x, y, 12, pivot: "center", flip: right); n++; }
        L.Save("grate.png", GrateGlow()); for (int i = 0; i < 4; i++) L.Prop("grate_" + i, "grate.png", Grates[i], -.8, -4, 16, 6, flip: i % 2 == 1);
        L.Save("mist.png", Steam(64, 84, 16, C("48C884"), 46, 5)); for (int i = 0; i < 4; i++) L.Prop("mist_" + i, "mist.png", Grates[i], 0, -11, 16, 5 + i * .5, flip: i % 2 == 0);
        L.Save("fall.png", Fall()); foreach (var (x, i) in new[] { (3.4, 0), (22.6, 1) }) L.Prop("sludge_fall_" + i, "fall.png", At(x, P), .5, -60, 12, 12, parallax: P, flip: i == 1);
        L.Save("hanger.png", Hanger()); L.Prop("hanger_l", "hanger.png", 4.5, 1.85, -13); L.Prop("hanger_r", "hanger.png", 21.5, 1.85, -13, flip: true);
        L.Save("lamp.png", SwingLamp(160, 200, 92, 3.4, C("E8DC90"), 80)); L.Prop("lamp_l", "lamp.png", 9.0, 10.4, -14, 32, 7, "top-center"); L.Prop("lamp_r", "lamp.png", 17.0, 10.4, -14, 32, 6, "top-center", flip: true);
        L.Save("nightshaft.png", Rust.ShaftSprite(300, 330, 128, 214, -.16, 0, C("A8D4DC"), 62, 6)); L.Prop("nightshaft", "nightshaft.png", 12.6, 0, -15); L.Save("dust.png", Rust.Dust(160, 200, 24, 5, C("C8E4E0"))); L.Prop("dust", "dust.png", 12.8, 1.6, -14, 24, 5);
        L.Save("drip.png", Rust.Drip(230)); foreach (var (x, i) in new[] { (3.1, 0), (8.0, 1), (16.9, 2), (23.2, 3) }) L.Prop("drip_" + i, "drip.png", x, 0, -10, 20, 7 + i * .8);
        L.Save("tail.png", TailHole(.8)); L.Prop("tail_hole", "tail.png", 17.3, 5.95, -30, 32, 12); L.Save("bubbles.png", Embers(200, 60, 14, 16, 5, Sludge[3..])); L.Prop("bubbles_l", "bubbles.png", 7.5, .3, -45, 16, 7); L.Prop("bubbles_r", "bubbles.png", 18.5, .3, -45, 16, 6, flip: true);
        L.Save("edge_wall.png", EdgePost(3, .72, C("2EC766"))); L.Prop("wall_left", "edge_wall.png", -.62, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .62, -2.5, 20, flip: true);
        var (a, b, d) = Deck(3); L.Slices("pipe", a, b, d); L.Platform("floor", 0, 0, W, null); L.Platform("pipe_left", 2, 2.6, 5, "pipe"); L.Platform("pipe_right", 19, 2.6, 5, "pipe");
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(19, 0), ["bossStage"] = new(Mid, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(13, 7, "#A8D4DC", 6, .5); foreach (double x in Grates) L.Light(x, .3, "#00E070", 3, .35); L.Light(13, 1.4, "#2EC766", 8, .3); L.Light(8.7, 6.8, "#F0E68C", 4, .35); L.Light(17.9, 6.8, "#F0E68C", 4, .35); L.WriteJson(); return L;
    }

    /// <summary>A round tunnel that runs away from us, with light at its end.</summary>
    static PixelCanvas Deep(Location L)
    {
        var c = L.NewLayer(D); double cx = Px(Mid, D), cy = Y(3.1); var m = Ramp("050B0B 0A1614 10241E 17382C 20563E 349060 7CD898 D8FFD0"); c.Shade(0, 0, c.Width, 415, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy); if (r < 15) return Pick(m, 1.02 - r / 60, x, y, .6); double z = 260 / r, a = Math.Atan2(dy, dx) / Tau + 1;
            if (dy > r * .5) { double wave = Math.Sin(z * 6 + dx / Math.Max(6, dy) * 1.1 + Fbm(dx / dy * 3, z * 3, 4, 2) * 5); return Pick(m, .3 + Math.Min(.5, z * .045) + wave * .1 - Math.Abs(dx) / 900, x, y, .6); }
            int ring = (int)Math.Floor(Math.Log(z + 1) * 22); double f = Frac(Math.Log(z + 1) * 22), s = Frac(a * 56 + ring % 2 * .5); bool rib = ring % 14 < 2; double t = .12 + Math.Min(.62, z * .034) + (f < .16 || s < .07 ? -.09 : (Hash((int)(a * 56 + ring % 2 * .5), ring, 3) - .5) * .09) + (rib ? .1 : 0) + Math.Max(0, dy / r) * .1; return Pick(m, t, x, y, .5);
        }); return c;
    }

    /// <summary>Wall of three vaults. Between them, chalk and paint of a kid who had nobody else to play with.</summary>
    static PixelCanvas Vault(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width, foot = Y(.1); (double x, double r, double s)[] arch = { (3.4, 74, 4.2), (13, 118, 3.9), (22.6, 74, 4.2) }; double Dist(int x, int y, out double rr) { double best = 1e9; rr = 0; foreach (var (ax, r, s) in arch) { double dx = Math.Abs(x + .5 - Px(ax, P)), sy = Y(s), d = y < sp(sy) ? Math.Sqrt(dx * dx + (y - sy) * (y - sy)) : dx; if (d - r < best) { best = d - r; rr = r; } } return best; double sp(double v) => v; }
        c.Shade(0, 0, w, 415, (x, y) =>
        {
            double d = Dist(x, y, out double r); if (d < 0 && r > 100) return Rgba.Clear; if (d < 0) { if (d > -9) return Pick(Brick, .2 + d * .012, x, y); int gx = Wrap(x, 13), gy = Wrap(y, 46); return gx < 3 ? Tin[gx == 0 ? 5 : 3] : gy < 3 ? Tin[3] : Rgba.Lerp(Ink, Sludge[2], Math.Clamp((y - Y(5)) / 170.0, 0, .8)); }
            if (d < 15) { double a = Frac((x * .7 + y * .7) / 9); return d is < 1.4 or > 13.6 ? Brick[1] : Pick(Brick, .6 - d * .012 + (a < .14 ? -.24 : 0) + (Fbm(x / 9.0, y / 9.0, 5, 2) - .5) * .3, x, y, .4); } return Bricks(x, y, .47 - Math.Max(0, (y - Y(3)) / 500.0), 41, .2, 13, 7);
        });
        foreach (double y in new[] { 8.3 }) { c.Rect(0, Y(y), w, 5, Plaster[3]); c.Rect(0, Y(y), w, 1, Plaster[5]); c.Rect(0, Y(y) + 5, w, 2, Ink); }
        // the street has caved in: torn hole with night sky, rods, a hanging paving slab
        double cx = Px(13.5, P); c.Shade((int)cx - 130, 0, (int)cx + 130, Y(7.3), (x, y) => { double h = 92 - Math.Abs(x - cx) - Math.Max(0, y - 34) * .95 - Noise(x / 8.0, y / 7.0, 6) * 30; if (h <= 0) return h > -9 ? Pick(Plaster, .5 - h * -.03 + (Hash(x / 4, y / 3, 5) - .5) * .3, x, y) : Rgba.Clear; if (h < 6) return Tin[1]; return Pick(Ramp("0C1A22 14282F 21404A 38606A 608A90 A0C4C2"), .42 + (Fbm(x / 34.0, y / 14.0, 8, 3) - .5) * .7 + y / 190.0, x, y, .8); }); foreach (var (dx, y0, len) in new[] { (-62.0, 24.0, 32.0), (-34, 44, 24), (30, 46, 30), (58, 28, 26) }) { Pt a = new(cx + dx, y0), b = a + new Pt(dx * -.1, len * .6), e = b + new Pt(dx * .14, len * .5); c.Limb(a, b, 1, 1, Scrap[4]); c.Limb(b, e, 1, .7, Scrap[4]); } Glow(c, cx, 20, 200, 130, C("A8D4DC"), .42);
        // up-light from the sludge
        Glow(c, Px(13, P), Y(.4), 520, 92, Sludge[5], .55); foreach (double x in new[] { 3.4, 22.6 }) Glow(c, Px(x, P), Y(3.6), 110, 150, Sludge[4], .34);
        var p = L.NewLayer(P); Kid(p, Px(7.4, P), Y(4.6), 1.0, Bill[4]); CircleA(p, Px(18.7, P), Y(5.6), 17, Straw, 7, .1, false); for (int k = 0; k < 13; k++) p.Limb(new(Px(17.95, P) + k * 5 - (k % 5 == 4 ? 21 : 0), Y(4.35) - (k % 5 == 4 ? -8 : 0)), new(Px(17.95, P) + k * 5 + 1, Y(4.35) + (k % 5 == 4 ? 3 : 11)), .7, .7, Bill[4]); Scrawl(p, Px(.1, P), Y(7.7), 66, 17, Toxic, 6, 1.4); Scrawl(p, Px(23.6, P), Y(7.8), 60, 16, Straw, 11, 1.3); Paint(c, p, .86, .92);
        foreach (int x in new[] { 6, 8, 18, 20 }) for (int k = 0; k < 5; k++) { int a = Px(x, P) + k * 9, y0 = Y(8.1); int len = (int)(10 + Hash(a, 1, 3) * 34); c.Rect(a, y0, 2, len, Sludge[2]); c.Rect(a, y0, 1, len, Sludge[3]); c.Rect(a, y0 + len, 2, 2, Sludge[4]); }
        Neon.Calm(c, 4.2, 1.5, .6, Murk); return c;
    }
    /// <summary>Chalk rat, small, big ears, three spikes of hair, a stick for a sword, and a very long shadow with a crown he drew himself.</summary>
    static void Kid(PixelCanvas c, double x, double y, double s, Rgba q)
    {
        void S(double a, double b, double d, double e, double r = 1) => c.Limb(new(x + a * s, y + b * s), new(x + d * s, y + e * s), r, r * .8, q); void Ring(double a, double b, double r) { for (int k = 0; k < 14; k++) { double u = k / 14.0 * Tau, v = (k + 1) / 14.0 * Tau; S(a + Math.Cos(u) * r, b + Math.Sin(u) * r, a + Math.Cos(v) * r, b + Math.Sin(v) * r); } }
        Ring(0, -32, 11); Ring(-11, -42, 6); Ring(11, -42, 6); S(0, -21, 0, -6); S(0, -6, -7, 6); S(0, -6, 7, 6); S(0, -16, -12, -10); S(0, -16, 14, -20); S(14, -13, 15, -44); S(11, -20, 18, -21); foreach (int k in new[] { -1, 0, 1 }) { S(k * 5 - 2, -43, k * 6, -53); S(k * 6, -53, k * 5 + 3, -43); } S(-4, -35, -4, -33, 1.2); S(4, -35, 4, -33, 1.2); S(-5, -28, 0, -25); S(0, -25, 5, -28); Pt last = new(-2, -4); for (int k = 1; k < 9; k++) { Pt n = new(-2 - k * 4, -4 + Math.Sin(k * .9) * 5 + k); S(last.X, last.Y, n.X, n.Y); last = n; }
        S(-34, 8, 24, 8, .8); foreach (double a in new[] { 26.0, 34 }) { S(a, 6, a + 3, -8, .8); S(a + 3, -8, a + 6, 6, .8); }
    }

    /// <summary>Rushing sludge, seamless from left to right. Only the band above the ledge is seen.</summary>
    static PixelCanvas Flow()
    {
        const int w = 960, h = 121; var c = new PixelCanvas(w, h); for (int x = 0; x < w; x++)
        {
            double a = x * Tau / w, top = 5 + 1.6 * Math.Sin(a * 9) + 1.1 * Math.Sin(a * 23 + 1) + 1.2 * Noise(x / 8.0, 1, 3, w / 8); for (int y = (int)top; y < h; y++) { double d = y - top, v = Fbm(x / 24.0, d / 2.6, 7, 3, 40, 0), u = Noise(x / 60.0, d / 5.0, 9, 16, 0); double t = d < 1 ? .86 : d < 2.4 ? .6 : .34 + (v - .5) * .9 + (u - .5) * .3 - d / 160; if (v > .7 && d > 3) t = .84; c.Set(x, y, Pick(Sludge, t * .84, x, y, .3)); }
            if (Hash(x / 120, 2, 5) > .4 && x % 120 is > 20 and < 34) { int y = (int)top - 1; c.Rect(x, y, 1, 4, x % 120 < 23 || x % 120 > 31 ? Scrap[4] : Tin[4]); }
        } return c;
    }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); 
        // supply pipes under the vault
        foreach (var (y, r, s) in new[] { (9.55, 8.0, 3), (8.95, 4.0, 5) }) for (int k = 0; k < 2; k++) { double x0 = k == 0 ? -6 : X(16.6), x1 = k == 0 ? X(10.3) : w + 6; Pipe(c, new(x0, Y(y)), new(x1, Y(y)), r, .36, s + k, 96); Pt e = new(k == 0 ? x1 : x0, Y(y)); c.Ellipse(e, r * .5, r, Ink); for (int j = 0; j < 4; j++) c.Limb(e, e + new Pt((k == 0 ? 1 : -1) * (5 + j * 2), 8 + j * 5 + r), .9, .7, j % 2 == 0 ? Tin[4] : Scrap[4]); }
        foreach (double x in new[] { 9.0, 17.0 })
        {   // brick piers, wet and greened from below
            int a = X(x) - 21; c.Shade(a, 0, a + 41, fy, (px, py) => { int i = px - a; double t = .44 + (i < 2 ? .26 : i < 7 ? .08 : i > 37 ? -.2 : i > 32 ? -.08 : 0); if (py > Y(6.05) && py < Y(5.65)) return Pick(Plaster, t + (py < Y(6.05) + 3 ? .2 : 0), px, py, .4); var q = Bricks(px, py, t, 61, .16, 14, 7); return Rgba.Lerp(q, Sludge[3], Math.Clamp((py - Y(2.4)) / 150.0, 0, .5) * (Noise(px / 5.0, py / 9.0, 3) + .3)); }); Glow(c, X(x), Y(.6), 54, 80, Sludge[5], .4); c.Rect(a - 3, fy - 12, 48, 12, Plaster[2]); c.Rect(a - 3, fy - 12, 48, 1, Plaster[4]);
        }
        // ledge and railing in front of the channel
        c.Shade(0, Y(.24), w, fy, (x, y) => Pick(Plaster, y < Y(.24) + 2 ? .66 : .26 + (x % 60 == 0 ? -.15 : 0), x, y)); for (int x = 14; x < w; x += 58) { if (Hash(x, 1, 4) < .12) continue; Pipe(c, new(x, Y(1.32)), new(x, Y(.2)), 1.8, .44, x); } bool Gone(int x) => Wrap(x, 640) is > 420 and < 470; for (int x = 0; x < w; x++) foreach (double y in new[] { 1.32, .78 }) { if (Gone(x)) continue; int b = Y(y) + (int)(1.4 * Math.Sin(x / 21.0)); bool r = Noise(x / 6.0, y, 4) > .55; c.Set(x, b - 1, r ? Scrap[6] : Tin[6]); c.Set(x, b, r ? Scrap[4] : Tin[4]); c.Set(x, b + 1, Tin[1]); }
        // slabs of the street that came down with them
        foreach (var (x, y, r, s) in new[] { (12.2, .25, 20.0, 1), (13.5, .35, 27, 2), (14.6, .2, 17, 3) }) { double px = X(x), py = Y(y) + 5; c.Poly(new Pt[] { new(px - r, py + 6), new(px - r * .7, py - r * .5), new(px + r * .3, py - r * .8), new(px + r, py - r * .1), new(px + r * .8, py + 6) }, (a, b) => Pick(Plaster, b < py - r * .4 ? .52 : .28 + (Hash(a / 3, b / 3, s) - .5) * .1, a, b, .4)); }
        Neon.Calm(c, 3.6, 1.2, .72, Murk); return c;
    }

    /// <summary>Pipe end that sticks out of the end wall, 96x72, centered on the mouth's height. front: only the pipe, which hides whatever is still inside.</summary>
    static PixelCanvas Mouth(bool front)
    {
        var c = new PixelCanvas(96, 72); const double ex = 62, cy = 36, rx = 9; double r = MouthR * 32; c.Shade(0, 0, 95, 71, (x, y) =>
        {
            double v = (y + .5 - cy) / r, u = (x + .5 - ex) / rx, o = (y + .5 - cy) / (r + 4), ou = (x + .5 - ex) / (rx + 3); double inside = u * u + v * v, rim = ou * ou + o * o; bool left = x < ex - rx * Math.Sqrt(Math.Max(0, 1 - v * v)) || Math.Abs(v) >= 1;
            if (front ? x < ex && rim < 1 && left : rim < 1 && !left) { if (!front && inside < 1) { if (inside > .78) return u > 0 ? Pick(Scrap, .5 - v * .1, x, y, .4) : Ink; double sl = v - .52 - .05 * Math.Sin(x * .9); return sl > 0 ? Pick(Sludge, .5 - sl * .6, x, y, .4) : Rgba.Lerp(Ink, Sludge[2], Math.Clamp(.2 + v * .4, 0, .6)); } double t = .76 - (o + .5) * .32 - (o > .5 ? .06 : 0); return Pick(Tin, t, x, y, .3); }
            if (!front || x >= ex || Math.Abs(o) > .92) return Rgba.Clear; double q = .66 - Math.Abs(o + .42) * .52 + (o > .62 ? .16 : 0); int a = Wrap(x, 30); if (a < 2) q += .16; else if (a == 2) q -= .24; if (rim < 1) return Rgba.Clear; var z = Fbm(x / 9.0, y / 8.0, 4, 3) > .52 ? Pick(Scrap, q, x, y, .4) : Pick(Plaster, q, x, y, .3); return o > .55 ? Rgba.Lerp(z, Sludge[4], .4) : z;
        });
        if (!front) for (int k = 0; k < 4; k++) { int x = (int)ex + k * 2 - 1, len = 5 + k * 5 % 11; int y0 = (int)(cy + r * Math.Sqrt(1 - Math.Pow((x - ex) / rx, 2))); c.Rect(x, y0, 2, Math.Min(len, 71 - y0), Sludge[4]); } else c.Outline(Ink); return c;
    }

    static void GrateMarks(PixelCanvas c)
    {
        foreach (double x in Grates) c.Shade(X(x) - 38, 4, X(x) + 38, 26, (px, py) => { double k = 1 + (py - 5) / 20.0 * .08, u = (px + .5 - X(x)) / (32 * k); if (Math.Abs(u) > 1.09 || py is < 5 or > 25) return Rgba.Clear; if (Math.Abs(u) > 1 || py is < 7 or > 23) return py == 5 ? Tin[6] : py == 25 ? Tin[1] : Tin[4]; int i = Wrap((int)((u + 1) * 32), 8); return i < 3 ? (i == 0 ? Tin[5] : Tin[3]) : py is 14 or 15 ? Tin[3] : Pick(Sludge, .2 + (py - 7) / 80.0, px, py, .5); });
    }
    /// <summary>Quiet light under a floor grate. It only breathes; the eruption is drawn by the game.</summary>
    static PixelCanvas GrateGlow() => PixelCanvas.Strip(Frames(16, 72, 26, (c, i, t) => { for (int y = 3; y < 20; y++) for (int x = 6; x < 66; x++) { double u = (x + .5 - 36) / 31; if (Math.Abs(u) > 1 || Wrap((int)((u + 1) * 32), 8) < 3 || y is 10 or 11) continue; double n = Noise(x / 6.0 + Math.Cos(t * Tau), y / 5.0 + Math.Sin(t * Tau), 4); if (n > .62) c.Set(x, y, Sludge[4].WithAlpha((byte)(n > .74 ? 170 : 90))); } }));

    static PixelCanvas Fall() => PixelCanvas.Strip(Frames(12, 64, 176, (c, _, t) =>
    {
        const int h = 176; Pipe(c, new(18, 14), new(38, 14), 11, .5, 4); c.Ellipse(new(39, 14), 5, 12, Tin[5]); c.Ellipse(new(39, 14), 4, 10, Ink); for (int y = 12; y < h; y++) { double d = y - 12, mx = 38 + Math.Min(10, Math.Sqrt(d) * 1.5), hw = 5 + d * .024; for (int x = (int)(mx - hw - 2); x < mx + hw + 2; x++) { double e = Math.Abs(x + .5 - mx) / hw, yy = ((y - t * h) % h + h) % h, n = Fbm(x / 2.6, yy * 8 / h, 12, 2, 0, 8); if (e > .8 + n * .4) continue; c.Set(x, y, Pick(Sludge, .3 + (1 - e) * .3 + (n - .5) * .8, x, y, .3)); } }
        for (int k = 0; k < 16; k++) { double a = Frac(Hash(k, 1, 4) + t); c.Rect((int)(48 + (Hash(k, 2, 4) - .5) * 30 * (.4 + a)), (int)(h - 4 - Math.Sin(a * Math.PI) * 13), 2, 2, Sludge[5].WithAlpha((byte)(220 * (1 - a * .5)))); }
    }));
    /// <summary>Rods and clamps that carry a pipe from the vault, a valve, and a run of slime under it.</summary>
    static PixelCanvas Hanger()
    {
        var c = new PixelCanvas(176, 276); int py = 276 - 24; foreach (int x in new[] { 34, 142 }) { c.Rect(x, 0, 2, py + 14, Tin[4]); c.Rect(x, 0, 1, py + 14, Tin[6]); c.Rect(x - 4, py - 4, 10, 4, Scrap[5]); c.Rect(x - 4, py + 20, 10, 4, Scrap[3]); } Pipe(c, new(100, py + 2), new(100, py - 13), 2.4, .5, 3); c.Ellipse(new(100, py - 17), 11, 4, (u, v) => u * u + v * v > .5 ? Scrap[5] : Math.Abs(u) < .16 ? Scrap[4] : Rgba.Clear); return c;
    }
    static PixelCanvas Fore(Location L) => FrontShapes(L, C("1F6A44"), (f, d) =>
    {
        int w = f.Width; for (int x = 0; x < w; x++) { double y = 7 + 6 * Math.Sin(x / 60.0) + 24 * Math.Pow(Noise(x / 5.0, 2, 6), 5); f.Rect(x, 0, 1, (int)y, d); } for (int k = 0; k * 170 < w; k++) { double x = k * 170 + 30 + Hash(k, 1, 6) * 60; int y = Y(-1.74); if (k % 2 == 0) { for (int j = 0; j < 4; j++) f.Poly(new Pt[] { new(x + j * 18 - 14, y + 24), new(x + j * 18 - 8, y + 4 - j % 2 * 6), new(x + j * 18 + 8, y + j % 3 * 3), new(x + j * 18 + 14, y + 24) }, d); } else { f.Limb(new(x - 30, y + 14), new(x + 34, y + 10), 7, 7, d); f.Limb(new(x + 34, y + 10), new(x + 36, y + 10), 10, 10, d); } }
    });
    static Rgba Foundation(int x, int y)
    {   // brick arches of the next level down, green light in them
        if (y < 38) return y == 33 ? Plaster[5] : Pick(Plaster, .26 + (x % 60 == 0 ? -.2 : 0), x, y); int b = Wrap(x + 16, 176) - 88; double d = y > 72 ? Math.Abs(b) : Math.Sqrt(b * b + Math.Pow((y - 72) * 1.5, 2)); if (d < 44) return Pick(Sludge, .08 + (y - 44) / 90.0 + (Noise(x / 5.0, y / 3.0, 4) - .5) * .2, x, y, .7); if (d < 51) return Brick[(int)(Math.Atan2(y - 72, b) * 14 + 90) % 2 == 0 ? 3 : 4]; return Bricks(x, y, .26 - (y - 38) / 220.0, 77, .1);
    }
}

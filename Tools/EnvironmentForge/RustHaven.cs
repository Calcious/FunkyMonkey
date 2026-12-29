using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rust;
namespace EnvironmentForge;

/// <summary>Rust Haven: an abandoned warehouse on a rainy coast. crow_drained is the same picture with the color and the time taken out.</summary>
public static class RustHaven
{
    const double W = 28, Mid = 14, RoundX = 14, RoundY = 6.45, RoundR = 2.72;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;
    static readonly double[] Side = { 2.35, 20.05 };   // left edge of the two tall windows
    const double SideW = 5.6, SideLow = 3.15, SideTop = 8.35;

    public static Location Haven(string root) => Build(root, "crow_haven", "Rust Haven", false);
    public static Location Drained(string root) => Build(root, "crow_drained", "Bleeding Chorus", true);

    static Location Build(string root, string id, string name, bool drained)
    {
        var L = new Location(root, id, name, W); PixelCanvas G(PixelCanvas c) => drained ? Drain(c) : c;
        // In the drained place time stands still: every strip is cut down to one frame.
        void Save(string f, PixelCanvas c, int frames = 1, int still = 0) => L.Save(f, drained && frames > 1 ? Drain(Cut(c, frames, still)) : G(c));
        void Prop(string pid, string f, double x, double y, int order, int frames = 1, double fps = 0, string pivot = "bottom-center", double parallax = 0, bool flip = false) => L.Prop(pid, f, x, y, order, drained ? 1 : frames, drained ? 0 : fps, pivot, parallax: parallax, flip: flip);
        PixelCanvas sky = Sky(L), far = Far(L), mid = Harbor(L), near = Near(L), ground = Floor(Behind(Mid, (sky, .92), (far, .7), (mid, .4), (near, 0)), Wall, 5, .03, 1.05);
        L.Layer("sky", .92, -100, G(sky)); L.Layer("far", .7, -80, G(far)); L.Layer("mid", .4, -60, G(mid)); L.Layer("near", 0, -40, G(near)); L.Layer("ground", 0, -5, G(ground)); L.Layer("foreground", -.25, 50, G(Fore(L)));
        Save("rain_out.png", Neon.Rain(256, 300, 90, 8, 18, .26, 13, C("C6CEC4"), 105), 8); for (int i = 0; i < 4; i++) Prop("rain_out_" + i, "rain_out.png", 3 + i * 7.6, 1.6, -45, 8, 13 + i % 2, parallax: .1);
        Save("rain_leak.png", Neon.Rain(48, 330, 26, 8, 20, .05, 23, C("C6CEC4"), 120), 8); Prop("rain_leak_a", "rain_leak.png", 9.1, -.1, -14, 8, 15); Prop("rain_leak_b", "rain_leak.png", 19.5, -.1, -14, 8, 14, flip: true);
        Save("floodlight.png", Flood(176, 236, 44, 24, 9, 74, Tube, 15), 24, 3); Prop("floodlight_l", "floodlight.png", 8.45, 10.4, -13, 24, 8, "top-center"); Prop("floodlight_r", "floodlight.png", 19.55, 10.4, -13, 24, 7, "top-center", flip: true);
        Save("crates.png", Crates()); Prop("crates_l", "crates.png", 5, 0, -12); Prop("crates_r", "crates.png", 23, 0, -12, flip: true);
        Save("amps.png", Amps(), 12); Prop("amps", "amps.png", 14, 0, -25, 12, 8);
        Save("shaft.png", ShaftSprite(336, 104, 6, 176, 1.45, 30, C("D2CDA6"), 66, 4)); Prop("shaft_l", "shaft.png", X(Side[0]) / 32.0 - 1 + 5.25, -.08, -9); Prop("shaft_r", "shaft.png", X(Side[1] + SideW) / 32.0 - 1 - 5.25, -.08, -9, flip: true);
        Save("rail.png", Rail(252, 5)); Prop("catwalk_rail", "rail.png", 14, 4.9, -11);
        Save("chain.png", HangChain()); Prop("chain_l", "chain.png", 10.25, 4.6, -12); Prop("chain_r", "chain.png", 17.75, 4.6, -12, flip: true);
        Save("rings.png", Rings(256, 26, 16, 5), 12, 4); for (int i = 0; i < 4; i++) Prop("rings_" + i, "rings.png", 3 + i * 7.4, -.94, -4, 12, 10 + i % 2);
        Save("drip.png", Drip(150), 20, 8); foreach (var (x, i) in new[] { (11.6, 0), (16.7, 1) }) Prop("drip_" + i, "drip.png", x, 0, -12, 20, 11 + i * 2);
        Save("dust.png", Dust(224, 180, 26, 3, C("DAD9BE")), 24); Prop("dust_l", "dust.png", 7.0, 1.6, -15, 24, 5); Prop("dust_m", "dust.png", 14, 2.6, -15, 24, 4); Prop("dust_r", "dust.png", 21.0, 1.6, -15, 24, 5, flip: true);
        Save("crow.png", Perch(1, C("6E7A74")), 24); Prop("crow_a", "crow.png", 12.0, 8.93, -12, 24, 4); Prop("crow_b", "crow.png", 22.3, 8.93, -12, 24, 3, flip: true); Prop("crow_c", "crow.png", 23.1, 8.93, -12, 24, 5);
        Save("edge_wall.png", Edge(31)); Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(0); L.Slices("grating", G(a), G(b), G(d)); (a, b, d) = Deck(1); L.Slices("pallet", G(a), G(b), G(d));
        L.Platform("floor", 0, 0, W, null); L.Platform("crates_left", 3, 2.4, 4, "pallet"); L.Platform("crates_right", 21, 2.4, 4, "pallet"); L.Platform("catwalk", 10, 4.9, 8, "grating");
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(20, 0), ["bossStage"] = new(14, 4.9), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        string cold = drained ? "#B8BCBE" : "#B9C2A8"; L.Light(14, 6.6, cold, 7, .5); L.Light(5.2, 5.6, cold, 6, .4); L.Light(22.8, 5.6, cold, 6, .4); L.Light(8.45, 7.6, drained ? "#C0C4C6" : "#C9D69A", 4, .4); L.Light(19.55, 7.6, drained ? "#C0C4C6" : "#C9D69A", 4, .4);
        L.MaxRise = 2.6; L.WriteJson(); return L;
    }

    internal static PixelCanvas Cut(PixelCanvas s, int frames, int i) { int w = s.Width / frames; var o = new PixelCanvas(w, s.Height); for (int y = 0; y < s.Height; y++) Array.Copy(s.Px, y * s.Width + i * w, o.Px, y * w, w); return o; }

    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.92); double cx = Px(RoundX, .92), sy = Location.Y(6.7); var m = Ramp("364449 48575A 5E6D6C 7A857D 9C9F8D BDB798 DACDA6 EDDFB8");
        c.Shade(0, 0, c.Width, 415, (x, y) => Cloud(m, x, y, Location.Y(4.3), .74, .16, .75, 3));
        // The day goes out behind the fog: one pale disc, no rays.
        Glow(c, cx, sy, 170, 110, C("F0DDA8"), .7, 1); c.Ellipse(new(cx, sy), 31, 31, (u, v) => { int x = (int)(cx + u * 31), y = (int)(sy + v * 31); double n = Fbm(x / 34.0, y / 6.0, 8, 3); return n > .57 && v > -.6 ? Rgba.Clear : Pick(Ramp("E4D2A4 F3E3BC FBF1D4"), .8 - v * .3, x, y, .6); }); return c;
    }

    static PixelCanvas Far(Location L)
    {
        var c = L.NewLayer(.7); int hz = Location.Y(4.35), w = c.Width; var sea = Ramp("26343A 31424A 42565C 5B7072 7E8F89 A9AF9B"); double sun = Px(RoundX, .7);
        c.Shade(0, hz, w, 415, (x, y) => { double d = y - hz, path = Math.Exp(-Math.Pow((x - sun) / (26 + d * 1.1), 2)); double n = Noise(x / (6 + d * .5), y / (1 + d * .06), 4); return Pick(sea, .56 - d / 190.0 + (n - .5) * .3 + path * (n > .46 ? .42 : .1), x, y, .7); });
        // Headland with the lighthouse that will matter two acts from now
        double lx = Px(21.3, .7); for (int x = (int)lx - 96; x < w; x++) { double u = x - lx, h = u < 0 ? 26 * Math.Pow(Math.Max(0, 1 + u / 96), .8) : 26 + u * .12 + Noise(x / 9.0, 1, 6) * 5; h += Noise(x / 5.0, 2, 6) * 3; for (int y = hz + 3 - (int)h; y < hz + 5; y++) c.Set(x, y, Pick(Ramp("33424A 40525A 4D6167"), 1 - (y - hz + h) / h * .8, x, y, .8)); }
        int ly = hz - 27; c.Poly(new Pt[] { new(lx - 5, ly + 4), new(lx - 3, ly - 36), new(lx + 3, ly - 36), new(lx + 5, ly + 4) }, (x, y) => (y - ly + 40) / 10 % 2 == 0 ? (x < lx ? C("93998A") : C("6E7A74")) : (x < lx ? C("6E534A") : C("50443F"))); c.Rect((int)lx - 5, ly - 38, 10, 2, C("3A484E")); c.Rect((int)lx - 3, ly - 44, 6, 6, C("C9CDB0")); c.Rect((int)lx - 4, ly - 47, 8, 3, C("3A484E"));
        for (int x = 0; x < w; x++) for (int y = hz - 14; y < hz + 26; y++) { double k = (1 - Math.Abs(y - hz - 2) / 22.0) * .5; if (k > PixelCanvas.Bayer(x, y) && c.Get(x, y).A > 0) c.Px[y * w + x] = Rgba.Lerp(c.Get(x, y), C("A3AA99"), .45); } return c;
    }

    static PixelCanvas Harbor(Location L)
    {
        var c = L.NewLayer(.4); var m = Ramp("1D282C 28363B 34454A 465A5D"); int by = Location.Y(3.7); void Limb(double x0, double y0, double x1, double y1, double r, int k) => c.Limb(new(Px(x0, .4), Location.Y(y0)), new(Px(x1, .4), Location.Y(y1)), r, r, m[k]);
        // Dead harbour cranes stoop over the water like birds
        foreach (var (x, s, f) in new[] { (5.3, 1.0, 1), (24.6, .86, -1), (10.9, .55, 1), (17.6, .6, -1) })
        {
            foreach (double o in new[] { -.55, .55 }) Limb(x + o * s, 3, x + o * .5 * s, 3.4 + 2.4 * s, 2.2 * s, 1); Limb(x - .5 * s, 4.2, x + .4 * s, 5.0, 1, 2); Limb(x + .5 * s, 4.2, x - .4 * s, 5.0, 1, 2); Limb(x - f * 1.1 * s, 3.4 + 2.5 * s, x + f * 2.6 * s, 3.4 + 4.0 * s, 2.4 * s, 1); Limb(x, 3.4 + 2.4 * s, x - f * .2 * s, 3.4 + 4.4 * s, 1.8 * s, 1); Limb(x - f * .2 * s, 3.4 + 4.4 * s, x + f * 2.6 * s, 3.4 + 4.0 * s, .8, 2); Limb(x - f * .2 * s, 3.4 + 4.4 * s, x - f * 1.1 * s, 3.4 + 2.5 * s, .8, 2);
            int bx = (int)Px(x - f * .1 * s, .4); c.Rect(bx - (int)(9 * s), Location.Y(3.4 + 2.9 * s), (int)(20 * s), (int)(14 * s), m[1]); c.Rect(bx + (int)(f * 5 * s), Location.Y(3.4 + 2.8 * s), (int)(5 * s), (int)(4 * s), m[3]); int hx = (int)Px(x + f * 2.5 * s, .4); for (int y = Location.Y(3.4 + 4.0 * s); y < Location.Y(3.4 + 1.6 * s); y++) c.Set(hx, y, m[1]); c.Rect(hx - 2, Location.Y(3.4 + 1.6 * s), 5, 4, m[0]);
        }
        // Breakwater
        for (int x = 0; x < c.Width; x++) { int y = by - (int)(Noise(x / 7.0, 1, 3) * 7 + Noise(x / 19.0, 1, 4) * 6); for (int j = y; j < 416; j++) c.Set(x, j, j - y < 2 ? m[3] : Rock(x, j, 9, 5) < 0 ? m[0] : m[1]); } return c;
    }

    static bool InSide(int x, int y, double left) { int x0 = X(left), x1 = X(left + SideW), y0 = Y(SideTop), y1 = Y(SideLow); if (x < x0 || x >= x1 || y >= y1) return false; double u = (x + .5 - (x0 + x1) / 2.0) / ((x1 - x0) / 2.0); return y >= y0 + 22 * u * u; }
    static double RoundD(int x, int y) => Math.Sqrt(Math.Pow(x + .5 - X(RoundX), 2) + Math.Pow(y + .5 - Y(RoundY), 2)) / 32;

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width; Concrete(c, 0, 0, w, Y(0), Wall, .4, 3);
        // Sheet metal above the concrete band, brick showing where the plaster has let go
        c.Shade(0, 0, w, Y(8.7), (x, y) => Rust.Sheet(x, y, 14, .26)); c.Rect(0, Y(8.7), w, 4, Iron[1]); c.Rect(0, Y(8.7), w, 1, Iron[4]);
        c.Shade(0, Y(8.6), w, Y(2.6), (x, y) => { double n = Fbm(x / 40.0, y / 30.0, 51, 4); if (n < .6) return Rgba.Clear; int row = y / 6, a = Neon.Wrap(x + row % 2 * 7, 14); if (n < .612) return Wall[5]; return y % 6 == 0 || a == 0 ? Wall[1] : Pick(Ramp("2A1D19 3B2820 4C342A 5C443A"), .35 + Hash((x + row % 2 * 7) / 14, row, 5) * .5, x, y, .3); });
        // Daylight around the openings
        foreach (double s in Side) Glow(c, X(s + SideW / 2), Y(5.6), 150, 130, C("9DA693"), .4, 1); Glow(c, X(RoundX), Y(RoundY), 165, 150, C("A9AE98"), .5, 1);
        // Tall windows with a shallow arch
        foreach (double s in Side)
        {
            int x0 = X(s), x1 = X(s + SideW), y0 = Y(SideTop), y1 = Y(SideLow); for (int y = y0 - 12; y < y1 + 10; y++) for (int x = x0 - 12; x < x1 + 12; x++) { if (InSide(x, y, s)) { c.Erase(x, y); continue; } bool N(int g) { for (int i = -g; i <= g; i += g) for (int j = -g; j <= g; j += g) if (InSide(x + i, y + j, s)) return true; return false; } if (N(2)) Put(c, x, y, Iron[0]); else if (N(4)) Put(c, x, y, y < y0 + 20 ? Iron[5] : Iron[4]); else if (N(8)) Put(c, x, y, Pick(Wall, .52 + Damp(x, y, 8) - (Neon.Wrap(x + y, 17) == 0 ? .2 : 0), x, y)); else if (N(9)) Put(c, x, y, Wall[1]); }
            Glass(c, x0, y0, x1, y1, 30, 24, (int)(s * 10) + 7, (x, y) => InSide(x, y, s), .24, .05); foreach (int b in new[] { 60, 118 }) for (int y = y0; y < y1; y++) for (int i = 0; i < 4; i++) if (InSide(x0 + b + i, y, s)) Put(c, x0 + b + i, y, i == 0 ? Iron[4] : i == 3 ? Iron[0] : Iron[2]);
            c.Rect(x0 - 14, y1, x1 - x0 + 28, 7, Wall[4]); c.Rect(x0 - 14, y1, x1 - x0 + 28, 1, Wall[7]); c.Rect(x0 - 14, y1 + 6, x1 - x0 + 28, 2, Wall[0]); for (int k = 0; k < 26; k++) { int x = x0 - 10 + (int)(Hash(k, 1, 61) * (x1 - x0 + 20)), l = 6 + (int)(Hash(k, 2, 61) * 34); for (int j = 0; j < l; j++) c.Set(x, y1 + 8 + j, Rgba.Lerp(c.Get(x, y1 + 8 + j), k % 3 == 0 ? Red[2] : Wall[0], .55 * (1 - (double)j / l))); }
        }
        // The round window: where he will sit
        int rx = X(RoundX), ry = Y(RoundY); double R = RoundR; for (int y = ry - 104; y < ry + 104; y++) for (int x = rx - 104; x < rx + 104; x++)
        {
            double d = RoundD(x, y); if (d > R + .44 || !c.Inside(x, y)) continue; double an = Math.Atan2(y + .5 - ry, x + .5 - rx), side = -Math.Sin(an) * .22 - Math.Cos(an) * .1;
            if (d > R + .1) { int st = (int)((an + Math.PI) / Tau * 36); bool joint = Math.Abs((an + Math.PI) / Tau * 36 - st) * d < .07; Put(c, x, y, d > R + .41 ? Wall[0] : joint ? Wall[1] : Pick(Wall, .52 + side + (Hash(st, 1, 5) - .5) * .14 + Damp(x, y, 9) * .6, x, y, .4)); continue; }
            if (d > R) { Put(c, x, y, d > R + .06 ? Iron[0] : Iron[4]); continue; }
            // Iron bars: hub, two rings, twelve spokes
            double spoke = Math.Abs((an / Tau * 12 % 1 + 1.5) % 1 - .5) / 12 * Tau * d * 32; bool bar = d is > .5 and < .57 or > 1.6 and < 1.67 || d > .5 && spoke < (d > 1.6 ? .8 : 1.1); if (bar) { Put(c, x, y, Noise(x / 6.0, y / 6.0, 12) > .62 ? Red[2] : Iron[1]); continue; }
            int seg = (int)Math.Floor((an / Tau * 12 + 24.5) % 12) + (d > 1.6 ? 12 : d > .5 ? 0 : 30); double h = Hash(seg, 3, 17); if (h < .36) { double e = Math.Min(spoke, Math.Abs(d - (d > 1.6 ? 1.67 : .57)) * 32), jag = Noise(x / 3.0, y / 3.0, 18) * 11 * Hash(seg, 4, 17); if (e < jag - 2) Put(c, x, y, C("8E9A90").WithAlpha(150)); else c.Erase(x, y); }
            else { double gr = .1 + .42 * Fbm(x / 12.0, y / 12.0, 19, 3) + (Hash(seg, 5, 17) - .5) * .3 + Math.Max(0, .22 - spoke * .04); Put(c, x, y, C(h > .8 ? "505A3C" : "525D58").WithAlpha((byte)(Step(gr, x, y, 6) * 140))); }
        }
        // Roof: trusses, a torn hole at each lamp, hanging cables
        for (int x = 0; x < w; x++) { c.Rect(x, 0, 1, Y(9.75), Soot); } Truss(c, 0, Y(9.75), w, 26, new[] { Iron[0], Iron[2], Iron[2], Iron[4] }); for (int x = 0; x < w; x++) if (Noise(x / 11.0, 2, 71) > .58) { c.Set(x, Y(9.75), Red[4]); c.Set(x, Y(9.75) + 1, Red[3]); c.Set(x, Y(9.75) + 25, Red[2]); }
        foreach (double p in new[] { .7, 9.35, 18.1, 26.75 }) Column(c, X(p), Y(9.9), Y(0), 18, (int)(p * 3) + 2, .4);
        foreach (var (a, b, y, s) in new[] { (1.2, 9.6, 8.6, 40), (9.6, 18.3, 9.2, 22), (18.4, 27.0, 8.7, 46), (2.0, 9.5, 8.9, 18) }) for (int x = X(a); x < X(b); x++) { double t = (x - X(a)) / (double)(X(b) - X(a)); int yy = Y(y) + (int)(4 * t * (1 - t) * s); Put(c, x, yy, Soot); Put(c, x, yy + 1, Iron[2]); }
        // Lower wall: dado of darker concrete, dead pipes, moss climbing out of the corner
        c.Rect(0, Y(2.55), w, 3, Wall[2]); c.Rect(0, Y(2.55), w, 1, Wall[5]); c.Rect(0, Y(2.55) + 3, w, 2, Wall[0]);
        foreach (var (y, k) in new[] { (1.95, 0), (1.72, 1) }) { c.Rect(0, Y(y), w, 5, Iron[2]); c.Rect(0, Y(y), w, 1, Iron[4]); c.Rect(0, Y(y) + 4, w, 1, Iron[0]); for (int x = 20 + k * 40; x < w; x += 118) { c.Rect(x, Y(y) - 1, 7, 7, Red[3]); c.Rect(x, Y(y) - 1, 7, 1, Red[4]); for (int j = 0; j < 22; j++) c.Rect(x + 2, Y(y) + 6 + j, 2, 1, Rgba.Lerp(c.Get(x + 2, Y(y) + 6 + j), Red[2], .6 - j * .025)); } }
        for (int x = 0; x < w; x++) { double h = 4 + 26 * Math.Pow(Noise(x / 26.0, 1, 81), 2) + Noise(x / 3.0, 1, 82) * 5; for (int j = 0; j < h; j++) if (Noise(x / 2.0, j / 2.0, 83) > j / h * .9) c.Set(x, Y(0) - 1 - j, Pick(Moss, .5 - j / h * .35, x, j)); }
        // Posters nobody came to see
        Poster(c, X(8.2), Y(3.0), 0, .5); Poster(c, X(18.95), Y(3.2), 1, .5); Poster(c, X(1.55), Y(3.1), 2, .5);
        // Low sun side light: bars of the windows drawn across wall and floor line
        var day = C("C6C8AC"); Shaft(c, rx - 60, rx + 60, ry + 70, Y(0), 0, day, .12, 40);
        Neon.Calm(c, 3.3, 1.4, .66, Murk); return c;
    }

    /// <summary>Torn paper with a picture and scribbles, never words. kind 0: crow, 1: broken circle, 2: hand and string.</summary>
    internal static void Poster(PixelCanvas c, int x, int y, int kind, double tone)
    {
        Rgba D(string h) => Rgba.Lerp(Wall[1], C(h), tone); int w = 34, h = 46; c.Shade(x, y, x + w, y + h, (i, j) =>
        {
            int a = i - x, b = j - y; if (a + b < 6 + Noise(j / 3.0, 1, kind + 90) * 5 || (w - a) + (h - b) < 14 + Noise(i / 3.0, 2, kind + 90) * 8 || a > w - Noise(j / 4.0, 3, kind + 90) * 5) return Rgba.Clear;
            double u = a - 17, v = b - 18; string ink = kind == 0 ? "7E2F2A" : kind == 1 ? "3E5568" : "5E6B3A"; bool on = kind switch { 0 => u * u / 60 + v * v / 90 < 1 || Math.Abs(u) < 14 - (v + 4) * .7 && v is > -4 and < 14 && (b / 3) % 2 == 0 || (u - 4) * (u - 4) + (v + 9) * (v + 9) < 16, 1 => Math.Abs(Math.Sqrt(u * u + v * v) - 11) < 2.6 && !(u > 2 && v < -4) || Math.Abs(u + v * .4) < 1.4 && Math.Abs(v) < 17, _ => Math.Abs(u - Math.Sin(b * .5) * 5) < 2 || Math.Abs(u + 8) < 1 };
            if (b is 38 or 41 && a > 5 && a < (b == 38 ? 27 : 20) && Hash(a / 5, b, kind) > .2) return D("5A5644"); return on ? D(ink) : D(Noise(i / 5.0, j / 7.0, 6) > .6 ? "A39A7C" : "BDB594");
        });
    }

    static PixelCanvas Crates()
    {
        var c = new PixelCanvas(136, 76); Crate(c, 4, 36, 48, 40, 2, .36); Crate(c, 53, 32, 44, 44, 5, .4); Crate(c, 98, 40, 34, 36, 8, .34, false); Crate(c, 10, 6, 40, 30, 3, .4, false); Crate(c, 51, 8, 36, 24, 6, .36); Crate(c, 88, 4, 40, 36, 9, .42);
        // Tarp pulled over one corner, a feather stencil on the big crate
        c.Poly(new Pt[] { new(84, 4), new(133, 4), new(135, 40), new(128, 34), new(121, 42), new(112, 30), new(103, 36), new(96, 22) }, (x, y) => { double f = Math.Sin(x * .42 + y * .14); return Pick(Denim, .34 + f * .16 - (y - 4) * .004, x, y, .4); }); foreach (var (x, y) in new[] { (75.0, 62.0) }) { c.Limb(new(x - 8, y + 4), new(x + 8, y - 8), 1, 3.4, Rgba.Lerp(Wood[5], Wood[2], .3)); c.Line(new(x - 10, y + 6), new(x + 9, y - 9), Wood[1]); }
        for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], Murk.WithAlpha(255), .26 + .16 * (i / 136) / 76.0); return c;
    }

    static PixelCanvas Amps() => PixelCanvas.Strip(Frames(12, 176, 78, (c, i, t) =>
    {
        double lamp = i is 5 or 7 ? .2 : .9; Amp(c, 6, 26, 44, 50, 1, new[] { 9.0, 9 }, false, 0, .62); Amp(c, 52, 8, 58, 68, 2, new[] { 12.0, 12 }, false, 0, .62); Amp(c, 112, 34, 40, 42, 3, new[] { 13.0 }, false, 0, .62); Amp(c, 10, 8, 38, 18, 4, new double[0], true, lamp, .62); c.Limb(new(156, 76), new(168, 40), 1.6, 1.4, Iron[2]); c.Limb(new(168, 40), new(166, 30), 3, 3, Iron[3]);
        for (int x = 0; x < 60; x++) c.Rect(100 + x, 74 - (int)(3 * Math.Abs(Math.Sin(x * .16))), 1, 2, Soot);
    }));

    static PixelCanvas HangChain() { var c = new PixelCanvas(13, 190); Chain(c, 6, 0, 178, new[] { Iron[0], Iron[1], Iron[3], Red[4] }); c.Rect(2, 176, 9, 8, Iron[2]); c.Rect(2, 176, 9, 1, Iron[5]); c.Rect(5, 184, 3, 6, Red[3]); return c; }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var d = C("060808"); var f = new PixelCanvas(w, Location.H);
        // Broken roof edge and hanging cables above; rubble, bent bars and a dead cable drum below
        for (int x = 0; x < w; x++) { double h = 20 + Noise(x / 40.0, 1, 5) * 26 + (Hash(x / 9, 2, 5) > .8 ? 7 : 0); f.Rect(x, 0, 1, (int)h, d); double r = 8 + Noise(x / 22.0, 1, 9) * 12 + Hash(x / 6, 1, 9) * 4; f.Rect(x, 416 - (int)r, 1, 40, d); }
        foreach (var (x, l, s) in new[] { (90, 92, 8), (330, 62, -6), (610, 80, 10), (900, 96, -8) }) for (int j = 0; j < l; j++) f.Rect(x + (int)(s * Math.Sin(j / (double)l * 2)), 30 + j, 2, 1, d);
        foreach (var (x, l) in new[] { (40, 26), (52, 34), (430, 22), (760, 30), (772, 20), (1010, 30) }) f.Limb(new(x, 414), new(x + 5, 408 - l), 1.4, 1.1, d); f.Ellipse(new(210, 412), 28, 28, d); f.Ellipse(new(870, 416), 34, 26, d); f.Rim(0, -1, C("27312F")); c.Blit(f, 0, 0); return c;
    }
}

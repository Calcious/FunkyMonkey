using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rust;
namespace EnvironmentForge;

/// <summary>Echo Nest: Kurt Crowbain's loft. Rain comes in through the skylight, the television has nothing to say, the amplifier hums.</summary>
public static class RustLounge
{
    const double GX = 11.4, Sill = 3.0, Eave = 6.3, Peak = 8.95, Half = 4.2;   // gable window
    static double RoofY(double x) => 10.55 - Math.Abs(x - 11.4) * .335;        // underside of the rafters
    const double Leak = 17.15;

    public static Location Build(string root)
    {
        var L = new Location(root, "crow_lounge", "Echo Nest", 24); PixelCanvas sky = Sky(L), far = Far(L), mid = Roofs(L), near = Near(L);
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Floor(Behind(12, (sky, .92), (far, .7), (mid, .4), (near, 0)), Ramp("0B0C0C 15130F 221C16 33291F 4A3C2C 6E5C44 958260"), 15, -.05, 1.1, true, pool: x => .3 * Math.Exp(-Math.Pow((x - X(Leak)) / 70.0, 2)) + .12 * Math.Exp(-Math.Pow((x - X(8.2)) / 60.0, 2)))); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("lightning.png", Lightning()); L.Prop("lightning", "lightning.png", 11.6, 4.2, -92, 32, 9, parallax: .85);
        L.Save("rain_out.png", Neon.Rain(256, 210, 70, 8, 16, .24, 13, C("B4BFBC"), 110)); L.Prop("rain_out_0", "rain_out.png", 8.4, Sill, -45, 8, 13, parallax: .1); L.Prop("rain_out_1", "rain_out.png", 15.6, Sill, -45, 8, 14, parallax: .1);
        L.Save("skylight_shaft.png", ShaftSprite(128, 268, 34, 96, .02, 0, C("AEBBB0"), 70, 9)); L.Prop("skylight_shaft", "skylight_shaft.png", Leak, 0, -16); L.Save("rain_leak.png", Neon.Rain(72, 272, 34, 8, 18, .03, 23, C("C6CEC4"), 140)); L.Prop("rain_leak", "rain_leak.png", Leak, 0, -14, 8, 14);
        L.Save("splash.png", Splash()); L.Prop("splash", "splash.png", Leak, 0, -4, 8, 13); L.Save("rings.png", Rings(150, 26, 16, 5, 150)); L.Prop("rings_leak", "rings.png", Leak, -.94, -4, 12, 12);
        L.Save("arena_gate.png", Gate()); L.Save("arena_gate_idle.png", Gate(true)); L.Prop("arena_gate", "arena_gate.png", 21, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "arena_gate_idle.png");
        L.Save("nest.png", Nest()); L.Prop("nest", "nest.png", 2.75, 0, -24); L.Save("bulb.png", Bulb()); L.Prop("bulb", "bulb.png", 2.75, 7.75, -26, 24, 9, "top-center");
        L.Save("drums.png", Drums()); L.Prop("drums", "drums.png", 6.35, 0, -24); L.Save("instruments.png", Instruments()); L.Prop("instruments", "instruments.png", 9.75, 0, -25);
        L.Save("amp.png", Hum()); L.Prop("amp", "amp.png", 12.9, 0, -24, 8, 16); L.Save("television.png", Television()); L.Prop("television", "television.png", 15.25, 0, -23, 12, 12);
        L.Save("tube_lamp.png", TubeLamp(22, 92, 1, 74)); L.Prop("tube_lamp_a", "tube_lamp.png", 17.35, 7.0, -13, 16, 9, "top-center"); L.Save("tube_lamp_low.png", TubeLamp(14, 70, 2, 60)); L.Prop("tube_lamp_b", "tube_lamp_low.png", 5.85, 7.5, -26, 16, 8, "top-center");
        L.Save("crow.png", Perch(4, C("7B8880"))); L.Prop("crow_a", "crow.png", 9.2, 3.12, -30, 24, 4); L.Save("feather.png", Feather(64, 200, 2)); L.Prop("feather", "feather.png", 13.6, 2.4, -15, 32, 6);
        L.Save("drip.png", Drip(168)); L.Prop("drip_a", "drip.png", 7.95, 0, -14, 20, 12); L.Save("dust.png", Dust(224, 160, 22, 3, C("DAD9BE"))); L.Prop("dust", "dust.png", 11.4, 2.0, -15, 24, 4);
        L.Save("edge_wall.png", Edge(11)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", 24.5, -2.5, 20, flip: true);
        var (a, b, c) = Deck(1); L.Slices("shelf", a, b, c); L.Platform("floor", 0, 0, 24, null); L.Platform("catwalk", 8, 2.5, 6, "shelf"); L.Save("shelf_posts.png", Posts()); L.Prop("shelf_posts", "shelf_posts.png", 11, 0, -12);
        L.Doc.spawns = new() { ["player"] = new(2, 0), ["gate"] = new(21, 0), ["gateTrigger"] = new(19.6, 0), ["exit"] = new(.6, 0) };
        L.Light(11.4, 5.4, "#A3B0AC", 8, .45); L.Light(2.75, 4.6, "#E0B070", 4.5, .55); L.Light(17.35, 5.6, "#C9D69A", 4.5, .5); L.Light(5.85, 6.2, "#C9D69A", 3.5, .35); L.Light(15.25, 2.0, "#A9C4B4", 3, .45); L.Light(21, 4.4, "#C9D69A", 3, .35);
        L.WriteJson(); return L;
    }

    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.92); var m = Ramp("1E2A30 2A383E 3A4A4F 4F6062 6A7873 88917F AAA98A C8BE98"); c.Shade(0, 0, c.Width, 415, (x, y) => Cloud(m, x, y, Y(4.0), .82, .16, .8, 33)); return c;
    }

    static PixelCanvas Far(Location L)
    {
        var c = L.NewLayer(.7); int w = c.Width, hz = Y(4.15); var sea = Ramp("1F2C32 2B3B41 3C4E52 55676A 7E8A7E A8A88C"); c.Shade(0, hz, w, 415, (x, y) => Pick(sea, .72 - (y - hz) / 60.0 + (Noise(x / 11.0, y / 1.4, 4) - .5) * .4, x, y, .6));
        for (int x = 0; x < w; x++) { double h = 6 + Noise(x / 60.0, 1, 7) * 26 + Noise(x / 9.0, 2, 7) * 3 - Math.Exp(-Math.Pow((x - 380) / 90.0, 2)) * 26; for (int y = hz - (int)h; y < hz + 3; y++) if (h > 0) c.Set(x, y, C((y + x) % 2 == 0 && y > hz - 4 ? "56656A" : "42525A")); } return c;
    }

    /// <summary>Wet roofs of a harbour town: chimneys, aerials, a few people still awake.</summary>
    static PixelCanvas Roofs(Location L)
    {
        var c = L.NewLayer(.4); int w = c.Width; for (int row = 0; row < 2; row++)
        {
            var m = row == 0 ? Ramp("233038 2C3A41 3A4A50 55666A") : Ramp("141C20 1B262B 27343A 40504F"); int x = -30 + row * 14, i = 0; while (x < w)
            {
                int bw = 56 + (int)(Hash(i, row, 21) * 40), top = Y(4.35 - row * .75 + Hash(i, row, 22) * .75), rh = 18 + (int)(Hash(i, row, 23) * 14); double mx = x + bw / 2.0; int x0 = x;
                c.Shade(x, top + rh, x + bw - 1, 415, (a, b) => { int gx = (a - x0 - 8) % 16, gy = (b - top - rh - 8) % 20; bool win = a - x0 > 7 && a - x0 < bw - 8 && gx is >= 0 and < 7 && gy is >= 0 and < 9; if (win) { double h = Hash((a - x0) / 16 + i * 9, (b - top - rh) / 20, 24 + row); return h > .84 ? (gx == 3 || gy == 4 ? m[0] : C(row == 0 ? "A8925E" : "C2A05C")) : m[0]; } return a == x0 ? m[2] : m[1]; });
                c.Poly(new Pt[] { new(x - 5, top + rh + 2), new(mx, top), new(x + bw + 5, top + rh + 2) }, (a, b) => a < mx ? ((a + b) % 7 == 0 ? m[1] : m[2]) : (b % 4 == 0 ? m[0] : m[1])); c.Line(new(x - 5, top + rh + 1), new(mx, top), m[3]); int ch = (int)(mx + bw * .2); c.Rect(ch, top - 6, 8, 20, m[1]); c.Rect(ch - 1, top - 7, 10, 2, m[3]); if (i % 2 == 0) { int ax = (int)mx - 12; c.Rect(ax, top - 18, 1, 26, m[0]); for (int k = 0; k < 3; k++) c.Rect(ax - 6 + k, top - 17 + k * 4, 13 - k * 2, 1, m[0]); } x += bw - 6; i++;
            }
        }
        return c;
    }

    static bool InWin(int x, int y) { double u = Math.Abs(x + .5 - X(GX)) / 32.0; if (u >= Half || y >= Y(Sill)) return false; return (y + .5) >= (Location.Top - (Peak - u * (Peak - Eave) / Half)) * 32; }
    static bool InSky(int x, int y) { double wx = x / 32.0 - 1, wy = Location.Top - y / 32.0, r = RoofY(wx); double jag = Noise(x / 5.0, y / 5.0, 63) * .3; return wx > Leak - 1.25 + jag && wx < Leak + 1.15 - jag && wy > r + .1 && wy < r + 1.2; }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width; var plank = Ramp("0B0E0F 14191A 1F2625 2C3532 3D4740 566054 737A68");
        // Gable of grey boards; paint has come off in sheets
        c.Shade(0, 0, w, Y(0), (x, y) =>
        {
            int k = x / 14, a = x % 14; double t = .42 + (Hash(k, 1, 5) - .5) * .14 + (Noise(x / 1.7, y / 34.0, 6 + k) - .5) * .2 + (Fbm(x / 50.0, y / 40.0, 7, 3) - .5) * .4 + Damp(x, y, 8) * .4; if (a == 0) return plank[0]; if (a == 1) t += .1; int joint = (int)(Hash(k, 2, 5) * 120); if ((y + joint) % 150 == 0) return plank[0]; if (a is 4 or 10 && (y + joint) % 150 is 4 or 146) return plank[1];
            double paint = Fbm(x / 26.0, y / 38.0, 9, 4); if (paint > .55) return Pick(Denim, t * .85 + (paint < .565 ? .22 : 0), x, y, .4); return Pick(plank, t, x, y, .4);
        });
        // Daylight squeezing between the boards, high above the lane
        for (int k = 0; k < w / 14; k++) if (Hash(k, 3, 5) > .72) { int y0 = Y(8.6) + (int)(Hash(k, 4, 5) * 90), l = 14 + (int)(Hash(k, 5, 5) * 34); for (int y = y0; y < y0 + l && y < Y(5.2); y++) c.Set(k * 14, y, C("8A968A").WithAlpha((byte)(200 * Math.Sin((y - y0) / (double)l * Math.PI)))); }
        Glow(c, X(GX), Y(5.6), 250, 190, C("8D9C98"), .42, 1); Glow(c, X(2.75), Y(5.3), 150, 130, C("D89E58"), .5, 1); Glow(c, X(Leak), Y(6.0), 110, 150, C("A9B88C"), .5, 1); Glow(c, X(5.85), Y(6.4), 90, 80, C("A9B88C"), .35, 1); Glow(c, X(15.25), Y(1.5), 100, 80, C("7FA092"), .5, 1);
        // Gable window
        int wx0 = X(GX - Half), wx1 = X(GX + Half), wy0 = Y(Peak), wy1 = Y(Sill); for (int y = wy0 - 14; y < wy1 + 2; y++) for (int x = wx0 - 12; x < wx1 + 12; x++) { if (InWin(x, y)) { c.Erase(x, y); continue; } bool N(int g) => InWin(x - g, y) || InWin(x + g, y) || InWin(x, y + g) || InWin(x - g, y + g) || InWin(x + g, y + g) || InWin(x, y - g); if (N(1)) Put(c, x, y, Wood[0]); else if (N(3)) Put(c, x, y, Wood[5]); else if (N(8)) Put(c, x, y, Pick(Wood, .5 + (Noise(x / 7.0, y / 7.0, 10) - .5) * .3, x, y)); else if (N(9)) Put(c, x, y, Wood[0]); }
        Glass(c, wx0 + 1, wy0, wx1, wy1, 33, 31, 41, InWin, .16, .05); foreach (double o in new[] { -2.1, 0, 2.1 }) { int x = X(GX + o); for (int y = wy0; y < wy1; y++) for (int i = -3; i < 3; i++) if (InWin(x + i, y)) Put(c, x + i, y, i == -3 ? Wood[5] : i == 2 ? Wood[0] : Wood[3]); }
        c.Rect(wx0 - 14, wy1, wx1 - wx0 + 28, 7, Wood[4]); c.Rect(wx0 - 14, wy1, wx1 - wx0 + 28, 1, Wood[6]); c.Rect(wx0 - 14, wy1 + 6, wx1 - wx0 + 28, 2, Wood[0]);
        // Roof: slats, rafters following the slope, the torn skylight
        for (int x = 0; x < w; x++) { double r = RoofY(x / 32.0 - 1); int ry = Y(r); for (int y = 0; y < ry; y++) { if (InSky(x, y)) { c.Erase(x, y); continue; } int d = ry - y; Put(c, x, y, d < 13 ? (d == 1 ? Wood[0] : d == 12 ? Wood[5] : Pick(Wood, .4 + (Noise(x / 16.0, d / 2.0, 12) - .5) * .4, x, y)) : (d + 500) % 12 == 0 ? Soot : Pick(plank, .2 + (Hash((d + 500) / 12, x / 90, 4) - .5) * .12, x, y)); } }
        for (int y = 0; y < Y(6); y++) for (int x = X(Leak - 1.6); x < X(Leak + 1.6); x++) if (!InSky(x, y)) { if (InSky(x + 2, y) || InSky(x - 2, y) || InSky(x, y - 2) || InSky(x, y + 2)) Put(c, x, y, Wood[5]); }
        foreach (double p in new[] { 5.05, 17.95 + .75 }) { int x = X(p); for (int y = Y(RoofY(p)) + 1; y < Y(0); y++) for (int i = 0; i < 14; i++) Put(c, x + i, y, i == 0 ? Wood[5] : i == 13 ? Wood[0] : Pick(Wood, .42 - i * .012 + (Noise(i / 2.0, y / 34.0, 14) - .5) * .3, x + i, y)); foreach (int s in new[] { -1, 1 }) { Pt a = new(x + 7, Y(RoofY(p) - 1.7)), b = new(x + 7 + s * 44, Y(RoofY(p + s * 1.4)) + 3); c.Limb(a, b, 4, 4, (t, k) => k * s < -.6 ? Wood[4] : k * s > .6 ? Wood[0] : Wood[2]); } }
        // Dado, skirting, damp
        c.Rect(0, Y(1.55), w, 4, Wood[3]); c.Rect(0, Y(1.55), w, 1, Wood[5]); c.Rect(0, Y(1.55) + 4, w, 2, Wood[0]); c.Rect(0, Y(.24), w, 8, Wood[2]); c.Rect(0, Y(.24), w, 1, Wood[4]);
        RustHaven.Poster(c, X(.35), Y(5.3), 0, .8); RustHaven.Poster(c, X(4.0), Y(4.9), 1, .7); RustHaven.Poster(c, X(15.95) - 6, Y(4.6), 2, .62); Tally(c, X(18.9), Y(4.4));
        Neon.Calm(c, 3.0, 1.2, .62, Murk); return c;
    }

    /// <summary>Pencil strokes on the wall: he counts something, nobody knows what.</summary>
    static void Tally(PixelCanvas c, int x, int y) { for (int r = 0; r < 3; r++) for (int g = 0; g < 2 - r / 2; g++) { for (int k = 0; k < 4; k++) c.Line(new(x + g * 14 + k * 2, y + r * 11), new(x + g * 14 + k * 2 + 1, y + 7 + r * 11), C("8A9484").WithAlpha(150)); c.Line(new(x + g * 14 - 1, y + 6 + r * 11), new(x + g * 14 + 8, y + 1 + r * 11), C("8A9484").WithAlpha(150)); } }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var d = C("070909"); var f = new PixelCanvas(w, Location.H); for (int x = 0; x < w; x++) { f.Rect(x, 0, 1, 34 + (int)(Noise(x / 60.0, 1, 5) * 6), d); double r = 7 + Noise(x / 24.0, 1, 9) * 9; f.Rect(x, 416 - (int)r, 1, 30, d); }
        for (int x = 0; x < w; x++) { double t = x / (double)w; foreach (var (n, s) in new[] { (2.0, 30.0), (3.0, 18.0) }) f.Rect(x, 38 + (int)(Math.Abs(Math.Sin(t * n * Math.PI)) * s), 1, 2, d); }
        // Coiled leads and a guitar neck lean into the bottom of the picture
        foreach (double x in new[] { 150.0, 640 }) for (int k = 0; k < 3; k++) for (int j = 0; j < 60; j++) { double a = j * Tau / 60; f.Rect((int)(x + Math.Cos(a) * (26 - k * 5)), (int)(406 + Math.Sin(a) * (10 - k * 2)), 2, 2, d); } f.Limb(new(430, 416), new(462, 378), 3, 2.4, d); f.Limb(new(462, 378), new(468, 370), 4.5, 3.4, d); f.Rim(0, -1, C("262C26")); c.Blit(f, 0, 0); return c;
    }

    static PixelCanvas Lightning() => PixelCanvas.Strip(Frames(32, 224, 176, (c, i, _) =>
    {
        double k = i switch { 3 => .55, 4 => 1, 5 => .4, 6 => .75, 7 => .45, 8 => .25, 9 => .12, _ => 0 }; if (k == 0) return; var seg = new List<(Pt, Pt)>(); Pt p = new(150, 0); for (int s = 0; s < 14; s++) { Pt q = new(p.X + (Hash(s, 5, 1) - .56) * 30, p.Y + 8 + Hash(s, 5, 2) * 9); seg.Add((p, q)); if (Hash(s, 5, 3) > .6) { Pt b = p; double d = Hash(s, 5, 4) < .5 ? -1 : 1; for (int j = 0; j < 4; j++) { Pt e = b + new Pt(d * (4 + Hash(s, j, 5) * 9), 5 + Hash(j, s, 5) * 7); seg.Add((b, e)); b = e; } } p = q; }
        Halo(c, 140, 30, 110, C("A9B9B4"), (int)(120 * k), 6); if (i > 3) Neon.Tube(c, seg, k > .5 ? 1.2 : .7, Rgba.Lerp(C("7C8E8E"), C("F6F3DC"), k), Rgba.Lerp(C("66787A"), C("C4CFC0"), k), C("93A6A2"), 9 * k, (int)(110 * k));
    }));

    static PixelCanvas Splash() => PixelCanvas.Strip(Frames(8, 84, 10, (c, i, _) => { for (int j = 0; j < 14; j++) { int a = Neon.Wrap(i - (int)(Hash(j, 1, 6) * 8), 8), x = 6 + (int)(Hash(j, 2, 6) * 72); var q = C("C6CEC4").WithAlpha((byte)(a == 0 ? 170 : 110)); if (a == 0) c.Rect(x, 8, 1, 2, q); else if (a < 4) { c.Set(x - a, 9 - Math.Min(3, a + 1), q); c.Set(x + a, 9 - Math.Min(3, a + 1), q); if (a < 3) c.Set(x, 6 - a, q); } } }));

    static PixelCanvas Bulb() => PixelCanvas.Strip(Frames(24, 120, 118, (c, i, t) =>
    {
        double s = Math.Sin(t * Tau), k = i is 7 or 9 ? .45 : i == 8 ? .15 : i == 16 ? .7 : 1; Pt top = new(60, 0), b = new(60 + s * 5, 50); c.Line(top, b, Iron[2]); Halo(c, b.X, b.Y + 10, 58, C("DDA45A"), (int)(86 * k), 5); c.Rect((int)b.X - 2, (int)b.Y, 5, 5, Iron[3]); c.Rect((int)b.X - 2, (int)b.Y, 5, 1, Iron[5]); c.Ellipse(new(b.X + .5, b.Y + 9), 4, 5, (u, v) => u * u + v * v < .4 ? Rgba.Lerp(C("7A5230"), C("FFF0C4"), k) : Rgba.Lerp(C("4A3626"), C("ECBE74"), k));
    }));

    /// <summary>His bed: cables, twigs and old strings woven into a nest, with a flannel blanket.</summary>
    static PixelCanvas Nest()
    {
        var c = new PixelCanvas(140, 64); string[] cols = { "2E251C", "463827", "1F2627", "62503A", "303A3B", "6B361C", "3A3022" };
        void Twigs(int n, int seed, double a0, double a1, double cy, double ry, double inner, double dim) { for (int k = 0; k < n; k++) { double a = a0 + Hash(k, 1, seed) * (a1 - a0), r = inner + Hash(k, 2, seed) * (1.08 - inner); Pt p = new(70 + Math.Cos(a) * 60 * r, cy + Math.Sin(a) * ry * r), d = new Pt(-Math.Sin(a) * 60, Math.Cos(a) * ry) * ((.14 + Hash(k, 3, seed) * .2) * (Hash(k, 4, seed) < .5 ? -1 : 1)), q = p + d + new Pt(0, (Hash(k, 5, seed) - .62) * 9); if (q.Y > 61 || p.Y > 61) continue; var col = Rgba.Lerp(C(cols[(int)(Hash(k, 6, seed) * 7)]), Soot, dim); Pt m = (p + q) * .5 + new Pt(0, 2); c.Line(p + new Pt(0, 1), m + new Pt(0, 1), Rgba.Lerp(col, Soot, .6)); c.Line(p, m, col); c.Line(m, q, col); if (k % 7 == 0) c.Line(p, m, Rgba.Lerp(C("86704F"), Soot, dim)); } }
        c.Ellipse(new(70, 40), 60, 21, C("14110E")); Twigs(120, 5, Math.PI, Tau, 38, 20, .8, .3);
        // Pillow and blanket sink into the hollow
        c.Poly(PixelCanvas.Smooth(new Pt[] { new(20, 23), new(32, 14), new(50, 13), new(56, 21), new(50, 34), new(26, 36) }), (x, y) => { double t = .72 - (y - 13) * .02 - Math.Abs(x - 38) * .006; return (x + y / 2) % 7 == 0 ? C("5B6660") : Pick(Ramp("4A4A40 6E6C5C 928E78 B0AA90"), t, x, y, .3); });
        c.Poly(PixelCanvas.Smooth(new Pt[] { new(46, 26), new(56, 17), new(78, 15), new(98, 18), new(116, 26), new(118, 42), new(60, 46), new(44, 40) }), (x, y) => { int a = (x + y / 3) / 6, b = (y - x / 6 + 60) / 6; bool u = a % 2 == 0, v = b % 2 == 0; double sh = Math.Sin(x * .19 + y * .12) * .12 - (y - 15) * .007; return Pick(Flannel, (u && v ? .2 : u || v ? .48 : .76) + sh, x, y, .2); });
        Twigs(260, 3, -.12, Math.PI + .12, 37, 22, .74, 0);
        foreach (var (x, y, a) in new[] { (16.0, 27.0, -60.0), (126, 26, 52), (108, 40, 24) }) { Pt P(double u, double v) => new Pt(x, y) + new Pt(u, v).Rotate(a); c.Poly(new[] { P(-8, 0), P(0, -2.6), P(9, 0), P(0, 2.4) }, C("121617")); c.Line(P(-9, 0), P(8, 0), C("6A766E")); } c.Outline(Soot); return c;
    }

    static PixelCanvas Drums()
    {
        var c = new PixelCanvas(92, 86); void Drum(double x, double y, double rx, double ry, double d, double tone) { c.Ellipse(new(x + d, y), rx, ry, Pick(Flannel, .4 * tone, 0, 0, 0)); c.Rect((int)x, (int)(y - ry), (int)d, (int)(ry * 2), Pick(Flannel, .5 * tone, 0, 0, 0)); c.Ellipse(new(x, y), rx, ry, Iron[4]); c.Ellipse(new(x, y), rx - 2, ry - 2, (u, v) => Pick(Ramp("3A382F 5A574A 7C7864 98937C"), tone * .8 - u * .15 - v * .25, (int)(u * 20), (int)(v * 20), .3)); }
        Drum(40, 58, 23, 23, 8, .9); c.Poly(new Pt[] { new(36, 48), new(48, 54), new(44, 60), new(52, 68), new(38, 72), new(41, 62), new(30, 60) }, Soot); c.Line(new(36, 48), new(48, 54), C("98937C"));   // torn front skin
        foreach (int s in new[] { -1, 1 }) c.Limb(new(40 + s * 20, 68), new(40 + s * 27, 84), 1, 1, Iron[4]); c.Rect(36, 28, 2, 10, Iron[4]); c.Ellipse(new(32, 27), 13, 6, Iron[4]); c.Rect(19, 27, 26, 9, Flannel[2]); c.Ellipse(new(32, 36), 13, 4, Flannel[2]); c.Ellipse(new(32, 26), 11.5, 4.4, C("7C7864")); c.Limb(new(78, 84), new(74, 20), 1, 1, Iron[3]); c.Limb(new(78, 70), new(70, 85), .8, .8, Iron[3]); c.Limb(new(78, 70), new(88, 85), .8, .8, Iron[3]); c.Limb(new(58, 26), new(90, 12), 1.6, 1.6, (t, s) => s < 0 ? C("A8894E") : C("5E4A2C")); c.Rect(73, 14, 3, 6, Iron[4]);
        c.Limb(new(12, 84), new(6, 62), 1, .7, Wood[5]); c.Outline(Soot); return Dim(c, .2);
    }
    internal static PixelCanvas Dim(PixelCanvas c, double k) { for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A == 255) c.Px[i] = Rgba.Lerp(c.Px[i], Murk, k); return c; }

    static PixelCanvas Instruments()
    {
        var c = new PixelCanvas(116, 88);
        // Cello, tilted against the wall
        Pt O(double u, double v) => new Pt(30, 50) + new Pt(u, v).Rotate(9); c.Limb(O(0, -14), O(0, -44), 2, 1.6, Wood[1]); c.Ellipse(O(0, -46), 3.6, 3.4, Wood[2]); c.Poly(PixelCanvas.Smooth(new[] { O(0, -18), O(12, -14), O(11, -3), O(8, 4), O(16, 16), O(14, 28), O(0, 32), O(-14, 28), O(-16, 16), O(-8, 4), O(-11, -3), O(-12, -14) }), (x, y) => Pick(Red, .56 - (x - 24) * .012 + (Noise(x / 2.0, y / 9.0, 4) - .5) * .2, x, y, .4)); foreach (int s in new[] { -1, 1 }) c.Line(O(s * 5, 2), O(s * 6, 11), Soot); c.Line(O(0, -40), O(0, 22), C("A9A58C")); c.Line(O(2, -40), O(2, 22), C("6C6A5A")); c.Rect((int)O(-4, 12).X, (int)O(0, 12).Y, 9, 2, Wood[5]); c.Line(O(0, 32), O(0, 37), Iron[4]);
        // Two guitars that have seen better years, one with a hole through it
        void Guitar(double x, double a, Rgba[] m, bool hole) { Pt P(double u, double v) => new Pt(x, 62) + new Pt(u, v).Rotate(a); c.Limb(P(0, -10), P(0, -44), 1.8, 1.6, Wood[3]); c.Poly(new[] { P(-3, -53), P(3, -51), P(3, -43), P(-3, -43) }, m[1]); for (int k = 0; k < 6; k++) c.Line(P(-1, -14 - k * 5), P(1, -14 - k * 5), C("767A6A")); c.Poly(PixelCanvas.Smooth(new[] { P(-12, -15), P(-4, -9), P(4, -11), P(11, -14), P(10, -2), P(14, 10), P(8, 21), P(-9, 21), P(-14, 9), P(-9, -3) }), (px, py) => Pick(m, .62 - (px - x) * .016, px, py, .4)); c.Poly(new[] { P(1, -6), P(8, -4), P(10, 12), P(2, 14) }, C("A29C82")); foreach (int k in new[] { 0, 7 }) c.Line(P(-5, k), P(4, k), Soot); c.Line(P(0, -44), P(0, 12), C("8E9080")); if (hole) { c.Ellipse(P(-6, 12), 4, 3, Soot); c.Line(P(-9, 8), P(-13, 3), Soot); } }
        Guitar(66, -8, Denim, true); Guitar(96, 12, Moss, false); c.Outline(Soot); return Dim(c, .16);
    }

    static PixelCanvas Hum() => PixelCanvas.Strip(Frames(8, 76, 82, (c, i, t) =>
    {
        double push = .5 + .5 * Math.Sin(t * Tau * 2); Amp(c, 6, 26, 62, 54, 7, new[] { 11.0, 11 }, false, 0, 1); Cone(c, 24, 43, 10, Iron, Wood[5], push * 3); Amp(c, 9, 8, 56, 18, 8, new double[0], true, .75 + .25 * push, 1); c.Rect(48, 14, 9, 4, C("6E6A40")); c.Line(new(52, 17), new(50 + push * 5, 14), Soot);
        foreach (int s in new[] { 0, 1 }) if ((i + s) % 4 < 2) for (int k = 0; k < 3; k++) c.Set(4 - k % 2 + s * 66, 38 + k * 6 + s, C("8A9484").WithAlpha(120)); c.Outline(Soot);
    }));

    /// <summary>Old set on a milk crate, showing snow. A vulture-shaped ghost sits in the picture for two frames.</summary>
    static PixelCanvas Television() => PixelCanvas.Strip(Frames(12, 84, 84, (c, i, t) =>
    {
        Crate(c, 18, 56, 48, 26, 12, .36, false); Box(c, 13, 20, 58, 37, Ramp("0D100F 1B1F1C 2B302B 474D43"), 2); c.Rect(17, 24, 38, 28, Soot); for (int y = 0; y < 26; y++) for (int x = 0; x < 36; x++) { if ((x is 0 or 35) && (y is 0 or 25)) continue; double n = Hash(x / 2, y + i * 31, 5), v = .22 + n * .5 + (Neon.Wrap(y - i * 3, 26) < 5 ? .2 : 0); double u = x - 18, h = y - 12; if (i is 8 or 9 && (u * u / 26 + (h + 4) * (h + 4) / 16 < 1 || Math.Abs(u) < 4 + (h + 2) * .6 && h > -2)) v *= .35; c.Set(18 + x, 25 + y, Pick(Ramp("1C2624 384A44 5F766A 91A692 C6D0B4"), v, x, y, .3)); }
        foreach (int k in new[] { 0, 1 }) c.Ellipse(new(63, 30 + k * 10), 3, 3, Iron[4]); for (int k = 0; k < 4; k++) c.Rect(59, 46 + k * 2, 9, 1, Soot); c.Line(new(40, 20), new(26, 3), Iron[5]); c.Line(new(42, 20), new(60, 6), Iron[5]); c.Rect(35, 18, 12, 3, Iron[2]); c.Outline(Soot); Halo(c, 36, 40, 42, C("9DB8A4"), 44 + (i % 3) * 8, 4);
    }));

    static PixelCanvas Posts()
    {
        var c = new PixelCanvas(192, 74); foreach (int x in new[] { 3, 178 }) { c.Shade(x, 0, x + 10, 73, (a, b) => a == x ? Wood[4] : a == x + 10 ? Wood[0] : Pick(Wood, .34 + (Noise(a / 2.0, b / 14.0, 3) - .5) * .3, a, b)); } foreach (int s in new[] { 0, 1 }) c.Limb(new(s == 0 ? 12 : 180, 26), new(s == 0 ? 34 : 158, 2), 2.4, 2.4, Wood[2]); return c;
    }

    // ---------- the garage door ----------
    /// <summary>Rusty roller door. It is hauled up in jerks, sinks back, hangs, then slams into its box and shakes the frame.</summary>
    static PixelCanvas Gate(bool idle = false) => PixelCanvas.Strip(Frames(idle ? 8 : 12, 128, 192, (c, i, t) =>
    {
        double loop = idle ? t : i / 8.0 % 1; if (idle) i = 11; const int g = 192, l = 16, r = 112, top = 48; int[] lift = { 0, 5, 3, 24, 20, 52, 49, 82, 77, 144, 130, 136 }; int up = lift[i], shake = i == 9 ? -2 : i == 10 ? 1 : 0; bool open = i >= 9; double lit = i switch { 0 => .15, 1 => .9, 2 => .3, _ => 1 };
        // Outside: wet yard, the warehouse in the rain, one light left on for you
        if (up > 0) c.Shade(l, Math.Max(top, g - up), r - 1, g - 1, (x, y) =>
        {
            double u = (x + .5 - 64) / 48, v = (y - 150) / 90.0; if (y > 160) { double z = (y - 160) / 32.0, ref0 = Math.Exp(-Math.Pow(u / (.16 + z * .5), 2)) * (.6 + .5 * Noise(x / 5.0, y / 1.4 + (int)(loop * 8), 5)); return Pick(Ramp("26332F 41504A 68786A 9AA684 D2D8A8 F2F0CC"), .22 + ref0 * .72 - z * .05, x, y, .6); }
            double roof = 104 + Math.Abs(x - 64) * .38; if (y > roof && Math.Abs(x - 64) < 40) { if (Math.Abs(x + .5 - 64) < 11 && y > 128) return Pick(Ramp("9AA684 D2D8A8 F2F0CC FAF8E0"), 1 - Math.Abs(u) * 2.2, x, y); if (y - roof < 2) return C("8A9684"); return (x + 300) % 7 == 0 ? C("2A3634") : y > 116 && y < 123 && Math.Abs(Math.Abs(x - 64) - 24) < 8 ? C("B9C08E") : C("37453F"); }
            double glow = Math.Exp(-(u * u * 2.4 + Math.Pow((y - 128) / 54.0, 2))); return Pick(Ramp("4E5E5C 6B7B74 8C9A8A B0B89C D2D4AE EEEBCA"), .16 + glow * .8 + (Fbm(x / 22.0, y / 9.0, 6, 3) - .5) * .35, x, y, .8);
        });
        if (up > 20) for (int k = 0; k < 26; k++) { int x = l + 2 + (int)(Hash(k, 1, 8) * 92), y = (int)((Hash(k, 2, 8) + loop) % 1 * 150) + top - 10; for (int j = 0; j < 9; j++) if (y + j >= Math.Max(top, g - up) && y + j < g - 2 && x - j / 4 > l) c.Set(x - j / 4, y + j, C("F0F0DC").WithAlpha((byte)(k % 3 == 0 ? 150 : 90))); }
        // The door: ribbed sheets, one dirty window row, a wing somebody sprayed on it
        int bottom = g - up; c.Shade(l, top, r - 1, bottom - 1, (x, y) =>
        {
            int dy = y + up - top; if (y >= bottom - 5) return y == bottom - 5 ? Iron[5] : y == bottom - 1 ? Soot : ((x - l) / 6 + 40) % 2 == 0 ? C("7A6636") : Iron[1]; int row = dy % 24; if (row == 0) return Soot; if (row == 1) return Iron[5]; if (dy is > 26 and < 44 && (x - l) % 24 is > 3 and < 21) { int q = (x - l) / 24; double h = Hash(q, 1, 9); return h < .3 ? Soot : Pick(Ramp("26322C 45564A 7A8A6A B4C08A"), (.35 + lit * .3) - (dy - 26) * .012 + (Noise(x / 4.0, dy / 4.0, 9) - .5) * .4, x, y); }
            double rib = Math.Sin((row - 1) / 23.0 * Math.PI * 4) * .1, n = Fbm(x / 15.0, dy / 19.0, 10, 4) + Math.Max(0, (dy - 96) / 130.0), run = Noise(x / 2.0, dy / 60.0, 11); double wing = Wing(x - 64, dy - 92); if (wing > 0 && Noise(x / 2.0, dy / 2.0, 13) > .2) return Rgba.Lerp(Pick(Iron, .5 + rib, x, y), C("B9B294"), wing * .62); return n > .52 ? Pick(Red, .46 + rib + (n - .52) * 1.3 - run * .16, x, y, .6) : Pick(Iron, .5 + rib - run * .16, x, y, .5);
        });
        // Light leaks out under the edge and onto the frame
        void F(int x, int y, Rgba q) { if (c.Inside(x, y)) c.Px[y * 128 + x] = q; }
        for (int y = 34; y < g; y++) foreach (int s in new[] { 0, 1 }) for (int k = 0; k < l; k++) { int x = s == 0 ? k : 127 - k; double t0 = .42 + (k == 0 ? .2 : k == l - 1 ? -.3 : k == l - 4 ? -.24 : k == l - 5 ? .16 : 0) + Damp(x, y, 4) * .7 + ((y + 9) % 40 == 0 ? -.2 : 0); bool face = k > l - 5; double near = open || y > bottom ? Math.Max(0, (k - 2) / 14.0) * .5 : 0; F(x, y, Rgba.Lerp(face ? Pick(Red, t0 + .1, x, y, .4) : Pick(Wall, t0, x, y, .4), C("D2D8A8"), Step(near, x, y, 6) * .8)); }
        // Roller box
        for (int y = 14; y < top; y++) for (int x = 4; x < 124; x++) { int yy = y + shake; double cyl = Math.Sin((y - 14) / 33.0 * Math.PI), n = Fbm(x / 13.0, y / 9.0, 21, 3); double t0 = .16 + cyl * .44 - (x < 7 || x > 120 ? .1 : 0); F(x, yy, y is 14 ? Iron[5] : y == top - 1 ? Soot : (x - 4) % 30 == 0 ? Iron[0] : (x - 4) % 30 is 3 && y is 20 or 40 ? Iron[6] : n > .53 ? Pick(Red, t0 + .06, x, y, .5) : Pick(Iron, t0, x, y, .4)); }
        foreach (int x in new[] { 0, 116 }) for (int y = 10; y < 52; y++) for (int k = 0; k < 12; k++) F(x + k, y + shake, k == 0 || y == 10 ? Iron[5] : k == 11 || y == 51 ? Iron[0] : Iron[3]);
        // Caged lamp on top
        c.Rect(54, 10 + shake, 20, 4, Iron[3]); c.Ellipse(new(64, 9 + shake), 7, 7, (u, v) => v > .2 ? Rgba.Clear : Rgba.Lerp(Moss[1], C(u * u + v * v < .4 ? "FAF8DC" : "C9D69A"), lit)); foreach (int x in new[] { 58, 64, 69 }) c.Rect(x, 2 + shake, 1, 8, Iron[1]);
        // Hauling chain on the right: runs while the door moves, swings after the slam
        int sway = i switch { 9 => 3, 10 => -2, _ => 0 }; for (int y = 50; y < 176; y++) { int x = 119 + (int)Math.Round(sway * Math.Sin((y - 50) / 126.0 * Math.PI)); int k = (y + (idle ? 0 : up)) % 6; F(x, y, k < 4 ? Iron[6] : Iron[3]); F(x + 1, y, k is 0 or 3 ? Iron[4] : Iron[1]); }
        foreach (int x in new[] { 0, 112 }) { Box(c, x, g - 10, 16, 10, Wall, 4); c.Rect(x, g - 10, 16, 1, Wall[6]); }
        for (int y = Math.Max(top, bottom); y < g; y++) foreach (int x in new[] { l, r - 1 }) F(x, y, Red[1]);
        c.Outline(Soot);
        if (up is > 0 and < 12) for (int x = l + 2; x < r - 2; x++) for (int k = 0; k < 7; k++) if (PixelCanvas.Bayer(x, bottom - 6 - k) < .7 - k * .1) c.Set(x, bottom - 6 - k, C("D2D8A8").WithAlpha(70));
        // Rust flakes and dust knocked loose
        if (i is 1 or 3 or 5 or 7 or >= 9 && !idle) { int age = i switch { 9 => 0, 10 => 1, 11 => 2, _ => 0 }, n = i >= 9 ? 46 : 10; for (int k = 0; k < n; k++) { double x = 12 + Hash(k, i > 8 ? 9 : i, 31) * 104, y = 48 + Hash(k, 2, 31) * 24 + age * (16 + Hash(k, 3, 31) * 30); c.Rect((int)x, (int)y, k % 4 == 0 ? 2 : 1, k % 5 == 0 ? 2 : 1, k % 3 == 0 ? Red[5] : k % 3 == 1 ? Red[3] : Iron[5]); } if (i >= 9) for (int y = 44; y < 92; y++) for (int x = 4; x < 124; x++) { double k = (1 - Math.Abs(y - 54 - age * 9) / 22.0) * (.6 - age * .18) * (.4 + Noise(x / 9.0, y / 6.0, 40 + i)); if (k > PixelCanvas.Bayer(x, y)) c.Set(x, y, C("9AA18C").WithAlpha(90)); } }
        for (int y = 186; y < g; y++) for (int x = l + 1; x < r - 1; x++) if (up > 60 && y == 191) F(x, y, C("8A9684"));
    }));

    /// <summary>Sprayed vulture with open wings, 96x64, centre at (48, 34).</summary>
    static readonly PixelCanvas Mark = MakeMark();
    static PixelCanvas MakeMark()
    {
        var c = new PixelCanvas(96, 64); Pt P(int s, double x, double y) => new(48 + s * x, 34 + y); foreach (int s in new[] { -1, 1 }) { c.Poly(new[] { P(s, 0, -8), P(s, 6, -9), P(s, 20, -22), P(s, 45, -31), P(s, 40, -18), P(s, 44, -10), P(s, 33, -7), P(s, 35, 3), P(s, 24, 1), P(s, 23, 11), P(s, 13, 6), P(s, 8, 14), P(s, 0, 12) }, Bone); foreach (var (a, b) in new[] { (P(s, 14, -12), P(s, 39, -17)), (P(s, 12, -8), P(s, 32, -6)), (P(s, 9, -4), P(s, 23, 2)) }) { int n = 30; for (int k = 0; k <= n; k++) { Pt p = a + (b - a) * (k / (double)n); c.Erase((int)p.X, (int)p.Y); } } }
        c.Poly(new Pt[] { new(42, 44), new(54, 44), new(57, 60), new(48, 55), new(39, 60) }, Bone); c.Limb(new(48, 26), new(50, 14), 2.6, 2.2, Bone); c.Ellipse(new(51, 11), 4.4, 3.8, Bone); c.Poly(new Pt[] { new(54, 9), new(61, 12), new(58, 17), new(54, 14) }, Bone); foreach (int x in new[] { 20, 37, 60, 78 }) for (int y = 0; y < 14; y++) if (c.Get(x, 36).A > 0) c.Set(x, 36 + y, Bone); return c;
    }
    static double Wing(double x, double y) => Mark.Get((int)Math.Floor(x + 48), (int)Math.Floor(y + 34)).A > 0 ? 1 : 0;
}

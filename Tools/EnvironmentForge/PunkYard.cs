using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Punk;
namespace EnvironmentForge;

/// <summary>Junkyard Sanctuary: the way in to Punk Rat. Heaps of scrap under a toxic haze, islands of drum fire, a car on a crane that serves as his sharpening spot, and a crushed bus that hangs in the gateway.</summary>
public static class PunkYard
{
    const double W = 24, CarX = 16.0, CarY = 6.0;
    static double At(double x, double p) => x - 2 * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);

    public static Location Build(string root)
    {
        var L = new Location(root, "punk_yard", "Junkyard Sanctuary", W); PixelCanvas sky = PunkBack.Sky(L, .92, PunkBack.Night, 3.6, 12, .98), far = L.NewLayer(.7), mid = Heaps(L), near = Near(L);
        PunkBack.Skyline(far, Ramp("18302E 1F3A36 28463C 547050"), Ramp("0E1D20 13272A 1A3334 385A4C"), 4.6, 3.3, 8, C("E0C878"), .16); Crane(far, Px(6.5, .7), Y(3.4), 178, 1, C("13272A"), C("385A4C")); Glow(far, Px(12, .7), Y(3.0), 420, 90, C("B8D070"), .34);
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(12, (sky, .92), (far, .7), (mid, .4), (near, 0)), 3, 7, .1, Litter, Soil)); L.Layer("foreground", -.25, 50, PunkBack.Alley(L, C("5A6A40"), 9));
        L.Save("arena_gate.png", Gate(false)); L.Save("arena_gate_idle.png", Gate(true)); L.Prop("arena", "arena_gate.png", 21, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "arena_gate_idle.png");
        L.Save("wreck.png", Wreck()); L.Prop("wreck", "wreck.png", 9, 0, -12); L.Save("stack.png", Stack()); L.Prop("stack", "stack.png", 5, 0, -13); L.Save("scaffold.png", Scaffold(128, 196, 4, .8, 2)); L.Prop("scaffold", "scaffold.png", 2.6, 0, -14);
        L.Save("sheet_chains.png", Chains()); L.Prop("sheet_chains", "sheet_chains.png", 12, 3.6, -13); L.Save("hung_car.png", HungCar()); L.Prop("hung_car", "hung_car.png", CarX, CarY - 1.95, -13);
        L.Save("drum.png", Drum(3, .84)); L.Prop("drum_a", "drum.png", 1.7, 0, -15, 12, 11); L.Prop("drum_b", "drum.png", 17.75, 0, -15, 12, 10, flip: true); L.Prop("drum_far", "drum.png", At(12.2, .4), 1.2, -58, 12, 9, parallax: .4);
        L.Save("sparks.png", Sparks(70, 190, 12, 24, 5)); L.Prop("sparks_a", "sparks.png", 1.7, 1.6, -14, 24, 9); L.Prop("sparks_b", "sparks.png", 17.75, 1.6, -14, 24, 8, flip: true);
        L.Save("radio.png", Radio()); L.Prop("radio", "radio.png", 14.6, 0, -18, 24, 8.8); L.Save("bike.png", Bike()); L.Prop("bike", "bike.png", 12.4, 0, -19);
        L.Save("neon.png", Sign()); L.Prop("neon", "neon.png", 12.0, 9.35, -30, 32, 8, "top-center"); L.Save("whet.png", Whet()); L.Prop("whetstone", "whet.png", 14.9, CarY, -11, 32, 9);
        L.Save("steam.png", Steam(90, 140, 16, C("A8B890"), 56, 4)); L.Prop("steam_far", "steam.png", At(9.2, .4), 1.4, -57, 16, 6, parallax: .4); L.Prop("steam_near", "steam.png", 19.0, 0, -16, 16, 5, flip: true); L.Save("tail.png", TailHole(.8)); L.Prop("tail_hole", "tail.png", 16.0, 0, -19, 32, 12);
        L.Save("motes.png", Rust.Dust(224, 160, 18, 3, C("D8E0A0"))); L.Prop("motes", "motes.png", 9.5, 3.9, -11, 24, 4);
        L.Save("edge_wall.png", EdgePost(1)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(1, .95, Cars[0]); L.Slices("carroof", a, b, d); (a, b, d) = Deck(1, .95, Cars[1]); L.Slices("carroof_b", a, b, d); (a, b, d) = Deck(0); L.Slices("planks", a, b, d); (a, b, d) = Deck(2); L.Slices("sheet", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("wreck_roof", 7.5, 1.5, 3, "carroof"); L.Platform("stack_top", 3, 3.7, 4, "carroof_b"); L.Platform("scaffold_top", .6, 6.1, 4, "planks"); L.Platform("sheet_hung", 10.5, 3.8, 3, "sheet"); L.Platform("sharpening_spot", 14, CarY, 4, "carroof");
        L.Doc.spawns = new() { ["player"] = new(2, 0), ["gate"] = new(21, 0), ["gateTrigger"] = new(19.6, 0), ["exit"] = new(.6, 0) };
        L.Light(1.7, 1.8, "#EE9440", 5, .55); L.Light(17.75, 1.8, "#EE9440", 5, .5); L.Light(12, 8.4, "#00D870", 5, .4); L.Light(21, 4.6, "#F0E68C", 5, .45); L.Light(16, 6.8, "#C8E0A0", 4, .3); L.WriteJson(); return L;
    }

    /// <summary>Lattice crane with a magnet on a cable; foot at x, y. dir: which way the jib points.</summary>
    static void Crane(PixelCanvas c, int x, int foot, int h, int dir, Rgba q, Rgba rim)
    {
        var m = new[] { Rgba.Lerp(q, Ink, .3), q, q, rim }; Truss(c, x - 7, foot - h, 14, h, m, true); int len = 230; for (int k = 0; k < len; k++) { int a = x + dir * (k - 46), y = foot - h - 4 - (int)(Math.Max(0, k - 46) * .16); c.Rect(a, y, 1, 2, rim); c.Rect(a, y + 10 - Math.Max(0, k - 150) / 14, 1, 2, q); if (k % 14 < 2) c.Rect(a, y, 1, 10, q); } c.Line(new(x, foot - h - 34), new(x + dir * 170, foot - h - 24), q); c.Line(new(x, foot - h - 34), new(x - dir * 44, foot - h - 4), q); c.Limb(new(x, foot - h), new(x, foot - h - 34), 2, 1.4, q); c.Rect(x - dir * 46 - 10, foot - h - 4, 20, 20, q); c.Rect(x - 12, foot - h - 6, 20, 16, q); c.Rect(x - 9, foot - h - 3, 8, 7, C("C8B868"));
        int hx = x + dir * 150, hy = foot - h - 20; c.Rect(hx, hy, 1, 74, q); c.Poly(new Pt[] { new(hx - 15, hy + 80), new(hx - 9, hy + 72), new(hx + 9, hy + 72), new(hx + 15, hy + 80) }, q); for (int k = 0; k < 9; k++) c.Limb(new(hx - 12 + k * 3, hy + 82), new(hx - 15 + k * 4 + Hash(k, 1, 4) * 4, hy + 88 + Hash(k, 2, 4) * 14), 1.6, 1, q);
    }

    /// <summary>Middle distance: heaps of scrap with the haze behind them, piled cars, a wash of light on every ridge.</summary>
    static PixelCanvas Heaps(Location L)
    {
        var c = L.NewLayer(.4); int w = c.Width; double Ridge(double x, int s, double y, double a) => Y(y) - a * Math.Sin(x / 74.0 + s) - a * .6 * Math.Sin(x / 31.0 + s * 2) - Noise(x / 7.0, s, 5) * 12;
        Heap(c, 0, w, x => Ridge(x, 2, 4.2, 26), 4, .5, Ink); for (int x = 0; x < w; x++) for (int y = 0; y < 416; y++) { var p = c.Get(x, y); if (p.A > 0) { bool top = c.Get(x, y - 1).A == 0; Put(c, x, y, Rgba.Lerp(p, C("35564A"), top ? .8 : .52)); } }
        for (int k = 0; k < 4; k++) { var car = new PixelCanvas(130, 46); Car(car, 4, 4, 118, 40, Cars[k % 4], 20 + k, .62, .24, .72, 1.6); for (int i = 0; i < car.Px.Length; i++) if (car.Px[i].A > 0) car.Px[i] = Rgba.Lerp(car.Px[i], C("1C3630"), .4); c.Blit(car, Px(13.7, .4) + (int)(Hash(k, 3, 4) * 14) - k * 3, Y(1.2) - 36 * (k + 1), k % 2 == 1); }
        Heap(c, 0, w, x => Ridge(x, 5, 2.4, 17), 9, .5, Ink); c.Rim(0, -1, C("8AA468")); Glow(c, Px(12.2, .4), Y(2.6), 130, 90, Flame[4], .4); Neon.Calm(c, 4.0, 1.4, .62, Murk); return c;
    }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0);
        // left: a wall of pressed cars and sheet metal. right: brick of the first alley house around the gateway
        double Edge(int y) => X(3.1) + Math.Sin(y / 37.0) * 9 + (Hash(y / 26, 1, 4) - .5) * 26; c.Shade(0, 0, X(4.4), fy, (x, y) => { double e = Edge(y); if (x > e) return Rgba.Clear; int j = y / 26, b = y % 26; if (b == 0) return Ink; int i = (x + j * 23) / 62; if ((x + j * 23) % 62 == 0) return Ink; double fold = Noise(x / 15.0, y / 2.3 + Math.Sin(x * .11 + j) * 1.3, j * 5 + i), t = .3 + (x > e - 2 ? .3 : 0) + (b < 2 ? .2 : b > 23 ? -.16 : 0) + (fold - .5) * .75; if (fold < .2) return Ink; if (Hash(x / 9, y / 4, j + 40) > .955) return Tin[6]; double h = Hash(i, j, 6); return Pick(h < .3 ? Scrap : Cars[(int)(Hash(i, j, 9) * 4)], t, x, y, .4); });
        int bl = X(18.3); c.Shade(bl, 0, w, fy, (x, y) => { double e = bl + Math.Floor(Noise(y / 13.0, 2, 4) * 3) * 6 + Math.Max(0, (Y(8.4) - y) * .4); if (x < e) return Rgba.Clear; return Bricks(x, y, .5 + (x < e + 3 ? .24 : 0), 31, .34); });
        // corrugated fence along the yard, dented, with gaps that show the heaps
        int ft = Y(2.75); c.Shade(X(2.6), ft - 14, bl + 12, fy, (x, y) => { int i = (x + 900) / 58, a = (x + 900) % 58; double lean = (Hash(i, 1, 9) - .5) * 14, t = ft + lean + (a - 29) * (Hash(i, 2, 9) - .5) * .2; if (y < t || i == (X(11.9) + 900) / 58) return Rgba.Clear; if (a is 0 or 57) return Ink; return y < t + 1.5 ? Tin[6] : Sheet(x, y, .44 - (y - t) / 420.0, 20 + i, 7, Hash(i, 3, 9) * .3 + .4); }); for (int x = X(3); x < bl; x += 116) Pipe(c, new(x, ft - 20), new(x, fy), 2.2, .42, x);
        var p = new PixelCanvas(w, 416); CircleA(p, X(20.95), Y(7.95), 38, Purple, 4); Scrawl(p, X(3.4), Y(2.2), 70, 18, Toxic, 5, 1.5); Scrawl(p, X(8.0), Y(2.3), 60, 15, Straw, 8, 1.2); Scrawl(p, X(15.2), Y(2.1), 74, 17, Toxic, 12, 1.4); Paint(c, p, .85, .78);
        // concrete frame of the gateway
        int gl = X(18.75), gr = X(23.25), gt = Y(5.3); c.Shade(gl - 14, gt - 12, gr + 14, fy, (x, y) => Pick(Plaster, .42 + Rust.Damp(x, y, 15) * .8 + (x < gl - 12 ? .2 : x > gr + 11 ? -.16 : 0) + (y < gt - 10 ? .2 : 0), x, y, .5)); c.Rect(gl, gt + 4, gr - gl, fy - gt - 4, Ink); for (int k = 0; k < 12; k++) c.Poly(new Pt[] { new(gl + k * 13 - 4, gt + 3), new(gl + k * 13 + 3, gt - 4), new(gl + k * 13 + 9, gt - 4), new(gl + k * 13 + 2, gt + 3) }, Scrap[5]);
        foreach (var (x, y, ww, h, s) in new[] { (18.2, 4.2, 30, 40, 3), (23.35, 4.6, 32, 44, 5), (23.4, 2.9, 30, 42, 9) }) Poster(c, X(x), Y(y), ww, h, s * 11, .78);
        // cables over the yard, neon rack
        void Cable(double x0, double y0, double x1, double y1, double sag) { for (int x = X(x0); x <= X(x1); x++) { double u = (x - X(x0)) / (double)(X(x1) - X(x0)); int y = (int)(Y(y0) + (Y(y1) - Y(y0)) * u + 4 * u * (1 - u) * sag); Put(c, x, y, Tin[1]); Put(c, x, y + 1, Ink); } } Cable(2.6, 8.6, 18.9, 7.6, 34); Cable(2.4, 9.6, 19.2, 9.0, 20);
        Glow(c, X(1.7), Y(1.5), 120, 100, Flame[4], .5); Glow(c, X(17.75), Y(1.5), 120, 100, Flame[4], .5); Glow(c, X(21), Y(5), 120, 60, Straw, .28); Neon.Calm(c, 3.8, 1.2, .62, Murk); return c;
    }

    // ---------- things to climb ----------
    static PixelCanvas Wreck() { var c = new PixelCanvas(168, 50); Car(c, 4, 1, 160, 49, Cars[0], 6, .74, .22, .78, .7, true); return c; }
    static PixelCanvas Stack()
    {
        var c = new PixelCanvas(172, 120); Car(c, 12, 80, 150, 40, Cars[2], 3, .66, .22, .8, 2); Car(c, 4, 41, 156, 42, Cars[3], 9, .7, .2, .78, 2); Car(c, 12, 1, 150, 44, Cars[1], 14, .74, .1, .92, .7); foreach (int y in new[] { 44, 82 }) c.Rect(20, y, 130, 1, Ink); return c;
    }
    static PixelCanvas Chains() { var c = new PixelCanvas(110, 240); foreach (int x in new[] { 11, 98 }) Chain(c, x, 0, 236, new[] { Ink, Tin[3], Tin[4], Tin[6] }); return c; }
    /// <summary>A car on crane chains; deep scratches in the paint from the sword.</summary>
    static PixelCanvas HungCar()
    {
        var c = new PixelCanvas(200, 204); var m = new[] { Ink, Tin[3], Tin[4], Tin[6] }; int top = 204 - 62; foreach (var (x0, x1) in new[] { (100, 30), (100, 170) }) for (int k = 0; k < 40; k++) { double u = k / 40.0; Pt q = new(x0 + (x1 - x0) * u, 30 + (top - 24) * u); c.Ellipse(q, 2.2, 2.2, k % 2 == 0 ? Tin[6] : Tin[3]); } Chain(c, 100, 0, 32, m); c.Ellipse(new(100, 32), 5, 5, Tin[5]); c.Ellipse(new(100, 32), 2, 2, Ink);
        Car(c, 16, top, 168, 56, Cars[0], 17, .74, .12, .88, .6, true); for (int k = 0; k < 9; k++) c.Line(new(60 + k * 9, top + 14 + k % 3), new(66 + k * 9, top + 20 + k % 4), Rgba.Lerp(Ink, Straw, .6)); foreach (int x in new[] { 30, 168 }) { c.Rect(x, top - 4, 3, 40, Tin[4]); c.Rect(x, top - 4, 1, 40, Tin[6]); } return c;
    }
    /// <summary>His sharpening spot: whetstone, a can, and now and then a spark on the blade that leans there.</summary>
    static PixelCanvas Whet() => PixelCanvas.Strip(Frames(32, 52, 40, (c, i, t) =>
    {
        c.Limb(new(8, 37), new(40, 10), 1.6, 1.1, (a, s) => s > 0 ? Scrap[4] : Tin[6]); c.Limb(new(5, 39), new(11, 34), 2, 2, Tin[2]); c.Rect(22, 33, 20, 6, Plaster[4]); c.Rect(22, 33, 20, 1, Plaster[6]); c.Rect(27, 33, 9, 1, Straw); c.Rect(44, 29, 6, 10, Scrap[4]); c.Rect(44, 29, 6, 1, Tin[7]); c.Rect(44, 33, 6, 2, Straw); c.Outline(Ink); if (i is > 9 and < 14) { double u = (i - 10) / 3.0; int x = (int)(10 + u * 28), y = (int)(35 - u * 24); c.Rect(x - 2, y, 5, 1, C("FFFBE0")); c.Rect(x, y - 2, 1, 5, C("FFFBE0")); }
    }));

    // ---------- things around ----------
    static PixelCanvas Radio() => PixelCanvas.Strip(Frames(24, 64, 60, (c, i, t) =>
    {   // cracked radio on a crate: the dial hums, notes of static hop out on the beat
        c.Shade(10, 38, 53, 59, (x, y) => (x - 10) % 11 == 0 || y is 38 or 48 ? Wood[1] : Pick(Wood, .5 + (Noise(x / 9.0, y / 2.0, 3) - .5) * .4, x, y, .3)); c.Shade(14, 16, 49, 37, (x, y) => { int a = x - 14, b = y - 16; if (a is 0 or 35 && b is 0 or 21) return Rgba.Clear; if (Math.Abs(a - 22 - Math.Sin(b * .8) * 2) < .8 && b < 14) return Ink; if (a < 18 && b is > 3 and < 18) return (a + b) % 2 == 0 ? Ink : Scrap[2]; if (a is > 19 and < 33 && b is > 4 and < 9) return a == 24 + (int)(3 * Math.Sin(t * Tau)) ? C("FFFBE0") : Rgba.Lerp(Flame[3], Straw, .5 + .2 * Math.Sin(t * Tau * 3)); if (b is > 12 and < 17 && a is 22 or 23 or 28 or 29 && b is > 12 and < 16) return Tin[6]; return Pick(Scrap, .62 - b / 60.0 + (b == 0 ? .2 : 0), x, y, .3); });
        c.Line(new(45, 16), new(56, 2), Tin[6]); c.Line(new(56, 2), new(59, 5), Tin[5]); c.Outline(Ink); for (int k = 0; k < 3; k++) { double a = Frac(t * 2 + k / 3.0); int x = (int)(20 - k * 4 - a * 6), y = (int)(20 - a * 18); if (a < .7) Punk.Scrawl(c, x, y, 5, 3, Toxic.WithAlpha((byte)(200 * (1 - a))), k, .5); }
    }));
    static PixelCanvas Bike()
    {
        var c = new PixelCanvas(84, 54); Pt a = new(19, 38), b = new(65, 36), s = new(32, 18), h = new(56, 14), k = new(40, 38); void Wheel(Pt o, double sq) { c.Ellipse(o, 15, 15 * sq, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .88 ? Tin[3] : d > .78 ? Scrap[4] : Rgba.Clear; }); for (int i = 0; i < 7; i++) c.Line(o, o + new Pt(12, 0).Rotate(i * 51 + 10), Tin[3]); } Wheel(a, 1); Wheel(b, .86);
        foreach (var (p, q) in new[] { (a, k), (a, s), (s, k), (s + new Pt(1, 3), h), (k, h), (h, b) }) Pipe(c, p, q, 1.5, .5, 4); c.Limb(s + new Pt(-6, -4), s + new Pt(6, -4), 2.2, 1.6, Tin[2]); c.Limb(h, h + new Pt(-2, -8), 1.2, 1.2, Tin[5]); c.Limb(h + new Pt(-2, -8), h + new Pt(8, -9), 1.3, 1.3, Tin[5]); c.Ellipse(k, 4, 4, Scrap[5]); for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(Ink, c.Px[i], .78); return c;
    }
    /// <summary>Broken neon: a rat's head in tubes, one half long dead, the other dims softly twice per loop.</summary>
    static PixelCanvas Sign() => PixelCanvas.Strip(Frames(32, 150, 112, (c, i, t) =>
    {
        foreach (int x in new[] { 34, 116 }) c.Rect(x, 0, 1, 26, Tin[4]); c.Shade(26, 24, 124, 28, (x, y) => Pick(Tin, .6 - (y - 24) * .1, x, y)); double on = i is 9 or 20 ? .7 : i is 10 or 21 ? .45 : i == 11 ? .75 : 1; (double, double)[] half = { (75, 36), (82, 22), (87, 37), (96, 24), (97, 42), (112, 36), (113, 50), (102, 56), (98, 70), (84, 90), (75, 92) };
        var lit = Neon.Path(half).Concat(Neon.Path((84, 60), (96, 52), (93, 62), (84, 60))).Concat(Neon.Path((80, 86), (104, 82))).Concat(Neon.Path((81, 89), (104, 92))); Neon.Tube(c, lit, 1.7, Rgba.Lerp(Sludge[4], C("E8FFE8"), on), Rgba.Lerp(Sludge[3], Toxic, on), C("00D870"), 13, (int)(110 * on)); var dead = Neon.Path(half.Select(p => (150 - p.Item1, p.Item2)).Take(8).ToArray()).Concat(Neon.Path((66, 60), (54, 52), (57, 62), (66, 60))); Neon.Tube(c, dead, 1.5, Tin[5], Tin[3], Ink, 0, 0);
    }));

    static void Litter(PixelCanvas c)
    {
        for (int k = 0; k < 30; k++) { double x = Hash(k, 1, 6) * c.Width, y = 6 + Hash(k, 2, 6) * 20; int kind = k % 4; if (kind == 0) c.Ellipse(new(x, y), 8, 3, (u, v) => u * u + v * v < .3 ? Ink : v < -.2 ? Tin[4] : Tin[2]); else if (kind == 1) c.Limb(new(x, y), new(x + 9, y + 3), 1, 1, Scrap[4]); else if (kind == 2) c.Rect((int)x, (int)y, 4, 2, Tin[5]); else c.Poly(new Pt[] { new(x, y), new(x + 9, y - 2), new(x + 12, y + 2), new(x + 3, y + 4) }, Rgba.Lerp(Bill[3], Ink, .5)); }
    }
    static Rgba Soil(int x, int y)
    {   // what the yard has swallowed: tyres, bolts, a pipe
        double r = Rock(x, y, 11, 6, .7); var q = r < 0 ? Ink : Fbm(x / 24.0, y / 10.0, 5, 2) > .54 ? Pick(Scrap, r * .55, x, y) : Pick(Ramp("0A0A0A 151311 211C18 302922 42382D"), r * .8, x, y); int b = Wrap(x, 210); double d = Math.Sqrt(Math.Pow((b - 60) / 21.0, 2) + Math.Pow((y - 62) / 15.0, 2)); if (d < 1) q = d < .5 ? Ink : Tin[d > .85 ? 3 : 2]; if (b is > 110 and < 190 && y is > 48 and < 57) q = Pick(Tin, .6 - (y - 49) * .07, x, y, .3); return Rgba.Lerp(q, Ink, .15 + (y - 33) / 130.0);
    }

    /// <summary>A crushed bus on a crane chain blocks the alley. It jolts, sheds dust, and is hauled up out of sight.</summary>
    static PixelCanvas Gate(bool idle)
    {
        const int w = 144, h = 168; var back = Beyond(w, h); var bus = Bus(); return PixelCanvas.Strip(Frames(idle ? 8 : 12, w, h, (c, i, t) =>
        {
            double[] open = { 0, 0, .02, .01, .08, .2, .36, .53, .7, .84, .94, .92 }; double o = idle ? .92 + .006 * Math.Sin(t * Tau) : open[i]; int up = (int)(o * 150), sx = idle ? 0 : new[] { 0, 1, -1, 1, -2, 2, -1, 1, -1, 0, 1, 0 }[i]; c.Blit(back, 0, 0); if (idle) c.Shade(8, 20, w - 9, h - 1, (x, y) => { double d = Math.Sqrt(Math.Pow((x - 72) / 62.0, 2) + Math.Pow((y - 84) / 70.0, 2)); return d < 1 ? C("F0E68C").WithAlpha((byte)((1 - d) * 30 * (.5 + .5 * Math.Sin(t * Tau)))) : Rgba.Clear; });
            int by = 22 - up; Chain(c, 72 + sx, 0, Math.Max(0, by + 6), new[] { Ink, Tin[3], Tin[5], Tin[7] }); for (int y = 0; y < bus.Height; y++) for (int x = 0; x < bus.Width; x++) { var q = bus.Get(x, y); int yy = by + y, xx = 8 + x + (int)Math.Round(sx * (y / 146.0)); if (yy >= 0 && xx > 5 && xx < w - 6) c.Set(xx, yy, q); }
            if (!idle && i is > 0 and < 11) for (int k = 0; k < 26; k++) { double a = Frac(Hash(k, 1, 6) + i * .17); int x = 12 + (int)(Hash(k, 2, 6) * 120), y = Math.Max(4, by + 144) + (int)(a * a * 60); if (y < h - 2) c.Rect(x, y, k % 3 == 0 ? 2 : 1, k % 4 == 0 ? 2 : 1, (k % 3 == 0 ? Scrap[5] : Plaster[5]).WithAlpha((byte)(220 * (1 - a)))); }
            foreach (int s in new[] { 0, w - 8 }) { c.Shade(s, 0, s + 7, h - 1, (x, y) => Pick(Tin, .7 - Math.Abs(x - s - 1.5) * .12, x, y, .3)); for (int y = 9; y < h; y += 22) c.Rect(s + 3, y, 2, 2, Scrap[5]); } c.Rect(0, 0, w, 6, Tin[4]); c.Rect(0, 0, w, 1, Tin[6]); c.Rect(0, 6, w, 1, Ink);
        }));
    }
    /// <summary>The bus from the front, pressed together: two blind windows, a bent grille, one lamp dangling.</summary>
    static PixelCanvas Bus()
    {
        const int w = 128, h = 146; var c = new PixelCanvas(w, h); double Bent(int y) => Math.Sin(y * .07 + 1) * 4 + (Noise(y / 6.0, 1, 4) - .5) * 5; c.Shade(0, 0, w - 1, h - 1, (x, y) =>
        {
            double l = 5 + Bent(y), r = w - 6 + Bent(y + 40), roof = 4 + Math.Pow(Math.Abs(x - 60) / 60.0, 3) * 12 + (Noise(x / 9.0, 2, 4) - .5) * 8; if (x < l || x > r || y < roof || y > h - 3) return Rgba.Clear; if (x < l + 1.6 || y < roof + 1.6) return Straw; double u = (x - l) / (r - l), dent = Fbm(x / 13.0, y / 11.0, 7, 3) - .5, cr = Math.Abs(Fbm(x / 26.0, y / 12.0, 17, 3) - .5);
            bool win = y is > 42 and < 80 && u is > .08 and < .92 && Math.Abs(u - .5) > .02; if (win) { double z = Hash((int)(x / 7), (int)(y / 6), 3), shard = Noise(x / 4.0, y / 4.0, 9); if (Math.Abs((x - 34) * .5 - (y - 58)) < .8 || Math.Abs((x - 34) * -1.2 - (y - 58)) < .8 || Math.Abs((x - 94) * .3 + (y - 66)) < .8) return Teal[6]; return shard > .66 ? Ink : Pick(Teal, .3 + (z - .5) * .14 + (80 - y) / 130.0, x, y, .4); }
            if (y is > 18 and < 33 && u is > .16 and < .84) return y is 19 or 32 ? Tin[5] : Ink; if (y is > 100 and < 124 && u is > .22 and < .78) return Wrap(y + (int)(dent * 9), 5) < 2 ? Tin[5] : Ink; if (y > 128) return Pick(Tin, .55 - (y - 128) / 40.0 + dent * .5, x, y, .4); double t = .6 - u * .22 - y / 500.0 + dent * .7 - (cr < .02 ? .3 : 0); return Fbm(x / 15.0, y / 15.0, 23, 3) + y / 900.0 > .58 ? Pick(Scrap, t, x, y, .4) : Pick(Cars[1], t, x, y, .4);
        });
        Scrawl(c, 32, 22, 60, 7, Straw, 5, .7); foreach (int x in new[] { 22, 104 }) { c.Ellipse(new(x, 112), 9, 9, (u, v) => u * u + v * v > .7 ? Tin[6] : x < 50 ? Pick(Bill, .8 - v * .3, (int)(u * 9), (int)(v * 9)) : Ink); } c.Line(new(104, 114), new(108, 134), Tin[5]); c.Ellipse(new(109, 137), 5, 5, Bill[4]); var p = new PixelCanvas(w, h); CircleA(p, 62, 88, 26, C("C7C7D1"), 6, .13); Paint(c, p, .86, .9); foreach (int x in new[] { 30, 92 }) { Pipe(c, new(64, 2), new(x, 14), 1.8, .5, 3); c.Rect(x - 5, 10, 10, 6, Tin[5]); } return c;
    }
    /// <summary>What lies behind the gateway: a narrow alley, wires, and the light of a stage at its end.</summary>
    static PixelCanvas Beyond(int w, int h)
    {
        var c = new PixelCanvas(w, h); c.Shade(7, 0, w - 8, h - 1, (x, y) => { double u = Math.Abs(x - 72) / 65.0, v = (y - 96) / 96.0, d = Math.Sqrt(Math.Pow((x - 72) / 34.0, 2) + Math.Pow((y - 92) / 52.0, 2)), wall = 1 - u; if (y > 140) return Rgba.Lerp(Pick(Tin, .3 + (y - 140) / 120.0 + ((x + y * 3) % 17 == 0 ? -.1 : 0), x, y, .6), Straw, Math.Max(0, .5 - u * .6)); if (u > .5 - v * .08) { double k = (u - .42) * 30; return Rgba.Lerp(Bricks((int)(x * 1.5), y + (int)(k * v * .8), .44, 5, .3, 9, 5), Straw, Math.Max(0, .5 - (u - .42) * 1.1)); } return Pick(Ramp("16241E 2E4430 5E6E40 A0A458 E0D67C FFFBE0"), 1.05 - d * .62, x, y, .7); });
        Truss(c, 38, 34, 68, 7, new[] { Ink, Tin[2], Tin[3], Straw }); foreach (int x in new[] { 41, 98 }) Truss(c, x, 40, 6, 100, new[] { Ink, Tin[2], Tin[3], Straw }, true); for (int k = 0; k < 7; k++) { double x = 46 + k * 9, y = 136 + k % 3 * 2; Head(c, x, y, 5, k % 3, Ink, Ink); c.Rect((int)x - 5, (int)y + 3, 10, 12, Ink); } return c;
    }
}

using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rust;
namespace EnvironmentForge;

/// <summary>The loading dock with its sea wall torn away, twice: crow_dock with the silent crowd, crow_encore with the storm right above and nobody left. Collision and spawns are shared on purpose.</summary>
public static class RustDock
{
    const double W = 30, Mid = 15, Horizon = 4.0, House = 19.6;   // House: where the lighthouse stands
    static double At(double x, double p) => x - (Mid - 10) * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;

    sealed record Look(bool Storm, Rgba[] Sky, Rgba[] Sea, Rgba[] Land, Rgba Beam, Rgba Rim);
    static readonly Look Dusk = new(false, Ramp("1C262C 2A373D 3C4B50 536366 6F7D7A 909888 B8B495 DCCDA0"), Ramp("0E171B 17242A 24363D 365058 557078 82958F BDBB9E"), Ramp("141D21 1F2B30 2C3A3F 42524F"), C("F0EBC8"), C("8C9A8E"));
    static readonly Look Night = new(true, Ramp("080C10 0F161B 18222A 24323B 35464F 4C5E64 6C7C7C 94A09A"), Ramp("060B0E 0D161B 15232B 20343E 34505A 5E7C82 A6B6AE"), Ramp("090E11 11191D 1A262B 2A393E"), C("DCE4D4"), C("5E7074"));

    public static Location Dock(string root) => Build(root, "crow_dock", "The Quiet Crowd", Dusk);
    public static Location Encore(string root) => Build(root, "crow_encore", "Last Encore", Night);

    static Location Build(string root, string id, string name, Look k)
    {
        var L = new Location(root, id, name, W); bool f = k.Storm; PixelCanvas sky = Sky(L, k), far = Far(L, k), mid = Quay(L, k), near = Near(L, k);
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Floor(Behind(Mid, (sky, .92), (far, .7), (mid, .4), (near, 0)), Wall.Select(q => Rgba.Lerp(q, Murk, f ? .3 : .06)).ToArray(), 27, f ? .07 : .02, f ? 1.15 : .95)); L.Layer("foreground", -.25, 50, Fore(L, k));
        // Lighthouse beam: both arms turn once per loop
        L.Save("lighthouse_beam.png", Beam(k)); L.Prop("lighthouse_beam", "lighthouse_beam.png", At(House, .7), LampY, -78, 16, f ? 5 : 4, "center", parallax: .7);
        L.Save("sea.png", f ? Swell(k) : Calm(k)); L.Prop("sea", "sea.png", At(Mid, .55), f ? .65 : 2.1, -70, 8, f ? 9 : 6, parallax: .55);
        L.Save("rain_far.png", Neon.Rain(256, 416, f ? 100 : 56, 8, f ? 20 : 14, f ? .42 : .16, 13, C("AEBBB6"), f ? 100 : 84)); L.Save("rain_near.png", Neon.Rain(256, 416, f ? 24 : 12, 6, f ? 36 : 26, f ? .42 : .16, 9, C("CAD2C6"), f ? 92 : 70));
        for (int i = 0; i < 4; i++) { L.Prop("rain_far_" + i, "rain_far.png", 3 + i * 8, -2.5, -48, 8, (f ? 16 : 12) + i % 2, parallax: .05); L.Prop("rain_near_" + i, "rain_near.png", 3 + i * 8, -2.5, 30, 6, (f ? 18 : 14) + i % 2); }
        L.Save("rings.png", Rings(250, 26, f ? 26 : 14, 5)); for (int i = 0; i < 4; i++) L.Prop("rings_" + i, "rings.png", 3.6 + i * 7.6, -.94, -4, 12, (f ? 14 : 10) + i % 2);
        if (!f) for (int r = 0; r < 3; r++)
        {   // Raincoats, far to near. Nothing crosses a strip edge, so tiles may overlap.
            double p = new[] { .45, .3, .12 }[r], y = new[] { 2.05, 1.05, -.1 }[r], end = 21 + 10 * (1 - p); int order = new[] { -58, -54, -50 }[r], n = 0; string file = $"crowd_{r + 1}.png"; L.Save(file, Crowd(r)); for (double x = -1.5; x < end; x += 9.1) L.Prop($"crowd_{r + 1}_{n++}", file, x + 5, y, order, 8, 4 + r % 2, parallax: p, flip: n % 2 == 0);
        }
        else
        {
            L.Save("bolt_a.png", Bolt(3)); L.Save("bolt_b.png", Bolt(12)); L.Prop("bolt_0", "bolt_a.png", At(11.6, .85), 4.0, -92, 44, 9, parallax: .85); L.Prop("bolt_1", "bolt_b.png", At(17.0, .85), 4.0, -92, 44, 7, parallax: .85);
            L.Save("spray.png", Spray(k)); L.Prop("spray_l", "spray.png", At(10.4, .3), 1.0, -56, 16, 9, parallax: .3); L.Prop("spray_r", "spray.png", At(18.9, .3), 1.0, -56, 16, 8, parallax: .3, flip: true);
            L.Save("coats.png", Coats()); L.Prop("coats_a", "coats.png", 11.3, 0, -28); L.Prop("coats_b", "coats.png", 18.8, 0, -28, flip: true); L.Save("last_lighter.png", Lighter()); L.Prop("last_lighter", "last_lighter.png", 14.9, 0, -27, 8, 7);
            L.Save("sparks.png", Sparks()); foreach (var (x, y, i) in new[] { (7.9, 4.35, 0), (22.3, 5.2, 1), (2.2, 5.9, 2), (16.9, 4.5, 3) }) L.Prop("sparks_" + i, "sparks.png", x, y, -13, 24, 11 + i, "top-center", flip: i % 2 == 1);
            L.Save("smoke.png", Steam(48, 120, 12, C("56625F"), 90, 15)); L.Prop("smoke_l", "smoke.png", 6.3, 6.7, -38, 12, 6); L.Prop("smoke_r", "smoke.png", 25.6, 6.4, -38, 12, 7, flip: true);
        }
        L.Save("amp_wall.png", AmpWall(f)); L.Prop("amps_l", "amp_wall.png", 4.6, 0, -30, 8, f ? 12 : 6); L.Prop("amps_r", "amp_wall.png", 25.4, 0, -30, 8, f ? 11 : 5, flip: true);
        L.Save("stack.png", Stack(f)); L.Prop("stack_l", "stack.png", 5.5, 0, -12); L.Prop("stack_r", "stack.png", 24.5, 0, -12, flip: true);
        L.Save("floodlight.png", Flood(190, 230, 40, 24, f ? 15 : 7, f ? 60 : 70, f ? C("C4D2B8") : Tube, f ? 9 : 17)); L.Prop("floodlight_l", "floodlight.png", 10.1, 10.4, -13, 24, f ? 13 : 7, "top-center"); L.Prop("floodlight_r", "floodlight.png", 19.9, 10.4, -13, 24, f ? 12 : 6, "top-center", flip: true);
        L.Save("chain.png", RigChain()); foreach (var (x, i) in new[] { (12.3, 0), (17.7, 1) }) L.Prop("chain_" + i, "chain.png", x, 4.8, -12);
        if (!f) { L.Save("crow.png", Perch(3, k.Rim)); L.Prop("crow_a", "crow.png", 14.0, 8.98, -12, 24, 4); L.Prop("crow_b", "crow.png", 14.7, 8.98, -12, 24, 3, flip: true); L.Prop("crow_c", "crow.png", 23.1, 8.98, -12, 24, 4); }
        L.Save("edge_wall.png", Edge(71)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(2); L.Slices("case", a, b, d); (a, b, d) = Deck(3); L.Slices("rig", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("stack_left", 3, 2.5, 5, "case"); L.Platform("stack_right", 22, 2.5, 5, "case"); L.Platform("rig", 12, 5, 6, "rig");
        L.Doc.spawns = new() { ["player"] = new(6, 0), ["boss"] = new(22, 0), ["bossStage"] = new(15, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        string main = f ? "#7E949C" : "#B4B79C"; L.Light(15, 6.2, main, 9, .45); L.Light(10.1, 7.4, "#C9D69A", 4.5, .4); L.Light(19.9, 7.4, "#C9D69A", 4.5, .4); L.Light(15, 2.4, f ? "#5E7880" : "#C98A4B", 9, .28); L.WriteJson(); return L;
    }

    const double LampY = 7.63;

    static PixelCanvas Sky(Location L, Look k)
    {
        var c = L.NewLayer(.92); double cx = Px(Mid, .92); int hz = Y(Horizon);
        c.Shade(0, 0, c.Width, 415, (x, y) => Cloud(k.Sky, x, y, hz, k.Storm ? .34 : .86, k.Storm ? .1 : .12, k.Storm ? .62 : .62, k.Storm ? 61 : 43));
        if (!k.Storm) { Glow(c, cx - 60, hz, 240, 60, C("F0D898"), .55, 1); return c; }
        // One thin line of dawn under the whole weight of the storm
        for (int x = 0; x < c.Width; x++) { double h = 3.4 + Noise(x / 40.0, 1, 5) * 3 - Math.Abs(x - cx) / 130.0; for (int j = 0; j < 30; j++) { int y = hz - j; if (j < h) c.Set(x, y, j < h * .5 ? C("F2E6BE") : C("D8C496")); else if (j < h + 1.5) c.Set(x, y, C("8E8A76")); else { double g = (1 - (j - h) / 24) * .5; if (g > PixelCanvas.Bayer(x, y)) c.Px[y * c.Width + x] = Rgba.Lerp(c.Get(x, y), C("7C8478"), .55); } } }
        return c;
    }

    static PixelCanvas Far(Location L, Look k)
    {
        var c = L.NewLayer(.7); int w = c.Width, hz = Y(Horizon); double cx = Px(Mid, .7) - 40; c.Shade(0, hz, w, 415, (x, y) => { double d = y - hz, path = Math.Exp(-Math.Pow((x - cx) / (50 + d * 1.4), 2)), n = Noise(x / (6 + d * .5), y / (1 + d * .06), 4); return Pick(k.Sea, (k.Storm ? .42 : .6) - d / 150.0 + (n - .5) * .3 + path * (n > .5 ? (k.Storm ? .34 : .4) : .05), x, y, .7); });
        // Headland and lighthouse
        double lx = Px(House, .7); for (int x = 0; x < w; x++) { double u = (x - lx) / 32, h = u < 0 ? 30 * Math.Pow(Math.Max(0, 1 + u / 3.6), .7) : 30 - u * .8 + Noise(x / 13.0, 1, 6) * 10; if (u < -3.6) continue; h += Noise(x / 4.0, 2, 6) * 3; for (int y = hz + 5 - (int)h; y < hz + 8; y++) { double r = Rock(x, y, 8, 5); c.Set(x, y, r < 0 ? k.Land[0] : Pick(k.Land, r * .9 + (u < 0 ? .15 : -.1), x, y, .3)); } }
        int by = hz - 25, ty = Y(LampY); c.Poly(new Pt[] { new(lx - 10, by + 6), new(lx - 6.5, ty + 11), new(lx + 6.5, ty + 11), new(lx + 10, by + 6) }, (x, y) => { bool band = (y - ty) / 13 % 2 == 1; double t = .78 - (x - lx + 10) * .034; return band ? Pick(Flannel, t * (k.Storm ? .55 : .8), x, y, .3) : Pick(k.Storm ? Ramp("1C2629 34403F 566059 7C8274") : Ramp("4A544E 757C6C A3A68C C9C7A6"), t, x, y, .3); });
        c.Rect((int)lx - 9, ty + 9, 18, 2, k.Land[0]); c.Rect((int)lx - 9, ty + 5, 18, 1, k.Land[1]); for (int x = -9; x <= 9; x += 3) c.Rect((int)lx + x, ty + 5, 1, 4, k.Land[1]); c.Rect((int)lx - 5, ty - 5, 10, 14, C("C9CDB0")); foreach (int x in new[] { -5, -1, 4 }) c.Rect((int)lx + x, ty - 5, 1, 14, k.Land[0]); c.Poly(new Pt[] { new(lx - 7, ty - 5), new(lx, ty - 13), new(lx + 7, ty - 5) }, k.Land[1]); c.Rect((int)lx, ty - 16, 1, 5, k.Land[0]);
        int kx = (int)lx + 22; c.Rect(kx, by - 6, 26, 14, k.Land[1]); c.Poly(new Pt[] { new(kx - 3, by - 6), new(kx + 13, by - 16), new(kx + 29, by - 6) }, k.Land[0]); if (!k.Storm) c.Rect(kx + 6, by - 2, 4, 4, C("D8B878"));
        if (k.Storm) Glow(c, cx, hz + 2, 190, 26, C("E6DAB0"), .4, 1); return c;
    }

    static PixelCanvas Beam(Look k) => PixelCanvas.Strip(Frames(16, 508, 150, (c, i, t) =>
    {
        double a = t * Tau, reach = Math.Cos(a), front = Math.Sin(a); Pt o = new(254, 75); foreach (int s in new[] { -1, 1 })
        {
            double r = reach * s; double len = Math.Abs(r) * 250; int dir = Math.Sign(r); if (len < 8) continue; double near = front * s; double open = .035 + Math.Max(0, near) * .22 + (1 - Math.Abs(r)) * .06; for (int y = 0; y < 150; y++) for (int x = 0; x < 508; x++) { double dx = (x + .5 - o.X) * dir, dy = y + .5 - o.Y; if (dx < 3 || dx > len) continue; double u = Math.Abs(dy - dx * near * .05) / (2.5 + dx * open); if (u > 1) continue; double q = Step((1 - dx / len) * (u < .45 ? 1 : (1 - u) / .55) * (.75 + near * .25), x, y, 6); if (q > 0) c.Set(x, y, k.Beam.WithAlpha((byte)((k.Storm ? 150 : 124) * q))); }
        }
        double flash = Math.Pow(Math.Abs(front), 5); Halo(c, o.X, o.Y, 12 + 34 * flash, k.Beam, (int)(110 + 90 * flash), 5); c.Rect(250, 71, 8, 8, C("FBF8E2"));
    }));

    /// <summary>Slow evening swell with pale crests; one strip for the whole width, so no seam can show.</summary>
    static PixelCanvas Calm(Look k) => PixelCanvas.Strip(Frames(8, 832, 60, (c, i, t) => { const int w = 832; for (int y = 0; y < 60; y++) { double z = y / 60.0; for (int x = 0; x < w; x++) { double ph = y * (.9 - z * .4) - t * Tau + Math.Sin(x * .011 + y * .1) * 1.4 + (Noise(x / 26.0, y / 5.0, 8) - .5) * 3, v = Math.Sin(ph); double pool = Math.Exp(-Math.Pow((x - w * .46) / 150, 2)); if (v > .86 - z * .1 && Noise(x / 9.0, y / 1.5, 6) > .5 - pool * .15) c.Set(x, y, k.Sea[pool > .4 ? 6 : 5].WithAlpha((byte)(90 + pool * 90))); else if (v < -.7) c.Set(x, y, k.Sea[1].WithAlpha(110)); } } }));

    /// <summary>Storm waves in four ranks. Every rank moves a whole number of its own wavelengths per loop.</summary>
    static PixelCanvas Swell(Look k) => PixelCanvas.Strip(Frames(8, 832, 118, (c, i, t) =>
    {
        const int w = 832; var m = k.Sea; for (int r = 0; r < 4; r++) for (int x = 0; x < w; x++)
        {
            double lam = new[] { 52.0, 83.2, 118.857, 166.4 }[r], amp = new[] { 4.0, 8, 13, 17 }[r], baseY = new[] { 20.0, 36, 58, 84 }[r]; double u = (x / lam + r * .37 - t * (r % 2 == 0 ? 1 : 1) + 50) % 1, kk = 1 + .45 * Math.Sin(x * Tau / w * (3 + r) + r * 2); double peak = Math.Pow(.5 + .5 * Math.Cos((u - .5) * Tau), 1.9) * (u > .5 ? .92 : 1); int top = (int)(baseY - amp * kk * peak * 1.5 + amp * .5);
            for (int y = top; y < 118; y++) { double d = y - top, slope = Math.Sin(u * Tau) * .15 - .02; bool foam = d < 1 + 2.2 * peak * kk && peak > .45 || peak > .6 && u > .5 && d < 12 * peak && Noise(x / 3.0, y / 2.0 + r * 9, 7) > .62; c.Set(x, y, foam ? m[r == 0 ? 5 : Noise(x / 4.0, y / 2.0, 3) > .4 ? 6 : 5] : Pick(m, .5 - r * .05 + slope - d / 90.0 + (Noise(x / 9.0, d / 2.0, 11 + r) - .5) * .26, x, y, .6)); }
        }
    }));

    static PixelCanvas Spray(Look k) => PixelCanvas.Strip(Frames(16, 150, 130, (c, i, _) =>
    {
        if (i > 12) return; double a = i / 12.0; for (int n = 0; n < 260; n++) { double h = Hash(n, 1, 5), d = Hash(n, 2, 5) - .5, vx = d * 70, vy = (1 - Math.Abs(d) * 1.5) * (46 + 74 * Hash(n, 3, 5)), x = 75 + vx * (.3 + a), y = 126 - vy * a * 3.1 + vy * a * a * 2.3 + (h - .5) * 9; if (y > 129) continue; int s = a < .4 && n % 6 == 0 ? 2 : 1; c.Rect((int)x, (int)y, s, a < .5 ? s + 2 : s, k.Sea[n % 3 == 0 ? 6 : 5].WithAlpha((byte)(200 * (1 - a * .8)))); }
    }));

    static PixelCanvas Quay(Location L, Look k)
    {
        var c = L.NewLayer(.4); int w = c.Width; var m = k.Land; int top = Y(k.Storm ? 1.55 : 2.2); c.Shade(0, top, w, 415, (x, y) => { int d = y - top; if (d == 0) return m[3]; if (d < 7) return x % 60 == 0 ? m[0] : m[2]; return Pick(m, .3 - d / 260.0 + Damp(x, y, 6) * .6 - (d % 34 == 0 || (x + d / 34 * 30) % 60 == 0 ? .2 : 0), x, y, .4); }); for (int x = 24; x < w; x += 96) { c.Rect(x, top - 9, 9, 9, m[1]); c.Rect(x - 2, top - 11, 13, 4, m[2]); c.Rect(x - 2, top - 11, 13, 1, m[3]); }
        // Lamp posts with dead heads, one cable between them
        foreach (var (x, i) in new[] { (9.7, 0), (20.6, 1) }) { int px = (int)Px(x, .4), ty = Y(6.0 - i * .4); c.Rect(px, ty, 3, top - ty, m[1]); c.Rect(px, ty, 1, top - ty, m[3]); c.Limb(new(px + 1, ty), new(px + (i == 0 ? 16 : -14), ty - 5), 1.2, 1.2, m[1]); c.Rect(px + (i == 0 ? 12 : -18), ty - 5, 9, 4, m[2]); } return c;
    }

    // ---------- the crowd ----------
    /// <summary>Hooded figures in raincoats, lit from behind by the sea, each with a small flame held still. Nobody cheers.</summary>
    static PixelCanvas Crowd(int row)
    {
        const int w = 320; int h = new[] { 62, 84, 112 }[row]; double s = new[] { .52, .84, 1.3 }[row], gap = new[] { 15.0, 27, 44 }[row]; int n = (int)(288 / gap); double dim = new[] { .3, .54, .7 }[row]; string[][] coats = { new[] { "2E404D", "3E5568", "5B7686" }, new[] { "26301F", "3F4B34", "66704C" }, new[] { "3E3A2E", "5C5540", "8A7C58" }, new[] { "2F3937", "48544F", "6C7568" }, new[] { "4A1E1B", "6A2925", "8A4036" } };
        return PixelCanvas.Strip(Frames(8, w, h, (c, i, t) =>
        {
            foreach (int back in new[] { 1, 0 }) for (int j = 0; j < n; j++)
            {
                int id = j * 2 + back + row * 60; double x = 16 + (j + .5) * gap + (back == 1 ? gap * .5 : 0) + (Hash(id, 1, 4) - .5) * gap * .35, tall = (.88 + Hash(id, 2, 4) * .24) * s; if (x > w - 14 * s - 4) continue; double top = h - (back == 1 ? 43 : 36) * tall - 2, sway = Math.Sin(t * Tau + id * 1.9) * .6 * s; x += sway; double hs = Hash(id, 5, 4); var m = coats[hs < .34 ? 0 : hs < .56 ? 1 : hs < .72 ? 2 : hs < .97 ? 3 : 4].Select(q => Rgba.Lerp(row == 0 ? Rgba.Lerp(C(q), C("41555C"), .5) : C(q), C("0D1214"), dim + back * .14)).ToArray(); var ink = Rgba.Lerp(C("0D1214"), m[0], .25);
                bool arm = Hash(id, 6, 4) < .62; int side = Hash(id, 7, 4) < .5 ? -1 : 1; Pt P(double u, double v) => new(x + u * tall, top + v * tall); Pt hand = P(side * 15, -3 + Hash(id, 8, 4) * 7);
                if (arm) { c.Limb(P(side * 10, 24), P(side * 14, 12), 4 * tall, 3.4 * tall, m[1]); c.Limb(P(side * 14, 12), hand, 3.2 * tall, 2.2 * tall, m[1]); c.Limb(hand, hand + new Pt(0, -1), 1.6 * tall, 1.6 * tall, Rgba.Lerp(C("B08A68"), C("0D1214"), dim)); }
                c.Poly(PixelCanvas.Smooth(new[] { P(-5, 13), P(-12, 17), P(-16, 27), P(-19, 62), P(19, 62), P(16, 27), P(12, 17), P(5, 13) }, 4), (a, b) => { double u = (a - x) / tall; return Math.Abs(u) < .6 && b > top + 18 * tall ? m[0] : u < -9 ? m[1] : u > 9 ? m[0] : (int)(u * 1.3 + 40) % 9 == 0 ? m[0] : m[1]; });
                c.Poly(PixelCanvas.Smooth(new[] { P(side * 1.5, -4), P(5.5, 1), P(7.6, 9), P(7, 17), P(-7, 17), P(-7.6, 9), P(-5.5, 1) }, 5), m[1]); c.Ellipse(P(side * .8, 9.5), 4.3 * tall, 5.6 * tall, ink); c.Line(P(-6, 16.5), P(6, 16.5), m[0]);
                // back light on hood and shoulders
                for (int a = (int)(x - 19 * tall); a <= x + 19 * tall; a++) for (int b = (int)(top - 6); b < top + 34 * tall; b++) if (c.Inside(a, b) && c.Get(a, b).A == 255 && c.Get(a, b) == m[1] && c.Get(a, b - 1).A < 255) c.Px[b * w + a] = Rgba.Lerp(m[2], C("B8B495"), .3 - dim * .3);
                if (arm) { double fl = Math.Sin(t * Tau * 2 + id * 2.3), hy = hand.Y - 3 * tall; int fh = Math.Max(2, (int)(3.4 * tall + (fl > .3 ? 1 : 0))), fw = tall > 1 ? 2 : 1; double r = (row == 0 ? 6 : row == 1 ? 9 : 13) + fl; for (int b = (int)(hy - r); b <= hy + r; b++) for (int a = (int)(hand.X - r); a <= hand.X + r; a++) { double d = Math.Sqrt(Math.Pow(a + .5 - hand.X, 2) + Math.Pow(b + .5 - hy, 2)) / r; if (d < 1 && c.Inside(a, b)) { double q = Step((1 - d) * .5, a, b, 5); if (q > 0) { var o = c.Get(a, b); c.Px[b * w + a] = o.A == 0 ? C("D9A25A").WithAlpha((byte)(150 * q)) : Rgba.Lerp(o, C("E0AC62").WithAlpha(o.A), q * .7); } } } c.Rect((int)hand.X, (int)(hy - fh), fw, fh, C("EDB966")); c.Rect((int)hand.X, (int)(hy - fh * .5), fw, Math.Max(1, fh / 2), C("FFF0C0")); }
            }
        }));
    }

    static PixelCanvas Coats()
    {
        var c = new PixelCanvas(190, 24); foreach (var (x, w, m, s) in new[] { (22, 40, Denim, 1), (78, 34, Moss, 2), (124, 44, Wood, 3), (164, 24, Flannel, 4) }) { c.Poly(PixelCanvas.Smooth(new Pt[] { new(x - w * .5, 23), new(x - w * .42, 17), new(x - w * .18, 18 - s % 2), new(x + w * .05, 15), new(x + w * .28, 18), new(x + w * .5, 19), new(x + w * .55, 24), new(x, 25) }, 5), (a, b) => Pick(m, .4 + Math.Sin(a * .5 + b * .7 + s) * .16 - (b - 12) * .015, a, b, .3)); c.Limb(new(x + w * .3, 20), new(x + w * .62, 22), 3, 2.2, m[2]); }
        foreach (var (x, a) in new[] { (52, 20), (104, -35), (146, 70) }) { Pt P(double u, double v) => new Pt(x, 21) + new Pt(u, v).Rotate(a * .3); c.Poly(new[] { P(-3, -2), P(3, -2), P(3, 2), P(-3, 2) }, Iron[4]); c.Line(P(-3, -2), P(3, -2), Iron[6]); } for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], Murk, .22); c.Rim(0, -1, C("5C6E70")); return c;
    }

    /// <summary>One lighter that somebody left standing on the stage. It is still lit.</summary>
    static PixelCanvas Lighter() => PixelCanvas.Strip(Frames(8, 36, 36, (c, i, t) => { double fl = Math.Sin(t * Tau) + .5 * Math.Sin(t * 2 * Tau + 1); c.Rect(16, 29, 4, 7, Iron[4]); c.Rect(16, 29, 1, 7, Iron[6]); c.Rect(16, 27, 4, 2, Iron[2]); int x = 17 + (fl > .9 ? 1 : fl < -.9 ? -1 : 0); c.Rect(17, 25, 2, 2, C("EDB966")); c.Rect(x, 22 - (fl > 0 ? 1 : 0), 1 + (fl > 0 ? 1 : 0), 4, C("FFF0C0")); Halo(c, 18, 24, 15 + fl, C("D9A25A"), 74, 4); }));

    static PixelCanvas Bolt(int seed) => PixelCanvas.Strip(Frames(44, 176, 190, (c, i, _) =>
    {
        double k = i switch { 0 => .7, 1 => 1, 2 => .5, 3 => .85, 4 => .5, 5 => .28, 6 => .14, _ => 0 }; if (k == 0) return; var seg = new List<(Pt, Pt)>(); Pt p = new(88, 0); for (int s = 0; p.Y < 176; s++) { Pt q = new(Math.Clamp(p.X + (Hash(s, seed, 1) - .5) * 38, 30, 146), p.Y + 9 + Hash(s, seed, 2) * 9); seg.Add((p, q)); if (Hash(s, seed, 3) > .62) { Pt b = p; double d = Hash(s, seed, 4) < .5 ? -1 : 1; for (int j = 0; j < 4; j++) { Pt e = b + new Pt(d * (4 + Hash(s, j, seed) * 9), 6 + Hash(j, s, seed) * 7); seg.Add((b, e)); b = e; } } p = q; }
        Neon.Tube(c, seg, k > .5 ? 1.3 : .7, Rgba.Lerp(C("6E8086"), C("FAF7E4"), k), Rgba.Lerp(C("56686E"), C("C4D2CC"), k), C("8EA6AA"), 12 * k + 2, (int)(120 * k)); Halo(c, 88, 14, 84, C("7E969C"), (int)(90 * k), 6);
    }));

    static PixelCanvas Sparks() => PixelCanvas.Strip(Frames(24, 64, 84, (c, i, _) => { if (i > 13) return; if (i < 3) Halo(c, 32, 8, 13 - i * 3, C("DCE6A8"), 150, 3); for (int k = 0; k < 14; k++) { double vx = (Hash(k, 1, 3) - .5) * 4.4, vy = -1.7 + Hash(k, 2, 3) * 2.2, x = 32 + vx * i, y = 8 + vy * i + .36 * i * i; var q = i < 4 ? C("FBF8DC") : i < 8 ? C("E2D79A") : C("A07A42"); c.Set((int)x, (int)y, q); if (i < 10) c.Set((int)(x - vx * .4), (int)(y - 1), q.WithAlpha(150)); } }));

    // ---------- the wall of amplifiers ----------
    static PixelCanvas AmpWall(bool f) => PixelCanvas.Strip(Frames(8, 292, 214, (c, i, t) =>
    {
        double push = f ? 1.5 + 1.5 * Math.Sin(t * Tau * 2) : .4 + .3 * Math.Sin(t * Tau); var boxes = new (int x, int y, int w, int h, double[] r, bool head)[] { (4, 146, 70, 68, new[] { 14.0, 14 }, false), (76, 150, 62, 64, new[] { 12.0, 12 }, false), (140, 142, 74, 72, new[] { 15.0, 15 }, false), (216, 158, 58, 56, new[] { 11.0, 11 }, false), (8, 80, 64, 64, new[] { 13.0, 13 }, false), (74, 88, 60, 60, new[] { 12.0, 12 }, false), (136, 74, 70, 66, new[] { 28.0 }, false), (208, 106, 54, 50, new[] { 20.0 }, false), (12, 26, 58, 52, new[] { 20.0 }, false), (76, 40, 54, 46, new[] { 9.0, 9 }, false), (142, 52, 56, 20, new double[0], true), (212, 86, 48, 18, new double[0], true), (80, 20, 48, 18, new double[0], true), (18, 6, 46, 18, new double[0], true) };
        int n = 0; foreach (var b in boxes) { n++; if (f && n == 10) { continue; } double lamp = f ? (Hash(n, i / 2, 5) > .3 ? 1 : .2) : i == 5 && n == 12 ? .2 : .85; double tone = n < 5 ? .62 : n < 9 ? .84 : 1; Amp(c, b.x, b.y, b.w, b.h, n, b.r, b.head, lamp, tone); if (b.r.Length > 0 && b.y < 140) { int cones = Math.Max(1, (int)((b.w - 8) / (b.r[0] * 2 + 1))); if (cones == 1) Cone(c, b.x + b.w / 2.0, b.y + 4 + (b.h - 7) / 2.0, b.r[0], Ramp("0B0E0E 171D1C 262E2C 3D4742"), f ? C("8C8A64") : Wood[3], push); }
            if (f && b.head && Hash(n, i, 9) > .25) for (int k = 0; k < 4; k++) { int gx = b.x + b.w / 2 - 14 + k * 8; c.Rect(gx, b.y - 7, 4, 7, C("DCE6A8").WithAlpha(150)); c.Rect(gx + 1, b.y - 6, 1, 5, C("FBF8DC")); } }
        if (f) { var t0 = new PixelCanvas(60, 60); Amp(t0, 4, 6, 50, 44, 10, new[] { 17.0 }, false, 0, .95); for (int y = 0; y < 90; y++) for (int x = 0; x < 90; x++) { Pt q = new Pt(x - 45, y - 45).Rotate(-19) + new Pt(30, 30); var z = t0.Get((int)Math.Floor(q.X), (int)Math.Floor(q.Y)); if (z.A > 0) c.Set(x + 62, y + 14, z); } }
        for (int k = 0; k < 9; k++) { int x0 = 20 + k * 28, y0 = 60 + (int)(Hash(k, 1, 7) * 70), l = 24 + (int)(Hash(k, 2, 7) * 26); for (int x = 0; x < l; x++) { double u = x / (double)l; c.Rect(x0 + x, y0 + (int)(4 * u * (1 - u) * 26), 1, 2, Soot); } }   // slack leads
        c.Rim(0, -1, f ? C("4E6064") : C("7C8674"), (x, y) => y < 140); c.Outline(Soot);
    }));

    /// <summary>Flight cases and a pallet: what the walkable tops stand on.</summary>
    static PixelCanvas Stack(bool f)
    {
        var c = new PixelCanvas(168, 80); void Case(int x, int y, int w, int h, Rgba[] m, int s) { c.Shade(x, y, x + w - 1, y + h - 1, (i, j) => { int a = i - x, b = j - y, e = Math.Min(Math.Min(a, b), Math.Min(w - 1 - a, h - 1 - b)); if (e == 0) return Soot; if (e < 4) return e == 1 ? Iron[4] : Iron[2]; double n = Fbm(i / 14.0, j / 12.0, s, 3); return n > .62 ? Pick(Red, .36, i, j) : Pick(m, .34 + (n - .5) * .3 - b * .002, i, j, .4); }); foreach (int a in new[] { x + 1, x + w - 8 }) foreach (int b in new[] { y + 1, y + h - 8 }) { c.Rect(a, b, 7, 7, Iron[3]); c.Rect(a, b, 7, 1, Iron[5]); c.Set(a + 3, b + 3, Iron[1]); } c.Rect(x + w / 2 - 7, y + h / 2 - 4, 14, 8, Iron[1]); c.Rect(x + w / 2 - 5, y + h / 2 - 1, 10, 2, Iron[5]); }
        Case(4, 38, 62, 42, Denim, 3); Case(67, 34, 50, 46, Moss, 4); Case(118, 40, 46, 40, Iron, 5); Case(8, 4, 48, 33, Iron, 6); Case(57, 4, 58, 30, Denim, 7); Case(116, 4, 44, 36, Moss, 8); for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], Murk, (f ? .42 : .3) + i / 168 / 420.0); return c;
    }

    static PixelCanvas RigChain() { var c = new PixelCanvas(13, 184); Chain(c, 6, 0, 176, new[] { Iron[0], Iron[1], Iron[3], Iron[5] }); c.Rect(2, 174, 9, 8, Red[2]); c.Rect(2, 174, 9, 1, Red[4]); return c; }

    /// <summary>What is left of the building: two torn ends of wall, the roof beam, a low kerb. The middle is open to the sea.</summary>
    static PixelCanvas Near(Location L, Look k)
    {
        var c = L.NewLayer(0); int w = c.Width; var wall = Wall.Select(q => Rgba.Lerp(q, k.Sky[0], k.Storm ? .38 : .1)).ToArray(); double Torn(int y, int s) { double wy = Location.Top - y / 32.0; return 32 * (8.6 + Math.Max(0, wy - 6.4) * .75 - Math.Max(0, 5 - wy) * .1) + (Noise(y / 13.0, s, 41) - .5) * 44 + (Hash(y / 9, s, 41) - .5) * 15; }
        foreach (int s in new[] { 0, 1 }) for (int y = 0; y < Y(0); y++) { double edge = Torn(y, s); for (int a = 0; a < edge; a++) { int x = s == 0 ? a : w - 1 - a; double d = edge - a; var q = d < 2 ? wall[7] : d < 9 ? Pick(Ramp("2A1D19 3B2820 4C342A 5C443A").Select(z => Rgba.Lerp(z, k.Sky[0], k.Storm ? .35 : 0)).ToArray(), .4 + Hash(a / 9, y / 5, 5) * .5 - (y % 5 == 0 ? .3 : 0), x, y, .3) : y < Y(7.6) ? Rust.Sheet(x, y, 24, k.Storm ? .16 : .24) : Pick(wall, .33 + Damp(x, y, 17) - ((x + y / 72 % 2 * 48) % 96 == 0 || y % 72 == 0 ? .13 : 0) + Math.Max(0, 1 - d / 70) * .12, x, y, .5); c.Set(x, y, q); } }
        // Bent bars reach out of the torn ends
        foreach (int s in new[] { 0, 1 }) for (int n = 0; n < 11; n++) { int y = Y(8.2) + n * 24 + (int)(Hash(n, s, 44) * 12); double edge = Torn(Math.Min(y, Y(0) - 1), s) - 3, l = 8 + Hash(n, s, 45) * 24; for (int j = 0; j < l; j++) { int x = (int)(edge + j), yy = y + (int)(j * j * .012 * (n % 3 == 0 ? -1 : 1.4)); if (s == 1) x = w - 1 - x; if (yy < Y(.4)) { c.Set(x, yy, Red[4]); c.Set(x, yy + 1, Red[1]); } } }
        // Roof: the front truss still holds the rig
        c.Rect(0, 0, w, Y(9.85), Soot); Truss(c, 0, Y(9.85), w, 28, new[] { Iron[0], Iron[1], Iron[2], Rgba.Lerp(Iron[4], k.Sky[4], .3) }); for (int x = 0; x < w; x++) if (Noise(x / 11.0, 2, 71) > .6) { c.Set(x, Y(9.85), Red[4]); c.Set(x, Y(9.85) + 1, Red[2]); c.Set(x, Y(9.85) + 27, Red[2]); }
        foreach (double p in new[] { .75, 8.75, 20.65, 28.7 }) Column(c, X(p), Y(9.8), Y(0), 18, (int)(p * 3) + 5, k.Storm ? .27 : .36);
        // Kerb along the edge of the dock: rubber buffers, low, dark and continuous
        int ky = Y(.78); c.Shade(0, ky, w, Y(0), (x, y) => y - ky < 1 ? wall[6] : y - ky < 4 ? wall[4] : y - ky == 4 ? wall[0] : Pick(wall, .26 + Damp(x, y, 27) * .7 - (x % 80 == 0 ? .14 : 0), x, y, .4)); for (int x = 20; x < w; x += 80) { c.Rect(x, ky + 7, 40, 11, wall[0]); c.Rect(x, ky + 7, 40, 1, wall[2]); foreach (int o in new[] { 6, 32 }) c.Rect(x + o, ky + 11, 2, 2, wall[4]); }
        Neon.Calm(c, 3.2, 1.0, k.Storm ? .8 : .72, Murk); return c;
    }

    static PixelCanvas Fore(Location L, Look k)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var d = C("060808"); var f = new PixelCanvas(w, Location.H); for (int x = 0; x < w; x++) { double h = 22 + Noise(x / 40.0, 1, 15) * 14 + (Hash(x / 9, 2, 15) > .84 ? 6 : 0); f.Rect(x, 0, 1, (int)h, d); double r = 7 + Noise(x / 24.0, 1, 19) * 10; f.Rect(x, 416 - (int)r, 1, 30, d); } foreach (var (a, b, s) in new[] { (-20, 380, 30), (330, 760, 22), (700, 1160, 34) }) for (int x = Math.Max(0, a); x < Math.Min(w, b); x++) { double t = (x - a) / (double)(b - a); f.Rect(x, 34 + (int)(4 * t * (1 - t) * s), 1, 2, d); }
        // Front row from behind in the dock, nothing but broken boards afterwards
        if (!k.Storm) for (int i = 0; i * 62 < w + 40; i++) { double x = i * 62 + Hash(i, 1, 55) * 24, y = Y(-1.72) + Hash(i, 2, 55) * 8; f.Ellipse(new(x, y), 11, 13, d); f.Poly(new Pt[] { new(x - 7, y - 8), new(x, y - 17), new(x + 7, y - 8) }, d); f.Ellipse(new(x, y + 24), 24, 16, d); } else foreach (var (x, a) in new[] { (120.0, -28.0), (150, -60), (520, 22), (900, -18), (930, 40) }) f.Limb(new(x, 416), new Pt(x, 416) + new Pt(0, -30).Rotate(a), 4, 3, d);
        f.Rim(0, -1, k.Storm ? C("22302F") : C("323D39")); c.Blit(f, 0, 0); return c;
    }
}

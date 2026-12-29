using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Dub;
namespace EnvironmentForge;

/// <summary>The main stage at night, twice: dub_festival in violet and emerald, dub_headline with everything switched on and turned to gold. Collision, spawns and bass pads are shared on purpose.</summary>
public static class DubFestival
{
    const double W = 30, Mid = 15, Horizon = 3.7;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;

    public static Location Festival(string root) => Build(root, "dub_festival", "Festival Night", false);
    public static Location Headline(string root) => Build(root, "dub_headline", "The Headliner", true);

    static Location Build(string root, string id, string name, bool hot)
    {
        var L = new Location(root, id, name, W); L.MaxRise = 3; PixelCanvas sky = Heaven(L, hot), far = Grounds(L, hot), mid = Frame(L, hot), near = Near(L, hot); var wheel = Wheel(hot); int wf = 16, ws = wheel.Width / wf;
        var wheelStill = L.NewLayer(.4); wheelStill.Blit(RustHaven.Cut(wheel, wf, 0), (int)Px(Mid, .4) - ws / 2, Y(HubY) - ws / 2);
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Floor(Rust.Behind(Mid, (sky, .92), (far, .7), (mid, .4), (wheelStill, .4), (near, 0)), hot ? 1.0 : 1.1, .62, 11, false, 10, 20)); L.Layer("foreground", -.25, 50, Fore(L, hot));
        L.Save("feather_wheel.png", wheel); L.Prop("feather_wheel", "feather_wheel.png", At(Mid, .4), HubY, -59, wf, hot ? 8 : 5, "center", parallax: .4);
        // Laser fans stay high over everybody
        L.Save("laser_fan.png", Lasers(hot)); L.Prop("laser_l", "laser_fan.png", At(8.6, .2), 5.9, -43, 24, hot ? 5 : 3.5, parallax: .2); L.Prop("laser_r", "laser_fan.png", At(21.4, .2), 5.9, -43, 24, hot ? 5 : 3.5, parallax: .2, flip: true);
        for (int r = 0; r < 3; r++) { double p = new[] { .45, .3, .12 }[r], y = new[] { 2.0, 1.0, -.15 }[r], end = 21 + 10 * (1 - p); int order = new[] { -56, -54, -50 }[r], n = 0; string f = $"crowd_{r + 1}.png"; L.Save(f, Crowd(r, hot)); for (double x = -1.5; x < end; x += 9.1) L.Prop($"crowd_{r + 1}_{n++}", f, x + 5, y, order, 8, (hot ? 9 : 4.5) + r % 2 * .7, parallax: p, flip: n % 2 == 0); }
        L.Save("balloons.png", Balloons(130, 170, 9, .85, (30, 52, 18, .02), (70, 28, 22, .42), (100, 74, 16, .7))); L.Prop("balloons_l", "balloons.png", At(8.2, .3), 4.0, -52, 16, 5, parallax: .3); L.Prop("balloons_r", "balloons.png", At(21.9, .3), 4.3, -52, 16, 4, parallax: .3, flip: true);
        L.Save("tower.png", Tower(hot)); L.Prop("tower_l", "tower.png", 3.1, 0, -30, 12, hot ? 14 : 8); L.Prop("tower_r", "tower.png", W - 3.1, 0, -30, 12, hot ? 14 : 8, flip: true);
        L.Save("stack.png", Stack()); L.Prop("stack_l", "stack.png", 5.5, 0, -12); L.Prop("stack_r", "stack.png", 24.5, 0, -12, flip: true);
        L.Save("rods.png", Rods()); L.Prop("rods", "rods.png", 15, 5.5, -12);
        L.Save("lamp_a.png", Lamp(190, 230, 14, 24, 14, 8, .19, hot ? 104 : 88, hot ? C("FFE0A0") : C("8FE0DC"))); L.Save("lamp_b.png", Lamp(190, 230, 22, 24, 12, 2, .19, hot ? 96 : 88, C("B48CFF"))); foreach (var (x, f, i) in new[] { (9.3, "a", 0), (20.7, "a", 1), (12.6, "b", 2), (17.4, "b", 3) }) L.Prop("lamp_" + i, $"lamp_{f}.png", x, 9.95, -13, 24, 3.5 + i % 2 * .5, "top-center", flip: i % 2 == 1);
        L.Save("pad.png", Pad()); L.Prop("pad_left", "pad.png", 10, 0, -3, 4, 12, loop: false, autoplay: false); L.Prop("pad_right", "pad.png", 20, 0, -3, 4, 12, loop: false, autoplay: false);
        if (hot)
        {
            // Slow blooms open and fade softly. The quick crackling ones are called bolt_, so the game can leave them out.
            L.Save("firework_teal.png", Firework(3, .52)); L.Save("firework_gold.png", Firework(8, -1)); L.Save("bolt_crackle.png", Crackle());
            foreach (var (x, y, f, fps, i) in new[] { (8.4, 7.9, "teal", 11, 0), (22.4, 7.6, "gold", 10, 1), (5.6, 8.3, "gold", 9, 2), (25.0, 8.5, "teal", 8, 3) }) L.Prop("firework_" + i, $"firework_{f}.png", At(x, .75), y, -78, 40, fps, "center", parallax: .75); L.Prop("bolt_crackle_0", "bolt_crackle.png", At(6.9, .75), 6.7, -77, 32, 12, "center", parallax: .75); L.Prop("bolt_crackle_1", "bolt_crackle.png", At(23.7, .75), 6.6, -77, 32, 10, "center", parallax: .75, flip: true);
            L.Save("confetti.png", Confetti(26, 4)); for (int i = 0; i < 4; i++) L.Prop("lava_confetti_" + i, "confetti.png", 3 + i * 8, -2.5, -14, 24, 9);
        }
        else { L.Save("motes.png", Rust.Dust(224, 160, 22, 3, C("BFF5EA"))); L.Prop("motes_l", "motes.png", 8.5, 4.2, -15, 24, 4); L.Prop("motes_r", "motes.png", 21.5, 4.2, -15, 24, 5, flip: true); }
        L.Save("edge_wall.png", EdgePost()); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(3, false, hot); L.Slices("stacktop", a, b, d); (a, b, d) = Deck(4, false, hot); L.Slices("bridge", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("stack_left", 3, 2.6, 5, "stacktop"); L.Platform("stack_right", 22, 2.6, 5, "stacktop"); L.Platform("truss", 11, 5.6, 8, "bridge");
        L.Doc.spawns = new() { ["player"] = new(6, 0), ["boss"] = new(22, 0), ["bossStage"] = new(15, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(15, 6.4, hot ? "#F2C66C" : "#4FC8B8", 9, .45); L.Light(5.5, 6, hot ? "#F2B63C" : "#8A5CF0", 5, .35); L.Light(24.5, 6, hot ? "#F2B63C" : "#8A5CF0", 5, .35); L.Light(15, 2.2, hot ? "#C08A5A" : "#4F7FC0", 9, .25); L.WriteJson(); return L;
    }

    const double HubY = 6.75;

    static PixelCanvas Heaven(Location L, bool hot)
    {
        var c = L.NewLayer(.92); Dub.Sky(c, hot ? Ramp("0A0718 150D2C 241442 3A1E56 54306A 7A5070") : Ramp("070816 0C0D28 12153E 1A2258 1E3A74 24628A"), Y(Horizon), hot ? 52 : 44, 1.1, .34); Glow(c, Px(Mid, .92), Y(5), 330, 150, hot ? C("D89A50") : C("2FA79E"), hot ? .34 : .3, 1); return c;
    }

    /// <summary>Festival islands and the last rows of people, far too many to count.</summary>
    static PixelCanvas Grounds(Location L, bool hot)
    {
        var c = L.NewLayer(.7); int w = c.Width, hz = Y(Horizon); var hill = hot ? Ramp("150D28 21143A 32204E 5A3E62") : Ramp("0B0E28 121A40 1A2C58 2C5878"); var mist = hill[2]; for (int x = 0; x < w; x++) { double h = 6 + 10 * Math.Max(0, Math.Sin(x / 58.0 + .6)) + 5 * Math.Max(0, Math.Sin(x / 25.0)); for (int y = hz - (int)h; y < 416; y++) c.Set(x, y, y == hz - (int)h ? hill[3] : Pick(hill, .5 - (y - hz) / 160.0, x, y)); }
        foreach (var (wx, r, m, hue) in new[] { (6.8, 34.0, Teal, .3), (9.3, 22.0, Violet, .05), (21.2, 24.0, Teal, .55), (23.4, 36.0, Violet, .1) }) { double cx = Px(wx, .7), by = hz - 3; var q = m.Select(z => Rgba.Lerp(z, mist, .3)).ToArray(); for (int j = -3; j <= 3; j++) Petal(c, new(cx + j * r * .1, by), j * 24, r * (1.12 - Math.Abs(j) * .1), r * .36, q, .36 + (j + 3) * .025, j + 9, Irid(hue + j * .04, .58)); c.Ellipse(new(cx, by - r * .14), r * .16, r * .22, C("FFE4A8")); for (int j = 0; j <= 14; j++) { double a = (j / 14.0 - .5) * Math.PI; Led(c, cx + Math.Sin(a) * r * 1.22, by - Math.Cos(a) * r * 1.22, hot ? C("FFDC86") : Irid(hue + j * .03, .55), .8, false); } }
        for (int k = 0; k < 1500; k++) { double v = Hash(k, 1, 14); int x = (int)(Hash(k, 2, 14) * w), y = hz - 2 + (int)(v * 60); double b = Hash(k, 3, 14); var q = Rgba.Lerp(mist, b < .3 ? Aqua : b < .55 ? Ultra : b < (hot ? .95 : .75) ? Amber : Emerald, .3 + .45 * Hash(k, 4, 14)); c.Set(x, y, q); if (v > .4) c.Set(x, y - 1, q); } return c;
    }

    // ---------- the big screen ----------
    /// <summary>LED wall: a wheel of feather eyes, one lamp every three pixels. Light runs slowly from the hub outwards.</summary>
    static PixelCanvas Wheel(bool hot) { int s = hot ? 342 : 315; double R = s / 2.0 - 2; return PixelCanvas.Strip(Frames(16, s, s, (c, _, t) =>
    {
        for (int j = 0; j < s / 3; j++) for (int i = 0; i < s / 3; i++) { double dx = (i * 3 + 1.5 - s / 2.0) / R, dy = (j * 3 + 1.5 - s / 2.0) / R; var q = WheelAt(dx, dy, t, hot ? 1 : .95, hot); if (q.A == 0) continue; double low = Math.Clamp((dy - .1) / .5, 0, 1); q = Rgba.Lerp(q, Night, .14 + low * .3); c.Rect(i * 3, j * 3, 3, 3, Rgba.Lerp(q, Abyss, .62)); c.Rect(i * 3, j * 3, 2, 2, q); }
    })); }

    /// <summary>What holds the screen: a round steel spider with lamp rings and two masts.</summary>
    static PixelCanvas Frame(Location L, bool hot)
    {
        var c = L.NewLayer(.4); double cx = Px(Mid, .4), cy = Y(HubY), R = hot ? 175 : 161; foreach (int s in new[] { -1, 1 }) { c.Limb(new(cx + s * 60, cy + 100), new(cx + s * 96, Y(1)), 6, 8, (t, k) => Pick(Shell, .3 - k * .12, 0, 0)); }
        c.Ellipse(new(cx, cy), R + 7, R + 7, (u, v) => { double d = Math.Sqrt(u * u + v * v) * (R + 7); int x = (int)(cx + u * R), y = (int)(cy + v * R); return d < R - 6 ? Night : d < R ? Shell[1] : d < R + 1.5 ? Gold[4] : d < R + 5.5 ? Pick(Shell, .42 - v * .2, x, y, .4) : Gold[2]; });
        // outer petals, one per lamp
        for (int k = 0; k < 36; k++) { double a = k * 10 + 5; Pt p = new Pt(cx, cy) + new Pt(0, -(R + 7)).Rotate(a); if (p.Y > Y(3)) continue; Petal(c, p, a, 26, 13, k % 2 == 0 ? Teal : hot ? Gold : Violet, .32, k, k % 2 == 0 ? Teal[5] : hot ? Gold[5] : Violet[5]); Led(c, p.X - 1, p.Y - 1, hot ? C("FFE9B0") : Aqua, .8, false); }
        c.Shade(0, Y(1.7), c.Width, 415, (x, y) => Pick(Shell, .14, x, y)); return c;
    }

    // ---------- the frame of the stage ----------
    /// <summary>Two giant lacquer tulips open to the sides; between them hang swags of lamps. The middle is free.</summary>
    static PixelCanvas Near(Location L, bool hot)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); foreach (int s in new[] { -1, 1 })
        {
            double X0(double x) => s < 0 ? X(x) : X(W - x); foreach (var (x, deg, len, wd, m, tone) in new[] { (.2, 27.0, 262.0, 52.0, Violet, .2), (-.4, 13.0, 300.0, 56.0, Teal, .2), (-.9, -1.0, 330.0, 60.0, Violet, .24) }) { double a = -s * deg; Pt root = new(X0(x), fy + 14); Petal(c, root, a, len, wd, m, tone, (int)len, m == Teal ? Teal[5] : hot ? Gold[4] : Violet[5]); Pt tip = root + new Pt(0, -len * .72).Rotate(a); Eye(c, tip.X, tip.Y, 21, a, hot ? .8 : .62); }
        }
        // ring beam overhead, drawn as shallow swags
        c.Shade(0, 0, w, Y(9.9), (x, y) => Pick(Shell, .16 + y / 160.0, x, y, .5)); c.Rect(0, Y(9.9), w, 2, Gold[5]); c.Rect(0, Y(9.9) + 2, w, 2, Gold[2]); for (int b = 0; b < w; b += 128) for (int x = 0; x < 128; x++) { double u = (x - 63.5) / 64, y = Y(9.9) + 3 + 22 * (1 - u * u); c.Rect(b + x, (int)y, 1, 2, Gold[3]); if (x % 10 == 5) Led(c, b + x, y + 2, hot ? C("FFDC86") : Irid(x / 200.0 + .1, .55), .85); }
        // front kerb: low, dark, round arches
        int ky = Y(.72); c.Shade(0, ky, w, fy, (x, y) => y == ky ? Gold[4] : y == ky + 1 ? Gold[2] : Math.Sqrt(Math.Pow((Neon.Wrap(x, 48) - 23.5) / 24, 2) + Math.Pow((y - fy) / 20.0, 2)) is > .82 and < .9 ? Teal[3] : Pick(Shell, .18 - (y - ky) / 200.0, x, y, .5)); Neon.Calm(c, 4, 1.2, .62, Night); return c;
    }

    /// <summary>Speaker tower with a crown of feathers.</summary>
    static PixelCanvas Tower(bool hot) => PixelCanvas.Strip(Frames(12, 150, 264, (c, _, t) =>
    {
        double push = (hot ? 2 : 1) * Math.Pow(Math.Max(0, Math.Sin(t * Tau)), 2), glow = hot ? .55 + .4 * Math.Max(0, Math.Sin(t * Tau)) : .5; Fan(c, 75, 60, 46, 62, 5, 9, hot ? .95 : .8, 1); Cab(c, 34, 44, 82, 36, 2, push, .92, hot ? Amber : Ultra, glow); Cab(c, 22, 80, 106, 88, 1, push, .86, hot ? Amber : Aqua, glow); Cab(c, 14, 168, 122, 96, 1, push * .5, .56, Teal[5], .35);
    }));

    static PixelCanvas Stack() { var c = new PixelCanvas(160, 83); Cab(c, 2, 14, 52, 69, 1, 0, .66, Violet[4], .3); Cab(c, 54, 14, 52, 34, 1, 0, .66, Teal[4], .3); Cab(c, 54, 48, 52, 35, 1, 0, .6, Teal[4], .3); Cab(c, 106, 14, 52, 69, 1, 0, .66, Violet[4], .3); return c; }

    static PixelCanvas Rods() { var c = new PixelCanvas(236, 156); foreach (int x in new[] { 6, 228 }) { c.Rect(x, 0, 2, 152, Gold[2]); c.Rect(x, 0, 1, 152, Gold[4]); for (int y = 14; y < 150; y += 34) c.Ellipse(new(x + 1, y), 4, 4, (u, v) => u + v < -.3 ? Gold[6] : Gold[3]); } return c; }

    static PixelCanvas Lasers(bool hot) => PixelCanvas.Strip(Frames(24, 300, 130, (c, _, t) =>
    {
        int n = hot ? 7 : 5; Pt o = new(70, 126); for (int k = 0; k < n; k++) { double a = -34 + k * (hot ? 15 : 18) + Math.Sin(t * Tau + k * .5) * 9; Pt d = new Pt(0, -1).Rotate(a); var q = hot ? (k % 2 == 0 ? C("F2C85A") : C("3FD89A")) : k % 2 == 0 ? C("2FC896") : C("9A62F0"); for (double j = 6; j < 330; j += .5) { Pt p = o + d * j; int x = (int)Math.Floor(p.X), y = (int)Math.Floor(p.Y); if (!c.Inside(x, y)) break; double f = Math.Min(1, Math.Min(y / 40.0, (299 - x) / 60.0)) * (1 - j / 400); if (f <= 0) continue; Put(c, x, y, q.WithAlpha((byte)(170 * f))); if (c.Get(x + 1, y).A == 0) c.Set(x + 1, y, q.WithAlpha((byte)(60 * f))); if (c.Get(x - 1, y).A == 0) c.Set(x - 1, y, q.WithAlpha((byte)(60 * f))); } }
        c.Ellipse(o, 6, 4, (u, v) => v < -.4 ? Shell[6] : Shell[3]);
    }));

    // ---------- headliner only ----------
    /// <summary>One slow firework: rises, opens round like a flower, sinks and fades. No flash. hue under 0 is gold.</summary>
    static PixelCanvas Firework(int seed, double hue) => PixelCanvas.Strip(Frames(40, 160, 160, (c, i, _) =>
    {
        if (i < 7) { double y = 158 - i * 12.5; for (int j = 0; j < 9; j++) c.Set(80 + (int)(Math.Sin((y + j) * .1) * 1.4), (int)y + j, C("FFDC86").WithAlpha((byte)(190 - j * 20))); return; } if (i > 33) return;
        double a = (i - 7) / 26.0, open = 1 - Math.Pow(1 - a, 3), fade = Math.Min(1, (i - 6) / 4.0) * Math.Pow(1 - a, .8); foreach (var (ring, n, r) in new[] { (0, 12, .42), (1, 18, .72), (2, 26, 1.0) }) for (int k = 0; k < n; k++)
        {
            double an = (k + ring * .5 + Hash(k, ring, seed) * .3) / n * Tau, len = 66 * r * open; for (int j = 0; j < 9; j++) { double q = len - j * (1.2 + 3 * (1 - a)); if (q < 2) break; double x = 80 + Math.Cos(an) * q, y = 76 + Math.Sin(an) * q + a * a * 15 * r; var col = hue < 0 ? Rgba.Lerp(C("F2B63C"), C("FFF0C0"), ring == 1 ? .5 : .1) : Irid(hue + ring * .16, .6); double al = fade * (1 - j / 9.0); if (al > .05) c.Set((int)x, (int)y, col.WithAlpha((byte)(225 * al))); if (j == 0 && al > .3) { c.Set((int)x + 1, (int)y, col.WithAlpha((byte)(200 * al))); c.Set((int)x, (int)y + 1, col.WithAlpha((byte)(160 * al))); } }
        }
    }));

    static PixelCanvas Crackle() => PixelCanvas.Strip(Frames(32, 120, 120, (c, i, _) => { if (i > 11) return; double a = i / 11.0; if (i < 3) Halo(c, 60, 60, 34 - i * 6, C("FFF0C0"), 150 - i * 40, 5); for (int k = 0; k < 60; k++) { if (Hash(k, i, 3) < .35 + a * .4) continue; double an = Hash(k, 1, 4) * Tau, r = Math.Sqrt(Hash(k, 2, 4)) * 52 * (1 - Math.Pow(1 - a, 2) * .8); int x = (int)(60 + Math.Cos(an) * r), y = (int)(60 + Math.Sin(an) * r); var q = k % 3 == 0 ? Aqua : C("FFE9B0"); c.Rect(x, y, 2, 2, q.WithAlpha((byte)(240 * (1 - a * .6)))); } }));

    /// <summary>Paper petals turning as they fall, faint once they are among the fighters. The pattern repeats after half its height, so a loop is one half.</summary>
    static PixelCanvas Confetti(int n, int seed) => PixelCanvas.Strip(Frames(24, 256, 416, (c, _, t) =>
    {
        for (int k = 0; k < n; k++) { double p = Hash(k, 1, seed), x = 12 + Hash(k, 2, seed) * 232 + Math.Sin((t + p) * Tau) * 7, y0 = Frac(Hash(k, 3, seed) + t) * 208, turn = Math.Cos((t * 2 + p) * Tau), a = Hash(k, 4, seed) * 180 + Math.Sin((t + p) * Tau) * 40; var q = new[] { C("F2B63C"), C("1FC98B"), C("A45CFF"), C("4FE8E0"), C("FFDC86") }[k % 5]; if (turn < 0) q = Rgba.Lerp(q, Night, .4); foreach (int o in new[] { 0, 208, 416 }) { double y = y0 + o - 4; double al = y < Y(5) ? .9 : y < Y(3.6) ? .5 : .24; c.Ellipse(new(x, y), 3, Math.Max(.8, 1.9 * Math.Abs(turn)), q.WithAlpha((byte)(255 * al)), a); } }
    }));

    static PixelCanvas Fore(Location L, bool hot)
    {   // Front row from behind: round heads, a few feathers in the hair
        var c = L.NewLayer(-.25); int w = c.Width; var f = new PixelCanvas(w, Location.H); var d = C("04040B"); for (int x = 0; x < w; x++) { f.Rect(x, 0, 1, (int)(11 + 8 * Math.Abs(Math.Sin(x * Math.PI / 80))), d); f.Rect(x, 408, 1, 8, d); }
        for (int i = 0; i * 58 < w + 40; i++) { double x = i * 58 + Hash(i, 1, 55) * 22, y = Y(-1.78) + Hash(i, 2, 55) * 8; f.Ellipse(new(x, y), 10, 11, d); f.Ellipse(new(x, y + 24), 22, 15, d); double h = Hash(i, 3, 55); if (h < .3) for (int k = -1; k <= 1; k++) { Pt a = new(x + k * 3, y - 9), b = a + new Pt(0, -13).Rotate(k * 24); f.Limb(a, b, 1, 2.4, d); } else if (h < .55) foreach (int s in new[] { -1, 1 }) f.Ellipse(new(x + s * 9, y - 9), 5, 5, d); }
        f.Rim(0, -1, hot ? C("5A4030") : C("1F4450")); c.Blit(f, 0, 0); return c;
    }
}

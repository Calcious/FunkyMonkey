using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>The lobby of his tower: marble, gold, no dust, nobody there. Everything he ever took stands in glass cases with a price on it, and one case is still empty.</summary>
public static class MainLounge
{
    const double W = 30, Mid = 15, D = .5, P = .15;
    /// <summary>Where the nine cases stand; the last one is lit and empty.</summary>
    public const double Case0 = 12.7, CaseStep = 1.2, EmptyCase = 22.45, Gate = 26.7;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba Calm = C("8D9DB8");

    public static Location Build(string root)
    {
        var L = new Location(root, "main_lounge", "Mainstream Tower, Lobby", W); PixelCanvas hall = Hall(L), wall = Wall(L), near = Near(L);
        L.Layer("hall", D, -100, hall); L.Layer("wall", P, -70, wall); L.Layer("near", 0, -40, near);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (hall, D), (wall, P), (near, 0)), Tiles, Below, White, C("B9C7DA"), .42, .92)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("escalator.png", Escalator()); L.Prop("escalator", "escalator.png", 11.4, 0, -30, 8, 9);
        L.Save("lift_gate.png", Lift(false)); L.Save("lift_gate_idle.png", Lift(true)); L.Prop("arena", "lift_gate.png", Gate, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "lift_gate_idle.png");
        L.Save("great_record.png", GreatRecord()); L.Prop("great_record", "great_record.png", 15.0, 10.6, -45, 24, 7, "top-center");
        L.Save("empty_case.png", EmptyLight()); L.Prop("empty_case", "empty_case.png", EmptyCase, 0, -18, 16, 6);
        L.Save("glints.png", Glints(256, 180, 9, 24, 4)); L.Prop("glints_a", "glints.png", 6, 6.3, -39, 24, 6, "center"); L.Prop("glints_b", "glints.png", 20, 6.6, -39, 24, 5, "center", flip: true);
        Walls(L, W, (a, x, y) => { int k = Wrap(y + 20, 128); if (a == 0) return White; if (k < 8) return Metal(k / 4.0 - 1, x, y); if (a is 14 or 19) return Gilt[2]; if (a is > 14 and < 19) return Gilt[a == 16 ? 6 : 4]; return Pick(Cold, .74 - a * .009 + Vein(x + 300, y, 8), x, y, .4); });
        Deck(L, "step", 16, White, Gilt[5], (e, x, y) => e < (y - 2) * .8 ? Rgba.Clear : y < 5 ? Metal((y - 2) / 1.5 - 1, x, y) : y == 5 ? Cold[1] : Pick(Cold, .66 - (y - 6) * .035 + Vein(x, y, 3), x, y, .3));
        Deck(L, "balcony", 24, White, Gilt[5], (e, x, y) => e < Math.Max(0, y - 14) ? Rgba.Clear : y < 6 ? Metal((y - 2) / 2.0 - 1, x, y) : y == 6 ? Cold[1] : y < 18 ? Pick(Cold, .72 - (y - 7) * .02 + Vein(x, y, 5) + (Wrap(x, 64) == 0 ? -.3 : 0), x, y, .3) : y == 18 ? Gilt[4] : Pick(Cold, .34, x, y, .3));
        L.Platform("floor", 0, 0, W, null); L.Platform("step_1", 9.2, 1.3, 2, "step"); L.Platform("step_2", 11.3, 2.6, 2, "step"); L.Platform("gallery", 13.4, 3.9, 8, "balcony"); L.Platform("walk_left", 2.5, 3.6, 5, "balcony"); L.Platform("walk_high", 8, 6.2, 4, "balcony"); L.Platform("walk_right", 19.4, 6.4, 4, "balcony");
        L.Doc.spawns = new() { ["player"] = new(1.8, 0), ["gate"] = new(Gate, 0), ["gateTrigger"] = new(25.1, 0), ["exit"] = new(.6, 0) };
        L.Light(5, 6, "#FFFFFF", 6, .35); L.Light(15, 8, "#FFE9B0", 6, .4); L.Light(EmptyCase, 1.6, "#FFE9B0", 3, .7); L.Light(Gate, 3, "#FFC83D", 5, .5); L.WriteJson(); return L;
    }

    /// <summary>Behind the wall: a hall so high that the floors above disappear in light. The same gallery again and again.</summary>
    static PixelCanvas Hall(Location L)
    {
        var c = L.NewLayer(D); int w = c.Width; double cx = Px(Mid, D); c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double wy = Location.Top - y / 32.0, up = Math.Clamp((wy - 1) / 9, 0, 1), dx = (x - cx) / 420.0; int k = Wrap(y, 62), bay = Wrap(x - (int)cx + 4000, 84); double t = .50 + up * .34 - Math.Abs(dx) * .05;
            if (k < 4) return Pick(Cold, t + .14, x, y, .3); if (k == 4) return Old[5]; if (k is 5 or 6) return Pick(Cold, t - .16, x, y); if (k is > 40 and < 43) return Old[6]; if (k > 42 && bay % 7 == 0) return Pick(Cold, t - .1, x, y); if (bay < 10) return Pick(Cold, t + .08 - bay * .022, x, y, .4);
            // tall windows at the back of each floor, and thin people nowhere
            bool pane = bay is > 18 and < 76 && k < 41; return Pick(Cold, pane ? t + .16 + (Wrap(x + y, 58) < 9 ? .06 : 0) - (bay is 46 or 47 ? .2 : 0) : t - .05, x, y, .6);
        });
        for (int g = -1; g <= 1; g++) Pop.Beam(c, cx + g * 230 - 90, -20, -24, 460, 30, 74, White, 120, .7, paint: true); return c;
    }

    // ---------- the wall ----------
    static readonly double[] Openings = { 5.0, 15.0, 24.6 };
    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width; c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double wy = Location.Top - y / 32.0; foreach (double o in Openings) { double hw = (o == 15 ? 2.7 : 2.2) * 32, u = Math.Abs(x + .5 - Px(o, P)); double e = Math.Min(hw - u, Math.Min(9.7 - wy, wy - 4.25) * 32); if (e > 0) return Rgba.Clear; if (e > -5) return Metal((e + 5) / 2.5 - 1, x, y); if (e > -7) return Cold[2]; }
            if (wy < 3.75) { double s = Wrap(x, 128); if (wy > 3.6) return Gilt[wy > 3.68 ? 6 : 3]; if (wy < .42) return wy > .36 ? Gilt[4] : Pick(Slate, .52 + Vein(x, y, 7), x, y, .4); double e = Math.Min(Math.Min(s, 127 - s), Math.Min(3.6 - wy, wy - .42) * 32); if (e < 1) return Cold[2]; if (e is > 9 and < 11) return s < 64 ? Cold[5] : Cold[3]; return Pick(Cold, .57 - (3.6 - wy) * .028 + Vein(x + ((int)Math.Floor(x / 128.0)) * 331, y, 3) + (e < 9 ? .02 : 0), x, y, .5); }
            int row = y / 72, sx = x + row * 56; double f = Math.Min(Wrap(sx, 112), Wrap(y, 72)); return f < 1 ? Cold[4] : Pick(Cold, .82 - (9.7 - wy) * .012 + Vein(sx + (sx / 112) * 211, y + row * 97, 5), x, y, .5);
        });
        foreach (double x in new[] { .2, 9.1, 20.9, 29.8 }) Pillar(c, Px(x, P) - 24, Px(x, P) + 24, Y(10.2), Y(.02), Cold, Gilt, .72, (int)(x * 7));
        // gold records, all the same distance apart
        int k = 0; foreach (double x in new[] { 10.7, 19.3 }) for (int j = 0; j < 3; j++) Framed(c, Px(x, P) - 23, Y(9.4 - j * 1.75), 46, 50, Shade, Gilt, .56, k++, j * .2);
        foreach (double x in new[] { 1.7 }) for (int j = 0; j < 3; j++) Framed(c, Px(x, P) - 21, Y(9.4 - j * 1.75), 42, 48, Shade, Gilt, .56, k++, j * .3);
        Neon.Calm(c, 3.6, 2.2, .72, Calm); return c;
    }

    // ---------- the eight, for sale ----------
    /// <summary>What he took from each of them. x, y: middle of the glass, about 24 pixels of room.</summary>
    static void Trophy(PixelCanvas c, int kind, double x, double y)
    {
        var o = new PixelCanvas(40, 40); Pt P(double a, double b) => new(20 + a, 20 + b); switch (kind)
        {
            case 0: foreach (int g in new[] { -1, 1 }) { var p = new[] { P(g * 2, 6), P(g * 6, 2), P(g * 8.4, -4), P(g * 7, -10), P(g * 4, -11) }; for (int i = 0; i < 4; i++) o.Limb(p[i], p[i + 1], 3.2 - i * .7, 2.6 - i * .7, (t, s) => Frac(t * 2) < .3 ? C("5E4632") : Pick(Ramp("5E4632 8E6E52 C8A67C EAD2A4"), .6 - s * .4, 0, 0, 0)); } o.Rect(16, 24, 8, 6, C("6D7285")); o.Rect(16, 24, 8, 1, C("A8B0C4")); break;
            case 1: for (int i = 0; i < 6; i++) o.Limb(P(-9 + i * 3, 9 - i * 3.4), P(-2 + i * 2.4, 8 - i * 3.6), 1.5, .8, i % 2 == 0 ? C("38E8FF") : C("B45CFF")); o.Limb(P(-10, 11), P(9, -11), 1.2, .6, C("E8FDFF")); break;
            case 2: o.Limb(P(-7, 9), P(7, -10), 2.2, 1.7, C("8A5A3C")); o.Limb(P(-8, 8), P(-5, 5), 6, 4, (t, s) => s < 0 ? C("7E8C78") : C("566658")); o.Limb(P(6, -11), P(9, -12), 2.6, 2.2, C("4A4440")); o.Line(P(-7, 7), P(7, -11), C("D8D4C4")); o.Limb(P(1, 1), P(3, 3), .6, .6, C("D07A3C")); break;
            case 3: o.Limb(P(0, 12), P(0, -2), 1, 1, C("C8A648")); o.Ellipse(P(0, -4), 7.5, 9.5, C("1FA88C")); o.Ellipse(P(0, -3), 5, 6.5, C("6A3CC8")); o.Ellipse(P(0, -2), 3, 3.6, C("30D8F0")); o.Ellipse(P(0, -1.5), 1.4, 1.8, C("0E1430")); break;
            case 4: o.Limb(P(-5, 11), P(2, -4), 1.7, 1.7, (t, s) => Frac(t * 3) < .14 ? C("50701F") : s < 0 ? C("FFD98A") : C("C08A2C")); o.Ellipse(P(4, -8), 5, 5.4, (u, v) => ((int)(u * 5 + 20) + (int)(v * 5 + 20)) % 2 == 0 ? C("FFE9A8") : C("B07A24")); break;
            case 5: o.Ellipse(P(0, 0), 11, 11, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? C("C4CCC8") : d is > .55 and < .64 ? C("5C6864") : Pick(Ramp("5C6864 8C9894 B4C0BA DCE6E0"), .55 - u * .3 - v * .3, (int)(u * 11), (int)(v * 11), .2); }); o.Rect(16, 18, 8, 3, C("48524E")); o.Limb(P(4, 6), P(8, 3), .8, .8, C("8CE040")); break;
            case 6: o.Ellipse(P(0, -2), 9.5, 9.5, C("E6DCF8")); o.Ellipse(P(3.5, -4), 8.4, 8.4, Rgba.Clear); o.Shade(8, 6, 32, 30, (a, b) => { double u = a - 23.0, v = b - 16.0; return u * u + v * v < 66 ? C("4A3C78") : Rgba.Clear; }); foreach (int g in new[] { -1, 1 }) { o.Limb(P(-g * 9, 11), P(g * 8, -10), 1.1, .5, C("1A1626")); o.Limb(P(-g * 9.5, 11.5), P(-g * 6, 7.4), 1.4, 1.4, C("8A5CD8")); } break;
            default: for (int i = 0; i < 5; i++) { double a = -44 + i * 22; Pt t = new Pt(0, -13).Rotate(a), n = new Pt(2.6, 0).Rotate(a); o.Poly(new[] { P(0, 8), P(t.X - n.X, 8 + t.Y - n.Y), P(t.X * 1.18, 8 + t.Y * 1.18), P(t.X + n.X, 8 + t.Y + n.Y) }, new[] { C("FF69BA"), C("FFC0E4"), C("8CD8FF"), C("FFC0E4"), C("FF69BA") }[i]); } o.Ellipse(P(0, 8), 2.4, 2.4, C("FFD700")); break;
        }
        o.Outline(C("26304A")); c.Blit(o, (int)x - 20, (int)y - 20);
    }
    /// <summary>White plinth, glass box, small label with a bar code. x is the middle in pixels.</summary>
    static void Case(PixelCanvas c, int x, int foot, int kind, int hw = 16, int glass = 40)
    {
        int top = foot - 32; c.Shade(x - hw, top, x + hw - 1, foot - 1, (a, b) => { int j = b - top; if (j < 2) return White; if (j == 2) return Gilt[4]; if (b > foot - 4) return Gilt[b == foot - 3 ? 5 : 2]; return Pick(Cold, .84 - (a - x + hw) / (hw * 2.0) * .22, a, b, .3); }); c.Rect(x + hw, top + 2, 1, 30, Cold[2]); c.Rect(x - hw - 1, top + 2, 1, 30, Cold[3]);
        c.Rect(x - 9, top + 8, 18, 13, White); c.Rect(x - 9, top + 20, 18, 1, Cold[3]); for (int i = 0; i < 14; i++) if (Hash(i, kind, 5) > .42) c.Rect(x - 7 + i, top + 10, 1, 6, Shade[2]); c.Rect(x - 7, top + 18, 8, 1, Cold[2]); c.Rect(x + 3, top + 17, 4, 2, Gilt[4]);
        int g0 = top - glass; c.Shade(x - hw + 2, g0, x + hw - 3, top - 1, (a, b) => { int e = Math.Min(a - (x - hw + 2), x + hw - 3 - a); if (e == 0 || b == g0) return Cold[7]; if (b < g0 + 3) return Gilt[b == g0 + 1 ? 6 : 3]; double u = (a - x) / (double)hw; return Pick(Slate, .62 - (b - g0) / 260.0 - Math.Abs(u) * .1, a, b, .4); });
        if (kind >= 0) { c.Ellipse(new(x, top - 4), 10, 2.4, Slate[3]); Trophy(c, kind, x, top - glass / 2.0 + 1); c.Shade(x - hw + 3, g0 + 3, x + hw - 4, top - 1, (a, b) => Wrap(a + b - x - g0, 47) is < 5 or (> 7 and < 9) ? White.WithAlpha(64) : Rgba.Clear); }
    }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int fy = Y(0);
        // his face, larger than the desk under it
        Portrait(c, X(3.25), Y(3.0) + 6, 50, 66, 2, Gilt, .9, Calm); Portrait(c, X(7.4), Y(3.0) + 6, 46, 62, 1, Gilt, .9, Calm); Portrait(c, X(4.0), Y(9.0), 76, 122, 0, Gilt); Portrait(c, X(20.1), Y(9.35), 72, 84, 2, Gilt);
        foreach (var (x, y) in new[] { (4.3, 9.0), (6.0, 9.0), (20.4, 9.35), (22.0, 9.35) }) c.Rect(X(x), 0, 1, Y(y), Gilt[3]);
        // reception: a long block of marble with a gold band, one bell, one book, one orchid, nobody
        int a0 = X(3.3), a1 = X(8.2), t0 = Y(1.36); c.Shade(a0, t0, a1, fy - 1, (x, y) => { int j = y - t0, r = 12; double u = Math.Min(x - a0, a1 - x); if (j < 5) return Metal(j / 2.5 - 1, x, y); if (j == 5) return Cold[1]; double bend = u < r ? (r - u) / r * .22 : 0; if (j is > 28 and < 33) return Metal((j - 29) / 1.5 - 1, x, y, Gilt, .9); return Pick(Cold, (y > fy - 5 ? .3 : .78) - bend - j * .003 + Vein(x, y, 21), x, y, .4); });
        Record(c, (a0 + a1) / 2.0, t0 + 23, 15, Gilt, Skin, .56); c.Ellipse(new(X(4.3), t0 - 3), 6, 5, (u, v) => v > .3 ? Rgba.Clear : Metal(u, (int)(u * 6), (int)(v * 5))); c.Rect(X(4.3) - 7, t0 - 2, 14, 2, Gilt[2]); c.Rect(X(4.3) - 1, t0 - 10, 2, 3, Gilt[6]);
        c.Shade(X(5.2), t0 - 22, X(5.2) + 30, t0 - 3, (x, y) => { int i = x - X(5.2), j = y - t0 + 22; return i is 0 or 30 || j is 0 or 19 ? Cold[7] : Pick(Slate, .3 - j / 90.0, x, y, .3); }); c.Rect(X(5.2) + 10, t0 - 3, 11, 3, Cold[5]);
        for (int i = 0; i < 3; i++) { double b = X(7.3) + i * 4; c.Limb(new(X(7.4), t0 - 12), new(b + 3, t0 - 26 - i * 4), .8, .6, Bottle[5]); c.Ellipse(new(b + 4, t0 - 27 - i * 4), 3.4, 2.8, White); c.Set((int)b + 4, t0 - 27 - i * 4, Gilt[5]); } c.Shade(X(7.4) - 5, t0 - 13, X(7.4) + 5, t0 - 1, (x, y) => Metal((x - X(7.4)) / 5.5, x, y));
        // posts that hold the gallery and the cases between them
        foreach (double x in new[] { 13.6, 21.2 }) c.Shade(X(x) - 5, Y(3.9) + 20, X(x) + 5, fy - 1, (i, y) => y > fy - 6 || y < Y(3.9) + 26 ? Metal((i - X(x)) / 5.5, i, y) : Pick(Cold, .78 - (i - X(x) + 5) * .05, i, y, .3));
        c.Shade(X(13.7), Y(3.9) + 24, X(21.1), Y(3.9) + 25, (x, y) => C("FFF6D6")); for (int k = 0; k < 8; k++) { int x = X(Case0 + .55 + k * .98); Pop.Beam(c, x, Y(3.9) + 26, 0, 60, 3, 16, White, 70, 1.2, true); }
        for (int k = 0; k < 8; k++) Case(c, X(14.05 + k * .97), fy, k, 13, 36);
        // the board behind the empty case
        int bx = X(EmptyCase); Sign(c, "COMING", bx, Y(4.2), 9, Slate[1], Cold[6], .45, .1); Sign(c, "SOON", bx, Y(4.2) + 13, 9, Slate[1], Cold[6], .45, .1);
        // wires of the walkways, thin and gold
        foreach (var (a, b, y) in new[] { (2.5, 7.5, 3.6), (8.0, 12.0, 6.2), (19.4, 23.4, 6.4) }) foreach (double x in new[] { a + .3, b - .3 }) { c.Rect(X(x), 0, 1, Y(y), Gilt[5]); c.Rect(X(x) + 1, 0, 1, Y(y), Gilt[2]); }
        // name of the house over the lift
        int q0 = X(Gate) - 92, q1 = X(Gate) + 92; c.Shade(q0, 0, q1, fy - 1, (x, y) => { int e = Math.Min(x - q0, q1 - x); if (e < 2) return Cold[8]; if (e is > 9 and < 12) return Gilt[e == 10 ? 5 : 2]; double lit = Math.Clamp(1 - Math.Abs(y - Y(7.6)) / 170.0, 0, 1) * .12; return Pick(Cold, .56 + lit + Vein(x, y, 31), x, y, .4); });
        Sign(c, "MAINSTREAM", X(Gate), Y(8.0), 13, Gilt[5], Gilt[1], .36, .12); return c;
    }
    /// <summary>The ninth case, taller, with its own light: nothing in it yet. 64 x 112, 16 frames, breathing slowly.</summary>
    static PixelCanvas EmptyLight() => PixelCanvas.Strip(Frames(16, 72, 112, (c, i, t) =>
    {
        const int x = 36, foot = 112; double on = .75 + .25 * Math.Cos(t * Tau); Case(c, x, foot, -1, 20, 58); int top = foot - 32, g0 = top - 58; c.Shade(x - 17, g0 + 3, x + 16, top - 1, (a, b) => { double u = Math.Abs(a + .5 - x), v = (b - g0) / 58.0, w = 5 + v * 12; double k = u < w ? (1 - u / w * .5) * on * (1 - v * .35) : 0; return Rgba.Lerp(Pick(Slate, .52 - v * .1, a, b, .4), C("FFF2C8"), Rust.Step(k * .85, a, b, 6)); });
        c.Ellipse(new(x, top - 3), 14, 3, C("FFFBEA")); c.Ellipse(new(x, top - 3), 9, 1.8, Gilt[6]); c.Limb(new(x, top - 4), new(x, top - 12), 1, 1, Gilt[4]); c.Limb(new(x - 4, top - 13), new(x + 4, top - 13), 1.2, 1.2, Gilt[5]); c.Rect(x - 4, g0 - 3, 8, 3, Gilt[4]); c.Shade(x - 17, g0 + 3, x + 16, top - 1, (a, b) => Wrap(a + b, 61) is < 6 or (> 9 and < 11) ? White.WithAlpha(90) : Rgba.Clear); Halo(c, x, g0 + 26, 44, C("FFE9A8"), (int)(74 * on), 5);
    }));

    /// <summary>Stairs that carry you up whether you want it or not. 176 x 172, 8 frames.</summary>
    static PixelCanvas Escalator() => PixelCanvas.Strip(Frames(8, 176, 172, (c, i, t) =>
    {
        const int foot = 172; const double x0 = 18, x1 = 150, rise = 125; double H(double x) => rise * Math.Clamp((x - x0) / (x1 - x0), 0, 1); double off = t * 16; c.Shade(0, 0, 175, 171, (x, y) =>
        {
            double up = foot - y, s = H(x), step = x > x0 && x < x1 ? H(x0 + Math.Floor((x - x0 - off) / 16 + 1) * 16 + off) : s; double rail = s + 36 - (x < 6 ? 3 : 0); if (up > rail + 2 || up < s - 26 && x > 30 && up > 0 && x < 176 && up < s - 26) return Rgba.Clear;
            if (up > rail - 3) return up > rail ? Slate[4] : Slate[1]; if (up > step + 1) return x is < 3 or > 172 ? Rgba.Clear : (Wrap(x + y * 2, 60) < 8 ? White : Cold[6]).WithAlpha((byte)(Wrap(x + y * 2, 60) < 8 ? 100 : 60)); if (up > step - 1) return Gilt[6]; if (up > s - 14) { int k = Wrap((int)(x - off), 16); return Pick(Slate, k == 0 ? .2 : .42 + (k & 1) * .1, x, y, .2); } if (up > s - 17) return Gilt[5]; if (up > s - 18) return Gilt[2]; return Pick(Cold, .56 + (up - s + 26) * .012, x, y, .4);
        });
    }));

    /// <summary>One record, as big as a car, turning over the hall. 128 x 170, 24 frames.</summary>
    static PixelCanvas GreatRecord() => PixelCanvas.Strip(Frames(24, 136, 172, (c, i, t) => { double s = Math.Cos(t * Tau), q = Math.Max(.07, Math.Abs(s)); c.Rect(67, 0, 1, 42, Gilt[5]); c.Rect(68, 0, 1, 42, Gilt[2]); if (Math.Abs(s) < .98) c.Ellipse(new(68 + 5 * Math.Sin(t * Tau * 1) * Math.Sign(s + .001), 105), 63 * q, 63, Gilt[1]); Record(c, 68, 105, 63, Gilt, Skin, .52 + .08 * s, t * Tau * .5, q); if (q > .95) Pop.Glint(c, 46, 72, 7, White, Ivory); }));

    /// <summary>The way up: a gold door as tall as three of him, with one record across both leaves. 160 x 224, 12 frames.</summary>
    static PixelCanvas Lift(bool idle) => PixelCanvas.Strip(Frames(12, 160, 224, (c, f, t) =>
    {
        double open = idle ? 1 : Pop.Soft(0, 1, Math.Max(0, (f - 1.5) / 9.5)); const int x0 = 22, x1 = 138, y0 = 44, foot = 224; int half = (x1 - x0) / 2, sl = (int)(open * (half - 6)); c.Shade(0, 0, 159, 223, (x, y) =>
        {
            if (x >= x0 && x < x1 && y >= y0)
            {   // leaves
                bool left = x < 80; int lx = left ? x + sl : x - sl; bool leaf = left ? lx < 80 : lx >= 80; if (leaf)
                {
                    int e = left ? 79 - lx : lx - 80, a = lx - x0, b = y - y0; if (e == 0) return Gilt[1]; if (e < 3) return Gilt[6]; double dx = lx + .5 - 80, dy = y + .5 - 128, d = Math.Sqrt(dx * dx + dy * dy); if (d < 44) { double an = Math.Atan2(dy, dx), s = Math.Pow(Math.Abs(Math.Cos(an + .85)), 6); if (d > 42) return Gilt[7]; if (d > 40) return Gilt[1]; if (d < 13) return d > 11 ? Gilt[1] : Pick(Skin, .62 - dy * .02, x, y, .2); return Pick(Gilt, .44 + s * .5 + ((int)d % 3 == 0 ? -.16 : 0), x, y, .3); }
                    if (d < 47) return Gilt[2]; double ray = Frac(Math.Atan2(dy, dx) / Tau * 32); return Pick(Gilt, (ray < .5 ? .58 : .42) + (110 - b) * .0012 + (Wrap(lx + b, 130) < 15 ? .1 : 0), x, y, .3);
                }
                // the cabin: mirrors, light from above, his picture
                double v = (y - y0) / 180.0, u = (x - 80) / 58.0; if (y > 214) return Pick(Slate, .46 + (Wrap(x, 14) == 0 ? .1 : 0), x, y, .2); if (y < y0 + 8) return Math.Abs(u) < .7 ? White : Champagne; if (Math.Abs(y - 158) < 2) return Gilt[y == 157 ? 6 : 3]; bool side = Math.Abs(u) > .62; double pulse = idle ? .03 * Math.Cos(t * Tau) : 0; return Pick(Old, .78 - v * .42 - (side ? .16 : 0) + pulse + (Wrap(x + y, 50) < 7 ? .07 : 0) - (Math.Abs(Math.Abs(u) - .62) < .02 ? .3 : 0), x, y, .5);
            }
            // frame: steps of marble and gold, a fan on top
            int m = Math.Min(x, 159 - x); if (y >= y0) { return m < 1 ? White : m < 9 ? Pick(Cold, .84 - m * .02 + Vein(x, y, 14), x, y, .3) : m == 9 ? Cold[2] : m < 17 ? Metal((m - 10) / 3.5 - 1, x, y) : m == 17 ? Gilt[1] : Pick(Slate, .3, x, y, .2); }
            double fx = x + .5 - 80, fy = y + .5 - 44, fd = Math.Sqrt(fx * fx / 3.2 + fy * fy); if (fd > 42.5) return Rgba.Clear; if (fd > 38) return Metal((fd - 38) / 2.2 - 1, x, y); if (y > 38) return Metal((y - 38) / 3.0 - 1, x, y); double an2 = Math.Atan2(-fy, fx / 1.79) / Math.PI; if (fd < 9) return Pick(Skin, .6 - fd * .03, x, y, .2); double r2 = Frac(an2 * 12); return r2 < .1 ? Gilt[1] : Pick(Cold, r2 < .55 ? .86 : .7, x, y, .2);
        });
        // floor pointer: it runs up while the door opens
        double ang = idle ? 1 : f / 11.0; Pt o = new(80, 40), d1 = new(-Math.Cos(ang * Math.PI) * 56, -Math.Sin(ang * Math.PI) * 30); c.Limb(o, o + d1, 2, .8, Ink); c.Limb(o, o + d1 * .96, 1, .6, Gilt[5]); if (open > .55 && !false) Mantis2(c, open);
    }));
    static void Mantis2(PixelCanvas c, double open) { var o = new PixelCanvas(48, 62); Portrait(o, 0, 0, 48, 62, 0, Gilt); int w = (int)(48 * Math.Min(1, (open - .5) * 2)); for (int y = 0; y < 62; y++) for (int x = 24 - w / 2; x < 24 + w / 2; x++) c.Set(56 + x, 78 + y, o.Get(x, y)); }

    static Rgba Tiles(int x, int d)
    {   // big slabs in perspective from the middle of the hall
        double cx = X(Mid), k = 1 + d * .012, u = (x - cx) / k / 96; int id = (int)Math.Floor(u); double e = Frac(u) * 96; if (d == 0 || e < 1.2 || d == 17) return Cold[4]; return Pick(Cold, (Wrap(id, 2) == 0 ? .74 : .66) - d * .003 + Vein(x + id * 91, d * 3 + 40, 11), x, d, .4);
    }
    static Rgba Below(int x, int y) { if (y < 40) return Metal((y - 32) / 4.0 - 1, x, y); if (y == 40) return Cold[1]; int k = Wrap(x, 96); if (k < 2) return Cold[2]; return Pick(Slate, .6 - (y - 40) * .006 + Vein(x + x / 96 * 131, y, 17), x, y, .4); }
    static PixelCanvas Fore(Location L)
    {   // rope for a queue that does not exist
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("1B2438"); const int step = 200; for (int k = 0; k * step < w + step; k++) { int x = k * step + 30; for (int i = 0; i < step; i++) { double u = i / (double)step; int y = (int)(Y(-1.36) + 84 * u * (1 - u)); c.Rect(x + i, y, 1, 5, Slate[2]); c.Set(x + i, y, Slate[4]); } c.Shade(x - 3, Y(-1.36), x + 3, 415, (a, b) => Metal((a - x) / 3.5, a, b, Old)); c.Ellipse(new(x + .5, Y(-1.36) - 3), 6, 6, (u, v) => Pick(Old, .62 - u * .2 - v * .35, (int)(u * 6), (int)(v * 6), .2)); } return c;
    }
}

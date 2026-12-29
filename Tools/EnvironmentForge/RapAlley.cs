using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rap;
namespace EnvironmentForge;

/// <summary>Boom-Bap Back Alley: the way in to MC Bamboo. Warm brick, paper light, his portrait over an empty folding chair, and a painted shutter that leads down to the station.</summary>
public static class RapAlley
{
    const double GapL = 6.5, GapR = 11.8, MX = 15.3, MY = 6.15, Horizon = 4.2;
    static double At(double x, double p) => x - 2 * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;

    public static Location Build(string root)
    {
        var L = new Location(root, "rap_alley", "Boom-Bap Back Alley", 24); PixelCanvas sky = Heaven(L), far = Roofs(L), mid = Backs(L), near = Near(L);
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Ground(Rust.Behind(12, (sky, .92), (far, .7), (mid, .4), (near, 0)), 0, 5, .1, Marks, Kerb)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("arena_gate.png", Gate(false)); L.Save("arena_gate_idle.png", Gate(true)); L.Prop("arena", "arena_gate.png", 21, 0, -20, 12, 12, loop: false, autoplay: false, interact: "arena", idle: "arena_gate_idle.png");
        L.Save("chair.png", Chair()); L.Prop("chair", "chair.png", 15.5, 0, -18);
        L.Save("boombox.png", BoxLoop(62, 32, Lime, .9, 1)); L.Prop("boombox_a", "boombox.png", 13.55, 0, -18, 16, 5.33); L.Save("boombox_small.png", BoxLoop(42, 23, Tang, .82, 2)); L.Prop("boombox_b", "boombox_small.png", 5.1, 3.7, -11, 16, 5.33);
        L.Save("turntable.png", Turntable()); L.Prop("turntable", "turntable.png", 17.4, 0, -18, 16, 9);
        L.Save("incense.png", Incense()); L.Prop("incense", "incense.png", 2.0, 0, -18, 16, 6);
        L.Save("lantern_a.png", LanternLoop(64, 88, 22, 15, C("8A2A1A"), 0, .94, 1)); L.Save("lantern_b.png", LanternLoop(52, 70, 18, 11, C("24603A"), 1, .88, 2)); L.Save("lantern_c.png", LanternLoop(44, 58, 13, 8.5, C("6A3A10"), 2, .84, 3));
        foreach (var (x, y, f, i) in new[] { (7.3, 8.35, "b", 0), (8.65, 7.85, "a", 1), (10.0, 7.9, "c", 2), (11.05, 8.3, "b", 3), (5.95, 3.35, "c", 4) }) L.Prop("lantern_" + i, $"lantern_{f}.png", x, y, -14, 16, 5 + i % 3 * .6, "top-center");
        L.Save("street_lamp.png", StreetLamp()); L.Prop("street_lamp", "street_lamp.png", 11.35, 0, -24, 32, 8); L.Save("globe.png", Globe()); L.Prop("globe_l", "globe.png", 18.55, 4.72, -19, 16, 6); L.Prop("globe_r", "globe.png", 23.45, 4.72, -19, 16, 5);
        L.Save("steam.png", Steam(80, 128, 16, C("C89A78"), 62, 4)); L.Prop("steam_vent", "steam.png", 19.0, 0, -13, 16, 7); L.Prop("steam_gap", "steam.png", At(9.2, .4), 1.4, -58, 16, 6, parallax: .4);
        L.Save("crew.png", Crew()); L.Prop("crew", "crew.png", At(9.35, .4), 4.62, -57, 8, 6, parallax: .4);
        L.Save("dumpster.png", Dumpster()); L.Prop("dumpster", "dumpster.png", 9, 0, -12); L.Save("scaffold.png", Scaffold()); L.Prop("scaffold", "scaffold.png", 12, 0, -13); L.Save("escape.png", Escape()); L.Prop("escape", "escape.png", 4, 0, -13);
        L.Save("motes.png", Rust.Dust(224, 160, 18, 3, C("F0C080"))); L.Prop("motes", "motes.png", 10, 3.8, -15, 24, 4);
        L.Save("edge_wall.png", EdgePost()); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", 24.5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(1); L.Slices("lid", a, b, d); (a, b, d) = Deck(0); L.Slices("grate", a, b, d); (a, b, d) = Deck(2); L.Slices("planks", a, b, d);
        L.Platform("floor", 0, 0, 24, null); L.Platform("dumpster_top", 7.5, 1.5, 3, "lid"); L.Platform("escape_low", 3, 3.7, 4, "grate"); L.Platform("escape_high", 1, 6.1, 4, "grate"); L.Platform("scaffold_top", 10.5, 3.9, 3, "planks");
        L.Doc.spawns = new() { ["player"] = new(2, 0), ["gate"] = new(21, 0), ["gateTrigger"] = new(19.6, 0), ["exit"] = new(.6, 0) };
        L.Light(8.8, 7.0, "#F0A850", 6, .5); L.Light(11.6, 4.8, "#FFC878", 5, .45); L.Light(21, 4.4, "#F2C66C", 4.5, .5); L.Light(3, 7.6, "#F0B060", 4, .4); L.Light(15.3, 6.2, "#E8D8A0", 4, .3);
        L.WriteJson(); return L;
    }

    /// <summary>City smoke lit from below: brown to amber, no moon and no stars.</summary>
    static PixelCanvas Heaven(Location L)
    {
        var c = L.NewLayer(.92); var m = Ramp("0F0B12 1B111B 2E1A22 4C2828 743C2C A2592F CB8440 E8B468"); int hz = Y(Horizon); c.Shade(0, 0, c.Width, 415, (x, y) => { double v = Math.Clamp(y / (double)hz, 0, 1), n = Fbm(x / 110.0 + y / 90.0, y / 20.0, 21, 4); return Pick(m, .06 + Math.Pow(v, 1.7) * .82 + (n - .5) * .42 * (1.1 - v * .4), x, y, .9); }); return c;
    }

    /// <summary>Skyline: water tanks with pagoda hats, chimneys, aerials, a railway on stilts.</summary>
    static PixelCanvas Roofs(Location L)
    {
        var c = L.NewLayer(.7); int w = c.Width; foreach (var (row, m, baseY, seed) in new[] { (0, Ramp("4A2830 5C3234 743F38"), 5.2, 3), (1, Ramp("24161E 301C24 48282A"), 4.2, 9) })
        {
            int x = -10, i = 0; while (x < w)
            {
                int bw = 34 + (int)(Hash(i, 1, seed) * 46), top = Y(baseY + Hash(i, 2, seed) * 1.7 - (row == 1 ? .3 : 0)); c.Shade(x, top, x + bw - 1, 415, (a, b) => a == x ? m[2] : b < top + 2 ? m[2] : a > x + bw - 7 ? m[0] : m[1]);
                for (int gy = 0; gy < 9; gy++) for (int gx = 0; gx * 9 + 6 < bw - 9; gx++) { if (Hash(gx + i * 11, gy, seed + 5) < .72) continue; var q = Hash(gx, gy + i, seed + 6) < .75 ? C(row == 0 ? "D88C48" : "F0B058") : C("7A9A78"); c.Rect(x + 6 + gx * 9, top + 9 + gy * 12, 4, 6, Rgba.Lerp(m[1], q, .5 + .4 * Hash(gx, gy, seed + i))); }
                int cx = x + bw / 2; double kind = Hash(i, 4, seed); if (kind < .42) { int th = 20 + (int)(Hash(i, 5, seed) * 8); foreach (int s in new[] { -7, 0, 6 }) c.Rect(cx + s, top - 9, 2, 9, m[0]); c.Shade(cx - 10, top - 9 - th, cx + 9, top - 10, (a, b) => a < cx - 7 ? m[2] : (a - cx) % 5 == 0 ? m[0] : m[1]); for (int r = 0; r < 9; r++) c.Rect(cx - 15 + (int)(r * 1.7) - (r == 0 ? 1 : 0), top - 10 - th - r, 30 - (int)(r * 3.4) + (r == 0 ? 2 : 0), 1, r == 0 ? m[2] : m[0]); c.Rect(cx - 17, top - 11 - th, 2, 2, m[2]); c.Rect(cx + 15, top - 11 - th, 2, 2, m[2]); c.Rect(cx - 1, top - 22 - th, 2, 5, m[0]); }
                else if (kind < .7) { Roof(c, cx, top - 13, bw / 2 + 4, 10, new[] { m[0], m[0], m[1], m[2] }, m[2], .3, 5); } else { c.Rect(cx, top - 26, 1, 26, m[0]); for (int k = 0; k < 4; k++) c.Rect(cx - 7 + k, top - 24 + k * 5, 15 - k * 2, 1, m[0]); c.Rect(cx - 14, top - 10, 7, 10, m[1]); c.Rect(cx - 15, top - 11, 9, 2, m[2]); }
                x += bw + (int)(Hash(i, 3, seed) * 6); i++;
            }
            if (row == 0) for (int k = 0; k < c.Width; k++) for (int y = 0; y < 416; y++) if (c.Get(k, y).A > 0 && y > Y(3.6)) c.Set(k, y, C("A2592F").WithAlpha((byte)Math.Clamp((y - Y(3.6)) * 2, 0, 90)));
        }
        return c;
    }

    /// <summary>Backs of the houses on the next street: fire escapes, washing, one lit balcony where his crew hangs out.</summary>
    static PixelCanvas Backs(Location L)
    {
        var c = L.NewLayer(.4); int w = c.Width; var dark = C("1A1014"); void House(double x0, double x1, double top, double tone, int seed)
        {
            int a0 = (int)Px(x0, .4), a1 = (int)Px(x1, .4), t = Y(top); c.Shade(a0, t, a1 - 1, 415, (x, y) => Rgba.Lerp(Bricks(x, y, tone + (x < a0 + 2 ? .12 : 0), seed, 10, 5), dark, .42)); c.Rect(a0 - 3, t - 5, a1 - a0 + 6, 5, Brick[2]); c.Rect(a0 - 3, t - 5, a1 - a0 + 6, 1, Brick[4]);
            for (int k = 0, x = a0 + 12; x + 18 < a1 - 4; x += 32, k++) for (int j = 0; j < 5; j++)
            {
                int y = t + 14 + j * 44; if (y > Y(1.8)) break; bool on = Hash(k, j, seed + 4) > .5; c.Rect(x - 2, y - 2, 22, 30, Brick[1]); c.Rect(x - 3, y + 27, 24, 3, Brick[3]); c.Shade(x, y, x + 17, y + 25, (a, b) => { if (a == x + 8 || b == y + 12) return Brick[0]; if (!on) return Pick(Steel, .16 + (a - x + b - y) % 14 * .012, a, b); double u = (b - y) / 26.0; return Rgba.Lerp(Pick(Paper, .55 - u * .2 + (Hash(a / 9, j, seed) - .5) * .1, a, b, .5), dark, .12); }); if (on && Hash(k, j, seed + 5) > .5) c.Rect(x, y, 5, 26, Rgba.Lerp(Brick[3], dark, .3));
            }
        }
        House(4.2, 7.9, 7.6, .4, 3); House(10.8, 14.5, 8.3, .42, 8); House(-2, 3.4, 9, .4, 5); House(15, 27, 8.8, .4, 6);
        // the low house between them carries a painted wall and a balcony
        int lx = (int)Px(7.9, .4), rx = (int)Px(10.8, .4), ty = Y(5.9); c.Shade(lx, ty, rx - 1, 415, (x, y) => Rgba.Lerp(Bricks(x, y, .36, 12, 10, 5), dark, .4)); c.Rect(lx, ty, rx - lx, 3, Brick[4]); c.Rect(lx + 6, Y(5.6), rx - lx - 12, Y(4.62) - Y(5.6), Rgba.Lerp(Paper[2], dark, .25)); c.Rect(lx + 6, Y(5.6), rx - lx - 12, 2, Paper[4]); for (int x = lx + 6; x < rx - 6; x += 14) c.Rect(x, Y(5.6), 2, Y(4.62) - Y(5.6), Brick[1]);
        c.Rect(lx - 2, Y(4.62), rx - lx + 4, 4, Steel[2]); c.Rect(lx - 2, Y(4.62), rx - lx + 4, 1, Steel[4]); var p = new PixelCanvas(w, 416); Piece(p, "DOKKO", lx + 8, Y(3.9), 24, Jadey, 4, arrow: false); PaintOn(c, p, .5, .8);
        // washing lines
        foreach (var (a, b, y, s) in new[] { (6.2, 11.6, 6.9, 13), (4.8, 10.9, 3.9, 10) }) { int x0 = (int)Px(a, .4), x1 = (int)Px(b, .4); for (int x = x0; x < x1; x++) { double u = (x - x0) / (double)(x1 - x0); int yy = Y(y) + (int)(4 * u * (1 - u) * s); c.Set(x, yy, Brick[1]); int k = (x - x0) / 19, o = (x - x0) % 19; if (o < 12 && Hash(k, 2, s) > .3) { int len = 10 + (int)(Hash(k, 3, s) * 14); var q = Rgba.Lerp(new[] { C("B89A78"), C("5C7A88"), C("8A4632"), C("5E7A48"), C("A07838") }[(int)(Hash(k, 4, s) * 5)], dark, .3); c.Rect(x, yy + 1, 1, len - (o is 0 or 11 ? 3 : 0), o > 8 ? Rgba.Lerp(q, dark, .35) : q); if (Hash(k, 3, s) > .6 && o < 12) c.Rect(x, yy + 6, 1, 2, Rgba.Lerp(q, dark, .5)); } } }
        Neon.Calm(c, 4.4, 1.6, .5, C("140D10")); return c;
    }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0), gl = X(GapL), gr = X(GapR);
        c.Shade(0, 0, gl - 1, fy, (x, y) => Bricks(x, y, .5 + (x > gl - 5 ? .16 : 0) - (x < 40 ? .1 : 0), 31)); c.Shade(gr, 0, w, fy, (x, y) => Bricks(x, y, .5 + (x < gr + 4 ? .18 : 0), 47));
        foreach (int y in new[] { Y(5.55), Y(9.4) }) { foreach (var (a, b) in new[] { (0, gl + 3), (gr - 3, w) }) { c.Rect(a, y, b - a, 5, Brick[3]); c.Rect(a, y, b - a, 1, Brick[6]); c.Rect(a, y + 5, b - a, 2, Brick[0]); for (int x = a + 4; x < b; x += 11) c.Rect(x, y + 5, 4, 3, Brick[2]); } }
        // low wall that closes the gap, papered over with old bills
        int lw = Y(1.75); c.Shade(gl, lw, gr - 1, fy, (x, y) => Pick(Conc, .3 + Rust.Damp(x, y, 5) * .7, x, y, .5)); c.Rect(gl - 2, lw - 4, gr - gl + 4, 4, Conc[4]); c.Rect(gl - 2, lw - 4, gr - gl + 4, 1, Conc[6]); c.Rect(gl, lw, gr - gl, 2, Conc[0]);
        // ---- paint
        var p = new PixelCanvas(w, 416); Tag(p, "SUMIJI", X(.2), Y(5.3), 13, C("4FB8F0"), 3, 1.2); Piece(p, "BONZU", X(6.75), Y(1.45), 21, Skyey, 8, arrow: false); Tag(p, "YO", X(11.95), Y(9.1), 14, Tang, 4, 1.3); Tag(p, "KUMADO", X(18.8), Y(9.05), 13, C("9BB88A"), 9, 1.1); Tag(p, "OK", X(1.0), Y(1.9), 10, C("8A9A78"), 5, .9); Tag(p, "DOKKO", X(12.1), Y(1.0), 9, C("7A8A98"), 8, .9); Splat(p, X(17.9), Y(8.5), 13, C("4FB8F0"), 5); Splat(p, X(12.7), Y(7.9), 10, Tang, 9); Splat(p, X(18.0), Y(3.4), 9, Lime, 7); PaintOn(c, p, .72, .78);
        // ---- his portrait, on a primed patch
        var q = new PixelCanvas(w, 416); q.Shade(X(12.5), Y(8.9), X(18.3), Y(1.6), (x, y) => { double e = Math.Min(Math.Min(x - X(12.5), X(18.3) - x), y - Y(8.9)); double n = Noise(x / 3.0, y / 9.0, 7) * 7, low = (Y(1.6) - y) / 30.0 - Noise(x / 3.0, 2, 9); return e < n || low < 0 ? Rgba.Clear : (x + y / 3) % 46 < 23 ? C("8A3E26") : C("6E2E22"); });
        RapMural.Panda(q, X(MX), Y(MY), 47, .34); PaintOn(c, q, .9, .7); var m = new PixelCanvas(w, 416); RapMural.Mic(m, new(X(MX) + 58, Y(MY) + 12), new(X(MX) + 34, Y(1.9)), 13); PaintOn(c, m, .92, .74);
        // ---- shoji windows of the dojo upstairs
        void Shoji(int x, int y, int sw, int sh, int pw, int ph, double lit) { c.Rect(x - 4, y - 4, sw + 8, sh + 8, Wood[1]); c.Rect(x - 4, y - 4, sw + 8, 1, Wood[4]); c.Rect(x - 6, y + sh + 3, sw + 12, 4, Wood[3]); c.Rect(x - 6, y + sh + 3, sw + 12, 1, Wood[5]); c.Shade(x, y, x + sw - 1, y + sh - 1, (a, b) => { int i = (a - x) % pw, j = (b - y) % ph; if (i < 2 || j < 2 || a > x + sw - 3) return Wood[2]; double u = (a - x) / (double)sw - .5, v = (b - y) / (double)sh; return Pick(Paper, lit - u * u * .7 - v * .18 + (Hash((a - x) / pw, (b - y) / ph, 6) - .5) * .06, a, b, .5); }); }
        Shoji(X(1.2), Y(9.1), 112, 66, 14, 16, .74); void Shade(double x, double y, Action<PixelCanvas, double, double> f) { var s = new PixelCanvas(w, 416); f(s, X(x), Y(y)); for (int i = 0; i < s.Px.Length; i++) if (s.Px[i].A > 0 && Lum(c.Px[i]) > .3) c.Px[i] = Rgba.Lerp(c.Px[i], C("4A2812"), .72); }
        Shade(3.0, 7.05, (s, x, y) => { s.Ellipse(new(x, y - 38), 12, 11, Ink); s.Ellipse(new(x - 9, y - 48), 5, 5, Ink); s.Ellipse(new(x + 9, y - 48), 5, 5, Ink); s.Limb(new(x, y - 20), new(x, y + 10), 20, 26, Ink); s.Limb(new(x + 26, y - 46), new(x + 20, y), 2, 2, Ink); s.Ellipse(new(x + 27, y - 49), 6, 6, Ink); });
        // ---- ground floor of the dojo: sliding door with a split curtain
        int dx = X(3.55), dw = 74, dy = Y(2.75); c.Rect(dx - 6, dy - 8, dw + 12, 8, Wood[2]); c.Rect(dx - 8, dy - 9, dw + 16, 2, Wood[4]); c.Rect(dx - 5, dy, 5, fy - dy, Wood[2]); c.Rect(dx + dw, dy, 5, fy - dy, Wood[1]); c.Shade(dx, dy, dx + dw - 1, fy, (x, y) => { int i = (x - dx) % 19, j = (y - dy) % 17; if (i < 2 || j < 2 || y > Y(.45)) return Wood[1]; return Pick(Paper, .3 - (y - dy) / 400.0, x, y, .6); });
        for (int k = 0; k < 4; k++) c.Shade(dx + k * 19, dy, dx + k * 19 + 16, dy + 30 - k % 2 * 2, (x, y) => { double f = Math.Sin((x - dx) * .7 + y * .08) * .08; var a = Pick(Bam, .3 + f - (y - dy) / 160.0, x, y, .4); double ex = (x - dx - 37.0) / 11, ey = (y - dy - 14) / 11.0, d = Math.Sqrt(ex * ex + ey * ey); return d < 1 && d > .72 || d < .3 ? Rgba.Lerp(a, Cream, .42) : a; });
        // ---- his records, nailed to the wall
        foreach (var (rx, ry, r, i) in new[] { (.75, 4.3, 13.0, 0), (1.75, 4.55, 14.0, 1), (2.6, 3.95, 10.0, 2), (1.15, 3.35, 12.0, 3), (2.1, 3.3, 11.0, 4), (.45, 2.6, 9.0, 5) }) { c.Ellipse(new(X(rx) - 1, Y(ry) + 2), r + 1, r + 1, C("0A0708").WithAlpha(150)); Disc(c, X(rx), Y(ry), r, r, Hash(i, 1, 3), new[] { Tang, Lime, Sky, GoldC, C("D8C8A0"), Leaf }[i], .86); }
        // ---- portal of the old station
        int px = X(18.75), pr = X(23.25), pt = Y(5.35); c.Shade(px - 14, pt - 8, pr + 14, fy, (x, y) => Pick(Conc, .4 + Rust.Damp(x, y, 15) * .8 + (x < px - 12 ? .16 : x > pr + 11 ? -.16 : 0), x, y, .5)); c.Rect(px, Y(5.0), pr - px, fy - Y(5.0), Ink);
        for (int k = 0; k < 2; k++) { int y = pt - 12 + k * 1, hw = 100; for (int x = -hw; x <= hw; x++) { double u = Math.Abs(x) / (double)hw; int lift = (int)(9 * Math.Pow(u, 4)); c.Rect((px + pr) / 2 + x, y - lift - 7, 1, 13, k == 0 ? Bam[1] : Bam[2]); if (k == 1) { c.Set((px + pr) / 2 + x, y - lift - 7, Bam[4]); c.Set((px + pr) / 2 + x, y - lift - 6, Bam[4]); c.Set((px + pr) / 2 + x, y - lift + 3, Gold[4]); c.Set((px + pr) / 2 + x, y - lift + 4, Gold[2]); } } }
        int sx = X(21) - 62; Kit.Box(c, sx, pt - 40, 124, 24, Steel, 1); c.Rect(sx + 3, pt - 37, 118, 18, Bam[1]); var sg = new PixelCanvas(w, 416); double tw = TextWidth("KUMADO", 11, .42); Plain(sg, "KUMADO", X(21) - tw / 2, pt - 33, 11, Cream, .42); c.Blit(sg, 0, 0); foreach (int a in new[] { sx + 8, sx + 110 }) c.Ellipse(new(a + 3, pt - 28), 4, 4, GoldC);
        // drainpipes and cables
        foreach (int x in new[] { X(6.1), X(12.15) }) { c.Rect(x, 0, 5, fy, Steel[2]); c.Rect(x, 0, 1, fy, Steel[4]); c.Rect(x + 4, 0, 1, fy, Steel[0]); for (int y = 30; y < fy; y += 70) { c.Rect(x - 2, y, 9, 4, Steel[3]); c.Rect(x - 2, y, 9, 1, Steel[5]); } }
        void Cable(double x0, double y0, double x1, double y1, double sag, Rgba col) { for (int x = X(x0); x <= X(x1); x++) { double u = (x - X(x0)) / (double)(X(x1) - X(x0)); int y = (int)(Y(y0) + (Y(y1) - Y(y0)) * u + 4 * u * (1 - u) * sag); c.Set(x, y, col); } }
        Cable(6.5, 8.75, 11.8, 8.7, 27, Wood[1]); Cable(6.5, 9.3, 11.8, 9.7, 18, Ink); Cable(6.5, 9.9, 11.8, 8.9, 14, Ink);
        // light the lamps throw on the walls
        Glow(c, X(11.6), Y(5.3), 130, 130, C("FFC070"), .3); Glow(c, X(6.2), Y(7.4), 90, 90, C("F0A850"), .34); Glow(c, X(5.9), Y(2.6), 52, 52, C("F0A850"), .3); Glow(c, X(21), Y(4.8), 120, 60, C("FFD890"), .3); Glow(c, X(3), Y(6.4), 90, 40, C("F0A850"), .3);
        Neon.Calm(c, 3.9, 1.0, .5, C("120C0E")); return c;
    }

    /// <summary>Signwriter's letters: even strokes, no paint effects.</summary>
    internal static void Plain(PixelCanvas c, string s, double x, double y, double h, Rgba q, double gap = .4, double th = .1) { foreach (char ch in s) { var g = new PixelCanvas(c.Width, c.Height); Glyphs(ch, (a, b) => g.Limb(new(x + a.X * h, y + a.Y * h), new(x + b.X * h, y + b.Y * h), Math.Max(.9, h * th), Math.Max(.9, h * th), q)); c.Blit(g, 0, 0); x += (TextWidth(ch.ToString(), 1, 0) + gap) * h; } }

    static void Marks(PixelCanvas c)
    {
        FloorText(c, "BONZU", 1.6, 8, 24, Sky, .3, 4); Splat(c, X(5.4), 14, 14, Tang.WithAlpha(110), 3, .36, false); Splat(c, X(16.8), 18, 17, Lime.WithAlpha(90), 6, .36, false); FloorText(c, "YEAH", 18.0, 7, 26, GoldC, .28, 7); Mat(c, 12.9, 4.6, 6, 24, 3, .6);
        // manhole
        c.Ellipse(new(X(8.9), 15), 30, 8, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? Steel[4] : d > .8 ? Steel[0] : ((int)((u + 2) * 9) + (int)((v + 2) * 4)) % 2 == 0 ? Steel[3] : Steel[1]; });
    }
    static Rgba Kerb(int x, int y)
    {   // cellar wall with grated lights
        int b = Wrap(x, 128); if (y < 37) return y == 33 ? Conc[3] : Conc[1]; if (b is > 34 and < 94 && y is > 43 and < 66) { if (b is 35 or 93 || y is 44 or 65) return Steel[3]; if (b % 6 < 2) return Steel[1]; return Pick(Paper, .34 - Math.Abs(b - 64) / 160.0 - (y - 44) / 120.0, x, y, .7); } return Rgba.Lerp(Bricks(x, y, .3 - (y - 37) / 200.0, 77), Ink, .3);
    }

    // ---------- things ----------
    /// <summary>Steel shutter with a piece across all slats. It jolts, then rolls up; behind it stairs go down into golden light.</summary>
    static PixelCanvas Gate(bool idle)
    {
        const int w = 144, h = 168; var steps = Stairs(w, h); var sh = new PixelCanvas(w, h); sh.Shade(6, 0, w - 7, h - 1, (x, y) => { int k = y % 8; double t = .46 + (k == 0 ? .2 : k == 7 ? -.24 : k < 4 ? .05 : -.05) + (Noise(x / 22.0, y / 30.0, 4) - .5) * .2; return Pick(Steel, t, x, y, .3); });
        var p = new PixelCanvas(w, h); Splat(p, 36, 46, 25, C("2F7D4F"), 3); Splat(p, 104, 118, 28, C("8A3E26"), 8); Splat(p, 106, 38, 17, C("24608A"), 5); Piece(p, "BOOM", 19, 34, 24, Goldy, 21, wild: .8, arrow: false); Piece(p, "BAP", 24, 80, 35, Limey, 34, wild: .8); Tag(p, "SUMIJI", 20, 146, 9, Sky, 6, 1); Crown(p, 72, 27, 8, GoldC, Ink); PaintOn(sh, p, .94, .92);
        sh.Rect(6, h - 7, w - 12, 7, Steel[3]); sh.Rect(6, h - 7, w - 12, 1, Steel[6]); sh.Rect(60, h - 11, 24, 4, Steel[5]); sh.Rect(60, h - 7, 24, 1, Ink);
        return PixelCanvas.Strip(Frames(idle ? 8 : 12, w, h, (c, i, t) =>
        {
            double[] open = { 0, 0, .025, .015, .09, .24, .42, .6, .76, .88, .96, .95 }; double o = idle ? .95 : open[i]; int up = (int)(o * h), jolt = !idle && i is 1 or 3 ? 1 : 0; c.Blit(steps, 0, 0);
            if (idle) { for (int k = 0; k < 10; k++) { double a = Frac(Hash(k, 1, 8) + t); int x = 24 + (int)(Hash(k, 2, 8) * 96 + Math.Sin((t + Hash(k, 3, 8)) * Tau) * 2), y = (int)(150 - a * 110); c.Set(x, y, GoldC.WithAlpha((byte)(150 * Math.Sin(a * Math.PI)))); } double g = .5 + .5 * Math.Sin(t * Tau); c.Shade(6, 20, w - 7, h - 1, (x, y) => { double d = Math.Sqrt(Math.Pow((x - 72) / 60.0, 2) + Math.Pow((y - 70) / 70.0, 2)); return d < 1 ? C("FFD890").WithAlpha((byte)((1 - d) * 26 * g)) : Rgba.Clear; }); }
            for (int y = 0; y < h - up; y++) for (int x = 6; x < w - 6; x++) { int sy = y + up, sx = x + (y % 16 < 8 ? jolt : -jolt); var q = sh.Get(Math.Clamp(sx, 6, w - 7), Math.Min(h - 1, sy)); double dark = y < 8 ? .5 : 1; c.Set(x, y, Rgba.Lerp(Ink, q, dark)); }
            if (up is > 0 and < 150) for (int x = 6; x < w - 6; x++) for (int k = 0; k < 5; k++) c.Set(x, h - up + k, C("FFD890").WithAlpha((byte)(120 - k * 22)));
            foreach (int s in new[] { 0, w - 7 }) { c.Rect(s, 0, 7, h, Steel[3]); c.Rect(s, 0, 1, h, Steel[6]); c.Rect(s + 6, 0, 1, h, Steel[1]); c.Rect(s + 3, 0, 1, h, Steel[1]); } c.Rect(0, 0, w, 7, Steel[3]); c.Rect(0, 0, w, 1, Steel[6]); c.Rect(0, 7, w, 1, Ink); for (int x = 0; x < w; x += 12) c.Poly(new Pt[] { new(x, 6), new(x + 6, 1), new(x + 10, 1), new(x + 4, 6) }, Gold[3]);
        }));
    }
    static PixelCanvas Stairs(int w, int h)
    {
        var c = new PixelCanvas(w, h); c.Shade(6, 0, w - 7, h - 1, (x, y) => { double d = Math.Sqrt(Math.Pow((x - 72) / 70.0, 2) + Math.Pow((y - 74) / 90.0, 2)); return Rgba.Lerp(Tiles(x, y, .52 - d * .3, 5, Conc, 12, 7, .03), C("D89848"), Math.Max(0, .5 - d * .45)); });
        c.Ellipse(new(72, 78), 34, 40, (u, v) => Pick(Paper, .82 - (u * u + v * v) * .4, (int)(u * 34), (int)(v * 40), .7)); c.Shade(38, 78, 105, h - 1, (x, y) => Pick(Paper, .5 - (y - 78) / 240.0 - Math.Abs(x - 72) / 160.0, x, y, .7)); c.Ellipse(new(72, 78), 37, 43, (u, v) => u * u + v * v > .87 && v < 0 ? Conc[5] : Rgba.Clear); foreach (int x in new[] { 35, 106 }) c.Rect(x, 78, 4, 90, Conc[5]);
        for (int k = 0; k < 9; k++) { int y = 96 + k * 8, hw = 34 + k * 4; c.Rect(72 - hw, y, hw * 2, 8, Pick(Conc, .5 - k * .035, 0, 0, 0)); c.Rect(72 - hw, y, hw * 2, 2, Rgba.Lerp(Conc[6], GoldC, .45 - k * .03)); c.Rect(72 - hw, y + 7, hw * 2, 1, Conc[0]); } return c;
    }

    static PixelCanvas Chair()
    {
        var c = new PixelCanvas(40, 46); var m = Steel; foreach (var (a, b) in new[] { (new Pt(8, 3), new Pt(12, 44)), (new Pt(30, 3), new Pt(26, 26)), (new Pt(28, 26), new Pt(33, 44)), (new Pt(12, 27), new Pt(5, 44)) }) c.Limb(a, b, 1.4, 1.4, (_, s) => s > 0 ? m[3] : m[6]); c.Poly(new Pt[] { new(8, 4), new(30, 4), new(29, 15), new(10, 15) }, (x, y) => y < 6 ? Bam[5] : Bam[3]); c.Poly(new Pt[] { new(8, 25), new(29, 25), new(34, 31), new(7, 31) }, (x, y) => y < 27 ? Bam[5] : Bam[3]); c.Rect(9, 36, 22, 2, m[4]); Tag(c, "YO", 13, 7, 5, Cream, 3, .5, false); c.Outline(Ink); return c;
    }
    static PixelCanvas Turntable() => PixelCanvas.Strip(Frames(16, 84, 60, (c, i, t) =>
    {
        Crate(c, 6, 30, 34, 29, 2, .8, false); Crate(c, 42, 30, 36, 29, 1, .8, false); c.Rect(4, 25, 76, 6, Wood[3]); c.Rect(4, 25, 76, 1, Wood[5]); c.Rect(4, 30, 76, 1, Wood[1]); c.Rect(9, 17, 56, 8, Steel[2]); c.Rect(9, 17, 56, 1, Steel[5]); c.Rect(9, 24, 56, 1, Ink); Disc(c, 34, 15, 23, 5.5, t, Lime); c.Set(34, 14, Cream); c.Limb(new(60, 11), new(48, 15), 1.1, .9, Steel[7]); c.Rect(58, 9, 5, 8, Steel[4]); c.Rect(68, 19, 8, 6, Steel[3]); c.Rect(69, 20, 2, 2, Beat(t) > .4 ? Tang : Gold[3]); c.Rect(72, 20, 3, 1, Lime); c.Outline(Ink);
    }));
    static PixelCanvas Incense() => PixelCanvas.Strip(Frames(16, 36, 84, (c, i, t) =>
    {
        for (int k = 0; k < 2; k++) for (int y = 4; y < 62; y++) { double u = (62 - y) / 58.0, x = 15 + k * 6 + Math.Sin(u * 7 - t * Tau + k * 2) * (1 + u * 6); var q = C("C8B49A").WithAlpha((byte)(120 * (1 - u))); c.Set((int)x, y, q); if (u > .4) c.Set((int)x + 1, y, q.WithAlpha((byte)(70 * (1 - u)))); }
        for (int k = 0; k < 3; k++) { c.Line(new(18, 72), new(13 + k * 5, 62), Wood[4]); c.Set(13 + k * 5, 62, (i + k * 5) % 16 < 9 ? Tang : C("B05A2A")); } c.Ellipse(new(18, 75), 10, 6, (u, v) => v < -.5 ? Gold[2] : u < -.4 ? Gold[5] : Gold[3]); c.Rect(9, 71, 18, 2, Gold[5]); foreach (int x in new[] { 11, 23 }) c.Rect(x, 79, 2, 4, Gold[3]);
    }));
    /// <summary>Lamp on an iron post. Twice in a long loop its light dips softly.</summary>
    static PixelCanvas StreetLamp() => PixelCanvas.Strip(Frames(32, 120, 232, (c, i, t) =>
    {
        double g = i is 9 or 11 ? .72 : i == 10 ? .55 : i == 23 ? .7 : 1; for (int y = 22; y < 232; y++) for (int x = 0; x < 120; x++) { double u = Math.Abs(x + .5 - 82) / (9 + (y - 22) * .2), v = (y - 22) / 205.0; if (u > 1) continue; double s = Rust.Step(Math.Pow(1 - v, 1.6) * (1 - u * u) * .9, x, y, 8); if (s > 0) c.Set(x, y, C("FFC878").WithAlpha((byte)(100 * g * s))); }
        c.Rect(36, 30, 4, 202, Steel[2]); c.Rect(36, 30, 1, 202, Steel[4]); c.Rect(33, 214, 10, 18, Steel[2]); c.Rect(33, 214, 10, 1, Steel[4]); c.Rect(34, 120, 8, 3, Steel[4]); Pt p = new(38, 32); for (int k = 1; k <= 12; k++) { double a = k / 12.0; Pt q = new(38 + a * 44, 32 - Math.Sin(a * Math.PI * .5) * 20 + a * a * 4); c.Limb(p, q, 1.6, 1.4, Steel[3]); p = q; } for (int r = 0; r < 9; r++) { int q = 4 + (int)(r * 1.5); c.Rect(82 - q, 11 + r, q * 2, 1, Steel[r == 8 ? 5 : r < 2 ? 4 : 2]); c.Set(82 - q, 11 + r, Steel[5]); } c.Rect(75, 19, 14, 7, Rgba.Lerp(Paper[3], Cream, g)); c.Rect(76, 26, 12, 2, Rgba.Lerp(Paper[3], C("FFE0A0"), g)); Halo(c, 82, 23, 30, C("FFC878"), (int)(90 * g), 4);
    }));
    static PixelCanvas Globe() => PixelCanvas.Strip(Frames(16, 44, 56, (c, i, t) => { double g = .94 + .06 * Math.Sin(t * Tau); c.Rect(20, 30, 4, 26, Steel[2]); c.Rect(20, 30, 1, 26, Steel[4]); c.Rect(17, 29, 10, 3, Steel[4]); c.Ellipse(new(22, 20), 10, 10, (u, v) => v > .12 ? Pick(Bam, .72 * g - u * .1, (int)(u * 9), (int)(v * 9), .3) : Pick(Paper, (.98 - (u * u + v * v) * .22) * g, (int)(u * 9), (int)(v * 9), .4)); c.Rect(12, 20, 20, 1, Steel[2]); Halo(c, 22, 19, 21, C("F2D890"), 74, 4); }));

    /// <summary>Four of his crew on the balcony, heads nodding to the box between them.</summary>
    static PixelCanvas Crew()
    {
        var full = RapMural.Crowd(1, false, C("E8A050")); int fw = full.Width / 8; return PixelCanvas.Strip(Enumerable.Range(0, 8).Select(i => { var o = new PixelCanvas(84, 44); for (int y = 0; y < 44; y++) for (int x = 0; x < 84; x++) o.Set(x, y, full.Get(i * fw + 60 + x, y + 26)); for (int y = 0; y < 44; y++) for (int x = 0; x < 84; x++) if (o.Get(x, y).A == 0 && false) { } for (int x = 0; x < 84; x++) { if (x % 7 == 0) o.Rect(x, 22, 1, 22, Steel[2]); o.Set(x, 21, Steel[4]); o.Set(x, 22, Steel[1]); } return o; }).ToArray());
    }
    static PixelCanvas Dumpster()
    {
        var c = new PixelCanvas(96, 48); c.Shade(3, 7, 92, 43, (x, y) => { double t = .4 - (y - 7) / 120.0 + (x % 22 < 3 ? .12 : x % 22 == 3 ? -.14 : 0) + (Noise(x / 7.0, y / 9.0, 3) - .5) * .2; if (y < 11) t += .1; return Noise(x / 6.0, y / 6.0, 12) + (y - 25) / 60.0 > .84 ? Pick(Brick, t + .1, x, y, .4) : Pick(Bam, t, x, y, .4); }); var p = new PixelCanvas(96, 48); Piece(p, "OK", 30, 14, 19, Tangy, 5, arrow: false); Tag(p, "DOKKO", 6, 30, 7, Cream, 4, .7, false); PaintOn(c, p, .8, .75); foreach (int x in new[] { 10, 80 }) c.Ellipse(new(x + 3, 44), 4, 3.5, Steel[1]); c.Rect(0, 16, 4, 9, Steel[3]); c.Rect(92, 16, 4, 9, Steel[2]); return c;
    }
    static PixelCanvas Scaffold()
    {
        var c = new PixelCanvas(108, 125); foreach (int x in new[] { 12, 96 }) Cane(c, new(x, 14), new(x, 125), 3, Bam, .62, x); Cane(c, new(12, 118), new(96, 30), 2, Bam, .5, 4); Cane(c, new(4, 74), new(104, 74), 2.2, Bam, .56, 9); foreach (int x in new[] { 12, 96 }) { c.Rect(x - 5, 71, 10, 6, Wood[4]); c.Rect(x - 5, 73, 10, 1, Wood[2]); } c.Rect(66, 28, 1, 20, Wood[3]); c.Rect(60, 48, 13, 12, Steel[3]); c.Rect(60, 48, 13, 1, Steel[5]); c.Rect(62, 44, 9, 4, C("8A3E26")); c.Rect(63, 60, 2, 5, C("8A3E26")); return c;
    }
    static PixelCanvas Escape()
    {   // ladder down, stair between the two landings, brackets and rail behind the walker
        var c = new PixelCanvas(210, 240); int Yy(double y) => 240 - (int)(y * 32); int Xx(double x) => (int)((x - 4) * 32) + 105; foreach (double x in new[] { 6.3, 6.75 }) c.Rect(Xx(x), Yy(3.7), 2, Yy(1.1) - Yy(3.7), Steel[3]); for (double y = 1.2; y < 3.6; y += .3) c.Rect(Xx(6.3), Yy(y), 15, 2, Steel[4]);
        c.Line(new(Xx(6.6), Yy(3.8)), new(Xx(4.6), Yy(6.0)), Steel[4]); for (int k = 0; k < 10; k++) { double u = k / 10.0; c.Rect((int)(Xx(6.5) + (Xx(4.6) - Xx(6.5)) * u) - 5, (int)(Yy(3.8) + (Yy(6.0) - Yy(3.8)) * u), 13, 2, Steel[3]); } for (int o = 1; o < 3; o++) c.Line(new(Xx(6.6) + o * 5, Yy(3.8)), new(Xx(4.6) + o * 5, Yy(6.0)), Steel[2]);
        foreach (var (x0, x1, y) in new[] { (3.0, 7.0, 3.7), (1.0, 5.0, 6.1) }) { for (double x = x0 + .1; x < x1; x += .33) c.Rect(Xx(x), Yy(y + .95), 1, 31, Steel[2]); c.Rect(Xx(x0), Yy(y + .95), (int)((x1 - x0) * 32), 2, Steel[4]); c.Rect(Xx(x0), Yy(y + .5), (int)((x1 - x0) * 32), 1, Steel[3]); } return c;
    }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var d = C("060405"); var f = new PixelCanvas(w, 416); for (int x = 0; x < w; x++) { double u = Wrap(x, 260) / 260.0; f.Rect(x, 0, 1, (int)(9 + 13 * 4 * u * (1 - u)), Rgba.Clear); int y = (int)(6 + 22 * 4 * u * (1 - u)); f.Rect(x, y, 1, 2, d); f.Rect(x, 0, 1, 8, d); } for (int k = 0; k * 118 < w; k++) { double x = k * 118 + 40; double u = Wrap((int)x, 260) / 260.0; int y = (int)(6 + 22 * 4 * u * (1 - u)); if (k % 2 == 0) { f.Limb(new(x, y), new(x + 3, y + 9), 1, 1, d); f.Limb(new(x - 3, y + 11), new(x + 7, y + 13), 3.4, 2, d); f.Limb(new(x + 8, y), new(x + 9, y + 12), 1, 1, d); f.Limb(new(x + 6, y + 14), new(x + 16, y + 15), 3.4, 2, d); } }
        for (int k = 0; k * 210 < w; k++) { double x = k * 210 + 60 + Hash(k, 1, 4) * 60; for (int j = 0; j < 4; j++) { f.Rect((int)x + j * 10, Y(-1.72) + j % 2 * 3, 8, 28, d); f.Rect((int)x + j * 10 + 2, Y(-1.72) + j % 2 * 3 - 3, 4, 3, d); } f.Rect((int)x + 50, Y(-1.8), 30, 30, d); f.Rect((int)x + 54, Y(-1.8) - 5, 22, 1, d); f.Rect((int)x + 54, Y(-1.8) - 5, 2, 6, d); f.Rect((int)x + 74, Y(-1.8) - 5, 2, 6, d); } f.Rim(0, -1, C("4A2A1C")); c.Blit(f, 0, 0); return c;
    }
}

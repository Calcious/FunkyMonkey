using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Dub;
namespace EnvironmentForge;

/// <summary>Hall of Mirrors under the stage. The mirrors are real openings onto a second, dimmer hall, so the reflections shift when the camera moves; the round one in the middle never ends.</summary>
public static class DubMirrors
{
    const double W = 24, Mid = 12, RX = 12, RY = 5.75, RR = 2.55;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;
    static readonly (double x, double w, double top)[] Tall = { (2.05, 1.35, 7.7), (5.6, 1.7, 8.5), (18.4, 1.7, 8.5), (21.95, 1.35, 7.7) };   // middle, half width, top of the arch

    public static Location Build(string root)
    {
        var L = new Location(root, "dub_mirrors", "Hall of Mirrors", W); PixelCanvas sky = Deep(L), far = Hall(L, .7, 0), mid = Hall(L, .4, 1), near = Wall(L); L.MaxRise = 2.7;
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Floor(Rust.Behind(Mid, (sky, .92), (far, .7), (mid, .4), (near, 0)), 1.25, .74, 9, false, 12)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("endless_mirror.png", Endless()); L.Prop("endless_mirror", "endless_mirror.png", RX, RY, -46, 24, 6, "center");
        L.Save("gleam.png", Gleam()); int n = 0; foreach (var (x, w, top) in Tall) L.Prop("gleam_" + n++, "gleam.png", x, .9, -45, 32, 5 + n % 2, flip: n % 2 == 0);
        // The ball hangs in the shaft of the stage lift, where they came down
        var shaft = Rust.ShaftSprite(200, 250, 62, 138, 0, 0, C("9FF0E4"), 62, 9); for (int i = 0; i < shaft.Px.Length; i++) { int y = i / shaft.Width; shaft.Px[i] = shaft.Px[i].WithAlpha((byte)(shaft.Px[i].A * Math.Min(1, (249 - y) / 130.0))); } L.Save("lift_light.png", shaft); L.Prop("lift_light", "lift_light.png", 12, 2.1, -16); L.Save("mirror_ball.png", Ball()); L.Prop("mirror_ball", "mirror_ball.png", 12, 10.4, -14, 24, 6, "top-center");
        L.Save("ball_echo.png", Echo()); L.Prop("ball_echo_l", "ball_echo.png", At(6.9, .4), 9.4, -58, 24, 6, "top-center", parallax: .4); L.Prop("ball_echo_r", "ball_echo.png", At(17.1, .4), 9.4, -58, 24, 6, "top-center", parallax: .4, flip: true);
        L.Save("flecks.png", Flecks()); for (int i = 0; i < 4; i++) L.Prop("lava_flecks_" + i, "flecks.png", 0 + i * 8, 4.1, -15, 24, 6);
        L.Save("prism.png", Prism()); foreach (var (x, y, i) in new[] { (8.55, 9.9, 0), (15.45, 9.9, 1), (3.75, 9.9, 2), (20.25, 9.9, 3) }) L.Prop("prism_" + i, "prism.png", x, y, -17, 24, 4 + i % 2, "top-center", flip: i % 2 == 1);
        L.Save("rods.png", Rods()); foreach (var (id, x) in new[] { ("l", 5.0), ("r", 19.0) }) L.Prop("rods_" + id, "rods.png", x, 2.6, -12); L.Save("pad.png", Pad()); L.Prop("pad_middle", "pad.png", 12, 0, -3, 4, 12, loop: false, autoplay: false);
        L.Save("motes.png", Rust.Dust(224, 160, 26, 3, C("D8F5F2"))); L.Prop("motes", "motes.png", 12, 3.8, -15, 24, 4);
        L.Save("edge_wall.png", EdgePost()); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(2); L.Slices("mirror", a, b, d); L.Platform("floor", 0, 0, W, null); L.Platform("mirror_left", 2.5, 2.7, 5, "mirror"); L.Platform("mirror_right", 16.5, 2.7, 5, "mirror");
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(18, 0), ["bossStage"] = new(12, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(12, 7.4, "#A8E8E4", 7, .5); L.Light(5.6, 5.4, "#6F7CE0", 5, .35); L.Light(18.4, 5.4, "#6F7CE0", 5, .35); L.Light(12, 2.2, "#4FA8B8", 7, .28); L.WriteJson(); return L;
    }

    /// <summary>The far end of the mirrored world: soft light and nothing to hold on to.</summary>
    static PixelCanvas Deep(Location L) { var c = L.NewLayer(.92); double cx = Px(Mid, .92); c.Shade(0, 0, c.Width, 415, (x, y) => { double u = (x - cx) / 300, v = (y - Y(4.8)) / 150.0, g = Math.Exp(-(u * u + v * v) * 1.3); return Pick(Ramp("0C0D28 141A44 1C2E66 24528A 2F86A2 62BCB4"), g * .82 + (Fbm(x / 50.0, y / 60.0, 3, 3) - .5) * .2, x, y, .9); }); return c; }

    /// <summary>A row of the reflected hall: round arches on slim columns, drapes and lamps, cooler and paler the further it is.</summary>
    static PixelCanvas Hall(Location L, double p, int k)
    {
        var c = L.NewLayer(p); int w = c.Width; double haze = k == 0 ? .55 : .26, pitch = k == 0 ? 74 : 132, r = pitch * .42; int spring = Y(k == 0 ? 5.9 : 6.6), foot = Y(k == 0 ? 1.75 : 1.15); Rgba H(Rgba q) => Rgba.Lerp(q, C("24528A"), haze); double c0 = Px(Mid, p);
        c.Shade(0, 0, w, 415, (x, y) =>
        {
            double u = Neon.Wrap((int)(x - c0 + pitch / 2 + pitch * 40), (int)pitch) + .5 - pitch / 2, d = y < spring ? Math.Sqrt(u * u + (y - spring) * (y - spring)) : Math.Abs(u); int bay = (int)Math.Floor((x - c0) / pitch + .5);
            if (y >= foot) { double z = (y - foot) / 80.0; return y == foot ? H(Gold[5]) : Rgba.Lerp(H(Pick(Shell, .32 - z * .3 + Math.Exp(-u * u / (r * r * .4)) * .3, x, y, .8)), Night, .1 + z * .4); }
            if (d < r) return Rgba.Clear; if (d < r + 1.5) return H(Gold[6]); if (d < r + 4) return H(Gold[3]); double e = Math.Abs(Math.Abs(u) - pitch / 2); if (y >= spring) return H(Pick(Teal, .5 - e / 22, x, y, .5)); return H(Scales(x, y, k == 0 ? 11 : 18, bay % 2 == 0 ? Violet : Teal, .34, 6, .2));
        });
        for (int i = -8; i <= 8; i++) { double x = c0 + i * pitch; if (k == 1 && i == 0) continue; int top = spring - (int)r; c.Rect((int)x, top, 1, 14, H(Gold[4])); foreach (int s in new[] { -1, 1, 0 }) Petal(c, new(x, top + 12), 180 + s * 26, k == 0 ? 13 : 21, k == 0 ? 4 : 6.5, Ramp("2A1846 5A46A0 8A7AD0 C0B0F0 F0E4FF"), .5, s + 3); Glow(c, x, top + 20, r, r, C("E0D0FF"), .3, 1); } return c;
    }

    static double Inside(int x, int y, (double x, double w, double top) m) { double u = Math.Abs(x + .5 - X(m.x)), hw = m.w * 32, cy = Y(m.top) + hw; double d = y + .5 < cy ? Math.Sqrt(u * u + (y + .5 - cy) * (y + .5 - cy)) : u; double low = y + .5 - (Y(.95) - 14); if (low > 0) d = Math.Max(d, hw - 14 + Math.Sqrt(Math.Max(0, low * low + Math.Pow(Math.Max(0, u - hw + 14), 2)))); return d - hw; }

    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); c.Shade(0, 0, w, fy, (x, y) => Scales(x, y, 34, Ramp("0A0818 130E2A 1D1640 2A2058 3C3078 5648A0"), .36, 8, .1));
        Glow(c, X(12), Y(6.5), 230, 170, C("3FA0B8"), .4, 1); foreach (var m in Tall) Glow(c, X(m.x), Y(5), 80, 150, C("6A6CE0"), .34, 1);
        // small round mirrors between the tall ones
        foreach (var (x, y, r, s) in new[] { (3.75, 4.3, 13, 1), (3.75, 6.9, 9, 2), (20.25, 4.3, 13, 3), (20.25, 6.9, 9, 4), (8.35, 7.9, 15, 5), (15.65, 7.9, 15, 6), (8.2, 4.0, 11, 7), (15.8, 4.0, 11, 8), (8.75, 5.85, 8, 9), (15.25, 5.85, 8, 10) }) c.Ellipse(new(X(x), Y(y)), r + 4, r + 4, (u, v) => { double d = Math.Sqrt(u * u + v * v) * (r + 4); int px = (int)(X(x) + u * r), py = (int)(Y(y) + v * r); return d > r + 3 ? Gold[1] : d > r + 1 ? Pick(Gold, .62 - v * .25, px, py) : d > r ? Gold[1] : Math.Abs(u - v - .5) < .16 || Math.Abs(u - v - .05) < .06 ? C("6FA8C8") : Pick(Ramp("141A44 1C2E66 24528A 2F86A2"), .4 - v * .4 + (Hash(s, 1, 2) - .5) * .3, px, py, .8); });
        // tall mirrors
        foreach (var m in Tall)
        {
            int hw = (int)(m.w * 32) + 16; for (int y = Y(m.top) - 16; y < fy; y++) for (int x = X(m.x) - hw; x <= X(m.x) + hw; x++)
            {
                double d = Inside(x, y, m), v = (y - Y(m.top)) / (double)(fy - Y(m.top)); if (d > 9) continue; if (d < 0) { double g = Neon.Wrap(x - X(m.x) + y / 2, 96); double a = g is < 20 or (> 27 and < 33) ? .2 : .08; if (d > -2) a = .5; Put(c, x, y, Rgba.Lerp(C("9FD8F0"), C("3A3C9A"), v).WithAlpha((byte)(255 * a))); continue; }
                Put(c, x, y, d < 1.2 ? Abyss : d < 2.4 ? Gold[6] : d < 7 ? Pick(Gold, .6 - (x - X(m.x)) / (double)hw * .16 - v * .16 - Math.Abs(d - 4) * .05, x, y, .4) : d < 8 ? Gold[1] : Abyss);
            }
            foreach (int s in new[] { -2, 2, -1, 1, 0 }) Feather(c, new(X(m.x), Y(m.top) - 1), s * 27, 25 - Math.Abs(s) * 3, 7, .85); c.Ellipse(new(X(m.x), Y(m.top) - 2), 5, 5, (u, v) => u + v < -.4 ? Gold[7] : Gold[4]);
        }
        // the round one: bead frame with petals, its hole is filled by the endless mirror
        for (int k = 0; k < 26; k++) { double a = k * 360 / 26.0; Petal(c, new Pt(X(RX), Y(RY)) + new Pt(0, -(RR * 32 + 6)).Rotate(a), a, 22, 9.5, k % 2 == 0 ? Teal : Violet, .34, k, k % 2 == 0 ? Teal[5] : Violet[5]); }
        for (int y = Y(RY) - 96; y < Y(RY) + 96; y++) for (int x = X(RX) - 96; x < X(RX) + 96; x++) { double dx = x + .5 - X(RX), dy = y + .5 - Y(RY), d = Math.Sqrt(dx * dx + dy * dy) - RR * 32; if (d < 0) c.Erase(x, y); else if (d < 10) Put(c, x, y, d < 1 ? Abyss : d < 2 ? Gold[7] : d < 8 ? Pick(Gold, .56 - dy / 300 - dx / 500 - Math.Abs(d - 5) * .05, x, y, .4) : d < 9 ? Gold[1] : Abyss); }
        // the shaft of the lift
        c.Shade(X(10.2), 0, X(13.8), Y(9.45), (x, y) => { int a = x - X(10.2), b = X(13.8) - x; return a < 5 || b < 5 ? Pick(Gold, .5, x, y) : Pick(Shell, .1 + Math.Sin(a / 115.0 * Math.PI) * .26, x, y, .6); }); c.Shade(X(9.9), Y(9.45), X(14.1), Y(9.3), (x, y) => y == Y(9.45) ? Gold[6] : Gold[3]);
        // skirting: low and calm, one solid rail
        c.Shade(0, Y(.72), w, fy, (x, y) => y == Y(.72) ? Gold[4] : y == Y(.72) + 1 ? Gold[2] : y > fy - 3 ? Abyss : Pick(Violet, .1 + .08 * Math.Sin((Neon.Wrap(x, 36) + .5) / 36 * Math.PI), x, y, .6));
        Neon.Calm(c, 3.6, 1.2, .68, Night); return c;
    }

    /// <summary>Two mirrors face to face: rings of light that run away into the distance. One loop moves every ring one place further.</summary>
    static PixelCanvas Endless() => PixelCanvas.Strip(Frames(24, 168, 168, (c, _, t) => c.Shade(0, 0, 167, 167, (x, y) =>
    {
        double dx = x + .5 - 84, dy = y + .5 - 84, d = Math.Sqrt(dx * dx + dy * dy); if (d > 83) return Rgba.Clear; var q = Night;
        for (int i = 0; i < 12; i++)
        {
            double z = i - t, s = Math.Pow(.8, z + 1) * 90, ox = 9 * (1 - Math.Pow(.8, z)) , oy = -7 * (1 - Math.Pow(.8, z)), e = Math.Sqrt((dx - ox) * (dx - ox) + (dy - oy) * (dy - oy)); if (e > s) break; double near = Math.Pow(.9, z), b = s - e, a = Math.Atan2(dx - ox, oy - dy), th = Math.Max(1, s * .035); double fade = Math.Clamp(z + 1, 0, 1); double hue = i % 2 == 0 ? .5 : .05; hue += t * 0;
            if (b < th) q = Rgba.Lerp(q, Irid(((i & 1) == 0 ? .52 : .08), .62), (.45 + .5 * near) * fade); else if (b < th * 2) q = Rgba.Lerp(q, Irid(((i & 1) == 0 ? .52 : .08), .34), .8 * near * fade); else { double pet = Math.Abs(Math.Sin(a * 6)); q = b < s * .19 * (.35 + .65 * pet) ? Pick((i & 1) == 0 ? Teal : Violet, .3 + .14 * pet, x, y, .6) : Pick(Shell, .16 + z * .025, x, y, .8); }
        }
        double g = Math.Exp(-(Math.Pow(dx - 9, 2) + Math.Pow(dy + 7, 2)) / 130); q = Rgba.Lerp(q, C("DDFFF6"), Step(g, x, y, 6)); int gl = (int)(dx - dy * .6 + 200); return gl % 118 is < 13 or (> 19 and < 24) ? Rgba.Lerp(q, C("CFEFFF"), .1) : q;
    })));

    /// <summary>A soft band of light that walks over a tall mirror, then a long pause.</summary>
    static PixelCanvas Gleam() => PixelCanvas.Strip(Frames(32, 80, 216, (c, i, _) => { double pos = -90 + i * 13.0; if (i > 24) return; for (int y = 0; y < 216; y++) for (int x = 0; x < 80; x++) { double u = x + y * .5 - pos, v = Math.Max(0, 1 - Math.Abs(u - 12) / 14) * Math.Sin(Math.Clamp(y / 216.0, 0, 1) * Math.PI) * Math.Min(1, Math.Min(x, 79 - x) / 8.0); double s = Step(v, x, y, 5); if (s > 0) c.Set(x, y, C("D8F4FF").WithAlpha((byte)(64 * s))); } }));

    static void Mirrored(PixelCanvas c, double cx, double cy, double r, double t, double lit)
        => c.Ellipse(new(cx, cy), r, r, (u, v) =>
        {
            double lat = Math.Asin(Math.Clamp(v, -1, 1)), cs = Math.Cos(lat), rows = r > 20 ? 12 : 8, la = (lat / Math.PI + .5) * rows; int row = (int)la, n = Math.Max(4, (int)Math.Round(rows * 2 * Math.Cos(((row + .5) / rows - .5) * Math.PI))); double lon = Math.Asin(Math.Clamp(u / Math.Max(.01, cs), -1, 1)) / Tau * n + t * (row % 2 == 0 ? 1 : 1); int col = (int)Math.Floor(lon + 100); double fx = Frac(lon), fy = la - row; if (r > 14 && (fx < .1 || fy < .1)) return Rgba.Lerp(Abyss, Shell[2], lit);
            double l = .46 - u * .2 - v * .3, mid = (Math.Floor(lon) + .5 - t) / n * Tau, tw = Math.Pow(Math.Max(0, Math.Cos(mid * 2.6 + row * 1.7)), 6); return Rgba.Lerp(Abyss, Irid(.45 + row * .07 + mid * .22, Math.Clamp(l * .75 + tw * .42, .08, .97)), lit);
        });

    /// <summary>The mirror ball on its rod. It turns by one tile per loop.</summary>
    static PixelCanvas Ball() => PixelCanvas.Strip(Frames(24, 120, 116, (c, _, t) => { Halo(c, 60, 72, 52, C("9FE8F0"), 60, 5); c.Rect(59, 0, 3, 42, Shell[4]); c.Rect(59, 0, 1, 42, Shell[7]); c.Rect(54, 36, 13, 5, Gold[4]); c.Rect(54, 36, 13, 1, Gold[6]); Mirrored(c, 60.5, 72, 33, t, 1); foreach (var (x, y, p) in new[] { (46, 56, .1), (72, 66, .45), (56, 88, .75) }) { double a = Math.Pow(Math.Max(0, Math.Cos((t - p) * Tau)), 3); int l = (int)(a * 7); if (l < 2) continue; for (int j = -l; j <= l; j++) { var q = Pearl.WithAlpha((byte)(230 * (1 - Math.Abs(j) / (l + 1.0)))); c.Set(x + j, y, q); c.Set(x, y + j, q); } } }));
    static PixelCanvas Echo() => PixelCanvas.Strip(Frames(24, 44, 70, (c, _, t) => { c.Rect(22, 0, 1, 40, C("4A6AA0")); Mirrored(c, 22, 50, 15, 1 - t, .62); for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], C("24528A"), .4); }));

    /// <summary>Spots of light from the ball wander over the wall; one loop moves them by one place, and the tile closes at its sides.</summary>
    static PixelCanvas Flecks() => PixelCanvas.Strip(Frames(24, 256, 172, (c, _, t) => { for (int r = 0; r < 5; r++) for (int k = 0; k < 4; k++) { double x = (k + (r % 2) * .5 + t * (r % 2 == 0 ? 1 : -1) + 4) % 4 * 64, y = 14 + r * 34 + Math.Sin((x / 256) * Tau) * 5; double a = .5 + .3 * Math.Sin(x / 256 * Tau * 2 + r); foreach (int o in new[] { -256, 0, 256 }) c.Ellipse(new(x + o, y), 6, 4, (u, v) => { double s = Step((1 - (u * u + v * v) * .7) * a, (int)(x + u * 6 + 300), (int)(y + v * 4), 4); return s <= 0 ? Rgba.Clear : ((k + r) % 3 == 0 ? C("C8A8FF") : C("BFF5F0")).WithAlpha((byte)(82 * s)); }); } }));

    static PixelCanvas Prism() => PixelCanvas.Strip(Frames(24, 34, 104, (c, _, t) => { double a = Math.Sin(t * Tau) * 2; Pt o = new(17, 0); for (int k = 0; k < 4; k++) { Pt p = o + new Pt(0, 34 + k * 17).Rotate(a); double w = (k == 3 ? 6 : 4) * (.35 + .65 * Math.Abs(Math.Cos(t * Math.PI + k * .5))), h = k == 3 ? 13 : 7; c.Poly(new[] { p + new Pt(0, -h * .7), p + new Pt(w, 0), p + new Pt(0, h), p + new Pt(-w, 0) }, (x, y) => x < p.X ? (y < p.Y ? C("D8FFF8") : C("7FC8DC")) : y < p.Y ? C("8F9AE8") : C("5A4FC0")); } var top = o + new Pt(0, 29).Rotate(a); c.Line(o, top, Gold[3]); }));

    static PixelCanvas Rods() { var c = new PixelCanvas(150, 250); foreach (int x in new[] { 8, 140 }) { c.Rect(x, 0, 2, 246, Gold[2]); c.Rect(x, 0, 1, 246, Gold[4]); for (int y = 30; y < 240; y += 54) c.Ellipse(new(x + 1, y), 4, 4, (u, v) => u + v < -.3 ? Gold[6] : Gold[3]); c.Rect(x - 3, 242, 8, 6, Gold[3]); c.Rect(x - 3, 242, 8, 1, Gold[6]); } return c; }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var f = new PixelCanvas(w, Location.H); var d = C("04040B"); for (int x = 0; x < w; x++) { f.Rect(x, 0, 1, (int)(12 + 13 * Math.Abs(Math.Sin(x * Math.PI / 96))), d); f.Rect(x, 409, 1, 7, d); }
        // broken glass that fell with them
        foreach (var (x, h, l) in new[] { (110.0, 30, -8), (132, 20, 9), (300, 15, 4), (690, 18, -6), (872, 34, 8), (896, 22, -9) }) f.Poly(new Pt[] { new(x - 10, 416), new(x + l, 416 - h), new(x + 9, 416) }, d); f.Rim(0, -1, C("2F5A78")); f.Rim(-1, 0, C("1E3A58")); c.Blit(f, 0, 0); return c;
    }
}

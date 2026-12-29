using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Emo;
namespace EnvironmentForge;

/// <summary>Crimson Nocturne: the roof of the cathedral in the rain. A blood moon stands between two bell towers and its light runs down everything that is wet.</summary>
public static class EmoRoof
{
    const double W = 28, Mid = 14, F = .75, M = .4;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Far = Ramp("120E1E 1C1630 2A2044 3C2C58 543A6C 7C4C80 B0648C E48C9C"), Near2 = Ramp("0F0D18 1A1828 28273E 3A3A56 505270 70708E 9C8CA8 D8A8B4");

    public static Location Build(string root)
    {
        var L = new Location(root, "owl_roof", "Crimson Nocturne", W); PixelCanvas sky = Sky(L, .94, new(At(Mid, .94), 6.35, 92, 0, 250, .13, .5, 21)), far = Towers(L), mid = Buttresses(L), near = Near(L);
        L.Layer("sky", .94, -100, sky); L.Layer("far", F, -80, far); L.Layer("mid", M, -60, mid); Rgba Wet(int x) => Rgba.Lerp(Mist, Rose, Soft(230, 40, Math.Abs(x - X(Mid))) * .8); L.ScrollLayer("rain_far", -50, RainTile((int)(W + 2) * 32, 420, 15, .16, 5, Wet, 105), 15); L.Layer("near", 0, -40, near);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, .94), (far, F), (mid, M), (near, 0)), 3, .13, 1.45, Slate, Below)); L.ScrollLayer("rain_near", 12, RainTile((int)(W + 2) * 32, 74, 30, .16, 9, Wet, 95), 24); L.Layer("foreground", -.25, 50, Fore(L));
        var (a, b, d) = Deck(0); L.Slices("ledge", a, b, d); L.Platform("floor", 0, 0, W, null); L.Platform("gargoyle_left", 2.5, 2.6, 5, "ledge"); L.Platform("gargoyle_right", 20.5, 2.6, 5, "ledge"); (a, b, d) = Deck(3); L.Slices("arch", a, b, d); L.Platform("arch", 11.5, 5.2, 5, "arch");
        L.Save("gargoyle.png", Gargoyle()); L.Prop("beast_l", "gargoyle.png", 7.0, .75, -12); L.Prop("beast_r", "gargoyle.png", 21.0, .75, -12, flip: true); L.Save("spout.png", Spout(40, 48, 4, 16)); L.Prop("spout_l", "spout.png", 8.42, 0, -11, 8, 14); L.Prop("spout_r", "spout.png", 19.58, 0, -11, 8, 13, flip: true);
        L.Save("arch_piers.png", FreeArch()); L.Prop("arch_piers", "arch_piers.png", 14, 0, -13); L.Save("splash.png", Neon.Splash(256, 30, 5)); for (int i = 0; i < 4; i++) L.Prop("splash_" + i, "splash.png", 3.5 + i * 7, 0, 11, 8, 13 + i % 2, flip: i % 2 == 1); L.Save("rings.png", Rust.Rings(256, 24, 15, 7, 110)); for (int i = 0; i < 4; i++) L.Prop("rings_" + i, "rings.png", 3.5 + i * 7, -.95, -4, 12, 11 + i % 2, flip: i % 2 == 0);
        L.Save("raven.png", Raven(Rose)); L.Prop("raven_a", "raven.png", 5.1, 6.02, -39, 32, 7); L.Prop("raven_b", "raven.png", 24.2, 6.02, -39, 32, 6, flip: true); L.Save("lantern.png", Lantern()); L.Prop("lantern_l", "lantern.png", 1.55, 4.4, -14, 32, 8, "top-center"); L.Prop("lantern_r", "lantern.png", 26.45, 4.4, -14, 32, 7, "top-center", flip: true);
        L.Save("feather.png", Rust.Feather(120, 300, 2)); L.Prop("feather", "feather.png", 10.2, .4, -20, 32, 5); Walls(L, W, 0, 3, Blood);
        L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); L.Light(Mid, 6.3, "#C2183A", 9, .75); L.Light(Mid, 1.2, "#8A5A8C", 10, .3); L.Light(1.55, 3.6, "#F0B85A", 3.6, .5); L.Light(26.45, 3.6, "#F0B85A", 3.6, .5); L.Light(5, 5, "#A78BFF", 6, .22); L.Light(23, 5, "#A78BFF", 6, .22); L.WriteJson(); return L;
    }

    /// <summary>The facade far behind: two bell towers, a gallery between them, and a city of spires that drowns in haze.</summary>
    static PixelCanvas Towers(Location L)
    {
        var c = L.NewLayer(F); int w = c.Width; var dim = Far.Select(q => Rgba.Lerp(q, C("4A2444"), .42)).ToArray();
        for (int k = 0; k < 19; k++) { double x = k * w / 18.0 + (Hash(k, 1, 4) - .5) * 26; int hh = 46 + (int)(Hash(k, 2, 4) * 60), hw = 7 + (int)(Hash(k, 3, 4) * 8); int s = x < Px(Mid, F) ? 1 : -1; c.Rect((int)x - hw, Y(3.4) - hh / 2, hw * 2, 400, dim[2]); c.Rect(s > 0 ? (int)x + hw - 1 : (int)x - hw, Y(3.4) - hh / 2, 1, 200, dim[5]); Pinnacle(c, x, Y(3.4) - hh / 2 + 4, hw * .8, hh, (u, a, b) => u * s > .4 ? dim[5] : dim[2]); if (k % 2 == 0) for (int j = 0; j < 3; j++) c.Rect((int)x - 2, Y(3.4) - hh / 2 + 12 + j * 16, 3, 6, j == k % 3 ? C("C08A70") : dim[1]); }
        // gallery with small arches, under the moon
        int gy = Y(4.15), gx0 = Px(9.3, F), gx1 = Px(18.7, F); c.Shade(gx0, gy, gx1, 415, (x, y) => { int b = y - gy; if (b < 4) return Far[b == 0 ? 6 : 4]; double dx = Wrap(x - gx0, 16) - 7.5, a = Arch(dx, b - 16, 5); if (b < 34 && a < 0) return a > -1 ? Far[1] : Rgba.Clear; if (b is 36 or 37) return Far[5]; return Pick(Far, .36 - (b - 34) / 300.0 + (Wrap(b, 9) == 0 ? -.1 : 0), x, y, .5); });
        for (int k = 0; k < 7; k++) Pinnacle(c, gx0 + 12 + k * (gx1 - gx0 - 24) / 6.0, gy + 2, 2.4, 22, (u, x, y) => Far[u > 0 ? 5 : 3]);
        Tower(c, Px(7.75, F), 415, 52, 356, Far, 1, 3, .3); Tower(c, Px(20.25, F), 415, 52, 356, Far, -1, 5, .3); Glow(c, Px(Mid, F), Y(5.4), 260, 190, Rose, .34, .7); Neon.Calm(c, 5.0, 2.4, .3, C("4C3558")); return c;
    }

    /// <summary>Choir roofs and flying buttresses: they climb to both sides and leave the middle to the moon.</summary>
    static PixelCanvas Buttresses(Location L)
    {
        var c = L.NewLayer(M); int w = c.Width; foreach (int g in new[] { -1, 1 })
        {
            double S(double u) => Px(Mid + g * u, M); int lit = -g; Rgba Q(double t, int x, int y) => Pick(Near2, t, x, y, .45);
            // steep slate roof of a side chapel with a tall window under it
            double x0 = S(8.2), x1 = S(14.6); c.Shade((int)Math.Min(x0, x1), 0, (int)Math.Max(x0, x1) + 60, 415, (x, y) => { double u = Math.Abs(x - Px(Mid, M)) / 32.0, ridge = Y(8.7) + Math.Max(0, 10.9 - u) * 72; if (u < 8.2 || y < ridge) return Rgba.Clear; if (y > Y(4.4)) return Blocks(x, y, .4 + (u < 8.5 ? .2 : 0), 31, Near2, 30, 14); int r = Wrap(y, 8), k = Wrap(x + (y / 8) % 2 * 6, 12); return Q(.36 + (r == 0 ? -.14 : r == 1 ? .1 : 0) + (k == 0 ? -.1 : 0) + (Hash((x + (y / 8) % 2 * 6) / 12, y / 8, 4) - .5) * .14 + (y - ridge < 2 ? .36 : 0), x, y); });
            Window(c, S(11.6), Y(3.5), Y(1.2), 25, g < 0 ? 0 : 1, 11 + g, .62, .42, Near2);
            // two flyers with their piers
            foreach (var (u0, u1, y0, y1, n) in new[] { (4.6, 8.4, 4.1, 6.5, 0), (6.4, 10.6, 5.7, 8.1, 1) })
            {
                double a = S(u0), b = S(u1), dir = Math.Sign(b - a), len = Math.Abs(b - a); for (int k = 0; k < len; k++) { double t = k / len; int x = (int)(a + dir * k), up = (int)(Y(y0) + (Y(y1) - Y(y0)) * t), low = (int)(up + 11 + 46 * Math.Pow(1 - t, 2.2) * (1 - t) + 34 * t * t * .3); for (int y = up; y < low; y++) c.Set(x, y, y < up + 2 ? Near2[6] : y < up + 5 ? Q(.6, x, y) : y > low - 3 ? Near2[1] : Q(.4 + (k % 22 == 0 ? -.15 : 0), x, y)); if (k % 24 == 12) { c.Rect(x - 1, up - 5, 4, 5, Near2[4]); c.Set(x, up - 6, Near2[6]); } }
                int hw = 13 - n * 2; double px = S(u0); c.Shade((int)px - hw, Y(y0) - 6, (int)px + hw, 415, (x, y) => { double u = (x - px) / hw; return Blocks(x, y, .4 + u * lit * .16 + (u * lit > .88 ? .3 : 0), 40 + n, Near2, 20, 13); }); foreach (int s in new[] { 0, 60 }) { c.Rect((int)px - hw - 2, Y(y0) + s, hw * 2 + 5, 4, Near2[4]); c.Rect((int)px - hw - 2, Y(y0) + s, hw * 2 + 5, 1, Near2[6]); } Pinnacle(c, px, Y(y0) - 4, 9 - n, 74, (u, x, y) => Q(.4 + u * lit * .3, x, y));
            }
        }
        Glow(c, Px(Mid, M), Y(5.6), 380, 190, Rose, .3, .7); Veil(c, 5.2, 1.6, .34); return c;
    }

    /// <summary>What stands on the roof itself: the parapet behind the lane and the two stair turrets that carry the ledges.</summary>
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); Balustrade(c, 0, w, Y(1.5), fy, .4, 6, x => Math.Abs(x - X(12.6)) < 34 || Math.Abs(x - X(18.1)) < 22);
        foreach (int g in new[] { -1, 1 })
        {   // turret: buttress wall that ends in a gable, a raven's perch on top
            double cx = X(Mid + g * 9.1); int hw = 52; c.Shade((int)cx - hw - 4, Y(6.6), (int)cx + hw + 4, fy - 1, (x, y) =>
            {
                double u = (x + .5 - cx) / hw, top = Y(6.0) - 0 + Math.Abs(u) * 34 - 0; if (Math.Abs(u) > 1 || y < top) return Rgba.Clear; double a = Arch(x + .5 - cx, y - Y(4.9), 15, .8); if (y < Y(3.7) && a < 5) return a < 0 ? (a > -2 ? Slate[1] : Wrap(y, 10) < 3 ? Pick(Slate, .42, x, y) : Slate[1]) : Pick(Slate, .52 - a * .03, x, y, .3);
                if (y - top < 5) return Pick(Slate, y - top < 1.5 ? .84 : .5, x, y, .3); return Blocks(x, y, .44 - u * g * .12 + (u * -g > .95 ? .24 : 0), 51, Slate, 30, 15);
            }); Pinnacle(c, cx - hw + 2, Y(4.9), 5, 60, (u, x, y) => Pick(Slate, .42 - u * g * .26, x, y, .4)); Pinnacle(c, cx + hw - 2, Y(4.9), 5, 60, (u, x, y) => Pick(Slate, .42 - u * g * .26, x, y, .4)); c.Rect((int)cx - 6, Y(6.0) - 2, 12, 4, Slate[6]);
            foreach (int s in new[] { -1, 1 }) c.Shade((int)(cx + s * 62) - 5, Y(2.0), (int)(cx + s * 62) + 5, Y(2.0) + 18, (x, y) => y - Y(2.0) < 18 - Math.Abs(x - cx - s * 62) * 2 ? Pick(Slate, .4, x, y) : Rgba.Clear);
        }
        for (int k = 0; k < 42; k++) { int x = (int)(Hash(k, 1, 9) * w), y = Y(6.0) + (int)(Hash(k, 2, 9) * 180), l = 8 + (int)(Hash(k, 3, 9) * 26); for (int j = 0; j < l; j++) if (c.Get(x, y + j).A == 255 && y + j < fy) c.Set(x, y + j, Mist.WithAlpha(70)); }   // water runs
        Glow(c, X(Mid), Y(2.6), 300, 110, Rose, .22, .7); Veil(c, 4.2, 1.2, .62); return c;
    }

    /// <summary>A flying arch that has lost its roof. Two slim piers, its broken back is the highest place to stand.</summary>
    static PixelCanvas FreeArch()
    {
        const int w = 176, h = 172; var c = new PixelCanvas(w, h); double cx = w / 2.0; int spring = h - 92; c.Shade(0, 0, w - 1, h - 1, (x, y) =>
        {
            double dx = x + .5 - cx, a = Arch(dx, y - spring, 60, .12); if (a < 0 || Math.Abs(dx) > 79 - (y < 26 ? (26 - y) * .1 : 0)) return Rgba.Clear; if (y > spring && a > 15) return Rgba.Clear; if (y <= spring && a > 15 && Math.Abs(dx) > 75) return Rgba.Clear;
            double t = .46 + (a < 2 ? .22 : a < 4 ? -.18 : 0) + (dx < 0 ? .04 : -.04) + (Fbm(x / 8.0, y / 8.0, 6, 2) - .5) * .24; if (y > spring) t += Math.Sin(a / 15 * Math.PI) * .12 - .04; else { double q = Frac(Math.Atan2(y - spring, dx) * 6.5); if (a < 15) t += q < .08 ? -.24 : 0; else if (Wrap(x + y / 13 * 9, 22) == 0 || y % 13 == 0) t -= .2; } return Pick(Slate, t, x, y, .4);
        });
        foreach (int g in new[] { -1, 1 }) { double px = cx + g * 67.5; for (int j = 0; j < 9; j++) c.Rect((int)px - 11 + (j is > 2 and < 6 ? 2 : 0), spring - 2 + j, j is > 2 and < 6 ? 18 : 22, 1, Slate[j == 0 ? 7 : j < 3 ? 5 : j < 6 ? 3 : 5]); for (int j = 0; j < 12; j++) c.Rect((int)px - 11, h - 12 + j, 22, 1, Slate[j == 0 ? 6 : 4]); }
        Neon.Calm(c, 3.2, .8, .72, Lane, h / 32.0); return c;
    }

    /// <summary>Raven that shakes the rain off now and then. 32 x 28, 32 frames.</summary>
    public static PixelCanvas Raven(Rgba rim) => PixelCanvas.Strip(Frames(32, 32, 28, (c, i, _) =>
    {
        int look = i is > 10 and < 18 ? -1 : 1, bob = i is 6 or 7 or 20 ? 1 : 0; double puff = i is > 23 and < 30 ? 1.4 * (i % 2) + .8 : 0; var b = C("12101C"); c.Ellipse(new(15, 17 + bob), 6.4 + puff, 7 + puff * .5, b, 24); c.Poly(new Pt[] { new(10, 17), new(3 - puff, 27), new(8, 27), new(15, 21) }, b); c.Ellipse(new(17 + look, 8 + bob), 4, 3.8, b); c.Poly(new Pt[] { new(17 + look * 4, 6 + bob), new(17 + look * 10, 9 + bob), new(17 + look * 4, 11 + bob) }, C("3A3F4F")); c.Rect(14, 24, 1, 4, b); c.Rect(18, 24, 1, 4, b); c.Rim(0, -1, rim); if (i is not (15 or 16)) c.Set(17 + look * 2, 7 + bob, Moon);
    }));
    /// <summary>Iron lantern on a bracket chain, the only warm light up here. 64 x 72, 32 frames.</summary>
    public static PixelCanvas Lantern() => PixelCanvas.Strip(Frames(32, 64, 72, (c, i, t) =>
    {
        double a = Math.Sin(t * Tau) * 6; Pt P(double u, double v) => new Pt(32, 0) + new Pt(u, v).Rotate(a); c.Line(P(0, 0), P(0, 16), Iron[4]); c.Poly(new[] { P(-3, 15), P(3, 15), P(9, 23), P(-9, 23) }, Iron[3]); c.Line(P(-9, 23), P(9, 23), Iron[5]); c.Poly(new[] { P(-7, 24), P(7, 24), P(6, 41), P(-6, 41) }, C("5A3424")); Pt f = P(0, 39); Emo.Flame(c, f.X, f.Y, 1.25, t * 4, .2); c.Line(P(-7, 24), P(-6, 41), Iron[4]); c.Line(P(7, 24), P(6, 41), Iron[2]); c.Line(P(0, 24), P(0, 28), Iron[3]); c.Poly(new[] { P(-8, 41), P(8, 41), P(5, 46), P(-5, 46) }, Iron[3]); Halo(c, f.X, f.Y - 5, 30 + 1.5 * Math.Sin(t * Tau * 5), Wax[4], 92, 5);
    }));

    static Rgba Below(int x, int y)
    {   // cornice, then the blind arcade of the nave wall far below, red light in its niches
        if (y < 40) return Pick(Slate, y == 33 ? .56 : .34 - (y - 33) * .02, x, y, .3); double dx = Wrap(x, 58) - 29, a = Arch(dx, y - 66, 19); if (a < -2) return Pick(Ramp("0B0B12 16101E 2A1428 4A1A32 74203C"), .1 + (y - 48) / 70.0 + (Noise(x / 5.0, y / 3.0, 4) - .5) * .2, x, y, .7); if (a < 2) return Slate[4]; return Blocks(x, y, .24 - (y - 40) / 330.0, 9, Slate, 28, 12);
    }
    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("07070C"); for (int k = 0; k * 34 < w; k++) { int x = k * 34 + 8, y = Y(-1.55) + (int)(Hash(k / 7, 2, 4) * 6); c.Rect(x, y, 2, 40, q); c.Poly(new Pt[] { new(x - 3, y), new(x + 1, y - 9), new(x + 5, y) }, q); if (k % 5 == 2) { c.Ellipse(new(x + 1, y + 10), 7, 7, (u, v) => u * u + v * v > .55 ? q : Rgba.Clear); } } c.Rect(0, Y(-1.86), w, 3, q); c.Rect(0, Y(-2.2), w, 40, q); c.Rim(0, -1, Red[3]); return c;
    }
}

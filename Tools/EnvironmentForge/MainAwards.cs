using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>His own award show. He gives, he receives, he claps. A gold claw as tall as a house, a stair of light, and a hall full of people who all clap in the same way.</summary>
public static class MainAwards
{
    const double W = 30, Mid = 15, D = .5, P = .2;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba Calm = C("20403C"), Black = C("07110F");

    public static Location Build(string root)
    {
        var L = new Location(root, "main_awards", "The Hitmaker Awards", W); PixelCanvas set = Set(L), hall = Hall(L), near = Near(L);
        L.Layer("set", D, -100, set); L.Layer("curtain", P, -70, hall); L.Layer("near", 0, -40, near);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (set, D), (hall, P), (near, 0)), Boards, Below, Ivory, Gilt[5], .5, .95));
        L.Save("audience.png", Audience(12, 32, 1.3, false)); for (int k = 0; k < 4; k++) L.Prop("audience_" + k, "audience.png", 5 + k * 12 - 1, -2.5, 50, 8, 7, parallax: -.25);
        L.Save("box.png", Audience(10, 17, .78, true)); foreach (var (x, y, i) in new[] { (2.62, 7.2, 0), (27.38, 7.2, 1), (2.62, 4.67, 2), (27.38, 4.67, 3) }) L.Prop("box_" + i, "box.png", At(x, P), y, -71, 8, 7, parallax: P);
        L.Save("bulbs.png", Bulbs()); L.Prop("bulbs", "bulbs.png", At(Mid, D), 6.55, -99, 12, 4, "center", parallax: D);
        L.Save("spot_a.png", Spot(256, 330, -9, 5)); L.Save("spot_b.png", Spot(256, 330, 8, 6)); foreach (var (x, a, i) in new[] { (7.4, true, 0), (11.4, false, 1), (18.6, false, 2), (22.6, true, 3) }) L.Prop("spot_" + i, a ? "spot_a.png" : "spot_b.png", x, 10.4, -42, 32, 4 + i * .4, "top-center", flip: i > 1);
        L.Save("glints.png", Glints(224, 200, 7, 24, 12, 5)); L.Prop("glints_a", "glints.png", 11.2, 6.6, -41, 24, 5, "center"); L.Prop("glints_b", "glints.png", 19.4, 6.4, -41, 24, 6, "center", flip: true);
        L.Save("paper.png", Paper()); L.Prop("paper_a", "paper.png", 8, .4, -39, 32, 4); L.Prop("paper_b", "paper.png", 22, .4, -39, 32, 3.6, flip: true);
        Walls(L, W, (a, x, y) => { if (a < 1) return Gilt[6]; int k = Wrap(y, 104); if (a < 8) return Metal(a / 4.0 - 1, x, y, Gilt, .9); if (a == 8) return Ink; if (k < 9) return Metal(k / 4.5 - 1, x, y, Old); return Velvet(x + 600, y, .4); });
        Deck(L, "podium", 24, Ivory, Gilt[5], (e, x, y) => { if (e < (y > 16 ? (y - 16) : 0)) return Rgba.Clear; if (y < 6) return Metal((y - 2) / 2.0 - 1, x, y); if (y == 6) return Ink; if (y < 17) { int k = Wrap(x, 16); if (k is > 5 and < 10 && y is > 9 and < 14) return y is 10 or 13 || k is 6 or 9 ? Gilt[6] : C("FFF6D6"); return Pick(Bottle, .42 - (y - 7) * .01, x, y, .3); } return y == 17 ? Gilt[4] : Bottle[1]; });
        L.Platform("floor", 0, 0, W, null); L.Platform("podium_left", 3, 2.6, 5, "podium"); L.Platform("podium_right", 22, 2.6, 5, "podium"); L.Platform("podium_top", 12, 5.2, 6, "podium");
        L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); L.Light(Mid, 6.8, "#FFC83D", 7, .6); L.Light(Mid, 2, "#FFE9B0", 5, .3); L.Light(5.5, 5, "#FFE9B0", 5, .35); L.Light(24.5, 5, "#FFE9B0", 5, .35); L.WriteJson(); return L;
    }
    /// <summary>Heavy green velvet in deep folds.</summary>
    static Rgba Velvet(double x, double y, double tone, double wave = 0) { double f = Math.Sin((x + Math.Sin(y / 70) * 3 + wave) / 5.2) * .5 + Math.Sin((x + wave) / 11.7 + 1) * .35; return Pick(Bottle, tone + f * .2 + (f > .62 ? .08 : 0) + (Fbm(x / 9, y / 60, 5, 2) - .5) * .08, (int)x, (int)y, .4); }

    static PixelCanvas Set(Location L)
    {
        var c = L.NewLayer(D); double cx = Px(Mid, D), cy = Y(6.55); c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx); double fan = Frac(a / Tau * 40); if (r < 124) return Pick(Bottle, .50 - r / 330 + (fan < .5 ? .05 : -.03), x, y, .5); if (r < 136) return Metal((r - 124) / 6 - 1, x, y, Gilt, .92);
            // fins of gold around the disc, one step darker with every ring
            int ring = (int)((r - 136) / 58); double f = Frac((r - 136) / 58), t = .40 - ring * .07 - f * .10 + (fan < .5 ? .07 : -.07); if (f < .05) return Pick(Old, .62 - ring * .08, x, y, .2); return ring % 2 == 0 ? Pick(Old, t, x, y, .5) : Pick(Bottle, t, x, y, .5);
        });
        Statue(c, cx, Y(2.75)); Stairs(c, cx); Neon.Calm(c, 3.7, 1.5, .5, Calm); return c;
    }
    /// <summary>The prize itself: a claw that closes around a record and will not give it back.</summary>
    static void Statue(PixelCanvas c, double cx, int foot)
    {
        var o = new PixelCanvas(260, 300); double ox = 130, oy = 296; const double Z = .76; Pt P(double x, double y) => new(ox + x * Z, oy - y * Z); Rgba G(double t, int x, int y) => Pick(Gilt, t, x, y, .25);
        void Arm(double x0, double y0, double x1, double y1, double a, double b) => o.Limb(P(x0, y0), P(x1, y1), a * Z, b * Z, (t, s) => { int x = (int)(P(x0, y0).X + s * a + t * 9), y = (int)(t * 60); return Metal(-s * .92, x, y, Gilt, .92 + .06 * (t - .5)); });
        // plinth
        for (int i = 0; i < 3; i++) { int hw = 56 - i * 11, y = (int)oy - 12 - i * 12; o.Shade((int)ox - hw, y, (int)ox + hw, y + 12, (x, yy) => { int j = yy - y; double v = (x + .5 - ox) / hw; return Math.Abs(v) > 1 ? Rgba.Clear : j < 3 ? Gilt[7 - j] : Metal(v, x, yy, i == 1 ? Bottle : Old, .9); }); }
        Record(o, P(4, 172).X, P(4, 172).Y, 66 * Z, Gilt, Skin, .56, .4);
        // forearm behind, the long blade in front of the disc, both with teeth
        Arm(-6, 40, -36, 112, 15, 19); Arm(-36, 112, -66, 196, 19, 15); o.Ellipse(P(-36, 112), 21 * Z, 20 * Z, (u, v) => G(.72 - u * .3 - v * .4, (int)(u * 20), (int)(v * 20)));
        var blade = new[] { P(-66, 196), P(-52, 232), P(-14, 252), P(28, 246), P(58, 214), P(64, 176) }; var sm = new List<Pt>(); for (int i = 0; i + 1 < blade.Length; i++) { Pt p0 = blade[Math.Max(0, i - 1)], p1 = blade[i], p2 = blade[i + 1], p3 = blade[Math.Min(blade.Length - 1, i + 2)]; for (int s = 0; s < 8; s++) { double t = s / 8.0, t2 = t * t, t3 = t2 * t; sm.Add((p1 * 2 + (p2 - p0) * t + (p0 * 2 - p1 * 5 + p2 * 4 - p3) * t2 + (p1 * 3 - p0 - p2 * 3 + p3) * t3) * .5); } } sm.Add(blade[^1]);
        for (int i = 0; i + 1 < sm.Count; i++) { double u = i / (double)sm.Count, ra = 12 * (1 - u) + 1.5, rb = 12 * (1 - (i + 1.0) / sm.Count) + 1.5; o.Limb(sm[i], sm[i + 1], ra, rb, (t, s) => Metal(-s * .95, (int)(u * 200), (int)(s * ra + 20), Gilt, 1)); if (i % 5 == 2 && i < 38) { Pt d = sm[i + 1] - sm[i], n = new Pt(d.Y, -d.X) * (1 / Math.Max(.01, d.Length)); Pt ctr = P(4, 172) - sm[i]; if (n.X * ctr.X + n.Y * ctr.Y < 0) n = n * -1; o.Limb(sm[i] + n * (ra * .7), sm[i] + n * (ra + 8.5 * (1 - u * .6)), 2.7, .6, Gilt[7]); } }
        for (int i = 1; i < 6; i++) { double t = i / 6.0; Pt a = P(-36 - 30 * t, 112 + 84 * t); o.Limb(a + new Pt(10, 2), a + new Pt(21, 5), 2.7, .6, Gilt[7]); }
        Arm(58, 36, 74, 0 + 30, 0.1, .1); o.Outline(Gilt[0]); c.Blit(o, (int)(cx - ox), foot - (int)oy + 14);
    }
    static void Stairs(PixelCanvas c, double cx)
    {
        for (int s = 0; s < 7; s++) { int y = Y(2.72) + s * 14; double hw = 104 + s * 24; c.Shade((int)(cx - hw), y, (int)(cx + hw), y + 14, (x, yy) => { int j = yy - y; double u = Math.Abs(x + .5 - cx) / hw; if (u > 1) return Rgba.Clear; if (j < 2) return Gilt[j == 0 ? 6 : 4]; if (j < 5) return Pick(Bottle, .42, x, yy, .2); if (j == 5) return Ink; double k = Math.Exp(-Math.Pow(u * 1.7, 2)); return Rgba.Lerp(Bottle[2], C("FFF0C4"), Rust.Step(.18 + .62 * k - (Wrap((int)(x - cx) + 4000, 20) < 2 ? .3 : 0), x, yy, 6)); }); }
    }
    static PixelCanvas Bulbs() => PixelCanvas.Strip(Frames(12, 288, 288, (c, i, _) => { for (int k = 0; k < 48; k++) { double a = k / 48.0 * Tau; if (Math.Sin(a) > .84) continue; double on = .45 + .55 * Math.Pow(.5 + .5 * Math.Cos((k / 12.0 - i / 12.0) * Tau), 2); Pop.Bulb(c, 144 + Math.Cos(a) * 130, 144 + Math.Sin(a) * 130, on, GoldC, 2); } }));

    /// <summary>The house: curtain open to both sides, two boxes full of guests on each wall, a swag with gold fringe on top.</summary>
    static PixelCanvas Hall(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width; double cx = Px(Mid, P); c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double wy = Location.Top - y / 32.0, dx = x + .5 - cx, u = Math.Abs(dx); double open = 205 + 66 * Math.Pow(Math.Clamp((wy - 2.6) / 7.4, 0, 1), 1.6) * -1 + (wy < 2.6 ? 30 * Math.Pow((2.6 - wy) / 2.6, .7) : 0); if (u < open) return Rgba.Clear; if (u < 296) { if (Math.Abs(wy - 2.6) < .11) return Metal((wy - 2.6) / .11, x, y, Gilt, .9); if (u < open + 4) return Gilt[u < open + 2 ? 5 : 3]; if (wy < .3) return wy > .2 ? Gilt[4] : Wrap(x, 3) == 0 ? Gilt[2] : Gilt[3]; return Velvet(dx > 0 ? x : 2 * cx - x, y, .36 - (u - open) * .0006, (wy - 2.6) * (u - open) * .06); }
            // the side of the hall with its boxes
            double s = u - 296; if (s < 12) return Metal(s / 6 - 1, x, y, Gilt, .9); if (s < 14) return Ink; for (int b = 0; b < 2; b++) { double by = b == 0 ? 7.25 : 4.72; if (wy > by && wy < by + 1.75 && s > 20 && s < 180) return Rgba.Clear; if (wy <= by && wy > by - .55 && s > 16 && s < 186) { double j = (by - wy) * 32; return j < 3 ? Gilt[6 - (int)j] : j > 15 ? Gilt[3] : Math.Abs(Wrap((int)s, 24) - 12) + Math.Abs(j - 9) < 4.4 ? Gilt[5] : Pick(Bottle, .42, x, y, .3); } }
            int q = Wrap((int)s, 40); return q < 1 || Wrap(y, 82) < 1 ? Bottle[1] : Pick(Bottle, .30 + (q < 3 ? .1 : 0) + ((q - 20) * (q - 20) + (Wrap(y, 82) - 41) * (Wrap(y, 82) - 41) * .24 < 90 ? .05 : 0), x, y, .4);
        });
        // box shadows behind the guests are the set behind; darken it by a plate of our own
        c.Shade(0, 0, w - 1, 415, (x, y) => { if (c.Get(x, y).A > 0) return Rgba.Clear; double u = Math.Abs(x + .5 - cx); return u > 296 ? Rgba.Clear : Rgba.Clear; });
        // the swag
        c.Shade(0, 0, w - 1, 130, (x, y) => { double u = (x - cx) / 118.0 + 100.5, f = Frac(u), sag = 20 + 26 * 4 * f * (1 - f); double tie = Math.Min(f, 1 - f) * 118; if (y > sag + 8) return Rgba.Clear; if (y > sag) return (x + y) % 2 == 0 ? Gilt[5] : Gilt[3]; if (y > sag - 3) return Gilt[6]; double fold = Math.Sin(y / Math.Max(.2, sag) * 26) * .16; return Pick(Bottle, .42 + fold - Math.Abs(f - .5) * .2 - (tie < 5 ? .12 : 0), x, y, .4); });
        Neon.Calm(c, 3.8, 1.6, .62, Calm); return c;
    }

    static PixelCanvas Near(Location L)
    {   // two small gold claws on stands, a lectern with an envelope, wires of the highest podium
        var c = L.NewLayer(0); int fy = Y(0); foreach (double x in new[] { 12.3, 17.7 }) { c.Rect(X(x), 0, 1, Y(5.2), Old[5]); c.Rect(X(x) + 1, 0, 1, Y(5.2), Bottle[0]); }
        foreach (var (a, b) in new[] { (3.0, 8.0), (22.0, 27.0) }) foreach (double x in new[] { a + .6, b - .6 }) { c.Shade(X(x) - 6, Y(2.6) + 20, X(x) + 6, fy - 1, (i, y) => y > fy - 7 ? Metal((i - X(x)) / 6.5, i, y, Old) : y % 26 < 2 ? Old[4] : Pick(Bottle, .5 - Math.Abs(i - X(x) + 2) * .045, i, y, .3)); }
        int lx = X(10.1); c.Shade(lx - 20, Y(1.62), lx + 20, fy - 1, (x, y) => { int j = y - Y(1.62); double hw = j < 7 ? 20 : 12 + Math.Max(0, j - 40) * .35; double v = (x + .5 - lx) / hw; if (Math.Abs(v) > 1) return Rgba.Clear; return j < 3 ? Old[6] : j == 7 ? Ink : Pick(Bottle, .52 - v * .16, x, y, .3); }); Record(c, lx, Y(.95), 8, Old, Skin, .5); c.Rect(lx - 7, Y(1.62) - 3, 14, 3, Cold[7]); c.Rect(lx - 1, Y(1.62) - 2, 2, 2, Gilt[4]); c.Limb(new(lx + 13, Y(1.62)), new(lx + 9, Y(1.62) - 13), .8, .8, Slate[6]); c.Ellipse(new(lx + 8.5, Y(1.62) - 15), 2.4, 3, Slate[4]);
        for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A == 255) c.Px[i] = Rgba.Lerp(Calm, c.Px[i], .8); return c;
    }

    /// <summary>One row of guests. The same guest, the same clap, at the same moment: hands apart for five frames, together for three. facing: seen from the front, in the boxes.</summary>
    static PixelCanvas Audience(int n, int step, double s, bool facing)
    {
        int w = n * step, h = facing ? 58 : (int)(60 * s); var line = facing ? Bottle[5] : Old[4]; var gap = new[] { 7.0, 8, 7, 4, 0, 0, 2, 5 }; return PixelCanvas.Strip(Frames(8, w, h, (c, i, t) =>
        {
            if (facing) c.Shade(0, 0, w - 1, h - 1, (x, y) => Pick(Bottle, .34 - y * .002, x, y, .5)); for (int k = 0; k < n; k++)
            {
                double x = (k + .5) * step, hy = h - 30 * s; var q = Black; double g = gap[i] * s; c.Limb(new(x, hy + 14 * s), new(x, h + 8), 8.5 * s, 9.5 * s, q); c.Ellipse(new(x, hy + 3 * s), 6.2 * s, 7 * s, q); c.Ellipse(new(x, hy - 1 * s), 6.6 * s, 4.6 * s, q); double up = facing ? 11 : -12; Pt e1 = new(x - (facing ? 9.5 : 12.5) * s, hy + (facing ? 22 : 7) * s), e2 = new(x + (facing ? 9.5 : 12.5) * s, hy + (facing ? 22 : 7) * s), a = new(x - g * .7 - 1.2 * s, hy + up * s), b = new(x + g * .7 + 1.2 * s, hy + up * s); foreach (var (e, m) in new[] { (e1, a), (e2, b) }) { c.Limb(new(x + Math.Sign(e.X - x) * 7 * s, hy + 14 * s), e, 2.6 * s, 2.2 * s, q); c.Limb(e, m, 2.2 * s, 1.8 * s, q); c.Limb(m, m + new Pt(0, -4 * s), 1.9 * s, 1.3 * s, facing ? line : q); }
            }
            c.Rim(0, -1, line, (x, y) => c.Get(x, y) == Black);
        }));
    }
    static PixelCanvas Spot(int w, int h, double lean, double sway) => PixelCanvas.Strip(Frames(32, w, h, (c, _, t) => Pop.Beam(c, w / 2.0, 0, lean + Math.Sin(t * Tau) * sway, h * .96, 5, 30, C("FFF0C4"), 44, 1.2)));
    static PixelCanvas Paper() => PixelCanvas.Strip(Frames(32, 200, 300, (c, _, t) => { for (int k = 0; k < 12; k++) { double a = Frac(t + Hash(k, 1, 3)), s = Math.Sin((a * 3 + Hash(k, 2, 3)) * Tau); int x = (int)(12 + Hash(k, 3, 3) * 176 + s * 7), y = (int)(a * 292); double al = Math.Min(1, Math.Sin(a * Math.PI) * 4); int hw = 1 + (int)(Math.Abs(s) * 2.5); c.Rect(x - hw, y, hw * 2, 2, (k % 3 == 0 ? Ivory : k % 3 == 1 ? Gilt[5] : Gilt[3]).WithAlpha((byte)(200 * al))); } }));

    static Rgba Boards(int x, int d)
    {   // black glass with one gold ring in the middle
        double u = (x - X(Mid)) / 176.0, v = (d - 15) / 11.0, r = Math.Sqrt(u * u + v * v); if (Math.Abs(r - 1) < .05) return Old[5]; if (Math.Abs(r - .8) < .03) return Old[3]; return Pick(Bottle, .24 + (r < .8 ? .06 : 0) + (Wrap(x - d * 2, 128) < 12 ? .05 : 0), x, d, .4);
    }
    static Rgba Below(int x, int y) { if (y < 39) return Metal((y - 32) / 3.5 - 1, x, y); if (y == 39) return Ink; int k = Wrap(x, 48) - 24; double r = Math.Sqrt(k * k + (y - 52) * (y - 52)); if (r < 5) return r < 3 ? C("FFF6D6") : Gilt[5]; if (r < 9) return Rust.Step((9 - r) / 9, x, y, 4) > .2 ? Gilt[2] : Bottle[1]; return Pick(Bottle, .36 - (y - 40) * .003, x, y, .3); }
}

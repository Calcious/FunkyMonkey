using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>The last song: an open stage on a warm evening, everything he was not. Nine marks on the boards, 2 units apart, Funky's in the middle. Nobody in the crowd moves like anybody else.</summary>
public static class MainStage
{
    const double W = 24, Mid = 12, D = .5, P = .2; public const double Gap = 2.0;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Eve = Ramp("2C1638 4A1E50 74285E A83C62 DC6448 F69044 FFBE58 FFE49A FFF6DC"), Plum = Ramp("140A1C 22102E 341A44 4A265C 663676 8A4E92 B87AB4 E8B8D8"), Wood = Ramp("1C0E14 341A1E 54301F 7C4A28 A86C36 D49A52 F4CC86"), Teal = Ramp("0C2226 143A3C 1F5A57 35887C 5CC0A8 B8F0DC");
    static readonly Rgba Calm = C("3E2656"), Magenta = C("F0227A");

    public static Location Build(string root)
    {
        var L = new Location(root, "main_stage", "Everybody's Song", W); PixelCanvas sky = Sky(L), set = Set(L), near = Near(L); L.Layer("sky", .9, -100, sky); L.Layer("set", P, -70, set); L.Layer("near", 0, -40, near);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, .9), (set, P), (near, 0)), Boards, Below, C("FFE9B8"), Wood[4], .24, .9));
        var cols = new[] { C("FFC83D"), C("F0227A"), C("5CE0C8"), C("FF9A3C"), C("B07CFF") }; L.Save("crowd_back.png", Pop.Crowd(256, 72, 12, .8, 5, C("2C1638"), C("DC6448"), cols, .45)); L.Save("crowd_front.png", Pop.Crowd(320, 92, 9, 1.15, 9, C("180C22"), C("F69044"), cols, .35)); for (int k = 0; k < 4; k++) L.Prop("crowd_back_" + k, "crowd_back.png", 1 + k * 7.6, -2.35, 48, 16, 9 + k, parallax: -.12, flip: k % 2 == 1); for (int k = 0; k < 4; k++) L.Prop("crowd_front_" + k, "crowd_front.png", -1 + k * 9.2, -3.1, 50, 16, 10 + k * .7, parallax: -.25, flip: k % 2 == 1);
        L.Save("bulbs.png", Strings()); for (int k = 0; k < 3; k++) L.Prop("bulbs_" + k, "bulbs.png", 4 + k * 8, 9.9, -38, 16, 5 + k * .4, "top-center");
        L.Save("ball.png", Pop.BallLoop(30, 26, 24, 4, .56, 12, C("FF9A3C"), Magenta)); L.Prop("ball", "ball.png", Mid, 10.4, -37, 24, 8, "top-center");
        L.Save("ray_a.png", Ray(256, 300, -12, 6, C("FFD070"))); L.Save("ray_b.png", Ray(256, 300, 11, 7, C("FF8AB4"))); foreach (var (x, a, i) in new[] { (4.5, true, 0), (9.0, false, 1), (15.0, true, 2), (19.5, false, 3) }) L.Prop("ray_" + i, a ? "ray_a.png" : "ray_b.png", x, 9.4, -39, 32, 5 + i * .4, "top-center", flip: i > 1);
        // the second row stands on a riser; light and pool of light are white, the ending tints them
        L.Save("riser.png", Riser(604, 40)); L.Prop("riser", "riser.png", Mid, 0, -3); L.Save("spot.png", Spot(176, 312)); L.Save("pool.png", Pool(112, 18));
        L.ScrollLayer("confetti", 12, Pop.Confetti((int)(W + 2) * 32, 46, .8, 7, cols, 210, (x, y) => true), 1.1);
        Walls(L, W, (a, x, y) => a < 1 ? C("FFE49A") : a < 6 ? Metal(a / 3.0 - 1, x, y) : Pick(Wood, .30 - a * .002 + (Fbm(x / 4.0, y / 70.0, 5, 3) - .5) * .3 + (Wrap(y, 96) < 3 ? -.14 : 0), x, y, .4));
        L.Platform("floor", 0, 0, W, null); L.Doc.spawns = EmoRun.Spawns(Mid, Mid + 4 * Gap, Mid); L.Light(Mid, 5, "#FFBE58", 11, .6); L.Light(4, 3, "#FF9A3C", 6, .4); L.Light(20, 3, "#FF9A3C", 6, .4); L.Light(Mid, 9, "#F0227A", 7, .35); L.WriteJson(); return L;
    }
    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.9); double cx = Px(Mid, .9), cy = Y(4.4); c.Shade(0, 0, c.Width - 1, 415, (x, y) => { double dx = x + .5 - cx, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy); if (r < 92) return Pick(Eve, .97 - (dy + 92) / 184 * .24, x, y, .5); double ray = Frac(Math.Atan2(dy, dx) / Tau * 26); return Pick(Eve, .80 - Math.Pow(r / 430, .7) * .80 + (ray < .5 ? .045 : -.045) + (Fbm(x / 100.0, y / 12.0, 4, 3) - .5) * .12, x, y, .7); }); return c;
    }
    /// <summary>A shell of wooden ribs, open to the sun, with a banner for each of the eight.</summary>
    static PixelCanvas Set(Location L)
    {
        var c = L.NewLayer(P); double cx = Px(Mid, P), cy = Y(1.2); c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double dx = (x + .5 - cx) / 1.32, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy); if (dy > 0) r = Math.Abs(dx); if (r < 176) return y > Y(2.9) ? Pick(Plum, .40 + (y < Y(2.9) + 2 ? .3 : 0) + (Wrap(x - (int)cx + 960, 48) < 2 ? -.12 : 0), x, y, .3) : Rgba.Clear; int ring = (int)((r - 176) / 30); double f = Frac((r - 176) / 30), plank = Frac(Math.Atan2(dy, dx) / Tau * 90); if (f < .16) return Metal(f / .08 - 1, x, y, Gilt, .92 - ring * .08); return Pick(Wood, .62 - ring * .10 - f * .10 + (plank < .06 ? -.16 : 0) + (Hash((int)(Math.Atan2(dy, dx) / Tau * 90) + 200, ring, 4) - .5) * .08, x, y, .4);
        });
        for (int k = 0; k < 40; k++) { double a = Math.PI + (k + .5) / 40 * Math.PI; Pop.Bulb(c, cx + Math.Cos(a) * 181 * 1.32, cy + Math.Sin(a) * 181, 1, C("FFD070"), 2); } Neon.Calm(c, 3.7, 2.4, .62, Calm); return c;
    }
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int fy = Y(0); void Amp(double x, double y, int w, int h, double[] rows) => Kit.Cabinet(c, X(x) - w / 2, Y(y) - h, w, h, Plum[..6], Gilt[4], Gilt[3], rows);
        foreach (double x in new[] { 1.3, 22.7 }) { Amp(x, 0, 70, 78, new[] { 25.0 }); Amp(x, 2.44, 62, 60, new[] { 12.0, 12 }); Amp(x, 4.31, 50, 34, new[] { 11.0 }); }
        foreach (double x in new[] { 3.6, 20.4 }) Amp(x, 0, 60, 44, new[] { 15.0 });
        // eight banners in the colors of the eight, and the sleeve of a record on each
        var tones = new[] { "8E3A1C FF9A3C", "143A6E 40E0FF", "4C5A34 C0CC88", "10584E 38E0B8", "7A5A14 FFD98A", "4E6420 B8E048", "3C2A6C B49CFF", "8C1C60 FF8CC8" }; for (int k = 0; k < 8; k++) { int g = k < 4 ? 0 : 1; double x = (g == 0 ? 2.9 + k * 1.75 : 15.85 + (k - 4) * 1.75); var m = Ramp(tones[k]); int x0 = X(x) - 19, y0 = Y(8.5 + (k < 4 ? k : 7 - k) * .28), h = 92; c.Rect(x0 - 3, y0 - 3, 45, 3, Gilt[5]); c.Rect(x0 + 19, 0, 1, y0 - 3, Wood[2]); c.Shade(x0, y0, x0 + 38, y0 + h, (i, j) => { double u = Math.Abs(i - x0 - 19); if (j - y0 > h - 14 + u * .7) return Rgba.Clear; double fold = Math.Sin((i - x0) * .42) * .12; return u is > 15 and < 17 ? m[1] : Rgba.Lerp(m[0], m[1], .10 + (.5 + fold > PixelCanvas.Bayer(i, j) ? .10 : 0)); }); Record(c, x0 + 19, y0 + 36, 13, new[] { Ink, Dim(m[0], .5), m[0], Rgba.Lerp(m[0], m[1], .5), m[1], Rgba.Lerp(m[1], White, .5) }, new[] { m[0], m[1] }, .45); }
        // microphones low, cables, a carpet edge
        for (int k = 0; k < 9; k++) if (k % 2 == 0) { double x = Mid + (k - 4) * Gap + .75; c.Rect(X(x), Y(1.5), 1, 48, Plum[6]); c.Rect(X(x) - 5, fy - 2, 11, 2, Plum[5]); c.Ellipse(new(X(x) + .5, Y(1.5) - 2), 2.2, 3, Plum[7]); } Neon.Calm(c, 3.4, 1.2, .68, Calm); return c;
    }
    static PixelCanvas Strings() => PixelCanvas.Strip(Frames(16, 256, 60, (c, i, t) => { for (int x = 0; x < 256; x++) { double u = x / 256.0; c.Set(x, (int)(4 + 130 * u * (1 - u)), Wood[1]); } for (int k = 0; k < 11; k++) { double u = (k + .5) / 11; int x = (int)(u * 256), y = (int)(4 + 130 * u * (1 - u)) + 4; double on = .6 + .4 * Math.Cos((t + Hash(k, 1, 3)) * Tau); Halo(c, x, y, 7, C("FFBE58"), (int)(110 * on), 3); Pop.Bulb(c, x, y, on, C("FFD070"), 2); } }));
    static PixelCanvas Ray(int w, int h, double lean, double sway, Rgba q) => PixelCanvas.Strip(Frames(32, w, h, (c, _, t) => Pop.Beam(c, w / 2.0, 0, lean + Math.Sin(t * Tau) * sway, h * .97, 5, 34, q, 46, 1.1)));
    static PixelCanvas Spot(int w, int h) { var c = new PixelCanvas(w, h); Pop.Beam(c, w / 2.0, 0, 0, h * 1.25, 5, 74, White, 150, .8); return c; }
    static PixelCanvas Pool(int w, int h) { var c = new PixelCanvas(w, h); c.Shade(0, 0, w - 1, h - 1, (x, y) => { double r = Math.Sqrt(Math.Pow((x + .5 - w / 2.0) / (w / 2.0), 2) + Math.Pow((y + .5 - h / 2.0) / (h / 2.0), 2)); return r > 1 ? Rgba.Clear : White.WithAlpha((byte)(r < .62 ? 150 : r < .84 ? 95 : 45)); }); return c; }
    /// <summary>Boards on top, a gold edge, pleated cloth in front with a row of small lamps.</summary>
    static PixelCanvas Riser(int w, int h)
    {
        var c = new PixelCanvas(w, h); c.Shade(0, 0, w - 1, h - 1, (x, y) =>
        {
            if (y < 7) return y == 0 ? Wood[3] : x % 26 == 0 ? Wood[2] : Pick(Wood, .58 + (Hash(x / 26, 2, 8) - .5) * .14, x, y, .4); if (y < 11) return Metal((y - 7) / 2.0 - 1, x, y); if (y == 11) return Ink;
            return Pick(Plum, .30 + Math.Sin(x / 18.0 * Tau) * .15 - (y - 11) * .004 + (x < 3 || x > w - 4 ? -.2 : 0), x, y, .4);
        });
        for (int x = 16; x < w - 8; x += 26) Pop.Bulb(c, x, 18, .85, C("FFD070"), 1); return c;
    }
    static Rgba Boards(int x, int d)
    {
        double k = 1 + d * .016, u = (x - X(Mid)) / k; int id = (int)Math.Floor(u / 22); bool mark = false; for (int i = 0; i < 9; i++) { double m = Math.Abs(u - (i - 4) * Gap * 32); if (d is > 7 and < 20 && Math.Abs(m - 0) < 13 && Math.Abs(Math.Sqrt(m * m + Math.Pow((d - 13) * 2.2, 2)) - 11) < 1.4) mark = i == 4 || (int)m % 4 < 3; } if (mark) return C("FFD070"); return Frac(u / 22) * 22 < 1 || d == 0 ? Wood[1] : Pick(Wood, .44 + (Hash(id, 1, 6) - .5) * .14 - d * .004 + (Fbm(x / 26.0, d / 2.0, 7, 2) - .5) * .12, x, d, .4);
    }
    static Rgba Below(int x, int y) { if (y < 38) return Metal((y - 32) / 3.0 - 1, x, y); if (y == 38) return Ink; int f = Wrap(x, 40); return Pick(Plum, .34 + Math.Sin(f / 40.0 * Tau) * .14 - (y - 38) * .003, x, y, .4); }

    /// <summary>Review only: all nine in their places.</summary>
    internal static void Band(string root, PixelCanvas s, Func<double, int> SX, int foot)
    {
        // the same places as in EndingBuilder: file, clip, frame, x and y of the feet, facing left
        foreach (var (who, clip, frame, x, y, left) in new[] { ("dub", "idle", 0, 12.0, 1.16, false), ("goat", "solo", 2, 6.3, 1.16, false), ("hawk", "attack_arpeggio", 4, 17.2, 1.16, true), ("pop", "conduct", 3, 20.1, 1.16, true), ("crow", "attack_bleeding_chorus", 0, 4.1, -.4, false), ("punk", "idle", 0, 8.6, -.4, false), ("rap", "cypher", 0, 15.7, -.4, true), ("owl", "idle", 0, 19.7, -.4, true), ("funky", "remix_feedback", 4, 12.0, -.4, false) })
        {
            string json = Path.Combine(root, "Assets", "Art", "Characters", who, who + ".anims.json"); if (!File.Exists(json)) continue; using var d = System.Text.Json.JsonDocument.Parse(File.ReadAllText(json)); int w = d.RootElement.GetProperty("frameWidth").GetInt32(), fy = d.RootElement.GetProperty("footY").GetInt32();
            var a = EmoRun.Actor(root, $"{who}/{who}_{clip}.png", w, frame); if (a != null) s.Blit(a, SX(x) - w / 2, foot - (int)Math.Round(y * 32) - a.Height + fy, left);
        }
    }
}

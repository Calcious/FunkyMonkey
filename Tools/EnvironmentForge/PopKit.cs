using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Shared hand of the Electro Pop Flamingo places: five-pointed stars, facets that split the light, ribbons, petals and chrome.
/// The lane (y 0 to 4) is always deep blue and violet, never pink, so that a pink flamingo and a teal and orange monkey both stand out from it. Pink and gold live above it.
/// </summary>
public static class Pop
{
    public static readonly Rgba Ink = C("05061A"), Lane = C("1E2260"), LaneLow = C("171A4C"), Pink = C("FF1493"), Rose = C("FF69BA"), Blush = C("FFB6E8"), Purple = C("A020F0"), Blue = C("00BFFF"), Aqua = C("00FFFF"), Gold = C("FFD700"), Ice = C("E4F0FF"), Lip = C("DCE8FF"), LipLow = C("6E7CE0");
    public static readonly Rgba[] Navy = Ramp("05061A 0B0E30 131848 1E2466 2E388C 4656B4 7488DC B4C6F8 F0F6FF");
    public static readonly Rgba[] Violet = Ramp("08051A 150C36 261456 3C1E7C 5A2CA8 8044D8 AC78F8 D8B8FF F8F0FF");
    public static readonly Rgba[] Steel = Ramp("05061A 11163C 222C62 3E4E90 6C80BE A4BCE6 DCE8FF FFFFFF");
    public static readonly Rgba[] Warm = Ramp("1C0824 4A0E44 8C1468 D01C88 FF4FA8 FF8CC4 FFC4E4 FFF0F8");
    public static readonly Rgba[] Sea = Ramp("04102C 062C54 08548A 008CC8 00BFFF 58E0FF B4F4FF F4FFFF");
    public static readonly Rgba[] Gilt = Ramp("1C0E14 4C2A18 8C5A18 CC921A FFD700 FFE878 FFFADC");
    /// <summary>The bands into which her glass splits white light. No red: that belongs to the warnings.</summary>
    public static readonly Rgba[] Split = Ramp("FF69BA FFB478 FFE060 8CF0A8 40E0FF 4C8CFF A050FF");

    public static int X(double w) => Location.X(w);
    public static int Y(double w) => Location.Y(w);
    public static double Frac(double v) => v - Math.Floor(v);
    public static int Wrap(int a, int m) => ((a % m) + m) % m;
    public static double Soft(double a, double b, double v) { v = Math.Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }
    public static Rgba Dim(Rgba q, double k, Rgba? to = null) => Rgba.Lerp((to ?? Ink).WithAlpha(q.A), q, k);
    /// <summary>Color along her spectrum, 0 to 1, in clear bands.</summary>
    public static Rgba Band(double t) => Split[Math.Clamp((int)(t * Split.Length), 0, Split.Length - 1)];
    public static void Mix(PixelCanvas c, int x, int y, Rgba q, double k) { if (c.Inside(x, y)) { int i = y * c.Width + x; if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], q.WithAlpha(c.Px[i].A), Math.Clamp(k, 0, 1)); } }

    // ---------- stars ----------
    /// <summary>How big a star with its middle here would have to be to reach this point: 1 is the edge of a star with outer radius 1. Along one edge the value grows evenly, so bands of it are lines of even width.</summary>
    public static double Star(double dx, double dy, double rf = .46, double deg = 0)
    {
        double r = Math.Sqrt(dx * dx + dy * dy); if (r < 1e-9) return 0; double a = Math.Atan2(dx, -dy) - deg * Math.PI / 180, k = Tau / 5; a = Math.Abs(a - Math.Round(a / k) * k); double bx = rf * Math.Cos(k / 2), by = rf * Math.Sin(k / 2); return r * (Math.Cos(a) * by - Math.Sin(a) * (bx - 1)) / by;
    }
    /// <summary>Which half of which ray: 0 to 9. Even numbers face the light.</summary>
    public static int Ray(double dx, double dy, double deg = 0) => Wrap((int)Math.Floor((Math.Atan2(dx, -dy) - deg * Math.PI / 180) / Tau * 10), 10);
    /// <summary>Cut star of chrome or glass: ten facets, each with its own light.</summary>
    public static void Gem(PixelCanvas c, double cx, double cy, double r, double deg, Rgba[] m, double tone = .5, double rf = .46, double squeeze = 1, double edge = 0)
    {
        c.Shade((int)(cx - r - 1), (int)(cy - r - 1), (int)(cx + r + 1), (int)(cy + r + 1), (x, y) =>
        {
            double dx = (x + .5 - cx) / Math.Max(.04, Math.Abs(squeeze)), dy = y + .5 - cy, n = Star(dx, dy, rf, deg) / r; if (n > 1) return Rgba.Clear; int k = Ray(dx, dy, deg); double a = (k + .5) / 10 * Tau + deg * Math.PI / 180, side = a + (k % 2 == 0 ? 1.1 : -1.1); double l = tone + (Math.Sin(side) * -.55 - Math.Cos(side) * -.6) * .34 + (n > 1 - edge ? .3 : 0) + (1 - n) * .06; return Pick(m, l, x, y, .25);
        });
    }
    /// <summary>Star drawn as a tube of light.</summary>
    public static void Neon(PixelCanvas c, double cx, double cy, double r, double deg, Rgba core, Rgba glow, double th = 2, double reach = 8, int alpha = 120, double rf = .46, bool solid = false)
    {
        double d0 = r * rf * Math.Sin(Tau / 10) / Math.Sqrt(Math.Pow(1 - rf * Math.Cos(Tau / 10), 2) + Math.Pow(rf * Math.Sin(Tau / 10), 2)); double m = r * 1.1 + reach * 3; c.Shade((int)(cx - m), (int)(cy - m), (int)(cx + m), (int)(cy + m), (x, y) => { double e = Math.Abs(Star(x + .5 - cx, y + .5 - cy, rf, deg) / r - 1) * d0; if (e < th / 2) return core; if (e < th / 2 + 1.1) return solid ? glow : glow.WithAlpha(235); double k = Rust.Step(Math.Pow(Math.Max(0, 1 - e / (reach + th)), 1.8), x, y, 5); return k > 0 ? glow.WithAlpha((byte)(alpha * k)) : Rgba.Clear; });
    }
    /// <summary>Small sharp glint, four long rays.</summary>
    public static void Glint(PixelCanvas c, int x, int y, int r, Rgba core, Rgba arm) { for (int i = 1; i <= r; i++) { var q = arm.WithAlpha((byte)(255 - 190 * i / (r + 1))); c.Set(x + i, y, q); c.Set(x - i, y, q); c.Set(x, y + i, q); c.Set(x, y - i, q); if (i <= r / 3) { c.Set(x + i, y + i, q); c.Set(x - i, y - i, q); c.Set(x + i, y - i, q); c.Set(x - i, y + i, q); } } c.Set(x, y, core); }
    /// <summary>Glints that come and go, each in its own time. Seamless.</summary>
    public static PixelCanvas Glints(int w, int h, int n, int frames, int seed, int size = 5, Rgba? tint = null) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) => { for (int k = 0; k < n; k++) { double a = Math.Sin(Frac(t + Hash(k, 1, seed)) * Math.PI); int r = (int)(Math.Pow(a, 6) * (size + Hash(k, 4, seed) * size * .6)); if (r > 0) Glint(c, 8 + (int)(Hash(k, 2, seed) * (w - 16)), 8 + (int)(Hash(k, 3, seed) * (h - 16)), Math.Min(r, 8), C("FFFFFF"), tint ?? (k % 3 == 0 ? Gold : k % 3 == 1 ? Blue : Violet[6])); } }));

    // ---------- glass, chrome, light ----------
    /// <summary>Polished metal: the sky in the upper half, a hard horizon, the ground below. v runs from -1 to 1 across the shape.</summary>
    public static Rgba Chrome(double v, int x, int y, double gain = 1, Rgba[] m = null) { double t = v < -.8 ? .55 : v < 0 ? .5 + (v + .8) * .62 : v < .12 ? .06 : .16 + (v - .12) * .55; return Pick(m ?? Steel, t * gain, x, y, .35); }
    /// <summary>Triangles that lie edge to edge. Returns a number for the piece and the distance to its nearest edge.</summary>
    public static (int id, double edge) Facet(double x, double y, double size, int seed)
    {
        double gx = x / size, gy = y / size; int i = (int)Math.Floor(gx), j = (int)Math.Floor(gy); Pt V(int a, int b) => new(a + .5 + (Hash(a, b, seed) - .5) * .8, b + .5 + (Hash(a, b, seed + 1) - .5) * .8); Pt p = new(gx, gy); for (int b = j - 2; b <= j + 1; b++) for (int a = i - 2; a <= i + 1; a++) { Pt q0 = V(a, b), q1 = V(a + 1, b), q2 = V(a + 1, b + 1), q3 = V(a, b + 1); for (int k = 0; k < 2; k++) { Pt u = q0, v = k == 0 ? q1 : q2, w = k == 0 ? q2 : q3; double S(Pt s, Pt e) => ((e.X - s.X) * (p.Y - s.Y) - (e.Y - s.Y) * (p.X - s.X)) / (e - s).Length; double d = Math.Min(S(u, v), Math.Min(S(v, w), S(w, u))); if (d >= 0) return (a * 57 + b * 131 + k * 17, d * size); } } return (0, 0);
    }
    /// <summary>Light that falls through a picture: straight cone with soft sides. from: where it starts, deg: 0 is straight down.</summary>
    public static void Beam(PixelCanvas c, double x0, double y0, double deg, double len, double w0, double w1, Rgba col, int alpha, double fade = 1, bool paint = false)
    {
        Pt o = new(x0, y0), d = new Pt(0, 1).Rotate(deg), n = new(d.Y, -d.X); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { Pt q = new Pt(x + .5, y + .5) - o; double a = (q.X * d.X + q.Y * d.Y) / len; if (a < 0 || a > 1) continue; double u = Math.Abs(q.X * n.X + q.Y * n.Y) / (w0 + (w1 - w0) * a); if (u > 1) continue; double k = Rust.Step((u < .55 ? 1 : (1 - u) / .45 * .85 + .15) * Math.Pow(1 - a, fade), x, y, 7); if (k > 0) { if (paint) Mix(c, x, y, col, alpha / 255.0 * k); else c.Set(x, y, col.WithAlpha((byte)(alpha * k))); } }
    }
    /// <summary>Slow searchlight with its foot at the bottom middle of the frame. Loops.</summary>
    public static PixelCanvas Search(int w, int h, int frames, double deg, double sway, double wide, Rgba col, int alpha) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) => Beam(c, w / 2.0, h - 2, 180 + deg + Math.Sin(t * Tau) * sway, h * 1.02, 3, wide, col, alpha, .8)));
    /// <summary>Lamp of the stage, seen from the side: a chrome can with barn doors. The light itself is a sprite of its own.</summary>
    public static void Can(PixelCanvas c, double x, double y, double deg, double s, Rgba light, double on = 1)
    {
        Pt P(double a, double b) => new Pt(x, y) + (new Pt(a, b) * s).Rotate(deg); c.Rect((int)x - 1, (int)(y - 11 * s), 2, (int)(9 * s), Steel[3]); c.Limb(P(0, -6), P(0, 7), 5.2 * s, 6.6 * s, (t, v) => Chrome(v, (int)(t * 20), (int)(v * 9), .8)); c.Limb(P(-7, 9), P(7, 9), 1.5 * s, 1.5 * s, Dim(light, .35 + .65 * on)); if (on > .4) c.Limb(P(-4.4, 9), P(4.4, 9), .8 * s, .8 * s, C("FFFFFF")); foreach (int g in new[] { -1, 1 }) c.Limb(P(g * 7.4, 8), P(g * 10, 14), .9 * s, .7 * s, Steel[g < 0 ? 5 : 3]);
    }
    /// <summary>Bulb of a show sign.</summary>
    public static void Bulb(PixelCanvas c, double x, double y, double on, Rgba? tint = null, int r = 1) { var q = tint ?? Gold; int a = (int)Math.Round(x), b = (int)Math.Round(y); c.Rect(a - r, b - r, r * 2, r * 2, Rgba.Lerp(Dim(q, .4), C("FFFBE8"), on)); if (on > .5) { var h = q.WithAlpha((byte)(120 * on)); c.Rect(a - r, b - r - 1, r * 2, 1, h); c.Rect(a - r, b + r, r * 2, 1, h); c.Rect(a - r - 1, b - r, 1, r * 2, h); c.Rect(a + r, b - r, 1, r * 2, h); } }
    /// <summary>Points at even steps along the outline of a star.</summary>
    public static IEnumerable<(Pt p, int i)> Along(double cx, double cy, double r, double deg, int perEdge, double rf = .46) { int n = 0; for (int k = 0; k < 10; k++) { Pt A(int j) => new Pt(cx, cy) + new Pt(0, -(j % 2 == 0 ? r : r * rf)).Rotate(j * 36 + deg); Pt a = A(k), b = A(k + 1); for (int i = 0; i < perEdge; i++) yield return (a + (b - a) * (i / (double)perEdge), n++); } }

    /// <summary>Ball of little mirrors, turned by four tiles in one loop. x, y, r in pixels.</summary>
    public static void Ball(PixelCanvas c, double cx, double cy, double r, double t, Rgba[] m, double tone, int seed, int rows, Rgba a, Rgba b)
    {
        c.Ellipse(new(cx, cy), r, r, (u, v) =>
        {
            double la = Math.Asin(Math.Clamp(v, -1, 1)), cl = Math.Cos(la), lo = Math.Asin(Math.Clamp(u / Math.Max(.02, cl), -1, 1)); double fr = (la / Math.PI + .5) * rows; int row = (int)fr; int n = Math.Max(4, (int)(rows * 2 * Math.Cos((row + .5) / rows * Math.PI - Math.PI / 2) / 4) * 4); double fc = (lo / Tau + 1) * n + t * 4; int col = (int)Math.Floor(fc); double ex = Math.Min(fc - col, 1 - fc + col) * Tau * r * cl / n * Math.Max(.1, Math.Cos(lo)), ey = Math.Min(fr - row, 1 - fr + row) * Math.PI * r / rows * Math.Max(.1, cl); if (Math.Min(ex, ey) < (r > 50 ? .8 : .55)) return m[1];
            double h = Hash(Wrap(col, 4) + 7, row, seed), z = Math.Sqrt(Math.Max(0, 1 - u * u - v * v)), l = tone + (-u * .34 - v * .5) * .5 + (h - .5) * .44 - (1 - z) * .16; if (h > .93) return Dim(C("FFFFFF"), .75 + tone * .3); if (h < .1) return Dim(a, tone + .35 - (1 - z) * .3); if (h < .18) return Dim(b, tone + .3 - (1 - z) * .3); return Pick(m, l, (int)(cx + u * r), (int)(cy + v * r), .2);
        });
    }
    public static PixelCanvas BallLoop(int r, int cord, int frames, int seed, double tone, int rows, Rgba a, Rgba b, bool glint = true) => PixelCanvas.Strip(Frames(frames, r * 2 + 16, cord + r * 2 + 10, (c, i, t) =>
    {
        int x = r + 8, y = cord + r; c.Rect(x - 1, 0, 2, cord + 2, Steel[3]); c.Rect(x - 4, cord - 4, 8, 5, Steel[4]); c.Rect(x - 4, cord - 4, 8, 1, Steel[6]); Ball(c, x, y, r, t, Steel, tone, seed, rows, a, b); if (glint) for (int k = 0; k < 3; k++) { double p = Math.Sin(Frac(t * 1 + k * .37) * Math.PI); if (p > .7) Glint(c, (int)(x + (Hash(k, 1, seed) - .6) * r), (int)(y + (Hash(k, 2, seed) - .7) * r), (int)(2 + r / 7.0 * (p - .7) * 3), C("FFFFFF"), Ice); }
    }));

    /// <summary>Letters for signs, drawn on a sheet of their own.</summary>
    public static PixelCanvas Word(string s, double h, Rgba core, Rgba glow, int alpha = 120, double gap = .4, double th = .1, int reach = 4)
    {
        int w = (int)(Rap.TextWidth(s, h, gap) + 16), hh = (int)(h + 16); var c = new PixelCanvas(w, hh); RapAlley.Plain(c, s, 8, 8, h, core, gap, th); if (reach > 0) { var on = c.Px.Select(q => q.A > 0).ToArray(); for (int y = 0; y < hh; y++) for (int x = 0; x < w; x++) if (!on[y * w + x]) { double b = 99; for (int j = -reach; j <= reach; j++) for (int i = -reach; i <= reach; i++) if (x + i >= 0 && y + j >= 0 && x + i < w && y + j < hh && on[(y + j) * w + x + i]) b = Math.Min(b, Math.Sqrt(i * i + j * j)); if (b <= reach) { double k = Rust.Step(Math.Pow(1 - b / (reach + 1), 1.5), x, y, 4); if (k > 0) c.Px[y * w + x] = glow.WithAlpha((byte)(alpha * k)); } } } return c;
    }

    /// <summary>A poster of her. kind chooses pose and colors.</summary>
    public static void Poster(PixelCanvas c, int x, int y, int w, int h, int kind, double keep = 1, Rgba? to = null)
    {
        var o = new PixelCanvas(w, h); var paper = new[] { Violet, Sea, Navy, Gilt }[kind % 4]; o.Shade(0, 0, w - 1, h - 1, (a, b) => { double u = (a - w * .5) / w, v = (b - h * .56) / h; double ray = Frac(Math.Atan2(v, u) / Tau * 14 + .1); return kind % 2 == 0 ? Pick(paper, ray < .5 ? .5 : .34, a, b, .2) : Pick(paper, .62 - b / (double)h * .4, a, b, .7); });
        if (kind % 4 is 0 or 2) Gem(o, w * .5, h * .46, w * .52, 0, kind % 4 == 0 ? Gilt : Violet, .6); else o.Ellipse(new(w * .5, h * .46), w * .4, w * .4, kind % 4 == 1 ? Blush : Violet[3]);
        var pose = new[] { Diva.Pose.Bust, Diva.Pose.Kick, Diva.Pose.Spin, Diva.Pose.Bow, Diva.Pose.Bird }[kind % 5]; Diva.Put(o, pose, w * .5, h * .86, Math.Min(w * 1.08, h * .84), Diva.Real, kind % 3 == 1); o.Rect(0, (int)(h * .87), w, h, paper[1]); for (int k = 0; k < 5; k++) o.Rect(4 + k * (w - 8) / 5, (int)(h * .91), (w - 8) / 5 - 2, Math.Max(2, h / 24), k == 2 ? Gold : paper[6]);
        for (int i = 0; i < w; i++) { o.Set(i, 0, Steel[6]); o.Set(i, h - 1, Steel[3]); } for (int i = 0; i < h; i++) { o.Set(0, i, Steel[5]); o.Set(w - 1, i, Steel[3]); } for (int i = 0; i < o.Px.Length; i++) o.Px[i] = Rgba.Lerp(to ?? Lane, o.Px[i], keep); c.Blit(o, x, y);
    }

    // ---------- floor, walls, decks ----------
    /// <summary>
    /// Polished floor of big panels that mirrors everything behind it. seams: columns (pixels) where two panels meet, straight down, so that panels lit by the game fit exactly.
    /// tone(panel) gives each panel its own dark light. Below the edge: front.
    /// </summary>
    public static PixelCanvas Ground(PixelCanvas src, int[] seams, double gain, Func<int, double> tone, Func<int, int, Rgba> front, Rgba[] m = null, Rgba? lip = null, Action<PixelCanvas> marks = null, double glow = 0)
    {
        m ??= Navy; var c = new PixelCanvas(src.Width, 80); int w = c.Width, fy = Y(0); var id = new int[w]; for (int x = 0; x < w; x++) id[x] = seams.Count(s => s <= x);
        c.Shade(0, 2, w - 1, 31, (x, y) =>
        {
            int d = y - 2, a = 2 + d * 7, wob = (int)Math.Round(Math.Sin(d * 1.1 + x * .04) * (.4 + d * .04)); double r = 0, g = 0, b = 0; for (int j = 0; j < 8; j += 2) { var p = src.Get(Math.Clamp(x + wob, 0, w - 1), Math.Max(0, fy - a - j)); r += p.R; g += p.G; b += p.B; } var mir = new Rgba((byte)Math.Min(255, r / 4 * gain), (byte)Math.Min(255, g / 4 * gain), (byte)Math.Min(255, b / 4 * gain));
            int left = id[x] == 0 ? -999 : seams[id[x] - 1], right = id[x] >= seams.Length ? w + 999 : seams[id[x]], e = Math.Min(x - left, right - 1 - x); if (x == left) return Ink; double t = tone(id[x]); if (y == 17 && glow <= 0) return Dim(mir, .5); if (e == 1 || y == 3 || y == 30) return Rgba.Lerp(Pick(m, t + .3, x, y, .2), mir, .3); if (e == 2 || y is 4 or 29) return Pick(m, t + .1, x, y, .2);
            double sheen = Wrap(x - y * 2 + id[x] * 37, 96) < 14 ? .08 : 0; return Rgba.Lerp(Pick(m, t + sheen - d * .003, x, y, .4), mir, .52);
        });
        marks?.Invoke(c); var top = lip ?? Lip; for (int x = 0; x < w; x++) { c.Px[x] = top; c.Px[w + x] = Rgba.Lerp(top, LipLow, .8); c.Px[31 * w + x] = Steel[4]; c.Px[32 * w + x] = Ink; } c.Shade(0, 33, w - 1, 79, front); return c;
    }
    public static int[] Seams(double from, double step, double to) { var o = new List<int>(); for (int n = 0; from + n * step <= to + 1e-6; n++) o.Add(X(from + n * step)); return o.ToArray(); }

    /// <summary>The wall at each end, face exactly at column 52: something to hang on and slide down. kind 0 chrome pier with a tube of light, 1 crystal, 2 stage tower.</summary>
    public static PixelCanvas Edge(int kind, int seed, Rgba light)
    {
        var c = new PixelCanvas(64, 416); const int face = 52; c.Shade(0, 0, face - 1, 415, (x, y) =>
        {
            int a = face - 1 - x; if (kind == 0) { int k = Wrap(y + seed * 7, 96); if (a < 1) return Steel[6]; if (k < 10) return k is 0 or 9 ? Ink : Chrome(k / 5.0 - 1, x, y, .8); if (a is 12 or 17) return Ink; if (a is > 12 and < 17) return a is 14 or 15 ? Rgba.Lerp(light, C("FFFFFF"), .5) : light; return a < 12 ? Pick(Steel, .5 - a * .028 + (k == 10 ? -.2 : 0), x, y, .3) : Pick(Navy, .36 - (a - 17) * .006 + (Wrap(y, 48) < 2 ? -.2 : 0), x, y, .3); }
            if (kind == 1) { double lean = Hash((y + seed * 31) / 72, 1, seed) * 8, k = Wrap(y + seed * 31, 72); double cut = 3 * Math.Abs(k - 36) / 36; if (a < cut - 1.4) return Rgba.Clear; if (a < cut + .6) return Ice; var (id, e) = Facet(x + 400, y + 90, 25, seed); return e < .8 ? Navy[6] : Pick(Hash(id, 2, seed) > .6 ? Violet : Navy, .28 + Hash(id, 1, seed) * .34 - a * .004, x, y, .3); }
            int t = Wrap(y, 48), dg = t < 24 ? t : 47 - t; if (a < 6) return a == 0 ? Steel[7] : Pick(Steel, .72 - a * .1, x, y, .2); if (a is > 28 and < 35) return Pick(Steel, .56 - (a - 28) * .07, x, y, .2); if (a < 29 && Math.Abs(a - 6 - dg * .96) < 2.4) return Steel[Math.Abs(a - 6 - dg * .96) < .9 ? 5 : 3]; if (t is 0 or 1) return Steel[4]; return a > 34 ? Pick(Navy, .2, x, y, .3) : Pick(Navy, .13, x, y);
        });
        if (kind == 0) Glow(c, 37, 208, 24, 420, light, .3, .5, (x, _) => x is < 34 or > 40); if (kind == 2) for (int k = 0; k < 8; k++) Bulb(c, 48, 24 + k * 52, 1, light, 2); return c;
    }
    public static void Walls(Location L, double w, int kind, int seed, Rgba light) { L.Save("edge_wall.png", Edge(kind, seed, light)); L.Prop("wall_left", "edge_wall.png", -.4, -2.5, 20); L.Prop("wall_right", "edge_wall.png", w + .4, -2.5, 20, flip: true); }

    /// <summary>Three slices of a deck. 0 glass walkway in chrome, 1 rail with lamps under it, 2 platform of the camera crane, 3 cut glass with stars at its ends, 4 mirrored step.</summary>
    public static (PixelCanvas, PixelCanvas, PixelCanvas) Deck(int kind, bool hot = false)
    {
        PixelCanvas S(int e)
        {
            int h = kind == 1 ? 34 : kind == 4 ? 20 : kind == 2 ? 24 : 22; var c = new PixelCanvas(32, h); int T(int x) => e < 0 ? x : 31 - x; var tube = hot ? Gold : kind == 3 ? Aqua : Blue;
            if (kind is 0 or 3)
            {
                c.Shade(0, 2, 31, 15, (x, y) => { if (e != 0 && T(x) < (y - 2) * .5) return Rgba.Clear; if (y is 2) return Steel[5]; if (kind == 0) { bool streak = Wrap(x + e * 32 - y * 2, 48) is < 9 or (> 13 and < 16); return y > 12 ? Chrome((y - 13) * .8 - .6, x, y, .9) : (streak ? Navy[6] : Navy[4]).WithAlpha(225); } int k = Wrap(x + e * 32, 16), up = Wrap((x + e * 32) / 16, 2); bool tri = k * 13 / 16.0 > (up == 0 ? y - 2 : 15 - y); return Math.Abs(k * 13 / 16.0 - (up == 0 ? y - 2 : 15 - y)) < .8 ? Ice : Pick(tri ? Navy : Violet, tri ? .62 : .5, x, y, .2); });
                c.Rect(e < 0 ? 7 : 0, 16, e == 0 ? 32 : 25, 1, tube); c.Rect(e < 0 ? 7 : 0, 17, e == 0 ? 32 : 25, 1, Dim(tube, .55)); if (kind == 3 && e != 0) Gem(c, e < 0 ? 9 : 22, 12, 9.5, 0, hot ? Gilt : Steel, .62);
            }
            if (kind == 1)
            {
                c.Shade(0, 2, 31, 15, (x, y) => { int a = Wrap(x + e * 32, 16), d = a < 8 ? a : 15 - a; if (e != 0 && T(x) < 2) return Steel[5]; if (y < 5) return Pick(Steel, .7 - (y - 2) * .1, x, y, .2); if (y > 12) return Pick(Steel, .55 - (y - 13) * .14, x, y, .2); return Math.Abs(d - (y - 5)) < 1.5 ? Steel[4] : Navy[1]; }); var l = hot ? Gold : C("FFE9A8"); foreach (int x in e == 0 ? new[] { 16 } : new[] { e < 0 ? 12 : 20 }) { c.Rect(x - 1, 16, 3, 3, Steel[3]); c.Shade(x - 7, 18, x + 7, 28, (a, y) => Math.Abs(a - x) > 4 + (y - 18) * .3 ? Rgba.Clear : Chrome((a - x) / 7.0, a, y, .8)); c.Rect(x - 6, 29, 13, 2, l); c.Rect(x - 4, 31, 9, 1, C("FFFFFF")); c.Rect(x - 5, 32, 11, 1, l.WithAlpha(120)); }
            }
            if (kind == 2) { c.Shade(0, 2, 31, 19, (x, y) => { if (e != 0 && T(x) < Math.Max(0, y - 10)) return Rgba.Clear; if (e != 0 && T(x) == Math.Max(0, y - 10)) return Steel[6]; if (y < 6) return Wrap(x + e * 32 + y, 12) < 6 ? Gold : Navy[1]; if (y is 6 or 14) return Ink; if (y < 14) return Pick(Steel, .52 - (y - 7) * .03, x, y, .2); return Pick(Steel, .3, x, y, .2); }); if (e == 0) { c.Ellipse(new(16, 11), 2.2, 2.2, Steel[6]); } }
            if (kind == 4) c.Shade(0, 2, 31, 19, (x, y) => { if (e != 0 && T(x) < 1) return Steel[6]; if (y < 5) return Chrome((y - 2) * .5 - 1, x, y); if (y == 5) return Ink; bool streak = Wrap(x + e * 32 + y, 27) is < 7 or 10; return y > 17 ? Steel[2] : Pick(Steel, .34 + (streak ? .26 : 0) - (y - 6) * .01, x, y, .3); });
            c.Rect(0, 0, 32, 1, hot ? C("FFF4C0") : Lip); c.Rect(0, 1, 32, 1, hot ? Gold : Rgba.Lerp(Lip, LipLow, .7)); return c;
        }
        return (S(-1), S(0), S(1));
    }

    // ---------- people ----------
    /// <summary>One listener, seen from behind: some animal, hands up, with a glow stick. foot is the lower edge.</summary>
    static void Fan(PixelCanvas c, double x, double foot, double s, int kind, double t, double phase, Rgba body, Rgba rim, Rgba stick, bool arms)
    {
        double b = Math.Abs(Math.Sin((t + phase) * Tau)) * 3 * s, sway = Math.Sin((t + phase) * Tau) * 4 * s; double hy = foot - 25 * s - b; var o = new PixelCanvas((int)(64 * s) + 4, (int)(76 * s) + 4); double ox = o.Width / 2.0, oy = o.Height - 1 - (foot - hy); void Ear(double a, double len, double w) { foreach (int g in new[] { -1, 1 }) o.Poly(new[] { new Pt(ox + g * w * .3 * s, oy - 4 * s), new Pt(ox + g * a * s, oy - len * s), new Pt(ox + g * (w + 2) * s, oy - 1 * s) }, body); }
        o.Limb(new(ox, oy + 12 * s), new(ox, o.Height + 6), 10 * s, 11 * s, body); o.Ellipse(new(ox, oy), 7.4 * s, 7.8 * s, body); switch (kind % 6) { case 0: Ear(8, 16, 6); break; case 1: Ear(4, 24, 5); break; case 2: foreach (int g in new[] { -1, 1 }) o.Ellipse(new(ox + g * 7 * s, oy - 6 * s), 4 * s, 4 * s, body); break; case 3: for (int k = -2; k < 3; k++) o.Poly(new[] { new Pt(ox - 3 * s + k * 2 * s, oy - 5 * s), new Pt(ox + k * 4 * s, oy - (17 - Math.Abs(k) * 2) * s), new Pt(ox + 3 * s + k * 2 * s, oy - 5 * s) }, body); break; case 4: foreach (int g in new[] { -1, 1 }) { o.Limb(new(ox + g * 4 * s, oy - 6 * s), new(ox + g * 11 * s, oy - 13 * s), 2.2 * s, 1 * s, body); } break; default: o.Ellipse(new(ox, oy - 8 * s), 11 * s, 3 * s, body); o.Rect((int)(ox - 5 * s), (int)(oy - 14 * s), (int)(10 * s), (int)(7 * s), body); break; }
        if (arms) foreach (int g in kind % 3 == 0 ? new[] { -1, 1 } : new[] { kind % 2 == 0 ? 1 : -1 }) { Pt h = new(ox + g * 13 * s + sway, oy - 17 * s); o.Limb(new(ox + g * 8 * s, oy + 11 * s), new(ox + g * 14 * s, oy - 3 * s), 2.8 * s, 2.4 * s, body); o.Limb(new(ox + g * 14 * s, oy - 3 * s), h, 2.4 * s, 2 * s, body); if (stick.A > 0) { Pt e = h + new Pt(sway * .7 + g * 2 * s, -11 * s); o.Limb(h, e, 1.7 * s, 1.7 * s, stick); o.Limb(h, e, .7 * s, .7 * s, Rgba.Lerp(stick, C("FFFFFF"), .7)); } }
        o.Rim(0, -1, rim, (px, py) => o.Get(px, py) == body); c.Blit(o, (int)(x - ox), (int)(foot - o.Height + 1));
    }
    /// <summary>A stretch of crowd that sways along, 16 frames. rows from back to front.</summary>
    public static PixelCanvas Crowd(int w, int h, int n, double s, int seed, Rgba body, Rgba rim, Rgba[] sticks, double lit = .6, int frames = 16, double keep = 1) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        double m = 24 * s; for (int k = 0; k < n; k++) { double back = (n - 1 - k) / (double)n; double x = m + Hash(k, 1, seed) * .5 * (w - 2 * m) / n + (w - 2 * m) * Frac(k * .618 + .1), z = s * (1 - back * .3); var q = Hash(k, 3, seed) < lit ? Dim(sticks[(int)(Hash(k, 4, seed) * sticks.Length)], keep) : Rgba.Clear; Fan(c, x, h - back * 13 * s, z, (int)(Hash(k, 5, seed) * 6), t, Hash(k, 6, seed), Rgba.Lerp(body, rim, back * .3), Rgba.Lerp(body, rim, .8), q, Hash(k, 7, seed) < .85); }
    }));

    /// <summary>Paper stars, ribbons and petals in the air: a tile that repeats up and down.</summary>
    public static PixelCanvas Confetti(int w, int n, double s, int seed, Rgba[] cols, byte alpha = 230, Func<int, int, bool> ok = null)
    {
        const int h = 416; var c = new PixelCanvas(w, h); for (int k = 0; k < n; k++) { double x = 12 + Hash(k, 1, seed) * (w - 24), y = 12 + Hash(k, 2, seed) * (h - 24), a = Hash(k, 3, seed) * 180; if (ok != null && !ok((int)x, (int)y)) continue; var q = cols[(int)(Hash(k, 4, seed) * cols.Length)].WithAlpha(alpha); int kind = (int)(Hash(k, 5, seed) * 4); if (kind == 0) c.Shade((int)(x - 5 * s), (int)(y - 5 * s), (int)(x + 5 * s), (int)(y + 5 * s), (i, j) => Star(i + .5 - x, j + .5 - y, .46, a) < 4 * s ? q : Rgba.Clear); else if (kind == 1) for (int i = 0; i < 9 * s; i++) c.Set((int)(x + Math.Sin(i * .9 / s) * 2 * s), (int)(y - 4 * s + i), q); else { Pt d = new Pt(1, 0).Rotate(a) * (2 * s), e = new Pt(-d.Y * .5, d.X * .5); Pt o = new(x, y); c.Poly(new[] { o - d - e, o + d - e, o + d + e, o - d + e }, q); } } return c;
    }
    /// <summary>A rocket that bursts into a flower or a star, falls and fades. The rest of the loop is dark sky.</summary>
    public static PixelCanvas Firework(int size, int frames, int kind, Rgba a, Rgba b, int seed) => PixelCanvas.Strip(Frames(frames, size, size, (c, i, _) =>
    {
        double t = i / (frames * .8); if (t > 1 || i == 0) return; double m = size / 2.0, cy = size * .42; if (t < .16) { double y = size - (size - cy) * t / .16; c.Limb(new(m, y), new(m, Math.Min(size - 1, y + 12)), 1, .5, Rgba.Lerp(a, C("FFFFFF"), .5)); return; }
        double u = (t - .16) / .84, r = (1 - Math.Pow(1 - u, 3)) * size * .42, fade = 1 - Soft(.5, 1, u); int n = kind == 1 ? 40 : 30; for (int k = 0; k < n; k++) for (int ring = 0; ring < 2; ring++) { double an = (k + ring * .5) / n * Tau, len = kind == 1 ? 1 / Star(Math.Sin(an), -Math.Cos(an), .46) : .86 + .14 * Hash(k, ring, seed); double q = r * len * (ring == 0 ? 1 : .56); for (int tail = 0; tail < 5; tail++) { double z = q * (1 - tail * .07 * (1 - u * .5)); int x = (int)(m + Math.Sin(an) * z), y = (int)(cy - Math.Cos(an) * z + u * u * size * .12); double al = fade * (1 - tail * .2) * (u > .55 && Hash(k + i, ring, seed) > .6 ? .4 : 1); var w = tail == 0 && u < .6 ? Rgba.Lerp(ring == 0 ? a : b, C("FFFFFF"), .6) : ring == 0 ? a : b; if (al > .08) { c.Set(x, y, w.WithAlpha((byte)(230 * al))); if (tail < 3 && size > 120) { c.Set(x + 1, y, w.WithAlpha((byte)(230 * al))); c.Set(x, y + 1, w.WithAlpha((byte)(230 * al))); } } } }
        if (u < .16) { c.Ellipse(new(m, cy), 9 * (1 - u * 5), 9 * (1 - u * 5), C("FFFFFF")); }
    }));

    /// <summary>Hologram slab: she stands in it, split into bands and shifted. w x h, frames loop.</summary>
    public static PixelCanvas Holo(int w, int h, Diva.Pose a, Diva.Pose b, int frames, int seed, double keep = 1, bool flip = false) => PixelCanvas.Strip(Frames(frames, w, h, (c, i, t) =>
    {
        c.Shade(3, 0, w - 4, h - 9, (x, y) => { bool edge = x is 3 || x == w - 4 || y == 0; if (edge) return Dim(Ice, .55 + .45 * keep); if (x is 4 || x == w - 5) return Dim(Blue, keep).WithAlpha(150); bool streak = Wrap(x + y / 2, w) < 7; return (streak ? Navy[6] : Navy[4]).WithAlpha((byte)(y % 3 == 0 ? 74 : 50)); });
        double turn = Math.Cos(t * Tau), sw = Math.Max(.12, Math.Abs(turn)); var pose = turn > 0 ? a : b; double size = Math.Min(w * 1.1, h * .92); foreach (var (dx, q, al) in new[] { (-3.0, Pink, 90), (3.0, Aqua, 90), (0, C("A8D8FF"), 170) }) c.Shade(5, 2, w - 6, h - 12, (x, y) => { if ((y + i) % 4 == 0) return Rgba.Clear; int band = (y + 200) / 17; double shift = Hash(band, seed, 3) > .8 ? 3 * Math.Sin(t * Tau * 2 + band) : 0; double u = (x + .5 - w / 2.0 - dx - shift) / (size * (.55 + .45 * sw)) + .5, v = (y + .5 - (h - 12 - size * .97)) / size; if (flip) u = 1 - u; var (p, l) = Diva.At(pose, u, v); return p == Diva.Part.None ? Rgba.Clear : Rgba.Lerp(Dim(q, .4), q, l + (p is Diva.Part.Jacket or Diva.Part.Gold or Diva.Part.Boot ? .3 : 0)).WithAlpha((byte)(al * keep)); });
        c.Shade(0, h - 9, w - 1, h - 1, (x, y) => Chrome((y - h + 9) / 4.5 - 1, x, y, .7)); c.Rect(4, h - 10, w - 8, 1, Dim(Aqua, keep));
    }));
}

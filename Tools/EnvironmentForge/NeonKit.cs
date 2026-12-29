using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>Night, chrome and neon pieces shared by the five Synth Hawk places. Cyan is his attack color, so the lane never carries thin cyan lines.</summary>
public static class Neon
{
    public static readonly Rgba Ink = C("060614"), Pink = C("FF3DA5"), Violet = C("5B2BC4"), Cyan = C("35E6FF"), Ice = C("D6FBFF"), Sunset = C("FF8A5C"), Lip = C("DCDCFA"), LipLow = C("7F74C8"), Dark = C("0A0B24");
    public static readonly Rgba[] Steel = Ramp("0A0B1C 13152C 20233F 343A62 56628F 8FA3C8 D2DEF4");
    public static readonly Rgba[] Dusk = Ramp("070818 0B0C26 131238 1E184C 2E2168 47309A");
    public static readonly Rgba[] Windows = Ramp("6A4BC8 9A7CF0 C44AA8 5E86D8 C9B8FF");
    public static readonly Rgba[] Beam = Ramp("0A0B24 2C2272 5B2BC4 3F86F0 35E6FF D6FBFF");

    public static byte Mix(byte a, byte b, double t) => (byte)Math.Round(a + (b - a) * t);
    public static int Wrap(int a, int m) => ((a % m) + m) % m;

    /// <summary>Glass tube with a hot core and a stepped halo. Works on empty and painted canvases.</summary>
    public static void Tube(PixelCanvas c, IEnumerable<(Pt a, Pt b)> lines, double r, Rgba core, Rgba body, Rgba glow, double reach, int alpha, Func<int, int, bool> where = null)
    {
        var s = lines.ToArray(); if (s.Length == 0) return; double m = r + reach + 1;
        int x0 = (int)Math.Max(0, s.Min(q => Math.Min(q.a.X, q.b.X)) - m), x1 = (int)Math.Min(c.Width - 1, s.Max(q => Math.Max(q.a.X, q.b.X)) + m), y0 = (int)Math.Max(0, s.Min(q => Math.Min(q.a.Y, q.b.Y)) - m), y1 = (int)Math.Min(c.Height - 1, s.Max(q => Math.Max(q.a.Y, q.b.Y)) + m);
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
        {
            if (where != null && !where(x, y)) continue; double best = 1e9; Pt p = new(x + .5, y + .5);
            foreach (var (a, b) in s) { Pt d = b - a, q = p - a; double l = d.X * d.X + d.Y * d.Y, t = l < 1e-6 ? 0 : Math.Clamp((q.X * d.X + q.Y * d.Y) / l, 0, 1), k = (q - d * t).Length; if (k < best) best = k; }
            if (best <= r * .5) c.Set(x, y, core); else if (best <= r) c.Set(x, y, body);
            else if (reach > 0 && best < r + reach) { double t = 1 - (best - r) / reach, v = t * t * 4; int i = (int)v; if (v - i > PixelCanvas.Bayer(x, y)) i++; if (i > 0) c.Set(x, y, glow.WithAlpha((byte)(alpha * i / 4))); }
        }
    }
    public static IEnumerable<(Pt, Pt)> Path(params (double x, double y)[] p) { for (int i = 1; i < p.Length; i++) yield return (new(p[i - 1].x, p[i - 1].y), new(p[i].x, p[i].y)); }

    /// <summary>Front view hawk with raised wings, as neon strokes. side: -1 left half, 1 right half, 0 both.</summary>
    public static List<(Pt, Pt)> Hawk(double cx, double cy, double s, int side = 0)
    {
        var o = new List<(Pt, Pt)>(); Pt P(int k, double x, double y) => new(cx + k * x * s, cy + y * s);
        void L(int k, params (double x, double y)[] p) { for (int i = 1; i < p.Length; i++) o.Add((P(k, p[i - 1].x, p[i - 1].y), P(k, p[i].x, p[i].y))); }
        foreach (int k in side == 0 ? new[] { -1, 1 } : new[] { side })
        {
            L(k, (0, -1.5), (.12, -1.14), (.25, -.86), (.17, -.56), (0, -.3)); L(k, (0, -.74), (.24, -.86)); L(k, (.17, -.56), (.3, -.36));   // crest, cheek, beak, visor, neck
            L(k, (.3, -.36), (.62, -.5), (1.0, -.95), (1.5, -1.3), (1.3, -.62), (1.12, -.72), (1.02, -.2), (.84, -.34), (.7, .16), (.55, 0), (.3, .5)); // wing with saw-tooth feathers
            L(k, (.3, .5), (.42, .95), (.2, .82), (.02, 1.12)); L(k, (.02, 0), (.18, .28), (.02, .62));                                          // tail, breast
        }
        return o;
    }

    /// <summary>Tones the fighting lane down in dithered steps: full color above yTop, `keep` of it below yFull.</summary>
    public static void Calm(PixelCanvas c, double yTop, double yFull, double keep, Rgba? to = null, double top = Location.Top)
    {
        var d = to ?? Dark; for (int y = 0; y < c.Height; y++)
        {
            double t = Math.Clamp((yTop - (top - y / 32.0)) / (yTop - yFull), 0, 1); if (t <= 0) continue;
            for (int x = 0; x < c.Width; x++) { var p = c.Px[y * c.Width + x]; if (p.A == 0) continue; double v = t * 8; int i = (int)v; if (v - i > PixelCanvas.Bayer(x, y)) i++; c.Px[y * c.Width + x] = Rgba.Lerp(p, d.WithAlpha(p.A), (1 - keep) * i / 8); }
        }
    }

    /// <summary>Rolling cumulus bank lit from above. Rows of puffs, back to front; solid below.</summary>
    public static void Clouds(PixelCanvas c, double y0, double rise, double size, Rgba[] m, int seed, int rows = 3, double light = .7)
    {
        double step = size * .55; int n = (int)(c.Width / step) + 4;
        c.Shade(0, (int)(y0 + size * .5), c.Width, c.Height, (x, y) => Pick(m, .22 - (y - y0) / 500, x, y, .6));
        for (int r = 0; r < rows; r++) for (int i = -2; i < n; i++)
        {
            double x = i * step + (Hash(i, r, seed) - .5) * step + r * step * .4, h = Noise(x / (size * 2.6) + r * 3, r, seed + 1), y = y0 + r * size * .62 - rise * h * (1 - r * .25), q = size * (.42 + .5 * Hash(i, r, seed + 2) + h * .25), lit = light - r * .17;
            c.Ellipse(new(x, y), q, q * .72, (u, v) => { int px = (int)(x + u * q), py = (int)(y + v * q * .72); return Pick(m, lit - .1 - v * .55 - Math.Abs(u) * .12 + (Fbm(px / 9.0, py / 6.0, seed + 5, 2) - .5) * .5, px, py, .45); });
        }
    }

    /// <summary>Skyscraper slab. pitch and window sizes in pixels; whole floors and scattered rooms are lit.</summary>
    public static void Tower(PixelCanvas c, int x, int w, int top, int bottom, Rgba[] m, int seed, double lit, int px = 4, int py = 5, int ww = 2, int wh = 2, int roof = 0, Rgba[] glass = null)
    {
        glass ??= Windows; int cut = Math.Min(w / 2, 14);
        c.Shade(x, top, x + w - 1, bottom, (i, j) =>
        {
            int a = i - x, d = j - top; if (roof == 1 && d < cut - a) return Rgba.Clear; if (roof == 2 && d < a * cut / w) return Rgba.Clear; if (roof == 3 && d < Math.Abs(a - w / 2) * cut * 2 / w) return Rgba.Clear;
            int edge = roof switch { 1 => Math.Max(0, cut - a), 2 => a * cut / w, 3 => Math.Abs(a - w / 2) * cut * 2 / w, _ => 0 }; if (d - edge < 1) return m[3]; if (a == 0) return m[3]; if (a >= w - Math.Max(2, w / 5)) return m[0]; if (d - edge < 5) return m[1];
            int gx = (a - 2) / px, gy = d / py; bool win = (a - 2) % px < ww && d % py >= py - wh && a > 1; if (!win) return a % (px * 4) == 1 ? m[2] : m[1];
            double floor = Hash(gy, seed, 4), room = Hash(gx + gy * 57, seed, 5); bool on = floor < lit * .35 ? room < .85 : room < lit * .55; return on ? glass[(int)(Hash(gx / 3 + gy * 31, seed, 6) * glass.Length)] : m[0];
        });
    }

    /// <summary>Slanted rain. Falls a whole number of tile heights per loop; streaks never touch the side edges, so copies may start on any frame.</summary>
    public static PixelCanvas Rain(int w, int h, int drops, int frames, int len, double slant, int seed, Rgba col, int alpha) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        for (int i = 0; i < drops; i++)
        {
            int l = (int)(len * (.55 + .6 * Hash(i, 3, seed))); double span = h + l, y = (Hash(i, 1, seed) + t) % 1 * span, x = 2 + Hash(i, 2, seed) * (w - 4); int k = i % 3;
            for (int j = 0; j < l; j++) { double yy = y - j; int q = (int)Math.Floor(((x - slant * yy) % w + w) % w); if (q < 1 || q > w - 2) continue; c.Set(q, (int)yy, col.WithAlpha((byte)(alpha * (k == 0 ? 1 : .6) * (1 - (double)j / l * .75)))); }
        }
    }));

    /// <summary>Tiny splashes along a wet floor; base of the strip is the floor line.</summary>
    public static PixelCanvas Splash(int w, int n, int seed) => PixelCanvas.Strip(Frames(8, w, 8, (c, i, _) =>
    {
        for (int j = 0; j < n; j++) { int a = Wrap(i - (int)(Hash(j, 1, seed) * 8), 8), x = 5 + (int)(Hash(j, 2, seed) * (w - 10)); var q = Steel[5].WithAlpha((byte)(a == 0 ? 150 : 95)); if (a == 0) c.Set(x, 7, q); else if (a < 4) { c.Set(x - a, 7 - Math.Min(2, a), q); c.Set(x + a, 7 - Math.Min(2, a), q); if (a == 1) c.Set(x, 5, q); } }
    }));

    /// <summary>Hover drone seen from the front: a chrome pod with one lit eye strip, two arms and flat rotors.</summary>
    public static void Drone(PixelCanvas c, double x, double y, double r, Rgba[] m, Rgba eye, double tilt = 0)
    {
        foreach (int s in new[] { -1, 1 })
        {
            double hx = x + s * r * 1.65, hy = y - r * .7 + s * tilt; c.Limb(new(x + s * r * .6, y - r * .1), new(hx, hy + r * .15), Math.Max(.6, r * .16), Math.Max(.6, r * .13), m[1]); int rw = Math.Max(3, (int)(r * 1.5)), rh = r > 5 ? 2 : 1; c.Rect((int)(hx - rw / 2.0), (int)(hy - rh), rw, rh, m[2]); if (r > 5) c.Rect((int)(hx - rw / 2.0), (int)(hy - rh), rw, 1, m[3]); if (r > 5) c.Rect((int)hx - 1, (int)hy, 2, (int)(r * .4), m[1]);
        }
        c.Ellipse(new(x, y), r * .92, r * .86, (u, v) => v < -.55 ? m[3] : v < .1 ? m[2] : v < .6 ? m[1] : m[0]); int e = Math.Max(2, (int)(r * 1.1)), h = Math.Max(1, (int)(r * .28)); c.Rect((int)(x - e / 2.0), (int)(y - r * .1), e, h, eye);
    }

    public static PixelCanvas Trail(int w, int h, int frames, Action<PixelCanvas, double> draw) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) => draw(c, t)));

    /// <summary>Streams of flying cars: dots that move one gap per loop, white one way and pink the other.</summary>
    public static PixelCanvas Traffic() => Trail(320, 28, 8, (c, t) =>
    {
        for (int i = 0; i < 8; i++) { int a = Wrap((int)(i * 40 + t * 40 + Hash(i % 2, 1, 4) * 9), 320), b = Wrap((int)(i * 40 - t * 40 + 13), 320); if (a < 316) { c.Rect(a, 6, 2, 1, C("E8DCFF")); c.Set(a - 1, 6, C("7A62B8")); c.Set(a - 2, 6, C("4A3A88")); } if (b < 316) { c.Rect(b, 17, 2, 1, C("E0469A")); c.Set(b + 2, 17, C("7A2C7A")); c.Set(b + 3, 17, C("4A2468")); } }
    });

    public static PixelCanvas Beacon(Rgba col) => PixelCanvas.Strip(Frames(12, 24, 24, (c, i, _) => { double k = i < 2 ? 1 : i < 4 ? .55 : .15; c.Rect(11, 11, 2, 2, Rgba.Lerp(C("241A48"), col, k)); if (k > .5) { c.Set(11, 11, C("FFE4F6")); Halo(c, 12, 12, k > .9 ? 11 : 7, col, k > .9 ? 110 : 60); } }));

    /// <summary>Chrome pylon at both ends of a place; the inner 16 px are visible at the camera limit.</summary>
    public static PixelCanvas Edge(int seed)
    {
        var c = new PixelCanvas(64, 416); c.Rect(0, 0, 55, 416, Steel[0]); for (int y = 0; y < 416; y += 52) { Box(c, 26, y + 2, 28, 48, Steel, 1); c.Rect(30, y + 7, 14, 38, Steel[0]); for (int k = 0; k < 7; k++) c.Rect(32, y + 10 + k * 5, 10, 2, Hash(k, y, seed) < .3 ? C("47309A") : Steel[1]); c.Rect(48, y + 6, 3, 40, C(y < 200 ? "7A2C86" : "33225E")); }
        c.Rect(54, 0, 2, 416, C("4A4A86")); return c;
    }

    /// <summary>Three slices of a floating deck. kind: 0 chrome grating, 1 glass, 2 stage ring, 3 cargo drone, 4 lounge walkway.</summary>
    public static (PixelCanvas, PixelCanvas, PixelCanvas) Deck(int kind, bool broken = false)
    {
        PixelCanvas S(int e)
        {
            var c = new PixelCanvas(32, 26); int T(int x) => e < 0 ? x : 31 - x;   // T measures from the outer end
            c.Rect(0, 0, 32, 1, Lip); c.Rect(0, 1, 32, 1, LipLow); c.Rect(0, 2, 32, 3, Steel[3]); c.Rect(0, 4, 32, 1, Steel[1]);
            if (kind == 0 || kind == 4)
            {
                c.Rect(0, 5, 32, 9, Steel[1]); for (int x = 0; x < 32; x++) { int d = x % 16, z = d < 8 ? d : 15 - d; c.Set(x, 5 + z, Steel[3]); c.Set(x, 6 + z, Steel[2]); } c.Rect(0, 14, 32, 2, Steel[2]); c.Rect(0, 14, 32, 1, Steel[4]); c.Rect(4, 17, 24, 2, C("C23A92")); c.Rect(6, 17, 20, 1, C("FF9AD2")); c.Rect(3, 16, 26, 1, Steel[0]);
                if (e != 0) for (int k = 0; k < 6; k++) c.Rect(T(k), 2, 1, 16, k == 0 ? Steel[4] : k == 5 ? Steel[0] : Steel[3]);
            }
            if (kind == 1)
            {
                c.Shade(0, 5, 31, 15, (x, y) => (x + y) % 32 is < 5 or (> 9 and < 12) ? C("8FA0F0").WithAlpha(150) : C("3A3488").WithAlpha(170)); c.Rect(0, 16, 32, 2, Steel[4]); c.Rect(0, 18, 32, 1, Steel[1]); c.Rect(0, 5, 32, 1, C("6A62C8")); c.Rect(15, 5, 2, 11, Steel[3]);
                if (e != 0) { for (int k = 0; k < 7; k++) c.Rect(T(k), 2, 1, 17, k < 2 ? Steel[5] : k == 6 ? Steel[0] : Steel[3]); }
            }
            if (kind == 2)
            {
                c.Rect(0, 5, 32, 13, Steel[1]); c.Rect(0, 5, 32, 1, Steel[2]); c.Rect(2, 8, 28, 5, C("3A1450")); c.Rect(3, 9, 26, 3, broken ? C("7A2C86") : C("D23C9C")); c.Rect(4, 10, 24, 1, broken ? C("C44AA8") : C("FFB4E0")); c.Rect(0, 15, 32, 1, Steel[4]); c.Rect(0, 18, 32, 2, Steel[0]); for (int x = 3; x < 32; x += 8) c.Rect(x, 20, 4, 2, Steel[2]);
                if (broken) { c.Rect(12, 8, 6, 5, Steel[0]); c.Line(new(19, 5), new(23, 17), Steel[0]); }
                if (e != 0) { for (int k = 0; k < 12; k++) for (int y = 0; y < 26; y++) { double u = (12 - k) / 12.0, lim = 22 - u * u * 13; int x = T(k); if (y > lim) c.Erase(x, y); else if (y > lim - 2 && y > 2) c.Px[y * 32 + x] = Steel[4]; } }
            }
            if (kind == 3)
            {
                c.Rect(0, 5, 32, 14, Steel[2]); c.Rect(0, 5, 32, 2, Steel[3]); c.Rect(0, 17, 32, 2, Steel[0]); c.Rect(3, 9, 26, 5, Steel[0]); for (int x = 5; x < 28; x += 6) c.Rect(x, 10, 4, 3, C("8A58D8")); c.Rect(0, 19, 32, 2, Steel[1]);
                if (e != 0) { for (int k = 0; k < 26; k++) c.Rect(T(k), 7, 1, 16, k < 1 ? Steel[4] : k % 6 == 0 ? Steel[1] : Steel[2]); for (int k = 0; k < 26; k++) { c.Set(T(k), 7, Steel[4]); c.Set(T(k), 22, Steel[0]); } for (int k = 4; k < 22; k++) c.Rect(T(k), 11, 1, 7, k is > 7 and < 18 ? C(k is > 10 and < 15 ? "FFB4E0" : "D23C9C") : Steel[0]); for (int k = 0; k < 3; k++) for (int y = 23 - k; y < 26; y++) c.Erase(T(k), y); }
            }
            return c;
        }
        return (S(-1), S(0), S(1));
    }

    /// <summary>Soft light under a hovering platform.</summary>
    public static PixelCanvas Hover(Rgba col) => PixelCanvas.Strip(Frames(6, 48, 28, (c, i, t) =>
    {
        double k = .85 + .15 * Math.Sin(t * Tau); for (int y = 0; y < 28; y++) for (int x = 0; x < 48; x++) { double v = y / 28.0, u = Math.Abs(x + .5 - 24) / (9 + v * 14); if (u > 1) continue; double q = (1 - v) * (1 - u * u) * 4 * k; int s = (int)q; if (q - s > PixelCanvas.Bayer(x, y)) s++; if (s > 0) c.Set(x, y, col.WithAlpha((byte)(30 * s))); }
    }));

    /// <summary>Screens and billboards. kind 0: hawk emblem over an equalizer, 1: striped sun over a running grid, 2: wave forms, 3: hawk visor.</summary>
    public static PixelCanvas Board(int w, int h, int kind, int frames, double gain, bool torn = false) => PixelCanvas.Strip(Frames(frames, w, h, (c, i, t) =>
    {
        Box(c, 0, 0, w, h, Steel, 2); c.Rect(2, 2, w - 4, h - 4, Steel[0]); int W = w - 8, H = h - 8; var v = new PixelCanvas(W, H); var bg = C("0E0C30"); v.Fill(bg); double cx = W / 2.0;
        if (kind == 0)
        {
            v.Shade(0, 0, W, H, (x, y) => Pick(Ramp("0E0C30 1E1450 3A1E7E"), y / (double)H * .8, x, y)); for (int b = 0; b * 7 < W; b++) { int q = 4 + (int)(H * .34 * Math.Abs(Math.Sin(b * 1.7 + t * Math.PI * (1 + b % 2)))); for (int y = 0; y < q; y += 3) v.Rect(b * 7 + 1, H - 2 - y, 5, 2, y > H * .22 ? C("D23C9C") : C("5B2BC4")); }
            Tube(v, Hawk(cx, H * .46, H * (.29 + .012 * Math.Sin(t * Tau))), 1.5, C("C8F2FF"), C("38AEDC"), C("2C6AC8"), 6, 110);
        }
        if (kind == 1)
        {
            int hz = (int)(H * .62); v.Shade(0, 0, W, hz, (x, y) => Pick(Ramp("120E3A 2A1866 5A2490 A83290"), y / (double)hz, x, y)); double r = H * .36; v.Ellipse(new(cx, hz - r * .35), r, r, (a, b) => { int py = (int)(hz - r * .35 + b * r); return py >= hz || b > -.1 && (py - (int)(hz - r)) % 6 < 1 + (b + .1) * 3 ? Rgba.Clear : Pick(Ramp("F0A070 F0609A E040A0 B030A0"), (b + 1) * .55, (int)(cx + a * r), py, .4); });
            v.Rect(0, hz, W, H - hz, C("120A34")); for (int k = -9; k <= 9; k++) v.Line(new(cx + k * 5, hz), new(cx + k * 30, H + 4), C("7A34B8")); for (int k = 0; k < 6; k++) { double z = (k + t) / 6; v.Rect(0, hz + (int)((H - hz) * z * z), W, 1, C("9A3EC0")); } v.Rect(0, hz, W, 1, C("FF7AC4"));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 5; k++) { double x = cx + s * (W * .28 + k * W * .06), q = 6 + 16 * Hash(k, s, 7); v.Rect((int)x, hz - (int)q, (int)(W * .055), (int)q, C("1A1048")); }
        }
        if (kind == 2)
        {
            v.Shade(0, 0, W, H, (x, y) => x % 12 == 0 || y % 12 == 0 ? C("1E1A58") : bg); foreach (var (a, col) in new[] { (1, "5B2BC4"), (2, "D23C9C"), (3, "9FD8F0") }) { double prev = double.NaN; for (int x = 0; x < W; x++) { double y = H / 2.0 + Math.Sin(x * Tau * a / W + t * Tau * a) * H * .3 * Math.Sin(x * Math.PI / W); if (!double.IsNaN(prev)) v.Line(new(x - 1, prev), new(x, y), C(col)); prev = y; } }
        }
        if (kind == 3)
        {
            v.Shade(0, 0, W, H, (x, y) => { double a = Math.Atan2(y - H * .5, x - cx); return Math.Sin(a * 10 + t * Tau) > .4 ? C("241466") : C("120E3A"); }); Head(v, cx, H * .56, H * .5, t, 1);
        }
        int off = (int)(t * H); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var p = v.Px[y * W + x]; double g = gain * (y % 3 == 0 ? .68 : 1) * (Wrap(y - off, H) < 5 ? 1.18 : 1); v.Px[y * W + x] = new((byte)Math.Min(255, p.R * g), (byte)Math.Min(255, p.G * g), (byte)Math.Min(255, p.B * g)); }
        if (torn)
        {
            var o = (Rgba[])v.Px.Clone(); for (int y = 0; y < H; y++) { int band = y / 5, sh = Hash(band, i, 8) < .35 ? (int)((Hash(band, i, 9) - .5) * 26) : 0; bool snow = Hash(band, i / 2, 10) < .16; for (int x = 0; x < W; x++) { double tear = W * .66 + Noise(y / 7.0, 2, 44) * W * .26 - y * .22; if (x > tear) { v.Px[y * W + x] = x < tear + 2 ? C("8A5CD8") : (x * 3 + y) % 17 == 0 ? C("1E1A40") : Steel[0]; continue; } v.Px[y * W + x] = snow ? (Hash(x / 2, y + i * 7, 3) > .55 ? C("7A74B8") : C("15123A")) : o[y * W + Wrap(x + sh, W)]; } }
        }
        c.Blit(v, 4, 4); foreach (int x in new[] { 1, w - 3 }) for (int y = 3; y < h - 3; y += 11) c.Rect(x, y, 2, 2, Steel[4]);
    }));

    /// <summary>Front view portrait of Synth Hawk: crest, mirrored visor, beak. s = half the head height. tone 0..1 dims it.</summary>
    public static void Head(PixelCanvas c, double x, double y, double s, double t, double tone, bool glow = true)
    {
        Rgba D(string h) => Rgba.Lerp(Dark, C(h), tone); Pt P(double a, double b) => new(x + a * s, y + b * s);
        string[] blade = { "35A8D8", "D23C9C", "56C8F0", "E050B0", "56C8F0", "D23C9C", "35A8D8" };
        foreach (int i in new[] { 0, 6, 1, 5, 2, 4, 3 }) { double a = (i - 3) * .27, l = 1.75 - Math.Abs(i - 3) * .2, w = .17; Pt q = P(Math.Sin(a) * l + (i - 3) * .05, -.35 - Math.Cos(a) * l * .85), n = new Pt(Math.Cos(a), Math.Sin(a)) * (w * s), m = P(Math.Sin(a) * l * .55, -.35 - Math.Cos(a) * l * .5); Pt b = P((i - 3) * .1, -.35); c.Poly(new[] { b - n * .7, m - n, q, m + n * .6, b + n * .7 }, (px, py) => (px - m.X) * Math.Cos(a) + (py - m.Y) * Math.Sin(a) < -w * s * .15 ? D(blade[i]) : Rgba.Lerp(D(blade[i]), Dark, .45)); }
        c.Poly(new[] { P(-.5, -.75), P(.5, -.75), P(.72, -.3), P(.58, .3), P(.26, .62), P(0, .72), P(-.26, .62), P(-.58, .3), P(-.72, -.3) }, (px, py) => { double u = (px - x) / s; return u < -.35 ? D("3E4FB0") : u > .4 ? D("151650") : D("2A3288"); });
        c.Poly(new[] { P(-.24, .1), P(.24, .1), P(.13, .55), P(0, 1.0), P(-.13, .55) }, (px, py) => px < x ? D("C9D4F0") : D("6E7FB8"));
        double g = -1 + t * 3.2; c.Poly(new[] { P(-.86, -.42), P(.86, -.42), P(.7, .04), P(.16, .13), P(-.16, .13), P(-.7, .04) }, (px, py) => { double u = (px - x) / s, v = (py - y) / s; if (Math.Abs(u + v * .6 - g) < .1) return D("F0FBFF"); return v < -.36 ? D("D6FBFF") : v < -.2 ? D("4FB8E8") : v < -.08 ? D("6A50D8") : D("E048A8"); });
    }
}

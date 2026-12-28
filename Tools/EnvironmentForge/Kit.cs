using ForgeCore;
namespace EnvironmentForge;

/// <summary>Shared materials and set pieces so all three locations share one hand.</summary>
public static class Kit
{
    public static Rgba C(string h) => Rgba.Hex(h);
    public static Rgba[] Ramp(string hexes) => hexes.Split(' ').Select(Rgba.Hex).ToArray();
    public const double Tau = Math.PI * 2;

    public static double Hash(int x, int y, int seed)
    {
        unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177); h = (h ^ (h >> 13)) * 1274126177; h ^= h >> 16; return (h & 0xFFFFFF) / (double)0x1000000; }
    }
    static int Mod(int a, int m) => m <= 0 ? a : ((a % m) + m) % m;
    public static double Noise(double x, double y, int seed, int px = 0, int py = 0)
    {
        int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y); double fx = x - xi, fy = y - yi; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        double a = Hash(Mod(xi, px), Mod(yi, py), seed), b = Hash(Mod(xi + 1, px), Mod(yi, py), seed), c = Hash(Mod(xi, px), Mod(yi + 1, py), seed), d = Hash(Mod(xi + 1, px), Mod(yi + 1, py), seed);
        return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
    }
    public static double Fbm(double x, double y, int seed, int oct = 4, int px = 0, int py = 0)
    {
        double s = 0, a = .5, n = 0;
        for (int i = 0; i < oct; i++) { s += Noise(x, y, seed + i * 17, px, py) * a; n += a; a *= .5; x *= 2; y *= 2; px *= 2; py *= 2; }
        return s / n;
    }

    /// <summary>Choose a ramp color. dither 0 gives hard bands, 1 a full ordered dither.</summary>
    public static Rgba Pick(Rgba[] r, double t, int x, int y, double dither = 1)
    {
        double f = Math.Clamp(t, 0, 1) * (r.Length - 1); int i = (int)f;
        if (f - i > .5 + (PixelCanvas.Bayer(x, y) - .5) * dither) i++;
        return r[Math.Min(i, r.Length - 1)];
    }

    /// <summary>Chunky faceted rock: Worley cells with a lit plane per cell. Returns tone 0..1, -1 in cracks.</summary>
    public static double Rock(double x, double y, double size, int seed, double sy = 1)
    {
        double gx = x / size, gy = y / size / sy; int cx = (int)Math.Floor(gx), cy = (int)Math.Floor(gy);
        double d1 = 9, d2 = 9, ox = 0, oy = 0; int ix = 0, iy = 0;
        for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
        {
            double px = cx + i + Hash(cx + i, cy + j, seed), py = cy + j + Hash(cx + i, cy + j, seed + 1);
            double d = (px - gx) * (px - gx) + (py - gy) * (py - gy);
            if (d < d1) { d2 = d1; d1 = d; ox = gx - px; oy = gy - py; ix = cx + i; iy = cy + j; } else if (d < d2) d2 = d;
        }
        if (Math.Sqrt(d2) - Math.Sqrt(d1) < .07) return -1;
        double tilt = Hash(ix, iy, seed + 2) * Tau;
        return Math.Clamp(.42 + (Hash(ix, iy, seed + 3) - .5) * .35 - oy * .45 + (ox * Math.Cos(tilt)) * .25, 0, 1);
    }

    /// <summary>Tint opaque pixels toward a light color in stepped, dithered rings.</summary>
    public static void Glow(PixelCanvas c, double cx, double cy, double rx, double ry, Rgba col, double strength, double dither = .8, Func<int, int, bool> where = null)
    {
        const int steps = 7;
        for (int y = (int)Math.Max(0, cy - ry); y < Math.Min(c.Height, cy + ry); y++) for (int x = (int)Math.Max(0, cx - rx); x < Math.Min(c.Width, cx + rx); x++)
        {
            var p = c.Px[y * c.Width + x]; if (p.A == 0 || (where != null && !where(x, y))) continue;
            double u = (x + .5 - cx) / rx, v = (y + .5 - cy) / ry, d = Math.Sqrt(u * u + v * v); if (d >= 1) continue;
            double t = Math.Pow(1 - d, 1.4) * steps; int i = (int)t; if (t - i > .5 + (PixelCanvas.Bayer(x, y) - .5) * dither) i++;
            // Screen-like: keeps darks dark instead of fogging them.
            double k = strength * i / steps;
            byte Ch(byte a, byte b) => (byte)Math.Min(255, a + (b - a) * k * (.35 + .65 * Math.Min(1, (a + 30) / 110.0)));
            c.Px[y * c.Width + x] = new(Ch(p.R, col.R), Ch(p.G, col.G), Ch(p.B, col.B), p.A);
        }
    }

    /// <summary>Translucent halo in hard alpha steps, for sprites that carry their own light.</summary>
    public static void Halo(PixelCanvas c, double cx, double cy, double r, Rgba col, int maxA, int steps = 4)
    {
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            double d = Math.Sqrt((x + .5 - cx) * (x + .5 - cx) + (y + .5 - cy) * (y + .5 - cy)) / r; if (d >= 1) continue;
            double t = (1 - d) * steps; int i = (int)t; if (t - i > PixelCanvas.Bayer(x, y)) i++;
            if (i > 0 && c.Get(x, y).A == 0) c.Px[y * c.Width + x] = col.WithAlpha((byte)(maxA * i / steps));
        }
    }

    public static void Box(PixelCanvas c, int x, int y, int w, int h, Rgba[] r, int mid = 2)
    {
        c.Rect(x, y, w, h, r[mid]); c.Rect(x, y, w, 1, r[Math.Min(mid + 1, r.Length - 1)]); c.Rect(x, y, 1, h, r[Math.Min(mid + 1, r.Length - 1)]);
        c.Rect(x + w - 1, y, 1, h, r[mid - 1]); c.Rect(x, y + h - 1, w, 1, r[mid - 1]);
    }

    public static void Cone(PixelCanvas c, double cx, double cy, double r, Rgba[] m, Rgba cap, double push = 0)
    {
        c.Ellipse(new(cx, cy), r, r, (u, v) => v < -.2 ? m[3] : m[2]);
        c.Ellipse(new(cx, cy), r - 1.5, r - 1.5, m[0]);
        c.Ellipse(new(cx, cy), r - 3, r - 3, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .82 ? m[1] : v > .35 ? m[2] : v > -.2 ? m[1] : m[0]; });
        double k = r * (.34 + push * .07);
        c.Ellipse(new(cx, cy), k, k, (u, v) => u * .5 + v < -.35 ? cap : Rgba.Lerp(cap, m[0], .5));
    }

    /// <summary>Speaker cabinet. rows: cone radii top to bottom; two cones on a row when it fits twice.</summary>
    public static void Cabinet(PixelCanvas c, int x, int y, int w, int h, Rgba[] m, Rgba trim, Rgba cap, double[] rows, double push = 0)
    {
        Box(c, x, y, w, h, m, 2); c.Rect(x + 1, y + 1, w - 2, 1, trim);
        c.Rect(x + 3, y + 4, w - 6, h - 7, m[0]);
        c.Shade(x + 3, y + 4, x + w - 4, y + h - 4, (i, j) => (i + j) % 4 == 0 && (i - j) % 4 == 0 ? m[1] : Rgba.Clear);
        double tot = rows.Sum(r => r * 2), gap = (h - 7 - tot) / (rows.Length + 1), cy = y + 4;
        foreach (double r in rows)
        {
            cy += gap + r; int n = Math.Max(1, (int)((w - 8) / (r * 2 + 1)));
            for (int i = 0; i < n; i++) Cone(c, x + w / 2.0 + (i - (n - 1) / 2.0) * (r * 2 + 2), cy, r, m, cap, push);
            cy += r;
        }
        foreach (var (a, b) in new[] { (x, y), (x + w - 3, y), (x, y + h - 3), (x + w - 3, y + h - 3) }) c.Rect(a, b, 3, 3, m[3]);
    }

    public static void Chain(PixelCanvas c, int x, int y0, int y1, Rgba[] m)
    {
        for (int y = y0; y < y1; y++)
        {
            int k = (y - y0) % 10;
            if (k < 6) { if (k == 0 || k == 5) c.Rect(x - 1, y, 3, 1, m[2]); else { c.Set(x - 2, y, m[3]); c.Set(x + 2, y, m[1]); } if (k == 5) c.Set(x, y, m[3]); }
            else { c.Set(x, y, m[3]); c.Set(x + 1, y, m[1]); }
        }
    }

    public static void Truss(PixelCanvas c, int x, int y, int w, int h, Rgba[] m, bool vertical = false)
    {
        int len = vertical ? h : w, th = vertical ? w : h;
        void P(int a, int b, Rgba q) { if (vertical) c.Set(x + b, y + a, q); else c.Set(x + a, y + b, q); }
        for (int a = 0; a < len; a++)
        {
            int k = a % (2 * th), d = k < th ? k : 2 * th - 1 - k;
            P(a, d, m[1]); P(a, Math.Min(th - 1, d + 1), m[1]);
            P(a, 0, m[3]); P(a, 1, m[2]); P(a, th - 2, m[2]); P(a, th - 1, m[1]);
        }
    }

    /// <summary>Curved temple roof with upturned eaves. cx/top in pixels.</summary>
    public static void Roof(PixelCanvas c, double cx, int top, int hw, int h, Rgba[] m, Rgba trim, double ridge = .3, int lift = 9)
    {
        for (int x = (int)cx - hw; x <= cx + hw; x++)
        {
            double u = Math.Abs(x + .5 - cx) / hw; if (u > 1) continue;
            double yt = u < ridge ? 0 : h * Math.Pow((u - ridge) / (1 - ridge), .72); yt -= lift * Math.Pow(u, 7);
            double yb = h + 5 - lift * 1.1 * Math.Pow(u, 5);
            for (int y = (int)yt; y <= yb; y++)
            {
                bool rib = (int)Math.Abs(x - cx) % 6 == 0; double t = (y - yt) / Math.Max(1, yb - yt);
                Rgba q = y >= yb - 2 ? trim : y - yt < 2 ? m[3] : rib ? m[2] : (y % 5 == 0 ? m[0] : t < .45 ? m[1] : m[0]);
                c.Set(x, top + y, q);
            }
        }
        c.Rect((int)(cx - hw * ridge) - 3, top - 4, (int)(hw * ridge * 2) + 6, 5, m[1]); c.Rect((int)(cx - hw * ridge) - 3, top - 5, (int)(hw * ridge * 2) + 6, 1, m[3]);
        foreach (int s in new[] { -1, 1 }) c.Limb(new(cx + s * (hw * ridge + 1), top - 3), new(cx + s * (hw * ridge + 6), top - 10), 3, 1, m[2]);
    }

    /// <summary>Vertical ridge silhouette. height returns the top row for each column.</summary>
    public static void Columns(PixelCanvas c, Func<int, double> height, Func<int, int, double, Rgba> shade)
    {
        for (int x = 0; x < c.Width; x++) { double h = height(x); for (int y = Math.Max(0, (int)h); y < c.Height; y++) c.Set(x, y, shade(x, y, y - h)); }
    }

    public static PixelCanvas[] Frames(int n, int w, int h, Action<PixelCanvas, int, double> draw)
        => Enumerable.Range(0, n).Select(i => { var c = new PixelCanvas(w, h); draw(c, i, (double)i / n); return c; }).ToArray();

    // ---------- shared animated loops ----------
    public static readonly Rgba[] LavaRamp = Ramp("3A0F16 6B1A18 A8361A DB5E1E FF8A24 FFC24A FFE9A0");

    public static PixelCanvas LavaSurface(int w, int h, double gain = 1, int frames = 8) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        for (int x = 0; x < w; x++)
        {
            double a = x * Tau / w;
            double top = 4 + 2.2 * Math.Sin(a * 2 + t * Tau) + 1.4 * Math.Sin(a * 3 - t * Tau);
            for (int y = (int)top; y < h; y++)
            {
                double d = y - top, persp = d / h;
                double v = Math.Sin(a * 2 + Math.Sin(d * .33 + t * Tau) * 1.3 + d * .11) + Math.Sin(a * 3 - t * Tau + d * .42) + .8 * Math.Sin(a - d * .5 + t * Tau);
                double tone = (d < 1 ? .92 : d < 3 ? .7 : .4 + v * .15 - persp * .3) * gain;
                c.Set(x, y, Pick(LavaRamp, tone, x, y, .35));
            }
        }
    }));

    public static PixelCanvas LavaFall(int w, int h, double gain = 1, int frames = 8) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double edge = 1 - Math.Abs((x + .5) / w * 2 - 1); double wob = Noise(y * 8.0 / h, 3, 5, 8) * .18; if (edge < wob) continue;
            double yy = ((y - t * h) % h + h) % h;
            double v = Fbm(x / 5.0, yy * 8.0 / h, 31, 2, 0, 8);
            c.Set(x, y, Pick(LavaRamp, (.12 + edge * .5 + (v - .5) * .9) * gain, x, y, .3));
        }
    }));

    public static PixelCanvas Embers(int w, int h, int n, int frames, int seed, Rgba[] r) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        for (int i = 0; i < n; i++)
        {
            double ph = (Hash(i, 1, seed) + t * (1 + i % 2)) % 1; double x = Hash(i, 2, seed) * w + Math.Sin((ph * (1 + i % 3) + Hash(i, 4, seed)) * Tau) * 6;
            int px = ((int)x % w + w) % w, py = (int)((1 - ph) * h); var q = r[Math.Clamp((int)((1 - ph) * r.Length), 0, r.Length - 1)].WithAlpha((byte)(ph > .8 ? 110 : 220));
            c.Set(px, py, q); if (i % 3 == 0) c.Set(px + 1, py, q); if (i % 4 == 0 && ph < .6) { c.Set(px, py + 1, q); }
        }
    }));

    public static PixelCanvas Steam(int w, int h, int frames, Rgba col, int alpha, int seed) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {   // Scrolling periodic noise inside a widening column.
            double up = 1 - (y + .5) / h, hw = w * (.12 + up * .36), dx = Math.Abs(x + .5 - w / 2.0 - Math.Sin(up * 5 + t * Tau) * w * .06) / hw; if (dx > 1) continue;
            double yy = ((y + t * h) % h + h) % h, n = Fbm(x / 9.0, yy * 6 / h, seed, 2, 0, 6), v = (n - .28) * 2.2 * (1 - dx * dx) * Math.Min(1, up * 8) * (1 - up);
            int q = (int)(v * 3 + PixelCanvas.Bayer(x, y) * .8); if (q > 0) c.Set(x, y, col.WithAlpha((byte)(alpha * Math.Min(3, q) / 3)));
        }
    }));

    public static PixelCanvas Sweep(int w, int h, int frames, Rgba col, double maxDeg, int alpha) => PixelCanvas.Strip(Frames(frames, w, h, (c, _, t) =>
    {
        double ang = Math.Sin(t * Tau) * maxDeg * Math.PI / 180;
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double dx = x + .5 - w / 2.0, dy = y + 4, off = Math.Abs(Math.Atan2(dx, dy) - ang) / .12, len = Math.Sqrt(dx * dx + dy * dy) / h; if (off > 1 || len > 1) continue;
            double v = (off < .35 ? 1 : off < .7 ? .66 : .36) * (1 - len); int q = (int)(v * 5 + PixelCanvas.Bayer(x, y)); if (q > 0) c.Set(x, y, col.WithAlpha((byte)(alpha * q / 5)));
        }
    }));
}

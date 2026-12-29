using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>A painted place. Every pixel holds a material and a brightness, lights are added to the brightness, and the result is laid down in the material's own few colors with an ordered dither.</summary>
public sealed class Stage(int w = 640, int h = 272)
{
    public readonly int W = w, H = h; readonly Rgba[][] pal = new Rgba[w * h][]; readonly float[] tone = new float[w * h]; readonly float[] z = new float[w * h];
    /// <summary>Depth of what is being drawn, 0 near to 1 far. Lights can be limited to a range of it.</summary>
    public double Z = 0; public double Dither = 1;
    public static Rgba[] Pal(params string[] hex) => hex.Select(Rgba.Hex).ToArray();
    public void Put(int x, int y, Rgba[] p, double t) { if (x < 0 || y < 0 || x >= W || y >= H) return; int i = y * W + x; pal[i] = p; tone[i] = (float)t; z[i] = (float)Z; }
    public bool Has(int x, int y) => x >= 0 && y >= 0 && x < W && y < H && pal[y * W + x] != null;
    public void Rect(double x, double y, double ww, double hh, Rgba[] p, double t) { for (int j = (int)Math.Floor(y); j < (int)Math.Floor(y + hh); j++) for (int i = (int)Math.Floor(x); i < (int)Math.Floor(x + ww); i++) Put(i, j, p, t); }
    public void Field(double x, double y, double ww, double hh, Rgba[] p, Func<double, double, double> t) { for (int j = (int)y; j < y + hh; j++) for (int i = (int)x; i < x + ww; i++) { double v = t(i, j); if (!double.IsNaN(v)) Put(i, j, p, v); } }
    void Via(Action<PixelCanvas> draw, Rgba[] p, Func<int, int, double> t) { var m = new PixelCanvas(W, H); draw(m); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (m.Px[y * W + x].A > 0) Put(x, y, p, t(x, y)); }
    static readonly Rgba K = new(255, 0, 255);
    public void Poly(Rgba[] p, double t, params double[] v) => Via(m => m.Poly(Pts(v), K), p, (_, _) => t);
    public void Poly(Rgba[] p, Func<int, int, double> t, params double[] v) => Via(m => m.Poly(Pts(v), K), p, t);
    public void Shape(Rgba[] p, Func<int, int, double> t, IReadOnlyList<Pt> v) => Via(m => m.Poly(v, K), p, t);
    public void Line(Rgba[] p, double t, double r, params double[] v) => Via(m => { var q = Pts(v); for (int i = 0; i + 1 < q.Length; i++) if (r <= .5) m.Line(q[i], q[i + 1], K); else m.Limb(q[i], q[i + 1], r, r, K); }, p, (_, _) => t);
    public void Bend(Rgba[] p, double t, double r, params double[] v) => Line(p, t, r, Curve(Pts(v), 10).SelectMany(q => new[] { q.X, q.Y }).ToArray());
    /// <summary>Disc whose brightness is a function of (u, v) in -1..1.</summary>
    public void Disc(double x, double y, double rx, double ry, Rgba[] p, Func<double, double, double> t) { for (int j = (int)(y - ry - 1); j <= y + ry + 1; j++) for (int i = (int)(x - rx - 1); i <= x + rx + 1; i++) { double u = (i + .5 - x) / rx, v = (j + .5 - y) / ry; if (u * u + v * v <= 1) Put(i, j, p, t(u, v)); } }
    /// <summary>A box with a lit top and left edge and a dark right and lower one.</summary>
    public void Box(double x, double y, double ww, double hh, Rgba[] p, double t, double edge = .16) { Rect(x, y, ww, hh, p, t); Rect(x, y, ww, 1, p, t + edge); Rect(x, y, 1, hh, p, t + edge * .6); Rect(x, y + hh - 1, ww, 1, p, t - edge); Rect(x + ww - 1, y, 1, hh, p, t - edge); }

    public void Light(double x, double y, double rx, double ry, double amount, double zmin = 0, double zmax = 1, double pow = 1.6)
    {
        for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) { int k = j * W + i; if (pal[k] == null || z[k] < zmin - 1e-6 || z[k] > zmax + 1e-6) continue; double u = (i - x) / rx, v = (j - y) / ry, d = Math.Sqrt(u * u + v * v); if (d < 1) tone[k] += (float)(amount * Math.Pow(1 - d, pow)); }
    }
    public void Shift(Func<int, int, double, double> f) { for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) { int k = j * W + i; if (pal[k] != null) tone[k] += (float)f(i, j, z[k]); } }
    /// <summary>Lit edge wherever this layer meets something farther away in the given direction.</summary>
    public void Edge(int dx, int dy, double amount, double zmin, double zmax) { var t = (float[])tone.Clone(); for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) { int k = j * W + i; if (pal[k] == null || z[k] < zmin || z[k] > zmax) continue; int a = i + dx, b = j + dy; if (a < 0 || b < 0 || a >= W || b >= H) continue; int q = b * W + a; if (pal[q] == null || z[q] > z[k] + .01) tone[k] = t[k] + (float)amount; } }

    public PixelCanvas Resolve()
    {
        var c = new PixelCanvas(W, H);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int k = y * W + x; if (pal[k] == null) continue; var p = pal[k]; double v = Math.Clamp(tone[k], 0, .9999) * (p.Length - 1); int i = (int)v; double f = Math.Clamp((v - i - .5) * (2.2 - Dither) + .5, 0, 1);
            c.Px[k] = p[Math.Min(p.Length - 1, f > PixelCanvas.Bayer(x, y) ? i + 1 : i)];
        }
        return c;
    }
}

/// <summary>Light painted over a finished picture. It comes in steps with a dithered seam, never as a smooth veil.</summary>
public static class Lamp
{
    public static void Glow(this PixelCanvas c, double x, double y, double rx, double ry, Rgba col, double strength, int steps = 5, double pow = 1.5, bool onlyPainted = true)
    {
        for (int j = Math.Max(0, (int)(y - ry)); j < Math.Min(c.Height, y + ry); j++) for (int i = Math.Max(0, (int)(x - rx)); i < Math.Min(c.Width, x + rx); i++)
        {
            double u = (i - x) / rx, v = (j - y) / ry, d = Math.Sqrt(u * u + v * v); if (d >= 1) continue; Lay(c, i, j, col, strength * Math.Pow(1 - d, pow), steps, onlyPainted);
        }
    }
    public static void Lay(PixelCanvas c, int i, int j, Rgba col, double a, int steps = 5, bool onlyPainted = true)
    {
        double q = a * steps * 2; int n = (int)q; if (q - n > PixelCanvas.Bayer(i, j)) n++; if (n == 0) return; int k = j * c.Width + i; Rgba p = c.Px[k]; if (p.A == 0) { if (!onlyPainted) c.Px[k] = col with { A = (byte)Math.Min(255, 255 * n / (steps * 2)) }; return; }
        double t = Math.Min(1, n / (steps * 2.0)); // screen blend: light adds, it never darkens
        c.Px[k] = new((byte)(p.R + (255 - p.R) * (col.R / 255.0) * t), (byte)(p.G + (255 - p.G) * (col.G / 255.0) * t), (byte)(p.B + (255 - p.B) * (col.B / 255.0) * t), p.A);
    }
    /// <summary>One jagged bolt, colors from the outside in.</summary>
    public static void Bolt(this PixelCanvas c, Pt a, Pt b, double w, double jag, int seed, int n, params Rgba[] cols)
    {
        var p = new List<Pt>(); Pt d = Unit(Norm(b - a)); for (int i = 0; i <= n; i++) p.Add(Mix(a, b, (double)i / n) + d * (i == 0 || i == n ? 0 : (i % 2 * 2 - 1) * jag * (.4 + Rnd(seed, i) * .8)));
        for (int k = 0; k < cols.Length; k++) for (int i = 0; i < n; i++) { double f = 1 - (double)k / cols.Length; double R(double t) => w * (1 - t) * Math.Min(1, t * 3.5 + .12) * f + (k == 0 ? 1.5 : 0); double r0 = R((double)i / n), r1 = R((i + 1.0) / n); c.Limb(p[i], p[i + 1], Math.Max(.6, r0), Math.Max(.6, r1), cols[k]); }
    }
    /// <summary>A beam from a point through two others.</summary>
    public static void Beam(this PixelCanvas c, Pt a, Pt l, Pt r, Rgba col, double strength, double fade = 1)
    {
        double len = Math.Max((l - a).Length, (r - a).Length); var m = new PixelCanvas(c.Width, c.Height); m.Poly([a, l, r], col);
        for (int j = 0; j < c.Height; j++) for (int i = 0; i < c.Width; i++) if (m.Px[j * c.Width + i].A > 0) Lay(c, i, j, col, strength * Math.Pow(Math.Max(0, 1 - (new Pt(i, j) - a).Length / len), fade), 5);
    }
    public static void Star(this PixelCanvas c, Pt p, int r, Rgba core, Rgba ray) { int x = (int)p.X, y = (int)p.Y; for (int i = -r; i <= r; i++) { Rgba k = Math.Abs(i) <= r / 2 ? core : ray; c.Set(x + i, y, k); c.Set(x, y + i, k); } if (r > 2) c.Rect(x - 1, y - 1, 3, 3, core); }
}

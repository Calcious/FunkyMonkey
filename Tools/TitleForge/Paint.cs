using System.Numerics;
using ForgeCore;
namespace TitleForge;

/// <summary>Dark to light tones of one material. Gloss adds a hard highlight.</summary>
public sealed class Tone
{
    readonly Vector3[] s; public readonly double Gloss;
    Tone(Vector3[] stops, double gloss) { s = stops; Gloss = gloss; }
    public static Vector3 Hex(string h) { var c = Rgba.Hex(h); return new Vector3(c.R, c.G, c.B) / 255f; }
    public static Tone Of(double gloss, params string[] hex) => new(hex.Select(Hex).ToArray(), gloss);
    public static Tone Flat(string hex) => new([Hex(hex)], 0);
    public Vector3 At(double v) { if (s.Length == 1) return s[0]; v = Math.Clamp(v, 0, 1) * (s.Length - 1); int i = Math.Min(s.Length - 2, (int)v); return Vector3.Lerp(s[i], s[i + 1], (float)(v - i)); }
    public Tone Tint(string hex, double t, double mul = 1) { var c = Hex(hex); return new(s.Select(k => Vector3.Lerp(k, c, (float)t) * (float)mul).ToArray(), Gloss); }
}

public static class Geo
{
    public static Pt P(double x, double y) => new(x, y);
    public static Pt Dir(double deg, double len = 1) => new Pt(len, 0).Rotate(deg);
    public static double Ang(Pt a, Pt b) => Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI;
    public static Pt Mix(Pt a, Pt b, double t) => a + (b - a) * t;
    public static Pt Unit(Pt a) => a * (1 / Math.Max(1e-6, a.Length));
    public static Pt Norm(Pt a) => new(-a.Y, a.X);
    public static List<Pt> Pts(params double[] v) { var p = new List<Pt>(); for (int i = 0; i + 1 < v.Length; i += 2) p.Add(new(v[i], v[i + 1])); return p; }
    public static List<Pt> Curve(IReadOnlyList<Pt> p, int steps = 10)
    {
        var o = new List<Pt>(); int n = p.Count; if (n < 3) steps = Math.Max(steps, 12);
        for (int i = 0; i + 1 < n; i++) { Pt a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(n - 1, i + 2)]; for (int k = 0; k < steps; k++) o.Add(Cat(a, b, c, d, (double)k / steps)); }
        o.Add(p[n - 1]); return o;
    }
    static Pt Cat(Pt a, Pt b, Pt c, Pt d, double t) { double t2 = t * t, t3 = t2 * t; return (b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * t2 + (b * 3 - a - c * 3 + d) * t3) * .5; }
    public static Pt On(IReadOnlyList<Pt> c, double t) { double q = Math.Clamp(t, 0, 1) * (c.Count - 1); int i = Math.Min(c.Count - 2, (int)q); return Mix(c[i], c[i + 1], q - i); }
    public static (Pt mid, Pt end) Ik(Pt a, Pt target, double l1, double l2, double bend)
    {
        Pt d = target - a; double len = Math.Clamp(d.Length, Math.Abs(l1 - l2) + .1, l1 + l2 - .05), ang = Math.Atan2(d.Y, d.X), q = ang + Math.Acos(Math.Clamp((l1 * l1 + len * len - l2 * l2) / (2 * l1 * len), -1, 1)) * bend;
        return (a + new Pt(Math.Cos(q), Math.Sin(q)) * l1, a + new Pt(Math.Cos(ang), Math.Sin(ang)) * len);
    }
    public static double Rnd(int a, int b = 0, int c = 0) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263 + c * 2147483629); h = (h ^ (h >> 13)) * 1274126177; h ^= h >> 16; h *= 2246822519; h ^= h >> 13; return h / 4294967296.0; } }
    public static double Noise(double x, double y, int seed = 0)
    {
        int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
        double a = Rnd(i, j, seed), b = Rnd(i + 1, j, seed), c = Rnd(i, j + 1, seed), d = Rnd(i + 1, j + 1, seed); return a + (b - a) * u + (c - a) * v + (a - b - c + d) * u * v;
    }
    public static double Fbm(double x, double y, int seed = 0) => Noise(x, y, seed) * .55 + Noise(x * 2.1, y * 2.1, seed + 1) * .3 + Noise(x * 4.3, y * 4.3, seed + 2) * .15;
    public static double Step(double a, double b, double x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
}

/// <summary>Move, turn, scale and mirror drawing coordinates.</summary>
public readonly record struct Xf(double A, double B, double C, double D, double E, double F)
{
    public static readonly Xf Id = new(1, 0, 0, 1, 0, 0);
    public Pt On(Pt p) => new(A * p.X + C * p.Y + E, B * p.X + D * p.Y + F);
    public Xf Then(Xf i) => new(A * i.A + C * i.B, B * i.A + D * i.B, A * i.C + C * i.D, B * i.C + D * i.D, A * i.E + C * i.F + E, B * i.E + D * i.F + F);
    public static Xf At(double x, double y, double deg = 0, double k = 1, bool flip = false) { double r = deg * Math.PI / 180, c = Math.Cos(r) * k, s = Math.Sin(r) * k, f = flip ? -1 : 1; return new(c * f, s * f, -s, c, x, y); }
    public double K => Math.Sqrt(Math.Abs(A * D - B * C));
}

/// <summary>Outlines gathered in drawing coordinates.</summary>
public sealed class Shape(Xf x)
{
    public readonly List<(List<Pt> pts, double[] w, bool cut)> All = []; bool cut;
    public Shape Cut { get { cut = true; return this; } }
    Shape Put(IEnumerable<Pt> p, double[] w = null) { All.Add((p.Select(x.On).ToList(), w, cut)); cut = false; return this; }
    public Shape Poly(params double[] v) => Put(Geo.Pts(v));
    public Shape Poly(IEnumerable<Pt> p) => Put(p);
    public Shape Blob(params double[] v) => Put(PixelCanvas.Smooth(Geo.Pts(v), 8));
    public Shape Blob(IReadOnlyList<Pt> p) => Put(PixelCanvas.Smooth(p, 8));
    public Shape Ell(double cx, double cy, double rx, double ry, double deg = 0) => Put(Enumerable.Range(0, 48).Select(i => { double a = i * Math.PI / 24; return new Pt(Math.Cos(a) * rx, Math.Sin(a) * ry).Rotate(deg) + new Pt(cx, cy); }));
    /// <summary>A limb along a smooth path; widths are half widths, spread evenly along it.</summary>
    public Shape Tube(double[] w, params double[] v) => Tube(w, Geo.Pts(v));
    public Shape Tube(double[] w, IReadOnlyList<Pt> p) { var c = Geo.Curve(p); double k = x.K; return Put(c, c.Select((_, i) => { double t = c.Count == 1 ? 0 : (double)i / (c.Count - 1) * (w.Length - 1); int j = Math.Min(Math.Max(0, w.Length - 2), (int)t); return (w.Length == 1 ? w[0] : w[j] + (w[j + 1] - w[j]) * (t - j)) * k; }).ToArray()); }
    /// <summary>Locks of hair, fur or feather along a path. Turn is measured from the path's left hand side.</summary>
    public Shape Tufts(int n, double len, double wide, double turn, int seed, params double[] v)
    {
        var c = Geo.Curve(Geo.Pts(v)); for (int i = 0; i < n; i++) { double t = (i + .5) / n; Pt a = Geo.On(c, t), d = Geo.Unit(Geo.On(c, t + .02) - Geo.On(c, t - .02)); double l = len * (.65 + .7 * Geo.Rnd(i, seed)), g = Geo.Ang(default, d) - 90 + turn + (Geo.Rnd(i, seed, 1) - .5) * 22; Pt u = Geo.Dir(g), s = Geo.Norm(u); Blob([a + s * wide - u * wide, a + s * wide * .7 + u * l * .5, a + u * l + s * wide * .3, a - s * wide * .5 + u * l * .5, a - s * wide - u * wide]); }
        return this;
    }
}

/// <summary>One lit piece of a figure. Everything drawn here stays inside its outline.</summary>
public sealed class Part
{
    readonly Fig f; readonly Xf x; public readonly int X0, Y0, W, H; public readonly float[] M, V; readonly float[] nx, ny, nz; readonly Tone[] tone; readonly bool lit;
    public Part(Fig fig, Xf xf, Tone t, double round, Action<Shape> draw, double flat = 1)
    {
        f = fig; x = xf; var s = new Shape(x); draw(s); double lo = 1e9, hi = -1e9, to = 1e9, bo = -1e9;
        foreach (var (p, w, _) in s.All) for (int i = 0; i < p.Count; i++) { double r = w?[i] ?? 0; lo = Math.Min(lo, p[i].X - r); hi = Math.Max(hi, p[i].X + r); to = Math.Min(to, p[i].Y - r); bo = Math.Max(bo, p[i].Y + r); }
        X0 = Math.Max(0, (int)lo - 2); Y0 = Math.Max(0, (int)to - 2); W = Math.Max(1, Math.Min(f.W, (int)hi + 3) - X0); H = Math.Max(1, Math.Min(f.H, (int)bo + 3) - Y0);
        M = Raster(s); V = new float[M.Length]; tone = new Tone[M.Length]; Array.Fill(tone, t); nx = new float[M.Length]; ny = new float[M.Length]; nz = new float[M.Length]; Array.Fill(nz, 1); Array.Fill(V, .5f);
        lit = round > 0; if (!lit) return; double rr = round * x.K; var h = Edt(M, W, H); for (int i = 0; i < h.Length; i++) { double q = 1 - Math.Min(1, h[i] / rr); h[i] = (float)(Math.Sqrt(1 - q * q) * rr); }
        h = Blur(h, W, H, Math.Max(1, rr * .16));
        for (int y = 0; y < H; y++) for (int i = 0; i < W; i++)
        {
            int k = y * W + i; if (M[k] <= 0) continue; float G(int a, int b) => h[Math.Clamp(b, 0, H - 1) * W + Math.Clamp(a, 0, W - 1)];
            double gx = -(G(i + 1, y) - G(i - 1, y)) * .5 * flat, gy = -(G(i, y + 1) - G(i, y - 1)) * .5 * flat, l = 1 / Math.Sqrt(gx * gx + gy * gy + 1); nx[k] = (float)(gx * l); ny[k] = (float)(gy * l); nz[k] = (float)l;
            double d = nx[k] * f.Key.X + ny[k] * f.Key.Y + nz[k] * f.Key.Z; V[k] = (float)(.5 + f.Power * (d - f.Key.Z));
        }
    }
    float[] Raster(Shape s)
    {
        var m = new float[W * H]; foreach (var (p, w, cut) in s.All)
        {
            var t = new float[W * H]; if (w != null) for (int i = 0; i + 1 < p.Count; i++) Limb(t, p[i], p[i + 1], w[i], w[i + 1]); else Fill(t, p);
            for (int i = 0; i < m.Length; i++) m[i] = cut ? Math.Min(m[i], 1 - t[i]) : Math.Max(m[i], t[i]);
        }
        if (Fig.Hard) for (int i = 0; i < m.Length; i++) m[i] = m[i] >= .5f ? 1 : 0;
        return m;
    }
    void Limb(float[] t, Pt a, Pt b, double ra, double rb)
    {
        double r = Math.Max(ra, rb) + 1; Pt d = b - a; double l2 = Math.Max(1e-6, d.X * d.X + d.Y * d.Y);
        for (int y = Math.Max(0, (int)(Math.Min(a.Y, b.Y) - r) - Y0); y <= Math.Min(H - 1, (int)(Math.Max(a.Y, b.Y) + r) - Y0); y++) for (int i = Math.Max(0, (int)(Math.Min(a.X, b.X) - r) - X0); i <= Math.Min(W - 1, (int)(Math.Max(a.X, b.X) + r) - X0); i++)
        { double px = i + X0 + .5 - a.X, py = y + Y0 + .5 - a.Y, q = Math.Clamp((px * d.X + py * d.Y) / l2, 0, 1), ex = px - d.X * q, ey = py - d.Y * q, c = Math.Clamp(.5 + ra + (rb - ra) * q - Math.Sqrt(ex * ex + ey * ey), 0, 1); int k = y * W + i; if (c > t[k]) t[k] = (float)c; }
    }
    void Fill(float[] t, List<Pt> p)
    {
        const int sub = 4; var xs = new List<double>(); int y0 = Math.Max(0, (int)p.Min(q => q.Y) - Y0), y1 = Math.Min(H - 1, (int)p.Max(q => q.Y) + 1 - Y0);
        for (int y = y0; y <= y1; y++) for (int s = 0; s < sub; s++)
        {
            double sy = y + Y0 + (s + .5) / sub; xs.Clear(); for (int i = 0, j = p.Count - 1; i < p.Count; j = i++) if (p[i].Y > sy != p[j].Y > sy) xs.Add((p[j].X - p[i].X) * (sy - p[i].Y) / (p[j].Y - p[i].Y) + p[i].X - X0); xs.Sort();
            for (int i = 0; i + 1 < xs.Count; i += 2) { double a = Math.Max(0, xs[i]), b = Math.Min(W, xs[i + 1]); for (int c = (int)a; c < b; c++) t[y * W + c] += (float)((Math.Min(b, c + 1) - Math.Max(a, c)) / sub); }
        }
    }
    /// <summary>Distance to the outside, exact.</summary>
    public static float[] Edt(float[] m, int w, int h)
    {
        const double inf = 1e9; var g = new double[m.Length]; var o = new float[m.Length]; int n = Math.Max(w, h); var v = new int[n + 1]; var z = new double[n + 2]; var fn = new double[n]; var dn = new double[n];
        void Line(int c) { int k = 0; v[0] = 0; z[0] = -1e18; z[1] = 1e18; for (int q = 1; q < c; q++) { double s; while (true) { int r = v[k]; s = (fn[q] + (double)q * q - fn[r] - (double)r * r) / (2.0 * (q - r)); if (s > z[k]) break; k--; } k++; v[k] = q; z[k] = s; z[k + 1] = 1e18; } k = 0; for (int q = 0; q < c; q++) { while (z[k + 1] < q) k++; dn[q] = (double)(q - v[k]) * (q - v[k]) + fn[v[k]]; } }
        for (int i = 0; i < m.Length; i++) g[i] = m[i] >= .5f ? inf : 0;
        for (int x = 0; x < w; x++) { for (int y = 0; y < h; y++) fn[y] = g[y * w + x]; Line(h); for (int y = 0; y < h; y++) g[y * w + x] = dn[y]; }
        for (int y = 0; y < h; y++) { for (int x = 0; x < w; x++) fn[x] = g[y * w + x]; Line(w); for (int x = 0; x < w; x++) o[y * w + x] = (float)Math.Max(0, Math.Sqrt(Math.Min(dn[x], inf)) - .5); }
        return o;
    }
    /// <summary>Three box blurs, close to a Gaussian of this radius.</summary>
    public static float[] Blur(float[] s, int w, int h, double radius)
    {
        int n = Math.Max(1, (int)Math.Round(radius)); var a = s; for (int p = 0; p < 3; p++) a = Box(a, w, h, n); return a;
    }
    static float[] Box(float[] s, int w, int h, int n)
    {
        var t = new float[s.Length]; var o = new float[s.Length]; float q = 1f / (2 * n + 1);
        for (int y = 0; y < h; y++) { double sum = 0; for (int i = -n; i <= n; i++) sum += s[y * w + Math.Clamp(i, 0, w - 1)]; for (int x = 0; x < w; x++) { t[y * w + x] = (float)sum * q; sum += s[y * w + Math.Min(w - 1, x + n + 1)] - s[y * w + Math.Max(0, x - n)]; } }
        for (int x = 0; x < w; x++) { double sum = 0; for (int i = -n; i <= n; i++) sum += t[Math.Clamp(i, 0, h - 1) * w + x]; for (int y = 0; y < h; y++) { o[y * w + x] = (float)sum * q; sum += t[Math.Min(h - 1, y + n + 1) * w + x] - t[Math.Max(0, y - n) * w + x]; } }
        return o;
    }

    float[] Mask(Action<Shape> draw, double soft) { var s = new Shape(x); draw(s); var m = Raster(s); return soft > 0 ? Blur(m, W, H, soft * x.K * .6) : m; }
    /// <summary>Lighter or darker, optionally with an airbrushed edge.</summary>
    public Part Shade(double dv, double soft, Action<Shape> draw) { var m = Mask(draw, soft); for (int i = 0; i < V.Length; i++) V[i] += (float)(dv * m[i]); return this; }
    /// <summary>Another material on the same surface; the light stays.</summary>
    public Part Mark(Tone t, Action<Shape> draw, double dv = 0) { var m = Mask(draw, 0); for (int i = 0; i < V.Length; i++) if (m[i] >= .5f) { tone[i] = t; V[i] += (float)dv; } return this; }
    /// <summary>A tapering brush line. Positive is lighter.</summary>
    public Part Line(double dv, double w, params double[] v) => Shade(dv, 0, s => s.Tube([w * .35, w, w * .3], v));
    public Part Band(Tone t, double w, params double[] v) => Mark(t, s => s.Tube([w, w], v));
    public Part Set(double v, Action<Shape> draw) { var m = Mask(draw, 0); for (int i = 0; i < V.Length; i++) if (m[i] >= .5f) V[i] = (float)v; return this; }
    /// <summary>Loose brush hairs that follow a flow given in degrees.</summary>
    public Part Hair(int n, double len, double w, double dv, int seed, Func<double, double, double> flow, double bend = 14)
    {
        double k = x.K; var t = new float[W * H]; var box = Enumerable.Range(0, n);
        foreach (int i in box)
        {
            int px = (int)(Geo.Rnd(i, seed) * W), py = (int)(Geo.Rnd(i, seed, 1) * H); if (M[py * W + px] < .5f) continue; Pt p = Back(new Pt(px + X0 + .5, py + Y0 + .5)); double a = flow(p.X, p.Y) + (Geo.Rnd(i, seed, 2) - .5) * bend, l = len * (.6 + .8 * Geo.Rnd(i, seed, 3)), side = (Geo.Rnd(i, seed, 4) - .5) * bend;
            Pt q = p + Geo.Dir(a, l * .5), r = q + Geo.Dir(a + side, l * .5); Array.Clear(t, 0, 0); float sign = i % 2 == 0 ? 1 : -1; Pt A = x.On(p), B = x.On(q), C = x.On(r); Dab(A, B, w * k * .4, w * k, (float)dv * sign); Dab(B, C, w * k, w * k * .15, (float)dv * sign);
        }
        return this;
    }
    void Dab(Pt a, Pt b, double ra, double rb, float dv)
    {
        double r = Math.Max(ra, rb) + 1; Pt d = b - a; double l2 = Math.Max(1e-6, d.X * d.X + d.Y * d.Y);
        for (int y = Math.Max(0, (int)(Math.Min(a.Y, b.Y) - r) - Y0); y <= Math.Min(H - 1, (int)(Math.Max(a.Y, b.Y) + r) - Y0); y++) for (int i = Math.Max(0, (int)(Math.Min(a.X, b.X) - r) - X0); i <= Math.Min(W - 1, (int)(Math.Max(a.X, b.X) + r) - X0); i++)
        { double px = i + X0 + .5 - a.X, py = y + Y0 + .5 - a.Y, q = Math.Clamp((px * d.X + py * d.Y) / l2, 0, 1), ex = px - d.X * q, ey = py - d.Y * q, c = Math.Clamp(.5 + ra + (rb - ra) * q - Math.Sqrt(ex * ex + ey * ey), 0, 1); V[y * W + i] += (float)(dv * c); }
    }
    Pt Back(Pt p) { double det = x.A * x.D - x.B * x.C, u = p.X - x.E, v = p.Y - x.F; return new((x.D * u - x.C * v) / det, (x.A * v - x.B * u) / det); }

    public void Commit(double shadow, double line)
    {
        // soft contact shadow and a dark seam on what lies behind
        if (shadow > 0 || line > 0)
        {
            int pad = (int)Math.Ceiling(7 * f.S), w = W + pad * 2, h = H + pad * 2; var m = new float[w * h]; for (int y = 0; y < H; y++) Array.Copy(M, y * W, m, (y + pad) * w + pad, W); var b = Blur(m, w, h, 2.6 * f.S); double ox = -f.Key.X * 3.5 * f.S, oy = -f.Key.Y * 3.5 * f.S;
            for (int y = 0; y < h; y++) for (int i = 0; i < w; i++)
            {
                int gx = i + X0 - pad, gy = y + Y0 - pad; if (gx < 0 || gy < 0 || gx >= f.W || gy >= f.H) continue; int g = gy * f.W + gx; if (f.A[g] <= 0) continue;
                double sh = shadow * b[Math.Clamp((int)(y - oy), 0, h - 1) * w + Math.Clamp((int)(i - ox), 0, w - 1)]; double near = 0; if (line > 0 && m[y * w + i] < 1) { if (i > 0) near = Math.Max(near, m[y * w + i - 1]); if (i < w - 1) near = Math.Max(near, m[y * w + i + 1]); if (y > 0) near = Math.Max(near, m[(y - 1) * w + i]); if (y < h - 1) near = Math.Max(near, m[(y + 1) * w + i]); }
                double t = Math.Max(sh, near * line); if (t > 0) f.C[g] = Vector3.Lerp(f.C[g], f.Dark * .55f + f.C[g] * .12f, (float)Math.Min(.92, t));
            }
        }
        for (int y = 0; y < H; y++) for (int i = 0; i < W; i++)
        {
            int k = y * W + i; float a = M[k]; if (a <= 0) continue; int gx = i + X0, gy = y + Y0, g = gy * f.W + gx; Tone t = tone[k]; double v = V[k];
            if (lit) v += (Geo.Noise(gx * .16 / f.S + gy * .05 / f.S, gy * .11 / f.S - gx * .06 / f.S, 9) - .5) * f.Grain; double q = f.Steps, u = v * q; v = (Math.Floor(u) + Geo.Step(.32, .68, u - Math.Floor(u))) / q;
            var c = t.At(v);
            if (t.Gloss > 0) { double hz = f.Key.Z + 1, hl = 1 / Math.Sqrt(f.Key.X * f.Key.X + f.Key.Y * f.Key.Y + hz * hz), sp = Math.Pow(Math.Max(0, (nx[k] * f.Key.X + ny[k] * f.Key.Y + nz[k] * hz) * hl), 26); c += new Vector3((float)(t.Gloss * Geo.Step(.35, .8, sp))) * new Vector3(1f, .96f, .88f); }
            if (lit) foreach (var r in f.Rims) { double e = (nx[k] * r.X + ny[k] * r.Y); e = Geo.Step(.62, .98, e) * r.Inner; if (e > 0) c = Vector3.One - (Vector3.One - c) * (Vector3.One - r.Color * (float)e); }
            c = Vector3.Clamp(c, Vector3.Zero, Vector3.One); float ba = f.A[g]; f.C[g] = ba <= 0 ? c : Vector3.Lerp(f.C[g], c, a); f.A[g] = Math.Max(ba, a + ba * (1 - a));
        }
    }
}

public sealed class Rim(double deg, string hex, double inner, double outer, double width) { public readonly double X = Math.Cos(deg * Math.PI / 180), Y = Math.Sin(deg * Math.PI / 180), Inner = inner, Outer = outer, Width = width; public readonly Vector3 Color = Tone.Hex(hex); }

/// <summary>A figure painted from lit parts, back to front, on a clear canvas.</summary>
public class Fig
{
    public static bool Hard = false;
    public readonly int W, H; public readonly Vector3[] C; public readonly float[] A; public double S = 1; public Vector3 Key = Vector3.Normalize(new(-.5f, -.62f, .62f)), Dark = Tone.Hex("1A0A1C"); public double Power = .62, Grain = .1, Steps = 11, Shadow = .75, Seam = .55; public readonly List<Rim> Rims = [];
    public Xf X = Xf.Id; readonly Stack<Xf> stack = new();
    public Fig(int w, int h) { W = w; H = h; C = new Vector3[w * h]; A = new float[w * h]; }
    public void In(double x, double y, double deg, double k, bool flip, Action draw) { stack.Push(X); X = X.Then(Xf.At(x, y, deg, k, flip)); draw(); X = stack.Pop(); }
    public void In(Pt p, double deg, Action draw) => In(p.X, p.Y, deg, 1, false, draw);
    public void Add(Tone t, double round, Action<Shape> s, Action<Part> paint = null, double shadow = 1, double seam = 1, double flat = 1) { var p = new Part(this, X, t, round, s, flat); paint?.Invoke(p); p.Commit(Shadow * shadow, Seam * seam); }
    /// <summary>Light added on top (or behind, where nothing is painted yet).</summary>
    public void Glow(string hex, double power, double soft, Action<Shape> s, bool onlyOnPaint = false)
    {
        var big = new Part(this, X, Tone.Flat(hex), 0, k => { s(k); }); int pad = (int)(soft * X.K * 2.2) + 2, w = big.W + pad * 2, h = big.H + pad * 2; var m = new float[w * h]; for (int y = 0; y < big.H; y++) Array.Copy(big.M, y * big.W, m, (y + pad) * w + pad, big.W); m = Part.Blur(m, w, h, Math.Max(1, soft * X.K * .6)); var c = Tone.Hex(hex);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int gx = x + big.X0 - pad, gy = y + big.Y0 - pad; if (gx < 0 || gy < 0 || gx >= W || gy >= H) continue; int g = gy * W + gx; float a = (float)Math.Min(1, m[y * w + x] * power); if (a <= .003f) continue; if (A[g] <= 0) { if (!onlyOnPaint) { C[g] = c; A[g] = a; } continue; } if (onlyOnPaint) { C[g] = Vector3.One - (Vector3.One - C[g]) * (Vector3.One - c * a); continue; } C[g] = Vector3.One - (Vector3.One - C[g]) * (Vector3.One - c * a); A[g] = Math.Max(A[g], a); }
    }
    public void Under(Fig b) { for (int i = 0; i < C.Length; i++) { float a = A[i]; if (a >= 1 || b.A[i] <= 0) continue; float o = a + b.A[i] * (1 - a); C[i] = (C[i] * a + b.C[i] * b.A[i] * (1 - a)) / o; A[i] = o; } }
    public void Over(Fig t) { for (int i = 0; i < C.Length; i++) { float a = t.A[i]; if (a <= 0) continue; float o = a + A[i] * (1 - a); C[i] = (t.C[i] * a + C[i] * A[i] * (1 - a)) / o; A[i] = o; } }
    /// <summary>The light from behind along the outer edge of everything painted so far.</summary>
    public void Edge(double power = 1)
    {
        var d = Part.Edt(A, W, H); var s = new float[A.Length]; for (int i = 0; i < s.Length; i++) s[i] = A[i] > .5f ? 1 : 0; s = Part.Blur(s, W, H, 2.2 * S); var src = (Vector3[])C.Clone();
        for (int y = 2; y < H - 2; y++) for (int x = 2; x < W - 2; x++)
        {
            int i = y * W + x; if (A[i] < .5f || d[i] > 14 * S) continue; double gx = s[i - 2] - s[i + 2], gy = s[i - 2 * W] - s[i + 2 * W], l = Math.Sqrt(gx * gx + gy * gy); if (l < .02) continue; gx /= l; gy /= l;
            foreach (var r in Rims) { double e = Geo.Step(.1, .75, gx * r.X + gy * r.Y) * r.Outer * power * (1 - Geo.Step(r.Width * S * .55, r.Width * S * 1.25, d[i] + (Geo.Noise(x * .22 / S, y * .22 / S, 4) - .5) * 1.6 * S)); if (e > 0) C[i] = Vector3.Lerp(C[i], r.Color, (float)Math.Min(1, e)); }
        }
    }
    public void Grade(Func<double, double, Vector3, Vector3> f) { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int i = y * W + x; if (A[i] > 0) C[i] = Vector3.Clamp(f(x / S, y / S, C[i]), Vector3.Zero, Vector3.One); } }

    public PixelCanvas Out(int x0 = 0, int y0 = 0, int w = 0, int h = 0)
    {
        if (w == 0) { w = W; h = H; } var o = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int i = (y + y0) * W + x + x0; var c = Vector3.Clamp(C[i], Vector3.Zero, Vector3.One) * 255; o.Px[y * w + x] = new((byte)(c.X + .5f), (byte)(c.Y + .5f), (byte)(c.Z + .5f), (byte)(Math.Clamp(A[i], 0, 1) * 255 + .5f)); }
        return o;
    }
}

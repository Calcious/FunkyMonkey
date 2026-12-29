using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Dark to light tones of one material. Line separates a part from what lies behind it.</summary>
public sealed record Ramp(Rgba Line, Rgba Dark, Rgba Mid, Rgba Light, Rgba Hi)
{
    public static Ramp Of(string line, string dark, string mid, string light, string hi) => new(Rgba.Hex(line), Rgba.Hex(dark), Rgba.Hex(mid), Rgba.Hex(light), Rgba.Hex(hi));
    public Ramp Down => new(Line, Line, Dark, Mid, Light);
}

public static class Geo
{
    public static Pt P(double x, double y) => new(x, y);
    public static Pt Dir(double deg, double len = 1) => new Pt(len, 0).Rotate(deg);
    public static double Ang(Pt a, Pt b) => Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI;
    public static Pt Mix(Pt a, Pt b, double t) => a + (b - a) * t;
    public static Pt Unit(Pt a) => a * (1 / Math.Max(1e-6, a.Length));
    public static Pt Norm(Pt a) => new(-a.Y, a.X);
    public static Pt[] Pts(params double[] v) { var p = new Pt[v.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new(v[i * 2], v[i * 2 + 1]); return p; }
    public static List<Pt> Curve(IReadOnlyList<Pt> p, int steps = 8)
    {
        var o = new List<Pt>(); int n = p.Count;
        for (int i = 0; i + 1 < n; i++)
        {
            Pt a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(n - 1, i + 2)];
            for (int s = 0; s < steps; s++) { double t = (double)s / steps, t2 = t * t, t3 = t2 * t; o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * t2 + (b * 3 - a - c * 3 + d) * t3) * .5); }
        }
        o.Add(p[n - 1]); return o;
    }
    public static List<Pt> Ribbon(IReadOnlyList<Pt> path, params double[] w)
    {
        var c = Curve(path); var l = new List<Pt>(); var r = new List<Pt>(); int n = c.Count;
        for (int i = 0; i < n; i++)
        {
            Pt d = c[Math.Min(n - 1, i + 1)] - c[Math.Max(0, i - 1)]; double t = (double)i / (n - 1) * (w.Length - 1); int k = Math.Min(w.Length - 2, (int)t);
            Pt q = Unit(Norm(d)) * (w[k] + (w[k + 1] - w[k]) * (t - k)); l.Add(c[i] + q); r.Add(c[i] - q);
        }
        r.Reverse(); l.AddRange(r); return l;
    }
    /// <summary>Two-bone joint. bend picks the side the elbow or knee goes to.</summary>
    public static (Pt mid, Pt end) Ik(Pt a, Pt target, double l1, double l2, double bend)
    {
        Pt d = target - a; double len = Math.Clamp(d.Length, Math.Abs(l1 - l2) + .1, l1 + l2 - .05), ang = Math.Atan2(d.Y, d.X);
        double q = ang + Math.Acos(Math.Clamp((l1 * l1 + len * len - l2 * l2) / (2 * l1 * len), -1, 1)) * bend;
        return (a + new Pt(Math.Cos(q), Math.Sin(q)) * l1, a + new Pt(Math.Cos(ang), Math.Sin(ang)) * len);
    }
    public static List<Pt> Hull(params Pt[] v)
    {
        var p = v.OrderBy(q => q.X).ThenBy(q => q.Y).ToArray(); double X(Pt o, Pt a, Pt b) => (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X); var h = new List<Pt>();
        foreach (int dir in new[] { 1, -1 }) { int s = h.Count; foreach (Pt q in dir > 0 ? p : p.Reverse()) { while (h.Count >= s + 2 && X(h[^2], h[^1], q) <= 0) h.RemoveAt(h.Count - 1); h.Add(q); } h.RemoveAt(h.Count - 1); }
        return h;
    }
    /// <summary>Noise around a circle, without a seam.</summary>
    public static double Around(double deg, double freq, double r, int seed) { double a = deg * Math.PI / 180; return Fbm(Math.Cos(a) * freq + 50 + r * .37, Math.Sin(a) * freq + 50 + r, seed); }
    /// <summary>Stable random number in 0..1 for a pair of integers.</summary>
    public static double Rnd(int a, int b = 0, int c = 0) { uint h = (uint)(a * 374761393 + b * 668265263 + c * 2147483629); h = (h ^ (h >> 13)) * 1274126177; h ^= h >> 16; h *= 2246822519; h ^= h >> 13; return h / 4294967296.0; }
    /// <summary>Smooth noise in 0..1.</summary>
    public static double Noise(double x, double y, int seed = 0)
    {
        int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
        double a = Rnd(i, j, seed), b = Rnd(i + 1, j, seed), c = Rnd(i, j + 1, seed), d = Rnd(i + 1, j + 1, seed); return a + (b - a) * u + (c - a) * v + (a - b - c + d) * u * v;
    }
    public static double Fbm(double x, double y, int seed = 0) => Noise(x, y, seed) * .55 + Noise(x * 2.1, y * 2.1, seed + 1) * .3 + Noise(x * 4.3, y * 4.3, seed + 2) * .15;
    public static double Smooth(double a, double b, double x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
}

/// <summary>The shape of one part and how light turns it into tones.</summary>
public sealed class Part(int w, int h, Pt light)
{
    public readonly PixelCanvas C = new(w, h); static readonly Rgba Key = new(255, 0, 255);
    public Part Shape(IReadOnlyList<Pt> p, bool smooth = false) { C.Poly(smooth ? PixelCanvas.Smooth(p) : p, Key); return this; }
    public Part Ribbon(IReadOnlyList<Pt> p, params double[] widths)
    {   // painted disc by disc, so tight bends never open holes
        var c = Curve(p, 10); for (int i = 0; i < c.Count; i++) { double t = (double)i / (c.Count - 1) * (widths.Length - 1); int k = Math.Min(widths.Length - 2, (int)t); double r = widths[k] + (widths[k + 1] - widths[k]) * (t - k); if (i > 0) { C.Limb(c[i - 1], c[i], r, r, Key); } }
        return this;
    }
    public Part Disc(Pt c, double rx, double ry, double deg = 0) { C.Ellipse(c, rx, ry, Key, deg); return this; }
    public Part Cut(IReadOnlyList<Pt> pts) { var m = new PixelCanvas(w, h); m.Poly(pts, Key); for (int i = 0; i < m.Px.Length; i++) if (m.Px[i].A > 0) C.Px[i] = Rgba.Clear; return this; }
    public bool In(int x, int y) => C.Get(x, y).A > 0;

    /// <summary>Round volume: the outline is blurred into a hill and lit from the scene's light. r is how far the roundness reaches in from the edge.</summary>
    public Part Vol(Ramp k, double r = 5, double hi = .62, double lit = .2, double dark = -.2, double deep = -9)
    {
        int n = Math.Max(1, (int)Math.Round(r * .6)); var a = new float[w * h]; for (int i = 0; i < a.Length; i++) a[i] = C.Px[i].A > 0 ? 1 : 0;
        // continue the shape past the frame, so a cut-off edge is not lit like a real one
        for (int pass = 0; pass < 2; pass++) a = Box(a, n);
        float At(int x, int y) => a[Math.Clamp(y, 0, h - 1) * w + Math.Clamp(x, 0, w - 1)];
        var o = new Rgba[a.Length];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (!In(x, y)) continue; double gx = (At(x + 2, y) - At(x - 2, y)) / 4, gy = (At(x, y + 2) - At(x, y - 2)) / 4, s = -(gx * light.X + gy * light.Y) * (n * 2 + 1) * 1.15;
            o[y * w + x] = s > hi ? k.Hi : s > lit ? k.Light : s < deep ? k.Line : s < dark ? k.Dark : k.Mid;
        }
        Array.Copy(o, C.Px, o.Length); return this;
    }
    float[] Box(float[] s, int n)
    {
        var t = new float[s.Length]; var o = new float[s.Length]; float q = 1f / (2 * n + 1);
        for (int y = 0; y < h; y++) { float sum = 0; for (int i = -n; i <= n; i++) sum += s[y * w + Math.Clamp(i, 0, w - 1)]; for (int x = 0; x < w; x++) { t[y * w + x] = sum * q; sum += s[y * w + Math.Min(w - 1, x + n + 1)] - s[y * w + Math.Max(0, x - n)]; } }
        for (int x = 0; x < w; x++) { float sum = 0; for (int i = -n; i <= n; i++) sum += t[Math.Clamp(i, 0, h - 1) * w + x]; for (int y = 0; y < h; y++) { o[y * w + x] = sum * q; sum += t[Math.Min(h - 1, y + n + 1) * w + x] - t[Math.Max(0, y - n) * w + x]; } }
        return o;
    }
    public Part Flat(Rgba c) { for (int i = 0; i < C.Px.Length; i++) if (C.Px[i].A > 0) C.Px[i] = c; return this; }
    void Over(PixelCanvas m) { for (int i = 0; i < m.Px.Length; i++) if (m.Px[i].A > 0 && C.Px[i].A > 0) C.Px[i] = m.Px[i]; }
    public Part Paint(IReadOnlyList<Pt> p, Rgba c, bool smooth = false) { var m = new PixelCanvas(w, h); m.Poly(smooth ? PixelCanvas.Smooth(p) : p, c); Over(m); return this; }
    public Part Spot(Pt c, double rx, double ry, Rgba k, double deg = 0) { var m = new PixelCanvas(w, h); m.Ellipse(c, rx, ry, k, deg); Over(m); return this; }
    public Part Stroke(Rgba c, params Pt[] p) { var m = new PixelCanvas(w, h); for (int i = 0; i + 1 < p.Length; i++) m.Line(p[i], p[i + 1], c); Over(m); return this; }
    public Part Bend(Rgba c, params Pt[] p) => Stroke(c, [.. Curve(p)]);
    /// <summary>A stroke with a width, still only inside the shape.</summary>
    public Part Band(Rgba c, double half, params Pt[] p) { var m = new PixelCanvas(w, h); var q = Curve(p); for (int i = 0; i + 1 < q.Count; i++) m.Limb(q[i], q[i + 1], half, half, c); Over(m); return this; }
    public Part Free(Rgba c, params Pt[] p) { for (int i = 0; i + 1 < p.Length; i++) C.Line(p[i], p[i + 1], c); return this; }
    public Part Dot(Pt p, Rgba c, int s = 1) { C.Rect((int)Math.Floor(p.X), (int)Math.Floor(p.Y), s, s, c); return this; }
    /// <summary>Recolor what is there with a function of place and color.</summary>
    public Part Tint(Func<int, int, Rgba, Rgba> f) { for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (In(x, y)) C.Px[y * w + x] = f(x, y, C.Px[y * w + x]); return this; }
}

public enum Mat : byte { None, Fur, Skin, Cloth, Pants, Straw, Gold, Metal, Prop, Glow }

/// <summary>A picture built from parts, back to front.</summary>
public class Fig(int w, int h)
{
    public readonly int W = w, H = h; public PixelCanvas C = new(w, h); public readonly Mat[] M = new Mat[w * h]; public Pt Light = Unit(new Pt(-.6, -.8));
    public void Add(Mat m, Rgba line, Action<Part> draw)
    {
        var p = new Part(W, H, Light); draw(p); var t = p.C;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int i = y * W + x;
            if (t.Px[i].A > 0) { if (t.Px[i].A < 255) C.Set(x, y, t.Px[i]); else C.Px[i] = t.Px[i]; M[i] = m; }
            else if (line.A > 0 && C.Px[i].A > 0 && (t.Get(x - 1, y).A > 0 || t.Get(x + 1, y).A > 0 || t.Get(x, y - 1).A > 0 || t.Get(x, y + 1).A > 0)) C.Px[i] = line;
        }
    }
    /// <summary>Changes every painted pixel: the color of the room, a pool of light, the dark.</summary>
    public void Grade(Func<int, int, Rgba, Mat, Rgba> f) { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int i = y * W + x; if (C.Px[i].A > 0 && M[i] != Mat.Glow) C.Px[i] = f(x, y, C.Px[i], M[i]); } }
    /// <summary>Light from behind on every edge that is open towards (dx, dy).</summary>
    public void Rim(int dx, int dy, Rgba c, int width = 2, double soft = .5, Func<int, int, bool> where = null)
    {
        var src = (Rgba[])C.Px.Clone(); bool Open(int x, int y) => x >= 0 && x < W && y >= 0 && y < H && src[y * W + x].A < 128;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int i = y * W + x; if (src[i].A < 128 || M[i] == Mat.Glow || where != null && !where(x, y)) continue;
            for (int k = 1; k <= width; k++) if (Open(x + dx * k, y + dy * k)) { C.Px[i] = k == 1 ? c : Rgba.Lerp(src[i], c, soft); break; }
        }
    }
    /// <summary>Ink around the outside. Two pixels, so he stands off any background.</summary>
    public void Ink(Rgba c, int times = 2)
    {
        for (int k = 0; k < times; k++)
        {
            var s = C.Px.Select((p, i) => p.A > 127 && M[i] != Mat.Glow).ToArray(); bool S(int x, int y) => x >= 0 && y >= 0 && x < W && y < H && s[y * W + x];
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (!S(x, y) && (S(x - 1, y) || S(x + 1, y) || S(x, y - 1) || S(x, y + 1))) { C.Px[y * W + x] = c; M[y * W + x] = Mat.Prop; }
        }
    }
    /// <summary>Paint behind everything drawn so far.</summary>
    public void Behind(PixelCanvas b) { for (int i = 0; i < b.Px.Length; i++) if (C.Px[i].A == 0 && b.Px[i].A > 0) { C.Px[i] = b.Px[i]; M[i] = Mat.Glow; } }
}

public static class Color
{
    /// <summary>Lay a colored light over a color: channels are multiplied, then lifted.</summary>
    public static Rgba Mul(this Rgba c, double r, double g, double b) => new((byte)Math.Clamp(c.R * r, 0, 255), (byte)Math.Clamp(c.G * g, 0, 255), (byte)Math.Clamp(c.B * b, 0, 255), c.A);
    public static Rgba To(this Rgba c, Rgba d, double t) => Rgba.Lerp(c, d with { A = c.A }, Math.Clamp(t, 0, 1));
    public static Rgba Plus(this Rgba c, Rgba d, double t) => new((byte)Math.Min(255, c.R + d.R * t), (byte)Math.Min(255, c.G + d.G * t), (byte)Math.Min(255, c.B + d.B * t), c.A);
}

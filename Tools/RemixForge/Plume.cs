using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Long feathers. Used by everything that belongs to the owl.</summary>
public static class Plume
{
    /// <summary>The shaft, from the root to the tip. bend is how far it has turned at the tip, in degrees.</summary>
    public static Pt[] Shaft(Pt root, double deg, double len, double bend = 0, int n = 14)
    {
        var o = new Pt[n + 1]; o[0] = root; for (int i = 1; i <= n; i++) o[i] = o[i - 1] + Dir(deg + bend * (i - .5) / n, len / n); return o;
    }
    static double Width(double t, double bare) => t < bare ? .1 : Math.Max(.1 * (1 - t), Math.Pow(Math.Sin(Math.PI * Math.Pow((t - bare) / (1 - bare), .8)), .7));
    /// <summary>Outline of the vane: the leading side is narrow and whole, the trailing side is wide and split in a few places.</summary>
    public static List<Pt> Vane(Pt[] s, double w, int seed = 0, int cuts = 2, double lead = .5, double bare = .12, int side = 1)
    {
        var l = new List<Pt>(); var r = new List<Pt>(); int n = s.Length - 1;
        for (int i = 0; i <= n; i++)
        {
            double t = i / (double)n, q = w * Width(t, bare); Pt u = Unit(s[Math.Min(n, i + 1)] - s[Math.Max(0, i - 1)]), v = Norm(u) * side; l.Add(s[i] + v * q * lead); r.Add(s[i] - v * q);
            for (int c = 0; c < cuts; c++) if (i == (int)(n * (.42 + .4 * (c + Rnd(seed, c) * .7) / cuts))) { r.Add(s[i] - v * q * .3 - u * (w * .3)); r.Add(s[i] - v * q * .96 + u * (w * .22)); }
        }
        r.Reverse(); l.AddRange(r); return l;
    }
    /// <summary>One loose feather, straight onto a picture. Light falls on the leading side.</summary>
    public static void Draw(PixelCanvas o, Pt root, double deg, double len, double w, double bend, int seed, Rgba ink, Rgba dark, Rgba mid, Rgba light, double line = 1.3)
    {
        var s = Shaft(root, deg, len, bend); int side = seed % 2 == 0 ? 1 : -1; var v = Vane(s, w, seed, len > 40 ? 3 : len > 18 ? 1 : 0, .5, .12, side);
        if (line > 0) for (int i = 0; i < v.Count; i++) o.Limb(v[i], v[(i + 1) % v.Count], line, line, ink);
        o.Poly(v, mid); int n = s.Length - 1; var half = new List<Pt>(s); for (int i = n; i >= 0; i--) { Pt u = Unit(s[Math.Min(n, i + 1)] - s[Math.Max(0, i - 1)]); half.Add(s[i] - Norm(u) * side * (w * Width(i / (double)n, .12) * .94)); }
        o.Poly(half, dark); if (len > 26) for (int i = 4; i < n - 1; i += 2) { Pt u = Unit(s[i + 1] - s[i - 1]), m = Norm(u) * side; o.Line(s[i], s[i] - m * (w * .55) + u * (w * .5), mid); }
        for (int i = 0; i < n; i++) o.Line(s[i], s[i + 1], light);
    }
    /// <summary>One feather as a part of a figure.</summary>
    public static void Grow(this Fig f, Ramp k, Pt root, double deg, double len, double w, double bend = 0, int seed = 0, int side = 1, Rgba? tip = null)
    {
        var s = Shaft(root, deg, len, bend); int n = s.Length - 1;
        f.Add(Mat.Cloth, k.Line, t =>
        {
            t.Shape(Vane(s, w, seed, len > 44 ? 2 : 0, .55, .02, side)).Vol(k, w * .8);
            for (int i = 3; i < n - 1; i += 2) { Pt u = Unit(s[i + 1] - s[i - 1]), m = Norm(u) * side; t.Stroke(k.Dark, s[i], s[i] - m * (w * .7) + u * (w * .7)); }
            if (tip is { } c) for (int i = n - 4; i < n; i++) { Pt u = Unit(s[Math.Min(n, i + 1)] - s[i - 1]), m = Norm(u) * side; t.Stroke(c, s[i] - m * (w * .2), s[i] - m * (w * .5) + u * (w * .5)); }
            t.Stroke(k.Hi, [.. s.Take(n - 1)]);
        });
    }
}

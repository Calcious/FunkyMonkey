using System.Numerics;
using ForgeCore;
using static TitleForge.Geo;
namespace TitleForge;

/// <summary>FUNKY MONKEY in letters with bell-bottom feet, drawn for this game. Each letter is 100 high.</summary>
public static class Logo
{
    const double Gap = 7, Space = 30, Radius = 2000;
    /// <summary>A stroke with square ends that flares like trousers.</summary>
    static List<Pt> Flare(double a, double mid, double b, params double[] v)
    {
        var c = Curve(Pts(v), 12); int n = c.Count; var l = new List<Pt>(); var r = new List<Pt>();
        for (int i = 0; i < n; i++) { double t = (double)i / (n - 1), w = t < .5 ? mid + (a - mid) * Math.Pow(1 - t * 2, 2.2) : mid + (b - mid) * Math.Pow(t * 2 - 1, 2.2); Pt d = Unit(Norm(c[Math.Min(n - 1, i + 1)] - c[Math.Max(0, i - 1)])) * w; l.Add(c[i] + d); r.Add(c[i] - d); }
        r.Reverse(); l.AddRange(r); return l;
    }
    static (double w, List<Pt>[] on, List<Pt>[] off) Glyph(char c) => c switch
    {
        'F' => (62, [Flare(15, 13, 19, 19, 0, 19, 100), Flare(13, 11.5, 15, 8, 13, 61, 13), Flare(11, 10, 14, 14, 51, 52, 51)], []),
        'U' => (74, [Flare(17, 13.4, 13, 17, 0, 17, 40, 19, 66, 37, 86), Flare(13, 13.4, 17, 37, 86, 55, 66, 57, 40, 57, 0), Circle(37, 80, 17, 20)], []),
        'N' => (78, [Flare(15, 12.6, 18, 18, 0, 18, 100), Flare(17, 12.6, 14, 60, 0, 60, 100), Flare(15, 14, 15, 15, 8, 63, 92)], []),
        'K' => (74, [Flare(16, 13, 18, 18, 0, 18, 100), Flare(17, 12.5, 12, 58, 0, 50, 26, 24, 56), Flare(12, 12.5, 19, 30, 44, 48, 70, 56, 100)], []),
        'Y' => (72, [Flare(17, 13, 13, 16, 0, 21, 28, 36, 58), Flare(17, 13, 13, 56, 0, 51, 28, 36, 58), Flare(13, 12.6, 19, 36, 50, 36, 100)], []),
        'M' => (94, [Flare(14, 12, 18, 18, 0, 17, 100), Flare(14, 12, 18, 76, 0, 77, 100), Flare(14, 12.4, 13, 17, 6, 47, 74), Flare(14, 12.4, 13, 77, 6, 47, 74)], []),
        'O' => (84, [Circle(42, 50, 40, 51)], [Circle(42, 50, 15.5, 27)]),
        'E' => (62, [Flare(15, 13, 15, 19, 0, 19, 100), Flare(13, 11, 15, 8, 12.6, 58, 12.6), Flare(10, 9.6, 13, 14, 50, 52, 50), Flare(13, 11, 15, 8, 87.4, 59, 87.4)], []),
        _ => (0, [], [])
    };
    static List<Pt> Circle(double x, double y, double rx, double ry) => Enumerable.Range(0, 60).Select(i => P(x + Math.Cos(i * Math.PI / 30) * rx, y + Math.Sin(i * Math.PI / 30) * ry)).ToList();

    public static void Mask(Fig f, double x, double y, double high) => f.Add(Tone.Flat("FFFFFF"), 0, Words(x, y, high), null, 0, 0);
    static Action<Shape> Words(double x, double y, double high)
    {
        const string text = "FUNKY MONKEY"; double k = high / 100, total = text.Sum(c => c == ' ' ? Space : Glyph(c).w + Gap) - Gap, at = -total / 2;
        Pt Bend(Pt p) { double a = p.X * k / Radius, r = Radius + (100 - p.Y) * k; return P(x + Math.Sin(a) * r, y + high + Radius - Math.Cos(a) * r); }
        List<Pt> Dense(List<Pt> p) { var o = new List<Pt>(); for (int i = 0; i < p.Count; i++) { Pt a = p[i], b = p[(i + 1) % p.Count]; int n = Math.Max(1, (int)((b - a).Length / 5)); for (int s = 0; s < n; s++) o.Add(Mix(a, b, (double)s / n)); } return o; }
        var on = new List<List<Pt>>(); var off = new List<List<Pt>>();
        foreach (char c in text) { if (c == ' ') { at += Space; continue; } var (w, a, b) = Glyph(c); double left = at; foreach (var p in a) on.Add(Dense(p).Select(q => Bend(q + P(left, 0))).ToList()); foreach (var p in b) off.Add(Dense(p).Select(q => Bend(q + P(left, 0))).ToList()); at += w + Gap; }
        return s => { foreach (var p in on) s.Poly(p); foreach (var p in off) s.Cut.Poly(p); };
    }

    /// <summary>Paints the words centred on x, with the top of the middle letters at y and letters this high.</summary>
    public static void Draw(Fig f, double x, double y, double high)
    {
        var Letters = Words(x, y, high);
        var m = new Fig(f.W, f.H) { S = f.S, X = f.X }; m.Add(Tone.Flat("FFFFFF"), 0, Letters, null, 0, 0); var inv = m.A.Select(v => 1 - v).ToArray(); var d = Part.Edt(inv, f.W, f.H);
        // solid block below and behind: ink, teal side, ink, hot pink outline
        void Block(double grow, double dx, double dy, Func<double, Vector3> col) { int ox = (int)Math.Round(dx * f.S), oy = (int)Math.Round(dy * f.S); for (int j = 0; j < f.H; j++) for (int i = 0; i < f.W; i++) { int u = i - ox, v = j - oy; if (u < 0 || v < 0 || u >= f.W || v >= f.H) continue; float c = (float)Math.Clamp(grow * f.S + .5 - d[v * f.W + u], 0, 1); if (c <= 0) continue; int g = j * f.W + i; f.C[g] = f.A[g] <= 0 ? col(j / f.S) : Vector3.Lerp(f.C[g], col(j / f.S), c); f.A[g] = Math.Max(f.A[g], c); } }
        var ink = Tone.Hex("0A0610"); var teal = Tone.Hex("1C8C84"); var deep = Tone.Hex("0E4A50"); var pink = Tone.Hex("F0227A");
        for (double e = 12; e >= 0; e -= .5) Block(6.6, 0, e, _ => ink); for (double e = 9; e >= 0; e -= .5) { double q = e / 9; Block(4.2, 0, e, _ => Vector3.Lerp(teal, deep, (float)q)); } Block(4.2, 0, 0, _ => pink); Block(1.7, 0, 0, _ => ink);
        var power = f.Power; f.Power = .5;
        f.Add(Tone.Of(.25, "7A1030", "C8321E", "F07A22", "FFB936", "FFE07C", "FFF6CE", "FFFFFF"), 7, Letters, p =>
        {
            for (int j = 0; j < p.H; j++) for (int i = 0; i < p.W; i++) { double gx = (i + p.X0) / f.S - 0, gy = (j + p.Y0) / f.S - 0, a = (gx - x) / Radius, top = y + (1 - Math.Cos(a)) * Radius, t = (gy - top) / high; p.V[j * p.W + i] += (float)(.27 - t * .5 + (t > .56 && t < .585 ? .3 : 0) - (t >= .585 ? .06 : 0)); }
        }, 0, 0);
        f.Power = power;
    }
}

/// <summary>The words cut down to the menu's own pixels: hard edges and a short list of colours.</summary>
public static class LogoPixels
{
    static readonly Rgba[] ink = "0A0610 F0227A 1C8C84 14686A 0E4A50 7A1030 A8241A D8461C EC6A20 F68A24 FCAA30 FFC448 FFDC78 FFF0B8 FFFFFF".Split(' ').Select(Rgba.Hex).ToArray();
    static PixelCanvas Take(Fig f) { var big = f.Out(); var o = new PixelCanvas(f.W / 2, f.H / 2); for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) o.Px[y * o.Width + x] = big.Px[y * 2 * f.W + x * 2]; return o; }
    public static PixelCanvas Art()
    {
        var f = new Fig(960, 200) { S = 1 }; Logo.Draw(f, 480, 20, 96); var o = Take(f);
        for (int i = 0; i < o.Px.Length; i++) { var p = o.Px[i]; o.Px[i] = p.A < 128 ? Rgba.Clear : ink.MinBy(q => (p.R - q.R) * (p.R - q.R) * 2 + (p.G - q.G) * (p.G - q.G) * 4 + (p.B - q.B) * (p.B - q.B)); }
        return o;
    }
    /// <summary>White where the letters are, for the light that runs over them.</summary>
    public static PixelCanvas Mask()
    {
        var f = new Fig(960, 200) { S = 1 }; Logo.Mask(f, 480, 20, 96); var o = Take(f);
        for (int i = 0; i < o.Px.Length; i++) o.Px[i] = o.Px[i].A < 128 ? Rgba.Clear : new Rgba(255, 255, 255); return o;
    }
}

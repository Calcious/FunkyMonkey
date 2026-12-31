using ForgeCore;
namespace CharacterForge;

/// <summary>Material tag kept per pixel so rim light and hit flashes can treat fur, cloth and metal differently.</summary>
public enum Mat : byte { None, Fur, Skin, Cloth, Pants, Hair, Gold, Metal, Leather, Fx }

/// <summary>Dark to light tones. Line separates a part from whatever is behind it.</summary>
public sealed record Ramp(Rgba Line, Rgba Dark, Rgba Mid, Rgba Light, Rgba Hi)
{
    public static Ramp Of(string line, string dark, string mid, string light, string hi) =>
        new(Rgba.Hex(line), Rgba.Hex(dark), Rgba.Hex(mid), Rgba.Hex(light), Rgba.Hex(hi));
}

/// <summary>One part being drawn: a canvas plus helpers that only paint inside the shape already laid down.</summary>
public sealed class Part(int w, int h)
{
    public readonly PixelCanvas C = new(w, h);
    static readonly Rgba Key = new(255, 0, 255);
    public Part Shape(IReadOnlyList<Pt> pts, bool smooth = false) { C.Poly(smooth ? PixelCanvas.Smooth(pts) : pts, Key); return this; }
    public Part Ribbon(IReadOnlyList<Pt> path, params double[] widths) => Shape(Geo.Ribbon(path, widths));
    public Part Disc(Pt c, double rx, double ry, double deg = 0) { C.Ellipse(c, rx, ry, Key, deg); return this; }
    public Part Cut(IReadOnlyList<Pt> pts) { var m = new PixelCanvas(C.Width, C.Height); m.Poly(pts, Key); for (int i = 0; i < m.Px.Length; i++) if (m.Px[i].A > 0) C.Px[i] = Rgba.Clear; return this; }
    public bool In(int x, int y) => C.Get(x, y).A > 0;

    /// <summary>Tones the shape from its own outline. Light comes from upper left, which is behind a fighter facing right.</summary>
    public Part Form(Ramp r, int lit = 1, int shade = 2, int hi = 0, bool flat = false)
    {
        var o = new Rgba[C.Px.Length];
        for (int y = 0; y < C.Height; y++) for (int x = 0; x < C.Width; x++)
        {
            if (!In(x, y)) continue;
            bool l = false, s = false, h = false;
            for (int k = 1; k <= lit; k++) l |= !In(x - k, y - k) || (!flat && !In(x - k, y));
            for (int k = 1; k <= hi; k++) h |= !In(x - k, y - k) && !In(x, y - k);
            for (int k = 1; k <= shade; k++) s |= y + k < C.Height && !In(x + k, y + k) || !In(x + k, y); // a bust cut off by its frame gets no shadow there
            o[y * C.Width + x] = h ? r.Hi : l ? r.Light : s ? r.Dark : r.Mid;
        }
        Array.Copy(o, C.Px, o.Length); return this;
    }
    public Part Paint(IReadOnlyList<Pt> pts, Rgba c) { var m = new PixelCanvas(C.Width, C.Height); m.Poly(pts, Key); for (int i = 0; i < m.Px.Length; i++) if (m.Px[i].A > 0 && C.Px[i].A > 0) C.Px[i] = c; return this; }
    public Part Stroke(Rgba c, params Pt[] p) { for (int i = 0; i + 1 < p.Length; i++) Seg(p[i], p[i + 1], (x, y, _) => { if (In(x, y)) C.Set(x, y, c); }); return this; }
    /// <summary>A line that may leave the shape: chains, straps, blades.</summary>
    public Part Free(Rgba c, params Pt[] p) { for (int i = 0; i + 1 < p.Length; i++) Seg(p[i], p[i + 1], (x, y, _) => C.Set(x, y, c)); return this; }
    public Part Dash(Rgba a, Rgba b, int every, params Pt[] p) { int n = 0; for (int i = 0; i + 1 < p.Length; i++) Seg(p[i], p[i + 1], (x, y, _) => C.Set(x, y, n++ / every % 2 == 0 ? a : b)); return this; }
    public Part Dot(Pt p, Rgba c) { C.Set((int)Math.Floor(p.X), (int)Math.Floor(p.Y), c); return this; }
    static void Seg(Pt a, Pt b, Action<int, int, int> f)
    {
        int n = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))));
        for (int i = 0; i <= n; i++) { Pt p = a + (b - a) * ((double)i / n); f((int)Math.Floor(p.X), (int)Math.Floor(p.Y), i); }
    }
}

public static class Geo
{
    public static Pt Dir(double deg, double len = 1) => new Pt(len, 0).Rotate(deg);
    public static double Ang(Pt a, Pt b) => Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI;
    public static Pt Mix(Pt a, Pt b, double t) => a + (b - a) * t;

    /// <summary>Open Catmull-Rom curve.</summary>
    public static List<Pt> Curve(IReadOnlyList<Pt> p, int steps = 6)
    {
        var o = new List<Pt>(); int n = p.Count;
        for (int i = 0; i + 1 < n; i++)
        {
            Pt a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(n - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                double t = (double)s / steps, t2 = t * t, t3 = t2 * t;
                o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * t2 + (b * 3 - a - c * 3 + d) * t3) * .5);
            }
        }
        o.Add(p[n - 1]); return o;
    }

    /// <summary>Closed outline around a curved spine with half-widths spread evenly along it.</summary>
    public static List<Pt> Ribbon(IReadOnlyList<Pt> path, params double[] w)
    {
        var c = Curve(path); var l = new List<Pt>(); var r = new List<Pt>(); int n = c.Count;
        for (int i = 0; i < n; i++)
        {
            Pt d = c[Math.Min(n - 1, i + 1)] - c[Math.Max(0, i - 1)]; double len = Math.Max(1e-6, d.Length);
            double t = (double)i / (n - 1) * (w.Length - 1); int k = Math.Min(w.Length - 2, (int)t);
            double h = w[k] + (w[k + 1] - w[k]) * (t - k);
            Pt nrm = new Pt(-d.Y / len, d.X / len) * h; l.Add(c[i] + nrm); r.Add(c[i] - nrm);
        }
        r.Reverse(); l.AddRange(r); return l;
    }

    /// <summary>Two-bone joint. bend picks the side the elbow or knee goes to.</summary>
    public static (Pt mid, Pt end) Ik(Pt a, Pt target, double l1, double l2, double bend)
    {
        Pt d = target - a; double len = Math.Clamp(d.Length, Math.Abs(l1 - l2) + .1, l1 + l2 - .05);
        double ang = Math.Atan2(d.Y, d.X), k = Math.Acos(Math.Clamp((l1 * l1 + len * len - l2 * l2) / (2 * l1 * len), -1, 1));
        double q = ang + k * bend; Pt end = a + new Pt(Math.Cos(ang), Math.Sin(ang)) * len;
        return (a + new Pt(Math.Cos(q), Math.Sin(q)) * l1, end);
    }
}

/// <summary>A small hand-placed pixel drawing written as text, with a pivot.</summary>
public sealed class Stamp
{
    public readonly PixelCanvas C; public readonly Pt Pivot; readonly System.Collections.Concurrent.ConcurrentDictionary<(int, bool), (PixelCanvas, Pt)> cache = new();
    public Stamp(Pt pivot, Dictionary<char, Rgba> key, params string[] rows)
    {
        Pivot = pivot; C = new PixelCanvas(rows.Max(r => r.Length), rows.Length);
        for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++)
            if (rows[y][x] is not ('.' or ' ')) C.Set(x, y, key[rows[y][x]]);
    }
    public Stamp(Pt pivot, PixelCanvas c) { Pivot = pivot; C = c; }

    /// <summary>Rotated by Scale2x three times and nearest sampling, so turned pixel art keeps clean clusters.</summary>
    public (PixelCanvas c, Pt pivot) Turned(double deg, bool flip = false)
    {
        int key = (int)Math.Round(deg); if (cache.TryGetValue((key, flip), out var hit)) return hit;
        PixelCanvas src = C; Pt pv = Pivot;
        if (flip) { var f = new PixelCanvas(C.Width, C.Height); f.Blit(C, 0, 0, true); src = f; pv = new(C.Width - pv.X, pv.Y); }
        if (key == 0) return cache[(key, flip)] = (src, pv);
        var big = S2(S2(S2(src))); int r = (int)Math.Ceiling(new Pt(src.Width, src.Height).Length) + 1;
        var o = new PixelCanvas(r * 2, r * 2);
        for (int y = 0; y < r * 2; y++) for (int x = 0; x < r * 2; x++)
        {
            Pt q = (new Pt(x + .5 - r, y + .5 - r).Rotate(-key) + pv) * 8;
            o.Set(x, y, big.Get((int)Math.Floor(q.X), (int)Math.Floor(q.Y)));
        }
        return cache[(key, flip)] = (o, new Pt(r, r));
    }
    /// <summary>Distance from the pivot to the bottom of the lowest pixel at this angle.</summary>
    public double Below(double deg)
    {
        var (c, pv) = Turned(deg); for (int y = c.Height - 1; y >= 0; y--) for (int x = 0; x < c.Width; x++) if (c.Get(x, y).A > 0) return y + 1 - pv.Y; return 0;
    }
    public static PixelCanvas S2(PixelCanvas s)
    {
        var o = new PixelCanvas(s.Width * 2, s.Height * 2);
        for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++)
        {
            Rgba p = s.Get(x, y), a = s.Get(x, y - 1), b = s.Get(x + 1, y), c = s.Get(x - 1, y), d = s.Get(x, y + 1);
            o.Px[y * 2 * o.Width + x * 2] = c == a && c != d && a != b ? a : p;
            o.Px[y * 2 * o.Width + x * 2 + 1] = a == b && a != c && b != d ? b : p;
            o.Px[(y * 2 + 1) * o.Width + x * 2] = d == c && d != b && c != a ? c : p;
            o.Px[(y * 2 + 1) * o.Width + x * 2 + 1] = b == d && b != a && d != c ? d : p;
        }
        return o;
    }
}

/// <summary>A sword in a frame: the middle of the gripping hand, where the blade points, how much of its length shows (0: it is in the sheath, only the hilt shows), and which part of the frame it is.</summary>
public sealed record Held(Pt At, double Angle, double Blade, bool Mirrored, int Order) { /// <summary>Last part that is the tail holding it, or 0.</summary>
    public int Tail;
    /// <summary>0: as long as he carries it, 1: as long as in a swing. Only the table for the game and the preview know it.</summary>
    public double Grown; }

/// <summary>A character frame built from parts, back to front.</summary>
public sealed class Fig(int w, int h)
{
    public readonly int W = w, H = h; public readonly PixelCanvas C = new(w, h); public readonly Mat[] M = new Mat[w * h];
    /// <summary>Which part painted each pixel last, counted up. Only Funky needs it: the game draws his sword again and must know what lies in front of it.</summary>
    public readonly int[] Order = new int[w * h]; public int Now; public bool Bare; public readonly List<Held> Swords = new();
    /// <summary>The finished picture before the effects in front were drawn, to know their pixels.</summary>
    public Rgba[]? Was;
    /// <summary>After the whole picture was bent: where every pixel and the sword went.</summary>
    public void Bent(int[] order, Func<Pt, Pt> to)
    {
        order.CopyTo(Order, 0); for (int i = 0; i < Swords.Count; i++) { var s = Swords[i]; Pt a = to(s.At), d = to(s.At + Geo.Dir(s.Angle, 10)) - a; Swords[i] = s with { At = a, Angle = Math.Atan2(d.Y, d.X) * 180 / Math.PI, Blade = s.Blade * d.Length / 10 }; } Was = (Rgba[])C.Px.Clone();
    }

    public void Add(Mat m, Rgba line, Action<Part> draw)
    {
        var p = new Part(W, H); draw(p); Merge(p.C, m, line);
    }
    void Merge(PixelCanvas t, Mat m, Rgba line)
    {
        Now++;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int i = y * W + x;
            if (t.Px[i].A > 0) { C.Px[i] = t.Px[i]; M[i] = m; Order[i] = Now; }
            else if (line.A > 0 && C.Px[i].A > 0 && (t.Get(x - 1, y).A > 0 || t.Get(x + 1, y).A > 0 || t.Get(x, y - 1).A > 0 || t.Get(x, y + 1).A > 0)) { C.Px[i] = line; Order[i] = Now; }
        }
    }
    public void Stamp(Stamp s, Pt at, double deg, Mat m, Rgba line, bool flip = false)
    {
        var (c, pv) = s.Turned(deg, flip); var t = new PixelCanvas(W, H);
        t.Blit(c, (int)Math.Round(at.X - pv.X), (int)Math.Round(at.Y - pv.Y)); Merge(t, m, line);
    }

    /// <summary>Stage light from behind: recolors edge pixels open to the upper left.</summary>
    public void Rim(Func<Mat, Rgba> color, int dx, int dy, Func<int, int, bool> where = null)
    {
        var src = (Rgba[])C.Px.Clone();
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int i = y * W + x; if (src[i].A < 128 || (where != null && !where(x, y))) continue;
            bool open = x + dx < 0 || y + dy < 0 || x + dx >= W || y + dy >= H || src[(y + dy) * W + x + dx].A < 128;
            if (open) { Rgba c = color(M[i]); if (c.A > 0) C.Px[i] = c; }
        }
    }
    public void ClearBelow(int y0) { for (int i = y0 * W; i < C.Px.Length; i++) { C.Px[i] = Rgba.Clear; M[i] = Mat.None; } }
    public void Finish(Rgba ink) => C.Outline(ink);
    public Fig Flipped() { var o = new Fig(W, H); o.C.Blit(C, 0, 0, true); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { o.M[y * W + x] = M[y * W + W - 1 - x]; o.Order[y * W + x] = Order[y * W + W - 1 - x]; } o.Now = Now; o.Swords.AddRange(Swords.Select(s => s with { At = new(W - s.At.X, s.At.Y), Angle = 180 - s.Angle, Mirrored = !s.Mirrored })); return o; }

    /// <summary>Tapered crescent swept between two angles on an ellipse: bright leading edge, dark torn tail.</summary>
    public void Smear(Pt c, double rx, double ry, double tilt, double from, double to, double thick, Rgba edge, Rgba body, Rgba tail, bool behind = false, double edgeW = .28)
    {
        double span = to - from; int dir = Math.Sign(span);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            Pt q = (new Pt(x + .5, y + .5) - c).Rotate(-tilt); double u = q.X / rx, v = q.Y / ry, rad = Math.Sqrt(u * u + v * v);
            if (rad > 1 || rad < .2) continue;
            double a = Math.Atan2(v, u) * 180 / Math.PI, t = ((a - from) * dir % 360 + 360) % 360 / Math.Abs(span);
            if (t > 1) continue;
            double w = thick / Math.Min(rx, ry) * Math.Pow(t, .7) * (t > .93 ? Math.Sqrt((1 - t) / .07) : 1);
            double depth = (1 - rad) / Math.Max(1e-6, w); if (depth > 1) continue;
            int streak = (int)(rad * Math.Min(rx, ry) * .9);
            if (t < .5 && streak % 3 == 1 && t < .28 + (streak * 7 % 5) * .05) continue;
            Rgba col = depth < edgeW && t > .22 ? edge : depth < .62 && t > .3 ? body : tail;
            int i = y * W + x; if (behind && C.Px[i].A > 0) continue;
            C.Px[i] = col; M[i] = Mat.Fx;
        }
    }
}

/// <summary>Effects painted over a finished frame. They carry no outline, so motion never looks solid.</summary>
public static class Fx
{
    /// <summary>Straight spindle cut from a to b, fattest just past the middle.</summary>
    public static void Cut(this Fig g, Pt a, Pt b, double w, Rgba edge, Rgba body, Rgba tail)
    {
        Pt d = b - a; double len = d.Length;
        for (int y = 0; y < g.H; y++) for (int x = 0; x < g.W; x++)
        {
            Pt q = new Pt(x + .5, y + .5) - a; double t = (q.X * d.X + q.Y * d.Y) / (len * len), s = Math.Abs(q.X * d.Y - q.Y * d.X) / len;
            if (t < 0 || t > 1) continue;
            double r = w * Math.Pow(Math.Sin(Math.PI * Math.Pow(t, .8)), .7); if (s > Math.Max(r, .5)) continue;
            g.C.Px[y * g.W + x] = s < r * .45 ? edge : s < r * .8 ? body : tail; g.M[y * g.W + x] = Mat.Fx;
        }
    }
    /// <summary>Four-point star.</summary>
    public static void Glint(this Fig g, Pt c, int r, Rgba core, Rgba ray)
    {
        int x = (int)c.X, y = (int)c.Y;
        for (int i = -r; i <= r; i++) { Rgba k = Math.Abs(i) <= r / 2 ? core : ray; g.C.Set(x + i, y, k); g.C.Set(x, y + i, k); }
        if (r > 2) { g.C.Set(x - 1, y - 1, ray); g.C.Set(x + 1, y - 1, ray); g.C.Set(x - 1, y + 1, ray); g.C.Set(x + 1, y + 1, ray); }
    }
    public static void Dash(this Fig g, Pt a, double len, Rgba c, bool behind = true) { for (int i = 0; i < len; i++) { int x = (int)a.X - i, y = (int)a.Y; if (!behind || g.C.Get(x, y).A == 0) g.C.Set(x, y, c); } }
    /// <summary>Flat ghost of a frame, placed behind this one.</summary>
    public static void Ghost(this Fig g, Fig o, int dx, int dy, Rgba c, int skip = 0)
    {
        for (int y = 0; y < g.H; y++) for (int x = 0; x < g.W; x++)
            if (g.C.Get(x, y).A == 0 && o.C.Get(x - dx, y - dy).A > 0 && (skip == 0 || y % skip != 0)) g.C.Set(x, y, c);
    }
}

public sealed record Clip(string Name, int Fps, bool Loop, List<Fig> Frames);

using System.IO.Compression;

namespace ForgeCore;

public readonly record struct Rgba(byte R, byte G, byte B, byte A = 255)
{
    public static readonly Rgba Clear = new(0, 0, 0, 0);
    public static Rgba Hex(string h) => new(Convert.ToByte(h[..2], 16), Convert.ToByte(h[2..4], 16), Convert.ToByte(h[4..6], 16));
    public Rgba WithAlpha(byte a) => new(R, G, B, a);
    public static Rgba Lerp(Rgba a, Rgba b, double t) => new(
        (byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t),
        (byte)Math.Round(a.B + (b.B - a.B) * t), (byte)Math.Round(a.A + (b.A - a.A) * t));
}

public readonly record struct Pt(double X, double Y)
{
    public static Pt operator +(Pt a, Pt b) => new(a.X + b.X, a.Y + b.Y);
    public static Pt operator -(Pt a, Pt b) => new(a.X - b.X, a.Y - b.Y);
    public static Pt operator *(Pt a, double s) => new(a.X * s, a.Y * s);
    public double Length => Math.Sqrt(X * X + Y * Y);
    /// <summary>Rotate around the origin. Positive degrees turn clockwise on screen because Y points down.</summary>
    public Pt Rotate(double degrees)
    {
        double r = degrees * Math.PI / 180, c = Math.Cos(r), s = Math.Sin(r);
        return new(X * c - Y * s, X * s + Y * c);
    }
}

/// <summary>Hard-edged pixel canvas. Origin is top-left, Y points down. Nothing here antialiases.</summary>
public sealed class PixelCanvas
{
    public readonly int Width, Height;
    public readonly Rgba[] Px;

    public PixelCanvas(int width, int height) { Width = width; Height = height; Px = new Rgba[width * height]; }

    public bool Inside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
    public Rgba Get(int x, int y) => Inside(x, y) ? Px[y * Width + x] : Rgba.Clear;

    public void Set(int x, int y, Rgba c)
    {
        if (!Inside(x, y) || c.A == 0) return;
        int i = y * Width + x;
        if (c.A == 255 || Px[i].A == 0) { Px[i] = c; return; }
        Rgba d = Px[i]; double t = c.A / 255.0;
        Px[i] = new((byte)(d.R + (c.R - d.R) * t), (byte)(d.G + (c.G - d.G) * t), (byte)(d.B + (c.B - d.B) * t), Math.Max(d.A, c.A));
    }

    public void Erase(int x, int y) { if (Inside(x, y)) Px[y * Width + x] = Rgba.Clear; }
    public void Fill(Rgba c) => Array.Fill(Px, c);
    public void Rect(int x, int y, int w, int h, Rgba c) { for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) Set(i, j, c); }

    /// <summary>Fill every pixel in the bounds whose shader returns a non-clear color.</summary>
    public void Shade(int x0, int y0, int x1, int y1, Func<int, int, Rgba> shader)
    {
        for (int y = Math.Max(0, y0); y <= Math.Min(Height - 1, y1); y++)
            for (int x = Math.Max(0, x0); x <= Math.Min(Width - 1, x1); x++) Set(x, y, shader(x, y));
    }

    public void Line(Pt a, Pt b, Rgba c)
    {
        int n = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))));
        for (int i = 0; i <= n; i++) { Pt p = a + (b - a) * ((double)i / n); Set((int)Math.Floor(p.X), (int)Math.Floor(p.Y), c); }
    }

    public void Ellipse(Pt center, double rx, double ry, Rgba c, double degrees = 0) => Ellipse(center, rx, ry, (_, _) => c, degrees);

    /// <summary>Shader receives normalized coordinates in -1..1 across the unrotated ellipse.</summary>
    public void Ellipse(Pt center, double rx, double ry, Func<double, double, Rgba> shader, double degrees = 0)
    {
        double r = Math.Max(rx, ry) + 1;
        Shade((int)(center.X - r), (int)(center.Y - r), (int)(center.X + r), (int)(center.Y + r), (x, y) =>
        {
            Pt q = (new Pt(x + .5, y + .5) - center).Rotate(-degrees);
            double u = q.X / rx, v = q.Y / ry;
            return u * u + v * v <= 1 ? shader(u, v) : Rgba.Clear;
        });
    }

    /// <summary>Tapered limb. Shader receives t along the limb (0..1) and side across it (-1..1).</summary>
    public void Limb(Pt a, Pt b, double ra, double rb, Func<double, double, Rgba> shader)
    {
        double r = Math.Max(ra, rb) + 1; Pt d = b - a; double len2 = Math.Max(1e-6, d.X * d.X + d.Y * d.Y), len = Math.Sqrt(len2);
        Shade((int)(Math.Min(a.X, b.X) - r), (int)(Math.Min(a.Y, b.Y) - r), (int)(Math.Max(a.X, b.X) + r), (int)(Math.Max(a.Y, b.Y) + r), (x, y) =>
        {
            Pt p = new Pt(x + .5, y + .5) - a;
            double t = Math.Clamp((p.X * d.X + p.Y * d.Y) / len2, 0, 1), rad = ra + (rb - ra) * t;
            Pt off = p - d * t;
            if (off.Length > rad) return Rgba.Clear;
            return shader(t, Math.Clamp((p.X * d.Y - p.Y * d.X) / len / Math.Max(rad, .01), -1, 1));
        });
    }

    public void Limb(Pt a, Pt b, double ra, double rb, Rgba c) => Limb(a, b, ra, rb, (_, _) => c);

    public void Poly(IReadOnlyList<Pt> pts, Rgba c) => Poly(pts, (_, _) => c);

    /// <summary>Even-odd polygon fill. Shader receives pixel coordinates.</summary>
    public void Poly(IReadOnlyList<Pt> pts, Func<int, int, Rgba> shader)
    {
        Shade((int)Math.Floor(pts.Min(p => p.X)), (int)Math.Floor(pts.Min(p => p.Y)), (int)Math.Ceiling(pts.Max(p => p.X)), (int)Math.Ceiling(pts.Max(p => p.Y)), (x, y) =>
        {
            double px = x + .5, py = y + .5; bool inside = false;
            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
                if (pts[i].Y > py != pts[j].Y > py && px < (pts[j].X - pts[i].X) * (py - pts[i].Y) / (pts[j].Y - pts[i].Y) + pts[i].X) inside = !inside;
            return inside ? shader(x, y) : Rgba.Clear;
        });
    }

    /// <summary>Smooth closed curve through the points (Catmull-Rom), for cloth and hair shapes.</summary>
    public static List<Pt> Smooth(IReadOnlyList<Pt> p, int steps = 6)
    {
        var o = new List<Pt>(); int n = p.Count;
        for (int i = 0; i < n; i++)
        {
            Pt a = p[(i - 1 + n) % n], b = p[i], c = p[(i + 1) % n], d = p[(i + 2) % n];
            for (int s = 0; s < steps; s++)
            {
                double t = (double)s / steps, t2 = t * t, t3 = t2 * t;
                o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * t2 + (b * 3 - a - c * 3 + d) * t3) * .5);
            }
        }
        return o;
    }

    public void Blit(PixelCanvas src, int dx, int dy, bool flipX = false)
    {
        for (int y = 0; y < src.Height; y++) for (int x = 0; x < src.Width; x++) Set(dx + x, dy + y, src.Get(flipX ? src.Width - 1 - x : x, y));
    }

    /// <summary>Adds a 1 px outline around opaque pixels. Call per layer for inner lines, or once at the end.</summary>
    public void Outline(Rgba c, bool diagonals = false)
    {
        var solid = Px.Select(p => p.A > 127).ToArray();
        bool S(int x, int y) => Inside(x, y) && solid[y * Width + x];
        for (int y = 0; y < Height; y++) for (int x = 0; x < Width; x++)
            if (!S(x, y) && (S(x - 1, y) || S(x + 1, y) || S(x, y - 1) || S(x, y + 1) ||
                (diagonals && (S(x - 1, y - 1) || S(x + 1, y - 1) || S(x - 1, y + 1) || S(x + 1, y + 1))))) Px[y * Width + x] = c;
    }

    /// <summary>Recolors opaque edge pixels facing a direction, for rim light. Run before Outline.</summary>
    public void Rim(int dx, int dy, Rgba c, Func<int, int, bool> where = null)
    {
        var copy = (Rgba[])Px.Clone();
        for (int y = 0; y < Height; y++) for (int x = 0; x < Width; x++)
            if (copy[y * Width + x].A > 127 && (!Inside(x + dx, y + dy) || copy[(y + dy) * Width + x + dx].A < 128) && (where == null || where(x, y))) Px[y * Width + x] = c;
    }

    public PixelCanvas Silhouette(Rgba c) { var o = new PixelCanvas(Width, Height); for (int i = 0; i < Px.Length; i++) if (Px[i].A > 127) o.Px[i] = c; return o; }

    public PixelCanvas Upscale(int k)
    {
        var o = new PixelCanvas(Width * k, Height * k);
        for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) o.Px[y * o.Width + x] = Px[y / k * Width + x / k];
        return o;
    }

    public static PixelCanvas Strip(IReadOnlyList<PixelCanvas> frames)
    {
        var o = new PixelCanvas(frames.Sum(f => f.Width), frames.Max(f => f.Height)); int x = 0;
        foreach (var f in frames) { for (int j = 0; j < f.Height; j++) Array.Copy(f.Px, j * f.Width, o.Px, j * o.Width + x, f.Width); x += f.Width; }
        return o;
    }

    /// <summary>4x4 ordered dither threshold in 0..1, for backgrounds only.</summary>
    public static double Bayer(int x, int y) => (new[] { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 }[(y & 3) * 4 + (x & 3)] + .5) / 16;

    public void SavePng(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        using var fs = File.Create(path);
        fs.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var head = new byte[13]; Be(head, 0, Width); Be(head, 4, Height); head[8] = 8; head[9] = 6;
        Chunk(fs, "IHDR", head);
        using var ms = new MemoryStream();
        using (var z = new ZLibStream(ms, CompressionLevel.SmallestSize, true))
            for (int y = 0; y < Height; y++)
            {
                z.WriteByte(0);
                for (int x = 0; x < Width; x++) { Rgba p = Px[y * Width + x]; z.WriteByte(p.R); z.WriteByte(p.G); z.WriteByte(p.B); z.WriteByte(p.A); }
            }
        Chunk(fs, "IDAT", ms.ToArray()); Chunk(fs, "IEND", []);
    }

    static void Be(byte[] b, int o, int v) { b[o] = (byte)(v >> 24); b[o + 1] = (byte)(v >> 16); b[o + 2] = (byte)(v >> 8); b[o + 3] = (byte)v; }

    static void Chunk(Stream s, string type, byte[] data)
    {
        var len = new byte[4]; Be(len, 0, data.Length); s.Write(len);
        var body = System.Text.Encoding.ASCII.GetBytes(type).Concat(data).ToArray(); s.Write(body);
        uint crc = 0xFFFFFFFF;
        foreach (byte v in body) { crc ^= v; for (int k = 0; k < 8; k++) crc = (crc & 1) != 0 ? 0xEDB88320 ^ (crc >> 1) : crc >> 1; }
        var cb = new byte[4]; Be(cb, 0, (int)(crc ^ 0xFFFFFFFF)); s.Write(cb);
    }
}

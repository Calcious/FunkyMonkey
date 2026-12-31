using System.IO.Compression;
using FunkyMonkey.UI;

/// <summary>RGBA picture, top row first, with just enough PNG to read the game's art and write sheets.</summary>
public sealed class Picture
{
    public readonly int W, H;
    public readonly byte[] Px;
    public Picture(int w, int h) { W = w; H = h; Px = new byte[w * h * 4]; }

    public static Picture Load(string path)
    {
        byte[] d = File.ReadAllBytes(path);
        int p = 8, w = 0, h = 0, type = 0;
        byte[] palette = null, clear = null;
        var data = new MemoryStream();
        int Big(int at) => d[at] << 24 | d[at + 1] << 16 | d[at + 2] << 8 | d[at + 3];
        while (p < d.Length)
        {
            int l = Big(p);
            string id = System.Text.Encoding.ASCII.GetString(d, p + 4, 4);
            if (id == "IHDR") { w = Big(p + 8); h = Big(p + 12); type = d[p + 17]; if (d[p + 16] != 8 || d[p + 20] != 0) throw new NotSupportedException(path); }
            if (id == "PLTE") palette = d[(p + 8)..(p + 8 + l)];
            if (id == "tRNS") clear = d[(p + 8)..(p + 8 + l)];
            if (id == "IDAT") data.Write(d, p + 8, l);
            p += 12 + l;
        }
        data.Position = 0;
        using var z = new ZLibStream(data, CompressionMode.Decompress);
        int n = type == 6 ? 4 : type == 2 ? 3 : 1;
        var pic = new Picture(w, h);
        byte[] before = new byte[w * n], row = new byte[w * n];
        for (int y = 0; y < h; y++)
        {
            int f = z.ReadByte();
            z.ReadExactly(row);
            for (int i = 0; i < row.Length; i++)
            {
                int a = i >= n ? row[i - n] : 0, b = before[i], c = i >= n ? before[i - n] : 0, v = 0;
                if (f == 1) v = a; else if (f == 2) v = b; else if (f == 3) v = (a + b) / 2;
                else if (f == 4) { int q = a + b - c, pa = Math.Abs(q - a), pb = Math.Abs(q - b), pc = Math.Abs(q - c); v = pa <= pb && pa <= pc ? a : pb <= pc ? b : c; }
                row[i] = (byte)(row[i] + v);
            }
            for (int x = 0; x < w; x++)
            {
                int o = (y * w + x) * 4;
                if (type == 3) { int k = row[x]; pic.Px[o] = palette[k * 3]; pic.Px[o + 1] = palette[k * 3 + 1]; pic.Px[o + 2] = palette[k * 3 + 2]; pic.Px[o + 3] = clear != null && k < clear.Length ? clear[k] : (byte)255; }
                else { pic.Px[o] = row[x * n]; pic.Px[o + 1] = row[x * n + (n > 1 ? 1 : 0)]; pic.Px[o + 2] = row[x * n + (n > 1 ? 2 : 0)]; pic.Px[o + 3] = n == 4 ? row[x * n + 3] : (byte)255; }
            }
            (before, row) = (row, before);
        }
        return pic;
    }

    public void Save(string path)
    {
        var raw = new MemoryStream();
        using (var z = new ZLibStream(raw, CompressionLevel.Optimal, true)) for (int y = 0; y < H; y++) { z.WriteByte(0); z.Write(Px, y * W * 4, W * 4); }
        using var f = File.Create(path);
        f.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        void Chunk(string id, byte[] body)
        {
            byte[] all = System.Text.Encoding.ASCII.GetBytes(id).Concat(body).ToArray();
            f.Write(Int(body.Length)); f.Write(all); f.Write(Int((int)Crc(all)));
        }
        Chunk("IHDR", [.. Int(W), .. Int(H), 8, 6, 0, 0, 0]);
        Chunk("IDAT", raw.ToArray());
        Chunk("IEND", []);
    }
    private static byte[] Int(int v) => [(byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v];
    private static uint Crc(byte[] b) { uint c = 0xffffffff; foreach (byte x in b) { c ^= x; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xedb88320 ^ c >> 1 : c >> 1; } return ~c; }

    public void Fill(int x, int y, int w, int h, uint rgb, double alpha = 1)
    {
        for (int j = Math.Max(0, y); j < Math.Min(H, y + h); j++) for (int i = Math.Max(0, x); i < Math.Min(W, x + w); i++) Blend(i, j, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, alpha);
    }
    public void Blend(int x, int y, byte r, byte g, byte b, double a)
    {
        if (x < 0 || y < 0 || x >= W || y >= H || a <= 0) return;
        int o = (y * W + x) * 4;
        Px[o] = (byte)(Px[o] + (r - Px[o]) * a + .5); Px[o + 1] = (byte)(Px[o + 1] + (g - Px[o + 1]) * a + .5); Px[o + 2] = (byte)(Px[o + 2] + (b - Px[o + 2]) * a + .5);
        Px[o + 3] = (byte)Math.Max(Px[o + 3], a * 255);
    }

    /// <summary>Pixel art at a whole number of screen pixels per pixel.</summary>
    public void Draw(Picture s, int sx, int sy, int w, int h, int dx, int dy, int k, double alpha = 1, uint? tint = null)
    {
        for (int j = 0; j < h * k; j++)
            for (int i = 0; i < w * k; i++)
            {
                int o = ((sy + j / k) * s.W + sx + i / k) * 4;
                byte a = s.Px[o + 3];
                if (a == 0) continue;
                byte r = s.Px[o], g = s.Px[o + 1], b = s.Px[o + 2];
                if (tint is uint t) { r = (byte)(r * (t >> 16 & 255) / 255); g = (byte)(g * (t >> 8 & 255) / 255); b = (byte)(b * (t & 255) / 255); }
                Blend(dx + i, dy + j, r, g, b, alpha * a / 255);
            }
    }

    /// <summary>Average of whole blocks, for sheets.</summary>
    public Picture Shrink(int k)
    {
        var o = new Picture(W / k, H / k);
        for (int y = 0; y < o.H; y++) for (int x = 0; x < o.W; x++) for (int c = 0; c < 4; c++)
        {
            int sum = 0;
            for (int j = 0; j < k; j++) for (int i = 0; i < k; i++) sum += Px[((y * k + j) * W + x * k + i) * 4 + c];
            o.Px[(y * o.W + x) * 4 + c] = (byte)(sum / (k * k));
        }
        return o;
    }
}

/// <summary>The two fonts of the game.</summary>
public sealed class Type
{
    private readonly PixelFont font;
    private readonly Picture atlas;
    public Type(string name) { string at = Program.Root + "Assets/Art/UI/Resources/UI/" + name; font = PixelFont.Parse(File.ReadAllText(at + "_map.txt")); atlas = Picture.Load(at + ".png"); }
    public int Height => font.LineHeight;
    public int Cap => font.CapHeight;
    public int Width(string text) => font.Measure(text);

    /// <param name="align">0 left, 0.5 middle, 1 right of x.</param>
    public void Write(Picture on, string text, int x, int y, int k, uint color, double align = .5, double alpha = 1, bool shadow = true)
    {
        int at = x - (int)(Width(text) * k * align);
        if (shadow) Line(on, text, at + k, y + k, k, 0x0B1418, alpha);
        Line(on, text, at, y, k, color, alpha);
    }
    private void Line(Picture on, string text, int x, int y, int k, uint color, double alpha)
    {
        foreach (char c in text) { PixelGlyph g = font.Get(c); on.Draw(atlas, g.X, g.Y, g.W, g.H, x, y, k, alpha, color); x += g.Advance * k; }
    }
}

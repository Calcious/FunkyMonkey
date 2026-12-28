using System.IO.Compression;
using ForgeCore;

namespace UiForge;

/// <summary>Reads 8-bit RGB/RGBA PNGs without interlacing: enough to put the key art behind the mocks.</summary>
static class PngReader
{
    public static PixelCanvas Load(string path)
    {
        byte[] f = File.ReadAllBytes(path); int Be(int o) => f[o] << 24 | f[o + 1] << 16 | f[o + 2] << 8 | f[o + 3];
        int w = Be(16), h = Be(20), n = f[25] == 6 ? 4 : f[25] == 2 ? 3 : 0;
        if (f[24] != 8 || n == 0 || f[28] != 0) throw new NotSupportedException("Only plain 8-bit RGB/RGBA PNG: " + path);
        using var idat = new MemoryStream();
        for (int o = 8; o < f.Length;) { int len = Be(o); if (f[o + 4] == 'I' && f[o + 5] == 'D') idat.Write(f, o + 8, len); o += len + 12; }
        idat.Position = 0; using var z = new ZLibStream(idat, CompressionMode.Decompress);
        int stride = w * n; var prev = new byte[stride]; var c = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++)
        {
            int filter = z.ReadByte(); var row = new byte[stride]; z.ReadExactly(row);
            for (int i = 0; i < stride; i++)
            {
                int a = i >= n ? row[i - n] : 0, b = prev[i], d = i >= n ? prev[i - n] : 0, p = a + b - d;
                int pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - d);
                row[i] += (byte)(filter switch { 1 => a, 2 => b, 3 => (a + b) / 2, 4 => pa <= pb && pa <= pc ? a : pb <= pc ? b : d, _ => 0 });
            }
            for (int x = 0; x < w; x++) c.Px[y * w + x] = new(row[x * n], row[x * n + 1], row[x * n + 2], n == 4 ? row[x * n + 3] : (byte)255);
            prev = row;
        }
        return c;
    }

    /// <summary>Box-filtered crop, as a smooth texture would look at 640x360.</summary>
    public static PixelCanvas Sample(PixelCanvas s, double sx, double sy, double sw, double sh, int w, int h)
    {
        var o = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int x0 = (int)(sx + x * sw / w), x1 = Math.Max(x0 + 1, (int)(sx + (x + 1) * sw / w)), y0 = (int)(sy + y * sh / h), y1 = Math.Max(y0 + 1, (int)(sy + (y + 1) * sh / h));
            int r = 0, g = 0, b = 0, k = 0;
            for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) { var p = s.Get(i, j); r += p.R; g += p.G; b += p.B; k++; }
            o.Px[y * w + x] = new((byte)(r / k), (byte)(g / k), (byte)(b / k));
        }
        return o;
    }
}

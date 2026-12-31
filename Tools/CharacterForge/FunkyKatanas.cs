using ForgeCore;
namespace CharacterForge;

/// <summary>The ten katanas: masters, rack pictures, the small sword in Funky's hand and where he holds it in every picture.</summary>
public static partial class FunkyKatanas
{
    public static readonly string[] Keys = { "funky", "goat", "hawk", "crow", "dub", "rap", "punk", "owl", "pop", "mantis" };
    static string Masters(string root) => Path.Combine(root, "CharacterForge", "katanas");


    /// <summary>All masters under each other, large, to study them.</summary>
    public static void LookMasters(string root, string file)
    {
        var o = new PixelCanvas(192 * 2 + 8, 5 * 66); o.Rect(0, 0, o.Width, o.Height, Rgba.Hex("3A3F55"));
        for (int i = 0; i < 10; i++) o.Blit(Load(Path.Combine(Masters(root), Keys[i] + ".png")), i / 5 * 200, i % 5 * 66);
        o.Upscale(5).SavePng(file);
    }

    /// <summary>Reads any 8 bit RGBA PNG without interlace, with all five filters: the masters come from another program.</summary>
    public static PixelCanvas Load(string path)
    {
        byte[] f = File.ReadAllBytes(path); int Be(int o) => f[o] << 24 | f[o + 1] << 16 | f[o + 2] << 8 | f[o + 3]; int w = Be(16), h = Be(20); if (f[24] != 8 || f[25] != 6 || f[28] != 0) throw new NotSupportedException(path);
        using var idat = new MemoryStream(); for (int o = 8; o < f.Length; o += Be(o) + 12) if (f[o + 4] == 'I' && f[o + 5] == 'D' && f[o + 6] == 'A') idat.Write(f, o + 8, Be(o));
        idat.Position = 0; using var z = new System.IO.Compression.ZLibStream(idat, System.IO.Compression.CompressionMode.Decompress); var c = new PixelCanvas(w, h); byte[] last = new byte[w * 4], row = new byte[w * 4];
        for (int y = 0; y < h; y++)
        {
            int kind = z.ReadByte(); z.ReadExactly(row);
            for (int i = 0; i < row.Length; i++)
            {
                int a = i < 4 ? 0 : row[i - 4], b = last[i], d = i < 4 ? 0 : last[i - 4], p = a + b - d, pa = Math.Abs(p - a), pb = Math.Abs(p - b), pd = Math.Abs(p - d);
                row[i] += (byte)(kind switch { 1 => a, 2 => b, 3 => (a + b) / 2, 4 => pa <= pb && pa <= pd ? a : pb <= pd ? b : d, _ => 0 });
            }
            for (int x = 0; x < w; x++) if (row[x * 4 + 3] > 0) c.Px[y * w + x] = new(row[x * 4], row[x * 4 + 1], row[x * 4 + 2], row[x * 4 + 3]);
            (last, row) = (row, last);
        }
        return c;
    }
}

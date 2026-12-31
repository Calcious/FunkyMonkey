using System.IO.Compression;

/// <summary>One recorded take: frames (inflated on demand), its sound and its notes.</summary>
public sealed class Take
{
    public const int W = 1920, H = 1080;
    public readonly string Name;
    public readonly (int frame, string what)[] Notes;
    private readonly long[] at;
    private readonly int[] size;
    private readonly Microsoft.Win32.SafeHandles.SafeFileHandle file;
    public readonly float[] Sound;
    public readonly int Rate;
    public int Count => at.Length;

    private static readonly Dictionary<string, Take> open = [];
    /// <summary>False too while the take is still being filmed.</summary>
    public static bool Exists(string name) { if (!File.Exists(Path(name) + ".film") || new FileInfo(Path(name) + ".film").Length < 100) return false; try { using var f = File.Open(Path(name) + ".film", FileMode.Open, FileAccess.Read, FileShare.Read); return true; } catch (IOException) { return false; } }
    private static string Path(string name) => Program.Root + "Logs/trailer/takes/" + name;
    public static Take Get(string name) { lock (open) return open.TryGetValue(name, out Take t) ? t : open[name] = new Take(name); }

    private Take(string name)
    {
        Name = name;
        file = File.OpenHandle(Path(name) + ".film");
        long length = RandomAccess.GetLength(file);
        var offsets = new List<long>();
        var sizes = new List<int>();
        var four = new byte[4];
        for (long p = 8; p + 4 <= length;)
        {
            RandomAccess.Read(file, four, p);
            int l = BitConverter.ToInt32(four);
            if (p + 4 + l > length) break;
            offsets.Add(p + 4); sizes.Add(l);
            p += 4 + l;
        }
        (at, size) = ([.. offsets], [.. sizes]);
        Notes = File.Exists(Path(name) + ".txt") ? File.ReadAllLines(Path(name) + ".txt").Select(l => l.Split(' ', 2)).Where(p => p.Length == 2).Select(p => (int.Parse(p[0]), p[1])).ToArray() : [];
        (Sound, Rate) = File.Exists(Path(name) + ".wav") ? Wav.Read(Path(name) + ".wav") : ([], 48000);
    }

    /// <summary>Frame of the nth note that starts with the words. Throws when the take does not have it.</summary>
    public int Find(string what, int nth = 0)
    {
        foreach (var n in Notes) if (n.what.StartsWith(what) && nth-- == 0) return n.frame;
        throw new Exception($"{Name} has no '{what}'");
    }

    /// <summary>Copies a frame into a picture, top row first.</summary>
    public void Read(int frame, Picture into)
    {
        frame = Math.Clamp(frame, 0, Count - 1);
        var packed = new byte[size[frame]];
        RandomAccess.Read(file, packed, at[frame]);
        using var z = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress);
        var row = new byte[W * 3];
        for (int y = H - 1; y >= 0; y--)
        {
            z.ReadExactly(row);
            for (int i = 0, o = y * W * 4; i < row.Length; i += 3, o += 4) { into.Px[o] = row[i]; into.Px[o + 1] = row[i + 1]; into.Px[o + 2] = row[i + 2]; into.Px[o + 3] = 255; }
        }
    }
}

public static class Wav
{
    /// <summary>16 bit or 32 bit float, always returned as stereo.</summary>
    public static (float[] samples, int rate) Read(string path)
    {
        byte[] b = File.ReadAllBytes(path);
        int p = 12, channels = 2, rate = 48000, bits = 16;
        while (p + 8 <= b.Length)
        {
            string id = System.Text.Encoding.ASCII.GetString(b, p, 4);
            int l = BitConverter.ToInt32(b, p + 4);
            if (id == "fmt ") { channels = BitConverter.ToInt16(b, p + 10); rate = BitConverter.ToInt32(b, p + 12); bits = BitConverter.ToInt16(b, p + 22); }
            if (id == "data")
            {
                l = Math.Min(l, b.Length - p - 8);
                int step = bits / 8, n = l / step / channels;
                var s = new float[n * 2];
                float One(int at) => bits == 16 ? BitConverter.ToInt16(b, at) / 32768f : bits == 24 ? (b[at] << 8 | b[at + 1] << 16 | b[at + 2] << 24) / 2147483648f : BitConverter.ToSingle(b, at);
                for (int i = 0; i < n; i++) { int at = p + 8 + i * step * channels; s[i * 2] = One(at); s[i * 2 + 1] = channels > 1 ? One(at + step) : s[i * 2]; }
                return (s, rate);
            }
            p += 8 + l + (l & 1);
        }
        throw new Exception("no sound in " + path);
    }

    public static void Write(string path, float[] s, int rate)
    {
        using var w = new BinaryWriter(File.Create(path));
        w.Write("RIFF"u8); w.Write(36 + s.Length * 2); w.Write("WAVEfmt "u8); w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(rate); w.Write(rate * 4); w.Write((short)4); w.Write((short)16);
        w.Write("data"u8); w.Write(s.Length * 2);
        foreach (float f in s) w.Write((short)Math.Clamp(Math.Round(f * 32767), -32768, 32767));
    }
}

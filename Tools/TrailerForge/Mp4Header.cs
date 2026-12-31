/// <summary>
/// Without B-frames the H.264 encoder of Windows leaves the order number out of every picture (order type 2),
/// but the header Unity writes into the MP4 still promises one (type 0). Strict decoders such as browsers then refuse the film.
/// This corrects the header; the pictures are not touched. A film with B-frames must not be treated: its header is right.
/// </summary>
public static class Mp4Header
{
    private static readonly string[] Way = ["moov", "trak", "mdia", "minf", "stbl", "stsd", "avc1", "avcC"];

    public static bool Fix(string path)
    {
        using var file = new FileStream(path, FileMode.Open, FileAccess.ReadWrite);
        var head = new byte[16];
        long at = 0, size = 0;
        for (; at < file.Length; at += size)
        {
            file.Position = at;
            file.ReadExactly(head, 0, (int)Math.Min(16, file.Length - at));
            size = Number(head, 0);
            if (size == 1) size = Number(head, 8) << 32 | Number(head, 12);
            if (size < 8) throw new InvalidDataException("not an MP4");
            if (Name(head, 0) == "moov") break;
        }
        if (at >= file.Length || at + size != file.Length) throw new InvalidDataException("the tables must be the last part of the file");
        var b = new byte[size];
        file.Position = at;
        file.ReadExactly(b);

        var boxes = new List<int>();
        if (!Find(b, 0, b.Length, 0, boxes)) throw new InvalidDataException("no H.264 track");
        int box = boxes[^1], sps = box + 8 + 8, length = b[sps - 2] << 8 | b[sps - 1];
        byte[] better = Reorder(b[sps..(sps + length)]);
        if (better == null) return false;
        if (HasDelays(b, boxes)) throw new InvalidDataException("the film has B-frames, its header is right");

        int less = length - better.Length;
        byte[] result = [.. b[..sps], .. better, .. b[(sps + length)..]];
        result[sps - 2] = (byte)(better.Length >> 8); result[sps - 1] = (byte)better.Length;
        foreach (int p in boxes)
        {
            long s = Number(result, p) - less;
            for (int i = 0; i < 4; i++) result[p + i] = (byte)(s >> (24 - i * 8));
        }
        file.Position = at;
        file.Write(result);
        file.SetLength(at + result.Length);
        return true;
    }

    private static long Number(byte[] b, int p) => (long)b[p] << 24 | (long)b[p + 1] << 16 | (long)b[p + 2] << 8 | b[p + 3];
    private static string Name(byte[] b, int p) => System.Text.Encoding.ASCII.GetString(b, p + 4, 4);

    private static bool Find(byte[] b, int p, int end, int depth, List<int> boxes)
    {
        for (; p + 8 <= end; p += (int)Number(b, p))
        {
            if (Number(b, p) < 8) return false;
            if (Name(b, p) != Way[depth]) continue;
            boxes.Add(p);
            int inside = p + 8 + (Way[depth] == "stsd" ? 8 : Way[depth] == "avc1" ? 78 : 0);
            if (depth == Way.Length - 1 || Find(b, inside, p + (int)Number(b, p), depth + 1, boxes)) return true;
            boxes.RemoveAt(boxes.Count - 1);
        }
        return false;
    }

    private static bool HasDelays(byte[] b, List<int> boxes)
    {
        int table = boxes[4], end = table + (int)Number(b, table);
        for (int p = table + 8; p + 8 <= end; p += (int)Number(b, p))
            if (Name(b, p) == "ctts") for (int i = 0; i < Number(b, p + 12); i++) if (Number(b, p + 20 + i * 8) != 0) return true;
        return false;
    }

    /// <summary>The same picture settings with order type 2, or null when they already say so.</summary>
    private static byte[] Reorder(byte[] sps)
    {
        var raw = new List<byte>();   // without the guard bytes (00 00 03)
        for (int i = 0; i < sps.Length; i++) if (!(i >= 2 && sps[i] == 3 && sps[i - 1] == 0 && sps[i - 2] == 0)) raw.Add(sps[i]);
        var bits = new System.Text.StringBuilder();
        foreach (byte x in raw) bits.Append(Convert.ToString(x, 2).PadLeft(8, '0'));
        string s = bits.ToString();
        int at = 32;   // type, profile, limits, level
        int Next() { int zeros = 0; while (s[at] == '0') { zeros++; at++; } int v = Convert.ToInt32(s.Substring(at, zeros + 1), 2) - 1; at += zeros + 1; return v; }
        Next();
        if (raw[1] is 100 or 110 or 122 or 244)
        {
            if (Next() == 3) throw new InvalidDataException("4:4:4 is not expected here");
            Next(); Next(); at++;
            if (s[at++] == '1') throw new InvalidDataException("scaling tables are not expected here");
        }
        Next();
        int from = at, type = Next();
        if (type == 2) return null;
        if (type != 0) throw new InvalidDataException("order type " + type);
        Next();
        s = s[..from] + "011" + s[at..(s.LastIndexOf('1') + 1)];
        s = s.PadRight((s.Length + 7) / 8 * 8, '0');
        var result = new List<byte>();
        for (int i = 0, zeros = 0; i < s.Length; i += 8)
        {
            byte x = Convert.ToByte(s.Substring(i, 8), 2);
            if (zeros >= 2 && x <= 3) { result.Add(3); zeros = 0; }
            result.Add(x);
            zeros = x == 0 ? zeros + 1 : 0;
        }
        return result.ToArray();
    }
}

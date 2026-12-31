/// <summary>Reads the tables of an MP4: size, length, first timestamps and edit lists of each track. Tells whether sound and picture start together.</summary>
public static class Mp4
{
    public static void Report(string path)
    {
        byte[] b = File.ReadAllBytes(path);
        int I(int p) => b[p] << 24 | b[p + 1] << 16 | b[p + 2] << 8 | b[p + 3];
        long L(int p) => (long)(uint)I(p) << 32 | (uint)I(p + 4);
        uint movie = 1, media = 1;
        void Walk(int p, int end, string way)
        {
            while (p + 8 <= end)
            {
                long l = (uint)I(p);
                string id = System.Text.Encoding.ASCII.GetString(b, p + 4, 4);
                int head = 8;
                if (l == 1) { l = L(p + 8); head = 16; }
                if (l < 8) return;
                int d = p + head;
                if (id is "moov" or "trak" or "mdia" or "minf" or "stbl" or "edts") Walk(d, (int)(p + l), way + id + "/");
                if (id == "mvhd") { movie = (uint)I(d + 12); Console.WriteLine($"film {I(d + 16) / (double)movie:0.0000} s"); }
                if (id == "mdhd") { media = (uint)I(d + 12); Console.WriteLine($" track clock {media}, {I(d + 16) / (double)media:0.0000} s"); }
                if (id == "hdlr") Console.WriteLine("  " + System.Text.Encoding.ASCII.GetString(b, d + 8, 4));
                if (id == "elst") for (int i = 0; i < I(d + 4); i++) Console.WriteLine(b[d] == 1 ? $"  edit: {L(d + 8 + i * 20) / (double)movie:0.0000} s from {L(d + 16 + i * 20)}" : $"  edit: {I(d + 8 + i * 12) / (double)movie:0.0000} s from {I(d + 12 + i * 12)}");
                if (id == "stts") Console.WriteLine("  steps " + string.Join(", ", Enumerable.Range(0, Math.Min(4, I(d + 4))).Select(i => $"{I(d + 8 + i * 8)} x {I(d + 12 + i * 8)}")) + $" ({I(d + 4)})");
                if (id == "ctts") Console.WriteLine("  shown later by " + string.Join(", ", Enumerable.Range(0, Math.Min(8, I(d + 4))).Select(i => $"{I(d + 8 + i * 8)} x {I(d + 12 + i * 8)}")));
                if (id == "stsd") Console.WriteLine("  " + System.Text.Encoding.ASCII.GetString(b, d + 12, 4));
                p += (int)l;
            }
        }
        Walk(0, b.Length, "");
        Console.WriteLine($" {b.Length / 1048576.0:0.0} MB");
    }
}

using System.IO.Compression;

/// <summary>One piece of a take in the film. The frame `Anchor` of the take is on screen at second `Beat`.</summary>
public sealed class Cut
{
    public double From, Beat, Speed = 1;
    public string Take;
    public int Anchor;
    public double Loud = 1;
    /// <summary>Hold: the take stands still from this film second on.</summary>
    public double Hold = double.MaxValue;
    /// <summary>Screen pixels per game pixel for a take filmed at three, and the middle of the part shown, in game pixels. For menus.</summary>
    public int Zoom = 3, X = 320, Y = 180;
    public int Frame(double t) => Anchor + (int)Math.Round((Math.Min(t, Hold) - Beat) * Film.Rate * Speed);
}

/// <summary>Puts cuts and drawings together, writes the film for the encoder, a contact sheet and the flash report.</summary>
public sealed class Film
{
    public const int Rate = 60, Hz = 48000;
    public double Length;
    public readonly List<Cut> Cuts = [];
    /// <summary>Drawings over the picture: from, to, and what to draw given the seconds since from.</summary>
    public readonly List<(double from, double to, Action<Picture, double> draw)> Drawings = [];
    /// <summary>Seconds on which the picture jumps a little, and by how many game pixels.</summary>
    public readonly List<(double at, int pixels)> Punches = [];
    public float SongGain = 1.13f;
    /// <summary>How loud the game is under the song, by time.</summary>
    public Func<double, double> GameLoudness = _ => .3;

    public Cut Add(double from, string take, int anchor, double beat, double speed = 1, double loud = 1)
    {
        var c = new Cut { From = from, Take = take, Anchor = anchor, Beat = beat, Speed = speed, Loud = loud };
        Cuts.Add(c);
        return c;
    }

    public void Draw(double from, double to, Action<Picture, double> what) => Drawings.Add((from, to, what));
    private Cut At(double t) => Cuts.LastOrDefault(c => c.From <= t + 1e-6);

    public Picture Render(int frame)
    {
        double t = frame / (double)Rate;
        var p = new Picture(Take.W, Take.H);
        Cut c = At(t);
        if (c?.Take != null) { Take.Get(c.Take).Read(c.Frame(t), p); if (c.Zoom != 3) p = Closer(p, c); } else p.Fill(0, 0, p.W, p.H, 0x0B1418);
        foreach (var (at, pixels) in Punches)
        {
            int since = frame - (int)Math.Round(at * Rate);
            if (since < 0 || since >= 8) continue;
            int by = pixels * (8 - since) / 8 * 3 * (since / 2 % 2 == 0 ? 1 : -1);
            if (by != 0) Shift(p, by);
        }
        foreach (var d in Drawings) if (t >= d.from - 1e-6 && t < d.to - 1e-6) d.draw(p, t - d.from);
        return p;
    }

    private static Picture Closer(Picture from, Cut c)
    {
        var p = new Picture(from.W, from.H);
        int left = Math.Clamp(c.X - 960 / c.Zoom, 0, 640 - (1920 + c.Zoom - 1) / c.Zoom), top = Math.Clamp(c.Y - 540 / c.Zoom, 0, 360 - (1080 + c.Zoom - 1) / c.Zoom);
        for (int y = 0; y < p.H; y++) for (int x = 0, o = y * p.W * 4; x < p.W; x++, o += 4) Buffer.BlockCopy(from.Px, (((top + y / c.Zoom) * 3 + 1) * from.W + (left + x / c.Zoom) * 3 + 1) * 4, p.Px, o, 4);
        return p;
    }

    private static void Shift(Picture p, int dy)
    {
        var copy = (byte[])p.Px.Clone();
        for (int y = 0; y < p.H; y++) Buffer.BlockCopy(copy, Math.Clamp(y + dy, 0, p.H - 1) * p.W * 4, p.Px, y * p.W * 4, p.W * 4);
    }

    public void Make(string name, string song, double from = 0, double to = double.MaxValue)
    {
        Cuts.Sort((a, b) => a.From.CompareTo(b.From));
        string folder = Program.Root + "Logs/trailer/";
        int first = (int)(from * Rate), last = (int)Math.Round(Math.Min(to, Length) * Rate);
        foreach (string need in Cuts.Where(c => c.Take != null).Select(c => c.Take).Distinct()) if (!Take.Exists(need)) throw new Exception("missing take " + need);
        for (int i = 0; i < Cuts.Count; i++)
        {
            Cut c = Cuts[i];
            if (c.Take == null) continue;
            double end = i + 1 < Cuts.Count ? Cuts[i + 1].From : Length;
            int a = c.Frame(c.From), b = c.Frame(end), n = Take.Get(c.Take).Count;
            if (a < 0 || b > n + 1) Console.WriteLine($"  {c.From:0.00} {c.Take}: frames {a}..{b} of {n}, the picture stands still there");
        }
        Beats(Path.Combine(Path.GetDirectoryName(song), "beats.txt"));
        var small = new Picture[last];
        var flash = new Flashes();
        var gate = new object();
        using (var w = new BinaryWriter(File.Create(folder + name + ".film")))
        {
            w.Write(Take.W); w.Write(Take.H);
            const int batch = 48;
            for (int start = first; start < last; start += batch)
            {
                int n = Math.Min(batch, last - start);
                var packed = new byte[n][];
                var light = new float[n][];
                Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = 10 }, i =>
                {
                    Picture p = Render(start + i);
                    light[i] = Flashes.Light(p);
                    if ((start + i) % Rate == Rate / 2) small[start + i] = p.Shrink(5);
                    packed[i] = Pack(p);
                });
                for (int i = 0; i < n; i++) { w.Write(packed[i].Length); w.Write(packed[i]); flash.Add(start + i, light[i]); }
            }
        }
        Mix(folder + name + ".wav", song, first / (double)Rate, last / (double)Rate);
        Sheet(folder + name + "_sheet.png", small);
        flash.Report();
        Console.WriteLine($"{last - first} frames, {Cuts.Count} cuts, {new FileInfo(folder + name + ".film").Length / 1048576} MB");
    }

    /// <summary>How far each cut, or the hit it leads to, is from a beat or half beat of the song.</summary>
    private void Beats(string file)
    {
        if (!File.Exists(file)) return;
        double[] whole = [.. File.ReadAllLines(file).Select(l => l.Split(' ')).Where(p => p.Length > 1).Select(p => double.Parse(p[0], System.Globalization.CultureInfo.InvariantCulture))];
        double[] grid = [.. whole, .. whole.Zip(whole.Skip(1), (a, b) => (a + b) / 2)];
        double Off(double t) => grid.Min(g => Math.Abs(g - t));
        var off = Cuts.Where(c => c.From > .1).Select(c => (c, by: Math.Min(Off(c.From), c.Beat > c.From ? Off(c.Beat) : 9))).ToArray();
        Console.WriteLine($"beats: {off.Count(o => o.by <= .035)} of {off.Length} cuts or their hits within 35 ms; the others: " + string.Join(", ", off.Where(o => o.by > .035).Select(o => $"{o.c.From:0.00} {o.c.Take} by {o.by * 1000:0} ms")));
    }

    private static byte[] Pack(Picture p)
    {
        var rgb = new byte[p.W * p.H * 3];
        for (int y = 0, o = 0; y < p.H; y++) for (int x = 0, i = (p.H - 1 - y) * p.W * 4; x < p.W; x++, i += 4) { rgb[o++] = p.Px[i]; rgb[o++] = p.Px[i + 1]; rgb[o++] = p.Px[i + 2]; }
        var m = new MemoryStream();
        using (var z = new DeflateStream(m, CompressionLevel.Fastest, true)) z.Write(rgb);
        return m.ToArray();
    }

    private void Mix(string to, string song, double from, double until)
    {
        (float[] music, int rate) = Wav.Read(song);
        if (rate != Hz) throw new Exception("song is not 48 kHz");
        var mix = new float[(int)(Length * Hz) * 2];
        for (int i = 0; i < mix.Length && i < music.Length; i++) mix[i] = music[i] * SongGain;
        var alone = (float[])mix.Clone();
        for (int k = 0; k < Cuts.Count; k++)
        {
            Cut c = Cuts[k];
            if (c.Take == null || c.Loud <= 0) continue;
            Take take = Take.Get(c.Take);
            double end = k + 1 < Cuts.Count ? Cuts[k + 1].From : Length;
            int a = (int)(c.From * Hz), b = (int)(end * Hz);
            for (int i = a; i < b && i * 2 + 1 < mix.Length; i++)
            {
                double t = i / (double)Hz;
                if (t >= c.Hold) break;
                double source = (c.Anchor / (double)Rate + (t - c.Beat) * c.Speed) * take.Rate;
                int s = (int)Math.Floor(source);
                if (s < 0 || s * 2 + 3 >= take.Sound.Length) continue;
                float f = (float)(source - s), edge = Math.Min(1f, Math.Min(i - a, b - i) / (Hz * .012f));
                float loud = (float)(GameLoudness(t) * c.Loud) * edge;
                mix[i * 2] += loud * (take.Sound[s * 2] * (1 - f) + take.Sound[s * 2 + 2] * f);
                mix[i * 2 + 1] += loud * (take.Sound[s * 2 + 1] * (1 - f) + take.Sound[s * 2 + 3] * f);
            }
        }
        var game = new float[mix.Length];
        for (int i = 0; i < mix.Length; i++) game[i] = mix[i] - alone[i];
        // Look-ahead limiter: nothing is cut off, the song is pushed down only where both together are too loud.
        const float top = .84f;   // -1.5 dB, room for the encoder
        const int ahead = 240;
        var gain = new float[mix.Length / 2];
        for (int i = 0; i < gain.Length; i++) gain[i] = Math.Min(1f, top / Math.Max(top, Math.Max(Math.Abs(mix[i * 2]), Math.Abs(mix[i * 2 + 1]))));
        float now = 1f, least = 1f;
        for (int i = 0; i < gain.Length; i++)
        {
            float want = 1f;
            for (int j = i; j < Math.Min(gain.Length, i + ahead); j += 1) want = Math.Min(want, gain[j]);
            now = want < now ? Math.Max(want, now - (now - want) * .05f - .0005f) : Math.Min(want, now + .00004f);
            now = Math.Min(now, gain[i]);
            least = Math.Min(least, now);
            mix[i * 2] *= now; mix[i * 2 + 1] *= now;
        }
        int x = (int)(from * Hz) * 2, y = Math.Min(mix.Length, (int)(until * Hz) * 2);
        Wav.Write(to, mix[x..y], Hz);
        Loudness.Report(alone, game, mix);
        Console.WriteLine($"sound {(y - x) / 2 / (double)Hz:0.000} s, peak {mix.Max(Math.Abs):0.000}, limiter at most {20 * Math.Log10(least):0.0} dB");
    }

    private static void Sheet(string to, Picture[] small)
    {
        var body = new Type("font_body");
        var all = small.Select((p, i) => (p, i)).Where(e => e.p != null).ToArray();
        const int columns = 8;
        int w = all[0].p.W, h = all[0].p.H + 16;
        var sheet = new Picture(w * columns, h * ((all.Length + columns - 1) / columns));
        sheet.Fill(0, 0, sheet.W, sheet.H, 0x0B1418);
        for (int k = 0; k < all.Length; k++)
        {
            int x = k % columns * w, y = k / columns * h;
            sheet.Draw(all[k].p, 0, 0, w, h - 16, x, y, 1);
            body.Write(sheet, $"{all[k].i / (double)Rate:0.0} s", x + 3, y + h - 15, 1, 0xFFE9C4, 0);
        }
        sheet.Save(to);
    }
}

/// <summary>
/// Counts flashes like the web guidelines (WCAG 2.3.1) and Harding do: two opposing changes of relative luminance of at least a tenth, the darker below 0.8,
/// over a quarter of the picture at once. Measured on 32 by 18 fields. More than three in any second is too many.
/// </summary>
public sealed class Flashes
{
    private const int X = 32, Y = 18;
    private float[] extreme;
    private int[] way;
    private readonly Queue<(int frame, float[] light)> recent = new();
    private readonly List<int> turns = [];
    private float[] hold;

    private static readonly float[] Line = [.. Enumerable.Range(0, 256).Select(v => v / 255f <= .03928f ? v / 255f / 12.92f : MathF.Pow((v / 255f + .055f) / 1.055f, 2.4f))];
    public static float[] Light(Picture p)
    {
        var l = new float[X * Y];
        int w = p.W / X, h = p.H / Y;
        for (int f = 0; f < l.Length; f++)
        {
            float sum = 0; int n = 0;
            for (int y = f / X * h; y < (f / X + 1) * h; y += 6) for (int x = f % X * w; x < (f % X + 1) * w; x += 6) { int o = (y * p.W + x) * 4; sum += .2126f * Line[p.Px[o]] + .7152f * Line[p.Px[o + 1]] + .0722f * Line[p.Px[o + 2]]; n++; }
            l[f] = sum / n;
        }
        return l;
    }

    private readonly List<(int frame, int up, int down)> changes = [];
    public void Add(int frame, float[] l)
    {
        if (extreme == null) { extreme = (float[])l.Clone(); way = new int[l.Length]; hold = (float[])l.Clone(); return; }
        int up = 0, down = 0;
        for (int i = 0; i < l.Length; i++)
        {
            // Follow each field to its turning points; a change counts when it has gone a tenth away from the last one.
            if (way[i] >= 0 && l[i] > extreme[i] || way[i] <= 0 && l[i] < extreme[i]) { if (way[i] != 0) extreme[i] = l[i]; }
            float d = l[i] - extreme[i];
            if (Math.Abs(d) < .1f || Math.Min(l[i], extreme[i]) >= .8f) continue;
            if (d > 0) up++; else down++;
            way[i] = Math.Sign(d);
            extreme[i] = l[i];
        }
        if (up > 0 || down > 0) changes.Add((frame, up, down));
    }

    public void Report()
    {
        // Fields do not all turn on the same frame: what turns within 4 frames counts together.
        var big = new List<(int frame, int sign)>();
        for (int i = 0; i < changes.Count; i++)
        {
            int f = changes[i].frame, up = 0, down = 0;
            for (int j = i; j < changes.Count && changes[j].frame < f + 4; j++) { up += changes[j].up; down += changes[j].down; }
            int sign = up >= X * Y / 4 ? 1 : down >= X * Y / 4 ? -1 : 0;
            if (sign != 0 && (big.Count == 0 || big[^1].sign != sign)) big.Add((f, sign));
        }
        double worst = 0; int when = 0;
        var bad = new List<int>();
        for (int i = 0; i < big.Count; i++)
        {
            int n = 0;
            for (int j = i; j < big.Count && big[j].frame < big[i].frame + 60; j++) n++;
            if (n / 2 > worst) { worst = n / 2; when = big[i].frame; }
            if (n / 2 > 3) bad.Add(big[i].frame);
        }
        Console.WriteLine($"flashes: {big.Count / 2} in all, at most {worst} within one second (at {when / 60.0:0.00} s)" + (bad.Count > 0 ? "; TOO MANY at " + string.Join(" ", bad.Select(f => (f / 60.0).ToString("0.0"))) : ""));
    }
}

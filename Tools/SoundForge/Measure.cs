using System.Numerics;
using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Nobody who builds these songs can hear them, so they are measured. measure [prefix] prints a line per song; bars [id] its loudness bar by bar; mask compares the glint of the owl's blade and the breath before it with his songs.
/// </summary>
public static class Measure
{
    static float[][] Load(string dir, string id) => Wav.Read(Path.Combine(dir, id + ".wav"));
    static float[] Mono(float[][] c) { var o = new float[c[0].Length]; foreach (var x in c) for (int i = 0; i < o.Length; i++) o[i] += x[i] / c.Length; return o; }
    /// <summary>Power in a band, in dB, for windows of the given length.</summary>
    public static double[] Band(float[] x, double lo, double hi, double win)
    {
        var a = Biquad.HighPass(lo); var b = Biquad.HighPass(lo); var c = Biquad.LowPass(hi); var d = Biquad.LowPass(hi); int w = (int)(win * SR); var o = new double[Math.Max(1, x.Length / w)]; double s = 0; int n = 0;
        for (int i = 0; i < x.Length && n < o.Length; i++) { double y = d.P(c.P(b.P(a.P(x[i])))); s += y * y; if ((i + 1) % w == 0) { o[n++] = 10 * Math.Log10(s / w + 1e-12); s = 0; } } if (n == 0) o[0] = 10 * Math.Log10(s / x.Length + 1e-12); return o;
    }
    static double Pct(double[] v, double p) { var s = v.Order().ToArray(); return s[(int)Math.Min(s.Length - 1, p * s.Length)]; }
    /// <summary>Loudness of slices of a song, in LUFS.</summary>
    static double[] Slices(float[][] c, double sec, double hop)
    {
        int w = (int)(sec * SR), h = (int)(hop * SR), n = c[0].Length; var o = new List<double>(); for (int p = 0; p + w <= n; p += h) o.Add(Loudness(c.Select(x => x[p..(p + w)]).ToArray())); return o.ToArray();
    }
    public static void Songs(string dir, string filter)
    {
        Console.WriteLine("LUFS over 3 s: p95 and p10, and the distance between them (range). mud = 200-400 Hz, harsh = 3-5 kHz, air = above 8 kHz: dB against the band 500-2000 Hz. TP = true peak. crest = median of peak over RMS in 100 ms. side = stereo width");
        Console.WriteLine("song                    sec   LUFS   p95   p10  range   mud  harsh   air     TP  crest  side  hits/s");
        foreach (var f in Directory.GetFiles(dir, "*.wav").Where(f => Path.GetFileName(f).StartsWith(filter)).Order())
        {
            var c = Wav.Read(f); var m = Mono(c); var st = Slices(c, 3, 1); double lo = Pct(st, 0.1), hi = Pct(st, 0.95); double B(double a, double b) => 10 * Math.Log10(Band(m, a, b, 1).Average(v => Math.Pow(10, v / 10))); double body = B(500, 2000);
            double tp = c.Max(x => Desk.Between(x, true).Max()); double side = 0, mid = 1e-12; if (c.Length > 1) for (int i = 0; i < m.Length; i++) { double s = (c[0][i] - c[1][i]) / 2; side += s * s; mid += m[i] * m[i]; }
            var crest = new List<double>(); int w = SR / 10; for (int p = 0; p + w <= m.Length; p += w) { double pk = 0, sq = 1e-12; for (int i = p; i < p + w; i++) { pk = Math.Max(pk, Math.Abs(m[i])); sq += m[i] * m[i] / w; } crest.Add(20 * Math.Log10(pk + 1e-9) - 10 * Math.Log10(sq)); }
            Console.WriteLine($"{Path.GetFileNameWithoutExtension(f),-22}{m.Length / (double)SR,5:F0} {Loudness(c),6:F1} {hi,5:F1} {lo,5:F1} {hi - lo,6:F1} {B(200, 400) - body,5:F1} {B(3000, 5000) - body,6:F1} {B(8000, 15000) - body,5:F1} {ToDb(tp),6:F2} {Pct(crest.ToArray(), 0.5),6:F1} {10 * Math.Log10(side / mid + 1e-9),5:F1} {Hits(m),7:F1}");
        }
    }
    static double Hits(float[] x)
    {
        const int w = 320; double prev = -90; int n = 0, last = -99; var hp = Biquad.HighPass(1500); double s = 0; for (int i = 0; i < x.Length; i++) { double y = hp.P(x[i]); s += y * y; if ((i + 1) % w != 0) continue; double e = 10 * Math.Log10(s / w + 1e-7); s = 0; if (e - prev > 5 && i / w - last > 5) { n++; last = i / w; } prev = Math.Max(e, prev - 1.5); } return n / (x.Length / (double)SR);
    }
    /// <summary>Loudness of every bar, so that sections can be seen.</summary>
    public static void Bars(string dir, string id, double bpm)
    { var c = Load(dir, id); double bar = 240 / bpm; int n = (int)Math.Round(c[0].Length / (bar * SR)); Console.WriteLine(id); for (int b = 0; b < n; b++) { int p = (int)(b * bar * SR), q = Math.Min(c[0].Length, (int)((b + 1) * bar * SR)); Console.Write($"{Loudness(c.Select(x => x[p..q]).ToArray()),6:F1}{(b % 4 == 3 ? " |" : "")}{(b % 16 == 15 ? "\n" : "")}"); } Console.WriteLine(); }

    static readonly double[] Edges = { 50, 120, 250, 500, 1000, 2000, 2700, 3300, 4500, 5600, 6400, 9000, 14000 };
    /// <summary>
    /// How far a sound stands above a song, band by band. The song plays at its game volume (0.6 times the duck), the sound at its own. Compared with the 95th percentile of the song's 50 ms windows: the worst moment but one in twenty.
    /// </summary>
    public static void Mask(string music, string sfx, string id, double volume, double duck, string filter)
    {
        var s = Mono(Load(sfx, id)); Console.WriteLine($"{id} at {volume:F2} over music at 0.60 x {duck:F2}: dB above the song, per band (loudest 50 ms of the sound, p95 of the song)"); Console.WriteLine("song                 " + string.Join("", Edges.Zip(Edges.Skip(1), (a, b) => $"{(b >= 1000 ? $"{b / 1000:0.#}k" : $"{b}"),7}")) + "    best  bands>6");
        var mine = Edges.Zip(Edges.Skip(1), (a, b) => Band(s, a, b, 0.05).Max() + ToDb(volume)).ToArray(); Console.WriteLine($"{"  (level)",-21}" + string.Join("", mine.Select(v => $"{v,7:F1}")));
        foreach (var f in Directory.GetFiles(music, "*.wav").Where(f => Path.GetFileName(f).StartsWith(filter)).Order())
        { var m = Mono(Wav.Read(f)); var d = Edges.Zip(Edges.Skip(1), (a, b) => (a, b)).Select((e, i) => mine[i] - (Pct(Band(m, e.a, e.b, 0.05), 0.95) + ToDb(0.6 * duck))).ToArray(); Console.WriteLine($"{Path.GetFileNameWithoutExtension(f),-21}" + string.Join("", d.Select(v => $"{v,7:F1}")) + $" {d.Max(),7:F1} {d.Count(v => v > 6),6}"); }
        // the other sounds of a fight, at their loudest
        foreach (string other in new[] { "sfx.hit.light_1", "sfx.hit.heavy_1", "sfx.player.swing_light_1", "sfx.player.swing_heavy_1", "sfx.player.hurt_1" }) if (File.Exists(Path.Combine(sfx, other + ".wav"))) { var m = Mono(Load(sfx, other)); var d = Edges.Zip(Edges.Skip(1), (a, b) => (a, b)).Select((e, i) => mine[i] - (Band(m, e.a, e.b, 0.05).Max() + ToDb(0.9))).ToArray(); Console.WriteLine($"{other,-21}"[..21] + string.Join("", d.Select(v => $"{v,7:F1}"))); }
    }

    // ---------- can the tune be found again in the finished song? ----------
    /// <summary>For every note of a tune: how loud its pitch (with its octave) is among all semitones of the range where tunes lie. First place means the ear can follow it.</summary>
    public static (int first, int third, int all) Tune(float[] m, double bpm, int bar, string[] tune, int up)
    {
        int first = 0, third = 0, all = 0; for (int b = 0; b < tune.Length; b++) foreach (var tok in tune[b].Split(' '))
        {
            var p = tok.Split(':'); int k = 0; while (k < p[2].Length && char.IsDigit(p[2][k])) k++; double len = double.Parse(p[2][..k]), t = ((bar + b) * 16 + double.Parse(p[0])) * 15 / bpm + 0.05; if (len < 3) continue; int note = Track.Midi(p[1]) + up, n = (int)(Math.Min(0.5, len * 15 / bpm - 0.06) * SR), at = (int)(t * SR); if (at + n > m.Length) continue;
            double Power(double midi) { double w = 2 * Math.PI * Hz(midi) / SR, a = 0, c = 0; for (int i = 0; i < n; i++) { double v = m[at + i] * (0.5 - 0.5 * Math.Cos(2 * Math.PI * i / n)); a += v * Math.Cos(w * i); c += v * Math.Sin(w * i); } return a * a + c * c; }
            double mine = Best(note); int above = Enumerable.Range(64, 24).Count(x => Math.Abs(x - note) > 1 && Best(x) > mine); all++; if (above == 0) first++; if (above < 3) third++;
            double Best(int x) => new[] { -0.3, 0, 0.3 }.Max(d => Power(x + d) + Power(x + 12 + d) * 0.7);
        }
        return (first, third, all);
    }
}

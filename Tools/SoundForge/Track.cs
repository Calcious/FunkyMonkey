using static SoundForge.Dsp;
namespace SoundForge;

public struct Note
{
    public double T, Dur, Vel; public double[] Midi; public string F; public int Bar; public double Step;
    public bool Is(char c) => F.Contains(c);
}

/// <summary>
/// Sequencer and mixer. Parts write into circular buses, so every tail wraps to the start of the loop.
/// Pattern text: "step:NOTE+NOTE:length-in-16ths+flags", e.g. "0:E1:3! 3:E2:1p".
/// Flags: ! accent, g ghost, p pop, m palm mute, v vibrato, f fall, ~ deliberate non-scale tone.
/// </summary>
public sealed class Track
{
    public readonly string Id; public readonly double Bpm, Swing; public readonly int Bars, N; public readonly bool Loop; public readonly Random R;
    public readonly float[] L, Rt; readonly Dictionary<string, float[][]> buses = new(); readonly float[] send;
    public string Scale = "C D E F G A B"; public int NotesTotal, NotesOut;
    public Track(string id, double bpm, int bars, double swing, bool loop, int seed, double tail = 0, Func<double, double> warp = null)
    {
        Id = id; Bpm = bpm; Bars = bars; Swing = swing; Loop = loop; R = new Random(seed); this.warp = warp;
        N = (int)Math.Round(((warp?.Invoke(bars * 16) ?? bars * 240 / bpm) + tail) * SR); L = new float[N]; Rt = new float[N]; send = new float[N];
    }
    /// <summary>Optional tempo curve: seconds for a position in sixteenths. Null keeps a steady beat.</summary>
    readonly Func<double, double> warp;
    /// <summary>1 = players drift as written; 0 = exact, for a chord that has to land on a picture.</summary>
    public double Human = 1;
    public double Step16 => 15 / Bpm;
    public double T(int bar, double step)
    {
        if (warp != null) return warp(bar * 16 + step);
        double s = bar * 16 + step, fl = Math.Floor(s); bool odd = ((long)fl & 1) == 1;
        return (s + (odd ? Swing * (1 - (s - fl)) : Swing * (s - fl))) * Step16;
    }
    public float[][] Bus(string n) { if (!buses.TryGetValue(n, out var b)) buses[n] = b = new[] { new float[N], new float[N] }; return b; }
    public void Add(string bus, float[] s, double t, double gain = 1, double pan = 0)
    {
        var b = Bus(bus); double a = (pan + 1) * Math.PI / 4; float gl = (float)(Math.Cos(a) * gain), gr = (float)(Math.Sin(a) * gain); int p = (int)Math.Round(t * SR);
        for (int i = 0; i < s.Length; i++)
        {
            int k = p + i; if (Loop) k = ((k % N) + N) % N; else if (k < 0 || k >= N) continue;
            b[0][k] += s[i] * gl; b[1][k] += s[i] * gr;
        }
    }
    static readonly Dictionary<char, int> Pc = new() { ['C'] = 0, ['D'] = 2, ['E'] = 4, ['F'] = 5, ['G'] = 7, ['A'] = 9, ['B'] = 11 };
    public static int Midi(string s)
    {
        int p = Pc[s[0]], i = 1; if (s.Length > i && s[i] == '#') { p++; i++; } else if (s.Length > i && s[i] == 'b') { p--; i++; }
        return p + (i < s.Length ? (int.Parse(s[i..]) + 1) * 12 : 60);
    }
    public static HashSet<int> Pcs(string scale) => scale.Split(' ').Select(x => ((Midi(x) % 12) + 12) % 12).ToHashSet();

    /// <summary>Parses a pattern, humanizes it and hands each note to an instrument.</summary>
    public void Play(int bar, string pat, Action<Note> play, double vel = 0.8, double jitterMs = 4, double lateMs = 0, int transpose = 0)
    {
        var sc = Pcs(Scale);
        foreach (var tok in pat.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var p = tok.Split(':'); double step = double.Parse(p[0]); int k = 0; while (k < p[2].Length && (char.IsDigit(p[2][k]) || p[2][k] == '.')) k++;
            double len = double.Parse(p[2][..k]); string fl = p[2][k..]; var m = p[1].Split('+').Select(x => (double)(Midi(x) + transpose)).ToArray();
            if (!fl.Contains('~')) foreach (var x in m) { NotesTotal++; if (!sc.Contains((int)x % 12)) NotesOut++; }
            double t = T(bar, step), v = vel * (fl.Contains('!') ? 1.22 : fl.Contains('g') ? 0.5 : 1) * (1 + R.Gauss() * 0.06);
            play(new Note { T = t + (Clamp(R.Gauss(), -2, 2) * jitterMs + lateMs) * Human / 1000, Dur = Math.Max(0.03, T(bar, step + len) - t - 0.012), Vel = Clamp(v, 0.05, 1), Midi = m, F = fl, Bar = bar, Step = step });
        }
    }
    /// <summary>Drum line, 16 characters a bar: X accent, x normal, o soft, g ghost.</summary>
    public void Drum(int bar, string pat, Func<double, bool, float[]> hit, string bus = "drums", double gain = 1, double pan = 0, double jitterMs = 1.5, double lateMs = 0)
    {
        pat = pat.Replace("|", "");
        for (int i = 0; i < pat.Length; i++)
        {
            double v = pat[i] switch { 'X' => 1, 'x' => 0.8, 'o' => 0.55, 'g' => 0.3, _ => 0 }; if (v == 0) continue;
            v = Clamp(v * (1 + R.Gauss() * 0.06), 0, 1); Add(bus, hit(v, pat[i] == 'g'), T(bar, i) + (Clamp(R.Gauss(), -2, 2) * jitterMs + lateMs) * Human / 1000, gain, pan);
        }
    }
    public void Fx(string bus, Func<Func<double, double>> make) { var b = Bus(bus); for (int c = 0; c < 2; c++) Run(b[c], Loop, make()); }

    /// <summary>Balances a bus by measured loudness (dB relative to the mix reference) and sends it to the room.</summary>
    public void Mix(string bus, double db, double room = 0)
    {
        var b = Bus(bus); double g = Db(-20 + db - Loudness(b));
        for (int i = 0; i < N; i++) { L[i] += (float)(b[0][i] * g); Rt[i] += (float)(b[1][i] * g); send[i] += (float)((b[0][i] + b[1][i]) * 0.5 * g * room); }
    }
    public void Finish(double lufs, double size = 0.78, double damp = 0.35, double wet = 1, double glue = 2.2)
    {
        var rv = new Reverb(size, damp, 14); if (Loop) foreach (var s in send) rv.P(s);
        for (int i = 0; i < N; i++) { var (a, b) = rv.P(send[i]); L[i] += (float)(a * wet * 4); Rt[i] += (float)(b * wet * 4); }
        foreach (var c in new[] { L, Rt }) Run(c, Loop, Biquad.HighShelf(4500, 3).P); // air
        Master.Finish(L, Rt, Loop, lufs, glue: glue);
        if (!Loop) { int f = SR / 5; for (int i = 0; i < f; i++) { L[N - 1 - i] *= i / (float)f; Rt[N - 1 - i] *= i / (float)f; } }
    }
}

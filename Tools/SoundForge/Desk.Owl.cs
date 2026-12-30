using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// The mixing desk for the owl's songs. Unlike <see cref="Track.Mix"/> it can ride a fader through the song, has two rooms (a small one for drums and amps, a hall for everything lonely), makes space for the lead,
/// and finishes with little compression, so that a quiet verse stays quiet. It also keeps a gap open at 3 kHz: that is where the glint of his blade lives.
/// </summary>
public sealed class Desk
{
    /// <summary>The note of the glint (F sharp, 7th octave). Every track is thinned out around it, and around its octave.</summary>
    public const double GlintHz = 2960;
    readonly Track t; readonly float[] small, big;
    /// <summary>What the last filter adds at 4.3 kHz and above 6.5 kHz, in dB. A band with bright machines wants less than one with dark amplifiers.</summary>
    public double Bite = 2, Shelf = 2.5;
    public Desk(Track t) { this.t = t; small = new float[t.N]; big = new float[t.N]; }

    /// <summary>Fader curve: points of (bar, dB), straight lines between them. In a loop the last point leads back to the first.</summary>
    float[] Curve((double bar, double db)[] p)
    {
        var g = new float[t.N]; if (p == null || p.Length == 0) { Array.Fill(g, 1f); return g; }
        for (int i = 0; i < t.N; i += 32)
        {
            double x = i * (double)t.Bars / t.N; int k = Array.FindLastIndex(p, q => q.bar <= x); var a = k < 0 ? p[^1] : p[k]; var b = k + 1 < p.Length ? p[k + 1] : p[0]; double from = k < 0 ? a.bar - t.Bars : a.bar, to = k + 1 < p.Length ? b.bar : b.bar + t.Bars; if (!t.Loop && k + 1 >= p.Length) b = a;
            float v = (float)Db(Lerp(a.db, b.db, to > from ? (x - from) / (to - from) : 0)); for (int j = i; j < Math.Min(t.N, i + 32); j++) g[j] = v;
        }
        return g;
    }
    public void Eq(string bus, params (double hz, double q, double db)[] peaks) { foreach (var (hz, q, db) in peaks) t.Fx(bus, () => Biquad.Peak(hz, q, db).P); }
    public void Cut(string bus, double low, double high = 0) { if (low > 0) t.Fx(bus, () => Biquad.HighPass(low).P); if (high > 0) t.Fx(bus, () => Biquad.LowPass(high).P); }

    /// <summary>Puts a part into the mix: level against the reference, how much of it reaches the small room and the hall, and the ride of its fader.</summary>
    public void Put(string bus, double db, double room = 0, double hall = 0, params (double bar, double db)[] ride)
    {
        var b = t.Bus(bus); double g = Db(-20 + db - Loudness(b)); var c = Curve(ride);
        for (int i = 0; i < t.N; i++) { double l = b[0][i] * g * c[i], r = b[1][i] * g * c[i], m = (l + r) * 0.5; t.L[i] += (float)l; t.Rt[i] += (float)r; small[i] += (float)(m * room); big[i] += (float)(m * hall); }
    }
    /// <summary>Somebody sings, the others lean back: lowers the named parts while the lead plays.</summary>
    public void Lean(string lead, double db, params string[] names)
    {
        var b = t.Bus(lead); double e = 0, max = 1e-9; var g = new float[t.N]; for (int pass = 0; pass < 2; pass++) for (int i = 0; i < t.N; i++) { double v = Math.Abs(b[0][i]) + Math.Abs(b[1][i]); e += (v - e) * (v > e ? 0.002 : 0.00012); g[i] = (float)e; max = Math.Max(max, e); }
        for (int i = 0; i < t.N; i++) g[i] = (float)Db(-db * Math.Min(1, g[i] / max * 2.5)); foreach (string n in names) { var o = t.Bus(n); for (int i = 0; i < t.N; i++) { o[0][i] *= g[i]; o[1][i] *= g[i]; } }
    }
    /// <summary>The kick pushes the bass aside for a moment.</summary>
    public void Pump(double depth, params string[] names)
    {
        var k = t.Bus("kick")[0]; double max = k.Max(v => Math.Abs(v)) + 1e-9, e = 0; var g = new float[t.N]; for (int pass = 0; pass < 2; pass++) for (int i = 0; i < t.N; i++) { double v = Math.Min(1, Math.Abs(k[i]) / max * 1.3); e += (v - e) * (v > e ? 0.02 : 0.0004); g[i] = (float)(1 - depth * e); }
        foreach (string n in names) { var b = t.Bus(n); for (int i = 0; i < t.N; i++) { b[0][i] *= g[i]; b[1][i] *= g[i]; } }
    }
    /// <summary>Hall time in seconds, its brightness, how much comes back, and a last ride over the whole song.</summary>
    public void Finish(double loud, double seconds, double damp, double wet, double glue = 1.35, params (double bar, double db)[] ride)
    {
        var room = new Hall(0.55, 0.42, 0.35, 4, 0.9, 170); var hall = new Hall(seconds, 1.15, damp, 24, 0.35, 230); if (t.Loop) for (int i = 0; i < t.N; i++) { room.P(small[i]); hall.P(big[i]); }
        for (int i = 0; i < t.N; i++) { var (a, b) = room.P(small[i]); var (c, d) = hall.P(big[i]); t.L[i] += (float)(a + c * wet); t.Rt[i] += (float)(b + d * wet); }
        var g = Curve(ride); for (int i = 0; i < t.N; i++) { t.L[i] *= g[i]; t.Rt[i] *= g[i]; }
        foreach (var x in new[] { t.L, t.Rt }) foreach (var f in new[] { Biquad.HighPass(30), Biquad.Peak(290, 0.9, -1.5), Biquad.Peak(GlintHz, 1.6, -3.5), Biquad.Peak(GlintHz * 2, 2, -2), Biquad.Peak(4300, 1.6, Bite), Biquad.HighShelf(6500, Shelf) }) Run(x, t.Loop, f.P);
        Glue(glue); for (int k = 0; k < 4; k++) { Master.Gain(t.L, t.Rt, Db(loud - Loudness(t.L, t.Rt))); Limit(Db(-1.6)); }
        if (!t.Loop) { int f = SR / 5; for (int i = 0; i < f; i++) { t.L[^(i + 1)] *= i / (float)f; t.Rt[^(i + 1)] *= i / (float)f; } }
    }
    void Glue(double ratio)
    {
        Master.Gain(t.L, t.Rt, Db(-16 - Loudness(t.L, t.Rt))); double env = 0, att = 1 - Math.Exp(-1 / (0.025 * SR)), rel = 1 - Math.Exp(-1 / (0.22 * SR));
        for (int pass = t.Loop ? 0 : 1; pass < 2; pass++) for (int i = 0; i < t.N; i++) { double p = (t.L[i] * t.L[i] + t.Rt[i] * t.Rt[i]) * 0.5; env += (p - env) * (p > env ? att : rel); if (pass == 0) continue; double over = 10 * Math.Log10(env + 1e-12) + 15, g = over > 0 ? Db(-over * (1 - 1 / ratio)) : 1; t.L[i] = (float)(Math.Tanh(t.L[i] * g) ); t.Rt[i] = (float)(Math.Tanh(t.Rt[i] * g)); }
    }
    /// <summary>Limiter that also looks between the samples (true peak).</summary>
    void Limit(double ceil)
    {
        int n = t.N; var p = new float[n]; foreach (var x in new[] { t.L, t.Rt }) { var q = Between(x, t.Loop); for (int i = 0; i < n; i++) p[i] = Math.Max(p[i], q[i]); }
        int look = SR * 3 / 1000; var need = new double[n]; for (int i = 0; i < n; i++) need[i] = Math.Min(1, ceil / Math.Max(1e-9, p[i])); int Idx(int i) => t.Loop ? ((i % n) + n) % n : Math.Clamp(i, 0, n - 1);
        var min = new double[n]; var dq = new LinkedList<int>(); for (int i = -look; i < n + look; i++) { while (dq.Count > 0 && need[Idx(dq.Last.Value)] >= need[Idx(i)]) dq.RemoveLast(); dq.AddLast(i); while (dq.First.Value < i - 2 * look) dq.RemoveFirst(); if (i - look >= 0 && i - look < n) min[i - look] = need[Idx(dq.First.Value)]; }
        double g = 1, c = 1 - Math.Exp(-1 / (0.09 * SR)); var sm = new double[n]; for (int pass = t.Loop ? 0 : 1; pass < 2; pass++) for (int i = 0; i < n; i++) { g = Math.Min(min[i], g + (1 - g) * c); sm[i] = g; }
        double sum = 0; for (int i = -look; i <= look; i++) sum += sm[Idx(i)]; for (int i = 0; i < n; i++) { double a = Math.Min(sum / (2 * look + 1), need[i]); sum += sm[Idx(i + look + 1)] - sm[Idx(i - look)]; t.L[i] = (float)(t.L[i] * a); t.Rt[i] = (float)(t.Rt[i] * a); }
    }
    static readonly double[][] Taps = Enumerable.Range(1, 3).Select(k => Enumerable.Range(-5, 12).Select(j => { double x = j - k / 4.0, w = 0.5 + 0.5 * Math.Cos(Math.PI * x / 6.5); return x == 0 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x) * w; }).ToArray()).ToArray();
    /// <summary>Largest value on and right after each sample, four points per sample.</summary>
    public static float[] Between(float[] x, bool loop)
    {
        int n = x.Length; var o = new float[n]; for (int i = 0; i < n; i++)
        { double m = Math.Abs(x[i]); foreach (var h in Taps) { double v = 0; for (int j = 0; j < 12; j++) { int k = i + j - 5; if (loop) k = ((k % n) + n) % n; else if (k < 0 || k >= n) continue; v += x[k] * h[j]; } m = Math.Max(m, Math.Abs(v)); } o[i] = (float)m; if (i > 0) o[i - 1] = Math.Max(o[i - 1], 0); }
        for (int i = n - 1; i > 0; i--) o[i] = Math.Max(o[i], o[i - 1]); return o;
    }
}

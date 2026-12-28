namespace SoundForge;

/// <summary>Small DSP toolbox. All processors keep state so a loop can be run twice and reach a periodic steady state.</summary>
public static class Dsp
{
    public const int SR = 32000;
    public static double Db(double db) => Math.Pow(10, db / 20);
    public static double ToDb(double v) => 20 * Math.Log10(Math.Max(v, 1e-9));
    public static double Hz(double midi) => 440 * Math.Pow(2, (midi - 69) / 12);
    public static double Clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;
    public static double Lerp(double a, double b, double t) => a + (b - a) * Clamp(t, 0, 1);

    /// <summary>Applies a stateful filter. Loops run once for warm-up so the end flows into the start without a seam.</summary>
    public static void Run(float[] x, bool loop, Func<double, double> f)
    {
        if (loop) foreach (var v in x) f(v);
        for (int i = 0; i < x.Length; i++) x[i] = (float)f(x[i]);
    }

    public static double Gauss(this Random r)
    {
        double u = 1 - r.NextDouble(), v = r.NextDouble();
        return Math.Sqrt(-2 * Math.Log(u)) * Math.Cos(2 * Math.PI * v);
    }
    public static double Bi(this Random r) => r.NextDouble() * 2 - 1;

    /// <summary>Approximate K-weighted, gated loudness in dB (blocks 20 dB below the loudest are ignored).</summary>
    public static double Loudness(params float[][] ch)
    {
        int block = SR * 4 / 10, hop = block / 2;
        int n = ch[0].Length;
        var e = new double[n + 1];
        foreach (var c in ch)
        {
            var hs = Biquad.HighShelf(1500, 4); var hp = Biquad.HighPass(38, 0.5);
            for (int i = 0; i < n; i++) { double v = hp.P(hs.P(c[i])); e[i + 1] += v * v / ch.Length; }
        }
        for (int i = 0; i < n; i++) e[i + 1] += e[i];
        if (n < block) return 10 * Math.Log10(e[n] / n + 1e-12);
        var blocks = new List<double>();
        for (int i = 0; i + block <= n; i += hop) blocks.Add((e[i + block] - e[i]) / block);
        double max = blocks.Max();
        return 10 * Math.Log10(blocks.Where(b => b >= max * 0.01).Average() + 1e-12);
    }
}

public sealed class Biquad
{
    double b0, b1, b2, a1, a2, z1, z2;
    public double P(double x) { double y = b0 * x + z1; z1 = b1 * x - a1 * y + z2; z2 = b2 * x - a2 * y; return y; }
    static Biquad Make(double b0, double b1, double b2, double a0, double a1, double a2) =>
        new() { b0 = b0 / a0, b1 = b1 / a0, b2 = b2 / a0, a1 = a1 / a0, a2 = a2 / a0 };
    static (double c, double al) W(double f, double q, double sr)
    { double w = 2 * Math.PI * Math.Min(f, sr * 0.47) / sr; return (Math.Cos(w), Math.Sin(w) / (2 * q)); }
    public static Biquad LowPass(double f, double q = 0.707, double sr = Dsp.SR)
    { var (c, al) = W(f, q, sr); return Make((1 - c) / 2, 1 - c, (1 - c) / 2, 1 + al, -2 * c, 1 - al); }
    public static Biquad HighPass(double f, double q = 0.707, double sr = Dsp.SR)
    { var (c, al) = W(f, q, sr); return Make((1 + c) / 2, -1 - c, (1 + c) / 2, 1 + al, -2 * c, 1 - al); }
    public static Biquad BandPass(double f, double q, double sr = Dsp.SR)
    { var (c, al) = W(f, q, sr); return Make(al, 0, -al, 1 + al, -2 * c, 1 - al); }
    public static Biquad Peak(double f, double q, double db, double sr = Dsp.SR)
    { var (c, al) = W(f, q, sr); double A = Math.Pow(10, db / 40); return Make(1 + al * A, -2 * c, 1 - al * A, 1 + al / A, -2 * c, 1 - al / A); }
    public static Biquad HighShelf(double f, double db, double sr = Dsp.SR)
    {
        var (c, al) = W(f, 0.707, sr); double A = Math.Pow(10, db / 40), s = 2 * Math.Sqrt(A) * al;
        return Make(A * (A + 1 + (A - 1) * c + s), -2 * A * (A - 1 + (A + 1) * c), A * (A + 1 + (A - 1) * c - s),
            A + 1 - (A - 1) * c + s, 2 * (A - 1 - (A + 1) * c), A + 1 - (A - 1) * c - s);
    }
}

/// <summary>State-variable filter that tolerates fast cutoff modulation (wah, clav and brass envelopes).</summary>
public sealed class Svf
{
    double s1, s2; public double Low, Band, High;
    public void P(double x, double f, double q)
    {
        double g = Math.Tan(Math.PI * Dsp.Clamp(f, 20, Dsp.SR * 0.45) / Dsp.SR), k = 1 / q, a = 1 / (1 + g * (g + k));
        double v3 = x - s2, v1 = a * (s1 + g * v3), v2 = s2 + g * v1;
        s1 = 2 * v1 - s1; s2 = 2 * v2 - s2; Low = v2; Band = v1 * k; High = x - k * v1 - v2;
    }
}

/// <summary>Guitar amp: tightening high-pass, 4x oversampled asymmetric clipping, then a speaker-cabinet filter.</summary>
public sealed class Amp
{
    readonly double drive; readonly Biquad pre1, pre2;
    readonly Biquad[] up = new Biquad[3], down = new Biquad[3], cab;
    double dcX, dcY;
    public Amp(double drive, double tight = 110, double bright = 4200)
    {
        this.drive = drive; pre1 = Biquad.HighPass(tight); pre2 = Biquad.Peak(900, 0.7, 6);
        double[] q = { 0.518, 0.707, 1.932 }; // 6th-order Butterworth
        for (int i = 0; i < 3; i++) { up[i] = Biquad.LowPass(12500, q[i], 128000); down[i] = Biquad.LowPass(12500, q[i], 128000); }
        cab = new[] { Biquad.HighPass(85, 0.8), Biquad.Peak(115, 1.1, 3.5), Biquad.Peak(420, 1.0, -4), Biquad.Peak(2300, 1.1, 4.5),
            Biquad.LowPass(bright, 0.9), Biquad.LowPass(bright * 1.15, 0.6) };
    }
    static double Clip(double x) => x > 0 ? Math.Tanh(x) : Math.Tanh(x * 0.8) * 1.12;
    public double P(double x)
    {
        x = pre2.P(pre1.P(x)) * drive; double o = 0;
        for (int k = 0; k < 4; k++)
        {
            double v = k == 0 ? x * 4 : 0; foreach (var b in up) v = b.P(v);
            v = Clip(Clip(v) * 1.8 + 0.12); foreach (var b in down) v = b.P(v);
            if (k == 0) o = v;
        }
        double y = o - dcX + 0.997 * dcY; dcX = o; dcY = y;
        foreach (var b in cab) y = b.P(y);
        return y;
    }
}

/// <summary>Schroeder/Moorer room: eight damped combs and four all-passes per side.</summary>
public sealed class Reverb
{
    static readonly int[] C = { 1116, 1188, 1277, 1356, 1422, 1491, 1557, 1617 }, A = { 556, 441, 341, 225 };
    readonly double[][][] comb = new double[2][][], ap = new double[2][][]; readonly int[][] ci = new int[2][], ai = new int[2][];
    readonly double[][] lp = new double[2][]; readonly double fb, damp; readonly double[] pre; int pi;
    readonly Biquad hp = Biquad.HighPass(220);
    public Reverb(double size, double damp, double preMs)
    {
        fb = size; this.damp = damp; pre = new double[Math.Max(1, (int)(preMs * Dsp.SR / 1000))];
        for (int s = 0; s < 2; s++)
        {
            comb[s] = C.Select(c => new double[(int)((c + s * 23) * Dsp.SR / 44100.0)]).ToArray();
            ap[s] = A.Select(c => new double[(int)((c + s * 23) * Dsp.SR / 44100.0)]).ToArray();
            ci[s] = new int[8]; ai[s] = new int[4]; lp[s] = new double[8];
        }
    }
    public (double l, double r) P(double x)
    {
        double d = pre[pi]; pre[pi] = hp.P(x); pi = (pi + 1) % pre.Length;
        return (Side(0, d), Side(1, d));
    }
    double Side(int s, double x)
    {
        double o = 0;
        for (int i = 0; i < 8; i++)
        {
            var b = comb[s][i]; ref int p = ref ci[s][i]; double y = b[p];
            lp[s][i] = y * (1 - damp) + lp[s][i] * damp; b[p] = x + lp[s][i] * fb; p = (p + 1) % b.Length; o += y;
        }
        for (int i = 0; i < 4; i++)
        {
            var b = ap[s][i]; ref int p = ref ai[s][i]; double y = b[p]; b[p] = o + y * 0.5; o = y - o; p = (p + 1) % b.Length;
        }
        return o * 0.06;
    }
}

public static class Master
{
    /// <summary>Bus glue compression, gentle saturation, loudness targeting and a look-ahead limiter.</summary>
    public static void Finish(float[] l, float[] r, bool loop, double targetDb, double ceilDb = -1.5, double glue = 2.2)
    {
        var hl = Biquad.HighPass(28); var hr = Biquad.HighPass(28);
        Dsp.Run(l, loop, hl.P); Dsp.Run(r, loop, hr.P);
        Gain(l, r, Dsp.Db(-16 - Dsp.Loudness(l, r)));
        double env = 0, att = 1 - Math.Exp(-1 / (0.012 * Dsp.SR)), rel = 1 - Math.Exp(-1 / (0.16 * Dsp.SR));
        for (int pass = loop ? 0 : 1; pass < 2; pass++)
            for (int i = 0; i < l.Length; i++)
            {
                double p = (l[i] * l[i] + r[i] * r[i]) * 0.5; env += (p - env) * (p > env ? att : rel);
                double over = 10 * Math.Log10(env + 1e-12) + 17, g = over > 0 ? Dsp.Db(-over * (1 - 1 / glue)) : 1;
                if (pass == 0) continue;
                l[i] = (float)(Math.Tanh(l[i] * g * 1.1) / 1.1); r[i] = (float)(Math.Tanh(r[i] * g * 1.1) / 1.1);
            }
        for (int k = 0; k < 4; k++) { Gain(l, r, Dsp.Db(targetDb - Dsp.Loudness(l, r))); Limit(l, r, loop, Dsp.Db(ceilDb)); }
    }
    public static void Gain(float[] l, float[] r, double g)
    { for (int i = 0; i < l.Length; i++) { l[i] = (float)(l[i] * g); if (!ReferenceEquals(l, r)) r[i] = (float)(r[i] * g); } }

    public static void Limit(float[] l, float[] r, bool loop, double ceil)
    {
        int n = l.Length, L = Dsp.SR * 3 / 1000; var need = new double[n];
        for (int i = 0; i < n; i++) need[i] = Math.Min(1, ceil / Math.Max(1e-9, Math.Max(Math.Abs(l[i]), Math.Abs(r[i]))));
        int Idx(int i) => loop ? ((i % n) + n) % n : Math.Clamp(i, 0, n - 1);
        var min = new double[n]; var dq = new LinkedList<int>();
        for (int i = -L; i < n + L; i++)
        {
            while (dq.Count > 0 && need[Idx(dq.Last.Value)] >= need[Idx(i)]) dq.RemoveLast();
            dq.AddLast(i); while (dq.First.Value < i - 2 * L) dq.RemoveFirst();
            if (i - L >= 0 && i - L < n) min[i - L] = need[Idx(dq.First.Value)];
        }
        double g = 1, c = 1 - Math.Exp(-1 / (0.09 * Dsp.SR)); var sm = new double[n];
        for (int pass = loop ? 0 : 1; pass < 2; pass++) for (int i = 0; i < n; i++) { g = Math.Min(min[i], g + (1 - g) * c); sm[i] = g; }
        double sum = 0; for (int i = -L; i <= L; i++) sum += sm[Idx(i)];
        bool mono = ReferenceEquals(l, r);
        for (int i = 0; i < n; i++)
        {
            double a = Math.Min(sum / (2 * L + 1), need[i]); sum += sm[Idx(i + L + 1)] - sm[Idx(i - L)];
            l[i] = (float)(l[i] * a); if (!mono) r[i] = (float)(r[i] * a);
        }
    }
}

public static class Wav
{
    public static void Write(string path, params float[][] ch)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)); int n = ch[0].Length, c = ch.Length; var rnd = new Random(1);
        using var w = new BinaryWriter(File.Create(path));
        w.Write("RIFF"u8); w.Write(36 + n * c * 2); w.Write("WAVEfmt "u8); w.Write(16); w.Write((short)1); w.Write((short)c);
        w.Write(Dsp.SR); w.Write(Dsp.SR * c * 2); w.Write((short)(c * 2)); w.Write((short)16); w.Write("data"u8); w.Write(n * c * 2);
        for (int i = 0; i < n; i++) foreach (var x in ch)
            w.Write((short)Math.Clamp(Math.Round(x[i] * 32767 + (rnd.NextDouble() - rnd.NextDouble()) * 0.5), -32768, 32767));
    }
    public static float[][] Read(string path)
    {
        var b = File.ReadAllBytes(path); int c = BitConverter.ToInt16(b, 22), n = (b.Length - 44) / 2 / c;
        var o = Enumerable.Range(0, c).Select(_ => new float[n]).ToArray();
        for (int i = 0; i < n; i++) for (int k = 0; k < c; k++) o[k][i] = BitConverter.ToInt16(b, 44 + (i * c + k) * 2) / 32768f;
        return o;
    }
}

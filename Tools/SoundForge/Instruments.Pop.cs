using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Electro Pop Flamingo's machines. Stacked saws, a plucked lead, a voice that lands on its notes like a machine, glass, a sub with enough overtones for small speakers, and a drum machine whose top end stops before it hurts.
/// All return a mono note. Wide sounds are called once per side: every call has its own phases.
/// </summary>
public static class Pop
{
    const double Tau = Math.PI * 2;
    static float[] New(double sec) => new float[Math.Max(16, (int)(sec * SR))];
    static float[] Fade(float[] o, int n = 200) { n = Math.Min(n, o.Length / 4); for (int i = 0; i < n; i++) o[^(i + 1)] *= i / (float)n; return o; }
    static double Off(double t, double dur, double rel) => t > dur ? Math.Exp(-(t - dur) / rel) : 1;
    static readonly double[] Fan = { -1, -0.63, -0.27, 0.02, 0.29, 0.61, 0.97 }, FanGain = { 0.55, 0.75, 0.9, 1.15, 0.9, 0.75, 0.55 };

    /// <summary>Seven saws a hair apart. The filter opens with the attack and settles; dull 0..1 is how far it settles.</summary>
    public static float[] Super(Random r, double midi, double dur, double vel, double cut, double decay = 0.22, double settle = 0.4, double att = 0.004, double rel = 0.05, double spread = 0.12)
    {
        var o = New(dur + rel * 5); double f = Hz(midi); var p = new double[7]; var w = new double[7]; for (int k = 0; k < 7; k++) { p[k] = r.NextDouble(); w[k] = f * Math.Pow(2, Fan[k] * spread / 12); } var a = new Svf(); var b = Biquad.LowPass(9500); var hp = Biquad.HighPass(Math.Max(110, f * 0.75));
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, x = 0; for (int k = 0; k < 7; k++) x += Syn.Saw(ref p[k], w[k]) * FanGain[k];
            a.P(x * 0.2, f + cut * (settle + (1 - settle) * Math.Exp(-t / decay)) * (0.5 + 0.5 * vel), 0.85); double u = Math.Min(1, t / att); o[i] = (float)(hp.P(b.P(a.Low)) * u * u * (3 - 2 * u) * Off(t, dur, rel) * vel);
        }
        return Fade(o);
    }
    /// <summary>The plucked lead: a pulse and a saw behind a filter that snaps shut, and a pure octave that keeps the note clear.</summary>
    public static float[] Pluck(Random r, double midi, double dur, double vel, double cut = 4200, double decay = 0.085, double ring = 0.34)
    {
        var o = New(dur + 0.25); double f = Hz(midi), a = r.NextDouble(), b = r.NextDouble(), c = r.NextDouble(), s = 0; var lp = new Svf(); var top = Biquad.LowPass(8500);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR; s += Tau * f / SR; double x = Syn.Pulse(ref a, f, 0.32) * 0.45 + Syn.Saw(ref b, f * 1.0032) * 0.35 + Syn.Saw(ref c, f * 0.9968) * 0.35;
            lp.P(x, f * 1.1 + cut * (0.35 + 0.65 * vel) * (0.14 + 0.86 * Math.Exp(-t / decay)), 1.5); o[i] = (float)((Math.Tanh(top.P(lp.Low) * 1.2) + 0.28 * Math.Sin(s) + 0.1 * Math.Sin(2 * s)) * Math.Min(1, t / 0.0015) * (0.25 * Math.Exp(-t / (ring * 2.4)) + 0.75 * Math.Exp(-t / ring)) * Off(t, dur, 0.05) * vel * 0.8);
        }
        return Fade(o);
    }
    /// <summary>
    /// One singer who never misses: the pitch jumps to its note and stays there. open 0 "oo", 0.5 "oh", 1 "ah". from = semitones it is thrown in from, in one fast slide.
    /// </summary>
    public static float[] Vox(Random r, double midi, double dur, double vel, double open = 1, double from = 0, double breath = 0.1)
    {
        var o = New(dur + 0.09); double f0 = Hz(midi), a = r.NextDouble(), b = r.NextDouble(), ph = r.NextDouble() * Tau; var f1 = new Svf(); var f2 = new Svf(); var f3 = new Svf(); var hp = Biquad.HighPass(170); var top = Biquad.LowPass(7800); bool high = midi >= 69;
        double h1 = Lerp(360, high ? 900 : 780, open), h2 = Lerp(820, high ? 1420 : 1240, open), h3 = Lerp(2500, 2850, open);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, slide = from * (t < 0.035 ? 1 - t / 0.035 : 0), vib = 0.05 * Math.Sin(Tau * 5.6 * t + ph) * Clamp((t - 0.35) / 0.3, 0, 1), f = f0 * Math.Pow(2, (slide + vib) / 12), mouth = 0.75 + 0.25 * Clamp(t / 0.05, 0, 1);
            double g(ref double p, double hz) { p += hz / SR; if (p >= 1) p -= 1; return Math.Pow(1 - p, 2.1) * 2 - 0.645; }
            double x = g(ref a, f) * 0.62 + g(ref b, f * 1.005) * 0.4 + r.Bi() * (breath * 0.5 + 0.5 * Math.Exp(-t / 0.014)) * 0.5;
            f1.P(x, Math.Max(f0 * 1.05, h1 * mouth), 4); f2.P(x, h2 * mouth, 5.5); f3.P(x, h3, 5); double e = Math.Min(1, t / 0.009) * (0.86 + 0.14 * Math.Exp(-t / 0.08)) * Off(t, dur, 0.022);
            o[i] = (float)(top.P(hp.P(Math.Tanh((f1.Band + f2.Band * 0.72 + f3.Band * 0.2 + f1.Low * 0.22) * 1.3))) * e * vel);
        }
        return Fade(o);
    }
    /// <summary>Glass: a pure tone, a short flash of overtones, nothing sharp after the first moment.</summary>
    public static float[] Glass(Random r, double midi, double dur, double vel, double ring = 0.42)
    {
        var o = New(dur + ring * 2.5); double f = Hz(midi), ph = r.NextDouble(); for (int i = 0; i < o.Length; i++)
        { double t = (double)i / SR, w = Tau * f * t; o[i] = (float)((Math.Sin(w + (0.25 + 0.9 * vel) * Math.Exp(-t / 0.06) * Math.Sin(w * 2 + ph)) + 0.26 * Math.Sin(w * 2.003) * Math.Exp(-t / (ring * 0.45)) + (f * 4.1 < 9000 ? 0.1 * vel * Math.Sin(w * 4.1) * Math.Exp(-t / 0.05) : 0)) * Math.Min(1, t / 0.0018) * Math.Exp(-t / ring) * Off(t, dur, ring * 0.5) * vel * 0.65); }
        return Fade(o);
    }
    /// <summary>The lowest voice. Its second and third partial are there so that a small speaker knows which note it is.</summary>
    public static float[] Sub(double midi, double dur, double vel, double warmth = 0.35)
    { var o = New(dur + 0.05); double p = 0, f = Hz(midi); for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * f / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) + warmth * Math.Sin(2 * p) + warmth * 0.35 * Math.Sin(3 * p)) * 1.15) * Math.Min(1, t / 0.007) * (t > dur ? Math.Max(0, 1 - (t - dur) / 0.04) : 1) * vel); } return Fade(o, 60); }
    /// <summary>The middle of the bass: rubber, short, leaves everything under 100 Hz to the sub.</summary>
    public static float[] Rubber(Random r, double midi, double dur, double vel, double cut = 1500)
    {
        var o = New(dur + 0.06); double f = Hz(midi), a = 0.5, b = 0.13; var lp = new Svf(); var hp = Biquad.HighPass(100);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, x = Syn.Saw(ref a, f) * 0.6 + Syn.Pulse(ref b, f * 1.004, 0.44) * 0.5; lp.P(Math.Tanh(x * 1.4), f * 1.5 + cut * (0.2 + 0.8 * Math.Exp(-t / 0.075)) * (0.4 + 0.6 * vel), 1.7); o[i] = (float)(Math.Tanh(hp.P(lp.Low) * 1.5) * Math.Min(1, t / 0.003) * Off(t, dur, 0.014) * vel); }
        return Fade(o, 100);
    }

    /// <summary>White noise through a moving band, for climbs and falls. The band stops at 7 kHz.</summary>
    public static float[] Air(Random r, double sec, double f0, double f1, Func<double, double> level, double q = 0.9)
    { var o = New(sec); var f = new Svf(); var lp = Biquad.LowPass(8000); for (int i = 0; i < o.Length; i++) { double u = i / (double)o.Length; f.P(r.Bi(), Math.Min(7000, f0 * Math.Pow(f1 / f0, u)), q); o[i] = (float)(lp.P(f.Band) * level(u)); } return Fade(o, 300); }
    public static float[] Flip(float[] s) { var o = (float[])s.Clone(); Array.Reverse(o); int n = Math.Min(48, o.Length / 4); for (int i = 0; i < n; i++) o[^(i + 1)] *= i / (float)n; return o; }
}

/// <summary>Her drum machine. Four takes of every sound at each strength, so that four on the floor does not turn into a drill.</summary>
public sealed class PopKit
{
    const double Tau = Math.PI * 2; readonly Random r; readonly Dictionary<string, float[]> takes = new(); readonly Dictionary<string, int> turn = new();
    public PopKit(int seed) => r = new Random(seed);
    static float[] New(double sec) => new float[(int)(sec * SR)];
    static float[] Fade(float[] o, int n = 300) { n = Math.Min(n, o.Length / 4); for (int i = 0; i < n; i++) o[^(i + 1)] *= i / (float)n; return o; }
    float[] Take(string id, double v, Func<double, float[]> make)
    {
        int layer = v < 0.45 ? 0 : v < 0.85 ? 1 : 2; double at = new[] { 0.35, 0.7, 1 }[layer]; string k = id + layer; int n = turn.TryGetValue(k, out int c) ? (c + 1) % 4 : 0; turn[k] = n; string key = k + "/" + n;
        if (!takes.TryGetValue(key, out var x)) takes[key] = x = make(at); float g = (float)(v / at); var o = new float[x.Length]; for (int i = 0; i < o.Length; i++) o[i] = x[i] * g; return o;
    }
    /// <summary>Round and short; its last bit of pitch is a low E, where all of her songs live.</summary>
    public float[] Kick(double v) => Take("kick", v, a =>
    {
        var o = New(0.34); double p = 0; var tick = Biquad.BandPass(2300 + 150 * r.Bi(), 0.8);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * (47 + 72 * Math.Exp(-t / 0.03) + 260 * Math.Exp(-t / 0.0055)) / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) * (0.75 * Math.Exp(-t / 0.105) + 0.4 * Math.Exp(-t / 0.035)) + tick.P(r.Bi()) * Math.Exp(-t / 0.004) * 0.7 * a) * 1.7) * Math.Min(1, t / 0.0006) * a); }
        return Fade(o);
    });
    /// <summary>Several hands that do not quite agree, and a little room behind them.</summary>
    public float[] Clap(double v) => Take("clap", v, a =>
    {
        var o = New(0.3); var bp = Biquad.BandPass(1500 + 120 * r.Bi(), 0.75); var hp = Biquad.HighPass(650); var lp = Biquad.LowPass(7200); double g1 = 0.009 + 0.002 * r.Bi(), g2 = g1 * 2 + 0.002 * r.Bi(), last = g2 + 0.01; double p = 0;
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, n = r.Bi(); double e = t < g1 ? Math.Exp(-t / 0.0035) : t < g2 ? Math.Exp(-(t - g1) / 0.0035) : t < last ? Math.Exp(-(t - g2) / 0.004) : Math.Exp(-(t - last) / 0.05) + 0.14 * Math.Exp(-(t - last) / 0.12);
            p += Tau * 205 / SR; o[i] = (float)(Math.Tanh((lp.P(hp.P(bp.P(n) * 1.8 + n * 0.22)) * e + Math.Sin(p) * Math.Exp(-t / 0.03) * 0.22 * a) * 1.6) * a);
        }
        return Fade(o);
    });
    public float[] Snap(double v) => Take("snap", v, a => { var o = New(0.16); var bp = Biquad.BandPass(2150 + 100 * r.Bi(), 2.4); var b2 = Biquad.BandPass(1250, 1.6); for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, n = r.Bi(); o[i] = (float)((bp.P(n) * 2 + b2.P(n)) * (Math.Exp(-t / 0.012) + 0.12 * Math.Exp(-t / 0.05)) * Math.Min(1, t / 0.0006) * a); } return Fade(o); });
    float[] Tin(double len, double dec, double a, double lo, double body)
    {
        var o = New(len); double[] f = { 4210, 5130, 5870, 6640, 7420 }; var ph = f.Select(_ => r.NextDouble()).ToArray(); var hp = Biquad.HighPass(lo); var hp2 = Biquad.HighPass(lo * 0.85); var lp = Biquad.LowPass(9800, 0.6);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, x = 0; for (int k = 0; k < 5; k++) x += Math.Sin(Tau * (f[k] * t + ph[k])) * 0.2; o[i] = (float)(lp.P(hp2.P(hp.P(r.Bi() * 0.75 + x * body))) * Math.Min(1, t / 0.0008) * Math.Exp(-t / dec) * a); }
        return Fade(o);
    }
    public float[] Hat(double v) => Take("hat", v, a => Tin(0.1, 0.016 + 0.01 * a, a, 6200, 0.7));
    public float[] Open(double v) => Take("open", v, a => Tin(0.3, 0.07 + 0.02 * a, a, 5600, 0.8));
    public float[] Shake(double v) => Take("shake", v, a => { var o = New(0.09); var bp = Biquad.BandPass(5600, 0.8); for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; o[i] = (float)(bp.P(r.Bi()) * Math.Min(1, t / 0.013) * Math.Exp(-t / 0.02) * a); } return Fade(o); });
    /// <summary>For rolls: tight, tuned, no wires to speak of. pitch 1 = normal.</summary>
    public float[] Snare(double v, double pitch = 1)
    {
        var o = New(0.17); double p = 0; var hp = Biquad.HighPass(1100 * pitch); var lp = Biquad.LowPass(7600);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * 196 * pitch * (1 + 0.6 * Math.Exp(-t / 0.008)) / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) * Math.Exp(-t / 0.045) + lp.P(hp.P(r.Bi())) * (0.5 * Math.Exp(-t / 0.05) + 0.4 * Math.Exp(-t / 0.008))) * 1.4) * v); }
        return Fade(o);
    }
    /// <summary>A tom that dives, the drum fill of every dance floor.</summary>
    public float[] Tom(double hz, double v) { var o = New(0.36); double p = 0; for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * hz * (0.8 + 0.9 * Math.Exp(-t / 0.05)) / SR; o[i] = (float)(Math.Tanh(Math.Sin(p) * Math.Exp(-t / 0.12) * 1.6) * Math.Min(1, t / 0.001) * v); } return Fade(o); }
}

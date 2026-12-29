using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Bass Peacock's sound system: basses with moving filters, a sub that is nothing but a sine, wide snares, a music box and his cry. All return a mono note.</summary>
public static class Dub
{
    const double Tau = Math.PI * 2;
    static float[] New(double sec) => new float[Math.Max(8, (int)(sec * SR))];
    static float[] Fade(float[] o) { int n = Math.Min(160, o.Length / 4); for (int i = 0; i < n; i++) o[o.Length - 1 - i] *= i / (float)n; return o; }
    static double Gate(double t, double dur, double rel = 0.012) => Math.Min(1, t / 0.003) * (t > dur ? Math.Max(0, 1 - (t - dur) / rel) : 1);

    /// <summary>Clean low end. Kept apart from the growling layer so that one can be as dirty as it likes. drop = semitones it starts above its note.</summary>
    public static float[] Sub(double midi, double dur, double vel, double drop = 0, double decay = 99)
    {
        var o = New(dur + 0.03); double p = 0;
        for (int i = 0; i < o.Length; i++)
        { double t = (double)i / SR; p += Tau * Hz(midi + drop * Math.Exp(-t / 0.05)) / SR; o[i] = (float)((Math.Sin(p) + 0.1 * Math.Sin(2 * p)) * Math.Min(1, t / 0.006) * Math.Exp(-t / decay) * (t > dur ? Math.Max(0, 1 - (t - dur) / 0.028) : 1) * vel); }
        return Fade(o);
    }
    /// <summary>The wobble: saws and a pulse, pushed hard into a resonant low-pass. open = filter position 0..1 over time. Nothing below 110 Hz, that is the sub's place.</summary>
    public static float[] Wub(double midi, double dur, double vel, Func<double, double> open, double lo = 150, double hi = 2600, double q = 2.2, double det = 0.006, double drive = 2.6)
    {
        var o = New(dur + 0.015); double f = Hz(midi), a = 0.5, b = 0.1 + det * 20, c = 0.3; var lp = new Svf(); var top = Biquad.LowPass(6500); var hp = Biquad.HighPass(110); var hp2 = Biquad.HighPass(95);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, w = Clamp(open(t), 0, 1), x = Syn.Saw(ref a, f * (1 + det)) * 0.5 + Syn.Saw(ref b, f * (1 - det)) * 0.5 + Syn.Pulse(ref c, f * 2, 0.5) * 0.25;
            lp.P(Math.Tanh(x * drive), lo * Math.Pow(hi / lo, w), q); o[i] = (float)(hp2.P(hp.P(top.P(Math.Tanh((lp.Low + lp.Band * 0.4) * 1.5)))) * Gate(t, dur) * vel);
        }
        return Fade(o);
    }
    /// <summary>The growl: a sine folded into itself, spoken through a mouth that opens from "oh" to "ee".</summary>
    public static float[] Growl(double midi, double dur, double vel, Func<double, double> open, double fold = 5, double mouth = 1)
    {
        var o = New(dur + 0.015); double p = 0, f = Hz(midi); var a = new Svf(); var b = new Svf(); var c = new Svf(); var hp = Biquad.HighPass(110); var hp2 = Biquad.HighPass(95); var top = Biquad.LowPass(6500);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, w = Clamp(open(t), 0, 1); p += Tau * f / SR; double x = Math.Sin(p + (0.8 + fold * w) * Math.Sin(p) + 1.2 * w * Math.Sin(p * 3));
            a.P(x, (290 + 480 * w) * mouth, 3.5); b.P(x, 680 * Math.Pow(3.3, w) * mouth, 5); c.P(x, 2700 * mouth, 4);
            o[i] = (float)(hp2.P(hp.P(top.P(Math.Tanh((a.Band * 1.1 + b.Band * 1.5 + c.Band * 0.9 * w + x * 0.12) * 2.2)))) * Gate(t, dur) * (0.55 + 0.45 * w) * vel);
        }
        return Fade(o);
    }
    /// <summary>Half-time snare: deep crack, clap and a long bright tail. Call it once per side; the drum is the same, the noise is not. pitch 1 = normal.</summary>
    public static float[] Snare(Random r, double vel, double pitch = 1, double tail = 0.16)
    {
        var o = New(tail * 3.2); double p = 0, q = 0; var hp = Biquad.HighPass(850 * pitch); var lp = Biquad.LowPass(10500); var mid = Biquad.BandPass(1500 * pitch, 0.8);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, n = r.Bi(), sw = 1 + 0.9 * Math.Exp(-t / 0.009); p += Tau * 192 * pitch * sw / SR; q += Tau * 338 * pitch * sw / SR;
            double clap = t < 0.024 ? Math.Exp(-(t % 0.008) / 0.004) : Math.Exp(-(t - 0.024) / 0.05);
            o[i] = (float)(Math.Tanh(((Math.Sin(p) + 0.45 * Math.Sin(q)) * Math.Exp(-t / 0.075) * 1.1 + lp.P(hp.P(n)) * (0.42 * Math.Exp(-t / tail) + 0.7 * Math.Exp(-t / 0.008)) + mid.P(n) * clap * 0.9) * 1.6) * vel);
        }
        return Fade(o);
    }
    public static float[] Kick(Random r, double vel, double dec = 0.13)
    {
        var o = New(dec * 3.2); double p = 0; var hp = Biquad.HighPass(1800);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * (49 + 95 * Math.Exp(-t / 0.028) + 420 * Math.Exp(-t / 0.004)) / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) * Math.Exp(-t / dec) + hp.P(r.Bi()) * Math.Exp(-t / 0.003) * 0.35) * 1.8) * vel); }
        return Fade(o);
    }
    /// <summary>Music box: a plucked steel tooth. A pure note, one stiff overtone and the click of the comb.</summary>
    public static float[] Box(Random r, double midi, double vel, double decay = 0.75)
    {
        var o = New(decay * 4.5); double f = Hz(midi), k = r.NextDouble() * 0.2; var hp = Biquad.HighPass(3000);
        for (int i = 0; i < o.Length; i++)
        { double t = (double)i / SR, w = Tau * f * t; o[i] = (float)((Math.Sin(w) * Math.Exp(-t / decay) + 0.22 * Math.Sin(2 * w + k) * Math.Exp(-t / (decay * 0.5)) + (f * 5.4 < 14000 ? 0.2 * vel * Math.Sin(w * 5.4) * Math.Exp(-t / 0.06) : 0) + hp.P(r.Bi()) * Math.Exp(-t / 0.002) * 0.2) * Math.Min(1, t / 0.0008) * vel * 0.7); }
        return Fade(o);
    }
    /// <summary>His voice on the melody: a glossy call that scoops up into the note and opens from "ow" to "ah". scoop in semitones, fall = drops off at the end like the bird's cry.</summary>
    public static float[] Cry(Random r, double midi, double dur, double vel, double scoop = 2, double fall = 0, bool vib = false)
    {
        var o = New(dur + 0.09); double a = r.NextDouble(), b = r.NextDouble(), c = r.NextDouble(); var f1 = new Svf(); var f2 = new Svf(); var lp = Biquad.LowPass(6800);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, u = Math.Min(1, t / 0.09), v = vib ? 0.006 * Math.Sin(Tau * 5.6 * t) * Clamp((t - 0.18) / 0.2, 0, 1) : 0, f = Hz(midi - scoop * Math.Exp(-t / 0.028) - fall * Math.Pow(Clamp(t / dur, 0, 1.3), 4)) * (1 + v);
            double x = Syn.Saw(ref a, f) * 0.4 + Syn.Saw(ref b, f * 1.007) * 0.4 + Syn.Saw(ref c, f * 0.993) * 0.4;
            f1.P(x, 480 + 420 * u, 2.2); f2.P(x, 1050 + 900 * u, 2.6); o[i] = (float)(Math.Tanh(lp.P(f1.Band * 0.8 + f2.Band * 0.9 + x * 0.35) * 1.5) * Math.Min(1, t / 0.005) * (0.8 + 0.2 * Math.Exp(-t / 0.12)) * (t > dur ? Math.Exp(-(t - dur) / 0.025) : 1) * vel);
        }
        return Fade(o);
    }
    public static float[] Reverse(float[] s) { var o = (float[])s.Clone(); Array.Reverse(o); int n = Math.Min(64, o.Length / 4); for (int i = 0; i < n; i++) o[^(i + 1)] *= i / (float)n; return o; }
    /// <summary>Filter curves for <see cref="Wub"/> and <see cref="Growl"/>. Wobbles start open so the note speaks at once.</summary>
    public static Func<double, double> Wobble(double hz, double shape = 1.4) => t => Math.Pow(0.5 + 0.5 * Math.Cos(Tau * hz * t), shape);
}

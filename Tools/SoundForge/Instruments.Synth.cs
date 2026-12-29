using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Synth Hawk's instruments: analog-style oscillators through moving filters, FM bells and gated drums. All return a mono note.</summary>
public static class Syn
{
    const double Tau = Math.PI * 2;
    static float[] New(double sec) => new float[Math.Max(8, (int)(sec * SR))];
    static float[] Fade(float[] o) { int n = Math.Min(160, o.Length / 4); for (int i = 0; i < n; i++) o[o.Length - 1 - i] *= i / (float)n; return o; }
    static double Blep(double p, double dt) => p < dt ? 2 * p / dt - p / dt * p / dt - 1 : p > 1 - dt ? (p - 1) / dt * ((p - 1) / dt) + 2 * (p - 1) / dt + 1 : 0;
    /// <summary>Band-limited saw. p is the running phase, 0..1.</summary>
    public static double Saw(ref double p, double f) { double dt = f / SR; p += dt; if (p >= 1) p -= 1; return 2 * p - 1 - Blep(p, dt); }
    /// <summary>Band-limited pulse with width w, made of two saws.</summary>
    public static double Pulse(ref double p, double f, double w)
    { double a = Saw(ref p, f), q = p + w; if (q >= 1) q -= 1; return a - (2 * q - 1 - Blep(q, f / SR)) + 2 * w - 1; }
    static double Release(double t, double dur, double tau) => t > dur ? Math.Exp(-(t - dur) / tau) : 1;

    /// <summary>Sequenced bass: two saws and a sub sine, snapped shut by a filter envelope.</summary>
    public static float[] Bass(double midi, double dur, double vel, double cut)
    {
        var o = New(dur + 0.05); double f = Hz(midi), a = 0.5, b = 0.1, s = 0; var lp = new Svf();
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR; s += Tau * f / SR; double x = Saw(ref a, f) * 0.5 + Saw(ref b, f * 1.005) * 0.4 + Math.Sin(s) * 0.6;
            lp.P(x, f + cut * (0.2 + vel * Math.Exp(-t / 0.1)), 1.5); o[i] = (float)(Math.Tanh(lp.Low * 1.5) * Math.Min(1, t / 0.003) * Release(t, dur, 0.012) * vel);
        }
        return Fade(o);
    }
    /// <summary>Short pulse pluck for arpeggios.</summary>
    public static float[] Arp(double midi, double dur, double vel, double cut, double decay = 0.09)
    {
        var o = New(dur + 0.12); double f = Hz(midi), a = 0, b = 0.3; var lp = new Svf();
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, x = Pulse(ref a, f, 0.36) * 0.6 + Saw(ref b, f * 1.003) * 0.4;
            lp.P(x, f * 0.8 + cut * Math.Exp(-t / decay), 2.4); o[i] = (float)(Math.Tanh(lp.Low) * Math.Min(1, t / 0.002) * Math.Exp(-t / 0.35) * Release(t, dur, 0.03) * vel);
        }
        return Fade(o);
    }
    /// <summary>Solo voice: two saws and a slowly breathing pulse, glide from the last note, late vibrato.</summary>
    public static float[] Lead(double midi, double dur, double vel, double cut = 3600, double from = 0, bool vib = false)
    {
        var o = New(dur + 0.16); double f0 = Hz(midi), a = 0, b = 0.4, c = 0.7, g = from == 0 ? -0.3 : from - midi; var lp = new Svf();
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, v = Math.Sin(Tau * 5.3 * t) * (vib ? 0.008 : 0.002) * Clamp((t - 0.2) / 0.3, 0, 1), f = f0 * Math.Pow(2, g / 12 * Math.Exp(-t / 0.018)) * (1 + v);
            double x = Saw(ref a, f) * 0.4 + Saw(ref b, f * 1.0045) * 0.35 + Pulse(ref c, f * 0.9965, 0.4 + 0.12 * Math.Sin(Tau * 0.6 * t)) * 0.3;
            lp.P(x, f0 + cut * (0.55 + 0.45 * Math.Exp(-t / 0.25)), 1.1); o[i] = (float)(Math.Tanh(lp.Low * 1.4) * Math.Min(1, t / 0.006) * (0.8 + 0.2 * Math.Exp(-t / 0.15)) * Release(t, dur, 0.05) * vel);
        }
        return Fade(o);
    }
    /// <summary>Wide ensemble pad. Call it once per side: every call has its own phases.</summary>
    public static float[] Pad(Random r, double midi, double dur, double vel, double att, double cut, double rel = 0.3)
    {
        var o = New(dur + rel * 3); double f = Hz(midi), a = r.NextDouble(), b = r.NextDouble(), c = r.NextDouble(), ph = r.NextDouble() * Tau; var lp = new Svf();
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, m = 1 + 0.0025 * Math.Sin(Tau * 0.55 * t + ph), x = Saw(ref a, f * m) + Saw(ref b, f * 1.0055 / m) + Saw(ref c, f * 0.9945);
            lp.P(x, cut * (0.8 + 0.2 * Math.Sin(Tau * 0.23 * t + ph)), 0.8); double u = Math.Min(1, t / att); o[i] = (float)(lp.Low * u * u * (3 - 2 * u) * Release(t, dur, rel / 2) * vel * 0.3);
        }
        return Fade(o);
    }
    /// <summary>Brassy chord hit: the filter opens with the attack.</summary>
    public static float[] Stab(Random r, double midi, double dur, double vel, double cut)
    {
        var o = New(dur + 0.14); double f = Hz(midi), a = r.NextDouble(), b = r.NextDouble(), c = r.NextDouble(); var lp = new Svf();
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, x = Saw(ref a, f) + Saw(ref b, f * 1.007) + Saw(ref c, f * 0.993), e = Math.Min(1, t / 0.012) * (0.35 + 0.65 * Math.Exp(-t / 0.2));
            lp.P(x * 0.4, f + cut * e * vel, 1.2); o[i] = (float)(Math.Tanh(lp.Low * 1.3) * Math.Min(1, t / 0.004) * Release(t, dur, 0.045) * vel);
        }
        return Fade(o);
    }
    /// <summary>Glassy FM bell.</summary>
    public static float[] Bell(double midi, double dur, double vel, double decay = 0.7)
    {
        var o = New(dur + decay); double f = Hz(midi);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, w = Tau * f * t, x = Math.Sin(w + (0.5 + 1.6 * vel) * Math.Exp(-t / 0.18) * Math.Sin(w * 3)) + 0.35 * Math.Sin(w * 2.002) * Math.Exp(-t / 0.3); if (f * 7 < 14000) x += 0.12 * vel * Math.Sin(w * 6.98) * Math.Exp(-t / 0.04);
            o[i] = (float)(x * 0.7 * Math.Min(1, t / 0.002) * Math.Exp(-t / decay) * Release(t, dur, decay / 4) * vel);
        }
        return Fade(o);
    }
    /// <summary>The drone choir: a perfectly steady buzz through formants that move from "ah" to "oh".</summary>
    public static float[] Robot(Random r, double midi, double dur, double vel)
    {
        var o = New(dur + 0.1); double f = Hz(midi), a = r.NextDouble(), b = r.NextDouble(); var x1 = new Svf(); var x2 = new Svf(); var x3 = new Svf();
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, u = Math.Min(1, t / Math.Max(0.15, dur)), x = Saw(ref a, f) * 0.6 + Saw(ref b, f * 1.004) * 0.5 + r.Bi() * 0.3 * Math.Exp(-t / 0.02);
            x1.P(x, 720 - 250 * u, 5); x2.P(x, 1200 - 330 * u, 7); x3.P(x, 2650, 7); o[i] = (float)(Math.Tanh((x1.Band + x2.Band * 0.8 + x3.Band * 0.4 + x1.Low * 0.15) * 1.6) * Math.Min(1, t / 0.015) * Release(t, dur, 0.025) * vel);
        }
        return Fade(o);
    }
    /// <summary>The snare of the decade: a big room that is cut off by a gate.</summary>
    public static float[] GatedSnare(Random r, double vel, double gate = 0.19)
    {
        var o = New(gate + 0.05); double p = 0, q = 0; var hp = Biquad.HighPass(700); var lp = Biquad.LowPass(7500); var bp = Biquad.BandPass(1900, 0.6);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, n = r.Bi(), g = t < gate ? 1 : Math.Max(0, 1 - (t - gate) / 0.02); p += Tau * 186 * (1 + 0.7 * Math.Exp(-t / 0.012)) / SR; q += Tau * 331 / SR;
            double body = (Math.Sin(p) + 0.5 * Math.Sin(q)) * Math.Exp(-t / 0.07), room = lp.P(hp.P(n)) * (0.42 * Math.Exp(-t / 0.25) + 0.9 * Math.Exp(-t / 0.012)) + bp.P(n) * 0.35 * Math.Exp(-t / 0.2); o[i] = (float)(Math.Tanh((body * 0.9 + room) * 1.7) * g * vel);
        }
        return o;
    }
    /// <summary>Hexagonal-pad tom: a sine that dives.</summary>
    public static float[] DiveTom(Random r, double hz, double vel)
    {
        var o = New(0.42); double p = 0; var hp = Biquad.HighPass(1500);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * hz * (0.75 + 1.3 * Math.Exp(-t / 0.07)) / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) * Math.Exp(-t / 0.15) + hp.P(r.Bi()) * Math.Exp(-t / 0.012) * 0.6) * 1.5) * vel); }
        return Fade(o);
    }
    public static float[] Clap(Random r, double vel)
    {
        var o = New(0.24); var bp = Biquad.BandPass(1350, 0.9); var hp = Biquad.HighPass(600);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, e = t < 0.03 ? Math.Exp(-(t % 0.01) / 0.004) : Math.Exp(-(t - 0.03) / 0.055); o[i] = (float)(hp.P(bp.P(r.Bi())) * e * 1.8 * vel); }
        return Fade(o);
    }
}

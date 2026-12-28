using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Every instrument returns a mono note. Velocity changes tone as well as level.</summary>
public static class Ins
{
    const double Tau = Math.PI * 2;
    static float[] New(double sec) => new float[Math.Max(8, (int)(sec * SR))];

    /// <summary>Karplus-Strong string with a tuned fractional delay (Lagrange), pluck position, hardness and optional pitch curve.</summary>
    public static float[] Pluck(Random rnd, double f, double dur, double t60, double damp, double pos, double hard,
        double relT60 = 0.06, double noise = 0.3, Func<double, double> bend = null)
    {
        int n = (int)((dur + Math.Min(relT60, t60)) * SR), size = (int)(SR / f * 1.5) + 16; var o = new float[Math.Max(n, 8)]; var d = new double[size];
        double w = Tau * f / SR, lpd = Math.Atan2(damp * Math.Sin(w), 1 - damp * Math.Cos(w)) / w, period = SR / f, lp = 0, ex = 0;
        double g0 = Math.Pow(10, -3 / (f * t60)), g1 = Math.Pow(10, -3 / (f * relT60)), off = dur * SR; int ne = (int)period;
        for (int i = 0; i < n; i++)
        {
            double D = Math.Max(3, period / (bend == null ? 1 : bend((double)i / SR)) - lpd); int k = (int)D - 1; double m = D - k;
            double R(int j) => d[((i - k - j) % size + size) % size];
            double v = -(m - 1) * (m - 2) * (m - 3) / 6 * R(0) + m * (m - 2) * (m - 3) / 2 * R(1) - m * (m - 1) * (m - 3) / 2 * R(2) + m * (m - 1) * (m - 2) / 6 * R(3);
            lp = v * (1 - damp) + lp * damp;
            double e = 0;
            if (i < ne)
            { // rectangular string-velocity shape set by the pluck position, plus pick noise; zero mean
                e = (i < ne * pos ? 1 - pos : -pos) * (1 - noise) + rnd.Bi() * noise * 0.6;
            }
            ex += (e - ex) * hard;
            double y = lp * (i < off ? g0 : g1) + ex; d[i % size] = y; o[i] = (float)y;
        }
        int fade = Math.Min(200, n / 4); for (int i = 0; i < fade; i++) o[n - 1 - i] *= i / (float)fade;
        return o;
    }

    public static float[] SlapBass(Random r, double midi, double dur, double vel, bool pop, bool ghost)
    {
        double f = Hz(midi); if (ghost) dur = 0.035;
        var s = Pluck(r, f, dur, ghost ? 0.12 : pop ? 1.1 : 2.2, pop ? 0.18 : 0.30 - 0.1 * vel, pop ? 0.09 : 0.24, 0.35 + 0.5 * vel, ghost ? 0.03 : 0.07, pop ? 0.35 : 0.25);
        var hp = Biquad.HighPass(1800); var pk = new Svf(); double ph = 0;
        for (int i = 0; i < s.Length; i++)
        {
            double t = (double)i / SR; ph += Tau * f / SR;
            double clack = hp.P(r.Bi()) * Math.Exp(-t / (pop ? 0.006 : 0.004)) * (pop ? 0.9 : 0.5) * vel;
            double sub = ghost ? 0 : Math.Sin(ph) * Math.Min(1, t / 0.004) * Math.Exp(-t / (pop ? 0.18 : 0.5)) * (pop ? 0.35 : 0.62) * (t < dur ? 1 : Math.Exp(-(t - dur) / 0.015));
            pk.P(s[i], 500 + 3200 * vel * Math.Exp(-t / 0.09), 1.4);
            s[i] = (float)(Math.Tanh((pk.Low * 0.9 + s[i] * 0.35 + sub + clack) * 1.5) * vel * (ghost ? 0.55 : 1));
        }
        return s;
    }
    public static float[] FingerBass(Random r, double midi, double dur, double vel, double grit = 0)
    {
        double f = Hz(midi); var s = Pluck(r, f, dur, 2.6, 0.45 - grit * 0.25, 0.35 - 0.2 * grit, 0.18 + 0.2 * vel + grit * 0.4, 0.06, 0.12); double ph = 0;
        for (int i = 0; i < s.Length; i++)
        {
            double t = (double)i / SR; ph += Tau * f / SR;
            double sub = Math.Sin(ph) * Math.Min(1, t / 0.006) * Math.Exp(-t / 0.7) * 0.6 * (t < dur ? 1 : Math.Exp(-(t - dur) / 0.015));
            s[i] = (float)(Math.Tanh((s[i] + sub) * (1.2 + grit * 5)) * vel / (1 + grit * 0.6));
        }
        return s;
    }
    /// <summary>Clavinet: hard-struck short string, pickup comb, per-note envelope filter for the quack.</summary>
    public static float[] Clav(Random r, double midi, double dur, double vel, bool ghost)
    {
        if (ghost) { dur = 0.03; vel *= 0.5; }
        var s = Pluck(r, Hz(midi), dur, 1.3, 0.08, 0.12, 0.85, 0.025, 0.12); var f = new Svf(); var hp = Biquad.HighPass(230); double env = 0;
        for (int i = 0; i < s.Length; i++)
        {
            double t = (double)i / SR; env = Math.Min(1, t / 0.008) * Math.Exp(-t / 0.13);
            f.P(Math.Tanh(s[i] * 2), 650 + 3000 * vel * env, 2.6); s[i] = (float)(hp.P(f.Low * 0.8 + f.Band * 0.5) * vel);
        }
        return s;
    }
    /// <summary>Strummed guitar chord. Muted strums are mostly pick scratch.</summary>
    public static float[] Strum(Random r, double[] midi, double dur, double vel, bool muted, bool up)
    {
        var o = New(dur + 0.2); var hp = Biquad.HighPass(900);
        for (int k = 0; k < midi.Length; k++)
        {
            int off = (int)((up ? midi.Length - 1 - k : k) * 0.0035 * SR);
            var s = Pluck(r, Hz(midi[k]), muted ? 0.02 : dur, muted ? 0.05 : 1.6, muted ? 0.35 : 0.12, 0.15, 0.7, muted ? 0.03 : 0.06, muted ? 0.8 : 0.3);
            for (int i = 0; i < s.Length && i + off < o.Length; i++) o[i + off] += (float)(s[i] * vel / Math.Sqrt(midi.Length));
        }
        for (int i = 0; i < o.Length; i++) o[i] += (float)(hp.P(r.Bi()) * Math.Exp(-(double)i / SR / 0.012) * vel * (muted ? 0.35 : 0.12));
        return o;
    }
    /// <summary>Electric piano: two-operator FM body plus an inharmonic tine at the attack.</summary>
    public static float[] EPiano(double midi, double dur, double vel)
    {
        double f = Hz(midi), body = 1.9 - midi / 90; var o = New(dur + 0.25);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, w = Tau * f * t, idx = (0.35 + 1.5 * vel * vel) * Math.Exp(-t / 0.35);
            double v = Math.Sin(w + idx * Math.Sin(w * 1.0007)) * Math.Exp(-t / body) + 0.13 * vel * Math.Sin(w * 7.03 + 0.5 * Math.Sin(w * 3)) * Math.Exp(-t / 0.05)
                + 0.18 * Math.Sin(w * 2.001) * Math.Exp(-t / 0.6);
            double rel = t > dur ? Math.Exp(-(t - dur) / 0.06) : 1;
            o[i] = (float)(Math.Tanh(v * 1.1) * Math.Min(1, t / 0.002) * rel * vel);
        }
        return Fade(o);
    }
    static double Blep(double p, double dt) => p < dt ? 2 * p / dt - p / dt * p / dt - 1 : p > 1 - dt ? (p - 1) / dt * ((p - 1) / dt) + 2 * (p - 1) / dt + 1 : 0;
    static double Saw(ref double p, double f) { double dt = f / SR; p += dt; if (p >= 1) p -= 1; return 2 * p - 1 - Blep(p, dt); }

    /// <summary>Brass player pair: detuned saws, lip scoop, bright filter bite, delayed vibrato, optional fall-off.</summary>
    public static float[] Brass(Random r, double midi, double dur, double vel, bool fall = false, bool scoop = true)
    {
        double tail = fall ? 0.22 : 0.07; var o = New(dur + tail); double f0 = Hz(midi), p1 = r.NextDouble(), p2 = r.NextDouble(), p3 = r.NextDouble();
        var a = new Svf(); var b = new Svf(); double vibP = r.NextDouble() * Tau, det = 1 + 0.0035 + r.NextDouble() * 0.002; var bn = Biquad.BandPass(1800, 0.7);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, vib = Math.Sin(Tau * 5.4 * t + vibP) * 0.004 * Clamp((t - 0.22) / 0.2, 0, 1);
            double pit = 1 + vib - (scoop ? 0.035 * Math.Exp(-t / 0.022) : 0); if (t > dur && fall) pit *= Math.Pow(2, -(t - dur) / tail * 0.45);
            double f = f0 * pit, x = Saw(ref p1, f) + Saw(ref p2, f * det) * 0.7 + Saw(ref p3, f / det) * 0.7;
            double env = Math.Min(1, t / (0.03 - 0.015 * vel)) * (0.72 + 0.28 * Math.Exp(-t / 0.09)), rel = t > dur ? Math.Pow(1 - (t - dur) / tail, 1.5) : 1;
            double cut = Math.Min(9000, f0 * 1.3 + (1500 + 5000 * vel) * env * env * rel);
            a.P(x * 0.4 + bn.P(r.Bi()) * 0.1 * Math.Exp(-t / 0.03), cut, 0.8); b.P(a.Low, cut * 1.2, 0.8);
            o[i] = (float)(Math.Tanh(b.Low * 1.6) * env * rel * vel);
        }
        return Fade(o);
    }
    /// <summary>String-machine pad.</summary>
    public static float[] Pad(Random r, double midi, double dur, double vel, double att, double cut, double tremHz = 0)
    {
        var o = New(dur + 0.7); double f = Hz(midi), p1 = r.NextDouble(), p2 = r.NextDouble(), p3 = r.NextDouble(); var a = Biquad.LowPass(cut); var b = Biquad.LowPass(cut * 1.3);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, m = 1 + 0.003 * Math.Sin(Tau * 0.7 * t + midi), env = Math.Min(1, t / att) * (t > dur ? Math.Exp(-(t - dur) / 0.16) : 1);
            double x = Saw(ref p1, f * m) + Saw(ref p2, f * 1.006 / m) + Saw(ref p3, f * 0.994);
            if (tremHz > 0) env *= 0.55 + 0.45 * Math.Abs(Math.Sin(Math.PI * tremHz * t));
            o[i] = (float)(b.P(a.P(x)) * env * vel * 0.3);
        }
        return Fade(o);
    }
    public static float[] Organ(double midi, double dur, double vel, Random r)
    {
        var o = New(dur + 0.05); double f = Hz(midi); double[] h = { 0.5, 1, 1.5, 2, 3, 4 }, g = { 0.5, 0.9, 0.35, 0.6, 0.35, 0.2 }; var hp = Biquad.HighPass(2000);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, x = 0; for (int k = 0; k < 6; k++) x += g[k] * Math.Sin(Tau * f * h[k] * t + 0.12 * Math.Sin(Tau * 6.3 * t) * h[k]);
            double env = Math.Min(1, t / 0.004) * (t > dur ? Math.Max(0, 1 - (t - dur) / 0.03) : 1), perc = 0.5 * Math.Sin(Tau * f * 3 * t) * Math.Exp(-t / 0.12);
            o[i] = (float)(Math.Tanh((x * 0.5 + perc) * 1.4 + hp.P(r.Bi()) * Math.Exp(-t / 0.003) * 0.4) * env * vel);
        }
        return Fade(o);
    }
    /// <summary>Bamboo flute: near-sine tone with breath noise around the pitch, scoop and slow vibrato.</summary>
    public static float[] Flute(Random r, double midi, double dur, double vel)
    {
        var o = New(dur + 0.18); double f0 = Hz(midi), ph = 0; var bp = Biquad.BandPass(f0, 6); var bp2 = Biquad.BandPass(f0 * 2.6, 1.2);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, v = Math.Sin(Tau * 4.6 * t) * Clamp((t - 0.25) / 0.35, 0, 1), f = f0 * (1 + 0.006 * v - 0.03 * Math.Exp(-t / 0.045)); ph += Tau * f / SR;
            double env = Math.Min(1, t / 0.06) * (1 + 0.15 * v) * (t > dur ? Math.Exp(-(t - dur) / 0.045) : 1), n = r.Bi();
            double x = Math.Sin(ph) + 0.22 * Math.Sin(2 * ph) * vel + 0.1 * Math.Sin(3 * ph) + bp.P(n) * 1.1 + bp2.P(n) * (0.08 + 0.5 * Math.Exp(-t / 0.04));
            o[i] = (float)(x * env * vel * 0.6);
        }
        return Fade(o);
    }
    public static float[] Koto(Random r, double midi, double dur, double vel, bool bend)
    {
        var s = Pluck(r, Hz(midi), Math.Max(dur, 0.5), 1.8, 0.10, 0.1, 0.5 + 0.4 * vel, 0.2, 0.25, bend ? t => 1 + 0.0595 * (Clamp((t - 0.12) / 0.06, 0, 1) - Clamp((t - 0.3) / 0.08, 0, 1)) * 0.5 : t => 1 + 0.004 * Math.Exp(-t / 0.03));
        for (int i = 0; i < s.Length; i++) s[i] *= (float)vel; return s;
    }
    /// <summary>Dry electric string; send it through <see cref="Amp"/> at part level so chords intermodulate.</summary>
    public static float[] Electric(Random r, double midi, double dur, double vel, bool mute, bool vib, double slideFrom = 0)
    {
        Func<double, double> b = t => (1 + (vib ? 0.009 * Math.Sin(Tau * 5.8 * t) * Clamp((t - 0.12) / 0.2, 0, 1) : 0)) * (slideFrom != 0 ? Math.Pow(2, slideFrom / 12 * Math.Exp(-t / 0.03)) : 1);
        var s = Pluck(r, Hz(midi), mute ? Math.Min(dur, 0.075) : dur, mute ? 0.22 : 5, mute ? 0.42 : 0.06, 0.16, mute ? 0.45 : 0.75, mute ? 0.035 : 0.05, 0.25, vib || slideFrom != 0 ? b : null);
        for (int i = 0; i < s.Length; i++) s[i] *= (float)vel; return s;
    }
    /// <summary>One shouting or singing voice: buzzy source through three formants. kind 0 "oh", 1 "ah", 2 a short "hey".</summary>
    public static float[] Shout(Random r, double midi, double dur, double vel, int kind)
    {
        var o = New(dur + 0.12); double f0 = Hz(midi), p = r.NextDouble(), jit = 0, vibP = r.NextDouble() * Tau, size = 1 + r.Bi() * 0.07; var a = new Svf(); var b = new Svf(); var c = new Svf(); var hp = Biquad.HighPass(140);
        double[] f1 = { 480, 730, 560 }, f2 = { 860, 1180, 1750 }, f3 = { 2500, 2600, 2550 };
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, u = Math.Min(1, t / dur); jit += (r.Bi() - jit) * 0.004;
            double f = f0 * (1 + jit * 0.12 + 0.006 * Math.Sin(Tau * 5.2 * t + vibP) * Clamp((t - 0.2) / 0.3, 0, 1) - 0.06 * Math.Exp(-t / 0.035) - (kind == 2 ? 0.12 * u * u : 0));
            double breath = r.Bi() * (0.12 + (kind == 2 ? 0.8 : 0.3) * Math.Exp(-t / 0.03)), x = Saw(ref p, f) * 0.8 + breath, y = kind == 2 ? u : 0;
            a.P(x, (f1[kind] - 150 * y) * size, 5); b.P(x, (f2[kind] + 350 * y) * size, 7); c.P(x, f3[kind] * size, 7);
            double env = Math.Min(1, t / 0.025) * (t > dur ? Math.Exp(-(t - dur) / 0.03) : 1) * (kind == 2 ? 1 - 0.5 * u : 1);
            o[i] = (float)(Math.Tanh(hp.P(a.Band + b.Band * 0.75 + c.Band * 0.3 + a.Low * 0.15) * 1.8) * env * vel);
        }
        return Fade(o);
    }
    static float[] Fade(float[] o) { int n = Math.Min(160, o.Length / 4); for (int i = 0; i < n; i++) o[o.Length - 1 - i] *= i / (float)n; return o; }

    // ---- drums ----
    public static float[] Kick(Random r, double vel, bool metal)
    {
        var o = New(metal ? 0.22 : 0.34); double ph = 0; var bp = Biquad.BandPass(metal ? 3600 : 2200, 0.8);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR; ph += Tau * ((metal ? 56 : 50) + (metal ? 210 : 130) * Math.Exp(-t / (metal ? 0.011 : 0.022))) / SR;
            o[i] = (float)(Math.Tanh((Math.Sin(ph) * Math.Exp(-t / (metal ? 0.065 : 0.11)) + bp.P(r.Bi()) * Math.Exp(-t / 0.004) * (metal ? 1.6 : 0.6) * vel) * 1.7) * vel);
        }
        return Fade(o);
    }
    public static float[] Snare(Random r, double vel, bool metal, bool ghost = false)
    {
        var o = New(metal ? 0.34 : 0.24); double f = (metal ? 178 : 208) * (1 + r.Bi() * 0.01), p1 = 0, p2 = 0; var hp = Biquad.HighPass(ghost ? 2400 : 1300); var lp = Biquad.LowPass(ghost ? 6500 : 11000);
        double dn = ghost ? 0.035 : metal ? 0.12 : 0.075;
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, sw = 1 + 0.5 * Math.Exp(-t / 0.008); p1 += Tau * f * sw / SR; p2 += Tau * f * 1.79 * sw / SR;
            double body = (Math.Sin(p1) + 0.55 * Math.Sin(p2)) * Math.Exp(-t / (metal ? 0.07 : 0.05)) * (ghost ? 0.4 : 0.8), n = lp.P(hp.P(r.Bi())) * (Math.Exp(-t / dn) * 0.7 + Math.Exp(-t / 0.006) * 0.6);
            o[i] = (float)(Math.Tanh((body + n) * 1.6) * vel);
        }
        return Fade(o);
    }
    static readonly double[] MetalF = { 2050, 3070, 3690, 4560, 5420, 6830 };
    static double Clang(double t, double k) { double x = 0; foreach (var f in MetalF) x += Math.Sin(Tau * f * k * t) > 0 ? 1 : -1; return x / 6; }
    /// <summary>kind: 0 closed hat, 1 open hat, 2 crash, 3 ride.</summary>
    public static float[] Cymbal(Random r, double vel, int kind)
    {
        double[] len = { 0.09, 0.4, 2.2, 0.9 }, dec = { 0.022, 0.13, 0.6, 0.28 }, hpf = { 6800, 6300, 3200, 4800 };
        var o = New(len[kind]); var a = Biquad.HighPass(hpf[kind]); var b = Biquad.HighPass(hpf[kind]); double k = 1 + r.Bi() * 0.01;
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, x = Clang(t, kind == 2 ? k * 0.83 : k) * (kind == 2 ? 0.35 : 0.6) + r.Bi() * (kind == 3 ? 0.25 : 0.7);
            double y = b.P(a.P(x)) * Math.Exp(-t / dec[kind]) * (kind == 2 ? 1 + Math.Exp(-t / 0.05) : 1);
            if (kind == 3) y += (Math.Sin(Tau * 3150 * t) + 0.6 * Math.Sin(Tau * 4730 * t)) * 0.12 * Math.Exp(-t / 0.12);
            o[i] = (float)(y * vel * (0.7 + 0.3 * vel));
        }
        return Fade(o);
    }
    public static float[] Tom(Random r, double hz, double vel, double dec = 0.16, double slap = 0.25)
    {
        var o = New(dec * 4); double ph = 0; var bp = Biquad.BandPass(hz * 9, 0.8);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR; ph += Tau * hz * (1 + 0.45 * Math.Exp(-t / 0.03)) / SR;
            o[i] = (float)(Math.Tanh((Math.Sin(ph) + 0.25 * Math.Sin(ph * 1.59)) * Math.Exp(-t / dec) * 1.4 + bp.P(r.Bi()) * Math.Exp(-t / 0.008) * slap * 3) * vel);
        }
        return Fade(o);
    }
    public static float[] Shaker(Random r, double vel)
    {
        var o = New(0.09); var bp = Biquad.BandPass(7200, 0.9);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; o[i] = (float)(bp.P(r.Bi()) * Math.Min(1, t / 0.014) * Math.Exp(-t / 0.022) * vel); }
        return Fade(o);
    }
    public static float[] Block(double hz, double vel, double dec = 0.025)
    {
        var o = New(dec * 6);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; o[i] = (float)((Math.Sin(Tau * hz * t) + 0.6 * Math.Sin(Tau * hz * 1.51 * t)) * Math.Exp(-t / dec) * vel * Math.Min(1, t / 0.0006)); }
        return Fade(o);
    }
}

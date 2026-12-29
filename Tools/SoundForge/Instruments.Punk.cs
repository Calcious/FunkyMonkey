using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Punk Rat's borrowed gear: a cheap guitar with a hard pick, a picked bass, a tight kit, two sticks, a shamisen and a radio that has seen better days. All return a mono note.</summary>
public static class Pnk
{
    const double Tau = Math.PI * 2;
    static float[] New(double sec) => new float[Math.Max(8, (int)(sec * SR))];
    static float[] Fade(float[] o, int n = 160) { n = Math.Min(n, o.Length / 4); for (int i = 0; i < n; i++) o[o.Length - 1 - i] *= i / (float)n; return o; }

    /// <summary>One string hit down hard close to the bridge: thin, bright, with the scrape of the pick in front. Dry; send it through <see cref="PunkAmp"/>.</summary>
    public static float[] String(Random r, double midi, double dur, double vel, bool dead = false, double slide = 0)
    {
        double sharp = 0.0025 * vel; Func<double, double> bend = t => (1 + sharp * Math.Exp(-t / 0.03)) * (slide == 0 ? 1 : Math.Pow(2, slide / 12 * Clamp(t / dur, 0, 1)));
        var s = Ins.Pluck(r, Hz(midi), dead ? 0.024 : dur, dead ? 0.05 : 3.5, dead ? 0.35 : 0.045, 0.09, 0.92, dead ? 0.02 : 0.03, dead ? 0.75 : 0.3, bend); var pick = Biquad.BandPass(3400, 0.9);
        for (int i = 0; i < s.Length; i++) { double t = (double)i / SR; s[i] = (float)((s[i] + pick.P(r.Bi()) * Math.Exp(-t / 0.0035) * 0.8) * vel); }
        return s;
    }
    /// <summary>Bass played with a pick: a click, a growl in the middle, and just enough bottom. It carries the tune, so it has to be heard, not felt.</summary>
    public static float[] Bass(Random r, double midi, double dur, double vel, double grit = 0.6)
    {
        double f = Hz(midi), p = 0; var s = Ins.Pluck(r, f, dur, 2.4, 0.16, 0.12, 0.6 + 0.25 * vel, 0.04, 0.22); var mid = Biquad.Peak(950, 0.8, 7); var pick = Biquad.BandPass(2600, 0.8); var lp = Biquad.LowPass(5200);
        for (int i = 0; i < s.Length; i++)
        {
            double t = (double)i / SR; p += Tau * f / SR; double sub = Math.Sin(p) * Math.Min(1, t / 0.005) * Math.Exp(-t / 0.6) * 0.5 * (t < dur ? 1 : Math.Exp(-(t - dur) / 0.012));
            s[i] = (float)(lp.P(Math.Tanh((mid.P(s[i]) * 0.75 + pick.P(r.Bi()) * Math.Exp(-t / 0.004) * 0.5) * (1.3 + 3 * grit)) * 0.6 + sub) * vel);
        }
        return Fade(s);
    }
    /// <summary>Shamisen: the plectrum strikes string and skin at once. Short, nasal, with a buzz that outlives the attack. bend = semitones it is pulled up and let go.</summary>
    public static float[] Shamisen(Random r, double midi, double dur, double vel, double bend = 0)
    {
        double f = Hz(midi); Func<double, double> b = t => (1 + 0.004 * Math.Exp(-t / 0.02)) * Math.Pow(2, bend / 12 * Clamp((t - 0.05) / 0.05, 0, 1) * (1 - Clamp((t - 0.17) / 0.08, 0, 1)));
        var s = Ins.Pluck(r, f, Math.Max(dur, 0.09), 0.85, 0.1, 0.055, 0.9, 0.06, 0.25, b); var skin = Biquad.BandPass(620, 1.6); var slap = Biquad.BandPass(2900, 0.8); var body = Biquad.Peak(1250, 1, 6); var hp = Biquad.HighPass(170);
        for (int i = 0; i < s.Length; i++)
        {
            double t = (double)i / SR, n = r.Bi(), x = s[i], buzz = Math.Tanh(x * 7) * 0.22 * Math.Min(1, t / 0.02);   // sawari: the string rattles against the neck
            s[i] = (float)(hp.P(body.P(x * 0.85 + buzz) + skin.P(n) * Math.Exp(-t / 0.016) * 1.9 * vel + slap.P(n) * Math.Exp(-t / 0.004) * 0.9 * vel) * vel);
        }
        return Fade(s);
    }
    /// <summary>Tight, high and dry, with the garage behind it gone in a blink.</summary>
    public static float[] Snare(Random r, double vel, bool ghost = false)
    {
        var o = New(ghost ? 0.09 : 0.21); double p = 0, q = 0, k = 1 + r.Bi() * 0.012; var hp = Biquad.HighPass(1500); var lp = Biquad.LowPass(11500); var box = Biquad.BandPass(900, 0.8);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, n = r.Bi(), sw = 1 + 0.55 * Math.Exp(-t / 0.007); p += Tau * 226 * k * sw / SR; q += Tau * 398 * k * sw / SR;
            double body = (Math.Sin(p) + 0.6 * Math.Sin(q)) * Math.Exp(-t / 0.042), wires = lp.P(hp.P(n)) * (0.6 * Math.Exp(-t / 0.05) + 0.9 * Math.Exp(-t / 0.005)), room = box.P(n) * 0.55 * Math.Exp(-t / 0.06);
            o[i] = (float)(Math.Tanh((body * 0.95 + wires + room) * 1.9) * vel * (ghost ? 0.7 : 1));
        }
        return Fade(o);
    }
    /// <summary>Small bass drum with a hard beater: over before the next one.</summary>
    public static float[] Kick(Random r, double vel)
    {
        var o = New(0.2); double p = 0; var bp = Biquad.BandPass(2900, 0.8);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * (61 + 150 * Math.Exp(-t / 0.014)) / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) * Math.Exp(-t / 0.06) + bp.P(r.Bi()) * Math.Exp(-t / 0.004) * 1.2 * vel) * 1.8) * vel); }
        return Fade(o);
    }
    /// <summary>Two drumsticks: one, two, three, four.</summary>
    public static float[] Sticks(Random r, double vel)
    {
        var o = New(0.09); double k = 1 + 0.03 * r.Bi(); var bp = Biquad.BandPass(4200, 0.8);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; o[i] = (float)((Math.Sin(Tau * 1720 * k * t) * Math.Exp(-t / 0.012) + 0.7 * Math.Sin(Tau * 2890 * k * t) * Math.Exp(-t / 0.008) + bp.P(r.Bi()) * Math.Exp(-t / 0.003) * 0.9) * vel * Math.Min(1, t / 0.0004)); }
        return Fade(o);
    }
    /// <summary>A drop falling into standing water, tuned: the pitch swings up onto the note.</summary>
    public static float[] Drip(double midi, double vel)
    {
        var o = New(0.4); double p = 0, f = Hz(midi);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * f * (1 - 0.45 * Math.Exp(-t / 0.012)) / SR; o[i] = (float)((Math.Sin(p) + 0.15 * Math.Sin(2 * p)) * Math.Min(1, t / 0.002) * Math.Exp(-t / 0.075) * vel); }
        return Fade(o);
    }
    /// <summary>A burning fuse: a thin hiss with grains spitting out of it. burn = how much hotter it gets towards the end.</summary>
    public static float[] Fuse(Random r, double dur, double vel, double burn = 0.8)
    {
        var o = New(dur); var hp = Biquad.HighPass(4800); var bp = Biquad.BandPass(6800, 1.4); double grain = 0, flick = 0.6;
        for (int i = 0; i < o.Length; i++)
        {
            double u = (double)i / o.Length, n = r.Bi(); if (r.NextDouble() < (45 + 110 * u * burn) / SR) grain = 0.6 + r.NextDouble(); grain *= 0.9935; flick += (r.NextDouble() - flick) * 0.003;
            o[i] = (float)((hp.P(n) * (0.22 + 0.35 * flick) + bp.P(n) * grain * 1.9) * (1 - burn * 0.5 + burn * 0.7 * u) * Math.Min(1, i / (0.012 * SR)) * vel);
        }
        return Fade(o, 640);
    }
    /// <summary>A power chord through the amp, for sound effects.</summary>
    public static float[] Chord(Random r, double[] midi, double dur, double drive = 34, double slide = 0, double bright = 5400, bool dead = false, double decay = 9)
    {
        var o = New(dur + 0.09); for (int k = 0; k < midi.Length; k++) { var s = String(r, midi[k] + r.Gauss() * 0.03, dur, k == 0 ? 1 : 0.75, dead, slide); int at = (int)(k * 0.0014 * SR); for (int i = 0; i < s.Length && at + i < o.Length; i++) o[at + i] += s[i]; }
        var amp = new PunkAmp(drive, bright); Run(o, false, amp.P); for (int i = 0; i < o.Length; i++) o[i] *= (float)Math.Exp(-i / (decay * SR)); return Fade(o, 900);
    }
}

/// <summary>
/// A small amplifier turned all the way up. Unlike <see cref="Amp"/> (tight and scooped, for the goat) it throws away the low end first, pushes the middle, clips twice, and barks through a cheap 
/// speaker with a bump at 1.8 and 3.4 kHz: the buzz stays on top instead of underneath.
/// </summary>
public sealed class PunkAmp
{
    readonly double drive; readonly Biquad pre = Biquad.HighPass(150), push = Biquad.Peak(1300, 0.6, 7), between = Biquad.HighPass(130, 0.7, 128000); readonly Biquad[] up = new Biquad[3], down = new Biquad[3], cab;
    double dcX, dcY;
    public PunkAmp(double drive, double bright = 5400, double honk = 1800)
    {
        this.drive = drive; double[] q = { 0.518, 0.707, 1.932 };
        for (int i = 0; i < 3; i++) { up[i] = Biquad.LowPass(12500, q[i], 128000); down[i] = Biquad.LowPass(12500, q[i], 128000); }
        cab = new[] { Biquad.HighPass(105, 0.8), Biquad.Peak(210, 1, 2.5), Biquad.Peak(520, 1, -3), Biquad.Peak(honk, 1, 4), Biquad.Peak(3400, 1.3, 4.5), Biquad.LowPass(bright, 0.95), Biquad.LowPass(bright * 1.25, 0.6) };
    }
    public double P(double x)
    {
        x = push.P(pre.P(x)) * drive; double o = 0;
        for (int k = 0; k < 4; k++)
        {
            double v = k == 0 ? x * 4 : 0; foreach (var b in up) v = b.P(v); v = Math.Tanh(v * 0.7 + 0.25); v = between.P(v) * 3.2; v = v > 0 ? Math.Tanh(v) : 1.15 * Math.Tanh(v * 0.85); foreach (var b in down) v = b.P(v); if (k == 0) o = v;
        }
        double y = o - dcX + 0.997 * dcY; dcX = o; dcY = y; foreach (var b in cab) y = b.P(y); return y;
    }
}

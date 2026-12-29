using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>MC Bamboo's crate of records: a round kick, a fat snare in a room, upright bass, an old piano, and a turntable that really turns. All return a mono note.</summary>
public static class Bap
{
    const double Tau = Math.PI * 2;
    static float[] New(double sec) => new float[Math.Max(8, (int)(sec * SR))];
    static float[] Fade(float[] o, int n = 160) { n = Math.Min(n, o.Length / 4); for (int i = 0; i < n; i++) o[o.Length - 1 - i] *= i / (float)n; return o; }

    /// <summary>Heavy and round: the weight is the long 54 Hz tail, the click is felt more than heard.</summary>
    public static float[] Kick(Random r, double vel)
    {
        var o = New(0.42); double p = 0; var click = Biquad.BandPass(1500, 0.7);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * (54 + 85 * Math.Exp(-t / 0.024)) / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) * Math.Exp(-t / 0.125) + click.P(r.Bi()) * Math.Exp(-t / 0.005) * 0.9 * vel) * 1.9) * vel); }
        return Fade(o, 640);
    }
    /// <summary>Fat snare: low drum, crisp wires, no tail of its own. <see cref="Room"/> is the tail.</summary>
    public static float[] Snare(Random r, double vel, bool ghost = false)
    {
        var o = New(ghost ? 0.12 : 0.26); double p = 0, q = 0, k = 1 + r.Bi() * 0.012; var hp = Biquad.HighPass(ghost ? 1700 : 1000); var lp = Biquad.LowPass(ghost ? 6000 : 9500); var mid = Biquad.BandPass(1150, 0.7);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, n = r.Bi(), sw = 1 + 0.7 * Math.Exp(-t / 0.008); p += Tau * 182 * k * sw / SR; q += Tau * 318 * k * sw / SR;
            double body = (Math.Sin(p) + 0.5 * Math.Sin(q)) * Math.Exp(-t / (ghost ? 0.025 : 0.062)) * (ghost ? 0.35 : 1), wires = lp.P(hp.P(n)) * (0.55 * Math.Exp(-t / (ghost ? 0.03 : 0.07)) + 0.8 * Math.Exp(-t / 0.006)) + mid.P(n) * 0.9 * Math.Exp(-t / 0.035);
            o[i] = (float)(Math.Tanh((body + wires) * 1.7) * vel);
        }
        return Fade(o);
    }
    /// <summary>The room behind the snare, squeezed like on an old record: it blooms a little late. Call it once per side.</summary>
    public static float[] Room(Random r, double vel, double tail = 0.11)
    {
        var o = New(tail * 4); var hp = Biquad.HighPass(420); var lp = Biquad.LowPass(5200);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; o[i] = (float)(lp.P(hp.P(r.Bi())) * Math.Min(1, t / 0.012) * Math.Exp(-t / tail) * vel); }
        return Fade(o);
    }
    /// <summary>Upright bass: a soft thumb, a wooden body and a slow growl. slide = semitones it starts away from its note.</summary>
    public static float[] Upright(Random r, double midi, double dur, double vel, double slide = 0, double fall = 0)
    {
        double f = Hz(midi); Func<double, double> bend = t => Math.Pow(2, (slide * Math.Exp(-Math.Pow(t / 0.075, 2)) - fall * Math.Pow(Clamp(t / dur, 0, 1), 5)) / 12);
        var s = Ins.Pluck(r, f, dur, 1.9, 0.42 - 0.12 * vel, 0.3, 0.2 + 0.25 * vel, 0.07, 0.15, slide != 0 || fall != 0 ? bend : null); double p = 0; var a = Biquad.Peak(115, 1.2, 4); var b = Biquad.Peak(260, 1.4, 3); var thumb = Biquad.BandPass(700, 0.8);
        for (int i = 0; i < s.Length; i++)
        {
            double t = (double)i / SR; p += Tau * f * bend(t) / SR; double sub = Math.Sin(p) * Math.Min(1, t / 0.008) * Math.Exp(-t / 0.55) * 0.6 * (t < dur ? 1 : Math.Exp(-(t - dur) / 0.015));
            s[i] = (float)(Math.Tanh((b.P(a.P(s[i])) * 0.8 + sub + thumb.P(r.Bi()) * Math.Exp(-t / 0.007) * 0.35 * vel) * 1.5) * vel);
        }
        return Fade(s);
    }
    /// <summary>Upright piano, a little tired: stiff strings in pairs that are not quite together.</summary>
    public static float[] Piano(Random r, double midi, double dur, double vel)
    {
        var o = New(dur + 0.12); double f = Hz(midi), body = 1.7 * Math.Exp(-(midi - 60) / 30), bright = 0.42 - 0.24 * vel; var felt = Biquad.BandPass(900, 0.6); int parts = 0; var w = new double[9]; var a = new double[9]; var ph = new double[9];
        for (int k = 1; k <= 9; k++) { double fk = f * k * Math.Sqrt(1 + 0.00022 * k * k); if (fk > 11000) break; w[parts] = fk; a[parts] = Math.Exp(-bright * (k - 1)) / Math.Sqrt(k) * (0.35 + Math.Abs(Math.Sin(Math.PI * k * 0.13))); ph[parts++] = r.NextDouble() * 0.6; }
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, x = 0; for (int k = 0; k < parts; k++) { double e = Math.Exp(-t / (body / (1 + 0.45 * k))) * 0.45 + Math.Exp(-t / (0.16 * body + 0.02)) * 0.55; x += a[k] * e * (Math.Sin(Tau * w[k] * t + ph[k]) + 0.6 * Math.Sin(Tau * w[k] * 1.0009 * t)); }
            o[i] = (float)(Math.Tanh((x * 0.55 + felt.P(r.Bi()) * Math.Exp(-t / 0.006) * 0.8) * (0.8 + 0.6 * vel)) * Math.Min(1, t / 0.0012) * (t > dur ? Math.Exp(-(t - dur) / 0.03) : 1) * vel);
        }
        return Fade(o);
    }
    /// <summary>Plays a recording at another speed, as a sampler does: the pitch, the attack and the voice all move together.</summary>
    public static float[] Speed(float[] x, double semis)
    {
        double k = Math.Pow(2, semis / 12); var o = new float[Math.Max(8, (int)((x.Length - 2) / k))];
        for (int i = 0; i < o.Length; i++) { double p = i * k; int j = (int)p; double f = p - j; o[i] = (float)(x[j] * (1 - f) + x[j + 1] * f); }
        return Fade(o, 60);
    }
    /// <summary>
    /// One slice from an old record: a chord played low and spun up, with the hiss of its groove, cut off by the sampler. kind p piano, r electric piano, h horns, a everything.
    /// </summary>
    public static float[] Chop(Random r, double[] midi, double dur, double vel, char kind = 'p', double up = 4)
    {
        double k = Math.Pow(2, up / 12), len = dur * k; var o = New(len + 0.02); void Mix(float[] s, double g, double at = 0) { int d = (int)(at * SR); for (int i = 0; i < s.Length && i + d < o.Length; i++) o[i + d] += (float)(s[i] * g); }
        for (int i = 0; i < midi.Length; i++)
        {
            double m = midi[i] - up, g = 1 / Math.Sqrt(midi.Length), at = i * 0.004; if (kind is 'p' or 'a') Mix(Piano(r, m, len, vel), g, at); if (kind == 'r') Mix(Ins.EPiano(m, len, vel * 0.8), g, at);
            if (kind is 'h' or 'a') { Mix(Ins.Brass(r, m, Math.Max(0.05, len - 0.07), vel), g * 0.75, r.NextDouble() * 0.008); Mix(Ins.Brass(r, m - (i == 0 ? 12 : 0), Math.Max(0.05, len - 0.07), vel), g * 0.45, r.NextDouble() * 0.012); }
        }
        var hiss = Biquad.BandPass(3000, 0.4); for (int i = 0; i < o.Length; i++) o[i] = (float)(Math.Tanh(o[i] * 1.3) + hiss.P(r.Bi()) * 0.018 * vel); var y = Speed(o, up); return Fade(y, 220);
    }
    /// <summary>What sits under the needle: a chord, a shouted "ah" and noise, rich enough to speak at any speed.</summary>
    static float[] Groove(Random r, double midi)
    {
        var o = New(1.3); var v = Ins.Shout(r, midi, 1.2, 1, 1); var b = Ins.Brass(r, midi, 1.2, 1, false, false); var c = Ins.Brass(r, midi + 7, 1.2, 0.8, false, false); var bp = Biquad.BandPass(2100, 0.8);
        for (int i = 0; i < o.Length; i++) o[i] = (float)Math.Tanh((i < v.Length ? v[i] : 0) * 0.9 + (i < b.Length ? b[i] : 0) * 0.5 + (i < c.Length ? c[i] : 0) * 0.35 + bp.P(r.Bi()) * 0.7); return o;
    }
    /// <summary>
    /// A record under a hand. Each stroke is (seconds, speed): positive pushes forward, negative pulls back, zero is a rest with the fader shut. The hand speeds up and slows down inside every stroke,
    /// so pitch, brightness and loudness bend together. That bend is the scratch.
    /// </summary>
    public static float[] Scratch(Random r, double midi, params (double sec, double rate)[] strokes)
    {
        var src = Groove(r, midi); var o = New(strokes.Sum(s => s.sec) + 0.01); double pos = 0.35 * SR; int at = 0; var hp = Biquad.HighPass(220); var air = Biquad.BandPass(3400, 0.7);
        foreach (var (sec, rate) in strokes)
        {
            int n = (int)(sec * SR); if (rate != 0) for (int i = 0; i < n && at + i < o.Length; i++)
            {
                double u = i / (double)n, v = rate * Math.Pow(Math.Sin(Math.PI * u), 0.75), s = 0; for (int k = 0; k < 4; k++) { pos += v / 4; double q = ((pos % src.Length) + src.Length) % src.Length; int j = (int)q; double f = q - j; s += (src[j] * (1 - f) + src[(j + 1) % src.Length] * f) / 4; } // four steps a sample: fast strokes do not alias
                double a = Math.Abs(v); o[at + i] = (float)(hp.P(Math.Tanh(s * 1.6) + air.P(r.Bi()) * 0.22 * a) * Math.Min(1, a * 1.3) * Math.Min(1, Math.Min(i, n - 1 - i) / 50.0));
            }
            at += n;
        }
        return Fade(o);
    }
    /// <summary>Wheels over a rail joint: two short dull clanks of iron.</summary>
    public static float[] Rail(Random r, double vel, double pitch = 1)
    {
        var o = New(0.1); var bp = Biquad.BandPass(5200 * pitch, 0.7); double[] f = { 1870, 2930, 4310 };
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, x = 0; foreach (double h in f) x += Math.Sin(Tau * h * pitch * t); o[i] = (float)((x * 0.16 * Math.Exp(-t / 0.013) + bp.P(r.Bi()) * 1.5 * Math.Exp(-t / 0.012)) * Math.Min(1, t / 0.001) * vel); }
        return Fade(o);
    }
    /// <summary>Paint leaving the can: a narrow jet that flutters.</summary>
    public static float[] Spray(Random r, double dur, double vel)
    {
        var o = New(dur); var a = Biquad.HighPass(3200); var b = Biquad.Peak(6200, 1.2, 8); double j = 0;
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; j += (r.Bi() - j) * 0.01; o[i] = (float)(b.P(a.P(r.Bi())) * 0.4 * Math.Min(1, t / 0.006) * Math.Min(1, (dur - t) / 0.02) * (1 + 3 * j) * vel); }
        return o;
    }
    /// <summary>Sampler and tape: band limits, soft clipping and every second sample thrown away.</summary>
    public static Func<double, double> Dust(double lo, double hi, double drive)
    {
        var a = Biquad.HighPass(lo); var b = Biquad.LowPass(hi); var c = Biquad.LowPass(hi * 1.15); double held = 0; bool odd = false;
        return x => { x = Math.Tanh(b.P(a.P(x)) * drive) / drive; odd = !odd; if (odd) held = x; return c.P(held); };
    }
}

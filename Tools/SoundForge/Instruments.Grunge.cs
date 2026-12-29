using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Kurt Crowbain's rig: slack strings, a howling amplifier and a rattling snare.</summary>
public static class Gru
{
    const double Tau = Math.PI * 2;
    /// <summary>A slack string hit too hard: it starts sharp and sinks to its note. Dry; send it through <see cref="Amp"/>.</summary>
    public static float[] Slack(Random r, double midi, double dur, double vel, bool choke = false, double slide = 0)
    {
        double sharp = 0.004 + 0.006 * vel; var s = Ins.Pluck(r, Hz(midi), choke ? 0.028 : dur, choke ? 0.05 : 4, choke ? 0.4 : 0.09, 0.2, 0.7, choke ? 0.02 : 0.09, choke ? 0.75 : 0.35,
            t => (1 + sharp * Math.Exp(-t / 0.07)) * (slide == 0 ? 1 : Math.Pow(2, slide / 12 * Clamp(t / dur, 0, 1))));
        for (int i = 0; i < s.Length; i++) s[i] *= (float)vel; return s;
    }
    /// <summary>Clean electric string for the chorus pedal: round, a little nasal, long ring.</summary>
    public static float[] Clean(Random r, double midi, double dur, double vel)
    { var s = Ins.Pluck(r, Hz(midi), dur, 3.4, 0.14, 0.17, 0.35 + 0.35 * vel, 0.25, 0.18); for (int i = 0; i < s.Length; i++) s[i] *= (float)vel; return s; }
    /// <summary>
    /// Amplifier feedback: a sustained near-sine that creeps in, trembles, and tips over into its octave and twelfth. from = note it glides from (0 = none), bloom 0..1 = how far it tips.
    /// </summary>
    public static float[] Howl(Random r, double midi, double dur, double vel, double att = 0.5, double rel = 0.4, double bloom = 0.7, double from = 0, double glide = 0.25)
    {
        var o = new float[(int)((dur + rel) * SR)]; double p = r.NextDouble() * Tau, vp = r.NextDouble() * Tau, j = 0;
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, u = Clamp(t / dur, 0, 1), b = bloom * u * u * (3 - 2 * u); j += (r.Bi() - j) * 0.002;
            double off = from == 0 ? 0 : (from - midi) * (1 - Smooth(t / glide)), f = Hz(midi + off) * (1 + 0.005 * Math.Sin(Tau * 4.6 * t + vp) * Clamp((t - 0.3) / 0.8, 0, 1) + j * 0.03); p += Tau * f / SR;
            double x = Math.Sin(p) * (1 - 0.65 * b) + Math.Sin(2 * p) * (0.12 + 0.6 * b) + Math.Sin(3 * p) * (0.05 + 0.4 * b) + Math.Sin(5 * p) * 0.08 * b;
            double env = Smooth(t / att) * (t > dur ? Smooth(1 - (t - dur) / rel) : 1); o[i] = (float)(Math.Tanh(x * 1.5) * env * (1 + j * 1.5) * vel * 0.7);
        }
        return o;
    }
    public static double Smooth(double u) { u = Clamp(u, 0, 1); return u * u * (3 - 2 * u); }
    /// <summary>Cheap snare in a big empty hall: long rattling wires and a boxy drum under them.</summary>
    public static float[] Snare(Random r, double vel)
    {
        var o = new float[(int)(0.46 * SR)]; double p = 0, q = 0, k = 1 + r.Bi() * 0.015; var hp = Biquad.HighPass(900); var lp = Biquad.LowPass(7800); var box = Biquad.BandPass(520, 0.9);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, n = r.Bi(), sw = 1 + 0.6 * Math.Exp(-t / 0.01); p += Tau * 168 * k * sw / SR; q += Tau * 287 * k * sw / SR;
            double body = (Math.Sin(p) + 0.5 * Math.Sin(q)) * Math.Exp(-t / 0.085), wires = lp.P(hp.P(n)) * (0.5 * Math.Exp(-t / 0.13) + 0.6 * Math.Exp(-t / 0.01)), room = box.P(n) * 0.7 * Math.Exp(-t / 0.16);
            o[i] = (float)(Math.Tanh((body * 0.9 + wires + room) * 1.7) * vel * Math.Min(1, (o.Length - 1 - i) / 800.0));
        }
        return o;
    }
}

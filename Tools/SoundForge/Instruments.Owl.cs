using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Emo Owl's band. Built anew because the older instruments have three habits a slow, open song cannot hide: every note of a kind has the same tone, sustained notes only fade, and nothing stands in a room.
/// Here a string swings in two planes and blooms, drums change color with the blow and are never the same twice in a row, and bowed strings, choir and piano move while they ring. All return a mono note.
/// </summary>
public static class Owl
{
    const double Tau = Math.PI * 2;
    static float[] New(double sec) => new float[Math.Max(16, (int)(sec * SR))];
    static float[] Fade(float[] o, int n = 240) { n = Math.Min(n, o.Length / 4); for (int i = 0; i < n; i++) o[o.Length - 1 - i] *= i / (float)n; return o; }
    static double Blep(double p, double dt) => p < dt ? 2 * p / dt - p / dt * p / dt - 1 : p > 1 - dt ? (p - 1) / dt * ((p - 1) / dt) + 2 * (p - 1) / dt + 1 : 0;
    static double Saw(ref double p, double f) { double dt = f / SR; p += dt; if (p >= 1) p -= 1; return 2 * p - 1 - Blep(p, dt); }

    /// <summary>A bank of ringing partials, the cheap way: each is a two-step recursion that decays on its own.</summary>
    public static void Ring(float[] o, double f, double amp, double dec, double phase = 0)
    {
        if (f > SR * 0.46 || amp == 0) return; double w = Tau * f / SR, q = Math.Exp(-1 / (dec * SR)), c = 2 * q * Math.Cos(w), d = q * q, y1 = Math.Sin(phase - w) / q, y2 = Math.Sin(phase - 2 * w) / d;
        for (int i = 0; i < o.Length; i++) { double y = c * y1 - d * y2; y2 = y1; y1 = y; o[i] += (float)(amp * y); }
    }

    // ---------- strings that are picked ----------
    /// <summary>
    /// One electric string. It swings in two planes a hair apart, so it blooms and beats like a real one. The harder it is hit the brighter it is, and the pick is heard first.
    /// mute = how much of the hand lies on the bridge (0 none, 1 dead). tone 0 neck to 1 bridge. bend = pitch factor over time.
    /// </summary>
    public static float[] String(Random r, double midi, double dur, double vel, double mute = 0, double tone = 0.5, Func<double, double> bend = null, double pick = 1)
    {
        double f = Hz(midi), pos = Lerp(0.24, 0.1, tone), t60 = mute > 0 ? Lerp(0.6, 0.14, mute) : Clamp(7 * Math.Pow(2, -(midi - 45) / 26), 2.2, 8), damp = mute > 0 ? Lerp(0.24, 0.42, mute) : Lerp(0.2, 0.045, tone * (0.45 + 0.55 * vel));
        double hard = mute > 0 ? 0.35 + 0.3 * vel : Lerp(0.3, 0.92, tone * 0.5 + vel * 0.5), sharp = 0.0022 * vel, rel = mute > 0 ? 0.03 : 0.05; Func<double, double> b = t => (1 + sharp * Math.Exp(-t / 0.035)) * (bend == null ? 1 : bend(t));
        var o = Ins.Pluck(r, f * 1.0002, dur, t60, damp, pos, hard, rel, 0.16, b); var c = Ins.Pluck(r, f * 0.9998, dur, t60 * 0.55, Math.Min(0.5, damp * 1.35), pos + 0.07, hard * 0.75, rel, 0.16, b); int n = Math.Min(o.Length, c.Length);
        for (int i = 0; i < n; i++) o[i] = o[i] * 0.68f + c[i] * 0.45f; var bp = Biquad.BandPass(2300 + 500 * r.Bi(), 0.8); int np = Math.Min(n, SR / 40);
        for (int i = 0; i < np; i++) o[i] += (float)(bp.P(r.Bi()) * Math.Exp(-i / (0.0035 * SR)) * (0.3 + 0.7 * vel) * 0.7 * pick);
        if (mute > 0) for (int i = 0; i < n; i++) { double t = (double)i / SR; o[i] += (float)(Math.Sin(Tau * 104 * t) * Math.Exp(-t / 0.028) * mute * 0.35); }
        for (int i = 0; i < o.Length; i++) o[i] *= (float)vel; return o;
    }
    /// <summary>Pitch of a singing hand: slides or bends up into the note, and a vibrato that waits before it starts and is never quite regular.</summary>
    public static Func<double, double> Hand(Random r, double from, double glide, double depth, double after = 0.22)
    {
        double hz = 5.1 + 0.5 * r.Bi(), ph = r.NextDouble() * Tau, wob = 0.7 + 0.5 * r.NextDouble();
        return t => { double u = Clamp(t / glide, 0, 1), v = Clamp((t - after) / 0.35, 0, 1), s = Math.Sin(Tau * hz * t + 0.6 * Math.Sin(Tau * wob * t) + ph); return Math.Pow(2, (from * (1 - u * u * (3 - 2 * u)) + depth * v * (0.5 + 0.5 * s)) / 12); };
    }
    /// <summary>Touching a string instead of pressing it: almost a bell, with a little finger in it.</summary>
    public static float[] Harmonic(Random r, double midi, double dur, double vel)
    {
        var o = New(dur + 0.5); double f = Hz(midi), d = 1.9 * Math.Pow(2, -(midi - 76) / 24); Ring(o, f, 0.8, d); Ring(o, f * 1.0011, 0.3, d * 0.7, 1); Ring(o, f * 2.001, 0.3 * vel, d * 0.4); Ring(o, f * 3.003, 0.16 * vel, d * 0.22); Ring(o, f * 0.5, 0.1, 0.09); var bp = Biquad.BandPass(2600, 0.8);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; o[i] = (float)((o[i] * Math.Min(1, t / 0.0015) + bp.P(r.Bi()) * Math.Exp(-t / 0.004) * 0.35) * vel * (t > dur ? Math.Exp(-(t - dur) / 0.12) : 1)); } return Fade(o);
    }
    /// <summary>Koto of the shrine, but angry: a hard plectrum, a hollow body, and the left hand that presses the string up behind the bridge.</summary>
    public static float[] Koto(Random r, double midi, double dur, double vel, double press = 0)
    {
        double p = press; Func<double, double> b = t => (1 + 0.005 * vel * Math.Exp(-t / 0.018)) * Math.Pow(2, p / 12 * Clamp((t - 0.07) / 0.05, 0, 1) * (1 - Clamp((t - 0.24) / 0.1, 0, 1)));
        var s = Ins.Pluck(r, Hz(midi), Math.Max(dur, 0.22), 1.5, 0.07, 0.085, 0.6 + 0.35 * vel, 0.14, 0.2, b); var body = Biquad.Peak(310, 1.6, 4); var nose = Biquad.Peak(1400, 1, 5); var tick = Biquad.BandPass(3100, 0.9); var knock = Biquad.BandPass(420, 2);
        for (int i = 0; i < s.Length; i++) { double t = (double)i / SR, n = r.Bi(); s[i] = (float)((nose.P(body.P(s[i])) + tick.P(n) * Math.Exp(-t / 0.003) * 0.9 * vel + knock.P(n) * Math.Exp(-t / 0.014) * 0.9 * vel) * vel); } return Fade(s);
    }
    /// <summary>Bass with round-wound strings: the bottom stays clean, only the middle growls, so it can walk without mud. from = semitones it slides in from.</summary>
    public static float[] Bass(Random r, double midi, double dur, double vel, double grit = 0.5, double from = 0, bool dead = false)
    {
        double f = Hz(midi), p = 0; Func<double, double> b = t => (1 + 0.004 * vel * Math.Exp(-t / 0.03)) * (from == 0 ? 1 : Math.Pow(2, from / 12 * (1 - Clamp(t / 0.09, 0, 1))));
        var s = Ins.Pluck(r, f, dead ? 0.03 : dur, dead ? 0.08 : 3, dead ? 0.35 : 0.2 - 0.1 * vel, 0.14, 0.45 + 0.4 * vel, 0.045, 0.2, b); var low = Biquad.LowPass(210); var hp = Biquad.HighPass(330, 0.6); var mid = Biquad.Peak(820, 0.8, 5); var lp = Biquad.LowPass(4200); var pick = Biquad.BandPass(2100, 0.9);
        for (int i = 0; i < s.Length; i++)
        {
            double t = (double)i / SR; p += Tau * f * b(t) / SR; double x = s[i], sub = dead ? 0 : Math.Sin(p) * Math.Min(1, t / 0.006) * (0.55 * Math.Exp(-t / 0.9) + 0.12) * (t < dur ? 1 : Math.Exp(-(t - dur) / 0.018));
            s[i] = (float)((low.P(x) * 0.55 + sub + lp.P(Math.Tanh((mid.P(hp.P(x)) + pick.P(r.Bi()) * Math.Exp(-t / 0.004) * 0.5) * (1.5 + 5 * grit)) * (0.28 + 0.2 * grit))) * vel);
        }
        return Fade(s, 160);
    }

    // ---------- keys, bows, voices ----------
    /// <summary>A grand piano in an empty church: stiff strings, two per note, a hammer that is softer when played softly, and a pedal that is never lifted in time.</summary>
    public static float[] Piano(Random r, double midi, double dur, double vel)
    {
        var o = New(dur + 0.4); double f = Hz(midi), stiff = 0.00018 * Math.Pow(2, (midi - 60) / 14), body = Clamp(3.4 * Math.Pow(2, -(midi - 48) / 22), 0.5, 5), tilt = Lerp(1.15, 0.42, vel);
        for (int k = 1; k <= 22; k++)
        {
            double fk = f * k * Math.Sqrt(1 + stiff * k * k); if (fk > 11000) break; double a = Math.Abs(Math.Sin(Math.PI * k * 0.121)) * Math.Exp(-tilt * (k - 1) * 0.36) / Math.Pow(k, 0.55), d = body / (1 + 0.28 * k);
            Ring(o, fk, a * 0.6, d * 0.28, r.NextDouble()); Ring(o, fk * 1.0004, a * 0.34, d, r.NextDouble()); Ring(o, fk * 0.9995, a * 0.2, d * 1.3, r.NextDouble());
        }
        var felt = Biquad.BandPass(700 + 900 * vel, 0.7); var wood = Biquad.BandPass(180, 1.2);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, n = r.Bi(); o[i] = (float)((o[i] * Math.Min(1, t / 0.0018) + felt.P(n) * Math.Exp(-t / 0.007) * 0.55 * vel + wood.P(n) * Math.Exp(-t / 0.03) * 0.5) * vel * 0.75 * (t > dur ? Math.Exp(-(t - dur) / 0.09) : 1)); } return Fade(o, 800);
    }
    /// <summary>A section of bowed strings: every player has an own pitch, an own vibrato and arrives when it suits them. swell 0 = even, 1 = grows to the end.</summary>
    public static float[] Bowed(Random r, double midi, double dur, double vel, double att = 0.12, double swell = 0, int players = 5, bool shiver = false)
    {
        var o = New(dur + 0.45); double f0 = Hz(midi); bool low = midi < 57; var a = Biquad.Peak(low ? 270 : 480, 1.4, 3); var b = Biquad.Peak(low ? 640 : 1150, 1.2, 3); var c = new Svf(); var hp = Biquad.HighPass(Math.Max(60, f0 * 0.8)); var air = Biquad.BandPass(low ? 1700 : 3200, 0.8);
        var x = new double[o.Length]; for (int k = 0; k < players; k++)
        {
            double p = r.NextDouble(), det = r.Gauss() * 0.045, hz = 5 + 0.9 * r.NextDouble(), ph = r.NextDouble() * Tau, late = 0.035 * r.NextDouble(), depth = 0.1 + 0.09 * r.NextDouble(), j = 0;
            for (int i = 0; i < o.Length; i++) { double t = (double)i / SR - late; if (t < 0) continue; j += (r.Bi() - j) * 0.0015; double f = f0 * Math.Pow(2, (det + depth * Math.Sin(Tau * hz * t + ph) * Clamp((t - 0.15) / 0.5, 0, 1) + j * 1.4 - 0.25 * Math.Exp(-t / 0.05)) / 12); x[i] += Saw(ref p, f); }
        }
        double trem = 11.5 + r.NextDouble();
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, u = Clamp(t / dur, 0, 1), rise = Clamp(t / att, 0, 1), e = Math.Sin(rise * Math.PI / 2) * (1 - swell * 0.65 * (1 - u)) * (t > dur ? Math.Exp(-(t - dur) / 0.13) : 1); if (shiver) e *= 0.55 + 0.45 * Math.Abs(Math.Sin(Math.PI * trem * t));
            c.P(x[i] / players + air.P(r.Bi()) * 0.05, Math.Min(7000, f0 * 2 + (900 + 3800 * vel) * e), 0.75); o[i] = (float)(hp.P(b.P(a.P(c.Low))) * e * vel * 1.5);
        }
        return Fade(o, 800);
    }
    /// <summary>People who sing without words. open 0 = "oo", 1 = "ah"; the mouth opens while the note swells.</summary>
    public static float[] Choir(Random r, double midi, double dur, double vel, double open = 0.6, double att = 0.25, int voices = 5)
    {
        var o = New(dur + 0.6); double f0 = Hz(midi); var x = new double[o.Length]; bool high = midi >= 64;
        for (int k = 0; k < voices; k++)
        {
            double p = r.NextDouble(), det = r.Gauss() * 0.07, hz = 4.7 + 0.9 * r.NextDouble(), ph = r.NextDouble() * Tau, late = 0.06 * r.NextDouble(), j = 0;
            for (int i = 0; i < o.Length; i++) { double t = (double)i / SR - late; if (t < 0) continue; j += (r.Bi() - j) * 0.002; double f = f0 * Math.Pow(2, (det + 0.17 * Math.Sin(Tau * hz * t + ph) * Clamp((t - 0.2) / 0.6, 0, 1) + j * 2 - 0.4 * Math.Exp(-t / 0.06)) / 12); p += f / SR; if (p >= 1) p -= 1; x[i] += Math.Pow(1 - p, 2.4) * 2 - 0.59; }
        }
        double[] oo = { 330, 820, 2500 }, ah = { high ? 850 : 720, high ? 1300 : 1150, 2750 }, g = { 1, 0.62, 0.2 }; var s = new[] { new Svf(), new Svf(), new Svf() }; var hp = Biquad.HighPass(130);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, e = Math.Sin(Clamp(t / att, 0, 1) * Math.PI / 2) * (t > dur ? Math.Exp(-(t - dur) / 0.17) : 1), v = open * Clamp(t / (att * 1.6), 0, 1), q = x[i] / voices + r.Bi() * 0.07, y = 0;
            for (int k = 0; k < 3; k++) { s[k].P(q, Math.Max(f0 * 1.02, Lerp(oo[k], ah[k], v)), 4.5); y += s[k].Band * g[k]; } o[i] = (float)(hp.P(y + s[0].Low * 0.2) * e * vel * 0.9);
        }
        return Fade(o, 900);
    }
    /// <summary>A church bell. Its third is minor: that is how bells are made, and it is all this owl needs to know.</summary>
    public static float[] Bell(Random r, double midi, double dur, double vel, double strike = 1)
    {
        var o = New(dur); double f = Hz(midi), d = Clamp(dur * 0.45, 0.4, 3.4); double[] k = { 0.5, 1, 1.19, 1.5, 2, 2.51, 2.66, 3.01, 4.07, 5.3, 6.7 }, a = { 0.5, 0.62, 0.55, 0.22, 0.85, 0.28, 0.2, 0.32, 0.24, 0.16, 0.1 }, e = { 1.5, 0.95, 0.75, 0.5, 0.5, 0.3, 0.26, 0.24, 0.15, 0.1, 0.07 };
        for (int i = 0; i < k.Length; i++) { Ring(o, f * k[i], a[i] * 0.4, d * e[i], r.NextDouble()); Ring(o, f * k[i] * 1.0016, a[i] * 0.18, d * e[i], r.NextDouble() * 3); } var bp = Biquad.BandPass(f * 7, 0.7);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; o[i] = (float)((o[i] * Math.Min(1, t / 0.0012) + bp.P(r.Bi()) * Math.Exp(-t / 0.009) * 0.6 * strike) * vel); } return Fade(o, 3200);
    }
    /// <summary>One beat of a heart. The skin of it is loud enough for small speakers.</summary>
    public static float[] Heart(double vel, double pitch = 1)
    {
        var o = New(0.36); double p = 0; for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; p += Tau * pitch * (47 + 62 * Math.Exp(-t / 0.022)) / SR; double x = Math.Sin(p) * Math.Exp(-t / 0.075); o[i] = (float)((Math.Tanh(x * 2.6) * 0.75 + Math.Sin(p * 2) * Math.Exp(-t / 0.035) * 0.35) * vel * Math.Min(1, t / 0.003)); } return Fade(o);
    }
}

/// <summary>
/// A drummer. Three strengths per drum, each with a tone of its own, four takes of each played in turn. Everything is rendered once per song.
/// </summary>
public sealed class OwlKit
{
    const double Tau = Math.PI * 2; readonly Random r; readonly Dictionary<string, float[]> takes = new(); readonly Dictionary<string, int> turn = new();
    public OwlKit(int seed) => r = new Random(seed);
    static float[] New(double sec) => new float[(int)(sec * SR)];
    static float[] Fade(float[] o, int n = 400) { n = Math.Min(n, o.Length / 4); for (int i = 0; i < n; i++) o[o.Length - 1 - i] *= i / (float)n; return o; }
    float[] Take(string id, double v, Func<double, float[]> make)
    {
        int layer = v < 0.42 ? 0 : v < 0.72 ? 1 : 2; double at = new[] { 0.32, 0.6, 0.95 }[layer]; string k = id + layer; int n = turn.TryGetValue(k, out int c) ? (c + 1) % 4 : 0; turn[k] = n; string key = k + "/" + n;
        if (!takes.TryGetValue(key, out var x)) takes[key] = x = make(at); float g = (float)(v / at); var o = new float[x.Length]; for (int i = 0; i < o.Length; i++) o[i] = x[i] * g; return o;
    }
    public float[] Kick(double v) => Take("kick", v, a =>
    {
        var o = New(0.32); double p = 0, tune = 1 + 0.01 * r.Bi(); var click = Biquad.BandPass(2500 + 300 * r.Bi(), 0.9); var skin = Biquad.BandPass(5200, 0.9);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, n = r.Bi(); p += Tau * tune * (51 + 95 * Math.Exp(-t / 0.013) + 60 * Math.Exp(-t / 0.045) * a) / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) * (0.75 * Math.Exp(-t / 0.085) + 0.35 * Math.Exp(-t / 0.03)) + click.P(n) * Math.Exp(-t / 0.0045) * 0.9 * a * a + skin.P(n) * Math.Exp(-t / 0.002) * 0.35 * a) * 1.7) * a); }
        return Fade(o);
    });
    /// <summary>A deep snare: the shell first, then the wires. Soft strokes are all wire, hard ones crack.</summary>
    public float[] Snare(double v) => Take("snare", v, a =>
    {
        var o = New(0.42); double k = 1 + 0.012 * r.Bi(), p = 0, q = 0, w = 0; var hp = Biquad.HighPass(Lerp(1900, 1100, a)); var lp = Biquad.LowPass(9500); var scoop = Biquad.Peak(3800, 1.1, -5); var crack = Biquad.BandPass(1900, 0.9); var box = Biquad.BandPass(430, 1);
        for (int i = 0; i < o.Length; i++)
        {
            double t = (double)i / SR, n = r.Bi(), sw = 1 + 0.35 * a * Math.Exp(-t / 0.009); p += Tau * 186 * k * sw / SR; q += Tau * 331 * k * sw / SR; w += Tau * 474 * k / SR;
            double shell = (Math.Sin(p) * Math.Exp(-t / 0.075) + 0.6 * Math.Sin(q) * Math.Exp(-t / 0.048) + 0.25 * Math.Sin(w) * Math.Exp(-t / 0.03)) * (0.35 + 0.65 * a), wires = scoop.P(lp.P(hp.P(n))) * (0.55 * Math.Exp(-t / Lerp(0.05, 0.11, a)) + 0.35 * Math.Exp(-t / 0.015)) * Math.Min(1, t / 0.0015);
            o[i] = (float)(Math.Tanh((shell * 0.85 + wires + crack.P(n) * Math.Exp(-t / 0.006) * 1.5 * a * a + box.P(n) * Math.Exp(-t / 0.07) * 0.3 * a) * (1 + 0.8 * a)) * a);
        }
        return Fade(o);
    });
    /// <summary>The stick laid across the drum.</summary>
    public float[] Rim(double v) => Take("rim", v, a => { var o = New(0.14); Owl.Ring(o, 1730 * (1 + 0.01 * r.Bi()), 0.7, 0.011); Owl.Ring(o, 820, 0.8, 0.016, 1); Owl.Ring(o, 395, 0.5, 0.03); var bp = Biquad.BandPass(2600, 0.8); for (int i = 0; i < o.Length; i++) o[i] = (float)((o[i] + bp.P(r.Bi()) * Math.Exp(-i / (0.003 * SR))) * a); return Fade(o); });
    static readonly double[] TomHz = { 176, 132, 98, 71 };
    /// <summary>0 high to 3 the floor tom, which goes on for a while.</summary>
    public float[] Tom(int k, double v) => Take("tom" + k, v, a =>
    {
        double hz = TomHz[k] * (1 + 0.008 * r.Bi()), d = 0.15 + 0.05 * k; var o = New(d * 5); double p = 0; var stick = Biquad.BandPass(hz * 13, 0.8); var skin = Biquad.BandPass(hz * 4, 1);
        for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, n = r.Bi(); p += Tau * hz * (1 + 0.22 * a * Math.Exp(-t / 0.035)) / SR; o[i] = (float)(Math.Tanh((Math.Sin(p) * Math.Exp(-t / d) + 0.4 * Math.Sin(p * 1.593) * Math.Exp(-t / (d * 0.45)) + 0.22 * Math.Sin(p * 2.14) * Math.Exp(-t / (d * 0.3)) + stick.P(n) * Math.Exp(-t / 0.005) * 1.1 * a + skin.P(n) * Math.Exp(-t / 0.02) * 0.5) * (1 + 0.6 * a)) * a); }
        return Fade(o);
    });
    /// <summary>Bronze: dozens of partials that have nothing to do with each other. The high ones die first; a soft blow has fewer of them.</summary>
    float[] Bronze(double len, double lo, double hi, int n, double dec, double a, double tilt, double hiss, double hissHz, double hissDec, double bloom)
    {
        var o = New(len); for (int i = 0; i < n; i++) { double u = (i + r.NextDouble()) / n, f = lo * Math.Pow(hi / lo, u); double g = Math.Pow(u + 0.15, 0.4) * Math.Exp(-tilt * u * (1 - a)) / Math.Sqrt(n) * (0.5 + r.NextDouble()); if (f > 2900 && f < 5000) g *= 0.6; Owl.Ring(o, f, g * 1.6, dec * Math.Pow(lo * 3 / (f + lo * 2), 0.55) * (0.7 + 0.6 * r.NextDouble()), r.NextDouble() * Tau); }
        var hp = Biquad.HighPass(hissHz); var hp2 = Biquad.HighPass(hissHz * 0.8); for (int i = 0; i < o.Length; i++) { double t = (double)i / SR; o[i] = (float)((o[i] * (bloom > 0 ? 0.55 + 0.45 * Math.Min(1, t / bloom) : 1) + hp2.P(hp.P(r.Bi())) * Math.Exp(-t / hissDec) * hiss * (0.4 + 0.6 * a)) * a); } return Fade(o, 1600);
    }
    public float[] Hat(double v) => Take("hat", v, a => Bronze(0.16, 3400, 14000, 34, 0.035, a, 2, 0.55, 7600, 0.018 + 0.012 * a, 0));
    public float[] Open(double v) => Take("open", v, a => Bronze(0.75, 3000, 14000, 44, 0.32, a, 2, 0.4, 7000, 0.2, 0));
    public float[] Ride(double v) => Take("ride", v, a => { var o = Bronze(1.5, 1200, 12500, 46, 0.7, a, 3, 0.12, 7500, 0.05, 0.02); Owl.Ring(o, 2310 * (1 + 0.004 * r.Bi()), 0.16 * a, 0.16); Owl.Ring(o, 5420, 0.13 * a, 0.09, 1); return o; });
    public float[] BellRide(double v) => Take("bell", v, a => { var o = Bronze(1.3, 1400, 11000, 30, 0.6, a, 3, 0.06, 7500, 0.03, 0); Owl.Ring(o, 880, 0.22 * a, 0.3); Owl.Ring(o, 2255, 0.3 * a, 0.3); Owl.Ring(o, 5310, 0.2 * a, 0.16, 1); return o; });
    public float[] Crash(double v) => Take("crash", v, a => Bronze(3, 480, 13500, 90, 1.5, a, 3, 0.5, 5600, 0.3, 0.03));
    /// <summary>Soft mallets on a cymbal: only a swell.</summary>
    public float[] Swell(double sec) { var o = Bronze(sec + 1.2, 600, 11000, 80, 9, 0.9, 1, 0, 6000, 1, 0); var hp = Biquad.HighPass(4800); for (int i = 0; i < o.Length; i++) { double t = (double)i / SR, u = t / sec; o[i] = (float)((o[i] * 0.8 + hp.P(r.Bi()) * 0.28 * u) * (u < 1 ? Math.Pow(u, 2.6) : Math.Exp(-(t - sec) / 0.3))); } return Fade(o, 3000); }
}

/// <summary>
/// His amplifier. Two stages like <see cref="PunkAmp"/>, but the supply sags under a chord and recovers while it rings, and the speaker has a hole at 330 Hz (mud) and at 3.9 kHz (sand) instead of bumps.
/// Low drive cleans up by itself when he plays softly.
/// </summary>
public sealed class OwlAmp
{
    readonly double drive, sag; readonly Biquad pre, push, between = Biquad.HighPass(95, 0.7, 128000), soft = Biquad.LowPass(7600, 0.7, 128000); readonly Biquad[] up = new Biquad[3], down = new Biquad[3], cab; double dcX, dcY, load;
    public OwlAmp(double drive, double bright = 5000, double tight = 120, double honk = 1500, double sag = 0.35)
    {
        this.drive = drive; this.sag = sag; pre = Biquad.HighPass(tight); push = Biquad.Peak(850, 0.6, 5.5); double[] q = { 0.518, 0.707, 1.932 }; for (int i = 0; i < 3; i++) { up[i] = Biquad.LowPass(12500, q[i], 128000); down[i] = Biquad.LowPass(12500, q[i], 128000); }
        cab = new[] { Biquad.HighPass(88, 0.8), Biquad.Peak(125, 1.2, 2.5), Biquad.Peak(330, 1, -4.5), Biquad.Peak(honk, 0.9, 3), Biquad.Peak(2350, 1.4, 3), Biquad.Peak(3900, 1.3, -2.5), Biquad.LowPass(bright, 0.85), Biquad.LowPass(bright * 1.12, 0.6), Biquad.LowPass(bright * 1.5, 0.6) };
    }
    public double P(double x)
    {
        x = push.P(pre.P(x)); double level = Math.Abs(x); load += (level - load) * (level > load ? 0.004 : 0.00016); x *= drive / (1 + sag * load * drive * 0.12); double o = 0;
        for (int k = 0; k < 4; k++) { double v = k == 0 ? x * 4 : 0; foreach (var b in up) v = b.P(v); v = Math.Tanh(v * 0.55 + 0.18); v = soft.P(between.P(v)) * 2.7; v = v > 0 ? Math.Tanh(v) : 1.1 * Math.Tanh(v * 0.9); foreach (var b in down) v = b.P(v); if (k == 0) o = v; }
        double y = o - dcX + 0.997 * dcY; dcX = o; dcY = y; foreach (var b in cab) y = b.P(y); return y;
    }
}

/// <summary>A big room: early reflections from its walls, then twelve delay lines that feed each other. Denser and smoother than <see cref="Reverb"/>, and stereo from the first reflection on.</summary>
public sealed class Hall
{
    static readonly double[] Ms = { 29.7, 34.1, 38.3, 42.9, 46.7, 51.1, 55.3, 60.1, 65.9, 71.3, 76.7, 83.9 }; static readonly double[] EarlyL = { 7.1, 13.3, 19.7, 27.1, 36.9, 48.1 }, EarlyR = { 9.7, 15.1, 22.9, 30.3, 41.3, 52.7 };
    readonly double[][] line = new double[12][], diff = new double[4][]; readonly int[] at = new int[12], dat = new int[4]; readonly double[] gain = new double[12], lp = new double[12], y = new double[12], pre; readonly double damp, early; int pi; readonly Biquad hp, lo;
    public Hall(double seconds, double size, double damp, double preMs, double early = 0.5, double cut = 210)
    {
        this.damp = damp; this.early = early; hp = Biquad.HighPass(cut); lo = Biquad.LowPass(7200); for (int i = 0; i < 12; i++) { int n = (int)(Ms[i] * size * SR / 1000); line[i] = new double[n]; gain[i] = Math.Pow(10, -3.0 * n / SR / seconds); }
        double[] d = { 4.7, 6.1, 8.9, 11.3 }; for (int i = 0; i < 4; i++) diff[i] = new double[(int)(d[i] * SR / 1000)]; pre = new double[(int)((preMs + 60) * SR / 1000)]; preAt = (int)(preMs * SR / 1000);
    }
    readonly int preAt;
    double Tap(double ms) => pre[((pi - (int)(ms * SR / 1000)) % pre.Length + pre.Length) % pre.Length];
    public (double l, double r) P(double x)
    {
        pre[pi] = lo.P(hp.P(x)); double el = 0, er = 0; for (int i = 0; i < 6; i++) { double g = Math.Pow(0.78, i) * (i % 2 == 0 ? 1 : -1); el += Tap(EarlyL[i]) * g; er += Tap(EarlyR[i]) * g; }
        double v = pre[((pi - preAt) % pre.Length + pre.Length) % pre.Length]; pi = (pi + 1) % pre.Length; for (int i = 0; i < 4; i++) { var b = diff[i]; ref int p = ref dat[i]; double z = b[p], w = v - 0.62 * z; b[p] = w; v = z + 0.62 * w; p = (p + 1) % b.Length; }
        double sum = 0; for (int i = 0; i < 12; i++) { double z = line[i][at[i]]; lp[i] += (z - lp[i]) * (1 - damp); y[i] = lp[i] * gain[i]; sum += y[i]; }
        double l = 0, r = 0; for (int i = 0; i < 12; i++) { line[i][at[i]] = v * (i % 2 == 0 ? 1 : -1) + y[i] - sum / 6; at[i] = (at[i] + 1) % line[i].Length; if (i % 2 == 0) l += (i % 4 == 0 ? y[i] : -y[i]); else r += (i % 4 == 1 ? y[i] : -y[i]); }
        return (l * 0.5 + el * early, r * 0.5 + er * early);
    }
}

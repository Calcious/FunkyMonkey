using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Boss showcase stingers (written in Songs.Intros.cs, joined here) and the passages between two places. Loops are stereo and circular, 3 s long. Own seeds.</summary>
public static partial class Sfx
{
    static readonly string[] TravelLoops = { "fall", "launch", "train", "water" }, TravelShots = { "break", "land", "arrow" };

    sealed partial class S
    {
        /// <summary>The glissando that never arrives: sines an octave apart, all climbing one octave (or falling, dir -1) per loop, fading in at one end and out at the other. Phases are chained, so there is no seam.</summary>
        public S Endless(double f0, int octaves, int dir, double g, int shape = 1)
        {
            double T = X.Length / (double)SR, ph = 0; for (int k = 0; k < octaves; k++)
            {
                double f = f0 * Math.Pow(2, k), span = Tau * f * T / Math.Log(2), start = ph; for (int i = 0; i < X.Length; i++) { double u = i / (double)X.Length; if (dir < 0) u = 1 - u; double e = Math.Pow(Math.Sin(Math.PI * (k + u) / octaves), 2), s = Math.Sin(start + span * (Math.Pow(2, u) - 1)); X[i] += (float)((shape == 1 ? Math.Tanh(2 * s) : s) * e * g / Math.Sqrt(octaves)); }
                ph += span;
            }
            return this;
        }
        /// <summary>Continuous noise through a moving band; freq and level are functions of the position in the loop, 0..1, and must return to where they began.</summary>
        public S Wind(Func<double, double> freq, double q, Func<double, double> level)
        { var o = new float[X.Length]; for (int i = 0; i < o.Length; i++) o[i] = (float)R.Bi(); var f = new Svf(); int k = 0; Run(o, true, v => { double u = k++ % o.Length / (double)o.Length; f.P(v, freq(u), q); return f.Band * level(u); }); return Add(o); }
    }

    static float[][] Stinger(string voice, int seed)
    {
        var (up, pose) = Songs.Intro(voice); int n = (int)(Songs.IntroLength * SR), at = (int)Math.Round(Songs.Pose * SR); double gap = voice == "dub" ? 0.08 : 0.012, gu = Db(-11.5 - Loudest(up.L)), gp = Db(-6 - Loudest(pose.L)); var o = new[] { new float[n], new float[n] };
        // under the band, on the frame itself: a body blow, the same for everybody, too short to have a style
        var blow = new S(0.6, seed); blow.Thump(0, 230, 42, 0.045, 0.13, 1, 2.4).Crack(0, 300, 5000, 0.03, 0.5).Level(-10);
        for (int c = 0; c < 2; c++) for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR, v = 0, hush = Clamp((Songs.Pose - gap - t) / 0.03, 0, 1); var a = c == 0 ? up.L : up.Rt; var b = c == 0 ? pose.L : pose.Rt; if (i < a.Length && i < at) v += a[i] * gu * hush * (0.75 + 0.25 * t / Songs.Pose);
            int k = i - at; if (k >= 0) v += b[k] * gp * (0.5 + 0.5 * Math.Cos(Math.PI * Clamp((t - 2.95) / 0.62, 0, 1))) + (k < blow.X.Length ? blow.X[k] : 0); o[c][i] = (float)Math.Tanh(v * 1.15); // glue: the band and the blow through one soft ceiling
        }
        return o;
    }

    static void Travel()
    {
        for (int k = 0; k < Voices.Length; k++) { int v = k; All.Add(new Def($"sfx.intro.{Voices[v]}", -7, false, () => new S2(Stinger(Voices[v], 6500 + v)))); }
        const double T = 3; double W(double u, int turns, double at = 0) => Math.Sin(Tau * (turns * u + at));
        void Loop(string id, double db, int seed, Action<S, int> f) => All.Add(new Def("sfx.travel." + id, db, true, () => Amb(T, seed, f)));

        // the shaft goes past: a wide wind, walls that slap by, loose stones and pipes knocking on the way, and a pitch that keeps falling
        Loop("fall", -17, 6600, (s, side) =>
        {
            var r = s.R; s.Wind(u => 520 + 170 * W(u, 2, side * 0.2) + 90 * W(u, 5), 0.8, u => 0.75 + 0.2 * W(u, 3, side * 0.25)).Wind(u => 2300 + 500 * W(u, 3, 0.4 + side * 0.3), 1, u => 0.22 + 0.1 * W(u, 4, side * 0.2)).Wind(u => 115, 0.8, u => 2.4).Endless(110, 5, -1, 0.16);
            for (int i = 0; i < 5; i++) s.Whoosh(i * T / 5 + 0.04 * side, 0.34, 1500, 420, 1.1, i % 2 == side ? 0.8 : 0.45, 0.45);
            for (int i = 0; i < 17; i++) { double t = (i + r.NextDouble()) * T / 17, g = 0.15 + 0.4 * r.NextDouble(); if (i % 4 == 3) s.Metal(t, 420 + 900 * r.NextDouble(), 0.05, g * 0.7); else s.Thump(t, 260 + 180 * r.NextDouble(), 110, 0.01, 0.025, g).Crack(t, 500, 4500, 0.012, g * 0.8); } s.Room(0.2, 0.78);
        });
        // a furnace underneath and everything going up
        Loop("launch", -14.5, 6610, (s, side) =>
        {
            var r = s.R; s.Wind(u => 95 + 12 * W(u, 4), 0.9, u => 1.9 + 0.3 * W(u, 7, side * 0.2)).Wind(u => 330 + 60 * W(u, 3, side * 0.3), 0.7, u => 1.0 + 0.2 * W(u, 11)).Wind(u => 1500 + 300 * W(u, 2, side * 0.3), 0.8, u => 0.35 + 0.08 * W(u, 5)).Endless(55, 6, 1, 0.55);
            for (int i = 0; i < 6; i++) s.Whoosh(i * T / 6 + 0.03 * side, 0.36, 380, 1900, 1.1, i % 2 == side ? 0.7 : 0.4, 0.55); for (int i = 0; i < 12; i++) s.Metal((i + 0.5 * r.NextDouble()) * T / 12, 300 + 260 * r.NextDouble(), 0.03, 0.25); s.Room(0.15, 0.78);
            for (int i = 0; i < s.X.Length; i++) s.X[i] = (float)Math.Tanh(s.X[i] * 0.8);
        });
        // six rail joints in three seconds, in a brick tube
        Loop("train", -15, 6620, (s, side) =>
        {
            s.Wind(u => 130 + 15 * W(u, 3), 0.9, u => 1.5 + 0.25 * W(u, 6, 0.1)).Wind(u => 620 + 120 * W(u, 2, side * 0.3), 0.7, u => 0.55 + 0.12 * W(u, 6, side * 0.1)).Wind(u => 2600, 2.2, u => 0.1 + 0.05 * W(u, 2, side * 0.4)).Wind(u => 3150 + 120 * W(u, 3), 14, u => 0.12 * Math.Pow(0.5 + 0.5 * W(u, 1, side * 0.1), 3));
            for (int i = 0; i < 6; i++) { double t = i * T / 6; s.Add(Bap.Rail(s.R, 1, 0.8), t, 0.9).Add(Bap.Rail(s.R, 0.85, 0.95), t + 0.07, 0.8).Thump(t, 130, 58, 0.02, 0.045, 0.9).Thump(t + 0.07, 125, 58, 0.02, 0.04, 0.7).Whoosh(t + 0.12 + 0.05 * side, 0.3, 900, 500, 1, 0.35, 0.4); } s.Room(0.4, 0.83);
        });
        // too much water for one pipe
        Loop("water", -16.5, 6630, (s, side) =>
        {
            var r = s.R; s.Wind(u => 190 + 40 * W(u, 2), 0.8, u => 2.6 + 0.6 * W(u, 3, side * 0.2)).Wind(u => 680 + 220 * W(u, 2, side * 0.3), 0.7, u => 0.8 + 0.3 * W(u, 5, side * 0.15)).Wind(u => 2700 + 600 * W(u, 3, side * 0.3), 0.7, u => 0.28 + 0.14 * W(u, 4, side * 0.25));
            for (int i = 0; i < 34; i++) { double f = 170 * Math.Pow(5, r.NextDouble()), len = 0.03 + 12 / f; s.Tone(r.NextDouble() * T, f, f * (1.5 + 0.6 * r.NextDouble()), len, 1, 0.1 + 0.22 * r.NextDouble(), 0, 0.01); } for (int i = 0; i < 4; i++) s.Splash((i + 0.4 * r.NextDouble()) * T / 4 + 0.05 * side, 0.55, 0.55); s.Thump(0.4, 120, 62, 0.03, 0.06, 0.4).Cane(1.7, 210, 0.4, 0.04).Cane(2.45, 260, 0.3, 0.04).Room(0.3, 0.82);
        });

        int seed = 6700; void Def(string id, double db, double len, Action<S> f) { int n = seed++; D("sfx.travel." + id, 1, db, _ => { var x = new S(len, n * 31); f(x); return x; }); }
        // one crack to warn you, and then the whole of it
        Def("break", -8.5, 1.2, s => s.Crack(0, 700, 7000, 0.012, 0.9).Cane(0, 300, 0.7, 0.03).Creak(0.01, 0.12, 40, 120, 300, 0.7).Thump(0.12, 220, 38, 0.05, 0.2, 1.3, 2.8).Crack(0.12, 200, 5500, 0.08, 1.2).Metal(0.12, 380, 0.16, 0.4, 0.9).Crack(0.2, 300, 4000, 0.05, 0.7).Thump(0.26, 170, 55, 0.03, 0.08, 0.6).Rubble(0.14, 0.95, 30, 0.9).Whoosh(0.14, 1.0, 900, 220, 0.6, 1.1, 0.1).Room(0.2, 0.8).Fade(0.75, 1.19));
        // first the light one, then the one who weighs something
        Def("land", -9, 0.8, s => s.Thump(0, 210, 70, 0.02, 0.06, 0.8, 2.2).Crack(0, 400, 4500, 0.03, 1.3).Thump(0.13, 200, 38, 0.045, 0.17, 1.4, 2.8).Crack(0.13, 250, 5000, 0.06, 2.2).Rubble(0.15, 0.5, 14, 1.1).Metal(0.3, 900, 0.03, 0.15).Room(0.14, 0.74).Fade(0.45, 0.79));
        // two notes up and a clap: this way
        Def("arrow", -14, 0.3, s => s.Clavi(0, 69, 0.05, 0.9).Add(Ins.Block(880, 0.7, 0.012), 0, 0.5).Clavi(0.085, 76, 0.13, 1).Pop(0.085, 57, 0.09, 0.4).Tone(0.085, Hz(88), Hz(88), 0.18, 0.05, 0.25).Clap(0.085, 0.35).Fade(0.18, 0.295));
    }

    public static bool IsLoop(string id) => All.Any(d => d.Loop && d.Name == id);

    /// <summary>Hit position, levels and tail of the stingers; for loops the step across the seam against the usual step, and the level of the 100 ms around the seam against the average; for single sounds peak and tail.</summary>
    public static int CheckTravel()
    {
        int bad = 0; Console.WriteLine("sound                    sec    peak  loud50  run-up     hit   3.0-3.2  end / seam");
        foreach (var d in All.Where(d => d.Name.StartsWith("sfx.intro.") || d.Name.StartsWith("sfx.travel.")))
        {
            var ch = Render(d); int n = ch[0].Length; double len = n / (double)SR, peak = ToDb(ch.Max(c => c.Max(v => Math.Abs(v)))), top = ch.Max(Loudest); bool fail = peak > -1.499; string more;
            double Rms(double a, double b) { double e = 0; int i = (int)(a * SR), z = (int)(b * SR); foreach (var c in ch) for (int k = i; k < z; k++) e += c[(k + n) % n] * c[(k + n) % n] / ch.Length; return 10 * Math.Log10(e / Math.Max(1, z - i) + 1e-12); }
            if (d.Loop)
            {
                double seam = 0, typ = 0; foreach (var c in ch) { seam = Math.Max(seam, Math.Abs(c[0] - c[n - 1])); var s = Enumerable.Range(1, n - 1).Select(i => (double)Math.Abs(c[i] - c[i - 1])).Order().ToList(); typ = Math.Max(typ, s[(int)(s.Count * 0.99)]); }
                double around = Rms(-0.05, 0.05), all = Rms(0, len); fail |= seam > typ * 1.5 || Math.Abs(around - all) > 5; more = $"                          step {seam:F3} (99% of steps under {typ:F3}), level at seam {around - all:+0.0;-0.0} dB";
            }
            else
            {
                double end = Rms(len - 0.02, len); fail |= end > top - 35; more = $"{"",26}{end,8:F1}"; if (d.Name.StartsWith("sfx.intro."))
                {
                    double max = -99, on = 1.0, up = -99, hold = Rms(3.0, 3.2); for (int i = 0; i < 60; i++) max = Math.Max(max, Rms(1.4 + i * 0.001, 1.401 + i * 0.001)); on = 1.388; while (Rms(on, on + 0.001) < max - 12) on += 0.001; for (double t = 0; t < 1.34; t += 0.0125) up = Math.Max(up, Rms(t, t + 0.05));
                    fail |= Math.Abs(on - 1.4) > 0.004 || up > top - 3; more = $"{up,8:F1}{on,8:F3}{hold,10:F1}{end,8:F1}";
                }
            }
            if (fail) bad++; Console.WriteLine($"{d.Name,-22}{len,6:F2}{peak,8:F2}{top,8:F1}{more}{(fail ? "  FAIL" : "")}");
        }
        return bad;
    }
}

using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Everything Emo Owl does, in B minor like his songs. An owl flies without a sound, so he is heard by what is missing: soft air, one low hoot, a string, and steel only at the last moment.
/// Before a blow that he has held back there is always the same signal, <c>sfx.owl.glint</c>: one heartbeat with a bright edge, 0.30 s, and the blade lands as it ends. Nothing else in his fight uses that note (F sharp, 2960 Hz).
/// Files of an attack start with its first swing; where one file covers several, the times are those of EmoOwlContent.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>A hoot: a flute with a warm chest and air around it. The second harmonic grows with the breath.</summary>
        public S Hoot(double t, double dur, double f0, double f1, double g, double air = 0.25, double att = 0.03)
        {
            double p = 0; var a = new Svf(); return Gen(t, dur, x =>
            { double u = x / dur, e = Math.Min(1, x / att) * Math.Pow(Math.Cos(Math.PI / 2 * u), 0.8), f = f0 * Math.Pow(f1 / f0, u) * (1 - 0.12 * Math.Exp(-x / 0.02) + 0.008 * Math.Sin(Tau * 5.5 * x) * u); p += Tau * f / SR; a.P(R.Bi(), f * 2, 3); return (Math.Sin(p) + 0.32 * e * Math.Sin(2 * p) + 0.12 * Math.Sin(3 * p) + a.Band * air) * e * g * 0.8; });
        }
        /// <summary>Soft feathers: air without an edge.</summary>
        public S Plume(double t, double dur, double f0, double f1, double g, double peak = 0.45) => Whoosh(t, dur, f0, f1, 0.7, g, peak).Whoosh(t, dur, f0 * 0.4, f1 * 0.4, 0.8, g * 0.6, peak);
        /// <summary>A thin blade: air that is cut, and a little steel that goes on ringing.</summary>
        public S Blade(double t, double g, double f = 1, double ring = 0.09) => Whoosh(t, 0.15, 1500 * f, 6200 * f, 1.7, g, 0.22).Whoosh(t, 0.2, 520 * f, 1500 * f, 0.9, g * 0.7, 0.2).Metal(t, 2150 * f, ring, g * 0.45, 1.03).Crack(t, 2500, 11000, 0.005, g * 0.6);
        /// <summary>One clean string of his guitar.</summary>
        public S Str(double t, double midi, double dur, double g, double vel = 0.75) { var o = Owl.String(R, midi, dur, vel); var amp = new OwlAmp(2.4, 6200, 110, 2000, 0); Run(o, false, amp.P); return Add(o, t, g); }
        /// <summary>A power chord through his amplifier, both hands down.</summary>
        public S Heavy(double t, double midi, double dur, double g, double vel = 0.95)
        { var o = new float[(int)((dur + 0.3) * SR)]; foreach (var (iv, v) in new[] { (0.0, 1.0), (7.02, 0.85), (12.0, 0.6) }) { var s = Owl.String(R, midi + iv, dur, vel * v, 0, 0.7); for (int i = 0; i < Math.Min(o.Length, s.Length); i++) o[i] += s[i]; } var amp = new OwlAmp(24, 5600); Run(o, false, amp.P); int f = Math.Min(o.Length / 4, 1600); for (int i = 0; i < f; i++) o[^(i + 1)] *= i / (float)f; return Add(o, t, g); }
        public S Toll(double t, double midi, double dur, double g, double strike = 1) => Add(Owl.Bell(R, midi, dur, 0.9, strike), t, g);
        public S Ghostly(double t, double midi, double dur, double g) => Add(Owl.Harmonic(R, midi, dur, 0.8), t, g);
        public S Sung(double t, double midi, double dur, double g, double open = 0.6, double att = 0.12) => Add(Owl.Choir(R, midi, dur, 0.8, open, att, 4), t, g);
        public S Bowing(double t, double midi, double dur, double g, double swell = 0, bool shiver = false, double att = 0.08) => Add(Owl.Bowed(R, midi, dur, 0.8, att, swell, 4, shiver), t, g);
        public S Pulse(double t, double g, double pitch = 1) => Add(Owl.Heart(1, pitch), t, g);
        /// <summary>The empty church behind it all.</summary>
        public S Nave(double wet, double seconds = 1.6, double size = 0.9)
        { var h = new Hall(seconds, size, 0.4, 14); if (loop) foreach (var x in X) h.P(x); for (int i = 0; i < X.Length; i++) { var (a, b) = h.P(X[i]); X[i] += (float)((a + b * 0.5) * wet); } return this; }
        /// <summary>Several drops on slate, glass or wood.</summary>
        public S Drops(double t, double dur, int n, double lo, double hi, double g)
        { for (int i = 0; i < n; i++) { double u = R.NextDouble(); Add(Ins.Block(lo + (hi - lo) * R.NextDouble(), 0.5 + 0.5 * u, 0.003 + 0.006 * u), t + dur * R.NextDouble(), g * (0.2 + 0.8 * u * u)); } return this; }
        /// <summary>A thin edge of light: the partials of a high note, swelling or dying.</summary>
        public S Shine(double t, double dur, double f, double g, double peak)
        {
            double p = 0; return Gen(t, dur, x =>
            { double u = x / dur, e = u < peak ? 0.35 + 0.65 * Math.Pow(u / Math.Max(0.001, peak), 1.5) : Math.Pow((1 - u) / (1 - peak + 1e-9), 1.5); p += Tau * f / SR; return (Math.Sin(p) + 0.45 * Math.Sin(2 * p) + 0.35 * Math.Sin(p * 1.4983) + 0.3 * Math.Sin(p * 1.003)) * e * Math.Min(1, x / 0.0015) * g; });
        }
    }

    /// <summary>Own seed range, so nothing here can change the older files.</summary>
    static void Owls()
    {
        int seed = 8000;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D(id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x; }); }
        const double B1 = 35, D2 = 38, E2 = 40, Fs2 = 42, G2 = 43, A2 = 45, B2 = 47, D3 = 50, E3 = 52, Fs3 = 54, G3 = 55, A3 = 57, As3 = 58, B3 = 59, Cs4 = 61, D4 = 62, E4 = 64, Fs4 = 66, G4 = 67, As4 = 70, B4 = 71, C5 = 72, Cs5 = 73, D5 = 74, E5 = 76, Fs5 = 78, B5 = 83, Cs6 = 85, D6 = 86, Fs6 = 90;

        // ---- the Pause ----
        // everything breathes in and does not breathe out again: low, wide, and with a hole where the glint will be
        Def("sfx.owl.hold", 1, -11.5, 1.4, (s, v) => { s.Whoosh(0, 0.22, 1900, 300, 0.9, 1.5, 0.7).Bowing(0.06, Fs5, 1.25, 1, 0, true, 0.1).Bowing(0.06, B5, 1.25, 0.9, 0, true, 0.12).Bowing(0.06, Cs6, 1.25, 0.6, 0, true, 0.2).Bowing(0.06, B3, 1.25, 0.6, 0, true, 0.15).Tone(0.1, 62, 58, 1.25, 1.2, 0.4, 1, 0.08); for (int i = 0; i < 2; i++) { var lp = Biquad.LowPass(1750); Run(s.X, false, lp.P); } var hole = Biquad.Peak(2960, 1, -14); Run(s.X, false, hole.P); s.Fade(1.0, 1.38); });
        // one heartbeat, and the light runs along the blade. It ends exactly when the blow lands
        Def("sfx.owl.glint", 1, -9, 0.3, (s, v) => s.Pulse(0, 1, 1.25).Shine(0, 0.3, 2960, 0.62, 0.93).Metal(0, 2960, 0.035, 0.75, 1.0).Crack(0, 2500, 13000, 0.004, 0.9).Whoosh(0, 0.295, 2500, 7500, 2.2, 0.45, 0.94));
        // the string he was holding snaps, and the note comes down
        Def("sfx.owl.silence_broken", 2, -10.5, 0.7, (s, v) => s.Crack(0, 900, 9000, 0.008, 1.1).Str(0, B4 + v, 0.2, 1, 1).Bowing(0.02, B4, 0.3, 0.9, 0, true, 0.01).Tone(0.02, 988, 392, 0.4, 0.25, 0.4, 1, 0.004, 0.03).Shatter(0.01, 0.4, 8, 0.5).Hoot(0.06, 0.4, 640 + 30 * v, 330, 0.8, 0.5, 0.01).Thump(0, 260, 90, 0.02, 0.05, 0.8).Nave(0.25));

        // ---- telegraph and impact, attack by attack ----
        // a wing opens. One note, asked quietly
        Def("sfx.owl.silent_wing.telegraph", 1, -14, 0.45, (s, v) => s.Plume(0, 0.4, 900, 1700, 0.9, 0.55).Hoot(0.02, 0.36, 392, 494, 0.8, 0.3).Str(0.02, B3, 0.35, 0.7).Metal(0.28, 2350, 0.05, 0.3));
        Def("sfx.owl.silent_wing.impact", 2, -11, 0.6, (s, v) => s.Blade(0, 1.2, 0.9 + 0.1 * v, 0.12).Plume(0, 0.45, 1500, 380, 1.3, 0.15).Thump(0, 200, 70, 0.02, 0.05, 0.6).Str(0, Fs4 + 5 * v, 0.4, 0.6).Nave(0.18));
        // up: a scale of four that stops before the last note
        Def("sfx.owl.falling_feather.telegraph", 1, -13.5, 0.5, (s, v) => { double[] n = { B3, D4, Fs4, As4 }; for (int i = 0; i < 4; i++) s.Str(i * 0.085, n[i], 0.4 - i * 0.05, 0.75 + 0.08 * i); s.Plume(0, 0.48, 420, 2200, 1.2, 0.85); });
        // at the slam. The four quills go with it
        Def("sfx.owl.falling_feather.impact", 2, -9, 1.0, (s, v) => { s.Thump(0, 230, 46, 0.035, 0.13, 1.2, 2.6).Crack(0, 300, 6500, 0.04, 0.9).Blade(0, 1.1, 0.85, 0.2).Heavy(0, B2, 0.35, 0.5).Str(0, B4, 0.6, 0.6); for (int i = 0; i < 4; i++) s.Whoosh(0.02 + 0.012 * i, 0.22, 2200 + 400 * i, 5200, 2.2, 0.45, 0.2); s.Plume(0.1, 0.7, 1400, 500, 0.5, 0.2).Nave(0.22); });
        // he turns on his toes; a glass begins to sing
        Def("sfx.owl.moonlit_lament.telegraph", 1, -14, 0.6, (s, v) => { s.Plume(0, 0.56, 600, 1500, 0.9, 0.7); double[] n = { D5, Cs5, B4 }; for (int i = 0; i < 3; i++) s.Str(i * 0.16, n[i], 0.4, 0.8).Ghostly(i * 0.16, n[i] + 12, 0.3, 0.25); s.Tone(0, 247, 247, 0.58, 9, 0.25, 0, 0.3, 0.004); });
        // three rings, 0, 0.28 and 0.56: each wider, lower and longer. One file
        Def("sfx.owl.moonlit_lament.impact", 1, -11, 1.5, (s, v) => { double[] n = { Fs5, D5, B4 }; for (int i = 0; i < 3; i++) { double t = 0.28 * i, w = 1 + 0.35 * i; s.Blade(t, 0.8 + 0.12 * i, 1.1 - 0.13 * i, 0.1).Whoosh(t, 0.26 * w, 2400 - 500 * i, 700 - 130 * i, 1, 1.1, 0.15).Str(t, n[i], 0.5 * w, 0.8).Add(Owl.Bell(s.R, n[i], 0.8, 0.7, 0.3), t, 0.45).Thump(t, 190 - 20 * i, 70, 0.02, 0.05 + 0.02 * i, 0.6); } s.Nave(0.3); });
        // one, two, three: may I have this dance
        Def("sfx.owl.midnight_waltz.telegraph", 1, -13.5, 0.6, (s, v) => { s.Str(0, B2, 0.5, 1).Str(0.19, Fs4, 0.12, 0.7).Str(0.19, D4, 0.12, 0.7).Str(0.38, Fs4, 0.16, 0.8).Str(0.38, D4, 0.16, 0.7).Bowing(0, B4, 0.52, 0.7, 0.9, false, 0.1).Plume(0.1, 0.46, 700, 1900, 0.8, 0.8); });
        Def("sfx.owl.midnight_waltz.impact", 4, -11.5, 0.65, (s, v) => s.Plume(0, 0.4, 1900, 600, 1.2, 0.2).Blade(0.03, 1, 0.95 + 0.06 * v, 0.1).Str(0, new[] { B4, D5, Fs5, B5 }[v], 0.3, 0.8).Bowing(0, new[] { Fs4, G4, As4, B4 }[v], 0.28, 0.7, 0, false, 0.015).Thump(0, 200, 80, 0.02, 0.05, 0.6).Nave(0.25));
        // arms up: a page torn slowly, many quills drawn
        Def("sfx.owl.quill_rain.telegraph", 1, -14, 0.6, (s, v) => { for (int i = 0; i < 9; i++) s.Whoosh(i * 0.052, 0.09, 1500 + 210 * i, 3600 + 260 * i, 2.2, 0.8, 0.6).Metal(i * 0.052, 3300 + 130 * i, 0.02, 0.25); s.Plume(0, 0.56, 400, 2400, 1.1, 0.9).Hoot(0.02, 0.5, 440, 660, 0.4, 0.3); });
        // thrown at 0.24; they hang (a high shiver) until the first one goes at 0.85 after that
        Def("sfx.owl.quill_rain.impact", 1, -14, 1.35, (s, v) => { s.Plume(0.1, 0.5, 600, 2600, 1.5, 0.3).Bowing(0.35, Cs5, 0.75, 0.55, 0.6, true, 0.2).Bowing(0.35, D5, 0.75, 0.45, 0.6, true, 0.3); for (int i = 0; i < 9; i++) s.Metal(0.34 + 0.045 * i, 3400 + 170 * ((i * 4) % 9), 0.03, 0.3); s.Fade(0.95, 1.3); });
        // two buttons, and something in the lining wakes up
        Def("sfx.owl.moths.telegraph", 1, -14.5, 0.6, (s, v) => { s.Crack(0, 700, 3500, 0.008, 0.9).Crack(0.1, 700, 3500, 0.008, 0.9).Plume(0.12, 0.45, 300, 900, 1.3, 0.5); for (int i = 0; i < 18; i++) s.Whoosh(0.16 + 0.023 * i, 0.03, 700, 1500, 1.6, 0.35 + 0.03 * i, 0.4); s.Hoot(0.14, 0.42, 330, 294, 0.6, 0.4); });
        Def("sfx.owl.moths.impact", 1, -14, 1.0, (s, v) => { s.Plume(0.08, 0.4, 420, 1500, 1.3, 0.3); double[] n = { B4, D5, Cs5, Fs5 }; for (int i = 0; i < 4; i++) { s.Ghostly(0.15 + 0.07 * i, n[i], 0.4, 0.5); for (int k = 0; k < 9; k++) s.Whoosh(0.15 + 0.07 * i + 0.045 * k, 0.04, 800 + 120 * i, 1700 + 120 * i, 1.6, 0.45 - 0.03 * k, 0.4); } s.Nave(0.2).Fade(0.7, 0.98); });
        // the light goes, and he is a thought in the dark
        Def("sfx.owl.silent_hunt.telegraph", 1, -13, 0.8, (s, v) => s.Hoot(0, 0.3, 392, 370, 1, 0.3).Hoot(0.34, 0.42, 294, 262, 1, 0.4).Plume(0.2, 0.58, 1500, 180, 1.1, 0.4).Pulse(0, 0.7).Nave(0.4));
        // once for every flight through the beams: it comes, it is there at 0.6, it is gone
        Def("sfx.owl.silent_hunt.impact", 2, -12.5, 1.3, (s, v) => s.Plume(0, 1.2, 380 + 40 * v, 1100, 1.8, 0.5).Whoosh(0.2, 0.8, 150, 210, 1, 1.5, 0.5).Bowing(0, D4 + v, 1.0, 0.5, 0.9, true, 0.3).Metal(0.52, 2200 + 150 * v, 0.1, 0.35).Nave(0.3).Fade(0.95, 1.28));
        // a breath, a candle, a breath, a candle
        Def("sfx.owl.candles_out.telegraph", 1, -13, 0.9, (s, v) => { s.Whoosh(0, 0.42, 380, 1700, 1.2, 1.6, 0.9).Tone(0, 196, 185, 0.85, 9, 0.35, 0, 0.3, 0.005).Bowing(0.05, G3, 0.75, 0.8, 0.9, true, 0.2).Bowing(0.05, As3, 0.75, 0.6, 0.9, true, 0.2).Pulse(0.44, 0.9).Pulse(0.7, 0.6); });
        // from the start of the act: snuffed at 0.2 and at 1.8, struck at 1.5 and 3.1 (his steel is sfx.owl.dark)
        Def("sfx.owl.candles_out.impact", 1, -14, 3.4, (s, v) => { for (int k = 0; k < 2; k++) { double t = 0.2 + 1.6 * k; s.Whoosh(t - 0.12, 0.3, 900, 300, 0.9, 1.4, 0.4); for (int i = 0; i < 3; i++) s.Pulse(t + 0.25 + 0.36 * i, 0.6 + 0.15 * i, 1 + 0.04 * i); s.Bowing(t + 0.1, k == 0 ? Fs4 : G4, 1.1, 0.5, 0.9, true, 0.3).Sung(t + 0.1, k == 0 ? B3 : As3, 1.05, 0.5, 0.15, 0.4); } s.Nave(0.3); });
        // he has already said it
        Def("sfx.owl.final_goodbye.telegraph", 1, -13.5, 0.6, (s, v) => s.Str(0, Cs5, 0.26, 0.9).Str(0.26, As4, 0.32, 0.9).Hoot(0, 0.24, 370, 349, 0.5).Hoot(0.27, 0.3, 311, 277, 0.6).Metal(0.36, 2600, 0.08, 0.5).Whoosh(0.3, 0.28, 900, 3200, 1.8, 0.6, 0.9));
        // counted from the first cut: 0, 0.07, and at 1.17 the blades are home. sfx.owl.ghost answers
        Def("sfx.owl.final_goodbye.impact", 1, -9.5, 1.4, (s, v) => s.Blade(0, 1.2, 1, 0.12).Blade(0.075, 1.2, 1.2, 0.2).Heavy(0, Fs2 + 12, 0.24, 0.5).Thump(0, 210, 70, 0.02, 0.07, 0.8).Str(0.08, Fs5, 0.7, 0.6).Whoosh(0.85, 0.33, 2600, 4300, 2.6, 0.22, 0.92).Crack(1.17, 1500, 8000, 0.007, 0.8).Metal(1.17, 1650, 0.05, 0.5).Nave(0.22));
        // both blades go up to the moon; a choir that nobody sees
        Def("sfx.owl.bleeding_moon.telegraph", 1, -11.5, 1.0, (s, v) => { foreach (double m in new[] { B2, Fs3, B3, D4 }) s.Sung(0, m, 0.85, 0.55, 0.9, 0.5); s.Bowing(0, B1 + 12, 0.85, 0.9, 0.9, true, 0.2).Metal(0.04, 1850, 0.3, 0.35).Metal(0.1, 2070, 0.3, 0.35).Whoosh(0, 0.96, 300, 2300, 1, 1.3, 0.95).Pulse(0, 0.9).Pulse(0.5, 1.1); });
        // two lines drawn in the air at 0.35 and 1.07: a finger on the rim of a glass. The cuts themselves are cut_h and cut_v, 0.8 s later each
        Def("sfx.owl.bleeding_moon.impact", 1, -14, 2.0, (s, v) => { for (int k = 0; k < 2; k++) { double t = 0.35 + 0.72 * k; s.Whoosh(t - 0.05, 0.3, 700, 3000, 2, 1, 0.4).Tone(t, Hz(B4 + 2 * k), Hz(B4 + 2 * k), 0.76, 9, 0.4, 0, 0.5, 0.004).Tone(t, Hz(Fs5 + 2 * k), Hz(Fs5 + 2 * k), 0.76, 9, 0.2, 0, 0.6, 0.004).Pulse(t, 0.8).Pulse(t + 0.4, 1, 1.1); } s.Nave(0.25).Fade(1.8, 1.98); });
        // the whole tune in four notes, for a full band
        Def("sfx.owl.last_song.telegraph", 1, -10.5, 1.2, (s, v) => { double[] n = { Fs4, B4, Cs5, D5 }, at = { 0, 0.24, 0.6, 0.72 }, d = { 0.22, 0.34, 0.11, 0.4 }; for (int i = 0; i < 4; i++) { s.Heavy(at[i], n[i] - 12, d[i], 0.5).Str(at[i], n[i] + 12, d[i], 0.8).Bowing(at[i], n[i] + 12, d[i], 0.5, 0, false, 0.03).Pulse(at[i], 0.6); } s.Whoosh(0.3, 0.88, 300, 3000, 1, 1.2, 0.96); });
        // counted from the first swoop: 0, 0.55, 1.1; a cross drawn at 1.53; he hangs and there is nothing at all; at 3.45 he comes down with everything
        Def("sfx.owl.last_song.impact", 1, -7, 5.2, (s, v) =>
        {
            double[] n = { B4, D5, Fs5 }; for (int i = 0; i < 3; i++) s.Plume(0.55 * i, 0.4, 1900, 600, 0.6, 0.2).Blade(0.55 * i + 0.02, 0.55, 0.95 + 0.08 * i, 0.1).Str(0.55 * i, n[i], 0.3, 0.5).Heavy(0.55 * i, new[] { B2, D3, E3 }[i], 0.2, 0.25);
            s.Whoosh(1.48, 0.35, 700, 3000, 2, 0.6, 0.4).Tone(1.53, Hz(Fs5), Hz(Fs5), 0.76, 9, 0.18, 0, 0.5, 0.004).Pulse(2.25, 0.35).Pulse(2.8, 0.45); double h = 3.45;
            s.Thump(h, 200, 34, 0.07, 0.3, 1.4, 3).Boom(h, 1.0, 0.8, 22).Crack(h, 200, 6000, 0.1, 1.1).Heavy(h, B1, 1.3, 1).Heavy(h, B2, 1.2, 0.7).Blade(h, 1, 0.8, 0.35).Toll(h, B2, 1.8, 0.6); foreach (double m in new[] { B3, D4, Fs4 }) s.Sung(h, m, 0.9, 0.35, 1, 0.02); s.Rubble(h + 0.05, 1.0, 14, 0.5).Plume(h + 0.1, 1.5, 1600, 400, 0.6, 0.1).Nave(0.22, 2.2);
        });
        // grown: the light is taken away
        Def("sfx.owl.night_terror.telegraph", 1, -13, 0.7, (s, v) => s.Hoot(0, 0.26, 330, 311, 1, 0.4).Hoot(0.28, 0.4, 247, 208, 1.1, 0.5).Whoosh(0, 0.68, 2600, 160, 0.8, 1.5, 0.5).Bowing(0, C5, 0.6, 0.5, 0.8, true, 0.1).Bowing(0, B4, 0.6, 0.5, 0.8, true, 0.1).Pulse(0, 0.8));
        Def("sfx.owl.night_terror.impact", 3, -11.5, 0.7, (s, v) => s.Plume(0, 0.55, 420, 1900, 1.7, 0.35).Hoot(0, 0.4, 520 + 40 * v, 300, 0.8, 0.8, 0.01).Blade(0.16, 1.1, 0.9 + 0.08 * v, 0.14).Thump(0.16, 210, 65, 0.02, 0.06, 0.8).Nave(0.3));

        // ---- things in the air ----
        // two knives as wide as the sky. Both at once, so each has its own half of the spectrum
        Def("sfx.owl.cut_h", 2, -9.5, 0.9, (s, v) => s.Whoosh(0, 0.36, 5200, 900, 1.1, 1.8, 0.1).Whoosh(0, 0.42, 1500, 260, 0.9, 1.3, 0.1).Metal(0, 1480 + 60 * v, 0.28, 0.6).Thump(0, 170, 48, 0.03, 0.12, 1, 2.4).Str(0, Fs4, 0.6, 0.5).Nave(0.25));
        Def("sfx.owl.cut_v", 2, -11, 0.9, (s, v) => s.Whoosh(0, 0.3, 7500, 1900, 1.3, 1.5, 0.08).Metal(0, 2480 + 80 * v, 0.22, 0.6).Crack(0, 1500, 11000, 0.03, 0.7).Crack(0.16, 500, 5000, 0.02, 0.4).Str(0, Cs5, 0.6, 0.5).Nave(0.25));
        // paper and a point
        Def("sfx.owl.quill", 4, -16, 0.28, (s, v) => s.Whoosh(0, 0.2, 1500 + 170 * v, 4700, 2, 1.1, 0.25).Crack(0, 2200, 9000, 0.004, 0.6).Metal(0.004, 3500 + 150 * v, 0.02, 0.35).Plume(0, 0.24, 800, 500, 0.5, 0.2));
        Def("sfx.owl.moth", 3, -19, 0.6, (s, v) => { for (int k = 0; k < 14; k++) s.Whoosh(0.04 * k, 0.036, 620 + 70 * v, 1500 + 90 * v, 1.5, 0.8 * (1 - k / 16.0), 0.4); s.Ghostly(0, new[] { B4, D5, Fs5 }[v], 0.4, 0.25); });
        // a pinch of dust and a tiny regret
        Def("sfx.owl.moth_die", 3, -15, 0.35, (s, v) => s.Crack(0, 900, 5000, 0.012, 0.9).Whoosh(0, 0.26, 2400, 800, 1.1, 0.9, 0.08).Ghostly(0.01, new[] { D6, Cs6, B5 }[v], 0.22, 0.7));
        Def("sfx.owl.candle", 3, -16.5, 0.45, (s, v) => s.Whoosh(0, 0.12, 700 + 90 * v, 1900, 1, 1.3, 0.55).Crack(0.07, 1200, 6000, 0.01, 0.5).Whoosh(0.1, 0.32, 2900, 4600, 1.6, 0.35, 0.15).Tone(0.08, 210 + 20 * v, 120, 0.12, 0.06, 0.5));
        // the X that was still hanging there
        Def("sfx.owl.ghost", 2, -11, 0.8, (s, v) => s.Whoosh(0, 0.05, 900, 3000, 1, 0.8, 0.9).Blade(0.03, 1, 1.1 + 0.05 * v, 0.16).Blade(0.075, 0.9, 0.92, 0.2).Str(0.03, B4, 0.5, 0.7).Ghostly(0.03, B5, 0.4, 0.4).Plume(0.05, 0.6, 1800, 600, 1.1, 0.12).Nave(0.3));
        // whoever stood in the dark
        Def("sfx.owl.dark", 2, -11, 0.8, (s, v) => s.Plume(0, 0.3, 300, 1200, 1.3, 0.15).Blade(0.02, 1, 0.75 + 0.06 * v, 0.14).Thump(0.02, 190, 50, 0.03, 0.1, 1, 2.2).Bowing(0.02, Fs3, 0.3, 0.8, 0, true, 0.01).Nave(0.35));
        // almost nothing: that is how you know it is him
        Def("sfx.owl.glide", 3, -27, 0.8, (s, v) => s.Plume(0, 0.78, 260 + 30 * v, 420, 1, 0.5).Whoosh(0, 0.78, 1500, 2100, 1.4, 0.12, 0.5));
        // two lids, and two violet lights behind them. Low and close, so that nobody takes it for the glint
        Def("sfx.owl.eyes", 2, -12.5, 0.75, (s, v) => s.Crack(0, 500, 2600, 0.012, 0.9).Crack(0.07, 500, 2600, 0.012, 0.9).Bowing(0, D4 + v, 0.55, 0.9, 0.3, true, 0.02).Bowing(0, Cs4 + v, 0.55, 0.7, 0.3, true, 0.02).Hoot(0.1, 0.5, 262 + 15 * v, 247, 0.7, 0.4).Pulse(0, 0.8).Nave(0.3));

        // ---- the belfry ----
        // three great bells, each deeper than the last: B, F sharp, B. The last one is felt more than heard
        double[] tolls = { B3, Fs3, B2 }; for (int k = 0; k < 3; k++) { int q = k; Def($"sfx.owl.bell_{q + 1}", 1, new[] { -8.5, -8, -7 }[q], 3.4, (s, v) => s.Toll(0, tolls[q], 3.4, 1).Toll(0, tolls[q] - 12, 3.4, 0.4, 0).Metal(0, 1300 - 280 * q, 0.06, 0.6, 0.93).Thump(0, 230, 60, 0.02, 0.09 + 0.03 * q, 0.9).Crack(0, 400, 5000, 0.01, 0.6).Nave(0.3, 2.6).Fade(2.2, 3.38)); }
        // struck while nobody was listening: a pot
        Def("sfx.owl.bell_dull", 2, -13, 0.5, (s, v) => s.Metal(0, 520 + 40 * v, 0.05, 1, 0.9).Tone(0, 247, 240, 0.3, 0.06, 0.6, 1).Thump(0, 260, 120, 0.01, 0.03, 0.7).Creak(0.12, 0.3, 14, 9, 300, 0.35));
        // the great bell tears itself loose and takes the floor with it
        Def("sfx.owl.bell_break", 1, -5.5, 3.6, (s, v) => { s.Crack(0, 700, 7000, 0.012, 0.9).Creak(0.02, 0.32, 30, 90, 240, 0.9).Metal(0.1, 640, 0.1, 0.5); double t = 0.36; s.Thump(t, 200, 36, 0.06, 0.26, 1.3, 3).Boom(t, 0.9, 0.8, 20).Crack(t, 200, 5000, 0.08, 1.1).Toll(t, B1, 3.2, 1.1).Toll(t, B1 + 12, 2.8, 0.5).Metal(t, 390, 0.3, 0.6, 0.93).Rubble(t, 1.7, 34, 0.9); for (int i = 0; i < 4; i++) s.Cane(t + 0.12 + 0.2 * i, 210 + 45 * i, 0.7, 0.04); s.Toll(1.15, Fs2, 1.6, 0.35).Toll(1.65, D2, 1.6, 0.25).Whoosh(t, 2.6, 900, 180, 0.6, 1.2, 0.08).Nave(0.25, 2.4).Fade(2.5, 3.58); });
        // hoo-OOH. Owls have very good ears
        Def("sfx.owl.deaf", 2, -10, 0.75, (s, v) => s.Hoot(0.02, 0.2, 560 + 40 * v, 980, 1, 0.5, 0.01).Hoot(0.2, 0.48, 980, 300, 1.1, 0.6, 0.02).Voice(0.2, 0.4, 480, 220, 1100, 600, 0.5, 0.4).Flap(0.16, 0.5, 0.8).Tone(0.05, 3950, 3950, 0.65, 0.4, 0.07));
        // paper: turned, torn a little, and it was the best page
        Def("sfx.owl.page", 2, -17, 0.55, (s, v) => { s.Whoosh(0, 0.3, 1700 + 200 * v, 3900, 1, 1, 0.55).Whoosh(0.2, 0.3, 3600, 1600, 1, 0.8, 0.25); for (int i = 0; i < 9; i++) s.Crack(0.05 + 0.4 * s.R.NextDouble(), 1500, 7500, 0.003, 0.35); s.Thump(0.32, 240, 140, 0.01, 0.015, 0.4); });
        // something breaks loose: slate, a rafter, coloured glass
        Def("sfx.owl.crash", 3, -12, 1.1, (s, v) => { s.Thump(0, 180, 52, 0.03, 0.1, 1, 2.2).Crack(0, 300, v == 2 ? 9000 : 5000, 0.04, 1); if (v == 0) { s.Rubble(0.02, 0.8, 20, 0.9); for (int i = 0; i < 7; i++) s.Glass(0.05 + 0.7 * s.R.NextDouble(), 900 + 500 * s.R.NextDouble(), 0.35, 0.03); } if (v == 1) for (int i = 0; i < 6; i++) s.Cane(0.02 + 0.6 * s.R.NextDouble(), 180 + 180 * s.R.NextDouble(), 0.8, 0.05); if (v == 2) s.Shatter(0, 0.7, 24, 1); s.Nave(0.2); });

        // ---- acts ----
        // the tune runs up, stops one note early, and the whole band finishes it for him
        Def("sfx.owl.act_change", 1, -8, 3.0, (s, v) => { double[] n = { Fs4, B4, Cs5, D5 }, at = { 0, 0.22, 0.55, 0.66 }; for (int i = 0; i < 4; i++) s.Str(at[i], n[i], 0.5, 1).Add(Owl.Piano(s.R, n[i] - 12, 0.5, 0.7), at[i], 0.6); s.Hoot(0.66, 0.42, 494, 587, 0.5, 0.4).Inhale(0.5, 0.6, 300, 3500, 0.7); double h = 1.15; s.Heavy(h, G2, 1.4, 1).Heavy(h, G2 + 12, 1.3, 0.4).Thump(h, 200, 40, 0.05, 0.22, 1.2, 2.8).Crack(h, 1800, 12000, 0.25, 0.5).Str(h, Fs5, 1.2, 0.7).Toll(h, G3, 1.6, 0.3); foreach (double m in new[] { G3, B3, D4, Fs4 }) s.Sung(h, m, 1.0, 0.3, 1, 0.03); s.Plume(h, 1.6, 2200, 400, 0.8, 0.08).Nave(0.25, 2.2).Fade(2.3, 2.98); });
        // both swords go down. The pen, one line; and the tune comes home for the only time
        Def("sfx.owl.defeat", 1, -11, 4.4, (s, v) =>
        {
            s.Heavy(0, B2, 0.7, 0.9).Thump(0, 210, 48, 0.03, 0.14, 1).Hoot(0.05, 0.55, 520, 220, 0.9, 0.5).Metal(0.7, 1750, 0.12, 0.8).Crack(0.7, 1500, 9000, 0.006, 0.6).Metal(0.93, 1980, 0.12, 0.7).Metal(1.02, 1980, 0.06, 0.3); for (int i = 0; i < 7; i++) s.Whoosh(1.35 + 0.085 * i, 0.075, 2700 + 500 * (i % 2), 4200, 2.4, 0.35, 0.5);
            double[] n = { Cs5, B4, As4, B4 }, at = { 2.15, 2.5, 2.72, 3.05 }, d = { 0.5, 0.4, 0.5, 1.3 }; for (int i = 0; i < 4; i++) s.Str(at[i], n[i], d[i], 0.9, 0.6); s.Str(2.15, Fs2 + 12, 0.85, 0.5).Str(3.05, B2, 1.3, 0.7).Str(3.1, Fs3, 1.2, 0.5).Str(3.15, 63, 1.2, 0.55); s.Nave(0.35, 2.4).Fade(3.9, 4.38);
        });
        // soft, low, and always as if he had just sighed
        Def("sfx.dialogue.owl", 4, -21.5, 0.12, (s, v) => s.Hoot(0, 0.115, new[] { 233.0, 262, 208, 247 }[v], new[] { 220.0, 233, 220, 208 }[v], 1, 0.9, 0.012));

        // ---- Funky's remixes: few blows, late ones. The clavinet and the pops are his, the sadness is borrowed. From the start of the move ----
        // past him without a sound. Click at 0.31, and only then, 0.40, the cut
        Def("sfx.remix.owl.silent_wing", 2, -11.5, 0.85, (s, v) => s.Plume(0, 0.3, 500, 1100, 0.35, 0.4).Crack(0.31, 1800, 9000, 0.005, 0.7).Metal(0.31, 1700, 0.03, 0.4).Blade(0.4, 1.3, 0.95 + 0.07 * v, 0.14).Thump(0.4, 220, 65, 0.02, 0.07, 0.9).Clavi(0.4, Fs4 + 5 * v, 0.1, 0.9).Pop(0.4, B2, 0.14, 0.8).Str(0.4, B4, 0.3, 0.5).Nave(0.16));
        // up, a held note, and down on 0.54
        Def("sfx.remix.owl.falling_feather", 2, -10.5, 1.05, (s, v) => s.Plume(0, 0.32, 420, 1700, 1, 0.5).Clavi(0.02, B3, 0.05, 0.6).Clavi(0.1, D4, 0.05, 0.6).Clavi(0.18, Fs4, 0.05, 0.7).Bowing(0.18, B4 + 2 * v, 0.26, 0.5, 0, true, 0.04).Whoosh(0.42, 0.13, 2600, 900, 1.3, 1, 0.8).Blade(0.54, 1.1, 0.85, 0.12).Thump(0.54, 230, 48, 0.03, 0.11, 1.1, 2.4).Clavi(0.54, B4, 0.12, 0.8).Pop(0.54, B2, 0.2, 0.9).Heavy(0.54, B2, 0.2, 0.4).Nave(0.16));
        // three rings on 0.20, 0.44, 0.68
        Def("sfx.remix.owl.moonlit_lament", 2, -11.5, 1.2, (s, v) => { double[] n = v == 0 ? new[] { B4, D5, Fs5 } : new[] { Fs4, B4, D5 }; for (int i = 0; i < 3; i++) { double t = 0.2 + 0.24 * i; s.Whoosh(t - 0.05, 0.24 + 0.05 * i, 1300 + 250 * i, 3000 + 500 * i, 1.1, 0.9 + 0.12 * i, 0.35).Clavi(t, n[i], 0.09, 0.8).Str(t, n[i], 0.45, 0.6).Pop(t, new[] { B2, A2, G2 }[i], 0.12, 0.6).Metal(t, 1900 + 200 * i, 0.08, 0.35).Thump(t, 200, 80, 0.015, 0.04 + 0.01 * i, 0.6); } s.Nave(0.18); });
        // a waltz for two, one of them made of feathers: 0.16, 0.50, 0.92, 1.18
        Def("sfx.remix.owl.midnight_waltz", 2, -11.5, 1.65, (s, v) => { double[] at = { 0.16, 0.5, 0.92, 1.18 }, n = v == 0 ? new[] { Fs4, B4, D5, Fs5 } : new[] { D5, Cs5, B4, B5 }; for (int i = 0; i < 4; i++) s.Plume(at[i] - 0.08, 0.3, 700 + 150 * i, 2100, 0.9, 0.35).Blade(at[i], 0.6 + 0.12 * i, 1 + 0.05 * i, 0.08).Clavi(at[i], n[i], 0.12, 0.85).Bowing(at[i], n[i], 0.22, 0.5, 0, false, 0.02).Pop(at[i], new[] { B2, G2, E2 + 12, Fs2 }[i], 0.14, 0.6).Thump(at[i], 200, 80, 0.015, 0.04, 0.5); s.Clavi(0.33, D4, 0.04, 0.4).Clavi(0.72, D4, 0.04, 0.4).Nave(0.18); });
        // 0.14, 0.26, he walks off, click at 0.66, and at 0.80 it is still true
        Def("sfx.remix.owl.final_goodbye", 1, -9, 1.5, (s, v) => s.Blade(0.14, 0.8, 1, 0.08).Clavi(0.14, B4, 0.07, 0.7).Pop(0.14, B2, 0.1, 0.6).Blade(0.26, 0.85, 1.15, 0.1).Clavi(0.26, As4, 0.07, 0.7).Crack(0.66, 1800, 9000, 0.005, 0.5).Metal(0.66, 1700, 0.03, 0.35).Blade(0.8, 1.2, 0.8, 0.25).Blade(0.82, 0.8, 1.2, 0.2).Thump(0.8, 230, 42, 0.045, 0.18, 1.3, 2.8).Heavy(0.8, B2, 0.45, 0.8).Clavi(0.8, B4, 0.16, 0.7).Clavi(0.8, Fs5, 0.16, 0.5).Pop(0.8, B1 + 12, 0.3, 0.8).Plume(0.83, 0.6, 1800, 500, 0.7, 0.1).Nave(0.2));
        // a coat full of feathers and then nobody
        Def("sfx.remix.owl.shadow_glide", 2, -18, 0.6, (s, v) => s.Plume(0, 0.5, 420 + 60 * v, 900, 1.2, 0.3).Whoosh(0, 0.12, 1800, 700, 1, 0.7, 0.2).Hoot(0.02, 0.36, 294 + 20 * v, 330, 0.25, 0.8).Clavi(0, B3 + 3 * v, 0.03, 0.2));

        // ---- the raven's quill: a flick, and nothing. Then it has thought about it ----
        Def("sfx.hand.raven_quill.throw", 2, -21, 0.3, (s, v) => s.Whoosh(0, 0.13, 1500 + 200 * v, 4300, 1.8, 1, 0.25).Crack(0, 1500, 6000, 0.003, 0.5).Plume(0.08, 0.2, 1300, 600, 0.4, 0.2).Fade(0.18, 0.295));
        Def("sfx.hand.raven_quill.burst", 2, -19.5, 0.26, (s, v) => s.Ghostly(0, B5 + 2 * v, 0.08, 0.5).Whoosh(0.03, 0.2, 1200, 5200 + 300 * v, 1.9, 1.1, 0.6).Metal(0.03, 3300, 0.02, 0.2).Fade(0.18, 0.255));
        Def("sfx.hand.raven_quill.hit", 4, -12.0, 0.34, (s, v) => s.Struck(0.35).Metal(0, 2350 + 130 * v, 0.028, 0.5).Str(0, new[] { B4, D5, Fs5, Cs5 }[v], 0.12, 0.6).Plume(0.015, 0.2, 2200, 900, 0.5, 0.15).Dense(1.8).Fade(0.2, 0.335));
        Def("sfx.hand.raven_quill.bounce", 2, -24, 0.14, (s, v) => s.Crack(0, 900, 4000, 0.005, 0.7).Add(Ins.Block(900 + 90 * v, 0.5, 0.004)).Whoosh(0.02, 0.1, 1500, 800, 1, 0.4, 0.2).Fade(0.08, 0.136));

        // ---- the last trash bin ----
        // it had been waiting for this: the lid, the bang, and then the street itself gives way and there is a pipe where the floor was
        Def("sfx.punk.blowout", 1, -5, 3.0, (s, v) =>
        {
            s.Bang(0, 1.3, 0.07, 100).Boom(0, 0.9, 1.2, 24).Tin(0, 175, 1.1, 0.25).Beater(0, 1).Power(0, 33, 0.7, 0.6, -5, 0.3).Crack(0, 180, 5500, 0.08, 1); for (int i = 0; i < 4; i++) s.Bang(0.1 + 0.075 * i, 0.55 - 0.08 * i, 0.025, 170 + 25 * i);
            s.Creak(0.22, 0.3, 40, 130, 170, 0.8).Thump(0.5, 150, 34, 0.07, 0.3, 1.3, 3).Crack(0.5, 150, 4000, 0.12, 1.1).Rubble(0.5, 1.7, 44, 1).Pipe(0.52, 130, 0.5, 0.8, 0.8).Whoosh(0.5, 2.1, 900, 170, 0.6, 1.6, 0.06).Splash(0.95, 0.9, 0.8).Junk(0.3, 1.7, 18, 0.5); for (int i = 0; i < 9; i++) s.Tin(1.5 + 0.9 * (1 - Math.Pow(1 - i / 9.0, 1.7)), 330 + 9 * i, 0.35 * (1 - i / 11.0), 0.05); s.Room(0.2, 0.84).Squash(1.7).Fade(2.3, 2.98);
        });

        // ---- places (stereo, circular) ----
        // rain on slate, a gutter that cannot keep up, and a long way off somebody moves the furniture of the sky
        All.Add(new Def("sfx.ambience.roof_rain", -30, true, () => Amb(16, 8500, (s, side) =>
        {
            double W(double u, int k, double at = 0) => Math.Sin(Tau * (k * u + at)); s.Wind(u => 2600 + 300 * W(u, 2, side * 0.2), 0.7, u => 0.36 + 0.06 * W(u, 3, side * 0.3)).Wind(u => 900 + 150 * W(u, 3), 0.6, u => 0.3 + 0.07 * W(u, 2, side * 0.2)).Wind(u => 170 + 30 * W(u, 2, 0.3), 0.9, u => 0.45 + 0.25 * W(u, 1, 0.1)).Wind(u => 62, 1.2, u => 2.6 * Math.Pow(Math.Max(0, W(u, 1, -0.55)), 4) * (1 + 0.4 * W(u, 23)));
            s.Drops(0, 16, 420, 900, 2700, 0.07).Drops(0, 16, 60, 420, 900, 0.16); var both = new Random(71); double t = 0; while (t < 15.9) { s.Add(Pnk.Drip(76 + both.Next(3) * 2, 1), t, side == 0 ? 0.1 : 0.05); t += 0.31 + 0.12 * both.NextDouble(); } s.Nave(0.12, 1.2);
        })));
        // wind that has found the louvres, old wood, a rope, and the bells who hum a little even when nobody touches them
        All.Add(new Def("sfx.ambience.belfry", -29, true, () => Amb(16, 8600, (s, side) =>
        {
            double W(double u, int k, double at = 0) => Math.Sin(Tau * (k * u + at)); s.Wind(u => 330 + 110 * W(u, 2, side * 0.15) + 40 * W(u, 5), 5, u => 0.35 + 0.25 * W(u, 2, 0.1 + side * 0.1)).Wind(u => 760 + 200 * W(u, 1, side * 0.2) + 60 * W(u, 3), 7, u => 0.16 + 0.13 * W(u, 3, side * 0.2)).Wind(u => 140, 0.8, u => 1 + 0.3 * W(u, 2)); foreach (double m in new[] { B2, Fs3 }) { double f = Math.Round(Hz(m) * 16) / 16; for (int i = 0; i < s.X.Length; i++) { double x = i / (double)SR; s.X[i] += (float)(Math.Sin(Tau * f * x) * 0.035 * (1 + 0.7 * W(x / 16, m == B2 ? 3 : 4, side * 0.25))); } }
            var n = s.R; for (int i = 0; i < 5; i++) s.Creak((i + 0.6 * n.NextDouble()) * 3.2, 0.35 + 0.3 * n.NextDouble(), 9, 5 + 9 * n.NextDouble(), 210 + 70 * i, 0.12); for (int i = 0; i < 3; i++) s.Plume((i + 0.5 * n.NextDouble()) * 5, 0.5, 600, 900, 0.12); s.Nave(0.4, 2.8);
        })));
    }

    /// <summary>What the player has to rely on: the glint is exactly 0.3 s, starts at once, is one beat, and carries its note; the breath before it leaves that note free; nothing of his is louder than his last blow.</summary>
    public static int CheckOwl()
    {
        int bad = 0; void Say(string what, bool ok) { if (!ok) bad++; Console.WriteLine($"  {what,-86}{(ok ? "ok" : "FAIL")}"); } float[] X(string id) => Render(All.First(d => d.Name == id))[0]; Console.WriteLine("the glint and the breath before it");
        var g = X("sfx.owl.glint"); var h = X("sfx.owl.hold"); double on = 0; double top = g.Max(v => Math.Abs(v)); while (Math.Abs(g[(int)on]) < top * 0.1) on++; Say($"glint {g.Length / (double)SR:F3} s, begins after {on / SR * 1000:F1} ms", g.Length == (int)(0.3 * SR) && on < SR * 0.004);
        double B(float[] x, double a, double b) => Measure.Band(x, a, b, 0.05).Max(); double edge = B(g, 2700, 3300), body = B(g, 50, 250), hold = B(h, 2700, 3300); Say($"its edge {edge:F1} dB, its heartbeat {body:F1} dB: two places at once", edge > -22 && body > -16); Say($"the held breath leaves the note alone: {edge - hold:F0} dB under it", edge - hold > 25);
        double half = Measure.Band(g, 2700, 3300, 0.02).TakeLast(5).Max(); Say($"the edge is strongest just before the blow: {half:F1} dB", half > edge - 3);
        foreach (int k in new[] { 1, 2 }) { double Low(int i) { var x = X("sfx.owl.bell_" + i); var p = Enumerable.Range(35, 50).Select(m => (m, p: Math.Sqrt(Power(x, Hz(m))))).ToArray(); return p.Sum(q => q.m * q.p) / p.Sum(q => q.p); } Say($"the notes of bell {k + 1} lie deeper than those of bell {k}: {Low(k):F1} to {Low(k + 1):F1}", Low(k + 1) < Low(k)); }
        return bad;
    }
    static double Power(float[] x, double f) { double a = 0, c = 0, w = Tau * f / SR; int n = Math.Min(x.Length, SR); for (int i = SR / 20; i < n; i++) { a += x[i] * Math.Cos(w * i); c += x[i] * Math.Sin(w * i); } return a * a + c * c; }
}

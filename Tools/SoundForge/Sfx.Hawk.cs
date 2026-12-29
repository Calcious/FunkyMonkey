using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Synth Hawk's voice and Funky's remixes of it. Everything pitched is in A minor, the key of his music.
/// Telegraphs last exactly as long as the attack's telegraph, each with its own gesture. Most peak at the end, the moment to move; the divebomb and the strafe
/// are loudest at the start, because he is leaving.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>Laser shot: a saw falling (or rising) fast from f0 to f1.</summary>
        public S Zap(double t, double f0, double f1, double tau, double dur, double g, double cut = 7000)
        { double a = 0, b = 0.5; var lp = new Svf(); return Gen(t, dur, x => { double f = f1 + (f0 - f1) * Math.Exp(-x / tau); lp.P(Syn.Saw(ref a, f) + 0.6 * Syn.Saw(ref b, f * 1.007), cut, 0.9); return Math.Tanh(lp.Low * 1.6) * Math.Min(1, x / 0.0015) * Math.Exp(-x / (dur * 0.4)) * g; }); }
        /// <summary>Held neon tone whose pitch, filter and level all grow towards the end.</summary>
        public S Charge(double t, double dur, double m0, double m1, double c0, double c1, double g, double curve = 2, double flutter = 0)
        { double a = 0, b = 0.3, p = 0; var lp = new Svf(); return Gen(t, dur, x => { double u = x / dur, e = Math.Pow(u, curve), f = Hz(m0 + (m1 - m0) * e); p += flutter * (0.4 + e) / SR; lp.P(Syn.Saw(ref a, f) * 0.6 + Syn.Saw(ref b, f * 1.006) * 0.6, c0 * Math.Pow(c1 / c0, u), 1.6); return Math.Tanh(lp.Low * 1.5) * (0.15 + 0.85 * e) * Math.Min(1, x / 0.01) * (flutter > 0 ? 0.55 + 0.45 * Math.Sin(Tau * p) : 1) * g; }); }
        /// <summary>Wide synth chord, the hawk's answer to the goat's power chord. The filter falls from c0 to c1.</summary>
        public S Chord(double t, double[] midi, double dur, double g, double c0 = 6000, double c1 = 700, double dec = 0.5)
        {
            var ph = midi.SelectMany(_ => new[] { R.NextDouble(), R.NextDouble(), R.NextDouble() }).ToArray(); var lp = new Svf();
            return Gen(t, dur, x => { double o = 0; for (int i = 0; i < midi.Length; i++) for (int k = 0; k < 3; k++) o += Syn.Saw(ref ph[i * 3 + k], Hz(midi[i]) * (1 + (k - 1) * 0.006)); lp.P(o / midi.Length * 0.6, c1 + (c0 - c1) * Math.Exp(-x / (dur * 0.3)), 1); return Math.Tanh(lp.Low * 1.8) * Math.Min(1, x / 0.003) * Math.Exp(-x / dec) * g; });
        }
        public S Pluck(double t, double midi, double dur, double g, double cut = 4000) => Add(Syn.Arp(midi, dur, 1, cut), t, g);
        public S Bell(double t, double midi, double dur, double g, double decay = 0.4) => Add(Syn.Bell(midi, dur, 0.9, decay), t, g);
        /// <summary>Electric hum with sparks: rectified mains tone plus noise bursts.</summary>
        public S Buzz(double t, double dur, double f, double g, double rough = 0.5)
        { double p = 0, n = 0; var bp = Biquad.BandPass(2600, 0.7); return Gen(t, dur, x => { p += Tau * f / SR; if (R.NextDouble() < 0.004) n = R.NextDouble(); n *= 0.998; return (Math.Tanh(Math.Sin(p) * 5 + Math.Sin(p * 2.01) * 2) * 0.4 + bp.P(R.Bi()) * n * rough * 4) * Math.Min(1, x / 0.01) * g; }); }
        /// <summary>Funky's stamp on a stolen sound: popped bass and a clavinet through an envelope filter.</summary>
        public S Funk(double t, double midi, double dur, double g)
        {
            var o = Ins.SlapBass(R, midi - 12, dur, 0.95, true, false); var c = Ins.Clav(R, midi, dur, 1, false); var y = Syn.Stab(R, midi, dur, 0.9, 2500); var f = new Svf(); var x = new float[y.Length];
            for (int i = 0; i < x.Length; i++) { double u = i / (double)SR, v = y[i] * 0.8 + (i < o.Length ? o[i] * 0.7 : 0) + (i < c.Length ? c[i] * 1.1 : 0); f.P(v, 450 + 2600 * Math.Sin(Math.PI * Math.Min(1, u / 0.16)), 2.6); x[i] = (float)(v * 0.45 + f.Band * 0.8); }
            return Add(x, t, g);
        }
    }

    /// <summary>Own seed range, so nothing here can change the older files.</summary>
    static void Hawk()
    {
        int seed = 1000;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D(id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x; }); }
        const double A1 = 33, A2 = 45, E3 = 52, A3 = 57, C4 = 60, D4 = 62, E4 = 64, G4 = 67, A4 = 69, C5 = 72, D5 = 74, E5 = 76, G5 = 79, A5 = 81, C6 = 84, E6 = 88, A6 = 93;

        // ---- telegraph and impact, attack by attack ----
        // one clean line tightening: the click of the sheath, then a single tone drawn upwards
        Def("sfx.hawk.laser_draw.telegraph", 1, -15, 0.7, (s, v) => s.Metal(0, 1900, 0.04, 0.5).Crack(0, 2000, 9000, 0.006, 0.6).Tone(0.04, Hz(A4), Hz(A6), 0.65, 9, 0.45, 1, 0.35).Tone(0.04, Hz(A3), Hz(A5), 0.65, 9, 0.35, 0, 0.3).Whoosh(0.1, 0.6, 1500, 7000, 3, 0.5, 0.94));
        Def("sfx.hawk.laser_draw.impact", 2, -12, 0.65, (s, v) => s.Zap(0, 5200 + v * 500, 220, 0.04, 0.4, 0.9).Whoosh(0, 0.25, 7000, 1200, 1.2, 1, 0.12).Metal(0.03, 1700 + v * 160, 0.12, 0.45).Thump(0, 170, 55, 0.02, 0.06, 0.8).Chord(0, new[] { A3, E4 }, 0.5, 0.3, 5000, 500, 0.15).Room(0.15));
        // two talons unsheathed, left and right
        Def("sfx.hawk.neon_cross.telegraph", 1, -15, 0.65, (s, v) => { for (int i = 0; i < 2; i++) { double t = 0.02 + i * 0.27; s.Whoosh(t, 0.24, 1800 + i * 900, 7500, 3.5, 1, 0.75).Metal(t + 0.15, 2500 + i * 650, 0.07, 0.6, 0.98).Pluck(t, i == 0 ? E5 : 82, 0.2, 0.6, 5000); } s.Buzz(0.45, 0.2, 220, 0.25); });
        Def("sfx.hawk.neon_cross.impact", 2, -12, 0.7, (s, v) => { for (int i = 0; i < 2; i++) s.Whoosh(i * 0.11, 0.2, 5200 - i * 1000, 900, 1.3, 1, 0.2).Zap(i * 0.11, 3600 + i * 900 + v * 300, 330, 0.03, 0.22, 0.6).Metal(i * 0.11 + 0.01, 1500 + i * 350, 0.07, 0.4); s.Thump(0.11, 180, 58, 0.02, 0.07, 0.8).Chord(0.11, new[] { A3, 63.0, A4 }, 0.5, 0.35, 6000, 600, 0.18).Room(0.12); });
        // three lights switch on, in the order he will use them
        Def("sfx.hawk.afterimage_array.telegraph", 1, -14.5, 0.9, (s, v) => { double[] n = { A4, C5, E5 }; for (int i = 0; i < 3; i++) s.Pluck(i * 0.24, n[i], 0.16, 0.8, 5000).Bell(i * 0.24, n[i] + 12, 0.12, 0.45, 0.12).Crack(i * 0.24, 2500, 9000, 0.004, 0.5).Tone(i * 0.24, Hz(n[i]), Hz(n[i]), 0.88 - i * 0.24, 9, 0.13, 1, 0.1); s.Whoosh(0.55, 0.35, 1200, 6000, 1.6, 0.8, 0.92); });
        Def("sfx.hawk.afterimage_array.impact", 2, -13, 0.48, (s, v) => s.Whoosh(0, 0.22, 900, 6500, 1.3, 1.1, 0.25).Zap(0, 700, 2600 + v * 400, 0.05, 0.16, 0.45).Zap(0.05, 4200, 300, 0.03, 0.2, 0.6).Metal(0.05, 1900 + v * 200, 0.06, 0.4).Thump(0.04, 170, 60, 0.02, 0.05, 0.75).Pluck(0.04, v == 0 ? A4 : E4, 0.15, 0.4));
        // a wheel of notes that spins faster and faster
        Def("sfx.hawk.prism_spiral.telegraph", 1, -14.5, 0.7, (s, v) => { double[] n = { A4, C5, E5, G5 }; double t = 0; for (int i = 0; t < 0.64; i++) { s.Pluck(t, n[i % 4] + (i / 4) * 2.4, 0.04, 0.45 + 0.35 * t, 3000 + 5000 * t); t += 0.085 * Math.Pow(0.92, i); } s.Charge(0, 0.7, A3, A4, 500, 4500, 0.35, 2, 34).Whoosh(0.1, 0.6, 700, 5000, 1.2, 0.5, 0.93); });
        Def("sfx.hawk.prism_spiral.impact", 2, -13.5, 0.95, (s, v) => { for (int i = 0; i < 4; i++) s.Whoosh(i * 0.15, 0.22, 1200 + i * 500, 4000 + i * 900, 1.5, 1 - i * 0.12, 0.35); double[] n = { A5, G5, E5, C5, A4, G4 }; for (int i = 0; i < 6; i++) s.Bell(0.02 + i * 0.07, n[(i + v * 2) % 6] + 12, 0.1, 0.32, 0.25); s.Thump(0, 190, 58, 0.02, 0.08, 0.8).Zap(0, 900, 3400, 0.2, 0.55, 0.3).Room(0.2); });
        // he blasts off: a rocket that leaves upwards
        Def("sfx.hawk.neon_divebomb.telegraph", 1, -14, 0.6, (s, v) => s.Thump(0, 150, 50, 0.03, 0.08, 1).Crack(0, 400, 5000, 0.05, 0.7).Whoosh(0, 0.6, 350, 5200, 0.9, 1.2, 0.35).Tone(0.02, 160, 1500, 0.57, 9, 0.3, 1, 0.02, 0.02).Tone(0.02, 162, 1580, 0.57, 9, 0.2, 2, 0.02));
        Def("sfx.hawk.neon_divebomb.impact", 2, -9.5, 1.5, (s, v) => s.Zap(0, 3800, 70, 0.05, 0.4, 0.7).Thump(0, 260, 34 + v * 2, 0.05, 0.28, 1.5, 3).Crack(0, 250, 8000, 0.07, 1.1).Chord(0, new[] { A1 + 12, E3, A3, C4 }, 1.3, 0.6, 7000, 300, 0.45).Whoosh(0.05, 1, 4000, 500, 0.8, 0.7, 0.08).Metal(0.02, 1250 + v * 120, 0.2, 0.35).Room(0.3, 0.84));
        // the machine boots: mains hum, then four counted chords at the tempo of the grid's music
        Def("sfx.hawk.neon_grid.telegraph", 1, -14, 1.0, (s, v) => { s.Buzz(0, 0.99, 55, 0.4, 0.8); double[][] c = { new[] { A3, E4 }, new[] { A3, 65.0 }, new[] { A3, E4 }, new[] { 58.0, 65, 70 } }; for (int i = 0; i < 4; i++) s.Chord(i * 0.25, c[i], i == 3 ? 0.24 : 0.16, 0.5 + 0.12 * i, 2500 + i * 1500, 600, 0.12).Crack(i * 0.25, 2500, 9000, 0.004, 0.4); s.Charge(0.2, 0.8, A2, A3, 300, 3500, 0.35); });
        Def("sfx.hawk.neon_grid.impact", 2, -13, 0.6, (s, v) => s.Zap(0, 6000, 440, 0.025, 0.2, 0.7).Buzz(0.01, 0.42, 110, 0.4, 0.6).Tone(0.01, Hz(v == 0 ? A5 : C6), Hz(v == 0 ? A5 : C6), 0.5, 0.14, 0.35, 2).Crack(0, 1500, 10000, 0.012, 0.9).Thump(0, 160, 60, 0.015, 0.05, 0.6).Room(0.15));
        // an engine leaving: high to low, like something passing behind you
        Def("sfx.hawk.skyline_strafe.telegraph", 1, -14.5, 0.6, (s, v) => { for (int i = 0; i < 3; i++) s.Tone(i * 0.19, Hz(E6), Hz(E6), 0.09, 0.2, 0.4, 2, 0.003); s.Tone(0, 880, 300, 0.59, 9, 0.35, 1, 0.03, 0.015).Tone(0, 1318, 450, 0.59, 9, 0.2, 1, 0.03, 0.015).Whoosh(0, 0.6, 4500, 700, 1, 1, 0.3); });
        Def("sfx.hawk.skyline_strafe.impact", 2, -13.5, 0.75, (s, v) => s.Tone(0, 1250 + v * 80, 380, 0.6, 0.25, 0.4, 1, 0.03).Tone(0, 840, 255, 0.6, 0.25, 0.35, 1, 0.03).Whoosh(0, 0.65, 5500, 500, 0.8, 1.4, 0.2).Thump(0.08, 140, 52, 0.03, 0.09, 0.9).Crack(0.06, 500, 6000, 0.04, 0.5).Room(0.15));
        // a run on muted keys, up the stairs the bolts will take
        Def("sfx.hawk.arpeggio.telegraph", 1, -15, 0.6, (s, v) => { double[] n = { A3, C4, E4, G4, A4, C5, E5, A5 }; for (int i = 0; i < 8; i++) s.Pluck(i * 0.07, n[i], i == 7 ? 0.1 : 0.03, 0.6 + 0.05 * i, 1500 + 500 * i); });
        Def("sfx.hawk.arpeggio.impact", 2, -13, 0.6, (s, v) => s.Chord(0, v == 0 ? new[] { A3, E4, A4, C5 } : new[] { A3, D4, A4, D5 }, 0.5, 0.75, 6500, 500, 0.16).Pluck(0, A5, 0.12, 0.5, 6000).Thump(0, 160, 58, 0.02, 0.06, 0.7).Crack(0, 2000, 9000, 0.008, 0.5).Room(0.18));
        // a chord that should not exist, swelling behind static
        Def("sfx.hawk.thunder_chord.telegraph", 1, -13.5, 0.9, (s, v) => { foreach (double m in new[] { A2, 51.0, A3, 58, 63 }) s.Charge(0, 0.9, m, m + 0.25, 250, 3800, 0.24, 1.7); for (int i = 0; i < 18; i++) s.Crack(0.9 * Math.Sqrt(s.R.NextDouble()) * 0.97, 2000, 9000, 0.004 + 0.006 * s.R.NextDouble(), 0.7); s.Tone(0, 45, 60, 0.89, 9, 0.35, 1, 0.5); });
        Def("sfx.hawk.thunder_chord.impact", 2, -9.5, 1.8, (s, v) => s.Chord(0, new[] { A1, A2, E3, A3, C4 + v * 2 }, 1.6, 0.8, 8000, 350, 0.6).Crack(0, 700, 12000, 0.05, 1.3).Crack(0.05, 300, 5000, 0.12, 0.6).Thump(0, 230, 34, 0.05, 0.3, 1.3, 2.8).Whoosh(0.05, 1.6, 420, 110, 0.6, 1.3, 0.12).Room(0.3, 0.85));
        // a call sign on the radio, four short and one long, over a reactor that keeps climbing
        Def("sfx.hawk.final_transmission.telegraph", 1, -12.5, 1.3, (s, v) => { double[] at = { 0, 0.14, 0.28, 0.42, 0.62 }; for (int i = 0; i < 5; i++) s.Tone(at[i], Hz(A5), Hz(A5), i == 4 ? 0.4 : 0.08, 9, 0.38, 2, 0.003); s.Charge(0, 1.3, A1, A2 + 12, 200, 6500, 0.75, 1.6).Charge(0.3, 1.0, E3, E5, 400, 7000, 0.35, 2.2, 22).Whoosh(0.1, 1.2, 200, 5500, 0.9, 1, 0.96).Tone(0, 41, 82, 1.29, 9, 0.4, 1, 0.6); });
        Def("sfx.hawk.final_transmission.impact", 2, -9, 1.9, (s, v) => s.Crack(0, 300, 10000, 0.08, 1.2).Thump(0, 280, 30 + v * 2, 0.06, 0.38, 1.5, 3.2).Zap(0, 6500, 110, 0.07, 0.7, 0.7).Chord(0, new[] { A1, A2, E3, A3, E4 }, 1.7, 0.8, 9000, 500, 0.8).Whoosh(0, 1.6, 2600, 700, 0.6, 0.9, 0.06).Room(0.3, 0.86));

        // ---- his hazards: short, light in the low end ----
        double[] bolt = { A4, C5, E5 }; // variations are chord notes: a stream of bolts plays an arpeggio by itself
        Def("sfx.hawk.bolt", 3, -16, 0.34, (s, v) => s.Pluck(0, bolt[v] + 12, 0.1, 0.8, 7000).Zap(0, 3500, Hz(bolt[v]), 0.02, 0.2, 0.4).Bell(0, bolt[v] + 12, 0.08, 0.25, 0.1).Crack(0, 2500, 9000, 0.004, 0.4));
        Def("sfx.hawk.beam", 1, -11.5, 1.9, (s, v) => { double a = 0, b = 0.3, c = 0.6; var lp = new Svf(); var bp = Biquad.BandPass(3200, 0.6); s.Gen(0, 1.88, x => { double e = Math.Min(1, x / 0.03) * Math.Pow(Clamp((1.88 - x) / 0.35, 0, 1), 1.3), w = 1 + 0.004 * Math.Sin(Tau * 9 * x); lp.P(Syn.Saw(ref a, 110 * w) + Syn.Saw(ref b, 165.3) * 0.7 + Syn.Saw(ref c, 220.9 * w) * 0.7, 2600 + 1100 * Math.Sin(Tau * 6 * x) - 700 * x, 1.4); return (Math.Tanh(lp.Low * 1.6) * 0.7 + bp.P(s.R.Bi()) * 0.8 * (0.7 + 0.3 * Math.Sin(Tau * 31 * x))) * e; }); s.Zap(0, 5000, 200, 0.05, 0.3, 0.5).Thump(0, 200, 48, 0.04, 0.14, 0.9).Tone(0, 55, 55, 1.8, 1.2, 0.4, 1, 0.02).Room(0.15); });
        Def("sfx.hawk.thunder", 2, -12.5, 1.1, (s, v) => { s.Crack(0, 1000, 12000, 0.02, 1.4).Thump(0, 210, 48, 0.03, 0.13, 1, 2.4).Buzz(0, 0.3, 110 + v * 20, 0.4, 1).Zap(0, 4500, 180, 0.03, 0.25, 0.4); for (int i = 0; i < 7; i++) s.Crack(0.02 + s.R.NextDouble() * 0.2, 1500, 10000, 0.008, 0.7); s.Whoosh(0.03, 1, 600, 140, 0.6, 0.9, 0.1).Room(0.2, 0.8); });
        Def("sfx.hawk.ripple", 2, -16, 0.5, (s, v) => { double p = 0; s.Gen(0, 0.46, x => { p += Tau * (520 + v * 60 - 500 * x) / SR; return Math.Sin(p + 2.2 * Math.Exp(-x / 0.1) * Math.Sin(p * 2)) * (0.55 + 0.45 * Math.Sin(Tau * 21 * x)) * Math.Min(1, x / 0.006) * Math.Exp(-x / 0.15) * 0.6; }); s.Whoosh(0, 0.42, 1500, 4500, 1.2, 0.7, 0.2).Thump(0, 150, 75, 0.015, 0.035, 0.45); });
        Def("sfx.hawk.strafe", 2, -13.5, 0.8, (s, v) => s.Whoosh(0, 0.8, 6500, 450 + v * 80, 0.9, 1.4, 0.4).Tone(0, 1480 + v * 110, 494, 0.78, 9, 0.22, 1, 0.3).Tone(0, 988, 330, 0.78, 9, 0.18, 1, 0.3).Thump(0.3, 110, 55, 0.04, 0.09, 0.6));
        Def("sfx.hawk.crash", 3, -12.5, 1.1, (s, v) =>
        { // 1 a glass pane, 2 a steel mast, 3 a neon tube dying
            var r = s.R; s.Thump(0, 190, 55, 0.02, v == 1 ? 0.12 : 0.05, v == 1 ? 1.1 : 0.7, 2.2).Crack(0, v == 1 ? 300 : 1200, 9000, 0.03, 1); if (v == 1) s.Metal(0, 370, 0.3, 0.9, 1.05).Metal(0.13, 540, 0.2, 0.5, 0.97).Metal(0.42, 460, 0.12, 0.3); if (v == 2) s.Buzz(0.02, 0.28, 120, 0.6, 1.5).Zap(0.02, 2600, 90, 0.12, 0.5, 0.45);
            for (int i = 0; i < (v == 0 ? 20 : 10); i++) { double t = 0.02 + Math.Pow(r.NextDouble(), 1.6) * 0.8, g = 0.55 * (1 - t); if (v == 1) s.Metal(t, 900 + r.NextDouble() * 1100, 0.06, g * 0.7); else s.Metal(t, 2600 + r.NextDouble() * 3200, 0.04 + 0.03 * r.NextDouble(), g).Crack(t, 4000, 12000, 0.006, g); }
            s.Room(0.15);
        });
        // the same three names the goat has; the shared audio code asks for them
        Def("sfx.hawk.act_change", 1, -9.5, 2.4, (s, v) => s.Charge(0, 0.42, A3, A5, 500, 8000, 0.6, 1.6, 26).Crack(0.4, 500, 10000, 0.08, 0.9).Thump(0.4, 240, 36, 0.05, 0.3, 1.2, 2.6).Chord(0.4, new[] { A1, A2, E3, A3, 59, E4 }, 1.9, 0.8, 9000, 350, 0.7).Bell(0.4, A5, 0.6, 0.3, 0.8).Bell(0.55, E6, 0.6, 0.25, 0.8).Room(0.35, 0.87));
        Def("sfx.hawk.defeat", 1, -12, 2.6, (s, v) => { double[] n = { A5, G5, E5, D5, C5, A4 }; for (int i = 0; i < 6; i++) s.Pluck(i * 0.1 + i * i * 0.012, n[i], 0.12, 0.6, 4500 - i * 550); s.Chord(0, new[] { A2, E3, A3, C4 }, 1.1, 0.5, 5000, 500, 0.5).Tone(0.9, 440, 27, 1.1, 0.8, 0.5, 1, 0.02).Buzz(0.95, 0.5, 58, 0.35, 1.2).Thump(1.75, 140, 36, 0.05, 0.22, 1.2, 2.5).Metal(1.78, 900, 0.2, 0.35).Room(0.35, 0.86); });
        Def("sfx.dialogue.hawk", 3, -22, 0.12, (s, v) => s.Add(Syn.Robot(s.R, new[] { A2 + 5, A2 + 3, A2 + 7 }[v], 0.07, 0.8)).Tone(0, Hz(A2 + 17), Hz(A2 + 17), 0.08, 0.05, 0.08, 1));

        // ---- Funky's remixes. The synth is stolen, the pocket is his: slap, clav and a swung ghost. In combo order the notes climb A3 C4 D4 E4 and land on A4. ----
        // 0: the blink. 0.1: the cut lands behind him
        Def("sfx.remix.hawk.laser_draw", 2, -14.5, 0.38, (s, v) => s.Zap(0, 700, 5200 + v * 400, 0.05, 0.12, 0.45).Whoosh(0, 0.14, 1500, 7500, 1.6, 1.6, 0.4).Funk(0.1, A3, 0.13, 0.55).Zap(0.1, 4800, Hz(A3), 0.02, 0.14, 0.4).Metal(0.1, 2300 + v * 180, 0.05, 0.3).Thump(0.1, 170, 68, 0.015, 0.03, 0.45));
        // 0 and 0.16: the cuts. 0.42: the X pops
        Def("sfx.remix.hawk.neon_cross", 2, -14, 0.66, (s, v) => s.Whoosh(0, 0.17, 1200 + v * 150, 5000, 1.5, 1.7, 0.25).Funk(0, C4, 0.07, 0.5).Whoosh(0.16, 0.17, 1700 + v * 150, 6200, 1.6, 1.7, 0.25).Funk(0.16, C4, 0.11, 0.6).Thump(0.16, 160, 66, 0.015, 0.03, 0.4)
            .Pluck(0.42, C5, 0.1, 0.55, 7000).Pluck(0.42, G5, 0.1, 0.4, 7000).Zap(0.42, 5500, 500, 0.02, 0.15, 0.4).Crack(0.42, 1800, 9000, 0.008, 0.7).Thump(0.42, 200, 70, 0.02, 0.03, 0.5));
        // 0, 0.16, 0.32: three ghosts, robot-tight, the last one answers
        Def("sfx.remix.hawk.afterimage_array", 2, -14, 0.64, (s, v) => { double[] n = { D4, D4, D4 + 12 }; for (int i = 0; i < 3; i++) s.Whoosh(i * 0.16, 0.14, 900 + i * 400 + v * 120, 4200 + i * 900, 1.5, 1.5, 0.25).Funk(i * 0.16, n[i], i == 2 ? 0.17 : 0.06, 0.5 + i * 0.05).Zap(i * 0.16, 2800 + i * 900, 400, 0.02, 0.1, 0.3).Crack(i * 0.16, 1200, 7500, 0.006, 0.5); s.Add(Ins.Clav(s.R, D4, 0.03, 0.8, true), 0.27, 0.6).Thump(0.32, 170, 64, 0.02, 0.035, 0.5); });
        // the corkscrew: six notes up, swung, then one that floats
        Def("sfx.remix.hawk.prism_spiral", 1, -15.5, 0.95, (s, v) => { double[] n = { E4, G4, A4, C5, D5, E5 }; for (int i = 0; i < 6; i++) { double t = i * 0.085 + (i % 2 == 1 ? 0.018 : 0); s.Pluck(t, n[i], 0.06, 0.55, 3500 + i * 700).Add(Ins.Clav(s.R, n[i], 0.05, 0.9, false), t, 0.45).Whoosh(t, 0.13, 1000 + i * 350, 4000 + i * 600, 1.6, 0.9, 0.3); } s.Funk(0, E4 - 12, 0.1, 0.45).Bell(0.53, E6, 0.2, 0.35, 0.2).Tone(0.53, Hz(E5), Hz(E5), 0.4, 0.14, 0.25, 1, 0.005, 0.012).Room(0.18); });
        // 0: the strum on the blade. 0.12: the beam
        Def("sfx.remix.hawk.final_transmission", 1, -11, 1.25, (s, v) => s.Add(Ins.Clav(s.R, E4, 0.05, 1, false), 0, 0.6).Add(Ins.Clav(s.R, G4, 0.05, 1, false), 0.06, 0.6).Funk(0.12, A4, 0.22, 0.45).Chord(0.12, new[] { A2, E3, A3, C4, E4, G4 }, 0.95, 0.6, 7500, 900, 0.4).Zap(0.12, 6000, 220, 0.05, 0.5, 0.45)
            .Crack(0.12, 500, 9000, 0.04, 0.9).Thump(0.12, 230, 44, 0.04, 0.13, 1, 2.4).Whoosh(0.12, 0.8, 3200, 900, 0.8, 1, 0.1).Room(0.2, 0.8));
        // out and in again, one closed envelope each way
        Def("sfx.remix.hawk.phase_shift", 1, -15.5, 0.36, (s, v) => s.Zap(0, 500, 4500, 0.05, 0.1, 0.5).Whoosh(0, 0.12, 900, 7500, 1.5, 1.4, 0.7).Zap(0.13, 5000, 600, 0.03, 0.16, 0.45).Whoosh(0.12, 0.16, 7000, 1400, 1.5, 1.2, 0.2).Pluck(0.13, A4, 0.08, 0.5, 5000).Add(Ins.Clav(s.R, E5, 0.06, 0.9, false), 0.16, 0.5).Thump(0.13, 160, 70, 0.012, 0.025, 0.4));

        // ---- Funky ----
        // two notes up over a low thump; nothing else in the game is this bright
        Def("sfx.player.critical", 1, -12, 0.8, (s, v) => s.Thump(0, 220, 48, 0.03, 0.09, 0.8, 2.2).Crack(0, 2500, 12000, 0.008, 0.6).Bell(0, E6, 0.12, 0.75, 0.25).Bell(0.075, A6, 0.35, 0.85, 0.35).Tone(0.075, Hz(A5), Hz(A5), 0.6, 0.18, 0.25).Whoosh(0.03, 0.4, 3000, 9000, 1.2, 0.35, 0.3).Room(0.2));
        // a relic: a slow bow of bells over a warm chord, and a clav wink at the end
        Def("sfx.player.relic", 1, -14, 2.2, (s, v) => { double[] n = { A4, C5, E5, G5, A5, E6 }; for (int i = 0; i < 6; i++) s.Bell(0.02 + i * 0.1, n[i], i == 5 ? 0.9 : 0.3, 0.42 + 0.04 * i, 0.6); foreach (double m in new[] { A2 + 12, C4, E4, 71 }) s.Add(Syn.Pad(s.R, m, 1.2, 0.8, 0.35, 2200, 0.3), 0, 0.35); s.Whoosh(0, 0.75, 700, 6500, 1.2, 0.35, 0.85).Thump(0.6, 150, 52, 0.03, 0.12, 0.6).Add(Ins.Clav(s.R, G5, 0.04, 0.8, false), 0.98, 0.4).Add(Ins.Clav(s.R, A5, 0.12, 0.9, false), 1.09, 0.45).Room(0.35, 0.86); });
        // the blow that spends the guard: anvil first, then the whole amplifier
        Def("sfx.player.iron_guard_release", 1, -8.5, 1.7, (s, v) => s.Metal(0, Hz(E5), 0.4, 1.3, 0.98).Metal(0.002, Hz(71), 0.45, 1, 1.03).Metal(0.004, 1750, 0.16, 0.6).Crack(0, 700, 11000, 0.025, 1.4).Thump(0, 270, 36, 0.05, 0.26, 1.5, 3).Guitar(0.01, 28, 1.5, 0.5, 0, 30).Guitar(0.014, 40, 1.5, 0.55, 0, 28).Guitar(0.02, 52, 1.3, 0.25, 0, 22, false).Crack(0.02, 200, 2500, 0.12, 0.5).Room(0.28, 0.84));

        // ---- rain on a roof (stereo, circular) ----
        All.Add(new Def("sfx.ambience.rain", -30, true, () => Amb(14, 1900, (s, side) =>
        {
            var hiss = new Svf(); var roof = new Svf(); double T = 14; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            Run(x, true, v => { double t = (k++ % x.Length) / (double)SR, w = 0.8 + 0.2 * Math.Sin(Tau * t * 2 / T + side * 1.4) * Math.Sin(Tau * t * 3 / T + 0.6); hiss.P(v, 2500 + 400 * Math.Sin(Tau * t / T + side), 0.6); roof.P(v, 480, 0.7); return hiss.Band * 0.2 * w + roof.Band * 0.24; });
            for (int i = 0; i < 700; i++) s.Crack(n.NextDouble() * T, 2200, 9000, 0.0012 + n.NextDouble() * 0.003, 0.02 + 0.12 * Math.Pow(n.NextDouble(), 3));
            // drops off a ledge, each a tiny rising blip
            for (int i = 0; i < 34; i++) { double f = 900 + n.NextDouble() * 1100; s.Tone(n.NextDouble() * T, f, f * 1.35, 0.03 + n.NextDouble() * 0.02, 0.02, 0.05 + n.NextDouble() * 0.06, 0, 0.002); }
            s.Room(0.25, 0.8);
        })));
    }
}

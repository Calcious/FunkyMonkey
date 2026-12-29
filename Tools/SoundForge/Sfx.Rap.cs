using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// MC Bamboo, Funky's remixes of him, the parry, the answered word, the train and the empty station. In G minor like his music. Telegraphs last exactly as long as the attack's telegraph, and each is an
/// object from his world: a tapped microphone, a breath, a bending pole, a calm chord, a chirping record, feedback, a whirl on cardboard, a rattling can, a train's horn, groaning plaster, a count-in.
/// Boss impact files start with the blow: play them once per hit window (attacks without one: when the attack starts). Remix files start with the move and carry every hit at the times of the spec.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>The break, one drum at a time: boom and bap.</summary>
        public S Drum(double t, double g) => Add(Bap.Kick(R, 1), t, g);
        public S Snap(double t, double g, double room = 0.6, double tail = 0.08) => Add(Bap.Snare(R, 1), t, g).Add(Bap.Room(R, 1, tail), t, g * room);
        public S Contra(double t, double midi, double dur, double g, double slide = 0, double fall = 0) => Add(Bap.Upright(R, midi, dur, 0.95, slide, fall), t, g);
        /// <summary>A stab off a record. kind as in <see cref="Bap.Chop"/>.</summary>
        public S Stab(double t, double dur, double g, char kind, params double[] midi) => Add(Bap.Chop(R, midi, dur, 0.95, kind), t, g);
        public S Rub(double t, double g, double midi, params (double, double)[] strokes) => Add(Bap.Scratch(R, midi, strokes), t, g);
        public S Can(double t, double g, double f = 2100) => Metal(t, f, 0.012, g).Crack(t, 1500, 7000, 0.004, g * 0.6);
        public S Jet(double t, double dur, double g) => Add(Bap.Spray(R, dur, 1), t, g);
        /// <summary>Bamboo: a hollow knock with the tube ringing under it.</summary>
        public S Cane(double t, double f, double g, double dec = 0.035) => Add(Ins.Block(f, 1, dec), t, g * 0.8).Tone(t, f * 0.5, f * 0.49, dec * 5, dec * 1.3, g * 0.5, 1).Crack(t, 1200, 6000, 0.003, g * 0.4);
        public S Plucked(double t, double midi, double dur, double g) => Add(Ins.Koto(R, midi, dur, 0.95, false), t, g);
        /// <summary>Microphone feedback that finds its pitch.</summary>
        public S Squeal(double t, double midi, double dur, double g, double from = 0) => Add(Gru.Howl(R, midi, dur * 0.9, 1, dur * 0.6, dur * 0.1, 0.3, from, dur * 0.5), t, g);
        /// <summary>An air horn chord of a train, reeds a little apart.</summary>
        public S Whistle(double t, double dur, double g, double bend = 1)
        {
            double[] n = { 62, 67, 70, 76 }; var ph = n.Select(_ => R.NextDouble()).ToArray(); var a = new Svf(); var air = Biquad.BandPass(1700, 0.6); double sec = dur;
            return Gen(t, dur, x => { double e = Math.Min(1, x / 0.05) * Math.Min(1, (sec - x) / 0.07), o = 0; for (int i = 0; i < 4; i++) o += Syn.Saw(ref ph[i], Hz(n[i]) * (1 + (i - 1.5) * 0.002) * (1 - 0.05 * Math.Exp(-x / 0.03)) * Math.Pow(bend, x / sec)); a.P(o * 0.3 + air.P(R.Bi()) * 0.25, 1500 + 1700 * e, 0.9); return Math.Tanh(a.Low * 1.6) * e * g; });
        }
        /// <summary>Iron and wind going past: low roar with rail joints in it. peak = when it is closest, 0..1.</summary>
        public S Pass(double t, double dur, double g, double gap, double peak = 0.3)
        {
            var a = new Svf(); var b = new Svf(); Gen(t, dur, x => { double u = x / dur, e = u < peak ? 0.35 + 0.65 * u / peak : Math.Pow(1 - (u - peak) / (1 - peak), 1.2), n = R.Bi(); a.P(n, 150 + 90 * e, 1); b.P(n, 900 + 700 * e, 0.7); return Math.Tanh((a.Band * 2.4 + b.Band * 0.9) * (0.8 + 0.2 * Math.Sin(Tau * 23 * x))) * e * g; });
            for (double at = 0.02; at < dur - 0.1; at += gap) { double u = at / dur, e = u < peak ? 0.4 + 0.6 * u / peak : 1 - (u - peak) / (1 - peak); Add(Bap.Rail(R, 1, 0.8), t + at, g * e).Add(Bap.Rail(R, 0.8, 0.95), t + at + 0.055, g * e).Thump(t + at, 130, 62, 0.02, 0.04, g * e * 0.8); } return this;
        }
        public S Rubble(double t, double dur, int n, double g) { for (int i = 0; i < n; i++) { double u = Math.Pow(R.NextDouble(), 1.6), w = g * (1 - 0.8 * u); Thump(t + u * dur, 260 + 200 * R.NextDouble(), 120, 0.01, 0.02, w * 0.6).Crack(t + u * dur, 500, 4500, 0.004 + 0.012 * R.NextDouble(), w); } return this; }
    }

    static void Bamboo()
    {
        int seed = 4000;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D(id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x; }); }
        const double G1 = 31, Eb2 = 39, G2 = 43, D3 = 50, G3 = 55, Bb3 = 58, D4 = 62, Eb4 = 63, F4 = 65, G4 = 67, A4 = 69, Bb4 = 70, C5 = 72, D5 = 74, F5 = 77, G5 = 79, Bb5 = 82, D6 = 86, G6 = 91, D7 = 98, G7 = 103;

        // ---- telegraph and impact, attack by attack ----
        // tap, tap: is this thing on? The feedback says yes
        Def("sfx.rap.mic_check.telegraph", 1, -13.5, 0.65, (s, v) => { for (int i = 0; i < 2; i++) s.Thump(0.02 + i * 0.17, 420, 170, 0.012, 0.028, 0.9, 3).Crack(0.02 + i * 0.17, 300, 3500, 0.014, 1.2); s.Squeal(0.3, D6, 0.35, 0.75, G5).Whoosh(0.3, 0.35, 500, 1900, 1.1, 0.6, 0.9); });
        Def("sfx.rap.mic_check.impact", 2, -11.5, 0.5, (s, v) => s.Whoosh(0, 0.24, 700 + v * 200, 3800, 1.2, 1.3, 0.2).Drum(0, 0.7).Cane(0, 520 + v * 90, 0.8).Snap(0, 0.3).Metal(0, 1300 + v * 160, 0.07, 0.35));
        // he fills his lungs, and three ticks off the beat count the words
        Def("sfx.rap.spit_bars.telegraph", 1, -14, 0.6, (s, v) => { s.Whoosh(0, 0.42, 700, 2300, 1.6, 1.5, 0.85).Whoosh(0, 0.42, 2600, 4200, 1.2, 0.6, 0.9); double[] at = { 0.06, 0.24, 0.42 }; for (int i = 0; i < 3; i++) s.Crack(at[i], 4500, 12000, 0.018, 1.1).Cane(at[i], 780 + 90 * i, 0.35, 0.02); s.Voice(0.47, 0.12, 130, 105, 560, 520, 0.7, 0.12); });
        // three words, off the beat: 0.105, 0.555 and 0.795 after the attack starts
        Def("sfx.rap.spit_bars.impact", 2, -13, 1.2, (s, v) => { double[] at = { 0.105, 0.555, 0.795 }, f = { 128, 150, 118 }; for (int i = 0; i < 3; i++) s.Voice(at[i], 0.17, f[(i + v) % 3], f[(i + v) % 3] * 0.8, i == 1 ? 700 : 520, i == 1 ? 480 : 680, 0.95, 0.15).Drum(at[i], 0.45).Crack(at[i], 1800, 9000, 0.014, 0.4); });
        // the pole bends, knot by knot, and lets go upwards
        Def("sfx.rap.bar_breaker.telegraph", 1, -13.5, 0.8, (s, v) => { for (int i = 0; i < 7; i++) s.Cane(0.56 * Math.Pow(i / 6.0, 0.8), 300 * Math.Pow(1.19, i), 0.55 + 0.06 * i, 0.022); s.Creak(0, 0.58, 18, 60, 420, 0.5).Contra(0, G1 + 12, 0.55, 0.5, -5).Whoosh(0.5, 0.3, 500, 4200, 1.2, 1.4, 0.5).Tone(0.56, Hz(G3), Hz(G5), 0.22, 0.2, 0.35, 1, 0.01); });
        Def("sfx.rap.bar_breaker.impact", 2, -9.5, 1.0, (s, v) => s.Drum(0, 1.1).Boom(0, 0.45, 0.6, 19).Snap(0, 0.6, 1, 0.13).Cane(0, 330 + v * 60, 0.8, 0.05).Metal(0, 980 + v * 120, 0.12, 0.4).Rubble(0.04, 0.55, 10, 0.45).Room(0.15, 0.76));
        // the friendliest warning in the game: two soft chords going down, and a hum
        Def("sfx.rap.flow_state.telegraph", 1, -17, 0.5, (s, v) => { foreach (double m in new[] { Bb3, D4, F4, A4 }) s.Add(Ins.EPiano(m + 5, 0.16, 0.5), 0, 0.35).Add(Ins.EPiano(m, 0.3, 0.55), 0.2, 0.4); s.Voice(0.18, 0.3, 98, 92, 380, 340, 0.4, 0.03); });
        Def("sfx.rap.flow_state.impact", 1, -18, 1.7, (s, v) => { for (int i = 0; i < 4; i++) { s.Drum(i * 0.4, 0.35).Crack(i * 0.4 + 0.2, 4500, 9000, 0.012, 0.2); foreach (double m in i % 2 == 0 ? new[] { Bb3, D4, F4 } : new[] { 57, 60, Eb4 }) s.Add(Ins.EPiano(m, 0.32, 0.45), i * 0.4, 0.3 - 0.04 * i); } s.Voice(0.1, 0.5, 96, 90, 360, 340, 0.25, 0.03).Voice(0.9, 0.6, 92, 80, 360, 320, 0.2, 0.04); });
        // the same chords turned round and climbing: he heard you
        Def("sfx.rap.flow_answer.telegraph", 1, -12.5, 0.5, (s, v) => { double[] n = { F4, A4, D5, G5 }; for (int i = 0; i < 4; i++) s.Add(Ins.EPiano(n[i], 0.12, 0.9), i * 0.07, 0.5).Plucked(i * 0.07, n[i] + 12, 0.1, 0.35); foreach (double m in new[] { G3, D4, G4 }) s.Add(Dub.Reverse(Ins.Brass(s.R, m, 0.36, 0.9, true, false)), 0.02, 0.35); s.Whoosh(0.1, 0.4, 400, 3200, 1.1, 1.2, 0.95); });
        Def("sfx.rap.flow_answer.impact", 2, -9.5, 0.9, (s, v) => s.Whoosh(0, 0.4, 420, 3400 + v * 300, 1, 1.8, 0.18).Drum(0, 1).Snap(0, 0.7, 1, 0.12).Stab(0.01, 0.26, 0.6, 'h', G3, Bb3, D4, G4 + v * 3).Cane(0, 420, 0.5).Room(0.14, 0.76));
        // chirp, chirp, chirp-chirp, and the record is let go
        Def("sfx.rap.scratch.telegraph", 1, -12.5, 0.7, (s, v) => s.Rub(0, 1, D4, (0.075, 1.8), (0.075, -2), (0.04, 0), (0.075, 1.8), (0.075, -2), (0.04, 0), (0.045, 2.4), (0.045, -2.6), (0.045, 2.4), (0.045, -2.6), (0.14, 2.2)));
        Def("sfx.rap.scratch.impact", 2, -13, 0.8, (s, v) => s.Rub(0, 0.9, D4 + v * 3, (0.11, 2.4), (0.09, -1.6)).Drum(0, 0.6).Whoosh(0.05, 0.7, 380, 750, 1, 0.8, 0.25).Tone(0.1, 74, 88, 0.65, 0.4, 0.4, 1, 0.05, 0.03));
        // the lamps clunk off, one long note of feedback bends down as the microphone leaves his hand
        Def("sfx.rap.mic_drop.telegraph", 1, -12.5, 1.2, (s, v) => { s.Thump(0, 160, 55, 0.02, 0.07, 1).Crack(0, 600, 5000, 0.02, 0.8).Metal(0, 620, 0.1, 0.4).Squeal(0.12, G5, 0.68, 0.4, D6); s.Tone(0.72, Hz(G5), Hz(D4), 0.42, 9, 0.35, 1, 0.02).Whoosh(0.55, 0.65, 3800, 420, 1, 1, 0.9).Contra(0.12, G1 + 12, 0.9, 0.45, 0, 7); });
        Def("sfx.rap.mic_drop.impact", 2, -9.5, 1.5, (s, v) => s.Thump(0, 420, 110, 0.02, 0.06, 1, 4).Drum(0, 0.7).Snap(0, 0.6, 1.4, 0.2).Boom(0, 0.9, 0.8, 24).Crack(0, 250, 5000, 0.05, 1.3).Squeal(0.05, G5 + v * 3, 0.5, 0.4).Thump(0.24, 200, 85, 0.015, 0.04, 0.5).Thump(0.38, 190, 85, 0.015, 0.03, 0.25).Room(0.28, 0.84));
        // cardboard under a turning shoulder, each turn quicker
        Def("sfx.rap.headspin.telegraph", 1, -13.5, 0.7, (s, v) => { double p = 0; var a = new Svf(); s.Gen(0, 0.69, x => { double u = x / 0.69; p += (4 + 15 * u * u) / SR; double e = Math.Pow(0.5 - 0.5 * Math.Cos(Tau * p), 2); a.P(s.R.Bi(), 700 + 1500 * u + 700 * e, 1.3); return a.Band * (0.25 + e) * (0.4 + 0.8 * u); }); s.Tone(0, Hz(G3), Hz(G4), 0.69, 9, 0.2, 1, 0.05, 0.03); });
        // one long whirl for the whole ride across the ring, slowing at the end
        Def("sfx.rap.headspin.impact", 2, -12.5, 1.7, (s, v) => { double p = 0, q = 0; var a = new Svf(); s.Drum(0, 0.7).Snap(0, 0.3).Gen(0, 1.66, x => { double u = x / 1.66, k = u < 0.75 ? 1 : 1 - 1.8 * (u - 0.75); p += (11.5 + v) * k / SR; double e = Math.Pow(0.5 + 0.5 * Math.Cos(Tau * p), 2); q += Tau * (95 + 30 * e) / SR; a.P(s.R.Bi(), 600 + 1700 * e * k, 1.1); return (a.Band * (0.3 + 1.2 * e) + Math.Sin(q) * 0.45 * (0.4 + 0.6 * e)) * Math.Min(1, (1 - u) * 5); }); });
        // clack-clack-clack goes the ball in the can, then the cap hisses once
        Def("sfx.rap.tag_wall.telegraph", 1, -14, 0.7, (s, v) => { double[] at = { 0, 0.085, 0.17, 0.255, 0.34, 0.425 }; for (int i = 0; i < 6; i++) s.Can(at[i], i % 2 == 0 ? 1 : 0.7, i % 2 == 0 ? 2050 : 2500); s.Jet(0.52, 0.18, 0.9); });
        Def("sfx.rap.tag_wall.impact", 2, -15, 1.3, (s, v) => { double[] at = { 0, 0.4, 0.8 }; for (int i = 0; i < 3; i++) s.Jet(at[i], 0.13, 0.9).Jet(at[i] + 0.15, 0.17, 1).Whoosh(at[i], 0.32, 1400 + 250 * v, 2600, 1.4, 0.5, 0.5).Can(at[i] + 0.33, 0.4); });
        // the horn everybody runs from: short, then long
        Def("sfx.rap.last_train.telegraph", 1, -11.5, 1.0, (s, v) => { s.Whistle(0, 0.24, 0.9).Whistle(0.32, 0.67, 1); for (int i = 0; i < 8; i++) s.Add(Bap.Rail(s.R, 1, 0.8), 0.3 + 0.62 * Math.Pow(i / 8.0, 0.8), 0.12 + 0.05 * i); s.Whoosh(0.3, 0.7, 120, 420, 0.8, 1.2, 0.97); });
        Def("sfx.rap.last_train.impact", 2, -9.5, 1.3, (s, v) => s.Drum(0, 1).Boom(0, 0.5, 0.6, 12).Whistle(0, 0.55, 0.5, 0.86).Crack(0, 300, 6000, 0.04, 0.8).Pass(0, 1.28, 0.9, 0.17 + 0.02 * v, 0.12));
        // plaster groans, paint drips, something very large leans on the wall
        Def("sfx.rap.mural_fist.telegraph", 1, -12.5, 0.9, (s, v) => { s.Creak(0, 0.85, 14, 46, 210, 0.7).Voice(0.05, 0.8, 62, 88, 300, 520, 0.7, 0.3).Tone(0, 48, 98, 0.88, 9, 0.5, 1, 0.1); for (int i = 0; i < 9; i++) s.Crack(0.85 * Math.Sqrt(s.R.NextDouble()), 900, 6000, 0.006, 0.5); double[] d = { 0.1, 0.37, 0.58 }; for (int i = 0; i < 3; i++) s.Tone(d[i], 620, 1250, 0.05, 0.03, 0.4, 0, 0.004); });
        Def("sfx.rap.mural_fist.impact", 2, -10, 0.8, (s, v) => s.Whoosh(0, 0.4, 260, 1700 + 200 * v, 0.9, 1.6, 0.25).Drum(0, 0.9).Snap(0, 0.4).Crack(0, 300, 3500, 0.05, 0.8).Rubble(0.03, 0.4, 7, 0.4).Jet(0.02, 0.2, 0.3));
        // boom. bap. boom-boom, bap: the horns rise behind the count, and the last tenth is empty
        Def("sfx.rap.final_verse.telegraph", 1, -11.5, 1.3, (s, v) =>
        {
            s.Drum(0, 0.9).Snap(0.3, 0.6).Drum(0.6, 0.9).Drum(0.75, 0.9).Snap(0.9, 0.8); double[] n = { G3, D4, G4, Bb4 }; for (int i = 0; i < 4; i++) { double at = i * 0.3; s.Add(Ins.Brass(s.R, n[i], 1.12 - at, 0.7 + 0.08 * i), at, 0.35).Add(Ins.Pad(s.R, n[i] + 12, 1.12 - at, 0.8, 0.2, 3200), at, 0.4).Plucked(at, n[i] + 12, 0.3, 0.45); }
            s.Whoosh(0.2, 0.98, 400, 5200, 1.1, 1.1, 0.97); int cut = (int)(1.2 * SR), fade = 320; for (int i = cut - fade; i < s.X.Length; i++) s.X[i] *= Math.Max(0, (cut - i) / (float)fade);
        });
        Def("sfx.rap.final_verse.impact", 3, -8.5, 1.3, (s, v) => s.Drum(0, 1.2).Boom(0, 0.6, 0.8, 24).Snap(0, 0.8, 1.2, 0.16).Stab(0, 0.42, 0.75, 'a', G3, new[] { Bb3, D4, Bb3 }[v], new[] { D4, G4, F4 }[v], new[] { G4, Bb4, A4 }[v]).Plucked(0, new[] { G5, Bb5, D6 }[v], 0.4, 0.45).Crack(0, 300, 9000, 0.04, 0.8).Room(0.2, 0.8));

        // ---- hazards ----
        Def("sfx.rap.word", 3, -13.5, 0.38, (s, v) => s.Voice(0, 0.2, new[] { 132, 112, 150 }[v], new[] { 98, 104, 110 }[v], new[] { 460, 620, 700 }[v], new[] { 620, 420, 480 }[v], 1, 0.14).Thump(0, 200, 90, 0.015, 0.04, 0.6).Crack(0, 1800, 8000, 0.01, 0.45).Whoosh(0.02, 0.34, 500, 1300, 1.1, 0.6, 0.3));
        Def("sfx.rap.wave", 2, -14, 0.65, (s, v) => s.Drum(0, 0.6).Contra(0, G1 + 12 + v * 3, 0.5, 0.9).Tone(0, 186 + 18 * v, 150, 0.5, 0.2, 0.35, 2, 0.004, 0.04).Tone(0, 62 + v * 6, 50, 0.6, 0.28, 0.8, 1, 0.004, 0.04).Whoosh(0, 0.6, 260, 700, 0.9, 1, 0.2).Rubble(0.05, 0.45, 8, 0.9));
        Def("sfx.rap.vinyl", 2, -15.5, 0.6, (s, v) => { s.Rub(0, 0.55, G3 + v * 3, (0.12, 1.7)); double p = 0; var a = new Svf(); s.Gen(0.05, 0.54, x => { p += 9 / (double)SR; a.P(s.R.Bi(), 520 + 160 * Math.Sin(Tau * p), 1.2); return (a.Band * 0.8 + 0.35 * Math.Sin(Tau * 92 * x)) * (0.6 + 0.4 * Math.Cos(Tau * p)) * Math.Pow(1 - x / 0.54, 0.7); }); for (int i = 0; i < 9; i++) s.Crack(0.05 + 0.5 * s.R.NextDouble(), 2000, 9000, 0.002, 0.35); });
        // caught, dragged back, and pushed the other way
        Def("sfx.rap.scratchback", 2, -12, 0.42, (s, v) => s.Rub(0, 1, D4 + v * 2, (0.06, 1.5), (0.13, -3), (0.05, 2.6), (0.05, -2.6), (0.11, 2.2)).Thump(0.06, 170, 80, 0.015, 0.035, 0.5));
        Def("sfx.rap.ring", 3, -12.5, 0.55, (s, v) => s.Thump(0, 260 + 40 * v, 75, 0.02, 0.06, 0.9, 2).Crack(0, 700, 7000, 0.022, 0.9).Whoosh(0, 0.4, 3600, 700, 0.8, 1.2, 0.06).Jet(0.02, 0.16, 0.4).Stab(0, 0.09, 0.35, 'p', new[] { G4, Bb4, D5 }[v], new[] { D5, F5, G5 }[v]));
        Def("sfx.rap.pillar", 3, -10, 0.95, (s, v) => s.Drum(0, 1.1).Boom(0, 0.4, 0.6, 14 + v * 2).Crack(0, 220, 3800, 0.06, 1).Snap(0, 0.35, 1).Rubble(0.04, 0.6, 14, 0.6).Tone(0.05, 420, 180, 0.2, 0.09, 0.3, 1, 0.01).Room(0.14));
        Def("sfx.rap.lane", 1, -9.5, 1.7, (s, v) => s.Whistle(0.02, 0.75, 0.32, 0.84).Pass(0, 1.68, 1, 0.16, 0.22).Thump(0, 110, 48, 0.05, 0.12, 0.8));
        // the signal goes by overhead or at the shins: wind, and a clank as it is gone
        Def("sfx.rap.signal", 2, -12.5, 0.5, (s, v) => s.Whoosh(0, 0.36, 2600, 520 + v * 90, 1.2, 1.7, 0.18).Metal(0.02, 740 + v * 130, 0.07, 0.8).Thump(0, 180, 80, 0.02, 0.05, 0.7).Add(Bap.Rail(s.R, 1), 0.09, 0.5));
        // ding-dong, ding-dong. E and B, two notes his G minor does not have, so the music never hides them
        Def("sfx.rap.signal_warn", 1, -10, 0.86, (s, v) => { for (int i = 0; i < 4; i++) { double f = Hz(i % 2 == 0 ? 88 : 83), at = i * 0.2; s.Metal(at, f, 0.09, 0.7, 0.99).Tone(at, f, f, 0.24, 0.1, 0.9, 1, 0.001).Tone(at, f * 2.01, f * 2.01, 0.15, 0.05, 0.3, 0, 0.001).Crack(at, 3000, 12000, 0.004, 0.6); } });
        // he swallows a blow: a hand on a big soft drum, and a chuckle
        Def("sfx.rap.guard", 2, -14.5, 0.5, (s, v) => s.Thump(0, 170, 88, 0.03, 0.07, 0.7, 2.4).Whoosh(0, 0.2, 700, 260, 0.8, 0.7, 0.1).Cane(0, 520, 0.8).Voice(0.1, 0.1, 104 + v * 6, 92, 620, 520, 0.7, 0.05).Voice(0.23, 0.12, 98 + v * 6, 82, 620, 480, 0.6, 0.05).Add(Ins.EPiano(D5 + v * 3, 0.2, 0.4), 0.02, 0.5));
        Def("sfx.rap.crash", 3, -12, 1.15, (s, v) =>
        { // 1 a train car folding, 2 tiles and concrete, 3 glass and lamps
            s.Thump(0, 190, 50, 0.03, v == 2 ? 0.06 : 0.12, 1, 2.2).Crack(0, v == 0 ? 250 : 700, v == 1 ? 4500 : 9000, 0.045, 1); if (v == 0) { s.Metal(0, 310, 0.3, 0.7, 0.9).Metal(0.12, 420, 0.22, 0.45).Creak(0.15, 0.6, 50, 18, 520, 0.5); for (int i = 0; i < 6; i++) s.Metal(0.1 + 0.7 * s.R.NextDouble(), 600 + 900 * s.R.NextDouble(), 0.05, 0.3); }
            if (v == 1) s.Rubble(0.02, 0.85, 24, 0.9); if (v == 2) s.Shatter(0, 0.75, 24, 0.9).Rubble(0.1, 0.6, 6, 0.4); s.Room(0.17);
        });
        // the record is stopped by hand; a quarter second of nothing; the next one drops
        Def("sfx.rap.act_change", 1, -9, 2.5, (s, v) => s.Rub(0, 0.8, D4, (0.07, 2), (0.09, -2.4), (0.07, 2.2)).Halt(0.22, G3, 0.34, 0.8).Halt(0.22, D3, 0.34, 0.6).Drum(0.8, 1.2).Boom(0.8, 1.2, 1.2, 28).Snap(0.8, 0.8, 1.2, 0.18).Stab(0.8, 0.5, 0.8, 'a', G3, Bb3, D4, G4).Crack(0.8, 300, 9000, 0.06, 0.9).Drum(1.18, 0.7).Drum(1.52, 0.7).Snap(1.72, 0.7, 1.2, 0.16).Stab(1.72, 0.3, 0.6, 'h', G3, D4, F4, Bb4).Room(0.2, 0.82));
        // he sits down, laughs, and somewhere a koto plays the end of the tune
        Def("sfx.rap.defeat", 1, -12, 3.2, (s, v) => { s.Rub(0, 0.6, D4, (0.1, -2.2)).Halt(0.08, G2, 0.8, 0.8).Halt(0.08, D4, 0.8, 0.5).Drum(0.55, 1).Boom(0.55, 0.5, 0.7, 9).Rubble(0.58, 0.4, 6, 0.3); for (int i = 0; i < 4; i++) s.Voice(1.05 + i * 0.16, 0.12, 118 - 7 * i, 92 - 5 * i, 560, 420, 0.5 - 0.07 * i, 0.08); double[] n = { D5, Bb4, A4, G4 }, at = { 1.75, 1.97, 2.12, 2.3 }; for (int i = 0; i < 4; i++) s.Plucked(at[i], n[i], 0.6, 0.6); foreach (double m in new[] { G3, Bb3, D4 }) s.Add(Ins.EPiano(m, 0.7, 0.45), 2.3, 0.25); s.Room(0.25, 0.84); });
        // low, slow and round, nearly a hum
        Def("sfx.dialogue.rap", 3, -22, 0.13, (s, v) => s.Voice(0, 0.12, new[] { 112.0, 98, 124 }[v], new[] { 98.0, 106, 104 }[v], 480, 640, 0.9, 0.06).Thump(0, 140, 100, 0.01, 0.02, 0.15));

        // ---- Funky's remixes. Files start when the move starts and hold every hit at the times of the spec. The clavinet and the pops are his, the record is stolen. ----
        // 0.14 it is out there, 0.32 it is back
        Def("sfx.remix.rap.mic_check", 2, -12.5, 0.62, (s, v) => s.Whoosh(0, 0.22, 800, 4800, 1.4, 1.2, 0.6).Metal(0.14, 1500 + v * 150, 0.05, 0.6).Drum(0.14, 0.6).Clavi(0.14, G4, 0.07, 0.8).Thump(0.14, 230, 110, 0.012, 0.025, 0.6).Whoosh(0.17, 0.2, 4600, 900, 1.4, 1.1, 0.75).Tone(0.17, Hz(D5), Hz(G5), 0.15, 9, 0.13, 1, 0.02).Snap(0.32, 0.7).Clavi(0.32, D5, 0.1, 0.8).Pop(0.32, G2, 0.14, 0.7));
        // untouchable to 0.26 (one sleepy chord), 0.28 palm, 0.42 the turning cut
        Def("sfx.remix.rap.flow_state", 2, -13, 0.72, (s, v) => { foreach (double m in new[] { Bb3, D4, F4, A4 }) s.Add(Ins.EPiano(m, 0.2, 0.5), 0, 0.22); s.Whoosh(0, 0.26, 1300, 420, 1, 0.7, 0.4).Drum(0.28, 0.9).Cane(0.28, 460, 0.6).Pop(0.28, G2, 0.1, 0.5).Whoosh(0.4, 0.2, 1000 + 150 * v, 5600, 1.3, 1.3, 0.2).Snap(0.42, 0.55).Clavi(0.42, G4 + v * 3, 0.1, 0.9).Clavi(0.42, D5 + v * 3, 0.1, 0.6); });
        // plant, over the top, and 0.48 from the other side
        Def("sfx.remix.rap.bar_breaker", 2, -11.5, 0.9, (s, v) => { s.Cane(0.02, 340, 0.7); for (int i = 1; i < 5; i++) s.Cane(0.02 + i * 0.06, 340 * Math.Pow(1.22, i), 0.3, 0.02); s.Contra(0.02, G2, 0.38, 0.4, -7).Whoosh(0.06, 0.38, 500, 3600, 1.1, 1, 0.5).Drum(0.48, 1).Snap(0.48, 0.8, 0.9, 0.11).Stab(0.48, 0.18, 0.5, 'h', G3, D4, F4 + v * 2, Bb4).Clavi(0.48, G4, 0.12, 0.7).Boom(0.48, 0.24, 0.5, 14); });
        // windmill: one low whirl, five passes of the blade climbing a scale
        Def("sfx.remix.rap.freestyle", 1, -12.5, 0.95, (s, v) => { double[] at = { 0.10, 0.24, 0.38, 0.52, 0.68 }, n = { G4, Bb4, C5, D5, G5 }; for (int i = 0; i < 5; i++) s.Whoosh(at[i] - 0.03, 0.15, 900 + 150 * i, 4200 + 300 * i, 1.4, 1.1, 0.25).Clavi(at[i], n[i], i == 4 ? 0.14 : 0.06, 0.75).Crack(at[i], 1200, 7000, 0.006, 0.5).Drum(at[i], i % 2 == 0 ? 0.6 : 0.25); s.Snap(0.68, 0.6).Rub(0.0, 0.2, D4, (0.1, 1.2), (0.14, -1.2), (0.14, 1.3), (0.14, -1.4), (0.14, 1.5)); });
        // toprock: three wide steps, boom, bap, and a pop
        Def("sfx.remix.rap.freestyle_2", 1, -12.5, 0.95, (s, v) => { double[] at = { 0.14, 0.40, 0.66 }, n = { D5, Bb4, G4 }; for (int i = 0; i < 3; i++) s.Whoosh(at[i] - 0.05, 0.26, i == 1 ? 3800 : 600, i == 1 ? 700 : 4200, 1.2, 1.4, 0.25).Clavi(at[i], n[i], 0.1, 0.8).Clavi(at[i], n[i] - 12, 0.1, 0.5).Crack(at[i] - 0.09, 900, 3500, 0.012, 0.35); s.Drum(0.14, 0.9).Snap(0.40, 0.75).Drum(0.66, 0.9).Pop(0.66, G2, 0.16, 0.7).Stab(0.66, 0.1, 0.35, 'h', G3, D4, Bb4); });
        // airflare: a spring, three cuts further up each time, and he lands in a freeze with the record stopped under him
        Def("sfx.remix.rap.freestyle_3", 1, -12, 0.95, (s, v) => { double[] at = { 0.12, 0.32, 0.50 }, n = { G4, D5, G5 }; s.Thump(0, 180, 90, 0.015, 0.03, 0.5); for (int i = 0; i < 3; i++) s.Whoosh(at[i] - 0.04, 0.18, 1400 + 500 * i, 5200 + 500 * i, 1.6, 1.2, 0.25).Clavi(at[i], n[i], 0.08, 0.8).Plucked(at[i], n[i] + 12, 0.1, 0.35).Crack(at[i], 1500, 8000, 0.006, 0.5); s.Rub(0.6, 0.5, D4, (0.05, 2), (0.05, -2.4)).Drum(0.70, 1.1).Snap(0.70, 0.6, 1, 0.1).Crack(0.70, 400, 5000, 0.03, 0.5).Pop(0.70, G2, 0.12, 0.5); });
        // silence. He lets go: 0.42, 0.58, 0.76, each boom wider than the last
        Def("sfx.remix.rap.final_verse", 1, -8.5, 1.35, (s, v) => { double[] at = { 0.42, 0.58, 0.76 }; s.Squeal(0.3, D6, 0.11, 0.08); for (int i = 0; i < 3; i++) s.Drum(at[i], 0.8 + 0.2 * i).Boom(at[i], 0.13 + 0.17 * i, 0.55 + 0.2 * i, 14 + 7 * i).Snap(at[i], 0.25 + 0.2 * i, 0.8, 0.06 + 0.04 * i).Crack(at[i], 300, 5000 + 2000 * i, 0.02 + 0.012 * i, 0.5 + 0.2 * i); s.Stab(0.76, 0.34, 1.1, 'a', G3, D4, F4, Bb4).Clavi(0.76, G4, 0.14, 0.5).Whoosh(1.08, 0.16, 1500, 4500, 1.6, 0.35, 0.6).Metal(1.22, 2700, 0.04, 0.25); });
        // the flick alone is small: a good parry must make the noise, not the button
        Def("sfx.remix.rap.parry", 2, -17.5, 0.26, (s, v) => s.Whoosh(0, 0.13, 2200 + v * 250, 6200, 1.9, 1.1, 0.25).Metal(0.015, 3300 + v * 200, 0.035, 0.3).Clavi(0, D5, 0.04, 0.35));
        // a blade that stops a mountain: steel in open fifths on G, up where nothing else in his music lives, and it is allowed to ring
        Def("sfx.remix.rap.parry_hit", 1, -5.5, 1.25, (s, v) => s.Crack(0, 2000, 13000, 0.01, 0.7).Metal(0, Hz(G6), 0.3, 1, 0.98).Metal(0.001, Hz(D7), 0.24, 0.8, 1.01).Tone(0, Hz(G6), Hz(G6), 1.1, 0.24, 1, 1, 0.0008).Tone(0, Hz(D7), Hz(D7), 1.0, 0.2, 0.9, 1, 0.0008).Tone(0.002, Hz(G7), Hz(G7), 0.7, 0.13, 0.45, 0, 0.0008).Tone(0.055, Hz(G7 + 0.08), Hz(G7 + 0.08), 0.6, 0.12, 0.25, 0, 0.002).Thump(0, 280, 90, 0.02, 0.04, 0.35, 2).Room(0.1, 0.78));
        // crack of the bat, and the crowd's favorite record answers
        Def("sfx.player.word_return", 2, -7.5, 0.85, (s, v) => s.Crack(0, 1000, 9000, 0.009, 0.8).Cane(0, 1050 + v * 80, 1.4, 0.03).Cane(0, 1720 + v * 90, 0.8, 0.014).Thump(0, 260, 120, 0.012, 0.03, 0.4, 2).Stab(0.05, 0.26, 2, 'h', G3, G4, D5, 71 + v * 3).Stab(0.05, 0.26, 1, 'p', G4, D5, G5).Snap(0.05, 0.35).Rub(0.33, 0.5, D4 + 5, (0.05, 2.2), (0.06, -2.4)).Whoosh(0, 0.6, 900, 5200, 1.3, 0.8, 0.15));

        // ---- places (stereo, circular) ----
        // on the roof: wind that leans on you, wheels far below. The joints come unevenly, so they never argue with the beat
        All.Add(new Def("sfx.ambience.train", -25, true, () => Amb(16, 4900, (s, side) =>
        {
            var low = new Svf(); var mid = new Svf(); var hi = new Svf(); double T = 16; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            Run(x, true, v => { double t = (k++ % x.Length) / (double)SR, w = 0.65 + 0.35 * Math.Sin(Tau * t * 2 / T + side * 1.1) * Math.Sin(Tau * t * 5 / T + 0.7); low.P(v, 120 + 30 * w, 0.8); mid.P(v, 480 + 420 * w, 0.9); hi.P(v, 1900 + 900 * Math.Sin(Tau * t * 3 / T + side), 1.1); return low.Band * 0.8 + mid.Band * 0.42 * w + hi.Band * 0.1 * w * w; });
            var both = new Random(41); for (int i = 0; i < 15; i++) { double t = (i + 0.3 + 0.4 * both.NextDouble()) * T / 15; for (int j = 0; j < 2; j++) s.Add(Bap.Rail(n, 1, 0.75), t + j * 0.075, 0.16).Thump(t + j * 0.075, 110, 58, 0.02, 0.05, 0.14); }
            s.Room(0.2, 0.75);
        })));
        // nobody has waited here for years: a transformer, water, and once in a while something moving in another tunnel
        All.Add(new Def("sfx.ambience.subway", -31, true, () => Amb(18, 4950, (s, side) =>
        {
            var low = new Svf(); var air = new Svf(); double T = 18; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            Run(x, true, v => { int i = k++ % x.Length; double t = i / (double)SR, far = Math.Pow(0.5 - 0.5 * Math.Cos(Tau * (t / T + 0.1)), 4), hum = 0; foreach (double h in new[] { 1.0, 2, 3, 5 }) hum += Math.Sin(Tau * 100 * h * t + side) / (h * h); low.P(v, 85 + 40 * far, 1); air.P(v, 420 + 90 * Math.Sin(Tau * t * 2 / T + side), 0.8); return low.Band * (0.25 + 0.7 * far) + air.Band * (0.1 + 0.05 * far) + hum * 0.012; });
            var both = new Random(43); for (int i = 0; i < 11; i++) { double t = both.NextDouble() * T, f = 900 + 900 * both.NextDouble(), pan = both.NextDouble(), g = 0.07 * (side == 0 ? 1 - pan : pan) + 0.01; s.Tone(t, f, f * 1.7, 0.06, 0.02, g, 0, 0.002).Tone(t + 0.07, f * 1.2, f * 1.9, 0.04, 0.015, g * 0.4, 0, 0.002); }
            for (int i = 0; i < 5; i++) s.Metal(n.NextDouble() * T, 380 + 500 * n.NextDouble(), 0.12, 0.012); s.Room(0.8, 0.9);
        })));
    }
}

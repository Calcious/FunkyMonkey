using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Bass Peacock, Funky's remixes of him, the festival field, and the stagger sounds every boss shares. In F like his music. Telegraphs last exactly as long as the attack's telegraph and each has
/// its own gesture: fans, a feather riffle, a leap, a scanning bass, a record stopped dead, a tail opening, a reversed chime, a glass note, a speaker breathing, a riser cut to silence.
/// An impact file starts with its blow: play it when the hit window opens. Fan Cut plays once per cut; only The Drop is one file for all three beats, started with the attack.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>Speaker bass with its clean sub. hz = wobble speed (0 = falls shut), growl = the speaking kind.</summary>
        public S Wob(double t, double midi, double dur, double g, double hz = 0, bool growl = false, double hi = 3400, double sub = 0.35)
        {
            Func<double, double> open = hz > 0 ? Dub.Wobble(hz) : x => Math.Exp(-x / (dur * 0.35)); var o = growl ? Dub.Growl(midi, dur, 1, open) : Dub.Wub(midi, dur, 1, open, 150, hi, 2.4); for (int i = 0; i < o.Length; i++) o[i] *= (float)Math.Exp(-i / (dur * 0.7 * SR)); Add(o, t, g);
            double m = midi; while (m > 41) m -= 12; return sub > 0 ? Add(Dub.Sub(m, dur, 1, 0, dur * 0.6), t, g * sub) : this;
        }
        /// <summary>The floor drops out: a sine diving onto F.</summary>
        public S Boom(double t, double dur, double g, double from = 24) => Add(Dub.Sub(29, dur, 1, from, dur * 0.4), t, g * 0.5).Thump(t, 260, 52, 0.02, 0.06, g * 0.5, 3);
        public S Hit(double t, double g, double pitch = 1, double tail = 0.08) => Add(Dub.Snare(R, 1, pitch, tail), t, g);
        public S Chime(double t, double midi, double g, double decay = 0.3) => Add(Dub.Box(R, midi, 1, decay), t, g);
        /// <summary>Feather blades of a fan snapping open or shut, one tick after another.</summary>
        public S Fan(double t, double dur, int n, double f0, double f1, double g) { for (int i = 0; i < n; i++) { double u = i / (double)(n - 1), at = t + dur * Math.Pow(u, 0.8), f = f0 * Math.Pow(f1 / f0, u); Metal(at, f, 0.018, g * (0.5 + 0.5 * u)).Crack(at, 1800, 8000, 0.004, g * 0.5 * (0.5 + 0.5 * u)); } return this; }
        public S Shatter(double t, double dur, int n, double g) { Crack(t, 2200, 12000, 0.03, g); for (int i = 0; i < n; i++) { double u = Math.Pow(R.NextDouble(), 1.7); Metal(t + u * dur, 1900 + R.NextDouble() * 3400, 0.02 + 0.05 * R.NextDouble(), g * 0.5 * (1 - u * 0.8)); } return this; }
        /// <summary>A sound that runs backwards into its end at t + dur.</summary>
        public S Inhale(double t, double dur, double lo, double hi, double g) => Whoosh(t, dur, lo, hi, 1.1, g, 0.96);
        /// <summary>A record being stopped by hand.</summary>
        public S Halt(double t, double midi, double dur, double g)
        { double a = 0, b = 0.3; var lp = new Svf(); return Gen(t, dur, x => { double u = 1 - x / dur, f = Hz(midi) * Math.Pow(u, 1.3) + 1; lp.P(Syn.Saw(ref a, f) + Syn.Saw(ref b, f * 1.5), 200 + 3800 * u, 1.2); return Math.Tanh(lp.Low * 1.3) * Math.Min(1, u * 8) * Math.Min(1, x / 0.004) * g; }); }
        public S Pop(double t, double midi, double dur, double g, bool pop = true) => Add(Ins.SlapBass(R, midi, dur, 0.95, pop, false), t, g);
        public S Clavi(double t, double midi, double dur, double g) => Add(Ins.Clav(R, midi, dur, 1, false), t, g);
    }

    static void Peacock()
    {
        int seed = 3000;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D(id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x; }); }
        const double F1 = 29, C2 = 36, F2 = 41, Ab2 = 44, C3 = 48, F3 = 53, Ab3 = 56, C4 = 60, F4 = 65, G4 = 67, Ab4 = 68, C5 = 72, Db5 = 73, Eb5 = 75, F5 = 77, G5 = 79, Ab5 = 80, C6 = 84, F6 = 89, C7 = 96, F7 = 101;

        // ---- telegraph and impact, attack by attack ----
        // both fans open, blade by blade, and stop with a click
        Def("sfx.dub.fan_cut.telegraph", 1, -14.5, 0.7, (s, v) => s.Fan(0, 0.26, 9, 1500, 3000, 0.9).Fan(0.3, 0.26, 9, 1900, 3900, 1).Tone(0, Hz(F4), Hz(C5), 0.68, 9, 0.2, 1, 0.3).Whoosh(0.05, 0.63, 700, 3200, 1.6, 0.6, 0.9).Metal(0.6, 3400, 0.05, 0.9));
        Def("sfx.dub.fan_cut.impact", 2, -12, 0.42, (s, v) => s.Whoosh(0, 0.26, 900 + v * 300, 5200, 1.2, 1.5, 0.22).Fan(0, 0.09, 6, 2100 + v * 300, 3300, 0.5).Wob(0, v == 0 ? F2 : Ab2, 0.2, 0.7).Hit(0, 0.35, 1.2, 0.04));
        // five plucks up the scale, like a hand running through feathers
        Def("sfx.dub.plume_volley.telegraph", 1, -14.5, 0.7, (s, v) => { double[] n = { F4, Ab4, C5, Eb5, F5 }; for (int i = 0; i < 5; i++) s.Chime(i * 0.125, n[i], 0.7 + 0.08 * i, 0.12).Clavi(i * 0.125, n[i], 0.07, 0.6).Whoosh(i * 0.125, 0.11, 1800 + 400 * i, 4200, 1.8, 0.7, 0.4); });
        Def("sfx.dub.plume_volley.impact", 2, -13, 0.6, (s, v) => { for (int i = 0; i < 5; i++) s.Whoosh(i * 0.022, 0.24, 1300 + i * 420, 5200 + 300 * i, 1.6, 0.8, 0.2); s.Wob(0, F2 + v * 7, 0.22, 0.6, 0, true).Hit(0, 0.3, 1.4, 0.04).Whoosh(0, 0.5, 4500, 1200, 0.9, 0.6, 0.15); });
        // knees bend, the floor pushes back, and he is gone
        Def("sfx.dub.peacock_drop.telegraph", 1, -13.5, 0.7, (s, v) => { s.Boom(0, 0.2, 0.6, 7); double p = 0; s.Gen(0.06, 0.62, x => { double u = x / 0.62; p += Tau * 110 * Math.Pow(9, u * u) / SR; return Math.Tanh(Math.Sin(p + 1.4 * Math.Sin(p * 0.5)) * 2) * (0.2 + 0.4 * u); }); s.Whoosh(0.1, 0.6, 400, 4600, 1, 1.1, 0.9); });
        Def("sfx.dub.peacock_drop.impact", 2, -9.5, 1.1, (s, v) => s.Boom(0, 0.7, 0.9, 28).Wob(0, F1 + 12 * v, 0.7, 0.55, 7).Hit(0, 0.6, 0.8, 0.12).Crack(0, 250, 6000, 0.05, 0.8).Fan(0.03, 0.12, 6, 3000, 1700, 0.25).Room(0.18, 0.76));
        // a scanning tone: tall, tall, low, tall; the third one is the gap
        Def("sfx.dub.bass_line.telegraph", 1, -13.5, 0.8, (s, v) => { double[] n = { F4, F4, F3, F4 }; for (int i = 0; i < 4; i++) s.Wob(i * 0.2, n[i], 0.15, i == 2 ? 0.7 : 1, 0, false, 5000, 0).Tone(i * 0.2, Hz(n[i] + 12), Hz(n[i] + 12), 0.1, 0.05, 0.35, 2); s.Wob(0, F1, 0.79, 0.4, 5); });
        Def("sfx.dub.bass_line.impact", 2, -11.5, 0.7, (s, v) => s.Boom(0, 0.4, 0.8, 12).Wob(0, F1, 0.6, 0.8, 9.33, v == 1).Hit(0, 0.35, 1, 0.06).Whoosh(0, 0.5, 500, 3000, 1, 0.7, 0.2));
        // somebody stops the record. Then nothing; one feather settles
        Def("sfx.dub.freeze_frame.telegraph", 1, -13, 0.6, (s, v) => s.Halt(0, F4, 0.3, 1).Halt(0, F3, 0.3, 0.8).Crack(0, 1500, 7000, 0.012, 0.5).Whoosh(0, 0.28, 3200, 300, 1.2, 0.6, 0.12).Chime(0.46, F6, 0.05, 0.05));
        // he is through before you hear him: a crack, then the air closing behind him
        Def("sfx.dub.freeze_frame.impact", 2, -10.5, 0.85, (s, v) => s.Crack(0, 1200, 10000, 0.02, 1.4).Whoosh(0, 0.42, 7000, 500 + v * 120, 1, 1.8, 0.08).Boom(0, 0.35, 0.8, 24).Metal(0, 2300 + v * 200, 0.09, 0.7).Wob(0.12, F2, 0.3, 0.45, 0, true).Room(0.16));
        // the tail opens eye by eye across two octaves, over a bass that starts to breathe
        Def("sfx.dub.wub_display.telegraph", 1, -13, 1.2, (s, v) => { double[] n = { F4, G4, Ab4, C5, Db5, Eb5, F5, G5, Ab5, C6, 85, F6 }; for (int i = 0; i < 12; i++) s.Chime(1.0 * Math.Pow(i / 11.0, 0.85), n[i], 0.35 + 0.04 * i, 0.25); double p = 0; s.Wob(0, F1, 1.18, 0.45, 2.4).Gen(0, 1.18, x => { p += Tau * Hz(F2) / SR; return Math.Tanh(Math.Sin(p + (1 + 5 * x) * Math.Sin(p)) * 1.5) * 0.35 * x / 1.18 * (0.5 - 0.5 * Math.Cos(Tau * 4.67 * x)); }); s.Inhale(0.2, 0.98, 500, 5000, 0.7); });
        Def("sfx.dub.wub_display.impact", 2, -10.5, 1.6, (s, v) => s.Boom(0, 0.9, 1, 24).Wob(0, F1, 1.5, 0.9, v == 0 ? 4.67 : 7, false, 3200).Wob(0, F2, 1.2, 0.4, v == 0 ? 4.67 : 7, true, 2800, 0).Hit(0, 0.5, 0.9, 0.12).Room(0.22, 0.8));
        // three chimes running backwards into themselves, left mirror, right mirror, and him
        Def("sfx.dub.mirror_match.telegraph", 1, -14, 1.0, (s, v) => { double[] n = { F5, Ab5, C6 }; for (int i = 0; i < 3; i++) { var b = Dub.Reverse(Dub.Box(s.R, n[i], 1, 0.07)); s.Add(b, 0.3 + i * 0.3 - b.Length / (double)SR + 0.02, 1).Metal(0.3 + i * 0.3, 2700 + i * 500, 0.03, 0.4); } s.Tone(0, Hz(F3), Hz(F3), 0.98, 9, 0.12, 1, 0.5, 0.008); });
        Def("sfx.dub.mirror_match.impact", 2, -12, 0.6, (s, v) => s.Whoosh(0, 0.24, 1100, 6200, 1.3, 1.4, 0.2).Metal(0, 1900 + v * 250, 0.12, 0.7, 0.98).Wob(0, F2 + v * 3, 0.25, 0.6).Crack(0, 1500, 9000, 0.012, 0.8).Chime(0, C6, 0.3, 0.15));
        // a finger on the rim of a glass, too high, and it starts to crackle
        Def("sfx.dub.glass_rain.telegraph", 1, -17.5, 0.8, (s, v) => { s.Tone(0, Hz(C7) * 0.985, Hz(C7), 0.79, 9, 0.5, 0, 0.12, 0.006).Tone(0.1, Hz(F6), Hz(F6), 0.69, 9, 0.3, 0, 0.3, 0.004); for (int i = 0; i < 12; i++) s.Crack(0.25 + 0.53 * Math.Sqrt(s.R.NextDouble()), 3000, 11000, 0.004, 0.5); });
        Def("sfx.dub.glass_rain.impact", 2, -13.5, 0.7, (s, v) => s.Crack(0, 2000, 11000, 0.02, 1).Metal(0, 2500 + v * 300, 0.16, 0.8, 0.97).Metal(0.05, 3100, 0.1, 0.5).Thump(0, 190, 80, 0.02, 0.04, 0.5).Shatter(0.02, 0.4, 9, 0.35));
        // the stacks breathe in: rings of a low note closing in, quicker and quicker
        Def("sfx.dub.resonance.telegraph", 1, -13, 0.8, (s, v) => { double p = 0, w = 0; s.Gen(0, 0.79, x => { double u = x / 0.79; w += Tau * (5 + 17 * u * u) / SR; p += Tau * Hz(F2) * (1 + 0.5 * u) / SR; return Math.Tanh((Math.Sin(p) + 0.6 * Math.Sin(3 * p) + 0.4 * Math.Sin(5 * p)) * 1.6) * (0.5 - 0.5 * Math.Cos(w)) * (0.4 + 0.6 * u); }); s.Tone(0, Hz(F4), Hz(C5), 0.79, 9, 0.16, 1, 0.5); });
        Def("sfx.dub.resonance.impact", 2, -11, 0.9, (s, v) => s.Boom(0, 0.6, 0.75, 17 + v * 3).Tone(0, Hz(F3), Hz(F3), 0.8, 0.2, 0.5, 2, 0.002, 0.02).Tone(0, Hz(C4), Hz(C4) * 0.97, 0.7, 0.16, 0.35, 2).Crack(0, 300, 5000, 0.03, 0.8).Room(0.25, 0.82));
        // everything climbs for 1.05 s, and then there is no sound at all until he lands
        Def("sfx.dub.the_drop.telegraph", 1, -11.5, 1.3, (s, v) =>
        {
            double a = 0, b = 0.4, c = 0.7; var lp = new Svf(); s.Gen(0, 1.05, x => { double u = x / 1.05, f = Hz(F3 + 24 * Math.Pow(u, 1.4)); lp.P(Syn.Saw(ref a, f) + Syn.Saw(ref b, f * 1.006) + Syn.Saw(ref c, f * 1.5), 500 + 6000 * u * u, 1.3); return Math.Tanh(lp.Low * 0.7) * (0.25 + 0.75 * u * u) * 0.8; });
            for (double t = 0; t < 1.0;) { double u = t / 1.05; s.Hit(t, 0.2 + 0.5 * u, 0.9 + 0.8 * u, 0.02); t += u < 0.4 ? 0.107 : 0.0535; } s.Whoosh(0, 1.05, 500, 7000, 1.2, 1.4, 0.98); for (int i = (int)(1.05 * SR); i < s.X.Length; i++) s.X[i] = 0;
        });
        // starts with the attack: silence while he hangs in the air, then all three beats, at BassPeacockBoss.beats. The third rings longest
        Def("sfx.dub.the_drop.impact", 3, -8.5, 3.3, (s, v) => { double[] at = { 0.9, 1.68, 2.46 }, hz = { 4.67, 7, 9.33 }; for (int i = 0; i < 3; i++) s.Boom(at[i], 0.55, 0.85 + 0.1 * i, 31).Wob(at[i], F2 + (i == 1 ? 1 : 0), i == 2 ? 0.75 : 0.62, 1.4 + 0.15 * i, hz[(i + v) % 3], i != 1, 3400).Hit(at[i], 0.8, 0.75, 0.12).Crack(at[i], 300, 9000, 0.05, 1); });

        // ---- hazards ----
        Def("sfx.dub.bolt", 3, -16.5, 0.34, (s, v) => s.Whoosh(0, 0.3, 4200 + v * 400, 1700, 1.8, 1, 0.15).Fan(0, 0.05, 3, 2500 + v * 250, 3300, 0.35).Chime(0, new[] { F5, Ab5, C6 }[v], 0.3, 0.08));
        Def("sfx.dub.wave", 2, -14, 0.65, (s, v) => s.Wob(0, F1 + v * 7, 0.6, 1, 9.33, false, 1500).Whoosh(0, 0.55, 350, 1100, 0.9, 0.7, 0.2));
        // a reflection strikes, and is only glass after all
        Def("sfx.dub.echo", 2, -13.5, 0.8, (s, v) => s.Whoosh(0, 0.2, 1500 + v * 200, 6000, 1.6, 1.1, 0.25).Metal(0, 2400 + v * 200, 0.07, 0.5).Shatter(0.09, 0.5, 14, 0.7).Room(0.25, 0.8));
        Def("sfx.dub.girder", 2, -12.5, 1.0, (s, v) => s.Shatter(0, 0.75, 22, 1).Thump(0, 210, 70, 0.02, 0.06, 0.9).Metal(0, 1250 + v * 130, 0.2, 0.6, 0.95).Room(0.15));
        // bars come one after another: tall ones say F, the low one speaks an octave above and is thin
        Def("sfx.dub.bartall", 3, -14.5, 0.34, (s, v) => s.Wob(0, new[] { F2, Ab2, C3 }[v], 0.26, 1, 0, false, 3600).Tone(0, Hz(F3), Hz(F5), 0.12, 0.08, 0.3, 2).Crack(0, 700, 6000, 0.008, 0.5));
        Def("sfx.dub.barlow", 2, -17, 0.24, (s, v) => s.Tone(0, Hz(F4 + v * 3), Hz(C5 + v * 3), 0.1, 0.06, 0.8, 2).Thump(0, 200, 110, 0.015, 0.03, 0.4).Crack(0, 1500, 6000, 0.005, 0.3));
        Def("sfx.dub.ring", 2, -13, 0.6, (s, v) => s.Boom(0, 0.4, 0.8, 14).Tone(0, Hz(F3 + v * 3), Hz(F3 + v * 3), 0.5, 0.12, 0.6, 2, 0.002, 0.03).Whoosh(0, 0.45, 600, 2200, 0.9, 0.8, 0.15));
        // the one sound in the fight that must never be missed: two notes nobody else uses, at once, very bright
        Def("sfx.dub.gleam", 1, -9.5, 0.4, (s, v) => s.Metal(0, Hz(C7), 0.1, 0.9, 0.98).Tone(0, Hz(C7), Hz(C7), 0.35, 0.09, 0.9, 1, 0.001).Tone(0.035, Hz(F7), Hz(F7), 0.33, 0.1, 0.9, 1, 0.001).Crack(0, 4000, 14000, 0.006, 0.8));
        Def("sfx.dub.pad", 2, -13, 0.6, (s, v) => { double p = 0; s.Boom(0, 0.25, 0.8, 5).Gen(0, 0.5, x => { p += Tau * Hz(F2 + v * 2 + 31 * (1 - Math.Exp(-x / 0.16))) / SR; return Math.Tanh(Math.Sin(p + 1.2 * Math.Sin(2 * p) * Math.Exp(-x / 0.1)) * 1.6) * Math.Exp(-x / 0.17) * 0.7 * Math.Min(1, x / 0.002); }).Whoosh(0.02, 0.45, 500, 3400, 1, 0.8, 0.3); });
        Def("sfx.dub.crash", 3, -12.5, 1.1, (s, v) =>
        { // 1 a speaker stack, 2 a wall of light panels, 3 mirrors
            var r = s.R; s.Thump(0, 190, 52, 0.03, v == 0 ? 0.13 : 0.06, v == 2 ? 0.5 : 1, 2.2).Crack(0, v == 0 ? 250 : 900, v == 0 ? 4500 : 9000, 0.04, 1); if (v == 0) s.Halt(0.02, F2, 0.4, 0.6);
            if (v == 1) for (int i = 0; i < 9; i++) { double t = 0.03 + i * 0.05 + 0.03 * r.NextDouble(); s.Tone(t, 900 + 1600 * r.NextDouble(), 300, 0.05, 0.03, 0.4, 2).Crack(t, 2500, 9000, 0.006, 0.6 * (1 - t)); }
            for (int i = 0; i < 8; i++) { double t = 0.05 + 0.7 * Math.Pow(r.NextDouble(), 1.5); if (v == 0) s.Thump(t, 230 + 120 * r.NextDouble(), 110, 0.01, 0.025, 0.6 * (1 - t)).Crack(t, 350, 3000, 0.015, 0.5 * (1 - t)); else if (v == 1) s.Metal(t, 700 + 900 * r.NextDouble(), 0.04, 0.4 * (1 - t)); } if (v == 2) s.Shatter(0, 0.7, 24, 0.9); s.Room(0.15);
        });
        // he cries, half a bar of air, and the next stage drops
        Def("sfx.dub.act_change", 1, -9, 2.4, (s, v) => s.Add(Dub.Cry(s.R, F5, 0.2, 0.8, 4), 0, 0.4).Add(Dub.Cry(s.R, C6, 0.16, 0.9, 7, 6), 0.19, 0.45).Inhale(0, 0.36, 500, 6000, 1).Boom(0.42, 1.5, 1.5, 31).Wob(0.42, F1, 1.7, 0.9, 4.67, false, 3400).Wob(0.42, F2, 1.4, 0.45, 4.67, true, 2800, 0).Hit(0.42, 0.7, 0.8, 0.16).Crack(0.42, 300, 9000, 0.07, 1).Room(0.25, 0.84));
        // the record runs down, feathers fall one by one, and the hook is hummed once more, very small
        Def("sfx.dub.defeat", 1, -12, 3.0, (s, v) => { s.Halt(0, F3, 1.0, 0.8).Halt(0, C3, 1.0, 0.7).Boom(0, 0.6, 0.8, 12).Hit(0, 0.4, 0.8, 0.12).Add(Dub.Cry(s.R, F5, 0.55, 0.8, 1, 12), 0.1, 0.3); for (int i = 0; i < 7; i++) s.Whoosh(0.7 + i * 0.17, 0.22, 2600 - 180 * i, 1200, 1.6, 0.35 - 0.03 * i, 0.3); double[] n = { F5, C5, F5, Ab5 }, at = { 1.55, 1.8, 2.05, 2.25 }; for (int i = 0; i < 4; i++) s.Chime(at[i], n[i], 0.42, 0.3); s.Room(0.3, 0.86); });
        // a smooth, nasal "wah": he likes the sound of his own voice
        Def("sfx.dialogue.dub", 3, -22, 0.13, (s, v) => s.Voice(0, 0.12, new[] { 205.0, 232, 184 }[v], new[] { 262.0, 210, 236 }[v], 520, 1050, 0.8, 0.05).Tone(0, Hz(F6 + v * 3), Hz(F6 + v * 3), 0.05, 0.02, 0.04));

        // ---- Funky's remixes. Files start when the move starts, not at the first cut; cuts sit exactly on the times in RemixMoves. Clav and pops are his, the speakers are stolen. ----
        // the build-up: eight cuts, each sooner, each higher, and it ends hanging in the air
        Def("sfx.remix.dub.bass_drop", 1, -13, 1.1, (s, v) => { double[] at = { 0.12, 0.28, 0.42, 0.54, 0.64, 0.73, 0.81, 0.88 }, n = { F4, G4, Ab4, 70, C5, Db5, Eb5, F5 }; for (int i = 0; i < 8; i++) { double u = i / 7.0; s.Hit(at[i], 0.4 + 0.5 * u, 0.9 + 0.75 * u, 0.028).Clavi(at[i], n[i], 0.05, 0.55 + 0.35 * u).Whoosh(at[i], 0.09, 1500 + 350 * i, 5200 + 300 * i, 1.6, 0.5, 0.2); } s.Inhale(0, 1.02, 450, 5200, 0.35).Tone(0.88, Hz(F5), Hz(F6), 0.2, 0.12, 0.25, 1); });
        // 0.14 up, 0.46 down
        Def("sfx.remix.dub.subwoofer_swing", 2, -12, 0.8, (s, v) => s.Inhale(0, 0.14, 300, 900, 0.35).Boom(0.14, 0.14, 0.5, -10).Wob(0.14, F2 + v * 3, 0.17, 0.55, 0, true).Whoosh(0.14, 0.26, 600, 5600, 1.2, 1.3, 0.25).Pop(0.14, F3, 0.12, 0.5).Tone(0.3, Hz(C6), Hz(F4), 0.15, 9, 0.1, 1, 0.03).Boom(0.46, 0.26, 1, 19).Hit(0.46, 0.5, 0.9, 0.06).Wob(0.46, F1, 0.26, 0.6).Whoosh(0.46, 0.2, 4200, 500, 1.1, 0.9, 0.08));
        // 0.2, 0.44, 0.7: one, two, three, each a wave sent off on its own
        Def("sfx.remix.dub.wub_wub_waltz", 2, -13, 1.05, (s, v) => { double[] at = { 0.2, 0.44, 0.7 }, n = { F2, C3, v == 0 ? Ab2 : 46 }; s.Whoosh(0, 0.2, 500, 1600, 1.1, 0.3, 0.7); for (int i = 0; i < 3; i++) s.Wob(at[i], n[i], i == 2 ? 0.32 : 0.19, i == 0 ? 0.95 : 0.8, i == 2 ? 9.33 : 0, i == 1).Pop(at[i], n[i] + 12, 0.1, i == 0 ? 0.55 : 0.4).Crack(at[i], 900, 6000, 0.006, 0.4).Whoosh(at[i], 0.22, 900, 3000 + 500 * i, 1.2, 0.8, 0.2); });
        // 0.08, 0.22, 0.36 out, 0.52, 0.66 back: a record in the air, scratched once where it turns round
        Def("sfx.remix.dub.resonance_spin", 1, -13, 0.95, (s, v) => { double[] at = { 0.08, 0.22, 0.36, 0.52, 0.66 }, n = { F4, Ab4, C5, C5, F5 }; double p = 0; s.Gen(0.04, 0.76, x => { double back = Clamp((x - 0.38) / 0.04, 0, 1); p += Tau * (170 + 60 * back) / SR; return Math.Tanh(Math.Sin(p) + 0.6 * Math.Sin(2.01 * p)) * 0.16 * (0.5 - 0.5 * Math.Cos(Tau * 7.1 * x)); }); for (int i = 0; i < 5; i++) s.Whoosh(at[i], 0.13, i < 3 ? 1200 + 400 * i : 4600, i < 3 ? 4600 + 400 * i : 1500, 1.5, 1.2, 0.2).Clavi(at[i], n[i], i == 4 ? 0.16 : 0.06, 0.8).Wob(at[i], n[i] - 24, i == 4 ? 0.2 : 0.08, 0.45).Crack(at[i], 1500, 8000, 0.006, 0.6); s.Tone(0.445, 420, 1500, 0.035, 9, 0.22, 2).Tone(0.48, 1500, 380, 0.035, 9, 0.22, 2); });
        // 0 to 0.08 nothing at all; then the shortest, biggest hit of the set
        Def("sfx.remix.dub.earthshaker", 1, -7.5, 0.6, (s, v) => s.Boom(0.08, 0.34, 1.3, 31).Wob(0.08, F2, 0.36, 1.2, 0, true, 3600, 0.5).Wob(0.08, F1, 0.36, 1.1, 0, false, 4500, 0).Hit(0.08, 0.8, 0.75, 0.07).Crack(0.08, 300, 9000, 0.03, 1.1).Pop(0.08, F3, 0.16, 0.6).Clavi(0.08, F4, 0.12, 0.6));
        // up for 0.3, hanging to 0.42, and the dive is only air: the landing is its own file
        Def("sfx.remix.dub.bass_leap", 1, -14, 0.75, (s, v) => { double p = 0; s.Boom(0, 0.13, 0.7, 5).Pop(0, F3, 0.1, 0.5).Gen(0, 0.34, x => { p += Tau * Hz(F2 + 36 * (1 - Math.Exp(-x / 0.14))) / SR; return Math.Tanh(Math.Sin(p + Math.Sin(2 * p)) * 1.5) * 0.4 * (1 - x / 0.34) * Math.Min(1, x / 0.003); }).Whoosh(0, 0.36, 500, 4200, 1.1, 1.2, 0.3).Chime(0.31, C6, 0.14, 0.06).Whoosh(0.42, 0.33, 3800, 700, 1.2, 0.8, 0.85); });
        Def("sfx.remix.dub.bass_leap_land", 2, -10, 0.75, (s, v) => s.Boom(0, 0.42, 0.8, 24).Wob(0, F1 + 12 * v, 0.34, 1.2, 0, false, 4000, 0.3).Hit(0, 0.4, 0.85, 0.07).Crack(0, 300, 6000, 0.03, 0.8).Pop(0, F3, 0.12, 0.4).Whoosh(0, 0.45, 400, 1900, 0.9, 0.8, 0.15));

        // ---- Showtime and the echo passive ----
        Def("sfx.player.showtime", 1, -25, 0.4, (s, v) => s.Add(Ins.EPiano(F5, 0.12, 0.45), 0, 0.7).Chime(0.012, C6, 0.16, 0.09).Whoosh(0, 0.1, 1800, 2600, 1, 0.08, 0.4));
        Def("sfx.player.showtime_full", 1, -17, 1.0, (s, v) => { double[] n = { F5, Ab5, C6, Eb5 + 12, F6 }; for (int i = 0; i < 5; i++) s.Chime(i * 0.055, n[i], 0.45 + 0.05 * i, i == 4 ? 0.28 : 0.12); foreach (double m in new[] { F4, C5, Eb5, G5 }) s.Add(Ins.EPiano(m, 0.4, 0.6), 0.22, 0.25); s.Pop(0.22, F3, 0.16, 0.3).Fan(0.02, 0.2, 7, 2300, 3600, 0.12).Room(0.18); });
        Def("sfx.player.showtime_lost", 1, -19, 0.55, (s, v) => s.Crack(0, 1500, 6000, 0.005, 0.35).Halt(0, C5, 0.45, 0.5).Tone(0, Hz(Ab4), Hz(F3), 0.42, 0.25, 0.4, 1, 0.006).Whoosh(0, 0.35, 1900, 400, 1, 0.35, 0.1));
        // Crowbain's passive: the same blow again out of an old amplifier, a little late, a little worn
        Def("sfx.player.echo", 2, -16, 0.5, (s, v) => s.Whoosh(0, 0.2, 900, 3000, 1.5, 0.7, 0.3).Fuzz(0, new[] { 50.0 + v * 3, 57 + v * 3 }, 0.14, 0.5, 30, 0, 0.003, 2600).Fuzz(0.13, new[] { 50.0 + v * 3, 57 + v * 3 }, 0.12, 0.28, 24, 0, 0.003, 1700).Fuzz(0.26, new[] { 50.0 + v * 3, 57 + v * 3 }, 0.1, 0.13, 20, 0, 0.003, 1100).Tone(0, Hz(77), Hz(77), 0.4, 0.12, 0.1, 0, 0.01, 0.01).Room(0.2));

        // ---- stagger, for every boss. The strike sits at 1.5 to 5 kHz, above guitars and basses, and no other sound in the game is a bell with a crack in it ----
        Def("sfx.boss.stagger_break", 1, -7.5, 1.5, (s, v) => { s.Crack(0, 1500, 12000, 0.018, 1.4).Metal(0, 1660, 0.42, 1.2, 0.97).Metal(0.002, 2490, 0.3, 0.9, 1.02).Tone(0, 3320, 3300, 1.2, 0.22, 0.35, 0, 0.001).Thump(0, 260, 60, 0.03, 0.1, 0.9, 2.2).Metal(0.09, 1245, 0.35, 0.6, 1.03); for (int i = 0; i < 6; i++) s.Crack(0.03 + i * 0.022, 2500, 10000, 0.005, 0.7 - 0.09 * i); s.Room(0.14, 0.8); });
        Def("sfx.boss.stagger_ready", 1, -15, 0.32, (s, v) => { for (int i = 0; i < 3; i++) s.Tone(i * 0.065, 1400 * Math.Pow(1.26, i), 1430 * Math.Pow(1.26, i), i == 2 ? 0.16 : 0.05, i == 2 ? 0.05 : 0.02, 0.5 + 0.2 * i, 1, 0.001).Crack(i * 0.065, 3000, 9000, 0.003, 0.35); });

        // aimed, and falling: the warning runs out when he lands (added after the others, so their seeds stay)
        Def("sfx.dub.peacock_drop_land.telegraph", 1, -14, 0.37, (s, v) => s.Tone(0, Hz(F6), Hz(F4), 0.37, 9, 0.4, 1, 0.01).Whoosh(0, 0.37, 4200, 700, 1.2, 1, 0.85).Fan(0, 0.22, 5, 3400, 1900, 0.35));

        // ---- the field at night (stereo, circular): thousands far away, a few close by, wind in the flags, and never a beat of its own ----
        All.Add(new Def("sfx.ambience.festival", -26, true, () => Amb(18, 2950, (s, side) =>
        {
            var far = new Svf(); var near = new Svf(); var air = new Svf(); double T = 18; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            Run(x, true, v => { double t = (k++ % x.Length) / (double)SR, w = 0.65 + 0.35 * Math.Sin(Tau * t / T + side * 0.9) * Math.Sin(Tau * t * 3 / T + 0.8); far.P(v, 520 + 160 * w, 0.8); near.P(v, 1350 + 250 * Math.Sin(Tau * t * 2 / T + side), 0.9); air.P(v, 230 + 90 * Math.Sin(Tau * t * 2 / T + side * 2), 0.8); return far.Band * 0.55 * w + near.Band * 0.24 * w * w + air.Band * 0.16; });
            for (int i = 0; i < 190; i++) s.Add(Ins.Shout(n, 50 + n.NextDouble() * 26, 0.3 + n.NextDouble() * 1.1, 0.25 + 0.5 * n.NextDouble(), n.Next(3)), n.NextDouble() * T, 0.085);
            for (int i = 0; i < 7; i++) { double f = 1700 + n.NextDouble() * 900; s.Tone(n.NextDouble() * T, f, f * (1.15 + 0.3 * n.NextDouble()), 0.2 + n.NextDouble() * 0.35, 1, 0.025, 0, 0.04, 0.01); }
            var both = new Random(6); for (int i = 0; i < 3; i++) { double t = T * (i + 0.2 + 0.6 * both.NextDouble()) / 3; s.Thump(t, 120, 55, 0.05, 0.11, 0.1); for (int j = 0; j < 14; j++) s.Crack(t + 0.15 + 0.6 * n.NextDouble(), 1800, 6000, 0.004, 0.03); } // fireworks behind the hill
            s.Room(0.5, 0.88);
        })));
    }
}

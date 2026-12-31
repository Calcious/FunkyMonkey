using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Mainstream Mantis, and after him the tutorial (<c>sfx.tutorial.*</c>). B minor and D major, 120 BPM, like the song of his first act.
/// His material is flawless and a little empty: a piano that is never late, one clean clap, an "oh" from a choir without a single face. A claw of his is a dry cut, and the glint before it is one file that never changes.
/// A cover is the instrument of the original boss on his grid, with the same gold on top every time. Every <c>.impact</c> holds one blow, beginning at zero, so the rhythm belongs to the fight.
/// His versions of Funky's moves play the riff at the gate, one note per move: root, root, third, second, home.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>The choir on "oh": on the note from the first moment, and gone exactly when it should be.</summary>
        public S Oh(double t, double dur, double g, params double[] midi) { foreach (double m in midi) Add(Owl.Choir(R, m, dur, 0.85, 0.3, 0.02, 4), t, g / Math.Sqrt(midi.Length)); return this; }
        public S Keys(double t, double dur, double g, params double[] midi) { foreach (double m in midi) Add(Owl.Piano(R, m, dur, 0.85), t, g / Math.Sqrt(midi.Length)); return this; }
        /// <summary>A claw that was already back before anybody saw it.</summary>
        public S Claw(double t, double g, double f = 1) => Whoosh(t, 0.11, 6800 * f, 1500 * f, 1.5, g * 1.2, 0.06).Crack(t, 1800, 9000, 0.006, g).Metal(t, 1760 * f, 0.05, g * 0.4, 1.01).Thump(t, 250 * f, 70, 0.018, 0.05, g, 2.2);
        /// <summary>What makes a cover a cover: one clap and one gold note, always the same.</summary>
        public S Gold(double t, double g) => Clap(t, g * 0.6).Star(t, 86, g * 0.4, 0.16).Star(t, 90, g * 0.25, 0.12);
        /// <summary>Something thin that is torn: many small fibres, one after the other, the faster the further.</summary>
        public S Tear(double t, double dur, double f, double g, double rate = 90)
        { double p = 0, hold = 1; var a = new Svf(); return Gen(t, dur, x => { double u = x / dur; p += rate * (0.7 + 1.1 * u) / SR; if (p >= 1) { p -= 1; hold = 0.4 + 0.6 * R.NextDouble(); } a.P(R.Bi(), f * (0.8 + 0.7 * u), 0.9); return a.Band * hold * Math.Exp(-p * 2.2) * Math.Min(1, x / 0.004) * Math.Pow(1 - u, 0.4) * g; }); }
        /// <summary>Paper that turns over in the air.</summary>
        public S Paper(double t, double dur, int n, double g) { for (int i = 0; i < n; i++) { double at = t + dur * i / n; Whoosh(at, dur / n * 0.9, 1500 + 500 * (i % 2), 3600, 1.1, g * (0.6 + 0.4 * R.NextDouble()), 0.3).Crack(at, 1800, 6500, 0.004, g * 0.3); } return this; }
    }

    static void Mantis()
    {
        const double B1 = 35, D2 = 38, Fs2 = 42, G2 = 43, A2 = 45, B2 = 47, D3 = 50, E3 = 52, Fs3 = 54, G3 = 55, A3 = 57, B3 = 59, Cs4 = 61, D4 = 62, E4 = 64, Fs4 = 66, G4 = 67, A4 = 69, B4 = 71, Cs5 = 73, D5 = 74, E5 = 76, Fs5 = 78, A5 = 81, B5 = 83, D6 = 86, Fs6 = 90;
        int seed = 10000;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D("sfx." + id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x.Soft(9000).Fade(len * 0.65, len - 0.004); }); }

        // ---- the one warning. Two pure notes and the edge of a lens; nothing else of his lies up here ----
        Def("mantis.glint", 1, -9, 0.28, (s, v) => s.Shine(0, 0.26, Hz(Fs6), 0.6, 0.02).Tone(0, Hz(Fs6), Hz(Fs6), 0.26, 0.07, 0.8, 0, 0.001).Tone(0, Hz(102), Hz(102), 0.2, 0.04, 0.4, 0, 0.001).Crack(0, 2500, 9000, 0.003, 0.8));

        // ---- his own attacks. The warnings are small and polite, because he is standing still ----
        // the cap comes off a very expensive pen
        Def("mantis.sign_here.telegraph", 1, -15, 0.55, (s, v) => s.Crack(0, 1400, 6000, 0.004, 0.9).Add(Ins.Block(1250, 0.8, 0.006), 0, 0.6).Keys(0.02, 0.3, 0.55, B3, Fs4).Whoosh(0.12, 0.4, 900, 1700, 1.6, 0.5, 0.9).Crack(0.34, 1600, 6500, 0.003, 0.5));
        Def("mantis.sign_here.impact", 2, -9.5, 0.5, (s, v) => s.Claw(0, 1.2, 1 + 0.05 * v).Whoosh(0.01, 0.2, 2400, 600, 1, 0.9, 0.1).Keys(0, 0.16, 0.6, B2, B3, Fs4).Room(0.08, 0.7));
        // three lines are ruled, each a step higher
        Def("mantis.fine_print.telegraph", 1, -14, 0.6, (s, v) => { double[] n = { B4, D5, Fs5 }; for (int i = 0; i < 3; i++) s.Whoosh(0.15 * i, 0.12, 2600 + 500 * i, 5200, 2.2, 0.6, 0.3).Tone(0.15 * i, Hz(n[i]), Hz(n[i]), 0.56 - 0.15 * i, 9, 0.3, 0, 0.003).Crack(0.15 * i, 1500, 6000, 0.003, 0.5); });
        Def("mantis.fine_print.impact", 2, -9.5, 0.7, (s, v) => s.Claw(0, 0.9, 0.9 + 0.05 * v).Claw(0.004, 0.7, 1.15).Claw(0.008, 0.7, 1.4).Thump(0, 210, 48, 0.03, 0.1, 1, 2.4).Keys(0, 0.3, 0.8, B2, B3, D4, Fs4).Room(0.12, 0.74));
        // a leaf, and something that is not one
        Def("mantis.leaf_sway.telegraph", 1, -14.5, 0.5, (s, v) => s.Whoosh(0, 0.26, 700, 1500, 1.2, 0.9, 0.5).Whoosh(0.22, 0.27, 1500, 700, 1.2, 0.9, 0.5).Oh(0, 0.44, 0.6, Fs4).Paper(0.04, 0.38, 4, 0.2));
        Def("mantis.leaf_sway.impact", 2, -9.5, 0.6, (s, v) => s.Paper(0, 0.12, 3, 0.7).Claw(0.004, 1.2, 0.85 + 0.06 * v).Tone(0, Hz(D5), Hz(B4), 0.12, 0.04, 0.4).Keys(0, 0.18, 0.6, G2 + 12, D4, B4).Room(0.1, 0.72));
        Def("mantis.pounce.telegraph", 1, -13.5, 0.6, (s, v) => s.Thump(0, 200, 90, 0.015, 0.04, 0.9).Whoosh(0, 0.26, 500, 4200, 1.1, 1.2, 0.25).Tone(0.24, Hz(Fs5), Hz(B4), 0.34, 9, 0.35, 0, 0.03).Whoosh(0.24, 0.35, 3400, 900, 1.3, 0.7, 0.95));
        Def("mantis.pounce.impact", 2, -9, 0.8, (s, v) => s.Thump(0, 230, 42, 0.045, 0.17, 1.4, 2.8).Claw(0, 0.8, 0.8 + 0.05 * v).Claw(0.006, 0.7, 1.1).Crack(0, 300, 5000, 0.04, 0.8).Keys(0, 0.25, 0.7, B1 + 12, Fs3, B3).Room(0.14, 0.76));
        // the claws close once more, to both sides
        Def("mantis.pounce_close", 2, -11, 0.4, (s, v) => s.Claw(0, 0.9, 1.05 + 0.06 * v).Claw(0.005, 0.9, 1.3).Room(0.08, 0.7));
        Def("mantis.exclusive_deal.telegraph", 1, -14, 0.8, (s, v) => { s.Paper(0, 0.7, 9, 0.7); double[] n = { Fs5, E5, D5, B4 }; for (int i = 0; i < 4; i++) s.Keys(0.18 * i, 0.14, 0.5, n[i]); });
        Def("mantis.exclusive_deal.impact", 2, -9.5, 0.7, (s, v) => s.Thump(0, 280, 70, 0.02, 0.08, 1.2, 2.6).Add(Ins.Block(420, 1, 0.012), 0, 0.8).Claw(0.004, 0.8, 0.95 + 0.05 * v).Keys(0, 0.25, 0.8, G2, D3, B3, D4).Room(0.12, 0.74));
        Def("mantis.swarm.telegraph", 1, -13, 0.9, (s, v) => { double p = 0; var a = new Svf(); s.Gen(0, 0.88, x => { double u = x / 0.88; p += (22 + 26 * u) / SR; a.P(s.R.Bi(), 500 + 900 * u, 1.2); return a.Band * (0.35 + 0.65 * Math.Pow(0.5 + 0.5 * Math.Sin(Tau * p), 2)) * (0.3 + 1.2 * u); }).Tone(0, Hz(B2), Hz(B3), 0.86, 9, 0.3, 1, 0.1).Oh(0.3, 0.52, 0.5, B3, D4, Fs4); });
        Def("mantis.swarm.impact", 2, -10, 0.6, (s, v) => { double p = 0; var a = new Svf(); s.Claw(0, 1, 1 + 0.08 * v).Gen(0, 0.45, x => { double u = x / 0.45; p += (52 - 18 * u) / SR; a.P(s.R.Bi(), 1900 - 1200 * u, 1); return a.Band * (0.3 + 0.7 * Math.Pow(0.5 + 0.5 * Math.Sin(Tau * p), 2)) * Math.Min(1, x / 0.004) * Math.Pow(1 - u, 1.4) * 1.8; }).Thump(0, 200, 55, 0.03, 0.09, 0.9); });
        // three places, three notes, and the chord they were going to be
        Def("mantis.final_cut.telegraph", 1, -12, 1.3, (s, v) => { double[] n = { B4, D5, Fs5 }; for (int i = 0; i < 3; i++) s.Keys(0.4 * i, 0.3, 0.7, n[i], n[i] - 12).Thump(0.4 * i, 170, 60, 0.02, 0.06, 0.7); s.Oh(0, 1.2, 0.7, B3, Fs4).Whoosh(0, 1.26, 250, 2600, 1, 1.1, 0.97); });
        Def("mantis.final_cut.impact", 2, -8.5, 1.2, (s, v) => s.Thump(0, 240, 38, 0.05, 0.22, 1.4, 3).Claw(0, 1, 0.75 + 0.05 * v).Claw(0.005, 0.8, 1.1).Crack(0, 250, 6000, 0.06, 1).Keys(0, 0.7, 1.1, B1, B2, Fs3, B3, D4, Fs4).Oh(0, 0.5, 0.7, B3, D4, Fs4).Clap(0, 0.6).Room(0.18, 0.8));

        // ---- the covers: a record is turned over first (record_flip), then the instrument everybody knows, played by somebody who has never been angry ----
        double[] straight = { E4, G4, A4, B4, D5, E5 };
        Def("mantis.cover_goat.telegraph", 1, -14, 1.0, (s, v) => { for (int i = 0; i < 6; i++) s.Guitar(i * 0.125, straight[i], i == 5 ? 0.35 : 0.115, 0.5, 0, 12, false).Clavi(i * 0.125, straight[i], 0.06, 0.2); s.Whoosh(0.2, 0.78, 400, 2800, 1, 0.4, 0.95); });
        Def("mantis.cover_goat.impact", 2, -11, 0.7, (s, v) => s.Guitar(0, E3 - 12 + 3 * v, 0.4, 0.8, 0, 14).Guitar(0, E4 + 3 * v, 0.4, 0.35, 0, 12, false).Thump(0, 180, 48, 0.03, 0.12, 0.9).Whoosh(0, 0.45, 1500, 500, 0.9, 0.5, 0.1).Gold(0, 0.8).Room(0.1, 0.72));
        Def("mantis.cover_hawk.telegraph", 1, -14, 0.8, (s, v) => s.Whoosh(0, 0.78, 350, 4800, 1, 1, 0.9).Tone(0.02, Hz(E3), Hz(E3 + 36), 0.76, 9, 0.35, 0, 0.02).Tone(0.02, Hz(B3), Hz(B3 + 36), 0.76, 9, 0.2, 0, 0.02).Pluck(0, B4, 0.1, 0.5).Pluck(0.25, D5, 0.1, 0.5).Pluck(0.5, Fs5, 0.1, 0.5));
        Def("mantis.cover_hawk.impact", 2, -10, 0.9, (s, v) => s.Zap(0, 3400, 90, 0.045, 0.3, 0.6, 5200).Thump(0, 250, 42, 0.04, 0.18, 1.3, 2.6).Chord(0, new[] { B2, Fs3, B3, D4 + 2 * v }, 0.6, 0.8, 5000, 700, 0.3).Gold(0, 0.8).Room(0.14, 0.76));
        Def("mantis.cover_crow.telegraph", 1, -14, 1.0, (s, v) => s.Fuzz(0, new[] { D3, A3, Fs4 }, 0.94, 0.55, 14, 0, 0.004, 2600, dec: 2).Whoosh(0, 0.98, 3400, 500, 1.4, 0.6, 0.4).Oh(0.25, 0.7, 0.4, D4, Fs4));
        Def("mantis.cover_crow.impact", 2, -11, 0.8, (s, v) => s.Fuzz(0, v == 0 ? new[] { D2, A2, D3 } : new[] { D3, A3, D4 }, 0.5, 0.8, 18, 0, 0.002, 2800, dec: 0.3).Whoosh(0, 0.5, 1300 + 600 * v, 450, 0.8, 0.9, 0.12).Thump(0, 190, 50, 0.03, 0.12, 0.9).Gold(0, 0.8).Room(0.12, 0.74));
        Def("mantis.cover_peacock.telegraph", 1, -13.5, 1.0, (s, v) => { double[] n = { B4, D5, Fs5, A5, B5, Fs5, D5, B4 }; for (int i = 0; i < 8; i++) s.Chime(0.12 * i, n[i], 0.6, 0.15); s.Wob(0, B1, 0.96, 0.6, 4, false, 1800).Inhale(0.1, 0.88, 500, 4200, 0.5); });
        Def("mantis.cover_peacock.impact", 2, -10.5, 0.8, (s, v) => s.Boom(0, 0.5, 0.9, 26).Wob(0, B1 + 3 * v, 0.6, 1, 4, false, 2600).Hit(0, 0.6, 1, 0.08).Chime(0, B4 + 3 * v, 0.4, 0.15).Gold(0, 0.8).Room(0.1, 0.72));
        Def("mantis.cover_bamboo.telegraph", 1, -13, 1.0, (s, v) => s.Metal(0, 620, 0.08, 0.4).Thump(0, 170, 60, 0.02, 0.06, 0.8).Drum(0.25, 0.5).Snap(0.5, 0.5).Drum(0.75, 0.5).Contra(0, B1, 0.3, 0.6).Contra(0.5, D2, 0.3, 0.6).Tone(0.3, Hz(Fs5), Hz(Fs4), 0.66, 9, 0.25, 0, 0.03).Whoosh(0.3, 0.68, 3200, 500, 1, 0.8, 0.95));
        Def("mantis.cover_bamboo.impact", 2, -10, 0.8, (s, v) => s.Drum(0, 1).Snap(0, 0.7, 0.4, 0.1).Boom(0, 0.5, 0.7, 26).Stab(0, 0.3, 0.8, 'p', G3, B3, D4, Fs4 + 1 - v).Gold(0, 0.8).Room(0.12, 0.74));
        Def("mantis.cover_rat.telegraph", 1, -13, 1.0, (s, v) => { for (int i = 0; i < 8; i++) s.Power(0.12 * i, i < 6 ? B2 : D3, 0.1, 0.5, 0, 0.3).Beater(0.12 * i, 0.4); s.Glass(0, 1850, 0.5, 0.1).Fizz(0.2, 0.76, 0.35).Whoosh(0.2, 0.78, 600, 3600, 1.1, 0.6, 0.95); });
        Def("mantis.cover_rat.impact", 2, -10, 0.7, (s, v) => s.Bang(0, 0.8, 0.035, 150 + 20 * v).Power(0, B2 + 3 * v, 0.35, 0.7, 0, 0.25).Beater(0, 0.8).Snr(0, 0.6).Glass(0, 1850, 0.4, 0.08).Gold(0, 0.8).Room(0.1, 0.72));
        Def("mantis.cover_owl.telegraph", 1, -13, 1.0, (s, v) => s.Sung(0, B2 + 12, 0.9, 0.6, 0.7, 0.2).Sung(0, Fs3 + 12, 0.9, 0.6, 0.7, 0.2).Bowing(0, B2, 0.9, 0.9, 0.9).Whoosh(0, 0.97, 300, 2300, 1, 1.1, 0.95).Pulse(0, 0.8).Pulse(0.5, 0.8));
        Def("mantis.cover_owl.impact", 2, -10.5, 0.9, (s, v) => s.Blade(0, 1.2, 0.8 + 0.1 * v, 0.12).Thump(0, 180, 46, 0.03, 0.13, 1, 2.4).Str(0, Fs4 + 5 * v, 0.5, 0.7).Heavy(0, B2, 0.5, 0.5).Gold(0, 0.8).Nave(0.12, 0.8));
        Def("mantis.cover_flamingo.telegraph", 1, -13, 1.0, (s, v) => { double[] n = { B4, D5, Fs5, A5, B5, D6 }; for (int i = 0; i < 6; i++) s.Star(0.15 * i, n[i], 0.5, 0.15); s.Suck(0.985, 0.9, 0.9, 3400, G3, B3, D4, Fs4).Oh(0.1, 0.8, 0.4, D4, Fs4); });
        Def("mantis.cover_flamingo.impact", 2, -10.5, 0.9, (s, v) => { var k = new PopKit(10201 + v); s.Beat(0, 0.9, k).Hands(0, 0.6, k).Glow(0, 0.35, 1.2, 4400, G2 + 2 * v, D3 + 2 * v, G3 + 2 * v, B3 + 2 * v, D4).Glitter(0.02, 0.4, 7, 0.3, 83, 95).Gold(0, 0.8).Room(0.12, 0.74); });
        // three notes nobody can get rid of, and the claw on the third
        Def("mantis.hook.telegraph", 1, -13.5, 0.5, (s, v) => s.Keys(0, 0.2, 0.7, D5, D4).Keys(0.25, 0.2, 0.7, E5, E4).Clap(0.25, 0.3).Whoosh(0.05, 0.43, 700, 2400, 1.4, 0.6, 0.95));
        Def("mantis.hook.impact", 2, -9.5, 0.55, (s, v) => s.Claw(0, 1.1, 1 + 0.05 * v).Keys(0, 0.25, 0.8, Fs5, Fs4, D4, B2).Oh(0, 0.18, 0.5, Fs4).Clap(0, 0.4).Room(0.08, 0.7));

        // ---- Funky's five moves in white and gold: his clavinet with everything between the notes removed ----
        void Stolen(string id, double tell, double hit, double low, double body, Action<S, int> more)
        {
            Def($"mantis.stolen_{id}.telegraph", 1, -14, tell, (s, v) => s.Clavi(0, hit - 12, 0.06, 0.6).Clavi(tell / 2, hit - 12, 0.06, 0.7).Clap(tell / 2, 0.25).Whoosh(0, tell * 0.96, 600, 2600, 1.4, 0.7, 0.95));
            Def($"mantis.stolen_{id}.impact", 2, -10, body, (s, v) => { s.Clavi(0, hit, 0.14, 0.9).Clavi(0, hit - 12, 0.14, 0.6).Pop(0, low, 0.16, 0.7).Clap(0, 0.35).Claw(0, 0.8, 1 + 0.05 * v); more(s, v); s.Room(0.06, 0.68); });
        }
        Stolen("quick_draw", 0.4, B4, B1 + 12, 0.4, (s, v) => s.Metal(0, 2600, 0.06, 0.4));
        Stolen("rake", 0.4, B4, B1 + 12, 0.4, (s, v) => s.Whoosh(0, 0.16, 1500, 4200, 1.6, 0.9, 0.3));
        Stolen("banana_boogie", 0.5, D5, D2, 0.6, (s, v) => s.Thump(0, 220, 48, 0.035, 0.13, 1.2, 2.6));
        Stolen("cyclone", 0.5, Cs5, Fs2, 0.6, (s, v) => s.Spin(0, 0.5, 1700, 14, 14, 1.4));
        Stolen("execution", 0.7, B4, B1, 0.9, (s, v) => s.Thump(0, 240, 40, 0.045, 0.18, 1.3, 2.8).Keys(0, 0.4, 0.8, B2, Fs3, B3, D4).Oh(0, 0.3, 0.4, B3, Fs4));

        // ---- everything around the blows ----
        Def("mantis.record_flip", 1, -15, 0.45, (s, v) => s.Whoosh(0, 0.2, 700, 2600, 1.3, 0.9, 0.5).Spin(0, 0.26, 1900, 16, 26, 0.6).Glass(0.22, 1850, 0.7, 0.07).Star(0.22, D6, 0.4, 0.15).Crack(0.22, 1200, 6000, 0.004, 0.6));
        Def("mantis.bow", 1, -18, 0.7, (s, v) => s.Whoosh(0, 0.36, 500, 1100, 1.1, 0.9, 0.5).Keys(0.1, 0.4, 0.6, G3, D4, B4).Whoosh(0.36, 0.3, 1000, 600, 1.2, 0.5, 0.4));
        // one clap, recorded once. The whole hall owns only that one, and this hall is the same every evening
        Def("mantis.applause", 1, -17, 2.0, (s, v) => { var one = Syn.Clap(new Random(10202), 1); for (int i = 0; i < 150; i++) { double t = 1.75 * s.R.NextDouble(); s.Add(one, t, (0.15 + 0.25 * s.R.NextDouble()) * Math.Min(1, 0.2 + t / 0.25)); } s.Room(0.25, 0.82); });
        Def("mantis.act_change", 1, -8, 2.6, (s, v) =>
        {
            double h = 1.0; double[] n = { Fs4, A4, B4, D5 }; for (int i = 0; i < 4; i++) s.Keys(0.25 * i, 0.22, 0.7, n[i], n[i] - 12).Clap(0.25 * i, 0.25 + 0.1 * i); s.Whoosh(0, 0.94, 300, 4200, 1, 1.2, 0.97).Suck(0.97, 0.6, 0.8, 3600, G3, B3, D4);
            s.Thump(h, 230, 40, 0.05, 0.2, 1.4, 2.8).Boom(h, 0.7, 0.8, 24).Clap(h, 0.9).Keys(h, 1.2, 1.4, B1, B2, Fs3, B3, D4, Fs4, B4).Oh(h, 1.0, 1.1, B3, D4, Fs4).Star(h, D6, 0.5, 0.3).Room(0.16, 0.8);
        });
        Def("mantis.suit_tear", 1, -10, 1.3, (s, v) => s.Tear(0, 0.5, 1500, 1.6, 70).Tear(0.42, 0.7, 1100, 2, 60).Crack(0.42, 500, 5000, 0.02, 0.8).Thump(0.42, 190, 60, 0.03, 0.1, 0.8).Fuzz(0.42, new[] { B1 + 12, Fs2 + 12 }, 0.7, 0.4, 40, -1, 0.004, 1800));
        Def("mantis.wings", 1, -11.5, 1.2, (s, v) => { for (int i = 0; i < 4; i++) s.Whoosh(0.11 * i, 0.3, 350 + 60 * i, 1500 + 200 * i, 0.9, 1.3, 0.25).Crack(0.11 * i, 700, 4500, 0.012, 0.7); double p = 0; var a = new Svf(); s.Gen(0.4, 0.75, x => { double u = x / 0.75; p += 44.0 / SR; a.P(s.R.Bi(), 900, 1); return a.Band * Math.Pow(0.5 + 0.5 * Math.Sin(Tau * p), 2) * Math.Sin(Math.PI * u) * 1.6; }).Tone(0.4, Hz(B2), Hz(B2), 0.7, 9, 0.25, 1, 0.1); });
        Def("mantis.contract", 2, -16.5, 0.62, (s, v) => s.Paper(0, 0.48, 6, 0.6).Thump(0.5, 260 + 20 * v, 120, 0.012, 0.03, 0.9).Crack(0.5, 900, 4500, 0.007, 0.8)); // half a second in the air, as in the fight
        Def("mantis.contract_tear", 2, -13, 0.4, (s, v) => s.Tear(0, 0.3, 2400 + 200 * v, 1.6, 130).Clavi(0, B4 + 3 * v, 0.06, 0.35));
        // the machine: a hiss that rises for as long as you have, and half a ton
        Def("mantis.press_warn", 1, -13.5, 0.5, (s, v) => s.Whoosh(0, 0.48, 1400, 4200, 1.3, 1, 0.96).Tone(0, Hz(B3), Hz(B4), 0.47, 9, 0.35, 1, 0.01).Crack(0, 900, 5000, 0.006, 0.7).Crack(0.25, 900, 5000, 0.006, 0.7));
        Def("mantis.press_slam", 2, -9, 0.6, (s, v) => s.Thump(0, 200 + 10 * v, 40, 0.04, 0.16, 1.5, 3).Metal(0, 380 + 15 * v, 0.12, 0.6).Metal(0, 910, 0.06, 0.3).Crack(0, 250, 5000, 0.03, 0.9).Whoosh(0.06, 0.4, 5200, 2600, 0.9, 0.5, 0.08).Room(0.1, 0.72));
        Def("mantis.chart_up", 1, -14, 0.5, (s, v) => { double[] n = { B3, D4, Fs4, B4 }; for (int i = 0; i < 4; i++) s.Key(0.1 * i, n[i], 0.09, 0.8); s.Tone(0, Hz(B2), Hz(B3), 0.42, 9, 0.35, 1, 0.01).Whoosh(0, 0.44, 400, 1900, 1.1, 0.8, 0.8); });
        Def("mantis.chart_down", 1, -14, 0.5, (s, v) => { double[] n = { B4, Fs4, D4, B3 }; for (int i = 0; i < 4; i++) s.Key(0.1 * i, n[i], 0.09, 0.8); s.Tone(0, Hz(B3), Hz(B2), 0.42, 9, 0.35, 1, 0.01).Whoosh(0, 0.44, 1900, 400, 1.1, 0.8, 0.15); });
        Def("mantis.throne_hit", 2, -9.5, 1.0, (s, v) => s.Thump(0, 230, 46, 0.04, 0.17, 1.4, 2.8).Metal(0, 523, 0.3, 0.5).Glass(0, 1850, 0.5, 0.15).Crack(0, 400, 6000, 0.03, 0.9).Clavi(0, B4, 0.16, 0.8).Horns(0, 0.22, 0.7, B3, D4, Fs4).Rubble(0.06, 0.6, 9, 0.5).Room(0.14, 0.76));
        // the choir is a machine after all, and somebody has pulled its plug
        Def("mantis.defeat", 1, -11, 3.4, (s, v) =>
        {
            s.Thump(0, 230, 40, 0.05, 0.2, 1.3, 2.8).Claw(0, 0.6, 0.8).Crack(0, 300, 5000, 0.05, 0.9).Keys(0, 0.5, 0.9, B1, B2, D4, Fs4); double[] n = { B3, D4, Fs4 };
            foreach (double m in n) s.Tone(0.35, Hz(m), Hz(m - 26), 1.7, 9, 0.4, 1, 0.05, 0.01).Tone(0.35, Hz(m) * 1.005, Hz(m - 27), 1.7, 9, 0.3, 0, 0.05); double[] keys = { D5, Cs5, B4, A4, Fs4 }; for (int i = 0; i < 5; i++) s.Keys(0.4 + 0.12 * i * (1 + 0.35 * i), 0.2, 0.55 - 0.06 * i, keys[i], keys[i] + 1);
            s.Thump(2.15, 200, 46, 0.03, 0.14, 1.3, 2.6).Crack(2.15, 300, 3500, 0.03, 0.8).Glass(2.5, 2300, 0.5, 0.06).Glass(2.62, 2300, 0.35, 0.05).Glass(2.7, 2300, 0.2, 0.05).Room(0.18, 0.82);
        });
        // it breaks, there is half a second of nothing, and then it is his again: late, bent and alive
        Def("mantis.record_break", 1, -9.5, 3.6, (s, v) =>
        {
            s.Crack(0, 500, 8000, 0.02, 1.2).Shatter(0, 0.5, 16, 0.8).Metal(0, 740, 0.2, 0.4).Thump(0, 230, 50, 0.04, 0.14, 1.2, 2.6).Fade(0.4, 0.75);
            double t0 = 1.0, q = 0.14; double[] at = { 0, 3, 4.12, 6, 8 }, m = { B3, B3, D4, Cs4, B3 }; for (int i = 0; i < 5; i++) s.Clavi(t0 + at[i] * q, m[i] + 12, i == 4 ? 0.4 : 0.1, 0.9).Clavi(t0 + at[i] * q, m[i], i == 4 ? 0.4 : 0.1, 0.6).Pop(t0 + at[i] * q, m[i] - 24, i == 4 ? 0.5 : 0.12, 0.9);
            s.Thump(t0, 190, 55, 0.025, 0.09, 1).Thump(t0 + 6 * q, 190, 55, 0.025, 0.09, 0.8).Clap(t0 + 4 * q, 0.6).Thump(t0 + 8 * q, 210, 45, 0.04, 0.16, 1.2).Clap(t0 + 8 * q, 0.6).Ghost(t0 + 2 * q, B3, 0.5).Ghost(t0 + 5 * q, B3, 0.5).Horns(t0 + 8 * q, 0.6, 1.2, B3, D4, Fs4, A4).Wah(t0 + 8 * q, B3, 0.4, 0.4).Room(0.14, 0.78);
        });
        // he has all the time in the world
        Def("dialogue.mantis", 4, -21, 0.17, (s, v) => s.Voice(0, 0.16, new[] { 98.0, 92, 104, 87 }[v], new[] { 92.0, 87, 98, 82 }[v], new[] { 480, 420, 540, 390 }[v], new[] { 400, 460, 440, 360 }[v], 1, 0.02).Tone(0, Hz(new[] { G2, Fs2, A2 - 1, E3 - 12 }[v]), Hz(Fs2), 0.15, 9, 0.25, 0, 0.02));

        // ---- pieces the fight needs besides. New seeds go here, at the end of his list ----
        seed = 10100;
        Def("mantis.leaf_strike.telegraph", 1, -15, 0.25, (s, v) => s.Paper(0, 0.2, 5, 0.8).Tone(0, Hz(Fs4), Hz(B4), 0.2, 9, 0.3, 0, 0.004));
        Def("mantis.leaf_strike.impact", 2, -9.5, 0.6, (s, v) => s.Claw(0, 1.2, 0.85 + 0.06 * v).Paper(0, 0.12, 3, 0.5).Tone(0, Hz(D5), Hz(B4), 0.12, 0.04, 0.4).Keys(0, 0.18, 0.6, G2 + 12, D4, B4).Room(0.1, 0.72));
        // he is on his way down. Quiet, because the glint falls into it
        Def("mantis.pounce_land.telegraph", 1, -17, 0.4, (s, v) => s.Whoosh(0, 0.39, 2600, 500, 1.2, 1, 0.95).Tone(0, Hz(B4), Hz(B3), 0.38, 9, 0.3, 0, 0.02));
        Def("mantis.print_line", 1, -16, 0.4, (s, v) => s.Whoosh(0, 0.13, 3000, 5400, 2.2, 0.7, 0.3).Tone(0, Hz(B5), Hz(B5), 0.36, 0.2, 0.3, 0, 0.003).Crack(0, 1500, 6000, 0.003, 0.5));
        Def("mantis.claw", 2, -10, 0.45, (s, v) => s.Claw(0, 1.1, 0.92 + 0.08 * v).Keys(0, 0.12, 0.5, B2, B3).Room(0.08, 0.7));
        Def("mantis.mark", 1, -16, 0.22, (s, v) => s.Add(Ins.Block(1500, 0.8, 0.008)).Keys(0, 0.14, 0.7, B4).Crack(0, 1500, 5500, 0.004, 0.4));
        Def("mantis.medley.telegraph", 1, -13, 0.8, (s, v) => { double[] n = { B3, D4, Fs4, A4 }; for (int i = 0; i < 4; i++) s.Keys(0.18 * i, 0.16, 0.7, n[i], n[i] + 12).Clap(0.18 * i, 0.25); s.Oh(0.18, 0.55, 0.6, B3, D4, Fs4).Whoosh(0.1, 0.68, 400, 3200, 1.1, 0.8, 0.97); });
        Def("mantis.number_one.telegraph", 1, -12, 1.0, (s, v) => { double[] n = { B3, Cs4, D4, E4, Fs4, A4, B4 }; for (int i = 0; i < 7; i++) s.Keys(0.12 * i, 0.11, 0.6, n[i], n[i] + 12); s.Thump(0, 160, 55, 0.03, 0.12, 1).Oh(0.4, 0.5, 0.6, D4, Fs4, B4).Whoosh(0, 0.95, 200, 1600, 0.9, 1, 0.95); });
        Def("mantis.crash", 3, -12, 0.9, (s, v) => s.Thump(0, 200, 58, 0.025, 0.09, 1, 2.2).Crack(0, 350, 6000, 0.035, 1).Shatter(0.01, 0.45, 10 + 4 * v, 0.7).Glass(0.02, 1850 + 200 * v, 0.4, 0.08).Rubble(0.05, 0.6, 9, 0.6));
        seed = 10200;

        // two seconds of a belt: sixteen rollers, all the same, and a motor that is not tired
        All.Add(new Def("sfx.mantis.belt", -19, true, () => Amb(2, 10300, (s, side) =>
        {
            s.Wind(u => 210 + 20 * Math.Sin(Tau * 4 * u), 0.9, u => 1.6).Wind(u => 1250, 1.2, u => 0.35 + 0.1 * Math.Sin(Tau * (8 * u + side * 0.2))); double p = 0, w = Tau * 62 / SR; for (int i = 0; i < s.X.Length; i++) { s.X[i] += (float)(0.22 * Math.Tanh(2 * Math.Sin(p))); p += w; }
            var roll = new S(0.08, 10301); roll.Thump(0, 240, 130, 0.012, 0.018, 0.8).Metal(0, 860, 0.014, 0.18).Fade(0.04, 0.078); for (int i = 0; i < 16; i++) s.Add(roll.X, i * 0.125 + 0.03 + 0.004 * side, 0.6);
        })));

        // ---- Funky as a mantis gone wild: nothing, nothing, and then all of it. Each begins with the move; the blows lie where RemixMoves has them ----
        Def("remix.mantis.sign_here", 3, -14, 0.5, (s, v) => s.Add(Ins.Block(1700, 0.8, 0.006), 0.02, 0.12).Claw(0.16, 1, 1 + 0.07 * v).Clavi(0.16, new[] { B4, D5, E5 }[v], 0.08, 0.9).Pop(0.16, B1 + 12, 0.1, 0.6).Whoosh(0.17, 0.15, 2600, 900, 1.2, 0.6, 0.1));
        Def("remix.mantis.fine_print", 2, -13, 0.75, (s, v) => { double[] n = v == 0 ? new[] { B4, D5, Fs5 } : new[] { D5, E5, A5 }, at = { 0.25, 0.295, 0.341 }; s.Paper(0.04, 0.14, 2, 0.1); for (int i = 0; i < 3; i++) s.Claw(at[i], 0.8, 1 + 0.18 * i).Clavi(at[i], n[i], i == 2 ? 0.12 : 0.04, 0.85); s.Pop(at[0], B1 + 12, 0.08, 0.7).Pop(at[2], D2 + 12, 0.1, 0.5); });
        Def("remix.mantis.leaf_sway", 2, -13, 1.05, (s, v) => s.Whoosh(0.02, 0.2, 700, 1300, 1, 0.16, 0.5).Whoosh(0.22, 0.2, 1300, 650, 1, 0.18, 0.5).Paper(0.05, 0.34, 4, 0.1).Claw(0.46, 1, 0.85 + 0.06 * v).Wah(0.46, B3 + 3 * v, 0.2, 0.7).Clavi(0.46, B4 + 3 * v, 0.1, 0.7).Clavi(0.58, Fs5, 0.1, 0.6).Pop(0.46, B1 + 12, 0.2, 0.8).Thump(0.46, 200, 65, 0.02, 0.07, 0.8).Room(0.08, 0.7));
        Def("remix.mantis.swarm", 2, -12, 1.35, (s, v) => { int[] scale = { 0, 3, 5, 7, 10, 12, 15, 17, 19, 24 }; s.Whoosh(0, 0.12, 500, 2600, 1.2, 0.3, 0.9); for (int i = 0; i < 10; i++) { double t = 0.116 + 0.0698 * i; s.Claw(t, 0.55 + 0.03 * i, 0.85 + 0.06 * i).Clavi(t, B3 + scale[(i + 2 * v) % 10], 0.045, 0.8); if (i % 4 == 0) s.Pop(t, B1 + 12, 0.1, 0.8); if (i % 4 == 2) s.Clap(t, 0.35); } s.Claw(0.814, 1, 0.8).Horns(0.814, 0.18, 0.8, B3, D4, A4).Thump(0.814, 210, 60, 0.03, 0.1, 1); });
        // the prayer, three gleams along the sword, and then three claws that are one blow
        Def("remix.mantis.final_cut", 1, -11, 1.7, (s, v) => s.Clap(0.02, 0.1).Clavi(0.21, B4, 0.05, 0.16).Glass(0.21, 1480, 0.1, 0.04).Clavi(0.34, D5, 0.05, 0.19).Glass(0.34, 1760, 0.12, 0.04).Clavi(0.47, E5, 0.05, 0.22).Glass(0.47, 1976, 0.14, 0.05).Claw(0.711, 1.1, 0.75).Claw(0.763, 0.9, 1).Claw(0.816, 0.9, 1.3).Thump(0.711, 230, 40, 0.045, 0.18, 1.3, 2.8).Crack(0.711, 300, 5000, 0.05, 0.9).Clavi(0.711, B4, 0.3, 0.9).Clavi(0.711, B3, 0.3, 0.7).Clavi(0.816, D5, 0.3, 0.8).Pop(0.711, B1, 0.4, 0.9).Horns(0.816, 0.35, 1, B3, D4, Fs4, A4).Clap(0.816, 0.7).Wah(0.816, B3, 0.3, 0.4).Room(0.14, 0.77));
        // he stops, and so does the air
        Def("remix.mantis.tech_stand_still", 2, -16.5, 0.35, (s, v) => s.Whoosh(0, 0.1, 2400, 500, 1.2, 1, 0.1).Clavi(0, Fs5 + 1 - v, 0.03, 0.6).Tone(0.03, Hz(B5), Hz(B5), 0.3, 0.12, 0.25, 0, 0.01).Paper(0.05, 0.2, 2, 0.2));
        Def("remix.mantis.tech_stand_still_strike", 2, -11.5, 0.55, (s, v) => s.Paper(0, 0.12, 4, 0.6).Claw(0, 1.1, 0.95 + 0.08 * v).Clavi(0, B4, 0.05, 0.8).Clavi(0.05, D5, 0.05, 0.8).Clavi(0.1, E5, 0.14, 0.9).Pop(0.1, B1 + 12, 0.14, 0.7).Clap(0.1, 0.4));

        // ---- the gold record: lighter than the dubplate, and it rings, because it is mostly frame ----
        Def("hand.gold_record.throw", 2, -21, 0.32, (s, v) => s.Spin(0, 0.3, 1900 + 150 * v, 26, 20, 1).Whoosh(0, 0.14, 900, 3000, 1.4, 0.6, 0.3).Glass(0, 1850, 0.15, 0.05));
        Def("hand.gold_record.hit", 4, -11.8, 0.36, (s, v) => s.Struck(0.4).Glass(0, new[] { 1850, 1976, 2217, 2093 }[v], 0.6, 0.055).Metal(0, 740 + 20 * v, 0.07, 0.45, 1.01).Dense(2.4));
        Def("hand.gold_record.bounce", 2, -20, 0.2, (s, v) => s.Glass(0, 2217 + 270 * v, 0.6, 0.035).Add(Ins.Block(900 + 80 * v, 0.6, 0.007)).Thump(0, 240, 130, 0.008, 0.014, 0.35));
        Def("hand.gold_record.burst", 2, -18.5, 0.5, (s, v) => s.Shatter(0, 0.3, 9, 0.6).Glass(0, 1850, 0.5, 0.06).Clavi(0, B4 + 3 * v, 0.12, 0.7).Clavi(0.05, Fs5 + 3 * v, 0.14, 0.6).Crack(0, 700, 6000, 0.012, 0.8).Thump(0, 200, 75, 0.018, 0.05, 0.8).Dense(2.4));

        // ================ the tutorial: Funky's tape deck, a rehearsal room, a dummy with a soft hammer ================
        void Button(S s, double t, double g) => s.Thump(t, 260, 110, 0.012, 0.025, g).Add(Ins.Block(620, 0.9, 0.009), t, g * 0.7).Crack(t, 900, 4500, 0.006, g * 0.8);
        Def("tutorial.tape_play", 1, -16, 0.8, (s, v) => { Button(s, 0, 1); double p = 0; s.Gen(0.05, 0.7, x => { double u = Math.Min(1, x / 0.22); p += Tau * Hz(D4) * Math.Pow(u, 0.7) / SR; return (Math.Sin(p) + 0.3 * Math.Sin(2 * p)) * 0.3 * Math.Exp(-x / 0.35); }).Whoosh(0.05, 0.7, 3000, 3400, 0.6, 0.25, 0.4); });
        Def("tutorial.tape_stop", 1, -16, 0.55, (s, v) => { double p = 0; s.Gen(0, 0.4, x => { p += Tau * Hz(D4) * Math.Pow(1 - x / 0.42, 0.9) / SR; return (Math.Sin(p) + 0.3 * Math.Sin(2 * p)) * 0.4; }); Button(s, 0, 0.7); Button(s, 0.36, 1); });
        Def("tutorial.tape_rewind", 1, -15.5, 1.5, (s, v) =>
        {
            Button(s, 0, 0.9); int[] scale = { 0, 2, 4, 7, 9 }; double t = 0.08; for (int i = 0; t < 1.22; i++) { double u = t / 1.3, up = 12 * Math.Sin(Math.PI * Math.Min(1, u * 1.1)), m = 74 + up + scale[s.R.Next(5)]; s.Tone(t, Hz(m), Hz(m + 3), 0.045, 9, 0.3, 1, 0.03); t += 0.075 - 0.035 * Math.Sin(Math.PI * u); }
            s.Whoosh(0.06, 1.22, 1100, 2800, 1.5, 0.7, 0.55); Button(s, 1.28, 1); // and there it is again, from the top
        });
        Def("tutorial.track_done", 1, -13, 1.0, (s, v) => s.Clavi(0, A4, 0.08, 0.8).Clavi(0.12, B4, 0.08, 0.8).Clavi(0.24, D5, 0.25, 0.9).Pop(0, D2 + 12, 0.1, 0.6).Pop(0.24, D2 + 12, 0.3, 0.8).Horns(0.24, 0.25, 0.8, Fs4, A4, D5).Clap(0.24, 0.5).Room(0.12, 0.74));
        Def("tutorial.tick", 1, -18, 0.2, (s, v) => s.Add(Ins.Block(1050, 0.8, 0.01)).Clavi(0.01, D5, 0.06, 0.6));
        Def("tutorial.mallet_warn", 1, -14, 0.5, (s, v) => s.Creak(0, 0.4, 18, 46, 380, 0.7).Tone(0, Hz(A3), Hz(A4), 0.46, 9, 0.35, 0, 0.02).Whoosh(0.1, 0.38, 400, 1600, 1.2, 0.8, 0.95));
        // foam: all the size of a hammer and none of the edges
        Def("tutorial.mallet_hit", 3, -13, 0.4, (s, v) => s.Thump(0, 180 + 12 * v, 75, 0.03, 0.06, 1.1, 1.4).Whoosh(0, 0.12, 900, 350, 0.8, 0.8, 0.12).Tone(0.02, 150 + 10 * v, 300 + 15 * v, 0.2, 0.07, 0.4, 0, 0.01, 0.05));

        // ---- what came after the fight was built ----
        seed = 10400;
        Def("hand.gold_record.caught", 2, -19, 0.24, (s, v) => s.Crack(0, 800, 4200, 0.007, 0.7).Thump(0, 300 + 20 * v, 150, 0.01, 0.02, 0.6).Glass(0, 1850, 0.35, 0.03).Clavi(0.05, B4 + 3 * v, 0.06, 0.45));
        // Funky's true style: the one beat more, a bright answer to the swing before it. One after the other they climb: D, E, F sharp, A, home
        Def("funky.true.quick_draw", 2, -16.5, 0.26, (s, v) => s.Whoosh(0, 0.13, 6200, 2200 + 200 * v, 1.8, 1, 0.1).Metal(0, 2900, 0.05, 0.12).Clavi(0, D5, 0.07, 0.9).Star(0, D5 + 12, 0.3, 0.1));
        Def("funky.true.rake", 2, -16, 0.32, (s, v) => s.Whoosh(0, 0.14, 1500 + 200 * v, 5600, 1.8, 0.9, 0.15).Whoosh(0, 0.14, 6200, 1800, 1.8, 0.7, 0.15).Clavi(0, E5, 0.1, 0.9).Clavi(0, B4, 0.1, 0.5).Clap(0, 0.35).Star(0, E5 + 12, 0.3, 0.1));
        Def("funky.true.banana_boogie", 2, -14.5, 0.42, (s, v) => s.Thump(0, 200 + 12 * v, 62, 0.02, 0.07, 1, 1.8).Crack(0, 600, 5000, 0.012, 0.6).Pop(0, Fs2, 0.12, 0.7).Clavi(0, Fs5, 0.12, 0.9).Clavi(0, B4, 0.12, 0.5).Clap(0, 0.4));
        Def("funky.true.cyclone", 2, -14, 0.5, (s, v) => s.Whoosh(0, 0.32, 900 + 80 * v, 5200, 1.2, 1.2, 0.12).Whoosh(0, 0.2, 5600, 1600, 1.6, 0.6, 0.1).Clavi(0, A5, 0.16, 0.8).Clavi(0, E5, 0.16, 0.6).Wah(0, A3, 0.18, 0.5).Clap(0, 0.35).Star(0.02, A5 + 12, 0.3, 0.1));
        Def("funky.true.execution", 1, -12.5, 0.8, (s, v) => s.Crack(0, 700, 7000, 0.02, 0.8).Thump(0, 210, 55, 0.03, 0.1, 1, 2).Metal(0, 1976, 0.14, 0.25).Horns(0, 0.24, 0.9, B3 + 12, D5, Fs5).Clavi(0, B5, 0.25, 0.8).Pop(0, B1 + 12, 0.25, 0.8).Clap(0, 0.5).Star(0.03, B5, 0.3, 0.1).Room(0.1, 0.74));

        // ---- the rehearsal room is rebuilt, and at the end a few friends have been listening ----
        seed = 10450;
        // 0.6 s of chain over a wheel, link by link, and it is taut
        Def("tutorial.chain", 2, -19, 0.75, (s, v) => { for (int i = 0; i < 13; i++) { double u = i / 12.0, t = 0.56 * (u + 0.06 * Math.Sin(Tau * u)) + 0.006 * s.R.NextDouble(), g = 0.55 + 0.35 * Math.Sin(Math.PI * u); s.Metal(t, (1250 + 260 * (i % 2)) * (1 + 0.04 * v), 0.028, 0.45 * g, 1.02).Crack(t, 1600, 6000, 0.004, 0.6 * g).Thump(t, 300, 170, 0.006, 0.01, 0.35 * g); } s.Metal(0.6, 640 + 30 * v, 0.06, 0.6, 1.01).Thump(0.6, 210, 95, 0.015, 0.03, 0.8); });
        Def("tutorial.settle", 2, -16, 0.36, (s, v) => s.Thump(0, 165 + 14 * v, 62, 0.025, 0.06, 1.2, 1.7).Add(Ins.Block(300 + 30 * v, 0.7, 0.012), 0, 0.5).Crack(0, 400, 2800, 0.012, 0.5).Whoosh(0.01, 0.16, 900, 400, 0.7, 0.35, 0.2));
        Def("tutorial.cheer", 1, -15, 2.0, (s, v) => { Cheer(s, 0, 1.5, 6, 1.1, 0.25); foreach (var (t, m) in new[] { (0.0, 57), (0.05, 62), (0.11, 66) }) s.Hey(t, m, 0.22, 0.8); for (int i = 0; i < 16; i++) { double t = 0.18 + 1.25 * (i + s.R.NextDouble()) / 16; s.Clap(t, 0.32 * (1 - 0.45 * t)); } s.Room(0.16, 0.6); });
    }

    /// <summary>Peaks and tails; that every blow and the glint begin at once; that a warning is as long as what it announces; that the blows of the covers weigh the same; that glint and applause are one file each.</summary>
    public static int CheckMantis()
    {
        int bad = 0; void Say(string what, bool ok) { if (!ok) bad++; Console.WriteLine($"  {what,-100}{(ok ? "ok" : "FAIL")}"); } Console.WriteLine("the mantis and the tape");
        var mine = All.Where(d => d.Name.StartsWith("sfx.mantis.") || d.Name.StartsWith("sfx.tutorial.") || d.Name.StartsWith("sfx.dialogue.mantis") || d.Name.StartsWith("sfx.hand.gold") || d.Name.StartsWith("sfx.funky.true.") || d.Name.StartsWith("sfx.remix.mantis.") && !d.Name.Contains(".special")).ToList(); var seen = new Dictionary<string, float[]>();
        foreach (var d in mine)
        {
            var x = seen[d.Name] = Render(d)[0]; double peak = ToDb(x.Max(v => Math.Abs(v))), top = Loudest(x), end = 10 * Math.Log10(x.Skip(x.Length - SR / 200).Average(v => (double)v * v) + 1e-12); if (peak > -1.499 || !d.Loop && end > top - 30) Say($"{d.Name}: peak {peak:F2}, loudest {top:F1}, end {end:F1}", false);
            if (d.Name.Contains(".impact") || d.Name.Contains("glint") || d.Name.Contains("slam") || d.Name.Contains("mallet_hit") || d.Name.Contains("throne") || d.Name.Contains("funky.true") || d.Name.Contains("still_strike") || d.Name.Contains("gold_record.caught")) { double max = x.Take(SR / 10).Max(v => Math.Abs(v)); int on = 0; while (Math.Abs(x[on]) < max * 0.1) on++; if (on > SR * 0.005) Say($"{d.Name} begins after {on * 1000.0 / SR:F1} ms", false); }
        }
        Say($"{mine.Count} files: peaks, tails, first moments", bad == 0);
        var time = new Dictionary<string, double> { ["sign_here"] = 0.55, ["fine_print"] = 0.6, ["leaf_sway"] = 0.5, ["pounce"] = 0.6, ["exclusive_deal"] = 0.8, ["swarm"] = 0.9, ["final_cut"] = 1.3 };
        Say("warnings of his own as long as in the design", time.All(p => Math.Abs(seen[$"sfx.mantis.{p.Key}.telegraph"].Length / (double)SR - p.Value) < 0.001));
        var covers = seen.Where(p => p.Key.StartsWith("sfx.mantis.cover_") && p.Key.Contains(".impact")).Select(p => Punch(p.Value)).ToArray(); Say($"{covers.Length} blows of covers within {covers.Max() - covers.Min():F1} dB (K-weighted)", covers.Length == 16 && covers.Max() - covers.Min() < 5);
        // his remixes begin with the move: how suddenly the sound grows at every blow of RemixMoves, and how loud it is before the first
        var blows = new Dictionary<string, double[]> { ["sign_here"] = new[] { 0.16 }, ["fine_print"] = new[] { 0.25, 0.295, 0.341 }, ["leaf_sway"] = new[] { 0.46 }, ["swarm"] = Enumerable.Range(0, 10).Select(i => 0.116 + 0.0698 * i).Append(0.814).ToArray(), ["final_cut"] = new[] { 0.711, 0.763, 0.816 } };
        foreach (var (move, at) in blows) foreach (var (file, x) in seen.Where(p => p.Key.StartsWith("sfx.remix.mantis." + move)))
        {
            double Edge(double from, double to) { double q = 1e-12; int a = (int)(from * SR), b = (int)(to * SR); for (int i = Math.Max(1, a); i < b; i++) { double h = x[i] - x[i - 1]; q += h * h; } return q / (b - a); }
            double rise = at.Min(t => 10 * Math.Log10(Edge(t, t + 0.008) / Edge(t - 0.012, t - 0.002))), quiet = ToDb(x.Take((int)((at[0] - 0.002) * SR)).Max(v => Math.Abs(v)) / x.Max(v => Math.Abs(v)));
            Say($"{file}: {at.Length} blows, the weakest rises by {rise:F1} dB, before the first {quiet:F1} dB", rise > 3 && quiet < -10);
        }
        Say("one glint, one applause", All.Count(d => d.Name.StartsWith("sfx.mantis.glint")) == 1 && All.Count(d => d.Name.StartsWith("sfx.mantis.applause")) == 1);
        // the strongest 50 ms at the pitch of the glint: what the ear has to tell apart
        double At(float[] x) { double max = 0; int w = SR / 20; for (int a = 0; a + w <= x.Length; a += w / 4) { double c = 0, q = 0, f = Tau * Hz(90) / SR; for (int i = 0; i < w; i++) { double h = x[a + i] * (0.5 - 0.5 * Math.Cos(Tau * i / w)); c += h * Math.Cos(f * i); q += h * Math.Sin(f * i); } max = Math.Max(max, c * c + q * q); } return max; }
        var worst = seen.Where(p => p.Key.Contains(".telegraph") && p.Key.StartsWith("sfx.mantis.")).Select(p => (p.Key, V: At(p.Value))).MaxBy(p => p.V); double over = 10 * Math.Log10(At(seen["sfx.mantis.glint"]) / worst.V); Say($"the note of the glint is {over:F1} dB above the same note in {worst.Key}", over > 8);
        return bad;
    }
}

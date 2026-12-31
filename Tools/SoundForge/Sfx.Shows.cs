using FunkyMonkey.Tests;
using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Remix Attacks in the arena (<c>sfx.show.*</c>): ten little pieces, each in the key of its boss, each ending in a blow of its own (<c>.struck</c>), the biggest sounds of the game. Seeds from 10900.
/// Times inside a sound are measured from its cue; ShowScore.cs has the cues. <c>.fast</c> is the same sound for the short version, where the clock of the show runs faster.
/// </summary>
public static partial class Sfx
{
    static readonly Dictionary<string, double> ShowSpeed = ShowScore.All.ToDictionary(s => s.Voice, s => (s.Strike - s.ShortFrom) / 0.45);

    sealed partial class S
    {
        /// <summary>The ground gives way: the body all nine finishers stand on, tuned to their key.</summary>
        public S Quake(double hz, double g, double dec = 0.32) => Thump(0, 270, hz, 0.05, dec, g * 1.2, 3).Thump(0.004, 120, hz * 1.5, 0.09, dec * 1.2, g * 0.55, 2.4).Crack(0, 180, 4500, 0.085, g).Crack(0, 1800, 7500, 0.018, g * 0.8);
        /// <summary>The colour of a finisher (dB under 160 Hz, around 900 Hz, above 3 kHz) and how it moves (time to share).</summary>
        public S Shape(double low, double mid, double high, Func<double, double> level = null)
        {
            var a = Biquad.LowPass(160, 0.6); var b = Biquad.Peak(900, 0.6, mid); var c = Biquad.HighShelf(3000, high); double k = Db(low) - 1; for (int i = 0; i < X.Length; i++) { double v = X[i]; X[i] = (float)((c.P(b.P(v)) + a.P(v) * k) * (level == null ? 1 : level(i / (double)SR))); } return this;
        }
        /// <summary>What Funky adds to every one of them: slap bass, clavinet, hands.</summary>
        public S Signature(double t, double root, double third, double g) => Pop(t, root, 0.35, g).Clavi(t, root + 24, 0.18, g * 0.9).Clavi(t, root + 24 + third, 0.18, g * 0.6).Clavi(t, root + 31, 0.18, g * 0.6).Clap(t, g * 0.7);
    }

    static void Shows()
    {
        const double A1 = 33, D2 = 38, E2 = 40, F2 = 41, G2 = 43, A2 = 45, B2 = 47, D3 = 50, E3 = 52, F3 = 53, G3 = 55, A3 = 57, Bb3 = 58, B3 = 59, C4 = 60, Cs4 = 61, D4 = 62, E4 = 64, F4 = 65, Fs4 = 66, G4 = 67, Ab4 = 68, A4 = 69, B4 = 71, C5 = 72, Cs5 = 73, D5 = 74, E5 = 76, Fs5 = 78, A5 = 81, B5 = 83;
        int seed = 10900; var fast = new List<Action>();
        // f gets k, the length of a second of the show: 1, or less in the hurried version
        void Def(string id, double db, double len, Action<S, double> f, bool hurried = false)
        {
            int s = seed++; double k = 1 / ShowSpeed[id[..id.IndexOf('.')]];
            D("sfx.show." + id, 1, db, _ => { var x = new S(len, s * 31); f(x, 1); return x.Soft(9000).Fade(len * 0.7, len - 0.004); });
            if (hurried) fast.Add(() => D("sfx.show." + id + ".fast", 1, db, _ => { double l = Math.Max(0.12, len * (0.4 + 0.6 * k)); var x = new S(l, s * 31); f(x, k); return x.Soft(9000).Fade(l * 0.7, l - 0.004); }));
        }
        void Struck(string id, double db, double len, Action<S> f) { int s = seed++; D("sfx.show." + id + ".struck", 1, db, _ => { var x = new S(len, s * 31); f(x); return x.Soft(9500).Squash(3.2).Fade(len * 0.6, len - 0.01); }); }

        // ==== Hell of a Solo, E minor: everything climbs until the string squeals, then all of it falls down ====
        Def("goat.amps", -15, 1.2, (s, k) => { double[] n = { 28, 31, 33, 35, 38, 40 }; for (int i = 0; i < 6; i++) s.Thump(0.07 * i, 170 + 14 * i, 52 + 4 * i, 0.018, 0.06, 1, 2).Crack(0.07 * i, 300, 2600, 0.012, 0.6).Metal(0.07 * i, 380 + 50 * i, 0.03, 0.25).Chug(0.07 * i, n[i] + 12, 0.35); s.Tone(0.1, Hz(28), Hz(28), 1.05, 9, 0.3, 2, 0.3).Buzz(0.35, 0.8, 82.4, 0.25, 0.2); });
        Def("goat.slide", -14, 0.6, (s, k) => s.Scrape(0, 0.28, 700, 2600, 70, 0.8, 0.7).Whoosh(0, 0.29, 500, 1800, 1, 0.8, 0.8).Guitar(0, E3, 0.28, 0.4, 7, 22, false).Blade(0.27, 0.7, 0.8).Chug(0.29, E2, 1).Thump(0.29, 210, 62, 0.02, 0.06, 1.1, 2.2).Metal(0.29, 620, 0.06, 0.5));
        Def("goat.uppercut", -13, 0.7, (s, k) => s.Guitar(0, E3, 0.34, 0.9, 12, 26).Whoosh(0, 0.16, 500, 3400, 1.1, 1, 0.6).Blade(0.06, 0.8).Thump(0.1, 240, 66, 0.02, 0.07, 1.2, 2.2).Chug(0.1, 47, 0.9).Clavi(0.1, B4, 0.1, 0.6));
        Def("goat.hang", -17, 0.55, (s, k) => s.Guitar(0, 47, 0.2, 0.4).Howl(0, B5, 0.45, 0.8, 0.12, 0.8, -5, 0.14, 0.05).Tone(0, Hz(E2), Hz(E2), 0.4, 0.3, 0.2, 2, 0.02));
        Def("goat.hammer", -11.5, 0.8, (s, k) => { double t = 0.12 * k; s.Whoosh(0, t + 0.02, 3200, 300, 1, 1.2, 0.85).Taiko(t, 58, 1.2, 0.2).Metal(t, 330, 0.22, 0.9, 1.02).Metal(t, 1240, 0.09, 0.4).Crack(t, 250, 5000, 0.035, 1).Chug(t, E2, 1); }, true);
        Def("goat.chord", -20, 0.22, (s, k) => s.Ghost(0, E4, 0.8).Chug(0, E2, 0.35).Inhale(0.02 * k, 0.17 * k, 400, 2600, 0.9), true);
        Struck("goat", -5, 2.6, s =>
        {
            s.Quake(41, 1, 0.36).Guitar(0, 28, 2.2, 0.9, 0, 32).Guitar(0.005, E2, 2.2, 0.9, 0, 30).Guitar(0.01, E3, 1.8, 0.45, 0, 24).Metal(0, 300, 0.4, 0.4);
            foreach (double t in new[] { 0.08, 0.14, 0.25 }) s.Thump(t, 200, 42, 0.05, 0.2, 0.8, 2.6).Crack(t, 250, 4000, 0.06, 0.55).Metal(t, 420 + 900 * t, 0.12, 0.25);   // amps go up one after another
            s.Whoosh(0.02, 2.2, 260, 1300, 0.6, 1.1, 0.12).Signature(0, E2, 3, 0.9).Horns(0, 0.5, 0.9, E3, B3, E4).Howl(0.35, B5, 1.4, 0.18, 0.4, 0.7, 0, 0.2, 0.5).Room(0.2, 0.86).Shape(6, 1, -9).Squash(2.6);
        });

        // ==== Midnight Convertible, A minor: a pulse, three passes, each a step lower; then only steel ====
        Def("hawk.engine", -18, 2, (s, k) => { s.Voice(0, 0.2, 60, 95, 300, 500, 0.5, 0.4).Ribbon(0.08, 1.7, 55, 82, 0.25); for (int i = 0; i < 13; i++) s.Funk(0.1 + 0.12 * i, i % 4 == 3 ? A2 + 15 : A2 + 12, 0.08, 0.35).Tone(0.1 + 0.12 * i, 55, 55, 0.1, 0.05, 0.6, 2); });
        double[] cut = { 0.21, 0.18, 0.16 }, note = { E5, D5, C5 };
        for (int i = 0; i < 3; i++)
        {
            int n = i; Def($"hawk.pass{n + 1}", -13.5, 0.65, (s, k) =>
            {   // the pitch drops where he drives through him
                double c = cut[n], p = 0, q = 0.4; var lp = new Svf(); s.Gen(0, 0.62, x => { double f = 118 * (1 - 0.32 / (1 + Math.Exp(-(x - c) / 0.025))) * (n == 2 ? 1.12 : 1), near = 1 / (1 + Math.Pow((x - c) / 0.085, 2)); lp.P(Syn.Saw(ref p, f) + Syn.Saw(ref q, f * 1.51) * 0.7 + s.R.Bi() * 0.5, 500 + 3200 * near, 0.9); return Math.Tanh(lp.Low * 1.5) * near * 1.1; });
                s.Zap(c, 5200, 700, 0.03, 0.16, 0.7, 6500).Metal(c, 2600, 0.05, 0.3).Thump(c, 220, 70, 0.018, 0.05, 1, 2).Pluck(c, note[n], 0.16, 0.8, 5000).Pluck(c, note[n] - 12, 0.16, 0.6, 3000);
            });
        }
        Def("hawk.sheath", -21, 0.75, (s, k) => { double p = 0; var a = new Svf(); var b = new Svf(); s.Gen(0, 0.6 * k, x => { double u = x / (0.6 * k); a.P(s.R.Bi(), 2300 + 1500 * u, 9); b.P(s.R.Bi(), 3900 + 2300 * u, 12); p += 1; return (a.Band + 0.6 * b.Band) * (0.25 + 0.75 * u) * Math.Min(1, x / 0.05) * 0.5; }).Tone(0, Hz(A4), Hz(A4), 0.6 * k, 9, 0.08, 0, 0.2); }, true);
        Def("hawk.click", -19.8, 0.12, (s, k) => s.Cane(0, 1900, 0.6, 0.006).Metal(0, 3100, 0.018, 0.9).Crack(0, 2000, 7000, 0.003, 1));
        Struck("hawk", -5, 2.5, s =>
        {
            s.Quake(55, 1, 0.26); for (int i = 0; i < 3; i++) { double t = 0.05 * i; s.Zap(t, 6200 - 900 * i, 130, 0.06, 0.6, 0.7, 6000).Crack(t, 700, 8000, 0.02, 0.9).Metal(t, 2700 - 300 * i, 0.14, 0.35).Thump(t, 230, 60, 0.03, 0.1, 0.8, 2.4); }
            s.Chord(0.1, new[] { A1, A2, E3, A3, C4, E4, G4, B4 }, 2.1, 2.6, 7000, 700, 0.75).Add(Syn.GatedSnare(s.R, 1), 0.1, 0.9).Add(Syn.DiveTom(s.R, 120, 1), 0.1, 0.8).Shatter(0.12, 0.9, 26, 0.45).Bell(0.1, A5, 1, 0.25, 0.6).Signature(0.1, A2, 3, 0.8).Room(0.2, 0.86).Shape(-1, -4, 6, x => x < 0.1 ? 1 : 0.55 + 0.45 * Math.Exp(-(x - 0.1) / 0.3)).Squash(2.6);
        });

        // ==== Unplugged, D minor: three notes nobody was meant to hear, and what was behind them ====
        Def("crow.bulb", -25, 1.5, (s, k) => s.Tone(0, 100, 100, 1.45, 9, 0.35, 2, 0.15).Tone(0, 200, 200, 1.45, 9, 0.12, 1, 0.2).Creak(0.02, 0.22, 16, 32, 330, 0.5).Straw(0, 0.1, 4, 0.1));
        double[] pluck = { A3, F3, D3 }; for (int i = 0; i < 3; i++) { int n = i; Def($"crow.pluck{n + 1}", -17 - n, 0.9, (s, k) => s.Add(Gru.Clean(s.R, pluck[n], 0.8, 0.7), 0, 1).Add(Gru.Clean(s.R, pluck[n] + 12, 0.5, 0.4), 0.012, 0.3).Room(0.3, 0.84)); }
        Def("crow.snap", -12.5, 0.4, (s, k) => s.Shatter(0, 0.2, 10, 0.8).Crack(0, 400, 6000, 0.02, 1).Howl(0.01, D5, 0.36, 0.9, 0.05, 0.9, -7, 0.1, 0.03).Fuzz(0, new[] { D2 }, 0.3, 0.6, 40, 0, 0.002, 2800));
        double[][] slash = { new[] { D3, A3 }, new[] { F3, C4 }, new[] { Ab4 - 12, D4, Ab4 } }; for (int i = 0; i < 3; i++) { int n = i; Def($"crow.slash{n + 1}", -12.5 + 0.7 * n, 0.4, (s, k) => s.Blade(0, 0.8, 0.8 - 0.08 * n).Fuzz(0.02, slash[n], 0.26, 1, 34 + 14 * n, -0.4 * n, 0.002, 3000 + 300 * n).Thump(0.05 * k, 220, 64, 0.02, 0.06, 1.1, 2.4).Crack(0.05 * k, 400, 5000, 0.015, 0.7), n > 0); }
        Def("crow.leap", -16.5, 0.5, (s, k) => s.Howl(0, A5, 0.42 * k, 0.9, 0.08 * k, 0.9, -12, 0.38 * k, 0.02).Whoosh(0, 0.42 * k, 400, 2800, 1.1, 0.8, 0.8).Voice(0.2 * k, 0.2 * k, 200, 290, 700, 900, 0.3, 0.5), true);
        Struck("crow", -6.2, 2.6, s =>
        {
            s.Quake(37, 1, 0.3).Fuzz(0, new[] { D2 - 12, D2, A2, D3, F3, C4 }, 2, 1.3, 50, 0, 0.002, 3300, dec: 0.5).Fuzz(0.01, new[] { D3, Ab4 - 12, F4 }, 1.6, 0.5, 40, -1.5, 0.003, 2800, dec: 0.4);
            s.Cane(0, 260, 1, 0.05).Cane(0.03, 390, 0.7, 0.04).Rubble(0.05, 0.7, 18, 0.6); for (int i = 0; i < 6; i++) s.Str(0.02 + 0.03 * i, new[] { D3, A3, D4, F4, A4, D5 }[i], 0.25, 0.25, 1);   // wood splits, six strings let go
            s.Thump(0.2, 200, 48, 0.04, 0.16, 0.8, 2.4).Howl(0.12, D5 + 12, 2, 0.42, 0.25, 0.9, -5, 0.3, 0.7).Signature(0, D2 + 12, 3, 0.8).Wah(0, D4, 0.4, 0.8, false).Room(0.2, 0.86).Shape(-3, 8, -3, x => 0.8 + 0.2 * Math.Cos(Tau * 6.5 * x)).Squash(2.7);
        });

        // ==== Guest List, F minor, 150 to the minute: bounce, bounce, bounce, nothing, everything ====
        Def("dub.leap", -14, 0.45, (s, k) => s.Tone(0, 70, 330, 0.24, 0.16, 1, 1).Wob(0, F2, 0.22, 0.8, 0, true).Whoosh(0, 0.35, 400, 2400, 1, 0.7, 0.5));
        double[] stomp = { F2, 39, 36 }; for (int i = 0; i < 3; i++) { int n = i; Def($"dub.stomp{n + 1}", -13 + n, 0.42, (s, k) => s.Wob(0, stomp[n], 0.34, 1.5 + 0.2 * n, 5, true, 3200, 0.5).Hit(0, 0.5 + 0.15 * n, 0.9 - 0.08 * n).Thump(0, 230 - 20 * n, 58 - 5 * n, 0.025, 0.07 + 0.02 * n, 1.2, 2.4).Clap(0, 0.4).Clavi(0, new[] { F4, Ab4, C5 }[n], 0.08, 0.6)); }
        Def("dub.silence", -31, 0.7, (s, k) => { for (int i = 0; i < 5; i++) s.Whoosh(0.04 * i * k, 0.4 * k, 700 + 130 * i, 1500 + 200 * i, 1.6, 0.4, 0.85); }, true);
        Def("dub.button", -18, 0.08, (s, k) => s.Add(Ins.Block(1500, 1, 0.005)).Crack(0, 1400, 6000, 0.003, 1).Thump(0, 300, 180, 0.006, 0.008, 0.5));
        Struck("dub", -5.5, 2.7, s =>
        {
            s.Quake(43.65, 1.1, 0.4).Boom(0, 2.2, 1.7, 34).Wob(0, F2, 2.3, 2.6, 5, true, 3600, 0.6).Wob(0, 29, 2.3, 1.2, 5, false, 3800, 0).Hit(0, 1, 0.7, 0.14).Hit(0.4, 0.8, 0.8, 0.1).Hit(0.8, 0.8, 0.8, 0.1);   // it keeps the beat he bounced to
            s.Thump(0.4, 200, 44, 0.04, 0.16, 0.8, 2.6).Thump(0.8, 200, 44, 0.04, 0.16, 0.7, 2.6).Horns(0, 0.3, 1.2, F3, C4, Ab4).Horns(0.4, 0.14, 0.9, F3, C4, Ab4).Signature(0, F2, 3, 1).Crowd(0.1, 2, 12, 0.5).Room(0.12, 0.8).Shape(0.5, 7, -2, x => x % 0.4 < 0.3 ? 1 : 0.35).Squash(2.8);
        });

        // ==== Last Word, G minor, a dry beat of 0.42: he leaves in the middle of it ====
        Def("rap.scratch", -15.5, 0.3, (s, k) => s.Rub(0, 1, D4, (0.07, 2), (0.07, -2), (0.09, 2.6)).Crack(0, 900, 5000, 0.004, 0.4));
        for (int i = 0; i < 4; i++) { int n = i; Def($"rap.kick{n + 1}", -13.5, 0.4, (s, k) => { if (n % 2 == 0) s.Drum(0, 1).Contra(0, n == 0 ? G2 : Bb3 - 12, 0.2, 0.8); else s.Snap(0, 1).Clap(0, 0.4).Stab(0, 0.2, 0.5, 'p', G3, Bb3, D4, F4); s.Add(Ins.Cymbal(s.R, 0.6, 0), 0.105, 0.2).Thump(0, 260, 90, 0.012, 0.03, 0.6).Crack(0, 900, 5000, 0.008, 0.6); }); }
        Def("rap.freeze", -15, 0.5, (s, k) => s.Clap(0, 1).Snap(0, 0.4).Room(0.25, 0.8));
        Def("rap.hush", -24, 0.35, (s, k) => s.Whoosh(0.06 * k, 0.11 * k, 1600, 3400, 1.4, 1, 0.7).Whoosh(0.2 * k, 0.08 * k, 1900, 3600, 1.4, 0.7, 0.7).Heel(0, 0.25, 0.8), true);
        Def("rap.drop", -17, 0.34, (s, k) => s.Tone(0, 1500, 340, 0.32 * k, 9, 0.6, 0, 0.05).Whoosh(0, 0.32 * k, 3000, 420, 1.1, 1.3, 0.95).Tone(0.05 * k, 90, 45, 0.26 * k, 9, 0.6, 1, 0.1), true);
        Struck("rap", -5.5, 2.7, s =>
        {
            s.Quake(49, 1.1, 0.36).Drum(0, 1.4).Boom(0, 1.5, 1.6, 30).Metal(0, 520, 0.2, 0.6).Metal(0, 1240, 0.1, 0.35).Snap(0, 0.9, 1, 0.25).Stab(0, 0.8, 1.5, 'a', G2, G3, D4, F4, Bb3 + 12).Horns(0, 0.6, 1, G2, G3, D4);
            s.Squeal(0.18, D5 + 12, 1.1, 0.2, -3).Thump(0.42, 220, 62, 0.03, 0.12, 0.8, 2.2).Metal(0.42, 640, 0.09, 0.35).Thump(0.63, 220, 70, 0.025, 0.08, 0.5, 2).Metal(0.63, 700, 0.06, 0.2);   // it bounces, on the beat
            s.Signature(0, G2, 3, 0.9).Rub(0.84, 0.5, D4, (0.09, 2), (0.12, -2.4)).Crowd(0.15, 1.8, 10, 0.45).Room(0.22, 0.88).Shape(2, 4, -3, x => x < 0.42 ? 1 : 0.6 * Math.Exp(-(x - 0.42) / 0.5) + 0.12).Squash(2.7);
        });

        // ==== Garbage Day, A major with dirt: six sixteenths off the walls, a whistle, and the street comes down ====
        double[] zip = { A4, Cs5, E5, D5, Cs5 + 5, A5 }; for (int i = 0; i < 6; i++) { int n = i; Def($"punk.zip{n + 1}", -14.5 + 0.2 * n, 0.24, (s, k) => s.Tone(0, 500 + 90 * n, 1700 + 160 * n, 0.07, 0.05, 0.6, 1).Whoosh(0, 0.09, 1500, 5200, 1.5, 0.8, 0.5).Power(0, zip[n] - 24, 0.12, 0.7, 0, 0.3).Clavi(0, zip[n], 0.06, 0.7).Claw(0.07, 0.4, 1.1).Tin(0.13, 260 + 40 * n, 0.4, 0.03).Snr(n % 2 == 1 ? 0 : 0.07, 0.35)); }
        Def("punk.whistle", -17, 0.42, (s, k) => s.Tone(0, 1500, 2350, 0.11, 9, 0.8, 0, 0.012).Tone(0.14, 2500, 1650, 0.24, 9, 0.9, 0, 0.012, 0.012).Whoosh(0, 0.38, 2200, 2000, 2.5, 0.25, 0.4));
        Def("punk.dumpster", -13.5, 0.62, (s, k) => { double t = 0; for (int i = 0; t < 0.53 * k; i++) { double u = t / (0.55 * k); s.Tin(t, 170 + 18 * (i % 3), 0.25 + 0.6 * u, 0.035).Thump(t, 150, 70, 0.012, 0.025, 0.3 + 0.5 * u); t += (0.075 - 0.035 * u) * k; } s.Whoosh(0, 0.56 * k, 200, 1500, 0.7, 1.5, 0.95).Fizz(0, 0.54 * k, 0.5).Power(0, A2, 0.5 * k, 0.5, 5, 9); }, true);
        Def("punk.crash", -11.5, 0.6, (s, k) => s.Tin(0, 150, 1, 0.12).Tin(0.01, 233, 0.7, 0.1).Bang(0, 0.8, 0.04, 110).Junk(0.03, 0.4, 9, 0.6).Power(0, E2 + 0, 0.18, 0.8, 0, 0.3));
        Struck("punk", -6.5, 2.6, s =>
        {
            s.Quake(55, 1, 0.3).Bang(0, 1.1, 0.09, 95).Boom(0, 1.2, 1.2, 28).Bang(0.07, 0.7, 0.06, 130).Bang(0.15, 0.6, 0.05, 150).Power(0, A2, 2, 1.2, 0, 0.7).Power(0.004, A1, 2, 0.8, 0, 0.7).Power(0.01, A3, 1.6, 0.4, 0, 0.5);
            s.Tin(0, 160, 1, 0.3).Tin(0.07, 210, 0.7, 0.25).Junk(0.1, 1.8, 34, 0.75).Beater(0, 1.1).Snr(0, 0.9).Hey(0.02, A3, 0.5, 0.6, 9, 1).Whoosh(0.02, 1.9, 1800, 300, 0.6, 1, 0.05).Signature(0, A2, 4, 0.8).Tin(1.5, 330, 0.4, 0.1).Room(0.16, 0.82).Shape(0, 4, 3).Squash(2.8);   // and the lid, last of all
        });

        // ==== Dear Diary, B minor, in three: the only one that never raises its voice before the end ====
        Def("owl.moon", -19, 2.4, (s, k) => { foreach (double m in new[] { B2, Fs4 - 12, B3, D4 }) s.Bowing(0, m, 2.2, 0.5, 0.5, false, 0.5); s.Toll(0.05, B2 + 12, 1.6, 0.15); });
        double[] waltz = { B4, D5, Fs5 }; for (int i = 0; i < 3; i++) { int n = i; Def($"owl.waltz{n + 1}", -14.5, 0.75, (s, k) => { s.Plume(0, 0.32, 900 + 150 * n, 3400 + 300 * n, 0.9, 0.3).Metal(0.08, 2300 + 180 * n, 0.09, 0.3).Str(0.04, waltz[n], 0.5, 0.8).Keys(0.04, 0.5, 0.5, n == 0 ? new[] { B2, B3 } : new[] { D4, Fs4, B3 }).Thump(0.08, 190, 70, 0.02, 0.06, 0.8); s.Room(0.2, 0.86); }); }
        Def("owl.apex", -19, 0.75, (s, k) => s.Bowing(0, Fs5, 0.62, 0.7, 0.2, true, 0.06).Bowing(0, B4, 0.62, 0.4, 0.2, true, 0.06).Whoosh(0, 0.7, 700, 1300, 0.8, 0.9, 0.5));
        Def("owl.fall", -25, 0.6, (s, k) => { for (int i = 0; i < 6; i++) s.Whoosh(0.085 * i * k, 0.13 * k, 700 + 120 * (i % 3), 1700, 1, 0.7 - 0.06 * i, 0.4); s.Tone(0, Hz(Fs5), Hz(Fs5), 0.5 * k, 0.3, 0.05, 0, 0.05); }, true);
        Def("owl.goodbye", -17, 0.16, (s, k) => s.Thump(0, 260, 110, 0.01, 0.02, 1).Crack(0, 500, 3500, 0.008, 0.9).Paper(0, 0.04, 2, 0.4));
        Struck("owl", -5, 3, s =>
        {
            s.Quake(61.7, 1, 0.3).Blade(0, 1.2, 0.7, 0.25).Blade(0.03, 1, 0.85, 0.22).Heavy(0, 35, 1.6, 0.9).Heavy(0.005, B2, 1.6, 0.9).Toll(0, B2, 2.7, 0.9).Toll(0.13, Fs4 - 12, 2.4, 0.5).Toll(0.26, B3, 2.2, 0.4).Str(0, Fs5, 1.6, 0.6, 1);
            foreach (double m in new[] { B2, Fs4 - 12, B3, D4, Fs4, B4 }) s.Sung(0, m, 1.8, 0.45, 1, 0.02); foreach (double m in new[] { B3, D4, Fs4 }) s.Bowing(0, m, 1.8, 0.5, 0, false, 0.01);
            for (int i = 0; i < 44; i++) s.Whoosh(0.05 + 0.04 * i, 0.14, 900 + 90 * (i * 7 % 13), 2600, 1.2, 0.5 * (1 - i / 60.0), 0.35); s.Signature(0, B2, 3, 0.7).Nave(0.25, 2).Shape(-4, -3, 3, x => x < 1.14 ? 0.35 + 0.65 * Math.Exp(-(x % 0.38) / 0.16) : 0.35).Squash(3.4);
        });

        // ==== Costume Change, A major: five steps of the hook, a breath, and the chord they were climbing to ====
        var kit = new PopKit(10977);
        Def("pop.countin", -19, 0.14, (s, k) => s.Add(kit.Snap(1), 0, 1).Add(kit.Snap(1), 0.07, 0.8));
        double[] pose = { A4, B4, Cs5, E5, Fs5 }, under = { A2, A2, 42, 38 + 2, B2 }; for (int i = 0; i < 5; i++) { int n = i; Def($"pop.pose{n + 1}", -13.5, 0.42, (s, k) => s.Thump(0, 210, 80, 0.015, 0.045, 1).Metal(0, 560 + 50 * n, 0.04, 0.25).Glow(0, 0.2, 0.9, 4200, pose[n] - 12, pose[n], pose[n] - 5).Key(0, pose[n], 0.16, 0.8).Clavi(0, pose[n], 0.1, 0.7).Pop(0, under[n], 0.14, 0.7).Star(0, pose[n] + 12, 0.35, 0.16).Add(kit.Clap(1), 0, n % 2 == 1 ? 0.6 : 0.15).Shutter(0.1, 0.3)); }
        Def("pop.hold", -22, 0.55, (s, k) => { for (int i = 0; i < 6; i++) s.Whoosh(0.02 * i, 0.46, 800 + 110 * i, 2300 + 150 * i, 1.6, 0.4, 0.88); s.Tone(0, Hz(E5 + 12), Hz(E5 + 12), 0.5, 9, 0.06, 0, 0.2); });
        Def("pop.all", -12.5, 0.45, (s, k) => { for (int i = 0; i < 5; i++) s.Whoosh(0, 0.155 * k, 600 + 260 * i, 3000 + 420 * i, 1.6, 0.6, 0.94); double t = 0.15 * k; s.Leg(t, 0.9).Clap(t, 0.8).Shatter(t, 0.2, 8, 0.4).Pop(t, E2, 0.14, 0.8).Suck(0.35 * k, 0.18 * k, 0.4, 5000, E4, B4); }, true);
        Struck("pop", -5, 2.7, s =>
        {
            s.Quake(55, 1, 0.28).Boom(0, 1, 0.9, 24).Glow(0, 1.9, 2.2, 5600, A1, A2, E3, A3, Cs4, E4, A4, Cs5, E5).Aah(0, A4, 1.3, 0.6).Aah(0, Cs5, 1.3, 0.5).Aah(0, E5, 1.3, 0.45).Horns(0, 0.5, 1, A3, Cs4, E4, A4).Add(kit.Clap(1), 0, 1).Add(Ins.Cymbal(s.R, 1, 2), 0, 0.35);
            double[] run = { A4, Cs5, E5, A5, Cs5 + 12, E5 + 12 }; for (int i = 0; i < 6; i++) s.Star(0.08 + 0.07 * i, run[i], 0.5, 0.4).Key(0.08 + 0.07 * i, run[i], 0.14, 0.4);
            s.Glitter(0.1, 2.2, 60, 0.5, 78, 97).Signature(0, A2, 4, 0.9).Crowd(0.1, 2.2, 16, 0.7).Room(0.15, 0.84).Shape(-4, -3, 7).Squash(2.7);
        });

        // ==== Greatest Hits, B minor, eight beats of 0.17: one from everybody, and then his own name under it ====
        Def("mantis.needle", -20, 0.3, (s, k) => { s.Thump(0, 170, 80, 0.012, 0.025, 0.9).Crack(0.01, 1200, 5500, 0.005, 0.9); for (int i = 0; i < 6; i++) s.Crack(0.04 + 0.04 * i + 0.01 * s.R.NextDouble(), 1500, 6000, 0.002, 0.3); });
        var beat = new Action<S>[]
        {
            s => s.Chug(0, 35 + 12, 1).Guitar(0, B2, 0.16, 0.6).Metal(0, 500, 0.05, 0.4), s => s.Zap(0, 4600, 400, 0.03, 0.15, 0.7, 6000).Pluck(0, B4, 0.14, 0.9, 5000).Pluck(0, Fs5, 0.14, 0.6, 5000),
            s => s.Fuzz(0, new[] { B2, Fs4 - 12, D4 }, 0.17, 1, 44, 0, 0.002, 3000), s => s.Wob(0, 35, 0.17, 1.6, 0, true, 3400, 0.5).Hit(0, 0.5), s => s.Snap(0, 0.9).Stab(0, 0.16, 0.9, 'p', B3, D4, Fs4, A4).Rub(0.02, 0.4, Fs4, (0.1, 2.4)),
            s => s.Power(0, B2, 0.17, 1, 0, 0.3).Hey(0, B3, 0.12, 0.4, 5).Tin(0, 240, 0.4, 0.04), s => s.Str(0, Fs5, 0.17, 1, 1).Heavy(0, B2, 0.16, 0.5).Plume(0, 0.16, 1100, 3400, 0.6), s => s.Glow(0, 0.17, 1.1, 5000, B3, D4, Fs4, B4).Star(0, B5, 0.5, 0.14).Add(kit.Clap(1), 0, 0.6)
        };
        double[] line = { 35, 35, 38, 40, 42, 42, 45, 46 }; for (int i = 0; i < 8; i++) { int n = i; Def($"mantis.beat{n + 1}", -13.2 + 0.1 * n, 0.32, (s, k) => { beat[n](s); s.Claw(0.05, 0.45, 0.95 + 0.03 * n).Pop(0, line[n], 0.12, 0.7).Drum(0, n % 2 == 0 ? 0.6 : 0.25); }); }
        Def("mantis.record", -19, 1.25, (s, k) => { s.Whoosh(0, 1.2, 200, 900, 0.7, 1.2, 0.9).Charge(0, 1.2, B2, B2 + 12, 300, 2600, 0.5, 1.8); for (int i = 0; i < 9; i++) s.Crack(1.2 * Math.Sqrt(i / 9.0), 1500, 6000, 0.002, 0.4); });
        Def("mantis.sign", -14, 0.5, (s, k) => { var a = new Svf(); s.Gen(0, 0.36 * k, x => { double u = x / (0.36 * k); a.P(s.R.Bi(), 1500 + 1500 * Math.Sin(Math.PI * u * 2.2) * (1 - u) + 1400 * u, 5); return a.Band * Math.Min(1, x / 0.015) * Math.Pow(Math.Sin(Math.PI * Math.Min(1, 0.15 + 0.85 * u)), 0.5) * 0.7; }).Blade(0.05 * k, 0.8, 1.05, 0.14).Thump(0.08 * k, 210, 72, 0.02, 0.05, 0.8, 2).Clavi(0.08 * k, A4, 0.1, 0.5); }, true);
        Struck("mantis", -5, 2.8, s =>
        {
            s.Quake(61.7, 1.1, 0.36).Boom(0, 1.2, 1.1, 26).Shatter(0, 1.4, 40, 0.7).Glass(0, Hz(B5), 0.5, 0.3).Metal(0, 247, 0.5, 0.5, 1.01).Claw(0, 0.9, 0.7);
            s.Guitar(0, 35, 2, 0.7, 0, 30).Fuzz(0, new[] { B2, Fs4 - 12, B3 }, 1.8, 0.5, 40, 0, 0.002, 2900, dec: 0.45).Wob(0, 35, 1.8, 1, 5.9, true, 3200, 0.4).Glow(0, 1.6, 1.2, 4800, B2, Fs4 - 12, B3, D4, Fs4, B4).Str(0, B4, 1.4, 0.5, 1).Snr(0, 0.7).Hey(0.01, B3, 0.4, 0.4, 7, 1);   // every one of them, and gold on top
            double[] fan = { Fs4, B4, D5, Fs5 }; for (int i = 0; i < 4; i++) s.Horns(0.17 * i, i == 3 ? 1.1 : 0.13, 1, fan[i], fan[i] - 5, fan[i] - 12); s.Signature(0, B2, 3, 0.9).Rub(1.7, 0.35, Fs4, (0.12, 1.8), (0.25, -1.2)).Room(0.16, 0.85).Shape(2, 3, 1, x => x < 0.95 ? 1 : 0.18 + 0.82 * Math.Exp(-(x - 0.95) / 0.05)).Squash(2.8);
        });
        // ==== Funky Explosion, E minor and proud of it, a sixteenth of 0.13: his own band, one beat of nothing, and all of them on the one ====
        const double E1 = 28, G4s = 68;
        Def("funky.ball", -17, 0.42, (s, k) => s.Chain(0, 0.28, 9, 0.7).Creak(0, 0.26, 30, 60, 520, 0.3).Wah(0.02, E4, 0.05, 1, true, 0.15).Wah(0.1, E4, 0.04, 0.8, false, 0.15).Wah(0.17, G4, 0.08, 1, true, 0.15).Star(0.28, B5, 0.2, 0.1));
        double[] run = { E3, G3, A3, Bb3, B3, D4, E4, G4, A4, B4, D5 };
        Def("funky.floor", -13.5, 0.62, (s, k) => { for (int i = 0; i < 11; i++) s.Clavi(0.045 * i, run[i], 0.05, 0.7 + 0.03 * i).Heel(0.045 * i, 0.4, 0.9 + 0.03 * i).Star(0.045 * i, run[i] + 12, 0.14, 0.08); s.Slapped(0, E2, 0.18, 0.8).Slapped(0.26, D2, 0.1, 0.7).Slapped(0.4, E2, 0.12, 0.9).Blade(0.4, 0.7).Thump(0.4, 220, 66, 0.02, 0.06, 1, 2).Clap(0.4, 0.5); });
        Def("funky.headspin", -12.8, 0.66, (s, k) =>
        {
            double p = 0; s.Gen(0, 0.55, x => { p += 118 / (double)SR; return Math.Tanh(Math.Sin(Tau * p) + 0.5 * Math.Sin(Tau * p * 3.01)) * (0.5 + 0.5 * Math.Cos(Tau * 7.7 * x)) * 0.22; });
            for (int i = 0; i < 5; i++) s.Add(Ins.Kick(s.R, 1, false), 0.13 * i - (i > 0 ? 0.01 : 0), i % 2 == 0 ? 0.8 : 0.4).Add(Ins.Cymbal(s.R, 0.8, 1), 0.065 + 0.12 * i, 0.2);
            double[] b = { E2, E3, D3, E2 }; for (int i = 0; i < 4; i++) s.Slapped(new[] { 0, 0.12, 0.25, 0.38 }[i], b[i], 0.1, 1, i is 1 or 2);
            for (int i = 0; i < 3; i++) s.Blade(0.12 + 0.13 * i, 0.6, 1 + 0.08 * i).Thump(0.12 + 0.13 * i, 230, 72, 0.018, 0.045, 0.8, 2).Clavi(0.12 + 0.13 * i, new[] { B4, D5, E5 }[i], 0.06, 0.6);
        });
        Def("funky.kick", -13, 0.36, (s, k) => { for (int i = 0; i < 6; i++) { double m = E4 - 5 + i; s.Horns(0.045 * i, i == 5 ? 0.06 : 0.04, 0.6 + 0.08 * i, m, m - 5, m - 9); } s.Leg(0.02, 0.6).Whoosh(0, 0.28, 600, 3600, 1.1, 0.8, 0.92).Slapped(0, B2 - 12, 0.12, 0.6); });
        Def("funky.sparkle", -12, 0.75, (s, k) => { s.Shatter(0, 0.12, 5, 0.3).Horns(0, 0.16, 1, D4, G4s, B4, Fs5).Clap(0, 0.6).Slapped(0, E2, 0.3, 1).Add(Ins.Kick(s.R, 1, false), 0, 0.8); foreach (double m in new[] { E4, G4s, B4, D5, Fs5 }) s.Bowing(0, m, 0.4, 0.4, 0, false, 0.008); double[] g = { B5, E5 + 12, Fs5 + 12, B5 + 12 }; for (int i = 0; i < 4; i++) s.Star(0.05 * i, g[i], 0.6, 0.35); s.Glitter(0.03, 0.4, 16, 0.4).Wah(0.26, E4, 0.07, 0.6, true, 0.15); });
        Def("funky.hush", -19, 0.4, (s, k) => s.Snap(0, 1, 0.9, 0.06).Add(kit.Snap(1), 0, 0.8).Room(0.2, 0.8), true);
        Def("funky.toss", -24, 0.38, (s, k) => { for (int i = 0; i < 3; i++) s.Whoosh(0.115 * i * k, 0.1 * k, 900 + 180 * i, 2300 + 250 * i, 2, 1, 0.5); s.Metal(0, 2100, 0.05, 0.12).Star(0.16 * k, 95, 0.55, 0.09); }, true);   // and it catches the light
        Struck("funky", -6.2, 2.8, s =>
        {
            s.Quake(41.2, 1.1, 0.4).Tone(0, 58, 41.2, 1.5, 0.6, 1, 1).Add(Ins.Kick(s.R, 1, false), 0, 1.2).Add(Ins.Cymbal(s.R, 1, 2), 0, 0.5).Snr(0, 0.8).Shatter(0.02, 1, 24, 0.4);
            double[] groove = { 0, 0.39, 0.52, 0.65, 0.78, 0.91, 1.04, 1.17, 1.3, 1.43, 1.56 };   // everything breathes with the bass
            // the one, and then the band plays on: slap bass, wah, horns, for as long as it rings
            s.Slapped(0, E1, 0.45, 1.6).Slapped(0, E2, 0.45, 1.6).Pop(0, E3, 0.3, 1).Horns(0, 0.5, 2, E3, B3, D4, G4, B4, E5).Wah(0, E4, 0.5, 1.3, true, 0.4).Signature(0, E2, 3, 1.2);
            foreach (var (t, m, up) in new[] { (0.39, D3, true), (0.52, E2, false), (0.78, G2, false), (0.91, 44.0, false), (1.04, A2, false), (1.17, E3, true), (1.3, D3, true), (1.56, E2, false) }) s.Slapped(t, m, 0.12, 1.1, up);
            foreach (double t in new[] { 0.52, 1.04, 1.56 }) s.Add(Ins.Kick(s.R, 1, false), t, 0.8).Clap(t, 0.6); foreach (double t in new[] { 0.65, 0.78, 1.17, 1.43 }) s.Wah(t, G4, 0.07, 0.8, t < 1, 0.2);
            s.Horns(0.78, 0.09, 1.3, G3, D4, G4, B4).Horns(1.04, 0.09, 1.3, A3, E4, A4, Cs5).Horns(1.56, 0.4, 1.4, E3, D4, G4s, B4, E5).Hey(0.02, E4, 0.5, 0.5, 10, 2).Crowd(0.1, 2.2, 14, 0.6).Glitter(0.1, 1.6, 34, 0.35).Room(0.14, 0.8).Shape(-5, 8, 2, x => x < 0.39 ? 1 : 0.25 + 0.75 * Math.Exp(-(x - groove.Last(t => t <= x)) / 0.07)).Squash(4);
        });
        foreach (var f in fast) f();
    }

    /// <summary>A performance as the game plays it, from its first moment (music left out). The library's volumes: cues 0.9, finisher 1.</summary>
    public static float[] Performance(ShowScore show, bool hurried = false, double seconds = 5.2)
    {
        var o = new float[(int)(seconds * SR)]; double speed = hurried ? ShowSpeed[show.Voice] : 1, from = hurried ? show.ShortFrom : 0, strike = (show.Strike - from) / speed; int pass = 0;
        foreach (var (at, name) in show.Cues)
        {
            string id = "sfx.show." + name + (name == "hawk.pass" ? (++pass).ToString() : ""); if (at < from) continue; double t = (at - from) / speed; double rest = FunkyMonkey.ShowRests.Before(name); if (rest >= 0) FadeAll(o, t, rest);
            var d = hurried ? All.FirstOrDefault(d => d.Name == id + ".fast") : null; Mix(o, Render(d ?? All.First(d => d.Name == id))[0], t, 0.9);
        }
        FadeAll(o, strike, FunkyMonkey.ShowRests.Finisher); Mix(o, Render(All.First(d => d.Name == $"sfx.show.{show.Voice}.struck"))[0], strike, 1); FadeAll(o, hurried ? strike + 0.4 : show.Length, FunkyMonkey.ShowRests.AfterTheShow); return o;
    }
    static void Mix(float[] o, float[] x, double t, double g) { int p = (int)(t * SR); for (int i = 0; i < x.Length && p + i < o.Length; i++) o[p + i] += (float)(x[i] * g); }
    static void FadeAll(float[] o, double t, double sec) { for (int i = (int)(t * SR); i < o.Length; i++) o[i] *= (float)Math.Max(0, 1 - (i / (double)SR - t) / sec); }

    /// <summary>Every finisher is louder than anything else, no two of them are alike, nothing before them comes near, and all of it stands in the key.</summary>
    public static int CheckShows()
    {
        int bad = 0; void Say(string what) { bad++; Console.WriteLine("  FAIL " + what); } double Of(string id, double volume) => Punch(Render(All.First(d => d.Name == id))[0].Select(v => (float)(v * volume)).ToArray());
        double grenade = Of("sfx.punk.grenade", 0.9), closer = Of("sfx.hit.heavy_1", 0.9), grade = Of("sfx.finish.grade.s", 0.9), scene = Voices.Max(v => Of($"sfx.remix.{v}.special_hit", 0.8));
        Console.WriteLine($"the performances (punch in the game: Closer {closer:F1}, grade S {grade:F1}, grenade {grenade:F1}, loudest blow of the pictures {scene:F1})");
        foreach (var d in All.Where(d => d.Name.StartsWith("sfx.show."))) { var x = Render(d)[0]; double peak = ToDb(x.Max(v => Math.Abs(v))), top = Loudest(x), end = 10 * Math.Log10(x.Skip(x.Length - SR / 200).Average(v => (double)v * v) + 1e-12); if (peak > -1.499 || end > top - 28 || Math.Abs(top - d.Db) > 1.5) Say($"{d.Name}: peak {peak:F1}, end {end:F1}, loudest {top:F1} instead of {d.Db:F1}"); }
        var prints = new Dictionary<string, double[]>(); double[] edges = { 40, 80, 160, 320, 640, 1280, 2560, 5120, 9000 };
        foreach (var show in ShowScore.All)
        {
            var x = Render(All.First(d => d.Name == $"sfx.show.{show.Voice}.struck"))[0]; double p = Punch(x), before = 0; var y = Performance(show); before = Punch(y[..(int)((show.Strike - 0.01) * SR)]); double peak = ToDb(y.Max(v => Math.Abs(v))), hurried = ToDb(Performance(show, true).Max(v => Math.Abs(v)));
            // its fingerprint: eight bands in four stretches of time, without the overall loudness
            var f = new List<double>(); for (int b = 0; b < 8; b++) { var h1 = Biquad.HighPass(edges[b]); var l1 = Biquad.LowPass(edges[b + 1]); var z = x.Select(v => l1.P(h1.P(v))).ToArray(); foreach (var (a, e) in new[] { (0.0, 0.15), (0.15, 0.5), (0.5, 1.0), (1.0, 1.8) }) f.Add(10 * Math.Log10(z[(int)(a * SR)..(int)(e * SR)].Average(v => v * v) + 1e-9)); }
            double mean = f.Average(); prints[show.Voice] = f.Select(v => v - mean).ToArray();
            Console.WriteLine($"  {show.Title,-22} finisher {p,6:F1}   loudest before it {before,6:F1}   whole show peaks at {peak,5:F1}, short version {hurried,5:F1}"); if (p < Math.Max(grenade, Math.Max(grade, scene)) + 0.5) Say($"{show.Voice}: something else is as big"); if (before > p - 5) Say($"{show.Voice}: the way there is as loud as the finisher"); if (peak > 0 || hurried > 0) Say($"{show.Voice} clips");
        }
        foreach (string v in Specials)
        {   // the rest of a blow, a little later: a third of the finisher, and still a proper hit
            var x = Render(All.First(d => d.Name == $"sfx.remix.{v}.special_hit"))[0].Select((s, i) => (float)(s * FunkyMonkey.ShowRests.AftershockGain * Math.Max(0, 1 - i / (double)SR / FunkyMonkey.ShowRests.AftershockSeconds))).ToArray(); double big = Punch(Render(All.First(d => d.Name == $"sfx.show.{v}.struck"))[0]), rest = Punch(x) - big; Console.WriteLine($"  aftershock {v,-8}{Punch(x),6:F1}, {rest:F1} dB beside its finisher"); if (rest > -7.5 || rest < -14) Say($"{v}: the aftershock is not about a third");
        }
        var pairs = (from a in prints from b in prints where string.CompareOrdinal(a.Key, b.Key) < 0 select (a.Key + "/" + b.Key, Math.Sqrt(a.Value.Zip(b.Value, (u, v) => (u - v) * (u - v)).Average()))).OrderBy(p => p.Item2).ToArray(); Console.WriteLine("  most alike: " + string.Join(", ", pairs.Take(3).Select(p => $"{p.Item1} {p.Item2:F1} dB"))); if (pairs[0].Item2 < 3) Say("two finishers are too much alike");
        return bad;
    }
}

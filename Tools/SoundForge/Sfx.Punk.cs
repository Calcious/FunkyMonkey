using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Punk Rat, Funky's remixes of him, the returned flask and the sewer. In A like his music. Everything he uses is stolen or broken: tin, chains, matches, bottles, a cheap amplifier, his own teeth.
/// Telegraphs last exactly as long as the attack's full telegraph, but say who they are in the first third of a second, because later links of a chain are announced faster.
/// Impact files of attacks with hit windows start with the blow (once per window; <c>anarchy</c> is one file for all five blows). Attacks without a window start with the attack: the throw comes at 0.10 s (lid, crackers), 0.18 s (grenade).
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>Power chord (root and fifth, octave) through the little amplifier.</summary>
        public S Power(double t, double midi, double dur, double g, double slide = 0, double decay = 9, bool dead = false) => Add(Pnk.Chord(R, new[] { midi, midi + 7.02, midi + 12 }, dur, 34, slide, 5400, dead, decay), t, g);
        public S Shami(double t, double midi, double dur, double g, double bend = 0) => Add(Pnk.Shamisen(R, midi, dur, 0.95, bend), t, g);
        public S Stick(double t, double g) => Add(Pnk.Sticks(R, 1), t, g);
        public S Snr(double t, double g) => Add(Pnk.Snare(R, 1), t, g);
        public S Beater(double t, double g) => Add(Pnk.Kick(R, 1), t, g);
        public S Fizz(double t, double dur, double g, double burn = 0.8) => Add(Pnk.Fuse(R, dur, 1, burn), t, g);
        /// <summary>The rat: a small throat with a lot of sand in it.</summary>
        public S Rat(double t, double dur, double f0, double f1, double g, double v0 = 1500, double v1 = 1100, double rough = 0.38) => Voice(t, dur, f0, f1, v0, v1, g, rough);
        /// <summary>His snicker, through the teeth: hih-hih-hih.</summary>
        public S Snicker(double t, int n, double gap, double g, double f = 560) { for (int i = 0; i < n; i++) Rat(t + i * gap, gap * 0.62, f * (1 - 0.05 * i), f * (0.8 - 0.04 * i), g * (1 - 0.06 * i), 1900, 1500, 0.3).Crack(t + i * gap, 3000, 8000, 0.01, g * 0.22); return this; }
        /// <summary>A dented trash-can lid: many crowded partials, never a clear note.</summary>
        public S Tin(double t, double f, double g, double dec = 0.12) => Metal(t, f, dec, g, 0.62).Metal(t, f * 1.37, dec * 0.7, g * 0.7, 0.8).Crack(t, 1400, 9000, 0.008, g * 0.6).Thump(t, f * 0.6, f * 0.35, 0.012, 0.03, g * 0.4);
        public S Chain(double t, double dur, int n, double g) { for (int i = 0; i < n; i++) Metal(t + dur * (i + 0.6 * R.NextDouble()) / n, 2600 + 1900 * R.NextDouble(), 0.014, g * (0.5 + 0.5 * R.NextDouble())); return this; }
        /// <summary>A firecracker: no body, all snap.</summary>
        public S Bang(double t, double g, double dec = 0.03, double low = 150) => Crack(t, 350, 13000, dec, g).Crack(t, 2500, 13000, 0.005, g * 0.8).Thump(t, low * 2.2, low * 0.5, 0.012, dec * 1.6, g, 3);
        /// <summary>Wordless shout of the gang.</summary>
        public S Hey(double t, double midi, double dur, double g, int voices = 7, int kind = 2) { for (int i = 0; i < voices; i++) Add(Ins.Shout(R, midi + R.Gauss() * 0.25 - (i % 3 == 2 ? 12 : 0), dur, 0.9, kind), t + 0.014 * R.NextDouble(), g * 0.4); return this; }
        /// <summary>Junk falling and rolling: tin, bolts, a tube.</summary>
        public S Junk(double t, double dur, int n, double g) { for (int i = 0; i < n; i++) { double u = Math.Pow(R.NextDouble(), 1.5), w = g * (1 - 0.8 * u); if (i % 3 == 0) Tin(t + u * dur, 330 + 500 * R.NextDouble(), w * 0.6, 0.05); else Metal(t + u * dur, 900 + 2400 * R.NextDouble(), 0.025, w * 0.8).Crack(t + u * dur, 900, 7000, 0.005, w * 0.6); } return this; }
        /// <summary>A pipe: a struck tube with its first harmonics, heard through its mouth.</summary>
        public S Pipe(double t, double f, double dur, double g, double glide = 1) => Tone(t, f, f * glide, dur, dur * 0.4, g, 2, 0.004).Tone(t, f * 2.02, f * 2.02 * glide, dur, dur * 0.3, g * 0.5, 0, 0.004).Tone(t, f * 3.03, f * 3.03 * glide, dur, dur * 0.2, g * 0.35, 0, 0.004).Crack(t, f * 3, f * 9, 0.01, g * 0.5);
        /// <summary>Everything so far pushed into one wall: the peak stays, the body comes up.</summary>
        public S Squash(double drive) { double max = X.Max(v => Math.Abs(v)) + 1e-9; for (int i = 0; i < X.Length; i++) X[i] = (float)Math.Tanh(X[i] / max * drive); return this; }
        /// <summary>Small claws in a hurry.</summary>
        public S Claws(double t, double dur, int n, double g) { for (int i = 0; i < n; i++) Add(Ins.Block(2300 + 900 * R.NextDouble(), 0.8, 0.004), t + dur * (i + 0.35 * R.NextDouble()) / n, g); return this; }
        public S Glass(double t, double f, double g, double dec = 0.09) => Tone(t, f, f, dec * 5, dec, g, 0, 0.0008).Tone(t, f * 2.71, f * 2.71, dec * 3, dec * 0.5, g * 0.5, 0, 0.0008).Crack(t, 4000, 12000, 0.003, g * 0.4);
    }

    /// <summary>Own seed range, so nothing here can change the older files.</summary>
    static void Rats()
    {
        int seed = 5000;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D(id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x; }); }
        const double A1 = 33, A2 = 45, B2 = 47, D3 = 50, E3 = 52, A3 = 57, Cs4 = 61, D4 = 62, E4 = 64, Fs4 = 66, A4 = 69, B4 = 71, Cs5 = 73, E5 = 76, Fs5 = 78, A5 = 81;

        // ---- telegraph and impact, attack by attack ----
        // shk-click goes the switchblade, and he cannot keep a straight face
        Def("sfx.punk.cheap_shot.telegraph", 1, -13, 0.55, (s, v) => s.Whoosh(0, 0.07, 2500, 7500, 2, 0.7, 0.8).Metal(0.07, 3400, 0.05, 1).Crack(0.07, 2500, 12000, 0.006, 1).Metal(0.1, 5100, 0.03, 0.5).Snicker(0.18, 3, 0.11, 0.9));
        Def("sfx.punk.cheap_shot.impact", 2, -11.5, 0.4, (s, v) => s.Whoosh(0, 0.13, 1600 + 300 * v, 7000, 1.7, 1.4, 0.2).Metal(0.01, 3000 + v * 300, 0.06, 0.6).Power(0, A3 + v * 2, 0.1, 0.7, 5, 0.06).Beater(0, 0.6).Rat(0.02, 0.12, 620, 900, 0.5));
        // teeth, chattering faster and faster
        Def("sfx.punk.gnaw.telegraph", 1, -13, 0.45, (s, v) => { for (int i = 0; i < 9; i++) { double at = 0.42 * Math.Pow(i / 9.0, 0.75); s.Add(Ins.Block(1500 + 90 * i, 1, 0.007), at, 0.9).Crack(at, 1800, 7000, 0.004, 0.6); } s.Rat(0, 0.43, 210, 420, 0.75, 900, 1700, 0.6); });
        // three bites and a scratch: once for each of the three windows
        Def("sfx.punk.gnaw.impact", 3, -13, 0.24, (s, v) => { for (int i = 0; i < 3; i++) s.Crack(i * 0.066, 1200, 9000, 0.008, 0.9).Add(Ins.Block(1150 + 170 * ((i + v) % 3), 1, 0.01), i * 0.066, 0.9).Whoosh(i * 0.066, 0.07, 2600 + 300 * v, 5600, 1.8, 0.8, 0.3); s.Rat(0, 0.2, 380 + 50 * v, 300 + 60 * v, 0.6, 1300, 1900, 0.6).Thump(0, 210, 110, 0.01, 0.02, 0.5); });
        // the lid leaves the arm and starts to turn on a finger
        Def("sfx.punk.lid_toss.telegraph", 1, -13, 0.55, (s, v) => { s.Tin(0, 520, 0.9, 0.06); double p = 0; var a = new Svf(); s.Gen(0.04, 0.5, x => { double u = x / 0.5; p += (7 + 17 * u) / SR; double e = Math.Pow(0.5 + 0.5 * Math.Cos(Tau * p), 3); a.P(s.R.Bi(), 1500 + 900 * u, 5); return (a.Band * 1.6 + 0.3 * Math.Sin(Tau * 830 * x) + 0.2 * Math.Sin(Tau * 1237 * x)) * e * (0.35 + 0.65 * u); }); });
        Def("sfx.punk.lid_toss.impact", 2, -12.5, 0.6, (s, v) => s.Whoosh(0.02, 0.22, 700, 3400 + 300 * v, 1.2, 1.4, 0.4).Tin(0.1, 440 + 50 * v, 0.9, 0.09).Rat(0.06, 0.14, 420, 640, 0.6).Whoosh(0.2, 0.38, 2600, 900, 2.5, 0.6, 0.1));
        // a match, then three little fuses catch: fft, fft, fft
        Def("sfx.punk.cherry_bomb.telegraph", 1, -14, 0.5, (s, v) => { s.Whoosh(0, 0.13, 2200, 6500, 0.9, 1.5, 0.75).Crack(0.1, 2500, 11000, 0.03, 0.7); for (int i = 0; i < 3; i++) s.Tone(0.2 + i * 0.09, 1500 * Math.Pow(1.19, i), 2300 * Math.Pow(1.19, i), 0.06, 0.05, 0.6, 1, 0.004).Fizz(0.2 + i * 0.09, 0.3 - i * 0.09, 0.5); });
        Def("sfx.punk.cherry_bomb.impact", 2, -14, 0.6, (s, v) => { s.Whoosh(0, 0.26, 600, 2600 + 200 * v, 1.1, 1.3, 0.4); for (int i = 0; i < 3; i++) s.Tone(0.1 + i * 0.05, 700 + 150 * i, 1700 + 250 * i, 0.16, 0.09, 0.5, 0, 0.004); s.Fizz(0.1, 0.48, 0.45); });
        // a crouch on tin, and up he goes with a squeal
        Def("sfx.punk.dumpster_dive.telegraph", 1, -14, 0.7, (s, v) => { s.Tin(0, 210, 1, 0.08).Tin(0.09, 260, 0.6, 0.05).Rat(0.12, 0.56, 330, 1150, 0.9, 1100, 2100, 0.3).Tone(0.12, 190, 1250, 0.56, 9, 0.3, 1, 0.02, 0.02); s.Whoosh(0.12, 0.58, 400, 3200, 1.3, 1, 0.85); });
        Def("sfx.punk.dumpster_dive.impact", 2, -9.5, 1.1, (s, v) => s.Beater(0, 1).Thump(0, 210, 48, 0.035, 0.12, 1.1, 2.6).Tin(0, 190 + 30 * v, 1, 0.16).Crack(0, 300, 7000, 0.04, 1).Power(0, A2 + 5 * v, 0.3, 0.6, -2, 0.14).Junk(0.05, 0.85, 14, 0.8).Room(0.12, 0.72));
        // rubber on wet stone, one sole after the other, and a roll on the snare
        Def("sfx.punk.street_riot.telegraph", 1, -12.5, 0.65, (s, v) => { for (int i = 0; i < 4; i++) s.Tone(i * 0.13, 1050 + 130 * i, 1500 + 170 * i, 0.085, 0.09, 0.5, 2, 0.008, 0.05); for (int i = 0; i < 12; i++) s.Snr(i * 0.052, 0.12 + 0.045 * i); s.Hey(0.5, E4, 0.12, 0.7, 5); });
        // each dash: a skid, a blow, somebody shouts. The third variation carries the headbutt best, any of them will do
        Def("sfx.punk.street_riot.impact", 3, -11, 0.5, (s, v) => s.Whoosh(0, 0.3, 700 + 150 * v, 4200, 1, 1.7, 0.18).Tone(0, 1700, 1150, 0.09, 0.05, 0.35, 2, 0.004).Beater(0, 0.9).Snr(0, 0.6).Power(0, new[] { A2, B2, D3 }[v], 0.16, 0.8, 0, 0.09).Rat(0.02, 0.16, 520 + 60 * v, 420, 0.5));
        // pop, pop, pop: he shoots the lamps out, and giggles in the dark
        Def("sfx.punk.hide_and_seek.telegraph", 1, -12.5, 0.8, (s, v) => { for (int i = 0; i < 3; i++) s.Tone(i * 0.14, 2600, 900, 0.03, 0.02, 0.6).Shatter(0.02 + i * 0.14, 0.2, 7, 0.7).Thump(0.02 + i * 0.14, 300, 90, 0.01, 0.03, 0.7); s.Tone(0.3, 120, 48, 0.48, 0.25, 0.7, 1, 0.01).Snicker(0.46, 3, 0.1, 0.7, 640); });
        Def("sfx.punk.hide_and_seek.impact", 2, -12.5, 1.0, (s, v) => { s.Claws(0, 0.24, 7, 0.5); double[] at = { 0.22, 0.34, 0.45, 0.55, 0.64 }; for (int i = 0; i < 5; i++) s.Tin(at[i], 250 + 45 * ((i * 2 + v) % 5), i == 4 ? 1 : 0.65, 0.07); s.Snicker(0.74, 2, 0.1, 0.4, 600); });
        // head first into a pipe
        Def("sfx.punk.pipe_run.telegraph", 1, -12.5, 0.7, (s, v) => { s.Claws(0, 0.26, 7, 0.8).Rat(0.04, 0.2, 500, 760, 0.6).Pipe(0.28, 146, 0.4, 0.9, 0.8).Thump(0.28, 200, 90, 0.02, 0.05, 0.8); for (int i = 0; i < 7; i++) s.Pipe(0.34 + 0.05 * i, 420 + 30 * (i % 2), 0.05, 0.3 * (1 - i / 8.0)); });
        Def("sfx.punk.pipe_run.impact", 2, -10.5, 0.7, (s, v) => s.Pipe(0, 180 + 25 * v, 0.3, 0.8, 1.3).Whoosh(0, 0.5, 900, 3600, 0.9, 2, 0.3).Whoosh(0, 0.5, 260, 700, 0.8, 1, 0.3).Rat(0, 0.42, 720 + 60 * v, 520, 0.7, 1500, 1900, 0.4).Beater(0, 0.6).Splash(0.05, 0.4, 0.4));
        // two fingers in his mouth
        Def("sfx.punk.bottle_storm.telegraph", 1, -15.5, 0.7, (s, v) => s.Tone(0, 1900, 3050, 0.17, 9, 0.9, 0, 0.015, 0.004).Whoosh(0, 0.17, 2000, 3100, 5, 0.6, 0.6).Tone(0.22, 2300, 3300, 0.12, 9, 0.9, 0, 0.012).Tone(0.34, 3300, 1750, 0.33, 9, 0.9, 0, 0.004, 0.006).Whoosh(0.22, 0.46, 3000, 1900, 5, 0.6, 0.4));
        // the crew answers three times, just before each row falls
        Def("sfx.punk.bottle_storm.impact", 2, -15, 2.4, (s, v) => { double[] at = { 0.08, 0.93, 1.78 }; for (int i = 0; i < 3; i++) { s.Hey(at[i], E4 + (i == 2 ? 2 : 0) + v, 0.2, 0.8, 8); for (int k = 0; k < 5; k++) s.Glass(at[i] + 0.04 + 0.3 * s.R.NextDouble(), 1500 + 1500 * s.R.NextDouble(), 0.25, 0.04); s.Whoosh(at[i], 0.55, 2600, 700, 1.1, 0.7, 0.3); } });
        // a chain, a match, a chord that cannot wait, and it gets shorter and shorter
        Def("sfx.punk.anarchy_crash.telegraph", 1, -13, 1.0, (s, v) => { s.Tin(0, 300, 0.8, 0.1).Chain(0.02, 0.24, 7, 0.8).Whoosh(0.22, 0.12, 2200, 6500, 0.9, 1.3, 0.8).Fizz(0.3, 0.69, 1, 1).Power(0.04, A2, 0.94, 0.55, 12); for (int i = 0; i < 9; i++) s.Tone(0.3 + 0.68 * Math.Pow(i / 9.0, 0.7), 1050 + 90 * i, 1050 + 90 * i, 0.035, 0.03, 0.55, 2, 0.002); });
        Def("sfx.punk.anarchy_crash.impact", 1, -12, 0.9, (s, v) => { s.Rat(0.02, 0.24, 480, 820, 0.9, 1200, 1900).Whoosh(0.08, 0.35, 420, 2600, 1, 1.8, 0.35).Tin(0.18, 360, 0.7, 0.1); double p = 0; var a = new Svf(); s.Gen(0.18, 0.7, x => { p += 15.0 / SR; double e = Math.Pow(0.5 + 0.5 * Math.Cos(Tau * p), 2); a.P(s.R.Bi(), 1100, 3); return a.Band * e * (1 - x / 0.72); }).Fizz(0.18, 0.71, 0.45); });
        // bolts go one by one, and something enormous begins to lean
        Def("sfx.punk.billboard.telegraph", 1, -11, 1.0, (s, v) => { s.Beater(0, 0.8).Metal(0, 240, 0.25, 1, 0.8).Creak(0.05, 0.94, 11, 60, 260, 1).Tone(0.05, 92, 52, 0.94, 9, 0.5, 2, 0.08); double[] at = { 0.2, 0.46, 0.66, 0.8, 0.9 }; for (int i = 0; i < 5; i++) s.Metal(at[i], 1900 + 330 * i, 0.05, 0.7).Crack(at[i], 2500, 10000, 0.004, 0.6); });
        Def("sfx.punk.billboard.impact", 1, -11.5, 1.05, (s, v) => { s.Rat(0.02, 0.18, 420, 640, 0.6).Beater(0.16, 1).Metal(0.16, 310, 0.3, 1, 0.75).Tin(0.16, 260, 0.6).Creak(0.24, 0.8, 24, 90, 190, 1).Whoosh(0.2, 0.84, 260, 1100, 0.8, 1.8, 0.95); });
        // one, two, three, four
        Def("sfx.punk.anarchy.telegraph", 1, -10.5, 1.2, (s, v) => { for (int i = 0; i < 4; i++) s.Stick(i * 0.27, 1.1).Hey(i * 0.27, new[] { A3, A3, B4 - 12, D4 }[i], 0.13, 0.45 + 0.12 * i, 8).Beater(i * 0.27, 0.5); s.Power(0, A2, 0.8, 0.22, 5).Power(0.81, E3, 0.33, 0.7, 5).Fizz(0.5, 0.66, 0.4); int cut = (int)(1.15 * SR), fade = 320; for (int i = cut - fade; i < s.X.Length; i++) s.X[i] *= Math.Max(0, (cut - i) / (float)fade); });
        // four cuts 0.34 s apart, up he goes at 1.35, and everything he has at 2.01. Counted from the first cut
        Def("sfx.punk.anarchy.impact", 1, -7.5, 3.4, (s, v) =>
        {
            double[] n = { A2, B2, A2, D3 }; for (int i = 0; i < 4; i++) s.Whoosh(i * 0.34, 0.24, 800 + 200 * i, 5200, 1.3, 0.8, 0.2).Power(i * 0.34, n[i], 0.17, 0.42, 0, 0.12).Snr(i * 0.34, 0.35).Beater(i * 0.34, 0.45).Metal(i * 0.34, 2300 + 200 * i, 0.05, 0.25);
            s.Rat(1.35, 0.6, 420, 1200, 0.35, 1100, 2000).Whoosh(1.35, 0.66, 500, 3400, 1.2, 0.5, 0.9);
            s.Boom(2.01, 0.8, 1, 24).Bang(2.01, 1.1, 0.07, 100).Power(2.01, A2, 1.1, 0.9, 0, 0.4).Power(2.01, E3 + 5, 1.0, 0.4, 0, 0.35).Beater(2.01, 1.2).Tin(2.01, 170, 0.8, 0.2).Hey(2.03, A3, 0.4, 0.6, 10, 1).Junk(2.08, 1.1, 20, 0.8).Room(0.16, 0.8);
        });

        // ---- things he throws, things that hide him ----
        // it comes along the floor: a whirr that beats
        Def("sfx.punk.lid", 2, -14, 0.9, (s, v) => { double p = 0, q = 0; var a = new Svf(); var b = new Svf(); s.Tin(0, 380 + 40 * v, 0.4, 0.05).Gen(0, 0.9, x => { double u = x / 0.9; p += (17 + v) * (1 - 0.15 * u) / SR; q += Tau * 88 / SR; double e = Math.Pow(0.5 + 0.5 * Math.Cos(Tau * p), 2), n = s.R.Bi(); a.P(n, 1250 + 250 * e, 4); b.P(n, 3300, 5); return (a.Band * 1.4 * (0.25 + e) + b.Band * 0.7 * e + Math.Sin(q) * 0.3 * (0.5 + 0.5 * e)) * Math.Min(1, x / 0.02) * Math.Pow(1 - u, 0.6); }); });
        Def("sfx.punk.clang", 3, -11, 0.7, (s, v) => s.Tin(0, 470 + 70 * v, 1.2, 0.2).Metal(0, 1330 + 120 * v, 0.14, 0.5).Tin(0.055, 640 + 60 * v, 0.35, 0.05).Beater(0, 0.4));
        // hissing: it lies there. A tick inside it hurries
        Def("sfx.punk.fuse", 2, -17, 1.25, (s, v) => { s.Fizz(0, 1.24, 1, 1); for (int i = 0; i < 12; i++) s.Tone(1.18 * Math.Pow(i / 12.0, 0.72), 3500 + 200 * v, 3100, 0.018, 0.012, 0.35, 1, 0.001); });
        Def("sfx.punk.blast", 3, -9.5, 0.6, (s, v) => s.Bang(0, 1.2, 0.04 + 0.006 * v, 140 + 15 * v).Whoosh(0.01, 0.35, 2200, 400, 0.8, 0.9, 0.06).Crack(0.07 + 0.02 * v, 1500, 11000, 0.006, 0.4).Crack(0.13, 1500, 11000, 0.005, 0.25).Room(0.12, 0.7));
        Def("sfx.punk.scrap", 3, -15, 0.4, (s, v) => s.Metal(0, 1500 + 450 * v, 0.05, 0.9).Crack(0, 1500, 8000, 0.006, 0.6).Metal(0.09 + 0.02 * v, 2100 + 300 * v, 0.03, 0.4).Whoosh(0, 0.2, 1300, 2600, 1.5, 0.5, 0.3));
        // the whole bin shakes, in twos, and something in there squeaks
        Def("sfx.punk.rattle", 2, -13, 0.9, (s, v) => { for (int i = 0; i < 6; i++) { double at = 0.145 * i; s.Tin(at, 205 + 12 * (i % 2) + 14 * v, 0.9, 0.035).Tin(at + 0.052, 290 + 14 * v, 0.6, 0.03); } s.Rat(0.2, 0.09, 1050, 1350, 0.4, 2100, 2500, 0.15).Rat(0.63, 0.11, 1150, 1500, 0.45, 2100, 2500, 0.15); });
        Def("sfx.punk.bin_bomb", 2, -9.5, 1.0, (s, v) => s.Bang(0, 1, 0.055, 110 + 12 * v).Boom(0, 0.4, 0.5, 16).Tin(0, 230 + 25 * v, 1, 0.14).Whoosh(0.01, 0.75, 320, 1500, 0.8, 1.6, 0.15).Tin(0.42, 330, 0.5, 0.08).Junk(0.3, 0.6, 7, 0.45).Room(0.12, 0.72));
        // boing, there he is
        Def("sfx.punk.pop", 2, -11.5, 0.5, (s, v) => s.Tin(0, 340 + 40 * v, 0.9, 0.08).Tone(0, 260, 820 + 60 * v, 0.16, 0.12, 0.7, 1, 0.003, 0.05).Rat(0.04, 0.26, 700 + 80 * v, 980 + 80 * v, 0.9, 1500, 2100, 0.3).Whoosh(0, 0.22, 900, 4600, 1.4, 1, 0.25));
        // naah-nah-nah-nah-naah, with his tongue out
        Def("sfx.punk.laugh", 2, -13.5, 1.0, (s, v) => { double[] at = v == 0 ? new[] { 0, 0.15, 0.3, 0.45, 0.6 } : new[] { 0, 0.12, 0.24, 0.36, 0.58 }, f = v == 0 ? new[] { 620.0, 520, 690, 620, 500 } : new[] { 500.0, 560, 620, 700, 470 }; for (int i = 0; i < 5; i++) s.Rat(at[i], i == 4 ? 0.34 : 0.1, f[i] * 1.05, f[i] * 0.88, 0.95, 2000, 1250, 0.32); });
        // smack, the ear rings, and a squeal goes up and comes down
        Def("sfx.punk.caught", 2, -9, 0.95, (s, v) => { s.Snr(0, 0.9).Beater(0, 0.9).Thump(0, 520, 130, 0.02, 0.05, 0.8, 3).Tin(0, 300, 0.7, 0.1).Rat(0.05, 0.22, 520, 1500, 0.9, 1400, 2400, 0.25).Rat(0.27, 0.42, 1500, 420, 0.8, 2400, 1100, 0.25); for (int i = 0; i < 3; i++) s.Tone(0.1 + 0.09 * i, Hz(new[] { A5, E5 + 12, Cs5 + 12 }[i]), Hz(new[] { A5, E5 + 12, Cs5 + 12 }[i]), 0.3, 0.1, 0.25); s.Tone(0.6, 300, 120 + 15 * v, 0.3, 0.12, 0.6, 1, 0.004, 0.09); });
        // slow and low, thick bubbles that hurry, and pressure behind them
        Def("sfx.punk.geyser_warn", 2, -13, 1.1, (s, v) => { for (int i = 0; i < 15; i++) { double u = Math.Pow(i / 15.0, 0.7), f = 95 + 160 * u + 25 * s.R.NextDouble(); s.Tone(u * 1.0, f, f * 1.9, 0.085, 0.07, 0.5 + 0.5 * u, 1, 0.01); } s.Whoosh(0, 1.1, 140, 520, 1, 1.5, 0.97).Tone(0, 52, 84, 1.09, 9, 0.35, 1, 0.1, 0.05); });
        Def("sfx.punk.geyser", 2, -10.5, 1.0, (s, v) => s.Thump(0, 160, 42, 0.05, 0.13, 1, 2.4).Whoosh(0, 0.85, 480, 1700 + 200 * v, 0.7, 2, 0.12).Splash(0.02, 0.85, 1).Bubbles(0.05, 0.8, 14, 0.6, 150, 600).Metal(0, 420, 0.1, 0.4));
        // low mouth: two slow knocks on a big pipe, going down. High mouth: four quick ones on a thin pipe, going up
        Def("sfx.punk.pipe_warn_low", 1, -10, 0.66, (s, v) => s.Pipe(0, 165, 0.3, 1.1, 0.92).Pipe(0, 330, 0.26, 0.7, 0.92).Pipe(0.3, 123, 0.36, 1.2, 0.86).Pipe(0.3, 247, 0.3, 0.8, 0.86).Whoosh(0, 0.64, 420, 200, 1, 0.8, 0.8));
        Def("sfx.punk.pipe_warn_high", 1, -11.5, 0.66, (s, v) => { for (int i = 0; i < 4; i++) { double f = 1250 * Math.Pow(1.189, i); s.Tone(i * 0.13, f, f, 0.13, 0.06, 0.9, 1, 0.001).Metal(i * 0.13, f * 1.5, 0.05, 0.6).Crack(i * 0.13, 3000, 11000, 0.004, 0.6); } s.Whoosh(0, 0.64, 1500, 4200, 1.8, 0.5, 0.85); });
        Def("sfx.punk.bottle", 3, -12.5, 0.5, (s, v) => s.Glass(0, 1350 + 260 * v, 0.9, 0.05).Shatter(0.004, 0.35, 12, 0.9).Thump(0, 330, 140, 0.01, 0.02, 0.4));
        // the biggest noise of the fight
        Def("sfx.punk.grenade", 1, -4, 2.6, (s, v) =>
        {
            s.Bang(0, 1.6, 0.09, 95).Boom(0, 1.5, 1.6, 28).Thump(0, 150, 34, 0.09, 0.3, 1.3, 3.2).Crack(0, 150, 5000, 0.16, 1.3).Power(0, A2 - 5, 1.5, 0.7, -5, 0.5); double[] at = { 0.09, 0.17, 0.23, 0.33, 0.41, 0.55 }; for (int i = 0; i < 6; i++) s.Bang(at[i], 0.75 - 0.08 * i, 0.03, 170 + 20 * i);
            s.Tin(0.02, 150, 1, 0.3).Whoosh(0.02, 1.9, 1700, 160, 0.6, 1.7, 0.05).Junk(0.25, 1.7, 26, 0.7).Tin(1.3, 310, 0.4, 0.12).Room(0.25, 0.86).Squash(2.4);
        });
        Def("sfx.punk.billboard", 1, -7, 2.2, (s, v) => { s.Thump(0, 120, 36, 0.07, 0.24, 1.3, 2.8).Boom(0, 0.8, 1, 16).Crack(0, 180, 3800, 0.12, 1.3).Metal(0, 180, 0.45, 1, 0.8).Metal(0.03, 270, 0.35, 0.8, 0.9).Tin(0.05, 210, 0.8, 0.25).Rubble(0.05, 1.2, 18, 0.8).Junk(0.15, 1.6, 16, 0.6); for (int i = 0; i < 5; i++) s.Metal(0.2 + i * 0.17, 380 + 90 * (i % 3), 0.12, 0.45); s.Room(0.18, 0.82); });
        // yoink: a finger up the string, a cork, a glug, and he is so pleased with himself
        Def("sfx.punk.steal", 1, -10, 0.95, (s, v) => s.Tone(0, 380, 1900, 0.13, 9, 0.8, 1, 0.003).Whoosh(0, 0.15, 900, 5200, 1.6, 0.9, 0.8).Crack(0.14, 700, 4500, 0.006, 1).Tone(0.14, 480, 950, 0.05, 0.03, 0.9).Glass(0.2, 2300, 0.5, 0.06).Tone(0.27, 300, 520, 0.07, 0.06, 0.6, 0, 0.008).Tone(0.35, 350, 600, 0.07, 0.06, 0.55, 0, 0.008).Snicker(0.47, 4, 0.105, 1, 660));
        // three gulps, one of them greedy, and no manners
        Def("sfx.punk.drink", 1, -13, 0.9, (s, v) => { double[] at = { 0, 0.15, 0.29, 0.41 }; for (int i = 0; i < 4; i++) s.Tone(at[i], 210 + 35 * i, 430 + 50 * i, 0.085, 0.07, 0.9, 1, 0.01).Thump(at[i] + 0.06, 170, 110, 0.01, 0.02, 0.5); s.Voice(0.58, 0.28, 96, 72, 520, 380, 1, 0.5); });
        // the air goes out of him like a balloon, then hah, hah, hah: this is the moment
        Def("sfx.punk.pant", 2, -10.5, 1.5, (s, v) =>
        {
            s.Tone(0, 1750 - 150 * v, 480, 0.42, 9, 0.6, 1, 0.012, 0.045).Whoosh(0, 0.44, 3800, 900, 1.1, 0.8, 0.25);
            for (int i = 0; i < 3; i++) { double t = 0.5 + i * 0.32; s.Whoosh(t, 0.13, 1500, 2800, 2.2, 1.2, 0.7).Tone(t + 0.03, 900, 1250 + 60 * v, 0.09, 9, 0.16, 0, 0.02).Rat(t + 0.14, 0.15, 330 - 30 * i, 215 - 20 * i, 1, 1250, 780, 0.6).Whoosh(t + 0.14, 0.16, 1500, 800, 0.9, 1.1, 0.15); }
        });
        // chewing, a bubble, and pop
        Def("sfx.punk.gum", 2, -14, 0.75, (s, v) => s.Tone(0, 280, 180, 0.05, 0.04, 0.5, 1, 0.01).Crack(0.01, 900, 3500, 0.012, 0.4).Tone(0.14, 300 + 30 * v, 720 + 60 * v, 0.42, 9, 0.3, 0, 0.1, 0.02).Whoosh(0.14, 0.42, 900, 2000, 2, 0.4, 0.8).Crack(0.57, 700, 9000, 0.007, 1.5).Tone(0.57, 1250, 380, 0.05, 0.02, 1));
        Def("sfx.punk.crash", 3, -12, 1.15, (s, v) =>
        { // 1 pipe scaffolding, 2 boards and a fence, 3 lamps and an amplifier
            s.Thump(0, 180, 52, 0.03, 0.09, 1, 2.2).Crack(0, 400, v == 1 ? 4500 : 9000, 0.04, 1); if (v == 0) for (int i = 0; i < 7; i++) s.Metal(0.02 + 0.75 * Math.Pow(i / 7.0, 1.2), 340 + 130 * ((i * 3) % 5), 0.16, 0.6 - 0.05 * i, 0.9);
            if (v == 1) { s.Rubble(0.02, 0.7, 14, 0.8); for (int i = 0; i < 6; i++) s.Cane(0.05 + 0.6 * s.R.NextDouble(), 260 + 200 * s.R.NextDouble(), 0.6); s.Chain(0.1, 0.8, 16, 0.5); } if (v == 2) s.Shatter(0, 0.6, 18, 0.8).Power(0.02, A2 + 1, 0.6, 0.5, -7, 0.2).Tin(0.3, 380, 0.5); s.Room(0.15);
        });
        // a pick scrapes down the string, four sticks, and the whole band falls through the floor
        Def("sfx.punk.act_change", 1, -8.5, 2.6, (s, v) => { s.Scrape(0, 0.42, 4200, 700, 150, 0.9, 0.3).Power(0, E3, 0.4, 0.5, -19); for (int i = 0; i < 4; i++) s.Stick(0.45 + i * 0.17, 1).Hey(0.45 + i * 0.17, A3, 0.1, 0.2 + 0.1 * i, 6); s.Power(1.13, A2, 1.2, 1, 0, 0.5).Power(1.13, E3, 1.2, 0.5, 0, 0.5).Beater(1.13, 1.2).Snr(1.13, 0.9).Boom(1.13, 0.9, 0.9, 20).Crack(1.13, 2500, 13000, 0.22, 0.6).Hey(1.13, E4, 0.35, 0.7, 10, 1).Junk(1.2, 1.1, 14, 0.5).Room(0.18, 0.8); });
        // the string snaps, the lid rolls away and lies down; one last bubble, pop. And the tune, on one string
        Def("sfx.punk.defeat", 1, -11.5, 3.6, (s, v) =>
        {
            s.Power(0, A2, 0.9, 0.9, -12, 0.5).Beater(0, 1).Snr(0, 0.7).Rat(0.05, 0.6, 900, 260, 0.6, 1900, 800).Thump(0.68, 180, 60, 0.03, 0.09, 0.9).Tin(0.7, 300, 0.7, 0.1); for (int i = 0; i < 13; i++) s.Tin(0.85 + 0.85 * (1 - Math.Pow(1 - i / 13.0, 1.8)), 400 + 6 * i, 0.4 * (1 - i / 16.0), 0.03);
            s.Tone(1.85, 280, 700, 0.42, 9, 0.35, 0, 0.1, 0.02).Crack(2.28, 700, 9000, 0.007, 1).Tone(2.28, 1250, 380, 0.05, 0.02, 0.7); double[] n = { Fs4, E4, Cs4, A3 }, at = { 2.5, 2.7, 2.84, 3.02 }; for (int i = 0; i < 4; i++) s.Shami(at[i], n[i], 0.45, 0.8); s.Room(0.18, 0.8);
        });
        // small, hoarse and always too fast
        Def("sfx.dialogue.punk", 4, -22, 0.1, (s, v) => s.Rat(0, 0.09, new[] { 430.0, 520, 390, 610 }[v], new[] { 520.0, 430, 460, 540 }[v], 1, new[] { 1300.0, 1900, 1500, 2100 }[v], new[] { 1800.0, 1300, 1100, 1600 }[v], 0.34));

        // ---- Funky's remixes. Files start when the move starts and hold every hit at the times of the spec. Clavinet and pops are his, the bad manners are stolen. ----
        // 0.06 dirt, 0.18 the stab from behind his back
        Def("sfx.remix.punk.cheap_shot", 2, -12.5, 0.45, (s, v) => s.Crack(0.05, 700, 6000, 0.035, 1.1).Whoosh(0.03, 0.12, 700, 3000, 0.8, 1, 0.4).Clavi(0.06, A3, 0.05, 0.6).Whoosh(0.14, 0.12, 2200 + 200 * v, 7500, 1.8, 1.1, 0.4).Metal(0.18, 2900 + 200 * v, 0.05, 0.7).Clavi(0.18, E4 + 5 * v, 0.09, 1).Power(0.18, A3, 0.09, 0.45, 0, 0.06).Pop(0.18, A2, 0.1, 0.7).Beater(0.18, 0.5));
        // six cuts from 0.08, every 0.055
        Def("sfx.remix.punk.gnaw", 2, -12.5, 0.6, (s, v) => { double[] n = { A4, Cs5, A4, E5, Cs5, A5 }; for (int i = 0; i < 6; i++) { double t = 0.08 + i * 0.055; s.Clavi(t, n[i] - (v == 1 && i % 2 == 0 ? 5 : 0), i == 5 ? 0.12 : 0.03, i == 5 ? 1 : 0.7).Crack(t, 1500, 9000, 0.006, 0.6 + 0.05 * i).Whoosh(t - 0.01, 0.06, 2400 + 200 * i, 6500, 1.8, 0.8, 0.3).Add(Ins.Block(1300 + 80 * i, 1, 0.006), t, 0.4); } s.Voice(0.02, 0.36, 240, 330, 700, 1000, 0.4, 0.5).Snr(0.355, 0.5).Pop(0.355, A2, 0.12, 0.6); });
        // round at 0.12, 0.24, 0.36, down in the scrap at 0.54
        Def("sfx.remix.punk.dumpster_dive", 2, -10.5, 1.05, (s, v) => { double[] n = { A4, B4, Cs5 }; for (int i = 0; i < 3; i++) { double t = 0.12 * (i + 1); s.Whoosh(t - 0.05, 0.14, 700 + 200 * i, 3600 + 400 * i, 1.2, 1.2, 0.4).Clavi(t, n[i] + 2 * v, 0.05, 0.7).Crack(t, 1200, 7000, 0.006, 0.4); } s.Tone(0.38, 1300, 320, 0.15, 9, 0.2, 1, 0.01).Beater(0.54, 1.1).Snr(0.54, 0.5).Tin(0.54, 230 + 25 * v, 0.8, 0.12).Power(0.54, A2, 0.25, 0.6, 0, 0.12).Pop(0.54, A1 + 12, 0.16, 0.7).Junk(0.58, 0.42, 9, 0.6); });
        // through, and back, dizzy, and the head
        Def("sfx.remix.punk.street_riot", 2, -10.5, 1.2, (s, v) => { s.Whoosh(0.05, 0.17, 700, 4800, 1.1, 1.4, 0.35).Power(0.1, A2, 0.1, 0.55, 0, 0.07).Clavi(0.1, A4, 0.07, 0.8).Snr(0.1, 0.4).Whoosh(0.25, 0.17, 4800, 800, 1.1, 1.4, 0.35).Power(0.3, B2, 0.1, 0.55, 0, 0.07).Clavi(0.3, B4, 0.07, 0.8).Snr(0.3, 0.4); for (int i = 0; i < 5; i++) s.Tone(0.46 + i * 0.045, 620 + 130 * (i % 2 == 0 ? 0 : 1) + 30 * v, 700, 0.045, 9, 0.35, 1, 0.005); s.Whoosh(0.44, 0.24, 1200, 2600, 2, 1, 0.5).Clavi(0.5, D4 + 12, 0.07, 0.8).Beater(0.72, 1.2).Snr(0.72, 0.9).Cane(0.72, 520, 1, 0.03).Power(0.72, D3, 0.2, 0.8, 0, 0.12).Pop(0.72, A2, 0.14, 0.7).Hey(0.73, E4, 0.13, 0.4, 5).Whoosh(0.76, 0.3, 1400, 2600, 2.5, 0.3, 0.5).Thump(1.1, 420, 240, 0.01, 0.02, 0.3); });
        // a match under the brim, 0.18 it flies, fingers in the ears, 0.60 there goes the hat. It comes back, smoking
        Def("sfx.remix.punk.anarchy", 1, -7.5, 1.7, (s, v) => { s.Whoosh(0, 0.09, 2200, 6500, 0.9, 0.5, 0.8).Fizz(0.07, 0.51, 0.4, 1).Whoosh(0.13, 0.24, 700, 3800, 1.3, 0.7, 0.3).Clavi(0.18, E4, 0.06, 0.5); for (int i = 0; i < 5; i++) s.Tone(0.22 + 0.34 * Math.Pow(i / 5.0, 0.8), 1000 + 130 * i, 1000 + 130 * i, 0.03, 0.03, 0.25, 2, 0.002); s.Bang(0.6, 1.3, 0.065, 105).Boom(0.6, 0.6, 1, 24).Beater(0.6, 1).Power(0.6, A2, 0.6, 0.8, 0, 0.25).Clavi(0.6, A4, 0.16, 0.5).Pop(0.6, A1 + 12, 0.3, 0.6).Bang(0.7, 0.4, 0.02, 200).Bang(0.77, 0.3, 0.02, 230).Junk(0.68, 0.6, 9, 0.4).Room(0.13, 0.78).Whoosh(1.2, 0.2, 2400, 900, 2, 0.2, 0.7).Thump(1.4, 420, 230, 0.01, 0.025, 0.25).Fizz(1.42, 0.25, 0.08, -0.8); });
        // three of these in half a second must not tire anybody: small, quick, dry
        Def("sfx.remix.punk.scurry", 3, -17, 0.2, (s, v) => s.Whoosh(0, 0.13, 900 + 150 * v, 4300 + 300 * v, 1.4, 1.1, 0.25).Claws(0, 0.12, 5, 0.6).Clavi(0, new[] { A4, B4, Cs5 }[v], 0.03, 0.4));
        // mine again: the cork, a run up the strings, and the brass he deserves
        Def("sfx.player.flask_back", 1, -9.5, 1.25, (s, v) =>
        {
            s.Whoosh(0, 0.16, 3600, 900, 1.5, 0.7, 0.4).Crack(0.1, 900, 6000, 0.006, 0.8).Tone(0.1, 420, 760, 0.05, 0.03, 0.6).Glass(0.11, Hz(E5 + 12), 0.4, 0.09); double[] n = { A4, Cs5, E5, Fs5 }; for (int i = 0; i < 4; i++) s.Shami(0.12 + i * 0.06, n[i], 0.12, 0.6).Clavi(0.12 + i * 0.06, n[i], 0.05, 0.4);
            foreach (double m in new[] { A3, E4, A4, Cs5 }) s.Add(Ins.Brass(s.R, m, 0.42, 0.9, false, true), 0.37, 0.4); s.Shami(0.37, A5, 0.6, 0.8, 1).Pop(0.37, A2, 0.35, 0.6).Snr(0.37, 0.25).Tone(0.4, Hz(A5), Hz(A5), 0.7, 0.2, 0.3).Tone(0.46, Hz(E5 + 12), Hz(E5 + 12), 0.65, 0.2, 0.22).Room(0.18, 0.78);
        });

        // ---- the sewer (stereo, circular): sludge under a railing, a pipe that breathes, drops far away ----
        All.Add(new Def("sfx.ambience.sewer", -27, true, () => Amb(16, 5900, (s, side) =>
        {
            var low = new Svf(); var mid = new Svf(); var pipe = new Svf(); double T = 16; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            Run(x, true, v => { double t = (k++ % x.Length) / (double)SR, w = 0.75 + 0.25 * Math.Sin(Tau * t * 3 / T + side * 1.4) * Math.Sin(Tau * t * 7 / T); low.P(v, 170 + 40 * w, 0.8); mid.P(v, 620 + 240 * Math.Sin(Tau * t * 5 / T + side * 2), 1); pipe.P(v, 118, 14); return low.Band * 0.55 * w + mid.Band * 0.24 * w + pipe.Band * 0.9 * (0.5 + 0.5 * Math.Sin(Tau * t * 2 / T)); });
            for (int i = 0; i < 34; i++) { double f = 130 + 330 * n.NextDouble(); s.Tone(n.NextDouble() * T, f, f * 1.8, 0.09, 0.06, 0.05 + 0.08 * n.NextDouble(), 0, 0.01); }
            var both = new Random(53); for (int i = 0; i < 13; i++) { double t = both.NextDouble() * T, pan = both.NextDouble(), m = 78 + both.Next(18); s.Add(Pnk.Drip(m, 1), t, 0.09 * (side == 0 ? 1 - pan : pan) + 0.015); }
            for (int i = 0; i < 3; i++) s.Metal((i + 0.3 + 0.4 * n.NextDouble()) * T / 3, 230 + 90 * i, 0.25, 0.03); s.Room(0.65, 0.89);
        })));
    }
}

using static SoundForge.Dsp;
using Neon = SoundForge.Pop;
namespace SoundForge;

/// <summary>
/// Everything Electro Pop Flamingo does, in E major like her songs. She fights with her heels: a click on glass is always her, a chord that is sucked in backwards means light is about to go on, and a bright star means it is on.
/// Warnings climb and stop, blows fall. Kicks have files of their own (kick_1 to kick_3), because their rhythm belongs to the fight: each file holds one kick only.
/// Files of an attack start with its first swing, or with the attack if it has none; the times are those of ElectroPopFlamingoContent. Nothing here is loud above 8 kHz.
/// Also here: the Glow Sticks, the parade float, and the stones of the owl's bridge.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>One wordless syllable of hers, dead on its note.</summary>
        public S Aah(double t, double midi, double dur, double g, double open = 1, double from = -2) => Add(Neon.Vox(R, midi, dur, 0.9, open, from), t, g);
        public S Star(double t, double midi, double g, double ring = 0.3) => Add(Neon.Glass(R, midi, 0.6, 0.9, ring), t, g);
        public S Key(double t, double midi, double dur, double g, double cut = 4200) => Add(Neon.Pluck(R, midi, dur, 0.95, cut), t, g);
        /// <summary>A chord on her stack of saws.</summary>
        public S Glow(double t, double dur, double g, double cut, params double[] midi) { foreach (double m in midi) Add(Neon.Super(R, m, dur, 0.95, cut, 0.12, 0.3), t, g / Math.Sqrt(midi.Length)); return this; }
        /// <summary>The same chord backwards: it ends exactly at the given time.</summary>
        public S Suck(double end, double dur, double g, double cut, params double[] midi) { foreach (double m in midi) { var x = Neon.Super(R, m, dur, 0.95, cut, dur * 0.35, 0.1, 0.002, 0.01); Add(Neon.Flip(x[..Math.Min(x.Length, (int)(dur * SR))]), end - dur, g / Math.Sqrt(midi.Length)); } return this; }
        /// <summary>A heel on a glass floor.</summary>
        public S Heel(double t, double g, double f = 1) => Add(Ins.Block(1450 * f, 1, 0.007), t, g).Thump(t, 300 * f, 150 * f, 0.008, 0.016, g * 0.5).Tone(t, 2350 * f, 2350 * f, 0.1, 0.02, g * 0.12);
        /// <summary>A long leg with a blade of light on it: air, a line of light that drops, and the boot.</summary>
        public S Leg(double t, double g, double f = 1, double reach = 1) => Whoosh(t, 0.2 * reach, 900 * f, 4600 * f, 1.4, g * 1.1, 0.25).Zap(t, 2300 * f, 420 * f, 0.035, 0.14 * reach, g * 0.4, 5200).Thump(t, 230 * f, 72, 0.018, 0.055 * reach, g * 0.9).Crack(t, 900, 6500, 0.007, g * 0.6);
        /// <summary>A ribbon of light that follows the boot.</summary>
        public S Ribbon(double t, double dur, double f0, double f1, double g) { double p = 0, q = 0; var lp = Biquad.LowPass(5200); return Gen(t, dur, x => { double u = x / dur, f = f0 * Math.Pow(f1 / f0, u); p += f / SR; p -= Math.Floor(p); q += f * 1.007 / SR; q -= Math.Floor(q); return lp.P(p + q - 1) * Math.Min(1, x / 0.01) * Math.Pow(1 - u, 1.4) * (0.7 + 0.3 * Math.Sin(Tau * 26 * x)) * g * 0.5; }); }
        /// <summary>A shutter: two small clacks and a spring.</summary>
        public S Shutter(double t, double g) => Crack(t, 1400, 7000, 0.004, g).Add(Ins.Block(900, 0.9, 0.006), t, g * 0.8).Crack(t + 0.045, 1200, 6000, 0.005, g * 0.8).Add(Ins.Block(700, 0.8, 0.007), t + 0.045, g * 0.7);
        /// <summary>A handful of glitter.</summary>
        public S Glitter(double t, double dur, int n, double g, double lo = 83, double hi = 100) { int[] scale = { 0, 2, 4, 7, 9 }; for (int i = 0; i < n; i++) { double u = (i + R.NextDouble()) / n; int m = (int)Lerp(lo, hi, R.NextDouble()); while (Array.IndexOf(scale, ((m - 64) % 12 + 12) % 12) < 0) m--; Star(t + dur * u, m, g * (1 - 0.7 * u) * (0.4 + 0.6 * R.NextDouble()), 0.07 + 0.08 * R.NextDouble()); } return this; }
        public S Beat(double t, double g, PopKit k) => Add(k.Kick(1), t, g);
        public S Hands(double t, double g, PopKit k) => Add(k.Clap(1), t, g);
        /// <summary>Tames whatever is above 8 kHz.</summary>
        public S Soft(double hz = 8200) { for (int i = 0; i < 2; i++) { var lp = Biquad.LowPass(hz); Run(X, loop, lp.P); } return this; }
    }

    /// <summary>Own seed range, so nothing here can change the older files.</summary>
    static void Pops()
    {
        int seed = 9000; var kit = new PopKit(9999);
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D(id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x.Soft(); }); }
        const double E2 = 40, A2 = 45, B2 = 47, Cs3 = 49, E3 = 52, Gs3 = 56, A3 = 57, B3 = 59, C4 = 60, Cs4 = 61, Ds4 = 63, E4 = 64, Fs4 = 66, Gs4 = 68, A4 = 69, B4 = 71, C5 = 72, Cs5 = 73, Ds5 = 75, E5 = 76, Fs5 = 78, Gs5 = 80, A5 = 81, B5 = 83, Cs6 = 85, Ds6 = 87, E6 = 88, Gs6 = 92, B6 = 95;

        // ---- telegraph and impact, attack by attack ----
        // three clicks of a heel that get quicker, and a lamp is turned towards you
        Def("sfx.pop.spotlight_step.telegraph", 1, -13.5, 0.45, (s, v) => s.Heel(0, 0.8, 0.9).Heel(0.17, 0.9, 1).Heel(0.29, 1, 1.12).Key(0, B4, 0.12, 0.6).Key(0.17, Cs5, 0.1, 0.65).Key(0.29, E5, 0.14, 0.8).Suck(0.44, 0.4, 0.5, 2600, E4, B4));
        Def("sfx.pop.spotlight_step.impact", 2, -10, 0.6, (s, v) => s.Leg(0, 1.1, 0.95 + 0.07 * v, 1.2).Star(0, E6, 0.45, 0.25).Glow(0, 0.1, 0.8, 3600, E3, B3, E4).Heel(0.012, 0.5, 0.8).Room(0.12, 0.72));
        // and one, and two: the count she dances on
        Def("sfx.pop.flash_dance.telegraph", 1, -13.5, 0.45, (s, v) => s.Add(kit.Snap(1), 0, 0.9).Add(kit.Snap(1), 0.2, 1).Key(0, E5, 0.09, 0.8).Key(0.1, Cs5, 0.08, 0.7).Key(0.2, B4, 0.09, 0.8).Key(0.3, E5, 0.13, 0.95).Whoosh(0.05, 0.4, 500, 3000, 1.2, 0.7, 0.92));
        // the last kick of the three, the slow one that hurts more
        Def("sfx.pop.flash_dance.impact", 2, -9.5, 0.7, (s, v) => s.Leg(0, 1.2, 0.8 + 0.05 * v, 1.4).Ribbon(0, 0.4, Hz(E5), Hz(E4), 0.7).Beat(0, 0.8, kit).Hands(0, 0.7, kit).Glow(0, 0.14, 0.9, 3800, A2 + 12, E4, Cs5).Room(0.12, 0.74));
        double[] kick = { 1, 1.25, 0.85 }, tone = { B4, E5, A4 };
        for (int k = 0; k < 3; k++) { int q = k; Def($"sfx.pop.kick_{q + 1}", 1, -10.5, 0.45, (s, v) => s.Leg(0, 1.1, kick[q]).Ribbon(0, 0.3, Hz(tone[q]), Hz(tone[q] + (q == 1 ? 7 : -5)), 0.7).Key(0, tone[q], 0.1, 0.6).Room(0.08, 0.7)); }
        // she turns on a toe, and pulls all the glitter in the room towards herself
        Def("sfx.pop.glitter_burst.telegraph", 1, -13.5, 0.55, (s, v) => { double[] n = { E5, Fs5, Gs5, B5, Cs6, E6 }; for (int i = 0; i < 6; i++) s.Star(0.012 + 0.08 * i, n[i], 0.45 + 0.08 * i, 0.12); s.Whoosh(0, 0.53, 420, 2600, 1.1, 1, 0.95).Suck(0.54, 0.5, 0.45, 2800, E4, Gs4, B4); });
        Def("sfx.pop.glitter_burst.impact", 2, -10.5, 0.8, (s, v) => s.Thump(0, 220, 60, 0.025, 0.08, 1, 2.2).Whoosh(0, 0.34, 700, 3800, 0.9, 1.2, 0.15).Glow(0, 0.16, 1, 4200, E3, B3, Gs4, E5).Glitter(0.02, 0.5, 12, 0.35).Crack(0, 800, 6500, 0.02, 0.6).Room(0.14, 0.75));
        // the fan: seven ribs, one after the other
        Def("sfx.pop.prism_fan.telegraph", 1, -13.5, 0.6, (s, v) => { for (int i = 0; i < 7; i++) s.Crack(0.04 + 0.05 * i, 1500, 6500, 0.005, 0.7).Star(0.04 + 0.05 * i, new[] { B4, E5, Fs5, Gs5, B5, Cs6, E6 }[i], 0.4, 0.1); s.Whoosh(0, 0.4, 600, 2600, 1.3, 0.8, 0.7).Suck(0.59, 0.4, 0.55, 3000, A3, Cs4, E4, B4); });
        // open, and five hair-thin lines begin to hum. They burn 0.55 s from here: sfx.pop.ray
        Def("sfx.pop.prism_fan.impact", 1, -12, 0.75, (s, v) => { s.Crack(0, 700, 6500, 0.012, 1).Whoosh(0, 0.22, 900, 3200, 1, 1, 0.2).Thump(0, 250, 110, 0.012, 0.03, 0.6).Glow(0, 0.08, 0.7, 3600, E4, B4); double[] n = { E5, Gs5, B5, Ds6, E6 }; for (int i = 0; i < 5; i++) s.Tone(0.05 + 0.03 * i, Hz(n[i]), Hz(n[i]) * 1.01, 0.5 - 0.03 * i, 9, 0.12, 0, 0.3, 0.004); });
        Def("sfx.pop.star_spin.telegraph", 1, -13, 0.6, (s, v) => { double t = 0; for (int i = 0; t < 0.56; i++) { s.Whoosh(t, 0.11, 700 + 160 * i, 1700 + 260 * i, 1.6, 0.6 + 0.07 * i, 0.45); t += 0.115 * Math.Pow(0.86, i) + 0.02; } s.Ribbon(0, 0.58, Hz(E4), Hz(E5), 0.5).Heel(0, 0.7, 0.9); });
        // the whole way across, 28 units at 20 a second. The way back plays it again
        Def("sfx.pop.star_spin.impact", 1, -11.5, 1.4, (s, v) => { s.Spin(0, 1.3, 1500, 15, 12, 2).Spin(0, 1.3, 420, 15, 12, 1.4); for (int i = 0; i < 15; i++) s.Star(i * 0.08, new[] { E5, B5, Gs5, E6, Cs6 }[i % 5], 0.3 * (1 - i / 17.0), 0.08); s.Leg(0, 0.7, 0.9).Fade(0.7, 1.38); });
        // how high she will come: the pitch says it, up or down
        Def("sfx.pop.spin_high", 1, -14, 0.34, (s, v) => s.Key(0, E5, 0.07, 0.8).Key(0.08, B5, 0.07, 0.9).Star(0.16, E6, 0.8, 0.12).Whoosh(0, 0.32, 900, 3200, 1.5, 0.4, 0.8));
        Def("sfx.pop.spin_low", 1, -14, 0.34, (s, v) => s.Key(0, E4, 0.07, 0.9).Key(0.08, B3, 0.07, 1).Key(0.16, E3, 0.14, 1.1).Whoosh(0, 0.32, 1200, 380, 1.3, 0.5, 0.5));
        // act 2: a star comes down on two cables and she sits down on it as if it were a throne
        Def("sfx.pop.follow_spot.telegraph", 1, -12.5, 0.8, (s, v) => { double[] n = { E4, Gs4, B4, E5, Gs5, B5 }; for (int i = 0; i < 6; i++) s.Key(0.07 * i, n[i], 0.12, 0.65 + 0.05 * i); s.Glow(0.42, 0.26, 0.8, 3600, E4, Gs4, B4, E5).Hands(0.42, 0.7, kit).Glitter(0.42, 0.3, 7, 0.3).Room(0.12, 0.74); });
        Def("sfx.pop.follow_spot.impact", 1, -13, 0.7, (s, v) => s.Add(kit.Snap(1), 0, 1).Add(kit.Snap(1), 0.235, 1).Heel(0.117, 0.5).Star(0.235, B5, 0.4).Aah(0.235, B4, 0.18, 0.45).Room(0.1, 0.72));
        // two of her step to the side, and there are three. Three voices, one a third too low
        Def("sfx.pop.copycat.telegraph", 1, -13, 0.7, (s, v) => { for (int i = 0; i < 3; i++) s.Aah(0.02 + 0.17 * i, new[] { E4, Gs4, B4 }[i], 0.12, 0.85).Star(0.02 + 0.17 * i, new[] { E5, Gs5, B5 }[i], 0.35, 0.12); s.Suck(0.69, 0.3, 0.7, 3200, Cs4, E4, Gs4, B4).Buzz(0.38, 0.3, 82, 0.35); });
        Def("sfx.pop.copycat.impact", 1, -12, 0.7, (s, v) => s.Add(kit.Snap(1), 0, 0.9).Glow(0, 0.1, 0.8, 3600, Cs4, Gs4, B4).Whoosh(0, 0.4, 2600, 900, 1, 0.8, 0.12).Ribbon(0, 0.35, Hz(Cs5), Hz(Gs4), 0.5).Ribbon(0.03, 0.35, Hz(Cs5), Hz(E5), 0.5).Room(0.16, 0.76));
        // three big switches somewhere above
        Def("sfx.pop.searchlights.telegraph", 1, -13, 0.7, (s, v) => { for (int i = 0; i < 3; i++) { double t = 0.17 * i; s.Thump(t, 190 - 15 * i, 80, 0.015, 0.045, 0.9).Metal(t, 540 + 60 * i, 0.05, 0.4).Crack(t, 600, 4500, 0.012, 0.7).Tone(t, Hz(new[] { A3, Cs4, E4 }[i]), Hz(new[] { A3, Cs4, E4 }[i]), 0.68 - t, 9, 0.22, 1, 0.12, 0.003); } s.Room(0.2, 0.78); });
        Def("sfx.pop.searchlights.impact", 1, -13, 0.9, (s, v) => s.Whoosh(0, 0.85, 240, 1100, 0.9, 1.3, 0.3).Tone(0, 70, 92, 0.85, 9, 0.5, 1, 0.12).Suck(0.8, 0.5, 0.6, 2600, A3, E4, B4).Fade(0.75, 0.89));
        // a chord that breathes in for a whole second: the biggest thing she can do without leaving the ground
        Def("sfx.pop.starlight_cascade.telegraph", 1, -11.5, 1.0, (s, v) => { double[] n = { A4, Cs5, E5, Gs5, B5, Cs6, E6, Gs6 }; for (int i = 0; i < 8; i++) s.Star(0.1 * i, n[i], 0.3 + 0.05 * i, 0.2); s.Suck(0.985, 0.95, 1.1, 3600, A3, Cs4, E4, Gs4, B4).Aah(0.02, E4, 0.4, 0.4, 0.4).Aah(0.46, A4, 0.46, 0.55, 0.9).Whoosh(0, 0.98, 300, 3400, 1, 0.9, 0.97); });
        // under the three snaps (0.26, 0.99, 1.43 s: sfx.pop.cascade) a bed of light
        Def("sfx.pop.starlight_cascade.impact", 1, -14.5, 2.0, (s, v) => { s.Glow(0, 1.6, 0.8, 1300, A3, Cs4, E4, B4).Glitter(0.1, 1.5, 16, 0.3); s.Fade(1.2, 1.98); });
        // four bars of announcement in a second and a bit: the hook, and the whole room with her
        Def("sfx.pop.supernova_finale.telegraph", 1, -10.5, 1.2, (s, v) => { double[] n = { E5, Cs5, B4, Cs5, E5 }, at = { 0, 0.18, 0.36, 0.48, 0.72 }, d = { 0.15, 0.15, 0.1, 0.2, 0.4 }; for (int i = 0; i < 5; i++) s.Key(at[i], n[i], d[i], 0.9).Glow(at[i], d[i] * 0.8, 0.7, 3600, n[i] - 12, n[i] - 5).Beat(at[i], 0.5, kit); s.Hands(0.72, 0.7, kit).Whoosh(0.2, 0.98, 350, 4200, 1, 1.1, 0.97).Suck(1.19, 0.45, 0.8, 4000, A3, E4, A4, Cs5); });
        // the landing, and the whole stage goes white. The rays that follow are sfx.pop.nova_ray
        Def("sfx.pop.supernova_finale.impact", 1, -7, 2.0, (s, v) => s.Thump(0, 210, 36, 0.06, 0.28, 1.4, 3).Boom(0, 0.9, 0.8, 22).Crack(0, 250, 6500, 0.09, 1.1).Glow(0, 0.9, 1.6, 5200, E2, B2, E3, B3, E4, Gs4, B4, E5).Hands(0, 1, kit).Aah(0, E4, 0.7, 0.5).Aah(0, B4, 0.7, 0.5).Leg(0, 0.8, 0.7).Glitter(0.05, 1.3, 26, 0.45).Whoosh(0.02, 1.5, 4200, 500, 0.7, 1.1, 0.06).Room(0.2, 0.82).Fade(1.1, 1.98));
        // a kick into the sky, and up there something small keeps blinking while it looks for you
        Def("sfx.pop.nova_mark", 1, -14, 1.5, (s, v) => { s.Whoosh(0, 0.45, 500, 4200, 1.1, 1.4, 0.3).Tone(0, 260, 1500, 0.35, 0.3, 0.4, 1, 0.01); for (int i = 0; i < 9; i++) s.Star(0.42 + 0.115 * i, i % 2 == 0 ? E6 : B5, 0.4, 0.06); s.Fade(1.2, 1.48); });
        // it has found you: 0.7 s, falling all the way
        Def("sfx.pop.supernova_finale_land.telegraph", 1, -11, 0.7, (s, v) => s.Star(0, E6, 0.9, 0.2).Star(0.02, Gs6, 0.6, 0.2).Tone(0.04, 1900, 330, 0.65, 9, 0.35, 1, 0.05).Whoosh(0, 0.69, 5200, 700, 1.1, 1.3, 0.95).Suck(0.69, 0.5, 0.8, 3600, E3, B3, E4));
        // everybody look this way
        Def("sfx.pop.paparazzi.telegraph", 1, -13, 0.8, (s, v) => { for (int i = 0; i < 5; i++) s.Shutter(0.1 * i + 0.02 * (i % 2), 0.5 + 0.1 * i); s.Aah(0.36, E5, 0.12, 0.6).Aah(0.52, B4, 0.24, 0.7).Key(0.52, B4, 0.2, 0.6).Tone(0.05, 900, 2100, 0.7, 9, 0.12, 0, 0.3, 0.01); });
        Def("sfx.pop.paparazzi.impact", 1, -14, 0.8, (s, v) => { for (int side = 0; side < 2; side++) s.Buzz(0.02 + 0.07 * side, 0.4, 190 + 60 * side, 0.6).Tone(0.02 + 0.07 * side, 260 + 60 * side, 460 + 90 * side, 0.4, 9, 0.2, 1, 0.05).Shutter(0.46 + 0.09 * side, 0.7); s.Fade(0.6, 0.79); });

        // ---- light and glass ----
        // she is on her way: 0.32 s, and the heel comes last
        Def("sfx.pop.step", 2, -12, 0.36, (s, v) => s.Whoosh(0, 0.26, 700 + 80 * v, 3000, 1.4, 1.1, 0.7).Star(0, B5, 0.7, 0.1).Star(0.07, E6, 0.6, 0.1).Heel(0.235, 0.9, 1.05 + 0.06 * v));
        Def("sfx.pop.star", 3, -14.5, 0.5, (s, v) => { for (int i = 0; i < 4; i++) s.Star(0.018 * i, new[] { E5, B5, Gs5, E6 }[(i + v) % 4], 0.6, 0.12); s.Whoosh(0, 0.32, 1300, 3800, 1.5, 0.9, 0.2).Star(0.34, B6 - 3 * v, 0.35, 0.08); });
        Def("sfx.pop.star_burst", 3, -11.5, 0.5, (s, v) => s.Crack(0, 900, 6500, 0.018, 1).Thump(0, 260, 90, 0.015, 0.05, 0.9).Glow(0, 0.07, 0.7, 4200, new[] { E4, Gs4, B4 }[v], new[] { B4, E5, E5 }[v]).Glitter(0.01, 0.35, 9, 0.5).Room(0.08, 0.7));
        // thin, hot, over at once; five of them in a row climb by themselves
        Def("sfx.pop.ray", 5, -12, 0.32, (s, v) => s.Zap(0, 3400 + 200 * v, 520 + 60 * v, 0.045, 0.24, 0.8, 5600).Key(0, new[] { E5, Fs5, Gs5, B5, Cs6 }[v], 0.09, 0.8).Crack(0, 1200, 6500, 0.008, 0.6).Thump(0, 210, 90, 0.012, 0.035, 0.6));
        Def("sfx.pop.nova_ray", 2, -10.5, 0.7, (s, v) => s.Thump(0, 200, 55, 0.025, 0.1, 1, 2.2).Zap(0, 3000, 240, 0.09, 0.45, 0.7, 5200).Glow(0, 0.2, 0.8, 4200, E3 + 7 * v, B3 + 5 * v, E4 + 7 * v).Whoosh(0, 0.5, 800, 3400, 0.9, 1, 0.12).Room(0.12, 0.75));
        // a copy walks out of her; one is broken
        Def("sfx.pop.copy_out", 2, -13.5, 0.55, (s, v) => { s.Whoosh(0, 0.4, 2400, 700, 1.4, 0.8, 0.2); for (int i = 0; i < 7; i++) s.Key(0.032 * i, E5 + (i % 2 == 0 ? 0 : v == 0 ? 7 : -5), 0.028, 0.6 * (1 - 0.08 * i)); s.Buzz(0.05, 0.4, 110, 0.35, 0.3).Fade(0.35, 0.54); });
        Def("sfx.pop.copy_break", 2, -10.5, 0.7, (s, v) => s.Shatter(0, 0.45, 20, 0.9).Crack(0, 900, 6500, 0.02, 0.9).Thump(0, 280, 100, 0.012, 0.04, 0.8).Aah(0.01, B4, 0.05, 0.6, 1, 0).Key(0.05, Cs5 + v, 0.05, 0.5).Key(0.11, Gs4 + v, 0.05, 0.4).Key(0.17, E4 + v, 0.09, 0.35).Room(0.1, 0.72));

        // ---- the dance floor ----
        // the light jumps to another panel: a relay, and two notes that ask. Heard for the whole act, so it has three pairs
        Def("sfx.pop.panel", 3, -12.5, 0.4, (s, v) => s.Add(Ins.Block(620, 1, 0.01)).Thump(0, 240, 110, 0.012, 0.03, 0.8).Key(0, new[] { E5, B4, Gs4 }[v], 0.09, 0.8).Key(0.1, new[] { B5, E5, E5 }[v], 0.2, 0.95).Star(0.1, new[] { B5, E6, E6 }[v], 0.4, 0.2));
        // you were there. Six of them, and each is higher and louder in company than the one before; the last is the whole room
        double[] step = { E4, Fs4, Gs4, B4, Cs5, E5 };
        for (int k = 0; k < 6; k++)
        {
            int q = k; Def($"sfx.pop.cheer_{q + 1}", 1, -13.6 + 0.7 * q, 1.1 + 0.12 * q, (s, v) =>
            {
                double m = step[q]; Cheer(s, 0.03, 0.95 + 0.12 * q, 5 + 3 * q, 0.35 + 0.08 * q, 0.22); s.Beat(0, 0.6, kit).Hands(0, 0.7, kit).Glow(0, 0.2 + 0.05 * q, 1, 3800, m - 12, m, m + (q is 1 ? 5 : q is 4 ? 3 : q is 2 ? 3 : 4)).Key(0, m, 0.08, 0.9).Key(0.075, m + (q is 1 ? 5 : 3 + (q is 0 or 3 or 5 ? 1 : 0)), 0.08, 0.9).Star(0.15, m + 12, 0.9, 0.3).Glitter(0.15, 0.5, 5 + 3 * q, 0.35);
                if (q == 5) s.Glow(0.15, 0.45, 1, 4600, E3, B3, Gs4, B4, E5).Hands(0.15, 0.7, kit).Hands(0.3, 0.8, kit); if (q == 5) s.Squash(2.2); s.Room(0.1, 0.76).Fade(0.7 + 0.1 * q, 1.08 + 0.12 * q);
            });
        }
        // the light goes on without you
        Def("sfx.pop.miss", 2, -11, 0.7, (s, v) => s.Crack(0, 500, 5500, 0.02, 0.8).Buzz(0, 0.26, 98 - 6 * v, 0.9).Glow(0, 0.2, 0.9, 2400, E3, 53, B3).Key(0.02, C5, 0.14, 0.7).Key(0.17, B4 - 1, 0.24, 0.7).Thump(0, 200, 60, 0.02, 0.08, 0.9));
        // small wheels, a small star, a lot of ambition
        Def("sfx.pop.floorstar", 2, -14, 0.8, (s, v) => { for (int i = 0; i < 10; i++) s.Star(0.07 * i, i % 3 == 0 ? E5 : i % 3 == 1 ? B5 : Gs5, 0.5 * (1 - i / 12.0), 0.05); s.Spin(0, 0.75, 900 + 90 * v, 14, 14, 1.2).Ribbon(0, 0.5, Hz(E4), Hz(B4), 0.35).Fade(0.5, 0.79); });
        // two cables say goodbye, and the throne comes down with the queen on it
        Def("sfx.pop.perch_down", 1, -8, 1.8, (s, v) => { s.Crack(0, 1200, 7000, 0.006, 0.9).Metal(0, 1900, 0.08, 0.7).Crack(0.16, 1200, 7000, 0.006, 1).Metal(0.16, 1500, 0.1, 0.7).Tone(0.2, 1250, 300, 0.34, 9, 0.4, 1, 0.01, 0.02).Aah(0.2, E5, 0.32, 0.8, 1, 5); double t = 0.56; s.Thump(t, 210, 40, 0.05, 0.2, 1.3, 2.8).Crack(t, 250, 6000, 0.06, 1.1).Shatter(t, 0.7, 22, 0.8).Metal(t, 520, 0.2, 0.6).Glow(t, 0.12, 0.8, 3000, E3, B3, F(4)).Glitter(t + 0.2, 0.8, 9, 0.35, 76, 92).Heel(t + 0.62, 0.4, 0.8).Room(0.16, 0.78).Fade(1.3, 1.78); });
        static double F(int octave) => 5 + 12 * (octave + 1);

        // ---- the sky ----
        // three towers of light sweep: a hum as wide as the stage. 2.9 s, as long as the light is out
        Def("sfx.pop.beam", 1, -15.5, 2.9, (s, v) => { for (int i = 0; i < 3; i++) s.Tone(0, Hz(new[] { A2, E3, B3 }[i]) * 1.002, Hz(new[] { A2, E3, B3 }[i]), 2.85, 9, 0.4 - 0.08 * i, 1, 0.15, 0.004); s.Zap(0, 2200, 300, 0.08, 0.3, 0.5, 4800); for (int i = 0; i < 4; i++) s.Whoosh(0.05 + 0.68 * i, 0.7, i % 2 == 0 ? 500 : 1100, i % 2 == 0 ? 1100 : 500, 1.2, 0.9, 0.5); s.Fade(2.4, 2.88); });
        // the fan snaps shut, and 0.25 s later the petals roll
        Def("sfx.pop.cascade", 3, -10, 1.0, (s, v) => { s.Crack(0, 900, 6500, 0.01, 1).Add(Ins.Block(820, 1, 0.012)).Thump(0, 260, 110, 0.012, 0.03, 0.7); double t = 0.25; s.Suck(t, 0.22, 0.6, 3000, A3, E4, B4).Thump(t, 190, 55, 0.03, 0.12, 1, 2.2).Glow(t, 0.16, 0.9, 4200, new[] { A3, E3, B2 + 12 }[v], new[] { Cs4, Gs4, Fs4 }[v], new[] { E5, E5, Ds5 }[v]).Whoosh(t, 0.65, 700, 2400, 0.9, 1.4, 0.15).Glitter(t, 0.55, 12, 0.4, 76, 95); s.Fade(0.7, 0.99); });
        // the record is slowed with a finger, everything shimmers, and it lets go again. 1.6 s, as long as he is slow
        Def("sfx.pop.slow", 1, -12, 1.6, (s, v) => { double p = 0, q = 0; s.Gen(0, 0.7, x => { double u = x / 0.7, f = Hz(E5) * Math.Pow(0.25, u); p += Tau * f / SR; q += Tau * f * 1.498 / SR; return (Math.Tanh(2 * Math.Sin(p)) * 0.4 + 0.3 * Math.Sin(q)) * Math.Min(1, x / 0.01) * Math.Pow(1 - u, 0.6); }).Whoosh(0, 0.8, 2600, 260, 1, 1, 0.12); double[] n = { E5, B4, Gs5, Cs5, B5 }; for (int i = 0; i < 5; i++) s.Star(0.35 + 0.2 * i, n[i], 0.4, 0.4); s.Tone(1.15, Hz(E4), Hz(E5), 0.4, 9, 0.2, 1, 0.25).Nave(0.18, 1.2).Fade(1.35, 1.58); });

        // ---- cameras ----
        // the ring closes for 0.6 s: beeps that hurry, like every camera with a timer
        Def("sfx.pop.camera_warn", 1, -13, 0.6, (s, v) => { double[] at = { 0, 0.18, 0.32, 0.42, 0.49, 0.54 }; for (int i = 0; i < 6; i++) s.Tone(at[i], Hz(B5), Hz(B5), 0.045, 0.02, 0.8, 1, 0.002); s.Tone(0, 700, 2900, 0.59, 9, 0.16, 0, 0.3); });
        Def("sfx.pop.camera", 2, -11, 0.55, (s, v) => s.Shutter(0, 1).Crack(0, 700, 7000, 0.035, 1).Thump(0, 260, 110, 0.014, 0.04, 0.8).Tone(0.02, 2400 + 150 * v, 1300, 0.45, 0.15, 0.22, 0, 0.005).Fade(0.35, 0.54));
        // gorgeous, darling
        Def("sfx.pop.pose_ok", 1, -11.5, 0.7, (s, v) => { double[] n = { E5, Gs5, B5, E6 }; for (int i = 0; i < 4; i++) s.Key(0.055 * i, n[i], i == 3 ? 0.25 : 0.06, 0.85); s.Star(0.165, E6, 0.9, 0.35).Glow(0.165, 0.18, 0.7, 3600, E4, B4).Aah(0.165, E5, 0.22, 0.5).Glitter(0.2, 0.4, 7, 0.35).Room(0.1, 0.74); });
        Def("sfx.pop.spotlight_on", 1, -12, 0.8, (s, v) => s.Thump(0, 210, 80, 0.015, 0.05, 1).Metal(0, 620, 0.06, 0.4).Crack(0, 700, 5000, 0.012, 0.8).Glow(0.02, 0.4, 0.8, 3000, E4, B4, E5).Tone(0.02, 120, 120, 0.7, 0.3, 0.3, 1, 0.02).Star(0.04, B5, 0.4, 0.4).Fade(0.5, 0.79));
        // glass that decides to exist, and to stop
        Def("sfx.pop.platform_on", 2, -18, 0.4, (s, v) => s.Star(0, E5, 0.6, 0.12).Star(0.05, B5 - 3 * v, 0.8, 0.2).Suck(0.06, 0.055, 0.4, 3000, E4, B4).Tone(0.05, Hz(E4), Hz(E4), 0.3, 0.09, 0.4, 1));
        Def("sfx.pop.platform_off", 2, -18, 0.45, (s, v) => s.Star(0, B5 - 3 * v, 0.7, 0.1).Star(0.07, E5, 0.6, 0.14).Whoosh(0, 0.35, 2600, 600, 1.2, 0.6, 0.1).Buzz(0, 0.14, 140, 0.3));
        // scenery of glass, foil and lamps
        Def("sfx.pop.crash", 3, -12, 1.0, (s, v) => { s.Thump(0, 200, 58, 0.025, 0.09, 1, 2.2).Crack(0, 350, 6500, 0.035, 1).Shatter(0.01, 0.6, v == 1 ? 10 : 20, 0.8); if (v == 1) s.Metal(0, 430, 0.16, 0.6).Metal(0.18, 640, 0.09, 0.4); if (v == 2) for (int i = 0; i < 5; i++) s.Buzz(0.06 + 0.13 * i, 0.05, 100, 0.6 - 0.09 * i, 0.9).Crack(0.06 + 0.13 * i, 1500, 6500, 0.006, 0.6); s.Room(0.14, 0.76); });

        // ---- acts ----
        // from bar 7 of her own song: the climb, a held breath, and the drop. The hit is at 0.95
        Def("sfx.pop.act_change", 1, -8, 2.8, (s, v) => { double h = 0.95; double[] n = { B4, Cs5, E5, Fs5, Gs5, B5 }; for (int i = 0; i < 6; i++) s.Key(0.12 * i, n[i], 0.1, 0.7 + 0.05 * i).Add(kit.Snare(0.4 + 0.1 * i, 0.95 + 0.08 * i), 0.12 * i, 0.5); s.Whoosh(0, 0.86, 350, 4600, 1, 1.4, 0.97).Suck(0.92, 0.6, 1, 3800, A3, Cs4, E4, B4); s.Beat(h, 1.1, kit).Boom(h, 0.9, 0.7, 22).Hands(h, 1, kit).Glow(h, 0.35, 1.6, 5000, A2, E3, A3, Cs4, E4, B4, E5).Glow(h + 0.47, 0.9, 1.4, 4200, E2 + 12, B3, E4, Gs4, B4, E5).Beat(h + 0.47, 0.9, kit).Aah(h, E4, 0.4, 0.5).Aah(h, A4, 0.4, 0.5).Aah(h + 0.47, Gs4, 0.8, 0.5).Aah(h + 0.47, B4, 0.8, 0.5).Glitter(h + 0.05, 1.3, 20, 0.35).Room(0.14, 0.78).Fade(1.9, 2.78); });
        // the lights go out on her one by one. A kiss; and the hook comes home, slowly, on a koto
        Def("sfx.pop.defeat", 1, -11, 4.6, (s, v) =>
        {
            s.Thump(0, 210, 48, 0.03, 0.14, 1).Glow(0, 0.4, 1, 3000, A2, E3, C4, E4, B4).Shatter(0.02, 0.5, 12, 0.5).Aah(0.06, C5, 0.5, 0.6, 1, 4); for (int i = 0; i < 5; i++) s.Thump(0.85 + 0.21 * i, 210 - 14 * i, 85, 0.012, 0.035, 0.8 - 0.08 * i).Crack(0.85 + 0.21 * i, 700, 4000, 0.01, 0.5).Metal(0.85 + 0.21 * i, 600 - 40 * i, 0.04, 0.25);
            s.Crack(2.02, 900, 4500, 0.012, 0.8).Thump(2.02, 420, 260, 0.01, 0.015, 0.4).Whoosh(2.06, 0.35, 900, 2400, 1.4, 0.4, 0.2); double[] n = { E5, Cs5, B4, Cs5, E5, Gs5 }, at = { 2.35, 2.62, 2.89, 3.06, 3.4, 3.7 }; for (int i = 0; i < 6; i++) s.Add(Owl.Koto(s.R, n[i], 0.7, 0.8), at[i], 0.9).Star(at[i], n[i] + 12, 0.14, 0.3); foreach (double m in new[] { E3, B3, Gs4 }) s.Add(Owl.Koto(s.R, m, 0.9, 0.7), 3.7 + 0.03 * (m - E3) / 7, 0.6); s.Aah(3.7, B4, 0.6, 0.22, 0.4, 0).Nave(0.25, 1.8).Fade(4.1, 4.58);
        });
        // bright vowels, each dead on a note of the chord
        Def("sfx.dialogue.pop", 5, -21.5, 0.11, (s, v) => s.Aah(0, new[] { E4, Gs4, B4, Fs4, Cs5 }[v], 0.07, 1, new[] { 1, 0.6, 0.85, 0.35, 0.7 }[v], v % 2 == 0 ? -2 : 2).Key(0, new[] { E4, Gs4, B4, Fs4, Cs5 }[v], 0.05, 0.15));

        // ---- Funky's remixes: feet, always turning. The clavinet and the pops are his, the light is hers. From the start of the move ----
        // half a turn, and the leg at 0.16
        Def("sfx.remix.pop.spotlight_step", 2, -11.5, 0.6, (s, v) => s.Whoosh(0, 0.18, 600, 2600, 1.2, 0.7, 0.8).Heel(0.03, 0.4).Leg(0.16, 0.9, 0.95 + 0.06 * v).Clavi(0.16, E4 + 7 * v, 0.1, 0.9).Pop(0.16, E2, 0.14, 0.8).Star(0.16, E6, 0.35, 0.15).Room(0.08, 0.7));
        // left, left, right, tail: 0.10, 0.22, 0.36, 0.56
        Def("sfx.remix.pop.flash_dance", 2, -11.5, 0.95, (s, v) => { double[] at = { 0.1, 0.22, 0.36, 0.56 }, n = v == 0 ? new[] { E4, Gs4, B4, E5 } : new[] { E5, Cs5, B4, E5 }, f = { 1, 1.12, 0.95, 0.75 }; for (int i = 0; i < 4; i++) s.Leg(at[i], 0.65 + 0.12 * i, f[i], 0.8).Clavi(at[i], n[i], 0.08, 0.85).Pop(at[i], new[] { E2, E2, Cs3, A2 }[i], 0.1, 0.6).Ribbon(at[i], 0.2, Hz(n[i]), Hz(n[i] + 5), 0.3); s.Clap(0.56, 0.45).Room(0.08, 0.7); });
        // the ring at 0.18, and at 0.46 everything glitters
        Def("sfx.remix.pop.glitter_burst", 2, -11, 1.1, (s, v) => s.Whoosh(0, 0.24, 700, 3200, 1.2, 0.9, 0.7).Clavi(0.18, B4, 0.08, 0.8).Leg(0.18, 0.6, 1.05).Pop(0.18, E2, 0.12, 0.7).Suck(0.45, 0.2, 0.5, 3200, A3, E4, B4).Crack(0.46, 700, 6500, 0.03, 0.9).Thump(0.46, 230, 58, 0.025, 0.09, 1, 2.2).Glow(0.46, 0.14, 0.9, 4200, A3, E4, Cs5).Clavi(0.46, E5 + 2 * v, 0.14, 0.8).Pop(0.46, A2, 0.18, 0.8).Glitter(0.47, 0.5, 14, 0.4).Room(0.1, 0.73));
        // six turns: every 0.15 s from 0.12, one step up the chord each time
        Def("sfx.remix.pop.star_spin", 2, -11.5, 1.45, (s, v) => { double[] n = v == 0 ? new[] { E4, Gs4, B4, Cs5, E5, Gs5 } : new[] { A3, Cs4, E4, A4, B4, E5 }; for (int i = 0; i < 6; i++) { double t = 0.12 + 0.15 * i; s.Whoosh(t - 0.05, 0.16, 700 + 140 * i, 2200 + 260 * i, 1.3, 0.8, 0.4).Clavi(t, n[i], 0.09, 0.75 + 0.03 * i).Thump(t, 220, 85, 0.014, 0.035, 0.6).Star(t, n[i] + 12, 0.3, 0.12).Pop(t, i % 2 == 0 ? E2 : B2 - 12 + 12, 0.08, 0.5); } s.Ribbon(0.1, 1.0, Hz(E4), Hz(E5), 0.3).Glitter(0.9, 0.4, 6, 0.3).Room(0.08, 0.7); });
        // up out of the light, nothing for a moment, down on one knee at 0.72, five stars at 0.84
        Def("sfx.remix.pop.supernova_finale", 1, -9, 1.75, (s, v) => { s.Whoosh(0.02, 0.34, 450, 3600, 1.1, 1, 0.4).Clavi(0.05, E4, 0.05, 0.6).Clavi(0.12, B4, 0.05, 0.65).Clavi(0.19, E5, 0.09, 0.7).Star(0.4, E6, 0.4, 0.1).Whoosh(0.52, 0.19, 3400, 700, 1.3, 0.9, 0.9); double h = 0.72; s.Thump(h, 230, 40, 0.045, 0.19, 1.3, 2.8).Crack(h, 350, 6500, 0.05, 1).Glow(h, 0.4, 1.2, 4600, E3, B3, E4, Gs4, E5).Clavi(h, E4, 0.16, 0.8).Clavi(h, B4, 0.16, 0.6).Pop(h, E2, 0.3, 0.9).Clap(h, 0.6); for (int i = 0; i < 5; i++) s.Star(0.84 + 0.022 * i, new[] { E5, Gs5, B5, E6, Gs6 }[i], 0.6, 0.25); s.Crack(0.84, 1200, 6500, 0.02, 0.5).Glitter(0.9, 0.6, 12, 0.35).Room(0.14, 0.77); });
        // gone here, there behind you
        Def("sfx.remix.pop.tech_spotlight_step", 2, -17.5, 0.5, (s, v) => s.Whoosh(0, 0.3, 700 + 90 * v, 2600, 1.3, 1, 0.45).Star(0, B4, 0.45, 0.1).Star(0.24, E6, 0.4, 0.14).Clavi(0, E4 + 2 * v, 0.03, 0.25).Heel(0.3, 0.3));

        // ---- Glow Sticks: bent until they crack, and off they go, three at once ----
        Def("sfx.hand.glow_sticks.throw", 3, -21.5, 0.24, (s, v) => { for (int i = 0; i < 3; i++) s.Crack(0.014 * i, 1500, 5500, 0.004, 0.6 - 0.1 * i).Whoosh(0.01 + 0.018 * i, 0.15, 1300 + 260 * i + 90 * v, 3200 + 300 * i, 1.7, 0.7, 0.25); s.Star(0.02, B5 + v, 0.14, 0.05).Fade(0.14, 0.236); });
        Def("sfx.hand.glow_sticks.hit", 4, -18, 0.2, (s, v) => s.Add(Ins.Block(980 + 70 * v, 0.9, 0.007)).Crack(0, 1100, 5500, 0.005, 0.7).Star(0, new[] { E5, Gs5, B5, Cs6 }[v], 0.5, 0.05).Thump(0, 280, 130, 0.01, 0.02, 0.5).Fade(0.12, 0.196));
        Def("sfx.hand.glow_sticks.bounce", 3, -23.5, 0.13, (s, v) => s.Add(Ins.Block(1250 + 110 * v, 0.7, 0.005)).Add(Ins.Block(1050 + 90 * v, 0.4, 0.004), 0.04, 0.6).Crack(0, 1200, 4500, 0.003, 0.3).Fade(0.08, 0.126));

        // ---- the owl's bridge ----
        // a stone that has thought about it: a crack, sand, and then the thing itself is gone
        D("sfx.owl.bridge_crumble", 4, -13.5, v => { var s = new S(0.5, 9301 + v * 977); s.Crack(0, 400, 4200, 0.01, 0.9).Creak(0.01, 0.12, 26, 60, 230 + 20 * v, 0.5).Thump(0.05, 190 + 15 * v, 72, 0.016, 0.05, 1).Crack(0.05, 250, 3600, 0.03, 0.9).Rubble(0.06, 0.32, 9, 0.8).Whoosh(0.05, 0.4, 900, 260, 0.8, 0.6, 0.15).Room(0.1, 0.74).Fade(0.3, 0.49); return s; });

        // ---- places (stereo, circular) ----
        // a studio between two takes: air conditioning, lamps that hum, a hundred people who have been told to be quiet, a camera on rails
        All.Add(new Def("sfx.ambience.studio", -31, true, () => Amb(16, 9500, (s, side) =>
        {
            double W(double u, int k, double at = 0) => Math.Sin(Tau * (k * u + at)); var n = s.R; s.Wind(u => 210 + 20 * W(u, 2, side * 0.2), 0.7, u => 1.1 + 0.1 * W(u, 3, side * 0.2)).Wind(u => 900 + 90 * W(u, 1, side * 0.3), 0.6, u => 0.28 + 0.03 * W(u, 2)).Wind(u => 620 + 60 * W(u, 3, side * 0.2), 1.4, u => 0.3 + 0.16 * W(u, 2, 0.3) + 0.08 * W(u, 5, side * 0.2));
            foreach (var (f, g) in new[] { (100.0, 0.05), (200, 0.02), (300, 0.012) }) for (int i = 0; i < s.X.Length; i++) { double x = i / (double)SR; s.X[i] += (float)(Math.Sin(Tau * f * x + side) * g * (1 + 0.3 * W(x / 16, 2, side * 0.25))); }
            for (int i = 0; i < 46; i++) s.Add(Ins.Shout(n, 52 + n.NextDouble() * 18, 0.12 + 0.2 * n.NextDouble(), 0.3, n.Next(3)), n.NextDouble() * 16, 0.012 + 0.02 * n.NextDouble()); for (int i = 0; i < 7; i++) s.Add(Ins.Block(500 + 900 * n.NextDouble(), 0.6, 0.006), n.NextDouble() * 16, 0.08); s.Buzz(4.2 + side * 0.05, 1.6, 74, 0.05).Buzz(11.5 - side * 0.05, 1.1, 82, 0.05).Room(0.35, 0.84).Soft(6500);
        })));
        // the same people, no longer quiet: a dark room full of them, glasses, and somebody who already shouts. No beat, the song has one
        All.Add(new Def("sfx.ambience.club", -28, true, () => Amb(14, 9600, (s, side) =>
        {
            double W(double u, int k, double at = 0) => Math.Sin(Tau * (k * u + at)); var n = s.R; s.Wind(u => 560 + 90 * W(u, 3, side * 0.2), 0.9, u => 0.9 + 0.2 * W(u, 2, side * 0.2) + 0.1 * W(u, 5)).Wind(u => 1350 + 150 * W(u, 2, side * 0.3), 0.9, u => 0.3 + 0.08 * W(u, 3, 0.2)).Wind(u => 120, 0.8, u => 0.9);
            for (int i = 0; i < 110; i++) s.Add(Ins.Shout(n, 52 + n.NextDouble() * 24, 0.2 + n.NextDouble() * 0.6, 0.3 + 0.4 * n.NextDouble(), n.Next(3)), n.NextDouble() * 14, 0.075); for (int i = 0; i < 12; i++) s.Glass(n.NextDouble() * 14, 1500 + 900 * n.NextDouble(), 0.05, 0.05); s.Room(0.45, 0.86).Soft(6000);
        })));
        // a chrome star on wheels rolls through a tunnel of screens: rubber, a motor that is proud of itself, neon that goes past, and people behind the walls
        All.Add(new Def("sfx.travel.float", -16, true, () => Amb(3, 9700, (s, side) =>
        {
            double W(double u, int k, double at = 0) => Math.Sin(Tau * (k * u + at)); var n = s.R; s.Wind(u => 130 + 14 * W(u, 3), 0.9, u => 1.5 + 0.2 * W(u, 6)).Wind(u => 680 + 120 * W(u, 2, side * 0.3), 0.7, u => 0.6 + 0.1 * W(u, 4, side * 0.1)).Wind(u => 2300 + 300 * W(u, 3, side * 0.3), 1, u => 0.16 + 0.05 * W(u, 2)).Endless(Hz(E2), 4, 1, 0.22);
            for (int i = 0; i < 6; i++) { double t = i * 0.5; s.Whoosh(t + 0.06 * side, 0.4, i % 2 == side ? 700 : 1900, i % 2 == side ? 2100 : 800, 1.3, i % 2 == side ? 0.9 : 0.5, 0.45).Star(t + 0.2 + 0.03 * side, new[] { E5, B4, Gs5, E5, Cs5, B4 }[i], 0.12, 0.12).Thump(t, 130, 62, 0.02, 0.04, 0.5); } for (int i = 0; i < 22; i++) s.Add(Ins.Shout(n, 54 + n.NextDouble() * 20, 0.3 + 0.4 * n.NextDouble(), 0.5, n.Next(3)), n.NextDouble() * 3, 0.06); s.Room(0.25, 0.8).Soft(7000);
        })));
        // stone behind him, all the time: the low roll of tons, arches that break one after the other, sand in the wind. 6 s, so that nobody hears it come round
        All.Add(new Def("sfx.owl.bridge_collapse", -15, true, () => Amb(6, 9800, (s, side) =>
        {
            double W(double u, int k, double at = 0) => Math.Sin(Tau * (k * u + at)); var n = s.R; s.Wind(u => 75 + 10 * W(u, 3), 0.8, u => 2.6 + 0.5 * W(u, 4, side * 0.1) + 0.3 * W(u, 7)).Wind(u => 240 + 50 * W(u, 2, side * 0.2), 0.7, u => 1.2 + 0.3 * W(u, 5, side * 0.2)).Wind(u => 1100 + 200 * W(u, 3, side * 0.3), 0.8, u => 0.35 + 0.1 * W(u, 3));
            for (int i = 0; i < 9; i++) { double t = (i + 0.5 * n.NextDouble()) * 6 / 9, g = 0.6 + 0.4 * n.NextDouble(); s.Thump(t, 150, 40, 0.05, 0.18, g, 2.4).Crack(t, 160, 3600, 0.07, g).Rubble(t + 0.04, 0.9, 12, 0.6 * g); } for (int i = 0; i < 5; i++) s.Creak(0.4 + 1.15 * i + 0.1 * side, 0.3, 20, 45, 170 + 25 * i, 0.3); s.Toll(1.3, 47, 2, 0.05).Toll(4.4, 42, 2, 0.05).Room(0.25, 0.83).Soft(6500);
        })));
        // the studio floor goes dark panel by panel, faster and faster, and then it is not a floor any more
        Def("sfx.pop.floor_out", 1, -8.5, 1.5, (s, v) => { double t = 0; for (int i = 0; i < 6; i++) { s.Thump(t, 220 - 12 * i, 85, 0.013, 0.04, 0.8).Metal(t, 600 - 40 * i, 0.04, 0.3).Key(t, new[] { E5, Cs5, B4, Gs4, Fs4, E4 }[i], 0.06, 0.6); t += 0.1 - 0.011 * i; } s.Thump(0.46, 220, 38, 0.05, 0.2, 1.3, 2.8).Crack(0.46, 250, 6000, 0.07, 1.1).Shatter(0.47, 0.8, 26, 0.9).Aah(0.5, E5, 0.5, 0.35, 1, 5).Whoosh(0.48, 0.95, 1400, 220, 0.7, 1.3, 0.1).Room(0.16, 0.79).Fade(1.0, 1.48); });
    }

    /// <summary>What the player has to rely on in her fight: six cheers that climb, two signs that say high and low, kicks without a second blow inside, a call that is over when the camera flashes; and no whistle above 8 kHz anywhere.</summary>
    public static int CheckPop()
    {
        int bad = 0; void Say(string what, bool ok) { if (!ok) bad++; Console.WriteLine($"  {what,-86}{(ok ? "ok" : "FAIL")}"); } float[] X(string id) => Render(All.First(d => d.Name == id))[0]; Console.WriteLine("the flamingo");
        double Centre(string id) { var x = X(id); var p = Enumerable.Range(40, 56).Select(m => (m, p: Math.Sqrt(Power(x, Hz(m))))).ToArray(); return p.Sum(q => q.m * q.p) / p.Sum(q => q.p); }
        double Note(string id) => Enumerable.Range(52, 26).Select(m => (m, p: Power(X(id), Hz(m)) + 0.7 * Power(X(id), Hz(m + 12)))).MaxBy(q => q.p).m;
        double[] top = Enumerable.Range(1, 6).Select(i => Loudest(X("sfx.pop.cheer_" + i))).ToArray(); Say("cheers grow: " + string.Join(" ", top.Select(v => v.ToString("F1"))), top.Zip(top.Skip(1)).All(p => p.Second > p.First - 0.1) && top[5] > top[0] + 1.5);
        double[] n = Enumerable.Range(1, 6).Select(i => Centre("sfx.pop.cheer_" + i)).ToArray(); Say("cheers climb, middle of their notes: " + string.Join(" ", n.Select(v => v.ToString("F1"))), n[5] > n[0] + 1.5 && n[4] > n[1]);
        double hi = Centre("sfx.pop.spin_high"), lo = Centre("sfx.pop.spin_low"); Say($"high and low are far apart: {hi:F1} and {lo:F1}", hi > lo + 8);
        double warn = X("sfx.pop.camera_warn").Length / (double)SR, slow = X("sfx.pop.slow").Length / (double)SR, land = X("sfx.pop.supernova_finale_land.telegraph").Length / (double)SR; Say($"camera {warn:F2} s, slow motion {slow:F2} s, landing {land:F2} s: as long as what they announce", Math.Abs(warn - 0.6) < 0.01 && Math.Abs(slow - 1.6) < 0.01 && Math.Abs(land - 0.7) < 0.01);
        foreach (string id in new[] { "sfx.pop.kick_1", "sfx.pop.kick_2", "sfx.pop.kick_3", "sfx.pop.spotlight_step.impact", "sfx.pop.star_burst_1", "sfx.pop.ray_1", "sfx.pop.camera_1" }) { string real = All.Any(d => d.Name == id) ? id : id + "_1"; var x = X(real); double max = x.Max(v => Math.Abs(v)); int on = 0; while (Math.Abs(x[on]) < max * 0.1) on++; if (on > SR * 0.006) Say($"{real} begins {on * 1000.0 / SR:F1} ms late", false); }
        string worst = ""; double air = -99; foreach (var d in All.Where(d => d.Name.StartsWith("sfx.pop.") || d.Name.StartsWith("sfx.remix.pop.") || d.Name.StartsWith("sfx.hand.glow"))) { var x = Render(d)[0]; double a = 10 * Math.Log10(Measure.Band(x, 8000, 15000, 9).Average(v => Math.Pow(10, v / 10))) - 10 * Math.Log10(Measure.Band(x, 500, 4000, 9).Average(v => Math.Pow(10, v / 10))); if (a > air) (air, worst) = (a, d.Name); }
        Say($"most of all above 8 kHz: {worst}, {air:F1} dB under its middle", air < -9); return bad;
    }
}

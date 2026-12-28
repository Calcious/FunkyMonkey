using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Combat, interface and ambience sounds, built from a few layers: swept noise, thumps, struck metal and tones.</summary>
public static class Sfx
{
    const double Tau = Math.PI * 2;

    /// <summary>One sound being built. Layers are added at a time offset in seconds.</summary>
    sealed class S
    {
        public readonly float[] X; public readonly Random R; readonly bool loop;
        public S(double sec, int seed, bool loop = false) { X = new float[(int)(sec * SR)]; R = new Random(seed); this.loop = loop; }
        public S Add(float[] s, double t = 0, double g = 1)
        { int p = (int)(t * SR); for (int i = 0; i < s.Length; i++) { int k = p + i; if (loop) k %= X.Length; else if (k >= X.Length) break; X[k] += (float)(s[i] * g); } return this; }
        /// <summary>Generates a layer from time (s) to sample.</summary>
        public S Gen(double t, double dur, Func<double, double> f)
        { var o = new float[(int)(dur * SR)]; int fade = Math.Min(128, o.Length / 4); for (int i = 0; i < o.Length; i++) o[i] = (float)(f((double)i / SR) * Math.Min(1, (o.Length - 1 - i) / (double)fade)); return Add(o, t); }
        /// <summary>Whoosh: band-passed noise gliding between frequencies with a swell shape. peak = position of the loudest point, 0..1.</summary>
        public S Whoosh(double t, double dur, double f0, double f1, double q, double g, double peak = 0.35)
        {
            var v = new Svf(); return Gen(t, dur, x => { double u = x / dur, e = u < peak ? Math.Pow(u / peak, 1.6) : Math.Pow(1 - (u - peak) / (1 - peak), 2.2);
                v.P(R.Bi(), f0 * Math.Pow(f1 / f0, u), q); return v.Band * e * g * 2; });
        }
        public S Thump(double t, double f0, double f1, double drop, double dec, double g, double drive = 1.6)
        { double p = 0; return Gen(t, dec * 6, x => { p += Tau * (f1 + (f0 - f1) * Math.Exp(-x / drop)) / SR; return Math.Tanh(Math.Sin(p) * Math.Exp(-x / dec) * drive) * g * Math.Min(1, x / 0.001); }); }
        public S Crack(double t, double lo, double hi, double dec, double g)
        { var a = Biquad.HighPass(lo); var b = Biquad.LowPass(hi); g *= 0.95 / Math.Sqrt(Math.Min(1, (hi - lo) / 16000)); return Gen(t, dec * 7, x => b.P(a.P(R.Bi())) * Math.Exp(-x / dec) * g * Math.Min(1, x / 0.0004)); }
        /// <summary>Struck metal: inharmonic bar partials, higher ones dying faster.</summary>
        public S Metal(double t, double f, double dec, double g, double spread = 1)
        {
            double[] r = { 1, 2.32, 2.76, 4.25, 5.40, 6.98, 8.93 }; var ph = r.Select(_ => R.NextDouble() * 0.3).ToArray(); var m = r.Select(v => 1 + (v - 1) * spread * (1 + R.Bi() * 0.02)).ToArray();
            return Gen(t, dec * 5, x => { double o = 0; for (int k = 0; k < 7; k++) if (f * m[k] < 14500) o += Math.Sin(Tau * f * m[k] * x + ph[k]) * Math.Exp(-x / dec * (1 + k * 0.45)) / (1 + k * 0.25); return o * 0.35 * g * Math.Min(1, x / 0.0008); });
        }
        /// <summary>Tone gliding from f0 to f1. shape 0 sine, 1 warm (soft odd harmonics), 2 square-ish.</summary>
        public S Tone(double t, double f0, double f1, double dur, double dec, double g, int shape = 0, double att = 0.002, double vib = 0)
        { double p = 0; return Gen(t, dur, x => { double u = x / dur; p += Tau * f0 * Math.Pow(f1 / f0, u) * (1 + vib * Math.Sin(Tau * 7 * x)) / SR; double s = Math.Sin(p); if (shape == 1) s = Math.Tanh(s * 2) * 0.8; if (shape == 2) s = Math.Tanh(s * 6) * 0.6; return s * Math.Exp(-x / dec) * Math.Min(1, x / att) * g; }); }
        /// <summary>Distorted guitar gesture, for the goat: he fights with an instrument.</summary>
        public S Guitar(double t, double midi, double dur, double g, double slide = 0, double drive = 24, bool chord = true)
        {
            Func<double, double> bend = x => Math.Pow(2, slide / 12 * Clamp(x / dur, 0, 1)); var o = Ins.Pluck(R, Hz(midi), dur, 5, 0.08, 0.14, 0.75, 0.06, 0.3, bend);
            if (chord) { var b = Ins.Pluck(R, Hz(midi + 7.02), dur, 5, 0.08, 0.14, 0.75, 0.06, 0.3, bend); for (int i = 0; i < Math.Min(o.Length, b.Length); i++) o[i] += b[i] * 0.8f; }
            var amp = new Amp(drive, 110, 4300); Run(o, false, amp.P); int f = Math.Min(o.Length / 3, 900); for (int i = 0; i < f; i++) o[^(i + 1)] *= i / (float)f; return Add(o, t, g);
        }
        /// <summary>Animal voice: buzzy source through two moving vowel formants.</summary>
        public S Voice(double t, double dur, double f0, double f1, double v0, double v1, double g, double rough = 0.2, double bleat = 0)
        {
            var a = new Svf(); var b = new Svf(); double p = 0, j = 0; return Gen(t, dur, x =>
            {
                double u = x / dur; j += (R.Bi() - j) * 0.02; double f = f0 * Math.Pow(f1 / f0, u) * (1 + j * rough * 2 + bleat * Math.Sin(Tau * 11 * x)); p += f / SR; p -= Math.Floor(p);
                double s = Math.Pow(1 - p, 3) * 2 - 0.5 + R.Bi() * rough; double v = v0 + (v1 - v0) * u; a.P(s, v, 5); b.P(s, v * 2.4 + 300, 6);
                double e = Math.Min(1, x / 0.012) * Math.Pow(Math.Sin(Math.PI * Math.Min(1, 0.25 + u * 0.75)), 0.7) * (1 - bleat * 4 * (0.5 + 0.5 * Math.Sin(Tau * 11 * x))); return Math.Tanh((a.Band + b.Band * 0.6 + a.Low * 0.25) * 2.2) * e * g;
            });
        }
        public S Room(double wet, double size = 0.7)
        { var rv = new Reverb(size, 0.4, 8); if (loop) foreach (var x in X) rv.P(x); for (int i = 0; i < X.Length; i++) { var (a, _) = rv.P(X[i]); X[i] += (float)(a * 4 * wet); } return this; }
    }

    /// <summary>name, loudest 50 ms level in dBFS RMS, stereo loop flag, builder.</summary>
    public record Def(string Name, double Db, bool Loop, Func<S2> Make);
    public record S2(float[][] Ch);
    public static readonly List<Def> All = new();
    static void D(string id, int variations, double db, Func<int, S> make)
    { for (int v = 0; v < variations; v++) { int k = v; All.Add(new Def(variations == 1 ? id : $"{id}_{v + 1}", db, false, () => new S2(new[] { make(k).X }))); } }

    static Sfx()
    {
        int seed = 100;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D(id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x; }); }

        // ---- Funky ----
        Def("sfx.player.swing_light", 3, -17, 0.24, (s, v) => s.Whoosh(0, 0.17, 1300 + v * 220, 4600 + v * 300, 1.8, 1).Whoosh(0.01, 0.12, 5200, 8200, 2.5, 0.35).Metal(0.02, 2900 + v * 170, 0.05, 0.10));
        Def("sfx.player.swing_heavy", 2, -15, 0.45, (s, v) => s.Whoosh(0, 0.34, 420 + v * 70, 2600, 1.3, 1.2, 0.45).Whoosh(0.05, 0.22, 2400, 6500, 2, 0.5).Thump(0.06, 120, 60, 0.05, 0.06, 0.35).Metal(0.08, 2100 + v * 130, 0.12, 0.10));
        Def("sfx.player.dodge", 2, -18, 0.32, (s, v) => s.Whoosh(0, 0.22, 700, 2300 + v * 300, 1.0, 1, 0.25).Crack(0.0, 900, 4200, 0.02, 0.5).Whoosh(0.1, 0.18, 1800, 700, 0.8, 0.45, 0.2));
        Def("sfx.player.evade", 1, -16, 0.75, (s, v) => s.Whoosh(0, 0.25, 900, 6000, 1.6, 0.6, 0.6).Tone(0.02, Hz(76), Hz(76), 0.6, 0.16, 0.5).Tone(0.08, Hz(83), Hz(83), 0.6, 0.2, 0.45).Tone(0.14, Hz(88), Hz(88), 0.55, 0.2, 0.35).Room(0.3));
        Def("sfx.player.jump", 2, -19, 0.2, (s, v) => s.Whoosh(0, 0.16, 500 + v * 60, 1900, 1.1, 0.8, 0.2).Tone(0, 190 + v * 12, 390, 0.12, 0.05, 0.4, 1));
        Def("sfx.player.land", 2, -18, 0.2, (s, v) => s.Thump(0, 190 + v * 15, 75, 0.015, 0.03, 0.6).Crack(0, 500, 2600, 0.018, 0.5));
        Def("sfx.player.footstep", 3, -25, 0.09, (s, v) => s.Thump(0, 300 + v * 25, 150, 0.008, 0.012, 0.3).Crack(0, 900 + v * 150, 3600, 0.009, 0.5));
        Def("sfx.player.hurt", 3, -14, 0.36, (s, v) => s.Thump(0, 200, 70, 0.02, 0.05, 0.8).Crack(0, 600, 5000, 0.025, 0.5).Voice(0.02, 0.24, 390 + v * 45, 230 + v * 20, 1050, 600, 0.8, 0.25));
        Def("sfx.player.flask", 1, -17, 1.0, (s, v) =>
        {
            s.Crack(0, 1200, 6000, 0.008, 0.6).Tone(0, 620, 380, 0.05, 0.02, 0.5); for (int i = 0; i < 4; i++) s.Tone(0.1 + i * 0.095, 240 + i * 45, 430 + i * 60, 0.065, 0.05, 0.55, 0, 0.008);
            int[] n = { 76, 79, 83, 88 }; for (int i = 0; i < 4; i++) s.Tone(0.46 + i * 0.05, Hz(n[i]), Hz(n[i]), 0.45, 0.14, 0.32); s.Room(0.2);
        });
        Def("sfx.player.death", 1, -14, 1.7, (s, v) => s.Thump(0, 180, 45, 0.05, 0.2, 0.9).Crack(0, 400, 4500, 0.06, 0.5).Voice(0.03, 0.5, 420, 150, 1000, 450, 0.7, 0.2).Tone(0.3, Hz(64), Hz(40), 1.1, 0.5, 0.35, 1, 0.05, 0.01).Metal(0.55, 1850, 0.25, 0.3).Metal(0.72, 2050, 0.2, 0.16).Room(0.3, 0.8));

        // ---- contact ----
        Def("sfx.hit.light", 3, -13, 0.22, (s, v) => s.Crack(0, 1100, 8500, 0.016, 1.1).Thump(0, 330 + v * 30, 130, 0.012, 0.028, 0.55).Whoosh(0.005, 0.12, 5200, 1800 + v * 200, 1.5, 0.5, 0.1).Metal(0, 1750 + v * 210, 0.04, 0.25));
        Def("sfx.hit.heavy", 3, -11, 0.6, (s, v) => s.Crack(0, 500, 7500, 0.03, 1.1).Thump(0, 300, 52 + v * 4, 0.035, 0.09, 0.75, 2.4).Crack(0.035, 250, 2200, 0.05, 0.6).Metal(0, 760 + v * 90, 0.14, 0.4).Room(0.15));
        Def("sfx.hit.guard", 2, -13, 0.55, (s, v) => s.Metal(0, 1150 + v * 140, 0.13, 1, 1.03).Metal(0.004, 1730 + v * 90, 0.09, 0.6, 0.97).Crack(0, 2500, 11000, 0.01, 0.9).Thump(0, 180, 95, 0.01, 0.03, 0.5).Room(0.12));

        // ---- Metal Goat: telegraphs rise or wind up; impacts are low and broad ----
        Def("sfx.goat.horn_rush.telegraph", 1, -15, 0.75, (s, v) => s.Voice(0, 0.3, 95, 70, 500, 350, 0.9, 0.6).Crack(0.32, 300, 1800, 0.035, 0.8).Thump(0.32, 130, 55, 0.02, 0.05, 0.7).Crack(0.52, 300, 1800, 0.035, 0.9).Thump(0.52, 140, 55, 0.02, 0.05, 0.8).Whoosh(0.1, 0.6, 250, 900, 1, 0.3, 0.9));
        Def("sfx.goat.horn_rush.impact", 2, -12, 0.7, (s, v) => s.Whoosh(0, 0.45, 260, 1200, 0.9, 1, 0.2).Thump(0, 170, 48, 0.03, 0.1, 1).Thump(0.12, 130, 50, 0.02, 0.06, 0.6).Thump(0.24, 130, 50 + v * 4, 0.02, 0.06, 0.5).Guitar(0, 40 + v, 0.35, 0.35, 5));
        Def("sfx.goat.iron_cleave.telegraph", 1, -16, 0.7, (s, v) => s.Metal(0, 620, 0.3, 0.7, 1.1).Whoosh(0, 0.65, 1800, 5200, 4, 0.7, 0.85).Guitar(0.05, 45, 0.55, 0.22, 7, 14, false));
        Def("sfx.goat.iron_cleave.impact", 2, -12, 0.7, (s, v) => s.Whoosh(0, 0.28, 2600, 380, 1.1, 1.2, 0.25).Metal(0.05, 480 + v * 50, 0.2, 0.7).Thump(0.05, 160, 52, 0.02, 0.09, 0.9).Crack(0.05, 700, 6500, 0.03, 0.7).Room(0.12));
        Def("sfx.goat.forge_hammer.telegraph", 1, -15, 0.85, (s, v) => s.Guitar(0, 33, 0.75, 0.5, 9, 18).Tone(0, 70, 180, 0.8, 1.5, 0.35, 1, 0.3).Whoosh(0, 0.8, 200, 1600, 1.2, 0.5, 0.92));
        Def("sfx.goat.forge_hammer.impact", 2, -9.5, 1.2, (s, v) => s.Thump(0, 210, 36 + v * 3, 0.04, 0.22, 1.3, 2.8).Metal(0, 390 + v * 35, 0.4, 0.9, 1.05).Crack(0, 300, 6000, 0.05, 1).Crack(0.08, 200, 1500, 0.16, 0.45).Room(0.25, 0.8));
        Def("sfx.goat.steel_tempest.telegraph", 1, -15, 0.85, (s, v) => { for (int i = 0; i < 4; i++) s.Whoosh(i * 0.2 - i * i * 0.012, 0.2 - i * 0.02, 500 + i * 180, 1500 + i * 500, 1.6, 0.5 + i * 0.15, 0.5); s.Guitar(0, 52, 0.7, 0.25, 5, 16, false); });
        Def("sfx.goat.steel_tempest.impact", 3, -12.5, 0.5, (s, v) => s.Whoosh(0, 0.32, 600 + v * 90, 3000 + v * 250, 1.4, 1.2, 0.4).Metal(0.07, 900 + v * 120, 0.14, 0.5).Thump(0.05, 140, 60, 0.02, 0.06, 0.6));
        Def("sfx.goat.apocalypse.telegraph", 1, -13, 1.5, (s, v) => s.Voice(0, 1.1, 78, 125, 420, 900, 0.8, 0.5).Guitar(0.1, 28, 1.35, 0.5, 12, 26).Tone(0, 41, 82, 1.45, 3, 0.5, 1, 0.5).Whoosh(0, 1.45, 180, 3200, 0.8, 0.7, 0.94));
        Def("sfx.goat.apocalypse.impact", 2, -8.5, 2.2, (s, v) => s.Thump(0, 260, 30 + v * 2, 0.06, 0.4, 1.5, 3.2).Crack(0, 200, 7000, 0.09, 1.2).Crack(0.1, 80, 900, 0.4, 0.8).Metal(0, 310, 0.5, 0.6).Guitar(0.02, 28, 1.5, 0.5, 0, 30).Room(0.35, 0.86));
        Def("sfx.goat.infernal_solo.telegraph", 1, -14, 1.1, (s, v) => { int[] n = { 64, 67, 69, 71, 74, 76 }; for (int i = 0; i < 6; i++) s.Guitar(i * 0.085, n[i], i == 5 ? 0.6 : 0.1, 0.5, i == 5 ? 2 : 0, 22, false); s.Whoosh(0.2, 0.85, 400, 2800, 1, 0.35, 0.9); });
        Def("sfx.goat.infernal_solo.impact", 2, -12, 1.0, (s, v) => s.Guitar(0, 40 + v * 3, 0.85, 0.7, 0, 30).Guitar(0, 64 + v * 3, 0.8, 0.35, -1, 24, false).Thump(0, 180, 45, 0.03, 0.14, 0.9).Whoosh(0, 0.7, 2600, 500, 0.7, 0.5, 0.1).Room(0.2));
        Def("sfx.goat.skull", 2, -14, 0.75, (s, v) => s.Whoosh(0, 0.65, 350, 1500 + v * 200, 1.1, 0.9, 0.15).Voice(0, 0.5, 300 + v * 40, 520, 800, 1300, 0.35, 0.5).Crack(0, 300, 3000, 0.1, 0.5).Thump(0, 160, 70, 0.03, 0.07, 0.6));
        Def("sfx.goat.shockwave", 2, -12, 0.95, (s, v) => s.Thump(0, 120, 34 + v * 3, 0.08, 0.2, 1.2, 2.4).Whoosh(0, 0.85, 240, 90, 0.6, 1.2, 0.08).Crack(0, 120, 1600, 0.12, 0.6).Crack(0.06, 900, 4200, 0.07, 0.25));
        Def("sfx.goat.act_change", 1, -11, 2.4, (s, v) => s.Voice(0, 1.0, 130, 95, 700, 480, 0.9, 0.5, 0.06).Guitar(0.35, 40, 1.8, 0.55, 0, 30).Guitar(0.35, 28, 1.8, 0.4, 0, 30).Thump(0.35, 230, 36, 0.05, 0.3, 1.2, 2.6).Crack(0.35, 1500, 11000, 0.35, 0.35).Room(0.3, 0.85));
        Def("sfx.goat.defeat", 1, -12, 2.4, (s, v) => s.Voice(0, 1.2, 190, 62, 800, 350, 0.8, 0.45, 0.08).Guitar(0.1, 45, 1.9, 0.4, -17, 24).Thump(1.15, 150, 36, 0.05, 0.25, 1.2, 2.5).Metal(1.2, 520, 0.3, 0.6).Metal(1.42, 610, 0.2, 0.3).Room(0.3, 0.84));

        // ---- world ----
        Def("sfx.gate.open", 1, -13, 2.8, (s, v) =>
        {
            s.Thump(0, 150, 45, 0.03, 0.12, 1).Metal(0, 280, 0.35, 0.7); var a = new Svf(); var r = s.R; double lf = 0;
            s.Gen(0.18, 2.1, x => { lf += (r.Bi() - lf) * 0.004; a.P(r.Bi(), 170 + 90 * Math.Sin(x * 5) + lf * 900, 2.5); return a.Band * 0.9 * Math.Min(1, x / 0.15) * (0.65 + 0.35 * Math.Sin(Tau * 13 * x)); });
            for (int i = 0; i < 11; i++) s.Metal(0.25 + i * 0.18 + r.NextDouble() * 0.03, 900 + r.NextDouble() * 500, 0.03, 0.28); s.Tone(0.3, 96, 128, 1.8, 3, 0.12, 2, 0.3, 0.03).Thump(2.25, 170, 38, 0.04, 0.17, 1.3, 2.4).Metal(2.25, 330, 0.3, 0.6).Room(0.3, 0.84);
        });

        // ---- interface: short plucks from the title theme's scale ----
        Def("sfx.ui.move", 2, -24, 0.09, (s, v) => s.Add(Ins.Clav(s.R, 76 + v * 2, 0.04, 0.7, false)).Crack(0, 3000, 9000, 0.003, 0.2));
        Def("sfx.ui.confirm", 1, -18, 0.4, (s, v) => s.Add(Ins.Clav(s.R, 71, 0.06, 0.9, false)).Add(Ins.Clav(s.R, 76, 0.2, 1, false), 0.065).Add(Ins.Clav(s.R, 79, 0.2, 0.8, false), 0.065).Room(0.12));
        Def("sfx.ui.back", 1, -20, 0.28, (s, v) => s.Add(Ins.Clav(s.R, 71, 0.06, 0.8, false)).Add(Ins.Clav(s.R, 64, 0.13, 0.8, false), 0.065));
        Def("sfx.ui.denied", 1, -19, 0.3, (s, v) => s.Tone(0, 330, 320, 0.09, 0.2, 0.7, 2).Tone(0.12, 247, 233, 0.15, 0.2, 0.7, 2));
        Def("sfx.ui.adjust", 1, -26, 0.06, (s, v) => s.Add(Ins.Block(1480, 0.7, 0.008)));
        Def("sfx.ui.save", 1, -19, 0.9, (s, v) => { int[] n = { 71, 74, 76, 83 }; for (int i = 0; i < 4; i++) s.Add(Ins.EPiano(n[i], 0.35, 0.7), i * 0.075); s.Room(0.3); });
        Def("sfx.dialogue.funky", 3, -23, 0.09, (s, v) => s.Voice(0, 0.07, 260 + v * 45, 290 + v * 30, 700 + v * 160, 950, 0.8, 0.08));
        Def("sfx.dialogue.goat", 3, -21, 0.13, (s, v) => s.Voice(0, 0.11, 84 + v * 9, 74 + v * 6, 420 + v * 90, 340, 0.9, 0.35));

        // ---- ambience loops (stereo, circular) ----
        All.Add(new Def("sfx.ambience.lava", -25, true, () => Amb(12, 900, (s, side) =>
        {
            var a = new Svf(); var b = new Svf(); double T = 12; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            Run(x, true, v => { double t = (k++ % x.Length) / (double)SR, w = 0.7 + 0.3 * Math.Sin(Tau * t * 2 / T + side * 1.7) * Math.Sin(Tau * t * 5 / T); a.P(v, 110, 0.8); b.P(v, 420 + 160 * Math.Sin(Tau * t * 3 / T + side), 1.2); return a.Low * 1.5 * w + b.Band * 0.18; });
            for (int i = 0; i < 26; i++) { double f = 70 + n.NextDouble() * 150; s.Tone(n.NextDouble() * T, f, f * (1.7 + n.NextDouble()), 0.07 + n.NextDouble() * 0.12, 0.07, 0.10 + n.NextDouble() * 0.18, 0, 0.012); }
            for (int i = 0; i < 40; i++) s.Crack(n.NextDouble() * T, 1500, 5000, 0.002 + n.NextDouble() * 0.006, 0.04 + 0.08 * n.NextDouble()); s.Room(0.25, 0.8);
        })));
        All.Add(new Def("sfx.ambience.shrine", -32, true, () => Amb(16, 901, (s, side) =>
        {
            var a = new Svf(); double T = 16; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            Run(x, true, v => { double t = (k++ % x.Length) / (double)SR, w = 0.5 + 0.3 * Math.Sin(Tau * t / T + side) + 0.2 * Math.Sin(Tau * t * 3 / T); a.P(v, 260 + 260 * w, 0.8); return a.Band * 0.35 * w; });
            // two crickets with different pitch, rate and side
            for (int c = 0; c < 2; c++) { double f = c == 0 ? 4150 : 3720, per = T / (c == 0 ? 20 : 13), g = (c == side ? 0.05 : 0.018); for (int i = 0; i < (int)Math.Round(T / per); i++) for (int j = 0; j < 3 + c; j++) s.Gen(i * per + c * 0.31 + j * 0.05, 0.035, u => Math.Sin(Tau * f * u) * Math.Sin(Math.PI * u / 0.035) * g); }
            var bell = new Random(5); for (int i = 0; i < 4; i++) { double t = bell.NextDouble() * T, f = Hz(new[] { 88, 91, 93, 95 }[i]); s.Tone(t, f, f, 1.6, 0.5, 0.035).Tone(t, f * 2.76, f * 2.76, 0.6, 0.15, 0.012); }
            s.Room(0.3, 0.85);
        })));
    }
    static S2 Amb(double sec, int seed, Action<S, int> f) => new(Enumerable.Range(0, 2).Select(side => { var s = new S(sec, seed + side * 50, true); f(s, side); return s.X; }).ToArray());

    /// <summary>Levels one sound by its loudest 50 ms, then catches peaks.</summary>
    public static float[][] Render(Def d)
    {
        var ch = d.Make().Ch; foreach (var c in ch) { var hp = Biquad.HighPass(d.Loop ? 30 : 32); Run(c, d.Loop, hp.P); }
        var l = ch[0]; var r = ch[^1]; double max = 0; int w = SR / 20;
        for (int i = 0; i < l.Length; i += w / 4) { double e = 0; for (int k = i; k < Math.Min(l.Length, i + w); k++) e += l[k] * l[k]; max = Math.Max(max, e / w); }
        Master.Gain(l, r, Db(d.Db) / Math.Sqrt(max + 1e-12)); Master.Limit(l, r, d.Loop, Db(-1.5));
        if (!d.Loop) foreach (var c in ch) { int f = Math.Min(c.Length / 5, 640); for (int i = 0; i < f; i++) c[^(i + 1)] *= i / (float)f; }
        return ch;
    }
}

using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Combat, interface and ambience sounds, built from a few layers: swept noise, thumps, struck metal and tones.</summary>
public static partial class Sfx
{
    const double Tau = Math.PI * 2;

    /// <summary>One sound being built. Layers are added at a time offset in seconds.</summary>
    sealed partial class S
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
        /// <summary>One palm-muted power chord: all pick and low end, gone in a tenth of a second.</summary>
        public S Chug(double t, double midi, double g, double drive = 20)
        { var o = Ins.Electric(R, midi, 0.075, 1, true, false); var b = Ins.Electric(R, midi + 7.02, 0.075, 0.8, true, false); for (int i = 0; i < Math.Min(o.Length, b.Length); i++) o[i] += b[i]; var amp = new Amp(drive, 100, 3800); Run(o, false, amp.P); int f = o.Length / 4; for (int i = 0; i < f; i++) o[^(i + 1)] *= i / (float)f; return Add(o, t, g); }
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

        // ---- Metal Goat, acts 3 to 5. Keep new entries below older ones: the seed counts up, so inserting changes existing files. ----
        // Each wind-up has its own gesture: hooves, chugs, feedback, rising crowd, bone rattle, bell, roar.
        Def("sfx.goat.stampede.telegraph", 1, -13, 1.2, (s, v) =>
        {
            s.Voice(0, 0.35, 88, 66, 480, 330, 0.8, 0.6); double t = 0.2; for (int i = 0; i < 9; i++) { double g = 0.45 + i * 0.06; s.Thump(t, 150, 52, 0.02, 0.045, g).Crack(t, 300, 2200, 0.025, g); t += 0.17 - i * 0.012; }
            s.Guitar(0.3, 28, 0.88, 0.4, 10, 24).Whoosh(0.2, 1.0, 180, 1400, 0.9, 0.5, 0.95);
        });
        Def("sfx.goat.stampede.impact", 2, -10, 1.3, (s, v) =>
        {
            s.Voice(0, 0.8, 120 + v * 10, 85, 750, 450, 0.7, 0.5, 0.05).Guitar(0, 28, 1.1, 0.45, 0, 30).Crack(0, 200, 5000, 0.07, 0.9).Thump(0, 220, 38, 0.04, 0.18, 1.2, 2.6);
            for (int i = 0; i < 6; i++) s.Thump(0.2 + i * 0.13 + (i % 3 == 0 ? 0 : 0.03), 150, 50 + v * 3, 0.02, 0.05, 0.75 - i * 0.07).Crack(0.2 + i * 0.13, 250, 1800, 0.03, 0.4 - i * 0.04); s.Room(0.2, 0.78);
        });
        Def("sfx.goat.spike_riff.telegraph", 1, -14, 0.75, (s, v) => { int[] n = { 40, 40, 41, 40, 40, 43 }; for (int i = 0; i < 6; i++) s.Guitar(i * 0.11, n[i], i == 5 ? 0.18 : 0.06, 0.6, 0, 26).Metal(i * 0.11, 1500 + i * 260, 0.025, 0.28); });
        Def("sfx.goat.spike_riff.impact", 2, -11.5, 0.95, (s, v) => { int[] n = { 64, 65, 68, 71, 76 }; for (int i = 0; i < 5; i++) s.Guitar(0.03 + i * 0.06, n[i] + v * 3, i == 4 ? 0.5 : 0.07, 0.4, i == 4 ? -2 : 0, 24, false); s.Guitar(0, 40, 0.6, 0.5, 0, 30).Thump(0, 200, 48, 0.03, 0.1, 1).Metal(0, 720 + v * 60, 0.18, 0.5).Crack(0, 900, 7000, 0.03, 0.7).Room(0.15); });
        Def("sfx.goat.power_chord.telegraph", 1, -15, 0.8, (s, v) => s.Tone(0, Hz(88), Hz(88), 0.78, 9, 0.5, 1, 0.55, 0.012).Tone(0.25, Hz(95), Hz(95), 0.53, 9, 0.28, 0, 0.4, 0.012).Tone(0, 55, 55, 0.78, 9, 0.3, 2, 0.3).Crack(0, 1500, 6000, 0.006, 0.6));
        Def("sfx.goat.power_chord.impact", 2, -9.5, 1.7, (s, v) => s.Guitar(0, 28, 1.6, 0.6, 0, 32).Guitar(0.006, 40, 1.6, 0.6, 0, 30).Guitar(0.012, 52, 1.4, 0.3, 0, 26, false).Thump(0, 240, 38 + v * 3, 0.05, 0.25, 1.3, 2.8).Crack(0, 1500, 10000, 0.12, 0.45).Room(0.3, 0.84));
        Def("sfx.goat.stage_dive.telegraph", 1, -15, 0.7, (s, v) => { for (int i = 0; i < 9; i++) s.Add(Ins.Shout(s.R, 50 + i * 2.1, 0.45 + s.R.NextDouble() * 0.1, 0.35 + 0.04 * i, 0), i * 0.012, 0.5); s.Whoosh(0, 0.68, 350, 3800, 1.4, 0.9, 0.9).Thump(0, 140, 60, 0.02, 0.06, 0.6); });
        // The landing warning starts 1.0 s before the slam: a cheer, then the fall.
        Def("sfx.goat.stage_dive_land.telegraph", 1, -15, 1.0, (s, v) => { Cheer(s, 0, 0.7, 14, 0.35, 0.8); s.Tone(0.45, 1150, 210, 0.54, 9, 0.16, 1, 0.15).Whoosh(0.4, 0.6, 3200, 420, 1.3, 0.6, 0.92); });
        Def("sfx.goat.stage_dive.impact", 2, -9.5, 1.0, (s, v) =>
            s.Thump(0, 240, 34 + v * 3, 0.05, 0.24, 1.6, 3).Crack(0, 200, 6500, 0.07, 1.2).Guitar(0, 28, 0.75, 0.4, 0, 30).Metal(0, 420 + v * 40, 0.25, 0.5).Room(0.2, 0.8));
        Def("sfx.goat.skull_riff.telegraph", 1, -14.5, 0.65, (s, v) => { for (int i = 0; i < 9; i++) { double t = 0.55 * (1 - Math.Pow(1 - i / 9.0, 1.5)); s.Add(Ins.Block(880 + (i % 3) * 310, 0.9, 0.012), t, 0.8).Crack(t, 1800, 7000, 0.005, 0.35); } int[] n = { 76, 73, 70, 67 }; for (int i = 0; i < 4; i++) s.Guitar(0.05 + i * 0.12, n[i], i == 3 ? 0.2 : 0.11, 0.35, 0, 20, false); });
        Def("sfx.goat.skull_riff.impact", 2, -12.5, 0.8, (s, v) => { int[] n = { 76, 71, 65, 64 }; for (int i = 0; i < 4; i++) s.Guitar(i * 0.07, n[i] + v * 3, i == 3 ? 0.4 : 0.09, 0.45, 0, 24, false); s.Guitar(0, 40 + v * 3, 0.55, 0.5, -2, 28).Thump(0, 180, 50, 0.025, 0.09, 0.9).Voice(0, 0.4, 330, 480, 850, 1300, 0.3, 0.5).Room(0.15); });
        Def("sfx.goat.hellgate.telegraph", 1, -14, 1.0, (s, v) => s.Metal(0, 196, 0.3, 0.9, 0.93).Metal(0, 392, 0.2, 0.35, 0.97).Metal(0.48, 185, 0.3, 1, 0.93).Metal(0.48, 370, 0.2, 0.4, 0.97).Tone(0, 46, 65, 0.98, 9, 0.45, 1, 0.6).Whoosh(0.1, 0.88, 120, 700, 0.8, 0.7, 0.95));
        Def("sfx.goat.hellgate.impact", 2, -9.5, 1.5, (s, v) => s.Metal(0, 340 + v * 30, 0.35, 0.8, 1.04).Thump(0, 230, 34 + v * 2, 0.05, 0.28, 1.4, 3).Crack(0, 250, 6500, 0.06, 1).Whoosh(0.06, 1.3, 260, 1500, 0.6, 1.1, 0.25).Whoosh(0.1, 1.2, 2200, 700, 0.8, 0.35, 0.2).Room(0.25, 0.82));
        Def("sfx.goat.brimstone.telegraph", 1, -13, 1.0, (s, v) => { s.Voice(0, 0.98, 92, 168, 450, 980, 0.95, 0.55, 0.05).Voice(0.03, 0.95, 61, 112, 400, 800, 0.5, 0.6); for (int i = 0; i < 12; i++) s.Crack(0.25 + s.R.NextDouble() * 0.7, 1500, 6000, 0.006, 0.25); });
        Def("sfx.goat.brimstone.impact", 2, -11, 1.5, (s, v) => { s.Voice(0, 0.7, 165 + v * 12, 90, 950, 500, 0.6, 0.5, 0.06).Thump(0, 170, 32, 0.08, 0.3, 1.1, 2.4).Crack(0, 90, 1100, 0.3, 0.9).Whoosh(0.05, 1.3, 1900, 260, 0.7, 0.8, 0.12); for (int i = 0; i < 9; i++) s.Crack(0.1 + s.R.NextDouble() * 1.1, 1200, 6000, 0.008, 0.3); s.Room(0.25, 0.82); });
        // hazards overlap, so they are short, quieter and leave the lowest octave to the impacts
        Def("sfx.goat.spike", 2, -16, 0.32, (s, v) => s.Metal(0, 1250 + v * 170, 0.05, 0.7, 1.05).Whoosh(0, 0.12, 900, 4200, 1.5, 0.7, 0.3).Crack(0, 500, 3500, 0.015, 0.6).Thump(0, 210, 95, 0.012, 0.025, 0.5));
        Def("sfx.goat.wave", 2, -16, 0.5, (s, v) => { double p = 0; var r = s.R; s.Gen(0, 0.45, x => { p += Tau * (150 + v * 18 - 60 * x / 0.45) / SR; return Math.Tanh(Math.Sin(p + 1.5 * Math.Sin(p * 2)) * 2) * (0.6 + 0.4 * Math.Sin(Tau * 24 * x)) * Math.Min(1, x / 0.01) * Math.Exp(-x / 0.14) * 0.7; }); s.Whoosh(0, 0.42, 500, 1500, 0.9, 0.5, 0.2); });
        Def("sfx.goat.meteor", 2, -16.5, 0.55, (s, v) => { s.Whoosh(0, 0.5, 2300 + v * 300, 420, 1.2, 1, 0.15).Tone(0, 900 + v * 90, 330, 0.42, 0.2, 0.14, 1, 0.02); for (int i = 0; i < 5; i++) s.Crack(s.R.NextDouble() * 0.35, 1800, 6500, 0.005, 0.3); });
        Def("sfx.goat.pillar", 2, -14.5, 0.8, (s, v) => { var a = new Svf(); var r = s.R; s.Gen(0, 0.75, x => { a.P(r.Bi(), 420 + v * 60 + 500 * Math.Exp(-x / 0.12), 0.8); return a.Band * (0.8 + 0.2 * Math.Sin(Tau * 17 * x)) * Math.Min(1, x / 0.012) * Math.Exp(-x / 0.22) * 1.6; }); s.Thump(0, 150, 62, 0.03, 0.07, 0.6).Whoosh(0, 0.3, 700, 3200, 1, 0.5, 0.25); });
        Def("sfx.goat.crash", 3, -12.5, 1.0, (s, v) =>
        { // 1 amps and wood, 2 steel truss, 3 glass and lights
            var r = s.R; s.Thump(0, 190, 50 + v * 8, 0.025, v == 2 ? 0.05 : 0.09, v == 2 ? 0.5 : 1, 2.2).Crack(0, 300, v == 2 ? 9000 : 5000, 0.04, 1); if (v == 1) s.Metal(0, 430, 0.22, 0.7, 1.06).Metal(0.09, 610, 0.14, 0.4); if (v == 0) s.Guitar(0, 33, 0.4, 0.35, -5, 20);
            for (int i = 0; i < 9; i++) { double t = 0.05 + Math.Pow(r.NextDouble(), 1.4) * 0.65, g = 0.5 * (1 - t); if (v == 0) s.Crack(t, 350, 2400, 0.018, g).Thump(t, 260 + r.NextDouble() * 160, 130, 0.01, 0.02, g); else if (v == 1) s.Metal(t, 700 + r.NextDouble() * 900, 0.05, g * 0.8); else s.Metal(t, 2300 + r.NextDouble() * 2200, 0.035, g * 1.3).Crack(t, 3500, 11000, 0.008, g * 1.2); }
            s.Room(0.12);
        });
        Def("sfx.crowd.cheer", 2, -15, 2.4, (s, v) => { Cheer(s, 0, 2.3, 34, 1, v == 0 ? 0.3 : 0.45); s.Room(0.35, 0.86); });
        Def("sfx.player.air_jump", 2, -20, 0.24, (s, v) => s.Whoosh(0, 0.2, 1100 + v * 120, 4200, 1.2, 0.8, 0.25).Whoosh(0.03, 0.18, 3200, 6800, 1.6, 0.35, 0.4).Tone(0, 330 + v * 20, 700, 0.13, 0.05, 0.22));

        // ---- Funky's remixes of Metal Goat. Each clip starts when the first swing opens; later layers sit on the later hits in RemixMoves. ----
        // In combo order the guitar climbs E3 G3 A3 B3 and comes home on E4, the duel's key. Variations change the blade, never the note.
        // Riff: a power chord with its root doubled, so the note reads through the distortion.
        static S Riff(S s, double t, double midi, double dur, double g) => s.Guitar(t, midi, dur, g * 0.6, 0, 16).Guitar(t, midi, dur, g * 0.6, 0, 10, false);
        Def("sfx.remix.goat.horn_rush", 2, -15, 0.3, (s, v) => Riff(s.Whoosh(0, 0.19, 1000 + v * 180, 4600, 1.5, 2.1, 0.22).Whoosh(0, 0.13, 5000, 7800, 2.2, 0.9, 0.3).Crack(0, 900, 6500, 0.007, 0.6), 0, 52, 0.13, 0.28).Thump(0, 170 + v * 15, 70, 0.015, 0.03, 0.4).Thump(0.09, 150, 66, 0.012, 0.022, 0.3));
        // 0.18: the ghost axe, a thinner swing on a note of feedback
        Def("sfx.remix.goat.iron_cleave", 2, -14.5, 0.46, (s, v) => Riff(s.Whoosh(0, 0.2, 620 + v * 100, 3400, 1.2, 2.3, 0.28).Whoosh(0, 0.15, 4200, 7200, 2, 0.9, 0.35).Crack(0, 700, 6000, 0.008, 0.6), 0, 55, 0.12, 0.31).Thump(0, 150, 58, 0.02, 0.035, 0.45).Metal(0.01, 1150 + v * 110, 0.05, 0.2)
            .Whoosh(0.18, 0.2, 1500 + v * 160, 5200, 1.7, 1.5, 0.13).Crack(0.18, 1800, 8000, 0.006, 0.3).Tone(0.18, Hz(79), Hz(79), 0.27, 0.09, 0.09, 1, 0.006, 0.006));
        // 0.11: the slam
        Def("sfx.remix.goat.forge_hammer", 2, -13, 0.52, (s, v) => Riff(s.Whoosh(0, 0.13, 4200, 900 + v * 120, 1.4, 1.15, 0.35).Thump(0.11, 230, 50 + v * 3, 0.03, 0.07, 0.85, 2.2).Crack(0.11, 600, 7500, 0.022, 1).Metal(0.11, 880 + v * 80, 0.08, 0.6), 0.11, 57, 0.19, 0.36).Room(0.08));
        // 0, 0.16, 0.32, 0.48: three muted chugs, then the note rings
        Def("sfx.remix.goat.steel_tempest", 1, -14, 0.76, (s, v) =>
        {
            for (int i = 0; i < 4; i++) { double t = i * 0.16, g = i == 3 ? 1.1 : 0.8 + i * 0.05; Riff(s.Whoosh(t, 0.15 + (i == 3 ? 0.07 : 0), 800 + i * 170, 3300 + i * 450, 1.5, g * 2.1, 0.25).Whoosh(t, 0.12, 4800, 7600, 2.2, g * 0.8, 0.3).Crack(t, 900, 6500, 0.006, g * 0.5), t, 59, i == 3 ? 0.17 : 0.045, g * 0.24); }
            s.Thump(0.48, 170, 60, 0.02, 0.04, 0.6).Metal(0.49, 1500, 0.06, 0.2);
        });
        // 0: the strum. 0.24: the eruption
        Def("sfx.remix.goat.apocalypse", 1, -10.5, 1.2, (s, v) => Riff(s.Whoosh(0, 0.2, 1100, 4400, 1.4, 1.5, 0.2).Crack(0, 900, 6500, 0.01, 0.6), 0, 64, 0.75, 0.32).Guitar(0.008, 52, 0.75, 0.14, 0, 18).Thump(0, 160, 62, 0.02, 0.04, 0.4)
            .Thump(0.24, 240, 42, 0.045, 0.14, 1.05, 2.4).Crack(0.24, 300, 7000, 0.055, 1.2).Guitar(0.24, 40, 0.65, 0.24, 0, 22).Whoosh(0.24, 0.75, 500, 1900, 0.7, 1.3, 0.12).Whoosh(0.24, 0.5, 5200, 2400, 0.9, 0.6, 0.1).Room(0.18, 0.8));
        Def("sfx.remix.goat.iron_guard", 1, -14, 0.42, (s, v) => s.Metal(0, 980, 0.03, 0.8, 1.04).Crack(0, 1200, 7500, 0.007, 0.7).Metal(0.055, 1240, 0.075, 0.9, 0.97).Crack(0.055, 1000, 7000, 0.01, 0.8).Thump(0.055, 190, 66, 0.018, 0.035, 0.5).Chug(0.055, 40, 0.5).Room(0.06));
        Def("sfx.remix.goat.iron_guard_hit", 1, -11.5, 0.8, (s, v) => s.Metal(0, Hz(83), 0.17, 1.3, 1.02).Metal(0.003, Hz(76), 0.2, 1, 0.96).Crack(0, 1200, 8500, 0.014, 1.2).Thump(0, 240, 64, 0.02, 0.05, 0.6, 2).Room(0.14, 0.75));
        // two gulps going back in the bottle, a clav pick-up, then a horn stab on E minor 7
        Def("sfx.player.flask_regained", 1, -14, 0.86, (s, v) =>
        {
            for (int i = 0; i < 2; i++) s.Tone(i * 0.085, 300 + i * 90, 560 + i * 130, 0.065, 0.05, 0.4, 0, 0.006).Add(Ins.Clav(s.R, i == 0 ? 67 : 71, 0.045, 0.95, false), i * 0.085, 0.8);
            int[] horn = { 64, 71, 74 }, keys = { 76, 79, 83 }; for (int i = 0; i < 3; i++) s.Add(Ins.Brass(s.R, horn[i], 0.15, 0.9, false, false), 0.17, 0.42).Add(Ins.EPiano(keys[i], 0.36, 0.8), 0.17, 0.32);
            s.Crack(0.17, 1500, 6500, 0.008, 0.35).Add(Ins.EPiano(88, 0.35, 0.8), 0.27, 0.36).Room(0.12);
        });
        Def("sfx.ui.needle", 1, -21, 0.6, (s, v) =>
        {
            s.Crack(0, 900, 5500, 0.007, 0.9).Thump(0.004, 190, 90, 0.012, 0.02, 0.4).Crack(0.075, 800, 4500, 0.004, 0.5).Thump(0.075, 170, 90, 0.01, 0.014, 0.2).Whoosh(0.02, 0.56, 2400, 2100, 0.7, 0.13, 0.2);
            for (int i = 0; i < 13; i++) s.Crack(0.11 + (i + s.R.NextDouble()) * 0.033, 1300, 7000, 0.0014 + s.R.NextDouble() * 0.0016, 0.3 + s.R.NextDouble() * 0.45);
        });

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
        All.Add(new Def("sfx.ambience.crowd", -26, true, () => Amb(12, 902, (s, side) =>
        {
            var a = new Svf(); var b = new Svf(); double T = 12; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            Run(x, true, v => { double t = (k++ % x.Length) / (double)SR, w = 0.8 + 0.2 * Math.Sin(Tau * t * 2 / T + side * 1.3) * Math.Sin(Tau * t * 3 / T + 0.5); a.P(v, 620 + 120 * Math.Sin(Tau * t * 3 / T + side), 0.9); b.P(v, 1500, 1); return (a.Band * 0.5 + b.Band * 0.22) * w; });
            for (int i = 0; i < 150; i++) s.Add(Ins.Shout(n, 50 + n.NextDouble() * 24, 0.35 + n.NextDouble() * 0.9, 0.3 + 0.5 * n.NextDouble(), n.Next(3)), n.NextDouble() * T, 0.11);
            for (int i = 0; i < 5; i++) { double f = 1900 + n.NextDouble() * 700; s.Tone(n.NextDouble() * T, f, f * 1.25, 0.3 + n.NextDouble() * 0.3, 1, 0.03, 0, 0.04, 0.01); }
            s.Room(0.5, 0.88);
        })));
        Hawk(); // Sfx.Hawk.cs, with its own seeds
        Crow(); // Sfx.Crow.cs, likewise
        Peacock(); // Sfx.Dub.cs, likewise, with the stagger sounds of all bosses
        Bamboo(); // Sfx.Rap.cs, likewise, with the parry and the answered word
        Rats(); // Sfx.Punk.cs, likewise, with the returned flask and the sewer
        Remixes(); // Sfx.Remix.cs, likewise: Remix Attacks, the meter, stagger, combo effects, dice
        Travel(); // Sfx.Travel.cs, likewise: boss showcase stingers and the passages between two places
        OffHand(); // Sfx.OffHand.cs, likewise: what he throws, walls, and bosses that have been practicing
        Grown(); // Sfx.Grown.cs, likewise: the new ability of every boss, the goat's hide and his hammer's answer
        Owls(); // Sfx.Owl.cs, likewise, with the quill he leaves behind and the last trash bin of the rat
        Pops(); // Sfx.Pop.cs, likewise, with the Glow Sticks, the parade float and the bridge of the owl
        Mantis(); // Sfx.Mantis.cs, likewise, with the gold record and the tutorial
        ShrineSounds(); // Sfx.Shrine.cs, likewise: the practice dummy, its mat, and the evening before the last fight
        Parade(); // Sfx.Parade.cs, likewise: the mirror ball and the tiles of the flamingo's parade
        Finish(); // Sfx.Finish.cs, likewise: the screen after a duel
        Shows(); // Sfx.Shows.cs, likewise: Remix Attacks in the arena
        KatanaSounds(); // Sfx.Katana.cs, likewise: the wheel in the Shrine
    }
    /// <summary>A crowd roaring: a swell of breathy noise with separate voices inside it. peak = loudest point, 0..1.</summary>
    static void Cheer(S s, double t, double dur, int voices, double g, double peak)
    {
        s.Whoosh(t, dur, 560, 760, 0.8, 0.7 * g, peak).Whoosh(t, dur, 1500, 1900, 1, 0.4 * g, peak);
        for (int i = 0; i < voices; i++) { double len = dur * (0.3 + 0.35 * s.R.NextDouble()), at = (dur - len - 0.12) * s.R.NextDouble(), u = (at + len / 2) / dur, e = u < peak ? 0.4 + 0.6 * u / peak : 1 - 0.8 * (u - peak) / (1 - peak); s.Add(Ins.Shout(s.R, 50 + s.R.NextDouble() * 24, len, e, s.R.Next(2)), t + at, 0.16 * g); }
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

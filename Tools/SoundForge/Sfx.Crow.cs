using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Kurt Crowbain's voice and Funky's remixes of it, in D like his music, with the F that runs through it. Telegraphs last exactly as long as the attack's telegraph and each has
/// its own material: concrete, feedback, dead strings, a wing, a drain, water, timber, crows, a sputtering amplifier, a pick scrape. Impacts are blunt and woolly, never bright.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>Blade dragged over concrete: stick-slip grains exciting two rusty resonances.</summary>
        public S Scrape(double t, double dur, double f0, double f1, double rate, double g, double peak = 0.9)
        {
            var a = new Svf(); var b = new Svf(); double p = 0, e = 1, k = 1; return Gen(t, dur, x =>
            {
                double u = x / dur, f = f0 * Math.Pow(f1 / f0, u); p += rate * k / SR; if (p >= 1) { p -= 1; e = 0.35 + 0.65 * R.NextDouble(); k = 0.6 + 0.8 * R.NextDouble(); }
                double n = R.Bi() * e * Math.Exp(-p * 3.5); a.P(n, f, 5); b.P(n, f * 2.63, 9); double env = u < peak ? 0.25 + 0.75 * Math.Pow(u / peak, 1.5) : Math.Pow((1 - u) / (1 - peak), 0.7); return (a.Band * 1.5 + b.Band + n * 0.12) * env * Math.Min(1, x / 0.01) * g * 2;
            });
        }
        /// <summary>Sloppy strum of slack strings through a fuzzy amplifier. gap = seconds between strings, slide in semitones.</summary>
        public S Fuzz(double t, double[] midi, double dur, double g, double drive = 40, double slide = 0, double gap = 0.008, double bright = 3400, bool dead = false, double dec = 0.45)
        {
            var o = new float[(int)((dur + 0.1 + gap * midi.Length) * SR)]; for (int k = 0; k < midi.Length; k++) { var s = Gru.Slack(R, midi[k] + R.Gauss() * 0.03, dur, k == 0 ? 1 : 0.75, dead, slide); int at = (int)(k * gap * (0.7 + 0.6 * R.NextDouble()) * SR); for (int i = 0; i < s.Length && at + i < o.Length; i++) o[at + i] += s[i]; }
            var amp = new Amp(drive, 72, bright); Run(o, false, amp.P); for (int i = 0; i < o.Length; i++) o[i] *= (float)Math.Exp(-i / (dur * dec * SR)); int f = Math.Min(o.Length / 3, 1600); for (int i = 0; i < f; i++) o[^(i + 1)] *= i / (float)f; return Add(o, t, g);
        }
        public S Howl(double t, double midi, double dur, double g, double att, double bloom = 0.7, double from = 0, double glide = 0.2, double rel = 0.1) => Add(Gru.Howl(R, midi, dur, 1, att, rel, bloom, from, glide), t, g);
        public S Caw(double t, double f, double dur, double g) => Voice(t, dur, f * 1.12, f * 0.82, 1500, 1050, g, 0.5).Crack(t, 1200, 5000, dur * 0.25, g * 0.18);
        public S Flap(double t, double dur, double g) => Whoosh(t, dur, 190, 620, 0.8, g, 0.45).Whoosh(t + dur * 0.35, dur * 0.5, 1500, 700, 1, g * 0.3, 0.2).Thump(t + dur * 0.4, 95, 55, 0.03, 0.05, g * 0.4);
        public S Bubbles(double t, double dur, int n, double g, double lo = 180, double hi = 700)
        { for (int i = 0; i < n; i++) { double f = lo * Math.Pow(hi / lo, R.NextDouble()), len = 0.03 + 12 / f; Tone(t + R.NextDouble() * Math.Max(0, dur - len), f, f * (1.5 + 0.5 * R.NextDouble()), len, 1, g * (0.4 + 0.6 * R.NextDouble()), 0, 0.01); } return this; }
        public S Splash(double t, double dur, double g)
        { Whoosh(t, dur, 1100, 480, 0.6, g, 0.08).Whoosh(t, dur * 0.7, 3600, 1800, 0.7, g * 0.5, 0.12); for (int i = 0; i < 14; i++) { double u = R.NextDouble(); Crack(t + 0.05 + u * dur * 0.75, 1500, 6500, 0.003 + 0.006 * R.NextDouble(), g * 0.35 * (1 - u)); } return this; }
        /// <summary>Groaning timber: a slow stick-slip train through wooden resonances.</summary>
        public S Creak(double t, double dur, double r0, double r1, double f, double g)
        { var a = new Svf(); var b = new Svf(); double p = 0.9; return Gen(t, dur, x => { double u = x / dur, n = 0; p += r0 * Math.Pow(r1 / r0, u) / SR; if (p >= 1) { p -= 1; n = 9 * (0.6 + 0.4 * R.NextDouble()); } a.P(n, f * (1 + 0.25 * u), 14); b.P(n, f * 2.3, 12); return Math.Tanh((a.Band + b.Band * 0.6) * 1.4) * (0.4 + 0.6 * u) * g; }); }
        /// <summary>Funky's stamp on grunge: popped bass and clav, a stolen fuzz string, all through one wah stroke. open = the pedal rocks forward and back, otherwise it only closes.</summary>
        public S Wah(double t, double midi, double dur, double g, bool open = true, double fuzz = 0.5)
        {
            var bass = Ins.SlapBass(R, midi - 12, dur, 0.95, true, false); var clav = Ins.Clav(R, midi, dur, 1, false); var x = new float[(int)((dur + 0.12) * SR)]; var gt = Gru.Slack(R, midi, dur, 1); var amp = new Amp(22, 110, 4200); var f = new Svf(); int fade = x.Length / 5;
            for (int i = 0; i < x.Length; i++)
            {
                double u = Clamp(i / (dur * SR), 0, 1), w = open ? Math.Sin(Math.PI * (u * 0.8 + 0.1)) : 1 - u, v = (i < clav.Length ? clav[i] * 1.2 : 0) + amp.P(i < gt.Length ? gt[i] : 0) * fuzz;
                f.P(v, 420 * Math.Pow(6, w), 3); x[i] = (float)((v * 0.3 + f.Band * 1.1 + (i < bass.Length ? bass[i] * 0.75 : 0)) * Math.Min(1, (x.Length - 1 - i) / (double)fade));
            }
            return Add(x, t, g);
        }
        public S Ghost(double t, double midi, double g) => Add(Ins.Clav(R, midi, 0.03, 0.9, true), t, g);
    }

    /// <summary>Own seed range, so nothing here can change the older files.</summary>
    static void Crow()
    {
        int seed = 2000;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D(id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x; }); }
        const double D2 = 38, A2 = 45, D3 = 50, F3 = 53, A3 = 57, D4 = 62, F4 = 65, G4 = 67, A4 = 69, C5 = 72, D5 = 74, F5 = 77;

        // ---- telegraph and impact, attack by attack ----
        // rust on concrete, coming closer
        Def("sfx.crow.rust_cut.telegraph", 1, -15, 0.8, (s, v) => { s.Scrape(0, 0.8, 620, 1050, 62, 2.4, 0.93).Tone(0.05, Hz(D3), Hz(D3) * 1.06, 0.74, 9, 0.07, 1, 0.4); foreach (double t in new[] { 0.18, 0.41, 0.58, 0.7 }) s.Crack(t, 2500, 9000, 0.006, 0.5).Metal(t, 1500 + 900 * t, 0.03, 0.2); });
        Def("sfx.crow.rust_cut.impact", 2, -12, 0.75, (s, v) => s.Whoosh(0, 0.3, 500, 3200 + v * 300, 1, 1.3, 0.3).Fuzz(0.03, new[] { D2 + v * 3, A2 + v * 3, D3 + v * 3 }, 0.5, 0.55).Metal(0.04, 610 + v * 60, 0.16, 0.5, 1.06).Crack(0.03, 500, 5500, 0.03, 0.8).Thump(0.03, 180, 52, 0.025, 0.09, 0.9).Room(0.15));
        // he opens his arms: a breath, then the amplifier starts to sing and does not stop
        Def("sfx.crow.feedback.telegraph", 1, -15, 1.3, (s, v) => s.Whoosh(0, 0.5, 900, 420, 0.9, 0.35, 0.3).Tone(0, Hz(D2), Hz(D2), 1.29, 9, 0.14, 2, 0.3).Howl(0.1, F4, 1.15, 0.6, 0.9, 1, 0, 0.2, 0.04).Howl(0.65, F5, 0.6, 0.3, 0.5, 0.4, F4, 0.5, 0.04));
        Def("sfx.crow.feedback.impact", 2, -10, 1.4, (s, v) => s.Thump(0, 230, 38 + v * 2, 0.05, 0.22, 1.3, 2.8).Crack(0, 250, 5500, 0.06, 1).Fuzz(0, new[] { D2, A2, D3, F3 }, 1.0, 0.6, 50, 0, 0.004).Howl(0.02, F5, 0.8, 0.4, 0.02, 0.9, F5 + 5, 0.12, 0.4).Whoosh(0, 0.8, 2200, 300, 0.7, 0.9, 0.08).Room(0.25, 0.82));
        // the rhythm on dead strings, before the real thing, in the proportions of KurtCrowbainBoss.strums. The waves bring the second and third strum
        Def("sfx.crow.broken_chord.telegraph", 1, -12.5, 0.7, (s, v) => { double[] at = { 0, 0.3, 0.54 }; for (int i = 0; i < 3; i++) s.Fuzz(at[i], new[] { D3, A3, D4 }, 0.03, 1 + 0.2 * i, 25, 0, 0.004, 3800, true).Thump(at[i], 170, 80, 0.01, 0.025, 0.5).Add(Ins.Block(700 + i * 90, 0.5), at[i]); s.Tone(0, Hz(D2), Hz(D2), 0.69, 9, 0.1, 2, 0.05); });
        Def("sfx.crow.broken_chord.impact", 2, -12, 0.85, (s, v) => s.Fuzz(0, v == 0 ? new[] { D2, A2, D3, F3 } : new[] { 37, 44, 49, F3 }, 0.65, 0.8, 48, 0, 0.01).Thump(0, 170, 48, 0.03, 0.1, 0.8).Crack(0, 700, 5000, 0.02, 0.6).Whoosh(0, 0.6, 1600, 350, 0.7, 0.6, 0.12).Room(0.18));
        // one lazy flap, and then nothing holds him up
        Def("sfx.crow.carrion_drop.telegraph", 1, -13, 0.6, (s, v) => s.Flap(0, 0.34, 1.5).Tone(0.24, Hz(A4), Hz(F4), 0.35, 9, 0.22, 0, 0.12, 0.02).Tone(0.24, Hz(A4) * 1.012, Hz(F4) * 1.012, 0.35, 9, 0.16, 0, 0.12).Whoosh(0.28, 0.32, 2600, 1700, 2.5, 0.35, 0.8));
        Def("sfx.crow.carrion_drop.impact", 2, -10, 1.2, (s, v) => s.Thump(0, 200, 40 + v * 3, 0.04, 0.2, 1.3, 2.6).Crack(0, 200, 3500, 0.05, 1).Metal(0.01, 430 + v * 40, 0.22, 0.45, 1.05).Fuzz(0.01, new[] { D2, A2 }, 0.7, 0.4, 40, -1).Flap(0.08, 0.35, 0.6).Room(0.22, 0.78));
        // aimed, and falling: the two short warnings run out exactly when he lands
        Def("sfx.crow.carrion_drop_land.telegraph", 1, -14.5, 0.28, (s, v) => s.Tone(0, 1150, 330, 0.28, 9, 0.4, 1, 0.01).Whoosh(0, 0.28, 2400, 700, 1.3, 1, 0.8));
        Def("sfx.crow.last_encore_land.telegraph", 1, -13.5, 0.3, (s, v) => s.Tone(0, 1400, 220, 0.3, 9, 0.35, 1, 0.01).Whoosh(0, 0.3, 3200, 500, 1.1, 1.1, 0.85).Fuzz(0, new[] { D3, A3 }, 0.28, 0.35, 40, -12, 0.002, dec: 9));
        // the world is let out like bath water: every pitch runs down the drain
        Def("sfx.crow.bleeding_chorus.telegraph", 1, -13.5, 1.1, (s, v) => { s.Thump(0, 190, 45, 0.04, 0.12, 0.7).Fuzz(0, new[] { D3, A3, F4 }, 1.0, 0.5, 34, -14, 0.006); foreach (double m in new[] { F5, D5, A4 }) s.Tone(0.02, Hz(m), Hz(m - 26), 1.07, 1.4, 0.22, 0, 0.02, 0.03); s.Whoosh(0, 1.1, 5200, 160, 1.6, 0.9, 0.35); });
        Def("sfx.crow.bleeding_chorus.impact", 2, -12.5, 1.9, (s, v) => s.Fuzz(0, new[] { D2, A2, D3, F3 }, 1.7, 0.7, 50, 0, 0.012).Howl(0.05, F4 + v * 12, 1.4, 0.5, 0.25, 1, 0, 0.2, 0.4).Thump(0, 200, 36, 0.05, 0.28, 1.1, 2.4).Crack(0, 300, 4500, 0.08, 0.7).Whoosh(0, 1.6, 900, 260, 0.6, 0.7, 0.1).Room(0.4, 0.88));
        // the water draws back first
        Def("sfx.crow.undertow.telegraph", 1, -14.5, 0.9, (s, v) => s.Splash(0, 0.3, 0.45).Whoosh(0.05, 0.85, 260, 1250, 1.1, 1.2, 0.93).Bubbles(0.15, 0.72, 26, 0.35, 170, 620).Tone(0, 52, 84, 0.89, 9, 0.35, 1, 0.5));
        Def("sfx.crow.undertow.impact", 2, -11, 1.5, (s, v) => s.Thump(0, 170, 36 + v * 3, 0.06, 0.24, 1.2, 2.4).Splash(0, 1.3, 1.2).Metal(0, 300 + v * 30, 0.2, 0.3).Bubbles(0.15, 1.1, 24, 0.22, 140, 520).Fuzz(0, new[] { D2, A2 }, 0.7, 0.3, 40, -2, 0.008, 1500).Room(0.25, 0.8));
        // timber: it groans, slower than you would like, and a bolt goes
        Def("sfx.crow.falling_beam.telegraph", 1, -14.5, 0.8, (s, v) => s.Creak(0, 0.42, 34, 70, 310, 1.6).Creak(0.4, 0.4, 48, 130, 370, 2).Tone(0, Hz(37), Hz(37), 0.79, 9, 0.09, 2, 0.1, 0.02).Metal(0.36, 1900, 0.06, 0.4).Metal(0.66, 2300, 0.05, 0.5).Crack(0.36, 1500, 6000, 0.006, 0.6).Crack(0.66, 1500, 6000, 0.006, 0.8));
        Def("sfx.crow.falling_beam.impact", 2, -11, 1.2, (s, v) => { s.Crack(0, 350, 6000, 0.02, 1.3).Crack(0.05, 250, 3000, 0.07, 0.9).Thump(0, 260, 60, 0.02, 0.09, 1.1, 2.4).Fuzz(0, new[] { 37.0, 44, 49 }, 0.8, 0.45, 44, -1).Thump(0.3, 130, 46 + v * 4, 0.04, 0.14, 0.7); for (int i = 0; i < 9; i++) s.Add(Ins.Block(260 + s.R.NextDouble() * 500, 0.6), 0.05 + 0.75 * Math.Pow(s.R.NextDouble(), 1.4), 0.6 * s.R.NextDouble()); s.Room(0.18); });
        // seven of them, somewhere above the light
        Def("sfx.crow.murder.telegraph", 1, -15, 0.7, (s, v) => { double[] at = { 0, 0.13, 0.22, 0.35, 0.42, 0.5, 0.56 }, f = { 470, 560, 430, 610, 500, 540, 640 }; for (int i = 0; i < 7; i++) s.Caw(at[i], f[i], i == 0 ? 0.17 : 0.12, 0.45 + 0.09 * i); for (int i = 0; i < 9; i++) s.Whoosh(i * 0.075, 0.08, 1100, 2100, 1.2, 0.3 + 0.05 * i, 0.4); });
        Def("sfx.crow.murder.impact", 2, -13, 1.1, (s, v) => { for (int i = 0; i < 12; i++) s.Whoosh(i * 0.075 + 0.02 * s.R.NextDouble(), 0.12, 700 + s.R.NextDouble() * 500, 2400, 1.1, 1 - i * 0.06, 0.4); for (int i = 0; i < 4; i++) s.Caw(i * 0.17 + v * 0.03, 430 + s.R.NextDouble() * 220, 0.16, 0.7 - i * 0.12); s.Thump(0, 150, 60, 0.02, 0.06, 0.6).Whoosh(0, 0.9, 3000, 600, 0.8, 0.6, 0.15).Room(0.2); });
        // an amplifier about to give out, sputtering faster and faster
        Def("sfx.crow.meltdown.telegraph", 1, -14, 0.9, (s, v) => { double t = 0; for (int i = 0; t < 0.84; i++) { s.Fuzz(t, new[] { D2 + i * 0.5, A2 + i * 0.5 }, 0.05, 0.4 + 0.6 * t, 30 + 30 * t, 0, 0.002, 2400 + 1800 * t).Crack(t, 1500, 7000, 0.005, 0.4 + 0.4 * t); t += 0.17 * Math.Pow(0.84, i) + 0.012; } s.Howl(0.35, F5, 0.52, 0.3, 0.45, 0.8, D5, 0.5, 0.03); });
        Def("sfx.crow.meltdown.impact", 3, -12.5, 0.6, (s, v) => s.Whoosh(0, 0.28, 700 + v * 200, 3000 + v * 500, 1.1, 1.2, 0.3).Fuzz(0.02, new[] { new[] { D2, A2 }, new[] { 41.0, 48 }, new[] { 37.0, 44 } }[v], 0.32, 0.65, 55, v == 2 ? -3 : 0, 0.003).Thump(0.03, 170, 55, 0.02, 0.07, 0.8).Metal(0.03, 720 + v * 110, 0.09, 0.35, 1.05).Crack(0.02, 600, 6000, 0.02, 0.6));
        // up into the air: a pick dragged up the wound strings, wings, and half a breath of silence before he comes down
        Def("sfx.crow.last_encore.telegraph", 1, -12.5, 1.3, (s, v) => s.Scrape(0, 1.12, 420, 2900, 125, 2.2, 0.96).Flap(0.05, 0.3, 0.7).Flap(0.4, 0.28, 0.85).Flap(0.74, 0.26, 1).Fuzz(0, new[] { D2, A2, D3 }, 1.02, 0.2, 45, 12, 0.01, dec: 9).Howl(0.3, F5, 0.8, 0.5, 0.7, 0.8, F4, 0.8, 0.03).Tone(1.12, Hz(F5), Hz(F5), 0.17, 0.08, 0.12, 0));
        Def("sfx.crow.last_encore.impact", 2, -9, 2.0, (s, v) => { s.Thump(0, 270, 31 + v * 2, 0.06, 0.36, 1.5, 3.2).Crack(0, 200, 6500, 0.08, 1.2).Fuzz(0, new[] { D2, A2, D3, F3 }, 1.7, 0.7, 60, -0.6, 0.003).Metal(0.01, 350 + v * 30, 0.4, 0.6, 1.07).Howl(0.15, F4, 1.3, 0.35, 0.5, 1, 0, 0.2, 0.4); foreach (double m in new[] { D4, G4, 70, F5 }) s.Fuzz(0.04 + 0.35 * s.R.NextDouble(), new[] { m }, 0.12, 0.25, 20, -9, 0, 4500); s.Room(0.3, 0.85); });

        // ---- echoes and hazards ----
        // the strike again, but somebody else's: it lands at once, with no edge on it, and hangs in the room
        Def("sfx.crow.echo", 2, -14.5, 0.75, (s, v) => s.Whoosh(0, 0.3, 700 + v * 150, 1900, 1.4, 1, 0.12).Fuzz(0, new[] { D3, A3 }, 0.45, 0.45, 24, -v, 0.004, 1300).Tone(0, Hz(F4), Hz(F4), 0.7, 0.25, 0.22, 0, 0.02, 0.01).Thump(0, 130, 60, 0.02, 0.06, 0.7).Room(0.5, 0.82));
        // a blow that goes in and does not come out; notes of the D chord, so several in a row make a figure
        Def("sfx.crow.absorb", 3, -15, 0.36, (s, v) => { double m = new[] { D4, F4, A4 }[v]; s.Thump(0, 150, 62, 0.02, 0.05, 1).Crack(0, 250, 1400, 0.02, 0.6).Tone(0.02, Hz(m - 12), Hz(m), 0.3, 9, 0.35, 1, 0.12).Whoosh(0, 0.3, 1500, 400, 1.6, 0.6, 0.6); });
        Def("sfx.crow.wave", 2, -14.5, 0.7, (s, v) => { double p = 0; s.Fuzz(0, v == 0 ? new[] { D2, A2 } : new[] { D3, A3 }, 0.55, 0.6, 50, 0, 0.004, 2600).Whoosh(0, 0.6, 1300 + v * 700, 450, 0.8, 0.8, 0.15); s.Gen(0, 0.6, x => { p += Tau * (24 + v * 10) / SR; return s.R.Bi() * 0.25 * (0.5 + 0.5 * Math.Sin(p)) * Math.Exp(-x / 0.25); }); });
        Def("sfx.crow.bird", 3, -16, 0.42, (s, v) => s.Caw(0, 480 + v * 80, 0.14, 0.7).Whoosh(0.02, 0.38, 2600 + v * 250, 800, 1.3, 1.1, 0.35).Whoosh(0.1, 0.07, 900, 1800, 1.2, 0.6).Whoosh(0.2, 0.07, 900, 1800, 1.2, 0.45));
        Def("sfx.crow.surge", 2, -12, 2.2, (s, v) => s.Whoosh(0, 2.2, 300, 520, 0.6, 1.4, 0.35).Whoosh(0.1, 2.0, 1300 + v * 150, 2300, 0.7, 0.55, 0.45).Bubbles(0.1, 1.9, 44, 0.16, 130, 480).Tone(0, 58, 44, 2.1, 9, 0.4, 1, 0.3, 0.02).Splash(0.7, 1.4, 0.4));
        // it tears loose at 0, whistles, and hits the floor at 0.62 (9.5 units at 15 a second)
        Def("sfx.crow.girder", 2, -12, 1.6, (s, v) => s.Metal(0, 620 + v * 60, 0.09, 0.45, 0.95).Crack(0, 500, 4500, 0.02, 0.6).Tone(0.08, 820, 390, 0.52, 9, 0.09, 1, 0.1, 0.01).Whoosh(0.05, 0.56, 1500, 500, 1.4, 0.5, 0.93).Metal(0.62, 236 + v * 24, 0.3, 1, 1.03).Metal(0.623, 391 + v * 30, 0.2, 0.6, 0.96).Thump(0.62, 200, 48, 0.03, 0.13, 1.1, 2.4).Crack(0.62, 400, 5000, 0.03, 0.9).Metal(0.84, 262 + v * 20, 0.12, 0.35).Thump(0.84, 140, 60, 0.02, 0.05, 0.4).Room(0.2, 0.78));
        Def("sfx.crow.crash", 3, -12.5, 1.2, (s, v) =>
        { // 1 a stack of crates, 2 an amplifier kicked over, 3 a sheet of tin
            var r = s.R; s.Thump(0, 180, v == 1 ? 44 : 62, 0.03, v == 1 ? 0.14 : 0.07, 1, 2.2).Crack(0, v == 2 ? 900 : 250, 5500, 0.035, 1);
            if (v == 0) for (int i = 0; i < 16; i++) { double t = 0.01 + 0.85 * Math.Pow(r.NextDouble(), 1.6); s.Add(Ins.Block(240 + r.NextDouble() * 620, 1 - t, 0.018), t, 0.8).Crack(t, 600, 4000, 0.007, 0.4 * (1 - t)); }
            if (v == 1) { s.Fuzz(0.01, new[] { D2, 39, A2 }, 0.6, 0.5, 60, -4).Howl(0.1, F5 + 1, 0.4, 0.22, 0.1, 1, F5 + 6, 0.35, 0.3); for (int i = 0; i < 6; i++) s.Metal(0.05 + i * 0.05 + 0.03 * r.NextDouble(), 520 + r.NextDouble() * 500, 0.1, 0.25); }
            if (v == 2) for (int i = 0; i < 9; i++) { double t = i * 0.055 + i * i * 0.006; s.Metal(t, 330 + r.NextDouble() * 240, 0.12, 0.8 * (1 - i * 0.09), 0.9).Crack(t, 900, 5000, 0.012, 0.6 * (1 - i * 0.09)); }
            s.Room(0.2);
        });
        // the shared audio code asks every boss for these three
        Def("sfx.crow.act_change", 1, -9.5, 2.4, (s, v) => s.Caw(0, 330, 0.42, 0.9).Voice(0, 0.42, 190, 260, 700, 1200, 0.6, 0.5).Thump(0.4, 230, 36, 0.05, 0.3, 1.2, 2.6).Crack(0.4, 300, 6000, 0.08, 0.9).Fuzz(0.4, new[] { D2, A2, D3, F3 }, 1.8, 0.75, 55, 0, 0.008).Howl(0.6, F4, 1.5, 0.35, 0.6, 1, 0, 0.2, 0.25).Room(0.32, 0.86));
        // everything slides flat, the blade falls over, and he plays three quiet notes sitting down
        Def("sfx.crow.defeat", 1, -12, 2.8, (s, v) => { s.Fuzz(0, new[] { D2, A2, D3 }, 1.3, 0.6, 40, -7, 0.014).Caw(0.05, 300, 0.4, 0.5).Howl(0.5, F4, 1.1, 0.3, 0.4, 0.4, 0, 0.2, 0.5).Metal(1.35, 470, 0.25, 0.5).Thump(1.35, 140, 40, 0.05, 0.2, 1, 2.4).Metal(1.55, 560, 0.15, 0.25); double[] n = { D3, A3, F4 }; for (int i = 0; i < 3; i++) s.Add(Gru.Clean(s.R, n[i], 0.9, 0.7), 1.75 + i * 0.13, 0.5); s.Room(0.35, 0.86); });
        // a low, tired mumble: the pitch sags and the mouth hardly opens
        Def("sfx.dialogue.crow", 3, -22, 0.13, (s, v) => s.Voice(0, 0.12, new[] { 112.0, 98, 124 }[v], new[] { 96.0, 88, 104 }[v], 560, 400, 0.8, 0.5));

        // ---- Funky's remixes: the fuzz is stolen, the pocket is his. Wah, clav and bass pops; in combo order the notes climb D F G A and land on the high D. ----
        // Every remix starts with the first hit of its move and follows the hit times in RemixMoves.
        // 0: spark and rip upward. 0.13: the faded Funky does it again
        Def("sfx.remix.crow.rust_cut", 2, -14.5, 0.48, (s, v) => s.Scrape(0, 0.1, 1300 + v * 150, 2600, 130, 0.4, 0.3).Wah(0, D4, 0.11, 0.75).Whoosh(0, 0.2, 900, 5200, 1.5, 1.2, 0.3).Metal(0, 1900 + v * 160, 0.05, 0.25).Thump(0, 170, 66, 0.015, 0.035, 0.45).Wah(0.13, D4, 0.14, 0.35, false).Whoosh(0.13, 0.2, 700, 2600, 1.6, 0.5, 0.3));
        // 0: first ring. 0.24: hip turn, second and bigger ring
        Def("sfx.remix.crow.feedback", 2, -14, 0.72, (s, v) => s.Wah(0, F4, 0.1, 0.6).Howl(0, F5, 0.16, 0.18, 0.02, 0.6).Whoosh(0, 0.18, 900, 3200, 1.1, 0.7, 0.2).Ghost(0.13, F4, 0.6).Ghost(0.185, F4, 0.6).Wah(0.24, F4 + v * 12, 0.24, 0.8, false).Howl(0.24, F5, 0.33, 0.28, 0.02, 1).Whoosh(0.24, 0.32, 700, 4200, 0.9, 1, 0.2).Thump(0.24, 180, 58, 0.02, 0.05, 0.6));
        // three landings, short, short ... long
        Def("sfx.remix.crow.broken_chord", 2, -13.5, 0.88, (s, v) => { double[] at = { 0, 0.17, 0.47 }, len = { 0.08, 0.08, 0.32 }, n = { G4, G4, v == 0 ? D5 : C5 }; for (int i = 0; i < 3; i++) s.Wah(at[i], n[i], len[i], 0.6 + 0.1 * i, i < 2).Fuzz(at[i], new[] { n[i] - 24, n[i] - 17 }, len[i], 0.3 + 0.05 * i, 40, 0, 0.003).Thump(at[i], 180, 62, 0.02, 0.04, 0.5 + 0.1 * i).Crack(at[i], 700, 5000, 0.01, 0.4); s.Ghost(0.32, G4, 0.6).Ghost(0.4, G4, 0.7); });
        // six cuts that trip over each other, still in the pocket
        Def("sfx.remix.crow.meltdown", 1, -14, 0.9, (s, v) => { double[] at = { 0, 0.1, 0.23, 0.33, 0.46, 0.6 }, n = { A4, C5, A4, G4, A4, D5 }; for (int i = 0; i < 6; i++) s.Wah(at[i], n[i], i == 5 ? 0.2 : 0.075, 0.55 + 0.05 * i, i % 2 == 0, 0.7).Whoosh(at[i], 0.13, 1000 + 250 * (i % 3), 4400 + 300 * i, 1.4, 1, 0.3); s.Thump(0, 160, 64, 0.015, 0.03, 0.4).Thump(0.6, 190, 58, 0.02, 0.05, 0.6).Howl(0.6, F5, 0.2, 0.14, 0.05, 0.8); });
        // the smash, and two echoes of it, each further away
        Def("sfx.remix.crow.last_encore", 1, -9.5, 1.45, (s, v) => { s.Fuzz(0, new[] { D2, A2, D3, F3, 60 }, 0.6, 0.5, 42, 0, 0.004, dec: 0.22).Wah(0, D5, 0.26, 0.75, false).Thump(0, 230, 44, 0.04, 0.13, 1.1, 2.4).Crack(0, 400, 7000, 0.035, 0.9).Metal(0, 820, 0.12, 0.3); for (int i = 1; i < 3; i++) s.Wah(i * 0.19, D5, 0.13, 0.95 / i, true, 0.8).Thump(i * 0.19, 170, 56, 0.03, 0.07, 1.0 / i).Whoosh(i * 0.19, 0.25, 1500, 500, 0.9, 0.7 / i, 0.15); s.Ghost(0.57, D5, 0.35).Add(Ins.SlapBass(s.R, D3, 0.22, 0.9, true, false), 0.665, 0.35).Room(0.18, 0.78); });
        // shoulder first: a low shove, plate and one bass pop
        Def("sfx.remix.crow.shoulder_rush", 1, -14.5, 0.42, (s, v) => s.Whoosh(0, 0.32, 320, 1500, 0.9, 1.5, 0.3).Thump(0, 150, 55, 0.03, 0.07, 0.8).Metal(0.01, 640, 0.07, 0.3, 1.04).Wah(0.02, D4, 0.18, 0.55).Fuzz(0.01, new[] { D2, A2 }, 0.22, 0.3, 40, 3, 0.002));

        // ---- the garage door: six pulls on a rusty chain, then it lets go and slams open at 2.25, together with the gate sting's last chord ----
        Def("sfx.gate.garage", 1, -13, 5.0, (s, v) =>
        {
            var r = s.R; s.Metal(0, 540, 0.1, 0.5).Crack(0, 700, 5000, 0.01, 0.6).Thump(0, 150, 60, 0.02, 0.06, 0.6); double[] at = { 0.22, 0.6, 0.93, 1.27, 1.57, 1.83 };
            for (int i = 0; i < 6; i++)
            {
                double t = at[i], g = 0.6 + 0.07 * i, len = 0.24 - 0.01 * i; s.Scrape(t, len, 330 + 45 * i, 470 + 60 * i, 44 + 7 * i, 0.75 * g, 0.55).Tone(t + 0.02, 640 + 60 * i, 830 + 80 * i, len * 0.8, 0.2, 0.07 * g, 2, 0.03, 0.03);
                for (int k = 0; k < 6; k++) s.Metal(t + k * 0.035 + 0.01 * r.NextDouble(), 700 + r.NextDouble() * 900, 0.03, 0.3 * g, 0.95); s.Thump(t + len, 120, 58, 0.02, 0.04, 0.6 * g).Metal(t + len, 290 + r.NextDouble() * 50, 0.09, 0.4 * g); // sags back onto the pawl
            }
            s.Scrape(2.02, 0.23, 500, 1300, 90, 1, 0.95).Thump(2.25, 200, 38, 0.04, 0.2, 1.5, 2.6).Metal(2.25, 215, 0.4, 0.9, 1.03).Metal(2.253, 337, 0.3, 0.6, 0.96).Crack(2.25, 300, 5000, 0.05, 1.1);
            for (int i = 0; i < 16; i++) { double t = 2.3 + i * 0.055 + i * i * 0.0035; s.Metal(t, 380 + r.NextDouble() * 520, 0.06, 0.5 * Math.Pow(0.86, i), 0.95).Crack(t, 900, 4500, 0.008, 0.35 * Math.Pow(0.86, i)); }
            for (int i = 0; i < 5; i++) s.Tone(3.05 + i * 0.3, 760 - 14 * i, 700 - 14 * i, 0.16, 0.1, 0.05 * Math.Pow(0.72, i), 2, 0.05, 0.02); // the chain keeps swinging
            foreach (double t in new[] { 3.5, 3.95, 4.3 }) s.Tone(t, 1050, 1500, 0.035, 0.03, 0.05, 0, 0.003); s.Room(0.3, 0.86);
        });

        // ---- sea under a tin roof (stereo, circular) ----
        All.Add(new Def("sfx.ambience.sea", -25, true, () => Amb(18, 1950, (s, side) =>
        {
            var deep = new Svf(); var foam = new Svf(); var rain = new Svf(); double T = 18; var n = s.R; var x = s.X; for (int i = 0; i < x.Length; i++) x[i] = (float)n.Bi(); int k = 0;
            // three waves per loop, none like the last: a slow rise, then foam running out
            double Wave(double t, double at, double size) { double d = ((t - at) % T + T) % T; return size * (d < 2.2 ? Math.Pow(Gru.Smooth(d / 2.2), 1.5) : Math.Exp(-(d - 2.2) / 1.6) * Gru.Smooth((T - d) / 3)); }
            Run(x, true, v =>
            {
                double t = (k++ % x.Length) / (double)SR, w = Wave(t, 0.8 + side * 0.25, 1) + Wave(t, 7.1 - side * 0.2, 0.7) + Wave(t, 12.6 + side * 0.3, 0.85); deep.P(v, 190 + 130 * w, 0.8); foam.P(v, 750 + 900 * w, 0.6); rain.P(v, 2700, 0.6);
                return deep.Band * (0.35 + 0.75 * w) + foam.Band * 0.3 * w * w + rain.Band * 0.05;
            });
            for (int i = 0; i < 520; i++) { double g = 0.012 + 0.07 * Math.Pow(n.NextDouble(), 3); s.Metal(n.NextDouble() * T, 950 + n.NextDouble() * 1500, 0.006 + 0.012 * n.NextDouble(), g, 0.9); }
            for (int i = 0; i < 420; i++) s.Crack(n.NextDouble() * T, 1800, 7500, 0.0012 + n.NextDouble() * 0.003, 0.015 + 0.07 * Math.Pow(n.NextDouble(), 3));
            s.Room(0.22, 0.8);
        })));
    }
}

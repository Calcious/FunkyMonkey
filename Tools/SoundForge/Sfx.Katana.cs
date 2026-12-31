using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// The katana wheel of the Shrine (<c>sfx.katana.*</c>): a giant record that Funky turns by hand. Seeds from 11100.
/// Whatever has a pitch uses the five notes the shrine song stands on (B, C sharp, D sharp, F sharp, G sharp), so the wheel can be played over it for minutes.
/// The blades were "forged with unknown arcade technology" by the masters of ten regions: an old craft first, then the current wakes up in it, with one figure that all ten share.
/// </summary>
public static partial class Sfx
{
    public static readonly string[] Blades = { "funky", "goat", "hawk", "crow", "dub", "rap", "punk", "owl", "pop", "mantis" };
    /// <summary>The slide before the click of the sheath, in seconds: as short as three pictures, so both are one sound.</summary>
    public const double SheathClick = 0.04;

    sealed partial class S
    {
        /// <summary>A hand on a big heavy record: the grain of the groove, bent by the push. from and to are the speeds of the hand.</summary>
        public S Groove(double t, double dur, double from, double to, double midi, double g)
        {
            double p = 0, q = 0; var a = new Svf(); var b = Biquad.LowPass(3400);
            return Gen(t, dur, x => { double u = x / dur, v = from + (to - from) * u, w = Math.Sin(Math.PI * Math.Pow(u, 0.6)); p += Hz(midi) * v / SR; q += Hz(midi + 7) * v / SR; a.P(R.Bi() * 0.8 + 0.5 * (p - Math.Floor(p) - 0.5) + 0.35 * (q - Math.Floor(q) - 0.5), 420 + 900 * v, 1.5); return b.P(a.Band) * w * g; });
        }
        /// <summary>Four steps of an old machine that likes what it sees.</summary>
        public S PowerUp(double t, double g, params double[] midi)
        {
            for (int i = 0; i < midi.Length; i++) { double f = Hz(midi[i]), p = 0, len = i == midi.Length - 1 ? 0.34 : 0.055; var lp = Biquad.LowPass(5200); Gen(t + 0.055 * i, len, x => { p += f / SR; return lp.P(p - Math.Floor(p) < 0.25 ? 0.6 : -0.2) * Math.Min(1, x / 0.002) * Math.Exp(-x / (len * 0.45)) * Math.Min(1, (len - x) / 0.004) * g; }); }
            return this;
        }
        /// <summary>Steel leaves the wood of the wheel: a rising hiss, then the edge rings.</summary>
        public S Draw(double g, double f = 1) => Scrape(0, 0.2, 1500 * f, 3900 * f, 90, 0.5 * g, 0.85).Whoosh(0, 0.24, 1100 * f, 5200 * f, 2.2, 0.9 * g, 0.85).Blade(0.2, 0.8 * g, f, 0.2).Thump(0.0, 210, 120, 0.012, 0.025, 0.5 * g);
    }

    static void KatanaSounds()
    {
        int seed = 11100;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D("sfx.katana." + id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x.Soft(7500).Fade(len * 0.6, len - 0.004); }); }
        const double B1 = 35, Fs2 = 42, B2 = 47, Cs3 = 49, Ds3 = 51, Fs3 = 54, Gs3 = 56, B3 = 59, Cs4 = 61, Ds4 = 63, Fs4 = 66, Gs4 = 68, B4 = 71, Cs5 = 73, Ds5 = 75, Fs5 = 78, Gs5 = 80, B5 = 83, Cs6 = 85, Ds6 = 87, Fs6 = 90;

        // ---- turning: forward the hand pushes and lets go, back it pulls and slows. Short, dark, without a hard edge.
        double[] hand = { B3, Cs4, B3, Gs3 };
        Def("turn_forward", 4, -26, 0.24, (s, v) => s.Groove(0, 0.15 + 0.012 * v, 0.7 + 0.06 * v, 1.5 + 0.08 * v, hand[v], 1).Groove(0.115 + 0.01 * v, 0.08, 1.25, 0.9, hand[v], 0.35).Thump(0, 150, 95, 0.02, 0.025, 0.25, 1.1));
        Def("turn_back", 4, -26, 0.26, (s, v) => s.Groove(0, 0.07, 0.8, 1.2, hand[v] - 5, 0.4).Groove(0.05, 0.18 + 0.012 * v, 1.45 + 0.08 * v, 0.55, hand[v] - 5, 1).Thump(0.05, 130, 85, 0.02, 0.025, 0.25, 1.1));

        // ---- at rest: a wooden peg, a small brass catch
        Def("settle", 3, -25, 0.24, (s, v) => s.Thump(0, 270 - 15 * v, 150, 0.01, 0.022, 1, 1.4).Add(Ins.Block(620 + 45 * v, 0.7, 0.012), 0, 0.5).Metal(0.028 + 0.004 * v, 1480 + 90 * v, 0.03, 0.3, 1.01).Crack(0.028 + 0.004 * v, 1200, 4500, 0.004, 0.35));

        // ---- "forged by masters of this arcade world, both ancient and state of the art" (the owner): first the workshop of that region,
        // then a relay closes, and the current climbs the same four steps in every blade: root, fifth, octave, fifth. Pure fifths are as old as bells and as new as a chip.
        var old = new Dictionary<string, Action<S, double>>
        {   // what the master had in his hands
            ["funky"] = (s, g) => s.Shami(0, 64, 0.4, g).Taiko(0, 92, g * 0.6, 0.08),                                                    // shamisen and a small drum
            ["goat"] = (s, g) => s.Metal(0, 392, 0.24, g * 0.9, 1.01).Metal(0, 1180, 0.09, g * 0.4).Thump(0, 200, 66, 0.02, 0.07, g).Whoosh(0, 0.3, 200, 520, 0.7, g * 0.7, 0.3),   // hammer, anvil, bellows
            ["hawk"] = (s, g) => s.Glass(0, 1760, g * 0.5, 0.22).Glass(0.01, 2637, g * 0.3, 0.16).Whoosh(0, 0.22, 900, 2600, 2.5, g * 0.6, 0.5),                                     // blown glass
            ["crow"] = (s, g) => s.Add(Gru.Clean(s.R, 50, 0.5, 0.9), 0, g).Cane(0, 330, g * 0.8, 0.03).Creak(0.02, 0.15, 40, 70, 600, g * 0.8),                                      // driftwood and a slack string
            ["dub"] = (s, g) => s.Gong(0, 53, 0.9, g * 0.8).Fan(0, 0.2, 6, 900, 2400, g * 0.4),                                          // bronze, and the feathers over it
            ["rap"] = (s, g) => s.Cane(0, 560, g, 0.035).Cane(0.07, 740, g * 0.7, 0.03).Paper(0, 0.1, 4, g * 0.3),                       // bamboo, struck twice
            ["punk"] = (s, g) => s.Tin(0, 285, g * 0.8, 0.09).Can(0.045, g * 0.5).Can(0.08, g * 0.4).Scrape(0, 0.14, 500, 1300, 60, g * 0.5),                                        // scrap
            ["owl"] = (s, g) => s.Paper(0, 0.13, 6, g * 0.5).Toll(0.02, 59, 0.95, g * 0.8).Whoosh(0, 0.5, 450, 950, 0.9, g * 0.9, 0.4), // the quill, the temple bell, a breath
            ["pop"] = (s, g) => s.Chime(0, 81, g * 0.6, 0.3).Chime(0.03, 85, g * 0.5, 0.3).Fan(0, 0.16, 5, 1600, 3800, g * 0.5),         // cut crystal and a folding fan
            ["mantis"] = (s, g) => s.Plucked(0, 71, 0.6, g).Plucked(0.035, 66, 0.6, g * 0.6).Metal(0, 1976, 0.12, g * 0.25, 1.003)       // koto and a jeweller's hammer
        };
        double[] figure = { 0, 7, 12, 19 };
        void Relay(S s, double t, double g) => s.Crack(t, 1500, 6000, 0.002, g).Thump(t, 340, 210, 0.005, 0.006, g * 0.6).Crack(t + 0.013, 1800, 6500, 0.0015, g * 0.6);

        // At rest on the wheel: a touch of the old thing, and the light hums. In the notes of the shrine song, whispered.
        void Hum(string art, double root, Action<S> f) => Def("hum." + art, 1, -30, 1.05, (s, v) => { old[art](s, 0.22); f(s); double n = s.X.Length; for (int i = 0; i < n; i++) { double x = i / (double)SR; s.X[i] *= (float)(x < 0.12 ? 1 : Math.Min(1, (1.05 - x) / 0.55)); } Relay(s, 0.1, 0.12); s.PowerUp(0.12, 0.11, figure.Select(i => root + i).ToArray()); });
        void Core(S s, double root, double g = 0.35) => s.Tone(0.1, Hz(root), Hz(root), 0.95, 9, g, 1, 0.12).Tone(0.1, Hz(root + 12) * 1.002, Hz(root + 12) * 1.002, 0.95, 9, g * 0.35, 0, 0.12);
        Hum("funky", B3, s => { Core(s, B2, 0.22); s.Epiano(0.12, Ds4, 0.9, 0.5).Epiano(0.12, Fs4, 0.9, 0.5); });
        Hum("goat", Fs3, s => { Core(s, Fs2, 0.45); s.Buzz(0.1, 0.95, Hz(Fs2), 0.35, 0.35); for (int i = 0; i < 5; i++) s.Crack(0.3 + 0.13 * i, 900, 3200, 0.004, 0.2); });
        Hum("hawk", Cs5, s => s.Chord(0.1, new[] { Fs3, Cs4, Gs4 }, 0.95, 0.8, 2600, 1600, 3).Tone(0.1, Hz(Cs5), Hz(Cs5), 0.95, 9, 0.06, 1, 0.1, 0.002));
        Hum("crow", Gs3, s => { Core(s, Gs3 - 12, 0.3); s.Tone(0.1, 118, 117, 0.95, 9, 0.2, 2, 0.1).Fuzz(0.12, new[] { Gs3 - 12, Ds3 }, 0.8, 0.25, 20, 0, 0.006, 1600); });
        Hum("dub", Fs3, s => s.Wob(0.1, Fs2 - 12, 0.95, 1.2, 5.33, true, 900, 0.9).Wob(0.1, Fs2, 0.95, 0.5, 5.33, true, 1300, 0));
        Hum("rap", Cs4, s => { s.Contra(0.12, Cs3 - 12, 0.8, 0.7).Epiano(0.12, Gs4, 0.8, 0.25); for (int i = 0; i < 6; i++) s.Crack(0.2 + 0.13 * i, 1400, 4800, 0.002, 0.18); });
        Hum("punk", Gs4, s => { Core(s, Gs3 - 12, 0.15); s.Buzz(0.1, 0.95, Hz(Gs3) * 0.995, 0.45, 0.8).Bubbles(0.2, 0.7, 7, 0.3, 260, 800); });
        Hum("owl", B3, s => s.Bowing(0.08, B3, 0.95, 0.5, 0.2, false, 0.2).Bowing(0.08, Gs3, 0.95, 0.35, 0.2, false, 0.2));
        Hum("pop", Fs4, s => s.Glow(0.1, 0.95, 0.8, 4200, Fs4, B4, Cs5).Star(0.35, Fs6, 0.16, 0.3).Star(0.5, B5, 0.16, 0.3).Star(0.65, Ds6, 0.16, 0.3));
        Hum("mantis", B4, s => { foreach (double m in new[] { B3, B4, Fs5 }) s.Tone(0.1, Hz(m), Hz(m), 0.95, 9, 0.14, 0, 0.15, 0.0015).Tone(0.1, Hz(m) * 1.004, Hz(m) * 1.004, 0.95, 9, 0.12, 0, 0.15); });

        // In his hand: the workshop at full strength with the steel leaving the wheel, then the current, in the key and with the band of that boss. The song steps back for it.
        void Drawn(string art, double edge, double root, Action<S> f) => Def("draw." + art, 1, -18, 1.05, (s, v) => { old[art](s, 1); s.Draw(0.6, edge); Relay(s, 0.2, 0.5); f(s); s.PowerUp(0.22, 0.3, figure.Select(i => root + i).ToArray()).Room(0.1, 0.72); });
        Drawn("funky", 1, 64, s => s.Pop(0.22, 40, 0.3, 0.8).Clavi(0.385, 76, 0.14, 0.6).Star(0.42, 88, 0.2, 0.3));
        Drawn("goat", 0.6, 52, s => s.Guitar(0.22, 40, 0.65, 0.45, 0, 16).Fizz(0.22, 0.6, 0.4));
        Drawn("hawk", 1.25, 69, s => s.Zap(0.2, 5200, 500, 0.05, 0.25, 0.5, 6000).Chord(0.22, new[] { 57.0, 64, 71 }, 0.75, 0.8, 5000, 800, 0.4));
        Drawn("crow", 0.9, 62, s => s.Fuzz(0.22, new[] { 50.0, 57, 62 }, 0.6, 0.8, 30, -0.3, 0.006, 3000, dec: 0.4).Blade(0.5, 0.25, 0.8, 0.1));   // the ghost of the blade comes after it
        Drawn("dub", 0.9, 65, s => s.Wob(0.22, 29, 0.7, 1.8, 5.33, true, 2200, 0.8).Hit(0.22, 0.4, 0.9));
        Drawn("rap", 1, 67, s => s.Drum(0.22, 0.5).Snap(0.385, 0.35).Stab(0.22, 0.3, 1, 'p', 55, 58, 62, 65).Rub(0.55, 0.25, 67, (0.07, 2), (0.09, -1.8)));
        Drawn("punk", 0.85, 69, s => s.Power(0.22, 45, 0.45, 0.8, 0, 0.3).Snr(0.22, 0.35).Jet(0.5, 0.3, 0.2));
        Drawn("owl", 0.75, 59, s => s.Bowing(0.2, 62, 0.75, 0.6, 0, false, 0.04).Bowing(0.2, 66, 0.75, 0.5, 0, false, 0.04).Whoosh(0.5, 0.45, 850, 420, 0.9, 0.9, 0.3));
        Drawn("pop", 1.15, 69, s => s.Glow(0.22, 0.65, 1.2, 6500, 57, 61, 64, 69, 73).Glitter(0.4, 0.5, 12, 0.35));
        Drawn("mantis", 1.05, 71, s => s.Horns(0.385, 0.28, 0.7, 59, 62, 66).Shine(0.25, 0.6, Hz(90), 0.1, 0.3).Pop(0.22, 35 + 12, 0.25, 0.5));

        // ---- not yet: two damped strings, a knuckle on wood, and no reproach
        Def("refused", 2, -26, 0.32, (s, v) => s.Ghost(0, Gs3, 0.7).Ghost(0.11, Fs3, 0.8).Clavi(0.11, Fs3, 0.05, 0.25).Add(Ins.Block(430 + 30 * v, 0.6, 0.014), 0.11, 0.35).Thump(0.11, 160, 105, 0.015, 0.025, 0.5, 1.1));

        // ---- new ones: light runs around the wheel, all of them come in at once, and the pegs close
        Def("arrive", 1, -17, 1.9, (s, v) =>
        {
            double[] round = { B3, Ds4, Fs4, Gs4, B4, Cs5, Ds5, Fs5, B5 }; for (int i = 0; i < round.Length; i++) s.Star(0.055 * i, round[i], 0.2 + 0.03 * i, 0.4).Tone(0.055 * i, Hz(round[i]), Hz(round[i]), 0.07, 0.03, 0.12, 2);
            s.Groove(0, 0.55, 0.4, 1.5, B2, 0.5).Whoosh(0, 0.62, 500, 3800, 1, 0.9, 0.92);
            s.Thump(0.62, 210, 70, 0.025, 0.09, 1.1, 1.8).Add(Ins.Block(560, 0.8, 0.02), 0.62, 0.5).Blade(0.62, 0.4, 1, 0.3).Blade(0.65, 0.25, 1.3, 0.3).Horns(0.62, 0.28, 0.8, B3, Ds4, Fs4, B4).Pop(0.62, B2, 0.35, 0.7).Clap(0.62, 0.35);
            foreach (double m in new[] { B2, Fs3, B3, Ds4, Cs5 }) s.Epiano(0.62, m, 1.1, 0.4); s.Glitter(0.7, 0.8, 14, 0.25).Room(0.18, 0.82);
        });

        // ---- his own button, with every blade: out with one clean ring, home with a short slide and a click. Below a swing, for he may do it as often as he likes.
        Def("unsheathe", 2, -21, 0.42, (s, v) => s.Scrape(0, 0.07, 2600, 5200 + 200 * v, 120, 0.3, 0.8).Whoosh(0, 0.13, 2000, 6800 + 300 * v, 2.6, 0.45, 0.5).Metal(0.045, 2960 + 25 * v, 0.15, 0.75, 1.02).Metal(0.047, 2968 + 25 * v, 0.17, 0.4, 1.02));
        Def("sheathe", 2, -24, 0.28, (s, v) => s.Scrape(0, SheathClick, 3600 - 200 * v, 1900, 110, 0.3, 0.6).Whoosh(0, SheathClick, 3200, 1500, 2.2, 0.35, 0.6)
            .Thump(SheathClick, 300 - 15 * v, 170, 0.008, 0.018, 0.9, 1.3).Add(Ins.Block(740 + 40 * v, 0.6, 0.01), SheathClick, 0.45).Metal(SheathClick, 1480 + 20 * v, 0.07, 0.3, 1.01).Crack(SheathClick, 1500, 5500, 0.003, 0.45));
    }

    /// <summary>The wheel stays a guest of the shrine song: turning, click and hum lie low, a drawn blade and the arrival stand out, and every blade has a voice of its own.</summary>
    public static int CheckKatanas()
    {
        int bad = 0; void Say(string w) { bad++; Console.WriteLine("  FAIL " + w); } var all = All.Where(d => d.Name.StartsWith("sfx.katana.")).ToArray(); double light = Loudest(Render(All.First(d => d.Name == "sfx.hit.light_1"))[0]); var draws = new Dictionary<string, double[]>(); var hums = new Dictionary<string, double[]>();
        Console.WriteLine($"the katana wheel (light hit {light:F1})"); double[] edge = { 60, 150, 300, 600, 1200, 2400, 4800, 9500 };
        foreach (var d in all)
        {
            var x = Render(d)[0]; double peak = ToDb(x.Max(v => Math.Abs(v))), top = Loudest(x), end = 10 * Math.Log10(x.Skip(x.Length - SR / 200).Average(v => (double)v * v) + 1e-12), start = Math.Abs(x[0]); if (peak > -1.499 || end > top - 28 || Math.Abs(top - d.Db) > 1 || start > 0.02) Say($"{d.Name}: peak {peak:F1}, loudest {top:F1} instead of {d.Db:F1}, end {end:F1}, begins at {start:F3}");
            var into = d.Name.Contains(".draw.") ? draws : d.Name.Contains(".hum.") ? hums : null; if (into == null) continue; var f = new double[21]; /* seven bands, and how each of them dies away */ for (int b = 0; b < 7; b++) { var h = Biquad.HighPass(edge[b]); var l = Biquad.LowPass(edge[b + 1]); var z = x.Select(v => l.P(h.P(v))).ToArray(); for (int k = 0; k < 3; k++) f[b * 3 + k] = 10 * Math.Log10(z[(int)((0.25 * k) * SR)..(int)((0.25 + 0.25 * k) * SR)].Average(v => v * v) + 1e-9); } double m = f.Average(); into[d.Name] = f.Select(v => v - m).ToArray();
        }
        foreach (var (what, set) in new[] { ("draws", draws), ("hums", hums) }) { if (set.Count != Blades.Length) Say($"{set.Count} {what}"); var near = (from a in set from b in set where string.CompareOrdinal(a.Key, b.Key) < 0 select (a.Key.Split('.')[^1] + "/" + b.Key.Split('.')[^1], Math.Sqrt(a.Value.Zip(b.Value, (u, v) => (u - v) * (u - v)).Average()))).MinBy(p => p.Item2); Console.WriteLine($"  {what}: most alike {near.Item1}, {near.Item2:F1} dB apart"); if (near.Item2 < 2) Say($"{near.Item1} {what} are too much alike"); }
        // His own button: both lie below a light swing, and the click stands where the picture expects it
        double swing = Loudest(Render(All.First(d => d.Name == "sfx.player.swing_light_1"))[0]);
        foreach (var d in all.Where(d => d.Name.Contains("sheathe")))
        {
            var x = Render(d)[0]; double top = Loudest(x); int at = Array.IndexOf(x, x.MaxBy(v => Math.Abs(v))); double before = ToDb(x.Take((int)((SheathClick - 0.002) * SR)).Max(v => Math.Abs(v))), peak = ToDb(Math.Abs(x[at]));
            double heard = Enumerable.Range(0, x.Length / 240).Last(i => 10 * Math.Log10(x.Skip(i * 240).Take(240).Average(v => (double)v * v) + 1e-12) > top - 25) * 0.005; Console.WriteLine($"  {d.Name[11..]}: {top:F1} (light swing {swing:F1}), highest point {peak:F1} at {at / (double)SR * 1000:F0} ms, before {SheathClick * 1000:F0} ms {before:F1}, audible for {heard:F2} s"); if (top > swing - 2) Say($"{d.Name} is as heavy as a swing");
            if (!d.Name.Contains(".sheathe")) continue; if (at < SheathClick * SR || at > (SheathClick + 0.008) * SR) Say($"{d.Name}: the click is not at {SheathClick}"); if (before > peak - 4) Say($"{d.Name}: the slide hides the click");
        }
        // Twenty quick presses, as the game plays them (AudioRoutes.TurnPitch and TurnGain, the last one fades in 0.05 s)
        var row = new float[SR * 4]; double last = 0; for (int i = 0; i < 20; i++) { double t = 0.13 * i; var x = Render(all.First(d => d.Name == $"sfx.katana.turn_forward_{1 + i % 4}"))[0]; if (i > 0) FadeAll(row, t, 0.05); Mix(row, x, t, 0.8 * FunkyMonkey.WheelTouch.Gain(i)); if (i == 19) last = t; }
        double one = Loudest(row[..(int)(0.12 * SR)]), many = Loudest(row[(int)(0.13 * 6 * SR)..(int)(last * SR)]); Console.WriteLine($"  the first turn {one:F1}, twenty in a row {many:F1}"); if (many > one) Say("turning piles up"); return bad;
    }
}

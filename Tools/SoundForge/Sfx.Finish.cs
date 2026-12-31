using FunkyMonkey.UI;
using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// The screen after a duel (<c>sfx.finish.*</c>), one sound for every moment of the show. Seeds from 10700.
/// All of it stands in E, the key of sting.victory and sting.defeat, which may still be ringing: notes from E, F sharp, G sharp, B, C sharp, and D for the blue corners.
/// The times are those of the game: this tool compiles FinishPlan.cs, and <c>finish</c> plays whole shows with it.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>A large gong tuned to a note: the low partials speak at once, the shimmer blooms a moment later and lasts.</summary>
        public S Gong(double t, double midi, double dur, double g)
        {
            double f = Hz(midi); double[] r = { 0.5, 1, 1.5, 2, 2.52, 3.01, 3.78, 4.5, 5.3, 6.02, 7.1, 8.4 }; var ph = r.Select(_ => R.NextDouble() * Tau).ToArray(); var beat = r.Select(_ => 0.4 + 1.6 * R.NextDouble()).ToArray();
            return Gen(t, dur, x =>
            {
                double o = 0; for (int k = 0; k < r.Length; k++) { double bloom = k < 4 ? Math.Min(1, x / 0.004) : 1 - Math.Exp(-x / (0.05 + 0.03 * k)); o += Math.Sin(Tau * f * r[k] * x + ph[k]) * (1 + 0.3 * Math.Sin(Tau * beat[k] * x)) * bloom * Math.Exp(-x / (2.4 / (1 + 0.22 * k))) / (1 + 0.28 * k); }
                return o * 0.4 * g;
            }).Thump(t, 120, 42, 0.03, 0.12, g * 0.9, 1.8).Crack(t, 300, 2200, 0.02, g * 0.4);
        }
        /// <summary>A big drum with a stick on its skin.</summary>
        public S Taiko(double t, double hz, double g, double dec = 0.2) => Add(Ins.Tom(R, hz, 1, dec, 0.4), t, g).Thump(t, hz * 1.8, hz * 0.75, 0.02, dec * 0.6, g * 0.7, 1.8);
        /// <summary>A room full of people who cannot believe it: many voices that begin and end by themselves, hands, and the air between them.</summary>
        public S Crowd(double t, double dur, int people, double g)
        {
            for (int i = 0; i < people; i++) { double u = 0.45 * R.NextDouble() * R.NextDouble(); Add(Ins.Shout(R, 57 + 14 * R.NextDouble(), dur * (0.35 + 0.4 * R.NextDouble()), 0.8, i % 3), t + u * dur, g * 0.22 * (0.5 + 0.5 * R.NextDouble())); }
            for (int i = 0; i < people * 3; i++) { double u = R.NextDouble(); Crack(t + u * dur * 0.9, 900, 4200, 0.006 + 0.004 * R.NextDouble(), g * 0.16 * (1 - 0.8 * u)); }
            return Whoosh(t, dur, 1000, 1500, 0.6, g * 0.55, 0.18);
        }
        /// <summary>Paper shot out of a tube: the pop, the air, and what comes down.</summary>
        public S Cannon(double t, double g, double size) => Thump(t, 260 - 90 * size, 70, 0.015, 0.03 + 0.03 * size, g, 2.2).Crack(t, 500, 6000, 0.012 + 0.012 * size, g).Whoosh(t + 0.01, 0.2 + 0.25 * size, 3800, 1200, 0.8, g * 0.7, 0.1).Straw(t + 0.12, 0.25 + 0.45 * size, (int)(8 + 16 * size), g * 0.13);
        /// <summary>A wooden board that falls into place.</summary>
        public S Board(double t, double g, double f = 1) => Cane(t, 620 * f, g, 0.03).Thump(t, 210 * f, 82 * f, 0.016, 0.045, g, 1.8).Crack(t, 500, 3200, 0.01, g * 0.5);
        public S Epiano(double t, double midi, double dur, double g) => Add(Ins.EPiano(midi, dur, 0.75), t, g);
        public S Slapped(double t, double midi, double dur, double g, bool pop = false) => Add(Ins.SlapBass(R, midi, dur, 0.95, pop, false), t, g);
    }

    static void Finish()
    {
        const double E1 = 28, B1 = 35, E2 = 40, B2 = 47, E3 = 52, Gs3 = 56, B3 = 59, Cs4 = 61, D4 = 62, E4 = 64, Fs4 = 66, Gs4 = 68, B4 = 71, Cs5 = 73, E5 = 76, Fs5 = 78, Gs5 = 80, B5 = 83, Cs6 = 85, E6 = 88;
        double[] five = { E4, Fs4, Gs4, B4, Cs5, E5, Fs5, Gs5, B5, Cs6, E6, 90, 92, 95 };
        int seed = 10700;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D("sfx.finish." + id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x.Soft(9500).Fade(len * 0.65, len - 0.004); }); }

        // ---- it opens ----
        Def("open.c", 1, -19, 0.4, (s, v) => s.Cane(0, 1050, 1, 0.03).Cane(0.004, 1400, 0.5, 0.02).Room(0.1, 0.6));
        Def("open.b", 1, -20, 0.8, (s, v) => s.Whoosh(0, 0.6, 500, 1700, 0.8, 1, 0.4).Whoosh(0.05, 0.5, 2200, 3600, 1, 0.35, 0.5).Thump(0.02, 110, 55, 0.03, 0.08, 0.6).Slapped(0.02, E2, 0.25, 0.4));
        Def("open.s", 1, -17, 1.3, (s, v) => s.Whoosh(0, 0.5, 2600, 160, 0.8, 0.9, 0.1).Tone(0, 52, Hz(E1), 1.2, 1.2, 1, 1, 0.08).Tone(0.05, Hz(E2), Hz(E2), 1.1, 0.7, 0.35, 1, 0.2, 0.01).Thump(0, 90, 36, 0.04, 0.2, 0.9));
        Def("gong", 1, -11.5, 4.4, (s, v) => s.Gong(0, E3, 4.3, 1).Taiko(0, 55, 0.7, 0.3).Room(0.12, 0.85));
        double[] lamp = { E3, Gs3, B3, Cs4 };
        for (int i = 0; i < 4; i++)
        {
            double n = lamp[i]; Def("lamp_" + "abcd"[i], 1, -17.5, 0.55, (s, v) => s.Thump(0, 190, 90, 0.01, 0.025, 1, 2).Metal(0, 520, 0.03, 0.4, 1.02).Crack(0, 900, 5000, 0.006, 0.8).Tone(0.02, Hz(n), Hz(n), 0.5, 0.16, 0.7, 2, 0.01).Tone(0.02, Hz(n + 12), Hz(n + 12), 0.5, 0.14, 0.4, 1, 0.01).Star(0.01, n + 24, 0.3, 0.15));
        }

        // ---- the record, and Funky on it ----
        S Rolls(S s) => s.Scrape(0, 0.5, 210, 330, 24, 0.5, 0.6).Whoosh(0, 0.5, 260, 700, 0.8, 1, 0.75).Thump(0.5, 170, 80, 0.012, 0.03, 0.9).Crack(0.52, 1500, 6000, 0.005, 0.7).Straw(0.54, 0.25, 7, 0.16);
        Def("record", 1, -21, 0.85, (s, v) => Rolls(s));
        Def("record.s", 1, -19, 1.1, (s, v) => Rolls(s).Glitter(0.1, 0.8, 16, 0.35, 78, 95));
        S Lands(S s, double g) => s.Heel(0, 0.8 * g).Heel(0.018, 0.5 * g, 0.9).Thump(0, 180, 62, 0.02, 0.06, 1.1 * g, 2.2).Crack(0, 400, 3500, 0.012, 0.6 * g);
        Def("funky.b", 1, -14.5, 0.45, (s, v) => Lands(s, 1).Slapped(0, E2, 0.2, 0.5));
        // 1.6 s on his head: the swishes come faster and faster, and both feet end it
        Def("funky.spin", 1, -15.5, 1.95, (s, v) =>
        {
            Lands(s, 1).Slapped(0, E2, 0.2, 0.5); double at = 0.16, gap = 0.23; for (int i = 0; at < 1.42; i++) { s.Whoosh(at, 0.17, 900 + 130 * i, 3000 + 260 * i, 1.6, 0.5 + 0.05 * i, 0.4); if (i % 3 == 0) s.Metal(at + 0.06, 2300 + 90 * i, 0.05, 0.12, 1.02); at += gap; gap = Math.Max(0.085, gap * 0.86); }
            s.Heel(1.6, 0.9).Heel(1.625, 0.7, 0.92).Thump(1.6, 170, 66, 0.018, 0.05, 1, 2).Slapped(1.6, E3, 0.15, 0.5, true);
        });

        // ---- the boards ----
        Def("title", 1, -14.5, 0.5, (s, v) => s.Board(0, 1).Board(0.07, 0.25, 1.1).Room(0.08, 0.6));
        // it falls towards the player for 0.13 s
        Def("title.s", 1, -12.5, 0.95, (s, v) => s.Whoosh(0, 0.14, 500, 2600, 1, 1.1, 0.9).Board(0.13, 1.1, 0.85).Taiko(0.13, 70, 0.9).Horns(0.13, 0.17, 1.5, E4, Gs4, B4, D4 + 12).Slapped(0.13, E1 + 12, 0.25, 0.8).Room(0.1, 0.7).Dense(1.7));
        Def("panel", 1, -20, 0.62, (s, v) => s.Whoosh(0, 0.32, 400, 1100, 0.9, 1, 0.7).Scrape(0, 0.29, 300, 420, 40, 0.3, 0.7).Cane(0.3, 700, 1).Cane(0.42, 930, 0.7));
        Def("slash", 1, -14.5, 0.4, (s, v) => s.Blade(0, 1, 1.05, 0.08).Whoosh(0, 0.1, 2200, 6000, 1.4, 0.8, 0.5).Crack(0.07, 1200, 6500, 0.012, 0.5));

        // ---- the numbers run ----
        void Ticks(S s, double sec, int n, int from, int to, double star)
        { for (int i = 0; i < n; i++) { double u = i / (n - 1.0), m = five[from + (int)Math.Round(u * (to - from))]; s.Add(Ins.Block(Hz(m + 12), 1, 0.009), sec * u, 0.6 + 0.4 * u).Clavi(sec * u, m, 0.04, 0.4 + 0.3 * u); if (star > 0) s.Star(sec * u, m + 12, star * (0.4 + 0.6 * u), 0.05); } }
        Def("count.b", 1, -20, 0.6, (s, v) => Ticks(s, 0.45, 9, 0, 5, 0));
        Def("count.a", 1, -18, 0.85, (s, v) => Ticks(s, 0.67, 14, 0, 9, 0));
        Def("count.s", 1, -16.5, 0.95, (s, v) => { Ticks(s, 0.67, 18, 0, 12, 0.35); s.Taiko(0.67, 110, 0.5, 0.08); });

        // ---- the lights hold their breath: exactly half a second, and then nothing for an instant ----
        Def("hush", 1, -17, 0.49, (s, v) => { for (int i = 0; i < 15; i++) { double t = 0.03 * i; s.Taiko(t, 78 + (i % 2) * 6, 0.12 + 0.6 * Math.Pow(t / 0.42, 2), 0.05); } s.Inhale(0.05, 0.4, 500, 2400, 0.5); });

        // ---- the grade ----
        S Seal(S s, double g) => s.Board(0, g, 0.75).Crack(0, 300, 1800, 0.02, 0.6 * g).Straw(0.01, 0.07, 6, 0.15 * g);
        Def("grade.c", 1, -14, 0.95, (s, v) => Seal(s, 1).Plucked(0.02, E3, 0.7, 0.4).Plucked(0.05, B3, 0.7, 0.35));
        Def("grade.b", 1, -11.5, 1.1, (s, v) => Seal(s, 1).Drum(0, 0.8).Slapped(0, E2, 0.5, 0.9).Clavi(0, E4, 0.16, 0.5).Clavi(0, Gs4, 0.16, 0.5).Clavi(0, B4, 0.16, 0.5).Slapped(0.2, E3, 0.1, 0.5, true).Plucked(0.02, E4, 0.8, 0.35).Dense(1.4));
        Def("grade.a", 1, -11.8, 1.9, (s, v) => s.Taiko(0, 62, 1.1).Drum(0, 0.9).Hit(0, 0.6).Add(Ins.Cymbal(s.R, 0.9, 2), 0, 0.35).Slapped(0, E2, 0.5, 1).Slapped(0.3, E3, 0.09, 0.6, true).Slapped(0.42, D4 - 12, 0.09, 0.5, true).Slapped(0.54, E2, 0.6, 0.8)
            .Horns(0, 0.26, 2.2, E4, Gs4, B4, D4 + 12).Horns(0.54, 0.62, 1.9, E4, Gs4, B4, Cs5, E5).Hey(0, E4, 0.3, 0.45, 5).Room(0.1, 0.75).Dense(2.4));
        Def("grade.s", 1, -9.7, 4.2, (s, v) =>
        {   // drum, gong, kick, and the whole band on one chord that will not end; the trumpet climbs to the top of it, and the room loses its mind
            s.Taiko(0, 48, 1.4, 0.32).Taiko(0, 75, 0.9).Drum(0, 1.1).Hit(0, 0.7).Gong(0, E3, 4, 0.75).Add(Ins.Cymbal(s.R, 1, 2), 0, 0.5).Bang(0, 0.6, 0.05, 110);
            s.Horns(0, 1.75, 3, E3, B3, E4, Gs4, Cs5, Fs5).Horns(0, 0.16, 1, E5).Horns(0.18, 0.15, 1, Gs5).Horns(0.36, 0.15, 1.05, B5).Horns(0.54, 1.25, 1.15, E6);
            s.Slapped(0, E1 + 12, 0.5, 1.2).Slapped(0, E1, 1.6, 0.8); double[] walk = { E3, B2, D4 - 12, E3 }; for (int i = 0; i < 4; i++) s.Slapped(0.54 + 0.14 * i, walk[i], 0.1, 0.6, true);
            s.Taiko(0.36, 92, 0.6, 0.1).Taiko(0.45, 78, 0.7, 0.1).Taiko(0.54, 56, 1.1).Hit(0.54, 0.5).Add(Ins.Cymbal(s.R, 0.8, 2), 0.54, 0.3);
            for (int i = 0; i < 12; i++) s.Plucked(0.6 + 0.05 * i, five[Math.Min(13, i)], 0.5, 0.25);
            s.Taiko(1.8, 56, 1.1).Drum(1.8, 0.7).Horns(1.8, 0.2, 2.6, E4, Gs4, B4, D4 + 12, Fs5).Slapped(1.8, E2, 0.8, 0.9).Hey(0, E4, 0.5, 0.7, 9).Crowd(0.15, 3.6, 22, 1).Room(0.12, 0.85).Dense(4);
        });

        // ---- paper, gold, ribbons ----
        Def("burst.b", 1, -20, 0.5, (s, v) => s.Cannon(0, 1, 0.1));
        Def("burst", 2, -17, 1, (s, v) => s.Cannon(0, 1, 1).Cannon(0.045, 0.7, 0.8).Dense(2.2));
        All.Add(new Def("sfx.finish.rain", -31, true, () => Amb(6, 10750, (s, side) => { for (int i = 0; i < 46; i++) s.Star(6 * (i + s.R.NextDouble()) / 46, five[6 + s.R.Next(8)] + (s.R.Next(3) == 0 ? 12 : 0), 0.15 + 0.35 * s.R.NextDouble(), 0.08 + 0.12 * s.R.NextDouble()); })));
        Def("best", 1, -16, 1, (s, v) => { double[] n = { B4, E5, Gs5 }; for (int i = 0; i < 3; i++) s.Plucked(0.085 * i, n[i], 0.6, 0.6).Star(0.085 * i, n[i] + 12, 0.45, 0.25).Epiano(0.085 * i, n[i], 0.4, 0.3); s.Paper(0, 0.12, 3, 0.3); });
        Def("first", 1, -17, 1.1, (s, v) => { Seal(s, 0.7); foreach (double n in new[] { E3, B3, E4, Gs4 }) s.Epiano(0.02, n, 0.8, 0.35); s.Star(0.05, E5, 0.25, 0.4); });

        // ---- somebody is in a hurry: one chord, and it stands ----
        Def("skip.c", 1, -16, 0.8, (s, v) => Seal(s, 0.8).Plucked(0, E3, 0.6, 0.4).Plucked(0, B3, 0.6, 0.4));
        Def("skip.b", 1, -13.5, 0.9, (s, v) => Seal(s, 0.8).Drum(0, 0.6).Slapped(0, E2, 0.5, 0.9).Clavi(0, E4, 0.2, 0.5).Clavi(0, Gs4, 0.2, 0.5).Clavi(0, B4, 0.2, 0.5));
        Def("skip.a", 1, -12, 1.1, (s, v) => s.Taiko(0, 62, 0.9).Drum(0, 0.6).Horns(0, 0.45, 2, E4, Gs4, B4, Cs5, E5).Slapped(0, E2, 0.6, 0.9).Room(0.1, 0.7).Dense(1.5));
        Def("skip.s", 1, -11.2, 1.9, (s, v) => s.Taiko(0, 50, 1.2, 0.3).Drum(0, 0.9).Gong(0, E3, 1.8, 0.5).Horns(0, 0.8, 2.8, E3, E4, Gs4, Cs5, Fs5, B5).Slapped(0, E2, 0.8, 1).Add(Ins.Cymbal(s.R, 0.9, 2), 0, 0.35).Crowd(0.05, 1.7, 12, 0.7).Room(0.1, 0.8).Dense(2.6));

        // ---- and when it was not his day: an open fifth, neither glad nor sad ----
        Def("defeat", 1, -19, 2.2, (s, v) => s.Contra(0, E2, 1.6, 0.9).Epiano(0, E2, 1.8, 0.5).Epiano(0.02, B2, 1.8, 0.4).Epiano(0.04, E3, 1.8, 0.3).Plucked(0.35, B3, 1.2, 0.16));
    }

    /// <summary>What the game plays for a moment (AudioRoutes.Finish has the same table; a test in the game keeps both honest). Null: silence.</summary>
    public static string FinishId(FinishCue cue, FinishLevel level, int index)
    {
        char g = level == FinishLevel.S ? 's' : level == FinishLevel.A ? 'a' : level == FinishLevel.B ? 'b' : 'c'; string id = cue switch
        {
            FinishCue.Open => g == 'a' ? "open.b" : "open." + g, FinishCue.Gong => "gong", FinishCue.Lamp => "lamp_" + "abcd"[index % 4], FinishCue.Record => g == 's' ? "record.s" : "record", FinishCue.Funky => g == 'b' ? "funky.b" : "funky.spin",
            FinishCue.Title => g == 's' ? "title.s" : "title", FinishCue.Panel => "panel", FinishCue.Slash => "slash", FinishCue.Count => "count." + g, FinishCue.Hush => "hush", FinishCue.Grade => "grade." + g, FinishCue.Burst => g == 'b' ? "burst.b" : "burst",
            FinishCue.BestRun => "best", FinishCue.FirstWin => "first", FinishCue.Skipped => "skip." + g, FinishCue.Defeat => "defeat", _ => null
        };
        return id == null ? null : "sfx.finish." + id;
    }

    /// <summary>A whole show as the game plays it, with the ribbon and the seal. skip: somebody presses a button then. Volume of the library: 0.9.</summary>
    public static float[] FinishShow(FinishLevel level, double skip = double.PositiveInfinity)
    {
        var plan = FinishPlan.For(level, true, true); var o = new float[(int)(10 * SR)]; float[] Take(string id, int k) => Render(All.Where(d => d.Name == id || d.Name.StartsWith(id + "_") && char.IsDigit(d.Name[^1])).ElementAt(k))[0];
        void Fade(double t, double sec) { for (int i = (int)(t * SR); i < o.Length; i++) o[i] *= (float)Math.Max(0, 1 - (i / (double)SR - t) / sec); }
        void Put(float[] x, double t) { int p = (int)(t * SR); for (int i = 0; i < x.Length && p + i < o.Length; i++) o[p + i] += x[i] * 0.9f; }
        foreach (var b in plan.Beats)
        {
            if (b.At >= skip) break; if (b.Cue == FinishCue.Hush) Fade(b.At, 0.12);
            string id = FinishId(b.Cue, level, b.Index); if (id != null) Put(Take(id, b.Cue == FinishCue.Burst ? b.Index : 0), b.At);
        }
        if (skip < plan.Ready) { bool stood = skip >= plan.At(FinishCue.Grade); Fade(skip, stood ? 0.8 : 0.1); if (!stood) Put(Take(FinishId(FinishCue.Skipped, level, 0), 0), skip); }
        return o;
    }

    /// <summary>Nothing clips, alone or together; what has to end before the next moment does; and every grade is bigger than the one before.</summary>
    public static int CheckFinish()
    {
        int bad = 0; void Say(string what) { bad++; Console.WriteLine("  FAIL " + what); } Console.WriteLine("the finishing screens");
        foreach (var d in All.Where(d => d.Name.StartsWith("sfx.finish.")))
        {
            var x = Render(d)[0]; double peak = ToDb(x.Max(v => Math.Abs(v))), top = Loudest(x), end = 10 * Math.Log10(x.Skip(x.Length - SR / 200).Average(v => (double)v * v) + 1e-12);
            Console.WriteLine($"  {d.Name,-24}{x.Length / (double)SR,6:F2} s  peak {peak,6:F1}  loudest {top,6:F1}"); if (peak > -1.499 || !d.Loop && end > top - 28) Say($"{d.Name} peak {peak:F1} end {end:F1}"); if (Math.Abs(top - d.Db) > 1.2 && !d.Loop) Say($"{d.Name} is {top:F1} instead of {d.Db:F1}");
        }
        double last = -99, lastSum = -99; foreach (var level in new[] { FinishLevel.C, FinishLevel.B, FinishLevel.A, FinishLevel.S })
        {
            var x = FinishShow(level); double peak = ToDb(x.Max(v => Math.Abs(v))), top = Loudest(x), sum = 10 * Math.Log10(x.Sum(v => (double)v * v) / SR); Console.WriteLine($"  show {level}: peak {peak:F1}, loudest {top:F1}, energy {sum:F1}");
            if (peak > -0.5) Say($"show {level} peaks at {peak:F1}"); if (top < last + 0.8 || sum < lastSum + 1.5) Say($"show {level} is no bigger than the one before"); last = top; lastSum = sum;
            var plan = FinishPlan.For(level, true, true); for (double t = 0.6; t < plan.Ready; t += 0.1) { double p = ToDb(FinishShow(level, t).Max(v => Math.Abs(v))); if (p > -0.5) Say($"show {level} skipped at {t:F1} peaks at {p:F1}"); }
            double Len(string id) => Render(All.First(d => d.Name == id))[0].Length / (double)SR;
            if (level == FinishLevel.S && (plan.At(FinishCue.Hush) + Len("sfx.finish.hush") > plan.At(FinishCue.Grade) + 0.005 || plan.At(FinishCue.Funky) + 1.65 > plan.At(FinishCue.Hush))) Say("the held breath or the headspin runs into the next moment");
            if (level >= FinishLevel.B && plan.At(FinishCue.Count) + 0.67 > Math.Min(plan.At(FinishCue.Grade), plan.At(FinishCue.Hush)) + 0.03) Say($"{level}: the numbers are still running when the grade falls");
        }
        return bad;
    }
}

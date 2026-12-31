using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// What Funky throws with the other hand (<c>sfx.hand.*</c>), his hands and feet on a wall, and bosses that have been practicing. Own seeds.
/// All of it is heard constantly, so it is short and never the same twice. What lands (<c>.hit</c>, the bomb, the late pick) sits beside a sword hit and under the Closer; everything on the way there stays softer than the wind-ups of the bosses.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>A cowbell: two square-ish tones that do not quite agree (a fifth, a little too wide) through one narrow band, and the wood of the stick.</summary>
        public S Cowbell(double t, double f, double dec, double g)
        {
            double p = 0, q = 0; var bp = Biquad.BandPass(f * 1.9, 0.8);
            return Gen(t, dec * 6, x =>
            {
                p += Tau * f / SR; q += Tau * f * 1.504 / SR; double e = 0.55 * Math.Exp(-x / (dec * 0.22)) + 0.45 * Math.Exp(-x / dec);
                return bp.P(Math.Tanh(Math.Sin(p) * 5) + Math.Tanh(Math.Sin(q) * 5) * 0.9) * e * g * Math.Min(1, x / 0.0006);
            }).Crack(t, 1500, 7000, 0.004, g * 0.5).Thump(t, f * 0.6, f * 0.4, 0.008, 0.014, g * 0.35);
        }
        /// <summary>What every thrown thing has in common when it lands: a click that cuts through a band, a slap, and a body. The heavier (0 to 1), the lower and the longer.</summary>
        public S Struck(double w) => Crack(0, 2000, 6500, 0.013, 2.1 - 0.5 * w).Crack(0, 700, 3200, 0.014 + 0.01 * w, 0.6 + 0.2 * w).Thump(0, 300 - 70 * w, 92 - 30 * w, 0.014 + 0.01 * w, 0.036 + 0.045 * w, 0.95 + 0.4 * w, 2.4);
        /// <summary>Drives the whole sound into a soft ceiling: denser, so the same loudness needs no higher peak.</summary>
        public S Dense(double drive) { double max = 1e-9; foreach (float v in X) max = Math.Max(max, Math.Abs(v)); double k = drive / max; for (int i = 0; i < X.Length; i++) X[i] = (float)(Math.Tanh(X[i] * k) / Math.Tanh(drive)); return this; }
        /// <summary>Something that spins as it flies: a band of noise that comes round again and again.</summary>
        public S Spin(double t, double dur, double f, double r0, double r1, double g)
        {
            double p = 0; var a = new Svf(); return Gen(t, dur, x =>
            { double u = x / dur; p += (r0 + (r1 - r0) * u) / SR; double e = Math.Pow(0.5 + 0.5 * Math.Cos(Tau * p), 2); a.P(R.Bi(), f * (0.85 + 0.35 * e), 2.6); return a.Band * (0.2 + 0.8 * e) * Math.Min(1, x / 0.012) * Math.Pow(1 - u, 1.3) * g; });
        }
    }

    /// <summary>Own seed range, so nothing here can change the older files.</summary>
    static void OffHand()
    {
        const double D3 = 50, A3 = 57, D4 = 62, E4 = 64, A4 = 69, E6 = 88, A6 = 93;
        int seed = 7000;
        // every sound fades to nothing over its last 40 %
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D("sfx." + id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x.Fade(len * 0.6, len - 0.004); }); }

        // ---- kunai: a whisk, a bright tick ----
        Def("hand.kunai.throw", 3, -21, 0.14, (s, v) => s.Whoosh(0, 0.12, 2300 + 260 * v, 6200, 1.8, 1, 0.22).Metal(0.004, 3900 + 240 * v, 0.018, 0.14));
        Def("hand.kunai.hit", 5, -12.6, 0.3, (s, v) => s.Struck(0.2).Metal(0, 2950 + 170 * v, 0.03, 0.8, 1.02).Metal(0.003, 4300 + 150 * v, 0.016, 0.4).Add(Ins.Block(640 + 35 * v, 0.9, 0.012), 0.002, 0.7).Dense(1.8));

        // ---- cowbell: he flips it, it clonks. Always the same bell, struck a little differently ----
        Def("hand.cowbell.throw", 2, -21.5, 0.26, (s, v) => s.Whoosh(0, 0.24, 420 + 50 * v, 1300, 1, 1, 0.35).Cowbell(0.015, 562, 0.014, 0.28).Cowbell(0.115, 562, 0.01, 0.15));
        Def("hand.cowbell.hit", 4, -11.2, 0.5, (s, v) => s.Struck(0.9).Cowbell(0, 562 + 4 * (v - 1.5), 0.075 + 0.008 * v, 1.15).Dense(1.7));

        // ---- laser disc: a small zip, a mirror finish ----
        Def("hand.laser_disc.throw", 2, -21, 0.22, (s, v) => s.Zap(0, 3000 + 300 * v, 620, 0.045, 0.16, 0.5, 5200).Spin(0, 0.2, 3000, 34, 30, 0.5));
        Def("hand.laser_disc.hit", 4, -11.9, 0.34, (s, v) => s.Struck(0.35).Zap(0, 2600 + 220 * v, 240, 0.028, 0.16, 0.8, 5200).Pluck(0, A4 + new[] { 0, 3, 7, 5 }[v], 0.09, 0.6, 3800).Glass(0, 2350 + 90 * v, 0.25, 0.03).Dense(1.8));
        // up instead of down: it has not finished
        Def("hand.laser_disc.bounce", 2, -20, 0.18, (s, v) => s.Zap(0, 900 + 90 * v, 2600, 0.05, 0.1, 0.4, 5200).Glass(0, 2350 + 180 * v, 0.35, 0.02).Crack(0, 1500, 7000, 0.004, 0.5));

        // ---- lost pick: a string that somebody holds down, and later the same string without the hand, grey and far away ----
        Def("hand.guitar_pick.throw", 3, -21, 0.13, (s, v) => s.Crack(0, 2000, 7500, 0.003, 0.7).Ghost(0, D4 + new[] { 0, 3, 5 }[v], 0.7).Whoosh(0.005, 0.11, 1700, 3900, 1.6, 0.6, 0.25));
        Def("hand.guitar_pick.hit", 4, -12.2, 0.32, (s, v) => { double n = D3 + new[] { 0, 3, 5, 7 }[v]; s.Struck(0.25).Ghost(0, n, 1.2).Ghost(0.003, n + 12, 0.9).Fuzz(0, new[] { n }, 0.09, 0.35, 20, 0, 0.002, 2600, dec: 0.05).Dense(1.8); });
        Def("hand.guitar_pick.burst", 3, -11.2, 0.55, (s, v) => s.Struck(0.8).Fuzz(0, new[] { D3 + 3 * v, D3 + 7 + 3 * v }, 0.26, 0.75, 30, -0.6, 0.002, 2800, dec: 0.12).Add(Gru.Clean(s.R, D4 + 3 * v, 0.3, 0.7), 0, 0.5).Room(0.14, 0.72).Dense(1.7));

        // ---- mirror ball: glass, and four beats of an open hi-hat ----
        Def("hand.mirror_ball.throw", 2, -22, 0.3, (s, v) => { s.Whoosh(0, 0.22, 900, 2600, 1.2, 0.5, 0.35); double[] f = { 2490, 2960, 3730 }; for (int i = 0; i < 3; i++) s.Glass(0.01 + 0.045 * i, f[(i + v) % 3], 0.3, 0.035); });
        Def("hand.mirror_ball.hit", 4, -14.4, 0.34, (s, v) => s.Struck(0.4).Glass(0, new[] { 2960, 3320, 3730, 3140 }[v], 0.6, 0.035).Glass(0.008, new[] { 1980, 2220, 2490, 2090 }[v], 0.5, 0.04).Shatter(0.006, 0.14, 5, 0.3).Dense(1.7));
        // tss: the off-beat every disco record leans on, with one facet catching the light
        Def("hand.mirror_ball.burst", 2, -20, 0.26, (s, v) => s.Whoosh(0, 0.2, 7600, 6600, 1.1, 0.9, 0.06).Crack(0, 5000, 10500, 0.035, 0.5).Glass(0, Hz(v == 0 ? E6 : A6), 0.3, 0.04).Pop(0, A3 - 12, 0.05, 0.25));

        // ---- dubplate: it whirrs, it scratches ----
        Def("hand.dubplate.throw", 2, -20.5, 0.38, (s, v) => s.Rub(0, 0.3, D4, (0.045, 1.9 + 0.2 * v), (0.04, -1.4)).Spin(0.05, 0.32, 1250 + 120 * v, 19, 15, 1.1));
        Def("hand.dubplate.hit", 4, -12, 0.36, (s, v) => s.Struck(0.5).Rub(0, 1, D4 + 2 * v, (0.055, 2.6), (0.06, -2)).Crack(0.055, 1200, 5000, 0.006, 0.35).Dense(1.8));
        // into the palm, and the needle is already on it
        Def("hand.dubplate.caught", 2, -18.5, 0.24, (s, v) => s.Crack(0, 700, 3600, 0.008, 0.7).Thump(0, 290 + 20 * v, 140, 0.01, 0.022, 0.6).Rub(0.035, 0.35, D4 + 5, (0.05, 2.2)).Clavi(0.06, A4 + 5 * v, 0.07, 0.35));

        // ---- cherry bomb: a match, a toss, a fizz lower and thinner than the crackers of the rat, so nobody runs from his own ----
        Def("hand.cherry_bomb.throw", 2, -22, 0.5, (s, v) => s.Crack(0, 1800, 6000, 0.012, 0.6).Fizz(0.02, 0.46, 0.3, 0.5).Whoosh(0.03, 0.2, 480 + 60 * v, 1500, 1, 0.9, 0.35).Tone(0.04, 520 + 40 * v, 930, 0.12, 0.05, 0.16, 0, 0.008));
        Def("hand.cherry_bomb.hit", 3, -20, 0.24, (s, v) => s.Crack(0, 400, 3000, 0.018, 0.8).Thump(0, 200 + 15 * v, 72, 0.018, 0.05, 1, 2));
        Def("hand.cherry_bomb.burst", 4, -11, 0.56, (s, v) => s.Struck(1).Bang(0, 1, 0.034 + 0.003 * v, 160 + 10 * v).Whoosh(0.01, 0.32, 1700, 300, 0.8, 0.9, 0.06).Crack(0.075 + 0.012 * v, 1200, 6500, 0.006, 0.4).Crack(0.14, 1200, 6500, 0.005, 0.25).Room(0.1, 0.68).Dense(2.8));

        // ---- the hand itself ----
        Def("hand.denied", 2, -25, 0.07, (s, v) => s.Add(Ins.Block(640 + 40 * v, 0.7, 0.005)).Crack(0, 1200, 4500, 0.002, 0.4).Add(Ins.Block(520 + 40 * v, 0.5, 0.004), 0.028, 0.6));
        // heard more often than any other: a fingernail on a pocket
        Def("hand.charge", 3, -30, 0.06, (s, v) => s.Add(Ins.Block(1320 + 110 * v, 0.5, 0.005)).Tone(0, 660 + 55 * v, 660 + 55 * v, 0.05, 0.012, 0.25, 0, 0.002));

        // ---- walls ----
        Def("player.wall_grab", 3, -20, 0.17, (s, v) => s.Thump(0, 230 + 18 * v, 110, 0.012, 0.024, 0.7).Crack(0, 500, 2800, 0.012, 0.6).Thump(0.035, 300 + 20 * v, 150, 0.008, 0.012, 0.35).Whoosh(0.03, 0.09, 1500, 800, 1.3, 0.35, 0.2));
        // a swell of 0.3 s; the game starts the next one every 0.15 s, so they melt into one scrape for as long as he slides
        Def("player.wall_slide", 4, -30, 0.3, (s, v) => { var a = new Svf(); double grit = 0; s.Gen(0, 0.3, x => { grit += (s.R.Bi() - grit) * 0.012; a.P(s.R.Bi(), 980 + 70 * v + 2600 * grit, 1.1); return a.Band * Math.Sin(Math.PI * x / 0.3) * (1 + 5 * Math.Abs(grit)); }); });
        Def("player.wall_jump", 2, -18, 0.22, (s, v) => s.Thump(0, 250 + 20 * v, 80, 0.016, 0.032, 0.9).Crack(0, 600, 3200, 0.014, 0.7).Whoosh(0.01, 0.18, 650 + 70 * v, 2700, 1.1, 0.9, 0.25).Tone(0.005, 210 + 14 * v, 450, 0.12, 0.05, 0.3, 1));

        // ---- bosses that have been practicing ----
        // somebody opens the oven door: low fire that leans in and goes back, no attack, no pitch
        Def("boss.grown", 1, -17, 1.2, (s, v) => { s.Whoosh(0, 1.15, 110, 330, 0.7, 1.6, 0.42).Whoosh(0.05, 1.0, 420, 950, 0.8, 0.45, 0.45).Tone(0, 48, 66, 1.1, 9, 0.3, 1, 0.35); for (int i = 0; i < 9; i++) s.Crack(0.25 + 0.65 * s.R.NextDouble(), 900, 3600, 0.004, 0.16); s.Room(0.1, 0.74); });
        // one chord on a tape that runs backwards into itself: here it comes again. A warning, so as clear as any other
        Def("boss.echoed", 1, -14.5, 0.42, (s, v) => s.Whoosh(0, 0.2, 500, 2100, 1.3, 0.9, 0.95).Tone(0, Hz(E4), Hz(E4), 0.2, 9, 0.3, 1, 0.17).Tone(0.2, Hz(E4), Hz(E4), 0.2, 0.06, 0.6, 1, 0.002).Tone(0.29, Hz(E4), Hz(E4), 0.12, 0.04, 0.3, 1, 0.002).Crack(0.2, 800, 4500, 0.008, 0.5).Room(0.12, 0.72));

        // ---- a flight that ends at a wall or on the floor. Below the rest, because the seeds count up ----
        Def("hand.cowbell.bounce", 2, -18.5, 0.24, (s, v) => s.Cowbell(0, 562, 0.026, 0.9).Thump(0, 180 + 15 * v, 80, 0.012, 0.025, 0.7).Cowbell(0.075 + 0.02 * v, 562, 0.014, 0.35));
        Def("hand.kunai.bounce", 3, -23, 0.09, (s, v) => s.Add(Ins.Block(760 + 70 * v, 0.7, 0.007)).Metal(0, 2700 + 200 * v, 0.012, 0.25).Thump(0, 280, 150, 0.008, 0.012, 0.3));

        // ---- what the target adds: armor or a boss nobody can touch, and one who is already reeling ----
        seed = 7100;
        // it glances off: hard, high and hollow, no body at all, and away it whirrs
        Def("hand.blocked", 3, -14.5, 0.34, (s, v) => s.Metal(0, 1240 + 110 * v, 0.05, 0.9, 1.03).Metal(0.002, 2050 + 140 * v, 0.03, 0.5).Crack(0, 1800, 7000, 0.006, 0.8).Add(Ins.Block(880 + 60 * v, 0.8, 0.008)).Tone(0.03, 900 + 60 * v, 2100, 0.2, 0.06, 0.3, 0, 0.01).Dense(2.2));
        // on top of the hit: a second, deeper blow and a bright crunch
        Def("hand.dazed", 3, -18.5, 0.4, (s, v) => s.Thump(0, 150 + 10 * v, 52, 0.03, 0.085, 1.1, 2.2).Crack(0.012, 1500, 5500, 0.022, 0.8).Metal(0.012, 1500 + 120 * v, 0.06, 0.35, 1.02));
    }

    /// <summary>
    /// What flies stays short and softer than the quietest warning of a boss. What lands has to be heard: between the light sword hit less 1.5 dB and the heavy one, never above the Closer, and with at least three takes.
    /// </summary>
    public static int CheckOffHand()
    {
        double Top(Def d) => Loudest(Render(d)[0]);
        double warning = All.Where(d => d.Name.EndsWith(".telegraph")).Min(d => d.Db), light = All.First(d => d.Name.StartsWith("sfx.hit.light")).Db, heavy = All.First(d => d.Name.StartsWith("sfx.hit.heavy")).Db;
        string[] under = { "cherry_bomb.hit", "gold_record.burst", "mirror_ball.burst", "raven_quill.burst", "hand.dazed" };   // sound together with something else, or before it
        int bad = 0; Console.WriteLine($"quietest warning of a boss {warning:F1}, sword {light:F1} and {heavy:F1}\nsound                              sec    peak  loud50     end");
        foreach (var d in All.Where(d => d.Name.StartsWith("sfx.hand.") || d.Name.StartsWith("sfx.player.wall_") || d.Name is "sfx.boss.grown" or "sfx.boss.echoed"))
        {
            var x = Render(d)[0]; double len = x.Length / (double)SR, peak = ToDb(x.Max(v => Math.Abs(v))), top = Loudest(x), end = 10 * Math.Log10(x.Skip(x.Length - SR / 200).Average(v => (double)v * v) + 1e-12);
            bool boss = d.Name.StartsWith("sfx.boss."), lands = d.Name.StartsWith("sfx.hand.") && (d.Name.Contains(".hit") || d.Name.Contains(".burst") || d.Name.Contains("hand.blocked") || d.Name.Contains("hand.dazed")), accent = under.Any(d.Name.Contains);
            bool fail = peak > -1.499 || end > top - 30 || (!boss && len > 0.6) || (lands ? top > heavy + 0.05 || !accent && top < light - 1.6 : top > (boss ? -14 : warning + 0.05));
            if (fail) bad++; Console.WriteLine($"{d.Name,-32}{len,6:F2}{peak,8:F2}{top,8:F1}{end,8:F1}{(fail ? "  FAIL" : "")}");
        }
        foreach (string hit in All.Where(d => d.Name.StartsWith("sfx.hand.") && d.Name.Contains(".hit")).Select(d => d.Name[..(d.Name.IndexOf(".hit") + 4)]).Distinct())
            if (All.Count(d => d.Name.StartsWith(hit)) < 3) { bad++; Console.WriteLine($"{hit}: fewer than three takes  FAIL"); }
        return bad;
    }
}

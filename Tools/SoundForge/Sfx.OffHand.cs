using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// What Funky throws with the other hand (<c>sfx.hand.*</c>), his hands and feet on a wall, and bosses that have been practicing. Own seeds.
/// All of it is heard constantly, so it is short, soft and never the same twice. The wind-ups of the bosses stay on top: only the cherry bomb, the cowbell and the second blow of the pick come near them, and those are over at once.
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
        Def("hand.kunai.hit", 3, -17.5, 0.16, (s, v) => s.Metal(0, 3150 + 260 * v, 0.022, 0.8, 1.02).Crack(0, 1800, 9000, 0.005, 0.9).Thump(0, 420 + 20 * v, 210, 0.006, 0.01, 0.22));

        // ---- cowbell: he flips it, it clonks. Always the same bell, struck a little differently ----
        Def("hand.cowbell.throw", 2, -21.5, 0.26, (s, v) => s.Whoosh(0, 0.24, 420 + 50 * v, 1300, 1, 1, 0.35).Cowbell(0.015, 562, 0.014, 0.28).Cowbell(0.115, 562, 0.01, 0.15));
        Def("hand.cowbell.hit", 3, -14.5, 0.42, (s, v) => s.Cowbell(0, 562 + 5 * (v - 1), 0.07 + 0.008 * v, 1).Thump(0, 210, 85, 0.014, 0.035, 0.5));

        // ---- laser disc: a small zip, a mirror finish ----
        Def("hand.laser_disc.throw", 2, -21, 0.22, (s, v) => s.Zap(0, 3000 + 300 * v, 620, 0.045, 0.16, 0.5, 5200).Spin(0, 0.2, 3000, 34, 30, 0.5));
        Def("hand.laser_disc.hit", 3, -17.5, 0.2, (s, v) => s.Zap(0, 2100 + 220 * v, 260, 0.022, 0.1, 0.6, 4800).Pluck(0, A4 + new[] { 0, 3, 7 }[v], 0.05, 0.5, 3600).Crack(0, 1200, 7000, 0.006, 0.7).Thump(0, 300, 130, 0.01, 0.02, 0.4));
        // up instead of down: it has not finished
        Def("hand.laser_disc.bounce", 2, -20, 0.18, (s, v) => s.Zap(0, 900 + 90 * v, 2600, 0.05, 0.1, 0.4, 5200).Glass(0, 2350 + 180 * v, 0.35, 0.02).Crack(0, 1500, 7000, 0.004, 0.5));

        // ---- lost pick: a string that somebody holds down, and later the same string without the hand, grey and far away ----
        Def("hand.guitar_pick.throw", 3, -21, 0.13, (s, v) => s.Crack(0, 2000, 7500, 0.003, 0.7).Ghost(0, D4 + new[] { 0, 3, 5 }[v], 0.7).Whoosh(0.005, 0.11, 1700, 3900, 1.6, 0.6, 0.25));
        Def("hand.guitar_pick.hit", 3, -17.5, 0.17, (s, v) => s.Ghost(0, D3 + new[] { 0, 3, 5 }[v], 1).Ghost(0.003, D4 + new[] { 0, 3, 5 }[v], 0.7).Crack(0, 1500, 6500, 0.005, 0.6).Thump(0, 250, 120, 0.01, 0.02, 0.45));
        Def("hand.guitar_pick.burst", 2, -15, 0.5, (s, v) => s.Fuzz(0, new[] { D3 + 3 * v, D3 + 7 + 3 * v }, 0.24, 0.5, 26, -0.6, 0.002, 1900, dec: 0.12).Add(Gru.Clean(s.R, D4 + 3 * v, 0.3, 0.7), 0, 0.5).Crack(0, 500, 3000, 0.014, 0.7).Thump(0, 210, 80, 0.018, 0.04, 0.7).Room(0.16, 0.72));

        // ---- mirror ball: glass, and four beats of an open hi-hat ----
        Def("hand.mirror_ball.throw", 2, -22, 0.3, (s, v) => { s.Whoosh(0, 0.22, 900, 2600, 1.2, 0.5, 0.35); double[] f = { 2490, 2960, 3730 }; for (int i = 0; i < 3; i++) s.Glass(0.01 + 0.045 * i, f[(i + v) % 3], 0.3, 0.035); });
        Def("hand.mirror_ball.hit", 3, -19, 0.2, (s, v) => s.Glass(0, new[] { 2960, 3320, 3730 }[v], 0.7, 0.028).Glass(0.012, new[] { 1980, 2220, 2490 }[v], 0.45, 0.03).Thump(0, 300, 140, 0.01, 0.018, 0.4));
        // tss: the off-beat every disco record leans on, with one facet catching the light
        Def("hand.mirror_ball.burst", 2, -20, 0.26, (s, v) => s.Whoosh(0, 0.2, 7600, 6600, 1.1, 0.9, 0.06).Crack(0, 5000, 10500, 0.035, 0.5).Glass(0, Hz(v == 0 ? E6 : A6), 0.3, 0.04).Pop(0, A3 - 12, 0.05, 0.25));

        // ---- dubplate: it whirrs, it scratches ----
        Def("hand.dubplate.throw", 2, -20.5, 0.38, (s, v) => s.Rub(0, 0.3, D4, (0.045, 1.9 + 0.2 * v), (0.04, -1.4)).Spin(0.05, 0.32, 1250 + 120 * v, 19, 15, 1.1));
        Def("hand.dubplate.hit", 3, -17.5, 0.2, (s, v) => s.Rub(0, 0.6, D4 + 2 * v, (0.055, 2.4), (0.05, -1.8)).Crack(0, 900, 5500, 0.007, 0.7).Thump(0, 260, 110, 0.012, 0.026, 0.6));
        // into the palm, and the needle is already on it
        Def("hand.dubplate.caught", 2, -18.5, 0.24, (s, v) => s.Crack(0, 700, 3600, 0.008, 0.7).Thump(0, 290 + 20 * v, 140, 0.01, 0.022, 0.6).Rub(0.035, 0.35, D4 + 5, (0.05, 2.2)).Clavi(0.06, A4 + 5 * v, 0.07, 0.35));

        // ---- cherry bomb: a match, a toss, a fizz lower and thinner than the crackers of the rat, so nobody runs from his own ----
        Def("hand.cherry_bomb.throw", 2, -22, 0.5, (s, v) => s.Crack(0, 1800, 6000, 0.012, 0.6).Fizz(0.02, 0.46, 0.3, 0.5).Whoosh(0.03, 0.2, 480 + 60 * v, 1500, 1, 0.9, 0.35).Tone(0.04, 520 + 40 * v, 930, 0.12, 0.05, 0.16, 0, 0.008));
        Def("hand.cherry_bomb.hit", 2, -17.5, 0.22, (s, v) => s.Crack(0, 400, 3000, 0.018, 0.8).Thump(0, 240 + 20 * v, 85, 0.016, 0.035, 0.8));
        Def("hand.cherry_bomb.burst", 3, -12, 0.55, (s, v) => s.Bang(0, 1, 0.032 + 0.004 * v, 165 + 14 * v).Whoosh(0.01, 0.3, 1700, 380, 0.8, 0.8, 0.06).Crack(0.075 + 0.015 * v, 1200, 6500, 0.006, 0.35).Crack(0.14, 1200, 6500, 0.005, 0.2).Room(0.1, 0.68));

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
    }

    /// <summary>These sounds never get in the way: short, silent at the end, and softer than the quietest warning of a boss. The blast must stay under the rat's own; the cowbell and the late pick may reach -14.</summary>
    public static int CheckOffHand()
    {
        double Top(Def d) => Loudest(Render(d)[0]);
        double warning = All.Where(d => d.Name.EndsWith(".telegraph")).Min(d => d.Db), blast = Top(All.First(d => d.Name == "sfx.punk.blast_1"));
        int bad = 0; Console.WriteLine($"quietest warning of a boss {warning:F1}, blast of the rat {blast:F1}\nsound                              sec    peak  loud50     end");
        foreach (var d in All.Where(d => d.Name.StartsWith("sfx.hand.") || d.Name.StartsWith("sfx.player.wall_") || d.Name is "sfx.boss.grown" or "sfx.boss.echoed"))
        {
            var x = Render(d)[0]; double len = x.Length / (double)SR, peak = ToDb(x.Max(v => Math.Abs(v))), top = Loudest(x), end = 10 * Math.Log10(x.Skip(x.Length - SR / 200).Average(v => (double)v * v) + 1e-12);
            bool boss = d.Name.StartsWith("sfx.boss."), bomb = d.Name.Contains("cherry_bomb.burst"), bell = d.Name.Contains("cowbell.hit"), pick = d.Name.Contains("guitar_pick.burst");
            bool fail = peak > -1.499 || end > top - 30 || (!boss && len > 0.56) || (bomb ? top > blast - 2 : bell || pick || boss ? top > -14 : top > warning + 0.05);
            if (fail) bad++; Console.WriteLine($"{d.Name,-32}{len,6:F2}{peak,8:F2}{top,8:F1}{end,8:F1}{(fail ? "  FAIL" : "")}");
        }
        return bad;
    }
}

using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// What the bosses learned while their rivals fell: one new ability each (<c>sfx.&lt;voice&gt;.&lt;attack&gt;.telegraph</c> and <c>.impact</c>), the goat's hide and his hammer's answer. Own seeds.
/// The wind-ups are warnings nobody has heard before, so each has a shape of its own and is as strong as the others of its boss. What flies afterwards uses the hazard sounds that exist.
/// </summary>
public static partial class Sfx
{
    static void Grown()
    {
        const double E2 = 40, D2 = 38, A2 = 45, D3 = 50, F2 = 41, F3 = 53, G3 = 55, A3 = 57, Bb3 = 58, C4 = 60, D4 = 62, F4 = 65, Ab4 = 68, A4 = 69, Bb4 = 70, C5 = 72, D5 = 74, Eb5 = 75, E5 = 76, F5 = 77, Ab5 = 80, A5 = 81;
        int seed = 7200;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D("sfx." + id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x; }); }

        // ---- Metal Goat. He raises the horns and the crowd parts: two halves of a hall roar at each other, a stomp between them, fire coming up at both ends ----
        Def("goat.wall_of_death.telegraph", 1, -12.5, 1.1, (s, v) =>
        {
            s.Voice(0, 0.75, 84, 150, 460, 950, 0.8, 0.5, 0.04); for (int i = 0; i < 4; i++) { double t = 0.04 + 0.26 * i; s.Thump(t, 160, 52, 0.02, 0.06, 0.6 + 0.12 * i).Chug(t, i % 2 == 0 ? 40 : 41, 0.4 + 0.12 * i).Hey(t + (i % 2 == 0 ? 0 : 0.02), i % 2 == 0 ? 52 : 57, 0.13, 0.4 + 0.1 * i, 6); }
            s.Whoosh(0.1, 0.98, 240, 1700, 0.8, 1, 0.95).Guitar(0.55, 28, 0.52, 0.4, 7, 28);
        });
        // now they run
        Def("goat.wall_of_death.impact", 2, -10, 1.6, (s, v) =>
        {
            s.Guitar(0, 28, 1.3, 0.55, 0, 30).Guitar(0.006, E2 + v, 1.1, 0.45, 0, 28).Thump(0, 230, 37, 0.05, 0.24, 1.3, 2.8).Crack(0, 250, 6000, 0.06, 1).Hey(0, 57, 0.5, 0.6, 12, 1);
            for (int i = 0; i < 8; i++) s.Thump(0.16 + 0.13 * i, 150, 54, 0.02, 0.045, 0.6 - 0.05 * i).Crack(0.16 + 0.13 * i, 250, 1900, 0.022, 0.35 - 0.03 * i); s.Whoosh(0.03, 1.4, 320, 1300, 0.7, 1, 0.3).Room(0.22, 0.8);
        });
        // a blow on something that does not care: iron under wool, no ring
        Def("goat.absorb", 3, -16, 0.26, (s, v) => s.Metal(0, 330 + 34 * v, 0.03, 0.9, 0.86).Metal(0.004, 505 + 30 * v, 0.02, 0.4, 0.9).Thump(0, 190, 80, 0.014, 0.035, 0.7).Crack(0, 250, 1700, 0.01, 0.7));
        // the ground says it again, from further down
        Def("goat.hammer_answer", 2, -13.5, 0.8, (s, v) => s.Thump(0, 150, 38 + 2 * v, 0.045, 0.15, 1.1, 2.2).Crack(0, 160, 1500, 0.05, 0.7).Metal(0.01, 290 + 20 * v, 0.14, 0.25).Rubble(0.03, 0.35, 6, 0.25).Room(0.18, 0.78));

        // ---- Synth Hawk. His chord comes apart: every note once here, once there, and the picture tears ----
        Def("hawk.hologram.telegraph", 1, -13.5, 0.74, (s, v) =>
        {
            double[] n = { A5, E5, C5, A4 }; for (int i = 0; i < 4; i++) { double t = 0.15 * i; s.Pluck(t, n[i], 0.09, 0.9, 5200).Pluck(t + 0.06, n[i] + 0.35, 0.07, 0.55, 3200).Buzz(t + 0.09, 0.045, 110 + 55 * i, 0.5); }
            s.Zap(0.58, 600, 4200, 0.05, 0.15, 0.6).Whoosh(0.1, 0.63, 5200, 1100, 2, 0.8, 0.9);
        });
        // three steps, at 0.1, 0.6 and 1.1 s; from each a line climbs for the 0.7 s until its column goes off (which has a sound of its own)
        Def("hawk.hologram.impact", 1, -12.5, 1.9, (s, v) =>
        {
            double[] n = { A3, C4, E5 - 12 }; for (int i = 0; i < 3; i++)
            { double t = 0.1 + 0.5 * i; s.Zap(t, 4600, 240, 0.03, 0.14, 0.9).Zap(t + 0.05, 500, 2900, 0.04, 0.12, 0.45).Thump(t, 190, 70, 0.015, 0.035, 0.7).Crack(t, 1200, 8000, 0.01, 0.6).Tone(t + 0.04, Hz(n[i] + 12), Hz(n[i] + 24), 0.66, 9, 0.28, 1, 0.5).Tone(t + 0.04, Hz(n[i] + 12.15), Hz(n[i] + 24.15), 0.66, 9, 0.2, 1, 0.5); }
        });

        // ---- Kurt Crowbain. Somebody turns the dial of an old radio, and there is nothing on any station ----
        Def("crow.static.telegraph", 1, -13, 0.84, (s, v) =>
        {
            var a = new Svf(); double p = 0; s.Gen(0, 0.83, x => { double u = x / 0.83, dial = 700 + 2300 * Math.Abs(Math.Sin(Tau * (0.4 * u + 0.9 * u * u))); p += Tau * (dial * 0.42) / SR; a.P(s.R.Bi(), dial, 2.2); double cut = Math.Sin(Tau * 13 * x) > -0.55 ? 1 : 0.25; return (a.Band * 1.1 + 0.16 * Math.Sin(p)) * (0.35 + 0.65 * u) * cut * Math.Min(1, x / 0.01); });
            double[] at = { 0, 0.27, 0.5, 0.68 }; for (int i = 0; i < 4; i++) s.Crack(at[i], 900, 6000, 0.006, 0.9).Add(Ins.Block(620 + 80 * i, 0.6, 0.007), at[i], 0.7); s.Fuzz(0.3, new[] { D3, 56 }, 0.52, 0.45, 40, 1, 0.004, 2400, dec: 9);
        });
        // both amps at once; the low one comes up first (0.6 s), the high one after it (1.0 s). The waves themselves sound when they leave
        Def("crow.static.impact", 2, -11.5, 1.35, (s, v) =>
        {
            s.Fuzz(0, new[] { D2, A2, D3 + v * 0.3 }, 0.9, 0.7, 52, 0, 0.004, 2600).Thump(0, 200, 42, 0.04, 0.16, 1, 2.4).Crack(0, 300, 5500, 0.05, 0.9);
            var a = new Svf(); var b = new Svf(); s.Gen(0.05, 0.6, x => { a.P(s.R.Bi(), 420, 0.9); return a.Band * Math.Pow(x / 0.6, 1.6) * 1.1; }).Gen(0.35, 0.68, x => { b.P(s.R.Bi(), 2300 + 200 * v, 1.2); return b.Band * Math.Pow(x / 0.68, 1.8) * 0.8; }).Howl(0.35, F4 + 12, 0.65, 0.22, 0.5, 0.5, F4, 0.5, 0.05).Room(0.15, 0.76);
        });

        // ---- Bass Peacock. Seven feathers, one after another, go round him in a ring and stay there ringing ----
        Def("dub.plume_halo.telegraph", 1, -13, 0.79, (s, v) =>
        {
            double[] n = { F4, Ab4, C5, Eb5, F5, Ab5, 84 }; for (int i = 0; i < 7; i++) { double t = 0.088 * i; s.Chime(t, n[i], 0.7 + 0.05 * i, 0.3).Metal(t, 2300 + 230 * i, 0.02, 0.4).Whoosh(t, 0.1, 1300 + 350 * i, 3800, 1.8, 0.7, 0.4); }
            s.Wob(0, F2, 0.78, 0.55, 4.67, false, 1800).Whoosh(0.45, 0.33, 900, 4800, 1.3, 0.9, 0.93);
        });
        // the wub sets them loose. Every 0.3 s one turns its tip (a small gleam, higher each time), and 0.35 s later it leaves
        Def("dub.plume_halo.impact", 1, -12.5, 2.3, (s, v) =>
        {
            s.Boom(0, 0.4, 0.8, 18).Wob(0, F2, 0.45, 0.8, 4.67, true).Hit(0, 0.4, 1.2, 0.05).Fan(0, 0.1, 7, 2000, 3600, 0.5); double[] n = { F4, Ab4, C5, Eb5, F5, Ab5, 84 };
            for (int i = 0; i < 7; i++) s.Chime(0.3 * i + 0.02, n[i] + 12, 0.75, 0.09).Metal(0.3 * i + 0.02, 3100 + 150 * i, 0.018, 0.45).Wob(0.3 * i, F2 + (i % 2) * 3, 0.13, 0.4);
        });

        // ---- MC Bamboo. The hi-hat doubles, he takes one very deep breath ----
        Def("rap.double_time.telegraph", 1, -12.5, 0.78, (s, v) =>
        {
            double t = 0, gap = 0.16; for (int i = 0; t < 0.66; i++) { s.Crack(t, 4200, 11000, 0.014, 0.8 + 0.4 * t).Cane(t, i % 2 == 0 ? 640 : 860, 0.45 + 0.4 * t, 0.018); if (t > 0.3) gap = 0.08; if (t > 0.52) gap = 0.04; t += gap; }
            s.Whoosh(0.05, 0.62, 650, 2500, 1.5, 1.4, 0.9).Rub(0.66, 0.9, D4, (0.05, 2.6), (0.05, -2.8)).Drum(0, 0.6).Drum(0.32, 0.6);
        });
        // five words, 0.1 s in and every 0.42 s: the low ones (1, 3, 5) sit on the kick, the high ones (2, 4) on the snare. The words are spoken by the hazards
        Def("rap.double_time.impact", 1, -12, 2.1, (s, v) =>
        {
            for (int i = 0; i < 5; i++) { double t = 0.105 + 0.42 * i; bool high = i % 2 == 1; if (high) s.Snap(t, 0.8, 0.6).Cane(t, 980, 0.6).Stab(t, 0.09, 0.5, 'p', D5, F5); else s.Drum(t, 0.95).Cane(t, 420, 0.6).Contra(t, i == 4 ? 31 + 12 : 34 + 12, 0.14, 0.8).Stab(t, 0.09, 0.45, 'p', G3, Bb3, D4); for (int k = 0; k < 4; k++) s.Crack(t + 0.105 * k, 4500, 10000, 0.01, k == 2 ? 0.45 : 0.28); }
            s.Fade(1.95, 2.09);
        });

        // ---- Punk Rat. A match, a giggle, and something round that is already hissing ----
        Def("punk.smoke_out.telegraph", 1, -12.5, 0.59, (s, v) => s.Crack(0, 1500, 7000, 0.02, 0.9).Whoosh(0, 0.13, 1800, 6000, 1, 1.2, 0.7).Fizz(0.1, 0.48, 1, 1).Snicker(0.13, 4, 0.085, 0.85, 680).Tin(0.5, 620, 0.7, 0.03).Tone(0.12, 900, 2100, 0.45, 9, 0.22, 1, 0.3));
        // paff. Then two pairs of feet, or one, or none: the ear must not know which way he went
        Def("punk.smoke", 2, -13, 1.15, (s, v) =>
        {
            s.Thump(0, 260, 70, 0.02, 0.06, 0.9, 2).Crack(0, 250, 2600, 0.05, 1).Whoosh(0, 0.75, 1500, 420, 0.7, 1.4, 0.08).Claws(0.22, 0.8, 15, 0.32); for (int i = 0; i < 6; i++) s.Whoosh(0.2 + 0.14 * i, 0.12, 900, 1700, 1.2, 0.35, 0.4);
        });
        // out of the cloud and onto his nose
        Def("punk.smoke_out.impact", 2, -10, 0.85, (s, v) => s.Beater(0, 1).Thump(0, 220, 50, 0.03, 0.1, 1, 2.6).Crack(0, 300, 7000, 0.035, 1).Power(0, A2 + 5 * v, 0.26, 0.7, 3, 0.12).Rat(0, 0.2, 700 + 60 * v, 480, 0.6, 1600, 1200).Whoosh(0, 0.5, 1700, 380, 0.7, 1.1, 0.07).Claws(0.1, 0.2, 5, 0.3).Room(0.12, 0.7));
        // there he is: a squeak that climbs with him and falls with him, 0.52 s from the leap to the landing
        Def("punk.smoke_leap", 1, -12.5, 0.5, (s, v) => s.Rat(0, 0.2, 620, 1250, 1, 1500, 2200, 0.3).Tone(0.2, 1500, 420, 0.29, 9, 0.35, 1, 0.02).Whoosh(0, 0.2, 500, 2800, 1.1, 1.2, 0.5).Whoosh(0.2, 0.29, 3000, 600, 1.2, 1.1, 0.85));
    }

    static readonly (string id, double wind, string like)[] NewAbilities =
    {
        ("sfx.goat.wall_of_death", 1.15, "sfx.goat."), ("sfx.hawk.hologram", 0.75, "sfx.hawk."), ("sfx.crow.static", 0.85, "sfx.crow."),
        ("sfx.dub.plume_halo", 0.8, "sfx.dub."), ("sfx.rap.double_time", 0.8, "sfx.rap."), ("sfx.punk.smoke_out", 0.6, "sfx.punk."), ("sfx.owl.night_terror", 0.7, "sfx.owl."),
    };

    /// <summary>A new wind-up ends before the blow, and is no softer than the middle one of its boss's older wind-ups; the blow keeps to the range of his other blows.</summary>
    public static int CheckGrown()
    {
        int bad = 0; Console.WriteLine("new ability               sec  loud50  his others       blow  his others        end");
        foreach (var (id, wind, voice) in NewAbilities)
        {
            double[] Old(string end) => All.Where(d => d.Name.StartsWith(voice) && !d.Name.StartsWith(id) && d.Name.Contains(end)).Select(d => d.Db).Order().ToArray();
            var x = Render(All.First(d => d.Name == id + ".telegraph"))[0]; var blows = All.Where(d => d.Name.StartsWith(id + ".impact")).Select(d => Render(d)[0]).ToList(); double[] w = Old(".telegraph"), b = Old(".impact");
            double len = x.Length / (double)SR, top = Loudest(x), blow = blows.Max(Loudest), end = blows.Append(x).Max(c => Math.Abs(c[^1])), peak = ToDb(blows.Append(x).Max(c => c.Max(q => Math.Abs(q))));
            bool fail = len > wind || top < w[w.Length / 2] - 0.6 || blow < b[0] || blow > b[^1] || end > 0.001 || peak > -1.499; if (fail) bad++;
            Console.WriteLine($"{id,-24}{len,5:F2}{top,8:F1}  {w[0],5:F1} to {w[^1],5:F1}{blow,8:F1}  {b[0],5:F1} to {b[^1],5:F1}{end,8:F4}{(fail ? "  FAIL" : "")}");
        }
        return bad;
    }
}

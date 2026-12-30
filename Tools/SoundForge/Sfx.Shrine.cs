using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// The Shrine: a dummy of straw on a wooden post, its mat, and the evening before the last fight (<c>sfx.dummy.*</c>, <c>sfx.shrine.*</c>). Seeds from 10500.
/// Straw and wood have no pitch, because somebody will strike them a thousand times over the music. Dusk and door use the five notes the recorded shrine song stands on (measured): B, C sharp, D sharp, F sharp, G sharp.
/// </summary>
public static partial class Sfx
{
    sealed partial class S
    {
        /// <summary>A bundle of straw that gives way: many stalks, most of them at once.</summary>
        public S Straw(double t, double dur, int n, double g) { for (int i = 0; i < n; i++) { double u = Math.Pow(R.NextDouble(), 2.2); Crack(t + u * dur, 900 + 900 * R.NextDouble(), 3800 + 2200 * R.NextDouble(), 0.004 + 0.004 * R.NextDouble(), g * (1 - 0.7 * u) * (0.5 + 0.5 * R.NextDouble())); } return this; }
    }

    static void ShrineSounds()
    {
        int seed = 10500;
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D("sfx." + id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x.Soft(8000).Fade(len * 0.6, len - 0.004); }); }
        const double B2 = 47, Fs3 = 54, B3 = 59, Cs4 = 61, Ds4 = 63, Fs4 = 66, Gs4 = 68, B4 = 71, Ds5 = 75, Fs5 = 78;

        Def("dummy.thud", 3, -22, 0.2, (s, v) => s.Thump(0, 170 + 18 * v, 95, 0.014, 0.03, 1, 1.3).Straw(0, 0.09, 14, 0.45).Whoosh(0, 0.07, 1500, 700, 0.8, 0.5, 0.05));
        // the post turns in its socket and comes to rest
        Def("dummy.creak", 2, -22, 0.6, (s, v) => s.Creak(0, 0.34, 26 + 4 * v, 58, 430 + 40 * v, 0.9).Creak(0.33, 0.22, 44, 18, 360 + 40 * v, 0.6).Straw(0.02, 0.4, 9, 0.12).Thump(0.02, 210, 120, 0.012, 0.02, 0.3));
        Def("dummy.mat", 2, -29, 0.24, (s, v) => s.Thump(0, 130 + 12 * v, 80, 0.02, 0.03, 0.8, 1.1).Whoosh(0.005, 0.15, 1900 + 200 * v, 1100, 0.7, 0.7, 0.2).Straw(0.01, 0.1, 6, 0.12));

        // the light turns to gold: nothing begins, it is simply warmer than before
        Def("shrine.dusk", 1, -20, 3.2, (s, v) => { double[] n = { B2, Fs3, B3, Ds4, Fs4, Gs4 }; for (int i = 0; i < n.Length; i++) s.Tone(0.12 * i, Hz(n[i]), Hz(n[i]), 3.1 - 0.12 * i, 9, 0.5 / (1 + 0.25 * i), 0, 0.9, 0.0015); s.Whoosh(0, 2.9, 300, 900, 0.7, 0.35, 0.5).Star(1.1, Fs5, 0.12, 0.6).Star(1.45, Ds5, 0.12, 0.6).Star(1.85, B4, 0.14, 0.8).Room(0.25, 0.82); });
        // it comes up out of the ground, both leaves meet, and the bolt falls
        Def("shrine.door", 1, -15, 2.3, (s, v) =>
        {
            s.Whoosh(0, 1.5, 90, 190, 0.8, 2.2, 0.85).Scrape(0.05, 1.4, 180, 260, 34, 0.7, 0.8).Rubble(0.05, 1.2, 14, 0.4).Thump(0, 120, 48, 0.04, 0.16, 0.9);
            s.Thump(1.5, 150, 40, 0.05, 0.2, 1.5, 2.2).Crack(1.5, 250, 3500, 0.03, 0.8).Metal(1.5, 247, 0.4, 0.4, 1.01).Metal(1.72, 740, 0.08, 0.5).Thump(1.72, 260, 100, 0.015, 0.05, 0.9).Crack(1.72, 900, 5000, 0.008, 0.7);
            foreach (double n in new[] { B3, Fs4, B4, Ds5 }) s.Star(1.5, n, 0.22, 0.5); s.Room(0.16, 0.8);
        });
    }

    /// <summary>The straw stays under the sword, the mat under the straw; nothing clips, everything ends.</summary>
    public static int CheckShrine()
    {
        int bad = 0; double light = Loudest(Render(All.First(d => d.Name == "sfx.hit.light_1"))[0]); Console.WriteLine($"the shrine (light hit {light:F1})");
        foreach (var d in All.Where(d => d.Name.StartsWith("sfx.dummy.") || d.Name.StartsWith("sfx.shrine.")))
        {
            var x = Render(d)[0]; double peak = ToDb(x.Max(v => Math.Abs(v))), top = Loudest(x), end = 10 * Math.Log10(x.Skip(x.Length - SR / 200).Average(v => (double)v * v) + 1e-12);
            bool fail = peak > -1.499 || end > top - 30 || d.Name.Contains("thud") && top > light - 6 || d.Name.Contains("mat") && top > light - 12; if (fail) bad++;
            Console.WriteLine($"  {d.Name,-24}{x.Length / (double)SR,6:F2} s  peak {peak,6:F1}  loudest {top,6:F1}  end {end,7:F1}{(fail ? "  FAIL" : "")}");
        }
        return bad;
    }
}

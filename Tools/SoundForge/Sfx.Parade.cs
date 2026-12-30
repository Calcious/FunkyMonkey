using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// The flamingo's parade (<c>sfx.pop.parade_*</c>), in E major like her songs: a giant mirror ball rolls behind Funky over tiles of light. Seeds from 10600.
/// The tiles are a tune: parade_tile_1 to _6 go up her five notes, and whoever runs plays them. The ball has no beat of its own, because her song goes on above it.
/// </summary>
public static partial class Sfx
{
    static void Parade()
    {
        int seed = 10600; var kit = new PopKit(10699);
        void Def(string id, int n, double db, double len, Action<S, int> f) { int s = seed++; D("sfx.pop.parade_" + id, n, db, v => { var x = new S(len, s * 31 + v * 977); f(x, v); return x.Soft(7600).Fade(len * 0.65, len - 0.004); }); }
        const double E2 = 40, E3 = 52, B3 = 59, E4 = 64, Gs4 = 68, B4 = 71, Cs5 = 73, E5 = 76, Fs5 = 78, Gs5 = 80, B5 = 83, Cs6 = 85, E6 = 88;

        // tons of glass on a glass road: a low roll, mirrors that tick as they come round, and a tone that climbs and never arrives. 6 s
        All.Add(new Def("sfx.pop.parade_roll", -16, true, () => Amb(6, 10650, (s, side) =>
        {
            double W(double u, int k, double at = 0) => Math.Sin(Tau * (k * u + at)); var n = s.R;
            s.Wind(u => 82 + 8 * W(u, 5), 0.8, u => 2.4 + 0.5 * W(u, 6, side * 0.1)).Wind(u => 310 + 50 * W(u, 4, side * 0.2), 0.8, u => 0.9 + 0.25 * W(u, 6, 0.25 + side * 0.1)).Wind(u => 1700 + 300 * W(u, 3, side * 0.3), 1, u => 0.2 + 0.07 * W(u, 6)).Endless(Hz(E2), 4, 1, 0.3);
            for (int i = 0; i < 60; i++) { double t = i * 0.1 + 0.012 * n.NextDouble(); s.Crack(t, 1400, 5200, 0.003, 0.16 + 0.14 * n.NextDouble()); if (i % 3 == side) s.Star(t, new[] { E5, B5, Fs5, Cs6, B4 }[n.Next(5)], 0.05 + 0.05 * n.NextDouble(), 0.07); }
            s.Room(0.2, 0.8).Soft(6800);
        })));
        // it comes down on the next road, and every mirror on it jumps
        Def("land", 2, -12.5, 0.9, (s, v) => s.Thump(0, 190 + 14 * v, 40, 0.045, 0.17, 1.4, 2.6).Crack(0, 250, 4500, 0.03, 0.8).Shatter(0.012, 0.35, 9, 0.4).Glitter(0.03, 0.4, 9, 0.22).Tone(0, Hz(E3), Hz(E2), 0.4, 0.12, 0.5).Room(0.14, 0.76));
        double[] tile = { E4, Gs4, B4, Cs5, E5, Gs5 };
        for (int k = 0; k < 6; k++) { int q = k; Def($"tile_{q + 1}", 1, -25, 0.34, (s, v) => s.Key(0, tile[q], 0.09, 0.9, 2200).Tone(0, Hz(tile[q]), Hz(tile[q]), 0.3, 0.08, 0.5, 0, 0.002).Star(0, tile[q] + 12, 0.1, 0.09)); }
        // a tile is switched off: the same light, let down
        Def("dark", 2, -26.5, 0.2, (s, v) => s.Tone(0, Hz(v == 0 ? B3 : Gs4 - 12), Hz(E3 - 5), 0.16, 0.05, 0.8, 0, 0.003).Add(Ins.Block(700, 0.5, 0.005)));
        Def("crumble", 3, -19, 0.55, (s, v) => s.Crack(0, 700, 5200, 0.012, 0.8).Shatter(0.01, 0.35, 8 + 2 * v, 0.6).Thump(0, 230 - 15 * v, 90, 0.015, 0.04, 0.7).Star(0.05, new[] { B4, Gs4, E4 }[v], 0.2, 0.1));
        // boom, paper everywhere, and he is gone
        Def("cannon", 2, -10.5, 1.0, (s, v) => s.Thump(0, 260, 44, 0.035, 0.14, 1.4, 2.6).Crack(0, 350, 6000, 0.03, 1).Whoosh(0.01, 0.5, 500, 3400 + 300 * v, 1, 1.4, 0.18).Hands(0, 0.6, kit).Glow(0, 0.14, 0.9, 3800, E3, B3, Gs4, E5).Ribbon(0.02, 0.5, Hz(E4), Hz(E6), 0.35).Glitter(0.08, 0.6, 14, 0.25).Room(0.14, 0.76));
        // a skin with a star on it: it gives, and throws him back up
        Def("drum", 2, -12, 0.6, (s, v) => s.Thump(0, 330, 92, 0.03, 0.16, 1.2, 1.6).Tone(0.02, Hz(E3), Hz(E4), 0.3, 0.12, 0.6, 0, 0.004).Hands(0, 0.35, kit).Key(0, E4, 0.07, 0.7).Key(0.06, B4, 0.07, 0.75).Key(0.12, E5 + (v == 0 ? 0 : 4), 0.12, 0.85).Star(0.12, E6, 0.3, 0.12));
        // the star rises for about 0.8 s
        Def("lift", 1, -16, 1.0, (s, v) => { double[] n = { E4, Gs4, B4, E5, Gs5, B5 }; for (int i = 0; i < 6; i++) s.Star(0.13 * i, n[i], 0.4, 0.14); s.Ribbon(0, 0.78, Hz(E3), Hz(E4), 0.45).Whoosh(0, 0.8, 500, 2200, 1.2, 0.5, 0.7).Room(0.12, 0.74); });
    }

    /// <summary>That the tiles climb and stay under every warning, that blows begin at once, and that the ball has no seam and no hole in it.</summary>
    public static int CheckParade()
    {
        int bad = 0; void Say(string what, bool ok) { if (!ok) bad++; Console.WriteLine($"  {what,-100}{(ok ? "ok" : "FAIL")}"); } Console.WriteLine("the parade"); double quietest = All.Where(d => d.Name.EndsWith(".telegraph")).Min(d => d.Db);
        foreach (var d in All.Where(d => d.Name.StartsWith("sfx.pop.parade_")))
        {
            var ch = Render(d); var x = ch[0]; double peak = ToDb(ch.Max(c => c.Max(v => Math.Abs(v)))), top = Loudest(x); bool soft = d.Name.Contains("tile") || d.Name.Contains("dark") || d.Name.Contains("crumble"), ok = peak <= -1.499 && (!soft || top < quietest); string more;
            if (d.Loop)
            {
                double seam = 0, typ = 0; foreach (var c in ch) { seam = Math.Max(seam, Math.Abs(c[0] - c[^1])); var s = Enumerable.Range(1, c.Length - 1).Select(i => (double)Math.Abs(c[i] - c[i - 1])).Order().ToList(); typ = Math.Max(typ, s[(int)(s.Count * 0.99)]); }
                int w = SR / 4; var parts = Enumerable.Range(0, x.Length / w).Select(i => 10 * Math.Log10(x.Skip(i * w).Take(w).Average(v => (double)v * v) + 1e-12)).ToArray(); double sway = parts.Max() - parts.Min(); ok &= seam <= typ * 1.5 && sway < 6; more = $"seam {seam:F3} of {typ:F3}, sways {sway:F1} dB";
            }
            else
            {
                double end = 10 * Math.Log10(x.Skip(x.Length - SR / 200).Average(v => (double)v * v) + 1e-12), max = x.Take(SR / 10).Max(v => Math.Abs(v)); int on = 0; while (Math.Abs(x[on]) < max * 0.1) on++;
                ok &= end < top - 30 && (d.Name.Contains("lift") || on < SR * 0.006); more = $"begins after {on * 1000.0 / SR:F1} ms";
            }
            Say($"{d.Name,-28} peak {peak,6:F1}  loudest {top,6:F1}  {more}", ok);
        }
        var notes = Enumerable.Range(1, 6).Select(i => { var x = Render(All.First(d => d.Name == "sfx.pop.parade_tile_" + i))[0]; return Enumerable.Range(60, 24).MaxBy(m => Power(x, Hz(m))); }).ToArray(); Say("tiles climb: " + string.Join(" ", notes), notes.Zip(notes.Skip(1)).All(p => p.Second > p.First));
        return bad;
    }
}

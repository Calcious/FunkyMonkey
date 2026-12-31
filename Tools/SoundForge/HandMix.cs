using System.Globalization;
using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// How hard a throw lands: every off-hand item as the game plays it (all sounds of that moment together, at the volume in the library), next to the sword, alone and over the loudest boss song.
/// <c>impacts [folder of sounds] [library] [none|duck]</c>: with an older folder and library it measures how things were.
/// </summary>
public static class HandMix
{
    /// <summary>name, what sounds at the moment it lands (id, seconds later), how far the music steps back.</summary>
    public static readonly (string Name, (string Id, double At)[] Sounds, double Duck)[] Landings =
    {
        ("sword, light", new[] { ("sfx.hit.light", 0.0), ("sfx.player.swing_light", 0) }, 1), ("sword, heavy", new[] { ("sfx.hit.heavy", 0.0), ("sfx.player.swing_heavy", 0) }, 0.6),
        ("kunai", new[] { ("sfx.hand.kunai.hit", 0.0) }, 0.8), ("cowbell", new[] { ("sfx.hand.cowbell.hit", 0.0) }, 0.65), ("laser disc", new[] { ("sfx.hand.laser_disc.hit", 0.0) }, 0.8),
        ("pick sticks", new[] { ("sfx.hand.guitar_pick.hit", 0.0) }, 0.8), ("pick goes off", new[] { ("sfx.hand.guitar_pick.burst", 0.0) }, 0.65),
        ("mirror ball", new[] { ("sfx.hand.mirror_ball.burst", 0.0), ("sfx.hand.mirror_ball.hit", 0) }, 0.8), ("dubplate", new[] { ("sfx.hand.dubplate.hit", 0.0) }, 0.8),
        ("cherry bomb", new[] { ("sfx.hand.cherry_bomb.burst", 0.0), ("sfx.hand.cherry_bomb.hit", 0) }, 0.65), ("raven quill", new[] { ("sfx.hand.raven_quill.hit", 0.0) }, 0.8),
        ("glow stick", new[] { ("sfx.hand.glow_sticks.hit", 0.0) }, 0.8), ("gold record", new[] { ("sfx.hand.gold_record.hit", 0.0) }, 0.8),
        ("gold, last hit", new[] { ("sfx.hand.gold_record.hit", 0.0), ("sfx.hand.gold_record.burst", 0) }, 0.8),
        ("kunai, dazed", new[] { ("sfx.hand.kunai.hit", 0.0), ("sfx.hand.dazed", 0) }, 0.8), ("cowbell, dazed", new[] { ("sfx.hand.cowbell.hit", 0.0), ("sfx.hand.dazed", 0) }, 0.65), ("blocked", new[] { ("sfx.hand.blocked", 0.0) }, 1), ("sword, blocked", new[] { ("sfx.hit.guard", 0.0) }, 1)
    };

    static readonly (string Id, double At)[] Struck = { ("sfx.show.punk.struck", 0.0) };

    public static float[] K(float[] x) { var hs = Biquad.HighShelf(1500, 4); var hp = Biquad.HighPass(38, 0.5); return x.Select(v => (float)hp.P(hs.P(v))).ToArray(); }
    static double Rms(float[] x, double from, double to) { double e = 0; int a = (int)(from * SR), b = (int)(to * SR); for (int i = a; i < b && i < x.Length; i++) e += (double)x[i] * x[i]; return 10 * Math.Log10(e / (b - a) + 1e-12); }
    static float[] Band(float[] x, double lo, double hi) { var a = Biquad.HighPass(lo); var b = Biquad.HighPass(lo); var c = Biquad.LowPass(hi); var d = Biquad.LowPass(hi); return x.Select(v => (float)d.P(c.P(b.P(a.P(v))))).ToArray(); }

    static Dictionary<string, double> Volumes(string library)
    {
        var all = new Dictionary<string, double>(); string id = null;
        foreach (string line in File.ReadLines(library)) { string s = line.Trim(); if (s.StartsWith("- id: ")) id = s[6..]; else if (id != null && s.StartsWith("volume: ")) all[id] = double.Parse(s[8..], CultureInfo.InvariantCulture); }
        return all;
    }

    /// <summary>One landing with the given variation, one second long.</summary>
    static float[] Land(string folder, Dictionary<string, double> volume, (string Id, double At)[] sounds, int take)
    {
        var o = new float[SR];
        foreach (var (id, at) in sounds)
        {
            var files = Directory.GetFiles(folder, id + "*.wav").Where(f => { string rest = Path.GetFileNameWithoutExtension(f)[id.Length..]; return rest == "" || rest[0] == '_' && rest[1..].All(char.IsDigit); }).Order(StringComparer.Ordinal).ToArray(); if (files.Length == 0) continue;
            var x = Wav.Read(files[take % files.Length])[0]; int t = (int)(at * SR); double g = volume.TryGetValue(id, out double v) ? v : 0.9; for (int i = 0; i < x.Length && t + i < o.Length; i++) o[t + i] += (float)(x[i] * g);
        }
        return o;
    }

    /// <summary>
    /// Everything at once: the loudest boss song, the throw, and the Closer in the same moment. Without the safety ceiling whatever passes 0 dB is cut off; the second half of the table is what leaves the ceiling.
    /// Tries every take at 40 places of the loudest ten seconds: the highest peak, how often it goes over, and the longest time in one piece spent over it.
    /// </summary>
    public static void Clipping(string music, string folder, string library)
    {
        var volume = Volumes(library); var tune = Wav.Read(Path.Combine(music, "music.main.plant.wav")); int n = tune[0].Length; string[] none = { };
        var mono = new float[n]; foreach (var c in tune) for (int i = 0; i < n; i++) mono[i] += c[i] / tune.Length; int loud = Enumerable.Range(0, (n - 11 * SR) / SR).MaxBy(s => Rms(mono, s, s + 10));
        (string Id, double At)[] closer = { ("sfx.hit.heavy", 0.0), ("sfx.player.swing_heavy", 0) }, light = { ("sfx.hit.light", 0.0), ("sfx.player.swing_light", 0) }, bomb = Landings.First(l => l.Name == "cherry bomb").Sounds, gold = Landings.First(l => l.Name == "gold, last hit").Sounds;
        Console.WriteLine($"{"",-30} alone   with the song, highest   times over 0 dB   longest over (ms)   behind the ceiling: highest   over 0 dB   turned down by at most (dB)   under full level for (ms)");
        foreach (var (name, sounds, duck) in new (string, (string, double)[], double)[] { ("song alone", new (string, double)[0], 1), ("light hit", light, 1), ("Closer", closer, 0.6), ("cherry bomb", bomb, 0.65), ("gold, last hit", gold, 0.8), ("cherry bomb + light hit", bomb.Concat(light).ToArray(), 0.65), ("cherry bomb + Closer", bomb.Concat(closer).ToArray(), 0.6), ("gold, last hit + light hit", gold.Concat(light).ToArray(), 0.8), ("gold, last hit + Closer", gold.Concat(closer).ToArray(), 0.6), ("Remix finisher", Struck, 0.3), ("Remix finisher + sword", Struck.Concat(closer).ToArray(), 0.6) })
        {
            double alone = 1e-9, top = 0, longest = 0; int over = 0, all = 0; double after = 0, down = 1, held = 0; int still = 0;
            for (int k = 0; k < 12; k++)
            {
                var x = Land(folder, volume, sounds, k); alone = Math.Max(alone, x.Max(v => Math.Abs(v)));
                for (int s = 0; s < 40; s++)
                {
                    int at = (int)((loud + 0.05 + s * 0.245) * SR); bool hit = false; all++;
                    foreach (var c in tune) { int run = 0; for (int i = 0; i < SR / 3; i++) { double v = Math.Abs(c[at + i] * 0.6 * Lerp(1, duck, Math.Min(1, i / (0.03 * SR * Math.Max(0.01, 1 - duck)))) + x[i]); top = Math.Max(top, v); if (v > 1) { hit = true; longest = Math.Max(longest, ++run * 1000.0 / SR); } else run = 0; } }
                    if (hit) over++;
                    var mix = tune.Select(c => { var o = new float[SR / 3]; for (int i = 0; i < o.Length; i++) o[i] = (float)(c[at + i] * 0.6 * Lerp(1, duck, Math.Min(1, i / (0.03 * SR * Math.Max(0.01, 1 - duck)))) + x[i]); return o; }).ToArray(); var y = ShowMix.Through(mix, out float g); double most = y.Max(c => c.Max(v => Math.Abs(v))); after = Math.Max(after, most); if (most > 1) still++; down = Math.Min(down, g); int touched = 0; for (int i = 0; i < SR / 3; i++) if (y.Zip(mix, (a, b) => Math.Abs(a[i] - b[i])).Max() > 0.011 * mix.Max(b => Math.Abs(b[i]))) touched++; held = Math.Max(held, touched * 1000.0 / SR);
                }
            }
            Console.WriteLine($"{name,-30}{ToDb(alone),6:F1}{ToDb(top),20:F1}{100.0 * over / all,17:F0} %{longest,15:F2}{ToDb(after),24:F2}{100.0 * still / all,18:F0} %{ToDb(down),22:F1}{held,22:F0}");
        }
    }

    /// <summary>One file to listen to: every throw as it was (twice) and as it is (twice), as loud as in the game, with the sword at the start. Writes the times beside it.</summary>
    public static void Audition(string folder, string library, string oldFolder, string oldLibrary, string file)
    {
        var now = Volumes(library); var then = Volumes(oldLibrary); var x = new List<float>(); var text = new List<string> { "Throws, before and after. As loud as in the game, without music.", "Each one: old, old, a short gap, new, new.", "" };
        string Clock() => TimeSpan.FromSeconds(x.Count / (double)SR).ToString(@"m\:ss\.f"); void Rest(double s) => x.AddRange(new float[(int)(s * SR)]);
        void Two(string from, Dictionary<string, double> volume, (string, double)[] sounds) { for (int k = 0; k < 2; k++) x.AddRange(Land(from, volume, sounds, k).Take((int)(0.68 * SR))); }
        Rest(0.3); text.Add($"{Clock()}  to compare: light sword hit, then the Closer (unchanged)");
        foreach (var l in Landings.Take(2)) x.AddRange(Land(folder, now, l.Sounds, 0).Take((int)(0.8 * SR))); Rest(0.6);
        foreach (var l in Landings.Skip(2).Where(l => !l.Name.Contains("dazed") && !l.Name.Contains("blocked")))
        {
            string at = Clock(); Two(oldFolder, then, l.Sounds); Rest(0.35); text.Add($"{at}  {l.Name,-16} old   {Clock()}  new"); Two(folder, now, l.Sounds); Rest(0.7);
        }
        text.Add($"{Clock()}  new: kunai on a boss who is already dazed"); x.AddRange(Land(folder, now, Landings.First(l => l.Name == "kunai, dazed").Sounds, 0).Take((int)(0.8 * SR)));
        text.Add($"{Clock()}  new: a throw that glances off a guard"); x.AddRange(Land(folder, now, Landings.First(l => l.Name == "blocked").Sounds, 0)); text.Add($"{Clock()}  end");
        Wav.Write(file, x.ToArray()); File.WriteAllLines(Path.ChangeExtension(file, ".txt"), text); Console.WriteLine($"peak {ToDb(x.Max(v => Math.Abs(v))):F1} dB"); text.ForEach(Console.WriteLine);
    }

    public static Dictionary<string, (double First, double Low, double High, double Lift)> Report(string music, string folder, string sword, string library, bool ducks)
    {
        var volume = Volumes(library); string[] others = { "music.title", "music.shrine", "music.select", "music.tutorial", "music.main.credits" };
        var (song, tune) = Directory.GetFiles(music, "music.*.wav").Where(f => !others.Any(o => Path.GetFileName(f).StartsWith(o))).Select(f => { var c = Wav.Read(f); return (f, c, l: Loudness(c)); }).MaxBy(p => p.l) is var best ? (best.f, best.c) : default;
        int n = tune[0].Length; var mono = new float[n]; foreach (var c in tune) for (int i = 0; i < n; i++) mono[i] += (float)(c[i] / tune.Length * 0.6);
        int loud = Enumerable.Range(0, (n - 11 * SR) / SR).MaxBy(s => Rms(mono, s, s + 10)); var bed = mono.Skip(loud * SR).Take(11 * SR).ToArray();
        Console.WriteLine($"loudest boss song: {Path.GetFileNameWithoutExtension(song)}, seconds {loud} to {loud + 10}, at the volume of the game\n{"",-16} peak  first 80 ms  60-200 Hz   2-5 kHz | over the song: louder by   60-200    2-5 k");
        var all = new Dictionary<string, (double, double, double, double)>();
        foreach (var (name, sounds, duck) in Landings)
        {
            double peak = 0, first = 0, low = 0, high = 0, lift = 0, upLow = 0, upHigh = 0; int takes = 6, spots = 20;
            for (int k = 0; k < takes; k++)
            {
                var x = Land(name.StartsWith("sword") ? sword : folder, volume, sounds, k); peak = Math.Max(peak, x.Max(v => Math.Abs(v))); first += Rms(K(x), 0, 0.08) / takes; low += Rms(Band(x, 60, 200), 0, 0.12) / takes; high += Rms(Band(x, 2000, 5000), 0, 0.08) / takes;
                for (int s = 0; s < spots; s++)
                {
                    int at = (int)((0.1 + s * 0.487) * SR); var plain = bed.AsSpan(at, SR / 5).ToArray(); var both = new float[plain.Length]; double d = ducks || name == "sword, heavy" ? duck : 1;
                    for (int i = 0; i < both.Length; i++) both[i] = (float)(plain[i] * Lerp(1, d, Math.Min(1, i / (0.03 * SR * Math.Max(0.01, 1 - d)))) + x[i]);
                    lift += (Rms(K(both), 0, 0.08) - Rms(K(plain), 0, 0.08)) / (takes * spots); upLow += (Rms(Band(both, 60, 200), 0, 0.12) - Rms(Band(plain, 60, 200), 0, 0.12)) / (takes * spots); upHigh += (Rms(Band(both, 2000, 5000), 0, 0.08) - Rms(Band(plain, 2000, 5000), 0, 0.08)) / (takes * spots);
                }
            }
            Console.WriteLine($"{name,-16}{ToDb(peak),5:F1}{first,12:F1}{low,11:F1}{high,10:F1} |{lift,20:F1} dB{upLow,8:F1}{upHigh,9:F1}"); all[name] = (first, low, high, lift);
        }
        return all;
    }
}

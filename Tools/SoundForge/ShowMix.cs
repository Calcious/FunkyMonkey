using FunkyMonkey;
using FunkyMonkey.Tests;
using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>The performances as one file to listen to, and what the safety ceiling does to the loudest places of the game.</summary>
public static class ShowMix
{
    public static void Audition(string file)
    {
        var x = new List<float>(new float[SR / 2]); var text = new List<string> { "The ten Remix Attacks in the arena, as loud as in the game, without the boss song (it steps back meanwhile) and without the pictures before.", "" };
        string Clock(double later = 0) => TimeSpan.FromSeconds(x.Count / (double)SR + later).ToString(@"m\:ss\.f");
        foreach (var show in ShowScore.All) { text.Add($"{Clock()}  {show.Title,-22} finisher at {Clock(show.Strike)}"); x.AddRange(Sfx.Performance(show)); }
        text.Add(""); text.Add($"{Clock()}  the short version, with the scenes switched off: Hell of a Solo"); x.AddRange(Sfx.Performance(ShowScore.All[0], true, 3.5));
        text.Add($"{Clock()}  the meter is full: Remix Attack ready"); x.AddRange(Sfx.Render(Sfx.All.First(d => d.Name == "sfx.player.remix_ready"))[0].Select(v => v * 0.85f)); x.AddRange(new float[SR / 2]);
        Wav.Write(file, x.ToArray()); File.WriteAllLines(Path.ChangeExtension(file, ".txt"), text); Console.WriteLine($"peak {ToDb(x.Max(v => Math.Abs(v))):F1} dB"); text.ForEach(Console.WriteLine);
    }

    /// <summary>Runs a mix (one array per channel) through the ceiling and takes the delay out again.</summary>
    public static float[][] Through(float[][] mix, out float lowest)
    {
        int c = mix.Length, n = mix[0].Length, d = SafetyCeiling.Delay; var lim = new SafetyCeiling(SR); var data = new float[(n + d) * c]; for (int i = 0; i < n; i++) for (int k = 0; k < c; k++) data[i * c + k] = mix[k][i];
        // in blocks, as the game does it
        const int block = 1024; for (int p = 0; p < n + d; p += block) { var b = data.AsSpan(p * c, Math.Min(block, n + d - p) * c).ToArray(); lim.Process(b, c); b.CopyTo(data, p * c); }
        lowest = lim.Lowest; var o = new float[c][]; for (int k = 0; k < c; k++) { o[k] = new float[n]; for (int i = 0; i < n; i++) o[k][i] = data[(i + d) * c + k]; } return o;
    }

    /// <summary>Everything that stays under the ceiling must come out bit for bit; everything above it must end at the ceiling.</summary>
    public static int Check()
    {
        string root = AppContext.BaseDirectory; while (!Directory.Exists(Path.Combine(root, "Assets"))) root = Path.GetDirectoryName(root); string music = Path.Combine(root, "Assets", "Audio", "Music");
        int bad = 0, same = 0, files = 0; void Say(string s) { bad++; Console.WriteLine("  FAIL " + s); }
        foreach (var f in Directory.GetFiles(music, "*.wav").Order())
        {
            var x = Wav.Read(f); double peak = x.Max(c => c.Max(v => Math.Abs(v))); if (peak > SafetyCeiling.Ceiling) foreach (var c in x) for (int i = 0; i < c.Length; i++) c[i] *= 0.6f; // the game plays them at 0.6
            files++; var y = Through(x, out float g); bool equal = g == 1; for (int k = 0; k < x.Length && equal; k++) equal = x[k].AsSpan().SequenceEqual(y[k]); if (equal) same++; else Say($"{Path.GetFileName(f)} was touched");
        }
        double worst = 0; for (int k = 0; k < 40; k++)
        {   // wild noise, clicks and tones far above the ceiling
            var r = new Random(k); var x = new[] { new float[SR], new float[SR] }; for (int i = 0; i < SR; i++) { double e = Math.Exp(-(i % (900 + 200 * k)) / 300.0); x[0][i] = (float)((r.NextDouble() * 2 - 1) * e * 3); x[1][i] = (float)(Math.Sin(i * (0.01 + 0.07 * k)) * 1.7 * e + (i % 2111 == 0 ? 4 : 0)); }
            var y = Through(x, out _); worst = Math.Max(worst, y.Max(c => c.Max(v => Math.Abs(v))));
        }
        if (worst > SafetyCeiling.Ceiling * 1.0001) Say($"something came out at {ToDb(worst):F2} dB");
        Console.WriteLine($"the safety ceiling: {same} of {files} songs bit for bit the same, wild signals up to +12 dB come out at {ToDb(worst):F2} dB at most, delay {SafetyCeiling.Delay * 1000.0 / 48000:F2} ms at 48 kHz"); return bad;
    }
}

/// <summary>The katana wheel as one file to listen to, over the song of the Shrine.</summary>
public static class WheelMix
{
    public static void Audition(string file, string music)
    {
        var x = new float[60 * SR]; double t = 0.5; var text = new List<string> { "The katana wheel of the Shrine, as loud as in the game, with the song of the Shrine behind it.", "" }; var quiet = new List<double>();
        string Clock() => TimeSpan.FromSeconds(t).ToString(@"m\:ss\.f"); void Put(string id, double at, double g = 1) { var s = Sfx.Render(Sfx.All.First(d => d.Name == id))[0]; int p = (int)(at * SR); for (int i = 0; i < s.Length && p + i < x.Length; i++) x[p + i] += (float)(s[i] * 0.8 * g); }
        text.Add($"{Clock()}  new katanas arrive"); Put("sfx.katana.arrive", t); t += 2.5;
        string[] names = { "Soul Cutter", "Hellforged", "Laser Edge", "Rusted Hymn", "Thousand Eyes", "Golden Verse", "Safety Pin", "Last Quill", "Prism Diva", "Platinum Edition" };
        for (int i = 0; i < 10; i++) { text.Add($"{Clock()}  {names[i],-17} turn, rest and hum, then taken"); Put($"sfx.katana.turn_forward_{1 + i % 4}", t); Put($"sfx.katana.settle_{1 + i % 3}", t + 0.55); Put("sfx.katana.hum." + Sfx.Blades[i], t + 0.67); Put("sfx.katana.draw." + Sfx.Blades[i], t + 2); quiet.Add(t + 2); t += 3.6; }
        text.Add($"{Clock()}  not yet"); Put("sfx.katana.refused_1", t); Put("sfx.katana.refused_2", t + 0.8); t += 2; text.Add($"{Clock()}  turning quickly, forward"); for (int i = 0; i < 12; i++) Put($"sfx.katana.turn_forward_{1 + i % 4}", t + 0.13 * i, WheelTouch.Gain(i)); t += 2.4; text.Add($"{Clock()}  and back"); for (int i = 0; i < 6; i++) Put($"sfx.katana.turn_back_{1 + i % 4}", t + 0.2 * i, WheelTouch.Gain(i)); t += 2.5; text.Add($"{Clock()}  end");
        var song = Wav.Read(Path.Combine(music, "music.shrine.wav")); int n = (int)(t * SR); var o = song.Select(c => new float[n]).ToArray(); double duck = 1;
        for (int i = 0; i < n; i++) { double now = i / (double)SR; bool held = quiet.Exists(q => now >= q && now < q + 0.75); duck = held ? Math.Max(0.3, duck - 1 / (0.03 * SR)) : Math.Min(1, duck + 0.7 / (0.7 * SR)); for (int c = 0; c < o.Length; c++) o[c][i] = (float)(song[c][(i + 8 * SR) % song[c].Length] * 0.6 * duck * Math.Min(1, (t - now) / 1.5) + x[i]); }
        Wav.Write(file, o); File.WriteAllLines(Path.ChangeExtension(file, ".txt"), text); Console.WriteLine($"peak {ToDb(o.Max(c => c.Max(v => Math.Abs(v)))):F1} dB"); text.ForEach(Console.WriteLine);
    }
}

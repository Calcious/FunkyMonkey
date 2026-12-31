using System.Diagnostics;
using System.Numerics;
using SoundForge;
using static SoundForge.Dsp;

string root = AppContext.BaseDirectory; while (root != null && !Directory.Exists(Path.Combine(root, "Assets"))) root = Path.GetDirectoryName(root);
string audio = Path.Combine(root ?? ".", "Assets", "Audio"), music = Path.Combine(audio, "Music"), sfx = Path.Combine(audio, "Sfx");
string cmd = args.Length > 0 ? args[0] : "render", filter = args.Length > 1 ? args[1] : "";
if (cmd == "render") Render(); else if (cmd == "audition") HandMix.Audition(sfx, Path.Combine(root, "Assets", "Resources", "AudioLibrary.asset"), args[1], args[2], args[3]); else if (cmd == "finish") { var x = new List<float>(); foreach (var g in new[] { FunkyMonkey.UI.FinishLevel.C, FunkyMonkey.UI.FinishLevel.B, FunkyMonkey.UI.FinishLevel.A, FunkyMonkey.UI.FinishLevel.S }) x.AddRange(Sfx.FinishShow(g)); foreach (var g in new[] { FunkyMonkey.UI.FinishLevel.B, FunkyMonkey.UI.FinishLevel.S }) x.AddRange(Sfx.FinishShow(g, 1.4).Take(4 * SR)); Wav.Write(filter, x.ToArray()); return Sfx.CheckFinish(); } else if (cmd == "shows") return Sfx.CheckShows(); else if (cmd == "katanas") return Sfx.CheckKatanas(); else if (cmd == "performances") ShowMix.Audition(filter); else if (cmd == "wheel") WheelMix.Audition(filter, music); else if (cmd == "ceiling") return ShowMix.Check(); else if (cmd == "clipping") HandMix.Clipping(music, sfx, Path.Combine(root ?? ".", "Assets", "Resources", "AudioLibrary.asset")); else if (cmd == "impacts") HandMix.Report(music, args.Length > 1 ? args[1] : sfx, sfx, args.Length > 2 ? args[2] : Path.Combine(root ?? ".", "Assets", "Resources", "AudioLibrary.asset"), args.Length <= 3 || args[3] != "none"); else if (cmd == "analyze") return Analyze(); else if (cmd == "selftest") return SelfTest.Run(); else if (cmd == "measure") Measure.Songs(music, filter == "" ? "music." : filter); else if (cmd == "tune") { Songs.FindTunes(music); Songs.FindPopTunes(music); } else if (cmd == "bars") Measure.Bars(music, filter, double.Parse(args[2])); else if (cmd == "mask") { foreach (string s in new[] { "sfx.owl.glint", "sfx.owl.hold" }) Measure.Mask(music, sfx, s, s.EndsWith("hold") ? 0.8 : 1, s.EndsWith("hold") ? 1 : 0.7, "music.owl."); } else { Console.WriteLine("render [id-prefix] | analyze [id-prefix] | measure [id-prefix] | bars id bpm | mask | tune | shows | performances file | ceiling | clipping | selftest"); return 1; }
return 0;

void Render()
{
    var sw = Stopwatch.StartNew(); var jobs = new List<Action>();
    foreach (var (id, make) in Songs.All) if (id.StartsWith(filter) && !Songs.Recorded.Contains(id)) jobs.Add(() =>
    {
        var t = make(); Wav.Write(Path.Combine(music, id + ".wav"), t.L, t.Rt);
        lock (jobs) Console.WriteLine($"{id,-20} {t.N / (double)SR,6:F2}s  notes {t.NotesTotal}, outside scale {t.NotesOut}  ({sw.Elapsed.TotalSeconds:F1}s)");
    });
    foreach (var d in Sfx.All) if (d.Name.StartsWith(filter)) jobs.Add(() => Wav.Write(Path.Combine(sfx, d.Name + ".wav"), Sfx.Render(d)));
    Parallel.ForEach(jobs, j => j()); Console.WriteLine($"{jobs.Count} files in {sw.Elapsed.TotalSeconds:F1}s");
}

int Analyze()
{
    int bad = 0; long bytes = 0;
    var meta = new Dictionary<string, (double bpm, double swing, string key)>
    {
        ["music.title"] = (0, 0, ""), ["music.shrine"] = (0, 0, ""), ["music.select"] = (112, 0.1, "D Eb E F G A Bb C"),
        ["music.metal.lounge"] = (76, 0, "E F F# G A B C D"), ["music.metal.duel"] = (168, 0, "E F F# G A B C D"),
        ["music.metal.chase"] = (0, 0, ""), ["music.metal.concert"] = (108, 0, "E F F# G A B C D"), ["music.metal.inferno"] = (184, 0, "E F F# G A B C D"),
        // bpm 0: the tempo and key move, so rhythm and key are not checked
        ["music.synth.lounge"] = (72, 0, "A B C D E F G"), ["music.synth.duel"] = (100, 0, "A B C D E F G"), ["music.synth.grid"] = (120, 0, "A Bb B C D E F"), ["music.synth.lift"] = (0, 0, ""), ["music.synth.spire"] = (104, 0, "A B C D E F G"), ["music.synth.overload"] = (118, 0, "A B C D E F G"),
        ["music.grunge.lounge"] = (0, 0, ""), ["music.grunge.duel"] = (92, 0, "C# D E F G A Bb C"), ["music.grunge.chorus"] = (60, 0, "C# D E F G A Bb C"), ["music.grunge.undertow"] = (64, 0, "C# D E F G A Bb C"), ["music.grunge.dock"] = (84, 0, "Bb C Db D Eb F G Ab A"), ["music.grunge.encore"] = (112, 0, "C# D E F G A Bb C"),
        ["music.dub.lounge"] = (140, 0, "F G Ab Bb C Db Eb"), ["music.dub.duel"] = (140, 0, "F G Ab Bb C Db Eb"), ["music.dub.display"] = (140, 0, "F Gb Ab Bb C Db Eb"), ["music.dub.mirrors"] = (140, 0, "F G Ab Bb C Db Eb"), ["music.dub.festival"] = (140, 0, "F G Ab Bb C Db Eb"), ["music.dub.headline"] = (140, 0, "F G Ab Bb C Db Eb"),
        ["music.rap.lounge"] = (84, 0.2, "G A Bb C D Eb F"), ["music.rap.duel"] = (90, 0.2, "G A Bb C D Eb F"), ["music.rap.cypher"] = (0, 0, ""), ["music.rap.express"] = (94, 0.16, "G A Bb C D Eb F"), ["music.rap.ring"] = (90, 0.2, "G A Bb C D Eb F"), ["music.rap.verse"] = (92, 0.2, "G A Bb C D Eb F"),
        ["music.punk.lounge"] = (148, 0, "A B C# D D# E F# G#"), ["music.punk.duel"] = (0, 0, ""), ["music.punk.bins"] = (176, 0, "A B C C# D D# E F# G G#"), ["music.punk.sewer"] = (176, 0, "A B C D E F# G"), ["music.punk.pit"] = (184, 0, "A B C# D D# E F# G#"), ["music.punk.riot"] = (0, 0, ""),
        ["music.main.lounge"] = (100, 0, "D E F# G A B C#"), ["music.main.chart"] = (0, 0, ""), ["music.owl.bridge"] = (168, 0, "B C# D E F# G A A#"), ["music.pop.lounge"] = (100, 0.1, "E F# G# A B C# D#"), ["music.pop.duel"] = (128, 0, "E F# G# A B C# D#"), ["music.pop.floor"] = (126, 0, "E F# G# A B C# D#"), ["music.pop.prism"] = (128, 0, "E F# G# A B C# D#"), ["music.pop.sky"] = (128, 0, "E F# G# A B C# D#"), ["music.pop.encore"] = (128, 0, "F# G# A# B C# D# F"),
        ["music.owl.lounge"] = (76, 0, "B C# D E F# G A A#"), ["music.owl.duel"] = (160, 0, "B C# D E F# G A A#"), ["music.owl.belfry"] = (80, 0, "B C# D E F# G A A#"), ["music.owl.nave"] = (160, 0, "B C# D E F# G A A#"), ["music.owl.spire"] = (164, 0, "B C# D E F# G A A#"), ["music.owl.eclipse"] = (174, 0, "B C C# D E F# G A A#"),
    };
    Console.WriteLine("file                                 sec   peak    RMS   loud  crest     DC  seam/typ   low%  mid%  high%  grid-ms on-grid  key-rank");
    foreach (var f in Directory.GetFiles(music, "*.wav").Concat(Directory.GetFiles(sfx, "*.wav")).Where(f => Path.GetFileName(f).StartsWith(filter)).Order())
    {
        bytes += new FileInfo(f).Length; string id = Path.GetFileNameWithoutExtension(f); var ch = Wav.Read(f); int n = ch[0].Length; bool loop = id.StartsWith("music.") || id.StartsWith("sfx.ambience") || Sfx.IsLoop(id);
        double peak = 0, sq = 0, dc = 0, seam = 0, typ = 0; int clip = 0;
        foreach (var c in ch)
        {
            double s = 0; for (int i = 0; i < n; i++) { double a = Math.Abs(c[i]); peak = Math.Max(peak, a); if (a >= 0.999) clip++; sq += c[i] * c[i] / ch.Length; s += c[i]; }
            dc = Math.Max(dc, Math.Abs(s / n)); seam = Math.Max(seam, Math.Abs(c[0] - c[n - 1]));
            var df = new List<double>(); for (int i = 1; i < n; i += 7) df.Add(Math.Abs(c[i] - c[i - 1])); df.Sort(); typ = Math.Max(typ, df[(int)(df.Count * 0.99)]);
        }
        double pk = ToDb(peak), rms = 10 * Math.Log10(sq / n + 1e-12); var mono = new float[n]; foreach (var c in ch) for (int i = 0; i < n; i++) mono[i] += c[i] / ch.Length;
        var (lo, mi, hi) = Bands(mono); string extra = "";
        if (meta.TryGetValue(id, out var m) && m.bpm > 0) { var (med, on) = Grid(mono, m.bpm, m.swing); extra = $"  {med,6:F1} {on,6:P0}  {KeyRank(mono, m.key),5}/12"; }
        bool fail = pk > -1 || clip > 0 || dc > 0.002 || (loop && seam > typ * 1.5); if (fail) bad++;
        Console.WriteLine($"{id,-34}{n / (double)SR,6:F2} {pk,6:F1} {rms,6:F1} {Loudness(ch),6:F1} {pk - rms,6:F1} {dc,6:F4} {(loop ? $"{seam:F3}/{typ:F3}" : "-"),11} {lo * 100,5:F0} {mi * 100,5:F0} {hi * 100,5:F0}{extra}{(fail ? "  FAIL" : "")}");
        if (id.StartsWith("music.")) { double[] sec = new double[8]; for (int i = 0; i < n; i++) sec[Math.Min(7, i * 8L / n)] += mono[i] * mono[i]; Console.WriteLine("    section RMS: " + string.Join(" ", sec.Select(x => $"{10 * Math.Log10(x / (n / 8.0)):F1}"))); }
    }
    Console.WriteLine($"total {bytes / 1048576.0:F1} MB, {bad} failures"); return bad;
}

static void Fft(Complex[] a)
{
    int n = a.Length; for (int i = 1, j = 0; i < n; i++) { int b = n >> 1; for (; (j & b) != 0; b >>= 1) j ^= b; j ^= b; if (i < j) (a[i], a[j]) = (a[j], a[i]); }
    for (int len = 2; len <= n; len <<= 1) { var w = Complex.FromPolarCoordinates(1, -2 * Math.PI / len); for (int i = 0; i < n; i += len) { Complex k = 1; for (int j = 0; j < len / 2; j++) { var u = a[i + j]; var v = a[i + j + len / 2] * k; a[i + j] = u + v; a[i + j + len / 2] = u - v; k *= w; } } }
}
static IEnumerable<double[]> Spectra(float[] x, int size, int hop)
{
    for (int p = 0; p == 0 || p + size <= x.Length; p += hop)
    { var a = new Complex[size]; for (int i = 0; i < size && p + i < x.Length; i++) a[i] = x[p + i] * (0.5 - 0.5 * Math.Cos(2 * Math.PI * i / size)); Fft(a); yield return a.Take(size / 2).Select(c => c.Real * c.Real + c.Imaginary * c.Imaginary).ToArray(); }
}
// share of energy below 250 Hz, 250 Hz to 4 kHz, above 4 kHz
static (double, double, double) Bands(float[] x)
{
    double l = 0, m = 0, h = 0; foreach (var s in Spectra(x, 2048, 2048)) for (int k = 1; k < s.Length; k++) { double f = k * SR / 2048.0; if (f < 250) l += s[k]; else if (f < 4000) m += s[k]; else h += s[k]; }
    double t = l + m + h + 1e-20; return (l / t, m / t, h / t);
}
// spectral-flux onsets compared with the swung sixteenth grid
static (double, double) Grid(float[] x, double bpm, double swing)
{
    const int hop = 64, size = 512; var flux = new List<double>(); double[] prev = null;
    foreach (var s in Spectra(x, size, hop)) { var g = s.Select(v => Math.Log(1 + v * 100)).ToArray(); flux.Add(prev == null ? 0 : g.Zip(prev, (a, b) => Math.Max(0, a - b)).Sum()); prev = g; }
    var srt = flux.Order().ToList(); double th = srt[(int)(srt.Count * 0.95)], step = 15 / bpm; var err = new List<double>(); int last = -999;
    for (int i = 3; i < flux.Count - 3; i++)
    {
        if (flux[i] < th || i - last < 25 || flux[i] < flux.GetRange(i - 3, 7).Max()) continue; last = i; double t = (i * hop + size * 0.5) / SR, best = 9;
        int k0 = (int)(t / step); for (int k = k0 - 1; k <= k0 + 2; k++) { double g = (k + ((k & 1) == 1 ? swing : 0)) * step; if (Math.Abs(t - g) < Math.Abs(best)) best = t - g; }
        err.Add(best * 1000);
    }
    err.Sort(); double med = err[err.Count / 2]; return (med, err.Count(e => Math.Abs(e - med) < 15) / (double)err.Count);
}
// The written key should explain the tonal peaks (80 Hz to 1.5 kHz) better than its transpositions; 1 is best.
static int KeyRank(float[] x, string key)
{
    var chroma = new double[12]; const int size = 8192;
    foreach (var s in Spectra(x, size, 4096)) for (int k = 21; k < 380; k++)
    {
        if (s[k] < s[k - 1] || s[k] < s[k + 1] || s[k] < 4) continue; double a = Math.Log(s[k - 1] + 1e-9), b = Math.Log(s[k]), c = Math.Log(s[k + 1] + 1e-9), f = (k + 0.5 * (a - c) / (a - 2 * b + c)) * SR / size;
        chroma[(int)Math.Round(69 + 12 * Math.Log2(f / 440)) % 12] += Math.Sqrt(s[k]);
    }
    var pcs = Track.Pcs(key); var score = Enumerable.Range(0, 12).Select(t => pcs.Sum(p => chroma[(p + t) % 12])).ToArray(); return 1 + score.Count(v => v > score[0]);
}

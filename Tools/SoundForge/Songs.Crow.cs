using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Music for Kurt Crowbain, in D with a floor that will not stay put. One idea runs through all of it: a single F keeps sounding while the chords move under it
/// (D, Bb, C#, G), so the same note is sad, warm, sour and tired in turn. The lounge picks it, the duel shouts it, the drained act is nothing but it.
/// Everybody plays a little late and not quite together.
/// </summary>
public static partial class Songs
{
    const string Dmin = "D E F G A Bb C C#", Crooked = "C C# D E F G G# A Bb B";
    static readonly string[] CrowRoots = { "D2", "Bb2", "C#2", "G2", "D2", "Bb2", "F2", "E2" };
    static readonly string[] CrowPick =
    {
        "0:D3:7 2:A3:6 4:F4:9! 8:E4:3 10:A3:5 13:F4:3", "0:Bb2:7 2:F3:6 4:F4:9! 8:D4:3 10:Bb3:5 13:F4:3", "0:C#3:7 2:G3:6 4:F4:9! 8:E4:3 10:Bb3:5 14:E4:2", "0:G2:7 2:D3:6 4:F4:9! 8:D4:3 10:Bb3:4 13:A3:3",
    };
    static readonly string[] CrowTune =
    {
        "0:F4:3! 3:F4:3 6:A4:6v 12:G4:2 14:F4:2", "0:F4:8!v 8:D4:3 12:E4:2 14:F4:2", "0:F4:3! 3:G#4:3 6:F4:6v 12:E4:4", "0:F4:4! 4:D4:8v 12:C4:2 14:D4:2",
        "0:A4:3! 3:A4:3 6:C5:6v 12:A4:2 14:G4:2", "0:F4:8!v 8:A4:4 12:Bb4:4", "0:A4:6!v 6:G4:2 8:F4:6 14:G4:2", "0:E4:6!v 6:F4:2 8:E4:4 12:B3:4",
    };

    // ---------- players ----------
    /// <summary>Two guitarists strumming loosely: root, fifth, octave, and open strings that nobody muted. g = scratch across dead strings.</summary>
    static void Slab(Track t, int bar, string p, double vel = 0.8, double jitter = 9, double open = 0.16, double slide = 0)
    {
        for (int side = 0; side < 2; side++)
        {
            string bus = side == 0 ? "gtrL" : "gtrR"; double det = side == 0 ? 0.035 : -0.035; t.Play(bar, p, n =>
            {
                bool dead = n.Is('g'); double r = n.Midi[0], gap = 0.005 + 0.007 * t.R.NextDouble(); double[] s = { r, r + 7.02, r + 12, 50, 57 };
                for (int k = 0; k < s.Length; k++)
                {
                    double g = k == 0 ? 1 : k == 1 ? 0.8 : k == 2 ? 0.55 : t.R.NextDouble() < 0.6 ? open : 0; if (g == 0 || (dead && k > 2)) continue;
                    t.Add(bus, Gru.Slack(t.R, s[k] + det + t.R.Gauss() * 0.02, n.Dur + (dead ? 0 : 0.03), n.Vel * g * (dead ? 1.3 : 1), dead, slide), n.T + k * gap);
                }
            }, vel, jitter, side == 0 ? 2 : 8);
        }
    }
    static void Picked(Track t, int bar, string p, double vel = 0.6, double jitter = 11, string bus = "clean", double pan = -0.15) =>
        t.Play(bar, p, n => { for (int i = 0; i < n.Midi.Length; i++) t.Add(bus, Gru.Clean(t.R, n.Midi[i], n.Dur + 0.1, n.Vel), n.T + i * 0.014, 1, pan); }, vel, jitter, 4);
    /// <summary>Feedback notes; f = glide from the note before.</summary>
    static void Howls(Track t, int bar, string p, double vel = 0.7, double att = 0.5, double bloom = 0.7, double pan = 0, double glide = 0.25)
    { double last = 0; t.Play(bar, p, n => { t.Add("howl", Gru.Howl(t.R, n.Midi[0], n.Dur, n.Vel, Math.Min(att, n.Dur * 0.6), 0.5, bloom, n.Is('f') ? last : 0, glide), n.T, 1, pan); last = n.Midi[0]; }, vel, 3); }
    /// <summary>Loose kit. kind: cymbal that carries the time (0 closed hat, 1 open wash, 2 crash, 3 ride).</summary>
    static void Garage(Track t, int bar, string kick, string snare, string cym, int kind, double gain = 0.3)
    {
        t.Drum(bar, kick, (v, g) => Ins.Kick(t.R, v, false), "kick", 1, 0, 5, 2); t.Drum(bar, snare, (v, g) => g ? Ins.Snare(t.R, v, true, true) : Gru.Snare(t.R, v), "drums", 0.8, 0.05, 5, 9); t.Drum(bar, cym, (v, g) => Ins.Cymbal(t.R, v, kind), "drums", gain, 0.3, 7, 2);
    }
    /// <summary>Big loose toms, 1 (high) to 4 (floor); o is the floor tom, softly.</summary>
    static void Tumble(Track t, int bar, string seq, double g = 0.8)
    {
        double[] hz = { 178, 132, 96, 66 };
        for (int i = 0; i < seq.Length; i++) if (seq[i] != '.') { bool soft = seq[i] == 'o'; int k = soft ? 3 : seq[i] - '1'; t.Add("toms", Ins.Tom(t.R, hz[k] * (1 + t.R.Bi() * 0.01), (soft ? 0.4 : 0.8) + 0.2 * t.R.NextDouble(), 0.24, 0.35), t.T(bar, i) + 0.004 + t.R.Gauss() * 0.006, g, 0.55 - k * 0.36); }
    }
    static void LooseBass(Track t, int bar, string p, double grit, double vel = 0.78) => t.Play(bar, p, n => t.Add("bass", Ins.FingerBass(t.R, n.Midi[0], n.Dur, n.Vel, n.Is('g') ? 0 : grit), n.T), vel, 7, 6);
    /// <summary>Strum with a push into the next chord.</summary>
    static string Push(string r, string next) => $"0:{r}:3! 3:{r}:1g 4:{r}:3 7:{r}:3! 10:{r}:2 12:{r}:1g 13:{r}:1g 14:{next}:2!";

    /// <summary>Chorus pedal: two modulated taps per side. The wobble does a whole number of turns per loop, and reads wrap, so there is no seam.</summary>
    static void Pedal(Track t, string bus, double hz = 0.7, double depthMs = 2.4, double wet = 0.75)
    {
        var b = t.Bus(bus); int n = t.N; double turns = Math.Max(1, Math.Round(hz * n / SR));
        for (int c = 0; c < 2; c++)
        {
            var x = (float[])b[c].Clone(); for (int i = 0; i < n; i++)
            {
                double y = 0; for (int k = 0; k < 2; k++)
                { double d = (11 + k * 7 + depthMs * Math.Sin(2 * Math.PI * (turns * i / n + c * 0.25 + k * 0.5))) * SR / 1000, q = i - d; if (q < 0) q += n; int a = (int)q; double f = q - a; y += x[a % n] * (1 - f) + x[(a + 1) % n] * f; }
                b[c][i] = (float)(x[i] * 0.75 + y * 0.5 * wet);
            }
        }
    }
    /// <summary>Low-pass whose cutoff follows a curve over the loop position in bars. The curve must end where it starts.</summary>
    static void Murk(Track t, string bus, Func<double, double> cut, double q = 0.8)
    { var b = t.Bus(bus); for (int c = 0; c < 2; c++) { var f = new Svf(); int i = 0; Run(b[c], true, x => { f.P(x, cut((i++ % t.N) * (double)t.Bars / t.N), q); return f.Low; }); } }
    /// <summary>Amplifier hum with a whole number of cycles per loop.</summary>
    static void Hum(Track t, double hz)
    {
        var b = t.Bus("hum"); double w = Math.Round(hz * t.N / SR) * 2 * Math.PI / t.N;
        for (int i = 0; i < t.N; i++) { double x = Math.Sin(w * i) + 0.6 * Math.Sin(2 * w * i + 1) + 0.35 * Math.Sin(3 * w * i + 2) + 0.2 * Math.Sin(5 * w * i) + 0.12 * Math.Sin(8 * w * i + 1); b[0][i] += (float)x; b[1][i] += (float)(x + 0.2 * Math.Sin(4 * w * i)); }
    }
    static void Drizzle(Track t, int drops)
    {
        for (int c = 0; c < 2; c++)
        {
            var x = new float[t.N]; for (int i = 0; i < x.Length; i++) x[i] = (float)t.R.Bi(); var a = Biquad.BandPass(3100, 0.5); var z = Biquad.LowPass(6500); Run(x, true, v => z.P(a.P(v)) * 0.25); var b = t.Bus("rain")[c]; for (int i = 0; i < t.N; i++) b[i] += x[i];
        }
        for (int i = 0; i < drops; i++) t.Add("rain", Ins.Block(1300 + t.R.NextDouble() * 2300, 0.05 + 0.3 * Math.Pow(t.R.NextDouble(), 3), 0.004 + 0.008 * t.R.NextDouble()), t.R.NextDouble() * t.N / SR, 1, t.R.Bi() * 0.9);
    }
    /// <summary>Plays one stretch of bars softer on the given buses. Edges are soft and wrap around the loop point.</summary>
    static void Hush(Track t, double from, double to, double db, params string[] names)
    {
        double In(double x) => Gru.Smooth((x - from) / 0.12 + 0.5) * (1 - Gru.Smooth((x - to) / 0.12 + 0.5));
        foreach (string name in names) { var b = t.Bus(name); for (int i = 0; i < t.N; i++) { double x = i * (double)t.Bars / t.N; float g = (float)Db(db * Math.Min(1, In(x) + In(x - t.Bars) + In(x + t.Bars))); b[0][i] *= g; b[1][i] *= g; } }
    }
    static void GrungeAmps(Track t, double drive = 42, double bright = 3400)
    {
        foreach (var (bus, side) in new[] { ("gtrL", 0), ("gtrR", 1) })
        { var b = t.Bus(bus); var amp = new Amp(drive * (side == 0 ? 1 : 0.8), 72, bright * (side == 0 ? 1 : 0.88)); Run(b[0], t.Loop, amp.P); var g = t.Bus("guitars"); for (int i = 0; i < t.N; i++) { g[side][i] += b[0][i]; g[1 - side][i] += b[0][i] * 0.18f; } }
        t.Fx("guitars", () => Biquad.Peak(210, 0.8, 2).P); t.Fx("guitars", () => Biquad.Peak(700, 0.7, 2).P); // woolly where the goat is scooped
        t.Fx("bass", () => Biquad.LowPass(3000).P); t.Fx("bass", () => Biquad.Peak(80, 0.8, 2).P);
    }

    // ---------- GRUNGE LOUNGE: one guitar in a wet loft, about 72 BPM with breathing time, 16 bars ----------
    static Track GrungeLounge()
    {
        const double beat = 15 / 72.0; // he slows into the end of every fourth bar and catches up again
        var t = new Track("music.grunge.lounge", 72, 16, 0, true, 7201, 0, s => s * beat + 0.09 * (1 - Math.Cos(2 * Math.PI * s / 64)) - 0.05 * Math.Sin(2 * Math.PI * s / 32)) { Scale = Dmin };
        string[] line =
        {
            CrowPick[0], CrowPick[1], CrowPick[2], "0:G2:9 2:D3:8 4:F4:8! 9:D4:6", CrowPick[0], "0:Bb2:9 3:F3:8 6:F4:9! 12:G4:4", "0:F2:9 2:C3:8 4:A3:6 6:F4:5! 11:E4:5", "0:E2:12 4:Bb3+E4:11",
            "0:D3:9 4:F4:4! 8:A4:7", "0:Bb2:9 4:F4:4! 8:G4:3 11:F4:5", "0:C#3:9 4:F4:4! 8:Bb4:7", "0:G2:12 4:A4:4 8:F4:4! 12:D4:4", "0:D3:9 2:A3:6 6:F4:4! 10:C5:6", "0:Bb2:9 2:F3:8 6:F4:4! 10:D4:6", "0:A2:9 2:E3:8 6:F4:3! 9:E4:7", "0:D3+A3+F4:14",
        };
        for (int b = 0; b < 16; b++) Picked(t, b, line[b], b % 8 == 7 ? 0.45 : 0.6, 14);
        // someone left the amplifier on: twice it starts to sing by itself, and gives up
        Howls(t, 7, "6:F4:12", 0.35, 1.6, 0.3, 0.5); Howls(t, 15, "4:F4:13", 0.4, 1.8, 0.4, -0.5);
        Hum(t, Hz(38)); Drizzle(t, 420); Pedal(t, "clean", 0.8, 2.8, 0.95); Echo(t, "clean", 0.62, 0.22, 2); t.Fx("clean", () => Biquad.HighPass(75).P); t.Fx("clean", () => Biquad.Peak(1900, 0.8, 3).P);
        t.Mix("clean", 0, 0.32); t.Mix("hum", -19, 0); t.Mix("rain", -21, 0.1); t.Mix("howl", -17, 0.6);
        t.Finish(-18, 0.86, 0.45, glue: 1.5); return t;
    }

    // ---------- GRUNGE DUEL: 92 BPM, 24 bars: verse, chorus, verse, heavier chorus ----------
    static void CrowVerseBass(Track t, int b, int q, double grit = 0.1) => LooseBass(t, b, new[] { "0:D2:5! 7:D2:1g 8:A1:3 12:C2:2 14:D2:2", "0:Bb1:5! 8:F1:3 12:A1:2 14:Bb1:2", "0:C#2:5! 7:C#2:1g 8:G1:3 12:Bb1:4", "0:G1:6! 8:D2:3 12:F1:2 14:A1:2" }[q], grit);
    static void CrowChorus(Track t, int at, int count, bool high, bool frantic)
    {
        string was = t.Scale; t.Scale = Crooked;
        for (int i = 0; i < count; i++)
        {
            int b = at + i; string r = CrowRoots[i % 8], nx = CrowRoots[(i + 1) % 8], p = frantic ? $"0:{r}:2! 2:{r}:2 4:{r}:1g 5:{r}:1 6:{r}:2! 8:{r}:2 10:{r}:2! 12:{r}:1g 13:{r}:1 14:{nx}:2!" : Push(r, nx);
            Slab(t, b, p, 0.85, frantic ? 8 : 10); LooseBass(t, b, BassOf($"0:{r}:3! 3:{r}:1 4:{r}:3 7:{r}:3! 10:{r}:2 12:{r}:2 14:{nx}:2!"), 0.8); bool fill = i % 4 == 3;
            Garage(t, b, i % 2 == 0 ? "X..x...X..x....." : "X..x..xX..x...x.", fill ? "....X.......X.x." : "....X..g....X...", "X...X...X...X...", i % 2 == 0 ? 2 : 1, i % 2 == 0 ? 0.22 : 0.42); if (fill) Tumble(t, b, "........1.22.344");
            Lead(t, b, CrowTune[i % 8], 0.85); if (high) Lead(t, b, CrowTune[i % 8], 0.75, "harm", 12);
        }
        t.Scale = was;
    }
    static Track GrungeDuel()
    {
        var t = new Track("music.grunge.duel", 92, 24, 0, true, 7202) { Scale = Dmin };
        for (int b = 0; b < 8; b++)
        {
            int q = b % 4; Picked(t, b, CrowPick[q], b < 4 ? 0.55 : 0.68); CrowVerseBass(t, b, q); if (b >= 4 && b < 7) Picked(t, b, "4:A4:3 11:C5:4", 0.4, 14, "clean", 0.6);
            Garage(t, b, b == 7 ? "X.....x.X.x.x.x." : "X.....x...x.....", b == 7 ? "....x...x.x.xxXX" : "....o..g....o...", "x.o.x.o.x.o.x.oo", 0, 0.22); if (b >= 4) Tumble(t, b, b == 7 ? "..3.4.3.4.334444" : b % 2 == 0 ? "..........3.o..." : "......3.o...4.o.", b == 7 ? 0.8 : 0.5);
        }
        Howls(t, 6, "0:F4:30", 0.7, 2.6, 0.9); CrowChorus(t, 8, 8, false, false);
        // second verse: he leans on the toms instead of the hat
        for (int b = 16; b < 20; b++)
        {
            int q = b - 16; Picked(t, b, CrowPick[q], 0.6); CrowVerseBass(t, b, q, 0.25); Garage(t, b, "X.......X.....x.", q == 3 ? "....o.......X.XX" : "....o.......o..g", NoHat, 0); Tumble(t, b, q == 3 ? "4.o.3.o.4.3.3344" : "4.o.3.o.4..o3.o.", 0.7);
            Slab(t, b, new[] { "12:D2:1g 13:D2:1g", "6:Bb2:1g 14:Bb2:1g", "12:C#2:1g 13:C#2:1g", "8:G2:1g 10:G2:1g 12:G2:1g 14:G2:2!" }[q], 0.7);
        }
        Howls(t, 17, "0:F5:14 14:E5:16f", 0.35, 1.2, 0.3, 0.4);
        // the same four chords, long and heavy, falling apart into the first bar
        t.Scale = Crooked; string[] low = { "D1", "Bb1", "C#1", "G1" }; for (int i = 0; i < 4; i++)
        {
            int b = 20 + i; string r = CrowRoots[i]; bool last = i == 3; Slab(t, b, last ? "0:G2:15!" : $"0:{r}:7! 7:{r}:1g 8:{r}:5! 14:{r}:1g", 0.95, 12, 0.22); LooseBass(t, b, last ? "0:G1:14!" : $"0:{low[i]}:7! 8:{low[i]}:4! 12:{low[i]}:3", 0.9);
            Garage(t, b, last ? "X......x........" : "X.....xxX.....x.", last ? "....X..........." : "....X.......X...", last ? "X..............." : "X.......X.......", 2, 0.34); Tumble(t, b, last ? "......1.2..3...4" : "..........4.4...", 0.8); if (!last) { Lead(t, b, CrowTune[new[] { 4, 5, 2 }[i]], 0.85); Lead(t, b, CrowTune[new[] { 4, 5, 2 }[i]], 0.7, "harm", 12); }
        }
        Howls(t, 23, "0:F4:15", 0.8, 0.6, 1); Crash(t, 8, 0, 0.45); Crash(t, 20, 0, 0.5);
        GrungeAmps(t); AmpLead(t, "lead", 15, 0.15, 326, 0.3); AmpLead(t, "harm", 13, -0.4, 326, 0.3); Pedal(t, "clean"); Echo(t, "clean", t.Step16 * 6, 0.26, 2); t.Fx("clean", () => Biquad.Peak(1900, 0.8, 3).P);
        Hush(t, 0, 7.5, -9, "kick", "drums", "bass", "toms"); Hush(t, 16, 19.8, -8, "kick", "drums", "bass", "toms", "clean"); Hush(t, 0, 4, -2, "clean");
        t.Mix("kick", -5.5, 0.06); t.Mix("drums", -3.5, 0.22); t.Mix("toms", -8, 0.22); t.Mix("bass", -7, 0.02); t.Mix("guitars", -0.5, 0.08); t.Mix("clean", -12.5, 0.3); t.Mix("lead", -6, 0.22); t.Mix("harm", -12, 0.25); t.Mix("howl", -13, 0.4);
        t.Finish(-15, 0.82, 0.4, glue: 1.35); return t;
    }

    // ---------- GRUNGE CHORUS (act 2): the color is gone. 60 BPM, 8 bars ----------
    static Track GrungeChorus()
    {
        var t = new Track("music.grunge.chorus", 60, 8, 0, true, 7203) { Scale = Crooked };
        // one note that cannot let go: it bends away, comes back, and tips over into its own overtones
        void Wail(double at, double midi, double dur, double vel, double att, double rel, double bloom, double from, double glide, double pan) => t.Add("howl", Gru.Howl(t.R, midi, dur, vel, att, rel, bloom, from, glide), at, 1, pan);
        Wail(0, 65, 7.6, 0.75, 1.6, 0.8, 1, 0, 1, -0.1); Wail(8, 77, 3.8, 0.8, 0.8, 0.5, 0.35, 65, 0.9, 0.1); Wail(12, 76, 3.6, 0.7, 0.3, 0.7, 0.4, 77, 0.8, 0.15);
        Wail(16, 65, 6.8, 0.8, 1.2, 0.6, 1, 0, 1, -0.1); Wail(23.2, 80, 3.7, 0.7, 0.5, 0.5, 0.25, 77, 0.7, 0.2); Wail(27, 77, 2.2, 0.7, 0.3, 0.5, 0.3, 80, 0.6, 0.1); Wail(29.2, 74, 2.2, 0.6, 0.3, 1.4, 0.2, 77, 0.9, 0);
        string[] floor = { "D2", "D2", "Bb1", "Bb1", "C#2", "C#2", "G1", "A1" };
        for (int b = 0; b < 8; b++)
        {
            double f = Track.Midi(floor[b]); for (int k = 0; k < 2; k++) t.Add("hollow", Ins.Pad(t.R, f + 12 + 7 * k, 3.9, 0.7, 1.1, 420), t.T(b, 0), 1, k == 0 ? -0.6 : 0.6);
            t.Add("bass", Ins.FingerBass(t.R, f, 3.2, 0.7, 0), t.T(b, 0)); if (b % 2 == 1) t.Add("bass", Ins.FingerBass(t.R, f, 0.9, 0.5, 0), t.T(b, 10));
            t.Drum(b, "X..o....x..o....", (v, g) => Ins.Tom(t.R, 54, v, 0.16, 0.08), "pulse", 1, 0, 3); // a heart that is only going through the motions
            if (b % 2 == 0) Slab(t, b, $"0:{floor[b].Replace("1", "2")}:14!", 0.8, 8, 0.25);
        }
        Picked(t, 1, "8:F4:2 11:F4:2 14:F4:2", 0.5, 6); Picked(t, 3, "8:F4:2 11:F4:2 14:E4:2", 0.45, 6); Picked(t, 5, "8:F4:2 11:F4:2 14:G#4:2", 0.5, 6); Picked(t, 7, "6:F4:2 9:E4:2 12:D4:4", 0.45, 6);
        GrungeAmps(t, 30, 2200); t.Fx("guitars", () => Biquad.LowPass(900, 0.6).P); Pedal(t, "clean", 0.5, 3, 1); Echo(t, "clean", 1, 0.55, 5); Echo(t, "howl", 1, 0.3, 3); t.Fx("hollow", () => Biquad.BandPass(330, 0.5).P); t.Fx("pulse", () => Biquad.LowPass(700).P);
        t.Fx("howl", () => Biquad.LowPass(3600, 0.6).P);
        t.Mix("howl", -1.5, 0.45); t.Mix("pulse", -1, 0.2); t.Mix("bass", -5, 0.05); t.Mix("hollow", -7, 0.5); t.Mix("guitars", -9, 0.7); t.Mix("clean", -13, 0.6);
        t.Finish(-15, 0.9, 0.35, glue: 1.8); return t;
    }

    // ---------- GRUNGE UNDERTOW (act 3): 64 BPM, 16 bars, the third quarter is under water ----------
    static Track GrungeUndertow()
    {
        var t = new Track("music.grunge.undertow", 64, 16, 0, true, 7204) { Scale = Crooked };
        string[] drag = { "0:D2:7! 7:D2:1g 8:F2:3! 11:E2:5", "0:D2:6! 6:D2:1g 7:D2:1g 8:G#2:4! 12:G2:4", "0:D2:7! 7:D2:1g 8:F2:3! 11:E2:5", "0:C#2:8! 8:Bb1:7!" }, lift = { "0:G2:8! 8:Bb2:7!", "0:F2:8! 8:C#2:7!", "0:G2:8! 8:Bb2:7!", "0:A2:5! 6:G#2:5! 12:E2:4!" };
        for (int b = 0; b < 16; b++)
        {
            int q = b % 4, part = b / 4; bool under = part == 2; string p = part == 1 ? lift[q] : drag[q];
            Slab(t, b, p, under ? 0.6 : 0.9, 13, 0.12); LooseBass(t, b, BassOf(p).Replace("Bb0", "Bb1"), 0.7, 0.85);
            Garage(t, b, under ? "x.......x......." : q % 2 == 0 ? "X......xX......." : "X......xX..x....", under ? NoHat : q == 3 ? "........X...x.X." : "........X.......", under ? NoHat : part == 1 ? "X.......X......." : "X...x...X...x...", part == 1 ? 2 : 1, part == 1 ? 0.3 : 0.34);
            Tumble(t, b, under ? "4..o..4.3..o..4." : q == 3 ? "......4.3.3.4444" : q == 1 ? "....4.o.....3.4." : "......4.......4.", 0.8);
            Picked(t, b, part == 1 ? new[] { "2:D4:5 6:F4:9! 12:G4:4", "2:C4:5 6:F4:9! 12:G#4:4", "2:D4:5 6:F4:9! 12:Bb4:4", "2:E4:5 6:F4:5! 12:E4:4" }[q] : new[] { "2:A3:6 5:F4:8! 11:E4:5", "2:A3:6 5:F4:6! 10:D4:6", "2:A3:6 5:F4:8! 11:G4:5", "2:F3:6 5:F4:8! 12:D4:4" }[q], under ? 0.75 : 0.5);
        }
        // a voice from the surface
        Lead(t, 4, "0:F4:6!v 6:G4:2 8:F4:8v", 0.8); Lead(t, 5, "0:C5:6!v 6:A4:2 8:G#4:8v", 0.8); Lead(t, 6, "0:D5:6!v 6:Bb4:2 8:F4:8v", 0.8); Lead(t, 7, "0:E5:5!v 6:F5:5v 12:E5:4v", 0.85);
        Howls(t, 9, "0:F4:30", 0.6, 3, 0.5, 0.3); Howls(t, 11, "0:F4:8 8:F5:8f", 0.7, 1.2, 0.8, 0.3, 1.2); Crash(t, 0, 0, 0.4); Crash(t, 4, 0, 0.4); Crash(t, 12, 0, 0.55);
        for (int i = 0; i < 90; i++)
        {
            double at = (i < 60 ? 8 + 4 * t.R.NextDouble() : 16 * t.R.NextDouble()) * 16, f = 170 + t.R.NextDouble() * 500, ph = 0; var o = new float[(int)(0.09 * SR)];
            for (int k = 0; k < o.Length; k++) { double u = k / (double)o.Length; ph += 2 * Math.PI * f * (1 + 0.9 * u) / SR; o[k] = (float)(Math.Sin(ph) * Math.Sin(Math.PI * u)); } t.Add("bubbles", o, at * t.Step16, 0.3 + 0.7 * t.R.NextDouble(), t.R.Bi() * 0.8);
        }
        GrungeAmps(t, 46, 2900); AmpLead(t, "lead", 14, 0.1, 470, 0.45);
        double Dive(double bar) { double d = Gru.Smooth((bar - 7.6) / 0.6) * (1 - Gru.Smooth((bar - 11.2) / 0.8)), swell = 0.5 + 0.5 * Math.Cos(2 * Math.PI * bar / 2); return Math.Exp(Lerp(Math.Log(3000 + 5000 * swell), Math.Log(330 + 260 * swell), d)); }
        Murk(t, "guitars", Dive, 1); Murk(t, "drums", x => Math.Min(14000, Dive(x) * 2.2)); Murk(t, "toms", x => Math.Min(14000, Dive(x) * 2.2)); Pedal(t, "guitars", 0.35, 2.2, 0.55); Pedal(t, "clean", 1.1, 3.6, 1.1); Echo(t, "clean", t.Step16 * 3, 0.4, 3);
        Hush(t, 7.9, 11.6, -7, "kick", "toms", "bass", "guitars");
        t.Mix("kick", -5, 0.1); t.Mix("drums", -5, 0.28); t.Mix("toms", -6, 0.28); t.Mix("bass", -4.5, 0.03); t.Mix("guitars", -0.5, 0.14); t.Mix("clean", -10, 0.45); t.Mix("lead", -7, 0.4); t.Mix("howl", -13, 0.5); t.Mix("bubbles", -20, 0.4);
        t.Finish(-15, 0.88, 0.5, glue: 1.6); return t;
    }

    // ---------- GRUNGE DOCK (act 4): sea air, 84 BPM, 20 bars in B flat ----------
    static Track GrungeDock()
    {
        var t = new Track("music.grunge.dock", 84, 20, 0, true, 7205) { Scale = "Bb C Db D Eb E F G Ab A" };
        // the F again, at home for once: fifth of Bb, third of Db, root of F, ninth of Eb
        string[] root = { "Bb1", "C#2", "F2", "F2", "Bb1", "C#2", "Eb2", "C2" };
        string[] ring = { "0:Bb2:9 2:F3:7 4:D4:6 6:F4:7! 10:C5:6 13:F4:3", "0:C#3:9 2:G#3:7 4:C#4:6 6:F4:7! 10:C5:6 13:G#4:3", "0:F2:9 2:C3:7 4:A3:6 6:F4:7! 10:C5:6 13:A4:3", "0:F2:9 2:C3:7 4:G3:6 6:F4:7! 10:Bb4:6 13:A4:3",
            "0:Bb2:9 2:F3:7 4:D4:6 6:F4:7! 10:D5:6 13:C5:3", "0:C#3:9 2:G#3:7 4:C#4:6 6:F4:7! 10:C5:6 13:G#4:3", "0:Eb3:9 2:Bb3:7 4:G4:6 6:F4:7! 10:Bb4:6 13:G4:3", "0:C3:9 2:G3:7 4:E4:6 6:F4:3! 9:E4:7 13:G4:3" };
        string[] tune = { "0:F4:6! 6:Bb4:2 8:C5:4 12:D5:4", "0:C5:8!v 8:G#4:4 12:F4:4", "0:A4:8!v 8:G4:2 10:F4:6v", "4:C4:4 8:F4:4 12:G4:4", "0:F5:6! 6:D5:2 8:C5:4 12:Bb4:4", "0:C5:4! 4:G#4:4 8:F4:8v", "0:G4:6! 6:Bb4:2 8:F5:8v", "0:E5:8!v 8:D5:4 12:C5:4" };
        string[] second = { "0:D4:6! 6:F4:2 8:F4:4 12:F4:4", "0:G#4:8!v 8:F4:4 12:C#4:4", "0:F4:8!v 8:E4:2 10:C4:6v", "4:A3:4 8:C4:4 12:E4:4", "0:D5:6! 6:Bb4:2 8:F4:4 12:F4:4", "0:G#4:4! 4:F4:4 8:C#4:8v", "0:Eb4:6! 6:G4:2 8:Bb4:8v", "0:C5:8!v 8:G4:4 12:G4:4" };
        for (int b = 0; b < 20; b++)
        { // picked, then drums under it, then twice through the anthem; the last four bars let go
            int k = b % 8; bool loud = b >= 8, last = b == 19; string r = root[k], lo = r.EndsWith('1') ? r : r[..^1] + "1";
            Picked(t, b, ring[k], loud ? 0.7 : 0.6, 9, "clean", b % 2 == 0 ? -0.5 : 0.5); if (b is >= 2 and < 8) Howls(t, b, "0:F4:14", 0.4, 1.4, 0.4, 0.5);
            if (b >= 2) LooseBass(t, b, loud ? $"0:{lo}:3! 4:{lo}:2 6:{lo}:2 8:{lo}:3! 11:{lo}:1 12:{lo}:2 14:{lo}:2" : $"0:{lo}:7! 8:{lo}:6", loud ? 0.6 : 0.1);
            if (b is >= 4 and < 8) { Garage(t, b, "X.......X.x.....", b == 7 ? "....o...x.x.xxXX" : "....o.......o...", "x.x.x.x.x.x.x.x.", 3, 0.3); Tumble(t, b, b == 7 ? "4.4.4.4.3.3.2211" : "......4.......o.", 0.6); Lead(t, b, tune[k], 0.55); }
            if (!loud) continue;
            Slab(t, b, last ? $"0:{r}:15!" : $"0:{r}:4! 4:{r}:2 6:{r}:2! 8:{r}:4! 12:{r}:1g 13:{r}:1 14:{r}:2", 0.85, 10, 0);
            Garage(t, b, last ? "X.......x......." : "X.....x.X.x.....", last ? "....X..........." : b == 15 ? "....X...X.X.XXXX" : "....X.......X..g", last ? "X..............." : b % 2 == 0 ? "X...X...X...X..." : "X.x.X.x.X.x.X.x.", b % 2 == 0 ? 2 : 1, b % 2 == 0 ? 0.24 : 0.38); if (b is 11 or 15) Tumble(t, b, "........1.2.3.44", 0.8); if (last) Tumble(t, b, "......2..3...4..", 0.7);
            Lead(t, b, tune[k], 0.9); if (b >= 12) Lead(t, b, second[k], 0.75, "harm");
        }
        Howls(t, 19, "0:G4:8 8:F4:8f", 0.7, 0.8, 0.7, -0.4, 0.8); foreach (int b in new[] { 8, 12, 16 }) Crash(t, b, 0, 0.5);
        GrungeAmps(t, 30, 4000); AmpLead(t, "lead", 13, 0.12, 357, 0.42); AmpLead(t, "harm", 12, -0.5, 357, 0.4); Pedal(t, "clean", 0.6, 2.6, 1); Echo(t, "clean", t.Step16 * 3, 0.35, 3); t.Fx("clean", () => Biquad.HighShelf(3000, 4).P);
        Hush(t, 2, 7.6, -7, "kick", "drums", "bass", "toms", "lead");
        t.Mix("kick", -5.5, 0.08); t.Mix("drums", -4.5, 0.3); t.Mix("toms", -9, 0.3); t.Mix("bass", -6, 0.02); t.Mix("guitars", -2, 0.16); t.Mix("clean", -6.5, 0.35); t.Mix("lead", -5, 0.34); t.Mix("harm", -9, 0.34); t.Mix("howl", -15, 0.5);
        t.Finish(-15, 0.88, 0.3, glue: 1.5); return t;
    }

    // ---------- GRUNGE ENCORE (act 5): 112 BPM, 28 bars, the amplifiers go one by one ----------
    static Track GrungeEncore()
    {
        var t = new Track("music.grunge.encore", 112, 28, 0, true, 7206) { Scale = Crooked };
        const string riff = "0:D2:3! 3:D2:1g 4:Bb2:3! 7:D2:1g 8:D2:2 10:C#3:3! 13:C3:3", turn = "0:D2:3! 3:D2:1g 4:Bb2:3! 7:D2:1g 8:D2:2 10:G#2:3! 13:E2:3!";
        void Riff(int b, bool odd, double vel) { string p = odd ? turn : riff; Slab(t, b, p, vel, 9, 0.24); LooseBass(t, b, BassOf(p), 0.95); Garage(t, b, "X..xX...X.X..x..", odd ? "....X...X...X.XX" : "....X.......X..x", "X...X...X...X...", 1, 0.45); Tumble(t, b, odd ? "..........3.3.44" : "......4.......4.", 0.8); }
        for (int b = 0; b < 4; b++) Riff(b, b % 2 == 1, 0.9); Howls(t, 0, "0:F5:28", 0.6, 1.2, 0.5, 0.35); Howls(t, 2, "0:F5:14 14:G#5:16f", 0.65, 0.8, 0.5, 0.35);
        CrowChorus(t, 4, 8, false, true);
        // the hole in the middle: only the bass, the clean guitar and his foot
        for (int i = 0; i < 4; i++) { int b = 12 + i; t.Scale = Dmin; Picked(t, b, CrowPick[i], 0.65, 14); CrowVerseBass(t, b, i, 0.3); t.Scale = Crooked; Garage(t, b, "X.......X.......", i == 3 ? "x...x...x.x.XXXX" : NoHat, i == 3 ? "x.x.x.x.x.x.x.x." : NoHat, 1, 0.3); if (i >= 2) Tumble(t, b, i == 2 ? "4...o...4...4..." : "4.4.4.4.33334444", 0.8); }
        Howls(t, 14, "0:F4:31", 0.8, 2.6, 1); CrowChorus(t, 16, 8, true, true);
        for (int i = 0; i < 4; i++)
        { // the riff comes apart: strings slide flat, the drummer hits whatever is left
            int b = 24 + i; if (i < 3) Riff(b, i == 1, 1); else { Slab(t, b, "0:D2:6! 6:D2:9!", 1, 14, 0.3, -5); LooseBass(t, b, "0:D1:4! 6:D1:9!", 1); Garage(t, b, "X..X..X.........", "...X..X...X..X.X", "X.....X.........", 2, 0.4); }
            Tumble(t, b, new[] { "..1...2...3...4.", "1.2.3.4.1.2.3.4.", "11223344.1.2.3.4", "1.1.2.2.3.334444" }[i], 0.8);
        }
        Howls(t, 24, "0:F5:30 30:E5:16f 46:C#5:17f", 0.8, 0.8, 0.9, -0.3); foreach (int b in new[] { 0, 4, 8, 16, 20, 24, 26 }) Crash(t, b, 0, 0.45);
        GrungeAmps(t, 55, 3700); AmpLead(t, "lead", 20, 0.15, 268, 0.3); AmpLead(t, "harm", 18, -0.45, 268, 0.3); Pedal(t, "clean"); Echo(t, "clean", t.Step16 * 6, 0.26, 2);
        // failing amplifier: holes torn into one side or the other, denser towards the end, never at the loop point
        var g = t.Bus("guitars"); var cuts = new Random(77); for (int c = 0; c < 2; c++) for (int k = 0; k < 26; k++)
        { double at = 24 + 3.8 * Math.Sqrt(cuts.NextDouble()); int a = (int)(t.T(0, at * 16) * SR), n = (int)((0.02 + 0.06 * cuts.NextDouble()) * SR); for (int i = 0; i < n; i++) g[c][(a + i) % t.N] *= (float)(1 - 0.9 * Math.Min(1, Math.Min(i, n - 1 - i) / 60.0)); }
        Hush(t, 12, 14.9, -10, "kick", "drums", "bass", "toms"); Hush(t, 12, 16, -3, "clean");
        t.Mix("kick", -6, 0.05); t.Mix("drums", -2.5, 0.18); t.Mix("toms", -6.5, 0.18); t.Mix("bass", -7.5, 0.01); t.Mix("guitars", 0, 0.06); t.Mix("clean", -10, 0.25); t.Mix("lead", -5, 0.2); t.Mix("harm", -8.5, 0.22); t.Mix("howl", -12, 0.35);
        t.Finish(-15, 0.8, 0.35, glue: 1.5); return t;
    }
}

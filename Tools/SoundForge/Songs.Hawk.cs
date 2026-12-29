using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Music for Synth Hawk, all in A minor so the sound effects stay in tune. One theme runs through it: a leap from A up to E, then a step further.
/// The lounge hums it, the duel states it, the show turns it into an anthem and the finale lifts it a whole tone.
/// </summary>
public static partial class Songs
{
    const string Amin = "A B C D E F G";
    static readonly string[] HawkLead =
    {
        "0:A4:3! 3:E5:3 6:F5:6v 12:E5:2 14:D5:2", "0:C5:6v 6:D5:2 8:A4:6v", "0:A4:3! 3:E5:3 6:G5:6v 12:E5:2 14:D5:2", "0:B4:6 6:C5:2 8:D5:4 12:E5:4",
        "0:F5:3! 3:E5:3 6:D5:6v 12:E5:2 14:F5:2", "0:A5:6!v 6:G5:2 8:C5:6v 14:D5:2", "0:E5:3! 3:G5:3 6:C6:6v 12:B5:2 14:G5:2", "0:B5:8!v 8:G#5:7v~",
    };
    static readonly string[] HawkHarmony =
    {
        "0:F4:3! 3:C5:3 6:D5:6v 12:C5:2 14:A4:2", "0:A4:6v 6:A4:2 8:F4:6v", "0:E4:3! 3:C5:3 6:E5:6v 12:C5:2 14:B4:2", "0:G4:6 6:A4:2 8:B4:4 12:B4:4",
        "0:D5:3! 3:C5:3 6:A4:6v 12:C5:2 14:D5:2", "0:F5:6!v 6:E5:2 8:A4:6v 14:B4:2", "0:C5:3! 3:E5:3 6:G5:6v 12:G5:2 14:E5:2", "0:G#5:8!v~ 8:E5:7v",
    };
    // the theme's harmony: Dm F Am Em, Dm F C E
    static readonly string[] HawkRoots = { "D2", "F1", "A1", "E1", "D2", "F1", "C2", "E1" };
    static readonly string[] HawkPads = { "0:F3+A3+C4+E4:15.5", "0:F3+A3+C4+G4:15.5", "0:E3+A3+C4+G4:15.5", "0:E3+G3+B3+D4:15.5", "0:F3+A3+C4+E4:15.5", "0:F3+A3+C4+G4:15.5", "0:E3+G3+C4+D4:15.5", "0:E3+G#3+B3+D4:15.5~" };
    static readonly string[] HawkArps = { "D4 F4 A4 E5", "C4 F4 A4 C5", "C4 E4 A4 E5", "B3 E4 G4 D5", "D4 F4 A4 E5", "C4 F4 A4 C5", "C4 E4 G4 D5", "B3 E4 G#4 D5" };
    static readonly int[] UpDown = { 0, 1, 2, 3, 2, 1 }, Rolling = { 0, 2, 1, 3 };

    // ---------- players ----------
    /// <summary>Sequenced bass from a 16-step mask: r root, o octave, f fifth, capitals are accents.</summary>
    static void SeqBass(Track t, int bar, string root, string mask, double cut = 900, double vel = 0.8, int up = 0)
    {
        double r = Track.Midi(root) + up;
        for (int s = 0; s < 16; s++)
        {
            char c = mask[s]; if (c == '.') continue; double m = r + (char.ToLower(c) == 'o' ? 12 : char.ToLower(c) == 'f' ? 7 : 0), len = s < 15 && mask[s + 1] == '.' ? 1.5 : 0.85;
            t.Add("bass", Syn.Bass(m, t.T(bar, s + len) - t.T(bar, s), Clamp(vel * (char.IsUpper(c) ? 1.2 : 1), 0, 1), cut), t.T(bar, s));
        }
    }
    static void SubBass(Track t, int bar, string p, double vel = 0.7, double cut = 350) => t.Play(bar, p, n => t.Add("bass", Syn.Bass(n.Midi[0], n.Dur, n.Vel, cut), n.T), vel, 0);
    /// <summary>Arpeggio over chord notes. div = notes per bar; the order pattern runs on across bars so accents drift.</summary>
    static void Arps(Track t, int bar, string notes, int[] order, double cut, double vel = 0.7, int div = 16, int up = 0, string bus = "arp", double gate = 0.7)
    {
        var m = M(notes); var pcs = Track.Pcs(t.Scale);
        for (int i = 0; i < div; i++)
        {
            double s = i * 16.0 / div, at = t.T(bar, s), n = m[order[(bar * div + i) % order.Length]] + up; t.NotesTotal++; if (!pcs.Contains((int)n % 12)) t.NotesOut++;
            t.Add(bus, Syn.Arp(n, (t.T(bar, s + 16.0 / div) - at) * gate, vel * (i % 4 == 0 ? 1.15 : 0.9), cut), at, 1, (i & 1) == 0 ? -0.45 : 0.45);
        }
    }
    static void Pads(Track t, int bar, string p, double cut = 1800, double att = 0.15, double vel = 0.7, int up = 0) => t.Play(bar, p, n =>
    { foreach (var m in n.Midi) { t.Add("pad", Syn.Pad(t.R, m, n.Dur, n.Vel, att, cut), n.T, 1, -0.85); t.Add("pad", Syn.Pad(t.R, m, n.Dur, n.Vel, att, cut), n.T, 1, 0.85); } }, vel, 0, 0, up);
    static void Stabs(Track t, int bar, string p, double cut = 3500, double vel = 0.75, int up = 0) => t.Play(bar, p, n =>
    { for (int i = 0; i < n.Midi.Length; i++) t.Add("stab", Syn.Stab(t.R, n.Midi[i], n.Dur, n.Vel, cut), n.T, 1, n.Midi.Length == 1 ? 0 : -0.6 + 1.2 * i / (n.Midi.Length - 1)); }, vel, 1, 0, up);
    static void SynLead(Track t, int bar, string p, double vel = 0.8, int up = 0, string bus = "lead", double cut = 3600, double pan = 0)
    { double last = 0; t.Play(bar, p, n => { t.Add(bus, Syn.Lead(n.Midi[0], n.Dur + 0.01, n.Vel, cut, last, n.Is('v')), n.T, 1, pan); last = n.Midi[0]; }, vel, 1, 0, up); }
    static void Bells(Track t, int bar, string p, double vel = 0.6, double decay = 0.9, int up = 0) => t.Play(bar, p, n => { foreach (var m in n.Midi) t.Add("bell", Syn.Bell(m, n.Dur, n.Vel, decay), n.T, 1, 0.5 * Math.Sin(m * 2.4)); }, vel, 3, 0, up);
    static void Robots(Track t, int bar, string p, double vel = 0.8, int up = 0) => t.Play(bar, p, n =>
    { for (int i = 0; i < 6; i++) t.Add("choir", Syn.Robot(t.R, n.Midi[i % n.Midi.Length] - (i >= 4 ? 12 : 0), n.Dur, n.Vel), n.T + i * 0.002, 0.45, -0.9 + 0.36 * i); }, vel, 0, 0, up);
    static void Machine(Track t, int bar, string kick, string snare, string hat, string open = null, bool clap = false, double hatGain = 0.3)
    {
        t.Drum(bar, kick, (v, g) => Ins.Kick(t.R, v, false), "kick", 1, 0, 0); t.Drum(bar, snare, (v, g) => g ? Ins.Snare(t.R, v, false, true) : Syn.GatedSnare(t.R, v), "drums", 0.8, 0, 0);
        if (clap) t.Drum(bar, snare.Replace('g', '.'), (v, g) => Syn.Clap(t.R, v), "drums", 0.6, 0.15, 0);
        t.Drum(bar, hat, (v, g) => Ins.Cymbal(t.R, v, 0), "drums", hatGain, 0.3, 0.5); if (open != null) t.Drum(bar, open, (v, g) => Ins.Cymbal(t.R, v, 1), "drums", hatGain * 0.75, -0.3, 0.5);
    }
    static void Dives(Track t, int bar, string seq, double g = 0.7)
    { double[] hz = { 230, 172, 128, 92 }; for (int i = 0; i < seq.Length; i++) if (seq[i] != '.') { int k = seq[i] - '1'; t.Add("drums", Syn.DiveTom(t.R, hz[k], 0.85), t.T(bar, i), g, -0.6 + k * 0.4); } }
    /// <summary>Filtered noise climbing into a bar line.</summary>
    static void Riser(Track t, int bar, double bars, double g = 0.5)
    {
        double at = t.T(bar, 0), len = t.T(bar, bars * 16) - at; for (int side = -1; side <= 1; side += 2)
        { var o = new float[(int)(len * SR)]; var f = new Svf(); for (int i = 0; i < o.Length; i++) { double u = i / (double)o.Length; f.P(t.R.Bi(), 400 * Math.Pow(16, u), 1.6); o[i] = (float)(f.Band * u * u * Math.Min(1, (1 - u) * 60)); } t.Add("fx", o, at, g, side * 0.8); }
    }
    /// <summary>The kick pushes a bus down on every beat.</summary>
    static void Pump(Track t, string bus, double depth)
    {
        var b = t.Bus(bus);
        for (int bar = 0; bar < t.Bars; bar++) for (int q = 0; q < 4; q++)
        {
            int a = (int)Math.Round(t.T(bar, q * 4) * SR), z = Math.Min(t.N, (int)Math.Round(t.T(bar, q * 4 + 4) * SR));
            for (int i = a; i < z; i++) { double x = (i - a) / (double)SR, u = (i - a) / (double)(z - a), g = 1 - depth * Math.Min(1, x / 0.005) * Math.Exp(-x / 0.13) * (1 - u); b[0][i] *= (float)g; b[1][i] *= (float)g; }
        }
    }
    /// <summary>Ping-pong echo that wraps around the loop.</summary>
    static void Echo(Track t, string bus, double sec, double fb, int taps = 5)
    {
        var b = t.Bus(bus); var l = (float[])b[0].Clone(); var r = (float[])b[1].Clone(); int n = t.N;
        for (int k = 1; k <= taps; k++) { int d = (int)(sec * k * SR) % n; float g = (float)Math.Pow(fb, k); for (int i = 0; i < n; i++) { int j = i - d; if (j < 0) j += n; b[0][i] += ((k & 1) == 1 ? r[j] : l[j]) * g; b[1][i] += ((k & 1) == 1 ? l[j] : r[j]) * g; } }
    }
    static void SynthEq(Track t)
    { t.Fx("bass", () => Biquad.Peak(75, 0.8, 2).P); t.Fx("bass", () => Biquad.Peak(1100, 0.8, 2.5).P); foreach (var b in new[] { "arp", "pad", "stab", "lead", "harm", "bell", "choir" }) t.Fx(b, () => Biquad.HighPass(170).P); t.Fx("pad", () => Biquad.Peak(450, 0.8, -3).P);
      foreach (var b in new[] { "arp", "pad", "stab", "lead", "drums" }) t.Fx(b, () => Biquad.HighShelf(4200, 6).P); }
    static void Accents(Track t, double g, params int[] bars) { foreach (int b in bars) Crash(t, b, 0, g); }

    // ---------- SYNTH LOUNGE: penthouse at night, 72 BPM, 16 bars ----------
    static Track SynthLounge()
    {
        var t = new Track("music.synth.lounge", 72, 16, 0, true, 7101) { Scale = Amin };
        string[] pads = { "0:F3+A3+C4+E4:15.5", "0:E3+G3+B3+D4:15.5", "0:D3+A3+C4+F4:15.5", "0:E3+A3+B3+C4:15.5", "0:F3+C4+E4+G4:15.5", "0:G3+B3+D4+E4:15.5", "0:A3+C4+E4+G4:15.5", "0:G3+A3+B3+E4:15.5" };
        string[] roots = { "F1", "E1", "D2", "A1", "F1", "G1", "A1", "E1" };
        string[] bells = { "2:E5:4 8:C6:3 11:B5:4", "4:G5:4 10:D5:5", "2:F5:4 8:C6:3 11:A5:4", "6:B5:3 9:E5:6", "2:G5:4 8:E5:3 11:C6:4", "4:B5:4 10:E5:5", "2:G5:3 5:B5:3 8:E6:7", "6:D5:4 12:B4:4" };
        for (int b = 0; b < 16; b++)
        {
            int i = b % 8; Pads(t, b, pads[i], 1100 + 250 * (b / 8) + 60 * i, 0.7, 0.7); SubBass(t, b, $"0:{roots[i]}:7 10:{roots[i]}:{(i % 2 == 0 ? "5" : "2.5")}" + (i % 2 == 0 ? "" : $" 13:{roots[(i + 1) % 8]}:2.5")); Bells(t, b, bells[i], b < 8 ? 0.55 : 0.4, 1.3);
            t.Drum(b, b < 2 ? "................" : "x.........o.....", (v, g) => Ins.Kick(t.R, v, false), "kick", 1, 0, 0); if (b >= 4) t.Drum(b, "........x.......", (v, g) => Syn.GatedSnare(t.R, v * 0.8, 0.28), "drums", 0.5, 0, 0); t.Drum(b, b < 2 ? NoHat : "o.g.o.g.o.g.o.gg", (v, g) => Ins.Shaker(t.R, v), "drums", 0.5, 0.35, 3);
            if (b % 4 != 3) Arps(t, b, HawkArps[new[] { 1, 3, 0, 2, 1, 6, 2, 3 }[i]], new[] { 0, 2, 3, 1 }, 500 + 300 * Math.Sin(Math.PI * (b % 4 + 0.5) / 4), 0.4, 8, 0, "arp", 0.5);
        }
        // the hawk's theme at a third of its speed
        string[] song = { "4:A4:4 8:E5:8v", "0:D5:6v 6:B4:2 8:G4:7v", "4:A4:4 8:F5:8v", "0:E5:6v 6:D5:2 8:C5:7v", "4:C5:4 8:G5:8v", "0:E5:4 4:D5:4 8:B4:7v", "0:C5:13v", "8:B4:4v 12:G4:4" };
        for (int i = 0; i < 8; i++) SynLead(t, 8 + i, song[i], 0.6, 0, "lead", 1500);
        SynthEq(t); Echo(t, "bell", t.Step16 * 3, 0.5); Echo(t, "lead", t.Step16 * 6, 0.35, 3); Echo(t, "arp", t.Step16 * 3, 0.4);
        t.Mix("kick", -9, 0.1); t.Mix("drums", -14, 0.5); t.Mix("bass", -5, 0.02); t.Mix("pad", -5, 0.4); t.Mix("bell", -9, 0.5); t.Mix("lead", -8, 0.5); t.Mix("arp", -15, 0.4);
        t.Finish(-18, 0.88, 0.35, glue: 1.8); return t;
    }

    // ---------- SYNTH DUEL: 100 BPM, 24 bars ----------
    static Track SynthDuel()
    {
        var t = new Track("music.synth.duel", 100, 24, 0, true, 7102) { Scale = Amin }; const string run = "RroRrrorRroRroro", k1 = "X.....x.X.x.....", k2 = "X.....x.X.x...x.", hat = "xoxoxoxoxoxoxoxo";
        // verse: bass and drums prowl, stabs answer in threes
        string[] vr = { "A1", "A1", "F1", "G1", "A1", "A1", "D2", "E1" }, va = { "C4 E4 A4 B4", "C4 E4 A4 C5", "C4 F4 A4 C5", "B3 D4 G4 B4", "C4 E4 A4 B4", "C4 E4 A4 C5", "D4 F4 A4 D5", "B3 E4 G4 B4" };
        string[] vs = { "0:A3+C4+E4:2! 3:A3+C4+E4:2! 6:A3+D4+E4:3!", "", "0:A3+C4+F4:2! 3:A3+C4+F4:2! 6:A3+D4+F4:3!", "0:B3+D4+G4:2! 6:B3+D4+G4:3! 12:B3+D4+G4:2!", "0:A3+C4+E4:2! 3:A3+C4+E4:2! 6:A3+D4+E4:3!", "", "0:A3+D4+F4:2! 3:A3+D4+F4:2! 6:A3+C4+F4:3!", "0:B3+E4+G4:2! 6:B3+E4+G4:2! 10:B3+D4+G4:2! 14:B3+E4+G4:2!" };
        string[] call = { "10:E5:1! 11:D5:1 12:E5:4v", "0:C5:2 3:B4:2 6:A4:5v", "10:A5:1! 11:G5:1 12:F5:4v", "0:E5:2 3:D5:2 6:B4:5v 12:D5:4" };
        for (int b = 0; b < 8; b++)
        {
            SeqBass(t, b, vr[b], run, 800 + b * 60); Machine(t, b, b % 2 == 0 ? k1 : k2, b == 7 ? "....X.....X.XXXX" : TwoFour, hat, b >= 4 ? "..............x." : null); Arps(t, b, va[b], UpDown, 900 + b * 180, 0.6);
            if (vs[b] != "") Stabs(t, b, vs[b]); if (b >= 4) SynLead(t, b, call[b - 4], 0.75); if (b == 7) Dives(t, b, "..1..2..3.......", 0.6);
        }
        // the theme
        for (int i = 0; i < 8; i++)
        {
            int b = 8 + i; SeqBass(t, b, HawkRoots[i], "RrorRrorRrorRror", 1200); Machine(t, b, "X...X...X...X.x.", i == 7 ? "....X...X.X.XXXX" : TwoFour, "x.xxx.xxx.xxx.xx", "..x...x...x...x.", true);
            Pads(t, b, HawkPads[i], 2400); if (i == 7) t.Scale = "A B C D E F G#"; SynLead(t, b, HawkLead[i], 0.9); if (i >= 4) SynLead(t, b, HawkHarmony[i], 0.7, 0, "harm", 2800, -0.4); Arps(t, b, HawkArps[i], Rolling, 2000, 0.5, 16, 12); if (i == 3) Dives(t, b, "..........1.2.3.", 0.6); t.Scale = Amin;
        }
        // the pose: half the band drops out, then the climb back
        for (int i = 0; i < 4; i++)
        {
            int b = 16 + i; string r = new[] { "F1", "G1", "A1", "A1" }[i]; SeqBass(t, b, r, "R.....R.....R...", 700); Machine(t, b, "X.....x.....x...", i == 3 ? "............X.X." : "............X...", "x...x...x...x...", null, true); Pads(t, b, new[] { "0:F3+A3+C4+E4:15.5", "0:G3+B3+D4+E4:15.5", "0:A3+C4+E4+G4:15.5", "0:A3+B3+E4+G4:15.5" }[i], 1500 + 300 * i);
            Arps(t, b, new[] { "C5 E5 A5 C6", "B4 D5 G5 B5", "C5 E5 G5 C6", "B4 E5 G5 B5" }[i], Rolling, 1400 + i * 500, 0.65); Dives(t, b, i % 2 == 0 ? "......1.2......." : "........1..2..3.", 0.7);
        }
        for (int i = 0; i < 4; i++)
        {
            int b = 20 + i; string r = new[] { "D2", "F1", "C2", "E1" }[i]; SeqBass(t, b, r, "RrrrRrrrRrrrRoro", 900 + i * 350); Machine(t, b, i < 3 ? "X...X...X...X..." : "X.X.X.X.XXXX....", i == 3 ? "X.X.X.X.XXXXXXXX" : i == 2 ? "X...X...X...X.X." : TwoFour, hat);
            Arps(t, b, HawkArps[new[] { 0, 1, 6, 7 }[i]], UpDown, 1500 + i * 600, 0.65, 16, i >= 2 ? 12 : 0); SynLead(t, b, new[] { "0:D5:8!v 8:F5:8v", "0:A5:8!v 8:G5:4 12:F5:4", "0:E5:4! 4:G5:4 8:C6:8v", "0:B5:6!v 6:D6:2 8:E6:7v" }[i], 0.8); Pads(t, b, HawkPads[new[] { 0, 1, 6, 7 }[i]], 1800 + i * 400);
        }
        Riser(t, 22, 2); Riser(t, 7, 1, 0.35); Accents(t, 0.4, 0, 8, 12, 16, 20); Accents(t, 0.25, 4, 18);
        SynthEq(t); Pump(t, "pad", 0.6); Pump(t, "arp", 0.35); Pump(t, "bass", 0.3); Echo(t, "arp", t.Step16 * 3, 0.35, 3); Echo(t, "lead", t.Step16 * 3, 0.3, 3); Echo(t, "stab", t.Step16 * 3, 0.3, 3);
        t.Mix("kick", -6.5, 0.02); t.Mix("drums", -2.5, 0.14); t.Mix("bass", -6.5, 0.01); t.Mix("arp", -7, 0.12); t.Mix("pad", -10, 0.2); t.Mix("stab", -8, 0.18); t.Mix("lead", -5.5, 0.22); t.Mix("harm", -11, 0.22); t.Mix("fx", -15, 0.2);
        t.Finish(-15, 0.78, 0.35, glue: 2.5); return t;
    }

    // ---------- SYNTH GRID: 120 BPM, 16 bars. The act lasts about 16 s, which is exactly the first 8 bars: they tell the whole story ----------
    static Track SynthGrid()
    {
        var t = new Track("music.synth.grid", 120, 16, 0, true, 7103) { Scale = Amin + " Bb" };
        string[] arp = { "A3 E4 A4 B4", "A3 E4 A4 C5", "A3 F4 A4 C5", "A3 F4 Bb4 D5", "A3 E4 A4 E5", "A3 F4 A4 F5", "Bb3 F4 Bb4 D5", "B3 E4 G#4 D5" }; int[] three = { 0, 1, 2, 3, 2, 1, 0, 3, 2, 1 };
        for (int b = 0; b < 16; b++)
        {
            int i = b % 8; bool second = b >= 8, end = i == 7; if (end) t.Scale = "A B C D E F G#";
            Arps(t, b, arp[i], three, 700 + i * 320 + (second ? 500 : 0), 0.75, 16, 0, "arp", 0.5); if (second) Arps(t, b, arp[i], Rolling, 2600, 0.45, 8, 12, "bell", 0.4);
            string root = i == 6 ? "Bb1" : end ? "E1" : "A1"; SeqBass(t, b, root, i < 2 && !second ? "R...r...R...r..." : i < 4 && !second ? "R.r.R.r.R.r.R.r." : "RrrrRrrrRrrrRrrr", 500 + i * 120 + (second ? 300 : 0));
            Machine(t, b, i < 2 && !second ? "X.......X......." : "X...X...X...X...", end ? "X..X..X.X.X.XXXX" : i >= 4 || second ? TwoFour : i >= 2 ? "............X..." : NoHat, "x.gox.gox.gox.go", i >= 4 ? "..x...x...x...x." : null, second);
            if (i == 3) Dives(t, b, "........1.2.3.4.", 0.6); if (i == 5) Dives(t, b, "......1..2..3...", 0.6);
            // a warning in minor seconds, higher each time
            SynLead(t, b, new[] { "0:E5:1.5! 8:F5:1.5!", "0:E5:1.5! 8:F5:1.5! 12:E5:1.5", "0:F5:1.5! 8:E5:1.5!", "0:F5:1.5! 6:E5:1.5! 12:D5:1.5", "0:A5:1.5! 6:B5:1.5! 12:A5:1.5!", "0:C6:1.5! 6:B5:1.5! 12:A5:1.5!", "0:D6:5!v 6:C6:4 12:Bb5:4", "0:B5:8!v 8:G#5:3 12:E5:3" }[i], 0.7, 0, "lead", 2600);
            if (i >= 4 || second) Pads(t, b, new[] { "0:A3+B3+E4:15.5", "0:A3+C4+E4:15.5", "0:A3+C4+F4:15.5", "0:Bb3+D4+F4:15.5", "0:A3+C4+E4:15.5", "0:A3+C4+F4:15.5", "0:Bb3+D4+F4:15.5", "0:G#3+B3+D4+E4:15.5" }[i], 1500 + i * 150, 0.05, 0.6); if (end) t.Scale = Amin + " Bb";
        }
        Riser(t, 6, 2); Riser(t, 14, 2); Accents(t, 0.35, 0, 4, 8, 12);
        SynthEq(t); Pump(t, "arp", 0.3); Pump(t, "pad", 0.6); Echo(t, "arp", t.Step16 * 3, 0.4, 4); Echo(t, "lead", t.Step16 * 3, 0.45, 4); Echo(t, "bell", t.Step16 * 3, 0.4, 3);
        t.Mix("kick", -6, 0.03); t.Mix("drums", -4, 0.18); t.Mix("bass", -6, 0.01); t.Mix("arp", -4, 0.15); t.Mix("bell", -12, 0.25); t.Mix("pad", -11, 0.25); t.Mix("lead", -8, 0.3); t.Mix("fx", -14, 0.2);
        t.Finish(-15, 0.8, 0.35, glue: 2.4); return t;
    }

    // ---------- SYNTH LIFT: 100 to 150 BPM over 24 bars. Every 6 bars the key climbs a minor third; four climbs make an octave, so the loop never stops rising.
    // At the loop point the tempo falls by a third, and the arpeggio goes from four to six notes a beat, so the notes themselves keep their speed. ----------
    static Track SynthLift()
    {
        const double b0 = 100, b1 = 150; const int steps = 24 * 16; double Warp(double s) => 15 * steps / (b1 - b0) * Math.Log((b0 + (b1 - b0) * s / steps) / b0);
        var t = new Track("music.synth.lift", b0, 24, 0, true, 7104, warp: Warp); int[] low = { 0, 3, 6, -3 };
        string[] scales = { Amin, "C D D# F G G# A#", "D# F F# G# A# B C#", "F# G# A B C# D E" };
        string[] roots = { "A1", "F1", "D2", "A1", "F1", "G1" }, arp = { "A3 C4 E4 A4", "A3 C4 F4 A4", "A3 D4 F4 A4", "A3 C4 E4 A4", "A3 C4 F4 A4", "B3 D4 G4 B4" };
        string[] pad = { "0:A3+C4+E4:15.5", "0:A3+C4+F4:15.5", "0:A3+D4+F4:15.5", "0:A3+C4+E4:15.5", "0:A3+C4+F4:15.5", "0:B3+D4+G4:15.5" };
        string[] top = { "0:A4:6!v 6:C5:2 8:E5:8v", "0:F5:6v 6:E5:2 8:C5:8v", "0:D5:6! 6:E5:2 8:F5:8v", "0:E5:11!v 12:C5:4", "0:F5:6! 6:G5:2 8:A5:8v", "0:B5:8!v 8:A5:4 12:G5:4" };
        for (int b = 0; b < 24; b++)
        {
            int k = b / 6, i = b % 6, up = k * 3; bool start = b < 2, last = i == 5; t.Scale = scales[k];
            Arps(t, b, arp[i], start ? new[] { 0, 1, 2, 3, 2, 1 } : Rolling, 900 + b * 110, 0.7, start ? 24 : 16, up); Pads(t, b, pad[i], 1300 + b * 60, 0.12, 0.65, low[k]);
            SeqBass(t, b, roots[i], start ? "R.......R......." : k == 0 ? "R.r.R.r.R.r.R.r." : k == 3 ? "RrorRrorRrorRror" : "R.roR.roR.roR.ro", 600 + b * 50, 0.8, low[k]);
            if (!start) Machine(t, b, k == 3 && last ? "X.X.X.X.XXXXXXXX" : "X...X...X...X...", last ? (k == 3 ? "X.X.X.X.XXXXXXXX" : "....X...X.X.XXXX") : k == 0 ? "............X..." : k == 3 ? "..X...X...X...X." : TwoFour, k < 2 ? "x.o.x.o.x.o.x.o." : "xoxoxoxoxoxoxoxo", k >= 1 ? "..x...x...x...x." : null, k >= 2);
            else t.Drum(b, "x...x...x...x...", (v, g) => Ins.Kick(t.R, v * 0.7, false), "kick", 1, 0, 0);
            if (!start) SynLead(t, b, top[i], 0.8, up, "lead", 3000); if (last) Dives(t, b, "1...2...3...4...", 0.55); if (k >= 2 && i % 2 == 1) Stabs(t, b, i == 5 ? "0:B3+D4+G4:2! 4:B3+D4+G4:2! 8:B3+D4+G4:2! 12:B3+D4+G4:2!" : "10:A3+C4+F4:1.5! 13:A3+C4+F4:2!", 3000, 0.7, up); if (last) Riser(t, b, 1, 0.5);
        }
        // the lift itself: octaves of one sine, always gliding up, fading in below and out above
        var fx = t.Bus("cable"); double phase = 0; for (int o = 0; o < 6; o++) for (int i = 0; i < t.N; i++) { double u = o + i / (double)t.N; phase += 2 * Math.PI * 55 * Math.Pow(2, u) / SR; float v = (float)(Math.Sin(phase) * Math.Pow(Math.Sin(Math.PI * u / 6), 2) * 0.3); fx[0][i] += v; fx[1][i] += v; }
        Accents(t, 0.35, 0, 2, 6, 12, 18); Accents(t, 0.25, 9, 15, 21);
        SynthEq(t); Pump(t, "pad", 0.6); Pump(t, "arp", 0.3); Pump(t, "bass", 0.25); Echo(t, "lead", 0.36, 0.25, 3);
        t.Mix("kick", -6, 0.02); t.Mix("drums", -3, 0.14); t.Mix("bass", -6, 0.01); t.Mix("arp", -6, 0.14); t.Mix("pad", -10, 0.2); t.Mix("stab", -12, 0.18); t.Mix("lead", -5.5, 0.22); t.Mix("fx", -15, 0.2); t.Mix("cable", -17, 0.1);
        t.Finish(-15, 0.76, 0.35, glue: 2.5); return t;
    }

    // ---------- SYNTH SPIRE: the show above the clouds, 104 BPM, 24 bars ----------
    static Track SynthSpire()
    {
        var t = new Track("music.synth.spire", 104, 24, 0, true, 7105) { Scale = Amin };
        // curtain: fanfare, the drones answer
        string[] fan = { "0:F3+A3+C4+F4:3! 3:F3+A3+C4+F4:3! 6:F3+A3+C4+G4:6!", "0:G3+B3+D4+G4:3! 3:G3+B3+D4+G4:3! 6:G3+B3+D4+A4:6!", "0:A3+C4+E4+A4:3! 3:A3+C4+E4+A4:3! 6:A3+C4+E4+B4:6!", "0:G3+C4+E4+C5:3! 3:G3+C4+E4+C5:3! 6:G3+B3+D4+B4:9!" }; string[] fr = { "F1", "G1", "A1", "C2" };
        for (int b = 0; b < 4; b++) { Stabs(t, b, fan[b], 4200, 0.85); SeqBass(t, b, fr[b], "R..R..R.r.r.R.o.", 1000); Machine(t, b, "X..X..X.....X...", b == 3 ? "....X...X.X.XXXX" : TwoFour, "x.o.x.o.x.o.x.o.", null, true); Robots(t, b, b == 3 ? "12:D4+G4:3!" : "12:C4+E4:1.5! 14:C4+E4:1.5!"); Pads(t, b, "0:" + new[] { "F3+C4", "G3+D4", "A3+E4", "C4+G4" }[b] + ":15.5", 2200); }
        // verse: a strut on Am F C G
        string[] vr = { "A1", "F1", "C2", "G1" }, va = { "C5 E5 A5 E5", "C5 F5 A5 F5", "C5 E5 G5 E5", "B4 D5 G5 D5" }, vp = { "0:A3+C4+E4+B4:15.5", "0:A3+C4+F4+G4:15.5", "0:G3+C4+E4+B4:15.5", "0:G3+B3+D4+A4:15.5" };
        string[] vl = { "0:E5:4! 4:D5:2 6:C5:4 10:A4:5v", "", "0:G5:4! 4:E5:2 6:D5:4 10:C5:5v", "8:B4:2 10:C5:2 12:D5:4", "0:E5:4! 4:D5:2 6:C5:4 10:E5:5v", "8:F5:2 10:G5:2 12:A5:4", "0:G5:6!v 6:E5:2 8:C5:7v", "0:D5:6!v 6:E5:2 8:G5:8v" };
        for (int i = 0; i < 8; i++)
        {
            int b = 4 + i, q = i % 4; SeqBass(t, b, vr[q], "R.roR.roR.roRoro", 1000 + i * 40); Machine(t, b, i % 2 == 0 ? "X.....x.X......." : "X.....x.X..x..x.", i == 7 ? "....X.....X.XXXX" : TwoFour, "x.xxx.xxx.xxx.xx"); Arps(t, b, va[q], Rolling, 1500 + 120 * i, 0.5); Pads(t, b, vp[q], 1900);
            if (vl[i] != "") SynLead(t, b, vl[i], 0.8); if (q is 1 or 3 && i < 4) Robots(t, b, q == 1 ? "0:A3+C4:3! 4:A3+C4:3!" : "0:B3+D4:3! 4:B3+D4:3!", 0.7); if (i == 7) Dives(t, b, "1..2..3.........", 0.6);
        }
        // anthem on F G Am C, F G Am E
        string[] ar = { "F1", "G1", "A1", "C2", "F1", "G1", "A1", "E1" }, ap = { "0:F3+A3+C4+G4:15.5", "0:G3+B3+D4+G4:15.5", "0:A3+C4+E4+G4:15.5", "0:G3+C4+E4+G4:15.5", "0:F3+A3+C4+G4:15.5", "0:G3+B3+D4+A4:15.5", "0:A3+C4+E4+B4:15.5", "0:G#3+B3+E4+B4:15.5~" };
        string[] al = { "0:A4:3! 3:E5:3 6:F5:6v 12:E5:2 14:C5:2", "0:D5:6v 6:E5:2 8:B4:6v 14:B4:2", "0:C5:3! 3:E5:3 6:A5:6v 12:G5:2 14:E5:2", "0:G5:8!v 8:E5:4 12:D5:2 14:C5:2", "0:A5:3! 3:G5:3 6:F5:6v 12:E5:2 14:F5:2", "0:G5:6v 6:A5:2 8:B5:6v 14:G5:2", "0:C6:6!v 6:B5:2 8:A5:4 12:E5:4", "0:B5:8!v 8:G#5:7v~" };
        string[] ah = { "0:F4:3! 3:C5:3 6:C5:6v 12:C5:2 14:A4:2", "0:B4:6v 6:B4:2 8:G4:6v 14:G4:2", "0:A4:3! 3:C5:3 6:E5:6v 12:E5:2 14:C5:2", "0:E5:8!v 8:C5:4 12:B4:2 14:G4:2", "0:F5:3! 3:E5:3 6:C5:6v 12:C5:2 14:C5:2", "0:D5:6v 6:F5:2 8:G5:6v 14:D5:2", "0:E5:6!v 6:E5:2 8:E5:4 12:C5:4", "0:G#5:8!v~ 8:E5:7v" };
        string[] choir = { "0:C4+F4:15!", "0:D4+G4:15!", "0:E4+A4:15!", "0:E4+G4:15!", "0:F4+A4:15!", "0:G4+B4:15!", "0:A4+C5:15!", "0:G#4+B4:15!~" }, aa = { "C5 F5 A5 C6", "B4 D5 G5 B5", "C5 E5 A5 C6", "C5 E5 G5 C6", "C5 F5 A5 C6", "D5 G5 B5 D6", "C5 E5 A5 E6", "B4 E5 G#5 B5" };
        for (int i = 0; i < 8; i++)
        {
            int b = 12 + i; SeqBass(t, b, ar[i], "RrorRrorRrorRror", 1400); Machine(t, b, "X...X...X...X...", i == 7 ? "....X...X.X.XXXX" : TwoFour, "x.xxx.xxx.xxx.xx", "..x...x...x...x.", true); if (i == 7) t.Scale = "A B C D E F G#";
            Pads(t, b, ap[i], 3000, 0.08, 0.8); Robots(t, b, choir[i], 0.75); SynLead(t, b, al[i], 0.95); SynLead(t, b, ah[i], 0.75, 0, "harm", 3000, 0.4); Arps(t, b, aa[i], UpDown, 2600, 0.5); t.Scale = Amin; if (i == 3) Dives(t, b, "........1.2.3.4.", 0.6);
        }
        // the drones chant over toms, the fanfare comes back and lifts into the top
        for (int i = 0; i < 4; i++)
        {
            int b = 20 + i; Robots(t, b, i == 3 ? "0:B3+E4:2! 4:B3+E4:2! 8:D4+G4:2! 12:D4+G4:3!" : i % 2 == 0 ? "0:A3+E4:2! 3:A3+E4:2! 6:C4+E4:3! 12:A3+D4:2!" : "0:A3+E4:2! 3:A3+E4:2! 6:C4+G4:6!", 0.9); Machine(t, b, "X...X...X...X...", i == 3 ? "X...X...X.X.XXXX" : "....X.......X...", i < 2 ? "x...x...x...x..." : "x.x.x.x.x.x.x.x.", null, true);
            Dives(t, b, i % 2 == 0 ? "..1...2...3...4." : "..1..2..3..4..3.", 0.6); SeqBass(t, b, i == 3 ? "E1" : i == 2 ? "D2" : "A1", i < 2 ? "R...R...R...R..." : "RrrrRrrrRrrrRrrr", 900 + 300 * i); Arps(t, b, i == 3 ? "B3 E4 G4 D5" : i == 2 ? "D4 F4 A4 D5" : "A3 E4 A4 E5", UpDown, 1200 + 700 * i, 0.65);
            if (i >= 2) SynLead(t, b, i == 2 ? "0:D5:4! 4:F5:4 8:A5:8v" : "0:B5:8!v 8:D6:7v", 0.8);
        }
        Riser(t, 11, 1, 0.4); Riser(t, 22, 2); Accents(t, 0.42, 0, 4, 12, 16, 20); Accents(t, 0.27, 2, 8, 14, 18);
        SynthEq(t); Pump(t, "pad", 0.55); Pump(t, "arp", 0.35); Pump(t, "bass", 0.25); Echo(t, "arp", t.Step16 * 3, 0.35, 3); Echo(t, "lead", t.Step16 * 4, 0.3, 3); Echo(t, "choir", t.Step16 * 4, 0.25, 2);
        t.Mix("kick", -5, 0.04); t.Mix("drums", -3, 0.24); t.Mix("bass", -5, 0.01); t.Mix("arp", -10, 0.2); t.Mix("pad", -7, 0.3); t.Mix("stab", -7, 0.28); t.Mix("lead", -5, 0.32); t.Mix("harm", -9.5, 0.3); t.Mix("choir", -9, 0.4); t.Mix("fx", -15, 0.2);
        t.Finish(-15, 0.86, 0.33, glue: 2.4); return t;
    }

    // ---------- SYNTH OVERLOAD: 118 BPM, 32 bars. Bass of the duel, pattern of the grid, choir of the show, all at once ----------
    static Track SynthOverload()
    {
        var t = new Track("music.synth.overload", 118, 32, 0, true, 7106) { Scale = Amin }; const string hats = "XoxoXoxoXoxoXoxo", off = "..x...x...x...x.";
        string[] sr = { "A1", "A1", "F1", "G1", "A1", "C2", "D2", "E1" }, sa = { "A3 E4 A4 C5", "A3 E4 B4 C5", "A3 F4 A4 C5", "B3 D4 G4 B4", "A3 E4 A4 E5", "C4 E4 G4 E5", "D4 F4 A4 F5", "B3 E4 G4 E5" };
        string[] st = { "0:A3+C4+E4:2! 3:A3+C4+E4:2! 6:A3+D4+E4:2! 10:A3+C4+E4:2! 13:G3+C4+E4:2!", "0:A3+C4+E4:2! 6:A3+D4+E4:4!", "0:A3+C4+F4:2! 3:A3+C4+F4:2! 6:A3+D4+F4:2! 10:A3+C4+F4:2! 13:G3+C4+F4:2!", "0:B3+D4+G4:2! 6:B3+D4+G4:2! 10:B3+D4+G4:2! 14:B3+D4+G4:2!" };
        string[] sl = { "10:E5:1! 11:D5:1 12:E5:4v", "0:G5:2! 3:E5:2 6:A5:6v", "10:A5:1! 11:G5:1 12:F5:4v", "0:E5:2! 3:D5:2 6:G5:5v 12:B5:4" };
        for (int b = 0; b < 8; b++)
        {
            SeqBass(t, b, sr[b], "RroRrrorRroRroro", 1300); Machine(t, b, "X..xX...X..xX.x.", b == 7 ? "....X...X.X.XXXX" : b % 2 == 0 ? TwoFour : "....X..g.g..X...", hats, off, true); Arps(t, b, sa[b], new[] { 0, 1, 2, 3, 2, 1, 0, 3, 2, 1 }, 1800 + b * 200, 0.6);
            if (b % 4 != 3 || b == 3) Stabs(t, b, b < 4 ? st[b] : b == 4 ? st[0] : b == 5 ? "0:G3+C4+E4:2! 6:G3+C4+E4:4!" : "0:A3+D4+F4:2! 3:A3+D4+F4:2! 6:A3+D4+F4:2! 10:A3+D4+F4:2!", 4200, 0.8); if (b >= 4) SynLead(t, b, sl[b - 4], 0.8); if (b >= 4) Robots(t, b, new[] { "0:E4:15!", "0:E4+G4:15!", "0:F4+A4:15!", "0:G4+B4:7! 8:G4+B4:7!" }[b - 4], 0.7); if (b == 7) Dives(t, b, "1..2..3..4......", 0.6);
        }
        // the theme, and at the end once more a whole tone higher
        void Theme(int at, int up)
        {
            for (int i = 0; i < 8; i++)
            {
                int b = at + i; bool turn = up > 0 && i == 7; int k = turn ? 0 : up; if (i == 7) t.Scale = turn ? "A B C D E F G#" : t.Scale;
                SeqBass(t, b, HawkRoots[i], "RrorRrorRrorRoro", 1500, 0.8, k); Machine(t, b, turn ? "X.X.X.X.XXXXXXXX" : "X...X..xX...X.x.", turn ? "X.X.X.X.XXXXXXXX" : i == 7 ? "....X...X.X.XXXX" : TwoFour, hats, off, true); Pads(t, b, HawkPads[i], 3200, 0.05, 0.8, k);
                SynLead(t, b, HawkLead[i], 0.95, k, "lead", 4200); SynLead(t, b, HawkHarmony[i], 0.75, k, "harm", 3200, -0.4); Arps(t, b, HawkArps[i], up > 0 ? UpDown : Rolling, 2800, 0.5, 16, 12 + k);
                if (up > 0 || i >= 4) Robots(t, b, new[] { "0:D4+A4:15!", "0:C4+A4:15!", "0:E4+A4:15!", "0:E4+G4:15!", "0:F4+A4:15!", "0:F4+A4:15!", "0:E4+G4:15!", "0:E4+B4:15!" }[i], 0.75, k); if (i == 3) Dives(t, b, "........1.2.3.4.", 0.6);
            }
        }
        Theme(8, 0);
        // the transmission breaks up: half time, thunder toms, the warning from the grid, then the climb
        t.Scale = Amin + " Bb"; for (int i = 0; i < 4; i++)
        {
            int b = 16 + i; SeqBass(t, b, i == 3 ? "Bb1" : i == 1 ? "F1" : "A1", "R..R..R.....R.R.", 1100); Machine(t, b, "X..x..X.....x.x.", i == 3 ? "........X...X.XX" : "........X.......", "x.o.x.o.x.o.x.o.", null, true); Dives(t, b, i % 2 == 0 ? "...1..2.....3.4." : "...1..2...3.34.4", 0.75);
            Stabs(t, b, new[] { "0:A3+E4+A4:3! 6:A3+E4+Bb4:5!", "0:A3+F4+A4:3! 6:A3+F4+C5:5!", "0:A3+E4+A4:3! 6:A3+E4+Bb4:5!", "0:Bb3+F4+Bb4:3! 6:Bb3+F4+D5:5! 12:Bb3+F4+D5:3!" }[i], 4500, 0.9); SynLead(t, b, new[] { "8:E5:2! 10:F5:2 12:E5:4v", "8:F5:2! 10:G5:2 12:A5:4v", "8:E5:2! 10:F5:2 12:Bb5:4v", "0:D6:8!v 8:C6:4 12:Bb5:4" }[i], 0.8); Arps(t, b, new[] { "A4 E5 A5 B5", "A4 F5 A5 C6", "A4 E5 A5 B5", "Bb4 F5 Bb5 D6" }[i], Rolling, 1600 + i * 300, 0.45);
        }
        t.Scale = Amin; for (int i = 0; i < 4; i++)
        {
            int b = 20 + i; SeqBass(t, b, new[] { "A1", "C2", "D2", "E1" }[i], "RrrrRrrrRrrrRrrr", 900 + i * 300); Machine(t, b, i == 3 ? "X.X.X.X.XXXX...." : "X...X...X...X...", i == 3 ? "X.X.X.X.XXXXXXXX" : i == 2 ? "X.X.X.X.X.X.X.X." : "X...X...X...X...", hats); Arps(t, b, new[] { "A3 C4 E4 A4", "C4 E4 G4 C5", "D4 F4 A4 D5", "E4 G4 B4 E5" }[i], UpDown, 1200 + i * 800, 0.7); Arps(t, b, new[] { "A3 C4 E4 A4", "C4 E4 G4 C5", "D4 F4 A4 D5", "E4 G4 B4 E5" }[i], Rolling, 2400, 0.4, 16, 12);
            Robots(t, b, new[] { "0:A3+E4:2! 4:A3+E4:2! 8:A3+E4:2! 12:A3+E4:2!", "0:C4+G4:2! 4:C4+G4:2! 8:C4+G4:2! 12:C4+G4:2!", "0:D4+A4:2! 4:D4+A4:2! 8:D4+A4:2! 12:D4+A4:2!", "0:E4+B4:7! 8:E4+B4:6!" }[i], 0.85); SynLead(t, b, new[] { "0:A4:8!v 8:C5:8v", "0:E5:8!v 8:G5:8v", "0:F5:8!v 8:A5:8v", "0:B5:8!v 8:D6:7v" }[i], 0.8);
        }
        t.Scale = "B C# D E F# G A"; Theme(24, 2); t.Scale = Amin;
        Riser(t, 7, 1, 0.4); Riser(t, 22, 2); Riser(t, 31, 1, 0.4); Accents(t, 0.42, 0, 4, 8, 12, 16, 20, 24, 28); Accents(t, 0.27, 2, 6, 10, 14, 18, 22, 26, 30);
        SynthEq(t); Pump(t, "pad", 0.55); Pump(t, "arp", 0.35); Pump(t, "bass", 0.25); Echo(t, "arp", t.Step16 * 3, 0.3, 2); Echo(t, "lead", t.Step16 * 3, 0.28, 3);
        t.Mix("kick", -5.5, 0.02); t.Mix("drums", -2.5, 0.16); t.Mix("bass", -6, 0.01); t.Mix("arp", -9, 0.14); t.Mix("pad", -10, 0.2); t.Mix("stab", -7.5, 0.18); t.Mix("lead", -4.5, 0.22); t.Mix("harm", -9.5, 0.22); t.Mix("choir", -9.5, 0.3); t.Mix("fx", -15, 0.2);
        t.Finish(-15, 0.8, 0.35, glue: 2.7); return t;
    }
}

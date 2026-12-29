using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Music for Punk Rat: three chords in A and no patience, 176 BPM and faster. One record, one riff: six strokes on A that trip early into B, D hanging over the bar line, and a hole at the end where the gang shouts.
/// The duel plays it raw, the bins tiptoe through it, the sewer drowns it, the pit shouts it, and in the riot a shamisen fights the guitar for it. In the junkyard it comes out of a radio that is nearly dead.
/// </summary>
public static partial class Songs
{
    const string Amaj = "A B C# D D# E F# G#", Adark = "A B C D E F# G";
    /// <summary>The riff, one letter per eighth note, all downstrokes: . rest, - keep ringing. See <see cref="Strokes"/>.</summary>
    static readonly string[] RatRiff = { "AAAAAABB", "BBBDDDD.", "AAAAAABB", "D-B-A-.." }, RatChorus = { "DDDDDDDD", "AAAAAAAA", "EEEEEEEE", "BBBBBBBB", "DDDDDDDD", "AAAAAAEE", "FFFFFFFF", "E-E-EEEE" };
    static readonly string[] RatTune = { "0:E4:2! 2:E4:2 4:F#4:4 8:E4:2 10:C#4:4! 14:B3:2", "0:F#4:4! 4:D#4:2 6:F#4:4! 10:A4:4", "0:E4:2! 2:E4:2 4:F#4:4 8:A4:2 10:B4:4! 14:A4:2", "0:F#4:4! 4:D#4:4! 8:E4:3 11:C#4:1 12:A3:3" };
    static readonly string[] RatSing = { "0:A4:6! 6:F#4:2 8:A4:6", "0:E4:4! 4:C#4:2 6:E4:8", "0:G#4:6! 6:F#4:2 8:E4:6", "0:F#4:4! 4:D#4:2 6:B3:7", "0:A4:6! 6:F#4:2 8:D4:6", "0:E4:4! 4:A4:2 6:C#5:6! 12:B4:4", "0:A4:6! 6:G#4:2 8:F#4:6", "0:G#4:3! 4:G#4:3! 8:B4:7!" };
    static readonly string[] RatBass = { "0:A1:2! 2:A1:2 4:A1:2 6:E2:2 8:F#2:2 10:E2:2 12:B1:2! 14:B1:2", "0:B1:2 2:B1:2 4:F#2:2 6:D2:2! 8:D2:2 10:F#2:2 12:A2:2", "0:A1:2! 2:A1:2 4:C#2:2 6:E2:2 8:F#2:2 10:A2:2 12:B1:2! 14:B1:2", "0:D2:4! 4:B1:4! 8:A1:4!" };
    static readonly string[] RatRun = { "0:D2:2! 2:D2:2 4:D2:2 6:D2:2 8:F#2:2 10:F#2:2 12:E2:2 14:D2:2", "0:A1:2! 2:A1:2 4:A1:2 6:A1:2 8:C#2:2 10:C#2:2 12:E2:2 14:F#2:2", "0:E2:2! 2:E2:2 4:E2:2 6:E2:2 8:G#2:2 10:G#2:2 12:F#2:2 14:E2:2", "0:B1:2! 2:B1:2 4:B1:2 6:B1:2 8:D#2:2 10:F#2:2 12:E2:2 14:D#2:2",
        "0:D2:2! 2:D2:2 4:D2:2 6:D2:2 8:A2:2 10:F#2:2 12:E2:2 14:D2:2", "0:A1:2! 2:A1:2 4:C#2:2 6:C#2:2 8:E2:2 10:E2:2 12:E2:2 14:E2:2", "0:F#2:2! 2:F#2:2 4:F#2:2 6:F#2:2 8:E2:2 10:E2:2 12:C#2:2 14:C#2:2", "0:E2:4! 4:E2:4! 8:E2:2 10:E2:2 12:G#2:2 14:G#2:2" };

    // ---------- players ----------
    /// <summary>Turns a line of eighths into notes. Capital letters are the high positions of the chord, e the open low E, C is C sharp, F is F sharp, H is G sharp.</summary>
    static string Strokes(string p, int up = 0, string flag = "")
    {
        var o = new List<string>(); for (int i = 0; i < 8; i++)
        {
            if (p[i] is '.' or '-') continue; int n = 1; while (i + n < 8 && p[i + n] == '-') n++;
            string note = p[i] switch { 'A' => "A2", 'B' => "B2", 'C' => "C#3", 'D' => "D3", 'E' => "E3", 'F' => "F#3", 'G' => "G2", 'H' => "G#2", 'e' => "E2", 'f' => "F#2", _ => throw new Exception(p) };
            o.Add($"{i * 2}:{note}:{n * 2}{flag}{(i == 0 || p[i - 1] != p[i] || n > 1 ? "!" : "")}");
        }
        string s = string.Join(' ', o); return up == 0 || s == "" ? s : Shift(s, up);
    }
    /// <summary>Buzzsaw guitars: two players, a few cents apart, the right one a hair late. Root, fifth, octave and the fifth on top; j adds the major third, d is a dead chop. sides: 1 left, 2 right, 3 both.</summary>
    static void Buzz(Track t, int bar, string p, double vel = 0.82, int sides = 3)
    {
        for (int side = 0; side < 2; side++) if ((sides & (1 << side)) != 0)
        {
            string bus = side == 0 ? "gtrL" : "gtrR"; double det = side == 0 ? 0.045 : -0.045; t.Play(bar, p, n =>
            {
                bool dead = n.Is('d'); double r = n.Midi[0]; double[] iv = { 0, 7.02, 12, 19.02, 16 }, g = { 1, 0.8, 0.7, 0.4, n.Is('j') ? 0.4 : 0 };
                for (int k = 0; k < 5; k++) if (g[k] > 0 && !(dead && k > 2)) t.Add(bus, Pnk.String(t.R, r + iv[k] + det + t.R.Gauss() * 0.012, n.Dur, n.Vel * g[k], dead), n.T + k * 0.0013);
            }, vel, 2.5, side == 0 ? 0 : 5);
        }
    }
    static void PunkAmps(Track t, double drive = 30, double bright = 5600)
    {
        foreach (var (bus, side) in new[] { ("gtrL", 0), ("gtrR", 1) })
        { var b = t.Bus(bus); var amp = new PunkAmp(drive * (side == 0 ? 1 : 0.75), bright * (side == 0 ? 1 : 0.9), side == 0 ? 1950 : 1550); Run(b[0], t.Loop, amp.P); var g = t.Bus("guitars"); for (int i = 0; i < t.N; i++) { g[side][i] += b[0][i]; g[1 - side][i] += b[0][i] * 0.16f; } }
    }
    static void PickBass(Track t, int bar, string p, double vel = 0.82, double grit = 0.6, int up = 0) => t.Play(bar, p, n => t.Add("bass", Pnk.Bass(t.R, n.Midi[0], n.Dur, n.Vel, grit), n.T), vel, 2.5, 1, up);
    /// <summary>v pulls the string up and lets it go.</summary>
    static void Shami(Track t, int bar, string p, double vel = 0.8, int up = 0, double pan = 0.25, string bus = "shami") => t.Play(bar, p, n => { foreach (double m in n.Midi) t.Add(bus, Pnk.Shamisen(t.R, m, n.Dur, n.Vel, n.Is('v') ? 1 : 0), n.T, 1, pan); }, vel, 2.5, 0, up);
    /// <summary>Tight kit. kind: 0 closed hat, 1 open hat, 2 crash, 3 ride.</summary>
    static void Garagekit(Track t, int bar, string kick, string snare, string cym, int kind = 1, double gain = 0.4)
    {
        t.Drum(bar, kick, (v, g) => Pnk.Kick(t.R, v), "kick", 1, 0, 1); t.Drum(bar, snare, (v, g) => Pnk.Snare(t.R, v, g), "drums", 0.85, 0.05, 1.5); t.Drum(bar, cym, (v, g) => Ins.Cymbal(t.R, v, kind), "drums", gain, 0.3, 1.5);
    }
    static void Count(Track t, int bar, string p = "X...X...X...X...", double g = 1) => t.Drum(bar, p, (v, x) => Pnk.Sticks(t.R, v), "sticks", g, -0.1);
    /// <summary>The gang: no words, eight throats, each somewhere near the note.</summary>
    static void Gang(Track t, int bar, string p, double vel = 0.85, int kind = 2, int voices = 8, int up = 0) => Crowd(t, bar, up == 0 ? p : Shift(p, up), kind, vel, voices);
    static void PunkEq(Track t)
    {
        t.Fx("bass", () => Biquad.HighPass(38).P); t.Fx("bass", () => Biquad.Peak(95, 0.8, 2).P); t.Fx("bass", () => Biquad.Peak(1000, 0.8, 3).P); t.Fx("drums", () => Biquad.HighShelf(5500, 2.5).P); t.Fx("guitars", () => Biquad.HighPass(120).P);
        t.Fx("crowd", () => Biquad.HighPass(190).P); t.Fx("crowd", () => x => Math.Tanh(x * 1.6)); t.Fx("shami", () => Biquad.HighPass(180).P); t.Fx("shami", () => Biquad.HighShelf(2600, 3).P);
    }
    const string Pogo = "X.....X.X.....X.", Pogo2 = "X...X.X.X.....x.", BackBeat = "....X.......X...", Eighths = "X.x.X.x.X.x.X.x.", Quarters = "X...X...X...X...", SkankK = "X...X...X...X...", SkankS = "..X...X...X...X.";
    static string RatFill(int kind) => kind switch { 0 => "....X.....X.XXXX", 1 => "....X...X.X.X.XX", _ => "X.X.X.X.XXXXXXXX" };

    /// <summary>A small broken radio: named buses are balanced, squeezed into one paper cone, and fade and drop out with the battery. Everything repeats with the loop.</summary>
    static void Radio(Track t, (string bus, double db)[] parts, (double bar, double ms)[] gaps)
    {
        var x = new float[t.N]; foreach (var (name, db) in parts) { var b = t.Bus(name); double g = Db(-20 + db - Loudness(b)); for (int i = 0; i < t.N; i++) x[i] += (float)((b[0][i] + b[1][i]) * 0.5 * g); }
        foreach (var make in new Func<Func<double, double>>[] { () => Biquad.HighPass(430, 0.8).P, () => Biquad.HighPass(330).P, () => v => Math.Tanh(v * 7) * 0.3, () => Biquad.Peak(1150, 1.6, 7).P, () => Biquad.Peak(2300, 2.5, 5).P, () => Biquad.LowPass(2900, 0.9).P, () => Biquad.LowPass(3600).P }) Run(x, true, make());
        var noise = new float[t.N]; for (int i = 0; i < noise.Length; i++) noise[i] = (float)t.R.Bi(); Run(noise, true, Biquad.BandPass(1900, 0.5).P); var radio = t.Bus("radio"); var hiss = t.Bus("static"); double grain = 0;
        for (int i = 0; i < t.N; i++)
        {
            double u = 2 * Math.PI * i / t.N, bar = i * (double)t.Bars / t.N, fade = 0.8 + 0.2 * Math.Sin(u * 3) * Math.Sin(u * 7 + 1), hole = 1;
            foreach (var (at, ms) in gaps) { double d = (bar - at) * 240 / t.Bpm * 1000; if (d > -4 && d < ms + 4) hole = Math.Min(hole, 1 - Gru.Smooth((d + 4) / 4) * Gru.Smooth((ms + 4 - d) / 4)); }
            if (t.R.NextDouble() < (4 + 30 * (1 - fade)) / SR) grain = 0.6 + t.R.NextDouble(); grain *= 0.993; double v = x[i] * fade * hole; radio[0][i] += (float)v; radio[1][i] += (float)(v * 0.72);
            double h = noise[i] * (0.1 + 0.35 * (1 - fade) + 0.8 * (1 - hole) + grain); hiss[0][i] += (float)h; hiss[1][i] += (float)(h * 0.72);
        }
    }

    // ---------- PUNK LOUNGE: the scrapyard at night, 148 BPM, 32 bars. His song on a dying radio, and somebody on a car roof picking along ----------
    static Track PunkLounge()
    {
        var t = new Track("music.punk.lounge", 148, 32, 0, true, 7501) { Scale = Amaj };
        string[] along = { "0:A3:4 8:E4:2 10:C#4:5", "4:F#4:4v 10:A4:5", "0:E4:3 4:F#4:3 8:A4:6", "0:F#4:4 4:D#4:4v 8:C#4:3 12:A3:4" };
        for (int b = 0; b < 32; b++)
        {
            int q = b % 4, s = b / 8; bool sing = s is 1 or 3; string g = sing ? RatChorus[b % 8] : RatRiff[q];
            Buzz(t, b, Strokes(g), 0.75); PickBass(t, b, sing ? RatRun[b % 8] : RatBass[q]); Garagekit(t, b, Pogo, b % 8 == 7 ? RatFill(1) : BackBeat, Eighths); if (b % 8 == 0) Crash(t, b, 0, 0.35);
            if (sing) Gang(t, b, RatSing[b % 8], 0.8, 0, 6); else if (s == 2) Gang(t, b, RatTune[q], 0.8, 0, 6); if (!sing && q == 3) Gang(t, b, "12:E4:1.5! 14:E4:1.5!", 0.8, 2, 6);
        }
        // outside the radio: a real string, close by, that knows only half of the tune
        for (int i = 0; i < 4; i++) { Shami(t, 4 + i, along[i], 0.6, 0, 0.35); Shami(t, 20 + i, along[i], 0.62, i % 2 == 0 ? 12 : 0, 0.35); }
        Shami(t, 13, "8:E4:2 10:F#4:2 12:A4:4", 0.5, 0, 0.35); Shami(t, 15, "0:E4:3 4:E4:3 8:B4:7v", 0.55, 0, 0.35); Shami(t, 29, "8:E4:2 10:C#4:2 12:B3:4", 0.5, 0, 0.35); Shami(t, 31, "0:B3:6 8:E4:7v", 0.5, 0, 0.35);
        PunkAmps(t, 24, 5000); PunkEq(t); Radio(t, new[] { ("guitars", 0.0), ("bass", -2), ("kick", -5), ("drums", -4), ("crowd", -3) }, new[] { (6.6, 90.0), (6.78, 60), (14.3, 160), (19.5, 70), (25.4, 110), (25.6, 60), (25.72, 220) });
        t.Mix("radio", -1, 0.22); t.Mix("static", -21, 0.1); t.Mix("shami", -4.5, 0.4); t.Finish(-18, 0.82, 0.5, glue: 1.6); return t;
    }

    // ---------- PUNK DUEL (act 1): 176 BPM, 41 bars: one bar of sticks and forty of trouble ----------
    static Track PunkDuel()
    {
        var t = new Track("music.punk.duel", 176, 41, 0, true, 7502) { Scale = Amaj };
        Count(t, 0); Garagekit(t, 0, NoHat, "..............XX", NoHat); t.Drum(0, "............x.x.", (v, g) => Ins.Cymbal(t.R, v, 1), "drums", 0.35, 0.3); PickBass(t, 0, "8:E2:2 10:E2:2 12:G#2:2 14:G#2:2", 0.7);
        void Riff(int b, int q, int sides, string cym, int kind, double g, int fill = -1)
        { Buzz(t, b, Strokes(RatRiff[q]), 0.85, sides); PickBass(t, b, RatBass[q]); bool stop = q == 3; Garagekit(t, b, stop ? "X...X...X......." : q == 1 ? Pogo2 : Pogo, stop ? (fill >= 0 ? RatFill(1) : "............X.X.") : BackBeat, stop ? "X...X...X......." : cym, stop ? 2 : kind, stop ? 0.22 : g); }
        void Chorus(int at, bool big)
        {
            for (int i = 0; i < 8; i++) { int b = at + i; Buzz(t, b, Strokes(RatChorus[i], 0, "j"), 0.85); PickBass(t, b, RatRun[i]); Garagekit(t, b, i == 7 ? "X...X...X.X.X.X." : Pogo2, i == 7 ? RatFill(big ? 2 : 1) : BackBeat, i == 7 ? "X...X..........." : Eighths, i == 7 ? 2 : 1, i == 7 ? 0.25 : 0.46); Gang(t, b, RatSing[i], 0.85, i % 4 == 3 ? 1 : 0, big ? 11 : 8); if (i % 4 == 0) Crash(t, b, 0, 0.42); else if (i % 2 == 0) Crash(t, b, 0, 0.25); }
            if (big) for (int i = 0; i < 8; i++) Shami(t, at + i, RatSing[i], 0.8, 12);
        }
        for (int i = 0; i < 8; i++) { int b = 1 + i, q = i % 4; Riff(b, q, i < 4 ? 1 : 3, Eighths, 0, 0.45, i == 7 ? 1 : -1); if (q == 3) Gang(t, b, i == 3 ? "12:E4:1.5!" : "12:E4:1.5! 14:E4:1.5!"); }
        // the tune: strings of a shamisen over the riff, the gang takes the ends
        for (int i = 0; i < 8; i++) { int b = 9 + i, q = i % 4; Riff(b, q, 3, Eighths, i < 4 ? 0 : 1, i < 4 ? 0.45 : 0.4, i == 7 ? 1 : -1); Shami(t, b, RatTune[q], 0.85, 12); if (i >= 4) Shami(t, b, RatTune[q], 0.7, 0, -0.2); if (q == 1) Gang(t, b, "14:E4:1.5!"); if (q == 3) Gang(t, b, "12:E4:1.5! 14:E4:1.5!"); }
        Chorus(17, false);
        // everybody stops except the bass, who has the tune anyway
        for (int i = 0; i < 4; i++) { int b = 25 + i; PickBass(t, b, RatTune[i], 0.95, 0.9, -12); Garagekit(t, b, i == 3 ? "X...X...X.X.X.X." : "X.......X.......", i == 3 ? RatFill(2) : i >= 1 ? BackBeat : NoHat, i >= 2 ? Quarters : "x...x...x...x...", 0, 0.45); TomFill(t, b, i < 3 ? "4...4.4.4...4.4." : "4...4...3.3.2.1.", 0.55); if (i is 1 or 3) Gang(t, b, i == 1 ? "12:E4:1.5! 14:E4:1.5!" : "0:E4:1.5! 4:E4:1.5! 8:E4:1.5! 12:B4:3!"); if (i == 2) Buzz(t, b, Strokes("A......."), 0.8); if (i == 3) Buzz(t, b, Strokes("D-B-EEEE"), 0.85); }
        for (int i = 0; i < 4; i++) { int b = 29 + i; Riff(b, i, 3, Eighths, 1, 0.46, i); Shami(t, b, i == 3 ? "8:A4:1! 9:B4:1 10:C#5:1 11:E5:1 12:F#5:1! 13:E5:1 14:C#5:1 15:E5:1" : i == 1 ? "10:F#5:1! 11:F#5:1 12:A5:3v" : "0:A4:1! 1:A4:1 2:E5:2 6:E5:1! 7:E5:1 8:F#5:2 12:B4:1! 13:B4:1 14:D#5:2", 0.85); if (i == 3) Gang(t, b, "12:E4:1.5! 14:E4:1.5!"); }
        Chorus(33, true); foreach (int b in new[] { 1, 5, 9, 13, 29 }) Crash(t, b, 0, 0.4);
        PunkAmps(t); PunkEq(t); t.Mix("kick", -7, 0.03); t.Mix("drums", -3, 0.1); t.Mix("bass", -5.5, 0.01); t.Mix("guitars", -1.5, 0.05); t.Mix("shami", -7.5, 0.15); t.Mix("crowd", -7, 0.22); t.Mix("sticks", -12, 0.2);
        t.Finish(-15, 0.68, 0.45, glue: 2.3); return t;
    }

    // ---------- PUNK BINS (act 2): lights out, 176 BPM, 32 bars. The riff on tiptoe: the bass leaves holes, the floor tom looks into them ----------
    static Track PunkBins()
    {
        var t = new Track("music.punk.bins", 176, 32, 0, true, 7503) { Scale = Amaj + " C G" };
        string[] sneak = { "0:A1:1! 2:A1:1 6:A1:1 8:C2:1 10:C#2:2! 14:B1:1", "0:B1:1! 6:D2:1! 8:D2:1", "0:A1:1! 2:A1:1 6:A1:1 8:C2:1 10:C#2:2! 14:E2:1", "0:D2:2! 4:B1:2! 8:A1:3!" };
        string[] walk = { "0:A1:2! 2:A1:1 4:E2:1 6:A1:2 8:G2:1 10:F#2:2! 12:E2:1 14:B1:2", "0:B1:2! 4:F#2:1 6:D2:2! 8:D2:1 10:C#2:1 12:C2:1", "0:A1:2! 2:A1:1 4:E2:1 6:A1:2 8:G2:1 10:A2:2! 12:F#2:1 14:B1:2", "0:D2:3! 4:B1:3! 8:A1:4!" };
        for (int b = 0; b < 32; b++)
        {
            int q = b % 4, s = b / 8; bool hush = s == 2, last = b >= 28; PickBass(t, b, s is 0 or 2 ? sneak[q] : walk[q], hush ? 0.7 : 0.88, 0.35);
            string tom = q switch { 0 => "4.....4.........", 1 => "4.........4.3...", 2 => "4.....4......4..", _ => "............3.4." }; if (!hush || q == 3) TomFill(t, b, s == 3 ? q == 3 ? "4...4...4...3.4." : "4...4.4.4...4.4." : tom, 0.8);
            Garagekit(t, b, q == 3 ? "X...X...X......." : s == 0 ? "X..............." : "X.....X.........", last ? q == 3 ? "X...X...X.X.XXXX" : "....x.......x..." : s == 0 ? NoHat : q == 3 ? "..............g." : "............g...", s == 0 ? "....o.......o..." : hush ? "o.......o......." : "x...x.o.x...x.o.", 0, 0.4);
            t.Drum(b, q == 1 ? "..........X...X." : hush ? "....x.....x....." : "....x...........", (v, g) => Ins.Block(q % 2 == 0 ? 1050 : 820, v, 0.012), "rim", 0.8, -0.5);
            if (s is 1 or 3) Buzz(t, b, new[] { "4:A2:1d 12:A2:1d", "6:D3:1d 14:D3:1d", "4:A2:1d 12:A2:1d 14:A2:1d", "0:D3:2! 4:B2:2!" }[q], 0.8, q % 2 == 0 ? 1 : 2);
        }
        // a hand on the strings, now left, now right; the tune in crumbs
        string[] crumb = { "10:C#5:1 11:C5:1 12:B4:2", "10:A4:1! 14:A4:1!", "2:E5:1 4:F#5:1 10:G5:1 11:F#5:1 12:E5:2v", "10:A4:1! 12:C5:1 13:C#5:2" };
        for (int b = 4; b < 32; b++) if (b < 8 || b >= 12) { if (b / 8 == 1 && b % 2 == 0) continue; Shami(t, b, crumb[b % 4], b / 8 == 2 ? 0.85 : 0.7, 0, b % 2 == 0 ? -0.65 : 0.65); }
        for (int i = 0; i < 4; i++) { Buzz(t, 28 + i, Strokes(RatRiff[i]), 0.42 + 0.13 * i, i < 2 ? 1 : 3); if (i == 3) Gang(t, 31, "12:E4:1.5! 14:E4:1.5!", 0.9); } Gang(t, 15, "12:E4:1.5!", 0.6, 2, 3); Gang(t, 23, "14:E4:1.5!", 0.55, 2, 2);
        PunkAmps(t, 26, 5200); PunkEq(t); t.Fx("bass", () => Biquad.Peak(80, 0.7, -5).P); t.Fx("bass", () => Biquad.Peak(1300, 0.7, 5).P); t.Fx("drums", () => Biquad.Peak(85, 0.9, -4).P); Echo(t, "rim", t.Step16 * 3, 0.4, 3); Echo(t, "shami", t.Step16 * 3, 0.25, 2); Hush(t, 16, 23.9, -2, "drums", "kick");
        t.Mix("bass", -1, 0.04); t.Mix("kick", -9, 0.08); t.Mix("drums", -3.5, 0.25); t.Mix("rim", -13, 0.4); t.Mix("guitars", -9, 0.15); t.Mix("shami", -7, 0.3); t.Mix("crowd", -13, 0.5);
        t.Finish(-15, 0.82, 0.4, glue: 1.8); return t;
    }

    // ---------- PUNK SEWER (act 3): 176 BPM, 40 bars. The riff in the minor, under water: a high echoing bass leads, guitars are only light on the walls ----------
    static Track PunkSewer()
    {
        var t = new Track("music.punk.sewer", 176, 40, 0, true, 7504) { Scale = Adark };
        string[] lead = { "0:A2:2! 2:A2:2 4:C3:2 6:A2:2 8:E3:4! 12:B2:2! 14:B2:2", "0:B2:2 2:F#3:2 4:B2:2 6:D3:2! 8:D3:2 10:A3:4! 14:G3:2", "0:A2:2! 2:A2:2 4:C3:2 6:A2:2 8:G3:4! 12:B2:2! 14:B2:2", "0:D3:4! 4:B2:4! 8:A2:2 10:G2:2 12:E2:4" };
        string[] deep = { "0:A1:2! 2:A1:2 4:A1:2 6:A1:2 8:A1:2 10:A1:2 12:G1:2! 14:G1:2", "0:G1:2! 2:G1:2 4:G1:2 6:D2:2! 8:D2:2 10:D2:2 12:D2:2 14:C2:2", "0:A1:2! 2:A1:2 4:A1:2 6:A1:2 8:C2:2 10:C2:2 12:E2:2! 14:E2:2", "0:D2:4! 4:B1:4! 8:A1:6!" };
        string[] shard = { "0:E4+A4:3! 6:E4+C5:2", "6:D4+A4:4!", "0:E4+A4:3! 8:G4+B4:4", "0:D4+F#4:3! 8:E4+A4:6" }, sing = { "0:E5:6!v 8:C5:6", "0:B4:4! 4:D5:8v", "0:E5:6! 8:G5:6v", "0:F#5:4! 4:D5:4 8:A4:6v" };
        for (int b = 0; b < 40; b++)
        {
            int q = b % 4, s = b / 8; bool wade = s == 0, still = s == 3; if (!still || b >= 28) t.Play(b, lead[q], n => t.Add("lead", Pnk.Bass(t.R, n.Midi[0], n.Dur, n.Vel, 0.25), n.T, 1, 0), 0.8, 3); if (!wade && !still) PickBass(t, b, deep[q], 0.75, 0.3); else if (still) PickBass(t, b, new[] { "0:A1:14!", "0:G1:6! 6:D2:9!", "0:A1:14!", "0:D2:4! 4:B1:4! 8:A1:7!" }[q], 0.8, 0.3);
            // a drummer who only has toms, a kick and one splashing cymbal
            Garagekit(t, b, still ? "X..............." : "X...X...X...X...", still && b < 28 ? NoHat : b % 8 == 7 ? "....X...X.X.XXXX" : wade ? "............x..." : "....X.......X...", still ? NoHat : wade ? "x.o.x.o.x.o.x.o." : "x.xxx.xxx.xxx.xx", 0, 0.3); if (!still) TomFill(t, b, q == 3 ? "4..4..3...3.2.1." : "4..4..3...4..3..", 0.5); else TomFill(t, b, q == 3 ? "4.......4...3.4." : "4...........4...", 0.8);
            if (s is 1 or 2 or 4) t.Play(b, shard[q], n => { foreach (double m in n.Midi) for (int side = -1; side <= 1; side += 2) t.Add("glass", Gru.Clean(t.R, m + side * 0.05, n.Dur, n.Vel), n.T, 1, side * 0.75); }, 0.7, 3); if (s is 2 or 4) Shami(t, b, sing[q], 0.8, 0, q % 2 == 0 ? -0.3 : 0.3); if (s == 4) { Buzz(t, b, Strokes(new[] { "A-----G-", "G--D----", "A---D-E-", "D-B-A---" }[q]), 0.7); Gang(t, b, new[] { "0:E4:10!", "6:D4:9!", "0:E4:7! 8:G4:6!", "0:F#4:4! 8:E4:7!" }[q], 0.6, 0, 9); }
        }
        // drops: always the same four notes, never where you expect them
        string[] note = { "E6", "A5", "G6", "D6", "B5", "E6", "C6" }; double[] at = { 0.6, 1.35, 2.7, 3.45 }; for (int b = 0, k = 0; b < 40; b += 4) foreach (double x in at) { int st = (int)((x + (k % 3) * 0.125) * 16); t.Add("drip", Pnk.Drip(Track.Midi(note[k % 7]), 0.6 + 0.4 * t.R.NextDouble()), t.T(b, st), b / 8 == 3 ? 1.5 : 1, k % 2 == 0 ? -0.6 : 0.6); k++; }
        foreach (int b in new[] { 8, 16, 32 }) Crash(t, b, 0, 0.35); Crash(t, 24, 0, 0.25);
        PunkAmps(t, 24, 4200); PunkEq(t); double dot = t.Step16 * 6; t.Fx("lead", () => Biquad.HighPass(90).P); t.Fx("lead", () => Biquad.Peak(1100, 0.8, 4).P); Pedal(t, "lead", 0.6, 1.8, 0.8); Echo(t, "lead", dot, 0.36, 3); Pedal(t, "glass", 0.5, 2.4, 0.9); Echo(t, "glass", dot, 0.45, 4); Echo(t, "drip", dot, 0.6, 6); Echo(t, "shami", dot, 0.38, 3); t.Fx("glass", () => Biquad.HighPass(260).P); t.Fx("glass", () => Biquad.HighShelf(2200, 6).P);
        t.Mix("lead", -2, 0.25); t.Mix("bass", -5.5, 0.04); t.Mix("kick", -7, 0.08); t.Mix("drums", -5, 0.32); t.Mix("glass", -7.5, 0.5); t.Mix("shami", -7, 0.45); t.Mix("guitars", -8, 0.3); t.Mix("crowd", -12, 0.7); t.Mix("drip", -13, 0.7);
        t.Finish(-15, 0.87, 0.35, glue: 1.9); return t;
    }

    // ---------- PUNK PIT (act 4): the concert, 184 BPM, 36 bars of hardcore ----------
    static Track PunkPit()
    {
        var t = new Track("music.punk.pit", 184, 36, 0, true, 7505) { Scale = Amaj };
        void Stomps(int b, bool up) { t.Drum(b, up ? "X...X...X...X..." : "X.......X.......", (v, g) => Ins.Tom(t.R, 78, v, 0.17, 0.6), "drums", 0.75, 0, 4); for (int side = -1; side <= 1; side += 2) { int d = side; t.Drum(b, "....X.......X...", (v, g) => Syn.Clap(t.R, v), "crowd", 0.8, d * 0.8, 6, 4); } }
        void Skank(int b, string g, string bass, bool fill) { Buzz(t, b, Strokes(g), 0.88); PickBass(t, b, bass, 0.85, 0.7); Garagekit(t, b, fill ? "X...X...X.X.X.X." : SkankK, fill ? RatFill(2) : SkankS, Quarters, 1, 0.45); }
        // the crowd owns the riff before the band does
        for (int i = 0; i < 4; i++) { Stomps(i, i >= 2); Gang(t, i, new[] { "0:A3:1.5! 4:A3:1.5! 8:A3:1.5! 12:B3:3!", "0:B3:2! 6:D4:7!", "0:A3:1.5! 4:A3:1.5! 8:A3:1.5! 12:B3:3!", "0:D4:3! 4:B3:3! 8:A3:3! 12:E4:1.5! 14:E4:1.5!" }[i], 0.95, 2, 12); Garagekit(t, i, "X...X...X...X...", i == 3 ? "........X.X.XXXX" : NoHat, NoHat); PickBass(t, i, i == 3 ? "0:D2:4! 4:B1:4! 8:A1:4! 12:E2:2 14:E2:2" : "0:A1:2! 8:A1:2!", 0.8); if (i == 3) Buzz(t, i, Strokes("D-B-A-EE"), 0.85); }
        for (int i = 0; i < 8; i++) { int b = 4 + i, q = i % 4; Skank(b, q == 3 ? "DDBBAAA." : RatRiff[q], q == 3 ? "0:D2:2! 2:D2:2 4:B1:2! 6:B1:2 8:A1:2! 10:A1:2 12:A1:2" : RatBass[q], i == 7); Gang(t, b, q == 3 ? "14:E4:1.5!" : q == 1 ? "14:E4:1.5!" : "12:E4:2!"); if (i >= 4) Shami(t, b, new[] { "0:A4:1! 1:A4:1 2:A4:1 4:E5:1! 5:E5:1 6:E5:1 8:F#5:2! 10:E5:2 12:B4:2! 14:D#5:2", "0:F#5:1! 1:F#5:1 2:D#5:2 6:D5:1! 7:D5:1 8:F#5:2 10:A5:4v", "0:A4:1! 1:A4:1 2:A4:1 4:E5:1! 5:E5:1 6:E5:1 8:A5:2! 10:F#5:2 12:B4:2! 14:D#5:2", "0:F#5:2! 2:D5:2 4:D#5:2! 6:B4:2 8:A4:4!v" }[q], 0.8); }
        for (int i = 0; i < 8; i++) { int b = 12 + i; Buzz(t, b, Strokes(RatChorus[i], 0, "j"), 0.88); PickBass(t, b, RatRun[i], 0.85, 0.7); Garagekit(t, b, i == 7 ? "X...X...X.X.X.X." : Pogo2, i == 7 ? RatFill(1) : BackBeat, i == 7 ? "X...X..........." : Quarters, i % 2 == 0 ? 2 : 1, i % 2 == 0 ? 0.26 : 0.5); Gang(t, b, RatSing[i], 0.95, i % 4 == 3 ? 1 : 0, 13); }
        // the floor opens: half the speed, twice the weight
        for (int i = 0; i < 6; i++) { int b = 20 + i; string g = new[] { "A--A-.B-", "B--D----", "A--A-.B-", "D-B-A-..", "e--e-.f-", "A-B-D-E-" }[i]; Buzz(t, b, Strokes(g), 0.9); PickBass(t, b, BassOf(Strokes(g)).Replace("E1", "E2").Replace("F#1", "F#2"), 0.9, 0.8); Garagekit(t, b, i == 5 ? "X...X...X...X..." : "X.....X...X.....", i == 5 ? "X.X.X.X.XXXXXXXX" : "........X.......", Quarters, 2, 0.2); Gang(t, b, i == 5 ? "0:A3:3! 4:B3:3! 8:D4:3! 12:E4:3!" : i % 2 == 0 ? "8:E4:2!" : "8:E4:2! 12:E4:2!", 0.95, 2, 12); TomFill(t, b, i == 5 ? "................" : "4.....4.......3.", 0.6); }
        for (int i = 0; i < 8; i++) { int b = 26 + i, q = i % 4; Skank(b, q == 3 ? "DDBBAAA." : RatRiff[q], q == 3 ? "0:D2:2! 2:D2:2 4:B1:2! 6:B1:2 8:A1:2! 10:A1:2 12:A1:2" : RatBass[q], false); Gang(t, b, RatTune[q], 0.95, 0, 12); if (i >= 4) Shami(t, b, RatTune[q], 0.85, 12); }
        for (int i = 0; i < 2; i++) { int b = 34 + i; Buzz(t, b, Strokes(i == 0 ? "D-B-D-B-" : "E-E-E..."), 0.9); PickBass(t, b, i == 0 ? "0:D2:4! 4:B1:4! 8:D2:4! 12:B1:4!" : "0:E2:4! 4:E2:4! 8:E2:2!", 0.9, 0.8); Garagekit(t, b, "X...X...X......." , i == 0 ? "..X...X...X...X." : "..X...X.........", "X...X...X.......", 2, 0.25); Gang(t, b, i == 0 ? "2:E4:1.5! 6:E4:1.5! 10:E4:1.5! 14:E4:1.5!" : "2:E4:1.5! 6:E4:1.5! 10:B4:5!", 0.95, 2, 12); if (i == 1) Count(t, b, "........X...X..."); }
        foreach (int b in new[] { 4, 8, 12, 16, 20, 26, 30 }) Crash(t, b, 0, 0.45); foreach (int b in new[] { 6, 10, 28, 32 }) Crash(t, b, 0, 0.26);
        PunkAmps(t, 34, 5700); PunkEq(t); t.Mix("kick", -6.5, 0.05); t.Mix("drums", -3, 0.18); t.Mix("bass", -6, 0.01); t.Mix("guitars", -1.5, 0.1); t.Mix("shami", -8, 0.2); t.Mix("crowd", -4.5, 0.35); t.Mix("sticks", -14, 0.3);
        t.Finish(-15, 0.82, 0.4, glue: 2.3); return t;
    }

    // ---------- PUNK RIOT (act 5): 196 BPM, 48 bars. Everything, faster still, and a shamisen that will not let the guitar have the last word ----------
    static Track PunkRiot()
    {
        var t = new Track("music.punk.riot", 196, 48, 0, true, 7506) { Scale = Amaj };
        // sixteenths on two strings: the skin of the shamisen does the drumming
        string[] saw = { "0:A4:1! 1:A4:1 2:E5:1 3:A4:1 4:A4:1! 5:F#5:1 6:A4:1 7:A4:1 8:E5:1! 9:A4:1 10:C#5:1! 11:A4:1 12:B4:1! 13:B4:1 14:D#5:1! 15:B4:1", "0:F#5:1! 1:B4:1 2:D#5:1 3:B4:1 4:F#5:1! 5:B4:1 6:D5:1! 7:D5:1 8:F#5:1! 9:D5:1 10:A5:2!v 12:F#5:1! 13:D5:1", "0:A4:1! 1:A4:1 2:E5:1 3:A4:1 4:A4:1! 5:F#5:1 6:A4:1 7:A4:1 8:A5:1! 9:E5:1 10:B5:1! 11:E5:1 12:B4:1! 13:B4:1 14:F#5:1! 15:B4:1", "0:F#5:1! 1:D5:1 2:A5:1 3:D5:1 4:D#5:1! 5:B4:1 6:F#5:1 7:B4:1 8:A4:1! 9:C#5:1 10:E5:1! 11:A5:3v" };
        string lick = "0:A4:2! 2:C#5:1 3:E5:1 4:F#5:2! 6:E5:1 7:C#5:1 8:E5:4!v 12:D#5:2 14:B4:2";
        void Storm(int b, string g, string bass, bool skank, int fill, int up = 0, bool major = false) { Buzz(t, b, Strokes(g, up, major ? "j" : ""), 0.9); PickBass(t, b, bass, 0.88, 0.75, up); Garagekit(t, b, fill >= 0 ? "X...X...X.X.X.X." : skank ? SkankK : Pogo2, fill >= 0 ? RatFill(fill) : skank ? SkankS : BackBeat, skank ? Quarters : Eighths, 1, 0.46); }
        string end = "0:D2:2! 2:D2:2 4:B1:2! 6:B1:2 8:A1:2! 10:A1:2 12:A1:2";
        for (int i = 0; i < 8; i++) { int b = i, q = i % 4; Storm(b, q == 3 ? "DDBBAAA." : RatRiff[q], q == 3 ? end : RatBass[q], true, i == 7 ? 1 : -1); if (i >= 4) Shami(t, b, saw[q], 0.85); else if (q == 3) Shami(t, b, "8:A4:1! 9:C#5:1 10:E5:1 11:F#5:1 12:A5:3!v", 0.85); Gang(t, b, q == 3 ? "14:E4:1.5!" : q == 1 ? "14:E4:1.5!" : "12:E4:2!", 0.9); }
        // the argument: guitar one bar, shamisen the next, and neither listens
        for (int i = 0; i < 8; i++) { int b = 8 + i, q = i % 4; bool guitar = i % 2 == 0; Storm(b, guitar ? RatRiff[0] : q == 3 ? "DDBBAAA." : "B..D...." , guitar ? RatBass[0] : q == 3 ? end : RatBass[1], false, i == 7 ? 2 : -1); if (guitar) Lead(t, b, i % 4 == 0 ? lick : "0:A5:2! 2:F#5:1 3:E5:1 4:A5:2! 6:F#5:1 7:E5:1 8:C#5:2! 10:E5:2 12:F#5:2! 14:D#5:2", 0.85); else Shami(t, b, saw[q], 1); if (i == 7) Lead(t, b, "8:E5:2! 10:E5:2! 12:A5:3!v", 0.85); }
        void Sing(int at, int up, bool top) { t.Scale = up == 0 ? Amaj : "B C# D# E F F# G# A#"; for (int i = 0; i < 8; i++) { int b = at + i; Storm(b, RatChorus[i], RatRun[i], false, i == 7 ? (top ? 2 : 1) : -1, up, true); Gang(t, b, RatSing[i], 0.95, i % 4 == 3 ? 1 : 0, 13, up); Shami(t, b, RatSing[i], 0.9, 12 + up); if (i % 2 == 0) Crash(t, b, 0, i % 4 == 0 ? 0.45 : 0.28); if (top) Shami(t, b, Shift(new[] { "0:D5:1! 1:D5:1 2:A4:1 3:D5:1 4:F#5:1! 5:D5:1 6:A4:1 7:D5:1 8:D5:1! 9:D5:1 10:A4:1 11:D5:1 12:F#5:1! 13:D5:1 14:A4:1 15:D5:1", "0:C#5:1! 1:C#5:1 2:A4:1 3:C#5:1 4:E5:1! 5:C#5:1 6:A4:1 7:C#5:1 8:C#5:1! 9:C#5:1 10:A4:1 11:C#5:1 12:E5:1! 13:C#5:1 14:A4:1 15:C#5:1", "0:B4:1! 1:B4:1 2:G#4:1 3:B4:1 4:E5:1! 5:B4:1 6:G#4:1 7:B4:1 8:B4:1! 9:B4:1 10:G#4:1 11:B4:1 12:E5:1! 13:B4:1 14:G#4:1 15:B4:1", "0:B4:1! 1:B4:1 2:F#4:1 3:B4:1 4:D#5:1! 5:B4:1 6:F#4:1 7:B4:1 8:B4:1! 9:B4:1 10:F#4:1 11:B4:1 12:D#5:1! 13:B4:1 14:F#4:1 15:B4:1" }[i % 4], up), i is 6 or 7 ? 0 : 0.55, 0, -0.45); } t.Scale = Amaj; }
        Sing(16, 0, false);
        // the billboard comes down: hits, holes, and one string left standing
        for (int i = 0; i < 4; i++) { int b = 24 + i; string g = new[] { "A..A..B.", "B..D....", "A..A..B.", "D-B-A..." }[i]; Buzz(t, b, Strokes(g), 0.95); PickBass(t, b, BassOf(Strokes(g)), 0.95, 0.9); Garagekit(t, b, i == 3 ? "X...X...X......." : i == 1 ? "X.....X........." : "X.....X.....X...", i == 3 ? "............X.XX" : i == 1 ? "........X..X.X.X" : "...............X", i == 1 ? "X.....X........." : i == 3 ? "X...X...X......." : "X.....X.....X...", 2, 0.3); Shami(t, b, new[] { "2:E5:1 3:E5:1 4:F#5:1! 8:E5:1! 9:C#5:1 10:A4:1", "2:D#5:1 3:F#5:1 8:F#5:1! 9:A5:1 10:F#5:1 11:D5:1 12:F#5:1! 13:A5:1 14:F#5:1 15:D5:1", "2:E5:1 3:E5:1 4:F#5:1! 8:A5:1! 9:F#5:1 10:E5:1", "10:A4:1! 11:B4:1 12:C#5:1! 13:E5:1 14:F#5:1! 15:G#5:1" }[i], 1); Gang(t, b, i == 3 ? "0:F#4:2! 4:F#4:2! 8:E4:3!" : i == 1 ? "0:E4:2! 6:E4:4!" : "0:E4:2! 6:E4:2! 12:E4:2!", 0.95, 2, 12); }
        for (int i = 0; i < 4; i++) { int b = 28 + i; string g = new[] { "eeeeeeee", "ffffffff", "AAAAAAAA", "B-B-F-F-" }[i]; Buzz(t, b, Strokes(g), 0.7 + 0.08 * i, i == 0 ? 1 : 3); PickBass(t, b, new[] { "0:E2:2! 2:E2:2 4:E2:2 6:E2:2 8:E2:2 10:E2:2 12:E2:2 14:E2:2", "0:F#2:2! 2:F#2:2 4:F#2:2 6:F#2:2 8:F#2:2 10:F#2:2 12:F#2:2 14:F#2:2", "0:A2:2! 2:A2:2 4:A2:2 6:A2:2 8:A2:2 10:A2:2 12:A2:2 14:A2:2", "0:B1:4! 4:B1:4! 8:F#2:4! 12:F#2:4!" }[i], 0.85, 0.7); Garagekit(t, b, Quarters, i == 3 ? RatFill(2) : i == 2 ? "X.X.X.X.X.X.X.X." : "X...X...X...X...", Quarters, 0, 0.45); TomFill(t, b, i == 3 ? "................" : "4.4.4.4.4.4.4.4.", 0.45); Shami(t, b, string.Join(' ', Enumerable.Range(0, 16).Select(s => $"{s}:{new[] { new[] { "E4", "B4" }, new[] { "F#4", "C#5" }, new[] { "A4", "E5" }, new[] { "B4", "F#5" } }[i][s % 4 == 0 ? 1 : 0]}:1{(s % 4 == 0 ? "!" : "")}")), 0.7 + 0.08 * i); if (i >= 2) Gang(t, b, i == 2 ? "0:A3:14!" : "0:B3:7! 8:F#4:7!", 0.8, 1, 12); }
        Sing(32, 2, true);
        for (int i = 0; i < 8; i++) { int b = 40 + i, q = i % 4; Storm(b, i == 7 ? "D-B-E-E-" : q == 3 ? "DDBBAAA." : RatRiff[q], i == 7 ? "0:D2:4! 4:B1:4! 8:E2:4! 12:E2:4!" : q == 3 ? end : RatBass[q], true, i == 7 ? 2 : -1); Gang(t, b, i == 7 ? "0:F#4:3! 4:D#4:3! 8:E4:7!" : RatTune[q], 0.95, i == 7 ? 1 : 0, 13); Shami(t, b, i == 7 ? "0:F#5:4! 4:D#5:4! 8:E5:1! 9:F#5:1 10:G#5:1 11:B5:1 12:G#5:1! 13:F#5:1 14:E5:1 15:B4:1" : i >= 4 ? RatTune[q] : saw[q], 0.95, i >= 4 && i < 7 ? 12 : 0); if (i >= 4 && i < 7) Shami(t, b, saw[q], 0.6, 0, -0.45); }
        foreach (int b in new[] { 0, 4, 8, 12, 40, 44 }) Crash(t, b, 0, 0.45); foreach (int b in new[] { 2, 6, 10, 14, 28, 30, 42, 46 }) Crash(t, b, 0, 0.27);
        PunkAmps(t, 34, 5800); AmpLead(t, "lead", 24, -0.35, 60000.0 / 196 * 0.75, 0.2); PunkEq(t); t.Mix("kick", -7, 0.03); t.Mix("drums", -3, 0.13); t.Mix("bass", -6.5, 0.01); t.Mix("guitars", -1.5, 0.06); t.Mix("shami", -5, 0.14); t.Mix("lead", -6, 0.12); t.Mix("crowd", -6, 0.28);
        t.Finish(-15, 0.75, 0.4, glue: 2.4); return t;
    }
}

using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Music for the later acts of the Metal Goat fight: the chase, the concert and the burning encore.</summary>
public static partial class Songs
{
    static void GritBass(Track t, int bar, string p) => Finger(t, bar, BassOf(p), 0.8, 0.8);
    /// <summary>The audience: many loose voices across the stereo field, a third of them an octave lower.</summary>
    static void Crowd(Track t, int bar, string p, int kind, double vel = 0.8, int voices = 8) => t.Play(bar, p, n =>
    {
        for (int i = 0; i < voices; i++)
            t.Add("crowd", Ins.Shout(t.R, n.Midi[0] + t.R.Gauss() * 0.13 - (i % 3 == 2 ? 12 : 0), n.Dur, n.Vel, kind), n.T + t.R.NextDouble() * (kind == 2 ? 0.022 : 0.035), 0.4, -0.95 + 1.9 * i / (voices - 1.0));
    }, vel, 5);
    /// <summary>Moves every note of a pattern by semitones, for key changes.</summary>
    static string Shift(string p, int semis) => string.Join(' ', p.Split(' ').Select(x =>
    {
        string[] names = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" }; var q = x.Split(':'); int m = Track.Midi(q[1]) + semis; q[1] = names[m % 12] + (m / 12 - 1); return string.Join(':', q);
    }));
    static void Beat(Track t, int bar, string pattern, int kind, double gain, double pan = 0.35) => t.Drum(bar, pattern, (v, g) => Ins.Cymbal(t.R, v, kind), "drums", gain, pan);
    static string Run16(string[] notes, Func<int, int> index) => string.Join(' ', Enumerable.Range(0, 16).Select(s => $"{s}:{notes[Math.Clamp(index(s), 0, notes.Length - 1)]}:1{(s % 4 == 0 ? "!" : "")}"));
    const string NoHat = "................", TwoFour = "....X.......X...", Double16 = "XoxoXoxoXoxoXoxo", FillSnare = "....X...X.X.XXXX";

    // ---------- METAL CHASE: 190 BPM gallop, 24 bars ----------
    static Track Chase()
    {
        var t = new Track("music.metal.chase", 190, 24, 0, true, 7061) { Scale = Phryg };
        // one gallop cell is a long mute and two short ones; accents break out of it at the end of the bar
        static string Gallop(string root, string tail) => $"0:{root}:2! 2:{root}:1m 3:{root}:1m 4:{root}:2m 6:{root}:1m 7:{root}:1m 8:{root}:2m 10:{root}:1m 11:{root}:1m {tail}";
        string[] a = { Gallop("E2", "12:F2:2! 14:E2:1m 15:E2:1m"), Gallop("E2", "12:G2:2! 14:F2:2!"), Gallop("E2", "12:F2:2! 14:E2:1m 15:E2:1m"), Gallop("E2", "12:C3:2! 14:B2:2!") };
        string[] roots = { "A2", "A2", "C3", "C3", "D3", "D3", "B2", "B2" };
        const string kick = "X.xxX.xxX.xxX.xx";
        for (int b = 0; b < 8; b++)
        {
            bool fill = b == 7; Rhythm(t, b, a[b % 4]); GritBass(t, b, a[b % 4]);
            Kit(t, b, kick, fill ? FillSnare : TwoFour, b < 4 ? "x.x.x.x.x.x.x.x." : NoHat, null, true, 0.4); if (b >= 4) Beat(t, b, "X.x.X.x.X.x.X.x.", 3, 0.42);
        }
        // a two-note alarm that keeps climbing
        string[] alarm = { "0:E5:3! 3:F5:3 6:E5:2 8:B4:6v", "0:E5:3! 3:F5:3 6:G5:2 8:F5:6v", "0:G5:3! 3:A5:3 6:G5:2 8:E5:6v", "0:C6:4!v 4:B5:4 8:G5:2 10:F5:2 12:D5:2 14:B4:2" };
        for (int i = 0; i < 4; i++) { Lead(t, 4 + i, alarm[i], 0.85); Lead(t, 4 + i, Shift(alarm[i], -12), 0.7, "harm"); }
        // snare on every off-beat: the ground is falling away
        string[] mel = { "0:C5:3! 3:E5:3 6:A5:6v 12:G5:2 14:E5:2", "0:F5:3! 3:E5:3 6:C5:4 10:A4:2 12:B4:2 14:C5:2", "0:E5:3! 3:G5:3 6:C6:6v 12:B5:2 14:G5:2", "0:A5:3! 3:G5:3 6:E5:4 10:C5:2 12:D5:2 14:E5:2",
            "0:F#5:3! 3:A5:3 6:D6:6v 12:C6:2 14:A5:2", "0:B5:3! 3:A5:3 6:F#5:4 10:D5:2 12:E5:2 14:F#5:2", "0:B5:6!v 6:A5:2 8:F#5:4 12:D5:4", "0:D#5:4!~ 4:F#5:4 8:B5:8!v" };
        for (int i = 0; i < 8; i++)
        {
            int b = 8 + i; string p = Gallop(roots[i], i % 2 == 0 ? $"12:{roots[i]}:2! 14:{roots[i]}:1m 15:{roots[i]}:1m" : $"12:{roots[i]}:2! 14:{roots[Math.Min(7, i + 1)]}:2!");
            Rhythm(t, b, p); GritBass(t, b, p); Kit(t, b, i == 7 ? Double16 : "X..xX..xX..xX..x", i == 7 ? "..X...X.X.X.XXXX" : "..X...X...X...X.", NoHat, null, true); Beat(t, b, "X...X...X...X...", 1, 0.32); Lead(t, b, mel[i], 0.85); if (i == 7) TomFill(t, b, "........1.2.3344", 0.75);
        }
        // the floor drops out for two bars, then the climb back to the top of the loop
        for (int i = 0; i < 8; i++)
        {
            int b = 16 + i;
            if (i < 4)
            {
                string p = i % 2 == 0 ? "0:E2:2! 3:E2:2! 6:E2:2! 8:E2:1m 9:E2:1m 10:E2:1m 11:E2:1m 12:F2:4!" : "0:E2:2! 3:E2:2! 6:E2:2! 8:E2:1m 9:E2:1m 10:E2:1m 11:E2:1m 12:A2:2! 14:G2:2!"; Rhythm(t, b, p); GritBass(t, b, p);
                Kit(t, b, "X..X..X.xxxxX.X.", i % 2 == 0 ? "............X..." : "............X.X.", "x.x.x.x.x.x.x.x.", null, true, 0.4); TomFill(t, b, i % 2 == 0 ? "1..2..3........." : "2..3..4.........", 0.8); if (i >= 2) Lead(t, b, i == 2 ? "0:B5:8!v 8:C6:7v" : "0:D6:8!v 8:B5:7v", 0.75);
            }
            else
            {
                string r = new[] { "E2", "F2", "G2", "B2" }[i - 4], p = $"0:{r}:2! 2:{r}:1m 3:{r}:1m 4:{r}:2! 6:{r}:1m 7:{r}:1m 8:{r}:2! 10:{r}:1m 11:{r}:1m 12:{r}:2! 14:{r}:1m 15:{r}:1m"; string[][] arp = { new[] { "E4", "G4", "B4", "E5" }, new[] { "F4", "A4", "C5", "F5" }, new[] { "G4", "B4", "D5", "G5" }, new[] { "B4", "D5", "F#5", "B5" } };
                Rhythm(t, b, p); GritBass(t, b, p); Kit(t, b, Double16, i == 7 ? "X.X.X.X.XXXXXXXX" : i == 6 ? "X.X.X.X.X.X.X.X." : "X...X...X...X...", NoHat, null, true); Beat(t, b, "X...X...X...X...", 1, 0.3); Lead(t, b, Run16(arp[i - 4], s => new[] { 0, 1, 2, 3 }[(s + s / 4) % 4]), 0.75); if (i == 7) TomFill(t, b, "........1122334.", 0.6);
            }
        }
        foreach (int b in new[] { 0, 4, 8, 12, 16, 20 }) Crash(t, b, 0, 0.38); foreach (int b in new[] { 10, 14, 18 }) Crash(t, b, 0, 0.25);
        AmpRhythm(t, 26, 4500); AmpLead(t, "lead", 20, 0.12, 237, 0.3); AmpLead(t, "harm", 16, -0.4, 237, 0.3);
        t.Fx("bass", () => Biquad.LowPass(3500).P); t.Fx("bass", () => Biquad.Peak(75, 0.8, 2).P); t.Fx("guitars", () => Biquad.HighPass(100).P); t.Fx("guitars", () => Biquad.Peak(3200, 0.8, 3).P);
        t.Mix("kick", -7, 0.03); t.Mix("drums", -3.5, 0.12); t.Mix("bass", -9, 0.01); t.Mix("guitars", -1.5, 0.05); t.Mix("lead", -4.5, 0.2); t.Mix("harm", -10, 0.2);
        t.Finish(-15, 0.72, 0.35, glue: 2.5); return t;
    }

    // ---------- METAL CONCERT: 108 BPM stadium groove, 28 bars ----------
    static Track Concert()
    {
        var t = new Track("music.metal.concert", 108, 28, 0, true, 7062) { Scale = Phryg };
        string r1 = "0:E2:3! 3:E2:1m 4:E2:1m 6:F2:2! 8:E2:1m 9:E2:1m 10:D2:2! 12:E2:2! 14:C3:1! 15:B2:1!", r2 = "0:E2:3! 3:E2:1m 4:E2:1m 6:F2:2! 8:E2:1m 9:E2:1m 10:D3:3! 13:C3:1 14:B2:2!",
            r4 = "0:E2:3! 3:E2:1m 4:E2:1m 6:F2:2! 8:G2:4! 12:F2:2! 14:D2:2!";
        string[] riff = { r1, r2, r1, r4 }; const string k1 = "X..xx.X.x.X.x..x", k2 = "X..xx.X.x.X..x..";
        void Groove(int b, string p, bool fill) { Rhythm(t, b, p); GritBass(t, b, p); Kit(t, b, b % 2 == 0 ? k1 : k2, fill ? "....X...X..XX.XX" : TwoFour, NoHat, null, true); Beat(t, b, "X...X...X...X...", 1, 0.38); if (fill) TomFill(t, b, "........1.22.344", 0.75); }
        void Stomp(int b, string p) => t.Drum(b, p, (v, g) => Ins.Tom(t.R, 62, v, 0.2, 0.5), "drums", 0.8, 0, 6);

        for (int b = 0; b < 8; b++) { Groove(b, riff[b % 4], b % 4 == 3); Crowd(t, b, b % 2 == 0 ? "4:E4:2! 12:E4:2!" : "4:E4:2! 12:E4:1! 14:E4:2!", 2); }
        Lead(t, 4, "8:B4:2! 10:C5:2 12:B4:4v"); Lead(t, 5, "0:G4:4v 10:F5:3! 13:E5:3v"); Lead(t, 6, "8:E5:2! 10:F5:2 12:G5:4v"); Lead(t, 7, "0:E5:6v 8:D5:4! 12:C5:2 14:B4:2");

        // the crowd sings, the band holds the chords under it
        string[] ch = { "A2", "C3", "G2", "E2", "A2", "F2", "D3", "B2" };
        string[] sing = { "0:E4:6! 6:D4:2 8:C4:4 12:E4:4", "0:G4:8! 8:E4:6", "0:D4:6! 6:E4:2 8:D4:4 12:B3:4", "0:E4:11!", "0:E4:6! 6:D4:2 8:C4:4 12:E4:4", "0:A4:8! 8:F4:4 12:G4:2 14:A4:2", "0:A4:6! 6:F#4:2 8:D4:7", "0:B4:8! 8:F#4:4! 12:B4:3" };
        string[] over = { "8:A5:8v", "0:G5:4 4:E5:4 8:C5:7v", "8:B5:4! 12:G5:4", "0:E5:8!v 8:G5:2 10:F#5:2 12:E5:4", "8:C6:8v", "0:A5:6 6:G5:2 8:F5:7v", "0:F#5:4! 4:A5:4 8:D6:7v", "0:B5:8!v 8:A5:2 10:F#5:2 12:D#5:4~" };
        for (int i = 0; i < 8; i++)
        {
            int b = 8 + i; string r = ch[i], p = $"0:{r}:6! 6:{r}:1m 7:{r}:1m 8:{r}:6! 14:{r}:1m 15:{r}:1m"; Rhythm(t, b, p); GritBass(t, b, $"0:{r}:3! 3:{r}:1 4:{r}:2 6:{r}:2 8:{r}:3! 11:{r}:1 12:{r}:2 14:{r}:2");
            Kit(t, b, "X..xx.X.X..xx.X.", i == 7 ? FillSnare : TwoFour, NoHat, null, true); Beat(t, b, "X.x.X.x.X.x.X.x.", 3, 0.42); if (i == 7) TomFill(t, b, "........11223344", 0.75); Crowd(t, b, sing[i], 0, 0.85, 10); Lead(t, b, over[i], 0.7);
        }
        // the band stops and points the microphone at the crowd
        for (int i = 0; i < 4; i++)
        {
            int b = 16 + i; string stab = i < 2 ? "0:E2:5! 10:F2:2! 12:E2:4!" : i == 2 ? "0:G2:5! 10:F2:2! 12:E2:4!" : "0:D2:3! 4:E2:2! 6:F2:2! 8:G2:4! 12:B2:4!"; Rhythm(t, b, stab); GritBass(t, b, i < 3 ? "0:E2:3! 3:E2:1 6:E2:2 8:E2:2 10:F2:2! 12:E2:4!" : stab);
            Stomp(b, "X...X...X...X..."); Kit(t, b, "X.....x.X...x...", i == 3 ? "X...X...X.X.XXXX" : TwoFour, "x...x...x...x...", null, true, 0.35); Crowd(t, b, i < 3 ? "2:E4:1.5! 4:G4:2! 7:E4:1.5! 12:E4:2! 14:E4:1.5!" : "0:E4:2! 4:E4:2! 8:G4:2! 10:G4:2! 12:B4:3!", 2, 0.9, 10); if (i >= 2) TomFill(t, b, i == 2 ? "......3.4......." : "..3...3...2.1.1.", 0.7);
        }
        // solo over the riff, wide bends first, then a run into the last chant
        for (int i = 0; i < 4; i++) Groove(20 + i, riff[i], i == 3);
        Lead(t, 20, "0:E5:6!v 6:G5:2 8:F5:4 12:E5:2 14:D5:2", 0.85); Lead(t, 21, "0:B4:6v 6:C5:1 7:D5:1 8:F5:6!v 14:E5:2", 0.85); Lead(t, 22, "0:G5:3! 3:A5:3 6:B5:6v 12:A5:1 13:G5:1 14:E5:2", 0.85); Lead(t, 23, Run16(new[] { "E4", "G4", "A4", "B4", "D5", "E5", "G5", "A5", "B5" }, s => s / 3 + s % 3 + 1), 0.8);
        string[] last = { "0:E4:6! 6:F4:2 8:E4:4 12:D4:4", "0:E4:8! 8:G4:6", "0:A4:6! 6:G4:2 8:F4:4 12:G4:4", "0:B4:7! 8:B4:6!" }; 
        for (int i = 0; i < 4; i++) { Groove(24 + i, riff[i], i == 3); Crowd(t, 24 + i, last[i], i == 3 ? 1 : 0, 0.85, 10); Lead(t, 24 + i, Shift(last[i], 12), 0.6, "harm"); }
        foreach (int b in new[] { 0, 4, 8, 12, 16, 20, 24 }) Crash(t, b, 0, 0.42); foreach (int b in new[] { 2, 6, 10, 14, 17, 18, 22, 26 }) Crash(t, b, 0, 0.26);

        AmpRhythm(t, 28, 4100, 0.02); AmpLead(t, "lead", 20, 0.12, 417, 0.38); AmpLead(t, "harm", 16, -0.4, 417, 0.3);
        t.Fx("bass", () => Biquad.LowPass(3200).P); t.Fx("bass", () => Biquad.Peak(65, 0.8, 3).P); t.Fx("guitars", () => Biquad.HighPass(75).P); t.Fx("guitars", () => Biquad.Peak(140, 0.8, 2).P); t.Fx("guitars", () => Biquad.Peak(3000, 0.8, 2.5).P);
        t.Mix("kick", -5.5, 0.05); t.Mix("drums", -3.5, 0.24); t.Mix("bass", -7.5, 0.01); t.Mix("guitars", -1, 0.1); t.Mix("lead", -6, 0.3); t.Mix("harm", -12, 0.3); t.Mix("crowd", -5, 0.4);
        t.Finish(-15, 0.86, 0.35, glue: 2.5); return t;
    }

    // ---------- METAL INFERNO: the duel at 184 BPM with everything burning, 48 bars ----------
    static Track Inferno()
    {
        var t = new Track("music.metal.inferno", 184, 48, 0, true, 7063) { Scale = Phryg };
        // the duel riff with its gaps filled in: the same accents at 6, 12 and 14
        static string Full(string root, string hit, string end) => $"0:{root}:2! 2:{root}:1m 3:{root}:1m 4:{root}:1m 5:{root}:1m 6:{hit}:2! 8:{root}:1m 9:{root}:1m 10:{root}:1m 11:{root}:1m {end}";
        string[] riff = { Full("E2", "G2", "12:A2:2! 14:G2:2!"), Full("E2", "F2", "12:D3:2! 14:B2:2!"), Full("E2", "G2", "12:A2:2! 14:G2:2!"), "0:E2:2! 2:E2:1m 3:E2:1m 4:E2:1m 5:E2:1m 6:C3:2! 8:B2:2! 10:A2:2! 12:G2:2! 14:F2:2!" };
        string[] lift = { Full("A2", "C3", "12:D3:2! 14:C3:2!"), Full("A2", "B2", "12:C3:2! 14:B2:2!"), Full("C3", "D3", "12:E3:2! 14:D3:2!"), "0:B2:2! 2:B2:1m 3:B2:1m 4:B2:1m 5:B2:1m 6:G3:2! 8:F#3:2! 10:E3:2! 12:D3:2! 14:C3:2!" };
        void Storm(int b, string p, bool fill, bool blast = false) { Rhythm(t, b, p); GritBass(t, b, p); Kit(t, b, Double16, fill ? FillSnare : blast ? "..X...X...X...X." : TwoFour, NoHat, null, true); Beat(t, b, blast ? "X...X...X...X..." : "X.x.X.x.X.x.X.x.", blast ? 1 : 3, blast ? 0.32 : 0.42); if (fill) TomFill(t, b, "........1.223344", 0.75); }

        for (int b = 0; b < 8; b++) { Storm(b, riff[b % 4], b == 7); if (b >= 4) Crowd(t, b, new[] { "0:E4:15!", "0:F4:15!", "0:G4:15!", "0:C5:7! 8:B4:7!" }[b - 4], 1, 0.75); }
        for (int i = 0; i < 8; i++)
        { // the riff climbs, then answers itself in twin-guitar harmony
            int b = 8 + i; Storm(b, i < 4 ? lift[i] : riff[i - 4], i == 7, i < 4); string[] top = { "0:A4:2! 6:C5:2! 12:D5:2! 14:C5:2!", "0:A4:2! 6:B4:2! 12:C5:2! 14:B4:2!", "0:C5:2! 6:D5:2! 12:E5:2! 14:D5:2!", "0:B4:4! 6:G5:2! 8:F#5:2! 10:E5:2! 12:D5:2! 14:C5:2!",
                "0:E5:6!v 6:G5:6!v 12:A5:2! 14:G5:2!", "0:E5:6!v 6:F5:6!v 12:D6:2! 14:B5:2!", "0:E5:6!v 6:G5:6!v 12:A5:2! 14:G5:2!", "0:E5:6!v 6:C6:2! 8:B5:2! 10:A5:2! 12:G5:2! 14:F5:2!" };
            Lead(t, b, top[i], 0.85); if (i >= 4) Lead(t, b, new[] { "0:B4:6!v 6:E5:6!v 12:E5:2! 14:E5:2!", "0:B4:6!v 6:C5:6!v 12:A5:2! 14:F#5:2!", "0:B4:6!v 6:E5:6!v 12:E5:2! 14:E5:2!", "0:B4:6!v 6:G5:2! 8:F#5:2! 10:E5:2! 12:D5:2! 14:C5:2!" }[i - 4], 0.7, "harm");
        }
        // the duel's chorus comes back with the whole crowd behind it, and a second time a whole tone higher
        for (int pass = 0; pass < 2; pass++)
        {
            int up = pass * 2; if (up > 0) t.Scale = "F# G G# A B C# D E";
            for (int i = 0; i < 8; i++)
            {
                int b = (pass == 0 ? 16 : 40) + i; bool turn = pass == 1 && i == 7; string r = turn ? "B2" : Shift($"0:{DuelRoots[i]}:1", up).Split(':')[1]; bool fill = i == 7;
                Rhythm(t, b, $"0:{r}:6! 6:{r}:2 8:{r}:4! 12:{r}:1m 13:{r}:1m 14:{r}:2!"); GritBass(t, b, $"0:{r}:2! 2:{r}:2 4:{r}:2 6:{r}:2 8:{r}:2! 10:{r}:2 12:{r}:2 14:{r}:2");
                Kit(t, b, Double16, fill ? (turn ? "X.X.X.X.XXXXXXXX" : FillSnare) : TwoFour, NoHat, null, true); Beat(t, b, "X...X...X...X...", pass == 0 ? 3 : 1, pass == 0 ? 0.45 : 0.34); if (fill) TomFill(t, b, turn ? "1.1.2.2.33334444" : "..........1.2.4.", 0.75);
                if (turn) { t.Scale = Phryg; Lead(t, b, "0:B5:8!v 8:A5:2 10:F#5:2 12:D#5:4~", 0.9); Lead(t, b, "0:F#5:8!v 8:F#5:2 10:D#5:2~ 12:B4:4", 0.75, "harm"); Crowd(t, b, "0:B4:14!", 1, 0.85, 10); continue; }
                Lead(t, b, Shift(DuelLead[i], up), 0.9); Lead(t, b, Shift(DuelHarmony[i], up), 0.75, "harm");
                Crowd(t, b, Shift($"0:{new[] { "B3", "C4", "D4", "D4", "E4", "E4", "E4", "F#4" }[i]}:15!", up), 0, 0.8, 10);
            }
        }
        // half time: the riff at its heaviest, the crowd shouting on the snare
        string[] crush = { "0:E2:4! 4:E2:1m 5:E2:1m 6:G2:4! 10:E2:1m 11:E2:1m 12:A2:2! 14:G2:2!", "0:E2:4! 4:E2:1m 5:E2:1m 6:F2:4! 10:E2:1m 11:E2:1m 12:D3:2! 14:B2:2!" };
        for (int i = 0; i < 8; i++)
        {
            int b = 24 + i; string p = i == 7 ? "0:E2:2! 2:C3:2! 4:B2:2! 6:A2:2! 8:G2:2! 10:F2:2! 12:F#2:2! 14:B2:2!" : crush[i % 2]; Rhythm(t, b, p); GritBass(t, b, p);
            Kit(t, b, i < 4 ? "X...xxX...xxX.X." : "XoxoxxXoxoxxXoXo", i == 7 ? "X...X...X.X.XXXX" : i % 2 == 0 ? "........X......." : "........X.....g.", NoHat, null, true); Beat(t, b, "X...X...X...X...", 1, 0.36); Crowd(t, b, i == 7 ? "0:E4:2! 4:E4:2! 8:G4:2! 12:B4:3!" : "8:E4:3! 14:E4:1.5!", 2, 0.9, 10); if (i == 7) TomFill(t, b, "1...2...3.3.4444", 0.7);
        }
        Lead(t, 28, "0:E5:8!v 8:F5:7v", 0.8); Lead(t, 29, "0:E5:4! 4:D5:4 8:B4:7v", 0.8); Lead(t, 30, "0:G5:8!v 8:A5:7v", 0.8); Lead(t, 31, "0:B5:6!v 6:C6:2 8:B5:8v", 0.8);
        // solo: rolling runs that climb a step every bar, twin guitars at the end
        string[] scale = { "E4", "F#4", "G4", "A4", "B4", "C5", "D5", "E5", "F#5", "G5", "A5", "B5", "C6", "D6", "E6" }; int[] roll = { 0, 2, 4, 2 };
        for (int i = 0; i < 8; i++)
        {
            int b = 32 + i, at = i; Storm(b, i % 4 == 3 ? lift[3] : i < 4 ? riff[i % 4] : lift[i % 4], i == 7, i >= 4);
            if (i is 3 or 7) { Lead(t, b, i == 3 ? "0:B5:4! 4:G5:2 6:F#5:2 8:E5:8v" : "0:B5:2! 2:C6:2 4:D6:4! 8:E6:8!v", 0.85); if (i == 7) Lead(t, b, "0:G5:2! 2:A5:2 4:B5:4! 8:B5:8!v", 0.7, "harm"); }
            else { string run = Run16(scale, s => at + roll[s % 4] + s / 8); Lead(t, b, run, 0.8); if (i >= 4) Lead(t, b, Run16(scale, s => at - 2 + roll[s % 4] + s / 8), 0.7, "harm"); }
        }
        foreach (int b in new[] { 0, 4, 8, 12, 16, 20, 24, 28, 32, 36, 40, 44 }) Crash(t, b, 0, 0.42); foreach (int b in new[] { 2, 6, 10, 14, 18, 22, 26, 30, 34, 38, 42, 46 }) Crash(t, b, 0, 0.27);

        AmpRhythm(t, 28, 4500, 0.06); AmpLead(t, "lead", 21, 0.15, 245, 0.35); AmpLead(t, "harm", 18, -0.45, 245, 0.32);
        t.Fx("bass", () => Biquad.LowPass(3500).P); t.Fx("bass", () => Biquad.Peak(75, 0.8, 2).P); t.Fx("guitars", () => Biquad.HighPass(95).P); t.Fx("guitars", () => Biquad.Peak(3200, 0.8, 3).P);
        t.Mix("kick", -6.5, 0.03); t.Mix("drums", -3, 0.15); t.Mix("bass", -9, 0.01); t.Mix("guitars", -1.5, 0.06); t.Mix("lead", -4, 0.22); t.Mix("harm", -8.5, 0.22); t.Mix("crowd", -9, 0.4);
        t.Finish(-15, 0.8, 0.35, glue: 2.7); return t;
    }
}

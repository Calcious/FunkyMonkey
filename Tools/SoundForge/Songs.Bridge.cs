namespace SoundForge;

/// <summary>
/// The owl's bridge falls down behind Funky: 168 BPM, 32 bars, B minor. The run lasts about half a minute, so there is no introduction, and every eight bars something is taken away from under his feet:
/// strings and drums that gallop; the owl's tune thrown from the lead to the octaves; four bars that climb by half steps because the ground does not; and the whole band with a choir.
/// </summary>
public static partial class Songs
{
    static Track OwlBridge()
    {
        var t = new Track("music.owl.bridge", 168, 32, 0, true, 7711) { Scale = Bmin }; var k = new OwlKit(7761); const string Gallop = "X.xxX.xxX.xxX.xx", Four = "X...X...X...X...", Two = "....X..g.g..X..g";
        string[] low = { "0:B1:2! 2:B1:1 3:B1:1 4:B1:2! 6:B1:1 7:B1:1 8:B1:2! 10:D2:2 12:F#2:2! 14:D2:2", "0:G1:2! 2:G1:1 3:G1:1 4:G1:2! 6:G1:1 7:G1:1 8:G1:2! 10:B1:2 12:D2:2! 14:B1:2", "0:D2:2! 2:D2:1 3:D2:1 4:D2:2! 6:D2:1 7:D2:1 8:D2:2! 10:F#2:2 12:A2:2! 14:F#2:2", "0:A1:2! 2:A1:1 3:A1:1 4:A1:2! 6:A1:1 7:A1:1 8:A1:2! 10:C#2:2 12:E2:2! 14:A#1:2", "", "0:E2:2! 2:E2:1 3:E2:1 4:E2:2! 6:E2:1 7:E2:1 8:G2:2! 10:F#2:2 12:E2:2! 14:B1:2", "0:F#1:2! 2:F#1:1 3:F#1:1 4:F#1:2! 6:A#1:2 8:C#2:2! 10:E2:2 12:F#2:2! 14:C#2:2" };
        string Under(char c) => low[c switch { 'b' => 0, 'G' => 1, 'D' => 2, 'A' => 3, 'e' => 5, _ => 6 }];
        // bows that never stop, two notes at a time
        string[] saw = { "0:B4:1! 1:B4:1 2:D5:1 3:B4:1 4:F#5:1! 5:B4:1 6:D5:1 7:B4:1 8:G5:1! 9:B4:1 10:F#5:1 11:B4:1 12:D5:1! 13:B4:1 14:C#5:1 15:D5:1", "0:B4:1! 1:B4:1 2:D5:1 3:B4:1 4:G5:1! 5:B4:1 6:D5:1 7:B4:1 8:F#5:1! 9:B4:1 10:D5:1 11:B4:1 12:E5:1! 13:B4:1 14:D5:1 15:B4:1", "0:A4:1! 1:A4:1 2:D5:1 3:A4:1 4:F#5:1! 5:A4:1 6:D5:1 7:A4:1 8:A5:1! 9:A4:1 10:F#5:1 11:A4:1 12:E5:1! 13:A4:1 14:D5:1 15:E5:1", "0:A4:1! 1:A4:1 2:C#5:1 3:A4:1 4:E5:1! 5:A4:1 6:C#5:1 7:A4:1 8:G5:1! 9:A4:1 10:E5:1 11:A4:1 12:C#5:1! 13:A4:1 14:A#4:1 15:C#5:1" };
        for (int i = 0; i < 8; i++)
        {
            string c = "bGDA"[i % 4].ToString(); bool end = i == 7; Wall(t, i, c, end ? "X-----X-----XXXX" : i < 4 ? "X-.X-.X-.X-.X-X-" : "X-xxX-xxX-xxX-xx", 0.9); Low(t, i, Under(c[0]), 0.88, 0.65); Bows(t, i, saw[i % 4], 0.8, "strings", 0.012, 0, 0); Drums(t, k, i, i < 4 ? "X.x.X.x.X.x.X.x." : Gallop, end ? "....X...X.xXXxXX" : Two, Four, i < 4 ? 'r' : 'o', 0.95);
            if (i >= 4) Octaves(t, i, Shift(OwlHook[i - 4], 0), 0.8); else Voice(t, i, new[] { "0:F#5:14!bw", "0:D5:8v 8:B4:8v", "0:A5:14!bw", "0:G5:6v 6:E5:4 10:C#5:6v" }[i], 0.85); if (i % 2 == 0) Smash(t, k, i, 0, i % 4 == 0 ? 0.95 : 0.7, i % 4 == 0 ? -0.45 : 0.5); if (end) Roll(t, k, i, "0.0.1.1.2.2.3...", 0.8, 0.95);
        }
        // the tune, and the bows go on underneath
        for (int i = 0; i < 8; i++) { int b = 8 + i; char c = AcheWay[i]; bool end = i == 7; Wall(t, b, c.ToString(), end ? "X-----X-----X-X-" : "X--xx-x-X--xx-x-", 0.92); Low(t, b, Under(c), 0.9, 0.7); Voice(t, b, Ache[i], 0.97); Voice(t, b, AcheLow[i], 0.78, "second"); Bows(t, b, $"0:{string.Join('+', Wide4[c].Split(' ').Skip(2))}:16", 0.6, "strings", 0.05, 0, 12); Drums(t, k, b, Gallop, end ? "....X...XxXxXXXX" : Two, Four, i % 4 == 0 ? 'o' : 'b', 0.95); if (i % 2 == 0) Smash(t, k, b, 0, i % 4 == 0 ? 1 : 0.8, i % 4 == 0 ? -0.45 : 0.5); if (end) Roll(t, k, b, "....0.0.1.1.2233", 0.8, 1); }
        // the stones are gone: drums and a bass that hops, a half step at a time, then he jumps
        for (int i = 0; i < 4; i++)
        {
            int b = 16 + i; string[] scale = { Bmin, "C D D# F G G# A# B", "C# D# E F# G# A B C", "D E F G A A# C C#" }; t.Scale = scale[i]; Low(t, b, "0:B1:2! 3:B1:1 4:B1:2! 7:B1:1 8:D2:2! 10:C#2:2 12:B1:2! 14:F#1:2", 0.9, 0.8, i); Bows(t, b, saw[0], 0.75 + 0.06 * i, "strings", 0.012, 0, i); Drums(t, k, b, i < 3 ? "X..X..X.X..X..X." : Four, i < 3 ? "....X.......X..." : NoHat, "x.x.x.x.x.x.x.x.", 'h', 0.95); Roll(t, k, b, i % 2 == 0 ? "..3...2...3.2.1." : "..2...1...2.1.0.", 0.7, 0.9); Bows(t, b, "0:B2+F#3:15", 0.7, "cello", 0.05, 0.5, i); t.Scale = Bmin; if (i == 3) { t.Add("cym", k.Swell(t.Step16 * 14), t.T(b, 2), 0.9); March(t, k, b, "xxxxxxxxXXXXXXXX", 0.5, 1); }
        }
        // everything, and people who are not there
        for (int i = 0; i < 12; i++)
        {
            int b = 20 + i, j = i < 8 ? i : i - 4; char c = i < 8 ? AcheWay[i] : "bGeF"[i - 8]; bool end = i is 7 or 11; string tune = i < 6 ? Ache[i] : i < 8 ? AcheEnd[i - 6] : OwlHook[new[] { 0, 1, 6, 7 }[i - 8]]; Wall(t, b, c.ToString(), end ? "X-----X-----X-X-" : "XmxmXmxmXmxmXmxm", 0.92); Low(t, b, Under(c), 0.92, 0.7);
            if (i < 8) { Voice(t, b, tune, 0.97); Octaves(t, b, tune, 0.72); Voice(t, b, i < 6 ? AcheLow[i] : AcheEndLow[i - 6], 0.8, "second"); } else { Octaves(t, b, tune, 0.9); Voice(t, b, Shift(tune, 12), 0.85); }
            Sing(t, b, $"0:{string.Join('+', Wide4[c].Split(' ').Skip(1))}:16", 0.7, 0.9, 0.05); if (i < 8) Bows(t, b, $"0:{string.Join('+', Wide4[c].Split(' ').Skip(2))}:16", 0.6, "strings", 0.05, 0, 12); else Bows(t, b, i == 11 ? "0:A#4:1! 1:A#4:1 2:C#5:1 3:A#4:1 4:E5:1! 5:A#4:1 6:C#5:1 7:A#4:1 8:F#5:1! 9:A#4:1 10:E5:1 11:C#5:1 12:A#4:1! 13:C#5:1 14:E5:1 15:F#5:1" : saw[i == 10 ? 1 : i - 8], 0.8, "strings", 0.012);
            Drums(t, k, b, i < 8 ? Gallop : "X.x.X.x.X.x.X.x.", end ? "....X...XxXxXXXX" : Two, Four, i % 4 == 0 ? 'o' : 'b', 0.97); if (i % 2 == 0) Smash(t, k, b, 0, i % 4 == 0 ? 1 : 0.8, i % 4 == 0 ? -0.45 : 0.5); if (end) Roll(t, k, b, "0.0.1.1.2.2.3.33", 0.8, 1);
        }
        Pair(t, "gL", "gR", "guitars", 26, 6100); Pair(t, "oL", "oR", "octaves", 16, 5600, 1700, 0.15); Solo(t, "voice", 19); Solo(t, "second", 15, 4000, -0.35); var d = OwlDesk(t); d.Cut("second", 230); d.Cut("strings", 240, 7500); d.Cut("cello", 90, 5000); d.Cut("choir", 230); d.Lean("voice", 1.7, "guitars", "octaves", "strings", "choir");
        d.Put("kick", -7.5, 0.1, 0.02); d.Put("snare", -5, 0.4, 0.14); d.Put("toms", -8, 0.3, 0.16); d.Put("cym", -8.5, 0.12, 0.08); d.Put("bass", -8.5, 0.03); d.Put("guitars", -4.5, 0.2, 0.04); d.Put("octaves", -8, 0.12, 0.16); d.Put("voice", -4, 0.12, 0.26); d.Put("second", -9, 0.1, 0.26); d.Put("strings", -7, 0.12, 0.3); d.Put("cello", -8, 0.1, 0.25); d.Put("choir", -10, 0.05, 0.5);
        d.Finish(-15, 1.9, 0.4, 0.7, 1.4, (0, 0), (8, 0.4), (16, -0.8), (19.8, -0.3), (20, 0.9), (31.8, 0.6)); return t;
    }
}

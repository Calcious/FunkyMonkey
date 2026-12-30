using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// The one song of Mainstream Mantis that is made here; the others are recordings (see README). It sings the riff at the gate with its edge taken off: in major, on the beat, by a piano and a choir that says "oh".
/// Lounge: the lobby of his tower.
/// </summary>
public static partial class Songs
{
    // ---------- MAIN LOUNGE: the lobby, 100 BPM, 24 bars. Marble, a plant that is watered by a schedule, and a tune somebody has bought ----------
    static Track MantisLounge()
    {
        var t = new Track("music.main.lounge", 100, 24, 0, true, 8212) { Scale = "D E F# G A B C#", Human = 0 }; var p = new PopRig(t, 8312); t.Scale = "D E F# G A B C#";
        string[] chord = { "F#3+A3+C#4+E4", "D3+F#3+A3+C#4", "G3+B3+D4+F#4", "G3+A3+C#4+E4" }, root = { "D2", "B1", "G1", "A1" }, fifth = { "A2", "F#2", "D2", "E2" };
        string[] tune = { "0:D5:3 6:D5:2 8:F#5:4 12:E5:4", "0:D5:10", "0:B4:3 6:B4:2 8:D5:4 12:C#5:4", "0:A4:10", "0:D5:3 6:D5:2 8:F#5:4 12:A5:4", "0:F#5:10", "0:E5:3 6:D5:2 8:B4:4 12:C#5:4", "0:D5:12" };
        for (int b = 0; b < 24; b++)
        {
            int q = b % 4, s = b / 8, i = b % 8; bool rest = s == 1 && i < 4; // four bars in the middle are almost only the room
            Keys(t, b, rest ? $"0:{chord[q]}:15" : $"0:{chord[q]}:5 6:{chord[q]}:2 10:{chord[q]}:5", 0.55);
            t.Play(b, rest ? $"0:{root[q]}:14" : $"0:{root[q]}:5! 6:{root[q]}:2 8:{fifth[q]}:4 14:{fifth[q]}:2", n => t.Add("rub", Pop.Rubber(t.R, n.Midi[0] + (n.Midi[0] < 40 ? 12 : 0), n.Dur, n.Vel, 800), n.T), 0.75, 0);
            t.Play(b, $"0:{root[q]}:12", n => t.Add("sub", Pop.Sub(n.Midi[0], n.Dur, n.Vel), n.T), 0.7, 0);
            if (!rest) { p.Kick(b, "X.....x.X.......", 0.8); p.Snap(b, "....X.......X...", 0.9); p.Shake(b, "x.o.x.o.x.o.x.o.", 0.6); }
            if (s == 0 || s == 2) Grand(t, b, tune[i], 0.6); if (s == 2) p.Glass(b, tune[i], 0.35, 12);
            if (s == 1 && i >= 4) Sing(t, b, tune[i], 0.6, 0.3, 0.05, -12); else if (b % 2 == 1) Sing(t, b, $"8:{new[] { "F#4+A4", "D4+F#4", "D4+B4", "C#4+E4" }[q]}:7", 0.5, 0.3, 0.08);
            // the lift arrives. Nobody gets out
            if (b is 11 or 23) p.Glass(b, "12:A5:2 14:D6:6", 0.8);
        }
        var d = p.Desk(0.15); d.Cut("piano", 160); d.Cut("choir", 200, 7000); d.Cut("keys", 140, 5200); d.Put("keys", -4.5, 0.08, 0.2); d.Put("piano", -3.5, 0.05, 0.25); d.Put("choir", -8, 0.1, 0.4); d.Put("rub", -8, 0.03); d.Put("sub", -9); d.Put("kick", -10); d.Put("clap", -12, 0.1, 0.2); d.Put("hats", -19, 0.05); d.Put("glass", -12, 0.1, 0.45);
        d.Finish(-18, 2.1, 0.4, 0.8); return t;
    }
}

using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Original compositions. Each method returns a finished stereo track.</summary>
public static partial class Songs
{
    /// <summary>Songs made outside this tool (see README). render leaves their files alone; the old versions below stay as sketches.</summary>
    public static readonly HashSet<string> Recorded = new() { "music.title", "music.metal.chase", "music.punk.duel", "music.punk.riot", "music.rap.cypher", "music.shrine", "music.tutorial", "music.tutorial.duel", "music.main.meeting", "music.main.hits_a", "music.main.plant", "music.main.hits_b", "music.main.cover", "music.main.finale", "music.main.credits", "music.main.chart" };
    public static readonly Dictionary<string, Func<Track>> All = new()
    {
        ["music.title"] = Title, ["music.shrine"] = Shrine, ["music.select"] = Select, ["music.metal.lounge"] = Lounge, ["music.metal.duel"] = Duel,
        ["music.metal.chase"] = Chase, ["music.metal.concert"] = Concert, ["music.metal.inferno"] = Inferno,
        ["music.synth.lounge"] = SynthLounge, ["music.synth.duel"] = SynthDuel, ["music.synth.grid"] = SynthGrid, ["music.synth.lift"] = SynthLift, ["music.synth.spire"] = SynthSpire, ["music.synth.overload"] = SynthOverload,
        ["music.grunge.lounge"] = GrungeLounge, ["music.grunge.duel"] = GrungeDuel, ["music.grunge.chorus"] = GrungeChorus, ["music.grunge.undertow"] = GrungeUndertow, ["music.grunge.dock"] = GrungeDock, ["music.grunge.encore"] = GrungeEncore,
        ["music.dub.lounge"] = DubLounge, ["music.dub.duel"] = DubDuel, ["music.dub.display"] = DubDisplay, ["music.dub.mirrors"] = DubMirrors, ["music.dub.festival"] = DubFestival, ["music.dub.headline"] = DubHeadline,
        ["music.rap.lounge"] = RapLounge, ["music.rap.duel"] = RapDuel, ["music.rap.cypher"] = RapCypher, ["music.rap.express"] = RapExpress, ["music.rap.ring"] = RapRing, ["music.rap.verse"] = RapVerse,
        ["music.punk.lounge"] = PunkLounge, ["music.punk.duel"] = PunkDuel, ["music.punk.bins"] = PunkBins, ["music.punk.sewer"] = PunkSewer, ["music.punk.pit"] = PunkPit, ["music.punk.riot"] = PunkRiot,
        ["music.owl.lounge"] = OwlLounge, ["music.owl.duel"] = OwlDuel, ["music.owl.belfry"] = OwlBelfry, ["music.owl.nave"] = OwlNave, ["music.owl.spire"] = OwlSpire, ["music.owl.eclipse"] = OwlEclipse,
        ["music.pop.lounge"] = PopLounge, ["music.pop.duel"] = PopDuel, ["music.pop.floor"] = PopFloor, ["music.pop.prism"] = PopPrism, ["music.pop.sky"] = PopSky, ["music.pop.encore"] = PopEncore,
        ["music.owl.bridge"] = OwlBridge,
        ["sting.victory"] = Victory, ["sting.defeat"] = Defeat, ["sting.gate"] = Gate,
        ["sting.gate.goat"] = GoatGate, ["sting.gate.hawk"] = HawkGate, ["sting.gate.crow"] = CrowGate, ["sting.gate.dub"] = DubGate, ["sting.gate.rap"] = RapGate, ["sting.gate.punk"] = PunkGate, ["sting.gate.owl"] = OwlGate, ["sting.gate.pop"] = PopGate, ["sting.gate.mantis"] = MantisGate, ["music.main.lounge"] = MantisLounge,
    };

    // ---------- shared part players ----------
    static void Slap(Track t, int bar, string p, double vel = 0.8) => t.Play(bar, p, n => t.Add("bass", Ins.SlapBass(t.R, n.Midi[0], n.Dur, n.Vel, n.Is('p'), n.Is('g')), n.T), vel, 3);
    static void Finger(Track t, int bar, string p, double vel = 0.75, double grit = 0) => t.Play(bar, p, n => t.Add("bass", Ins.FingerBass(t.R, n.Midi[0], n.Dur, n.Vel, grit), n.T), vel, 4, 3);
    static void Clavi(Track t, int bar, string p, double vel = 0.75) => t.Play(bar, p, n => { foreach (var m in n.Midi) t.Add("clav", Ins.Clav(t.R, m, n.Dur, n.Vel, n.Is('g')), n.T, 1, -0.45); }, vel, 4);
    static void Horns(Track t, int bar, string p, double vel = 0.75, string bus = "brass") => t.Play(bar, p, n =>
    {
        for (int i = 0; i < n.Midi.Length; i++) t.Add(bus, Ins.Brass(t.R, n.Midi[i], n.Dur, n.Vel, n.Is('f')), n.T + t.R.NextDouble() * 0.008, 1, n.Midi.Length == 1 ? 0.1 : -0.5 + i / (n.Midi.Length - 1.0));
    }, vel, 4);
    static void Keys(Track t, int bar, string p, double vel = 0.6) => t.Play(bar, p, n =>
    { for (int i = 0; i < n.Midi.Length; i++) t.Add("keys", Ins.EPiano(n.Midi[i], n.Dur, n.Vel * (0.92 + 0.08 * i)), n.T + i * 0.006); }, vel, 7, 4);
    static void Kotos(Track t, int bar, string p, double vel = 0.7) => t.Play(bar, p, n => t.Add("koto", Ins.Koto(t.R, n.Midi[0], n.Dur, n.Vel, n.Is('v')), n.T, 1, 0.35), vel, 6);
    static void Scratch(Track t, int bar, string rhythm, double[] chord)
    {
        for (int i = 0; i < 16; i++)
        {
            char c = rhythm[i]; if (c == '.') continue; bool mute = c != 'X';
            t.Add("wah", Ins.Strum(t.R, chord, mute ? 0.03 : 0.11, (c == 'g' ? 0.45 : 0.8) * (1 + t.R.Gauss() * 0.07), mute, (i & 1) == 1), t.T(bar, i) + t.R.Gauss() * 0.003, 1, 0.5);
        }
    }
    static double[] M(string s) => s.Split(' ').Select(x => (double)Track.Midi(x)).ToArray();
    /// <summary>Wah pedal rocking in time, always returning to the same place at the loop point.</summary>
    static void Wah(Track t, double lo, double hi, double beats)
    {
        var b = t.Bus("wah"); double beat = 60 / t.Bpm * SR;
        for (int c = 0; c < 2; c++)
        {
            var f = new Svf(); int i = -t.N;
            Run(b[c], true, x => { double ph = ((i + t.N) % t.N) / (beat * beats); i++; double w = 0.5 - 0.5 * Math.Cos(2 * Math.PI * ph); f.P(x, lo * Math.Pow(hi / lo, w), 3.2); return f.Band * 1.2 + f.Low * 0.25; });
        }
    }
    static void Kit(Track t, int bar, string kick, string snare, string hat, string open = null, bool metal = false, double hatGain = 0.32)
    {
        t.Drum(bar, kick, (v, g) => Ins.Kick(t.R, v, metal), "kick", 1, 0, 1);
        t.Drum(bar, snare, (v, g) => Ins.Snare(t.R, v, metal, g), "drums", 0.8, 0.05, 1.5, metal ? 0 : 4);
        t.Drum(bar, hat, (v, g) => Ins.Cymbal(t.R, v, 0), "drums", hatGain, 0.3, 2);
        if (open != null) t.Drum(bar, open, (v, g) => Ins.Cymbal(t.R, v, 1), "drums", hatGain * 0.8, 0.3);
    }
    static void Crash(Track t, int bar, double step = 0, double g = 0.35) => t.Add("drums", Ins.Cymbal(t.R, 1, 2), t.T(bar, step), g, -0.35);
    static void TomFill(Track t, int bar, string seq, double g = 0.8)
    { // digits 1 (high) to 4 (low)
        double[] hz = { 210, 160, 118, 84 };
        for (int i = 0; i < seq.Length; i++) if (seq[i] != '.') { int k = seq[i] - '1'; t.Add("drums", Ins.Tom(t.R, hz[k], 0.7 + 0.25 * t.R.NextDouble()), t.T(bar, i) + t.R.Gauss() * 0.002, g, 0.5 - k * 0.33); }
    }
    static void BassEq(Track t) { t.Fx("bass", () => Biquad.Peak(80, 0.8, 2.5).P); t.Fx("bass", () => Biquad.Peak(480, 0.9, -4).P); t.Fx("bass", () => Biquad.Peak(2300, 0.8, 4).P); }

    // ---------- TITLE: strutting E-dorian funk, 104 BPM, 24 bars ----------
    static Track Title()
    {
        var t = new Track("music.title", 104, 24, 0.16, true, 7004); const string Dor = "E F# G A B C# D", Aeo = "E F# G A B C D";
        string[] bE = { "0:E1:3! 3:E2:1p 5:E1:1g 6:G1:1 7:A1:2 9:A1:1g 10:B1:1 11:D2:1p 13:E1:1g 14:B1:1 15:D2:1p", "0:E1:2! 2:E1:1g 3:E2:1p 6:D2:1p 7:B1:2 9:E1:1g 10:A1:1 11:G1:1 12:F#1:1 13:E1:1g 14:G1:1 15:G#1:1~" };
        string[] bA = { "0:A1:3! 3:A2:1p 5:A1:1g 6:C#2:1 7:E2:2 9:A1:1g 10:F#2:1 11:G2:1p 13:A1:1g 14:E2:1 15:G2:1p", "0:A1:2! 2:A1:1g 3:G2:1p 6:F#2:1p 7:E2:2 9:A1:1g 10:C#2:1 11:B1:1 12:A1:1 13:E1:1g 14:G1:1 15:F#1:1" };
        string[] cE = { "0:E3:1g 2:D4+G4:1! 3:B3:1g 5:D4+G4:1 6:E3:1g 7:E4+A4:1! 9:B3:1g 10:D4+G4:2! 13:E3:1g 14:B3+E4:1 15:D4+G4:1", "0:E3:1g 2:D4+G4:1! 3:E3:1g 4:B3:1 5:D4+G4:1 8:E3:1g 9:E4+A4:1! 11:D4+G4:1 12:B3:1g 13:B3+E4:1! 15:A3+D4:1" };
        string[] cA = { "0:A3:1g 2:C#4+G4:1! 3:A3:1g 5:C#4+G4:1 6:E3:1g 7:D4+A4:1! 9:A3:1g 10:C#4+G4:2! 13:E3:1g 14:B3+F#4:1 15:C#4+G4:1", "0:A3:1g 2:C#4+G4:1! 4:A3:1g 5:B3+F#4:1 7:C#4+G4:1! 8:A3:1g 10:E4+B4:1! 11:C#4+G4:1 13:A3:1g 14:B3+F#4:1" };
        double[] gE = M("B3 D4 F#4 G4"), gA = M("A3 C#4 F#4 G4");
        string k1 = "X.....ox..x...o.", k2 = "X..o...x..x....x", sn = "....X.g..g..X..g", ht = "XoxoXoxoXoxoXo.o", op = "..............x.";
        for (int b = 0; b < 12; b++)
        { // 0-3 intro, 4-11 head
            int v = b & 1; bool E = (b % 4) < 2; bool intro = b < 4; t.Scale = Dor;
            bool stop = b == 3; // band stop before the head
            Kit(t, b, stop ? "X.....ox........" : v == 0 ? k1 : k2, stop ? "....X.g..gooXXxX" : sn, stop ? "XoxoXoxo........" : ht, v == 1 && !stop ? op : null);
            if (!stop) Slap(t, b, (E || intro) && !(intro && b == 2) ? bE[v] : bA[v]); else Slap(t, b, "0:A1:2! 3:G2:1p 6:F#2:1p 7:E2:2 12:B1:1! 13:B1:1 14:D2:1p 15:D#2:1p~");
            if (b >= 1 && !stop) Clavi(t, b, E || b < 2 ? cE[v] : cA[v]);
            if (b >= 2 && !stop) Scratch(t, b, v == 0 ? "g.xXg.xXg.xXg.xX" : "g.xXgxxXg.xXgXxX", E ? gE : gA);
            t.Drum(b, "x...x...x...x...", (x, g) => Ins.Shaker(t.R, x), "perc", 0.8, -0.4); t.Drum(b, "..o.o..o..o.o.oo", (x, g) => Ins.Tom(t.R, x > 0.5 ? 330 : 250, x, 0.07, 0.4), "perc", 0.55, -0.55, 4);
        }
        Crash(t, 0); Crash(t, 4); Crash(t, 8, 0, 0.25); Crash(t, 12); Crash(t, 16, 0, 0.3); Crash(t, 20);
        t.Scale = Dor;
        Horns(t, 1, "10:D4+G4+B4:1! 13:E4+A4+C#5:2f"); Horns(t, 3, "8:E3+B3+D4+G4:1! 12:F#3+B3+D#4+A4:3!~");
        string[] hook = { "2:B4:1 3:D5:1 4:E5:3! 8:D5:1 10:B4:1 11:C#5:2! 14:A4:2", "0:B4:4! 6:G4:1 7:A4:1 8:B4:2 11:F#4:1 12:E4:3", "2:C#5:1 3:E5:1 4:F#5:3! 8:E5:1 10:C#5:1 11:D5:2! 14:B4:2", "0:C#5:3! 4:B4:1 6:A4:1 8:G4:2 10:F#4:2 12:E4:3f" };
        for (int i = 0; i < 4; i++) { Horns(t, 4 + i, hook[i], 0.78, "lead"); Horns(t, 8 + i, i == 3 ? "0:C#5:3! 4:E5:1 6:F#5:1 8:G5:2! 10:F#5:2 12:E5:4!f" : hook[i], 0.82, "lead"); }
        Horns(t, 9, "13:G3+B3+D4+F#4:1! 14:G3+B3+D4+F#4:2f"); Horns(t, 8, "0:G3+B3+D4+F#4:1! 6:G3+B3+D4+G4:1"); Horns(t, 10, "0:G3+B3+C#4+F#4:1! 6:G3+B3+C#4+F#4:1"); Horns(t, 11, "14:B3+E4+G4:1! 15:C#4+F#4+A4:1!");
        // 12-19 bridge: the harmony opens up, strings and long horns
        t.Scale = Aeo + " C#";
        string[] bb = { "0:C2:3! 3:C3:1p 6:B1:1 7:C2:2 10:G1:1 11:C3:1p 13:C2:1g 14:B2:1p", "0:D2:3! 3:D3:1p 6:C2:1 7:D2:2 10:A1:1 11:D3:1p 13:D2:1g 14:C3:1p", "0:B1:3! 3:B2:1p 6:A1:1 7:B1:2 10:F#1:1 11:A2:1p 13:B1:1g 14:D2:1p", "0:E1:3! 3:E2:1p 6:D2:1p 7:E1:2 10:G1:1 11:A1:1 12:B1:2 14:D2:1p 15:B1:1" };
        string[] pads = { "0:E4+G4+B4+D5:15", "0:E4+F#4+C5+D5:15", "0:D4+F#4+A4+D5:15", "0:D4+F#4+G4+B4:15" };
        string[] hb = { "0:G4:6! 6:A4:2 8:B4:6 14:D5:2", "0:C5:4! 4:B4:2 6:A4:4 10:F#4:5", "0:A4:6! 6:B4:2 8:D5:4 12:F#5:4", "0:E5:7! 8:D5:2 10:B4:2 12:G4:3f" };
        string[] hb2 = { "0:G4:6! 6:A4:2 8:B4:4 12:E5:4", "0:F#5:4! 4:E5:2 6:D5:4 10:A4:5", "0:B4:3! 3:D5:3 6:G5:4! 10:F#5:2 12:D5:4", "0:D#5:6!~ 8:F#5:3 12:A5:3!f" };
        for (int i = 0; i < 8; i++)
        {
            int b = 12 + i, q = i % 4; bool last = i == 7, g7 = i == 6;
            Kit(t, b, q % 2 == 0 ? "X..x...x..x....." : "X..x...x..x..x..", last ? "....X.g.X.gxXxXX" : "....X..g.g..X.g.", "x.x.x.x.x.x.x.x.", "..o...o...o...o.");
            Slap(t, b, last ? "0:B1:3! 3:B2:1p 6:A1:1 7:B1:2 10:F#2:1p 11:A2:1p 12:B1:1! 13:B2:1p 14:A2:1p 15:F#2:1p" : g7 ? "0:G1:3! 3:G2:1p 6:F#1:1 7:G1:2 10:B1:1 11:D2:1p 13:G1:1g 14:A1:1 15:A#1:1~" : bb[q]);
            t.Play(b, last ? "0:D#4+A4+D5+F#5:14~" : g7 ? "0:D4+F#4+B4+D5:15" : pads[q], n => { foreach (var m in n.Midi) t.Add("strings", Ins.Pad(t.R, m, n.Dur, n.Vel, 0.12, 2600), n.T, 1, (m - 70) / 14); });
            Horns(t, b, i < 4 ? hb[q] : hb2[q], 0.72, "lead");
            Scratch(t, b, "x.xXx.xXx.xXx.xX", q == 0 ? M("B3 D4 E4 G4") : q == 1 ? M("A3 C4 F#4 A4") : q == 2 ? M("A3 D4 F#4 B4") : M("B3 D4 G4 B4"));
            if (i >= 4) Horns(t, b, last ? "4:D#4+F#4+A4:1!~ 7:D#4+F#4+A4:1!~" : q == 1 ? "11:F#3+C4+E4:1! 14:F#3+C4+E4:2f" : "7:G3+B3+D4:1! 10:G3+B3+D4:1");
            t.Drum(b, "x.gox.gox.gox.go", (x, g) => Ins.Shaker(t.R, x), "perc", 0.9, -0.4);
        }
        // 20-23 breakdown: drums, slap solo, koto answering, then the build back to the top
        t.Scale = Dor;
        Slap(t, 20, "0:E1:2! 3:E2:1p 4:E1:1g 6:E2:1p 7:D2:1p 10:E1:1! 11:G2:1p 12:E1:1g 13:A2:1p 14:G2:1p"); Slap(t, 21, "0:E1:1! 1:E1:1g 2:B2:1p 3:A2:1p 5:E1:1g 6:G2:1p 7:E2:2 10:D2:1 11:E2:1p 12:B1:1 13:D2:1p 14:E2:2p");
        Slap(t, 22, "0:E1:2! 3:E2:1p 4:E1:1g 6:G2:1p 7:F#2:1p 10:E1:1! 11:D2:1p 12:E1:1g 13:B1:1 14:A1:1"); Slap(t, 23, "0:G1:2! 2:G2:1p 4:A1:2! 6:A2:1p 8:B1:1! 9:B2:1p 10:B1:1 11:B2:1p 12:D2:1! 13:D3:1p 14:B1:1 15:D#2:1p~");
        Kotos(t, 20, "8:B4:2! 10:D5:1 11:E5:2v 14:B4:2"); Kotos(t, 21, "8:G5:1! 9:E5:1 10:D5:1 11:B4:1 12:A4:2 14:B4:2v"); Kotos(t, 22, "8:E5:1! 9:G5:1 10:A5:2v 12:G5:1 13:E5:1 14:D5:1 15:B4:1");
        for (int b = 20; b < 23; b++) { Kit(t, b, b == 21 ? "X..x..x...x..x.." : "X.....xo..x.....", b == 22 ? "....X.gg.gg.Xggg" : "....X..g.gg.X..g", "xoxxxoxxxoxxxoxx"); t.Drum(b, "x..o..x...o.x.oo", (x, g) => Ins.Tom(t.R, x > 0.6 ? 330 : 250, x, 0.07, 0.4), "perc", 0.7, -0.55, 4); t.Drum(b, "x..x..x...x.x...", (x, g) => Ins.Block(815, x, 0.03), "perc", 0.3, 0.6); }
        Clavi(t, 22, cE[0]); Horns(t, 22, "0:D4+G4+B4:1!");
        Kit(t, 23, "X...X...X.X.X.X.", "..g...g.X.xxXXXX", "x.x.x.x.........");
        TomFill(t, 23, "..........1123.4", 0.6); Horns(t, 23, "0:G3+B3+D4:1! 4:A3+C#4+E4:1! 8:B3+D4+F#4:1! 10:B3+D4+F#4:1 12:D4+F#4+B4:3!f");

        BassEq(t); Wah(t, 480, 2300, 1); t.Fx("brass", () => Biquad.HighPass(180).P); t.Fx("strings", () => Biquad.HighPass(300).P); t.Fx("lead", () => Biquad.Peak(1500, 0.8, 2).P);
        t.Mix("kick", -5, 0.02); t.Mix("drums", -3.5, 0.16); t.Mix("bass", -5.5, 0.02); t.Mix("clav", -10, 0.1); t.Mix("wah", -12, 0.12); t.Mix("brass", -8, 0.22); t.Mix("lead", -6, 0.24); t.Mix("strings", -14, 0.3); t.Mix("koto", -7, 0.3); t.Mix("perc", -14, 0.15);
        t.Finish(-16, 0.74); return t;
    }

    // ---------- SHRINE: late-night funk in A minor, 80 BPM, 16 bars ----------
    static Track Shrine()
    {
        var t = new Track("music.shrine", 80, 16, 0.3, true, 7012);
        string[] ch = { "A3+C4+E4+G4", "G3+B3+D4+E4", "F3+A3+C4+E4", "F3+A3+B3+E4", "A3+C4+E4+G4", "G3+B3+C4+E4", "F3+A3+C4+E4", "G#3+D4+F4+B4" };
        string[] rootA = { "F", "E", "D", "G", "F", "A", "D", "E" };
        string[] bass = {
            "0:F1:5! 7:F1:1 8:C2:2 11:E2:1 14:F2:1 15:E2:1", "0:E1:5! 7:E1:1 8:B1:2 11:D2:1 14:B1:1 15:E1:1g", "0:D2:5! 7:D2:1 8:A1:2 11:C2:1 14:D2:1 15:F#1:1~", "0:G1:5! 7:G1:1 8:D2:2 11:F2:1 13:E2:1 14:D2:1 15:G1:1",
            "0:F1:4! 6:A1:1 7:C2:2 10:F1:1 11:E2:2 14:C2:1 15:G#1:1~", "0:A1:5! 7:A1:1 8:E2:2 11:G2:1 13:E2:1 14:C2:1 15:A1:1", "0:D2:4! 6:F2:1 7:A2:2 10:D2:1 11:C2:2 14:A1:1 15:D#2:1~", "0:E1:5! 7:E1:1 8:G#1:2~ 11:B1:1 13:D2:1 14:E2:1 15:E1:1g" };
        for (int b = 0; b < 16; b++)
        {
            int q = b % 8; bool B = b >= 8; string c = ch[q]; string al = q == 7 ? "~" : "";
            Finger(t, b, bass[q]);
            Keys(t, b, B ? $"0:{c}:5{al} 6:{c}:1g{al} 10:{c}:4{al} 15:{c}:1g{al}" : (b % 2 == 0 ? $"0:{c}:6{al} 7:{c}:1g{al} 10:{c}:5{al}" : $"2:{c}:3{al} 7:{c}:6!{al} 14:{c}:1g{al}"));
            string kick = q == 7 ? "X......x..x...o." : b % 2 == 0 ? "X......o..x....." : "X.....ox..x.....";
            t.Drum(b, kick, (v, g) => Ins.Kick(t.R, v * 0.85, false), "kick"); 
            t.Drum(b, q == 7 ? "....x..g.g..x.go" : "....x..g.g..x..g", (v, g) => g ? Ins.Snare(t.R, v * 0.8, false, true) : Mixd(Ins.Block(1250, v * 0.55, 0.012), Ins.Snare(t.R, v * 0.35, false)), "drums", 0.9, 0.05, 2, 9);
            t.Drum(b, "x.ogx.ogx.ogx.og", (v, g) => Ins.Cymbal(t.R, v * 0.7, 0), "drums", 0.22, 0.3, 3); if (b % 2 == 1) t.Drum(b, "..............o.", (v, g) => Ins.Cymbal(t.R, v, 1), "drums", 0.16, 0.3);
            t.Drum(b, "gogxgogxgogxgogx", (v, g) => Ins.Shaker(t.R, v), "perc", 0.7, -0.5, 4); t.Drum(b, "...o..x...o..xo.", (v, g) => Ins.Tom(t.R, v > 0.7 ? 310 : 215, v, 0.09, 0.35), "perc", 0.5, -0.35, 5);
            if (B) Scratch(t, b, "..gX....g.gX..g.", q == 7 ? M("B3 D4 G#4") : M(c.Replace('+', ' ')));
            if (B) t.Play(b, $"0:{c}:15{al}", n => { foreach (var m in n.Midi) t.Add("strings", Ins.Pad(t.R, m + 12, n.Dur, n.Vel, 0.6, 1500), n.T, 1, (m - 60) / 12); });
        }
        Kotos(t, 1, "4:E5:2 6:D5:1 7:B4:3v 12:A4:2 14:B4:2"); Kotos(t, 3, "4:D5:1 5:E5:3v 10:G5:2 12:E5:2 14:D5:2"); Kotos(t, 5, "2:C5:1 3:E5:3 8:G5:2 10:A5:4v"); Kotos(t, 7, "4:B4:1 5:D5:1 6:E5:2 8:B4:2 10:D5:1 11:E5:4v");
        string[] fl = { "0:C5:6 6:D5:2 8:E5:7", "2:D5:2 4:B4:3 8:G4:6", "0:A4:4 4:C5:2 6:E5:6 13:D5:2", "0:B4:7 10:D5:2 12:E5:3", "0:G5:6! 6:E5:2 8:C5:4 12:D5:3", "0:E5:7 10:C5:2 12:A4:3", "0:F5:4! 4:E5:2 6:C5:4 11:A4:2 13:C5:2", "0:B4:6 6:D5:2 8:E5:6" };
        for (int i = 0; i < 8; i++) t.Play(8 + i, fl[i], n => t.Add("flute", Ins.Flute(t.R, n.Midi[0], n.Dur, n.Vel), n.T, 1, 0.1), 0.65, 9, 6);
        Kotos(t, 9, "12:B4:1 13:D5:1 14:E5:2"); Kotos(t, 13, "8:E5:1 9:G5:1 14:A5:2v"); Crash(t, 8, 0, 0.12); Crash(t, 0, 0, 0.1);

        t.Fx("bass", () => Biquad.LowPass(2600).P); t.Fx("bass", () => Biquad.Peak(90, 0.8, 2).P); Wah(t, 420, 1500, 2);
        { // stereo tremolo on the electric piano, whole cycles per bar so it loops
            var k = t.Bus("keys"); double w = 2 * Math.PI * 16 * 16 / t.N;
            for (int i = 0; i < t.N; i++) { double s = Math.Sin(i * w) * 0.28; k[0][i] *= (float)(1 + s); k[1][i] *= (float)(1 - s); }
            t.Fx("keys", () => Biquad.HighPass(130).P);
        }
        t.Mix("kick", -6, 0.03); t.Mix("drums", -7, 0.2); t.Mix("bass", -3, 0.03); t.Mix("keys", -4.5, 0.25); t.Mix("koto", -9, 0.4); t.Mix("flute", -8, 0.42); t.Mix("strings", -17, 0.4); t.Mix("wah", -16, 0.2); t.Mix("perc", -17, 0.2);
        t.Finish(-18, 0.83, 0.42, glue: 1.8); return t;
    }
    static float[] Mixd(float[] a, float[] b) { var o = new float[Math.Max(a.Length, b.Length)]; for (int i = 0; i < o.Length; i++) o[i] = (i < a.Length ? a[i] : 0) + (i < b.Length ? b[i] : 0); return o; }

    // ---------- SELECT: tense D-minor vamp, 112 BPM, 24 bars ----------
    static Track Select()
    {
        var t = new Track("music.select", 112, 24, 0.1, true, 7023) { Scale = "D Eb E F G A Bb C" };
        string[] bs = { "0:D2:1! 3:D2:1 5:D1:1g 6:F2:1 8:D2:1! 10:A1:1 11:C2:1 14:C2:1p", "0:D2:1! 3:D2:1 5:D1:1g 6:G2:1 7:F2:1 10:D2:1! 12:C2:1 13:A1:1 14:C2:1p" };
        string[] walk = { "0:D2:2! 3:D3:1p 6:C3:1p 7:A2:1 10:F2:1 11:D2:1 14:D3:1p", "0:Eb2:2! 3:Eb3:1p 6:Bb2:1p 7:G2:1 10:Eb2:1 11:G2:1 14:D3:1p", "0:F2:2! 3:F3:1p 6:C3:1p 7:A2:1 10:F2:1 11:A2:1 14:E2:1", "0:Eb2:2! 3:Eb3:1p 6:Bb2:1 8:A1:2! 11:A2:1p 12:G2:1p 13:E2:1 14:C#2:1~" };
        string[] st = { "D4+F4+A4", "Eb4+G4+Bb4", "F4+A4+C5", "Eb4+G4+Bb4" };
        for (int b = 0; b < 24; b++)
        {
            int v = b & 1, q = b % 4, sec = b / 8; bool fill = b % 8 == 7;
            string kick = sec == 2 && b < 20 ? "X.......x......." : v == 0 ? "X..x....x.x....." : "X..x....x.x...x.", snare = fill ? "....X..g..xxXxXX" : sec == 2 && b < 20 ? "............X..." : "....X..g.g..X..g";
            Kit(t, b, kick, snare, sec == 0 && b < 4 ? "x.x.x.x.x.x.x.x." : "xoXoxoXoxoXoxoXo", v == 1 ? "......o........." : null, hatGain: 0.36);
            Slap(t, b, sec == 1 ? walk[q] : bs[v], 0.74);
            t.Drum(b, sec == 2 ? "X..x..x...x.x..." : "x...o...x...o...", (x, g) => Ins.Block(x > 0.7 ? 930 : 700, x), "tick", 1, -0.5, 1);
            if (b >= 2) t.Play(b, sec == 1 ? "0:D3:1m 2:D3:1m 3:D3:1m 5:F3:1m 6:D3:1m 8:D3:1m 10:D3:1m 11:G3:1m 13:F3:1m 14:D3:1m" : "2:A3:1m 3:A3:1m 6:C4:1m 7:A3:1m 10:A3:1m 11:D4:1m 14:C4:1m 15:A3:1m", n => t.Add("mute", Ins.Electric(t.R, n.Midi[0], 0.08, n.Vel, true, false), n.T, 1, 0.45), 0.8, 3);
            string c = st[sec == 1 ? q : 0];
            if (b >= 4) t.Play(b, sec == 1 ? (q == 3 ? $"3:{c}:1! 6:{c}:1 8:E4+G4+C#5:4!~" : $"3:{c}:1! 6:{c}:1 11:{c}:2!") : v == 0 ? $"7:{c}:1! 10:{c}:1" : "7:D4+F4+A4:1! 10:Eb4+G4+Bb4:1! 13:D4+F4+A4:1", n => { foreach (var m in n.Midi) t.Add("organ", Ins.Organ(m, n.Dur, n.Vel, t.R), n.T, 1, -0.25); }, 0.72, 3);
        }
        string[] high = { "A4", "A4", "Bb4", "Bb4", "C5", "C5", "Bb4", "A4" };
        for (int b = 0; b < 24; b++) t.Play(b, $"0:{high[b % 8]}+{(b >= 16 ? "D5" : "D4")}:16", n => { foreach (var m in n.Midi) t.Add("strings", Ins.Pad(t.R, m, n.Dur, n.Vel, 0.05, b >= 16 ? 3200 : 2200, t.Bpm / 60 * 4), n.T, 1, m > 70 ? 0.4 : -0.4); }, 0.7);
        Horns(t, 8, "0:D4+F4+A4:1! 3:D4+F4+A4:2f"); Horns(t, 11, "8:E4+G4+C#5:5!~"); Horns(t, 12, "0:D4+F4+A4:1! 3:D4+F4+A4:2f"); Horns(t, 15, "0:Eb4+G4+Bb4:1! 6:Eb4+G4+Bb4:1 8:E4+A4+C#5:6!f~"); Horns(t, 23, "8:C4+E4+G4:1! 10:C4+E4+G4:1 12:Eb4+G4+Bb4:1! 14:E4+A4+C#5:2!f~");
        Kotos(t, 16, "4:D5:2! 7:F5:1 8:Eb5:4v 14:A4:2"); Kotos(t, 17, "4:Bb4:1 5:A4:3v 12:D5:1 13:Eb5:1 14:D5:2"); Kotos(t, 18, "4:A5:2! 7:G5:1 8:F5:3v 12:Eb5:2 14:D5:2"); Kotos(t, 19, "2:Eb5:1 3:D5:1 4:Bb4:1 5:A4:4v 12:G4:1 13:A4:3");
        for (int b = 20; b < 24; b++) t.Drum(b, b < 22 ? "x...x...x...x..." : "x.x.x.x.xxxxxxxx", (x, g) => Ins.Tom(t.R, 95 + (b - 20) * 14, x * (0.55 + (b - 20) * 0.13), 0.12), "drums", 0.55, -0.2);
        Crash(t, 0, 0, 0.3); Crash(t, 8, 0, 0.35); Crash(t, 16, 0, 0.3);
        BassEq(t); t.Fx("mute", () => Biquad.BandPass(1100, 0.5).P); t.Fx("strings", () => Biquad.HighPass(350).P); t.Fx("brass", () => Biquad.HighPass(180).P);
        t.Mix("kick", -5, 0.02); t.Mix("drums", -5, 0.15); t.Mix("bass", -5.5, 0.02); t.Mix("tick", -15, 0.25); t.Mix("mute", -11, 0.15); t.Mix("organ", -10, 0.18); t.Mix("strings", -14, 0.3); t.Mix("brass", -8, 0.25); t.Mix("koto", -8, 0.35);
        t.Finish(-16.5, 0.76); return t;
    }

    // ---------- metal helpers ----------
    /// <summary>Double-tracked rhythm guitar: two separate performances, one per side, each through its own amp.</summary>
    static void Rhythm(Track t, int bar, string p, double vel = 0.8)
    {
        for (int side = 0; side < 2; side++)
        {
            string bus = side == 0 ? "gtrL" : "gtrR";
            t.Play(bar, p, n =>
            {
                double r = n.Midi[0]; bool m = n.Is('m'); double det = (side == 0 ? 1 : -1) * 0.025;
                t.Add(bus, Ins.Electric(t.R, r + det, n.Dur, n.Vel, m, false), n.T, 1); t.Add(bus, Ins.Electric(t.R, r + 7.02 + det, n.Dur, n.Vel * (m ? 0.5 : 0.8), m, false), n.T);
                if (!m) t.Add(bus, Ins.Electric(t.R, r + 12 + det, n.Dur, n.Vel * 0.6, false, false), n.T);
            }, vel, 3);
        }
    }
    static void AmpRhythm(Track t, double drive, double bright, double cross = 0.12)
    {
        foreach (var (bus, side) in new[] { ("gtrL", 0), ("gtrR", 1) })
        { // mono amp per performance, then placed at one side
            var b = t.Bus(bus); var amp = new Amp(drive * (side == 0 ? 1 : 0.9), 115, bright * (side == 0 ? 1 : 0.93)); Run(b[0], t.Loop, amp.P);
            var g = t.Bus("guitars"); for (int i = 0; i < t.N; i++) { g[side][i] += b[0][i]; g[1 - side][i] += b[0][i] * (float)cross; }
        }
    }
    static void Lead(Track t, int bar, string p, double vel = 0.8, string bus = "lead", int tr = 0) => t.Play(bar, p, n =>
        t.Add(bus, Ins.Electric(t.R, n.Midi[0], n.Dur + (n.Dur > 0.3 ? 0.02 : 0), n.Vel, false, n.Dur > 0.3, n.Dur > 0.3 ? -1.2 : 0), n.T), vel, 3, 0, tr);
    static void AmpLead(Track t, string bus, double drive, double pan, double delayMs, double fb)
    {
        var b = t.Bus(bus); var amp = new Amp(drive, 180, 4600); Run(b[0], t.Loop, amp.P); int d = (int)(delayMs * SR / 1000); var dl = new float[d]; int p = 0; var lp = Biquad.LowPass(2600); var dry = (float[])b[0].Clone();
        Run(dry, t.Loop, x => { double y = dl[p]; dl[p] = (float)(x + lp.P(y) * fb); p = (p + 1) % d; return y; });
        double gl = Math.Cos((pan + 1) * Math.PI / 4), gr = Math.Sin((pan + 1) * Math.PI / 4);
        for (int i = 0; i < t.N; i++) { double x = b[0][i], w = dry[i] * 0.3; b[0][i] = (float)(x * gl + w * gr); b[1][i] = (float)(x * gr + w * gl); }
    }
    const string Phryg = "E F F# G A B C D";
    /// <summary>The bass plays the riff one octave down; the octave digit always sits right before the colon.</summary>
    static string BassOf(string p) => string.Join(' ', p.Split(' ').Select(x => { var q = x.Split(':'); q[1] = q[1][..^1] + (char)(q[1][^1] - 1); return string.Join(':', q); }));

    // ---------- METAL LOUNGE: the duel riff heard through a wall, 76 BPM, 16 bars ----------
    static Track Lounge()
    {
        var t = new Track("music.metal.lounge", 76, 16, 0, true, 7031) { Scale = Phryg };
        string[] arp = { "0:E3:4 2:B3:4 4:F#4:4 6:G4:4 8:B4:4 10:G4:4 12:F#4:4 14:B3:3", "0:C3:4 2:G3:4 4:E4:4 6:G4:4 8:B4:4 10:G4:4 12:E4:4 14:G3:3", "0:A2:4 2:E3:4 4:B3:4 6:C4:4 8:E4:4 10:C4:4 12:B3:4 14:E3:3", "0:B2:4 2:F#3:4 4:C4:4 6:E4:4 8:F#4:4 10:E4:4 12:C4:4 14:B3:3" };
        string[] rf = { "0:E2:2! 4:E2:1m 6:E2:1m 7:E2:1m 10:G2:2 14:E2:1m", "0:E2:2! 4:E2:1m 6:E2:1m 7:E2:1m 10:F2:3!", "0:E2:2! 4:E2:1m 6:E2:1m 7:E2:1m 10:A2:2 14:G2:2", "0:C3:3! 4:B2:3 8:F2:6!" };
        string[] root = { "E1", "C2", "A1", "B1" };
        for (int b = 0; b < 16; b++)
        {
            int q = b % 4; bool sec2 = b >= 8;
            t.Play(b, arp[q], n => { var s = Ins.Pluck(t.R, Hz(n.Midi[0]), n.Dur, 2.8, 0.16, 0.2, 0.4 + 0.3 * n.Vel, 0.3, 0.2); for (int i = 0; i < s.Length; i++) s[i] *= (float)n.Vel; t.Add("clean", s, n.T, 1, -0.2); }, 0.6, 8);
            if (b >= 4) Rhythm(t, b, sec2 && q < 2 ? rf[q].Replace("14:E2:1m", "12:E2:1m 13:E2:1m 14:E2:1m") : rf[q], 0.7);
            t.Play(b, $"0:{root[q]}:15", n => { t.Add("bass", Ins.FingerBass(t.R, n.Midi[0], n.Dur, n.Vel, 0.3), n.T); t.Add("drone", Ins.Pad(t.R, 40, n.Dur + 0.3, n.Vel, 0.8, 500), n.T, 1, -0.4); t.Add("drone", Ins.Pad(t.R, 47, n.Dur + 0.3, n.Vel, 0.9, 700), n.T, 1, 0.4); }, 0.7);
            t.Drum(b, q == 3 ? "X......xx....x.x" : "X......x........", (v, g) => Ins.Kick(t.R, v, true), "kick"); t.Drum(b, sec2 ? "........X......g" : "........o.......", (v, g) => Ins.Snare(t.R, v, true, g), "drums", 0.6);
            t.Drum(b, "x...o...x...o...", (v, g) => Ins.Cymbal(t.R, v, 3), "drums", 0.3, 0.4, 3); if (q == 3) TomFill(t, b, sec2 ? "..........3344.4" : "............3.4.", 0.7);
        }
        Lead(t, 9, "8:B4:7v", 0.6); Lead(t, 10, "0:C5:6v 8:A4:7v", 0.6); Lead(t, 11, "0:F#4:10v", 0.6); Lead(t, 13, "0:G4:6v 8:B4:7v", 0.65); Lead(t, 14, "0:E5:8v 8:D5:2 10:C5:5v", 0.65); Lead(t, 15, "0:B4:12v", 0.6); Crash(t, 0, 0, 0.18); Crash(t, 8, 0, 0.2);
        AmpRhythm(t, 9, 3600); t.Fx("guitars", () => Biquad.LowPass(1500, 0.6).P); AmpLead(t, "lead", 10, 0.3, 395, 0.45); t.Fx("lead", () => Biquad.LowPass(2400).P);
        t.Mix("kick", -6, 0.2); t.Mix("drums", -10, 0.35); t.Mix("bass", -4, 0.03); t.Mix("drone", -11, 0.2); t.Mix("clean", -5, 0.35); t.Mix("guitars", -9, 0.4); t.Mix("lead", -12, 0.6);
        t.Finish(-18, 0.87, 0.4, glue: 1.8); return t;
    }

    // the duel's chorus, which returns as the payoff of the inferno
    static readonly string[] DuelRoots = { "E2", "C3", "G2", "D3", "E2", "C3", "A2", "B2" },
        DuelLead = { "0:B4:6! 6:D5:2 8:E5:8v", "0:G5:6! 6:F#5:2 8:E5:4 12:C5:4", "0:D5:8! 8:B4:4 12:G4:2 14:A4:2", "0:A4:6! 6:B4:2 8:D5:4 12:F#5:4", "0:G5:6! 6:F#5:2 8:E5:4 12:B4:4", "0:C5:6! 6:E5:2 8:G5:8v", "0:A5:6! 6:G5:2 8:E5:4 12:C5:4", "0:B4:4! 4:D#5:4~ 8:F#5:8v" },
        DuelHarmony = { "0:G4:6! 6:B4:2 8:C5:8v", "0:E5:6! 6:D5:2 8:C5:4 12:G4:4", "0:B4:8! 8:G4:4 12:D4:2 14:F#4:2", "0:F#4:6! 6:G4:2 8:A4:4 12:D5:4", "0:E5:6! 6:D5:2 8:B4:4 12:G4:4", "0:G4:6! 6:C5:2 8:E5:8v", "0:E5:6! 6:E5:2 8:C5:4 12:A4:4", "0:F#4:4! 4:B4:4 8:D#5:8v~" };

    // ---------- METAL DUEL: 168 BPM, 40 bars ----------
    static Track Duel()
    {
        var t = new Track("music.metal.duel", 168, 40, 0, true, 7042) { Scale = Phryg };
        string A1 = "0:E2:2! 2:E2:1m 3:E2:1m 4:E2:2m 6:G2:2! 8:E2:1m 9:E2:1m 10:E2:2m 12:A2:2! 14:G2:2!", A2 = "0:E2:2! 2:E2:1m 3:E2:1m 4:E2:2m 6:F2:2! 8:E2:1m 9:E2:1m 10:E2:2m 12:D3:2! 14:B2:2!",
            A4 = "0:E2:2! 2:E2:1m 3:E2:1m 4:E2:2m 6:C3:2! 8:B2:2! 10:A2:2! 12:G2:2! 14:F2:2!";
        string kA = "x.xxx.x.xxx.x.x.", kA4 = "x.xxx.x.x.x.x.x.", s24 = "....X.......X...";
        string[] riff = { A1, A2, A1, A4 };
        void Bass(int b, string p) => Finger(t, b, p, 0.8, 0.8);
        void MetalKit(int b, string k, string s, bool ride) { Kit(t, b, k, s, ride ? "................" : "x...x...x...x...", null, true, 0.4); if (ride) t.Drum(b, "X.x.X.x.X.x.X.x.", (v, g) => Ins.Cymbal(t.R, v, 3), "drums", 0.4, 0.4); }
        for (int b = 0; b < 16; b++)
        { // 0-7 riff, 8-15 riff under a solo
            int q = b % 4; Rhythm(t, b, riff[q]); Bass(b, BassOf(riff[q])); bool fill = b % 8 == 7;
            MetalKit(b, q == 3 ? kA4 : kA, fill ? "....X...X.X.XXXX" : s24, b >= 8); if (fill) TomFill(t, b, "........1.2.33.4", 0.7);
        }
        // chorus: sustained chords, constant double kick, singing lead in thirds
        for (int pass = 0; pass < 2; pass++) for (int i = 0; i < 8; i++)
        {
            int b = (pass == 0 ? 16 : 32) + i; string r = DuelRoots[i]; string p = $"0:{r}:6! 6:{r}:2 8:{r}:4! 12:{r}:1m 13:{r}:1m 14:{r}:2!"; bool last = i == 7;
            Rhythm(t, b, p); Bass(b, BassOf($"0:{r}:2! 2:{r}:2 4:{r}:2 6:{r}:2 8:{r}:2! 10:{r}:2 12:{r}:2 14:{r}:2"));
            MetalKit(b, last && pass == 1 ? "X.X.X.X.xxxxxxxx" : "XoxoXoxoXoxoXoxo", last ? "....X...X.X.XXXX" : s24, true); if (last) TomFill(t, b, pass == 0 ? "..........1.2.4." : "1.1.2.2.3333444.", 0.75);
            Lead(t, b, DuelLead[i], 0.85); Lead(t, b, DuelHarmony[i], 0.7, "harm");
        }
        // 24-31 half-time breakdown, then a climbing build
        string D1 = "0:E2:3! 3:E2:1m 6:E2:1m 7:E2:1m 10:F2:2! 12:E2:1m 14:E2:1m 15:E2:1m", D2 = "0:E2:3! 3:E2:1m 6:E2:1m 7:E2:1m 10:G2:2! 12:F2:4!";
        for (int i = 0; i < 4; i++) { int b = 24 + i; string p = i % 2 == 0 ? D1 : D2; Rhythm(t, b, p); Bass(b, BassOf(p)); Kit(t, b, i % 2 == 0 ? "X..x..xx..X.x.xx" : "X..x..xx..X.X...", "........X.......", "................", null, true); t.Drum(b, "X...X...X...X...", (v, g) => Ins.Cymbal(t.R, v, 1), "drums", 0.35, 0.3); }
        string[] up = { "E2", "G2", "A2", "B2" };
        for (int i = 0; i < 4; i++)
        {
            int b = 28 + i; string r = up[i], p = string.Join(' ', Enumerable.Range(0, 16).Where(s => s % 4 != 1).Select(s => $"{s}:{r}:{(s % 4 == 0 ? "2!" : "1m")}"));
            Rhythm(t, b, p); Bass(b, BassOf(p)); Kit(t, b, "X.xxX.xxX.xxX.xx", i == 3 ? "X.X.X.X.XXXXXXXX" : i == 2 ? "X...X...X...X.X." : "X...X...X...X...", "................", null, true); t.Drum(b, "X...X...X...X...", (v, g) => Ins.Cymbal(t.R, v, 1), "drums", 0.3, 0.3);
        }
        // solo: phrases first, runs later; four-note cells climbing the minor pentatonic
        Lead(t, 8, "0:E5:6! 6:G5:2 8:F#5:2 10:E5:2 12:D5:4"); Lead(t, 9, "0:B4:6 8:F5:2! 10:E5:2 12:D5:2 14:B4:2"); Lead(t, 10, "0:E5:2! 2:D5:1 3:B4:1 4:G5:4v 8:A5:4 12:G5:2 14:E5:2"); Lead(t, 11, "0:C5:2! 2:E5:2 4:G5:2 6:B5:4! 10:A5:2 12:G5:2 14:F5:2");
        string[] pent = { "E4", "G4", "A4", "B4", "D5", "E5", "G5", "A5", "B5", "D6" };
        for (int b = 12; b < 14; b++) Lead(t, b, string.Join(' ', Enumerable.Range(0, 16).Select(s => $"{s}:{pent[(b - 12) * 2 + s / 4 + (s % 4)]}:1{(s % 4 == 0 ? "!" : "")}")));
        Lead(t, 14, "0:B5:8!v 8:A5:2 10:G5:2 12:F#5:2 14:E5:2"); Lead(t, 15, string.Join(' ', Enumerable.Range(0, 12).Select(s => $"{s}:{pent[Math.Max(0, 8 - s / 3 - s % 3 * 1)]}:1")) + " 12:B4:4!v");
        Lead(t, 25, "10:G5:2! 12:F5:4v"); Lead(t, 27, "10:B5:2! 12:C6:4v");
        for (int b = 28; b < 32; b++) { string[] c = b == 28 ? new[] { "E4", "G4", "B4" } : b == 29 ? new[] { "G4", "B4", "D5" } : b == 30 ? new[] { "A4", "C5", "E5" } : new[] { "B4", "D5", "F#5" }; Lead(t, b, string.Join(' ', Enumerable.Range(0, 16).Select(s => $"{s}:{c[new[] { 0, 1, 2, 1 }[s % 4]]}:1{(s % 4 == 0 ? "!" : "")}")), 0.7); }
        foreach (int b in new[] { 0, 8, 16, 20, 24, 26, 28, 32, 36 }) Crash(t, b, 0, 0.4);
        foreach (int b in new[] { 18, 22, 34, 38 }) Crash(t, b, 0, 0.25);

        AmpRhythm(t, 26, 4300); AmpLead(t, "lead", 20, 0.12, 268, 0.35); AmpLead(t, "harm", 16, -0.4, 268, 0.3);
        t.Fx("bass", () => Biquad.LowPass(3500).P); t.Fx("bass", () => Biquad.Peak(75, 0.8, 2).P); t.Fx("guitars", () => Biquad.HighPass(95).P); t.Fx("guitars", () => Biquad.Peak(3200, 0.8, 3).P);
        t.Mix("kick", -7, 0.03); t.Mix("drums", -3.5, 0.14); t.Mix("bass", -9, 0.01); t.Mix("guitars", -1.5, 0.06); t.Mix("lead", -4, 0.22); t.Mix("harm", -10, 0.22);
        t.Finish(-15, 0.76, 0.35, glue: 2.5); return t;
    }

    // ---------- STINGERS ----------
    static Track Victory()
    {
        var t = new Track("sting.victory", 108, 2, 0.12, false, 7050, 1.6) { Scale = "E F# G G# A B C# D" };
        Horns(t, 0, "0:G3+B3+D4+E4:1! 3:A3+C#4+E4+G4:1! 6:B3+D4+F#4+A4:2! 10:C#4+E4+G4+B4:1 11:D4+F#4+A4+C#5:1! 14:D4+F#4+B4+D5:2!", 0.85); Horns(t, 1, "0:E4+G#4+C#5+E5:12!f", 0.9);
        Horns(t, 0, "6:F#5:2! 8:E5:2 10:G5:1 11:A5:2! 14:B5:2!", 0.8, "lead"); Horns(t, 1, "0:E5:4! 4:F#5:2 6:G#5:7!f", 0.85, "lead");
        Slap(t, 0, "0:E1:1! 3:A1:1! 6:B1:2! 9:B1:1g 10:C#2:1 11:D2:1! 14:B1:1 15:D2:1p"); Slap(t, 1, "0:E1:4! 4:E2:1p 6:B1:1 7:D2:1p 8:E1:8!"); Kotos(t, 1, "8:E5:1 9:F#5:1 10:G#5:1 11:B5:1 12:C#6:1 13:E6:4!");
        Kit(t, 0, "X..X..X...oX..X.", "....g..gX..gX.XX", "x.x.x.x.x.x....."); Kit(t, 1, "X.....x.X.......", "....X..g........", "x.x.x.x........."); Crash(t, 0, 6, 0.3); Crash(t, 1, 0, 0.5);
        BassEq(t); t.Mix("kick", -2, 0.05); t.Mix("drums", -4, 0.2); t.Mix("bass", -3, 0.03); t.Mix("brass", -4, 0.25); t.Mix("lead", -5, 0.25); t.Mix("koto", -8, 0.35); t.Finish(-15); return t;
    }
    static Track Defeat()
    {
        var t = new Track("sting.defeat", 72, 1, 0.1, false, 7051, 2.4) { Scale = "E F# G A B C D" };
        Keys(t, 0, "0:G3+B3+D4+F#4:3! 4:F3+A3+C4+E4:3~ 8:E3+G3+B3+D4:3 12:C3+E3+G3+B3:12!", 0.7); Finger(t, 0, "0:E2:3! 4:D2:3 8:C2:3 12:A1:2 14:B1:2"); Horns(t, 0, "0:B4:3 4:A4:3 8:G4:3 12:E4:7f", 0.42, "lead"); Finger(t, 0, "16:E1:14!");
        Kotos(t, 0, "14:B4:1 16:G4:1 18:F#4:2 20:E4:8v", 0.6); t.Add("drums", Ins.Tom(t.R, 70, 0.8, 0.4), t.T(0, 0), 0.7); t.Add("drums", Ins.Tom(t.R, 52, 1, 0.6), t.T(0, 16), 1); t.Add("drums", Ins.Cymbal(t.R, 0.6, 2), t.T(0, 16), 0.15);
        t.Fx("lead", () => Biquad.LowPass(1700).P); t.Mix("keys", -3, 0.35); t.Mix("bass", -4, 0.05); t.Mix("lead", -7, 0.4); t.Mix("koto", -8, 0.45); t.Mix("drums", -6, 0.3); t.Finish(-17, 0.86); return t;
    }
    static Track Gate()
    {
        var t = new Track("sting.gate", 84, 1, 0, false, 7052, 2.2) { Scale = Phryg };
        double[] pr = { 1, 1.48, 2.09, 2.56, 3.38, 4.11, 5.4, 6.8 }; var gong = new float[SR * 5];
        for (int k = 0; k < pr.Length; k++) for (int i = 0; i < gong.Length; i++) { double x = (double)i / SR; gong[i] += (float)(Math.Sin(2 * Math.PI * 82.4 * pr[k] * x * (1 + 0.004 * Math.Exp(-x))) * Math.Exp(-x / (2.2 / (1 + k * 0.4))) * (1 - Math.Exp(-x / (0.004 + k * 0.02))) / (1 + k * 0.3)); }
        t.Add("gong", gong, 0); Rhythm(t, 0, "4:E2:3! 7:E2:1m 8:G2:2! 10:F2:2! 12:E2:18!"); Finger(t, 0, "4:E1:3! 8:G1:2! 10:F1:2! 12:E1:16!", 0.8, 0.8);
        t.Drum(0, "X...X..xX.X.X...", (v, g) => Ins.Kick(t.R, v, true), "kick"); TomFill(t, 0, "....44.44.33....", 0.8); Crash(t, 0, 12, 0.5); Crash(t, 0, 4, 0.3); AmpRhythm(t, 24, 4200);
        t.Mix("gong", -5, 0.4); t.Mix("guitars", -4, 0.15); t.Mix("bass", -5, 0.02); t.Mix("kick", -4, 0.1); t.Mix("drums", -5, 0.25); t.Finish(-15.5, 0.86); return t;
    }
}

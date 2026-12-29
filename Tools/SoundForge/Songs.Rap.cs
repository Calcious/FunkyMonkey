using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Music for MC Bamboo: boom-bap in G minor around 90 BPM, a dusty break with 60% swing, upright bass, slices of piano and horns, crackle and scratches.
/// The Answer is one tune in four bars: a question (D, F, G), a gap, a low reply; the question again, higher, and the last word. A sleepy flute hums it in the alley, chopped piano hints at it in the duel,
/// the cypher leaves its gaps empty, the express chases its first three notes, the crowd sings it, and in the last act horns, koto and strings finally play it whole.
/// </summary>
public static partial class Songs
{
    const string Gmin = "G A Bb C D Eb F";
    static readonly string[] Answer = { "2:D5:1 3:F5:1 4:G5:4!v 8:F5:2 10:D5:3", "6:Bb4:1 7:C5:1 8:D5:6v", "2:D5:1 3:F5:1 4:G5:4!v 8:Bb5:2 10:A5:3 13:F5:2", "2:G5:2 4:Eb5:2 6:D5:2 8:Bb4:2 10:A4:1 11:G4:5v" };
    static readonly string[] AnswerLow = { "2:Bb4:1 3:C5:1 4:D5:4!v 8:C5:2 10:Bb4:3", "6:G4:1 7:A4:1 8:Bb4:6v", "2:Bb4:1 3:C5:1 4:Eb5:4!v 8:G5:2 10:F5:3 13:D5:2", "2:Eb5:2 4:C5:2 6:Bb4:2 8:G4:2 10:F#4:1~ 11:D4:5v" };
    static readonly string[] RapChord = { "Bb3+D4+F4+A4", "G3+Bb3+D4+F4", "Bb3+D4+Eb4+G4", "C4+Eb4+F#4+A4" };
    static readonly string[] RapBass = { "0:G1:3! 3:G1:1g 6:D2:1 7:F2:2 10:G1:2s 14:D2:1 15:F#1:1~", "0:Eb2:3! 3:Eb2:1g 7:Bb1:2 10:Eb2:2s 13:D2:1 14:Bb1:2", "0:C2:3! 3:C2:1g 6:G2:1 7:Eb2:2 10:C2:2s 14:G1:2", "0:D2:3! 3:D2:1g 7:A1:2 10:D2:2s 12:C2:2 14:A1:1 15:F#1:1~" };

    // ---------- players ----------
    /// <summary>The break: X, x hit; o soft; g ghost. The snare sits a hair late and its room opens to both sides, the ghosts come later still.</summary>
    static void Break(Track t, int bar, string kick, string snare, string hat, double hats = 0.3, string open = null, double room = 1)
    {
        t.Drum(bar, kick, (v, g) => Bap.Kick(t.R, v), "kick", 1, 0, 2); for (int i = 0; i < 16; i++) if (snare[i] != '.')
        {
            bool ghost = snare[i] is 'g' or 'o'; double v = snare[i] switch { 'X' => 1, 'x' => 0.8, 'o' => 0.42, _ => 0.24 } * (1 + 0.06 * t.R.Gauss()), at = t.T(bar, i) + (ghost ? 0.014 : 0.008); t.Add("snare", Bap.Snare(t.R, v, ghost), at, 1, 0.05);
            if (!ghost) for (int side = -1; side <= 1; side += 2) t.Add("snare", Bap.Room(t.R, v), at, 0.62 * room, side * 0.9);
        }
        t.Drum(bar, hat, (v, g) => Ins.Cymbal(t.R, v, 0), "hats", hats, 0.3, 2); if (open != null) t.Drum(bar, open, (v, g) => Ins.Cymbal(t.R, v, 1), "hats", hats * 0.7, 0.3, 2);
    }
    /// <summary>s slides up into the note, d slides down into it, f lets it go at the end, g is a dead note.</summary>
    static void Upright(Track t, int bar, string p, double vel = 0.8) => t.Play(bar, p, n => t.Add("bass", Bap.Upright(t.R, n.Midi[0], n.Is('g') ? 0.05 : n.Dur, n.Vel, n.Is('s') ? -3 : n.Is('d') ? 3 : 0, n.Is('f') ? 7 : 0), n.T), vel, 4, 5);
    /// <summary>Slices from the crate. r electric piano, h horns, a both; up = how far the record is spun up.</summary>
    static void Chops(Track t, int bar, string p, double vel = 0.75, double up = 4, string bus = "chops", double pan = -0.2) => t.Play(bar, p, n => t.Add(bus, Bap.Chop(t.R, n.Midi, n.Dur, n.Vel, n.Is('h') ? 'h' : n.Is('a') ? 'a' : n.Is('r') ? 'r' : 'p', up), n.T, 1, pan), vel, 2, 3);
    static void Flutes(Track t, int bar, string p, double vel = 0.6, int up = 0) => t.Play(bar, p, n => t.Add("flute", Ins.Flute(t.R, n.Midi[0], n.Dur, n.Vel), n.T, 1, -0.25), vel, 8, 6, up);
    static void Koto2(Track t, int bar, string p, double vel = 0.7, int up = 0, double pan = 0.4) => t.Play(bar, p, n => { foreach (double m in n.Midi) t.Add("koto", Ins.Koto(t.R, m, n.Dur, n.Vel, n.Is('v')), n.T, 1, pan); }, vel, 4, 0, up);
    static void Strings(Track t, int bar, string p, double vel = 0.6, double att = 0.09, double cut = 3000, int up = 0) => t.Play(bar, p, n =>
    { foreach (double m in n.Midi) for (int side = -1; side <= 1; side += 2) t.Add("strings", Ins.Pad(t.R, m + side * 0.04, n.Dur, n.Vel, att, cut), n.T, 1, side * 0.75); }, vel, 4, 0, up);
    /// <summary>Scratch fill. Each token is step:kind, kind = f forward, b back, c chirp (there and back), t transform (one stroke cut in three).</summary>
    static void Turntable(Track t, int bar, string p, double g = 1, double midi = 62)
    {
        foreach (string tok in p.Split(' ')) { var q = tok.Split(':'); double s = double.Parse(q[0]), e = t.Step16; var strokes = q[1] switch { "f" => new[] { (e * 1.6, 1.7) }, "b" => new[] { (e * 1.6, -1.8) }, "t" => new[] { (e * 0.5, 1.4), (e * 0.16, 0.0), (e * 0.5, 1.7), (e * 0.16, 0.0), (e * 0.6, 2.0) }, _ => new[] { (e * 0.5, 2.2), (e * 0.5, -2.4) } }; t.Add("scratch", Bap.Scratch(t.R, midi, strokes), t.T(bar, s), g, 0.35); }
    }
    /// <summary>The record itself: hiss, dust, and one tick that comes round with every turn.</summary>
    static void Vinyl(Track t, double g = 1)
    {
        double T = t.N / (double)SR; for (int side = -1; side <= 1; side += 2) { var h = new float[t.N]; for (int i = 0; i < h.Length; i++) h[i] = (float)(t.R.Bi() * 0.012 * g); t.Add("vinyl", h, 0, 1, side); }
        void Tick(double at, double v, double pan) { var o = new float[90]; double f = 1500 + 3500 * t.R.NextDouble(); for (int i = 0; i < o.Length; i++) o[i] = (float)(Math.Sin(2 * Math.PI * f * i / SR) * Math.Exp(-i / 14.0) * v); t.Add("vinyl", o, at, g, pan); }
        for (int i = 0; i < (int)(T * 17); i++) Tick(t.R.NextDouble() * T, 0.06 + 0.3 * Math.Pow(t.R.NextDouble(), 5), t.R.Bi()); int turns = (int)Math.Round(T / 1.8); for (int i = 0; i < turns; i++) Tick((i + 0.37) * T / turns, 0.3, -0.2);
    }
    /// <summary>A warped record: pitch drifts up and down a whole number of times per loop.</summary>
    static void Wow(Track t, string bus, double ms, int cycles)
    {
        foreach (var b in t.Bus(bus)) { var x = (float[])b.Clone(); for (int i = 0; i < b.Length; i++) { double u = 2 * Math.PI * i / t.N, d = i - ms / 1000 * SR * (1.3 + Math.Sin(u * cycles) + 0.3 * Math.Sin(u * (cycles * 3 + 1))) + t.N; int k = (int)d; double f = d - k; b[i] = (float)(x[k % t.N] * (1 - f) + x[(k + 1) % t.N] * f); } }
    }
    static void RapEq(Track t, bool dark = false)
    {
        t.Fx("kick", () => Bap.Dust(30, 5000, 1.2)); t.Fx("snare", () => Bap.Dust(110, dark ? 6500 : 9500, 1.4)); t.Fx("snare", () => Biquad.HighShelf(3500, dark ? 1 : 4).P); t.Fx("hats", () => Bap.Dust(3500, dark ? 7500 : 10500, 1)); t.Fx("bass", () => Biquad.LowPass(2600).P); t.Fx("bass", () => Biquad.Peak(700, 0.8, 5).P);
        t.Fx("chops", () => Bap.Dust(170, dark ? 3200 : 5200, 1.3)); t.Fx("chops", () => Biquad.Peak(1500, 0.8, 3).P); t.Fx("horns", () => Bap.Dust(190, 6000, 1.3)); t.Fx("vinyl", () => Biquad.HighPass(700).P); foreach (string b in new[] { "koto", "flute", "strings", "crowd" }) t.Fx(b, () => Biquad.HighPass(200).P);
        t.Fx("koto", () => Biquad.HighShelf(2500, 4).P); t.Fx("strings", () => Biquad.HighShelf(2500, 5).P);
    }
    static void Claps2(Track t, int bar, string p, double g = 0.6) { for (int side = -1; side <= 1; side += 2) { int s = side; t.Drum(bar, p, (v, x) => Syn.Clap(t.R, v), "crowd", g, s * 0.8, 6, 6); } }

    // ---------- RAP LOUNGE: the back alley at night, 84 BPM, 20 bars. A record somebody forgot to turn off ----------
    static Track RapLounge()
    {
        var t = new Track("music.rap.lounge", 84, 20, 0.2, true, 7401) { Scale = Gmin };
        string[] keys = { "0:Bb3+D4+F4+A4:6r 7:Bb3+D4+F4+A4:2r 11:D4+F4:3r", "0:G3+Bb3+D4+F4:6r 7:G3+Bb3+D4+F4:2r 10:Bb3+D4:4r", "0:Bb3+D4+Eb4+G4:6r 7:Bb3+D4+Eb4+G4:2r 11:Eb4+G4:3r", "0:A3+C4+Eb4+G4:6r 8:C4+Eb4+F#4+Bb4:6r~" };
        string[] bass = { "0:G1:6! 7:D2:1 10:G1:4s", "0:Eb2:6! 7:Bb1:1 10:Eb2:4d", "0:C2:6! 7:G1:1 10:C2:4s", "0:A1:6! 8:D2:4 13:F#1:2~" };
        string[] hum = { "2:D5:2 4:G5:8v", "2:F5:2 4:D5:10v", "2:D5:2 4:G5:4v 8:Bb5:3 11:A5:4", "4:F5:3 8:D5:7v", "2:D5:2 4:G5:8v", "0:Bb4:3 4:C5:3 8:D5:7v", "4:Eb5:4 8:D5:3 11:C5:4", "0:Bb4:5 6:A4:3 10:G4:6v" };
        for (int b = 0; b < 20; b++)
        {
            int q = b % 4; bool drums = b is >= 4 and < 16; Chops(t, b, keys[q], drums ? 0.62 : 0.52, 3); if (b >= 2 && b < 18) Upright(t, b, bass[q], 0.62);
            if (drums) Break(t, b, q % 2 == 0 ? "x......o..x....." : "x......x..o..o..", q == 3 ? "....o..g.g..o.gg" : "....o..g....o..g", "x.o.x.o.x.o.x.oo", 0.3, null, 1.5); else t.Drum(b, "o...o...o...o...", (v, g) => Ins.Cymbal(t.R, v, 0), "hats", 0.3, 0.3, 4);
            if (b is >= 8 and < 16) Flutes(t, b, hum[b - 8], 0.55);
        }
        for (int i = 0; i < 4; i++) { Koto2(t, 4 + i, i % 2 == 0 ? "8:D5:1 9:G5:2 12:A5:3v" : "6:Bb5:1 7:A5:1 8:G5:2 11:D5:4v", 0.5); Koto2(t, 16 + i, Answer[i], 0.5); } Koto2(t, 11, "12:G5:1 13:Bb5:1 14:D6:2", 0.4); Turntable(t, 3, "13:f", 0.5, 57);
        Vinyl(t, 1.2); RapEq(t, true); t.Fx("chops", () => Biquad.LowPass(2800).P); Wow(t, "chops", 1.6, 18); Echo(t, "koto", t.Step16 * 3, 0.35, 3); Echo(t, "flute", t.Step16 * 6, 0.25, 2); Sidechain(t, 0.25, "chops");
        t.Mix("kick", -9, 0.04); t.Mix("snare", -13, 0.3); t.Mix("hats", -20, 0.1); t.Mix("bass", -5, 0.03); t.Mix("chops", -3, 0.2); t.Mix("flute", -8, 0.5); t.Mix("koto", -10, 0.45); t.Mix("scratch", -20, 0.4); t.Mix("vinyl", -23);
        t.Finish(-18, 0.84, 0.45, glue: 1.6); return t;
    }

    // ---------- RAP DUEL (act 1): mic check, 90 BPM, 20 bars. Drums, bass and one slice of piano; everything else has to be earned ----------
    static Track RapDuel()
    {
        var t = new Track("music.rap.duel", 90, 20, 0.2, true, 7402) { Scale = Gmin };
        string[] cut = { "0:Bb3+D4+F4+A4:2! 3:Bb3+D4+F4+A4:1 7:D4+F4+A4+C5:3!", "0:G3+Bb3+D4+F4:2! 3:G3+Bb3+D4+F4:1 7:Bb3+D4+F4+G4:3! 14:A4:1 15:Bb4:1", "0:Bb3+D4+Eb4+G4:2! 3:Bb3+D4+Eb4+G4:1 7:D4+Eb4+G4+Bb4:3!", "0:C4+Eb4+F#4+A4:2!~ 3:C4+Eb4+F#4+A4:1~ 6:C4+Eb4+F#4+Bb4:4!~" };
        for (int b = 0; b < 20; b++)
        {
            int q = b % 4; bool hole = b is >= 12 and < 16, end = b == 19; Upright(t, b, hole ? new[] { "0:G1:2! 3:G1:1 6:Bb1:1 7:C2:3s", "0:G1:2! 3:G1:1 6:F1:1 7:G1:4", "0:G1:2! 3:G1:1 6:Bb1:1 7:D2:3s", "0:D2:2! 2:C2:2 4:A1:2 6:F#1:4f~" }[q] : RapBass[q]);
            if (hole) Break(t, b, q == 3 ? "X.....x........." : "X......x........", q == 3 ? "....X...X.XX.XXX" : "....X..g....X...", "x.x.x.x.x.x.x.x.", 0.28);
            else Break(t, b, end ? "X.x....x........" : q % 2 == 0 ? "X......x..x....." : "X.x....x..X..x..", end ? "....X..g.gX.X.xX" : q % 2 == 0 ? "....X..g.g..X..g" : "....X..g.g.gX.g.", "x.xgx.xox.xgx.x.", 0.3, q == 1 ? "..............x." : null);
            if (b >= 2 && !hole) Chops(t, b, cut[q], b < 4 ? 0.6 : 0.75); if (b is >= 8 and < 12) Chops(t, b, Answer[q], 0.7, 5, "lead", 0.25); if (b >= 16) { Horns(t, b, Answer[q], 0.72, "horns"); if (q == 1) Chops(t, b, "0:Eb3+Bb3+D4+G4:2!h 3:Eb3+Bb3+D4+G4:1h", 0.7, 4, "horns", 0.3); }
        }
        // the empty bars: record on one side, strings of a koto on the other
        Turntable(t, 12, "10:c 11:c 13:f 15:b"); Koto2(t, 13, "8:G5:1! 9:Bb5:1 10:D6:3v 14:C6:2"); Turntable(t, 14, "10:t 13:c 14:c"); Koto2(t, 15, "0:D6:1! 1:C6:1 2:Bb5:1 3:A5:1 4:G5:2 6:Eb5:2v"); Turntable(t, 3, "12:c 13:c 14:f"); Turntable(t, 7, "8:t 12:f 14:b"); Turntable(t, 19, "8:c 9:c 12:t");
        Koto2(t, 5, "10:D6:1 11:Bb5:1 12:G5:3v", 0.55); Koto2(t, 10, "14:G5:1 15:A5:1", 0.5); Crash(t, 4, 0, 0.3); Crash(t, 16, 0, 0.35);
        Vinyl(t); RapEq(t); t.Fx("lead", () => Bap.Dust(250, 5200, 1.3)); Wow(t, "chops", 0.8, 21); Echo(t, "koto", t.Step16 * 3, 0.32, 3); Echo(t, "lead", t.Step16 * 3, 0.2, 2); Sidechain(t, 0.35, "chops", "bass"); Hush(t, 0.1, 3.9, -3, "kick", "snare", "bass");
        t.Fx("drums", () => Biquad.LowPass(8500).P); t.Mix("drums", -17, 0.1); t.Mix("kick", -7.5, 0.03); t.Mix("snare", -3, 0.1); t.Mix("hats", -12.5, 0.06); t.Mix("bass", -6, 0.02); t.Mix("chops", -5, 0.12); t.Mix("lead", -5.5, 0.25); t.Mix("horns", -5, 0.22); t.Mix("koto", -6, 0.3); t.Mix("scratch", -11, 0.15); t.Mix("vinyl", -26);
        t.Finish(-15, 0.74, 0.4, glue: 1.8); return t;
    }

    // ---------- RAP CYPHER (act 2): one spotlight, 90 BPM, 12 bars. Drums and bass ask; the second half of every other bar is empty, and that is yours ----------
    static Track RapCypher()
    {
        var t = new Track("music.rap.cypher", 90, 12, 0.22, true, 7403) { Scale = Gmin };
        string[] ask = { "0:G1:2! 2:G1:1g 3:G1:2 6:Bb1:1 7:C2:1 8:D2:3s 12:C2:1 13:Bb1:1 14:G1:2", "0:G1:3! 3:F1:1 4:G1:4f", "0:G1:2! 2:G1:1g 3:G1:2 6:Bb1:1 7:C2:1 8:F2:3s 12:D2:1 13:C2:1 14:Bb1:2", "0:C2:2! 2:Bb1:1 3:G1:5f" };
        for (int b = 0; b < 12; b++)
        {
            int q = b % 4; bool hole = b % 2 == 1; Upright(t, b, ask[q], 0.88);
            Break(t, b, hole ? "X..x............" : b >= 8 ? "X.x...xx..X..x.." : "X......x..X..x..", hole ? "....X..........." : b >= 4 ? "....X..g.g.gX..g" : "....X..g....X..g", hole ? "x.x.x..........." : "x.xgx.xgx.xgx.xo", 0.3, null, 1.3);
            if (hole) { t.Drum(b, "........o.....o.", (v, g) => Ins.Block(q == 1 ? 690 : 820, v, 0.02), "hats", 0.35, -0.5); if (b >= 4) Claps2(t, b, b >= 8 ? "............x.x." : "............x...", 0.7); Turntable(t, b, q == 1 ? "14:c" : "13:c 14:f", 0.8); } // fingers and a pickup lead back in
        }
        Vinyl(t, 1.4); RapEq(t); Sidechain(t, 0.3, "bass");
        t.Mix("kick", -5, 0.08); t.Mix("snare", -1, 0.3); t.Mix("hats", -11, 0.25); t.Mix("bass", -3, 0.05); t.Mix("scratch", -10, 0.4); t.Mix("crowd", -13, 0.6); t.Mix("vinyl", -24);
        t.Finish(-15, 0.86, 0.35, glue: 1.8); return t;
    }

    // ---------- RAP EXPRESS (act 3): the roof of a train, 94 BPM, 20 bars. The rails are the hi-hats and nothing ever sits down ----------
    static Track RapExpress()
    {
        var t = new Track("music.rap.express", 94, 20, 0.16, true, 7404) { Scale = Gmin + " Ab" };
        void Rails(int b, double g) { foreach (double s in new[] { 0, 0.55, 4, 4.55, 6, 8, 8.55, 11, 12, 12.55, 14, 15 }) t.Add("rails", Bap.Rail(t.R, (s % 1 == 0 ? 0.9 : 0.6) * (1 + 0.1 * t.R.Bi()), s % 4 < 1 ? 1 : 1.25), t.T(b, s), g, ((int)s / 4 % 2 == 0 ? -1 : 1) * 0.45); }
        string[] run = { "0:G1:1! 2:G1:1 3:G1:1 4:Bb1:1 6:G1:1 7:D2:2s 9:G1:1 10:F1:1 12:G1:1! 14:Bb1:1 15:B1:1~", "0:C2:1! 2:C2:1 3:C2:1 4:Eb2:1 6:C2:1 7:G2:2s 9:C2:1 10:Bb1:1 12:A1:1! 14:Ab1:2", "0:G1:1! 2:G1:1 3:G1:1 4:Bb1:1 6:G1:1 7:F2:2s 9:D2:1 10:Bb1:1 12:G1:1! 14:F1:1 15:E1:1~", "0:Eb2:1! 2:Eb2:1 3:D2:1 4:Eb2:1 6:Bb1:1 7:Eb2:2 9:D2:1! 10:D2:1 12:C2:1 13:A1:1 14:F#1:2~" };
        string[] stab = { "2:Bb3+D4+G4:1! 7:Bb3+D4+G4:1 11:C4+Eb4+Ab4:1!", "2:C4+Eb4+G4:1! 7:C4+Eb4+G4:1 13:C4+Eb4+Ab4:2!", "2:Bb3+D4+G4:1! 7:Bb3+D4+G4:1 11:C4+Eb4+Ab4:1! 14:Bb3+D4+G4:1", "0:Bb3+Eb4+G4:1! 6:Bb3+Eb4+G4:1! 9:C4+F#4+A4:2!~ 13:C4+F#4+A4:2!~" };
        string[] chase = { "0:D5:1 1:F5:1 2:G5:2! 6:D5:1 7:F5:1 8:G5:2! 12:D5:1 13:F5:1 14:G5:2!", "0:Ab5:3!v 4:G5:2 6:F5:2 8:Eb5:2 10:D5:4v", "0:D5:1 1:F5:1 2:G5:2! 6:F5:1 7:G5:1 8:Bb5:2! 12:G5:1 13:Bb5:1 14:C6:2!", "0:Bb5:3!v 4:A5:2 6:G5:2 8:F#5:3!~ 12:D5:4v" };
        for (int b = 0; b < 20; b++)
        {
            int q = b % 4; bool tunnel = b is >= 8 and < 12, late = b >= 12; Rails(b, 1); Upright(t, b, run[q], 0.8);
            Break(t, b, tunnel ? "X...x...X...x..." : q % 2 == 0 ? "X..x..xx..X..x.." : "X.x..xx..xX..x..", b == 11 ? "X.X.X.X.XXXXXXXX" : tunnel ? "............X..." : q == 3 ? "....X.g..g.gX.xX" : "....X.g..g..X.gg", late ? "g.x.g.x.g.x.g.x." : NoHat, 0.3);
            if (!tunnel) Chops(t, b, stab[q].Replace("! ", "!h ").Replace(":1 ", ":1h "), 0.75, 5, "horns", 0.25); if (b is >= 4 and < 8 || b >= 16) Koto2(t, b, chase[q], 0.75); if (b >= 16) Horns(t, b, Answer[q], 0.7, "horns");
            if (tunnel) Strings(t, b, "0:G4:1 2:G4:1 4:Ab4:1 6:G4:1 8:G4:1 10:Ab4:1 12:Bb4:1 14:Ab4:1", 0.45 + 0.1 * q, 0.015, 1800 + 700 * q, q >= 2 ? 12 : 0); else if (late) Strings(t, b, new[] { "0:D5+G5:15", "0:Eb5+G5:15", "0:D5+Bb5:15", "0:Eb5+G5:8 8:D5+F#5:8~" }[q], 0.5, 0.2);
        }
        foreach (int b in new[] { 0, 12 }) for (int k = 0; k < 4; k++) for (int side = -1; side <= 1; side += 2) t.Add("whistle", Ins.Brass(t.R, new[] { 62.0, 67, 70, 76 }[k] + side * 0.06, k == 3 && b == 0 ? 1.1 : 1.3, 0.7, false, true), t.T(b, 0), 1, side * 0.6); // the train's own horn, a chord nobody resolves
        Turntable(t, 3, "8:c 9:c 12:t"); Turntable(t, 7, "12:c 13:c 14:c 15:c"); Turntable(t, 15, "4:t 12:f 14:b"); Turntable(t, 19, "10:c 12:c 13:c 14:t"); foreach (int b in new[] { 0, 12 }) Crash(t, b, 0, 0.4); Crash(t, 16, 0, 0.3); Koto2(t, 13, "8:G5:1 9:Bb5:1 10:C6:1 11:D6:4v", 0.6);
        Vinyl(t, 0.7); RapEq(t); t.Fx("whistle", () => Biquad.HighPass(250).P); t.Fx("rails", () => Biquad.HighPass(900).P); t.Fx("drums", () => Biquad.LowPass(9500).P); Echo(t, "koto", t.Step16 * 3, 0.25, 2); Sidechain(t, 0.35, "bass", "strings"); Hush(t, 8, 11.9, -5, "bass", "kick", "rails");
        t.Mix("kick", -7.5, 0.03); t.Mix("snare", -4, 0.12); t.Mix("hats", -17, 0.05); t.Mix("rails", -8.5, 0.12); t.Mix("drums", -15, 0.1); t.Mix("bass", -6.5, 0.02); t.Mix("horns", -4.5, 0.15); t.Mix("koto", -4.5, 0.22); t.Mix("strings", -8, 0.3); t.Mix("whistle", -13, 0.5); t.Mix("scratch", -10, 0.12); t.Mix("vinyl", -30);
        t.Finish(-15, 0.76, 0.35, glue: 1.9); return t;
    }

    // ---------- RAP RING (act 4): 90 BPM, 20 bars. Everybody came ----------
    static Track RapRing()
    {
        var t = new Track("music.rap.ring", 90, 20, 0.2, true, 7405) { Scale = Gmin };
        string[] brass = { "0:G3+Bb3+D4+G4:2!h 3:G3+Bb3+D4+G4:1h 6:F3+Bb3+D4+F4:1h", "0:Eb3+G3+Bb3+D4:2!h 3:Eb3+G3+Bb3+D4:1h", "0:C4+Eb4+G4+Bb4:2!h 3:C4+Eb4+G4+Bb4:1h 6:C4+Eb4+G4+Bb4:1h", "0:C4+D4+F#4+A4:2!h~ 3:C4+D4+F#4+A4:1h~ 8:C4+Eb4+F#4+Bb4:1!h~ 10:C4+Eb4+F#4+A4:3!h~" };
        string[] low = { "2:D4:1 3:F4:1 4:G4:4! 8:F4:2 10:D4:3", "6:Bb3:1 7:C4:1 8:D4:6", "2:D4:1 3:F4:1 4:G4:4! 8:Bb4:2 10:A4:3 13:F4:2", "2:G4:2 4:Eb4:2 6:D4:2 8:Bb3:2 10:A3:1 11:G3:5" };
        for (int b = 0; b < 20; b++)
        {
            int q = b % 4; bool intro = b < 4, sing = b is >= 12 and < 16, top = b >= 16;
            if (intro) { Break(t, b, "X.....x.X.......", b == 3 ? "....X...X.XXxXXX" : "....X.......X...", "x...x...x...x...", 0.3, null, 1.5); Crowd(t, b, q % 2 == 0 ? "8:G4:1.5! 12:G4:2!" : "8:G4:1.5! 11:Bb4:1.5! 14:G4:1.5!", 2, 0.9, 10); Upright(t, b, q % 2 == 0 ? "0:G1:4! 6:G1:2" : "0:Eb2:4! 6:D2:2", 0.8); Chops(t, b, brass[q], 0.8, 4, "horns", 0.2); }
            else if (sing) { Break(t, b, "X.....x.X.......", b == 15 ? "....X...X.X.XXXX" : NoHat, NoHat, 0.3); Claps2(t, b, "....X.......X...", 1); Crowd(t, b, low[q], q == 3 ? 1 : 0, 0.9, 12); Upright(t, b, RapBass[q], 0.6); Koto2(t, b, q % 2 == 0 ? "13:D5:1 14:G5:2v" : "1:Bb5:1 2:A5:1 3:G5:2v", 0.55); }
            else
            {
                Break(t, b, q % 2 == 0 ? "X..x...x..X....." : "X.x....x..X..x.x", b is 11 or 19 ? "....X..g.gX.XxXX" : "....X..g.g.gX..g", "xgxgxgxoxgxgxgx.", 0.3, "..............x."); Claps2(t, b, "....x.......x...", 0.8); Upright(t, b, RapBass[q], 0.85); Chops(t, b, brass[q], 0.8, 4, "horns", 0.2); Chops(t, b, $"7:{RapChord[q]}:2 11:{RapChord[q]}:1 14:{RapChord[q]}:2", 0.7);
                if (b >= 8) Horns(t, b, Answer[q], 0.78, "lead"); if (top) { Horns(t, b, AnswerLow[q], 0.65, "lead"); Crowd(t, b, low[q], 0, 0.8, 10); } else Crowd(t, b, q % 2 == 1 ? "0:G4:1.5! 3:G4:1.5!" : "12:G4:2!", 2, 0.85, 10);
            }
        }
        Turntable(t, 5, "8:c 9:c 11:f 13:b"); Turntable(t, 7, "8:t 12:c 13:c 14:c"); Turntable(t, 11, "8:c 10:c 12:t"); Turntable(t, 15, "8:t 12:f 14:b"); Turntable(t, 19, "12:t"); foreach (int b in new[] { 4, 8, 16 }) Crash(t, b, 0, 0.4); Crash(t, 0, 0, 0.3); Crash(t, 12, 0, 0.25);
        Vinyl(t, 0.8); RapEq(t); t.Fx("lead", () => Bap.Dust(190, 7000, 1.2)); t.Fx("drums", () => Biquad.LowPass(9500).P); Sidechain(t, 0.38, "bass", "chops", "horns");
        t.Mix("kick", -4.5, 0.05); t.Mix("snare", -3, 0.18); t.Mix("hats", -13, 0.08); t.Mix("drums", -15, 0.15); t.Mix("bass", -4.5, 0.02); t.Mix("chops", -11, 0.12); t.Mix("horns", -6.5, 0.18); t.Mix("lead", -6, 0.25); t.Mix("koto", -10, 0.35); t.Mix("crowd", -6, 0.4); t.Mix("scratch", -11, 0.15); t.Mix("vinyl", -30);
        t.Finish(-15, 0.84, 0.35, glue: 1.8); return t;
    }

    // ---------- RAP VERSE (act 5): 92 BPM, 24 bars. The whole tune at last, with strings and koto, and nobody holds anything back ----------
    static Track RapVerse()
    {
        var t = new Track("music.rap.verse", 92, 24, 0.2, true, 7406) { Scale = Gmin };
        string[] sweep = { "0:G4+Bb4+D5:7 8:A4+D5+F5:7", "0:G4+Bb4+Eb5:7 8:F4+Bb4+D5:7", "0:G4+C5+Eb5:7 8:Bb4+Eb5+G5:7", "0:A4+C5+Eb5:7 8:A4+D5+F#5:7~" }, chug = { "0:G3+D4:2! 3:G3+D4:1 6:G3+D4:1 8:G3+D4:1 10:F3+D4:2!", "0:Eb3+Bb3:2! 3:Eb3+Bb3:1 6:Eb3+Bb3:1 8:Eb3+Bb3:1 10:D3+Bb3:2!", "0:C3+G3:2! 3:C3+G3:1 6:C3+G3:1 8:C3+G3:1 10:Eb3+Bb3:2!", "0:D3+A3:2! 3:D3+A3:1 6:D3+A3:1 8:D3+A3:1 10:D3+C4:2! 13:F#3+C4:2!~" };
        string[] ripple = { "0:G4:1 1:Bb4:1 2:D5:1 3:G5:1 6:A5:1 7:G5:1 9:D5:1 10:Bb4:1 12:D5:1 13:G5:1 14:Bb5:2", "0:G4:1 1:Bb4:1 2:Eb5:1 3:G5:1 6:Bb5:1 7:G5:1 9:Eb5:1 10:Bb4:1 12:D5:1 13:F5:1 14:Bb5:2", "0:G4:1 1:C5:1 2:Eb5:1 3:G5:1 6:Bb5:1 7:G5:1 9:Eb5:1 10:C5:1 12:Eb5:1 13:G5:1 14:C6:2", "0:A4:1 1:D5:1 2:F#5:1~ 3:A5:1 6:C6:1 7:A5:1 9:F#5:1~ 10:D5:1 12:Eb5:1 13:F#5:1~ 14:A5:2" };
        string[] big = { "0:G1:3! 3:G1:1 6:G1:1 7:D2:1 8:F2:2s 10:G1:3 13:F1:1 14:F#1:2~", "0:Eb2:3! 3:Eb2:1 6:Bb1:1 7:Eb2:3s 10:D2:3 13:Bb1:1 14:D2:2", "0:C2:3! 3:C2:1 6:G1:1 7:C2:1 8:Eb2:2s 10:C2:3 13:Bb1:1 14:C2:2", "0:D2:3! 3:D2:1 6:A1:1 7:D2:3s 10:C2:2 12:A1:2 14:F#1:2~" };
        for (int b = 0; b < 24; b++)
        {
            int q = b % 4; bool vow = b < 4, still = b is >= 12 and < 16, last = b >= 16; string c = RapChord[q];
            if (vow)
            { // the oath: koto and strings, the drum only marks the ground
                Koto2(t, b, Answer[q], 0.85); Koto2(t, b, $"0:{new[] { "G3", "Eb3", "C3", "D3" }[q]}:4!", 0.7, 0, -0.3); Strings(t, b, sweep[q], 0.4 + 0.09 * q, 0.25, 1700 + 500 * q); Upright(t, b, $"0:{new[] { "G1", "Eb2", "C2", "D2" }[q]}:12!", 0.75); Break(t, b, q < 2 ? "X..............." : "X.......x.......", q == 3 ? "....X...X.X.XXXX" : q == 2 ? "....X.......X..." : NoHat, q == 0 ? NoHat : "x...x...x...x...", 0.25, null, 1.4);
            }
            else if (still)
            { // one breath: flute and bass, the record answering
                Flutes(t, b, Answer[q], 0.8); Upright(t, b, RapBass[q], 0.8); Break(t, b, "X......x........", q == 3 ? "....X.X.X.XXXXXX" : "....X..g....X...", "x.x.x.x.x.x.x.x.", 0.25); Strings(t, b, sweep[q], 0.35 + 0.1 * q, 0.3, 1500 + 700 * q); Turntable(t, b, new[] { "13:c 14:c", "0:f 2:b 4:c", "15:c", "0:t 4:c 5:c" }[q]);
            }
            else
            {
                Break(t, b, last ? (q % 2 == 0 ? "X..x..xx..X..x.." : "X.x...xx.xX..x..") : q % 2 == 0 ? "X..x...x..X....." : "X.x....x..X..x..", b is 11 or 23 ? "....X..g.gX.XxXX" : "....X..g.g.gX.gg", "xgxgxgxoxgxgxgx.", 0.32, last ? "..x...x...x...x." : "..............x."); if (last) Claps2(t, b, "....x.......x...", 0.8); Upright(t, b, big[q], 0.88);
                Strings(t, b, chug[q], 0.75, 0.012, 3400); Strings(t, b, sweep[q], last ? 0.55 : 0.4, 0.15, 3600, last ? 12 : 0); Chops(t, b, $"0:{c}:2! 3:{c}:1 7:{c}:2! 11:{c}:1", 0.75); Koto2(t, b, last ? Answer[q] : ripple[q], last ? 0.85 : 0.6, last ? 12 : 0);
                if (b >= 8) Horns(t, b, Answer[q], 0.82, "lead"); else if (q == 3) Turntable(t, b, "8:t 12:c 13:c 14:f"); if (last) { Horns(t, b, AnswerLow[q], 0.7, "lead"); Koto2(t, b, ripple[q], 0.5, 0, -0.45); Crowd(t, b, q % 2 == 1 ? "0:D4:5! " : "12:G4:3!", q % 2 == 1 ? 1 : 2, 0.85, 10); if (b >= 20) Chops(t, b, $"0:{c}:2!h 6:{c}:1h 10:{c}:2!h", 0.75, 4, "horns", 0.3); }
            }
        }
        foreach (int b in new[] { 4, 8, 16, 20 }) Crash(t, b, 0, 0.42); Crash(t, 0, 0, 0.3); Turntable(t, 23, "8:c 9:c 10:c 12:t 14:b"); Turntable(t, 11, "12:t"); foreach (int b in new[] { 4, 16 }) t.Add("boom", Dub.Sub(31, 1.6, 1, 17, 0.7), t.T(b, 0));
        Vinyl(t, 0.7); RapEq(t); t.Fx("lead", () => Bap.Dust(190, 7500, 1.2)); t.Fx("drums", () => Biquad.LowPass(10000).P); Echo(t, "koto", t.Step16 * 3, 0.22, 2); Echo(t, "flute", t.Step16 * 3, 0.25, 3); Sidechain(t, 0.38, "bass", "chops", "strings"); Hush(t, 0.1, 3.8, -4, "kick", "snare", "strings");
        t.Mix("kick", -4.5, 0.04); t.Mix("snare", -3, 0.16); t.Mix("hats", -12, 0.08); t.Mix("drums", -14, 0.15); t.Mix("bass", -4, 0.02); t.Mix("boom", -12); t.Mix("chops", -12, 0.12); t.Mix("horns", -10, 0.18); t.Mix("lead", -4.5, 0.24); t.Mix("koto", -5.5, 0.26); t.Mix("strings", -6, 0.28); t.Mix("flute", -6, 0.4); t.Mix("crowd", -13, 0.4); t.Mix("scratch", -11, 0.15); t.Mix("vinyl", -31);
        t.Finish(-15, 0.82, 0.32, glue: 1.8); return t;
    }
}

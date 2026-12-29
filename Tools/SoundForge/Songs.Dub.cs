using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Music for Bass Peacock: F minor, 140 BPM in half time, snare on three. One strutting hook (F, C, F, and a proud look up to A flat) is hummed in the lounge, held back in the duel,
/// taken away in the dark, played by a music box and then backwards among the mirrors, and shouted by the whole field at the end.
/// Every track climbs, holds its breath for one beat of real silence, and drops. The sub is a bare sine on its own bus; everything that growls stays above 110 Hz.
/// </summary>
public static partial class Songs
{
    const string Fmin = "F G Ab Bb C Db Eb", FminDark = "F Gb G Ab Bb C Db Eb E";
    static readonly string[] Hook = { "0:F5:3! 3:C5:3 6:F5:2 8:Ab5:6v 14:G5:2", "0:F5:3! 3:C5:3 6:Db5:2 8:C5:7v", "0:F5:3! 3:C5:3 6:F5:2 8:Bb5:4 12:Ab5:4", "0:G5:6!v 6:Eb5:2 8:C5:7v" };
    static readonly string[] HookLow = { "0:C5:3! 3:Ab4:3 6:C5:2 8:F5:6v 14:Eb5:2", "0:Db5:3! 3:Ab4:3 6:Bb4:2 8:Ab4:7v", "0:Db5:3! 3:Ab4:3 6:Db5:2 8:F5:4 12:F5:4", "0:Eb5:6!v 6:C5:2 8:G4:7v" };
    static readonly string[] DubChord = { "F3 Ab3 C4 G4", "F3 Ab3 C4 Eb4", "F3 Bb3 Db4 C4", "G3 Bb3 C4 Eb4" }, DubRoot = { "F1", "Db2", "Bb1", "C2" };

    // ---------- players ----------
    /// <summary>
    /// Bass line with its sub. Wobbles per beat: q 1, e 2, t 3, s 4, x 6. u opens, d snaps shut, neither holds. y growls instead, h plays the dirty layer an octave up, n leaves out the sub.
    /// </summary>
    static void Wubs(Track t, int bar, string p, double vel = 0.85, double hi = 2600, double q = 2.2, double lo = 150) => t.Play(bar, p, n =>
    {
        double rate = n.Is('q') ? 1 : n.Is('e') ? 2 : n.Is('t') ? 3 : n.Is('s') ? 4 : n.Is('x') ? 6 : 0, dur = n.Dur, m = n.Midi[0] + (n.Is('h') ? 12 : 0);
        Func<double, double> open = rate > 0 ? Dub.Wobble(rate * t.Bpm / 60) : n.Is('u') ? x => Math.Pow(Clamp(x / dur, 0, 1), 1.3) : n.Is('d') ? x => Math.Exp(-x / 0.17) : x => 0.6 + 0.25 * Math.Exp(-x / 0.06);
        for (int side = -1; side <= 1; side += 2) t.Add("wub", n.Is('y') ? Dub.Growl(m + side * 0.05, dur, n.Vel * 1.5, open, 5, 1 + side * 0.04) : Dub.Wub(m, dur, n.Vel, open, lo, hi, q, 0.006 + side * 0.002), n.T, 1, side * 0.45);
        if (!n.Is('n')) t.Add("sub", Dub.Sub(Deep(n.Midi[0]), dur, n.Vel), n.T);
    }, vel, 0);
    static double Deep(double m) { while (m > 40) m -= 12; while (m < 29) m += 12; return m; }
    static void SubLine(Track t, int bar, string p, double vel = 0.8) => t.Play(bar, p, n => t.Add("sub", Dub.Sub(Deep(n.Midi[0]), n.Dur, n.Vel), n.T), vel, 0);
    static void WideSnare(Track t, int bar, double step, double vel, double pitch = 1, double tail = 0.16) { for (int side = -1; side <= 1; side += 2) t.Add("snare", Dub.Snare(t.R, vel, pitch, tail), t.T(bar, step), 1, side * 0.9); }
    /// <summary>Half-time kit. X and x in the snare line are the big snare, o and g light taps.</summary>
    static void Half(Track t, int bar, string kick, string snare, string hat, double hats = 0.3, string open = null)
    {
        t.Drum(bar, kick, (v, g) => Dub.Kick(t.R, v), "kick", 1, 0, 0); for (int i = 0; i < 16; i++) if (snare[i] is 'X' or 'x') WideSnare(t, bar, i, snare[i] == 'X' ? 1 : 0.7); else if (snare[i] != '.') t.Add("snare", Ins.Snare(t.R, snare[i] == 'o' ? 0.4 : 0.22, false, true), t.T(bar, i), 1, 0.2);
        t.Drum(bar, hat, (v, g) => Ins.Cymbal(t.R, v, 0), "hats", hats, 0.35, 1); if (open != null) t.Drum(bar, open, (v, g) => Ins.Cymbal(t.R, v, 1), "hats", hats * 0.8, -0.3, 1);
    }
    /// <summary>The climb: a snare roll that doubles its speed twice, a rising tone and rising noise. The last beat stays empty for <see cref="Breath"/>.</summary>
    static void Build(Track t, int bar, int bars, double g = 1, double from = 53, double to = 77, bool snares = true)
    {
        double end = bars * 16 - 4, len = t.T(bar, end) - t.T(bar, 0); if (snares) for (double s = 0; s < end;) { double u = s / end; WideSnare(t, bar, s, g * (0.22 + 0.6 * u * u), 0.9 + 0.75 * u, 0.05 + 0.03 * u); s += u < 0.4 ? 4 : u < 0.68 ? 2 : u < 0.88 ? 1 : 0.5; }
        for (int side = -1; side <= 1; side += 2)
        {
            var o = new float[(int)(len * SR)]; double a = 0.2 + side * 0.1, b = 0.6; var lp = new Svf(); var nf = new Svf(); for (int i = 0; i < o.Length; i++)
            {
                double u = i / (double)o.Length, f = Hz(from + (to - from) * Math.Pow(u, 1.5)), w = 0.6 + 0.4 * Math.Cos(2 * Math.PI * (u * bars * 4 + u * u * bars * 8)); lp.P(Syn.Saw(ref a, f * (1 + side * 0.003)) + Syn.Saw(ref b, f * 1.5), 300 + 5200 * u * u, 1.4); nf.P(t.R.Bi(), 500 * Math.Pow(14, u), 1.3);
                o[i] = (float)((lp.Low * 0.3 * w + nf.Band * 0.6 * u) * (0.15 + 0.85 * u * u) * Math.Min(1, (1 - u) * 120));
            }
            t.Add("rise", o, t.T(bar, 0), g, side * 0.8);
        }
    }
    /// <summary>One beat of true silence before a drop. Run after Finish, so not even the room keeps ringing.</summary>
    static Track Breath(Track t, params int[] drops)
    {
        foreach (int bar in drops)
        {
            int z = (int)(t.T(bar, 0) * SR) - 48, a = (int)(t.T(bar, -4) * SR), fade = (int)(0.035 * SR);
            for (int i = a; i < z + 48; i++) { double g = i < a + fade ? 0.5 + 0.5 * Math.Cos(Math.PI * (i - a) / fade) : i < z ? 0 : (i - z) / 48.0; int k = ((i % t.N) + t.N) % t.N; t.L[k] *= (float)g; t.Rt[k] *= (float)g; }
        }
        return t;
    }
    /// <summary>First hit of a drop: crash, a falling sub and air blown out of the speakers.</summary>
    static void Impact(Track t, int bar, double g = 1)
    {
        Crash(t, bar, 0, 0); t.Add("hats", Ins.Cymbal(t.R, 1, 2), t.T(bar, 0), 0.5 * g, -0.5); t.Add("hats", Ins.Cymbal(t.R, 1, 2), t.T(bar, 0), 0.5 * g, 0.5); var o = new float[(int)(1.2 * SR)]; var f = new Svf();
        for (int i = 0; i < o.Length; i++) { double x = i / (double)SR; f.P(t.R.Bi(), 5000 * Math.Exp(-x / 0.35) + 200, 0.7); o[i] = (float)(f.Band * Math.Exp(-x / 0.3) * Math.Min(1, (1.2 - x) * 8)); } t.Add("rise", o, t.T(bar, 0), 0.8 * g);
    }
    /// <summary>The kick (and the snare a little) push the other buses down, read from the drums themselves.</summary>
    static void Sidechain(Track t, double depth, params string[] names)
    {
        var k = t.Bus("kick")[0]; double max = k.Max(v => Math.Abs(v)) + 1e-9, e = 0, dec = Math.Exp(-1 / (0.075 * SR)); var g = new float[t.N];
        for (int pass = 0; pass < 2; pass++) for (int i = 0; i < t.N; i++) { double v = Math.Min(1, Math.Abs(k[i]) / max * 1.4); e += v > e ? (v - e) * 0.02 : 0; e *= v > e ? 1 : dec; g[i] = (float)(1 - depth * e); }
        foreach (string n in names) { var b = t.Bus(n); for (int i = 0; i < t.N; i++) { b[0][i] *= g[i]; b[1][i] *= g[i]; } }
    }
    static void Cries(Track t, int bar, string p, double vel = 0.75, string bus = "lead", double pan = 0, int up = 0) => t.Play(bar, p, n =>
    { for (int side = -1; side <= 1; side += 2) t.Add(bus, Dub.Cry(t.R, n.Midi[0], n.Dur + 0.01, n.Vel, n.Is('c') ? 5 : 1.6, n.Is('c') ? 7 : 0, n.Is('v')), n.T, 0.7, Clamp(pan + side * 0.5, -1, 1)); }, vel, 1, 0, up);
    static void Boxes(Track t, int bar, string p, double vel = 0.7, int up = 0, string bus = "box", double decay = 0.75) => t.Play(bar, p, n => { foreach (double m in n.Midi) t.Add(bus, Dub.Box(t.R, m, n.Vel, decay), n.T, 1, 0.55 * Math.Sin(m * 1.9)); }, vel, 3, 0, up);
    /// <summary>The same notes as swells that end where the note would begin.</summary>
    static void Mirrored(Track t, int bar, string p, double vel = 0.5, int up = 0) => t.Play(bar, p, n => { foreach (double m in n.Midi) { var s = Dub.Reverse(Dub.Box(t.R, m, n.Vel, 0.3)); t.Add("mirror", s, n.T - s.Length / (double)SR, 1, -0.55 * Math.Sin(m * 1.9)); } }, vel, 0, 0, up);
    static void Wide(Track t, int bar, string chord, string rhythm, double len, double cut = 3800, double vel = 0.7, int up = 0)
    { var m = M(chord); for (int i = 0; i < 16; i++) if (rhythm[i] != '.') foreach (double x in m) for (int side = -1; side <= 1; side += 2) t.Add("chord", Syn.Stab(t.R, x + up, len * t.Step16, vel * (rhythm[i] == 'X' ? 1 : 0.75), cut), t.T(bar, i), 1, side * 0.8); }
    static void Chant(Track t, int bar, string rhythm, double midi = 60, double g = 0.8)
    { for (int i = 0; i < 16; i++) if (rhythm[i] != '.') for (int k = 0; k < 9; k++) t.Add("crowd", Ins.Shout(t.R, midi + new[] { 0, -12, 7 }[k % 3] + t.R.Gauss() * 0.25, 0.16, 0.7, 2), t.T(bar, i) + 0.012 * t.R.NextDouble(), g, -0.9 + 0.225 * k); }
    static void Claps(Track t, int bar, string p, double g = 0.6) => t.Drum(bar, p, (v, x) => Syn.Clap(t.R, v), "snare", g, 0.2, 3);
    static string Backwards(string bar) => string.Join(" ", bar.Split(' ').Select(n => { var p = n.Split(':'); int len = int.Parse(new string(p[2].TakeWhile(char.IsDigit).ToArray())); return (int.Parse(p[0]) + len, p[1], len); }).Reverse().Select(n => $"{16 - n.Item1}:{n.Item2}:{n.len}"));
    static void DubEq(Track t, params string[] tops)
    {
        t.Fx("sub", () => Biquad.LowPass(130).P); t.Fx("wub", () => Biquad.HighShelf(900, 7).P); t.Fx("wub", () => Biquad.Peak(2700, 0.9, -3).P); t.Fx("hats", () => Biquad.HighShelf(6000, 5).P); t.Fx("snare", () => Biquad.HighPass(140).P); t.Fx("snare", () => Biquad.HighShelf(5000, 5).P); // the dip at 2.5 kHz is where the warnings speak
        foreach (string b in tops) t.Fx(b, () => Biquad.HighPass(190).P);
    }

    // ---------- DUB LOUNGE: velvet, 32 bars. The drop is only a warm floor under the room ----------
    static Track DubLounge()
    {
        var t = new Track("music.dub.lounge", 140, 32, 0, true, 7301) { Scale = Fmin };
        string[] keys = { "0:F3+Ab3+C4+G4:12 14:C4+Eb4:2", "0:Db3+Ab3+C4+F4:12 13:Ab3+Eb4:3", "0:Bb2+Ab3+Db4+F4:12 14:C4+F4:2", "0:C3+Bb3+Eb4+G4:10 12:Bb3+D4:4~" };
        string[] hum = { "0:F4:6 6:C4:4 12:F4:4", "0:Ab4:11v 12:G4:4", "0:F4:6 6:C4:4 12:Db4:4", "0:C4:14v", "0:F4:6 6:C4:4 12:F4:4", "0:Bb4:7v 8:Ab4:7v", "0:G4:7v 8:Eb4:7", "0:C4:14v" };
        for (int b = 0; b < 32; b++)
        {
            int q = b % 4; bool floor = b >= 12, climb = b is >= 8 and < 12, rest = b >= 28; Keys(t, b, b == 11 ? "0:C3+Bb3+Eb4+G4:10" : keys[q], climb ? 0.5 : 0.62); if (b % 2 == 0) Pads(t, b, new[] { "0:F3+C4+Eb4:27", "0:Bb2+F3+Db4:27" }[b / 2 % 2], climb ? 700 + 500 * (b - 8) : 900, 0.9, 0.6);
            if (!climb) SubLine(t, b, floor && !rest ? new[] { "0:F1:6 7:F1:2 10:C2:5", "0:Db2:6 7:Db2:2 11:Ab1:4", "0:Bb1:6 7:Bb1:2 10:F1:5", "0:C2:6 8:C2:3 12:Bb1:3" }[q] : $"0:{DubRoot[q]}:12", 0.7);
            if (floor && !rest) { Wubs(t, b, new[] { "0:F2:7qn 10:C2:5en", "0:Db2:7qn 11:Ab1:4en", "0:Bb1:7qn 10:F2:5tn", "0:C2:7qn 12:Bb1:3un" }[q], 0.55, 850, 1.3); t.Drum(b, q % 2 == 0 ? "x.........o....." : "x.....o.........", (v, g) => Dub.Kick(t.R, v), "kick", 1, 0, 0); WideSnare(t, b, 8, 0.6, 1.05, 0.1); }
            t.Drum(b, b < 4 || rest ? "g...g...g...g..." : "o.g.o.ggo.g.o.g.", (v, g) => Ins.Shaker(t.R, v), "hats", 0.6, 0.4, 5); if (b is (>= 4 and < 8) or (>= 20 and < 28)) Cries(t, b, hum[b % 8], 0.5); if (q == 3 && b != 11) Boxes(t, b, "8:G5:2 10:C6:2 12:Eb6:4", 0.4);
        }
        for (int b = 12; b < 20; b++) Boxes(t, b, Hook[b % 4], 0.45); Build(t, 8, 4, 0.5, 53, 65, false); for (int i = 0; i < 6; i++) Boxes(t, 10, $"{i * 2 + 2}:{new[] { "C5", "Eb5", "F5", "G5", "Ab5", "C6" }[i]}:2", 0.3 + 0.04 * i);
        DubEq(t, "keys", "pad", "lead", "box"); t.Fx("keys", () => Biquad.HighShelf(1800, 5).P); t.Fx("lead", () => Biquad.LowPass(2200).P); Echo(t, "box", t.Step16 * 3, 0.42, 4); Echo(t, "lead", t.Step16 * 6, 0.3, 3); Sidechain(t, 0.35, "sub", "pad", "wub");
        t.Mix("keys", -3, 0.3); t.Mix("pad", -8, 0.4); t.Mix("sub", -6); t.Mix("wub", -11, 0.1); t.Mix("kick", -10, 0.05); t.Mix("snare", -14, 0.5); t.Mix("hats", -20, 0.2); t.Mix("lead", -9, 0.45); t.Mix("box", -10, 0.45); t.Mix("rise", -17, 0.3);
        t.Finish(-18, 0.86, 0.4, glue: 1.5); return Breath(t, 12);
    }

    // ---------- DUB DUEL (act 1): sound check, 32 bars. He keeps the best part to himself ----------
    static Track DubDuel()
    {
        var t = new Track("music.dub.duel", 140, 32, 0, true, 7302) { Scale = Fmin };
        string[] walk = { "0:F1:3! 6:F1:2 10:Ab1:2 12:C2:3", "0:Db2:3! 6:Db2:2 10:C2:2 12:Ab1:3", "0:Bb1:3! 6:Bb1:2 10:Db2:2 12:F1:3", "0:C2:3! 6:C2:2 8:Bb1:3 12:G1:3" };
        string[] drop = { "0:F1:6!q 6:F1:2d 8:F1:4e 13:Ab1:3d", "0:F1:4!e 5:F1:3dy 8:Db2:6q 14:C2:2d", "0:F1:6!q 6:F1:2d 8:F1:4t 13:Bb1:3d", "0:C2:4!e 5:Bb1:3d 8:Ab1:4u 12:G1:3d" };
        string[] vary = { "0:F1:4!e 4:F2:2yd 6:F1:2d 8:F1:4sy 13:Ab1:3yd", "0:Db2:4!t 5:C2:3yd 8:Db2:4e 12:F1:4uy", "0:F1:4!e 4:F2:2yd 6:F1:2d 8:Bb1:4sy 13:Db2:3yd", "0:C2:4!t 5:Bb1:3yd 8:G1:4x 13:E1:3u~" };
        for (int b = 0; b < 32; b++)
        {
            int q = b % 4; if (b < 8)
            { // the walk to the center of the stage
                SubLine(t, b, walk[q], 0.75); Wubs(t, b, walk[q].Replace("!", "d!").Replace(":2 ", ":2dn ").Replace(":3 ", ":3dn ") + "dn", 0.5, 1100, 2.6); Half(t, b, q == 3 ? "X.....x...x....." : "X.....x.........", b == 7 ? "........X.o.ooXX" : "........X.....g.", b < 4 ? "x...o...x...o.g." : "x.o.x.o.x.o.x.gg"); Arps(t, b, DubChord[q], new[] { 0, 2, 1, 3, 2 }, 1300 + 150 * b, 0.55); if (b >= 4) Boxes(t, b, Hook[q], 0.6);
            }
            else if (b < 12) { Arps(t, b, DubChord[q], new[] { 0, 2, 1, 3, 2 }, 1500 + 900 * (b - 8), 0.65); Pads(t, b, $"0:{DubChord[q].Replace(' ', '+')}:{(b == 11 ? 11 : 15.5)}", 900 + 700 * (b - 8), 0.1); t.Drum(b, b < 10 ? "X...X...X...X..." : b == 10 ? "X.X.X.X.X.X.X.X." : "X.X.X.X.........", (v, g) => Dub.Kick(t.R, v * 0.8, 0.07), "kick", 1, 0, 0); }
            else if (b < 20) { Wubs(t, b, drop[q], 0.9); Half(t, b, b == 19 ? "X..x......x.x.x." : q % 2 == 0 ? "X.........x....." : "X.....x.........", b == 19 ? "........X..o.oXX" : "........X.......", "x.o.x.oox.o.xxoo", 0.3, "..............x."); if (q % 2 == 1) Wide(t, b, DubChord[q], "...X..x.........", 1.2); }
            else if (b < 24) { SubLine(t, b, b == 23 ? "0:C2:10" : $"0:{DubRoot[q]}:14", 0.6); Cries(t, b, b == 23 ? "0:G5:6! 6:Eb5:2 8:C5:3" : Hook[q], 0.6); Pads(t, b, $"0:{DubChord[q].Replace(' ', '+')}:{(b == 23 ? 11 : 15.5)}", 1000 + 500 * (b - 20), 0.1); t.Drum(b, b == 23 ? NoHat : "x.g.o.g.x.g.o.gg", (v, g) => Ins.Cymbal(t.R, v, 0), "hats", 0.3, 0.3); }
            else { Wubs(t, b, vary[q], 0.92, 3000); Half(t, b, b == 31 ? "X..x..x...x.x.x." : q % 2 == 0 ? "X..x......x....." : "X.....x....x....", b == 31 ? "........X...oXXX" : q == 1 ? "........X.....g." : "........X..g....", "x.o.x.oox.o.xxoo", 0.3, "..x...........x."); Boxes(t, b, Hook[q], 0.7); if (b >= 28) Cries(t, b, Hook[q], 0.55); }
        }
        Build(t, 8, 4); Build(t, 21, 3, 0.8, 53, 72); foreach (int b in new[] { 12, 24 }) Impact(t, b); Impact(t, 0, 0.5); Cries(t, 15, "12:C6:3c", 0.6); Cries(t, 19, "8:F5:3c 12:C6:3c", 0.6);
        DubEq(t, "arp", "pad", "lead", "box", "chord"); Echo(t, "arp", t.Step16 * 3, 0.35, 3); Echo(t, "box", t.Step16 * 3, 0.4, 4); Echo(t, "lead", t.Step16 * 6, 0.25, 2); Sidechain(t, 0.55, "sub", "wub", "pad", "arp", "chord");
        Hush(t, 0, 7.9, -4, "sub", "kick", "snare", "wub");
        t.Mix("kick", -6, 0.03); t.Mix("snare", -4, 0.16); t.Mix("hats", -8.5, 0.12); t.Mix("sub", -5.5); t.Mix("wub", -1.5, 0.05); t.Mix("arp", -12, 0.3); t.Mix("pad", -11, 0.3); t.Mix("lead", -10, 0.3); t.Mix("box", -8, 0.35); t.Mix("chord", -13, 0.25); t.Mix("rise", -11, 0.15);
        t.Finish(-15, 0.8, 0.35, glue: 1.5); return Breath(t, 12, 24);
    }

    // ---------- DUB DISPLAY (act 2): the lamps are out. One note, breathing at different speeds, 20 bars; the act is over after about ten ----------
    static Track DubDisplay()
    {
        var t = new Track("music.dub.display", 140, 20, 0, true, 7303) { Scale = FminDark };
        // eyes opening: three-note cells against a bar of four, so the figure turns and only meets itself every three bars
        int[] turn = { 0, 1, 2, 1, 2, 3 }; string[] cell = { "F4 C5 Gb5 F5", "F4 C5 Gb5 F5", "F4 Db5 Ab5 G5", "F4 C5 E5 F5" };
        string[] gaze = { "0:F1:16!q", "0:F1:8e 8:F1:8q", "0:F1:16!t", "0:F1:8s 8:Gb1:8q" }, blink = { "0:F1:8!q 8:F1:8ty", "0:F1:8ey 8:Gb1:8t", "0:F1:8!q 8:F1:4sy 12:F1:4xy", "0:Gb1:8ty 8:E1:8q" };
        for (int b = 0; b < 20; b++)
        {
            bool climb = b is < 2 or 10 or 11; int q = (b < 10 ? b - 2 : b - 12) & 3; bool late = b >= 12, hold = b is 1 or 11;
            var m = M(cell[climb ? 0 : q]); for (int i = 0; i < (hold ? 12 : 16); i += 1) { double c = climb ? 0.3 + 0.5 * ((b % 2) * 16 + i) / 32 : 0.6, a = 2 * Math.PI * (b * 16 + i) / 32.0; if ((b * 16 + i) % 3 == 2 && !late) continue; double n = m[turn[(b * 16 + i) % 6]]; t.NotesTotal++; t.Add("eyes", Syn.Arp(n, t.Step16 * 0.6, c, 900 + 900 * (1 + Math.Sin(a / 4)), 0.07), t.T(b, i), 1, 0.9 * Math.Sin(a)); }
            if (climb) { Pads(t, b, hold ? "0:F3+C4+Gb4:11.5" : "0:F3+C4+F4:15.5", hold ? 1500 : 800, 0.4); SubLine(t, b, hold ? "0:F1:11" : "0:F1:15", 0.5); continue; }
            Wubs(t, b, late ? blink[q] : gaze[q], 0.9, late ? 2300 : 1700, 3.2, 130); Half(t, b, late ? (q % 2 == 0 ? "X.....x...x....." : "X..x......x.....") : "X.........x.....", q == 3 ? "........X....g.g" : "........X.......", late ? "g.o.g.o.g.o.g.oo" : "....g.......g...", 0.25);
            if (q % 2 == 0) Pads(t, b, "0:F3+C4+Eb4:15.5", 700, 0.6, 0.5); if (q == 3) t.Add("bell", Dub.Reverse(Syn.Bell(89, 0.9, 0.6, 0.4)), t.T(b, 16) - 1.3, 1, 0.3); t.Add("bell", Syn.Bell(q == 1 ? 78 : 77, 1.2, 0.5, 1.4), t.T(b, 0), 1, -0.3);
        }
        Build(t, 0, 2, 0.7, 41, 65, false); Build(t, 10, 2, 0.8, 41, 65); foreach (int b in new[] { 2, 12 }) Impact(t, b, 0.8);
        DubEq(t, "eyes", "pad", "bell"); Echo(t, "eyes", t.Step16 * 3, 0.45, 5); Echo(t, "bell", t.Step16 * 6, 0.4, 3); Sidechain(t, 0.5, "sub", "wub", "pad", "eyes");
        t.Mix("kick", -5, 0.05); t.Mix("snare", -6, 0.35); t.Mix("hats", -15, 0.2); t.Mix("sub", -3); t.Mix("wub", -1, 0.12); t.Mix("eyes", -10, 0.4); t.Mix("pad", -11, 0.5); t.Mix("bell", -14, 0.6); t.Mix("rise", -12, 0.3);
        t.Finish(-15, 0.88, 0.35, glue: 1.5); return Breath(t, 2, 12);
    }

    // ---------- DUB MIRRORS (act 3): 32 bars. The music box plays the hook, the mirrors give it back the other way round ----------
    static Track DubMirrors()
    {
        var t = new Track("music.dub.mirrors", 140, 32, 0, true, 7304) { Scale = Fmin };
        string[] back = Hook.Reverse().Select(Backwards).ToArray(), waltz = { "0:F3:2 3:C4:2 6:Ab4:2 9:C4:2 12:Ab4:2", "0:Db3:2 3:Ab3:2 6:F4:2 9:Ab3:2 12:F4:2", "0:Bb3:2 3:F4:2 6:Db5:2 9:F4:2 12:Db5:2", "0:C4:2 3:G4:2 6:Eb5:2 9:G4:2 12:Bb4:2" };
        string[] glass = { "0:F1:4!e 4:F1:2dh 8:F1:4t 12:Ab1:4dh", "0:Db2:4!e 6:Db2:2dh 8:Db2:6q", "0:Bb1:4!e 4:Bb1:2dh 8:Bb1:4t 12:Db2:4dh", "0:C2:4!t 6:C2:2dh 8:C2:4s 12:G1:3u" };
        for (int b = 0; b < 32; b++)
        {
            int q = b % 4; bool drop = b is (>= 12 and < 20) or >= 24, second = b >= 24, answer = b % 8 >= 4; string line = b is >= 8 and < 12 or >= 20 and < 24 ? null : answer ? back[q] : Hook[q];
            if (line != null) { Boxes(t, b, line, drop ? 0.75 : 0.7); Mirrored(t, b, line, 0.55); if (second) Boxes(t, b, answer ? HookLow[q] : back[q], 0.45, 0, "glass"); }
            if (!drop && b is not (11 or 23)) Boxes(t, b, waltz[q], 0.4, 0, "glass");
            Pads(t, b, $"0:{DubChord[q].Replace(' ', '+')}:{(b is 11 or 23 ? 11.5 : 15.5)}", b is >= 8 and < 12 ? 900 + 600 * (b - 8) : 1300, 0.3, 0.6, 12);
            if (drop)
            {
                Wubs(t, b, glass[q], 0.8, second ? 3600 : 3000, 4.5, 260); Half(t, b, q % 2 == 0 ? "X.........x....." : second ? "X..x..x........." : "X.....x.........", b is 19 or 31 ? "........X...o.oo" : "........X.......", second ? "x.ogx.ogx.ogxxgg" : "x.o.x.o.x.o.x.gg", 0.24);
                foreach (int s in q % 2 == 0 ? new[] { 7, 14 } : new[] { 5, 11 }) for (int k = 0; k < 3; k++) t.Add("glass", Dub.Box(t.R, 89 + new[] { 0, 3, 7, 10 }[t.R.Next(4)], 0.3, 0.12), t.T(b, s) + k * 0.03, 1, t.R.Bi() * 0.9);
            }
            else if (b < 8) { SubLine(t, b, $"0:{DubRoot[q]}:{(b < 4 ? 14 : 7)}" + (b < 4 ? "" : $" 10:{DubRoot[q]}:4"), 0.6); if (b >= 4) { t.Drum(b, "x.........o.....", (v, g) => Dub.Kick(t.R, v), "kick", 0.8, 0, 0); WideSnare(t, b, 8, 0.4, 1.3, 0.12); } }
            else if (b >= 20) { Boxes(t, b, b == 23 ? "0:C6:4 4:G5:4 8:Eb5:3" : new[] { "0:F5:8 8:Ab5:8", "0:F5:8 8:Db5:8", "0:F5:8 8:Bb5:8" }[q], 0.6, 0, "box", 1.2); Mirrored(t, b, b == 23 ? "4:C6:4 8:G5:4" : "4:C6:4 12:G5:4", 0.7); }
            else { Boxes(t, b, b == 11 ? "0:F5:1 1:G5:1 2:Ab5:1 3:C6:1 4:F5:1 5:G5:1 6:Ab5:1 7:C6:1 8:F6:3" : "0:F5:2 2:C5:2 4:Ab5:2 6:C5:2 8:F5:2 10:C5:2 12:Ab5:2 14:C6:2", 0.45 + 0.07 * q); Mirrored(t, b, "8:C6:4", 0.8); }
        }
        Build(t, 8, 4, 0.7, 65, 89); Build(t, 22, 2, 0.6, 65, 84, false); foreach (int b in new[] { 12, 24 }) Impact(t, b, 0.8);
        DubEq(t, "box", "mirror", "glass", "pad"); Echo(t, "box", t.Step16 * 3, 0.38, 4); Echo(t, "glass", t.Step16 * 6, 0.35, 3); Sidechain(t, 0.5, "sub", "wub", "pad");
        t.Mix("kick", -6, 0.05); t.Mix("snare", -6.5, 0.35); t.Mix("hats", -14, 0.2); t.Mix("sub", -1); t.Mix("wub", -4.5, 0.15); t.Mix("box", -5, 0.4); t.Mix("mirror", -9, 0.5); t.Mix("glass", -11, 0.5); t.Mix("pad", -11, 0.5); t.Mix("rise", -13, 0.3);
        t.Finish(-15, 0.9, 0.25, glue: 1.5); return Breath(t, 12, 24);
    }

    // ---------- DUB FESTIVAL (act 4): the lift opens onto the field, 32 bars. The hook at last, with everybody ----------
    static readonly string[] FestDrop = { "0:F1:3!d 3:F1:3dy 6:F2:2dy 8:F1:4s 12:Ab1:2d 14:C2:2dy", "0:Db2:4!t 4:Db2:2dy 6:C2:2dy 8:Db2:4e 13:Ab1:3uy", "0:Bb1:3!d 3:Bb1:3dy 6:Bb1:2dy 8:Bb1:4s 12:Db2:2d 14:F1:2dy", "0:C2:4!t 4:C2:2dy 6:Bb1:2dy 8:C2:4x 12:G1:4uy" };
    static Track DubFestival()
    {
        var t = new Track("music.dub.festival", 140, 32, 0, true, 7305) { Scale = Fmin };
        for (int b = 0; b < 32; b++)
        {
            int q = b % 4; string ch = DubChord[q], pad = ch.Replace(' ', '+'); if (b < 8)
            {
                Cries(t, b, Hook[q], 0.75); if (b >= 4) Cries(t, b, HookLow[q], 0.55, "harm"); Wide(t, b, ch, "X..x..x.X..x..x.", 1.8, 3000 + 200 * b); SubLine(t, b, $"0:{DubRoot[q]}:5! 6:{DubRoot[q]}:2 8:{DubRoot[q]}:6 14:{DubRoot[(q + 1) % 4]}:2", 0.8);
                Half(t, b, q % 2 == 0 ? "X.....x...x....." : "X..x..x.........", b == 7 ? "........X.X.XXXX" : "........X.......", "x.o.x.o.x.o.x.oo", 0.3, "..x...x...x...x."); if (b >= 4) Chant(t, b, q % 2 == 0 ? "............X.X." : "............X...");
            }
            else if (b < 12) { Cries(t, b, b == 11 ? "0:C6:1 2:C6:1 4:C6:1 6:C6:1 8:C6:3" : "0:F5:2 2:C5:2 4:F5:2 6:C5:2 8:Ab5:2 10:F5:2 12:Ab5:2 14:C6:2", 0.45 + 0.08 * q); Pads(t, b, $"0:{pad}:{(b == 11 ? 11.5 : 15.5)}", 1000 + 900 * q, 0.1); t.Drum(b, b < 10 ? "X...X...X...X..." : b == 10 ? "X.X.X.X.X.X.X.X." : "XXXXXXXXXXXX....", (v, g) => Dub.Kick(t.R, v * 0.8, 0.06), "kick", 1, 0, 0); Claps(t, b, b == 11 ? "x.x.x.x.x.x....." : "....x.......x..."); if (b < 11) Chant(t, b, b == 10 ? "X...X...X...X..." : "X.......X......."); }
            else if (b is >= 20 and < 24) { Cries(t, b, b == 23 ? "0:G5:6! 6:Eb5:2 8:C6:3" : Hook[q], 0.7); Pads(t, b, $"0:{pad}:{(b == 23 ? 11.5 : 15.5)}", 1800 + 500 * q, 0.1, 0.7); SubLine(t, b, $"0:{DubRoot[q]}:{(b == 23 ? 10 : 14)}", 0.6); Claps(t, b, b == 23 ? "x.x.x.x.x.x....." : "x...x...x...x..."); if (b < 23) Chant(t, b, "X.....X.X......."); }
            else
            {
                bool second = b >= 24; Wubs(t, b, FestDrop[q], 0.92, 3000); Half(t, b, b is 19 or 31 ? "X..X..X...x.x.x." : q % 2 == 0 ? "X..x......x....." : "X.....x...x.....", b is 19 or 31 ? "........X.x.XXXX" : "........X.......", "x.oox.oox.ooxxoo", 0.3, "..x...x.......x.");
                Wide(t, b, ch, second ? "X..x..x...x..x.." : "X.....x.........", 1.4, 4200); if (second) { Cries(t, b, Hook[q], 0.8); if (b >= 28) Cries(t, b, HookLow[q], 0.55, "harm"); } else if (q % 2 == 1) Cries(t, b, "11:C5:1 12:F5:1 13:C6:3c", 0.7); if (q == 3) Chant(t, b, "....X.....X.X...");
            }
        }
        Build(t, 8, 4); Build(t, 21, 3, 0.8, 53, 77); Impact(t, 12, 1.1); Impact(t, 24, 1.1); Impact(t, 0, 0.8);
        DubEq(t, "lead", "harm", "chord", "pad", "crowd"); Echo(t, "lead", t.Step16 * 3, 0.24, 3); Sidechain(t, 0.6, "sub", "wub", "chord", "pad");
        t.Mix("kick", -5, 0.03); t.Mix("snare", -4, 0.18); t.Mix("hats", -8, 0.12); t.Mix("sub", -5.5); t.Mix("wub", -1.5, 0.05); t.Mix("chord", -8, 0.2); t.Mix("pad", -11, 0.3); t.Mix("lead", -5, 0.28); t.Mix("harm", -12, 0.3); t.Mix("crowd", -13, 0.45); t.Mix("rise", -11, 0.15);
        t.Finish(-15, 0.84, 0.3, glue: 1.5); return Breath(t, 12, 24);
    }

    // ---------- DUB HEADLINE (act 5): 36 bars, three drops, each with more of the field in it ----------
    static Track DubHeadline()
    {
        var t = new Track("music.dub.headline", 140, 36, 0, true, 7306) { Scale = FminDark };
        string[] first = { "0:F1:4! 4:F1:1d 6:F1:2dy 8:F1:4sy 12:Gb1:2dy 14:F1:2dy", "0:F1:3!dy 3:F1:3dy 6:Ab1:2dy 8:F1:4xy 12:C2:4uy", "0:F1:4! 4:F1:1d 6:F1:2dy 8:Bb1:4sy 12:Ab1:2dy 14:Gb1:2dy", "0:F1:2!dy 2:F2:2dy 4:F1:2dy 6:F2:2dy 8:Gb1:4x 12:E1:4uy" };
        string[] second = { "0:F1:3!d 3:F1:3dy 6:F2:2dyh 8:F1:4s 12:Ab1:2dy 14:C2:2dy", "0:Db2:4!ty 4:Db2:2dy 6:C2:2dyh 8:Db2:4x 13:Ab1:3uy", "0:Bb1:3!d 3:Bb1:3dy 6:Bb1:2dyh 8:Bb1:4s 12:Db2:2dy 14:F1:2dy", "0:C2:4!ty 4:C2:2dy 6:Bb1:2dyh 8:C2:4x 12:G1:4uy" };
        void Drums(int b, int level)
        {
            int q = b % 4; bool fill = b is 11 or 23 or 35; string kick = level == 2 ? (q % 2 == 0 ? "X..x..x...x..x.." : "X..x..x...xx....") : q % 2 == 0 ? "X..x......x....." : "X.....x...x.....";
            Half(t, b, fill ? "X..X..X...x.x.x." : kick, fill ? "........X.X.XXXX" : level == 2 ? "........X..o...g" : "........X.......", level == 0 ? "x...x...x...x.oo" : "xoooxoooxoooxxoo", 0.3, level == 0 ? null : "..x...x...x...x."); if (level == 2) Claps(t, b, "........X.......", 0.7);
        }
        for (int b = 0; b < 36; b++)
        {
            int q = b % 4; string ch = DubChord[q], pad = ch.Replace(' ', '+'); bool last = b is 3 or 15 or 27; if (b < 4 || b is (>= 12 and < 16) or (>= 24 and < 28))
            { // the climb: the hook, the field clapping, everything getting higher
                Cries(t, b, last ? "0:G5:2! 2:G5:2 4:Ab5:2 6:Bb5:2 8:C6:3" : Hook[q], 0.6 + 0.05 * q, "lead"); if (b >= 24) Cries(t, b, last ? "0:Eb5:2 2:Eb5:2 4:F5:2 6:G5:2 8:Ab5:3" : HookLow[q], 0.5, "harm"); Pads(t, b, $"0:{pad}:{(last ? 11.5 : 15.5)}", 900 + 1100 * q, 0.1);
                t.Drum(b, q < 2 ? "X...X...X...X..." : q == 2 ? "X.X.X.X.X.X.X.X." : "XXXXXXXXXXXX....", (v, g) => Dub.Kick(t.R, v * 0.75, 0.06), "kick", 1, 0, 0); Claps(t, b, last ? "x.x.x.x.x.x....." : "....x.......x..."); Chant(t, b, last ? "X.X.X.X.X.X....." : q == 2 ? "X...X...X...X..." : "X.......X.......");
            }
            else if (b < 12) { Drums(b, 0); Wubs(t, b, first[q], 0.95, 4200, 2.6); if (q == 3) Wide(t, b, "F3 C4 Gb4 C5", "X.X.X.X.........", 1); if (q == 1) Cries(t, b, "4:C6:3c", 0.8); }
            else
            {
                bool all = b >= 28; Drums(b, all ? 2 : 1); Wubs(t, b, all && q % 2 == 0 ? first[q] : second[q], 0.95, 4500, 2.6); Wide(t, b, ch, all ? "X..x..x.x..x..x." : "X..x..x...x..x..", 1.5, 4500, 0.75); if (all || b >= 20) Cries(t, b, Hook[q], 0.85); else if (q % 2 == 1) Cries(t, b, "11:C5:1 12:F5:1 13:C6:3c", 0.75);
                if (all) { Cries(t, b, HookLow[q], 0.6, "harm"); Boxes(t, b, Hook[q], 0.6, 12); Chant(t, b, q == 3 ? "....X.....X.X..." : "............X.X."); } else if (q == 3) Chant(t, b, "....X.....X.....");
            }
        }
        for (int i = 0; i < 3; i++) { Build(t, i * 12, 4, 0.9 + 0.1 * i, 53, 77 + i * 2); Impact(t, i * 12 + 4, 1.2 + 0.2 * i); t.Add("boom", Dub.Sub(29, 1.5, 1, 19, 0.7), t.T(i * 12 + 4, 0)); }
        DubEq(t, "lead", "harm", "chord", "pad", "crowd", "box"); Echo(t, "lead", t.Step16 * 3, 0.22, 3); Sidechain(t, 0.65, "sub", "wub", "chord", "pad");
        foreach (int at in new[] { 0, 12, 24 }) Hush(t, at + 0.1, at + 3.8, -5, "kick", "snare", "pad", "lead", "harm", "crowd"); // smaller climbs make bigger drops
        t.Mix("kick", -5.5, 0.03); t.Mix("snare", -2, 0.18); t.Mix("hats", -7.5, 0.12); t.Mix("sub", -4.5); t.Mix("boom", -9); t.Mix("wub", 1, 0.05); t.Mix("chord", -8, 0.18); t.Mix("pad", -12, 0.3); t.Mix("lead", -4.5, 0.25); t.Mix("harm", -11, 0.28); t.Mix("box", -15, 0.3); t.Mix("crowd", -13, 0.45); t.Mix("rise", -11, 0.15);
        t.Finish(-15, 0.84, 0.3, glue: 1.4); return Breath(t, 4, 16, 28);
    }
}

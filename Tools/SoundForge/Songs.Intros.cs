using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Showcase stingers: what a boss sounds like in 3.6 s. Each is two short pieces for the band of his own duel: a run-up that ends just before 1.40 s, and the pose, which starts at its own zero and is laid
/// exactly on 1.40 s (its players do not drift). The tempo is bent by a few percent at most from the duel's (the hawk and the panda a little more) so that a whole number of sixteenths fits.
/// Run-up and pose are one phrase of his theme cut in two: the run-up asks, the pose answers.
/// </summary>
public static partial class Songs
{
    public const double Pose = 1.4, IntroLength = 3.6;
    static Track Part(string id, int steps, double swing, string scale, int seed, bool pose) => new(id, 15 * steps / Pose, 1, swing, false, seed, pose ? 4.5 : 1) { Scale = scale, Human = pose ? 0 : 1 };

    /// <summary>Run-up and pose, unlevelled, both starting at their own zero.</summary>
    public static (Track Up, Track Down) Intro(string voice) => voice switch
    {
        "goat" => (GoatUp(), GoatPose()), "hawk" => (HawkUp(), HawkPose()), "crow" => (CrowUp(), CrowPose()), "dub" => (DubUp(), DubPose()), "rap" => (RapUp(), RapPose()), "punk" => (PunkUp(), PunkPose()), "owl" => (OwlUp(), OwlPose()), "pop" => (PopUp(), PopPose()), "mantis" => (MantisUp(), MantisPose()), _ => throw new ArgumentException(voice)
    };

    // ---- goat: the first bar of the duel's riff, a fill, and the first line of its chorus over one enormous E. 171 for 168 BPM ----
    static void GoatMix(Track t)
    {
        AmpRhythm(t, 26, 4300); AmpLead(t, "lead", 20, 0.12, 268, 0.35); AmpLead(t, "harm", 16, -0.4, 268, 0.3); t.Fx("bass", () => Biquad.LowPass(3500).P); t.Fx("bass", () => Biquad.Peak(75, 0.8, 2).P); t.Fx("guitars", () => Biquad.HighPass(95).P); t.Fx("guitars", () => Biquad.Peak(3200, 0.8, 3).P);
        t.Mix("kick", -7, 0.04); t.Mix("drums", -4, 0.2); t.Mix("bass", -8, 0.01); t.Mix("guitars", -1.5, 0.08); t.Mix("lead", -3.5, 0.25); t.Mix("harm", -8.5, 0.25); t.Mix("crowd", -9, 0.4); t.Finish(-15, 0.82, 0.35, glue: 2.2);
    }
    static Track GoatUp()
    {
        var t = Part("intro.goat.up", 16, 0, Phryg, 7601, false); const string riff = "0:E2:2! 2:E2:1m 3:E2:1m 4:E2:2m 6:G2:2! 8:E2:1m 9:E2:1m 10:E2:2m 12:A2:2! 14:G2:2!";
        Rhythm(t, 0, riff); GritBass(t, 0, riff); Kit(t, 0, "x.xxx.x.xxx.x.xx", "....X.....X.XXXX", NoHat, null, true); Beat(t, 0, "X...X...X.X.X.X.", 1, 0.3); TomFill(t, 0, "........1.2.3344", 0.8); Crowd(t, 0, "0:E4:15", 0, 0.7, 10); Lead(t, 0, "8:E5:2 10:F5:2 12:G5:2 14:A5:2", 0.7); GoatMix(t); return t;
    }
    static Track GoatPose()
    {
        var t = Part("intro.goat.pose", 16, 0, Phryg, 7602, true); Rhythm(t, 0, "0:E2:22!", 1); GritBass(t, 0, "0:E2:22!"); Kit(t, 0, "X.X.............", "X...............", NoHat, null, true); Crash(t, 0, 0, 0.6); Beat(t, 0, "X...............", 2, 0.45); TomFill(t, 0, "4", 1);
        Lead(t, 0, "0:B4:6! 6:D5:2 8:E5:13v", 0.95); Lead(t, 0, "0:G4:6! 6:B4:2 8:B4:13v", 0.8, "harm"); Crowd(t, 0, "0:E4:9!", 1, 0.8, 10); GoatMix(t); return t;
    }

    // ---- hawk: the theme's first two notes over a climbing arpeggio, its third is the pose. 107 for 100 BPM ----
    static void HawkMix(Track t)
    {
        SynthEq(t); Echo(t, "arp", t.Step16 * 3, 0.35, 3); Echo(t, "lead", t.Step16 * 3, 0.3, 3); Echo(t, "stab", t.Step16 * 3, 0.3, 3);
        t.Mix("kick", -6, 0.03); t.Mix("drums", -3, 0.18); t.Mix("bass", -6.5, 0.01); t.Mix("arp", -7.5, 0.15); t.Mix("pad", -7, 0.25); t.Mix("stab", -6.5, 0.2); t.Mix("lead", -3.5, 0.25); t.Mix("harm", -9, 0.25); t.Mix("bell", -13, 0.4); t.Mix("fx", -11, 0.2); t.Finish(-15, 0.82, 0.35, glue: 2);
    }
    static Track HawkUp()
    {
        var t = Part("intro.hawk.up", 10, 0, Amin, 7611, false); SeqBass(t, 0, "A1", "RrorRrorRr......", 1200); Machine(t, 0, "X...X...x.......", "....X.X.XX......", "x.xxx.xxxx......", null, true);
        string[] n = { "C4", "E4", "A4", "B4", "C5", "E5", "A5", "B5", "C6", "E6" }; for (int i = 0; i < 10; i++) t.Add("arp", Syn.Arp(Track.Midi(n[i]), t.Step16 * 0.75, 0.6 + 0.03 * i, 1500 + 450 * i), t.T(0, i), 1, (i & 1) == 0 ? -0.45 : 0.45);
        Dives(t, 0, "......1.2", 0.6); SynLead(t, 0, "4:A4:3! 7:E5:3", 0.95); Pads(t, 0, "0:A3+C4+E4+G4:9.5", 2400, 0.4);
        for (int side = -1; side <= 1; side += 2) { var o = new float[(int)(Pose * SR)]; var f = new Svf(); for (int i = 0; i < o.Length; i++) { double u = i / (double)o.Length; f.P(t.R.Bi(), 400 * Math.Pow(14, u), 1.6); o[i] = (float)(f.Band * u * u); } t.Add("fx", o, 0, 0.5, side * 0.8); }
        HawkMix(t); return t;
    }
    static Track HawkPose()
    {
        // D minor 9 under the high F, then home to A while it rings
        var t = Part("intro.hawk.pose", 10, 0, Amin, 7612, true); SubBass(t, 0, "0:D2:6! 6:A1:8!", 0.9, 700); Machine(t, 0, "X...............", "X...............", NoHat, null, true); Crash(t, 0, 0, 0.6); Dives(t, 0, "4", 0.9); Pads(t, 0, "0:F3+A3+C4+E4:6 6:A3+C4+E4+G4:8", 3400, 0.01, 0.9);
        Stabs(t, 0, "0:A3+D4+F4+A4:4!", 4500, 0.95); SynLead(t, 0, "0:F5:4!v 4:E5:2 6:A5:8v", 0.95); SynLead(t, 0, "0:D5:4!v 4:C5:2 6:E5:8v", 0.8, 0, "harm", 2800, -0.4); Bells(t, 0, "0:A5:3! 6:E6:4", 0.6); string[] n = { "A4", "C5", "E5", "A5", "E5", "C5" }; for (int i = 0; i < 12; i++) t.Add("arp", Syn.Arp(Track.Midi(n[i % 6]), t.Step16 * 0.7, 0.6 - 0.03 * i, 4200 - 250 * i), t.T(0, i + 1), 1, (i & 1) == 0 ? -0.6 : 0.6);
        HawkMix(t); return t;
    }

    // ---- crow: the lounge picking, alone, while an amplifier begins to howl. Then the tune, with every string. 86 for 92 BPM ----
    static void CrowMix(Track t, bool pose)
    {
        GrungeAmps(t); AmpLead(t, "lead", 15, 0.15, 326, 0.3); AmpLead(t, "harm", 13, -0.4, 326, 0.3); t.Fx("clean", () => Biquad.Peak(1900, 0.8, 3).P);
        t.Mix("kick", -5.5, 0.1); t.Mix("drums", -4, 0.28); t.Mix("toms", -7, 0.28); t.Mix("bass", -6.5, 0.02); t.Mix("guitars", -0.5, 0.12); t.Mix("clean", -3, 0.4); t.Mix("lead", -4, 0.28); t.Mix("harm", -9, 0.28); t.Mix("howl", pose ? -12 : -7, 0.4); t.Finish(-15, 0.84, 0.4, glue: 1.6);
    }
    static Track CrowUp()
    {
        var t = Part("intro.crow.up", 8, 0, Dmin, 7621, false); Picked(t, 0, "0:D3:7 2:A3:6 4:F4:4! 6:E4:2", 0.8, 4); LooseBass(t, 0, "0:D2:6!", 0.1); Howls(t, 0, "2:F5:6", 0.8, 0.9, 0.8); t.Add("drums", Ins.Snare(t.R, 0.4, true, true), t.T(0, 6), 0.5); t.Add("drums", Gru.Snare(t.R, 0.7), t.T(0, 7), 0.6); t.Add("drums", Gru.Snare(t.R, 0.9), t.T(0, 7.5), 0.8); CrowMix(t, false); return t;
    }
    static Track CrowPose()
    {
        var t = Part("intro.crow.pose", 8, 0, Dmin, 7622, true); Slab(t, 0, "0:D2:3! 3:D2:8!", 1, 0, 0.25); LooseBass(t, 0, "0:D1:3! 3:D1:8!", 0.9, 0.9); Garage(t, 0, "X..X............", "X...............", "X..x............", 2, 0.4); Tumble(t, 0, "4.....3.4", 0.8); Lead(t, 0, "0:F4:3! 3:F4:3! 6:A4:5v", 0.95); Lead(t, 0, "0:F4:3! 3:F4:3! 6:A4:5v", 0.75, "harm", 12); Howls(t, 0, "4:F5:6", 0.6, 0.4, 0.8); CrowMix(t, true); return t;
    }

    // ---- peacock: three notes of the hook on a music box, the climb, a tenth of a second of nothing, and the proud look up to A flat. 139 for 140 BPM ----
    static void DubMix(Track t)
    {
        DubEq(t, "lead", "box", "chord"); Echo(t, "box", t.Step16 * 3, 0.35, 3); Sidechain(t, 0.4, "sub", "wub", "chord");
        t.Mix("kick", -6, 0.03); t.Mix("snare", -4.5, 0.2); t.Mix("hats", -10, 0.15); t.Mix("sub", -5.5); t.Mix("wub", -0.5, 0.06); t.Mix("lead", -5, 0.3); t.Mix("box", -5, 0.35); t.Mix("chord", -7, 0.28); t.Mix("rise", -8, 0.15); t.Finish(-15, 0.8, 0.35, glue: 1.6);
    }
    static Track DubUp()
    { var t = Part("intro.dub.up", 13, 0, Fmin, 7631, false); Boxes(t, 0, "0:F5+F4:3! 3:C5+C4:3! 6:F5+F4:2!", 0.95); Build(t, 0, 1, 0.8, 53, 77); SubLine(t, 0, "0:F1:3! 3:F1:3 6:F1:2", 0.8); t.Drum(0, "X..X..X.x.xx....", (v, g) => Dub.Kick(t.R, v), "kick", 1, 0, 0); DubMix(t); return t; }
    static Track DubPose()
    {
        var t = Part("intro.dub.pose", 13, 0, Fmin, 7632, true); Wubs(t, 0, "0:F1:3!d 3:F1:5!ey 8:F1:9!e", 1, 3200); Half(t, 0, "X...............", "X.......x.......", NoHat); Impact(t, 0); Wide(t, 0, "F3 Ab3 C4 G4", "X...............", 9, 4200, 0.9); Cries(t, 0, "0:Ab5:13!v", 0.85); Boxes(t, 0, "0:Ab5+Ab4:6! 6:G5:2 8:F5:6", 0.85); DubMix(t); return t;
    }

    // ---- panda: one line of the break, the question on a koto, a hand on the record, and the horns have the last word. 86 for 90 BPM ----
    static void RapMix(Track t)
    {
        RapEq(t); Echo(t, "koto", t.Step16 * 3, 0.3, 3); Sidechain(t, 0.25, "chops", "bass");
        t.Mix("kick", -6, 0.05); t.Mix("snare", -3, 0.15); t.Mix("hats", -12, 0.08); t.Mix("bass", -5, 0.02); t.Mix("chops", -4.5, 0.15); t.Mix("horns", -2, 0.28); t.Mix("koto", -4, 0.3); t.Mix("scratch", -1, 0.15); t.Mix("crowd", -9, 0.4); t.Mix("drums", -12, 0.2); t.Mix("vinyl", -26); t.Finish(-15, 0.78, 0.4, glue: 1.8);
    }
    static Track RapUp()
    {
        var t = Part("intro.rap.up", 8, 0.2, Gmin, 7641, false); Break(t, 0, "X..x............", "....X...........", "x.xgx...........", 0.3); Upright(t, 0, "0:G1:3! 3:G1:1g 4:G1:1", 0.9); Chops(t, 0, "0:Bb3+D4+F4+A4:2! 3:Bb3+D4+F4+A4:1", 0.8); Koto2(t, 0, "2:D5:1! 3:F5:1! 4:G5:3!v", 0.95); Turntable(t, 0, "5:c 6:c 7:f", 1); RapMix(t); return t;
    }
    static Track RapPose()
    {
        var t = Part("intro.rap.pose", 8, 0.2, Gmin, 7642, true); Break(t, 0, "X......x........", "X...............", NoHat, 0.3, null, 1.5); Crash(t, 0, 0, 0.6); Upright(t, 0, "0:G1:9!", 1); t.Add("bass", Dub.Sub(31, 1.5, 0.9, 12, 0.6), 0, 0.8);
        Chops(t, 0, "0:G3+Bb3+D4+F4:3!a", 1); Horns(t, 0, "0:G3+D4+G4+Bb4:10!", 0.95, "horns"); Horns(t, 0, "0:G5:4! 4:Bb5:2! 6:A5:1 7:G5:4!", 0.85, "horns"); Koto2(t, 0, "2:G5:1 3:Bb5:1 4:D6:5v", 0.8); Crowd(t, 0, "0:G4:5!", 0, 0.8, 9); RapMix(t); return t;
    }

    // ---- rat: four sticks, the riff that stops, a roll, and the tune on a shamisen over a chord nobody turns down. 171 for 176 BPM ----
    static void PunkMix(Track t)
    { PunkAmps(t); PunkEq(t); t.Mix("kick", -7, 0.04); t.Mix("drums", -3.5, 0.13); t.Mix("bass", -5.5, 0.01); t.Mix("guitars", -1.5, 0.07); t.Mix("shami", -2.5, 0.18); t.Mix("crowd", -5, 0.25); t.Mix("sticks", -8, 0.2); t.Finish(-15, 0.72, 0.45, glue: 2.2); }
    static Track PunkUp()
    { var t = Part("intro.punk.up", 16, 0, Amaj, 7651, false); Buzz(t, 0, Strokes("D-B-A-AA"), 0.85); PickBass(t, 0, "0:D2:4! 4:B1:4! 8:A1:4! 12:A1:2 14:G#1:2"); Garagekit(t, 0, "X...X...X...x.x.", "............XXXX", "X...X...X.......", 2, 0.2); Count(t, 0); Gang(t, 0, "0:A3:1.5! 4:A3:1.5! 8:B3:1.5! 12:D4:1.5!", 0.9, 2, 9); PunkMix(t); return t; }
    static Track PunkPose()
    {
        var t = Part("intro.punk.pose", 16, 0, Amaj, 7652, true); Buzz(t, 0, "0:A2:8!j 8:A2:15!j", 1); PickBass(t, 0, "0:A1:8! 8:A1:15!", 0.95); Garagekit(t, 0, "X...............", "X...............", "X...............", 2, 0.5); Shami(t, 0, "0:E5:2! 2:E5:2! 4:F#5:4! 8:E5:2! 10:C#5:8!v", 0.95); Shami(t, 0, "0:E4:2! 2:E4:2! 4:F#4:4! 8:E4:2! 10:C#4:8!v", 0.8, 0, -0.2); Gang(t, 0, "0:E4:4!", 0.95, 1, 10); PunkMix(t); return t;
    }

    // ---- mantis: three notes everybody knows already, and a chord that is exactly as big as it has to be. 129 for 120 BPM ----
    static void MantisMix(PopRig p)
    {
        var t = p.T; var d = p.Desk(0.3); d.Put("piano", -3.5, 0.05, 0.18); d.Put("choir", -5, 0.1, 0.3); d.Put("kick", -5); d.Put("clap", -6, 0.1, 0.1); d.Put("hats", -15); d.Put("sub", -6); d.Put("fx", -13, 0.1, 0.2); d.Finish(-15, 1.7, 0.4, 0.7);
    }
    static Track MantisUp()
    {
        var t = Part("intro.mantis.up", 12, 0, Bmin, 8210, false); t.Human = 0; var p = new PopRig(t, 8310); t.Scale = Bmin; p.Clap(0, "....X...........", 0.8); p.Kick(0, "X...X...X......."); Grand(t, 0, "0:D4+D5:3.8! 4:E4+E5:3.8! 8:F#4+F#5:3.4!", 0.9); Grand(t, 0, "0:G2+B3:3.8! 4:A2+C#4:3.8! 8:A2+C#4:3.4!", 0.7); Sing(t, 0, "4:E4:3.6! 8:F#4+C#4:3.2!", 0.8, 0.3, 0.02);
        foreach (int s in new[] { -1, 1 }) t.Add("fx", Pop.Air(t.R, 1.25, 400, 4600, u => u * u * Math.Min(1, (1 - u) * 60)), 0, 1, s * 0.8); MantisMix(p); return t;
    }
    static Track MantisPose()
    {
        var t = Part("intro.mantis.pose", 12, 0, Bmin, 8211, true); t.Human = 0; var p = new PopRig(t, 8311); t.Scale = Bmin; p.Kick(0, "X.......X......."); p.Clap(0, "X...X..........."); Grand(t, 0, "0:B4+B5:7.8! 8:A4+A5:1.8! 10:B4+B5:10!", 0.95); Grand(t, 0, "0:B2+F#3+B3+D4+F#4:14!", 0.9); Sing(t, 0, "0:B3+D4+F#4+B4:14!", 0.95, 0.3, 0.01);
        t.Play(0, "0:B1:14!", n => t.Add("sub", Pop.Sub(n.Midi[0], n.Dur, n.Vel), n.T), 0.95, 0); MantisMix(p); return t;
    }
}

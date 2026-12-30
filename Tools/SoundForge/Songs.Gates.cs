using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// The riff at the gate, one version per boss: always the same five notes (root, root, up a minor third, down to the step above the root, home) in the same rhythm (3, 1, 2, 2 units and a long one), played by the band of his duel in the key of his duel.
/// What is fixed in time is the door: the blow at zero falls as it begins to rise, and the third note, the highest, exactly when it stands open. The tempo of every version is chosen for that, a few percent beside the duel's.
/// The last note belongs to the genre, and it rests on the first note of the duel's key. The old sting.gate stays as it is, for bosses without a band.
/// </summary>
public static partial class Songs
{
    /// <summary>The door needs 1.4 s (BossGate.openSeconds) and the game starts the sting 0.15 s after it begins to move.</summary>
    public const double DoorOpen = 1.4 - 0.15, GateLength = 5.05;
    static readonly int[] GateSteps = { 0, 0, 3, 1, 0 }, GateUnits = { 0, 3, 4, 6, 8 };

    /// <summary>Root of the riff, units between the blow and the open door, sixteenths per unit, swing.</summary>
    public sealed record GateRiff(string Root, int Units, int Fine, double Swing, Func<Track> Make)
    {
        public double Unit => DoorOpen / Units;
        /// <summary>When the five notes begin, in seconds from the start of the file.</summary>
        public double[] Times => GateUnits.Select(u => DoorOpen + (u - 4) * Unit + (Fine == 1 && u % 2 == 1 ? Swing * Unit : 0)).ToArray();
    }
    public static readonly Dictionary<string, GateRiff> Gates = new()
    {
        ["goat"] = new("E", 7, 2, 0, GoatGate), ["hawk"] = new("A", 8, 1, 0, HawkGate), ["crow"] = new("D", 7, 1, 0, CrowGate), ["dub"] = new("F", 6, 2, 0, DubGate),
        ["rap"] = new("G", 8, 1, 0.2, RapGate), ["punk"] = new("A", 8, 2, 0, PunkGate), ["owl"] = new("B", 7, 2, 0, OwlGate), ["pop"] = new("C#", 5, 2, 0, PopGate), ["mantis"] = new("B", 5, 2, 0, MantisGate),
    };

    /// <summary>Bar 1 begins with the first note of the riff; what is left of bar 0 lies between the blow and that note. With two sixteenths per unit the last note is the first of bar 2, else step 8 of bar 1.</summary>
    static Track Door(string voice, string scale, int seed)
    {
        var g = Gates[voice]; double step = g.Unit / g.Fine, first = DoorOpen - 4 * g.Unit;
        double Warp(double s) { double fl = Math.Floor(s), fr = s - fl; return first + (s - 16 + (((long)fl & 1) == 1 ? g.Swing * (1 - fr) : g.Swing * fr)) * step; }
        return new("sting.gate." + voice, 15 / step, 1, 0, false, seed, GateLength - Warp(16), Warp) { Scale = scale };
    }
    /// <summary>The five notes for one player, from bar 1. last = length of the final note in sixteenths, tight = how much of its length each of the others is held.</summary>
    static string Riff(string voice, int octave, double last, string flags = "!", string end = "!", double tight = 1)
    {
        var g = Gates[voice]; int root = Track.Midi(g.Root + octave); double[] len = { 3, 1, 2, 2 }; string[] names = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };
        return string.Join(' ', Enumerable.Range(0, 5).Select(i => { int m = root + GateSteps[i]; return FormattableString.Invariant($"{GateUnits[i] * g.Fine}:{names[m % 12]}{m / 12 - 1}:{(i == 4 ? last : len[i] * g.Fine * tight):0.##}{(i == 1 ? flags.Replace("!", "") : i == 4 ? end : flags)}{(i == 3 ? "~" : "")}"); }));
    }

    // ---- goat: two walls of guitar, twin leads in thirds, double kick; the last note gallops off towards the duel. 168 BPM, as in the duel ----
    static Track GoatGate()
    {
        var t = Door("goat", Phryg, 8201); Rhythm(t, 0, "10:E2:4!", 0.9); GritBass(t, 0, "10:E2:4!"); Kit(t, 0, "..........X.....", "..........X.....", NoHat, null, true); Crash(t, 0, 10, 0.55); TomFill(t, 0, "............1234", 0.85);
        string riff = Riff("goat", 2, 8); Rhythm(t, 1, riff, 0.95); GritBass(t, 1, riff); Rhythm(t, 2, "8:E2:1m 9:E2:1m 10:E2:2m! 12:E2:1m 13:E2:1m 14:E2:2m!"); GritBass(t, 2, "8:E2:1 9:E2:1 10:E2:2! 12:E2:1 13:E2:1 14:E2:2!"); Rhythm(t, 3, "0:E2:17!", 1); GritBass(t, 3, "0:E2:17!");
        Lead(t, 1, Riff("goat", 4, 15, "!", "!v"), 0.95); Lead(t, 1, "0:G4:6! 6:G4:2 8:B4:4! 12:A4:4! 16:G4:15!v", 0.75, "harm"); Lead(t, 3, "0:E5:16!v", 0.9); Lead(t, 3, "0:B4:16!v", 0.7, "harm");
        Kit(t, 1, "X.xxX.X.X.xxX.xx", "....X.......X...", NoHat, null, true); Kit(t, 2, "X...X...XxX.XxX.", "X...........X.X.", NoHat, null, true); Kit(t, 3, "X...............", "X...............", NoHat, null, true); Beat(t, 1, "X.......X...X...", 1, 0.32); Crash(t, 1, 8, 0.35); Crash(t, 2, 0, 0.6); Crash(t, 3, 0, 0.5); Crowd(t, 2, "0:E4:7!", 1, 0.8, 9); GoatMix(t); return Level(t);
    }

    // ---- hawk: a gated drum, a filter that opens with the door, saw lead over a running sequencer; the end hangs in the echo. 96 for 100 BPM ----
    static Track HawkGate()
    {
        var t = Door("hawk", Amin, 8202); Machine(t, 0, "............X...", "............X...", "............xxxx", null, true); Crash(t, 0, 12, 0.5); Dives(t, 0, ".............124", 0.8); SubBass(t, 0, "12:A1:3!", 0.9, 700);
        for (int side = -1; side <= 1; side += 2) { var o = new float[(int)(DoorOpen * SR)]; var f = new Svf(); for (int i = 0; i < o.Length; i++) { double u = i / (double)o.Length; f.P(t.R.Bi(), 350 * Math.Pow(15, u), 1.6); o[i] = (float)(f.Band * u * u * Math.Min(1, (1 - u) * 60)); } t.Add("fx", o, 0, 0.5, side * 0.8); }
        SynLead(t, 1, Riff("hawk", 4, 14, "!", "!v", 0.92), 0.95); SynLead(t, 1, Riff("hawk", 5, 14, "!", "!v", 0.92), 0.7, 0, "harm", 2800, -0.35); Stabs(t, 1, "0:A3+E4:2! 3:A3+E4:1 4:C4+G4:2! 6:Bb3+F4:2!~ 8:A3+C4+E4+B4:4!", 4200, 0.9);
        SeqBass(t, 1, "A1", "RrorR...........", 1100); SeqBass(t, 1, "C2", "....Rr..........", 1400); SeqBass(t, 1, "A#1", "......Rr........", 1700); SeqBass(t, 1, "A1", "........RrorRror", 1300); SubBass(t, 2, "0:A1:14!", 0.85, 500);
        Machine(t, 1, "X..xX...X.......", "....X...X.....x.", "x.x.x.x.xoxoxoxo", null, true); Machine(t, 2, "X...............", "X...............", NoHat, null, true); Crash(t, 1, 8, 0.55); Dives(t, 1, "......1.......12", 0.7); Dives(t, 2, "4", 0.8);
        Pads(t, 1, "8:A3+C4+E4+B4:8", 2800, 0.02, 0.85); Pads(t, 2, "0:A3+C4+E4+G4:13", 2200, 0.05, 0.8); Arps(t, 2, "A4 C5 E5 B5", UpDown, 3400, 0.6); Bells(t, 2, "0:E6:6!", 0.6); HawkMix(t); return Level(t);
    }

    // ---- crow: slack strings dragged through a broken amplifier, a floor tom, feedback; what is left is the lounge picking. 84 for 92 BPM ----
    static Track CrowGate()
    {
        var t = Door("crow", Dmin, 8203); Slab(t, 0, "13:D2:2!", 1, 4); LooseBass(t, 0, "13:D1:2!", 0.8, 0.9); Garage(t, 0, ".............X..", ".............X..", ".............X..", 2, 0.35); Tumble(t, 0, "..............34", 0.85);
        Slab(t, 1, Riff("crow", 2, 14), 1, 4, 0.05, 0.2); LooseBass(t, 1, Riff("crow", 1, 14), 0.9, 0.9); Lead(t, 1, Riff("crow", 4, 12, "!", "!v"), 0.95); Lead(t, 1, Riff("crow", 3, 12), 0.7, "harm");
        Garage(t, 1, "X..xX.x.X.....x.", "....X...X.......", "X...X...X.......", 2, 0.35); Garage(t, 2, "x...............", "x...............", "X...............", 2, 0.22); Tumble(t, 1, "......3.4...o.34", 0.8);
        Howls(t, 1, "11:F5:11", 0.7, 0.6, 0.8, 0.3); Slab(t, 2, "0:D2:12", 0.6, 9, 0.3); Picked(t, 2, "2:D3:9 4:A3:8 6:F4:6! 8:E4:6 10:D4:5", 0.85, 4); CrowMix(t, true); return Level(t);
    }

    // ---- peacock: the riff is the climb, cries and stabs over a snare that speeds up; its last note is the drop, and the wobble slows down like something falling asleep. 144 for 140 BPM ----
    static Track DubGate()
    {
        var t = Door("dub", FminDark, 8204); Half(t, 0, "............X...", "............X...", "............x.xx"); t.Add("sub", Dub.Sub(29, 0.35, 0.9), t.T(0, 12)); Wide(t, 0, "F3 C4 F4", "............X...", 3, 3600, 0.9);
        Cries(t, 1, Riff("dub", 4, 10, "!", "!v", 0.9), 0.95); Boxes(t, 1, Riff("dub", 5, 12), 0.9); Wubs(t, 1, "0:F1:5!d 6:F1:2d 8:Ab1:3!d 12:Gb1:2.5!d", 0.9, 3200); Wide(t, 1, "F3 C4 F4", "X.....x.........", 1.6, 4000, 0.8); Wide(t, 1, "Ab3 Eb4 Ab4", "........X.......", 2.5, 4400, 0.85); Wide(t, 1, "Gb3 Db4 Gb4", "............X...", 2, 4800, 0.9);
        for (int i = 0; i < 14; i += i < 8 ? 2 : 1) WideSnare(t, 1, i, 0.2 + 0.035 * i, 0.9 + 0.045 * i, 0.05); t.Drum(1, "X.....x.X...X...", (v, g) => Dub.Kick(t.R, v), "kick", 1, 0, 0);
        Impact(t, 2); Half(t, 2, "X.....x.........", "X.......X.......", "....x.x.x.x.x.x."); Wubs(t, 2, "0:F1:6!x 6:F1:4!sh 10:F1:6!t", 1, 3400); Wide(t, 2, "F3 Ab3 C4 G4", "X...............", 7, 4200, 0.9); Half(t, 3, "X...............", "........x.......", NoHat); Wubs(t, 3, "0:F1:8!e 8:F1:4q", 0.95, 2600); Boxes(t, 3, "0:F5:3! 3:C5:3 6:F5:4", 0.7);
        DubMix(t); return Level(t);
    }

    // ---- panda: the needle finds the break, two rubs and an upright bass walk in alone; then the bass, a slice of old horns and a koto say it together. The record is stopped by hand and the koto has the last word. 96 for 90 BPM ----
    static Track RapGate()
    {
        var t = Door("rap", Gmin, 8205); Break(t, 0, "............X.x.", "..............X.", "............x.xx", 0.32, null, 1.8); Turntable(t, 0, "12:t 13:c 15:c", 1.3); Upright(t, 0, "12:G1:1.5! 14:D2:1 15:F#1:1~", 1);
        Upright(t, 1, Riff("rap", 1, 7), 1); Upright(t, 1, Riff("rap", 2, 7), 0.8); Chops(t, 1, Riff("rap", 3, 5, "!h", "!h", 0.95), 1); Chops(t, 1, Riff("rap", 4, 5, "!h", "!h", 0.95), 0.95); Horns(t, 1, Riff("rap", 3, 5, "!", "!f", 0.8), 0.7, "horns"); Koto2(t, 1, Riff("rap", 5, 7, "!", "!v"), 0.95); Koto2(t, 1, Riff("rap", 4, 7), 0.8);
        Break(t, 1, "X..x..x.X.x.....", "....X..gX...X..g", "x.xgx.xgx.xgx.x.", 0.32, "..............x.", 1.7); Turntable(t, 1, "2:c 5:f 12:c 13:c 14:b", 1.2); Chops(t, 1, "8:G3+Bb3+D4+F4:3!p", 0.7);
        Break(t, 2, "X.....x.........", "X...............", NoHat, 0.3, null, 1.7); Upright(t, 2, "0:G1:9!", 0.95); t.Add("bass", Dub.Sub(31, 1.3, 0.8, 12, 0.5), t.T(2, 0), 0.4); Chops(t, 2, "0:G3+Bb3+D4+F4:5!p", 0.8); Koto2(t, 2, "2:D5:1! 3:F5:1! 4:G5:8!v", 0.9); Vinyl(t, 1.8);
        RapEq(t); t.Fx("horns", () => Biquad.LowPass(2400).P); Echo(t, "koto", t.Step16 * 3, 0.3, 3); t.Mix("kick", -4.5, 0.05); t.Mix("snare", -1, 0.14); t.Mix("hats", -11, 0.08); t.Mix("bass", -2, 0.03); t.Mix("chops", -5, 0.12); t.Mix("horns", -11, 0.2); t.Mix("koto", -3.5, 0.2); t.Mix("scratch", 0.5, 0.1); t.Mix("vinyl", -20); t.Finish(-15, 0.72, 0.45, glue: 2); return Level(t);
    }

    // ---- rat: two clicks of the sticks, buzzsaw chords, and the gang shouts every note; it stops dead, says it once more and leaves the chord on. 192 BPM, the riot's tempo ----
    static Track PunkGate()
    {
        var t = Door("punk", Adark, 8206); Garagekit(t, 0, "........X.......", "........X...XXXX", "........X.......", 2, 0.45); Buzz(t, 0, "8:A2:2!", 0.95); PickBass(t, 0, "8:A1:2!", 0.95); Count(t, 0, "........X...X...");
        Buzz(t, 1, Riff("punk", 2, 5, "!", "!", 0.9), 0.98); PickBass(t, 1, Riff("punk", 1, 5, "!", "!", 0.9), 0.95); Gang(t, 1, Riff("punk", 4, 4, "!", "!", 0.8), 0.95, 2, 11); Shami(t, 1, Riff("punk", 5, 5), 0.9); Shami(t, 1, Riff("punk", 4, 5), 0.8, 0, -0.2);
        Garagekit(t, 1, "X...X.X.X...X...", "....X.X.X...X.XX", "X.x.X.x.X.x.X.x.", 1, 0.35); Garagekit(t, 2, "X.......X..XX...", "X.......X..XX...", "X.......X...X...", 2, 0.45);
        Buzz(t, 2, "8:A2:2! 11:A2:1 12:A2:28!j", 1); PickBass(t, 2, "8:A1:2! 11:A1:1 12:A1:28!", 0.95); Gang(t, 2, "12:A3:4!", 1, 1, 11); Shami(t, 2, "12:E5:2! 14:E5:2! 16:G5:3! 19:E5:2 21:C#5:10!v~", 0.9); PunkMix(t); return Level(t);
    }

    // ---- owl: one chord and a harmonic in the dark, then octave guitars and the singing one over a wall, choir behind; it ends on picking that nobody answers. 168 for 160 BPM ----
    static Track OwlGate()
    {
        var t = Door("owl", Bmin, 8207); var k = new OwlKit(8307); Wall(t, 0, "b", "..........X-----", 0.9); Low(t, 0, "10:B1:5!", 0.9, 0.6); Ghosts(t, 0, "10:F#5:6!", 0.9); t.Add("kick", k.Kick(1), t.T(0, 10)); t.Add("cym", k.Crash(0.8), t.T(0, 10), 1, 0.4); Roll(t, k, 0, "............0123", 0.6, 0.95);
        Octaves(t, 1, Riff("owl", 3, 14), 0.95); Voice(t, 1, Riff("owl", 4, 22, "!", "!v"), 1, "voice", 0, 0); Wall(t, 1, "bbbbbbbbDDDDCCCC", "X-----X-X---X---", 0.95); Wall(t, 2, "b", "X---------------", 1); Wall(t, 3, "b", "X-----------....", 0.6); Low(t, 1, Riff("owl", 1, 15), 0.95, 0.7); Low(t, 3, "0:B1:12", 0.8, 0.4);
        Drums(t, k, 1, "X.....X.X...X.x.", "....X.......X...", "X.x.X.x.X.x.X.x.", 'o', 0.8); Drums(t, k, 2, "X.....X.x.......", "X.......X.....gg", "X.......X.......", 'c'); Drums(t, k, 3, "X...............", "................", "X...............", 'c', 0.7); t.Add("toms", k.Tom(3, 1), t.T(2, 0));
        Sing(t, 1, "8:F#3+B3+D4:4 12:G3+C4+E4:4~", 0.7, 0.8, 0.05); Sing(t, 2, "0:F#3+B3+D4+F#4:26!", 0.9, 1, 0.02); Pick(t, 3, "b", "..1.3.4.5..4.3..", 0.8, "clean", -0.1); Voice(t, 3, "8:F#4:8v", 0.7); OwlIntroMix(t); return Level(t);
    }

    // ---- flamingo: a flash of air, then four on the floor; saws, plucks and a chopped voice sing it, and a koto remembers the hook of the duel. 120 for 128 BPM ----
    static Track PopGate()
    {
        var t = Door("pop", Emaj, 8208); var p = new PopRig(t, 8308); p.Kick(0, "..............X."); p.Clap(0, "..............X."); foreach (int s in new[] { -1, 1 }) t.Add("fx", Pop.Air(t.R, 1.2, 6500, 1400, u => Math.Exp(-u * 5) * Math.Min(1, u * 900), 0.6), 0, 1.3, s * 0.85); p.Glass(0, "14:C#6+G#6:2!", 0.8);
        void Chord(string notes, int bar, double step, double len, double vel) { double at = t.T(bar, step), d = t.T(bar, step + len) - at - 0.03; foreach (double m in M(notes)) for (int s = -1; s <= 1; s += 2) t.Add("saw", Pop.Super(t.R, m, d, vel, 4200, 0.16, 0.45), at, 1, s * 0.75); }
        Chord("C#4 G#4", 1, 0, 5, 0.9); Chord("C#4 G#4", 1, 6, 2, 0.75); Chord("E4 B4", 1, 8, 4, 0.95); Chord("D4 A4", 1, 12, 4, 0.95); Chord("C#4 E4 G#4 B4", 2, 0, 12, 1);
        string riff = Riff("pop", 5, 10, "!", "!", 0.92); p.Lead(1, riff, 0.95); p.Pluck(1, riff, 0.95); p.Sing(1, Riff("pop", 4, 10, "!", "!", 0.8), 0.9); t.Play(1, Riff("pop", 2, 12), n => t.Add("sub", Pop.Sub(n.Midi[0], n.Dur, n.Vel), n.T), 0.9, 0); t.Play(1, Riff("pop", 2, 8, "!", "!", 0.6), n => t.Add("rub", Pop.Rubber(t.R, n.Midi[0] + 12, n.Dur, n.Vel, 1700), n.T), 0.9, 0);
        p.Kick(1, Floor4); p.Kick(2, "X...X...X......."); p.Clap(1, "....X.......X.xx"); p.Clap(2, "X...X..........."); p.Open(1, OffHat); p.Open(2, "..x...x........."); p.Hat(1, Hats16, 0.6); p.Hit(2, 0.9); p.Koto(2, "4:E5:3! 7:C#5:3 10:B4:2 12:C#5:10!v", 0.95); p.Glass(2, "2:G#5:2 6:C#6:2 10:E6:6", 0.7); p.Breathe(0.5, "saw", "rub", "lead"); PopIntroMix(p); return Level(t);
    }

    // ---- mantis: piano in octaves, one clean clap, a choir that says "oh" on every note, a sub. Nobody is early, nobody is late, nobody is there. 120 BPM, as in his first act ----
    static Track MantisGate()
    {
        var t = Door("mantis", Bmin, 8209); t.Human = 0; var p = new PopRig(t, 8309); t.Scale = Bmin; p.Kick(0, "............X..."); p.Clap(0, "............X...");
        string high = Riff("mantis", 4, 14, "!", "!", 0.95), low = Riff("mantis", 3, 14, "!", "!", 0.95); Grand(t, 1, high, 0.95); Grand(t, 1, Riff("mantis", 5, 14, "!", "!", 0.95), 0.75); Grand(t, 1, low, 0.85);
        // B minor, B minor, D, A, and home: the shortest way through the charts
        Grand(t, 1, "0:F#4+D4:5! 6:F#4+D4:1.8! 8:F#4+A4:3.8! 12:E4+A4:3.8!", 0.7); Grand(t, 2, "0:B2+F#3+D4+F#4:14!", 0.8); Sing(t, 1, high, 0.9, 0.3, 0.02); Sing(t, 2, "0:F#4+D5:14!", 0.7, 0.3, 0.02);
        t.Play(1, Riff("mantis", 1, 12, "!", "!", 0.95), n => t.Add("sub", Pop.Sub(n.Midi[0], n.Dur, n.Vel), n.T), 0.9, 0);
        p.Kick(1, "X...X...X...X..."); p.Kick(2, "X..............."); p.Clap(1, "....X.......X..."); p.Clap(2, "X..............."); p.Hat(1, "X.X.X.X.X.X.X.X.", 0.5); MantisMix(p); return Level(t);
    }

    /// <summary>All of them as loud as the old one.</summary>
    static Track Level(Track t) { double g = Db(-15.5 - Loudness(t.L, t.Rt)); if (g < 1) Master.Gain(t.L, t.Rt, g); return t; }

    // ---------- is it still the same riff? ----------
    /// <summary>
    /// Listens to a finished sting at the five moments where the notes should be. ranks: place of the right pitch among all twelve, octaves added together (1 = strongest). lifts: how much louder it gets there, in dB, 25 ms after against 25 ms before.
    /// </summary>
    static (int[] ranks, double[] lifts) Hear(float[] m, int root, double[] at, double unit)
    {
        var ranks = new int[5]; var lifts = new double[5]; int[] len = { 3, 1, 2, 2, 3 };
        for (int k = 0; k < 5; k++)
        {
            int a = (int)((at[k] + 0.015) * SR), n = (int)(Math.Min(0.3, len[k] * unit * 0.85) * SR);
            double Power(double midi) { double w = 2 * Math.PI * Hz(midi) / SR, c = 0, s = 0; for (int i = 0; i < n; i++) { double v = m[a + i] * (0.5 - 0.5 * Math.Cos(2 * Math.PI * i / n)); c += v * Math.Cos(w * i); s += v * Math.Sin(w * i); } return c * c + s * s; }
            // from A3 up: below that a semitone is narrower than a short note can show
            var pc = new double[12]; for (int midi = 57; midi < 93; midi++) pc[midi % 12] += Power(midi); double mine = pc[(root + GateSteps[k]) % 12]; ranks[k] = 1 + pc.Count(v => v > mine);
            double Energy(double t) { double e = 1e-9; int p = (int)(t * SR); for (int i = 0; i < SR / 40; i++) if (p + i >= 0) e += m[p + i] * m[p + i]; return 10 * Math.Log10(e); }
            lifts[k] = Energy(at[k]) - Energy(at[k] - 0.028);
        }
        return (ranks, lifts);
    }
    static float[] Middle(Track t) { var m = new float[t.N]; for (int i = 0; i < m.Length; i++) m[i] = (t.L[i] + t.Rt[i]) / 2; return m; }
    /// <summary>Every boss: the right five pitches at the right five moments, the third with the open door. The victory sting, heard in the same way, must not pass, or the check would mean nothing.</summary>
    public static int CheckGates()
    {
        int bad = 0; var wrong = Middle(Victory()); foreach (var (voice, g) in Gates)
        {
            var t = g.Make(); int root = Track.Midi(g.Root + "4"); var (ranks, lifts) = Hear(Middle(t), root, g.Times, g.Unit); var (other, _) = Hear(wrong, root, g.Times, g.Unit); double door = g.Times[2] - DoorOpen;
            bool ok = Same(ranks) && !Same(other) && Math.Abs(door) < 0.001 && Math.Abs(t.N / (double)SR - GateLength) < 0.01; if (!ok) bad++;
            Console.WriteLine($"gate riff {voice,-10} in {g.Root,-2} pitch ranks {string.Join(" ", ranks)}  rise {string.Join(" ", lifts.Select(x => $"{x,5:F1}"))} dB  notes at {string.Join(" ", g.Times.Select(x => x.ToString("F2")))} s  (victory sting: {string.Join(" ", other)}){(ok ? "" : "  FAIL")}");
        }
        return bad;
        // the second strongest is allowed: the fifth of a power chord is often as loud as its root
        static bool Same(int[] r) => r.All(x => x <= 2) && r.Count(x => x == 1) >= 3;
    }
}

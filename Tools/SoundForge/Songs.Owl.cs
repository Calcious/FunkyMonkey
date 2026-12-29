using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Music for Emo Owl: B minor around 160 BPM, melody first. One tune runs through all six songs, the letter he never sent: up a fifth, one step, one more, and a long sigh down. Each time it climbs a little higher, and it never gets home.
/// In the attic it is picked on a guitar with one string out of tune, on the roof the band shouts it, in the belfry only its ghost is left, the nave gives it to the piano and the strings, on the spire it moves up a tone,
/// and under the black moon a koto and a guitar fight for it until they play it together.
/// </summary>
public static partial class Songs
{
    const string Bmin = "B C# D E F# G A A#";
    /// <summary>The tune, eight bars over b G D A b G e F. Its rhythm (long, long, short, long) comes back three times: that is what stays in the ear.</summary>
    static readonly string[] Ache = { "0:F#4:4/ 4:B4:6!v 10:C#5:2 12:D5:4", "0:D5:6v 6:C#5:2 8:B4:8v", "0:F#4:4/ 4:B4:6!v 10:C#5:2 12:E5:4", "0:E5:6v 6:D5:2 8:C#5:8v", "0:F#5:6!b 6:E5:2 8:D5:4 12:C#5:4", "0:D5:6v 6:B4:2 8:G4:8v", "0:G4:4 4:B4:6!v 10:E5:2 12:D5:4", "0:C#5:8!b 8:A#4:7v" };
    /// <summary>A second voice below it, mostly sixths and thirds.</summary>
    static readonly string[] AcheLow = { "0:D4:4 4:F#4:6!v 10:A4:2 12:B4:4", "0:B4:6v 6:A4:2 8:G4:8v", "0:D4:4 4:F#4:6!v 10:A4:2 12:C#5:4", "0:C#5:6v 6:B4:2 8:A4:8v", "0:D5:6!v 6:C#5:2 8:B4:4 12:A4:4", "0:B4:6v 6:G4:2 8:D4:8v", "0:E4:4 4:G4:6!v 10:B4:2 12:B4:4", "0:A#4:8!v 8:F#4:7v" };
    /// <summary>What the last two bars become when the song is allowed to answer.</summary>
    static readonly string[] AcheEnd = { "0:G4:4 4:B4:4! 8:D5:4 12:F#5:4", "0:G5:4!b 4:F#5:4 8:E5:4 12:C#5:4" }, AcheEndLow = { "0:E4:4 4:G4:4! 8:B4:4 12:D5:4", "0:E5:4! 4:D5:4 8:C#5:4 12:A#4:4" };
    const string AcheWay = "bGDAbGeF";
    /// <summary>The verse: he repeats himself and gives up, bar after bar. Over b A G e b A G F.</summary>
    static readonly string[] Plea = { "4:F#4:2 6:F#4:2 8:E4:2 10:D4:6v", "4:E4:2 6:E4:2 8:D4:2 10:C#4:6v", "4:D4:2 6:D4:2 8:E4:2 10:F#4:4v 14:D4:2", "0:E4:6v 6:D4:2 8:B3:7v", "4:F#4:2 6:F#4:2 8:E4:2 10:D4:6v", "4:E4:2 6:E4:2 8:F#4:2 10:A4:6v", "0:B4:6!v 6:A4:2 8:F#4:4 12:D4:4", "0:C#4:8v 8:A#3:4 12:C#4:4" };
    const string PleaWay = "bAGebAGF";
    /// <summary>The hook of the duel for two guitars in octaves: three, three, two.</summary>
    static readonly string[] OwlHook = { "0:B3:3! 3:D4:3 6:C#4:2 8:B3:2 10:F#4:6!v", "0:D4:3! 3:C#4:3 6:B3:2 8:A3:2 10:B3:6v", "0:B3:3! 3:D4:3 6:C#4:2 8:E4:2 10:F#4:6!v", "0:A4:3! 3:F#4:3 6:E4:2 8:C#4:4v 12:D4:2 14:C#4:2", "0:B3:3! 3:D4:3 6:C#4:2 8:B3:2 10:F#4:6!v", "0:D4:3! 3:C#4:3 6:B3:2 8:A3:2 10:B3:6v", "0:G4:3! 3:F#4:3 6:E4:2 8:D4:2 10:E4:6v", "0:F#4:3! 3:E4:3 6:C#4:2 8:A#3:4 12:C#4:4v" };
    const string HookWay = "bGDAbGeF";

    // ---------- chords ----------
    /// <summary>Six strings of an open chord, low to high. Ninths and fourths are left ringing on purpose.</summary>
    static readonly Dictionary<char, string> Open = new() { ['b'] = "B2 F#3 B3 C#4 D4 F#4", ['G'] = "G2 D3 G3 A3 B3 F#4", ['D'] = "D3 A3 C#4 E4 F#4 A4", ['A'] = "A2 E3 A3 B3 C#4 E4", ['e'] = "E2 B2 G3 B3 D4 F#4", ['F'] = "F#2 C#3 F#3 A#3 C#4 E4", ['f'] = "F#2 C#3 F#3 A3 C#4 E4", ['C'] = "C3 G3 B3 E4 F#4 G4" };
    static readonly Dictionary<char, string> Root = new() { ['b'] = "B2", ['G'] = "G2", ['D'] = "D3", ['A'] = "A2", ['e'] = "E2", ['F'] = "F#2", ['f'] = "F#2", ['C'] = "C3", ['p'] = "C#3", ['q'] = "A2", ['s'] = "G#2" };
    static readonly Dictionary<char, string> Wide4 = new() { ['b'] = "F#3 B3 D4 F#4", ['G'] = "G3 B3 D4 G4", ['D'] = "F#3 A3 D4 F#4", ['A'] = "E3 A3 C#4 E4", ['e'] = "G3 B3 E4 G4", ['F'] = "F#3 A#3 C#4 F#4", ['f'] = "F#3 A3 C#4 F#4", ['C'] = "G3 C4 E4 G4" };
    static char ChordAt(string chords, int step) => chords[Math.Min(chords.Length - 1, step * chords.Length / 16)];
    /// <summary>Two bars of a tune in the time of one, for songs that count half as fast.</summary>
    static string Squeeze(string a, string b)
    {
        static IEnumerable<string> Half(string p, double at) => p.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => { var q = x.Split(':'); int k = 0; while (k < q[2].Length && char.IsDigit(q[2][k])) k++; return FormattableString.Invariant($"{double.Parse(q[0]) / 2 + at}:{q[1]}:{double.Parse(q[2][..k]) / 2}{q[2][k..]}"); });
        return string.Join(' ', Half(a, 0).Concat(Half(b, 8)));
    }

    // ---------- players ----------
    /// <summary>Picking, one digit per string (0 lowest) on a line of sixteenths. Strings ring until the bar is over. Thumb notes lie a little under, the highest one a little over.</summary>
    static void Pick(Track t, int bar, string chords, string line, double vel, string bus = "clean", double pan = 0, double tone = 0.4, double late = 0, double flat = 0)
    {
        for (int i = 0; i < 16; i++)
        {
            if (!char.IsDigit(line[i])) continue; int s = line[i] - '0'; double m = Track.Midi(Open[ChordAt(chords, i)].Split(' ')[s]), ring = Math.Max(3, Math.Min(9, 17.5 - i)) * t.Step16, v = Clamp(vel * (s == 0 ? 1.05 : s == 5 ? 1.1 : 0.88) * (i % 8 == 0 ? 1.12 : i % 4 == 0 ? 1.03 : 0.93) * (1 + 0.08 * t.R.Gauss()), 0.1, 1);
            if (flat != 0 && m >= 55 && m <= 58) m -= flat; t.Add(bus, Owl.String(t.R, m, ring, v, 0, tone), t.T(bar, i) + late + (0.006 * t.R.Gauss() + (s == 0 ? -0.004 : 0.003)), 1, Clamp(pan + (s - 2.5) * 0.07, -1, 1));
        }
    }
    const string PickA = "0.1.3.4.5.4.3.1.", PickB = "0..2..4.5..4..2.", PickC = "0.2.3.5.4.3.5.2.", PickD = "0..1.3.4..5.4.3.";
    /// <summary>The other guitar: only harmonics.</summary>
    static void Ghosts(Track t, int bar, string p, double vel = 0.7, string bus = "ghost", double pan = 0.4) => t.Play(bar, p, n => { foreach (double m in n.Midi) t.Add(bus, Owl.Harmonic(t.R, m, n.Dur, n.Vel), n.T, 1, pan); }, vel, 7);
    /// <summary>
    /// Two rhythm guitars, two performances. strokes: X hard and open, x open, M and m with the hand on the strings, - lets it ring, . silence. chords: one letter, or several that share the bar.
    /// </summary>
    static void Wall(Track t, int bar, string chords, string strokes, double vel = 0.86, int sides = 3)
    {
        for (int side = 0; side < 2; side++) if ((sides & (1 << side)) != 0) for (int i = 0; i < 16; i++)
        {
            char c = strokes[i]; if (c is '.' or '-') continue; int len = 1; while (i + len < 16 && strokes[i + len] == '-') len++; bool mute = c is 'm' or 'M'; double root = Track.Midi(Root[ChordAt(chords, i)]), v = vel * (c is 'X' or 'M' ? 1.08 : 0.84) * (1 + 0.07 * t.R.Gauss()), at = t.T(bar, i) + 0.0028 * t.R.Gauss() + (side == 1 ? 0.007 : 0), dur = mute ? Math.Min(0.16, len * t.Step16) : len * t.Step16 - 0.012; bool down = i % 2 == 0;
            double[] iv = { 0, 7.02, 12 }, g = { 1, mute ? 0.55 : 0.85, mute ? 0.25 : 0.62 }; for (int k = 0; k < 3; k++) t.Add(side == 0 ? "gL" : "gR", Owl.String(t.R, root + iv[k] + (side == 0 ? 0.03 : -0.03), dur, Clamp(v * g[k], 0.05, 1), mute ? (c == 'M' ? 0.55 : 0.75) : 0, side == 0 ? 0.7 : 0.55), at + (down ? k : 2 - k) * 0.0022);
        }
    }
    /// <summary>The octave guitars: each note with its octave, left and right separately.</summary>
    static void Octaves(Track t, int bar, string p, double vel = 0.8, int up = 0) { for (int s = 0; s < 2; s++) { int side = s; t.Play(bar, p, n => { var hand = n.Dur > 0.3 ? Owl.Hand(t.R, 0, 0.05, 0.22) : null; for (int k = 0; k < 2; k++) t.Add(side == 0 ? "oL" : "oR", Owl.String(t.R, n.Midi[0] + 12 * k + (side == 0 ? 0.04 : -0.04), n.Dur, n.Vel * (k == 0 ? 0.8 : 1), 0, 0.6, hand), n.T + 0.002 * k); }, vel, 4, side * 7, up); } }
    /// <summary>
    /// The voice that has no words: one guitar that sings. / slides into the note, b bends a whole tone up to it, v lets it tremble, w lets it tip over into feedback at the end.
    /// </summary>
    static void Voice(Track t, int bar, string p, double vel = 0.82, string bus = "voice", int up = 0, double late = 5) => t.Play(bar, p, n =>
    {
        bool sing = n.Is('v') || n.Is('b') || n.Is('w') || n.Dur > 0.5; double from = n.Is('b') ? -2 : n.Is('/') ? -3 : n.Dur > 0.25 ? -0.35 : 0, glide = n.Is('b') ? 0.17 : n.Is('/') ? 0.075 : 0.04;
        t.Add(bus, Owl.String(t.R, n.Midi[0], n.Dur + 0.03, n.Vel, 0, 0.55, Owl.Hand(t.R, from, glide, sing ? 0.42 : 0.08), n.Is('!') ? 1 : 0.55), n.T); if (n.Is('w')) t.Add("howl", Gru.Howl(t.R, n.Midi[0] + 12, n.Dur * 0.85, 0.8, n.Dur * 0.6, 0.9, 0.35, n.Midi[0], n.Dur * 0.5), n.T + n.Dur * 0.35, 1, -0.2);
    }, vel, 6, late, up);
    /// <summary>One note as fast as the hand can go, down and up, swelling between two strengths.</summary>
    static void Trem(Track t, int bar, string p, double v0, double v1, string bus = "trem", int up = 0, double pan = 0) => t.Play(bar, p, n =>
    { double step = t.Step16 / (t.Bpm > 120 ? 1 : 2); int k = Math.Max(1, (int)Math.Round((n.Dur + 0.012) / step)); for (int i = 0; i < k; i++) foreach (double m in n.Midi) t.Add(bus, Owl.String(t.R, m, step * 1.1, Clamp(Lerp(v0, v1, (n.Step + i * step / t.Step16) / 16) * (i % 2 == 0 ? 1 : 0.8) * (1 + 0.06 * t.R.Gauss()), 0.05, 1), 0, 0.6, null, 0.6), n.T + i * step + 0.0025 * t.R.Gauss(), 1, pan); }, 1, 2, 0, up);
    /// <summary>g is a dead note, / slides up into it.</summary>
    static void Low(Track t, int bar, string p, double vel = 0.82, double grit = 0.5, int up = 0) => t.Play(bar, p, n => t.Add("bass", Owl.Bass(t.R, n.Midi[0], n.Dur, n.Vel, grit, n.Is('/') ? -3 : 0, n.Is('g')), n.T), vel, 3, 2, up);
    static void Grand(Track t, int bar, string p, double vel = 0.6, int up = 0, double pan = 0) => t.Play(bar, p, n => { int k = 0; foreach (double m in n.Midi) t.Add("piano", Owl.Piano(t.R, m, n.Dur, Clamp(n.Vel * (0.94 + 0.1 * k), 0.05, 1)), n.T + 0.007 * k++, 1, Clamp(pan + (m - 62) / 60, -0.6, 0.6)); }, vel, 7, 0, up);
    /// <summary>Bowed parts, played by two desks at the two sides. s shivers.</summary>
    static void Bows(Track t, int bar, string p, double vel = 0.7, string bus = "strings", double att = 0.12, double swell = 0, int up = 0, double pan = 0) => t.Play(bar, p, n => { foreach (double m in n.Midi) for (int s = -1; s <= 1; s += 2) t.Add(bus, Owl.Bowed(t.R, m, n.Dur + 0.03, n.Vel, att, swell, 4, n.Is('s')), n.T + 0.008 * t.R.NextDouble(), 1, Clamp(pan + s * 0.55, -1, 1)); }, vel, 8, 0, up);
    static void Sing(Track t, int bar, string p, double vel = 0.7, double open = 0.6, double att = 0.25, int up = 0) => t.Play(bar, p, n => { int k = 0; foreach (double m in n.Midi) { t.Add("choir", Owl.Choir(t.R, m, n.Dur + 0.04, n.Vel, open, att), n.T, 1, k % 2 == 0 ? -0.6 : 0.6); t.Add("choir", Owl.Choir(t.R, m, n.Dur + 0.04, n.Vel, open, att), n.T, 1, k % 2 == 0 ? 0.35 : -0.35); k++; } }, vel, 6, 0, up);
    /// <summary>The koto. v presses the string up, r is played as a tremolo of sixteenths.</summary>
    static void Harp(Track t, int bar, string p, double vel = 0.8, int up = 0, double pan = 0.3) => t.Play(bar, p, n => { int k = n.Is('r') ? Math.Max(1, (int)Math.Round((n.Dur + 0.012) / t.Step16)) : 1; for (int i = 0; i < k; i++) foreach (double m in n.Midi) t.Add("koto", Owl.Koto(t.R, m, k == 1 ? n.Dur : t.Step16 * 1.4, Clamp(n.Vel * (i == 0 ? 1 : i % 2 == 0 ? 0.8 : 0.62), 0.05, 1), n.Is('v') ? 1 : 0), n.T + i * t.Step16 + (i == 0 ? 0 : 0.002 * t.R.Gauss()), 1, pan); }, vel, 3, 0, up);

    // ---------- drums ----------
    static void Drums(Track t, OwlKit k, int bar, string kick, string snare, string cym, char kind = 'h', double gain = 1)
    {
        t.Drum(bar, kick, (v, g) => k.Kick(v), "kick", 1, 0, 1.5); t.Drum(bar, snare, (v, g) => k.Snare(g ? v * 0.75 : v), "snare", 1, 0.03, 2, 3);
        t.Drum(bar, cym, (v, g) => kind switch { 'h' => k.Hat(v), 'o' => k.Open(v), 'r' => k.Ride(v), 'b' => k.BellRide(v), _ => k.Crash(v * 0.8) }, "cym", gain * (kind is 'c' ? 0.7 : 1), kind is 'h' or 'o' ? -0.35 : 0.4, 2.5);
    }
    static void Smash(Track t, OwlKit k, int bar, double step = 0, double v = 0.95, double pan = -0.45) => t.Add("cym", k.Crash(v), t.T(bar, step) + 0.001, 1, pan);
    /// <summary>Toms, 0 high to 3 the floor tom, growing from one strength to another. The left hand is the weaker one.</summary>
    static void Roll(Track t, OwlKit k, int bar, string seq, double v0 = 0.7, double v1 = 0.95)
    { for (int i = 0; i < 16; i++) if (char.IsDigit(seq[i])) { int d = seq[i] - '0'; t.Add("toms", k.Tom(d, Clamp(Lerp(v0, v1, i / 15.0) * (i % 2 == 0 ? 1 : 0.8) * (1 + 0.06 * t.R.Gauss()), 0.1, 1)), t.T(bar, i) + 0.0025 * t.R.Gauss(), 1, 0.6 - 0.4 * d); } }
    /// <summary>Snare strokes that grow, for the bar before something big.</summary>
    static void March(Track t, OwlKit k, int bar, string seq, double v0, double v1) { for (int i = 0; i < 16; i++) if (seq[i] != '.') t.Add("snare", k.Snare(Clamp(Lerp(v0, v1, i / 15.0) * (seq[i] == 'X' ? 1.15 : i % 2 == 0 ? 0.95 : 0.75) * (1 + 0.05 * t.R.Gauss()), 0.1, 1)), t.T(bar, i) + 0.002 * t.R.Gauss(), 1, 0.03); }
    static void Beatless(Track t, OwlKit k, int bar, double beats, double g = 1, string bus = "kick") { for (double b = 0; b < 16; b += beats) { t.Add(bus, Owl.Heart(0.95 * g), t.T(bar, b)); t.Add(bus, Owl.Heart(0.6 * g, 0.9), t.T(bar, b) + 0.27); } }
    /// <summary>The basic beat with the drummer's own ideas: four versions, ghost notes in between.</summary>
    static readonly string[] OwlPush = { "X.....X.x.X.....", "X.....x.X.X..x..", "X..x..X.x.X.....", "X.....X.x..xX.x." }, Ghosty = { "....X..g.g..X..g", "....X.....g.X.g.", "....X..g.gg.X...", "....X..g.g..X.gx" };

    // ---------- the rig ----------
    static void Pair(Track t, string left, string right, string bus, double drive, double bright, double honk = 1500, double cross = 0.1)
    {
        foreach (var (name, side) in new[] { (left, 0), (right, 1) }) { var b = t.Bus(name); var amp = new OwlAmp(drive * (side == 0 ? 1 : 0.78), bright * (side == 0 ? 1 : 0.92), side == 0 ? 120 : 105, honk * (side == 0 ? 1 : 0.76)); Run(b[0], t.Loop, amp.P); var g = t.Bus(bus); for (int i = 0; i < t.N; i++) { g[side][i] += b[0][i]; g[1 - side][i] += (float)(b[0][i] * cross); } }
    }
    /// <summary>One amplifier in the middle, with an echo on the dotted eighth that is darker each time.</summary>
    static void Solo(Track t, string bus, double drive, double bright = 5200, double pan = 0, double echo = 0.26, double steps = 3)
    {
        var b = t.Bus(bus); var amp = new OwlAmp(drive, bright, 160, 1250, 0.2); Run(b[0], t.Loop, amp.P); int n = t.N, d = (int)(steps * t.Step16 * SR); var dry = (float[])b[0].Clone(); double gl = Math.Cos((pan + 1) * Math.PI / 4), gr = Math.Sin((pan + 1) * Math.PI / 4); for (int i = 0; i < n; i++) { b[0][i] = (float)(dry[i] * gl); b[1][i] = (float)(dry[i] * gr); }
        for (int k = 1; k <= 3; k++) { Run(dry, t.Loop, Biquad.LowPass(2300).P); Run(dry, t.Loop, Biquad.HighPass(260).P); float g = (float)Math.Pow(echo, k * 0.8); for (int i = 0; i < n; i++) { int j = i - d * k; if (j < 0) { if (!t.Loop) continue; j = ((j % n) + n) % n; } b[k % 2][i] += dry[j] * g; } }
    }
    /// <summary>A clean amp that only just begins to break up, with a slow chorus.</summary>
    static void Shimmer(Track t, string bus, double drive = 2.2, double depth = 1.6) { for (int c = 0; c < 2; c++) { var amp = new OwlAmp(drive, 6200, 110, 2000, 0); Run(t.Bus(bus)[c], t.Loop, amp.P); } Pedal(t, bus, 0.45, depth, 0.6); }
    static Desk OwlDesk(Track t)
    {
        var d = new Desk(t); d.Eq("kick", (62, 1, 2), (290, 1, -4), (3600, 0.9, 5)); d.Eq("snare", (5200, 0.8, 3), (200, 1.2, 1.5), (520, 1.2, -3)); d.Eq("toms", (360, 0.9, -5)); d.Eq("bass", (260, 0.9, -3), (900, 0.8, 2)); d.Cut("cym", 480); d.Cut("guitars", 115); d.Eq("guitars", (300, 0.9, -2)); d.Cut("octaves", 210); d.Cut("voice", 230); d.Cut("clean", 120); d.Cut("trem", 260); d.Pump(0.35, "bass"); return d;
    }

    // ---------- OWL LOUNGE: the attic, 76 BPM, 24 bars. One guitar, one string out of tune, rain on the skylight ----------
    static Track OwlLounge()
    {
        var t = new Track("music.owl.lounge", 76, 24, 0, true, 7701) { Scale = Bmin }; const double flat = 0.2; // the G string has slipped a fifth of a semitone, and nobody has the heart to tune it
        string[] way = { "bG", "DA", "bG", "eF" }, tune = { Squeeze(Ache[0], Ache[1]), Squeeze(Ache[2], Ache[3]), Squeeze(Ache[4], Ache[5]), Squeeze(Ache[6], Ache[7]) }, plea = { Squeeze(Plea[0], Plea[1]), Squeeze(Plea[2], Plea[3]), Squeeze(Plea[4], Plea[5]), Squeeze(Plea[6], Plea[7]) }, pleaWay = { "bA", "Ge", "bA", "GF" };
        void Melody(int bar, string p, double vel) => t.Play(bar, p, n => t.Add("solo", Owl.String(t.R, n.Midi[0], n.Dur + 0.25, n.Vel, 0, 0.45, Owl.Hand(t.R, n.Is('b') ? -2 : n.Is('/') ? -2 : 0, 0.12, n.Is('v') ? 0.28 : 0.04)), n.T, 1, 0.08), vel, 9, 6);
        void Cello(int bar, string p, double vel = 0.7) => Bows(t, bar, p, vel, "cello", 0.3, 0.2, 0, -0.1);
        // 0: only the chord. 4: he begins to say it. 8: the tune. 12: he stops playing, and the piano downstairs remembers it. 16: together. 20: he folds the page
        for (int i = 0; i < 4; i++)
        {
            Pick(t, i, way[i], i == 3 ? "0.1.3.4.5...3..." : i == 1 ? "0.2.3.5.4.3.5.2." : PickA, 0.62 + 0.03 * i, "solo", 0, 0.45, 0, flat);
            Pick(t, 4 + i, pleaWay[i], "0...3...0...3...", 0.5, "solo", -0.05, 0.4, 0, flat); Melody(4 + i, plea[i], 0.72);
            Pick(t, 8 + i, way[i], i % 2 == 0 ? "0.2.3.2.0.2.3.2." : "0.1.3.2.0.1.3.2.", 0.52, "solo", -0.05, 0.4, 0, flat); Melody(8 + i, tune[i], 0.86); Cello(8 + i, new[] { "0:B2:7 8:G2:7", "0:F#2:7 8:E2:7", "0:D3:7 8:B2:7", "0:G2:7 8:F#2:8" }[i], 0.6);
            Pick(t, 16 + i, way[i], i % 2 == 0 ? "0.2.3.2.0.2.3.2." : "0.1.3.2.0.1.3.2.", 0.56, "solo", -0.05, 0.42, 0, flat); Melody(16 + i, i == 3 ? Squeeze(AcheEnd[0], AcheEnd[1]) : tune[i], 0.9);
            Grand(t, 16 + i, new[] { "0:B1+B2:8 4:F#4:2 6:D4:2 8:G1+G2:8 12:D4:2 14:B3:2", "0:D2+D3:8 4:A3:2 6:F#4:2 8:A1+A2:8 12:C#4:2 14:E4:2", "0:B1+B2:8 4:F#4:2 6:D4:2 8:G1+G2:8 12:D4:2 14:G4:2", "0:E2+E3:8 4:G4:2 6:B3:2 8:F#1+F#2:8 12:A#3:2 14:E4:2" }[i], 0.5, 0, -0.2);
            Bows(t, 16 + i, new[] { "0:F#4+D5:8 8:D4+B4:8", "0:F#4+A4:8 8:E4+C#5:8", "0:F#4+D5:8 8:G4+B4:8", "0:G4+B4:8 8:F#4+A#4:8" }[i], 0.5, "strings", 0.5, 0.1); Cello(16 + i, new[] { "0:B2:4 4:C#3:4 8:D3:4 12:B2:4", "0:A2:4 4:D3:4 8:C#3:4 12:A2:4", "0:B2:4 4:F#3:4 8:G3:4 12:D3:4", "0:E3:4 4:B2:4 8:F#2:9" }[i], 0.75);
            Pick(t, 20 + i, i == 3 ? "F" : pleaWay[i], i == 3 ? "0..1..3...4....." : i == 2 ? "0...3...0.1.3..." : "0...3...0...3...", 0.5 - 0.03 * i, "solo", -0.05, 0.4, 0, flat); if (i < 3) Melody(20 + i, plea[i], 0.68 - 0.05 * i);
        }
        Grand(t, 12, "4:F#4:3 6:B4:4 9:C#5:2 10:D5:7", 0.42, 0, -0.35); Grand(t, 13, "8:F#4:3 10:B4:4 13:C#5:2 14:E5:9", 0.42, 0, -0.35); Grand(t, 14, "8:D5+F#3:4 12:B4+D3:5", 0.36, 0, -0.35); Grand(t, 15, "4:C#5+F#2:6 8:A#4:7", 0.34, 0, -0.35);
        Pick(t, 12, "b", "0...............", 0.5, "solo", 0, 0.4, 0, flat); Ghosts(t, 13, "0:F#5:8 3:B5:8", 0.4, "solo", 0.2); Ghosts(t, 14, "0:D6:9", 0.36, "solo", 0.2); Ghosts(t, 15, "12:F#5:4 14:C#6:5", 0.4, "solo", 0.2); Pick(t, 15, "F", "........0..1..3.", 0.45, "solo", 0, 0.4, 0, flat);
        Ghosts(t, 3, "12:B5:4", 0.35, "solo", 0.2); Ghosts(t, 19, "14:F#6:4", 0.35, "solo", 0.2); Ghosts(t, 23, "10:F#5:3 13:C#6:5", 0.36, "solo", 0.2);
        // rain on glass: a soft hush and single drops, some of them fat
        for (int c = 0; c < 2; c++) { var x = new float[t.N]; for (int i = 0; i < x.Length; i++) x[i] = (float)t.R.Bi(); Run(x, true, Biquad.BandPass(1500, 0.4).P); Run(x, true, Biquad.LowPass(4200).P); int m = 0; Run(x, true, v => v * (0.75 + 0.25 * Math.Sin(2 * Math.PI * (3 * (m++ % t.N) / (double)t.N + 0.2 * c)))); var b = t.Bus("rain")[c]; for (int i = 0; i < t.N; i++) b[i] += x[i] * 0.55f; }
        for (int i = 0; i < 420; i++) { double u = Math.Pow(t.R.NextDouble(), 4); t.Add("rain", Ins.Block(700 + 1900 * t.R.NextDouble() * (1 - u), 0.06 + 0.5 * u, 0.004 + 0.012 * u), t.R.NextDouble() * t.N / SR, 1, t.R.Bi() * 0.9); }
        var d = new Desk(t); d.Eq("solo", (112, 2.2, 4), (215, 2, 2.5), (400, 1, -3), (1700, 0.9, 2), (4800, 0.9, 3)); d.Cut("solo", 75); d.Cut("piano", 60, 3400); d.Eq("piano", (330, 0.9, -3)); d.Eq("cello", (300, 1, -3)); d.Cut("strings", 240, 5200);
        d.Put("solo", 0, 0.35, 0.16); d.Put("piano", -8.5, 0.2, 0.7); d.Put("cello", -10, 0.2, 0.4); d.Put("strings", -15, 0.1, 0.6); d.Put("rain", -23, 0, 0.05, (0, 0), (11, 0), (12.3, 3), (15, 3), (16.3, 0));
        d.Finish(-18, 2.2, 0.35, 0.8, 1.25, (0, -1.5), (7.8, -0.5), (8, 0.5), (11.8, 0.5), (12.2, 0), (15.8, 0), (16, 1.5), (19.8, 1.5), (21, 0)); return t;
    }

    // ---------- OWL DUEL (act 1): rain on the roof, 160 BPM, 52 bars ----------
    static Track OwlDuel()
    {
        var t = new Track("music.owl.duel", 160, 52, 0, true, 7702) { Scale = Bmin }; var k = new OwlKit(7752);
        string[] low = { "0:B1:3! 3:B1:3 6:B1:2 8:D2:2 10:F#2:3! 13:E2:1 14:D2:2", "0:G1:3! 3:G1:3 6:G1:2 8:B1:2 10:D2:3! 13:B1:1 14:C#2:2", "0:D2:3! 3:D2:3 6:D2:2 8:A2:2 10:F#2:3! 13:E2:1 14:D2:2", "0:A1:3! 3:A1:3 6:C#2:2 8:E2:2 10:A2:3! 13:E2:1 14:A#1:2/", "0:B1:3! 3:B1:3 6:F#2:2 8:D2:2 10:B1:3! 13:A1:1 14:F#1:2", "0:G1:3! 3:G1:3 6:D2:2 8:G2:2 10:D2:3! 13:G1:1 14:F#1:2", "0:E1:3! 3:E1:3 6:B1:2 8:E2:2 10:G2:3! 13:F#2:1 14:E2:2", "0:F#1:3! 3:F#1:3 6:C#2:2 8:F#2:4! 12:E2:2 14:C#2:2" };
        // 0-3: the arpeggio, alone in a big room. You wait
        for (int i = 0; i < 4; i++) Pick(t, i, "bGDA"[i].ToString(), i % 2 == 0 ? PickA : PickC, 0.6 + 0.07 * i, "clean", -0.15);
        Ghosts(t, 1, "8:F#5:4 12:B5:6", 0.6); Ghosts(t, 2, "8:E6:8", 0.55); Trem(t, 3, "0:E5+A5:16", 0.12, 0.6); March(t, k, 3, "........x.x.xxxX", 0.2, 0.9); t.Add("cym", k.Swell(3 * t.Step16 * 4), t.T(3, 4), 0.8); Low(t, 3, "8:A1:4/ 12:C#2:2 14:E2:2", 0.7);
        // 4-11: the hook, over hands that lie on the strings
        for (int i = 0; i < 8; i++)
        {
            int b = 4 + i; bool end = i == 7, half = i >= 4; Wall(t, b, HookWay[i].ToString(), end ? "X--X--X-X---X---" : i % 4 == 3 ? "M.mM.mMmM.mmX-x-" : "M.mM.mMmM.mM.mmm", 0.86); Low(t, b, low[i], 0.85, 0.6); Octaves(t, b, OwlHook[i], 0.86);
            Drums(t, k, b, end ? "X..X..X.X...X..." : OwlPush[i % 4], end ? "....X.......X.xX" : i == 3 ? "....X..g.g..XxX." : Ghosty[i % 4], half ? "X.x.X.x.X.x.X.x." : "X.o.x.o.X.o.x.o.", half ? 'r' : 'h', half ? 0.9 : 1); if (end) Roll(t, k, b, "..........0.1.23"); if (i is 0 or 4) Smash(t, k, b);
        }
        // 12-19: the verse. Almost everybody goes home; a voice that repeats itself
        for (int i = 0; i < 8; i++)
        {
            int b = 12 + i; string c = PleaWay[i].ToString(); Pick(t, b, c, i % 2 == 0 ? PickB : PickD, 0.6 + 0.02 * i, "clean", 0.35); Voice(t, b, Plea[i], 0.74); if (i >= 4) Wall(t, b, c, i == 7 ? "M.m.M.m.MmMmMMMM" : "M.m.m.m.M.m.m.m.", 0.5 + 0.05 * (i - 4), 2);
            Low(t, b, new[] { "0:B1:6 6:B1:1g 8:D2:4 12:F#2:3 15:B1:1g", "0:A1:6 6:A1:1g 8:C#2:4 12:E2:4", "0:G1:6 6:G1:1g 8:B1:4 12:D2:4", "0:E2:6 6:E2:1g 8:B1:4 12:G1:2 14:A1:2/", "0:B1:3 4:B1:2 6:D2:2 8:F#2:4 12:D2:2 14:B1:2", "0:A1:3 4:A1:2 6:C#2:2 8:E2:4 12:C#2:2 14:A1:2", "0:G1:3 4:G1:2 6:B1:2 8:D2:4 12:G2:2 14:D2:2", "0:F#1:3 4:F#1:2 6:A#1:2 8:C#2:2 10:E2:2 12:F#2:2 14:A#2:2" }[i], 0.72, 0.25);
            Drums(t, k, b, i % 2 == 0 ? "X.....o.x......." : "X.....o.x..o....", i == 7 ? "....x..g.x.xxXXX" : i < 4 ? NoHat : "....x..g....x..g", i < 4 ? "o.g.o.g.o.g.o.gg" : "x.o.x.o.x.o.x.oo", 'h', 0.75); if (i < 4) t.Drum(b, "....x.......x...", (v, g) => k.Rim(v), "snare", 0.8, 0.05, 2, 4);
        }
        Ghosts(t, 13, "0:E6:8", 0.4); Ghosts(t, 15, "8:B5:3 11:E6:6", 0.45); Ghosts(t, 17, "0:C#6:8", 0.4);
        // 20-23: it climbs
        for (int i = 0; i < 4; i++)
        {
            int b = 20 + i; Wall(t, b, "eGAF"[i].ToString(), i == 3 ? "X-----X-----X---" : "X-------x---x---", 0.74 + 0.05 * i); Trem(t, b, new[] { "0:G4+B4:16", "0:B4+D5:16", "0:C#5+E5:16", "0:C#5+F#5:16" }[i], 0.35 + 0.13 * i, 0.5 + 0.14 * i); Voice(t, b, new[] { "0:B4:12v 12:C#5:4", "0:D5:12v 12:E5:4", "0:E5:8v 8:C#5:4 12:E5:4", "0:F#5:14!bw" }[i], 0.84);
            Low(t, b, new[] { "0:E2:4! 4:E2:4 8:D2:4 12:E2:4", "0:G1:4! 4:G1:4 8:B1:4 12:D2:4", "0:A1:4! 4:A1:4 8:C#2:4 12:E2:4", "0:F#2:6! 6:F#2:6! 12:F#1:4!" }[i], 0.85, 0.6); Drums(t, k, b, "X...X...X...X...", i == 3 ? "............XXXX" : NoHat, NoHat); Roll(t, k, b, i == 3 ? "3.2.2.1.1.00...." : i == 2 ? "3.3.2.3.3.2.3.22" : "3...2.3.3...2.3.", 0.45 + 0.12 * i, 0.6 + 0.12 * i); if (i == 0) Smash(t, k, b, 0, 0.7);
        }
        string[] run = { "0:B1:2! 2:B1:2 4:B1:2 6:B1:2 8:B1:2! 10:D2:2 12:F#2:2 14:A1:2", "0:G1:2! 2:G1:2 4:G1:2 6:D2:2 8:G1:2! 10:B1:2 12:D2:2 14:C#2:2", "0:D2:2! 2:D2:2 4:D2:2 6:A2:2 8:F#2:2! 10:D2:2 12:E2:2 14:D2:2", "0:A1:2! 2:A1:2 4:A1:2 6:E2:2 8:C#2:2! 10:E2:2 12:A2:2 14:A#1:2/", "0:B1:2! 2:B1:2 4:F#2:2 6:B1:2 8:B2:2! 10:A2:2 12:F#2:2 14:D2:2", "0:G1:2! 2:G1:2 4:G1:2 6:B1:2 8:D2:2! 10:G2:2 12:D2:2 14:G1:2", "0:E2:2! 2:E2:2 4:E2:2 6:B1:2 8:E2:2! 10:G2:2 12:F#2:2 14:E2:2", "0:F#1:2! 2:F#1:2 4:F#2:2 6:E2:2 8:C#2:2! 10:A#1:2 12:C#2:2 14:E2:2" };
        void Chorus(int at, bool big)
        {
            for (int i = 0; i < 8; i++)
            {
                int b = at + i; string c = AcheWay[i].ToString(); bool end = i == 7; Wall(t, b, c, end ? "X-----X-----X-x-" : i % 2 == 0 ? "X--xx-x-X--xx-x-" : "X--xx-x-X-x-X-x-", 0.92); Low(t, b, run[i], 0.88, 0.65); string tune = big && i >= 6 ? AcheEnd[i - 6] : Ache[i]; Voice(t, b, tune, 0.95); Octaves(t, b, tune, 0.72);
                Drums(t, k, b, big && !end ? "X.x.X.X.x.X.X.x." : OwlPush[i % 4], end ? "....X...X.X.XXXX" : "....X..g.g..X..g", "X...X...X...X...", i % 4 == 0 ? 'o' : big ? 'b' : 'o', 0.95); if (i % 2 == 0) Smash(t, k, b, 0, i % 4 == 0 ? 0.95 : 0.75, i % 4 == 0 ? -0.45 : 0.5); if (end) Roll(t, k, b, "......0...1.2323");
                if (big) { Voice(t, b, i >= 6 ? AcheEndLow[i - 6] : AcheLow[i], 0.8, "second"); Trem(t, b, new[] { "0:F#5:16", "0:D5:8 8:G5:8", "0:F#5:8 8:A5:8", "0:E5:16", "0:F#5:16", "0:G5:16", "0:G5:8 8:B5:8", "0:A#5:16" }[i], 0.45, 0.65); }
            }
        }
        Chorus(24, false);
        // 32-39: half the speed. Four bars of weight, two of nothing at all, two to climb back out
        for (int i = 0; i < 4; i++)
        {
            int b = 32 + i; Wall(t, b, new[] { "e", "eG", "e", "eF" }[i], new[] { "M..M..X---..M.mm", "M..M..X-X---X---", "M..M..X---..M.mm", "M..M..X-X-------" }[i], 0.96); Low(t, b, new[] { "0:E1:2! 3:E1:2 6:E2:4! 12:E1:1 14:E1:1 15:G1:1", "0:E1:2! 3:E1:2 6:E2:2! 8:G1:4! 12:B1:4/", "0:E1:2! 3:E1:2 6:E2:4! 12:E1:1 14:E1:1 15:G1:1", "0:E1:2! 3:E1:2 6:E2:2! 8:F#1:8!" }[i], 0.95, 0.85);
            Drums(t, k, b, i % 2 == 0 ? "X..X..X.....X.xx" : "X..X..X.X.....x.", i == 3 ? "........X......." : "........X.......", "X...X...X...X...", 'o', 0.9); Smash(t, k, b, 0, i == 0 ? 1 : 0.7, i % 2 == 0 ? -0.5 : 0.5); Roll(t, k, b, i % 2 == 0 ? "..........3.2.3." : "............3.33", 0.6, 0.85);
        }
        Voice(t, 32, "0:B4:15!bw", 0.9); Voice(t, 33, "0:G4:8v 8:D5:8v", 0.85); Voice(t, 34, "0:E5:15!bw", 0.9); Voice(t, 35, "0:D5:8v 8:C#5:22w", 0.9);
        Pick(t, 36, "b", "....1.3.4.5.4.3.", 0.42, "clean", -0.15); Pick(t, 37, "G", "0.1.3.4.5.4.3.1.", 0.45, "clean", -0.15); Beatless(t, k, 36, 16, 0.8); Beatless(t, k, 37, 8, 0.9);
        for (int i = 0; i < 2; i++) { int b = 38 + i; Pick(t, b, "eF"[i].ToString(), PickA, 0.55 + 0.1 * i, "clean", -0.15); Roll(t, k, b, i == 0 ? "3...3...3...3.3." : "3.3.33333.2.1.0.", 0.35 + 0.25 * i, 0.55 + 0.35 * i); March(t, k, b, i == 0 ? "................" : "xxxxxxxxXxxxXxXX", 0.25, 0.95); Trem(t, b, i == 0 ? "0:E4+B4:16" : "0:F#4+C#5:16", 0.3 + 0.25 * i, 0.55 + 0.3 * i); Low(t, b, i == 0 ? "0:E1:16/" : "0:F#1:2 2:F#1:2 4:F#1:2 6:F#1:2 8:F#1:2 10:F#1:2 12:F#2:2 14:F#2:2", 0.6 + 0.2 * i, 0.4); }
        Wall(t, 39, "F", "........MmMmMMMM", 0.7); t.Add("cym", k.Swell(t.Step16 * 15), t.T(39, 1), 0.9);
        Chorus(40, true);
        // 48-51: he turns away. The last chord howls and goes out, and the arpeggio is still there
        for (int i = 0; i < 3; i++) { int b = 48 + i; Wall(t, b, "GAb"[i].ToString(), i == 2 ? "X---------------" : "X-------X-----x-", 0.9 - 0.04 * i); Low(t, b, new[] { "0:G1:8! 8:B1:4 12:D2:4", "0:A1:8! 8:C#2:4 12:A#1:4/", "0:B1:16!" }[i], 0.85); Octaves(t, b, new[] { "0:B3:3! 3:D4:3 6:C#4:2 8:B3:2 10:F#4:6!v", "0:E4:3! 3:C#4:3 6:B3:2 8:A3:8v", "0:B3:14!v" }[i], 0.8); Drums(t, k, b, i == 2 ? "X..............." : "X.....X...X.....", i == 2 ? NoHat : "........X......g", i == 2 ? NoHat : "X...X...X...X...", 'r'); Smash(t, k, b, 0, 0.9); }
        Voice(t, 50, "0:F#4:24!bw", 0.85); Pick(t, 51, "F", "0...1.3...4...5.", 0.42, "clean", -0.15);
        Pair(t, "gL", "gR", "guitars", 24, 6100); Pair(t, "oL", "oR", "octaves", 15, 5600, 1700, 0.15); Shimmer(t, "clean"); Solo(t, "voice", 17); Solo(t, "second", 13, 3900, -0.35); Shimmer(t, "trem", 6); Pedal(t, "ghost", 0.5, 1.5, 0.8); var d = OwlDesk(t); d.Cut("second", 230); d.Lean("voice", 1.8, "guitars", "octaves", "trem", "clean");
        d.Put("kick", -7.5, 0.12, 0.02); d.Put("snare", -5.5, 0.4, 0.16); d.Put("toms", -9, 0.35, 0.2); d.Put("cym", -8.5, 0.15, 0.1); d.Put("bass", -9, 0.03); d.Put("guitars", -4.5, 0.22, 0.04); d.Put("octaves", -7.5, 0.15, 0.18); d.Put("clean", -9, 0.1, 0.5); d.Put("voice", -4.5, 0.12, 0.3); d.Put("second", -10, 0.1, 0.3); d.Put("trem", -14, 0.1, 0.4); d.Put("ghost", -14, 0, 0.8); d.Put("howl", -17, 0.1, 0.5);
        d.Finish(-15, 2.3, 0.4, 0.75, 1.35, (0, 1), (3.9, 1), (4, 0), (11.9, 0), (12.1, 0.5), (19.9, 0.5), (24, 0.4), (32, 0.3), (35.8, 0), (36.5, 1), (39.5, 0.5), (40, 0.8), (48, 0.5), (51, 1)); return t;
    }

    // ---------- OWL BELFRY (act 2): 80 BPM, 20 bars. Nothing but a heart, touched strings and bells that are far away ----------
    static Track OwlBelfry()
    {
        var t = new Track("music.owl.belfry", 80, 20, 0, true, 7703) { Scale = Bmin }; var k = new OwlKit(7753); string A = Squeeze(Ache[0], Ache[1]), B = Squeeze(Ache[2], Ache[3]), C = Squeeze(Ache[4], Ache[5]), D = Squeeze(Ache[6], Ache[7]);
        void Toll(int bar, double step, double midi, double vel, double pan) => t.Add("bells", Owl.Bell(t.R, midi, 6.5, vel, 0.5), t.T(bar, step), 1, pan);
        void Mute(int bar, string p, double vel) => t.Play(bar, p, n => t.Add("mute", Owl.String(t.R, n.Midi[0], n.Dur, n.Vel, 0.6, 0.45), n.T, 1, 0.45), vel, 6);
        for (int b = 0; b < 20; b++) { int s = b / 4; if (s == 3 && b < 15) { Beatless(t, k, b, 16, 0.75, "heart"); continue; } Beatless(t, k, b, s == 2 || s == 4 && b < 18 ? 8 : s == 4 ? 4 : 8, 0.8 + 0.05 * s, "heart"); }
        for (int b = 0; b < 20; b++) { int q = b % 4, s = b / 4; if (s != 3) Low(t, b, new[] { "3:B1:4 11:B1:2 14:A1:2", "3:G1:4 11:G1:2 14:F#1:2", "3:D2:4 11:A1:4", "3:E1:4 11:F#1:4" }[q], s == 0 ? 0.42 : 0.55, 0.15); }
        // 0: who is there. 4: a hand feels its way along the strings. 8: the tune, touched, not played. 12: he is gone. 16: he is right above you
        Ghosts(t, 0, "2:F#5:5 6:B5:9", 0.7, "ghost", -0.4); Ghosts(t, 1, "4:C#6:4 8:D6:10", 0.65, "ghost", 0.4); Ghosts(t, 2, "2:F#5:5 6:B5:9", 0.7, "ghost", -0.4); Ghosts(t, 3, "4:C#6:4 8:A#5:10", 0.65, "ghost", 0.4); Toll(0, 0, 59, 0.55, 0.6); Toll(2, 8, 54, 0.4, -0.7);
        for (int i = 0; i < 4; i++)
        {
            Mute(4 + i, new[] { "0:B2:1 3:F#3:1 6:B3:1 8:B2:1 11:D4:1 14:C#4:1", "0:G2:1 3:D3:1 6:B3:1 8:G2:1 11:F#4:1 14:D4:1", "0:D3:1 3:A3:1 6:E4:1 8:D3:1 11:F#4:1 14:E4:1", "0:E2:1 3:B2:1 6:G3:1 8:F#2:1 11:A#3:1 14:E4:1" }[i], 0.6); Mute(8 + i, new[] { "0:B2:1 2:B2:1 3:F#3:1 6:B3:1 8:G2:1 10:G2:1 11:D3:1 14:B3:1", "0:D3:1 2:D3:1 3:A3:1 6:F#4:1 8:A2:1 10:A2:1 11:E3:1 14:C#4:1", "0:B2:1 2:B2:1 3:F#3:1 6:B3:1 8:G2:1 10:G2:1 11:D3:1 14:B3:1", "0:E2:1 2:E2:1 3:B2:1 6:G3:1 8:F#2:1 10:F#2:1 11:C#3:1 14:A#3:1" }[i], 0.5);
            Ghosts(t, 4 + i, new[] { "10:F#6:6", "4:B5:3 7:D6:8", "10:E6:6", "4:C#6:4 8:A#5:8" }[i], 0.5, "ghost", i % 2 == 0 ? 0.55 : -0.55); Ghosts(t, 8 + i, new[] { A, B, C, D }[i].Replace("4:", "4:"), 0.85, "ghost", -0.1); Bows(t, 8 + i, new[] { "0:F#4+B4:8s 8:G4+B4:8s", "0:F#4+A4:8s 8:E4+A4:8s", "0:F#4+B4:8s 8:G4+D5:8s", "0:G4+B4:8s 8:F#4+A#4:8s" }[i], 0.4 + 0.08 * i, "strings", 0.4, 0.3);
            Bows(t, 16 + i, new[] { "0:B3+F#4:16s", "0:B3+G4:16s", "0:C#4+A4:16s", "0:C#4+E4+A#4:15s" }[i], 0.45 + 0.12 * i, "strings", 0.4, 0.8); Ghosts(t, 16 + i, i < 3 ? "0:F#5:3 3:B5:3 6:D6:2 8:F#5:3 11:B5:3 14:C#6:2" : "0:F#5:2 2:A#5:2 4:C#6:2 6:E6:2 8:F#5:2 10:A#5:2 12:C#6:2 14:E6:2", 0.45 + 0.1 * i, "ghost", 0.3); Mute(16 + i, i < 3 ? "0:B2:1 2:B2:1 4:B2:1 6:B2:1 8:B2:1 10:B2:1 12:B2:1 14:B2:1" : "0:F#2:1 1:F#2:1 2:F#2:1 3:F#2:1 4:F#2:1 5:F#2:1 6:F#2:1 7:F#2:1 8:F#2:1 9:F#2:1 10:F#2:1 11:F#2:1 12:F#2:1 13:F#2:1 14:F#2:1", 0.35 + 0.12 * i);
        }
        Toll(6, 0, 55, 0.4, 0.7); Toll(8, 0, 59, 0.5, -0.6); Toll(10, 8, 62, 0.35, 0.6); Toll(12, 0, 47, 0.95, 0); Toll(14, 0, 54, 0.5, -0.5); Toll(16, 0, 59, 0.5, 0.6); Toll(18, 0, 58, 0.5, -0.5);
        Voice(t, 13, "0:F#4:4/ 4:B4:12v", 0.4, "voice"); Voice(t, 14, "8:C#5:3 11:D5:16w", 0.42, "voice"); t.Add("cym", k.Swell(t.Step16 * 14), t.T(19, 1), 0.6); foreach (int b in new[] { 9, 11 }) t.Drum(b, "............g.o.", (v, g) => k.Rim(v), "rim", 1, 0.5);
        Solo(t, "voice", 9, 3000, 0, 0.4); Shimmer(t, "mute", 3); Echo(t, "ghost", t.Step16 * 3, 0.42, 5); Echo(t, "mute", t.Step16 * 3, 0.4, 4); Echo(t, "rim", t.Step16 * 3, 0.5, 5); var d = new Desk(t); d.Cut("bells", 90, 2600); d.Cut("ghost", 300); d.Cut("strings", 220, 5200); d.Eq("mute", (300, 1, -4)); d.Cut("mute", 110); d.Cut("voice", 230); d.Cut("cym", 480);
        d.Put("heart", -3, 0.15, 0.06); d.Put("bass", -8, 0.05, 0.03); d.Put("ghost", -5.5, 0.05, 0.7); d.Put("mute", -10, 0.15, 0.35); d.Put("strings", -13, 0.1, 0.8); d.Put("bells", -8, 0, 0.9); d.Put("voice", -11, 0, 1); d.Put("howl", -20, 0, 0.8); d.Put("cym", -17, 0, 0.4); d.Put("rim", -18, 0.2, 0.7);
        d.Finish(-20.5, 4.2, 0.45, 1, 1.15); return t;
    }

    // ---------- OWL NAVE (act 3): candles, 160 BPM, 44 bars. Piano, then strings, then drums as big as the room ----------
    static Track OwlNave()
    {
        var t = new Track("music.owl.nave", 160, 44, 0, true, 7704) { Scale = Bmin }; var k = new OwlKit(7754);
        // the left hand: root, fifth, octave, and what is left of the chord
        var hand = new Dictionary<char, string> { ['b'] = "0:B1:8 2:F#2:8 4:B2:8 6:D3:8 8:F#3:8 10:D3:6 12:B2:4 14:F#2:2", ['G'] = "0:G1:8 2:D2:8 4:B2:8 6:D3:8 8:G3:8 10:D3:6 12:B2:4 14:D2:2", ['D'] = "0:D2:8 2:A2:8 4:D3:8 6:F#3:8 8:A3:8 10:F#3:6 12:D3:4 14:A2:2", ['A'] = "0:A1:8 2:E2:8 4:A2:8 6:C#3:8 8:E3:8 10:C#3:6 12:A2:4 14:E2:2", ['e'] = "0:E2:8 2:B2:8 4:E3:8 6:G3:8 8:B3:8 10:G3:6 12:E3:4 14:B2:2", ['F'] = "0:F#1:8 2:C#2:8 4:A#2:8 6:C#3:8 8:F#3:8 10:E3:6 12:C#3:4 14:A#2:2" };
        string[] cello = { "0:B2:8 8:D3:8", "0:G2:8 8:B2:8", "0:A2:8 8:F#3:8", "0:E3:8 8:C#3:8", "0:D3:8 8:F#3:8", "0:G3:8 8:D3:8", "0:E3:8 8:B2:8", "0:C#3:8 8:F#2:8" }, soft = { "0:F#4:4 4:B4:6 10:C#5:2 12:D5:4", "0:D5:6 6:C#5:2 8:B4:8", "0:F#4:4 4:B4:6 10:C#5:2 12:E5:4", "0:E5:6 6:D5:2 8:C#5:8" }; string way = AcheWay;
        // 0-3: one piano in an empty church
        for (int i = 0; i < 4; i++) { Grand(t, i, hand[way[i]], 0.4 + 0.03 * i, 0, -0.1); if (i >= 2) Grand(t, i, i == 2 ? "8:F#5:8" : "0:E5:6 8:C#5:8", 0.42); }
        // 4-11: it plays the tune, a cello stands up
        for (int i = 0; i < 8; i++) { int b = 4 + i; Grand(t, b, hand[way[i]], 0.44 + 0.012 * i, 0, -0.1); Grand(t, b, Ache[i], 0.66 + 0.01 * i); if (i >= 4) Bows(t, b, cello[i], 0.6, "cello", 0.25, 0, 0, -0.35); if (i >= 6) Bows(t, b, i == 6 ? "0:G4+B4:16" : "0:F#4+A#4:16", 0.4, "strings", 0.6, 0.7); }
        // 12-19: the verse for violins, and the first drums, far back in the dark
        for (int i = 0; i < 8; i++)
        {
            int b = 12 + i; char c = PleaWay[i]; Grand(t, b, hand[c], 0.48, 0, -0.1); Bows(t, b, Plea[i], 0.72, "violin", 0.07, 0, 12, 0.25); Bows(t, b, $"0:{Root[c]}:16", 0.6, "cello", 0.2, 0, 0, -0.35); if (i >= 4) Sing(t, b, $"0:{string.Join('+', Wide4[c].Split(' ').Skip(1))}:16", 0.5 + 0.05 * i, 0.15, 0.5);
            Roll(t, k, b, new[] { "3.........3.....", "3.....3...3.....", "3.........3...2.", "3.....3...3.2.3." }[i % 4], 0.4 + 0.05 * i, 0.5 + 0.05 * i); if (i >= 4) Drums(t, k, b, "X.........x.....", i == 7 ? "........x...xxXX" : NoHat, NoHat); if (i == 7) Roll(t, k, b, "3.3.3.22.2.11.00", 0.6, 0.95);
        }
        t.Add("cym", k.Swell(t.Step16 * 14), t.T(19, 2), 0.9);
        string[] bass = { "0:B1:10! 10:B1:2 12:D2:4", "0:G1:10! 10:G1:2 12:B1:4", "0:D2:10! 10:D2:2 12:F#2:4", "0:A1:10! 10:A1:2 12:E2:2 14:A#1:2/", "0:B1:6! 6:F#2:2 8:B2:4 12:A2:4", "0:G1:6! 6:D2:2 8:G2:4 12:D2:4", "0:E2:6! 6:B1:2 8:E1:4 12:G1:4/", "0:F#1:6! 6:C#2:2 8:F#2:4 12:E2:2 14:C#2:2" };
        void Full(int at, bool last)
        {
            for (int i = 0; i < 8; i++)
            {
                int b = at + i; char c = way[i]; bool end = i == 7; string tune = last && i >= 6 ? AcheEnd[i - 6] : Ache[i], under = last && i >= 6 ? AcheEndLow[i - 6] : AcheLow[i]; Grand(t, b, hand[c], 0.62, 0, -0.1); Grand(t, b, $"0:{string.Join('+', Wide4[c].Split(' '))}:8! 8:{string.Join('+', Wide4[c].Split(' '))}:8", 0.66, 0, 0.1); Bows(t, b, tune, 0.92, "violin", 0.06, 0, 0, 0.2); if (!last) Bows(t, b, tune, 0.7, "violin", 0.06, 0, 12, 0.2); else Bows(t, b, under, 0.6, "strings", 0.08); Bows(t, b, cello[i], 0.8, "cello", 0.15, 0, 0, -0.35); Low(t, b, bass[i], 0.85, 0.5);
                Wall(t, b, c.ToString(), last ? i % 2 == 0 ? "X-------X-----x-" : "X-----x-X---x---" : "X---------------", last ? 0.85 : 0.75); Voice(t, b, tune, last ? 0.95 : 0.7); if (last) { Sing(t, b, $"0:{string.Join('+', Wide4[c].Split(' '))}:16", 0.85, 0.95, 0.12, 0); Trem(t, b, $"0:{Wide4[c].Split(' ')[3]}:16", 0.5, 0.65, "trem", 12); }
                Drums(t, k, b, i % 2 == 0 ? "X.....x...X....." : "X.....x...X...x.", end ? "........X...XxXX" : "........X......g", last ? "X...x...X...x..." : "X.......X.......", 'r', 0.9); Roll(t, k, b, end ? "3.3.2.2.1.1.0..." : i % 2 == 0 ? "3...........3.2." : "3.........2.3.3.", 0.65, 0.85); if (i % 2 == 0) Smash(t, k, b, 0, i % 4 == 0 ? 0.95 : 0.7, i % 4 == 0 ? -0.45 : 0.5);
            }
        }
        Full(20, false);
        // 28-31: everybody listens to one violin
        Grand(t, 28, "0:B1+F#2+B2:16", 0.42); Grand(t, 29, "0:G1+D2+B2:16", 0.38); Grand(t, 30, "0:E2+B2+G3:14 8:D4:6", 0.36); Grand(t, 31, "0:F#1+C#2+A#2:16 8:E4:4", 0.4); Bows(t, 28, "4:F#4:4 8:B4:8", 0.5, "alone", 0.18, 0.2, 12); Bows(t, 29, "0:C#5:3 3:D5:13", 0.55, "alone", 0.12, 0, 12); Bows(t, 30, "0:B4:6 6:A4:2 8:G4:8", 0.5, "alone", 0.12, 0, 12); Bows(t, 31, "0:F#4:16", 0.45, "alone", 0.12, 0, 12);
        // 32-35: up the stairs
        for (int i = 0; i < 4; i++)
        {
            int b = 32 + i; Roll(t, k, b, new[] { "3...3.3.3...3.3.", "3.3.2.3.3.3.2.3.", "3.3322333.332233", "3322113322110011" }[i], 0.35 + 0.17 * i, 0.5 + 0.15 * i); Bows(t, b, new[] { "0:E4+G4+B4:16s", "0:G4+B4+D5:16s", "0:A4+C#5+E5:16s", "0:A#4+C#5+F#5:16s" }[i], 0.5 + 0.13 * i, "strings", 0.15, 0.5); Bows(t, b, $"0:{Root["eGAF"[i]]}:16", 0.7 + 0.08 * i, "cello", 0.1, 0.3, 0, -0.35); Grand(t, b, new[] { "0:E2:2 2:G3:2 4:B3:2 6:E3:2 8:G3:2 10:B3:2 12:E4:2 14:G4:2", "0:G2:2 2:B3:2 4:D4:2 6:G3:2 8:B3:2 10:D4:2 12:G4:2 14:B4:2", "0:A2:2 2:C#4:2 4:E4:2 6:A3:2 8:C#4:2 10:E4:2 12:A4:2 14:C#5:2", "0:F#2:2 2:A#3:2 4:C#4:2 6:F#4:2 8:A#4:2 10:C#5:2 12:E5:2 14:F#5:2" }[i], 0.5 + 0.1 * i);
            Low(t, b, new[] { "0:E1:16", "0:G1:16", "0:A1:16", "0:F#1:8! 8:F#1:4! 12:F#1:4!" }[i], 0.6 + 0.08 * i, 0.3); Sing(t, b, new[] { "0:G3+B3+E4:16", "0:B3+D4+G4:16", "0:C#4+E4+A4:16", "0:C#4+E4+F#4:16" }[i], 0.45 + 0.13 * i, 0.2 + 0.25 * i, 0.3); if (i == 3) March(t, k, b, "....x.x.xxxxxxXX", 0.4, 1);
        }
        t.Add("cym", k.Swell(t.Step16 * 30), t.T(34, 1), 1); Full(36, true);
        Pair(t, "gL", "gR", "guitars", 20, 5500, 1300); Shimmer(t, "trem", 6); Solo(t, "voice", 14, 3900, -0.1); var d = OwlDesk(t); d.Cut("piano", 45); d.Eq("piano", (310, 0.9, -3.5), (1900, 0.9, 1.5)); d.Cut("cello", 70); d.Eq("cello", (260, 1, -3)); d.Cut("violin", 260); d.Eq("violin", (3700, 1, -3)); d.Cut("alone", 260); d.Cut("strings", 240); d.Cut("choir", 220); d.Eq("choir", (330, 1, -3)); d.Lean("violin", 1.5, "guitars", "piano", "choir");
        d.Put("piano", -4.5, 0.15, 0.4); d.Put("violin", -6, 0.1, 0.45); d.Put("alone", -8, 0.05, 0.7); d.Put("cello", -9, 0.1, 0.35); d.Put("strings", -11, 0.1, 0.5); d.Put("choir", -12.5, 0, 0.6); d.Put("voice", -8, 0.1, 0.4); d.Put("guitars", -9, 0.2, 0.15); d.Put("trem", -21, 0.1, 0.4); d.Put("bass", -10, 0.03); d.Put("kick", -7.5, 0.15, 0.12); d.Put("snare", -6, 0.35, 0.4); d.Put("toms", -6.5, 0.25, 0.4); d.Put("cym", -10.5, 0.1, 0.25);
        d.Finish(-15.5, 3, 0.35, 0.85, 1.3, (0, -0.5), (12, -0.5), (20, 0), (27.9, 0), (28.2, 1), (32, 0.5), (36, 0.8), (43.6, 0.8)); return t;
    }

    // ---------- OWL SPIRE (act 4): above the clouds, 164 BPM, 56 bars. The whole band, and nobody holds back ----------
    static Track OwlSpire()
    {
        var t = new Track("music.owl.spire", 164, 56, 0, true, 7705) { Scale = Bmin }; var k = new OwlKit(7755); const string Up = "C# D# E F# G# A B C";
        string[] fly = { "0:F#4:2! 2:B4:2 4:D5:3! 7:C#5:3 10:B4:2 12:F#4:4", "0:G4:2! 2:B4:2 4:D5:3! 7:E5:3 10:D5:2 12:B4:4", "0:A4:2! 2:D5:2 4:F#5:3! 7:E5:3 10:D5:2 12:A4:4", "0:C#5:2! 2:E5:2 4:A5:3! 7:G5:3 10:E5:2 12:C#5:4" }; // the tune in a hurry: the same fifth, the same step
        string[] low = { "0:B1:2! 2:B1:2 4:D2:2 6:B1:2 8:F#2:2! 10:D2:2 12:B1:2 14:A1:2", "0:G1:2! 2:G1:2 4:B1:2 6:G1:2 8:D2:2! 10:B1:2 12:G1:2 14:C#2:2", "0:D2:2! 2:D2:2 4:F#2:2 6:D2:2 8:A2:2! 10:F#2:2 12:D2:2 14:B1:2", "0:A1:2! 2:A1:2 4:C#2:2 6:A1:2 8:E2:2! 10:G2:2 12:E2:2 14:A#1:2" }, run = { "0:B1:2! 2:B1:2 4:B1:2 6:F#2:2 8:B1:2! 10:D2:2 12:F#2:2 14:A1:2", "0:G1:2! 2:G1:2 4:G1:2 6:D2:2 8:G2:2! 10:F#2:2 12:D2:2 14:B1:2", "0:D2:2! 2:D2:2 4:D2:2 6:A2:2 8:F#2:2! 10:E2:2 12:D2:2 14:B1:2", "0:A1:2! 2:A1:2 4:A1:2 6:E2:2 8:A2:2! 10:G2:2 12:E2:2 14:A#1:2", "0:B1:2! 2:B1:2 4:F#2:2 6:B2:2 8:B1:2! 10:A2:2 12:F#2:2 14:D2:2", "0:G1:2! 2:G1:2 4:D2:2 6:G2:2 8:G1:2! 10:B1:2 12:D2:2 14:F#1:2", "0:E2:2! 2:E2:2 4:B1:2 6:E2:2 8:G2:2! 10:F#2:2 12:E2:2 14:E2:2", "0:F#1:2! 2:F#1:2 4:A#1:2 6:C#2:2 8:F#2:2! 10:E2:2 12:C#2:2 14:A#1:2" };
        const string Four = "X...X...X...X...", Off = "..X...X...X...X.", Two = "....X..g.g..X..g";
        // 0-7: straight into it
        for (int i = 0; i < 8; i++) { bool end = i == 7, solo = i < 4; Wall(t, i, "bGDA"[i % 4].ToString(), end ? "X-----X-----X-X-" : "X-xmX-xmX-xmX-xm", 0.9); Low(t, i, low[i % 4], 0.88, 0.65); Trem(t, i, fly[i % 4], solo ? 0.8 : 0.72, solo ? 0.9 : 0.85, "lead"); if (!solo) Octaves(t, i, Shift(fly[i % 4], -12), 0.75); Drums(t, k, i, solo ? "X.x.X.x.X.x.X.x." : OwlPush[i % 4], end ? "....X...X.xXXxXX" : Two, solo ? "X.x.X.x.X.x.X.x." : Four, solo ? 'r' : 'o', 0.95); if (i % 2 == 0) Smash(t, k, i, 0, i % 4 == 0 ? 0.95 : 0.7, i % 4 == 0 ? -0.45 : 0.5); if (end) Roll(t, k, i, "......0.1.2...3.", 0.8, 0.95); }
        // 8-15: verse. The guitars shorten their breath, the voice is an octave higher than on the roof
        for (int i = 0; i < 8; i++)
        {
            int b = 8 + i; string c = PleaWay[i].ToString(); bool end = i == 7; Wall(t, b, c, end ? "X-X-X-X-MmMmMMMM" : i < 4 ? "M.m.m.mmM.m.m.mm" : "MmmmMmmmMmmmMmmm", 0.76); Voice(t, b, Plea[i], 0.88, "voice", 12); Pick(t, b, c, i % 2 == 0 ? PickC : PickB, 0.62, "clean", 0.4);
            Low(t, b, new[] { "0:B1:4! 4:B1:2 6:D2:2 8:B1:4 12:F#2:2 14:B1:2", "0:A1:4! 4:A1:2 6:C#2:2 8:A1:4 12:E2:2 14:A1:2", "0:G1:4! 4:G1:2 6:B1:2 8:G1:4 12:D2:2 14:F#1:2", "0:E1:4! 4:E1:2 6:G1:2 8:B1:4 12:E2:2 14:A#1:2", "0:B1:2! 2:B1:2 4:D2:2 6:F#2:2 8:B2:2! 10:F#2:2 12:D2:2 14:B1:2", "0:A1:2! 2:A1:2 4:C#2:2 6:E2:2 8:A2:2! 10:E2:2 12:C#2:2 14:A1:2", "0:G1:2! 2:G1:2 4:B1:2 6:D2:2 8:G2:2! 10:D2:2 12:B1:2 14:G1:2", "0:F#1:2! 2:F#1:2 4:F#1:2 6:F#1:2 8:F#2:2! 10:F#2:2 12:F#2:2 14:F#2:2" }[i], 0.82, 0.45);
            Drums(t, k, b, i < 4 ? "X.......X.x....." : Four, end ? "....X...X.X.XxXX" : i < 4 ? "....X..g....X..g" : Off, "x.o.x.o.x.o.x.oo", 'h', 0.95);
        }
        // 16-19: one long breath in
        for (int i = 0; i < 4; i++) { int b = 16 + i; Wall(t, b, "eGAF"[i].ToString(), i == 3 ? "X---X---X-X-XXXX" : "X-------X-------", 0.86); Voice(t, b, new[] { "0:G5:8!v 8:F#5:4 12:E5:4", "0:D5:8v 8:G5:8v", "0:A5:8!v 8:G5:4 12:E5:4", "0:F#5:16!bw" }[i], 0.92); Trem(t, b, new[] { "0:B4+E5:16", "0:D5+G5:16", "0:E5+A5:16", "0:F#5+A#5:16" }[i], 0.5 + 0.1 * i, 0.6 + 0.12 * i); Low(t, b, new[] { "0:E2:4! 4:E2:4 8:G2:4 12:E2:4", "0:G1:4! 4:G1:4 8:B1:4 12:D2:4", "0:A1:4! 4:A1:4 8:C#2:4 12:E2:4", "0:F#1:2! 2:F#1:2 4:F#1:2 6:F#1:2 8:F#2:2! 10:F#2:2 12:F#2:2 14:F#2:2" }[i], 0.88, 0.6); Drums(t, k, b, Four, NoHat, i == 0 ? Four : NoHat, 'o'); March(t, k, b, i < 2 ? "x...x.x.x...x.x." : i == 2 ? "x.x.x.x.x.x.x.xx" : "xxxxxxxxXXXXXXXX", 0.4 + 0.12 * i, 0.55 + 0.14 * i); }
        void Chorus(int at, bool last)
        {
            int up = last ? 2 : 0; if (last) t.Scale = Up; for (int i = 0; i < 8; i++)
            {
                int b = at + i; char c = AcheWay[i]; bool end = i == 7; string tune = last && i >= 6 ? AcheEnd[i - 6] : Ache[i], second = last && i >= 6 ? AcheEndLow[i - 6] : AcheLow[i], strokes = end ? "X-----X-----X-X-" : i % 2 == 0 ? "X--xx-x-X--xx-x-" : "X-x-X-x-X--xx-xx";
                if (last) WallUp(b, c, strokes); else Wall(t, b, c.ToString(), strokes, 0.94); Low(t, b, run[i], 0.9, 0.7, up); Voice(t, b, tune, 0.97, "voice", up); Octaves(t, b, tune, 0.75, up); Voice(t, b, second, 0.82, "second", up); Drums(t, k, b, last && !end ? "X.xxX.xxX.xxX.xx" : "X.x...X.x.X...x.", end ? "....X...XxXxXXXX" : Two, Four, i % 4 == 0 ? 'o' : 'b', 0.95); if (i % 2 == 0) Smash(t, k, b, 0, i % 4 == 0 ? 1 : 0.8, i % 4 == 0 ? -0.45 : 0.5); if (end) Roll(t, k, b, "....0.0.1.1.2233", 0.8, 1);
                if (last) Trem(t, b, new[] { "0:F#5:8 8:B5:8", "0:D5:8 8:G5:8", "0:F#5:8 8:A5:8", "0:E5:8 8:A5:8", "0:F#5:8 8:B5:8", "0:G5:16", "0:G5:8 8:B5:8", "0:A#5:16" }[i], 0.5, 0.7, "trem", up);
            }
            t.Scale = Bmin;
        }
        void WallUp(int bar, char c, string strokes) { char h = c switch { 'b' => 'p', 'G' => 'q', 'D' => 'e', 'A' => 'b', 'e' => 'f', _ => 's' }; Wall(t, bar, h.ToString(), strokes, 0.96); }
        Chorus(20, false);
        // 28-35: he stops and looks down. Then the bridge breaks
        for (int i = 0; i < 4; i++) { int b = 28 + i; Pick(t, b, "GAbF"[i].ToString(), i % 2 == 0 ? PickA : PickC, 0.55, "clean", -0.1); Ghosts(t, b, new[] { "4:F#5:4 8:B5:8", "4:E5:4 8:C#6:8", "4:F#5:4 8:D6:8", "0:C#6:4 4:A#5:12" }[i], 0.7); Low(t, b, new[] { "0:G1:14", "0:A1:14", "0:B1:10 12:D2:4", "0:F#1:14" }[i], 0.6, 0.15); if (i > 0) Drums(t, k, b, "X.........x.....", "........o......g", "x...o...x...o...", 'r', 0.7); if (i == 3) { t.Add("cym", k.Swell(t.Step16 * 12), t.T(b, 4), 0.9); March(t, k, b, "............x.XX", 0.5, 0.95); } }
        Voice(t, 28, "0:D5:16!vw", 0.7); Smash(t, k, 28, 0, 0.8);
        for (int i = 0; i < 4; i++) { int b = 32 + i; Wall(t, b, new[] { "b", "bC", "b", "GF" }[i], new[] { "M.MM..X-..M.MMX-", "M.MM..X-X---X---", "M.MM..X-..M.MMX-", "X---X---X-X-X-X-" }[i], 0.98); Low(t, b, new[] { "0:B1:2! 2:B1:1 3:B1:1 6:B1:2! 10:B1:1 12:B1:1 13:B1:1 14:D2:2!", "0:B1:2! 2:B1:1 3:B1:1 6:B1:2! 8:C2:4!~ 12:C2:4~", "0:B1:2! 2:B1:1 3:B1:1 6:B1:2! 10:B1:1 12:B1:1 13:B1:1 14:F#2:2!", "0:G1:4! 4:G1:4 8:F#1:2! 10:F#1:2 12:F#1:2 14:F#1:2" }[i], 0.95, 0.9); Drums(t, k, b, i == 3 ? "X...X...X.X.X.X." : "X.XX..X...X.XXX.", i == 3 ? "........X.xxXXXX" : "........X.......", Four, 'o'); Smash(t, k, b, 0, 0.9, i % 2 == 0 ? -0.5 : 0.5); Voice(t, b, new[] { "0:F#5:14!vw", "0:F#5:6v 8:E5:8v", "0:D5:6v 6:F#5:10!bw", "0:B4:4 4:D5:4 8:E5:4 12:F#5:4" }[i], 0.88); Roll(t, k, b, i == 3 ? "0.0.1.1.2.2.3.3." : "............3.2.", 0.7, 0.9); }
        // 36-43: the lead lets go: sixteenths that climb out of the tune, and its long notes on top
        string[] climb = { "0:B4:1! 1:D5:1 2:F#5:1 3:D5:1 4:B4:1! 5:D5:1 6:F#5:1 7:B5:1 8:A5:3!v 11:F#5:2 13:D5:3", "0:G4:1! 1:B4:1 2:D5:1 3:B4:1 4:G4:1! 5:B4:1 6:D5:1 7:G5:1 8:F#5:3!v 11:D5:2 13:B4:3", "0:A4:1! 1:D5:1 2:F#5:1 3:D5:1 4:A4:1! 5:D5:1 6:F#5:1 7:A5:1 8:B5:4!b 12:A5:2 14:F#5:2", "0:A4:1! 1:C#5:1 2:E5:1 3:C#5:1 4:E5:1! 5:A5:1 6:G5:1 7:E5:1 8:C#5:6!v 14:E5:2", "0:F#5:4!b 4:E5:2 6:D5:2 8:F#5:4!b 12:E5:2 14:D5:2", "0:G5:4!b 4:F#5:2 6:D5:2 8:B4:6v 14:D5:2", "0:E5:1! 1:G5:1 2:B5:1 3:G5:1 4:E5:1! 5:G5:1 6:B5:1 7:G5:1 8:E5:1! 9:F#5:1 10:G5:1 11:A5:1 12:B5:1! 13:A5:1 14:G5:1 15:F#5:1", "0:F#5:8!bv 8:A#5:8!bw" };
        for (int i = 0; i < 8; i++) { int b = 36 + i; bool end = i == 7; Wall(t, b, AcheWay[i].ToString(), end ? "X-----X-----X---" : "XmxmXmxmXmxmXmxm", 0.86); Low(t, b, run[i], 0.86, 0.6); Voice(t, b, climb[i], 0.97, "voice"); if (i is 4 or 5 or 7) Voice(t, b, new[] { "0:D5:4! 4:C#5:2 6:B4:2 8:D5:4! 12:C#5:2 14:B4:2", "0:B4:4! 4:A4:2 6:B4:2 8:G4:6v 14:B4:2", "", "0:C#5:8!v 8:E5:8!v" }[i - 4], 0.8, "second"); Drums(t, k, b, "X.x.X.x.X.x.X.x.", end ? "....X...X.XXXXXX" : Off, Four, 'r'); if (i % 4 == 0) Smash(t, k, b); if (end) Roll(t, k, b, "0.0.1.1.........", 0.8, 0.95); }
        Chorus(44, true);
        // 52-55: over the edge, and round again. A hangs where C sharp should have come home
        for (int i = 0; i < 4; i++) { int b = 52 + i; Wall(t, b, new[] { "e", "G", "A", "F" }[i], i == 3 ? "X-----X-----XXXX" : "X--xx-x-X--xx-x-", 0.92); Low(t, b, new[] { "0:E1:2! 2:E2:2 4:E1:2 6:E2:2 8:E1:2! 10:G1:2 12:B1:2 14:E2:2", "0:G1:2! 2:G2:2 4:G1:2 6:G2:2 8:G1:2! 10:B1:2 12:D2:2 14:G2:2", "0:A1:2! 2:A2:2 4:A1:2 6:A2:2 8:A1:2! 10:C#2:2 12:E2:2 14:G2:2", "0:F#2:6! 6:F#2:6! 12:F#1:4!" }[i], 0.9, 0.7); Octaves(t, b, new[] { "0:E4:3! 3:G4:3 6:F#4:2 8:E4:2 10:B4:6!v", "0:D4:3! 3:G4:3 6:F#4:2 8:D4:2 10:B4:6!v", "0:C#4:3! 3:E4:3 6:G4:2 8:E4:2 10:C#5:6!v", "0:C#5:6!v 6:A#4:6!v 12:F#4:4" }[i], 0.88); Voice(t, b, new[] { "0:G5:16!vw", "0:B5:16!vw", "0:A5:8v 8:G5:8v", "0:F#5:14!bw" }[i], 0.85); Drums(t, k, b, i == 3 ? "X.....X.....X..." : OwlPush[i], i == 3 ? "......X.....XXXX" : Two, Four, 'o'); if (i % 2 == 0 || i == 3) Smash(t, k, b, 0, 0.9, i == 0 ? -0.45 : 0.5); if (i == 3) Roll(t, k, b, "..0.1.....2.3...", 0.85, 0.95); }
        Pair(t, "gL", "gR", "guitars", 27, 6200); Pair(t, "oL", "oR", "octaves", 16, 5600, 1700, 0.15); Shimmer(t, "clean"); Solo(t, "voice", 19); Solo(t, "second", 15, 4000, -0.35); Solo(t, "lead", 17, 4300, 0.1, 0.2); Shimmer(t, "trem", 6); Pedal(t, "ghost", 0.5, 1.5, 0.8); var d = OwlDesk(t); d.Cut("second", 230); d.Cut("lead", 240); d.Lean("voice", 1.8, "guitars", "octaves", "trem", "clean"); d.Lean("lead", 1.5, "guitars");
        d.Put("kick", -7.5, 0.1, 0.02); d.Put("snare", -5, 0.4, 0.14); d.Put("toms", -9.5, 0.3, 0.16); d.Put("cym", -8, 0.12, 0.08); d.Put("bass", -9, 0.03); d.Put("guitars", -4, 0.2, 0.04); d.Put("octaves", -8, 0.12, 0.16); d.Put("lead", -5.5, 0.12, 0.2); d.Put("clean", -11, 0.1, 0.5); d.Put("voice", -4, 0.12, 0.26); d.Put("second", -9, 0.1, 0.26); d.Put("trem", -14.5, 0.1, 0.35); d.Put("ghost", -13, 0, 0.8); d.Put("howl", -17, 0.1, 0.5);
        d.Finish(-15, 2, 0.4, 0.7, 1.4, (0, 0), (8, -0.4), (16, 0), (20, 0.7), (27.8, 0.7), (28.2, 0.5), (32, 0.5), (36, 0), (44, 0.9), (55.9, 0.5)); return t;
    }

    // ---------- OWL ECLIPSE (act 5): 174 BPM, double time, 60 bars. Koto and guitar both want the tune ----------
    static Track OwlEclipse()
    {
        var t = new Track("music.owl.eclipse", 174, 60, 0, true, 7706) { Scale = Bmin + " C" }; var k = new OwlKit(7756);
        const string Blast = "X...X...X...X...", Skip = "..X...X...X...X.", Dbeat = "X..x..X.X..x..X.", Dsnare = "..X..g..X..X..g.", Four = "X...X...X...X...", Sixteen = "XxxxXxxxXxxxXxxx";
        void Toll(int bar, double midi, double vel) => t.Add("bells", Owl.Bell(t.R, midi, 5.5, vel), t.T(bar, 0), 1, -0.15);
        // b over a C that does not belong there: the shadow on the moon
        string[] way = { "b", "b", "C", "bF" }, low = { "0:B1:2! 2:B1:2 4:B1:2 6:B1:2 8:D2:2! 10:D2:2 12:C#2:2 14:C#2:2", "0:B1:2! 2:B1:2 4:B1:2 6:B1:2 8:F#2:2! 10:E2:2 12:D2:2 14:C#2:2", "0:C2:2! 2:C2:2 4:C2:2 6:G2:2 8:C2:2! 10:E2:2 12:G2:2 14:E2:2", "0:B1:2! 2:B1:2 4:D2:2 6:B1:2 8:F#1:2! 10:F#1:2 12:A#1:2 14:C#2:2" };
        string[] claw = { "0:B4:1! 1:F#4:1 2:B4:1 3:D5:1 4:C#5:1! 5:F#4:1 6:C#5:1 7:E5:1 8:D5:1! 9:B4:1 10:F#5:1 11:D5:1 12:C#5:2!v 14:B4:2", "0:B4:1! 1:F#4:1 2:B4:1 3:D5:1 4:E5:1! 5:B4:1 6:E5:1 7:F#5:1 8:G5:1! 9:F#5:1 10:E5:1 11:D5:1 12:E5:2!v 14:D5:2", "0:C5:1! 1:G4:1 2:C5:1 3:E5:1 4:G5:1! 5:E5:1 6:C5:1 7:E5:1 8:G5:1! 9:E5:1 10:B5:1 11:G5:1 12:E5:2!v 14:C5:2", "0:B4:1! 1:D5:1 2:F#5:1 3:D5:1 4:B5:2!v 6:A5:2 8:F#5:1! 9:E5:1 10:C#5:1 11:A#4:1 12:C#5:2! 14:E5:2" };
        // 0-3: they sing to it. The koto answers from the ground
        for (int i = 0; i < 4; i++) { Sing(t, i, new[] { "0:B3+D4+F#4:16", "0:B3+D4+F#4:8 8:B3+E4+G4:8", "0:C4+E4+G4:16", "0:A#3+C#4+F#4:16" }[i], 0.72 + 0.06 * i, 0.5 + 0.15 * i, 0.12); Harp(t, i, new[] { "0:B3+B4:4! 8:F#4:2 10:B4:2 12:C#5:2 14:D5:2", "0:D5:3! 3:C#5:3 6:B4:6v", "0:C5:2! 2:E5:2 4:G5:4! 8:F#5:2 10:E5:2 12:C5:4v", "0:C#5:2! 2:E5:2 4:F#5:4!v 8:F#5:7r" }[i], 0.9); Roll(t, k, i, i == 3 ? "3.3.33332.2.1.00" : "3.....3.3.....33", 0.6 + 0.06 * i, 0.75 + 0.07 * i); Drums(t, k, i, "X.......X.......", NoHat, NoHat); Low(t, i, new[] { "0:B1:16!", "0:B1:16", "0:C2:16!", "0:F#1:8! 8:F#1:4 12:A#1:4" }[i], 0.8); }
        Toll(0, 47, 0.9); Toll(2, 48, 0.6); March(t, k, 3, "........xxxxXXXX", 0.4, 1); Trem(t, 3, "0:F#4+C#5:16", 0.3, 0.9);
        // 4-11: twice as fast
        for (int i = 0; i < 8; i++) { int b = 4 + i, q = i % 4; bool end = i == 7; Wall(t, b, way[q], end ? "XmmmXmmmX-X-X-X-" : q == 2 ? "X-mmX-mmX-X-X-X-" : "MmmmMmmmMmmmX-X-", 0.94); Low(t, b, low[q], 0.9, 0.75); if (i < 4) Trem(t, b, new[] { "0:B4:8 8:D5:4 12:C#5:4", "0:B4:8 8:F#5:8", "0:G5:8 8:E5:8", "0:D5:8 8:C#5:8" }[q], 0.8, 0.92, "lead"); else Harp(t, b, claw[q], 0.95, 0, 0.15); Drums(t, k, b, i < 4 ? Dbeat : Blast, end ? "..X...X.XXXXXXXX" : i < 4 ? Dsnare : Skip, Four, i < 4 ? 'r' : 'o', 0.95); if (i % 2 == 0) Smash(t, k, b, 0, i % 4 == 0 ? 0.95 : 0.7, i % 4 == 0 ? -0.45 : 0.5); if (i == 3) Roll(t, k, b, "........0.1.2.33", 0.8, 0.95); }
        // 12-19: the argument. The guitar begins the tune, the koto takes it away and says it better; the guitar comes back louder
        for (int i = 0; i < 8; i++)
        {
            int b = 12 + i; bool guitar = i / 2 % 2 == 0, end = i == 7; Wall(t, b, AcheWay[i].ToString(), end ? "X-X-X-X-MMMMMMMM" : guitar ? "X-mmmmmmX-mmmmmm" : "M..m..M.M..m..M.", guitar ? 0.88 : 0.72); Low(t, b, new[] { "0:B1:2! 2:B1:2 4:B1:2 6:B1:2 8:F#2:2! 10:D2:2 12:B1:2 14:A1:2", "0:G1:2! 2:G1:2 4:G1:2 6:G1:2 8:D2:2! 10:B1:2 12:G1:2 14:C#2:2", "0:D2:3! 3:D2:3 6:D2:2 8:A2:3! 11:F#2:3 14:E2:2", "0:A1:3! 3:A1:3 6:A1:2 8:E2:3! 11:C#2:3 14:A#1:2", "0:B1:2! 2:B1:2 4:B1:2 6:B1:2 8:B2:2! 10:A2:2 12:F#2:2 14:D2:2", "0:G1:2! 2:G1:2 4:G1:2 6:G1:2 8:G2:2! 10:D2:2 12:B1:2 14:F#1:2", "0:E2:3! 3:E2:3 6:E2:2 8:G2:3! 11:B1:3 14:E2:2", "0:F#1:2! 2:F#1:2 4:F#1:2 6:F#1:2 8:F#2:2! 10:F#2:2 12:A#1:2 14:C#2:2" }[i], 0.88, 0.7);
            if (guitar) Voice(t, b, Ache[i], 0.97); else Harp(t, b, i switch { 2 => "0:F#4:1! 1:F#5:1 2:F#4:1 3:F#5:1 4:B4:1! 5:B5:1 6:B4:1 7:B5:1 8:B4:1 9:B5:1 10:C#5:1! 11:C#6:1 12:E5:1! 13:E6:1 14:E5:1 15:E6:1", 3 => "0:E6:4!r 4:E5:2v 6:D6:2! 8:C#6:4!r 12:A5:1! 13:C#6:1 14:E6:1 15:A6:1", 6 => "0:G4:1! 1:G5:1 2:G4:1 3:G5:1 4:B4:1! 5:B5:1 6:B4:1 7:B5:1 8:B4:1 9:B5:1 10:E5:1! 11:E6:1 12:D5:1! 13:D6:1 14:D5:1 15:D6:1", _ => "0:C#6:4!r 4:C#5:4!v 8:A#5:1! 9:C#6:1 10:E6:1 11:C#6:1 12:F#6:4!r" }, 1, 0, 0.15);
            Drums(t, k, b, guitar ? Dbeat : "X.....X.X.....X.", end ? "....X...XXXXXXXX" : guitar ? Dsnare : "....X.......X..g", guitar ? Four : "X.x.X.x.X.x.X.x.", guitar ? 'o' : 'h', 0.95); if (i % 2 == 0) Smash(t, k, b, 0, 0.8, guitar ? -0.45 : 0.5);
        }
        string[] run = { "0:B1:2! 2:B1:2 4:B1:2 6:F#2:2 8:B1:2! 10:D2:2 12:F#2:2 14:A1:2", "0:G1:2! 2:G1:2 4:D2:2 6:G2:2 8:G1:2! 10:B1:2 12:D2:2 14:C#2:2", "0:D2:2! 2:D2:2 4:F#2:2 6:A2:2 8:D2:2! 10:F#2:2 12:E2:2 14:D2:2", "0:A1:2! 2:A1:2 4:E2:2 6:A2:2 8:A1:2! 10:C#2:2 12:E2:2 14:A#1:2", "0:B1:2! 2:B1:2 4:F#2:2 6:B2:2 8:B1:2! 10:A2:2 12:F#2:2 14:D2:2", "0:G1:2! 2:G1:2 4:B1:2 6:D2:2 8:G2:2! 10:D2:2 12:B1:2 14:G1:2", "0:E2:2! 2:E2:2 4:G2:2 6:E2:2 8:B1:2! 10:E2:2 12:F#2:2 14:E2:2", "0:F#1:2! 2:F#1:2 4:C#2:2 6:F#2:2 8:F#1:2! 10:A#1:2 12:C#2:2 14:E2:2" };
        void Chorus(int at, int kind)
        { // kind 0: the choir takes sides with the guitar. 1: the koto rains on it. 2: both, together, at last
            for (int i = 0; i < 8; i++)
            {
                int b = at + i; char c = AcheWay[i]; bool end = i == 7; string tune = kind == 2 && i >= 6 ? AcheEnd[i - 6] : Ache[i], second = kind == 2 && i >= 6 ? AcheEndLow[i - 6] : AcheLow[i], chord = string.Join('+', Wide4[c].Split(' ')); Wall(t, b, c.ToString(), kind == 2 ? "X-------X-----x-" : end ? "X-----X-----X-X-" : "X-x-X-x-X-x-X-x-", 0.94); Low(t, b, run[i], 0.9, 0.7); Voice(t, b, tune, 0.97); Octaves(t, b, tune, 0.75); Sing(t, b, $"0:{chord}:16", kind == 2 ? 0.95 : 0.8, 0.95, 0.09); if (kind != 1) Voice(t, b, second, 0.82, "second");
                if (kind == 1) Harp(t, b, new[] { "0:F#5:4!r 4:B5:6!r 10:C#6:2r 12:D6:4r", "0:D6:6!r 6:C#6:2r 8:B5:8r", "0:F#5:4!r 4:B5:6!r 10:C#6:2r 12:E6:4r", "0:E6:6!r 6:D6:2r 8:C#6:8r", "0:F#6:6!r 6:E6:2r 8:D6:4r 12:C#6:4r", "0:D6:6!r 6:B5:2r 8:G5:8r", "0:G5:4!r 4:B5:6!r 10:E6:2r 12:D6:4r", "0:C#6:8!r 8:A#5:4r 12:C#6:1! 13:E6:1 14:F#6:2v" }[i], 0.78, 0, 0.2); if (kind == 2) { Harp(t, b, tune.Replace("v", "").Replace("b", "v").Replace("/", ""), 1, 12, 0.2); Trem(t, b, $"0:{Wide4[c].Split(' ')[3]}:16", 0.5, 0.65, "trem", 12); }
                Drums(t, k, b, kind == 2 ? "X.xxX.xxX.xxX.xx" : Blast, end ? "....X...XXXXXXXX" : kind == 2 ? "....X..g.g..X..g" : Skip, Four, i % 2 == 0 ? 'o' : 'b', 0.95); if (i % 2 == 0) Smash(t, k, b, 0, i % 4 == 0 ? 1 : 0.8, i % 4 == 0 ? -0.45 : 0.5); if (end) Roll(t, k, b, "0.0.1.1.2.2.3333", 0.8, 1);
            }
        }
        Chorus(20, 0);
        // 28-35: totality. A bell, a choir with closed mouths, one koto
        for (int i = 0; i < 8; i++)
        {
            int b = 28 + i; Sing(t, b, new[] { "0:B2+F#3+B3:16", "0:B2+F#3+D4:16", "0:C3+G3+C4:16", "0:C3+G3+E4:16", "0:B2+F#3+B3:16", "0:G2+D3+B3:16", "0:E3+G3+B3:16", "0:F#3+A#3+C#4:16" }[i], 0.55 + 0.03 * i, i < 6 ? 0.1 : 0.5, 0.3); Harp(t, b, new[] { "4:F#4:4! 8:B4:8!v", "4:C#5:3! 7:D5:9v", "0:E5:4! 4:D5:3 7:C5:9v", "8:G4:2 10:C5:2 12:E5:4v", "0:F#5:6!v 6:E5:2 8:D5:4 12:C#5:4", "0:D5:6!v 6:B4:2 8:G4:8", "0:G4:2! 2:B4:2 4:E5:2! 6:B4:2 8:G5:2! 10:E5:2 12:B5:4!v", "0:A#5:8!r 8:F#5:2! 10:E5:2 12:C#5:2 14:A#4:2" }[i], 0.88, 0, 0.1);
            if (i % 2 == 0) Beatless(t, k, b, 16, 1); else Beatless(t, k, b, 8, 1); if (i >= 4) { Roll(t, k, b, i == 7 ? "3.3.3.3.33333333" : "3.......3.....3.", 0.4 + 0.07 * (i - 4), 0.5 + 0.1 * (i - 4)); Low(t, b, new[] { "0:B1:16", "0:G1:16", "0:E1:16", "0:F#1:16" }[i - 4], 0.7, 0.3); } if (i is 3 or 5) Ghosts(t, b, "0:F#6:8 4:B5:8", 0.5);
        }
        Toll(28, 47, 1); Toll(30, 48, 0.75); Toll(32, 47, 0.8); Toll(34, 52, 0.6); t.Add("cym", k.Swell(t.Step16 * 14), t.T(35, 2), 0.8);
        // 36-39: the light comes back too fast
        for (int i = 0; i < 4; i++) { int b = 36 + i; Wall(t, b, "eGAF"[i].ToString(), i == 3 ? "XXXXXXXXX-X-X-X-" : "MmmmMmmmMmmmMmmm", 0.78 + 0.06 * i); Trem(t, b, new[] { "0:G4+B4:16", "0:B4+D5:16", "0:C#5+E5:16", "0:E5+F#5:16" }[i], 0.5 + 0.12 * i, 0.62 + 0.12 * i, "lead"); Harp(t, b, new[] { "0:E4:1! 1:G4:1 2:B4:1 3:E5:1 4:G4:1! 5:B4:1 6:E5:1 7:G5:1 8:E4:1! 9:G4:1 10:B4:1 11:E5:1 12:G4:1! 13:B4:1 14:E5:1 15:G5:1", "0:G4:1! 1:B4:1 2:D5:1 3:G5:1 4:B4:1! 5:D5:1 6:G5:1 7:B5:1 8:G4:1! 9:B4:1 10:D5:1 11:G5:1 12:B4:1! 13:D5:1 14:G5:1 15:B5:1", "0:A4:1! 1:C#5:1 2:E5:1 3:A5:1 4:C#5:1! 5:E5:1 6:A5:1 7:C#6:1 8:A4:1! 9:C#5:1 10:E5:1 11:A5:1 12:C#5:1! 13:E5:1 14:A5:1 15:C#6:1", "0:F#6:15!r" }[i], 0.85, 0, 0.2); Low(t, b, new[] { "0:E1:2! 2:E1:2 4:E1:2 6:E1:2 8:E2:2! 10:E2:2 12:E2:2 14:F#2:2", "0:G1:2! 2:G1:2 4:G1:2 6:G1:2 8:G2:2! 10:G2:2 12:G2:2 14:G2:2", "0:A1:2! 2:A1:2 4:A1:2 6:A1:2 8:A2:2! 10:A2:2 12:G2:2 14:E2:2", "0:F#1:2! 2:F#1:2 4:F#1:2 6:F#1:2 8:F#2:2! 10:F#2:2 12:F#2:2 14:F#2:2" }[i], 0.88, 0.7); Drums(t, k, b, Four, NoHat, Four, 'o', 0.8); March(t, k, b, i < 2 ? "x.x.x.x.x.x.x.x." : i == 2 ? "xxxxxxxxxxxxxxxx" : "XXXXXXXXXXXXXXXX", 0.4 + 0.13 * i, 0.55 + 0.14 * i); if (i == 0) Smash(t, k, b); }
        Chorus(40, 1); Chorus(48, 2);
        // 56-59: the hook of the roof, one last time, and a silence that is a little too long
        for (int i = 0; i < 3; i++) { int b = 56 + i; Wall(t, b, new[] { "b", "C", "bF" }[i], new[] { "X--X--X-X-X-----", "X--X--X-X-X-----", "X-X-X-X-X-------" }[i], 0.96); Low(t, b, new[] { "0:B1:3! 3:B1:3 6:B1:2 8:D2:2 10:F#2:6!", "0:C2:3! 3:C2:3 6:C2:2 8:E2:2 10:G2:6!", "0:B1:2! 2:B1:2 4:D2:2! 6:D2:2 8:F#1:8!" }[i], 0.95, 0.85); Harp(t, b, new[] { OwlHook[0], "0:C4:3! 3:E4:3 6:D4:2 8:C4:2 10:G4:6!v", "0:B4:2! 2:D5:2 4:E5:2! 6:F#5:2 8:A#5:7!r" }[i], 1, i < 2 ? 12 : 0, 0.2); Octaves(t, b, new[] { OwlHook[0], "0:C4:3! 3:E4:3 6:D4:2 8:C4:2 10:G4:6!v", "0:B3:2! 2:D4:2 4:E4:2! 6:F#4:2 8:A#4:10!v" }[i], 0.9); Drums(t, k, b, i == 2 ? "X.X.X.X.X......." : "X..X..X.X.X.....", i == 2 ? "X.X.X.X.X......." : "............XxXX", i == 2 ? NoHat : "X..X..X.X.X.....", 'o'); Smash(t, k, b, i == 2 ? 8 : 0, 1); }
        Voice(t, 58, "8:F#5:20!bw", 0.8); Sing(t, 59, "4:F#3+A#3+C#4:12", 0.5, 0.2, 0.5); Harp(t, 59, "8:F#4:4 12:C#5:4v", 0.6); t.Add("cym", k.Swell(t.Step16 * 9), t.T(59, 6), 0.7);
        Pair(t, "gL", "gR", "guitars", 29, 6300); Pair(t, "oL", "oR", "octaves", 16, 5600, 1700, 0.15); Solo(t, "voice", 19, 4300, -0.12); Solo(t, "second", 15, 4000, -0.45); Solo(t, "lead", 18, 4300, -0.15, 0.2); Shimmer(t, "trem", 6); var d = OwlDesk(t); d.Cut("second", 230); d.Cut("lead", 240); d.Cut("koto", 190); d.Eq("koto", (2100, 0.9, 2)); d.Cut("choir", 220); d.Eq("choir", (330, 1, -3), (900, 0.8, 1.5)); d.Cut("bells", 70, 5200); d.Lean("voice", 1.8, "guitars", "octaves", "trem", "choir"); d.Lean("koto", 1.4, "guitars", "choir"); d.Lean("lead", 1.4, "guitars");
        d.Put("kick", -8, 0.1, 0.02); d.Put("snare", -5, 0.32, 0.12); d.Put("toms", -8, 0.3, 0.2); d.Put("cym", -8.5, 0.12, 0.08); d.Put("bass", -9, 0.03); d.Put("guitars", -4.5, 0.18, 0.04); d.Put("octaves", -9, 0.12, 0.16); d.Put("lead", -7, 0.12, 0.2); d.Put("voice", -4.5, 0.12, 0.24); d.Put("second", -10, 0.1, 0.26); d.Put("koto", -4.5, 0.15, 0.22); d.Put("choir", -8.5, 0.05, 0.5); d.Put("trem", -15, 0.1, 0.35); d.Put("bells", -10, 0.05, 0.5); d.Put("ghost", -15, 0, 0.8); d.Put("howl", -17, 0.1, 0.5);
        d.Finish(-15, 2.4, 0.4, 0.7, 1.4, (0, 0), (4, 0), (20, 0.5), (27.8, 0.5), (28.2, 0.8), (36, 0), (40, 0.5), (48, 0.9), (55.8, 0.9), (59.9, 0.5)); return t;
    }

    /// <summary>Where the tune is played, for the check that it can be heard: bar, notes higher than written.</summary>
    public static void FindTunes(string dir)
    {
        foreach (var (id, bpm, name, bar, tune, up) in new[] { ("duel", 160.0, "chorus 1", 24, Ache, 0), ("duel", 160, "chorus 2", 40, Ache[..6], 0), ("nave", 160, "piano", 4, Ache, 0), ("nave", 160, "strings", 20, Ache, 0), ("nave", 160, "all", 36, Ache[..6], 0), ("spire", 164, "chorus 1", 20, Ache, 0), ("spire", 164, "chorus 2", 44, Ache[..6], 2), ("eclipse", 174, "argument", 12, Ache[..2], 0), ("eclipse", 174, "chorus 1", 20, Ache, 0), ("eclipse", 174, "chorus 2", 40, Ache, 0), ("eclipse", 174, "chorus 3", 48, Ache[..6], 0), ("lounge", 152, "guitar", 16, Ache, 0), ("belfry", 160, "harmonics", 16, Ache, 0) })
        { var c = Wav.Read(Path.Combine(dir, $"music.owl.{id}.wav")); var m = new float[c[0].Length]; for (int i = 0; i < m.Length; i++) m[i] = (c[0][i] + c[1][i]) / 2; var (a, b, n) = Measure.Tune(m, bpm, bar, tune, up); Console.WriteLine($"{id,-8} {name,-10} strongest pitch in {a}/{n} notes, among the first three in {b}/{n}"); }
    }

    // ---------- showcase: the arpeggio alone in the big room and the first three notes of the tune; the fourth is the pose. 171 for 160 BPM ----------
    static void OwlIntroMix(Track t)
    {
        Pair(t, "gL", "gR", "guitars", 24, 6100); Solo(t, "voice", 17); Shimmer(t, "clean"); var d = OwlDesk(t); d.Cut("choir", 220);
        d.Put("kick", -7, 0.1); d.Put("snare", -6, 0.4, 0.14); d.Put("toms", -8, 0.3, 0.16); d.Put("cym", -9, 0.12, 0.08); d.Put("bass", -8); d.Put("guitars", -4.5, 0.2, 0.04); d.Put("clean", -6, 0.1, 0.5); d.Put("voice", -3.5, 0.1, 0.3); d.Put("choir", -8, 0.05, 0.5); d.Finish(-15, 2.2, 0.4, 0.7);
    }
    static Track OwlUp()
    {
        var t = Part("intro.owl.up", 16, 0, Bmin, 7661, false); var k = new OwlKit(7761); Pick(t, 0, "bG", PickA, 0.8, "clean", -0.1); Voice(t, 0, "0:F#4:4/ 4:B4:6!v 10:C#5:4", 0.8); Low(t, 0, "8:G1:4/ 12:A1:2 14:A#1:2", 0.8); March(t, k, 0, "........x.x.xxXX", 0.2, 0.9); Roll(t, k, 0, "..........3.2.10", 0.5, 0.9); OwlIntroMix(t); return t;
    }
    static Track OwlPose()
    {
        var t = Part("intro.owl.pose", 16, 0, Bmin, 7662, true); var k = new OwlKit(7762); Wall(t, 0, "b", "X-----------X---", 1); Wall(t, 1, "G", "X---------------", 0.8); Low(t, 0, "0:B1:12! 12:A1:4", 0.95, 0.7); Low(t, 1, "0:G1:14!", 0.9, 0.7); t.Add("kick", k.Kick(1), 0); t.Add("snare", k.Snare(1), 0); t.Add("cym", k.Crash(1), 0, 1, -0.4); t.Add("cym", k.Crash(0.8), 0, 1, 0.5); t.Add("toms", k.Tom(3, 1), 0);
        t.Add("kick", k.Kick(0.9), t.T(0, 12)); t.Add("snare", k.Snare(0.9), t.T(1, 0)); t.Add("cym", k.Crash(0.7), t.T(1, 0)); Voice(t, 0, "0:D5:8!v 8:C#5:2 10:B4:6v", 1, "voice", 0, 0); Voice(t, 1, "0:F#5:14!bv", 0.95, "voice", 0, 0); Sing(t, 0, "0:F#3+B3+D4+F#4:16", 0.9, 1, 0.01); Sing(t, 1, "0:G3+B3+D4+F#4:14", 0.8, 1, 0.05); OwlIntroMix(t); return t;
    }
}

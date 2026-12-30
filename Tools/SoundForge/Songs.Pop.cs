using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Music for Electro Pop Flamingo: E major, 126 to 128 BPM, four on the floor. One hook runs through all six songs: three, three, two, a step down to look at you, and back up, a little higher each time.
/// Its eighth bar is the bittersweet turn: the chord on A becomes minor and the tune leans on a C that does not belong to the key. She smiles, and for one bar you see what it costs.
/// Lounge: a koto remembers it after midnight. Duel: tight and bright. Floor: only pieces of it, put together bar by bar. Prism: half of it runs backwards. Sky: strings as wide as the clouds. Encore: a tone higher, in octaves, and higher still at the end.
/// Every bass and every chord bows to the kick, also where the kick is silent. Nothing important lives above 8 kHz.
/// </summary>
public static partial class Songs
{
    const string Emaj = "E F# G# A B C# D#";
    const string HookWayPop = "ABcgABEa";
    static readonly string[] Glam = { "0:E5:3! 3:C#5:3 6:B4:2 8:C#5:4 12:E5:2 14:F#5:2", "0:G#5:3! 3:F#5:3 6:E5:2 8:F#5:6 14:E5:2", "0:E5:3! 3:C#5:3 6:B4:2 8:C#5:4 12:E5:2 14:B5:2", "0:B5:3! 3:G#5:3 6:F#5:2 8:G#5:6 14:E5:2", "0:E5:3! 3:C#5:3 6:B4:2 8:C#5:4 12:E5:2 14:F#5:2", "0:G#5:3! 3:F#5:3 6:E5:2 8:F#5:6 14:F#5:2", "0:G#5:3! 3:E5:3 6:F#5:2 8:G#5:4 12:B5:4", "0:C6:4!~ 4:B5:4 8:A5:4 12:E5:4" };
    static readonly string[] GlamLow = { "0:C#5:3! 3:A4:3 6:G#4:2 8:A4:4 12:C#5:2 14:D#5:2", "0:E5:3! 3:D#5:3 6:B4:2 8:D#5:6 14:B4:2", "0:C#5:3! 3:G#4:3 6:G#4:2 8:G#4:4 12:C#5:2 14:E5:2", "0:F#5:3! 3:D#5:3 6:B4:2 8:D#5:6 14:B4:2", "0:C#5:3! 3:A4:3 6:G#4:2 8:A4:4 12:C#5:2 14:D#5:2", "0:E5:3! 3:D#5:3 6:B4:2 8:D#5:6 14:D#5:2", "0:E5:3! 3:B4:3 6:B4:2 8:E5:4 12:G#5:4", "0:A5:4! 4:E5:4 8:E5:4 12:C5:4~" };
    /// <summary>The last two bars when the song wants to go round again instead of turning sad. Over E and B.</summary>
    static readonly string[] GlamUp = { "0:G#5:3! 3:B5:3 6:C#6:2 8:B5:4 12:G#5:4", "0:F#5:3! 3:G#5:3 6:F#5:2 8:D#5:4 12:F#5:4" }, GlamUpLow = { "0:E5:3! 3:G#5:3 6:G#5:2 8:G#5:4 12:E5:4", "0:D#5:3! 3:D#5:3 6:D#5:2 8:B4:4 12:D#5:4" };
    /// <summary>What she sings over it without a word.</summary>
    static readonly string[] Aah = { "0:C#5:8 8:E5:8", "0:D#5:12 12:E5:4", "0:E5:8 8:G#5:8", "0:F#5:8 8:D#5:8", "0:E5:8 8:C#5:8", "0:F#5:12 12:D#5:4", "0:E5:8 8:B4:8", "0:E5:8 8:C5:8~" };
    /// <summary>The verse, cut from one breath with scissors. Over c A E B.</summary>
    static readonly string[] Snip = { "0:G#4:2! 3:G#4:1 4:B4:2 7:G#4:1 8:C#5:3 12:B4:2", "2:C#5:2 4:B4:2 6:G#4:3 10:F#4:2 12:E4:3", "0:G#4:2! 3:G#4:1 4:B4:2 7:G#4:1 8:E5:3 12:D#5:2", "2:D#5:2 4:B4:2 6:F#4:3 10:G#4:2 12:F#4:3" };
    static readonly Dictionary<char, string> PopChord = new() { ['A'] = "A3 C#4 E4 B4", ['B'] = "B3 D#4 F#4 B4", ['c'] = "G#3 C#4 E4 B4", ['g'] = "G#3 B3 D#4 F#4", ['E'] = "G#3 B3 E4 F#4", ['a'] = "A3 C4 E4 B4", ['f'] = "A3 C#4 F#4 G#4", ['s'] = "B3 E4 F#4 B4" };
    static readonly Dictionary<char, string> PopRoot = new() { ['A'] = "A1", ['B'] = "B1", ['c'] = "C#2", ['g'] = "G#1", ['E'] = "E2", ['a'] = "A1", ['f'] = "F#1", ['s'] = "B1" };
    const string Floor4 = "X...X...X...X...", TwoClap = "....X.......X...", OffHat = "..x...x...x...x.", Hats16 = "x.oxx.oxx.oxx.ox";
    static readonly string[] Bounce = { "X-.X-.X-..X-.X-.", "X-.X-.X-.X-.X.X." };

    /// <summary>The band of all her songs. Keeps the list of kicks, so that everything can bow to them, and the key, so that it can move.</summary>
    sealed class PopRig
    {
        public readonly Track T; public readonly PopKit K; readonly List<double> bows = new(); int up;
        public PopRig(Track t, int seed) { T = t; K = new PopKit(seed); Key(0); }
        /// <summary>Everything after this call sounds so many semitones higher than written.</summary>
        public void Key(int semis) { up = semis; string[] n = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" }; T.Scale = string.Join(' ', Emaj.Split(' ').Select(x => n[(Track.Midi(x) + semis) % 12])); }
        static char At(string way, int step) => way[Math.Min(way.Length - 1, step * way.Length / 16)];
        static double[] Notes(char c) => M(PopChord[c]);

        // ---- drums ----
        public void Kick(int bar, string p, double g = 1) { T.Drum(bar, p, (v, _) => K.Kick(v), "kick", g, 0, 0); Bow(bar, p); }
        /// <summary>The chords breathe as if there were a kick.</summary>
        public void Bow(int bar, string p) { for (int i = 0; i < 16; i++) if (p[i] != '.') bows.Add(T.T(bar, i)); }
        public void Clap(int bar, string p, double g = 1) => T.Drum(bar, p, (v, _) => K.Clap(v), "clap", g, 0.04, 1);
        public void Hat(int bar, string p, double g = 1) => T.Drum(bar, p, (v, _) => K.Hat(v), "hats", g, 0.25, 1);
        public void Open(int bar, string p, double g = 1) => T.Drum(bar, p, (v, _) => K.Open(v), "hats", g * 0.8, -0.2, 1);
        public void Shake(int bar, string p, double g = 1) => T.Drum(bar, p, (v, _) => K.Shake(v), "hats", g, -0.5, 3);
        public void Snap(int bar, string p, double g = 1) => T.Drum(bar, p, (v, _) => K.Snap(v), "clap", g, -0.15, 3);
        public void Toms(int bar, string p, double g = 1) { double[] hz = { 220, 165, 124, 92 }; for (int i = 0; i < 16; i++) if (char.IsDigit(p[i])) T.Add("toms", K.Tom(hz[p[i] - '0'], 0.9), T.T(bar, i), g, 0.6 - 0.4 * (p[i] - '0')); }
        public void Groove(int bar, int kind = 1)
        { // 0 kick and clap, 1 with off-beats, 2 with sixteenths, 3 everything and double claps
            Kick(bar, Floor4); Clap(bar, kind == 3 ? bar % 2 == 0 ? "....X......xX..." : "....X.......X.x." : TwoClap); if (kind >= 1) Open(bar, OffHat, kind == 1 ? 0.75 : 1); if (kind >= 2) Hat(bar, Hats16, 0.75); if (kind >= 3) Shake(bar, "xoxoxoxoxoxoxoxo", 0.6);
        }

        // ---- low end ----
        void Mask(int bar, string way, string mask, Action<double, double, double, double> play)
        { for (int i = 0; i < 16; i++) { char c = mask[i]; if (c is '.' or '-') continue; int len = 1; while (i + len < 16 && mask[i + len] == '-') len++; double m = Track.Midi(PopRoot[At(way, i)]) + up + (char.ToLower(c) == 'o' ? 12 : char.ToLower(c) == 'f' ? 7 : 0), at = T.T(bar, i); play(m, at, T.T(bar, i + len) - at - 0.006, char.IsUpper(c) ? 1 : 0.82); } }
        public void Sub(int bar, string way, string mask, double vel = 0.9) => Mask(bar, way, mask, (m, at, len, v) => T.Add("sub", Pop.Sub(m > 41.5 + 0.01 ? m - (m >= 40 + 7 ? 12 : 0) : m, len, v * vel), at));
        public void Rub(int bar, string way, string mask, double cut = 1500, double vel = 0.85) => Mask(bar, way, mask, (m, at, len, v) => T.Add("rub", Pop.Rubber(T.R, m < 40 ? m + 12 : m, len, v * vel, cut), at));

        // ---- chords ----
        /// <summary>Supersaw stabs, one stack per side. X loud, x softer, - lets it ring.</summary>
        public void Saws(int bar, string way, string strokes, double cut = 3600, double vel = 0.9, string bus = "saw", int oct = 0)
        { for (int i = 0; i < 16; i++) { char c = strokes[i]; if (c is '.' or '-') continue; int len = 1; while (i + len < 16 && strokes[i + len] == '-') len++; double at = T.T(bar, i), d = T.T(bar, i + len) - at - 0.02; foreach (double m in Notes(At(way, i))) for (int s = -1; s <= 1; s += 2) T.Add(bus, Pop.Super(T.R, m + up + oct, d, vel * (c == 'X' ? 1 : 0.78), cut, 0.14, 0.42), at, 1, s * 0.75); } }
        /// <summary>The same machines without the attack.</summary>
        public void Pads(int bar, string way, double cut = 1700, double vel = 0.7, double att = 0.12, string bus = "pad", int oct = 0)
        { for (int k = 0; k < way.Length; k++) { double at = T.T(bar, 16.0 * k / way.Length), d = T.T(bar, 16.0 * (k + 1) / way.Length) - at; foreach (double m in Notes(way[k])) for (int s = -1; s <= 1; s += 2) T.Add(bus, Pop.Super(T.R, m + up + oct, d - 0.01, vel, cut, 0.5, 0.85, att, 0.12, 0.14), at, 1, s * 0.85); } }
        public void Strings(int bar, string p, double vel = 0.8, double att = 0.09, double swell = 0, int oct = 0) => Bows(T, bar, p, vel, "strings", att, swell, up + oct);

        // ---- the tune and what surrounds it ----
        public void Pluck(int bar, string p, double vel = 0.9, int oct = 0, string bus = "pluck", double pan = 0, double cut = 4200, double decay = 0.085) => T.Play(bar, p, n => { foreach (double m in n.Midi) T.Add(bus, Pop.Pluck(T.R, m, n.Dur, n.Vel, cut, decay), n.T, 1, pan); }, vel, 1, 0, up + oct);
        /// <summary>The lead for the big moments: a stack of saws on one note, both sides.</summary>
        public void Lead(int bar, string p, double vel = 0.9, int oct = 0, string bus = "lead", double cut = 4600) => T.Play(bar, p, n => { for (int s = -1; s <= 1; s += 2) T.Add(bus, Pop.Super(T.R, n.Midi[0], n.Dur - 0.01, n.Vel, cut, 0.2, 0.55, 0.004, 0.045, 0.09), n.T, 1, s * 0.45); }, vel, 1, 0, up + oct);
        public void Koto(int bar, string p, double vel = 0.85, int oct = 0, double pan = 0.25) => T.Play(bar, p, n => { foreach (double m in n.Midi) T.Add("koto", Owl.Koto(T.R, m, Math.Max(0.35, n.Dur), n.Vel, n.Is('v') ? 1 : 0), n.T, 1, pan); }, vel, 3, 0, up + oct);
        public void Glass(int bar, string p, double vel = 0.8, int oct = 0, double ring = 0.42, string bus = "glass") => T.Play(bar, p, n => { foreach (double m in n.Midi) T.Add(bus, Pop.Glass(T.R, m, n.Dur, n.Vel, ring), n.T, 1, 0.6 * Math.Sin(m * 2.1 + n.Step)); }, vel, 2, 0, up + oct);
        /// <summary>A note that has already happened: it swells backwards and stops dead where it would have begun its end.</summary>
        public void Back(int bar, string p, double vel = 0.8, int oct = 0, string bus = "back") => T.Play(bar, p, n => { foreach (double m in n.Midi) for (int s = -1; s <= 1; s += 2) T.Add(bus, Pop.Flip(s < 0 ? Pop.Pluck(T.R, m, n.Dur - 0.02, n.Vel, 3200, 0.2, 0.3)[..(int)(n.Dur * SR)] : Pop.Glass(T.R, m, n.Dur, n.Vel, 0.3)[..(int)(n.Dur * SR)]), n.T, 1, s * 0.5); }, vel, 0, 0, up + oct);
        /// <summary>Wordless singing. Short notes are cut out of a longer one, long ones are doubled left and right.</summary>
        public void Sing(int bar, string p, double vel = 0.8, double open = 1, int oct = 0, string bus = "vox") => T.Play(bar, p, n => { foreach (double m in n.Midi) if (n.Dur < 0.42) T.Add(bus, Pop.Vox(T.R, m, n.Dur * 0.88, n.Vel, open, n.Is('!') ? -2 : 0), n.T, 1, 0.12 * Math.Sin(n.Step * 1.7)); else for (int s = -1; s <= 1; s++) T.Add(bus, Pop.Vox(T.R, m + 0.05 * s, n.Dur, n.Vel * (s == 0 ? 0.8 : 0.6), open, n.Is('!') ? -2 : 0), n.T + 0.006 * Math.Abs(s) + 0.004 * s, 1, 0.75 * s); }, vel, 1, 0, up + oct);
        public void Arp(int bar, string way, int[] order, double vel = 0.55, int oct = 12, int div = 16, bool glass = false, double cut = 3000, string bus = "arp")
        { for (int i = 0; i < div; i++) { double s = i * 16.0 / div, at = T.T(bar, s), d = T.T(bar, s + 16.0 / div) - at; var c = Notes(At(way, (int)s)); int k = order[(bar * div + i) % order.Length]; double m = c[k % 4] + 12 * (k / 4) + up + oct, v = vel * (i % 4 == 0 ? 1.15 : i % 2 == 0 ? 1 : 0.82); T.Add(bus, glass ? Pop.Glass(T.R, m, d, v, 0.2) : Pop.Pluck(T.R, m, d * 0.8, v, cut, 0.05, 0.16), at, 1, i % 2 == 0 ? -0.55 : 0.55); } }

        // ---- climbs, arrivals, exits ----
        /// <summary>Everybody looks up. hush = sixteenths of nothing at the end.</summary>
        public void Climb(int bar, double bars, double g = 1, double hush = 4, bool roll = true)
        {
            double end = bars * 16 - hush, at = T.T(bar, 0), len = T.T(bar, end) - at; for (int s = -1; s <= 1; s += 2)
            {
                T.Add("fx", Pop.Air(T.R, len, 350, 5200, u => u * u * Math.Min(1, (1 - u) * 90)), at, 1.1 * g, s * 0.8); var o = new float[(int)(len * SR)]; double a = 0.3 + 0.2 * s, b = 0.7; var lp = new Svf();
                for (int i = 0; i < o.Length; i++) { double u = i / (double)o.Length, f = Hz(52 + up + 24 * Math.Pow(u, 1.4)); lp.P(Syn.Saw(ref a, f * (1 + 0.004 * s)) + Syn.Saw(ref b, f * 1.5), 300 + 3600 * u * u, 1.1); o[i] = (float)(lp.Low * 0.3 * u * Math.Min(1, (1 - u) * 90)); } T.Add("fx", o, at, 0.55 * g, s * 0.6);
            }
            if (!roll) return; for (double s = 0; s < end;) { double u = s / end; T.Add("roll", K.Snare((0.25 + 0.65 * u * u) * g, 0.95 + 0.6 * u), T.T(bar, s), 1, 0.1 * Math.Sin(s)); s += u < 0.4 ? 4 : u < 0.68 ? 2 : u < 0.9 ? 1 : 0.5; }
        }
        /// <summary>Here it is: air that bursts, a sub that falls.</summary>
        public void Hit(int bar, double g = 1)
        {
            double at = T.T(bar, 0); for (int s = -1; s <= 1; s += 2) T.Add("fx", Pop.Air(T.R, 1.8, 6500, 1400, u => Math.Exp(-u * 5.5) * Math.Min(1, u * 900), 0.6), at, 1.2 * g, s * 0.85);
            var o = new float[(int)(0.9 * SR)]; double p = 0; for (int i = 0; i < o.Length; i++) { double x = i / (double)SR; p += 2 * Math.PI * (36 + 90 * Math.Exp(-x / 0.12)) / SR; o[i] = (float)(Math.Sin(p) * Math.Exp(-x / 0.24) * Math.Min(1, x / 0.004) * Math.Min(1, (0.9 - x) * 8)); } T.Add("toms", o, at, 0.55 * g);
        }
        public void Leave(int bar, double bars = 1, double g = 0.6) { double len = T.T(bar, bars * 16) - T.T(bar, 0); for (int s = -1; s <= 1; s += 2) T.Add("fx", Pop.Air(T.R, len, 5200, 260, u => Math.Pow(1 - u, 1.4) * Math.Min(1, u * 400)), T.T(bar, 0), g, s * 0.8); }
        /// <summary>A chord played backwards that ends exactly where the bar begins.</summary>
        public void Suck(int bar, char chord, double beats = 4, double g = 1)
        { double end = T.T(bar, 0), len = beats * 4 * T.Step16; foreach (double m in Notes(chord)) for (int s = -1; s <= 1; s += 2) T.Add("back", Pop.Flip(Pop.Super(T.R, m + up, len - 0.05, 0.8, 3400, len * 0.3, 0.1, 0.002, 0.01)[..(int)(len * SR)]), end - len, g * 0.8, s * 0.8); }

        // ---- the desk before the desk ----
        /// <summary>Every kick makes them bow and come up again before the next one: quick down, slow and round back.</summary>
        public void Breathe(double depth, params string[] names)
        {
            int n = T.N, a = SR / 250, z = (int)(Math.Min(0.4, 3.6 * T.Step16) * SR); var e = new float[n]; foreach (double at in bows) { int p = (int)Math.Round(at * SR); for (int i = -a; i < z; i++) { double v = i < 0 ? 1 + i / (double)a : 0.5 + 0.5 * Math.Cos(Math.PI * Math.Pow(i / (double)z, 0.75)); int k = ((p + i) % n + n) % n; if (v > e[k]) e[k] = (float)v; } }
            foreach (string b in names) { var x = T.Bus(b); for (int i = 0; i < n; i++) { float g = (float)(1 - depth * e[i]); x[0][i] *= g; x[1][i] *= g; } }
        }
        /// <summary>A low-pass that is turned by hand: points of (bar, Hz), first and last bar must agree.</summary>
        public void Turn(string bus, params (double bar, double hz)[] p)
        {
            for (int c = 0; c < 2; c++) { var f = new Svf(); var h = new Svf(); int i = 0, n = T.N; double cut = 0; Run(T.Bus(bus)[c], T.Loop, v => { int q = i++ % n; if (q % 16 == 0) { double x = q * (double)T.Bars / n; int k = Math.Max(0, Array.FindLastIndex(p, y => y.bar <= x)); var a = p[k]; var b = p[Math.Min(p.Length - 1, k + 1)]; cut = a.hz * Math.Pow(b.hz / a.hz, b.bar > a.bar ? Clamp((x - a.bar) / (b.bar - a.bar), 0, 1) : 0); } f.P(v, cut, 0.8); h.P(f.Low, cut * 1.1, 0.7); return h.Low; }); }
        }
        /// <summary>Opens and shuts a sound on sixteenths. X open, x half, . shut.</summary>
        public void Gate(string bus, int from, int to, string p)
        { var x = T.Bus(bus); double g = 1; int a = (int)(T.T(from, 0) * SR), z = Math.Min(T.N, (int)(T.T(to, 0) * SR)); g = 0; for (int i = a; i < z; i++) { int s = (int)((i / (double)SR) / T.Step16 + 1e-6) % 16; double w = p[s] == 'X' ? 1 : p[s] == 'x' ? 0.55 : 0.04; g += (w - g) * 0.009; x[0][i] *= (float)g; x[1][i] *= (float)g; } }

        /// <summary>What all her songs have in common at the desk.</summary>
        public Desk Desk(double breathe = 0.62)
        {
            var d = new Desk(T) { Bite = 0.5, Shelf = 2.2 }; Echo(T, "pluck", T.Step16 * 3, 0.26, 3); Echo(T, "glass", T.Step16 * 3, 0.34, 4); Echo(T, "koto", T.Step16 * 3, 0.24, 3); Echo(T, "vox", T.Step16 * 6, 0.2, 2); Echo(T, "arp", T.Step16 * 3, 0.25, 2);
            foreach (string b in new[] { "saw", "pad", "strings", "back", "lead" }) d.Cut(b, 180); foreach (string b in new[] { "pluck", "koto", "glass", "vox", "arp" }) d.Cut(b, 230); d.Cut("sub", 0, 260); d.Cut("rub", 95, 4200); d.Cut("hats", 3000); d.Cut("clap", 180); d.Cut("roll", 150); d.Eq("saw", (320, 0.9, -3), (3600, 0.9, -2)); d.Eq("pad", (330, 0.9, -3)); d.Eq("lead", (3400, 0.9, -2)); d.Eq("koto", (1900, 0.9, 2)); d.Eq("rub", (260, 1, -2), (800, 0.9, 2));
            Breathe(breathe, "saw", "pad", "strings"); Breathe(breathe * 0.45, "arp", "back", "vox"); Breathe(0.8, "sub"); Breathe(0.55, "rub"); return d;
        }
    }
    static readonly int[] UpFour = { 0, 1, 2, 3, 4, 3, 2, 1 }, Sparkle = { 0, 2, 4, 1, 3, 5, 2, 4 }, Threes = { 4, 2, 1, 5, 3, 2 };

    // ---------- POP LOUNGE: the bar in the clouds after midnight, 100 BPM, 40 bars. The party is behind the wall; somebody at the counter hums ----------
    static Track PopLounge()
    {
        var t = new Track("music.pop.lounge", 100, 40, 0.1, true, 8101); var p = new PopRig(t, 8151); const string way = "AcEBAcEa";
        void Keys2(int bar, string w, double vel) { for (int k = 0; k < w.Length; k++) { double at = 16.0 * k / w.Length; int i = 0; foreach (double m in M(PopChord[w[k]])) t.Add("keys", Ins.EPiano(m, 13.0 / w.Length * t.Step16, vel * (0.85 + 0.05 * i)), t.T(bar, at) + 0.012 * i, 1, -0.4 + 0.27 * i++); } }
        // the tune at half its speed: two bars of the song for one of the hook
        static string[] Slow(string bar) { var a = bar.Split(' ').Select(x => { var q = x.Split(':'); string l = new(q[2].TakeWhile(char.IsDigit).ToArray()); return (s: int.Parse(q[0]) * 2, n: q[1], l: int.Parse(l) * 2, f: q[2][l.Length..]); }).ToArray(); return new[] { string.Join(' ', a.Where(x => x.s < 16).Select(x => $"{x.s}:{x.n}:{x.l}{x.f}")), string.Join(' ', a.Where(x => x.s >= 16).Select(x => $"{x.s - 16}:{x.n}:{x.l}{x.f}")) }; }
        for (int b = 0; b < 40; b++)
        {
            char c = way[b % 8]; int s = b / 8; bool thin = s is 0 or 4; string w = s is 2 or 3 ? HookWayPop[(b - 16) / 2].ToString() : c.ToString(); p.Bow(b, thin ? "X.......X......." : Floor4);
            p.Pads(b, w, 900, s == 3 ? 0.75 : 0.6, 0.5); if (b % 2 == 0 || s >= 2 && !thin) Keys2(b, w, s == 3 ? 0.6 : 0.5); else T2(b, w);
            t.Drum(b, Floor4, (v, _) => p.K.Kick(v), "wall", thin ? 1 : 0.7, 0, 0); if (s is 1 or 2 or 3) { p.Snap(b, TwoClap, 0.9); p.Shake(b, s == 1 ? "..o...o...o...o." : "o.xoo.xoo.xoo.xo", 0.8); p.Sub(b, w, b % 2 == 0 ? "r-----r-..f---r-" : "r-----r-..r-f-o-", 0.8); }
            if (s == 0 && b >= 4) p.Sub(b, w, "r-------........", 0.55); if (s == 4 && b < 38) p.Sub(b, w, "r---------......", 0.6);
        }
        void T2(int b, string w) { var c = M(PopChord[w[0]]); int[] o = { 0, 2, 3, 1 }; for (int i = 0; i < 4; i++) t.Add("keys", Ins.EPiano(c[o[i]] + (i == 2 ? 12 : 0), 4 * t.Step16, 0.42), t.T(b, 4 * i + 2) + 0.006 * t.R.Gauss(), 1, 0.4 * Math.Sin(i * 2.0)); }
        for (int i = 0; i < 4; i++) { p.Glass(1 + 2 * i, new[] { "6:G#5:4 12:B5:6", "4:E5:4 10:F#5:6", "6:B5:4 12:C#6:6", "4:B5:4 10:G#5:6" }[i], 0.55, 0, 0.9); p.Sing(8 + 2 * i, new[] { "4:E4:12", "4:G#4:12", "4:F#4:12", "4:E4:8 12:F#4:6" }[i], 0.5, 0.4); p.Glass(33 + 2 * i > 38 ? 38 : 33 + 2 * i, new[] { "6:G#5:4 12:E5:6", "4:B4:4 10:F#5:6", "6:C#5:4 12:B4:6", "2:G#4:8" }[i], 0.5, 0, 0.9); }
        for (int i = 0; i < 8; i++) { var two = Slow(Glam[i]); p.Koto(16 + 2 * i, two[0], i < 4 ? 0.75 : 0.85, -12, 0.15); if (two[1] != "") p.Koto(17 + 2 * i, two[1], i < 4 ? 0.7 : 0.8, -12, 0.15); if (i >= 4) { var low = Slow(Aah[i]); p.Sing(16 + 2 * i, low[0], 0.55, 0.55, -12); p.Sing(17 + 2 * i, low[1], 0.55, 0.55, -12); p.Strings(16 + 2 * i, low[0], 0.45, 0.4, 0.2); p.Strings(17 + 2 * i, low[1], 0.45, 0.4, 0.2); } }
        p.Koto(12, "8:B4:4 12:C#5:4", 0.5, -12); p.Koto(13, "0:E5:10v", 0.55, -12); p.Koto(14, "8:G#4:4 12:B4:4", 0.5, -12); p.Koto(15, "0:A4:6 8:E4:8v", 0.5, -12);
        // glasses, and a room full of people who are somewhere else
        for (int i = 0; i < 26; i++) t.Add("room", Ins.Block(2100 + 1500 * t.R.NextDouble(), 0.2 + 0.3 * t.R.NextDouble(), 0.02 + 0.03 * t.R.NextDouble()), t.R.NextDouble() * t.N / SR, 1, t.R.Bi() * 0.9);
        var d = p.Desk(0.4); d.Cut("wall", 0, 170); d.Cut("pad", 160, 2600); d.Cut("keys", 130, 5200); d.Eq("keys", (300, 0.9, -2)); d.Cut("strings", 260, 4200); Pedal(t, "keys", 0.6, 1.4, 0.5);
        d.Put("wall", -8, 0.05); d.Put("clap", -15, 0.4, 0.2); d.Put("hats", -20.2, 0.2); d.Put("sub", -7); d.Put("pad", -7, 0.1, 0.4); d.Put("keys", -4.5, 0.2, 0.3); d.Put("koto", -2, 0.25, 0.35); d.Put("vox", -11, 0.1, 0.8); d.Put("strings", -13, 0, 0.6); d.Put("glass", -11, 0.1, 0.8); d.Put("room", -28, 0.3, 0.6);
        d.Finish(-18, 2.4, 0.4, 0.8, 1.25, (0, -2.5), (7.8, -1), (8, 0), (16, 0.8), (24, 1.8), (31.8, 1.8), (32.5, 0), (39.8, -2.5)); return t;
    }

    // ---------- POP DUEL (act 1): the opening number, 128 BPM, 64 bars ----------
    static Track PopDuel()
    {
        var t = new Track("music.pop.duel", 128, 64, 0, true, 8102); var p = new PopRig(t, 8152); const string verse = "cAEB", pre = "fgAB";
        // 0-3: lights on. The hook is there from the first beat, still behind a curtain
        for (int b = 0; b < 4; b++) { string w = HookWayPop[b].ToString(); p.Groove(b, b < 2 ? 0 : 1); p.Pluck(b, Glam[b], 0.85); p.Saws(b, w, Bounce[b % 2], 2600, 0.7); p.Sub(b, w, "..r-..r-..r-..r-"); p.Rub(b, w, "..r...r...r..or.", 1100); }
        p.Hit(0, 0.9); p.Toms(3, "............0.12");
        // 4-11: the verse is made of little pieces of voice, and a bass that will not stand still
        for (int i = 0; i < 8; i++) { int b = 4 + i; string w = verse[i % 4].ToString(); p.Groove(b, i < 4 ? 0 : 1); p.Hat(b, i < 4 ? "x...x...x...x.x." : "x.x.x.x.x.x.x.xx", 0.6); p.Sub(b, w, "r--...r-..r-..o."); p.Rub(b, w, i % 2 == 0 ? "r..r..r.r.o.r.f." : "r..r..r.r.o.f.or", 1300 + 90 * i); p.Sing(b, Snip[i % 4], 0.85); if (i % 2 == 1) p.Pluck(b, i % 4 == 1 ? "12:E5:1 13:G#5:1 14:B5:2" : "12:F#5:1 13:B5:1 14:D#6:2", 0.6); if (i >= 4) p.Arp(b, w, UpFour, 0.4, 12, 16, false, 1500 + 200 * i); }
        // 12-19: the floor lifts
        for (int i = 0; i < 8; i++) { int b = 12 + i; string w = pre[i % 4].ToString(); p.Groove(b, 2); p.Pads(b, w, 1400 + 260 * i, 0.75, 0.02); p.Sub(b, w, "r--r--r-..r-..r-"); p.Rub(b, w, "r.rr.rr.r.rr.rr.", 1200 + 120 * i, 0.75); p.Glass(b, new[] { "0:C#5:3! 3:E5:3 6:G#5:6", "0:B4:3! 3:D#5:3 6:F#5:6", "0:C#5:3! 3:E5:3 6:A5:6", "0:D#5:3! 3:F#5:3 6:B5:6" }[i % 4], 0.8, i >= 4 ? 12 : 0); if (i >= 4) p.Sing(b, new[] { "0:F#4:8 8:G#4:8", "0:G#4:12 12:B4:4", "0:C#5:8 8:B4:8", "0:B4:8 8:D#5:8" }[i % 4], 0.7); }
        p.Gate("pad", 12, 20, "X.xX.xX.X.xX.xXx");
        // 20-23: hold your breath
        for (int i = 0; i < 4; i++) { int b = 20 + i; string w = "AABs"[i].ToString(); if (i < 3) p.Kick(b, i < 2 ? Floor4 : "X.X.X.X.X.X.X.X."); if (i < 2) p.Clap(b, TwoClap); p.Pads(b, w, 1600 + 900 * i, 0.8, 0.02); if (i < 2) p.Sub(b, w, "r-------r-------", 0.7); p.Pluck(b, i < 3 ? "0:E5:3! 3:C#5:3 6:B4:2 8:C#5:4" : "0:E5:2! 2:C#5:2 4:B4:2! 6:E5:2 8:F#5:2!", 0.65 + 0.06 * i, i >= 2 ? 12 : 0); }
        p.Climb(20, 4); p.Suck(24, 'A', 2); p.Sing(23, "12:B4:1.5! 14:D#5:1.5!", 0.95);
        void Drop(int at, int kind)
        { // 0: the hook. 1: she sings over it. 2: all of it, in octaves
            p.Hit(at); for (int i = 0; i < 8; i++)
            {
                int b = at + i; bool tail = kind == 0 && i >= 6; string w = tail ? "EB"[i - 6].ToString() : HookWayPop[i].ToString(), tune = tail ? GlamUp[i - 6] : Glam[i], low = tail ? GlamUpLow[i - 6] : GlamLow[i]; p.Groove(b, kind == 0 ? 2 : 3); p.Saws(b, w, Bounce[i % 2], 4200, 0.95); p.Sub(b, w, "..r-..r-..r-..r-", 1); p.Rub(b, w, ".rrr.rrr.rrr.ror", 1500 + 200 * kind); p.Pluck(b, tune, 1); p.Koto(b, tune, 0.8, kind == 2 ? 0 : -12);
                if (kind >= 1) { p.Sing(b, Aah[i], 0.8, 1, -12); p.Pluck(b, low, 0.7, 0, "second", -0.35); } if (kind == 2) { p.Lead(b, tune, 0.85, -12); p.Arp(b, w, Sparkle, 0.45, 12); } if (i == 7) p.Toms(b, kind == 1 ? "........0.0.1.23" : "..........0.1.23"); if (i == 3) p.Suck(b + 1, w[0], 1, 0.6);
            }
        }
        Drop(24, 0); Drop(32, 1);
        // 40-47: one spotlight. A koto, a chord that breathes without a kick, and the turn to minor said twice
        p.Leave(40, 2); for (int i = 0; i < 8; i++) { int b = 40 + i; string w = HookWayPop[i].ToString(); p.Bow(b, Floor4); p.Pads(b, w, 900 + 170 * i, 0.55, 0.08); p.Sub(b, w, "r-----------....", 0.6); p.Koto(b, Glam[i], 1, -12, 0); p.Pluck(b, Glam[i], 0.3 + 0.03 * i, 0, "pluck", 0, 1500); if (i % 2 == 1) p.Glass(b, new[] { "8:F#5:4 12:B5:4", "8:G#5:4 12:D#6:4", "8:B5:4 12:F#5:4", "0:C6:8~ 8:A5:4 12:E5:4" }[i / 2], 0.5, 0, 0.8); if (i >= 4) { p.Snap(b, TwoClap, 0.8); p.Sing(b, Aah[i], 0.6, 0.6, -12); } }
        for (int i = 0; i < 4; i++) { int b = 48 + i; string w = "fgAs"[i].ToString(); p.Kick(b, i < 2 ? Floor4 : i == 2 ? "X.X.X.X.X.X.X.X." : NoHat); if (i < 3) p.Clap(b, i < 2 ? TwoClap : "....X...X...X.X."); p.Pads(b, w, 1900 + 800 * i, 0.85, 0.02); if (i < 2) p.Sub(b, w, "r--r--r-r--r--r-", 0.8); p.Pluck(b, new[] { "0:C#5:3! 3:E5:3 6:F#5:2 8:G#5:6", "0:D#5:3! 3:F#5:3 6:G#5:2 8:B5:6", "0:E5:3! 3:G#5:3 6:A5:2 8:C#6:6", "0:B5:2! 2:F#5:2 4:B5:2! 6:C#6:2 8:D#6:2!" }[i], 0.75 + 0.05 * i); }
        p.Climb(48, 4); p.Suck(52, 'A', 2); p.Sing(51, "12:D#5:1.5! 14:F#5:1.5!", 1); Drop(52, 2);
        // 60-63: a bow, and the curtain goes up again
        for (int i = 0; i < 4; i++) { int b = 60 + i; string w = "AcsB"[i].ToString(); p.Groove(b, i < 3 ? 2 : 0); p.Saws(b, w, i == 3 ? "X-----X-----X-X-" : Bounce[i % 2], 3600 - 300 * i, 0.9); p.Sub(b, w, "..r-..r-..r-..r-"); p.Rub(b, w, ".rrr.rrr.rrr.rrr", 1500 - 100 * i); p.Pluck(b, new[] { Glam[0], Glam[2], "0:B5:3! 3:F#5:3 6:E5:2 8:F#5:8", "0:F#5:3! 3:D#5:3 6:B4:2 8:D#5:8" }[i], 0.9); } p.Toms(63, "....0...0.1.2.33"); p.Suck(64, 'A', 2, 0.8);
        var d = p.Desk(); p.Turn("saw", (0, 700), (3.8, 3200), (4, 9000), (59, 9000), (60, 8000), (63.9, 700)); d.Cut("second", 240); d.Lean("pluck", 2.4, "saw", "vox", "arp", "second"); d.Lean("vox", 1, "saw", "pad");
        d.Put("kick", -5); d.Put("clap", -7.5, 0.25, 0.06); d.Put("hats", -12.7, 0.08); d.Put("toms", -10, 0.2, 0.1); d.Put("roll", -10, 0.2, 0.1); d.Put("sub", -5.5); d.Put("rub", -9, 0.05); d.Put("saw", -5, 0.15, 0.1); d.Put("pad", -8, 0.1, 0.3); d.Put("pluck", -3.6, 0.12, 0.16); d.Put("second", -12, 0.1, 0.2); d.Put("lead", -9, 0.1, 0.15); d.Put("koto", -8, 0.15, 0.2); d.Put("glass", -10, 0.1, 0.4); d.Put("arp", -15, 0.1, 0.25); d.Put("vox", -7.5, 0.12, 0.28); d.Put("back", -13, 0.1, 0.4); d.Put("fx", -13, 0.1, 0.2);
        d.Finish(-15, 1.9, 0.4, 0.7, 1.3, (0, -0.5), (4, -1), (11.9, -0.8), (12, 0), (20, 0.2), (23.7, 0), (24, 1), (39.9, 1), (40.2, -0.8), (48, -0.5), (51.7, 0), (52, 1.4), (60, 1), (63.8, -0.5)); return t;
    }

    // ---------- POP FLOOR (act 2): 126 BPM, 56 bars. Bass and clap. The hook comes in pieces, and every eighth bar everybody looks up ----------
    static Track PopFloor()
    {
        var t = new Track("music.pop.floor", 126, 56, 0, true, 8103); var p = new PopRig(t, 8153);
        string[] riff = { "R..r..r.r..o.r..", "R..r..r.r.f.o.r.", "R..r..r.r..o.r..", "R.r.r..f.o.r.fo." }; string[] ways = { "ccccccAB", "ccccccAB", "AABBccAB", "AABBggcB", "AcgBAcgB", HookWayPop, "ABcgABEB" };
        // the four pieces she cuts the hook into
        const string call = "0:E5:3! 3:C#5:3 6:B4:2", answer = "8:C#5:4 12:E5:2 14:F#5:2", high = "0:G#5:3! 3:F#5:3 6:E5:2", rest = "8:F#5:6";
        for (int b = 0; b < 56; b++)
        {
            int s = b / 8, i = b % 8; string w = ways[s][i].ToString(); bool break_ = s == 4, last = i == 7; // the player rarely stays longer than two of these blocks, so the first two already tell the whole story
            if (!break_) { p.Kick(b, last ? "X...X...X......." : Floor4); p.Clap(b, last ? "....X...X.X.XXXX" : s >= 5 ? i % 2 == 0 ? "....X......xX..." : "....X.......X.x." : TwoClap); p.Rub(b, w, last ? "R..r..r.r......." : riff[i % 4], s == 0 ? 700 + 120 * i : 1300 + 60 * i + 100 * s, 0.95); p.Sub(b, w, last ? "r--r--r-........" : i % 2 == 0 ? "r--r--r-..r-.r--" : "r--r--r-..f-r--."); }
            else { p.Bow(b, Floor4); p.Clap(b, i < 4 ? "....x.......x..." : "....x..x....x.x."); p.Rub(b, w, i < 4 ? "r.....r........." : "r..r..r.r..r..r.", 380 + 220 * i, 0.8); p.Pads(b, w, 700 + 300 * i, 0.6, 0.05); if (i >= 4) p.Kick(b, last ? "X.X.X.X.XXXX...." : Floor4, 0.75); }
            if (s >= 1 && !break_ && !last) p.Open(b, OffHat); if (s is 0 or 1 or 3) p.Hat(b, i < 4 && s == 0 ? "..x...x...x..xx." : Hats16, 0.6); if (s >= 2 && !break_) { p.Hat(b, Hats16, 0.7); p.Shake(b, "xoxoxoxoxoxoxoxo", 0.6); }
            if (i == 6) p.Climb(b, 2, s == 4 ? 1 : 0.55 + 0.06 * s, 4, s >= 1); if (i == 0) p.Hit(b, s == 0 ? 0.7 : s == 4 ? 0.4 : 0.9);
        }
        for (int i = 0; i < 8; i++)
        {
            // 0: a call every other bar. 8: she answers herself. 16: chords. 24: high and low take turns. 32: everything far away. 40: put together. 48: and again, louder
            if (i % 2 == 0) p.Pluck(i, i % 4 == 0 ? call : high, 0.8 + 0.02 * i); else if (i < 7) p.Sing(i, i % 4 == 1 ? "8:C#5:2! 10:C#5:1 12:E5:2" : "8:B4:2! 10:C#5:1 12:B4:2", 0.85);
            p.Pluck(8 + i, i % 2 == 0 ? call : high, 0.9); p.Sing(8 + i, i % 2 == 0 ? answer : "8:F#5:3! 12:E5:2", 0.85, 1, -12); if (i >= 4) p.Saws(8 + i, ways[1][i].ToString(), "....x-....x-..x-", 2200 + 300 * i, 0.8);
            p.Saws(16 + i, ways[2][i].ToString(), i == 7 ? "X-.X-.X-........" : Bounce[i % 2], 2600 + 250 * i, 0.85); if (i % 4 >= 2) p.Pluck(16 + i, i % 4 == 2 ? call + " " + answer : high + " " + rest, 0.9); else p.Sing(16 + i, i % 4 == 0 ? "0:C#5:1.5! 3:C#5:1.5! 6:B4:1.5!" : "0:D#5:1.5! 3:D#5:1.5! 6:F#5:1.5!", 0.9);
            p.Koto(24 + i, i % 2 == 0 ? call : "8:F#5:3! 11:E5:3 14:C#5:2", 0.95, -12); p.Pluck(24 + i, i % 2 == 0 ? "8:E5:2 10:G#5:2 12:B5:2!" : high, 0.85, 0, "pluck", i % 2 == 0 ? 0.4 : -0.4); p.Saws(24 + i, ways[3][i].ToString(), i == 7 ? "X-....X-........" : "..x-..x-..x-..x-", 2400, 0.75); if (i >= 4) p.Arp(24 + i, ways[3][i].ToString(), Threes, 0.45);
            p.Sing(32 + i, new[] { "0:E4:12", "0:E4:6 8:G#4:8", "0:D#4:12", "0:F#4:6 8:B4:8" }[i % 4], 0.65, 0.5 + 0.06 * i); p.Pluck(32 + i, Glam[i].Split(' ')[0] + (i >= 4 ? " " + Glam[i].Split(' ')[1] : ""), 0.55 + 0.05 * i, 0, "pluck", 0, 900 + 420 * i);
            for (int k = 0; k < 2; k++) { int b = 40 + 8 * k + i; bool up2 = k == 1 && i >= 6; string w = ways[5 + k][i].ToString(), tune = up2 ? GlamUp[i - 6] : Glam[i]; p.Saws(b, w, i == 7 ? "X-.X-.X-........" : Bounce[i % 2], 4000, 0.92); if (i == 7) tune = string.Join(' ', tune.Split(' ').Where(x => int.Parse(x.Split(':')[0]) < 12)); p.Pluck(b, tune, 1); p.Koto(b, tune, 0.75, -12); if (k == 1) { p.Sing(b, up2 ? "0:E5:8 8:F#5:4" : Aah[i], 0.75, 1, -12); p.Pluck(b, up2 ? GlamUpLow[i - 6] : GlamLow[i], 0.7, 0, "second", -0.35); } }
        }
        // the crowd on the floor counts itself in
        foreach (int b in new[] { 7, 15, 23, 31, 47, 55 }) Chant(t, b, "............X.X.", 64, 0.7);
        var d = p.Desk(0.6); d.Cut("second", 240); d.Cut("crowd", 260, 6000); d.Lean("pluck", 1.4, "saw", "vox", "rub"); d.Put("kick", -4); d.Put("clap", -6, 0.3, 0.08); d.Put("hats", -12.2, 0.08); d.Put("roll", -11, 0.2, 0.1); d.Put("toms", -10, 0.1); d.Put("sub", -5.8); d.Put("rub", -5, 0.06); d.Put("saw", -7, 0.15, 0.1); d.Put("pad", -8.5, 0.1, 0.3); d.Put("pluck", -5.5, 0.15, 0.2); d.Put("second", -11.5, 0.1, 0.2); d.Put("koto", -7.5, 0.15, 0.2); d.Put("vox", -7, 0.15, 0.25); d.Put("arp", -15, 0.1, 0.25); d.Put("crowd", -10, 0.3, 0.3); d.Put("fx", -12, 0.1, 0.2);
        d.Finish(-15, 1.6, 0.42, 0.65, 1.3, (0, -2), (7.7, -0.8), (8, 0), (16, 0), (31.9, 0.4), (32.2, -1.2), (39.7, 0), (40, 0.9), (55.7, 1), (55.95, -2)); return t;
    }

    // ---------- POP PRISM (act 3): 128 BPM, 48 bars. A hall of mirrors: what you hear has often not happened yet ----------
    static Track PopPrism()
    {
        var t = new Track("music.pop.prism", 128, 48, 0, true, 8104); var p = new PopRig(t, 8154); const string soft = "cAEBcAga";
        // a bar of the tune that runs from its end to its beginning
        static string Mirror(string bar) => string.Join(' ', bar.Replace("!", "").Replace("~", "").Split(' ').Select(x => { var q = x.Split(':'); return (int.Parse(q[0]), q[1], int.Parse(q[2])); }).Reverse().Select(x => $"{16 - x.Item1 - x.Item3}:{x.Item2}:{x.Item3}{(x.Item2 == "C6" || x.Item2 == "C5" ? "~" : "")}"));
        // 0-7: glass, a slow drum that hangs back, and notes that swell towards you
        p.Hit(0, 0.7); for (int i = 0; i < 8; i++) { int b = i; string w = soft[i].ToString(); p.Arp(b, w, Sparkle, 0.6, 12, 16, true, 3000, "glass"); p.Kick(b, i % 2 == 0 ? "X.........x....." : "X......x..x....."); p.Clap(b, "........X......."); p.Sub(b, w, i % 2 == 0 ? "r-------..r-----" : "r-----.r-.r-----", 0.85); if (i % 2 == 1) p.Back(b, Mirror(Glam[i]), 0.85); if (i >= 4) p.Hat(b, "x.xxx.xxx.xxx.xx", 0.5); p.Suck(b + 1, soft[(i + 1) % 8], 2, 0.8); }
        // 8-15: the lights begin to chop
        for (int i = 0; i < 8; i++) { int b = 8 + i; string w = soft[i].ToString(); p.Arp(b, w, Threes, 0.55, 12, 16, true, 3000, "glass"); p.Pads(b, w, 1500 + 300 * i, 0.85, 0.01); p.Kick(b, i < 4 ? "X.........x....." : i < 7 ? Floor4 : "X.X.X.X.X.X....."); p.Clap(b, i < 4 ? "........X......." : i < 7 ? TwoClap : "X...X...X.X....."); p.Sub(b, w, i < 4 ? "r-------..r-----" : "r--r--r-..r-r---"); p.Rub(b, w, "r.....r...r..r..", 700 + 160 * i, 0.7); p.Hat(b, Hats16, 0.55); p.Back(b, i % 2 == 0 ? Mirror(Snip[i % 4]) : Mirror(Glam[i]), 0.8); if (i >= 4) p.Sing(b, new[] { "4:G#4:1.5! 7:G#4:1.5! 10:B4:1.5!", "4:C#5:1.5! 7:C#5:1.5! 10:E5:1.5!", "4:D#5:1.5! 7:D#5:1.5! 10:B4:1.5!", "4:C5:1.5!~ 7:C5:1.5~ 10:A4:1" }[i % 4], 0.8); }
        p.Climb(14, 2, 0.9); p.Suck(16, 'A', 3);
        void Mirrors(int at, bool both)
        { // forward in one ear, backwards in the other
            p.Hit(at); for (int i = 0; i < 8; i++) { int b = at + i; string w = HookWayPop[i].ToString(); p.Groove(b, both ? 3 : 2); p.Saws(b, w, i % 2 == 0 ? "X-X.X-.X-.X-X.X-" : "X-X.X-.X-.X-.XXX", 3600, 0.85); p.Sub(b, w, "..r-..r-..r-..r-"); p.Rub(b, w, ".rrr.rrr.rrr.ror", 1400); p.Glass(b, Glam[i], 0.95, 0, 0.3); p.Pluck(b, Glam[i], 0.8, -12, "pluck", -0.3); p.Back(b, Mirror(Glam[i]), 0.65, both ? 0 : -12); if (both) { p.Sing(b, Aah[i], 0.75, 0.9, -12); p.Koto(b, Glam[i], 0.8, 0, 0.4); p.Arp(b, w, Sparkle, 0.4, 24, 16, true); } if (i == 7) p.Toms(b, "........0.0.1.23"); }
        }
        Mirrors(16, false);
        // 24-31: between two mirrors. Nothing here runs forward but the heart of it
        p.Leave(24, 2, 0.5); for (int i = 0; i < 8; i++) { int b = 24 + i; string w = "AcEaAcga"[i].ToString(); p.Bow(b, "X.....X...X....."); p.Pads(b, w, 1000 + 100 * i, 0.7, 0.2); p.Back(b, Mirror(Glam[i]), 0.9); p.Suck(b + 1, "AcEaAcgaA"[i + 1], 4, 0.7); p.Sub(b, w, "r-----------....", 0.6); if (i % 2 == 0) p.Glass(b, Glam[i].Split(' ')[0] + " " + Glam[i].Split(' ')[1], 0.6, 0, 0.9); if (i >= 2) p.Kick(b, i < 6 ? "X...............": "X.......X.......", 0.8); if (i >= 4) p.Sing(b, new[] { "0:E4:14", "0:G#4:14", "0:D#4:14", "0:E4:14" }[i - 4], 0.6, 0.3 + 0.15 * (i - 4)); }
        // 32-35: every lamp in the hall finds the same spot
        for (int i = 0; i < 4; i++) { int b = 32 + i; string w = "fgAs"[i].ToString(); p.Kick(b, i < 3 ? Floor4 : "X.X.X.X.X......."); p.Clap(b, i < 3 ? TwoClap : "X.X.X.X.X......."); p.Pads(b, w, 1500 + 900 * i, 0.9, 0.01); p.Arp(b, w, UpFour, 0.5 + 0.05 * i, 12, 16, true, 3000, "glass"); if (i < 2) p.Sub(b, w, "r--r--r-r--r--r-", 0.8); p.Back(b, new[] { "0:C#5:8 8:E5:8", "0:D#5:8 8:F#5:8", "0:E5:8 8:A5:8", "0:F#5:8 8:B5:4" }[i], 0.9); }
        p.Climb(32, 4, 1); p.Suck(36, 'A', 3); Mirrors(36, true);
        // 44-47: one image after the other goes out
        for (int i = 0; i < 4; i++) { int b = 44 + i; string w = "AcgB"[i].ToString(); p.Groove(b, i < 2 ? 2 : 0); p.Saws(b, w, i % 2 == 0 ? "X-X.X-.X-.X-X.X-" : "X-X.X-.X-.X-....", 3000 - 500 * i, 0.8); p.Sub(b, w, "..r-..r-..r-..r-"); p.Glass(b, i % 2 == 0 ? Glam[i] : Glam[i].Split(' ')[0] + " " + Glam[i].Split(' ')[1], 0.85, 0, 0.35); p.Back(b, Mirror(Glam[i]), 0.6); } p.Suck(48, 'c', 3, 0.8);
        p.Gate("pad", 8, 16, "X.XX.X.XX.X.XX.X"); p.Gate("pad", 32, 36, "XxXxXxXxXxXxXxXx");
        var d = p.Desk(0.6); d.Lean("glass", 2.4, "saw", "back", "vox", "arp"); d.Put("kick", -4.5); d.Put("clap", -7.5, 0.35, 0.2); d.Put("hats", -13.7, 0.1); d.Put("toms", -10, 0.2, 0.1); d.Put("roll", -11, 0.2, 0.2); d.Put("sub", -5); d.Put("rub", -9.5, 0.05); d.Put("saw", -7, 0.15, 0.15); d.Put("pad", -7, 0.1, 0.35); d.Put("glass", -4, 0.1, 0.35); d.Put("pluck", -8.5, 0.1, 0.2); d.Put("back", -8.5, 0.05, 0.3); d.Put("koto", -9, 0.15, 0.2); d.Put("arp", -16, 0.1, 0.4); d.Put("vox", -8.5, 0.1, 0.4); d.Put("fx", -13, 0.1, 0.2);
        d.Finish(-15.3, 2.6, 0.4, 0.8, 1.3, (0, -1), (8, -0.8), (15.7, -0.2), (16, 0.8), (23.9, 0.8), (24.3, -1), (32, -0.6), (35.7, 0), (36, 1.2), (43.9, 1.2), (47.9, -1)); return t;
    }

    // ---------- POP SKY (act 4): over the clouds, 128 BPM, 64 bars. Big chords, strings that breathe with the kick ----------
    static Track PopSky()
    {
        var t = new Track("music.pop.sky", 128, 64, 0, true, 8105); var p = new PopRig(t, 8155); const string wide = "AEBcAEga", verse = "cBAEcBAB"; const string Hold = "X-------X-----X-";
        // top line of the strings: long notes of the hook, so that it is there even where nobody plays it
        string[] bow = { "0:C#5+E5:16", "0:B4+G#5:16", "0:D#5+F#5:16", "0:E5+G#5:8 8:G#5+B5:8", "0:C#5+E5:16", "0:E5+G#5:16", "0:D#5+B5:16", "0:E5+C6:8~ 8:E5+A5:8" }, cello = { "0:A2:16", "0:E3:16", "0:B2:16", "0:C#3:16", "0:A2:16", "0:E3:16", "0:G#2:16", "0:A2:16" };
        // 0-7: the clouds open
        p.Hit(0); for (int i = 0; i < 8; i++) { string w = wide[i].ToString(); p.Groove(i, i < 4 ? 0 : 1); p.Saws(i, w, i % 4 == 3 ? "X-------X---X---" : "X---------------", 3000 + 150 * i, 0.9); p.Strings(i, bow[i], 0.8); p.Strings(i, cello[i], 0.75); p.Sub(i, w, "..r-..r-..r-..r-"); if (i % 2 == 1) p.Pluck(i, Glam[i], 0.75); if (i == 7) p.Toms(i, "........0.1.2.33"); }
        // 8-15: verse with room around it
        for (int i = 0; i < 8; i++) { int b = 8 + i; string w = verse[i].ToString(); p.Groove(b, i < 4 ? 0 : 1); p.Hat(b, "x.x.x.x.x.x.x.xx", 0.5); p.Sub(b, w, "r--r--r-..r-..r-"); p.Rub(b, w, "r..r..r.r..r..f.", 1000 + 100 * i); p.Pads(b, w, 1100 + 120 * i, 0.6, 0.15); p.Sing(b, new[] { "0:E4:6! 6:G#4:2 8:B4:8", "0:F#4:6! 6:D#4:2 8:F#4:8", "0:E4:6! 6:G#4:2 8:C#5:8", "0:B4:6! 6:G#4:2 8:F#4:8", "0:E4:6! 6:G#4:2 8:B4:8", "0:D#5:6! 6:B4:2 8:F#4:8", "0:C#5:6! 6:E5:2 8:C#5:8", "0:D#5:14!" }[i], 0.85); if (i % 2 == 1) p.Glass(b, new[] { "4:F#5:2 6:B5:2 8:D#6:6", "4:E5:2 6:G#5:2 8:B5:6", "4:F#5:2 6:B5:2 8:D#6:6", "4:B5:2 6:D#6:2 8:F#6:6" }[i / 2], 0.55, 0, 0.7); }
        // 16-23: up
        for (int i = 0; i < 8; i++) { int b = 16 + i; string w = "fAEBfABs"[i].ToString(); if (i < 6) p.Groove(b, i < 4 ? 1 : 2); else p.Kick(b, i == 6 ? "X.X.X.X.X.X.X.X." : "X.X.X.X.XXXX...."); p.Pads(b, w, 1500 + 350 * i, 0.8, 0.03); if (i < 7) p.Sub(b, w, i < 6 ? "r--r--r-..r-..r-" : "r---r---r---r---", 0.85); p.Strings(b, new[] { "0:F#4+C#5:16s", "0:A4+E5:16s", "0:B4+E5:16s", "0:B4+F#5:16s", "0:C#5+F#5:16s", "0:C#5+A5:16s", "0:D#5+B5:16s", "0:E5+B5:12s" }[i], 0.55 + 0.05 * i, 0.08, 0.3); p.Arp(b, w, UpFour, 0.35 + 0.03 * i, 12, 16, false, 1400 + 300 * i); }
        p.Climb(20, 4); p.Suck(24, 'A', 3); p.Sing(23, "12:B4:1.5! 14:E5:1.5!", 1);
        void Drop(int at, int kind)
        {
            p.Hit(at); for (int i = 0; i < 8; i++)
            {
                int b = at + i; bool tail = kind == 0 && i >= 6; string w = tail ? "EB"[i - 6].ToString() : HookWayPop[i].ToString(), tune = tail ? GlamUp[i - 6] : Glam[i]; p.Groove(b, kind == 0 ? 2 : 3); p.Saws(b, w, i % 2 == 0 ? "X-----X---X-----" : "X-----X---X-X---", 4400, 0.95); p.Saws(b, w, i % 2 == 0 ? "X-----X---X-----" : "X-----X---X-X---", 4200, 0.6, "high", 12); p.Sub(b, w, "..r-..r-..r-..r-", 1); p.Rub(b, w, ".rrr.rrr.rrr.rrr", 1300);
                p.Lead(b, tune, 0.95); p.Pluck(b, tune, 0.8); p.Strings(b, tail ? new[] { "0:E5+G#5:16", "0:F#5+B5:16" }[i - 6] : new[] { "0:C#5+E5:16", "0:D#5+F#5:16", "0:E5+G#5:16", "0:F#5+B5:16", "0:E5+A5:16", "0:F#5+B5:16", "0:G#5+B5:16", "0:A5+C6:16~" }[i], 0.8, 0.05); if (kind >= 1) { p.Sing(b, Aah[i], 0.85, 1, -12); p.Koto(b, tune, 0.85, 0); } if (kind == 2) { p.Lead(b, GlamLow[i], 0.7, 0, "second"); p.Arp(b, w, Sparkle, 0.4, 12); } if (i == 7) p.Toms(b, "........0.0.1.23");
            }
        }
        Drop(24, 0); Drop(32, 1);
        // 40-47: nothing but air under her feet
        p.Leave(40, 3); for (int i = 0; i < 8; i++) { int b = 40 + i; string w = wide[i].ToString(); p.Bow(b, Floor4); p.Strings(b, bow[i], 0.5 + 0.04 * i, 0.3, 0.2); p.Strings(b, cello[i], 0.6, 0.25); p.Pads(b, w, 900 + 200 * i, 0.55, 0.3); p.Glass(b, Glam[i], 0.55 + 0.03 * i, 0, 0.7); if (i >= 4) { p.Sing(b, Aah[i], 0.6, 0.6, -12); p.Snap(b, TwoClap, 0.7); p.Sub(b, w, "r-----------....", 0.6); } }
        for (int i = 0; i < 4; i++) { int b = 48 + i; string w = "fABs"[i].ToString(); p.Kick(b, i < 2 ? Floor4 : i == 2 ? "X.X.X.X.X.X.X.X." : NoHat); if (i < 3) p.Clap(b, TwoClap); p.Pads(b, w, 1800 + 800 * i, 0.85, 0.02); p.Strings(b, new[] { "0:C#5+F#5:16s", "0:C#5+A5:16s", "0:D#5+B5:16s", "0:E5+B5:12s" }[i], 0.7 + 0.08 * i, 0.06, 0.3); if (i < 2) p.Sub(b, w, "r--r--r-r--r--r-", 0.8); }
        p.Climb(48, 4); p.Suck(52, 'A', 3); p.Sing(51, "12:B4:1.5! 14:E5:1.5!", 1); Drop(52, 2);
        for (int i = 0; i < 4; i++) { int b = 60 + i; string w = "AEcB"[i].ToString(); p.Groove(b, 1); p.Saws(b, w, i == 3 ? "X-----X-----X-X-" : "X---------------", 3600, 0.9); p.Strings(b, new[] { "0:C#5+E5:16", "0:E5+G#5:16", "0:E5+B5:16", "0:D#5+F#5:16" }[i], 0.8); p.Sub(b, w, "..r-..r-..r-..r-"); p.Lead(b, new[] { Glam[0], Glam[6], Glam[2], "0:B5:4! 4:F#5:4 8:D#5:8" }[i], 0.85); } p.Toms(63, "....0...0.1.2.33");
        var d = p.Desk(0.68); d.Cut("high", 400, 8000); p.Breathe(0.68, "high"); d.Cut("second", 240); d.Lean("lead", 2.4, "saw", "strings", "vox", "high"); d.Lean("vox", 1, "pad", "strings"); d.Put("kick", -5); d.Put("clap", -8, 0.3, 0.12); d.Put("hats", -13.2, 0.08); d.Put("toms", -10, 0.2, 0.15); d.Put("roll", -11, 0.2, 0.15); d.Put("sub", -5.5); d.Put("rub", -10.5, 0.05); d.Put("saw", -5, 0.15, 0.2); d.Put("high", -12, 0.1, 0.3); d.Put("pad", -8.5, 0.1, 0.35); d.Put("strings", -7.5, 0.1, 0.4); d.Put("lead", -4.5, 0.12, 0.2); d.Put("second", -11.5, 0.1, 0.2); d.Put("pluck", -7.5, 0.12, 0.25); d.Put("glass", -8.5, 0.1, 0.5); d.Put("koto", -9, 0.15, 0.25); d.Put("arp", -15, 0.1, 0.3); d.Put("vox", -7, 0.12, 0.4); d.Put("back", -13, 0.1, 0.4); d.Put("fx", -13, 0.1, 0.25);
        d.Finish(-15, 2.9, 0.4, 0.8, 1.3, (0, -0.2), (8, -0.8), (16, -0.4), (23.7, 0), (24, 1), (39.9, 1), (40.3, -0.5), (48, -0.4), (51.7, 0), (52, 1.4), (59.9, 1.4), (60, 0.5), (63.9, 0)); return t;
    }

    // ---------- POP ENCORE (act 5): 128 BPM, 72 bars. A tone higher from the first beat, a third higher at the end ----------
    static Track PopEncore()
    {
        var t = new Track("music.pop.encore", 128, 72, 0, true, 8106); var p = new PopRig(t, 8156); const string Double = "....X.x.....X.xx";
        void Drop(int at, int kind, int key)
        { // 0: straight in. 1: with her voice. 2: the last one
            p.Key(key); int home = key == 5 ? -12 : 0; p.Hit(at, 1); for (int i = 0; i < 8; i++)
            {
                int b = at + i; bool tail = kind == 0 && i >= 6 || kind == 3 && i >= 6; string w = tail ? "EB"[i - 6].ToString() : HookWayPop[i].ToString(), tune = tail ? GlamUp[i - 6] : Glam[i], low = tail ? GlamUpLow[i - 6] : GlamLow[i]; p.Kick(b, i == 7 ? "X...X...X.X.X.X." : Floor4); p.Clap(b, Double); p.Open(b, OffHat); p.Hat(b, Hats16, 0.7); p.Shake(b, "xoxoxoxoxoxoxoxo", 0.6); p.Saws(b, w, Bounce[i % 2], 4400, 0.95, "saw", key == 5 ? -12 : 0); if (key == 5) p.Saws(b, w, Bounce[i % 2], 4200, 0.8); p.Sub(b, w, "..r-..r-..r-..r-", 1); p.Rub(b, w, i % 2 == 0 ? ".rrr.rrr.rrr.ror" : ".rrr.rro.rrr.fro", 1600);
                p.Lead(b, tune, 0.95, home); p.Pluck(b, tune, 0.95, home + (kind == 0 ? 0 : 0)); p.Koto(b, tune, 0.85, home == 0 ? -12 : 0); if (kind >= 1) { p.Sing(b, tail ? "0:E5:8 8:F#5:8" : Aah[i], 0.9, 1, -12); p.Lead(b, low, 0.7, home, "second"); } if (kind >= 2) { p.Lead(b, tune, 0.6, home + 12, "octave", 3600); p.Strings(b, tail ? new[] { "0:E5+G#5:16", "0:F#5+B5:16" }[i - 6] : new[] { "0:C#5+E5:16", "0:D#5+F#5:16", "0:E5+G#5:16", "0:F#5+B5:16", "0:E5+A5:16", "0:F#5+B5:16", "0:G#5+B5:16", "0:A5+C6:16~" }[i], 0.8, 0.05, 0, home); p.Arp(b, w, Sparkle, 0.4, home + 12); }
                if (i == 3) p.Toms(b, "............0.12"); if (i == 7) p.Toms(b, "........0.0.1.23");
            }
        }
        // 0-7: no introduction. Everybody knows the song by now
        Drop(0, 0, 2);
        // 8-15: the voice, the floor and the clap
        for (int i = 0; i < 8; i++) { int b = 8 + i; string w = "cAEBcAEB"[i].ToString(); p.Kick(b, Floor4); p.Clap(b, i < 4 ? TwoClap : Double); p.Hat(b, Hats16, 0.6); if (i >= 4) p.Open(b, OffHat, 0.8); p.Sub(b, w, "r--...r-..r-..o."); p.Rub(b, w, i % 2 == 0 ? "r..r..r.r.o.r.f." : "r..r..r.r.o.f.or", 1500 + 90 * i, 0.95); p.Sing(b, Snip[i % 4], 0.95); if (i % 2 == 1) p.Koto(b, i % 4 == 1 ? "8:E5:1! 9:F#5:1 10:G#5:1! 11:B5:1 12:C#6:4!v" : "8:B4:1! 9:D#5:1 10:F#5:1! 11:G#5:1 12:B5:4!v", 0.9); if (i >= 4) p.Saws(b, w, "....x-....x-..x-", 2600 + 200 * i, 0.8); }
        for (int i = 0; i < 4; i++) { int b = 16 + i; string w = "fgAs"[i].ToString(); p.Kick(b, i < 2 ? Floor4 : i == 2 ? "X.X.X.X.X.X.X.X." : NoHat); if (i < 3) p.Clap(b, i < 2 ? TwoClap : "X...X...X...X.X."); p.Pads(b, w, 1900 + 800 * i, 0.85, 0.02); if (i < 2) p.Sub(b, w, "r--r--r-r--r--r-", 0.85); p.Pluck(b, new[] { "0:C#5:3! 3:E5:3 6:F#5:2 8:G#5:6", "0:D#5:3! 3:F#5:3 6:G#5:2 8:B5:6", "0:E5:3! 3:G#5:3 6:A5:2 8:C#6:6", "0:B5:2! 2:F#5:2 4:B5:2! 6:C#6:2 8:D#6:2!" }[i], 0.85); }
        p.Climb(16, 4); p.Suck(20, 'A', 2); p.Sing(19, "12:D#5:1.5! 14:F#5:1.5!", 1); Drop(20, 1, 2); Drop(28, 2, 2);
        // 36-43: the last quiet bars of the whole fight. She sings it herself, and it is the only time that the tune is slow
        p.Leave(36, 2); for (int i = 0; i < 8; i++) { int b = 36 + i; string w = HookWayPop[i].ToString(); p.Bow(b, Floor4); p.Pads(b, w, 1000 + 160 * i, 0.7, 0.1); p.Sub(b, w, "r-----------....", 0.6); p.Sing(b, Glam[i], 0.8, 0.7, -12, "alone"); p.Strings(b, new[] { "0:C#5+E5:16", "0:D#5+F#5:16", "0:E5+G#5:16", "0:D#5+B5:16", "0:E5+A5:16", "0:F#5+B5:16", "0:G#5+B5:16", "0:E5+C6:16~" }[i], 0.4 + 0.05 * i, 0.25, 0.2, -12); if (i % 2 == 1) p.Glass(b, new[] { "8:F#5:4 12:B5:4", "8:G#5:4 12:D#6:4", "8:B5:4 12:F#5:4", "4:B5:4 8:A5:4 12:E5:4" }[i / 2], 0.5, 0, 0.8); if (i >= 4) p.Snap(b, i < 6 ? TwoClap : Double, 0.9); }
        // 44-47: E major, where all of this began, is the door to A
        for (int i = 0; i < 4; i++) { int b = 44 + i; string w = "cAgs"[i].ToString(); if (i == 3) { p.Key(5); w = "s"; } p.Kick(b, i < 2 ? Floor4 : i == 2 ? "X.X.X.X.X.X.X.X." : NoHat); if (i < 3) p.Clap(b, i < 2 ? Double : "X.X.X.X.X.X.X.X."); p.Pads(b, w, 1900 + 800 * i, 0.9, 0.02, "pad", i == 3 ? -12 : 0); if (i < 2) p.Sub(b, w, "r--r--r-r--r--r-", 0.85); if (i < 3) p.Strings(b, new[] { "0:G#4+E5:16s", "0:A4+E5:16s", "0:B4+F#5:16s" }[i], 0.7 + 0.08 * i, 0.06, 0.3); else p.Strings(b, "0:E4+B4:12s", 0.95, 0.06, 0.3); }
        p.Climb(44, 4, 1.05); p.Suck(48, 'A', 3); p.Sing(47, "12:B4:1.5! 14:D#5:1.5!", 1, 1, -12); Drop(48, 2, 5); Drop(56, 3, 5);
        // 64-71: everybody stays on the stage, and the way back down is part of the show
        for (int i = 0; i < 8; i++) { int b = 64 + i; p.Key(i < 4 ? 5 : 2); int oct = i < 4 ? -12 : 0; string w = "ABcEfgAB"[i].ToString(); p.Kick(b, i == 7 ? "X...X...X.X....." : Floor4); p.Clap(b, i == 7 ? "....X...X.X.XXXX" : Double); p.Open(b, OffHat); p.Hat(b, Hats16, 0.6); p.Saws(b, w, i % 4 == 3 ? "X-----X-----X-X-" : Bounce[i % 2], 3800, 0.9, "saw", oct); p.Sub(b, w, "..r-..r-..r-..r-"); p.Rub(b, w, ".rrr.rrr.rrr.rrr", 1400); p.Koto(b, i < 4 ? Glam[new[] { 0, 1, 2, 6 }[i]] : new[] { "0:C#5:2! 2:E5:2 4:F#5:2 6:G#5:2 8:C#5:8!v", "0:D#5:2! 2:F#5:2 4:G#5:2 6:B5:2 8:D#5:8!v", "0:E5:2! 2:G#5:2 4:A5:2 6:C#6:2 8:E5:8!v", "0:F#5:2! 2:B5:2 4:D#6:4!v 8:B5:2 10:F#5:2" }[i - 4], 0.95, oct); if (i < 4) p.Lead(b, Glam[new[] { 0, 1, 2, 6 }[i]], 0.8, oct); else p.Sing(b, new[] { "0:F#4:3! 3:F#4:3! 6:G#4:6!", "0:G#4:3! 3:G#4:3! 6:B4:6!", "0:C#5:3! 3:C#5:3! 6:E5:6!", "0:D#5:3! 3:D#5:3! 6:F#5:4!" }[i - 4], 0.95); }
        p.Climb(70, 2, 0.8); p.Key(2); p.Suck(72, 'A', 1);
        foreach (int b in new[] { 15, 43, 71 }) Chant(t, b, "............X.X.", 66, 0.7);
        var d = p.Desk(0.62); d.Cut("second", 240); d.Cut("octave", 500, 7500); d.Cut("alone", 200); d.Eq("alone", (320, 1, -2)); d.Cut("crowd", 260, 6000); Echo(t, "alone", t.Step16 * 3, 0.22, 3); d.Lean("lead", 1.6, "saw", "strings", "vox"); d.Lean("vox", 1, "saw");
        d.Put("kick", -5); d.Put("clap", -7, 0.28, 0.08); d.Put("hats", -12.7, 0.08); d.Put("toms", -9.5, 0.2, 0.12); d.Put("roll", -10, 0.2, 0.12); d.Put("sub", -5.5); d.Put("rub", -8.5, 0.05); d.Put("saw", -5, 0.15, 0.12); d.Put("pad", -7.5, 0.1, 0.3); d.Put("strings", -9.5, 0.1, 0.35); d.Put("lead", -5, 0.1, 0.16); d.Put("octave", -12, 0.1, 0.3); d.Put("second", -11, 0.1, 0.2); d.Put("pluck", -6.5, 0.12, 0.16); d.Put("koto", -7.5, 0.15, 0.2); d.Put("arp", -15, 0.1, 0.25); d.Put("glass", -10, 0.1, 0.5); d.Put("vox", -6.5, 0.12, 0.28); d.Put("alone", -5, 0.1, 0.5); d.Put("back", -13, 0.1, 0.4); d.Put("crowd", -10, 0.3, 0.3); d.Put("fx", -13, 0.1, 0.2);
        d.Finish(-15, 2, 0.4, 0.7, 1.3, (0, 0.5), (7.9, 0.5), (8, -0.6), (16, -0.4), (19.7, 0), (20, 0.8), (35.9, 1), (36.3, -0.8), (44, -0.4), (47.7, 0), (48, 1.4), (63.9, 1.4), (64, 0.8), (71.9, 0.5)); return t;
    }
    /// <summary>The same check as for the owl: can the hook be found again in the finished song?</summary>
    public static void FindPopTunes(string dir)
    {
        foreach (var (id, bpm, name, bar, tune, up) in new[] { ("duel", 128.0, "curtain", 0, Glam[..4], 0), ("duel", 128, "drop 1", 24, Glam[..6], 0), ("duel", 128, "drop 2", 32, Glam, 0), ("duel", 128, "koto alone", 40, Glam, -12), ("duel", 128, "drop 3", 52, Glam, 0), ("floor", 126, "together", 40, Glam[..7], 0), ("prism", 128, "mirrors 1", 16, Glam, 0), ("prism", 128, "mirrors 2", 36, Glam, 0), ("sky", 128, "drop 1", 24, Glam[..6], 0), ("sky", 128, "glass", 40, Glam, 0), ("sky", 128, "drop 3", 52, Glam, 0), ("encore", 128, "drop 1", 0, Glam[..6], 2), ("encore", 128, "drop 3", 28, Glam, 2), ("encore", 128, "she alone", 36, Glam, -10), ("encore", 128, "last drop", 48, Glam, -7), ("bridge", 168, "chorus 1", 8, Ache, 0), ("bridge", 168, "chorus 2", 20, Ache[..6], 0) })
        { var c = Wav.Read(Path.Combine(dir, (id == "bridge" ? "music.owl." : "music.pop.") + id + ".wav")); var m = new float[c[0].Length]; for (int i = 0; i < m.Length; i++) m[i] = (c[0][i] + c[1][i]) / 2; var (a, b, n) = Measure.Tune(m, bpm, bar, tune, up); Console.WriteLine($"{id,-8} {name,-10} strongest pitch in {a}/{n} notes, among the first three in {b}/{n}"); }
    }

    // ---- showcase: total black, one lamp, a heel, and then all of them. 129 for 128 BPM, twelve sixteenths, and the pose is the bar in which she looks at you ----
    static void PopIntroMix(PopRig p)
    {
        var t = p.T; var d = p.Desk(0.5); d.Put("kick", -5); d.Put("clap", -6, 0.25, 0.08); d.Put("hats", -12.2); d.Put("toms", -9, 0.2, 0.1); d.Put("roll", -11, 0.2, 0.1); d.Put("sub", -6); d.Put("rub", -9.5, 0.05); d.Put("saw", -4.5, 0.15, 0.12); d.Put("lead", -5, 0.1, 0.18); d.Put("pluck", -4.5, 0.12, 0.2); d.Put("koto", -5, 0.15, 0.25); d.Put("glass", -9, 0.1, 0.4); d.Put("vox", -6, 0.12, 0.3); d.Put("back", -9, 0.1, 0.3); d.Put("fx", -13, 0.1, 0.2); d.Finish(-15, 1.7, 0.4, 0.7);
    }
    static Track PopUp()
    {
        var t = Part("intro.pop.up", 12, 0, Emaj, 8171, false); var p = new PopRig(t, 8181); p.Snap(0, "X.....X.........", 1); p.Koto(0, "0:E5:3! 3:C#5:3 6:B4:2", 0.9); p.Sub(0, "A", "r-----f---......", 0.6); p.Pluck(0, "6:B4:1! 7:C#5:1 8:E5:1! 9:F#5:1", 0.8); p.Sing(0, "8:B4:1.5! 10:D#5:1.5!", 0.9); t.Drum(0, "......x.x.xx....", (v, _) => p.K.Snare(v * 0.8, 1.1), "roll", 1, 0, 0);
        double len = 11.4 * t.Step16; for (int s = -1; s <= 1; s += 2) t.Add("fx", Pop.Air(t.R, len, 350, 5000, u => u * u * Math.Min(1, (1 - u) * 60)), 0, 1.1, s * 0.8); foreach (double m in M(PopChord[(char)65])) for (int s = -1; s <= 1; s += 2) t.Add("back", Pop.Flip(Pop.Super(t.R, m, 0.6, 0.8, 3200, 0.2, 0.1)[..(int)(0.62 * SR)]), 11.5 * t.Step16 - 0.62, 0.8, s * 0.8); PopIntroMix(p); return t;
    }
    static Track PopPose()
    {
        var t = Part("intro.pop.pose", 12, 0, Emaj, 8172, true); var p = new PopRig(t, 8182); p.Hit(0); p.Kick(0, Floor4); p.Kick(1, "X..............."); p.Clap(0, "X...X.......X..."); p.Clap(1, "X..............."); p.Open(0, "..x...x...x...x."); p.Saws(0, "A", "X-.X-.X-..X-X-X-", 4600, 0.95); p.Saws(1, "E", "X-----------....", 4200, 0.9); p.Sub(0, "A", "r-.r-.r-..r-r-r-", 0.95); p.Sub(1, "E", "r-----------....", 0.9);
        p.Lead(0, "0:E5:3! 3:C#5:3 6:B4:2 8:C#5:4 12:E5:2 14:F#5:2", 0.9); p.Lead(1, "0:G#5:12!", 0.9); p.Pluck(0, "0:E5:3! 3:C#5:3 6:B4:2 8:C#5:4 12:E5:2 14:F#5:2", 0.95); p.Pluck(1, "0:G#5:8!", 0.95); p.Koto(0, "0:E5:3! 3:C#5:3 6:B4:2 8:C#5:4 12:E5:2 14:F#5:2", 0.9); p.Koto(1, "0:G#5:8!v", 0.9); p.Sing(0, "0:A4+C#5:8! 12:B4:3", 0.8); p.Sing(1, "0:B4+E5:10!", 0.8); p.Glass(1, "2:B5:2 4:E6:6", 0.7); PopIntroMix(p); return t;
    }

}

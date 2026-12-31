using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>
/// Remix Attacks and the small sounds of the remix systems (meter, stagger, combo effects, dice).
/// A scene has three parts, each levelled on its own: a build in the boss's key that ends by 1.6 s, a held breath, and the blow at exactly 2.10 s. The beat is chosen so that the blow falls on it:
/// six beats of 0.35 s (goat, rat), four of 0.525 s (hawk, peacock), three of 0.7 s (crow, panda). <c>special_hit</c> is the same blow from the same seed.
/// </summary>
public static partial class Sfx
{
    /// <summary>Seconds into a scene at which the blow lands, and how long the blow rings.</summary>
    const double Blow = 2.1, Ring = 1.3;
    static readonly string[] Voices = { "goat", "hawk", "crow", "dub", "rap", "punk", "owl", "pop", "mantis" };
    /// <summary>Everyone with a Remix Attack: the nine, and Funky himself (he has no showcase of a boss, so he is not among the voices).</summary>
    static readonly string[] Specials = Voices.Append("funky").ToArray();

    sealed partial class S
    {
        public S Clap(double t, double g) => Add(Syn.Clap(R, 1), t, g);
        public S Horns(double t, double dur, double g, params double[] midi) { foreach (double m in midi) Add(Ins.Brass(R, m, dur, 0.95, false, false), t, g / Math.Sqrt(midi.Length)); return this; }
        /// <summary>Everything so far fades out between two times and is silent after them.</summary>
        public S Fade(double from, double to) { for (int i = (int)(from * SR); i < X.Length; i++) { double u = Clamp((i / (double)SR - from) / (to - from), 0, 1); X[i] *= (float)(0.5 + 0.5 * Math.Cos(Math.PI * u)); } return this; }
        /// <summary>Scales everything so far until its loudest 50 ms have this level.</summary>
        public S Level(double db) { double g = Db(db - Loudest(X)); for (int i = 0; i < X.Length; i++) X[i] *= (float)g; return this; }
    }
    /// <summary>Loudest 50 ms in dB RMS.</summary>
    static double Loudest(float[] x)
    { double max = 0; int w = SR / 20; for (int i = 0; i < x.Length; i += w / 4) { double e = 0; for (int k = i; k < Math.Min(x.Length, i + w); k++) e += x[k] * x[k]; max = Math.Max(max, e / w); } return 10 * Math.Log10(max + 1e-12); }

    /// <summary>Loudest 0.4 s as the ear weighs it (K-weighted): what makes one blow seem bigger than another.</summary>
    static double Punch(float[] x)
    { double max = -99; int w = SR * 4 / 10; var y = new float[Math.Max(x.Length, w)]; x.CopyTo(y, 0); for (int i = 0; i + w <= y.Length; i += w / 8) max = Math.Max(max, Loudness(y[i..(i + w)])); return max; }

    /// <summary>Own seed range, so nothing here can change the older files.</summary>
    static void Remixes()
    {
        const double A1 = 33, D2 = 38, E2 = 40, F2 = 41, G2 = 43, A2 = 45, D3 = 50, E3 = 52, F3 = 53, G3 = 55, A3 = 57, Bb3 = 58, C4 = 60, D4 = 62, E4 = 64, F4 = 65, G4 = 67, Ab4 = 68, A4 = 69, Bb4 = 70, B4 = 71, C5 = 72, Cs5 = 73, D5 = 74, E5 = 76, F5 = 77, G5 = 79, A5 = 81;
        const double q = 0.35 / 4, h = 0.525 / 4, r = 0.7 / 4; // sixteenths of the three tempos

        // ---- what is played before the blow ----
        var build = new Action<S>[]
        {
            // the amps come up out of the floor and hum; he gallops on one string, the clavinet talks back, and the last chord leans upwards
            s =>
            {
                s.Tone(0, 41, 82, 0.7, 9, 0.35, 2, 0.05).Whoosh(0, 0.7, 120, 700, 0.8, 0.8, 0.8); for (int i = 0; i < 3; i++) s.Thump(i * 4 * q, 150, 55, 0.02, 0.05, 0.8).Metal(i * 4 * q, 420 + 60 * i, 0.05, 0.3);
                int[] at = { 0, 2, 3, 4, 6, 7, 8, 10, 11, 12, 14, 15 }; double[] n = { 40, 40, 40, 43, 40, 40, 45, 40, 40, 46, 45, 43 }; for (int i = 0; i < 12; i++) s.Chug(at[i] * q, n[i], 0.45 + 0.03 * i);
                double[] c = { E4, G4, A4, Bb4, B4, D5 }; int[] ct = { 5, 7, 9, 11, 13, 15 }; for (int i = 0; i < 6; i++) s.Clavi(ct[i] * q, c[i], 0.05, 0.5 + 0.06 * i); s.Clap(4 * q, 0.6).Clap(12 * q, 0.8).Pop(8 * q, E2, 0.12, 0.5);
                s.Guitar(16 * q, E3, 0.22, 0.6, 2).Clavi(16 * q, E5, 0.12, 0.8).Pop(16 * q, E2, 0.18, 0.7).Clap(16 * q, 0.8);
            },
            // the arpeggio of an endless grid, a car that goes by without looking, a popped bass in the driving seat
            s =>
            {
                double[] n = { A3, E4, A4, C5, G4, C5, E5, G5, A3 + 12, E5, A5 }; for (int i = 0; i < 11; i++) s.Pluck(i * h, n[i], 0.09, 0.45 + 0.02 * i, 1800 + 450 * i);
                s.Funk(0, A3, 0.2, 0.7).Funk(3 * h, A3, 0.08, 0.6).Funk(4 * h, C4, 0.12, 0.6).Funk(7 * h, D4, 0.08, 0.6).Funk(8 * h, E4, 0.16, 0.7).Funk(11 * h, G4, 0.12, 0.8); foreach (double m in new[] { A3, C4, E4 }) s.Add(Syn.Pad(s.R, m, 1.2, 0.8, 0.3, 2400, 0.2), 0, 0.3);
                s.Clap(4 * h, 0.7).Add(Syn.GatedSnare(s.R, 1), 4 * h, 0.4).Clap(12 * h - 0.02, 0.5).Whoosh(0.5, 1.05, 260, 1500, 0.8, 1.2, 0.55).Tone(0.5, 150, 96, 1.0, 9, 0.25, 1, 0.45);
            },
            // one bulb, a chair, a clean guitar picked with the thumb. The only build that gets quieter
            s =>
            {
                s.Creak(0, 0.3, 14, 34, 320, 0.25).Crack(0.05, 1500, 5000, 0.004, 0.4); double[] n = { D3, A3, D4, F4, C5 - 12, A3, E4, D4, 58 }; for (int i = 0; i < 9; i++) s.Add(Gru.Clean(s.R, n[i], 0.4, 0.75), i * r, 0.9 - 0.05 * i);
                s.Pop(0, D2, 0.3, 0.45, false).Pop(4 * r, 46 - 12, 0.3, 0.4, false).Ghost(3 * r - 0.03, D4, 0.6).Ghost(5 * r, A4, 0.5).Wah(6 * r, F4, 0.12, 0.35, true, 0.1).Clap(4 * r, 0.16).Room(0.3, 0.84);
            },
            // the riser everybody knows, clavinet climbing on top, claps twice as fast every time
            s =>
            {
                for (double t = 0, gap = 2 * h; t < 1.5; t += gap) { double u = t / 1.55; if (u > 0.33) gap = h; if (u > 0.62) gap = h / 2; if (u > 0.85) gap = h / 4; s.Hit(t, 0.25 + 0.45 * u, 0.9 + 0.7 * u, 0.03).Clap(t, 0.25 + 0.4 * u); }
                double[] n = { F4, Ab4, Bb4, C5, 75, F5 }; for (int i = 0; i < 6; i++) s.Clavi(i * 2 * h, n[i], 0.09, 0.6 + 0.06 * i).Wob(i * 2 * h, F2 + (i % 2) * 3, 0.13, 0.4, 0, i % 2 == 1); s.Pop(0, F2, 0.2, 0.6).Pop(4 * h, F2, 0.12, 0.6).Pop(7 * h, F3, 0.08, 0.5);
                s.Inhale(0, 1.56, 350, 5200, 0.8).Charge(0, 1.56, F3, F3 + 24, 400, 5000, 0.3, 1.6);
            },
            // boom, bap, boom-boom, bap: a record off the shelf, an upright bass, two rubs of the needle, and the band drops out
            s =>
            {
                s.Drum(0, 0.5).Snap(4 * r, 0.7).Drum(5.2 * r, 0.35).Drum(6 * r, 0.45).Snap(8 * r, 0.75); for (int i = 0; i < 9; i++) s.Add(Ins.Cymbal(s.R, 0.6, 0), i * r + (i % 2 == 1 ? 0.03 : 0), 0.22);
                s.Contra(0, G2, 0.28, 0.8).Contra(2.2 * r, G2, 0.12, 0.6).Contra(3 * r, Bb3 - 12, 0.14, 0.6).Contra(5.2 * r, F2, 0.12, 0.7).Contra(6 * r, D2, 0.3, 0.8); s.Stab(0, 0.42, 0.55, 'r', G3, Bb3, D4, F4).Stab(4 * r, 0.3, 0.5, 'p', G3, Bb3, D4, A4);
                s.Clavi(3 * r + 0.03, D4, 0.06, 0.5).Clavi(5 * r + 0.03, F4, 0.06, 0.5).Clavi(7 * r + 0.03, G4, 0.08, 0.6).Clap(4 * r, 0.4).Clap(8 * r, 0.4).Rub(6.5 * r, 0.45, D4, (0.08, 1.8), (0.08, -1.8), (0.09, 2.2));
            },
            // a bin on wheels down a steep street: the chords climb, the rattle gets faster, somebody waves hello
            s =>
            {
                double[] n = { A2, A2, D3, E3 }; for (int i = 0; i < 4; i++) s.Power(i * 4 * q, n[i], 0.26, 0.55, 0, 0.2).Beater(i * 4 * q, 0.8).Snr((i * 4 + 2) * q, 0.4 + 0.08 * i).Clavi((i * 4 + 2) * q, n[i] + 24, 0.05, 0.7).Clavi((i * 4 + 3) * q, n[i] + 28, 0.05, 0.6).Pop(i * 4 * q, n[i], 0.12, 0.5);
                s.Clap(6 * q, 0.5).Clap(14 * q, 0.6); double t = 0; for (int i = 0; t < 1.5; i++) { s.Tin(t, 230 + 14 * (i % 3), 0.18 + 0.2 * t, 0.03); t += 0.15 - 0.07 * t; }
                s.Whoosh(0, 1.56, 200, 1500, 0.8, 1, 0.92).Fizz(0, 1.5, 0.25).Power(16 * q, A3, 0.17, 0.6, 3, 0.2).Beater(16 * q, 0.9).Snr(16 * q, 0.6).Hey(16 * q, E4, 0.13, 0.55, 6);
            },
            // rain on a window, three slow bars of one string and a pen: he writes a line, thinks, writes the end of it
            s =>
            {
                s.Whoosh(0, 1.6, 2600, 2300, 0.6, 0.35, 0.4).Drops(0, 1.55, 34, 900, 2600, 0.3).Drops(0, 1.5, 7, 450, 800, 0.4); double[] n = { 66, 71, 73, 74 }; double[] at = { 0, 2 * r, 5 * r, 6 * r }; for (int i = 0; i < 4; i++) s.Str(at[i], n[i], 0.5, 0.9, 0.6);
                s.Str(0, 47, 0.7, 0.8, 0.55).Str(4 * r, 43, 0.7, 0.8, 0.55).Clavi(3 * r, 59, 0.05, 0.3).Clavi(7 * r, 62, 0.05, 0.35); for (int i = 0; i < 9; i++) if (i != 4 && i != 5) s.Whoosh(0.32 + 0.1 * i, 0.085, 2500 + 600 * (i % 2), 4300, 2.4, 0.4, 0.5); s.Crack(1.42, 2500, 9000, 0.004, 0.6).Nave(0.2, 1.2);
            },
            // five lamps, five beats, five costumes: a switch, a zip and one step of the hook each time; then the last button is closed
            s =>
            {
                double[] n = { 76, 73, 71, 73, 76 }; var k = new PopKit(6277); for (int i = 0; i < 5; i++) { double t = i * 0.3; s.Thump(t, 210, 80, 0.015, 0.04, 0.8).Metal(t, 560 + 50 * i, 0.05, 0.25).Clavi(t, n[i], 0.12, 0.8).Key(t, n[i], 0.14, 0.7).Pop(t, new[] { 45, 45, 40, 49, 47 }[i], 0.14, 0.6).Star(t, n[i] + 12, 0.3, 0.2).Whoosh(t + 0.1, 0.15, 900 + 150 * i, 3000 + 350 * i, 2, 0.6, 0.7).Add(k.Snap(1), t + 0.15, 0.5).Add(k.Kick(0.8), t, 0.6); }
                s.Glow(0, 1.45, 0.45, 1500, 57, 61, 64).Whoosh(0.2, 1.35, 300, 2600, 1, 0.8, 0.95).Crack(1.44, 1500, 7000, 0.004, 0.8);
            },
            // greatest hits: one beat from each of the eight, in the order in which most people meet them
            s =>
            {
                const double b = 0.2; s.Chug(0, E2, 0.8).Guitar(0, E3, 0.15, 0.5).Pluck(b, A4, 0.12, 0.7, 4500).Pluck(b, E5, 0.12, 0.5, 4500).Add(Syn.GatedSnare(s.R, 1), b, 0.3).Fuzz(2 * b, new[] { D3, A3 }, 0.16, 0.6, 30).Wob(3 * b, F2, 0.18, 0.9, 10).Stab(4 * b, 0.16, 0.7, 'p', G3, Bb3, D4, F4).Snap(4 * b, 0.6).Power(5 * b, A2, 0.16, 0.7, 0, 0.3).Hey(5 * b, E4, 0.12, 0.4, 5).Str(6 * b, B4, 0.18, 0.9).Str(6 * b, 47, 0.18, 0.7).Glow(7 * b, 0.14, 0.9, 4200, 57, 61, 64, 69).Star(7 * b, 88, 0.4, 0.1);
                for (int i = 0; i < 8; i++) s.Drum(i * b, i % 2 == 0 ? 0.6 : 0.3).Pop(i * b, new[] { 40, 45, 38, 41, 43, 45, 47, 45 }[i], 0.12, 0.5); for (int i = 1; i < 8; i += 2) s.Clap(i * b, 0.4); s.Whoosh(0, 1.52, 300, 2400, 1, 0.7, 0.96);
            },
            // a dance floor in 1976: wah and slap bass on the one, the hat flies, the clavinet answers, the horns climb to the ceiling
            s =>
            {
                for (int i = 0; i < 3; i++) s.Add(Ins.Kick(s.R, 1, false), i * 4 * h, 0.7).Add(Ins.Cymbal(s.R, 0.7, 1), (i * 4 + 2) * h, 0.25); for (int i = 0; i < 12; i++) s.Add(Ins.Cymbal(s.R, i % 4 == 2 ? 0.8 : 0.5, 0), i * h, 0.2); s.Clap(4 * h, 0.8);
                s.Pop(0, E2, 0.2, 1, false).Pop(2 * h, E3, 0.06, 0.7).Pop(3 * h, D3, 0.06, 0.6).Pop(4 * h, E2, 0.1, 0.8, false).Pop(6 * h, 43, 0.09, 0.8, false).Pop(7 * h, 44, 0.06, 0.7).Pop(8 * h, 45, 0.12, 0.9, false).Pop(10 * h, 46, 0.08, 0.8).Pop(11 * h, 47, 0.1, 0.9);
                foreach (int i in new[] { 0, 1, 3, 5, 6, 9 }) s.Wah(i * h, i % 3 == 0 ? E4 : G4, 0.07, 0.5, i % 2 == 0, 0.15); double[] n = { B4, D5, E5, G4 + 12 }; for (int i = 0; i < 4; i++) s.Clavi((3 + 2 * i + i / 2) * h, n[i], 0.06, 0.6); s.Whoosh(4 * h, 0.4, 900, 2600, 1.6, 0.6, 0.5);
                double[] c = { E4, G4, A4, Bb4 }; for (int i = 0; i < 4; i++) s.Horns((8 + i) * h, 0.08, 0.5 + 0.12 * i, c[i], c[i] - 5);
            },
        };
        // ---- the held breath: one small thing in a silent room ----
        var breath = new Action<S>[]
        {
            s => s.Buzz(0.02, 0.42, 55, 0.5, 0.15).Tone(0.05, Hz(E5), Hz(E5), 0.4, 9, 0.35, 0, 0.3, 0.004), // an amplifier waiting
            s => s.Whoosh(0, 0.42, 700, 380, 1, 0.9, 0.3).Tone(0, 92, 78, 0.42, 0.2, 0.5, 1, 0.03), // the car is already far away
            s => s.Tone(0, 100, 100, 0.42, 9, 0.2, 2, 0.04).Creak(0.1, 0.2, 18, 30, 340, 0.5).Whoosh(0.2, 0.22, 900, 1900, 1.6, 0.8, 0.8), // the bulb hums. He breathes in
            s => s.Tone(0.05, Hz(F2), Hz(F2), 0.3, 0.12, 0.3, 0, 0.03).Crack(0.36, 1200, 6000, 0.004, 1.2).Add(Ins.Block(1500, 1, 0.006), 0.36, 0.8), // one finger, one button
            s => s.Tone(0, 1250, 520, 0.43, 9, 0.4, 0, 0.04, 0.01).Whoosh(0, 0.43, 2400, 900, 1.6, 0.6, 0.4), // it falls for a very long time
            s => { s.Fizz(0, 0.42, 0.5).Tone(0.04, 1050, 1500, 0.07, 9, 0.35, 1, 0.01); for (int i = 0; i < 4; i++) s.Tin(0.05 + 0.1 * i, 240 + 20 * i, 0.3 - 0.05 * i, 0.02); }, // off he steps. It rolls on
            s => s.Drops(0, 0.4, 6, 900, 2200, 0.5).Whoosh(0.05, 0.36, 900, 1700, 1.4, 0.6, 0.85).Tone(0.02, Hz(66), Hz(66), 0.4, 0.3, 0.12, 0, 0.05), // he reads it again. The cover begins to turn
            s => s.Tone(0, 120, 120, 0.42, 9, 0.2, 1, 0.04).Tone(0.02, Hz(88), Hz(88), 0.4, 0.3, 0.12, 0, 0.05).Heel(0.3, 0.7, 0.9), // one lamp hums. He puts one foot down
            s => s.Shine(0.02, 0.25, Hz(90), 0.4, 0.05).Crack(0.2, 1500, 5000, 0.003, 0.4).Crack(0.33, 1500, 5000, 0.003, 0.3).Tone(0, 100, 100, 0.42, 9, 0.12, 1, 0.04), // a glint, and the needle in an empty groove
            s => s.Tone(0, 95, 95, 0.42, 9, 0.1, 1, 0.04).Snap(0.08, 1, 0.9, 0.05).Star(0.3, 88, 0.1, 0.1), // the motor of the mirror ball. One finger, one snap
        };
        // ---- the blow. Low body first, the boss's instrument second, Funky's signature on top; little above 6 kHz ----
        var blow = new Action<S>[]
        {
            // one note, on everything
            s => s.Thump(0, 250, 36, 0.055, 0.28, 1.2, 3).Crack(0, 200, 5000, 0.07, 0.8).Guitar(0, 28, 1.2, 0.6, 0, 30).Guitar(0.004, E2, 1.2, 0.7, 0, 28).Guitar(0.008, E3, 1.1, 0.35, 0, 22, false).Metal(0, 330, 0.35, 0.35).Whoosh(0.03, 1.2, 380, 1500, 0.6, 0.9, 0.2).Clavi(0, E4, 0.2, 0.9).Clavi(0, E5, 0.16, 0.6).Pop(0, E2, 0.35, 0.9).Horns(0, 0.28, 0.6, E3, E4).Clap(0, 0.7).Room(0.22, 0.83).Squash(1.9),
            // the line of light, and the chord behind it
            s => s.Thump(0, 250, 40, 0.05, 0.24, 1.2, 2.8).Zap(0, 4200, 110, 0.05, 0.7, 0.5, 5000).Chord(0, new[] { A1, A2, E3, A3, C4, E4, G4 }, 1.25, 1.9, 6000, 800, 0.55).Add(Syn.GatedSnare(s.R, 1), 0, 0.7).Add(Syn.DiveTom(s.R, 110, 1), 0, 0.6).Crack(0, 300, 5000, 0.04, 0.7).Crack(0, 2500, 9000, 0.05, 0.25).Funk(0, A3, 0.3, 1.2).Clavi(0, E5, 0.14, 0.6).Bell(0.02, A5, 0.5, 0.2, 0.4).Clap(0, 0.7).Clavi(3 * h, G4, 0.05, 0.3).Clavi(4 * h, A4, 0.1, 0.35).Room(0.2, 0.82).Squash(2.3),
            // every speaker screams
            s => s.Thump(0, 230, 38, 0.05, 0.26, 1.2, 2.8).Crack(0, 200, 4500, 0.08, 0.9).Fuzz(0, new[] { D2, A2, D3, F3, C4 }, 1.15, 1, 44, 0, 0.002, 3200, dec: 0.4).Fuzz(0.01, new[] { D3, A3, F4 }, 1.0, 0.45, 36, -1, 0.003, 2800, dec: 0.35).Voice(0, 0.75, 330, 250, 900, 700, 0.5, 0.5).Howl(0.05, D5, 0.9, 0.22, 0.12, 0.8, -3, 0.2, 0.2).Add(Gru.Snare(s.R, 1), 0, 0.8).Wah(0, D4, 0.35, 1, false).Pop(0, D2 + 12, 0.3, 0.6).Clap(0, 0.5).Room(0.26, 0.84).Squash(2),
            // the drop
            s => s.Boom(0, 1.1, 1.3, 30).Wob(0, F2, 1.15, 2.1, 1 / (2 * h), true, 3400, 0.5).Wob(0, 29, 1.15, 0.9, 1 / (2 * h), false, 3800, 0).Hit(0, 1, 0.75, 0.12).Clap(0, 0.8).Crack(0, 250, 5000, 0.05, 0.8).Pop(0, F3, 0.25, 0.8).Clavi(0, F4, 0.18, 0.9).Clavi(0, C5, 0.18, 0.6).Horns(0, 0.24, 1, F3, C4, Ab4).Hit(4 * h, 0.5, 0.9, 0.08).Clavi(3 * h, Ab4, 0.06, 0.4).Clavi(4 * h, F4, 0.1, 0.5).Room(0.12, 0.78).Squash(2.9),
            // a microphone meets the floor, in a very large hall; it whines about it
            s => s.Drum(0, 1.3).Boom(0, 0.9, 1.3, 24).Thump(0, 330, 60, 0.03, 0.16, 1, 3).Crack(0, 300, 5000, 0.05, 0.9).Snap(0, 0.9, 1, 0.2).Metal(0, 640, 0.12, 0.4).Stab(0, 0.6, 1.3, 'a', G3, D4, F4, Bb4).Horns(0, 0.5, 0.6, G2, G3, D4).Clavi(0, G4, 0.2, 0.8).Pop(0, G2, 0.35, 0.8).Clap(0, 0.7).Squeal(0.3, D5 + 12, 0.45, 0.07, -2).Thump(0.42, 210, 80, 0.02, 0.05, 0.4).Metal(0.42, 900, 0.05, 0.2).Thump(0.6, 210, 90, 0.02, 0.04, 0.22).Room(0.24, 0.85).Squash(2.2),
            // the bin arrives
            s => s.Bang(0, 1, 0.07, 100).Boom(0, 0.8, 1.1, 24).Thump(0, 190, 38, 0.06, 0.24, 1.1, 3).Power(0, A2, 1.1, 0.9, 0, 0.45).Power(0.004, A1, 1.1, 0.5, 0, 0.45).Beater(0, 1.1).Snr(0, 0.8).Tin(0, 175, 0.8, 0.22).Hey(0.01, A3, 0.4, 0.45, 8, 1).Clavi(0, A4, 0.18, 0.9).Clavi(0, Cs5, 0.18, 0.6).Pop(0, A2, 0.3, 0.8).Clap(0, 0.6).Junk(0.1, 0.95, 16, 0.55).Room(0.16, 0.8).Squash(1.9),
            // the book closes, and a thousand feathers leave the page
            s =>
            {
                s.Thump(0, 240, 38, 0.055, 0.26, 1, 3).Crack(0, 200, 5000, 0.07, 1).Boom(0, 0.8, 0.5, 22).Heavy(0, 35, 1.1, 0.8).Heavy(0.004, 47, 1.1, 0.8).Str(0, 78, 0.8, 0.5, 1).Toll(0, 47, 1.2, 0.4).Clavi(0, 71, 0.18, 0.9).Clavi(0, 78, 0.18, 0.6).Pop(0, 47, 0.3, 0.8).Clap(0, 0.5); foreach (double m in new[] { 59.0, 62, 66 }) s.Sung(0, m, 0.7, 0.3, 1, 0.02);
                for (int i = 0; i < 26; i++) s.Whoosh(0.04 + 0.03 * i, 0.12, 900 + 90 * (i * 7 % 13), 2600, 1.2, 0.5, 0.35); s.Nave(0.22).Squash(4.2);
            },
            // every lamp there is, the chord the whole evening has been about, and Funky in the middle of it
            s =>
            {
                var k = new PopKit(6177); s.Thump(0, 240, 38, 0.055, 0.26, 1.1, 3).Boom(0, 0.8, 0.8, 22).Crack(0, 220, 5500, 0.07, 1).Add(k.Clap(1), 0, 0.9).Glow(0, 0.95, 1.7, 4600, 33, 45, 52, 57, 61, 64, 71, 76).Aah(0, 69, 0.6, 0.4).Aah(0, 64, 0.6, 0.4).Horns(0, 0.26, 0.5, 57, 64, 69).Clavi(0, 64, 0.18, 0.9).Clavi(0, 76, 0.16, 0.6).Pop(0, 45, 0.3, 0.8).Leg(0, 0.6, 0.7).Whoosh(0.02, 1.1, 3600, 500, 0.7, 0.9, 0.06).Glitter(0.05, 0.8, 18, 0.4).Room(0.18, 0.8).Squash(2.4);
            },
            // all eight at once, and this time they mean it
            s => s.Thump(0, 250, 38, 0.055, 0.27, 1.2, 3).Boom(0, 0.8, 0.8, 24).Crack(0, 220, 5000, 0.07, 1).Claw(0, 0.8, 0.8).Guitar(0, 35, 1.1, 0.6, 0, 28).Fuzz(0, new[] { 47.0, 54, 59 }, 1.0, 0.4, 36, 0, 0.002, 2800, dec: 0.35).Wob(0, 35, 1.0, 0.8, 4, true, 3000, 0.4).Glow(0, 0.8, 0.8, 4200, 47, 54, 59, 62, 66).Snr(0, 0.5).Horns(0, 0.4, 0.9, 59, 62, 66).Str(0, 71, 0.8, 0.5, 1).Clavi(0, 71, 0.18, 0.9).Clavi(0, 78, 0.16, 0.6).Pop(0, 47, 0.3, 0.8).Clap(0, 0.7).Room(0.2, 0.82).Squash(2.3),
            // the whole band on the one
            s => s.Thump(0, 250, 38, 0.055, 0.27, 1.2, 3).Crack(0, 220, 5000, 0.06, 0.9).Add(Ins.Kick(s.R, 1, false), 0, 1).Tone(0, 62, 41.2, 0.9, 0.35, 0.8, 1).Slapped(0, E2, 0.7, 1.4).Pop(0, E3, 0.3, 0.9).Horns(0, 0.42, 1.3, E3, G3 + 1, D4, G4, B4).Wah(0, E4, 0.4, 0.9, true, 0.3).Clavi(0, E5, 0.2, 0.9).Clavi(0, B4, 0.2, 0.7).Clap(0, 0.9).Snr(0, 0.5).Whoosh(0.02, 0.9, 3600, 600, 0.7, 0.8, 0.06).Glitter(0.05, 0.8, 16, 0.35).Horns(4 * h, 0.1, 0.5, E4, G4, B4).Slapped(3 * h, 38, 0.1, 0.5).Slapped(4 * h, E2, 0.25, 0.6).Room(0.18, 0.8).Squash(4.2),
        };
        double[] db = { -5.8, -4.6, -5, -4.6, -4.8, -5, -5, -5, -5, -5 };
        for (int k = 0; k < Specials.Length; k++)
        {
            int v = k; S Part(double len, int seed, Action<S> f) { var s = new S(len, seed); f(s); return s; }
            float[] Hit() => Part(Ring, 6100 + v, blow[v]).Fade(0.75, Ring - 0.01).Level(0).X;
            // the breath ends 25 ms early: the silence makes the blow bigger, and nothing blurs its first sample
            D($"sfx.remix.{Specials[v]}.special", 1, db[v], _ => Part(Blow + Ring, 1, s => s.Add(Part(1.66, 6200 + v, build[v]).Fade(1.5, 1.62).Level(-8).X).Add(Part(0.475, 6300 + v, breath[v]).Fade(0.4, 0.47).Level(-25).X, 1.6).Add(Hit(), Blow)));
            D($"sfx.remix.{Specials[v]}.special_hit", 1, db[v], _ => Part(Ring, 1, s => s.Add(Hit())));
        }

        // ---- the meter, the balance, the combo ----
        int seed = 6400;
        void Def(string id, double level, double len, Action<S> f) { int n = seed++; D(id, 1, level, _ => { var x = new S(len, n * 31); f(x); return x; }); }
        // three steps up the clavinet, the whole horn section agrees, and the air around him bursts
        Def("sfx.player.remix_ready", -12, 0.75, s => { double[] n = { B4, D5, E5 }; for (int i = 0; i < 3; i++) s.Clavi(i * 0.065, n[i], 0.045, 0.7 + 0.1 * i); s.Horns(0.2, 0.24, 1, E3, G4 + 1, D5, G5 - 1).Clavi(0.2, E5, 0.2, 0.7).Pop(0.2, E2, 0.3, 0.8).Pop(0.2, E3, 0.16, 0.4).Clap(0.2, 0.6).Whoosh(0, 0.2, 700, 3800, 1.3, 0.4, 0.9).Thump(0.2, 230, 62, 0.025, 0.07, 0.9, 2.2).Crack(0.2, 500, 5000, 0.012, 0.5).Whoosh(0.2, 0.32, 4200, 700, 0.9, 0.9, 0.08).Star(0.2, 83, 0.3, 0.2).Room(0.14, 0.72).Fade(0.42, 0.74); });
        // a damped string: not yet
        Def("sfx.player.remix_denied", -23, 0.15, s => s.Ghost(0, E4, 0.9).Ghost(0.055, B4 - 12, 0.9).Thump(0.055, 170, 95, 0.012, 0.02, 0.45).Fade(0.09, 0.148));
        // whoa-oa-oa on a bent saw, slower and wider, and down he sits
        Def("sfx.player.staggered", -12, 0.8, s =>
        {
            double p = 0, w = 0; s.Gen(0, 0.52, x => { double u = x / 0.52; w += (13 - 7 * u) / SR; p += Tau * 560 * Math.Pow(0.5, u * u) * (1 + (0.06 + 0.12 * u) * Math.Sin(Tau * w)) / SR; return Math.Tanh(1.6 * Math.Sin(p) + 0.4 * Math.Sin(2 * p)) * 0.5 * Math.Min(1, x / 0.012) * (0.75 + 0.25 * Math.Cos(Tau * w)); });
            s.Voice(0.03, 0.42, 420, 270, 800, 520, 0.4, 0.2, 0.09).Clavi(0, A4, 0.05, 0.4).Thump(0.53, 210, 58, 0.025, 0.065, 1.3, 2.4).Crack(0.53, 300, 2600, 0.025, 0.7).Pop(0.53, A1 + 12, 0.12, 0.5).Fade(0.62, 0.79);
        });
        // heard ten times in two seconds, so: no pitch to get sick of, no top end, gone at once
        Def("sfx.player.volume", -26, 0.06, s => s.Add(Ins.Block(1180, 0.6, 0.006)).Ghost(0, E4, 0.35).Fade(0.03, 0.058));
        // the needle jumps back a groove, and the first note is there again
        Def("sfx.player.refrain", -14.5, 0.35, s => s.Crack(0, 900, 5500, 0.005, 0.7).Rub(0.008, 0.8, D4, (0.07, 2.2), (0.09, -2.8)).Thump(0.18, 200, 90, 0.01, 0.02, 0.5).Crack(0.18, 1000, 5000, 0.005, 0.6).Clavi(0.195, D5, 0.09, 0.9).Pop(0.195, D3, 0.09, 0.5).Fade(0.26, 0.345));
        // two notes that should never have met, and a third that makes it worse
        Def("sfx.player.discord", -14, 0.3, s => s.Clavi(0, E4, 0.16, 0.8).Clavi(0, F4, 0.16, 0.8).Clavi(0.004, Bb4, 0.14, 0.7).Fuzz(0, new[] { E3, F3, Bb3 }, 0.18, 0.4, 30, -0.4, 0.002, 2600).Metal(0, 740, 0.05, 0.25, 0.93).Thump(0, 190, 90, 0.012, 0.025, 0.4).Fade(0.16, 0.295));
        Def("sfx.player.tech_ready", -28, 0.12, s => s.Add(Ins.Block(880, 0.6, 0.009)).Tone(0.012, Hz(E5), Hz(E5), 0.1, 0.03, 0.4, 0, 0.004).Fade(0.06, 0.118));
        // six shakes in two hands, then across the table
        Def("sfx.ui.dice", -17, 0.6, s =>
        {
            void Die(double t, double g, double f) => s.Add(Ins.Block(f * (0.92 + 0.16 * s.R.NextDouble()), 1, 0.005), t, g).Crack(t, 1500, 6000, 0.003, g * 0.6).Thump(t, 300, 170, 0.008, 0.012, g * 0.3);
            for (int i = 0; i < 6; i++) { Die(i * 0.05, i % 2 == 0 ? 0.5 : 0.35, 1500); Die(i * 0.05 + 0.017, 0.3, 1900); } s.Whoosh(0.27, 0.12, 700, 2600, 1.2, 0.35, 0.6);
            double[] at = { 0.375, 0.395, 0.445, 0.475, 0.505, 0.53 }, g = { 1, 0.85, 0.6, 0.45, 0.3, 0.2 }; for (int i = 0; i < 6; i++) Die(at[i], g[i], i % 2 == 0 ? 1050 : 1300); s.Fade(0.54, 0.595);
        });
    }

    /// <summary>
    /// Self test of this file: the blow must start at 2.10 s after a quiet breath and at 0 in the short file, be louder than its build, stay under the ceiling and end in silence.
    /// Onset = first 1 ms block within 12 dB of the loudest 1 ms block of the blow's first 60 ms.
    /// </summary>
    public static int CheckRemixes()
    {
        int bad = 0; double grenade = Punch(Render(All.First(d => d.Name == "sfx.punk.grenade"))[0]); Console.WriteLine($"loudest blow of the game, the grenade: punch {grenade:F1}\nsound                              sec   peak  loud50   build  breath   onset     end   punch");
        foreach (var d in All.Where(d => d.Name.Contains(".special") || RemixSmall.Contains(d.Name)))
        {
            var x = Render(d)[0]; double Rms(double a, double b) { int i = (int)(a * SR), n = Math.Min(x.Length, (int)(b * SR)); double e = 0; for (int k = i; k < n; k++) e += x[k] * x[k]; return 10 * Math.Log10(e / Math.Max(1, n - i) + 1e-12); }
            double peak = ToDb(x.Max(v => Math.Abs(v))), len = x.Length / (double)SR, end = Rms(len - 0.02, len), top = Loudest(x); bool scene = d.Name.EndsWith(".special"), hit = d.Name.EndsWith(".special_hit"); string more = ""; bool fail = peak > -1.499 || end > top - 30 || Math.Abs(x[^1]) > 0.001;
            if (scene || hit)
            {
                double from = scene ? Blow : 0, max = -99; for (int i = 0; i < 60; i++) max = Math.Max(max, Rms(from + i * 0.001, from + (i + 1) * 0.001)); double on = Math.Max(0, from - 0.4); while (Rms(on, on + 0.001) < max - 12) on += 0.001;
                double b = scene ? Loudest(x[..(int)(1.6 * SR)]) : 0, held = scene ? Loudest(x[(int)(1.62 * SR)..(int)(2.09 * SR)]) : 0; more = $"{(scene ? $"{b,8:F1}{held,8:F1}" : new string(' ', 16))}{on,8:F3}";
                fail |= Math.Abs(on - from) > 0.004 || (scene && (b > top - 4 || held > top - 18)); double p = Punch(x); fail |= p > grenade - 0.3 || p < grenade - 2; // biggest blow after the grenade
            }
            if (fail) bad++; Console.WriteLine($"{d.Name,-32}{len,6:F2}{peak,7:F2}{top,8:F1}{(more == "" ? new string(' ', 24) : more)}{end,8:F1}{Punch(x),8:F1}{(fail ? "  FAIL" : "")}");
        }
        return bad;
    }
    static readonly string[] RemixSmall = { "sfx.player.remix_ready", "sfx.player.remix_denied", "sfx.player.staggered", "sfx.player.volume", "sfx.player.refrain", "sfx.player.discord", "sfx.player.tech_ready", "sfx.ui.dice" };
}

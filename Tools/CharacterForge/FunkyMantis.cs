using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// What Funky learned from Mainstream Mantis: Docs/Production/22-mainstream-mantis.md. Praying mantis gone wild: he stands like a leaf, and then it is over before anybody saw it.
/// Frame k of n starts at k / fps, and the counts put that on the hits. No clip has more than 42 frames: a strip must stay under 8192 pixels.
/// The game moves him, so everything happens around his feet. The long cuts come from VfxForge; here are only trails, glints and gold leaf.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba MxG = Rgba.Hex("FFC83D"), MxL = Rgba.Hex("FFF1A8"), MxM = Rgba.Hex("F0227A"), MxD = Rgba.Hex("8E1E4A"), MxN = Rgba.Hex("7BC950"), MxK = Rgba.Hex("2F7A3A");
    public static readonly string[] MantisNames = { "remix_sign_here", "remix_fine_print", "remix_leaf_sway", "remix_swarm", "remix_final_cut", "stand_still", "stand_still_strike" };
    static IEnumerable<(string Name, int Fps, FunkyPose[] Poses)> MantisPoses()
    {
        yield return (MantisNames[0], 50, SignHere()); yield return (MantisNames[1], 44, FinePrint()); yield return (MantisNames[2], 50, LeafSway()); yield return (MantisNames[3], 43, Swarm());
        yield return (MantisNames[4], 38, FinalCut()); yield return (MantisNames[5], 40, StandStill()); yield return (MantisNames[6], 40, StillStrike());
    }
    public static IEnumerable<Clip> Mantis(FunkyLook look) => MantisPoses().Select(c => Render(look, c.Name, c.Fps, false, c.Poses));
    static readonly Dictionary<string, int[]> Signed = new() { [MantisNames[0]] = new[] { 8 }, [MantisNames[1]] = new[] { 11, 13, 15 }, [MantisNames[2]] = new[] { 23 }, [MantisNames[3]] = new[] { 5, 8, 11, 14, 17, 20, 23, 26, 29, 32, 35 }, [MantisNames[4]] = new[] { 27, 29, 31 }, [MantisNames[5]] = Array.Empty<int>(), [MantisNames[6]] = new[] { 4 } };
    public static void MarkSigned() { foreach (var t in Signed) Contacts[t.Key] = t.Value; }
    /// <summary>For the report: every hit in units from the point between his feet.</summary>
    public static IEnumerable<string> SignedSpots()
    {
        string U(Pt q) => $"({(q.X - CX) / 32:0.00}, {(G - q.Y) / 32:0.00})";
        foreach (var c in MantisPoses()) { yield return $"{c.Name}: {c.Poses.Length} frames, {c.Fps} fps, {(double)c.Poses.Length / c.Fps:0.000} s"; if (Signed.TryGetValue(c.Name, out var hits)) foreach (int k in hits) { var s = FunkyRig.Limbs(c.Poses[k]); yield return $"   hit frame {k} = {(double)k / c.Fps:0.000} s = {100.0 * k / c.Poses.Length:0.0} %: tip {U(s.Tip)} near foot {U(s.Near)} far foot {U(s.Far)} tail {U(s.Tail)}"; } }
    }

    // ---- light ----
    /// <summary>The way a point came over the last frames: white at the head, then gold, then magenta, thin at the end.</summary>
    static void Swish(Fig g, FunkyPose[] all, int i, int back, Func<(Pt Tip, Pt Near, Pt Far, Pt Tail), Pt> what, double w = 2.4, bool behind = true)
    {
        var p = new List<Pt>(); for (int k = Math.Max(0, i - back); k <= i; k++) { Pt t = what(FunkyRig.Limbs(all[k])); p.Add(all[i].Flip ? t with { X = FunkyRig.Width - t.X } : t); }
        if (p.Count < 2) return; var c = Curve(p, 16);
        for (int s = 0; s + 1 < c.Count; s++) { double t = (double)s / c.Count; Pt u = c[s + 1] - c[s]; double long1 = Math.Max(.01, u.Length); u *= 1 / long1; Pt n = new(-u.Y, u.X); for (double q = 0; q < 1; q += Math.Min(.25, .4 / long1)) for (double o = -w * t; o <= w * t; o += .4) { double e = Math.Abs(o) / Math.Max(.1, w * t); Dab(g, Mix(c[s], c[s + 1], q) + n * o, t > .7 && e < .5 ? White : t > .45 && e < .7 ? MxL : t > .25 ? MxG : MxM); } }
    }
    /// <summary>A leaf of three to seven pixels, gold or green, turning as it falls.</summary>
    static void Leaf(Fig g, Pt c, double deg, double len, bool gold)
    {
        Pt u = Dir(deg), n = new(-u.Y, u.X); for (double s = -len; s <= len; s += .5) { double w = (1 - s * s / (len * len)) * len * .45; for (double o = -w; o <= w; o += .5) Dab(g, c + u * s + n * o, Math.Abs(o) < .4 ? (gold ? White : MxL) : o < 0 ? (gold ? MxG : MxN) : gold ? Rgba.Hex("B8862B") : MxK); }
    }
    static void Leaves(Fig g, Pt c, double rx, double ry, double t, int n, int seed)
    {
        var r = new Random(seed * 7919 + 11); for (int i = 0; i < n; i++) { double a = r.NextDouble() * 360, far = .4 + .6 * r.NextDouble(), d = far * (1 - (1 - t) * (1 - t)), wob = r.NextDouble() * 6; if (t > .55 + .45 * r.NextDouble()) continue; Pt q = c + new Pt(Math.Cos(a * Math.PI / 180) * rx * d + Math.Sin(t * 9 + wob) * 3, Math.Sin(a * Math.PI / 180) * ry * d + t * t * 16); if (q.X < 8 || q.X > g.W - 8 || q.Y < 8 || q.Y > G - 4) continue; Leaf(g, q, a + t * 300 * (i % 2 * 2 - 1), 2.4 + i % 3, i % 3 != 0); }
    }
    static Pt Low(Pt q) => q with { Y = Math.Min(q.Y, G - 10) };
    /// <summary>One short light on the glasses: his warning, borrowed.</summary>
    static void Eye(Fig g, FunkyRig r, int s) => g.Glint(r.OnHead(6, -8), s, White, MxG);

    /// <summary>The forelegs of a mantis, as far as a monkey has them: both hands under the chin, wrists bent, the sword folded back along the arm.</summary>
    static readonly FunkyPose Pray = Ready.With(p => { p.HipX = -3; p.HipY = -26; p.Lean = 4; Feet(p, -13, 0, 0, 11, 0, 0); p.HNX = 13; p.HNY = -3; p.EN = 1; p.Sword = 76; p.SwordFront = true; p.HFX = 15; p.HFY = -7; p.EF = 1; p.PalmF = true; p.Palmed = 100; p.HeadRot = -4; p.Hat = 2; p.Tail = 172; p.Bend = 70; p.Curl = 120; p.Face = FunkyFace.Sly; });

    // 21 frames over 0.42 s (20 ms each); the arm is out at 0.16 s = frame 8.
    // Seven frames of nothing at all. Then the whole arm. Then he signs for it, in the air, with the point of the sword.
    static FunkyPose[] SignHere()
    {
        var still = Pray.With(p => { p.HipX = -5; p.Lean = 0; });
        var arm = Rdy(p => { p.HipX = 5; p.HipY = -21; p.Lean = 42; Feet(p, -23, 0, 26, 18, 0, 0); p.HNX = 25; p.HNY = -4; p.EN = 1; p.Sword = 2; p.HFX = -17; p.HFY = -9; p.EF = 1; p.PalmF = true; p.Palmed = -70; p.HeadRot = -26; p.Hat = -4; p.HatY = 2; p.Drag = 11; p.Lift = 4; p.Saya = 14; p.Tail = 186; p.Bend = -8; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        FunkyPose Pen(double x, double y, double a) => arm.With(p => { p.HipX = 2; p.HipY = -23; p.Lean = 26; p.HNX = 21 + x; p.HNY = -3 + y; p.Sword = a; p.Drag = 3; p.HatY = 0; p.HeadRot = -10; p.Curl = 90; p.Bend = 30; p.Face = FunkyFace.Smirk; });
        var a = Play(21, (0, Ready), (2, still), (6, still), (7, still), (8, arm), (10, arm.With(p => { p.HipX = 6; p.HNY = -3; p.Drag = 6; })), (11, Pen(0, -2, -14)), (12, Pen(-1, 2, 10)), (13, Pen(1, -3, -20)), (14, Pen(0, 2, 12)), (16, Pen(3, -1, -4)), (18, Pen(0, 4, -30)), (20, Ready));
        a[1] = still.With(p => { p.HatY = 1; p.Drag = 2; }); a[7] = still.With(p => { p.HipX = -7; p.Lean = -4; });
        Dress(a, 4, 6, null, (g, r, i) => Eye(g, r, i == 5 ? 5 : 3));
        Dress(a, 8, 10, null, (g, r, i) => { for (int k = -1; k < 2; k++) for (double x = 0; x < (i == 8 ? 62 : 40 - (i - 9) * 20) - Math.Abs(k) * 14; x++) Dab(g, r.Tip + new Pt(-x - 3, k * 2 + (k == 0 ? 0 : k)), k == 0 ? (x < 26 ? White : MxL) : x < 14 ? MxG : MxM); g.Glint(Low(r.Tip), i == 8 ? 8 : 5 - (i - 9), White, MxG); });
        // the signature: a loop, a loop, and a line under it
        var ink = Curve(new Pt[] { new(150, 92), new(155, 80), new(160, 91), new(153, 96), new(163, 82), new(167, 93), new(161, 97), new(172, 87), new(175, 94), new(183, 90) }, 6); var under = Curve(new Pt[] { new(148, 104), new(165, 101), new(184, 104) }, 8);
        Dress(a, 11, 19, null, (g, r, i) => { int n = Math.Min(ink.Count, (i - 10) * ink.Count / 5); for (int k = 0; k + 1 < n; k++) if (i < 18 || (k + i) % 3 != 0) foreach (double q in new[] { 0, .5 }) { Dab(g, Mix(ink[k], ink[k + 1], q), i > 17 ? MxM : k > n - 5 ? White : MxG); if (i < 17) Dab(g, Mix(ink[k], ink[k + 1], q) + new Pt(0, 1), MxG); } if (i > 14) for (int k = 0; k + 1 < (i == 15 ? under.Count / 2 : under.Count); k++) if (i < 18 || k % 3 != i % 3) foreach (double q in new[] { 0, .5 }) Dab(g, Mix(under[k], under[k + 1], q), MxM); });
        return a;
    }

    // 28 frames over 0.636 s (22.7 ms each); the three cuts at 0.250, 0.295 and 0.341 s = frames 11, 13 and 15.
    // He reads it. Finger along the line, nose on the paper, glasses up. Nobody reads the small print; he cuts it out.
    static FunkyPose[] FinePrint()
    {
        FunkyPose Read(double x, double head) => Pray.With(p => { p.HipX = -2; p.HipY = -25; p.Lean = 22; Feet(p, -12, 0, 0, 10, 0, 0); p.HNX = -11; p.HNY = 14; p.Sword = 172; p.SwordFront = false; p.HFX = 14 + x; p.HFY = 3; p.EF = -1; p.PalmF = false; p.HeadRot = head; p.HeadX = 2; p.Hat = 4; p.Face = FunkyFace.Sly; p.Bend = 80; p.Curl = 170; });
        var one = Rdy(p => { p.HipX = 1; p.HipY = -24; p.Lean = 20; Feet(p, -16, 0, 12, 14, 0, 0); p.HNX = 21; p.HNY = -13; p.EN = 1; p.Sword = -48; p.HFX = -13; p.HFY = 8; p.HeadRot = -8; p.HatY = 2; p.Drag = 6; p.Lift = 4; p.Tail = 190; p.Bend = 10; p.Face = FunkyFace.Fierce; });
        var two = one.With(p => { p.HipX = 3; p.HipY = -20; p.Lean = 34; p.HNX = 20; p.HNY = 15; p.Sword = 34; p.HeadRot = -20; p.HatY = 4; p.Lift = 7; p.HFX = -18; p.HFY = -4; p.Tail = 214; });
        var three = one.With(p => { p.HipX = 5; p.HipY = -28; p.Lean = 12; Feet(p, -15, 2, 34, 15, 0, 0); p.HNX = 25; p.HNY = -4; p.Sword = -8; p.HFX = -19; p.HFY = -8; p.EF = 1; p.PalmF = true; p.Palmed = -60; p.HeadRot = 0; p.HatY = 1; p.Drag = 9; p.Tail = 176; p.Bend = -20; });
        var tidy = Rdy(p => { p.HipX = -2; p.HipY = -28; p.Lean = -8; Feet(p, -11, 0, 0, 10, 0, 0); p.HNX = -13; p.HNY = 15; p.Sword = 158; p.SwordFront = false; p.HFX = 9; p.HFY = -14; p.EF = -1; p.HeadRot = 4; p.Hat = -4; p.Tail = 176; p.Bend = 60; p.Curl = 130; p.Face = FunkyFace.Smirk; });
        var a = Play(28, (0, Ready), (2, Read(-3, 6)), (4, Read(1, 9)), (6, Read(5, 13)), (8, Read(6, 13)), (9, Read(6, 4)), (10, one.With(p => { p.HNX = -4; p.HNY = -18; p.Sword = -130; p.SwordFront = false; p.HipX = -4; })), (11, one), (13, two), (15, three), (18, three.With(p => { p.HipX = 6; p.Drag = 3; p.Curl = 90; })), (21, tidy), (24, tidy.With(p => { p.HeadRot = -4; p.Hat = 2; })), (27, Ready));
        a[12] = two.With(p => { p.HNX = 25; p.HNY = 2; p.Sword = -6; p.HipY = -22; p.Lean = 28; }); a[14] = Yaw(three.With(p => { p.HNX = 8; p.HNY = 8; p.Sword = 60; }), 40);
        // the line he is reading, four pixels high
        Dress(a, 2, 9, null, (g, r, i) => { int n = 6 + (i - 2) * 6; for (int k = 0; k < 2; k++) for (int x = 0; x < Math.Min(38, n); x++) if ((x * 7 + k * 5) % 11 > 2) Dab(g, At(24 + x, 40 - k * 4), i == 9 ? MxM : k == 0 ? MxL : MxG); if (i is 7 or 8) Eye(g, r, i == 8 ? 5 : 3); });
        foreach (int k in new[] { 11, 13, 15 }) Dress(a, k, k + 1, null, (g, r, i) => { Swish(g, a, k, k == 15 ? 1 : 2, BladeEnd, i == k ? 3 : 1.6); if (i == k) g.Glint(Low(r.Tip), 6, White, MxG); });
        Dress(a, 20, 23, null, (g, r, i) => { if (i is 21 or 22) Eye(g, r, i == 21 ? 4 : 2); });
        return a;
    }

    // 36 frames over 0.72 s (20 ms each); he comes out of the sway at 0.46 s = frame 23.
    // A leaf on a branch: left, right, left, always a little late in the hat. The fourth time he does not come back; he is low, behind his own shadow, and cuts upwards.
    static FunkyPose[] LeafSway()
    {
        FunkyPose Leafy(double s) => Pray.With(p =>
        {   // s from -1 (back) to 1 (forward); one foot only
            p.HipX = s * 8; p.HipY = -29 + Math.Abs(s) * 2; p.Lean = s * 24 + 2; p.FX = 0; p.FY = 0; p.FR = 0; p.NX = -4 + s * 3; p.NY = -13; p.NR = 40; p.KneeN = -1; p.HNX = 12 - s * 2; p.HNY = -4 + s * 3; p.HFX = 15 - s * 3; p.HFY = -8 + s * 2; p.HeadRot = -s * 22; p.Hat = -s * 9; p.HatY = Math.Abs(s) < .4 ? 1 : 0; p.Drag = s * 7; p.Lift = 2; p.Tail = 172 - s * 16; p.Bend = 50 + s * 40; p.Curl = 100 + s * 60;
        });
        var gone = Rdy(p => { p.HipX = -7; p.HipY = -12; p.Lean = 50; Feet(p, -22, 0, 30, 6, 0, 0); p.HNX = -14; p.HNY = 9; p.EN = 1; p.Sword = 164; p.SwordFront = false; p.HFX = 14; p.HFY = 12; p.HeadRot = -34; p.Hat = 2; p.HatY = 5; p.Drag = 2; p.Lift = 9; p.Tail = 200; p.Bend = 10; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        var rise = Rdy(p => { p.HipX = 5; p.HipY = -36; p.Lean = -12; p.NX = -4; p.NY = -6; p.NR = 74; p.FX = 13; p.FY = -21; p.FR = 14; p.HNX = 14; p.HNY = -22; p.EN = 1; p.Sword = -66; p.HFX = -18; p.HFY = 10; p.EF = 1; p.PalmF = true; p.Palmed = -40; p.HeadRot = -14; p.Hat = -8; p.HatY = 3; p.Drag = 5; p.Lift = -7; p.Tail = 246; p.Bend = -20; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        var down = Leafy(.3).With(p => { p.HipY = -27; p.NY = -8; p.HNX = 13; p.HNY = 8; p.Sword = 60; p.Lift = 6; p.HatY = 4; p.Face = FunkyFace.Smirk; });
        var a = Play(36, (0, Ready), (3, Leafy(-.8)), (8, Leafy(.9)), (13, Leafy(-1)), (18, Leafy(1.15)), (20, gone), (22, gone.With(p => { p.HipX = -4; p.HNX = -4; p.HNY = 18; p.Sword = 120; })), (23, rise), (26, rise.With(p => { p.HipY = -39; p.NY = -10; p.HNX = 8; p.Sword = -84; p.HatY = 7; })), (30, down), (32, down.With(p => { p.HatY = 0; p.Hat = 6; p.Lift = 0; })), (35, Ready));
        a[19] = Yaw(gone.With(p => p.HipY = -20), 70);
        Dress(a, 2, 18, null, (g, r, i) => { for (int k = 0; k < 4; k++) { double t = ((i * 1.0 / 17) + k * .27) % 1; Leaf(g, At(-26 + k * 17 + Math.Sin(t * 8 + k) * 9, 96 - t * 84), Math.Sin(t * 8 + k) * 40 + 20, 3 + k % 2, k % 2 == 0); } });
        Dress(a, 18, 22, (g, r, i) => Leaves(g, At(8, 40), 30, 34, (i - 17) / 6.0, 12, 5), (g, r, i) => { if (i == 21) Eye(g, r, 5); });
        Dress(a, 23, 26, null, (g, r, i) => { Swish(g, a, 23, 1, BladeEnd, 3.4 - (i - 23)); if (i < 25) g.Glint(Low(r.Tip), i == 23 ? 8 : 4, White, MxG); Leaves(g, At(20, 50), 46, 44, .25 + (i - 23) * .14, 14, 8); });
        return a;
    }

    /// <summary>Four wings of gold light, as on the true form of the old owner: only veins and a rim, so that he stays readable in front of them.</summary>
    static void Wings(Fig g, FunkyRig r, double open, int i)
    {
        Pt root = r.OnBody(-5, -13); foreach (var (a0, l, w) in new[] { (228.0, 48.0, 11.0), (188, 38, 9) })
        {
            double a = a0 + (i % 2 == 0 ? 13 : -13) * open - (1 - open) * 40; Pt u = Dir(a), n = new(-u.Y, u.X); double len = l * (.4 + .6 * open);
            for (double s = 0; s < len; s += .5) { double q = s / len, half = w * Math.Pow(Math.Sin(Math.PI * Math.Min(1, q * .9 + .06)), .7); for (double o = -half; o <= half; o += .5) { double e = Math.Abs(o) / half; Pt at = root + u * s + n * o; bool rim = half - Math.Abs(o) < 1.1 || len - s < 1.2, vein = Math.Abs(Math.Abs(o) - half * .42) < .4 || Math.Abs(o) < .4; int x = (int)at.X, y = (int)at.Y; if (rim) Dab(g, at, i % 2 == 0 ? MxL : MxG); else if (vein) Dab(g, at, MxG); else if ((x + y * 2 + i) % 5 == 0) Dab(g, at, q > .6 ? MxM : MxL); } }
        }
    }

    // 42 frames over 0.977 s (23.3 ms each); ten hits from 0.116 s on, one every 0.070 s = frames 5, 8, 11 ... 32, and the last at 0.814 s = frame 35.
    // Still for four frames. Then hand, foot, sword and tail all want to be first.
    static FunkyPose[] Swarm()
    {
        FunkyPose Fly(double up, Action<FunkyPose> f) => Rdy(p => { p.HipX = 0; p.HipY = -36; p.Lean = 14; Legs(p, -12, 24, 9, 21, 56, 30); p.HFX = -14; p.HFY = 6; p.HeadRot = -4; p.HatY = 2; p.Lift = 5; p.Drag = 4; p.Tail = 200; p.Bend = 20; p.Curl = 50; p.Face = FunkyFace.Fierce; p.OffY = -up; f(p); });
        var hits = new[]
        {
            Fly(2, p => { p.HipX = 4; p.Lean = 34; p.HNX = 25; p.HNY = -3; p.Sword = 2; }),
            Fly(5, p => { p.Lean = 26; p.HFX = 25; p.HFY = -6; p.EF = -1; p.PalmF = true; p.Palmed = 60; p.HNX = -14; p.HNY = 6; p.Sword = 190; p.SwordFront = false; }),
            Fly(8, p => { p.Lean = -34; Legs(p, 28, 3, -2, 27, -8, 60); p.KneeN = -1; p.HNX = -14; p.HNY = 2; p.Sword = 200; p.SwordFront = false; p.HeadRot = 14; }),
            Fly(10, p => { p.Lean = 4; p.HNX = 13; p.HNY = -22; p.Sword = -52; p.Lift = -5; }),
            Fly(11, p => { p.Flip = true; p.Lean = 18; p.HNX = -4; p.HNY = 15; p.Sword = 70; p.SwordFront = false; p.LookBack = true; p.Tail = 188; p.Bend = 4; p.Curl = -10; }),
            Fly(12, p => { p.HipX = 3; p.Lean = 30; p.HNX = 21; p.HNY = 14; p.Sword = 30; p.HatY = 5; p.Lift = 9; }),
            Fly(12, p => { p.Lean = -20; Legs(p, -8, 24, 29, -4, 50, -20); p.KneeF = -1; p.HNX = -10; p.HNY = 12; p.Sword = 150; p.SwordFront = false; p.HeadRot = 8; }),
            Fly(11, p => { p.HipX = 4; p.Lean = 24; p.HNX = 25; p.HNY = -10; p.Sword = -18; p.HFX = -20; p.HFY = -8; }),
            Fly(9, p => { p.Lean = 30; p.HFX = 25; p.HFY = 2; p.EF = -1; p.PalmF = true; p.Palmed = 90; p.HNX = -2; p.HNY = -20; p.Sword = -130; p.SwordFront = false; }),
            Fly(7, p => { p.HipX = 5; p.Lean = 38; p.HNX = 25; p.HNY = 5; p.Sword = 12; p.HatY = 4; }),
        };
        var end = Rdy(p => { p.HipX = 5; p.HipY = -20; p.Lean = 36; Feet(p, -21, 0, 28, 17, 0, 0); p.HNX = 23; p.HNY = 10; p.EN = 1; p.Sword = 24; p.HFX = 23; p.HFY = -11; p.EF = -1; p.PalmF = true; p.Palmed = 60; p.HeadRot = -20; p.HatY = 6; p.Lift = 12; p.Drag = 5; p.Tail = 226; p.Bend = -14; p.Curl = 10; p.Face = FunkyFace.Fierce; });
        var keys = new List<(int, FunkyPose)> { (0, Ready), (2, Pray), (3, Pray), (4, Pray.With(p => { p.HipY = -20; p.Lean = 14; })) }; for (int k = 0; k < 10; k++) { keys.Add((5 + k * 3, hits[k])); keys.Add((6 + k * 3, hits[k].With(p => { p.HipX += 2; p.Drag -= 2; }))); }
        keys.Add((34, Fly(9, p => { p.TwoHands = true; p.HNX = -2; p.HNY = -22; p.EN = -1; p.Sword = -128; p.SwordFront = false; p.HatY = 5; }))); keys.Add((35, end)); keys.Add((37, end.With(p => { p.HipY = -18; p.Lift = 4; p.HatY = 2; }))); keys.Add((39, Pray.With(p => { p.HatY = 0; p.Face = FunkyFace.Smirk; }))); keys.Add((41, Ready));
        var a = Play(42, keys.ToArray());
        Dress(a, 2, 4, (g, r, i) => Wings(g, r, (i - 1) * .22, i), (g, r, i) => { if (i < 4) Eye(g, r, 4); });
        Dress(a, 5, 38, (g, r, i) => Wings(g, r, i < 36 ? 1 : 1 - (i - 35) * .28, i), null);
        var what = new Func<(Pt Tip, Pt Near, Pt Far, Pt Tail), Pt>[] { BladeEnd, null, NearToe, BladeEnd, TailEnd, BladeEnd, FarToe, BladeEnd, null, BladeEnd };
        for (int k = 0; k < 10; k++) { int j = k, f = 5 + k * 3; Dress(a, f, f + 1, null, (g, r, i) => { if (what[j] == null) { for (int c = -1; c < 2; c++) for (int s = 0; s < 22 - (i - f) * 8; s++) Dab(g, r.HaF + new Pt(12 - s, c * 5 + s * s * .012 * c - 1), s < 8 ? White : s < 15 ? MxG : MxM); } else { Swish(g, a, f, 1, what[j], i == f ? 2.6 : 1.4); if (i == f) { var l = FunkyRig.Limbs(a[f]); Pt q = what[j](l); g.Glint(a[f].Flip ? q with { X = g.W - q.X } : q, 5, White, j % 2 == 0 ? MxG : MxM); } } }); }
        Dress(a, 35, 38, null, (g, r, i) => { Swish(g, a, 35, 1, BladeEnd, 3.6 - (i - 35)); if (i == 35) g.Glint(Low(r.Tip), 8, White, MxG); Leaves(g, At(18, 30), 56, 40, .3 + (i - 35) * .14, 16, 21); });
        return a;
    }

    // 42 frames over 1.105 s (26.3 ms each); three cuts at 0.711, 0.763 and 0.816 s = frames 27, 29 and 31.
    // The longest rest in the whole song. Glasses, blade, tail: three small lights. Then three cuts on one breath, and he already kneels with his back to it while the hat is still in the air.
    static FunkyPose[] FinalCut()
    {
        var still = Pray.With(p => { p.HipX = -6; p.HipY = -20; p.Lean = 16; Feet(p, -17, 0, 6, 12, 0, 0); p.HeadRot = 10; p.Hat = 8; p.HNX = 13; p.HNY = -1; p.HFX = 16; p.HFY = -5; p.Tail = 214; p.Bend = 40; p.Curl = 40; p.Lift = -1; });
        var one = Rdy(p => { p.HipX = 6; p.HipY = -20; p.Lean = 44; Feet(p, -24, 0, 30, 19, 0, 0); p.HNX = 25; p.HNY = -5; p.Sword = -4; p.HFX = -18; p.HFY = -6; p.EF = 1; p.HeadRot = -28; p.HatY = 9; p.Hat = -10; p.Drag = 12; p.Lift = 4; p.Tail = 186; p.Bend = -6; p.Curl = 10; p.Saya = 10; p.Face = FunkyFace.Fierce; });
        var two = Rdy(p => { p.HipX = 4; p.HipY = -34; p.Lean = -8; Feet(p, -4, 5, 70, 16, 15, 20); p.HNX = 12; p.HNY = -23; p.EN = 1; p.Sword = -74; p.HFX = -16; p.HFY = 12; p.EF = 1; p.HeadRot = -6; p.HatY = 18; p.Hat = -16; p.Lift = -8; p.Drag = 4; p.Tail = 244; p.Bend = -10; p.Curl = 10; p.Face = FunkyFace.Fierce; });
        var three = Rdy(p => { p.HipX = 6; p.HipY = -17; p.Lean = 40; Feet(p, -23, 0, 40, 17, 0, 0); p.TwoHands = true; p.HNX = 22; p.HNY = 13; p.EN = 1; p.Sword = 30; p.HeadRot = -16; p.HatY = 26; p.Hat = -6; p.Lift = 14; p.Tail = 250; p.Bend = -12; p.Curl = 10; p.Face = FunkyFace.Fierce; });
        var kneel = Rdy(p => { p.Flip = true; p.HipX = -4; p.HipY = -15; p.Lean = 14; Feet(p, -20, 0, 50, 11, 0, 0); p.HNX = -21; p.HNY = 4; p.EN = 1; p.Sword = 176; p.SwordFront = false; p.HFX = 14; p.HFY = -4; p.EF = 1; p.PalmF = true; p.Palmed = 100; p.HeadRot = 12; p.HatY = 24; p.Lift = 5; p.Drag = 2; p.Tail = 214; p.Bend = 40; p.Curl = 100; p.Face = FunkyFace.Sly; });
        var a = Play(42, (0, Ready), (4, still), (25, still.With(p => { p.HipY = -19.4; p.Lean = 17; })), (26, still.With(p => { p.HipX = -10; p.HipY = -17; p.Lean = 24; })), (27, one), (29, two), (31, three), (33, kneel), (35, kneel.With(p => p.HatY = 11)), (36, kneel.With(p => { p.HatY = 0; p.Hat = 7; p.HeadRot = 16; })), (38, kneel.With(p => { p.HatY = 0; p.Hat = 0; p.Face = FunkyFace.Smirk; })), (41, Ready));
        a[28] = FunkyPose.Mix(one, two, .6); a[30] = Yaw(FunkyPose.Mix(two, three, .4).With(p => { p.TwoHands = false; p.Sword = 0; p.HNX = 20; p.HNY = -4; }), 30); a[32] = Yaw(three.With(p => { p.TwoHands = false; p.HNX = 8; p.HNY = 10; p.Sword = 60; p.HatY = 27; p.Lean = 20; }), 100);
        a[39] = Yaw(Ready.With(p => { p.HipY = -20; p.HeadRot = 0; }), 110); a[40] = Yaw(Ready, 40);
        // three lights, one place each, so that everybody can count them
        Dress(a, 8, 23, null, (g, r, i) => { int k = (i - 8) / 5, s = new[] { 3, 6, 4, 2, 0 }[Math.Min(4, (i - 8) % 5)]; if (s > 0 && k < 3) g.Glint(k == 0 ? r.OnHead(6, -8) : k == 1 ? Low(r.Tip) : r.TailTip, s, White, k == 1 ? MxM : MxG); if (i % 3 == 0) Dab(g, At(-18 + i * 2, 100 - i * 3), MxG); });
        Dress(a, 27, 28, null, (g, r, i) => { Swish(g, a, 27, 1, BladeEnd, i == 27 ? 3.6 : 1.8); if (i == 27) g.Glint(Low(r.Tip), 8, White, MxG); });
        Dress(a, 29, 30, null, (g, r, i) => { Swish(g, a, 29, 2, BladeEnd, i == 29 ? 3.6 : 1.6); if (i == 29) g.Glint(Low(r.Tip), 8, White, MxM); });
        Dress(a, 31, 32, null, (g, r, i) => { Swish(g, a, 31, 2, BladeEnd, i == 31 ? 4 : 2); if (i == 31) g.Glint(Low(r.Tip), 8, White, MxG); });
        Dress(a, 33, 38, null, (g, r, i) => { Leaves(g, At(0, 60), 62, 46, .3 + (i - 33) * .11, 18, 33); if (i is 36 or 37) Eye(g, r, i == 36 ? 6 : 3); });
        return a;
    }

    // 22 frames over 0.55 s (25 ms each). Rigid from frame 1 to frame 14 (0.35 s): not one pixel moves, only the light on the glasses. From frame 15 on he breathes out.
    static FunkyPose[] StandStill()
    {
        var still = Pray.With(p => { p.Drawn = true; p.HipX = -1; p.HipY = -30; p.Lean = 0; p.FX = 1; p.FY = 0; p.NX = -3; p.NY = -14; p.NR = 34; p.KneeN = -1; p.HNX = 13; p.HNY = -5; p.HFX = 16; p.HFY = -10; p.HeadRot = 0; p.Hat = 0; p.Tail = 196; p.Bend = 90; p.Curl = 180; });
        var o = Enumerable.Range(0, 22).Select(_ => still.With(_ => { })).ToArray(); o[0] = FunkyPose.Mix(Ready, still, .7).With(p => { p.HatY = 2; p.Drag = 3; });
        var loose = Ready.With(p => { p.HipY = -20; p.HeadRot = 8; p.Hat = 8; p.Lift = 4; p.HNX = 12; p.HNY = 14; p.HFX = 12; p.HFY = 12; p.Face = FunkyFace.Smirk; });
        for (int i = 15; i < 22; i++) o[i] = i < 18 ? FunkyPose.Mix(still, loose, (i - 14) / 3.0) : FunkyPose.Mix(loose, Ready, (i - 17) / 4.0);
        // corners of a camera, closing in: the picture has been taken
        Dress(o, 1, 14, null, (g, r, i) => { double d = i < 4 ? (4 - i) * 5 : 0; foreach (int sx in new[] { -1, 1 }) foreach (int sy in new[] { -1, 1 }) for (int k = 0; k < 8; k++) if (i < 12 || (k + i) % 2 == 0) { Pt c = At(2 + sx * (38 + d), 41 + sy * (38 + Math.Min(d, 2))); Dab(g, c + new Pt(-sx * k, 0), i % 7 == 3 ? White : MxG); Dab(g, c + new Pt(0, sy * k), i % 7 == 3 ? White : MxG); } if (i is 2 or 3 or 4) Eye(g, r, i == 3 ? 6 : 3); });
        return o;
    }

    // 16 frames over 0.40 s (25 ms each); the cut lands at 0.10 s = frame 4. The game has put him behind the enemy and turned him round before frame 0.
    static FunkyPose[] StillStrike()
    {
        var there = Pray.With(p => { p.HipX = -6; p.HipY = -17; p.Lean = 26; Feet(p, -18, 0, 14, 9, 0, 0); p.HNX = -8; p.HNY = -17; p.EN = -1; p.Sword = -140; p.SwordFront = false; p.HFX = 17; p.HFY = -2; p.HeadRot = -14; p.HatY = 4; p.Lift = 6; p.Face = FunkyFace.Fierce; });
        var cut = Rdy(p => { p.HipX = 6; p.HipY = -20; p.Lean = 38; Feet(p, -22, 0, 26, 18, 0, 0); p.HNX = 24; p.HNY = 7; p.EN = 1; p.Sword = 14; p.HFX = -18; p.HFY = -8; p.EF = 1; p.PalmF = true; p.Palmed = -60; p.HeadRot = -22; p.HatY = 3; p.Drag = 9; p.Lift = 6; p.Tail = 194; p.Bend = -10; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        var a = Play(16, (0, there), (2, there.With(p => { p.HipX = -8; p.HatY = 2; })), (3, there.With(p => { p.HipX = -2; p.HNY = -21; p.Sword = -100; })), (4, cut), (6, cut.With(p => { p.HipX = 8; p.Drag = 4; })), (9, cut.With(p => { p.HipX = 5; p.HatY = 0; p.Lift = 0; p.Drag = 0; p.Curl = 80; p.Face = FunkyFace.Smirk; })), (12, Pray.With(p => p.Face = FunkyFace.Smirk)), (15, Ready));
        Dress(a, 0, 3, (g, r, i) => Leaves(g, At(-4, 40), 34, 36, .2 + i * .2, 14, 44), (g, r, i) => { if (i is 1 or 2) Eye(g, r, i == 1 ? 6 : 3); });
        Dress(a, 4, 6, null, (g, r, i) => { Swish(g, a, 4, 2, BladeEnd, 4 - (i - 4) * 1.3); if (i < 6) g.Glint(Low(r.Tip), i == 4 ? 8 : 4, White, MxG); });
        return a;
    }
}

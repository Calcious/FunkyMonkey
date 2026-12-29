using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public sealed partial class FunkyRig
{
    /// <summary>A place on the body, measured from the hip, turned with it.</summary>
    public Pt OnBody(double x, double y) => T(x, y);
    /// <summary>The mouth of the sheath.</summary>
    public Pt SheathMouth => Mouth;
    /// <summary>The way the sword points on the screen.</summary>
    public double Tipward => Ang(Handle, Tip);
}

/// <summary>
/// What Funky learned from Emo Owl: Docs/Production/18-emo-owl.md. Few moves, long pauses, and a heartbroken poet played with great conviction.
/// Every clip is a handful of key poses with slow drifts between them. His clothes grow long cloth feathers while he suffers.
/// The game moves him, so everything happens around his feet. Partner, rings and big cuts come from VfxForge; here are only cloth, loose feathers and thin threads of light.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba OwlV = Rgba.Hex("A78BFF"), OwlM = Rgba.Hex("F1EAFF"), OwlP = Rgba.Hex("6B4C9F"), OwlN = Rgba.Hex("2B2240"), OwlK = Rgba.Hex("14101F");
    public static readonly string[] OwlNames = { "remix_silent_wing", "remix_falling_feather", "remix_moonlit_lament", "remix_midnight_waltz", "remix_final_goodbye", "shadow_glide" };

    static IEnumerable<(string Name, int Fps, FunkyPose[] Poses)> OwlPoses()
    {
        yield return (OwlNames[0], 50, SilentWing()); yield return (OwlNames[1], 33, FallingFeather()); yield return (OwlNames[2], 30, MoonlitLament());
        yield return (OwlNames[3], 30, MidnightWaltz()); yield return (OwlNames[4], 35, FinalGoodbye()); yield return (OwlNames[5], 40, ShadowGlide());
    }
    public static IEnumerable<Clip> Emo(FunkyLook look) => OwlPoses().Select(c => Render(look, c.Name, c.Fps, false, c.Poses));
    static readonly Dictionary<string, int[]> Sorrows = new() { [OwlNames[0]] = new[] { 20 }, [OwlNames[1]] = new[] { 18 }, [OwlNames[2]] = new[] { 6, 13, 20 }, [OwlNames[3]] = new[] { 5, 15, 28, 35 }, [OwlNames[4]] = new[] { 5, 9, 28 }, [OwlNames[5]] = new[] { 16 } };
    public static void MarkSorrows() { foreach (var t in Sorrows) Contacts[t.Key] = t.Value; }
    /// <summary>Sword point on every marked frame, in units from the feet.</summary>
    public static IEnumerable<string> SorrowSpots() => OwlPoses().SelectMany(c => Sorrows[c.Name].Select(k => { var t = FunkyRig.TipOf(c.Poses[k]); return $"{c.Name} frame {k}/{c.Poses.Length}: tip ({(t.X - CX) / 32:0.00}, {(G - t.Y) / 32:0.00})"; }));

    /// <summary>Fills n frames from key poses, easing in and out of each. Two keys on neighboring frames are a hard cut.</summary>
    static FunkyPose[] Play(int n, params (int At, FunkyPose P)[] keys)
    {
        var o = new FunkyPose[n]; int k = 0;
        for (int i = 0; i < n; i++)
        {
            while (k + 2 < keys.Length && i >= keys[k + 1].At) k++;
            double t = Math.Clamp((double)(i - keys[k].At) / (keys[k + 1].At - keys[k].At), 0, 1); o[i] = FunkyPose.Mix(keys[k].P, keys[k + 1].P, t * t * (3 - 2 * t));
        }
        return o;
    }
    /// <summary>One long feather of cloth with a quill down the middle.</summary>
    static void Plume(Fig g, FunkyRig r, Pt a, double deg, double len, double w, double bend, bool far)
    {
        Ramp k = far ? r.Look.HaoriFar : r.Look.Haori; Pt m = a + Dir(deg, len * .5), e = m + Dir(deg + bend, len * .5); Pt Low(Pt q) => q with { Y = Math.Min(q.Y, G - 3) };
        m = Low(m); e = Low(e); g.Add(Mat.Cloth, k.Line, t => { t.Ribbon(new[] { a, m, e }, .8, w, w * .95, .2).Form(k, 1, 1); t.Stroke(k.Dark, a, m, Mix(m, e, .7)); });
    }
    /// <summary>A row of them from a to b, turning from one angle to the other. Middle ones are the longest.</summary>
    static void Plumes(Fig g, FunkyRig r, Pt a, Pt b, double from, double to, double len, int n, double w = 2.4, double bend = 0, bool far = false)
    {
        for (int i = 0; i < n; i++) { double t = n < 2 ? 0 : (double)i / (n - 1); Plume(g, r, Mix(a, b, t), from + (to - from) * t, len * (.72 + .28 * Math.Sin(t * Math.PI)) * (i % 2 == 0 ? 1 : .86), w, bend, far); }
    }
    /// <summary>A sleeve that has become a wing: feathers hang from the whole arm.</summary>
    static void Sleeve(Fig g, FunkyRig r, bool far, double from, double to, double len, double bend = 0)
    {
        Pt s = far ? r.ShF : r.ShN, e = far ? r.ElF : r.ElN, h = far ? r.HaF : r.HaN; Plumes(g, r, s, e, from, Mix(new(from, 0), new(to, 0), .5).X, len * .9, 3, 2.4, bend, far); Plumes(g, r, Mix(e, h, .1), Mix(e, h, .8), (from + to) / 2, to, len, 3, 2.4, bend, far);
    }
    /// <summary>A small loose feather.</summary>
    static void Fluff(Fig g, Pt at, double deg, int size, Rgba k)
    {
        Pt u = Dir(deg), n = Dir(deg + 90); for (double i = -size; i <= size; i += .5) { Pt q = at + u * i + n * (Math.Sin(i / size * 1.5) * 1.2); Dab(g, q, i > size * .5 ? OwlM : k); if (Math.Abs(i) < size * .6) Dab(g, q + n, k == OwlM ? OwlV : OwlP); }
    }
    /// <summary>Feathers that take their time. t runs from 0 to 1.</summary>
    static void Drift(Fig g, Pt from, double wide, double fall, double t, int n, int seed)
    {
        var r = new Random(seed * 7919 + 13);
        for (int i = 0; i < n; i++) { double a = r.NextDouble(), b = r.NextDouble(), late = b * .35; if (t < late * .5) continue; Pt q = from + new Pt((a - .5) * wide + Math.Sin((t * 1.2 + b) * 6.28) * 5, (b - .5) * 16 + fall * t * (.6 + a * .5)); if (q.Y < G - 4) Fluff(g, q, -30 + Math.Cos((t * 1.2 + b) * 6.28) * 35, 3 + i % 2, i % 4 == 0 ? Mag : i % 4 == 2 ? OwlM : OwlV); }
    }
    /// <summary>A line as thin as handwriting along the way the sword point came.</summary>
    static void Thread(Fig g, FunkyPose[] all, int i, int back, bool heavy = false)
    {
        var p = new List<Pt>(); for (int k = Math.Max(0, i - back); k <= i; k++) if (all[k].Drawn) { Pt t = FunkyRig.TipOf(all[k]); p.Add(all[i].Flip ? t with { X = FunkyRig.Width - t.X } : t); }
        if (p.Count < 2) return; var c = Curve(p, 14);
        for (int s = 0; s + 1 < c.Count; s++) { double t = (double)s / c.Count; if (t < .35) continue; for (double q = 0; q < 1; q += .2) { Pt o = Mix(c[s], c[s + 1], q); Dab(g, o, t > .8 ? OwlM : t > .55 ? OwlV : OwlP); if (heavy && t > .5) Dab(g, o + new Pt(0, 1), t > .7 ? OwlV : Mag); } }
    }
    static void Dress(FunkyPose[] a, int from, int to, Action<Fig, FunkyRig, int> before, Action<Fig, FunkyRig, int> after)
    {
        for (int i = from; i <= to; i++) { int k = i; if (before != null) { var old = a[k].Before; a[k].Before = (g, r) => { old?.Invoke(g, r); before(g, r, k); }; } if (after != null) { var old = a[k].After; a[k].After = (g, r) => { old?.Invoke(g, r); after(g, r, k); }; } }
    }

    // Back of the hand on the brow, chin up: nobody has ever suffered like this.
    static readonly FunkyPose Woe = Stand.With(p => { p.HipX = -2; p.HipY = -29; p.Lean = -14; Feet(p, -11, 0, 0, 7, 0, -4); p.HNX = 12; p.HNY = -14; p.EN = 1; p.PalmN = true; p.Palmed = -50; p.HeadRot = -16; p.Hat = -8; p.Tail = 172; p.Bend = 20; p.Curl = 40; p.Lift = -2; });

    // 31 frames over 0.62 s (20 ms each); he has the sword away at 0.36 s = frame 18, the cut opens at 0.40 s = frame 20.
    // A figure skater on one leg, everything stretched. Then he is somewhere else, stands up, puts the sword away, and only now it happens.
    static FunkyPose[] SilentWing()
    {
        var start = Rdy(p => { p.HipX = -6; p.HipY = -22; p.Lean = 28; Feet(p, -18, 0, 10, 6, 0, 0); p.HNX = -14; p.HNY = 12; p.Sword = 168; p.SwordFront = false; p.HFX = 12; p.HFY = 6; p.HeadRot = 4; p.Hat = 6; p.Tail = 200; p.Bend = 20; p.Curl = 40; });
        var glide = Rdy(p => { p.HipX = -4; p.HipY = -25; p.Lean = 60; Feet(p, -30, 42, 118, 0, 1, 6); p.HNX = -20; p.HNY = 13; p.EN = 1; p.Sword = 166; p.SwordFront = false; p.HFX = 23; p.HFY = -8; p.EF = 1; p.PalmF = true; p.Palmed = 70; p.HeadRot = -24; p.Hat = 0; p.HatY = -1; p.Drag = 8; p.Lift = 3; p.Saya = 42; p.Tail = 176; p.Bend = 24; p.Curl = 50; });
        var far = glide.With(p => { p.HipX = -2; p.HipY = -23; p.Lean = 68; Feet(p, -27, 50, 128, 1, 1, 6); p.HNX = -22; p.HNY = 11; p.Sword = 170; p.HFX = 24; p.HFY = -4; p.HeadRot = -30; p.Drag = 11; p.Lift = 5; p.Tail = 170; p.Bend = 40; p.Curl = 90; });
        var rise = Rdy(p => { p.HipX = -3; p.HipY = -27; p.Lean = 14; Feet(p, -14, 5, 40, 6, 0, 0); p.HNX = 17; p.HNY = 2; p.Sword = 206; p.SwordFront = false; p.HFX = 8; p.HFY = 14; p.HeadRot = 8; p.Hat = 4; p.Drag = 4; p.Tail = 185; p.Bend = 50; p.Curl = 100; });
        var slide = Rdy(p => { p.HipX = -3; p.HipY = -28; p.Lean = 6; Feet(p, -11, 0, 0, 7, 0, 0); p.HNX = 18; p.HNY = 9; p.Sword = 162; p.SwordFront = true; p.Blade = .6; p.FarHandOnHilt = true; p.HFX = 5; p.HFY = 14; p.HeadRot = 14; p.Hat = 6; p.Tail = 178; p.Bend = 40; p.Curl = 70; });
        var click = Stand.With(p => { p.HipX = -3; p.HipY = -27; p.Lean = 6; Feet(p, -11, 0, 0, 7, 0, 0); p.HNX = 13; p.HNY = 9; p.HeadRot = 16; p.Hat = 8; p.HatY = -1; p.Tail = 176; p.Bend = 40; p.Curl = 60; });
        var a = Play(31, (0, start), (4, glide), (13, far), (15, rise), (17, slide), (18, click), (19, click), (23, Woe), (27, Woe.With(p => { p.Lean = -17; p.HeadRot = -20; p.Tail = 180; })), (30, Stand));
        Dress(a, 2, 14, (g, r, i) => { double w = Sin(i / 9.0) * 5; Plumes(g, r, r.OnBody(-6, -16), r.OnBody(-5, -2), 206 + w, 190 - w, 40, 5, 2.8, -10 + w); }, null);
        Dress(a, 18, 19, null, (g, r, i) => g.Glint(r.SheathMouth + new Pt(1, -1), i == 18 ? 6 : 3, OwlM, OwlV));
        Dress(a, 20, 28, null, (g, r, i) => Drift(g, At(-26, 66), 62, 56, (i - 19) / 11.0, 6, 3));
        return a;
    }
   
    // 26 frames over 0.78 s (30 ms each); up until 0.12 s, hangs until 0.42 s = frame 14, stabs at 0.54 s = frame 18.
    static FunkyPose[] FallingFeather()
    {
        var sink = Rdy(p => { p.HipX = -4; p.HipY = -15; p.Lean = 34; Feet(p, -16, 0, 10, 8, 0, 0); p.HNX = -10; p.HNY = 18; p.Sword = 170; p.SwordFront = false; p.HFX = 6; p.HFY = -18; p.HeadRot = 12; p.Hat = 10; p.HatY = -2; p.Tail = 215; p.Bend = 30; p.Curl = 90; });
        var soul = Rdy(p => { p.HipX = -1; p.HipY = -40; p.Lean = 2; Legs(p, -3, 30, 1, 29, 76, 72); p.HNX = -8; p.HNY = 22; p.Sword = 98; p.SwordFront = false; p.HFX = 7; p.HFY = 22; p.HeadRot = -14; p.Hat = 0; p.Lift = -7; p.Tail = 110; p.Bend = 0; p.Curl = 10; p.Saya = 70; });
        var hang = Rdy(p => { p.HipX = 0; p.HipY = -40; p.Lean = 0; Legs(p, 4, 29, -3, 28, 70, 76); p.HNX = -23; p.HNY = -7; p.EN = 1; p.Sword = 118; p.SwordFront = false; p.HFX = 23; p.HFY = -8; p.EF = -1; p.PalmF = true; p.Palmed = 100; p.HeadRot = 22; p.HeadY = 1; p.Hat = 10; p.HatY = -3; p.Lift = 2; p.Tail = 100; p.Bend = 30; p.Curl = 60; p.Saya = 66; });
        var late = hang.With(p => { p.HipY = -38; p.HNX = -22; p.HNY = -11; p.HFX = 22; p.HFY = -12; p.HeadRot = 28; p.Lift = 5; p.Curl = 130; p.Sword = 108; p.OffY = 1; });
        FunkyPose Dive(double roll, double x, double up) => Spin(Rdy(p => { p.HipX = 0; p.HipY = -34; p.Lean = 0; Legs(p, -3, 30, 2, 28, 80, 84); p.TwoHands = true; p.HNX = 9; p.HNY = -20; p.EN = 1; p.Sword = -88; p.HeadRot = -8; p.Hat = -6; p.HatY = -2; p.Lift = -6; p.Drag = 4; p.Saya = 80; p.Tail = 100; p.Bend = 0; p.Curl = -30; p.Face = FunkyFace.Fierce; }), roll, x, up);
        var stab = Rdy(p => { p.HipX = -5; p.HipY = -21; p.Lean = 44; Feet(p, -27, 0, 40, 12, 0, 0); p.TwoHands = true; p.HNX = 19; p.HNY = 7; p.EN = 1; p.Sword = 52; p.HeadRot = -4; p.Drag = 5; p.Lift = 10; p.HatY = 3; p.Hat = -6; p.Tail = 235; p.Bend = 0; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        var mourn = stab.With(p => { p.HipX = -6; p.HipY = -15; p.Lean = 30; Feet(p, -22, 0, 50, 8, 0, 0); p.HNX = 17; p.HNY = 5; p.Sword = 74; p.HeadRot = 26; p.Hat = 8; p.HatY = -2; p.Drag = 0; p.Lift = -2; p.Tail = 190; p.Bend = 10; p.Curl = 60; p.Face = FunkyFace.Sly; });
        var a = Play(26, (0, sink), (2, soul), (4, soul.With(p => { p.HipY = -42; p.HeadRot = -4; })), (6, hang), (13, late), (14, Dive(80, -4, 8)), (15, Dive(112, -2, 10)), (17, Dive(128, 4, 4)), (18, stab), (20, mourn), (23, mourn.With(p => { p.HeadRot = 30; p.HipY = -14; })), (25, Ready));
        Dress(a, 5, 13, (g, r, i) => { double w = Sin(i / 8.0) * 6; Sleeve(g, r, false, 96 + w, 128 + w, 24, 6); Sleeve(g, r, true, 84 - w, 52 - w, 24, -6); }, null);
        Dress(a, 2, 4, (g, r, i) => Plumes(g, r, r.OnBody(-6, -14), r.OnBody(-6, 0), 100, 96, 28, 3), null);
        Dress(a, 14, 17, (g, r, i) => { Plumes(g, r, r.OnBody(-5, -14), r.OnBody(-4, 0), r.Tipward + 152, r.Tipward + 222, 46, 6, 2.8, 6); }, (g, r, i) => { if (i < 15) return; Pt b = r.Tip; double d = r.Tipward; for (int s = -1; s <= 1; s++) for (int k = 4; k < 30 - Math.Abs(s) * 8; k++) if ((k + s * 3) % 7 != 0) Dab(g, b - Dir(d, k * 1.2) + Dir(d + 90, s * (5 + k * .25)), k < 10 ? OwlM : s == 0 ? Mag : OwlV); });
        Dress(a, 18, 21, (g, r, i) => { double up = 1 - (i - 18) / 3.0; Plumes(g, r, r.OnBody(-5, -14), r.OnBody(-6, -1), 176 + up * 50, 168 + up * 20, 26 + up * 6, 4, 2.6, -up * 20); }, null);
        Dress(a, 18, 24, null, (g, r, i) => Drift(g, At(8, 34), 96, 26, (i - 17) / 8.0, 7, 5));
        return a;
    }

    // 27 frames over 0.90 s (33 ms each); the ring opens at 0.20, 0.433 and 0.667 s = frames 6, 13 and 20.
    // Half a turn from one ring to the next, on the tip of one toe, and with every ring his arms and his skirts open wider.
    static FunkyPose[] MoonlitLament()
    {
        FunkyPose Twirl(double i)
        {
            double a = (i - 6) * Math.PI / 7, c = Math.Cos(a), s = Math.Sin(a), w = Math.Max(.35, Math.Abs(c)), o = Math.Clamp((i - 1) / 19, 0, 1); bool left = c < 0;
            return Rdy(p =>
            {
                p.Flip = left; p.Back = s > .3; p.HipX = -1; p.HipY = -36 - 2 * Math.Sin(o * Math.PI); p.Lean = (left ? 1 : -1) * 3; Legs(p, -1, 29, 3 * w, 15, 84, 60); p.KneeF = p.Back ? 1 : -1; if (p.Back) p.FX = p.HipX - 3 * w;
                p.HNX = -(9 + 14 * o) * w; p.HNY = 17 - 15 * o; p.EN = 1; p.Sword = 158 + o * 14; p.Blade = Math.Max(.45, w); p.SwordFront = p.Back; p.HFX = 5 + 7 * w * (.6 + o * .4); p.HFY = -21 + 3 * w; p.EF = 1; p.PalmF = !p.Back; p.Palmed = -30;
                p.HeadRot = -8 + 14 * (1 - o); p.Hat = -4; p.HatY = 1; p.Drag = 5 + 5 * o; p.Lift = 3 + 5 * o; p.Saya = 20 - 8 * o; p.Tail = p.Back ? 20 : 160; p.Bend = (p.Back ? -1 : 1) * (30 + 20 * o); p.Curl = (p.Back ? -1 : 1) * 60;
            });
        }
        var prep = Rdy(p => { p.HipX = -2; p.HipY = -20; p.Lean = 4; Feet(p, -11, 0, 0, 9, 0, 0); p.HNX = 10; p.HNY = 17; p.Sword = 30; p.HFX = 14; p.HFY = 12; p.HeadRot = 16; p.Hat = 6; p.Tail = 185; });
        var curtsy = Rdy(p => { p.HipX = -4; p.HipY = -17; p.Lean = 30; Feet(p, -26, 0, 40, 9, 0, 0); p.HNX = -20; p.HNY = 4; p.Sword = 158; p.SwordFront = false; p.HFX = 11; p.HFY = 8; p.EF = 1; p.HeadRot = 22; p.Hat = 6; p.Drag = 3; p.Lift = 3; p.Tail = 205; p.Bend = 20; p.Curl = 60; });
        var tail = Play(4, (0, curtsy.With(p => { p.HipY = -20; p.Lift = 9; p.HatY = 3; })), (1, curtsy), (3, Ready));
        var a = new FunkyPose[27]; for (int i = 0; i < 27; i++) a[i] = i == 0 ? prep : i == 1 ? FunkyPose.Mix(prep, Twirl(3), .5) : i < 23 ? Twirl(Math.Max(i, 3)) : tail[i - 23];
        Dress(a, 2, 22, (g, r, i) => { double o = Math.Clamp((i - 1) / 19.0, 0, 1), th = (i - 6) * Math.PI / 7, open = 24 + 42 * o; for (int k = 0; k < 9; k++) { double q = th + k * 6.283 / 9, x = Math.Cos(q), z = Math.Sin(q); if (z > .2) continue; Plume(g, r, r.OnBody(x * 4, -1), 90 - x * open, (19 + 11 * o) * (.8 + .2 * Math.Abs(x)), 2.5, -14 * x, true); } foreach (int k in new[] { 3, 1, 2, 0 }) { double x = new[] { -1, -.45, .45, 1 }[k]; Plume(g, r, r.OnBody(x * 4.5, -1), 90 - x * open + Math.Sin(th) * 5, 20 + 12 * o, 2.6, -14 * x, false); } },
            (g, r, i) => { if (i > 2) Thread(g, a, i, 2); });
        Dress(a, 21, 25, null, (g, r, i) => Drift(g, At(0, 40), 110, 28, (i - 20) / 6.0, 7, 9));
        return a;
    }

    // 39 frames over 1.30 s (33 ms each); cuts at 0.167, 0.50, 0.933 and 1.167 s = frames 5, 15, 28 and 35.
    // His arms are full, so the tail does the fencing. The partner stands in front of him, about 20 pixels to the right of his feet; at frames 11 to 13 he turns around her and has his back to us.
    static FunkyPose[] MidnightWaltz()
    {
        FunkyPose Pair(Action<FunkyPose> f) => Rdy(p => { p.Held = Grip.Tail; p.HipX = -5; p.HipY = -33; p.Lean = 4; Feet(p, -11, 3, 40, 2, 5, 50); p.HNX = 18; p.HNY = 9; p.EN = 1; p.HFX = 21; p.HFY = -6; p.EF = 1; p.HeadRot = 4; p.Saya = 40; p.Tail = 215; p.Bend = 40; p.Curl = 30; p.Sword = 290; f(p); });
        var ask = Pair(p => { p.HipY = -24; p.Lean = 34; Feet(p, -18, 0, 10, 6, 0, 0); p.HNX = 9; p.HNY = 9; p.HFX = 23; p.HFY = 0; p.PalmF = true; p.Palmed = 80; p.HeadRot = 6; p.Hat = 8; p.Tail = 215; p.Bend = 20; p.Curl = 10; p.Sword = 235; });
        var dip = Pair(p => { p.HipX = -5; p.HipY = -22; p.Lean = 46; Feet(p, -31, 3, 60, 13, 2, 0); p.HNX = 19; p.HNY = 12; p.HFX = 23; p.HFY = 2; p.HeadRot = 0; p.Hat = 0; p.Drag = 3; p.Lift = 6; p.Tail = 232; p.Bend = 100; p.Curl = 10; p.Sword = 384; });
        var close = Pair(p => { p.HipY = -31; p.Lean = -2; p.HNX = 16; p.HNY = 6; p.HFX = 19; p.HFY = -9; p.HeadRot = -6; p.Tail = 150; p.Bend = -40; p.Curl = -30; p.Sword = 200; });
        var low = Pair(p => { p.HipY = -36; p.Lean = -6; Feet(p, -9, 8, 60, -1, 5, 70); p.HNX = 16; p.HNY = 5; p.HFX = 20; p.HFY = -8; p.HeadRot = 14; p.Hat = 6; p.Drag = 6; p.Lift = 4; p.Tail = 128; p.Bend = -110; p.Curl = -20; p.Sword = 356; });
        var lift = Pair(p => { p.HipX = -4; p.HipY = -38; p.Lean = -10; Feet(p, -9, 5, 74, -2, 4, 74); p.HNX = 14; p.HNY = -20; p.EN = 1; p.HFX = 17; p.HFY = -18; p.PalmN = p.PalmF = true; p.Palmed = 20; p.HeadRot = -20; p.Hat = -6; p.HatY = 0; p.Lift = -4; p.Tail = 140; p.Bend = -125; p.Curl = -60; p.Sword = 330; });
        var gone = Pair(p => { p.HipX = -2; p.HipY = -29; p.Lean = 28; Feet(p, -26, 3, 60, 7, 2, 10); p.HNX = 9; p.HNY = 7; p.HFX = 24; p.HFY = -7; p.PalmF = true; p.Palmed = 60; p.HeadRot = -12; p.Hat = -4; p.HatY = 1; p.Drag = 6; p.Lift = 4; p.Tail = 230; p.Bend = 104; p.Curl = 0; p.Sword = 392; });
        var a = Play(39, (0, ask), (3, close.With(p => { p.Tail = 225; p.Bend = 20; p.Curl = 10; p.Sword = 250; })), (5, dip), (9, dip.With(p => { p.HipY = -20; p.Lean = 50; p.HeadRot = 6; p.Lift = 3; p.Sword = 398; p.Bend = 108; })),
            (10, close), (13, close), (15, low), (20, low.With(p => { p.Lean = -9; p.HeadRot = 18; p.HipX = -7; p.Sword = 350; p.Bend = -100; p.Drag = 1; p.Lift = 0; })), (24, Pair(p => { p.HipY = -26; p.Lean = 12; Feet(p, -13, 3, 30, 5, 2, 10); p.HNX = 18; p.HNY = 13; p.HFX = 21; p.HFY = 6; p.Tail = 170; p.Bend = -60; p.Curl = -20; p.Sword = 420; })),
            (28, lift), (32, lift.With(p => { p.HipY = -40; p.Lean = -14; p.HeadRot = -24; p.Sword = 318; })), (33, lift.With(p => { p.HNX = 8; p.HNY = -22; p.HFX = 20; p.Tail = 200; p.Bend = 0; p.Curl = 10; p.Sword = 270; })), (35, gone), (37, gone.With(p => { p.Lean = 22; p.HeadRot = 10; p.HFY = -2; p.Sword = 400; p.Drag = 0; p.Lift = 0; })), (38, Ready));
        // around her in four steps: his back, his back from the other side, his face from there, and home
        foreach (int i in new[] { 11, 12, 13 }) { a[i].Back = i < 13; a[i].Flip = i > 11; a[i].HNX = i == 11 ? 9 : 13; a[i].HNY = 7; a[i].HFX = i == 11 ? 10 : 15; a[i].HFY = -7; a[i].Drag = -7; a[i].Lift = 5; a[i].Tail = i == 13 ? 170 : 10; a[i].Bend = i == 13 ? 20 : -30; a[i].Curl = i == 13 ? 0 : -20; a[i].Sword = i == 13 ? 178 : 350; a[i].Blade = i == 11 ? .7 : 1; }
        Dress(a, 1, 36, (g, r, i) => { double w = Sin(i / 13.0) * 8, up = i is > 9 and < 16 ? 24 : i is > 32 ? 16 : 0; if (a[i].Back) return; Plumes(g, r, r.OnBody(-5, -12), r.OnBody(-5, -1), 138 + up + w, 116 + up + w, 27, 4, 2.6, 8 + up * .4); }, (g, r, i) => { foreach (int k in new[] { 5, 15, 28, 35 }) if (i >= k && i < k + 2) Thread(g, a, k, 2, true); });
        Dress(a, 29, 37, null, (g, r, i) => Drift(g, At(16, 88), 60, 60, (i - 28) / 10.0, 6, 14));
        return a;
    }

    // 37 frames over 1.05 s (28 ms each); cuts at 0.142 and 0.255 s = frames 5 and 9, sword away at 0.74 s = frame 26, the ghosts cut at 0.795 s = frame 28.
    // From frame 15 to frame 33 the clip shows him facing the other way, walking off. The game keeps one facing all the time.
    static FunkyPose[] FinalGoodbye()
    {
        var vow = Rdy(p => { p.HipX = -3; p.HipY = -29; p.Lean = -4; Feet(p, -9, 0, 0, 7, 0, 0); p.HNX = 14; p.HNY = -3; p.Sword = -90; p.HFX = -5; p.HFY = 18; p.HeadRot = 8; p.Hat = 6; p.Tail = 172; p.Bend = 10; p.Curl = 30; });
        var wind = Rdy(p => { p.HipX = -7; p.HipY = -18; p.Lean = 38; Feet(p, -20, 0, 14, 9, 0, 0); p.HNX = -15; p.HNY = 14; p.Sword = 148; p.SwordFront = false; p.HFX = 15; p.HFY = 4; p.HeadRot = -12; p.Drag = -2; p.Tail = 215; p.Bend = 20; p.Curl = 60; });
        var one = Rdy(p => { p.HipX = 4; p.HipY = -31; p.Lean = -4; Feet(p, -15, 4, 56, 11, 0, 0); p.HNX = 15; p.HNY = -19; p.EN = 1; p.Sword = -52; p.HFX = -20; p.HFY = 7; p.EF = 1; p.HeadRot = -14; p.Drag = 5; p.Lift = -7; p.HatY = 1; p.Hat = -6; p.Tail = 200; p.Bend = -20; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        var over = Rdy(p => { p.HipX = 3; p.HipY = -31; p.Lean = -14; Feet(p, -12, 2, 40, 12, 6, -10); p.HNX = 3; p.HNY = -23; p.EN = 1; p.Sword = -128; p.SwordFront = false; p.HFX = 18; p.HFY = -4; p.HeadRot = -6; p.Tail = 180; p.Face = FunkyFace.Fierce; });
        var two = Rdy(p => { p.HipX = 5; p.HipY = -17; p.Lean = 40; Feet(p, -29, 0, 44, 20, 0, 0); p.HNX = 20; p.HNY = 11; p.Sword = 40; p.HFX = -21; p.HFY = -9; p.EF = 1; p.HeadRot = -8; p.Drag = 7; p.Lift = 10; p.HatY = 3; p.Hat = -8; p.Tail = 236; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        var sigh = two.With(p => { p.HipY = -16; p.HeadRot = 18; p.Hat = 6; p.HatY = -1; p.Drag = 0; p.Lift = -1; p.HFX = -16; p.HFY = 12; p.Tail = 200; p.Curl = 60; p.Face = FunkyFace.Sly; });
        // walking away: small steps, head down, one hand holding the hat on
        FunkyPose Leave(int i)
        {
            double t = (i - 15) / 12.0; (double x, double up, double r) Foot(double f) { f = (f % 1 + 1) % 1; if (f < .55) return (9 - 20 * f / .55, 0, f > .42 ? 22 : 0); double s = (f - .55) / .45; return (-11 + 20 * s, Math.Sin(s * Math.PI) * 5, 30 * (1 - s) - 8 * s); }
            var n = Foot(t + .5); var f = Foot(t); bool home = i >= 26;
            return Stand.With(p => { p.Flip = true; p.Drawn = !home; p.OffX = -5 + 9 * Math.Min(1, t); p.HipX = -2; p.HipY = -28 - Math.Abs(Sin(t)) * 1.5; p.Lean = 15; Feet(p, n.x, n.up, n.r, f.x, f.up, f.r); p.FarHandOnHilt = false; p.HFX = 9; p.HFY = -13; p.EF = 1; p.HeadRot = 16; p.Hat = 8; p.HatY = -2; double s = Math.Clamp((i - 20) / 6.0, 0, 1); p.HNX = i < 20 ? -7 : -7 + 23 * Math.Min(1, s * 1.6); p.HNY = i < 20 ? 21 : 21 - 11 * Math.Min(1, s * 1.6); p.Sword = i < 20 ? 112 : 112 + 56 * Math.Min(1, s * 1.6); p.Blade = s < .5 ? 1 : 1 - (s - .5) * 1.3; p.SwordFront = i >= 20; p.Drag = 2; p.Tail = 128; p.Bend = 26; p.Curl = 30 + Sin(t) * 20; });
        }
        var bye = Stand.With(p => { p.Flip = true; p.OffX = 4; p.HipX = -2; p.HipY = -28; p.Lean = 6; Feet(p, -10, 0, 0, 6, 0, 0); p.FarHandOnHilt = false; p.HFX = 9; p.HFY = -13; p.EF = 1; p.HNX = -11; p.HNY = -21; p.EN = -1; p.PalmN = true; p.Palmed = -14; p.HeadRot = 14; p.Hat = 14; p.HatY = 3; p.Drag = -9; p.Lift = 12; p.Tail = 60; p.Bend = 60; p.Curl = 60; });
        var last = Play(37, (0, vow), (3, wind), (5, one), (7, over), (9, two), (13, sigh), (14, sigh), (28, bye), (30, bye.With(p => { p.Hat = 6; p.HatY = -1; p.Drag = -6; p.Lift = 4; p.Palmed = 12; p.HNX = -8; p.HNY = -23; })), (32, bye.With(p => { p.Hat = 6; p.HatY = -2; p.Drag = -1; p.Lift = 0; p.Palmed = -14; p.Tail = 110; })), (33, bye.With(p => { p.Hat = 6; p.HatY = -2; p.HNY = -16; p.HNX = -4; p.Drag = 0; p.Lift = 0; p.Tail = 120; })), (36, Stand));
        for (int i = 15; i < 28; i++) last[i] = Leave(i);
        last[14] = Rdy(p => { p.Back = true; p.HipX = 1; p.HipY = -25; p.Lean = 4; Feet(p, -8, 0, 0, 8, 0, 0); p.HNX = -9; p.HNY = 20; p.Sword = 108; p.HFX = 8; p.HFY = 18; p.HeadRot = 10; p.Drag = -3; p.Tail = 70; p.Bend = 20; p.Curl = 30; });
        last[34] = Stand.With(p => { p.Back = true; p.FarHandOnHilt = false; p.HipX = -1; p.HipY = -28; p.Lean = 0; Feet(p, -8, 0, 0, 7, 0, 0); p.HNX = -7; p.HNY = 21; p.HFX = 7; p.HFY = 21; p.Drag = 3; p.Tail = 80; p.Bend = 30; p.Curl = 40; }); last[35] = Stand.With(p => { p.HipY = -27; p.HeadRot = 12; p.Hat = 6; });
        Dress(last, 4, 12, (g, r, i) => { double w = i < 7 ? 0 : i < 10 ? 40 : 10; Plumes(g, r, r.OnBody(-5, -13), r.OnBody(-5, -1), 150 + w, 124 + w, 27, 4, 2.6, 8); }, (g, r, i) => { if (i is 5 or 6) Thread(g, last, 5, 2, true); if (i is 9 or 10) Thread(g, last, 9, 2, true); });
        Dress(last, 15, 33, (g, r, i) => { double w = i < 28 ? Sin(i / 12.0) * 5 : -70 * Math.Max(0, 1 - (i - 28) / 5.0); Plumes(g, r, r.OnBody(-5, -12), r.OnBody(-5, -1), 118 + w, 100 + w, 27, 4, 2.5, 4); }, null);
        Dress(last, 26, 27, null, (g, r, i) => g.Glint(r.SheathMouth + new Pt(1, -1), i == 26 ? 5 : 2, OwlM, OwlV));
        Dress(last, 28, 34, null, (g, r, i) => Drift(g, At(-14, 70), 100, 50, (i - 27) / 8.0, 7, 21));
        return last;
    }

    // 22 frames over 0.55 s (25 ms each). A shadow until 0.40 s = frame 16, exactly as long as nothing can hurt him.
    static FunkyPose[] ShadowGlide()
    {
        var wrap = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -4; p.HipY = -20; p.Lean = 40; Feet(p, -15, 0, 14, 7, 0, 0); p.HNX = 16; p.HNY = 5; p.HFX = 13; p.HFY = 2; p.HeadRot = 14; p.Hat = 10; p.HatY = -2; p.Drag = 6; p.Tail = 200; p.Bend = 10; p.Curl = 40; });
        var fly = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -8; p.HipY = -40; p.Lean = 80; Legs(p, -29, -3, -28, 3, 86, 84); p.HNX = -21; p.HNY = -8; p.EN = 1; p.HFX = -18; p.HFY = -14; p.EF = 1; p.HeadRot = -44; p.HeadX = 2; p.HatY = -1; p.Hat = 4; p.Drag = 9; p.Lift = 2; p.Saya = 32; p.Tail = 186; p.Bend = 0; p.Curl = 14; });
        var land = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -4; p.HipY = -24; p.Lean = 12; Feet(p, -14, 0, 14, 9, 0, 0); p.HNX = -16; p.HNY = 10; p.HFX = 15; p.HFY = 5; p.HeadRot = 4; p.Drag = 5; p.Lift = 4; p.HatY = 1; p.Tail = 200; p.Bend = 30; p.Curl = 60; });
        var brush = Stand.With(p => { p.FarHandOnHilt = false; p.HipY = -28; p.Lean = -2; p.HNX = -4; p.HNY = 20; p.HFX = -4; p.HFY = 1; p.EF = 1; p.HeadRot = -4; p.Face = FunkyFace.Smirk; });
        var a = Play(22, (0, wrap), (2, fly), (14, fly.With(p => { p.HipX = -6; p.Drag = 11; p.Curl = -20; p.HipY = -41; })), (17, land), (19, brush), (21, Stand));
        for (int i = 2; i < 15; i++) { double t = i / 6.0; a[i].HipY += Sin(t) * 1.5; a[i].NY += Sin(t) * 1.5 + Sin(t - .2) * 2; a[i].FY += Sin(t) * 1.5 + Sin(t - .3) * 2; a[i].Bend += Sin(t - .3) * 16; a[i].HNY += Sin(t) * 3; a[i].HFY += Sin(t + .1) * 3; }
        Dress(a, 1, 16, (g, r, i) => { if (i is 1 or 16) Plumes(g, r, r.OnBody(-5, -16), r.OnBody(-5, 0), 196, 168, 34, 5, 2.8); }, (g, r, i) => Umbra(g, r, i));
        Dress(a, 14, 21, null, (g, r, i) => Drift(g, At(-24, 48), 76, 34, (i - 13) / 9.0, 6, 30));
        return a;
    }
    static readonly Ramp Gloom = new(OwlK, OwlK, OwlN, Rgba.Hex("423063"), OwlP), GloomFar = new(OwlK, OwlK, Rgba.Hex("1D1630"), OwlN, Rgba.Hex("423063"));
    /// <summary>Everything about him turns to night. Head and shoulders stay, the rest of him is long feathers in the wind. On the first and last frame the night only reaches up to his head.</summary>
    static void Umbra(Fig g, FunkyRig r, int i)
    {
        Rgba Hue(Rgba c) { int l = c.R * 3 + c.G * 5 + c.B * 2; return l < 420 ? OwlK : l < 1050 ? OwlN : l < 1650 ? Rgba.Hex("423063") : OwlP; }
        bool half = i is 1 or 16; var man = new PixelCanvas(g.W, g.H); Array.Copy(g.C.Px, man.Px, man.Px.Length); Pt hip = r.Hip, up = r.Neck - r.Hip; up *= 1 / up.Length; var night = man;
        if (!half)
        {
            // rows of feathers from far to near, each with its own slow wave
            var f = new Fig(g.W, g.H); (double at, double side, double deg, double len, int row)[] quills = { (17, -9, 204, 46, 0), (15, 9, 164, 42, 0), (12, -8, 196, 58, 0), (9, 8, 170, 54, 0), (14, -7, 190, 52, 1), (12, 7, 175, 48, 1), (7, -4, 186, 66, 1), (6, 4, 179, 62, 1), (10, 0, 183, 56, 1), (3, 1, 181, 70, 1) };
            for (int k = 0; k < quills.Length; k++)
            {
                var (at, side, deg, len, row) = quills[k]; double w = Sin(i / 7.0 - k * .13) * 7; Pt a = hip + up * at + new Pt(-up.Y, up.X) * side, m = a + Dir(deg + w * .4, len * .5), e = m + Dir(deg + w * 1.8, len * .5), cut = Mix(m, e, .45);
                f.Add(Mat.Cloth, OwlK, t => { t.Ribbon(new[] { a, m, e }, 1.6, 3.4, 3, .3).Form(row == 0 ? GloomFar : Gloom, 1, 1); t.Stroke(row == 0 ? OwlN : OwlP, a, m, Mix(m, e, .8)); t.Cut(new[] { cut, cut + Dir(deg + w + 40, 5), cut + Dir(deg + w + 62, 5) }); });
            }
            night = f.C; for (int y = 0; y < g.H; y++) for (int x = 0; x < g.W; x++) { Pt q = new Pt(x + .5, y + .5) - hip; if (man.Get(x, y).A > 0 && q.X * up.X + q.Y * up.Y > 7 + (y % 4 < 2 ? 2 : 0)) night.Set(x, y, Hue(man.Get(x, y))); }
            g.C.Fill(Rgba.Clear);
        }
        double edge = r.HeadAt.X - 4;
        for (int y = 0; y < g.H; y++) for (int x = 0; x < g.W; x++)
        {
            Rgba c = night.Get(x, y); if (c.A == 0 || half && x + (y % 6 < 3 ? 3 : 0) > edge) continue; bool top = night.Get(x, y - 1).A == 0, back = night.Get(x - 1, y).A == 0;
            g.C.Set(x, y, top ? (x + i * 5) % 11 < 2 ? OwlM : OwlV : back ? OwlP : half ? Hue(c) : c);
        }
        if (!half) foreach (double s in new[] { .5, 6.5 }) { Pt e = r.OnHead(s, -8.5); foreach (var (dx, dy, k) in new[] { (0, 0, OwlM), (1, 0, OwlM), (0, 1, OwlV), (-1, 1, OwlV), (2, -1, OwlV) }) g.C.Set((int)e.X + dx, (int)e.Y + dy, k); }
        for (int k = 0; k < 7; k++) { double t = ((k * 37 + i * 11) % 60) / 60.0; Fluff(g, At(-34 - t * 44, 22 + (k * 23 + 7) % 46 + Math.Sin(t * 6 + k) * 3), 180 + (k % 3 - 1) * 24, 3 + k % 2, k % 4 == 0 ? Mag : k % 2 == 0 ? OwlV : OwlP); }
    }
}

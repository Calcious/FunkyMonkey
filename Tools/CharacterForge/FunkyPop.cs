using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// What Funky learned from Electro Pop Flamingo: Docs/Production/19-electro-pop-flamingo.md. Up on his toes, always turning, never where he was. Feet and tail do the hitting, the sword catches the light.
/// Frame k of n starts at k / n * length, and the counts put that on the hits. No clip has more than 42 frames: a strip must stay under 8192 pixels.
/// The game moves him, so everything happens around his feet. Ribbons, rings and explosions come from VfxForge; here are only a blade of light along the shin, thin ribbons and small stars.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba PopP = Rgba.Hex("FF1493"), PopL = Rgba.Hex("FF9AD8"), PopA = Rgba.Hex("35E6FF"), PopG = Rgba.Hex("FFD700"), PopV = Rgba.Hex("A020F0"), PopD = Rgba.Hex("5A1280");
    public static readonly string[] PopNames = { "remix_spotlight_step", "remix_flash_dance", "remix_glitter_burst", "remix_star_spin", "remix_supernova_finale", "spotlight_step" };

    static IEnumerable<(string Name, int Fps, FunkyPose[] Poses)> PopPoses()
    {
        yield return (PopNames[0], 50, SideKick()); yield return (PopNames[1], 50, FlashDance()); yield return (PopNames[2], 50, GlitterBurst());
        yield return (PopNames[3], 34, StarSpin()); yield return (PopNames[4], 38, Supernova()); yield return (PopNames[5], 40, IntoTheLight());
    }
    public static IEnumerable<Clip> Pop(FunkyLook look) => PopPoses().Select(c => Render(look, c.Name, c.Fps, false, c.Poses));
    static readonly Dictionary<string, int[]> Beats = new() { [PopNames[0]] = new[] { 8 }, [PopNames[1]] = new[] { 5, 11, 18, 28 }, [PopNames[2]] = new[] { 9, 23 }, [PopNames[3]] = new[] { 4, 9, 14, 19, 24, 29 }, [PopNames[4]] = new[] { 27, 32 }, [PopNames[5]] = new[] { 12, 16 } };
    public static void MarkBeats() { foreach (var t in Beats) Contacts[t.Key] = t.Value; }
    /// <summary>Sword point and both feet on every marked frame, in units from the feet.</summary>
    public static IEnumerable<string> BeatSpots()
    {
        string U(Pt q) => $"({(q.X - CX) / 32:0.00}, {(G - q.Y) / 32:0.00})";
        foreach (var c in PopPoses()) foreach (int k in Beats[c.Name]) { var s = FunkyRig.Limbs(c.Poses[k]); yield return $"{c.Name} frame {k}/{c.Poses.Length}: tip {U(s.Tip)} near foot {U(s.Near)} far foot {U(s.Far)} tail {U(s.Tail)}"; }
    }

    // ---- light ----
    /// <summary>Five-pointed star, r pixels from the middle to a point. Small ones are placed by hand.</summary>
    static void Star5(Fig g, Pt c, double r, Rgba k, Rgba core, double deg = 0, bool behind = false)
    {
        var q = new List<Pt>(); for (int i = 0; i < 10; i++) q.Add(c + Dir(-90 + deg + i * 36, i % 2 == 0 ? r : r * .42)); var t = new PixelCanvas(g.W, g.H); t.Poly(q, k); if (r > 3) t.Ellipse(c, r * .34, r * .34, core);
        for (int y = 2; y < G - 1; y++) for (int x = 2; x < g.W - 2; x++) if (t.Get(x, y).A > 0 && (!behind || g.C.Get(x, y).A == 0)) { g.C.Set(x, y, t.Get(x, y)); g.M[y * g.W + x] = Mat.Fx; }
    }
    /// <summary>Glitter: single pixels, crosses and a few small stars, blinking in turns. t runs from 0 to 1 while it spreads.</summary>
    static void Glitter(Fig g, Pt c, double rx, double ry, double t, int n, int seed, int blink)
    {
        var r = new Random(seed * 7919 + 5);
        for (int i = 0; i < n; i++)
        {
            double a = r.NextDouble() * 360, far = .45 + .55 * r.NextDouble(), d = far * (1 - (1 - t) * (1 - t)); Pt q = c + new Pt(Math.Cos(a * Math.PI / 180) * rx * d, Math.Sin(a * Math.PI / 180) * ry * d + t * t * 7); if ((i + blink) % 3 == 0 || q.Y > G - 4 || q.X < 5 || q.X > g.W - 5 || q.Y < 5) continue;
            Rgba k = (i % 5) switch { 0 => PopG, 1 => PopP, 2 => PopA, 3 => PopL, _ => White }; Dab(g, q, k); if ((i + blink) % 3 == 1 && t < .8) foreach (var (x, y) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) Dab(g, q + new Pt(x, y), i % 5 == 4 ? PopL : k);
        }
    }
    /// <summary>The blade of light along the shin, borrowed from the flamingo: from the knee past the toes.</summary>
    static void ShinBlade(Fig g, FunkyRig r, bool far, double k = 1, bool under = false)
    {
        Pt a = far ? r.KnF : r.KnN, b = far ? r.AnF : r.AnN, u = b - a; u *= 1 / Math.Max(1, u.Length); Pt n = new(-u.Y, u.X); if (n.Y > 0 != under) n *= -1;
        for (double s = 1; s < 16 + 17 * k; s += .5) { double w = s < 5 ? s / 5 : Math.Max(.3, (16 + 17 * k - s) / (11 + 17 * k)); Pt q = a + u * s + n * 4.2; for (double o = -1.6 * w; o <= 1.6 * w; o += .5) { int x = (int)Math.Floor((q + n * o).X), y = (int)Math.Floor((q + n * o).Y); if (x < 2 || y < 2 || x > g.W - 3 || y > G - 2) continue; g.C.Set(x, y, Math.Abs(o) < .6 ? White : s < 12 ? PopP : s < 22 ? PopL : PopA); g.M[y * g.W + x] = Mat.Fx; } }
    }
    /// <summary>Thin ribbon along the way a foot, the tail or the sword came over the last frames. Two colors twisted round each other.</summary>
    static void Silk(Fig g, FunkyPose[] all, int i, int back, Func<(Pt Tip, Pt Near, Pt Far, Pt Tail), Pt> what, double w = 2, bool swap = false)
    {
        var p = new List<Pt>(); for (int k = Math.Max(0, i - back); k <= i; k++) { Pt t = what(FunkyRig.Limbs(all[k])); p.Add(all[i].Flip ? t with { X = FunkyRig.Width - t.X } : t); }
        if (p.Count < 2) return; var c = Curve(p, 16);
        for (int s = 0; s + 1 < c.Count; s++) { double t = (double)s / c.Count, tw = Math.Sin(t * 9 + i * .5); Pt u = c[s + 1] - c[s]; u *= 1 / Math.Max(.01, u.Length); Pt n = new(-u.Y, u.X); for (double q = 0; q < 1; q += .25) for (double o = -w * t; o <= w * t; o += .5) Dab(g, Mix(c[s], c[s + 1], q) + n * o, t > .85 ? White : (o < tw * w * .5) != swap ? PopP : PopA); }
    }
    static Pt NearToe((Pt Tip, Pt Near, Pt Far, Pt Tail) s) => s.Near;
    static Pt FarToe((Pt Tip, Pt Near, Pt Far, Pt Tail) s) => s.Far;
    static Pt TailEnd((Pt Tip, Pt Near, Pt Far, Pt Tail) s) => s.Tail;
    static Pt BladeEnd((Pt Tip, Pt Near, Pt Far, Pt Tail) s) => s.Tip;

    /// <summary>Turns him round his own axis. Yaw 0 faces the enemy, 90 shows his back, 180 looks away, 270 faces us. Sideways distances shrink with the turn.</summary>
    static FunkyPose Yaw(FunkyPose a, double yaw) => a.With(p =>
    {
        yaw = (yaw % 360 + 360) % 360; double c = Math.Cos(yaw * Math.PI / 180), s = Math.Sin(yaw * Math.PI / 180), w = Math.Max(.3, Math.Abs(c)); p.Flip = a.Flip != c < -.01; p.Back = s > .5;
        p.HNX *= w; p.HFX *= w; p.NX = p.HipX + (p.NX - p.HipX) * w; p.FX = p.HipX + (p.FX - p.HipX) * w; p.Lean *= w; p.HeadRot *= w; p.Saya += 14 * (1 - w); if (p.Back) { p.Tail = 180 - p.Tail; p.Bend *= -1; p.Curl *= -1; p.SwordFront = !p.SwordFront; }
    });

    /// <summary>Index finger to the sky, hip out: the only pose anybody needs on a dance floor.</summary>
    static readonly FunkyPose Disco = Ready.With(p => { p.HipX = 2; p.HipY = -28; p.Lean = -12; Feet(p, -11, 0, 0, 12, 2, 24); p.HNX = -14; p.HNY = 15; p.EN = 1; p.Sword = 158; p.SwordFront = false; p.HFX = 17; p.HFY = -18; p.EF = 1; p.HeadRot = -4; p.Hat = -4; p.Tail = 176; p.Bend = 60; p.Curl = 130; p.Face = FunkyFace.Smirk; });
    static void Finger(Fig g, FunkyRig r) { Pt h = r.HaF; foreach (var (x, y, k) in new[] { (0, -3, FunkyLook.Skin.Light), (0, -4, FunkyLook.Skin.Light), (0, -5, FunkyLook.Skin.Hi), (-1, -3, FunkyLook.Ink), (1, -3, FunkyLook.Ink), (-1, -4, FunkyLook.Ink), (1, -4, FunkyLook.Ink), (-1, -5, FunkyLook.Ink), (1, -5, FunkyLook.Ink), (0, -6, FunkyLook.Ink) }) g.C.Set((int)Math.Floor(h.X) + x, (int)Math.Floor(h.Y) + y, k); }

    // 21 frames over 0.42 s (20 ms each); the kick lands at 0.16 s = frame 8 and stays out.
    // Cross step, his back for a blink, knee up to the chin, and then foot and sword arrive in one line.
    static FunkyPose[] SideKick()
    {
        var cross = Rdy(p => { p.HipX = -2; p.HipY = -25; p.Lean = 16; Feet(p, 9, 2, 26, -6, 3, 30); p.HNX = -9; p.HNY = 13; p.Sword = 196; p.SwordFront = false; p.HFX = 15; p.HFY = 5; p.HeadRot = -4; p.Hat = 6; p.Tail = 200; p.Bend = 30; p.Curl = 100; });
        var spin = Rdy(p => { p.HipX = 0; p.HipY = -30; p.Lean = 4; Feet(p, -5, 2, 40, 5, 6, 40); p.HNX = -10; p.HNY = 8; p.Sword = 168; p.Blade = .7; p.HFX = 11; p.HFY = 9; p.Drag = -8; p.Lift = 7; p.HatY = 2; p.Tail = 165; p.Bend = 40; p.Curl = 60; });
        var tuck = Rdy(p => { p.HipX = -4; p.HipY = -29; p.Lean = -22; p.FootTop = true; p.NX = 10; p.NY = -27; p.NR = -10; p.FX = 0; p.FR = 0; p.HNX = 8; p.HNY = 4; p.Sword = -80; p.HFX = -17; p.HFY = 4; p.EF = 1; p.HeadRot = 10; p.Hat = 4; p.Drag = 5; p.Lift = 4; p.Tail = 200; p.Bend = 20; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        var kick = Rdy(p => { p.HipX = -6; p.HipY = -29; p.Lean = -56; p.NX = 25; p.NY = -33; p.NR = -10; p.FX = 1; p.FY = 0; p.FR = 0; p.KneeF = -1; p.HNX = 24; p.HNY = -8; p.EN = 1; p.Sword = -7; p.HFX = -18; p.HFY = 14; p.EF = 1; p.PalmF = true; p.Palmed = -100; p.HeadRot = 26; p.HeadX = 1; p.Hat = 4; p.HatY = 2; p.Drag = 8; p.Lift = 3; p.Saya = 52; p.Tail = 214; p.Bend = -24; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        var hold = kick.With(p => { p.HipX = -4; p.Lean = -60; p.NX = 27; p.NY = -35; p.NR = -6; p.HNY = -9; p.HatY = 0; p.Drag = 2; p.Lift = 0; p.Curl = 110; p.Face = FunkyFace.Smirk; });
        var a = Play(21, (0, cross), (2, spin), (3, spin), (5, tuck), (6, tuck.With(p => { p.HipX = -6; p.NY = -29; })), (8, kick), (9, kick.With(p => { p.HipX = -4; p.NX = 27; })), (13, hold), (15, tuck.With(p => { p.Lean = -10; p.HipY = -28; p.NY = -14; p.NX = 9; p.FootTop = false; })), (17, Disco), (18, Disco.With(p => { p.HeadRot = 6; p.Hat = -4; })), (20, Ready));
        a[2] = Yaw(spin, 60); a[3] = Yaw(spin, 110); a[4] = Yaw(tuck.With(p => { p.FootTop = false; p.NY = -18; }), 320); a[4].Back = false;
        a[7] = FunkyPose.Mix(tuck, kick, .72);
        Dress(a, 8, 13, null, (g, r, i) => { ShinBlade(g, r, false, i < 10 ? 1 : 1 - (i - 9) * .22, true); if (i == 8) Silk(g, a, 8, 2, NearToe, 2.5); if (i < 11) { g.Glint(r.Tip, i == 8 ? 8 : i == 9 ? 6 : 3, White, i % 2 == 0 ? PopP : PopA); } });
        Dress(a, 17, 18, null, (g, r, i) => { Finger(g, r); g.Glint(r.HaF + new Pt(0, -10), i == 17 ? 4 : 2, White, PopG); });
        return a;
    }

    // 35 frames over 0.70 s (20 ms each); kicks at 0.10 s (left foot, low), 0.22 s (left foot again, over his own hat), 0.36 s (right foot, off one hand) and 0.56 s (tail) = frames 5, 11, 18 and 28.
    static FunkyPose[] FlashDance()
    {
        void Arms(FunkyPose p, double nx, double ny, double sword, double fx, double fy) { p.HNX = nx; p.HNY = ny; p.Sword = sword; p.HFX = fx; p.HFY = fy; }
        var step = Rdy(p => { p.HipX = -5; p.HipY = -26; p.Lean = 14; Feet(p, -6, 0, 0, -13, 8, 60); Arms(p, -12, 14, 176, 15, 6); p.SwordFront = false; p.HeadRot = 0; p.Tail = 200; p.Bend = 30; p.Curl = 100; p.Face = FunkyFace.Smirk; });
        var one = Rdy(p => { p.HipX = -4; p.HipY = -29; p.Lean = -14; Feet(p, -5, 1, 14, 25, 14, -8); p.KneeF = -1; Arms(p, -23, 2, 186, 20, -9); p.SwordFront = false; p.EN = 1; p.EF = -1; p.PalmF = true; p.Palmed = 40; p.HeadRot = 4; p.Hat = 4; p.HatY = 1; p.Drag = 5; p.Lift = 2; p.Tail = 196; p.Bend = 30; p.Curl = 40; p.Face = FunkyFace.Smirk; });
        var fold = one.With(p => { p.HipY = -26; p.Lean = 4; Feet(p, -5, 0, 0, 6, 20, 40); Arms(p, -14, 14, 150, 13, 4); p.PalmF = false; p.Lift = 0; });
        var two = Rdy(p => { p.HipX = -4; p.HipY = -35; p.OffY = -2; p.Lean = -26; Feet(p, -9, 6, 58, 12, 61, -72); p.NY = -7; p.KneeF = 1; Arms(p, -17, 16, 142, -18, -8); p.SwordFront = false; p.EF = 1; p.PalmF = true; p.Palmed = -40; p.HeadRot = 4; p.Hat = -10; p.HatY = 3; p.Drag = 3; p.Lift = -6; p.Tail = 216; p.Bend = -20; p.Curl = 60; p.Face = FunkyFace.Cackle; });
        var down = Rdy(p => { p.HipX = -2; p.HipY = -22; p.Lean = 26; Feet(p, -12, 3, 30, 9, 0, 0); Arms(p, 12, 12, 40, 14, 15); p.HeadRot = 0; p.Drag = -5; p.Lift = 6; p.HatY = 2; p.Tail = 200; p.Bend = 40; p.Curl = 60; });
        var three = Rdy(p => { p.HipX = 0; p.HipY = -24; p.Lean = -76; p.NX = 27; p.NY = -38; p.NR = -34; p.KneeN = -1; p.FX = 8; p.FY = 0; p.FR = 0; p.KneeF = -1; p.FPlant = true; p.EF = -1; Arms(p, -14, -20, -128, -25, 0); p.EN = 1; p.HeadRot = 20; p.HeadX = -2; p.Hat = 0; p.HatY = 1; p.Drag = 2; p.Lift = 9; p.Saya = 76; p.Tail = 158; p.Bend = 30; p.Curl = 70; p.Face = FunkyFace.Fierce; });
        var over = Rdy(p => { p.HipX = 0; p.HipY = -27; p.Lean = -30; Feet(p, 10, 14, 0, 2, 0, 0); Arms(p, -14, 6, 200, -19, 4); p.HeadRot = 14; p.Lift = 6; p.HatY = 3; p.Drag = 3; p.Tail = 230; p.Bend = 30; p.Curl = 40; });
        // back to the audience, hand on the hip, and only the tail is looking for trouble
        var wind = Rdy(p => { p.Flip = true; p.HipX = -2; p.HipY = -25; p.Lean = 20; Feet(p, -7, 0, 0, 8, 2, 20); Arms(p, 13, 13, 50, 14, 8); p.LookBack = true; p.HeadRot = -4; p.Hat = -6; p.Tail = 262; p.Bend = 60; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        var whip = wind.With(p => { p.HipX = -7; p.HipY = -28; p.Lean = 24; Feet(p, -5, 0, 0, 9, 5, 34); Arms(p, -7, 13, 108, 13, -20); p.EN = 1; p.EF = -1; p.SwordFront = false; p.HeadRot = -8; p.Hat = 6; p.HatY = 1; p.Drag = -5; p.Lift = 6; p.Saya = 44; p.Tail = 190; p.Bend = 4; p.Curl = -14; p.Face = FunkyFace.Cackle; });
        var a = Play(35, (0, step), (2, step.With(p => { p.HipX = -4; p.HipY = -28; Feet(p, -6, 1, 10, 4, 14, 40); })), (5, one), (7, one.With(p => { p.HipX = -3; p.FX = 26; p.FY = -16; })), (9, fold), (11, two), (13, two.With(p => { p.HipY = -36; p.HeadRot = 0; p.HatY = 5; p.FX = 10; })), (15, down), (16, down), (18, three), (20, three.With(p => { p.NX = 18; p.NY = -48; p.NR = -60; p.HipY = -25; p.HatY = 3; })), (22, over), (23, over), (25, wind), (26, wind.With(p => { p.HipX = 0; p.Tail = 250; p.Bend = 100; p.Curl = 150; })), (28, whip), (31, whip.With(p => { p.HipX = -5; p.HeadRot = 0; p.Hat = -4; p.Curl = 30; p.Bend = 24; })), (32, whip), (34, Ready));
        a[15] = Yaw(down, 90); a[16] = Yaw(down, 200); a[23] = Yaw(over.With(p => { p.HipY = -28; p.NY = 0; p.NX = -4; p.Lean = 0; }), 60); a[24] = Yaw(down.With(p => { p.Lean = 8; p.HipY = -27; }), 120); a[32] = Yaw(down.With(p => { p.HipY = -27; p.Lean = 6; }), 90);
        a[33] = FunkyPose.Mix(down, Ready, .6);
        Dress(a, 5, 7, null, (g, r, i) => { ShinBlade(g, r, true, i == 5 ? .8 : .4); if (i < 7) Silk(g, a, 5, 3, FarToe, 2.2); });
        Dress(a, 11, 13, null, (g, r, i) => { ShinBlade(g, r, true, i == 11 ? .6 : .3, true); if (i < 13) Silk(g, a, 11, 2, FarToe, 2.4, true); });
        Dress(a, 18, 20, null, (g, r, i) => { ShinBlade(g, r, false, i == 18 ? .8 : .4); if (i < 20) Silk(g, a, 18, 1, NearToe, 2.4); });
        Dress(a, 28, 30, null, (g, r, i) => { if (i < 30) Silk(g, a, 28, 2, TailEnd, 2.4, true); g.Glint(r.TailTip, i == 28 ? 6 : 3, White, i % 2 == 0 ? PopA : PopP); });
        return a;
    }

    // 36 frames over 0.72 s (20 ms each); the ring at 0.18 s = frame 9 (leg whips out), everything goes off at 0.46 s = frame 23.
    // A spinning top: one toe on the floor, both hands on the sword over his head, the hat climbing up the blade the faster it gets. Then a dead stop.
    static FunkyPose[] GlitterBurst()
    {
        var prep = Rdy(p => { p.HipX = -3; p.HipY = -21; p.Lean = 12; Feet(p, -13, 0, 0, 9, 0, 0); p.HNX = 10; p.HNY = 15; p.Sword = 20; p.HFX = -14; p.HFY = 8; p.EF = 1; p.HeadRot = 10; p.Hat = 6; p.Tail = 200; p.Bend = 40; p.Curl = 120; });
        FunkyPose Top(double yaw, double leg, double hat) => Yaw(Rdy(p =>
        {
            p.HipX = 0; p.HipY = -36; p.Lean = 0; p.FX = 0; p.FY = -4; p.FR = 82; p.NX = 1 + 30 * leg; p.NY = -15 - 21 * leg; p.NR = 60 - 60 * leg; p.TwoHands = true; p.HNX = 6; p.HNY = -22; p.EN = 1; p.EF = -1; p.Sword = -90; p.SwordFront = false; p.HeadRot = 0; p.Hat = -5 + 3 * Math.Sin(yaw * .05); p.HatY = hat;
            p.Drag = 3; p.Lift = 8 + 3 * leg; p.Saya = 14; p.Tail = 168; p.Bend = 50; p.Curl = 60;
        }), yaw);
        var burst = Rdy(p => { p.HipX = 0; p.HipY = -36; p.Lean = -8; p.FX = 1; p.FY = -4; p.FR = 80; p.NX = -25; p.NY = -22; p.NR = 150; p.KneeN = 1; p.HNX = -14; p.HNY = -20; p.EN = 1; p.Sword = -112; p.SwordFront = false; p.HFX = 23; p.HFY = -9; p.EF = -1; p.PalmF = true; p.Palmed = 60; p.HeadRot = -8; p.Hat = -6; p.HatY = 15; p.Lift = 7; p.Tail = 200; p.Bend = -30; p.Curl = -50; p.Saya = 40; p.Face = FunkyFace.Cackle; });
        var land = Rdy(p => { p.HipX = -2; p.HipY = -24; p.Lean = 12; Feet(p, -16, 0, 14, 9, 0, 0); p.HNX = -16; p.HNY = 10; p.Sword = 160; p.SwordFront = false; p.HFX = 16; p.HFY = 6; p.HeadRot = 10; p.Hat = 8; p.HatY = -2; p.Lift = 5; p.Tail = 205; p.Face = FunkyFace.Smirk; });
        var a = Play(36, (0, prep), (2, prep.With(p => { p.HipY = -18; p.HFX = 14; p.HNX = -8; p.HNY = 16; p.Sword = 170; p.SwordFront = false; })), (23, burst), (25, burst.With(p => { p.HatY = 18; p.Lean = -10; })), (29, burst.With(p => { p.HatY = 9; p.HipY = -35; p.Curl = 0; p.Lift = 2; })), (31, land), (33, land.With(p => { p.HeadRot = 0; p.Hat = -4; p.HatY = 0; p.Lift = -2; })), (35, Ready));
        // turns: slow into the ring, then three frames a half turn, always landing on the enemy's side
        for (int i = 3; i < 23; i++) { double yaw = i <= 9 ? (i - 9) * 45 : (i - 9) * 51.43 + (i - 9) * 0; double leg = i is 9 ? 1 : i is 8 or 10 ? .8 : i is 11 ? .4 : 0; a[i] = Top(yaw, leg, i < 10 ? 0 : (i - 9) * 1.1); }
        Dress(a, 8, 11, null, (g, r, i) => { if (i is 9 or 10) ShinBlade(g, r, false, i == 9 ? .8 : .4); });
        Dress(a, 11, 22, (g, r, i) => { for (int k = 0; k < 9; k++) { double q = i * 51 + k * 40, h = 8 + k * 11, w = 13 + 16 * Math.Abs(Math.Sin(k * .7 + 1)) * (1 - (i - 11) / 30.0), x = Math.Cos(q * Math.PI / 180); if ((k + i) % 4 != 0) g.Glint(At(x * w, h), (k + i) % 3 == 0 ? 2 : 1, White, k % 3 == 0 ? PopG : k % 3 == 1 ? PopP : PopA); } }, null);
        Dress(a, 23, 31, (g, r, i) => { if (i < 26) for (int k = 0; k < 12; k++) for (double s = 24 + (i - 23) * 8; s < 40 + (i - 23) * 5 + k % 3 * 5; s++) Dab(g, At(1, 46) + Dir(k * 30 + 8, s), s % 7 < 1 ? White : k % 2 == 0 ? PopP : PopG); }, (g, r, i) => { Glitter(g, At(1, 46), 70, 52, .35 + (i - 23) / 12.0, 34, 4, i); if (i < 27) g.Glint(r.Tip, 6 - (i - 23), White, PopL); });
        return a;
    }

    // 39 frames over 1.15 s (29.5 ms each); hits at 0.12 s and every 0.15 s after it = frames 4, 9, 14, 19, 24 and 29.
    // Two rounds flat on his back with the hat turning on his toes, then the whole man is a five-pointed star rolling through the air. The sword passes the front, half a turn later the foot does.
    static FunkyPose[] StarSpin()
    {
        FunkyPose Floor(bool flip, bool wide, double knee) => Rdy(p =>
        {
            p.Flip = flip; p.FootTop = true; p.HipX = 4; p.HipY = -9; p.Lean = -97; p.HeadRot = -66; p.HeadY = -5; p.HatOff = true; Legs(p, wide ? 27 : 13, wide ? -13 : -25, wide ? 2 : -2, wide ? -30 : -30, wide ? -30 : -70, -80); p.KneeN = -1; p.KneeF = 1;
            p.HNX = wide ? 24 : 12; p.HNY = wide ? -5 : -14; p.EN = 1; p.Sword = wide ? -8 : -50; p.HFX = -9; p.HFY = -20; p.EF = -1; p.Lift = 6; p.Drag = -2; p.Saya = 96; p.Tail = 320 + knee; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Cackle;
        });
        // the star: head, two arms, two legs, 72 degrees apart
        FunkyPose Star(double roll, double up) => Spin(Rdy(p =>
        {
            p.HipX = 0; p.HipY = -29; p.Lean = 0; Legs(p, -18, 24, 20, 23, 128, 46); p.KneeN = 1; p.KneeF = -1; p.HNX = 18; p.HNY = -8; p.EN = 1; p.Sword = -16; p.Blade = .92; p.HFX = -21; p.HFY = -6; p.EF = 1; p.PalmF = true; p.Palmed = -80; p.HeadRot = 0; p.Hat = -5; p.HatY = -1; p.Lift = 5; p.Drag = 2; p.Saya = 14; p.Tail = 196; p.Bend = 30; p.Curl = 50; p.Face = FunkyFace.Cackle;
        }), roll, -3, up);
        // clockwise; sword level in front at 16 degrees, the near foot (it points at 128) level in front at 226
        double Roll(int i) { int n = i - 14; int turn = (int)Math.Floor(n / 10.0), m = n - turn * 10; return turn * 360 + (m <= 5 ? 16 + m * 42 : 226 + (m - 5) * 30); }
        double Up(int i) => 10 + 8 * Math.Sin(Math.Clamp((i - 9) / 21.0, 0, 1) * Math.PI);
        var drop = Rdy(p => { p.HipX = 0; p.HipY = -13; p.Lean = -38; Feet(p, 14, 12, -20, 9, 0, 0); p.HNX = 16; p.HNY = -4; p.Sword = -40; p.HFX = -18; p.HFY = 14; p.HeadRot = 10; p.HatY = 4; p.Lift = 9; p.Tail = 200; p.Bend = 10; p.Curl = 60; p.Face = FunkyFace.Cackle; });
        var open = Spread.With(p => { p.Drawn = true; p.HNX = -19; p.HNY = -12; p.EN = 1; p.Sword = 200; p.SwordFront = false; p.HFX = 14; p.HFY = -20; p.EF = -1; p.Lift = 6; p.HatY = 5; p.HeadRot = 4; p.Face = FunkyFace.Smirk; });
        var land = Rdy(p => { p.HipX = -3; p.HipY = -16; p.Lean = 26; Feet(p, -20, 0, 20, 12, 0, 0); p.HNX = -18; p.HNY = 6; p.Sword = 184; p.SwordFront = false; p.HFX = 18; p.HFY = -12; p.EF = -1; p.PalmF = true; p.Palmed = 30; p.HeadRot = -8; p.Hat = -6; p.HatY = 5; p.Lift = 8; p.Tail = 230; p.Face = FunkyFace.Smirk; });
        var a = new FunkyPose[39]; a[0] = Rdy(p => { p.HipX = -4; p.HipY = -19; p.Lean = 22; p.HNX = -12; p.HNY = 12; p.Sword = 180; p.SwordFront = false; p.HFX = 14; p.HFY = 4; p.HeadRot = 0; }); a[1] = drop;
        a[2] = Floor(true, true, 10); a[3] = Floor(true, false, 30); a[4] = Floor(false, true, 0); a[5] = Floor(false, false, 30); a[6] = Floor(true, true, -10); a[7] = Floor(true, false, 20);
        for (int i = 8; i <= 32; i++) a[i] = Star(Roll(i), Up(i)); a[8] = Star(Roll(8), 4);
        a[33] = open; a[34] = open.With(p => { p.HatY = 7; p.Lift = 9; p.HNY = -8; }); a[35] = land; a[36] = land.With(p => { p.HatY = 0; p.Hat = 6; p.Lift = -2; p.HeadRot = 4; }); a[37] = FunkyPose.Mix(land, Ready, .6).With(p => p.HatY = 0); a[38] = Ready;
        Dress(a, 2, 7, (g, r, i) => r.Look.Hat(g, r.AnF + new Pt(1, -11), (i % 3 - 1) * 9), null);
        foreach (int k in new[] { 4, 14, 24 }) Dress(a, k, k + 1, null, (g, r, i) => { if (i == k) g.Glint(r.Tip, 6, White, PopP); if (k > 4) Silk(g, a, i, 2, BladeEnd, 2.2); });
        foreach (int k in new[] { 9, 19, 29 }) Dress(a, k, k + 1, null, (g, r, i) => { if (i == k) ShinBlade(g, r, false, .5); if (k > 9) Silk(g, a, i, 2, NearToe, 2.2, true); });
        Dress(a, 2, 7, (g, r, i) => { for (int k = 0; k < 8; k++) { double q = i * 70 + k * 45, x = Math.Cos(q * Math.PI / 180) * 46, y = Math.Sin(q * Math.PI / 180) * 3; Dab(g, At(x, 5 + y), k % 2 == 0 ? PopP : PopA); Dab(g, At(x - 1, 5 + y), k % 2 == 0 ? PopP : PopA); } }, null);
        Dress(a, 33, 36, null, (g, r, i) => Glitter(g, At(0, 44), 52, 44, .4 + (i - 33) * .15, 14, 8, i));
        return a;
    }

    // 42 frames over 1.10 s (26 ms each); on one knee at 0.72 s = frame 27, the ring of stars at 0.84 s = frame 32.
    // Looks up into the lamp, jumps out of the light, strikes a pose where nobody asked for one, and comes down on one knee like the last note of a show.
    static FunkyPose[] Supernova()
    {
        var look = Rdy(p => { p.HipX = -3; p.HipY = -26; p.Lean = -8; Feet(p, -12, 0, 0, 8, 0, 0); p.HNX = -9; p.HNY = 17; p.Sword = 140; p.SwordFront = false; p.HFX = 9; p.HFY = -13; p.EF = -1; p.HeadRot = -24; p.Hat = -10; p.Tail = 185; p.Bend = 50; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        var sink = Rdy(p => { p.HipX = -5; p.HipY = -12; p.Lean = 34; Feet(p, -14, 0, 10, 8, 0, 0); p.HNX = -18; p.HNY = 10; p.Sword = 190; p.SwordFront = false; p.HFX = -16; p.HFY = 12; p.EF = 1; p.HeadRot = -26; p.Hat = 6; p.HatY = -2; p.Tail = 225; p.Bend = 40; p.Curl = 90; });
        var rocket = Rdy(p => { p.HipX = 0; p.HipY = -38; p.Lean = 4; Legs(p, -4, 30, 1, 30, 84, 80); p.HNX = 9; p.HNY = -23; p.EN = -1; p.Sword = -82; p.SwordFront = false; p.HFX = -4; p.HFY = 22; p.EF = 1; p.HeadRot = -20; p.Hat = 4; p.Lift = -8; p.Tail = 100; p.Bend = 0; p.Curl = 0; p.Saya = 74; });
        // the pose at the top: one knee up, finger to the sky, sword over the shoulder, tail like a treble clef
        var star = Rdy(p => { p.HipX = 1; p.HipY = -37; p.Lean = -16; Legs(p, -13, 27, 15, 10, 70, 30); p.HNX = -13; p.HNY = -4; p.EN = 1; p.Sword = 222; p.SwordFront = false; p.HFX = 17; p.HFY = -18; p.EF = 1; p.HeadRot = 6; p.Hat = -10; p.HatY = 2; p.Lift = 2; p.Drag = -2; p.Saya = 30; p.Tail = 214; p.Bend = 100; p.Curl = -190; p.Face = FunkyFace.Cackle; });
        var axe = Rdy(p => { p.HipX = -2; p.HipY = -36; p.Lean = 10; Legs(p, -15, 13, 11, 21, 80, 30); p.TwoHands = true; p.HNX = -2; p.HNY = -22; p.EN = -1; p.Sword = -128; p.SwordFront = false; p.HeadRot = 10; p.Hat = -8; p.HatY = 5; p.Lift = 13; p.Tail = 262; p.Bend = 0; p.Curl = 10; p.Saya = 6; p.Face = FunkyFace.Fierce; });
        var knee = Rdy(p => { p.HipX = -4; p.HipY = -16; p.Lean = 30; Feet(p, -21, 0, 48, 13, 0, 0); p.HNX = 17; p.HNY = 13; p.EN = 1; p.Sword = 52; p.HFX = -22; p.HFY = -8; p.EF = 1; p.PalmF = true; p.Palmed = -60; p.HeadRot = 22; p.Hat = 6; p.HatY = -1; p.Drag = 3; p.Lift = 12; p.Tail = 246; p.Bend = -10; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        var bow = knee.With(p => { p.HipY = -14; p.HeadRot = 30; p.Hat = 10; p.Lift = 0; p.HFY = -2; p.Tail = 225; p.Curl = 60; });
        var tada = knee.With(p => { p.HipY = -17; p.Lean = -6; p.HNX = -20; p.HNY = -12; p.EN = 1; p.Sword = 212; p.SwordFront = false; p.HFX = 21; p.HFY = -13; p.EF = -1; p.Palmed = 45; p.HeadRot = -12; p.Hat = -12; p.HatY = 5; p.Drag = 0; p.Lift = 4; p.Tail = 196; p.Bend = 60; p.Curl = 140; p.Face = FunkyFace.Cackle; });
        var a = Play(42, (0, look), (2, look.With(p => { p.HeadRot = -28; p.HipY = -27; })), (4, sink), (6, rocket), (8, rocket.With(p => p.HipY = -40)), (14, star), (15, star.With(p => { p.HatY = 5; p.HipX = 2; })), (19, star.With(p => { p.HeadRot = 0; p.HatY = 1; p.Hat = -4; p.Lift = 5; p.Curl = -170; })), (22, axe), (26, axe.With(p => { p.HipY = -37; p.Lift = 16; p.HatY = 8; p.Lean = 16; Legs(p, -14, 16, 12, 22, 70, 20); })), (27, knee), (29, bow), (31, bow), (32, tada), (34, tada.With(p => { p.HatY = 7; p.Lean = -9; })), (37, tada.With(p => { p.HatY = 0; p.Hat = -6; p.Lift = 0; p.Lean = -4; })), (41, Ready));
        for (int i = 9; i < 14; i++) a[i] = Yaw(rocket.With(p => { p.HipY = -38; Legs(p, -5, 26, 4, 18, 80, 60); p.HNX = 12; p.HNY = 4; p.Sword = 60; p.Blade = .7; p.HFX = 12; p.HFY = 6; p.EF = 1; p.HeadRot = 0; p.Lift = 6; p.Drag = 6; p.Tail = 160; p.Bend = 60; p.Curl = 60; }), (i - 14) * 72 + 720);
        a[20] = Spin(Tuck.With(p => { p.Drawn = true; p.TwoHands = true; p.HNX = 14; p.HNY = 9; p.Sword = -50; p.Face = FunkyFace.Fierce; p.HatY = 1; }), 130, 0, 22); a[21] = Spin(Tuck.With(p => { p.Drawn = true; p.TwoHands = true; p.HNX = 12; p.HNY = -4; p.Sword = -80; p.Face = FunkyFace.Fierce; p.HatY = 1; }), 265, 0, 22);
        Dress(a, 5, 8, null, (g, r, i) => { for (int k = 0; k < 5; k++) for (int s = 0; s < 9 + k % 2 * 7; s++) Dab(g, At(-16 + k * 8, 4 + (i - 5) * 5 + s + k % 3 * 4), k % 2 == 0 ? PopG : PopL); });
        Dress(a, 14, 19, (g, r, i) => { double t = i - 14; Star5(g, r.OnBody(2, -12), 52 - Math.Abs(t - 1) * 4, PopD, PopD, 0, true); Star5(g, r.OnBody(2, -12), 46 - Math.Abs(t - 1) * 4, i < 17 ? PopP : PopV, i < 17 ? PopP : PopV); }, (g, r, i) => { Finger(g, r); if (i < 18) g.Glint(r.HaF + new Pt(0, -9), i == 14 ? 6 : 4 - (i - 14) / 2, White, PopG); if (i is 15 or 16) g.Glint(r.OnHead(6, -8), 4, White, PopA); });
        Dress(a, 23, 26, null, (g, r, i) => { for (int k = 0; k < 7; k++) for (int s = 0; s < 12 + k % 3 * 6; s++) if ((s + k) % 6 != 0) Dab(g, At(-20 + k * 7, 46 + (k * 13 + (i - 23) * 11) % 44 + s), k % 3 == 0 ? PopG : k % 3 == 1 ? PopP : PopA); });
        Dress(a, 27, 30, null, (g, r, i) => { if (i < 29) g.Glint(r.Tip with { Y = G - 7 }, i == 27 ? 5 : 3, White, PopG); for (int k = 0; k < 9; k++) { double x = -34 + k * 9 + (k - 4) * (i - 27) * 3; Dab(g, At(x, 3 + (k * 5 + i * 7) % 12), k % 2 == 0 ? PopG : PopL); } });
        Dress(a, 32, 37, null, (g, r, i) => { double t = (i - 32) / 6.0; for (int k = 0; k < 5; k++) { Pt q = At(0, 44) + Dir(-90 + (k - 2) * 38, 46 + t * 14); if (q.X > 8 && q.X < 184 && q.Y > 8 && (i < 35 || (k + i) % 2 == 0)) Star5(g, q, 5 - t * 2.5, k % 2 == 0 ? PopG : PopP, White, i * 9); } });
        return a;
    }

    // 18 frames over 0.45 s (25 ms each). Light from frame 1 to frame 15 (0.40 s), exactly as long as nothing can hurt him; from frame 12 (0.30 s) an attack may follow, so he stands ready there.
    // One and a half turns on tiptoe, thin as a playing card in the middle, and out of it with a snap of the fingers.
    static FunkyPose[] IntoTheLight()
    {
        var tip = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -2; p.HipY = -29; p.Lean = -10; Feet(p, -9, 0, 0, 10, 4, 34); p.HNX = -11; p.HNY = 14; p.HFX = 9; p.HFY = -13; p.EF = -1; p.HeadRot = 14; p.Hat = 10; p.Tail = 180; p.Bend = 50; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        var glide = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = 0; p.HipY = -33; p.Lean = 14; Feet(p, -9, 7, 70, 5, 3, 66); p.HNX = -17; p.HNY = 10; p.HFX = 14; p.HFY = 9; p.HeadRot = 0; p.HatY = 1; p.Drag = 8; p.Lift = 5; p.Tail = 186; p.Bend = 20; p.Curl = 30; p.Saya = 30; });
        var snap = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = 0; p.HipY = -28; p.Lean = -6; Feet(p, -10, 0, 0, 9, 2, 26); p.HNX = 9; p.HNY = 13; p.HFX = 21; p.HFY = -9; p.EF = 1; p.HeadRot = 2; p.Hat = 6; p.HatY = 0; p.Drag = 2; p.Tail = 176; p.Bend = 60; p.Curl = 130; p.Face = FunkyFace.Smirk; });
        var a = Play(18, (0, tip), (2, glide), (10, glide), (12, snap), (14, snap.With(p => { p.HeadRot = -6; p.Hat = -4; p.HipY = -27; })), (17, Stand));
        for (int i = 2; i <= 11; i++) a[i] = Yaw(glide.With(p => { double s = Sin(i / 4.0); p.NY = -4 - 5 * Math.Max(0, s); p.FY = -4 - 5 * Math.Max(0, -s); p.HipY = -33 - Math.Sin((i - 2) / 9.0 * Math.PI) * 4; }), (i - 2) * 60 + 0);
        Dress(a, 1, 15, null, (g, r, i) => Shine(g, i));
        Dress(a, 12, 13, null, (g, r, i) => { Finger(g, r); g.Glint(r.HaF + new Pt(1, -9), i == 12 ? 6 : 3, White, PopG); });
        return a;
    }
    /// <summary>Turns him into light: pink and gold with a pale edge, thin gaps every few rows while he is furthest away. On the first and last frames only the edge glows.</summary>
    static void Shine(Fig g, int i)
    {
        bool full = i is >= 3 and <= 9, half = i is 2 or 10 or 11; var s = new PixelCanvas(g.W, g.H); Array.Copy(g.C.Px, s.Px, s.Px.Length);
        for (int y = 1; y < G; y++) for (int x = 2; x < g.W - 2; x++)
        {
            Rgba c = s.Get(x, y); if (c.A == 0) continue; bool rim = s.Get(x - 1, y).A == 0 || s.Get(x + 1, y).A == 0 || s.Get(x, y - 1).A == 0; int l = c.R * 3 + c.G * 5 + c.B * 2;
            if (rim) { g.C.Set(x, y, full ? (x + y + i * 3) % 9 < 2 ? White : PopA : i < 12 ? PopL : (x + y + i) % 3 == 0 ? PopG : c); continue; }
            if (full && (y + i * 2) % 6 == 0) { g.C.Set(x, y, PopD); continue; }
            Rgba k = l < 420 ? PopD : l < 900 ? PopV : l < 1500 ? PopP : l < 2050 ? PopL : White; if (full) g.C.Set(x, y, k); else if (half && (y + i) % 3 != 0) g.C.Set(x, y, k);
        }
        if (!full) return; for (int k = 0; k < 6; k++) { double t = ((k * 31 + i * 13) % 50) / 50.0; Pt q = At(-14 - t * 46, 10 + (k * 17 + 5) % 62); if (k % 2 == 0) Star5(g, q, 3.4 - t * 1.6, PopG, White, k * 20, true); else for (int d = 0; d < 9 - t * 5; d++) Dab(g, q + new Pt(-d, 0), k % 4 == 1 ? PopP : PopA); }
    }
}

public sealed partial class FunkyRig
{
    /// <summary>Sword point, toes and end of the tail on the screen.</summary>
    public static (Pt Tip, Pt Near, Pt Far, Pt Tail) Limbs(FunkyPose pose)
    {
        var r = new FunkyRig(pose, FunkyLook.Classic); r.Solve(); Pt F(Pt q) => pose.Flip ? q with { X = Width - q.X } : q; return (F(r.Tip), F(r.AnN + Geo.Dir(pose.NR + pose.Roll, 7)), F(r.AnF + Geo.Dir(pose.FR + pose.Roll, 7)), F(r.TailTip));
    }
}

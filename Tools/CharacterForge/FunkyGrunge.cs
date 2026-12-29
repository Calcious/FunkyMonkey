using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// What Funky learned from Kurt Crowbain, played his way: Docs/Production/09-kurt-crowbain.md. Limbo slides, a windmill arm, a tantrum, and a sit-down when it is over.
/// Frame k of n starts at k / n * length, and the counts put that on the hits. The game moves him, so everything happens around his feet.
/// Only torn hairlines, dust and a few chips are painted here. Rings, slabs and echoes come from VfxForge.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba BoneW = Rgba.Hex("E4DCC4"), RustO = Rgba.Hex("B4602D"), Moss = Rgba.Hex("5E6B3A"), Straw = Rgba.Hex("C98A4B"), Fog = Rgba.Hex("8C9690");

    static IEnumerable<(string Name, int Fps, IEnumerable<FunkyPose> Poses)> GrungePoses()
    {
        yield return ("remix_rust_cut", 31, RustCut()); yield return ("remix_feedback", 30, Feedback()); yield return ("remix_broken_chord", 30, BrokenChord());
        yield return ("remix_meltdown", 30, Meltdown()); yield return ("remix_last_encore", 26, LastEncore()); yield return ("shoulder_rush", 31, ShoulderRush());
    }
    public static IEnumerable<Clip> Grunge(FunkyLook look) => GrungePoses().Select(c => Render(look, c.Name, c.Fps, false, c.Poses));

    /// <summary>A worn, broken hairline from an angle to wherever the point of the sword is now. Same idea as Hair, but scratched.</summary>
    static void Rip(Fig g, FunkyRig r, Pt c, double flat, double from, int dir, double w = 4, bool behind = true)
    {
        Pt d = r.Tip - c; d = d with { Y = d.Y / flat }; double to = Math.Atan2(d.Y, d.X) * 180 / Math.PI, R = d.Length + .5; while ((to - from) * dir < 0) to += 360 * dir; while ((to - from) * dir > 360) to -= 360 * dir;
        var o = new Fig(g.W, g.H); o.Smear(c, R, R * flat, 0, from, to, w, BoneW, RustO, Moss);
        for (int y = 0; y < G - 1; y++) for (int x = 1; x < g.W - 1; x++)
        {
            Rgba k = o.C.Get(x, y); if (k.A == 0 || behind && g.C.Get(x, y).A > 0) continue;
            double a = ((Math.Atan2((y - c.Y) / flat, x - c.X) * 180 / Math.PI - from) * dir % 360 + 360) % 360 / Math.Abs(to - from);
            if (a < .14 || a < .75 && (int)(a * 23) % 4 == 1) continue; // torn gaps, none near the blade
            g.C.Set(x, y, k); g.M[y * g.W + x] = Mat.Fx;
        }
    }
    /// <summary>Flakes of rust and grit thrown from a point.</summary>
    static void Grit(Fig g, Pt at, double dir, double fan, double reach, int n, int seed)
    {
        var r = new Random(seed * 7919 + 31);
        for (int i = 0; i < n; i++)
        {
            Pt q = at + Dir(dir + (r.NextDouble() - .5) * fan, reach * (.25 + .75 * r.NextDouble())); if (q.Y >= G - 1) q = q with { Y = G - 2 };
            int x = (int)q.X, y = (int)q.Y; g.C.Set(x, y, i % 3 == 0 ? BoneW : i % 3 == 1 ? Straw : RustO); if (i % 3 != 1) g.C.Set(x - Math.Sign(Dir(dir).X), y, RustO);
        }
    }
    /// <summary>Puts the sword hand and blade where they should be on screen, whatever the body is doing.</summary>
    static void Reach(FunkyPose p, double x, double y, double sword) { Pt h = new Pt(x, y).Rotate(-p.Roll); p.HNX = h.X; p.HNY = h.Y; p.Sword = sword - p.Roll; }
    static void ReachFar(FunkyPose p, double x, double y) { Pt h = new Pt(x, y).Rotate(-p.Roll); p.HFX = h.X; p.HFY = h.Y; }
    /// <summary>The whole arm as a wheel: hand and blade both point along the angle, the blade a little behind or ahead.</summary>
    static void Mill(FunkyPose p, double a, double lead = -12) { Pt h = Dir(a, 24); Reach(p, h.X, h.Y, a + lead); double q = (a % 360 + 360) % 360; p.SwordFront = q is < 100 or > 300; }
    static Action<Fig, FunkyRig> Flying(double x, double up, double deg, double hair, double len, int n) => (g, r) => { r.Look.Hat(g, At(x, up), deg); Mane(g, r, hair, len, n); };
    static Action<Fig, FunkyRig> OnTail(double deg, double hair, double len, int n) => (g, r) => { r.Look.Hat(g, r.TailTip + new Pt(0, -4), deg); Mane(g, r, hair, len, n); };

    // 14 frames over 0.45 s (32 ms each); the blade rips up at 0.226 s = frame 7.
    // A limbo slide: one knee under him, the other leg out in front, back almost on the floor. Then the whole spring lets go at once.
    static IEnumerable<FunkyPose> RustCut()
    {
        var slide = Ready.With(p => { p.HipX = 0; p.HipY = -11; p.Lean = -64; p.NX = -10; p.NR = 60; p.FX = 28; p.FR = -24; p.HNX = -20; p.HNY = 9; p.EN = -1; p.Sword = 172; p.SwordFront = true; p.HFX = 12; p.HFY = -21; p.EF = 1; p.HeadRot = -14; p.Hat = -4; p.Drag = 6; p.Lift = 2; p.Saya = -18; p.Tail = 250; p.Bend = 30; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        void Skid(Fig g, FunkyRig r, int k) { Grit(g, r.Tip with { Y = G - 3 }, 200, 60, 15, 8, k + 1); Grit(g, At(24, 2), 200, 40, 12, 4, k + 9); for (int s = 0; s < 2; s++) g.Dash(At(-50 - (s * 9 + k * 7) % 12, 12 + s * 13), 10 + (s * 5 + k * 3) % 8, s == 0 ? Fog : Straw); }
        yield return Ready.With(p => { p.HipX = -4; p.HipY = -25; p.Lean = -14; p.NX = -16; p.NR = 30; p.NY = -4; p.FX = 20; p.FY = -9; p.FR = -22; p.HNX = -14; p.HNY = 16; p.Sword = 150; p.HFX = 17; p.HFY = -10; p.HeadRot = 6; p.Drag = 4; p.Tail = 200; });
        yield return Fx(slide.With(p => { p.HipY = -15; p.Lean = -40; p.HatY = 3; p.Lift = 6; p.HFY = -14; p.HFX = 19; }), (g, r) => Skid(g, r, 0));
        for (int i = 0; i < 4; i++) { int k = i; yield return Fx(slide.With(p => { p.Lean = new[] { -58, -66, -70, -66 }[k]; p.HFX = new[] { 15, 11, 7, 10 }[k]; p.HeadRot = new[] { -12, -26, -36, -20 }[k]; p.Hat = new[] { -10, -4, 2, 6 }[k]; p.HatY = k == 0 ? 2 : 0; p.FR -= k % 2 * 5; p.Drag = 7 - k; p.Bend += k * 14; p.Curl += k * 22; if (k == 3) { p.FX = 23; p.HipY = -12; p.Face = FunkyFace.Fierce; } }), (g, r) => Skid(g, r, k + 1)); }
        // hips first, the blade still back there on the floor
        yield return Fx(Ready.With(p => { p.HipX = 6; p.HipY = -21; p.Lean = -46; p.NX = -7; p.NR = 40; p.NY = -5; p.FX = 18; p.HNX = -12; p.HNY = 21; p.EN = 1; p.Sword = 128; p.SwordFront = true; p.HFX = 18; p.HFY = -10; p.HeadRot = 4; p.Hat = 10; p.Tail = 215; p.Bend = 20; p.Curl = 40; p.Lift = -3; p.Face = FunkyFace.Fierce; }), (g, r) => Grit(g, r.Tip with { Y = G - 3 }, -20, 60, 13, 8, 7));
        var rip = Ready.With(p => { p.HipX = 5; p.HipY = -24; p.Lean = 2; p.NX = -13; p.NR = 48; p.NY = -6; p.FX = 17; p.HNX = 23; p.HNY = -7; p.EN = 1; p.Sword = -34; p.HFX = -21; p.HFY = 6; p.Drag = 5; p.Lift = -7; p.HeadRot = 4; p.Hat = 10; p.Tail = 160; p.Bend = 10; p.Curl = -20; p.Face = FunkyFace.Fierce; });
        yield return Fx(rip, (g, r) => { Rip(g, r, At(4, 38), .95, 140, -1, 6); Grit(g, At(46, 8), -60, 70, 16, 7, 3); });
        var peak = Ready.With(p => { p.HipX = 3; p.HipY = -35; p.Lean = -26; p.NX = -5; p.NY = -7; p.NR = 58; p.FX = 20; p.FY = -23; p.FR = 10; p.HNX = 9; p.HNY = -23; p.EN = 1; p.Sword = -96; p.HFX = -20; p.HFY = 10; p.Drag = 2; p.Lift = -8; p.HeadRot = -8; p.Hat = 6; p.HatY = 2; p.Tail = 130; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        yield return Fx(peak, (g, r) => Rip(g, r, At(4, 46), .95, -10, -1, 3)); yield return peak.With(p => { p.Lean = -32; p.FY = -26; p.Sword = -108; p.HatY = 4; p.Lift = -4; p.Curl = 70; p.Face = FunkyFace.Smirk; });
        yield return peak.With(p => { p.HipY = -31; p.NY = -5; p.Lean = -22; p.FY = -16; p.FX = 22; p.Sword = -120; p.SwordFront = false; p.HatY = 1; p.Hat = -4; p.Lift = 2; p.Tail = 160; p.Bend = 40; p.Curl = 100; p.Face = FunkyFace.Smirk; });
        yield return Ready.With(p => { p.HipX = 2; p.HipY = -20; p.Lean = 10; p.HNX = 19; p.HNY = 2; p.Sword = -56; p.Lift = 4; p.HatY = 3; p.Hat = -6; p.Face = FunkyFace.Smirk; }); yield return Ready.With(p => { p.HipY = -22; p.HeadRot = 8; p.Hat = 4; p.Face = FunkyFace.Smirk; }); yield return Ready;
    }

    // 18 frames over 0.60 s (33 ms each); the strums are at 0.167 s = frame 5 and 0.400 s = frame 12.
    // Leans back against nothing: heels in the floor, the tail is his stool. Then a hop with a full hip turn and he does it again, louder, knees knocking.
    static IEnumerable<FunkyPose> Feedback()
    {
        var lounge = Ready.With(p => { p.Held = Grip.Body; p.GX = -3; p.GY = -3; p.Sword = -40; p.HFX = 19; p.EF = 1; p.HipX = -13; p.HipY = -22; p.Lean = -46; p.NX = 9; p.NR = -16; p.FX = 18; p.FR = -24; p.HNX = 13; p.HNY = 13; p.EN = 1; p.HeadRot = 8; p.Hat = 4; p.Saya = 60; p.Tail = 128; p.Bend = -60; p.Curl = 100; p.Face = FunkyFace.Smirk; });
        yield return Ready.With(p => { p.Held = Grip.Body; p.GX = -3; p.GY = -3; p.Sword = -30; p.HFX = 18; p.HipX = -4; p.HipY = -27; p.Lean = -8; p.HNX = 10; p.HNY = 12; p.Tail = 150; p.Bend = 0; p.Curl = 60; });
        yield return lounge.With(p => { p.HipX = -9; p.HipY = -25; p.Lean = -30; p.HatY = 3; p.Lift = 4; p.FY = -8; }); yield return lounge.With(p => { p.HipY = -20; p.Lean = -50; p.HatY = 1; p.FY = -4; p.HNX = 4; p.HNY = -20; p.EN = -1; });
        // lazy arm, all the time in the world
        var up = lounge.With(p => { p.HNX = -2; p.HNY = -25; p.EN = -1; p.HeadRot = 14; p.FX = 21; p.FY = -13; p.FR = -30; }); yield return up; yield return up.With(p => { p.HNX = -9; p.HNY = -23; p.Lean = -49; p.HeadRot = 16; });
        var ring = lounge.With(p => { p.HNX = 15; p.HNY = 17; p.Lean = -38; p.HeadRot = -16; p.Hat = -12; p.HatY = 4; p.Lift = 7; p.Drag = 3; p.FY = -4; p.Face = FunkyFace.Fierce; });
        yield return Fx(ring, (g, r) => { Strings(g, r, 0); g.Rim(_ => BoneW, 1, 0); });
        for (int i = 0; i < 2; i++) { int k = i; yield return Fx(ring.With(p => { p.Lean += k % 2 == 0 ? -8 : -4; p.HNX -= 3 + k * 2; p.HNY += 3; p.HatY = 2 - k; p.Hat = k * 8 - 6; p.Lift = 2 - k * 3; p.HeadRot += 10 + k * 6; p.Face = FunkyFace.Smirk; }), (g, r) => Strings(g, r, k + 1)); }
        // hop, heels up, hips all the way round
        yield return Ready.With(p => { p.Held = Grip.Body; p.GX = -3; p.GY = -4; p.Sword = -20; p.HFX = 18; p.HipX = 0; p.HipY = -31; p.OffY = -5; p.Lean = 12; Legs(p, -14, 19, 6, 25, 70, 40); p.HNX = 8; p.HNY = 15; p.Lift = -6; p.Hat = 6; p.Tail = 130; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Smirk; });
        yield return Ready.With(p => { p.Back = true; p.SwordFront = false; p.HipX = 0; p.HipY = -35; p.OffY = -10; p.Lean = -8; Legs(p, -15, 11, 14, 16, 80, 20); p.KneeN = 1; p.HNX = -17; p.HNY = 8; p.EN = 1; p.Sword = 206; p.HFX = 19; p.HFY = -12; p.EF = 1; p.Drag = -8; p.Lift = 2; p.HatY = 3; p.Hat = 8; p.Tail = 20; p.Bend = -50; p.Curl = -90; });
        var air = Ready.With(p => { p.Held = Grip.Body; p.GX = 1; p.GY = -5; p.Sword = -58; p.HFX = 20; p.EF = 1; p.HipX = 0; p.HipY = -36; p.OffY = -9; p.Lean = -30; Legs(p, -19, 13, 15, 8, 80, -10); p.HNX = -4; p.HNY = -24; p.EN = -1; p.HeadRot = 8; p.Drag = 8; p.Lift = 6; p.HatY = 5; p.Hat = -8; p.Saya = 50; p.Tail = 205; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return air; yield return air.With(p => { p.OffY = -5; p.HNX = -10; p.HNY = -22; p.Lean = -38; p.Lift = 10; p.HatY = 7; Legs(p, -15, 20, 17, 14, 60, -10); });
        // lands pigeon-toed, neck to the ceiling
        var loud = Ready.With(p => { p.Held = Grip.Body; p.GX = 3; p.GY = -6; p.Sword = -72; p.HFX = 21; p.EF = 1; p.HipX = 0; p.HipY = -26; p.Lean = -34; p.NX = -17; p.NR = 0; p.FX = 17; p.KneeN = -1; p.KneeF = 1; p.HNX = 13; p.HNY = 16; p.EN = 1; p.HeadRot = -22; p.Hat = -10; p.HatY = 6; p.Drag = 4; p.Lift = 12; p.Saya = 44; p.Tail = 236; p.Bend = 20; p.Curl = -90; p.Face = FunkyFace.Fierce; });
        yield return Fx(loud, (g, r) => { Strings(g, r, 0); g.Rim(_ => BoneW, 1, 0); g.Rim(_ => Straw, 0, -1); Grit(g, At(-20, 2), 215, 70, 13, 5, 2); Grit(g, At(22, 2), -35, 70, 13, 5, 3); });
        for (int i = 0; i < 3; i++) { int k = i; yield return Fx(loud.With(p => { p.HipX += k % 2 == 0 ? 2 : -2; p.HipY += 1 + k % 2; p.Lean += k % 2 == 0 ? -8 : 2; p.HeadRot += k * 6; p.HatY = 3 - k; p.Hat += k * 6; p.Lift = 4 - k * 3; p.HNY += 2 - k; p.HNX -= k * 3; p.Curl += k * 60; p.Sword -= k % 2 * 5; if (k > 0) p.Face = FunkyFace.Smirk; }), (g, r) => Strings(g, r, k + 1)); }
        yield return Ready.With(p => { p.HipX = 3; p.HipY = -27; p.Lean = -6; p.HNX = 17; p.HNY = 4; p.Sword = -84; p.HFX = -16; p.HFY = 8; p.Hat = -5; p.Tail = 200; p.Face = FunkyFace.Smirk; }); yield return Ready.With(p => p.Face = FunkyFace.Smirk);
    }
    /// <summary>The blade hums: a loose wave of short marks along both sides of it.</summary>
    static void Strings(Fig g, FunkyRig r, int k) { double a = Ang(r.Handle, r.Tip); for (int i = 0; i < 9; i++) { Pt q = r.Handle + Dir(a, 7 + i * 3) + Dir(a - 90, ((i + k) % 2 == 0 ? 1 : -1) * (4.5 - k)); int x = (int)q.X, y = (int)q.Y; if (g.C.Get(x, y).A == 0) g.C.Set(x, y, i % 3 == 0 ? BoneW : i % 3 == 1 ? RustO : Straw); } }

    // 24 frames over 0.80 s (33 ms each); he lands and strikes at 0.167 s = frame 5, 0.333 s = frame 10 and 0.633 s = frame 19.
    // One arm, one wheel. Hop on one foot, hop on the other, lose the beat ... and then the long one, down into a full split.
    static IEnumerable<FunkyPose> BrokenChord()
    {
        FunkyPose Arm(FunkyPose b, double a, double lead, Action<FunkyPose> f = null) => b.With(p => { f?.Invoke(p); Mill(p, a, lead); });
        var hop = Ready.With(p => { p.HipX = 0; p.HipY = -33; p.OffY = -5; p.Lean = -8; Legs(p, -4, 26, 21, 4, 40, -30); p.HFX = -19; p.HFY = -9; p.EF = 1; p.Tail = 150; p.Bend = 20; p.Curl = 40; p.Lift = -3; p.Face = FunkyFace.Fierce; });
        yield return Arm(Ready, 140, 20, p => { p.HipX = -6; p.HipY = -17; p.Lean = 34; p.HFX = 18; p.HFY = -4; p.Tail = 215; });
        yield return Arm(hop, 215, -20, p => { p.HipY = -35; p.OffY = 0; p.NX = -8; p.NY = -5; p.NR = 48; p.Lift = -8; });
        yield return Fx(Arm(hop, 268, -26, p => p.Hat = 5), (g, r) => Rip(g, r, At(-2, 52), .95, 150, 1, 3)); yield return Fx(Arm(hop, 318, -30, p => { p.Lean = 2; p.HatY = 2; p.FY += 4; }), (g, r) => Rip(g, r, At(0, 50), .95, 220, 1, 3));
        yield return Fx(Arm(hop, 356, -22, p => { p.Lean = 16; p.HipY = -31; p.OffY = -2; p.HatY = 4; p.Lift = 5; p.FY += 4; p.FX -= 2; }), (g, r) => Rip(g, r, At(2, 46), .95, 270, 1, 4));
        // one: on the near foot, the other leg kicked straight out
        var one = Arm(Ready, 42, -12, p => { p.HipX = -2; p.HipY = -20; p.Lean = 30; p.NX = -6; p.FX = 26; p.FY = -20; p.FR = -20; p.HFX = -21; p.HFY = -11; p.Lift = 8; p.HatY = 5; p.Hat = -10; p.HeadRot = -8; p.Tail = 235; p.Bend = 0; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        yield return Fx(one, (g, r) => { Rip(g, r, At(4, 36), .95, -50, 1, 5); Grit(g, r.Tip with { Y = G - 3 }, -60, 110, 13, 8, 1); });
        yield return Arm(one, 46, -14, p => { p.HipY = -17; p.Lift = 1; p.HatY = 1; p.Hat = 4; p.FY = -14; });
        // two: on the far foot, the near leg thrown out behind like a skater
        var two = Ready.With(p => { p.HipX = 0; p.HipY = -30; p.OffY = -4; p.Lean = 34; Legs(p, -27, 8, 3, 25, 70, 20); p.HFX = 19; p.HFY = -10; p.EF = -1; p.Tail = 200; p.Bend = 30; p.Curl = 50; p.Face = FunkyFace.Fierce; });
        yield return Fx(Arm(two, 155, -4, p => { p.Lift = -5; p.OffY = 0; p.HipY = -28; p.Lean = 26; }), (g, r) => Rip(g, r, At(0, 40), .95, 70, 1, 3)); yield return Fx(Arm(two, 250, -30, p => p.Hat = 6), (g, r) => Rip(g, r, At(0, 46), .95, 150, 1, 4));
        yield return Fx(Arm(two, 335, -26, p => { p.HatY = 3; p.Lift = 5; }), (g, r) => Rip(g, r, At(2, 44), .95, 240, 1, 4));
        var tap = Arm(Ready, 34, -8, p => { p.HipX = 2; p.HipY = -20; p.Lean = 56; p.FX = 8; p.NX = -29; p.NY = -24; p.NR = 78; p.HFX = -10; p.HFY = -22; p.EF = -1; p.Lift = 7; p.HatY = 5; p.Hat = -10; p.HeadRot = -20; p.Tail = 215; p.Bend = -10; p.Curl = -40; p.Face = FunkyFace.Fierce; });
        yield return Fx(tap, (g, r) => { Rip(g, r, At(6, 34), .95, -60, 1, 5); Grit(g, r.Tip with { Y = G - 3 }, -60, 110, 13, 8, 2); });
        yield return Arm(tap, 38, -12, p => { p.HipY = -17; p.NY = -17; p.HatY = 1; p.Hat = 5; p.Lift = 0; });
        // the hole in the beat: he hangs there on one foot, nearly over, arms rowing
        yield return Arm(tap, 100, 30, p => { p.HipX = 4; p.HipY = -25; p.Lean = 30; p.NY = -12; p.NX = -22; p.HFX = 21; p.HFY = -9; p.HatY = 0; p.Hat = 10; p.Lift = -2; p.Tail = 170; p.Bend = 60; p.Curl = 60; p.HeadRot = 4; p.Face = FunkyFace.Smirk; });
        yield return Arm(Ready, 150, 24, p => { p.HipX = -5; p.HipY = -13; p.Lean = 46; p.NX = -20; p.FX = 13; p.HFX = -16; p.HFY = 13; p.HeadRot = -10; p.Hat = 8; p.Tail = 225; p.Bend = 50; p.Curl = 120; p.Face = FunkyFace.Fierce; });
        var star = Ready.With(p => { p.HipX = 0; p.HipY = -38; p.OffY = -8; p.Lean = -14; Legs(p, -24, 14, 24, 10, 60, -40); p.HFX = -20; p.HFY = -14; p.EF = 1; p.Tail = 120; p.Bend = 30; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        yield return Fx(Arm(star, 235, -20, p => { p.Lift = -8; p.OffY = -2; Legs(p, -14, 27, 4, 24, 60, 30); }), (g, r) => Rip(g, r, At(0, 52), .95, 140, 1, 4));
        yield return Fx(Arm(star, 325, -24, p => p.Lift = -4), (g, r) => Rip(g, r, At(0, 56), .95, 230, 1, 5)); yield return Fx(Arm(star, 60, -30, p => { p.Lean = 4; p.Hat = 6; }), (g, r) => Rip(g, r, At(0, 54), .95, -40, 1, 5));
        yield return Fx(Arm(star, 175, -30, p => { p.Lean = -4; p.OffY = -10; p.HatY = 2; }), (g, r) => Rip(g, r, At(0, 54), .95, 30, 1, 5)); yield return Fx(Arm(star, 290, -36, p => { p.Lean = -10; p.OffY = -5; p.HatY = 6; p.Lift = 9; p.HipY = -34; Legs(p, -27, 10, 27, 8, 60, -40); p.Tail = 200; }), (g, r) => Rip(g, r, At(0, 48), .95, 140, 1, 5));
        // three: the split
        var split = Arm(Ready, 14, -3, p => { p.HipX = 0; p.HipY = -8; p.Lean = 34; p.NX = -30; p.NR = 62; p.FX = 30; p.FR = -30; p.HFX = -20; p.HFY = -14; p.EF = 1; p.Lift = 9; p.HatY = 8; p.Hat = -14; p.HeadRot = -10; p.Saya = 14; p.Tail = 262; p.Bend = -10; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Fx(split, (g, r) => { Rip(g, r, At(6, 24), .95, -130, 1, 7); Grit(g, r.Tip with { Y = G - 3 }, -70, 130, 20, 12, 3); Grit(g, At(-34, 2), 215, 70, 14, 6, 4); });
        yield return Fx(split.With(p => { p.HipY = -7; p.HatY = 3; p.Hat = 0; p.Lift = 2; p.Lean = 40; p.HFY = -19; }), (g, r) => Grit(g, r.Tip with { Y = G - 6 }, -70, 150, 24, 7, 5)); yield return split.With(p => { p.HipY = -8; p.HatY = -1; p.Hat = 8; p.Lift = -1; p.Lean = 36; p.HeadRot = 4; p.Tail = 235; p.Bend = 30; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        // scissors shut, straight up
        yield return Ready.With(p => { p.HipX = 0; p.HipY = -24; p.Lean = 12; p.NX = -16; p.NR = 30; p.NY = -4; p.FX = 15; p.HNX = 20; p.HNY = 6; p.Sword = -20; p.Lift = -6; p.HatY = 2; p.Hat = 4; p.Face = FunkyFace.Smirk; }); yield return Ready.With(p => { p.HipY = -26; p.Hat = -5; p.Face = FunkyFace.Smirk; });
    }

    // 27 frames over 0.90 s (33 ms each); the cuts are at 0.100, 0.200, 0.333, 0.433, 0.567 and 0.700 s = frames 3, 6, 10, 13, 17 and 21.
    // He holds his hat, he shakes, he stops holding it. Nothing in here is a stance. The hat is thrown on cut one, hangs over all of it, and the tail has it by cut six.
    static IEnumerable<FunkyPose> Meltdown()
    {
        var grab = Ready.With(p => { p.HipX = -2; p.HipY = -20; p.Lean = 26; p.NX = -14; p.FX = 13; p.KneeF = 1; p.HNX = 8; p.HNY = -19; p.EN = -1; p.Sword = -150; p.SwordFront = false; p.HFX = 15; p.HFY = -17; p.EF = -1; p.HeadRot = 16; p.Hat = 12; p.HatY = -1; p.Tail = 200; p.Bend = 90; p.Curl = 220; p.Face = FunkyFace.Fierce; });
        yield return grab; yield return grab.With(p => { p.HipX = 3; p.Lean = 16; p.HeadRot = -14; p.Hat = -14; p.Sword = -138; p.Curl = 120; p.Bend = 60; });
        yield return Fx(Ready.With(p => { p.HatOff = true; p.HipX = -5; p.HipY = -31; p.Lean = -30; p.NX = -4; p.NR = 20; p.FX = 14; p.FY = -20; p.FR = -20; p.HNX = -10; p.HNY = -22; p.EN = -1; p.Sword = -160; p.SwordFront = false; p.HFX = 21; p.HFY = -8; p.HeadRot = -10; p.Lift = -4; p.Tail = 140; p.Bend = 20; p.Curl = 30; p.Face = FunkyFace.Fierce; }), null, Flying(-6, 82, -18, 200, 12, 0));
        // 1: straight down, falling over it
        var c1 = Ready.With(p => { p.HatOff = true; p.HipX = 4; p.HipY = -18; p.Lean = 58; p.NX = -26; p.NY = -9; p.NR = 60; p.FX = 15; p.HNX = 20; p.HNY = 12; p.Sword = 26; p.HFX = -14; p.HFY = -20; p.EF = -1; p.Lift = 8; p.Drag = 4; p.HeadRot = 10; p.Tail = 235; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        yield return Fx(c1, (g, r) => Rip(g, r, At(6, 40), .95, -130, 1, 6), Flying(-4, 92, -40, 215, 20, 1));
        yield return Fx(c1.With(p => { p.HipX = 8; p.HNX = 12; p.HNY = 20; p.Sword = 62; p.NX = -10; p.NY = -14; p.Lean = 66; p.Lift = 3; }), null, Flying(-1, 100, -75, 235, 18, 2));
        yield return Fx(Ready.With(p => { p.HatOff = true; p.Back = true; p.HipX = 5; p.HipY = -25; p.Lean = 12; p.NX = 12; p.NY = 0; p.FX = -10; p.FY = -12; p.FR = 50; p.HNX = -20; p.HNY = 5; p.EN = 1; p.Sword = 190; p.SwordFront = false; p.HFX = 17; p.HFY = -10; p.Drag = -8; p.Lift = 4; p.Tail = 15; p.Bend = -50; p.Curl = -70; }), null, Flying(2, 106, -115, 200, 18, 3));
        // 2: backhand out of the spin, on one heel
        var c2 = Ready.With(p => { p.HatOff = true; p.HipX = -3; p.HipY = -27; p.Lean = -28; p.NX = -4; p.FX = 25; p.FY = -17; p.FR = -24; p.HNX = 24; p.HNY = -1; p.Sword = 4; p.HFX = -20; p.HFY = -8; p.EF = 1; p.Drag = 10; p.Lift = 4; p.HeadRot = 8; p.Tail = 165; p.Bend = 10; p.Curl = -60; p.Face = FunkyFace.Fierce; });
        yield return Fx(c2, (g, r) => Rip(g, r, At(-4, 41), .28, 200, -1, 6), Flying(4, 110, -160, 185, 21, 4));
        yield return Fx(c2.With(p => { p.HipX = 2; p.Lean = -12; p.HNX = 21; p.HNY = -10; p.Sword = -40; p.FX = 22; p.FY = -10; p.Drag = 3; }), null, Flying(5, 111, -200, 150, 17, 5));
        yield return Fx(Ready.With(p => { p.HatOff = true; p.HipX = 6; p.HipY = -27; p.Lean = 74; p.NX = -20; p.NY = -21; p.NR = 80; p.FX = 4; p.FR = 45; p.FY = -4; p.HNX = 8; p.HNY = -22; p.EN = -1; p.Sword = -120; p.SwordFront = false; p.HFX = 23; p.HFY = 8; p.Lift = 4; p.HeadRot = 0; p.Tail = 200; p.Bend = 20; p.Curl = 20; p.Face = FunkyFace.Hurt; }), null, Flying(5, 111, -240, 190, 19, 6));
        // 3: in the middle of a somersault he did not plan
        var ball = Tuck.With(p => { p.HatOff = true; p.Drawn = true; p.Tail = 190; p.Bend = 60; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        FunkyPose Roll(double roll, double x, double up, double hx, double hy, double sw) { var b = Spin(ball, roll, x, up); Reach(b, hx, hy, sw); return b; }
        yield return Fx(Roll(70, 0, 14, 8, -23, -100), (g, r) => { }, Flying(4, 110, -280, 190, 16, 7));
        yield return Fx(Roll(150, 2, 20, 23, 4, 22), (g, r) => Rip(g, r, At(4, 34), 1, -100, 1, 6), Flying(3, 109, -315, 100, 18, 8));
        yield return Fx(Roll(230, 2, 17, 2, 23, 120), (g, r) => Rip(g, r, At(4, 36), 1, 40, 1, 3), Flying(1, 107, -350, 20, 16, 9));
        yield return Fx(Roll(305, 0, 8, -20, 8, 170), null, Flying(-1, 105, -385, -60, 14, 10));
        // 4: comes out of it on one knee, blade along the floor
        var c4 = Ready.With(p => { p.HatOff = true; p.HipX = -2; p.HipY = -11; p.Lean = 40; p.NX = -20; p.NR = 58; p.FX = 25; p.FR = 0; p.HNX = 23; p.HNY = 10; p.Sword = 4; p.HFX = -20; p.HFY = -12; p.EF = 1; p.Drag = 8; p.Lift = 5; p.HeadRot = 0; p.Tail = 215; p.Bend = 0; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        yield return Fx(c4, (g, r) => { Rip(g, r, At(4, 18), .3, 190, -1, 6); Grit(g, r.Tip with { Y = G - 5 }, -30, 70, 12, 6, 4); }, Flying(-4, 102, -400, 195, 20, 11));
        yield return Fx(c4.With(p => { p.HNX = 21; p.HNY = 3; p.Sword = -22; p.Drag = 1; p.Lift = 0; p.HipY = -14; p.Lean = 30; }), null, Flying(-8, 98, -420, 175, 17, 12));
        yield return Fx(Ready.With(p => { p.HatOff = true; p.Back = true; p.HipX = 3; p.HipY = -24; p.Lean = -14; p.NX = 9; p.FX = -14; p.FY = -7; p.FR = 40; p.HNX = -18; p.HNY = 12; p.EN = 1; p.Sword = 160; p.SwordFront = false; p.HFX = 12; p.HFY = -21; p.Drag = -7; p.Lift = 4; p.Tail = 30; p.Bend = -60; p.Curl = -60; }), null, Flying(-13, 95, -400, 210, 17, 13));
        yield return Fx(Ready.With(p => { p.HatOff = true; p.HipX = -6; p.HipY = -21; p.Lean = 10; p.NX = -16; p.FX = 10; p.FY = -9; p.FR = 20; p.HNX = -8; p.HNY = 21; p.EN = 1; p.Sword = 118; p.HFX = 18; p.HFY = -10; p.HeadRot = 10; p.Tail = 210; p.Bend = 30; p.Curl = 60; p.Drag = 5; p.Face = FunkyFace.Fierce; }), null, Flying(-18, 91, -375, 190, 17, 14));
        // 5: upward, and it takes his feet out from under him
        var c5 = Ready.With(p => { p.HatOff = true; p.HipX = -6; p.HipY = -20; p.Lean = -48; p.NX = 9; p.NR = -14; p.FX = 25; p.FY = -13; p.FR = -30; p.HNX = 20; p.HNY = -13; p.Sword = -40; p.HFX = -19; p.HFY = 12; p.EF = -1; p.Lift = -6; p.HeadRot = 10; p.Tail = 222; p.Bend = 20; p.Curl = 20; p.Face = FunkyFace.Fierce; });
        yield return Fx(c5, (g, r) => Rip(g, r, At(-6, 34), .95, 110, -1, 6), Flying(-24, 88, -360, 150, 20, 15));
        yield return Fx(c5.With(p => { p.HipY = -15; p.HipX = -8; p.Lean = -62; p.FPlant = true; p.HFX = -38; p.HFY = 0; p.EF = -1; p.NX = 14; p.FX = 22; p.FY = -20; p.HNX = 10; p.HNY = -23; p.Sword = -80; p.Tail = 236; p.Face = FunkyFace.Hurt; }), null, OnTail(-14, 120, 16, 16));
        // off that hand, both feet in the air, everything he has left
        yield return Fx(Ready.With(p => { p.HatOff = true; p.HipX = -2; p.HipY = -28; p.OffY = -3; p.Lean = -26; Legs(p, -10, 22, 10, 18, 60, 10); p.HNX = 2; p.HNY = -24; p.EN = -1; p.Sword = -110; p.SwordFront = false; p.TwoHands = true; p.Lift = -4; p.HeadRot = 4; p.Tail = 232; p.Bend = 24; p.Curl = 10; p.Face = FunkyFace.Fierce; }), null, OnTail(8, 175, 18, 17));
        yield return Fx(Ready.With(p => { p.HatOff = true; p.HipX = 0; p.HipY = -36; p.OffY = -8; p.Lean = -34; Legs(p, -22, 8, 0, 21, 100, 60); p.HNX = -8; p.HNY = -23; p.EN = -1; p.Sword = -150; p.SwordFront = false; p.TwoHands = true; p.HeadRot = -6; p.Tail = 215; p.Bend = 50; p.Curl = 10; p.Face = FunkyFace.Fierce; }), null, OnTail(16, 190, 20, 18));
        // 6
        var c6 = Ready.With(p => { p.HatOff = true; p.TwoHands = true; p.HipX = 6; p.HipY = -13; p.Lean = 60; p.NX = -26; p.NR = 34; p.FX = 25; p.HNX = 21; p.HNY = 8; p.Sword = 14; p.Drag = 6; p.Lift = 10; p.HeadRot = 6; p.Tail = 246; p.Bend = 20; p.Curl = 10; p.Face = FunkyFace.Fierce; });
        yield return Fx(c6, (g, r) => { Rip(g, r, At(6, 34), .95, -160, 1, 8); Grit(g, r.Tip with { Y = Math.Min(r.Tip.Y, G - 5) }, -40, 110, 18, 10, 6); }, OnTail(-10, 200, 24, 19));
        yield return Fx(c6.With(p => { p.HipY = -12; p.Drag = 1; p.Lift = 2; p.Sword = 18; p.Tail = 252; }), null, OnTail(-4, 205, 20, 20)); yield return Fx(c6.With(p => { p.HipY = -11; p.Lean = 68; p.HeadRot = 26; p.Drag = 0; p.Lift = -2; p.Sword = 22; p.Tail = 256; }), null, OnTail(4, 80, 15, 21));
        // tail sets the hat back where it belongs, as if nothing had happened
        yield return Fx(Ready.With(p => { p.HatOff = true; p.HipX = -2; p.HipY = -22; p.Lean = 14; p.HNX = 17; p.HNY = 11; p.Sword = 10; p.HeadRot = 6; p.Tail = 255; p.Bend = 46; p.Curl = 30; p.Face = FunkyFace.Fierce; }), null, OnTail(20, 120, 14, 22));
        yield return Ready.With(p => { p.HipY = -23; p.HatY = 5; p.Hat = 8; p.HeadRot = 0; p.HNX = 16; p.HNY = 12; p.Sword = -12; p.Tail = 215; p.Bend = 90; p.Curl = 60; p.Face = FunkyFace.Smirk; }); yield return Ready.With(p => { p.HipY = -22; p.Hat = 6; p.HeadRot = 10; p.Face = FunkyFace.Smirk; });
    }

    // 30 frames over 1.15 s (38 ms each); the smash is at 0.500 s = frame 13. From frame 18 (0.69 s) he sits, and lets the echoes do the work.
    // Two bounding strides, a scissor kick at the top of the world, and he comes down head first behind the sword. It stops. He does not.
    static IEnumerable<FunkyPose> LastEncore()
    {
        var bound = Ready.With(p => { p.HipX = -4; p.HipY = -27; p.Lean = 50; p.HeadRot = -20; p.HNX = -19; p.HNY = 9; p.EN = 1; p.Sword = 186; p.SwordFront = false; p.HFX = 17; p.HFY = 0; p.EF = -1; p.Drag = 9; p.Lift = 4; p.Hat = -5; p.HatY = 1; p.Tail = 205; p.Bend = 10; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return bound.With(p => { p.HipY = -17; p.Lean = 56; p.NX = -24; p.NR = 26; p.FX = 10; p.Drag = 2; p.Tail = 225; p.Curl = 120; });
        yield return bound.With(p => { p.HipY = -31; p.OffY = -3; Legs(p, -27, 13, 22, 16, 80, -20); p.HFX = -14; p.HFY = 12; }); yield return bound.With(p => { p.HipY = -23; p.NX = 6; p.NY = -13; p.NR = 40; p.FX = 8; p.HFX = 6; p.HFY = 18; p.Lift = 7; });
        yield return bound.With(p => { p.HipY = -31; p.OffY = -3; Legs(p, 21, 15, -27, 12, -20, 80); p.HFX = 21; p.HFY = -4; p.Lift = 2; }); 
        yield return Ready.With(p => { p.HipX = -8; p.HipY = -13; p.Lean = 30; p.NX = 6; p.NR = 0; p.FX = -20; p.FR = 40; p.HNX = -16; p.HNY = 16; p.Sword = 158; p.SwordFront = false; p.HFX = -12; p.HFY = 18; p.HeadRot = -14; p.Hat = 8; p.Drag = -3; p.Lift = -3; p.Tail = 235; p.Bend = 30; p.Curl = 100; p.Face = FunkyFace.Fierce; });
        yield return Ready.With(p => { p.HipX = 0; p.HipY = -39; p.Lean = 4; p.NX = -4; p.NY = -8; p.NR = 65; p.FX = 16; p.FY = -28; p.FR = 10; p.HNX = 6; p.HNY = -23; p.EN = 1; p.Sword = -96; p.HFX = 13; p.HFY = -20; p.EF = -1; p.Lift = -9; p.Hat = 8; p.Tail = 110; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        // scissors: front leg as high as the hat, back bent like a bow
        var kick = Ready.With(p => { p.HipX = 0; p.HipY = -39; p.OffY = -9; p.Lean = -22; Legs(p, -27, 10, 26, -12, 85, -50); p.HNX = -6; p.HNY = -24; p.EN = -1; p.Sword = -124; p.SwordFront = false; p.HFX = 21; p.HFY = -13; p.EF = 1; p.Lift = -3; p.Drag = 3; p.HeadRot = 4; p.Tail = 125; p.Bend = 40; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        yield return kick.With(p => { p.OffY = -5; Legs(p, -22, 18, 24, 2, 70, -30); p.Lift = -7; }); yield return kick; yield return Fx(kick.With(p => { p.OffY = -10; p.Lean = -30; Legs(p, -28, 6, 25, -15, 95, -55); p.HNX = -11; p.HNY = -22; p.Sword = -138; p.HatY = 1; p.Lift = 0; p.Curl = 80; }), (g, r) => g.Glint(r.Tip, 4, BoneW, Straw));
        yield return kick.With(p => { p.OffY = -9; p.Lean = -34; Legs(p, -28, 2, 18, 2, 110, 0); p.HNX = -14; p.HNY = -20; p.Sword = -150; p.TwoHands = true; p.HatY = 3; p.Lift = 4; p.Curl = 100; });
        // jackknife
        yield return Fx(Ready.With(p => { p.TwoHands = true; p.HipX = 0; p.HipY = -45; p.OffY = -7; p.Lean = 20; Legs(p, -28, 0, -18, 14, 115, 90); p.HNX = 9; p.HNY = -23; p.EN = -1; p.Sword = -86; p.HatY = 5; p.Hat = -6; p.Lift = 7; p.HeadRot = -10; p.Tail = 200; p.Bend = 0; p.Curl = 20; p.Face = FunkyFace.Fierce; }), (g, r) => Rip(g, r, At(0, 62), .9, -160, 1, 4));
        yield return Fx(Ready.With(p => { p.TwoHands = true; p.HipX = -2; p.HipY = -46; p.OffY = -2; p.Lean = 62; Legs(p, -27, -9, -24, 4, 130, 110); p.HNX = 23; p.HNY = -5; p.Sword = -22; p.HatY = 7; p.Hat = -12; p.Lift = 9; p.HeadRot = -20; p.Tail = 225; p.Bend = 0; p.Curl = 10; p.Face = FunkyFace.Fierce; }), (g, r) => Rip(g, r, At(4, 50), .95, -110, 1, 6));
        var smash = Ready.With(p => { p.TwoHands = true; p.HipX = -4; p.HipY = -40; p.Lean = 104; Legs(p, -20, -20, -11, -26, 160, 175); p.HNX = 14; p.HNY = 20; p.Sword = 24; p.HatY = 7; p.Hat = -30; p.Lift = 8; p.HeadRot = -34; p.Saya = 30; p.Tail = 250; p.Bend = 0; p.Curl = -30; p.Face = FunkyFace.Fierce; });
        yield return Fx(smash, (g, r) => { Rip(g, r, At(4, 40), 1, -80, 1, 8); Pt t = r.Tip with { Y = G - 3 }; Grit(g, t, -80, 140, 24, 16, 1); foreach (int a in new[] { -140, -95, -50 }) for (int i = 5; i < 12; i++) { Pt q = t + Dir(a, i); g.C.Set((int)q.X, (int)q.Y, i < 9 ? BoneW : Straw); } });
        yield return Fx(smash.With(p => { p.HipX = 2; p.HipY = -42; p.Lean = 114; Legs(p, -6, -29, 5, -27, 190, 200); p.Hat = -20; p.HatY = 4; p.Lift = 2; p.Tail = 275; }), (g, r) => Grit(g, r.Tip with { Y = G - 8 }, -80, 150, 28, 9, 2));
        // the sword has stopped, the rest of him goes over the top
        var over = Tuck.With(p => { p.Drawn = true; p.Hat = -10; p.HatY = 2; p.Tail = 190; p.Bend = 50; p.Curl = 40; p.Face = FunkyFace.Hurt; });
        FunkyPose Over(double roll, double x, double up, double hx, double hy, double sw) { var b = Spin(over, roll, x, up); Reach(b, hx, hy, sw); return b; }
        yield return Over(195, 6, 17, 12, 21, 20); yield return Over(262, 6, 14, 20, 12, 10); yield return Over(322, 2, 3, 23, 2, -20);
        // thump. Legs fold themselves.
        var sit = Ready.With(p => { p.FootTop = true; p.HipX = -2; p.HipY = -11; p.Lean = 8; p.NX = -6; p.FX = 3; p.NY = p.FY = 0; p.NR = 180; p.FR = 0; p.KneeN = -1; p.KneeF = 1; p.HNX = 8; p.HNY = 10; p.EN = 1; p.Sword = -142; p.SwordFront = false; p.HFX = 9; p.HFY = -3; p.EF = 1; p.HeadRot = 10; p.Saya = -2; p.Tail = 178; p.Bend = 20; p.Curl = 120; p.Face = FunkyFace.Sly; });
        yield return Fx(sit.With(p => { p.KneeF = -1; p.HNX = 18; p.HNY = 4; p.Sword = -50; p.HipY = -12; p.Lean = -14; p.HatY = 8; p.Hat = -14; p.Lift = 6; p.HFX = -16; p.HFY = 6; p.NX = 20; p.NY = -9; p.NR = -30; p.FX = 16; p.FY = -4; p.FR = -30; p.Tail = 230; p.Face = FunkyFace.Hurt; }), (g, r) => { Grit(g, At(-14, 2), 205, 50, 14, 6, 5); Grit(g, At(14, 2), -25, 50, 14, 6, 6); });
        yield return sit.With(p => { p.HipY = -9; p.HNX = 13; p.HNY = 6; p.Sword = -128; p.Lean = 18; p.HatY = 4; p.Hat = 6; p.HFX = -14; p.HFY = 13; p.Tail = 200; }); yield return sit.With(p => { p.Lean = 12; p.HatY = -1; p.Hat = 10; p.HeadRot = 18; p.Lift = -2; });
        // a beat for himself: sinks, sighs, chin on fist, the tail gives the hat a pat
        for (int i = 0; i < 10; i++) { int k = i; yield return sit.With(p => { p.HipY += k is > 1 and < 6 ? -1 : 0; p.Lean = new[] { 10, 6, 2, 2, 4, 8, 12, 13, 12, 10 }[k]; p.HeadRot = new[] { 14, 6, -8, -10, -4, 6, 14, 16, 14, 14 }[k]; p.Hat = new[] { 6, 0, -4, -4, 0, 2, 4, 6, 4, 4 }[k]; p.Tail = 178 + Math.Min(k, 6) * 5; p.Bend = 20 + k * 7; p.Curl = 120 + Sin(k / 9.0) * 50; if (k is > 1 and < 6) p.Face = FunkyFace.Smirk; }); }
    }

    // 10 frames over 0.32 s (32 ms each). He is moving from frame 1 to frame 6 (0.03 to 0.21 s) and can cut from frame 7.
    // Shoulder in front, chin behind it, one hand locking the other arm, hat blown back. The sword stays home.
    static IEnumerable<FunkyPose> ShoulderRush()
    {
        var ram = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -12; p.HipY = -21; p.Lean = 46; p.HNX = 0; p.HNY = 5; p.EN = -1; p.HFX = 12; p.HFY = 8; p.EF = 1; p.HeadX = -5; p.HeadY = 0; p.HeadRot = -6; p.Hat = -16; p.HatY = 1; p.Drag = 11; p.Lift = 4; p.Saya = 8; p.Tail = 190; p.Bend = 20; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        void Wake(Fig g, int k) { for (int s = 0; s < 4; s++) g.Dash(At(-36 - (s * 9 + k * 7) % 12, 10 + s * 12), 9 + (s * 5 + k * 3) % 10, s % 2 == 0 ? Fog : Straw); }
        yield return ram.With(p => { p.HipX = -10; p.HipY = -16; p.Lean = 24; p.NX = -24; p.NR = 20; p.FX = 6; p.Drag = -3; p.Lift = 0; p.Tail = 215; p.Hat = 8; });
        (double nx, double ny, double nr, double fx, double fy, double fr, double up)[] leg = { (-34, 0, 40, 12, -12, -10, 0), (-32, -12, 80, 17, 0, 0, 2), (-8, -14, 40, -14, 0, 30, -1), (15, -8, -10, -31, -9, 75, 1), (12, 0, 0, -20, -15, 60, 2), (-14, 0, 30, 14, -12, -10, 0) };
        for (int i = 0; i < 6; i++) { int k = i; var l = leg[i]; yield return Fx(ram.With(p => { p.NX = l.nx; p.NY = l.ny; p.NR = l.nr; p.FX = l.fx; p.FY = l.fy; p.FR = l.fr; p.HipY += l.up; p.Lean += k % 2 * 4; p.Drag = 12 - k % 2 * 3; p.Lift = 4 + k % 2 * 2; p.Bend += k % 2 * 8; }), (g, r) => { Wake(g, k); if (l.ny == 0) Grit(g, At((int)l.nx - 2, 2), 200, 50, 14, 6, k); if (l.fy == 0) Grit(g, At((int)l.fx - 2, 2), 200, 50, 12, 5, k + 9); }); }
        // opens up out of it, already reaching for the hilt
        yield return Fx(Stand.With(p => { p.FarHandOnHilt = true; p.HipX = -7; p.HipY = -17; p.Lean = -8; p.NX = -16; p.FX = 24; p.FR = -16; p.HNX = -17; p.HNY = 4; p.EN = 1; p.HeadRot = 6; p.Hat = -8; p.HatY = 4; p.Drag = -6; p.Lift = 4; p.Tail = 205; p.Bend = 30; p.Curl = 90; p.Face = FunkyFace.Fierce; }), (g, r) => Grit(g, At(26, 2), -20, 50, 11, 5, 3));
        yield return Stand.With(p => { p.HipX = -5; p.HipY = -22; p.Lean = 14; p.NX = -14; p.FX = 14; p.HNX = 9; p.HNY = 13; p.Hat = 5; p.Face = FunkyFace.Smirk; }); yield return Stand.With(p => { p.HipY = -27; p.Face = FunkyFace.Smirk; });
    }
}

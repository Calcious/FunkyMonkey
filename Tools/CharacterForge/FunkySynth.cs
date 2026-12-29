using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// What Funky learned from Synth Hawk, played his way: Docs/Production/08-synth-hawk.md. Robot pops, a moonwalk and a sword that thinks it is a keytar.
/// Frame k of n starts at k / n * length, and the counts put that on the hits. The game moves him, so everything happens around his feet.
/// Only hairlines, glints and chips of light are painted here. The lasers and the beam come from VfxForge.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba Cyan = Rgba.Hex("35E6FF"), Ice = Rgba.Hex("D6FBFF"), HotPink = Rgba.Hex("FF3DA5"), Violet = Rgba.Hex("5B2BC4"), Indigo = Rgba.Hex("2A2478");

    static IEnumerable<(string Name, int Fps, IEnumerable<FunkyPose> Poses)> SynthPoses()
    {
        yield return ("remix_laser_draw", 31, LaserDraw()); yield return ("remix_neon_cross", 32, NeonCross()); yield return ("remix_afterimage_array", 31, AfterimageArray());
        yield return ("remix_prism_spiral", 31, PrismSpiral()); yield return ("remix_final_transmission", 24, FinalTransmission()); yield return ("phase_shift", 27, PhaseShift());
    }
    public static IEnumerable<Clip> Synth(FunkyLook look) => SynthPoses().Select(c => Render(look, c.Name, c.Fps, false, c.Poses));

    /// <summary>Where the point of the sword is on every frame that starts a cut, in units from the feet.</summary>
    public static IEnumerable<string> Tips()
    {
        foreach (var c in SynthPoses().Concat(GrungePoses()).Concat(BassPoses()).Concat(RapPoses()))
        {
            var p = c.Poses.ToArray(); if (!Contacts.TryGetValue(c.Name, out var hits)) continue;
            foreach (int k in hits) { Pt t = FunkyRig.TipOf(p[k]); yield return $"{c.Name} frame {k}/{p.Length} at {(double)k / c.Fps:0.000} s: tip ({(t.X - CX) / 32:0.00}, {(G - t.Y) / 32:0.00})"; }
        }
    }

    /// <summary>A hairline from an angle to wherever the point of the sword is now. Flat is height over width, dir the way it turns.</summary>
    static void Hair(Fig g, FunkyRig r, Pt c, double flat, double from, int dir, double w = 4.5, bool behind = false)
    {
        Pt d = r.Tip - c; d = d with { Y = d.Y / flat }; double to = Math.Atan2(d.Y, d.X) * 180 / Math.PI, R = d.Length + .5; while ((to - from) * dir < 0) to += 360 * dir; while ((to - from) * dir > 360) to -= 360 * dir;
        int floor = G * g.W; var keep = g.C.Px[floor..]; g.Smear(c, R, R * flat, 0, from, to, w, White, Cyan, Violet, behind); keep.CopyTo(g.C.Px, floor);
    }
    /// <summary>Lit edge all the way round, or only on the side of the beam.</summary>
    static void Lit(Fig g, Rgba c, int fromX = 0) { var s = g.C.Silhouette(White); for (int y = 0; y < G; y++) for (int x = Math.Max(1, fromX); x < g.W - 1; x++) if (s.Get(x, y).A > 0 && (s.Get(x + 1, y).A == 0 || s.Get(x, y - 1).A == 0 || fromX == 0 && s.Get(x - 1, y).A == 0)) g.C.Set(x, y, c); }
    /// <summary>Square chips of light. They step instead of flying, like a picture with too few frames.</summary>
    static void Chips(Fig g, Pt at, int k, params (int x, int y)[] o) { for (int i = 0; i < o.Length; i++) if ((i + k) % 3 != 2) { int x = (int)at.X + o[i].x, y = (int)at.Y + o[i].y; if (y < G - 2) g.C.Rect(x, y, (i + k) % 3 == 0 ? 2 : 1, (i + k) % 3 == 0 ? 2 : 1, i % 2 == 0 ? Cyan : HotPink); } }

    // 11 frames over 0.35 s (32 ms each); the cut is at 0.097 s = frame 3, when he is already on the far side with the blade behind him.
    // Coil, gone, a skid on the heels, then two robot ticks and the sword is away.
    static IEnumerable<FunkyPose> LaserDraw()
    {
        var coil = Stand.With(p => { p.HipX = -9; p.HipY = -15; p.Lean = 44; p.NX = -26; p.NR = 18; p.FX = 9; p.HNX = 11; p.HNY = 13; p.HeadRot = -12; p.Hat = 7; p.Saya = -8; p.Tail = 222; p.Bend = 50; p.Curl = 140; });
        var skid = Ready.With(p => { p.HipX = -1; p.HipY = -17; p.Lean = -30; p.NX = -9; p.NR = 0; p.FX = 25; p.FR = -24; p.HNX = -23; p.HNY = 5; p.EN = 1; p.Sword = 176; p.SwordFront = false; p.HFX = 19; p.HFY = 5; p.EF = 1; p.HeadRot = 10; p.Hat = -8; p.HatY = 3; p.Drag = 11; p.Lift = 5; p.Saya = 30; p.Tail = 218; p.Bend = -20; p.Curl = -50; p.Face = FunkyFace.Fierce; });
        yield return coil;
        yield return Fx(coil.With(p => { p.HipX = -12; p.HipY = -13; p.Lean = 52; p.NX = -28; p.Hat = 11; p.Tail = 236; }), (g, r) => g.Glint(r.HaN + new Pt(3, -3), 4, White, Cyan));
        yield return Fx(Ready.With(p => { p.HipX = 0; p.HipY = -20; p.Lean = 76; p.NX = -31; p.NY = -9; p.NR = 72; p.FX = 13; p.FY = -7; p.FR = 20; p.HNX = 22; p.HNY = 0; p.Sword = -2; p.HFX = -21; p.HFY = -4; p.HeadRot = -20; p.Hat = -6; p.HatY = 2; p.Drag = 15; p.Lift = 6; p.Saya = 4; p.Tail = 182; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; }),
            (g, r) => { foreach (var (x, y, l, c) in new[] { (-26, 50, 26, Cyan), (-34, 38, 18, HotPink), (-22, 9, 30, Cyan), (-10, 58, 16, Ice) }) g.Dash(At(x, y), l, c); });
        yield return Fx(skid.With(_ => { }), (g, r) => { g.Dash(At(48, 30), 118, Cyan); Hair(g, r, At(2, 24), .26, 10, -1, 6, true); });
        yield return Fx(skid.With(p => { p.Drag = 6; p.HatY = 1; p.Hat = 2; p.Lean = -34; p.FR = -28; p.HipY = -16; }), (g, r) => { for (int s = 0; s < 3; s++) g.Dash(At(18 - s * 11, 1 + s), 7 - s, s == 1 ? HotPink : Cyan); });
        yield return skid.With(p => { p.Drag = 1; p.Lift = 0; p.HatY = 0; p.Hat = 6; p.Lean = -30; p.FR = -14; p.Sword = 180; p.Tail = 205; p.Face = FunkyFace.Smirk; });
        // tick: bolt upright, right angles only
        yield return Fx(Robot.With(p => { p.HNX = 16; p.HNY = -9; p.EN = 1; p.Sword = -90; p.HFX = -12; p.HFY = 13; p.EF = 1; }), (g, r) => g.Glint(r.HaN + Dir(-90, 30), 3, White, Cyan));
        yield return Robot.With(p => { p.HNX = 10; p.HNY = 3; p.EN = 1; p.Sword = 163; p.Blade = .5; p.SwordFront = false; p.HFX = 6; p.HFY = 13; p.HeadRot = 14; p.Hat = 4; p.Lean = 4; });
        // tock: the click of the scabbard
        yield return Fx(Stand.With(p => { p.HipY = -27; p.HNX = 9; p.HNY = 12; p.HeadRot = 18; p.Hat = 7; p.HatY = 2; p.Lift = 4; p.Tail = 90; p.Bend = 55; p.Curl = -140; p.Tail = 200; p.Face = FunkyFace.Smirk; }), (g, r) => g.Glint(r.Hip + new Pt(9, -5), 5, White, Cyan));
        yield return Stand.With(p => { p.HipY = -28; p.HNX = 7; p.HNY = 14; p.HeadRot = 18; p.Hat = 3; p.Face = FunkyFace.Smirk; }); yield return Stand.With(p => p.Face = FunkyFace.Smirk);
    }
    /// <summary>Joints at right angles, feet together, tail bent like a crank.</summary>
    static readonly FunkyPose Robot = Ready.With(p => { p.HipX = -1; p.HipY = -31; p.Lean = 0; p.NX = -7; p.FX = 7; p.HeadRot = 0; p.Tail = 180; p.Bend = 0; p.Curl = 100; p.Drag = 0; p.Face = FunkyFace.Sly; });

    // 16 frames over 0.5 s (31 ms each); the cuts are at 0.188 s = frame 6 and 0.281 s = frame 9.
    // He turns his back on the enemy and moonwalks into them. After the second cut he turns away again and never looks at the X going off.
    static IEnumerable<FunkyPose> NeonCross()
    {
        var moon = Ready.With(p => { p.Flip = true; p.HipX = -2; p.HipY = -27; p.Lean = -6; p.HNX = 8; p.HNY = 7; p.EN = 1; p.Sword = -152; p.SwordFront = false; p.HFX = 13; p.HFY = -19; p.EF = 1; p.HeadRot = 12; p.Hat = 6; p.Drag = -5; p.Tail = 196; p.Bend = 80; p.Curl = 190; p.Face = FunkyFace.Smirk; });
        // the flat foot glides back under him, the other one is up on its toes with a sharp knee, then they swap
        (double nx, double nr, double fx, double fr, double hx, double hy, double head)[] step = { (18, 0, -9, 58, 1, 1, 12), (5, 0, -8, 62, -2, 2, 4), (-14, 0, 5, 64, -4, 0, 14), (-12, 58, 16, 0, 0, 1, 20), (-9, 64, 0, 0, -3, 2, 8) };
        for (int i = 0; i < step.Length; i++)
        {
            var s = step[i]; int k = i; yield return Fx(moon.With(p => { p.NX = s.nx; p.NR = s.nr; p.NY = s.nr > 0 ? -5 : 0; p.FX = s.fx; p.FR = s.fr; p.FY = s.fr > 0 ? -5 : 0; p.HipX += s.hx; p.HipY += s.hy; p.HeadRot = s.head; p.Curl += Sin(k / 5.0) * 50; p.Bend += Cos(k / 5.0) * 20; }),
                (g, r) => { int f = (int)(s.nr > 0 ? s.fx : s.nx); for (int j = 0; j < 2; j++) g.Dash(At(f + 16 + j * 7 + 8, 1 + j * 2), 7 - j * 2, j == 0 ? Cyan : HotPink); });
        }
        yield return Ready.With(p => { p.Back = true; p.HipX = 1; p.HipY = -27; p.Lean = -8; p.NX = -10; p.NY = -5; p.NR = 40; p.FX = 10; p.HNX = -9; p.HNY = -22; p.EN = -1; p.Sword = -118; p.SwordFront = false; p.HFX = 18; p.HFY = 6; p.Drag = -8; p.Lift = 5; p.Hat = 6; p.HatY = 2; p.Tail = 30; p.Bend = -60; p.Curl = -80; });
        var one = Ready.With(p => { p.HipX = 4; p.HipY = -16; p.Lean = 44; p.NX = -24; p.NR = 30; p.FX = 20; p.HNX = 20; p.HNY = 11; p.Sword = 31; p.HFX = -18; p.HFY = -13; p.Drag = 9; p.Lift = 7; p.HeadRot = -16; p.Hat = -9; p.HatY = 3; p.Tail = 240; p.Bend = -20; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        yield return Fx(one.With(_ => { }), (g, r) => Hair(g, r, At(14, 35), .9, -130, 1)); yield return one.With(p => { p.Drag = 2; p.Lift = 1; p.HatY = 0; p.Hat = 2; p.Lean = 48; p.HipY = -15; });
        yield return Ready.With(p => { p.Back = true; p.HipX = 4; p.HipY = -17; p.Lean = 14; p.NX = -14; p.FX = 17; p.HNX = -15; p.HNY = 17; p.EN = 1; p.Sword = 158; p.SwordFront = false; p.HFX = 17; p.HFY = -12; p.EF = 1; p.Drag = -8; p.Lift = 5; p.Tail = 8; p.Bend = -60; p.Curl = -70; });
        // the second one lifts him onto one set of toes, other leg thrown over his head
        var two = Ready.With(p => { p.HipX = 2; p.HipY = -31; p.Lean = -34; p.NX = 0; p.NR = 40; p.NY = -5; p.FX = 28; p.FY = -31; p.FR = -58; p.KneeF = -1; p.SwordFront = true; p.HNX = 20; p.HNY = -10; p.EN = 1; p.Sword = -44; p.HFX = -20; p.HFY = 8; p.Drag = 5; p.Lift = -6; p.HeadRot = 16; p.Hat = 8; p.Tail = 172; p.Bend = 10; p.Curl = -60; p.Face = FunkyFace.Fierce; });
        yield return Fx(two.With(_ => { }), (g, r) => Hair(g, r, At(2, 44), .85, 120, -1)); yield return two.With(p => { p.Drag = 0; p.Lift = -2; p.Lean = -38; p.FY = -34; p.Sword = -50; });
        var cool = moon.With(p => { p.HipX = 1; p.HipY = -28; p.Lean = -10; p.NX = -9; p.FX = 10; p.HeadRot = 22; p.Hat = 10; p.Drag = 7; p.Lift = 3; p.Curl = 230; });
        yield return Ready.With(p => { p.Back = true; p.HipX = 0; p.HipY = -29; p.Lean = 0; p.NX = -6; p.FX = 8; p.HNX = 6; p.HNY = -22; p.Sword = -96; p.SwordFront = false; p.HFX = -4; p.HFY = 14; p.Drag = 8; p.Lift = 6; p.Tail = 70; p.Bend = 60; p.Curl = 60; });
        yield return cool.With(p => { p.Drag = 11; p.Lift = 6; p.HatY = 2; p.HeadRot = 10; }); yield return Fx(cool.With(_ => { }), (g, r) => g.Glint(r.HaN + Dir(-152, 28), 4, White, Cyan)); yield return cool.With(p => { p.Drag = 2; p.Lift = 0; p.HipY = -27; p.Curl = 250; });
        yield return Ready.With(p => { p.HipY = -26; p.Lean = 8; p.Drag = -4; p.Face = FunkyFace.Smirk; p.Sword = -70; p.HNX = 13; p.HNY = 4; });
    }

    // 22 frames over 0.71 s (32 ms each); the cuts are at 0.129 s = frame 4, 0.290 s = frame 9 and 0.452 s = frame 14.
    // A wind-up toy with a sword: snap, overshoot by a pixel, freeze. Then the battery runs out.
    static IEnumerable<FunkyPose> AfterimageArray()
    {
        // right angles on every joint; the kick-back frame is what makes it read as a machine
        FunkyPose Jolt(FunkyPose a, double lean, double up) => a.With(p => { p.Lean += lean; p.HipY -= up; p.HNY -= up; p.HFY += up * 2; p.Drag *= .3; p.Lift = -up; p.HatY = 0; p.Hat *= -.5; });
        yield return Robot.With(p => { p.HipY = -28; p.HeadRot = 16; p.HNX = 12; p.HNY = 13; p.EN = -1; p.Sword = 60; p.HFX = -12; p.HFY = 13; p.EF = 1; });
        yield return Robot.With(p => { p.HeadRot = -8; p.HNX = 16; p.HNY = -9; p.Sword = -90; p.HFX = -12; p.HFY = 13; p.EF = 1; p.HatY = 1; });
        var load = Robot.With(p => { p.Lean = -6; p.HNX = -12; p.HNY = -13; p.EN = -1; p.Sword = -90; p.SwordFront = false; p.HFX = 12; p.HFY = 13; p.EF = -1; p.FX = 13; p.FY = -15; p.HeadRot = 10; p.Tail = 180; p.Curl = 150; });
        yield return load; yield return load.With(p => { p.FY = -18; p.Lean = -10; p.Sword = -104; });
        // A: the stiff arm, level as a table
        var a = Robot.With(p => { p.HipX = 1; p.HipY = -24; p.Lean = 6; p.NX = -20; p.FX = 18; p.HNX = 25; p.HNY = -1; p.Sword = 0; p.HFX = -12; p.HFY = -13; p.EF = -1; p.Drag = 8; p.Lift = 3; p.Hat = -6; p.HatY = 2; p.Tail = 180; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Fx(a.With(_ => { }), (g, r) => { Hair(g, r, At(2, 38), .22, 185, -1); Chips(g, r.HaN, 0, (38, -9), (43, -4), (40, 6)); }); yield return Jolt(a, -5, 2); yield return Jolt(a, -3, 0);
        var goal = Robot.With(p => { p.HipX = 2; p.HNX = 12; p.HNY = -13; p.Sword = -90; p.HFX = -12; p.HFY = -13; p.EF = -1; p.NX = -16; p.NY = -15; p.NR = 12; p.FX = 8; p.HeadRot = -10; p.HatY = 2; p.Tail = 200; p.Curl = 140; });
        yield return goal.With(p => { p.Back = true; p.SwordFront = false; p.HNX = -12; p.EN = -1; p.HFX = 12; p.EF = 1; p.Sword = -90; p.Tail = 0; p.Curl = -100; }); yield return goal.With(p => { p.HNX = 2; p.HNY = -25; p.Sword = -100; p.SwordFront = false; p.HipY = -32; });
        // B: the forearm drops like a gate
        var b = Robot.With(p => { p.HipX = 4; p.HipY = -21; p.Lean = 22; p.NX = -14; p.FX = 22; p.HNX = 19; p.HNY = 12; p.EN = -1; p.Sword = 40; p.HFX = -12; p.HFY = 13; p.EF = 1; p.Drag = 3; p.Lift = 9; p.HatY = 5; p.Hat = -8; p.HeadRot = -8; p.Tail = 262; p.Bend = 0; p.Curl = -110; p.Face = FunkyFace.Fierce; });
        yield return Fx(b.With(_ => { }), (g, r) => { Hair(g, r, At(6, 44), .95, -115, 1); Chips(g, r.HaN + Dir(40, 33), 1, (4, -8), (7, -2), (-7, -5)); }); yield return Jolt(b, -6, 2); yield return Jolt(b, -4, 1);
        var crank = Robot.With(p => { p.HipX = -4; p.HipY = -25; p.Lean = -12; p.NX = -12; p.FX = 12; p.FY = -18; p.FR = 0; p.HNX = -14; p.HNY = 12; p.EN = 1; p.Sword = 180; p.SwordFront = false; p.HFX = 12; p.HFY = -13; p.EF = 1; p.HeadRot = -14; p.Tail = 180; p.Curl = -100; });
        yield return crank; yield return crank.With(p => { p.HipX = -7; p.Lean = -18; p.FY = -21; p.HNX = -18; p.Hat = -5; });
        // C: everything it has left, tail straight up like an aerial
        var c = Robot.With(p => { p.HipX = 5; p.HipY = -13; p.Lean = 30; p.NX = -29; p.NR = 26; p.FX = 25; p.HNX = 25; p.HNY = 0; p.Sword = -5; p.HFX = -24; p.HFY = -4; p.Drag = 12; p.Lift = 6; p.HatY = 3; p.Hat = -8; p.HeadRot = -8; p.Tail = 252; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        yield return Fx(c.With(_ => { }), (g, r) => { Hair(g, r, At(8, 28), .22, 185, -1); Chips(g, r.HaN, 2, (39, -9), (44, -3), (41, 5), (36, 9)); }); yield return Jolt(c, -4, 2); yield return Jolt(c, -2, 0).With(p => { p.HipY = -14; p.Tail = 256; });
        // battery empty: folds at the waist, arms swinging from the shoulders
        var off = Robot.With(p => { p.HipX = -3; p.HipY = -25; p.Lean = 78; p.NX = -10; p.FX = 10; p.HNX = 3; p.HNY = 21; p.Sword = 70; p.HFX = 1; p.HFY = 21; p.HeadRot = 26; p.Hat = 8; p.Lift = -3; p.Tail = 120; p.Bend = 0; p.Curl = 0; });
        yield return Mix2(c, off, .6).With(p => { p.HNX = 12; p.HNY = 17; p.Tail = 200; }); yield return off; yield return off.With(p => { p.HNX = -4; p.HFX = 6; p.Sword = 104; p.HipY = -24; p.Lean = 82; });
        yield return Fx(Robot.With(p => { p.HipY = -32; p.HNX = 17; p.HNY = -8; p.Sword = -80; p.HFX = -12; p.HFY = 13; p.HatY = 6; p.Hat = -6; p.Lift = -5; p.Tail = 215; p.Curl = 120; p.Face = FunkyFace.Smirk; }), (g, r) => g.Glint(r.HeadAt + new Pt(4, -8), 3, White, Cyan));
        yield return Ready.With(p => p.Face = FunkyFace.Smirk);
    }

    // 22 frames over 0.71 s (32 ms each); the blade comes round to the front at 0.097 s = frame 3, 0.226 s = frame 7 and 0.355 s = frame 11.
    // A human drill bit that climbs out of its own twist, then forgets to come down: legs crossed, sword balanced on the tail.
    static IEnumerable<FunkyPose> PrismSpiral()
    {
        var wind = Ready.With(p => { p.Back = true; p.HipX = -1; p.HipY = -16; p.Lean = 26; p.NX = 9; p.FX = -10; p.HNX = -17; p.HNY = 12; p.EN = 1; p.Sword = 172; p.SwordFront = false; p.HFX = -10; p.HFY = 13; p.HeadRot = 0; p.Tail = 20; p.Bend = 60; p.Curl = 160; p.Hat = 6; });
        yield return Ready.With(p => { p.HipX = -3; p.HipY = -18; p.Lean = 34; p.NX = 4; p.FX = -8; p.HNX = -12; p.HNY = 14; p.Sword = 168; p.SwordFront = false; p.HFX = 10; p.HFY = 14; p.EF = -1; p.Tail = 200; p.Bend = 120; });
        yield return wind; yield return wind.With(p => { p.HipY = -13; p.Lean = 34; p.HNX = -19; p.HNY = 9; p.Hat = 10; p.Drag = -5; });
        for (int i = 0; i < 12; i++)
        {
            // one turn is four frames; the arm climbs from the hip to over the hat while he turns
            double a = i * 90 + 14, up = i / 11.0; int q = i % 4, k = i; bool fl = q is 1 or 2; double s = fl ? 180 - a : a, c = Math.Cos(s * Math.PI / 180), n = Math.Sin(s * Math.PI / 180), tilt = (fl ? -1 : 1) * 13 * Cos(i / 4.0);
            yield return Fx(Ready.With(p =>
            {
                p.Flip = fl; p.Back = q is 2 or 3; p.HipX = 0; p.HipY = -35; p.OffY = -4 - Math.Min(i, 5) * 2; p.Lean = 0; p.Roll = tilt; p.HeadRot = -tilt * .5; Legs(p, q % 2 == 0 ? -4 : 5, 27, q % 2 == 0 ? 6 : -4, 19, 70, 50); p.KneeF = q % 2 == 0 ? -1 : 1;
                p.HNX = Math.Max(9, 24 * c); p.HNY = 13 - up * 34; p.EN = up < .5 ? 1 : -1; p.Sword = -tilt - up * 16 + 8; p.Blade = Math.Max(.4, Math.Abs(c)); p.SwordFront = q < 2; p.HFX = q % 2 == 0 ? -10 : 10; p.HFY = 14 - up * 30; p.EF = q % 2 == 0 ? 1 : -1;
                p.Drag = q % 2 == 0 ? 6 : -6; p.Lift = 4 + up * 3; p.HatY = 1 + up * 3; p.Hat = tilt * .6; p.Tail = 118 - tilt; p.Bend = q % 2 == 0 ? 95 : -95; p.Curl = q % 2 == 0 ? 150 : -150; p.Face = FunkyFace.Fierce;
            }), (g, r) =>
            {
                double y = G - r.HaN.Y; Rgba[] prism = { Cyan, HotPink, Violet };
                g.Smear(At(0, y), 52, 9, 0, s + (fl ? 150 : -150) + (fl ? 0 : 0), s, 2.6, White, prism[k % 3], Indigo, true);
                for (int j = 0; j < 4; j++) { double z = j * 90 + k * 74; Pt o = At(Math.Cos(z * Math.PI / 180) * (30 + j * 4), y - 16 - j * 11); if (o.Y < G - 3 && g.C.Get((int)o.X, (int)o.Y).A == 0) g.C.Rect((int)o.X, (int)o.Y, 1 + j % 2, 2, prism[(j + k) % 3]); }
            });
        }
        yield return Fx(Spread.With(p => { p.Drawn = true; p.HipY = -38; p.OffY = -12; p.Lean = 0; p.HNX = 19; p.HNY = -16; p.EN = 1; p.Sword = -48; p.HFX = -20; p.HFY = -14; p.EF = -1; p.HatY = 7; p.Hat = 0; p.Lift = 6; Legs(p, -18, 18, 18, 16, 40, -20); p.Face = FunkyFace.Smirk; }), (g, r) => g.Glint(r.HaN + Dir(-48, 33), 5, White, Cyan));
        var lotus = Stand.With(p => { p.Drawn = true; p.Held = Grip.Tail; p.FarHandOnHilt = false; p.FootTop = true; p.HipX = 0; p.HipY = -20; p.OffY = -16; p.Lean = 0; Legs(p, -4, 5, 5, 6, 180, 0); p.KneeN = -1; p.KneeF = 1; p.HNX = -13; p.HNY = 12; p.EN = 1; p.HFX = 13; p.HFY = 12; p.EF = -1; p.HeadRot = 0; p.Tail = 196; p.Bend = 90; p.Curl = 10; p.Sword = -90; p.Saya = 8; p.Face = FunkyFace.Smirk; });
        for (int i = 0; i < 4; i++) { int k = i; yield return Fx(lotus.With(p => { p.OffY += new[] { -3, -4, -3, -1 }[k]; p.HatY = new[] { 6, 7, 6, 4 }[k]; p.Hat = new[] { 6, 0, -5, 0 }[k]; p.Sword = new[] { -80, -90, -98, -92 }[k]; p.Bend += k * 4; p.Lift = new[] { 5, 1, -2, 2 }[k]; }), (g, r) => { Chips(g, At(0, 14), k, (-26, 2), (24, -5), (-18, -12), (31, -26), (-34, -30)); }); }
        var fall = Spread.With(p => { p.Drawn = true; p.HNX = 20; p.HNY = -8; p.EN = 1; p.Sword = -50; p.HFX = -18; p.HFY = -10; p.EF = -1; p.OffY = -8; p.Face = FunkyFace.Smirk; });
        yield return fall.With(p => { p.HipY = -32; Legs(p, -12, 21, 13, 18, 40, 0); p.OffY = -14; p.HatY = 3; }); yield return fall;
    }

    // 24 frames over 1.0 s (42 ms each); the beam starts at 0.5 s = frame 12 and he holds it to frame 18 (0.75 s), blade dead level.
    // Backflip out of trouble, wide stance, four notes to tune up, then the chord. The recoil slides him back on his heels.
    static IEnumerable<FunkyPose> FinalTransmission()
    {
        var keys = Ready.With(p => { p.Held = Grip.Body; p.GX = -5; p.GY = -6; p.Sword = -24; p.HipX = -2; p.HipY = -24; p.Lean = -14; p.NX = -20; p.FX = 18; p.HNX = 11; p.HNY = 13; p.EN = 1; p.HFX = 19; p.EF = 1; p.HeadRot = 4; p.Saya = 40; p.Tail = 196; p.Bend = 60; p.Curl = 160; p.Face = FunkyFace.Smirk; });
        var flip = Tuck.With(p => { p.Drawn = true; p.HNX = 17; p.HNY = 4; p.Sword = -30; p.Hat = -10; p.HatY = 1.5; p.Drag = -3; p.Tail = 190; p.Bend = 60; p.Curl = 40; });
        yield return Ready.With(p => { p.HipX = 2; p.HipY = -14; p.Lean = 44; p.NX = -16; p.FX = 14; p.HNX = 17; p.HNY = 12; p.Sword = -10; p.HFX = 14; p.HFY = 14; p.HeadRot = -16; p.Hat = 6; p.Tail = 230; });
        yield return Ready.With(p => { p.HipX = -6; p.HipY = -32; p.Lean = -34; p.NX = 5; p.NY = -5; p.NR = 40; p.FX = 13; p.FY = -20; p.FR = -30; p.HNX = 6; p.HNY = -22; p.EN = 1; p.Sword = -60; p.HFX = -6; p.HFY = -22; p.Lift = -6; p.Hat = 6; p.Tail = 140; p.Bend = 10; p.Curl = 0; });
        foreach (var (roll, up) in new[] { (-95, 26), (-185, 32), (-275, 24) }) yield return Spin(flip, roll, 0, up);
        yield return Fx(Ready.With(p => { p.HipX = -4; p.HipY = -14; p.Lean = 34; p.NX = -24; p.NR = 10; p.FX = 18; p.HNX = 17; p.HNY = 11; p.Sword = -16; p.HFX = -17; p.HFY = -10; p.HatY = 7; p.Hat = -10; p.Lift = 8; p.Drag = -6; p.Tail = 246; p.Bend = 20; p.Curl = 60; }), (g, r) => { foreach (int x in new[] { 34, 28, -14 }) g.Dash(At(x, 1), 6, x == 28 ? HotPink : Cyan); });
        // slings it round and tunes up: hip left, hip right, the head answers
        yield return keys.With(p => { p.HipY = -27; p.Sword = -52; p.HNX = 8; p.HNY = 16; p.HatY = 2; p.Lift = 3; p.HeadRot = -8; });
        (double hx, double lean, double sw, double hnx, double hny, double head, double hf, double toe)[] note = { (3, -20, -22, 12, 9, 14, 21, 0), (-6, -6, -30, 9, 17, -8, 16, -5), (4, -22, -20, 14, 10, 16, 22, 0) };
        for (int i = 0; i < 3; i++) { var n = note[i]; int k = i; yield return Fx(keys.With(p => { p.HipX = n.hx; p.Lean = n.lean; p.Sword = n.sw; p.HNX = n.hnx; p.HNY = n.hny; p.HeadRot = n.head; p.Hat = -n.head * .4; p.HFX = n.hf; p.FY = n.toe; p.FR = n.toe * 4; p.Drag = -n.hx * .8; p.Curl = 160 + k * 40; p.Bend = 60 + k % 2 * 30; }), (g, r) => { Frets(g, r, k); Chips(g, r.HaF, k, (6, -10), (12, -15), (17, -9)); }); }
        // the arm goes up and the whole tower holds its breath
        var wind = keys.With(p => { p.HipX = -4; p.HipY = -21; p.Lean = -26; p.HNX = -7; p.HNY = -23; p.EN = -1; p.Sword = -16; p.HFX = 21; p.HeadRot = -10; p.Hat = -4; p.Tail = 170; p.Bend = 50; p.Curl = 90; });
        yield return Fx(wind.With(_ => { }), (g, r) => Frets(g, r, 1)); yield return Fx(wind.With(p => { p.HipY = -19; p.Lean = -30; p.HNX = -12; p.HNY = -21; p.Sword = -10; p.Drag = -3; }), (g, r) => { Frets(g, r, 0); g.Glint(r.HaN + new Pt(0, -5), 5, White, Cyan); });
        var beam = keys.With(p => { p.HipX = -5; p.HipY = -20; p.Lean = -12; p.GX = 0; p.GY = -7; p.Sword = 0; p.NX = -27; p.NR = 0; p.FX = 20; p.FR = -14; p.HNX = 9; p.HNY = 16; p.HFX = 19; p.HeadRot = 12; p.Drag = 10; p.Lift = 6; p.HatY = 5; p.Hat = -16; p.Tail = 192; p.Bend = -10; p.Curl = -40; p.Saya = 34; p.Face = FunkyFace.Fierce; });
        for (int i = 0; i < 7; i++)
        {
            int k = i; yield return Fx(beam.With(p =>
            {
                p.HipX -= Math.Min(k, 3); p.HipY += new[] { 0, 2, 1, 2, 3, 2, 3 }[k]; p.Lean += new[] { 6, -2, -6, -10, -14, -16, -12 }[k]; p.HeadRot = new[] { 16, 8, 0, -12, -20, -22, -14 }[k]; p.HatY = new[] { 7, 5, 4, 5, 4, 5, 2 }[k]; p.Hat = new[] { -18, -12, -16, -10, -14, -10, -6 }[k];
                p.Drag = new[] { 13, 9, 12, 9, 12, 8, 4 }[k]; p.Lift = new[] { 9, 5, 7, 4, 7, 4, 1 }[k]; p.HFX = 15 + k % 3; p.Bend = -10 + Sin(k / 3.0) * 26; p.Curl = -40 - Cos(k / 3.0) * 50; p.FR = -14 - k % 2 * 5; if (k > 3) p.Face = FunkyFace.Smirk;
                // the body rocks, the blade does not: put the guard at a fixed point and the strumming hand just behind it
                Pt guard = new Pt(6, -29) - new Pt(p.HipX, p.HipY), b = guard.Rotate(-p.Lean), hand = guard - new Pt(-2.5, -15).Rotate(p.Lean) + new Pt(-2 - k % 2 * 3, 5 - k % 2 * 4); p.GX = b.X; p.GY = b.Y; p.HNX = hand.X; p.HNY = hand.Y;
            }), (g, r) => { Lit(g, k == 0 ? White : k % 2 == 0 ? Ice : Cyan, CX + 4); Frets(g, r, k); if (k < 5) g.Dash(At(22 + k % 2 * 3, 1), 6, k % 2 == 0 ? Cyan : HotPink); });
        }
        // lets it ring, hands off, and the tail catches the sword before it falls
        yield return keys.With(p => { p.HipY = -20; p.Lean = 8; p.Sword = 6; p.HNX = 8; p.HNY = 19; p.HeadRot = 24; p.Hat = 4; p.Lift = -3; p.Drag = 0; p.Tail = 200; });
        var bow = Ready.With(p => { p.Held = Grip.Tail; p.HipX = 0; p.HipY = -29; p.Lean = -8; p.NX = -10; p.FX = 10; p.HNX = -14; p.HNY = 12; p.EN = 1; p.HFX = 17; p.HFY = -17; p.EF = 1; p.HeadRot = 0; p.Tail = 212; p.Bend = 60; p.Curl = 10; p.Sword = -20; p.Face = FunkyFace.Smirk; });
        yield return bow.With(p => { p.Sword = 210; p.HFX = 14; p.HFY = 2; p.HipY = -26; p.Lift = 3; }); yield return bow.With(p => { p.Sword = -60; p.HornF = true; p.HatY = 2; }); yield return bow.With(p => { p.Sword = -20; p.HornF = true; p.Hat = 5; p.HeadRot = 12; });
        yield return Ready.With(p => { p.HipY = -26; p.Lean = 10; p.Sword = -64; p.HNX = 14; p.HNY = 6; p.Face = FunkyFace.Smirk; });
    }
    /// <summary>Four keys of light along the blade, the pressed one white.</summary>
    static void Frets(Fig g, FunkyRig r, int k) { Pt d = Dir(Ang(r.Handle, r.Tip)); for (int i = 0; i < 5; i++) { Pt q = r.Handle + d * (8 + i * 3) + new Pt(d.Y, -d.X) * 2; g.C.Rect((int)Math.Floor(q.X), (int)Math.Floor(q.Y) - (i == k % 5 ? 2 : 1), 2, i == k % 5 ? 2 : 1, i == k % 5 ? White : i % 2 == 0 ? Cyan : HotPink); } }

    // 6 frames over 0.22 s (37 ms each). Folds shut at frame 2, is only light on frame 3, opens on the far side. The game moves him between 2 and 3.
    static IEnumerable<FunkyPose> PhaseShift()
    {
        var shut = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -1; p.HipY = -31; p.Lean = 0; p.NX = -4; p.FX = 4; p.NY = p.FY = -4; p.NR = p.FR = 48; p.HNX = 12; p.HNY = -4; p.EN = 1; p.HFX = -3; p.HFY = 2; p.EF = 1; p.HeadRot = 0; p.Hat = 0; p.Saya = 62; p.Tail = 215; p.Bend = 60; p.Curl = 20; });
        yield return Fx(shut.With(p => { p.HipY = -26; p.NY = p.FY = 0; p.NR = p.FR = 0; p.NX = -7; p.FX = 8; p.Hat = 6; p.HeadRot = 10; p.Tail = 190; p.Curl = 120; }), (g, r) => Lit(g, Cyan));
        yield return Fx(shut.With(p => p.Lift = -5), (g, r) => Fold(g, .42, 1.06, .45)); yield return Fx(shut.With(_ => { }), (g, r) => { Fold(g, .12, 1.12, .85); Beam(g, 2, 98); });
        yield return Fx(shut.With(_ => { }), (g, r) => { Array.Clear(g.C.Px); Beam(g, 3, 112); g.Glint(At(0, 46), 9, White, Cyan); });
        yield return Fx(shut.With(p => { p.HNX = -20; p.HNY = -4; p.EN = -1; p.HFX = 20; p.HFY = -6; p.EF = 1; p.Lift = 6; p.HatY = 3; p.Tail = 230; }), (g, r) => Fold(g, .5, 1.05, .4));
        yield return Fx(Stand.With(p => { p.FarHandOnHilt = false; p.HipY = -23; p.HipX = -2; p.Lean = 14; p.NX = -16; p.FX = 14; p.HNX = -19; p.HNY = 8; p.EN = 1; p.HFX = 19; p.HFY = 3; p.EF = 1; p.HatY = 3; p.Hat = -7; p.Lift = 4; p.Tail = 215; p.Bend = 40; p.Curl = 100; p.Face = FunkyFace.Smirk; }), (g, r) => Lit(g, Cyan));
    }
    /// <summary>Squeezes the finished picture toward the line through his feet and turns it into light by that amount.</summary>
    static void Fold(Fig g, double kx, double ky, double light)
    {
        var s = (Rgba[])g.C.Px.Clone(); Array.Clear(g.C.Px);
        for (int y = 0; y < G; y++) for (int x = 0; x < g.W; x++)
        {
            int sx = (int)Math.Floor(CX + (x + .5 - CX) / kx), sy = (int)Math.Floor(G - (G - y - .5) / ky); if (sx < 0 || sy < 0 || sx >= g.W || sy >= g.H) continue; Rgba c = s[sy * g.W + sx]; if (c.A == 0) continue;
            double l = (c.R * .3 + c.G * .59 + c.B * .11) / 255; g.C.Px[y * g.W + x] = Rgba.Lerp(c, l > .55 ? White : l > .2 ? Cyan : Violet, light);
        }
        g.Rim(_ => Cyan, 1, 0); g.Rim(_ => Ice, -1, 0);
    }
    static void Beam(Fig g, int half, int tall)
    {
        for (int up = 1; up < tall; up++) { double t = (double)up / tall; int w = (int)Math.Round(half * Math.Pow(Math.Sin(Math.PI * Math.Clamp(t * .92 + .06, 0, 1)), .5)); for (int x = -w; x <= w; x++) g.C.Set(CX + x, G - up, Math.Abs(x) < Math.Max(1, w) ? White : up % 4 == 0 ? HotPink : Cyan); }
    }
}

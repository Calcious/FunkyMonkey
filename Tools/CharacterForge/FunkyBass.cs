using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// What Funky learned from Bass Peacock, played his way: Docs/Production/10-bass-peacock.md. The set is a dubstep track: a build-up, two flights, a flying record and one stomp.
/// Frame k of n starts at k / n * length, and the counts put that on the hits. The game moves him, so everything happens around his feet.
/// Only strings of light dots are painted here. Slashes, waves and shockwaves come from VfxForge.
/// </summary>
public static partial class FunkyClips
{
    static readonly Rgba Pearl = Rgba.Hex("F3ECFF"), Aqua = Rgba.Hex("4FE8E0"), Ultra = Rgba.Hex("A45CFF");

    static IEnumerable<(string Name, int Fps, IEnumerable<FunkyPose> Poses)> BassPoses()
    {
        yield return ("remix_bass_drop", 35, BuildUp()); yield return ("remix_subwoofer_swing", 50, SubwooferSwing()); yield return ("remix_wub_wub_waltz", 41, WubWaltz());
        yield return ("remix_resonance_spin", 36, ResonanceSpin()); yield return ("remix_earthshaker", 25, Earthshaker()); yield return ("bass_leap", 33, BassLeap());
    }
    public static IEnumerable<Clip> Bass(FunkyLook look) => BassPoses().Select(c => Render(look, c.Name, c.Fps, false, c.Poses));

    /// <summary>A string of round lights from an angle to the point of the sword: big and pale at the blade, small and violet at the far end.</summary>
    static void Lamps(Fig g, FunkyRig r, Pt c, double flat, double from, int dir)
    {
        Pt d = r.Tip - c; d = d with { Y = d.Y / flat }; double to = Math.Atan2(d.Y, d.X) * 180 / Math.PI, R = d.Length; while ((to - from) * dir < 0) to += 360 * dir; while ((to - from) * dir > 360) to -= 360 * dir;
        int n = Math.Max(2, (int)(Math.Abs(to - from) / 360 * 2 * Math.PI * R * (1 + flat) / 2 / 7));
        for (int i = 1; i < n; i++)
        {
            double t = 1 - (double)i / n, a = from + (to - from) * t; Pt o = Dir(a, R); Lamp(g, c + o with { Y = o.Y * flat }, t > .6 ? 2 : 1, t > .8 ? Pearl : t > .55 ? Aqua : t > .28 ? Mag : Violet);
        }
    }
    static void Lamp(Fig g, Pt q, int size, Rgba k) { for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) { int u = (int)q.X + x, v = (int)q.Y + y; if (u > 1 && v > 1 && u < g.W - 2 && v < G - 1 && g.C.Get(u, v).A == 0) { g.C.Set(u, v, k); g.M[v * g.W + u] = Mat.Fx; } } }
    static FunkyPose Rdy(Action<FunkyPose> f) => Ready.With(f);

    // 39 frames over 1.10 s (28 ms each); the cuts are at 0.113, 0.282, 0.423, 0.536, 0.649, 0.733, 0.818 and 0.874 s = frames 4, 10, 15, 19, 23, 26, 29 and 31.
    // A drum roll. It starts as a bored flick of the wrist with one hand behind his back and runs away with him: hip, knee, back turned, tail, foot, both hands in the air, everything.
    static IEnumerable<FunkyPose> BuildUp()
    {
        // count-in: heel, toe, the blade idly turning
        var cool = Rdy(p => { p.HipX = -3; p.HipY = -28; p.Lean = -2; p.NX = -10; p.FX = 11; p.HNX = 13; p.HNY = 13; p.Sword = -60; p.HFX = -12; p.HFY = 13; p.EF = 1; p.HeadRot = 10; p.Hat = 5; p.Tail = 172; p.Bend = 60; p.Curl = 160; p.Face = FunkyFace.Sly; });
        yield return cool.With(p => { p.FY = -5; p.FR = -24; p.HipY = -27; }); yield return cool.With(p => { p.HNX = 11; p.HNY = 8; p.Sword = -120; p.SwordFront = false; p.HeadRot = 14; });
        yield return cool.With(p => { p.FY = -6; p.FR = -28; p.HNX = 8; p.HNY = 2; p.Sword = -160; p.SwordFront = false; p.HipY = -26; }); yield return cool.With(p => { p.HNX = 9; p.HNY = -4; p.Sword = -120; p.SwordFront = false; p.HipX = -4; });
        // 1: from the wrist, not even looking
        var c1 = cool.With(p => { p.HipX = -1; p.HNX = 21; p.HNY = 5; p.Sword = 6; p.HeadRot = 16; p.Hat = 7; p.Drag = 3; });
        yield return Fx(c1, (g, r) => Lamps(g, r, At(8, 46), .8, -95, 1)); yield return c1.With(p => { p.Sword = 14; p.Drag = 0; });
        yield return c1.With(p => { p.HNX = 17; p.HNY = 13; p.Sword = 62; p.FY = -4; p.FR = -20; }); yield return c1.With(p => { p.HipX = -5; p.HNX = 9; p.HNY = 18; p.Sword = 120; p.HipY = -26; p.HeadRot = 6; p.Lean = 6; });
        yield return cool.With(p => { p.HipX = -7; p.HipY = -25; p.Lean = 12; p.HNX = -4; p.HNY = 20; p.Sword = 148; p.FX = 8; p.FY = -7; p.FR = 0; p.HeadRot = 2; p.Hat = 2; p.Tail = 190; }); yield return cool.With(p => { p.HipX = -6; p.HipY = -23; p.Lean = 10; p.HNX = -8; p.HNY = 20; p.Sword = 152; p.FX = 14; p.FY = -4; p.Tail = 205; });
        // 2: the hip does it, the arm only follows
        var c2 = Rdy(p => { p.HipX = 7; p.HipY = -26; p.Lean = -24; p.NX = -8; p.NY = -5; p.NR = 48; p.FX = 16; p.HNX = 22; p.HNY = 0; p.Sword = -30; p.HFX = -14; p.HFY = 12; p.EF = 1; p.HeadRot = 14; p.Hat = 8; p.Drag = -5; p.Lift = -2; p.Tail = 150; p.Bend = 30; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        yield return Fx(c2, (g, r) => Lamps(g, r, At(4, 40), .9, 120, -1)); yield return c2.With(p => { p.Sword = -44; p.HNY = -5; p.HipX = 5; p.Drag = 2; });
        yield return Rdy(p => { p.HipX = -5; p.HipY = -27; p.Lean = 8; p.NX = -8; p.FX = 8; p.FY = -12; p.FR = 10; p.HNX = 12; p.HNY = -18; p.EN = 1; p.Sword = -96; p.HFX = 16; p.HFY = 2; p.HeadRot = -6; p.Drag = 5; p.Tail = 195; p.Bend = 50; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipX = -6; p.HipY = -28; p.Lean = -2; p.NX = -6; p.FX = 15; p.FY = -24; p.FR = -10; p.HNX = -4; p.HNY = -16; p.EN = -1; p.Sword = -170; p.SwordFront = false; p.HFX = 19; p.HFY = -9; p.HeadRot = 0; p.Hat = -4; p.Tail = 215; p.Bend = 40; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipX = -6; p.HipY = -27; p.Lean = 12; p.NX = -7; p.FX = 18; p.FY = -28; p.FR = -14; p.HNX = -14; p.HNY = 14; p.EN = 1; p.Sword = 130; p.SwordFront = false; p.HFX = 20; p.HFY = -13; p.Hat = -6; p.HatY = 1; p.Tail = 235; p.Bend = 20; p.Face = FunkyFace.Smirk; });
        // 3: underneath his own knee
        var c3 = Rdy(p => { p.HipX = -5; p.HipY = -23; p.Lean = 28; p.NX = -8; p.FX = 19; p.FY = -31; p.FR = -24; p.HNX = 17; p.HNY = 18; p.Sword = 8; p.SwordFront = false; p.HFX = 17; p.HFY = -18; p.EF = -1; p.HeadRot = -10; p.Hat = -8; p.HatY = 2; p.Lift = 4; p.Drag = 4; p.Tail = 240; p.Bend = 0; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        yield return Fx(c3, (g, r) => Lamps(g, r, At(-2, 24), .7, 150, -1)); yield return c3.With(p => { p.HNY = 12; p.Sword = -18; p.FY = -24; p.FX = 22; p.HatY = 0; p.Hat = 4; });
        yield return Rdy(p => { p.HipX = 1; p.HipY = -25; p.Lean = 20; p.NX = -4; p.NY = -6; p.NR = 40; p.FX = 12; p.HNX = 8; p.HNY = -20; p.Sword = -80; p.HFX = -14; p.HFY = 8; p.Drag = 8; p.Lift = 3; p.Tail = 200; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.Flip = true; p.Back = false; p.HipX = -2; p.HipY = -23; p.Lean = 18; p.NX = -14; p.FX = 10; p.HNX = 16; p.HNY = 11; p.Sword = 20; p.HFX = -16; p.HFY = -6; p.Drag = 9; p.Lift = 5; p.Hat = -6; p.HatY = 2; p.Tail = 175; p.Bend = 0; p.Curl = -40; p.Face = FunkyFace.Fierce; });
        // 4: back turned, over the shoulder, hip pushed at the enemy
        var c4 = Rdy(p => { p.Flip = true; p.Back = true; p.HipX = -5; p.HipY = -22; p.Lean = 14; p.NX = -21; p.FX = 13; p.HNX = -23; p.HNY = -4; p.EN = 1; p.Sword = 188; p.SwordFront = false; p.HFX = 18; p.HFY = -14; p.EF = 1; p.HeadRot = 0; p.Hat = 6; p.HatY = 2; p.Drag = 8; p.Lift = 6; p.Tail = 20; p.Bend = -60; p.Curl = -60; });
        yield return Fx(c4, (g, r) => Lamps(g, r, At(2, 42), .4, 200, -1));
        yield return c4.With(p => { p.HNX = -18; p.HNY = -15; p.Sword = 220; p.HipY = -20; p.Drag = 2; p.Lift = 1; });
        // hands go to the floor, the tail has already taken the sword
        yield return Rdy(p => { p.Held = Grip.Tail; p.HipX = -2; p.HipY = -24; p.Lean = 56; p.NX = -17; p.FX = 9; p.HNX = 14; p.HNY = 17; p.HFX = 16; p.HFY = 16; p.HeadRot = -10; p.Lift = 4; p.HatY = 2; p.Tail = 225; p.Bend = 40; p.Curl = 10; p.Sword = 200; p.Face = FunkyFace.Fierce; });
        var scorpion = Rdy(p => { p.Held = Grip.Tail; p.HipX = -7; p.HipY = -22; p.Lean = 74; p.NX = -26; p.NR = 12; p.FX = 0; p.NPlant = p.FPlant = true; p.HNX = 15; p.HNY = 0; p.HFX = 27; p.HFY = 0; p.EN = -1; p.EF = -1; p.HeadRot = -26; p.Hat = -4; p.Lift = 4; p.Tail = 235; p.Bend = 30; p.Curl = 20; p.Sword = 215; p.Face = FunkyFace.Fierce; });
        yield return scorpion;
        // 5: the scorpion
        yield return Fx(scorpion.With(p => { p.HipY = -27; p.HipX = -2; p.Lean = 82; p.Tail = 262; p.Bend = 62; p.Curl = 70; p.Sword = 24; p.HatY = 2; p.NX = -20; p.NY = -7; p.NR = 45; }), (g, r) => Lamps(g, r, At(2, 46), .8, -150, 1));
        yield return Rdy(p => { p.Held = Grip.Tail; p.Roll = 95; p.HipX = -2; p.HipY = -40; p.Lean = 0; p.NPlant = true; p.HNX = 16; p.HNY = 0; p.EN = 1; p.HFX = -18; p.HFY = -8; Legs(p, -12, 20, 8, 25, 40, 20); p.Tail = 150; p.Bend = 20; p.Curl = 20; p.Sword = -60; p.Lift = 3; p.Face = FunkyFace.Fierce; });
        var hand = Rdy(p => { p.Held = Grip.Foot; p.FootTop = true; p.Roll = 172; p.HipX = -2; p.HipY = -43; p.Lean = 0; p.NPlant = true; p.HNX = 8; p.HNY = 0; p.EN = 1; p.HFX = 20; p.HFY = 0; p.EF = -1; p.Hat = -5; p.HatY = -1; p.Lift = 5; p.Tail = 60; p.Bend = 50; p.Curl = 40; p.Face = FunkyFace.Fierce; });
        yield return hand.With(p => { p.Roll = 140; Legs(p, 10, 24, -14, 20, 40, 60); p.Sword = -120; });
        // 6: on one hand, the sword between his toes
        yield return Fx(hand.With(p => { Legs(p, -27, 6, 25, 10, 20, 10); p.KneeN = 1; p.Sword = 10; }), (g, r) => Lamps(g, r, At(6, 60), .55, -170, 1));
        yield return Fx(Spin(Tuck.With(p => { p.Drawn = true; p.TwoHands = true; p.HNX = 12; p.HNY = -14; p.Sword = -70; p.Hat = -10; p.HatY = 2; p.Face = FunkyFace.Fierce; }), 285, 0, 18), (g, r) => { });
        // 7: both hands, both feet off the floor
        yield return Rdy(p => { p.HipX = 0; p.HipY = -36; p.OffY = -8; p.Lean = -26; Legs(p, -22, 6, 2, 22, 110, 50); p.TwoHands = true; p.HNX = -4; p.HNY = -23; p.EN = -1; p.Sword = -150; p.SwordFront = false; p.HatY = 2; p.Lift = -3; p.Tail = 190; p.Bend = 30; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Fx(Rdy(p => { p.HipX = 2; p.HipY = -34; p.OffY = -5; p.Lean = 44; Legs(p, -26, 6, 24, 6, 70, -30); p.TwoHands = true; p.HNX = 20; p.HNY = 12; p.Sword = 34; p.HatY = 7; p.Hat = -12; p.Lift = 9; p.HeadRot = -14; p.Tail = 235; p.Bend = 0; p.Curl = -40; p.Face = FunkyFace.Fierce; }), (g, r) => Lamps(g, r, At(8, 48), .9, -160, 1));
        yield return Rdy(p => { p.Back = true; p.HipX = 2; p.HipY = -20; p.Lean = -6; p.NX = -14; p.FX = 16; p.HNX = -22; p.HNY = -4; p.EN = 1; p.Sword = 192; p.SwordFront = false; p.HFX = 18; p.HFY = -10; p.Drag = -9; p.Lift = 7; p.HatY = 6; p.Hat = 8; p.Tail = 10; p.Bend = -50; p.Curl = -60; });
        // 8: all of him, on one set of toes
        var c8 = Rdy(p => { p.HipX = 2; p.HipY = -30; p.Lean = 66; p.FX = 8; p.FY = -4; p.FR = 34; p.NX = -28; p.NY = -40; p.NR = 95; p.HNX = 25; p.HNY = 1; p.Sword = -3; p.HFX = -22; p.HFY = -11; p.EF = 1; p.HeadRot = -22; p.HatY = 8; p.Hat = -14; p.Drag = 12; p.Lift = 6; p.Tail = 232; p.Bend = 6; p.Curl = -20; p.Face = FunkyFace.Fierce; });
        yield return Fx(c8, (g, r) => { Lamps(g, r, At(0, 40), .3, 170, -1); Lamps(g, r, At(6, 40), .85, -120, 1); }); yield return c8.With(p => { p.HatY = 5; p.Drag = 6; p.Lift = 2; p.NY = -43; p.HipX = 4; });
        // and there he stays, on a knife edge, waiting for the drop
        yield return c8.With(p => { p.HatY = 2; p.Hat = -4; p.Drag = 2; p.Lift = 0; p.NY = -44; p.Lean = 62; p.HFY = -14; p.HipX = 3; p.Tail = 220; p.Bend = 40; p.Curl = 60; }); yield return c8.With(p => { p.HatY = 0; p.Hat = 2; p.Drag = 0; p.Lift = 0; p.NY = -43; p.Lean = 60; p.HNY = -3; p.Sword = -8; p.HFY = -16; p.HipX = 2; p.Tail = 212; p.Bend = 70; p.Curl = 90; p.Face = FunkyFace.Smirk; });
        yield return c8.With(p => { p.HatY = -1; p.Hat = 5; p.Drag = 0; p.Lift = -1; p.NY = -38; p.NX = -26; p.Lean = 50; p.HNY = -6; p.Sword = -16; p.HFY = -10; p.HipX = 0; p.Tail = 205; p.Bend = 80; p.Curl = 120; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipX = -2; p.HipY = -29; p.Lean = 24; p.NX = -18; p.NY = -17; p.NR = 50; p.FX = 8; p.HNX = 20; p.HNY = -4; p.Sword = -30; p.HFX = -16; p.HFY = 4; p.Hat = 3; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipY = -21; p.HeadRot = 4; p.Hat = 5; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 33 frames over 0.66 s (20 ms each); the uppercut is at 0.14 s = frame 7, the blade is in the floor at 0.46 s = frame 23.
    // Frog squat, rocket, one giant swing around a bar that is not there, and then he rides the sword down like a pogo stick.
    static IEnumerable<FunkyPose> SubwooferSwing()
    {
        var frog = Rdy(p => { p.HipX = -4; p.HipY = -10; p.Lean = 40; p.NX = -14; p.FX = 13; p.HNX = -14; p.HNY = 12; p.EN = 1; p.Sword = 168; p.SwordFront = false; p.HFX = 13; p.HFY = 16; p.HeadRot = -16; p.Hat = 6; p.Lift = -2; p.Tail = 200; p.Bend = 60; p.Curl = 150; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipY = -18; p.Lean = 32; p.HNX = 2; p.HNY = 18; p.Sword = 140; }); yield return frog.With(p => { p.HipY = -13; p.HatY = 2; }); yield return frog; yield return frog.With(p => { p.HipY = -9; p.Lean = 46; p.HNY = 10; p.Tail = 215; }); yield return frog.With(p => { p.HipY = -9; p.Lean = 50; p.HNX = -17; p.HNY = 8; p.Sword = 172; p.Hat = 9; p.Tail = 225; });
        yield return Rdy(p => { p.HipX = 1; p.HipY = -19; p.Lean = 14; p.NX = -12; p.NR = 20; p.FX = 12; p.HNX = 0; p.HNY = 24; p.Sword = 120; p.HFX = 14; p.HFY = 10; p.HeadRot = -10; p.Hat = 10; p.Lift = -4; p.Tail = 170; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        yield return Fx(Rdy(p => { p.HipX = 3; p.HipY = -28; p.Lean = -4; p.NX = -7; p.NY = -5; p.NR = 48; p.FX = 10; p.FY = -4; p.FR = 40; p.HNX = 20; p.HNY = 12; p.Sword = 26; p.HFX = -12; p.HFY = 14; p.Lift = -8; p.Hat = 10; p.Tail = 130; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; }), (g, r) => Lamps(g, r, At(2, 34), 1, 130, -1));
        // the uppercut: one line from the toes to the point of the sword
        var rocket = Rdy(p => { p.HipX = 0; p.HipY = -38; p.Lean = -8; Legs(p, -5, 30, 11, 4, 70, 20); p.HNX = 7; p.HNY = -24; p.EN = 1; p.Sword = -84; p.HFX = -8; p.HFY = 16; p.EF = 1; p.HeadRot = -10; p.Lift = -10; p.Hat = 6; p.Tail = 108; p.Bend = -20; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Fx(rocket, (g, r) => Lamps(g, r, At(-6, 62), 1.1, 80, -1)); yield return Fx(rocket.With(p => { p.OffY = -2; p.Sword = -92; p.Lean = -12; }), (g, r) => Lamps(g, r, At(-6, 62), 1.1, 10, -1));
        // corkscrew
        yield return rocket.With(p => { p.Back = true; p.OffY = -3; p.Lean = 0; p.SwordFront = false; p.HNX = 2; p.Sword = -90; p.Tail = 80; p.Bend = 40; p.HFX = 8; p.EF = -1; }); yield return rocket.With(p => { p.OffY = -3; p.Lean = -16; p.HNX = 0; p.Sword = -98; p.Lift = -6; Legs(p, -8, 29, 6, 18, 75, 50); p.Tail = 120; });
        // the giant: body, arm and blade in one line, turning like the hand of a clock
        var giant = Rdy(p => { p.HipX = 0; p.HipY = -40; p.Lean = -8; Legs(p, -7, 28, 1, 29, 78, 70); p.HNX = 3; p.HNY = -25; p.EN = 1; p.TwoHands = true; p.Sword = -90; p.HeadRot = 0; p.HatY = 0; p.Hat = -5; p.Lift = -4; p.Drag = 3; p.Tail = 118; p.Bend = 20; p.Curl = 40; p.Saya = 60; p.Face = FunkyFace.Smirk; });
        for (int i = 0; i < 7; i++) { int k = i; double a = -28 - i * 47; yield return Fx(Spin(giant, a, 0, 14), (g, r) => { if (k > 0) Lamps(g, r, At(1, 58), 1, a - 20, -1); }); }
        // pogo: both feet on the guard
        yield return Rdy(p => { p.TwoHands = true; p.HipX = 0; p.HipY = -52; p.Lean = 18; Legs(p, 2, 19, 10, 17, 20, 10); p.HNX = 13; p.HNY = -20; p.EN = 1; p.Sword = -40; p.Lift = 3; p.Hat = -6; p.HatY = 2; p.Tail = 215; p.Bend = 0; p.Curl = 20; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.TwoHands = true; p.HipX = -1; p.HipY = -52; p.Lean = 26; Legs(p, 0, 17, 9, 16, 10, 0); p.HNX = 20; p.HNY = 2; p.EN = 1; p.Sword = 40; p.Lift = 6; p.Hat = -8; p.HatY = 5; p.Tail = 235; p.Bend = 0; p.Curl = 10; p.Face = FunkyFace.Fierce; });
        FunkyPose Pogo(double hip, double lean, double hat, double lift, double sink) => Rdy(p => { p.TwoHands = true; p.FootTop = true; p.HipX = -7; p.HipY = -hip; p.Lean = lean; p.NX = -1; p.FX = 6; p.NY = p.FY = -33 + sink; p.NR = 8; p.FR = 8; Reach(p, 11.5, 0, 90); Pt s = new Pt(-2.5, -15).Rotate(lean); p.HNX = 7 - p.HipX - s.X - 2; p.HNY = -(40 - sink) + hip - s.Y; p.EN = 1; p.HeadRot = -12; p.HatY = hat; p.Hat = -hat * 1.6; p.Lift = lift; p.Tail = 246; p.Bend = 10; p.Curl = 30; p.Face = FunkyFace.Fierce; });
        yield return Pogo(48, 24, 7, 9, 0); yield return Pogo(49, 22, 9, 11, 0); yield return Pogo(49, 24, 10, 12, 0);
        yield return Fx(Pogo(42, 36, 9, 10, 5), (g, r) => { foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) Lamp(g, At(7 + s * (6 + i * 6), 3 + i * (4 - i)), i < 2 ? 2 : 1, i == 0 ? Pearl : i < 3 ? Aqua : Mag); });
        yield return Fx(Pogo(40, 42, 4, 3, 6), (g, r) => { foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) Lamp(g, At(7 + s * (14 + i * 7), 5 + i * 2), 1, i == 0 ? Aqua : Violet); });
        // it wobbles, he rides it
        yield return Pogo(41, 36, 0, -3, 5).With(p => { p.HipX -= 2; p.HNX += 2; p.Hat = 8; p.Tail = 215; p.Bend = 40; p.Face = FunkyFace.Smirk; }); yield return Pogo(45, 26, 0, -2, 5).With(p => { p.Hat = 4; p.Tail = 200; p.Bend = 60; p.Curl = 90; p.Face = FunkyFace.Smirk; }); yield return Pogo(46, 22, 1, 0, 5).With(p => { p.Hat = 0; p.Tail = 190; p.Bend = 70; p.Curl = 130; p.Face = FunkyFace.Smirk; });
        // hops off backwards and takes it with him
        yield return Rdy(p => { p.HipX = -6; p.HipY = -40; p.Lean = 26; Legs(p, -6, 20, 12, 18, 40, 0); p.HNX = 18; p.HNY = 12; p.Sword = 78; p.HFX = -14; p.HFY = -8; p.Lift = 3; p.HatY = 2; p.Tail = 200; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipX = -6; p.HipY = -31; p.Lean = 12; p.NX = -14; p.NY = -3; p.NR = 20; p.FX = 10; p.FY = -4; p.HNX = 21; p.HNY = 2; p.Sword = 20; p.HFX = -16; p.HFY = -6; p.Lift = 5; p.HatY = 4; p.Hat = -5; p.Tail = 220; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipY = -17; p.Lean = 28; p.HNY = 6; p.Sword = -20; p.Lift = 3; p.HatY = 2; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipY = -20; p.Hat = 6; p.Lift = -2; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 39 frames over 0.95 s (24 ms each); the waves leave at 0.195, 0.438 and 0.706 s = frames 8, 18 and 29.
    // His feet never touch anything. Turn, sweep, float. Turn, sweep, float. Two turns, and the big one. The free hand is open and leads, the blade follows it.
    static IEnumerable<FunkyPose> WubWaltz()
    {
        double Bob(int k) => -5 - 2.5 * Sin(k / 19.5);
        // upright and light, toes pointing down
        var glide = Rdy(p => { p.HipX = 0; p.HipY = -36; p.Lean = -2; Legs(p, -5, 28, 5, 24, 62, 55); p.PalmF = true; p.HNX = 12; p.HNY = 12; p.Sword = -30; p.HFX = 19; p.HFY = -4; p.EF = 1; p.HeadRot = 0; p.Lift = 1; p.Tail = 160; p.Bend = 50; p.Curl = 130; p.Face = FunkyFace.Sly; });
        // quarter 0 faces right, 1 seen from the back, 2 faces left, 3 seen from the back the other way round
        FunkyPose Quarter(int q, double reach, double high, double sway, int k) => glide.With(p =>
        {
            p.OffY = Bob(k); p.Flip = q is 2 or 3; p.Back = q is 1 or 3; p.Roll = sway; double s = p.Back ? -1 : 1; p.HNX = s * reach; p.HNY = high; p.EN = 1; p.Sword = p.Back ? 180 + high * .8 : -high * .8 - 10; p.SwordFront = !p.Back; p.Blade = q is 1 or 3 ? .8 : 1; p.PalmF = !p.Back;
            p.HFX = s * -12; p.HFY = -14; p.EF = p.Back ? -1 : 1; p.Drag = p.Back ? -9 : 9; p.Lift = 6; p.HatY = 1; p.Tail = p.Back ? 35 : 150; p.Bend = p.Back ? -80 : 80; p.Curl = p.Back ? -110 : 110; Legs(p, -4, 28, 4, 21, 66, 50); p.KneeF = p.Back ? 1 : -1;
        });
        yield return Rdy(p => { p.HipY = -22; p.Lean = 12; p.HNX = 10; p.HNY = 14; p.Sword = 40; p.PalmF = true; p.HFX = 16; p.HFY = 6; }); yield return glide.With(p => { p.OffY = -2; p.HipY = -36; p.Lift = -5; p.HNX = -4; p.HNY = 18; p.Sword = 130; p.HFX = 18; p.HFY = 2; }); yield return glide.With(p => { p.OffY = -5; p.Lift = -3; p.HNX = -12; p.HNY = 14; p.Sword = 168; p.SwordFront = false; p.HFX = 21; p.HFY = -6; p.HeadRot = 8; });
        yield return Quarter(1, 18, 8, 4, 3); yield return Quarter(3, 18, 8, -4, 4); yield return Quarter(2, 18, 8, -5, 5); yield return Quarter(1, 20, 6, 3, 6); yield return Quarter(3, 21, 4, -3, 7);
        // one: low, from the hip, the back leg floating out behind
        var one = glide.With(p => { p.OffY = -6; p.HipY = -34; p.Lean = 26; Legs(p, -28, 9, 4, 28, 85, 60); p.HNX = 24; p.HNY = 7; p.Sword = 6; p.HFX = 22; p.HFY = -8; p.EF = 1; p.Palmed = 60; p.HeadRot = -8; p.Drag = 11; p.Lift = 4; p.HatY = 2; p.Hat = -5; p.Tail = 200; p.Bend = 10; p.Curl = -50; p.Face = FunkyFace.Smirk; });
        yield return Fx(one, (g, r) => Lamps(g, r, At(0, 34), .32, 180, -1)); yield return one.With(p => { p.OffY = -7; p.Drag = 7; p.HNY = 5; p.Sword = 0; }); yield return one.With(p => { p.OffY = -8; p.Drag = 3; p.Lift = 1; p.HatY = 0; p.Hat = 3; p.HNY = 2; p.Sword = -10; p.Bend = 40; p.Curl = 20; Legs(p, -26, 14, 4, 28, 80, 60); });
        yield return one.With(p => { p.OffY = -8; p.Lean = 14; p.Drag = 0; p.HNX = 20; p.HNY = -8; p.Sword = -40; Legs(p, -16, 23, 4, 27, 70, 58); p.Hat = 5; p.Bend = 50; p.Curl = 70; });
        yield return glide.With(p => { p.OffY = -7; p.HNX = 4; p.HNY = -20; p.Sword = -110; p.SwordFront = false; p.HFX = 16; p.HFY = 6; p.HeadRot = 8; });
        yield return Quarter(1, 14, -16, 5, 13); yield return Quarter(3, 14, -17, -5, 14); yield return Quarter(2, 14, -17, -6, 15); yield return Quarter(1, 13, -19, 4, 16); yield return Quarter(3, 14, -19, -4, 17);
        // two: high and leaning away, one leg unfolded to the sky
        var two = glide.With(p => { p.OffY = -7; p.HipY = -35; p.Lean = -30; Legs(p, -3, 29, 24, -13, 60, -60); p.HNX = 20; p.HNY = -13; p.EN = 1; p.Sword = -28; p.HFX = -21; p.HFY = 4; p.EF = -1; p.Palmed = -80; p.HeadRot = 14; p.Drag = 8; p.Lift = -2; p.Hat = 4; p.HatY = 1; p.Tail = 140; p.Bend = 30; p.Curl = 100; p.Face = FunkyFace.Smirk; });
        yield return Fx(two, (g, r) => Lamps(g, r, At(-2, 60), .45, 170, -1)); yield return two.With(p => { p.OffY = -8; p.Lean = -34; p.Drag = 4; p.Sword = -34; }); yield return two.With(p => { p.OffY = -9; p.Lean = -36; p.Drag = 0; p.Sword = -42; Legs(p, -3, 29, 26, -8, 60, -50); p.Curl = 140; p.HeadRot = 18; p.Hat = 8; });
        yield return two.With(p => { p.OffY = -9; p.Lean = -20; p.HNX = 10; p.HNY = -20; p.Sword = -80; Legs(p, -4, 29, 20, 10, 60, -10); p.HFX = 14; p.HFY = -8; p.EF = 1; p.Palmed = 0; p.Curl = 150; });
        // three: twice round, arms opening
        for (int i = 0; i < 7; i++) { int k = i; double u = i / 6.0; yield return Quarter(new[] { 1, 3, 2, 1, 3, 2, 3 }[i], 10 + u * 13, -10 + u * 12, (i % 2 == 0 ? 1 : -1) * (7 - k * .5), 22 + i).With(p => { p.HFX *= 1 + u * .6; p.HatY = 1 + u * 3; p.Lift = 4 + u * 5; p.OffY = -9 + u * 3; }); }
        var three = glide.With(p => { p.OffY = -8; p.HipY = -34; p.Lean = 4; Legs(p, -29, 3, 29, 2, 80, -40); p.KneeF = -1; p.HNX = 25; p.HNY = -2; p.Sword = -4; p.HFX = -24; p.HFY = -6; p.EF = 1; p.Palmed = -80; p.HeadRot = 0; p.Drag = 6; p.Lift = 9; p.HatY = 5; p.Hat = -6; p.Tail = 262; p.Bend = -20; p.Curl = -70; p.Face = FunkyFace.Fierce; });
        yield return Fx(three, (g, r) => { Lamps(g, r, At(0, 48), .3, 190, -1); Lamps(g, r, At(0, 48), .3, 150, 1); });
        yield return three.With(p => { p.Drag = 3; p.Lift = 6; p.HatY = 4; }); yield return three.With(p => { p.OffY = -9; p.Drag = 0; p.Lift = 3; p.HatY = 2; p.Hat = 0; p.Curl = -30; Legs(p, -28, 6, 28, 5, 80, -35); p.Face = FunkyFace.Smirk; }); yield return three.With(p => { p.OffY = -9; p.Drag = -1; p.Lift = 1; p.HatY = 0; p.Hat = 4; p.Curl = 20; p.HNY = -5; p.Sword = -12; Legs(p, -25, 13, 25, 11, 75, -20); p.Face = FunkyFace.Smirk; });
        yield return glide.With(p => { p.OffY = -8; p.HNX = 20; p.HNY = -8; p.Sword = -40; Legs(p, -15, 23, 14, 21, 65, 20); p.HFX = -18; p.HFY = 4; p.Hat = 4; p.Tail = 215; p.Bend = 0; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        // the bow of a dancer, still in the air, and the floor comes back
        yield return glide.With(p => { p.OffY = -6; p.Lean = 26; p.HNX = -12; p.HNY = 14; p.Sword = 170; p.SwordFront = false; p.HFX = 12; p.HFY = 12; p.Palmed = 60; Legs(p, -12, 24, 6, 26, 70, 40); p.HeadRot = 16; p.Hat = 4; p.Lift = 2; p.Face = FunkyFace.Smirk; }); yield return glide.With(p => { p.OffY = -3; p.Lean = 30; p.HNX = -14; p.HNY = 12; p.Sword = 174; p.SwordFront = false; p.HFX = 10; p.HFY = 14; p.Palmed = 60; Legs(p, -10, 26, 7, 27, 60, 20); p.HeadRot = 18; p.Lift = 4; p.HatY = 2; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.HipY = -20; p.Lean = 24; p.HNX = 8; p.HNY = 17; p.Sword = 60; p.Lift = 4; p.HatY = 3; p.Hat = -4; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipY = -22; p.HNX = 13; p.HNY = 14; p.Sword = 0; p.Hat = 5; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 31 frames over 0.85 s (27 ms each); the blade sweeps the front at 0.082, 0.219, 0.356 s = frames 3, 8 and 13 on the way out and 0.521, 0.658 s = frames 19 and 24 on the way back.
    // He is the record: flat on the air, blade out in front, turning like a propeller. At the far end somebody puts a thumb on it, and it goes back the other way round.
    static IEnumerable<FunkyPose> ResonanceSpin()
    {
        var disc = Rdy(p => { p.HipX = -18; p.HipY = -38; p.Lean = 88; Legs(p, -30, -7, -29, 5, 168, 150); p.TwoHands = true; p.HNX = 24; p.HNY = 5; p.EN = 1; p.Sword = 0; p.HeadRot = 48; p.HeadX = 2; p.HeadY = 2; p.Hat = 6; p.Saya = 4; p.Drag = 3; p.Lift = 3; p.Tail = 186; p.Bend = -8; p.Curl = 10; p.Face = FunkyFace.Fierce; });
        // seen from the side: cosine is what is left of his length, negative means the head points the other way
        FunkyPose Turn(int step, double up, int dir = 1)
        {
            // five pictures a turn, never one of him end on: at this size that is only a knot of colors
            double a = new[] { 0, 48, 132, 200, 312 }[(step % 5 + 5) % 5], c = Cos(a / 360), s = Sin(a / 360); bool fl = c < 0;
            return Fx(disc.With(p => { p.Flip = fl; p.OffY = -up; p.Back = false; p.Lean = 88 - s * (fl ? -1 : 1) * 7; p.Sword = -s * (fl ? -1 : 1) * 7; }), (g, r) => { Squash(g, Math.Abs(c)); Groove(g, up, a, fl, dir); });
        }
        yield return Rdy(p => { p.HipX = -6; p.HipY = -14; p.Lean = 42; p.NX = -20; p.NR = 20; p.FX = 8; p.HNX = -14; p.HNY = 9; p.Sword = 172; p.SwordFront = false; p.HFX = -8; p.HFY = 14; p.HeadRot = -8; p.Tail = 225; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipX = -10; p.HipY = -28; p.Lean = 66; p.NX = -28; p.NY = -14; p.NR = 80; p.FX = -10; p.FR = 50; p.FY = -4; p.HNX = 21; p.HNY = -8; p.TwoHands = true; p.Sword = -24; p.HeadRot = 10; p.Drag = 6; p.Tail = 200; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; }); yield return Turn(-1, 1);
        for (int i = 0; i < 11; i++) yield return Turn(i, 1 + Sin(i / 11.0 * .5) * 4);
        // the thumb: he stops dead, belly to the audience, everything still wants to go on
        var held = disc.With(p => { p.OffY = -5; p.HipX = -10; p.Lean = 78; Legs(p, -22, 12, -10, 20, 80, 60); p.HNX = 22; p.HNY = -8; p.Sword = -20; p.HeadRot = 0; p.HatY = 5; p.Hat = 10; p.Drag = -8; p.Lift = 6; p.Tail = 215; p.Bend = 40; p.Curl = 90; p.Face = FunkyFace.Smirk; });
        yield return held; yield return held.With(p => { p.HipX = -8; p.HNY = -12; p.Sword = -30; p.HatY = 3; p.Hat = 2; p.Drag = -3; p.Curl = 130; });
        // and pulls it back
        yield return Turn(3, 5, -1); yield return Turn(2, 5, -1); yield return Turn(1, 5, -1);
        for (int i = 0; i < 6; i++) yield return Turn(-i, 5 - i * .7, -1);
        // lands on hands, then feet, and the room goes on turning a little without him
        yield return Rdy(p => { p.HipX = -4; p.HipY = -28; p.Lean = 74; p.NX = -24; p.NY = -14; p.NR = 60; p.FX = -4; p.FY = -4; p.FR = 40; p.HNX = 19; p.HNY = 6; p.Sword = -14; p.HFX = 14; p.HFY = 14; p.Drag = 5; p.HatY = 3; p.Hat = -8; p.Tail = 215; p.Bend = 20; p.Curl = 60; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipX = 2; p.HipY = -14; p.Lean = 36; p.NX = -20; p.NR = 20; p.FX = 16; p.HNX = 20; p.HNY = 9; p.Sword = -4; p.HFX = -18; p.HFY = -8; p.Lift = 6; p.HatY = 5; p.Hat = -8; p.Tail = 235; p.Bend = 20; p.Face = FunkyFace.Fierce; });
        yield return Rdy(p => { p.HipX = 5; p.HipY = -25; p.Lean = -10; p.HeadRot = -12; p.Hat = 12; p.HNX = 18; p.HNY = 8; p.Sword = 8; p.HFX = -16; p.HFY = 6; p.Drag = -4; p.Tail = 190; p.Curl = 220; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipX = -7; p.HipY = -24; p.Lean = 20; p.HeadRot = 10; p.Hat = -8; p.Drag = 3; p.Curl = 130; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => { p.HipX = -5; p.HipY = -22; p.Hat = 4; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }
    /// <summary>Narrows the finished picture toward the middle, for a body that turns away from us.</summary>
    static void Squash(Fig g, double k)
    {
        if (k > .97) return; var s = (Rgba[])g.C.Px.Clone(); var m = (Mat[])g.M.Clone(); Array.Clear(g.C.Px); Array.Clear(g.M); var order = new int[g.Order.Length];
        for (int y = 0; y < G; y++) for (int x = 0; x < g.W; x++) { int sx = (int)Math.Floor(CX + (x + .5 - CX) / k); if (sx < 0 || sx >= g.W) continue; g.C.Px[y * g.W + x] = s[y * g.W + sx]; g.M[y * g.W + x] = m[y * g.W + sx]; order[y * g.W + x] = g.Order[y * g.W + sx]; }
        g.Bent(order, q => new(CX + (q.X - CX) * k, q.Y));
    }
    /// <summary>Half a dozen lights running round the edge of the record.</summary>
    static void Groove(Fig g, double up, double a, bool flip, int dir) { for (int i = 1; i < 11; i++) { double z = a - dir * i * 11; Pt o = new(Cos(z / 360) * 57 * (flip ? -1 : 1), Sin(z / 360) * 11); Lamp(g, At(0, 34 + up) + o, i < 5 ? 2 : 1, i < 3 ? Pearl : i < 6 ? Aqua : i < 9 ? Mag : Violet); } }

    // 9 frames over 0.36 s (40 ms each); the foot comes down at 0.08 s = frame 2.
    // One leg straight up beside his hat, and nothing moves, not even the tail. Then the leg is in the floor and everything that is not him is in the air.
    static IEnumerable<FunkyPose> Earthshaker()
    {
        var still = Rdy(p => { p.Held = Grip.Tail; p.HipX = -4; p.HipY = -29; p.Lean = -24; p.NX = -5; p.FX = 20; p.FY = -58; p.FR = -78; p.HNX = -20; p.HNY = 9; p.EN = 1; p.HFX = 21; p.HFY = 8; p.PalmF = p.PalmN = true; p.HeadRot = 12; p.Hat = 6; p.Tail = 190; p.Bend = 70; p.Curl = 10; p.Sword = -90; p.Face = FunkyFace.Sly; });
        yield return still; yield return still;
        var stomp = Rdy(p => { p.Held = Grip.Tail; p.HipX = 0; p.HipY = -13; p.Lean = 10; p.NX = -27; p.FX = 27; p.KneeN = 1; p.KneeF = -1; p.HNX = -19; p.HNY = 10; p.EN = 1; p.HFX = 20; p.HFY = 9; p.EF = 1; p.PalmF = p.PalmN = true; p.HeadRot = -6; p.Hat = -8; p.HatY = 15; p.Lift = 15; p.Tail = 262; p.Bend = 0; p.Curl = 0; p.Sword = -92; p.Face = FunkyFace.Fierce; });
        void Jump(Fig g, double k) { foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 5; i++) Lamp(g, At(s * (34 + i * 9) - 1, 2 + k * (3 + (i * 5 + 3) % 8)), i % 2 == 0 ? 2 : 1, i % 3 == 0 ? Pearl : i % 3 == 1 ? Aqua : Mag); }
        yield return Fx(stomp, (g, r) => { g.Rim(_ => Pearl, 0, 1, (x, y) => y > G - 8); Jump(g, 1); });
        yield return Fx(stomp.With(p => { p.HipX = 2; p.HipY = -11; p.HatY = 19; p.Hat = 6; p.Lift = 10; p.Sword = -84; }), (g, r) => Jump(g, 2)); yield return Fx(stomp.With(p => { p.HipX = -2; p.HipY = -12; p.HatY = 14; p.Hat = 12; p.Lift = 4; p.Sword = -98; p.Tail = 256; }), (g, r) => Jump(g, 2.6));
        yield return stomp.With(p => { p.HipY = -14; p.HatY = 5; p.Hat = 4; p.Lift = 0; p.Tail = 246; p.Bend = 20; p.Face = FunkyFace.Smirk; }); yield return stomp.With(p => { p.HipY = -13; p.HatY = -1; p.Hat = 0; p.HeadRot = 6; p.Lift = -3; p.Tail = 236; p.Bend = 40; p.Face = FunkyFace.Smirk; });
        yield return Rdy(p => { p.Held = Grip.Tail; p.HipY = -22; p.NX = -19; p.FX = 18; p.Lean = 6; p.HNX = 12; p.HNY = 0; p.HFX = 14; p.HFY = 12; p.Tail = 215; p.Bend = 90; p.Curl = 60; p.Sword = -60; p.Hat = 5; p.Face = FunkyFace.Smirk; }); yield return Rdy(p => p.Face = FunkyFace.Smirk);
    }

    // 25 frames over 0.75 s (30 ms each); up from frame 0 to 9, hangs from frame 10 (0.30 s) to 13, dives from frame 14 (0.42 s). The last frame is the pose the game holds until he lands.
    // He climbs a rope that is not there, hangs from it by the tail for a look, lets go and falls like a hawk that never learned how.
    static IEnumerable<FunkyPose> BassLeap()
    {
        yield return Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -2; p.HipY = -12; p.Lean = 34; p.NX = -13; p.FX = 13; p.HNX = -14; p.HNY = 16; p.HFX = -10; p.HFY = 17; p.HeadRot = -26; p.Hat = 6; p.Lift = -3; p.Tail = 215; p.Bend = 60; p.Curl = 120; p.Face = FunkyFace.Fierce; });
        yield return Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -1; p.HipY = -39; p.Lean = 0; Legs(p, -4, 30, 4, 29, 70, 60); p.HNX = 8; p.HNY = -24; p.HFX = 6; p.HFY = -23; p.EF = -1; p.HeadRot = -14; p.Lift = -11; p.Hat = 4; p.Tail = 95; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        // hand over hand, knees pumping like a frog
        for (int i = 0; i < 8; i++)
        {
            int k = i; bool n = i / 2 % 2 == 0, reach = i % 2 == 0; yield return Fx(Stand.With(p =>
            {
                p.FarHandOnHilt = false; p.HipX = -2; p.HipY = -40; p.OffY = reach ? -4 : -1; p.Lean = n ? -8 : 6; double hi = reach ? -20 : -15, lo = reach ? -1 : 6;
                p.HNX = 17; p.HFX = 9; p.HNY = n ? hi : lo; p.HFY = n ? lo : hi; p.EN = n ? 1 : -1; p.EF = n ? 1 : -1; if (reach) Legs(p, 2, 17, 12, 14, 30, 10); else Legs(p, -6, 28, 5, 27, 65, 50);
                p.HeadRot = -18; p.Hat = n ? 4 : -4; p.Lift = -8; p.Tail = n ? 112 : 128; p.Bend = n ? 30 : -30; p.Curl = n ? 60 : -60; p.Face = FunkyFace.Smirk;
            }), null, (g, r) => { double x = Math.Max(r.HaN.Y, r.HaF.Y); Pt top = r.HaN.Y < r.HaF.Y ? r.HaN : r.HaF; for (int j = 0; j < 12; j++) { double y = top.Y - 14 + j * 9 + k % 2 * 4; Lamp(g, new(top.X, y), 2, j < 2 ? Violet : j < 9 ? Aqua : Violet); } });
        }
        // hangs by the tail, hand over the eyes, looks for a good spot
        var hang = Stand.With(p => { p.FarHandOnHilt = false; p.Roll = 180; p.HipX = 0; p.HipY = -58; p.Lean = 0; Legs(p, -9, 14, 13, 12, 40, 20); p.KneeN = 1; p.HNX = 0; p.HNY = 0; Reach(p, 6, 22, 0); ReachFar(p, 14, 10); p.EN = -1; p.EF = 1; p.HeadRot = 10; p.HatY = -1; p.Hat = -10; p.Lift = 4; p.Tail = 100; p.Bend = -16; p.Curl = -20; p.Saya = 60; p.Face = FunkyFace.Smirk; });
        yield return hang.With(p => { p.Roll = 135; p.Lift = 0; p.HatY = 2; p.Tail = 140; p.Bend = -30; }); yield return hang.With(p => { p.Roll = 186; p.HatY = 1; }); yield return hang.With(p => p.Roll = 180); yield return hang.With(p => { p.Roll = 176; p.HeadRot = 14; });
        // lets go: arms swept back like wings, the hat is the point of the arrow
        var dive = Stand.With(p => { p.FarHandOnHilt = false; p.Roll = 166; p.HipX = -4; p.HipY = -56; p.Lean = 0; Legs(p, -6, 28, 3, 30, 80, 72); Reach(p, -21, -12, 0); ReachFar(p, 20, -13); p.EN = 1; p.EF = -1; p.PalmN = p.PalmF = true; p.Palmed = 180; p.HeadRot = 0; p.HatY = -1; p.Hat = -4; p.Lift = -12; p.Saya = 78; p.Tail = 98; p.Bend = 0; p.Curl = 0; p.Face = FunkyFace.Fierce; });
        yield return Fx(hang.With(p => { p.HipY = -60; p.Roll = 196; Legs(p, 6, 14, 12, 10, 30, 20); Reach(p, -13, 6, 0); ReachFar(p, 14, 6); p.Tail = 120; p.Bend = 60; p.Curl = 60; p.HatY = 1; }), null); yield return dive.With(p => { p.HipY = -59; p.Roll = 176; Legs(p, -4, 22, 6, 20, 60, 50); p.Lift = -4; });
        for (int i = 0; i < 9; i++) { int k = i; yield return Fx(dive.With(p => { double w = Sin(k / 4.0); p.Lift = -12 - k % 2 * 3; Legs(p, -6 - w * 3, 28, 3 + w * 3, 29, 80, 72); p.Tail = 98 + w * 5; p.Curl = w * 24; p.HatY = -1 - k % 2 * .6; }), (g, r) => { for (int s = 0; s < 4; s++) Lamp(g, At(new[] { -26, 27, -18, 21 }[s], 60 + s * 13 + (k * 11 + s * 5) % 18), s < 2 ? 2 : 1, s == 0 ? Aqua : s == 1 ? Pearl : s == 2 ? Ultra : Mag); }); }
    }
}

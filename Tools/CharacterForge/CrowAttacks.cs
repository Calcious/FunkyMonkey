using ForgeCore;
using static CharacterForge.CrowPose;
using static CharacterForge.CrowLook;
using static CharacterForge.CrowBase;
namespace CharacterForge;

/// <summary>
/// Ten attacks, ten telegraph silhouettes:
/// rust cut = low and long, blade trailing on the floor; feedback = arms and wings open, beak to the sky; broken chord = bent over the guitar, strumming arm high;
/// carrion drop = both wings straight up, head hanging; bleeding chorus = seated with the neck of the guitar up; undertow = blade held high, point down;
/// falling beam = crouched under a blade pointing at the roof; murder = leaning on the planted blade, a crow on his outstretched hand; meltdown = rolled into his own wings;
/// last encore = in the air, everything wide, blade over his shoulder like a club.
/// </summary>
public static partial class CrowClips
{
    static IEnumerable<Clip> Attacks()
    {
        yield return Make("telegraph_rust_cut", 10, false, TeleRust()); yield return Make("attack_rust_cut", 28, false, RustCut());
        yield return Make("telegraph_feedback", 8, true, TeleFeedback()); yield return Make("attack_feedback", 24, false, Feedback());
        yield return Make("telegraph_broken_chord", 11, false, TeleChord()); yield return Make("attack_broken_chord", 11, false, ChordInTime());
        yield return Make("telegraph_carrion_drop", 13, false, TeleDrop()); yield return Make("attack_carrion_drop", 20, false, Drop());
        yield return Make("telegraph_bleeding_chorus", 8, false, TeleChorus()); yield return Make("attack_bleeding_chorus", 12, true, Chorus());
        yield return Make("telegraph_undertow", 9, false, TeleUndertow()); yield return Make("attack_undertow", 10, false, Undertow());
        yield return Make("telegraph_falling_beam", 10, false, TeleBeam()); yield return Make("attack_falling_beam", 10, false, Beam());
        yield return Make("telegraph_murder", 11, false, TeleMurder()); yield return Make("attack_murder", 8, false, Murder());
        yield return Make("telegraph_meltdown", 9, false, TeleMelt()); yield return Make("attack_meltdown", 20, false, Melt());
        yield return Make("telegraph_last_encore", 9, false, TeleEncore()); yield return Make("attack_last_encore", 13, false, Encore());
    }

    // ---- rust cut ---------------------------------------------------------------
    static IEnumerable<CrowPose> TeleRust()
    {
        yield return Mix(Stand, Drawn, .3).With(p => { p.HY = 4; p.Sway = -8; }); yield return Mix(Stand, Drawn, .75).With(p => p.Sway = -12);
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Drawn.With(p => { p.HipX -= k * .7; p.HY += k == 0 ? 2 : 0; p.Sway = 8 - k * 2; p.HNX -= k * .4; p.HeadRot -= k * 1.6; }), (g, r) => { Sparks(g, r.Tip, 4 + k * 2, 8 + k * 2, k, 180, 330); Drag(g, r.Tip.X, r.Tip.X + 34, 2); }); }
    }
    public static readonly CrowPose Rip = Stand.With(p => { p.HipX = -14; p.HipY = -31; p.Lean = 12; p.Hunch = 14; p.HX = 23; p.HY = -17; p.Bow = 5; p.HeadRot = -16; p.Jaw = 3; p.Eye = CrowEye.Shut; p.NX = -39; p.NR = 16; p.FX = 13; p.Scrape = false; p.Sw = -34; p.HNX = 26; p.HNY = -8; p.EN = 1; p.HFX = -10; p.HFY = 22; p.FarOpen = true; p.NW = 200; p.NO = 1; p.NP = 190; p.NS = 118; p.FW = 214; p.FO = .9; p.FP = 226; p.FS = 160; p.WingFront = false; p.Wild = .6; p.HA = 170; p.Drag = 7; });
    // 10 frames, 0.35 s. Contact on frames 2 and 3.
    public static IEnumerable<CrowPose> RustCut()
    {
        yield return Fxd(Drawn.With(p => { p.HipX = -10; p.HX = 30; p.HY = 2; p.Lean = 42; p.Sway = 40; p.Drag = 6; p.Jaw = 1; p.NX = -36; }), (g, r) => { Sparks(g, r.Tip, 16, 24, 3, 170, 340); Rush(g, 80, 90, 140, 5, 1, 34); });
        yield return Fxd(Drawn.With(p => { p.HipX = -16; p.HipY = -28; p.HX = 28; p.HY = -2; p.Lean = 32; p.HNX = 6; p.HNY = 27; p.Scrape = false; p.Sw = 62; p.Drag = 8; p.Sway = 50; p.Jaw = 2; p.NX = -39; p.NP = 176; p.NS = 130; p.NO = .7; p.NW = 178; p.WingFront = false; }), (g, r) => { Slash(g, new(92, 92), 74, 58, 0, 172, 58, 15, 1); Sparks(g, new(108, Floor - 3), 18, 30, 5, 200, 350); Drag(g, 20, 120, 1); });
        yield return Fxd(Rip.With(p => { p.HipY = -30; p.Sw = -6; p.HNY = 4; p.HY = -12; p.HeadRot = 0; p.Drag = 9; }), (g, r) => { Slash(g, new(96, 86), 88, 64, 0, 168, -8, 19, 2); Sparks(g, new(140, Floor - 6), 14, 34, 7, 230, 350); });
        yield return Fxd(Rip.With(p => { }), (g, r) => { Slash(g, new(98, 82), 86, 68, 0, 118, -46, 18, 3); Sparks(g, new(160, 90), 12, 26, 8, 200, 360); Feathers(g, new(80, 90), 4, 38, 0, 3); });
        yield return Fxd(Rip.With(p => { p.Sw = -52; p.HNX = 22; p.HNY = -9; p.HipX = -9; p.HipY = -32; p.Lean = 4; p.HeadRot = -28; p.Drag = 4; }), (g, r) => { Slash(g, new(98, 82), 84, 70, 0, 52, -62, 10, 4, false, true); Feathers(g, new(80, 90), 4, 46, 1, 3); });
        // it carries him further than he wanted
        yield return Rip.With(p => { p.Sw = -106; p.HNX = 8; p.HNY = -13; p.HipX = -5; p.HipY = -33; p.Lean = -10; p.Hunch = 8; p.HX = 12; p.HY = -22; p.HeadRot = -30; p.Jaw = 2; p.NP = 160; p.NW = 184; p.HA = 60; p.FY = -4; p.FR = -18; p.NX = -28; p.NR = 0; p.Drag = 0; });
        yield return Rip.With(p => { p.Sw = -150; p.HNX = -10; p.HNY = -14; p.EN = -1; p.HipX = -10; p.HipY = -34; p.Lean = -8; p.HX = 18; p.HY = -14; p.HeadRot = 0; p.Jaw = 1; p.NP = 140; p.NW = 150; p.NO = .6; p.FW = 90; p.FP = 90; p.FS = 90; p.FO = .2; p.Wild = .2; p.HA = 100; p.NX = -20; p.NR = 0; p.Drag = -2; });
        yield return Fxd(Stand.With(p => { p.HipY = -33; p.Scrape = false; p.Sw = 164; p.HNX = -18; p.HNY = 14; p.HY = 4; p.HeadRot = 26; p.Sway = -16; p.NP = 116; p.NO = .2; }), null); yield return Fxd(Stand.With(p => { p.HY = 2; p.HeadRot = 24; p.Sway = 12; p.HipY = -34; }), (g, r) => Sparks(g, r.Tip, 6, 9, 4)); yield return Stand.With(p => p.Sway = 5);
    }

    // ---- feedback: come on, then ---------------------------------------------------
    static readonly CrowPose Open = Stand.With(p => { p.HipX = -5; p.HipY = -37; p.Lean = -12; p.Hunch = -4; p.HX = 3; p.HY = -27; p.Bow = 6; p.HeadRot = -52; p.Eye = CrowEye.Shut; p.HA = 120; p.HNX = -28; p.HNY = 5; p.EN = -1; p.Scrape = false; p.Sw = 97; p.HFX = 29; p.HFY = 1; p.EF = 1; p.FarOpen = true; p.NW = 182; p.NO = .85; p.NP = 142; p.NS = 98; p.FW = -2; p.FO = .85; p.FP = 38; p.FS = 82; p.WingFront = false; p.NX = -17; p.FX = 12; });
    static IEnumerable<CrowPose> TeleFeedback()
    {
        for (int i = 0; i < 10; i++) { double t = i / 10.0, b = Cos(t), l = Cos(t - .15); int k = i; yield return Fxd(Open.With(p => { p.HipY -= b * -1; p.Lean += b * 1.4; p.HNY += l * 2.4; p.HFY += l * 2.4; p.HeadRot += l * 3; p.NP += l * 5; p.NW -= l * 2; p.FP -= l * -5; p.Sw += Sin(t) * 5; p.Sway = Sin(t - .1) * 7; }), (g, r) => { Wave(g, 60, 132, r.Chest.Y + 3, 3 + k % 3, k, Fog, false); if (k % 2 == 0) Ring(g, r.Chest, 44 + k * 2, 2, k, Concrete, Concrete, true, 1, 150); }); }
    }
    static IEnumerable<CrowPose> Feedback()
    {
        var curl = Stand.With(p => { p.HipY = -27; p.Lean = 24; p.Hunch = 40; p.HX = 14; p.HY = 12; p.Bow = 12; p.HeadRot = 44; p.HNX = 8; p.HNY = 20; p.HFX = 0; p.HFY = 14; p.Scrape = false; p.Sw = 118; p.NW = 96; p.NP = 78; p.NS = 76; p.Eye = CrowEye.Shut; p.Sway = 24; p.NX = -16; p.FX = 13; });
        yield return Mix(Open, curl, .6).With(p => { p.Wild = .3; }); yield return Fxd(curl, (g, r) => { Ring(g, r.Chest, 30, 4, 2, Bone, Rust); Slip(g, 2, 2); });
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(Loud.With(p => { p.HFY = -4; p.HNY = 6; p.NW += k == 0 ? 10 : 0; p.NP += k == 0 ? 14 : Sin(k / 2.0) * 5; p.FW -= k == 0 ? 6 : 0; p.OffX = k % 2; p.Scrape = false; p.Sw = 150 - k * 4; p.HipY -= k == 0 ? 2 : 0; p.Sway = k % 2 == 0 ? 10 : -10; }), (g, r) => { Ring(g, r.Chest, 24 + k * 15, 6, k, Bone, Rust, true, 1, 20); Ring(g, r.Chest, 16 + k * 13, 9, k + 9, Straw, Iron.Dark, true, 1, 70); if (k < 4) { Sparks(g, r.Chest, 26, 60 + k * 10, k + 3, 0, 360); Dust(g, 96, 60, 14, k, 12); } if (k == 0) Slip(g, 8, 4); Feathers(g, r.Chest, 5, 50 + k * 8, k, 21); }); }
        yield return Mix(Loud, Stand, .4).With(p => { p.WingFront = false; p.Jaw = 1; p.HeadRot = -4; p.NP = 150; p.Scrape = true; p.Sway = 16; }); yield return Mix(Loud, Stand, .8).With(p => { p.HY = 4; p.HeadRot = 30; p.Jaw = 0; p.Sway = -12; }); yield return Stand.With(p => { p.HY = 2; p.HipY = -34; p.HeadRot = 24; p.Sway = 6; });
    }

    // ---- broken chord ------------------------------------------------------------------
    static readonly CrowPose Riff = Stand.With(p => { p.Hold = CrowHold.Play; p.Scrape = false; p.HipX = -10; p.HipY = -31; p.Lean = 16; p.Hunch = 30; p.HX = 23; p.HY = -6; p.Bow = 11; p.HeadRot = 24; p.NX = -24; p.FX = 13; p.Sw = -5; p.PX = 8; p.PY = 14; p.FarSlide = 20; p.WingFront = false; p.NW = 140; p.NO = .25; p.NP = 124; p.NS = 106; p.Eye = CrowEye.Shut; });
    static readonly CrowPose Raised = Riff.With(p => { p.Strum = -50; p.EN = -1; p.NearOpen = true; p.HipX = -11; p.Sw = -10; });
    static IEnumerable<CrowPose> TeleChord()
    {
        yield return Mix(Stand, Riff, .4).With(p => { p.Hold = CrowHold.Hand; p.Scrape = false; p.Sw = 70; p.HNX = 4; p.HNY = 20; }); yield return Riff.With(p => { p.Strum = -4; p.HY = 4; p.Sway = -10; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Raised.With(p => { p.HipY += Math.Min(2, k * .6); p.HY += k % 2; p.Sway = 6 - k * 2.5; p.OffX = k > 3 ? k % 2 : 0; }), (g, r) => { if (k > 1) g.Glint(r.HaN + new Pt(-2, -8), k > 3 ? 5 : 3, Bone, Straw); if (k > 0) Wave(g, r.SwordAt.X + 10, r.SwordAt.X + 48, r.SwordAt.Y - 24, 2 + k * .6, k, Concrete); }); }
    }
    static void Wall(Fig g, CrowRig r, double y, int k) { for (int j = 0; j < 4 - k; j++) Wave(g, r.SwordAt.X + 8 + k * 14, 187, y + j * 6 - 9, 9 - k * 2, j + k * 7, j % 2 == 0 ? Bone : Rust); Sparks(g, new(r.SwordAt.X + 6, r.SwordAt.Y), 14 - k * 4, 26 + k * 8, k + (int)y, -70, 60); }
    // 16 frames. Strums on 1 (low), 5 (HIGH), 12 (low). The gap before three is the joke.
    /// <summary>The same poses, held so that the strums fall where the game sends its waves: 0.09, 0.75 and 1.31 s.</summary>
    static IEnumerable<CrowPose> ChordInTime()
    {
        var f = Chord().ToList(); return new[] { 0, 1, 2, 3, 9, 10, 11, 4, 5, 6, 7, 8, 11, 11, 12, 13 }.Select(i => f[i]);
    }
    static IEnumerable<CrowPose> Chord()
    {
        var low = Riff.With(p => { p.HipY = -25; p.HipX = -13; p.Lean = 28; p.HX = 25; p.HY = -1; p.HeadRot = 30; p.Sw = 9; p.PY = 13; p.Strum = 13; p.NX = -30; p.FX = 15; p.NP = 150; p.NO = .5; p.Drag = 4; });
        var high = Riff.With(p => { p.HipY = -40; p.HipX = -2; p.Lean = -14; p.Hunch = 8; p.HX = 12; p.HY = -25; p.Bow = 5; p.HeadRot = -34; p.Jaw = 3; p.Sw = -56; p.PX = 12; p.PY = 4; p.Strum = 12; p.NW = 200; p.NO = 1; p.NP = 186; p.NS = 108; p.FW = -12; p.FO = .8; p.FP = 4; p.FS = 72; p.Wild = .7; p.HA = 140; p.NX = -16; p.FX = 15; p.FY = -10; p.FR = -20; });
        yield return Fxd(low.With(p => { p.Strum = -14; p.Sway = -20; }), null);
        yield return Fxd(low.With(p => p.Sway = 30), (g, r) => { Wall(g, r, 134, 0); Dust(g, 100, 40, 9, 0, 6); }); yield return Fxd(low.With(p => { p.HipY += 1; p.Sway = 10; }), (g, r) => Wall(g, r, 134, 1)); yield return Fxd(Mix(low, high, .4).With(p => { p.Strum = -30; p.EN = -1; p.Jaw = 1; }), (g, r) => Wall(g, r, 134, 2)); yield return Mix(low, high, .8).With(p => { p.Strum = -46; p.EN = -1; p.NearOpen = true; p.Jaw = 2; p.NP = 150; });
        yield return Fxd(high, (g, r) => { Wall(g, r, 62, 0); Feathers(g, r.Chest, 4, 44, 0, 4); }); yield return Fxd(high.With(p => { p.HeadRot = -42; p.NP = 196; p.Sway = 10; }), (g, r) => Wall(g, r, 62, 1)); yield return Fxd(high.With(p => { p.Jaw = 2; p.NP = 170; p.FY = -4; p.Sway = -8; }), (g, r) => Wall(g, r, 62, 2));
        yield return Mix(high, Raised, .6).With(p => { p.HeadRot = 0; p.Jaw = 0; p.NP = 140; p.Sway = 20; });
        for (int i = 0; i < 3; i++) { int k = i; yield return Raised.With(p => { p.HipY -= 2; p.Strum = -40 - k * 6; p.HY += k == 1 ? 3 : 0; p.Sway = 8 - k * 6; p.Eye = k == 1 ? CrowEye.Tired : CrowEye.Shut; }); }
        yield return Fxd(low.With(p => { p.HipY = -23; p.Sway = 34; p.Strum = 16; p.Jaw = 2; }), (g, r) => { Wall(g, r, 134, 0); Dust(g, 100, 52, 12, 0, 9); Slip(g, 4, 2); }); yield return Fxd(low.With(p => { p.HipY = -22; p.Sway = 8; p.Strum = 14; p.Jaw = 1; }), (g, r) => { Wall(g, r, 134, 1); Dust(g, 100, 52, 12, 1, 9); }); yield return Fxd(low.With(p => { p.HipY = -25; p.Sway = -6; }), (g, r) => Wall(g, r, 134, 2)); yield return Mix(low, Riff, .7).With(p => p.Strum = 4);
    }

    // ---- carrion drop: one flap is enough --------------------------------------------------
    static readonly CrowPose Lifted = Stand.With(p => { p.HipX = -4; p.HipY = -37; p.Lean = 6; p.Hunch = 24; p.HX = 21; p.HY = 4; p.HeadRot = 32; p.NX = -10; p.FX = 8; p.NW = 246; p.NO = 1; p.NP = 266; p.NS = 208; p.FW = -58; p.FO = 1; p.FP = -82; p.FS = -20; p.WingFront = false; p.Scrape = false; p.Sw = 112; p.HNX = -8; p.HNY = 28; p.HFX = 8; p.HFY = 28; p.Eye = CrowEye.Shut; });
    static IEnumerable<CrowPose> TeleDrop()
    {
        yield return Stand.With(p => { p.HipY = -31; p.HY = 3; p.HeadRot = 26; p.NW = 150; p.NO = .3; p.NP = 134; p.NS = 110; p.FW = 40; p.FP = 50; p.FO = .3; p.WingFront = false; }); yield return Mix(Stand, Lifted, .6).With(p => { p.NW = 200; p.NO = .8; p.NP = 176; p.NS = 120; p.FW = -14; p.FO = .8; p.FP = 6; p.FS = 60; p.WingFront = false; p.Scrape = false; p.Sw = 130; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Lifted.With(p => { p.HipY -= Math.Min(3, k); p.NW += k == 0 ? -12 : k * .8; p.NP += k == 0 ? -34 : k % 2 * 3; p.FP -= k == 0 ? -30 : k % 2 * 3; p.Sw += Sin(k / 5.0) * 7; p.Sway = 8 - k * 3; }), (g, r) => { if (k > 2) Dust(g, 96, 30, 6, k - 3, 5); }); }
    }
    /// <summary>Perched on nothing, knees up, looking down at his supper.</summary>
    public static readonly CrowPose Perch = Stand.With(p => { p.HipX = -10; p.HipY = -34; p.Lean = 30; p.Hunch = 26; p.HX = 24; p.HY = 10; p.Bow = 13; p.HeadRot = 40; p.NX = -14; p.NY = -8; p.NR = 34; p.FX = 2; p.FY = -11; p.FR = 30; p.Hold = CrowHold.Two; p.Scrape = false; p.Sw = 22; p.FarSlide = 14; p.HNX = -2; p.HNY = 26; p.EF = -1; p.NW = 206; p.NO = 1; p.NP = 196; p.NS = 122; p.FW = -30; p.FO = 1; p.FP = -18; p.FS = 60; p.WingFront = false; });
    /// <summary>Flat as a plank, the blade under him.</summary>
    public static readonly CrowPose Flat = Stand.With(p => { p.HipX = -22; p.HipY = -19; p.Lean = 74; p.Hunch = 14; p.HX = 26; p.HY = -5; p.Bow = 8; p.HeadRot = 0; p.Jaw = 2; p.NX = -56; p.NY = -9; p.NR = 74; p.FX = -50; p.FY = -15; p.FR = 70; p.Hold = CrowHold.Loose; p.Scrape = false; p.Sw = 0; p.PX = -6; p.PY = -7; p.HNX = -3; p.HNY = 13; p.HFX = 16; p.HFY = 12; p.NW = 238; p.NO = 1; p.NP = 246; p.NS = 196; p.FW = -58; p.FO = 1; p.FP = -66; p.FS = -110; p.WingFront = false; p.Wild = .5; p.HA = 230; p.Eye = CrowEye.Wide; p.Drag = 0; });
    // 20 frames. Falls from 11 (55%), lands on 14 (70%).
    public static IEnumerable<CrowPose> Drop()
    {
        yield return Fxd(Lifted.With(p => { p.NW = 150; p.NP = 130; p.NS = 104; p.FW = 34; p.FP = 50; p.FS = 80; p.OffY = -9; p.NR = p.FR = 30; p.HY = 8; p.Sway = 20; }), (g, r) => Dust(g, 96, 54, 14, 0, 9)); yield return Fxd(Perch.With(p => { p.NW = 164; p.NP = 140; p.FW = 14; p.FP = 40; p.OffY = -16; }), (g, r) => Dust(g, 96, 60, 14, 1, 9));
        for (int i = 0; i < 8; i++) { int k = i; double t = i / 8.0; yield return Perch.With(p => { p.OffY = -18 - Sin(t) * 2; p.NW += Sin(t) * 10; p.NP += Sin(t - .15) * 16; p.NS += Sin(t - .2) * 8; p.FW -= Sin(t) * 10; p.FP -= Sin(t - .15) * 16; p.HY += Sin(t) * 1.5; p.HeadRot += k is 3 or 4 ? 12 : 0; p.Sway = Sin(t - .2) * 10; p.NR += Sin(t) * 6; }); }
        yield return Mix(Perch, Flat, .5).With(p => { p.OffY = -22; p.Lean = 56; p.HipY = -30; p.Hold = CrowHold.Hand; p.Sw = 10; p.Eye = CrowEye.Shut; p.Jaw = 0; });
        for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(Flat.With(p => { p.OffY = -24 + k * 9; p.HipY += k; p.PY += k; p.Sway = k * 6; p.NP += k * 4; }), (g, r) => { for (int j = 0; j < 9; j++) { double x = 44 + j * 13, y = r.Hip.Y - 22 - Noise(j, k) / 9.0; Line(g, new(x, y - 16 - Noise(j, k + 3) / 8.0), new(x, y), j % 3 == 0 ? Bone : j % 3 == 1 ? Fog : Concrete, true, 40, j); } }); }
        var splat = Flat.With(p => { p.HipY = -16; p.PY = -4; p.HX = 27; p.HY = -8; p.NX = -56; p.NY = -1; p.NR = 40; p.FX = -48; p.FY = -4; p.FR = 40; p.HNX = -3; p.HNY = 9; p.HFX = 26; p.HFY = 6; p.FarOpen = true; p.NW = 214; p.NP = 206; p.NS = 160; p.FW = -30; p.FP = -26; p.FS = -60; p.Jaw = 3; p.Eye = CrowEye.Shut; });
        yield return Fxd(splat, (g, r) => { Dust(g, 104, 70, 18, 0, 12); for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 5; j++) Line(g, new(104 + s * (24 + j * 7), 149), new(104 + s * (36 + j * 11), 149 - (5 - j) * 12), j % 2 == 0 ? Bone : Rust, true); Sparks(g, new(112, 146), 26, 66, 2, 190, 350); Slip(g, 6, 3); });
        yield return Fxd(splat.With(p => { p.NP = 190; p.NS = 150; p.FP = -8; p.HY = -4; p.Jaw = 2; p.Wild = .8; p.HA = 260; }), (g, r) => { Dust(g, 104, 74, 18, 1, 14); Sparks(g, new(112, 146), 16, 80, 5, 190, 350); Feathers(g, new(96, 120), 7, 50, 0, 8); });
        yield return Fxd(splat.With(p => { p.NW = 190; p.NP = 172; p.NS = 140; p.FW = 0; p.FP = 10; p.FS = 30; p.HY = 3; p.HeadRot = 12; p.Jaw = 0; p.Wild = 0; p.HA = 100; p.NO = .8; p.FO = .7; }), (g, r) => { Dust(g, 104, 78, 16, 2, 16); Feathers(g, new(96, 120), 7, 56, 2, 8); });
        yield return splat.With(p => { p.HipX = -18; p.HipY = -14; p.Lean = 62; p.NW = 170; p.NP = 158; p.NS = 130; p.FW = 30; p.FP = 40; p.FS = 60; p.FO = .4; p.HY = 9; p.HeadRot = 20; p.Jaw = 0; p.Wild = 0; p.HA = 90; p.NO = .6; p.NX = -46; p.FX = -14; p.FY = 0; p.FR = 0; });
        yield return Empty.With(p => { p.Hold = CrowHold.Hand; p.Scrape = false; p.Sw = 20; p.HNX = 2; p.HNY = 26; p.HipY = -22; p.Lean = 50; p.FX = 10; p.NX = -30; }); yield return Mix(Empty, Stand, .5).With(p => { p.Hold = CrowHold.Hand; p.Scrape = false; p.Sw = 60; p.HNX = 0; p.HNY = 23; p.EN = 1; p.Sway = 8; });
    }

    // ---- bleeding chorus: sits down in the middle of the fight ------------------------------
    static IEnumerable<CrowPose> TeleChorus()
    {
        yield return Stand.With(p => { p.HipY = -28; p.Lean = 20; p.HX = 23; p.HY = 6; p.NX = -14; p.FX = 13; p.HeadRot = 26; p.Sway = -8; }); yield return Stand.With(p => { p.HipY = -18; p.HipX = -8; p.Lean = 26; p.HX = 23; p.HY = 8; p.NX = -10; p.FX = 16; p.HeadRot = 30; p.Hold = CrowHold.Play; p.Scrape = false; p.Sw = 10; p.WingFront = false; p.NP = 130; p.NS = 112; });
        yield return Fxd(Seat.With(p => { p.HipY = -8; p.HY = 6; p.HeadRot = 30; p.Sway = 18; p.NP = 150; }), (g, r) => Dust(g, 92, 36, 9, 0, 5)); yield return Seat.With(p => { p.Strum = -8; p.Sw = -34; p.Sway = -6; });
        // strumming hand up, neck of the guitar up, one breath
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(Seat.With(p => { p.Sw = -48; p.PX = 11; p.PY = 6; p.Strum = -36; p.EN = -1; p.NearOpen = true; p.Lean = -8; p.Hunch = 16; p.HX = 13; p.HY = -20; p.HeadRot = -14 - k * 3; p.Eye = CrowEye.Shut; p.HY -= k * .5; p.Sway = 6 - k * 3; p.NW = 150; p.NO = .4 + k * .05; p.NP = 152; }), (g, r) => { Ring(g, r.SwordAt, 16 + k * 9, 2, k, Concrete, Concrete, true, 1, 110); }); }
    }
    static IEnumerable<CrowPose> Chorus()
    {
        for (int i = 0; i < 16; i++)
        {
            int k = i; double t = i / 16.0; bool wail = k is >= 9 and <= 13; double q = k == 9 || k == 13 ? .6 : 1;
            var b = Strumming(t * 2, 1).With(p => { p.Eye = CrowEye.Shut; p.NW = 152; p.NO = .45; p.NP = 150 + Sin(t * 2 - .2) * 8; p.NS = 118; p.FW = 34; p.FP = 30; p.FO = .4; });
            if (wail) b = Mix(b, b.With(p => { p.Lean = -14; p.Hunch = 6; p.HX = 10; p.HY = -25; p.Bow = 5; p.HeadRot = -44; p.Jaw = 3; p.Sw = -42; p.Wild = .5; p.HA = 130; p.NW = 196; p.NO = .8; p.NP = 176; p.HipX += 2; p.NS = 116; p.FW = -14; p.FO = .78; p.FP = 4; p.FS = 60; }), q).With(p => { p.Jaw = q < 1 ? 2 : 3; });
            yield return Fxd(b, (g, r) => { if (k % 4 < 3) { Ring(g, r.SwordAt, 20 + k % 4 * 20, 4, k, k % 4 == 0 ? Bone : Fog, k % 4 == 0 ? Rust : Concrete, true, 1, 60 + k % 4 * 40); Wave(g, r.SwordAt.X + 10, 186, r.SwordAt.Y + 2, 6 - k % 4 * 1.5, k, Rust); } if (wail) Ring(g, r.Beak, 10 + (k - 9) * 8, 3, k + 5, Bone, Rust, true, 1, 50); });
        }
    }

    // ---- undertow ------------------------------------------------------------------------------
    static readonly CrowPose HighStab = Stand.With(p => { p.HipX = -4; p.HipY = -38; p.Lean = -12; p.Hunch = -2; p.HX = -9; p.HY = -23; p.Bow = 4; p.HeadRot = -56; p.HA = 110; p.Eye = CrowEye.Shut; p.Hold = CrowHold.Two; p.Scrape = false; p.Sw = 86; p.Slide = 0; p.FarSlide = -9; p.HNX = 28; p.HNY = -10; p.EN = -1; p.EF = 1; p.NX = -20; p.FX = 10; p.NW = 158; p.NO = .55; p.NP = 134; p.NS = 104; p.WingFront = false; p.FW = 50; p.FP = 70; p.FO = .2; p.Wild = .1; });
    static readonly CrowPose Plant = Stand.With(p => { p.HipX = -14; p.HipY = -20; p.Lean = 22; p.Hunch = 30; p.HX = 18; p.HY = 6; p.Bow = 13; p.HeadRot = 40; p.Hold = CrowHold.Two; p.Scrape = false; p.Sw = 88; p.FarSlide = -10; p.HNX = 21; p.HNY = 4; p.EN = 1; p.EF = -1; p.NX = -34; p.NR = 24; p.FX = 8; p.NW = 172; p.NO = .7; p.NP = 158; p.NS = 122; p.WingFront = false; p.FW = 30; p.FP = 40; p.FO = .4; p.Eye = CrowEye.Shut; });
    static IEnumerable<CrowPose> TeleUndertow()
    {
        yield return Stand.With(p => { p.HipY = -33; p.Hold = CrowHold.Two; p.Scrape = false; p.Sw = 130; p.FarSlide = -9; p.HNX = 2; p.HNY = 22; p.HY = 3; p.WingFront = false; }); yield return Mix(Stand, HighStab, .65).With(p => { p.Hold = CrowHold.Two; p.Scrape = false; p.FarSlide = -9; p.HNX = 18; p.HNY = 4; p.EN = 1; p.Sw = 98; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(HighStab.With(p => { p.HNY -= Math.Min(4, k * 1.3); p.HipY -= Math.Min(2, k * .6); p.Lean -= k * .8; p.OffX = k > 3 ? k % 2 : 0; p.Sway = k * 3; p.NP += k * 2; }), (g, r) => { if (k > 1) g.Glint(new(r.Tip.X, r.Tip.Y - 2), k > 3 ? 6 : 4, Bone, Straw); if (k > 0) Ring(g, new(r.Tip.X, Floor - 3), 6 + k * 4, 0, 1, Fog, Concrete, true, .16, 60); }); }
    }
    static void Splash(Fig g, double x, int k) { for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 6; j++) { double h = (40 - j * 5) * Math.Sin(Math.PI * Math.Min(1, (k + 1) / 5.0)), dx = s * (5 + j * 4 + k * (2 + j)); for (int w = 0; w < 3 - j / 3; w++) Line(g, new(x + s * (3 + j * 2) + w, Floor - 1), new(x + dx + w, Floor - 1 - h), j % 3 == 0 ? Bone : j % 3 == 1 ? Fog : Rgba.Hex("56707F"), true, 40 + k * 26, j + k); } }
    // 16 frames. The blade goes in on 1; the surge is let go on 3.
    static IEnumerable<CrowPose> Undertow()
    {
        yield return Fxd(Mix(HighStab, Plant, .6).With(p => { p.HNY = -2; p.HNX = 22; p.HeadRot = 30; p.NW = 200; p.NP = 214; p.NO = 1; p.Sway = -30; p.Sw = 88; p.Jaw = 2; }), (g, r) => Slash(g, new(r.HaN.X - 24, r.HaN.Y + 14), 34, 52, 0, -70, 40, 8, 2, true));
        for (int i = 0; i < 12; i++)
        {
            int k = i; bool push = k is >= 2 and <= 5; yield return Fxd(Plant.With(p => { p.OffX = k < 9 ? k % 2 : 0; p.HNY += k == 0 ? 3 : 0; p.HipY += k == 0 ? 2 : 0; p.Sway = Sin(k / 4.0) * 12; p.NP += Sin(k / 6.0) * 6; if (push) { p.NW = 212; p.NP = 206; p.NO = 1; p.FW = -20; p.FO = 1; p.FP = -6; p.FS = 70; p.HY = -8; p.HX = 22; p.HeadRot = 0; p.Jaw = 3; p.Wild = .4; p.HA = 160; } else if (k > 5) { double q = (k - 5) / 6.0; p.HY += q * 4; p.NP -= q * 14; p.NO -= q * .3; } }),
                (g, r) => { if (k < 5) Splash(g, r.Tip.X, k); for (int j = 0; j < 3; j++) { double q = (k * 11 + j * 26) % 78; Ring(g, new(r.Tip.X, Floor - 3), 6 + q, 0, j, q < 30 ? Bone : Fog, Concrete, true, .1, (int)(40 + q * 1.8)); } if (k == 0) { Slip(g, 3, 2); Sparks(g, new(r.Tip.X, Floor - 6), 14, 36, 3); } if (push) Wave(g, r.Tip.X + 8, 186, Floor - 14, 10, k, Rust); });
        }
        yield return Fxd(Plant.With(p => { p.HNY = -4; p.HipY = -26; p.Lean = 14; p.HY = 2; p.NP = 134; p.NW = 150; p.NO = .4; p.FO = 0; p.FP = 80; }), (g, r) => Splash(g, r.Tip.X, 3)); yield return Mix(Plant, Stand, .55).With(p => { p.Hold = CrowHold.Hand; p.Scrape = false; p.Sw = 96; p.HNX = 8; p.HNY = 14; p.WingFront = false; }); yield return Mix(Plant, Stand, .85).With(p => { p.Hold = CrowHold.Hand; p.Scrape = false; p.Sw = 122; p.HNX = -2; p.HNY = 22; });
    }

    // ---- falling beam: a chord for the building -----------------------------------------------------
    static readonly CrowPose Roof = Stand.With(p => { p.HipX = -10; p.HipY = -26; p.Lean = 20; p.Hunch = 26; p.HX = 23; p.HY = 6; p.HeadRot = 30; p.Scrape = false; p.Sw = -80; p.HNX = 9; p.HNY = -21; p.EN = -1; p.HFX = 8; p.HFY = 27; p.NX = -28; p.FX = 14; p.NP = 104; p.NS = 96; p.Eye = CrowEye.Tired; });
    static IEnumerable<CrowPose> TeleBeam()
    {
        yield return Stand.With(p => { p.HipY = -31; p.Scrape = false; p.Sw = 60; p.HNX = 8; p.HNY = 22; p.HY = 3; p.Sway = -10; }); yield return Mix(Stand, Roof, .7).With(p => { p.Scrape = false; p.Sw = -14; p.HNX = 22; p.HNY = -2; p.EN = 1; p.Sway = -16; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Roof.With(p => { p.Sw += k == 0 ? -10 : Sin(k / 2.5) * 2; p.HipY += k == 0 ? 2 : 0; p.HeadRot -= k > 3 ? 6 : 0; p.HNY -= Math.Min(1, k); p.Sway = 8 - k * 3; }), (g, r) => { if (k > 1) g.Glint(new(r.Tip.X - 2, Math.Max(9, r.Tip.Y + 3)), k > 3 ? 6 : 4, Bone, Straw); for (int j = 0; j < k; j++) Put(g, 50 + Noise(j, 5) / 2.6, 12 + (j * 23 + k * 11) % 90, j % 2 == 0 ? Fog : Concrete, true); }); }
    }
    // 16 frames. Chords on 2, 7 and 12, each heavier.
    static IEnumerable<CrowPose> Beam()
    {
        yield return Mix(Roof, Riff, .5).With(p => { p.Hold = CrowHold.Hand; p.Sw = -50; p.HNX = 16; p.HNY = 4; p.EN = 1; p.WingFront = false; });
        for (int c = 0; c < 3; c++)
        {
            int n = c; yield return Riff.With(p => { p.Strum = -48; p.EN = -1; p.NearOpen = true; p.HipY = -35 - n; p.Sw = -16; p.HY = -12; p.HeadRot = 4; p.FY = -6 - n * 2; p.FR = -14; p.NW = 170 + n * 8; p.NO = .6 + n * .2; p.NP = 176; p.NS = 116; p.Sway = -14; p.Jaw = n; });
            for (int i = 0; i < 4; i++)
            {
                int k = i; if (n == 2 && k == 3) break; yield return Fxd(Riff.With(p => { p.HipY = -24 + (k == 0 ? 1 : 0) - n * .5; p.HipX = -12; p.Lean = 26; p.HX = 24; p.HY = k == 0 ? 2 : -2; p.HeadRot = 34; p.Sw = 6 - k * 3; p.Strum = 15 - k * 3; p.NX = -29; p.FX = 15; p.OffX = k % 2; p.Sway = k == 0 ? 34 : k == 1 ? 14 : -8; p.NW = 150; p.NO = .5; p.NP = 142; p.Drag = 3 - k; }),
                    (g, r) => { double w = 1 + n * .4; if (k < 3) { for (int j = 0; j < 3 + n; j++) { double x = r.SwordAt.X + 14 + j * 15 - 12; Pt a = new(x, r.SwordAt.Y - 16 - k * 16), b = new(x + 4, Math.Max(4, a.Y - 26 * w)); for (int z = 0; z < 5; z++) { Pt p0 = Geo.Mix(a, b, z / 5.0) + new Pt(z % 2 == 0 ? -4 : 4, 0), p1 = Geo.Mix(a, b, (z + 1) / 5.0) + new Pt(z % 2 == 0 ? 4 : -4, 0); Line(g, p0, p1, (j + k) % 2 == 0 ? Bone : Rust, true, k * 40, j + z); Line(g, p0 + new Pt(1, 0), p1 + new Pt(1, 0), (j + k) % 2 == 0 ? Fog : Iron.Dark, true, k * 40, j + z); } } Dust(g, 96, 44 + n * 12, 10 + n * 3, k, 6 + n * 3); Sparks(g, r.SwordAt, 12 - k * 3 + n * 3, 24 + k * 9, k + n * 5, 200, 380); } if (k == 0) Slip(g, 3 + n, 1 + n); });
            }
        }
        yield return Mix(Riff, Stand, .6).With(p => { p.Hold = CrowHold.Hand; p.Scrape = false; p.Sw = 84; p.HNX = 0; p.HNY = 22; });
    }

    // ---- murder: he has friends, apparently --------------------------------------------------------------
    static readonly CrowPose Falconer = Stand.With(p => { p.HipX = -2; p.HipY = -35; p.Lean = -8; p.Hunch = 22; p.HX = 8; p.HY = -25; p.Bow = 9; p.HeadRot = 16; p.Scrape = false; p.Sw = 92; p.HNX = -21; p.HNY = 11; p.EN = -1; p.HFX = 30; p.HFY = 1; p.EF = 1; p.FarOpen = true; p.NX = -4; p.FX = 16; p.FR = 0; p.NW = 112; p.NP = 90; p.NS = 88; });
    static readonly string[] Perched = { "..........kkkk....", ".........kkkgkk...", ".........kkkkwkoo.", ".........kkkkkkooo", "........kkkkkk....", "......kkkgkkkk....", "....kkkgkkkkkk....", "...kkgkkkgkkkk....", "..kkkkkgkkkkk.....", ".kkkgkkkkkkk......", "kkkkkkkkkk........", "kkk....o.o........", ".......o.oo......." }, Flying = { "k...........kk....", "kk.........kkk....", "kgkk......kkgk....", ".kgkkk...kkgkk....", "..kkgkk.kkgkk.....", "...kkkkkkkkkkkkk..", "....kkkkkkkkkkwkoo", ".kkkkkkgkkkkkkkko.", "kkkkkgkkkkkkkk....", "kkkk...kkk........" };
    static void Bird(Fig g, Pt c, int pose)
    {
        var art = pose == 0 ? Perched : Flying; const int w = 18; bool In(int i, int j) => j >= 0 && j < art.Length && i >= 0 && i < w && art[j][i] != '.'; double x0 = c.X - 9, y0 = c.Y - art.Length;
        for (int y = -1; y <= art.Length; y++) for (int x = -1; x <= w; x++) if (!In(x, y) && (In(x - 1, y) || In(x + 1, y) || In(x, y - 1) || In(x, y + 1))) Put(g, x0 + x, y0 + y, Rgba.Hex("7C8A72"), true);
        for (int y = 0; y < art.Length; y++) for (int x = 0; x < w; x++) { char q = art[y][x]; if (q != '.') Put(g, x0 + x, y0 + y, q switch { 'k' => Rgba.Hex("171A18"), 'g' => Rgba.Hex("4A5150"), 'w' => Bone, _ => Straw }); }
    }
    static IEnumerable<CrowPose> TeleMurder()
    {
        yield return Mix(Stand, Falconer, .35).With(p => { p.Scrape = false; p.Sw = 122; p.HFY = 16; }); yield return Mix(Stand, Falconer, .8).With(p => { p.Scrape = false; p.Sw = 100; p.HFY = 0; p.HFX = 25; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Falconer.With(p => { p.HFY += k == 2 ? 3 : 0; p.HeadRot += k > 2 ? (k % 2 == 0 ? 8 : 0) : 0; p.Sway = k * 2 - 4; p.Jaw = k == 1 ? 1 : 0; }), (g, r) => { if (k > 0) Bird(g, r.HaF + (k == 1 ? new Pt(20, -14) : new Pt(4, -4)), k == 1 ? 1 : 0); }); }
    }
    // 16 frames. Lets them go on 1, then points, bored, seven times.
    static IEnumerable<CrowPose> Murder()
    {
        yield return Fxd(Falconer.With(p => { p.HFY = 8; p.HFX = 24; p.HY = -20; p.HipY = -32; p.HeadRot = 16; }), (g, r) => Bird(g, r.HaF + new Pt(4, -4), 0));
        var send = Falconer.With(p => { p.HFX = 30; p.HFY = -16; p.Lean = 8; p.HX = 24; p.HY = -16; p.HeadRot = -20; p.Jaw = 3; p.NW = 206; p.NO = 1; p.NP = 206; p.NS = 110; p.WingFront = false; p.FW = -30; p.FO = 1; p.FP = -40; p.FS = 60; p.Wild = .5; p.HA = 150; p.FX = 20; });
        yield return Fxd(send, (g, r) => { Bird(g, r.HaF + new Pt(12, -20), 1); Feathers(g, r.HaF, 6, 22, 0, 6); Ring(g, r.Beak, 14, 3, 2, Bone, Rust); }); yield return Fxd(send.With(p => { p.NP = 188; p.Jaw = 2; }), (g, r) => { Feathers(g, r.HaF, 6, 32, 1, 6); Ring(g, r.Beak, 26, 4, 4, Fog, Concrete); });
        for (int i = 0; i < 11; i++) { int k = i; double q = Math.Min(1, (k + 1) / 3.0), s = Sin(k / 3.2); yield return Mix(send, Falconer, q).With(p => { p.WingFront = q > .9; p.Jaw = 0; p.Scrape = false; p.HFX = 26 + s * 3; p.HFY = -4 - s * 9; p.HX = 19; p.HY = -14 + s * 2.5; p.HeadRot = 10 + s * 6; p.Sway = Sin(k / 3.2 - .2) * 9; p.HipY += s * .8; p.NP = q < 1 ? 130 : 92; p.Eye = k is 5 or 6 ? CrowEye.Shut : CrowEye.Tired; }); }
        yield return Mix(Falconer, Stand, .4).With(p => { p.Scrape = false; p.Sw = 104; p.HFY = 12; p.HY = -4; }); yield return Mix(Falconer, Stand, .8).With(p => { p.Scrape = false; p.Sw = 128; });
    }

    // ---- meltdown: ugly on purpose ----------------------------------------------------------------------------
    static readonly CrowPose Ball = Stand.With(p => { p.HipX = -8; p.HipY = -19; p.Lean = 20; p.Hunch = 44; p.HX = 12; p.HY = 14; p.Bow = 11; p.HeadRot = 52; p.HNX = 27; p.HNY = -2; p.EN = -1; p.NearOpen = true; p.Hold = CrowHold.Loose; p.Sw = 180; p.PX = -6; p.PY = -6; p.SwordFront = false; p.HFX = 14; p.HFY = 12; p.FarOpen = true; p.NX = -18; p.FX = 10; p.NW = 160; p.NO = .25; p.NP = 112; p.NS = 98; p.FW = 88; p.FO = .1; p.FP = 104; p.FS = 100; p.FarWingFront = true; p.Eye = CrowEye.Shut; });
    static IEnumerable<CrowPose> TeleMelt()
    {
        yield return Mix(Stand, Ball, .4); yield return Mix(Stand, Ball, .85);
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Ball.With(p => { p.OffX = (k % 2 == 0 ? -1 : 1) * (k > 2 ? 1.5 : 1); p.HipY += k * .3; p.HeadRot += k % 2 * 6; p.Jaw = k > 3 ? 1 : 0; p.Wild = k * .08; p.HA = 90 + k * 8; p.Sway = k % 2 == 0 ? 8 : -8; p.NP -= k; }), (g, r) => { for (int j = 0; j < 2 + k; j++) { double a = 200 + j * 160.0 / (1 + k); Pt c = r.Neck + new Pt(4, 6); Line(g, c + Geo.Dir(a, 30 + k % 2 * 3), c + Geo.Dir(a + 4, 37 + k), j % 2 == 0 ? Bone : Rust, true); } if (k > 2) Slip(g, k, 1); }); }
    }
    // 40 frames. Swings land on 2, 10, 18, 26 and 34 (5, 25, 45, 65, 85%). Each has less warning and more arc than the last; between them he is only trying not to fall.
    static IEnumerable<CrowPose> Melt()
    {
        CrowPose Swing(Action<CrowPose> f) => Rip.With(p => { p.HA = 190; f(p); });
        // wind, hit, follow for each swing
        var wind = new[] {
            Drawn.With(p => { p.Jaw = 2; p.HipX = -12; p.Wild = .3; }),
            Swing(p => { p.HipX = -16; p.HipY = -28; p.Lean = 34; p.HX = 20; p.HY = 6; p.HeadRot = 26; p.HNX = 8; p.HNY = 24; p.Sw = 46; p.NW = 170; p.NP = 150; p.HA = 120; p.Jaw = 1; }),
            Swing(p => { p.HipX = 3; p.HipY = -36; p.Lean = -16; p.Hunch = 2; p.HX = 4; p.HY = -23; p.HeadRot = -36; p.HNX = -6; p.HNY = -25; p.EN = -1; p.Sw = -156; p.NW = 220; p.NP = 236; p.NX = -10; p.FX = 22; p.FY = -7; p.FR = -20; }),
            Swing(p => { p.Flip = true; p.HipX = -6; p.HipY = -30; p.Lean = 14; p.HX = 23; p.HY = -4; p.HeadRot = 8; p.HNX = 20; p.HNY = 8; p.Sw = 10; p.NX = -18; p.FX = 14; p.Eye = CrowEye.Wide; p.NW = 184; }),
            Swing(p => { p.HipX = 9; p.HipY = -39; p.Lean = -20; p.Hunch = 0; p.HX = -2; p.HY = -23; p.HeadRot = -46; p.HNX = -8; p.HNY = -22; p.EN = -1; p.Sw = -166; p.NW = 214; p.NP = 240; p.FW = -40; p.FO = 1; p.FP = -58; p.FS = 40; p.NX = -4; p.FX = 18; p.FY = -12; p.FR = -30; p.Eye = CrowEye.Wide; }) };
        var hit = new[] {
            Swing(p => { p.Sw = 4; p.HNX = 27; p.HNY = 6; p.HipY = -28; p.Lean = 24; p.HY = -8; p.HeadRot = 4; }),
            Swing(p => { p.Sw = -46; p.HNX = 22; p.HNY = -12; p.HipX = -10; p.HipY = -33; p.Lean = 2; }),
            Swing(p => { p.Sw = 30; p.HNX = 25; p.HNY = 12; p.HipX = -20; p.HipY = -24; p.Lean = 42; p.HX = 25; p.HY = 4; p.HeadRot = 24; p.NW = 216; p.NP = 224; p.NS = 150; }),
            Swing(p => { p.Sw = -4; p.HNX = 28; p.HNY = 2; p.HipX = -18; p.HipY = -27; p.Lean = 30; p.HX = 18; p.HY = -20; p.HeadRot = -20; p.NW = 182; p.NP = 172; p.NX = -40; }),
            Swing(p => { p.Sw = 14; p.HNX = 24; p.HNY = 15; p.HipX = -26; p.HipY = -20; p.Lean = 54; p.HX = 27; p.HY = 5; p.HeadRot = 20; p.NW = 226; p.NP = 236; p.NS = 160; p.FW = 250; p.FP = 262; p.NX = -50; p.NR = 34; p.FX = 4; }) };
        var after = new[] {
            Swing(p => { p.Sw = -36; p.HNX = 22; p.HNY = -10; p.HipX = -10; p.Lean = 26; p.HX = 26; p.HY = -2; p.NX = -32; p.NY = -8; p.NR = 34; p.FX = 16; p.Jaw = 2; p.HA = 60; p.HeadRot = 18; }),
            Swing(p => { p.Sw = -112; p.HNX = 2; p.HNY = -14; p.HipX = 4; p.HipY = -33; p.Lean = -16; p.HX = 2; p.HY = -23; p.Bow = -4; p.HeadRot = -46; p.NX = -16; p.FX = 16; p.FY = -9; p.FR = -26; p.HA = 70; }),
            Swing(p => { p.Sw = 34; p.HNX = 22; p.HNY = 18; p.HipX = -18; p.HipY = -21; p.Lean = 52; p.HX = 24; p.HY = 12; p.HeadRot = 46; p.Jaw = 1; p.NP = 180; p.NW = 190; p.HA = 80; }),
            Swing(p => { p.Sw = -30; p.HNX = 20; p.HNY = -8; p.HipX = 0; p.HipY = -34; p.Lean = -6; p.HX = 24; p.HY = -10; p.Bow = 12; p.HeadRot = 22; p.NP = 140; p.NW = 160; p.Jaw = 2; p.NX = -24; p.FX = 18; p.FY = -6; p.HA = 40; }),
            Swing(p => { p.Sw = 16; p.HNX = 22; p.HNY = 18; p.HipX = -26; p.HipY = -17; p.Lean = 58; p.HX = 24; p.HY = 14; p.HeadRot = 40; p.NP = 190; p.NW = 196; p.NX = -50; p.NR = 34; p.FX = 4; p.Jaw = 1; p.Wild = .2; p.HA = 90; p.FW = 200; p.FP = 190; p.FO = .7; }) };
        void Arc(Fig g, CrowRig r, int s, int k, bool faint) { double w = (faint ? 9 : 15) + s; switch (s) { case 0: Slash(g, new(94, 92), 88, 34, -6, 176, faint ? -30 : 2, w, k, false, faint); break; case 1: Slash(g, new(94, 88), 86, 70, 0, 110, faint ? -90 : -52, w, k, false, faint); break; case 2: Slash(g, new(92, 90), 88, 60, 0, -150, faint ? 44 : 34, w, k, false, faint); break; case 3: Slash(g, new(94, 92), 90, 30, 4, faint ? 30 : -200, faint ? -40 : 0, w, k, false, faint); break; default: Slash(g, new(88, 98), 92, 52, 0, -170, faint ? 30 : 20, w + 3, k, false, faint); break; } }
        yield return Fxd(Mix(Ball, wind[0], .7).With(p => { p.FarWingFront = false; p.EN = 1; }), (g, r) => Slip(g, 1, 2)); yield return Fxd(wind[0], (g, r) => Sparks(g, r.Tip, 12, 18, 2));
        for (int s = 0; s < 5; s++)
        {
            int q = s; int windup = s switch { 0 => 3, 1 => 2, 2 => 2, _ => 1 };
            yield return Fxd(hit[s].With(p => { p.Drag = 8; }), (g, r) => { Arc(g, r, q, 1, false); Sparks(g, r.Tip.Y > 130 ? new(r.Tip.X, Floor - 5) : r.Tip, 14 + q * 3, 26 + q * 4, q, 150, 350); Feathers(g, r.Chest, 3 + q, 40, 0, q); if (q >= 2) Dust(g, r.Tip.Y > 126 ? 140 : 96, 40, 10, 0, 8); if (q == 4) Slip(g, 9, 3); });
            yield return Fxd(Mix(hit[s], after[s], .45).With(p => { p.Drag = 5; }), (g, r) => { Arc(g, r, q, 2, true); Feathers(g, r.Chest, 3 + q, 48, 1, q); if (q >= 2) Dust(g, r.Tip.Y > 126 ? 140 : 96, 44, 10, 1, 8); });
            yield return Fxd(after[s].With(p => p.Drag = 2), (g, r) => Feathers(g, r.Chest, 3 + q, 54, 3, q)); if (s == 4) break;
            int rest = 8 - 3 - windup; for (int i = 0; i < rest; i++) { double t = (i + 1.0) / (rest + 1); int k = i; double wob = Sin(t) * (3 + q); yield return Fxd(Mix(after[s], wind[s + 1], Ease(t) * .8).With(p => { p.HipX += wob; p.HeadRot += (k % 2 == 0 ? 14 : -10); p.HY += k % 2 * 4; p.Sway = k % 2 == 0 ? 26 : -26; p.Jaw = 1; p.NX += Sin(t) * 6; p.NY = Math.Min(p.NY, -Math.Sin(Math.PI * t) * 6); p.Flip = false; }), (g, r) => { if (r.Tip.Y > 136) Sparks(g, new(r.Tip.X, Floor - 3), 6, 10, k + q); }); }
            for (int i = 0; i < windup; i++) { int k = i; yield return Fxd(wind[s + 1].With(p => { p.OffX = k % 2; p.HNX -= k; p.Sway = k * 10; }), (g, r) => { if (q >= 2) Rush(g, 70, 80, 130, 4, k + q, 26); }); }
        }
        // and then his legs are simply done
        yield return Fxd(after[4].With(p => { p.HipY = -16; p.HY = 16; p.NP = 160; p.NW = 176; p.NO = .6; p.FO = .3; p.Jaw = 0; p.Eye = CrowEye.Shut; }), (g, r) => Dust(g, 110, 50, 10, 2, 10));
        yield return Seat.With(p => { p.Sit = false; p.HipX = -14; p.HipY = -16; p.Lean = 34; p.HX = 24; p.HY = 10; p.HeadRot = 36; p.NX = -20; p.FX = 14; p.Hold = CrowHold.Hand; p.Sw = 24; p.HNX = 12; p.HNY = 24; p.Eye = CrowEye.Shut; p.NP = 150; }); yield return Fxd(Seat.With(p => { p.HipY = -8; p.Hold = CrowHold.Hand; p.Sw = 20; p.HNX = 12; p.HNY = 21; p.HY = 8; p.HeadRot = 34; p.Eye = CrowEye.Shut; p.Sway = 14; p.Jaw = 1; p.HFX = 16; p.HFY = 20; }), (g, r) => { Dust(g, 90, 36, 9, 0, 5); Breath(g, r.Beak, 1); });
    }

    // ---- last encore --------------------------------------------------------------------------------------------------
    static readonly CrowPose Over = Stand.With(p => { p.HipX = 0; p.HipY = -34; p.Lean = -10; p.Hunch = 2; p.HX = 16; p.HY = -17; p.Bow = 7; p.HeadRot = 8; p.Jaw = 0; p.Hold = CrowHold.Two; p.Scrape = false; p.Sw = 202; p.FarSlide = -9; p.HNX = 2; p.HNY = -25; p.EN = -1; p.EF = 1; p.NX = -14; p.NY = -5; p.NR = 40; p.FX = 8; p.FY = -12; p.FR = 26; p.NW = 190; p.NO = 1; p.NP = 172; p.NS = 110; p.FW = -10; p.FO = 1; p.FP = 8; p.FS = 70; p.WingFront = false; p.HA = 100; p.Wild = .15; });
    static IEnumerable<CrowPose> TeleEncore()
    {
        yield return Stand.With(p => { p.HipY = -28; p.Lean = 26; p.HY = 6; p.HeadRot = 30; p.NW = 150; p.NO = .3; p.NP = 134; p.WingFront = false; }); yield return Stand.With(p => { p.HipY = -25; p.Lean = 32; p.HX = 26; p.HY = 6; p.HeadRot = 20; p.NW = 226; p.NO = 1; p.NP = 236; p.NS = 170; p.FW = -44; p.FO = 1; p.FP = -58; p.FS = 20; p.WingFront = false; p.HNX = -12; p.Hold = CrowHold.Two; p.FarSlide = -9; });
        for (int i = 0; i < 10; i++)
        {
            int k = i; double t = i / 5.0, up = Math.Min(1, (k + 1) / 5.0); yield return Fxd(Over.With(p => { p.OffY = -2 - up * 16 - Sin(t) * 2; if (k == 0) { p.HNX = -14; p.HNY = 4; p.Sw = 176; p.EN = 1; } if (k == 1) { p.HNX = -14; p.HNY = -14; p.Sw = 190; } p.NW += Cos(t) * 14 - 4; p.NP += Cos(t - .15) * 24; p.NS += Cos(t - .2) * 8; p.FW -= Cos(t) * 14 - 4; p.FP -= Cos(t - .15) * 24; p.Sway = Sin(t) * 9; p.NR += Sin(t) * 8; p.FR += Sin(t + .2) * 8; p.HeadRot += k > 6 ? 8 : 0; }),
                (g, r) => { if (k < 4) Dust(g, 96, 58, 13, k, 9); if (k > 5) g.Glint(new(r.Tip.X + 2, r.Tip.Y), k > 7 ? 6 : 4, Bone, Straw); });
        }
    }
    /// <summary>The blade broken over the floor like a guitar at the end of a set. The echoes repeat this one too.</summary>
    static readonly CrowPose Smash = Stand.With(p => { p.HipX = -30; p.HipY = -21; p.Lean = 48; p.Hunch = 20; p.HX = 26; p.HY = 2; p.Bow = 11; p.HeadRot = 16; p.Jaw = 3; p.Eye = CrowEye.Shut; p.Hold = CrowHold.Two; p.Scrape = false; p.Sw = 8; p.FarSlide = -9; p.HNX = 22; p.HNY = 21; p.NX = -50; p.NR = 34; p.FX = -4; p.NW = 230; p.NO = 1; p.NP = 240; p.NS = 164; p.FW = 262; p.FO = 1; p.FP = 280; p.FS = 210; p.WingFront = false; p.Wild = .5; p.HA = 220; });
    // 30 frames. The smash is frame 9 (30%). After that he does not get up.
    static IEnumerable<CrowPose> Encore()
    {
        for (int i = 0; i < 4; i++) { int k = i; double t = i / 4.0; yield return Over.With(p => { p.OffY = -18 - Sin(t) * 2; p.NW += Cos(t) * 12; p.NP += Cos(t - .15) * 22; p.FW -= Cos(t) * 12; p.FP -= Cos(t - .15) * 22; p.HeadRot = 14; p.Sway = Sin(t) * 10; }); }
        for (int i = 0; i < 3; i++) { int k = i; yield return Fxd(Over.With(p => { p.OffY = -17 + k; p.OffX = 6; p.Lean = -14 - k * 4; p.HX = 14 - k * 3; p.HY = -19; p.HeadRot = -6 - k * 10; p.Jaw = k + 1; p.HNX = -2 - k * 3; p.HNY = -22; p.Sw = 192 - k * 6; p.NW = 214 + k * 5; p.NP = 224 + k * 8; p.NS = 130; p.FW = -36 - k * 4; p.FP = -46 - k * 8; p.FS = 50; p.NX = -10 + k * 2; p.NY = -10; p.FX = 12; p.FY = -16; p.Wild = .2 + k * .15; }), (g, r) => { if (k == 2) g.Glint(r.Tip + new Pt(3, 0), 6, Bone, Straw); }); }
        yield return Fxd(Over.With(p => { p.OffY = -14; p.HipX = -14; p.Lean = 20; p.Hunch = 14; p.HX = 24; p.HY = -8; p.HeadRot = 10; p.Jaw = 3; p.HNX = 20; p.HNY = -9; p.EN = 1; p.Sw = -64; p.NW = 236; p.NP = 252; p.NS = 200; p.FW = -70; p.FP = -90; p.FS = -20; p.Wild = .6; p.HA = 230; p.Eye = CrowEye.Shut; }), (g, r) => Slash(g, new(92, 84), 84, 74, 0, -165, -62, 17, 3, true));
        yield return Fxd(Smash.With(p => { p.OffY = -7; p.HipY = -26; p.Lean = 34; p.HNX = 25; p.HNY = 4; p.Sw = -16; p.HY = -4; p.NY = -4; }), (g, r) => { Slash(g, new(88, 92), 92, 78, 0, -150, -14, 21, 4); });
        for (int i = 0; i < 4; i++)
        {
            int k = i; yield return Fxd(Smash.With(p => { p.HipY += k == 0 ? 0 : 1; p.OffX = k is 1 or 2 ? 1 : 0; p.NP -= k * 16; p.NS -= k * 6; p.FP -= k * 24; p.FW -= k * 16; p.NW -= k * 8; p.HY += k * 2; p.HeadRot += k * 5; p.Jaw = 3 - k; p.HA = 220 - k * 30; p.Wild = .5 - k * .12; }),
                (g, r) => { double x = 150; if (k < 3) { for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 6; j++) Line(g, new(x + s * (3 + k * 5 + j * 2), 149), new(Math.Min(187, x + s * (10 + k * 7 + j * 8)), 149 - (6 - j) * (15 - k * 4)), j % 2 == 0 ? Bone : Rust, true, k * 50, j); Sparks(g, new(x, 146), 30 - k * 7, 60 + k * 14, k + 3, 185, 355); } Dust(g, 130, 56, 18, k, 14); if (k == 0) { Slash(g, new(86, 100), 96, 62, 0, -120, 26, 18, 6); Slip(g, 7, 4); } Ring(g, new(x, Floor - 4), 14 + k * 16, 4, k, Bone, Rust, true, .5, 40 + k * 40); Feathers(g, r.Chest, 7, 46 + k * 7, k, 31); });
        }
        var done = Smash.With(p => { p.HipY = -18; p.HipX = -28; p.Lean = 44; p.Hunch = 32; p.HX = 19; p.HY = 15; p.HeadRot = 46; p.Jaw = 0; p.Wild = 0; p.HA = 90; p.NW = 160; p.NO = .6; p.NP = 148; p.NS = 122; p.FW = 70; p.FO = .2; p.FP = 84; p.FS = 96; });
        yield return Mix(Smash, done, .7).With(p => { p.Jaw = 0; p.Sway = 20; });
        for (int i = 0; i < 16; i++) { int k = i; double t = i / 8.0, b = Sin(t), l = Sin(t - .15); yield return Fxd(done.With(p => { p.HipY -= b * 1.1; p.Lean -= b * 2; p.HY += l * 1.6; p.HeadRot += l * 4; p.Sway = l * 8 * (k < 4 ? 1.6 : 1); p.NP += l * 3; p.Jaw = b > .3 ? 1 : 0; }), (g, r) => { if (k < 3) Feathers(g, new(96, 118), 5, 60, 4 + k * 2, 31); if (k % 8 is 4 or 5) Breath(g, r.Beak, k % 8 - 3); if (k is 2 or 7 or 11) Sparks(g, r.Tip + new Pt(-14, -3), 4, 7, k); }); }
    }

    /// <summary>Solved points of every attack pose, in units from the feet, for tuning hit boxes.</summary>
    public static IEnumerable<string> Points()
    {
        static string U(Pt p) => FormattableString.Invariant($"({(p.X - CrowRig.CX) / 32:0.00}, {(CrowRig.Ground - p.Y) / 32:0.00})");
        foreach (var (name, poses) in new[] { ("attack_rust_cut", RustCut()), ("attack_feedback", Feedback()), ("attack_broken_chord", ChordInTime()), ("attack_carrion_drop", Drop()), ("attack_bleeding_chorus", Chorus()), ("attack_undertow", Undertow()), ("attack_falling_beam", Beam()), ("attack_murder", Murder()), ("attack_meltdown", Melt()), ("attack_last_encore", Encore()) })
        { int i = 0; foreach (var p in poses) { var r = CrowRig.Measure(p); yield return $"{name}[{i++}] blade tip {U(r.Tip)} butt {U(r.Butt)} near hand {U(r.HaN)} far hand {U(r.HaF)} beak {U(r.Beak)}"; } }
    }
}

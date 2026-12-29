using ForgeCore;
using static CharacterForge.HawkPose;
using static CharacterForge.HawkLook;
using static CharacterForge.HawkBase;
namespace CharacterForge;

/// <summary>
/// Ten attacks, ten telegraph silhouettes:
/// laser draw = low crouch, blade straight back; neon cross = crane stance; afterimage array = pointing, blade raised behind; prism spiral = closed bud;
/// divebomb = crouch with wings straight up; neon grid = hanging in the air behind the keytar; strafe = sprinter's start; arpeggio = rocker leaning back;
/// thunder chord = blade to the sky, wings down; final transmission = blade levelled like a cannon under raised wings.
/// </summary>
public static partial class HawkClips
{
    static IEnumerable<Clip> Attacks()
    {
        yield return Make("telegraph_laser_draw", 12, false, TeleLaser()); yield return Make("attack_laser_draw", 24, false, Laser_());
        yield return Make("telegraph_neon_cross", 12, false, TeleCross()); yield return Make("attack_neon_cross", 20, false, Cross());
        yield return Make("telegraph_afterimage_array", 9, false, TeleArray()); yield return Make("attack_afterimage_array", 9, false, Array_());
        yield return Make("telegraph_prism_spiral", 12, false, TelePrism()); yield return Make("attack_prism_spiral", 12, false, Prism());
        yield return Make("telegraph_neon_divebomb", 13, false, TeleDive()); yield return Make("attack_neon_divebomb", 14, false, Dive());
        yield return Make("telegraph_neon_grid", 8, false, TeleGrid()); yield return Make("attack_neon_grid", 12, true, Grid());
        yield return Make("telegraph_skyline_strafe", 13, false, TeleStrafe()); yield return Make("attack_skyline_strafe", 10, false, Strafe());
        yield return Make("telegraph_arpeggio", 13, false, TeleArp()); yield return Make("attack_arpeggio", 10, false, Arp());
        yield return Make("telegraph_thunder_chord", 9, false, TeleThunder()); yield return Make("attack_thunder_chord", 10, false, Thunder());
        yield return Make("telegraph_final_transmission", 6, false, TeleFinal()); yield return Make("attack_final_transmission", 8, false, Final());
    }

    // ---- laser draw --------------------------------------------------------
    static readonly Rgba EchoFill = Rgba.Hex("33208A");
    static readonly HawkPose Iai = Stand.With(p => { p.HipX = -12; p.HipY = -25; p.Lean = 40; p.HX = 19; p.HY = -52; p.HeadRot = 0; p.NX = -34; p.NR = 10; p.FX = 13; p.HNX = 6; p.HNY = 22; p.Sw = 178; p.SwordFront = true; p.HFX = -8; p.HFY = 22; p.NW = 193; p.NF = -16; p.NL = .92; p.FW = 200; p.FF = -12; p.FL = .8; p.Crest = -10; });
    static readonly HawkPose Cut = Stand.With(p => { p.HipX = -14; p.HipY = -27; p.Lean = 34; p.HX = 12; p.HY = -56; p.NX = -40; p.NR = 16; p.FX = 12; p.HNX = 27; p.HNY = 6; p.Sw = -4; p.SwordFront = true; p.HFX = -16; p.HFY = 16; p.FarOpen = true; p.NW = 196; p.NF = -40; p.FW = 214; p.FF = -30; p.FL = .85; p.Drag = 7; p.Glow = 1; });
    static IEnumerable<HawkPose> TeleLaser()
    {
        yield return Mix(Stand, Iai, .35).With(p => { p.Sw = 95; p.HeadRot = 0; }); yield return Mix(Stand, Iai, .8).With(p => p.Sw = 160);
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Iai.With(p => { p.HipY += k == 0 ? 2 : 0; p.HipX -= k * .5; p.HX = 19; p.Glow = k > 1 ? 1 : .5; p.Sw = 178 + (k % 2) * (k > 3 ? 2 : 0); }), (g, r) => { if (k > 0) { double e = Math.Min(1, k / 3.0); Neon(g, r.HaN + new Pt(-22, 5), r.HaN + new Pt(-22 - 42 * e, 6), White, Cyan); } if (k > 2) Warn(g, r.HaN + new Pt(4, -2), k > 4 ? 7 : 5); }); }
    }
    // 9 frames, 0.35 s: he is a line, then he is standing at the end of it with the blade already out.
    static IEnumerable<HawkPose> Laser_()
    {
        yield return Fxd(Iai.With(p => { p.HipX = 2; p.HX = 34; p.Lean = 62; p.Glow = 1; }), (g, r) => { Phased(g, Violet, Cyan); Neon(g, new(4, 100), new(150, 100), White, Cyan, true, 2); });
        yield return Fxd(Cut.With(p => { p.HipX = -12; p.HX = 16; p.Lean = 60; p.HNX = 18; }), (g, r) => { Phased(g, Violet, Cyan); Speed(g, 90, 76, 132, 9, 1, 60); Neon(g, new(3, r.Tip.Y - 1), new(188, r.Tip.Y - 1), White, Cyan, false, 2); });
        yield return Fxd(Cut.With(p => p.Drag = 12), (g, r) => { Smear(g, new(88, 98), 86, 24, -3, 176, -10, 13); Speed(g, 60, 84, 136, 6, 2, 44); });
        yield return Fxd(Cut.With(p => p.Drag = 10), (g, r) => { SmearOut(g, new(88, 98), 86, 24, -3, 110, -10, 9); Neon(g, new(3, 98), new(54, 98), Ice, Cyan, true); });
        yield return Fxd(Cut.With(p => p.Drag = 6), (g, r) => { g.Glint(r.Tip + new Pt(-2, 0), 6, White, Cyan); Line(g, new(3, 98), new(46, 98), Cyan, true); }); yield return Fxd(Cut.With(p => p.Drag = 2), (g, r) => { g.Glint(r.Tip + new Pt(-2, 0), 3, White, Cyan); for (int x = 4; x < 40; x += 4) Line(g, new(x, 98), new(x + 1, 98), Pink, true); });
        yield return Cut.With(p => { p.Glow = .5; p.Drag = 0; }); yield return Mix(Cut, Stand, .4); yield return Mix(Cut, Stand, .75);
    }

    // ---- neon cross: the crane ----------------------------------------------
    static readonly HawkPose Crane = Stand.With(p => { p.Slung = true; p.SwordFront = false; p.HipX = -4; p.HipY = -45; p.Lean = 0; p.HX = 7; p.HY = -81; p.NX = -4; p.FX = 13; p.FY = -23; p.FR = 34; p.HNX = -22; p.HNY = -17; p.EN = -1; p.HFX = 22; p.HFY = -17; p.EF = 1; p.NearOpen = p.FarOpen = true; p.NW = 112; p.NF = -14; p.FW = 98; p.FF = -10; });
    static IEnumerable<HawkPose> TeleCross()
    {
        yield return Mix(Stand, Crane, .3).With(p => { p.Slung = true; p.HNX = 8; p.HNY = 10; p.HFX = 4; p.HFY = 10; p.HipY = -36; p.FY = 0; }); yield return Mix(Stand, Crane, .75).With(p => { p.Slung = true; p.FarOpen = p.NearOpen = true; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Crane.With(p => { p.HipY += k % 2; p.HNY -= Math.Min(4, k); p.HFY -= Math.Min(4, k); p.Glow = k > 1 ? 1 : .5; p.CrestOpen = Math.Min(.7, k * .2); p.FY -= k % 2 * 1.5; p.Lit = k; }), (g, r) => { if (k > 1) { Warn(g, r.HaN + new Pt(-2, -8), k > 3 ? 6 : 4); Warn(g, r.HaF + new Pt(2, -8), k > 3 ? 6 : 4); } }); }
    }
    static void Claws(Fig g, Pt a, Pt b, double w, bool hot) { Pt d = b - a, n = new Pt(-d.Y, d.X) * (1 / d.Length); foreach (int i in new[] { -1, 1, 0 }) { Pt o = n * i * 9; g.Cut(a + o + d * (i == 0 ? 0 : .1), b + o - d * (i == 0 ? 0 : .1), i == 0 ? w : w * .65, hot ? White : Cyan, hot ? Cyan : i == 0 ? Pink : Violet, Violet); } }
    static IEnumerable<HawkPose> Cross()
    {
        var a = Crane.With(p => { p.HipX = -10; p.HipY = -36; p.Lean = 22; p.HX = 8; p.HY = -68; p.NX = -18; p.FX = 20; p.FY = 0; p.FR = 0; p.HNX = 25; p.HNY = 14; p.EN = 1; p.HFX = 18; p.HFY = -20; p.NW = 150; p.NF = -44; p.Glow = 1; p.Face = HawkFace.Cry; p.CrestOpen = .6; p.Drag = 7; });
        var b = a.With(p => { p.HipX = -6; p.Lean = 28; p.HX = 13; p.HNX = 14; p.HNY = 25; p.HFX = 14; p.HFY = 20; p.Drag = 9; p.NW = 165; p.FX = 25; }); var x = a.With(p => { p.HipX = -5; p.HipY = -35; p.Lean = 16; p.HX = 10; p.HNX = 28; p.HNY = 2; p.HFX = 25; p.HFY = -6; p.NW = 205; p.NF = -80; p.NL = .9; p.FW = -46; p.FF = 60; p.FL = .8; });
        Pt c0 = new(148, 98);
        yield return Fxd(a.With(p => { p.HNY = -10; p.HNX = 24; }), (g, r) => Claws(g, new(128, 58), new(166, 110), 4, true)); yield return Fxd(a.With(p => { }), (g, r) => Claws(g, new(126, 56), new(182, 132), 6, true));
        yield return Fxd(b.With(p => { p.HFY = -14; p.HFX = 24; }), (g, r) => { Claws(g, new(126, 56), new(182, 132), 3, false); Claws(g, new(180, 58), new(144, 110), 4, true); }); yield return Fxd(b.With(p => { }), (g, r) => { Claws(g, new(128, 58), new(180, 130), 2, false); Claws(g, new(182, 58), new(126, 134), 6, true); });
        yield return Fxd(x.With(p => { }), (g, r) => { Neon(g, new(126, 76), new(170, 120), White, Cyan, false, 3); Neon(g, new(170, 76), new(126, 120), White, Pink, false, 3); Bits(g, c0, 14, 36, 2); }); yield return Fxd(x.With(p => p.HipX = -7), (g, r) => { Neon(g, new(142, 76), new(182, 116), White, Cyan, false, 2); Neon(g, new(182, 76), new(142, 116), White, Pink, false, 2); Bits(g, c0, 10, 44, 4); });
        yield return Fxd(x.With(p => { p.Glow = .6; p.Face = HawkFace.Shut; p.NW = 190; }), (g, r) => Bits(g, new(160, 98), 8, 24, 6)); yield return Mix(x, Stand, .35).With(p => { p.Slung = true; p.SwordFront = false; p.Face = HawkFace.Shut; }); yield return Mix(x, Stand, .7).With(p => { p.Slung = true; p.SwordFront = false; p.Face = HawkFace.Shut; });
    }

    // ---- afterimage array -----------------------------------------------------
    static readonly HawkPose Aim = Stand.With(p => { p.HipX = -12; p.HipY = -34; p.Lean = -14; p.HX = -4; p.HY = -70; p.NX = -28; p.FX = 16; p.HNX = -14; p.HNY = -9; p.EN = -1; p.Sw = 244; p.SwordFront = false; p.HFX = 29; p.HFY = -3; p.FarOpen = true; p.NW = 128; p.NF = -14; p.Glow = .5; });
    static IEnumerable<HawkPose> TeleArray()
    {
        yield return Mix(Stand, Aim, .4).With(p => { p.Sw = 140; p.HNX = -8; p.HNY = 20; p.SwordFront = false; }); yield return Mix(Stand, Aim, .8).With(p => { p.Sw = 210; p.SwordFront = false; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Aim.With(p => { p.HipX -= 4; p.HX -= 4; p.Glow = k > 2 ? 1 : .5; p.HeadRot = k is 1 or 3 ? 8 : 0; }), (g, r) => { var e = Aim.With(p => { p.HasSword = false; p.HipX -= 4; p.HX -= 4; }); if (k > 0) Echo(g, e, 16, EchoFill, Cyan); if (k > 1) Echo(g, e, 32, EchoFill, Pink); if (k > 2) Echo(g, e, 46, EchoFill, Cyan, 2); if (k > 2) Warn(g, r.Tip + new Pt(-4, 4), k > 3 ? 7 : 5); }); }
    }
    // 15 frames in 1.6 s: three times gather, gone, cut, hold, relight.
    static IEnumerable<HawkPose> Array_()
    {
        var dash = Cut.With(p => { p.HipX = -4; p.HX = 26; p.Lean = 58; p.HNX = -12; p.HNY = 14; p.Sw = 184; p.SwordFront = false; });
        var ends = new[] { Cut.With(p => { p.HNX = 22; p.HNY = -16; p.Sw = -34; p.Lean = 20; p.HY = -62; }), Cut.With(p => { p.HNX = 24; p.HNY = 18; p.Sw = 26; }), Cut.With(p => { p.HNX = 28; p.HNY = 2; p.Sw = -8; p.Face = HawkFace.Cry; p.NW = 215; p.NF = -80; p.FW = 250; p.FF = -40; p.FL = .9; p.CrestOpen = .8; }) };
        for (int n = 0; n < 3; n++)
        {
            var end = ends[n]; int q = n;
            yield return Fxd(Iai.With(p => { p.HasSword = true; p.Glow = 1; p.HipY = -29; p.HY = -56; }), (g, r) => { if (q < 3) Echo(g, end.With(p => p.HasSword = false), 26, EchoFill, q == 1 ? Pink : Cyan); });
            yield return Fxd(dash.With(p => { }), (g, r) => { Phased(g, Violet, q == 1 ? Pink : Cyan); Speed(g, 96, 78, 138, 10, q, 62); Neon(g, new(4, 100), new(92, 100), White, Cyan, true); });
            yield return Fxd(end.With(p => p.Drag = 11), (g, r) => { if (q == 0) Smear(g, new(92, 96), 78, 62, 0, 64, -40, 13); else if (q == 1) Smear(g, new(92, 90), 78, 56, 0, -76, 36, 13); else Smear(g, new(90, 98), 88, 27, -5, 190, -14, 15); Speed(g, 58, 84, 136, 5, q, 40); });
            yield return Fxd(end.With(p => p.Drag = 6), (g, r) => { if (q == 0) SmearOut(g, new(92, 96), 78, 62, 0, 20, -40, 8); else if (q == 1) SmearOut(g, new(92, 90), 78, 56, 0, -30, 36, 8); else SmearOut(g, new(90, 98), 88, 27, -5, 110, -14, 10); });
            yield return q == 2 ? Mix(end, Stand, .35).With(p => p.Face = HawkFace.Shut) : end.With(p => { p.Drag = 1; p.Glow = .6; });
        }
    }

    // ---- prism spiral ------------------------------------------------------------
    static IEnumerable<HawkPose> TelePrism()
    {
        yield return Mix(Stand, Cocoon, .5).With(p => { p.HasSword = false; p.NW = 112; p.NF = -20; p.FW = 100; p.FF = -16; p.Wrapped = p.FarWingFront = p.WingFront = false; p.HeadRot = 0; }); yield return Cocoon.With(p => { p.HipY = -40; p.HeadRot = 0; p.HY = -72; p.NF = 52; p.FF = -52; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Cocoon.With(p => { p.HipY = -32 + k * .8; p.HY = -63 + k * .8; p.HeadRot = 14; p.NF = 50 - k * 2; p.FF = -48 + k * 2; p.NW = 50 + k * 2; p.FW = 128 - k * 2; p.Lit = 7 - k * 1.6; p.Glow = k > 1 ? 1 : .5; p.OffX = k > 2 ? (k % 2 * 2 - 1) : 0; }), (g, r) => { g.Smear(new(96, 146), 34 + k * 4, 5, 0, k * 70, k * 70 + 230, 3, White, k % 2 == 0 ? Cyan : Pink, Violet, true); if (k > 2) Warn(g, r.Head + new Pt(0, -26), k > 3 ? 7 : 5); }); }
    }
    /// <summary>A ribbon of light wound around him, in prism colors.</summary>
    static void Helix(Fig g, Pt c, int k, double rx)
    {
        Rgba[] col = { Cyan, Pink, Rgba.Hex("8A6CF0") }; for (int j = 0; j < 3; j++) { double a = k * 97 + j * 120; Pt o = c + new Pt(0, 28 - j * 26); g.Smear(o, rx - j * 8, 11, -8, a, a + 190, 4, White, col[(j + k) % 3], Violet, true); g.Smear(o, rx - j * 8, 11, -8, 10 + k * 23 % 30, 150, 3, White, col[(j + k) % 3], Violet); }
    }
    // The body whirls, the head does not: he spots like a dancer. 14 frames.
    static IEnumerable<HawkPose> Prism()
    {
        double[] up = { 0, -6, -14, -21, -26, -29, -30, -30, -28, -24, -14, 0, 0, 0 };
        for (int i = 0; i < 11; i++)
        {
            int k = i, s = i % 4; double o = up[i];
            yield return Fxd(Air.With(p =>
            {
                p.HasSword = false; p.OffY = o + 8; p.HX = 4; p.HipX = 0; p.Lean = 2; p.HipY = -50; p.HY = -84; p.NX = -3; p.FX = 3; p.NY = -5; p.FY = -8; p.NR = p.FR = 62; p.Lit = k * 2 % 8; p.Glow = 1; p.HNX = -8; p.HNY = 20; p.HFX = 8; p.HFY = 20; p.NearOpen = p.FarOpen = true; p.CrestOpen = .3; if (k > 2 && k < 8) p.Face = HawkFace.Cry;
                p.Flip = s is 2 or 3; p.HeadFlip = p.Flip; if (p.Flip) p.HX = -4; p.Drag = 5;
                if (s % 2 == 0) { p.NW = 188; p.NF = -62; p.FW = -8; p.FF = 62; p.NL = .96; p.FL = .94; } else { p.WingFront = true; p.NW = 28; p.NF = 56; p.NL = .7; p.FW = 206; p.FF = -56; p.FL = .7; }
            }), (g, r) => { Helix(g, new(96, Math.Min(112, r.Hip.Y - 2)), k, 74); Bits(g, r.Hip + new Pt(0, -14), 9, 60, k); });
        }
        var land = Wide.With(p => { p.HasSword = false; p.HipY = -30; p.HY = -64; p.Lean = 8; p.NX = -20; p.FX = 18; p.NW = 214; p.FW = -34; p.Face = HawkFace.Shut; p.NearOpen = true; });
        yield return Fxd(land, (g, r) => { g.Smear(new(96, 147), 72, 4, 0, 0, 350, 2, White, Cyan, Violet, true); Bits(g, new(96, 146), 12, 50, 3, true); }); yield return Mix(land, Stand, .4).With(p => { p.HasSword = false; p.NW = 170; p.NF = -56; p.FW = 30; p.FF = 50; p.CrestOpen = .3; }); yield return Mix(land, Stand, .8).With(p => { p.HasSword = true; p.FF = -20; p.FW = 105; p.Glow = .5; });
    }

    // ---- neon divebomb ------------------------------------------------------------
    static readonly HawkPose Coil = Stand.With(p => { p.HipX = -4; p.HipY = -21; p.Lean = 26; p.HX = 11; p.HY = -51; p.HeadRot = -34; p.NX = -14; p.FX = 13; p.SwordFront = false; p.HNX = -14; p.HNY = 16; p.Sw = 164; p.HFX = 14; p.HFY = 20; p.FarOpen = true; p.NW = 256; p.NF = -34; p.FW = 288; p.FF = 34; p.FL = .95; p.Glow = .6; });
    static IEnumerable<HawkPose> TeleDive()
    {
        yield return Mix(Stand, Coil, .5).With(p => { p.NW = 190; p.NF = -50; p.FW = -20; p.FF = 50; p.HeadRot = -10; p.SwordFront = false; p.Sw = 130; }); yield return Mix(Stand, Coil, .9).With(p => { p.NW = 232; p.NF = -46; p.FW = -50; p.FF = 46; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Coil.With(p => { p.HipY += Math.Min(3, k * .8); p.HY += Math.Min(3, k * .8); p.Glow = k > 1 ? 1 : .6; p.Lit = 7 - k * 1.5; p.Crest = k * 3; p.NW += k % 2 * 2; }), (g, r) => { if (k > 1) { Warn(g, r.Eye + new Pt(4, -3), k > 3 ? 7 : 5); Fall(g, r.Hip.X + 2, 146, 34, 7, k, 16); } }); }
    }
    // 20 frames over 1.5 s: up and out by frame 5, nothing but falling light until 14, a column at 14 and 15, impact at 16.
    static IEnumerable<HawkPose> Dive()
    {
        var up = Air.With(p => { p.SwordFront = false; p.HNX = -10; p.HNY = 22; p.Sw = 100; p.HipX = -4; p.HipY = -54; p.Lean = 0; p.HX = 4; p.HY = -92; p.HeadRot = -44; p.NW = 108; p.NF = -22; p.FW = 76; p.FF = 20; p.NX = -8; p.FX = 2; p.NY = -8; p.FY = -10; p.NR = p.FR = 72; p.Glow = 1; });
        yield return Fxd(up.With(p => { }), (g, r) => { Fall(g, 94, 150, 26, 9, 0, 30); g.Smear(new(94, 147), 60, 5, 0, 0, 350, 3, White, Cyan, Violet, true); });
        yield return Fxd(up.With(p => p.OffY = -22), (g, r) => { Fall(g, 94, 150, 22, 9, 1, 44); g.Smear(new(94, 147), 82, 5, 0, 0, 350, 2, Ice, Cyan, Violet, true); });
        PoseNone(out var none); yield return Fxd(up.With(p => p.OffY = -34), (g, r) => { Phased(g, Violet, Cyan); Neon(g, new(94, 3), new(94, 150), White, Cyan, true, 3); });
        yield return Fxd(none(), (g, r) => { g.C.Fill(Rgba.Clear); Neon(g, new(94, 3), new(94, 140), White, Cyan, false, 2); Neon(g, new(86, 3), new(86, 90), Cyan, Violet, false, 1); Neon(g, new(102, 3), new(102, 104), Pink, Violet, false, 1); });
        yield return Fxd(none(), (g, r) => { g.C.Fill(Rgba.Clear); Line(g, new(94, 3), new(94, 84), Cyan); Bits(g, new(94, 70), 8, 40, 2); });
        for (int i = 0; i < 9; i++) { int k = i; yield return Fxd(none(), (g, r) => { g.C.Fill(Rgba.Clear); for (int j = 0; j < 4; j++) Put(g, 78 + (j * 13 + k * 3) % 34, 20 + (j * 31 + k * 13) % 110, j % 2 == 0 ? Cyan : Pink); }); }
        var stoop = up.With(p => { p.HeadRot = 28; p.HX = 8; p.HY = -86; p.NW = 262; p.NF = -20; p.NL = .9; p.FW = 280; p.FF = 18; p.FL = .85; p.NR = 26; p.FR = 14; p.NX = -4; p.FX = 10; p.NY = -4; p.FY = -4; p.HNX = -14; p.HNY = 6; p.Sw = 262; p.Drag = 0; p.HipY = -42; p.HY = -72; p.Lean = 10; });
        yield return Fxd(stoop.With(p => p.OffY = -8), (g, r) => { Fall(g, 97, 96, 40, 13, 2, 60); Neon(g, new(97, 3), new(97, 60), White, Cyan, true, 3); }); yield return Fxd(stoop.With(p => p.HipY = -40), (g, r) => { Fall(g, 97, 120, 34, 13, 5, 80); Neon(g, new(97, 3), new(97, 70), White, Cyan, true, 5); Neon(g, new(66, 150), new(130, 150), White, Cyan); });
        var slam = Stand.With(p => { p.HipX = -6; p.HipY = -20; p.Lean = 34; p.HX = 16; p.HY = -47; p.HeadRot = 0; p.NX = -28; p.NR = 14; p.FX = 14; p.HNX = -22; p.HNY = -8; p.EN = -1; p.Sw = 214; p.SwordFront = false; p.HFX = 8; p.HFY = 27; p.FarOpen = true; p.NW = 238; p.NF = -84; p.FW = -50; p.FF = 70; p.Glow = 1; p.Face = HawkFace.Cry; p.CrestOpen = 1; });
        yield return Fxd(slam.With(p => { }), (g, r) => { for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 4; j++) Neon(g, new(96 + s * (18 + j * 6), 150), new(96 + s * (44 + j * 14), 150 - (4 - j) * 17), White, j % 2 == 0 ? Cyan : Pink, true, 2); Neon(g, new(5, 150), new(186, 150), White, Cyan, false, 2); Bits(g, new(96, 140), 18, 70, 1, true); });
        yield return Fxd(slam.With(p => p.HipY = -19), (g, r) => { Poly(g, new(96, 150), 70, 8, 0, Ice, Cyan); Poly(g, new(96, 150), 46, 8, 22, Pink, Violet); Neon(g, new(5, 151), new(186, 151), Ice, Cyan, false, 1); Bits(g, new(96, 130), 16, 82, 3, true); });
        yield return Fxd(slam.With(p => { p.HipY = -20; p.NW = 216; p.FW = -30; p.Face = HawkFace.Shut; p.CrestOpen = .5; }), (g, r) => { Line(g, new(8, 151), new(60, 151), Cyan, true); Line(g, new(132, 151), new(184, 151), Cyan, true); Bits(g, new(96, 116), 8, 86, 5, true); }); yield return Mix(slam, Stand, .4).With(p => { p.Face = HawkFace.Shut; p.SwordFront = false; p.Sw = 160; p.NW = 180; p.FW = 10; p.CrestOpen = .2; });
    }
    /// <summary>He is off the screen: a small neutral pose that its frame then wipes.</summary>
    static void PoseNone(out Func<HawkPose> f) => f = () => Stand.With(_ => { });

    // ---- playing the keytar -----------------------------------------------------------
    static HawkPose Play(HawkPose q, double neck, double strum, double reach = 9) => q.With(p => { p.TwoHands = p.SwordFront = true; p.EN = 1; p.EF = -1; p.HNX = reach; p.HNY = 19; p.Sw = 180 + neck; p.Slide = Keys; p.FarSlide = -25; p.Strum = strum; });
    static void Note(Fig g, Pt p, Rgba c) { for (int y = 0; y < 7; y++) Put(g, (int)p.X + 2, (int)p.Y - y, c); Put(g, (int)p.X + 3, (int)p.Y - 6, c); Put(g, (int)p.X + 4, (int)p.Y - 5, c); for (int y = 0; y < 3; y++) for (int x = -1; x < 2; x++) Put(g, (int)p.X + x, (int)p.Y + y - 1, White); }
    static readonly HawkPose Levitate = Air.With(p => { p.HipX = -8; p.HX = 6; p.Lean = 4; p.NX = -16; p.FX = 4; p.NY = -12; p.FY = -20; p.NW = 192; p.NF = -72; p.FW = -12; p.FF = 72; p.HipY = -54; p.HY = -89; });
    static IEnumerable<HawkPose> TeleGrid()
    {
        yield return Mix(Stand, Coil, .4).With(p => { p.HeadRot = 0; p.SwordFront = false; p.Sw = 130; p.NW = 210; p.NF = -60; p.FW = -30; p.FF = 60; }); yield return Fxd(Mix(Air, Levitate, .5).With(p => { p.NW = 166; p.FW = 14; p.HNX = 8; p.HNY = 16; p.Sw = 100; }), (g, r) => Fall(g, 94, 148, 24, 6, 1, 20));
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Beat(Play(Levitate, -30, k % 3 * 4 - 4), k / 6.0, .5).With(p => { p.Lit = k * 1.5; p.Glow = k > 1 ? 1 : .5; }), (g, r) => { if (k > 1) { Warn(g, r.Stock, k > 3 ? 7 : 5); for (int j = 0; j < 3; j++) Line(g, new(40, 142 + j * 3), new(150, 142 + j * 3), j == 1 ? Cyan : Violet, true); } }); }
    }
    // 12 frame loop: one slow wing beat over three bars of keys. Head locked.
    static IEnumerable<HawkPose> Grid()
    {
        int[] run = { 0, 3, 6, 9, 6, 3, -2, 2, 6, 9, 4, 0 };
        for (int i = 0; i < 12; i++) { int k = i; double t = i / 12.0; yield return Fxd(Beat(Play(Levitate, -30 + Sin(t) * 5, run[k] - 4), t, .8).With(p => { p.Lit = k * 8 / 12.0; p.Glow = k % 3 == 0 ? 1 : .6; p.HeadRot = k is 6 or 7 or 8 ? 10 : 0; p.Crest = Sin(t * 2) * 4; }), (g, r) => { if (k % 3 == 0) g.Glint(r.Stock, 5, White, Cyan); if (k % 3 == 1) Bits(g, r.Stock, 6, 10, k); Note(g, r.Stock + new Pt(4 + k % 6 * 3, -6 - k % 6 * 5), k < 6 ? Cyan : Pink); }); }
    }

    // ---- skyline strafe --------------------------------------------------------------------
    static readonly HawkPose Blocks = Stand.With(p => { p.HipX = -14; p.HipY = -36; p.Lean = 66; p.HX = 26; p.HY = -46; p.HeadRot = 0; p.NX = -46; p.NR = 26; p.FX = -4; p.HNX = -16; p.HNY = 8; p.EN = -1; p.Sw = 196; p.SwordFront = false; p.HFX = 8; p.HFY = 27; p.FarOpen = true; p.NW = 232; p.NF = -34; p.FW = 252; p.FF = -30; p.FL = .9; p.Crest = -8; });
    static readonly HawkPose Fly = Stand.With(p => { p.HipX = -20; p.HipY = -50; p.Lean = 80; p.HX = 26; p.HY = -54; p.HeadRot = 0; p.NX = -58; p.NY = -34; p.NR = 78; p.FX = -52; p.FY = -42; p.FR = 78; p.HNX = 22; p.HNY = 20; p.EN = -1; p.Sw = 0; p.SwordFront = true; p.Slide = 8; p.HFX = -26; p.HFY = 8; p.NW = 206; p.NF = -46; p.FW = 222; p.FF = -40; p.FL = .95; p.Drag = 0; p.Crest = -14; p.Glow = 1; });
    static IEnumerable<HawkPose> TeleStrafe()
    {
        yield return Mix(Stand, Blocks, .4).With(p => { p.HipY = -32; p.SwordFront = false; p.Sw = 120; p.HNX = -6; p.HNY = 22; }); yield return Mix(Stand, Blocks, .8).With(p => { p.SwordFront = false; p.Sw = 170; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Blocks.With(p => { p.HipX -= k * .8; p.HipY -= k * .6; p.NW += k * 3; p.FW += k * 2; p.Lit = 7 - k * 1.4; p.Glow = k > 1 ? 1 : .5; p.HeadRot = k == 2 ? 10 : 0; }), (g, r) => { if (k > 1) { Warn(g, r.Beak + new Pt(3, 0), k > 3 ? 7 : 5); Speed(g, 44, 118, 146, 3, k, 18); } }); }
    }
    // 24 frames over 2.4 s. Off, three passes of wing beat and glide with a roll of the blade, then a skidding landing.
    static IEnumerable<HawkPose> Strafe()
    {
        yield return Fxd(Mix(Blocks, Fly, .5).With(p => { p.NW = 200; p.NF = -70; p.FW = 180; p.FF = -50; p.Glow = 1; p.Sw = 200; }), (g, r) => { Speed(g, 60, 90, 146, 7, 0, 40); Bits(g, new(56, 146), 9, 26, 2, true); });
        for (int i = 0; i < 19; i++)
        {
            int k = i, n = i % 6; double[] w = { 206, 192, 172, 160, 178, 196 }, f = { -44, -56, -60, -48, -30, -34 };
            yield return Fxd(Fly.With(p => { p.NW = w[n]; p.NF = f[n]; p.FW = w[(n + 5) % 6] + 16; p.FF = f[(n + 5) % 6]; p.HipY = -50 - (n is 2 or 3 ? 2.5 : 0); p.Lean = 80 + (n is 2 or 3 ? 3 : 0); p.NR = 78 + Sin(n / 6.0) * 6; p.FR = 78 - Sin(n / 6.0) * 6; p.Lit = k * 2 % 9; p.Sw = 2 + Sin(n / 6.0) * 2; }), (g, r) => { Speed(g, 62, 78, 128, 8, k, 48); Neon(g, new(3, r.Tip.Y - 2), new(24 + k * 7 % 18, r.Tip.Y - 2), Ice, Cyan, true); if (n == 3) g.Glint(r.Tip + new Pt(-2, -1), 5, White, Cyan); });
        }
        var skid = Stand.With(p => { p.HipX = -14; p.HipY = -29; p.Lean = -14; p.HX = -4; p.HY = -65; p.NX = -16; p.FX = 20; p.FR = -14; p.NW = 220; p.NF = -90; p.FW = -30; p.FF = 80; p.FL = .9; p.Drag = -6; p.HNX = -11; p.HNY = 19; p.Sw = 142; p.SwordFront = false; p.Glow = .7; });
        yield return Fxd(skid.With(p => { }), (g, r) => { Speed(g, 76, 140, 150, 4, 2, 50); Bits(g, new(120, 148), 10, 24, 3, true); }); yield return Fxd(skid.With(p => { p.NW = 200; p.NL = .9; p.FW = -10; p.Lean = -6; }), (g, r) => Bits(g, new(124, 148), 6, 30, 5, true)); yield return Mix(skid, Stand, .5).With(p => { p.SwordFront = false; p.Sw = 100; p.NW = 165; p.NF = -50; p.FW = 40; p.FF = 40; }); yield return Mix(skid, Stand, .85);
    }

    // ---- arpeggio ------------------------------------------------------------------------------
    static readonly HawkPose Rocker = Stand.With(p => { p.HipX = -4; p.HipY = -31; p.Lean = -20; p.HX = -14; p.HY = -66; p.HeadRot = -10; p.NX = -24; p.FX = 22; p.FR = -6; p.NW = 122; p.NF = -20; p.NL = .9; p.FW = 104; p.FF = -16; });
    static IEnumerable<HawkPose> TeleArp()
    {
        yield return Play(Mix(Stand, Rocker, .4), 10, 0); yield return Play(Mix(Stand, Rocker, .8), -20, 4).With(p => p.HeadRot = 14);
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Play(Rocker, -30 - k, k % 2 * 8 - 4, 17).With(p => { p.HeadRot = k % 2 == 0 ? 4 : -12; p.HipY += k % 2 * 1.5; p.Lit = k; p.Glow = k > 1 ? 1 : .5; p.CrestOpen = k % 2 * .3; }), (g, r) => { if (k > 1) Warn(g, r.Stock, k > 3 ? 7 : 5); }); }
    }
    // 12 frames, 1.2 s: six notes climbing, six falling. The neck of the keytar points along the staircase; a shot leaves on every even frame.
    static IEnumerable<HawkPose> Arp()
    {
        double[] neck = { 6, 0, -10, -18, -28, -36, -42, -34, -26, -16, -8, 0 };
        for (int i = 0; i < 12; i++) { int k = i; bool shot = i % 2 == 0; yield return Fxd(Play(Rocker, neck[k], (k < 6 ? k : 11 - k) * 2.6 - 6, 16).With(p => { p.HipX += shot ? -2 : 0; p.HeadRot = shot ? 6 : -10; p.HipY += shot ? 2 : 0; p.Lit = k < 6 ? k * 1.4 : (11 - k) * 1.4; p.Glow = shot ? 1 : .6; p.CrestOpen = shot ? .4 : .1; p.Face = k is 6 or 7 ? HawkFace.Cry : HawkFace.Shut; p.Lean = -20 - (k is > 3 and < 8 ? 4 : 0); }), (g, r) => { Pt u = Geo.Dir(r.StockDir, 1); if (shot) { g.Glint(r.Stock + u * 5, 7, White, Cyan); Neon(g, r.Stock + u * 4, r.Stock + u * 17, White, Cyan, false, 2); } else { Bits(g, r.Stock + u * 10, 7, 11, k); Note(g, r.Stock + u * 14, k < 6 ? Cyan : Pink); } }); }
    }

    // ---- thunder chord ----------------------------------------------------------------------------
    static readonly HawkPose Rod = Stand.With(p => { p.HipX = -2; p.HipY = -31; p.Lean = 0; p.HX = 10; p.HY = -64; p.HeadRot = -14; p.NX = -20; p.FX = 18; p.HNX = -1; p.HNY = -20; p.EN = 1; p.Sw = 270; p.SwordFront = false; p.HFX = 10; p.HFY = 17; p.EF = 1; p.NW = 150; p.NF = -36; p.FW = 30; p.FF = 36; p.FL = .95; p.Glow = .5; });
    static void Zap(Fig g, Pt a, Pt b, int seed, bool behind = false, int w = 1) { Pt p = a; int n = Math.Max(2, (int)((b - a).Length / 11)); Pt u = (b - a) * (1 / (b - a).Length), m = new(-u.Y, u.X); for (int i = 1; i <= n; i++) { Pt q = i == n ? b : Geo.Mix(a, b, (double)i / n) + m * (((i * 31 + seed * 17) % 11 - 5) * 1.1); Neon(g, p, q, White, i % 3 == 2 ? Pink : Cyan, behind, w); p = q; } }
    static IEnumerable<HawkPose> TeleThunder()
    {
        yield return Mix(Stand, Rod, .4).With(p => { p.Sw = -10; p.HNX = 20; p.HNY = 6; }); yield return Mix(Stand, Rod, .8).With(p => { p.Sw = -70; p.HNX = 10; p.HNY = -16; p.SwordFront = false; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Rod.With(p => { p.Glow = k > 0 ? 1 : .5; p.Lit = 7 - k * 1.4; p.CrestOpen = Math.Min(1, k * .25); p.HipY += k % 2; }), (g, r) => { if (k > 0) for (int j = 0; j < 2 + k / 2; j++) Zap(g, r.Tip + new Pt(-2, 6), r.Tip + new Pt((j * 2 - 1.5) * (13 + k * 3), 14 + (j * 17 + k * 11) % 26), k * 3 + j, true, 0); if (k > 1) Warn(g, r.Tip + new Pt(-3, 2), k > 3 ? 8 : 5); }); }
    }
    // 14 frames, 1.4 s: struck at frame 1, raised again, struck at frame 8.
    static IEnumerable<HawkPose> Thunder()
    {
        var hit = Stand.With(p => { p.HipX = -14; p.HipY = -24; p.Lean = 26; p.HX = 4; p.HY = -52; p.HeadRot = 0; p.NX = -28; p.NR = 10; p.FX = 10; p.HNX = 29; p.HNY = 1; p.EN = 1; p.Sw = 90; p.Slide = 8; p.SwordFront = false; p.HFX = -14; p.HFY = 14; p.FarOpen = true; p.NW = 226; p.NF = -76; p.FW = 258; p.FF = -40; p.FL = .9; p.Glow = 1; p.Face = HawkFace.Cry; p.CrestOpen = 1; });
        IEnumerable<HawkPose> Strike(int s)
        {
            yield return Fxd(Mix(Rod, hit, .5).With(p => { p.Sw = 340; p.HNX = 26; p.HNY = -12; p.SwordFront = true; p.HipY = -34; }), (g, r) => Smear(g, r.ShN + new Pt(10, -4), 72, 62, 0, -100, -14, 13));
            yield return Fxd(hit.With(p => { }), (g, r) => { double x = r.HaN.X; Zap(g, new(x + 6, 4), r.HaN + new Pt(2, -10), s, true, 2); Neon(g, new(20, 150), new(180, 150), White, Cyan, true, 2); Zap(g, new(x, 146), new(x + 58, 128), s + 1); Zap(g, new(x - 14, 146), new(18, 124), s + 2, true); Bits(g, new(x, 140), 14, 40, s, true); });
            yield return Fxd(hit.With(p => p.HipY = -22.5), (g, r) => { double x = r.HaN.X; Neon(g, new(8, 151), new(184, 151), Ice, Cyan, true); Zap(g, new(x, 148), new(x + 62, 142), s + 3); Zap(g, new(x - 14, 148), new(14, 140), s + 4, true); Bits(g, new(x, 130), 10, 46, s + 1, true); });
            yield return Fxd(hit.With(p => { p.Face = HawkFace.Shut; p.NW = 210; p.CrestOpen = .5; }), (g, r) => { Zap(g, new(r.HaN.X, 148), new(r.HaN.X + 34, 146), s + 5, false, 0); Bits(g, new(r.HaN.X, 120), 6, 44, s + 2, true); });
        }
        foreach (var p in Strike(2)) yield return p;
        yield return Mix(hit, Rod, .4).With(p => { p.Sw = 40; p.HNX = 24; p.HNY = 4; p.Slide = 0; p.SwordFront = true; p.Face = HawkFace.Shut; }); yield return Fxd(Rod.With(p => p.Glow = 1), (g, r) => { Zap(g, r.Tip + new Pt(-2, 6), r.Tip + new Pt(24, 30), 4, true, 0); g.Glint(r.Tip + new Pt(-3, 2), 5, White, Cyan); }); yield return Fxd(Rod.With(p => { p.Glow = 1; p.HipY = -33; p.CrestOpen = 1; }), (g, r) => { Zap(g, r.Tip + new Pt(-2, 6), r.Tip + new Pt(-26, 26), 7, true, 0); g.Glint(r.Tip + new Pt(-3, 2), 7, White, Cyan); });
        foreach (var p in Strike(9)) yield return p;
        yield return hit.With(p => { p.Face = HawkFace.Shut; p.CrestOpen = .2; p.NW = 190; p.Glow = .6; }); yield return Mix(hit, Stand, .5).With(p => { p.Face = HawkFace.Shut; p.CrestOpen = 0; p.FW = 130; }); yield return Mix(hit, Stand, .8).With(p => { p.Face = HawkFace.Shut; p.CrestOpen = 0; p.FW = 118; });
    }

    // ---- final transmission ----------------------------------------------------------------------------
    static readonly HawkPose Cannon = Air.With(p => { p.HipX = -28; p.HipY = -32; p.Lean = 22; p.HX = -5; p.HY = -63; p.NX = -56; p.NY = -8; p.NR = 74; p.FX = -36; p.FY = -4; p.FR = 58; p.TwoHands = p.SwordFront = true; p.HNX = 20; p.HNY = 15; p.EN = 1; p.EF = 1; p.Sw = 0; p.Slide = 0; p.FarSlide = 14; p.NW = 246; p.NF = -56; p.NL = .84; p.FW = 292; p.FF = 50; p.FL = .82; });
    static void Orb(Fig g, Pt c, double r, int k)
    {
        for (int y = (int)-r - 1; y <= r + 1; y++) for (int x = (int)-r - 1; x <= r + 1; x++) { double d = Math.Sqrt(x * x + y * y) / r; if (d <= 1) Put(g, (int)c.X + x, (int)c.Y + y, d < .55 ? White : d < .8 ? Ice : (x + y + k) % 5 == 0 ? Pink : Cyan); }
    }
    static IEnumerable<HawkPose> TeleFinal()
    {
        yield return Mix(Stand, Air, .6).With(p => { p.HipX = -16; p.HX = 4; p.NW = 180; p.NF = -70; p.FW = 0; p.FF = 60; p.Sw = 20; }); yield return Mix(Air, Cannon, .7).With(p => { p.TwoHands = p.SwordFront = true; p.HNX = 18; p.HNY = 16; p.Sw = 8; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Beat(Cannon, k / 6.0, .3).With(p => { p.Glow = 1; p.Lit = 7 - k * 1.5; p.CrestOpen = k * .12; p.HipX -= k * .4; }), (g, r) => { Pt c = r.Tip + new Pt(4, -2); for (int j = 0; j < 9; j++) { Pt u = Geo.Dir(j * 40 + k * 23); double d = 24 - (k * 5 + j * 4) % 15; Line(g, c + u * d, c + u * (d - 6), j % 2 == 0 ? Cyan : Pink, true); } Orb(g, c, 2.5 + k * 1.3, k); if (k > 2) Warn(g, c, k > 3 ? 14 : 11); }); }
    }
    // 14 frames, 1.8 s: the beam itself is the hawk_beam strip; here is the muzzle, the recoil and the wings holding him against it.
    static IEnumerable<HawkPose> Final()
    {
        for (int i = 0; i < 11; i++)
        {
            int k = i; yield return Fxd(Cannon.With(p => { p.HipX -= k == 0 ? 0 : 3; p.HX = k % 2 == 0 ? -7 : -6; p.HipY += k % 2; p.Lean = 14; p.NW = 218 + (k % 3) * 5; p.NF = -66 + k % 2 * 6; p.FW = 268 - k % 3 * 5; p.FF = -36; p.Glow = 1; p.Lit = k * 3 % 8; p.CrestOpen = .2; p.Crest = -16 + k % 2 * 8; p.Drag = 8 + k % 2 * 3; p.Face = HawkFace.Cry; }),
                (g, r) => { Pt c = r.Tip + new Pt(1, -2); double grow = k == 0 ? .6 : 1; for (int x = (int)c.X; x < W - 2; x++) { double h = (5 + (x - c.X) * .75 + Math.Sin(x * .5 + k * 2) * 1.2) * grow; for (int y = (int)-h; y <= h; y++) { double d = Math.Abs(y) / h; Put(g, x, (int)c.Y + y, d < .5 ? White : d < .7 ? Ice : d < .88 ? Cyan : Pink); } } Orb(g, c, 9 - k % 2, k); Speed(g, 50, 70, 130, 5, k, 26); });
        }
        yield return Fxd(Cannon.With(p => { p.Glow = .7; p.NW = 214; p.NF = -70; p.FW = -30; p.FF = 64; }), (g, r) => { Pt c = r.Tip + new Pt(2, -2); Orb(g, c, 4, 0); Bits(g, c, 10, 18, 2); }); yield return Cannon.With(p => { p.Glow = .4; p.Sw = 24; p.NW = 196; p.NF = -80; p.FW = -14; p.FF = 72; p.HeadRot = 12; }); yield return Mix(Cannon, Air, .7).With(p => { p.Glow = .4; p.TwoHands = false; });
    }
}

public static partial class HawkClips
{
    /// <summary>Where shots leave from, in game units from the feet, facing right. Written next to the previews for whoever wires the attacks.</summary>
    public static IEnumerable<string> Points()
    {
        static string U(Pt p) => FormattableString.Invariant($"({(p.X - HawkRig.CX) / 32:0.00}, {(HawkRig.Ground - p.Y) / 32:0.00})");
        foreach (var (name, poses) in new[] { ("attack_arpeggio", Arp()), ("telegraph_neon_grid", TeleGrid()), ("attack_neon_grid", Grid()), ("telegraph_thunder_chord", TeleThunder()), ("attack_thunder_chord", Thunder()), ("telegraph_final_transmission", TeleFinal()), ("attack_final_transmission", Final()), ("attack_neon_cross", Cross()), ("attack_skyline_strafe", Strafe()), ("attack_laser_draw", Laser_()), ("attack_afterimage_array", Array_()) })
        { int i = 0; foreach (var p in poses) { var r = HawkRig.Measure(p); yield return $"{name}[{i++}] neck end {U(r.Stock)} blade tip {U(r.Tip)} near hand {U(r.HaN)} far hand {U(r.HaF)}"; } }
    }
}

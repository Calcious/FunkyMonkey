using ForgeCore;
using static CharacterForge.PopPose;
using static CharacterForge.FlamingoLook;
using static CharacterForge.PopBase;
namespace CharacterForge;

/// <summary>Her attacks. The game moves her; the clips only pose her. The last frame of every telegraph is held, so it is a picture of its own.</summary>
public static partial class FlamingoClips
{
    static IEnumerable<Clip> Attacks()
    {
        yield return Make("telegraph_spotlight_step", 20, false, Warn(9, StepTell, 4)); yield return Make("attack_spotlight_step", 25, false, SpotlightStep());
        yield return Make("telegraph_flash_dance", 20, false, Warn(9, DanceTell, 4)); yield return Make("attack_flash_dance", 20, false, FlashDance());
        yield return Make("telegraph_glitter_burst", 20, false, Warn(11, BurstTell, 5, (i, g, r) => Gather(g, r.T(0, -10), i / 10.0))); yield return Make("attack_glitter_burst", 20, false, GlitterBurst());
        yield return Make("telegraph_prism_fan", 20, false, Warn(12, FanTell, 5, (i, g, r) => { if (i > 5) Flash(g, r.Hub + Geo.Dir(-62, 20), i < 9 ? i - 3 : 5, Aqua); })); yield return Make("attack_prism_fan", 20, false, PrismFan());
        yield return Make("telegraph_star_spin", 20, false, Warn(12, SpinTell, 5, (i, g, r) => { if (i > 4) Ribbon(g, new(CX, Floor - 36), 40 + i, 10, -6, i * 70, i * 70 + 190, 4); })); yield return Make("attack_star_spin", 24, true, StarSpin());
        yield return Make("telegraph_follow_spot", 20, false, FollowTell()); yield return Make("attack_follow_spot", 12, true, Conduct());
        yield return Make("telegraph_copycat", 20, false, Warn(14, CopyTell, 5, null, Copies)); yield return Make("attack_copycat", 9, false, Copycat());
        yield return Make("telegraph_searchlights", 20, false, Warn(14, LightsTell, 5, (i, g, r) => { if (i > 5) foreach (var h in new[] { r.HaN, r.HaF }) Star(g, h + new Pt(0, -9), 3 + i % 3, i * 20, Aqua); })); yield return Make("attack_searchlights", 9, false, Searchlights());
        yield return Make("telegraph_starlight_cascade", 20, false, Warn(20, CascadeTell, 8, (i, g, r) => { if (i > 7) { Glitter(g, new(CX, Floor - 74), 70, 60, 14, i / 20.0, 4); Flash(g, r.HaF + Geo.Dir(-80, 24), 4 + i % 4 * 2, White); } })); yield return Make("attack_starlight_cascade", 12, false, Cascade());
        yield return Make("telegraph_supernova_finale", 20, false, Warn(24, NovaTell, 7, (i, g, r) => { Gather(g, r.T(0, -6), i / 23.0); if (i > 9) Ribbon(g, new(CX, Floor - 26), 42, 14, 0, i * 40, i * 40 + 230, 5); })); yield return Make("attack_supernova_finale", 8, false, Supernova());
        yield return Make("telegraph_paparazzi", 20, false, Warn(16, FrameTell, 6, (i, g, r) => { if (i is 9 or 10 or 14 or 15) Flash(g, new(CX + (i < 12 ? -62 : 64), Floor - 96), i % 2 == 1 ? 10 : 6, White); })); yield return Make("attack_paparazzi", 10, false, Paparazzi());
    }

    /// <summary>A small move the other way, then into the pose, a little too far, and settle.</summary>
    static PopPose[] Warn(int n, PopPose end, int arrive, Action<int, Fig, PopRig> fx = null, Action<int, Fig, PopRig> before = null)
    {
        var dip = Mix(Stand, end, -.1).With(p => { p.HipY += 2.5; p.UpN = p.UpF = 0; p.FanOpen = 0; p.FanA = end.FanA; }); var over = Mix(Stand, end, 1.06).With(p => { p.UpN = end.UpN; p.UpF = end.UpF; p.AN = end.AN; p.AF = end.AF; p.EN = end.EN; p.EF = end.EF; p.HipY = end.HipY; p.FanA = end.FanA; });
        return Act(n, new[] { (0, Stand), (1, dip), (arrive, over), (Math.Min(n - 1, arrive + 3), end), (n - 1, end) }, fx, (i, p) => { if (i > arrive) p.HeadRot += Sin(i / 9.0) * 1.2; }, before);
    }
    static void Gather(Fig g, Pt c, double t) { for (int i = 0; i < 12; i++) { double u = (t * 2 + Noise(i, 7) / 255.0) % 1, d = 64 * (1 - u) + 14; Pt p = c + new Pt(Math.Cos(i * .55 + u * 1.5) * d, Math.Sin(i * .55 + u * 1.5) * d * .8); if (p.Y < Floor - 3) Star(g, p, i % 3 == 0 ? 3.6 : 2, u * 200, Party[i % 4], true); } }
    static void Tint(PixelCanvas c, Rgba lo, Rgba hi, byte a) { for (int i = 0; i < c.Px.Length; i++) { var k = c.Px[i]; if (k.A == 0) continue; double l = (k.R * .35 + k.G * .45 + k.B * .2) / 255; c.Px[i] = Rgba.Lerp(lo, hi, Math.Clamp(l * 1.15, 0, 1)).WithAlpha(a); } }

    // ---- the poses that are held ----------------------------------------------------------------------------------------------
    // "You." On one toe, one arm at him, one straight up.
    static readonly PopPose StepTell = Toe.With(p => { p.HipX = -2; p.Lean = -4; p.HeadRot = 4; p.HNX = -5; p.HNY = -21; p.HFX = 21; p.HFY = -4; p.ON = .7; p.OF = .45; p.Glow = 1; });
    // Weight far back on a bent leg, the front leg already loaded, wings laid back.
    static readonly PopPose DanceTell = Stand.With(p => { p.HipX = -13; p.HipY = -30; p.Lean = 14; p.HeadRot = 0; p.HX = 2; p.NX = -12; p.FX = 14; p.FR = 34; p.HNX = -19; p.HNY = -2; p.HFX = -6; p.HFY = 18; p.ON = .95; p.OF = .7; p.Glow = 1; });
    // The breath before a pirouette: deep fourth position, arms round.
    static readonly PopPose BurstTell = Stand.With(p => { p.HipX = -1; p.HipY = -30; p.Lean = -4; p.HeadRot = -4; p.NX = -17; p.NR = 36; p.FX = 14; p.HNX = 15; p.HNY = 4; p.HFX = 21; p.HFY = -5; p.ON = .6; p.OF = .75; });
    // The shut fan upright before the beak, one hand on the hip.
    static readonly PopPose FanTell = Stand.With(p => { p.HipX = 14; p.HipY = -44; p.Lean = 6; p.HeadRot = -20; p.HX = -10; p.HY = 1; p.NX = 15; p.NR = 34; p.UpF = 1; p.AF = 112; p.EF = .8; p.PointF = 60; p.Fan = PopFan.Far; p.FarFront = true; p.FanA = -62; p.Lock = 1; p.Grip = 8.6; p.HFX = 14; p.HFY = -20; p.HNX = -17; p.HNY = 3; p.ON = .8; p.OF = .3; });
    // The arabesque: one long line from the beak to the toe behind her.
    static readonly PopPose SpinTell = Stand.With(p => { p.HipX = -3; p.HipY = -42; p.Lean = 44; p.HeadRot = -38; p.HX = 1; p.HY = -1; p.NX = -1; p.NR = 24; p.UpF = 1; p.AF = 192; p.EF = 1; p.PointF = 60; p.HNX = -15; p.HNY = -15; p.HFX = 21; p.HFY = -4; p.ON = 1; p.OF = .7; p.Glow = 1; });
    // Both arms out, fingers ready.
    static readonly PopPose CopyTell = Stand.With(p => { p.View = PopView.Front; p.Face = PopView.Side; p.HipX = 0; p.HipY = -40; p.Lean = 0; p.HeadRot = 0; p.NX = -14; p.FX = 8; p.HNX = -16; p.HNY = -13; p.HFX = 16; p.HFY = -13; p.Near = p.Far = PopHand.Snap; p.ON = p.OF = .55; });
    // Up there! Both arms, the beak, everything points to the lamps.
    static readonly PopPose LightsTell = Stand.With(p => { p.HipX = -2; p.HipY = -43; p.Lean = -6; p.HeadRot = -44; p.HX = -1; p.HY = -1; p.NX = -4; p.NR = 26; p.FX = 3; p.FR = 26; p.HNX = -9; p.HNY = -20; p.HFX = 9; p.HFY = -20; p.ON = p.OF = .45; p.Eye = PopEye.Up; });
    // Leaning far back, the open fan over her like a sunrise.
    static readonly PopPose CascadeTell = Stand.With(p => { p.HipX = 1; p.HipY = -35; p.Lean = -26; p.HeadRot = 10; p.HX = -1; p.NX = -16; p.FX = 17; p.FR = 0; p.Fan = PopFan.Far; p.FarFront = false; p.FanOpen = 1; p.FanA = -84; p.HFX = 6; p.HFY = -21; p.HNX = -18; p.HNY = 8; p.ON = .8; p.OF = .4; p.Glow = .6; });
    // Curled up small, wings round herself, the light goes in.
    static readonly PopPose NovaTell = Stand.With(p => { p.HipX = -5; p.HipY = -20; p.Lean = 34; p.HeadRot = 20; p.HX = 2; p.HY = 4; p.NX = -9; p.NR = 26; p.FX = 7; p.FR = 10; p.HNX = 12; p.HNY = 9; p.HFX = -4; p.HFY = 14; p.ON = .45; p.OF = .4; p.Eye = PopEye.Shut; p.Glow = 1; });
    // One hand behind the head, one on the hip that is pushed out: ready for the close-up.
    static readonly PopPose FrameTell = Stand.With(p => { p.HipX = 5; p.HipY = -38; p.Lean = -8; p.HeadRot = -4; p.NX = -12; p.FX = 8; p.NR = 0; p.HNX = -5; p.HNY = -19; p.HFX = 4; p.HFY = 13; p.ON = .7; p.OF = .25; p.Eye = PopEye.Wink; });

    // ---- kicks -------------------------------------------------------------------------------------------------------------------
    // 15 frames: the step is over on 4, the kick lands on 8 (53 %) and stays.
    static IEnumerable<PopPose> SpotlightStep()
    {
        var cross = Stand.With(p => { p.HipX = 4; p.HipY = -34; p.Lean = 24; p.HeadRot = -4; p.NX = 16; p.FX = -14; p.FR = 40; p.HNX = -17; p.HNY = 5; p.HFX = 14; p.HFY = 10; p.ON = .8; p.WindX = -4; p.Glow = 1; }); var knee = Stand.With(p => { p.HipX = -7; p.HipY = -37; p.Lean = 6; p.HeadRot = 4; p.NX = -5; p.UpF = 1; p.AF = 34; p.EF = .5; p.PointF = 40; p.HNX = -13; p.HNY = 9; p.HFX = 12; p.HFY = 4; p.ON = .5; p.OF = .4; p.Glow = 1; });
        return Act(15, new[] { (0, cross), (2, cross.With(p => { p.View = PopView.Back; p.Wide = .7; p.Lean = 8; p.HipY = -38; p.NX = 3; p.FX = -3; })), (4, Stand.With(p => { p.HipX = -6; p.HipY = -35; p.Lean = 4; p.HNX = -14; p.HNY = 8; p.ON = .5; })), (6, knee), (7, knee.With(p => { p.HipX = -9; p.Lean = 10; p.EF = .44; })), (8, Kick.With(p => { p.Lean = -20; p.HipX = 0; })), (9, Kick), (13, Kick.With(p => p.AF = -4)), (14, Stand.With(p => { p.UpF = 1; p.AF = 40; p.EF = .7; })) },
            (i, g, r) => { if (i < 4) { Light(g, new[] { .5, .75, .6, .25 }[i], i); Streaks(g, CX - 12, Floor - 78, Floor - 8, 9, i, 60); } if (i is >= 5 and < 14) Pool(g, CX - 4, 30, Pink, Rgba.Hex("5A2A9C")); if (i is >= 8 and <= 11) { Flash(g, r.ToeF + new Pt(9, 0), new[] { 22, 17, 11, 6 }[i - 8], Hot); for (int k = -2; k <= 2; k++) Line(g, r.KnF + new Pt(-6, k * 4 - 1), r.KnF + new Pt(14 + (i - 8) * 4, k * 4 - 2), k % 2 == 0 ? Aqua : Pink, true); if (i > 8) Burst(g, r.ToeF + new Pt(6, 0), 9, 8 + (i - 8) * 9, 6, -100, 100); } }, (i, p) => { if (i is > 9 and < 14) p.EF = 1; });
    }
    // 30 frames: low on 2, high on 8, and after a full turn low again on 22.
    static IEnumerable<PopPose> FlashDance()
    {
        var low = Stand.With(p => { p.HipX = -3; p.HipY = -37; p.Lean = -10; p.HeadRot = 4; p.HX = -1; p.NX = -6; p.UpF = 1; p.AF = 26; p.EF = 1; p.PointF = 46; p.HNX = -18; p.HNY = 2; p.HFX = 16; p.HFY = -9; p.ON = .85; p.OF = .7; p.Glow = 1; }); var set = Stand.With(p => { p.HipX = 0; p.HipY = -37; p.Lean = 8; p.NX = -4; p.FX = 8; p.HNX = -14; p.HNY = 10; p.HFX = 8; p.HFY = 14; p.ON = p.OF = .5; p.Glow = 1; });
        // the high one with the near leg, the hip over the standing far leg
        var knee = set.With(p => { p.HipX = -2; p.HipY = -40; p.Lean = -4; p.FX = 1; p.UpN = 1; p.AN = 22; p.EN = .5; p.PointN = 40; }); var high = High.With(p => { p.UpF = 0; p.FX = 0; p.HipX = -3; p.UpN = 1; p.AN = -46; p.EN = 1; p.PointN = 40; p.HNX = -17; p.HNY = 11; p.HFX = 20; p.HFY = 5; });
        var spin = Toe.With(p => { p.HipY = -41; p.Glow = 1; }); var load = Stand.With(p => { p.HipX = -10; p.HipY = -27; p.Lean = 20; p.HeadRot = -4; p.NX = -7; p.NR = 14; p.UpF = 1; p.AF = 58; p.EF = .5; p.HNX = -17; p.HNY = 6; p.HFX = 9; p.HFY = 14; p.ON = .8; p.Glow = 1; }); var sweep = Stand.With(p => { p.HipX = -10; p.HipY = -19; p.Lean = -8; p.HeadRot = 4; p.NX = -9; p.NR = 26; p.UpF = 1; p.AF = 17; p.EF = 1; p.PointF = 40; p.HNX = -19; p.HNY = 9; p.HFX = 14; p.HFY = -13; p.ON = .95; p.OF = .8; p.Glow = 1; });
        return Act(30, new[] { (0, DanceTell), (1, load.With(p => { p.HipY = -34; })), (2, low.With(p => p.AF = 20)), (3, low), (5, set), (6, knee), (7, knee.With(p => { p.Lean = 2; p.EN = .42; })), (8, high.With(p => { p.AN = -54; p.Lean = -29; })), (9, high), (12, high), (14, set), (15, spin), (16, spin.With(p => p.View = PopView.Front)), (17, spin.With(p => { p.View = PopView.Back; p.HeadFlip = true; })), (18, spin.With(p => { p.View = PopView.Front; p.Flip = true; })), (19, load.With(p => p.HipY = -32)), (21, load), (22, sweep.With(p => p.AF = 14)), (23, sweep), (26, sweep), (29, Stand) },
            (i, g, r) =>
            {
                if (i is >= 2 and <= 4) Ribbon(g, r.T(2, 2), 54, 35, 0, 128, 18, 12 - (i - 2) * 3, i > 2, (i - 2) * .22); if (i is >= 8 and <= 11) { Ribbon(g, r.T(0, 2), 54, 54, 0, 85, -50, 14 - (i - 8) * 3, i > 8, (i - 8) * .2); if (i < 10) Flash(g, r.ToeN + new Pt(2, -4), 13 - (i - 8) * 5, Pink); } if (i is >= 15 and <= 18) Ribbon(g, new(CX, Floor - 24), 46, 9, 0, i * 90, i * 90 + 240, 5);
                if (i is >= 22 and <= 25) { Ribbon(g, r.T(2, 0), 56, 20, 0, 172, 14, 15 - (i - 22) * 3, i > 22, (i - 22) * .2); if (i < 24) Flash(g, r.ToeF + new Pt(4, 0), 13 - (i - 22) * 5, Aqua); Burst(g, r.ToeF, 8, 8 + (i - 22) * 9, 5, 190, 350); }
            }, (i, p) => { if (i is > 9 and < 12) p.Lean += Sin(i / 3.0) * .5; });
    }

    // ---- turning --------------------------------------------------------------------------------------------------------------------
    /// <summary>One frame of a pirouette. Four frames are a turn; the head whips round in one of them.</summary>
    static PopPose Whirl(int i, PopPose from) => from.With(p => { int k = (i % 4 + 4) % 4; p.View = k is 1 ? PopView.Front : k is 3 ? PopView.Back : PopView.Side; p.Flip = k == 2; p.HeadFlip = k == 2; p.Wide = k is 0 or 2 ? .85 : 1; p.Face = k == 3 ? PopView.Back : PopView.Side; });
    // 28 frames: up on the toe, the ring on 3, the stars leave on 8.
    static IEnumerable<PopPose> GlitterBurst()
    {
        var tight = Toe.With(p => { p.HNX = 8; p.HNY = 6; p.HFX = 8; p.HFY = 4; p.ON = p.OF = .7; p.Glow = .8; }); var tall = Toe.With(p => { p.HNX = -3; p.HNY = -21; p.HFX = 3; p.HFY = -21; p.ON = p.OF = .55; p.Glow = .8; }); var open = Toe.With(p => { p.Lean = -8; p.HeadRot = -14; p.HNX = -20; p.HNY = -6; p.HFX = 21; p.HFY = -7; p.ON = p.OF = 1; p.UpF = 1; p.AF = 30; p.EF = .95; p.Glow = 1; });
        var list = new List<(int, PopPose)> { (0, BurstTell), (1, BurstTell.With(p => { p.HipY = -27; p.HNX = 10; })) }; for (int i = 2; i < 8; i++) list.Add((i, Whirl(i - 2, i < 5 ? tight : tall))); list.Add((8, open)); list.Add((13, open)); for (int i = 14; i < 22; i++) list.Add((i, Whirl(i - 14, tight.With(p => { p.HNX = -14; p.HNY = 3; p.HFX = 15; p.HFY = 3; })))); list.Add((22, tight)); list.Add((24, Stand.With(p => { p.HipY = -36; p.HNX = -15; p.HNY = 2; p.HFX = 16; p.HFY = 0; p.ON = p.OF = .6; }))); list.Add((27, Stand));
        return Act(28, list.ToArray(), (i, g, r) => { if (i is >= 2 and < 8) { Ribbon(g, new(CX, Floor - 26), 46, 12, -5, i * 90, i * 90 + 270, 7); Ribbon(g, new(CX, Floor - 58), 38, 9, 5, i * 90 + 150, i * 90 + 380, 5); } if (i is 3 or 4) Flash(g, new(CX, Floor - 6), 20 - (i - 3) * 6, Pink); if (i is >= 8 and <= 13) { Burst(g, r.T(0, -8), 16, 24 + (i - 8) * 17, 3, 0, 360, i > 8); if (i == 8) Flash(g, r.T(1, -8), 24, White); } if (i is >= 14 and < 22) Ribbon(g, new(CX, Floor - 34), 42, 10, 0, i * 90, i * 90 + 200, 4); if (i > 8) Glitter(g, new(CX, Floor - 56), 60, 52, 9, i / 15.0, 9); });
    }
    // Twelve frames, three turns: the top. Low plié, one leg out like a blade, wings flat.
    static IEnumerable<PopPose> StarSpin()
    {
        var top = Stand.With(p => { p.HipX = 0; p.HipY = -38; p.Lean = 0; p.NX = 1; p.NR = 30; p.UpF = 1; p.AF = 8; p.EF = 1; p.PointF = 50; p.HNX = -20; p.HNY = -4; p.HFX = 21; p.HFY = -4; p.ON = p.OF = .95; p.Glow = 1; p.Fall = .3; p.Flutter = 1; });
        for (int i = 0; i < 12; i++)
        {
            double t = i / 12.0; int k = i; var p = Whirl(i, top); if (i % 4 == 1) { p.AF = 62; p.EF = .62; } if (i % 4 == 3) { p.AF = 118; p.EF = .9; } p.OffY = Sin(t * 3) * .8 - 1;
            p.After = (g, r) => { double a = k * 90; Ribbon(g, new(CX, Floor - 38), 62, 13, 0, a, a + 250, 9); Ribbon(g, new(CX, Floor - 38), 62, 13, 0, a + 180, a + 330, 5, true); Ribbon(g, new(CX, Floor - 62), 46, 9, 0, a + 60, a + 280, 5); for (int j = 0; j < 5; j++) { double b = (t * 3 + j / 5.0) * Math.PI * 2; Star(g, new Pt(CX + Math.Cos(b) * 70, Floor - 38 + Math.Sin(b) * 14), 3.6, k * 30, Party[j], Math.Sin(b) < 0); } }; yield return p;
        }
    }

    // ---- light ------------------------------------------------------------------------------------------------------------------------
    // 30 frames: opens on 4, the rays burn from 11 to 25, one side to the other, and she leads them with the fan.
    static IEnumerable<PopPose> PrismFan()
    {
        var open = FanTell.With(p => { p.FanOpen = 1; p.FanA = -40; p.Glow = .5; }); var first = open.With(p => { p.FanA = -48; p.HNX = -11; p.HNY = 14; p.ON = .6; p.Lean = 5; p.HeadRot = -24; }); var last = open.With(p => { p.FanA = -14; p.HNX = -18; p.HNY = 2; p.ON = 1; p.AF = 128; p.EF = .95; p.Lean = 9; p.HeadRot = -14; }); var shut = Stand.With(p => { p.Fan = PopFan.Far; p.FarFront = true; p.FanA = 40; p.HFX = 14; p.HFY = 13; p.HNX = -8; p.HNY = 11; p.HipY = -37; p.Lean = 8; });
        return Act(30, new[] { (0, FanTell), (2, FanTell.With(p => { p.Lock = 0; p.HFX = 12; p.HFY = 3; p.FanA = -60; p.Lean = 12; p.HipX = 7; p.HipY = -36; p.UpF = 0; p.FX = 20; p.HeadRot = 0; p.HX = -3; })), (4, open), (8, open), (11, first), (25, last), (27, shut), (29, Stand.With(p => { p.Fan = PopFan.Far; p.FarFront = true; p.FanA = 100; })) },
            (i, g, r) => { Pt c = r.Hub; if (i is >= 4 and <= 6) { Flash(g, c + Geo.Dir(-40, 12), 26 - (i - 4) * 9, White); Burst(g, c, 9, 26 + (i - 4) * 9, 4, -120, 40); } if (i is >= 11 and <= 25) { double a = -84 + (i - 11) * 6; for (int k = -1; k <= 1; k++) for (int d = 27; d < 44; d++) if ((d + i) % 5 != 0) { Pt q = c + Geo.Dir(a + k * 7, d); Put(g, q.X, q.Y, k == 0 ? White : k < 0 ? Aqua : Pink); } Star(g, c + Geo.Dir(a, 30), 5, i * 25, Party[i % 6]); } });
    }
    static PopPose[] FollowTell()
    {
        var up = Sit.With(p => { p.Lean = -14; p.HeadRot = -14; p.HFX = 10; p.HFY = -19; p.FanA = -84; p.OF = .7; p.HNX = -14; p.HNY = 4; p.ON = .6; }); return Act(16, new[] { (0, Sit), (2, Sit.With(p => { p.HFX = 14; p.HFY = 8; p.FanA = 10; p.HeadRot = 6; })), (7, Mix(Sit, up, 1.06)), (10, up), (15, up) }, (i, g, r) => { if (i > 5) Flash(g, r.HaF + Geo.Dir(-84, 21), i < 10 ? i : 6 + i % 2 * 2, Aqua); });
    }
    static Fig copyShape; static readonly object gate = new();
    static Fig CopyShape() { lock (gate) return copyShape ??= PopRig.Draw(CopyTell); }
    static void Ghosts(Fig g, double d, double k) { var s = CopyShape().C; foreach (int side in new[] { -1, 1 }) for (int y = 2; y < Floor; y++) for (int x = 2; x < W - 2; x++) { var c = s.Get(x - (int)(side * d), y); if (c.A == 0 || y % 3 == 0 || Noise(x, y) > k * 255) continue; double l = (c.R + c.G + c.B) / 765.0; Put(g, x, y, Rgba.Lerp(side < 0 ? Rgba.Hex("0A50A0") : Rgba.Hex("8A1070"), side < 0 ? Aqua : Blush, l), true); } }
    static void Copies(int i, Fig g, PopRig r) { }
    // 32 frames: the snap on 2; from then on she claps time for them.
    static IEnumerable<PopPose> Copycat()
    {
        var snap = CopyTell.With(p => { p.HNX = -20; p.HNY = -7; p.HFX = 20; p.HFY = -7; p.HipY = -37; p.HeadRot = 6; }); var apart = CopyTell.With(p => { p.HipX = -4; p.HipY = -38.6; p.Lean = -4; p.HNX = -11; p.HNY = -12; p.HFX = 11; p.HFY = -12; p.ON = p.OF = .4; p.NX = -11; p.Near = p.Far = PopHand.Soft; }); var clap = apart.With(p => { p.HipX = -1; p.HipY = -39.6; p.HNX = 3.5; p.HNY = -4; p.HFX = -3.5; p.HFY = -4; p.HeadRot = 5; });
        var keys = new List<(int, PopPose)> { (0, CopyTell), (1, CopyTell.With(p => { p.HNX = -11; p.HNY = -17; p.HFX = 11; p.HFY = -17; })), (2, snap), (4, snap) }; for (int i = 6; i < 28; i += 4) { keys.Add((i, apart)); keys.Add((i + 2, clap)); } keys.Add((31, Stand));
        return Act(32, keys.ToArray(), (i, g, r) => { if (i is >= 2 and <= 5) { if (i < 4) { Flash(g, r.HaN + new Pt(-4, -4), 11 - (i - 2) * 5, Aqua); Flash(g, r.HaF + new Pt(4, -4), 11 - (i - 2) * 5, Pink); } Ghosts(g, 14 + (i - 2) * 16, .9 - (i - 2) * .2); } if (i >= 8 && i < 29 && i % 4 == 0) { Pt m = Geo.Mix(r.HaN, r.HaF, .5) + new Pt(0, 5); Burst(g, m, 7, 13, i); Star(g, m + new Pt(1, -9), 4.4, i * 10, GoldC); } }, (i, p) => { if (i > 5) p.FR = i % 4 == 0 ? 0 : 14; });
    }
    // 32 frames: points on 2 and holds, then leads the beams from side to side.
    static IEnumerable<PopPose> Searchlights()
    {
        var point = Stand.With(p => { p.HipX = -3; p.HipY = -38; p.Lean = -10; p.HeadRot = -20; p.NX = -10; p.FX = 13; p.HFX = 16; p.HFY = -15; p.HNX = -14; p.HNY = 9; p.ON = .5; p.OF = .6; p.Eye = PopEye.Up; p.FarFront = true; }); PopPose Lead(double s) => Stand.With(p => { p.HipX = -1 + s * 5; p.HipY = -39 + Math.Abs(s); p.Lean = s * 9; p.HeadRot = -8 + s * 8; p.NX = -11; p.FX = 11; p.FR = s < 0 ? 26 : 0; p.NR = s > 0 ? 26 : 0; p.HNX = -13 + s * 8; p.HNY = -15 + s * 3; p.HFX = 13 + s * 7; p.HFY = -15 - s * 5; p.ON = p.OF = .6; p.FarFront = true; });
        return Act(32, new[] { (0, LightsTell), (1, LightsTell.With(p => { p.HipY = -37; p.HFX = 2; p.HFY = -16; })), (2, point), (6, point), (10, Lead(-1)), (15, Lead(1)), (20, Lead(-1)), (25, Lead(1)), (29, Lead(0)), (31, Stand) }, (i, g, r) => { if (i is 2 or 3) Flash(g, r.HaF + new Pt(6, -7), 13 - (i - 2) * 5, White); if (i > 6 && i < 30) { Star(g, r.HaN + new Pt(-2, -7), 3.4, i * 20, Aqua); Star(g, r.HaF + new Pt(3, -7), 3.4, i * 20, Pink); } });
    }
    // 31 frames: the fan snaps on 3, 12 and 17. Between them she opens it again with the whole arm.
    static IEnumerable<PopPose> Cascade()
    {
        var snap = Stand.With(p => { p.HipX = -2; p.HipY = -27; p.Lean = 18; p.HeadRot = 0; p.HX = 2; p.NX = -17; p.NR = 26; p.FX = 15; p.Fan = PopFan.Far; p.FarFront = true; p.FanOpen = 0; p.FanA = 30; p.HFX = 18; p.HFY = 12; p.HNX = -19; p.HNY = -6; p.ON = 1; p.OF = .7; p.Glow = 1; }); var up = CascadeTell; var snap2 = snap.With(p => { p.HipY = -31; p.FanA = -10; p.HFX = 21; p.HFY = 0; p.Lean = 8; }); var pose = Stand.With(p => { p.Fan = PopFan.Far; p.FarFront = true; p.FanOpen = .85; p.FanA = -50; p.HFX = 18; p.HFY = -5; p.HipY = -39; p.Lean = -8; p.HeadRot = -4; p.OF = .4; });
        return Act(31, new[] { (0, up), (2, up.With(p => { p.Lean = -31; p.HFX = 0; })), (3, snap), (5, snap), (9, up), (11, up.With(p => p.Lean = -30)), (12, snap2), (13, snap2), (15, up), (16, up), (17, snap), (21, snap), (25, pose), (30, pose) },
            (i, g, r) => { foreach (int s in new[] { 3, 12, 17 }) if (i >= s && i <= s + 3) { int k = i - s; if (k < 2) Flash(g, r.HaF + Geo.Dir(20, 14), 18 - k * 7, White); Rgba[] band = { Hot, GoldC, Aqua, Purple }; for (int side = -1; side <= 1; side += 2) for (int b = 0; b < 4; b++) for (double a = 0; a < 85; a += 1.2) { double rad = 34 + k * 20 - b * 3; Pt q = new Pt(CX, Floor - 2) + new Pt(side * Math.Cos(a / 57.3) * rad, -Math.Sin(a / 57.3) * rad * .75); if (k < 2 || (int)(a + b * 7) % 9 < 6) Put(g, q.X, q.Y, band[b], true); } Burst(g, new(CX, Floor - 10), 12, 26 + k * 20, i, 180, 360, true); } if (i > 20) Glitter(g, new(CX, Floor - 60), 72, 56, 9, i / 14.0, 9); });
    }
    // 32 frames: kicks on 2, 4 and 8, off on 11, an empty stage, down from 24, the floor on 25, kneels, looks up.
    static IEnumerable<PopPose> Supernova()
    {
        var a = Kick.With(p => { p.AF = 14; p.HipY = -38; }); var b = High.With(p => { p.UpF = 0; p.FX = 0; p.UpN = 1; p.AN = -34; p.EN = 1; p.PointN = 40; }); var c = High.With(p => { p.AF = -54; p.Lean = -28; }); var set = Stand.With(p => { p.HipY = -36; p.Lean = 10; p.HNX = -15; p.HNY = 8; p.HFX = 10; p.HFY = 12; p.ON = .6; p.Glow = 1; }); var dive = Stand.With(p => { p.OffY = -34; p.HipX = -4; p.HipY = -43; p.Lean = 6; p.HeadRot = 16; p.UpN = 1; p.AN = 60; p.EN = .55; p.UpF = 1; p.AF = 80; p.EF = 1; p.PointF = 60; p.HNX = -14; p.HNY = -15; p.HFX = 14; p.HFY = -15; p.ON = p.OF = 1; p.Glow = 1; p.WindY = -4; });
        // one knee on the floor, one hand down, one wing up
        var kneel = Stand.With(p => { p.HipX = -7; p.HipY = -19; p.Lean = 26; p.HeadRot = 14; p.HX = 2; p.HY = 2; p.NX = -16; p.NY = 0; p.NR = 66; p.FX = 12; p.HNX = -17; p.HNY = -12; p.HFX = 9; p.HFY = 19; p.ON = 1; p.OF = .7; p.Eye = PopEye.Shut; p.Glow = 1; }); var look = kneel.With(p => { p.Lean = 6; p.HeadRot = -20; p.HX = 0; p.HY = 0; p.HNX = -14; p.HNY = 10; p.HFX = 10; p.HFY = 13; p.ON = p.OF = .15; p.Glow = 0; p.Eye = PopEye.Cool; p.BeakOpen = true; });
        return Act(32, new (int, PopPose)[] { (0, NovaTell), (1, NovaTell.With(p => { p.HipX = -9; p.Eye = PopEye.Cool; })), (2, a), (3, set), (4, b), (5, b), (6, set.With(p => p.View = PopView.Front)), (7, set.With(p => { p.UpF = 1; p.AF = 30; p.EF = .5; })), (8, c), (9, High), (10, Coil), (11, Shoot.With(p => p.OffY = -14)), (12, Shoot.With(p => p.OffY = -44)), (13, null), (24, dive), (25, kneel.With(p => { p.HipY = -17; p.Lean = 32; })), (27, kneel), (29, look), (31, look) },
            (i, g, r) =>
            {
                if (i == 2) { Ribbon(g, r.T(2, 2), 54, 36, 0, 128, 10, 12); Flash(g, r.ToeF + new Pt(5, 0), 11, Aqua); } if (i is 4 or 5) { Ribbon(g, r.T(0, 2), 54, 50, 0, 100, -32, 13 - (i - 4) * 4, i > 4, (i - 4) * .3); Flash(g, r.ToeN + new Pt(4, -2), 12 - (i - 4) * 6, Pink); } if (i is 8 or 9) { Ribbon(g, r.T(0, 2), 54, 54, 0, 85, -50, 16 - (i - 8) * 4, i > 8, (i - 8) * .25); Flash(g, r.ToeF + new Pt(3, -4), 15 - (i - 8) * 6, White); } if (i is 11 or 12) Launch(g, i - 11);
                if (i == 24) { for (int y = 3; y < Floor - 40; y++) for (int x = -9; x <= 9; x++) Put(g, CX + x, y, Math.Abs(x) < 3 ? White : Math.Abs(x) < 6 ? GoldC : Pink, true); } if (i is >= 25 and <= 28) { int k = i - 25; for (int j = 0; j < 13; j++) { double an = 188 + j * 13.7, l = (62 + Noise(j, 3) / 7.0) * (1 - k * .16), s = 8 + k * 16; if (s < l + 20) for (double d = s; d < s + l * (1 - k * .2); d++) { Pt q = new Pt(CX, Floor - 4) + Geo.Dir(an, d); double w = (1 - (d - s) / l) * (3 - k * .6); for (double e = -w; e <= w; e += .5) Put(g, q.X + e, q.Y, Math.Abs(e) < w * .4 ? White : j % 3 == 0 ? GoldC : j % 3 == 1 ? Hot : Aqua, true); } } Burst(g, new(CX, Floor - 6), 14, 40 + k * 22, 8, 180, 360, true); } if (i > 27) Glitter(g, new(CX, Floor - 54), 70, 48, 8, i / 12.0, 4); if (i >= 29) Sweat(g, r.HP(5, 14 + (i - 29) * 4));
            }).Select((p, i) => p ?? Empty((g, r) => { if (i < 16) Launch(g, i - 11); }));
    }
    // 32 frames, three poses for three flashes. Between them she walks through the next one like a magazine.
    static IEnumerable<PopPose> Paparazzi()
    {
        var one = Stand.With(p => { p.HipX = -6; p.HipY = -39; p.Lean = -10; p.HeadRot = -8; p.NX = -6; p.FX = 13; p.FR = 22; p.HNX = -1; p.HNY = 12; p.HFX = 13; p.HFY = -18; p.OF = .6; }); var two = Stand.With(p => { p.View = PopView.Back; p.Face = PopView.Side; p.HipX = 4; p.HipY = -39.6; p.Lean = 6; p.NX = -10; p.FX = 7; p.NR = 26; p.HNX = -6; p.HNY = 12; p.HFX = 6; p.HFY = 12; p.ON = p.OF = .3; p.HeadRot = 4; }); var three = Stand.With(p => { p.HipX = -2; p.HipY = -41; p.Lean = -14; p.HeadRot = -18; p.NX = -4; p.UpF = 1; p.AF = 40; p.EF = .6; p.HNX = -10; p.HNY = -19; p.HFX = 19; p.HFY = -8; p.ON = p.OF = .8; p.Eye = PopEye.Shut; });
        return Act(32, new[] { (0, FrameTell), (4, one), (9, one), (13, two), (19, two), (23, three), (28, three), (31, Stand) }, (i, g, r) => { if (i is 7 or 8 or 16 or 17 or 26 or 27) { bool big = i is 7 or 16 or 26; Flash(g, new(CX + (i < 10 ? 60 : i < 20 ? -62 : 66), Floor - (i < 10 ? 84 : 96)), big ? 13 : 7, White); } Glitter(g, new(CX, Floor - 60), 64, 54, 6, i / 20.0, 4); });
    }
}

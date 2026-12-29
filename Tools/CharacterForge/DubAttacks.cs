using ForgeCore;
using static CharacterForge.DubPose;
using static CharacterForge.DubLook;
using static CharacterForge.DubBase;
namespace CharacterForge;

/// <summary>
/// Ten attacks, ten telegraph silhouettes:
/// fan cut = both fans swept behind him, low stance; plume volley = five feathers high behind his head, one leg up, arm aiming; peacock drop = flat crouch, tail straight up like a mast;
/// bass line = kneeling, one fan on the floor, one behind his back; freeze frame = one leg, fan over the face; wub display = the full wheel;
/// mirror match = arms straight out, two standing fans; glass rain = a spire, both blades and the beak to the sky; resonance = wide squat, both fans one round disc; the drop = hanging in the air, half a wheel above him.
/// </summary>
public static partial class DubClips
{
    static IEnumerable<Clip> Attacks()
    {
        yield return Make("telegraph_fan_cut", 10, false, TeleCut()); yield return Make("attack_fan_cut", 23, false, FanCut());
        yield return Make("telegraph_plume_volley", 10, false, TeleVolley()); yield return Make("attack_plume_volley", 15, false, Volley());
        yield return Make("telegraph_peacock_drop", 10, false, TeleDrop()); yield return Make("attack_peacock_drop", 20, false, Drop());
        yield return Make("telegraph_bass_line", 10, false, TeleBass()); yield return Make("attack_bass_line", 12, false, BassLine());
        yield return Make("telegraph_freeze_frame", 10, false, TeleFreeze()); yield return Make("attack_freeze_frame", 15, false, Freeze());
        yield return Make("telegraph_wub_display", 10, false, TeleWub()); yield return Make("attack_wub_display", 14, true, Display());
        yield return Make("telegraph_mirror_match", 10, false, TeleMirror()); yield return Make("attack_mirror_match", 16, false, MirrorCut());
        yield return Make("telegraph_glass_rain", 10, false, TeleGlass()); yield return Make("attack_glass_rain", 10, false, GlassRain());
        yield return Make("telegraph_resonance", 10, false, TeleResonance()); yield return Make("attack_resonance", 10, false, Resonance());
        yield return Make("telegraph_the_drop", 10, false, TeleTheDrop()); yield return Make("attack_the_drop", 9, false, TheDrop());
    }

    // ---- fan cut ----------------------------------------------------------------------------
    static readonly DubPose Coil = Stand.With(p => { p.HipX = -10; p.HipY = -27; p.Lean = -4; p.HX = 11; p.HY = -11; p.HeadRot = 6; p.NX = -24; p.FX = 12; p.HNX = -26; p.HNY = -5; p.EN = -1; p.NF = 206; p.NO = .9; p.HFX = -26; p.HFY = 9; p.EF = 1; p.FF = 172; p.FO = .9; p.FarFront = true; p.TDir = 122; p.TCurl = 66; p.TLen = .7; });
    static IEnumerable<DubPose> TeleCut()
    {
        yield return Mix(Stand, Coil, .35).With(p => { p.NO = p.FO = .1; p.FarFront = true; }); yield return Mix(Stand, Coil, .8).With(p => { p.NO = p.FO = .3; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Coil.With(p => { if (k == 0) { p.NO = p.FO = 1.05; p.Crest = 14; } p.HipX -= k * .5; p.HNX -= k * .3; p.Pulse = k * .1; p.Crest -= k; }), (g, r) => { if (k is 1 or 2) Glint2(g, r.TipN, k * 3, White, Aqua); }); }
    }
    // 17 frames, 0.74 s. Cuts on 2 (12%) and 10 (59%).
    static IEnumerable<DubPose> FanCut()
    {
        yield return Coil.With(p => { p.HipX = -6; p.Lean = 10; p.Drag = 4; p.HNX = -20; p.HNY = 8; p.NF = 160; });
        yield return Fxd(Lunge.With(p => { p.HipX = 0; p.HipY = -27; p.HNX = 8; p.HNY = 21; p.NF = 84; p.NO = .8; p.HFX = -20; p.HFY = 4; p.FF = 180; }), (g, r) => Slash(g, new(CX + 2, 130), 72, 40, -6, 196, 72, 13));
        yield return Fxd(Lunge.With(p => p.HipX = 5), (g, r) => { Slash(g, new(CX + 8, 130), 86, 42, -6, 176, -8, 19); Puffs(g, CX - 14, 18, 5, 0, 4); });
        yield return Fxd(Lunge.With(p => { p.HipX = 7; p.HNY = -2; p.NF = -12; }), (g, r) => Slash(g, new(CX + 8, 130), 87, 43, -6, 96, -18, 14)); yield return Fxd(Lunge.With(p => { p.HNY = -8; p.HNX = 24; p.NF = -30; p.Drag = 2; p.Jaw = 0; }), (g, r) => Slash(g, new(CX + 8, 130), 87, 43, -6, 46, -26, 8, false, true));
        // a turn on the heel, because one side of him is not enough
        yield return Stand.With(p => { p.HipX = 6; p.HipY = -34; p.NX = 2; p.FX = 10; p.HNX = 14; p.HNY = -18; p.NF = -60; p.NO = 1; p.HFX = -10; p.HFY = -10; p.EF = 1; p.FF = 214; p.FO = .8; p.TDir = 190; p.TCurl = -6; p.TSpread = 40; p.TW = .3; p.TLen = .95; p.Drag = 7; });
        yield return Stand.With(p => { p.Back = true; p.HipX = 6; p.HipY = -36; p.NX = 2; p.FX = 9; p.TX = 6; p.TDir = 32; p.TCurl = -16; p.TSpread = 40; p.TW = .3; p.TLen = .92; p.HNX = -20; p.HNY = -14; p.NF = 226; p.NO = 1; p.HFX = 20; p.HFY = -14; p.FF = -46; p.FO = 1; p.Drag = -5; });
        yield return Fxd(Stand.With(p => { p.Flip = true; p.HipX = -6; p.HipY = -35; p.NX = -10; p.FX = 0; p.HNX = -22; p.HNY = -4; p.NF = 200; p.NO = 1; p.HFX = 23; p.HFY = -4; p.FF = -20; p.FO = 1; p.TDir = 176; p.TCurl = -6; p.TSpread = 44; p.TW = .3; p.TLen = .9; p.Drag = 6; }), (g, r) => Dots(g, new(CX - 6, Floor - 5), 60, 6, Aqua, Ultra, .1));
        yield return Coil.With(p => { p.HipX = -2; p.HipY = -28; p.NX = -16; p.FX = 18; p.TDir = 200; p.TCurl = -10; p.TSpread = 40; p.TW = .3; p.TLen = .9; });
        yield return Fxd(Lunge.With(p => { p.HipX = 8; p.HNX = 10; p.HNY = 20; p.NF = 78; p.HFX = 0; p.HFY = 20; p.FF = 110; p.FO = 1; p.TDir = 190; p.TCurl = 0; p.TSpread = 34; p.Drag = 8; }), (g, r) => Slash(g, new(CX + 8, 126), 92, 50, -6, 212, 60, 17));
        var wide = Lunge.With(p => { p.HipX = 14; p.HipY = -24; p.NX = -22; p.FX = 34; p.Lean = 26; p.HNX = 26; p.HNY = -4; p.NF = -14; p.NO = 1.05; p.HFX = 25; p.HFY = 8; p.EF = -1; p.FF = 24; p.FO = 1.05; p.Jaw = 2; p.TDir = 186; p.TCurl = -4; p.TSpread = 30; p.TW = .3; p.TLen = .95; p.Drag = 9; });
        yield return Fxd(wide, (g, r) => { Slash(g, new(CX + 14, 124), 106, 52, -6, 196, -14, 26); Puffs(g, CX - 6, 26, 7, 0, 5); });
        yield return Fxd(wide.With(p => { p.HNY = -10; p.NF = -26; p.FF = 14; p.Drag = 6; }), (g, r) => Slash(g, new(CX + 14, 124), 106, 53, -6, 110, -24, 19)); yield return Fxd(wide.With(p => { p.HNY = -14; p.HNX = 23; p.NF = -38; p.FF = 8; p.Jaw = 0; p.Drag = 3; }), (g, r) => Slash(g, new(CX + 14, 124), 106, 53, -6, 46, -30, 10, false, true));
        yield return wide.With(p => { p.HNY = -16; p.HNX = 21; p.NF = -46; p.FF = 6; p.Jaw = 0; p.Drag = 0; p.HeadRot = -10; p.TDir = 160; p.TCurl = 20; p.Crest = 6; }); yield return Mix(wide, Stand, .35).With(p => { p.HNY = -10; p.HNX = 20; p.NF = -40; p.NO = .8; p.HeadRot = -12; p.Jaw = 0; p.Drag = 0; }); yield return Mix(wide, Stand, .7).With(p => { p.Jaw = 0; p.NO = .3; p.Drag = 0; }); yield return Mix(wide, Stand, .92).With(p => { p.Jaw = 0; p.NO = 0; p.Drag = 0; });
    }

    // ---- plume volley -----------------------------------------------------------------------
    static readonly DubPose Hand = Stand.With(p => { p.Near = DubItem.Volley; p.HipX = -4; p.HipY = -36; p.Lean = -16; p.HX = 7; p.HY = -14; p.HeadRot = 0; p.NX = -7; p.FX = 15; p.FY = -17; p.FR = 14; p.HNX = -20; p.HNY = -20; p.EN = -1; p.NF = 236; p.HFX = 27; p.HFY = -4; p.EF = -1; p.FF = 2; p.FO = 0; p.TDir = 134; });
    static IEnumerable<DubPose> TeleVolley()
    {
        yield return Stand.With(p => { p.Near = DubItem.Volley; p.HNX = -6; p.HNY = 22; p.NF = 130; p.FO = .1; p.Lean = 2; }); yield return Mix(Stand, Hand, .7).With(p => { p.Near = DubItem.Volley; p.NF = 200; p.HNX = -24; p.HNY = -2; });
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(Hand.With(p => { p.Lean -= k * .8; p.HNX -= k * .4; p.FY -= k * .4; p.Pulse = k * .1; p.Crest = 8 - k * 3; }), (g, r) => { if (k is >= 1) Glint2(g, r.HaN + Geo.Dir(194 + (k - 1) * 28, 27), 3, White, Aqua); }); }
    }
    // 12 frames, 0.8 s. The feathers leave on 2 (17%).
    static IEnumerable<DubPose> Volley()
    {
        yield return Hand.With(p => { p.Lean = -6; p.HNX = -14; p.HNY = -24; p.NF = 262; p.FY = -8; p.FX = 18; p.Drag = 3; });
        yield return Fxd(Hand.With(p => { p.Lean = 8; p.HNX = 10; p.HNY = -25; p.NF = 312; p.FY = 0; p.FR = 0; p.FX = 20; p.HipX = 2; p.HipY = -31; p.NX = -14; p.HFX = 16; p.HFY = 10; p.FF = 40; p.Drag = 6; }), (g, r) => Slash(g, r.ShN, 62, 58, 0, 214, 320, 11));
        var let = Lunge.With(p => { p.Near = DubItem.None; p.HipX = 5; p.HNX = 27; p.HNY = -3; p.FO = .3; p.HFX = -18; p.HFY = 2; p.FF = 196; });
        void Fly(Fig g, DubRig r, double far, bool ghost) { for (int i = 0; i < 5; i++) { double a = -34 + i * 14; Pt u = Geo.Dir(a), c = r.HaN + u * far; if (!ghost) for (int j = -8; j <= 9; j++) { double w = j > 5 ? 0 : 2.2 - Math.Abs(j) * .16; for (double z = -w; z <= w; z += .5) { Pt q = c + u * j + Geo.Dir(a + 90, z); Put(g, q.X, q.Y, Math.Abs(z) < .6 ? White : z > 1 ? GoldC : Emerald); } } Line(g, r.HaN + u * (ghost ? far * .5 : 8), c - u * 9, i % 2 == 0 ? Aqua : Ultra, true, 2); } }
        yield return Fxd(let, (g, r) => { Fly(g, r, 25, false); Glint2(g, r.HaN + new Pt(4, 0), 6, White, GoldC); }); yield return Fxd(let.With(p => { p.HNY = 2; p.Drag = 5; p.HipX = 7; }), (g, r) => Fly(g, r, 48, false)); yield return Fxd(let.With(p => { p.HNY = 5; p.Drag = 3; p.HipX = 7; p.Jaw = 0; }), (g, r) => Fly(g, r, 58, true));
        // admires the hand that did it
        var nails = Stand.With(p => { p.Near = DubItem.None; p.HNX = 23; p.HNY = -9; p.EN = -1; p.HeadRot = 10; p.Lean = -10; p.HFX = -2; p.HFY = 14; p.EF = 1; p.FF = 206; p.FO = 0; p.FarFront = false; });
        yield return Mix(let, nails, .5).With(p => { p.Near = DubItem.None; p.Jaw = 0; }); yield return nails; yield return nails.With(p => { p.HNX = 24; p.HNY = -11; p.Crest = 6; }); yield return nails.With(p => { p.HeadRot = -10; p.HNX = 25; p.HNY = -6; p.Eye = DubEye.Shut; p.Crest = 10; }); yield return nails.With(p => { p.HNX = 10; p.HNY = 10; p.Crest = 4; p.HeadRot = -8; });
        yield return Mix(nails, Stand, .7).With(p => { p.Near = DubItem.Fan; }); yield return Stand.With(p => p.Crest = 3);
    }

    // ---- peacock drop ------------------------------------------------------------------------
    static readonly DubPose Mast = Stand.With(p => { p.HipX = -4; p.HipY = -19; p.Lean = 34; p.HX = 12; p.HY = -8; p.HeadRot = -22; p.NX = -20; p.FX = 16; p.HNX = -25; p.HNY = 12; p.EN = -1; p.NF = 184; p.NO = .28; p.HFX = 21; p.HFY = 19; p.EF = -1; p.FF = -4; p.FO = .28; p.TDir = 266; p.TCurl = 0; p.TSpread = 13; p.TW = .5; p.TLen = 1.05; p.TX = -4; });
    static IEnumerable<DubPose> TeleDrop()
    {
        yield return Mix(Stand, Mast, .4).With(p => { p.TDir = 190; p.TSpread = 20; }); yield return Mix(Stand, Mast, .85).With(p => { p.TDir = 240; });
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(Mast.With(p => { p.HipY += Math.Min(3, k); p.TLen += k == 0 ? .05 : 0; p.TDir += k == 0 ? 8 : Sin(k / 4.0) * 2; p.Pulse = k * .2; p.Amp = .8; p.OffX = k > 2 ? k % 2 : 0; }), (g, r) => { if (k > 1) Dots(g, new(CX - 2, Floor - 3), 66 - k * 9, 6, Aqua, Ultra, .1); }); }
    }
    // 24 frames, 1.2 s. Gone from 6 (25%), falls from 14 (58%), lands on 16 (67%). The game moves him; the cell is empty while he is away.
    static IEnumerable<DubPose> Drop()
    {
        var up = Stand.With(p => { p.HipX = 0; p.HipY = -36; p.Lean = -2; p.HX = 2; p.HY = -18; p.HeadRot = -52; p.NX = -4; p.NY = 0; p.NR = 56; p.FX = 2; p.FY = -3; p.FR = 56; p.HNX = -3; p.HNY = -27; p.EN = -1; p.NF = 264; p.NO = 0; p.HFX = 4; p.HFY = -27; p.EF = 1; p.FF = 278; p.FO = 0; p.TDir = 98; p.TCurl = 0; p.TSpread = 14; p.TLen = .4; p.TX = 3; p.Crest = 24; });
        yield return Fxd(up.With(p => { p.HipY = -38; p.HNX = -20; p.HNY = 18; p.NF = 130; p.NO = .8; p.HFX = 20; p.HFY = 18; p.FF = 50; p.FO = .8; p.NR = p.FR = 20; p.TDir = 120; p.TCurl = 30; p.TLen = .6; }), (g, r) => { Puffs(g, CX, 44, 11, 0, 9); Ripple(g, new(CX, Floor), 44, 9, .16); });
        yield return Fxd(up.With(p => { p.OffY = -14; }), (g, r) => { Puffs(g, CX, 50, 11, 1, 9); Rain(g, CX, 22, 60, 130, 12, 1); Ripple(g, new(CX, Floor), 62, 8, .16, true, .5); }); yield return Fxd(up.With(p => { p.OffY = -32; p.TLen = .6; }), (g, r) => { Rain(g, CX, 24, 70, 140, 13, 2); Puffs(g, CX, 54, 9, 2, 10); });
        yield return Fxd(up.With(p => { p.OffY = -48; p.HNX = -1; p.HFX = 2; p.HNY = -22; p.HFY = -22; p.TLen = .8; p.HipY = -34; }), (g, r) => { Rain(g, CX, 20, 60, 150, 13, 3); });
        yield return Ghostly(4); yield return Ghostly(5); for (int i = 0; i < 8; i++) yield return null;
        var dive = Stand.With(p => { p.HipX = 0; p.HipY = -30; p.Lean = 12; p.HX = 8; p.HY = -13; p.HeadRot = 16; p.NX = -9; p.NY = -5; p.NR = 24; p.FX = 10; p.FY = -13; p.FR = 14; p.HNX = -18; p.HNY = -20; p.EN = -1; p.NF = 250; p.NO = .5; p.HFX = 18; p.HFY = -20; p.EF = 1; p.FF = -70; p.FO = .5; p.TDir = 268; p.TCurl = 0; p.TSpread = 26; p.TW = .6; p.TLen = 1; p.Crest = 0; p.Jaw = 2; p.OffY = -8; });
        yield return Fxd(dive.With(p => { p.OffY = -16; p.TLen = .9; }), (g, r) => Rain(g, CX, 50, 6, 100, 18, 5)); yield return Fxd(dive, (g, r) => Rain(g, CX, 54, 10, 110, 20, 6));
        var land = Slam.With(p => { });
        yield return Fxd(land, (g, r) => { Ripple(g, new(CX, Floor - 2), 78, 15, .26, false); Ripple(g, new(CX, Floor - 2), 46, 8, .26, false); Puffs(g, CX, 60, 13, 0, 9); Feathers(g, new(CX, 110), 6, 60, 0, 31); }); yield return Fxd(land.With(p => { p.HipY += 1; p.TSpread = 150; p.TDir = 268; p.Jaw = 0; }), (g, r) => { Ripple(g, new(CX, Floor - 2), 102, 13, .22, false); Ripple(g, new(CX, Floor - 2), 70, 8, .22, false); Puffs(g, CX, 72, 13, 1, 12); Feathers(g, new(CX, 110), 6, 66, 2, 31); });
        yield return Fxd(land.With(p => { p.TSpread = 120; p.TDir = 262; p.Jaw = 0; }), (g, r) => { Ripple(g, new(CX, Floor), 118, 10, .2, false, .4); Puffs(g, CX, 80, 12, 2, 13); Feathers(g, new(CX, 110), 6, 70, 4, 31); }); yield return Fxd(land.With(p => { p.TSpread = 86; p.TDir = 246; p.TW = .8; p.Jaw = 0; p.HeadRot = -4; }), (g, r) => Feathers(g, new(CX, 110), 6, 72, 7, 31));
        yield return Mix(land, Stand, .3).With(p => { p.TDir = 222; p.TSpread = 50; p.TW = .5; p.Jaw = 0; p.Amp = 0; }); yield return Mix(land, Stand, .55).With(p => { p.TDir = 190; p.TSpread = 30; p.TW = .3; p.TCurl = 20; p.Jaw = 0; p.Amp = 0; }); yield return Mix(land, Stand, .8).With(p => { p.TDir = 158; p.TW = .1; p.TCurl = 40; p.Jaw = 0; p.Amp = 0; }); yield return Stand.With(p => { p.HipY = -34; p.TDir = 140; p.Crest = 10; });
    }
    /// <summary>What is left in the air for two frames: streaks and a ring of dots.</summary>
    static DubPose Ghostly(int k) => Fxd(Stand.With(p => { p.OffX = 0; p.OffY = -400; }), (g, r) => { Array.Clear(g.C.Px); Rain(g, CX, 18 - (k - 4) * 6, 10, k == 4 ? 110 : 60, k == 4 ? 11 : 6, k + 3); if (k == 4) Dots(g, new(CX, 60), 26, 6, White, Aqua, .3); });
    /// <summary>Down on one line with the floor: wide squat, both fans slapped flat, the wheel thrown open behind him.</summary>
    static readonly DubPose Slam = Stand.With(p => { p.HipX = -2; p.HipY = -19; p.Lean = 26; p.HX = 11; p.HY = -9; p.HeadRot = 4; p.NX = -23; p.FX = 21; p.HNX = -25; p.HNY = 15; p.EN = -1; p.NF = 198; p.NO = .75; p.HFX = 23; p.HFY = 18; p.EF = -1; p.FF = -18; p.FO = .75; Wheel(p, .9); p.TLen = .98; p.Amp = 1; p.Pulse = .05; p.Jaw = 2; p.Crest = -20; });

    // ---- bass line: he plays the floor -----------------------------------------------------------
    static readonly DubPose Plug = Stand.With(p => { p.HipX = -8; p.HipY = -20; p.Lean = 30; p.HX = 12; p.HY = -9; p.HeadRot = 20; p.NX = -24; p.FX = 10; p.HNX = 24; p.HNY = 15; p.EN = -1; p.NF = 22; p.NO = .42; p.HFX = -20; p.HFY = -18; p.EF = 1; p.FF = 236; p.FO = 1; p.TDir = 150; p.TCurl = 36; p.TLen = .9; });
    static IEnumerable<DubPose> TeleBass()
    {
        yield return Mix(Stand, Plug, .35).With(p => { p.HNY = 4; p.HNX = 18; p.NF = -30; p.NO = .2; }); yield return Mix(Stand, Plug, .8).With(p => { p.HNY = 8; p.NF = 0; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Plug.With(p => { p.HipY += k == 0 ? 2 : k % 2; p.HeadRot += k % 2 * 4; p.Crest = k % 2 * 8; p.Pulse = k * .1; }), (g, r) => { for (int j = 0; j < 4; j++) Bar(g, 196 + j * 9, 1 + (k + j) % 3); if (k == 0) Dots(g, new(r.TipN.X - 8, Floor - 3), 18, 5, White, Aqua, .2); }); }
    }
    // 17 frames, 1.4 s. A hit every third frame, from frame 1.
    static IEnumerable<DubPose> BassLine()
    {
        for (int i = 0; i < 14; i++) { int k = i, h = (k + 2) % 3, beat = (k + 2) / 3; yield return Fxd(Plug.With(p => { p.HipY += h == 0 && k > 0 ? 3 : h == 1 ? 1 : -1; p.Lean += h == 0 && k > 0 ? 6 : 0; p.HeadRot += h == 0 ? 10 : -4; p.HNY += h == 0 ? 2 : 0; p.NO = h == 0 && k > 0 ? .55 : .42; p.FF += h == 0 ? -10 : h == 1 ? -4 : 6; p.HFY += h == 0 ? 4 : 0; p.Crest = h == 0 ? 16 : -4; p.TDir += h == 0 ? 4 : 0; p.Pulse = k / 9.0; }), (g, r) => { if (k == 0) return; if (h == 0) Dots(g, new(r.TipN.X - 6, Floor - 2), 14, 5, White, GoldC, .3, true, 0, 2); int[] amp = { 8, 6, 2, 9, 5 }; for (int j = 0; j < 5; j++) { int n = (int)(amp[(j + beat) % 5] * (h == 0 ? 1 : h == 1 ? .65 : .35)); Bar(g, 198 + j * 9, Math.Max(1, n)); } }); }
        yield return Mix(Plug, Stand, .35).With(p => { p.NO = .2; p.HNY = 8; }); yield return Mix(Plug, Stand, .7).With(p => { p.NO = 0; }); yield return Mix(Plug, Stand, .93).With(p => { p.NO = 0; p.Crest = 6; });
    }

    // ---- freeze frame --------------------------------------------------------------------------------
    static IEnumerable<DubPose> TeleFreeze()
    {
        yield return Mix(Stand, Statue, .45).With(p => { p.FO = .2; p.FarFront = true; p.HFY = 4; }); yield return Mix(Stand, Statue, .85).With(p => { p.FO = .5; p.Crest = -10; });
        yield return Statue.With(p => { p.FO = 1.05; p.HipY -= 1; p.Crest = 10; }); for (int i = 0; i < 3; i++) yield return Statue.With(_ => { });
    }
    // 28 frames, 1.87 s. Statue to 16, gleam on 16 (57 to 61%), dash 18 to 22 (64 to 82%), then the pose.
    static IEnumerable<DubPose> Freeze()
    {
        for (int i = 0; i < 16; i++) yield return Statue.With(_ => { });
        yield return Fxd(Statue.With(_ => { }), (g, r) => { Pt c = r.HaF + Geo.Dir(300, 31); Gleam(g, c, 19); Dots(g, c, 11, 5, White, GoldC, 1, false); });
        yield return Fxd(Mix(Statue, Lunge, .5).With(p => { p.HipX = -10; p.HipY = -25; p.Lean = 28; p.NX = -20; p.FX = 10; p.FY = 0; p.FR = 0; p.HNX = -24; p.HNY = 4; p.NF = 178; p.NO = 0; p.HFX = 14; p.HFY = 8; p.FF = 20; p.FO = 0; p.FarFront = true; p.Jaw = 0; }), (g, r) => Glint2(g, r.TipN, 5, White, Aqua));
        var dash = Stand.With(p => { p.HipX = -4; p.HipY = -23; p.Lean = 62; p.HX = 16; p.HY = -4; p.HeadRot = 0; p.NX = -40; p.NY = -5; p.NR = 48; p.FX = 16; p.FY = -4; p.HNX = 27; p.HNY = 4; p.EN = -1; p.NF = 0; p.NO = 0; p.HFX = -24; p.HFY = -6; p.EF = 1; p.FF = 184; p.FO = 0; p.TDir = 184; p.TCurl = 0; p.TSpread = 9; p.TLen = .84; p.Drag = 11; p.Crest = -62; });
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(dash.With(p => { p.HipY += Sin(k / 5.0); p.FX = 16 - k * 5; p.NX = -40 + k * 3; p.HNY += k % 2; p.TDir += Sin(k / 5.0) * 3; if (k == 4) { p.HipY -= 2; p.Lean = 50; p.HNY = -4; p.NF = -10; p.NO = .5; } }), (g, r) => { Rush(g, 128, 104, 178, 16, k, 110); g.Cut(new(Math.Max(4, r.TipN.X - 190), r.TipN.Y), new(Math.Min(W - 4, r.TipN.X + 4), r.TipN.Y), 2.6, White, Aqua, GoldC); }); }
        // and now, applause
        var end = Stand.With(p => { p.HipX = 2; p.HipY = -28; p.Lean = -10; p.HX = 4; p.HY = -16; p.HeadRot = -24; p.NX = -26; p.NR = 0; p.FX = 16; p.HNX = -20; p.HNY = -20; p.EN = -1; p.NF = 232; p.NO = 1; p.HFX = 27; p.HFY = 0; p.EF = 1; p.FF = 6; p.FO = 0; p.Eye = DubEye.Shut; p.TDir = 160; p.TCurl = 28; p.TLen = .9; });
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(end.With(p => { p.NO = k == 0 ? 1.1 : 1; p.HipY += k == 0 ? 2 : 0; p.Drag = k == 0 ? 6 : k == 1 ? -2 : 0; p.Crest = k == 0 ? -30 : k == 1 ? 12 : 0; p.TDir = k == 0 ? 172 : 160; }), (g, r) => { if (k < 3) Rush(g, 76 - k * 16, 112, 176, 9 - k * 3, k + 7, 60 - k * 16); if (k is 1 or 2) Glint2(g, r.TipF, 7 - k * 2, White, Aqua); }); }
    }

    // ---- wub display ------------------------------------------------------------------------------------
    static IEnumerable<DubPose> TeleWub()
    {
        var gather = Stand.With(p => { p.HipY = -31; p.Lean = 8; p.HX = 7; p.HY = -12; p.HeadRot = 28; p.Eye = DubEye.Shut; p.HNX = 13; p.HNY = 4; p.EN = -1; p.NF = 304; p.HFX = -2; p.HFY = 4; p.EF = 1; p.FF = 232; p.FO = 0; p.FarFront = true; p.NX = -10; p.FX = 10; });
        yield return Mix(Stand, gather, .6); yield return gather.With(p => p.TDir = 160); yield return gather.With(p => { p.TDir = 200; p.TCurl = 20; p.TLen = .86; }); yield return gather.With(p => { p.TDir = 240; p.TCurl = 0; p.TLen = .92; p.TW = .2; p.HipY = -29; }); yield return gather.With(p => { p.TDir = 268; p.TCurl = 0; p.TLen = .97; p.TW = .35; p.HipY = -28; p.TX = 4; });
        foreach (double q in new[] { .22, .55, .88 }) yield return Mix(gather, Show, q).With(p => { Wheel(p, .1 + q * .86); p.TW = .4 + q * .6; p.Amp = 0; });
        for (int i = 0; i < 5; i++) { int k = i; yield return Fxd(Show.With(p => { p.TSpread += k == 0 ? 8 : 0; p.TLen += k == 0 ? .025 : 0; p.Pulse = k * .2 - .1; p.HNY = -17; p.HNX = -20; p.NF = 236; p.HFY = -17; p.HFX = 20; p.FF = -56; p.Crest = k == 0 ? -16 : 0; }), (g, r) => { if (k < 4) Dots(g, r.Root, 117 + k * 3, 9, White, GoldC, 1, true, k * 4, 2); }); }
    }

    // ---- mirror match --------------------------------------------------------------------------------------
    static IEnumerable<DubPose> TeleMirror()
    {
        yield return Mix(Stand, Frame, .3).With(p => { p.NO = p.FO = 0; }); yield return Mix(Stand, Frame, .75).With(p => { p.NO = p.FO = .2; });
        for (int i = 0; i < 8; i++) { int k = i; yield return Fxd(Frame.With(p => { p.NO = p.FO = k == 0 ? 1.0 : .8; p.HipY -= k == 0 ? 1 : 0; p.Crest = k == 0 ? -14 : Sin(k / 7.0) * 5; p.Pulse = k / 8.0; }), (g, r) => { double y = 60 + k * 14; for (int s = -1; s <= 1; s += 2) { double x = CX + s * (78 + k % 2); Line(g, new(x, 58), new(x, 176), s * k % 3 == 0 ? Aqua : Ultra, true, 3); Line(g, new(x - 3, y), new(x + 3, y - 6), White, true); Line(g, new(x - 3, y + 3), new(x + 3, y - 3), Aqua, true); } }); }
    }
    // 16 frames, 1 s. The cut lands on 4 (25%).
    public static IEnumerable<DubPose> MirrorCut()
    {
        yield return Frame.With(p => { p.HipY = -31; p.NX = -10; p.FX = 8; p.HNX = -24; p.HNY = -14; p.NF = 236; p.HFX = 20; p.HFY = 8; p.FF = 20; p.FO = .2; p.Lean = -8; p.HeadRot = 0; p.HX = 7; p.HY = -14; });
        yield return Lunge.With(p => { p.HipX = -10; p.HipY = -26; p.Lean = -14; p.HX = 9; p.HY = -13; p.NX = -22; p.FX = 8; p.HNX = -22; p.HNY = -17; p.NF = 222; p.NO = .9; p.HFX = 24; p.HFY = 2; p.EF = -1; p.FF = 6; p.FO = 0; p.Drag = 0; p.Crest = 6; p.Jaw = 0; }); yield return Lunge.With(p => { p.HipX = -8; p.HipY = -26; p.Lean = -10; p.HX = 9; p.HY = -13; p.NX = -22; p.FX = 12; p.HNX = -20; p.HNY = -20; p.NF = 234; p.NO = 1; p.HFX = 22; p.HFY = 6; p.EF = -1; p.FF = 14; p.FO = 0; p.Drag = 0; p.Crest = 0; p.Jaw = 0; });
        yield return Fxd(Lunge.With(p => { p.HipX = 2; p.HipY = -27; p.Lean = 12; p.HNX = 12; p.HNY = -24; p.NF = -62; p.FX = 22; p.FY = -4; p.HFX = 4; p.HFY = 14; p.FF = 150; }), (g, r) => Slash(g, new(CX + 4, 112), 70, 60, 0, 218, 306, 14));
        yield return Fxd(Lunge.With(p => p.NF = 14), (g, r) => { Slash(g, new(CX + 10, 116), 84, 62, 0, 226, 398, 24); Puffs(g, CX + 20, 24, 6, 0, 5); Glint2(g, r.TipN, 7, White, GoldC); });
        yield return Fxd(Lunge.With(p => { p.HNY = 10; p.NF = 24; p.HipX = 10; }), (g, r) => Slash(g, new(CX + 10, 116), 85, 63, 0, 300, 408, 17)); yield return Fxd(Lunge.With(p => { p.HNY = 13; p.NF = 30; p.HipX = 10; p.Drag = 3; p.Jaw = 0; }), (g, r) => Slash(g, new(CX + 10, 116), 85, 63, 0, 352, 412, 9, false, true));
        for (int i = 0; i < 4; i++) { int k = i; yield return Lunge.With(p => { p.HipX = 10; p.HNY = 13 - k; p.NF = 30 - k * 2; p.Drag = k == 0 ? 0 : -1; p.Jaw = 0; p.Crest = -10 + k * 5; p.HeadRot = -4 - k * 2; p.TCurl = 14 + k * 3; }); }
        foreach (double q in new[] { .3, .55, .78, .94 }) yield return Mix(Lunge, Stand, q).With(p => { p.Jaw = 0; p.NO = Math.Max(0, .9 - q); p.Drag = 0; p.HipX += 2 * (1 - q); });
        yield return Stand.With(p => p.Crest = 5);
    }

    // ---- glass rain: a high note ---------------------------------------------------------------------------------
    static readonly DubPose Spire = Stand.With(p => { p.HipX = -1; p.HipY = -37; p.Lean = -4; p.HX = 3; p.HY = -17; p.Bow = 1; p.HeadRot = -64; p.Jaw = 2; p.Eye = DubEye.Shut; p.NX = -2; p.FX = 3; p.HNX = -5; p.HNY = -27; p.EN = -1; p.NF = 266; p.NO = 0; p.HFX = -10; p.HFY = -27; p.EF = -1; p.FF = 274; p.FO = 0; p.TDir = 112; p.TCurl = 56; p.TLen = .6; p.Crest = 10; });
    static IEnumerable<DubPose> TeleGlass()
    {
        var draw = Stand.With(p => { p.HipY = -31; p.Lean = 8; p.HX = 8; p.HY = -12; p.HeadRot = 20; p.HNX = -14; p.HNY = 17; p.HFX = 12; p.HFY = 18; p.FF = 70; p.FO = 0; p.Eye = DubEye.Shut; }); yield return Mix(Stand, draw, .7); yield return draw;
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Spire.With(p => { p.HipY -= k == 0 ? 1 : 0; p.HeadRot -= k % 2 * 4; p.Crest = k % 2 * 8; p.Pulse = k * .2; p.Amp = .7; }), (g, r) => { Dots(g, r.Beak, 7 + k * 5 % 18, 5, White, Aqua); Dots(g, r.Beak, 16 + k * 5 % 18, 7, Ultra, Violet); if (k is 3 or 4) Glint2(g, r.TipN, 5, White, Aqua); }); }
    }
    // 16 frames, 1.6 s. He throws a pane down on 1, 5, 9 and 13.
    static IEnumerable<DubPose> GlassRain()
    {
        var call = Spire.With(p => { p.HipY = -33; p.NX = -11; p.FX = 10; p.HeadRot = -44; p.HNX = -25; p.HNY = 4; p.EN = 1; p.NF = 196; p.NO = .8; p.HFX = 25; p.HFY = 4; p.EF = -1; p.FF = -16; p.FO = .8; p.TDir = 128; p.TLen = .8; });
        for (int i = 0; i < 14; i++) { int k = i, h = (k + 3) % 4; bool left = (k + 3) / 4 % 2 == 0; yield return Fxd((h == 0 && k > 0 ? call : h == 1 && k > 0 ? call.With(p => { p.HNY += 5; p.HFY += 5; p.NF -= 10; p.FF += 10; }) : h == 2 && k > 0 ? Mix(call, Spire, .45) : Mix(call, Spire, k == 0 ? 1 : .9)).With(p => { p.Lean += left ? 5 : -5; p.Crest = h == 0 ? 20 : 0; p.Pulse = k * .2; p.Amp = .7; }), (g, r) => { Dots(g, r.Beak, 8 + h * 8, 5, White, Aqua); Dots(g, r.Beak, 20 + h * 8, 7, Ultra, Violet); if (h == 0 && k > 0) for (int j = 0; j < 7; j++) { Pt s = new(CX + (left ? -1 : 1) * (30 + j * 9), 20 + Noise(j, k) / 7.0); Line(g, s, s + new Pt(3, 5), j % 2 == 0 ? White : Aqua, true); Line(g, s + new Pt(1, 0), s + new Pt(4, 5), Ultra, true); } }); }
        yield return Mix(call, Stand, .5).With(p => { p.Jaw = 0; p.HeadRot = -20; p.Eye = DubEye.Shut; }); yield return Mix(call, Stand, .9).With(p => { p.Jaw = 0; p.Crest = 6; });
    }

    // ---- resonance: he is the speaker --------------------------------------------------------------------------------
    static readonly DubPose Cone = Stand.With(p => { p.HipX = -2; p.HipY = -25; p.Lean = -6; p.HX = 5; p.HY = -18; p.HeadRot = 0; p.NX = -25; p.FX = 25; p.KneeN = 1; p.KneeF = -1; p.HNX = 9; p.HNY = 9; p.EN = 1; p.NF = 180; p.NO = 1.32; p.HFX = -4; p.HFY = 9; p.EF = -1; p.FF = 0; p.FO = 1.32; p.FarFront = true; p.TDir = 122; p.TCurl = 66; p.TLen = .62; });
    static IEnumerable<DubPose> TeleResonance()
    {
        yield return Mix(Stand, Cone, .4).With(p => { p.NO = p.FO = .1; p.FarFront = true; }); yield return Mix(Stand, Cone, .85).With(p => { p.NO = p.FO = .5; });
        for (int i = 0; i < 6; i++) { int k = i; yield return Fxd(Cone.With(p => { p.HipY += k == 0 ? 2 : k % 2; p.OffX = k > 2 ? k % 2 : 0; p.NF += k * 6; p.FF += k * 6; p.Pulse = k * .1; p.Crest = k % 2 * 7; }), (g, r) => { Pt c = Geo.Mix(r.HaN, r.HaF, .5); Dots(g, c, 62 - k * 3, 7, Aqua, Ultra, 1, true, k * 5); }); }
    }
    // 16 frames, 1.6 s. Beats on 1 (6%), 6 (38%) and 11 (69%).
    static IEnumerable<DubPose> Resonance()
    {
        for (int i = 0; i < 14; i++)
        {
            int k = i, h = (k + 4) % 5; yield return Fxd(Cone.With(p => { bool hit = h == 0 && k > 0; p.HipY += hit ? 4 : h == 1 ? 2 : h == 4 ? -3 : 0; p.HX += hit ? 4 : 0; p.HeadRot = hit ? 12 : h == 4 ? -12 : 0; p.NF += 36 + k * 12; p.FF += 36 + k * 12; p.HNX += hit ? 5 : h == 4 ? -4 : 0; p.HFX += hit ? 5 : h == 4 ? -4 : 0; p.Crest = hit ? 22 : -6; p.Jaw = hit ? 1 : 0; p.Pulse = k * .1; p.TDir += hit ? 10 : 0; }),
                (g, r) => { if (k == 0) return; Pt c = Geo.Mix(r.HaN, r.HaF, .5); if (h < 4) Ripple(g, c, 52 + h * 17, 9 - h * 1.6, 1, true, h == 3 ? .5 : 0); if (h < 3) Ripple(g, c, 26 + h * 17, 5, 1, true, 0); if (h == 0) { Ball(g, c, 6, GoldC); Ball(g, c, 4.4, White); Puffs(g, CX, 40, 8, 0, 5); } });
        }
        yield return Mix(Cone, Stand, .45).With(p => { p.NO = .4; p.FO = .6; p.FarFront = false; }); yield return Mix(Cone, Stand, .9).With(p => { p.NO = 0; p.FarFront = false; p.Crest = 6; });
    }

    // ---- the drop -----------------------------------------------------------------------------------------------------
    static readonly DubPose Hang = Stand.With(p => { p.HipX = 0; p.HipY = -36; p.Lean = -2; p.HX = 4; p.HY = -15; p.HeadRot = 28; p.Eye = DubEye.Shut; p.NX = -3; p.NY = 0; p.NR = 52; p.FX = 4; p.FY = -5; p.FR = 52; p.HNX = -21; p.HNY = 17; p.EN = 1; p.NF = 142; p.NO = .35; p.HFX = 21; p.HFY = 17; p.EF = -1; p.FF = 38; p.FO = .35; Wheel(p, .42); p.TLen = .98; p.OffY = -24; });
    static IEnumerable<DubPose> TeleTheDrop()
    {
        var low = Stand.With(p => { p.HipY = -27; p.Lean = 14; p.HX = 8; p.HY = -10; p.HeadRot = 30; p.Eye = DubEye.Shut; p.HNX = -16; p.HNY = 16; p.HFX = 16; p.HFY = 18; p.FF = 60; p.FO = 0; p.NX = -11; p.FX = 11; p.TDir = 186; p.TCurl = 10; });
        yield return Mix(Stand, low, .6); yield return low; yield return Mix(low, Hang, .5).With(p => { p.OffY = -4; p.TDir = 240; p.TSpread = 24; p.TW = .4; p.NR = p.FR = 20; }); yield return Hang.With(p => { p.OffY = -12; p.TSpread = 50; p.TW = .8; p.HeadRot = 10; p.HNY = 21; p.HFY = 21; });
        for (int i = 0; i < 9; i++) { int k = i; double b = Sin(k / 9.0); yield return Fxd(Hang.With(p => { p.OffY = -18 - Math.Min(6, k * 2) - b * 1.5; p.HNY += b * 2; p.HFY += b * 2; p.NF += b * 5; p.FF -= b * 5; p.Pulse = -k * .12; p.Amp = .8; p.Crest = b * 8; p.Drag = b * 1.5; }), (g, r) => { double rad = 88 - k * 8; if (rad > 20) Dots(g, r.Chest, rad, 9, k > 5 ? White : Aqua, Ultra, 1, true, k * 7, k > 4 ? 2 : 1); Dots(g, new(CX, Floor - 3), 30 + k % 3 * 6, 6, Ultra, Violet, .12); }); }
    }
    // 25 frames, 2.8 s. In the air to 7, slams on 8 (32%), again on 15 (60%) and 22 (88%).
    static IEnumerable<DubPose> TheDrop()
    {
        var high = Hang.With(p => { Wheel(p); p.TLen = .94; p.OffY = -26; p.HeadRot = -36; p.HNX = -12; p.HNY = -25; p.EN = -1; p.NF = 250; p.NO = .8; p.HFX = 12; p.HFY = -25; p.EF = 1; p.FF = -70; p.FO = .8; p.Amp = 1; });
        yield return Mix(Hang, high, .35).With(p => { p.TSpread = 110; }); yield return Mix(Hang, high, .8).With(p => { p.TSpread = 170; }); for (int i = 0; i < 4; i++) { int k = i; yield return Fxd(high.With(p => { p.OffY -= k == 1 || k == 2 ? 1 : 0; p.Pulse = k * .25; p.Crest = Sin(k / 4.0) * 8; }), (g, r) => { if (k > 0) Dots(g, r.Chest, 80 - k * 16, 8, White, Aqua, 1, false, k * 6, 1); }); }
        // not a sound
        var clench = high.With(p => { p.HipY = -31; p.HNX = -4; p.HNY = -26; p.HFX = 6; p.HFY = -26; p.NF = 262; p.FF = 278; p.NO = p.FO = 0; p.NX = -8; p.NY = -10; p.FX = 9; p.FY = -13; p.NR = p.FR = 24; p.TSpread = 70; p.TLen = .92; p.HeadRot = 4; p.Eye = DubEye.Wide; p.Amp = 0; });
        yield return clench; yield return Fxd(clench.With(p => { p.OffY = -14; p.Jaw = 2; p.TSpread = 40; p.TW = .8; p.Lean = 10; }), (g, r) => Rain(g, CX, 56, 8, 100, 20, 2));
        var rest = Slam.With(p => { p.Jaw = 0; }); var lift = Slam.With(p => { p.HipY = -33; p.Lean = -4; p.HX = 5; p.HY = -16; p.HeadRot = -20; p.NX = -14; p.FX = 13; p.HNX = -14; p.HNY = -24; p.NF = 246; p.NO = .9; p.HFX = 14; p.HFY = -24; p.EF = 1; p.FF = -66; p.FO = .9; p.Jaw = 0; });
        void Boom(Fig g, int k, bool big) { double b = big ? 1.15 : 1; Ripple(g, new(CX, Floor - 2), (56 + k * 21) * b, (16 - k * 2.6) * b, .24, false, k == 3 ? .5 : 0); if (k < 3) Ripple(g, new(CX, Floor - 2), (30 + k * 20) * b, 8 - k, .24, false, 0); if (k < 3) { Puffs(g, CX, 66 + k * 10, 14, k, 12); for (int j = 0; j < 7; j++) { int n = Math.Max(1, (k == 0 ? 9 : k == 1 ? 6 : 3) - j); Bar(g, 184 + j * 9, n); Bar(g, 66 - j * 9, n); } } }
        for (int b = 0; b < 3; b++)
        {
            int beat = b; yield return Fxd(Slam.With(p => { p.HipY += beat; p.TLen = 1; p.TSpread = 190; }), (g, r) => { Boom(g, 0, beat == 2); Feathers(g, new(CX, 100), 6, 80, 0, beat + 40); }); yield return Fxd(rest.With(p => { p.HipY += 2; p.TSpread = 184; p.Pulse = .2; p.HeadRot = 14; }), (g, r) => { Boom(g, 1, beat == 2); Feathers(g, new(CX, 100), 6, 84, 2, beat + 40); });
            if (beat == 2) { yield return Fxd(rest.With(p => { p.HipY += 1; p.Pulse = .4; p.HeadRot = 8; }), (g, r) => { Boom(g, 2, true); Feathers(g, new(CX, 100), 6, 88, 4, beat + 40); }); yield break; }
            yield return Fxd(rest.With(p => { p.Pulse = .4; p.HeadRot = 8; }), (g, r) => { Boom(g, 2, false); Feathers(g, new(CX, 100), 6, 88, 4, beat + 40); }); yield return Fxd(Mix(rest, lift, .4).With(p => { p.Pulse = .6; }), (g, r) => Boom(g, 3, false)); yield return Mix(rest, lift, .85).With(p => p.Pulse = .8); yield return lift.With(p => { p.Pulse = 1; p.HipY -= 1; }); yield return Fxd(Mix(lift, rest, .3).With(p => { p.HNY = -22; p.HFY = -22; p.HeadRot = 0; p.Jaw = 1; }), (g, r) => Rain(g, CX, 50, 30, 110, 12, beat));
        }
    }

    public static IEnumerable<string> Points()
    {
        static string U(Pt p) => FormattableString.Invariant($"({(p.X - DubRig.CX) / 32:0.00}, {(DubRig.Ground - p.Y) / 32:0.00})");
        foreach (var (name, poses) in new[] { ("attack_fan_cut", FanCut()), ("attack_plume_volley", Volley()), ("attack_peacock_drop", Drop()), ("attack_bass_line", BassLine()), ("attack_freeze_frame", Freeze()), ("attack_wub_display", Display()), ("attack_mirror_match", MirrorCut()), ("attack_glass_rain", GlassRain()), ("attack_resonance", Resonance()), ("attack_the_drop", TheDrop()) })
        { int i = 0; foreach (var p in poses) { if (p == null || p.OffY < -200) { yield return $"{name}[{i++}] gone"; continue; } var r = DubRig.Measure(p); yield return $"{name}[{i++}] near fan tip {U(r.TipN)} near hand {U(r.HaN)} far fan tip {U(r.TipF)} far hand {U(r.HaF)} beak {U(r.Beak)}"; } }
    }
}

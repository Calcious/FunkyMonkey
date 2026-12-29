using static CharacterForge.HawkPose;
namespace CharacterForge;

/// <summary>Poses shared by both halves of HawkClips. A class of its own, so they exist before any clip pose is built from them.</summary>
public static class HawkBase
{
    /// <summary>Resting: blade low in front, wings folded like the tails of a long coat.</summary>
    public static readonly HawkPose Stand = new() { HNX = 13, HNY = 21, Sw = 42, SwordFront = true, HFX = 10, HFY = 21, FarOpen = false, NW = 122, NF = -24, NL = 1.02, FW = 112, FF = -16, FL = .9 };
    public static readonly HawkPose Glide = Stand.With(p => { p.HipX = -10; p.HipY = -44; p.Lean = 24; p.HX = 16; p.HY = -74; p.NW = 158; p.NF = -34; p.FW = 150; p.FF = -30; p.Sw = 28; p.HNX = 10; p.HNY = 22; p.HFX = 0; p.HFY = 23; p.Drag = 4; p.Crest = -8; });
    public static readonly HawkPose Air = Stand.With(p => { p.HipX = -5; p.HipY = -52; p.Lean = 12; p.HX = 11; p.HY = -88; p.NX = -13; p.NY = -9; p.NR = 48; p.FX = 3; p.FY = -14; p.FR = 44; p.NW = 196; p.NF = -84; p.NL = .94; p.FW = -16; p.FF = 84; p.FL = .88; p.HNX = 8; p.HNY = 22; p.Sw = 52; p.HFX = 14; p.HFY = 16; p.FarOpen = true; });
    public static readonly HawkPose Cocoon = Stand.With(p => { p.HipX = -1; p.HipY = -38; p.Lean = 0; p.HX = 3; p.HY = -70; p.HeadRot = 12; p.HasSword = false; p.NX = -6; p.FX = 6; p.HNX = 6; p.HNY = 18; p.HFX = -4; p.HFY = 18; p.Wrapped = p.WingFront = p.FarWingFront = true; p.NW = 50; p.NF = 56; p.NL = .98; p.FW = 128; p.FF = -52; p.FL = .98; });
    public static readonly HawkPose Wide = Stand.With(p => { p.HipX = -2; p.HipY = -44; p.Lean = -4; p.HX = 7; p.HY = -80; p.NW = 208; p.NF = -100; p.NL = 1; p.FW = -28; p.FF = 100; p.FL = 1; p.HNX = -14; p.HNY = 18; p.Sw = 128; p.SwordFront = false; p.HFX = 20; p.HFY = 8; p.FarOpen = true; p.CrestOpen = 1; p.Face = HawkFace.Cry; p.Glow = 1; p.NX = -14; p.FX = 13; });
    public static readonly HawkPose Point = Stand.With(p => { p.HipX = -6; p.HipY = -40; p.Lean = -6; p.HX = 4; p.HY = -77; p.HNX = 27; p.HNY = 5; p.Sw = -6; p.HFX = 4; p.HFY = 23; p.NX = -18; p.FX = 14; p.NW = 128; p.NF = -34; p.Glow = .6; });
}

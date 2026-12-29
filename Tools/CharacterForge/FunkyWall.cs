using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Walls and the off-hand. The wall is at his back, on the left: its surface is WallX in the cell, 11 pixels behind his pivot,
/// and no part of him may go through it. The throw uses the far hand; the sword hand is never needed for it.
/// </summary>
public static partial class FunkyClips
{
    public const int WallX = CX - 11;
    public static readonly string[] WallNames = { "wall_hang", "wall_slide", "wall_jump", "throw", "throw_air", "wall_throw" };

    public static PixelCanvas Preview(FunkyLook look, string clip, int frame) => Walls(look).First(c => c.Name == clip).Frames[frame].C;

    static IEnumerable<Clip> Walls(FunkyLook look)
    {
        yield return Render(look, "wall_hang", 8, true, WallHang()); yield return Render(look, "wall_slide", 12, true, WallSlide()); yield return Render(look, "wall_jump", 20, false, WallJump());
        yield return Render(look, "throw", 20, false, Throw()); yield return Render(look, "throw_air", 20, false, ThrowAir());
        yield return Render(look, "wall_throw", 20, false, WallThrow());
    }

    // One sole and one hand flat on the wall, the other arm over the raised knee, the tail pressed down along the stone.
    static readonly FunkyPose Hang = Stand.With(p =>
    {
        p.FarHandOnHilt = false; p.HipX = 5; p.HipY = -34; p.Lean = 8; p.NX = -7.5; p.NY = -23; p.NR = 90; p.FX = 10; p.FY = -4; p.FR = 34; p.KneeN = -1; p.KneeF = -1;
        p.HNX = -10; p.HNY = -11; p.EN = -1; p.PalmN = true; p.Palmed = -90; p.HFX = 12; p.HFY = 14; p.EF = 1; p.Saya = 84; p.Tail = 136; p.Bend = -52; p.Curl = -130; p.HeadX = 3; p.HeadRot = 4;
    });

    // Six frames: he breathes, the free foot swings, the head turns out over the arena.
    static IEnumerable<FunkyPose> WallHang()
    {
        double[] dip = { 0, 1, 1, 1, 0, 0 }, head = { 4, 4, 6, 6, 4, 2 };
        for (int i = 0; i < 6; i++)
        {
            double t = i / 6.0; int k = i;
            yield return Hang.With(p => { p.HipY += dip[k]; p.HNY -= dip[k]; p.HeadRot = head[k]; p.HFY += Sin(t - .1) * 1.5; p.FX += Sin(t) * 3; p.FR += Sin(t - .15) * 10; p.Curl += Sin(t) * 22; p.Lift = -dip[k] * .5; p.Hat = Sin(t) * 1.5; });
        }
    }

    // Both heels and the palm brake; the wind of the fall takes the hat, the hems and the tail.
    static IEnumerable<FunkyPose> WallSlide()
    {
        for (int i = 0; i < 4; i++)
        {
            double t = i / 4.0; int k = i;
            yield return Hang.With(p =>
            {
                p.HipX = 7; p.HipY = -22 + k % 2; p.Lean = 16; p.NX = -7.5; p.NY = -12; p.FX = -7.5; p.FY = -5; p.NR = p.FR = 90; p.HNX = -13; p.HNY = -17; p.Saya = 68; p.HFX = 23; p.HFY = -3 + Sin(t) * 3; p.EF = -1;
                p.Lift = 10 + Sin(t) * 3; p.HatY = 3.5 + Sin(t + .2) * 1.5; p.Hat = -9 + Cos(t) * 3; p.HeadRot = 10; p.Tail = 250; p.Bend = 30 + Sin(t) * 10; p.Curl = 30 + Cos(t) * 40;
            });
        }
    }

    // 6 frames, 0.3 s: folded against the wall, then one long line to the right.
    static IEnumerable<FunkyPose> WallJump()
    {
        var coil = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = 9; p.HipY = -24; p.Lean = 50; p.NX = -7.5; p.NY = -22; p.NR = 90; p.FX = -7.5; p.FY = -8; p.FR = 90; p.HNX = -14; p.HNY = 4; p.EN = 1; p.HFX = 13; p.HFY = 14; p.EF = 1; p.HeadRot = -34; p.Saya = 95; p.Tail = 235; p.Bend = 40; p.Curl = 60; p.Hat = 4; p.Face = FunkyFace.Smirk; });
        var line = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = 2; p.HipY = -34; p.Lean = 58; Legs(p, -27, 14, -21, 22, 70, 62); p.HNX = -17; p.HNY = 9; p.EN = 1; p.HFX = 24; p.HFY = -4; p.PalmF = true; p.Palmed = -10; p.EF = -1; p.HeadRot = -36; p.Drag = 9; p.Lift = 3; p.HatY = 2; p.Hat = -8; p.Saya = 10; p.Tail = 172; p.Bend = 15; p.Curl = 25; p.Face = FunkyFace.Smirk; });
        yield return coil;
        yield return FunkyPose.Mix(coil, line, .55).With(p => { p.NX = -7.5; p.NY = -13; p.FX = -6; p.FY = -3; p.NR = p.FR = 80; });
        yield return line;
        yield return line.With(p => { p.HNX -= 1; p.Drag = 11; p.Tail += 6; p.HatY = 3; });
        yield return FunkyPose.Mix(line, Spread, .4);
        yield return FunkyPose.Mix(line, Spread, .8);
    }

    // 4 frames, 0.2 s: the throw is out on the second one.
    static IEnumerable<FunkyPose> Throw()
    {
        var a = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = -7; p.Lean = -4; p.HFX = -2; p.HFY = -20; p.EF = 1; p.HNX = 4; p.HNY = 16; p.HeadRot = 6; p.Tail = 175; p.Bend = 60; });
        yield return a;
        var b = Stand.With(p => { p.FarHandOnHilt = false; p.HipX = 3; p.HipY = -26; p.Lean = 26; p.FX = 15; p.HFX = 24; p.HFY = -1; p.PalmF = true; p.EF = -1; p.HNX = -14; p.HNY = 12; p.EN = 1; p.HeadRot = -12; p.Hat = -5; p.Drag = 5; p.Tail = 195; p.Bend = 40; p.Curl = 60; p.Face = FunkyFace.Smirk; });
        yield return b;
        yield return b.With(p => { p.HFX = 21; p.HFY = 9; p.Lean = 30; p.PalmF = false; p.Drag = 2; p.Hat = 2; p.Bend = 65; });
        yield return FunkyPose.Mix(b, Stand, .7).With(p => { p.PalmF = false; p.HFX = 14; p.HFY = 13; });
    }
    static IEnumerable<FunkyPose> ThrowAir()
    {
        var air = Spread.With(p => { p.HNX = -18; p.HNY = 2; p.Lift = 5; });
        yield return air.With(p => { p.Lean = 0; p.HFX = -2; p.HFY = -20; p.EF = 1; p.HeadRot = 10; });
        var b = air.With(p => { p.Lean = 30; p.HFX = 24; p.HFY = -1; p.PalmF = true; p.HeadRot = -14; p.Drag = 5; p.Face = FunkyFace.Smirk; });
        yield return b;
        yield return b.With(p => { p.HFX = 21; p.HFY = 9; p.PalmF = false; p.Drag = 2; });
        yield return FunkyPose.Mix(b, Spread, .6).With(p => { p.PalmF = false; p.HFX = 17; p.HFY = -3; });
    }
    // Hanging on: hand, foot and tail stay where they are, only the free arm throws. In the air clip his leg would stand in the wall.
    static IEnumerable<FunkyPose> WallThrow()
    {
        yield return Hang.With(p => { p.HFX = -2; p.HFY = -19; p.EF = 1; p.HeadRot = 10; });
        var b = Hang.With(p => { p.HFX = 24; p.HFY = -2; p.PalmF = true; p.PalmN = false; p.EF = -1; p.Lean = 12; p.HNX = -12; p.HNY = -12; p.HeadRot = -4; p.Hat = -4; p.Face = FunkyFace.Smirk; });
        yield return b;
        yield return b.With(p => { p.HFX = 21; p.HFY = 8; p.PalmF = false; });
        yield return Hang;
    }
}

using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// His balance is broken: 20 frames at 14 per second, 1.43 s, played once. Rubber knees, hat over the eyes, arms going round like a mill,
/// the sword nearly gone, and stars round his head for as long as he can do nothing. The stars leave when he has himself back, and he ends in the idle pose.
/// </summary>
public static partial class FunkyClips
{
    static readonly Stamp DizzyStar = Bit(3.5, 3.5, "...Y...", "...y...", ".yyYyy.", "YyYYYyY", "..yyy..", ".yy.yy.", ".y...y."), DizzySmall = Bit(2.5, 2.5, "..Y..", ".yYy.", "YYYYY", ".yYy.", "..y.."),
        DizzyNote = Bit(3, 4, "..mmmm", "..m..m", "..m..m", "..m..m", ".mm.mm", "wmmwmm", ".m..m.");

    static IEnumerable<FunkyPose> Dizzy()
    {
        // three stars and a note on a flat ring round the hat: the far half is painted before him, the near half on top of him
        FunkyPose Stars(FunkyPose p, int k, double size = 1)
        {
            void Ring(Fig g, FunkyRig r, bool near)
            {
                Pt c = r.HatSeat.Item1 + new Pt(0, -8);
                for (int i = 0; i < 4; i++)
                {
                    double a = k * 31 + i * 90; Pt o = new(Cos(a / 360) * 27 * size, Sin(a / 360) * 7 * size + Cos(a / 360) * 3); if (Sin(a / 360) >= 0 != near) continue;
                    g.Stamp(i == 2 ? DizzyNote : near && size > .8 ? DizzyStar : DizzySmall, c + o, 0, Mat.Fx, FunkyLook.Ink);
                }
            }
            return Fx(p, (g, r) => Ring(g, r, true), (g, r) => Ring(g, r, false));
        }
        // knocked upright, hat jumps
        yield return Rdy(p => { p.HipX = -5; p.HipY = -26; p.Lean = -14; Feet(p, -14, 0, 0, 12, 5, -24); p.HNX = 17; p.HNY = -8; p.Sword = -70; p.HFX = 14; p.HFY = -12; p.EF = -1; p.PalmF = true; p.HeadRot = -14; p.HatY = 7; p.Hat = -10; p.Lift = 4; p.Tail = 200; p.Bend = 10; p.Curl = 40; p.Face = FunkyFace.Hurt; });
        yield return Stars(Rdy(p => { p.HipX = -8; p.HipY = -21; p.Lean = -22; Feet(p, -16, 0, 0, 6, 0, 0); p.HNX = 19; p.HNY = -2; p.Sword = -40; p.HFX = 10; p.HFY = -18; p.EF = -1; p.PalmF = true; p.HeadRot = 4; p.HatY = -1; p.Hat = 6; p.Drag = -4; p.Lift = 2; p.Tail = 150; p.Bend = 0; p.Curl = 60; p.Face = FunkyFace.Hurt; }), 1, .7);
        // the mill: he sways, the arms go round the other way, the knees give in turn
        for (int i = 2; i < 16; i++)
        {
            int k = i; double sway = Math.Sin((k - 2) * 52 * Math.PI / 180 - 1), give = Math.Abs(Math.Cos((k - 2) * 52 * Math.PI / 180 - 1)), fade = k > 13 ? .55 : 1; bool slip = k is 8 or 9 or 10 or 11;
            yield return Stars(Rdy(p =>
            {
                p.HipX = -2 - sway * 6 * fade; p.HipY = -23 + give * 5; p.Lean = 1 + sway * 31 * fade; p.HeadRot = -sway * 16; p.Hat = 13 + sway * 7; p.HatY = -4;
                Feet(p, -11 + (sway < -.4 ? -4 : 0), sway > .5 ? 4 : 0, sway > .5 ? 22 : 0, 10 + (sway > .4 ? 4 : 0), sway < -.5 ? 5 : 0, sway < -.5 ? -22 : 0);
                p.KneeN = k / 2 % 2 == 0 ? 1 : -1; p.KneeF = k / 2 % 2 == 0 ? -1 : 1;
                Pt n = Dir(k * 64, 21), f = Dir(k * 64 + 170, 22); p.HNX = n.X; p.HNY = n.Y; p.EN = n.X < 0 ? -1 : 1; p.Sword = k * 64 + 30 - sway * 30; p.SwordFront = n.X > -4; p.HFX = f.X; p.HFY = f.Y; p.EF = f.X < 0 ? 1 : -1; p.PalmF = true; p.Palmed = k * 64 + 170;
                if (slip)
                {
                    // it slides out of his fingers, hops, and both hands snatch at it
                    double[] y = { 6, -4, -13, 6 }, a = { 62, 82, -20, 70 }; int j = k - 8; p.HNX = j == 1 ? 21 : 17 - j; p.HNY = y[j]; p.EN = 1; p.Sword = a[j]; p.SwordFront = true; p.PalmN = j is 1 or 2; p.HFX = j == 3 ? 9 : 15; p.HFY = y[j] + (j == 3 ? 1 : 9); p.EF = 1; p.Palmed = -50;
                }
                p.Drag = -sway * 5; p.Lift = give * 2; p.Tail = 185 + sway * 32; p.Bend = 30 - sway * 60; p.Curl = 90 + sway * 60; p.Face = slip ? FunkyFace.Hurt : FunkyFace.Tongue;
            }), k, k > 13 ? .75 : 1);
        }
        // shakes it off, sword away, hat straight
        yield return Rdy(p => { p.HipX = -5; p.HipY = -23; p.Lean = 14; Feet(p, -12, 0, 0, 10, 0, 0); p.HNX = 8; p.HNY = 13; p.Sword = 50; p.HFX = 11; p.HFY = -12; p.EF = -1; p.HeadRot = 14; p.Hat = 10; p.HatY = -2; p.Tail = 170; p.Bend = 60; p.Curl = 120; p.Face = FunkyFace.Hurt; });
        yield return Rdy(p => { p.HipX = -4; p.HipY = -25; p.Lean = 10; Feet(p, -11, 0, 0, 9, 0, 0); p.HNX = -3; p.HNY = 14; p.Sword = 158; p.Blade = .6; p.SwordFront = false; p.HFX = 13; p.HFY = -16; p.EF = -1; p.HeadRot = -10; p.Hat = -7; p.HatY = 2; p.Tail = 168; p.Bend = 70; p.Curl = 140; p.Face = FunkyFace.Sly; });
        yield return Stand.With(p => { p.HipY = -27; p.Lean = 11; p.FarHandOnHilt = false; p.HFX = 14; p.HFY = 2; p.EF = -1; p.Hat = 3; p.HatY = 1; p.HeadRot = 4; });
        yield return Stand.With(p => { p.HipY = -28.5; });
    }
}

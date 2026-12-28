using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>Ground contact. Tones sit between cream and teal so dust stays behind the action in value.</summary>
public static class Dust
{
    static readonly Rgba L = Rgba.Hex("D8CDB0"), M = Rgba.Hex("8FA595"), D = Rgba.Hex("47706A");

    public static IEnumerable<Effect> All()
    {
        // Dodge: a long low trail left behind; Funky exits to the right.
        yield return Effect.Make("dust_dodge", 96, 36, 7, 18, (c, i, t) =>
        {
            Cloud(c, Enumerable.Range(0, 11).Select(k =>
            {
                double q = Math.Clamp((t + .12 - k * .02) / 1.05, 0, 1), r = (2.5 + k * .35 + Hash(k, 2) * 3.5) * Math.Sin(Math.PI * (.3 + q * .7));
                return (14 + k * 7 - q * 6 + Hash(k, 6) * 4, 33 - r * .6 - q * (3 + Hash(k, 5) * 9), r);
            }), L, M, D);
            for (int k = 0; k < 4; k++) if (i < 4) c.Rect(16 + k * 9 + i * 4, 10 + k * 5, (int)(30 * (1 - t) + k * 4), 1, k % 2 == 0 ? L : M);
        }, pivotX: 80, pivotY: 2);

        // Kick: a low spray behind the pushing foot. He leaves to the right.
        yield return Effect.Make("dust_kick", 72, 40, 7, 20, (c, i, t) =>
        {
            Cloud(c, Enumerable.Range(0, 8).Select(k =>
            {
                double far = Hash(k, 61), r = (3 + (1 - far) * 4.5) * Math.Sin(Math.PI * (.35 + t * .65));
                return (58 - 6 * (1 - far) - Out(t) * (10 + far * 36), 37 - r * .6 - Out(t) * (2 + Hash(k, 62) * 15), r);
            }), L, M, D);
            if (i < 4) for (int k = 0; k < 4; k++) c.Line(new Pt(52 - i * 6 - k * 3, 34 - k * 4 - i), new Pt(40 - i * 8 - k * 5, 31 - k * 6 - i * 2), k % 2 == 0 ? L : M);
        }, pivotX: 60, pivotY: 2);

        yield return Effect.Make("dust_jump", 56, 28, 6, 20, (c, i, t) =>
        {
            Cloud(c, Sides(3).Select(p =>
            {
                double r = (5.5 - p.k * 1.1 + Hash(p.k, 3 + p.s) * 1.5) * Math.Sin(Math.PI * (.35 + t * .65));
                return (28 + p.s * (4 + p.k * 5 + Out(t) * 9), 26 - r * .6 - t * (2 - p.k) * 4, r);
            }), L, M, D);
            if (i < 3) for (int k = -1; k <= 1; k++) c.Rect(28 + k * 6, 6 + i * 3 + Math.Abs(k) * 4, 1, 9 - i * 2, L);
        }, pivotY: 2);

        yield return Effect.Make("dust_land", 96, 28, 7, 20, (c, i, t) =>
        {
            Cloud(c, Sides(4).Select(p =>
            {
                double r = (5 + Hash(p.k, 23 + p.s) * 3.5) * Math.Sin(Math.PI * (.32 + t * .68));
                return (48 + p.s * (5 + p.k * 4 + Out(t) * (12 + p.k * 5)), 26 - r * .55 - Math.Sin(t * Math.PI) * p.k * 1.8, r);
            }), L, M, D);
            if (i < 3) c.Rect(48 - 14 - i * 10, 25, 28 + i * 20, 1, L);
        }, pivotY: 2);

        yield return Effect.Make("dust_step", 20, 14, 4, 16, (c, i, t) =>
        { double r = 3.4 * Math.Sin(Math.PI * (.4 + t * .6)); Cloud(c, [(11 - t * 3, 12 - r * .7 - t * 3, r), (6 - t * 3, 12.5 - r * .4, r * .6)], L, M, D); }, pivotY: 1);

        // Boss slam: wide ground wave with thrown rock.
        yield return Effect.Make("dust_slam", 192, 72, 9, 18, (c, i, t) =>
        {
            Cloud(c, Sides(8).Select(p =>
            {
                double r = (6 + Hash(p.k, 31 + p.s) * 8) * Math.Sin(Math.PI * (.3 + t * .7));
                return (96 + p.s * (4 + p.k * 6 + Out(t) * (12 + p.k * 4)), 69 - r * .6 - Math.Sin(t * Math.PI) * Hash(p.k, 37 + p.s) * 16, r);
            }), L, M, D);
            for (int k = 0; k < 12; k++)
            {
                double x = 96 + (Hash(k, 41) - .5) * 150 * Out(t), y = 68 - (54 + Hash(k, 42) * 60) * t + 108 * t * t; if (y > 69) continue;
                c.Rect((int)x, (int)y, 3 + k % 3, 3 + k % 2, k % 2 == 0 ? D : CorePalette.Iron); c.Rect((int)x, (int)y, 3 + k % 3, 1, M);
            }
        }, pivotY: 3);
    }

    static IEnumerable<(int s, int k)> Sides(int n) => from s in new[] { -1, 1 } from k in Enumerable.Range(0, n) select (s, k);
}

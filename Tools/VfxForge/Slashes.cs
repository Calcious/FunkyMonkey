using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>One recognisable shape per Funky move: a flat line, claws, a banana, a whirl, a delayed cut.</summary>
public static class Slashes
{
    static readonly Rgba[] Hot = [Cream, Gold, Magenta, Magenta, Plum], Pink = [Cream, Magenta, Magenta, Plum], Banana = [Cream, Gold, Gold, Gold, Orange, Magenta];

    public static IEnumerable<Effect> All()
    {
        // Quick Draw: low, wide, almost straight. The fastest read in the set.
        yield return Effect.Make("slash_quick_draw", 112, 64, 5, 24, (c, i, _) =>
        {
            double[] head = [-15, 58, 70, 76, 80], tail = [-150, -165, -120, -60, 0], er = [0, 0, .25, .55, .8], th = [8, 21, 17, 11, 6];
            Smear(c, 48, 30, 60, 20, -8, tail[i], head[i], th[i], Pink, er[i], 3);
            if (i is 1 or 2) { Spike(c, new Pt(97, 26), -12, 0, 13 - i * 3, 5, Cream); Spike(c, new Pt(97, 26), 168, 0, 9, 3, Gold); }
        }, pivotX: 44, pivotY: 32);

        // Rake: three parallel tines. The second cut mirrors the first.
        yield return Rake("slash_rake_a", false);
        yield return Rake("slash_rake_b", true);

        // Banana Boogie: fat golden crescent falling over the front.
        yield return Effect.Make("slash_banana_boogie", 128, 128, 6, 20, (c, i, _) =>
        {
            double[] tail = [-165, -150, -128, -80, -40, 0], head = [-70, 48, 66, 72, 76, 80], er = [0, 0, .12, .42, .68, .9], th = [12, 27, 25, 17, 10, 5];
            Smear(c, 58, 66, 58, 60, 0, tail[i], head[i], th[i], Banana, er[i], 11);
            if (i is 1 or 2) { Pt tip = new Pt(58, 66) + new Pt(55, 0).Rotate(head[i]); Star(c, tip.X, tip.Y, 11 - i * 2, Cream, Gold); }
            if (i >= 2) for (int k = 0; k < 6; k++)
                Diamond(c, 74 + Hash(k, 5) * 44, 104 + Hash(k, 9) * 10 - (i - 2) * (3 + Hash(k, 2) * 6), i < 4 ? 1 : 0, k % 2 == 0 ? Gold : Magenta);
        }, pivotX: 58, pivotY: 62);

        // Funky Cyclone: two stacked rings of spinning blades; loops cleanly on frames 1-6.
        yield return Effect.Make("slash_cyclone", 144, 88, 8, 20, (c, i, _) =>
        {
            double spin = i * 60; bool end = i >= 6; double er = i == 6 ? .45 : i == 7 ? .8 : 0, th = i == 0 ? 6 : end ? 7 : 12;
            for (int k = 0; k < 2; k++)
            {
                Smear(c, 72, 56, i == 0 ? 46 : 58, i == 0 ? 14 : 18, 0, spin + k * 180 - 130, spin + k * 180 + 20, th, Hot, er, 5 + k);
                Smear(c, 72, 28, i == 0 ? 32 : 44, i == 0 ? 10 : 13, 0, spin + k * 180 - 40, spin + k * 180 + 85, th * .75, Banana, er, 9 + k);
            }
            for (int k = 0; k < 5; k++)
            {
                double a = (spin * 1.0 + k * 72) * Math.PI / 180;
                Diamond(c, 72 + Math.Cos(a) * 52, 42 + Math.Sin(a) * 11 - k * 3, end ? 0 : 1, k % 2 == 0 ? Magenta : Cream);
            }
        });

        // Execution: a hairline (held by hitstop), then the cut opens and falls apart as petals.
        yield return Effect.Make("slash_execution", 160, 72, 8, 20, (c, f, _) =>
        {
            int i = f + 1; Pt mid = new(80, 36); const double tilt = -7;
            double[] open = [0, 0, 26, 18, 11, 6, 2, 0, 0];
            if (i < 2) { Spike(c, mid, tilt, 0, 76, 2.2, Cream); Spike(c, mid, tilt + 180, 0, 76, 2.2, Cream); }
            if (open[i] > 0)
            {
                Lens(c, mid, tilt, 74, open[i], i < 4 ? Magenta : Plum);
                Lens(c, mid, tilt, 68, open[i] * .68, i < 4 ? Gold : Magenta);
                Lens(c, mid, tilt, 62, open[i] * .4, Cream);
            }
            if (i == 2) { Star(c, mid.X, mid.Y, 30, Cream, Gold); }
            if (i >= 3) for (int k = 0; k < 18; k++)
            {
                double s = Hash(k, 21) * 2 - 1, life = (i - 3) / 5.0;
                if (life > .55 + Hash(k, 4) * .5) continue;
                Pt p = mid + new Pt(s * 66, 0).Rotate(tilt) + new Pt(life * 10 * (Hash(k, 8) - .3), (Hash(k, 6) - .5) * 14 * (1 + life) + life * life * 26);
                Petal(c, p, Hash(k, 3) * 180 + life * 200, i < 6 ? 4 : 3, k % 3 == 0 ? Gold : k % 3 == 1 ? Magenta : Cream);
            }
        }, pivotX: 32);

        // Finishing blow: ink-poster cross flare behind the target.
        yield return Effect.Make("finisher_flash", 320, 160, 7, 18, (c, i, _) =>
        {
            Pt m = new(160, 80);
            double[] len = [90, 158, 150, 128, 100, 70, 40], w = [26, 44, 30, 19, 11, 6, 3];
            for (int k = 0; k < 14; k++)
            {
                double a = k * 360.0 / 14 + Hash(k, 12) * 14, l = 34 + Hash(k, 13) * 42;
                Spike(c, m, a, i * 9, l * (i < 2 ? 1 : 1 - (i - 1) * .16), i < 3 ? 9 : 5, k % 2 == 0 ? Magenta : i < 4 ? Gold : Plum);
            }
            Cross(c, m, len[i], w[i], Magenta); Cross(c, m, len[i] * .92, w[i] * .66, Gold); Cross(c, m, len[i] * .82, w[i] * .36, Cream);
        }).With(unscaled: true, reducedStart: 3);
    }

    static Effect Rake(string name, bool up) => Effect.Make(name, 96, 96, 5, 24, (c, i, _) =>
    {
        double[] tail = [-88, -84, -58, -20, 10], head = [-30, 62, 72, 76, 80], er = [0, 0, .25, .55, .82];
        var f = new PixelCanvas(96, 96);
        for (int k = 0; k < 3; k++) // tines step back like fingers
            Smear(f, 26 - k * 9, 48 + (k - 1) * 3, 64 - k * 3, 46, 0, tail[i] - k * 5, head[i] - k * 7, (i == 1 ? 13 : 10) - k * 2, k == 1 ? Banana : Pink, er[i], 15 + k);
        for (int y = 0; y < 96; y++) for (int x = 0; x < 96; x++) c.Set(x, up ? 95 - y : y, f.Get(x, y));
    }, pivotX: 28);

    static void Lens(PixelCanvas c, Pt m, double tilt, double half, double w, Rgba col)
    {
        Pt d = new Pt(1, 0).Rotate(tilt), n = new Pt(0, 1).Rotate(tilt);
        c.Poly([m - d * half, m - d * (half * .3) - n * (w * .32), m - n * (w / 2), m + d * (half * .3) - n * (w * .32),
            m + d * half, m + d * (half * .3) + n * (w * .32), m + n * (w / 2), m - d * (half * .3) + n * (w * .32)], col);
    }

    static void Cross(PixelCanvas c, Pt m, double len, double w, Rgba col)
    {
        Lens(c, m, -7, len, w, col); Lens(c, m, 83, len * .48, w * .7, col);
    }

    static void Petal(PixelCanvas c, Pt p, double deg, double r, Rgba col) => c.Ellipse(p, r, Math.Max(.9, r * .42), col, deg);

    public static void Star(PixelCanvas c, double x, double y, double r, Rgba inner, Rgba outer)
    {
        Pt p = new(x, y);
        foreach (var (len, w, col) in new[] { (r, r * .42, outer), (r * .72, r * .28, inner) })
            for (int k = 0; k < 4; k++) Spike(c, p, k * 90, 0, len * (k % 2 == 0 ? 1 : .8), w, col);
        Diamond(c, x, y, (int)(r * .2), inner);
    }
}

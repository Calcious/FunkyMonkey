using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// One recognisable shape per Funky move, growing from Opener to Closer: a flat flick, claws, a banana, a whirl, a delayed cut.
/// Every sweep has four parts: cream cutting edge, gold and magenta trail, a lagging after-swish, and speed lines.
/// Pivots are Funky's own axis, and the bright edge ends where the hit window in StartingMoves.cs ends.
/// </summary>
public static class Slashes
{
    static readonly Rgba[] Pink = [Cream, Cream, Magenta, Magenta, Plum], Claw = [Cream, Gold, Magenta, Plum],
        Banana = [Cream, Cream, Gold, Gold, Gold, Orange, Magenta], Whirl = [Cream, Cream, Gold, Magenta, Magenta, Plum], Echo = [Magenta, Plum];

    public static IEnumerable<Effect> All()
    {
        // Quick Draw, hit window x 5..59 px: low, wide, almost straight. The fastest read in the set.
        yield return Effect.Make("slash_quick_draw", 144, 72, 7, 26, (c, i, _) =>
        {
            double[] head = [-15, 56, 68, 74, 78, 82, 84], tail = [-150, -172, -128, -70, -20, 10, 40], er = [0, 0, .2, .45, .65, .8, .9], th = [10, 26, 22, 15, 9, 6, 4];
            Swing(c, 58, 34, 66, 23, -8, tail[i], head[i], th[i], Pink, er[i], 3, i);
            if (i is 1 or 2) Star(c, 118, 31, 15 - i * 4, Cream, Gold);
            if (i is >= 1 and <= 4) for (int k = 0; k < 4; k++) c.Rect(18 + k * 13 + i * 9, 50 + k * 4, 34 - i * 6 - k * 3, 1, k % 2 == 0 ? Cream : Magenta);
        }, pivotX: 58, pivotY: 36);

        // Rake, x 5..64 px: three tines. The second cut mirrors the first and is a little larger.
        yield return Rake("slash_rake_a", false, 0);
        yield return Rake("slash_rake_b", true, 4);

        // Banana Boogie, x 3..57 px: a somersault, so the crescent starts behind him and rolls right over the top.
        yield return Effect.Make("slash_banana_boogie", 160, 160, 8, 22, (c, i, _) =>
        {
            double[] tail = [-215, -212, -178, -118, -70, -30, 5, 30], head = [-110, 44, 62, 70, 74, 78, 82, 84], er = [0, 0, .08, .3, .5, .68, .82, .92], th = [14, 34, 33, 25, 17, 11, 7, 4];
            Swing(c, 76, 80, 66, 68, 0, tail[i], head[i], th[i], Banana, er[i], 11, i);
            if (i is 1 or 2) { Pt tip = new Pt(76, 80) + new Pt(62, 0).Rotate(head[i]); Star(c, tip.X, tip.Y, 19 - i * 4, Cream, Gold); }
            if (i >= 2) for (int k = 0; k < 12; k++) // peel flying off the front
            {
                double t = (i - 2) / 5.0; if (t > .5 + Hash(k, 8) * .6) continue;
                Diamond(c, 100 + Hash(k, 5) * 36 + t * 14, 132 - Math.Sin(t * 3) * (10 + Hash(k, 2) * 26) + t * t * 18, t < .4 ? 2 : 1, k % 3 == 0 ? Cream : k % 3 == 1 ? Gold : Magenta);
            }
        }, pivotX: 76, pivotY: 76);

        // Funky Cyclone, x -54..54 px: handstand with the blade in his feet, so the widest ring sits at blade height, smaller ones above and below.
        yield return Effect.Make("slash_cyclone", 160, 112, 11, 22, (c, i, _) =>
        {
            double spin = i * 62; bool wind = i == 0; double er = i < 8 ? 0 : (i - 7) * .3, k0 = wind ? .75 : 1;
            for (int ring = 0; ring < 4; ring++)
            {
                double rx = new[] { 62, 38, 40, 22 }[ring] * k0, ry = new[] { 17, 11, 11, 6 }[ring] * k0, y = new[] { 52, 31, 72, 88 }[ring], th = new[] { 26, 12, 9, 5 }[ring] * (wind ? .5 : 1);
                for (int k = 0; k < 2; k++)
                {
                    double a = spin + k * 180 - ring * 48;
                    Smear(c, 80, y, rx, ry, -4, a - 150, a + 14, th, ring == 0 ? Whirl : ring == 1 ? Banana : Echo, er, 5 + k + ring);
                    if (ring == 0 && !wind) Smear(c, 80, y, rx + 9, ry + 5, -4, a - 120, a - 40, 2.5, Echo, er, 21 + k);
                }
            }
            if (!wind && i < 9) { double a = spin * Math.PI / 180; Star(c, 80 + Math.Cos(a) * 60, 52 + Math.Sin(a) * 15, 8, Cream, Gold); }
            for (int k = 0; k < 9; k++) // grit dragged up the funnel
            {
                double up = Mod(k / 9.0 + i * .09, 1), a = (spin * 1.3 + k * 40) * Math.PI / 180, r = 18 + up * 46;
                if (er < .5) Diamond(c, 80 + Math.Cos(a) * r, 94 - up * 66 + Math.Sin(a) * r * .25, k % 3 == 0 ? 1 : 0, k % 3 == 0 ? Gold : k % 3 == 1 ? Magenta : Cream);
            }
        }, pivotX: 80, pivotY: 49);

        // Execution, x 0..96 px: a hairline (held by hitstop), then the cut opens, echoes twice and falls apart as petals.
        yield return Effect.Make("slash_execution", 208, 112, 10, 20, (c, i, _) =>
        {
            Pt mid = new(104, 56); const double tilt = -7; double[] open = [0, 42, 31, 20, 12, 7, 3, 0, 0, 0];
            if (i == 0) { Lens(c, mid, tilt, 100, 3, Gold); Lens(c, mid, tilt, 92, 1.6, Cream); return; }
            foreach (int s in new[] { -1, 1 }) // echoes slide apart above and below
            {
                double gap = 9 + i * 5; if (i > 6) break;
                Lens(c, mid + new Pt(0, s * gap).Rotate(tilt) + new Pt(s * i * 4, 0), tilt, 70 - i * 7, Math.Max(1.4, 7 - i), i < 4 ? Magenta : Plum);
            }
            if (open[i] > 0)
            {
                Lens(c, mid, tilt, 98, open[i], i < 5 ? Magenta : Plum); Lens(c, mid, tilt, 90, open[i] * .7, i < 5 ? Gold : Magenta); Lens(c, mid, tilt, 82, open[i] * .44, Cream);
            }
            if (i <= 2) Star(c, mid.X, mid.Y, 58 - i * 16, Cream, Gold);
            if (i >= 2) for (int k = 0; k < 30; k++)
            {
                double s = Hash(k, 21) * 2 - 1, life = (i - 2) / 7.0; if (life > .5 + Hash(k, 4) * .55) continue;
                Pt p = mid + new Pt(s * 88, 0).Rotate(tilt) + new Pt(life * 16 * (Hash(k, 8) - .3), (Hash(k, 6) - .5) * 30 * (1 + life) + life * life * 34);
                Petal(c, p, Hash(k, 3) * 180 + life * 260, i < 6 ? 4.6 : 3.2, k % 3 == 0 ? Gold : k % 3 == 1 ? Magenta : Cream);
            }
        }, pivotX: 56);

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

    /// <summary>A full swing: lagging after-swish inside and outside the main blade, the blade itself, then curved speed lines.</summary>
    public static void Swing(PixelCanvas c, double cx, double cy, double rx, double ry, double tilt, double tail, double head, double thick, Rgba[] ramp, double erode, int seed, int frame, Rgba[] echo = null)
    {
        echo ??= Echo;
        if (frame > 0)
        {
            double lag = 16 + frame * 7, late = Math.Min(.92, erode * .8 + .1);
            Smear(c, cx, cy, rx * .80, ry * .80, tilt, tail - 6, head - lag, thick * .42, echo, late, seed + 31);
            Smear(c, cx, cy, rx + 6, ry + 4, tilt, tail - 4, head - lag * 1.5, Math.Max(2, thick * .2), echo, late, seed + 37);
        }
        Smear(c, cx, cy, rx, ry, tilt, tail, head, thick, ramp, erode, seed);
        if (frame is 0 or > 4) return;
        for (int k = 0; k < 6; k++)
        {
            double at = head - 20 - Hash(k, seed + 3) * 120 + frame * 9, grow = 1.05 + Hash(k, seed + 5) * .12;
            Smear(c, cx, cy, rx * grow, ry * grow, tilt, at, at + 26 - frame * 4, 1.3, [k % 2 == 0 ? ramp[0] : echo[0]]);
        }
    }

    static Effect Rake(string name, bool up, int grow) => Effect.Make(name, 128, 128, 7, 26, (c, i, _) =>
    {
        double[] tail = [-100, -98, -74, -36, -4, 24, 44], head = [-30, 60, 70, 75, 79, 82, 84], er = [0, 0, .18, .42, .62, .78, .9];
        var f = new PixelCanvas(128, 128);
        for (int k = 0; k < 3; k++) // tines step back like fingers
        {
            double cx = 36 - k * 12, cy = 64 + (k - 1) * 4, rx = 70 + grow - k * 4, ry = 52 + grow - k * 2;
            if (i > 0) Smear(f, cx, cy, rx + 4, ry + 3, 0, tail[i], head[i] - 22 - i * 6, 2, Echo, er[i], 40 + k);
            Smear(f, cx, cy, rx, ry, 0, tail[i] - k * 5, head[i] - k * 8, (i == 1 ? 17 : 13) - k * 2, k == 1 ? Banana : Claw, er[i], 15 + k);
            if (i is 1 or 2) { Pt tip = new Pt(cx, cy) + new Pt((rx - 3) * Math.Cos((head[i] - k * 8) * Math.PI / 180), (ry - 3) * Math.Sin((head[i] - k * 8) * Math.PI / 180)); Star(f, tip.X, tip.Y, 9 - i * 2, Cream, Gold); }
        }
        for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++) c.Set(x, up ? 127 - y : y, f.Get(x, y));
    }, pivotX: 40);

    public static void Lens(PixelCanvas c, Pt m, double tilt, double half, double w, Rgba col)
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

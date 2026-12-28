using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>Contact, defense, healing, death and act-change effects.</summary>
public static class Impacts
{
    public static IEnumerable<Effect> All()
    {
        // Clean hits, from smallest to largest. Later combo steps stack sparks, chips, a ring and the cut line on top.
        yield return Effect.Make("hit_light", 80, 80, 6, 24, (c, i, _) => { Burst(c, 40, 40, i, 6, 8, 36, 11, 31); if (i < 3) Slashes.Star(c, 40, 40, 34 - i * 9, Cream, Gold); }).With(unscaled: true, reducedStart: 2);
        yield return Effect.Make("hit_heavy", 144, 144, 8, 22, (c, i, _) => { Burst(c, 72, 72, i, 8, 13, 68, 20, 47); if (i < 3) Slashes.Star(c, 72, 72, 66 - i * 17, Cream, Gold); }).With(unscaled: true, reducedStart: 3);
        yield return Effect.Make("hit_ring", 144, 144, 7, 24, (c, i, t) =>
        {
            double r = 22 + Out(t) * 46; WaveRing(c, 72, 72, r, 2 + t * 4, 14, Math.Max(1.5, 8 - i * 1.2), i < 2 ? Cream : i < 5 ? Gold : Magenta, i < 3 ? 0 : t * .75, i * .3);
        }).With(unscaled: true);

        // Sparks thrown right, along the blade's path.
        yield return Effect.Make("hit_sparks", 128, 96, 7, 22, (c, i, t) =>
        {
            for (int k = 0; k < 18; k++)
            {
                if (t > .5 + Hash(k, 131) * .55) continue;
                double a = (Hash(k, 132) - .5) * 92, d = 6 + Out(t) * (30 + Hash(k, 133) * 62), l = (22 - t * 17) * (.5 + Hash(k, 134) * .7);
                Spike(c, new Pt(20, 48 + t * t * 16), a, d, l, i < 3 ? 4 : 2.2, k % 3 == 0 ? Cream : k % 3 == 1 ? Gold : Magenta);
            }
        }, pivotX: 20).With(unscaled: true);

        // Ember and iron knocked off armor. Grey-to-orange, so only for metal bosses until others get their own.
        yield return Effect.Make("chips_metal", 128, 112, 10, 18, (c, i, t) =>
        {
            for (int k = 0; k < 16; k++)
            {
                if (t > .7 + Hash(k, 141) * .35) continue;
                double x = 30 + (Hash(k, 142) * 100 - 18) * Out(t), y = 56 - (26 + Hash(k, 143) * 78) * t + 112 * t * t, r = 2 + Hash(k, 144) * 3, spin = Hash(k, 145) * 360 + t * 560; Pt p = new(x, y);
                bool iron = k % 3 != 0; c.Poly([p + new Pt(r, 0).Rotate(spin), p + new Pt(r, 0).Rotate(spin + 100), p + new Pt(r * .8, 0).Rotate(spin + 190), p + new Pt(r * .9, 0).Rotate(spin + 280)], iron ? Steel : t < .4 ? Lava : Ember);
                if (iron) { c.Set((int)x, (int)y - 1, Cream); c.Set((int)x + 1, (int)y + 1, CorePalette.Iron); }
            }
        }, pivotX: 30);

        // Closer: one thin cut across the picture. Two frames of line, one beat of opening, then gone.
        yield return Effect.Make("cut_line", 480, 112, 7, 18, (c, i, _) =>
        {
            Pt m = new(240, 56); double[] w = [2.4, 12, 8, 5, 3, 2, 1.4], len = [236, 236, 232, 216, 180, 130, 80];
            if (i is > 0 and < 6) { Slashes.Lens(c, m, -9, len[i], w[i] * 1.9, i < 4 ? Magenta : Plum); Slashes.Lens(c, m, -9, len[i] * .97, w[i] * 1.3, i < 4 ? Gold : Magenta); }
            Slashes.Lens(c, m, -9, len[i] * .94, w[i], Cream);
            if (i > 1) for (int k = 0; k < 26; k++) { if (Hash(k, 151) < i * .13) continue; Pt p = m + new Pt((Hash(k, 152) - .5) * 440, (Hash(k, 153) - .5) * 18 * i * .6).Rotate(-9); c.Rect((int)p.X, (int)p.Y, i < 4 ? 3 : 2, i < 4 ? 2 : 1, k % 2 == 0 ? Gold : Magenta); }
        }).With(unscaled: true, reducedStart: 3);

        // Guard: a curved steel face with teal light. No magenta, so a block never reads as damage.
        yield return Effect.Make("guard", 56, 56, 6, 22, (c, i, _) =>
        {
            double[] th = [5, 9, 7, 5, 3, 2], er = [0, 0, .1, .3, .55, .8];
            foreach (int s in new[] { -1, 1 }) Smear(c, 12, 28, 24 + i * 1.5, 25, 0, s * 78, s * -4, th[i], [Cream, Teal, Teal, Steel], er[i], 3 + s);
            for (int k = 0; k < 7; k++) { double a = -66 + k * 22; if (i is > 0 and < 5) Spike(c, new Pt(34, 28), a, 2 + i * 4, 9 - i * 1.5, 3, k % 2 == 0 ? Cream : Teal); }
        }).With(unscaled: true);

        // Evade, "slipped it": slivers streaming past, one crisp glint and a small ring where the blow should have landed.
        yield return Effect.Make("evade", 112, 96, 8, 20, (c, i, t) =>
        {
            for (int k = 0; k < 13; k++)
            {
                double y = 10 + k * 6, x = 22 + Hash(k, 71) * 34 + i * 6, len = (18 + Hash(k, 72) * 36) * Math.Sin(Math.PI * Math.Min(1, t * .85 + .15));
                c.Rect((int)x, (int)y, (int)len, k % 3 == 0 ? 2 : 1, k % 4 == 0 ? Cream : k % 4 == 2 ? Magenta : Teal);
            }
            if (i is > 0 and < 6) Ring(c, 72, 30, 8 + i * 4, 8 + i * 4, 2, i < 3 ? Cream : Teal, i * .12, 7);
            if (i < 6) Slashes.Star(c, 72, 30, new[] { 10, 24, 20, 14, 9, 4 }[i], Cream, Teal);
        }, pivotX: 56).With(unscaled: true);

        // Heal: a rising ribbon wraps him, then notes and leaves float off.
        yield return Effect.Make("heal", 88, 112, 11, 16, (c, i, t) =>
        {
            if (i < 8) { Ring(c, 44, 103, 14 + i * 3.4, 4 + i * .8, 2, i < 3 ? Cream : i < 6 ? Gold : Teal, i * .08, 8); if (i > 2) Ring(c, 44, 103, 4 + i * 3, 1 + i * .8, 1.4, Teal, i * .08, 7, .4); }
            for (int turn = 0; turn < 3; turn++)
            {
                double y = 98 - Out(t) * 74 + turn * 13; if (y > 100 || i > 8) continue;
                Smear(c, 44, y, 24 - turn * 2, 7, -6, i * 70 + turn * 120 - 200, i * 70 + turn * 120, 5, turn == 0 ? [Cream, Gold] : [Gold, Teal, DeepTeal], i > 6 ? (i - 6) * .3 : 0, 5 + turn);
            }
            for (int k = 0; k < 14; k++)
            {
                double life = t * 1.7 - Hash(k, 81) * .7; if (life is < 0 or > 1) continue;
                double x = 10 + Hash(k, 82) * 68 + Math.Sin(life * 6 + k) * 4, y = 98 - Out(life) * (46 + Hash(k, 83) * 44);
                if (k % 3 == 0) Note(c, (int)x, (int)y, Gold); else Plus(c, (int)x, (int)y, life > .75 ? 1 : 2, k % 2 == 0 ? Teal : Cream);
            }
        }, pivotY: 9);

        // Defeat: a hard ring, then big notes and shards thrown outward.
        yield return Effect.Make("death_burst", 160, 160, 10, 16, (c, i, t) =>
        {
            double r = 18 + Out(t) * 58;
            if (i < 8) { Ring(c, 80, 80, r, r, Math.Max(1.5, 10 - i * 1.4), i < 2 ? Cream : i < 5 ? Gold : Magenta, Math.Max(0, t * .9 - .15), 16); if (i is > 0 and < 7) Ring(c, 80, 80, r * .72, r * .72, Math.Max(1, 6 - i), Magenta, t * .8, 11, .4); }
            if (i < 3) Burst(c, 80, 80, i, 5, 12, 54, 20, 91);
            for (int k = 0; k < 20; k++)
            {
                if (i < 1 || t > .6 + Hash(k, 95) * .45) continue;
                double a = k * 18 + Hash(k, 92) * 12, d = Out(t) * (38 + Hash(k, 93) * 38);
                Pt p = new Pt(80, 80) + new Pt(d, 0).Rotate(a) + new Pt(0, t * t * 14);
                if (k % 4 == 0) Note(c, (int)p.X, (int)p.Y, Cream);
                else Spike(c, p, a + t * 90, -4, 11 * (1 - t * .6), 5 * (1 - t * .5), k % 4 == 1 ? Magenta : k % 4 == 2 ? Gold : Orange);
            }
        }).With(unscaled: true, reducedStart: 2);

        // Act change: sound-wave rings leaving the boss like a struck power chord.
        yield return Effect.Make("phase_ring", 256, 256, 10, 18, (c, i, t) =>
        {
            for (int k = 0; k < 3; k++)
            {
                double q = t * 1.25 - k * .16; if (q is <= 0 or > 1) continue;
                double r = 14 + Out(q) * (112 - k * 12), th = Math.Max(1.5, (9 - k * 2) * (1 - q));
                WaveRing(c, 128, 128, r - 6, 4 + q * 9, 20 - k * 4, th, k == 0 ? (q < .4 ? Cream : Lava) : k == 1 ? Ember : Magenta, q < .4 ? 0 : (q - .4) * 1.25, k * .3 + i * .25);
            }
            for (int k = 0; k < 24; k++)
            {
                double a = k * 15, d = 18 + Out(t) * (86 + Hash(k, 55) * 26), l = (k % 2 == 0 ? 16 : 9) * (1 - t);
                if (l > 2) Spike(c, new Pt(128, 128), a, d, l, 3, k % 3 == 0 ? Cream : Lava);
            }
        }).With(unscaled: true);

        // Boss slams: warm sparks, never danger red (that color is a warning, not a result).
        yield return Effect.Make("ember_burst", 96, 80, 8, 18, (c, i, t) =>
        {
            if (i < 3) Burst(c, 48, 70, i, 5, 9, 32, 10, 63, true);
            for (int k = 0; k < 18; k++)
            {
                double vx = (Hash(k, 61) - .5) * 88, vy = -(28 + Hash(k, 62) * 62); if (t > .55 + Hash(k, 64) * .5) continue;
                double x = 48 + vx * t, y = 72 + vy * t + 58 * t * t; int s = t < .5 ? 3 : t < .8 ? 2 : 1; c.Rect((int)x, (int)y, s, s, t < .3 ? Cream : k % 2 == 0 ? Lava : Ember);
            }
        }, pivotY: 8);

        yield return Effect.Make("ember", 8, 8, 4, 8, (c, i, _) =>
        { Diamond(c, 4, 4, i == 0 ? 1 : 0, i < 2 ? Lava : Ember); if (i == 2) c.Set(4, 3, Orange); if (i == 1) c.Set(4, 5, Ember); }).With(loop: true);
        yield return Effect.Make("firefly", 8, 8, 6, 6, (c, i, _) =>
        { if (i == 5) return; bool big = i is 2 or 3; if (big) Diamond(c, 4, 4, 1, DeepTeal); c.Set(4, 4, big ? Cream : i is 0 or 4 ? DeepTeal : Gold); }).With(loop: true);
    }

    /// <summary>Irregular ink-poster star that snaps open and hollows out from the center.</summary>
    static void Burst(PixelCanvas c, double cx, double cy, int i, int n, int rays, double reach, double core, int seed, bool upOnly = false)
    {
        double t = (double)i / (n - 1), len = i == 0 ? .55 : 1 - Math.Max(0, t - .35) * .3, hollow = i < 2 ? 0 : (t - .22) * reach * .62;
        Pt p = new(cx, cy);
        foreach (var (scale, wide, col) in new[] { (1.0, 1.0, i < n - 2 ? Magenta : Plum), (.78, .66, i < n - 1 ? Gold : Magenta), (.55, .38, Cream) })
            for (int k = 0; k < rays; k++)
            {
                double a = (upOnly ? -170 + k * 160.0 / (rays - 1) : k * 360.0 / rays + (Hash(k, seed) - .5) * 26);
                double l = reach * (.5 + Hash(k, seed + 1) * .5) * scale * len - hollow;
                Spike(c, p, a, hollow, l, Math.Max(1.4, core * .62 * wide * (1 - t * .75)), col);
            }
        if (i < 2) { c.Ellipse(p, core * .75, core * .75, Gold); c.Ellipse(p, core * .5, core * .5, Cream); }
        if (i > 1) for (int k = 0; k < rays; k++)
        {
            double a = k * 360.0 / rays + 16, d = reach * (.45 + t * .5) * (.7 + Hash(k, seed + 3) * .3); if (upOnly) a = -170 + k * 17;
            Pt q = p + new Pt(d, 0).Rotate(a); if (Hash(k, seed + 5) > t - .3) Diamond(c, q.X, q.Y, t < .6 && reach > 30 ? 1 : 0, k % 2 == 0 ? Cream : Magenta);
        }
    }

    static void Plus(PixelCanvas c, int x, int y, int r, Rgba col) { c.Rect(x - r, y, r * 2 + 1, 1, col); c.Rect(x, y - r, 1, r * 2 + 1, col); }

    /// <summary>Eighth note, the game's small signature mark.</summary>
    static void Note(PixelCanvas c, int x, int y, Rgba col) { c.Rect(x - 2, y + 2, 3, 2, col); c.Rect(x + 1, y - 4, 1, 7, col); c.Rect(x + 2, y - 3, 1, 1, col); c.Rect(x + 3, y - 2, 1, 2, col); }
}

using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>The goat's swings: thick iron with an ember edge. Drawn behind both fighters, and never in danger red.</summary>
public static class Axe
{
    static readonly Rgba Hot = Rgba.Hex("FFE7A8"), Iron = CorePalette.Iron, Rust = Rgba.Hex("A8481C");
    static readonly Rgba[] Blade = [Hot, Lava, Ember, Rust, Steel, Steel, Iron, Iron], Smoke = [Ember, Rust, Iron];

    public static IEnumerable<Effect> All()
    {
        // Iron Cleave, hit window x 10..112, y 0..70 px in front of the goat.
        yield return Effect.Make("axe_cleave", 208, 160, 8, 18, (c, i, _) =>
        {
            double[] tail = [-120, -118, -92, -52, -14, 14, 34, 48], head = [-50, 30, 38, 42, 45, 48, 50, 52], er = [0, 0, .12, .35, .55, .7, .84, .92], th = [20, 44, 40, 30, 20, 13, 8, 5];
            Slashes.Swing(c, 78, 100, 114, 92, 0, tail[i], head[i], th[i], Blade, er[i], 51, i, Smoke);
            Embers(c, i, 8, 178, 128, 26, 50);
        }, pivotX: 78, pivotY: 12);

        // Forge Hammer, x 22..93 px: straight down, heaviest at the floor.
        yield return Effect.Make("axe_hammer", 192, 192, 8, 18, (c, i, _) =>
        {
            double[] tail = [-170, -160, -120, -70, -28, 6, 30, 46], head = [-90, 44, 52, 56, 58, 60, 62, 64], er = [0, 0, .1, .32, .54, .72, .85, .93], th = [22, 50, 46, 33, 22, 14, 8, 5];
            Slashes.Swing(c, 70, 104, 92, 96, 0, tail[i], head[i], th[i], Blade, er[i], 57, i, Smoke);
            Embers(c, i, 8, 128, 178, 24, 60);
        }, pivotX: 60, pivotY: 10);

        // Steel Tempest, x -67..67 px: one flat whirl per hit window.
        yield return Effect.Make("axe_tempest", 192, 104, 8, 20, (c, i, _) =>
        {
            double a = -150 + i * 58, er = i < 4 ? 0 : (i - 3) * .24;
            for (int k = 0; k < 2; k++)
            {
                Smear(c, 96, 60, 78, 24, -3, a + k * 180 - 158, a + k * 180, i == 0 ? 12 : 26, Blade, er, 61 + k);
                Smear(c, 96, 60, 88, 30, -3, a + k * 180 - 120, a + k * 180 - 42, 3, Smoke, er, 65 + k);
                Smear(c, 96, 34, 50, 13, -3, a + k * 180 - 190, a + k * 180 - 60, 8, Smoke, er, 67 + k);
            }
            Embers(c, i, 8, 96, 74, 90, 34);
        }, pivotX: 96, pivotY: 12);

        // Horn Rush: torn air and sparks peeling back from the horns.
        yield return Effect.Make("rush_wake", 128, 96, 6, 18, (c, i, t) =>
        {
            for (int k = 0; k < 10; k++)
            {
                double len = (34 + Hash(k, 71) * 46) * (1 - t * .8), x = 118 - Hash(k, 72) * 26 - t * 40 - len, y = 10 + k * 8.4;
                c.Rect((int)x, (int)y, (int)len, k % 3 == 0 && i < 3 ? 3 : 1, k % 3 == 0 ? Ember : k % 3 == 1 ? Steel : Lava);
            }
            Embers(c, i, 6, 84, 80, 50, 40);
        }, pivotX: 104, pivotY: 8);
    }

    static void Embers(PixelCanvas c, int i, int n, double x, double y, double spread, double rise)
    {
        double t = (double)i / n; if (i == 0) return;
        for (int k = 0; k < 16; k++)
        {
            if (t > .5 + Hash(k, 84) * .5) continue;
            int s = t < .4 ? 3 : t < .7 ? 2 : 1;
            c.Rect((int)(x + (Hash(k, 81) - .5) * spread * (1 + t * 1.6)), (int)(y - Hash(k, 82) * rise * t * 1.8 + t * t * 20), s, s, k % 3 == 0 ? Hot : k % 3 == 1 ? Lava : Ember);
        }
    }
}

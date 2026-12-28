using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>Funky being hit. The crimson here leans to magenta so it cannot be confused with the orange-red telegraphs.</summary>
public static class Hurt
{
    static readonly Rgba Crimson = Rgba.Hex("D4123F"), Deep = Rgba.Hex("7A0F33"), Straw = Rgba.Hex("EBC67C"), StrawDark = Rgba.Hex("9A6430"), Bead = Rgba.Hex("CE7F36"), Fur = Rgba.Hex("4B4757");

    public static IEnumerable<Effect> All()
    {
        yield return Effect.Make("hurt_burst", 128, 128, 7, 20, (c, i, t) =>
        {
            Pt p = new(64, 64); double hollow = i < 2 ? 0 : (t - .2) * 44, len = i == 0 ? .6 : 1 - Math.Max(0, t - .4) * .5;
            foreach (var (scale, wide, col) in new[] { (1.0, 13.0, i < 5 ? Crimson : Deep), (.8, 9.0, i < 5 ? Magenta : Crimson), (.5, 5.0, Cream) })
                for (int k = 0; k < 9; k++) // few, broad, uneven spikes: blunt pain, not a clean star
                {
                    double a = k * 40 + (Hash(k, 111) - .5) * 24, l = (34 + Hash(k, 112) * 28) * scale * len - hollow;
                    Spike(c, p, a, hollow, l, Math.Max(1.5, wide * (1 - t * .7)), col);
                }
            if (i < 2) { c.Ellipse(p, 15, 13, Crimson); c.Ellipse(p, 9, 8, Cream); }
        }).With(unscaled: true, reducedStart: 1);

        // Straw, beads and fur knocked loose, thrown right (away from the attacker).
        yield return Effect.Make("hurt_bits", 112, 96, 9, 16, (c, i, t) =>
        {
            for (int k = 0; k < 15; k++)
            {
                if (t > .65 + Hash(k, 121) * .4) continue;
                double x = 26 + (Hash(k, 122) * 78 - 8) * Out(t), y = 46 - (20 + Hash(k, 123) * 60) * t + 88 * t * t, spin = Hash(k, 124) * 180 + t * 500; Pt p = new(x, y);
                if (k % 3 == 0) { Pt d = new Pt(4, 0).Rotate(spin); c.Line(p - d, p + d, Straw); c.Line(p - d + new Pt(0, 1), p + d + new Pt(0, 1), StrawDark); }
                else if (k % 3 == 1) { c.Ellipse(p, 2.6, 2.6, StrawDark); c.Ellipse(p - new Pt(.5, .5), 1.7, 1.7, Bead); c.Set((int)x - 1, (int)y - 1, Cream); }
                else c.Ellipse(p, 3.4, 1.4, Fur, spin);
            }
        }, pivotX: 26, pivotY: 50);

        // Screen edge, tiled as a 32 px border. White so the game can tint it; ordered dither, not a gradient.
        var edge = Effect.Make("edge_frame", 96, 96, 1, 1, (c, _, _) =>
        {
            for (int y = 0; y < 96; y++) for (int x = 0; x < 96; x++)
            {
                double dx = Math.Min(x, 95 - x), dy = Math.Min(y, 95 - y), d = dx < 32 && dy < 32 ? 32 - Math.Sqrt((32 - dx) * (32 - dx) + (32 - dy) * (32 - dy)) : Math.Min(dx, dy);
                if (1 - d / 25 > PixelCanvas.Bayer(x / 2, y / 2)) c.Set(x, y, Rgba.Hex("FFFFFF"));
            }
        });
        edge.Border = 32; yield return edge;
    }
}

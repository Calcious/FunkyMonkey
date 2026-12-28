using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>Boss danger language. The only place the danger red is drawn.</summary>
public static class Telegraphs
{
    static readonly Rgba Dark = Rgba.Lerp(CorePalette.Ink, Danger, .45);

    public static IEnumerable<Effect> All()
    {
        yield return Effect.Make("tel_glint", 64, 64, 7, 20, (c, i, _) =>
        {
            double[] r = [8, 22, 31, 24, 16, 9, 4];
            Slashes.Star(c, 32, 32, r[i], Cream, Danger);
            if (i is >= 1 and <= 4) Ring(c, 32, 32, 8 + i * 5, 8 + i * 5, 1.5, Danger, .15 + i * .12, 8);
        });

        // Ground band tiles (repeat every 8 px). Base = outline and hatch, fill = solid with a hot lip.
        yield return Effect.Make("tel_base", 16, 8, 1, 1, (c, _, _) =>
        { for (int y = 0; y < 8; y++) for (int x = 0; x < 16; x++) c.Set(x, y, y is 0 or 7 ? Danger : (x + y) % 8 < 2 ? Danger : Dark); }, 0, 8);
        yield return Effect.Make("tel_fill", 16, 8, 1, 1, (c, _, _) =>
        { for (int y = 0; y < 8; y++) for (int x = 0; x < 16; x++) c.Set(x, y, y < 2 ? Cream : Danger); }, 0, 8);
        yield return Effect.Make("tel_lane", 16, 8, 1, 1, (c, _, _) =>
        { for (int y = 0; y < 8; y++) for (int x = 0; x < 16; x++) { int k = x - (y < 4 ? y : 7 - y); c.Set(x, y, y is 0 or 7 || k is >= 4 and < 8 ? Danger : Dark); } }, 0, 8);

        // End post: stands on the floor line and marks the exact edge.
        yield return Effect.Make("tel_post", 8, 20, 1, 1, (c, _, _) => { c.Rect(0, 0, 2, 20, Danger); c.Rect(2, 0, 4, 2, Danger); c.Rect(2, 2, 2, 1, Danger); }, 0, 0);

        yield return Effect.Make("tel_arrow", 24, 28, 4, 10, (c, i, _) =>
        {
            int d = i is 0 ? 0 : i is 2 ? 4 : 2;
            c.Poly([new(1, 8 + d), new(8, 8 + d), new(8, 1 + d), new(16, 1 + d), new(16, 8 + d), new(23, 8 + d), new(12, 21 + d)], Danger);
            c.Outline(CorePalette.Ink); c.Rect(10, 4 + d, 4, 7, Cream);
        }, pivotY: 0).With(loop: true);

        // Overhead cleave: 12 fill steps from the shoulder down to the floor. Pivot is the boss's feet.
        yield return Effect.Make("tel_arc", 128, 160, 12, 1, (c, i, _) =>
        {
            const double cx = 14, cy = 104, outer = 112, inner = 97; double fill = (i + 1) / 12.0;
            c.Shade(0, 0, 127, 159, (x, y) =>
            {
                Pt p = new(x + .5 - cx, y + .5 - cy); double r = p.Length, a = Math.Atan2(p.Y, p.X) * 180 / Math.PI, t = (a + 62) / 92;
                if (t is < 0 or > 1 || r > outer || r < inner) return Rgba.Clear;
                bool edge = r > outer - 1.5 || r < inner + 1.2;
                if (t <= fill) return r > outer - 3 ? Cream : Danger;
                return edge || Mod(a * 1.6 + r, 12) < 2 ? Danger : Rgba.Clear;
            });
        }, 14, 0);
    }
}

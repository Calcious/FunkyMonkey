using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>Funky's own large emblem, the double-damage burst, and the wall of wreckage that carries the fight to the hallway.</summary>
public static class Funk
{
    static readonly Rgba Ink = CorePalette.Ink, Smoke = Rgba.Hex("4A2E33"), SmokeDark = Rgba.Hex("2C1A20"), SmokeLight = Rgba.Hex("6E4644"), Iron = CorePalette.Iron, Light = Rgba.Hex("C9D2E6");

    public static IEnumerable<Effect> All()
    {
        // Same size, beat and place as the bosses' stamps (Metal.cs). His own leaves in a swirl of confetti instead of burning.
        yield return Effect.Make("mark_funky", 88, 88, 6, 12, (c, i, _) =>
        {
            double size = new[] { 60, 52, 50, 50, 50, 51 }[i]; var art = new PixelCanvas(88, 88); Face(art, 44, 43, size);
            if (i == 0) art = art.Silhouette(Gold);
            art.Outline(i == 0 ? Cream : Magenta, true); if (i is > 0 and < 4) art.Outline(i == 1 ? Gold : Magenta); art.Outline(Ink);
            if (i >= 4) for (int y = 0; y < 88; y++) for (int x = 0; x < 88; x++) if (PixelCanvas.Bayer(x / 2, y / 2) < (i - 3) * .36) art.Erase(x, y);
            c.Blit(art, 0, 0);
            if (i > 0) for (int k = 0; k < 12; k++)
            {
                Pt p = new Pt(44, 43) + new Pt(23 + i * 1.8 + Hash(k, 401) * 4.5, 0).Rotate(k * 30 + i * 13);
                if (i < 5 || k % 2 == 0) Diamond(c, p.X, p.Y, i < 4 ? 1 : 0, k % 3 == 0 ? Gold : k % 3 == 1 ? Magenta : Cream);
            }
        }).With(reducedStart: 1);

        // Double damage: a big gold star that no ordinary hit has.
        yield return Effect.Make("critical_burst", 144, 144, 8, 22, (c, i, t) =>
        {
            Pt m = new(72, 72); double grow = i == 0 ? .6 : 1, hollow = Math.Max(0, i - 2) * 10, w = 1 - t * .85;
            for (int pass = 0; pass < 3; pass++) for (int k = 0; k < 10; k++)
                Spike(c, m, k * 36 - 90, hollow, ((k % 2 == 0 ? 68 : 38) - pass * 9) * grow - hollow * .7, (22 - pass * 6) * w, pass == 0 ? Magenta : pass == 1 ? Gold : Cream);
            if (i < 3) { c.Ellipse(m, 17 - i * 4, 17 - i * 4, Gold); c.Ellipse(m, 12 - i * 4, 12 - i * 4, Cream); }
            for (int k = 0; k < 10; k++) if (i > 1 && t < .5 + Hash(k, 411) * .5) { Pt p = m + new Pt(26 + Out(t) * 40, 0).Rotate(k * 36 + 18); Diamond(c, p.X, p.Y, i < 5 ? 2 : 1, k % 2 == 0 ? Gold : Cream); }
        }).With(unscaled: true, reducedStart: 3);

        // One still picture, moving left. x 150..890 is solid, wider than the screen; both ends are ragged.
        yield return Effect.Make("wreck_wall", 1024, 416, 1, 1, (c, _, _) =>
        {
            c.Rect(160, 0, 720, 416, SmokeDark);
            var glow = new List<(double, double, double)>(); var front = new List<(double, double, double)>(); var body = new List<(double, double, double)>();
            for (int k = 0; k < 26; k++) { double y = k * 17 - 5; glow.Add((112 + Hash(k, 421) * 40, y, 30 + Hash(k, 422) * 20)); front.Add((142 + Hash(k, 423) * 34, y, 32 + Hash(k, 424) * 18)); body.Add((868 + Hash(k, 425) * 50, y, 34 + Hash(k, 426) * 24)); }
            for (int k = 0; k < 110; k++) body.Add((200 + Hash(k, 427) * 650, Hash(k, 428) * 430, 26 + Hash(k, 429) * 34));
            Cloud(c, glow, Lava, Ember, Rgba.Hex("A8481C")); Cloud(c, body, SmokeLight, Smoke, SmokeDark); Cloud(c, front, SmokeLight, Smoke, SmokeDark);
            // Torn stage gear tumbling in it: speakers, planks and truss, biggest at the front.
            for (int k = 0; k < 34; k++)
            {
                var bit = new PixelCanvas(1024, 416); Pt at = new(90 + Hash(k, 431) * 800, 14 + Hash(k, 432) * 390); double deg = Hash(k, 433) * 360, s = .8 + Hash(k, 434) * .7; if (at.X < 170) s *= .7;
                Pt Q(double x, double y) => at + new Pt(x * s, y * s).Rotate(deg);
                void Box(double x, double y, double w, double h, Rgba col) => bit.Poly([Q(x, y), Q(x + w, y), Q(x + w, y + h), Q(x, y + h)], col);
                if (k % 3 == 0) { Box(-24, -30, 48, 60, Iron); Box(-20, -26, 40, 52, Rgba.Hex("2A2B38")); foreach (double y in new[] { -12.0, 13 }) { bit.Ellipse(Q(0, y), 11 * s, 11 * s, Steel); bit.Ellipse(Q(0, y), 8 * s, 8 * s, Ink); bit.Ellipse(Q(0, y), 3 * s, 3 * s, Ember); } }
                else if (k % 3 == 1) { Box(-38, -6, 76, 12, Steel); Box(-38, -6, 76, 3, Light); for (int r = -3; r <= 3; r += 2) Box(r * 10 - 1, -1, 3, 3, Iron); }
                else { Box(-44, -12, 88, 4, Steel); Box(-44, 8, 88, 4, Iron); for (int r = -4; r < 4; r++) bit.Limb(Q(r * 11, r % 2 == 0 ? -10 : 10), Q(r * 11 + 11, r % 2 == 0 ? 10 : -10), 1.6, 1.6, Steel); }
                bit.Outline(Ink); c.Blit(bit, 0, 0);
            }
            for (int k = 0; k < 90; k++) Diamond(c, 70 + Hash(k, 441) * 880, Hash(k, 442) * 416, k % 4 == 0 ? 2 : 1, k % 3 == 0 ? Cream : k % 3 == 1 ? Lava : Ember);
        });
    }

    /// <summary>The same face as icon_funky in the interface.</summary>
    static void Face(PixelCanvas c, double cx, double cy, double s)
    {
        Pt P(double x, double y) => new(cx + (x - .5) * s, cy + (y - .5) * s);
        void Dot(double x, double y, double rx, double ry, Rgba k) => c.Ellipse(P(x, y), rx * s, ry * s, k);
        void Bar(double x, double y, double x2, double y2, double r, Rgba k) => c.Limb(P(x, y), P(x2, y2), Math.Max(r * s, .7), Math.Max(r * s, .7), k);
        void Shape(Rgba k, params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); c.Poly(o, k); }
        Rgba mane = Rgba.Hex("5E1F2C"), face = Rgba.Hex("B0706A"), faceLight = Rgba.Hex("DDA491"), lens = Rgba.Hex("10141C"), straw = Rgba.Hex("CB9A4A"), strawLight = Rgba.Hex("EFCB82"), strawDark = Rgba.Hex("93632F");
        Shape(mane, .26, .36, .17, .48, .23, .5, .14, .62, .22, .63, .16, .76, .27, .75, .28, .88, .72, .88, .76, .76, .84, .76, .78, .64, .85, .6, .77, .5, .8, .44, .72, .36);
        Dot(.53, .55, .22, .2, face); Dot(.57, .68, .2, .125, faceLight);
        foreach (double x in new[] { .41, .65 }) { Dot(x, .55, .115, .1, Gold); Dot(x, .55, .09, .077, lens); Bar(x - .03, .53, x + .01, .51, .016, Cream); }
        Dot(.53, .655, .012, .01, Ink); Dot(.6, .655, .012, .01, Ink); Bar(.44, .735, .6, .745, .009, Ink); Bar(.6, .745, .68, .715, .009, Ink); Bar(.68, .715, .725, .66, .009, Ink);
        for (int i = 0; i < 7; i++) { double t = (i - 3) / 3.0, x = .5 + t * .25, y = .91 - t * t * .1, r = i == 3 ? .055 : .046; Dot(x, y, r, r, Rgba.Hex("3A1C10")); Dot(x, y, r - .013, r - .013, i == 3 ? Rgba.Hex("F28A2E") : Rgba.Hex("8A4A22")); Dot(x - .012, y - .014, .012, .012, i == 3 ? Cream : Rgba.Hex("C97F3E")); }
        Shape(strawDark, .03, .37, .5, .43, .98, .44, .94, .47, .5, .47, .05, .41); Shape(straw, .5, .06, .55, .06, .97, .44, .5, .44, .03, .38); Shape(strawLight, .48, .06, .53, .06, .3, .3, .06, .38, .03, .38);
        Shape(Magenta, .31, .22, .69, .23, .76, .3, .5, .32, .24, .28); Dot(.5, .27, .045, .045, Gold);
        Bar(.42, .35, .4, .41, .008, strawDark); Bar(.6, .35, .64, .42, .008, strawDark); Bar(.76, .35, .82, .42, .008, strawDark);
    }
}

using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>What stands on the stage while Funky performs a Remix Attack (Docs/Production/24-remix-performances.md), and the burst of a full Remix Meter.</summary>
public static class Shows
{
    static readonly Rgba White = Rgba.Hex("FFFFFF"), Ink = CorePalette.Ink, Cloth = Rgba.Hex("3A3230"), ClothLit = Rgba.Hex("57494A"), Cone = Rgba.Hex("1B171C"), ConeLit = Rgba.Hex("7A6A6C"),
        Cyan = Rgba.Hex("35E6FF"), Pink = Rgba.Hex("FF3DA5"), Violet = Rgba.Hex("5B2BC4"), Night = Rgba.Hex("170B33"), Chrome = Rgba.Hex("C9D6F2"), Warm = Rgba.Hex("FFE2A0"), Amber = Rgba.Hex("F2A33C"),
        Can = Rgba.Hex("2E6B45"), CanLit = Rgba.Hex("4B9A62"), CanDark = Rgba.Hex("1B3F2C"), Pale = Rgba.Hex("F1ECFF"), MoonMid = Rgba.Hex("CFC6EA"), MoonDark = Rgba.Hex("A597CF"),
        Lit = Rgba.Hex("FFD45E"), Cream2 = Rgba.Hex("FFF6CC"), Brass = Rgba.Hex("D9981F"), Dull = Rgba.Hex("8A5212"), Lime = Rgba.Hex("B6E34A");

    public static IEnumerable<Effect> All()
    {
        // One amp: head and cabinet with four speakers that jump on every other picture. 54 x 72, stands on its pivot.
        yield return Effect.Make("show_amp", 56, 74, 2, 12, (c, i, _) =>
        {
            c.Rect(2, 2, 52, 16, Cloth); c.Rect(2, 2, 52, 2, ClothLit); c.Rect(5, 6, 34, 8, Gold); c.Rect(5, 6, 34, 1, Cream); for (int k = 0; k < 5; k++) c.Rect(8 + k * 6, 9, 3, 3, Ink); c.Rect(44, 8, 6, 4, i == 0 ? Danger : Orange);
            c.Rect(2, 19, 52, 54, Cloth); c.Rect(2, 19, 52, 2, ClothLit); c.Rect(2, 19, 2, 54, ClothLit); c.Rect(5, 23, 46, 47, Rgba.Hex("251F22"));
            for (int y = 0; y < 2; y++) for (int x = 0; x < 2; x++) { double r = 10.5 + (i == 1 ? .8 : 0); Pt m = new(16.5 + x * 23, 35 + y * 23); c.Ellipse(m, r, r, ConeLit); c.Ellipse(m, r - 1.6, r - 1.6, Cone); c.Ellipse(m, 6, 6, Rgba.Hex("2F292E")); c.Ellipse(m, i == 0 ? 3 : 4.2, i == 0 ? 3 : 4.2, i == 0 ? Ember : Lava); }
            c.Outline(Ink);
        }, pivotX: 28, pivotY: 0).With(loop: true);

        // The convertible from the side: a long neon wedge, top down, lights on. The wheels flicker. Pivot under its middle, at the ground.
        yield return Effect.Make("show_car", 150, 40, 2, 20, (c, i, _) =>
        {
            c.Poly([new(4, 16), new(34, 12), new(58, 11), new(66, 15), new(92, 15), new(138, 21), new(144, 27), new(140, 32), new(6, 32), new(3, 24)], Violet);
            c.Poly([new(4, 16), new(34, 12), new(58, 11), new(66, 15), new(92, 15), new(138, 21), new(139, 23), new(92, 18), new(34, 16), new(4, 19)], Pink); c.Poly([new(60, 15), new(92, 15), new(90, 19), new(64, 19)], Night);
            c.Line(new(92, 15), new(82, 4), Chrome); c.Line(new(93, 15), new(83, 4), Cyan); c.Rect(4, 25, 137, 2, Cyan); c.Rect(4, 27, 136, 1, White); c.Rect(2, 18, 4, 5, Danger); c.Rect(139, 23, 5, 4, White); c.Rect(14, 21, 26, 1, Pink); c.Rect(96, 21, 28, 1, Pink);
            foreach (int x in new[] { 28, 116 }) { Pt m = new(x, 31); c.Ellipse(m, 8, 8, Ink); c.Ellipse(m, 5.5, 5.5, Chrome); c.Ellipse(m, 3.6, 3.6, Night); for (int k = 0; k < 4; k++) { Pt d = new Pt(5, 0).Rotate(k * 90 + i * 45); c.Line(m, m + d, Cyan); } }
            c.Outline(Ink); for (int k = 0; k < 3; k++) c.Rect(0, 33 + k * 2, 10 + (k * 7 + i * 5) % 14, 1, k % 2 == 0 ? Cyan : Pink);
        }, pivotX: 72, pivotY: 1).With(loop: true);

        // One naked bulb on a wire and the cone of light under it. Pivot on the floor, in the middle of the light.
        yield return Effect.Make("show_bulb", 84, 128, 4, 7, (c, i, _) =>
        {
            for (int y = 26; y < 126; y++) { double half = 3 + (y - 26) * .34; for (int x = 0; x < 84; x++) { double d = Math.Abs(x + .5 - 42) / half; if (d > 1) continue; double keep = (d < .6 ? .42 : .24) - (y - 26) * .0012 + (i == 2 ? -.05 : 0); if (PixelCanvas.Bayer(x, y) < keep) c.Set(x, y, (d < .6 ? Warm : Amber).WithAlpha(120)); } }
            for (int x = 0; x < 84; x++) for (int y = 119; y < 128; y++) { double u = (x + .5 - 42) / 39, v = (y + .5 - 123.5) / 4.2; if (u * u + v * v < 1) c.Set(x, y, (u * u + v * v < .45 ? Warm : Amber).WithAlpha(110)); }
            c.Rect(42, 0, 1, 14, Rgba.Hex("8A7A66")); c.Rect(40, 13, 5, 4, Rgba.Hex("6E5A3C")); c.Ellipse(new(42.5, 21), 4.6, 5.4, i == 2 ? Amber : Warm); c.Ellipse(new(42, 20.5), 2.4, 3, White);
        }, pivotX: 42, pivotY: 4).With(loop: true);

        // The bulb gives up: a warm flash and thin pieces of glass that fall. Pivot in its middle.
        yield return Effect.Make("bulb_burst", 80, 84, 8, 18, (c, i, t) =>
        {
            if (i < 3) for (int k = 0; k < 10; k++) Spike(c, new(40, 30), k * 36 + 11, 3, (i == 0 ? 14 : 24) * (.6 + Hash(k, 2) * .5), 6 - i * 1.6, i == 0 ? White : k % 2 == 0 ? Warm : Amber);
            if (i < 2) c.Ellipse(new(40, 30), 9 - i * 3, 9 - i * 3, White);
            for (int k = 0; k < 16; k++) { double a = k * 22.5 + Hash(k, 5) * 20, v = 14 + Hash(k, 7) * 24; Pt d = new Pt(v * Out(t), 0).Rotate(a), p = new(40 + d.X, 30 + d.Y * .8 + t * t * 34); if (p.Y > 81 || t > .7 + Hash(k, 9) * .3) continue; Pt s = new Pt(2.4 - t, 0).Rotate(a * 3 + i * 50); c.Line(p - s, p + s, k % 3 == 0 ? White : k % 3 == 1 ? Warm : Amber); }
        }, pivotX: 40, pivotY: 54).With(reducedStart: 2);

        // The one button of the evening on its stand; it blinks. Pivot on the floor.
        yield return Effect.Make("show_button", 30, 30, 2, 5, (c, i, _) =>
        {
            c.Rect(12, 14, 6, 14, Steel); c.Rect(12, 14, 2, 14, Chrome); c.Rect(7, 26, 16, 3, Steel); c.Rect(4, 10, 22, 6, Rgba.Hex("2A2F55")); c.Rect(4, 10, 22, 1, Teal); c.Ellipse(new(15, 8), 8, 5, i == 0 ? Danger : Magenta); c.Ellipse(new(13, 6.5), 4, 1.8, i == 0 ? Orange : White); c.Outline(Ink);
        }, pivotX: 15, pivotY: 1).With(loop: true);

        // A microphone for a giant, head down. Pivot at the lowest point of its head.
        yield return Effect.Make("show_mic", 46, 118, 1, 10, (c, i, _) =>
        {
            c.Poly([new(15, 4), new(31, 4), new(34, 76), new(12, 76)], Rgba.Hex("2B2A33")); c.Poly([new(15, 4), new(19, 4), new(18, 76), new(12, 76)], Rgba.Hex("6D7285")); c.Poly([new(27, 4), new(31, 4), new(34, 76), new(29, 76)], Ink); c.Rect(20, 30, 6, 12, Lime); c.Rect(20, 30, 6, 2, White);
            c.Rect(9, 74, 28, 7, Gold); c.Rect(9, 74, 28, 2, Cream2); c.Rect(9, 79, 28, 2, Brass);
            c.Ellipse(new(23, 97), 20, 19, (u, v) => { bool line = (int)Math.Floor((u + v) * 9 + 40) % 2 == 0 || (int)Math.Floor((u - v) * 9 + 40) % 2 == 0; double l = -u * .6 - v * .5; return line ? l > .25 ? White : l > -.2 ? Chrome : Rgba.Hex("7C84A0") : Rgba.Hex("454A60"); });
            c.Rect(3, 95, 40, 4, Gold); c.Rect(3, 95, 40, 1, Cream2); c.Outline(Ink);
        }, pivotX: 23, pivotY: 1).With(loop: true);

        // The dumpster, open and on fire. Pivot under its middle, at the wheels.
        yield return Effect.Make("show_dumpster", 104, 78, 4, 16, (c, i, _) =>
        {
            var fire = new[] { Rgba.Hex("B01E8A"), Danger, Orange, Gold, Cream };
            for (int layer = 0; layer < 5; layer++) for (int k = 0; k < 9; k++) { double x = 14 + k * 9.5, h = (24 + Hash(k, i + 3) * 17 + (k is > 2 and < 6 ? 8 : 0)) * (1 - layer * .2), w = 14 - layer * 2.6, sway = (Hash(k, i * 5 + 1) - .5) * 8 - 5; c.Poly([new(x - w / 2, 42), new(x + w / 2, 42), new(x + w * .3 + sway * .5, 42 - h * .55), new(x + sway, 42 - h), new(x - w * .35 + sway * .4, 42 - h * .5)], fire[layer]); }
            c.Poly([new(4, 38), new(100, 38), new(93, 70), new(11, 70)], Can); c.Poly([new(4, 38), new(100, 38), new(99, 43), new(5, 43)], CanLit); c.Poly([new(9, 62), new(95, 62), new(93, 70), new(11, 70)], CanDark); foreach (int x in new[] { 24, 42, 60, 78 }) { c.Rect(x, 44, 3, 25, CanDark); c.Rect(x - 1, 44, 1, 25, CanLit); }
            c.Rect(1, 46, 6, 4, Steel); c.Rect(97, 46, 6, 4, Steel); for (int k = 0; k < 14; k++) c.Rect(28 + k * 3, 51 + (int)(Math.Sin(k * 1.9) * 4), 3, 3, Magenta); // the tag of the band
            foreach (int x in new[] { 20, 84 }) { c.Ellipse(new(x, 72), 5, 5, Ink); c.Ellipse(new(x, 72), 2.4, 2.4, Steel); } c.Outline(Ink);
        }, pivotX: 52, pivotY: 1).With(loop: true);

        // The moon behind the farewell. 104 px wide. Pivot in its middle.
        yield return Effect.Make("show_moon", 108, 108, 1, 10, (c, i, _) =>
        {
            Pt m = new(54, 54); c.Ellipse(m, 52, 52, (u, v) => { double l = -u * .55 - v * .6, n = Hash((int)((u + 1) * 26), (int)((v + 1) * 26)) * .1; return l + n > .18 ? Pale : l + n > -.34 ? MoonMid : MoonDark; });
            foreach (var (x, y, r) in new[] { (36.0, 40.0, 9.0), (66, 30, 6), (72, 62, 12), (42, 74, 7), (24, 60, 4), (56, 50, 4), (84, 44, 4), (60, 88, 5) }) { c.Ellipse(new(x, y), r, r * .92, MoonDark); c.Ellipse(new(x + r * .16, y + r * .2), r * .8, r * .7, MoonMid); }
        }).With(loop: true);

        // The gold record, large. The two lights stay, the label turns. Pivot in its middle.
        yield return Effect.Make("show_record", 112, 112, 4, 10, (c, i, _) =>
        {
            Pt m = new(56, 56); c.Ellipse(m, 54, 54, (u, v) =>
            {
                double d = Math.Sqrt(u * u + v * v); if (d < .035) return Ink; if (d < .33) return Mod(Math.Atan2(v, u) * 180 / Math.PI - i * 90, 360) < 110 ? Cream2 : Magenta;
                bool shine = Math.Abs(u + v) < .3 * d; int g = (int)(d * 27) % 3; return d > .965 ? Lit : shine ? g == 0 ? Lit : Cream2 : g == 0 ? Dull : u + v < 0 ? Brass : Rgba.Hex("B87A18");
            }); c.Outline(Ink);
        }).With(loop: true);

        // The Remix Meter is full: the air bursts away from him in two rings, with eight rays between them. Pivot in his middle.
        yield return Effect.Make("ready_burst", 188, 188, 10, 24, (c, i, t) =>
        {
            double r = 16 + Out(t) * 76; Ring(c, 94, 94, r, r, Math.Max(1.4, 9 - i), i < 2 ? White : i < 5 ? Lit : Gold, i < 4 ? 0 : (i - 3) * .13, 16, .2); if (i > 0) Ring(c, 94, 94, r * .74, r * .74, Math.Max(1.2, 6 - i * .7), Magenta, i < 4 ? 0 : (i - 3) * .15, 12, .6);
            for (int k = 0; k < 8; k++) if (i < 7) Spike(c, new(94, 94), k * 45 + 22.5, r * .8, (14 + (k % 2) * 8) * (1 - i * .1), 7 - i * .7, i < 2 ? White : k % 2 == 0 ? Lit : Magenta);
            for (int k = 0; k < 12; k++) if (i > 1 && t < .55 + Hash(k, 4) * .45) { Pt p = new Pt(94, 94) + new Pt(r * (.55 + Hash(k, 8) * .4), 0).Rotate(k * 30 + 9); Diamond(c, p.X, p.Y, i < 6 ? 2 : 1, k % 3 == 0 ? White : k % 3 == 1 ? Lit : Magenta); }
        }).With(unscaled: true, reducedStart: 2);

        // The mirror ball of Funky Explosion on its cord. Four turns of the mirrors. Pivot in the middle of the ball.
        yield return Effect.Make("show_ball", 64, 112, 4, 12, (c, i, _) =>
        {
            c.Rect(31, 0, 2, 54, Rgba.Hex("6E5A3C")); c.Rect(28, 51, 8, 4, Brass); Mirror(c, new(32, 80), 27, i * .25); c.Outline(Ink);
            foreach (var (x, y, on) in new[] { (22, 68, 0), (44, 88, 1), (38, 62, 2), (17, 84, 3) }) if (on == i) { c.Rect(x - 4, y, 9, 1, White); c.Rect(x, y - 4, 1, 9, White); c.Rect(x - 1, y - 1, 3, 3, White); }
        }, pivotX: 32, pivotY: 32).With(loop: true);

        // One lit tile of the dance floor with its light above it, in grays: the color comes from the show. Pivot at the floor.
        yield return Effect.Make("show_tile", 48, 44, 2, 6, (c, i, _) =>
        {
            for (int y = 0; y < 34; y++) for (int x = 3; x < 45; x++) { double keep = Math.Pow(y / 34.0, 1.6) * (i == 0 ? .5 : .4); if (PixelCanvas.Bayer(x, y) < keep) c.Set(x, y, White.WithAlpha(120)); }
            c.Poly([new(4, 34), new(44, 34), new(47, 42), new(1, 42)], Rgba.Hex("B8B8B8")); c.Poly([new(7, 35), new(41, 35), new(43, 40), new(5, 40)], i == 0 ? White : Rgba.Hex("E0E0E0")); c.Rect(1, 42, 46, 2, Rgba.Hex("505050"));
        }, pivotX: 24, pivotY: 10).With(loop: true);

        // The tiles jump out of the floor. Pivot at the floor.
        yield return Effect.Make("tile_burst", 72, 128, 8, 16, (c, i, t) =>
        {
            Rgba[] col = [Gold, Magenta, Orange, Teal, Cream2];
            if (i < 4) for (int k = 0; k < 3; k++) c.Poly([new(36 - 15 + k * 4 + i * 2, 126), new(36 + 15 - k * 4 - i * 2, 126), new(36 + 7 - k * 2, 126 - (96 - k * 14) * Out(.3 + t)), new(36 - 7 + k * 2, 126 - (96 - k * 14) * Out(.3 + t))], k == 0 ? Magenta : k == 1 ? Lit : White);
            for (int k = 0; k < 9; k++) { if (t > .72 + Hash(k, 6) * .28) continue; double up = 34 + Hash(k, 3) * 78, side = (Hash(k, 4) - .5) * 58, y = 120 - Math.Sin(Math.Min(1, t * 1.15 + .12) * Math.PI * .72) * up, x = 36 + side * Out(t); Pt u = new Pt(6 - t * 2, 0).Rotate(Hash(k, 5) * 180 + i * 38), n = new Pt(-u.Y, u.X) * (.35 + .65 * Math.Abs(Math.Cos(i * .8 + k))); Pt p = new(x, y); c.Poly([p - u * 1.3 - n * 1.3, p + u * 1.3 - n * 1.3, p + u * 1.3 + n * 1.3, p - u * 1.3 + n * 1.3], Ink); c.Poly([p - u - n, p + u - n, p + u + n, p - u + n], col[k % 5]); }
        }, pivotX: 36, pivotY: 2).With(reducedStart: 2);

        // The finish of Funky Explosion: a shock wave with the outline of an afro, in the colors of a 1970s wall, with mirrors in it. Pivot in its middle.
        yield return Effect.Make("afro_wave", 192, 192, 10, 17, (c, i, t) =>
        {
            Rgba[] col = [Cream2, Lit, Orange, Magenta, Rgba.Hex("7A1F5C")]; double R = 26 + Out(Math.Min(1, t * 1.25)) * 64, hole = i < 2 ? 0 : (i - 1) * 10.4; Pt m = new(96, 96);
            for (int y = 0; y < 192; y++) for (int x = 0; x < 192; x++)
            {
                double dx = x + .5 - 96, dy = y + .5 - 96, r = Math.Sqrt(dx * dx + dy * dy); if (r > R + 6) continue; double f = Mod(Math.Atan2(dy, dx) * 180 / Math.PI + i * 5, 24) / 24 - .5, puff = Math.Sqrt(Math.Max(0, .25 - f * f)) * 2, edge = R - 5 + puff * 9; if (r > edge || hole > 0 && r < hole + puff * 5) continue;
                double q = (edge - r) / 9; if (i > 6 && PixelCanvas.Bayer(x, y) < (i - 6) * .24) continue; int k = (int)q; c.Set(x, y, q < .16 ? Ink : i < 2 && r < R * .5 ? Rgba.Hex("FFC23C") : q - k < .14 && q > .2 ? col[k % 5].To(Ink, .4) : col[k % 5]);
            }
            for (int k = 0; k < 7; k++) if (t < .6 + Hash(k, 4) * .4) { Pt p = m + new Pt(R * (.5 + Hash(k, 8) * .36), 0).Rotate(k * 51.4 + 14); double r = 6.5 - t * 3; c.Ellipse(p, r + 1.4, r + 1.4, Ink); Mirror(c, p, r, i * .4 + k); }
        }).With(reducedStart: 2);
    }

    static Rgba To(this Rgba a, Rgba b, double t) => Rgba.Lerp(a, b, t);
    /// <summary>A ball of small square mirrors.</summary>
    static void Mirror(PixelCanvas c, Pt m, double r, double turn)
    {
        Rgba[] pal = [Rgba.Hex("241A36"), Rgba.Hex("54446E"), Rgba.Hex("9488AC"), Rgba.Hex("D8C8DC"), Cream2, White];
        for (int y = (int)(m.Y - r); y <= m.Y + r; y++) for (int x = (int)(m.X - r); x <= m.X + r; x++)
        {
            double u = (x + .5 - m.X) / r, v = (y + .5 - m.Y) / r, q = u * u + v * v; if (q > 1) continue; double lat = Math.Asin(v), cl = Math.Max(.05, Math.Cos(lat)), lon = Math.Asin(Math.Clamp(u / cl, -1, 1)) + turn, rows = Math.Max(2.4, r / 4.2) , a = lat * rows + 50, b = lon * rows * Math.Cos((Math.Floor(a) - 49.5) / rows) + 50;
            int i = (int)Math.Floor(a), j = (int)Math.Floor(b); bool seam = r > 12 && (a - i < .2 || b - j < .2); double k = Hash(i, j), lit = seam ? .1 : .5 - u * .3 - v * .4 + (k - .5) * .7; c.Set(x, y, !seam && k is > .3 and < .39 ? Magenta : !seam && k is > .4 and < .48 ? Lit : pal[Math.Clamp((int)(lit * 6), 0, 5)]);
        }
    }
}

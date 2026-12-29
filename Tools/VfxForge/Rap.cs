using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// MC Bamboo and the moves Funky learns from him: everything is sprayed on. Fat shapes with a thick side, a wet gloss on the upper left and a heavy ink line round them;
/// strokes end in arrows, bursts are splats that drip, words are blocks of letters, rings are the grooves of a record. Nothing fades: the paint dries up into round islands (Dry).
/// Funky's versions stand on magenta with gold and lime faces, the boss's own on jade with lime and gold. Offsets in the comments are pixels from the pivot, y up.
/// </summary>
public static class Rap
{
    static readonly Rgba Night = Rgba.Hex("14110F"), Concrete = Rgba.Hex("3B404B"), Fog = Rgba.Hex("7D8796"), Bamboo = Rgba.Hex("7FB03A"), Lime = Rgba.Hex("B6E34A"), Jade = Rgba.Hex("2F7D4F"), Gilt = Rgba.Hex("F2B63C"),
        Brass = Rgba.Hex("B07A24"), Milk = Rgba.Hex("FFF3D6"), Sky = Rgba.Hex("4FB8F0"), Tangerine = Rgba.Hex("FF8A3D"), Butter = Rgba.Hex("FFDE86"), Wine = Rgba.Hex("8E1450"), Coal = Rgba.Hex("262A33");
    static readonly Rgba[] His = [Gilt, Lime, Magenta, Milk], Boss = [Lime, Gilt, Bamboo, Milk];

    public static IEnumerable<Effect> All()
    {
        // The boss's stamp: the panda of icon_rap as a die-cut sticker. Slapped on crooked, pressed flat, then its corner lifts and it comes off. Size, beat and place as mark_bass_peacock.
        yield return Effect.Make("mark_mc_bamboo", 88, 88, 6, 12, (c, i, _) =>
        {
            double size = new[] { 68, 57, 55, 55, 55, 50 }[i], deg = new[] { -20, -11, -8, -8, -3, 14 }[i]; Pt m = new(44, 43 + (i == 5 ? 5 : 0)); var a = new PixelCanvas(88, 88); Panda(a, m, size, deg);
            if (i == 0) a = a.Silhouette(Milk);
            a.Outline(Night, true); a.Outline(i == 0 ? Gilt : Milk, true); a.Outline(i == 0 ? Gilt : Milk); if (i is > 0 and < 4) a.Outline(i == 1 ? Gilt : Rgba.Hex("8CCB3F"));
            if (i >= 4) Peel(a, i == 4 ? 14 : 38); a.Outline(Night); c.Blit(a, 0, 0);
            if (i is 1 or 2) for (int k = 0; k < 8; k++) Drop(c, m + new Pt(33 + i * 3 + k % 2 * 3, 0).Rotate(k * 45 + 20), k * 45 + 20, 3.4 - i, k % 2 == 0 ? Gilt : Rgba.Hex("8CCB3F"));
        }).With(reducedStart: 1);

        // Contact: a fat splat star. 46 px to each side.
        yield return Effect.Make("hit_rap", 112, 112, 7, 24, (c, i, t) =>
        {
            Pt m = new(56, 56); var a = new PixelCanvas(112, 112); double r = new[] { 38, 46, 48, 49, 50, 50, 50 }[i];
            Splat(a, m, r, 11, 5, i == 0 ? Milk : Gilt); if (i > 0) Splat(a, m, r * .72, 9, 8, Lime); if (i < 3) Splat(a, m, r * (.55 - i * .06), 8, 9, Milk); Hole(a, m, new[] { 0, 0, 14, 24, 31, 36, 39 }[i]); Dry(a, new[] { 0, 0, 0, .2, .42, .62, .8 }[i], 3);
            Wet(c, a, i == 0 ? Gilt : Magenta, i < 4 ? 3 : 2); if (i > 0) Spray(c, m, 30, 24, t, 13, His, 11);
        }).With(unscaled: true, reducedStart: 2);

        // Mic Check: the sword on its cord, x 0..192. Out in one frame, hangs there, cord whipping. Pivot at his hand, left center.
        yield return Effect.Make("mic_out", 216, 64, 5, 25, (c, i, _) => Mic(c, new[] { 128.0, 192, 192, 188, 184 }[i], new[] { 3.0, 2, 7, 9, 10 }[i], i, new[] { 0, 0, .3, .62, .85 }[i], false), pivotX: 8, pivotY: 32);
        // And yanked home. Same cell and pivot.
        yield return Effect.Make("mic_back", 216, 64, 5, 25, (c, i, _) => Mic(c, new[] { 184.0, 150, 104, 66, 48 }[i], new[] { 0.0, 1, 1, 3, 2 }[i], i, new[] { 0, 0, .1, .4, .7 }[i], true), pivotX: 8, pivotY: 32);

        // Flow State, the lean: see-through copies of a body bending back, one after another, 96 wide. Nothing solid: it says "through", not "hit".
        yield return Effect.Make("flow_lean", 120, 96, 8, 24, (c, i, _) =>
        {
            for (int k = 0; k < 6; k++) // his hat, five times on its way back and once where it ends up
            {
                double age = i - k * .55; if (age is < -1.9 or > 5) continue; double lean = -78 - k * 19.5; Rgba col = new[] { Magenta, Magenta, Tangerine, Gilt, Lime, Milk }[k]; Pt head = new Pt(76, 86) + new Pt(62, 0).Rotate(lean); Pt H(double x, double y) => head + new Pt(x, y).Rotate(lean + 90);
                var a = new PixelCanvas(120, 96); a.Poly([H(-15, 4), H(-2, -8), H(2, -8), H(15, 4), H(8, 6), H(-8, 6)], col); a.Ellipse(H(0, 9), 5, 6, col); a.Limb(H(0, 15), H(1, 34), 5.5, 1.5, col); Dry(a, Math.Max(0, age - 2) * .28, 40 + k); byte al = (byte)(k == 5 && age < 3 ? 235 : 105 + k * 22); var gap = new PixelCanvas(120, 96); gap.Blit(a, 0, 0); gap.Outline(Night); for (int p = 0; p < a.Px.Length; p++) if (a.Px[p].A > 0) c.Px[p] = a.Px[p].WithAlpha(al); else if (gap.Px[p].A > 0) c.Px[p] = Rgba.Clear; // each stands clear of the one before
            }
        });

        // Flow State, the palm: his hand printed in paint inside a round shock, 42 to each side.
        yield return Effect.Make("flow_palm", 104, 104, 8, 26, (c, i, t) =>
        {
            Pt m = new(52, 52); double r = 30 + Out(t) * 14, w = new[] { 12, 11, 9, 7, 5.5, 4.5, 3.5, 3 }[i]; var a = new PixelCanvas(104, 104);
            Band(a, m, r, r, w, i == 0 ? Milk : Gilt); if (i > 0) Band(a, m, r - w * .55, r - w * .55, w * .45, Lime); Dry(a, Math.Max(0, i - 2) * .17, 21); Wet(c, a, Magenta, 2);
            if (i < 6) { var h = new PixelCanvas(104, 104); Hand(h, m, i == 0 ? 1.12 : 1, i < 2 ? Milk : i < 4 ? Butter : Gilt); Dry(h, Math.Max(0, i - 2) * .22, 23); Wet(c, h, Magenta, i < 3 ? 2 : 1); }
            if (i > 0) Spray(c, m, 40, 9, t, 10, His, 22);
        }).With(reducedStart: 1);

        // Flow State, the turning cut: an arrow coming all the way round him. The game plays it half a unit in front of his axis, at the height of the hit: x -52..80 from there.
        yield return Effect.Make("flow_cut", 160, 120, 8, 26, (c, i, _) =>
        {
            Pt At(double q) { double g = (205 - q * 262) * Math.PI / 180; return new(74 + Math.Cos(g) * 60, 68 + Math.Sin(g) * (26 + q * 2)); }
            Cut(c, At, i, 11, 15, Gilt, Lime, Magenta, 31, 2); if (i > 0) Fling(c, At(1), At(1) - At(.94), i / 7.0, 9, His, 33);
        }, pivotX: 64, pivotY: 52).With(reducedStart: 1);

        // Bar Breaker, the vault: a pole of bamboo bent over the boss, x -80..80 and 116 high, the arrow coming down on the far side. Pivot on the floor in the middle.
        yield return Effect.Make("vault_arc", 192, 144, 9, 24, (c, i, _) =>
        {
            const double fy = 134; Pt At(double q) { double g = Math.PI * (1 - q); return new(96 + Math.Cos(g) * 72, fy - 18 - Math.Pow(Math.Sin(g), .8) * 90); }
            double from = new[] { 0, 0, 0, .1, .24, .4, .55, .68, .78 }[i], to = i == 0 ? .66 : 1; var a = new PixelCanvas(192, 144); const int n = 9;
            for (int k = 0; k < n; k++)
            {
                double a0 = k / (double)n, a1 = Math.Min(to, (k + .9) / n); if (a0 >= to || a1 <= from) continue; a0 = Math.Max(a0, from); double w = 5 + k * .45;
                for (double q = a0; q <= a1; q += .003) { double v = (q - a0) / Math.Max(.01, a1 - a0), z = w * (.84 + .3 * Math.Pow(Math.Abs(v * 2 - 1), 3)); a.Ellipse(At(q), z, z, i == 0 ? Milk : v is < .1 or > .93 ? Milk : k % 2 == 0 ? Lime : Rgba.Lerp(Lime, Bamboo, .55)); }
            }
            Head(a, At(to), At(to) - At(to - .03), 15, i == 0 ? Milk : Gilt); Dry(a, Math.Max(0, i - 4) * .17, 41); Wet(c, a, Magenta, 3);
            for (int k = 1; k < n; k++) { double q = k / (double)n; if (q < from || q > to - .02 || i > 6) continue; Pt p = At(q - .004), d = At(q + .01) - At(q - .01), side = new Pt(-d.Y, d.X) * ((5.5 + k * .45) / d.Length); c.Limb(p - side, p + side, .9, .9, Night); } // the knots
            for (int k = 0; k < 6; k++) { double q = .12 + k * .13; if (i < 2 || q < from - .25) continue; Pt p = At(q); Leaf(c, p + new Pt((Hash(k, 42) - .5) * 14, 10 + i * 3 + Hash(k, 43) * 8), 30 + k * 47 + i * 18, 9 - i * .6, k % 2 == 0 ? Lime : Bamboo); }
        }, pivotY: 10).With(reducedStart: 1);

        // Bar Breaker, the crack: an arrow driven into the floor, paint thrown up round it, the letters of a word knocked loose. 58 to each side, 118 up. Pivot on the floor.
        yield return Effect.Make("vault_smash", 160, 144, 10, 24, (c, i, t) =>
        {
            const double x = 80, fy = 130; Pt m = new(x, fy); double top = new[] { 116, 104, 88, 66, 46, 0, 0, 0, 0, 0 }[i];
            Crack(c, m, 58, i, 10, 51); Splash(c, x, fy, 52, new[] { 34, 50, 56, 56, 50, 41, 30, 18, 9, 4 }[i], 9, 52, i, Math.Max(0, i - 4) * .16, Lime, Magenta, i == 0 ? Gilt : Wine);
            if (top > 0) { var a = new PixelCanvas(160, 144); Swash(a, q => new(x + (1 - q) * 6, fy - 24 - (1 - q) * (top - 24)), 0, 1, q => 5 + q * 8, i == 0 ? Milk : Gilt, i == 0 ? Milk : Milk, 0); Head(a, new(x, fy - 25), new(0, 1), 21, i == 0 ? Milk : Gilt); Dry(a, Math.Max(0, i - 2) * .3, 54); Wet(c, a, Magenta, 3, fy + 4); }
            if (i > 0) foreach (var (ch, k) in "YOK".Select((ch, k) => (ch, k))) { double q = Math.Min(1, t * 1.15), dir = new[] { -1.0, .25, 1.05 }[k]; if (i > 8) continue; Pt p = m + new Pt(dir * (24 + Out(q) * 26), -34 - Math.Sin(q * 2.7) * (k == 1 ? 68 : 46)); Glyph(c, ch, p, 21 - t * 6, dir * (12 + t * 150), new[] { Lime, Milk, Gilt }[k], Magenta, i > 6 ? (i - 6) * .3 : 0); }
        }, pivotY: 14).With(reducedStart: 1);

        // Freestyle, WINDMILL: three arrows chasing each other round him, flat, 122 wide. The middle stays open. Loops (a third of a turn).
        yield return Effect.Make("free_windmill", 144, 56, 6, 20, (c, i, _) => Whirl(c, 72, 27, 55, 16, 3, i * 20, 8, 12, [Gilt, Lime, Milk], Magenta, 2)).With(loop: true);

        // TOPROCK: big brush crescents. a comes down, b goes up. The game plays them 0.6 units in front of his axis, at the height of the hit: x -40..82 from there.
        yield return Effect.Make("free_swing_a", 152, 144, 8, 24, (c, i, _) =>
        {
            Pt At(double q) { double g = (-132 + q * 158) * Math.PI / 180; return new(52 + Math.Cos(g) * 72, 68 + Math.Sin(g) * 52); }
            Cut(c, At, i, 16, 21, Gilt, Lime, Magenta, 61, 5); if (i > 0) Fling(c, At(1), At(1) - At(.94), i / 7.0, 11, His, 63);
        }, pivotX: 55, pivotY: 64).With(reducedStart: 1);
        yield return Effect.Make("free_swing_b", 152, 144, 8, 24, (c, i, _) =>
        {
            Pt At(double q) { double g = (126 - q * 172) * Math.PI / 180; return new(52 + Math.Cos(g) * 72, 60 + Math.Sin(g) * 46); }
            Cut(c, At, i, 16, 21, Lime, Gilt, Magenta, 71, 4); if (i > 0) Fling(c, At(1), At(1) - At(.94), i / 7.0, 11, His, 73);
        }, pivotX: 55, pivotY: 64).With(reducedStart: 1);

        // AIRFLARE: an upright wheel of paint, 54 to each side, open in the middle. Loops (a third of a turn).
        yield return Effect.Make("free_flare", 128, 128, 4, 20, (c, i, _) =>
        {
            Whirl(c, 64, 64, 44, 44, 3, i * 30, 11, 16, [Magenta, Gilt, Lime], Wine, 3);
            for (int k = 0; k < 9; k++) Drop(c, new Pt(64, 64) + new Pt(57 + k % 3 * 2, 0).Rotate(k * 40 + i * 10), k * 40 + i * 10 - 70, 2.2, His[k % 3]);
        }).With(loop: true);

        // The freeze: he lands and the paint jumps up as a crown, 58 to each side, 56 up. Pivot on the floor.
        yield return Effect.Make("free_freeze", 144, 88, 9, 24, (c, i, t) =>
        {
            const double x = 72, fy = 74; var a = new PixelCanvas(144, 88); Pool(a, x, fy, 40 + Out(t) * 17, 7, 81, i == 0 ? Milk : Lime); Dry(a, Math.Max(0, i - 4) * .2, 82); Wet(c, a, Magenta, 2);
            var b = new PixelCanvas(144, 88); Crown(b, x, fy + 1, 42 + Out(t) * 5, new[] { 38, 54, 56, 52, 44, 33, 22, 12, 5 }[i], 5, 83, i == 0 ? Milk : Gilt, i == 0 ? Milk : Magenta); if (i is > 0 and < 7) for (int k = -2; k <= 2; k++) b.Poly([new(x + k * 14, fy - 14), new(x + k * 14 + 4, fy - 9), new(x + k * 14, fy - 4), new(x + k * 14 - 4, fy - 9)], k % 2 == 0 ? Lime : Milk); Dry(b, Math.Max(0, i - 3) * .15, 84); Wet(c, b, i == 0 ? Gilt : Wine, 3, fy + 4);
            if (i > 0) Spray(c, new(x, fy - 16), 44, 20, t, 9, His, 85, 24, fy);
        }, pivotY: 14).With(reducedStart: 1);

        // Final Verse: Boom, Boom, BOOM. A record pressed into the floor, a wave of paint at both ends, arrows running out. Full width on the first frame: 116, 206, 308. Pivot on the floor.
        yield return Boom("drop_boom_1", 58, 30, 8, 1); yield return Boom("drop_boom_2", 103, 44, 9, 2); yield return Boom("drop_boom_3", 154, 62, 11, 3);

        // Parry, the open window: a thin bright edge in front of him, 45 high. Pivot in the middle.
        yield return Effect.Make("parry_ready", 40, 64, 5, 25, (c, i, _) =>
        {
            double from = new[] { 0, 0, .1, .3, .55 }[i], to = i == 0 ? .8 : 1, w = new[] { 2.8, 2.6, 2.1, 1.6, 1.2 }[i]; Pt At(double q) { double g = (-62 + q * 124) * Math.PI / 180; return new(4 + Math.Cos(g) * 24, 32 + Math.Sin(g) * 25); }
            var a = new PixelCanvas(40, 64); for (double q = from; q <= to; q += .01) { double z = w * (.35 + .65 * Math.Sin(q * 3.14)); a.Ellipse(At(q), z, z, Milk); } var g2 = new PixelCanvas(40, 64); g2.Blit(a, 0, 0); g2.Outline(Gilt); if (i < 3) g2.Outline(Magenta); g2.Outline(Night); c.Blit(g2, 0, 0);
            Pt s = At(from + (to - from) * .5); if (i is 1 or 2) { c.Rect((int)s.X - 6, (int)s.Y, 13, 1, Milk); c.Rect((int)s.X, (int)s.Y - 9 + i * 2, 1, 19 - i * 4, Milk); }
        });

        // PARRY. A crooked four-pointed flash through a golden record, paint knocked out behind it, 64 to each side and the points a little further. The only cross in the game. Pivot in the middle.
        yield return Effect.Make("parry_burst", 176, 176, 12, 24, (c, i, t) =>
        {
            Pt m = new(88, 88); double ring = new[] { 34, 44, 50, 54, 57, 59, 61, 62, 63, 64, 64, 64 }[i], w = new[] { 14, 13, 11, 9, 7.5, 6, 5, 4, 3.4, 3, 2.6, 2.2 }[i], dry = Math.Max(0, i - 5) * .15;
            if (i is > 0 and < 7) for (int k = 0; k < 3; k++) Arc(c, 88, 88, ring - w - 4 - k * 5, ring - w - 4 - k * 5, i * 22 + k * 50, i * 22 + k * 50 + 200 - i * 24, 1.8, k == 1 ? Magenta : k == 0 ? Gilt : Lime); // grooves turning inside
            if (i < 6) { var s = new PixelCanvas(176, 176); Splat(s, m, new[] { 60, 70, 73, 74, 75, 75 }[i], 14, 97, i == 0 ? Gilt : Magenta); Hole(s, m, ring - w * .5); Dry(s, Math.Max(0, i - 2) * .2, 98); Wet(c, s, i == 0 ? Tangerine : Wine, 2); } // paint knocked out of the ring
            var r = new PixelCanvas(176, 176); Band(r, m, ring, ring, w, i == 0 ? Milk : Gilt); if (i > 0) Band(r, m, ring - 1, ring - 1, w * .42, Milk); Dry(r, dry, 91); Wet(c, r, i < 2 ? Tangerine : Magenta, 3);
            if (i < 9) // the flash: one fat four-pointed star with hollow sides, a little crooked; it opens in the middle and its points fly on as shards
            {
                List<Pt> Star(double s) { var o = new List<Pt>(); for (int k = 0; k < 4; k++) { double len = (k % 2 == 0 ? 84 : 76) * s; Pt a0 = new Pt(len, 0).Rotate(k * 90 - 10), b0 = new Pt((k % 2 == 0 ? 76 : 84) * s, 0).Rotate(k * 90 + 80); for (int q = 0; q < 14; q++) { double u = q / 14.0, v = 1 - u; o.Add(m + a0 * Math.Pow(v, 2.15) + b0 * Math.Pow(u, 2.15)); } } return o; }
                double thick = new[] { 1.06, 1, .98, .97, .96, .96, .96, .96, .96 }[i]; var a = new PixelCanvas(176, 176); if (i < 5) { var d = new PixelCanvas(176, 176); for (int k = 0; k < 4; k++) Spike(d, m, k * 90 + 35, 0, 56, 26 - i * 3, i == 0 ? Milk : Gilt); Hole(d, m, i < 2 ? 0 : 8 + i * 8); Wet(c, d, i == 0 ? Gilt : Tangerine, 2); }
                a.Poly(Star(thick), i == 0 ? Milk : Gilt); for (int k = 0; k < 4; k++) a.Limb(m, m + new Pt((k % 2 == 0 ? 80 : 72) * thick, 0).Rotate(k * 90 - 10), 6, 1.4, i == 0 ? Milk : Gilt); a.Poly(Star(thick * .82), Milk); if (i < 3) { a.Ellipse(m, 25 - i * 4, 25 - i * 4, i == 0 ? Milk : Gilt); a.Ellipse(m, 20 - i * 4, 20 - i * 4, Milk); }
                Hole(a, m, new[] { 0, 0, 0, 14, 26, 38, 48, 56, 63 }[i]); Dry(a, Math.Max(0, i - 5) * .2, 92); Wet(c, a, i == 0 ? Gilt : Magenta, 3);
            }
            if (i > 1) Spray(c, m, 52, 26, t, 20, [Gilt, Milk, Lime, Magenta], 95);
        }).With(unscaled: true, reducedStart: 2);

        // A word knocked back: bat on ball. A cream star at the contact, then the arrow of its flight tears away to the upper right. x -42..58. Pivot at the contact.
        yield return Effect.Make("word_return", 136, 120, 9, 24, (c, i, t) =>
        {
            Pt m = new(56, 66); double hole = new[] { 0, 0, 13, 24, 31, 36, 40, 42, 44 }[i]; var a = new PixelCanvas(136, 120);
            Burst(a, m, new[] { 40, 44, 45, 46, 46, 46, 46, 46, 46 }[i], .56, i == 0 ? Milk : Gilt); if (i < 5) Burst(a, m, 30, .55, i == 0 ? Milk : Milk); Hole(a, m, hole); Dry(a, Math.Max(0, i - 3) * .2, 101); Wet(c, a, i == 0 ? Gilt : Magenta, 3);
            Pt At(double q) => m + new Pt(-10 + q * 58, 8 - q * 14 - q * q * 28); double from = new[] { 0, 0, .12, .32, .5, .64, .76, .86, .93 }[i]; if (i > 0) { var b = new PixelCanvas(136, 120); Swash(b, At, from, 1, q => (3 + q * 8) * (1 - i * .06), Lime, Milk, 20 - i); Dry(b, Math.Max(0, i - 4) * .18, 102); Wet(c, b, Magenta, 3); }
            if (i is 1 or 2) { Bit(c, new(24, 40), 20, 6, Milk); Bit(c, new(30, 100), -35, 5, Gilt); } if (i > 0) Spray(c, m, 28, 22, t, 12, His, 103);
        }).With(unscaled: true, reducedStart: 1);

        // A word that breaks: its letters crack in half and tumble, 42 to each side.
        yield return Effect.Make("word_break", 144, 120, 9, 22, (c, i, t) =>
        {
            Pt m = new(72, 54); if (i < 3) { var a = new PixelCanvas(144, 120); Splat(a, m, 38 + i * 4, 10, 111, i == 0 ? Milk : Bamboo); Hole(a, m, i == 2 ? 24 : 0); Wet(c, a, Jade, 2); }
            for (int k = 0; k < 2; k++) for (int half = 0; half < 2; half++)
            {
                double end = .78 + Hash(k * 2 + half, 112) * .2; if (t > end) continue; Pt home = m + new Pt((k - .5) * 37, k * 4 - 2); double fly = Out(t) * 6, side = half == 0 ? -1 : 1; Pt away = new(k * 2 - 1, half == 0 ? -.9 : .5);
                Pt p = home + away * fly + new Pt(side * (i == 0 ? 0 : 2 + t * 9), t * t * 30 + side * t * 5); var g = new PixelCanvas(144, 120); Letter(g, "YO"[k], p, 42 - t * 8, i == 0 ? 0 : side * t * 70 + (Hash(k, 113) - .5) * 60 * t, i == 0 ? Milk : half == 0 ? Lime : Rgba.Lerp(Lime, Bamboo, .5));
                Pt cut = new Pt(1, 0).Rotate(24 + k * 13 + side * t * 70); for (int y = 0; y < 120; y++) for (int x = 0; x < 144; x++) { Pt d = new Pt(x + .5, y + .5) - p; double s = d.X * cut.X + d.Y * cut.Y + Math.Sin((d.X * -cut.Y + d.Y * cut.X) * .55) * 2.4; if (half == 0 ? s > 0 : s <= 0) g.Erase(x, y); }
                Dry(g, Math.Max(0, t - end + .42) * 2.0, 114 + k); Wet(c, g, Jade, 3);
            }
            if (i > 0) for (int k = 0; k < 12; k++) { if (t > .5 + Hash(k, 118) * .5) continue; Pt p = m + new Pt(14 + Out(t) * 32 * (.5 + Hash(k, 119) * .5), 0).Rotate(k * 30 + 11) + new Pt(0, t * t * 26); Bit(c, p, k * 40 + t * 300, 4.4 - t * 2.4, k % 3 == 0 ? Fog : k % 3 == 1 ? Lime : Gilt); }
        });

        // He listens. A slow record of see-through green stands round him, and arrows walk along its rim: whatever comes in goes round and comes back. 128 wide and high. Loops. Pivot on the floor.
        yield return Effect.Make("flow_guard", 152, 148, 8, 9, (c, i, _) => Guard(c, i), pivotY: 12).With(loop: true);
        // Someone swung. The record snaps to gold in one frame and its arrows turn outwards. Same cell; the pivot is the middle of the ring.
        yield return Effect.Make("flow_caught", 152, 148, 8, 24, (c, i, t) =>
        {
            Pt m = new(76, 76); double r = new[] { 58, 62, 64, 65, 66, 66, 66, 66 }[i], w = new[] { 12, 10, 8.5, 7, 5.5, 4.5, 3.6, 3 }[i]; var a = new PixelCanvas(152, 148);
            for (int k = 0; k < 2 && i < 5; k++) Arc(c, 76, 76, r - w - 6 - k * 8 - i * 3, r - w - 6 - k * 8 - i * 3, k * 120 + i * 40, k * 120 + i * 40 + 250 - i * 40, 2.4 - i * .3, k == 0 ? Gilt : Milk);
            Band(a, m, r, r, w, i == 0 ? Milk : Gilt); if (i > 0) Band(a, m, r, r, w * .4, Milk); Dry(a, Math.Max(0, i - 3) * .19, 121); Wet(c, a, i == 0 ? Gilt : Brass, 3);
            if (i < 6) for (int k = 0; k < 8; k++) { double g = k * 45 + 22.5; Pt d = new Pt(1, 0).Rotate(g); var h = new PixelCanvas(152, 148); Head(h, m + d * (r - 7 - w * .2), d, 11 - i, i == 0 ? Milk : k % 2 == 0 ? Lime : Gilt); Dry(h, Math.Max(0, i - 3) * .3, 122 + k); Wet(c, h, Jade, 1); }
        }, pivotY: 72).With(reducedStart: 1);

        // His wide sweep: x -52..108, the head of the microphone in front of the stroke. Pivot a third of a unit in front of his axis at the height of the hit.
        yield return Effect.Make("staff_sweep", 208, 128, 9, 24, (c, i, _) =>
        {
            Pt At(double q) { double g = (196 - q * 232) * Math.PI / 180; return new(98 + Math.Cos(g) * 78, 58 + Math.Sin(g) * (27 + q * 4)); }
            if (i is > 0 and < 7) { var u = new PixelCanvas(208, 128); Swash(u, q => At(q) + new Pt(-6, -13), .3 + i * .08, .93, q => 1 + q * 4.5, Gilt, Gilt, 0); Dry(u, i * .1, 135); Wet(c, u, Jade, 1); }
            Cut(c, At, i, 16, 0, Lime, Gilt, Jade, 131, 6, 1.5); if (i < 5) MicHead(c, At(i == 0 ? .72 : 1), At(1) - At(.96), 13 - i * .8); if (i > 0) Fling(c, At(1), At(1) - At(.94), i / 8.0, 13, Boss, 133);
        }, pivotX: 70, pivotY: 66).With(reducedStart: 1);

        // The staff comes down: slabs of the floor, a crown of paint and rolling dust, 80 to each side, 74 up. Pivot on the floor.
        yield return Effect.Make("staff_slam", 208, 112, 12, 22, (c, i, t) =>
        {
            const double x = 104, fy = 96; var balls = new List<(double, double, double)>(); double go = Out(t); Crack(c, new(x, fy), 78, i, 12, 141);
            for (int k = 0; k < 22; k++) { double side = k % 2 == 0 ? -1 : 1, v = k / 21.0; balls.Add((x + side * (20 + v * 22 + go * (14 + v * 20)), fy - 3 - Hash(k, 142) * (8 + go * 13), (6 + Hash(k, 143) * 6) * (i == 0 ? .8 : 1) * (1 - t * .95))); }
            var d = new PixelCanvas(208, 112); Cloud(d, balls, Rgba.Lerp(Fog, Milk, .45), Fog, Rgba.Lerp(Fog, Concrete, .6)); Dry(d, Math.Max(0, i - 5) * .13, 144); d.Outline(Night); Floor(d, fy + 5); c.Blit(d, 0, 0);
            Splash(c, x, fy + 1, 58 + go * 8, new[] { 50, 72, 76, 74, 66, 55, 42, 30, 19, 11, 6, 3 }[i], 11, 145, i, Math.Max(0, i - 4) * .13, Lime, Gilt, Jade);
            if (i < 9) for (int k = 0; k < 8; k++) { double side = k < 4 ? -1 : 1, n = k % 4, q = Math.Min(1, t * 1.3), h = Math.Sin(q * 3.0) * (28 + Hash(k, 147) * 34); Slab(c, new(x + side * (18 + n * 13 + go * (8 + n * 5)), fy - 6 - h), side * (20 + n * 14) + t * side * 170, 10 - n * 1.2 - t * 3); }
            if (i > 0) Spray(c, new(x, fy - 24), 54, 28, t, 11, Boss, 148, 26, fy);
        }, pivotY: 16).With(reducedStart: 1);

        // A can bursts: four colors over each other, dripping. 64 to each side.
        yield return Effect.Make("paint_burst", 160, 168, 11, 22, (c, i, t) =>
        {
            Pt m = new(80, 78); double[] grow = [.8, 1, 1.03, 1.05, 1.06, 1.06, 1.06, 1.06, 1.06, 1.06, 1.06, 1.06, 1.06]; double dry = Math.Max(0, i - 4) * .14;
            foreach (var (k, col, side, r, off) in new[] { (0, Sky, Rgba.Hex("23609A"), 62.0, new Pt(-3, 3)), (1, Tangerine, Rgba.Hex("A8431C"), 54.0, new Pt(6, -4)), (2, Lime, Jade, 45.0, new Pt(-5, -2)), (3, Gilt, Brass, 32.0, new Pt(3, 3)) })
            {
                var a = new PixelCanvas(160, 168); Splat(a, m + off, r * grow[i], 11 + k, 151 + k * 7, i == 0 ? k > 1 ? Milk : col : col); for (int q = 0; q < 4 && i > 1; q++) Drip(a, m + off + new Pt((q - 1.5) * r * .42, r * .42), Math.Min(i - 1, 7) * (2.2 + Hash(q, 155 + k) * 3), 2.6, col);
                Hole(a, m, new[] { 0, 0, 0, 12, 22, 30, 37, 42, 46, 50, 53, 55, 57 }[i] * (k == 3 ? .8 : 1)); Dry(a, dry, 156 + k); Wet(c, a, side, i < 7 ? 2 : 1);
            }
            if (i < 2) { var a = new PixelCanvas(160, 168); Splat(a, m, 26 - i * 8, 8, 160, Milk); a.Outline(Night); c.Blit(a, 0, 0); } if (i > 0) Spray(c, m, 46, 28, t, 20, [Sky, Tangerine, Lime, Gilt], 161);
        }).With(reducedStart: 2);

        // A record turns on the spot: sparks torn off its edge in arcs, an arrow bending back. 32 to each side.
        yield return Effect.Make("vinyl_scratch", 88, 72, 8, 24, (c, i, t) =>
        {
            Pt m = new(44, 42); for (int k = 0; k < 3; k++) { double r = 4 + k * 3.6, g = -190 + k * 40 + (i % 2 == 0 ? 0 : 34); if (i < 6) Arc(c, 44, 42, r + 1, r + 1, g, g + 210 - i * 30, 1.5, k % 2 == 0 ? Milk : Gilt, false); } // the needle jumping to and fro
            Pt At(double q) { double g = (24 - q * 214) * Math.PI / 180; return new(44 + Math.Cos(g) * 19, 42 + Math.Sin(g) * 19); } var a = new PixelCanvas(88, 72); double from = new[] { 0, 0, .12, .3, .48, .62, .74, .85 }[i];
            Swash(a, At, from, i == 0 ? .8 : 1, q => 2.4 + q * 2.6, i == 0 ? Milk : Lime, i == 0 ? Milk : Gilt, 10 - i * .6); Dry(a, Math.Max(0, i - 4) * .22, 171); Wet(c, a, Jade, 1);
            for (int k = 0; k < 9; k++) { if (t > .5 + Hash(k, 172) * .5) continue; double g = -78 + k * 17 + Hash(k, 174) * 8, d = 25 + Out(t) * (6 + Hash(k, 173) * 8), l = (k % 2 == 0 ? 10 : 6) * (1 - t * .7); Pt p = m + new Pt(d, 0).Rotate(g), q = p + new Pt(l, 0).Rotate(g + 34) + new Pt(0, t * t * 8); c.Limb(p, q, 2.4, 1.6, Night); c.Limb(p, q, 1.3, .7, k % 3 == 0 ? Milk : k % 3 == 1 ? Gilt : Tangerine); } // sparks leave the edge along the turn
        });

        // Headspin: a low wake that turns with him, 128 wide, dust in front and arrows of paint round it. Loops (half a turn of two arrows). Pivot on the floor.
        yield return Effect.Make("spin_wake", 152, 56, 6, 18, (c, i, _) =>
        {
            var balls = new List<(double, double, double)>(); for (int k = 0; k < 20; k++) { double g = (k + i / 3.0) / 20 * 2 * Math.PI; balls.Add((76 + Math.Cos(g) * 60, 37 + Math.Sin(g) * 6, k % 2 == 0 ? 7.5 : 5)); }
            var d = new PixelCanvas(152, 56); Cloud(d, balls, Fog, Rgba.Lerp(Fog, Concrete, .5), Concrete); d.Outline(Night); c.Blit(d, 0, 0); Whirl(c, 76, 36, 54, 11, 2, i * 30, 8, 13, [Lime, Gilt], Jade, 2);
        }, pivotY: 16).With(loop: true);

        // The night express. Use and size as wreck_wall: solid for x 160..880 over the full height, moving with its nose (left) first.
        yield return Effect.Make("wreck_train", 1024, 416, 1, 1, (c, _, _) => Train(c));
    }

    // ---- bigger pictures ----

    static Effect Boom(string name, double reach, double tall, int n, int big) => Effect.Make(name, (int)reach * 2 + 24, (int)tall + 40, n, 22, (c, i, t) =>
    {
        double x = c.Width / 2.0, fy = c.Height - 14, flat = 5 + big * 2.2, late = Math.Max(0, i - (n - 6)); var a = new PixelCanvas(c.Width, c.Height); double w = Math.Max(3, 8 + big * 2 - i * 1.4);
        for (int k = 0; k < big + 1; k++) Arc(c, x, fy, reach * (.78 - k * .17) + i * 1.5, flat * (.78 - k * .17), i * 25 + k * 70, i * 25 + k * 70 + 250 - i * 18, 1.6, k % 2 == 0 ? Gilt : Magenta); // grooves
        Ellipse2(a, x, fy, reach - 2, flat, w, i == 0 ? Milk : big == 2 ? Lime : Gilt, i == 0 ? Milk : big == 2 ? Gilt : Lime); Dry(a, late * .19, 181 + big); Wet(c, a, Magenta, 1);
        double[] rise = [.86, 1, .97, .86, .7, .52, .36, .22, .12, .07, .04]; double up = rise[Math.Min(rise.Length - 1, (int)(i * 9.0 / n))] * tall;
        foreach (int m in new[] { -1, 1 }) // a wave at each end, curling outwards
        {
            var b = new PixelCanvas(c.Width, c.Height); int lobes = 2 + big;
            for (int k = 0; k < lobes; k++)
            {
                double v = k / (double)lobes, h = up * (1 - v * .6) * (.9 + Hash(k, big) * .12), at = reach - 24 - v * reach * .48; Tongue(b, new(x + m * at, fy), new(x + m * (at + 2), fy - h * .7), new(x + m * (at + 15 + big - v * 6), fy - h), 6 + big * 1.4 - v * 2.5, 3 + big * .4 - v, k % 2 == 0 == (big != 2) ? Gilt : Lime);
            }
            if (i == 0) b = b.Silhouette(Milk); Dry(b, late * .17, 185 + big + m); Wet(c, b, i == 0 ? Gilt : Magenta, 2, fy + 3);
            if (i > 0 && i < n - 1) { var h = new PixelCanvas(c.Width, c.Height); double z = 7 + big * 2.2; Pt tip = new(x + m * (reach - z * 1.1), fy - 2); Swash(h, q => new(x + m * (reach * (.45 + i * .03) + q * (reach * (.55 - i * .03) - z * 1.4)), fy - 3), 0, 1, q => 2 + q * big * 1.1, Milk, Milk, z); Dry(h, late * .19, 189 + big); Wet(c, h, Magenta, 2, fy + 8); }
        }
        if (i > 0) foreach (int m in new[] { -1, 1 }) for (int k = 0; k < 3 + big * 2; k++) { double end = .5 + Hash(k, 190 + m) * .5, q = t / end; if (q > 1) continue; Pt p = new(x + m * (reach * (.4 + Hash(k, 191 + m) * .42) + q * 16), fy - 6 - Math.Sin(.5 + q * 2.6) * (tall * (.55 + Hash(k, 192 + m) * .6))); if (p.Y > 4) Drop(c, p, m > 0 ? -70 + q * 140 : 250 - q * 140, 3.2 - t * 1.4, His[k % 4]); }
    }, pivotY: 14).With(reducedStart: 1);

    static void Mic(PixelCanvas c, double reach, double slack, int i, double dry, bool back)
    {
        const double y = 32, x = 8; Pt end = new(x + reach - 46, y); // where the cord meets the hilt
        Pt Cord(double q) => new(x + (end.X - x) * q, y + Math.Sin(q * (back ? Math.Min(15, reach * .11) : 11) + i * 1.9) * slack * Math.Sin(q * 3.14));
        if (!back && i < 4 || back && i < 4)
        {
            var s = new PixelCanvas(216, 64); // the air it tears
            if (back) Swash(s, q => new(x + Math.Min(196, reach + 26 - q * 60), y), 0, 1, q => 2 + q * 7, i == 0 ? Milk : Lime, Gilt, 0); else Swash(s, q => new(x + 8 + q * (reach - 40), y), i * .24, 1, q => 1.5 + q * 8.5 * (1 - i * .15), i == 0 ? Milk : Gilt, Lime, 0);
            Dry(s, dry, 15 + i); Wet(c, s, Magenta, 2);
        }
        for (int pass = 0; pass < 3; pass++) for (double q = 0; q <= 1; q += .003) { Pt p = Cord(q); if (pass == 0) c.Ellipse(p, 2.8, 2.8, Night); else if (pass == 1) c.Ellipse(p, 1.7, 1.7, Mod(q * reach, 12) < 5 ? Gilt : Magenta); }
        var a = new PixelCanvas(216, 64); double tilt = i is 0 ? 0 : (back ? -4 : 5) * Math.Sin(i * 2.2); Pt P(double u, double v) => end + new Pt(u, v).Rotate(tilt);
        a.Limb(P(0, 0), P(12, 0), 2.6, 2.6, (t, _) => (int)(t * 5) % 2 == 0 ? Magenta : Milk); a.Poly([P(11, -6), P(15, -6), P(15, 6), P(11, 6)], Gilt);
        a.Poly([P(15, -3.4), P(38, -4), P(47, 1.6), P(34, 3.4), P(15, 3)], (px, py) => (new Pt(px, py) - end).Rotate(-tilt).Y < 0 ? Milk : Rgba.Hex("C9D2E6")); a.Outline(Night); c.Blit(a, 0, 0);
        if (!back && i == 1) { c.Rect(199 - 9, 32, 19, 2, Milk); c.Rect(199, 32 - 10, 2, 22, Milk); }
    }

    static void Guard(PixelCanvas c, int i)
    {
        Pt m = new(76, 76); double breathe = Math.Sin(i * Math.PI / 4) * 1.2; var a = new PixelCanvas(152, 148);
        for (int y = 0; y < 148; y++) for (int x = 0; x < 152; x++) // the record itself: a thin glassy green with grooves and a slow gleam
        {
            Pt p = new Pt(x + .5, y + .5) - m; double r = p.Length; if (r > 57) continue; double g = Mod(Math.Atan2(p.Y, p.X) * 180 / Math.PI - i * 22.5, 180); bool groove = Mod(r + breathe, 11) < 1.5 && r > 20;
            c.Px[y * 152 + x] = groove ? (g < 26 ? Milk.WithAlpha(150) : Lime.WithAlpha(105)) : Jade.WithAlpha(44);
        }
        Band(a, m, 62, 62, 4.6, Lime); a.Outline(Night); c.Blit(a, 0, 0); Arc(c, 76, 76, 60.5, 60.5, 0, 360, 1.3, Milk, false);
        for (int k = 0; k < 4; k++) // the arrows walk round, a quarter turn per loop
        {
            double g = k * 90 + i * 11.25; Pt At(double q) => m + new Pt(60, 0).Rotate(g - 42 + q * 42); var b = new PixelCanvas(152, 148); Swash(b, At, 0, 1, q => 2.6 + q * 2.4, k % 2 == 0 ? Gilt : Milk, Milk, 9.5); Wet(c, b, Jade, 2);
        }
    }

    /// <summary>n arrow strokes chasing each other on an ellipse; the far half is drawn first and darker when it lies flat.</summary>
    static void Whirl(PixelCanvas c, double cx, double cy, double rx, double ry, int n, double turn, double w, double head, Rgba[] cols, Rgba side, int depth)
    {
        bool lying = ry < rx * .7; double span = 360.0 / n * .8;
        foreach (int k in Enumerable.Range(0, n).OrderBy(k => Math.Sin((k * 360.0 / n + turn + span * .6) * Math.PI / 180)))
        {
            double g0 = k * 360.0 / n + turn; Pt At(double q) { double g = (g0 + q * span) * Math.PI / 180; return new(cx + Math.Cos(g) * rx, cy + Math.Sin(g) * ry); } double Near(double q) => lying ? .72 + .28 * Math.Sin((g0 + q * span) * Math.PI / 180) : 1;
            var a = new PixelCanvas(c.Width, c.Height); Swash(a, At, 0, 1, q => (1.2 + (w - 1.2) * Math.Pow(q, .7)) * Near(q), cols[k % cols.Length], lying ? Milk : Milk, head * Near(1)); Wet(c, a, side, depth);
        }
    }

    /// <summary>A brush crescent with an arrow at its end, over eight frames: big, whole, then its tail runs dry.</summary>
    static void Cut(PixelCanvas c, Func<double, Pt> at, int i, double w, double head, Rgba face, Rgba stripe, Rgba side, int seed, int drips, double swell = .75)
    {
        double from = new[] { 0, 0, .08, .24, .42, .58, .7, .8, .87 }[i], to = i == 0 ? .84 : 1, thin = new[] { 1, 1, .92, .8, .66, .52, .4, .3, .22 }[i]; var a = new PixelCanvas(c.Width, c.Height);
        for (int k = 0; k < drips && i > 1; k++) { double q = .34 + k * .56 / drips; if (q < from) continue; Drip(a, at(q) + new Pt(0, w * .3 * thin), Math.Min(i, 6) * (2 + Hash(k, seed) * 3.2), 2.4, face); }
        Swash(a, at, from, to, q => (1.5 + (w - 1.5) * Math.Pow(q, swell)) * thin * (head > 0 ? 1 - .5 * Math.Clamp((q - .74) / .2, 0, 1) : Math.Min(1, (1 - q) * 9 + .35)), i == 0 ? Milk : face, i == 0 ? Milk : stripe, head * Math.Max(.55, thin)); if (i > 0) for (int k = 0; k < 4; k++) { double v = new[] { -.62, -.12, .3, .7 }[k], end = Math.Min(.8, from + .16 + Hash(k, seed + 3) * .3); for (double q = from; q < end; q += .003) { Pt d = at(q + .01) - at(q - .01); Pt p = at(q) + new Pt(-d.Y, d.X) * (v * (1.5 + (w - 1.5) * Math.Pow(q, swell)) * thin / Math.Max(1e-6, d.Length)); a.Erase((int)p.X, (int)p.Y); if (q < end - .08) a.Erase((int)p.X, (int)p.Y + 1); } } // bristles run dry in the tail
        Dry(a, Math.Max(0, i - 3) * .2, seed + 1); Wet(c, a, i == 0 ? face : side, i < 5 ? 3 : 2);
    }

    static void Train(PixelCanvas c)
    {
        Rgba steel = Rgba.Hex("5C6473"), light = Rgba.Hex("8A94A5"), dark = Coal, under = Rgba.Hex("191B22");
        double Nose(double y) => y < 30 ? 150 - y : y < 310 ? 120 - 44 * Math.Sin(Math.Clamp((y - 30) / 280, 0, 1) * 1.9) : 80 + (y - 310) * .7;
        double Tail(double y) => 900 + Hash((int)(y / 9), 201) * 56;
        for (int y = 0; y < 416; y++) for (int x = 0; x < 1024; x++)
        {
            if (x < Nose(y) || x > Tail(y)) continue; int yy = y; Rgba k;
            if (y < 26) k = y > 22 ? Night : y is > 8 and < 12 ? steel : Mod(x, 90) < 34 && y > 11 ? Concrete : dark; // roof gear
            else if (y < 44) k = y < 29 ? light : steel; else if (y < 50) k = Gilt; else if (y < 54) k = Night;
            else if (y < 338) k = Mod(y, 14) < 2 ? Concrete : Mod(y, 14) < 4 ? light : steel; // ribbed side
            else if (y < 346) k = Lime; else if (y < 350) k = Night; else k = Hash(x / 40, y / 5) < .3 ? dark : under;
            c.Set(x, y, k);
        }
        // cab: the slanted front window and the lamp
        c.Poly([new(116, 92), new(178, 92), new(178, 190), new(98, 190)], Night); c.Poly([new(121, 97), new(173, 97), new(173, 185), new(104, 185)], (x, y) => Mod(x + y, 60) < 16 ? Milk : y < 140 ? Butter : Gilt); c.Rect(146, 92, 5, 98, Night);
        c.Limb(new(128, 160), new(128, 185), 13, 17, Night); c.Ellipse(new(128, 143), 12, 13, Night); // the driver
        foreach (double y in new[] { 240.0, 286 }) { c.Ellipse(new(98, y), 19, 19, Night); c.Ellipse(new(98, y), 16, 16, Gilt); c.Ellipse(new(97, y), 12, 12, Milk); for (int q = 0; q < 70; q++) for (int s = -1; s <= 1; s += 1) { int px = 78 - q, py = (int)(y + s * q * .22); if (Mod(q, 9) < 6) c.Rect(px, py, 1, 3, s == 0 ? Milk : Butter); } }
        // windows and doors
        void Window(int x, int w, int seed)
        {
            c.Rect(x - 5, 82, w + 10, 106, Night); c.Rect(x - 3, 84, w + 6, 102, light); c.Rect(x, 87, w, 96, Night); c.Shade(x + 2, 89, x + w - 3, 180, (px, py) => Mod(px + py, 120) < 14 ? Milk : py < 112 ? Butter : py < 150 ? Gilt : Rgba.Lerp(Gilt, Brass, .5));
            c.Rect(x + 2, 104, w - 4, 2, Brass); for (int s = 0; s < w / 26; s++) { int sx = x + 14 + s * 26; c.Rect(sx, 104, 2, 12, Brass); Band(c, new(sx + 1, 121), 6, 6, 2, Brass); } // straps, all swinging the same way
            for (int p = 0; p < w / 40; p++) { double px = x + 24 + p * 42 + Hash(p, seed) * 10, py = 138 + Hash(p, seed + 1) * 16; var who = new PixelCanvas(1024, 416); who.Ellipse(new(px, py), 11, 12, Night); who.Limb(new(px, py + 20), new(px, 190), 15, 18, Night); if (Hash(p, seed + 2) < .5) { who.Ellipse(new(px - 8, py - 10), 5, 5, Night); who.Ellipse(new(px + 8, py - 10), 5, 5, Night); } else who.Poly([new(px - 19, py - 4), new(px, py - 18), new(px + 19, py - 4)], Night); for (int yy = 89; yy < 181; yy++) for (int xx = x + 2; xx < x + w - 2; xx++) if (who.Get(xx, yy).A > 0) c.Set(xx, yy, Night); }
        }
        void Door(int x) { c.Rect(x, 66, 78, 274, Night); foreach (int s in new[] { 3, 40 }) { c.Rect(x + s, 70, 35, 266, Fog); c.Rect(x + s, 70, 3, 266, light); c.Rect(x + s + 6, 88, 23, 96, Night); c.Shade(x + s + 8, 90, x + s + 26, 181, (px, py) => Mod(px + py, 120) < 14 ? Milk : py < 130 ? Butter : Gilt); } }
        Window(200, 150, 211); Door(374); Window(476, 180, 221); Door(680); Window(782, 104, 231);
        for (int x = 196; x < 900; x += 24) c.Rect(x, 60, 3, 3, x % 48 == 4 ? Night : light);
        // pieces sprayed over everything below the glass, and one that never cared about the glass
        void Piece(Action<PixelCanvas> draw, Rgba side, int depth, Rgba key) { var a = new PixelCanvas(1024, 416); draw(a); Wet(c, a, side, depth, 999, key); }
        Piece(a => { Splat(a, new(300, 262), 92, 13, 241, Sky); Splat(a, new(566, 260), 100, 14, 243, Tangerine); Splat(a, new(800, 258), 88, 13, 245, Magenta); for (int k = 0; k < 14; k++) Drip(a, new(240 + k * 46, 290), 20 + Hash(k, 246) * 46, 4, k < 4 ? Sky : k < 9 ? Tangerine : Magenta); }, Concrete, 2, Night);
        Piece(a => { Word(a, "YO", new(268, 262), 96, -7, Gilt, Tangerine); Swash(a, q => new(196 + q * -46, 318 - Math.Sin(q * 3) * 14), 0, 1, _ => 9, Gilt, Milk, 24); }, Wine, 8, Milk);
        Piece(a => { Word(a, "YEAH", new(574, 260), 104, 4, Lime, Bamboo); Swash(a, q => new(690 + q * 34, 226 - q * 46), 0, 1, _ => 9, Lime, Milk, 24); }, Jade, 9, Milk);
        Piece(a => { Word(a, "OK", new(812, 262), 92, -5, Sky, Rgba.Hex("2C7DC4")); }, Rgba.Hex("1D3F78"), 8, Milk);
        { var a = new PixelCanvas(1024, 416); Panda(a, new(413, 150), 104, -8); a.Outline(Night, true); a.Outline(Milk, true); a.Outline(Milk); a.Outline(Night); c.Blit(a, 0, 0); }
        Piece(a => CrownTag(a, new(268, 188), 58, -8), Brass, 3, Night); Piece(a => CrownTag(a, new(832, 192), 46, 7), Brass, 3, Night);
        // wheels, and what flies off the rails
        for (int k = 0; k < 7; k++) { double x = 190 + k * 108 + (k % 2 == 0 ? 0 : -38); c.Ellipse(new(x, 392), 35, 35, Night); c.Ellipse(new(x, 392), 31, 31, Concrete); c.Ellipse(new(x, 392), 24, 24, steel); c.Ellipse(new(x, 392), 9, 9, Night); for (int q = 0; q < 3; q++) c.Limb(new Pt(x, 392) + new Pt(11, 0).Rotate(q * 120 + k * 31), new Pt(x, 392) + new Pt(21, 0).Rotate(q * 120 + k * 31), 3, 3, light); }
        for (int k = 0; k < 60; k++) { Pt p = new(150 + Hash(k, 251) * 850, 414 - Hash(k, 252) * Hash(k, 253) * 70), q = p + new Pt(12 + Hash(k, 254) * 26, -4 - Hash(k, 255) * 10); c.Limb(p, q, 2.2, 1.4, Night); c.Limb(p, q, 1.2, .6, k % 3 == 0 ? Milk : k % 3 == 1 ? Gilt : Tangerine); }
        // speed: long torn streaks over the side and behind the last door
        for (int k = 0; k < 46; k++) { int y = (int)(8 + Hash(k, 261) * 400), x = (int)(190 + Hash(k, 262) * 700), l = (int)(30 + Hash(k, 263) * 90); c.Rect(x, y, l, 2, k % 4 == 0 ? Milk : k % 4 == 1 ? Fog : light); }
        for (int k = 0; k < 70; k++) { int y = (int)(Hash(k, 264) * 412), x = (int)(880 + Hash(k, 265) * 50), l = (int)(20 + Hash(k, 266) * 80); c.Rect(x, y - 1, l + 1, 5, Night); c.Rect(x, y, l, 3, new[] { Fog, Concrete, Gilt, Lime, Sky, Magenta }[k % 6]); }
    }

    // ---- The vocabulary ----

    /// <summary>Turns flat shapes into wet paint: a thick side below right, a dark lower lip, a cream gloss at the upper left, an ink line round it all.</summary>
    static void Wet(PixelCanvas c, PixelCanvas a, Rgba side, int depth, double floor = 9999, Rgba? key = null)
    {
        int w = a.Width, h = a.Height; var m = a.Px.Select(p => p.A > 127).ToArray(); bool M(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && m[y * w + x]; var o = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { if (!M(x, y)) continue; for (int d = 1; d <= depth; d++) o.Set(x + (d + 1) / 2, y + d, side); }
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (!M(x, y)) continue; Rgba k = a.Px[y * w + x];
            if (!M(x, y + 1) || !M(x + 1, y + 2)) k = Rgba.Lerp(k, side, .42); else if (M(x - 1, y - 1) && M(x, y - 1) && !M(x - 2, y - 3) && M(x + 3, y + 3) && Mod(x * 1.0 + y * 2, 23) > 4) k = k == Milk ? Rgba.Hex("FFFFFF") : Milk;
            o.Px[y * w + x] = k;
        }
        o.Outline(Night, true); if (key is { } line) { o.Outline(line, true); o.Outline(line); o.Outline(Night); } Floor(o, floor); c.Blit(o, 0, 0);
    }

    static void Floor(PixelCanvas c, double y0) { for (int y = Math.Max(0, (int)y0); y < c.Height; y++) for (int x = 0; x < c.Width; x++) c.Erase(x, y); }
    static void Hole(PixelCanvas c, Pt m, double r) { if (r <= 0) return; for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { Pt d = new Pt(x + .5, y + .5) - m; if (d.Length < r + Math.Sin(Math.Atan2(d.Y, d.X) * 7) * r * .08) c.Erase(x, y); } }

    /// <summary>How everything here ends: round holes open in the paint until only islands are left. amount 0..1.</summary>
    static void Dry(PixelCanvas c, double amount, int seed)
    {
        if (amount <= 0) return; const double cx = 8, cy = 11; double cut = amount >= 1 ? 2 : .16 + amount * .68; double S(double t) => t * t * (3 - 2 * t);
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            double u = x / cx, v = y / cy; int ix = (int)u, iy = (int)v; double fu = S(u - ix), fv = S(v - iy); double n = (Hash(ix, iy * 31 + seed) * (1 - fu) + Hash(ix + 1, iy * 31 + seed) * fu) * (1 - fv) + (Hash(ix, iy * 31 + 31 + seed) * (1 - fu) + Hash(ix + 1, iy * 31 + 31 + seed) * fu) * fv; if (n < cut) c.Erase(x, y);
        }
        var m = c.Px.Select(p => p.A > 0).ToArray(); int W = c.Width; bool M(int x, int y) => c.Inside(x, y) && m[y * W + x]; for (int y = 0; y < c.Height; y++) for (int x = 0; x < W; x++) if (M(x, y) && (M(x - 1, y) ? 1 : 0) + (M(x + 1, y) ? 1 : 0) + (M(x, y - 1) ? 1 : 0) + (M(x, y + 1) ? 1 : 0) < 2) c.Erase(x, y);
    }

    /// <summary>A fat stroke along a path, with a stripe on its inner side and an arrowhead at the end.</summary>
    static void Swash(PixelCanvas c, Func<double, Pt> at, double from, double to, Func<double, double> w, Rgba face, Rgba stripe, double head)
    {
        for (double q = from; q <= to; q += .004) { double z = w(q); c.Ellipse(at(q), z, z, face); }
        for (double q = from + .06; q <= to - .02; q += .004) { double z = w(q); if (z < 3.4) continue; Pt d = at(q + .01) - at(q - .01); double l = Math.Max(1e-6, d.Length); Pt n = new(-d.Y / l, d.X / l); if (n.Y < 0) n = n * -1; c.Ellipse(at(q) + n * (z * .42), z * .3, z * .3, stripe); }
        if (head > 0) Head(c, at(to), at(to) - at(to - .03), head, face);
    }

    /// <summary>Graffiti arrowhead: swept barbs, a fat point.</summary>
    static void Head(PixelCanvas c, Pt p, Pt dir, double s, Rgba col)
    {
        double g = Math.Atan2(dir.Y, dir.X) * 180 / Math.PI; Pt Q(double x, double y) => p + new Pt(x * s, y * s).Rotate(g); Pt[] o = [Q(1.05, 0), Q(-.42, -1.0), Q(-.12, -.3), Q(-.12, .3), Q(-.42, 1.0)]; c.Poly(o, col); double r = Math.Max(1, s * .13); foreach (var (a, b) in new[] { (0, 1), (1, 2), (2, 3), (3, 4), (4, 0) }) c.Limb(o[a], o[b], r, r, col);
    }

    static void Splat(PixelCanvas c, Pt m, double r, int lobes, int seed, Rgba col)
    {
        c.Ellipse(m, r * .56, r * .54, col);
        for (int k = 0; k < lobes; k++)
        {
            double g = k * 360.0 / lobes + (Hash(k, seed) - .5) * 220 / lobes, len = r * (k % 2 == 0 ? .82 + Hash(k, seed + 1) * .18 : .6 + Hash(k, seed + 1) * .14), ball = r * (.07 + Hash(k, seed + 2) * .07); Pt d = new Pt(1, 0).Rotate(g);
            c.Limb(m + d * (r * .36), m + d * (r * .66), r * .24, r * .075, col); c.Limb(m + d * (r * .6), m + d * (len - ball), r * .07, ball * .8, col); c.Ellipse(m + d * (len - ball), ball, ball, col);
        }
    }

    static void Burst(PixelCanvas c, Pt m, double r, double inner, Rgba col) => c.Poly(Enumerable.Range(0, 22).Select(k => m + new Pt(k % 2 == 1 ? r * inner : r * (k % 4 == 0 ? 1 : .8), 0).Rotate(k * 360.0 / 22 - 34)).ToList(), col);

    /// <summary>Paint jumping off the floor: points with a ball on each, highest in the middle, like the crown over a tag.</summary>
    static void Crown(PixelCanvas c, double x, double fy, double half, double tall, int points, int seed, Rgba col, Rgba balls)
    {
        if (tall < 3) return; double mid = (points - 1) / 2.0; c.Poly([new(x - half * .86, fy - tall * .3), new(x + half * .86, fy - tall * .3), new(x + half * .66, fy + 4), new(x - half * .66, fy + 4)], col);
        for (int k = 0; k < points; k++)
        {
            double q = (k - mid) / mid, h = tall * (1 - Math.Abs(q) * .42) * (.92 + Hash(k, seed) * .12); Pt foot = new(x + q * half * .62, fy - tall * .1), tip = new(x + q * half, fy - h + 4);
            c.Limb(foot, tip, half / points * .95, 1.8, col); double b = Math.Max(1.6, Math.Min(5.4, tall * .1)); c.Ellipse(tip, b, b, balls);
        }
    }

    /// <summary>One tongue of thrown paint: fat at the root, bent, a ball at its tip.</summary>
    static void Tongue(PixelCanvas c, Pt a, Pt b, Pt e, double w, double ball, Rgba col) { for (double q = 0; q <= 1; q += .02) { double u = 1 - q, z = w * Math.Pow(u, 1.3) + 1.7; c.Ellipse(a * (u * u) + b * (2 * u * q) + e * (q * q), z, z, col); } c.Ellipse(e, ball, ball, col); }

    /// <summary>A splash off the floor: a dark row of tongues behind a bright one, every one its own height, bending outwards.</summary>
    static void Splash(PixelCanvas c, double x, double fy, double half, double tall, int n, int seed, int i, double dry, Rgba front, Rgba second, Rgba side)
    {
        if (tall < 5) return; for (int row = 0; row < 2; row++)
        {
            var b = new PixelCanvas(c.Width, c.Height); int count = row == 0 ? n - 1 : n; double size = row == 0 ? 1 : .72;
            for (int k = 0; k < count; k++) { double q = count == 1 ? 0 : k * 2.0 / (count - 1) - 1, h = tall * size * (1 - q * q * .45) * (.62 + Hash(k, seed + row) * .38), foot = x + q * half * .72; Tongue(b, new(foot, fy), new(foot + q * half * .1, fy - h * .75), new(x + q * half * (.98 - row * .1) + (Hash(k, seed + 5) - .5) * 5, fy - h + 5), Math.Min(6.5, tall * .115) * (row == 0 ? 1 : .8), Math.Min(4.6, 1.5 + tall * .05) * (.7 + Hash(k, seed + 7) * .5), i == 0 ? Milk : row == 0 ? second : front); }
            b.Ellipse(new(x, fy), half * .8, Math.Min(6, tall * .12), i == 0 ? Milk : row == 0 ? second : front); Dry(b, dry, seed + 9 + row); Wet(c, b, i == 0 ? Gilt : side, row == 0 ? 1 : 3, fy + 5);
        }
    }

    /// <summary>Drops leaving the end of a stroke in the direction it was going.</summary>
    static void Fling(PixelCanvas c, Pt from, Pt dir, double t, int n, Rgba[] cols, int seed)
    {
        double g = Math.Atan2(dir.Y, dir.X) * 180 / Math.PI; for (int k = 0; k < n; k++) { double end = .5 + Hash(k, seed) * .5; if (t > end) continue; double a = g + (Hash(k, seed + 1) - .5) * 80, d = 24 + Out(t) * (8 + Hash(k, seed + 2) * 34); Pt p = from + new Pt(d, 0).Rotate(a) + new Pt(0, t * t * 20); Drop(c, p, a * (1 - t * .5) + 45 * t, (k % 3 == 0 ? 3.6 : 2.5) * (1 - t * .6), cols[k % cols.Length]); }
    }

    static void CrownTag(PixelCanvas c, Pt m, double w, double deg) { Pt P(double x, double y) => m + new Pt(x * w, y * w).Rotate(deg); Pt[] o = [P(-.5, .3), P(-.55, -.25), P(-.25, .02), P(0, -.42), P(.25, .02), P(.55, -.25), P(.5, .3)]; for (int k = 0; k < o.Length; k++) c.Limb(o[k], o[(k + 1) % o.Length], w * .06, w * .06, Gilt); c.Poly(o, Gilt); foreach (int k in new[] { 1, 3, 5 }) c.Ellipse(o[k], w * .1, w * .1, Milk); }

    static void Pool(PixelCanvas c, double x, double y, double rx, double ry, int seed, Rgba col) { c.Ellipse(new(x, y), rx * .84, ry * .8, col); for (int k = 0; k < 12; k++) { double g = k * 30 * Math.PI / 180, r = .7 + Hash(k, seed) * .22; c.Ellipse(new(x + Math.Cos(g) * rx * r, y + Math.Sin(g) * ry * r), rx * .13, ry * .3, col); } }
    static void Drip(PixelCanvas c, Pt p, double len, double r, Rgba col) { c.Limb(p, p + new Pt(0, len), r * .8, r * .7, col); c.Ellipse(p + new Pt(0, len), r, r * 1.2, col); }

    /// <summary>A drop in flight: round head, tail behind it.</summary>
    static void Drop(PixelCanvas c, Pt p, double deg, double r, Rgba col)
    {
        if (r < .8) return; Pt tail = p - new Pt(r * 2.4, 0).Rotate(deg); c.Limb(tail, p, 1.2, r + 1, Night); c.Limb(tail, p, .5, r, col); if (r > 2.2 && col != Milk) c.Rect((int)(p.X - r * .4), (int)(p.Y - r * .5), 1, 1, Milk);
    }

    static void Spray(PixelCanvas c, Pt m, double start, double run, double t, int n, Rgba[] cols, int seed, double fall = 16, double floor = 9999)
    {
        for (int k = 0; k < n; k++)
        {
            double end = .55 + Hash(k, seed) * .45; if (t > end) continue; double g = floor < 999 ? -172 + 164.0 * k / (n - 1) : k * 360.0 / n + Hash(k, seed + 1) * 24, d = start + Out(t) * run * (.55 + Hash(k, seed + 2) * .45); Pt v = new Pt(1, 0).Rotate(g) * (1.1 - t), p = m + new Pt(d, 0).Rotate(g) + new Pt(0, t * t * fall); v += new Pt(0, t * fall / 22);
            if (p.Y < floor - 1) Drop(c, p, Math.Atan2(v.Y, v.X) * 180 / Math.PI, (k % 3 == 0 ? 3.6 : 2.6) * (1 - t * .7), cols[k % cols.Length]);
        }
    }

    static void Band(PixelCanvas c, Pt m, double rx, double ry, double thick, Rgba col)
    {
        for (int y = Math.Max(0, (int)(m.Y - ry - 1)); y < Math.Min(c.Height, m.Y + ry + 1); y++) for (int x = Math.Max(0, (int)(m.X - rx - 1)); x < Math.Min(c.Width, m.X + rx + 1); x++) { double r = (new Pt(x + .5, y + .5) - m).Length; if (r <= rx && r > rx - thick) c.Set(x, y, col); }
    }

    /// <summary>A ring lying on the floor, thicker in front.</summary>
    static void Ellipse2(PixelCanvas c, double cx, double cy, double rx, double ry, double w, Rgba col, Rgba inner)
    {
        double iy = Math.Max(1, ry - Math.Max(2.5, w * .42)), my = Math.Max(1.5, ry - Math.Max(1.4, w * .22)); double E(double dx, double dy, double a, double b) => dx * dx / (a * a) + dy * dy / (b * b);
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { double dx = x + .5 - cx, dy = y + .5 - cy; if (E(dx, dy, rx, ry) > 1 || E(dx, dy + .8, rx - w, iy) < 1) continue; c.Set(x, y, E(dx, dy + .4, rx - w * .5, my) < 1 ? inner : col); }
    }

    /// <summary>One groove of a record: a clean thin line with an ink edge.</summary>
    static void Arc(PixelCanvas c, double cx, double cy, double rx, double ry, double a0, double a1, double thick, Rgba col, bool rim = true)
    {
        if (a1 <= a0 || rx < 3 || ry < 1) return; double step = 40 / Math.Max(rx, ry); for (int pass = rim ? 0 : 1; pass < 2; pass++) for (double g = a0; g <= a1; g += step) { double e = Math.Min(1, Math.Min(g - a0, a1 - g) / 14 + .4), r = thick / 2 * e + (pass == 0 ? 1.1 : 0); Pt p = new(cx + Math.Cos(g * Math.PI / 180) * rx, cy + Math.Sin(g * Math.PI / 180) * ry); if (r < .8) c.Set((int)p.X, (int)p.Y, col); else c.Ellipse(p, r, r, pass == 0 ? Night : col); }
    }

    static void Bit(PixelCanvas c, Pt p, double deg, double s, Rgba col) { if (s < 1.2) return; Pt P(double x, double y) => p + new Pt(x * s, y * s).Rotate(deg); var a = new PixelCanvas(c.Width, c.Height); a.Poly([P(-1, -.6), P(.3, -.9), P(1, .1), P(.2, .8), P(-.8, .5)], col); a.Outline(Night); c.Blit(a, 0, 0); }
    static void Slab(PixelCanvas c, Pt p, double deg, double s) { if (s < 2) return; Pt P(double x, double y) => p + new Pt(x * s, y * s).Rotate(deg); var a = new PixelCanvas(c.Width, c.Height); a.Poly([P(-1, -.5), P(-.2, -.8), P(.9, -.5), P(1, .4), P(.1, .7), P(-.9, .4)], Concrete); a.Poly([P(-1, -.5), P(-.2, -.8), P(.9, -.5), P(.2, -.1), P(-.7, 0)], Fog); a.Outline(Night); c.Blit(a, 0, 0); }
    static void Leaf(PixelCanvas c, Pt p, double deg, double s, Rgba col) { if (s < 3) return; Pt P(double x, double y) => p + new Pt(x * s, y * s).Rotate(deg); var a = new PixelCanvas(c.Width, c.Height); a.Poly([P(-1, 0), P(-.2, -.36), P(1, 0), P(-.2, .36)], col); a.Line(P(-.8, 0), P(.7, 0), Milk); a.Outline(Night); c.Blit(a, 0, 0); }

    static void Crack(PixelCanvas c, Pt m, double reach, int i, int n, int seed)
    {
        if (i > n - 2) return;         double go = i == 0 ? .75 : 1; if (i > n - 3) go *= .8; foreach (int s in new[] { -1, 1 }) for (int r = 0; r < 2; r++) { Pt at = m; for (int k = 1; k <= 6; k++) { Pt to = new(m.X + s * reach * go * (r == 0 ? 1 : .6) * k / 6, m.Y + (r == 0 ? 1 : 3) + (k % 2 == 0 ? 0 : r == 0 ? 4 : 5) + Hash(k + r * 9, seed) * 2); double w = 2.6 * (1 - k / 8.0) * (1 - i / (double)n * .6); c.Limb(at, to, w + .8, w + .6, Night); if (i < n - 4) c.Line(at, to, i < 3 ? Milk : Gilt); at = to; } }
    }

    static void Hand(PixelCanvas c, Pt m, double s, Rgba col)
    {
        Pt P(double x, double y) => m + new Pt(x * s, y * s).Rotate(14); c.Ellipse(P(0, 6), 10.5 * s, 9.5 * s, col); for (int k = 0; k < 4; k++) { double g = -26 + k * 17; Pt d = new Pt(0, -1).Rotate(g); c.Limb(P(-7.5 + k * 5, 1), P(-7.5 + k * 5 + d.X * 13, 1 + d.Y * (k is 1 or 2 ? 17 : 14)), 3.1 * s, 3.4 * s, col); } c.Limb(P(8, 8), P(18, 0), 3.8 * s, 3.4 * s, col);
    }

    static void MicHead(PixelCanvas c, Pt p, Pt dir, double r)
    {
        double g = Math.Atan2(dir.Y, dir.X) * 180 / Math.PI; Pt P(double x, double y) => p + new Pt(x * r, y * r).Rotate(g); var a = new PixelCanvas(c.Width, c.Height); a.Limb(P(-1.5, 0), P(-.6, 0), r * .42, r * .62, Brass); a.Ellipse(p, r, r, (u, v) => u * u + v * v > .8 ? Gilt : ((int)Math.Floor(u * r / 3 + 50) + (int)Math.Floor(v * r / 3 + 50)) % 2 == 0 ? Milk : Butter);
        a.Poly([P(-.28, -1), P(.02, -1), P(.02, 1), P(-.28, 1)], Brass); a.Outline(Night); c.Blit(a, 0, 0);
    }

    static readonly Dictionary<char, (double, double, double, double)[]> Bars = new()
    {
        ['Y'] = [(-.38, -.42, 0, .05), (.38, -.42, 0, .05), (0, .05, 0, .45)], ['U'] = [(-.32, -.42, -.32, .18), (-.32, .18, -.14, .42), (-.14, .42, .14, .42), (.14, .42, .32, .18), (.32, .18, .32, -.42)], ['H'] = [(-.32, -.42, -.32, .43), (.32, -.42, .32, .43), (-.32, 0, .32, 0)],
        ['K'] = [(-.3, -.42, -.3, .43), (.34, -.42, -.2, .04), (-.1, 0, .36, .43)], ['E'] = [(-.28, -.42, -.28, .43), (-.28, -.42, .3, -.42), (-.28, 0, .2, 0), (-.28, .43, .3, .43)], ['A'] = [(0, -.44, -.36, .43), (0, -.44, .36, .43), (-.2, .18, .2, .18)],
        ['O'] = [.. Enumerable.Range(0, 14).Select(k => (Math.Cos(k * Math.PI / 7) * .33, Math.Sin(k * Math.PI / 7) * .42, Math.Cos((k + 1) * Math.PI / 7) * .33, Math.Sin((k + 1) * Math.PI / 7) * .42))]
    };

    static void Letter(PixelCanvas c, char ch, Pt m, double s, double deg, Rgba col) { foreach (var (x0, y0, x1, y1) in Bars[ch]) c.Limb(m + new Pt(x0 * s, y0 * s).Rotate(deg), m + new Pt(x1 * s, y1 * s).Rotate(deg), s * .165, s * .165, col); }
    static void Glyph(PixelCanvas c, char ch, Pt m, double s, double deg, Rgba col, Rgba side, double dry) { var a = new PixelCanvas(c.Width, c.Height); Letter(a, ch, m, s, deg, col); Dry(a, dry, ch); Wet(c, a, side, 2); }

    /// <summary>A whole word: letters leaning on each other, jumping up and down, the lower half in a second color.</summary>
    static void Word(PixelCanvas c, string word, Pt m, double s, double deg, Rgba top, Rgba low)
    {
        for (int k = 0; k < word.Length; k++) { double q = k - (word.Length - 1) / 2.0; Pt p = m + new Pt(q * s * .9, (k % 2 == 0 ? -1 : 1) * s * .05).Rotate(deg * .5); var a = new PixelCanvas(c.Width, c.Height); Letter(a, word[k], p, s, deg * (k % 2 == 0 ? 1.4 : -.6), top); a.Shade(0, (int)(p.Y + s * .08), c.Width - 1, c.Height - 1, (x, y) => a.Get(x, y).A > 0 && y > p.Y + s * .08 + Math.Sin(x * .16) * s * .05 ? low : Rgba.Clear); a.Outline(Night, true); a.Outline(Night); c.Blit(a, 0, 0); }
    }

    /// <summary>The face of icon_rap (Tools/UiForge/Icons.cs): small round ears, heavy lids in black patches, a smile in one corner, the golden microphone.</summary>
    static void Panda(PixelCanvas c, Pt m, double s, double deg)
    {
        Rgba fur = Rgba.Hex("2B2A33"), furLight = Rgba.Hex("4A4A58"), main = Rgba.Hex("8CCB3F"), shade = Rgba.Hex("D9C9A4"); Pt P(double x, double y) => m + new Pt((x - .5) * s, (y - .5) * s).Rotate(deg); void Oval(double x, double y, double rx, double ry, Rgba k, double d = 0) => c.Ellipse(P(x, y), rx * s, ry * s, k, d + deg); void Bar(double x, double y, double x2, double y2, double r, Rgba k) => c.Limb(P(x, y), P(x2, y2), Math.Max(.7, r * s), Math.Max(.7, r * s), k);
        foreach (int q in new[] { -1, 1 }) { Oval(.5 + q * .3, .2, .13, .13, fur); Oval(.5 + q * .3, .21, .065, .065, main); }
        Oval(.5, .49, .4, .345, shade); Oval(.49, .465, .385, .32, Milk);
        foreach (int q in new[] { -1, 1 }) { Oval(.5 + q * .185, .47, .115, .145, fur, q * -28); Oval(.5 + q * .175, .485, .058, .05, Milk); Oval(.5 + q * .165 + .012, .497, .03, .034, Night); c.Poly([P(.5 + q * .08, .44), P(.5 + q * .27, .42), P(.5 + q * .27, .478), P(.5 + q * .08, .487)], furLight); }
        Oval(.5, .605, .062, .042, Night); Bar(.5, .63, .5, .675, .011, Night); Bar(.5, .675, .43, .69, .012, Night); Bar(.5, .675, .59, .7, .012, Night); Bar(.59, .7, .665, .655, .014, Night);
        Bar(.2, .93, .43, .85, .05, Night); Bar(.2, .93, .43, .85, .034, Gilt); Oval(.5, .825, .115, .105, Night); Oval(.5, .825, .092, .082, Rgba.Hex("F2B63C")); Oval(.48, .81, .045, .035, Milk);
    }

    /// <summary>The sticker comes off from its lower right corner; the flap shows its pale back.</summary>
    static void Peel(PixelCanvas a, double depth)
    {
        double far = 0; for (int y = 0; y < a.Height; y++) for (int x = 0; x < a.Width; x++) if (a.Get(x, y).A > 0) far = Math.Max(far, x + y); double fold = far - depth; var o = new PixelCanvas(a.Width, a.Height); o.Blit(a, 0, 0);
        for (int y = 0; y < a.Height; y++) for (int x = 0; x < a.Width; x++) { double over = x + y - fold; if (over <= 0 || a.Get(x, y).A == 0) continue; o.Erase(x, y); }
        for (int y = 0; y < a.Height; y++) for (int x = 0; x < a.Width; x++) { int over = (int)(x + y - fold); if (over > 0 || !a.Inside(x - over, y - over) || a.Get(x - over, y - over).A == 0) continue; if (-over < depth * .8) o.Px[y * a.Width + x] = over > -2 ? Rgba.Hex("FFFFFF") : over > -6 ? Milk : Rgba.Hex("D9C9A4"); }
        Array.Copy(o.Px, a.Px, o.Px.Length);
    }
}

public static partial class Mock
{
    /// <summary>The rap set at game scale on dark concrete and on a bright wall, with Funky for size, plus every frame of each effect on both (sheet_*.png).</summary>
    public static void Rap(string root, string outDir, List<Effect> all)
    {
        var fx = all.ToDictionary(e => e.Name); const int floor = 210; Directory.CreateDirectory(outDir);
        Rgba Station(int x, int y) => y > floor ? Rgba.Hex(y < floor + 3 ? "7D8796" : "1E2128") : Rgba.Hex(y % 24 < 2 || (x + y / 24 % 2 * 24) % 48 < 2 ? "23262E" : y < 80 ? "2C3039" : "343943");
        Rgba Mural(int x, int y) => y > floor ? Rgba.Hex(y < floor + 3 ? "FFF3D6" : "3B404B") : Rgba.Hex(((int)(x / 55.0 + Math.Sin(y * .04) * 1.2 + 9) % 4) switch { 0 => "4FB8F0", 1 => "FF8A3D", 2 => "7FB03A", _ => "D9C9A4" });
        PixelCanvas Back(Func<int, int, Rgba> f, int w, int h) { var o = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = f(x, y); return o; }
        void Put(PixelCanvas c, string name, int frame, double x, double y) { Effect e = fx[name]; PixelCanvas f = e.Frames[Math.Min(frame, e.Frames.Count - 1)]; c.Blit(f, (int)x - e.PivotX, (int)y - (f.Height - e.PivotY)); }
        void Who(PixelCanvas c, string id, string clip, int frame, int x, int up = 0, bool flip = false)
        {
            string at = Path.Combine(root, "Assets", "Art", "Characters", id, $"{id}_{clip}.png"); if (!File.Exists(at)) return; PixelCanvas s = Load(at); int h = s.Height, w = id is "funky" or "rap" ? h * 4 / 3 : h; var o = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++) for (int q = 0; q < w; q++) o.Px[y * w + q] = s.Get(Math.Min(frame, s.Width / w - 1) * w + q, y); c.Blit(o, x - w / 2, floor - h + 8 - up, flip);
        }
        string boss = File.Exists(Path.Combine(root, "Assets", "Art", "Characters", "rap", "rap_idle.png")) ? "rap" : "goat"; // the goat stands in for size until the panda is drawn
        Action<PixelCanvas>[] scenes =
        [
            c => { Put(c, "mark_mc_bamboo", 2, 44, floor - 80); Who(c, "funky", "quick_draw", 3, 60); Put(c, "mic_out", 1, 70, floor - 30); Put(c, "hit_rap", 1, 300, floor - 40); Who(c, "funky", "quick_draw", 3, 370); Put(c, "mic_back", 1, 380, floor - 30); Put(c, "hit_rap", 3, 590, floor - 50); },
            c => { Who(c, "funky", "dodge", 2, 60); Put(c, "flow_lean", 2, 60, floor - 40); Put(c, "flow_palm", 1, 180, floor - 44); Who(c, "funky", "rake", 3, 300); Put(c, "flow_cut", 1, 316, floor - 32); Who(c, boss, "idle", 0, 500, 0, true); Put(c, "vault_arc", 1, 500, floor); },
            c => { Who(c, "funky", "land", 0, 90); Put(c, "vault_smash", 2, 90, floor); Who(c, "funky", "cyclone", 4, 230); Put(c, "free_windmill", 0, 230, floor - 24); Who(c, "funky", "rake", 3, 330); Put(c, "free_swing_a", 1, 349, floor - 34); Who(c, "funky", "rake", 6, 500); Put(c, "free_swing_b", 1, 519, floor - 34); },
            c => { Who(c, "funky", "cyclone", 3, 80, 40); Put(c, "free_flare", 0, 80, floor - 74); Who(c, "funky", "land", 0, 220); Put(c, "free_freeze", 1, 220, floor); Put(c, "drop_boom_1", 1, 360, floor); Who(c, "funky", "victory", 0, 360); Put(c, "drop_boom_2", 1, 530, floor); Who(c, "funky", "victory", 0, 530); },
            c => { Put(c, "drop_boom_3", 1, 180, floor); Who(c, "funky", "victory", 0, 180); Who(c, "funky", "iron_guard", 2, 390); Put(c, "parry_ready", 1, 414, floor - 32); Who(c, "funky", "iron_guard", 4, 520); Put(c, "parry_burst", 1, 546, floor - 40); },
            c => { Who(c, "funky", "rake", 3, 60); Put(c, "word_return", 2, 104, floor - 40); Put(c, "word_break", 2, 250, floor - 60); Who(c, boss, "idle", 0, 390, 0, true); Put(c, "flow_guard", 0, 390, floor); Who(c, boss, "idle", 0, 555, 0, true); Put(c, "flow_caught", 1, 555, floor - 60); },
            c => { Who(c, boss, "idle", 0, 90); Put(c, "staff_sweep", 1, 90, floor - 44); Who(c, boss, "idle", 0, 330); Put(c, "staff_slam", 2, 330, floor); Put(c, "paint_burst", 2, 530, floor - 90); },
            c => { Put(c, "vinyl_scratch", 1, 60, floor - 24); Put(c, "vinyl_scratch", 3, 160, floor - 24); Who(c, boss, "idle", 0, 300); Put(c, "spin_wake", 0, 300, floor); Put(c, "parry_burst", 4, 460, floor - 90); Put(c, "mark_mc_bamboo", 4, 590, floor - 90); }
        ];
        for (int i = 0; i < scenes.Length; i++) { var sheet = new PixelCanvas(640, 480); int row = 0; foreach (var back in new Func<int, int, Rgba>[] { Station, Mural }) { var c = Back(back, 640, 240); scenes[i](c); sheet.Blit(c, 0, row); row += 240; } sheet.Upscale(2).SavePng(Path.Combine(outDir, $"rap{i}.png")); if (i == 4) sheet.SavePng(Path.Combine(outDir, "rap4_1x.png")); }
        foreach (Effect e in all)
        {
            int w = e.Frames[0].Width + 4, h = e.Frames[0].Height + 4, per = Math.Clamp(960 / w, 1, e.Frames.Count), rows = (e.Frames.Count + per - 1) / per; var o = new PixelCanvas(per * w, rows * h); o.Fill(CorePalette.Ink);
            for (int i = 0; i < e.Frames.Count; i++) { int x = i % per * w, y = i / per * h; o.Rect(x, y, w - 4, h - 4, Rgba.Hex("343943")); o.Blit(e.Frames[i], x, y); }
            o.Upscale(w > 900 ? 1 : 2).SavePng(Path.Combine(outDir, $"sheet_{e.Name}.png"));
        }
    }
}

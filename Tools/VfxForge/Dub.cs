using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Bass Peacock and the moves Funky learns from him. Three rules keep the set apart: everything is ROUND (petals, feather eyes, ripples, never a spike or a straight line),
/// color comes in rings inside each other like the eye of a feather, and nothing burns, scans or tears: it breaks into LED dots that shrink to nothing.
/// Funky's versions lead with magenta and gold over violet and aqua; the boss's own are emerald, aqua and pearl. A night-blue edge keeps all of it readable on bright stages.
/// Offsets in the comments are pixels from the pivot, y up.
/// </summary>
public static class Dub
{
    static readonly Rgba Night = Rgba.Hex("0D0B1E"), DeepPlum = Rgba.Hex("2A1846"), Violet = Rgba.Hex("6B35C9"), Ultra = Rgba.Hex("A45CFF"), Peacock = Rgba.Hex("0E7C86"),
        Emerald = Rgba.Hex("1FC98B"), Aqua = Rgba.Hex("4FE8E0"), Gilt = Rgba.Hex("F2B63C"), Pearl = Rgba.Hex("F3ECFF"), Ink = CorePalette.Ink, Blush = Rgba.Hex("FF8FC0"), Butter = Rgba.Hex("FFE08A");

    /// <summary>Colors of one feather: vane, its lit side, the lip round the tip, and the eye from outside in.</summary>
    readonly record struct Look(Rgba Vane, Rgba Lit, Rgba Lip, Rgba Ring, Rgba Iris, Rgba Heart);
    static readonly Look Rose = new(Magenta, Blush, Pearl, Gilt, Violet, Aqua), Dusk = new(Violet, Ultra, Aqua, Gilt, Magenta, Pearl), Flash = new(Butter, Pearl, Pearl, Gilt, Magenta, Pearl), Glow = new(Pearl, Pearl, Pearl, Butter, Gilt, Pearl),
        Jade = new(Peacock, Emerald, Aqua, Gilt, Violet, Pearl), Leaf = new(Rgba.Hex("12936F"), Emerald, Aqua, Gilt, Rgba.Hex("2A2F8F"), Aqua), Iris = new(Violet, Ultra, Aqua, Emerald, DeepPlum, Gilt);

    public static IEnumerable<Effect> All()
    {
        // The boss's stamp: the peacock of icon_dub. Size, beat and place as mark_synth_hawk; its tail snaps open like a fan and snaps shut again.
        yield return Effect.Make("mark_bass_peacock", 88, 88, 6, 12, (c, i, _) =>
        {
            double open = new[] { .78, 1.12, 1, 1, .52, .16 }[i], size = new[] { 70, 63, 60, 60, 58, 54 }[i]; var art = new PixelCanvas(88, 88); Bird(art, 44, 44, size, open);
            if (i == 0) art = art.Silhouette(Pearl); else art.Rim(0, -1, Pearl);
            art.Outline(i == 0 ? Gilt : Aqua, true); if (i is > 0 and < 4) art.Outline(i == 1 ? Pearl : Violet); art.Outline(Night); if (i == 5) Led(art, .45, 4); c.Blit(art, 0, 0);
            if (i is 1 or 4) for (int k = -3; k <= 3; k++) { Pt p = new Pt(44, 50) + new Pt(0, i == 1 ? -39 : -36).Rotate(k * (i == 1 ? 27 : 24)); Dot(c, p, i == 1 && k % 2 != 0 ? 2.2 : 1.5, k % 2 == 0 ? Aqua : Gilt); }
        }).With(reducedStart: 1);

        // Contact: a flower of light. Eight round petals pop open inside a ripple, then only dots are left. 44 px to each side.
        yield return Effect.Make("hit_dub", 112, 112, 7, 24, (c, i, t) =>
        {
            Pt m = new(56, 56); double[] reach = [36, 43, 46, 48, 50, 0, 0], from = [3, 5, 14, 25, 35, 0, 0], w = [8.5, 9.5, 8, 5.5, 3, 0, 0];
            if (i > 0) Ripple(c, 56, 56, 22 + Out(t) * 29, 22 + Out(t) * 29, Math.Max(1.5, 7 - i * 1.3), [Pearl, Aqua, Violet], 8, 2.5, i < 4 ? 0 : i * .22 - .6);
            if (reach[i] > 0) for (int k = 0; k < 8; k++) Plume(c, m, k * 45 + 22.5, from[i], reach[i] * (k % 2 == 0 ? 1 : .87), w[i], i == 0 ? Glow : k % 2 == 0 ? Rose : Dusk, i > 0);
            if (i < 3) { Dot(c, m, 12 - i * 3, Gilt); Dot(c, m, 9 - i * 3, Pearl); }
            if (i > 1) Dots(c, m, 26 + Out(t) * 25, 26 + Out(t) * 25, 16, 2.6 - t * 1.6, [Gilt, Magenta, Aqua, Pearl], .5);
        }).With(unscaled: true, reducedStart: 2);

        // Bass Drop, the build-up: three small fans that snap open and are gone within 0.2 s, so eight of them can follow each other. x -8..66. Pivot on his axis at the height of the hit.
        yield return Fan("slash_fan_1", -66, 32, 58, 6, false);
        yield return Fan("slash_fan_2", 30, -96, 60, 7, true);
        yield return Fan("slash_fan_3", -112, 32, 70, 8, false);

        // Subwoofer Swing, up: a wing of feathers swept from the floor over his head, x -50..62 and 118 up. Pivot on the floor where he took off; it stays there while he rises.
        yield return Effect.Make("slash_sub_rise", 148, 144, 9, 24, (c, i, _) =>
        {
            const double x = 60, fy = 134; const int n = 10; double head = i == 0 ? .5 : 1, tail = new[] { 0, 0, .1, .28, .46, .62, .76, .88, .95 }[i]; var a = new PixelCanvas(148, 144);
            Pt At(double v, double grow) { double g = (100 - v * 196) * Math.PI / 180; return new(x - 4 + Math.Cos(g) * (38 + grow), fy - 50 + Math.Sin(g) * (42 + grow)); }
            for (int k = n - 1; k >= 0; k--) // from the top down, so each eye lies on the feather above it
            {
                double v = k / (n - 1.0); if (v > head || v < tail) continue; Pt d = At(v + .02, 0) - At(v - .02, 0); double deg = Math.Atan2(d.Y, d.X) * 180 / Math.PI + 34, len = 26 + v * 16; if (v < .4) deg = Math.Min(deg, 4); // none of them dips into the floor
               
                Plume(a, At(v, 0), deg, Math.Max(0, i - 2) * 3.5, len + i, (6 + v * 3) * (1 - i * .06), i == 0 ? Glow : k % 2 == 0 ? Rose : Dusk, true);
            }
            foreach (var (grow, col) in new[] { (1.0, Night), (0.0, Gilt), (-1.1, Pearl) }) for (double v = tail; v <= head; v += .004) { double w = Math.Sin(Math.Clamp((v - tail) / Math.Max(.05, head - tail), 0, 1) * 3.0 + .1) * (4.6 - i * .7) + grow; if (w > .5) a.Ellipse(At(v, -2), w, w, col); } // the cut itself, along their roots
            if (i > 3) Led(a, (i - 3) * .17, 5); c.Blit(a, 0, 0);
            if (i > 0) for (int k = 0; k < 11; k++) { double v = .06 + k * .088; if (At(v, 30 + i * 2.2).Y > fy) continue; Dot(c, At(v, 30 + i * 2.2), 2.7 - i * .24, k % 3 == 0 ? Gilt : k % 3 == 1 ? Aqua : Magenta); }
        }, pivotX: 60, pivotY: 10).With(reducedStart: 1);

        // Down: a closed peacock train streaming up behind the blade, 112 high; where it lands a ring runs out, 52 to each side. Pivot on the floor.
        yield return Effect.Make("slash_sub_dive", 128, 136, 9, 24, (c, i, t) =>
        {
            const double x = 64, fy = 126; Pt tip = new(x, fy); double[] tall = [1, 1, .97, .9, .82, .7, 0, 0, 0], from = [0, 8, 22, 40, 56, 66, 0, 0, 0]; var a = new PixelCanvas(128, 136);
            if (i > 0) Ripple(a, x, fy, 18 + Out(t) * 38, 4 + Out(t) * 5, Math.Max(1.5, 5 - i * .5), [Pearl, Gilt, Magenta], 0, 0, Math.Max(0, i - 4) * .22);
            if (tall[i] > 0) { foreach (int k in new[] { -3, 3, -2, 2, -1, 1, 0 }) Plume(a, tip, -90 + k * (8 + i * 1.3), from[i], (114 - Math.Abs(k) * 13) * tall[i], 8.5 - i * .8, i == 0 ? Glow : k % 2 == 0 ? Dusk : Rose, true); if (i > 3) Led(a, (i - 3) * .22, 5); }
            c.Blit(a, 0, 0);
            if (i < 2) { c.Limb(new(x, fy - 46), new(x, fy - 7), .8, 6.5 - i, Gilt); c.Limb(new(x, fy - 40), new(x, fy - 7), .6, 4 - i, Pearl); }
            if (i > 0) for (int k = 0; k < 12; k++) { double q = (k - 5.5) / 5.5, up = Math.Sin(Math.Min(1, t * 1.15) * 3.1) * (12 + Hash(k, 21) * 26); Dot(c, new(x + q * (16 + Out(t) * 38), fy - 3 - up), 2.8 - t * 1.9, k % 3 == 0 ? Gilt : k % 3 == 1 ? Magenta : Aqua); }
        }, pivotY: 10).With(reducedStart: 1);

        // Wub Wub Waltz: the wave crosses the strip by itself, x 0..256 within the first 0.3 s, then pops. Play it once, standing still. Pivot at its left end.
        yield return Effect.Make("wub_wave", 288, 72, 12, 30, (c, i, _) =>
        {
            double go = Math.Min(1, i / 8.0), x = 22 + go * 238, wob = i % 2 == 0 ? 1 : .86, tall = (17 + go * 16) * wob; const double y = 36; int late = Math.Max(0, i - 8); var a = new PixelCanvas(288, 72);
            for (int k = 3; k >= 0; k--) // four bows, one behind the other, each a little smaller: )))
            {
                double at = x - k * (8 + go * 5) - late * k * 3, h = tall * (1 - k * .17); if (at < 6) continue;
                Bow(a, at, y, h, (k == 0 ? 8.5 : 6 - k * .8) * (late == 0 ? 1 : 1 - late * .2), k == 0 ? [Pearl, Pearl, Gilt, Magenta, Magenta, Violet] : k % 2 == 1 ? [Aqua, Violet] : [Blush, Magenta, Violet]);
            }
            if (late > 0) Led(a, late * .24, 5); c.Blit(a, 0, 0);
            for (int k = 0; k < 13; k++) { double at = 10 + k * 19, age = (x - 40 - at) / 238 * 8 + late; if (age is < 0 or > 5.5) continue; Dot(c, new(at, y + Math.Sin(k * 1.3 + i * .8) * (3 + k * .7)), 3 - age * .45, k % 3 == 0 ? Gilt : k % 3 == 1 ? Aqua : Magenta); } // lights it leaves on
        }, pivotX: 0, pivotY: 36);

        // Resonance Spin: a record of light lying flat, 96 wide. The middle stays open for him. Loops: the gleam goes half round in four frames.
        yield return Effect.Make("resonance_disc", 112, 52, 4, 16, (c, i, _) =>
        {
            var a = new PixelCanvas(112, 52); const double x = 56, y = 26;
            for (int py = 0; py < 52; py++) for (int px = 0; px < 112; px++)
            {
                double u = (px + .5 - x) / 48, v = (py + .5 - y) / 18, r = Math.Sqrt(u * u + v * v); if (r is > 1 or < .44) continue;
                double g = Mod(Math.Atan2(v, u) * 180 / Math.PI - i * 45, 180); bool shine = g < 44, edge = g is > 14 and < 28; // two gleams across the grooves
                Rgba k = r > .93 ? Pearl : r > .84 ? Gilt : r > .78 ? Magenta : r > .74 ? DeepPlum : r > .66 ? (shine ? Aqua : Violet) : r > .62 ? DeepPlum : r > .54 ? (shine ? Pearl : Magenta) : r > .5 ? DeepPlum : Aqua;
                if (edge && r is > .5 and < .9) k = Pearl; a.Set(px, py, k);
            }
            a.Outline(Night); c.Blit(a, 0, 0);
            for (int k = 0; k < 10; k++) { double g = (k * 36 + i * 9) * Math.PI / 180; Dot(c, new(x + Math.Cos(g) * 51, y + Math.Sin(g) * 21), Math.Sin(g) > 0 ? 2 : 1.4, k % 2 == 0 ? Gilt : Aqua); }
        }).With(loop: true);

        // Earthshaker, THE DROP: a peacock's wheel of light, x -146..146 and 148 high, complete and brightest on its very first frame. Pivot on the floor.
        yield return Effect.Make("earthshaker", 320, 176, 13, 22, (c, i, t) => Wheel(c, i, t), pivotY: 12).With(reducedStart: 2);

        // The frame of nothing before it: all light round him is sucked into one point. 32 px to each side.
        yield return Effect.Make("drop_hush", 80, 80, 4, 40, (c, i, _) =>
        {
            Pt m = new(40, 40); double r = new[] { 27, 17, 8, 0 }[i];
            if (i < 3) // drops falling inward on a curl, round end first
            {
                for (int k = 0; k < 8; k++) { double g = k * 45 + i * 26, tail = 13 - i * 2; for (int pass = 0; pass < 2; pass++) for (int q = 0; q <= 12; q++) { double v = q / 12.0, s = (.5 + 2.5 * (1 - v)) * (1 - i * .12) + (pass == 0 ? 1 : 0); c.Ellipse(m + new Pt(r + v * tail * (r + tail > 38 ? .8 : 1), 0).Rotate(g - v * 34), s, s, pass == 0 ? Night : k % 2 == 0 ? Gilt : k % 4 == 1 ? Magenta : Aqua); } }
                Ripple(c, 40, 40, Math.Max(4, r - 6), Math.Max(4, r - 6), 2, [i == 0 ? Violet : Ultra], 0, 0, 0);
            }
            Dot(c, m, new[] { 2, 3.5, 5, 2.5 }[i], Pearl);
        });

        // Bass Leap, up: feather eyes winding up from the floor through rising rings, 150 high. It stays where he took off. Pivot on the floor.
        yield return Effect.Make("leap_trail", 96, 168, 10, 24, (c, i, t) =>
        {
            const double x = 48, fy = 158; double top = new[] { 60, 112, 140, 148, 150, 150, 150, 150, 150, 150 }[i], low = new[] { 0, 0, 8, 26, 48, 70, 90, 108, 124, 136 }[i]; var a = new PixelCanvas(96, 168);
            void Climb(bool front) // two strings of eyes winding round his path, small behind it and large in front
            {
                for (int s = 0; s < 2; s++) for (int k = 0; k < 13; k++)
                {
                    double h = 6 + k * 11.6; if (h > top || h < low) continue; double g = k * .62 + s * Math.PI + i * .35, near = Math.Cos(g); if (near > 0 != front) continue;
                    double size = (4.6 + near * 1.7) * (1 - i * .05) * Math.Min(1, (top - h) / 26 + .6); Pt p = new(x + Math.Sin(g) * (15 + k * .5), fy - h); if (size > 1.5) c.Ellipse(p, size + 1, size + 1, Night); Eye(c, p, size, i == 0 ? Flash : (k + s) % 2 == 0 ? Rose : Dusk);
                }
            }
            Climb(false);
            for (int k = 0; k < 4; k++) { double age = i - k * 1.1; if (age is < 0 or > 6) continue; double h = 6 + k * 34, r = 13 + Out(Math.Min(1, age / 5)) * (24 - k * 3); Ripple(a, x, fy - h - age * 1.6, r, r * .27, Math.Max(1.4, 4.4 - age * .55), [Pearl, k % 2 == 0 ? Gilt : Aqua, k % 2 == 0 ? Magenta : Violet], 0, 0, Math.Max(0, age - 3) * .22); }
            c.Blit(a, 0, 0); Climb(true);
        }, pivotY: 10).With(reducedStart: 1);

        // Bass Leap, down: a low lotus opens where he lands and a flat wave runs out, 80 px to each side. Pivot on the floor.
        yield return Effect.Make("leap_slam", 184, 96, 10, 24, (c, i, t) =>
        {
            const double x = 92, fy = 84; Pt m = new(x, fy); double[] reach = [.8, 1, 1.03, 1.05, 1.06, 1.07, 0, 0, 0, 0], from = [6, 12, 22, 34, 46, 56, 0, 0, 0, 0]; var a = new PixelCanvas(184, 96); double r = 34 + Out(t) * 48;
            Ripple(a, x, fy, r, r * .13, Math.Max(1.5, 5 - i * .45), [Pearl, Aqua, Violet], 0, 0, Math.Max(0, i - 4) * .18); if (i > 1) Ripple(a, x, fy, r * .7, r * .09, 2, [Gilt, Magenta], 0, 0, Math.Max(0, i - 4) * .2);
            if (reach[i] > 0) { foreach (int k in new[] { 0, 7, 1, 6, 2, 5, 3, 4 }) { double q = k - 3.5; Plume(a, m, -90 + q * 22, from[i], (44 + Math.Abs(q) * 9.5) * reach[i], 9 - i * .9, i == 0 ? Glow : k % 2 == 0 ? Rose : Dusk, true); } if (i > 3) Led(a, (i - 3) * .2, 5); }
            c.Blit(a, 0, 0); if (i < 2) { c.Ellipse(m, 24 - i * 6, 10 - i * 3, Gilt); c.Ellipse(m, 18 - i * 6, 7 - i * 3, Pearl); }
            for (int k = 0; k < 16; k++) { if (i == 0) break; double q = (k - 7.5) / 7.5, up = Math.Sin(Math.Min(1, t * 1.1) * 3.1) * (10 + Hash(k, 31) * 34); Dot(c, new(x + q * (26 + Out(t) * 54), fy - 3 - up), 3 - t * 2.1, k % 4 == 0 ? Gilt : k % 4 == 1 ? Aqua : k % 4 == 2 ? Magenta : Pearl); }
            for (int y = (int)fy + 11; y < 96; y++) for (int px = 0; px < 184; px++) c.Erase(px, y);
        }, pivotY: 12).With(reducedStart: 1);

        // A mirror image bursts: a round mirror cracks, then its pieces spin away and glint. 48 px to each side.
        yield return Effect.Make("glass_burst", 128, 128, 12, 22, (c, i, t) =>
        {
            Pt m = new(64, 60); const int n = 11; if (i is > 0 and < 7) Ripple(c, 64, 60, 30 + Out(t) * 26, 30 + Out(t) * 26, Math.Max(1.4, 4 - i * .5), [Pearl, Ultra], 0, 0, Math.Max(0, i - 2) * .22);
            for (int ring = 0; ring < 2; ring++) for (int k = 0; k < n; k++)
            {
                if (ring == 0 && k % 2 == 1) continue; double end = .62 + Hash(k + ring * 20, 41) * .38; if (t > end) continue;
                double a0 = k * 360.0 / n + Hash(k, 42) * 14, a1 = (k + (ring == 0 ? 2 : 1)) * 360.0 / n + Hash((k + (ring == 0 ? 2 : 1)) % n, 42) * 14, r0 = ring == 0 ? 0 : 17, r1 = ring == 0 ? 17 : 34, mid = (a0 + a1) / 2;
                Pt heart = new Pt((r0 + r1) / 2 + (ring == 0 ? 3 : 0), 0).Rotate(mid); double fly = i == 0 ? 0 : i == 1 ? 3 : 3 + Out(t) * (ring == 0 ? 14 : 27) * (.6 + Hash(k + ring * 20, 43) * .6), spin = i < 2 ? 0 : t * (Hash(k, 44) - .5) * 260, size = i < 2 ? 1 : 1 - t * .55, flat = i < 3 ? 1 : .45 + .55 * Math.Abs(Math.Cos(t * 7 + k * 1.7));
                Pt Q(double r, double g) { Pt z = (new Pt(r, 0).Rotate(g) - heart) * size; return m + heart + new Pt(fly, 0).Rotate(mid) + new Pt(0, t * t * 17) + new Pt(z.X, z.Y * flat).Rotate(spin); }
                var o = new List<Pt> { Q(r0, a0) }; for (int q = 0; q <= 5; q++) o.Add(Q(r1, a0 + (a1 - a0) * q / 5)); if (r0 > 0) for (int q = 4; q >= 1; q--) o.Add(Q(r0, a0 + (a1 - a0) * q / 5)); else o.Add(Q(0, a0));
                bool glint = (k * 3 + i) % 7 == 0; Rgba face = i == 0 || glint ? Pearl : k % 3 == 0 ? Aqua : k % 3 == 1 ? Rgba.Lerp(Aqua, Peacock, .55) : Ultra, back = glint ? Aqua : Rgba.Lerp(face, i == 0 ? Aqua : Violet, .5);
                var s = new PixelCanvas(128, 128); s.Poly(o, (px, py) => Mod(px + py * .7 + i * 5 + k * 6, 24) < 7 ? Pearl : px * .6 + py < 60 + heart.Y + 20 ? face : back); s.Rim(0, -1, Pearl); s.Outline(Night); c.Blit(s, 0, 0);
            }
            if (i > 1) for (int k = 0; k < 14; k++) { if (t > .5 + Hash(k, 46) * .5) continue; Pt p = m + new Pt(16 + Out(t) * (18 + Hash(k, 47) * 22), 0).Rotate(k * 25.7) + new Pt(0, t * t * 20); Dot(c, p, 2.2 - t * 1.4, k % 3 == 0 ? Gilt : k % 3 == 1 ? Pearl : Aqua); }
        }).With(reducedStart: 1);

        // Feathers knocked out of him, 48 px to each side: they fly out and then rock down like leaves.
        yield return Effect.Make("plume_burst", 128, 128, 15, 18, (c, i, t) =>
        {
            Pt m = new(64, 56); if (i < 4) { Dot(c, m, 13 - i * 4, Aqua); Dot(c, m, 9 - i * 4, Pearl); Ripple(c, 64, 56, 16 + i * 9, 16 + i * 9, 5 - i, [Pearl, Emerald, Peacock], 0, 0, i == 3 ? .4 : 0); }
            for (int k = 0; k < 13; k++)
            {
                double end = .7 + Hash(k, 51) * .3; if (t > end) continue; double a = k * 27.7 + Hash(k, 52) * 16, d = 8 + Out(Math.Min(1, t * 1.9)) * (16 + (k * 5 % 13) / 12.0 * 26), rock = Math.Sin(t * 9 + k * 1.4), late = Math.Clamp((t - .25) * 3, 0, 1);
                Pt p = m + new Pt(d, 0).Rotate(a) + new Pt(rock * 5 * late, t * t * 30); double turn = a * (1 - late) + (Mod(a, 360) is > 90 and < 270 ? 180 : 0) * late + rock * 32 * late, len = (19 + Hash(k, 53) * 9) * (t > end - .14 ? .65 : 1);
                Pt dir = new Pt(1, 0).Rotate(turn); Plume(c, p - dir * (len / 2), turn, 0, len, len * .25, k % 3 == 0 ? Jade : k % 3 == 1 ? Leaf : Iris, false);
            }
            for (int k = 0; k < 14; k++) { if (i == 0 || t > .35 + Hash(k, 54) * .5) continue; Dot(c, m + new Pt(14 + Out(t) * 36 * (.5 + Hash(k, 55) * .5), 0).Rotate(k * 26 + 9) + new Pt(0, t * t * 14), 2.4 - t * 1.6, k % 3 == 0 ? Gilt : k % 3 == 1 ? Aqua : Emerald); }
        });

        // A bass pad throws him up: flat rings leave the pad and climb, 48 px to each side and 60 up. Pivot on the floor.
        yield return Effect.Make("pad_bounce", 112, 80, 9, 22, (c, i, t) =>
        {
            const double x = 56, fy = 70;
            for (int k = 2; k >= 0; k--) { double age = i - k * 1.3; if (age is < 0 or > 6.4) continue; double v = Out(Math.Min(1, age / 6)), r = 20 + v * (27 - k * 4); Ripple(c, x, fy - 3 - v * (14 + (2 - k) * 19), r, r * .25, Math.Max(1.5, 5 - age * .6), [Pearl, k == 1 ? Gilt : Aqua, k == 1 ? Emerald : Violet], 0, 0, Math.Max(0, age - 3) * .24); }
            if (i < 3) { c.Ellipse(new(x, fy - 1), 25 - i * 5, 7 - i * 1.5, Night); c.Ellipse(new(x, fy - 1), 24 - i * 5, 6 - i * 1.5, Aqua); c.Ellipse(new(x, fy - 1), 17 - i * 5, 4 - i, Pearl); }
            for (int k = 0; k < 10; k++) { if (i == 0 || t > .5 + Hash(k, 61) * .5) continue; double q = (k - 4.5) / 4.5; Dot(c, new(x + q * (18 + t * 24), fy - 5 - Out(t) * (18 + Hash(k, 62) * 40)), 2.6 - t * 1.7, k % 3 == 0 ? Gilt : k % 3 == 1 ? Aqua : Pearl); }
        }, pivotY: 10).With(reducedStart: 1);

        // Confetti: round paper, petals and curled streamers, 64 px to each side. Shot out, then it only floats.
        yield return Effect.Make("confetti_pop", 160, 160, 20, 18, (c, i, t) =>
        {
            Pt m = new(80, 76); Rgba[] paper = [Magenta, Gilt, Aqua, Emerald, Ultra, Pearl]; if (i < 2) { Dot(c, m, 12 - i * 5, Gilt); Dot(c, m, 8 - i * 4, Pearl); }
            for (int k = 0; k < 66; k++)
            {
                double end = .62 + Hash(k, 71) * .38; if (t > end) continue; double a = k % 7 == 0 ? k * 7.3 : k * 137.5, d = 5 + Out(Math.Min(1, t * 2.4)) * (6 + Hash(k, 72) * 52); Pt p = m + new Pt(d, 0).Rotate(a) + new Pt(Math.Sin(t * 8 + k) * 4 * t, t * t * 34 - t * 4); Rgba col = paper[k % 6]; double s = t > end - .12 ? .6 : 1, flip = Math.Abs(Math.Cos(t * 11 + k * 2.1));
                if (k % 7 == 0) { Pt last = p; for (int q = 1; q <= 24; q++) { Pt n = p + new Pt(q * .7 * s, Math.Sin(q * .42 + i * .7) * 3 * s).Rotate(a); c.Limb(last, n, 1.7, 1.7, Night); last = n; } last = p; for (int q = 1; q <= 24; q++) { Pt n = p + new Pt(q * .7 * s, Math.Sin(q * .42 + i * .7) * 3 * s).Rotate(a); c.Limb(last, n, .8, .8, col); last = n; } }
                else { double rx = (k % 3 == 0 ? 3.4 : 2.7) * s, ry = Math.Max(.9, rx * flip); c.Ellipse(p, rx + 1, ry + 1, Night, a + t * 160); c.Ellipse(p, rx, ry, flip > .85 ? Rgba.Lerp(col, Pearl, .45) : col, a + t * 160); }
            }
        });

        // Showtime. One more second untouched: a small lamp comes on over his head. Pivot in the middle.
        yield return Effect.Make("showtime_tick", 32, 32, 9, 18, (c, i, _) =>
        {
            Pt m = new(16, 16); double[] ring = [13, 9.5, 7, 9, 11, 0, 0, 0, 0], dot = [1, 2.6, 5, 4.6, 4, 3.8, 3.4, 2.4, 1.3];
            if (ring[i] > 0) Ripple(c, 16, 16, ring[i], ring[i], i < 3 ? 1.6 : 1.2, [i < 3 ? Aqua : Gilt], 0, 0, i > 3 ? .35 : 0, false);
            Dot(c, m, dot[i], Gilt); if (dot[i] > 2.5) Dot(c, m + new Pt(-.6, -.8), dot[i] * .5, Pearl, false);
        });

        // All five: a soft pool of light on the floor with feather eyes walking round it, 48 px to each side, 10 high. Everything above his ankles stays free. Pivot at his feet.
        yield return Effect.Make("showtime_full", 112, 32, 8, 10, (c, i, _) => Pool(c, 56, 20, i / 8.0, 1), pivotY: 12).With(loop: true);

        // Hit: the pool snaps to a thin ring, goes out, and its lights roll away. Same cell and pivot.
        yield return Effect.Make("showtime_lost", 112, 32, 8, 20, (c, i, t) =>
        {
            if (i < 2) Pool(c, 56, 20, 0, i == 0 ? 1.06 : .9); else if (i < 5) Ripple(c, 56, 20, 46 - i * 5, 8 - i * .9, 1.6, [i == 2 ? Pearl : Ultra], 0, 0, (i - 2) * .3, false);
            if (i > 0) for (int k = 0; k < 8; k++) { double a = k * 45 * Math.PI / 180, hop = Math.Abs(Math.Sin(t * 5 + k)) * 5 * (1 - t); Dot(c, new(56 + Math.Cos(a) * (40 + t * 11), 20 + Math.Sin(a) * 8 - hop), 2.6 - t * 1.9, i < 3 ? Gilt : i < 5 ? Ultra : Violet); }
        }, pivotY: 12);

        // Every boss: his balance breaks. A comic burst, a heavy golden ring that cracks to pieces, stars thrown out of it. 80 px to each side. Pivot in the middle.
        yield return Effect.Make("stagger_break", 208, 208, 14, 20, (c, i, t) => Break(c, i, t)).With(unscaled: true, reducedStart: 2);

        // And he stays dazed: big cartoon stars and notes going round over his head, 96 wide and 36 high. Loops: a third of a turn in eight frames. Pivot in the middle.
        yield return Effect.Make("stagger_stars", 112, 52, 8, 12, (c, i, _) =>
        {
            const double x = 56, y = 25; double turn = i * 15; var order = Enumerable.Range(0, 6).Select(k => (k, a: (k * 60 + turn) * Math.PI / 180)).OrderBy(p => Math.Sin(p.a)).ToList();
            void Trail(bool front) { var a = new PixelCanvas(112, 52); for (int k = 0; k < 36; k++) { double g = (k * 10 + turn) * Math.PI / 180; if (Math.Sin(g) > 0 != front || k % 6 is 0 or 1 or 5) continue; a.Ellipse(new(x + Math.Cos(g) * 41, y + Math.Sin(g) * 9), 1.3, 1.3, Pearl); } a.Outline(Ink, true); c.Blit(a, 0, 0); }
            void Items(bool front)
            {
                foreach (var (k, a) in order)
                {
                    double s = Math.Sin(a); if (s > 0 != front) continue; Pt p = new(x + Math.Cos(a) * 41, y + s * 9 + 1); double size = 1 + s * .24; var b = new PixelCanvas(112, 52);
                    if (k % 2 == 0) Star(b, p, 11.5 * size, Math.Sin(a * 3) * 14, Gilt, Butter, Orange); else Note(b, p, size, s > -.3);
                    b.Outline(Ink, true); b.Outline(Pearl); c.Blit(b, 0, 0);
                }
            }
            Trail(false); Trail(true); Items(false); Items(true);
        }).With(loop: true);
    }

    /// <summary>The peacock's wheel. Two rows of feathers and a small inner one; it opens from the middle, so the fighters are free again after a few frames.</summary>
    static void Wheel(PixelCanvas c, int i, double t)
    {
        const double x = 160, fy = 164; Pt m = new(x, fy); double[] grow = [.97, 1, 1.01, 1.015, 1.02, 1.025, 1.03, 1.03, 0, 0, 0, 0, 0], hollow = [0, .1, .24, .38, .5, .6, .68, .74, 0, 0, 0, 0, 0]; var a = new PixelCanvas(320, 176);
        if (grow[i] > 0)
        {
            foreach (var (n, reach, w, row) in new[] { (12, 143.0, 16.5, 0), (11, 104.0, 13.0, 1), (8, 66.0, 11.0, 2) })
                foreach (int k in Enumerable.Range(0, n).OrderByDescending(k => Math.Abs(k - (n - 1) / 2.0)))
                {
                    double deg = -172 + 164.0 * k / (n - 1), r = reach * grow[i]; Look look = i == 0 ? row == 1 ? Glow : Flash : row == 0 ? k % 2 == 0 ? Dusk : Rose : row == 1 ? k % 2 == 0 ? Rose : Dusk : Flash;
                    if (hollow[i] * 143 > r - w * 2) continue; Plume(a, m, deg, hollow[i] * 143, r, w * (1 - i * .035), look, true);
                }
            if (i > 3) Led(a, (i - 3) * .15, 6); c.Blit(a, 0, 0);
        }
        else for (int k = 0; k < 12; k++) { double s = 9 - (i - 8) * 1.9; if (s < 1.5) continue; Pt p = m + new Pt(128 + (i - 8) * 3.5, 0).Rotate(-172 + 164.0 * k / 11) - new Pt(0, (i - 8) * 1.5); Eye(c, p, s, k % 2 == 0 ? Dusk : Rose); } // only the eyes still hang in the air
        // the floor itself: waves running out to both sides
        for (int k = 0; k < 3; k++) { double age = i - k * 1.5; if (age < 0) continue; double r = Math.Min(146, 84 + Out(Math.Min(1, age / 7)) * 64 - k * 6); Ripple(c, x, fy, r, 9 - k * 1.5, Math.Max(1.6, 5.5 - age * .5), [i == 0 ? Pearl : k == 1 ? Butter : Pearl, k == 1 ? Gilt : Aqua, k == 1 ? Magenta : Violet], 0, 0, Math.Max(0, age - 5) * .16); }
        if (i < 4) { double s = 1 - i * .22; c.Ellipse(m, 46 * s, 34 * s, (u, v) => v > .06 ? Rgba.Clear : Gilt); c.Ellipse(m, 40 * s, 28 * s, (u, v) => v > .07 ? Rgba.Clear : Pearl); }
        if (i > 0) for (int k = 0; k < 34; k++) { if (t > .55 + Hash(k, 81) * .45) continue; double deg = -176 + 172 * k / 33.0; Pt p = m + new Pt(70 + Out(t) * (30 + Hash(k, 82) * 48), 0).Rotate(deg); if (p.Y > fy) continue; Dot(c, p + new Pt(0, t * t * 10), 3.4 - t * 2.3, k % 4 == 0 ? Gilt : k % 4 == 1 ? Aqua : k % 4 == 2 ? Pearl : Magenta); }
    }

    static void Break(PixelCanvas c, int i, double t)
    {
        Pt m = new(104, 104); double[] star = [76, 88, 84, 0, 0], hole = [0, 33, 50, 0, 0];
        if (i < 3)
        {
            var b = new PixelCanvas(208, 208); List<Pt> Burst(double r) => Enumerable.Range(0, 28).Select(k => m + new Pt(k % 2 == 0 ? r * (k % 4 == 0 ? 1 : .84) : r * .7, 0).Rotate(k * 360.0 / 28 - 90)).ToList();
            b.Poly(Burst(star[i]), i == 0 ? Pearl : Gilt); b.Poly(Burst(star[i] * .84), i == 0 ? Pearl : Butter); b.Poly(Burst(star[i] * .7), Pearl); if (hole[i] > 0) for (int y = 0; y < 208; y++) for (int x = 0; x < 208; x++) if ((new Pt(x + .5, y + .5) - m).Length < hole[i]) b.Erase(x, y);
            b.Outline(Ink, true); b.Outline(Ink); c.Blit(b, 0, 0);
        }
        const int n = 9; double rad = 40 + Out(Math.Min(1, t * 1.7)) * 20, thick = Math.Max(3, 13 - i * .75);
        for (int k = 0; k < n; k++) // the ring: whole for a blink, then nine heavy pieces with ragged ends
        {
            double end = .72 + Hash(k, 91) * .28; if (t > end) continue; double a0 = k * 40 + Hash(k, 92) * 16, a1 = (k + 1) * 40 + Hash((k + 1) % n, 92) * 16, mid = (a0 + a1) / 2, gap = i == 0 ? 0 : i == 1 ? 1.6 : 3 + t * 9; Pt off = i < 2 ? default : new Pt((t - .07) * (15 + Hash(k, 93) * 12), 0).Rotate(mid) + new Pt(0, t * t * 12); double spin = i < 2 ? 0 : t * (Hash(k, 94) - .5) * 44;
            var s = new PixelCanvas(208, 208); Pt hub = m + new Pt(rad, 0).Rotate(mid);
            for (int y = 0; y < 208; y++) for (int x = 0; x < 208; x++)
            {
                Pt p = (new Pt(x + .5, y + .5) - off - hub).Rotate(-spin) + hub - m; double r = p.Length, depth = rad + thick / 2 - r; if (depth < 0 || depth > thick) continue;
                double g = Mod(Math.Atan2(p.Y, p.X) * 180 / Math.PI - a0, 360), zig = (Math.Abs(Mod(depth / thick * 3, 2) - 1) - .5) * 7; if (g < gap + zig * (i == 0 ? 0 : 1) || g > a1 - a0 - gap + zig * (i == 0 ? 0 : 1)) continue;
                double q = depth / thick; s.Set(x, y, i == 0 ? Pearl : q < .25 ? Pearl : q < .6 ? i < 3 ? Butter : Gilt : q < .85 ? Gilt : Orange);
            }
            s.Outline(Ink, true); if (i > 0) s.Outline(Ink); c.Blit(s, 0, 0);
        }
        if (i > 0) for (int k = 0; k < 8; k++) { double end = .7 + Hash(k, 95) * .3; if (t > end) continue; Pt p = m + new Pt(44 + Out(Math.Min(1, t * 1.5)) * (34 + k % 2 * 8), 0).Rotate(k * 45 - 68) + new Pt(0, t * t * 8); var s = new PixelCanvas(208, 208); Star(s, p, (k % 2 == 0 ? 12 : 8) * (t > end - .15 ? .6 : 1), t * 160 * (k % 2 == 0 ? 1 : -1), k % 2 == 0 ? Gilt : Pearl, k % 2 == 0 ? Butter : Pearl, k % 2 == 0 ? Orange : Gilt); s.Outline(Ink, true); c.Blit(s, 0, 0); }
    }

    /// <summary>The pool of light. Two flat see-through tones only, so the floor and any warning on it stay visible.</summary>
    static void Pool(PixelCanvas c, double x, double y, double turn, double s)
    {
        c.Ellipse(new(x, y), 43 * s, 8 * s, Gilt.WithAlpha(56)); c.Ellipse(new(x, y), 29 * s, 5.2 * s, (_, _) => Butter.WithAlpha(70));
        Ripple(c, x, y, 44 * s, 8.4 * s, 1.1, [Gilt.WithAlpha(190)], 0, 0, 0, false);
        foreach (var a in Enumerable.Range(0, 8).Select(k => (k: k, g: (k + turn * 2) * Math.PI / 4)).OrderBy(p => Math.Sin(p.g)))
        { double d = Math.Sin(a.g), r = 3.7 + d * .9; Pt p = new(x + Math.Cos(a.g) * 44 * s, y + d * 8.4 * s); c.Ellipse(p, r + 2.2, r * .66 + 1, Night); c.Ellipse(p, r + 1.2, r * .66, a.k % 2 == 0 ? Emerald : Aqua); c.Ellipse(p, r * .7, r * .46, Gilt); c.Ellipse(p, r * .36, Math.Max(.7, r * .26), Violet); }
    }

    static Effect Fan(string name, double a0, double a1, double reach, int n, bool swap) => Effect.Make(name, 120, 152, 6, 30, (c, i, _) =>
    {
        Pt hub = new(38, 88); var a = new PixelCanvas(120, 152); double open = i == 0 ? .5 : 1, from = new[] { 12, 14, 24, 36, 46, 52 }[i], far = i == 0 ? .92 : 1 + i * .015;
        for (int k = 0; k < n; k++)
        {
            double v = k / (n - 1.0), deg = a0 + (a1 - a0) * v * open; if (i > 2 && v < (i - 2) * .16) continue; // the first blades go out first
            Plume(a, hub, deg, from, reach * far * (.86 + .14 * Math.Sin(v * 3.14)), 8.4 - i * .8, i == 0 ? Glow : k % 2 == 0 != swap ? Rose : Dusk, true);
        }
        if (i > 2) Led(a, (i - 2) * .22, 5); c.Blit(a, 0, 0);
        if (i is 1 or 2) { Pt p = hub + new Pt(reach + 2, 0).Rotate(a1); Dot(c, p, 5.5 - i * 1.5, Pearl); } // the light on the last blade
        if (i > 0) for (int k = 0; k < 7; k++) Dot(c, hub + new Pt(reach + 3 + i * 1.2, 0).Rotate(a0 + (a1 - a0) * (k + .5) / 7), 2.3 - i * .3, k % 2 == 0 ? Gilt : Aqua);
    }, pivotX: 34, pivotY: 64).With(reducedStart: 1);

    // ---- The vocabulary ----

    /// <summary>A feather blade: slim at the root, round at the tip with an eye in it. start and end are distances from the root point along deg.</summary>
    static void Plume(PixelCanvas c, Pt root, double deg, double start, double end, double w, Look look, bool lip)
    {
        w = Math.Max(1.6, w); if (end - w <= start) start = Math.Max(0, end - w - 1); Pt d = new Pt(1, 0).Rotate(deg), a = root + d * start, b = root + d * (end - w); double thin = Math.Max(.7, w * Math.Min(.8, .14 + start / Math.Max(1, end) * .75));
        c.Limb(a, b, thin + 1.1, w + 1.1, Night); if (lip && w > 3) { c.Limb(a, b, thin, w, look.Lip); w -= Math.Max(1, w * .14); }
        c.Limb(a, b, thin, w, (v, side) => Math.Abs(side) < .16 && v < .8 ? look.Lip : side > .05 ? look.Vane : look.Lit); if (w > 2.2) Eye(c, b + d * (w * .08), w * .74, look, deg);
    }

    /// <summary>Rings of color inside each other, the way they sit in the feather.</summary>
    static void Eye(PixelCanvas c, Pt p, double r, Look look, double deg = -90)
    {
        Pt d = new Pt(1, 0).Rotate(deg); if (r > 3.4) c.Ellipse(p, r + .9, r + .9, Night); c.Ellipse(p, r, r, look.Ring); if (r < 1.8) return; c.Ellipse(p - d * (r * .1), r * .68, r * .68, look.Iris); if (r > 2.6) c.Ellipse(p - d * (r * .2), Math.Max(1, r * .36), Math.Max(1, r * .36), look.Heart);
    }

    /// <summary>One lamp: always with its dark rim, so it reads on any stage.</summary>
    static void Dot(PixelCanvas c, Pt p, double r, Rgba col, bool rim = true)
    {
        if (r < .7) return; int ix = (int)Math.Floor(p.X), iy = (int)Math.Floor(p.Y);
        if (r < 1.7) { int z = r < 1.1 ? 1 : 2; if (rim) { c.Rect(ix - 1, iy, z + 2, z, Night); c.Rect(ix, iy - 1, z, z + 2, Night); } c.Rect(ix, iy, z, z, col); return; } // corners left out, and sizes below that come out round, not square
        p = new(ix + .5, iy + .5); r = r < 2.2 ? 2.1 : r < 2.8 ? 2.3 : r < 3.1 ? 2.7 : r;
        if (rim) c.Ellipse(p, r + 1, r + 1, Night); c.Ellipse(p, r, r, col); if (rim && r > 3 && col != Pearl) c.Ellipse(p + new Pt(-r * .25, -r * .3), r * .4, r * .4, Rgba.Lerp(col, Pearl, .7));
    }

    static void Dots(PixelCanvas c, Pt m, double rx, double ry, int n, double r, Rgba[] cols, double phase) { for (int k = 0; k < n; k++) { double a = (k + phase) / n * 2 * Math.PI; Dot(c, m + new Pt(Math.Cos(a) * rx, Math.Sin(a) * ry), r, cols[k % cols.Length]); } }

    /// <summary>A bass ripple: color bands from the outside in, its edge gently lobed. dots 0..1 breaks it into a string of lamps.</summary>
    static void Ripple(PixelCanvas c, double cx, double cy, double rx, double ry, double thick, Rgba[] ramp, int lobes, double amp, double dots, bool rim = true)
    {
        if (dots >= 1 || rx < 2) return; double around = Math.PI * 2 * Math.Sqrt((rx * rx + ry * ry) / 2);
        if (dots > 0) { int n = Math.Max(8, (int)(around / 9)); for (int k = 0; k < n; k++) { double a = (k + .5) / n * 2 * Math.PI; double r = Math.Max(1.3, thick * .8) * (1.25 - dots); if (r < .7) continue; Pt p = new(cx + Math.Cos(a) * (rx - thick / 2), cy + Math.Sin(a) * Math.Max(1, ry - thick / 4)); if (rim) Dot(c, p, r, ramp[Math.Min(k % 2, ramp.Length - 1)]); else c.Rect((int)p.X, (int)p.Y, 1, 1, ramp[0]); } return; }
        if (ry < rx * .6) // lying flat: between two ellipses, so every band stays an unbroken line at the far and the near side
        {
            double deep = Math.Min(ry - .4, Math.Max(thick * ry / rx, Math.Min(thick, ramp.Length)));
            for (int pass = rim ? 0 : 1; pass < 2; pass++) for (int y = Math.Max(0, (int)(cy - ry - 3)); y < Math.Min(c.Height, cy + ry + 3); y++) for (int x = Math.Max(0, (int)(cx - rx - 3)); x < Math.Min(c.Width, cx + rx + 3); x++)
            {
                double dx = x + .5 - cx, dy = y + .5 - cy, grow = pass == 0 ? 1.1 : 0; double E(double a, double b) => a <= 0 || b <= 0 ? 99 : Math.Sqrt(dx * dx / (a * a) + dy * dy / (b * b));
                double o = E(rx + grow, ry + grow), n = E(rx - thick - grow, ry - deep - grow); if (o > 1 || n < 1) continue; c.Set(x, y, pass == 0 ? Night : ramp[Math.Min(ramp.Length - 1, (int)((1 - o) * rx / ((1 - o) * rx + (n - 1) * (rx - thick) + 1e-6) * ramp.Length))]);
            }
            return;
        }
        for (int pass = rim ? 0 : 1; pass < 2; pass++) for (int y = Math.Max(0, (int)(cy - ry - amp - 3)); y < Math.Min(c.Height, cy + ry + amp + 3); y++) for (int x = Math.Max(0, (int)(cx - rx - amp - 3)); x < Math.Min(c.Width, cx + rx + amp + 3); x++)
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, len = Math.Sqrt(dx * dx + dy * dy); if (len < .5) continue; double ca = dx / len, sa = dy / len, edge = 1 / Math.Sqrt(ca * ca / (rx * rx) + sa * sa / (ry * ry));
            if (lobes > 0) edge += amp * (Math.Abs(Math.Cos(Math.Atan2(dy, dx) * lobes / 2)) * 2 - 1); double depth = edge - len;
            if (pass == 0) { if (depth > -1.1 && depth < thick + 1.1) c.Set(x, y, Night); } else if (depth >= 0 && depth <= thick) c.Set(x, y, ramp[Math.Min(ramp.Length - 1, (int)(depth / thick * ramp.Length))]);
        }
    }

    /// <summary>One bow of sound, bulging to the right with round ends; x is its front.</summary>
    static void Bow(PixelCanvas c, double x, double y, double tall, double thick, Rgba[] ramp)
    {
        double r = tall * 1.08, cx = x - r; var b = new PixelCanvas(c.Width, c.Height);
        for (int py = 0; py < c.Height; py++) for (int px = Math.Max(0, (int)(x - tall * 1.2)); px <= Math.Min(c.Width - 1, x + 1); px++) { double dx = px + .5 - cx, dy = py + .5 - y, len = Math.Sqrt(dx * dx + dy * dy), a = Math.Abs(Math.Atan2(dy, dx)) / 1.25; if (a > 1) continue; double w = thick * Math.Sqrt(1 - a * a), depth = r - len - (thick - w) * .35; if (depth < 0 || depth > w) continue; b.Set(px, py, ramp[Math.Min(ramp.Length - 1, (int)(depth / Math.Max(1, w) * ramp.Length))]); }
        b.Outline(Night); c.Blit(b, 0, 0);
    }

    /// <summary>How everything here ends: the picture becomes a wall of round lamps, and they shrink. amount 0..1.</summary>
    static void Led(PixelCanvas c, double amount, int cell)
    {
        if (amount <= 0) return; double r = cell * .72 * (1 - amount); var src = (Rgba[])c.Px.Clone();
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            int by = y / cell, shift = by % 2 * (cell / 2), bx = (x + shift) / cell; double dx = x + shift + .5 - (bx + .5) * cell, dy = y + .5 - (by + .5) * cell; if (dx * dx + dy * dy > r * r) { c.Erase(x, y); continue; }
            Rgba lamp = src[Math.Min(c.Height - 1, by * cell + cell / 2) * c.Width + Math.Clamp(bx * cell + cell / 2 - shift, 0, c.Width - 1)]; if (amount > .2) { if (lamp.A == 0 || lamp == Night) c.Erase(x, y); else c.Px[y * c.Width + x] = lamp; }
        }
    }

    static void Star(PixelCanvas c, Pt p, double r, double deg, Rgba body, Rgba light, Rgba shade)
    {
        List<Pt> O(double s) => Enumerable.Range(0, 10).Select(k => p + new Pt(k % 2 == 0 ? r * s : r * s * .52, 0).Rotate(k * 36 - 90 + deg)).ToList(); // short, fat points: friendly, not sharp
        c.Poly(O(1), (x, y) => y - p.Y > r * .3 - (x - p.X) * .35 ? shade : body); c.Poly(O(.62).Select(q => q + new Pt(-r * .06, -r * .08)).ToList(), light); if (r > 6) c.Ellipse(p + new Pt(-r * .2, -r * .25), r * .17, r * .17, Rgba.Hex("FFFFFF"));
    }

    static void Note(PixelCanvas c, Pt p, double s, bool near)
    {
        Rgba k = near ? Magenta : Rgba.Lerp(Magenta, Violet, .4); double h = 13 * s; c.Ellipse(p + new Pt(-2.5 * s, 5.5 * s), 4.6 * s, 3.5 * s, k, -20); c.Limb(p + new Pt(1.3 * s, 5 * s), p + new Pt(1.3 * s, 5 * s - h), 1.2 * s, 1.2 * s, k);
        c.Limb(p + new Pt(1.3 * s, 5 * s - h), p + new Pt(6 * s, 8.5 * s - h), 1.5 * s, 1.9 * s, k); c.Limb(p + new Pt(6 * s, 8.5 * s - h), p + new Pt(5.5 * s, 12 * s - h), 1.9 * s, .8, k); c.Ellipse(p + new Pt(-3.6 * s, 4.5 * s), 1.4 * s, 1.1 * s, Blush);
    }

    /// <summary>The emblem from Tools/UiForge/Icons.cs without the record behind it, its tail opened by open 0..1. size is the icon's full width.</summary>
    static void Bird(PixelCanvas c, double cx, double cy, double size, double open)
    {
        Rgba blue = Rgba.Hex("3FA9F5"); Pt P(double x, double y) => new(cx + (x - .5) * size, cy + (y - .53) * size); void Oval(double x, double y, double rx, double ry, Rgba k, double deg = 0) => c.Ellipse(P(x, y), rx * size, ry * size, k, deg);
        foreach (int i in new[] { -2, 2, -1, 1, 0 })
        {
            double deg = i * 32 * open, a = deg * Math.PI / 180, x = .5 + Math.Sin(a) * .31, y = .6 - Math.Cos(a) * .36; c.Limb(P(.5, .72), P(x, y), .02 * size + 1, .05 * size + 1, Night); Oval(x, y, .1 + 1 / size, .13 + 1 / size, Night, deg);
            c.Limb(P(.5, .72), P(x, y), .02 * size, .05 * size, Teal); Oval(x, y, .1, .13, Teal, deg); Oval(x, y, .065, .085, Gold, deg); Oval(x, y, .035, .05, Rgba.Hex("2A2F8F"), deg);
        }
        c.Limb(P(.5, .56), P(.5, .82), .055 * size + 1, .11 * size + 1, Night); Oval(.5, .53, .085 + 1 / size, .085 + 1 / size, Night);
        c.Limb(P(.5, .56), P(.5, .82), .055 * size, .11 * size, blue); Oval(.5, .53, .085, .085, blue); c.Poly([P(.46, .55), P(.54, .55), P(.5, .64)], Gold); foreach (double x in new[] { .465, .535 }) { Pt e = P(x, .51); c.Rect((int)Math.Floor(e.X), (int)Math.Floor(e.Y), 1, 2, Ink); }
    }
}

/// <summary>Kurt Crowbain's passive, drawn the way the rest of his set is.</summary>
public static partial class Grunge
{
    public static IEnumerable<Effect> Echo()
    {
        // The blow is heard twice: a dry little puff, and its own scrawled outline one step behind it. 20 px to each side. Pivot in the middle.
        yield return Effect.Make("echo_puff", 72, 64, 9, 20, (c, i, t) =>
        {
            var a = new PixelCanvas(72, 64); double r = new[] { 6, 10, 12, 13, 13.5, 14, 14, 14, 14 }[i]; var balls = new List<(double, double, double)>();
            for (int k = 0; k < 24; k++) { double g = k * 2.4, d = r * Math.Sqrt((k + .5) / 24) * 1.05; balls.Add((33 + Math.Cos(g) * d, 33 + Math.Sin(g) * d * .8 - t * 3, (2.4 + Hash(k, 552) * 3) * (1 - t * .3) * (i == 0 ? .8 : 1))); }
            Cloud(a, balls, Bone, i < 4 ? Bone : Straw, i < 4 ? Straw : Rust); Shred(a, i < 2 ? .05 : (i - 1) * .1, 553, 24, 8, 2.6, Rust); a.Outline(Soot);
            if (i > 0) { double w = i < 6 ? 1.5 : 1; Loop(c, 39 + i * .5, 32 - t * 3, r + 3 + i * .3, 3.4, w + 1.6, Soot, 561 + i / 2, i < 5 ? .08 : .4, 7); Loop(c, 39 + i * .5, 32 - t * 3, r + 3 + i * .3, 3.4, w, i < 4 ? Bone : Rust, 561 + i / 2, i < 5 ? .08 : .4, 7); }
            c.Blit(a, 0, 0); if (i is > 0 and < 7) for (int k = 0; k < 5; k++) Scrap(c, new Pt(34, 32) + new Pt(12 + Out(t) * 9, 0).Rotate(k * 72 + 20) + new Pt(0, t * t * 8), k * 50 + t * 200, 3.2 - t * 1.6, k % 2 == 0 ? Rust : Bone, k);
        });
    }
}

public static partial class Mock
{
    /// <summary>The dub set at game scale on dark violet and on fire, with Funky for size, plus every frame of each effect on both (sheet_*.png).</summary>
    public static void Dub(string root, string outDir, List<Effect> all)
    {
        var fx = all.ToDictionary(e => e.Name); const int floor = 210; Directory.CreateDirectory(outDir);
        Rgba Violet(int x, int y) => y > floor ? Rgba.Hex(y < floor + 3 ? "6B35C9" : "140F28") : Draw.Hash(x / 26, 7) * 120 + 60 > floor - y ? Rgba.Hex(x % 26 < 3 || y % 9 < 2 ? "1A1236" : "2A1846") : Rgba.Hex(y < 60 ? "0D0B1E" : "18102F");
        Rgba Fire(int x, int y) { double h = floor - y + Math.Sin(x * .09) * 12 + Math.Sin(x * .031) * 22 + Draw.Hash(x / 3, 9) * 12; return y > floor ? Rgba.Hex(y < floor + 3 ? "FFC24A" : "3A1410") : Rgba.Hex(h < 60 ? "FFC24A" : h < 105 ? "FF7A1A" : h < 150 ? "C23A14" : "8E1B1B"); }
        PixelCanvas Back(Func<int, int, Rgba> f, int w, int h) { var o = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = f(x, y); return o; }
        void Put(PixelCanvas c, string name, int frame, double x, double y) { Effect e = fx[name]; PixelCanvas f = e.Frames[Math.Min(frame, e.Frames.Count - 1)]; c.Blit(f, (int)x - e.PivotX, (int)y - (f.Height - e.PivotY)); }
        var strips = new Dictionary<string, PixelCanvas>();
        void Who(PixelCanvas c, string id, string clip, int frame, int x, int up = 0, bool flip = false)
        {
            string file = Path.Combine(root, "Assets", "Art", "Characters", id, $"{id}_{clip}.png"); if (!strips.TryGetValue(file, out PixelCanvas s)) strips[file] = s = Load(file); int h = s.Height, w = id == "funky" ? h * 4 / 3 : h; var o = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++) for (int q = 0; q < w; q++) o.Px[y * w + q] = s.Get(Math.Min(frame, s.Width / w - 1) * w + q, y); c.Blit(o, x - w / 2, floor - h + 8 - up, flip);
        }
        Action<PixelCanvas>[] scenes =
        [
            c => { Put(c, "mark_bass_peacock", 2, 40, floor - 70); Who(c, "funky", "quick_draw", 3, 90); Put(c, "slash_fan_1", 1, 90, floor - 30); Who(c, "funky", "rake", 3, 210); Put(c, "slash_fan_2", 1, 210, floor - 30); Who(c, "funky", "rake", 6, 330); Put(c, "slash_fan_3", 1, 330, floor - 30); Put(c, "hit_dub", 1, 450, floor - 40); Put(c, "slash_sub_rise", 1, 560, floor); Who(c, "funky", "jump", 2, 560, 60); },
            c => { Put(c, "slash_sub_dive", 1, 60, floor); Who(c, "funky", "banana_boogie", 6, 60, 10); Who(c, "funky", "cyclone", 3, 160, 32); for (int k = 1; k < 8; k += 3) Put(c, "wub_wave", k, 180, floor - 62); Put(c, "resonance_disc", 0, 520, floor - 60); Who(c, "funky", "cyclone", 4, 520, 30); },
            c => { Put(c, "earthshaker", 1, 170, floor); Who(c, "funky", "land", 0, 170); Put(c, "earthshaker", 0, 480, floor); Who(c, "goat", "idle", 0, 540, 0, true); },
            c => { Put(c, "drop_hush", 1, 40, floor - 30); Put(c, "leap_trail", 3, 120, floor); Who(c, "funky", "jump", 1, 120, 120); Put(c, "leap_slam", 1, 260, floor); Who(c, "funky", "land", 0, 260); Put(c, "pad_bounce", 3, 400, floor); Who(c, "funky", "jump", 1, 400, 60); Who(c, "funky", "idle", 0, 540); Put(c, "showtime_full", 0, 540, floor); Put(c, "showtime_tick", 3, 540, floor - 86); },
            c => { Who(c, "goat", "idle", 0, 90, 0, true); Put(c, "stagger_break", 1, 90, floor - 48); Who(c, "goat", "idle", 0, 270, 0, true); Put(c, "stagger_break", 4, 270, floor - 48); Who(c, "goat", "idle", 0, 440, 0, true); Put(c, "stagger_stars", 0, 440, floor - 108); Who(c, "hawk", "idle", 0, 570, 0, true); Put(c, "stagger_stars", 3, 570, floor - 108); },
            c => { Put(c, "glass_burst", 3, 70, floor - 60); Put(c, "plume_burst", 4, 200, floor - 60); Put(c, "confetti_pop", 5, 350, floor - 90); Put(c, "echo_puff", 2, 470, floor - 40); Put(c, "showtime_lost", 1, 550, floor); Put(c, "showtime_lost", 3, 550, floor - 60); }
        ];
        for (int i = 0; i < scenes.Length; i++) { var sheet = new PixelCanvas(640, 480); int row = 0; foreach (var back in new Func<int, int, Rgba>[] { Violet, Fire }) { var c = Back(back, 640, 240); scenes[i](c); sheet.Blit(c, 0, row); row += 240; } sheet.Upscale(2).SavePng(Path.Combine(outDir, $"dub{i}.png")); }
        foreach (Effect e in all)
        {
            int w = e.Frames[0].Width + 4, h = e.Frames[0].Height + 4, per = Math.Clamp(960 / w, 1, e.Frames.Count), rows = (e.Frames.Count + per - 1) / per; var o = new PixelCanvas(per * w, rows * h * 2); o.Fill(CorePalette.Ink);
            for (int i = 0; i < e.Frames.Count; i++) for (int b = 0; b < 2; b++) { int x = i % per * w, y = (i / per + b * rows) * h; o.Rect(x, y, w - 4, h - 4, Rgba.Hex(b == 0 ? "2A1846" : "E8661A")); o.Blit(e.Frames[i], x, y); }
            o.Upscale(2).SavePng(Path.Combine(outDir, $"sheet_{e.Name}.png"));
        }
    }
}

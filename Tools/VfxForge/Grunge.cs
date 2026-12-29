using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Kurt Crowbain and the moves Funky learns from him. Three rules keep the set apart from the goat's metal and the hawk's neon:
/// every line is drawn by hand (uneven, overshooting, redrawn each frame so it trembles), bodies are dry and scratched along the stroke,
/// and nothing burns or glitches: it is torn off in strips. Bone over Rust over Moss with a soot edge; no glow, no fire, no clean circle.
/// Magenta and gold appear only in Funky's own versions. The echoes are the same drawings in faded grey-magenta.
/// </summary>
public static partial class Grunge
{
    static readonly Rgba Soot = Rgba.Hex("14130F"), Wet = Rgba.Hex("23282A"), Concrete = Rgba.Hex("4A5150"), Fog = Rgba.Hex("8C9690"), Moss = Rgba.Hex("5E6B3A"), DarkMoss = Rgba.Hex("343C22"),
        Tube = Rgba.Hex("C9D69A"), Flannel = Rgba.Hex("7E2F2A"), Rust = Rgba.Hex("B4602D"), DarkRust = Rgba.Hex("6E3419"), Straw = Rgba.Hex("C98A4B"), Bone = Rgba.Hex("E4DCC4");
    /// <summary>From the cutting edge inwards.</summary>
    static readonly Rgba[] Blade = [Bone, Bone, Bone, Bone, Straw, Rust, Rust, DarkRust], Edge = [Bone, Bone, Bone, Bone, Straw, Rust], Under = [Magenta, Magenta, Plum], Dull = [Rust, DarkRust, DarkMoss];

    public static IEnumerable<Effect> All()
    {
        // The boss's stamp: the vulture of icon_grunge, straw on soot. Size, beat and place as mark_synth_hawk; it leaves as a handful of feathers.
        yield return Effect.Make("mark_kurt_crowbain", 88, 88, 6, 12, (c, i, _) =>
        {
            double size = new[] { 72, 63, 60, 60, 60, 60 }[i]; var art = new PixelCanvas(88, 88); Vulture(art, 44, 44, size);
            if (i == 0) art = art.Silhouette(Bone); else art.Rim(0, -1, Rgba.Lerp(Straw, Bone, .6));
            var whole = new PixelCanvas(88, 88); whole.Blit(art, 0, 0);
            if (i >= 4) Shred(art, i == 4 ? .42 : .86, 71, -62, 13, 5, Straw);
            art.Outline(i == 0 ? Straw : Straw, true); if (i is > 0 and < 4) art.Outline(i == 1 ? Bone : DarkRust); art.Outline(Soot); c.Blit(art, 0, 0);
            if (i == 1) foreach (int m in new[] { -1, 1 }) Scribble(c, [new(44 + m * 27, 30), new(44 + m * 37, 24), new(44 + m * 33, 33), new(44 + m * 41, 31)], 1.1, Bone, 5 + m);
            if (i < 4) return;
            for (int k = 0; k < 15; k++) // each feather takes the color of the place it came from
            {
                Pt from = new(18 + Hash(k, 72) * 52, 20 + Hash(k, 73) * 48); Rgba own = whole.Get((int)from.X, (int)from.Y); if (own.A == 0) own = k % 2 == 0 ? Straw : Rgba.Hex("4A4454");
                Pt d = from - new Pt(44, 46); double far = i == 4 ? 1.16 : 1.42; Pt p = new(44 + d.X * far + (Hash(k, 74) - .5) * 8, 46 + d.Y * far + (i == 5 ? 5 : 0));
                if (i == 5 && k % 4 == 0) continue; Feather(c, p, Hash(k, 75) * 360, (i == 4 ? 15 : 12) * (.7 + Hash(k, 76) * .5), own, Lum(own) > 110 ? DarkRust : Straw, k);
            }
        }).With(reducedStart: 1);

        // Contact: somebody crossed him out, hard, with a dying pen. No star, no rays from a center: one line that goes back and forth.
        yield return Effect.Make("hit_grunge", 120, 112, 7, 24, (c, i, t) =>
        {
            Pt m = new(60, 56); var ink = new PixelCanvas(120, 112); double grow = i == 0 ? .62 : 1 + i * .03, w = new[] { 6, 6.4, 5, 3.8, 3, 2.2, 1.6 }[i];
            Pt[] scrawl = [new(-26, -40), new(20, -25), new(-46, -15), new(50, -13), new(-38, 13), new(46, 9), new(-18, 34), new(30, 30)]; var line = scrawl.Select(p => m + (p * grow).Rotate(-9)).ToList();
            Strokes(ink, line.Select(p => p + new Pt(3, 4)).ToList(), w * .7, [Magenta, Magenta, Plum], t * .4, 31 + i, 2); Strokes(ink, line, w * .9, i < 4 ? [Bone, Bone, Bone, Bone, Bone, Straw, Rust] : [Bone, Straw, Rust, DarkRust], t * .3, 41 + i, 4);
            ink.Outline(Soot); Shred(ink, i < 2 ? 0 : (i - 1) * .17, 51, -9, 12, 3, Rust); c.Blit(ink, 0, 0);
            for (int k = 0; k < 13; k++) // paper torn off
            {
                if (i == 0 || t > .5 + Hash(k, 52) * .5) continue; double a = k * 27.7 + Hash(k, 53) * 16, d = 20 + Out(t) * (18 + Hash(k, 54) * 16);
                Scrap(c, m + new Pt(d * 1.15, 0).Rotate(a) + new Pt(0, t * t * 12), a + t * 200, (5.5 - t * 3) * (.6 + Hash(k, 55) * .7), k % 5 == 0 ? Gold : k % 5 == 2 ? Magenta : k % 2 == 0 ? Rust : Bone, k);
            }
        }).With(unscaled: true, reducedStart: 2);

        // Rust Cut, x 2..64 px, from the floor (27 below the pivot) to 70 above it: the picture ripped open from the bottom up.
        yield return Effect.Make("slash_rust_cut", 136, 136, 9, 24, (c, i, _) => RustCut(c, i), pivotX: 48, pivotY: 38);
        yield return Effect.Make("slash_rust_echo", 136, 136, 9, 24, (c, i, _) => { RustCut(c, i); Fade(c, i); }, pivotX: 48, pivotY: 38);

        // Feedback: a howl running round him. Three trembling loops that never quite close, spiking wherever the sound breaks up. Pivot in the middle.
        yield return Effect.Make("feedback_ring", 128, 128, 9, 24, (c, i, t) => Howl(c, 64, 64, new[] { 20, 38, 46, 50, 53, 55, 56, 57, 58 }[i], i, 9, 1, 101)).With(reducedStart: 2);
        yield return Effect.Make("feedback_ring_big", 192, 192, 11, 24, (c, i, t) => Howl(c, 96, 96, new[] { 28, 56, 70, 77, 81, 84, 86, 87, 88, 89, 90 }[i], i, 11, 1.5, 121)).With(reducedStart: 2);

        // Broken Chord, pivot on the floor, x -26..26 and up to 84 high: a sound wave stood on end and shoved up through the concrete.
        yield return Effect.Make("chord_slab", 96, 112, 10, 24, (c, i, t) =>
        {
            const double x = 46, fy = 104; double[] rise = [.4, .96, 1.02, 1, .99, .97, .93, .88, .8, .72]; double h = 82 * rise[i], lean = 9; var a = new PixelCanvas(96, 112);
            Pt P(double u, double v) => new(x + u * (25 - v * 4) + lean * v, fy + 3 - v * h); // u -1..1 across, v 0..1 up
            Pt[] rim = [P(-1, 0), P(-1.04, .22), P(-.9, .3), P(-1, .55), P(-.92, .8), P(-.66, .84), P(-.5, .98), P(-.18, .9), P(.1, 1.02), P(.42, .93), P(.62, .97), P(.95, .82), P(.88, .6), P(1.02, .42), P(.93, .2), P(1, 0)];
            a.Poly(rim.Select(p => p + new Pt(4, 1)).ToList(), Magenta); a.Poly(rim, (px, py) => Hash(px / 3, py / 9 + 141) is var q && q < .1 ? Moss : q < .2 ? Flannel : px > x + lean * (fy - py) / h + 12 ? Wet : DarkRust); // a torn slab of concrete and rust
            for (int k = 0; k < 15; k++) a.Limb(rim[k], rim[k + 1], k is > 3 and < 11 ? 1.3 : .8, k is > 3 and < 11 ? 1.3 : .8, k < 11 ? Bone : Rust); // the lip where it was torn off
            void Signal(double off, double r, Rgba col, int seed) // the chord itself, running up the slab and out over its sides
            {
                Pt last = P(0, 0); for (int k = 1; k <= 11; k++) { double v = k / 11.4, loud = .4 + .65 * Math.Abs(Math.Sin(v * 5 + 1 + i * .5)); Pt to = P((k % 2 == 0 ? 1 : -1) * loud * (.55 + Hash(k + i / 2 * 17, seed) * .6), v) + new Pt(off, 0); a.Limb(last, to, r, r, col); last = to; }
            }
            double pen = i == 0 ? 1 : i < 5 ? 1.7 : 1.1; Signal(2, pen + 1.2, Soot, 143); if (i < 7) Signal(2.5, pen, Magenta, 143); Signal(0, pen, i < 7 ? Bone : Straw, 143);
            a.Outline(Soot); for (int y = (int)fy + 3; y < 112; y++) for (int q = 0; q < 96; q++) a.Erase(q, y); Shred(a, i < 3 ? 0 : (i - 2) * .125, 147, 84, 13, 3.4, Rust); c.Blit(a, 0, 0);
            Rubble(c, x, fy, 27, i, 10, 151, 7);
            for (int k = 0; k < 10; k++) { if (i == 0 || t > .5 + Hash(k, 155) * .4) continue; double m = k % 2 == 0 ? 1 : -1; Scrap(c, new(x + m * (14 + Hash(k, 156) * 12 + t * 16), fy - 20 - Hash(k, 157) * 56 - Out(t) * 12 + t * t * 34), k * 50 + t * 240, 4.4 - t * 2, k % 4 == 0 ? Gold : k % 4 == 1 ? Magenta : Bone, k); }
        }, pivotY: 8).With(reducedStart: 2);

        // Meltdown: three ways to lose it: a jagged scrawl, a tangle, a crossing-out. All within x -20..62 px and 46 up and down; play them in turns, the last one is the widest.
        yield return Wild("slash_meltdown_1", 161, 128, 112, [new(8, 58), new(50, 84), new(34, 20), new(86, 86), new(66, 8), new(118, 64)], 8.5);
        yield return Wild("slash_meltdown_2", 171, 128, 112, Enumerable.Range(0, 57).Select(k => { double t = k / 56.0, a = 2.6 + t * 19; return new Pt(36 + t * 52, 54 - t * 6) + new Pt(Math.Cos(a) * (32 + t * 6), Math.Sin(a) * (13 + t * 9)).Rotate(-34); }).ToArray(), 6);
        yield return Wild("slash_meltdown_3", 181, 144, 128, [new(20, 104), new(118, 22), new(40, 18), new(132, 100), new(22, 62), new(136, 46)], 10);

        // Last Encore, pivot on the floor, x -90..90 and 120 high: the sword comes down like a guitar. Strings snap, the floor cracks.
        yield return Effect.Make("encore_smash", 208, 152, 11, 22, (c, i, _) => Encore(c, i, false), pivotY: 14).With(reducedStart: 2);
        yield return Effect.Make("encore_echo", 208, 152, 11, 22, (c, i, _) => { Encore(c, i, true); Fade(c, i); }, pivotY: 14);

        // Shoulder Rush, pivot at his feet, everything behind him, 128 px long when full. It grows with the dash, so let it follow him.
        yield return Effect.Make("rush_trail", 152, 80, 11, 26, (c, i, t) =>
        {
            const double x = 140, fy = 72; double[] len = [18, 40, 62, 84, 104, 120, 128, 126, 120, 112, 104]; var a = new PixelCanvas(152, 80);
            for (int k = 0; k < 6; k++) // dragged brush strokes, the ones at shoulder height longest
            {
                double y = fy - new[] { 46, 37, 27, 17, 9, 53 }[k], l = len[i] * new[] { 1, .86, .94, .72, .84, .55 }[k], w = new[] { 9, 6, 8, 5, 3.4, 3 }[k];
                var p = new List<Pt>(); for (int q = 0; q <= 10; q++) p.Add(new(x - 8 - k % 3 * 5 - l * (1 - q / 10.0), y + Noise(q * .5 + i * .4, 191 + k) * 3));
                Tear(a, p, w, v => .15 + v * .9, .2 + t * .15, 195 + k * 3 + i, k % 3 == 1 ? Under : k % 3 == 2 ? Dull : Blade);
            }
            a.Outline(Soot); Shred(a, i < 6 ? .06 : (i - 5) * .16, 201, 0, 22, 2.6, Rust); c.Blit(a, 0, 0);
            for (int k = 0; k < 14; k++)
            {
                double born = Hash(k, 203) * .6, life = (t - born) / .5; if (life is < 0 or > 1) continue; double at = x - 14 - born * 150 - life * 10; if (at < 8) continue;
                Scrap(c, new(at, fy - 8 - Hash(k, 204) * 46 + life * life * 12), k * 40 + life * 220, 4.6 - life * 2.6, k % 5 == 0 ? Gold : k % 5 == 3 ? Magenta : k % 2 == 0 ? Rust : Bone, k);
            }
        }, pivotX: 140, pivotY: 8);

        // The plate on his leading shoulder. Pivot on the shoulder; the plate bulges 6..18 px in front of it. Loops.
        yield return Effect.Make("rush_armor", 56, 56, 4, 14, (c, i, _) =>
        {
            Pt m = new(22, 28); var a = new PixelCanvas(56, 56); double shake = i % 2 * .7;
            // one short plate hammered into three flat faces, its front lip worn to bare metal, its lower corner torn off
            int j = i % 2; Pt[] lip = [new(23, 11), new(35, 14), new(41 + j, 27), new(37, 39), new(32, 45)], back = [new(20, 17), new(26, 21), new(28, 28), new(26, 36), new(28, 40)]; Rgba[] face = [Straw, Rust, Flannel, DarkRust];
            for (int k = 0; k < 4; k++) a.Poly([lip[k], lip[k + 1], back[k + 1], back[k]], face[k]);
            for (int y = 0; y < 56; y++) for (int x = 0; x < 56; x++) if (a.Get(x, y).A > 0 && Hash(x / 2, y / 3 + 217) is var s && s < .16) a.Set(x, y, s < .08 ? DarkRust : Rust);
            for (int k = 0; k < 4; k++) { a.Limb(lip[k], lip[k + 1], 1.2, 1.2, k < 3 ? Bone : Straw); if (k > 0) a.Line(lip[k], back[k], Soot); }
            a.Rect(29, 17, 2, 2, Gold); a.Rect(33, 24, 2, 2, Gold); a.Rect(32, 33, 2, 2, Gold);
            for (int y = 0; y < 56; y++) for (int x = 0; x < 56; x++) if (a.Get(x, y).A > 0) { double d = x * .6 + y - (22 + i * 11) + Hash(y, 218) * 2; if (d is > 0 and < 5 || d is > 7 and < 8.5) a.Set(x, y, Bone); } // the light runs down it
            a.Outline(Soot);
            c.Blit(a, 0, 0);
            for (int k = 0; k < 4; k++) // the air it shoves aside
            {
                double s = k < 2 ? -1 : 1, g = s * (22 + k % 2 * 34); Pt p = m + new Pt(27 + (i + k) % 2 * 2, 0).Rotate(g); double l = 10 + Hash(k + i * 5, 219) * 9;
                Scribble(c, [p, p + new Pt(-l * .4, s * 4 + Hash(i, k) * 2), p + new Pt(-l, s * 6)], .8, k % 2 == 0 ? Bone : Magenta, 221 + i + k);
            }
        }, pivotX: 22, pivotY: 28).With(loop: true);

        // A blow swallowed: the sound of it runs inward and is gone. Pivot in the middle, 32 px to each side.
        yield return Effect.Make("absorb", 80, 80, 9, 20, (c, i, _) =>
        {
            for (int k = 0; k < 3; k++)
            {
                double age = i - k * 1.7; if (age is < 0 or > 5.2) continue; double r = 34 * Math.Pow(1 - age / 5.6, .8); if (r < 3) continue; double w = .8 + age * .42; int s = 231 + k * 7 + i;
                Loop(c, 40, 40, r + 1.2, Math.Max(3.5, r * .2), w + 1.1, Soot, s, .1, 9); Loop(c, 40, 40, r, Math.Max(3.5, r * .2), w, age < 1.2 ? DarkRust : age < 2.6 ? Rust : Bone, s, age < 2 ? .34 : .16, 9);
            }
            if (i < 6) for (int k = 0; k < 9; k++) // strokes bent towards him
            {
                double a = k * 40 + Hash(k, 241) * 20, d = 37 - i * 5.4 - Hash(k, 242) * 5; if (d < 6) continue; Pt p = new Pt(40, 40) + new Pt(d, 0).Rotate(a), q = new Pt(40, 40) + new Pt(Math.Max(3, d - 9), 0).Rotate(a + 14);
                c.Limb(p, q, 1.5, 1.5, Soot); c.Limb(p, q, .6, 1, k % 3 == 0 ? Tube : k % 3 == 1 ? Moss : Bone);
            }
            if (i >= 5) { double r = new[] { 7, 9, 6, 3 }[i - 5]; Strokes(c, Zigzag(new(40, 40), -30, r * 2, r * 1.5, 5, 245), 2, [i < 7 ? Bone : Moss, Rust], .1, 246 + i, 2); }
        }).With(reducedStart: 1);

        // Black feathers knocked out of him, 48 px to each side. They shoot out, then remember that they are feathers. Pivot in the middle.
        yield return Effect.Make("feather_burst", 128, 128, 14, 18, (c, i, t) =>
        {
            Pt m = new(64, 58); double s = i / 13.0;
            if (i < 3) Strokes(c, Zigzag(m, -40, 40 - i * 6, 30 - i * 4, 6, 251), 4.4 - i, [Bone, Straw, Rust], .1 + i * .2, 252 + i, 3);
            for (int k = 0; k < 17; k++)
            {
                double end = .68 + Hash(k, 253) * .32; if (s > end) continue; double a = k * 21.2 + Hash(k, 254) * 16, d = (.3 + Out(Math.Min(1, s * 1.7)) * .7) * (12 + (k * 7 % 17) / 16.0 * 36), sway = Math.Sin(s * 9 + k) * 5 * s;
                Pt p = m + new Pt(d, 0).Rotate(a) + new Pt(sway, s * s * 30); double turn = a + 180 + (s < .25 ? 0 : Math.Sin(s * 8 + k) * 50), size = (17 + Hash(k, 256) * 11) * (i == 0 ? .7 : s > end - .12 ? .6 : 1);
                Feather(c, p, turn, size, k % 3 == 0 ? Wet : Soot, k % 4 == 0 ? Straw : k % 4 == 2 ? Fog : Bone, k + 3);
            }
        });

        // A beam gives way, 80 px to each side. Pivot on the line of the beam: the dust hangs there, the wood falls 60 px.
        yield return Effect.Make("beam_dust", 192, 120, 13, 18, (c, i, t) =>
        {
            const double x = 96, y = 40; var puff = new PixelCanvas(192, 120); var balls = new List<(double, double, double)>();
            for (int k = 0; k < 70; k++) { double q = k / 34.5 - 1, age = t - Math.Abs(q) * .08; if (age < 0) continue; double r = (3 + Hash(k, 262) * 5.5) * Math.Min(1, .5 + age * 4) * (1 - age * .35); balls.Add((x + q * 74 * (1 + age * .12) + (Hash(k, 261) - .5) * 14, y + 2 + (Hash(k, 263) - .5) * 16 * (1 - Math.Abs(q) * .4) + age * (4 + Hash(k, 264) * 52), r)); }
            Cloud(puff, balls, Fog, Rgba.Lerp(Fog, Concrete, .55), Concrete); Shred(puff, .16 + t * .8, 266, 70, 9, 4, Concrete); Grain(puff, i, 265); c.Blit(puff, 0, 0);
            for (int k = 0; k < 22; k++) // splinters
            {
                double q = (k - 10.5) / 10.5, end = .7 + Hash(k, 267) * .3; if (t > end) continue; double v = Hash(k, 268); Pt p = new(x + q * (62 + t * 14), y - Math.Sin(Math.Min(1, t * (1.4 + v * 1.4)) * 3.14) * (2 + Hash(k, 270) * 32) + t * t * (34 + v * 50) + (v - .5) * 10);
                Splinter(c, p, (k % 2 == 0 ? 1 : -1) * (12 + v * 50 + t * 190 * (v + .3)), (9 + Hash(k, 269) * 14) * (1 - t * .3), 2.4 + v * 2, k);
            }
            if (i < 3) Strokes(c, [new(x - 60 + i * 12, y + 2), new(x - 22, y - 4), new(x - 8, y + 6), new(x + 6, y - 7), new(x + 24, y + 4), new(x + 62 - i * 12, y - 1)], 3.6 - i, [Bone, Straw], .1 + i * .25, 271 + i, 2); // the crack itself
        }, pivotX: 96, pivotY: 80);

        // Dirty water, pivot on the surface, 48 px to each side and 60 up.
        yield return Effect.Make("water_splash", 120, 88, 11, 20, (c, i, t) =>
        {
            const double x = 60, fy = 78; double[] rise = [.4, .85, 1, 1, .9, .72, .5, .28, .1, 0, 0]; var a = new PixelCanvas(120, 88);
            foreach (int layer in new[] { 0, 1 }) if (rise[i] > .05) // a torn crown: one sheet of water per layer, its rim pulled out into fingers that end in drops
            {
                double wide = 17 + Out(t) * 25 - layer * 3, high = (layer == 0 ? 56 : 36) * rise[i]; int n = layer == 0 ? 8 : 6; var rim = new List<Pt> { new(x - wide * .7, fy + 3) }; var drops = new List<(Pt p, double r)>();
                for (int k = 0; k < n; k++)
                {
                    double q = (k + .5) / n * 2 - 1 + (Hash(k, 281 + layer) - .5) * .16, h = high * (.66 + Hash(k, 282 + layer) * .4), flare = 1.05 + h / 190; Pt tip = new(x + q * wide * flare + q * 5, fy - h);
                    if (k > 0) rim.Add(new(x + ((double)k / n * 2 - 1) * wide * 1.02, fy - high * (.5 + Hash(k, 288 + layer) * .16)));
                    rim.Add(new(tip.X - 2.6 - q * 2, fy - h * .82)); rim.Add(tip + new Pt(-1.6, 1)); rim.Add(tip + new Pt(1.6, 1)); rim.Add(new(tip.X + 2.6 - q * 2, fy - h * .82)); drops.Add((tip + new Pt(q * i, -Hash(k, 289) * i * 1.2), Math.Max(.8, 1.3 + Hash(k, 290 + layer) * 1.8 - t * 1.4)));
                }
                rim.Add(new(x + wide * .7, fy + 3)); var sheet = new PixelCanvas(120, 88); Rgba body = layer == 0 ? Rgba.Lerp(Wet, Concrete, .55) : Rgba.Lerp(Concrete, Fog, .3), deep = layer == 0 ? Wet : Rgba.Lerp(Concrete, Moss, .5);
                sheet.Poly(rim, (px, py) => py > fy - high * .22 + Noise(px * .25, 284) * 4 ? deep : Noise(px * .3 + (px - x) * (py - fy) * -.002, 285 + layer) > .62 ? layer == 0 ? Moss : Fog : body);
                foreach (var (p, r) in drops) sheet.Ellipse(p, r, r * 1.1, layer == 0 ? Fog : Bone); sheet.Rim(0, -1, layer == 0 ? Fog : Bone); if (layer == 1) sheet.Rim(-1, 0, Bone); sheet.Outline(Wet); a.Blit(sheet, 0, 0);
            }
            Shred(a, i < 3 ? 0 : (i - 2) * .11, 283, 88, 9, 4, Fog); for (int y = (int)fy + 3; y < 88; y++) for (int px = 0; px < 120; px++) a.Erase(px, y); c.Blit(a, 0, 0);
            for (int side = -1; side <= 1; side += 2) for (int k = 0; k < 2; k++) // the ring on the surface, a scrawl to each side
            {
                double r = 16 + Out(t) * 32 - k * 11; if (r < 8 || i == 0 || i > 9 - k) continue; var p = new List<Pt>(); for (int q = 0; q < 6; q++) p.Add(new(x + side * (r - 11 + q * 3.2), fy + 1 + k * 3 + (q % 2) * 2 - (q == 5 ? 1 : 0)));
                Scribble(c, p, i < 6 ? 1.1 : .7, k == 0 ? Bone : Fog, 285 + i);
            }
            for (int k = 0; k < 18; k++)
            {
                double end = .55 + Hash(k, 287) * .4; if (i == 0 || t > end) continue; double q = k / 8.5 - 1, v = 46 + Hash(k, 288) * 70; Pt p = new(x + q * (14 + t * 40), fy - 10 - v * t * 1.5 + 128 * t * t); if (p.Y > fy) continue;
                int z = t < .5 && k % 3 != 0 ? 2 : 1; c.Rect((int)p.X - 1, (int)p.Y - 1, z + 2, z + 3, Wet); c.Rect((int)p.X, (int)p.Y, z, z + 1, k % 3 == 0 ? Tube : k % 3 == 1 ? Bone : Fog);
            }
        }, pivotY: 10);

        // Relics. A wing beat under his feet: two tufts open, sweep down and come apart. Pivot at the feet.
        yield return Effect.Make("relic_air", 48, 32, 7, 18, (c, i, t) =>
        {
            foreach (int m in new[] { -1, 1 }) for (int k = 3; k >= 0; k--)
            {
                double open = new[] { .45, 1, 1, .95, .85, .7, .5 }[i], deg = -46 + k * 20 + i * 9; Pt root = new(24 + m * (3 + i * .7), 17 + i * .7); double l = (17 - k * 2.6) * open; if (i > 4 && (k + i) % 2 == 0) continue;
                Pt d = new Pt(Math.Cos(deg * Math.PI / 180) * m, Math.Sin(deg * Math.PI / 180)); Pt n = new(-d.Y, d.X); double w = 2.3 * open;
                c.Poly([root - n * (w + 1), root + d * (l * .7) - n * (w + 1), root + d * (l + 1.5), root + d * (l * .7) + n * (w + 1), root + n * (w + 1)], Soot);
                c.Poly([root - n * w, root + d * (l * .7) - n * w, root + d * l, root + d * (l * .7) + n * w, root + n * w], k == 0 ? Bone : k == 1 ? Fog : k == 2 ? Bone : Straw);
            }
            if (i > 0) for (int k = 0; k < 8; k++) { double q = k / 3.5 - 1; if (t > .5 + Hash(k, 291) * .5) continue; c.Rect((int)(24 + q * (7 + t * 13)), (int)(27 - Hash(k, 292) * 4 + t * 2), t < .5 ? 2 : 1, 1, k % 2 == 0 ? Fog : Bone); }
        }, pivotY: 4);

        // A plate that is only there for a blink: scratched iron, one streak of light across it, gone in strips. Pivot in the middle.
        yield return Effect.Make("relic_shell", 48, 48, 7, 18, (c, i, _) =>
        {
            var a = new PixelCanvas(48, 48); double s = i == 0 ? 1.18 : i == 1 ? .96 : 1; Pt P(double x, double y) => new(24 + x * s, 24 + y * s);
            Pt[] o = [P(-13, -13), P(-5, -15), P(0, -13), P(6, -16), P(13, -12), P(14, 1), P(9, 10), P(1, 17), P(-8, 11), P(-14, 2)];
            a.Poly(o, (x, y) => i == 0 ? Bone : Hash(x / 3, y / 2 + 301) is var q && q < .14 ? Moss : q < .3 ? Rust : x + y / 4 < 30 ? Fog : Concrete);
            if (i > 0) { a.Rim(0, -1, Bone); a.Rim(-1, 0, Bone); a.Rim(1, 0, DarkRust); a.Rim(0, 1, DarkRust); a.Line(P(2, -13), P(-2, -5), Soot); a.Line(P(-2, -5), P(3, 1), Soot); foreach (Pt p in new[] { P(-9, -8), P(9, -8), P(0, 10) }) a.Rect((int)p.X, (int)p.Y, 2, 2, Straw); }
            if (i is > 0 and < 5) { double at = -18 + i * 9; for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) if (a.Get(x, y).A > 0) { double d = x - 24 + (y - 24) * .5 - at + Hash(y, 303) * 2; if (d is > 0 and < 6 || d is > 8 and < 10) a.Set(x, y, Bone); } }
            Shred(a, i < 4 ? 0 : (i - 3) * .24, 305, 62, 9, 3, Straw); a.Outline(i < 2 ? Straw : DarkRust); a.Outline(Soot); c.Blit(a, 0, 0);
        });
    }

    /// <summary>The two walls that hide a change of place. Single pictures, moved by the game; both are solid across their whole middle.</summary>
    public static IEnumerable<Effect> Wrecks()
    {
        Rgba wood = Rgba.Hex("5A4A36"), woodDark = Rgba.Hex("3A3024"), woodLight = Rgba.Hex("8A7450"), foam = Rgba.Lerp(Fog, Bone, .6), murk = Rgba.Lerp(Wet, Moss, .35), tin = Rgba.Lerp(Concrete, Fog, .3);

        // Each piece is drawn on a canvas of its own size, which keeps these two large pictures quick to make.
        static void Piece(PixelCanvas c, Pt at, double reach, Action<PixelCanvas, Pt> draw) { int r = (int)reach + 3, ox = (int)at.X - r, oy = (int)at.Y - r; var b = new PixelCanvas(r * 2, r * 2); draw(b, new(at.X - ox, at.Y - oy)); b.Outline(Soot); c.Blit(b, ox, oy); }

        // The floor gives way. Use and size as wreck_glass: solid for y 120..560, taller than the screen, splinters at both ends.
        yield return Effect.Make("wreck_planks", 704, 680, 1, 1, (c, _, _) =>
        {
            void Board(Pt where, double deg, double len, double w, int seed, double dim) => Piece(c, where, len / 2 + w + 14, (b, at) => // a floorboard broken off at both ends
            {
                Pt P(double x, double y) => at + new Pt(x, y).Rotate(deg); double h = len / 2; var o = new List<Pt>(); Rgba T(Rgba k) => Rgba.Lerp(k, Soot, dim);
                for (int k = 0; k <= 5; k++) o.Add(P(-h + (k % 2 == 0 ? -1 : 1) * Hash(k, seed) * 13, -w / 2 + k * w / 5)); for (int k = 5; k >= 0; k--) o.Add(P(h + (k % 2 == 0 ? 1 : -1) * Hash(k, seed + 1) * 13, -w / 2 + k * w / 5));
                Rgba face = seed % 3 == 0 ? wood : seed % 3 == 1 ? Rgba.Lerp(wood, Concrete, .45) : Rgba.Lerp(wood, DarkRust, .4);
                b.Poly(o, (x, y) => { Pt q = (new Pt(x + .5, y + .5) - at).Rotate(-deg); double g = Hash((int)Math.Floor((q.Y + Noise(q.X / 26, seed + 2) * 2) / 1.8) + 60, seed + 3 + (int)Math.Floor(q.X / 40)); return T(q.Y < -w / 2 + 2 ? woodLight : g < .22 ? woodDark : g > .9 ? woodLight : q.Y > w / 2 - 3 ? woodDark : face); });
                foreach (int m in new[] { -1, 1 }) for (int k = 0; k < 2; k++) { Pt n = P(m * (h - 16), (k * 2 - 1) * w * .22); b.Rect((int)n.X, (int)n.Y, 2, 2, T(Rust)); b.Set((int)n.X, (int)n.Y + 2, Soot); }
            });
            void Dust(double x, double y, double r, int seed, bool dark) { var balls = new List<(double, double, double)>(); for (int k = 0; k < 12; k++) balls.Add((x + (Hash(k, seed) - .5) * r * 3.2, y + (Hash(k, seed + 1) - .5) * r * 1.6, r * (.3 + Hash(k, seed + 2) * .5))); var d = new PixelCanvas(704, 680); if (dark) Cloud(d, balls, Concrete, Rgba.Lerp(Concrete, Wet, .5), Wet); else Cloud(d, balls, Fog, Rgba.Lerp(Fog, Concrete, .55), Concrete); Shred(d, .12, seed + 3, 80, 14, 5, Concrete); c.Blit(d, 0, 0); }
            void Gush(double x, double top, double bottom, double w, int seed) // dirty water pouring through, foam on both edges
            {
                for (int y = (int)top; y < bottom; y++) { double v = (y - top) / (bottom - top), half = w / 2 * (.75 + v * .5) + Noise(y / 13.0, seed) * 4, mid = x + Noise(y / 60.0, seed + 1) * 9, end = Math.Min(1, Math.Min(v, 1 - v) * 9);
                    for (int px = (int)(mid - half); px < mid + half; px++) { double q = Math.Abs(px - mid) / half, s = Hash(px / 3, seed + 2 + (y + px / 3 * 17) / 34); if (Hash(px / 2, seed + 3) > end + .25) continue; c.Set(px, y, q > .9 ? Soot : q > .74 ? foam : s < .16 ? foam : s < .4 ? Fog : s < .72 ? Rgba.Lerp(Concrete, Tube, .18) : Concrete); } }
            }
            for (int x = 0; x < 704; x++) { int up = (int)(116 - Hash(x / 11, 398) * 34 - Hash(x / 3, 397) * 5), down = (int)(564 + Hash(x / 11, 399) * 34 + Hash(x / 3, 396) * 5); c.Rect(x, up, 1, down - up, Soot); } for (int y = 116; y < 564; y++) for (int x = 0; x < 704; x++) if (Hash(x / 5, y / 46 + 401) < .3) c.Set(x, y, Wet);
            for (int end = 0; end < 2; end++) for (int k = 0; k < 44; k++) { double x = k * 16.5 + Hash(k, 403 + end) * 12, reach = 40 + Hash(k, 405 + end) * 62; Board(new(x, end == 0 ? 128 - reach * .35 : 552 + reach * .35), 90 + (Hash(k, 407 + end) - .5) * 34, reach * 1.5, 13 + Hash(k, 409) * 8, k + end * 40, .25); }
            for (int k = 0; k < 70; k++) Board(new(Hash(k, 411) * 704, 140 + Hash(k, 412) * 400), Hash(k, 413) * 180, 90 + Hash(k, 414) * 80, 16 + Hash(k, 415) * 8, k + 100, .3);
            for (int k = 0; k < 7; k++) Dust(50 + k * 104 + Hash(k, 416) * 30, 170 + Hash(k, 417) * 340, 40, 420 + k * 5, true);
            foreach (var (x, t, b, w) in new[] { (96, 90, 470, 40), (318, 150, 610, 58), (560, 70, 420, 46), (654, 250, 600, 30) }) Gush(x, t, b, w, 460 + x);
            for (int k = 0; k < 26; k++) Board(new(20 + k * 27 % 704 + Hash(k, 471) * 20, 130 + (k * 61 % 420) + Hash(k, 472) * 14), -60 + Hash(k, 473) * 120, 100 + Hash(k, 474) * 90, 19 + Hash(k, 475) * 9, k + 200, 0);
            for (int k = 0; k < 9; k++) // torn cables, the bare ends splayed
            {
                Pt at = new(30 + k * 82 + Hash(k, 481) * 30, 110 + Hash(k, 482) * 220); double g = 60 + Hash(k, 483) * 60; var p = new List<Pt>(); for (int q = 0; q < 34; q++) { p.Add(at); at += new Pt(6.5, 0).Rotate(g); g += Noise(q / 6.0, 484 + k) * 11; }
                for (int q = 1; q < 34; q++) c.Limb(p[q - 1], p[q], 3.6, 3.6, Soot); for (int q = 1; q < 34; q++) { c.Limb(p[q - 1], p[q], 2.2, 2.2, k % 3 == 0 ? Flannel : Concrete); c.Line(p[q - 1] + new Pt(-1, -1), p[q] + new Pt(-1, -1), k % 3 == 0 ? Rust : Fog); } for (int q = -2; q <= 2; q++) c.Limb(at, at + new Pt(11, 0).Rotate(g + q * 22), 1, .6, q % 2 == 0 ? Straw : Bone);
            }
            for (int k = 0; k < 5; k++) Dust(40 + k * 150 + Hash(k, 485) * 40, 190 + Hash(k, 486) * 310, 26, 490 + k * 5, false);
            for (int k = 0; k < 70; k++) Piece(c, new(Hash(k, 511) * 704, 24 + Hash(k, 512) * 632), 22, (b, at) => Splinter(b, at, 40 + Hash(k, 513) * 100, 12 + Hash(k, 514) * 20, 3 + Hash(k, 515) * 2.5, k));
            for (int k = 0; k < 130; k++) { int x = (int)(Hash(k, 516) * 704), y = (int)(10 + Hash(k, 517) * 660), l = 3 + k % 4 * 2; c.Rect(x - 1, y - 1, 4, l + 2, Soot); c.Rect(x, y, 2, l, k % 3 == 0 ? Bone : foam); }
        });

        // The wall of the warehouse. Use and size as wreck_wall: solid for x 160..880 over the full height, moving with its left edge first.
        yield return Effect.Make("wreck_rust", 1024, 416, 1, 1, (c, _, _) =>
        {
            Rgba brick = Rgba.Hex("6B3A2E"), brickDark = Rgba.Hex("4A2A24"), mortar = Rgba.Lerp(Concrete, Wet, .4), dull = Rgba.Lerp(Rust, Rgba.Hex("4A3A34"), .42), pale = Rgba.Lerp(Straw, Rgba.Hex("5E5048"), .5), dark = Rgba.Lerp(DarkRust, Wet, .25);
            void Tin(Pt where, double deg, double w, double h, int seed, double dim) => Piece(c, where, (w + h) / 2 + 26, (b, at) => // corrugated sheet, rusted from its torn edge
            {
                Pt P(double x, double y) => at + new Pt(x, y).Rotate(deg); var o = new List<Pt>(); Rgba T(Rgba k) => Rgba.Lerp(k, Soot, dim);
                for (int k = 0; k <= 10; k++) o.Add(P(-w / 2 + k * w / 10, -h / 2 - Hash(k, seed) * 9)); o.Add(P(w / 2 + 6, -h * .1)); for (int k = 10; k >= 0; k--) o.Add(P(-w / 2 + k * w / 10, h / 2 + (Hash(k, seed + 1) - .4) * 26)); o.Add(P(-w / 2 - 5, h * .2));
                b.Poly(o, (x, y) => { Pt q = (new Pt(x + .5, y + .5) - at).Rotate(-deg); double wave = Mod(q.X, 11) / 11, rot = Noise(q.X / 15, seed + 2) * 16 + Noise(q.Y / 9, seed + 3) * 7 + q.Y; bool rusty = rot > h * .12 || rot < -h * .42; return T(wave < .2 ? rusty ? pale : Fog : wave < .55 ? rusty ? dull : tin : wave < .8 ? rusty ? dark : Concrete : rusty ? Rgba.Lerp(dark, Soot, .5) : Wet); });
            });
            void Girder(Pt where, double deg, double len, int seed) => Piece(c, where, len / 2 + 22, (b, at) =>
            {
                Pt P(double x, double y) => at + new Pt(x, y).Rotate(deg); double h = len / 2; void Box(double x, double y, double w, double t, Rgba k) => b.Poly([P(x, y), P(x + w, y + (Hash(seed, 3) - .5) * 4), P(x + w, y + t), P(x, y + t)], k);
                Box(-h, -13, len, 26, dark); Box(-h, -13, len, 6, dull); Box(-h, -13, len, 2, pale); Box(-h, 7, len, 6, Rgba.Lerp(Flannel, Wet, .35)); for (double x = -h + 14; x < h - 12; x += 30) { b.Ellipse(P(x, 0), 4.5, 4.5, Soot); b.Rect((int)P(x + 14, -9).X, (int)P(x + 14, -9).Y, 2, 2, Bone); b.Rect((int)P(x + 14, 10).X, (int)P(x + 14, 10).Y, 2, 2, Straw); }
                foreach (int m in new[] { -1, 1 }) b.Poly([P(m * h, -15), P(m * (h - 9), -4), P(m * (h - 2), 1), P(m * (h - 12), 8), P(m * h, 15), P(m * (h + 4), 0)], Soot);
            });
            void Bricks(Pt where, double deg, int cols, int rows, int seed) => Piece(c, where, cols * 10 + rows * 6 + 24, (b, at) => // a lump of wall still holding together
            {
                for (int r = 0; r < rows; r++) for (int q = 0; q < cols; q++)
                {
                    if ((r == 0 || r == rows - 1 || q == 0 || q == cols - 1) && Hash(q * 9 + r, seed) < .42) continue; double x = (q - cols / 2.0 + r % 2 * .5) * 19, y = (r - rows / 2.0) * 10; Pt P(double u, double v) => at + new Pt(x + u, y + v).Rotate(deg);
                    b.Poly([P(-1, -1), P(20, -1), P(20, 11), P(-1, 11)], mortar); Rgba k = Hash(q * 5 + r * 3, seed + 1) is var z && z < .3 ? brickDark : z > .86 ? Rgba.Lerp(brick, Moss, .5) : brick; b.Poly([P(1, 1), P(18, 1), P(18, 9), P(1, 9)], k); b.Line(P(1, 1), P(17, 1), Rgba.Lerp(k, Straw, .4));
                }
            });
            c.Rect(160, 0, 720, 416, Soot); for (int y = 0; y < 416; y++) for (int x = 160; x < 880; x++) if (Hash(x / 60, y / 5 + 531) < .3) c.Set(x, y, Wet);
            for (int k = 0; k < 13; k++) { Tin(new(150 + Hash(k, 533) * 26, k * 34), 70 + Hash(k, 534) * 40, 62, 74 + Hash(k, 535) * 40, 540 + k * 4, .3); Tin(new(880 + Hash(k, 536) * 20, k * 34), -110 + Hash(k, 537) * 40, 62, 70 + Hash(k, 538) * 90, 600 + k * 4, .3); }
            for (int k = 0; k < 54; k++) if (k % 3 == 0) Bricks(new(210 + Hash(k, 651) * 620, Hash(k, 652) * 416), Hash(k, 653) * 90 - 45, 5, 6, 660 + k); else Tin(new(200 + k * 12.2, (k * 173 % 416)), Hash(k, 653) * 180, 100 + Hash(k, 654) * 60, 90 + Hash(k, 655) * 50, 660 + k * 4, .5);
            for (int k = 0; k < 8; k++) Girder(new(190 + k * 92 + Hash(k, 781) * 30, 40 + (k * 157 % 340)), -50 + Hash(k, 782) * 100, 190 + Hash(k, 783) * 110, k);
            for (int k = 0; k < 9; k++) Tin(new(170 + k * 84 + Hash(k, 791) * 24, 50 + (k * 131 % 320)), -40 + Hash(k, 792) * 80, 88 + Hash(k, 793) * 40, 70 + Hash(k, 794) * 34, 800 + k * 4, 0);
            for (int k = 0; k < 8; k++) Bricks(new(130 + k * 98 + Hash(k, 841) * 30, 30 + (k * 211 % 370)), Hash(k, 842) * 70 - 35, 3 + k % 3, 4 + k % 2, 850 + k);
            for (int k = 0; k < 26; k++) { Pt p = new(50 + Hash(k, 861) * 110 + (k % 4 == 0 ? 760 : 0), Hash(k, 862) * 416); if (k % 2 == 0) Bricks(p, Hash(k, 863) * 180, 1, 1, 899); else Piece(c, p, 24, (b, at) => Splinter(b, at, Hash(k, 864) * 60 - 30, 18 + Hash(k, 865) * 16, 6, k * 3 + 1)); } // thrown ahead of it
            for (int k = 0; k < 250; k++) // rain driven sideways
            {
                Pt p = new(30 + Hash(k, 871) * 960, Hash(k, 872) * 430 - 10), q = p + new Pt(-1, .55) * (9 + Hash(k, 873) * 20); c.Limb(p, q, 1.3, 1.3, Soot); c.Line(p, q, k % 3 == 0 ? Bone : Fog);
            }
        });
    }

    // ---- whole pictures used twice ----


    static void RustCut(PixelCanvas c, int i)
    {
        double[] from = [0, 0, 0, .14, .34, .5, .62, .7, .76], to = [.42, 1, 1, 1, 1, 1, 1, 1, 1], w = [8, 19, 17, 14.5, 12, 10, 8, 6, 4.5], tear = [0, 0, .08, .2, .34, .48, .6, .72, .84];
        List<Pt> Arc(double dx, double dy, double k) { Pt a = new(6, 118), b = new(74, 128), d = new(112, 92), e = new(104, 14); var o = new List<Pt>(); for (int q = 0; q <= 24; q++) { double t = q / 24.0, u = 1 - t; Pt p = a * (u * u * u) + b * (3 * u * u * t) + d * (3 * u * t * t) + e * (t * t * t); o.Add(new(48 + (p.X - 48) * k + dx, 98 + (p.Y - 98) * k + dy)); } return o; }
        double Belly(double q) => Math.Min(1, q * 1.5 + .1) * Math.Min(1, (1 - q) * 3.4 + .06); var art = new PixelCanvas(136, 136);
        if (i > 0) { Tear(art, Arc(-7, -2, .86), w[i] * .55, Belly, .2, 11 + i, Under, from[i], to[i]); Tear(art, Arc(-13, -5, .7), w[i] * .3, Belly, .3, 15 + i, Dull, from[i], to[i]); }
        Tear(art, Arc(0, 0, 1), w[i], Belly, .04 + i * .03, 3 + i / 2, Blade, from[i], to[i], 1);
        if (i is > 0 and < 6) for (int k = 0; k < 3; k++) { var p = Arc(3 + k * 3, 2 + k, 1.02 + k * .02); int a = (int)(24 * from[i]) + 6 + k * 3; Scribble(art, p.Skip(a).Take(12 - i).ToList(), .7, k == 1 ? Gold : Bone, 21 + k + i); } // flying ends of the scratch
        art.Outline(Soot); Shred(art, tear[i], 25, -58, 15, 3.4, Rust); c.Blit(art, 0, 0);
        for (int k = 0; k < 13; k++) // grit from the floor, then scraps off the blade
        {
            double t = i / 8.0, end = .45 + Hash(k, 26) * .5; if (i == 0 || t > end) continue;
            if (k < 7) { Pt p = new(34 + k * 9 + t * 20, 122 - Math.Sin(Math.Min(1, t / end) * 3.14) * (8 + Hash(k, 27) * 18)); c.Rect((int)p.X, (int)p.Y, 3, t < .4 ? 2 : 1, k % 3 == 0 ? Gold : k % 3 == 1 ? Bone : Straw); }
            else Scrap(c, new(86 + (Hash(k, 28) - .3) * 40 + t * 18, 88 - Hash(k, 29) * 64 + t * t * 26), k * 47 + t * 260, 5.4 - t * 3, k % 4 == 0 ? Magenta : k % 4 == 1 ? Gold : Bone, k);
        }
    }

    static void Howl(PixelCanvas c, double x, double y, double r, int i, int n, double big, int seed)
    {
        double t = i / (n - 1.0), w = (i == 0 ? 3.2 : 3.4 - 2.2 * t) * Math.Sqrt(big), dry = .03 + Math.Max(0, t - .35) * .7; var a = new PixelCanvas(c.Width, c.Height); int s = seed + i * 3, waves = (int)((5 + i * .6) * big);
        double amp = (i == 0 ? 7 : 15 - t * 6) * Math.Sqrt(big); r -= amp * .62; if (i == 0) waves = (int)(4 * big);
        if (i > 0) { Loop(a, x + 3, y + 3, r * .92, amp, w, i < n - 3 ? Magenta : Plum, s + 1, dry + .08, waves); Loop(a, x - 3, y + 1, r * .8, amp * .8, w * .8, Rust, s + 2, dry + .1, waves); }
        if (i is > 0 && i < n - 3) Loop(a, x + 1, y - 2, r * .7, amp * .7, Math.Max(1.2, w * .45), Gold, s + 5, .3, waves);
        if (i < n - 2) Loop(a, x + 2, y - 2, r * .96, amp * .8, w * .7, Straw, s + 9, dry + .1, waves);
        Loop(a, x, y, r, amp, w + 1.6, DarkRust, s, dry, waves); Loop(a, x, y, r, amp, w, i < n * .7 ? Bone : Straw, s, dry, waves);
        a.Outline(Soot); Shred(a, Math.Max(0, t - .42) * 1.1, seed + 7, -20, 14, 3.4, Rust); c.Blit(a, 0, 0);
    }

    /// <summary>One scrawl of the blade. Few points are straight cuts, each a tapered stroke; many points are one continuous curve, thick and thin like a brush.</summary>
    static Effect Wild(string name, int seed, int w, int h, Pt[] path, double half) => Effect.Make(name, w, h, 7, 26, (c, i, _) =>
    {
        double[] to = [.45, 1, 1, 1, 1, 1, 1], k = [.8, 1, .84, .68, .54, .42, .32]; var a = new PixelCanvas(w, h); bool curve = path.Length > 8; int cuts = curve ? 7 : path.Length - 1;
        foreach (int layer in new[] { 0, 1 }) for (int q = 0; q < cuts; q++)
        {
            if (q >= Math.Ceiling(cuts * to[i]) || q < i - 3) continue; double fat = half * k[i] * (.62 + .5 * q / cuts); Pt off = layer == 0 ? new Pt(-5, 5) : new Pt(0, 0); var p = new List<Pt>();
            if (curve) { int n = (path.Length - 1) / cuts; for (int j = -2; j <= n + 2; j++) p.Add(path[Math.Clamp(q * n + j, 0, path.Length - 1)] + off); p = p.Distinct().ToList(); }
            else { Pt s = path[q], e = path[q + 1], d = e - s; for (int j = 0; j <= 6; j++) { double v = j / 6.0; p.Add(s + d * (v * 1.12 - .06) + new Pt(-d.Y, d.X) * (Math.Sin(v * 3.14) * .09 * (q % 2 == 0 ? 1 : -1)) + off); } }
            p = p.Select((z, j) => z + new Pt(Noise(j * .7 + i * .4, seed + q) * 1.6, Noise(j * .7 + i * .4, seed + q + 40) * 1.6)).ToList();
            var s1 = new PixelCanvas(w, h); Tear(s1, p, layer == 0 ? fat * .6 : fat, z => Math.Pow(Math.Sin(Math.Clamp(z, .02, .985) * 3.14), curve ? .5 : .75), i * .05, seed + q * 5 + i / 2, layer == 0 ? Under : Edge, 0, 1, q % 2 == 0 || curve ? 1 : -1); s1.Outline(Soot); a.Blit(s1, 0, 0);
        }
        Shred(a, i < 2 ? 0 : (i - 1) * .16, seed + 3, -14, 13, 3.4, Rust); c.Blit(a, 0, 0);
        for (int q = 0; q < 9; q++) { double t = i / 6.0; if (i == 0 || t > .5 + Hash(q, seed + 4) * .5) continue; Pt p = path[(int)(Hash(q, seed + 5) * path.Length)], d = p - new Pt(w * .45, h * .5); Scrap(c, p + d * (.1 + t * .3) + new Pt(0, t * t * 14), q * 60 + t * 280, 5.4 - t * 2.8, q % 3 == 0 ? Gold : q % 3 == 1 ? Bone : Magenta, q); }
    }, pivotX: 40, pivotY: h / 2);

    static void Encore(PixelCanvas c, int i, bool bare)
    {
        const double x = 104, fy = 137; double t = i / 10.0; var a = new PixelCanvas(208, 152);
        double[] from = [.0, 0, .16, .4, .58, .7, .8], w = [11, 19, 16, 12.5, 9, 6.5, 4.5];
        List<Pt> Fall(double k, double dx) { Pt p0 = new(28, 40), p1 = new(66, -14), p2 = new(116, 26), p3 = new(108, 137); var o = new List<Pt>(); for (int q = 0; q <= 24; q++) { double v = q / 24.0, u = 1 - v; Pt p = p0 * (u * u * u) + p1 * (3 * u * u * v) + p2 * (3 * u * v * v) + p3 * (v * v * v); o.Add(new(x + (p.X - x) * k + dx, fy + (p.Y - fy) * k)); } return o; }
        if (i < 7)
        {
            double Belly(double q) => Math.Min(1, q * 1.3 + .08) * Math.Min(1, (1 - q) * 5 + .35);
            Tear(a, Fall(.86, -6), w[i] * .5, Belly, .2, 311 + i, Under, from[i], i == 0 ? .7 : 1); Tear(a, Fall(1, 0), w[i], Belly, .04 + i * .04, 315 + i / 2, Blade, from[i], i == 0 ? .7 : 1, 1);
            a.Outline(Soot); Shred(a, i < 2 ? 0 : (i - 1) * .13, 317, 74, 16, 3.6, Rust); c.Blit(a, 0, 0);
        }
        if (i == 0) return;
        foreach (int m in new[] { -1, 1 }) for (int k = 0; k < 3; k++) // cracks run out along the floor, forking
        {
            double reach = (k == 0 ? 92 : k == 1 ? 66 : 40) * Math.Min(1, .5 + i * .28); Pt at = new(x + m * 3, fy + 1); int n = 9; var crack = new PixelCanvas(208, 152); // dark edge added once, so the line stays whole
            for (int q = 1; q <= n; q++)
            {
                Pt to = new(x + m * reach * q / n, fy + 1 + k * 4.6 * Math.Min(1, q / 3.0) + (Hash(q, 321 + k + m) - .5) * 5.4); if (to.Y > 150) to = new(to.X, 150); double r = (3.2 - k * .5) * (1 - q / (n + 2.0)) * (i < 7 ? 1 : 1 - (i - 6) * .2);
                if (i > 6 && q > n - (i - 6) * 1.6) break; crack.Limb(at, to, Math.Max(.6, r * .62), Math.Max(.6, r * .5), i < 3 ? Bone : i < 6 ? (k == 1 ? Rust : Straw) : k == 0 ? Rust : DarkRust);
                if (!bare && q == 4 && i < 7) crack.Limb(to, to + new Pt(m * 9, k == 0 ? -4 : 4), 1, .6, Gold); at = to;
            }
            crack.Outline(Soot); c.Blit(crack, 0, 0);
        }
        if (i < 8) for (int k = 0; k < 11; k++) // torn slivers thrown up from the blow
        {
            double g = -90 + (k - 5) * 15.5, hollow = Math.Max(0, i - 1) * 10, l = (k % 2 == 0 ? 68 : 44) * (i == 1 ? .85 : 1) * (.75 + Hash(k, 331) * .35), fat = (k % 2 == 0 ? 6.5 : 4.6) * (1 - i * .11); if (hollow > l - 8) continue; Pt d = new Pt(1, 0).Rotate(g), o = new(x, fy - 2);
            var s = new PixelCanvas(208, 152); Tear(s, [o + d * hollow, o + d * ((hollow + l) / 2) + new Pt(Hash(k, 333) * 6 - 3, 0), o + d * l], fat, q => 1.05 - q, .06 + i * .06, 335 + k + i, k % 3 == 1 ? Under : Blade); s.Outline(Soot); c.Blit(s, 0, 0);
        }
        if (i == 1) { var knot = new PixelCanvas(208, 152); Strokes(knot, Zigzag(new(x, fy - 5), 0, 48 - i * 10, 20 - i * 4, 7, 341), 4.5, [Bone, Bone, Bone, Rust], .02, 343 + i, 3); knot.Outline(Soot); c.Blit(knot, 0, 0); }
        for (int k = 0; k < (bare ? 3 : 5); k++) // the strings, snapped: each whips up and curls at the end
        {
            if (i > 8 || i > 6 && k % 2 == i % 2) continue; double m = k % 2 == 0 ? 1 : -1, u = Math.Min(1, i / 3.0), sag = Math.Max(0, i - 4) * 5.5, l = (52 + k * 9) * u; var p = new List<Pt>(); Pt at = new(x + m * (4 + k * 2), fy - 3); double g = -90 + m * (18 + k * 9 + sag * 1.6);
            for (int q = 0; q < 22; q++) { p.Add(at); double curl = q < 11 ? m * (1.5 + Math.Sin(i * 1.7 + k) * 2.4) : m * (15 + i * 2.5); at += new Pt(l / 22, 0).Rotate(g); g += curl; }
            if (i < 7) for (int q = 1; q < p.Count; q++) c.Limb(p[q - 1], p[q], 1.5, 1.5, Soot); for (int q = 1; q < p.Count; q++) if (i < 7 || Hash(q / 3, k + i) > .4) c.Line(p[q - 1], p[q], k % 3 == 0 ? Gold : k % 3 == 1 ? Bone : Straw);
        }
        Rubble(c, x, fy, 58, i, 11, 351, 7);
        if (!bare) for (int k = 0; k < 11; k++) { if (t > .5 + Hash(k, 355) * .45) continue; double q = k / 6.5 - 1; Scrap(c, new(x + q * (26 + Out(t) * 60), fy - 20 - Hash(k, 356) * 40 - Out(t) * 34 + t * t * 80), k * 45 + t * 300, 6 - t * 3.4, k % 4 == 0 ? Gold : k % 4 == 2 ? Magenta : k % 2 == 0 ? Rust : Bone, k); }
    }

    // ---- the hand ----

    /// <summary>
    /// One dry, torn stroke along a path. Each lane of the brush skips on its own, both edges are frayed, and the ends are bristles, not caps.
    /// half is the half width in pixels, shape its profile (0..1 along the visible part), dry how much paint is missing, ramp from the leading edge inwards.
    /// side picks the leading edge: 1 is the outside of a path that turns left on screen.
    /// </summary>
    static void Tear(PixelCanvas c, IReadOnlyList<Pt> path, double half, Func<double, double> shape, double dry, int seed, Rgba[] ramp, double from = 0, double to = 1, int side = 1)
    {
        if (half < .4 || path.Count < 2) return; int n = path.Count - 1; var at = new double[n + 1]; for (int k = 0; k < n; k++) at[k + 1] = at[k] + (path[k + 1] - path[k]).Length; double len = at[n]; if (len < 1) return;
        c.Shade((int)(path.Min(p => p.X) - half - 2), (int)(path.Min(p => p.Y) - half - 2), (int)(path.Max(p => p.X) + half + 2), (int)(path.Max(p => p.Y) + half + 2), (x, y) =>
        {
            Pt p = new(x + .5, y + .5); double best = 1e9, s = 0, d = 0;
            for (int k = 0; k < n; k++)
            {
                Pt a = path[k], v = path[k + 1] - a, q = p - a; double l = Math.Max(.01, v.Length), u = (q.X * v.X + q.Y * v.Y) / (l * l), z = Math.Clamp(u, 0, 1); Pt off = q - v * z;
                if (off.Length < best) { best = off.Length; s = at[k] + (k == 0 && u < 0 || k == n - 1 && u > 1 ? u : z) * l; d = (v.X * q.Y - v.Y * q.X) / l * side; }
            }
            if (best > half * 1.2 + 1) return Rgba.Clear; int lane = (int)Math.Floor(d / 1.6) + 50; double bristle = Hash(lane, seed) * Math.Min(9, half); double t = (s - from * len) / Math.Max(1, (to - from) * len);
            if (s < from * len + bristle * (from > 0 ? 2.5 : 1) || s > to * len - bristle * .8) return Rgba.Clear;
            double w = half * shape(Math.Clamp(t, 0, 1)), up = w * (.82 + .2 * Noise(s / 13, seed)) - Hash((int)(s / 2), seed + 1) * Math.Min(1.6, w * .3), down = w * (.72 + .34 * Noise(s / 11, seed + 2)) - Hash((int)(s / 3.5), seed + 3) * Math.Min(2, w * .3);
            if (d > Math.Max(.5, up) || -d > Math.Max(.5, down)) return Rgba.Clear; double depth = up - d, body = Math.Max(1, up + down), rel = depth / body;
            double run = 7 + Hash(lane, seed + 4) * 15; int piece = (int)(s / run + Hash(lane, seed + 5) * 9); double miss = dry + rel * .2 + (1 - t) * .22; bool thin = body < 3.2;
            if (!thin && t < .97 && Hash(lane * 31 + piece, seed + 6) < miss * .45) return Rgba.Clear;
            int col = (int)(rel * ramp.Length + (t < .3 ? 1 : 0)); if (!thin && Hash(lane * 17 + piece, seed + 7) < .1 + dry * .5) col += 2; // a scratch down to the color below
            return ramp[Math.Clamp(col, 0, ramp.Length - 1)];
        });
    }

    /// <summary>A scrawl of straight strokes, each laid over the last with its own dark edge.</summary>
    static void Strokes(PixelCanvas c, IReadOnlyList<Pt> p, double half, Rgba[] ramp, double dry, int seed, double overshoot)
    {
        for (int k = 1; k < p.Count; k++)
        {
            Pt d = p[k] - p[k - 1]; if (d.Length < 1) continue; d *= 1 / d.Length; var s = new PixelCanvas(c.Width, c.Height); double w = half * (.7 + Hash(k, seed + 9) * .5);
            Tear(s, [p[k - 1] - d * overshoot, (p[k - 1] + p[k]) * .5 + new Pt(-d.Y, d.X) * ((Hash(k, seed + 8) - .5) * 5), p[k] + d * overshoot], w, q => .6 + .5 * Math.Sin(q * 3.14), dry, seed + k * 3, ramp); s.Outline(ramp[^1]); c.Blit(s, 0, 0);
        }
    }

    /// <summary>Back and forth across the middle, like crossing something out. Fits a box of w x h turned by deg.</summary>
    static List<Pt> Zigzag(Pt m, double deg, double w, double h, int n, int seed)
    {
        var o = new List<Pt>(); for (int k = 0; k <= n; k++) { double q = k / (double)n * 2 - 1, reach = (k % 2 == 0 ? -1 : 1) * (.72 + Hash(k, seed) * .28) * Math.Sqrt(Math.Max(.2, 1 - q * q * .7)); o.Add(m + new Pt(reach * w / 2, q * h / 2 + (Hash(k, seed + 1) - .5) * 6).Rotate(deg)); }
        return o;
    }

    /// <summary>Thin pen line with a tremble and a soot edge.</summary>
    static void Scribble(PixelCanvas c, IReadOnlyList<Pt> p, double r, Rgba col, int seed)
    {
        Pt J(int k) => p[k] + new Pt(Hash(k, seed) - .5, Hash(k, seed + 1) - .5) * 1.4;
        for (int k = 1; k < p.Count; k++) c.Limb(J(k - 1), J(k), r + 1, r + 1, Soot); for (int k = 1; k < p.Count; k++) c.Limb(J(k - 1), J(k), Math.Max(.6, r * (.7 + Hash(k, seed + 2) * .6)), Math.Max(.6, r), col);
    }

    /// <summary>A loop drawn by a shaking hand: it wanders, overshoots its own start, and breaks into a waveform in bursts.</summary>
    static void Loop(PixelCanvas c, double x, double y, double r, double amp, double w, Rgba col, int seed, double dry, int waves)
    {
        if (r < 2) return; int n = Math.Max(24, waves * 6); double start = Hash(seed, 3) * 360; Pt last = default; bool first = true;
        for (int k = 0; k <= n * 1.08; k++)
        {
            double v = k / (double)n, loud = Math.Clamp(Noise(v * 7, seed + 1) * 1.6 + .3, .06, 1.2), zig = (k % 2 == 0 ? 1 : -1) * amp * loud * (.3 + Hash(k, seed + 2) * .9), wander = r * (.1 * Noise(v * 3.3, seed + 3) + (v - .5) * .09);
            Pt p = new Pt(x, y) + new Pt(Math.Min(r + wander + zig, x - w - 2), 0).Rotate(start + v * 360);
            if (!first && Hash(k / 3, seed + 4) > dry) { double z = w / 2 * (.55 + Math.Abs(Noise(v * 9, seed + 5)) * .9) * (loud > .4 ? .8 : 1); c.Limb(last, p, Math.Max(.6, z), Math.Max(.6, z), col); }
            last = p; first = false;
        }
    }

    /// <summary>Tears a drawing away in long strips. amount 0..1, along is the length of a strip, across its width, deg its direction. The lips of each tear show the under color.</summary>
    static void Shred(PixelCanvas c, double amount, int seed, double deg, double along, double across, Rgba under)
    {
        if (amount <= 0) return; double cut = .1 + amount * .78;
        double Field(double x, double y, int s) { int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); double fx = x - ix, fy = y - iy; double H(int a, int b) => Hash(a * 57 + b, s); return (H(ix, iy) * (1 - fx) + H(ix + 1, iy) * fx) * (1 - fy) + (H(ix, iy + 1) * (1 - fx) + H(ix + 1, iy + 1) * fx) * fy; }
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            if (c.Get(x, y).A == 0) continue; Pt p = new Pt(x, y).Rotate(-deg); double n = Field(p.X / along + 40, p.Y / across + 40, seed) * .75 + Hash((int)Math.Floor(p.Y / 1.4) + 90, seed + (int)Math.Floor(p.X / 6)) * .25;
            if (n < cut) c.Erase(x, y); else if (n < cut + .05) c.Set(x, y, under);
        }
    }

    /// <summary>Drains a finished drawing to the grey-magenta of an echo and scratches it like an old film.</summary>
    static void Fade(PixelCanvas c, int i)
    {
        Rgba[] ramp = [Rgba.Hex("2B2429"), Rgba.Hex("5A4553"), Rgba.Hex("86677B"), Rgba.Hex("B093A6"), Rgba.Hex("D2C3CB")];
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            Rgba p = c.Get(x, y); if (p.A == 0) continue; if (Hash(x, 361 + i) < .06 || Hash(y / 2, 363 + i) < .09) { c.Erase(x, y); continue; }
            double l = Lum(p); c.Px[y * c.Width + x] = ramp[l < 30 ? 0 : l < 75 ? 1 : l < 128 ? 2 : l < 185 ? 3 : 4];
        }
    }

    /// <summary>Dust specks and short vertical scratches on whatever is already drawn.</summary>
    static void Grain(PixelCanvas c, int i, int seed)
    {
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (c.Get(x, y).A > 0 && (Hash(x * 7 + y * 131, seed + i) < .05 || Hash(x, seed + i) < .05 && Hash(y / 9, seed + x) < .4)) c.Set(x, y, Hash(x + y, seed) < .5 ? Moss : Bone);
    }

    static void Scrap(PixelCanvas c, Pt p, double deg, double r, Rgba col, int seed)
    {
        if (r < 1.3) { c.Rect((int)p.X, (int)p.Y, 1, 1, col); return; }
        var o = new List<Pt>(); for (int k = 0; k < 5; k++) { Pt z = new Pt(r * (.6 + Hash(seed * 5 + k, 371) * .85), 0).Rotate(k * 72); o.Add(p + new Pt(z.X, z.Y * .5).Rotate(deg)); }; var s = new PixelCanvas(c.Width, c.Height); s.Poly(o, col); if (r > 3) s.Line(o[0], o[1], col == Bone ? Straw : Bone); s.Outline(Soot); c.Blit(s, 0, 0);
    }

    /// <summary>A ragged feather: quill at p, bent, one vane broader, with notches where it is torn.</summary>
    static void Feather(PixelCanvas c, Pt p, double deg, double len, Rgba body, Rgba edge, int seed)
    {
        if (len < 5) return; double bend = (Hash(seed, 381) - .5) * len * .5; Pt At(double t, double n) => p + new Pt((t - .5) * len, n + Math.Sin(t * 3.14) * bend * .5).Rotate(deg); double w = Math.Max(1.8, len * .19); var s = new PixelCanvas(c.Width, c.Height);
        double cutA = .35 + Hash(seed, 382) * .2, cutB = .55 + Hash(seed, 383) * .2;
        s.Poly([At(.16, 0), At(.28, -w * .8), At(cutA, -w), At(cutA + .05, -w * .3), At(cutA + .12, -w * 1.05), At(.86, -w * .7), At(1, 0), At(.88, w * .6), At(cutB + .08, w * .85), At(cutB, w * .2), At(cutB - .08, w * .9), At(.28, w * .6)], body);
        s.Rim(0, -1, edge); s.Line(At(0, 0), At(.2, 0), edge); if (len > 11) s.Line(At(.2, 0), At(.8, 0), Rgba.Lerp(body, edge, .45)); s.Outline(Lum(body) < 60 ? Concrete : Soot); c.Blit(s, 0, 0);
    }

    static void Splinter(PixelCanvas c, Pt p, double deg, double len, double w, int seed)
    {
        Pt At(double x, double y) => p + new Pt(x, y).Rotate(deg); var s = new PixelCanvas(c.Width, c.Height); double h = len / 2;
        s.Poly([At(-h, -w * .2), At(-h * .5, -w * .5), At(h * .6, -w * .5), At(h, 0), At(h * .45, w * .2), At(h * .7, w * .5), At(-h * .4, w * .5), At(-h * .7, w * .1)], seed % 3 == 0 ? Straw : seed % 3 == 1 ? DarkRust : Rgba.Lerp(DarkRust, Straw, .45)); s.Rim(0, -1, seed % 3 == 0 ? Bone : Straw); s.Outline(Soot); c.Blit(s, 0, 0);
    }

    /// <summary>Lumps of concrete hopping up at the floor line and dropping again.</summary>
    static void Rubble(PixelCanvas c, double x, double fy, double half, int i, int n, int seed, int count)
    {
        for (int k = 0; k < count; k++)
        {
            double t = i / (n - 1.0), end = .6 + Hash(k, seed) * .35, q = count == 1 ? 0 : k * 2.0 / (count - 1) - 1; if (t > end) continue; double up = Math.Sin(Math.Min(1, t / end + .12) * 3.14) * (6 + Hash(k, seed + 1) * 16), r = (3 + Hash(k, seed + 2) * 3.5) * (1 - t * .3);
            Pt p = new(x + q * half * (.8 + t * .35), fy - up); var o = new List<Pt>(); for (int j = 0; j < 5; j++) o.Add(p + new Pt(r * (.55 + Hash(k * 7 + j, seed + 3) * .95), 0).Rotate(j * 72 + k * 31 + t * 160)); var s = new PixelCanvas(c.Width, c.Height); s.Poly(o, k % 3 == 0 ? Moss : Concrete); s.Rim(0, -1, Fog); s.Rim(-1, 0, k % 2 == 0 ? Fog : Straw); s.Outline(Soot); c.Blit(s, 0, 0);
        }
    }

    /// <summary>Random line through -1..1 with a corner at every whole x.</summary>
    static double Noise(double x, int seed) { int k = (int)Math.Floor(x); double f = x - k; return (Hash(k, seed) * (1 - f) + Hash(k + 1, seed) * f) * 2 - 1; }

    static double Lum(Rgba p) => p.R * .3 + p.G * .59 + p.B * .11;

    /// <summary>The emblem from Tools/UiForge/Icons.cs without the record behind it. size is the icon's full width.</summary>
    static void Vulture(PixelCanvas c, double cx, double cy, double size)
    {
        Rgba feather = Rgba.Hex("4A4454"), shade = Rgba.Lerp(Straw, Plum, .5); Pt P(double x, double y) => new(cx + (x - .48) * size, cy + (y - .5) * size);
        List<Pt> L(double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); return o; }
        void Curve(Rgba k, params double[] v) => c.Poly(PixelCanvas.Smooth(L(v)), k); void Shape(Rgba k, params double[] v) => c.Poly(L(v), k); void Bar(double x, double y, double x2, double y2, double r, Rgba k) => c.Limb(P(x, y), P(x2, y2), r * size, r * size, k);
        Curve(Straw, .2, .72, .36, .62, .64, .62, .8, .74, .78, .9, .22, .9); Bar(.3, .7, .3, .88, .015, shade); Bar(.5, .68, .5, .88, .015, shade); Bar(.68, .7, .68, .88, .015, shade);
        Curve(feather, .26, .32, .4, .16, .56, .2, .62, .38, .56, .62, .36, .66, .22, .52); Shape(feather, .3, .24, .16, .12, .32, .16, .3, .06, .46, .17);
        Shape(feather, .26, .4, .1, .52, .27, .56); Curve(Gold, .57, .28, .78, .34, .86, .52, .76, .46, .58, .44); Bar(.42, .33, .56, .36, .02, CorePalette.Ink); c.Ellipse(P(.49, .38), .035 * size, .03 * size, CorePalette.Danger with { G = 120 });
    }
}

public static partial class Mock
{
    /// <summary>The grunge set at game scale: over the dark arena shot and over plain mid-grey, with Funky for size.</summary>
    public static void Grunge(string root, string outDir, List<Effect> all)
    {
        PixelCanvas big = Load(Path.Combine(root, "Logs", "shots", "arena_mid.png")); var fx = all.ToDictionary(e => e.Name); const int floor = 296;
        PixelCanvas Dark() { var o = new PixelCanvas(640, 360); for (int y = 0; y < 360; y++) for (int x = 0; x < 640; x++) o.Px[y * 640 + x] = big.Get(x * 2, y * 2); return o; }
        PixelCanvas Grey() { var o = new PixelCanvas(640, 360); for (int y = 0; y < 360; y++) for (int x = 0; x < 640; x++) o.Px[y * 640 + x] = Rgba.Hex(y > floor ? "4A5150" : "7C8482"); return o; }
        void Put(PixelCanvas c, string name, int frame, double x, double y) { Effect e = fx[name]; PixelCanvas f = e.Frames[Math.Min(frame, e.Frames.Count - 1)]; c.Blit(f, (int)x - e.PivotX, (int)y - (f.Height - e.PivotY)); }
        void Funky(PixelCanvas c, string clip, int frame, int x)
        {
            PixelCanvas s = Load(Path.Combine(root, "Assets", "Art", "Characters", "funky", $"funky_{clip}.png")); int h = s.Height, w = h * 4 / 3; var o = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++) for (int q = 0; q < w; q++) o.Px[y * w + q] = s.Get(Math.Min(frame, s.Width / w - 1) * w + q, y); c.Blit(o, x - w / 2, floor - h + 8);
        }
        Action<PixelCanvas>[] scenes =
        [
            c => { Put(c, "mark_kurt_crowbain", 2, 40, floor - 78); Funky(c, "remix_rust_cut", 5, 80); Put(c, "slash_rust_cut", 1, 80, floor - 27); Put(c, "slash_rust_echo", 1, 200, floor - 27); Put(c, "hit_grunge", 1, 300, floor - 34); Funky(c, "remix_feedback", 4, 390); Put(c, "feedback_ring", 2, 390, floor - 34); Funky(c, "remix_feedback", 9, 540); Put(c, "feedback_ring_big", 2, 540, floor - 60); },
            c => { Funky(c, "remix_broken_chord", 5, 40); Put(c, "chord_slab", 2, 90, floor); Funky(c, "remix_meltdown", 3, 170); Put(c, "slash_meltdown_1", 1, 170, floor - 34); Funky(c, "remix_meltdown", 6, 280); Put(c, "slash_meltdown_2", 1, 280, floor - 34); Funky(c, "remix_meltdown", 9, 390); Put(c, "slash_meltdown_3", 1, 390, floor - 40); Funky(c, "shoulder_rush", 3, 600); Put(c, "rush_trail", 6, 600, floor); Put(c, "rush_armor", 1, 606, floor - 34); },
            c => { Funky(c, "remix_last_encore", 9, 90); Put(c, "encore_smash", 2, 120, floor); Put(c, "encore_echo", 3, 330, floor); Put(c, "absorb", 4, 450, floor - 44); Funky(c, "idle", 0, 520); Put(c, "relic_air", 2, 520, floor); Funky(c, "idle", 0, 590); Put(c, "relic_shell", 2, 590, floor - 34); },
            c => { Put(c, "feather_burst", 4, 70, floor - 50); Put(c, "beam_dust", 3, 220, 200); Put(c, "water_splash", 2, 380, floor); Put(c, "encore_smash", 5, 530, floor); Put(c, "beam_dust", 7, 420, 120); Put(c, "feather_burst", 9, 250, 90); }
        ];
        for (int i = 0; i < scenes.Length; i++) { var sheet = new PixelCanvas(640, 480); var a = Dark(); scenes[i](a); var b = Grey(); scenes[i](b); sheet.Blit(a, 0, -120); sheet.Rect(0, 240, 640, 240, CorePalette.Ink); var cut = new PixelCanvas(640, 240); for (int y = 0; y < 240; y++) for (int x = 0; x < 640; x++) cut.Px[y * 640 + x] = b.Get(x, y + 100); sheet.Blit(cut, 0, 240); sheet.Upscale(2).SavePng(Path.Combine(outDir, $"grunge{i}.png")); }
        foreach (var (name, x0, x1, y0, y1) in new[] { ("wreck_planks", 0, 704, 120, 560), ("wreck_glass", 0, 704, 120, 560), ("wreck_rust", 160, 880, 0, 416), ("wreck_wall", 160, 880, 0, 416) })
        {
            PixelCanvas f = fx[name].Frames[0]; int holes = 0; for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++) if (f.Get(x, y).A < 255) holes++;
            Console.WriteLine($"{name}: {holes} holes in the part that must cover the screen"); var o = new PixelCanvas(f.Width, f.Height); o.Fill(Rgba.Hex("7C8482")); o.Blit(f, 0, 0); o.SavePng(Path.Combine(outDir, name + ".png"));
        }
    }
}

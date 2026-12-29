using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Moves Funky remixed from Metal Goat. Three rules keep them apart from everything else on screen:
/// the cutting edge is cream and light steel (his attack, not the goat's), every outline is jagged (his own moves are smooth),
/// and they burn away with an ember rim instead of thinning into slivers. No magenta, no plum, no danger red.
/// Hit boxes are in RemixMoves.cs. A move's pivot is Funky's axis at the height of the hit, unless noted.
/// </summary>
public static partial class Metal
{
    static readonly Rgba Light = Rgba.Hex("C9D2E6"), Mid = Rgba.Hex("949BB0"), Iron = CorePalette.Iron, Rust = Rgba.Hex("A8481C"), Bone = Rgba.Hex("D9CDB8");
    static readonly Rgba[] Cold = [Cream, Cream, Light, Mid, Steel, Steel, Iron], Hot = [Cream, Lava, Lava, Ember, Ember, Rust, Iron];

    public static IEnumerable<Effect> All()
    {
        // Horn Rush, x 2..56 px, 35 high: two ridged horns, tips up, thrown forward with fire streaming off them.
        yield return Effect.Make("remix_horn_rush", 144, 96, 8, 24, (c, i, _) =>
        {
            double[] push = [-26, 0, 5, 9, 12, 14, 16, 18], burn = [0, 0, 0, .2, .42, .62, .78, .9]; double x = 58 + push[i];
            if (i < 6) for (int k = 0; k < 7; k++) // fire torn backwards, in flat hard tongues
            {
                double y = 32 + k * 6.2, len = (30 + Hash(k, 201) * 30) * (i == 0 ? .5 : 1 - i * .13);
                Tongue(c, new Pt(x + 6 + Hash(k, 202) * 12, y), 180 + (k - 3) * 3, len, 9 - i, k % 2 == 0 ? Ember : Rust);
                Tongue(c, new Pt(x + 6 + Hash(k, 202) * 12, y), 180 + (k - 3) * 3, len * .6, 5 - i * .6, Lava);
            }
            double s = i == 0 ? .7 : .93;
            Horn(c, new(x, 34), new(x + 24 * s, 42), new(x + 48 * s, 32), new(x + 50 * s, 8), 7 * s, 5, true);
            Horn(c, new(x - 4, 52), new(x + 30 * s, 72), new(x + 66 * s, 58), new(x + 64 * s, 26), 10 * s, 7, false);
            Burn(c, burn[i], 11);
            if (i is 1 or 2) { Glint(c, x + 60, 27, 15 - i * 4); if (i == 1) Glint(c, x + 46, 9, 8); }
            Embers(c, i, 8, x + 34, 48, 60, 40, 16, 203);
        }, pivotX: 52, pivotY: 44);

        // Iron Cleave, x 2..82 px, 35 high: dragged low from behind, a huge axe head leading a saw-toothed trail.
        yield return Effect.Make("remix_iron_cleave", 200, 112, 8, 22, (c, i, _) =>
        {
            double[] tail = [170, 172, 144, 114, 84, 60, 40, 20], head = [70, -14, -20, -24, -27, -29, -30, -31], th = [18, 38, 35, 28, 19, 12, 8, 5], burn = [0, 0, 0, .22, .45, .64, .8, .92];
            Jag(c, 86, 46, 82, 31, -4, tail[i], head[i], th[i], 15, 8);
            if (i > 0) Jag(c, 86, 46, 54, 15, -4, tail[i] - 8, head[i] + 30 + i * 6, th[i] * .22, 17, 3, Hot);
            AxeHead(c, new Pt(86, 46) + new Pt(70 * Math.Cos(head[i] * Math.PI / 180), 26 * Math.Sin(head[i] * Math.PI / 180)), i == 0 ? 60 : -16 - i * 2, i == 0 ? .7 : 1);
            Burn(c, burn[i], 23);
            if (i is 1 or 2) Glint(c, 168, 22, 17 - i * 5);
            Embers(c, i, 8, 116, 74, 100, 30, 18, 211);
        }, pivotX: 86, pivotY: 62);

        // The echo: the same swing left ringing in the air as feedback, three thin lines and the axe's outline.
        yield return Effect.Make("remix_iron_cleave_echo", 200, 112, 7, 22, (c, i, _) =>
        {
            double[] tail = [165, 160, 140, 118, 94, 70, 50], burn = [0, 0, 0, .18, .4, .62, .8];
            for (int k = 0; k < 3; k++) Wave(c, 86, 46, 80 - k * 13 + i * 1.5, 28 - k * 8 + i * .5, -4, tail[i] - k * 10, 4 + k * 6, 3 - k * .4 + i * .3, 15 + k * 3, i * .5 + k * .3, k == 0 ? 2.4 : 1.4, k == 0 ? Cream : k == 1 ? Light : Ember);
            var ghost = new PixelCanvas(200, 112); AxeHead(ghost, new(156 + i * 2, 38 - i), -18, 1);
            Edge(c, ghost, i % 2 == 0 ? Cream : Light); Burn(c, burn[i], 29);
        }, pivotX: 86, pivotY: 62);

        // Forge Hammer, x 3..61 px, 70 high: a faceted arc, as if beaten flat, with a hammer head at the end of it.
        yield return Effect.Make("remix_forge_hammer", 160, 160, 8, 22, (c, i, _) =>
        {
            double[] tail = [-190, -165, -120, -72, -34, -4, 18, 30], head = [-80, 12, 17, 20, 22, 23, 24, 25], th = [18, 32, 29, 22, 15, 10, 7, 5], burn = [0, 0, 0, .2, .42, .62, .8, .92];
            Jag(c, 66, 82, 66, 70, 0, tail[i], head[i], th[i], 30, 4, null, 12);
            if (i > 0) Jag(c, 66, 82, 44, 46, 0, tail[i], head[i] - 30 - i * 8, th[i] * .28, 30, 3, Hot, 12);
            Pt at = new Pt(66, 82) + new Pt(58, 0).Rotate(head[i]); Hammer(c, at, i == 0 ? 10 : head[i] + 74, i == 0 ? .8 : 1.1);
            Burn(c, burn[i], 37);
            if (i is 1 or 2) Glint(c, at.X + 6, at.Y + 18, 20 - i * 6);
            Embers(c, i, 8, 118, 108, 50, 50, 18, 221);
        }, pivotX: 66, pivotY: 72);

        // Forge shock, pivot on the floor, x -51..77 px: broken stage plates kicked up in a wave to both sides.
        yield return Effect.Make("remix_forge_shock", 192, 72, 9, 22, (c, i, t) =>
        {
            const double fx = 84, fy = 61;
            foreach (int m in new[] { -1, 1 })
            {
                Pt at = new(fx, fy); double reach = Math.Min(1, .45 + i * .3) * (m < 0 ? 66 : 92); // cracks
                for (int k = 1; k <= 7 && i < 8; k++)
                {
                    Pt to = new(fx + m * reach * k / 7, fy + (k % 2 == 0 ? 1 : 5) + Hash(k, 231) * 3);
                    c.Limb(at, to, i < 5 ? 1.6 : 1, i < 5 ? 1.2 : .8, i < 2 ? Cream : i < 4 ? Lava : i < 6 ? Ember : Rust); at = to;
                }
                for (int k = 3; k >= 0; k--) // slabs: each jumps as the wave reaches it, then sinks back through the floor
                {
                    double age = i - k * .8, up = age < 0 ? 0 : age < 1 ? .8 : age < 2.5 ? 1 : 1 - (age - 2.5) * .28; if (up <= 0) continue;
                    double x = fx + m * (15 + k * (m < 0 ? 14 : 19)), h = 40 - k * 6 + k % 2 * 5, w = 11 - k * 1.2, sink = (1 - up) * h, lean = m * (4 + k * 2.5); Rgba hot = age < 1.5 ? Lava : age < 3 ? Ember : Rust;
                    Pt P(double a, double b) => new(x + m * a * w + lean * b, fy + 2 - b * h + sink);
                    var slab = new PixelCanvas(c.Width, c.Height);
                    slab.Poly([P(-1, 0), P(-1.1, .5), P(-.5, .62), P(-.2, .9), P(.5, 1), P(.7, .55), P(1.1, .4), P(1, 0)], Steel);
                    slab.Poly([P(-1, 0), P(-1.1, .5), P(-.5, .62), P(-.2, .9), P(.1, .5), P(-.3, 0)], Mid); slab.Poly([P(.2, 0), P(.35, .45), P(.15, .6), P(.55, .75), P(.7, .55), P(.6, .3), P(1, .2), P(1, 0)], hot);
                    slab.Line(P(-1.1, .5), P(-.5, .62), Cream); slab.Line(P(-.5, .62), P(-.2, .9), Cream); slab.Line(P(-.2, .9), P(.5, 1), Cream); slab.Line(P(.5, 1), P(.7, .55), Cream); slab.Line(P(.7, .55), P(1.1, .4), Light);
                    slab.Outline(Iron); for (int y = (int)fy + 1; y < c.Height; y++) for (int q = 0; q < c.Width; q++) slab.Erase(q, y);
                    c.Blit(slab, 0, 0);
                }
            }
            if (i < 3) { Glint(c, fx, fy - 4, 26 - i * 8); }
            for (int k = 0; k < 24; k++) // sparks, thrown out and up
            {
                if (i == 0 || t > .5 + Hash(k, 232) * .5) continue; double side = k % 2 == 0 ? 1 : -1, v = Hash(k, 233);
                double x = fx + side * (10 + v * 78 * Out(t)), y = fy - (20 + Hash(k, 234) * 80) * t + 66 * t * t; Spike(c, new(x, y), side > 0 ? -50 + t * 110 : 230 - t * 110, 0, 8 - t * 6, 3, k % 3 == 0 ? Cream : k % 3 == 1 ? Lava : Ember);
            }
        }, pivotX: 84, pivotY: 11);

        // Steel Tempest, 0.14 to 0.70 s: a tilted saw wheel seen from the front, open in the middle so he stays visible.
        // It bites on frames 0, 4, 7 and 11, in step with the four hits, and the last bite is the biggest.
        yield return Effect.Make("remix_steel_tempest", 160, 128, 14, 22, (c, i, _) =>
        {
            const double cx = 80, cy = 64, tilt = -24; double spin = -70 + i * 47, grow = i switch { 0 => .86, 11 or 12 => 1.1, 4 or 7 => 1.05, _ => 1 }, rx = 58 * grow, ry = 36 * grow;
            bool bite = i is 0 or 4 or 7 or 11;
            for (int k = 0; k < 3; k++)
            {
                double a = spin + k * 120;
                Jag(c, cx, cy, rx, ry, tilt, a - 96, a, bite ? 27 : 22, 16, 8);
                Jag(c, cx, cy, rx * .62, ry * .62, tilt, a - 70, a - 18, 4, 20, 2, Hot);
                Pt tip = new Pt(cx, cy) + new Pt(rx * .93 * Math.Cos(a * Math.PI / 180), ry * .93 * Math.Sin(a * Math.PI / 180)).Rotate(tilt);
                if (i < 12) { Spike(c, tip, a + 80 + tilt, -6, bite ? 20 : 14, 9, Light); Spike(c, tip, a + 80 + tilt, -6, bite ? 16 : 10, 5, Cream); }
            }
            if (i >= 12) Burn(c, i == 12 ? .4 : .75, 41);
            for (int k = 0; k < 12; k++)
            {
                double a = spin * 1.1 + k * 30, r = 1.02 + Mod(Hash(k, 241) + i * .13, 1) * .3; Pt p = new Pt(cx, cy) + new Pt(58 * r * Math.Cos(a * Math.PI / 180), 36 * r * Math.Sin(a * Math.PI / 180)).Rotate(tilt);
                Diamond(c, p.X, p.Y, k % 3 == 0 ? 1 : 0, k % 2 == 0 ? Lava : Ember);
            }
        });

        // Strum, x 0..83 px, 35 high: three distorted sound waves shot out of the strings.
        yield return Effect.Make("remix_strum", 144, 96, 7, 22, (c, i, _) =>
        {
            double[] reach = [36, 92, 100, 108, 112, 114, 116], from = [0, 0, 6, 22, 44, 66, 86], w = [5, 5.5, 4.6, 3.6, 2.6, 1.8, 1.2];
            if (i < 5) for (int k = 0; k < 6; k++) // the six strings, still shaking
                c.Rect(20 + i * 7 + k % 2 * 5, 33 + k * 6 + (i + k) % 2, 78 - i * 13, 1, k % 2 == 0 ? Light : Mid);
            foreach (int k in new[] { -1, 1, 0 })
            {
                double step = k == 0 ? 13 : 11, amp = k == 0 ? 11 : 7, len = reach[i] * (k == 0 ? 1 : .84); var line = new List<Pt>();
                for (int j = 0; j * step <= len; j++)
                {
                    double d = j * step; if (d < from[i]) continue;
                    line.Add(new Pt(20, 48 + k * 5) + new Pt(d, j == 0 ? 0 : ((j + i) % 2 == 0 ? 1 : -1) * amp * Math.Min(1, .5 + d / 90) * (.8 + Hash(j + i, 251 + k) * .4)).Rotate(k * 15));
                }
                if (line.Count > 1) Bolt(c, line, w[i] * (k == 0 ? 1.2 : .8));
            }
            if (i < 3) Glint(c, 22, 48, 26 - i * 7);
        }, pivotX: 20, pivotY: 48);

        // Eruption, pivot on the floor, x 6..122 px, up to 96 high: three jets rippling away from him, the goat's skull in the middle one.
        yield return Effect.Make("remix_eruption", 160, 120, 13, 20, (c, i, _) =>
        {
            const double fy = 111; double[] rise = [.35, .85, 1, 1.03, 1, .96, .9, .8, .66, .5, .35, .2];
            foreach (int k in new[] { 0, 2, 1 })
            {
                int age = i - k; if (age < 0) continue; double x = new[] { 34, 82, 128 }[k], h = new[] { 78, 102, 82 }[k] * rise[Math.Min(age, 11)], w = new[] { 16, 22, 16 }[k] * (age == 0 ? .7 : 1 - Math.Max(0, age - 4) * .07);
                var jet = new PixelCanvas(160, 120); Jet(jet, x, fy, h, w, 261 + k, age, k == 1 && age is >= 2 and <= 6); Burn(jet, Math.Max(0, age - 5) * .13, 43 + k); c.Blit(jet, 0, 0);
                if (age < 2) Glint(c, x, fy - 6, 20 - age * 6);
            }
            for (int k = 0; k < 7; k++) if (i < 10) { double x = 12 + k * 19; if (x < 40 + i * 40) c.Poly([new(x - 9, fy + 2), new(x - 2, fy - 2), new(x + 9, fy + 1), new(x + 2, fy + 4)], i < 5 ? Lava : Rust); }
            Embers(c, i, 13, 82, 70, 130, 70, 26, 265); if (i is >= 3 and <= 7) Face(c, 82, 58);
        }, pivotX: 18, pivotY: 9).With(reducedStart: 2);

        // Iron Guard, pivot at the feet: plates slam shut around him, a glint runs round the ring, then they drop.
        yield return Effect.Make("iron_guard_up", 144, 152, 10, 20, (c, i, _) =>
        {
            double[] at = [1.42, 1.16, .97, 1.03, 1, 1, 1, 1, 1, 1]; var plates = new PixelCanvas(144, 152);
            for (int k = 0; k < 8; k++) Plate(plates, k * 45 + 22.5, at[i], i is 2 or 3);
            Burn(plates, i < 6 ? 0 : (i - 5) * .2, 47); c.Blit(plates, 0, 0);
            if (i < 2) for (int k = 0; k < 8; k++) { Pt d = new Pt(1, 0).Rotate(k * 45 + 22.5); Spike(c, GuardMid + new Pt(d.X * 34, d.Y * 40) * at[i], k * 45 + 22.5, 8, 16 - i * 6, 4, Lava); }
            if (i is >= 2 and <= 6) { double g = -200 + (i - 2) * 80; Pt p = On(g, 1.06); Glint(c, p.X, p.Y, 15 - (i - 2) * 2); }
            if (i is 2 or 3) for (int k = 0; k < 8; k++) { Pt p = On(k * 45, 1.05); Spike(c, p, k * 45, 0, 14 - (i - 2) * 6, 4, k % 2 == 0 ? Cream : Lava); }
        }, pivotX: 72, pivotY: 28).With(reducedStart: 4);

        // Clang: an eight-sided ring and sparks, thrown off the iron.
        yield return Effect.Make("iron_guard_hit", 128, 128, 7, 24, (c, i, t) =>
        {
            double r = 24 + Out(t) * 32; WaveRing(c, 64, 64, r, 6, 14, Math.Max(2, 9 - i * 1.3), i < 2 ? Cream : i < 4 ? Light : Steel, 0, i * .5); if (i is > 0 and < 5) WaveRing(c, 64, 64, r * .72, 4, 14, 2.5, i < 2 ? Lava : Ember, 0, i * .5 + .5);
            Burn(c, Math.Max(0, i - 2) * .2, 53);
            if (i < 3) Slash4(c, 64, 64, 34 - i * 9);
            for (int k = 0; k < 18; k++) { if (t > .5 + Hash(k, 271) * .5) continue; Spike(c, new Pt(64, 64 + t * t * 14), k * 20 + Hash(k, 272) * 14, 16 + Out(t) * (24 + Hash(k, 273) * 18), (24 - t * 19) * (.6 + Hash(k, 274) * .6), 4.5, k % 3 == 0 ? Cream : k % 3 == 1 ? Lava : Ember); }
        }).With(unscaled: true, reducedStart: 2);

        // Charged: a few embers climbing at his sides and a dull glow at his feet. Kept off his body.
        yield return Effect.Make("iron_guard_ready", 72, 88, 8, 10, (c, i, _) =>
        {
            for (int k = 0; k < 16; k++)
            {
                double life = Mod(i / 8.0 + Hash(k, 281), 1), side = k % 2 == 0 ? 1 : -1, x = 36 + side * (20 + Hash(k, 282) * 11 - life * 4) + Math.Round(Math.Sin(life * 6.28 + k)), y = 78 - life * (34 + Hash(k, 283) * 32);
                Rgba col = life < .3 ? Cream : life < .6 ? Lava : Ember; if (life > .92) continue;
                int z = life < .35 ? 2 : life < .7 ? 1 : 0; Diamond(c, x, y, Math.Min(1, z), col); if (z == 2) { c.Set((int)x, (int)y - 2, Lava); c.Set((int)x, (int)y - 3, Ember); }
            }
            foreach (int m in new[] { -1, 1 }) for (int k = 0; k < 4; k++) c.Rect(36 + m * (12 + k * 5) - 1, 80 + (k + i / 2) % 2, 3, 1, (k + i) % 4 == 0 ? Cream : (k + i) % 2 == 0 ? Lava : Ember);
        }, pivotY: 8).With(loop: false);

        // The boss's stamp: same skull as icon_metal. In big and white-hot, a beat to read it, then it burns.
        yield return Effect.Make("mark_metal_goat", 88, 88, 6, 12, (c, i, _) =>
        {
            double size = new[] { 58, 50, 46, 46, 46, 48 }[i]; var art = new PixelCanvas(88, 88); Goat(art, 44, 44, size);
            if (i == 0) art = art.Silhouette(Lava);
            else Burn(art, i < 4 ? 0 : (i - 3) * .36, 59, 7);
            art.Outline(i == 0 ? Cream : Ember, true); if (i is > 0 and < 4) art.Outline(i == 1 ? Lava : Ember); art.Outline(CorePalette.Ink);
            c.Blit(art, 0, 0); Embers(c, Math.Max(0, i - 3), 5, 44, 42, 45, 30, 14, 291);
        }).With(reducedStart: 1);

        // Contact star for goat moves: a crooked X of steel, where Funky's own star is an upright cross.
        yield return Effect.Make("hit_metal", 112, 112, 7, 24, (c, i, t) =>
        {
            Pt m = new(56, 56); double hollow = Math.Max(0, i - 1) * 7;
            for (int k = 0; k < 8; k++)
            {
                double a = k * 45 + 22 + (Hash(k, 301) - .5) * 18, l = (k % 2 == 0 ? 50 : 32) * (i == 0 ? .6 : 1) - hollow * .6, w = (k % 2 == 0 ? 15 : 11) * (1 - t * .8);
                Shard(c, m, a, hollow, l, w, i < 5 ? Ember : Rust); Shard(c, m, a, hollow, l * .84, w * .7, i < 4 ? Light : Steel); if (i < 4) Shard(c, m, a, hollow, l * .62, w * .45, Cream);
            }
            if (i < 2) { Octagon(c, 56, 56, 15 - i * 3, 99, Lava); Octagon(c, 56, 56, 11 - i * 3, 99, Cream); }
            for (int k = 0; k < 12; k++) { if (i < 1 || t > .55 + Hash(k, 302) * .5) continue; Pt p = m + new Pt(18 + Out(t) * (20 + Hash(k, 303) * 16), 0).Rotate(k * 30 + 9) + new Pt(0, t * t * 10); Chip(c, p, 3.4 - t * 2, k * 70 + t * 300, k % 3 == 0 ? Lava : k % 3 == 1 ? Light : Steel); }
        }).With(unscaled: true, reducedStart: 2);
    }

    // ---- shapes ----

    /// <summary>
    /// Smear with saw teeth on the cutting edge and torn flame on the inside. The blade is cold steel; its tail glows.
    /// Angles as in Draw.Smear. tooth is in degrees, bite in pixels; facets > 0 draws a polygon instead of an ellipse.
    /// </summary>
    static void Jag(PixelCanvas c, double cx, double cy, double rx, double ry, double tilt, double a0, double a1, double thick, double tooth, double bite, Rgba[] ramp = null, int facets = 0)
    {
        double span = Math.Abs(a1 - a0), dir = Math.Sign(a1 - a0);
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            Pt p = new Pt(x + .5 - cx, y + .5 - cy).Rotate(-tilt); double u = p.X / rx, v = p.Y / ry, r = Math.Sqrt(u * u + v * v); if (r < .05) continue;
            double ang = Math.Atan2(v, u) * 180 / Math.PI, back = Mod((a1 - ang) * dir, 360); if (back > span) continue; // degrees behind the head
            if (facets > 0) { double f = 360.0 / facets; r /= Math.Cos(Math.PI / facets) / Math.Cos((Mod(ang, f) - f / 2) * Math.PI / 180); }
            if (r > 1) continue;
            double t = 1 - back / span, saw = Mod(back, tooth) / tooth, body = thick * Math.Pow(t, .7) * Math.Min(1, (1 - t) * 8 + .25);
            double depth = (1 - r) * p.Length / r - bite * saw * Math.Min(1, body / 10), torn = body * (1 - .4 * Mod(back / tooth * .7 + .3, 1));
            if (depth < 0 || depth > torn) continue;
            Rgba[] cols = ramp ?? (t < .42 - saw * .16 ? Hot : Cold);
            c.Set(x, y, cols[Math.Min(cols.Length - 1, (int)(depth / Math.Max(3, body) * cols.Length))]);
        }
    }

    /// <summary>A thin zigzag line along an arc: amplifier feedback.</summary>
    static void Wave(PixelCanvas c, double cx, double cy, double rx, double ry, double tilt, double a0, double a1, double amp, double degrees, double phase, double thick, Rgba col)
    {
        int n = Math.Max(2, (int)(Math.Abs(a1 - a0) / degrees * 2)); Pt? last = null;
        for (int k = 0; k <= n; k++)
        {
            double a = (a0 + (a1 - a0) * k / n) * Math.PI / 180, o = (k % 2 == 0 ? 1 : -1) * amp * (.6 + .8 * Math.Abs(Math.Sin(k * .55 + phase * 2)));
            Pt p = new Pt(cx, cy) + new Pt((rx + o) * Math.Cos(a), (ry + o) * Math.Sin(a)).Rotate(tilt);
            if (last is Pt l) c.Limb(l, p, thick / 2, thick / 2, col); last = p;
        }
    }

    /// <summary>Ridged horn along a cubic curve, thick at a and pointed at d. The underside of the curve is the cutting edge.</summary>
    static void Horn(PixelCanvas c, Pt a, Pt b, Pt m, Pt d, double w, int ridges, bool far)
    {
        const int n = 60; var at = new Pt[n + 1]; var nor = new Pt[n + 1];
        for (int k = 0; k <= n; k++)
        {
            double t = (double)k / n, q = 1 - t; at[k] = a * (q * q * q) + b * (3 * q * q * t) + m * (3 * q * t * t) + d * (t * t * t);
            Pt g = (b - a) * (q * q) + (m - b) * (2 * q * t) + (d - m) * (t * t); nor[k] = new Pt(-g.Y, g.X) * (1 / Math.Max(.01, g.Length));
        }
        c.Shade(0, 0, c.Width, c.Height, (x, y) =>
        {
            Pt p = new(x + .5, y + .5); int best = -1; double near = 1e9;
            for (int k = 0; k <= n; k++) { double l = (p - at[k]).Length; if (l < near) { near = l; best = k; } }
            double t = (double)best / n, step = Mod(t * ridges, 1), half = w * Math.Pow(1 - t, .62) * (t < .8 ? .86 + .22 * step : 1); if (near > Math.Max(.7, half)) return Rgba.Clear;
            Pt off = p - at[best]; double side = (off.X * nor[best].X + off.Y * nor[best].Y) / Math.Max(1, half);
            if (t > .84) return Cream;
            if (side > .5) return far ? Light : Cream;
            if (step < .22 && t < .8) return Iron;
            if (t < .2) return side > 0 ? Lava : Ember;
            return side > .05 ? far ? Mid : Light : side > -.55 ? far ? Steel : Mid : t < .5 ? Ember : Steel;
        });
    }

    /// <summary>Single-bit battle axe head; the cutting edge faces along the given direction.</summary>
    static void AxeHead(PixelCanvas c, Pt p, double deg, double s)
    {
        List<Pt> At(params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(p + new Pt(v[i] * s, v[i + 1] * s).Rotate(deg)); return o; }
        c.Poly(At(-14, -5, -2, -7, 6, -25, 17, -29, 21, -18, 18, -13, 23, -6, 20, 0, 24, 7, 18, 13, 20, 20, 13, 30, 4, 24, -2, 7, -14, 5, -20, 0), Cream);
        c.Poly(At(-13, -4, -1, -6, 7, -22, 13, -24, 16, -12, 17, 0, 15, 14, 11, 25, 5, 21, -1, 6, -13, 4, -18, 0), Light);
        c.Poly(At(-12, -3, 0, -5, 7, -18, 10, -10, 11, 0, 10, 12, 7, 19, 0, 5, -12, 3), Steel);
        c.Poly(At(-8, -2, 1, -4, 5, -9, 5, 9, 1, 4, -8, 2), Iron); c.Poly(At(-6, -1.2, 3, -4, 3, 4, -6, 1.2), Ember);
    }

    /// <summary>War hammer: a banded iron block, white-hot on the striking side, with a spike behind.</summary>
    static void Hammer(PixelCanvas c, Pt p, double deg, double s)
    {
        List<Pt> At(params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(p + new Pt(v[i] * s, v[i + 1] * s).Rotate(deg)); return o; }
        c.Poly(At(-14, -6, -30, 0, -14, 6), Light); c.Poly(At(-15, -13, 12, -13, 12, 13, -15, 13), Light); c.Poly(At(-12, -10, 10, -10, 10, 13, -12, 13), Steel);
        c.Poly(At(-8, -13, -4, -13, -4, 13, -8, 13), Iron); c.Poly(At(3, -13, 7, -13, 7, 13, 3, 13), Iron); c.Poly(At(-3, -4, 2, -4, 2, 4, -3, 4), Ember);
        c.Poly(At(11, -16, 17, -16, 17, 16, 11, 16), Lava); c.Poly(At(14, -17, 20, -14, 20, 14, 14, 17), Cream);
    }

    /// <summary>Lightning made of straight segments: ember outside, steel, cream core.</summary>
    static void Bolt(PixelCanvas c, List<Pt> line, double w)
    {
        foreach (var (k, col) in new[] { (1.0, Ember), (.62, Lava), (.36, Cream) })
            for (int i = 1; i < line.Count; i++)
            {
                double a = (i - 1.0) / (line.Count - 1), b = (double)i / (line.Count - 1); double W(double t) => Math.Max(.5, w * k * (1 - Math.Pow(t, 3) * .9));
                c.Limb(line[i - 1], line[i], W(a), W(b), col);
            }
    }

    /// <summary>Stage fire made of leaping tongues. The rim is cream and the heart dark, the reverse of the goat's own fire.</summary>
    static void Jet(PixelCanvas c, double cx, double floor, double h, double w, int seed, int frame, bool goat)
    {
        var m = new PixelCanvas(c.Width, c.Height);
        void Lick(double x, double height, double r, double lean, double wave)
        {
            Pt last = new(x, floor); const int n = 10;
            for (int k = 1; k <= n; k++) { double t = (double)k / n; double R(double v) => r * (v < .25 ? .5 + v * 2 : Math.Pow(1 - v, .7) * 1.22); Pt p = new(x + lean * t * t + Math.Sin(t * 5 + wave) * r * .32 * t, floor - height * t); m.Limb(last, p, Math.Max(.4, R(t - .1)), Math.Max(.4, R(t)), Cream); last = p; }
        }
        for (int k = 0; k < 6; k++)
        {
            int beat = frame / 2 + k; double side = k == 0 ? 0 : k % 2 == 0 ? 1 : -1, off = k == 0 ? 0 : .26 + (k / 3) * .3; // side tongues jump to new heights every other frame
            Lick(cx + side * off * w, h * (k == 0 ? 1 : .42 + Hash(beat, seed) * .38), w * (k == 0 ? .62 : .4), side * w * (.3 + Hash(beat, seed + 9) * .5), seed + k * 2 - frame * .8);
        }
        if (goat) // two of the tongues curl over into horns and the middle swells into a brow
        {
            m.Poly([new(cx - 17, 47), new(cx + 17, 47), new(cx + 18, 58), new(cx + 10, 82), new(cx - 10, 82), new(cx - 18, 58)], Cream);
            foreach (int s in new[] { -1, 1 }) { Pt P(double a, double b) => new(cx + s * a, b); m.Limb(P(8, 50), P(23, 37), 8, 7, Cream); m.Limb(P(23, 37), P(36, 44), 7, 5.5, Cream); m.Limb(P(36, 44), P(37, 60), 5.5, 3, Cream); m.Limb(P(37, 60), P(30, 68), 3, .5, Cream); }
        }
        bool Heart(int x, int y) // dark tongues inside the flame, or the goat's long face
        {
            double dx = x + .5 - cx; if (goat && y < 90 && Math.Abs(dx) < 17 - Math.Max(0, y - 62) * .42) return true;
            int lane = (int)Math.Floor(dx / 9 + .5); double up = (floor - y) / (h * (.2 + Hash(lane + 40 + frame / 2 * 7, seed) * .34)); return up < 1 && Math.Abs(dx - lane * 9 - Math.Sin(up * 4 + frame) * 1.2) < 4.2 * Math.Pow(1 - up, .7);
        }
        int[] depth = new int[m.Px.Length]; // pixels in from the rim, by peeling
        for (int d = 1; d < 14; d++)
        {
            var solid = m.Px.Select((p, q) => p.A > 0 && depth[q] == 0).ToArray(); bool S(int x, int y) => m.Inside(x, y) && solid[y * m.Width + x];
            for (int y = 0; y < m.Height; y++) for (int x = 0; x < m.Width; x++) if (S(x, y) && !(S(x - 1, y) && S(x + 1, y) && S(x, y - 1) && (S(x, y + 1) || y >= floor))) depth[y * m.Width + x] = d;
        }
        for (int y = 0; y <= floor + 1; y++) for (int x = 0; x < m.Width; x++) if (m.Get(x, y).A > 0) { int d = depth[y * m.Width + x]; c.Set(x, y, d is 1 or 2 ? Cream : d is 3 or 4 ? Lava : d is > 4 and < 8 ? Ember : Heart(x, y) ? Rust : Ember); }
    }

    /// <summary>Eyes and nose of the goat, as dark holes in the middle jet.</summary>
    static void Face(PixelCanvas c, double x, double y)
    {
        foreach (int m in new[] { -1, 1 }) { c.Poly([new(x + m * 14, y - 4), new(x + m * 3, y + 3), new(x + m * 5, y + 8), new(x + m * 12, y + 5)], Iron); c.Rect((int)(x + m * 8) - 1, (int)y + 3, 2, 1, Cream); }
        c.Poly([new(x - 4, y + 16), new(x + 4, y + 16), new(x, y + 22)], Iron);
    }

    /// <summary>The emblem from Tools/UiForge/Icons.cs, without the record behind it. size is the icon's full width.</summary>
    static void Goat(PixelCanvas c, double cx, double cy, double size)
    {
        Pt P(double x, double y) => new(cx + (x - .5) * size, cy + (y - .5) * size); void Bar(double x, double y, double x2, double y2, double a, double b, Rgba k) => c.Limb(P(x, y), P(x2, y2), a * size, b * size, k);
        void Shape(Rgba k, params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); c.Poly(o, k); }
        foreach (int m in new[] { -1, 1 })
        {
            double X(double d) => .5 + m * d;
            foreach (var (grow, k) in new[] { (0.0, Steel), (-.03, Light) }) { double up = grow * .6; Bar(X(.1), .3 + up, X(.27), .2 + up, .075 + grow, .07 + grow, k); Bar(X(.27), .2 + up, X(.4), .33 + up, .07 + grow, .055 + grow, k); Bar(X(.4), .33 + up, X(.36), .52 + up, .055 + grow, .025 + grow * .7, k); }
            Bar(X(.2), .16, X(.22), .3, .014, .014, Iron); Bar(X(.31), .16, X(.28), .3, .014, .014, Iron); Bar(X(.44), .27, X(.34), .33, .014, .014, Iron); Bar(X(.43), .41, X(.34), .42, .014, .014, Iron);
        }
        Shape(Iron, .32, .28, .68, .28, .73, .44, .61, .7, .59, .8, .41, .8, .39, .7, .27, .44);
        Shape(Cream, .34, .3, .66, .3, .7, .44, .59, .68, .57, .78, .43, .78, .41, .68, .3, .44); Shape(Bone, .5, .3, .66, .3, .7, .44, .59, .68, .57, .78, .5, .78);
        Shape(Iron, .33, .41, .47, .48, .44, .56, .35, .52); Shape(Iron, .67, .41, .53, .48, .56, .56, .65, .52); Shape(Ember, .36, .45, .45, .49, .43, .53, .37, .5); Shape(Ember, .64, .45, .55, .49, .57, .53, .63, .5);
        Shape(Iron, .45, .65, .55, .65, .5, .74); Shape(Ember, .42, .8, .58, .8, .5, .97);
    }

    static readonly Pt GuardMid = new(72, 78);
    static Pt On(double deg, double s) => GuardMid + new Pt(Math.Cos(deg * Math.PI / 180) * 32, Math.Sin(deg * Math.PI / 180) * 38) * s;

    static void Plate(PixelCanvas c, double deg, double s, bool flash)
    {
        Pt a = On(deg - 21, s), b = On(deg + 21, s), o = GuardMid, A = o + (a - o) * 1.28, B = o + (b - o) * 1.28, tip = o + (On(deg, s) - o) * 1.42;
        c.Poly([a, A, tip, B, b], flash ? Light : Steel); c.Poly([o + (a - o) * 1.18, A, tip, o + (tip - o) * .9], flash ? Cream : Mid); Pt i1 = o + (a - o) * 1.08, i2 = o + (b - o) * 1.08; c.Poly([a, i1, i2, b], Iron);
        c.Line(A, tip, Cream); c.Line(tip, B, Cream); c.Line(A + (o - A) * .02, tip + (o - tip) * .02, Light); c.Line(a, A, Iron); c.Line(b, B, Iron);
        Pt rivet = o + (On(deg, s) - o) * 1.2; Diamond(c, rivet.X, rivet.Y, 1, flash ? Cream : Ember);
    }

    static void Octagon(PixelCanvas c, double cx, double cy, double r, double thick, Rgba col) => c.Shade(0, 0, c.Width, c.Height, (x, y) =>
    {
        double dx = Math.Abs(x + .5 - cx), dy = Math.Abs(y + .5 - cy), d = Math.Max(Math.Max(dx, dy), (dx + dy) * .7071); return d <= r && d > r - thick ? col : Rgba.Clear;
    });

    /// <summary>Lopsided spike with a hard shoulder, like a splinter of plate.</summary>
    static void Shard(PixelCanvas c, Pt from, double deg, double start, double len, double w, Rgba col)
    {
        if (len <= start + 2) return; Pt d = new Pt(1, 0).Rotate(deg), n = new Pt(0, 1).Rotate(deg);
        c.Poly([from + d * start, from + d * (start + (len - start) * .35) - n * (w * .6), from + d * len, from + d * (start + (len - start) * .55) + n * (w * .25), from + d * (start + (len - start) * .3) + n * (w * .55)], col);
    }

    static void Tongue(PixelCanvas c, Pt p, double deg, double len, double w, Rgba col) { if (w > .8) Shard(c, p, deg, 0, len, w, col); }
    static void Chip(PixelCanvas c, Pt p, double r, double spin, Rgba col) => c.Poly([p + new Pt(r, 0).Rotate(spin), p + new Pt(r, 0).Rotate(spin + 110), p + new Pt(r * .8, 0).Rotate(spin + 230)], col);
    static void Slash4(PixelCanvas c, double x, double y, double r) { for (int k = 0; k < 4; k++) { Shard(c, new(x, y), k * 90 + 38, 0, r, r * .36, Light); Shard(c, new(x, y), k * 90 + 38, 0, r * .75, r * .22, Cream); } }

    /// <summary>Diagonal glint. Funky's own stars stand upright.</summary>
    static void Glint(PixelCanvas c, double x, double y, double r)
    {
        foreach (var (l, w, col) in new[] { (r, r * .36, Lava), (r * .74, r * .24, Cream) }) for (int k = 0; k < 4; k++) Spike(c, new(x, y), k * 90 + 45 - 12, 0, l * (k % 2 == 0 ? .6 : 1), w, col);
    }

    /// <summary>One pixel outline of another drawing.</summary>
    static void Edge(PixelCanvas c, PixelCanvas shape, Rgba col)
    {
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
            if (shape.Get(x, y).A > 0 && (shape.Get(x - 1, y).A == 0 || shape.Get(x + 1, y).A == 0 || shape.Get(x, y - 1).A == 0 || shape.Get(x, y + 1).A == 0)) c.Set(x, y, col);
    }

    /// <summary>Burns holes that spread, with a glowing rim. amount runs 0..1.</summary>
    static void Burn(PixelCanvas c, double amount, int seed, double cell = 9)
    {
        if (amount <= 0) return; double cut = .12 + amount * .76;
        double Noise(double x, double y, int s)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); double fx = x - ix, fy = y - iy; double H(int a, int b) => Hash(a * 57 + b, s);
            return (H(ix, iy) * (1 - fx) + H(ix + 1, iy) * fx) * (1 - fy) + (H(ix, iy + 1) * (1 - fx) + H(ix + 1, iy + 1) * fx) * fy;
        }
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            if (c.Get(x, y).A == 0) continue; double n = Noise(x / cell, y / cell, seed) * .7 + Noise(x / cell * 2.3, y / cell * 2.3, seed + 5) * .3;
            if (n < cut) c.Erase(x, y); else if (n < cut + .035) c.Set(x, y, Lava); else if (n < cut + .09) c.Set(x, y, Ember);
        }
    }

    static void Embers(PixelCanvas c, int i, int n, double x, double y, double spread, double rise, int count, int seed)
    {
        double t = (double)i / n; if (i == 0) return;
        for (int k = 0; k < count; k++)
        {
            if (t > .5 + Hash(k, seed + 4) * .5) continue; int s = t < .35 ? 3 : t < .7 ? 2 : 1;
            Pt p = new(x + (Hash(k, seed + 1) - .5) * spread * (1 + t * .5), y - Hash(k, seed + 2) * rise * t * 1.8 + (Hash(k, seed + 3) - .5) * 24 + t * t * 14);
            Diamond(c, p.X, p.Y, s - 1, k % 3 == 0 ? Cream : k % 3 == 1 ? Lava : Ember);
        }
    }
}

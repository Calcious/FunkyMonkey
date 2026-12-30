using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Funky's moves after Mainstream Mantis (Docs/Production/22-mainstream-mantis.md): five remixes and Stand Still.
/// Shapes: hairlines that are simply there, claws in threes, torn contracts, gold leaf. White core, then gold, then his magenta; green only on real leaves. No red.
/// </summary>
public static class MantisMoves
{
    static readonly Rgba White = Rgba.Hex("FFFFFF"), Pale = Rgba.Hex("FFF6CC"), Lit = Rgba.Hex("FFD45E"), Brass = Rgba.Hex("D9981F"), Dull = Rgba.Hex("8A5212"), Leaf0 = Rgba.Hex("2F7A3A"), Leaf1 = Rgba.Hex("6CC24A"), Leaf2 = Rgba.Hex("B4F07A"), Paper = Rgba.Hex("FFF8E7"), Shade = Rgba.Hex("D8CCB0"), Ink = CorePalette.Ink;
    static readonly Rgba[] Edge = [White, White, Pale, Lit, Lit, Magenta, Plum], Thin = [White, Pale, Lit, Magenta];

    public static IEnumerable<Effect> All()
    {
        // ---- Sign Here. The line is there at once, 128 px long, and closes from behind. Middle of the hit.
        yield return Effect.Make("sign_line", 160, 56, 7, 28, (c, i, _) =>
        {
            Pt m = new(76, 28); double from = new[] { 0, 0, 30, 62, 92, 108, 118 }[i], w = new[] { 5, 13, 9, 6, 4, 2.4, 1.4 }[i]; Pt mid = new(12 + (from + 128) / 2, 28); double half = (128 - from) / 2;
            Slashes.Lens(c, mid, 0, half + 4, w, i < 5 ? Magenta : Plum); Slashes.Lens(c, mid, 0, half, w * .62, Lit); if (i < 5) Slashes.Lens(c, mid, 0, half - 3, w * .34, White);
            foreach (int s in new[] { -1, 1 }) if (i is > 0 and < 5) c.Rect((int)(20 + from + s * 6), 28 + s * (7 + i * 2), (int)Math.Max(4, 84 - from * .8), 1, s < 0 ? Lit : Magenta);
            if (i < 4) Slashes.Star(c, 140, 28, new[] { 9, 19, 13, 7 }[i], White, Lit);
        }).With(reducedStart: 1);
        // The signature, written across whoever was hit; the point runs ahead, then a line under it, then it flakes off. Middle of the hit.
        yield return Effect.Make("sign_name", 96, 60, 13, 24, (c, i, _) =>
        {
            var pen = Curve([new(8, 34), new(16, 10), new(25, 32), new(14, 40), new(30, 18), new(37, 35), new(28, 42), new(44, 20), new(47, 35), new(55, 22), new(59, 35), new(67, 25), new(72, 34), new(88, 22)], 8); var line = Curve([new(12, 50), new(48, 45), new(84, 49), new(58, 54)], 8);
            int n = (int)Math.Min(pen.Count, (i + 1) * pen.Count / 4.0), u = (int)Math.Clamp((i - 3) * line.Count / 2.0, 0, line.Count); double gone = i < 8 ? 0 : (i - 7) * .19;
            void Run(List<Pt> p, int to, bool thick) { for (int k = 0; k + 1 < to; k++) { if (Hash(k, 71) < gone) continue; double w = thick ? 1.1 + .7 * Math.Sin(k * .5) : 1.2, drop = gone * gone * 14 * Hash(k, 5); Pt a = p[k] + new Pt(0, drop), b = p[k + 1] + new Pt(0, drop); c.Limb(a + new Pt(1, 2), b + new Pt(1, 2), w, w, thick ? Magenta : Plum); c.Limb(a, b, w, w, i > 9 ? Magenta : k > to - 6 && i < 5 ? White : thick ? Lit : Magenta); } }
            Run(pen, n, true); if (u > 1) Run(line, u, false); if (i < 4) Slashes.Star(c, pen[n - 1].X, pen[n - 1].Y, 8, White, Lit); if (i is 6 or 7) Slashes.Star(c, 84, 49, 9 - (i - 6) * 4, White, Lit);
        }).With(reducedStart: 4);

        // ---- Fine Print. Three hairlines, one per cut, each at its own angle; 116 px. Middle of the hit.
        for (int v = 0; v < 3; v++)
        {
            int n = v; double tilt = new[] { -34.0, 38, -7 }[v];
            yield return Effect.Make("print_cut_" + (n + 1), 136, 104, 8, 28, (c, i, _) =>
            {
                Pt m = new(68, 52); double[] w = [3, 10, 7, 4.6, 3, 2, 1.4, 1]; double half = i == 0 ? 44 : 60;
                foreach (int s in new[] { -1, 1 }) if (i > 0) Slashes.Lens(c, m + new Pt(s * i * 2, s * (4 + i * 2.4)).Rotate(tilt), tilt, half * (.8 - i * .08), 1.6, s < 0 ? Lit : Magenta);
                double cut = i < 4 ? 0 : (i - 3) * 12; Pt d = new Pt(1, 0).Rotate(tilt); // it closes toward its end
                Pt q = m + d * (cut * .5); Slashes.Lens(c, q, tilt, half - cut * .5, w[i], i < 6 ? Magenta : Plum); Slashes.Lens(c, q, tilt, half * .94 - cut * .5, w[i] * .62, Lit); if (i < 6) Slashes.Lens(c, q, tilt, half * .86 - cut * .5, w[i] * .34, White);
                if (i is 1 or 2) { Pt e = m + d * 54; Slashes.Star(c, e.X, e.Y, 12 - i * 3, White, Lit); }
            }).With(reducedStart: 1);
        }
        // The contract itself: whole for one frame, then in the pieces that the three cuts make. Middle of the hit.
        yield return Effect.Make("print_paper", 120, 112, 12, 22, (c, i, t) =>
        {
            var page = new PixelCanvas(120, 112); if (i > 0) { page.Rect(38, 24, 44, 58, Paper); page.Rect(78, 24, 4, 58, Shade); page.Rect(38, 79, 44, 3, Shade); page.Rect(46, 30, 28, 3, Brass); for (int k = 0; k < 8; k++) for (int x = 0; x < 32 - k % 3 * 6; x++) if ((x * 5 + k * 3) % 9 > 1) page.Set(43 + x, 38 + k * 4, Dull); page.Rect(44, 74, 18, 1, Ink); page.Ellipse(new(71, 72), 5, 5, Magenta); page.Ellipse(new(71, 72), 3, 3, Lit); }
            else { page.Rect(38, 24, 44, 58, White); }
            if (i < 2) { page.Outline(i == 0 ? Lit : Ink); c.Blit(page, 0, 0); return; }
            Pt m = new(60, 53); var parts = new Dictionary<int, PixelCanvas>(); var sum = new Dictionary<int, (Pt P, int N)>();
            for (int y = 24; y < 82; y++) for (int x = 38; x < 82; x++) { int id = 0; double[] a = [-34, 38, -7]; for (int k = 0; k < 3; k++) { Pt r = (new Pt(x, y) - m).Rotate(-a[k]); if (r.Y > (k == 2 ? 6 : 0)) id |= 1 << k; } if (!parts.TryGetValue(id, out var pc)) { parts[id] = pc = new PixelCanvas(120, 112); sum[id] = (new(0, 0), 0); } pc.Set(x, y, page.Get(x, y)); sum[id] = (sum[id].P + new Pt(x, y), sum[id].N + 1); }
            double g = (i - 1) / 11.0; foreach (var (id, pc) in parts)
            {
                Pt mid = sum[id].P * (1.0 / sum[id].N), dir = mid - m; dir *= 1 / Math.Max(1, dir.Length); Pt to = mid + dir * (Out(g) * 19) + new Pt(Math.Sin(g * 9 + id) * 4, g * g * 14); double turn = (id % 2 == 0 ? 1 : -1) * g * 150, flat = Math.Abs(Math.Cos(g * 5 + id * .7)) * .7 + .3; if (g > .62 + Hash(id, 3) * .36) continue; var o = new PixelCanvas(120, 112);
                for (int y = 0; y < 112; y++) for (int x = 0; x < 120; x++) { Pt r = (new Pt(x + .5, y + .5) - to).Rotate(-turn); r = r with { Y = r.Y / flat } + mid; Rgba k = pc.Get((int)r.X, (int)r.Y); if (k.A > 0) o.Set(x, y, k); } o.Outline(i < 4 ? Lit : Ink); c.Blit(o, 0, 0);
            }
        }).With(reducedStart: 2);

        // ---- Leaf Sway. The cut from below, 150 px high; gold leaf torn along with it. Pivot between his feet.
        yield return Effect.Make("leaf_cut", 144, 176, 10, 24, (c, i, t) =>
        {
            double[] tail = [70, 72, 40, 4, -28, -52, -66, -74, -78, -80], head = [10, -78, -86, -90, -92, -94, -95, -95, -96, -96], th = [10, 30, 27, 21, 14, 9, 6, 4, 3, 2], er = [0, 0, .05, .2, .38, .55, .7, .8, .88, .94];
            Smear(c, 44, 92, 74, 80, 0, tail[i] + 4, head[i] + 14, th[i] * .5, [Magenta, Plum], Math.Min(.95, er[i] + .15), 9); Smear(c, 40, 92, 80, 84, 0, tail[i], head[i], th[i], Edge, er[i], 4); if (i is 1 or 2) Slashes.Star(c, 54, 12, 13 - i * 3, White, Lit);
            Leaves(c, new(74, 96), 62, 70, i, 10, 26, 3, -26);
        }, pivotX: 44, pivotY: 160).With(reducedStart: 1);
        // A slow fall of leaves while he sways, loop. Pivot between his feet.
        yield return Effect.Make("leaf_fall", 112, 120, 12, 14, (c, i, _) =>
        {
            for (int k = 0; k < 9; k++) { double t = Mod(i / 12.0 + k * .37, 1), x = 12 + Hash(k, 2) * 88 + Math.Sin(t * 6.283 + k) * 8, y = 4 + t * 108; if (t is < .05 or > .94) continue; Leaf(c, new(x, y), Math.Sin(t * 6.283 + k) * 50 + 20, 4 + k % 3, k % 2, t > .8); }
        }, pivotY: 116).With(loop: true);

        // ---- Swarm. One small cut of many: three claws, 70 px. Turn and mirror it freely. Middle of the hit.
        yield return Effect.Make("swarm_cut", 88, 88, 6, 30, (c, i, _) =>
        {
            for (int k = -1; k < 2; k++) { double s = i * 1.5; Pt m = new Pt(44, 44) + new Pt(-k * 5 + s, k * (9 + i)).Rotate(-28); double l = (k == 0 ? 36 : 29) - i * 3.4, w = new[] { 4, 8, 6, 4, 2.6, 1.5 }[i]; Slashes.Lens(c, m, -28, l, w, i < 5 ? Magenta : Plum); Slashes.Lens(c, m, -28, l * .9, w * .6, Lit); if (i < 4) Slashes.Lens(c, m, -28, l * .8, w * .32, White); }
            if (i == 1) Slashes.Star(c, 72, 28, 12, White, Lit);
        }).With(reducedStart: 1);
        // The last one: both claws close, four wings of light open once more. Middle of the hit.
        yield return Effect.Make("swarm_end", 224, 160, 12, 24, (c, i, t) =>
        {
            Pt m = new(112, 84); double open = Out(Math.Min(1, (i + 1) / 4.0)), gone = i < 5 ? 0 : (i - 4) * .13;
            foreach (int s in new[] { -1, 1 }) foreach (var (deg, len, wid) in new[] { (-32.0, 96.0, 21.0), (16, 74, 16) }) Wing(c, m, s < 0 ? 180 - deg : deg, len * open, wid * open, gone, i);
            foreach (int s in new[] { -1, 1 }) for (int k = -1; k < 2; k++) { double w = new[] { 5, 15, 12, 8, 5, 3, 1.6, 0, 0, 0, 0, 0 }[i]; if (w == 0) break; Pt q = m + new Pt(0, k * 14).Rotate(s * 38); double l = (k == 0 ? 68 : 52) - i * 2; Slashes.Lens(c, q, s * 38, l, w * (k == 0 ? 1 : .7), Magenta); Slashes.Lens(c, q, s * 38, l * .92, w * (k == 0 ? .62 : .45), Lit); if (i < 6) Slashes.Lens(c, q, s * 38, l * .84, w * (k == 0 ? .36 : .24), White); }
            if (i < 4) Slashes.Star(c, m.X, m.Y, 44 - i * 11, White, Lit); Leaves(c, m, 96, 58, i, 12, 26, 14, 20);
        }).With(reducedStart: 2);

        // ---- Final Cut. The light that warns: glasses, blade, tail. Middle of the light.
        yield return Effect.Make("final_glint", 56, 56, 6, 24, (c, i, _) => { double r = new[] { 8, 26, 20, 13, 8, 4 }[i]; Slashes.Star(c, 28, 28, r, White, i < 3 ? Lit : Magenta); if (i is 1 or 2) Ring(c, 28, 28, 11 + i * 5, 11 + i * 5, 1.2, Lit, .3, 8, .2); }).With(reducedStart: 1);
        // Three long cuts, 190 px: level, rising, falling. Middle of the hit.
        for (int v = 0; v < 3; v++)
        {
            int n = v; yield return Effect.Make("final_cut_" + (n + 1), 224, 144, 9, 26, (c, i, _) =>
            {
                double[] th = [12, 34, 30, 22, 15, 10, 6, 4, 2.4], er = [0, 0, .08, .24, .42, .58, .72, .84, .93];
                if (n == 0) { th = [6, 22, 19, 14, 10, 7, 4.6, 3, 2]; double from = new[] { 0, 0, 24, 60, 96, 128, 152, 168, 178 }[i]; Pt mid = new(14 + (from + 196) / 2, 72); double h = (196 - from) / 2; Slashes.Lens(c, mid, -3, h, th[i], i < 7 ? Magenta : Plum); Slashes.Lens(c, mid, -3, h * .95, th[i] * .66, Lit); if (i < 7) Slashes.Lens(c, mid, -3, h * .9, th[i] * .38, White); foreach (int s in new[] { -1, 1 }) if (i > 0) Slashes.Lens(c, mid + new Pt(-10, s * (12 + i * 5)), -3, h * .7, 2, s < 0 ? Lit : Magenta); if (i is 1 or 2) Slashes.Star(c, 200, 66, 24 - i * 7, White, Lit); return; }
                double[] a = [60, 66, 30, -4, -30, -48, -58, -64, -68], b = [0, -74, -82, -86, -88, -90, -91, -92, -92]; var f = new PixelCanvas(224, 144); Smear(f, 58, 84, 104, 64, -14, a[i] + 3, b[i] + 16, th[i] * .5, [Magenta, Plum], Math.Min(.95, er[i] + .12), 8); Smear(f, 52, 84, 116, 72, -14, a[i], b[i], th[i], Edge, er[i], 6);
                if (i is 1 or 2) { double r = b[i] * Math.PI / 180; Pt q = new Pt(52, 84) + new Pt(Math.Cos(r) * 110, Math.Sin(r) * 66).Rotate(-14); Slashes.Star(f, q.X, q.Y, 20 - i * 5, White, Lit); }
                for (int y = 0; y < 144; y++) for (int x = 0; x < 224; x++) c.Set(x, n == 1 ? y : 143 - y, f.Get(x, y));
            }).With(reducedStart: 1);
        }
        // A beat later: his gold record, cut in six, and nobody looks round. Middle of the hit.
        yield return Effect.Make("final_break", 224, 192, 15, 22, (c, i, t) =>
        {
            Pt m = new(112, 92); double R = 46; if (i < 2) { Slashes.Star(c, m.X, m.Y, i == 0 ? 60 : 92, White, Lit); Ring(c, m.X, m.Y, 50 + i * 16, 50 + i * 16, 5 - i * 2, White); }
            if (i > 0) Ring(c, m.X, m.Y, 48 + Out(t) * 56, 40 + Out(t) * 44, Math.Max(1.2, 6 - i), i < 6 ? Lit : Magenta, i < 4 ? 0 : (i - 3) * .09, 18, .2);
            double g = i < 2 ? 0 : (i - 1) / 14.0; for (int k = 0; k < 6; k++)
            {
                double a0 = new[] { -3.0, 38, 95, 177, 218, 275 }[k], a1 = new[] { 38.0, 95, 177, 218, 275, 357 }[k], am = (a0 + a1) / 2; if (g > .7 + Hash(k, 6) * .3) continue; Pt mid = m + new Pt(24, 0).Rotate(am), to = mid + new Pt(Out(g) * 36 + 1, 0).Rotate(am) + new Pt(0, g * g * 20); double turn = (k % 2 == 0 ? 1 : -1) * g * 170; var o = new PixelCanvas(224, 192);
                for (int y = 0; y < 192; y++) for (int x = 0; x < 224; x++) { Pt r = (new Pt(x + .5, y + .5) - to).Rotate(-turn) + mid - m; double d = r.Length / R, a = Mod(Math.Atan2(r.Y, r.X) * 180 / Math.PI - a0, 360); if (d > 1 || a > a1 - a0) continue; bool sh = Math.Abs(r.X + r.Y) < .3 * r.Length; o.Set(x, y, i < 2 ? White : d < .08 ? Ink : d < .34 ? Magenta : sh ? Pale : (int)(d * 15) % 2 == 0 ? Brass : r.X + r.Y < 0 ? Lit : Dull); }
                o.Outline(i < 3 ? White : Ink); c.Blit(o, 0, 0);
            }
            Leaves(c, m, 100, 72, i, 15, 34, 51, 30);
        }).With(unscaled: true, reducedStart: 2);

        // ---- Stand Still. What the blow meets instead of him: a leaf as tall as he is, cut in two. Pivot between his feet.
        yield return Effect.Make("still_leaf", 112, 112, 13, 20, (c, i, t) =>
        {
            Pt m = new(56, 62); for (int h = -1; h < 2; h += 2)
            {
                double g = Math.Max(0, (i - 1) / 12.0); if (i > 1 && t > .8 + h * .08) continue; Pt to = m + new Pt(h * (g * 26 + Math.Sin(g * 8) * 5), -h * g * 8 + g * g * 34); double turn = -24 + (i < 2 ? 0 : h * g * 95); var o = new PixelCanvas(112, 112);
                for (int y = 0; y < 112; y++) for (int x = 0; x < 112; x++)
                {
                    Pt r = (new Pt(x + .5, y + .5) - to).Rotate(-turn); double q = r.Y / 34; if (Math.Abs(q) > 1) { if (r.Y > 0 && r.Y < 44 && Math.Abs(r.X) < 1.4 && h > 0) o.Set(x, y, Leaf0); continue; }
                    double w = 19 * Math.Pow(1 - q * q, .8) * (1 + q * .18); if (Math.Abs(r.X) > w || (r.X * .8 + r.Y) * h < 0) continue; double vein = Mod(r.Y - Math.Abs(r.X) * .8, 9);
                    o.Set(x, y, i == 0 ? White : Math.Abs(r.X) < 1.1 ? Leaf2 : vein < 1.1 ? Leaf0 : r.X < 0 ? (Math.Abs(r.X) > w - 3 ? Leaf2 : Leaf1) : Math.Abs(r.X) > w - 4 ? Leaf0 : Leaf1);
                    if (i > 0 && Math.Abs(r.X * .8 + r.Y) < 2.2) o.Set(x, y, i < 6 ? White : Lit);
                }
                o.Outline(i == 0 ? Lit : Ink); c.Blit(o, 0, 0);
            }
            if (i is 1 or 2) { Slashes.Lens(c, m, -63 + 24, 52, 7 - i * 2, Lit); Slashes.Lens(c, m, -63 + 24, 48, 3, White); } Leaves(c, m, 46, 40, i, 13, 12, 77, 24);
        }, pivotY: 108).With(reducedStart: 1);
        // He is gone / he is there: leaves drawn in or thrown out. Middle of his body.
        yield return Effect.Make("still_go", 96, 96, 8, 26, (c, i, t) => Whirl(c, i, 1 - t));
        yield return Effect.Make("still_come", 96, 96, 8, 26, (c, i, t) => { Whirl(c, i, .15 + t * .9); if (i < 3) Slashes.Star(c, 48, 48, 26 - i * 8, White, Lit); }).With(reducedStart: 1);
        // The answer from behind, 120 px: from over his head down to the front. Middle of the hit.
        yield return Effect.Make("still_cut", 144, 128, 8, 26, (c, i, _) =>
        {
            double[] a = [-150, -148, -100, -52, -14, 10, 26, 36], b = [-70, 40, 48, 53, 56, 58, 59, 60], th = [12, 34, 29, 21, 13, 8, 5, 3], er = [0, 0, .1, .3, .5, .66, .8, .9];
            for (int k = 0; k < 3; k++) Smear(c, 52 - k * 7, 62 + k * 5, 78 - k * 9, 58 - k * 9, -6, a[i] - k * 5, b[i] - k * 9, th[i] * (k == 0 ? 1 : .42), k == 0 ? Edge : Thin, er[i], 13 + k); if (i is 1 or 2) { double r = b[i] * Math.PI / 180; Pt q = new Pt(52, 62) + new Pt(Math.Cos(r) * 74, Math.Sin(r) * 54).Rotate(-6); Slashes.Star(c, q.X, q.Y, 20 - i * 5, White, Lit); } Leaves(c, new(80, 64), 56, 48, i, 8, 12, 91, 14);
        }).With(reducedStart: 1);
    }

    static void Whirl(PixelCanvas c, int i, double r) { for (int k = 0; k < 16; k++) { double h = k / 16.0, a = k * 137.5 + i * 44, q = r * (20 + 24 * Hash(k, 8)); Pt p = new(48 + Math.Cos(a * Math.PI / 180) * q, 12 + h * 74 + Math.Sin(a * Math.PI / 180) * q * .3); if (r < .12 + Hash(k, 4) * .2 && i > 4 || r > .8 + Hash(k, 5) * .25) continue; Leaf(c, p, a + 70, 3.4 + k % 3 * 1.4, k % 3 == 0 ? 1 : 0, false); } for (int k = 0; k < 3; k++) Smear(c, 48, 24 + k * 24, 10 + r * 30, 4 + r * 7, 0, i * 44 + k * 120 - 130, i * 44 + k * 120, 3, [Pale, Lit, Magenta], .2 + (1 - r) * .2, 3 + k); }
    static void Wing(PixelCanvas c, Pt root, double deg, double len, double wid, double gone, int i)
    {
        Pt u = new Pt(1, 0).Rotate(deg), n = new(-u.Y, u.X); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { Pt d = new Pt(x + .5, y + .5) - root; double s = d.X * u.X + d.Y * u.Y, o = d.X * n.X + d.Y * n.Y, q = s / Math.Max(1, len); if (q is < 0 or > 1) continue; double h = wid * Math.Pow(Math.Sin(Math.PI * Math.Min(1, q * .9 + .06)), .7), e = Math.Abs(o); if (e > h || Hash(x / 2, y / 2 + 9) < gone) continue; bool rim = h - e < 1.6, vein = Math.Abs(e - h * .45) < .6 || e < .6; if (rim) c.Set(x, y, i < 3 ? White : Pale); else if (vein) c.Set(x, y, Lit); else if ((x + 2 * y) % 4 == 0) c.Set(x, y, q > .6 ? Magenta : Lit); }
    }
    static void Leaf(PixelCanvas c, Pt m, double deg, double len, int kind, bool old)
    {
        Pt u = new Pt(1, 0).Rotate(deg), n = new(-u.Y, u.X); for (int y = (int)(m.Y - len - 1); y <= m.Y + len + 1; y++) for (int x = (int)(m.X - len - 1); x <= m.X + len + 1; x++) { Pt d = new Pt(x + .5, y + .5) - m; double s = d.X * u.X + d.Y * u.Y, o = d.X * n.X + d.Y * n.Y; if (Math.Abs(s) > len || Math.Abs(o) > (1 - s * s / (len * len)) * len * .46 + .2) continue; if (old && (x + y) % 2 == 0) continue; c.Set(x, y, Math.Abs(o) < .6 ? (kind == 0 ? Pale : Leaf2) : o < 0 ? (kind == 0 ? Lit : Leaf1) : kind == 0 ? Brass : Leaf0); }
    }
    /// <summary>Gold leaf thrown from the middle, turning, caught by the air and sinking.</summary>
    static void Leaves(PixelCanvas c, Pt m, double rx, double ry, int i, int of, int n, int seed, double sink)
    {
        if (i == 0) return; double t = i / (double)of; for (int k = 0; k < n; k++) { if (t > .5 + Hash(k, seed) * .5) continue; double a = Hash(k, seed + 1) * 6.283, far = (.35 + .65 * Hash(k, seed + 2)) * Out(t); Pt p = m + new Pt(Math.Cos(a) * rx * far + Math.Sin(t * 9 + k) * 4 * t, Math.Sin(a) * ry * far + t * t * sink); Leaf(c, p, a * 57 + t * 420 * (k % 2 * 2 - 1), 2.6 + Hash(k, seed + 4) * 3.4, k % 4 == 3 ? 1 : 0, t > .42 + Hash(k, seed) * .45); }
    }
    static List<Pt> Curve(List<Pt> p, int steps) { var o = new List<Pt>(); int n = p.Count; for (int i = 0; i + 1 < n; i++) { Pt a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(n - 1, i + 2)]; for (int s = 0; s < steps; s++) { double t = s / (double)steps; o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * (t * t) + (b * 3 - a - c * 3 + d) * (t * t * t)) * .5); } } o.Add(p[^1]); return o; }
}

using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Funky's true style: the five starting moves as they sound once nobody holds his record any more. Same shapes, same places and beats as in Slashes.cs, so that nobody has to learn them again.
/// Richer in one way only, everywhere the same: the cut is doubled (a gold one inside the magenta one), it carries his notes, and every move has one extra beat at the end with a picture of its own.
/// </summary>
public static class TrueStyle
{
    static readonly Rgba White = Rgba.Hex("FFFFFF"), Pale = Rgba.Hex("FFF1A8"), Rose = Rgba.Hex("FF8FC0"), Deep = Rgba.Hex("8E1E4A");
    static readonly Rgba[] Main = [White, White, Pale, Gold, Gold, Orange, Magenta, Magenta, Deep], Inner = [Pale, Gold, Magenta], Outer = [Rose, Magenta, Deep], Peel = [White, White, Pale, Gold, Gold, Gold, Orange, Magenta, Deep];

    public static IEnumerable<Effect> All()
    {
        // Quick Draw, hit window as slash_quick_draw. The extra beat is the same cut coming back.
        yield return Effect.Make("true_quick_draw", 176, 88, 8, 26, (c, i, _) => Quick(c, i, false), pivotX: 66, pivotY: 44).With(reducedStart: 1);
        yield return Effect.Make("true_quick_draw_2", 176, 88, 8, 26, (c, i, _) => Quick(c, i, true), pivotX: 66, pivotY: 44).With(reducedStart: 1);

        // Rake: four tines instead of three. The extra beat closes both hands: a cross of claws.
        yield return Rake("true_rake_a", false); yield return Rake("true_rake_b", true);
        yield return Effect.Make("true_rake_3", 144, 144, 9, 26, (c, i, t) =>
        {
            Pt m = new(76, 72); double[] w = [6, 13, 10, 7, 5, 3, 2, 1.2, 0]; foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { if (w[i] == 0) break; Pt q = m + new Pt(0, (k - 1.5) * 15).Rotate(s * 42); double l = 58 - Math.Abs(k - 1.5) * 9 - i * 2; Slashes.Lens(c, q, s * 42, l, w[i], s < 0 ? Magenta : Deep); Slashes.Lens(c, q, s * 42, l * .93, w[i] * .6, Gold); if (i < 6) Slashes.Lens(c, q, s * 42, l * .84, w[i] * .32, White); }
            if (i < 4) Slashes.Star(c, m.X, m.Y, 40 - i * 9, White, Gold); Notes(c, m, 56, 48, i, 9, 7, 3);
        }).With(reducedStart: 1);

        // Banana Boogie: the crescent is a peeled banana of light. The extra beat is the landing, a sunburst out of the floor.
        yield return Effect.Make("true_banana_boogie", 184, 184, 9, 22, (c, i, _) =>
        {
            double[] tail = [-215, -212, -184, -132, -84, -44, -8, 20, 44], head = [-110, 44, 60, 68, 73, 77, 81, 84, 86], er = [0, 0, .05, .2, .38, .55, .7, .84, .93], th = [16, 38, 38, 31, 23, 16, 10, 6, 4];
            Smear(c, 88, 92, 82, 84, 0, tail[i] - 4, head[i] - 16 - i * 5, 5, Outer, er[i], 51); Slashes.Swing(c, 88, 92, 72, 74, 0, tail[i], head[i], th[i], Peel, er[i], 11, i, Outer); Smear(c, 86, 92, 44, 46, 0, tail[i] + 6, head[i] - 10 - i * 6, th[i] * .4, Inner, Math.Min(.95, er[i] + .1), 23);
            if (i is 1 or 2) { Pt tip = new Pt(88, 92) + new Pt(68, 0).Rotate(head[i]); Slashes.Star(c, tip.X, tip.Y, 26 - i * 6, White, Gold); } Notes(c, new(100, 92), 74, 74, i, 9, 9, 17);
        }, pivotX: 88, pivotY: 88).With(reducedStart: 1);
        yield return Effect.Make("true_banana_land", 192, 96, 10, 24, (c, i, t) =>
        {
            Pt m = new(96, 90); for (int k = 0; k < 13; k++) { double a = -178 + k * 14.7, l = (k % 2 == 0 ? 86 : 62) * Out(Math.Min(1, (i + 1) / 3.0)), from = i < 2 ? 0 : (i - 1) * 9; if (l - from > 2) Slashes_Spike(c, m, a, from, l - from, new[] { 15, 15, 12, 9, 7, 5, 3.4, 2, 1.4, 1 }[i], k % 2 == 0 ? (i < 1 ? White : Gold) : Magenta); }
            if (i < 5) { c.Ellipse(m, 34 - i * 5, 26 - i * 5, i < 2 ? White : Pale); } Ring(c, 96, 90, 30 + Out(t) * 62, 8 + Out(t) * 6, Math.Max(1, 5 - i), i < 4 ? White : Gold, i < 3 ? 0 : (i - 2) * .11, 16); Notes(c, new(96, 66), 84, 44, i, 10, 8, 29); for (int y = 91; y < 96; y++) for (int x = 0; x < 192; x++) if (y > 93) c.Erase(x, y);
        }, pivotY: 90).With(reducedStart: 1);

        // Funky Cyclone: a second ring of gold turns against the first. The extra beat throws all rings outwards.
        yield return Effect.Make("true_cyclone", 192, 136, 11, 22, (c, i, _) =>
        {
            double spin = i * 62; bool wind = i == 0; double er = i < 8 ? 0 : (i - 7) * .3, k0 = wind ? .75 : 1; Rgba[][] ramps = [Main, Peel, Inner, Outer, Inner];
            for (int ring = 4; ring >= 0; ring--) { double rx = new[] { 70, 46, 48, 28, 26 }[ring] * k0, ry = new[] { 20, 13, 13, 8, 7 }[ring] * k0, y = new[] { 64, 40, 88, 107, 22 }[ring], th = new[] { 28, 14, 12, 7, 6 }[ring] * (wind ? .5 : 1); for (int k = 0; k < 2; k++) { double a = spin + k * 180 - ring * 48; Smear(c, 96, y, rx, ry, -4, a - 156, a + 14, th, ramps[ring], er, 5 + k + ring); if (ring == 0 && !wind) Smear(c, 96, y, rx + 13, ry + 7, 5, -a + 130, -a, 4, [Pale, Gold, Magenta], er, 21 + k); } }
            if (!wind && i < 9) foreach (int s in new[] { 0, 180 }) { double a = (spin + s) * Math.PI / 180; Slashes.Star(c, 96 + Math.Cos(a) * 68, 64 + Math.Sin(a) * 18, s == 0 ? 13 : 8, White, s == 0 ? Gold : Magenta); }
            if (er < .5) for (int k = 0; k < 5; k++) { double up = Mod(k / 5.0 + i * .09, 1), a = (spin * 1.3 + k * 72) * Math.PI / 180, r = 22 + up * 54; Note(c, new(96 + Math.Cos(a) * r, 112 - up * 88 + Math.Sin(a) * r * .25), k, k % 2 == 0 ? Gold : Magenta); }
        }, pivotX: 96, pivotY: 61);
        yield return Effect.Make("true_cyclone_out", 240, 128, 9, 24, (c, i, t) =>
        {
            Pt m = new(120, 64); for (int k = 0; k < 3; k++) { double r = 36 + Out(Math.Max(0, t - k * .1)) * (78 - k * 8); Ring(c, m.X, m.Y + (k - 1) * 20 * (1 - t), r, r * .34, Math.Max(1.2, (k == 0 ? 9 : 5) - i), k == 0 ? (i < 2 ? White : i < 6 ? Gold : Magenta) : k == 1 ? Magenta : Rose, i < 3 ? 0 : (i - 2) * .13, 16, k * .3 + i * .1); }
            for (int k = 0; k < 6; k++) { double a = k * 60 + i * 20; if (i < 6) Smear(c, 120, 64, 46 + Out(t) * 66, 16 + Out(t) * 24, 0, a - 34, a, 8 - i, Main, i * .12, 61 + k); } if (i < 3) Slashes.Star(c, 120, 64, 46 - i * 14, White, Gold); Notes(c, m, 104, 44, i, 9, 10, 41);
        }).With(reducedStart: 1);

        // Execution: the hairline, then the cut, and behind it a second one in gold. The extra beat: it blooms, his mark in light.
        yield return Effect.Make("true_execution", 240, 136, 11, 20, (c, i, _) =>
        {
            Pt m = new(120, 68); const double tilt = -7; double[] open = [0, 48, 38, 28, 19, 12, 7, 4, 2, 0, 0]; if (i == 0) { Slashes.Lens(c, m, tilt, 116, 5, Magenta); Slashes.Lens(c, m, tilt, 112, 3, Gold); Slashes.Lens(c, m, tilt, 104, 1.6, White); return; }
            foreach (int s in new[] { -1, 1 }) for (int e = 0; e < 2; e++) { double gap = 11 + i * 5 + e * 9; if (i > 7 - e * 2) break; Slashes.Lens(c, m + new Pt(0, s * gap).Rotate(tilt) + new Pt(s * i * 5, 0), tilt, 84 - i * 8 - e * 22, Math.Max(1.4, 7 - i - e * 2), e == 0 ? (i < 5 ? Magenta : Deep) : Gold); }
            if (open[i] > 0) { Slashes.Lens(c, m, tilt, 114, open[i], i < 6 ? Magenta : Deep); Slashes.Lens(c, m, tilt, 106, open[i] * .74, i < 6 ? Orange : Magenta); Slashes.Lens(c, m, tilt, 102, open[i] * .62, Gold); Slashes.Lens(c, m, tilt, 96, open[i] * .4, White); }
            if (i <= 3) Slashes.Star(c, m.X, m.Y, 64 - i * 14, White, Gold); if (i is 2 or 3) foreach (int s in new[] { -1, 1 }) { Pt q = m + new Pt(s * 86, 0).Rotate(tilt); Slashes.Star(c, q.X, q.Y, 14, White, Magenta); } if (i > 1) Notes(c, m, 104, 48, i - 1, 10, 10, 53);
        }, pivotX: 64).With(reducedStart: 1);
        yield return Effect.Make("true_execution_bloom", 176, 176, 13, 22, (c, i, t) =>
        {
            Pt m = new(88, 88); double g = Out(Math.Min(1, (i + 1) / 5.0)), gone = i < 6 ? 0 : (i - 5) * .14; for (int y = 0; y < 176; y++) for (int x = 0; x < 176; x++)
            {   // a chrysanthemum with sixteen petals, gold on magenta, drawn from the outside in
                Pt d = new Pt(x + .5, y + .5) - m; double r = d.Length / (80 * g), a = Math.Atan2(d.Y, d.X) * 180 / Math.PI + i * 2; if (r > 1 || Hash(x / 2, y / 2) < gone) continue; Rgba k = Rgba.Clear;
                foreach (var (R, off, w, body, edge) in new[] { (1.0, 0.0, 9.6, Magenta, Deep), (.76, 11.25, 9.8, Gold, Orange), (.5, 0, 10, Pale, Gold) }) { double q = r / R, p = Math.Abs(Mod(a + off + 11.25, 22.5) - 11.25); if (q > 1) continue; double half = w * Math.Pow(Math.Sin(Math.PI * Math.Min(.97, q * .8 + .1)), .6) * (q > .82 ? Math.Sqrt(Math.Max(0, 1 - Math.Pow((q - .82) / .18, 2))) : 1); if (p < half) k = p > half - 2.2 ? edge : q > .7 ? (body == Magenta ? Rose : White) : body; }
                if (r < .16) k = White; if (i > 3 && r < (i - 3) * .1) continue; if (k.A > 0) c.Set(x, y, i == 0 ? White : k);
            }
            if (i < 3) Slashes.Star(c, 88, 88, 84 - i * 20, White, Gold); Notes(c, m, 84, 80, i, 13, 10, 67);
        }).With(unscaled: true, reducedStart: 2);

        // Any hit of the true style: small, on the enemy.
        yield return Effect.Make("true_hit", 80, 80, 6, 26, (c, i, t) => { for (int k = 0; k < 8; k++) Slashes_Spike(c, new(40, 40), k * 45 + 12, 6 + i * 5, (k % 2 == 0 ? 26 : 17) - i * 3, 6 - i * .8, k % 2 == 0 ? Gold : Magenta); if (i < 4) Slashes.Star(c, 40, 40, 32 - i * 8, White, Gold); Notes(c, new(40, 40), 34, 32, i, 6, 4, 83); }).With(reducedStart: 1);
    }

    static void Quick(PixelCanvas o, int i, bool back)
    {
        var c = new PixelCanvas(176, 88); double[] head = [-15, 56, 66, 72, 77, 81, 84, 86], tail = [-150, -172, -136, -84, -36, 0, 30, 52], er = [0, 0, .12, .32, .52, .7, .84, .93], th = [12, 30, 27, 20, 13, 9, 6, 4];
        Smear(c, 66, 42, 88, 34, -8, tail[i] - 3, head[i] - 14 - i * 6, 4, Outer, er[i], 41); Slashes.Swing(c, 66, 42, 78, 28, -8, tail[i], head[i], th[i], Main, er[i], 3, i, Outer); Smear(c, 60, 42, 52, 15, -8, tail[i] + 5, head[i] - 12 - i * 7, th[i] * .36, Inner, Math.Min(.95, er[i] + .1), 19);
        if (i is 1 or 2) Slashes.Star(c, 138, 38, 24 - i * 6, White, Gold); if (i is >= 1 and <= 5) for (int k = 0; k < 5; k++) c.Rect(16 + k * 15 + i * 10, 60 + k * 4, Math.Max(2, 46 - i * 8 - k * 4), 1, k % 3 == 0 ? Pale : k % 3 == 1 ? Magenta : Gold);
        for (int y = 0; y < 88; y++) for (int x = 0; x < 176; x++) o.Set(x, back ? 87 - y : y, c.Get(x, y)); Notes(o, new(96, 42), 62, 34, i, 8, 6, back ? 13 : 5);
    }
    static Effect Rake(string name, bool up) => Effect.Make(name, 152, 152, 8, 26, (c, i, _) =>
    {
        double[] tail = [-100, -98, -80, -48, -16, 14, 38, 54], head = [-30, 60, 69, 74, 78, 81, 84, 86], er = [0, 0, .1, .28, .48, .66, .82, .92]; var f = new PixelCanvas(152, 152);
        for (int k = 3; k >= 0; k--) { double cx = 44 - k * 12, cy = 76 + (k - 1.5) * 4, rx = 84 - k * 5, ry = 64 - k * 3; if (i > 0) Smear(f, cx, cy, rx + 5, ry + 4, 0, tail[i], head[i] - 20 - i * 6, 2.4, Outer, er[i], 40 + k); Smear(f, cx, cy, rx, ry, 0, tail[i] - k * 5, head[i] - k * 7, new[] { 14, 19, 17, 13, 9, 6, 4, 3 }[i] - k * 1.6, k % 2 == 0 ? Main : Peel, er[i], 15 + k); if (i is 1 or 2) { double a = (head[i] - k * 7) * Math.PI / 180; Slashes.Star(f, cx + (rx - 3) * Math.Cos(a), cy + (ry - 3) * Math.Sin(a), 13 - i * 3, White, k % 2 == 0 ? Gold : Magenta); } }
        for (int y = 0; y < 152; y++) for (int x = 0; x < 152; x++) c.Set(x, up ? 151 - y : y, f.Get(x, y)); Notes(c, new(84, 76), 60, 60, i, 8, 6, up ? 9 : 2);
    }, pivotX: 48).With(reducedStart: 1);

    static void Slashes_Spike(PixelCanvas c, Pt m, double deg, double start, double len, double w, Rgba k) { if (len > 0 && w > 0) Spike(c, m, deg, start, len, w, k); }
    /// <summary>His own notes, thrown off the cut: 7 px, dark edge, so they read on every background.</summary>
    static void Note(PixelCanvas c, Pt p, int kind, Rgba k)
    {
        var t = new PixelCanvas(13, 14); if (kind % 3 == 0) { t.Rect(3, 8, 3, 2, k); t.Rect(2, 9, 3, 2, k); t.Rect(5, 2, 1, 7, k); t.Rect(9, 7, 2, 2, k); t.Rect(8, 8, 2, 2, k); t.Rect(10, 2, 1, 6, k); t.Rect(5, 2, 6, 2, k); } else { t.Rect(4, 9, 3, 2, k); t.Rect(3, 10, 3, 1, k); t.Rect(6, 2, 1, 8, k); t.Set(7, 3, k); t.Set(8, 4, k); t.Set(8, 5, k); t.Set(7, 2, k); } t.Outline(CorePalette.Ink); c.Blit(t, (int)p.X - 6, (int)p.Y - 7);
    }
    static void Notes(PixelCanvas c, Pt m, double rx, double ry, int i, int of, int n, int seed)
    {
        if (i < 1) return; double t = i / (double)of; for (int k = 0; k < n; k++) { if (t > .55 + Hash(k, seed) * .4) continue; double a = (k + Hash(k, seed + 1) * .7) * 6.283 / n, far = .45 + .5 * Out(t); Pt p = m + new Pt(Math.Cos(a) * rx * far, Math.Sin(a) * ry * far - t * 8); if (p.X < 7 || p.Y < 8 || p.X > c.Width - 7 || p.Y > c.Height - 7) continue; if (k % 2 == 0) Note(c, p, k, k % 4 == 0 ? Gold : Rose); else Diamond(c, p.X, p.Y, t < .4 ? 2 : 1, k % 3 == 0 ? White : Gold); }
    }
}

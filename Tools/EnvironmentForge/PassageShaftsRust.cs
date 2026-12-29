using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rust;
namespace EnvironmentForge;

public static partial class PassageShafts
{
    static readonly Rgba[] Sea = Ramp("070C0D 0D1617 142224 1E3133 2C4547 456263 6E8C88 B4C4B4"), Rot = Ramp("0A0B0B 141413 211F1C 322E28 484136 655A48 8C7F66 B8AC90"), Grey = Ramp("08090A 121314 1D1F20 2C2F30 404444 5C6160 858A86 C0C4BC");
    static Rgba Plank(int x, int j, int h, double tone, Rgba[] m, int seed, int len = 150) { int row = j / h, a = Neon.Wrap(x + row * 67, len), b = j % h; int id = (int)Math.Floor((x + row * 67) / (double)len); if (b == h - 1 || a < 2) return m[0]; return Pick(m, tone + (b == 0 ? .16 : 0) + (Hash(id, row, seed) - .5) * .2 + (Noise(x / 26.0, j / 2.5, seed) > .72 ? -.12 : 0), x, j, .2); }

    /// <summary>The warehouse goes under storey by storey: rotten floors, posts, and rain that falls with them.</summary>
    static Plan CrowSink() => new("crow_sink", "crow_drained", "crow_undertow", () =>
    {
        var t = Fill((x, y) => { bool w = !Inner(x); if (w) return Plank(x, y, 24, .44, Rot, 3); int s = y / 240, ly = y % 240; double u = Neon.Wrap(x - 180, 200); bool win = u is > 34 and < 166 && ly is > 62 and < 190; if (win) { if (u is < 40 or > 160 || ly is < 68 or > 184) return Rot[1]; if (Math.Abs(u - 100) < 3 || Math.Abs(ly - 126) < 3) return Rot[1]; if (Hash((int)(u / 63), ly / 126 + s * 2, 40 + (x - 180) / 200) < .3) return Plank((int)u, ly, 18, .3, Rot, s + 9); return Pick(Sea, .5 + .1 * Math.Sin(y / 17.0 + x / 60.0) - (ly - 60) / 900.0, x, y, .35); } return Pick(Sea, .27 + (Fbm(x / 60.0, y / 50.0, 5, 2) - .5) * .22 + (Neon.Wrap(y, 20) < 2 ? -.1 : 0), x, y, .2); });
        Hush(t, C("0A1213"), .32); Corner(t, C("06090A"), Sea[6]);
        // posts that run through all storeys
        foreach (int x in new[] { 372, 572 }) for (int y = 0; y < H; y++) for (int i = 0; i < 26; i++) { double v = .4 - i / 26.0 * .28 + (i < 2 ? .2 : 0); t.Px[y * W + x + i] = i > 24 ? Sea[0] : Neon.Wrap(y - 60, 240) is > 130 and < 142 ? Pick(Red, v + .12, x + i, y, .2) : Pick(Rot, v, x + i, y, .2); }
        for (int s = 0; s < 3; s++)
        {   // floor: boards in front, broken where the two went through
            int y0 = s * 240 - 20; double gap = 90 + 40 * Hash(s, 1, 6), gx = Mid + (Hash(s, 2, 6) - .5) * 90; Floor(t, y0, 40, (x, j) => { bool w = !Inner(x); double e = Math.Abs(x - gx) - gap - Noise(j / 5.0, s, 7) * 34; if (s > 0 && e < 0) return Rgba.Clear; if (s > 0 && e < 3) return Rot[6]; if (j < 3) return w ? Rot[7] : Rot[6]; if (j < 14) return Plank(x, j, 14, w ? .56 : .42, Rot, s); if (j > 37) return Rot[0]; int b = Neon.Wrap(x + 20, 80); return b < 22 ? Pick(Rot, (w ? .44 : .33) + (b < 2 ? .15 : 0), x, j, .2) : Pick(Sea, .12, x, j, .2); }, C("06090A"));
            if (s > 0) foreach (int g in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { Pt a = new(gx + g * (gap + 18 - k * 9), y0 + 8 + k * 4), b = a + new Pt(g * -(20 + k * 7), 46 + 24 * Hash(k, s, 8)); t.Limb(a, b, 7, 5, Rot[0]); t.Limb(a, b, 5, 3.4, (q, v) => v * g > .3 ? Rot[5] : Rot[3]); }
            // water pours over the edges
            foreach (var (x, w, len) in new[] { (206 + s * 30, 30, 168), (706 - s * 44, 40, 184), (s == 0 ? 470 : (int)(gx + gap + 24), 18, 120) }) for (int j = 0; j < len; j++) for (int i = 0; i < w; i++) { double n = Noise(i / 3.2, j / 40.0, s * 7 + x), v = j / (double)len; if (n < .3 + v * .4) continue; int px = x + i, py = Wy(y0 + 34 + j); t.Px[py * W + px] = Rgba.Lerp(t.Px[py * W + px], i == 0 || n > .74 ? Sea[7] : Sea[5], .62 * (1 - v * .6)); }
        }
        // rain: long bold strokes, wrapped
        for (int k = 0; k < 40; k++) { int x = 186 + (int)(Hash(k, 1, 9) * 588), y = (int)(Hash(k, 2, 9) * H), len = 34 + (int)(Hash(k, 3, 9) * 50); for (int j = 0; j < len; j++) { int i = Wy(y + j) * W + x; t.Px[i] = Rgba.Lerp(t.Px[i], Sea[6], .3); } }
        var lamp = Art(60, 40, c => { c.Rect(28, 0, 3, 16, Rot[1]); c.Poly(new Pt[] { new(20, 14), new(39, 14), new(54, 30), new(5, 30) }, Red[3]); c.Rect(5, 29, 50, 2, Red[5]); c.Rect(16, 31, 28, 4, C("E4DCC4")); }); foreach (var (x, y) in new[] { (250, 20), (650, 260), (250, 500) }) { Stamp(t, lamp, x, y); Shine(t, x + 30, y + 44, 110, 76, C("D3D0B6"), .4); }
        for (int k = 0; k < 14; k++) { int x = k % 2 == 0 ? 60 + k * 8 : 800 + k * 9, y = 20 + k % 3 * 240, len = 20 + (int)(Hash(k, 4, 9) * 34); for (int j = 0; j < len; j++) t.Rect(x - (len - j) / 12, Wy(y + j), 1 + (len - j) / 6, 1, Moss[j % 7 == 0 ? 4 : 3]); } return t;
    }, new((x, d, v) => Plank(x, d, 13, .42, Grey, 4), Grey[7], C("A9ADA8"), .34, 20, 61, c => { for (int k = 0; k < 12; k++) { double x = 190 + k * 53, u = Math.Abs(x - Mid); int s = x < Mid ? 1 : -1; Pt a = new(x - s * 14, 4 + u * .05), b = a + new Pt(s * (12 + u * .09), 14 + u * .16 + Hash(k, 3, 5) * 14); c.Limb(a, b, 9, 7, Grey[0]); c.Limb(a, b, 7, 4.6, (t, v) => v * s < -.4 ? Grey[6] : v * s < .3 ? Grey[4] : Grey[2]); } }),
       new((x, d, v) => Plank(x, d, 13, .36, Rot, 5), Sea[6], C("B3B6A2"), .4, 18, 62, c => { for (int k = 0; k < 10; k++) { double x = 160 + k * 72; if (Math.Abs(x - Mid) < 90) continue; double e = Eave(x); Pt a = new(x, e + 4), b = new(x + (Hash(k, 1, 7) - .5) * 30, Math.Min(e + 36 + Hash(k, 2, 7) * 24, 150)); c.Limb(a, b, 8, 4, Rot[0]); c.Limb(a, b, 6, 2.5, (t, v) => v < -.2 ? Rot[5] : Rot[3]); } }),
       new Action<PixelCanvas, int>[] {
        (c, _) => { c.Limb(new(5, 36), new(42, 12), 6, 5, (t, v) => v < -.1 ? Rot[6] : Rot[4]); c.Limb(new(20, 26), new(24, 23), 1, 1, Red[4]); }, (c, _) => c.Poly(new Pt[] { new(8, 8), new(22, 4), new(38, 40), new(30, 44), new(24, 38) }, (x, y) => x - y * .4 < 13 ? Rot[6] : Rot[4]),
        (c, _) => { c.Poly(new Pt[] { new(8, 14), new(34, 7), new(41, 32), new(15, 39) }, (x, y) => Neon.Wrap(y + x / 4, 9) < 2 ? Rot[1] : Rot[5]); c.Limb(new(12, 17), new(37, 30), 2, 2, Rot[6]); }, (c, _) => c.Poly(new Pt[] { new(10, 12), new(38, 18), new(25, 41) }, (x, y) => x + y < 44 ? Sea[7] : Sea[5]),
        (c, _) => { c.Limb(new(8, 30), new(38, 20), 5, 5, Red[3]); c.Limb(new(8, 28), new(38, 18), 1.5, 1.5, Red[5]); c.Ellipse(new(38, 19), 7, 9, Red[4]); c.Ellipse(new(39, 19), 3, 5, Rot[0]); }, (c, _) => { c.Ellipse(new(23, 24), 15, 9, Sea[5], -30); c.Ellipse(new(20, 22), 9, 4, Sea[7], -30); c.Ellipse(new(38, 38), 4, 4, Sea[6]); } }, (c, f, t) =>
    {   // boards of the hall on their two joists
        foreach (var (x, dx, len) in new[] { (44, -26, 22), (74, -20, 46), (92, 22, 30), (188, -34, 38), (204, 16, 58), (222, 34, 26), (312, -18, 48), (338, 24, 26) }) { Pt a = new(x, 70), b = new(x + dx, 70 + len); c.Limb(a, b, 9, 6, Grey[0]); c.Limb(a, b, 7, 4, (q, v) => v < -.3 ? Grey[5] : v < .4 ? Grey[4] : Grey[2]); }
        foreach (var (x, w) in new[] { (52, 96), (226, 104) }) { c.Rect(x - 2, 68, w + 4, 20, Grey[0]); c.Rect(x, 68, w, 17, Grey[3]); c.Rect(x, 68, w, 2, Grey[4]); c.Rect(x + 6, 72, 4, 4, Grey[6]); c.Rect(x + w - 10, 72, 4, 4, Grey[6]); } Raft(c, 24, 8, 9, Grey[7], (x, j, v) => Plank(x, j, 12, .5, Grey, 4, 118));
        foreach (int x in new[] { 70, 118, 186, 270, 318 }) for (int k = 0; k < 2; k++) { double a = Frac(t + k * .5 + Hash(x, 1, 5)); c.Rect(x, (int)(92 + a * 58), 2, 9 - (int)(a * 5), a < .5 ? Sea[7] : Sea[6]); } Crumbs(c, t, 9, (k, q) => k % 2 == 0 ? Grey[5] : Grey[4]);
    });
}

using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Punk;
namespace EnvironmentForge;

public static partial class PassageShafts
{
    static readonly Rgba Pitch = C("06080A");
    static PixelCanvas PipeRun(double r, int seed, double tone, int joint = 120) => Art(W + 40, (int)r * 2 + 16, c => { double y = r + 7; Pipe(c, new(-r, y), new(W + 40 + r, y), r, tone, seed); for (int x = 34; x < W + 40; x += joint) { c.Shade(x, 1, x + 13, (int)(2 * r + 12), (a, b) => { double v = (b - 1) / (2 * r + 11); return a == x + 13 || b < 2 ? Tin[6] : Pick(Scrap, .66 - Math.Abs(v - .3) * .7, a, b, .2); }); } });
    static PixelCanvas GrateArch(int w, int h) => Art(w, h, c => c.Shade(0, 0, w - 1, h - 1, (x, y) => { double r = w / 2.0, dx = x + .5 - r, dy = Math.Min(0, y + .5 - r), d = Math.Sqrt(dx * dx + dy * dy); if (d > r) return Rgba.Clear; if (d > r - 9) return (int)((Math.Atan2(dy, dx) + 4) * 7 + (dy == 0 ? y / 9 : 0)) % 2 == 0 ? Brick[4] : Brick[3]; if (d > r - 12) return Ink; int g = Wrap(x - (int)r + 3, 18); return g < 5 ? (g == 0 ? Tin[4] : Tin[2]) : Pick(Sludge, .12 + .45 * y / h, x, y, .4); }));
    static Rgba Asphalt(int x, int d, double v) => v < .34 ? Pick(Plaster, .34 + (Hash(x / 5, d / 4, 3) - .5) * .12, x, d, .2) : v < .4 ? Straw.WithAlpha(255) is var s && Hash(x / 60, 1, 4) > .55 ? Rgba.Lerp(s, Ink, .6) : Plaster[1] : Bricks(x, d, .34, 7, .1, 16, 8);
    static Rgba Slabby(int x, int d, double v) => Pick(Plaster, .5 - v * .3 + (Hash(x / 6, d / 5, 5) - .5) * .12, x, d, .2);
    static void Bent(PixelCanvas c, int y, int seed, int n, Rgba q, double len = 30) { for (int k = 0; k < n; k++) { double x = 150 + (k + .5) * 660 / n + Hash(k, 1, seed) * 30, u = Math.Abs(x - Mid); if (u < (y < 60 ? 225 : 120)) continue; Rod(c, x, (y < 60 ? y : Eave(x)) + Hash(k, 2, seed) * 8, (x < Mid ? 1 : -1) * (8 + Hash(k, 3, seed) * 26), Math.Min(len * (.6 + Hash(k, 4, seed)), y < 60 ? 99 : 144 - Eave(x)), q); } }

    /// <summary>The street gives way: brick cellars, mains and cables, with the sewer's light coming up between them.</summary>
    static Plan PunkFall() => new Plan("punk_fall", "punk_bins", "punk_sewer", () =>
    {
        var t = Fill((x, y) => { bool wall = !Inner(x); double strata = 8 * Math.Sin(x / 47.0) + 10 * Noise(x / 30.0, 2, 4); if (wall) { if (y + strata < 250) return Bricks(x, y, .5, 12, .2, 20, 10); if (y + strata < 470) { double r = Rock(x, y, 26, 5, .7); return r < 0 ? Ink : Pick(Scrap, r * .5, x, y, .2); } return Pick(Plaster, .42 + (Fbm(x / 40.0, y / 40.0, 3, 2) - .5) * .3 + (Wrap(y, 60) < 2 ? -.2 : 0), x, y, .2); } return y < 250 ? Bricks(x, y, .4, 41, .18, 24, 12) : y < 470 ? Bricks(x, y, .33, 43, .5, 24, 12) : Pick(Teal, .42 + (Wrap(y, 50) < 2 ? -.2 : 0) + (Wrap(x + y / 50 % 2 * 50, 100) < 2 ? -.2 : 0) + (Fbm(x / 50.0, y / 50.0, 8, 2) - .5) * .25, x, y, .2); });
        var arch = GrateArch(108, 118); foreach (int x in new[] { 262, 426, 590 }) { Stamp(t, arch, x, 316); Shine(t, x + 54, 420, 90, 90, Sludge[5], .45); }
        Hush(t, C("08110F"), .34); Corner(t, Pitch, Plaster[6]); Rgba Conc(int x, int j) { bool w = !Inner(x); if (j < 3) return w ? Plaster[7] : Plaster[5]; if (j > 24) return Ink; if (Wrap(x, 48) is > 20 and < 28 && j is > 9 and < 17) return Scrap[w ? 5 : 4]; return Pick(Plaster, (w ? .5 : .36) - j * .006, x, j, .2); }
        foreach (int y in new[] { -14, 236, 456 }) Floor(t, y, 28, Conc, Pitch);
        Stamp(t, PipeRun(24, 3, .4), -14, 92); Stamp(t, PipeRun(9, 5, .46, 90), -30, 168); Stamp(t, PipeRun(17, 8, .36, 160), -4, 560);
        // cut mains in the walls, cables, work lamps
        for (int i = 0; i < 2; i++) { int x = i == 0 ? 128 : 772; var stub = Art(76, 60, c => { Pipe(c, new(-20, 30), new(52, 30), 24, .52, 6 + i); c.Ellipse(new(56, 30), 11, 27, Scrap[6]); c.Ellipse(new(57, 30), 8, 22, Ink); c.Ellipse(new(57, 40), 6, 11, Sludge[5]); }); Stamp(t, stub, x, 640 - i * 260, i == 1); int fx = i == 0 ? 180 : 768; for (int y = 0; y < 62; y++) for (int k = 0; k < 12; k++) t.Set(fx + k, Wy(684 - i * 260 + y), k is 0 or 11 ? Sludge[4] : Pick(Sludge, .62 + .2 * Math.Sin(y / 9.0 + k), k, y, .2).WithAlpha((byte)(255 - y * 3))); }
        for (int k = 0; k < 4; k++) for (int x = 0; x < W; x++) { double s = 34 * Math.Sin(Math.PI * Frac(x / 240.0 + k * .13)); t.Rect(x, (int)(626 + k * 6 + s), 1, 3, Ink); t.Rect(x, (int)(626 + k * 6 + s), 1, 2, k == 1 ? Scrap[4] : k == 3 ? Rgba.Lerp(Straw, Ink, .55) : Teal[3]); }
        foreach (var (x, y) in new[] { (330, 274), (630, 274), (240, 494), (720, 494) }) { t.Rect(x - 9, y, 18, 7, Tin[4]); t.Rect(x - 6, y + 7, 12, 7, Straw); t.Rect(x - 3, y + 8, 6, 4, C("FFFBE0")); Shine(t, x, y + 12, 74, 62, Straw, .5); } return t;
    }, new(Asphalt, C("A9B296"), C("8FB4BC"), .4, 22, 11, c => { Bent(c, 34, 4, 9, Scrap[5]); Shard(c, 226, 48, 74, 24, 24, (x, y) => Pick(Plaster, .36, x, y, .2), Plaster[7]); Shard(c, 742, 56, 84, 26, -30, (x, y) => Pick(Plaster, .34, x, y, .2), Plaster[7]); }),
       new(Slabby, Sludge[4], Sludge[5], .42, 18, 21, c => Bent(c, 96, 9, 9, Scrap[5], 32)), PunkBits, (c, f, t) =>
    {   // a piece of the street with its mains still in it
        Under(c, 3, (x, y0) => Bent2(c, x, y0)); foreach (var (x, y, r) in new[] { (84, 84, 9.0), (262, 90, 11.0) }) { Pipe(c, new(x - 34, y), new(x + 44, y + 3), r, .5, 7); foreach (int g in new[] { -1, 1 }) { c.Ellipse(new(x + 5 + g * 39, y + 1.5 + g * 1.5), 5, r, Scrap[6]); c.Ellipse(new(x + 5 + g * 40, y + 1.5 + g * 1.5), 3, r - 3, Ink); } }
        Raft(c, 34, 16, 3, C("A9C4C0"), (x, j, v) => Asphalt(x, j, v)); foreach (int x in new[] { 131, 306 }) for (int k = 0; k < 3; k++) { double a = Frac(t + k / 3.0); c.Rect(x, (int)(96 + a * 50), 3, 7 - (int)(a * 4), Sludge[a < .5 ? 6 : 5]); } Crumbs(c, t, 5, (k, q) => k % 3 == 0 ? Brick[5] : Plaster[k % 2 == 0 ? 6 : 4]);
        void Bent2(PixelCanvas s, double x, double y) => Rod(s, x, y - 8, (Hash((int)x, 1, 4) - .5) * 26, 26 + Hash((int)x, 2, 4) * 20, Scrap[5]);
    }) with { OwnTop = Crater };

    /// <summary>The street after the blast: a bowl torn through asphalt, gravel and brick. Black soot around it, teeth at its lip, embers and sludge still burning in the cracks.</summary>
    static PixelCanvas Crater(PixelCanvas t)
    {
        var c = new PixelCanvas(W, TopH); Rgba soot = C("0B090A"); for (int y = 0; y < TopH; y++) for (int x = 0; x < W; x++) c.Px[y * W + x] = t.Px[(H - TopH + y) * W + x]; Glow(c, Mid, 70, 300, 130, Flame[3], .34, .5); Glow(c, Mid, 150, 260, 90, Sludge[4], .3, .5);
        double Teeth(double v, int seed, double size) { int k = (int)Math.Floor(v / size); double f = v / size - k, a = Hash(k, 1, seed), b = Hash(k + 1, 1, seed); return a + (b - a) * (Hash(k, 2, seed) > .5 ? f : f < .6 ? 0 : 1); }
        for (int x = 0; x < W; x++)
        {
            double u = Math.Abs(x - Mid + 34 * (Noise(x / 60.0, 1, 14) - .5)), tooth = Teeth(x, 15, 19), fine = Teeth(x, 16, 6);
            double lip = u > 312 ? 0 : 74 * Math.Pow(Math.Clamp((312 - u) / 116, 0, 1), 1.25) + (tooth - .3) * 26 * Soft2((312 - u) / 30) + fine * 5; lip = Math.Max(0, lip); if (u > 392) lip = Math.Max(lip, (u - 392) * .62 + tooth * 16);
            double low = u < 196 ? -1 : 88 + tooth * 24 + fine * 7 + Math.Min(26, (u - 196) * .3); double rim = 6 + 14 * Math.Pow(u / 312, 2) * 0 + 12 * Teeth(x, 21, 26) + 4 * Teeth(x, 22, 7), wall = rim + 34 + 20 * (1 - Math.Pow(u / 312, 2)) + 10 * Teeth(x, 23, 15); double burn = Math.Clamp(1 - (u - 300) / 120, 0, 1);
            for (int y = 0; y < TopH; y++)
            {
                int i = y * W + x; bool solid = u >= 196 && y >= lip && y < low; if (solid)
                {   // cut through the street: asphalt, gravel, brick; the nearer to the blast, the blacker
                    double d = y - lip, v = y / Math.Max(1, low); var q = y < 20 ? Pick(Plaster, .5 - y * .006 + (Hash(x / 5, y / 4, 3) - .5) * .16, x, y, .3) : y < 23 ? Pitch : y < 44 ? (Rock(x, y, 9, 5, .7) is var r && r < 0 ? Pitch : Pick(Scrap, r * .62, x, y, .3)) : Bricks(x, y, .42, 7, .2, 16, 8);
                    double s = Math.Max(burn * .86 * Math.Clamp(1.1 - d / 60, .25, 1), y < 9 ? burn : 0); q = Rgba.Lerp(q, soot, Rust.Step(s * (.8 + .4 * Noise(x / 9.0, y / 5.0, 8)), x, y, 6)); if (d < 2 && lip > 0) q = u < 330 ? (Noise(x / 7.0, 3, 9) > .5 ? Flame[d < 1 ? 5 : 3] : Plaster[5]) : Plaster[6]; else if (lip <= 0 && y < 2) q = Rgba.Lerp(Plaster[7], soot, burn * .8); if (y > low - 2) q = Pitch; c.Px[i] = q; continue;
                }
                if (y < lip && u >= 312) { c.Px[i] = default; continue; }
                if (u < 312 && y < wall && y < Math.Max(lip, u < 196 ? 999 : 0))
                {   // far side of the bowl
                    if (y < rim) { c.Px[i] = y < rim - 5 && u < 296 ? Rgba.Lerp(soot, Plaster[2], .35 * Noise(x / 6.0, y / 3.0, 5)) : y > rim - 2 ? (Noise(x / 11.0, 5, 6) > .52 ? Flame[3] : Plaster[3]) : soot; continue; } double k = (y - rim) / (wall - rim), rr = Rock(x, y, 13, 31, .7); var q = rr < 0 ? Pitch : Pick(y - rim < 12 ? Plaster : Scrap, rr * (.6 - k * .34), x, y, .3); double ray = Noise((x - Mid) / (18 + y * .5), 2, 33); c.Px[i] = y > wall - 2 ? Pitch : Rgba.Lerp(q, soot, Rust.Step(.3 + .4 * ray + k * .25, x, y, 6)); continue;
                }
                if (y < wall + 40 || solid) c.Px[i] = Rgba.Lerp(c.Px[i], soot, Rust.Step(.62 * Math.Clamp(1 - (y - Math.Max(wall, low)) / 40.0, 0, 1), x, y, 5));
            }
        }
        // slabs that hang into the hole, bent rods, cut mains that burn and leak
        foreach (int g in new[] { -1, 1 }) { double X0(double u) => Mid + g * u; Rgba Face(int x, int y) => Rgba.Lerp(Pick(Plaster, .5 + (Hash(x / 5, y / 4, 3) - .5) * .16, x, y, .2), soot, Rust.Step(.35 + .35 * Noise(x / 11.0, y / 9.0, 4), x, y, 5)); Shard(c, X0(214), 74, 76, 24, g * -38, Face, Flame[4]); Shard(c, X0(262), 50, 62, 20, g * -24, Face, Plaster[6]); Shard(c, X0(176), 116, 34, 18, g * -64, Face, Flame[3]); for (int k = 0; k < 7; k++) Rod(c, X0(206 + k * 17), 84 + Hash(k, 1, 5) * 12, -g * (12 + Hash(k, 2, 5) * 30), 20 + Hash(k, 3, 5) * 28, Scrap[5]); }
        for (int k = 0; k < 13; k++) { double a = (k / 12.0 - .5) * 2, x = Mid + a * 330 + (Hash(k, 1, 7) - .5) * 20; if (Math.Abs(x - Mid) < 200) continue; Pt p = new(x, 3); for (int j = 0; j < 5; j++) { Pt q = p + new Pt(Math.Sign(x - Mid) * (7 + 9 * Hash(k, j, 9)), 1 + 7 * Hash(k, j, 10)); if (c.Get((int)q.X, (int)q.Y).A == 0) break; c.Limb(p, q, 1.5, 1, Pitch); if (j < 2) c.Line(p + new Pt(0, 1), q + new Pt(0, 1), Flame[4 - j]); p = q; } }
        for (int k = 0; k < 60; k++) { double x = Mid + (Hash(k, 1, 11) - .5) * 620, y = 8 + Hash(k, 2, 11) * 84; if (c.Get((int)x, (int)y).A < 255) continue; c.Rect((int)x, (int)y, k % 4 == 0 ? 2 : 1, 1, k % 5 == 0 ? Sludge[5] : Flame[4 + k % 3]); if (k % 9 == 0) Glow(c, x, y, 16, 12, Flame[4], .6); } foreach (int g in new[] { -1, 1 }) { Glow(c, Mid + g * 232, 60, 80, 60, Flame[4], .32); Glow(c, Mid + g * 200, 116, 60, 50, Sludge[5], .3); }
        for (int y = TopH - 4; y < TopH; y++) for (int x = 0; x < W; x++) c.Px[y * W + x] = t.Px[(H - TopH + y) * W + x]; for (int y = 64; y < TopH; y++) for (int x = 0; x < W; x++) if (c.Px[y * W + x].A < 255) c.Px[y * W + x] = t.Px[(H - TopH + y) * W + x]; return c;
        static double Soft2(double v) => Math.Clamp(v, 0, 1);
    }

    static readonly Action<PixelCanvas, int>[] PunkBits = {
        (c, _) => c.Poly(new Pt[] { new(6, 16), new(28, 6), new(43, 20), new(36, 40), new(14, 38) }, (x, y) => y < 22 - (x - 24) * .1 ? Plaster[5] : Plaster[3]), (c, _) => c.Poly(new Pt[] { new(8, 18), new(36, 10), new(41, 26), new(13, 35) }, (x, y) => y < 20 - (x - 8) * .28 + 6 ? Brick[6] : Brick[4]),
        (c, _) => { Pipe(c, new(9, 37), new(37, 13), 7, .55, 3); c.Ellipse(new(38, 12), 5, 7, Scrap[6], 40); c.Ellipse(new(38.5, 11.5), 3, 5, Ink, 40); }, (c, _) => { c.Limb(new(6, 38), new(22, 20), 2, 2, Scrap[5]); c.Limb(new(22, 20), new(42, 12), 2, 1.5, Scrap[6]); c.Limb(new(12, 10), new(34, 40), 1.6, 1.6, Tin[5]); },
        (c, _) => { c.Ellipse(new(24, 24), 18, 13, (u, v) => u * u + v * v > .72 ? Tin[6] : Tin[3], 24); for (int k = -2; k < 3; k++) c.Limb(new(16 + k * 5, 19 + k * 3), new(22 + k * 5, 31 + k * 2), 1, 1, Ink); }, (c, _) => c.Poly(new Pt[] { new(4, 24), new(20, 9), new(44, 14), new(38, 32), new(18, 40) }, (x, y) => x + y < 40 ? Plaster[6] : (x / 6 + y / 6) % 5 == 0 ? Scrap[5] : Plaster[4]) };

    /// <summary>Old well shaft between the sewer and the concert: brick rings, rungs, his own arrows, everything dripping with sludge.</summary>
    static Plan PunkBlast() => new("punk_blast", "punk_pit", "punk_sewer", () =>
    {
        var t = Fill((x, y) => Inner(x) ? Bricks(x + (int)(0), y, .4 - Math.Pow(Math.Abs(x - Mid) / 300.0, 2) * .1, 61, .14, 30, 12) : Bricks(x, y, .52, 23, .3, 20, 10));
        var p = new PixelCanvas(W, H); CircleA(p, Mid, 178, 74, Straw, 9, .13); foreach (int y in new[] { 432, 516, 600 }) foreach (int g in new[] { -1, 1 }) p.Limb(new(Mid, y - 34), new(Mid + g * 92, y + 26), 7, 6, Toxic); Paint(t, p, .55, .62); Hush(t, C("07120E"), .3); foreach (int g in new[] { -1, 1 }) Shine(t, Mid + g * 270, 360, 130, 420, Sludge[4], .34); Corner(t, Pitch, Sludge[5]);
        Rgba Ring(int x, int j) { bool w = !Inner(x); if (j < 3) return w ? Plaster[7] : Plaster[5]; if (j > 21) return Ink; return Pick(Plaster, (w ? .52 : .38) - j * .008 + (Wrap(x + 7, 80) < 3 ? -.25 : 0), x, j, .2); }
        foreach (int y in new[] { -12, 348 }) Floor(t, y, 24, Ring, Pitch); for (int k = 0; k < 2; k++) { int y = 168 + k * 360; Floor(t, y, 14, (x, j) => Inner(x) ? (j < 2 ? Scrap[5] : j > 11 ? Ink : Scrap[3]) : (j < 2 ? Scrap[6] : j > 11 ? Ink : Scrap[4]), Pitch, 14); }
        // rungs, drains, slime
        for (int y = 6; y < H; y += 40) foreach (int x in new[] { 218, 718 }) { t.Rect(x, y, 24, 5, Ink); t.Rect(x, y, 24, 3, Tin[6]); t.Rect(x, y, 3, 9, Tin[4]); t.Rect(x + 21, y, 3, 9, Tin[4]); }
        var lamp = Art(44, 30, c => { c.Rect(0, 0, 44, 6, Tin[5]); c.Rect(4, 6, 36, 14, Sludge[6]); c.Rect(8, 8, 28, 7, C("D8FFD0")); foreach (int x in new[] { 4, 15, 26, 38 }) c.Rect(x, 6, 2, 16, Tin[3]); }); foreach (int y in new[] { 70, 250, 430, 610 }) foreach (int g in new[] { -1, 1 }) { int x = Mid + g * 200; Stamp(t, lamp, x - 22, y); Shine(t, x, y + 12, 96, 66, Sludge[6], .42); }
        for (int k = 0; k < 26; k++) { int x = (int)(Hash(k, 1, 8) * W), y = new[] { 12, 372, 182, 542 }[k % 4], len = 24 + (int)(Hash(k, 2, 8) * 84), w = 4 + (int)(Hash(k, 3, 8) * 7); if (Math.Abs(x - Mid) < 170) len /= 2; for (int j = 0; j < len; j++) { int ww = j > len - w ? (int)Math.Sqrt(w * w - Math.Pow(j - len + w, 2)) : w; t.Rect(x - ww / 2, Wy(y + j), ww, 1, Inner(x) ? Sludge[3] : Sludge[4]); t.Set(x - ww / 2, Wy(y + j), Inner(x) ? Sludge[4] : Sludge[5]); } } return t;
    }, new(Slabby, C("D4CDA8"), C("E8F4DC"), .42, 24, 31, c => { Bent(c, 36, 7, 9, Scrap[5]); foreach (int g in new[] { -1, 1 }) { Shard(c, Mid + g * 246, 46, 80, 26, g * -26, (x, y) => Pick(Plaster, .42, x, y, .2), Bill[5]); } }),
       new((x, d, v) => Bricks(x, d, .46, 41, .1, 16, 8), Sludge[5], Sludge[5], .5, 16, 22, c => Bent(c, 96, 12, 8, Scrap[5], 28)), PunkBits, (c, f, t) =>
    {   // geyser with a manhole cover on it
        const double cx = VW / 2.0; for (int y = Deck + 16; y < VH; y++) { double v = (y - Deck - 16) / 96.0, hw = 74 + 70 * Math.Pow(1 - v, 3) + 4 * Math.Sin(v * 7 + t * Tau); for (int x = (int)(cx - hw); x < cx + hw; x++) { double e = Math.Abs(x + .5 - cx) / hw, n = Noise(x / 7.0, v * 3 + t * 3, 4, 0, 3), a = v < .6 ? 1 : 1 - (v - .6) / .4; if (e > .84 + n * .22) continue; a = Rust.Step(a - (v > .6 ? (1 - n) * .3 : 0), x, y, 6); if (a <= 0) continue; var q = e > .8 ? Sludge[4] : n > .74 ? Sludge[7] : n > .56 ? Sludge[6] : n > .32 ? Sludge[5] : Sludge[4]; c.Set(x, y, q.WithAlpha((byte)(255 * a))); } }
        foreach (int g in new[] { -1, 1 }) { double Arc(double a) => Deck + 20 + 50 * a * a; for (int i = 0; i < 92; i++) { double a = i / 92.0; int x = (int)(cx + g * (96 + i)); double y = Arc(a) + 1.5 * Math.Sin(i / 9.0 - t * Tau), h = 15 * (1 - a * .75); for (int j = 0; j < h; j++) c.Set(x, (int)y + j, j < 2 ? Sludge[6] : Noise(i / 9.0 - t * 4, j / 5.0, 6, 4) > .6 ? Sludge[6] : Sludge[4]); } for (int k = 0; k < 6; k++) { double a = Frac(t + k / 6.0), x = cx + g * (150 + Hash(k, 1, 3) * 36), y = Deck + 44 + a * 60; c.Ellipse(new(x, y), 3.4 - a * 2, 4 - a * 2, Sludge[5]); } }
        c.Shade(16, Deck, VW - 17, Deck + 19, (x, y) => { double u = (x + .5 - cx) / 176, j = y - Deck; if (j < 3) return j == 0 ? Tin[7] : Tin[6]; double lim = 1 - Math.Pow(j / 20.0, 3) * .22; if (Math.Abs(u) > lim) return Rgba.Clear; if (j > 16) return Ink; return Wrap(x, 24) < 5 ? Tin[2] : j < 6 ? Tin[5] : j > 12 ? Scrap[4] : Tin[4]; }); c.Shade((int)cx - 22, Deck + 5, (int)cx + 22, Deck + 14, (x, y) => Wrap(x - y, 10) < 5 ? Straw : Ink);
    });
}

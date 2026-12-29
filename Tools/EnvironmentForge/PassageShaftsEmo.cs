using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Emo;
namespace EnvironmentForge;

public static partial class PassageShafts
{
    static readonly Rgba[] TowerStone = Ramp("0C0B15 151424 201F34 2E2D48 40405E 565878 747A98 A4AAC4"), Plume = Ramp("07070C 100E18 1A1626 2B2240 423359 6B4C7F A78BFF D8D4E6");
    static Rgba Curved(int x, int y, double tone, int seed) { double u = (x - Mid) / 300.0, s = Math.Asin(Math.Clamp(u, -1, 1)) * 380; return Blocks((int)s + 2000, y, tone - .16 * u * u, seed, TowerStone, 36, 18); }

    /// <summary>Up through the bell tower: a winding stair along the round wall, slits full of moonlight, and a storm of black feathers going the same way.</summary>
    static Plan OwlUpdraft() => new("owl_updraft", "owl_belfry", "owl_roof", () =>
    {
        var t = Fill((x, y) => Inner(x) ? Curved(x, (y + 7) % H, .36, 3) : Blocks(x, (y + 7) % H, .46, 8, TowerStone, 34, 18));
        for (int k = 0; k < 2; k++)
        {   // moonlit slits between the turns of the stair
            foreach (var (x, y) in new[] { (330, 86), (610, 168) }) { var slit = Art(64, 124, c => c.Shade(0, 0, 63, 123, (a, b) => { double d = Emo.Arch(a - 31.5, b - 36, 15); return d > 8 || b > 116 ? Rgba.Clear : b > 108 ? Pick(TowerStone, b == 109 ? .8 : .5, a, b) : d > 0 ? Pick(TowerStone, .56 + (d > 6 ? .16 : d < 2 ? -.24 : 0), a, b, .3) : Math.Abs(a - 31.5) < 1.4 || b % 26 < 2 ? TowerStone[1] : Pick(Ramp("3A3A62 5A5E90 8088B4 A8B0D4"), .75 - b / 160.0 + (Fbm(a / 9.0, b / 14.0, 4, 2) - .5) * .4, a, b, .6); })); Stamp(t, slit, x, k * 360 + y); Shine(t, x + 32, k * 360 + y + 56, 100, 100, C("A8B0D8"), .4); }
        }
        // the stair: back half of the spiral, two turns in one tile
        for (int k = 0; k < 2; k++) for (int x = FaceL; x < FaceR; x++) { int st = (x - FaceL) / 25; double u = (x - Mid) / 300.0; int y = k * 360 + 326 - st * 7; for (int j = 0; j < 58; j++) { int a = (x - FaceL) % 25; var q = j < 2 ? TowerStone[6] : j < 8 ? Pick(TowerStone, .62 - u * u * .2 + (a == 0 ? .16 : 0), x, j, .3) : j < 10 ? Ink : j < 30 ? Pick(TowerStone, .4 - u * u * .16 - j * .005, x, j, .4) : Rgba.Lerp(t.Get(x, Wy(y + j)), Ink, Rust.Step(.72 * (1 - (j - 30) / 28.0), x, j, 5)); t.Set(x, Wy(y + j), q); } if ((x - FaceL) % 25 == 12) { for (int j = 1; j < 34; j++) t.Set(x, Wy(y - j), Iron[4]); } for (int j = 0; j < 3; j++) t.Set(x, Wy(y - 34 + (int)(((x - FaceL) % 25 - 12) * -.28) + j), j == 0 ? Iron[6] : Iron[3]); }
        Hush(t, C("1C1A30"), .3); Corner(t, Ink, TowerStone[7]);
        foreach (var (x, y) in new[] { (232, 210), (728, 34), (232, 570), (728, 394) }) { var nook = Art(44, 40, c => { c.Rect(6, 34, 32, 4, TowerStone[6]); c.Rect(8, 38, 28, 2, TowerStone[2]); for (int k = 0; k < 4; k++) { int h = 8 + (int)(Hash(k, x, 4) * 12); Candle(c, 9 + k * 7, 34, 4, h, k + x, .9); Flame(c, 11 + k * 7, 32 - h, .8, .2 * k, .3); } }); Stamp(t, nook, x - 22, y); Shine(t, x, y + 18, 84, 66, Wax[4], .46); }
        for (int k = 0; k < 46; k++) { double x = 190 + Hash(k, 1, 5) * 580, y = Hash(k, 2, 5) * H, s = 7 + 9 * Hash(k, 3, 5), deg = -70 + (Hash(k, 4, 5) - .5) * 80; foreach (int o in new[] { -H, 0, H }) Feather(t, x, y + o, s, deg, Plume[1], Plume[2], Plume[5]); }
        // long curls of wind that everything rides on
        for (int k = 0; k < 9; k++) { double y0 = k * 80, a = Hash(k, 1, 8); for (int i = 0; i < 420; i++) { double v = i / 420.0, x = Mid + Math.Sin((v * .9 + a) * Tau) * (230 + 30 * Hash(k, 2, 8)), y = y0 + v * 150, w = Math.Sin(v * Math.PI); int idx = Wy((int)y) * W + (int)x; t.Px[idx] = Rgba.Lerp(t.Px[idx], Haze[6], .5 * w); } } return t;
    }, new((x, d, v) => v < .45 ? Pick(Timber, .62 + (Wrap(x, 58) < 2 ? -.4 : 0) + (Noise(x / 12.0, d / 1.8, 4) - .5) * .26, x, d, .3) : v < .52 ? Ink : Blocks(x, d, .46, 7, TowerStone, 26, 10), C("DCC4A8"), C("A8B0D8"), .34, 20, 51, c => { foreach (int g in new[] { -1, 1 }) for (int k = 0; k < 6; k++) { double x = Mid + g * (222 + k * 30), y = 26 + Hash(k, g + 2, 4) * 12; c.Limb(new(x, y), new(x - g * (22 + Hash(k, 4, 4) * 26), y - 18 + Hash(k, 5, 4) * 16), 4, .8, (t, s) => Timber[s < 0 ? 5 : 3]); } Plumes(c, 30, 16, 6); }),
       new((x, d, v) => { double f = Frac((x + d * 1.4) / 17.0 + Noise(x / 30.0, 1, 5)); return f < .1 ? Plume[5] : Pick(Plume, .12 + f * .34 - v * .1, x, d, .3); }, Plume[6], Rose, .34, 26, 52, c => { for (int k = 0; k < 40; k++) { double x = 60 + k * 21.6 + Hash(k, 1, 3) * 10, y = Eave(x) + 6 + Hash(k, 2, 3) * 10, s = 9 + 8 * Hash(k, 3, 3); if (y + s > 152) y = 150 - s; Feather(c, x, y, s, 90 + (Hash(k, 4, 3) - .5) * 90, Plume[1], Plume[k % 3 == 0 ? 4 : 3], Plume[6]); } }), UpdraftBits, (c, f, t) =>
    {   // a whirl of black feathers, thick enough to stand on
        const double cx = VW / 2.0; Rgba Whirl(int x, int j, double hw) { double u = (x + .5 - cx) / hw, a = Math.Asin(Math.Clamp(u, -1, 1)) / Math.PI, w = Frac(a * 3 + j / 34.0 - t), n = Noise(x / 5.0, j / 3.0, 4); return w < .07 ? Plume[6] : w < .13 ? Plume[5] : Pick(Plume, .36 - w * .3 + n * .16 - Math.Abs(u) * .1, x, j, .3); }
        for (int j = 0; j < 108; j++) { double v = j / 108.0, hw = 176 * Math.Pow(1 - v, 1.5) + 16 * (1 - v) * Math.Sin(v * 5 + t * Tau) * v + 7; if (j < 10) hw = 176; for (int x = (int)Math.Ceiling(cx - hw); x < cx + hw; x++) { double e = Math.Abs(x + .5 - cx) / hw; if (j > 9 && e > .82 + .22 * Noise(x / 3.0 + t * 0, j / 4.0, 6)) continue; if (v > .74 && Hash(x / 2, j / 2 + f * 7, 3) < (v - .74) * 3.4) continue; c.Set(x, Deck + j, Whirl(x, j, hw)); } }
        for (int k = 0; k < 40; k++) { double a = Frac(Hash(k, 1, 6) + t), v = .1 + .8 * Hash(k, 2, 6), hw = 176 * Math.Pow(1 - v, 1.5) + 12, x = cx + Math.Cos(a * Tau) * hw, y = Deck + 6 + v * 88; if (y < Deck + 14) y = Deck + 14; Feather(c, Math.Clamp(x, 14, VW - 15), y, 7 + 6 * Hash(k, 3, 6), a * 360 * (k % 2 == 0 ? 1 : -1) + 40, Plume[1], Plume[k % 3 == 0 ? 4 : 3], Plume[k % 2 == 0 ? 6 : 5]); }
        for (int y = 0; y < Deck; y++) for (int x = 0; x < VW; x++) c.Erase(x, y); for (int k = 0; k < 7; k++) { double a = Frac(t + Hash(k, 1, 9)), x = 20 + k * 57; c.Shade((int)x - 1, (int)(Deck - 8 - a * 30), (int)x, (int)(Deck - 4 - a * 30), (_, _) => Plume[5].WithAlpha((byte)(150 * (1 - a)))); }
        for (int x = RaftL; x <= RaftR; x++) { c.Set(x, Deck, Plume[7]); c.Set(x, Deck + 1, Plume[6]); c.Set(x, Deck + 2, Plume[4]); }
    });
    /// <summary>Feathers that stick to a broken rim, outside the middle.</summary>
    static void Plumes(PixelCanvas c, double y, int n, int seed) { for (int k = 0; k < n; k++) { double x = 170 + k * 620.0 / n + Hash(k, 1, seed) * 16; if (Math.Abs(x - Mid) < 215) continue; Feather(c, x, y + Hash(k, 2, seed) * 20, 10 + 6 * Hash(k, 3, seed), -90 + (Hash(k, 4, seed) - .5) * 80, Plume[1], Plume[3], Plume[6]); } }

    static readonly Action<PixelCanvas, int>[] UpdraftBits = {
        (c, _) => Feather(c, 25, 24, 18, -34, Plume[2], Plume[4], Plume[7]), (c, _) => Page(c, 14, 10, 20, 27, 5), (c, _) => Feather(c, 24, 25, 17, 48, Plume[1], Plume[3], Plume[6]),
        (c, _) => c.Poly(new Pt[] { new(7, 18), new(27, 7), new(42, 21), new(33, 40), new(12, 36) }, (x, y) => y < 21 - (x - 24) * .1 ? TowerStone[6] : x > 31 ? TowerStone[2] : TowerStone[4]), (c, _) => c.Limb(new(7, 38), new(41, 10), 4.4, 1, (t, s) => Timber[s < -.2 ? 6 : 4]), (c, _) => { Feather(c, 21, 19, 14, 10, Plume[2], Plume[4], Plume[6]); Feather(c, 29, 31, 13, -60, Plume[1], Plume[3], Plume[7]); } };

    /// <summary>The great bell went first: floor after floor of the tower is smashed through the middle, only the stumps are left at the walls.</summary>
    static Plan OwlToll() => new("owl_toll", "owl_belfry", "owl_nave", () =>
    {
        var t = Fill((x, y) => { if (!Inner(x)) return Blocks(x, y, .46, 12, TowerStone, 34, 18); double u = Math.Abs(x - Mid) / 300.0; return Curved(x, y, .33 + .05 * u, 21); });
        // cracks and dents where the bell hit the wall
        foreach (var (x, y, r) in new[] { (360, 150, 34.0), (640, 390, 42.0), (380, 640, 36.0) }) foreach (int o in new[] { -H, 0, H }) { t.Shade((int)(x - r - 6), (int)(y + o - r), (int)(x + r + 6), (int)(y + o + r), (a, b) => { double d = Math.Sqrt(Math.Pow(a - x, 2) + Math.Pow((b - y - o) * 1.2, 2)) + (Noise(a / 5.0, (b - o) / 5.0, 6) - .5) * 16; return d > r ? Rgba.Clear : d > r - 3 ? TowerStone[5] : Rock(a, b - o, 9, 4) is var q && q < 0 ? TowerStone[0] : Pick(TowerStone, q * .5, a, b, .3); }); for (int k = 0; k < 7; k++) { double an = k / 7.0 * Tau + Hash(k, x, 3); Pt p = new(x + Math.Cos(an) * r * .9, y + o + Math.Sin(an) * r * .7); for (int j = 0; j < 4; j++) { Pt n = p + new Pt(Math.Cos(an + (Hash(j, k, 4) - .5) * 1.6), Math.Sin(an + (Hash(j, k, 5) - .5) * 1.6)) * 13; t.Line(p, n, TowerStone[0]); t.Line(p + new Pt(0, 1), n + new Pt(0, 1), TowerStone[5]); p = n; } } }
        foreach (var (x, y) in new[] { (478, 60), (478, 540) }) { var slit = Art(58, 110, c => c.Shade(0, 0, 57, 109, (a, b) => { double d = Emo.Arch(a - 28.5, b - 34, 14); return d > 7 || b > 104 ? Rgba.Clear : b > 97 ? TowerStone[5] : d > 0 ? Pick(TowerStone, .54 + (d < 2 ? -.24 : 0), a, b, .3) : b % 12 < 4 ? TowerStone[2] : Pick(Ramp("3A3A62 5A5E90 8088B4"), .6 - b / 200.0, a, b, .6); })); Stamp(t, slit, x - 29, y); Shine(t, x, y + 50, 110, 100, C("A8B0D8"), .36); }
        Hush(t, C("1A1A2E"), .3); Corner(t, Ink, TowerStone[7]);
        // stumps of three floors, one of them exactly on the seam
        foreach (var (y, s) in new[] { (-16, 3), (224, 7), (464, 11) }) for (int g = 0; g < 2; g++) for (int k = 0; k < 480; k++)
        {
            int x = g == 0 ? k : W - 1 - k; int jj = y + 0; for (int j = 0; j < 46; j++)
            {
                int board = j / 7; double reach = j < 7 ? 330 + 46 * Hash(1, s + g, 3) : j < 13 ? 312 + 30 * Hash(2, s + g, 3) : 268 + 60 * Hash(3 + (j - 13) / 11, s + g, 4); reach += (Noise(j / 1.6, s + g * 5, 6) - .5) * 34; if (k > reach || j > 13 && k > FaceL && Wrap(k - FaceL, 74) > 20) { if (j > 12 && j < 40 && k > 100 && k < reach + 10) { int i = Wy(jj + j) * W + x; t.Px[i] = Rgba.Lerp(t.Px[i], Ink, Rust.Step(.6 * (1 - (j - 12) / 28.0), x, j, 4)); } continue; }
                bool end = k > reach - 3; double tone = j < 2 ? .9 : j < 7 ? .62 : j < 13 ? .44 : .5 - (j - 13) * .008; if (k < FaceL) { t.Set(x, Wy(jj + j), j < 2 ? TowerStone[7] : j < 18 ? Pick(TowerStone, .62 - j * .012 + (Wrap(k, 44) < 2 ? -.3 : 0), x, j, .3) : t.Get(x, Wy(jj + j))); continue; }
                t.Set(x, Wy(jj + j), end ? Timber[6] : j is 7 or 12 ? Timber[0] : Pick(Timber, tone + (Noise(x / 15.0, j / 1.7, s) - .5) * .28 + (j < 7 && Wrap(k, 61) < 2 ? -.4 : 0), x, j, .3));
            }
        }
        // torn ropes, still swinging pieces of beam
        foreach (var (x, y, l) in new[] { (262, -4, 190), (694, 236, 210), (300, 476, 170), (742, 476, 120), (222, 236, 130) }) for (int j = 0; j < l; j++) { int a = (int)(x + Math.Sin(j / 40.0) * 5); t.Rect(a, Wy(y + 40 + j), 3, 1, (j + a) % 6 < 2 ? Bronze[2] : Bronze[4]); if (j > l - 7) t.Rect(a - 2, Wy(y + 40 + j), 7, 1, Bronze[3]); } return t;
    }, new((x, d, v) => v < .42 ? Pick(Timber, .66 + (Wrap(x, 58) < 2 ? -.4 : 0) + (Noise(x / 12.0, d / 1.8, 4) - .5) * .26, x, d, .3) : v < .5 ? Ink : Pick(Timber, .4 + (Wrap(x, 74) < 3 ? -.3 : 0), x, d, .3), C("DCC4A8"), C("A8B0D8"), .3, 22, 61, c => { foreach (int g in new[] { -1, 1 }) for (int k = 0; k < 8; k++) { double x = Mid + g * (214 + k * 24), y = 38 + Hash(k, g + 2, 4) * 16; c.Limb(new(x, y), new(x - g * (24 + Hash(k, 4, 4) * 34), y + 10 + Hash(k, 5, 4) * 36), 5, .8, (t, s) => Timber[s < 0 ? 6 : 3]); } }),
       new((x, d, v) => Blocks(x, d + 200, .5, 41, Ramp("0D0B14 171423 252036 372F4C 4C4262 685C7C 8C809C B8AEC0"), 30, 13), C("E8D8C0"), Wax[4], .34, 20, 62, c => { for (int k = 0; k < 9; k++) { double x = 150 + (k + .5) * 660 / 9; if (Math.Abs(x - Mid) < 120) continue; double y = Eave(x) - 4; c.Limb(new(x, y), new(x + (x < Mid ? 1 : -1) * 16, Math.Min(150, y + 26 + Hash(k, 1, 4) * 16)), 3.6, .8, (t, s) => Timber[s < 0 ? 5 : 3]); } }), TollBits, null,
       c => Bell(c, 96, 13, 2.32, 0, 7, 0, true));
    static readonly Action<PixelCanvas, int>[] TollBits = {
        (c, _) => c.Limb(new(6, 39), new(42, 9), 5, 1, (t, s) => Timber[s < -.2 ? 6 : 4]), (c, _) => c.Poly(new Pt[] { new(8, 18), new(36, 10), new(41, 26), new(13, 35) }, (x, y) => y < 26 - (x - 8) * .28 ? TowerStone[7] : TowerStone[4]), (c, _) => { Pt p = new(8, 14); for (int k = 1; k < 26; k++) { Pt q = new(8 + k * 1.25, 14 + Math.Sin(k * .42) * 9 + k * .5); c.Limb(p, q, 1.9, 1.9, k % 3 == 0 ? Bronze[2] : Bronze[4]); p = q; } },
        (c, _) => c.Poly(new Pt[] { new(6, 16), new(28, 6), new(43, 20), new(36, 40), new(14, 38) }, (x, y) => y < 22 - (x - 24) * .1 ? TowerStone[6] : TowerStone[3]), (c, _) => { c.Poly(new Pt[] { new(5, 26), new(38, 12), new(43, 20), new(12, 36) }, (x, y) => Wrap(x * 2 + y * 5, 17) < 3 ? Timber[2] : Timber[5]); c.Set(12, 28, Iron[6]); c.Set(37, 17, Iron[6]); }, (c, _) => { c.Limb(new(10, 34), new(26, 20), 2.6, 2.6, Iron[4]); c.Limb(new(26, 20), new(39, 24), 2.6, 1.6, Iron[5]); c.Ellipse(new(10, 34), 5, 5, (u, v) => u * u + v * v > .3 ? Iron[6] : Rgba.Clear); } };
}

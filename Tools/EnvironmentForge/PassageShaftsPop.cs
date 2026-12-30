using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

public static partial class PassageShafts
{
    [System.Runtime.CompilerServices.ModuleInitializer] internal static void RegisterPop() { foreach (var make in new Func<Plan>[] { PopDrop, PopLift }) { var p = make; string id = p == PopDrop ? "pop_drop" : "pop_lift"; Passages.Add(id, (root, prev) => Make(p(), root, prev)); } }
    static readonly Rgba[] PopPaper = { Pop.Gold, Pop.Rose, Pop.Blush, Pop.Aqua, C("FFFFFF"), C("B070FF") };
    /// <summary>Small bright things in the air, drawn over the seam.</summary>
    static void PopConfetti(PixelCanvas t, int n, int seed, double keep)
    {
        for (int k = 0; k < n; k++) { double x = 190 + Hash(k, 1, seed) * 580, y = Hash(k, 2, seed) * H, s = 4 + 4 * Hash(k, 3, seed), a = Hash(k, 4, seed) * 180, side = Math.Abs(x - Mid) / 300; var q = Pop.Dim(PopPaper[k % PopPaper.Length], keep * (.55 + .45 * side), Pop.Navy[2]); foreach (int o in new[] { -H, 0, H }) if (k % 3 == 0) t.Shade((int)(x - s), (int)(y + o - s), (int)(x + s), (int)(y + o + s), (i, j) => Pop.Star(i + .5 - x, j + .5 - y - o, .46, a) < s ? q : Rgba.Clear); else { Pt d = new Pt(s * .7, 0).Rotate(a), e = new(-d.Y * .5, d.X * .5), c = new(x, y + o); t.Poly(new[] { c - d - e, c + d - e, c + d + e, c - d + e }, q); } }
    }

    /// <summary>Down behind the studio floor: a well of old and new screens, and she is on every one of them.</summary>
    static Plan PopDrop() => new("pop_drop", "pop_studio", "pop_floor", () =>
    {
        var t = Fill((x, y) =>
        {
            if (Inner(x)) return Pick(Pop.Navy, .1 + (Hash(x, y, 3) - .5) * .04, x, y, .3); int f = -Face(x), k = Wrap(y + 40, 90), a = Wrap(x < Mid ? x : W - 1 - x, 60);   // racks full of machines
            if (k < 5) return Pick(Pop.Steel, .62 - k * .09, x, y, .3); if (a < 4) return Pick(Pop.Steel, .5 - a * .05, x, y, .3); if (k is > 14 and < 80 && a is > 10 and < 54) { int r = (k - 15) % 13; if (r == 0) return Pop.Navy[4]; if (r is 5 or 6 && Hash((a - 10) / 6, (y + 40) / 13 % 55, 4) > .55 && (a - 10) % 6 < 3) return Pop.Dim(Pop.Split[(int)(Hash((a - 10) / 6, (y + 40) / 13 % 55, 5) * 7)], .7, Pop.Navy[2]); return Pick(Pop.Navy, .3 - r * .008, x, y, .3); } return Pop.Navy[1];
        });
        static int Wrap(int a, int m) => Pop.Wrap(a, m);
        void Screen(int x, int y, int w, int h, int kind, int seed)
        {
            var s = Art(w, h, c =>
            {
                c.Shade(0, 0, w - 1, h - 1, (a, b) => { int e = Math.Min(Math.Min(a, w - 1 - a), Math.Min(b, h - 1 - b)); return e == 0 ? Pop.Ink : e < 5 ? Pick(Pop.Steel, b < 5 ? .62 : a < 5 ? .5 : .3, a, b, .2) : e == 5 ? Pop.Ink : Pick(seed % 3 == 0 ? Pop.Violet : Pop.Navy, .36 - b / (double)h * .14, a, b, .5); }); var o = new PixelCanvas(w - 12, h - 12); int ow = o.Width, oh = o.Height;
                if (kind < 5) { var pose = (Diva.Pose)kind; double z = kind == 2 ? oh * 1.35 : oh * .96; Diva.Put(o, pose, ow / 2.0, kind == 2 ? oh * 1.28 : oh - 1, z, Diva.Real, seed % 2 == 1); } else if (kind == 5) Pop.Gem(o, ow / 2.0, oh / 2.0 + 2, oh * .42, 0, Pop.Gilt, .56); else if (kind == 6) for (int k = 0; k < 7; k++) o.Rect(k * ow / 7, 0, ow / 7 + 1, oh, Pop.Split[k]); else for (int k = 0; k < 160; k++) o.Rect((int)(Hash(k, 1, seed) * ow), (int)(Hash(k, 2, seed) * oh), 5, 1, Pop.Steel[2 + k % 3]);
                for (int i = 0; i < o.Px.Length; i++) if (o.Px[i].A > 0) c.Set(6 + i % ow, 6 + i / ow, Rgba.Lerp(Pop.Navy[2], o.Px[i], i / ow % 3 == 2 ? .34 : .5)); for (int b = 6; b < h - 6; b++) for (int a = 6; a < w - 6; a++) if (Wrap(a + b, w) < w / 9) Pop.Mix(c, a, b, Pop.Ice, .1);
            }); Stamp(t, s, x, y);
        }
        int n = 0; foreach (var (x, y, w, h, k) in new[] { (186, 10, 146, 112, 0), (338, 22, 104, 84, 5), (448, 6, 196, 150, 2), (650, 18, 124, 96, 4), (190, 130, 118, 92, 6), (314, 114, 128, 128, 1), (650, 122, 126, 128, 3), (450, 164, 94, 78, 7), (550, 164, 94, 78, 5), (186, 230, 190, 146, 2), (382, 250, 120, 116, 4), (508, 250, 136, 104, 0), (650, 258, 122, 94, 6), (190, 384, 110, 118, 1), (306, 384, 150, 116, 3), (462, 374, 110, 90, 5), (578, 362, 196, 150, 2), (462, 472, 110, 84, 7), (186, 510, 124, 96, 0), (316, 508, 140, 108, 4), (462, 564, 120, 134, 1), (588, 520, 186, 112, 0), (186, 614, 124, 96, 5), (316, 624, 140, 92, 6), (588, 640, 90, 72, 7), (684, 640, 90, 72, 3) }) Screen(x, y, w, h, k, n++);
        // bundles of cable run down in front of them
        foreach (var (x, a, th) in new[] { (232, 14.0, 5), (246, 9, 3), (640, 12, 4), (716, 16, 6), (728, 10, 3), (346, 8, 3) }) for (int y = 0; y < H; y++) { int px = (int)(x + Math.Sin(y / (double)H * Tau) * a + Math.Sin(y / (double)H * Tau * 3 + x) * 3); for (int i = 0; i < th; i++) t.Set(px + i, y, i == 0 ? Pop.Navy[5] : Pop.Navy[1]); }
        Hush(t, C("12164A"), .42); Corner(t, Pop.Ink, Pop.Steel[6]); foreach (var (x, y, q) in new[] { (190, 90, Pop.Blue), (768, 270, Pop.Rose), (190, 450, C("B070FF")), (768, 630, Pop.Blue) }) Shine(t, x, y, 90, 110, q, .4); PopConfetti(t, 60, 5, .85); return t;
    }, new((x, d, v) => v < .3 ? Pick(Pop.Steel, .66 - (Pop.Wrap(x, 64) < 3 ? .5 : 0), x, d, .3) : v < .4 ? Pop.Ink : Pick(Pop.Navy, .34 + (Pop.Wrap(x + d, 32) < 4 ? .2 : 0), x, d, .3), Pop.Lip, C("C8A8FF"), .3, 18, 71, c => { foreach (int g in new[] { -1, 1 }) for (int k = 0; k < 6; k++) Rod(c, Mid + g * (216 + k * 30), 30 + Hash(k, g + 2, 4) * 14, -g * 14 + (Hash(k, 4, 4) - .5) * 20, 22 + Hash(k, 3, 4) * 22, k % 2 == 0 ? Pop.Steel[5] : Pop.Blue, 1.4); }),
       new((x, d, v) => v < .4 ? Pick(Pop.Violet, .56, x, d, .3) : Pick(Pop.Steel, .4 + (Pop.Wrap(x, 40) < 3 ? -.3 : 0), x, d, .3), Pop.Steel[6], Pop.Blue, .3, 20, 72, c => { for (int k = 0; k < 9; k++) { double x = 150 + (k + .5) * 660 / 9; if (Math.Abs(x - Mid) < 110) continue; double y = Eave(x) - 6; Rod(c, x, y, x < Mid ? 9 : -9, Math.Min(34, 148 - y), k % 2 == 0 ? Pop.Steel[5] : Pop.Rose, 1.3); } }), PopBits, null,
       c => { Pop.Gem(c, 96, 104, 84, 0, Pop.Steel, .62); Pop.Neon(c, 96, 104, 52, 0, C("FFF4C0"), Pop.Gold, 1.6, 7, 130); foreach (var (p, i) in Pop.Along(96, 104, 77, 0, 4)) Pop.Bulb(c, p.X, p.Y, i % 3 == 0 ? 1 : .55, Pop.Gold, 2); Diva.Put(c, Diva.Pose.Bird, 96, 134, 52, Diva.Real); c.Outline(Pop.Ink); });
    static readonly Action<PixelCanvas, int>[] PopBits = {
        (c, _) => Pop.Gem(c, 24, 25, 18, 14, Pop.Gilt, .6),
        (c, _) => { c.Poly(new Pt[] { new(6, 14), new(38, 7), new(43, 32), new(11, 40) }, (x, y) => y < 17 - (x - 6) * .2 ? Pop.Ice : Pop.Wrap(x + y, 22) < 6 ? Pop.Navy[6] : Pop.Navy[4]); },
        (c, _) => { c.Shade(8, 10, 40, 36, (x, y) => x is < 11 or > 37 || y is < 13 or > 33 ? Pop.Steel[y < 13 ? 6 : 3] : Pop.Split[(x - 11) / 4 % 7]); c.Limb(new(24, 36), new(30, 43), 1.6, 1.2, Pop.Steel[3]); },
        (c, _) => { c.Limb(new(12, 30), new(33, 18), 10, 8, (t, s) => Pop.Chrome(s, (int)(t * 20), 5)); c.Ellipse(new(36, 16), 5, 9, C("FFF4C0"), 28); },
        (c, _) => { Pt p = new(7, 14); for (int k = 1; k < 30; k++) { Pt q = new(7 + k * 1.15, 22 + Math.Sin(k * .5) * 10); c.Limb(p, q, 3, 3, k % 8 < 4 ? Pop.Pink : Pop.Blush); p = q; } },
        (c, _) => { c.Poly(new Pt[] { new(24, 5), new(42, 24), new(26, 43), new(8, 26) }, (x, y) => x < 24 ? Pop.Violet[6] : y < 24 ? Pop.Sea[5] : Pop.Violet[4]); c.Line(new(24, 5), new(26, 43), Pop.Ice); } };

    /// <summary>Up through the mast under the last stage: rings of lamps fly past, faster and faster.</summary>
    static Plan PopLift() => new("pop_lift", "pop_sky", "pop_prism", () =>
    {
        var t = Fill((x, y) =>
        {
            if (!Inner(x)) { int a = Pop.Wrap(y + (x < Mid ? x : W - 1 - x), 48), f = -Face(x); if (Pop.Wrap(y + 60, 120) < 8) return Pop.Chrome(Pop.Wrap(y + 60, 120) / 4.0 - 1, x, y, .8); return f < 16 ? Pop.Chrome((f - 8) / 8.0, x, y, .75) : a < 24 ? Pick(Pop.Violet, .3 - f * .0006, x, y, .3) : Pick(Pop.Navy, .24, x, y, .3); }
            double u = (x + .5 - Mid) / 300, an = Math.Asin(Math.Clamp(u, -1, 1)), rib = Pop.Frac(an / Math.PI * 9 + .5), e = Math.Min(rib, 1 - rib) * Math.PI / 9 * 300 * Math.Cos(an); if (e < 3.2) return Pop.Chrome((rib < .5 ? 1 : -1) * e / 3.2, x, y, .55); if (e < 5) return Pop.Ink;
            // glass between the ribs: facets, dark, a little light in each
            int cell = (int)Math.Floor(an / Math.PI * 9 + .5); double z = Pop.Frac(y / 120.0 + (cell & 1) * .5); double ln = Math.Abs(z - rib), l2 = Math.Abs(z - 1 + rib); if (Math.Min(ln, l2) < .012) return Pop.Navy[4]; int tri = (z > rib ? 1 : 0) + (z > 1 - rib ? 2 : 0); double h = Hash(cell + 9, (int)Math.Floor(Pop.Wrap(y + (cell & 1) * 60, H) / 120.0) * 4 + tri, 6); return Pick(h > .5 ? Pop.Violet : Pop.Navy, .16 + h * .2 - u * u * .08, x, y, .4);
        });
        // star rings, seen a little from below: each one is a curve of lamps with a big star in the middle
        for (int k = 0; k < 3; k++)
        {
            int y0 = 100 + k * 240; for (int x = FaceL; x < FaceR; x++) { double u = (x + .5 - Mid) / 300, b = y0 - 44 * Math.Sqrt(1 - u * u) + 44; for (int j = -17; j < 24; j++) { var q = j < -8 || j > 8 ? Rgba.Lerp(t.Get(x, Wy((int)b + j)), j > 8 ? Pop.Ink : k == 1 ? Pop.Rose : Pop.Blue, j > 8 ? .6 * (1 - (j - 8) / 16.0) : .22 * (j + 17) / 9.0) : j is -8 or 8 ? Pop.Ink : Pop.Chrome(j / 8.0, x, j, .52); t.Set(x, Wy((int)b + j), q); } }
            for (int i = 0; i < 23; i++) { double an = (i + .5) / 23 * Math.PI - Math.PI / 2, u = Math.Sin(an), b = y0 - 44 * Math.Cos(an) + 44; foreach (int o in new[] { -H, 0, H }) Pop.Bulb(t, Mid + u * 296, b + o, i % 3 == 0 ? .8 : .35, k == 1 ? Pop.Rose : Pop.Gold, 2); } foreach (int g in new[] { -1, 1 }) foreach (int o in new[] { -H, 0, H }) Pop.Gem(t, Mid + g * 252, y0 + 18 + o, 26, 0, k == 1 ? Pop.Warm : Pop.Gilt, .5);
        }
        // posters of light between the rings
        for (int k = 0; k < 3; k++) { var s = Art(120, 150, c => Diva.Line(c, new[] { Diva.Pose.Kick, Diva.Pose.Spin, Diva.Pose.Bow }[k], 60, 140, 128, Pop.Dim(Pop.Blush, .7, Pop.Navy[2]), k == 1 ? Pop.Purple : Pop.Pink, 1.3, 6, 90, k % 2 == 1, false)); Stamp(t, s, k % 2 == 0 ? 262 : 578, 150 + k * 240); }
        Hush(t, C("12123E"), .36); Corner(t, Pop.Ink, Pop.Steel[6]); foreach (int y in new[] { 120, 360, 600 }) foreach (int x in new[] { 196, 764 }) Shine(t, x, y, 100, 90, y == 360 ? Pop.Rose : Pop.Gold, .36);
        for (int k = 0; k < 44; k++) { double x = 186 + Hash(k, 1, 9) * 588, y = Hash(k, 2, 9) * H, len = 26 + 60 * Hash(k, 3, 9), side = Math.Abs(x - Mid) / 300; var q = PopPaper[k % 6]; for (int j = 0; j < len; j++) Pop.Mix(t, (int)x, Wy((int)y + j), q, (1 - j / len) * (.3 + .5 * side)); } PopConfetti(t, 30, 11, .8); return t;
    }, new((x, d, v) => v < .3 ? Pop.Chrome(v / .15 - 1, x, d, .9) : v < .38 ? Pop.Ink : Pick(Pop.Violet, .36 + (Pop.Wrap(x, 32) < 3 ? .2 : 0), x, d, .3), Pop.Lip, C("8CA8FF"), .32, 18, 81, c => { foreach (int g in new[] { -1, 1 }) for (int k = 0; k < 5; k++) Pop.Bulb(c, Mid + g * (222 + k * 34), 34 + k * 2, 1, Pop.Gold, 2); }),
       new((x, d, v) => { var (id, e) = Pop.Facet(x, d + 300, 18, 5); return e < .9 ? Pop.Ice : Pick(id % 3 == 0 ? Pop.Sea : Pop.Violet, .3 + Hash(id, 1, 3) * .4, x, d, .3); }, Pop.Ice, C("B070FF"), .34, 24, 82, c => { for (int k = 0; k < 14; k++) { double x = 100 + k * 58 + Hash(k, 1, 3) * 16; if (Math.Abs(x - Mid) < 120) continue; double y = Eave(x) - 2, h = Math.Min(150 - y, 18 + 26 * Hash(k, 2, 3)); c.Poly(new Pt[] { new(x - 7, y), new(x + 7, y), new(x + 1, y + h) }, (a, b) => a < x - 1 ? Pop.Violet[6] : a < x + 1 ? Pop.Ice : Pop.Violet[4]); } }), PopBits, (c, f, t) =>
    {   // a star of chrome, flat on top, that rides on fireworks
        const double cx = VW / 2.0; for (int k = 0; k < 170; k++) { double a = Frac(Hash(k, 1, 6) + t * (1 + k % 2)), src = (k % 3 - 1) * 92, x = cx + src + (Hash(k, 2, 6) - .5) * (14 + 44 * a), y = 104 + a * 48 - Math.Abs(src) * .12; int s = a < .5 ? 4 : 2; c.Rect((int)x, (int)y, s, s + (a < .5 ? 3 : 0), (a < .25 ? C("FFFBE0") : a < .55 ? Pop.Gold : k % 2 == 0 ? Pop.Rose : Pop.Aqua).WithAlpha((byte)(240 * (1 - a * .6)))); }
        foreach (int g in new[] { -1, 0, 1 }) { double x = cx + g * 92, y = 96 - Math.Abs(g) * 10, len = 46 + 6 * Math.Sin((t + g * .3) * Tau); c.Shade((int)x - 13, (int)y, (int)x + 13, (int)(y + len), (a, b) => { double v = (b - y) / len, u = Math.Abs(a + .5 - x) / (12 * (1 - v)); return u > 1 ? Rgba.Clear : u < .4 && v < .6 ? C("FFFFFF") : v < .5 ? C("FFE878") : Pop.Rose.WithAlpha(210); }); }
        c.Shade(RaftL, Deck, RaftR, 140, (x, y) => { double dx = (x + .5 - cx) / 2.3, dy = y + .5 - 56, n = Pop.Star(dx, dy, .52, 180) / 78; int j = y - Deck; if (j < 12) return j < 2 ? Pop.Lip : j is 2 or 11 || x == RaftL || x == RaftR ? Pop.Ink : Pop.Chrome((j - 6.5) / 4.5, x, y); if (n > 1) return Rgba.Clear; int r = Pop.Ray(dx, dy, 180); return n > .95 ? Pop.Ice : n > .84 ? Pick(Pop.Gilt, r % 2 == 0 ? .66 : .44, x, y, .2) : n > .81 ? Pop.Ink : Pick(r % 2 == 0 ? Pop.Steel : Pop.Violet, (r % 2 == 0 ? .56 : .5) - j * .001, x, y, .3); });
        for (int k = 0; k < 20; k++) Pop.Bulb(c, RaftL + 10 + k * 17.4, Deck + 7, (k + f) % 4 == 0 ? 1 : .4, Pop.Gold, 2); Pop.Gem(c, cx, 84, 17, 0, Pop.Warm, .62); for (int y = 0; y < Deck; y++) for (int x = 0; x < VW; x++) c.Erase(x, y); for (int x = 0; x < VW; x++) if (x < RaftL || x > RaftR) for (int y = 0; y < Deck + 1; y++) c.Erase(x, y); for (int x = RaftL; x <= RaftR; x++) c.Set(x, Deck, Pop.Lip); for (int x = 0; x < VW; x++) c.Erase(x, VH - 1);
    });
}

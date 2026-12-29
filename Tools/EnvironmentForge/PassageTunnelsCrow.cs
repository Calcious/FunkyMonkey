using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rust;
using static EnvironmentForge.PassageTunnels;
namespace EnvironmentForge;

/// <summary>The flood that carries both from under the pier to the dock: a storm drain of concrete rings, seen from a raft of planks.</summary>
public static class PassageTunnelsCrow
{
    [System.Runtime.CompilerServices.ModuleInitializer] internal static void Register() => Passages.Add("crow_flood", Flood);
    static readonly Rgba[] Deep = Ramp("0A1213 101C1D 182A2B 24393A 37504E 557069 82998A B9C2A4 E2DFBC");
    const int Bay = 240;
    static int Y(double w) => Location.Y(w);

    static void Flood(string root, string prev)
    {
        var c = Wide(); int w = c.Width, fy = Y(0), sea = Y(.72); int Mid(int b) => b * Bay + Bay / 2 + 17;
        // curved wall of the drain: lightest at the height of the eye, courses close up towards the crown
        int[] course = { 20, 38, 62, 94, 136, 188, 246 };
        c.Shade(0, 0, w - 1, fy, (x, y) =>
        {
            double v = y / (double)sea, t = .14 + .3 * Math.Sin(Math.Pow(Math.Clamp(v, 0, 1), .75) * Math.PI) + Damp(x, y, 7) * .42; int j = course.Count(q => q <= y), u = (x + j % 2 * 60) % 120; if (course.Contains(y)) t -= .16; else if (course.Contains(y - 1)) t += .08; if (u == 0) t -= .13; else if (u == 1) t += .06;
            double wet = y - Y(3.3) - Noise(x / 14.0, 1, 5, 0) * 22; if (wet > 0) return wet < 3 ? Wall[1] : Pick(Moss, t * .72 + .06 + (Noise(x / 7.0, y / 30.0, 12) - .5) * .16, x, y, .5); return Pick(Wall, t, x, y, .5);
        });
        for (int b = 0; b < 6; b++) Three(o => Scene(c, b, o + Mid(b), sea));
        // rings: wide, lit on the side of the next grating, bolted. They are what flies past.
        for (int b = 0; b < 6; b++) Three(o =>
        {
            int x0 = o + b * Bay; for (int y = 0; y < sea + 4; y++) for (int i = 0; i < 34; i++) { double t = .43 + (i < 2 ? .2 : i < 7 ? .1 : i > 28 ? -.24 : i > 24 ? -.12 : 0) + Damp(x0 + i + W, y, 3) * .4 - Math.Pow(y / 300.0 - .45, 2) * .5; if (i is 8 or 24) t -= .14; if (y % 58 == 0) t -= .2; var q = y > Y(3.1) + Noise(i / 4.0, b, 9) * 14 ? Pick(Moss, t * .85, x0 + i + W, y, .4) : Pick(Wall, t, x0 + i + W, y, .4); Put(c, x0 + i, y, q); }
            for (int y = 34; y < sea - 20; y += 58) { c.Rect(x0 + 14, y, 6, 6, Red[1]); c.Rect(x0 + 14, y, 5, 5, Red[3]); c.Rect(x0 + 15, y, 3, 1, Red[5]); c.Rect(x0 + 16, y + 7, 2, 20, Red[1]); } for (int y = 0; y < sea; y++) { Put(c, x0 - 1, y, Soot); Put(c, x0 + 34, y, Soot); Put(c, x0 + 35, y, Wall[0]); }
        });
        // two long pipes under the crown and a cable tie the rings together
        foreach (var (y, h, m) in new[] { (Y(8.9), 9, Iron), (Y(8.45), 6, Red) }) { c.Shade(0, y, w - 1, y + h - 1, (x, py) => { double k = (py - y) / (double)h; return x % 120 < 9 ? (k < .2 ? m[5] : m[3]) : k < .2 ? m[4] : k < .6 ? m[3] : m[1]; }); c.Rect(0, y + h, w, 2, Soot); }
        for (int k = 0; k < 6; k++) Three(o => Cable(c, o + k * Bay + 30, Y(8.1), o + k * Bay + Bay + 4, Y(8.1), 9 + k % 3 * 7, 2, Soot, Iron[3]));
        // daylight through the street gratings lies over everything
        foreach (int b in new[] { 1, 4 }) Three(o => { int x = o + Mid(b); Shaft(c, x - 40, x + 40, 30, fy, -.16, C("C6CBA8"), .4, 20); Glow(c, x + 36, sea + 6, 120, 26, C("E2DFBC"), .55); });
        Water(c, sea, fy); Neon.Calm(c, 3.4, .9, .68, C("0B1314")); c.Rect(0, fy - 3, w, 3, Deep[0]); Bed(c, fy);
        var tile = Tile(c, 41, 60); var rl = Torn(25, 76, 58, 21, 54); var rr = Torn(29, 84, 54, 23, 50); Rgba Rim(int x, int y, double d) => d > 15 ? Wall[1] : Pick(Wall, .92 + (Hash(x / 7, y / 6, 4) - .5) * .4 - d * .035, x, y, .3);
        var le = End(tile, false, rl, 17, Rim, C("9DB0A0"), .2); Bars(le, false, rl, 6, 9, 20, 296, 34, 1.8, Red[4], Red[1]); var re = End(tile, true, rr, 17, Rim, C("E2DDBA"), .74); Bars(re, true, rr, 8, 9, 20, 296, 32, 1.8, Red[5], Red[1]);
        var deb = DebrisStrip(d => d.Limb(new(8, 36), new(40, 13), 5, 4, (t, s) => t is < .06 or > .95 ? Wood[6] : s > .3 ? Wood[5] : s > -.4 ? Wood[3] : Wood[1]), d => { d.Ellipse(new(24, 24), 15, 17, (u, v) => u < -.5 ? Red[5] : u < .3 ? Red[3] : Red[1]); d.Rect(10, 17, 28, 3, Iron[4]); d.Rect(10, 29, 28, 3, Iron[4]); d.Rect(21, 8, 6, 3, Iron[5]); }, d => { d.Ellipse(new(24, 24), 15, 15, (u, v) => u * u + v * v < .3 ? Rgba.Clear : Math.Abs(Math.Sin(Math.Atan2(v, u) * 2 + .7)) > .62 ? Bone : Flannel[4]); }, d => Chunk(d, 24, 24, 17, new[] { Wall[2], Wall[4], Wall[6] }, 5, .8, false), d => { Crate(d, 8, 12, 32, 25, 4, .62); for (int k = 0; k < 11; k++) for (int j = 0; j < 11 - k; j++) d.Erase(39 - j, 12 + k); }, d => { for (int k = 0; k < 9; k++) { double a = k * .8, r = 5 + k * 1.3; d.Limb(new(24 + Math.Cos(a) * r, 24 + Math.Sin(a) * r), new(24 + Math.Cos(a + .8) * (r + 1.3), 24 + Math.Sin(a + .8) * (r + 1.3)), 2.4, 2.4, (_, s) => s < -.2 ? Moss[5] : Moss[3]); } });
        Finish(root, prev, new("crow_flood", tile, le, re, deb, Raft()), "crow_undertow", "crow_dock", "crow/crow_idle.png", 192, false);
    }

    /// <summary>What stands between two rings.</summary>
    static void Scene(PixelCanvas c, int kind, int cx, int sea)
    {
        void Pour(double x, double y0, double hw0, double hw1, int seed) { for (int y = (int)y0; y < sea + 5; y++) { double v = (y - y0) / (sea - y0), hw = hw0 + (hw1 - hw0) * Math.Sqrt(v); for (int a = (int)(x - hw); a < x + hw; a++) { double u = (a + .5 - x) / hw, s = Noise(u * hw0 * .28 + 30, y / 70.0, seed); if (Math.Abs(u) > .8 + s * .3) continue; Put(c, a, y, Pick(Deep, .34 + s * .42 - Math.Abs(u) * .16, a + W, y, .4)); } } for (int k = 0; k < 9; k++) { double a = x + (k - 4) * hw1 * .3; c.Ellipse(new(a, sea + 3 - Hash(k, 2, seed) * 5), 7 + Hash(k, 1, seed) * 6, 4.5, (u, v) => v < -.1 ? Deep[7] : Deep[5]); } }
        switch (kind)
        {
            case 0:   // side drain behind bars
                c.Ellipse(new(cx, 176), 78, 78, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? Pick(Wall, .7 - v * .3, (int)(u * 78) + 900, (int)(v * 78) + 90, .3) : d > .86 ? Soot : Pick(Deep, .14 + .3 * (1 - d) + v * .06, (int)(u * 78) + 900, (int)(v * 78) + 90, .6); }); Pour(cx, 206, 42, 50, 4); for (int k = -2; k <= 2; k++) { int h = (int)Math.Sqrt(66 * 66 - k * 26 * k * 26); c.Rect(cx + k * 26 - 3, 176 - h, 6, h * 2, Iron[1]); c.Rect(cx + k * 26 - 3, 176 - h, 2, h * 2, Red[4]); } c.Rect(cx - 66, 150, 132, 6, Iron[1]); c.Rect(cx - 66, 150, 132, 2, Red[4]); break;
            case 1: case 4:   // grating to the street
                c.Rect(cx - 52, 16, 104, 30, Wall[0]); c.Shade(cx - 46, 16, cx + 45, 42, (x, y) => (x - cx + 460) % 20 < 6 ? Iron[1] : (x - cx + 460) % 20 == 6 ? Iron[5] : Pick(Ramp("9AA68E C9CCAE EDEBCC"), 1 - (y - 16) / 40.0, x + W, y, .4)); c.Rect(cx - 52, 42, 104, 5, Iron[3]); c.Rect(cx - 52, 42, 104, 1, Iron[5]);
                if (kind == 1) { foreach (int s in new[] { -15, 13 }) { c.Rect(cx + s + 40, 60, 3, sea - 60, Red[2]); c.Rect(cx + s + 40, 60, 1, sea - 60, Red[5]); } for (int y = 70; y < sea; y += 17) { c.Rect(cx + 26, y, 28, 3, Red[3]); c.Rect(cx + 26, y, 28, 1, Red[5]); } }
                else { for (int k = 0; k < 7; k++) { int x = cx - 70 + (int)(Hash(k, 1, 6) * 40), l = 20 + (int)(Hash(k, 2, 6) * 60); for (int j = 0; j < l; j++) c.Rect(x + (int)(Math.Sin(j * .12 + k) * 2), 47 + j, 2, 1, Moss[j < l / 2 ? 2 : 3]); } } break;
            case 2:   // depth gauge: big plain blocks, and an old tube
                for (int k = 0; k < 9; k++) { c.Rect(cx - 16, 82 + k * 24, 32, 24, k % 2 == 0 ? C("8A8C74") : C("2C3431")); c.Rect(cx - 16, 82 + k * 24, 32, 1, k % 2 == 0 ? C("B0AF90") : C("48544F")); } c.Rect(cx - 19, 78, 3, 222, Iron[1]); c.Rect(cx + 16, 78, 3, 222, Iron[1]); for (int k = 0; k < 24; k++) c.Rect(cx - 16 + (int)(Hash(k, 1, 8) * 26), 90 + (int)(Hash(k, 2, 8) * 200), 6, 4 + k % 9, Red[2]); Glow(c, cx + 62, 86, 90, 80, Tube, .34); c.Rect(cx + 28, 69, 68, 8, Iron[1]); c.Rect(cx + 28, 69, 68, 2, Iron[5]); foreach (int s in new[] { 38, 84 }) c.Rect(cx + s, 52, 2, 17, Iron[4]); c.Rect(cx + 32, 77, 60, 3, C("E6EEC0")); break;
            case 3:   // iron outfall
                c.Ellipse(new(cx + 6, 150), 50, 50, Soot); c.Ellipse(new(cx, 146), 48, 48, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .78 ? Pick(Red, .66 - v * .34 - u * .1, (int)(u * 48) + 900, (int)(v * 48) + 90, .4) : d > .72 ? Soot : Pick(Deep, .1 + (1 - d) * .2, (int)(u * 48) + 900, (int)(v * 48) + 90, .5); }); for (int k = 0; k < 10; k++) { double a = k * Tau / 10; c.Rect((int)(cx + Math.Cos(a) * 42) - 2, (int)(146 + Math.Sin(a) * 42) - 2, 4, 4, Red[5]); } Pour(cx, 160, 33, 44, 9); break;
            case 5:   // bricked-up mouth with boards nailed over it, a crow on top
                int lo = cx - 58, hi = cx + 58; for (int y = 96; y < sea; y++) for (int x = lo; x < hi; x++) { double u = Math.Abs(x + .5 - cx) / 58, top = 96 + 58 * (1 - Math.Sqrt(Math.Max(0, 1 - u * u))); if (y < top) continue; bool e = y < top + 9 || u > .86; Put(c, x, y, e ? Pick(Wall, .62 - (y - 96) / 700.0 + ((y / 14) % 2 == 0 ? .06 : 0), x + W, y, .3) : Pick(Deep, .12, x + W, y)); } for (int k = 0; k < 5; k++) { double y = 150 + k * 32, s = (Hash(k, 1, 3) - .5) * 22; c.Limb(new(lo + 6, y + s), new(hi - 6, y - s), 9, 9, (t, q) => q > .7 ? Wood[5] : q > -.5 ? Wood[3] : Wood[1]); } var p = Cut(Perch(2, Iron[5]), 0, 0, 24, 20); c.Blit(p, cx - 14, 78); break;
        }
    }

    /// <summary>Racing water behind the raft: long streaks, no ripples.</summary>
    static void Water(PixelCanvas c, int sea, int fy) => c.Shade(0, sea, c.Width - 1, fy, (x, y) => { int d = y - sea; double edge = Noise(x / 24.0, 1, 4, W / 24) * 4; if (d < edge) return Rgba.Clear; if (d < edge + 2) return Deep[6]; double s = Noise(x / 72.0, y / 2.0, 8, W / 72); return s > .7 ? Deep[4] : Pick(Deep, .3 - d * .006 + (s - .5) * .12, x, y, .4); });
    static void Bed(PixelCanvas c, int fy) => c.Shade(0, fy, c.Width - 1, 415, (x, y) =>
    {
        int d = y - fy; if (d == 0) return C("B4C0AC"); if (d == 1) return C("5F766E"); double s = Noise(x / 90.0, d / 3.0, 16, W / 90), k = Noise(x / 48.0, d / 5.0, 26, W / 48); if (s > .78) return Deep[d < 40 ? 6 : 5]; if (s > .7) return Deep[4]; return Pick(Deep, .32 - d / 330.0 + (k - .5) * .16, x, y, .5);
    });

    // ---------- the raft ----------
    static PixelCanvas Raft() => PixelCanvas.Strip(Frames(4, CarW, CarH, (c, f, t) =>
    {
        const int x0 = 14, x1 = 754; double Foam(double x) => 92 + 3.2 * Math.Sin(x / 768.0 * Tau * 11 + t * Tau) + 2.2 * Math.Sin(x / 768.0 * Tau * 19 + t * Tau + 1.3) - 12 * Math.Exp(-Math.Pow((x - 744) / 26, 2)) - 5 * Math.Exp(-Math.Pow((x - 30) / 30, 2));
        // drums lashed under the deck
        foreach (var (x, m) in new[] { (58, Red), (196, Denim), (330, Red), (470, Red), (604, Denim), (690, Red) }) for (int y = 64; y < 104; y++) for (int a = 0; a < 104; a++) { double v = (y - 84) / 20.0, e = Math.Max(0, Math.Abs(a - 51.5) - 46) / 6; if (v * v + e * e > 1) continue; double k = .74 - (v + 1) * .3 + (a % 34 is < 3 ? .16 : a % 34 == 3 ? -.2 : 0); c.Set(x - 40 + a, y, Rgba.Lerp(Pick(m, k, x + a, y, .3), Soot, .3)); }
        // deck: thick planks, their ends uneven
        for (int k = 0; k < 9; k++) { int a = x0 + k * 82 + (k == 0 ? 0 : (int)(Hash(k, 1, 5) * 18)), b = k == 8 ? x1 : x0 + (k + 1) * 82 + (int)(Hash(k + 1, 1, 5) * 18) - 1; for (int x = a; x < b; x++) for (int y = 50; y < 63; y++) { double g = .56 - (y - 50) * .022 + (Hash(k, 2, 5) - .5) * .16 + (Noise(x / 26.0, y / 1.8, 8 + k) - .5) * .28 + (x - a < 2 ? .14 : b - x < 3 ? -.3 : 0) - (y > 60 ? .2 : 0); c.Set(x, y, Pick(Wood, g, x, y, .35)); } foreach (int x in new[] { a + 6, b - 9 }) { c.Rect(x, 54, 3, 3, Iron[1]); c.Set(x, 54, Iron[5]); } }
        // cross logs end on, tied with rope
        for (int k = 0; k < 10; k++) { int x = 34 + k * 77; c.Ellipse(new(x, 71), 10.5, 10.5, Soot); c.Ellipse(new(x, 71), 9.5, 9.5, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .84 ? Wood[u + v < 0 ? 4 : 1] : (int)(d * 7) % 2 == 0 ? Wood[5] : Wood[4]; }); for (int r = 0; r < 3; r++) for (int y = 50; y < 76; y++) { c.Set(x - 5 + r * 4, y, (y + r) % 4 < 2 ? C("A89468") : C("6C5A3A")); c.Set(x - 4 + r * 4, y, C("4A3C28")); } }
        c.Outline(Soot); for (int x = x0; x < x1; x++) { c.Px[48 * CarW + x] = Hash(x / 9, 1, 3) > .86 ? C("A2A890") : Lip; c.Px[49 * CarW + x] = LipLow; } for (int x = 0; x < CarW; x++) c.Px[47 * CarW + x] = Rgba.Clear;
        // water takes the hull; foam runs along it to the back, the bow throws it up
        for (int x = 0; x < CarW; x++) { double e = Foam(x); for (int y = 60; y < CarH; y++) if (y > e + 1) c.Erase(x, y); if (x < 5 || x > CarW - 6) continue; int th = 3 + (int)(2.5 * Noise((x + t * 96) / 12.0, 1, 9, 64)); for (int j = 0; j < th; j++) Put(c, x, (int)e + j, j == 0 ? C("DCE2CC") : j < 3 ? C("A9B9A6") : C("6F8A80")); if (Noise((x + t * 96) / 16.0, 2, 14, 48) > .62) for (int j = 0; j < 2; j++) Put(c, x, (int)e + th + 3 + j, C("82998A")); }
        for (int k = 0; k < 26; k++) { double p = Rap.Frac(Hash(k, 1, 7) + t), a = 748 - p * (26 + Hash(k, 2, 7) * 44) + 10 * Hash(k, 4, 7), y = 84 - Math.Sin(p * Math.PI) * (10 + Hash(k, 3, 7) * 52), r = (1 - p * .7) * (1.4 + 2.4 * Hash(k, 5, 7)); c.Ellipse(new(Math.Min(a, 760), y), r, r, k % 3 == 0 ? C("EEF0DC") : C("A9B9A6")); }
        // a shirt on a stick at the stern
        c.Limb(new(28, 50), new(24, 3), 1.8, 1.4, (_, s) => s < 0 ? Wood[5] : Wood[2]); for (int x = 0; x < 34; x++) { double u = x / 34.0, ph = u * 5 - t * Tau, dy = Math.Sin(ph) * u * 4; for (int y = 0; y < 21 - (x > 24 ? (x * 7 % 5) : 0); y++) { bool a = (x / 5) % 2 == 0, b = (y / 5) % 2 == 0; var q = Flannel[a && b ? 5 : a || b ? 4 : 2]; if (Math.Cos(ph) < -.3) q = Rgba.Lerp(q, Soot, .3); int px = 26 - x, py = (int)(6 + y + dy); if (px > 1) Put(c, px, py, q); } }
    }));
}

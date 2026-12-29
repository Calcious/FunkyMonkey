using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Metal;
using static EnvironmentForge.PassageTunnels;
namespace EnvironmentForge;

/// <summary>The two passages Funky runs through himself: the wall the goat smashed, and the way up to the big stage.</summary>
public static class PassageTunnelsMetal
{
    [System.Runtime.CompilerServices.ModuleInitializer] internal static void Register() { Passages.Add("goat_break", Break); Passages.Add("goat_stage", Stage); }
    static readonly Rgba[] Slab = Ramp("0D0A11 17121B 221B26 30262F 433539 5E4A48 856858");
    static readonly Rgba[] Haze = Ramp("150B12 23101A 3A161D 581F1F 802F22 A84A28");
    static readonly Rgba[] Violet = Ramp("0C0A13 15121F 1F1A2C 2C253D 3F3556 5A4C78 8470A8");

    // ---------- the smashed wall ----------
    sealed record Hole(double X, double Y, double Rx, double Ry, int Seed)
    {   // jagged outline from straight pieces; below 0 inside, in pixels
        const int N = 19; public double Dist(double x, double y) { double dx = (x - X) / Rx, dy = (y - Y) / Ry, r = Math.Sqrt(dx * dx + dy * dy), a = (Math.Atan2(dy, dx) / Tau + 1) % 1 * N; int i = (int)a; double R(int k) => (k % N % 2 == 0 ? .74 : .96) + .2 * Hash(k % N, 1, Seed); double e = R(i) + (R(i + 1) - R(i)) * (a - i); return (r - e) * Math.Min(Rx, Ry); }
    }

    static void Break(string root, string prev)
    {
        var c = Wide(); int w = c.Width, fy = Y(0); int[] posts = { 90, 378, 666, 954, 1242 }; Hole[] holes = { new(234, 204, 102, 122, 3), new(810, 226, 106, 150, 8), new(1386, 214, 90, 104, 13) };
        // behind the wall: hot haze and the backs of the speaker towers
        c.Shade(0, 0, w - 1, 415, (x, y) => Pick(Haze, .2 + .62 * Math.Exp(-Math.Pow((y - 262) / 96.0, 2)), x, y, .8));
        var dim = Ramp("120A10 1C1017 2A1820 3E242A"); foreach (var (x, top) in new[] { (172, 92), (258, 150), (742, 128), (830, 74), (1340, 170), (1426, 138) }) Three(o => { for (int y = fy - 62; y > top - 62; y -= 62) Cabinet(c, o + x, y, 82, 62, dim, C("4E2422"), C("5E2A22"), new[] { 21.0 }); });
        // the wall, broken open where he went through
        double D(double x, double y) { double d = 999; foreach (var h in holes) foreach (int o in new[] { -W, 0, W }) d = Math.Min(d, h.Dist(x - o, y)); return d; }
        c.Shade(0, 0, w - 1, fy - 1, (x, y) =>
        {
            double d = D(x, y); if (d < 0) return Rgba.Clear; int j = y / 72, u = (x + j % 2 * 48) % 96, v = y % 72; if (d < 1.5) return C("D0783A"); double th = 9 + 13 * Noise(x / 26.0, y / 26.0, 3); if (d < th) return Pick(Slab, .5 + .34 * Math.Clamp((y - 190) / 110.0, -1, 1) + (Hash((x + y / 13 * 7) / 17, y / 13, 4) - .5) * .3 - d * .012, x, y, .2); if (d < th + 3) return Slab[0];
            double t = .4 + (Hash((x + j % 2 * 48) % W / 96, j, 6) - .5) * .16 - (y / 900.0); if (u == 0 || v == 0) t = .1; else if (u == 1 || v == 1) t += .16; else if (d < 40 && Math.Abs(Noise(x / 17.0, y / 17.0, 21) - .5) < .03) t = .06; return Pick(Slab, t, x, y, .35);
        });
        // torn bars reach into the holes
        foreach (var h in holes) Three(o => { for (int k = 0; k < 11; k++) { double a = k * Tau / 11 + .2; Pt p = new(h.X + o + Math.Cos(a) * h.Rx * 1.02, h.Y + Math.Sin(a) * h.Ry * 1.02), q = new(h.X + o + Math.Cos(a + .1) * h.Rx * (.58 + .2 * Hash(k, 1, h.Seed)), h.Y + Math.Sin(a + .16) * h.Ry * (.58 + .2 * Hash(k, 2, h.Seed)) + 9); if (p.Y > fy - 20) continue; c.Limb(p, q, 2.2, 1.4, Iron[1]); c.Limb(p + new Pt(0, -1), q + new Pt(0, -1), .7, .6, C("A85C34")); } });
        // whole pieces of wall between them: long gouges of his horns, one rammed amplifier
        foreach (var (x, y, l, k) in new[] { (470, 112, 116, 0), (486, 142, 108, 1), (1040, 226, 112, 2), (1056, 254, 98, 3) }) Three(o => c.Limb(new(o + x, y), new(o + x + l, y - 34), 4.6, .8, (t, s) => s < -.2 ? Slab[0] : s < .4 ? Slab[1] : Slab[5]));
        
        // iron posts give the beat, every second one snapped and still glowing
        var post = Crisp(Art(root, "metal_chase", "pillar.png"), .66, C("120C14")); var snapped = Crisp(Art(root, "metal_chase", "pillar_broken.png"), .74, C("120C14")); for (int i = 0; i < 5; i++) Blot(c, i % 2 == 1 ? snapped : post, posts[i], fy, i > 2);
        // rubble under the holes
        foreach (var h in holes) Three(o => { for (int k = 0; k < 9; k++) { double u = (k - 4) / 4.0, r = 9 + 13 * Hash(k, 5, h.Seed) * (1.1 - Math.Abs(u) * .5); Chunk(c, h.X + o + u * h.Rx * .86, fy - r * .45, r, new[] { Slab[1], Slab[3], Slab[5] }, k * 3 + h.Seed); } for (int k = 0; k < 5; k++) { int x = (int)(h.X + o + (Hash(k, 7, h.Seed) - .5) * h.Rx * 1.5); c.Rect(x, fy - 5 - k % 3 * 5, 6, 2, C("DB5E1E")); c.Rect(x + 1, fy - 5 - k % 3 * 5, 3, 1, C("FFC24A")); } });
        // ceiling beam and torn cables
        c.Rect(0, 0, w, Y(9.2), Slab[0]); c.Rect(0, Y(9.45), w, 14, Iron[1]); c.Rect(0, Y(9.45), w, 2, Iron[3]); c.Rect(0, Y(9.45) + 12, w, 2, Iron[0]); foreach (int x in Enumerable.Range(0, 10)) Three(o => { c.Rect(o + x * 144 + 14, Y(9.45) - 1, 12, 16, Iron[2]); c.Rect(o + x * 144 + 14, Y(9.45) - 1, 1, 16, Iron[4]); });
        foreach (var (a, b, s) in new[] { (130, 350, 44), (400, 640, 30), (700, 930, 52), (990, 1220, 34), (1270, 1500, 40) }) Three(o => { Cable(c, o + a, Y(9.0), o + b, Y(9.0), s, 3, C("0A070B"), C("3C2A32")); Cable(c, o + a + 22, Y(9.0), o + b - 30, Y(9.0), s * .5, 2, C("3C1822"), C("55222B")); });
        foreach (var (x, l) in new[] { (196, 60), (292, 86), (772, 74), (868, 48), (1330, 66) }) Three(o => { Cable(c, o + x, Y(9.0), o + x + 14, Y(9.0) + l, 5, 3, C("0A070B"), C("3C2A32")); c.Ellipse(new(o + x + 16, Y(9.0) + l + 2), 3.4, 3.4, C("DB5E1E")); c.Ellipse(new(o + x + 16, Y(9.0) + l + 2), 1.7, 1.7, C("FFE9A0")); });
        // caged lamps on the whole pieces
        var lamp = Art(root, "metal_chase", "cage_lamp.png", 4, 0); foreach (int x in new[] { 522, 1098 }) Three(o => { Glow(c, o + x, Y(8.0), 150, 130, C("FFB060"), .34); c.Blit(lamp, o + x - lamp.Width / 2, Y(8.95)); });
        foreach (var h in holes) Three(o => Glow(c, o + h.X, h.Y + 40, 170, 150, C("FF7A2A"), .3)); Neon.Calm(c, 4.2, 1.0, .62, C("130B11"));
        void Prop(string f, double x, int n = 1, bool flip = false) => Blot(c, Crisp(Art(root, "metal_chase", f, n, 0), .66, Slab[1]), x, fy, flip); Prop("amp.png", 478, 4); Prop("case_stack.png", 566); Prop("cable_drum.png", 1140); Prop("flight_case.png", 1066, 1, true); Three(o => { Cable(c, o + 500, fy - 40, o + 640, fy - 4, 16, 3, C("0A070B"), C("4A3038")); });
        Deck1(c, C("FFD27A"), C("D0783A"), true); var tile = Tile(c, 31);
        var rl = Torn(5, 74, 62, 17, 62); var rr = Torn(9, 70, 66, 19, 60); Rgba Rim(int x, int y, double d) => Pick(Slab, .82 + (Hash(x / 6, y / 7, 4) - .5) * .42 - d * .028, x, y, .2);
        var le = End(tile, false, rl, 17, Rim, C("FFC98A"), .9); Bars(le, false, rl, 4, 8, 26, 300, 34, 1.7, C("C8743A"), Iron[1]); var re = End(tile, true, rr, 17, Rim, C("E8702A"), .3); Bars(re, true, rr, 7, 8, 26, 300, 32, 1.7, C("A85C34"), Iron[1]);
        var deb = DebrisStrip(d => Chunk(d, 24, 24, 19, new[] { Slab[2], Slab[4], Slab[6] }, 3, .85, false), d => { Cabinet(d, 7, 8, 34, 32, Iron, C("C24A1E"), C("DB5E1E"), new[] { 12.0 }); for (int k = 0; k < 9; k++) for (int j = 0; j < 9 - k; j++) d.Erase(40 - j, 39 - k); }, d => { d.Limb(new(6, 38), new(24, 22), 3.4, 3.4, (_, s) => s > 0 ? Iron[4] : Iron[2]); d.Limb(new(24, 22), new(42, 16), 3.4, 2.4, (_, s) => s > 0 ? Iron[4] : Iron[2]); d.Limb(new(39, 17), new(43, 15), 2.4, 2, C("FF8A24")); }, d => { Chunk(d, 22, 28, 14, new[] { Slab[2], Slab[4], Slab[6] }, 8, .8, false); d.Limb(new(20, 24), new(38, 7), 1.6, 1.4, C("A85C34")); d.Limb(new(28, 28), new(43, 20), 1.6, 1.4, C("A85C34")); }, d => { Cable(d, 6, 10, 40, 32, 12, 4, C("241820"), C("6A4A58")); Box(d, 32, 28, 12, 10, Iron, 3); d.Rect(4, 8, 8, 6, C("C89048")); }, d => { d.Poly(new Pt[] { new(6, 14), new(36, 7), new(42, 26), new(28, 40), new(10, 34) }, (x, y) => y < 15 ? Iron[4] : (x + y) % 16 < 8 ? C("E09A2C") : Iron[1]); });
        Finish(root, prev, new("goat_break", tile, le, re, deb), "metal_arena", "metal_chase", "goat/goat_walk.png", 160, true);
    }

    /// <summary>Iron deck like the corridor's: lip, plates, then either lava behind arches or a lit substructure.</summary>
    static void Deck1(PixelCanvas c, Rgba lip, Rgba low, bool lava)
    {
        int f = Y(0), w = c.Width; var fire = LavaSurface(120, 60, .8, 1); c.Shade(0, f, w - 1, 415, (px, y) =>
        {
            int x = px % W; int d = y - f; if (d == 0) return lip; if (d == 1) return low; if (d < 14) { int k = x % 60; return k == 0 || d == 13 ? Iron[0] : k == 1 || d == 2 ? Iron[4] : k is > 8 and < 52 && d is 6 or 9 && k is > 8 and < 52 ? Iron[1] : Iron[2]; } if (d < 17) return Ink; int g = x % 180;
            if (lava) { double u = (g - 90) / 70.0, top = 23 + 8 * u * u; if (Math.Abs(u) < 1 && d > top + 2 && d < 74) return g % 30 < 4 ? Iron[0] : d < 32 ? Haze[3] : fire.Get(g % 120, d - 30) is { A: > 0 } q ? q : Haze[3]; return Math.Abs(u) < 1.04 && d > top && d < 76 ? C("8A4632") : d == 17 ? Iron[3] : g < 3 ? Iron[0] : Iron[1]; }
            int z = x % 90, q2 = Math.Min(z, 89 - z); if (d is 17 or 18) return Iron[3]; if (z < 8) return z == 0 ? Iron[4] : Iron[2]; double e = Math.Abs(d - 20 - q2 * .8); return e < 2 ? Violet[5] : e < 4 ? Violet[3] : d > 58 ? Violet[1] : Violet[0];
        });
        if (!lava) for (int x = 45; x < w + 45; x += 90) { c.Rect(x - 5, f + 5, 10, 5, Ink); c.Rect(x - 4, f + 6, 8, 3, C("FFE2A8")); Glow(c, x, f + 9, 30, 16, C("FFD090"), .5); }
    }

    // ---------- up to the big stage ----------
    static readonly Dictionary<char, string> Font = new() { ['S'] = "111100111001111", ['T'] = "111010010010010", ['A'] = "111101111101101", ['G'] = "111100101101111", ['E'] = "111100110100111" };
    static void Text(PixelCanvas c, string s, int x, int y, int k, Rgba q) { foreach (char ch in s) { for (int i = 0; i < 15; i++) if (Font[ch][i] == '1') c.Rect(x + i % 3 * k, y + i / 3 * k, k, k, q); x += 4 * k; } }
    /// <summary>Arrow head that points to the left.</summary>
    static void Head(PixelCanvas c, double x, double y, double r, double th, Rgba q) => c.Poly(new Pt[] { new(x, y), new(x + r, y - r), new(x + r + th, y - r), new(x + th, y), new(x + r + th, y + r), new(x + r, y + r) }, q);

    static void Stage(string root, string prev)
    {
        var c = Wide(); int w = c.Width, fy = Y(0); const int bay = 360;
        // wall of large steel plates
        c.Shade(0, 0, w - 1, fy - 1, (x, y) => { int j = y / 80, u = x % 120, v = y % 80; double t = .36 + (Hash(x % W / 120, j, 9) - .5) * .12 - y / 1500.0; if (u == 0 || v == 0) t = .1; else if (u == 1 || v == 1) t += .17; return Pick(Violet, t, x, y, .3); });
        for (int b = 0; b < 4; b++) Three(o =>
        {
            int x0 = o + b * bay; if (b % 2 == 0)
            {   // heavy curtain in the back, light of the show under and between its folds
                int l = x0 + 58, r = x0 + 302, top = Y(8.6), low = Y(.55); c.Rect(l - 6, top - 8, r - l + 12, 10, Iron[2]); c.Rect(l - 6, top - 8, r - l + 12, 2, Iron[4]); c.Shade(l, top, r, fy - 1, (x, y) =>
                {
                    double u = (x - l) / (double)(r - l), hang = low - 10 * Math.Abs(Math.Sin(u * Math.PI * 5)); if (y > hang) return Pick(Ramp("2C2046 4E3560 86586C B07C74"), 1 - (y - hang) / 26.0, x, y, .6); double open = Math.Abs(u - .5) * (r - l) - 7 - 20 * Math.Pow((y - top) / 250.0, 2); if (open < 0) return Pick(Ramp("3A2A56 5A4478 86607E B08478"), .35 + .6 * (y - top) / 250.0, x, y, .7);
                    double fold = Math.Sin(u * Tau * 6.5 + Math.Sin((y - top) / 60.0) * .3); return Pick(Ramp("120C1E 1E1432 2E1E4A 432C68 5E4088"), .42 + fold * .34 + (open < 6 ? .25 : 0) - (y - top) / 1100.0, x, y, .35);
                });
            }
            else
            {   // painted arrows and the sign, cases ready to roll
                for (int k = 0; k < 3; k++) Head(c, x0 + 74 + k * 62, Y(5.0), 34, 24, k == 0 ? C("9A7040") : k == 1 ? C("7A5640") : C("5A4144")); int sx = x0 + 122, sy = Y(8.1); Box(c, sx - 8, sy - 7, 132, 38, Iron, 1); c.Rect(sx - 8, sy - 7, 132, 2, Iron[4]); Text(c, "STAGE", sx + 28, sy + 2, 4, C("FFC24A")); Head(c, sx, sy + 11, 9, 7, C("FFC24A")); foreach (int s in new[] { 6, 112 }) c.Rect(sx + s, Y(9.4), 3, sy - 7 - Y(9.4), Iron[2]);
            }
        });
        var stack = Crisp(Art(root, "metal_chase", "case_stack.png"), .9, Violet[2]); var one = Crisp(Art(root, "metal_chase", "flight_case.png"), .9, Violet[2]); var amp = Crisp(Art(root, "metal_chase", "amp.png", 4, 1), .85, Violet[2]); foreach (var (p, x, f) in new[] { (stack, 452, false), (one, 526, true), (amp, 640, false), (one, 1160, false), (stack, 1232, true), (one, 1306, false), (one, 118, false), (amp, 960, true) }) Blot(c, p, x, fy, f);
        // ceiling: truss with cables, then the gates of truss: the beat of the run
        c.Rect(0, 0, w, Y(9.5), Violet[0]); Truss(c, 0, Y(9.62), W, 20, Iron); for (int y = Y(9.62); y < Y(9.62) + 20; y++) for (int x = W; x < w; x++) c.Set(x, y, c.Get(x - W, y)); for (int k = 0; k < 8; k++) Three(o => Cable(c, o + k * 180 + 10, Y(9.0), o + k * 180 + 170, Y(9.0), 10 + k % 3 * 9, 2, C("0A0810"), C("3A3050")));
        for (int b = 0; b < 4; b++) Three(o =>
        {
            int x = o + b * bay; c.Rect(x - 17, Y(9.7), 34, fy - Y(9.7), Violet[0]); Truss(c, x - 14, Y(9.7), 28, fy - Y(9.7) - 10, Ramp("14111C 2A2638 474160 746C94"), true); Box(c, x - 22, fy - 12, 44, 12, Iron, 2); foreach (int s in new[] { -1, 1 }) { c.Limb(new(x + s * 14, Y(7.6)), new(x + s * 44, Y(9.1)), 4, 4, Iron[2]); c.Limb(new(x + s * 14, Y(7.6) - 2), new(x + s * 44, Y(9.1) - 2), 1, 1, Iron[4]); }
            // lamp on each gate throws a warm slab of light down the wall
            foreach (int s in new[] { -1, 1 }) { int lx = x + s * 48; c.Poly(new Pt[] { new(lx - 8, Y(9.0)), new(lx + 8, Y(9.0)), new(lx + 12, Y(9.0) + 17), new(lx - 12, Y(9.0) + 17) }, (a, q) => a < lx - 4 ? Iron[4] : Iron[2]); c.Rect(lx - 11, Y(9.0) + 17, 22, 3, C("FFE2A8")); for (int y = Y(9.0) + 20; y < fy - 40; y++) { double v = (y - Y(9.0) - 20) / 230.0, hw = 11 + v * 34; for (int a = (int)(lx - hw); a < lx + hw; a++) { double k = Rust.Step((1 - v) * .34, a, y, 8); var q = c.Get(a, y); if (k > 0 && q.A > 0) c.Set(a, y, C("FFD8A0").WithAlpha((byte)(255 * k))); } } }
        });
        Neon.Calm(c, 3.6, .8, .66, C("0F0C18")); Deck1(c, C("F2DCC8"), C("A8807A"), false); var tile = Tile(c, 33, 100);
        var rl = Torn(15, 92, 48, 23, 40); var rr = Torn(19, 70, 66, 19, 56); Rgba Rim(int x, int y, double d) => d > 11 ? Iron[0] : (y / 9 + x / 9) % 2 == 0 ? Iron[4] : Iron[3];
        var le = End(tile, false, rl, 13, Rim, C("FFECD0"), 1); Bars(le, false, rl, 4, 6, 26, 290, 24, 2, Iron[4], Iron[1]); var re = End(tile, true, rr, 13, Rim, C("FF9A50"), .22); Bars(re, true, rr, 7, 7, 26, 300, 28, 2, Iron[4], Iron[1]);
        var hide = Ramp("1E1630 34264E 523C78 8470A8"); var deb = DebrisStrip(d => { Box(d, 7, 12, 34, 24, hide, 1); foreach (int x in new[] { 7, 36 }) d.Rect(x, 12, 5, 24, Iron[4]); d.Rect(7, 21, 34, 3, Iron[3]); d.Rect(20, 19, 8, 7, Iron[4]); }, d => { d.Limb(new(8, 36), new(38, 10), 2, 2, Iron[4]); d.Limb(new(13, 42), new(43, 16), 2, 2, Iron[3]); for (int k = 0; k < 4; k++) d.Limb(new(9 + k * 8, 35 - k * 7), new(17 + k * 8, 37 - k * 7), 1.4, 1.4, Iron[3]); }, d => { d.Poly(new Pt[] { new(14, 8), new(34, 8), new(42, 34), new(6, 34) }, (x, y) => x < 17 ? Iron[4] : x < 32 ? Iron[3] : Iron[2]); d.Rect(8, 34, 32, 5, C("FFE2A8")); d.Rect(20, 4, 8, 4, Iron[3]); }, d => { Cable(d, 5, 12, 38, 33, 11, 4, C("1A1426"), C("5A4C78")); d.Rect(4, 9, 9, 7, C("C89048")); Box(d, 34, 32, 10, 9, Iron, 3); }, d => { d.Poly(new Pt[] { new(8, 8), new(38, 12), new(42, 30), new(26, 41), new(12, 32) }, (x, y) => { double k = Math.Sin((x + y * .3) / 3.4); return k > .4 ? hide[3] : k > -.4 ? hide[2] : hide[1]; }); }, d => { d.Ellipse(new(24, 24), 17, 17, Iron[3]); d.Ellipse(new(24, 24), 13, 13, Iron[0]); d.Ellipse(new(24, 24), 9, 9, Iron[2]); d.Ellipse(new(24, 24), 4, 4, C("C89048")); });
        Finish(root, prev, new("goat_stage", tile, le, re, deb), "metal_chase", "metal_concert", "goat/goat_walk.png", 160, true);
    }
}

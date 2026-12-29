using ForgeCore;
using static CharacterForge.HawkLook;
namespace CharacterForge;

/// <summary>What Synth Hawk's attacks send across the stage. White cores, dark outlines, straight edges. Warnings are thin dashes and flat rings only.</summary>
public static class HawkFx
{
    static readonly Rgba Purple = Rgba.Hex("8A6CF0");
    static double Wave(double t) => Math.Sin(t * Math.PI * 2);

    public static void Save(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "hawk", "fx");
        var all = new (string id, int w, int h, int n, int fps, Func<int, PixelCanvas> draw)[]
        {
            ("hawk_bolt", 24, 24, 4, 14, Bolt), ("hawk_cross", 48, 48, 4, 14, Cross), ("hawk_feather", 24, 16, 4, 14, Feather), ("hawk_ripple", 32, 24, 4, 14, Ripple),
            ("hawk_vline", 32, 360, 8, 14, k => Turned(Laser(k, 360, 32))), ("hawk_hline", 960, 32, 8, 14, k => Laser(k, 960, 32)), ("hawk_thunder", 48, 360, 8, 14, Thunder), ("hawk_beam", 960, 72, 8, 14, Beam)
        };
        var small = new PixelCanvas(200, 124); small.Fill(Night); int y = 2;
        foreach (var a in all)
        {
            var f = Enumerable.Range(0, a.n).Select(a.draw).ToList(); var s = PixelCanvas.Strip(f); s.SavePng(Path.Combine(dir, a.id + ".png")); File.WriteAllText(Path.Combine(dir, a.id + ".anims.json"), Props.Json(a.id, a.w, a.h, a.h / 2, a.fps, a.n));
            if (a.n == 4) { small.Blit(s, 2, y); y += a.h + 2; }
        }
        small.Upscale(8).SavePng(Path.Combine(prev, "hawk_fx_8x.png"));
        // the tall and the wide ones: frames 0, 2, 4, 5, 6 cropped, on night blue
        var big = new PixelCanvas(520, 370); big.Fill(Rgba.Hex("14163A")); int bx = 4;
        foreach (int k in new[] { 0, 2, 4, 5, 6 }) { big.Blit(Turned(Laser(k, 360, 32)), bx, 5); big.Blit(Thunder(k), bx + 36 * 5 - (bx - 4) / 36 * 36 + (bx - 4) / 36 * 50, 5); bx += 36; }
        big.Upscale(3).SavePng(Path.Combine(prev, "hawk_fx_tall_3x.png"));
        var wide = new PixelCanvas(400, 5 * 110); wide.Fill(Rgba.Hex("14163A")); int wy = 2; foreach (int k in new[] { 0, 2, 4, 5, 6 }) { wide.Blit(Laser(k, 960, 32), 0, wy); wide.Blit(Beam(k), 0, wy + 35); wy += 110; } wide.Upscale(3).SavePng(Path.Combine(prev, "hawk_fx_wide_3x.png"));
        File.WriteAllLines(Path.Combine(prev, "hawk_points.txt"), HawkClips.Points()); Pages(prev);
    }

    // An eighth note made of light, flying head first.
    static PixelCanvas Bolt(int k)
    {
        var c = new PixelCanvas(24, 24); int j = k % 2;
        for (int i = 0; i < 4; i++) { int len = 5 + (i * 3 + k * 2) % 6, yy = 12 + i * 3; for (int x = 0; x < len; x++) c.Set(9 - x, yy, x < 3 ? Cyan : i % 2 == 0 ? Pink : Violet); }
        var n = new PixelCanvas(24, 24);
        n.Ellipse(new(14.5, 16), 6.4, 4.9, Cyan, -18); n.Rect(18, 3, 3, 13, Cyan); n.Poly(new Pt[] { new(20, 3), new(8 + j, 4), new(5 + j * 2, 8), new(11, 8), new(20, 9) }, Cyan);
        n.Ellipse(new(14.5, 16), 4.6, 3.1, White, -18); n.Rect(19, 4, 1, 12, White); n.Line(new(19, 5), new(10 + j, 5), White); n.Set(9 + k, 14, Pink); n.Outline(Ink); c.Blit(n, 0, 0); if (k == 1) { c.Set(21, 12, White); c.Set(22, 11, Cyan); } return c;
    }
    // Two crossed cuts, almost as big as the cell. A bright bead runs along each arm.
    static PixelCanvas Cross(int k)
    {
        var c = new PixelCanvas(48, 48); double w = k % 2 == 0 ? 5.2 : 4.4; Pt m = new(23.5, 23.5);
        void Arm(double deg, Rgba glow)
        {
            for (int y = 1; y < 47; y++) for (int x = 1; x < 47; x++)
            {
                Pt q = (new Pt(x + .5, y + .5) - m).Rotate(-deg); double t = Math.Abs(q.X) / 30; if (t > 1) continue; double r = w * Math.Pow(1 - t, .55) + .4, s = Math.Abs(q.Y) / r; if (s > 1) continue;
                double bead = Math.Abs(((q.X / 30 + 1) * .5 + k * .25) % .5 - .25) < .06 ? .75 : .5; c.Set(x, y, s < bead ? White : s < .74 ? Ice : glow);
            }
        }
        Arm(45, Pink); c.Outline(Ink); Arm(-45, Cyan);
        var hole = new PixelCanvas(48, 48); hole.Blit(c, 0, 0); hole.Outline(Ink); // echo lines behind, one step back
        for (int i = 0; i < 3; i++) { int d = 6 + i * 4 + k; for (int y = -d; y <= d; y++) { int x = 23 - d - Math.Abs(y) / 2 + 4; if (Math.Abs(y) > 3 && (y + k) % 3 != 0) if (hole.Get(x, 23 + y).A == 0) hole.Set(x, 23 + y, i == 0 ? Purple : Violet); } }
        return hole;
    }
    // One of his wing blades, turning around its shaft as it flies.
    static PixelCanvas Feather(int k)
    {
        var c = new PixelCanvas(24, 16); double h = new[] { 5.4, 3.6, 1.9, 3.6 }[k]; bool back = k == 3;
        c.Poly(new Pt[] { new(3, 8), new(6, 8 - h * .7), new(14, 8 - h), new(22.5, 8), new(14, 8 + h), new(6, 8 + h * .7) }, (x, y) => y < 8 ? (back ? Pink : Cyan) : back ? Rose.Dark : DeepCyan);
        for (int i = 0; i < 3 && h > 3; i++) { int x = 7 + i * 4; c.Line(new(x, 8 - h * .8), new(x + 3, 8), Blue.Mid); c.Line(new(x, 8 + h * .8), new(x + 3, 8), Blue.Mid); }
        c.Rect(4, 7, 18, 2, White); c.Outline(Ink); for (int i = 0; i < 3; i++) if ((i + k) % 2 == 0) c.Rect(0, 4 + i * 4, 2, 1, i == 1 ? White : Pink); return c;
    }
    // An equalizer running along the floor: flat-topped bars, tallest in front.
    static PixelCanvas Ripple(int k)
    {
        var c = new PixelCanvas(32, 24); double[] top = { 4, 6, 9, 12, 16, 20, 22, 17 };
        for (int i = 0; i < 8; i++)
        {
            int h = (int)Math.Clamp(top[i] + Wave(i * .28 - k * .25) * 2.4, 3, 22), x = i * 4;
            for (int y = 0; y < h; y++) for (int j = 0; j < 3; j++) { double v = (double)y / h; c.Set(x + j + (i > 0 ? 0 : 1), 23 - y, y >= h - 2 ? White : y % 3 == 2 ? Indigo : i > 4 ? (v > .5 ? Ice : Cyan) : v > .5 ? Cyan : i < 2 ? Violet : Purple); }
        }
        c.Outline(Ink); c.Rect(0, 23, 32, 1, White); return c;
    }

    static PixelCanvas Turned(PixelCanvas a) { var o = new PixelCanvas(a.Height, a.Width); for (int y = 0; y < a.Height; y++) for (int x = 0; x < a.Width; x++) o.Px[x * o.Width + y] = a.Get(x, y); return o; }

    // 0 to 3: a thin dashed line that marches. 4 to 7: a wall of light filling the cell. Everything repeats every 24 px, so it tiles.
    static PixelCanvas Laser(int f, int len, int h)
    {
        var c = new PixelCanvas(len, h); double m = h / 2.0; int k = f % 4;
        if (f < 4) { for (int x = 0; x < len; x++) { if ((x + k * 6) % 24 < 14) { c.Set(x, h / 2 - 1, f % 2 == 0 ? White : Ice); c.Set(x, h / 2, Cyan); } if ((x + k * 6) % 12 == 0) { c.Set(x, 1, Pink); c.Set(x, h - 2, Pink); } } return c; }
        for (int x = 0; x < len; x++) { double hum = Wave(x / 24.0 - k * .25), half = m - 1.6 + hum * .6; for (int y = 0; y < h; y++) { double d = Math.Abs(y + .5 - m) / half; if (d > 1) continue; bool scan = (x + k * 6) % 12 < 2; c.Set(x, y, d < .36 + hum * .05 ? White : d < .54 ? (scan ? White : Ice) : d < .78 ? (scan ? Ice : Cyan) : d < .9 ? Pink : Violet); } }
        c.Outline(Ink); return c;
    }

    // 0 to 3: a flat ring on the floor and dashed edges. 4 to 7: the bolt.
    static PixelCanvas Thunder(int f)
    {
        var c = new PixelCanvas(48, 360); int k = f % 4;
        if (f < 4)
        {
            for (int y = 0; y < 348; y++) if ((y + k * 4) % 16 < 8) foreach (int x in new[] { 2, 45 }) c.Set(x, y, y > 280 ? Cyan : DeepCyan);
            for (int a = 0; a < 360; a++) { Pt p = Geo.Dir(a); c.Set((int)(24 + p.X * 22), (int)(355 + p.Y * 3.4), White); double r = 6 + k * 4; if ((a / 15 + k) % 2 == 0) c.Set((int)(24 + p.X * r), (int)(355 + p.Y * r * .14), Cyan); }
            return c;
        }
        // light spilling around the bolt, cut by scan lines, marks how wide it hurts
        for (int y = 0; y < 360; y++) if (y % 4 < 2) { int half = 17 + (y * 7 / 9 + k * 5) % 6; for (int x = 24 - half; x < 24 + half; x++) c.Set(x, y, Math.Abs(x - 23.5) > half - 5 ? Indigo : Violet); }
        double[] at = Enumerable.Range(0, 24).Select(i => 24.0 + (i % 2 == 0 ? 1 : -1) * (3 + (i * 7 + k * 5) % 6)).ToArray(), cut = new double[24]; cut[0] = 0; for (int i = 1; i < 24; i++) cut[i] = cut[i - 1] + 9 + (i * 11 + k * 7) % 15; // long falls, sudden kinks
        void Bolt(int shift, double side, double w, Rgba glow, Rgba core) { for (int y = 0; y < 360; y++) { int i = 0; while (i < 22 && cut[i + 1] <= y) i++; int j = Math.Min(23, i + shift); double t = (y - cut[i]) / (cut[i + 1] - cut[i]), x = side + at[j] + (at[Math.Min(23, j + 1)] - at[j]) * t; int reach = (int)Math.Ceiling(w + 4); for (int q = -reach; q <= reach; q++) if (Math.Abs(q) <= w) c.Set((int)x + q, y, Math.Abs(q) <= w * .55 ? core : glow); } }
        Bolt(3, -9, 1.6, Pink, Ice); Bolt(6, 9, 1.6, Purple, Ice); Bolt(0, 0, 6.5, Cyan, White);
        for (int i = 2 + k % 2; i < 20; i += 3) { int dir = at[i] > 24 ? 1 : -1; Pt a = new(at[i], cut[i]), b = new(at[i] + dir * 8, cut[i] + 5), e = new(Math.Clamp(at[i] + dir * 14, 3, 44), cut[i] + 17); foreach (int o in new[] { 0, 1 }) { c.Line(a + new Pt(0, o), b + new Pt(0, o), o == 0 ? White : Cyan); c.Line(b + new Pt(o, 0), e + new Pt(o, 0), o == 0 ? White : Cyan); } }
        for (int j = 0; j < 12; j++) c.Rect(1 + j / 3, 359 - j, 46 - j / 3 * 2, 1, j < 4 ? White : j < 7 ? Ice : j < 10 ? Cyan : Pink); return c;
    }

    // 0 to 3: only the edges, dashed. 4 to 7: the whole lane is light, waves running to the right. Repeats every 48 px.
    static PixelCanvas Beam(int f)
    {
        const int W = 960, H = 72; var c = new PixelCanvas(W, H); int k = f % 4;
        if (f < 4) { for (int x = 0; x < W; x++) if (((x - k * 6) % 24 + 24) % 24 < 14) { c.Set(x, 1, White); c.Set(x, 2, Cyan); c.Set(x, H - 3, Cyan); c.Set(x, H - 2, White); } return c; }
        for (int x = 0; x < W; x++)
        {
            double a = Wave(x / 48.0 - k * .25), b = Wave(x / 24.0 - k * .5 + .3), half = 33 + a * 1 + b * .8;
            for (int y = 0; y < H; y++)
            {
                double s = y + .5 - 36, d = Math.Abs(s) / half; if (d > 1) continue; double core = .5 + a * .05 + b * .03; int lane = ((x - k * 12 + (int)(Math.Abs(s) * .8)) % 48 + 48) % 48;
                c.Set(x, y, d < core ? (lane < 10 && d > .2 && y % 3 == 0 ? Ice : White) : d < .66 + a * .03 ? Ice : d < .82 ? (lane < 8 ? Ice : Cyan) : d < .92 ? (lane < 24 ? Pink : Purple) : Violet);
            }
        }
        c.Outline(Ink); return c;
    }

    /// <summary>Several clips on one page, on the night blue of his arena, and one page with the goat for scale.</summary>
    static void Pages(string prev)
    {
        var all = HawkClips.All().ToList(); int page = 0;
        for (int s = 0; s < all.Count; page++)
        {
            var rows = new List<List<PixelCanvas>>(); while (s < all.Count && rows.Count < 5) { var f = all[s].Frames; if (rows.Count > 0 && rows.Count + (f.Count + 7) / 8 > 5) break; for (int i = 0; i < f.Count; i += 8) rows.Add(f.Skip(i).Take(8).Select(x => x.C).ToList()); s++; }
            var o = new PixelCanvas(192 * 8, 152 * rows.Count); for (int y = 0; y < rows.Count; y++) for (int x = 0; x < 8; x++) { var t = new PixelCanvas(192, 152); t.Fill(Rgba.Hex((x + y) % 2 == 0 ? "14163A" : "1A1C46")); t.Rect(0, 146, 192, 1, Rgba.Hex("35407A")); if (x < rows[y].Count) t.Blit(rows[y][x], 0, -6); o.Blit(t, x * 192, y * 152); }
            o.Upscale(2).SavePng(Path.Combine(prev, $"hawk_page_{page}.png"));
        }
        PixelCanvas F(string n, int i) => all.First(c => c.Name == n).Frames[i].C;
        // held telegraph poses, black, one row: each must be told apart by shape
        var tele = all.Where(c => c.Name.StartsWith("telegraph_")).Select(c => c.Frames[^1].C).ToList(); var sil = new PixelCanvas(192 * 5, 320); sil.Fill(Rgba.Hex("7F9A98")); for (int i = 0; i < tele.Count; i++) sil.Blit(tele[i].Silhouette(new(0, 0, 0)), i % 5 * 192, i / 5 * 160); sil.Upscale(2).SavePng(Path.Combine(prev, "hawk_telegraphs_black.png"));
        var goat = GoatClips.All().Where(c => c.Name is "idle" or "telegraph_forge_hammer").ToList(); var side = new PixelCanvas(192 * 4, 160); side.Fill(Rgba.Hex("14163A")); side.Rect(0, 152, 768, 1, Rgba.Hex("35407A"));
        side.Blit(F("idle", 2), 0, 0); side.Blit(goat[0].Frames[0].C, 180, 0); side.Blit(F("recover", 6), 330, 0); side.Blit(goat[1].Frames[^1].C, 510, 0); side.Blit(F("defeat", 13), 620, 0); side.Upscale(4).SavePng(Path.Combine(prev, "hawk_vs_goat_4x.png"));
    }
}

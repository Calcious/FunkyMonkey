using ForgeCore;
using static CharacterForge.DubLook;
namespace CharacterForge;

/// <summary>What Bass Peacock throws, reflects and switches on. Round ripples, mirror glass, LED segments. Whatever hurts has a pearl core and a gold edge; warnings are thin dots.</summary>
public static class DubStrips
{
    static readonly Rgba White = Rgba.Hex("FFFFFF"), Pearl = Rgba.Hex("F3ECFF"), Gold = Rgba.Hex("F2B63C"), GoldDark = Rgba.Hex("A8682A"), Lilac = Rgba.Hex("C79BFF");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }

    public static void Save(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "dub", "fx"); Directory.CreateDirectory(dir); var cut = DubClips.MirrorCut().ToList();
        var all = new (string id, int w, int h, int n, int fps, Func<int, PixelCanvas> draw)[]
        {
            ("dub_feather", 40, 16, 4, 14, Feather), ("dub_wave", 48, 40, 4, 14, Wave), ("dub_reflection", 192, 128, 12, 12, k => Reflection(k, cut)), ("dub_pane", 96, 48, 2, 10, Pane),
            ("dub_ring", 192, 192, 8, 14, Ring), ("dub_bar_tall", 64, 128, 8, 14, k => Bar(k, 128, 126)), ("dub_bar_low", 64, 40, 8, 14, k => Bar(k, 40, 32))
        };
        var s = new Dictionary<string, List<PixelCanvas>>();
        foreach (var a in all)
        {
            var f = Enumerable.Range(0, a.n).AsParallel().AsOrdered().Select(a.draw).ToList(); s[a.id] = f;
            PixelCanvas.Strip(f).SavePng(Path.Combine(dir, a.id + ".png")); File.WriteAllText(Path.Combine(dir, a.id + ".anims.json"), Props.Json(a.id, a.w, a.h, a.h / 2, a.fps, a.n));
        }
        Look(s["dub_reflection"], 4, 3).SavePng(Path.Combine(prev, "dub_fx_reflection_3x.png")); Look(s["dub_ring"], 4, 2).SavePng(Path.Combine(prev, "dub_fx_ring_2x.png")); Look(s["dub_bar_tall"], 8, 3).SavePng(Path.Combine(prev, "dub_fx_bar_tall_3x.png")); Look(s["dub_bar_low"], 4, 5).SavePng(Path.Combine(prev, "dub_fx_bar_low_5x.png"));
        Look(s["dub_pane"], 2, 6).SavePng(Path.Combine(prev, "dub_fx_pane_6x.png")); Look(s["dub_feather"].Concat(s["dub_wave"]).ToList(), 4, 8).SavePng(Path.Combine(prev, "dub_fx_small_8x.png"));
    }
    static PixelCanvas Look(List<PixelCanvas> f, int cols, int up)
    {
        int w = f.Max(x => x.Width), h = f.Max(x => x.Height), rows = (f.Count + cols - 1) / cols; var o = new PixelCanvas(w * cols, h * rows);
        for (int i = 0; i < rows * cols; i++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex((i + i / cols) % 2 == 0 ? "14122A" : "262050")); if (i < f.Count) t.Blit(f[i], (w - f[i].Width) / 2, h - f[i].Height); o.Blit(t, i % cols * w, i / cols * h); }
        return o.Upscale(up);
    }

    // ---- plume volley: one blade out of the fan ------------------------------------------------------
    static PixelCanvas Feather(int k)
    {
        var c = new PixelCanvas(40, 16); double cy = 8 + new[] { 0, .5, 0, -.5 }[k];
        for (int x = 11; x < 39; x++) for (int y = 1; y < 15; y++)
        {
            double u = (x + .5 - 11) / 27.5, half = 5.2 * Math.Pow(Math.Sin(Math.PI * Math.Pow(u, 1.25)), .75), d = y + .5 - cy, a = Math.Abs(d); if (a > half) continue; bool barb = d > 0 && x < 25 && (x + y) % 5 == 0;
            c.Set(x, y, half - a < 1.1 ? Gold : a < .9 ? White : Math.Abs((x - y * .7) - (14 + k * 6)) < 1.6 ? White : barb ? Violet : d < 0 ? Pearl : u > .62 ? Aqua : Ultra);
        }
        for (int x = 4; x < 13; x++) c.Set(x, (int)cy, x < 6 ? GoldDark : Gold);
        c.Ellipse(new(27, cy), 2.6, 2.2, (a, b) => a * a + b * b > .5 ? Gold : Rgba.Hex("2A1478")); c.Outline(Ink);
        for (int i = 0; i < 4; i++) { int y = 3 + i * 3, x = Noise(i, k + 4) % 5, l = 4 + Noise(i, k + 9) % 5; for (int j = 0; j < l; j++) if (c.Get(x + j, y).A == 0) c.Set(x + j, y, i % 2 == 0 ? Aqua : Ultra); }
        return c;
    }

    // ---- bass line: ripples stood on the floor ----------------------------------------------------------
    static PixelCanvas Wave(int k)
    {
        var c = new PixelCanvas(48, 40); double rx = 23, ry = 36 + Sin(k * .25) * 1.2; Pt m = new(23.5, 40);
        for (int y = 1; y < 40; y++) for (int x = 1; x < 47; x++)
        {
            double dx = (x + .5 - m.X) / rx, dy = (y + .5 - m.Y) / ry, r = Math.Sqrt(dx * dx + dy * dy); if (r > 1) continue; double edge = (1 - r) * 27, front = Math.Clamp(.5 + dx, 0, 1); // thick in front, thin behind
            double w = 1.4 + front * 1.6; Rgba q;
            if (edge < w * .75) q = Gold; else if (edge < w * 2) q = White; else if (edge < w * 2.9) q = Aqua; else if (edge < w * 3.6) q = Ultra;
            else { double z = ((edge - w * 3.6) + k * 1.75) % 7; q = z < 1.5 ? Aqua : z < 3 ? Violet : z < 4 ? Rgba.Hex("41208A") : Plum; if (dx < -.35 && PixelCanvas.Bayer(x, y) > 1.25 + dx) continue; }
            c.Set(x, y, q);
        }
        c.Outline(Ink); return c;
    }

    // ---- mirror match: his real poses behind glass ----------------------------------------------------------
    const int RW = 192, RH = 128, CropX = 32, CropY = 56; // the floor line is the bottom edge, his root the middle of the cell
    static readonly Pt[] Glass = { new(34, 125), new(27, 92), new(33, 60), new(29, 31), new(43, 12), new(71, 4), new(96, 7), new(124, 3), new(149, 13), new(162, 34), new(158, 63), new(165, 94), new(157, 125) };
    static readonly Pt[] Seeds = Enumerable.Range(0, 30).Select(i => new Pt(18 + i % 6 * 31 + Noise(i, 5) / 9.0 - 14, 12 + i / 6 * 25 + Noise(i, 6) / 11.0 - 12)).ToArray();
    static int Shard(double x, double y) { int b = 0; double bd = 1e9; for (int i = 0; i < Seeds.Length; i++) { double dx = x - Seeds[i].X, dy = y - Seeds[i].Y, d = dx * dx + dy * dy; if (d < bd) { bd = d; b = i; } } return b; }

    static PixelCanvas Reflection(int k, List<DubPose> cut)
    {
        var o = new PixelCanvas(RW, RH); DubPose pose = k < 4 ? cut[2].With(p => { p.HipX -= k is 1 or 2 ? 1 : 0; p.Crest += k * 2; }) : cut[Math.Min(k - 1, 7)];
        var man = Mirrored(pose.With(p => { p.Before = null; p.After = null; p.Drag = 0; p.TLen *= .72; }), k); var pane = Panel(k);
        if (k < 4) { o.Blit(pane, 0, 0); o.Blit(man, 0, 0); Cracks(o, k, 7); return o; }
        // he comes through the glass: the pane flies apart first, he follows
        o.Blit(Broken(pane, (k - 3) * 1.0, Math.Max(0, 1 - (k - 4) * .22), true), 0, 0);
        if (k < 8) o.Blit(man, 0, 0); else o.Blit(Broken(man, (k - 7) * 1.15, 1 - (k - 8) * .24, false), 0, 0);
        if (k is 4 or 5 or 6)
        {
            var g = new Fig(256, 192); Pt m = new(136, 121);
            if (k == 4) DubClips.Slash(g, m, 70, 60, 0, 218, 306, 13); else if (k == 5) DubClips.Slash(g, m, 84, 61, 0, 226, 396, 22); else DubClips.Slash(g, m, 85, 61, 0, 310, 396, 14);
            for (int y = 0; y < RH; y++) for (int x = 1; x < RW - 1; x++) { var q = g.C.Get(x + CropX, y + CropY); if (q.A > 0) o.Set(x, y, q); }
        }
        return o;
    }
    static PixelCanvas Mirrored(DubPose pose, int seed)
    {
        var s = DubRig.Draw(pose).C; var o = new PixelCanvas(RW, RH);
        for (int y = 0; y < RH; y++) for (int x = 1; x < RW - 1; x++)
        {
            int sx = x + CropX, sy = y + CropY; var c = s.Get(sx, sy); if (c.A == 0) continue; bool edge = s.Get(sx - 1, sy).A == 0 || s.Get(sx + 1, sy).A == 0 || s.Get(sx, sy - 1).A == 0;
            double l = (c.R * 3 + c.G * 6 + c.B) / 2550.0; Rgba cold = l < .12 ? Rgba.Hex("1B2A5C") : l < .3 ? Rgba.Hex("2E5E94") : l < .5 ? Rgba.Hex("46A0BE") : l < .72 ? Rgba.Hex("86DCE4") : Pearl;
            var q = Rgba.Lerp(c.WithAlpha(255), cold, .68); bool sheen = (x + y + seed * 5) % 46 < 4; if (x < 20 && PixelCanvas.Bayer(x, y) > x / 20.0) continue; o.Set(x, y, edge ? Rgba.Hex("BFFBF4").WithAlpha(235) : sheen ? Rgba.Lerp(q, White, .55).WithAlpha(205) : q.WithAlpha(172));
        }
        return o;
    }
    static PixelCanvas Panel(int k)
    {
        var f = new PixelCanvas(RW, RH); f.Poly(Glass, White); var o = new PixelCanvas(RW, RH);
        for (int y = 0; y < RH; y++) for (int x = 0; x < RW; x++)
        {
            if (f.Get(x, y).A == 0) continue; int d = 4; for (int q = 1; q < 4 && d == 4; q++) if (f.Get(x - q, y).A == 0 || f.Get(x + q, y).A == 0 || f.Get(x, y - q).A == 0) d = q; int band = (x + y + k * 6) % 74;
            o.Set(x, y, d == 1 ? Gold.WithAlpha(235) : d == 2 ? Pearl.WithAlpha(230) : d == 3 ? Aqua.WithAlpha(120) : band < 9 ? Pearl.WithAlpha(64) : band is > 13 and < 16 ? Pearl.WithAlpha(56) : Rgba.Hex("4C7FD0").WithAlpha(38));
        }
        return o;
    }
    static void Cracks(PixelCanvas c, int k, int n)
    {
        for (int i = 0; i < n; i++)
        {
            Pt p = Glass[(i * 2 + 1) % Glass.Length], to = new(96, 66); for (int j = 0; j < 3; j++) { Pt d = to - p; Pt q = p + d * (.13 + Noise(i, j) / 2200.0) + new Pt(-d.Y, d.X) * ((Noise(i, j + 9) - 127) / 900.0); c.Line(p, q, (j + k) % 4 == 0 ? White : Rgba.Hex("BFFBF4").WithAlpha(210)); if (j == 1) c.Line(q, q + new Pt(-d.Y, d.X) * .09, Aqua.WithAlpha(190)); p = q; }
        }
    }
    /// <summary>Every shard flies away from the middle, turns and falls; its rim catches the light.</summary>
    static PixelCanvas Broken(PixelCanvas src, double t, double fade, bool gilt)
    {
        var o = new PixelCanvas(RW, RH); if (fade <= 0) return o;
        for (int i = 0; i < Seeds.Length; i++)
        {
            Pt s = Seeds[i], u = s - new Pt(96, 70); double len = Math.Max(1, u.Length); Pt at = s + u * (t * (4 + Noise(i, 1) / 50.0) / len) + new Pt(t * 1.5, t * t * .9 - t); double turn = (Noise(i, 2) - 127) / 9.0 * t, size = 1 - t * .06;
            for (int y = (int)at.Y - 34; y < at.Y + 34; y++) for (int x = (int)at.X - 34; x < at.X + 34; x++)
            {
                if (x < 1 || y < 1 || x >= RW - 1 || y >= RH) continue; Pt q = s + (new Pt(x + .5, y + .5) - at).Rotate(-turn) * (1 / size); int qx = (int)Math.Floor(q.X), qy = (int)Math.Floor(q.Y);
                if (Shard(q.X, q.Y) != i) continue; var c = src.Get(qx, qy); if (c.A == 0) continue; bool rim = Shard(q.X - 1.2, q.Y) != i || Shard(q.X, q.Y - 1.2) != i;
                if (rim) c = (gilt && i % 3 == 0 ? Gold : Pearl).WithAlpha((byte)(gilt ? 170 : 235)); o.Set(x, y, c.WithAlpha((byte)(c.A * fade)));
            }
        }
        return o;
    }

    // ---- glass rain ------------------------------------------------------------------------------------------
    static PixelCanvas Pane(int k)
    {
        var c = new PixelCanvas(96, 48); Pt[] v = { new(5, 13), new(12, 7), new(34, 8), new(39, 5), new(82, 6), new(91, 12), new(91, 33), new(84, 42), new(63, 41), new(56, 45), new(46, 41), new(13, 42), new(5, 35) }; var f = new PixelCanvas(96, 48); f.Poly(v, White);
        for (int y = 0; y < 48; y++) for (int x = 0; x < 96; x++)
        {
            if (f.Get(x, y).A == 0) continue; int d = 6; for (int q = 1; q < 6 && d == 6; q++) if (f.Get(x - q, y).A == 0 || f.Get(x + q, y).A == 0 || f.Get(x, y - q).A == 0 || f.Get(x, y + q).A == 0) d = q;
            int band = (x + y * 2 + k * 26) % 78; bool low = y > 24;
            c.Set(x, y, d < 3 ? Gold : d == 3 ? GoldDark : d == 4 ? White : band < 13 ? White : band is > 17 and < 22 ? Pearl : y < 17 ? Rgba.Hex("B4ACE2") : y < 25 ? Rgba.Hex("8E9BE0") : y < 33 ? Rgba.Hex("6FC4DC") : Aqua);
        }
        // broken corner and cracks
        Pt[] a = { new(56, 41), new(52, 32), new(58, 26), new(53, 17) }; for (int i = 0; i < 3; i++) c.Line(a[i], a[i + 1], Rgba.Hex("41208A")); c.Line(a[1], new(41, 27), Rgba.Hex("41208A")); c.Line(a[2], new(71, 22), Rgba.Hex("41208A")); c.Line(a[2] + new Pt(1, 1), new(71, 23), White);
        c.Outline(Ink); int gx = k == 0 ? 20 : 76, gy = k == 0 ? 13 : 16; for (int i = -5; i <= 5; i++) { c.Set(gx + i, gy, White); c.Set(gx, gy + i, White); } c.Rect(gx - 1, gy - 1, 3, 3, White);
        for (int i = 0; i < 9; i++) { int x = 10 + i * 9 + Noise(i, 3) % 5, l = 1 + Noise(i, k + 5) % 4; for (int j = 0; j < l; j++) if (c.Get(x, j).A == 0) c.Set(x, j, i % 2 == 0 ? Aqua : Ultra); }
        return c;
    }

    // ---- resonance ---------------------------------------------------------------------------------------------
    static PixelCanvas Ring(int f)
    {
        var c = new PixelCanvas(192, 192); int k = f % 4;
        if (f < 4) { for (int i = 0; i < 48; i++) { Pt p = new Pt(96, 96) + Geo.Dir(i * 7.5 + k * 1.9, 91); bool big = (i + k) % 4 == 0; c.Rect((int)p.X, (int)p.Y, big ? 3 : 2, big ? 3 : 2, big ? Pearl : i % 2 == 0 ? Aqua : Lilac); if (i % 4 == 0) { p = new Pt(96, 96) + Geo.Dir(i * 7.5 - k * 1.9, 84 - k * 2); c.Set((int)p.X, (int)p.Y, Ultra); } } return c; }
        double r0 = new[] { 58, 80, 91, 94 }[k];
        for (int y = 1; y < 191; y++) for (int x = 1; x < 191; x++)
        {
            double dx = x + .5 - 96, dy = y + .5 - 96, r = Math.Sqrt(dx * dx + dy * dy); if (r > r0) continue; double a = Math.Atan2(dy, dx) * 180 / Math.PI + 180;
            for (int j = 0; j < 3; j++)
            {
                double e = r0 - j * (17 - k) - r, w = (new[] { 13, 11, 8, 4 }[k]) * (1 - j * .28); if (e < 0 || e > w) continue; if (k == 3 && (a + j * 9) % 18 > 11 || k == 2 && j > 0 && (a + j * 9) % 18 > 13) continue; double z = e / w;
                c.Set(x, y, z < .2 ? Gold : z < .55 ? (j == 0 ? White : Pearl) : z < .78 ? Aqua : Ultra); break;
            }
            if (k == 0 && r < 13) c.Set(x, y, r < 8 ? White : r < 10.5 ? Pearl : Gold);
        }
        return c;
    }

    // ---- wub display: one band of the equalizer --------------------------------------------------------------------
    // Four lanes of round-cornered LED segments standing on the bottom edge. tall = height of the danger in pixels.
    static PixelCanvas Bar(int f, int h, int tall)
    {
        var c = new PixelCanvas(64, h); int k = f % 4, top = h - tall, pitch = tall < 60 ? 9 : 8, rows = (tall - 9) / pitch + 1; Rgba Tone(double u) => u < .5 ? Rgba.Lerp(Aqua, Lilac, u * 2) : Rgba.Lerp(Lilac, Gold, u * 2 - 1);
        void Led(int lane, int row, bool hot, Rgba q) { int x = 5 + lane * 14, y = h - 7 - row * pitch; for (int j = 0; j < 6; j++) for (int i = 0; i < 12; i++) { bool rim = j is 0 or 5 || i is 0 or 11; if ((j is 0 or 5) && (i is 0 or 11)) continue; c.Set(x + i, y + j, !hot ? q : rim ? q : j is 2 or 3 && i is > 2 and < 9 ? White : Rgba.Lerp(q, White, .28)); } }
        if (f < 4)
        {
            for (int y = top; y < h; y++) if ((y + k) % 6 < 2) { c.Set(2, y, Aqua.WithAlpha(120)); c.Set(61, y, Aqua.WithAlpha(120)); } for (int x = 2; x < 62; x++) if ((x + k) % 6 < 2) c.Set(x, top, Lilac.WithAlpha(150));
            for (int i = 0; i < 4; i++) { bool on = (i + k) % 2 == 0; Led(i, 0, on, on ? Aqua : Rgba.Hex("0E7C86")); if (on && h > 60) Led(i, 1, false, Violet); } return c;
        }
        for (int y = top; y < h; y++) for (int x = 1; x < 63; x++) c.Set(x, y, x is 1 or 62 || y == top ? Gold : x is 2 or 61 || y == top + 1 ? Pearl : Rgba.Hex("2A1846").WithAlpha(225));
        for (int i = 0; i < 4; i++) for (int r = 0; r < rows; r++) { bool peak = (r + k * 3 + i) % 7 == 0; Led(i, r, true, peak ? Pearl : Tone(rows < 2 ? 1 : r / (rows - 1.0))); }
        return c;
    }
}

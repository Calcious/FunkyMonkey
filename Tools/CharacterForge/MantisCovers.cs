using ForgeCore;
using static CharacterForge.MantisLook;
namespace CharacterForge;

/// <summary>
/// The effects of his covers: the rivals' own shapes in white and gold. Same cells, frames, pivots and outlines as the originals, so blows and timing stay.
/// What is torn or random over there is even here, and every one keeps a single thin line in the colour of the one he took it from.
/// </summary>
public static class MantisCovers
{
    static readonly Rgba White = Rgba.Hex("FFFFFF"), Ember = Rgba.Hex("FF8A2A"), Cyan = Rgba.Hex("22C8F4"), Rust = Rgba.Hex("C0602C"), Aqua = Rgba.Hex("18C4B4"), Lime = Rgba.Hex("7CCB2A"), Riot = Rgba.Hex("8E2DE2"), Blood = Rgba.Hex("B81246"), Rose = Rgba.Hex("FF4FA8");
    /// <summary>Name (mantis_cover_ in front of it), cell, foot line, frames, fps, which original it stands for. Warnings come first, as many as in the original.</summary>
    static readonly (string name, int w, int h, int foot, int n, int fps, string from, Func<int, PixelCanvas> draw)[] All =
    {
        ("skull", 32, 32, 16, 8, 14, "goat_skull", Record), ("hawk_vline", 32, 360, 180, 8, 14, "hawk_vline", Beam), ("hawk_ripple", 32, 24, 12, 4, 14, "hawk_ripple", Ripple),
        ("dub_bar_tall", 64, 128, 64, 8, 14, "dub_bar_tall", Bar), ("crow_wave_low", 48, 40, 20, 4, 14, "crow_wave_low", k => Wave(k, true)), ("crow_wave_high", 48, 40, 20, 4, 14, "crow_wave_high", k => Wave(k, false)),
        ("rap_word", 64, 40, 20, 8, 8, "rap_word", Word), ("rap_word_back", 64, 40, 20, 4, 14, "rap_word_back", WordBack), ("rap_pulse", 48, 40, 20, 4, 14, "rap_pulse", Pulse),
        ("punk_grenade", 64, 64, 32, 4, 16, "punk_grenade", Lid), ("punk_crash", 448, 192, 96, 8, 14, "punk_crash", Crash),
        ("owl_arc_h", 960, 64, 32, 8, 14, "owl_arc_h", k => Arc(k, false)), ("owl_arc_v", 64, 384, 192, 8, 14, "owl_arc_v", k => Arc(k, true)), ("pop_petals", 64, 64, 0, 6, 14, "pop_petals", Petals)
    };

    public static void Save(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "mantis", "fx");
        foreach (var e in All)
        {
            string id = "mantis_cover_" + e.name; var f = Enumerable.Range(0, e.n).Select(e.draw).ToList(); if (f.Any(c => c.Width != e.w || c.Height != e.h)) throw new Exception(id); PixelCanvas.Strip(f).SavePng(Path.Combine(dir, id + ".png"));
            File.WriteAllText(Path.Combine(dir, id + ".anims.json"), $"{{\n  \"id\":\"{id}\",\"frameWidth\":{e.w},\"frameHeight\":{e.h},\"footY\":{e.foot},\n  \"clips\":[\n    {{\"name\":\"loop\",\"file\":\"{id}.png\",\"frames\":{e.n},\"fps\":{e.fps},\"loop\":true}}\n  ]\n}}\n");
        }
        Look(art, prev);
    }
    /// <summary>Original on the left, his on the right, on the colours of the three stages where they are played.</summary>
    static void Look(string art, string dir)
    {
        var grounds = new[] { Rgba.Hex("17403A"), Rgba.Hex("1C2748"), Rgba.Hex("6E6496") };
        PixelCanvas Row(string name, params int[] frames)
        {
            var e = All.First(q => q.name == name); int cut = Math.Min(e.w, 448); var o = new PixelCanvas(frames.Length * (cut + 6) * 2 + 10, e.h + 8); int at = 3;
            foreach (bool his in new[] { false, true }) { string from = his ? "mantis_cover_" + e.name : e.from, who = from[..from.IndexOf('_')]; int w = !his && e.from == "goat_skull" ? 24 : e.w, h = w == 24 ? 24 : e.h; foreach (int k in frames) { var c = MantisStrips.Mark(Path.Combine(art, "Characters", who, "fx", from + ".png"), w, k); int x0 = w > cut ? (w - cut) / 2 : 0; for (int y = 0; y < h; y++) for (int x = 0; x < Math.Min(cut, w); x++) { var p = c.Get(x0 + x, y); if (p.A > 0) o.Set(at + x, 4 + y, p); } at += cut + 6; } at += 4; }
            return o;
        }
        void Page(string name, int k, params PixelCanvas[] rows) { int w = rows.Max(r => r.Width); var all = new PixelCanvas(w * 3, rows.Sum(r => r.Height)); for (int g = 0; g < 3; g++) { all.Rect(g * w, 0, w, all.Height, grounds[g]); int y = 0; foreach (var r in rows) { all.Blit(r, g * w, y); y += r.Height; } } all.Upscale(k).SavePng(Path.Combine(dir, name + ".png")); }
        Page("mantis_covers_small", 3, Row("skull", 0, 2), Row("hawk_ripple", 0, 2), Row("crow_wave_low", 0, 2), Row("crow_wave_high", 0, 2), Row("rap_word", 0, 6), Row("rap_word_back", 0, 1), Row("rap_pulse", 0, 2), Row("punk_grenade", 0, 1), Row("pop_petals", 0, 2));
        Page("mantis_covers_bar", 3, Row("dub_bar_tall", 0, 4)); Page("mantis_covers_beam", 2, Row("hawk_vline", 0, 4, 5)); Page("mantis_covers_crash", 1, Row("punk_crash", 0), Row("punk_crash", 4), Row("punk_crash", 5), Row("punk_crash", 6)); Page("mantis_covers_arcs", 1, Row("owl_arc_h", 0), Row("owl_arc_h", 4), Row("owl_arc_h", 6), Row("owl_arc_v", 0, 4, 6));
    }

    // ---- goat: his skull is the label of a record with the teeth of a saw ------------------------------------------------------------
    static PixelCanvas Record(int k)
    {
        var c = new PixelCanvas(32, 32); Pt m = new(16, 16); double r = k * 45;
        for (int i = 0; i < 8; i++) { double a = k * 22.5 + i * 45; c.Poly(new[] { m + Geo.Dir(a - 20, 11.4), m + Geo.Dir(a + 12, 14.9), m + Geo.Dir(a + 20, 11.4) }, White); }
        c.Ellipse(m, 12.2, 12.2, (u, v) => { double d = Math.Sqrt(u * u + v * v) * 12.2; return d > 11.2 ? Gold.Dark : d < 7.4 ? d > 6.4 ? Ember : Glass : MantisLook.Disc(u, v, 12.2, -125, Gold, Glass); });
        // the skull rolls with it: two horns, a brow, two eyes
        Pt Q(double x, double y) => m + new Pt(x, y).Rotate(r); for (double y = -3.2; y <= 3.6; y += .4) for (double x = -3.4; x <= 3.4; x += .4) { if (Math.Abs(x) > (y < .6 ? 2.7 : 1.7)) continue; bool eye = y is > -1.2 and < .7 && Math.Abs(x) is > .5 and < 2; Pt q = Q(x, y); c.Set((int)q.X, (int)q.Y, eye ? Glass : White); }
        foreach (int s in new[] { -1, 1 }) for (double t = 0; t <= 1; t += .2) { Pt q = Q(s * (2.4 + t * 2.4), -2.2 - t * 2.4); c.Set((int)q.X, (int)q.Y, Gold.Light); }
        c.Outline(Ink); return c;
    }

    // ---- hawk: perfectly straight ----------------------------------------------------------------------------------------------------------
    static PixelCanvas Beam(int f)
    {
        var c = new PixelCanvas(32, 360); int k = f % 4;
        if (f < 4) { for (int y = 0; y < 360; y++) { int s = (y + 360 - k * 6) % 24; if (s < 16) { c.Set(15, y, White); c.Set(16, y, s < 2 || s > 13 ? GoldC : White); } if (s is 19 or 20) { c.Set(15, y, Cyan); c.Set(16, y, Cyan); } if (s < 6) { c.Set(1, y, GoldC); c.Set(30, y, GoldC); } } return c; }
        for (int y = 0; y < 360; y++) for (int x = 0; x < 32; x++) { double d = Math.Abs(x + .5 - 16); bool bead = (y + 360 - k * 6) % 24 < 3; c.Set(x, y, d < 6 ? White : d < 8 ? Ivory : d < 9 ? Cyan : d < 10 ? Ivory : d > 14 ? Ink : bead ? White : d < 12 ? Gold.Light : GoldC); }
        return c;
    }
    static PixelCanvas Ripple(int k)
    {
        var c = new PixelCanvas(32, 24); int[] top = { 5, 7, 10, 13, 16, 19, 21, 17 };
        for (int i = 0; i < 8; i++) { int h = Math.Clamp(top[i] + ((i + k) % 4 is 0 or 1 ? 1 : 0), 3, 22); for (int y = 0; y < h; y++) for (int j = i == 0 ? 1 : 0; j < 3; j++) c.Set(i * 4 + j, 23 - y, y == h - 4 ? Cyan : y > h - 6 ? White : y > h * .4 ? Gold.Light : GoldC); }
        c.Outline(Ink); c.Rect(0, 23, 32, 1, White); return c;
    }

    // ---- peacock: a chart that only goes up --------------------------------------------------------------------------------------------------
    static PixelCanvas Bar(int f)
    {
        var c = new PixelCanvas(64, 128); int k = f % 4, top = 2, rows = 15; void Led(int lane, int row, Rgba edge, Rgba fill) { int x = 5 + lane * 14, y = 121 - row * 8; for (int j = 0; j < 6; j++) for (int i = 0; i < 12; i++) if (!((j is 0 or 5) && (i is 0 or 11))) c.Set(x + i, y + j, j == 0 || i == 0 ? White : j == 5 || i == 11 ? edge : fill); }
        if (f < 4)
        {
            for (int y = top; y < 128; y++) if ((y + k * 2) % 8 < 4) { c.Set(2, y, GoldC); c.Set(61, y, GoldC); } for (int x = 2; x < 62; x++) if ((x + k * 2) % 8 < 4) c.Set(x, top, White);
            for (int i = 0; i < 4; i++) { Led(i, 0, GoldC, Gold.Light); if (i == k) Led(i, 1, DeepGold, GoldC); } return c;
        }
        for (int y = top; y < 128; y++) for (int x = 1; x < 63; x++) c.Set(x, y, x is 1 or 62 || y == top ? Ink : x is 2 or 61 || y == top + 1 ? White : x is 3 or 60 || y == top + 2 ? Aqua : Glass.WithAlpha(235));
        for (int i = 0; i < 4; i++) for (int r = 0; r < rows; r++) { bool peak = (r + 16 - k) % 4 == 0; double u = r / (rows - 1.0); Led(i, r, peak ? Pearl : Rgba.Lerp(DeepGold, GoldC, u), peak ? White : Rgba.Lerp(GoldC, Ivory, u)); } return c;
    }

    // ---- crow: his noise after noise reduction. Same crest, the waveform is a clean one ----------------------------------------------------------
    static PixelCanvas Wave(int k, bool low)
    {
        const int W = 48, H = 40; var c = new PixelCanvas(W, H); var t = new double[W]; var b = new double[W];
        for (int x = 0; x < W; x++)
        {
            double u = x / 47.0, comb = Math.Cos((x - k * 1.5) / 6.0 * Math.PI * 2) * .5 + .5; // round teeth, one like the other
            if (low) { double env = u < .78 ? 8 + 24 * Math.Pow(u / .78, 1.5) : 32 - 24 * Math.Pow((u - .78) / .22, 1.4); t[x] = 39 - Math.Clamp(env + comb * (3 + 4.4 * u), 4, 37); b[x] = 40; }
            else { double env = 2 + 10 * Math.Sin(Math.PI * Math.Pow(u, 1.5)), a = Math.Clamp(env + (comb * 2 - .5) * (1.4 + 2.2 * u), 2, 15); t[x] = 16 - a; b[x] = 16 + a; }
        }
        for (int x = 1; x < W - 1; x++) for (int y = 1; y < H - (low ? 0 : 1); y++)
        {
            if (y < t[x] || y > b[x]) continue; double near = 9; for (int j = -8; j <= 8; j++) for (int i = -8; i <= 8; i++) { int p = Math.Clamp(x + i, 0, W - 1), q = y + j; if (low && q >= H) continue; if (q < t[p] || q > b[p] || x + i > 46) near = Math.Min(near, Math.Sqrt(i * i + j * j)); }
            c.Set(x, y, near < 3 ? White : near < 4.2 ? Rust : near < 6 ? Gold.Light : near < 8 ? GoldC : Glass);
        }
        // one calm line where he had a scream
        for (int x = 12; x < 44; x++) { int y = (int)Math.Round((low ? 32 : 16) + Math.Sin((x - k * 3) / 12.0 * Math.PI * 2) * 2); if (c.Get(x, y).Equals(Glass)) c.Set(x, y, White); }
        c.Outline(Ink); return c;
    }

    // ---- bamboo: engraved ------------------------------------------------------------------------------------------------------------------------
    static PixelCanvas Word(int f)
    {
        string text = new[] { "YO", "UH", "OK", "YEAH" }[f / 2]; int k = f % 2; var c = new PixelCanvas(64, 40); Pt m = new(32, 18.5);
        for (int y = 0; y < 40; y++) for (int x = 0; x < 64; x++)
        {
            Pt q = new Pt(x + .5, y + .5) - m; double ax = Math.Abs(q.X); bool Box(double dy, double hw, double hh) => ax < hw && Math.Abs(q.Y - dy) < hh && ax + Math.Abs(q.Y - dy) < hw + hh - 4;
            if (Box(0, 29.5, 15)) c.Set(x, y, !Box(0, 28, 13.5) ? White : !Box(0, 26, 11.5) ? (q.Y < 0 ? Gold.Light : GoldC) : !Box(0, 25, 10.5) ? Lime : (x + y + 64 - k * 32) % 64 < 4 ? White : Ivory); else if (Box(4, 29.5, 15)) c.Set(x, y, DeepGold);
        }
        c.Outline(Ink); int n = text.Length; double w = n == 2 ? 13 : 6.6, step = n == 2 ? 21 : 11.6; for (int i = 0; i < n; i++) RapStrips.Letter(c, text[i], m + new Pt((i - (n - 1) / 2.0) * step, 0), w, 13, n == 2 ? 3.4 : 2.2, 0, Gold.Light, GoldC); return c;
    }
    /// <summary>What Funky sends back is loud and crooked again: it must not look like his.</summary>
    static PixelCanvas WordBack(int k)
    {
        var c = RapStrips.Word("YO", Rgba.Hex("E8207A"), k % 2, false); for (int i = 0; i < 8; i++) { int x = 3 + (i * 23 + k * 17) % 58, y = i % 2 == 0 ? 1 + i % 3 : 37 - i % 2; if (c.Get(x, y).A == 0) c.Rect(x, y, 2, 1, i % 3 == 0 ? White : Ember); } return c;
    }
    static PixelCanvas Pulse(int k)
    {
        var c = new PixelCanvas(48, 40); for (int y = 0; y < 40; y++) for (int x = 0; x < 48; x++)
        {
            double u = (x + .5) / 47, top = u < .7 ? 37 - 35 * Math.Pow(u / .7, 1.35) : 2 + 37 * Math.Pow((u - .7) / .3, 2.1), d = y + .5 - top; if (d < 0) continue; double r = (new Pt(x + .5, y + .5) - new Pt(31, 27)).Length, front = Math.Max(0, (u - .62) / .38) * 3.2; int ring = (int)Math.Floor((r - k * 1.75 + 70) / 3.5) % 2;
            c.Set(x, y, d < 2.4 + front ? White : d < 3.6 + front * 1.2 ? Lime : r < 3 ? White : r < 5 ? Glass : ring == 0 ? GoldC : Gold.Light);
        }
        c.Outline(Ink); return c;
    }

    // ---- rat: the lid is solid gold, the blast a firework for a gala ----------------------------------------------------------------------------------
    static PixelCanvas Gilded(double r, double squash, double tilt, double turn)
    {
        var s = PunkLook.Lid(r, squash, tilt, turn); var o = new PixelCanvas(s.Width, s.Height); for (int i = 0; i < s.Px.Length; i++)
        {
            var p = s.Px[i]; if (p.A == 0) continue; double l = (p.R * .3 + p.G * .59 + p.B * .11) / 255; bool paint = p.B > p.G + 50; o.Px[i] = l < .06 ? Ink : paint ? Riot : l > .75 ? White : l > .5 ? Ivory : l > .36 ? Gold.Light : l > .25 ? GoldC : l > .17 ? DeepGold : Gold.Dark;
        }
        return o;
    }
    static PixelCanvas Lid(int k) { var c = new PixelCanvas(64, 64); var l = Gilded(18, new[] { 1, .7, .3, .7 }[k], k * 45, k * 45); c.Blit(l, 32 - l.Width / 2, 32 - l.Height / 2); return c; }
    static void Sparkle(PixelCanvas c, Pt p, int s)
    {
        foreach (bool line in new[] { true, false }) for (int j = -s; j <= s; j++) { int q = (int)Math.Round((1 - Math.Abs(j) / (double)s) * s * .35) + (line ? 2 : 0); for (int z = -q; z <= q; z++) { c.Set((int)p.X + j, (int)p.Y + z, line ? Ink : White); c.Set((int)p.X + z, (int)p.Y + j, line ? Ink : White); } }
    }
    static PixelCanvas Crash(int f)
    {
        var c = new PixelCanvas(448, 192); int k = f % 4; Pt m = new(224, 190);
        if (f < 4)
        {
            void Ring(double rx, double ry, Rgba q, int thick) { for (int a = 0; a < 1440; a++) { double w = a / 4.0 / 57.29578; for (int t = 0; t < thick; t++) c.Set((int)(224 + Math.Cos(w) * (rx - t)), (int)(183 + Math.Sin(w) * (ry - t * .1)), q); } }
            Ring(221, 7, White, 3); Ring(217, 6, GoldC, 3); Ring(221 * (1 - (k + 1) * .2), 7 * (1 - (k + 1) * .2), Riot, 3); foreach (int s in new[] { -1, 1 }) c.Rect(224 + s * 219 - 1, 172 - k * 2, 3, 11 + k * 2, White); return c;
        }
        double grow = new[] { .9, 1, 1, 1 }[k], hole = new[] { 0, .3, .58, .8 }[k];
        for (int y = 0; y < 192; y++) for (int x = 0; x < 448; x++)
        {
            // eighteen rays, all alike, long and short in turn
            double u = (x + .5 - m.X) / 221, v = (y + .5 - m.Y) / 187, r = Math.Sqrt(u * u + v * v) / grow; if (v > 0) continue; double a = Math.Atan2(-v, u) / Math.PI * 17, near = Math.Abs(a - Math.Floor(a) - .5) * 2; bool tall = (int)Math.Floor(a) % 2 == 0; double edge = (tall ? 1 : .86) - near * .26; if (r > edge || r < hole * (tall ? 1 : .94)) continue;
            double d = (edge - r) * 200; c.Set(x, y, d < 3 ? Ink : d < 9 ? White : d < 13 ? Gold.Light : r > .60 ? (tall ? GoldC : Gold.Light) : r > .575 ? Riot : r > .55 ? White : r > .3 ? (tall ? Ivory : Gold.Light) : White);
        }
        // small stars in even order fly out where there was scrap
        for (int i = 0; i < 9; i++) { double w = (i + .5) / 9 * Math.PI, d = .5 + k * .12; Sparkle(c, new(224 - Math.Cos(w) * 214 * d, 188 - Math.Sin(w) * 180 * d), 11 - k); }
        var lid = Gilded(22, .8, 20 + k * 40, k * 80); c.Blit(lid, 224 - lid.Width / 2, new[] { 92, 56, 44, 50 }[k] - lid.Height / 2);
        for (int x = 4; x < 444; x++) { int h = k < 2 ? 6 : 4; for (int j = 0; j < h; j++) c.Set(x, 191 - j, j == h - 1 ? GoldC : White); } return c;
    }

    // ---- owl: the same crescent, not a feather out of place --------------------------------------------------------------------------------------------
    static PixelCanvas Arc(int k, bool up)
    {
        int len = up ? 384 : 960; const int wide = 64; var c = new PixelCanvas(up ? 64 : 960, up ? 384 : 64); void Put(int a, int b, Rgba q) { if (b < 1 || b > wide - 2 || a < 1 || a > len - 2) return; if (up) c.Set(b, a, q); else c.Set(a, b, q); }
        double Mid(double u) => 38 - 20 * Math.Sin(Math.PI * u);
        if (k < 4) { for (int a = 4; a < len - 4; a++) { double y = Mid(a / (double)len); int s = (a + 960 - k * 8) % 32; if (s < 26) { Put(a, (int)y, White); Put(a, (int)y + 1, s is > 9 and < 17 ? Blood : GoldC); } else if (s is 28 or 29 or 30) for (int j = -(1 - Math.Abs(s - 29)); j <= 1 - Math.Abs(s - 29); j++) Put(a, (int)y + j, GoldC); } return c; }
        int f = k - 4; double[] fat = { 24, 20, 13, 6 }; for (int a = 2; a < len - 2; a++)
        {
            double u = a / (double)len, m = Mid(u), env = Math.Pow(Math.Sin(Math.PI * u), .55), quill = Math.Abs((a % 24) - 12) / 12.0, h = fat[f] * env * (1 - quill * quill * .22), back = Math.Max(1, fat[f] * env * .32); // the lower edge is a row of equal feathers
            for (int b = 1; b < wide - 1; b++) { double d = b + .5 - m; if (d < -back - 1 || d > h + 1) continue; double t = d < 0 ? -d / back : d / Math.Max(1, h); Put(a, b, t > 1 ? Ink : d < 0 ? t > .55 ? GoldC : White : t < .42 ? White : t < .52 ? Blood : t < .66 ? Ivory : t < .82 ? Gold.Light : GoldC); }
        }
        return c;
    }

    // ---- flamingo: a bouquet of eleven equal petals ----------------------------------------------------------------------------------------------------------
    static PixelCanvas Petals(int k)
    {
        var g = new Fig(64, 64); double t = k / 6.0; for (int i = 0; i < 11; i++)
        {
            double u = (i + t * 2) % 11 / 11.0, a = 196 + u * 158, rad = 28; Pt root = new Pt(32, 60) + Geo.Dir(a, rad * .35), tip = new Pt(32, 60) + new Pt(Math.Cos(a / 57.3) * rad, Math.Sin(a / 57.3) * (rad * 1.75)) + new Pt(3, 0), m = Geo.Mix(root, tip, .55); bool gold = i % 2 == 1;
            g.Add(Mat.Fx, Ink, p => { p.C.Poly(Geo.Ribbon(new[] { root, m, tip }, 2.6, 6.4, .6), gold ? GoldC : Ivory); p.C.Poly(Geo.Ribbon(new[] { Geo.Mix(root, tip, .2), Geo.Mix(root, tip, .6), Geo.Mix(root, tip, .9) }, 1.2, 3, .3), gold ? Gold.Light : White); p.C.Line(Geo.Mix(root, tip, .3), Geo.Mix(root, tip, .85), Rose); });
        }
        g.C.Poly(new Pt[] { new(8, 63), new(14, 54), new(32, 50), new(50, 54), new(56, 63) }, White); g.C.Poly(new Pt[] { new(12, 63), new(18, 57), new(32, 54), new(46, 57), new(52, 63) }, Gold.Light); g.C.Outline(Ink);
        var c = new PixelCanvas(64, 64); for (int y = 1; y < 64; y++) for (int x = 1; x < 63; x++) if (g.C.Get(x, y).A > 0) c.Set(x, y, g.C.Get(x, y)); return c;
    }
}

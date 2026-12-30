using ForgeCore;
using static CharacterForge.RapLook;
namespace CharacterForge;

/// <summary>What MC Bamboo throws, rolls, sprays and calls. Fat letters, paint, records, concrete. Danger always has a cream edge or core; a warning is thin, flat and see-through.</summary>
public static class RapStrips
{
    static readonly Rgba Dark = Rgba.Hex("1A1B22"), Mid = Rgba.Hex("2B2E3A");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }

    public static void Save(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "rap", "fx"); Directory.CreateDirectory(dir);
        var all = new (string id, int w, int h, int n, int fps, Func<int, PixelCanvas> draw)[]
        {
            ("rap_word", 64, 40, 8, 8, k => Word(new[] { "YO", "UH", "OK", "YEAH" }[k / 2], new[] { Lime, Sky, Tang, Rgba.Hex("E86AA8") }[k / 2], k % 2, false)), ("rap_word_back", 64, 40, 4, 14, k => Word("YO", GoldC, k, true)),
            ("rap_pulse", 48, 40, 4, 14, Pulse), ("rap_vinyl", 48, 48, 4, 16, Vinyl), ("rap_tag", 128, 128, 8, 14, Tag), ("rap_fist", 96, 192, 8, 14, Paw), ("rap_train_ghost", 960, 72, 8, 14, Train), ("rap_signal_low", 40, 48, 2, 6, SignalLow), ("rap_signal_high", 96, 64, 2, 6, SignalHigh)
        };
        foreach (var a in all)
        {
            var f = Enumerable.Range(0, a.n).AsParallel().AsOrdered().Select(a.draw).ToList(); PixelCanvas.Strip(f).SavePng(Path.Combine(dir, a.id + ".png")); File.WriteAllText(Path.Combine(dir, a.id + ".anims.json"), Props.Json(a.id, a.w, a.h, a.h / 2, a.fps, a.n));
            int up = a.w > 500 ? 2 : a.w > 90 ? 3 : 6, cols = a.w > 500 ? 1 : 4; Look(f, cols, up).SavePng(Path.Combine(prev, $"{a.id}_look.png"));
        }
    }
    static PixelCanvas Look(List<PixelCanvas> f, int cols, int up)
    {
        int w = f.Max(x => x.Width) + 4, h = f.Max(x => x.Height) + 4, rows = (f.Count + cols - 1) / cols; var o = new PixelCanvas(w * cols, h * rows);
        for (int i = 0; i < rows * cols; i++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex((i + i / cols) % 2 == 0 ? "23262E" : "3B404B")); if (i < f.Count) t.Blit(f[i], 2, 2); o.Blit(t, i % cols * w, i / cols * h); }
        return o.Upscale(up);
    }

    // ---- letters ---------------------------------------------------------------------------------------------------
    /// <summary>Strokes of a letter in a box from 0 to 1.</summary>
    static double[][] Strokes(char c) => c switch
    {
        'Y' => [[0, 0, .5, .5], [1, 0, .5, .5], [.5, .5, .5, 1]], 'O' => [[.2, 0, .8, 0], [.8, 0, 1, .25], [1, .25, 1, .75], [1, .75, .8, 1], [.8, 1, .2, 1], [.2, 1, 0, .75], [0, .75, 0, .25], [0, .25, .2, 0]],
        'U' => [[0, 0, 0, .75], [0, .75, .25, 1], [.25, 1, .75, 1], [.75, 1, 1, .75], [1, .75, 1, 0]], 'H' => [[0, 0, 0, 1], [1, 0, 1, 1], [0, .5, 1, .5]], 'K' => [[0, 0, 0, 1], [1, 0, .1, .55], [.35, .42, 1, 1]],
        'E' => [[0, 0, 0, 1], [0, 0, 1, 0], [0, .5, .8, .5], [0, 1, 1, 1]], 'A' => [[0, 1, 0, .3], [0, .3, .3, 0], [.3, 0, .7, 0], [.7, 0, 1, .3], [1, .3, 1, 1], [0, .62, 1, .62]], _ => []
    };
    static double Dist(Pt p, Pt a, Pt b) { Pt d = b - a, v = p - a; double t = Math.Clamp((v.X * d.X + v.Y * d.Y) / Math.Max(1e-6, d.X * d.X + d.Y * d.Y), 0, 1); return (v - d * t).Length; }
    /// <summary>One fat letter: ink around it, bright on top, colored below.</summary>
    internal static void Letter(PixelCanvas c, char ch, Pt mid, double w, double h, double fat, double tilt, Rgba top, Rgba low)
    {
        var s = Strokes(ch).Select(q => (mid + new Pt((q[0] - .5) * w, (q[1] - .5) * h).Rotate(tilt), mid + new Pt((q[2] - .5) * w, (q[3] - .5) * h).Rotate(tilt))).ToArray();
        for (int pass = 0; pass < 2; pass++) for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            Pt p = new(x + .5, y + .5); double d = s.Min(q => Dist(p, q.Item1, q.Item2)); if (pass == 0) { if (d < fat + 1.7 || s.Min(q => Dist(p - new Pt(1.4, 1.8), q.Item1, q.Item2)) < fat + 1) c.Set(x, y, Ink); continue; }
            if (d >= fat) continue; double u = ((p - mid).Rotate(-tilt).Y) / h + .5; c.Set(x, y, u < .52 ? top : d > fat - 1.1 && u > .9 ? Rgba.Lerp(low, Ink, .3) : low);
        }
    }
    /// <summary>A solid brick with a word on its face: thick, bevelled, framed. It wobbles like something with weight, and it is as good hit from either side.</summary>
    internal static PixelCanvas Word(string text, Rgba col, int k, bool back)
    {
        var c = new PixelCanvas(64, 40); Rgba low = Rgba.Lerp(col, Ink, .45), side = Rgba.Lerp(col, Ink, .68), hi = Rgba.Lerp(col, White, .55), face = back ? Gold.Mid : col; double tilt = back ? new[] { -3, 0, 3, 0 }[k] : k == 0 ? -2 : 2; int bob = back ? 0 : k;
        Pt m = new(32, 18.5 + bob); for (int y = 0; y < 40; y++) for (int x = 0; x < 64; x++)
        {
            Pt q = (new Pt(x + .5, y + .5) - m).Rotate(-tilt); double ax = Math.Abs(q.X), ay = Math.Abs(q.Y); bool Box(double dy, double hw, double hh) => ax < hw && Math.Abs(q.Y - dy) < hh && ax + Math.Abs(q.Y - dy) < hw + hh - 4;
            if (Box(0, 29.5, 15)) { bool rim = !Box(0, 27.3, 12.8), bevel = !Box(0, 25.6, 11.1); c.Set(x, y, rim ? Cream : bevel ? (q.Y < 0 || q.X < -24 ? hi : low) : q.Y > 3.5 && ((int)(q.X + 90) + (int)(q.Y + 40)) % 4 == 0 ? low : Rgba.Lerp(face, Ink, back ? .12 : .3)); }
            else if (Box(4, 29.5, 15)) c.Set(x, y, (int)(q.X + 64) % 12 == 0 ? Ink : side); // the thickness of the block
        }
        c.Outline(Ink); int n = text.Length; double w = n == 2 ? 13.5 : 6.6, h = 14, fat = n == 2 ? 3.6 : 2.2, step = n == 2 ? 24 : 12.6;
        for (int i = 0; i < n; i++) Letter(c, text[i], m + new Pt((i - (n - 1) / 2.0) * step, (i % 2 == 0 ? -.7 : .7)).Rotate(tilt), w, h, fat, tilt + (n == 2 ? (i == 0 ? -5 : 5) : i % 2 == 0 ? -3 : 3), White, back ? Gold.Light : Cream);
        // a glint runs over it; the returned one burns
        if (back) for (int i = 0; i < 12; i++) { int x = 3 + (Noise(i, 3) + k * 15) % 58, y = i % 2 == 0 ? 1 + Noise(i, k) % 3 : 37 - Noise(i, k) % 2; c.Rect(x, y, 2, 1, i % 3 == 0 ? White : GoldC); }
        int gx = back ? 8 + k * 14 : k == 0 ? 7 : 55, gy = back ? 6 : 7 + bob; for (int i = -3; i <= 3; i++) { c.Set(gx + i, gy, White); c.Set(gx, gy + i, White); } return c;
    }

    // ---- the pulse: a bass hit running through a concrete floor ----------------------------------------------------------
    static PixelCanvas Pulse(int k)
    {
        var c = new PixelCanvas(48, 40);
        for (int y = 0; y < 40; y++) for (int x = 0; x < 48; x++)
        {
            // a rolling crest: long back on the left, steep face on the right
            double u = (x + .5) / 47, top = u < .7 ? 37 - 35 * Math.Pow(u / .7, 1.35) : 2 + 37 * Math.Pow((u - .7) / .3, 2.1), d = y + .5 - top + Sin(u * 2 - k * .25) * .6; if (d < 0) continue; Pt q = new Pt(x + .5, y + .5) - new Pt(31, 27); double r = q.Length; int ring = (int)Math.Floor((r - k * 1.75 + 70) / 3.5) % 2;
            double front = Math.Max(0, (u - .62) / .38) * 3.2; Rgba v = d < 1.6 + front * .5 ? White : d < 3.4 + front ? Cream : d < 5.2 + front * 1.2 ? GoldC : d < 6.8 + front * 1.3 ? BrassC : r < 3.6 ? White : r < 6 ? Lime : ring == 0 ? Jade : Rgba.Hex("1E3A34"); c.Set(x, y, v);
        }
        // slabs thrown up by it
        foreach (var (x, y, s, t) in new[] { (5.0, 35.0, 4.5, 20), (13, 33, 5.5, 50), (24, 36, 5, 10), (35, 35, 5.5, 70), (44, 36, 4, 35) }) { double b = Sin(k * .25 + x * .13) * 1.3; var v = Enumerable.Range(0, 5).Select(i => new Pt(x, y + b) + Geo.Dir(t + k * 12 + i * 72, s * (.75 + Noise(i, (int)x) / 700.0))).ToArray(); c.Poly(v.Select(p => p + (p - new Pt(x, y + b)) * .28).ToArray(), Ink); c.Poly(v, Fog); c.Poly(v.Select(p => p + new Pt(.8, 1.6)).ToArray(), (px, py) => c.Get(px, py) == Fog ? Concrete : Rgba.Clear); }
        c.Outline(Ink); for (int i = 0; i < 6; i++) { int x = 2 + (Noise(i, 2) % 26 + 26 - k * 5) % 26, y = 6 + Noise(i, 5) % 18; if (c.Get(x, y).A == 0) c.Rect(x, y, 4, 1, i % 2 == 0 ? GoldC : Fog); } return c;
    }

    static PixelCanvas Vinyl(int k)
    {
        var c = new PixelCanvas(48, 48); double a0 = k * 45;
        for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++)
        {
            double dx = x + .5 - 24, dy = y + .5 - 24, r = Math.Sqrt(dx * dx + dy * dy); if (r > 23) continue; double w = Math.Atan2(dy, dx) * 57.29578 - a0, h = Math.Abs(((w % 180) + 270) % 180 - 90), lab = ((w % 180) + 180) % 180; // the same after half a turn, so four frames close the loop
            c.Set(x, y, r > 22 ? Ink : r > 20.2 ? White : r > 18.8 ? Cream : r > 17.6 ? Tang : r < 1.8 ? Ink : r < 7.6 ? (r > 6.4 ? Cream : lab < 90 ? Tang : GoldC) : h < 9 ? Cream : h < 17 ? Fog : (int)(r * 1.0) % 3 == 0 ? Rgba.Hex("454A58") : Dark);
        }
        for (int i = 0; i < 7; i++) { int x = 2 + (Noise(i, k) % 20), y = 44 - Noise(i, k + 7) % 8; if (c.Get(x, y).A == 0) c.Rect(x, y, 2, 1, i % 2 == 0 ? Cream : GoldC); } return c;
    }

    // ---- a tag, and what comes out of it ---------------------------------------------------------------------------------------
    static readonly Pt[] Crown = { new(26, 96), new(16, 38), new(43, 64), new(64, 22), new(85, 64), new(112, 38), new(102, 96), new(26, 96) };
    static PixelCanvas Tag(int f)
    {
        var c = new PixelCanvas(128, 128);
        if (f < 4)
        {
            // drawn line by line in thin mist, then it fills from below. Nothing solid: you may stand in it.
            double len = 0; for (int i = 0; i < 7; i++) len += (Crown[i + 1] - Crown[i]).Length; double want = len * new[] { .4, .8, 1, 1 }[f], run = 0; Pt nib = Crown[0];
            if (f >= 2) for (int y = 20; y < 98; y++) for (int x = 10; x < 118; x++) { bool ins = false; for (int i = 0, j = 6; i < 7; j = i++) if (Crown[i].Y > y != Crown[j].Y > y && x < (Crown[j].X - Crown[i].X) * (y - Crown[i].Y) / (Crown[j].Y - Crown[i].Y) + Crown[i].X) ins = !ins; if (ins && y > (f == 2 ? 72 : 46) + Noise(x / 3, 4) / 40 && Noise(x, y) < (f == 2 ? 60 : 85)) c.Set(x, y, Lime.WithAlpha(120)); }
            for (int i = 0; i < 7; i++) { Pt d = Crown[i + 1] - Crown[i]; double l = d.Length; for (double t = 0; t < l; t += .7) { if (run + t > want) break; nib = Crown[i] + d * (t / l); c.Rect((int)nib.X, (int)nib.Y, 2, 2, Lime.WithAlpha(190)); int z = (int)(t * 3) + i * 90; if (z % 3 == 0) c.Set((int)nib.X + Noise(z, 1) % 11 - 5, (int)nib.Y + Noise(z, 2) % 11 - 5, Jade.WithAlpha(170)); } run += l; }
            if (f < 2) for (int j = 0; j < 40; j++) c.Set((int)nib.X + Noise(j, f) % 17 - 8, (int)nib.Y + Noise(j, f + 9) % 17 - 8, Sky.WithAlpha(210)); else foreach (var (x, y0) in new[] { (34, 97), (58, 97), (88, 97) }) for (int j = 0; j < (f - 1) * 6 + x % 5; j++) c.Set(x, y0 + j, Lime.WithAlpha(150));
            return c;
        }
        int k = f - 4; double size = new[] { 52, 61, 62, 62 }[k]; double[] at = Enumerable.Range(0, 14).Select(s => s * 25.7 + Noise(s, 21) / 15.0).ToArray();
        for (int y = 1; y < 127; y++) for (int x = 1; x < 127; x++)
        {
            double dx = x + .5 - 64, dy = y + .5 - 64, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) * 57.29578 + 180; int s = 0; double off = 999; for (int i = 0; i < 14; i++) { double z = Math.Abs(((a - at[i]) % 360 + 540) % 360 - 180); if (z < off) { off = z; s = i; } } bool big = Noise(s, 5) > 110; double wide = big ? 9 : 5.5, arm = Math.Exp(-off * off / (wide * wide)), edge = size * (.68 + Math.Sin(a / 57.3 * 3 + 1) * .03 + arm * (big ? .3 : .14)); double knob = (new Pt(dx, dy) - Geo.Dir(at[s] - 180, size * (big ? .93 : .9))).Length;
            bool inS = r < edge || knob < (big ? 5.5 : 2.2 + Noise(s, 9) / 120.0); if (!inS) continue; double hole = new[] { 0, 0, 20, 42 }[k] * (.8 + arm * .35); if (r < hole) continue; if (k == 3 && Noise(x / 3, y / 3) < 70) continue;
            double e = edge - r; int zone = (int)(a / 90 + .3) % 4; Rgba col = zone switch { 0 => Lime, 1 => Sky, 2 => Tang, _ => GoldC };
            c.Set(x, y, e < 2.2 || knob < 2 && r > edge ? White : e < 4.5 ? Cream : k < 2 && r < size * .34 ? White : k < 2 && r < size * .46 ? Cream : k >= 2 && r < hole + 3 ? Cream : Noise((int)(a / 9), 3) > 150 && r < edge * .85 ? Rgba.Lerp(col, White, .35) : col);
        }
        c.Outline(Ink); for (int i = 0; i < 16; i++) { Pt p = new Pt(64, 64) + Geo.Dir(i * 22.5 + 5, 54 + k * 2 + Noise(i, k) / 60.0); if (c.Get((int)p.X, (int)p.Y).A == 0) c.Ellipse(p, 1.8, 1.8, i % 2 == 0 ? Cream : Lime); } return c;
    }

    // ---- the mural's fist --------------------------------------------------------------------------------------------------------
    static PixelCanvas Paw(int f)
    {
        var c = new PixelCanvas(96, 192); int k = f % 4;
        if (f < 4)
        {
            // flat on the wall: only a faint print of a paw, a dotted edge, one long drip and a puddle
            void Pad(double x, double y, double rx, double ry) { for (int j = (int)(y - ry - 2); j <= y + ry + 2; j++) for (int i = (int)(x - rx - 2); i <= x + rx + 2; i++) { double d = Math.Pow((i + .5 - x) / rx, 2) + Math.Pow((j + .5 - y) / ry, 2); if (d < 1) { if ((i + j) % 2 == 0) c.Set(i, j, Jade.WithAlpha(105)); if (d > .8 && ((i * 3 + j * 5) / 7 + k) % 3 != 0) c.Set(i, j, Lime.WithAlpha(150)); } } }
            Pad(48, 118, 26, 21); Pad(17, 92, 9, 11); Pad(37, 78, 9.5, 12); Pad(60, 78, 9.5, 12); Pad(80, 92, 9, 11);
            int drip = 142 + k * 13; for (int y = 138; y < Math.Min(186, drip); y++) { c.Set(48, y, Lime.WithAlpha(170)); c.Set(49, y, Jade.WithAlpha(170)); } c.Rect(47, Math.Min(184, drip), 4, 4, Lime.WithAlpha(200)); double w = 14 + k * 9; for (int x = (int)(48 - w); x < 48 + w; x++) { c.Set(x, 189, Lime.WithAlpha(170)); if (Math.Abs(x - 48) < w * .6) c.Set(x, 190, Jade.WithAlpha(190)); if ((x + k) % 9 == 0) c.Set(x, 187 - x % 3, Lime.WithAlpha(150)); } return c;
        }
        double sq = new[] { 5, 0, 1, 0 }[k]; Ramp ink = Ramp.Of("0A0C12", "15161E", "252833", "3E4456", "76809A"); var g = new Fig(96, 192);
        // forearm falling out of the wall, painted with a dry brush, a gold band at the wrist
        g.Add(Mat.Hair, Cream, t => { t.Shape(new Pt[] { new(12, 3), new(84, 3), new(80, 60), new(84, 112), new(12, 112), new(16, 60) }).Form(ink, 4, 9, 1); for (int i = 0; i < 26; i++) { int x = 16 + i * 5 % 66, y = 6 + Noise(i, 3) % 70, l = 14 + Noise(i, 4) / 8; for (int j = 0; j < l; j++) if (t.In(x, y + j) && (j * 7 + i) % 9 > 1) t.C.Set(x, y + j, i % 5 == 0 ? Rgba.Hex("2F7D4F") : i % 5 == 1 ? Rgba.Hex("2A5F86") : ink.Light); } });
        g.Add(Mat.Gold, Ink, t => { t.Shape(new Pt[] { new(8, 96 + sq), new(88, 96 + sq), new(89, 108 + sq), new(7, 108 + sq) }).Form(Gold, 2, 3, 1); for (int x = 10; x < 88; x += 9) t.Stroke(Brass.Dark, new(x, 97 + sq), new(x + 5, 107 + sq)); });
        // the fist, knuckles down
        g.Add(Mat.Hair, Ink, t =>
        {
            t.Shape(new Pt[] { new(9, 112 + sq), new(30, 106 + sq), new(68, 106 + sq), new(88, 113 + sq), new(93, 140 + sq), new(91, 172), new(82, 187), new(12, 187), new(4, 170), new(3, 138 + sq) }, true).Form(ink, 5, 10, 2);
            for (int i = 1; i < 4; i++) { double x = 4 + i * 22; t.Stroke(ink.Line, new(x, 146 + sq), new(x + 1, 187)); t.Stroke(ink.Line, new(x + 1, 146 + sq), new(x + 2, 187)); t.Stroke(ink.Hi, new(x + 3, 150 + sq), new(x + 3, 162 + sq)); }
            t.Stroke(ink.Line, new(6, 146 + sq), new(28, 141 + sq), new(50, 143 + sq), new(72, 141 + sq), new(91, 147 + sq)); t.Stroke(ink.Hi, new(10, 124 + sq), new(30, 114 + sq), new(52, 113 + sq));
        });
        // thumb folded over, brush strokes of street color
        g.Add(Mat.Hair, ink.Line, t => t.Ribbon(new Pt[] { new(20, 126 + sq), new(44, 134 + sq), new(62, 130 + sq) }, 9, 10, 8).Form(ink, 3, 5, 1));
        foreach (var (x, y, l, q) in new[] { (12, 156, 20, Lime), (36, 160, 16, Sky), (58, 154, 22, Tang), (80, 160, 14, Lime), (30, 118, 12, GoldC) }) for (int j = 0; j < l; j++) for (int i = 0; i < 5; i++) if ((j * 3 + i * 5) % 7 > 1 && g.C.Get(x + i, y + j).A > 0) g.C.Set(x + i, y + j, j > l * .7 ? Rgba.Lerp(q, Ink, .35) : q);
        var o = g.C; o.Outline(Cream); o.Outline(White); o.Outline(Ink);
        // cracks and paint where it landed, drips off the wrist
        for (int x = 1; x < 95; x++) { int h = (k == 0 ? 7 : 4) + Noise(x / 3, k) / (k == 0 ? 22 : 50); if (x is < 14 or > 82 || k == 0) for (int j = 0; j < h; j++) o.Set(x, 190 - j, j > h - 3 ? White : j > h / 2 ? Cream : (x / 6 % 3) switch { 0 => Lime, 1 => Sky, _ => Tang }); else { o.Set(x, 190, Cream); o.Set(x, 189, Cream); } }
        foreach (int x in new[] { 22, 51, 73 }) { int l = 4 + (k * 5 + x) % 14; for (int j = 0; j < l; j++) o.Set(x, 109 + (int)sq + j, GoldC); o.Rect(x - 1, 109 + (int)sq + l, 3, 3, GoldC); } return o;
    }

    // ---- the last train ------------------------------------------------------------------------------------------------------------
    static PixelCanvas Train(int f)
    {
        const int W = 960, H = 72, P = 240; var c = new PixelCanvas(W, H); int k = f % 4;
        if (f < 4)
        {
            // two rails begin to shine, dust hops on them
            for (int x = 0; x < W; x++) { int g = ((x - k * 24) % 96 + 96) % 96; Rgba q = g < 26 ? Cream : g < 52 ? GoldC : BrassC; c.Set(x, 70, q.WithAlpha(190)); if (g < 52) c.Set(x, 69, GoldC.WithAlpha(100)); c.Set(x, 64, Rgba.Lerp(q, Concrete, .5).WithAlpha(150)); if (x % 24 < 7) { c.Set(x - 1, 66, BrassC.WithAlpha(90)); c.Set(x, 67, BrassC.WithAlpha(90)); } }
            for (int i = 0; i < 90; i++) { int x = Noise(i, 1) + i * 97 % 720, t = (k + i) % 4, y = 62 - new[] { 0, 6, 8, 3 }[t] - Noise(i, 4) % 5; c.Rect(x, y, 2, i % 3 == 0 ? 2 : 1, (i % 4 == 0 ? Cream : Fog).WithAlpha(170)); } return c;
        }
        // one painted car is a quarter of the band; a quarter of a car per frame closes the loop
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int u = ((x - k * P / 4) % P + P) % P; Rgba q; int car = 0;
            if (y < 2 || y >= H - 2) q = y is 0 or H - 1 ? Cream : White; else if (y < 4 || y >= H - 4) q = GoldC;
            else if (u < 8) q = u is < 2 or > 5 ? Ink : Concrete; // the gap between two cars
            else
            {
                double wave = Math.Sin(u * Math.PI * 2 / P * 3 + 1) * 5; bool win = y is > 10 and < 30 && u is > 18 and < 226 && (u - 18) % 26 < 19, frame = y is > 8 and < 32 && u is > 16 and < 228 && (u - 16) % 26 < 23;
                q = win ? (y < 14 ? White : (u + y) % 26 < 6 ? White : Rgba.Hex("FFE7A0")) : frame ? Ink : y < 8 ? Fog : y > 63 ? Dark : y > 34 + wave && y < 58 + wave * .5 ? (y - wave < 41 ? Lime : y - wave < 49 ? Sky : Tang) : Rgba.Hex("2C5E58");
                if (!win && !frame && Noise(u / 7, y) < 34) q = Rgba.Lerp(q, White, .35); if (y > 61 && y < 68) { int w = (u - 30) % 60; if (u > 30 && w < 16) q = Math.Abs(w - 8) + Math.Abs(y - 64) < 7 ? (((w + y + k) & 3) == 0 ? Cream : Fog) : q; }
            }
            c.Set(x, y, q); _ = car;
        }
        // fat letters on every car, and wind in front of all of it
        for (int n = -1; n < 5; n++) { int x0 = n * P + k * P / 4; for (int i = 0; i < 4; i++) BlitLetter(c, "YEAH"[i], x0 + 74 + i * 31, 46 + (i % 2 == 0 ? -1 : 2), i % 2 == 0 ? -6 : 6); }
        for (int i = 0; i < 60; i++) { int y = 6 + Noise(i, 2) * 60 / 255, x = ((Noise(i, 3) * 4 + i * 37 + k * 240) % W + W) % W, l = 30 + Noise(i, 5) / 4; for (int j = 0; j < l; j++) if ((j + i) % 5 != 0) c.Set((x + j) % W, y, (i % 3 == 0 ? White : Cream).WithAlpha(120)); }
        return c;
    }
    static readonly Dictionary<(char, double), PixelCanvas> letters = "YEAH".SelectMany(ch => new[] { -6.0, 6 }.Select(t => (ch, t))).ToDictionary(q => q, q => { var t = new PixelCanvas(44, 34); Letter(t, q.ch, new(21, 16), 15, 15, 4.2, q.t, White, Cream); return t; });
    static void BlitLetter(PixelCanvas c, char ch, int x, int y, double tilt) => c.Blit(letters[(ch, tilt)], x - 21, y - 16);

    // ---- signals over the train roof ----------------------------------------------------------------------------------------------------
    static void Lamp(PixelCanvas c, double x, double y, double r, bool on, Rgba col) { c.Ellipse(new(x, y), r + 2, r + 2, Ink); c.Ellipse(new(x, y), r + .8, r + .8, Fog); c.Ellipse(new(x, y), r, r, on ? col : Rgba.Lerp(col, Ink, .55)); c.Ellipse(new(x - r * .25, y - r * .3), r * .45, r * .4, on ? White : Rgba.Lerp(col, Ink, .2)); }
    static PixelCanvas SignalLow(int k)
    {
        var g = new Fig(40, 48); Ramp s = Ramp.Of("0B0C10", "3B404B", "7D8796", "B4BCC6", "FFF3D6");
        g.Add(Mat.Metal, Ink, t => { t.Shape(new Pt[] { new(3, 15), new(37, 15), new(37, 47), new(3, 47) }).Form(s, 2, 4, 1); });
        g.Add(Mat.Metal, Ink, t => t.Shape(new Pt[] { new(1.5, 41), new(38.5, 41), new(38.5, 48), new(1.5, 48) }).Form(s, 1, 2)); var c = g.C;
        for (int y = 30; y < 39; y++) for (int x = 5; x < 35; x++) c.Set(x, y, ((x + y) / 5) % 2 == 0 ? GoldC : Dark); // hazard band
        foreach (int x in new[] { 6, 33 }) foreach (int y in new[] { 19, 44 }) c.Rect(x, y, 2, 2, Cream); c.Rect(9, 24, 22, 1, Dark); c.Rect(9, 27, 22, 1, Dark);
        g.Add(Mat.Metal, Ink, t => t.Shape(new Pt[] { new(15, 10), new(25, 10), new(27, 16), new(13, 16) }).Form(s, 1, 1)); Lamp(c, 20, 8, 5.4, k == 0, Tang); if (k == 0) foreach (int a in new[] { 180, 215, 325, 0 }) c.Line(new Pt(20, 8) + Geo.Dir(a, 10), new Pt(20, 8) + Geo.Dir(a, 15), Cream);
        for (int x = 3; x < 37; x++) if (Math.Abs(x - 20) > 8) { c.Set(x, 15, White); c.Set(x, 16, Cream); } for (int y = 15; y < 41; y++) { c.Set(3, y, Cream); c.Set(36, y, Cream); } c.Outline(Ink); return c;
    }
    static PixelCanvas SignalHigh(int k)
    {
        var c = new PixelCanvas(96, 64); double sway = k == 0 ? -2 : 2; double X(double x, double y) => x + sway * (y / 64) + (k == 0 ? 0 : 0);
        foreach (int x in new[] { 18, 76 }) for (int y = 0; y < 16; y++) { bool link = y / 3 % 2 == 0; int q = (int)X(x, y); c.Rect(q - 2, y, 5, 1, Ink); c.Rect(q - (link ? 1 : 0), y, link ? 3 : 1, 1, Fog); }
        for (int y = 13; y < 63; y++) for (int x = 0; x < 96; x++)
        {
            double q = x + .5 - X(48, y), v = y - 13; if (Math.Abs(q) > 45.5) continue; double e = Math.Min(45.5 - Math.Abs(q), Math.Min(v, 49 - v)); bool chevron = Math.Abs(v - 21) < 13 && Math.Abs(((q + Math.Abs(v - 21) + 90) % 24 + 24) % 24 - 8) < 5;
            c.Set(x, y, e < 1 ? Ink : v > 45 ? White : e < 3 ? Cream : v > 41 ? BrassC : v > 38 ? GoldC : e < 5 ? Dark : chevron && Math.Abs(q) < 34 ? GoldC : v < 8 ? Concrete : Mid);
        }
        foreach (int s in new[] { -1, 1 }) Lamp(c, X(48, 50) + s * 38, 34, 3.6, (s > 0) == (k == 0), Tang); return c;
    }
}

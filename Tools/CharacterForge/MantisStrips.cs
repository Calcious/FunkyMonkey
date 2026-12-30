using System.IO.Compression;
using ForgeCore;
using static CharacterForge.MantisLook;
namespace CharacterForge;

/// <summary>His effects as strips of their own: the gold records with the marks of the eight he robbed, the cuts, the contract, the glint.</summary>
public static class MantisStrips
{
    public const string Table = """
| Strip | Cell, pivot | Clips | Use |
|---|---|---|---|
| mantis_record_<boss> (metal_goat, synth_hawk, kurt_crowbain, bass_peacock, mc_bamboo, punk_rat, emo_owl, electro_pop_flamingo, funky) | 96x96, middle | flip 10 at 20 fps once, loop 12 at 12 fps, away 6 at 20 fps once | the record that flips up before a cover, the mark is readable from frame 6 of flip (30 %) |
| mantis_line, mantis_line_steep | 352x176, 176x208, middle | warn 6 at 12 fps loop, close 6 at 20 fps once | one thin diagonal from bottom left to top right (mirror it for the other way); close hits on frame 1 (17 %) |
| mantis_arc | 160x144, middle | loop 6 at 20 fps, play once | a claw cut without him, opening to the right; hits on frames 0 to 2 |
| mantis_contract | 32x40, foot line | fall 8 at 12 fps loop, stuck 4 at 6 fps loop, torn 6 at 14 fps once | flutters down / lies on the floor and holds whoever stands on it / cut by Funky |
| mantis_glint | 64x64, middle | loop 6 at 24 fps, play once | the signal in the places of final_cut; brightest on frame 1 |
| mantis_leaf | 16x16, middle | loop 6 at 12 fps | a single leaf, for leaf_sway |

""";
    static readonly (string id, string mark)[] Bosses = { ("metal_goat", "metal_goat"), ("synth_hawk", "synth_hawk"), ("kurt_crowbain", "kurt_crowbain"), ("bass_peacock", "bass_peacock"), ("mc_bamboo", "mc_bamboo"), ("punk_rat", "punk_rat"), ("emo_owl", "emo_owl"), ("electro_pop_flamingo", "flamingo"), ("funky", "funky") };
    static readonly Rgba Paper = Rgba.Hex("8A8878");
    public static void Save(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "mantis", "fx"); Directory.CreateDirectory(dir);
        void Write(string id, int w, int h, int foot, params (string name, int fps, bool loop, List<PixelCanvas> f)[] clips)
        {
            foreach (var c in clips) { if (c.f.Any(p => p.Width != w || p.Height != h)) throw new Exception(id); PixelCanvas.Strip(c.f).SavePng(Path.Combine(dir, $"{id}_{c.name}.png")); }
            File.WriteAllText(Path.Combine(dir, id + ".anims.json"), $"{{\n  \"id\":\"{id}\",\"frameWidth\":{w},\"frameHeight\":{h},\"footY\":{foot},\n  \"clips\":[\n{string.Join(",\n", clips.Select(c => $"    {{\"name\":\"{c.name}\",\"file\":\"{id}_{c.name}.png\",\"frames\":{c.f.Count},\"fps\":{c.fps},\"loop\":{(c.loop ? "true" : "false")}}}"))}\n  ]\n}}\n");
            var all = clips.SelectMany(c => c.f).ToList(); int cols = Math.Max(1, 1400 / (w + 4)); cols = Math.Min(cols, all.Count); var o = new PixelCanvas(cols * (w + 4), (all.Count + cols - 1) / cols * (h + 4)); for (int i = 0; i < all.Count; i++) { var t = new PixelCanvas(w + 4, h + 4); t.Fill((i + i / cols) % 2 == 0 ? Stage : StageB); t.Blit(all[i], 2, 2); o.Blit(t, i % cols * (w + 4), i / cols * (h + 4)); } o.Upscale(w > 100 ? 1 : w > 60 ? 2 : 4).SavePng(Path.Combine(prev, id + "_look.png"));
        }
        static List<PixelCanvas> F(int n, Func<int, PixelCanvas> d) => Enumerable.Range(0, n).Select(d).ToList(); var row = new List<PixelCanvas>();
        foreach (var (id, mark) in Bosses)
        {
            var m = Fit(Mark(Path.Combine(art, "VFX", $"mark_{mark}.png"), 88, 2)); double[] tilt = { .06, -.35, -.8, -.98, -.5, .1, .62, .92, 1, 1 }; int[] y = { 34, 20, 6, -5, -9, -8, -5, -2, 1, 0 }; row.Add(Record(m, 1, 0, -60));
            Write("mantis_record_" + id, 96, 96, 48, ("flip", 20, false, F(10, k => Record(m, tilt[k], y[k], -90 + k * 14, k == 8 ? 1 : k == 9 ? 2 : 0))), ("loop", 12, true, F(12, k => Record(m, 1, (int)Math.Round(Math.Sin(k / 12.0 * 6.283) * 1.4), 36 + k * 15))), ("away", 20, false, F(6, k => Record(m, new[] { .9, .5, .08, -.5, -.9, -.4 }[k], new[] { -3, -6, -4, 6, 22, 42 }[k], -60))));
        }
        var sheet = new PixelCanvas(row.Count * 100, 100); for (int i = 0; i < row.Count; i++) { var t = new PixelCanvas(100, 100); t.Fill(i % 2 == 0 ? Stage : StageB); t.Blit(row[i], 2, 2); sheet.Blit(t, i * 100, 0); } sheet.Upscale(3).SavePng(Path.Combine(prev, "mantis_records.png"));
        foreach (var (id, w, h) in new[] { ("mantis_line", 352, 176), ("mantis_line_steep", 176, 208) }) Write(id, w, h, h / 2, ("warn", 12, true, F(6, k => Hang(w, h, k))), ("close", 20, false, F(6, k => Shut(w, h, k))));
        Write("mantis_arc", 160, 144, 72, ("loop", 20, false, F(6, Claw))); Write("mantis_contract", 32, 40, 2, ("fall", 12, true, F(8, k => Sheet(k / 8.0))), ("stuck", 6, true, F(4, Stuck)), ("torn", 14, false, F(6, Torn))); Write("mantis_glint", 64, 64, 32, ("loop", 24, false, F(6, k => Star(new[] { 15, 29, 22, 14, 8, 3 }[k], k)))); Write("mantis_leaf", 16, 16, 8, ("loop", 12, true, F(6, Leaf)));
    }

    // tilt 1 faces you, 0 is on edge, below 0 you see the back
    static PixelCanvas Record(PixelCanvas mark, double tilt, int dy, double sheen, int shine = 0)
    {
        var c = new PixelCanvas(96, 96); double r = 43, ry = Math.Max(2, r * Math.Abs(tilt)); Pt m = new(48, 48 + dy); bool back = tilt < 0; if (ry < 8) c.Ellipse(m + new Pt(0, 1), r, ry + 1, Gold.Dark);
        c.Ellipse(m, r, ry, (u, v) => { double d = Math.Sqrt(u * u + v * v) * r; if (d > 42) return Gold.Dark; if (d < 31) return d > 29.8 ? Gold.Light : back ? d < 2 ? Ink : DarkGreen : Ivory; if (d is > 36 and < 37.2) return Gold.Dark; return MantisLook.Disc(u, v, r, sheen, back ? GoldFar : Gold, DarkGreen); });
        if (!back && ry > 14) for (int y = -(int)ry; y <= ry; y++) { int sy = (int)Math.Floor(y / Math.Abs(tilt) + 30); if (sy < 0 || sy >= 60) continue; for (int x = 0; x < 60; x++) { var p = mark.Get(x, sy); double d = Math.Sqrt((x - 30) * (x - 30) + (sy - 30) * (sy - 30)); if (p.A > 127 && d < 29.4) c.Set(48 - 30 + x, (int)(m.Y + y), p); } }
        c.Outline(Ink); if (shine > 0) { var s = Star(shine == 1 ? 14 : 8, 0); c.Blit(s, 72 - 32, 22 - 32 + dy); } return c;
    }
    static PixelCanvas Star(int r, int k)
    {
        var c = new PixelCanvas(64, 64); for (int i = -r; i <= r; i++) { double t = Math.Abs(i) / (double)r; int w = (int)Math.Round((1 - t) * (1 - t) * r * .17); for (int j = -w; j <= w; j++) { Rgba q = t > .72 || w > 1 && Math.Abs(j) == w ? GoldC : White; c.Set(32 + i, 32 + j, q); if (Math.Abs(i) <= r * .8) c.Set(32 + j, 32 + i, q); } if (Math.Abs(i) < r * .3) { c.Set(32 + i, 32 + i, Champagne); c.Set(32 + i, 32 - i, Champagne); } } if (r > 20) { double d = r * .62; for (int a = 0; a < 360; a += 8) if (a / 8 % 3 != 0) { Pt p = new Pt(32.5, 32.5) + Geo.Dir(a, d); c.Set((int)p.X, (int)p.Y, k == 1 ? Champagne : GoldC); } } return c;
    }
    // Hangs in the air as thin as a hair, a bead of light runs along it.
    static PixelCanvas Hang(int w, int h, int k)
    {
        var c = new PixelCanvas(w, h); Pt a = new(6, h - 6), b = new(w - 6, 6), d = b - a; double len = d.Length; Pt u = d * (1 / len), n = new(-u.Y, u.X); for (double s = 0; s < len; s += .5) { Pt p = a + u * s; double q = (s / len * 6 - k + 12) % 6, end = Math.Min(s, len - s); c.Set((int)p.X, (int)p.Y, White); if (end > 24) { c.Set((int)(p.X + n.X * 1.4), (int)(p.Y + n.Y * 1.4), GoldC); c.Set((int)(p.X - n.X * 1.4), (int)(p.Y - n.Y * 1.4), Ink); } if (q < .35 && end > 10) foreach (double z in new[] { -2.4, -1.4, 1.4, 2.4 }) c.Set((int)(p.X + n.X * z), (int)(p.Y + n.Y * z), Champagne); }
        foreach (Pt p in new[] { a, b }) for (int i = -4; i <= 4; i++) { c.Set((int)p.X + i, (int)p.Y, Math.Abs(i) < 2 ? White : GoldC); c.Set((int)p.X, (int)p.Y + i, Math.Abs(i) < 2 ? White : GoldC); } return c;
    }
    static PixelCanvas Shut(int w, int h, int k)
    {
        var c = new PixelCanvas(w, h); Pt a = new(4, h - 4), b = new(w - 4, 4), d = b - a; double len = d.Length; Pt u = d * (1 / len), n = new(-u.Y, u.X); double fat = new[] { 3.0, 9, 7, 4, 2, .8 }[k];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { Pt q = new Pt(x + .5, y + .5) - a; double s = (q.X * u.X + q.Y * u.Y) / len, z = Math.Abs(q.X * n.X + q.Y * n.Y); if (s is < 0 or > 1) continue; double t = fat * Math.Pow(Math.Sin(s * Math.PI), .55); if (k > 3 && (int)(s * 40 + k * 3) % 5 < k - 2) continue; if (z < t) c.Set(x, y, z < t * .45 ? White : z < t * .68 ? Champagne : z < t * .88 ? GoldC : DeepGold); }
        if (k is >= 1 and < 5) for (int i = 0; i < 12; i++) { double s = (i + .5) / 12, side = i % 2 == 0 ? 1 : -1; Pt p = a + d * s + n * (side * (6 + k * 4 + MantisClips.Noise(i, 3) / 50.0)); for (double z = 0; z < 5 - k * .7; z += .5) c.Set((int)(p.X + n.X * side * z + u.X * z), (int)(p.Y + n.Y * side * z + u.Y * z), i % 3 == 0 ? White : GoldC); } return c;
    }
    static PixelCanvas Claw(int k)
    {
        var c = new PixelCanvas(160, 144); double w = new[] { 13.0, 17, 13, 8, 4, 1.6 }[k], from = new[] { -120.0, -118, -100, -70, -34, 0 }[k], to = new[] { -10.0, 66, 74, 76, 78, 78 }[k]; Pt m = new(74, 74);
        for (int y = 0; y < 144; y++) for (int x = 0; x < 160; x++) { Pt q = new Pt(x + .5, y + .5) - m; double u = q.X / 80, v = q.Y / 68, r = Math.Sqrt(u * u + v * v); if (r is > 1 or < .3) continue; double t = (Math.Atan2(v, u) * 57.29578 - from) / (to - from); if (t is < 0 or > 1) continue; foreach (var (o, g) in new[] { (0.0, 1.0), (.22, .4) }) { double d = (1 - o - r) * 72, f = w * g * Math.Pow(Math.Sin(Math.PI * Math.Pow(t, 1.5)), .8); if (d < 0 || d > f) continue; double z = d / Math.Max(.6, f); c.Set(x, y, z < .4 ? White : z < .62 ? Champagne : z < .85 ? GoldC : DeepGold); } } return c;
    }
    static void Page(PixelCanvas c, Pt m, double deg, double wide, double tall) { for (double y = -tall; y <= tall; y += .4) for (double x = -wide; x <= wide; x += .4) { Pt q = m + new Pt(x + Math.Sin(y * .25) * 1.2, y).Rotate(deg); double b = y / tall, a = x / wide; c.Set((int)Math.Floor(q.X), (int)Math.Floor(q.Y), b < -.62 && b > -.82 && Math.Abs(a) < .6 ? DeepGold : b is > -.5 and < .45 && (int)((b + 2) * 11) % 3 == 0 && Math.Abs(a) < .74 ? Paper : b is > .58 and < .78 && a is > -.7 and < .1 ? Ink : (a - .5) * (a - .5) * wide * wide + (b - .68) * (b - .68) * tall * tall < 5 ? GoldC : a > .8 ? Pearl : Ivory); } }
    static PixelCanvas Sheet(double t) { var c = new PixelCanvas(32, 40); double s = Math.Sin(t * 6.283); Page(c, new(16 + s * 3, 20 - Math.Abs(s) * 3), s * 26, 3.4 + Math.Abs(Math.Cos(t * 6.283)) * 5, 11); c.Outline(Ink); return c; }
    // Lies flat, four sticky gold threads hold it, the signature line shines.
    static PixelCanvas Stuck(int k)
    {
        var c = new PixelCanvas(32, 40); for (int y = 0; y < 5; y++) for (int x = 3 + (4 - y) / 2; x < 29 - (4 - y) / 2; x++) c.Set(x, 33 + y, y == 0 || y == 4 ? Pearl : y is 1 or 3 && x % 7 != 0 && x is > 6 and < 25 ? Paper : Ivory); foreach (var (x, h) in new[] { (5, 5), (11, 8), (20, 7), (26, 4) }) { int t = h + (k + x) % 4 / 2; for (int y = 0; y < t; y++) c.Set(x + (y > t / 2 ? 1 : 0), 33 - y, y < 2 ? DeepGold : y == t - 1 ? White : GoldC); } for (int x = 0; x < 6; x++) c.Set(6 + (k * 5 + x) % 20, 35, GoldC); c.Outline(Ink); for (int x = 0; x < 32; x++) { c.Px[38 * 32 + x] = Rgba.Clear; c.Px[39 * 32 + x] = Rgba.Clear; } return c;
    }
    static PixelCanvas Torn(int k) { var c = new PixelCanvas(32, 40); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) { double u = k + 1; Pt m = new(16 + s * (3 + i * 2.4 + u * (1 + i * .5)), 32 - u * (5 - i * 1.3) + u * u * .62); double r = Math.Max(.8, 4 - k * .4 - i * .5); for (double y = -r; y <= r; y += .4) for (double x = -r; x <= r; x += .4) if (x * s + y * .5 < r * .7) { Pt q = m + new Pt(x, y * .8).Rotate(s * u * 34 + i * 50); if (q.Y < 37 && q.X is > 1 and < 31 && q.Y > 1) c.Set((int)q.X, (int)q.Y, y is > -.5 and < .5 ? Paper : x > r * .5 ? GoldC : Ivory); } } c.Outline(Ink); return c; }
    static PixelCanvas Leaf(int k) { var c = new PixelCanvas(16, 16); Pt u = Geo.Dir(-40 + Math.Sin(k / 6.0 * 6.283) * 40); double flat = .3 + Math.Abs(Math.Cos(k / 6.0 * 6.283)) * .5; for (double t = -6; t <= 6; t += .4) { double w = Math.Sqrt(36 - t * t) * flat; for (double s = -w; s <= w; s += .4) c.Set((int)(8 + u.X * t - u.Y * s), (int)(8 + u.Y * t + u.X * s), Math.Abs(s) < .5 ? Skin.Light : s < 0 ? Green : DarkGreen); } c.Outline(Skin.Line); return c; }

    /// <summary>One frame out of a strip that ForgeCore wrote (8-bit RGBA).</summary>
    internal static PixelCanvas Mark(string path, int w, int frame)
    {
        byte[] f = File.ReadAllBytes(path); int Be(int o) => f[o] << 24 | f[o + 1] << 16 | f[o + 2] << 8 | f[o + 3]; int full = Be(16), h = Be(20); if (f[24] != 8 || f[25] != 6 || f[28] != 0) throw new NotSupportedException(path); using var idat = new MemoryStream(); for (int o = 8; o < f.Length;) { int len = Be(o); if (f[o + 4] == 'I' && f[o + 5] == 'D') idat.Write(f, o + 8, len); o += len + 12; }
        idat.Position = 0; using var z = new ZLibStream(idat, CompressionMode.Decompress); var c = new PixelCanvas(w, h); var row = new byte[full * 4]; for (int y = 0; y < h; y++) { if (z.ReadByte() != 0) throw new NotSupportedException("filtered " + path); z.ReadExactly(row); for (int x = 0; x < w; x++) { int i = (frame * w + x) * 4; c.Px[y * w + x] = new(row[i], row[i + 1], row[i + 2], row[i + 3]); } } return c;
    }
    /// <summary>The mark in the middle of 60x60, the size of the label, without the splashes around it: small ones as they are, big ones halved.</summary>
    static PixelCanvas Fit(PixelCanvas s)
    {
        (int, int, int, int) Box(PixelCanvas c) { int a = 999, b = 999, d = -1, e = -1; for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (c.Get(x, y).A > 127) { a = Math.Min(a, x); b = Math.Min(b, y); d = Math.Max(d, x); e = Math.Max(e, y); } return (a, b, d, e); }
        var (x0, y0, x1, y1) = Box(Main(s)); if (Math.Max(x1 - x0, y1 - y0) > 60) s = Half(s); s = Main(s); (x0, y0, x1, y1) = Box(s); var o = new PixelCanvas(60, 60); o.Blit(s, 30 - (x0 + x1 + 1) / 2, 30 - (y0 + y1 + 1) / 2); return o;
    }
    /// <summary>Only the biggest piece that hangs together.</summary>
    static PixelCanvas Main(PixelCanvas s)
    {
        var seen = new bool[s.Px.Length]; var best = new List<int>(); for (int i = 0; i < seen.Length; i++) { if (seen[i] || s.Px[i].A < 128) continue; var part = new List<int> { i }; seen[i] = true; for (int k = 0; k < part.Count; k++) { int x = part[k] % s.Width, y = part[k] / s.Width; for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) { int a = x + dx, b = y + dy, j = b * s.Width + a; if (a >= 0 && b >= 0 && a < s.Width && b < s.Height && !seen[j] && s.Px[j].A > 127) { seen[j] = true; part.Add(j); } } } if (part.Count > best.Count) best = part; }
        var o = new PixelCanvas(s.Width, s.Height); foreach (int i in best) o.Px[i] = s.Px[i]; return o;
    }
    /// <summary>Half the size with hard pixels: of each four the one that differs most from its surroundings wins, so thin lines live.</summary>
    static PixelCanvas Half(PixelCanvas s)
    {
        var o = new PixelCanvas(s.Width / 2, s.Height / 2); for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) { var q = new[] { s.Get(x * 2, y * 2), s.Get(x * 2 + 1, y * 2), s.Get(x * 2, y * 2 + 1), s.Get(x * 2 + 1, y * 2 + 1) }.Where(p => p.A > 127).ToList(); if (q.Count >= 2) o.Px[y * o.Width + x] = q.GroupBy(p => p).OrderByDescending(g => g.Count()).First().Key; } return o;
    }
}

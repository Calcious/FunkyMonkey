using ForgeCore;
using static CharacterForge.FlamingoLook;
namespace CharacterForge;

/// <summary>Everything of hers that is not a clip, and the sheets the artist looks at.</summary>
public static class PopFx
{
    public static void Save(string art, string prev, List<Clip> clips) { PopStrips.Save(art, prev); Holo(art, prev); Held(prev, clips); Seat(art, prev, clips); Portrait(art, prev); }
    /// <summary>Her bust under both names: the short one is what the game loads.</summary>
    public static void Portrait(string art, string prev) { var b = Portraits.FlamingoBust(); foreach (var id in new[] { "electro_flamingo", "electro_pop_flamingo" }) b.SavePng(Path.Combine(art, "Portraits", id + ".png")); var o = new PixelCanvas(96, 96); o.Fill(Night); o.Blit(b, 0, 0); o.Upscale(8).SavePng(Path.Combine(prev, "pop_portrait_8x.png")); }
    /// <summary>Frames side by side on the dark blue of her stages, the foot line drawn in.</summary>
    public static PixelCanvas Sheet(List<PixelCanvas> f, int cols, int k, int x0 = 0, int w = 256, int h = 176)
    {
        var o = new PixelCanvas(cols * w, (f.Count + cols - 1) / cols * h); for (int i = 0; i < f.Count; i++) { var t = new PixelCanvas(w, h); t.Fill((i + i / cols) % 2 == 0 ? Night : Deep); t.Rect(0, h - 8, w, 1, Rgba.Hex("4A3CA0")); t.Blit(f[i], -x0, h - 176); o.Blit(t, i % cols * w, i / cols * h); } return o.Upscale(k);
    }
    static void Held(string prev, List<Clip> all)
    {
        var t = all.Where(c => c.Name.StartsWith("telegraph_") || c.Name is "recover" or "stagger").Select(c => c.Frames[^1].C).ToList(); Sheet(t, 5, 2, 28, 200).SavePng(Path.Combine(prev, "pop_telegraphs.png")); var b = Sheet(t.Select(c => c.Silhouette(new(255, 255, 255))).ToList(), 5, 2, 28, 200); b.SavePng(Path.Combine(prev, "pop_telegraphs_white.png"));
    }
    static void Holo(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "pop", "holo"); var list = FlamingoClips.ForCopies().ToList(); list.Add(new("break", 20, false, Enumerable.Range(0, 7).Select(k => Shatter(list[0].Frames[0], k)).ToList())); var o = new List<string>(); var look = new List<PixelCanvas>();
        foreach (var c in list) { var f = c.Frames.Select((g, i) => c.Name == "break" ? g.C : Glass(g.C, i)).ToList(); PixelCanvas.Strip(f).SavePng(Path.Combine(dir, $"pop_holo_{c.Name}.png")); o.Add($"    {{\"name\":\"{c.Name}\",\"file\":\"pop_holo_{c.Name}.png\",\"frames\":{f.Count},\"fps\":{c.Fps},\"loop\":{(c.Loop ? "true" : "false")}}}"); look.AddRange(c.Name == "idle" ? f.Take(4) : f); }
        File.WriteAllText(Path.Combine(dir, "pop_holo.anims.json"), $"{{\n  \"id\":\"pop_holo\",\"frameWidth\":256,\"frameHeight\":176,\"footY\":8,\n  \"clips\":[\n{string.Join(",\n", o)}\n  ]\n}}\n"); Sheet(look, 8, 1).SavePng(Path.Combine(prev, "pop_holo.png")); Sheet(look.Take(8).Concat(look.TakeLast(8)).ToList(), 4, 2, 40, 176).SavePng(Path.Combine(prev, "pop_holo_2x.png"));
    }
    /// <summary>She sits on her star as the game will put it: its top 96 px over her foot line.</summary>
    static void Seat(string art, string prev, List<Clip> all) { var o = new PixelCanvas(1024, 176); o.Fill(Night); var star = PopStrips.Perch(0); var f = all.First(c => c.Name == "conduct").Frames; for (int i = 0; i < 4; i++) { o.Blit(star, i * 256 + 32, 72); o.Blit(f[i * 4].C, i * 256, 0); } o.Upscale(2).SavePng(Path.Combine(prev, "pop_seat.png")); }
    /// <summary>Light instead of a body: aqua above, pink below, no black, every third line thinner, a band that wanders.</summary>
    static PixelCanvas Glass(PixelCanvas s, int k)
    {
        var o = new PixelCanvas(s.Width, s.Height); int shift = k % 7 == 3 ? 2 : 0; for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++)
        {
            int from = shift != 0 && y / 9 % 5 == k % 5 ? x - shift : x; var c = s.Get(from, y); if (c.A == 0) continue; double l = (c.R * .4 + c.G * .4 + c.B * .2) / 255, v = Math.Clamp((y - 70) / 98.0, 0, 1); bool rim = s.Get(from - 1, y).A == 0 || s.Get(from + 1, y).A == 0 || s.Get(from, y - 1).A == 0 || s.Get(from, y + 1).A == 0;
            Rgba lo = Rgba.Lerp(Rgba.Hex("0A6ACC"), Rgba.Hex("A01C9C"), v), hi = Rgba.Lerp(Rgba.Hex("70FAFF"), Rgba.Hex("FF9CE8"), v); int band = ((y - k * 7) % 60 + 60) % 60; double a = y % 3 == 0 ? .4 : .68; if (band < 5) a += .16; if (rim) a = .85; o.Px[y * o.Width + x] = (rim ? Rgba.Lerp(Aqua, Pink, v) : Rgba.Lerp(lo, hi, Math.Clamp(l * 1.25, 0, 1))).WithAlpha((byte)(a * 255 * (k % 6 == 5 ? .85 : 1)));
        }
        return o;
    }
    /// <summary>She was glass all along: facets fly apart, turn and go out.</summary>
    static Fig Shatter(Fig src, int k)
    {
        var s = Glass(src.C, 0); var g = new Fig(256, 176); if (k == 0) { g.C.Blit(s, 0, 0); for (int i = 0; i < g.C.Px.Length; i++) if (g.C.Px[i].A > 0) g.C.Px[i] = Rgba.Lerp(g.C.Px[i], White, .55); return g; }
        Pt mid = new(128, 120); const int cell = 13; for (int cy = 0; cy < 14; cy++) for (int cx = 0; cx < 20; cx++) for (int half = 0; half < 2; half++)
        {
            int id = cy * 40 + cx * 2 + half; Pt o = new(cx * cell + (cy % 2) * 6, cy * cell), c = o + new Pt(half == 0 ? 4 : 9, half == 0 ? 4 : 9), d = c - mid; d *= 1 / Math.Max(8, d.Length); double u = k - .4, sp = 5 + FlamingoClips.Noise(id, 2) / 28.0, rot = (FlamingoClips.Noise(id, 3) - 128) * .5 * u, size = Math.Max(.15, 1 - u * .13); Pt at = c + d * (sp * u) + new Pt(0, u * u * 1.1 - u * 1.5);
            for (int y = 0; y < cell; y++) for (int x = 0; x < cell; x++) { if (x + y < cell != (half == 0)) continue; var q = s.Get((int)o.X + x, (int)o.Y + y); if (q.A == 0) continue; bool edge = x + y == cell - 1 || x + y == cell || x == 0 || y == 0; Pt p = at + ((o + new Pt(x, y) - c) * size).Rotate(rot); int px = (int)Math.Round(p.X), py = (int)Math.Round(p.Y); if (px < 2 || px > 253 || py < 2 || py > 167) continue; g.C.Px[py * 256 + px] = (edge ? White : q).WithAlpha((byte)((edge ? 235 : q.A) * (1 - u / 7.6))); }
        }
        return g;
    }
}

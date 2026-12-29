using ForgeCore;
using static CharacterForge.DubLook;
namespace CharacterForge;
public static class DubFx
{
    public static void Save(string art, string prev, List<Clip> clips) { DubStrips.Save(art, prev); var bust = Portraits.Peacock(); bust.SavePng(Path.Combine(art, "Portraits", "bass_peacock.png")); bust.Upscale(8).SavePng(Path.Combine(prev, "dub_portrait_8x.png")); File.WriteAllLines(Path.Combine(prev, "dub_points.txt"), DubClips.Points()); Pages(prev, clips); }
    static readonly Rgba A = Rgba.Hex("14122A"), B = Rgba.Hex("1B1838"), Floor = Rgba.Hex("3A2E66");
    static void Pages(string prev, List<Clip> all)
    {
        int page = 0; const int cols = 6;
        for (int s = 0; s < all.Count; page++)
        {
            var rows = new List<List<PixelCanvas>>(); while (s < all.Count && rows.Count < 5) { var f = all[s].Frames; if (rows.Count > 0 && rows.Count + (f.Count + cols - 1) / cols > 5) break; for (int i = 0; i < f.Count; i += cols) rows.Add(f.Skip(i).Take(cols).Select(x => x.C).ToList()); s++; }
            var o = new PixelCanvas(256 * cols, 192 * rows.Count); for (int y = 0; y < rows.Count; y++) for (int x = 0; x < cols; x++) { var t = new PixelCanvas(256, 192); t.Fill((x + y) % 2 == 0 ? A : B); t.Rect(0, 184, 256, 1, Floor); if (x < rows[y].Count) t.Blit(rows[y][x], 0, 0); o.Blit(t, x * 256, y * 192); }
            o.Upscale(2).SavePng(Path.Combine(prev, $"dub_page_{page}.png"));
        }
        PixelCanvas F(string n, int i) => all.First(c => c.Name == n).Frames[i].C;
        var tele = all.Where(c => c.Name.StartsWith("telegraph_")).Select(c => c.Frames[^1].C).ToList(); var sil = new PixelCanvas(256 * 5, 384); sil.Fill(Rgba.Hex("7F9A98")); for (int i = 0; i < tele.Count; i++) sil.Blit(tele[i].Silhouette(new(0, 0, 0)), i % 5 * 256, i / 5 * 192); sil.Upscale(2).SavePng(Path.Combine(prev, "dub_telegraphs_black.png"));
        var near = new PixelCanvas(170 * 3, 150); near.Fill(B); int k = 0; foreach (var (n, i) in new[] { ("idle", 0), ("intro", 7), ("attack_mirror_match", 5) }) { var q = new PixelCanvas(170, 150); q.Blit(F(n, i), -43, -40); near.Blit(q, 170 * k++, 0); } near.Upscale(5).SavePng(Path.Combine(prev, "dub_close_5x.png"));
    }
}

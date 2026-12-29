using ForgeCore;
using static CharacterForge.RapLook;
namespace CharacterForge;

/// <summary>Everything of his that is not a clip, and the sheets the artist looks at.</summary>
public static class RapFx
{
    static readonly Rgba A = Rgba.Hex("23262E"), B = Rgba.Hex("2E323C"), Line = Rgba.Hex("565E6C");
    public static void Save(string art, string prev, List<Clip> clips) => Parallel.Invoke(() => RapStrips.Save(art, prev), () => Portrait(art, prev), () => Pages(prev, clips.Where(c => c.Name.StartsWith("telegraph_")).ToList())); // the 4x sheets show the rest
    public static void Portrait(string art, string prev) { var bust = Portraits.Bamboo(); bust.SavePng(Path.Combine(art, "Portraits", "mc_bamboo.png")); var t = new PixelCanvas(192, 96); t.Fill(B); t.Blit(bust, 0, 0); t.Blit(bust.Silhouette(new(0, 0, 0)), 96, 0); t.Upscale(8).SavePng(Path.Combine(prev, "rap_portrait_8x.png")); }

    /// <summary>Five rows of six frames on dark concrete, twice the size.</summary>
    public static void Pages(string prev, List<Clip> all, int cols = 8, int rowsPer = 5)
    {
        const int w = 236, h = 186; int page = 0; var saves = new List<Action>();
        for (int s = 0; s < all.Count; page++)
        {
            var rows = new List<List<PixelCanvas>>(); while (s < all.Count && rows.Count < rowsPer) { var f = all[s].Frames; if (rows.Count > 0 && rows.Count + (f.Count + cols - 1) / cols > rowsPer) break; for (int i = 0; i < f.Count; i += cols) rows.Add(f.Skip(i).Take(cols).Select(x => x.C).ToList()); s++; }
            var o = new PixelCanvas(w * cols, h * rows.Count); for (int y = 0; y < rows.Count; y++) for (int x = 0; x < cols; x++) { var t = new PixelCanvas(w, h); t.Fill((x + y) % 2 == 0 ? A : B); t.Rect(0, 181, w, 1, Line); if (x < rows[y].Count) t.Blit(rows[y][x], -12, -3); o.Blit(t, x * w, y * h); }
            int at = page; saves.Add(() => (cols > 6 ? o : o.Upscale(2)).SavePng(Path.Combine(prev, $"rap_page_{at}.png")));
        }
        Parallel.Invoke(saves.ToArray());
        var tele = all.Where(c => c.Name.StartsWith("telegraph_")).Select(c => c.Frames[^1].C).ToList(); if (tele.Count == 0) return; var sil = new PixelCanvas(256 * 6, 384); sil.Fill(Rgba.Hex("7F9A98")); for (int i = 0; i < tele.Count; i++) sil.Blit(tele[i].Silhouette(new(0, 0, 0)), i % 6 * 256, i / 6 * 192); sil.SavePng(Path.Combine(prev, "rap_telegraphs_black.png"));
        var col = new PixelCanvas(256 * 6, 384); col.Fill(B); for (int i = 0; i < tele.Count; i++) col.Blit(tele[i], i % 6 * 256, i / 6 * 192); col.SavePng(Path.Combine(prev, "rap_telegraphs.png"));
    }
}

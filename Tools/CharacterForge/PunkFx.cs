using ForgeCore;
using static CharacterForge.PunkLook;
namespace CharacterForge;

/// <summary>Everything of his that is not a clip, and the sheets the artist looks at.</summary>
public static class PunkFx
{
    static readonly Rgba A = Rgba.Hex("17161E"), B = Rgba.Hex("211D2A"), LineC = Rgba.Hex("4A4458");
    public static void Save(string art, string prev, List<Clip> clips) => Parallel.Invoke(() => PunkStrips.Save(art, prev), () => Portrait(art, prev), () => Pages(prev, clips));
    public static void Portrait(string art, string prev) { var bust = Portraits.PunkBust(); bust.SavePng(Path.Combine(art, "Portraits", "punk_rat.png")); var t = new PixelCanvas(192, 96); t.Fill(B); t.Blit(bust, 0, 0); t.Blit(bust.Silhouette(new(0, 0, 0)), 96, 0); t.Upscale(8).SavePng(Path.Combine(prev, "punk_portrait_8x.png")); }

    /// <summary>Every clip on dark walls: pages at twice the size, all telegraph end poses in black and in color, and a line-up at game size.</summary>
    public static void Pages(string prev, List<Clip> all)
    {
        const int w = 192, h = 134, cols = 8, rowsPer = 6; int page = 0; var saves = new List<Action>(); var rows = new List<List<PixelCanvas>>();
        void Flush() { if (rows.Count == 0) return; var r = rows; rows = new(); int at = page++; saves.Add(() => { var o = new PixelCanvas(w * cols, h * r.Count); for (int y = 0; y < r.Count; y++) for (int x = 0; x < cols; x++) { var t = new PixelCanvas(w, h); t.Fill((x + y) % 2 == 0 ? A : B); t.Rect(0, 128, w, 1, LineC); if (x < r[y].Count) t.Blit(r[y][x], 0, -8); o.Blit(t, x * w, y * h); } o.SavePng(Path.Combine(prev, $"punk_page_{at}.png")); }); }
        foreach (var c in all) { var f = c.Frames.Select(x => x.C).ToList(); int need = (f.Count + cols - 1) / cols; if (rows.Count + need > rowsPer) Flush(); for (int i = 0; i < f.Count; i += cols) rows.Add(f.Skip(i).Take(cols).ToList()); } Flush();
        var tele = all.Where(c => c.Name.StartsWith("telegraph_") || c.Name is "recover" or "stagger").Select(c => c.Frames[^1].C).ToList(); var sil = new PixelCanvas(w * 7, 288); sil.Fill(Rgba.Hex("7F9A98")); var col = new PixelCanvas(w * 7, 288); col.Fill(A); for (int i = 0; i < tele.Count; i++) { sil.Blit(tele[i].Silhouette(new(0, 0, 0)), i % 7 * w, i / 7 * 144); col.Blit(tele[i], i % 7 * w, i / 7 * 144); }
        saves.Add(() => sil.SavePng(Path.Combine(prev, "punk_telegraphs_black.png"))); saves.Add(() => col.SavePng(Path.Combine(prev, "punk_telegraphs.png"))); Parallel.Invoke(saves.ToArray());
    }
}

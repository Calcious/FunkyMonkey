using ForgeCore;
using static CharacterForge.OwlLook;
namespace CharacterForge;

/// <summary>Everything of his that is not a clip, and the sheets the artist looks at.</summary>
public static class OwlFx
{
    public static void Save(string art, string prev, List<Clip> clips) => Parallel.Invoke(() => OwlStrips.Save(art, prev), () => Portrait(art, prev), () => Poses(prev, clips));
    public static void Portrait(string art, string prev) { var bust = Portraits.OwlBust(); bust.SavePng(Path.Combine(art, "Portraits", "emo_owl.png")); Close(bust).SavePng(Path.Combine(prev, "owl_portrait_8x.png")); }
    public static PixelCanvas Close(PixelCanvas bust) { var t = new PixelCanvas(192, 96); t.Fill(Dusk); t.Rect(96, 0, 96, 96, Slate); t.Blit(bust, 0, 0); t.Blit(bust.Silhouette(new(0, 0, 0)), 96, 0); return t.Upscale(8); }

    /// <summary>The held end of every telegraph and the poses that mean "hit me", in black and in color.</summary>
    static void Poses(string prev, List<Clip> all) { var (sil, col) = Held(all); sil.SavePng(Path.Combine(prev, "owl_telegraphs_black.png")); col.SavePng(Path.Combine(prev, "owl_telegraphs.png")); }
    public static (PixelCanvas, PixelCanvas) Held(List<Clip> all)
    {
        const int w = 256, h = 176, cols = 4; var tele = all.Where(c => c.Name.StartsWith("telegraph_") || c.Name is "recover" or "stagger").Select(c => c.Frames[c.Name == "telegraph_silent_hunt" ? 7 : c.Frames.Count - 1].C).ToList(); int rows = (tele.Count + cols - 1) / cols; var sil = new PixelCanvas(w * cols, h * rows); sil.Fill(Mist); var col = new PixelCanvas(w * cols, h * rows); col.Fill(Dusk);
        for (int i = 0; i < tele.Count; i++) { sil.Blit(tele[i].Silhouette(new(0, 0, 0)), i % cols * w, i / cols * h); col.Blit(tele[i], i % cols * w, i / cols * h); } return (sil, col);
    }
}

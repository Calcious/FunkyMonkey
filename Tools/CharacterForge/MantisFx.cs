using ForgeCore;
using static CharacterForge.MantisLook;
namespace CharacterForge;

/// <summary>Everything of his that is not a clip, and the sheets the artist looks at.</summary>
public static class MantisFx
{
    /// <summary>Frames side by side on the dark blue of his stages, the foot line drawn in.</summary>
    public static PixelCanvas Sheet(List<PixelCanvas> f, int cols, int k, int x0 = 0, int w = 400, int h = 176)
    {
        var o = new PixelCanvas(cols * w, (f.Count + cols - 1) / cols * h); for (int i = 0; i < f.Count; i++) { var t = new PixelCanvas(w, h); t.Fill((i + i / cols) % 2 == 0 ? Stage : StageB); t.Rect(0, h - 8, w, 1, Rgba.Hex("56648C")); t.Blit(f[i], -x0, h - 176); o.Blit(t, i % cols * w, i / cols * h); } return k == 1 ? o : o.Upscale(k);
    }
    /// <summary>Clips to look at: "mantis_look folder names columns scale".</summary>
    public static void Clips(string dir, IEnumerable<Clip> clips, string names, int cols, int k, string prefix = "") { foreach (var c in clips.Where(c => names == "all" || names.Split(",").Contains(c.Name))) { bool wide = c.Name is "attack_sign_here"; Sheet(c.Frames.Select(f => f.C).ToList(), cols, k, wide ? 100 : 100, wide ? 298 : 220).SavePng(Path.Combine(dir, prefix + c.Name + ".png")); } }
    public static void Look(string dir)
    {
        var poses = ManBase.LookPoses().Select(p => { ManCloth.Run(new[] { p }, 12, false); return ManRig.Draw(p).C; }).ToList();
        Sheet(poses, 4, 2, 75, 325).SavePng(Path.Combine(dir, "look_2x.png")); Sheet(poses, 4, 1, 75, 325).SavePng(Path.Combine(dir, "look_1x.png")); for (int i = 0; i < poses.Count; i++) Sheet(new() { poses[i] }, 1, 5, i == 2 ? 130 : 100, i == 2 ? 270 : 200, 160).SavePng(Path.Combine(dir, $"look_{i}.png"));
        var o = new PixelCanvas(700, 176); o.Fill(Rgba.Hex("7F9A98")); int x = 0; var row = new[] { (FunkyClips.All(FunkyLook.Classic).First(c => c.Name == "idle").Frames[0].C, 96, 32), (OwlClips.All().First(c => c.Name == "idle").Frames[0].C, 128, 0) };
        foreach (var (c, mid, dy) in row) { o.Blit(c.Silhouette(Ink), 70 + x - mid, dy); x += 110; } foreach (int i in new[] { 0, 1, 2 }) { o.Blit(poses[i].Silhouette(Ink), 80 + x - 200, 0); x += 110; } o.Upscale(2).SavePng(Path.Combine(dir, "black.png"));
    }
}

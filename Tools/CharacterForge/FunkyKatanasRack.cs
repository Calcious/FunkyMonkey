using ForgeCore;
namespace CharacterForge;

public static partial class FunkyKatanas
{
    static double Lum(Rgba p) => (p.R * .3 + p.G * .59 + p.B * .11) / 255;
    static double Sat(Rgba p) { double a = Math.Max(p.R, Math.Max(p.G, p.B)), b = Math.Min(p.R, Math.Min(p.G, p.B)); return a <= 0 ? 0 : (a - b) / a; }
    static bool Solid(Rgba p) => p.A > 127;
    /// <summary>Half the size by choosing, never by mixing: a block takes the colour that says most, so thin lights and ornaments stay. The outline is drawn again.</summary>
    static PixelCanvas Halve(PixelCanvas s, int ox, int oy)
    {
        bool Rim(int x, int y) => Lum(s.Get(x, y)) < .09 && (!Solid(s.Get(x - 1, y)) || !Solid(s.Get(x + 1, y)) || !Solid(s.Get(x, y - 1)) || !Solid(s.Get(x, y + 1)));
        var o = new PixelCanvas(96, 32);
        for (int y = 0; y < 32; y++) for (int x = 0; x < 96; x++)
        {
            var q = new List<Rgba>(); for (int j = 0; j < 2; j++) for (int i = 0; i < 2; i++) { int a = x * 2 + i + ox, b = y * 2 + j + oy; var p = s.Get(a, b); if (Solid(p) && !Rim(a, b)) q.Add(p.WithAlpha(255)); }
            if (q.Count < 2) continue; var by = q.GroupBy(p => p).OrderByDescending(g => g.Count()).ToList();
            o.Px[y * 96 + x] = by[0].Count() > 2 ? by[0].Key : q.OrderByDescending(p => Lum(p) + Sat(p) * .35).ElementAt(q.Count > 3 ? 1 : 0);
        }
        return o;
    }
    public static void LookRack(string root, string file)
    {
        var o = new PixelCanvas(98 * 2, 5 * 34); o.Rect(0, 0, o.Width, o.Height, Rgba.Hex("3A3F55")); for (int i = 0; i < 10; i++) o.Blit(Rack(root, Keys[i]), i / 5 * 98 + 1, i % 5 * 34 + 1); o.Upscale(10).SavePng(file);
    }
    /// <summary>rack_key.png and rack_key_empty.png, 96x32, and the untouched master as big_key.png.</summary>
    public static void SaveRack(string root, string art)
    {
        string dir = Path.Combine(art, "Katanas"); Directory.CreateDirectory(dir);
        foreach (string key in Keys)
        {
            var c = Rack(root, key); c.SavePng(Path.Combine(dir, $"rack_{key}.png")); File.Copy(Path.Combine(Masters(root), key + ".png"), Path.Combine(dir, $"big_{key}.png"), true);
            // the empty place: a dark shape with a faint edge, nothing of its colours
            var e = new PixelCanvas(96, 32); for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) e.Px[i] = c.Px[i] == Ink ? H("37324A") : H("15121E").WithAlpha(210); e.SavePng(Path.Combine(dir, $"rack_{key}_empty.png"));
        }
    }
}

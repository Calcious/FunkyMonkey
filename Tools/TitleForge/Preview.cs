using ForgeCore;
using FunkyMonkey.UI;
using UiForge;
namespace TitleForge;

/// <summary>The real menu drawn over a picture, from the shipped atlas and fonts. Only for looking.</summary>
public static class Preview
{
    static PixelCanvas atlas, bodyPx, bigPx; static PixelFont body, big; static readonly Dictionary<string,int[]> map = new();
    static readonly Rgba Ink = CorePalette.Ink, Gold = CorePalette.Gold, Cream = CorePalette.Cream;
    public static void Load(string dir)
    {
        atlas = PngReader.Load(dir+"/ui_atlas.png"); bodyPx = PngReader.Load(dir+"/font_body.png"); bigPx = PngReader.Load(dir+"/font_display.png");
        body = PixelFont.Parse(File.ReadAllText(dir+"/font_body_map.txt")); big = PixelFont.Parse(File.ReadAllText(dir+"/font_display_map.txt"));
        foreach (var l in File.ReadAllLines(dir+"/ui_atlas_map.txt")) { var p = l.Split(' '); if (p.Length == 9) map[p[0]] = p.Skip(1).Select(int.Parse).ToArray(); }
    }
    public static void Img(PixelCanvas c, string n, int X, int Y, int W, int H)
    {
        var m = map[n]; int lo(int v, int size, int src, int a, int b) => v < a ? v : v >= size - b ? src - (size - v) : a + (v - a) * Math.Max(1, src - a - b) / Math.Max(1, size - a - b);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) c.Set(X + x, Y + y, atlas.Get(m[0] + lo(x, W, m[2], m[4], m[6]), m[1] + lo(y, H, m[3], m[5], m[7])));
    }
    public static void Text(PixelCanvas c, string s, int X, int Y, int W, int H, Rgba col, bool large = false, bool wrap = false, bool top = false)
    {
        var f = large ? big : body; var px = large ? bigPx : bodyPx;
        foreach (int d in large ? new[]{2,1,0} : new[]{1,0}) foreach (var g in f.Layout(s, W, H, TextAlign.Center, top ? TextAlign.Start : TextAlign.Center, wrap))
            for (int y = 0; y < g.Glyph.H; y++) for (int x = 0; x < g.Glyph.W; x++) { var p = px.Get(g.Glyph.X + x, g.Glyph.Y + y); if (p.A > 0) c.Set(X + g.X + x + d, Y + g.Y + y + d, d > 0 ? Ink : new((byte)(p.R*col.R/255),(byte)(p.G*col.G/255),(byte)(p.B*col.B/255),p.A)); }
    }
    public static PixelCanvas Menu(PixelCanvas art)
    {
        int w = art.Width, h = art.Height; var c = new PixelCanvas(w, h); int l = (w - 640) / 2, t = h - 360;
        c.Rect(0, h - 28, w, 28, Ink.WithAlpha(219)); c.Rect(0, h - 29, w, 1, Gold); Img(c, "banner_sub", l + 178, t + 303, 284, 24); Text(c, "Stylish Samurai", l + 178, t + 303, 284, 24, Gold, true);
        string[] items = ["New Game", "Continue", "Records", "Options", "Controls", "Glossary", "Patch Notes", "Credits", "Quit"]; int words = items.Sum(i => body.Measure(i) + 20); double gap = Math.Min(8, (632 - words) / 8.0), at = 4 + (632 - words - gap * 8) / 2;
        for (int i = 0; i < 9; i++) { int bw = body.Measure(items[i]) + 20, x = l + (int)Math.Round(at); if (i == 1) Img(c, "btn_focus", x, t + 334, bw, 24); else Img(c, "btn_idle", x, t + 335, bw, 22); Text(c, items[i], x, t + 332, bw, 28, Cream); at += bw + gap; }
        int sx = w - 16 - body.Measure("Select"); Text(c, "Select", sx, t + 304, body.Measure("Select"), 16, Cream); int kw = body.Measure("Enter") + 10; Img(c, "key", sx - 4 - kw, t + 304, kw, 16); Text(c, "Enter", sx - 4 - kw, t + 303, kw, 14, Ink);
        var o = new PixelCanvas(art.Width, art.Height); Array.Copy(art.Px, o.Px, art.Px.Length); o.Blit(c, 0, 0); return o;
    }
}

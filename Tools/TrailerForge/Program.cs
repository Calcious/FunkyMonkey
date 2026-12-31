/// <summary>Commands: pngs out.png columns shrink files...</summary>
public static partial class Program
{
    public static string Root = "";

    public static int Main(string[] a)
    {
        for (string d = Environment.CurrentDirectory; d != null; d = Path.GetDirectoryName(d)) if (Directory.Exists(Path.Combine(d, "Tools", "TrailerForge"))) { Root = d.Replace('\\', '/') + "/"; break; }
        switch (a.Length > 0 ? a[0] : "")
        {
            case "fix": Console.WriteLine(Mp4Header.Fix(a[1]) ? "header corrected" : "header was right already"); return 0;
            case "frame": { var p = new Picture(1920, 1080); Take.Get(a[2]).Read(int.Parse(a[3]), p); if (a.Length > 8) { int[] n = [.. a[4..9].Select(int.Parse)]; var c = new Picture(n[2] * n[4], n[3] * n[4]); c.Draw(p, n[0], n[1], n[2], n[3], 0, 0, n[4]); p = c; } p.Save(a[1]); return 0; }
            case "mp4": Mp4.Report(a[1]); return 0;
            case "strip": Strip(a[1], int.Parse(a[2]), int.Parse(a[3]), int.Parse(a[4]), a[5..]); return 0;
            case "kit": { var p = new Picture(1920, 1080); p.Fill(0, 0, 1920, 1080, 0x5A6A80); Kit.Logo(p, 960, 180, 3); Kit.Sign(p, 1, "50+ MOVES", 500, 420); Kit.Sign(p, 1, "Your combo", 1400, 420, 5); Kit.Bar(p, 2, 1, ["Laser Draw", "Iron Cleave", "Glitter Burst", "Star Spin", "Earthshaker"], ["icon_synth_15", "icon_metal_15", "icon_pop_15", "icon_pop_15", "icon_dub_15"]); Kit.Call(p, 1, 4, 960, 650); Kit.Icon(p, "mouse_left", 200, 700, 12); p.Save(a[1]); return 0; }
            case "cut": Trailer.Build().Make(a[1], a[2], a.Length > 3 ? double.Parse(a[3], System.Globalization.CultureInfo.InvariantCulture) : 0, a.Length > 4 ? double.Parse(a[4], System.Globalization.CultureInfo.InvariantCulture) : 1e9); return 0;
            case "still": Trailer.Build().Render((int)(double.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture) * 60)).Save(a[1]); return 0;
            case "blade": Blade(a[1], a[2], a[3], a[4], a[5..]); return 0;
            case "bladeten": BladeTen(a[1], a[2], a[3]); return 0;
            case "bladeall": BladeAll(a[1], a[2], int.Parse(a[3]), int.Parse(a[4])); return 0;
            case "blademasters": BladeMasters(a[1]); return 0;
            case "bladefilm": BladeFilm(a[1], double.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture), a.Length > 3 ? [.. a[3..].Select(int.Parse)] : [0, 2]); return 0;
            case "pngs": Pngs(a[1], int.Parse(a[2]), int.Parse(a[3]), a[4..]); return 0;
        }
        Console.WriteLine("pngs");
        return 1;
    }

    private static void Pngs(string to, int columns, int shrink, string[] files)
    {
        var body = new Type("font_body");
        Picture[] all = files.Select(f => Picture.Load(f).Shrink(shrink)).ToArray();
        int w = all.Max(p => p.W), h = all.Max(p => p.H) + 14;
        var sheet = new Picture(w * columns, h * ((all.Length + columns - 1) / columns));
        sheet.Fill(0, 0, sheet.W, sheet.H, 0x0B1418);
        for (int i = 0; i < all.Length; i++)
        {
            int x = i % columns * w, y = i / columns * h;
            sheet.Draw(all[i], 0, 0, all[i].W, all[i].H, x, y, 1);
            body.Write(sheet, Path.GetFileNameWithoutExtension(files[i]), x + 2, y + h - 14, 1, 0xFFE9C4, 0);
        }
        sheet.Save(to);
    }
}

using ForgeCore;
namespace CharacterForge;

/// <summary>Sheets to judge the clips with the drawn sword, and what can be checked without eyes.</summary>
public static class FunkyDrawnLook
{
    /// <summary>One clip, one row per outfit or katana, all its pictures as the game shows them. The blade is as long as the game makes it: long in attacks from the first cut on, else what the table says.</summary>
    public static void Sheet(string file, IReadOnlyList<(string key, FunkyLook look)> rows, string[] clips, int cols, int scale, string ground = "3A3F55", int from = 0, int count = 999)
    {
        FunkyClips.Only = clips.Contains; const int w = 168, h = 140; var cells = new List<PixelCanvas>();
        foreach (var (key, look) in rows)
        {
            var all = FunkyClips.All(look).ToDictionary(c => c.Name); foreach (string n in clips)
            {
                var c = all[n]; int k = 0; foreach (var f in c.Frames.Skip(from).Take(count)) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(ground)); t.Rect(0, h - 6, w, 6, Rgba.Hex("22263A")); FunkyKatanas.Onto(t, f, w / 2 - 96, h - 6 - 136, key, 0, k * .1, f.Swords.Count > 0 ? f.Swords[^1].Grown : 0); t.Rect(0, 0, 1, h, Rgba.Hex("22263A")); cells.Add(t); k++; }
                while (cells.Count % cols != 0) cells.Add(null);
            }
        }
        var o = new PixelCanvas(cols * w, cells.Count / cols * h); for (int i = 0; i < cells.Count; i++) if (cells[i] != null) o.Blit(cells[i], i % cols * w, i / cols * h); (scale > 1 ? o.Upscale(scale) : o).SavePng(file);
    }

    public static void Check()
    {
        var all = FunkyClips.All(FunkyLook.Classic).ToDictionary(c => c.Name); int frames = 0; bool Same(Fig a, Fig b) => a.C.Px.AsSpan().SequenceEqual(b.C.Px);
        foreach (var c in all.Values.Where(c => FunkyClips.IsDrawnClip(c.Name)))
        {
            frames += c.Frames.Count; string note = ""; if (c.Name.EndsWith(FunkyClips.DrawnEnd)) { var x = all[c.Name[..^FunkyClips.DrawnEnd.Length]]; if (x.Frames.Count != c.Frames.Count || x.Fps != c.Fps || x.Loop != c.Loop) note += " DIFFERENT TIMING"; note += $", {c.Frames.Where((f, i) => Same(f, x.Frames[i])).Count()} pictures as before"; }
            if (c.Name.StartsWith("flourish_")) note += Same(c.Frames[^1], all["idle_drawn"].Frames[0]) ? ", ends in guard" : " DOES NOT END IN GUARD"; string s = string.Concat(c.Frames.Select(f => f.Swords.Count == 0 ? '-' : f.Swords[^1].Blade <= 0 ? 's' : f.Swords[^1].Grown > 0 ? 'L' : 'D')); int stray = 0;
            for (int i = 0; i < c.Frames.Count; i++)
            {
                var f = c.Frames[i]; FunkyKatanas.Show(f, "funky", FunkyLook.Ink, 0, 0); stray += FunkyKatanas.LastStray; if (f.Swords.Count == 0 || f.Swords[^1].Blade <= 0) continue;
                Pt q = FunkyKatanas.PointOf(f.Swords[^1], f.Swords[^1].Grown); if (q.Y > 138) note += $" [{i}] {q.Y - 136:0} under the floor"; if (q.X < -30 || q.X > 222 || q.Y < -30) note += $" [{i}] outside the plate";
            }
            Console.WriteLine($"{c.Name,-22} {c.Frames.Count,3} at {c.Fps,2}{(c.Loop ? " loop" : "")} {s}{note}, {stray} stray");
        }
        Console.WriteLine($"{frames} new pictures, {frames * 192 * 144 * 4 / 1048576.0:0.0} MB per outfit");
    }
}

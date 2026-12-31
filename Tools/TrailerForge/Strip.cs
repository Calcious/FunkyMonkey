public static partial class Program
{
    /// <summary>A look at one take: every nth frame with its number and what happened since the last one.</summary>
    private static void Strip(string to, int every, int from, int until, string[] takes)
    {
        const int k = 5, columns = 9;
        var body = new Type("font_body");
        var cells = new List<(Picture p, string a, string b)>();
        foreach (string name in takes)
        {
            Take t = Take.Get(name);
            int[] frames = [.. Enumerable.Range(0, 100000).Select(i => from + i * every).TakeWhile(f => f < Math.Min(until, t.Count))];
            var done = new (Picture, string, string)[frames.Length];
            Parallel.For(0, frames.Length, new ParallelOptions { MaxDegreeOfParallelism = 8 }, i =>
            {
                var p = new Picture(Take.W, Take.H);
                t.Read(frames[i], p);
                string notes = string.Join(" ", t.Notes.Where(n => n.frame >= frames[i] && n.frame < frames[i] + every).Select(n => n.what.Replace("funky.", "").Replace("swing ", "~").Replace("start ", ">").Replace("hit Player", "HIT").Replace("hit Boss", "OUCH")));
                done[i] = (p.Shrink(k), (i == 0 ? name + " " : "") + frames[i], notes.Length > 52 ? notes[..52] : notes);
            });
            cells.AddRange(done);
            Console.WriteLine($"{name}: {t.Count} frames");
        }
        int w = Take.W / k, h = Take.H / k + 28;
        var sheet = new Picture(w * columns, h * ((cells.Count + columns - 1) / columns));
        sheet.Fill(0, 0, sheet.W, sheet.H, 0x0B1418);
        for (int i = 0; i < cells.Count; i++)
        {
            int x = i % columns * w, y = i / columns * h;
            sheet.Draw(cells[i].p, 0, 0, w, h - 28, x, y, 1);
            body.Write(sheet, cells[i].a, x + 3, y + h - 28, 1, 0xF5B32E, 0);
            body.Write(sheet, cells[i].b, x + 3, y + h - 15, 1, 0xFFE9C4, 0);
        }
        sheet.Save(to);
    }
}

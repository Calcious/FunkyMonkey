using System.Globalization;

/// <summary>The three looks of the blade side by side, from the pictures and tables of BladeViewTests.</summary>
public static partial class Program
{
    private static readonly string[] LookNames = ["0.15", "(Version 1)", "New"];

    /// <summary>blade out.png title tag katana moments... Rows are looks, columns are moves.</summary>
    private static void Blade(string to, string title, string tag, string katana, string[] moments)
    {
        string folder = Root + "Logs/shots/blade/";
        var rows = Directory.GetFiles(folder, $"table_{tag}_*.txt").SelectMany(File.ReadAllLines).Select(l => l.Split(';')).ToArray();
        const int w = 384, h = 256, left = 150, head = 130, foot = 30, part = 90;
        int swings = rows.Where(r => r[0] == $"{tag}_{katana}_0").Select(r => int.Parse(r[1])).Max() + 1;
        var sheet = new Picture(left + (w + 6) * swings, head + moments.Length * (2 * (h + foot) + part));
        sheet.Fill(0, 0, sheet.W, sheet.H, Kit.Ink);
        Kit.Small.Write(sheet, title, 12, 10, 3, Kit.Gold, 0);
        for (int m = 0; m < moments.Length; m++)
        {
            int block = head + m * (2 * (h + foot) + part);
            string what = moments[m] == "hit" ? "The moment of the hit" : moments[m] == "end" ? "The end of the same swing" : "Just after the hit";
            Kit.Small.Write(sheet, what, 12, block - 62, 2, Kit.Cream, 0);
            for (int look = 0; look < 3; look += 2)
            {
                int y = block + look / 2 * (h + foot);
                Kit.Small.Write(sheet, LookNames[look], 12, y + h / 2 - 10, 2, look == 0 ? Kit.Dim : Kit.Gold, 0);
                for (int s = 0; s < swings; s++)
                {
                    string name = $"{tag}_{katana}_{look}", file = $"{folder}{name}_{s}_{moments[m]}.png";
                    string[] row = rows.FirstOrDefault(r => r[0] == name && r[1] == s.ToString());
                    if (row == null || !File.Exists(file)) continue;
                    int x = left + s * (w + 6);
                    Picture p = Picture.Load(file);
                    sheet.Draw(p, 0, 0, p.W, p.H, x, y, w / p.W);
                    if (look == 0) Kit.Small.Write(sheet, Nice(row[2]), x + w / 2, block - 34, 2, Kit.Cream);
                    string text = moments[m] == "hit" ? $"blade seen: {double.Parse(row[3], CultureInfo.InvariantCulture) * 100:0} %" : $"clear for {row[5]} ms";
                    Kit.Small.Write(sheet, text, x + w / 2, y + h + 5, 2, look == 0 ? Kit.Dim : Kit.Cream);
                }
            }
        }
        sheet.Save(to);
    }

    /// <summary>bladefilm name speed looks: both combos before and after, one after the other, with the sounds of the game.</summary>
    private static void BladeFilm(string name, double speed, int[] looks)
    {
        var film = new Film { SongGain = 0, GameLoudness = _ => .9 };
        double at = 0;
        foreach (string combo in new[] { "own", "mixed" })
            foreach (int look in looks)
            {
                string take = $"blade_{combo}_{look}", label = LookNames[Math.Min(look, 2)] + (look == 0 ? "  (before)" : ""), what = (combo == "own" ? "Laser Edge, Funky's own moves" : "Safety Pin, moves of hawk, rat and flamingo") + (speed < 1 ? ", half speed" : "");
                Take t = Take.Get(take);
                int first = Math.Max(0, t.Find("start") - 12);
                double seconds = Math.Min(t.Count - 1 - first, t.Find("start", 4) - first + 110) / 60.0 / speed;
                film.Add(at, take, first, at, speed);
                film.Draw(at, at + seconds, (p, _) => { Kit.Sign(p, 1, label, 960, 90, 5); Kit.Small.Write(p, what, 960, 150, 3, Kit.Cream); });
                at += seconds;
            }
        film.Length = at;
        string silence = Root + "Logs/trailer/silence.wav";
        Wav.Write(silence, new float[(int)(at * Film.Hz) * 2], Film.Hz);
        film.Make(name, silence);
    }

    /// <summary>blademasters out.png: one move of every master with the same katana, now and in version 2.</summary>
    private static void BladeMasters(string to)
    {
        string folder = Root + "Logs/shots/blade/";
        string[] masters = ["Funky", "Metal Goat", "Synth Hawk", "Kurt Crowbain", "Bass Peacock", "MC Bamboo", "Punk Rat", "Emo Owl", "Flamingo", "Mantis"];
        var rows = File.ReadAllLines(folder + "table_masters.txt").Select(l => l.Split((char)59)).ToArray();
        const int w = 384, h = 256, left = 150, head = 110, block = 2 * (h + 6) + 70;
        var sheet = new Picture(left + (w + 6) * 5, head + 2 * block);
        sheet.Fill(0, 0, sheet.W, sheet.H, Kit.Ink);
        Kit.Small.Write(sheet, "One move of every master, always with the Laser Edge (Subwoofer Swing: 0.05 s after the hit)", 12, 10, 3, Kit.Gold, 0);
        for (int m = 0; m < masters.Length; m++)
        {
            int x = left + m % 5 * (w + 6), y = head + m / 5 * block;
            string move = rows.First(r => r[0] == $"masters_{m}_0" && r[1] == "1")[2];
            Kit.Small.Write(sheet, $"{masters[m]}: {Nice(move)}", x + w / 2, y - 30, 2, Kit.Cream);
            for (int look = 0; look < 3; look += 2)
            {
                int top = y + look / 2 * (h + 6);
                if (m % 5 == 0) Kit.Small.Write(sheet, LookNames[look], 12, top + h / 2 - 10, 2, look == 0 ? Kit.Dim : Kit.Gold, 0);
                Picture p = Picture.Load($"{folder}masters_{m}_{look}_1_{(m == 4 ? "after" : "hit")}.png");
                sheet.Draw(p, 0, 0, p.W, p.H, x, top, w / p.W);
            }
        }
        sheet.Save(to);
    }

    /// <summary>bladeten out.png swing moment: the same picture with all ten katanas, large, and in the size of the game.</summary>
    private static void BladeTen(string to, string swing, string moment)
    {
        string folder = Root + "Logs/shots/blade/";
        (string art, string name)[] ten = [("funky", "Soul Cutter"), ("goat", "Hellforged"), ("hawk", "Laser Edge"), ("crow", "Rusted Hymn"), ("dub", "Thousand Eyes"), ("rap", "Golden Verse"), ("punk", "Safety Pin"), ("owl", "Last Quill"), ("pop", "Prism Diva"), ("mantis", "Platinum Edition")];
        const int w = 384, h = 256, head = 60, block = h + 36;
        var sheet = new Picture((w + 6) * 5, head + 2 * block + 2 * 140);
        sheet.Fill(0, 0, sheet.W, sheet.H, Kit.Ink);
        Kit.Small.Write(sheet, "The same swing with all ten katanas", 12, 10, 3, Kit.Gold, 0);
        for (int i = 0; i < ten.Length; i++)
        {
            string file = $"{folder}ten_{ten[i].art}_{swing}_{moment}.png";
            if (!File.Exists(file)) continue;
            Picture p = Picture.Load(file);
            sheet.Draw(p, 0, 0, p.W, p.H, i % 5 * (w + 6), head + i / 5 * block, 2);
            Kit.Small.Write(sheet, ten[i].name, i % 5 * (w + 6) + w / 2, head + i / 5 * block + h + 6, 2, Kit.Cream);
            sheet.Draw(p, 0, 0, p.W, p.H, i % 5 * (w + 6) + w / 4, head + 2 * block + i / 5 * 138, 1);
        }
        sheet.Save(to);
    }

    /// <summary>bladeall out.png kind first last: hit pictures of whole sets of moves, five to a row. Kind: hit or bare.</summary>
    private static void BladeAll(string to, string kind, int first, int last)
    {
        string folder = Root + "Logs/shots/blade/";
        const int w = 384, h = 256, block = h + 30;
        var sheet = new Picture((w + 6) * 5, (last - first + 1) * block);
        sheet.Fill(0, 0, sheet.W, sheet.H, Kit.Ink);
        for (int set = first; set <= last; set++)
        {
            var rows = File.ReadAllLines($"{folder}table_all_{set:00}.txt").Select(l => l.Split((char)59)).Where(r => r[0] == $"all_{set:00}_2" && r.Length > 6).ToArray();
            foreach (string[] row in rows)
            {
                int s = int.Parse(row[1]), x = s * (w + 6), y = (set - first) * block;
                string file = $"{folder}all_{set:00}_2_{s}_{kind}.png";
                if (s > 4 || !File.Exists(file)) continue;
                Picture p = Picture.Load(file);
                sheet.Draw(p, 0, 0, p.W, p.H, x, y, 2);
                Kit.Small.Write(sheet, $"{Nice(row[2])}  {double.Parse(row[3], CultureInfo.InvariantCulture) * 100:0} %  {row[5]}/{row[6]} ms", x + w / 2, y + h + 5, 2, Kit.Cream);
            }
        }
        sheet.Save(to);
    }

    private static string Nice(string id) => string.Join(" ", id.Split('.')[^1].Split('_').Select(p => char.ToUpper(p[0]) + p[1..]));
}

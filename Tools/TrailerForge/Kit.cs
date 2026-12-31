/// <summary>Captions and signs, drawn from the game's own fonts and icons at whole multiples of a pixel.</summary>
public static class Kit
{
    public const uint Ink = 0x0B1418, Pink = 0xF0207A, Gold = 0xF5B32E, Cream = 0xFFE9C4, Teal = 0x1C6E68, Dim = 0x9FB0AE;
    public static readonly Type Big = new("font_display"), Small = new("font_body");
    private static readonly Picture atlas = Picture.Load(Program.Root + "Assets/Art/UI/Resources/UI/ui_atlas.png"), logo = Picture.Load(Program.Root + "Assets/Art/Title/Resources/Title/title_logo.png");
    private static readonly Dictionary<string, int[]> map = File.ReadAllLines(Program.Root + "Assets/Art/UI/Resources/UI/ui_atlas_map.txt").Select(l => l.Trim().Split(' ')).Where(p => p.Length >= 5).ToDictionary(p => p[0], p => p[1..5].Select(int.Parse).ToArray());

    public static void Icon(Picture p, string name, int cx, int cy, int k, double alpha = 1)
    {
        int[] m = map[name];
        p.Draw(atlas, m[0], m[1], m[2], m[3], cx - m[2] * k / 2, cy - m[3] * k / 2, k, alpha);
    }

    public static void Logo(Picture p, int cx, int cy, int k, double alpha = 1) => p.Draw(logo, 0, 0, logo.W, logo.H, cx - logo.W * k / 2, cy - logo.H * k / 2, k, alpha);

    /// <summary>Slanted plate in steps of whole game pixels, like the signs of the game.</summary>
    public static void Plate(Picture p, int x, int y, int w, int h, uint fill, uint edge, double alpha = .92, int k = 3)
    {
        for (int row = 0; row < h; row += k)
        {
            int lean = (h - row) / (3 * k) * k;
            bool rim = row < k || row >= h - k;
            p.Fill(x + lean, y + row, w, k, rim ? edge : fill, rim ? 1 : alpha);
            if (!rim) { p.Fill(x + lean, y + row, k, k, edge); p.Fill(x + lean + w - k, y + row, k, k, edge); }
        }
    }

    /// <summary>0 to 1 with a small overshoot at the end, for things that jump into place.</summary>
    public static double Pop(double t, double seconds = .13)
    {
        double s = Math.Clamp(t / seconds, 0, 1);
        return s >= 1 ? 1 : 1 + 2.7 * Math.Pow(s - 1, 3) + 1.7 * Math.Pow(s - 1, 2);
    }

    /// <summary>Big words on a plate. Slides in from the left; y is the middle.</summary>
    public static void Sign(Picture p, double t, string text, int cx, int cy, int k = 4, uint color = Gold, uint edge = Pink)
    {
        int w = Big.Width(text) * k + 90, h = Big.Cap * k + 48, x = cx - w / 2 - (int)((1 - Pop(t)) * 220) * 3;
        Plate(p, x - h / 6, cy - h / 2, w, h / 3 * 3, Ink, edge);
        Big.Write(p, text, x + w / 2, cy - Big.Cap * k / 2 - k, k, color);
    }

    public static readonly string[] Steps = ["Opener", "Groove", "Chorus", "Solo", "Closer"];

    /// <summary>The five steps of the combo at the foot of the picture. Lit up to and including `now`, which jumps for a moment.</summary>
    public static void Bar(Picture p, int now, double since, string[] moves = null, string[] icons = null, int changed = -1)
    {
        const int w = 318, h = 96, gap = 20;
        int left = (Take.W - 5 * w - 4 * gap) / 2 - 16, y = 864;   // nothing in the lowest tenth: there video sites put their buttons
        for (int i = 0; i < 5; i++)
        {
            bool lit = i <= now, just = i == now || i == changed;
            int up = just ? (int)Math.Round(Math.Max(0, 1 - since / .16) * 6) * 3 : 0, x = left + i * (w + gap);
            Plate(p, x, y - up, w, h, lit ? Pink : Ink, just ? Cream : lit ? Gold : Teal, lit ? 1 : .86);
            int cx = x + w / 2 + 16;
            Small.Write(p, Steps[i], cx, y - up + (moves == null ? 24 : 8), moves == null ? 4 : 3, lit ? Cream : Dim);
            if (moves != null && moves[i] != null) Small.Write(p, moves[i], cx + (icons?[i] != null ? 20 : 0), y - up + 50, 2, lit ? Cream : Gold);
            if (icons?[i] != null) Icon(p, icons[i], cx - (moves != null ? Small.Width(moves[i]) + 14 : 0), y - up + 64, 2);
        }
    }

    /// <summary>The same jumping stickers the game shows when a step begins.</summary>
    public static void Call(Picture p, double t, int step, int cx, int cy, int k = 6)
    {
        if (t < .05) k += 2; else if (t < .1) k += 1;
        Icon(p, "call_" + Steps[step].ToLowerInvariant(), cx, cy, k);
    }
}

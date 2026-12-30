using ForgeCore;
using T = FunkyMonkey.UI.TitleMotion;
namespace TitleForge;

/// <summary>Small white pieces that the game tints: sparkles, petals, embers.</summary>
public static class Fx
{
    static readonly Rgba White = new(255, 255, 255), Soft = new(255, 255, 255, 150);
    public static PixelCanvas Sheet()
    {
        var c = new PixelCanvas((int)T.SheetWidth, (int)T.SheetHeight);
        for (int i = 0; i < T.StarCells; i++) // a cross that grows
        {
            var b = T.StarBox(i); int x = (int)b.X + T.StarSize / 2, y = T.StarSize / 2, r = new[] { 1, 3, 5, 7 }[i];
            for (int k = -r; k <= r; k++) { var p = Math.Abs(k) > r * .6 && r > 2 ? Soft : White; c.Set(x + k, y, p); c.Set(x, y + k, p); }
            if (r >= 5) foreach (var (u, v) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) }) c.Set(x + u, y + v, White);
        }
        string[][] petals = [["..##...", ".####..", ".#####.", "..####.", "...##.."], ["...#...", "..###..", "..###..", "..###..", "...#..."], ["...##..", "..####.", ".#####.", ".####..", "..##..."], [".......", ".#####.", "#######", ".#####.", "......."]];
        for (int i = 0; i < 4; i++) { var b = T.PetalBox(i); for (int y = 0; y < 5; y++) for (int x = 0; x < 7; x++) if (petals[i][y][x] == '#') c.Set((int)b.X + x, (int)b.Y + 1 + y, White); }
        var e = T.EmberBox; c.Rect((int)e.X, (int)e.Y, 2, 2, White); return c;
    }
}

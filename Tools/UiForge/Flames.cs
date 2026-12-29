using ForgeCore;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;

namespace UiForge;

/// <summary>Fire along the lower edge of a boss's frame, in three heights. Every set loops.</summary>
static class Flames
{
    static readonly Rgba Deep = Rgba.Hex("7A1424"), Red = Rgba.Hex("D8321E"), Hot = Rgba.Hex("FF7A1A");

    /// <summary>The frames it burns in have cut corners.</summary>
    const int Corner = 6;

    public static void AddSprites()
    {
        for (int level = 1; level <= UiLayout.Flames.Levels; level++) for (int f = 0; f < UiLayout.Flames.Frames; f++) Sprites.Add($"flame_{level}_{f}", Frame(level, f));
    }

    static PixelCanvas Frame(int level, int frame)
    {
        int W = UiLayout.Flames.Width, H = UiLayout.Flames.Height(level); var c = new PixelCanvas(W, H); double turn = frame / (double)UiLayout.Flames.Frames * Math.PI * 2;
        int n = 9 - level; var tongues = new (double x, double wide, double tall, double phase)[n];
        for (int i = 0; i < n; i++)
        {
            // The low fire tapers off to the sides. The high ones climb left and right of the portrait, where they can be seen.
            double at = (i + .5) / n, aside = Math.Abs(at - .5) * 2, edge = level == 1 ? Math.Sqrt(1 - aside * aside) : .55 + .45 * Math.Sin(Math.PI * Math.Min(1, aside * .62)), odd = Noise(i * 5 + level), own = Noise(i * 11 + level * 3);
            tongues[i] = (3 + at * (W - 6) + (odd - .5) * 5, W / (double)n * (.86 + .3 * own), H * (.5 + .36 * (i % 2 == 1 ? 1 : .2 + .5 * odd)) * (.4 + .6 * edge), own * Math.PI * 2);
        }
        c.Shade(0, 0, W - 1, H - 1, (x, y) =>
        {
            double up = H - y - .5, heat = 0; if (Math.Min(x, W - 1 - x) + H - 1 - y < Corner) return Rgba.Clear;
            foreach (var (tx, wide, tall, phase) in tongues)
            {
                double h = up / (tall * (1 + .15 * Math.Sin(turn + phase))); if (h > 1) continue;
                double middle = tx + Math.Sin(turn + phase - h * 4) * (2 + level * 1.4) * h, off = Math.Abs(x + .5 - middle) / wide;
                heat = Math.Max(heat, 1 - h - Math.Pow(off, .8) * .85);
            }
            return heat <= .03 ? Rgba.Clear : heat < .2 ? Deep : heat < .46 ? Red : heat < .74 ? Hot : Gold;
        });
        for (int i = 0; i < level * 2; i++) // sparks that leave the fire and go out near the top
        {
            double t = (frame / (double)UiLayout.Flames.Frames + Noise(i + 40)) % 1; int x = (int)(8 + Noise(i * 3 + level) * (W - 16) + Math.Sin(turn + i) * 2), y = (int)(H * (.55 - .52 * t));
            c.Rect(x, y, t < .5 ? 2 : 1, t < .5 ? 2 : 1, t < .5 ? Gold : Hot);
        }
        return c;
    }

    static double Noise(int i) { double v = Math.Sin(i * 12.9898 + 4.1) * 43758.5453; return v - Math.Floor(v); }
}

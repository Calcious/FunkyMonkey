using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>Nothing. White paper that bends from the wall into the floor, one horizon, soft shadows. The lane is a cool light grey, so that white cloth stays lighter and maroon fur stays much darker than what is behind them.</summary>
public static class MainStudio
{
    const double W = 24, Mid = 12, Horizon = .95;
    static readonly Rgba[] Paper = Ramp("5E6A82 6E7A92 7E8AA2 8D99B0 9CA8BC ACB6C8 BCC5D4 CCD4E0 DCE2EB EBEFF5 F8FAFD FFFFFF");

    public static Location Build(string root)
    {
        var L = new Location(root, "main_studio", "Cover Version", W); var wall = Wall(L); L.Layer("paper", .3, -100, wall); var near = Near(L); L.Layer("near", 0, -40, near);
        var g = new PixelCanvas(near.Width, 80); g.Shade(0, 0, g.Width - 1, 79, (x, y) => { double dx = (x - X(Mid)) / 500.0; return y == 0 ? White : y == 1 ? Paper[8] : Pick(Paper, .86 - y * .0052 - dx * dx * .16, x, y, .8); }); L.Layer("ground", 0, -5, g);
        Walls(L, W, (a, x, y) => a < 1 ? Paper[10] : Pick(Paper, .20 + Math.Min(.2, a * .008) + (415 - y) * .0004, x, y, .7));
        L.Platform("floor", 0, 0, W, null); L.Doc.spawns = EmoRun.Spawns(6.5, W - 6.5, Mid); L.Light(Mid, 9, "#FFFFFF", 10, .15); L.WriteJson(); return L;
    }
    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(.3); double cx = (Mid - 2 * .3 + 1) * 32; c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double wy = Location.Top - y / 32.0, dx = (x - cx) / 400.0; // light comes from above and falls off to the sides
            double wall = .30 + Math.Pow(Math.Clamp((wy - 1.2) / 8.6, 0, 1), 1.25) * .74 - dx * dx * .13; if (wy > Horizon) { double bend = Pop.Soft(Horizon + 1.1, Horizon, wy); return Pick(Paper, wall - bend * .05, x, y, .9); }
            double fl = .36 + (Horizon - wy) * .10 - dx * dx * .12; return wy > Horizon - .04 ? Paper[2] : Pick(Paper, fl, x, y, .9);
        });
        // two large soft windows of light on the paper, almost not there
        foreach (var (x, y, w, h, k) in new[] { (-150.0, 6.9, 118.0, 74.0, .11), (150, 6.9, 118, 74, .11) }) c.Shade((int)(cx + x - w), Y(y) - (int)h, (int)(cx + x + w), Y(y) + (int)h, (i, j) => { double u = Math.Pow(Math.Abs(i - cx - x) / w, 4) + Math.Pow(Math.Abs(j - Y(y)) / h, 4); if (u < 1) Mix(c, i, j, White, Rust.Step((1 - u) * k * 2, i, j, 7)); return Rgba.Clear; }); return c;
    }
    /// <summary>All that is left of the studio: the lower edges of two soft boxes above, and the shadow they throw into the corners.</summary>
    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); foreach (double x in new[] { 6.6, 17.4 }) { int cx = X(x), y0 = Y(9.45); c.Rect(cx - 1, 0, 2, y0 - 20, Paper[2]); c.Shade(cx - 92, y0 - 30, cx + 92, y0, (i, j) => { double hw = 92 - (y0 - j) * 1.3; double u = Math.Abs(i + .5 - cx); return u > hw ? Rgba.Clear : j > y0 - 4 ? White : j == y0 - 4 ? Paper[4] : Pick(Paper, .32 - (y0 - j) * .006 + (Wrap(i - cx, 46) < 1 ? -.12 : 0), i, j, .4); }); }
        return c;
    }
}

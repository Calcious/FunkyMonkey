using ForgeCore;
using FunkyMonkey.UI;
using static TitleForge.Geo;
namespace TitleForge;

/// <summary>White masks and soft shapes; the game tints and moves them.</summary>
public static class Textures
{
    static Rgba W(double a) => new(255, 255, 255, (byte)Math.Clamp(a * 255 + .5, 0, 255));
    static PixelCanvas Make(int w, int h, Func<int, int, double> alpha) { var c = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) c.Px[y * w + x] = W(alpha(x, y)); return c; }

    /// <summary>Broad light rays, soft at both ends.</summary>
    public static PixelCanvas Rays() => Make(1024, 1024, (x, y) =>
    {
        double dx = (x - 511.5) / 512, dy = (y - 511.5) / 512, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) * 180 / Math.PI + 180, v = 0; if (r >= 1) return 0;
        for (int i = 0; i < 13; i++) { double c = i * 360.0 / 13 + (Rnd(i, 3) - .5) * 14, w = 4 + Rnd(i, 4) * 6, d = Math.Abs((a - c + 540) % 360 - 180); v = Math.Max(v, Step(w, w * .45, d) * (.6 + .4 * Rnd(i, 5))); }
        return v * Step(.26, .4, r) * Math.Pow(1 - r, .8);
    });
    /// <summary>The shine that stays put on a turning record: two opposite wedges.</summary>
    public static PixelCanvas Shine() => Make(512, 512, (x, y) =>
    {
        double dx = (x - 255.5) / 256, dy = (y - 255.5) / 256, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx); if (r >= 1) return 0;
        double g = r * 268 % 11, v = Math.Pow(Math.Abs(Math.Cos(a)), 14) + .5 * Math.Pow(Math.Abs(Math.Cos(a + 1.1)), 40); return Math.Min(1, v) * (.72 + .28 * Step(1.2, 2.6, Math.Abs(g - 5.5))) * Step(1, .97, r) * Step(.1, .3, r);
    });
    public static PixelCanvas Haze() => Make(512, 128, (x, y) =>
    {
        double v = 0, amp = .5; int per = 4; for (int o = 0; o < 4; o++) { v += Tile(x * per / 512.0, y * per / 220.0, per, o) * amp; amp *= .5; per *= 2; }
        return Step(.34, .78, v / .9375) * Math.Pow(Math.Sin((y + .5) / 128 * Math.PI), 1.3);
    });
    static double Tile(double x, double y, int per, int seed)
    {
        double H(int a, int b) => Rnd((a % per + per) % per, b, seed + 50); int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
        return (H(i, j) * (1 - u) + H(i + 1, j) * u) * (1 - v) + (H(i, j + 1) * (1 - u) + H(i + 1, j + 1) * u) * v;
    }
    /// <summary>Star, ember, petal and glow. Cells are listed in TitleMotion.</summary>
    public static PixelCanvas Sheet() => Make(64, 64, (x, y) =>
    {
        if (y < 32 && x < 32) { double u = Math.Abs(x - 15.5) / 15.5, v = Math.Abs(y - 15.5) / 15.5, r = Math.Sqrt(u * u + v * v), arm = Math.Max(Math.Exp(-v * v * 420) * Math.Pow(Math.Max(0, 1 - u), 1.6), Math.Exp(-u * u * 420) * Math.Pow(Math.Max(0, 1 - v), 1.6)); return Math.Max(arm, Math.Exp(-r * r * 26)) * Step(1, .9, Math.Max(u, v)); }
        if (y < 32) { double u = (x - 47.5) / 15.5, v = (y - 15.5) / 15.5, r = u * u + v * v; return r >= 1 ? 0 : Math.Pow(1 - r, 2.2); }
        if (y is >= 40 and < 48 && x < 8) return Step(3.6, 1.2, Math.Sqrt(Math.Pow(x - 3.5, 2) + Math.Pow(y - 43.5, 2)));
        if (y is >= 40 and < 56 && x is >= 16 and < 32) { double u = (x - 23.5) / 7, v = (y - 47.5) / 4.2 + u * u * .35, d = u * u + v * v * (1 + .6 * u); return u > .72 && Math.Abs(v - .3) < .22 ? 0 : Step(1, .78, d) * (.78 + .22 * Step(-.1, .3, v)); }
        return 0;
    });
    public static PixelCanvas White(PixelCanvas c, double top) { var o = new PixelCanvas(c.Width, c.Height); for (int i = 0; i < o.Px.Length; i++) o.Px[i] = W(c.Px[i].A / 255.0 * top); return o; }

    /// <summary>Carries the paint's color a little past its edge, so that smooth scaling shows no fringe.</summary>
    public static PixelCanvas Bleed(PixelCanvas c)
    {
        for (int n = 0; n < 3; n++)
        {
            var s = (Rgba[])c.Px.Clone(); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
            {
                int i = y * c.Width + x; if (s[i].A > 0 || s[i].R + s[i].G + s[i].B > 0) continue; int r = 0, g = 0, b = 0, k = 0;
                for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) if (c.Inside(x + u, y + v)) { var p = s[(y + v) * c.Width + x + u]; if (p.A > 0 || p.R + p.G + p.B > 0) { r += p.R; g += p.G; b += p.B; k++; } }
                if (k > 0) c.Px[i] = new((byte)(r / k), (byte)(g / k), (byte)(b / k), 0);
            }
        }
        return c;
    }
    public static PixelCanvas Cut(PixelCanvas c, TitleMotion.Box b, string name, bool strict = true)
    {
        int x0 = (int)b.X + Poster.BleedX, y0 = (int)b.Y + Poster.BleedY; var o = new PixelCanvas((int)b.W, (int)b.H); int lost = 0;
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { int u = x - x0, v = y - y0; if (o.Inside(u, v)) o.Px[v * o.Width + u] = c.Px[y * c.Width + x]; else if (c.Px[y * c.Width + x].A > 8) lost++; }
        if (strict && lost > 0) Console.WriteLine($"{name}: {lost} painted pixels lie outside its box in TitleMotion.Cut"); return o;
    }
}

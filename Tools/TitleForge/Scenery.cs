using EnvironmentForge;
using ForgeCore;
using UiForge;
using static EnvironmentForge.Kit;
using T = FunkyMonkey.UI.TitleMotion;
namespace TitleForge;

/// <summary>The Funky Shrine at dusk as a stage: the record moon, mountains and pagodas, the gate, and dark mist between the crew. Coordinates are menu pixels, 0,0 to 640,360.</summary>
public static class Scenery
{
    static readonly Rgba[] Sky = Ramp("08131A 0C1C26 14283A 2A2C50 47305E 6E3368 963A68 C04C5C E06C48 F2954A");
    static readonly Rgba[] Moon = Ramp("6E3428 9A4A26 C4682A DE8A30 F0AC44 FFDC8C");
    static Rgba C(string hex) => Rgba.Hex(hex);

    static PixelCanvas Layer(int i) => new((int)T.Cut[i].W, (int)T.Cut[i].H);
    static int OX(int i) => -(int)T.Cut[i].X; static int OY(int i) => -(int)T.Cut[i].Y;

    public static PixelCanvas SkyArt()
    {
        var c = Layer(T.Sky); int ox = OX(T.Sky), oy = OY(T.Sky), w = c.Width;
        c.Shade(0, 0, w, c.Height, (x, y) => { double d = Math.Abs(x - ox - 320) / 640.0; return Pick(Sky, Math.Clamp((y - oy + 70) / 290.0 - d * d * .22, 0, 1) * 1.0 + (Fbm(x / 90.0, y / 22.0, 4, 3) - .5) * .13, x, y); });
        for (int i = 0; i < 260; i++)
        {
            int x = (int)(Hash(i, 0, 9) * w), y = (int)(Hash(i, 1, 9) * (oy + 110)); c.Set(x, y, C(i % 9 == 0 ? "E9DFC4" : i % 2 == 0 ? "4A6A70" : "33505C"));
            if (i % 23 == 0) foreach (var (a, b) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }) c.Set(x + a, y + b, C("6A8A8A"));
        }
        // flat clouds, as in the Shrine
        void Cloud(double x, double y, double len, string a, string b) { for (int i = 0; i < 4; i++) { double l = len * (1 - i * .2), dx = (Hash(i, (int)x, 3) - .5) * 34; c.Limb(new(ox + x - l / 2 + dx, oy + y + i * 6 - 9), new(ox + x + l / 2 + dx, oy + y + i * 6 - 9), 3, 3, (_, s) => s > .45 ? C(b) : C(a)); } }
        Cloud(30, 40, 150, "1C2440", "2C3355"); Cloud(610, 30, 140, "1C2440", "2C3355"); Cloud(-190, 90, 170, "3A2A56", "543466"); Cloud(830, 84, 180, "3A2A56", "543466"); Cloud(110, 128, 150, "6A3164", "8C3C68"); Cloud(545, 122, 160, "6A3164", "8C3C68"); Cloud(-120, -60, 160, "101E2C", "1A2C3E"); Cloud(500, -90, 180, "101E2C", "1A2C3E"); Cloud(160, -120, 130, "101E2C", "1A2C3E");
        return c;
    }

    public const int MoonR = 126, MoonFrames = 24;
    /// <summary>The record turns: the light stays, the label and the scratches go round. One frame is a 24th of a turn.</summary>
    public static PixelCanvas MoonFrame(int n)
    {
        int s = MoonR * 2 + 2; var c = new PixelCanvas(s, s); double m = s / 2.0, spin = n * Math.PI * 2 / MoonFrames;
        c.Ellipse(new(m, m), MoonR, MoonR, (u, v) =>
        {
            double d = Math.Sqrt(u * u + v * v) * MoonR, a = Math.Atan2(v, u); int px = (int)(m + u * MoonR), py = (int)(m + v * MoonR);
            if (d < 3) return C("2A1838"); if (d < 25) { double g = a - spin; return d > 23 ? C("5A1B3E") : d is > 12 and < 13.4 ? C("8E2858") : Math.Sin(g) > .15 ? C("D8407E") : C("A82E66"); }
            if (d > MoonR - 2) return Moon[5]; if (d < 28) return Moon[0];
            double wedge = Math.Pow(Math.Abs(Math.Cos(a - .85)), 9), t = .42 + wedge * .5 - v * .14; bool groove = (int)d % 4 == 0, gap = d is > 54 and < 57 || d is > 78 and < 81;
            double sc = (a - spin + Math.PI * 4) % (Math.PI * 2); bool scratch = !groove && (sc < .5 && (int)d is 45 or 46 || sc is > 2.1 and < 2.7 && (int)d is 66 or 67 || sc is > 4.2 and < 4.6 && (int)d is 90 or 91);
            return gap ? Moon[1] : Pick(Moon, t - (groove ? .2 : 0) + (scratch ? .22 : 0), px, py, .6);
        });
        return c;
    }

    public static PixelCanvas Far()
    {
        var c = Layer(T.Far); int ox = OX(T.Far), oy = OY(T.Far); double M(int x, double s, int seed, double amp) => (Fbm(x / s, .5, seed, 4) - .5) * amp;
        // the middle stays low, so the record is seen
        double Dip(int x) => Math.Exp(-Math.Pow((x - ox - 320) / 150.0, 2));
        Columns(c, x => oy + 168 + Dip(x) * 26 - Math.Abs(Math.Sin(x / 128.0 + .6)) * 34 + M(x, 34, 21, 44), (x, y, d) => d < 1.5 ? C("8A4A78") : Pick(Ramp("5E3468 4A2C5C 38264E"), d / 80, x, y));
        Columns(c, x => oy + 192 + Dip(x) * 14 - Math.Abs(Math.Sin(x / 92.0 + 2.2)) * 26 + M(x, 22, 33, 36), (x, y, d) => d < 1.5 ? C("5E4470") : Pick(Ramp("3A2A50 2C2444 222038"), d / 60, x, y));
        void Pagoda(int cx, int by, int tiers, double s)
        {
            var m = Ramp("161A2C 1E2438 2C3450 54507A"); cx += ox; by += oy;
            for (int i = 0; i < tiers; i++) { int hw = (int)((34 - i * 4.5) * s), y = by - (int)((i + 1) * 27 * s); c.Rect(cx - (int)(hw * .55), y + 8, (int)(hw * 1.1), (int)(24 * s), m[0]); for (int k = -1; k <= 1; k++) c.Rect(cx + (int)(k * hw * .34) - 2, y + (int)(16 * s), 4, 5, C(k == 0 ? "FFC24A" : "D07A34")); Roof(c, cx, y, hw, (int)(10 * s), m, m[3], .3, 5); }
            int ty = by - (int)(tiers * 27 * s); c.Rect(cx, ty - 30, 2, 28, m[2]); for (int i = 0; i < 4; i++) c.Rect(cx - 3 + i / 2, ty - 12 - i * 4, 8 - i / 2 * 2, 1, m[3]);
        }
        Pagoda(-60, 236, 5, 1.1); Pagoda(-210, 230, 3, 1); Pagoda(702, 236, 4, 1.1); Pagoda(880, 232, 5, .9);
        return c;
    }

    static PixelCanvas ground; public static PixelCanvas torii, lantern;
    public static void Load(string art) { string e = Path.Combine(art, "Environments", "shrine"); ground = PngReader.Load(Path.Combine(e, "ground.png")); torii = PngReader.Load(Path.Combine(e, "torii.png")); lantern = PngReader.Load(Path.Combine(e, "stone_lantern.png")); }

    /// <summary>The Shrine's own floor: gold lip, planks, coloured tiles, stone. It repeats as far as the widest screen.</summary>
    public static void Floor(PixelCanvas c, int top, double dark)
    {
        for (int y = 0; y < c.Height - top; y++) for (int x = 0; x < c.Width; x++)
        {
            int sy = y < ground.Height ? y : 32 + (y - 32) % (ground.Height - 32); var p = ground.Get((x + 64) % ground.Width, sy); if (p.A < 128) continue;
            c.Set(x, top + y, Rgba.Lerp(p, C("140C22"), Math.Clamp(dark + (y > 26 ? .12 : 0), 0, 1)) with { A = 255 });
        }
    }
    public static PixelCanvas BackArt()
    {
        var c = Layer(T.Back); int ox = OX(T.Back), oy = OY(T.Back);
        c.Blit(torii, ox + 320 - torii.Width / 2, oy + 214 - torii.Height);
        Floor(c, oy + 212, .42); return c;
    }
    /// <summary>Dark mist, dithered: it swallows what stands behind it from its upper edge down.</summary>
    static PixelCanvas Mist(int layer, int from, int to, double most)
    {
        var c = Layer(layer); int oy = OY(layer); var dark = C("180E26");
        c.Shade(0, 0, c.Width, c.Height, (x, y) => Math.Min(1, (y - oy - from + (Fbm((x + 7 * layer) / 40.0, y / 16.0, 11 + layer, 3) - .5) * 26) / (to - from)) * most > PixelCanvas.Bayer(x, y) ? dark : Rgba.Clear); return c;
    }
    public static PixelCanvas HeroMist() => Mist(T.Hero, 196, 300, .72);
    public static PixelCanvas FrontMist() => Mist(T.Front, 254, 330, 1);
}

using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Punk;
namespace EnvironmentForge;

/// <summary>Sky and broken skyline behind the open-air places of Punk Rat, plus the shapes right in front of the camera.</summary>
public static class PunkBack
{
    public static readonly Rgba[] Night = Ramp("060A10 0A1118 101C24 182C32 244240 3A5E4E 5E8058 98A868"), Smoke = Ramp("0A0808 160E0C 28160F 482414 7A3A1A B0602A DE9440 F6CC74"), Dead = Ramp("04070B 070C12 0C151C 12202A 1A2E3A 28444E 3C5E66 5A8084");

    /// <summary>Low smoke lit from the horizon. moon: middle in pixels, or null.</summary>
    public static PixelCanvas Sky(Location L, double p, Rgba[] m, double horizon, int seed, double low = .92, (double x, double y, double r)? moon = null)
    {
        var c = L.NewLayer(p); int hz = Y(horizon); c.Shade(0, 0, c.Width, 415, (x, y) =>
        {
            double v = Math.Clamp(y / (double)hz, 0, 1), n = Fbm(x / 95.0 + y / 80.0, y / 21.0, seed, 4), under = Fbm(x / 95.0 + (y + 5) / 80.0, (y + 5) / 21.0, seed, 4), t = .05 + Math.Pow(v, 1.9) * low + (n - .5) * .5 * (1.1 - v * .4) + (n - under) * 1.2;
            if (moon is var (mx, my, r)) { double d = Math.Sqrt(Math.Pow(x + .5 - mx, 2) + Math.Pow(y + .5 - my, 2)); if (d < r) { double cr = Fbm(x / 9.0, y / 9.0, seed + 5, 3), veil = Math.Clamp((n - .5) * 3, 0, .6); return Rgba.Lerp(Pick(Ramp("6E8E8C 9CB8AC C8DCC4 EAF2DA"), 1.15 - d / r * .4 - (cr > .54 ? .35 : 0), x, y, .5), m[4], veil); } t += Math.Pow(Math.Max(0, 1 - (d - r) / 95), 2) * .42; }
            return Pick(m, t, x, y, .85);
        }); return c;
    }

    /// <summary>Two rows of gutted tenements: torn tops, tanks, aerials, a few windows with light or fire.</summary>
    public static void Skyline(PixelCanvas c, Rgba[] back, Rgba[] front, double yBack, double yFront, int seed, Rgba lamp, double lit, bool burning = false)
    {
        foreach (var (row, m, baseY) in new[] { (0, back, yBack), (1, front, yFront) })
        {
            int x = -14, i = 0; while (x < c.Width)
            {
                int bw = 40 + (int)(Hash(i, 1, seed + row) * 52), top = Y(baseY + Hash(i, 2, seed + row) * 2.0), x0 = x, broken = Hash(i, 3, seed + row) < .45 ? 1 : 0; double Torn(int a) => broken == 0 ? 0 : Math.Floor(Math.Pow(Noise(a / 9.0, i, seed + 3), 2) * 44 / 5) * 5 + (a - x0) * .16;
                c.Shade(x, top, x + bw - 1, 415, (a, b) => { double e = b - top - Torn(a); if (e < 0) return Rgba.Clear; return e < 2 || a == x0 ? m[3] : a > x0 + bw - 8 ? m[0] : (b / 4 + a / 9) % 5 == 0 ? m[2] : m[1]; });
                for (int gy = 0; gy < 11; gy++) for (int gx = 0; gx * 10 + 8 < bw - 10; gx++) { int a = x + 6 + gx * 10, b = top + 14 + gy * 14; if (c.Get(a, b - 3) == default || b - top < Torn(a) + 4) continue; double h = Hash(gx + i * 11, gy, seed + 5); bool on = h < lit; var q = on ? Rgba.Lerp(m[1], lamp, .45 + .4 * Hash(gx, gy, seed + i)) : m[0]; c.Rect(a, b, 5, 7, q); if (on && burning) c.Poly(new Pt[] { new(a - 1, b + 1), new(a + 2, b - 9 - h * 60), new(a + 6, b + 1) }, Rgba.Lerp(m[1], Flame[4], .7)); }
                int cx = x + bw / 2; if (broken == 0) { double k = Hash(i, 4, seed + row); if (k < .4) { foreach (int s in new[] { -8, 0, 7 }) c.Rect(cx + s, top - 10, 2, 10, m[0]); c.Shade(cx - 11, top - 32, cx + 10, top - 10, (a, b) => a < cx - 8 ? m[3] : b % 7 == 0 ? m[0] : m[1]); for (int r = 0; r < 7; r++) c.Rect(cx - 11 + r * 2, top - 33 - r, 22 - r * 4, 1, r == 0 ? m[3] : m[1]); } else if (k < .75) { c.Rect(cx, top - 30, 1, 30, m[1]); for (int j = 0; j < 4; j++) c.Rect(cx - 8 + j, top - 28 + j * 5, 17 - j * 2, 1, m[1]); c.Rect(cx - 16, top - 9, 8, 9, m[1]); } }
                x += bw + (int)(Hash(i, 5, seed + row) * 10) - 2; i++;
            }
        }
    }

    /// <summary>Barbed wire on top, bottles and torn planks at the bottom; black, with a thin edge of light.</summary>
    public static PixelCanvas Alley(Location L, Rgba rim, int seed, bool wire = true) => FrontShapes(L, rim, (f, d) =>
    {
        int w = f.Width; if (wire) { Pt p = new(-10, 12); for (int k = 0; k * 4 < w + 40; k++) { double x = k * 4, y = 11 + 9 * Math.Sin(x / 130.0) + 9 * Math.Sin(k * .7); Pt q = new(x + 7 * Math.Cos(k * .7), y); f.Limb(p, q, .8, .8, d); if (k % 5 == 0) { f.Limb(q + new Pt(-4, -3), q + new Pt(4, 3), .6, .6, d); f.Limb(q + new Pt(-4, 3), q + new Pt(4, -3), .6, .6, d); } p = q; } }
        for (int k = 0; k * 150 < w; k++) { double x = k * 150 + 20 + Hash(k, 1, seed) * 70; int y = Y(-1.76), kind = (int)(Hash(k, 2, seed) * 4); if (kind == 0) { for (int j = 0; j < 3; j++) { int a = (int)x + j * 11, b = y + j % 2 * 4; f.Rect(a, b, 7, 30, d); f.Rect(a + 2, b - 7, 3, 7, d); } } else if (kind == 1) { f.Limb(new(x, y + 22), new(x + 52, y + 2), 3, 3, d); f.Limb(new(x + 14, y + 26), new(x + 38, y - 4), 2.4, 2.4, d); } else if (kind == 2) { f.Ellipse(new(x + 20, y + 14), 19, 15, (u, v) => u * u + v * v > .3 ? d : Rgba.Clear); } else { f.Poly(new Pt[] { new(x, y + 24), new(x + 6, y + 2), new(x + 30, y - 3), new(x + 44, y + 8), new(x + 50, y + 24) }, d); f.Limb(new(x + 20, y), new(x + 27, y - 12), 1, .6, d); } }
    });

    /// <summary>Backs of the front row: ears, crests and a few raised fists.</summary>
    public static PixelCanvas FrontRow(Location L, Rgba rim, int seed) => FrontShapes(L, rim, (f, d) =>
    {
        int w = f.Width; f.Rect(0, 411, w, 5, d); for (int i = 0; i * 64 < w + 40; i++)
        {
            double x = i * 64 + Hash(i, 1, seed) * 24, y = Y(-1.68) + Hash(i, 2, seed) * 9, h = Hash(i, 3, seed); f.Ellipse(new(x, y), 10, 10, d); f.Ellipse(new(x, y + 25), 23, 16, d); double e = h < .4 ? 6 : h < .7 ? 3.6 : 6.6; foreach (int g in new[] { -1, 1 }) f.Ellipse(new(x + g * 9, y - 7), e, e, d); if (Hash(i, 4, seed) < .5) for (int k = -2; k <= 2; k++) f.Poly(new Pt[] { new(x + k * 3 - 2, y - 6), new(x + k * 4, y - 21 + Math.Abs(k) * 3), new(x + k * 3 + 2, y - 6) }, d);
            if (Hash(i, 5, seed) < .3) { double hx = x + 24, hy = y - 11; f.Limb(new(x + 17, y + 22), new(hx, hy), 5, 3.4, d); f.Ellipse(new(hx, hy), 5, 5, d); }
        }
    });
}

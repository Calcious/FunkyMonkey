using ForgeCore;
namespace CharacterForge;

/// <summary>What Metal Goat's later attacks leave on the stage. Each frame fills its cell, because the hit area is nearly the cell. White core, dark outline.</summary>
public static class Hazards
{
    static readonly Rgba W = Rgba.Hex("FFF3E2"), L = CorePalette.Lava, E = CorePalette.Ember, B = CorePalette.Blood, Ink = CorePalette.Ink;
    const double Turn = Math.PI / 2; // four frames make one loop
    static Rgba Heat(double v) => v < .36 ? W : v < .62 ? L : v < .86 ? E : B;

    public static void Save(string dir, string prev)
    {
        var all = new (string id, int w, int h, int n, int fps, Func<int, PixelCanvas> draw)[]
            { ("goat_spike", 32, 56, 4, 12, Spike), ("goat_pillar", 48, 256, 8, 14, Pillar), ("goat_wave", 32, 48, 4, 14, Wave), ("goat_meteor", 32, 40, 4, 14, Meteor), ("goat_flame", 40, 32, 4, 12, Flame) };
        var sheet = new PixelCanvas(48 * 8 + 170, 256); sheet.Fill(Rgba.Hex("3A1214")); sheet.Rect(384, 0, 170, 256, Rgba.Hex("1C0E14")); int y = 2;
        foreach (var a in all)
        {
            var s = PixelCanvas.Strip(Enumerable.Range(0, a.n).Select(a.draw).ToList()); s.SavePng(Path.Combine(dir, a.id + ".png")); File.WriteAllText(Path.Combine(dir, a.id + ".anims.json"), Props.Json(a.id, a.w, a.h, 0, a.fps, a.n));
            if (a.id == "goat_pillar") sheet.Blit(s, 0, 0); else { sheet.Blit(s, 388, y); y += a.h + 8; }
        }
        sheet.Upscale(4).SavePng(Path.Combine(prev, "hazards_4x.png"));
    }

    // Three iron spikes; frame 0 is the warning: hot ground with the tips showing.
    static PixelCanvas Spike(int k)
    {
        var c = new PixelCanvas(32, 56);
        void Tooth(double x, double half, double top, double lean)
        {
            for (int y = (int)top; y < 56; y++)
            {
                double t = (y - top) / (56 - top), h = .6 + half * t, m = x + lean * (1 - t);
                for (int i = 0; i < 32; i++) { double d = (i + .5 - m) / h; if (Math.Abs(d) > 1) continue; c.Set(i, y, d < -.45 ? Rgba.Hex("FFF3E2") : d < .05 ? Rgba.Hex("C9D0DC") : d < .5 ? Rgba.Hex("6D7285") : Rgba.Hex("3A3D4C")); }
                if (y > top + 9 && (y + (int)x) % 9 == 0) for (int i = 0; i < 32; i++) if (Math.Abs(i + .5 - m) < h) c.Set(i, y, Rgba.Hex("565A6C"));
            }
        }
        double up = k == 0 ? 0 : 1;
        if (k > 0) { Tooth(6.5, 6, 17 + k % 2, -2.5); Tooth(25.5, 6, 13 + (k + 1) % 2, 2.5); c.Outline(Ink); Tooth(16, 8.5, 1, 0); c.Outline(Ink); }
        else { Tooth(7, 3, 48, -1); Tooth(25, 3, 47, 1); Tooth(16, 4.5, 41, 0); c.Outline(Ink); }
        // molten floor breaking open around the base
        for (int x = 0; x < 32; x++) { double h = (k == 0 ? 3 : 5) + 2.5 * Math.Sin(x * .9 + k * Turn) + (x * 7 % 5) * .5; for (int j = 0; j < h; j++) c.Set(x, 55 - j, Heat(j / h * .95 + Math.Abs(x - 15.5) / 80)); }
        if (up == 0) for (int i = 0; i < 5; i++) c.Rect(3 + i * 6, 44 - i * 5 % 9, 1, 3, i % 2 == 0 ? L : E); else for (int i = 0; i < 4; i++) c.Set(2 + (i * 9 + k * 5) % 28, 8 + (i * 13 + (4 - k) * 4) % 34, i % 2 == 0 ? L : E);
        return c;
    }

    // Frames 0 to 3: the warning. A flat grille, level with the floor, and dashed lines where the edges of the fire will be.
    // Nothing may stick up out of the floor here: that would read as spikes. Frames 4 to 7: a column of fire as wide as the cell.
    static double Hash(int a, int b) { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xFFFF) / 65536.0; }

    static PixelCanvas Pillar(int f)
    {
        var c = new PixelCanvas(48, 256); bool warn = f < 4;
        if (warn)
        {
            for (int y = 96; y < 246; y++) { if ((y + f * 3) % 12 >= 6 || Hash(y / 12, 1) < (150 - y) / 90.0) continue; foreach (int x in new[] { 3, 43 }) { c.Set(x, y, E); c.Set(x + 1, y, y > 200 ? L : E); } }
            for (int i = 0; i < 7; i++) { int y = 244 - ((i * 23 + f * 6) % 96); c.Rect(10 + i * 13 % 29, y, y > 200 ? 2 : 1, 2, y > 215 ? L : E); } // sparks drift up: look up
        }
        else
        {
            int k = f - 4;
            for (int y = 1; y < 256; y++)
            {
                double p = y * Math.PI * 2 / 32 + k * Turn, neck = y < 26 ? Math.Sqrt(y / 26.0) : 1, flare = y > 238 ? 1 : .93;
                double left = 22.5 * neck * flare + Math.Sin(p) * 1.6 + Math.Sin(p * 2 + 1) * 1 - 1.5, right = 22.5 * neck * flare + Math.Sin(p + 2.4) * 1.6 + Math.Sin(p * 2 + 3) - 1.5, core = Math.Sin(p + 1) * 3;
                for (int x = 0; x < 48; x++)
                {
                    double d = x - 23.5, half = d < 0 ? left : right; if (Math.Abs(d) > half) continue;
                    double v = Math.Abs(d - core) / (half + 2) * .95, lick = Math.Sin(p + x * .55) * .1 + Math.Sin(p * 2 - x * .4) * .07; if (y < 26) v = Math.Max(v, (26 - y) / 30.0);
                    c.Set(x, y, Heat(v + lick));
                }
            }
        }
        if (!warn) c.Outline(Ink);
        // iron vent the fire comes out of
        c.Rect(0, 249, 48, 7, Ink); c.Rect(1, 250, 46, 4, Rgba.Hex("6D7285")); c.Rect(1, 250, 46, 1, Rgba.Hex("C9D0DC")); for (int i = 0; i < 6; i++) c.Rect(4 + i * 7, 251, 5, 3, (i + f) % 2 == 0 ? L : warn ? E : W);
        return c;
    }

    // Three crescents of sound, the front one tallest, all vibrating like a struck string.
    static PixelCanvas Wave(int k)
    {
        var c = new PixelCanvas(32, 48);
        void Arc(double front, double half, double thick, bool lead)
        {
            for (int y = 0; y < 48; y++)
            {
                double v = (y - 23.5) / half; if (Math.Abs(v) > 1) continue; double bow = front - v * v * (lead ? 13 : 10), zig = Math.Abs((y + k * 2) % 8 - 4) * .75 - 1.5, w = thick * Math.Sqrt(1 - v * v * .9);
                for (int x = 0; x < 32; x++) { double d = Math.Abs(x + .5 - (bow + zig - w)) / w; if (d <= 1) c.Set(x, y, lead ? Heat(d * .8 + Math.Abs(v) * .1) : d < .45 ? W : d < .75 ? L : E); }
            }
        }
        Arc(9 + k % 2, 17, 2, false); c.Outline(Ink); Arc(17 + (k + 1) % 2, 21, 2.6, false); c.Outline(Ink); Arc(30, 23, 5.4, true); c.Outline(Ink); return c;
    }

    // Burning rock, falling straight down, with the fire torn upwards.
    static PixelCanvas Meteor(int k)
    {
        var c = new PixelCanvas(32, 40);
        for (int x = 1; x < 31; x++)
        {
            double u = Math.Abs(x - 15.5) / 15, top = 1 + u * u * 10 + 7 * Math.Abs(Math.Sin(x * .62 + k * Turn / 2)); // tongues
            for (int y = (int)top; y < 39; y++) { double r = Math.Sqrt((x - 15.5) * (x - 15.5) + Math.Pow(Math.Max(0, y - 24), 2)); if (r > 14.6) continue; c.Set(x, y, Heat(Math.Max(u * .95, 1 - (y - top) / 17))); }
        }
        c.Outline(Ink);
        var rock = Enumerable.Range(0, 9).Select(i => new Pt(15.8, 26.3) + Geo.Dir(i * 40 + 12, i % 2 == 0 ? 11.4 : 9.8)).ToList(); var m = new PixelCanvas(32, 40);
        m.Poly(rock, (x, y) => { double q = x - 15.8 + (y - 26.3) * -1.0; return q < -7 ? Rgba.Hex("5C3A3A") : q < 5 ? Rgba.Hex("3A2228") : Rgba.Hex("7A4A3C"); });
        void Vein(Rgba a, params Pt[] p) { for (int i = 0; i + 1 < p.Length; i++) m.Line(p[i], p[i + 1], a); }
        Rgba hot = k % 2 == 0 ? L : W; Vein(hot, new(7, 22), new(11, 23), new(14, 20), new(19, 22)); Vein(hot, new(11, 23), new(12, 29), new(17, 31)); Vein(E, new(19, 22), new(24, 20)); Vein(E, new(17, 31), new(19, 28), new(24, 29));
        m.Outline(Ink); c.Blit(m, 0, 0);
        for (int x = 6; x < 26; x++) for (int y = 38; y > 30; y--) if (m.Get(x, y).A > 0 && m.Get(x, y) != Ink) { m.Set(x, y, Ink); c.Set(x, y, L); break; } // air burns under it
        return c;
    }

    // Five tongues on a white-hot bed, spanning the whole patch.
    static PixelCanvas Flame(int k)
    {
        var c = new PixelCanvas(40, 32);
        for (int x = 0; x < 40; x++) for (int y = 1; y < 32; y++)
        {
            double best = 9;
            for (int i = 0; i < 5; i++)
            {
                double h = new[] { 24, 29, 31, 28, 23 }[i] * (.9 + .1 * Math.Sin(k * Turn + i * 2.2)), t = (31.5 - y) / h; if (t > 1) continue;
                double mid = 5 + i * 7.4 + Math.Sin(t * 3.2 - k * Turn + i * 1.7) * 2.6 * t, half = 5.6 * Math.Pow(1 - t, .6) + .4; double d = Math.Abs(x + .5 - mid) / half; if (d <= 1) best = Math.Min(best, Math.Max(d * .9, t) * .74 + d * t * .5 + .06);
            }
            if (best < 9) c.Set(x, y, Heat(best));
        }
        c.Outline(Ink); return c;
    }
}

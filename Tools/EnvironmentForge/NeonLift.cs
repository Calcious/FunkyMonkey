using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Neon;
namespace EnvironmentForge;

/// <summary>Express Elevator: a round glass deck racing up the Spire. Three layers of city stream down at 4, 10 and 22 units per second.</summary>
public static class NeonLift
{
    const double W = 20; const int T = 768, CW = 704;   // 24-unit tiles; every row pattern divides 768

    public static Location Build(string root)
    {
        var L = new Location(root, "hawk_lift", "Express Elevator", W) { MaxRise = 2.85 };   // a full jump rises 3.06 units
        L.Layer("sky", 0, -100, Sky(L)); L.ScrollLayer("city_far", -80, Far(), 4); L.ScrollLayer("city_mid", -60, MidCity(), 10); L.ScrollLayer("shaft", -50, Shaft(), 22); L.Layer("cabin", 0, -40, Cabin(L)); L.Layer("ground", 0, -5, Ground(L)); L.Layer("foreground", 0, 50, Fore(L));
        L.Save("rain_rush.png", Rain(256, 416, 44, 6, 46, .03, 3, C("9A98E0"), 80)); for (int i = 0; i < 3; i++) L.Prop("rain_rush_" + i, "rain_rush.png", 2 + i * 8, -2.5, -55, 6, 18 + i);
        L.Save("ring_lights.png", RingLights()); L.Prop("ring_lights", "ring_lights.png", 10, 8.3, -39, 8, 12);
        L.Save("status_panel.png", Panel()); L.Prop("panel_l", "status_panel.png", 1.75, 4.6, -38, 8, 10); L.Prop("panel_r", "status_panel.png", 18.25, 4.6, -38, 8, 10, flip: true);
        L.Save("deck_thrust.png", Thrust()); foreach (var (x, i) in new[] { (4.6, 0), (10.0, 1), (15.4, 2) }) L.Prop("thrust_" + i, "deck_thrust.png", x, -2.5, -4, 6, 12);
        L.Save("hover_light.png", Hover(C("E050B0"))); foreach (var (x, i) in new[] { (8.45, 0), (11.55, 1) }) L.Prop("hover_" + i, "hover_light.png", x, 2.1, -11, 6, 10, "top-center");
        L.Save("glass_rail.png", Rail()); L.Prop("rail_l", "glass_rail.png", 1.0, 0, -12); L.Prop("rail_r", "glass_rail.png", 19.0, 0, -12, flip: true);
        L.Save("edge_wall.png", Edge(51)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, c) = Deck(3); L.Slices("cargo", a, b, c); L.Platform("floor", 0, 0, W, null); L.Platform("drone", 8, 2.8, 4, "cargo");
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(14, 0), ["bossStage"] = new(10, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(10, 6.5, "#8A7CFF", 9, .5); L.Light(10, -1.4, "#FF3DA5", 7, .4); L.Light(3, 5, "#7A5CE0", 5, .35); L.Light(17, 5, "#7A5CE0", 5, .35);
        L.WriteJson(); return L;
    }

    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(0); var r = Ramp("0C0C28 16123C 281C60 4A2688 7A3298 B0409C"); c.Shade(0, 0, c.Width, 415, (x, y) => { double n = Fbm(x / 70.0 + y / 160.0, y / 22.0, 42, 4), e = Math.Abs(x - 352) / 420.0; return Pick(r, y / 290.0 * .72 + (n - .5) * .6 - e * .1 + .08, x, y); }); return c;
    }

    /// <summary>Endless facade strip. setback narrows it for part of the tile, which gives the eye something to follow.</summary>
    static void Facade(PixelCanvas c, int x, int w, Rgba[] m, int seed, double lit, int px, int py, int ww, int wh, Rgba[] glass, (int from, int to, int inset)[] setbacks, bool lightRight)
    {
        c.Shade(x, 0, x + w - 1, T - 1, (i, j) =>
        {
            int inset = 0, lip = 0; foreach (var (f, t, n) in setbacks) { int d = Wrap(j - f, T); if (d < t - f) inset = n; if (d < 2 || d >= t - f && d < t - f + 2) lip = 1; } int a = i - x - inset, W = w - inset * 2; if (a < 0 || a >= W) return Rgba.Clear;
            if (lip == 1) return m[3]; int lx = lightRight ? W - 1 - a : a; if (lx == 0) return m[3]; if (lx == 1) return m[2]; if (lx >= W - W / 6) return m[0];
            int gx = (a - 3) / px, gy = j / py; bool win = a > 2 && (a - 3) % px < ww && j % py >= py - wh; if (!win) return j % py == 0 && py > 8 ? m[2] : m[1];
            bool on = Hash(gy, seed, 4) < lit * .3 ? Hash(gx + gy * 57, seed, 5) < .85 : Hash(gx + gy * 57, seed, 5) < lit * .5; if (!on) return (i + j) % 9 == 0 ? m[1] : m[0]; var g = glass[(int)(Hash(gx / 3 + gy * 31, seed, 6) * glass.Length)]; return py > 8 && j % py == py - wh ? Rgba.Lerp(g, Ice, .3) : g;
        });
    }

    /// <summary>Draws a feature three times so that it wraps over the tile edge.</summary>
    static void Wrapped(int y, Action<int> draw) { draw(y - T); draw(y); draw(y + T); }

    static PixelCanvas Far()
    {
        var c = new PixelCanvas(CW, T); var m = Ramp("16144A 1D1A5A 292472 5E4CB0"); var g = Ramp("6A58C8 8A6CE0 A84AA8 5E78D0"); int i = 0;
        foreach (var (x, w) in new[] { (34, 58), (112, 40), (176, 62), (262, 36), (392, 44), (452, 60), (532, 38), (590, 66) }) { int a = (int)(Hash(i, 1, 9) * 500), b = a + 120 + (int)(Hash(i, 2, 9) * 130); Facade(c, x, w, m, 80 + i, .5, 4, 6, 2, 3, g, new[] { (a, b, 6) }, x > 352); i++; }
        // Vertical signs and sky bridges
        foreach (var (x, y, h, col) in new[] { (150, 90, 74, "B8449C"), (236, 430, 90, "6A5CD8"), (438, 250, 80, "6A5CD8"), (512, 600, 96, "B8449C"), (298, 640, 60, "B8449C") }) Wrapped(y, q => { c.Rect(x, q, 8, h, m[0]); for (int k = 4; k < h - 6; k += 9) c.Rect(x + 2, q + k, 4, 6, C(col)); });
        foreach (var (x, w, y) in new[] { (92, 20, 330), (572, 18, 130), (152, 24, 700), (496, 36, 470) }) Wrapped(y, q => { c.Rect(x, q, w, 9, m[1]); c.Rect(x, q, w, 1, m[3]); for (int k = 2; k < w; k += 4) c.Rect(x + k, q + 4, 2, 2, g[1]); });
        return c;
    }

    static PixelCanvas MidCity()
    {
        var c = new PixelCanvas(CW, T); var m = Ramp("0A0A26 100F34 191748 443A92"); var g = Ramp("5A46B4 7452CC 9A3C90 4A60B0 A08AE8");
        Facade(c, 0, 118, m, 5, .5, 13, 16, 9, 9, g, new[] { (180, 380, 10) }, false); Facade(c, 126, 52, m, 6, .4, 8, 12, 5, 7, g, new[] { (460, 700, 12) }, false); Facade(c, 586, 118, m, 7, .5, 13, 16, 9, 9, g, new[] { (520, 690, 10) }, true); Facade(c, 520, 56, m, 8, .4, 8, 12, 5, 7, g, new[] { (60, 300, 12) }, true);
        foreach (int x in new[] { 60, 641 }) { c.Rect(x, 0, 5, T, m[0]); c.Rect(x, 0, 1, T, m[2]); for (int y = 0; y < T; y += 48) c.Rect(x - 1, y + 20, 7, 4, m[2]); }
        void Board(int x, int y, int w, int h, int kind) { var b = Neon.Board(w, h, kind, 1, .82); Wrapped(y, q => { c.Rect(x - 3, q + 8, 3, 4, m[3]); c.Rect(x - 3, q + h - 12, 3, 4, m[3]); c.Blit(b, x, q); }); }
        Board(96, 226, 104, 76, 1); Board(500, 446, 108, 80, 3); Board(24, 560, 84, 60, 2); Board(604, 90, 84, 64, 0);
        // Roof gardens, balconies and pipes break the window rhythm
        foreach (var (x, y, w) in new[] { (110, 420, 26), (110, 60, 26), (572, 330, 26), (572, 640, 26) }) Wrapped(y, q => { c.Rect(x, q, w, 5, m[2]); c.Rect(x, q, w, 1, m[3]); for (int k = 0; k < w; k += 5) c.Rect(x + k, q - 8, 1, 8, m[3]); c.Rect(x, q - 9, w, 1, m[3]); });
        return c;
    }

    /// <summary>The Spire's own frame, right behind the cabin: dark rails at both sides and one wide girder. Lights are pink and violet, never cyan.</summary>
    static PixelCanvas Shaft()
    {
        var c = new PixelCanvas(CW, T); var m = Ramp("070718 0E0E28 18183C 2A2A5C 4A4A8A");
        Wrapped(330, q => { c.Rect(60, q, CW - 120, 26, m[1]); c.Rect(60, q, CW - 120, 2, m[2]); c.Rect(60, q + 24, CW - 120, 2, m[0]); for (int x = 60; x < CW - 60; x += 52) { c.Limb(new(x, q + 4), new(x + 26, q + 22), 1.5, 1.5, m[0]); c.Limb(new(x + 26, q + 22), new(x + 52, q + 4), 1.5, 1.5, m[0]); } });
        foreach (int s in new[] { 0, 1 })
        {
            int X(int a, int w) => s == 0 ? a : CW - a - w; c.Rect(X(40, 30), 0, 30, T, m[1]); c.Rect(X(40, 2), 0, 2, T, m[0]); c.Rect(X(66, 3), 0, 3, T, m[3]); c.Rect(X(69, 1), 0, 1, T, m[4]); c.Rect(X(50, 8), 0, 8, T, m[0]);
            for (int y = 0; y < T; y += 64) { c.Rect(X(36, 38), y + 6, 38, 8, m[2]); c.Rect(X(36, 38), y + 6, 38, 1, m[4]); c.Rect(X(36, 38), y + 13, 38, 1, m[0]); c.Rect(X(52, 4), y + 28, 4, 22, C(y / 64 % 3 == 0 ? "D23C9C" : "5B3EC0")); if (y / 64 % 3 == 0) c.Rect(X(53, 2), y + 30, 2, 18, C("FF9AD2")); }
            for (int y = 0; y < T; y += 128) { Wrapped(y + 40, q => { for (int k = 0; k < 7; k++) c.Rect(X(74 + k * 3, 3), q + k * 3, 3, 26 - k * 3, m[1]); c.Rect(X(70, 24), q, 24, 3, m[3]); }); }
        }
        return c;
    }

    /// <summary>Fixed cabin: a tinted rear wall that keeps the streaming city behind the lane dark, ribs, and a canopy ring.</summary>
    static PixelCanvas Cabin(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width; int Y(double v) => Location.Y(v); int X(double v) => Location.X(v); var tint = C("0C0B2A");
        for (int y = 0; y < c.Height; y++) { double wy = Location.Top - y / 32.0, k = Math.Clamp((5.0 - wy) / 2.2, 0, 1) * 8; for (int x = 0; x < w; x++) { int i = (int)k; if (k - i > PixelCanvas.Bayer(x, y)) i++; c.Px[y * w + x] = tint.WithAlpha((byte)(22 + i * 19)); } }
        for (int k = 0; k < 4; k++) for (int y = Y(8.4); y < Y(0); y++) for (int o = 0; o < (k % 2 == 0 ? 26 : 9); o++) { int x = 110 + k * 150 + o + (Y(0) - y) / 3; if (y < Y(3.8) && c.Inside(x, y)) c.Set(x, y, C("C9B8FF").WithAlpha(26)); }
        // Handrail band and wall ribs
        c.Rect(0, Y(1.25), w, 5, Steel[1]); c.Rect(0, Y(1.25), w, 1, Steel[3]); c.Rect(0, Y(.3), w, 10, Steel[1]); c.Rect(0, Y(.3), w, 1, Steel[2]);
        foreach (double p in new[] { 3.4, 7.0, 13.0, 16.6 }) { int x = X(p); c.Rect(x - 4, Y(8.4), 8, Y(0) - Y(8.4), Steel[1]); c.Rect(x - 4, Y(8.4), 1, Y(0) - Y(8.4), Steel[2]); c.Rect(x + 3, Y(8.4), 1, Y(0) - Y(8.4), Steel[0]); }
        // Canopy ring
        c.Shade(0, 0, w, Y(8.0), (x, y) => { double u = (x + .5 - w / 2.0) / (w / 2.0), lo = Y(8.75) + 18 * u * u, hi = Y(9.75) + 26 * u * u; if (y < hi) return Rgba.Clear; if (y > lo) return Rgba.Clear; if (y > lo - 2) return Steel[0]; if (y > lo - 4) return Steel[5]; if (y < hi + 2) return Steel[4]; return (int)(x + 1000) % 56 == 0 ? Steel[0] : Pick(new[] { Steel[1], Steel[2], Steel[3] }, .9 - (y - hi) / 30, x, y, .6); });
        return c;
    }

    static PixelCanvas RingLights() => PixelCanvas.Strip(Frames(8, 640, 32, (c, i, t) =>
    {
        for (int k = 0; k < 20; k++) { double x = 16 + k * 32, u = (x - 320) / 352, y = 5 + 18 * u * u; bool on = Wrap(Math.Abs(k * 2 - 19) / 2 - i, 8) < 3; c.Rect((int)x - 8, (int)y, 16, 3, on ? C("B89AFF") : C("33246E")); if (on) { c.Rect((int)x - 7, (int)y, 14, 1, C("F0E4FF")); } }
    }));

    static PixelCanvas Panel() => PixelCanvas.Strip(Frames(8, 56, 88, (c, i, t) =>
    {
        Box(c, 2, 2, 52, 84, Steel, 2); c.Rect(5, 5, 46, 78, C("0E0C30")); for (int k = 0; k < 6; k++) { int y = 8 + Wrap(k * 12 + (int)(t * 12) - 4, 72); bool hot = y is > 30 and < 48; c.Poly(new Pt[] { new(16, y + 7), new(28, y), new(40, y + 7), new(40, y + 10), new(28, y + 3), new(16, y + 10) }, C(hot ? "FF7AC4" : "5B3EC0")); } c.Rect(5, 5, 46, 2, C("0E0C30")); for (int k = 0; k < 8; k++) c.Rect(8, 78 - k * 9, 3, 5, C(k <= i ? "A88AFF" : "241C54"));
        for (int y = 6; y < 82; y += 3) c.Shade(5, y, 50, y, (_, _) => C("0E0C30").WithAlpha(90)); c.Outline(Ink);
    }));

    static PixelCanvas Ground(Location L)
    {
        var c = new PixelCanvas(CW, 80); const double cx = 352, hw = 326;
        c.Shade(0, 0, CW, 79, (x, y) =>
        {
            double u = (x + .5 - cx) / hw, e = 1 - u * u, depth = 17 + 50 * Math.Sqrt(Math.Max(0, e)); if (Math.Abs(u) > 1.05 && y > 16) return Rgba.Clear; if (y > depth) return Rgba.Clear;
            if (y == 0) return Lip; if (y == 1) return LipLow; if (y < 5) return Steel[4 - y / 2]; if (y < 12) return (x / 3 + y) % 11 < 2 ? C("5A58B0") : C("23215C"); if (y < 16) return y == 12 ? Steel[4] : y == 15 ? Steel[0] : Steel[2];
            // Bowl underneath: radial ribs over tinted glass
            if (y > depth - 2) return Steel[5]; if (y > depth - 5) return Steel[2]; double ang = Math.Asin(Math.Clamp(u / Math.Sqrt(Math.Max(.05, 1 - Math.Pow((y - 16) / 54.0, 2))), -1, 1)) / Math.PI * 16; double fr = ang - Math.Floor(ang); if (fr < .07) return Steel[3]; if (y is > 26 and < 31) return (int)Math.Floor(ang * 2) % 2 == 0 ? C("C23A92") : C("5A2468"); if (y is 25 or 31) return Steel[1];
            return Pick(Ramp("14133C 201E5C 352F8A"), .8 - fr * .6 - (y - 16) / 90.0, x, y, .6).WithAlpha(226);
        }); return c;
    }

    static PixelCanvas Thrust() => PixelCanvas.Strip(Frames(6, 96, 32, (c, i, t) =>
    {
        for (int y = 0; y < 32; y++) for (int x = 0; x < 96; x++) { double v = y / 32.0, u = Math.Abs(x + .5 - 48) / (18 + v * 22); if (u > 1 || y < 6) continue; double n = Noise(x / 6.0, (y - t * 32 + 64) % 32 / 8.0, 7, 0, 4), q = (1 - v * .8) * (1 - u * u) * 4 * (.6 + n * .7); int s = (int)q; if (q - s > PixelCanvas.Bayer(x, y)) s++; if (s > 0) c.Set(x, y, C(s > 2 ? "E4B0FF" : "9A5CF0").WithAlpha((byte)(34 * s))); }
        c.Rect(34, 3, 28, 5, Steel[3]); c.Rect(34, 3, 28, 1, Steel[5]); c.Rect(37, 8, 22, 1, C("FFC8E8"));
    }));

    /// <summary>Curved glass rail; the outer end is on the left.</summary>
    static PixelCanvas Rail()
    {
        var c = new PixelCanvas(64, 44); c.Shade(2, 6, 61, 43, (x, y) => { double top = 6 + Math.Pow(x / 62.0, 2) * 9; if (y < top) return Rgba.Clear; if (y < top + 3) return y < top + 1 ? Steel[6] : Steel[4]; if (y > 39) return Steel[2]; return (x + y) % 22 < 4 ? C("A8A0F0").WithAlpha(120) : C("4A44A0").WithAlpha(110); });
        foreach (int x in new[] { 3, 30, 58 }) { int t = (int)(6 + Math.Pow(x / 62.0, 2) * 9); c.Rect(x, t + 3, 3, 41 - t, Steel[4]); c.Rect(x + 2, t + 3, 1, 41 - t, Steel[2]); } c.Outline(Ink); return c;
    }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width; foreach (int s in new[] { 0, 1 }) for (int y = 0; y < 416; y++) { double v = Math.Clamp((130 - y) / 130.0, 0, 1), ww = 34 + v * v * 46; for (int k = 0; k < ww; k++) { int x = s == 0 ? k : w - 1 - k; c.Set(x, y, k > ww - 2 ? C("2A2858") : C("060614")); } } return c;
    }
}

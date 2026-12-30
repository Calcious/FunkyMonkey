using ForgeCore;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;
using C = FunkyMonkey.UI.UiLayout.Arcade;

namespace UiForge;

/// <summary>The rematch cabinet of the Shrine: an arcade machine with a tube screen and a panel of heavy buttons.</summary>
static class Arcade
{
    static readonly Rgba White = Wood.White, Pink = Rgba.Hex("FF3D8E"), Aqua = Rgba.Hex("4FE8E0"), Tube = Rgba.Hex("0C1022");
    static readonly Rgba[] Wall = [Rgba.Hex("0B0A14"), Rgba.Hex("14111F"), Rgba.Hex("191427"), Rgba.Hex("211A31")];
    static readonly Rgba[] Stripes = [Rgba.Hex("B51A5E"), Rgba.Hex("D9562A"), Rgba.Hex("D99A2B"), Rgba.Hex("1F7A72")];

    public static PixelCanvas Backdrop()
    {
        var c = new PixelCanvas(Wood.W, Wood.H); const int ox = Wood.OffX, oy = Wood.OffY; var s = C.Screen; var p = C.Panel; var sign = C.Sign;
        c.Shade(0, 0, Wood.W - 1, Wood.H - 1, (px, py) =>
        {
            int x = px - ox, y = py - oy; double dither = PixelCanvas.Bayer(px, py);
            // The dark room, with some light from the screen on the wall and the carpet.
            double edge = Math.Max(4 - x, x - 635); if (y < 0) edge = Math.Max(edge, -y);
            if (edge <= 0 && y is >= 0 and < 356)
            {
                if (edge > -2) return Wood.Shadow; if (edge > -5) return Wood.Bar((-edge - 2) / 3.0);
                bool side = x < p.X - 2 || x > p.Right + 1; // stripes run down both cheeks of the machine
                if (side && y > 48 && y < p.Bottom + 2) { int d = x < 320 ? x + y / 3 : 640 - x + y / 3; return Rgba.Lerp(Stripes[d / 9 % 4], Wood.Shadow, d % 9 == 0 ? .8 : .28); }
                if (y < 46) return (x + y) % 6 < 1 ? Rgba.Hex("2A1838") : Rgba.Hex("1E1129"); // speaker cloth beside the sign
                return y >= p.Bottom + 2 ? y == p.Bottom + 2 ? Rgba.Hex("3B2C4E") : Rgba.Hex("120D1C") : Rgba.Hex("191023");
            }
            double light = 1 - edge / 70 - Math.Abs(y - 150) / 420.0; Rgba k = y > 300 ? (Math.Abs(px % 24 - 12) + Math.Abs(py % 16 - 8) is 7 or 8) ? Rgba.Hex("3A1B4A") : Rgba.Hex("170E22") : Wood.Plank(x, y, Wall, 36);
            return light > dither ? Rgba.Lerp(k, Rgba.Hex("6A2FA0"), .3) : k;
        });
        // The bezel slopes in towards the tube.
        for (int i = 8; i >= 0; i--) c.Rect(ox + s.X - i, oy + s.Y - i, s.W + i * 2, s.H + i * 2, i == 8 ? Ink : i > 6 ? Rgba.Hex("4B3A62") : i > 1 ? Rgba.Hex("231A30") : Rgba.Hex("05060C"));
        c.Shade(ox + s.X, oy + s.Y, ox + s.Right - 1, oy + s.Bottom - 1, (px, py) =>
        {
            int x = px - ox - s.X, y = py - oy - s.Y, near = Math.Min(Math.Min(x, s.W - 1 - x), Math.Min(y, s.H - 1 - y)); if (near + Math.Max(0, 6 - Math.Min(x, s.W - 1 - x)) < 5 && Math.Min(x, s.W - 1 - x) + Math.Min(y, s.H - 1 - y) < 7) return Rgba.Hex("05060C");
            Rgba k = Tube; double cx = (x - s.W / 2.0) / s.W, cy = (y - s.H / 2.0) / s.H; if (cx * cx + cy * cy < .13 + (PixelCanvas.Bayer(x, y) - .5) * .05) k = Rgba.Hex("121836");
            // A road of light towards the far end, low behind the row of bosses.
            int road = y - 122; if (road >= 0) { double depth = 14.0 / (road + 3); if (road == 0) return Rgba.Hex("5A2A86"); double lane = (x - s.W / 2.0) * depth / 26; bool across = road is 4 or 10 or 19 or 32 or 50; if (across || Math.Abs(lane - Math.Round(lane)) < depth * .028) k = Rgba.Hex("2B2358"); }
            return y % 3 == 0 ? Rgba.Lerp(k, Rgba.Hex("05060C"), .38) : k;
        });
        for (int i = 0; i < 26; i++) { int x = ox + s.X + 12 + (int)(Wood.Hash(i * 7) * (s.W - 24)), y = oy + s.Y + 6 + (int)(Wood.Hash(i * 13 + 5) * 108); c.Set(x, y, i % 4 == 0 ? Rgba.Hex("6E5BA8") : Rgba.Hex("3A3568")); }

        // The panel leans towards the player: a bright front edge, brushed metal, and screws.
        int bx = ox + p.X, by = oy + p.Y; c.Rect(bx - 1, by - 1, p.W + 2, p.H + 3, Ink);
        c.Shade(bx, by, bx + p.W - 1, by + p.H - 1, (px, py) => { int y = py - by; if (y == 0) return Rgba.Hex("6B5788"); if (y >= p.H - 4) return Wood.Bar((y - p.H + 4) / 4.0); return Wood.Hash(py * 3 + px / 37) > .72 ? Rgba.Hex("2B213D") : Rgba.Hex("261D36"); });
        foreach (int x in new[] { bx + 4, bx + p.W - 8 }) foreach (int y in new[] { by + 4, by + p.H - 12 }) { c.Rect(x, y, 4, 4, Rgba.Hex("8E7CB0")); c.Rect(x, y + 2, 4, 1, Ink); }
        var b = C.Start; c.Ellipse(new(ox + b.X + b.W / 2.0, oy + b.Y + b.H / 2.0 + 2), b.W / 2.0 + 4, b.H / 2.0 + 4, (u, v) => u * u + v * v > .86 ? Rgba.Hex("4B3A62") : Rgba.Hex("120D1C"));

        // The sign: letters on dark glass between two tubes of light.
        int sx = ox + sign.X, sy = oy + sign.Y; c.Rect(sx - 1, sy - 1, sign.W + 2, sign.H + 2, Ink); c.Shade(sx, sy, sx + sign.W - 1, sy + sign.H - 1, (px, py) =>
        {
            int d = Math.Min(Math.Min(px - sx, sx + sign.W - 1 - px), Math.Min(py - sy, sy + sign.H - 1 - py)); return d == 0 ? Rgba.Hex("8A1F5C") : d == 1 ? Rgba.Hex("FFC2DC") : d == 2 ? Pink : d == 3 ? Rgba.Hex("8A1F5C") : (px + py) % 9 == 0 ? Rgba.Hex("2E1240") : Rgba.Hex("240D33");
        });
        return c;
    }

    public static void AddSprites()
    {
        var frame = new PixelCanvas(C.Portrait.W, C.Portrait.H); int n = frame.Width;
        frame.Shade(0, 0, n - 1, n - 1, (x, y) => { int d = Math.Min(Math.Min(x, n - 1 - x), Math.Min(y, n - 1 - y)), cut = Math.Min(x, n - 1 - x) + Math.Min(y, n - 1 - y); if (cut < 6) return Rgba.Clear; if (cut is 6 or 7) d = Math.Min(d, cut - 6); return d == 0 ? Ink : d == 1 ? Aqua : d == 2 ? Rgba.Hex("1F8F96") : d == 3 ? Ink : Rgba.Clear; });
        Sprites.Add("arcade_frame", frame);

        var pick = new PixelCanvas(C.RackSize, C.RackSize); n = C.RackSize;
        pick.Shade(0, 0, n - 1, n - 1, (x, y) => { int d = Math.Min(Math.Min(x, n - 1 - x), Math.Min(y, n - 1 - y)); return d == 0 ? White : d == 1 ? new Rgba(214, 214, 214) : d == 2 ? Ink : Rgba.Clear; });
        Sprites.Add("arcade_pick", pick);

        // Practice: dark until chosen, then lit from inside. Under the pointer the whole key turns pink.
        Sprites.Add("heat_idle", Key(C.Heat, Rgba.Hex("2A3F57"), Rgba.Hex("1D2C40"), Rgba.Hex("4A6A8C")));
        Sprites.Add("heat_focus", Key(C.Heat, Rgba.Hex("D42A78"), Rgba.Hex("A81D62"), Rgba.Hex("FFB0D0")));
        Sprites.Add("heat_on", Key(C.Heat, Rgba.Hex("6A2430"), Rgba.Hex("521A28"), Gold, true));
        Sprites.Add("heat_on_focus", Key(C.Heat, Rgba.Hex("F0227A"), Rgba.Hex("C51A66"), Gold, true));
        Sprites.Add("spark", Spark());
        Sprites.Add("arcade_start", Start(false)); Sprites.Add("arcade_start_on", Start(true));

        var set = new UiRect(0, 0, UiLayout.Loadout.Set(0).W, UiLayout.Loadout.Set(0).H);
        Sprites.Add("set_idle", Key(set, Rgba.Hex("14383A"), Rgba.Hex("102C2F"), DeepTeal)); Sprites.Add("set_focus", Key(set, Rgba.Hex("FF3D8E"), Magenta, Gold, true)); Sprites.Add("set_off", Key(set, Rgba.Hex("111D22"), Rgba.Hex("0E181C"), Rgba.Hex("2C3A3F")));
        // All five moves are this owner's: a heavy frame in the owner's color.
        var glow = new PixelCanvas(set.W, set.H); for (int y = 0; y < set.H; y++) for (int x = 0; x < set.W; x++) { int d = Depth(x, y, set.W, set.H, 3); if (d is >= 0 and < 3) glow.Set(x, y, d == 0 ? White : d == 1 ? White : new Rgba(150, 150, 150)); } Sprites.Add("set_glow", glow);
        AddNumbers();
    }

    static int Depth(int x, int y, int w, int h, int cut) { int a = Math.Min(x, w - 1 - x), b = Math.Min(y, h - 1 - y); return a + b < cut ? -1 : Math.Min(Math.Min(a, b), a + b - cut); }

    static PixelCanvas Key(UiRect r, Rgba top, Rgba low, Rgba edge, bool heavy = false)
    {
        var c = new PixelCanvas(r.W, r.H); for (int y = 0; y < r.H; y++) for (int x = 0; x < r.W; x++) { int d = Depth(x, y, r.W, r.H, 3); if (d >= 0) c.Set(x, y, d == 0 || heavy && d == 1 ? edge : y >= r.H - 4 ? Rgba.Lerp(low, Ink, .4) : y < r.H / 2 ? top : low); }
        return c;
    }

    static PixelCanvas Spark()
    {
        var c = new PixelCanvas(8, 11); Rgba red = Rgba.Hex("E2421E"), hot = Rgba.Hex("FF8A2E"); string[] rows = ["...r....", "...rr...", "..rrr.r.", "..rhrrr.", ".rrhhrr.", ".rhhghr.", ".rhgghr.", ".rhgghr.", "..rggr.."];
        for (int y = 0; y < rows.Length; y++) for (int x = 0; x < 8; x++) if (rows[y][x] != '.') c.Set(x, y + 1, rows[y][x] == 'r' ? red : rows[y][x] == 'h' ? hot : Rgba.Hex("FFE08A")); return c;
    }

    /// <summary>A wide dome. The label stands 4 px above the middle.</summary>
    static PixelCanvas Start(bool on)
    {
        var c = new PixelCanvas(C.Start.W, C.Start.H); double m = c.Width / 2.0; Rgba body = on ? Rgba.Hex("FF4A96") : Rgba.Hex("D11E68"), low = on ? Rgba.Hex("E02A7A") : Rgba.Hex("A81552"), side = Rgba.Hex("5E0E34");
        c.Ellipse(new(m, 34), m - 4, 26, side); c.Ellipse(new(m, 26), m - 4, 25, (u, v) => { double r = u * u + v * v; return r > .9 ? on ? Gold : Rgba.Hex("FF8FBE") : v > .45 + (PixelCanvas.Bayer((int)(u * 46 + 60), (int)(v * 24 + 60)) - .5) * .3 ? low : body; });
        c.Ellipse(new(m - 8, 7), 26, 2.2, Rgba.Hex(on ? "FFC2DC" : "F2679F")); c.Outline(Ink); return c;
    }

    // 7x11 figures with a two pixel stroke, read at a glance while everything moves.
    static readonly string[] Figures =
    [
        ".#####.|#######|##...##|##...##|##...##|##...##|##...##|##...##|##...##|#######|.#####.",
        "..###..|.####..|#####..|..###..|..###..|..###..|..###..|..###..|..###..|#######|#######",
        ".#####.|#######|##...##|.....##|....###|...###.|..###..|.###...|###....|#######|#######",
        ".#####.|#######|##...##|.....##|..####.|..####.|.....##|.....##|##...##|#######|.#####.",
        "....###|...####|..#####|.###.##|###..##|##...##|#######|#######|.....##|.....##|.....##",
        "#######|#######|##.....|##.....|######.|#######|.....##|.....##|##...##|#######|.#####.",
        ".#####.|#######|##...##|##.....|######.|#######|##...##|##...##|##...##|#######|.#####.",
        "#######|#######|.....##|....###|....##.|...###.|...##..|..###..|..##...|..##...|..##...",
        ".#####.|#######|##...##|##...##|.#####.|.#####.|##...##|##...##|##...##|#######|.#####.",
        ".#####.|#######|##...##|##...##|##...##|#######|.######|.....##|##...##|#######|.#####."
    ];

    static void AddNumbers()
    {
        for (int i = 0; i < 10; i++) Sprites.Add("num_" + i, Figure(Figures[i]));
        Sprites.Add("num_plus", Figure(".......|.......|.......|..###..|..###..|#######|#######|..###..|..###..|.......|.......")); Sprites.Add("num_minus", Figure(".......|.......|.......|.......|.......|.#####.|.#####.|.......|.......|.......|......."));
    }

    static PixelCanvas Figure(string rows)
    {
        var c = new PixelCanvas(UiLayout.Numbers.DigitW, UiLayout.Numbers.DigitH); var r = rows.Split('|'); for (int y = 0; y < r.Length; y++) for (int x = 0; x < 7; x++) if (r[y][x] == '#') c.Set(x + 1, y + 1, y > 7 ? new Rgba(226, 226, 226) : White);
        c.Outline(Ink, true); return c;
    }
}

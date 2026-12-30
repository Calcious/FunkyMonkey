using System.Text;
using ForgeCore;
using static ForgeCore.CorePalette;

namespace UiForge;

sealed class Sprite { public PixelCanvas Px; public int L, B, R, T; public int X, Y; }

/// <summary>Draws and packs the interface atlas. Shapes lean at one shared slope: 1 px per 3 rows.</summary>
static class Sprites
{
    public static readonly Dictionary<string, Sprite> All = new();
    static readonly Rgba White = new(255, 255, 255), InkSoft = Rgba.Hex("0E1D21"), Off = Rgba.Hex("1A2A2E"), OffEdge = Rgba.Hex("3B4B50");

    internal static void Add(string name, PixelCanvas c, int l = 0, int b = 0, int r = 0, int t = 0) => All.Add(name, new Sprite { Px = c, L = l, B = b, R = r, T = t });
    static int Lean(int h, int y) => (h - 1 - y) / 3;

    static PixelCanvas Slant(int w, int h, Func<int, int, Rgba> fill, Rgba edge, int thick)
    {
        var c = new PixelCanvas(w, h); int lean = Lean(h, 0);
        for (int y = 0; y < h; y++)
        {
            int a = Lean(h, y), b = w - lean + a;
            for (int x = a; x < b; x++) c.Set(x, y, y < thick || y >= h - thick || x < a + thick || x >= b - thick ? edge : fill(x, y));
        }
        return c;
    }

    static void AddSlant(string name, int h, Func<int, int, Rgba> fill, Rgba edge, int thick)
    {
        int cap = Lean(h, 0) + thick + 2; Add(name, Slant(cap * 2 + 8, h, fill, edge, thick), cap, 0, cap, 0);
    }

    /// <summary>Record-sleeve panel: clipped corners, keyline, and a misprinted colour slab behind the lower right.</summary>
    static PixelCanvas Panel(int size, int cut, Rgba fill, Rgba edge, Rgba slab, int thick)
    {
        var c = new PixelCanvas(size, size); int d = slab.A > 0 ? 3 : 0, n = size - d;
        int Depth(int x, int y) => x < 0 || y < 0 || x >= n || y >= n ? -1 : Math.Min(Math.Min(Math.Min(x, y), Math.Min(n - 1 - x, n - 1 - y)), Math.Min(x + y - cut, 2 * n - 2 - x - y - cut));
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            if (d > 0 && Depth(x - d, y - d) >= 0) c.Set(x, y, slab);
            int e = Depth(x, y); if (e >= 0) c.Px[y * size + x] = e < thick ? edge : e == thick ? Ink : fill;
        }
        return c;
    }

    static PixelCanvas Art(string rows, Dictionary<char, Rgba> key)
    {
        var r = rows.Trim().Split('\n').Select(l => l.Trim()).ToArray(); var c = new PixelCanvas(r.Max(l => l.Length), r.Length);
        for (int y = 0; y < r.Length; y++) for (int x = 0; x < r[y].Length; x++) if (key.TryGetValue(r[y][x], out var k)) c.Set(x, y, k);
        return c;
    }

    static readonly Dictionary<char, Rgba> Key = new() { ['k'] = Ink, ['w'] = Cream, ['g'] = Gold, ['o'] = Orange, ['m'] = Magenta, ['p'] = Plum, ['t'] = BrightTeal, ['d'] = DeepTeal, ['s'] = Steel, ['i'] = Iron, ['W'] = White, ['x'] = OffEdge };

    public static void Build(string dir)
    {
        // Buttons: selection changes colour and shape (a gold notch and a longer body).
        AddSlant("btn_idle", 22, (_, y) => y < 11 ? Rgba.Hex("14383A") : Rgba.Hex("102C2F"), DeepTeal, 1);
        AddSlant("btn_press", 22, (_, _) => Plum, Cream, 2);
        AddSlant("btn_off", 22, (x, y) => (x + y) % 4 == 0 ? OffEdge.WithAlpha(110) : Ink, OffEdge, 1);
        var focus = Slant(44, 22, (_, y) => y < 11 ? Rgba.Hex("FF3D8E") : Magenta, Gold, 2);
        for (int y = 5; y < 17; y++) for (int x = 0; x < 6 - Math.Abs(y - 11); x++) focus.Set(Lean(22, y) + 3 + x, y, Gold);
        Add("btn_focus", focus, 17, 0, 14, 0);

        AddSlant("tab_white", 16, (_, y) => y < 8 ? White : new Rgba(214, 214, 214), Ink, 1);
        AddSlant("tab_off", 16, (_, _) => Ink.WithAlpha(215), OffEdge, 1);
        AddSlant("tag_gold", 20, (_, y) => y < 10 ? Gold : Rgba.Hex("E09A28"), Ink, 1);
        AddSlant("strip_ink", 22, (_, _) => Ink.WithAlpha(235), Gold, 1);
        AddSlant("banner_ink", 28, (_, _) => InkSoft.WithAlpha(235), DeepTeal, 1);
        AddSlant("banner_sub", 30, (_, y) => y % 4 == 3 ? Rgba.Hex("0F2226") : Ink, Gold, 2);
        AddSlant("banner_big", 44, (_, y) => y > 24 && y % 3 == 0 ? Rgba.Hex("C51A66") : Magenta, Gold, 2);
        AddSlant("banner_dark", 44, (_, y) => y > 24 && y % 3 == 0 ? Rgba.Hex("182C31") : InkSoft, Steel, 2);
        AddSlant("banner_area", 48, (_, _) => Ink.WithAlpha(225), Gold, 2);
        AddSlant("bar_frame", 16, (_, _) => Ink, Gold, 2);
        AddSlant("bar_frame_boss", 16, (_, _) => Ink, Cream, 2);
        AddSlant("bar_fill", 10, (_, y) => y < 2 ? White : y < 7 ? new Rgba(224, 224, 224) : new Rgba(172, 172, 172), new Rgba(236, 236, 236), 0);

        Add("panel_gold", Panel(43, 9, InkSoft.WithAlpha(244), Gold, Magenta, 2), 16, 16, 16, 16);
        Add("panel_card", Panel(43, 9, Rgba.Hex("16282E"), Gold, Magenta, 2), 16, 16, 16, 16); // lies over texts, so nothing may show through
        Add("panel_teal", Panel(43, 9, InkSoft.WithAlpha(244), DeepTeal, Rgba.Clear, 2), 16, 16, 16, 16);
        Add("cell_idle", Panel(43, 9, Rgba.Hex("102628"), DeepTeal, Rgba.Clear, 2), 16, 16, 16, 16);
        Add("cell_off", Panel(43, 9, Ink, OffEdge, Rgba.Clear, 1), 16, 16, 16, 16);
        Add("cell_focus", Panel(43, 9, Rgba.Hex("3A1838"), Magenta, Gold, 3), 16, 16, 16, 16);
        Add("portrait_frame", Panel(43, 9, Midnight, Gold, Rgba.Clear, 2), 16, 16, 16, 16);
        // Low rows need a smaller cut, or their corners would be squeezed.
        Add("row_idle", Panel(23, 5, Rgba.Hex("102628"), DeepTeal, Rgba.Clear, 2), 9, 9, 9, 9);
        Add("row_focus", Panel(23, 5, Rgba.Hex("3A1838"), Magenta, Gold, 2), 9, 9, 9, 9);

        var key = new PixelCanvas(16, 16); key.Rect(1, 0, 14, 16, Ink); key.Rect(0, 1, 16, 14, Ink); key.Rect(1, 1, 14, 14, Rgba.Hex("B9A88B")); key.Rect(2, 1, 12, 11, Cream); Add("key", key, 5, 0, 5, 0);
        AddTrack(); AddPads(); AddSmall(); AddCallouts(); AddBarLock(); AddRemix();

        foreach (string name in Icons.All.Keys) foreach (int size in new[] { 15, 32, 48, 96 }) Add($"{name}_{size}", size == 15 && name == "icon_pop" ? SmallFlamingo() : Icons.Draw(name, size)); // 15 px beside text, the rest stand alone
        foreach (string name in Icons.RemixArt.Keys) { Add(name, Icons.DrawRemix(name, 32)); Add(name + "_16", Icons.DrawRemix(name, 16)); }
        foreach (string name in Icons.HandArt.Keys) { Add(name, Icons.DrawHand(name, 32)); Add(name + "_16", Icons.DrawHand(name, 16)); }
        foreach (string name in Icons.RelicArt.Keys) foreach (int size in new[] { 15, 48, 96 }) Add($"{name}_{size}", Icons.DrawRelic(name, size));
        Add("slash", Slash(88, 58)); Add("slash_big", Slash(108, 104));
        AddBrand(); AddHand(); Flames.AddSprites(); Jukebox.AddSprites(); Closet.AddSprites(); Arcade.AddSprites(); Icons.AddMantis();
        Pack(Path.Combine(dir, "ui_atlas"));
        Jukebox.Backdrop().SavePng(Path.Combine(dir, "bg_jukebox.png")); Closet.Backdrop().SavePng(Path.Combine(dir, "bg_closet.png")); Arcade.Backdrop().SavePng(Path.Combine(dir, "bg_arcade.png"));
        Backdrop().SavePng(Path.Combine(dir, "bg_sunburst.png"));
        Pointer().SavePng(Path.Combine(dir, "cursor_pointer.png"));
    }

    /// <summary>Her neck needs every pixel at this size, so she is set by hand.</summary>
    static PixelCanvas SmallFlamingo()
    {
        var c = Art("...............\n......pppp.....\n.....pwpppcc...\n.....ppkppccc..\n.....ppp...kc..\n.....pp....k...\n.....ppp.......\n......pppp.....\n........ppp....\n.gs......pp....\n.sspppppppp....\n.ssspppppp.....\n..ssspppp......\n......s........\n......s........", new() { ['p'] = Rgba.Hex("FF7DBB"), ['w'] = Rgba.Hex("FFD6EA"), ['s'] = Rgba.Hex("C94A8C"), ['c'] = Cream, ['k'] = Ink, ['g'] = Gold }); c.Outline(Ink); return c;
    }

    /// <summary>Shapes that take the color of whoever a move belongs to: white parts are tinted, ink stays dark.</summary>
    static void AddBrand()
    {
        foreach (var (name, h) in new[] { ("tab_brand", 16), ("plate_brand", 20) })
        {
            int cap = Lean(h, 0) + 5, w = cap * 2 + 8, lean = Lean(h, 0); var c = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++)
            {
                int a = Lean(h, y), b = w - lean + a;
                for (int x = a; x < b; x++) c.Set(x, y, x < a + 3 || x >= b - 1 || y >= h - 2 || y == 0 ? White : new Rgba(26, 30, 34, 225));
            }
            Add(name, c, cap, 0, cap, 0);
        }
        var edge = new PixelCanvas(11, 22); for (int y = 0; y < 22; y++) for (int x = 0; x < 4; x++) edge.Set(Lean(22, y) + x, y, x == 3 ? Ink : White); Add("edge_brand", edge);
        foreach (int size in new[] { 15, 48 }) Add("brand_funky_" + size, Icons.Draw("icon_funky", size, Magenta)); Add("icon_funky_saturday_32", Icons.DrawSaturday(32));

        // The flask Funky earns back: a gold outline waits, then gold rises inside it.
        Rgba glow = Rgba.Hex("FFD977");
        Add("flask_earn", Art(Flask, new() { ['k'] = Rgba.Hex("B9822A"), ['g'] = Off, ['w'] = Off, ['1'] = Ink, ['2'] = Ink }));
        Add("flask_gold", Art(Flask, new() { ['k'] = Gold, ['g'] = Gold, ['w'] = Cream, ['1'] = glow, ['2'] = Gold }));
        Add("flask_flash", Art(Flask, new() { ['k'] = Cream, ['g'] = Cream, ['w'] = Cream, ['1'] = White, ['2'] = White }));
        var burst = new PixelCanvas(34, 34); for (int i = 0; i < 12; i++) { double a = i * Math.PI / 6, near = i % 2 == 0 ? 10 : 11, far = i % 2 == 0 ? 16 : 13.5; Pt P(double r) => new(17 + Math.Cos(a) * r, 17 + Math.Sin(a) * r); burst.Line(P(near), P(far), i % 2 == 0 ? Gold : Cream); } Add("flask_burst", burst);
    }

    /// <summary>One charge of the off-hand: spent, ready, and the rows that rise while the next one is on its way.</summary>
    static void AddHand()
    {
        Add("hand_off", Slant(11, 12, (_, _) => Ink, OffEdge, 1));
        Add("hand_on", Slant(11, 12, (_, y) => y < 5 ? White : new Rgba(206, 206, 206), Ink, 1));
        var fill = Slant(11, 12, (_, _) => White, Rgba.Clear, 1); Add("hand_fill", fill);
    }

    static void AddTrack()
    {
        var t = new PixelCanvas(12, 8); t.Rect(0, 1, 12, 6, OffEdge); t.Rect(1, 0, 10, 8, OffEdge); t.Rect(1, 1, 10, 6, Ink); Add("track", t, 4, 0, 4, 0);
        var f = new PixelCanvas(6, 4); f.Rect(0, 0, 6, 4, White); f.Rect(0, 3, 6, 1, new Rgba(190, 190, 190)); Add("track_fill", f, 1, 0, 1, 0);
        Add("knob", Slant(12, 16, (_, y) => y < 8 ? Cream : Rgba.Hex("D8C5A0"), Ink, 1));
        foreach (bool on in new[] { false, true })
        {
            var c = Slant(36, 16, (x, y) => on ? Magenta : Ink, on ? Gold : OffEdge, 1); c.Blit(Slant(16, 12, (_, _) => on ? Cream : Steel, Ink, 1), on ? 18 : 3, 2); Add(on ? "toggle_on" : "toggle_off", c);
        }
    }

    static void AddPads()
    {
        void Pad(string name, Rgba body, string rows, Rgba ink)
        {
            var c = new PixelCanvas(16, 16); c.Ellipse(new(8, 8), 7, 7, (u, v) => v > .55 ? Rgba.Lerp(body, Ink, .35) : body); c.Outline(Ink);
            var a = Art(rows, new() { ['#'] = ink }); c.Blit(a, 8 - a.Width / 2, 8 - a.Height / 2); Add(name, c);
        }
        string A = ".####.\n##..##\n##..##\n######\n##..##\n##..##", B = "#####.\n##..##\n#####.\n##..##\n##..##\n#####.", X = "##..##\n.####.\n..##..\n..##..\n.####.\n##..##", Y = "##..##\n##..##\n.####.\n..##..\n..##..\n..##..";
        Pad("pad_a", Rgba.Hex("6CC24A"), A, Ink); Pad("pad_b", Rgba.Hex("E2622B"), B, Ink); Pad("pad_x", Rgba.Hex("3FA9F5"), X, Ink); Pad("pad_y", Gold, Y, Ink);
        Rgba grey = Rgba.Hex("2C3540");
        Pad("ps_cross", grey, "#......#\n##....##\n.##..##.\n..####..\n..####..\n.##..##.\n##....##\n#......#", Rgba.Hex("8FB8FF"));
        Pad("ps_circle", grey, "..####..\n.##..##.\n##....##\n#......#\n#......#\n##....##\n.##..##.\n..####..", Rgba.Hex("FF8A8A"));
        Pad("ps_square", grey, "########\n########\n##....##\n##....##\n##....##\n##....##\n########\n########", Rgba.Hex("FF9AC8"));
        Pad("ps_triangle", grey, "...##...\n...##...\n..####..\n..#..#..\n.##..##.\n.#....#.\n########\n########", Rgba.Hex("7FE0B8"));
        var start = new PixelCanvas(16, 16); start.Rect(1, 4, 14, 8, Cream); start.Outline(Ink); for (int i = 0; i < 3; i++) start.Rect(5, 5 + i * 2 + (i > 0 ? 0 : 0), 6, 1, Ink); Add("pad_start", start);
        var d = new PixelCanvas(16, 16); d.Rect(6, 1, 4, 14, Cream); d.Rect(1, 6, 14, 4, Cream); d.Rect(7, 7, 2, 2, Steel); d.Outline(Ink); Add("pad_dpad", d);
        AddShoulder("pad_lb", "##..#####.\n##..##..##\n##..#####.\n##..##..##\n##..##..##\n##########"); AddShoulder("ps_l1", "##.....##.\n##....###.\n##.....##.\n##.....##.\n##.....##.\n#####.####");
        AddShoulder("pad_rb", "####..####.\n##.##.##.##\n##.##.####.\n####..##.##\n##.##.##.##\n##.##.####."); AddShoulder("ps_r1", "####...##.\n##.##.###.\n##.##..##.\n####...##.\n##.##..##.\n##.##.####");
        AddTrigger("pad_lt", "##..######\n##..######\n##....##..\n##....##..\n##....##..\n#####.##.."); AddTrigger("ps_l2", "##...####.\n##..##..##\n##.....##.\n##....##..\n##...##...\n####.#####");
        AddTrigger("pad_rt", "#####.####\n##..##.##.\n##..##.##.\n#####..##.\n##.##..##.\n##..##.##."); AddTrigger("ps_r2", "####..###.\n##.##.#.##\n##.##...##\n####...##.\n##.##.##..\n##.##.####");
        var st = new PixelCanvas(16, 16); st.Ellipse(new(8, 8), 7, 7, Rgba.Hex("2C3540")); st.Ellipse(new(8, 8), 4.6, 4.6, (_, v) => v < -.2 ? Cream : Rgba.Hex("D8C5A0")); st.Outline(Ink); foreach (var (x, y) in new[] { (8, 1), (1, 8), (14, 8), (8, 14) }) st.Set(x, y, Cream); st.Rect(6, 5, 2, 6, Ink); st.Rect(8, 10, 3, 1, Ink); st.Rect(8, 9, 3, 1, Ink); Add("pad_stick", st);
        var m = new PixelCanvas(16, 16); m.Ellipse(new(8, 8), 5, 7, Cream); m.Shade(0, 0, 7, 7, (x, y) => m.Get(x, y).A > 0 ? Magenta : Rgba.Clear); m.Rect(8, 1, 1, 7, Ink); m.Rect(3, 7, 10, 1, Ink); m.Outline(Ink); Add("mouse_left", m);
        var right = new PixelCanvas(16, 16); right.Ellipse(new(8, 8), 5, 7, Cream); right.Shade(8, 0, 15, 7, (x, y) => right.Get(x, y).A > 0 ? Magenta : Rgba.Clear); right.Rect(7, 1, 1, 7, Ink); right.Rect(3, 7, 10, 1, Ink); right.Outline(Ink); Add("mouse_right", right);
    }

    static void AddShoulder(string name, string rows)
    {
        var c = new PixelCanvas(22, 16); c.Poly([new(4, 2), new(18, 2), new(21, 6), new(21, 14), new(1, 14), new(1, 6)], (_, y) => y > 11 ? Rgba.Hex("1D242C") : Rgba.Hex("2C3540")); c.Outline(Ink);
        c.Blit(Art(rows, new() { ['#'] = Cream }), 6, 5); Add(name, c);
    }

    /// <summary>A trigger seen from the front: taller and rounder than a shoulder button.</summary>
    static void AddTrigger(string name, string rows)
    {
        var c = new PixelCanvas(22, 16); c.Poly([new(7, 1), new(15, 1), new(19, 4), new(20, 9), new(18, 15), new(4, 15), new(2, 9), new(3, 4)], (_, y) => y < 3 ? Rgba.Hex("46525F") : y > 12 ? Rgba.Hex("1D242C") : Rgba.Hex("2C3540")); c.Outline(Ink);
        c.Blit(Art(rows, new() { ['#'] = Cream }), 6, 5); Add(name, c);
    }

    // One colour per combo slot, walking from the tabs' magenta to the Closer tab's gold and skipping danger red.
    static readonly (string word, int height, string color)[] Callouts = [("OPENER", 11, "C8407F"), ("GROOVE", 14, "F0227A"), ("CHORUS", 16, "FF6FA8"), ("SOLO", 20, "F5923A"), ("CLOSER", 23, "F2B134")];

    static void AddCallouts()
    {
        for (int n = 0; n < Callouts.Length; n++) AddCallout("call_" + Callouts[n].word.ToLowerInvariant(), Callouts[n].word, n, Callouts[n].height, Callouts[n].color);
        AddCallout("call_refrain", "REFRAIN!", 1, 14, "4FE8E0");
    }

    /// <param name="n">How loud: strokes, stars and a burst join in from step to step.</param>
    static void AddCallout(string name, string word, int n, int h, string hex)
    {
        Rgba col = Rgba.Hex(hex), dark = Rgba.Lerp(col, Plum, .45), light = Rgba.Lerp(col, Cream, .6);
        var mask = Fonts.Word(word, h); int mw = mask.GetLength(0), lean = h / 4, padX = 6 + n * 4, padY = 3 + n * 3 / 2, W = mw + lean + padX * 2, H = h + padY * 2 + 3;
        var c = new PixelCanvas(W, H); Pt mid = new(W / 2.0, H / 2.0);
        if (n == 4) // the finisher bursts
        {
            var burst = new List<Pt>(); for (int i = 0; i < 44; i++) { double a = i * Math.PI / 22, r = i % 2 == 0 ? (i % 4 == 0 ? 1 : .9) : .74; burst.Add(new(mid.X + Math.Cos(a) * (W / 2.0 - 2) * r, mid.Y + Math.Sin(a) * (H / 2.0 - 2) * r)); }
            c.Poly(burst, (x, y) => (x + y) % 2 == 0 ? Magenta : Rgba.Hex("C51A66")); c.Outline(Ink);
        }
        if (n is >= 1 and <= 3) for (int i = 0; i < n; i++) // brush strokes under the word, one more each step
        {
            double y = padY + h + 1 - i * h * .42, left = 2 + i * 3, right = W - 3 - i * 6; Rgba s = i % 2 == 0 ? dark : Plum;
            c.Poly([new(left, y + 1), new(right, y - 4), new(right - 9, y), new(left + 5, y + 3)], s);
        }
        bool M(int x, int y) => x >= 0 && y >= 0 && x < mw && y < h && mask[x, y];
        var word1 = new PixelCanvas(W, H);
        for (int y = 0; y < h; y++) for (int x = 0; x < mw; x++) if (M(x, y))
        {
            int px = padX + x + lean - y * lean / h, py = padY + y; Rgba k = !M(x, y - 1) ? light : y > h * .55 && y % 3 == 0 ? dark : col; word1.Set(px, py, k);
        }
        int drop = n < 2 ? 1 : 2; var ink = word1.Silhouette(n == 4 ? Rgba.Hex("7A1048") : Plum); for (int d = drop; d > 0; d--) { var shade = new PixelCanvas(W, H); shade.Blit(ink, d, d); shade.Outline(Ink, true); c.Blit(shade, 0, 0); }
        word1.Outline(Ink, true); c.Blit(word1, 0, 0);
        for (int i = 0; i < n - 1; i++) Star(c, i % 2 == 0 ? W - 6 - i * 3 : 6 + i * 2, i % 2 == 0 ? 6 + i * 2 : H - 9, n - 1, i % 2 == 0 ? Cream : Gold);
        Add(name, c);
    }

    /// <summary>The Remix Meter, Funky's balance, the running combo, the Move Tech ring and the dice.</summary>
    static void AddRemix()
    {
        AddSlant("remix_frame", 12, (_, _) => Ink, Gold, 1);
        AddSlant("remix_fill", 8, (x, y) => (x + y) % 8 < 2 ? new Rgba(228, 228, 228) : y < 2 ? White : y < 6 ? new Rgba(240, 240, 240) : new Rgba(180, 180, 180), White, 0);
        AddSlant("remix_glow", 18, (_, _) => White.WithAlpha(150), White.WithAlpha(80), 2);
        foreach (bool on in new[] { false, true }) Add(on ? "balance_on" : "balance_off", Slant(9, 8, (_, y) => on ? y < 4 ? White : new Rgba(200, 200, 200) : Off, on ? Ink : OffEdge, 1));

        Rgba aqua = Rgba.Hex("4FE8E0"), violet = Rgba.Hex("A45CFF");
        // A speaker with two waves, and a metronome: what Volume and Tempo look like everywhere.
        Add("flow_volume", Art("....kk.....\n...kgk..k..\nkkkggk.kgk.\nkggggkk.kgk\nkggggkgk.gk\nkggggkgk.gk\nkggggkgk.gk\nkggggkk.kgk\nkkkggk.kgk.\n...kgk..k..\n....kk.....", Key));
        Add("flow_tempo", Art("...kkkkk.kk\n..kaaaakkwk\n..kakkakwk.\n..kakakwkk.\n.kaakkwkak.\n.kaakwkaak.\n.kaakkkaak.\nkaaakwkaaak\nkaaaaaaaaak\nkddddddddk.\nkkkkkkkkkkk", new(Key) { ['a'] = aqua, ['d'] = BrightTeal }));
        // Discord: two notes that do not fit, with a jagged line torn through them.
        var clash = new PixelCanvas(18, 18); clash.Ellipse(new(9, 9), 8, 8, (u, v) => u * u + v * v > .74 ? violet : Rgba.Hex("2A1040")); clash.Poly([new(10, 1), new(5, 9), new(8.5, 9), new(6, 17), new(13, 7), new(9.5, 7), new(12.5, 1)], (_, y) => y < 8 ? Cream : Gold); clash.Outline(Ink); Add("discord", clash);

        // The sign to run: a heavy arrow pointing left, striped like a warning tape.
        var run = new PixelCanvas(96, 64);
        run.Poly([new(6, 32), new(40, 5), new(40, 19), new(90, 19), new(84, 32), new(90, 45), new(40, 45), new(40, 59)], (x, y) => x > 44 && (x + (y < 32 ? y : 64 - y)) % 16 < 5 ? Rgba.Hex("E08A14") : y < 32 ? Gold : Rgba.Hex("F0A828"));
        run.Outline(Cream); run.Outline(Ink, true); Add("run_arrow", run);

        // The Move Tech ring in thirteen steps, so every step is whole pixels. Tinted in the color of its owner.
        for (int i = 0; i <= 12; i++)
        {
            var ring = new PixelCanvas(15, 15);
            ring.Shade(0, 0, 14, 14, (x, y) =>
            {
                double dx = x + .5 - 7.5, dy = y + .5 - 7.5, d = Math.Sqrt(dx * dx + dy * dy), turn = Math.Atan2(dx, -dy) / (2 * Math.PI); if (turn < 0) turn += 1;
                return d > 7.5 || d < 2.4 ? Rgba.Clear : d > 6.4 || d < 3.5 ? Ink : turn * 12 < i ? White : new Rgba(70, 70, 70);
            });
            Add("tech_ring_" + i, ring);
        }
        var pop = new PixelCanvas(25, 25); for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4; Pt P(double r) => new(12.5 + Math.Cos(a) * r, 12.5 + Math.Sin(a) * r); pop.Line(P(9), P(i % 2 == 0 ? 12 : 10.5), White); } Add("tech_ring_pop", pop);

        // The dice: at rest, and two frames of it tumbling.
        Pt[][] pips = [[new(-3.6, -3.6), new(3.6, -3.6), new(0, 0), new(-3.6, 3.6), new(3.6, 3.6)], [new(-3.4, -3.4), new(0, 0), new(3.4, 3.4)], [new(-3.4, -3.4), new(3.4, -3.4), new(-3.4, 3.4), new(3.4, 3.4)]];
        for (int i = 0; i < 3; i++)
        {
            var die = new PixelCanvas(20, 20); double turn = i == 0 ? -12 : i == 1 ? 22 : 45, r = 7; Pt mid = new(10, 10); Pt At(double x, double y) => mid + new Pt(x, y).Rotate(turn);
            die.Poly([At(-r + 1.5, -r), At(r - 1.5, -r), At(r, -r + 1.5), At(r, r - 1.5), At(r - 1.5, r), At(-r + 1.5, r), At(-r, r - 1.5), At(-r, -r + 1.5)], (x, y) => x + y > 25 ? Rgba.Hex("D8C5A0") : Cream);
            foreach (Pt q in pips[i]) { Pt a = At(q.X, q.Y); die.Rect((int)Math.Round(a.X - 1), (int)Math.Round(a.Y - 1), 2, 2, Magenta); }
            die.Outline(Ink); if (i == 0) Star(die, 17, 3, 2, Gold); else { die.Set(1, 4 + i * 5, Gold); die.Set(2, 3 + i * 5, Gold); die.Set(18, 14 - i * 4, Gold); }
            Add("dice_" + i, die);
        }

        // A stroke of light across the whole screen: stretched sideways, so only its height is drawn.
        var streak = new PixelCanvas(8, 48); streak.Shade(0, 0, 7, 47, (x, y) => { double d = Math.Abs(y + .5 - 24); return d < 3 ? White : d < 24 && PixelCanvas.Bayer(x, y) < Math.Pow(1 - d / 24, 1.6) ? White.WithAlpha(190) : Rgba.Clear; }); Add("remix_streak", streak);
    }

    static void Star(PixelCanvas c, int x, int y, int r, Rgba k) { for (int i = -r; i <= r; i++) { c.Set(x + i, y, k); c.Set(x, y + i, k); } if (r > 1) { c.Rect(x - 1, y - 1, 3, 3, k); } }

    /// <summary>Chains across the boss bar in two halves that meet in the middle, so they can snap apart.</summary>
    static void AddBarLock()
    {
        const int W = 234, H = 16; var plate = Slant(W, H, (x, y) => (x + y) / 5 % 2 == 0 ? Iron.WithAlpha(70) : Ink.WithAlpha(40), Steel, 2); var chain = new PixelCanvas(W, H);
        for (int x = 4; x < W - 6; x += 11)
        {
            chain.Rect(x, 5, 9, 1, Rgba.Hex("B9C0CE")); chain.Rect(x, 10, 9, 1, Steel); chain.Rect(x - 1, 6, 1, 4, Rgba.Hex("B9C0CE")); chain.Rect(x + 9, 6, 1, 4, Steel); chain.Rect(x + 7, 7, 6, 2, Rgba.Hex("DDE2EA"));
        }
        chain.Outline(Ink); plate.Blit(chain, 0, 0);
        foreach (bool left in new[] { true, false }) { var half = new PixelCanvas(W / 2, H); for (int y = 0; y < H; y++) for (int x = 0; x < W / 2; x++) half.Set(x, y, plate.Get(left ? x : x + W / 2, y)); Add(left ? "chain_left" : "chain_right", half); }
        AddSlant("tab_steel", 16, (_, y) => y < 8 ? Rgba.Hex("B9C0CE") : Rgba.Hex("8E96A8"), Ink, 1);
        var big = Art("....kkkkkk....\n...kssssssk...\n..kskkkkkksk..\n..ksk....ksk..\n..ksk....ksk..\n.kkkkkkkkkkkk.\nkwwwwwwwwwwwwk\nksssskksssssk.\nksssskkkkssssk\nksssskksssssk.\nksssssssssssk.\nkiiiiiiiiiiiik\n.kkkkkkkkkkkk.", Key); Add("lock_steel", big);
    }

    const string Flask = "...kkkkk....\n...kgggk....\n...kkkkk....\n....kwk.....\n...kkwkk....\n..kk1w1kk...\n.kk1111wkk..\n.k111111wk..\nkk1111111kk.\nk111111111k.\nk222222222k.\nk222222222k.\nkk2222222kk.\n.kk22222kk..\n..kkkkkkk...";

    static void AddSmall()
    {
        Add("flask_full", Art(Flask, new(Key) { ['1'] = Orange, ['2'] = Gold })); Add("flask_empty", Art(Flask, new() { ['k'] = OffEdge, ['g'] = Off, ['w'] = Off, ['1'] = Ink, ['2'] = Ink }));
        // A flask in someone else's hands: only its outline in purple, and a rat's two teeth took a corner of it.
        var stolen = Art(Flask, new() { ['k'] = Rgba.Hex("CF85FF"), ['g'] = Rgba.Hex("A020F0"), ['w'] = Rgba.Hex("4E1380"), ['1'] = Ink, ['2'] = Rgba.Hex("2A1040") }); foreach (var (x, y) in new[] { (11, 8), (10, 8), (9, 8), (11, 9), (10, 9), (9, 9), (8, 9), (11, 10), (10, 10), (9, 10), (11, 11), (10, 11), (9, 11), (8, 11), (11, 12), (10, 12) }) stolen.Erase(x, y); foreach (var (x, y) in new[] { (8, 8), (9, 7), (10, 7), (7, 9), (8, 10), (7, 11), (8, 12), (9, 12) }) stolen.Set(x, y, Rgba.Hex("00FF7A")); Add("flask_stolen", stolen);
        Add("dot_on", Dot(true)); Add("dot_off", Dot(false));
        foreach (bool on in new[] { false, true })
        {
            var c = new PixelCanvas(12, 12); c.Poly([new(6, 1), new(11, 6), new(6, 11), new(1, 6)], on ? White : Ink); c.Outline(on ? Ink : OffEdge); Add(on ? "act_on" : "act_off", c);
        }
        string down = "kkkkkkkkkkkk\nkmmmmmmmmmmk\n.kmmmmmmmmk.\n..kmmmmmmk..\n...kmmmmk...\n....kmmk....\n.....kk.....";
        Add("arrow_down", Art(down, Key));
        string right = "kk.....\nkgk....\nkggk...\nkgggk..\nkggggk.\nkgggggk\nkggggk.\nkgggk..\nkggk...\nkgk....\nkk.....";
        var r = Art(right, Key); Add("arrow_right", r); var l = new PixelCanvas(r.Width, r.Height); l.Blit(r, 0, 0, true); Add("arrow_left", l);
        Add("lock", Art("....kkkkkk....\n...kssssssk...\n..kskkkkkksk..\n..ksk....ksk..\n..ksk....ksk..\n.kkkkkkkkkkkk.\nkggggggggggggk\nkgggggkkgggggk\nkggggkkkkggggk\nkgggggkkgggggk\nkgggggkkgggggk\nkooooooooooook\n.kkkkkkkkkkkk.", Key));
        Add("check", Art(".........kk\n........kgk\n.......kggk\nkk....kggk.\nkgk..kggk..\nkggkkggk...\n.kggggk....\n..kggk.....\n...kk......", Key));
        var dodge = new PixelCanvas(16, 16); for (int i = 0; i < 3; i++) dodge.Poly([new(1 + i * 4.5, 2), new(4 + i * 4.5, 2), new(8 + i * 4.5, 8), new(4 + i * 4.5, 14), new(1 + i * 4.5, 14), new(5 + i * 4.5, 8)], new[] { DeepTeal, BrightTeal, Cream }[i]); dodge.Outline(Ink); Add("tech_dodge", dodge);
        var guard = new PixelCanvas(16, 16); guard.Poly([new(2, 2), new(14, 2), new(14, 8), new(8, 15), new(2, 8)], (x, y) => x < 8 ? Steel : Rgba.Hex("4C5063")); guard.Poly([new(8, 4), new(11, 7), new(8, 11), new(5, 7)], Ember); guard.Outline(Ink); Add("tech_guard", guard);
        var shift = new PixelCanvas(16, 16); for (int i = 0; i < 3; i++) shift.Poly([new(3 + i * 4, 3 + (2 - i) * 1.5), new(5 + i * 4, 3 + (2 - i) * 1.5), new(5 + i * 4, 13 - (2 - i) * 1.5), new(3 + i * 4, 13 - (2 - i) * 1.5)], new[] { Rgba.Hex("5B2BC4"), Rgba.Hex("FF3DA5"), Rgba.Hex("35E6FF") }[i]); shift.Outline(Ink); Add("tech_shift", shift);
        // A plated shoulder, leaning in, with speed lines.
        var rush = new PixelCanvas(16, 16); rush.Poly([new(6, 4), new(11, 3), new(15, 8), new(11, 13), new(6, 12)], Rgba.Hex("B4602D")); rush.Poly([new(8, 5), new(11, 4), new(13, 8), new(9, 7)], Rgba.Hex("E4DCC4")); foreach (int y in new[] { 5, 8, 11 }) rush.Rect(y == 8 ? 0 : 2, y, 4, 1, Rgba.Hex("C98A4B")); rush.Outline(Ink); Add("tech_rush", rush);
        // A speaker cone with an arrow that comes down on it.
        var leap = new PixelCanvas(16, 16); leap.Poly([new(6, 1), new(10, 1), new(10, 5), new(13, 5), new(8, 10), new(3, 5), new(6, 5)], Rgba.Hex("F2B63C")); leap.Poly([new(1, 11), new(15, 11), new(13, 15), new(3, 15)], Rgba.Hex("4FE8E0")); leap.Rect(5, 12, 6, 1, Rgba.Hex("6B35C9")); leap.Outline(Ink); Add("tech_leap", leap);
        // A blade held across, and the flash where the blow stops on it.
        var parry = new PixelCanvas(16, 16); parry.Poly([new(3, 11), new(5, 13), new(14, 4), new(15, 1), new(12, 2)], (x, y) => x + y < 16 ? Cream : Rgba.Hex("C9D2E6")); parry.Poly([new(2, 9), new(7, 14), new(6, 15), new(1, 10)], Gold); parry.Rect(1, 13, 2, 2, Magenta);
        var flash = new PixelCanvas(16, 16); flash.Poly([new(5, 0), new(6.5, 3.5), new(10, 5), new(6.5, 6.5), new(5, 10), new(3.5, 6.5), new(0, 5), new(3.5, 3.5)], Rgba.Hex("B6E34A")); flash.Rect(4, 4, 2, 2, Cream); parry.Outline(Ink); flash.Outline(Ink); parry.Blit(flash, 0, 0); Add("tech_parry", parry);
        // A rat flat out: nose first, ears back, the tail and the air torn behind it.
        var scurry = new PixelCanvas(16, 16); scurry.Blit(Art(".......k..k..k..\n......kmkkmkkmk.\n......kmmkmmkmk.\nkkkk.kmmmmmmmkk.\nttttkkaaaaaakk..\nkkkkppkaaaffkkk.\n.kkkppkffffkkffk\nkppkkkffffffffpk\npkkppfffffffkkk.\nkkkkkffkkkffk...\ntttttkdk.kdk....\nkkkkkkk...k.....", new() { ['k'] = Ink, ['m'] = Rgba.Hex("FF2E7A"), ['f'] = Rgba.Hex("7E7E8F"), ['a'] = Rgba.Hex("C7C7D1"), ['d'] = Rgba.Hex("5C5C6A"), ['p'] = Rgba.Hex("D98AA0"), ['t'] = Rgba.Hex("00FF7A") }), 0, 2); Add("tech_scurry", scurry);
        // Gone with the wind: a spread wing of three long feathers, bright at the front, that comes apart behind.
        var glide = new PixelCanvas(16, 16); foreach (var (x, y, x2, y2, k) in new[] { (13.0, 5.0, 2.0, 1.5, "6B4C7F"), (13.0, 7.0, 1.0, 6.5, "A78BFF"), (12.5, 9.0, 3.0, 11.5, "6B4C7F") }) { glide.Limb(new(x, y), new(x2, y2), 2, .7, Rgba.Hex(k)); glide.Line(new(x, y), new(x2, y2), Rgba.Hex("D8D4E6")); }
        glide.Ellipse(new(12.5, 7), 2.4, 3.4, Rgba.Hex("423359")); glide.Rect(13, 6, 2, 2, White); glide.Outline(Ink); glide.Rect(1, 14, 5, 1, Rgba.Hex("FF2E7A")); glide.Rect(8, 13, 4, 1, Rgba.Hex("A78BFF")); Add("tech_glide", glide);
        // A lamp up in the corner, its light, and somebody's star in it.
        var spot = new PixelCanvas(16, 16); spot.Poly([new(5, 4), new(9, 3), new(15, 13), new(4, 13)], (x, y) => (x + y) % 5 == 0 ? Rgba.Hex("FFC2DC") : Rgba.Hex("FF9AC8")); spot.Ellipse(new(9.5, 13), 6, 2, Rgba.Hex("FFE6F2")); spot.Poly([new(1, 2), new(6, 0), new(9, 3), new(4, 6)], Rgba.Hex("4A3A58")); spot.Rect(5, 3, 3, 2, Cream); spot.Poly([new(9.5, 6), new(10.6, 9), new(13, 9.4), new(10.8, 10.6), new(9.5, 13), new(8.2, 10.6), new(6, 9.4), new(8.4, 9)], Gold); spot.Outline(Ink); Add("tech_spotlight", spot);
        var ring = new PixelCanvas(16, 16); ring.Ellipse(new(8, 8), 6, 6, (u, v) => u * u + v * v > .45 ? Cream : BrightTeal); ring.Outline(Ink); Add("tech_other", ring);
        var px = new PixelCanvas(4, 4); px.Fill(White); Add("white", px);
        // Scan-line fade used for vignettes: repeats across, clamps down.
        var shade = new PixelCanvas(8, 160); shade.Shade(0, 0, 7, 159, (x, y) => PixelCanvas.Bayer(x, y) < y / 190.0 ? Ink.WithAlpha(235) : Rgba.Clear); Add("shade_down", shade);
    }

    static PixelCanvas Dot(bool on)
    {
        var c = new PixelCanvas(10, 10); c.Ellipse(new(5, 5), 4, 4, (u, v) => u * u + v * v < .16 ? Ink : on ? Magenta : Off); c.Outline(on ? Gold : OffEdge); return c;
    }

    /// <summary>The defeat mark: one dry brush cut, upper right to lower left.</summary>
    static PixelCanvas Slash(int w, int h)
    {
        var c = new PixelCanvas(w, h); Pt a = new(w - 5, 5), b = new(5, h - 6); Pt d = b - a; double len = d.Length;
        c.Shade(0, 0, w - 1, h - 1, (x, y) =>
        {
            Pt p = new Pt(x + .5, y + .5) - a; double t = (p.X * d.X + p.Y * d.Y) / len / len, side = (p.X * d.Y - p.Y * d.X) / len;
            if (t < 0 || t > 1) return Rgba.Clear;
            double width = 6.5 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, t * .8 + .12)), .7); if (Math.Abs(side) > width) return Rgba.Clear;
            int hair = (int)Math.Floor(side + 20); if (t > .62 && (hair * 7 % 5) / 5.0 < (t - .62) * 2.4) return Rgba.Clear; // bristles run dry
            return side < -width * .45 ? Rgba.Hex("FF6FA8") : side > width * .55 ? Rgba.Hex("B0155A") : Magenta;
        });
        c.Outline(Ink); return c;
    }

    static PixelCanvas Pointer()
    {
        // A katana tip: 16 px art doubled because the system cursor ignores canvas scale.
        var c = new PixelCanvas(16, 16); c.Poly([new(0, 0), new(11, 6), new(7, 7), new(6, 11)], (x, y) => x > y ? Cream : Steel); c.Limb(new(7.5, 7.5), new(13, 13), 1.4, 1.4, (t, _) => (int)(t * 5) % 2 == 0 ? Magenta : Gold);
        c.Outline(Ink); return c.Upscale(2);
    }

    /// <summary>Menu backdrop: a 1970s sunburst sinking into teal, with print halftone toward the edges.</summary>
    static PixelCanvas Backdrop()
    {
        const int W = 960, H = 540; var c = new PixelCanvas(W, H); Pt o = new(W * .5, H * .86);
        Rgba[] ramp = [Rgba.Hex("0C191D"), Rgba.Hex("0F2326"), Rgba.Hex("12302F"), Rgba.Hex("173B3A")];
        c.Shade(0, 0, W - 1, H - 1, (x, y) =>
        {
            double dx = x - o.X, dy = y - o.Y, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) + Math.Sin(r / 70) * .06; // rays sway like a warped record
            bool ray = (int)Math.Floor(a / Math.PI * 14 + 100) % 2 == 0; double ring = 2.4 - r / 300;
            int hx = (x + (y / 6 % 2) * 3) % 6 - 3, hy = y % 6 - 3; double dot = 1 - Math.Sqrt(hx * hx + hy * hy) / 4.2;
            return ramp[Math.Clamp((int)Math.Floor(ring + (dot > .55 ? .4 : 0)), 0, 2) + (ray ? 1 : 0)];
        });
        return c;
    }

    static void Pack(string path)
    {
        const int W = 512; int x = 1, y = 1, row = 0;
        var order = All.OrderByDescending(s => s.Value.Px.Height).ThenBy(s => s.Key, StringComparer.Ordinal).ToList();
        foreach (var (_, s) in order) { if (x + s.Px.Width + 1 > W) { x = 1; y += row + 1; row = 0; } s.X = x; s.Y = y; x += s.Px.Width + 1; row = Math.Max(row, s.Px.Height); }
        var sheet = new PixelCanvas(W, y + row + 1); var map = new StringBuilder();
        foreach (var (name, s) in order.OrderBy(k => k.Key, StringComparer.Ordinal)) { for (int j = 0; j < s.Px.Height; j++) for (int i = 0; i < s.Px.Width; i++) sheet.Px[(s.Y + j) * W + s.X + i] = s.Px.Get(i, j); map.Append($"{name} {s.X} {s.Y} {s.Px.Width} {s.Px.Height} {s.L} {s.B} {s.R} {s.T}\n"); }
        sheet.SavePng(path + ".png"); File.WriteAllText(path + "_map.txt", map.ToString());
    }
}

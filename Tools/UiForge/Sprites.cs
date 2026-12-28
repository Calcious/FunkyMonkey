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

    static void Add(string name, PixelCanvas c, int l = 0, int b = 0, int r = 0, int t = 0) => All.Add(name, new Sprite { Px = c, L = l, B = b, R = r, T = t });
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
        Add("panel_teal", Panel(43, 9, InkSoft.WithAlpha(244), DeepTeal, Rgba.Clear, 2), 16, 16, 16, 16);
        Add("cell_idle", Panel(43, 9, Rgba.Hex("102628"), DeepTeal, Rgba.Clear, 2), 16, 16, 16, 16);
        Add("cell_off", Panel(43, 9, Ink, OffEdge, Rgba.Clear, 1), 16, 16, 16, 16);
        Add("cell_focus", Panel(43, 9, Rgba.Hex("3A1838"), Magenta, Gold, 3), 16, 16, 16, 16);
        Add("portrait_frame", Panel(43, 9, Midnight, Gold, Rgba.Clear, 2), 16, 16, 16, 16);

        var key = new PixelCanvas(16, 16); key.Rect(1, 0, 14, 16, Ink); key.Rect(0, 1, 16, 14, Ink); key.Rect(1, 1, 14, 14, Rgba.Hex("B9A88B")); key.Rect(2, 1, 12, 11, Cream); Add("key", key, 5, 0, 5, 0);
        AddTrack(); AddPads(); AddSmall();

        foreach (string name in Icons.All.Keys) foreach (int size in new[] { 32, 48, 96 }) Add($"{name}_{size}", Icons.Draw(name, size));
        Add("slash", Slash(88, 58)); Add("slash_big", Slash(108, 104));
        Pack(Path.Combine(dir, "ui_atlas"));
        Backdrop().SavePng(Path.Combine(dir, "bg_sunburst.png"));
        Pointer().SavePng(Path.Combine(dir, "cursor_pointer.png"));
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
        var m = new PixelCanvas(16, 16); m.Ellipse(new(8, 8), 5, 7, Cream); m.Shade(0, 0, 7, 7, (x, y) => m.Get(x, y).A > 0 ? Magenta : Rgba.Clear); m.Rect(8, 1, 1, 7, Ink); m.Rect(3, 7, 10, 1, Ink); m.Outline(Ink); Add("mouse_left", m);
    }

    static void AddSmall()
    {
        string flask = "...kkkkk....\n...kgggk....\n...kkkkk....\n....kwk.....\n...kkwkk....\n..kk1w1kk...\n.kk1111wkk..\n.k111111wk..\nkk1111111kk.\nk111111111k.\nk222222222k.\nk222222222k.\nkk2222222kk.\n.kk22222kk..\n..kkkkkkk...";
        Add("flask_full", Art(flask, new(Key) { ['1'] = Orange, ['2'] = Gold })); Add("flask_empty", Art(flask, new() { ['k'] = OffEdge, ['g'] = Off, ['w'] = Off, ['1'] = Ink, ['2'] = Ink }));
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

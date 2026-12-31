using System.Text;
using ForgeCore;
using static ForgeCore.CorePalette;

namespace UiForge;

/// <summary>The finishing screens: lacquer, gold leaf, medals and paper. Packed on its own so the menus do not carry it.</summary>
static class Finish
{
    static readonly Dictionary<string, Sprite> all = new();
    static readonly Rgba White = new(255, 255, 255), Shine = Rgba.Hex("FFF0B0"), Deep = Rgba.Hex("B9781E"), Brown = Rgba.Hex("6E3F12"), Lacquer = Rgba.Hex("151019"), LacquerUp = Rgba.Hex("221826"), Grey = new(178, 178, 178);

    static void Add(string name, PixelCanvas c, int l = 0, int b = 0, int r = 0, int t = 0) => all.Add(name, new Sprite { Px = c, L = l, B = b, R = r, T = t });
    static Rgba Metal(double light, Rgba shine, Rgba face, Rgba deep, Rgba dark) => light > .62 ? shine : light > .05 ? face : light > -.55 ? deep : dark;
    static Rgba Gilt(double light) => Metal(light, Shine, Gold, Deep, Brown);

    public static void Build(string dir)
    {
        all.Clear();
        var px = new PixelCanvas(3, 3); px.Fill(White); Add("fin_px", px);
        Frames(); Corner(); Plaque(); Stage(); Seals(); Touches(); Show(); Bits();
        Pack(Path.Combine(dir, "finish_atlas"));
    }

    // ---------------------------------------------------------------- frames

    /// <summary>How deep a pixel lies inside a box whose corners are bitten out in a round.</summary>
    static double Depth(int x, int y, int w, int h, double bite)
    {
        double cx = Math.Min(x, w - 1 - x), cy = Math.Min(y, h - 1 - y);
        return Math.Min(Math.Min(cx, cy), Math.Sqrt(cx * cx + cy * cy) - bite);
    }

    static void Frames()
    {
        const int n = 64;
        var frame = new PixelCanvas(n, n); var line = new PixelCanvas(n, n);
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
        {
            double d = Depth(x, y, n, n, 9); if (d < 0) continue;
            bool lit = x + y < n;
            frame.Set(x, y, d < 1 ? Ink : d < 2 ? lit ? Shine : Deep : d < 4 ? Gold : d < 5 ? lit ? Deep : Brown : d < 6 ? Ink : d < 9 ? Lacquer : d < 10 ? Ink : Lacquer);
            if (d is >= 6 and < 8) line.Set(x, y, d < 7 ? White : Grey);
        }
        Add("fin_frame", frame, 24, 24, 24, 24); Add("fin_frame_tint", line, 24, 24, 24, 24);

        const int m = 40;
        var face = new PixelCanvas(m, m); var bed = new PixelCanvas(m, m);
        for (int y = 0; y < m; y++) for (int x = 0; x < m; x++)
        {
            double d = Depth(x, y, m, m, 5); if (d < 0) continue; bool lit = x + y < m;
            face.Set(x, y, d < 1 ? Ink : d < 2 ? lit ? Shine : Gold : d < 3 ? Gold : d < 5 ? (x + y) % 4 < 2 ? Deep : Brown : d < 6 ? lit ? Deep : Shine : d < 7 ? Ink : Rgba.Clear);
            if (d >= 7) bed.Set(x, y, y < m / 2 ? White : new Rgba(232, 232, 232));
        }
        Add("fin_portrait", face, 14, 14, 14, 14); Add("fin_portrait_tint", bed, 14, 14, 14, 14);

        // A hanging scroll: dark silk between two gold rods.
        var scroll = new PixelCanvas(44, 40); var hem = new PixelCanvas(44, 40);
        for (int y = 3; y < 37; y++) for (int x = 6; x < 38; x++) scroll.Set(x, y, y is 3 or 36 ? Ink : y is 4 or 35 ? Deep : Lacquer);
        for (int x = 6; x < 38; x++) { hem.Set(x, 6, White); hem.Set(x, 33, Grey); }
        foreach (int left in new[] { 0, 36 })
            for (int y = 0; y < 40; y++) for (int x = 0; x < 8; x++)
            {
                bool knob = y < 5 || y >= 35; if (!knob && x is 0 or 7) continue; if (y is 0 or 39 && x is < 2 or > 5) continue;
                double light = 1 - Math.Abs(x - 2.5) / 2.6; scroll.Set(left + x, y, x is 0 or 7 || y is 0 or 39 || !knob && x is 1 or 6 ? Ink : knob ? Gilt(light) : Metal(light, Rgba.Hex("8C3A4C"), Rgba.Hex("6A2438"), Rgba.Hex("451525"), Ink));
            }
        Add("fin_scroll", scroll, 9, 8, 9, 8); Add("fin_scroll_tint", hem, 9, 8, 9, 8);

        // Waves over waves, as on a festival coat. Tinted and see-through on the lacquer.
        var wave = new PixelCanvas(16, 8);
        for (int y = 0; y < 8; y++) for (int x = 0; x < 16; x++)
            foreach (var (cx, cy) in new[] { (8, 12), (0, 8), (16, 8), (8, 4), (0, 0), (16, 0) })
            {
                double r = Math.Sqrt((x + .5 - cx) * (x + .5 - cx) + (y + .5 - cy) * (y + .5 - cy) * 3.2); if (r > 8 || y >= cy) continue;
                if (r > 7 || r is > 4 and < 5) wave.Set(x, y, White); break;
            }
        Add("fin_wave", wave);

        var ribbon = new PixelCanvas(36, 18);
        for (int y = 0; y < 18; y++) for (int x = 0; x < 36; x++)
        {
            bool tail = x < 9 || x >= 27; int notch = Math.Abs(y - 10) / 2, away = Math.Min(x, 35 - x);
            if (tail ? y < 3 || away < 4 - Math.Min(4, notch) : y >= 15) continue;
            bool edge = tail ? y is 3 or 17 : y is 0 or 14; ribbon.Set(x, y, edge ? Ink : tail ? Rgba.Hex("8E1450") : y is 1 or 13 ? Gold : y < 7 ? Rgba.Hex("FF3D8E") : Magenta);
        }
        Add("fin_ribbon", ribbon, 14, 0, 14, 0);
    }

    static void Curl(PixelCanvas c, Pt o, double size, double from, double turns, bool mirror, Rgba k, double thick)
    {
        for (double t = 0; t <= 1; t += .004)
        {
            double a = (from + (mirror ? -1 : 1) * t * turns) * 2 * Math.PI, r = size * (1 - t * .86); Pt p = o + new Pt(Math.Cos(a) * r, Math.Sin(a) * r);
            double w = thick * (1 - t * .45); for (int y = (int)(p.Y - w); y <= p.Y + w; y++) for (int x = (int)(p.X - w); x <= p.X + w; x++) if ((x + .5 - p.X) * (x + .5 - p.X) + (y + .5 - p.Y) * (y + .5 - p.Y) <= w * w) c.Set(x, y, k);
        }
    }

    /// <summary>Gilded clouds that hold a corner of the panel.</summary>
    static void Corner()
    {
        var c = new PixelCanvas(48, 48);
        foreach (var (dx, k) in new[] { (1.0, Brown), (0.0, Gold) })
        {
            Curl(c, new(13 + dx, 13 + dx), 9, .5, 1.6, false, k, 2.3);
            Curl(c, new(31 + dx, 10 + dx), 6, .55, 1.4, false, k, 1.8); Curl(c, new(10 + dx, 31 + dx), 6, .95, 1.4, true, k, 1.8);
            c.Limb(new(37 + dx, 7 + dx), new(46 + dx, 5 + dx), 1.8, .6, k); c.Limb(new(7 + dx, 37 + dx), new(5 + dx, 46 + dx), 1.8, .6, k);
        }
        c.Ellipse(new(13, 13), 2.6, 2.6, Magenta);
        for (int y = 1; y < 48; y++) for (int x = 1; x < 48; x++) if (c.Get(x, y) == Gold && c.Get(x, y - 1).A == 0) c.Set(x, y, Shine);
        c.Outline(Ink); Add("fin_corner", c);
    }

    /// <summary>Left half of the name board: a winged lacquer plate with a gold edge.</summary>
    static void Plaque()
    {
        const int W = 188, H = 46; var c = new PixelCanvas(W, H); var t = new PixelCanvas(W, H);
        double Inside(double x, double y)
        {
            double mid = Math.Abs(y - (H - 1) / 2.0), roof = x < 34 ? 5 + (34 - x) * .16 : 5 - Math.Min(5, (x - 34) * .09), wing = 3 + Math.Pow(mid / 9, 2) * 1.6;
            return Math.Min(Math.Min(x - wing, y - roof), H - 1 - y - Math.Max(0, roof - 3));
        }
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            double d = Inside(x, y); if (d < 0) continue; bool lit = y < H / 2;
            c.Set(x, y, d < 1 ? Ink : d < 2 ? lit ? Shine : Deep : d < 4 ? lit ? Gold : Deep : d < 5 ? Ink : d < 6.2 ? Brown : Lacquer);
            if (d >= 7.2 && (y < H * .52 || y % 3 != 0)) t.Set(x, y, y < H * .52 ? White : new Rgba(214, 214, 214));
        }
        // A family crest on each wing: three bananas around a middle, as the shield of his house.
        c.Ellipse(new(26, 23), 13, 13, (u, v) => u * u + v * v > .82 ? Gilt(-u - v) : Ink); t.Shade(12, 9, 40, 37, (x, y) => Rgba.Clear);
        for (int y = 9; y < 38; y++) for (int x = 12; x < 41; x++) if ((x - 26) * (x - 26) + (y - 23) * (y - 23) <= 176) t.Erase(x, y);
        for (int i = 0; i < 3; i++) for (double s = -1; s <= 1; s += .05) { double a = (i / 3.0 + s * .13) * 2 * Math.PI - Math.PI / 2, r = 8.6 - s * s * 2.6; c.Ellipse(new(26.5 + Math.Cos(a) * r, 23.5 + Math.Sin(a) * r), 2.2 * (1 - s * s * .6), 2.2 * (1 - s * s * .6), i == 0 || s < 0 ? Gold : Deep); }
        c.Ellipse(new(26.5, 23.5), 2, 2, Magenta);
        Add("fin_plaque", c); Add("fin_plaque_tint", t);

        var tassel = new PixelCanvas(9, 26); for (int y = 0; y < 26; y++) for (int x = 0; x < 9; x++) { bool cord = y < 8 && x == 4, knot = y is >= 7 and < 12 && x is >= 2 and <= 6; if (cord || knot) tassel.Set(x, y, knot && y % 2 == 0 ? Grey : White); else if (y >= 12 && y < 25 - (x * 5 % 3) && x is >= 1 and <= 7) tassel.Set(x, y, x % 2 == 0 ? White : Grey); }
        tassel.Outline(Ink); Add("fin_tassel", tassel);
        // Half a dance fan that opens beside the board.
        var fan = new PixelCanvas(40, 44); Pt hub = new(38, 32);
        fan.Shade(0, 0, 39, 43, (x, y) => { double dx = x + .5 - hub.X, dy = y + .5 - hub.Y, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(-dy, -dx) / Math.PI * 180; if (r > 36 || a is < -28 or > 88) return Rgba.Clear; int rib = (int)Math.Floor((a + 28) / 11.6); bool gap = ((a + 28) / 11.6 % 1) < .1; return r < 13 ? gap ? Ink : Brown : r > 33 ? Shine : gap ? Deep : r > 28 ? Gold : rib % 2 == 0 ? Magenta : Cream; });
        fan.Outline(Ink); Add("fin_fan", fan);
    }

    static void Stage()
    {
        const int W = 94, H = 38; var c = new PixelCanvas(W, H); var t = new PixelCanvas(W, H);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            int inset = y < 9 ? 8 - y : 0; if (x < inset || y >= 33 && (x < 8 || (x / 6) % 5 is not (1 or 2))) continue;
            c.Set(x, y, x < inset + 1 || y == 0 ? Ink : y < 2 ? Shine : y < 9 ? (x + y) % 12 == 0 ? Rgba.Hex("3A2230") : y % 3 == 2 ? Rgba.Hex("2A1A2A") : LacquerUp : y == 9 ? Shine : y < 12 ? Gold : y == 12 ? Brown : y is 28 ? Deep : y is 29 ? Brown : y > 29 ? Ink : Lacquer);
            if (y is >= 14 and < 27) { int wide = (x + 4) % 15, up = y - 14; if (wide is > 1 and < 13 && up is > 1 and < 11) t.Set(x, y, wide is 2 or 12 || up is 2 or 10 ? Grey : (wide - 7) * (wide - 7) + (up - 6) * (up - 6) < 9 ? White : new Rgba(70, 70, 70)); }
        }
        Add("fin_stage", c); Add("fin_stage_tint", t);
    }

    // ---------------------------------------------------------------- medals

    static PixelCanvas Seal(int size, Func<double, double> edge, Func<double, Rgba> metal, Rgba bed, Rgba ring, double ringAt)
    {
        var c = new PixelCanvas(size, size); double o = size / 2.0;
        c.Shade(0, 0, size - 1, size - 1, (x, y) =>
        {
            double dx = x + .5 - o, dy = y + .5 - o, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx), rim = edge(a), light = -(dx + dy) / (r + .01) * .72;
            if (r > rim) return Rgba.Clear;
            if (r > rim - 1.2) return Ink;
            if (r > 41) return metal(light + (r > rim - 3 ? .35 : 0));
            if (r > 40) return Ink;
            if (r > 37.6) return metal(-light);
            if (r > 36.6) return Ink;
            if (Math.Abs(r - ringAt) < .9) return ring;
            return PixelCanvas.Bayer(x, y) < (-dy / 90 + .1) ? Rgba.Lerp(bed, White, .1) : bed;
        });
        return c;
    }

    static void Seals()
    {
        Rgba Iron(double l) => Metal(l, Rgba.Hex("C3C9D6"), Rgba.Hex("8A91A3"), Rgba.Hex("5B6173"), Rgba.Hex("363A48"));
        Rgba Bronze(double l) => Metal(l, Rgba.Hex("FFC58A"), Rgba.Hex("D6824A"), Rgba.Hex("9A5128"), Rgba.Hex("5A2B16"));
        Add("fin_seal_c", Seal(94, _ => 45, Iron, Rgba.Hex("171B24"), Rgba.Hex("2C3240"), 33));
        Add("fin_seal_b", Seal(96, a => 45.5 + 1.6 * Math.Cos(a * 24), Bronze, Rgba.Hex("0E2326"), Rgba.Hex("1F5A57"), 33));
        Add("fin_seal_a", Seal(102, a => 47 + 3 * Math.Abs(Math.Cos(a * 8)), Gilt, Rgba.Hex("2A0C22"), Rgba.Hex("8E1450"), 33));
        Add("fin_seal_s", Seal(102, a => 47 + 3 * Math.Abs(Math.Cos(a * 8)), l => Gilt(l + .3), Rgba.Hex("3A0A2A"), Gold, 33));
        for (int f = 0; f < 2; f++) // gold rays behind the best medal; two positions make them turn
        {
            var sun = new PixelCanvas(140, 140); int phase = f;
            sun.Shade(0, 0, 139, 139, (x, y) =>
            {
                double dx = x + .5 - 70, dy = y + .5 - 70, r = Math.Sqrt(dx * dx + dy * dy), a = (Math.Atan2(dy, dx) / (2 * Math.PI) + 1) * 20 + phase * .5, w = Math.Abs(a % 1 - .5) * 2; bool tall = (int)a % 2 == 0; double far = tall ? 69 : 59;
                double tip = (far - r) / (far - 40); if (r < 40 || tip < 0 || w > tip * .92) return Rgba.Clear; return w > tip * .92 - .16 ? Brown : a % 1 < .5 ? tall ? Shine : Gold : tall ? Gold : Deep;
            });
            Add("fin_sun" + f, sun);
        }
        var laurel = new PixelCanvas(48, 100); Pt At(double t, double r) { double a = (100 + t * 112) * Math.PI / 180; return new(67 + Math.Cos(a) * r, 46 + Math.Sin(a) * r); } // hugs the left side of a medal
        for (double t = 0; t < .97; t += .004) { Pt p = At(t, 53); laurel.Rect((int)p.X, (int)p.Y, 2, 2, Deep); }
        for (int i = 0; i < 10; i++) { double t = .03 + i * .1; Pt p = At(t, 53); laurel.Limb(p, At(t + .13, 62.5), 3, .7, Gold); laurel.Limb(p, At(t + .14, 50), 2.6, .7, Deep); laurel.Line(p, At(t + .11, 61), Shine); }
        laurel.Outline(Ink); Add("fin_laurel", laurel);
        var crown = new PixelCanvas(46, 28); crown.Poly([new(4, 24), new(2, 7), new(12, 15), new(23, 2), new(34, 15), new(44, 7), new(42, 24)], (x, y) => y > 19 ? x % 8 < 2 ? Magenta : Deep : x + y < 32 ? Shine : Gold); crown.Rect(4, 18, 38, 1, Brown);
        foreach (var (x, y) in new[] { (3.0, 6.0), (23.0, 3.0), (43.0, 6.0) }) crown.Ellipse(new(x, y), 2.4, 2.4, Magenta); crown.Outline(Ink); Add("fin_crown", crown);
    }

    static void Touches()
    {
        // The shield of his house, large: three bananas around a middle.
        var crest = new PixelCanvas(60, 60);
        for (int i = 0; i < 3; i++) for (double s = -1; s <= 1; s += .02) { double a = (i / 3.0 + s * .13) * 2 * Math.PI - Math.PI / 2, r = 20 - s * s * 6; crest.Ellipse(new(30 + Math.Cos(a) * r, 30 + Math.Sin(a) * r), 5.4 * (1 - s * s * .7), 5.4 * (1 - s * s * .7), Math.Abs(s) > .9 ? Brown : i == 0 || s < 0 ? Gold : Deep); }
        crest.Ellipse(new(30, 30), 4.4, 4.4, (u, v) => u * u + v * v > .5 ? Deep : Magenta); crest.Outline(Ink); Add("fin_crest", crest);
        // "1st", cut into a seal.
        var c = new PixelCanvas(34, 34); c.Ellipse(new(17, 17), 16, 16, (u, v) => u * u + v * v > .8 ? Gold : u * u + v * v > .7 ? Ink : Magenta);
        string[] rows = ["..##...........#..", ".###...####...###.", "####..#........#..", "..##..#........#..", "..##...###.....#..", "..##......#....#..", "..##......#....#..", "######.####.....##"];
        for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (rows[y][x] == '#') { c.Set(8 + x, 13 + y, Cream); c.Set(8 + x, 14 + y, c.Get(8 + x, 14 + y) == Cream ? Cream : Rgba.Hex("7A1048")); }
        c.Outline(Ink); Add("fin_first", c);
        for (int i = 0; i < 3; i++) { int r = new[] { 5, 3, 1 }[i]; var s = new PixelCanvas(11, 11); for (int k = -r; k <= r; k++) { s.Set(5 + k, 5, Shine); s.Set(5, 5 + k, Shine); } if (r > 1) s.Rect(4, 4, 3, 3, White); Add("fin_spark" + i, s); }
    }

    static void Show()
    {
        var gong = new PixelCanvas(132, 132); Pt o = new(66, 66);
        gong.Ellipse(o, 65, 65, (u, v) =>
        {
            double r = Math.Sqrt(u * u + v * v) * 65, light = -(u + v) * .9; if (r > 64) return Ink; if (r > 59) return Gilt(light + .3); if (r > 57.5) return Brown; if (r < 18) return Gilt(light * 2.4 + .1); if (r < 19.5) return Brown;
            bool hammered = ((int)(r / 5) * 7 + (int)((Math.Atan2(v, u) + 4) * r / 6)) % 5 == 0; return hammered ? Deep : r is > 36 and < 38 ? Brown : Gilt(light * .8 + .05);
        });
        gong.Ellipse(new(33, 13), 3, 3, Ink); gong.Ellipse(new(99, 13), 3, 3, Ink); Add("fin_gong", gong);
        for (int f = 0; f < 3; f++)
        {
            var ball = new PixelCanvas(40, 40); int phase = f;
            ball.Ellipse(new(20, 20), 19, 19, (u, v) =>
            {
                if (u * u + v * v > .93) return Ink; int row = (int)Math.Floor((Math.Asin(Math.Clamp(v, -1, 1)) / Math.PI + .5) * 9); double w = Math.Sqrt(Math.Max(.01, 1 - v * v)), turn = (Math.Asin(Math.Clamp(u / w, -1, 1)) / Math.PI + .5) * 9 + phase / 3.0; int cell = (int)Math.Floor(turn) + 40 - (phase > 0 ? 0 : 0);
                if (turn % 1 < .14) return Rgba.Hex("2B3142"); return ((cell * 5 + row * 3 + phase) % 7) switch { 0 => White, 1 => Rgba.Hex("AEE6F2"), 2 => Rgba.Hex("FF9AC8"), 3 => Gold, _ => u + v < 0 ? Rgba.Hex("9AA6BE") : Rgba.Hex("5C667E") };
            });
            Add("fin_ball" + f, ball);
        }
        var lamp = new PixelCanvas(26, 20); lamp.Rect(10, 0, 6, 5, Steel); lamp.Poly([new(6, 4), new(20, 4), new(24, 15), new(2, 15)], (x, _) => x < 11 ? Rgba.Hex("4C5063") : Iron); lamp.Rect(3, 14, 20, 3, Shine); lamp.Outline(Ink); Add("fin_lamp", lamp);
        foreach (bool on in new[] { true, false }) { var bulb = new PixelCanvas(5, 5); bulb.Ellipse(new(2.5, 2.5), 2.4, 2.4, on ? Shine : Brown); bulb.Set(2, 2, on ? White : Deep); if (on) { bulb.Set(1, 3, Gold); bulb.Set(3, 3, Gold); bulb.Set(2, 4, Gold); } Add(on ? "fin_bulb_on" : "fin_bulb_off", bulb); }
        // The light that waits for him after a defeat.
        var lantern = new PixelCanvas(26, 42); lantern.Rect(12, 0, 2, 5, Brown); lantern.Ellipse(new(13, 21), 11, 14, (u, v) => (int)((v + 1) * 7) % 2 == 0 && Math.Abs(u) > .2 ? Rgba.Hex("E08A3A") : u * u + v * v < .35 ? Rgba.Hex("FFE9B0") : Rgba.Hex("F6B95A"));
        lantern.Rect(7, 5, 12, 3, Brown); lantern.Rect(7, 34, 12, 3, Brown); lantern.Rect(8, 37, 2, 5, Brown); lantern.Rect(16, 37, 2, 5, Brown); lantern.Outline(Ink); Add("fin_lantern", lantern);
    }

    static void Bits()
    {
        string[][] paper = [["#####", "#####", "#####"], ["..##", ".###", "###.", "##.."], ["##", "##", "##", "##", "##"], ["##..", "###.", ".###", "..##"]];
        for (int i = 0; i < 4; i++) { var c = new PixelCanvas(paper[i][0].Length, paper[i].Length); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (paper[i][y][x] == '#') c.Set(x, y, y >= c.Height - 1 ? Grey : White); Add("fin_paper" + i, c); }
        string[][] leaf = [["...##...", "..####..", ".######.", "########", ".######.", "..###...", "...#...."], [".##.", "####", "####", ".###", "..#."], ["#", "#", "#", "#", "#"], [".##.", "###.", "####", ".#.."]]; Rgba[] tones = [Gold, Shine, Deep, Gold];
        for (int i = 0; i < 4; i++) { var c = new PixelCanvas(leaf[i][0].Length, leaf[i].Length); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (leaf[i][y][x] == '#') c.Set(x, y, y == 0 ? Shine : tones[i]); Add("fin_leaf" + i, c); }
        string[][] note = [["..####", "..####", "..#..#", "..#..#", "..#..#", "###.##", "###.##"], ["..#..", "..##.", "..###", "..#.#", "..#..", "###..", "###.."]];
        for (int i = 0; i < 2; i++) { var c = new PixelCanvas(note[i][0].Length, note[i].Length); for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (note[i][y][x] == '#') c.Set(x, y, White); Add("fin_note" + i, c); }
        for (int i = 0; i < 2; i++) { var c = new PixelCanvas(6, 4); c.Ellipse(new(3, 2), 3, i == 0 ? 2 : 1.2, White); c.Set(i == 0 ? 4 : 1, 2, Grey); Add("fin_petal" + i, c); }
    }

    static void Pack(string path)
    {
        const int W = 512; int x = 1, y = 1, row = 0;
        var order = all.OrderByDescending(s => s.Value.Px.Height).ThenBy(s => s.Key, StringComparer.Ordinal).ToList();
        foreach (var (_, s) in order) { if (x + s.Px.Width + 1 > W) { x = 1; y += row + 1; row = 0; } s.X = x; s.Y = y; x += s.Px.Width + 1; row = Math.Max(row, s.Px.Height); }
        var sheet = new PixelCanvas(W, y + row + 1); var map = new StringBuilder();
        foreach (var (name, s) in order.OrderBy(k => k.Key, StringComparer.Ordinal))
        {
            for (int j = 0; j < s.Px.Height; j++) for (int i = 0; i < s.Px.Width; i++) sheet.Px[(s.Y + j) * W + s.X + i] = s.Px.Get(i, j);
            map.Append($"{name} {s.X} {s.Y} {s.Px.Width} {s.Px.Height} {s.L} {s.B} {s.R} {s.T}\n");
        }
        sheet.SavePng(path + ".png"); File.WriteAllText(path + "_map.txt", map.ToString());
    }
}

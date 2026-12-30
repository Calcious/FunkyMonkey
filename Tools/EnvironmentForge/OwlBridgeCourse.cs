using ForgeCore;
using FunkyMonkey;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Emo;
using static EnvironmentForge.PassageTunnels;
namespace EnvironmentForge;

/// <summary>
/// What the run over the owl's bridge is built of: slabs that fall one by one, loose stones, walls, a fallen arch, a censer on its chain,
/// four layers of night behind it, and the torn walls at both ends with masks for the view through them. BridgeBuilder puts it together.
/// </summary>
static class OwlBridgeCourse
{
    static int Y(double w) => Location.Y(w);
    const int Lift = 8, SlabW = 64, SlabH = 80;   // pixels of a picture above the line one stands on
    static readonly Rgba[] Far = Ramp("22244A 343766 4C5084 6E72A6 989CC6 C4C6E0"), Mid = Ramp("1E2042 2E3158 444872 60658F 868AB0 B0B4D0");

    public static void Make(string root, string prev, Func<int, double> rl, Func<int, double> rr)
    {
        var s = new Dictionary<string, PixelCanvas>
        {
            ["sky"] = Sky(), ["towers"] = Towers(), ["arches"] = Arches(), ["piers"] = Piers(),
            ["slab"] = PixelCanvas.Strip(Enumerable.Range(0, 7).Select(Slab).ToArray()), ["stone"] = Stone(), ["wall_low"] = Wall(42), ["wall_high"] = Wall(70),
            ["arch"] = Buttress(), ["censer"] = Censer(), ["link"] = Link(), ["rubble"] = Rubble(), ["mask_open"] = Open(), ["dust"] = Dust()
        };
        (s["rim_left"], s["mask_left"]) = Rim(false, rl, 7); (s["rim_right"], s["mask_right"]) = Rim(true, rr, 11);
        foreach (var (name, c) in s)
        {
            if (c.Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36)) throw new Exception($"owl_bridge {name}: telegraph red");
            Passages.Save(root, "owl_bridge", name + ".png", c);
        }
        Review(root, prev, s);
    }

    // ---------- the night ----------
    static PixelCanvas Crop384(PixelCanvas big, int w) => Cut(big, 0, Crop, w, H);

    static PixelCanvas Sky()
    {
        const int w = 960; const double mx = 560, R = 74; double my = Y(6.7);
        var night = Ramp("0A0B1A 10122A 191B3C 262852 38386C 545290 7E78B4 B8B0DC"); var pale = Ramp("6E6698 8A82B0 A8A0C8 C4BEDA D8D4E6 ECE8F2"); var c = new PixelCanvas(w, 416);
        c.Shade(0, 0, w - 1, 415, (x, y) =>
        {
            double dx = x + .5 - mx, dy = y + .5 - my, d = Math.Sqrt(dx * dx + dy * dy), n = Fbm(x / 90.0, y / 24.0, 9, 4), to = Fbm(x / 90.0, (y + 6) / 24.0, 9, 4), veil = Soft(.5, .72, n);
            if (d < R) { double sea = Fbm(x / 40.0, y / 40.0, 12, 4); return Rgba.Lerp(Pick(pale, .92 - d / R * .2 - Soft(.5, .6, sea) * .28 + (Fbm(x / 8.0, y / 8.0, 5, 2) - .5) * .14, x, y, .5), night[5], Rust.Step(veil * Soft(0, 60, dy) * .8, x, y, 6)); }
            double fall = Math.Pow(Math.Max(0, 1 - (d - R) / 300), 2); var q = Pick(night, .16 + y / 1500.0 + fall * .42 + veil * .16 + (n - to) * veil * 1.4, x, y, .8);
            return veil < .3 && fall < .4 && Hash(x, y, 7) > .9965 ? Rgba.Lerp(q, Moon, .7) : q;
        });
        return Crop384(c, w);
    }

    static PixelCanvas Ring(Action<PixelCanvas, int> draw) { var c = new PixelCanvas(W, 416); foreach (int o in new[] { -W, 0, W }) draw(c, o); return c; }

    static PixelCanvas Towers() => Crop384(Ring((c, o) =>
    {
        c.Blit(CloudTile(W, 200, 60, Far, 31), o, Y(4.7));
        foreach (var (x, h, hw) in new[] { (150, 150, 10.0), (196, 96, 6), (520, 120, 8), (860, 190, 12), (906, 110, 7), (1240, 170, 11), (1290, 90, 6) }) Pinnacle(c, o + x, Y(1.6), hw, h, (u, a, b) => Pick(Far, .3 + u * .2, a, b, .5));
        c.Blit(CloudTile(W, 170, 84, Mid, 37), o, Y(3.4)); if (o != W) return;
        // A deep sea of clouds: rows that sink into the dark, without a line anywhere.
        for (int k = 0; k < 4; k++) { var m = Mid.Select(q => Rgba.Lerp(q, C("2A2D52"), .16 + k * .17)).ToArray(); int top = Y(2.3 - k * .95); var row = CloudTile(W, 130, 76 - k * 6, m, 61 + k); c.Rect(0, top + 100, W, 416, m[1]); c.Blit(row, 0, top); }
    }), W);

    static PixelCanvas Arches()
    {
        var c = Ring((q, o) => { for (int b = 0; b < 6; b++) PassageTunnelsEmo.Row(q, o + b * 240 + 120, b, Y(6.2), .3, Mid, 70, 18, 10); }); var mist = C("4E5276");
        // Mist climbs out of the depth, and hides where the thin piers stand.
        c.Shade(0, Y(3.4), W - 1, 415, (x, y) => { double up = Soft(Y(3.4), Y(-.6), y); return Rgba.Lerp(c.Get(x, y), mist, Rust.Step(up * .7, x, y, 7)).WithAlpha(c.Get(x, y).A); });
        var low = CloudTile(W, 120, 70, Ramp("2A2D52 3A3E68 4E5276 62678C 7C81A6 9A9EC0"), 53); c.Blit(low, 0, Y(1.0));
        return Crop384(c, W);
    }

    static PixelCanvas Piers()
    {
        var c = Ring((q, o) => { for (int b = 0; b < 6; b += 2) PassageTunnelsEmo.Near(q, o + b * 240 + (b == 2 ? 60 : 0), b / 2, 430); }); var haze = C("2C2F56");
        for (int y = 0; y < 416; y++) for (int x = 0; x < W; x++) { var q = c.Get(x, y); if (q.A > 0) c.Px[y * W + x] = Rgba.Lerp(q, haze, .5 + .2 * Soft(Y(4), Y(-1), y)).WithAlpha(255); }
        return Crop384(c, W);
    }

    // ---------- the way ----------
    /// <summary>0,1 left half of an arch, 2,3 right half, 4 left half torn on the left, 5 left half torn on the right, 6 right half torn on the right.</summary>
    static PixelCanvas Slab(int kind)
    {
        var c = new PixelCanvas(SlabW, SlabH); bool right = kind is 2 or 3 or 6; int seed = 20 + kind;
        c.Shade(0, Lift, SlabW - 1, SlabH - 1, (x, y) =>
        {
            int j = y - Lift, across = right ? x + 64 : x; double bite = 25 + (Hash(across / 9, 1, 6) - .5) * 4;
            if (kind == 4 && x < Ragged(j, 3) || kind is 5 or 6 && SlabW - 1 - x < Ragged(j, kind)) return Rgba.Clear;
            if (j == 0) return Lip; if (j == 1) return LipLow; if (j == 2) return Ink;
            if (j < bite) { double t = .54 - j * .008 + (x == 0 ? -.24 : x == 1 ? .12 : x == 63 ? -.1 : 0) + (Fbm(across / 20.0, j / 6.0, seed, 3) - .5) * .3, crack = Math.Abs(Fbm(across / 24.0, j / 9.0, seed + 3, 2) - .5); return Pick(Slate, crack < .018 ? t - .3 : t, x, y, .4); }
            if (j < bite + 2) return Ink;
            double d = Arch(across + .5 - 64, j - 66, 46, .06); if (d < 0) return Rgba.Clear;
            return Pick(Slate, .38 - (j - 27) * .0026 + (d < 2 ? .24 : 0) + (Wrap(j, 13) == 0 || Wrap(across + j / 13 * 9, 24) == 0 ? -.14 : 0) + (right ? .05 : -.02), x, y, .4);
        });
        for (int k = 0; k < 2; k++) if (Hash(k, 5, seed) > .45) Chunk(c, 10 + 44 * Hash(k, 6, seed), Lift - 1, 2.2 + 1.6 * Hash(k, 7, seed), Slate[3..7], seed + k, .7);
        Edge(c); return c;
    }
    static double Ragged(int j, int seed) => j < 3 ? 0 : Math.Min(3 + j * .22, 17) + (Noise(j / 5.0, 1, seed) - .5) * 9;
    /// <summary>Dark line where stone ends in the air, kept out of the standing line and the seams.</summary>
    static void Edge(PixelCanvas c) { var o = (Rgba[])c.Px.Clone(); for (int y = Lift + 3; y < c.Height; y++) for (int x = 1; x < c.Width - 1; x++) if (o[y * c.Width + x].A > 0 && (o[y * c.Width + x - 1].A == 0 || o[y * c.Width + x + 1].A == 0)) c.Px[y * c.Width + x] = Ink; }

    /// <summary>A cap of 80 px on what is left of its pier. Pale, split all over: this one does not hold.</summary>
    static PixelCanvas Stone()
    {
        const int w = 96, h = 136; var c = new PixelCanvas(w, h); var m = Ramp("14131E 2E2E44 4A4C68 6A7090 8A92A6 B4BACC D8D4E6");
        c.Shade(32, Lift + 20, 63, h - 1, (x, y) => { int j = y - Lift; double e = 5 + (Noise(j / 6.0, x > 48 ? 2 : 1, 8) - .5) * 7 + Math.Max(0, 6 - (j - 20) * .5) * -1; int a = Math.Min(x - 32, 63 - x); if (a < e) return Rgba.Clear; return Pick(Slate, .44 - (j - 20) * .0014 + (x - 48) * .006 + (Wrap(j, 15) == 0 ? -.2 : Wrap(j, 15) == 1 ? .1 : 0) + (Fbm(x / 6.0, j / 6.0, 4, 2) - .5) * .3, x, y, .4); });
        c.Shade(8, Lift, 87, Lift + 25, (x, y) =>
        {
            int j = y - Lift; double u = Math.Abs(x - 47.5) / 40, depth = 25 - 12 * u * u + (Noise(x / 7.0, 1, 5) - .5) * 7; if (j > depth) return Rgba.Clear; if (j == 0) return Lip; if (j == 1) return LipLow; if (j == 2 || j > depth - 1.5) return Ink;
            double crack = Math.Abs(Fbm(x / 13.0, j / 11.0, 23, 2) - .5); return crack < .035 ? Ink : crack < .06 ? m[5] : Pick(m, .62 - j * .014 + (Fbm(x / 9.0, j / 5.0, 7, 2) - .5) * .3, x, y, .4);
        });
        Edge(c); return c;
    }

    /// <summary>What a pier left standing across the way. The top is the bright line one can stand on.</summary>
    static PixelCanvas Wall(int height)
    {
        var c = new PixelCanvas(64, height + Lift); int foot = c.Height;
        c.Shade(8, Lift, 55, foot - 1, (x, y) => { int j = y - Lift; if (j == 0) return Lip; if (j == 1) return LipLow; if (j == 2 || x is 8 or 55) return Ink; if (x == 9) return Slate[7]; return Blocks(x, j, .5 - (x - 32) * .004, 17, Slate, 22, 14); });
        c.Shade(4, foot - 9, 59, foot - 1, (x, y) => { int j = y - foot + 9; if (x is 4 or 59 || j == 0) return j == 0 && x is > 5 and < 58 ? Slate[6] : Ink; return Pick(Slate, .42 - j * .02, x, y, .3); });
        for (int k = 0; k < 3; k++) Chunk(c, 5 + k * 27, foot - 3, 3 + Hash(k, 1, height) * 2, Slate[3..7], k + height);
        return c;
    }

    /// <summary>A flying arch that came down across the way: a heavy beam, 2.1 to 3.1 units up, on dim legs behind the runner.</summary>
    static PixelCanvas Buttress()
    {
        const int w = 192, beam = 32, foot = Lift + 100; var c = new PixelCanvas(w, foot);
        foreach (int cx in new[] { 28, 164 }) { c.Shade(cx - 11, Lift + beam - 2, cx + 10, foot - 1, (x, y) => { double u = (x - cx) / 11.0; return x == cx - 11 || x == cx + 10 ? Ink : Rgba.Lerp(Pick(Slate, .3 + Math.Sin((u + 1) * 4.7) * .08 - u * .07, x, y, .3), C("2C2F56"), .35); }); c.Shade(cx - 15, foot - 8, cx + 14, foot - 1, (x, y) => Rgba.Lerp(Slate[y == foot - 8 ? 4 : 2], C("2C2F56"), .3)); }
        c.Shade(16, Lift, 175, Lift + beam + 12, (x, y) =>
        {
            int j = y - Lift; double under = beam - 1; if (j > under) return Rgba.Clear;
            if (j == 0) return Lip; if (j == 1) return LipLow; if (j == 2 || j >= under - 1 || x is 16 or 175) return Ink; int v = Wrap(x, 27);
            return Pick(Slate, .54 - j * .008 + (v == 0 ? -.3 : v == 1 ? .14 : 0) + (j >= under - 4 ? .16 : 0) + (Hash(x / 27, 1, 8) - .5) * .14 + (Fbm(x / 9.0, j / 7.0, 6, 2) - .5) * .22, x, y, .4);
        });
        // Hanging points on the underside say: mind your head.
        for (int k = 0; k < 6; k++) { int x = 30 + k * 26 + (int)(Hash(k, 1, 4) * 6); c.Poly(new Pt[] { new(x - 4, Lift + beam - 1), new(x + 4, Lift + beam - 1), new(x, Lift + beam + 4 + 3 * Hash(k, 2, 4)) }, Slate[3]); }
        return c;
    }

    // ---------- the censer ----------
    static PixelCanvas Censer() => PixelCanvas.Strip(Frames(4, 64, 64, (c, _, t) =>
    {
        double g = .5 + .5 * Math.Sin(t * Tau); Halo(c, 32, 34, 30, C("F0B85A"), (int)(70 + 30 * g), 4);
        c.Poly(new Pt[] { new(32, 6), new(45, 22), new(19, 22) }, (x, y) => Pick(Bronze, .56 - (x - 32) * .03 + (y == 21 ? -.3 : 0), x, y, .3)); c.Ellipse(new(32, 6), 3.5, 3.5, Bronze[5]); c.Ellipse(new(32, 6), 1.5, 1.5, Ink);
        c.Rect(16, 21, 33, 4, Bronze[5]); c.Rect(16, 24, 33, 1, Bronze[1]);
        c.Ellipse(new(32, 34), 16, 13, (u, v) => { double k = Math.Abs(Frac((u * 1.6 + 1.6) * 1.5) - .5); return v is > -.55 and < .35 && k > .22 ? Pick(Wax, .55 + .35 * g - Math.Abs(v) * .5, (int)(u * 16) + 16, (int)(v * 13) + 13, .5) : Pick(Bronze, .5 - u * .3 - v * .28, (int)(u * 16) + 16, (int)(v * 13) + 13, .3); });
        c.Rect(18, 40, 29, 3, Bronze[4]); c.Rect(18, 42, 29, 1, Bronze[1]); c.Poly(new Pt[] { new(24, 46), new(40, 46), new(32, 57) }, (x, y) => Pick(Bronze, .5 - (x - 32) * .05, x, y, .3));
        for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { var q = c.Get(x, y); if (q.A == 255 && (c.Get(x - 1, y).A < 255 || c.Get(x + 1, y).A < 255 || c.Get(x, y - 1).A < 255 || c.Get(x, y + 1).A < 255)) c.Px[y * 64 + x] = Ink; }
    }));
    static PixelCanvas Link() { var c = new PixelCanvas(12, 16); c.Ellipse(new(6, 8), 4.6, 6.6, Ink); c.Ellipse(new(6, 8), 3.6, 5.6, (u, v) => u - v * .3 < -.1 ? Bronze[5] : Bronze[3]); c.Ellipse(new(6, 8), 1.6, 3.4, Ink); for (int y = 6; y < 11; y++) for (int x = 5; x < 7; x++) c.Erase(x, y); return c; }
    /// <summary>One puff: it swells, breaks up and is gone. Pale like the stone, so it stands out from the night.</summary>
    static PixelCanvas Dust() => PixelCanvas.Strip(Enumerable.Range(0, 6).Select(k =>
    {
        var c = new PixelCanvas(64, 64); var m = Ramp("7A7690 A39DB0 C9C2CE E8E2E6"); double grow = .55 + .45 * Math.Sqrt(k / 5.0), hole = k < 2 ? 0 : (k - 1) * .13;
        foreach (var (x, y, r) in new[] { (32, 34, 15.0), (20, 38, 10), (45, 37, 11), (27, 24, 9), (40, 23, 8) })
            c.Ellipse(new(32 + (x - 32) * grow, 34 + (y - 34) * grow), r * grow, r * grow, (u, v) => { int px = (int)(x + u * r), py = (int)(y + v * r); return Fbm(px / 7.0, py / 7.0, 40 + k, 2) < hole + .12 ? Rgba.Clear : Pick(m, .62 - v * .42 - u * .12, px, py, .4).WithAlpha((byte)(k < 3 ? 235 : 215 - (k - 3) * 45)); });
        return c;
    }).ToArray());
    static PixelCanvas Open() { var c = new PixelCanvas(32, 32); c.Fill(new(255, 255, 255)); return c; }
    static PixelCanvas Rubble() => PixelCanvas.Strip(Enumerable.Range(0, 4).Select(k => { var c = new PixelCanvas(32, 32); Chunk(c, 16, 16, 6 + k * 2.2, Slate[2..7], 60 + k); return c; }).ToArray());

    // ---------- both ends ----------
    /// <summary>The torn wall alone, and the hole in it. Below the floor nothing is torn: there the place and the way meet.</summary>
    static (PixelCanvas rim, PixelCanvas mask) Rim(bool right, Func<int, double> torn, int seed)
    {
        var rim = new PixelCanvas(EndW, H); var mask = new PixelCanvas(EndW, H);
        for (int y = 0; y < Floor; y++)
        {
            double e = Math.Clamp(torn(y), 66, 152);
            for (int a = 0; a < e; a++)
            {
                mask.Px[y * EndW + (right ? a : EndW - 1 - a)] = new(255, 255, 255);
            }
        }
        // The wall is as thick everywhere, along the teeth as well.
        for (int y = 0; y < Floor; y++) for (int x = 0; x < EndW; x++)
        {
            if (mask.Px[y * EndW + x].A == 0) continue; double d = 99; for (int j = -15; j <= 15; j++) for (int i = -15; i <= 15; i++) { int p = x + i, q = y + j; if (p < 0 || p >= EndW || q < 0 || q >= Floor || mask.Px[q * EndW + p].A > 0) continue; d = Math.Min(d, Math.Sqrt(i * i + j * j)); }
            if (d < 15) rim.Px[y * EndW + x] = d < 1.5 ? C("0A090B") : d > 13.6 ? Ink : d > 12 ? Slate[7] : Blocks(x, y, .52 - d * .012, 5, Slate, 20, 12);
        }
        for (int k = 0; k < 11; k++)
        {
            int y = 22 + k * 25 + (int)(Hash(k, 1, seed) * 10); double a = Math.Clamp(torn(y), 66, 152) - 14, l = 8 + 16 * Hash(k, 2, seed), h = 6 + 7 * Hash(k, 3, seed); double X(double v) => right ? v : EndW - 1 - v;
            rim.Poly(new Pt[] { new(X(a), y - h), new(X(a - 1), y + h), new(X(a - l), y + (Hash(k, 4, seed) - .5) * 12) }, (p, q) => Stained(p, q, -99, -99, 9, 0, 6, 1.05));
        }
        return (rim, mask);
    }

    // ---------- review ----------
    static void Review(string root, string prev, Dictionary<string, PixelCanvas> s)
    {
        var funky = Actor(root, "funky/funky_run.png", 192, 2); var owl = Actor(root, "owl/owl_glide.png", 256, 1);
        PixelCanvas View(double v)
        {
            var c = new PixelCanvas(640, 384); int X(double d) => (int)Math.Round((d - v) * 32 + 320); int YY(double h) => Floor - (int)Math.Round(h * 32);
            void Layer(string n, double f) { var p = s[n]; double middle = 92 + (v - 92) * f; int times = n == "sky" ? 1 : 4; for (int k = 0; k < times; k++) c.Blit(p, X(middle) + (int)((k - times / 2.0) * p.Width), 0); }
            Layer("sky", .97); Layer("towers", .85); Layer("arches", .6); Layer("piers", .3);
            foreach (var span in BridgeLayout.Spans) { int n = (int)(span.Width / 2); for (int i = 0; i < n; i++) c.Blit(Cut(s["slab"], Tile(i, n) * SlabW, 0, SlabW, SlabH), X(span.From + i * 2), Floor - Lift); }
            foreach (var p in BridgeLayout.Pieces)
            {
                void Put(PixelCanvas q, double foot) => c.Blit(q, X(p.At) - q.Width / 2, (int)foot);
                if (p.Kind == BridgePieceKind.Crumble) Put(s["stone"], YY(p.Top) - Lift); else if (p.Kind == BridgePieceKind.Wall) { var q = s[p.Top > 2 ? "wall_high" : "wall_low"]; Put(q, Floor - q.Height); } else if (p.Kind == BridgePieceKind.Arch) Put(s["arch"], Floor - s["arch"].Height);
                else { double a = 20 * Math.PI / 180, bx = p.At + Math.Sin(a) * 9, by = 10.5 - Math.Cos(a) * 9; for (int k = 0; k < 22; k++) c.Blit(s["link"], X(p.At + (bx - p.At) * (k + .5) / 22) - 6, YY(10.5 + (by - 10.5) * (k + .5) / 22) - 8); c.Blit(Cut(s["censer"], 0, 0, 64, 64), X(bx) - 32, YY(by) - 32); }
            }
            c.Blit(funky, X(v - 3) - 96, Floor - funky.Height + 8); c.Blit(owl, X(v - 5) - 128, YY(5.4) - owl.Height + 8); return Cut(c, 0, 24, 640, 360);
        }
        foreach (var (n, v) in new[] { ("a", 22.0), ("b", 44), ("c", 72), ("d", 88), ("e", 117), ("f", 132), ("g", 164), ("h", 178) }) View(v).SavePng(Path.Combine(prev, $"owl_course_{n}.png"));
        var sheet = new PixelCanvas(760, 330); sheet.Fill(C("4E5276")); int at = 6; foreach (string n in new[] { "stone", "wall_low", "wall_high", "arch" }) { sheet.Blit(s[n], at, 6); at += s[n].Width + 8; }
        sheet.Blit(s["censer"], at, 6); sheet.Blit(s["link"], at, 80); sheet.Blit(s["rubble"], at + 30, 80); sheet.Blit(s["slab"], 6, 160); sheet.Upscale(2).SavePng(Path.Combine(prev, "owl_course_sheet.png"));
        var ends = new PixelCanvas(4 * 170, H); ends.Fill(C("4E5276")); at = 0; foreach (string n in new[] { "rim_left", "mask_left", "mask_right", "rim_right" }) { ends.Blit(s[n], at, 0); at += 170; } ends.SavePng(Path.Combine(prev, "owl_course_ends.png"));
    }
    /// <summary>The same choice as BridgeBuilder.Tile.</summary>
    static int Tile(int i, int n) => i == 0 ? 4 : i == n - 1 ? (i % 2 == 0 ? 5 : 6) : (i % 2 == 0 ? 0 : 2) + (i / 2) % 2;
    static PixelCanvas Actor(string root, string file, int w, int frame) { var p = Path.Combine(root, "Assets", "Art", "Characters", file); if (!File.Exists(p)) return new(w, 160); var q = Sheet.PngRead(p); return Cut(q, w * frame, 0, w, q.Height); }
}

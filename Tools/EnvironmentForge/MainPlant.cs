using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>
/// The pressing plant: loose pieces for a course to the right, in the format of the owl's bridge (Assets/Art/Passages/main_plant, pictures 384 high, floor line at row 320, pieces with 8 px above the line one stands on).
/// The hall is cold blue and dull. Whatever hurts is graphite with a black line, amber stripes and a white-hot edge; whatever carries has the ivory line on top; belts show their direction by chevrons that move left.
/// </summary>
static class MainPlant
{
    const int W = 1440, H = 384, Floor = 320, EndW = 160, Lift = 8; public const string Id = "main_plant";
    static readonly Rgba[] Graph = Ramp("08090E 14161F 232734 363C4E 525A70 7A849C AEB8CC"), Hot = Ramp("5C2C08 A85A0C F09A20 FFC850 FFECA8 FFFFFF"), Mint = Ramp("0E2A24 1E5A48 48B088 A8F0D0 F0FFF8");
    static readonly Rgba[] FarM = Ramp("18233E 1F2C4C 28385C 34476E 435A84 5A739C"), MidM = Ramp("121A30 1A2540 243252 304266 40557C 58709A 8094B4");
    static readonly Rgba Haze = C("2C3C62");

    [System.Runtime.CompilerServices.ModuleInitializer] internal static void Register() => Passages.Add(Id, Make);
    static int YY(double wy) => Floor - (int)Math.Round(wy * 32);

    public static void Make(string root, string prev)
    {
        var s = new Dictionary<string, PixelCanvas>
        {
            ["hall"] = Hall(false), ["machines"] = Machines(), ["pipes"] = Pipes(), ["vinyl"] = PixelCanvas.Strip(Enumerable.Range(0, 8).Select(Stream).ToArray()), ["racks"] = PixelCanvas.Strip(Enumerable.Range(0, 12).Select(i => RackFrame(i, 144)).ToArray()), ["steam"] = Vapor(), ["floor"] = PixelCanvas.Strip(Enumerable.Range(0, 4).Select(FloorTile).ToArray()),
            ["belt_left"] = Belt(-1), ["belt_mid"] = Belt(0), ["belt_right"] = Belt(1), ["tray"] = Tray(), ["link"] = Link(),
            ["press_frame"] = Frame(), ["press_rod"] = Rod(), ["press_head"] = PixelCanvas.Strip(new[] { Head(0), Head(1), Head(2) }), ["press_mark"] = PixelCanvas.Strip(new[] { Mark(0), Mark(1), Mark(2) }), ["press_burst"] = Burst(),
            ["drop_mark"] = PixelCanvas.Strip(new[] { DropMark(0), DropMark(1) }), ["record_fall"] = Falling(), ["record_roll"] = Rolling(), ["wall_low"] = Stack(42), ["wall_high"] = Stack(70), ["duct"] = Duct(), ["closer"] = Closer(), ["rubble"] = Rubble(), ["dust"] = Steam(), ["mask_open"] = Open(), ["debris"] = Debris()
        };
        (s["rim_left"], s["mask_left"]) = Rim(false, 5); (s["rim_right"], s["mask_right"]) = Rim(true, 9); s["left"] = s["rim_left"]; s["right"] = s["rim_right"];
        var all = Hall(true); all.Blit(s["machines"], 0, 0); all.Blit(s["pipes"], 0, 0); s["tunnel"] = all;
        foreach (var (n, c) in s) { if (c.Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36)) throw new Exception($"{Id} {n}: telegraph red"); Passages.Save(root, Id, n + ".png", c); }
        foreach (string n in new[] { "hall", "machines", "pipes" }) for (int y = 0; y < H; y++) { int jump = 0; var a = s[n].Get(W - 1, y); var b = s[n].Get(0, y); jump = Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B); if (a.A > 0 != b.A > 0 && jump > 200) throw new Exception($"{Id} {n}: seam in row {y}"); }
        Review(root, prev, s);
    }
    static PixelCanvas Ring(Action<PixelCanvas, int> draw) { var c = new PixelCanvas(W, H); foreach (int o in new[] { -W, 0, W }) draw(c, o); return c; }

    // ---------- the hall, three layers, each 45 units and without a seam ----------
    static PixelCanvas Hall(bool still)
    {
        var c = new PixelCanvas(W, H); c.Shade(0, 0, W - 1, H - 1, (x, y) =>
        {   // tall windows with cold light, then a pit that gets dark
            int b = Wrap(x, 144), i = x / 144; double v = y / (double)Floor; bool win = b is > 26 and < 118 && y is > 48 and < 214; double t = .34 - Math.Max(0, v - .75) * .5 + (Fbm(x * 24.0 / W, y / 34.0, 5, 3, 24) - .5) * .12; if (win) { if (Wrap(b - 26, 23) < 2 || Wrap(y, 28) < 2) return Pick(FarM, .3, x, y); return Pick(FarM, .86 - (y - 48) / 330.0 + (Hash((b - 26) / 23 + i * 5, y / 28, 3) - .5) * .16, x, y, .6); } if (b is 24 or 25 or 118 or 119 && y is > 46 and < 216) return FarM[4]; if (b < 6) return Pick(FarM, .5 - b * .05, x, y); return Pick(FarM, t, x, y, .6);
        });
        // three furnaces per picture: brick, a mouth that glows, hot vinyl that runs into a trough
        foreach (int i in Ovens) Oven(c, i * 144 + 72, still);
        // a line of blanks hangs on a rail, all the same
        c.Rect(0, 30, W, 3, FarM[1]); for (int k = 0; k < 30; k++) { int x = k * 48 + 24; c.Rect(x, 33, 1, 8, FarM[1]); Blank(c, x, 54, 14, .52); }
        if (still) c.Blit(RackFrame(0, W), 0, RackY);   // in the game both move: vinyl.png and racks.png lie over the picture
        for (int y = 300; y < H; y++) for (int x = 0; x < W; x++) Mix(c, x, y, C("5E3626"), .34 * Rust.Step(Math.Min(1, (y - 300) / 70.0), x, y, 6)); return c;
    }
    static readonly int[] Ovens = { 1, 4, 8 }; const int RackY = 220, RackH = 50, Pitch = 36, StreamY = 176, StreamH = 42;
    static readonly Rgba[] Brick = Ramp("15131F 211B29 302432 43303A 5A4044 765650"), Fire = Ramp("2A1A20 4C2A22 784020 A05C26 BE7E38 D09A54");
    /// <summary>A record without a face: black, white label. Never gold, so that nobody takes it for one that hurts.</summary>
    static void Blank(PixelCanvas c, double cx, double cy, double r, double haze)
    {
        Rgba T(string q) => Rgba.Lerp(C(q), Haze, haze); c.Ellipse(new(cx, cy), r, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .92 ? T("5A6484") : d < .12 ? T("0E1220") : d < .40 ? T("D8DCE4") : Math.Abs(Math.Abs(Math.Atan2(v, u) + .8) % Math.PI - .3) < .28 ? T("48506C") : Wrap((int)(d * r), 3) == 0 ? T("1C2134") : T("0E1220"); });
    }
    static void Oven(PixelCanvas c, int cx, bool still)
    {
        c.Shade(cx - 54, 84, cx + 54, 214, (x, y) => { int u = Math.Abs(x - cx); double cap = 84 + Math.Max(0, u - 40) * 1.2; if (y < cap) return Rgba.Clear; if (u == 54 || y < cap + 2) return Brick[4]; int row = y / 8; bool joint = y % 8 == 0 || Wrap(x + row % 2 * 8, 16) == 0; return joint ? Brick[0] : Pick(Brick, .42 - u * .003 + (Hash((x + row % 2 * 8) / 16, row, 4) - .5) * .22, x, y, .4); });
        c.Shade(cx - 8, 0, cx + 8, 84, (x, y) => Metal((x - cx) / 8.5, x, y, FarM, .8));
        c.Shade(cx - 32, 104, cx + 32, 168, (x, y) => { double u = (x - cx) / 32.0; double top = 104 + (1 - Math.Sqrt(Math.Max(0, 1 - u * u))) * 30; if (y < top) return Rgba.Clear; if (y < top + 3 || Math.Abs(x - cx) > 29) return Brick[5]; double heat = .95 - Math.Abs(u) * .3 - (168 - y) / 64.0 * .55 + (Fbm(x / 7.0, y / 11.0, 6, 2) - .5) * .4; return Wrap(x - cx + 64, 16) < 2 ? Brick[0] : Pick(Fire, heat, x, y, .5); });
        c.Rect(cx - 36, 168, 73, 5, FarM[4]); c.Rect(cx - 36, 172, 73, 2, FarM[0]); c.Rect(cx - 7, 173, 15, 4, Brick[4]); if (still) c.Blit(Stream(0), cx - 24, StreamY); c.Shade(cx - 34, 206, cx + 34, 217, (x, y) => y < 208 ? Fire[4] : Pick(FarM, .34, x, y, .3));
        foreach (int o in new[] { -W, 0, W }) { Glow(c, cx + o, 150, 215, 150, C("B0602A"), .5, .8); Glow(c, cx + o, 214, 110, 34, C("B0602A"), .30, .8); }
    }
    /// <summary>Vinyl as thick as honey: black with a hot rim, drops run down it. Drawn over the furnace, 48 x 42, 8 frames; ends at the rim of the trough.</summary>
    static PixelCanvas Stream(int i) { var c = new PixelCanvas(48, StreamH); double t = i / 8.0; for (int y = 0; y < 31; y++) { double w = 2.6 + 1.7 * Math.Pow(.5 + .5 * Math.Cos((y / 21.0 - t) * Tau), 3) + (y > 25 ? (y - 25) * .9 : 0); for (int x = 0; x < 48; x++) { double u = Math.Abs(x - 24 + .5 * Math.Sin(y * .3 - t * Tau)); if (u <= w) c.Px[y * 48 + x] = u > w - 1.3 ? Fire[y < 12 ? 5 : 4] : u < .8 && y < 16 ? Fire[3] : Brick[0]; } } return c; }
    /// <summary>Endless rack of blanks on a belt, moving right: 12 frames, one record further per loop.</summary>
    static PixelCanvas RackFrame(int i, int w) { var c = new PixelCanvas(w, RackH); double o = i / 12.0 * Pitch; c.Rect(0, 4, w, 2, Rgba.Lerp(FarM[2], Haze, .2)); for (int k = -1; k <= w / Pitch; k++) { double x = k * Pitch + 18 + o; Blank(c, x, 24, 15, .55); c.Rect((int)(x + 17), 6, 2, 36, FarM[3]); } c.Rect(0, 41, w, 2, FarM[4]); c.Rect(0, 43, w, 6, FarM[1]); for (int k = 0; k < w / 18; k++) c.Rect((int)((k * 18 + o) % w), 45, 2, 2, FarM[4]); return c; }
    /// <summary>Steam from a valve, faint, 12 frames of 64 x 112.</summary>
    static PixelCanvas Vapor() => Kit.Steam(64, 112, 12, C("9CA8C4"), 58, 4);
    static PixelCanvas Machines()
    {
        return Ring((c, o) =>
        {
            for (int k = 0; k < 5; k++)
            {
                int x = o + k * 288 + 40; int kind = k == 3 ? 3 : k % 3; Rgba M(double t, int a, int b) => Pick(MidM, t, a, b, .4);
                if (kind == 0) { c.Shade(x, 96, x + 120, H - 1, (a, b) => { int u = a - x, v = b - 96; if (u is < 2 or > 118 || v < 2) return MidM[5]; if (v is > 34 and < 40 or > 150 and < 156) return M(.62, a, b); return u is > 26 and < 94 && v is > 44 and < 140 ? M(v < 48 || u is < 29 or > 91 ? .1 : .2 + (Wrap(v, 12) < 2 ? .12 : 0), a, b) : M(.40 - u * .0012, a, b); }); c.Shade(x + 40, 60, x + 80, 96, (a, b) => Metal((a - x - 60) / 20.5, a, b, MidM, .8)); Blank(c, x + 60, 190, 26, .3); for (int i = 0; i < 4; i++) { c.Rect(x + 34 + i * 14, 246, 6, 6, i == 1 ? Mint[2] : MidM[5]); } }
                if (kind == 1) { foreach (int g in new[] { 0, 84 }) { c.Shade(x + g, 132, x + g + 72, H - 1, (a, b) => { double u = (a - x - g - 36) / 36.5; double cap = 132 + (1 - Math.Sqrt(Math.Max(0, 1 - u * u))) * 18; if (b < cap) return Rgba.Clear; return Wrap(b, 44) < 3 ? M(.72 - u * .3, a, b) : M(.44 - u * .24, a, b); }); c.Shade(x + g + 30, 40, x + g + 42, 134, (a, b) => Metal((a - x - g - 36) / 6.5, a, b, MidM, .75)); c.Ellipse(new(x + g + 36, 196), 11, 11, MidM[6]); c.Ellipse(new(x + g + 36, 196), 9, 9, MidM[1]); c.Limb(new(x + g + 36, 196), new(x + g + 42, 190), 1, .6, Old[5]); } }
                if (kind == 2) { for (int g = 0; g < 2; g++) { double cx = x + 50 + g * 74, cy = 214 - g * 42, r = 46 - g * 12; for (int i = 0; i < 12; i++) { double a = i / 12.0 * Tau + g * .2; c.Limb(new(cx + Math.Cos(a) * (r - 4), cy + Math.Sin(a) * (r - 4)), new(cx + Math.Cos(a) * (r + 6), cy + Math.Sin(a) * (r + 6)), 5, 4, MidM[3]); } c.Ellipse(new(cx, cy), r, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? MidM[5] : d is > .3 and < .72 && Math.Abs(Math.Cos(Math.Atan2(v, u) * 2.5)) > .35 ? MidM[0] : M(.44 - v * .16, (int)(u * r) + 60, (int)(v * r) + 60); }); } c.Rect(x + 12, 262, 130, 10, MidM[4]); c.Rect(x + 12, 262, 130, 2, MidM[6]); }
                if (kind == 3) { foreach (int g in new[] { 14, 128 }) c.Shade(x + g, 130, x + g + 9, H - 1, (a, b) => Metal((a - x - g - 4.5) / 5, a, b, MidM, .8)); c.Shade(x + 6, 214, x + 146, H - 1, (a, b) => { int u = a - x - 6, v = b - 214; return v < 2 || u is < 2 or > 138 ? MidM[5] : Wrap(u, 35) < 2 ? M(.16, a, b) : M(.36 - v * .0008, a, b); }); }
            }
            // belts in the distance, one above the other
            foreach (var (y, h) in new[] { (290, 9), (352, 11) }) { c.Rect(o, y, W, h, MidM[2]); c.Rect(o, y, W, 2, MidM[5]); for (int k = 0; k < 45; k++) c.Ellipse(new(o + k * 32 + 16, y + h - 1), 5, 5, MidM[k % 2 == 0 ? 3 : 4]); }
        }).Also(c => { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var q = c.Get(x, y); if (q.A > 0) c.Px[y * W + x] = Rgba.Lerp(q, Haze, .20 + .34 * Pop.Soft(160, 330, y)).WithAlpha(255); } for (int k = 0; k < 5; k++) if (k != 3) foreach (int o in new[] { -W, 0, W }) Glow(c, k * 288 + 100 + o, 372, 190, 120, C("6A4430"), .22, .8, (x, y) => c.Get(x, y).A > 0); Counter(c, 980, 78); });
    /// <summary>What counts here.</summary>
    static void Counter(PixelCanvas c, int cx, int y0)
    {
        c.Shade(cx - 78, y0, cx + 78, y0 + 66, (x, y) => { int e = Math.Min(Math.Min(x - cx + 78, cx + 78 - x), Math.Min(y - y0, y0 + 66 - y)); return e < 1 ? Ink : e < 3 ? Rgba.Lerp(Old[4], Haze, .2) : e < 4 ? Ink : Pick(MidM, .14, x, y, .3); }); var lit = Rgba.Lerp(C("E8C88C"), Haze, .22); var low = Rgba.Lerp(C("9CA8C4"), Haze, .35);
        void Flaps(double x, double y, int n, string ch, double h, Rgba q) { for (int k = 0; k < n; k++) { int fx = (int)(x + k * h * .92), fw = (int)(h * .8), fy = (int)y; c.Rect(fx, fy, fw, (int)h + 6, Ink); RapAlley.Plain(c, ch, fx + fw / 2.0 - Rap.TextWidth(ch, h - 3, .4) / 2, fy + 4.5, h - 3, q, .4, .09); c.Rect(fx, fy + (int)(h / 2) + 3, fw, 1, Ink); } }
        RapAlley.Plain(c, "HITS", cx - 69, y0 + 14, 16, lit, .4, .1); Flaps(cx + 9, y0 + 9, 4, "9", 17, lit); RapAlley.Plain(c, "IDEAS", cx - 68, y0 + 45, 10, low, .4, .1); Flaps(cx + 24, y0 + 41, 3, "O", 13, low);
    }
    }
    static PixelCanvas Pipes() => Ring((c, o) =>
    {
        foreach (var (y, r) in new[] { (18, 9), (44, 5) }) { c.Shade(o, y - r, o + W - 1, y + r, (x, b) => Wrap(x - o, 120) < 8 ? Metal((b - y) / (r + 1.0), 7, b, MidM, .95) : Metal((b - y) / (r + 1.0), 9, b, MidM, .75)); }
        for (int k = 0; k < 4; k++) { int x = o + k * 360 + 170; c.Shade(x - 13, 0, x + 13, H - 1, (a, b) => { int u = Math.Abs(a - x); if (u > 11 || u < 2) return MidM[4]; return Wrap(b, 26) < 3 || Math.Abs(u - 2 - Math.Abs(Wrap(b, 26) - 13) * .7) < 1.2 ? MidM[3] : Rgba.Clear; }); c.Limb(new(x + 70, 48), new(x + 70, 70 + k % 2 * 22), 1.2, 1.2, MidM[3]); int ly = 72 + k % 2 * 22; c.Poly(new Pt[] { new(x + 62, ly), new(x + 78, ly), new(x + 88, ly + 9), new(x + 52, ly + 9) }, MidM[4]); c.Rect(x + 57, ly + 9, 27, 2, C("E8CC94")); if (x >= 0 && x < W) Pop.Beam(c, x + 70, ly + 11, 0, 210, 13, 62, C("E0A860"), 46, 1.2); }
    });

    // ---------- what carries ----------
    static Rgba Side(int x, int y, int seed) { int j = y - Lift; return Pick(Slate, .50 - j * .004 + (Wrap(x, 32) == 0 ? -.2 : Wrap(x, 32) == 1 ? .1 : 0) + (Hash(x / 32, seed, 4) - .5) * .06, x, y, .3); }
    static void Lip(PixelCanvas c, int a, int b, int w, int e) { for (int x = a; x < b; x++) { c.Px[Lift * w + x] = Ivory; c.Px[(Lift + 1) * w + x] = Gilt[4]; c.Px[(Lift + 2) * w + x] = Ink; } }
    /// <summary>0 left end, 1 and 2 middle, 3 right end. Solid ground.</summary>
    static PixelCanvas FloorTile(int k)
    {
        var c = new PixelCanvas(64, 80); c.Shade(0, Lift, 63, 79, (x, y) => { int j = y - Lift, e = k == 0 ? x : k == 3 ? 63 - x : 99; if (e < Math.Max(0, (j - 40) * .5)) return Rgba.Clear; if (e < 2 + Math.Max(0, (j - 40) * .5)) return Ink; if (j is 14 or 15) return Slate[j == 14 ? 1 : 6]; if (j > 15) { double r = Math.Sqrt(Math.Pow(Wrap(x, 32) - 15.5, 2) + Math.Pow(j - 38, 2)); if (r < 10) return r > 8.6 ? Slate[5] : Slate[Wrap(j, 5) < 2 ? 2 : 1]; } else if (Wrap(x, 8) is 3 or 4 && j is > 5 and < 11) return Slate[3]; return Side(x + (k == 2 ? 64 : 0), y, 2); }); Lip(c, 0, 64, 64, k); return c;
    }
    /// <summary>Belt that runs to the left, 8 frames of 2 px, seamless between pieces. e: -1 left drum, 1 right drum.</summary>
    static PixelCanvas Belt(int e) => PixelCanvas.Strip(Frames(8, 64, 80, (c, i, t) =>
    {
        const int th = 26; double dx = e < 0 ? 13 : 50, dy = Lift + th / 2.0; bool Body(int x, int y) { int j = y - Lift; if (j < 0 || j >= th) return false; if (e < 0 && x < 13) return Math.Pow(x + .5 - dx, 2) + Math.Pow(y + .5 - dy, 2) <= 169; if (e > 0 && x > 50) return Math.Pow(x + .5 - dx, 2) + Math.Pow(y + .5 - dy, 2) <= 169; return true; }
        c.Shade(0, Lift, 63, Lift + th - 1, (x, y) =>
        {
            if (!Body(x, y)) return Rgba.Clear; int j = y - Lift; bool edge = !Body(x - 1, y) && x > 0 || !Body(x + 1, y) && x < 63 || j == th - 1; if (edge) return Ink; if (j < 11) { int k = Wrap(x + i * 2 + Math.Abs(j - 6) * -1, 16); return j is > 2 and < 10 && k is > 3 and < 8 ? Gilt[j < 6 ? 5 : 4] : Graph[2]; } if (j == 11) return Graph[4]; if (j > 20) return Wrap(x - i * 2, 16) < 2 ? Graph[4] : Graph[2];
            double r = Math.Abs(Wrap(x, 16) - 8); return r < 5 ? Pick(Graph, .5 - Math.Abs(j - 16) * .05, x, y, .2) : Graph[0];
        });
        if (e != 0) { for (int k = 0; k < 4; k++) { double a = (-t * .25 + k / 4.0) * Tau; c.Limb(new(dx, dy), new(dx + Math.Cos(a) * 8, dy + Math.Sin(a) * 8), 1.6, 1.4, Graph[5]); } c.Ellipse(new(dx, dy), 3, 3, Gilt[4]); }
        if (e == 0) c.Shade(24, Lift + th, 39, 79, (x, y) => Rgba.Lerp(Pick(Graph, .42 - Math.Abs(x - 31.5) * .02, x, y, .2), Haze, .4)); for (int x = 0; x < 64; x++) if (Body(x, Lift)) { c.Px[Lift * 64 + x] = Ivory; c.Px[(Lift + 1) * 64 + x] = Gilt[4]; }
    }));
    /// <summary>Tray on two chains, one-way, 96 x 40.</summary>
    static PixelCanvas Tray() { var c = new PixelCanvas(96, 40); c.Shade(6, Lift, 89, Lift + 17, (x, y) => { int j = y - Lift, e = Math.Min(x - 6, 89 - x); if (e < j * .7 - 5) return Rgba.Clear; if (j is 17 || e < j * .7 - 3.6) return Ink; return j > 12 ? Gilt[3] : j is 3 or 4 ? Slate[8] : Pick(Slate, .80 - j * .018 + (Wrap(x, 14) == 0 ? -.2 : 0), x, y, .3); }); for (int x = 6; x < 90; x++) { c.Px[Lift * 96 + x] = Ivory; c.Px[(Lift + 1) * 96 + x] = Ivory; c.Px[(Lift + 2) * 96 + x] = Gilt[4]; } foreach (int x in new[] { 12, 83 }) c.Ellipse(new(x, Lift + 5), 2.6, 2.6, Gilt[6]); return c; }
    static PixelCanvas Link() { var c = new PixelCanvas(12, 16); c.Ellipse(new(6, 8), 4.6, 6.6, Ink); c.Ellipse(new(6, 8), 3.6, 5.6, (u, v) => u - v * .3 < -.1 ? Slate[8] : Slate[5]); c.Ellipse(new(6, 8), 1.6, 3.4, Ink); for (int y = 6; y < 11; y++) for (int x = 5; x < 7; x++) c.Erase(x, y); return c; }

    // ---------- the press ----------
    /// <summary>Stripes that mean danger in this place.</summary>
    static Rgba Stripe(int x, int y, double lit = 1) => Wrap(x + y, 16) < 8 ? Rgba.Lerp(Hot[1], Hot[3], lit) : Graph[0];
    /// <summary>Two posts and the head beam. Behind the fighters. 160 x 384, floor line at row 320.</summary>
    static PixelCanvas Frame()
    {
        var c = new PixelCanvas(160, H); foreach (int x0 in new[] { 4, 134 }) c.Shade(x0, 0, x0 + 21, Floor - 1, (x, y) => { int u = x - x0; if (u is 0 or 21) return Ink; if (y > Floor - 10) return Graph[y == Floor - 10 ? 5 : 3]; return Rgba.Lerp(Metal((u - 10.5) / 11, x, y, Graph, .85), Haze, .2 + .22 * Pop.Soft(150, 300, y)); });
        c.Shade(0, 60, 159, 104, (x, y) => { int j = y - 60; if (x is 0 or 159 || j is 0 or 44) return Ink; return j is > 34 ? Stripe(x, y, .25) : Pick(Graph, .58 - j * .008 + (Wrap(x, 40) < 2 ? -.2 : 0), x, y, .3); }); return c;
    }
    static PixelCanvas Rod() { var c = new PixelCanvas(24, 32); c.Shade(0, 0, 23, 31, (x, y) => x is 0 or 23 ? Ink : Metal((x - 11.5) / 11.5, x, y, Graph, 1)); return c; }
    /// <summary>The head. Its lower edge is what hits, pivot bottom center. 0 raised: dull, mint lamps. 1 on its way: lamps and edge glow. 2 down: white-hot edge.</summary>
    static PixelCanvas Head(int s)
    {
        const int w = 112, h = 80; var c = new PixelCanvas(w, h); if (s > 0) for (int y = 56; y < h; y++) for (int x = 0; x < w; x++) { double u = Math.Max(0, Math.Abs(x - 55.5) - 46) / 9, v = Math.Max(0, 62 - y) / 6.0; double k = Rust.Step((1 - Math.Sqrt(u * u + v * v)) * (s == 1 ? .5 : .8), x, y, 4); if (k > 0) c.Set(x, y, Hot[2].WithAlpha((byte)(170 * k))); }
        c.Shade(8, 0, 103, h - 1, (x, y) => { int e = Math.Min(x - 8, 103 - x), cut = y < 14 ? (14 - y) * 2 : 0; if (e < cut) return Rgba.Clear; if (e < cut + 2 || y < 2) return Ink; if (y < 50) return Pick(Graph, .62 - (x - 8) * .0034 - y * .002 + (e == cut + 2 ? .2 : 0) + (y is 16 or 17 ? -.2 : 0), x, y, .3); if (y is 50 or 51) return Ink; if (y < 66) return Stripe(x, y, s == 0 ? .35 : 1); if (y < 68) return Ink; return s == 0 ? Pick(Graph, .7 - (y - 68) * .04, x, y, .2) : s == 1 ? Hot[Math.Min(4, 2 + (y - 68) / 5)] : Hot[Math.Min(5, 3 + (y - 68) / 3)]; });
        foreach (int x in new[] { 26, 85 }) { c.Ellipse(new(x, 32), 7, 7, Ink); c.Ellipse(new(x, 32), 5.4, 5.4, (u, v) => s == 0 ? Mint[u + v < -.3 ? 3 : 2] : Hot[u + v < -.2 ? 5 : s == 1 ? 3 : 4]); } Record(c, 55.5, 33, 13, Graph, Graph[2..], .55); return c;
    }
    /// <summary>Its place on the floor, 112 x 10, top left on the standing line: dull, glowing, white.</summary>
    static PixelCanvas Mark(int s) { var c = new PixelCanvas(112, 10); c.Shade(8, 0, 103, 7, (x, y) => y == 0 ? (s == 0 ? Hot[1] : s == 1 ? Hot[3] : White) : y == 7 ? Ink : s == 2 ? Hot[4 - y / 3] : Stripe(x, y, s == 0 ? .2 : 1)); return c; }
    /// <summary>Where a record will land, 48 x 10: dull, glowing.</summary>
    static PixelCanvas DropMark(int s) { var c = new PixelCanvas(48, 10); c.Shade(4, 0, 43, 6, (x, y) => y == 0 ? (s == 0 ? Hot[1] : White) : y == 6 ? Ink : Stripe(x, y, s == 0 ? .2 : 1)); return c; }
    /// <summary>Sparks and steam to both sides when it lands: 6 frames, 192 x 64, pivot bottom center.</summary>
    static PixelCanvas Burst() => PixelCanvas.Strip(Frames(6, 192, 64, (c, i, _) => { double t = (i + .6) / 6; for (int k = 0; k < 26; k++) { int g = k % 2 == 0 ? -1 : 1; double v = .4 + Hash(k, 1, 5) * .6, x = 96 + g * (46 + v * 46 * Math.Sqrt(t)), y = 60 - Hash(k, 2, 5) * 30 * Math.Sin(t * Math.PI * .8); if (k < 16) c.Limb(new(x, y), new(x + g * 5 * (1 - t), y - 2), 2.2 * (1 - t) + .5, .6, Hot[i < 2 ? 5 : i < 4 ? 3 : 2]); else c.Ellipse(new(x, y + 4), 4 + t * 9, 3 + t * 6, Slate[8].WithAlpha((byte)(190 * (1 - t)))); } }));

    // ---------- gold that rolls and falls ----------
    static void Danger(PixelCanvas c, double cx, double cy, double r, double turn, double sq)
    {   // teeth like a saw, so that nobody takes them for coins
        foreach (var (grow, q) in new[] { (1.6, Ink), (0.0, Hot[4]) }) for (int k = 0; k < 9; k++) { double a = turn + k / 9.0 * Tau; Pt T(double rr, double b) => new(cx + Math.Cos(b) * rr * sq, cy + Math.Sin(b) * rr); c.Poly(new[] { T(r + 1, a - .26 - grow * .05), T(r + 8.5 + grow, a - .2), T(r + 1, a + .26 + grow * .05) }, q); }
        c.Ellipse(new(cx, cy), Math.Max(3.4, (r + 3) * sq), r + 3, Ink); c.Ellipse(new(cx, cy), Math.Max(2, (r + 1.4) * sq), r + 1.4, Hot[5]); Record(c, cx, cy, r, Gilt, Graph[1..], .56, turn, Math.Max(.1, sq)); }
    static PixelCanvas Falling() => PixelCanvas.Strip(Frames(8, 56, 56, (c, i, t) => Danger(c, 28, 28, 17, t * Tau, Math.Max(.14, Math.Abs(Math.Cos(t * Math.PI))))));
    /// <summary>Rolls to the left: the notch and the fan of light turn with it. 8 frames, one whole turn.</summary>
    static PixelCanvas Rolling() => PixelCanvas.Strip(Frames(8, 56, 56, (c, i, t) => { Danger(c, 28, 28, 18, -t * Tau, 1); for (int k = 0; k < 3; k++) { double a = -t * Tau + k * Tau / 3; c.Limb(new(28 + Math.Cos(a) * 9, 28 + Math.Sin(a) * 9), new(28 + Math.Cos(a) * 15, 28 + Math.Sin(a) * 15), 1.6, 1.2, Graph[1]); } }));

    // ---------- what stands in the way ----------
    /// <summary>Pallets of finished records in foil. height: 42 or 70 above the floor.</summary>
    static PixelCanvas Stack(int height)
    {
        var c = new PixelCanvas(64, height + Lift); int foot = c.Height; c.Shade(8, Lift, 55, foot - 1, (x, y) => { int j = y - Lift; if (j == 0) return Ivory; if (j == 1) return Gilt[4]; if (j == 2 || x is 8 or 55) return Ink; if (y > foot - 7) return Wrap(x - 8, 16) is > 3 and < 13 && y > foot - 5 ? Graph[0] : Slate[5]; if (Wrap(j, 28) is 0 or 1) return Slate[1]; bool shine = Wrap(x + y, 34) is < 5 or 8; if (shine) return Slate[7]; return Wrap(j, 4) == 0 ? Old[2] : Pick(Old, .56 - (x - 32) * .008, x, y, .3); }); return c;
    }
    /// <summary>Heavy duct across the way, 2.1 to 3.1 units up: under it or over it. 192 x 108, same measures as the owl's arch.</summary>
    static PixelCanvas Duct()
    {
        const int foot = Lift + 100; var c = new PixelCanvas(192, foot); foreach (int cx in new[] { 28, 164 }) c.Shade(cx - 7, Lift + 30, cx + 6, foot - 1, (x, y) => x == cx - 7 || x == cx + 6 ? Ink : Rgba.Lerp(y > foot - 7 ? Slate[5] : Metal((x - cx) / 7.0, x, y, Slate, .7), Haze, .35));
        c.Shade(16, Lift, 175, Lift + 32, (x, y) => { int j = y - Lift; if (j == 0) return Ivory; if (j == 1) return Gilt[4]; if (j is 2 or > 30 || x is 16 or 175) return Ink; if (Wrap(x - 16, 40) is < 5) return Metal((j - 16) / 15.0, x, y, Slate, 1); return Pick(Slate, .62 - Math.Abs(j - 11) * .02, x, y, .3); }); return c;
    }
    /// <summary>The wall behind him: everything that can close, closing. 8 frames, 288 x 384, its right edge bites. Pivot: right edge is column 272.</summary>
    static PixelCanvas Closer() => PixelCanvas.Strip(Frames(8, 288, H, (c, i, t) =>
    {
        c.Shade(0, 0, 200, H - 1, (x, y) => { double e = 186 + 10 * Math.Sin(y * .11) - x; if (e < 0) return Rgba.Clear; if (e < 2) return Ink; int px = Wrap(x, 48), py = Wrap(y, 40); return px is < 2 || py is < 2 ? Graph[0] : px is > 5 and < 8 && py is > 5 and < 8 ? Graph[5] : Pick(Graph, .10 + x / 200.0 * .24, x, y, .4); });
        // wheels that turn
        foreach (var (x, y, r, d) in new[] { (60.0, 90.0, 44.0, 1), (128, 160, 38, -1), (54, 236, 50, 1), (132, 300, 34, -1), (140, 44, 30, 1) }) { double a0 = t * Tau / 10 * d; for (int k = 0; k < 10; k++) { double a = a0 + k / 10.0 * Tau; c.Limb(new(x + Math.Cos(a) * (r - 5), y + Math.Sin(a) * (r - 5)), new(x + Math.Cos(a) * (r + 7), y + Math.Sin(a) * (r + 7)), 6.5, 5.5, Ink); c.Limb(new(x + Math.Cos(a) * (r - 5), y + Math.Sin(a) * (r - 5)), new(x + Math.Cos(a) * (r + 6), y + Math.Sin(a) * (r + 6)), 4.5, 3.5, Graph[4]); } c.Ellipse(new(x, y), r, r, (u, v) => { double q = Math.Sqrt(u * u + v * v); return q > .95 ? Ink : q > .82 ? Graph[5] : q < .2 ? Hot[2] : Pick(Graph, .44 - u * .1 - v * .16 - (q < .3 ? .3 : 0), (int)(u * r) + 60, (int)(v * r) + 60, .3); }); }
        // jaws: five rams, each a beat after the other
        for (int k = 0; k < 5; k++) { int y = 6 + k * 63; double push = Math.Pow(.5 + .5 * Math.Sin((t + k * .2) * Tau), 2) * 46; int x1 = (int)(222 + push); c.Shade(150, y + 14, x1 - 26, y + 42, (x, b) => b == y + 14 || b == y + 42 ? Ink : Metal((b - y - 28) / 14.5, x, b, Graph, .95)); c.Shade(x1 - 40, y, x1, y + 56, (x, b) => { int u = x - x1 + 40, v = b - y; if (u is 0 or 40 || v is 0 or 56) return Ink; if (u > 33) return Hot[Math.Min(5, 2 + (u - 33) / 2)]; if (u is > 18 and < 32) return Stripe(x, b); return Pick(Graph, .60 - v * .006, x, b, .3); }); for (int z = 0; z < 4; z++) c.Poly(new Pt[] { new(x1, y + 2 + z * 14), new(x1 + 9, y + 8 + z * 14), new(x1, y + 14 + z * 14) }, Hot[4]); }
        for (int k = 0; k < 14; k++) { double a = Frac(t + Hash(k, 1, 7)); c.Rect((int)(196 + a * 70), (int)(Hash(k, 2, 7) * H - a * 20), 2, 2, Hot[a < .5 ? 4 : 2].WithAlpha((byte)(255 * (1 - a)))); }
    }));

    static PixelCanvas Rubble() => PixelCanvas.Strip(Enumerable.Range(0, 4).Select(k => { var c = new PixelCanvas(32, 32); var o = new PixelCanvas(32, 32); if (k < 2) { Record(o, 16, 16, 9 + k * 3, Old, Bottle, .55); Pt n = new Pt(0, 1).Rotate(k * 70 + 20); for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) if ((x - 16) * n.X + (y - 16) * n.Y > 2) o.Erase(x, y); } else o.Limb(new(9, 11), new(22, 20), 2 + k, 3, (u, v) => Pick(Slate, .6 - v * .2, (int)(u * 9), 3, .2)); o.Outline(Ink); c.Blit(o, 0, 0); return c; }).ToArray());
    static PixelCanvas Debris() { var r = Rubble(); return PixelCanvas.Strip(Enumerable.Range(0, 6).Select(k => { var c = new PixelCanvas(48, 48); for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) c.Set(k > 3 ? 40 - x : 8 + x, 8 + y, r.Get(k % 4 * 32 + x, y)); return c; }).ToArray()); }
    static PixelCanvas Steam() => PixelCanvas.Strip(Enumerable.Range(0, 6).Select(k => { var c = new PixelCanvas(64, 64); double g = .5 + .5 * Math.Sqrt(k / 5.0); foreach (var (x, y, r) in new[] { (32, 34, 15.0), (20, 39, 10), (45, 38, 11), (26, 24, 9), (40, 22, 8) }) c.Ellipse(new(32 + (x - 32) * g, 34 + (y - 34) * g - k * 1.5), r * g, r * g, (u, v) => { int px = (int)(x + u * r), py = (int)(y + v * r); return Fbm(px / 7.0, py / 7.0, 30 + k, 2) < .1 + k * .09 ? Rgba.Clear : Pick(Cold[4..], .7 - v * .4 - u * .1, px, py, .4).WithAlpha((byte)(225 - k * 32)); }); return c; }).ToArray());
    static PixelCanvas Open() { var c = new PixelCanvas(32, 32); c.Fill(White); return c; }

    /// <summary>Torn edge of the wall at an end and the hole through it, like the owl's: rim over the place, mask for the hall behind.</summary>
    static (PixelCanvas, PixelCanvas) Rim(bool right, int seed)
    {
        var rim = new PixelCanvas(EndW, H); var mask = new PixelCanvas(EndW, H); double Torn(int y) => 112 + (Noise(y / 22.0, 1, seed) - .5) * 44 + (Hash(y / 13, 2, seed) - .5) * 16; for (int y = 0; y < Floor; y++) for (int a = 0; a < Math.Clamp(Torn(y), 66, 152); a++) mask.Px[y * EndW + (right ? a : EndW - 1 - a)] = White;
        for (int y = 0; y < Floor; y++) for (int x = 0; x < EndW; x++) { if (mask.Get(x, y).A == 0) continue; double d = 99; for (int j = -13; j <= 13; j++) for (int i = -13; i <= 13; i++) { int p = x + i, q = y + j; if (p < 0 || p >= EndW || q < 0 || q >= Floor || mask.Px[q * EndW + p].A > 0) continue; d = Math.Min(d, Math.Sqrt(i * i + j * j)); } if (d < 13) rim.Px[y * EndW + x] = d < 1.5 ? Ink : d > 11.6 ? Ink : d > 10 ? Cold[6] : Pick(Slate, .52 - d * .02 + (Wrap(y, 18) == 0 ? -.2 : 0), x, y, .4); } return (rim, mask);
    }

    // ---------- review: a made-up stretch, only to look at ----------
    static void Review(string root, string prev, Dictionary<string, PixelCanvas> s)
    {
        var still = Hall(true);
        var run = EmoRun.Actor(root, "funky/funky_run.png", 192, 2); PixelCanvas F(string n, int i, int w) => PassageTunnels.Cut(s[n], i * w, 0, w, s[n].Height);
        PixelCanvas View(double v, int kind)
        {
            var c = new PixelCanvas(640, H); int X(double d) => (int)Math.Round((d - v) * 32 + 320); void Layer(string n, double f) { double mid = 92 + (v - 92) * f; for (int k = 0; k < 4; k++) c.Blit(n == "hall" ? still : s[n], X(mid) + (k - 2) * W, 0); } Layer("hall", .85); Layer("machines", .6); Layer("pipes", .3);
            void Ground(double from, int n) { for (int i = 0; i < n; i++) c.Blit(F("floor", i == 0 ? 0 : i == n - 1 ? 3 : 1 + i % 2, 64), X(from + i * 2), Floor - Lift); } void Band(double from, int n, int f) { for (int i = 0; i < n; i++) c.Blit(F(i == 0 ? "belt_left" : i == n - 1 ? "belt_right" : "belt_mid", f, 64), X(from + i * 2), Floor - Lift); }
            void Press(double at, int st) { c.Blit(s["press_frame"], X(at) - 80, 0); double bottom = st == 0 ? 4.6 : st == 1 ? 2.6 : 0; int hy = YY(bottom) - 80; for (int y = hy - 30; y > 60; y -= 32) c.Blit(s["press_rod"], X(at) - 12, y); if (hy > 84) c.Blit(PassageTunnels.Cut(s["press_rod"], 0, 0, 24, 32), X(at) - 12, hy - 30); c.Blit(F("press_mark", st, 112), X(at) - 56, Floor); c.Blit(F("press_head", st, 112), X(at) - 56, hy); if (st == 2) c.Blit(F("press_burst", 1, 192), X(at) - 96, Floor - 64); }
            void At(PixelCanvas q, double x, double y) => c.Blit(q, X(x) - q.Width / 2, YY(y) - q.Height); void Mid(PixelCanvas q, double x, double y) => c.Blit(q, X(x) - q.Width / 2, YY(y) - q.Height / 2);
            if (kind == 0) { Band(v - 11, 12, 1); Press(v - 5, 2); Press(v + .5, 1); Press(v + 6, 0); Mid(F("record_roll", 1, 56), v + 3.3, .85); }
            if (kind == 1) { Ground(v - 11, 5); Ground(v + 5, 4); foreach (var (x, y) in new[] { (.6, .8), (3.2, 1.7) }) { foreach (double g in new[] { -1.1, 1.1 }) for (double h = y + .3; h < 11; h += .42) Mid(s["link"], v + x + g, h); c.Blit(s["tray"], X(v + x) - 48, YY(y) - Lift); } At(s["wall_low"], v - 4, 0); At(s["wall_high"], v + 8.3, 0); for (int k = 0; k < 4; k++) { Mid(F("record_fall", k * 2 + 1, 56), v - 7 + k * 4.4, 7.6 - k * 1.5); if (k == 0 || k == 3) c.Blit(F("drop_mark", k / 3, 48), X(v - 7 + k * 4.4) - 24, Floor); } }
            if (kind == 2) { Band(v - 11, 7, 3); Ground(v + 3.5, 4); At(s["duct"], v + 7, 0); Mid(F("record_roll", 5, 56), v + 1.4, .85); c.Blit(F("closer", 2, 288), X(v - 10) - 60, 0); Him(root, c, X(v - 5.2) + 40, Floor); }
            if (run != null) c.Blit(run, X(v - (kind == 0 ? 2.4 : kind == 1 ? 1.9 : -.4)) - 96, (kind == 1 ? YY(0) : Floor) - run.Height + 8); return PassageTunnels.Cut(c, 0, 24, 640, 360);
        }
        foreach (var (n, v, k) in new[] { ("a", 40.0, 0), ("b", 84, 1), ("c", 131, 2) }) { var p = View(v, k); p.SavePng(Path.Combine(prev, $"main_plant_{n}.png")); p.Upscale(2).SavePng(Path.Combine(prev, $"main_plant_{n}@2x.png")); }
        var sheet = new PixelCanvas(900, 520); sheet.Fill(Haze); int at = 6; foreach (string n in new[] { "press_head", "press_mark", "wall_low", "wall_high", "duct" }) { sheet.Blit(s[n], at, 6); at += s[n].Width + 6; } at = 6; foreach (string n in new[] { "record_fall", "record_roll" }) { sheet.Blit(s[n], at, 124); at += 450; } sheet.Blit(s["belt_left"], 6, 186); sheet.Blit(s["belt_mid"], 6, 272); sheet.Blit(s["floor"], 530, 186); sheet.Blit(s["tray"], 800, 186); sheet.Blit(s["press_burst"], 6, 360); sheet.Blit(s["rubble"], 530, 280); sheet.Blit(s["dust"], 6, 436); sheet.Blit(s["debris"], 400, 440); sheet.SavePng(Path.Combine(prev, "sheet_main_plant.png"));
    }
    static void Him(string root, PixelCanvas c, int x, int y) { var a = EmoRun.Actor(root, "mantis/mantis_idle.png", 256, 0); if (a != null) c.Blit(a, x - 128, y - a.Height + 8); else Mantis(c, Pose.Watch, x, y, 100, Real); }
    static PixelCanvas Also(this PixelCanvas c, Action<PixelCanvas> f) { f(c); return c; }
}

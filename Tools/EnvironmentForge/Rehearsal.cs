using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>Tutorial: an old basement rehearsal room at night. Brick, egg-crate foam, patched carpets, and a tape deck that runs the show. Loose pieces and card art are in RehearsalPieces.cs.</summary>
public static partial class Rehearsal
{
    static readonly Rgba[] Brick = Ramp("0F1319 191822 231E2A 2E2632 3C2E3A");
    static readonly Rgba[] FoamA = Ramp("0C181D 11252A 173237 1F4145"), FoamB = Ramp("140F19 211826 2E2030 3C293A");
    static readonly Rgba[] Teal = Ramp("0A171C 0E2126 142E31 1D4243 2C5E5B");
    static readonly Rgba[] Wood = Ramp("120F18 21161F 35202A 503038 744A40");
    static readonly Rgba[] Red = Ramp("1E0E20 3B1431 621B45 922456 C93A72");
    static readonly Rgba[] Cab = Ramp("0C1218 141D24 1C2930 2C404A");
    static readonly Rgba[] Steel = Ramp("131E25 22323A 37505A 5F8086 A3BDB8");
    static readonly Rgba[] Stone = Ramp("0D171D 15242A 20343A 30494D 48686A");
    static readonly Rgba[] Warm = Ramp("3A1E28 6B3530 A9582F DE8A35 F7BC52 FCE3A0");
    static readonly Rgba Gold = CorePalette.Gold, Mag = CorePalette.Magenta, Cream = CorePalette.Cream, Ink = CorePalette.Ink, OldGold = Rgba.Hex("A06A2C"), Shade = Rgba.Hex("0E1A20");

    const double Width = 30, DeckX = 2.6, GateX = 28.4, DrumX = 15, FanX = 19.6;
    /// <summary>Openings in the wall, in world units: left, bottom, right, top.</summary>
    static readonly (double l, double b, double r, double t)[] Windows = { (7.2, 6.25, 10.4, 7.75), (21.6, 6.25, 24.8, 7.75) };
    static readonly (double l, double b, double r, double t) Booth = (12.4, 4.35, 17.6, 6.05);
    static Rgba Dim(string hex, double k = .45) => Rgba.Lerp(C(hex), Shade, k);

    public static Location Build(string root)
    {
        var L = new Location(root, "tutorial_room", "Rehearsal Room", Width);
        L.Layer("far", .5, -80, Far(L)); L.Layer("near", 0, -40, Near(L)); L.Layer("ground", 0, -5, Ground(L), -2.5); L.Layer("foreground", -.25, 50, Foreground(L));
        L.Save("tape_deck.png", TapeDeck()); L.Save("lava_lamp.png", LavaLamp()); L.Save("ceiling_fan.png", Fan()); L.Save("neon.png", Neon()); L.Save("gate.png", Shutter(false)); L.Save("gate_idle.png", Shutter(true));
        L.Prop("deck", "tape_deck.png", DeckX, 0, -20, 8, 8);
        L.Prop("lava_lamp", "lava_lamp.png", 5.7, 0, -21, 8, 6);
        L.Prop("ceiling_fan", "ceiling_fan.png", FanX, 8.45, -25, 8, 10, "top-center");
        L.Prop("neon", "neon.png", DrumX, 6.35, -26, 8, 5);
        L.Prop("gate", "gate.png", GateX, 0, -20, 12, 14, loop: false, autoplay: false, interact: "arena", idle: "gate_idle.png");
        L.Platform("floor", 0, 0, Width, null);
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(21, 0), ["bossStage"] = new(21, 3), ["dummy"] = new(18, 0), ["gate"] = new(GateX, 0), ["gateTrigger"] = new(27, 0), ["exit"] = new(2, 0) };
        L.Light(DeckX, 3.4, "#F7BC52", 4.5, .7); L.Light(5.7, 1.2, "#F0227A", 2, .4); L.Light(11.2, 4.4, "#F2A03C", 3.5, .5); L.Light(DrumX, 6.9, "#F0227A", 4, .5); L.Light(FanX, 7.2, "#F7BC52", 5, .55); L.Light(GateX, 4.9, "#F2B134", 3.5, .5);
        Pieces(L); L.WriteJson(); return L;
    }

    /// <summary>Behind the glass: the street at the height of the high windows, the control booth below it.</summary>
    static PixelCanvas Far(Location L)
    {
        var c = L.NewLayer(.5); int Y(double v) => Location.Y(v); int w = c.Width, street = Y(6.15), kerb = Y(6.62);
        // Night street seen from below: houses, a lamp every six units, a parked car.
        c.Shade(0, 0, w, street, (x, y) => Pick(Ramp("0F2029 16303A 26394A 3A3A52"), .2 + (y - 60) / 90.0, x, y, .8));
        for (int k = 0; k < 14; k++)
        {
            int x = k * 68 - 12, h = 78 + (int)(Hash(k, 1, 5) * 26); c.Rect(x, Y(6.6) - h, 60, h, C(k % 2 == 0 ? "11222B" : "162530")); c.Rect(x, Y(6.6) - h, 60, 1, C("24404A"));
            for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) { var q = Hash(k * 7 + i, j, 8) > .72 ? C("B4743A") : Hash(k * 7 + i, j, 8) > .6 ? C("6E4A3E") : C("0C1920"); c.Rect(x + 7 + i * 13, Y(6.6) - h + 8 + j * 20, 7, 11, q); c.Rect(x + 10 + i * 13, Y(6.6) - h + 8 + j * 20, 1, 11, C("11222B")); }
        }
        for (int x = 96; x < w; x += 186)
        {
            Glow(c, x, Y(7.55), 70, 60, C("F2B65A"), .7); c.Rect(x - 1, Y(7.5), 3, kerb - Y(7.5), C("0B141A")); c.Rect(x - 6, Y(7.62), 13, 3, C("0B141A")); c.Ellipse(new(x + .5, Y(7.52)), 5, 4, C("FCE3A0"));
            int a = x + 74; c.Poly(new Pt[] { new(a - 30, kerb - 4), new(a - 30, kerb - 14), new(a - 18, kerb - 16), new(a - 9, kerb - 25), new(a + 14, kerb - 25), new(a + 24, kerb - 15), new(a + 34, kerb - 13), new(a + 34, kerb - 4) }, C("4A2348")); c.Rect(a - 29, kerb - 14, 62, 1, C("8A3C68"));
            c.Poly(new Pt[] { new(a - 13, kerb - 16), new(a - 7, kerb - 23), new(a + 12, kerb - 23), new(a + 19, kerb - 16) }, C("1C3A44")); foreach (int o in new[] { -17, 21 }) { c.Ellipse(new(a + o, kerb - 4), 6, 6, C("080F14")); c.Ellipse(new(a + o, kerb - 4), 2.5, 2.5, C("5F8086")); }
        }
        c.Rect(0, kerb, w, 3, C("3A5058")); c.Rect(0, kerb + 3, w, street - kerb, C("0F1C23"));
        // Control booth: amber wood, tape boxes, a desk of faders, monitors.
        int t = street, b = Y(4.2);
        c.Shade(0, t, w, b, (x, y) => x % 14 == 0 ? C("33202A") : Pick(Ramp("33202A 4C2E30 6B4034 875436"), .85 - Math.Abs((x % 160) - 80) / 110.0 - Math.Abs(y - t - 22) / 90.0, x, y, .7));
        for (int k = 0; k < 6; k++)
        {
            int x = k * 160; c.Rect(x + 8, t + 23, 62, 2, C("8A5A3A")); for (int i = 0; i < 14; i++) { int h = 13 + (int)(Hash(i, k, 3) * 4); c.Rect(x + 10 + i * 4, t + 23 - h, 3, h, C(new[] { "7A2C50", "2C5A58", "A06A2C", "B79A78", "4A2348" }[(int)(Hash(i, k, 4) * 5)])); }
            c.Rect(x + 92, t + 6, 44, 24, C("16242B")); c.Rect(x + 92, t + 6, 44, 1, C("5F8086")); foreach (int o in new[] { 103, 125 }) { c.Ellipse(new(x + o, t + 17), 8, 8, C("8D6A46")); c.Ellipse(new(x + o, t + 17), 3, 3, C("16242B")); }
            c.Ellipse(new(x + 80, t + 5), 7, 5, C("FCE3A0")); c.Rect(x + 72, t, 17, 5, C("A9582F"));
        }
        c.Rect(0, b - 21, w, 22, C("141F27")); c.Rect(0, b - 21, w, 1, C("6E8A88")); for (int x = 4; x < w; x += 6) { c.Rect(x, b - 18, 1, 9, C("0A1116")); c.Rect(x - 1, b - 17 + (int)(Hash(x, 1, 6) * 6), 3, 2, C(x % 18 == 4 ? "C93A72" : "B9A98C")); }
        return c;
    }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int X(double v) => Location.X(v); int Y(double v) => Location.Y(v); int floor = Y(0), wide = c.Width;
        // Brick, calm behind the fighters and a little livelier above them.
        c.Shade(0, 0, wide, floor, (x, y) =>
        {
            int row = y / 8, bx = (x + row % 2 * 8) / 16, ix = (x + row % 2 * 8) % 16, iy = y % 8; if (ix == 0 || iy == 0) return Brick[0];
            double lane = y > Y(4) ? .62 : 1, v = (.36 + (Hash(bx, row, 3) - .5) * .5) * lane + (iy == 1 ? .16 * lane : 0); return Pick(Brick, v, x, y, 0);
        });
        // Damp plaster that never got finished.
        void Plaster(double wx, double wy, double rx, double ry, int seed) => c.Shade(X(wx - rx), Y(wy + ry), X(wx + rx), Y(wy - ry), (x, y) => { double u = (x - X(wx)) / (rx * 32), v = (y - Y(wy)) / (ry * 32), d = Math.Sqrt(u * u + v * v) + (Fbm(x / 13.0, y / 11.0, seed, 3) - .5) * .9; return d > .8 ? Rgba.Clear : d > .74 ? C("0D151B") : Pick(Ramp("1A2A30 203238 283C42"), Fbm(x / 18.0, y / 14.0, seed + 5, 2), x, y, 0); });
        Plaster(6.3, 5.0, 1.0, .9, 11); Plaster(25.2, 5.2, 1.0, 1.0, 14); Plaster(19.6, 6.9, 1.5, .8, 17);
        Foam(c, X(6.5), Y(4.35), 4, 1); Foam(c, X(10.5), Y(4.35), 9, 1); Foam(c, X(19.5), Y(4.35), 5, 1); foreach (double f in new[] { 10.5, 17.75 }) Foam(c, X(f), Y(6.35), 1, 1, 56);
        // Wood panels along the floor.
        c.Rect(0, Y(1.35), wide, floor - Y(1.35), C("1B141D")); c.Rect(0, Y(1.35), wide, 1, C("4A3038")); c.Rect(0, Y(1.35) + 1, wide, 2, C("2C1E27")); for (int x = 6; x < wide; x += 24) { c.Rect(x, Y(1.35) + 6, 18, 28, C("140F18")); c.Rect(x, Y(1.35) + 34, 18, 1, C("2C1E27")); }
        Openings(c, X, Y); Ceiling(c, X, Y); Corner(c, X, Y); Middle(c, X, Y); Drums(c, X(DrumX), floor); Right(c, X, Y);
        // Lamps last, so they lie over everything.
        Glow(c, X(DeckX), Y(5.1), 150, 96, C("F2A03C"), .62); Glow(c, X(11.35), Y(4.1), 62, 70, C("F2A03C"), .55); Glow(c, X(DrumX), Y(6.9), 150, 60, Mag, .42); Glow(c, X(FanX), Y(7.3), 110, 74, C("F2A03C"), .5); Glow(c, X(GateX), Y(5.4), 110, 80, C("F2A03C"), .55); Glow(c, X(5.7), Y(1.1), 44, 44, Mag, .3); Glow(c, X(25.65), Y(6.0), 80, 70, C("F2A03C"), .35);
        return c;
    }

    /// <summary>Egg-crate foam in tiles of two units, teal and plum by turns. bottom row stops at the panels.</summary>
    static void Foam(PixelCanvas c, int x0, int y0, int nx, int ny, int h = 96)
    {
        c.Shade(x0, y0, x0 + nx * 32 - 1, y0 + h * ny - 1, (x, y) =>
        {
            int lx = x - x0, ly = y - y0, tile = lx / 32 + ly / 32; if (lx % 32 == 0 || ly % 32 == 0) return Teal[0]; var m = tile % 2 == 0 ? FoamA : FoamB; int u = (lx % 32 - 1) % 8, v = (ly % 32 - 1) % 8; if (lx % 32 == 31 || ly % 32 == 31) return m[0];
            int d = Math.Abs(u - 3) + Math.Abs(v - 3); return d <= 1 ? (v < 3 || u < 3 ? m[3] : m[2]) : d <= 3 ? (v < 3 ? m[2] : m[1]) : d == 4 ? m[1] : m[0];
        });
    }

    static void Openings(PixelCanvas c, Func<double, int> X, Func<double, int> Y)
    {
        void Cut(int x, int y, int w, int h) { for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) c.Erase(i, j); }
        // High windows: iron frame, street light falling in.
        foreach (var (l, b, r, t) in Windows)
        {
            int x = X(l), y = Y(t), w = X(r) - x, h = Y(b) - y;
            c.Shade(x - 60, y + h, x + w + 10, Y(2.6), (i, j) => { double s = (j - y) * .42, u = i - x + s; if (u < 4 || u > w - 4 || (int)(u * 3 / w) != (int)((u - 4) * 3 / w)) return Rgba.Clear; double k = 1 - (j - y - h) / (double)(Y(2.6) - y - h); return C("D8C07A").WithAlpha((byte)(k > .66 ? 30 : k > .33 ? 20 : 10)); });
            c.Rect(x - 6, y - 6, w + 12, h + 12, Wood[1]); c.Rect(x - 6, y - 6, w + 12, 1, Wood[3]); c.Rect(x - 8, y + h + 3, w + 16, 5, Wood[2]); c.Rect(x - 8, y + h + 3, w + 16, 1, C("8A6A4A")); Cut(x, y, w, h);
            for (int k = 1; k < 3; k++) c.Rect(x + w * k / 3 - 2, y, 4, h, Ink); c.Rect(x, y + h / 2, w, 2, Ink); c.Rect(x, y, w, 2, Ink);
            for (int k = 0; k < 2; k++) for (int j = 0; j < h; j++) { int i = x + 14 + k * 5 + h - j; c.Set(i, y + j, C("BFE0D8").WithAlpha(38)); if (k == 0) c.Set(i + 1, y + j, C("BFE0D8").WithAlpha(38)); }
        }
        // Booth glass in a padded frame.
        {
            int x = X(Booth.l), y = Y(Booth.t), w = X(Booth.r) - x, h = Y(Booth.b) - y; c.Rect(x - 7, y - 7, w + 14, h + 14, Wood[1]); c.Rect(x - 7, y - 7, w + 14, 2, Wood[3]); c.Rect(x - 7, y + h + 5, w + 14, 2, Wood[0]); c.Rect(x - 2, y - 2, w + 4, h + 4, Ink); Cut(x, y, w, h);
            c.Rect(x + w / 2 - 2, y, 4, h, Wood[1]); c.Rect(x + w / 2 - 2, y, 1, h, Wood[3]);
            foreach (int o in new[] { 24, 36, 112 }) for (int j = 0; j < h; j++) for (int k = 0; k < (o == 36 ? 2 : 6); k++) { int i = x + o + k + (h - j) / 2; if (Math.Abs(i - x - w / 2) > 2) c.Set(i, y + j, C("9FD0C8").WithAlpha(30)); }
        }
    }

    /// <summary>Joists, a duct with straps, pipes, cables and two old dome lamps.</summary>
    static void Ceiling(PixelCanvas c, Func<double, int> X, Func<double, int> Y)
    {
        int w = c.Width, t = Y(8.45); c.Rect(0, 0, w, t, C("0B141A"));
        for (int x = 10; x < w; x += 46) { c.Rect(x, 0, 13, t, C("1D1820")); c.Rect(x, 0, 2, t, C("33252C")); c.Rect(x + 11, 0, 2, t, C("120F16")); }
        c.Rect(0, t, w, 6, C("2C2028")); c.Rect(0, t, w, 1, C("503A3C")); c.Rect(0, t + 6, w, 3, C("0C1116"));
        // Duct
        int d = Y(9.45); c.Shade(X(8), d, w, d + 19, (x, y) => (x - X(8)) % 70 < 2 ? C("38505A") : (x - X(8)) % 70 == 2 ? C("0F181E") : Pick(Ramp("111B21 18262D 22343B 2E464C"), 1 - (y - d) / 17.0, x, y, 0));
        // Pipe with drops
        c.Rect(0, t + 13, X(12), 4, C("22343B")); c.Rect(0, t + 13, X(12), 1, C("3F5C60")); c.Rect(X(11.8), t + 10, 7, 10, C("2E464C")); c.Rect(X(12), 0, 4, t + 14, C("22343B")); for (int x = 40; x < X(12); x += 96) { c.Rect(x, t + 6, 3, 12, C("3F5C60")); }
        // Cables sag from joist to joist
        void Sag(double a, double b, double y, int sag, Rgba q) { for (int i = 0; i <= 80; i++) { double u = i / 80.0; int px = X(a + (b - a) * u), py = Y(y) + (int)(sag * 4 * u * (1 - u)); c.Rect(px, py, (int)((b - a) * 32 / 80) + 2, 1, q); } }
        Sag(4.6, 7.4, 8.3, 22, C("0A1015")); Sag(10.6, 14.2, 8.3, 14, C("0A1015")); Sag(14.2, 18.4, 8.3, 20, C("5A1F42")); Sag(20.8, 26, 8.3, 14, C("0A1015")); Sag(18.4, 22, 8.3, 10, C("3A4A40"));
        foreach (double lx in new[] { DeckX, 25.65 }) { int x = X(lx), y = Y(6.95); c.Rect(x, t + 6, 1, y - t - 6, Ink); c.Rect(x - 3, y - 4, 7, 4, OldGold); for (int j = 0; j < 12; j++) { int hw = 5 + (int)(12 * Math.Sin(Math.Min(1, j / 9.0) * Math.PI / 2)); for (int i = -hw; i <= hw; i++) c.Set(x + i, y + j, j > 9 ? Warm[2] : i < -hw + 3 ? Warm[4] : i > hw - 5 ? Warm[1] : Warm[2]); } c.Rect(x - 14, y + 12, 29, 2, Warm[5]); c.Rect(x - 8, y + 14, 17, 2, Warm[4]); }
    }

    /// <summary>Tape corner: shelves of boxed tapes over the deck.</summary>
    static void Corner(PixelCanvas c, Func<double, int> X, Func<double, int> Y)
    {
        int l = X(.35), r = X(5.0); c.Shade(l, Y(6.4), r, Y(1.35) - 1, (x, y) => (x - l) % 12 == 0 ? Wood[0] : (x - l) % 12 == 1 ? C("3A242C") : Fbm(x / 3.0, y / 40.0, 21, 2) > .55 ? C("30202A") : C("291B25"));
        c.Rect(l, Y(6.4), r - l, 3, Wood[3]); c.Rect(l, Y(6.4), r - l, 1, Wood[4]); c.Rect(r, Y(6.4), 4, Y(0) - Y(6.4), Wood[1]); c.Rect(r, Y(6.4), 1, Y(0) - Y(6.4), Wood[3]);
        string[] cols = { "7A2C50", "2C5A58", "9A6A34", "B79A78", "4A2348", "2B3F52", "A8542F" };
        void Shelf(double y, int seed)
        {
            int f = Y(y); c.Rect(l + 8, f - 27, r - l - 14, 27, C("150F18")); int x = l + 10;
            while (x < r - 14) { double q = Hash(x, seed, 1); if (q > .9) { x += 7; continue; } int bw = 5 + (int)(Hash(x, seed, 2) * 3), h = 20 + (int)(Hash(x, seed, 5) * 4); var m = C(cols[(int)(Hash(x, seed, 3) * cols.Length)]); m = Rgba.Lerp(m, Shade, .2); c.Rect(x, f - h, bw, h, m); c.Rect(x, f - h, 1, h, Rgba.Lerp(m, Cream, .25)); c.Rect(x + 1, f - h + 4, bw - 2, 6, Rgba.Lerp(m, Cream, .5)); c.Rect(x + 2, f - 5, bw - 4, 2, Rgba.Lerp(m, Ink, .5)); x += bw + 1; }
            c.Rect(l + 5, f, r - l - 8, 4, Wood[3]); c.Rect(l + 5, f, r - l - 8, 1, C("A87848")); c.Rect(l + 5, f + 4, r - l - 8, 1, Ink); foreach (int b in new[] { l + 16, r - 20 }) c.Rect(b, f + 4, 3, 6, OldGold);
        }
        Shelf(5.15, 2); Shelf(4.05, 5);
        // Pier at the left end.
        c.Shade(0, Y(8.3), l - 1, Y(0), (x, y) => { double n = Rock(x + 400, y, 22, 61, .6); return x > l - 3 ? Teal[4] : n < 0 ? Teal[0] : Pick(Teal, n * .6, x, y, 0); });
    }

    static void Middle(PixelCanvas c, Func<double, int> X, Func<double, int> Y)
    {
        int f = Y(0);
        Poster(c, X(7.35), Y(5.95), 0); Poster(c, X(9.0), Y(5.75), 1);
        // Electric piano on thin legs with a stack of sheets.
        int x = X(6.9), y = Y(1.75); c.Rect(x, y, 98, 13, Dim("503038", .4)); c.Rect(x, y, 98, 1, Dim("A87848", .35)); c.Rect(x, y - 7, 98, 7, Dim("35202A", .3)); c.Rect(x, y - 7, 98, 1, Dim("744A40", .3)); c.Rect(x + 4, y + 4, 90, 5, Dim("B9A98C", .5)); for (int k = 0; k < 90; k += 4) { c.Rect(x + 4 + k, y + 4, 1, 5, Dim("503038", .6)); if (k / 4 % 7 is not (2 or 6)) c.Rect(x + 6 + k, y + 4, 2, 3, C("0E151B")); }
        foreach (int o in new[] { 5, 90 }) { c.Limb(new(x + o, y + 13), new(x + o + (o < 50 ? -5 : 5), f - 1), 1.4, 1, Dim("5F8086", .5)); } c.Rect(x + 34, y - 18, 24, 11, Dim("F3E3C3", .62)); c.Rect(x + 36, y - 15, 8, 1, Dim("4A2348", .4)); c.Rect(x + 36, y - 12, 8, 1, Dim("4A2348", .4)); c.Rect(x + 46, y - 18, 1, 11, Dim("503038", .4)); c.Rect(x + 48, y - 14, 7, 1, Dim("4A2348", .4));
        c.Rect(x + 33, f - 16, 34, 5, Dim("922456", .5)); c.Rect(x + 33, f - 16, 34, 1, Dim("C93A72", .5)); c.Rect(x + 37, f - 11, 2, 11, Dim("5F8086", .6)); c.Rect(x + 61, f - 11, 2, 11, Dim("5F8086", .6));
        // Arc lamp bending over the drums' edge.
        int a = X(10.5); c.Rect(a - 7, f - 4, 15, 4, C("1B2830")); c.Rect(a - 7, f - 4, 15, 1, C("4A5C60")); c.Rect(a, Y(4.0), 2, f - 4 - Y(4.0), C("3A3A3C")); c.Rect(a, Y(4.0), 1, f - 4 - Y(4.0), C("6A5438")); for (int i = 0; i <= 40; i++) { double u = i / 40.0 * Math.PI; c.Rect(a + (int)(13 - 13 * Math.Cos(u)), Y(4.0) - (int)(13 * Math.Sin(u)), 2, 2, C("8A6430")); }
        int dx = a + 27, dy = Y(4.0); for (int j = 0; j < 9; j++) { int hw = 3 + j; c.Rect(dx - hw, dy + j, hw * 2 + 1, 1, j < 7 ? Warm[2] : Warm[1]); c.Rect(dx - hw, dy + j, 2, 1, Warm[3]); } c.Rect(dx - 9, dy + 9, 19, 2, Warm[4]);
        // Amps either side of the kit.
        Amp(c, X(11.5), f, 52, 44, new[] { 16.0 }, "3C9488"); Amp(c, X(17.4), f, 48, 74, new[] { 14.0, 14 }, "C93A72");
    }

    /// <summary>Head on a cabinet, pushed back into the dark of the room.</summary>
    static void Amp(PixelCanvas c, int x, int f, int w, int h, double[] cones, string eye)
    {
        var t = new PixelCanvas(w + 2, h + 18); Cabinet(t, 1, 17, w, h, Cab, Dim("A06A2C", .35), Dim(eye, .5), cones); Box(t, 5, 3, w - 8, 14, Cab, 2); t.Rect(7, 6, w - 12, 5, Dim("B08038", .55)); for (int k = 9; k < w - 8; k += 6) t.Rect(k, 7, 2, 2, C("10181D")); t.Set(w - 8, 13, C("E08A3A")); t.Rect(w / 2 - 6, 1, 14, 2, Cab[3]); c.Blit(t, x, f - h - 17);
    }

    /// <summary>Nobody real: a dancer, a boot, a microphone, an eye in a record. The lines under them are only lines.</summary>
    static void Poster(PixelCanvas c, int x, int y, int kind)
    {
        const int W = 42, H = 58; var bg = C(new[] { "8A4A30", "234A4C", "6A2246", "7A5A2C" }[kind]); var hi = C(new[] { "C98A3C", "3C8A80", "C04A78", "C99A48" }[kind]); var dk = C(new[] { "2E1626", "10222A", "28101F", "2E1C1E" }[kind]); int cx = x + W / 2, cy = y + 24;
        c.Rect(x + 2, y + 2, W, H, C("0D1218")); c.Shade(x, y, x + W - 1, y + H - 1, (i, j) =>
        {
            if (i == x || j == y) return Rgba.Lerp(hi, Cream, .25); double dx = i + .5 - cx, dy = j + .5 - cy, d = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx); if (j > y + 46) return dk;
            return kind switch { 0 => (int)Math.Floor(a / Tau * 16 + 16) % 2 == 0 ? hi : bg, 1 => (int)(d / 5) % 2 == 0 ? bg : hi, 2 => (i - x + j - y) / 6 % 2 == 0 ? bg : Rgba.Lerp(bg, hi, .35), _ => d < 17 ? (int)d % 4 == 0 ? hi : dk : bg };
        });
        foreach (var (o, w) in new[] { (0, 28), (5, 18) }) c.Rect(cx - w / 2, y + 49 + o, w, 2, o == 0 ? hi : bg);
        switch (kind)
        {
            case 0: c.Ellipse(new(cx + .5, cy - 5), 11, 10, dk); c.Rect(cx - 3, cy + 3, 7, 8, dk); c.Poly(new Pt[] { new(cx - 13, y + 46), new(cx - 8, cy + 10), new(cx + 9, cy + 10), new(cx + 14, y + 46) }, dk); c.Rect(cx - 6, cy - 3, 5, 4, C("E8B050")); c.Rect(cx + 2, cy - 3, 5, 4, C("E8B050")); c.Rect(cx - 1, cy - 2, 3, 1, C("E8B050")); break;
            case 1: c.Poly(new Pt[] { new(cx - 8, y + 4), new(cx + 4, y + 4), new(cx + 5, y + 28), new(cx + 15, y + 34), new(cx + 15, y + 38), new(cx - 8, y + 38) }, C("C04A78")); c.Rect(cx - 9, y + 38, 25, 4, dk); c.Rect(cx - 9, y + 38, 9, 8, dk); c.Rect(cx - 7, y + 5, 2, 30, C("E88AA8")); break;
            case 2: c.Limb(new(cx + 1, cy + 1), new(cx - 9, y + 45), 3.4, 2, dk); c.Ellipse(new(cx + 4, cy - 6), 8, 8, (u, v) => ((int)(u * 8 + 20) + (int)(v * 8 + 20)) % 3 == 0 ? dk : C("D8A24C")); c.Rect(cx - 4, cy, 11, 3, C("E8C070")); break;
            default: c.Ellipse(new(cx, cy), 11, 6, C("E3CFA0")); c.Ellipse(new(cx, cy), 5, 5, C("2C6A66")); c.Ellipse(new(cx, cy), 2, 2, dk); break;
        }
        c.Rect(cx - 5, y - 2, 11, 4, C("8F8468"));
    }

    static void Drums(PixelCanvas c, int cx, int f)
    {
        var shell = Ramp("1A0F1F 2C1428 431B38 5E2648"); Rgba hoop = Dim("C98C45", .42), skin = Dim("B9A98C", .55), rod = Dim("5F8086", .5), brass = Dim("D09A4A", .35);
        c.Rect(cx - 74, f - 9, 148, 9, C("161F26")); c.Rect(cx - 74, f - 9, 148, 1, C("5A4238")); for (int x = cx - 68; x < cx + 70; x += 17) c.Rect(x, f - 6, 11, 4, C("0E151B")); int g = f - 9;
        void Stand(int x, int top) { c.Rect(x, top, 1, g - top, rod); c.Line(new(x, g - 14), new(x - 8, g - 1), rod); c.Line(new(x, g - 14), new(x + 8, g - 1), rod); }
        void Cymbal(int x, int y, double tilt, double r) { c.Ellipse(new(x + .5, y), r, 2.4, (u, v) => v < 0 ? brass : Rgba.Lerp(brass, Ink, .4), tilt); c.Rect(x - 1, y - 4, 3, 3, brass); }
        Stand(cx - 48, g - 74); Stand(cx + 50, g - 78); Stand(cx - 62, g - 42);
        void Drum(int x, int y, int w, int h, Rgba top) { c.Shade(x, y, x + w - 1, y + h - 1, (i, j) => { double u = (i - x + .5) / w; return Hash(i, j, 9) > .95 ? Rgba.Lerp(shell[3], Cream, .2) : u < .15 ? shell[3] : u > .75 ? shell[0] : u < .45 ? shell[2] : shell[1]; }); c.Rect(x - 1, y - 2, w + 2, 3, hoop); c.Rect(x, y - 3, w, 1, top); c.Rect(x - 1, y + h - 2, w + 2, 2, hoop); for (int k = 4; k < w; k += 8) c.Rect(x + k, y + 2, 1, h - 5, rod); }
        Drum(cx + 28, g - 32, 30, 26, skin); foreach (int o in new[] { 30, 55 }) c.Rect(cx + o, g - 6, 1, 6, rod); Drum(cx - 52, g - 33, 27, 11, skin); c.Rect(cx - 39, g - 22, 1, 22, rod); c.Line(new(cx - 39, g - 10), new(cx - 47, g - 1), rod); c.Line(new(cx - 39, g - 10), new(cx - 31, g - 1), rod);
        Drum(cx - 25, g - 65, 23, 18, skin); Drum(cx + 3, g - 65, 25, 19, skin);
        // Bass drum: a sun on the skin
        c.Ellipse(new(cx, g - 25), 25, 25, hoop); c.Ellipse(new(cx, g - 25), 23, 23, shell[0]); c.Ellipse(new(cx, g - 25), 21.5, 21.5, (u, v) => { double d = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u); return d < .34 ? Dim("C93A72", .5) : d < .42 ? shell[0] : d < .8 && (int)Math.Floor(a / Tau * 20 + 20) % 2 == 0 ? Dim("C98C45", .55) : d > .93 ? shell[1] : Dim("6B4A40", .5); });
        for (int k = 0; k < 8; k++) { double a = k * Tau / 8 + .4; c.Rect((int)(cx + Math.Cos(a) * 24) - 1, (int)(g - 25 + Math.Sin(a) * 24) - 1, 2, 3, rod); } c.Line(new(cx - 20, g - 8), new(cx - 27, g), rod); c.Line(new(cx + 20, g - 8), new(cx + 27, g), rod);
        Cymbal(cx - 48, g - 75, -9, 19); Cymbal(cx + 50, g - 79, 11, 21); Cymbal(cx - 62, g - 44, 0, 12); Cymbal(cx - 62, g - 41, 0, 12);
    }

    static void Right(PixelCanvas c, Func<double, int> X, Func<double, int> Y)
    {
        int f = Y(0);
        Poster(c, X(20.0), Y(6.2), 2); Poster(c, X(24.7), Y(6.1), 3);
        // Three instruments on the wall, over the amp wall.
        void Guitar(double wx, double wy, Rgba body, Rgba lit, bool bass) { int x = X(wx), y = Y(wy); c.Rect(x - 3, y - 2, 8, 3, OldGold); c.Rect(x - 2, y, 5, 8, Wood[1]); for (int k = 0; k < 3; k++) { c.Set(x - 3, y + 1 + k * 3, C("8A9A90")); c.Set(x + 3, y + 1 + k * 3, C("8A9A90")); } int n = bass ? 34 : 27; c.Rect(x - 1, y + 8, 3, n, Dim("744A40", .2)); for (int k = 0; k < n; k += 4) c.Rect(x - 1, y + 8 + k, 3, 1, Dim("A3BDB8", .5)); int b = y + 8 + n; c.Ellipse(new(x + .5, b + 3), 8, 6, body); c.Ellipse(new(x + .5, b + 13), 10.5, 8.5, body); c.Ellipse(new(x - 3, b + 2), 4, 3, lit); c.Rect(x - 1, b - 2, 3, 6, Dim("744A40", .2)); c.Ellipse(new(x + 1.5, b + 9), 4, 5, Dim("E3E3C6", .5)); c.Rect(x - 2, b + 8, 6, 1, Ink); c.Rect(x - 2, b + 14, 6, 2, C("5F6A68")); c.Rect(x, y + 3, 1, n + 18, Dim("A3BDB8", .35)); }
        Guitar(22.1, 6.0, Dim("A8542F", .3), Dim("E2622B", .25), false); Guitar(23.2, 6.05, Dim("1F5A57", .25), Dim("35B5A2", .35), true); Guitar(24.05, 5.95, Dim("7A2450", .25), Dim("C93A72", .3), false);
        Amp(c, X(19.9), f, 58, 48, new[] { 9.0, 9 }, "D89A3C"); Amp(c, X(22.0), f, 50, 70, new[] { 13.0, 13 }, "3C9488");
        // Crates of leads by the shutter.
        int x0 = X(24.2); c.Rect(x0, f - 24, 44, 24, Dim("503038", .35)); for (int k = 0; k < 3; k++) { c.Rect(x0, f - 24 + k * 8, 44, 1, Dim("A87848", .5)); c.Rect(x0, f - 18 + k * 8, 44, 2, C("120F18")); } for (int k = 0; k < 4; k++) c.Ellipse(new(x0 + 8 + k * 9, f - 25), 6, 5, (u, v) => u * u + v * v < .35 ? C("120F18") : Dim(k % 2 == 0 ? "922456" : "2C5E5B", .4)); c.Rect(x0, f - 23, 44, 5, Dim("503038", .35));
    }

    /// <summary>Carpets laid over carpets, then boards, a strip of patch sockets and old blocks.</summary>
    static PixelCanvas Ground(Location L)
    {
        var c = new PixelCanvas(L.NewLayer(0).Width, 80); int X(double v) => Location.X(v);
        c.Shade(0, 0, c.Width, 79, (x, y) =>
        {
            if (y < 2) return y == 0 ? C("D9AE68") : C("A8743C");
            if (y < 12) { int k = x % 40; return k == 0 ? Wood[0] : y == 2 ? Wood[4] : y > 9 ? Wood[1] : Fbm(x / 26.0, y / 1.6 + x / 40 * 5, 6, 2) > .55 ? Wood[3] : Wood[2]; }
            if (y < 15) return Ink;
            if (y < 29) { int k = x % 32; return y is 15 or 28 || k is 0 or 31 ? Stone[0] : y == 16 ? Stone[3] : k < 2 || k > 29 ? Stone[1] : C("18242B"); }
            int row = (y - 29) / 17, bx = (x + row * 21) % 42, by = (y - 29) % 17; if (bx == 0 || by == 0) return Stone[0]; double fade = (y - 29) / 60.0, n = Hash((x + row * 21) / 42, row, 3) * .3 + Fbm(x / 9.0, y / 5.0, 12, 2) * .3;
            return by == 1 ? Pick(Stone, .55 - fade * .5, x, y, 0) : Pick(Stone, .2 + n - fade * .5, x, y, .4);
        });
        // Sockets with leads plugged across.
        for (int k = 0; k < c.Width / 32; k++) foreach (int o in new[] { 8, 16, 24 }) { c.Rect(k * 32 + o - 2, 20, 5, 5, C("3D5560")); c.Rect(k * 32 + o - 1, 21, 3, 3, C("070C10")); }
        foreach (var (a, n, q) in new[] { (1, 5, "7E2450"), (4, 7, "8C6230"), (9, 4, "245E5A"), (14, 8, "7E2450"), (20, 3, "8C6230"), (23, 7, "245E5A"), (31, 5, "8C6230"), (35, 8, "7E2450"), (42, 4, "245E5A"), (47, 7, "8C6230"), (53, 5, "7E2450"), (58, 7, "245E5A"), (64, 5, "8C6230"), (70, 4, "7E2450"), (74, 7, "245E5A"), (80, 6, "8C6230"), (86, 5, "7E2450") })
        { int P(int s) => s / 3 * 32 + 8 + s % 3 * 8; int x0 = P(a), x1 = P(a + n); for (int x = x0; x <= x1; x++) { double u = (x - x0) / (double)(x1 - x0); int y = 22 + (int)(5.4 * 4 * u * (1 - u)); c.Rect(x, y, 1, 2, C(q)); c.Set(x, y, Rgba.Lerp(C(q), Cream, .22)); } foreach (int x in new[] { x0, x1 }) c.Rect(x - 1, 20, 3, 4, Rgba.Lerp(C(q), Cream, .45)); }
        // Rugs: later ones lie on top.
        foreach (var (l, r, k) in new[] { (.2, 4.9, 0), (8.2, 13.6, 1), (4.3, 9.1, 2), (17.2, 23.4, 0), (12.9, 18.1, 3), (22.8, 26.2, 1) }) Rug(c, X(l), X(r), k);
        return c;
    }

    static void Rug(PixelCanvas c, int l, int r, int kind)
    {
        var m = new[] { Ramp("2E1226 501A38 742648 AC783E"), Ramp("0F2427 183A3B 25534F A88A4E"), Ramp("3E2520 653C27 86562F C49A58"), Ramp("201530 392244 542F5B A8647E") }[kind];
        c.Shade(l, 0, r - 1, 10, (x, y) =>
        {
            int e = Math.Min(x - l, r - 1 - x), k = x - l; if (y == 10) return Ink; if (e < 4) return y == 0 || y > 7 ? Rgba.Clear : (k + y / 4) % 2 == 0 ? C("C9B48A") : C("7E6A50"); if (y == 0) return Rgba.Lerp(m[3], Cream, .25); if (y == 1) return m[2]; if (y == 9) return m[0]; if (e < 7) return m[3];
            if (k > 60 && k < 78 && kind != 2) return (x + y) % 6 == 0 ? m[0] : k is 61 or 77 || y == 2 ? C("A8874E") : Rgba.Lerp(m[2], C("3C6A60"), .75); // patch
            return kind switch { 0 => Math.Abs(k % 20 - 10) + Math.Abs(y - 5) is var d && d < 2 ? m[3] : d < 6 ? m[1] : m[2], 1 => (k + (y > 5 ? y : 10 - y)) % 14 < 4 ? m[3] : m[1], 2 => k / 9 % 3 == 0 ? m[0] : k / 9 % 3 == 1 ? m[1] : m[2], _ => (k % 24 - 12) * (k % 24 - 12) + (y - 9) * (y - 9) * 2 is var q && q < 22 ? m[3] : q < 70 ? m[2] : q < 130 ? m[1] : m[0] };
        });
    }

    static PixelCanvas Foreground(Location L)
    {
        var c = L.NewLayer(-.25); var d = Ramp("060D11 0A161B 10242A"); int w = c.Width;
        // Coils of cable and case lids below the floor line, cable loops in the upper corners.
        Columns(c, x => 400 - 5 * Fbm(x / 50.0, 1, 3, 2), (x, y, q) => q < 1 ? d[2] : d[0]);
        for (int k = 0; k < 9; k++) { double x = 60 + k * 128 + Hash(k, 1, 7) * 40, r = 15 + Hash(k, 2, 7) * 9; for (int i = 0; i < 3; i++) c.Ellipse(new(x + i * 2, 404), r - i * 4, r * .6 - i * 3, i == 0 ? d[2] : i == 1 ? d[0] : d[1]); c.Ellipse(new(x + 4, 405), r - 9, r * .6 - 6, d[0]); }
        for (int k = 0; k < 4; k++) { int x = 130 + k * 262; c.Rect(x, 394, 58, 22, d[1]); c.Rect(x, 394, 58, 1, d[2]); c.Rect(x + 27, 396, 6, 4, d[2]); }
        void Loop(int x0, int x1, int y, int sag, int th) { for (int x = x0; x <= x1; x++) { double u = (x - x0) / (double)(x1 - x0); int yy = y + (int)(sag * 4 * u * (1 - u)); c.Rect(x, yy, 1, th, d[0]); c.Set(x, yy, d[2]); } }
        Loop(0, 116, 36, 20, 4); Loop(0, 74, 44, 26, 3); Loop(w - 130, w, 34, 22, 4); Loop(w - 76, w, 44, 24, 3);
        return c;
    }
}

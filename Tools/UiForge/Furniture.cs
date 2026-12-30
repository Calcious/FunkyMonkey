using ForgeCore;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;
using R = FunkyMonkey.UI.UiLayout.Jukebox;
using C = FunkyMonkey.UI.UiLayout.Closet;

namespace UiForge;

/// <summary>Wood, brass and glass shared by the two pieces of Shrine furniture that open as screens.</summary>
static class Wood
{
    public const int W = 960, H = 540, OffX = 160, OffY = 90; // the picture reaches past the 640x360 frame on odd screens
    public static readonly Rgba White = new(255, 255, 255), Shadow = Rgba.Hex("14080B");
    static readonly Rgba[] Brass = [Rgba.Hex("6B3F17"), Rgba.Hex("B87A28"), Rgba.Hex("F2B134"), Rgba.Hex("FFE3A0")];

    public static double Hash(int n) { unchecked { uint h = (uint)n * 2654435761u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; return (h & 0xFFFF) / 65535.0; } }

    /// <summary>Planks with grain. ramp runs dark to light, four tones.</summary>
    public static Rgba Plank(int x, int y, Rgba[] ramp, int width, bool across = false)
    {
        int u = across ? y : x, v = across ? x : y, board = (int)Math.Floor(u / (double)width), at = u - board * width;
        if (at == 0) return ramp[0];
        double wave = Math.Sin(v * .021 + board * 2.7) * 3 + Math.Sin(v * .06 + board) * 1.2, grain = Math.Sin((at + wave) * (1.1 + Hash(board) * .5));
        int tone = at == 1 ? 3 : grain > .72 ? 1 : 2; if (Hash(board * 31 + 7) < .4 && tone == 2) tone = 1;
        return ramp[tone];
    }

    public static Rgba Bar(double t) => Brass[t < .2 ? 1 : t < .45 ? 3 : t < .75 ? 2 : 0];

    public static void BrassFrame(PixelCanvas c, int x, int y, int w, int h)
    {
        for (int i = 0; i < 3; i++) { Rgba k = Brass[i == 0 ? 3 : i == 1 ? 2 : 0]; c.Rect(x + i, y + i, w - i * 2, 1, k); c.Rect(x + i, y + i, 1, h - i * 2, k); Rgba d = Brass[i == 0 ? 1 : i == 1 ? 2 : 0]; c.Rect(x + i, y + h - 1 - i, w - i * 2, 1, d); c.Rect(x + w - 1 - i, y + i, 1, h - i * 2, d); }
    }

    /// <summary>A lit marquee board that holds a screen's heading.</summary>
    public static void Sign(PixelCanvas c, UiRect r)
    {
        int x = r.X + OffX, y = r.Y + OffY;
        c.Rect(x + 2, y + 3, r.W, r.H, Shadow.WithAlpha(150));
        c.Shade(x, y, x + r.W - 1, y + r.H - 1, (px, py) => (py - y) < r.H / 2 ? Rgba.Hex("4A1220") : Rgba.Hex("390D18"));
        BrassFrame(c, x, y, r.W, r.H);
        for (int i = 0; i * 12 + 7 < r.W - 4; i++) foreach (int by in new[] { y + 1, y + r.H - 2 }) { int bx = x + 6 + i * 12; bool hot = i % 2 == 0; c.Ellipse(new(bx + .5, by + .5), 2.2, 2.2, hot ? Rgba.Hex("FFF3CF") : Rgba.Hex("FF9A3C")); }
    }
}

/// <summary>The Boss Select jukebox: cabinet, neon arch, records and sleeves.</summary>
static class Jukebox
{
    static readonly Rgba[] Wall = [Rgba.Hex("12070A"), Rgba.Hex("241014"), Rgba.Hex("2B1318"), Rgba.Hex("35191D")], Cabinet = [Rgba.Hex("2A0F0E"), Rgba.Hex("5A2618"), Rgba.Hex("6E3220"), Rgba.Hex("8A452B")];

    /// <summary>Pixels inside the cabinet's outline: straight sides, a round-shouldered top, a base below the screen.</summary>
    static double Depth(double x, double y)
    {
        double left = R.CabinetInset, right = 640 - R.CabinetInset, top = 2, r = R.ArchRadius, side = Math.Min(x - left, right - x);
        double cx = Math.Clamp(x, left + r, right - r); if (y >= top + r) return Math.Min(side, 372 - y);
        return cx == x ? y - top : r - Math.Sqrt((x - cx) * (x - cx) + (y - top - r) * (y - top - r));
    }

    static Rgba Neon(double t, double y, bool outer)
    {
        double g = Math.Clamp(y / 330, 0, 1); Rgba warm = Rgba.Lerp(Rgba.Hex("FFB43A"), Rgba.Hex("FF6A2A"), g), pink = Rgba.Lerp(Rgba.Hex("FF3D8E"), Rgba.Hex("C71E8C"), g), body = outer ? pink : warm;
        double off = Math.Abs(t - .42); return off < .1 ? Rgba.Lerp(body, White, .75) : off < .28 ? Rgba.Lerp(body, White, .3) : off < .42 ? body : Rgba.Lerp(body, Wood.Shadow, .45);
    }
    static readonly Rgba White = Wood.White;

    public static PixelCanvas Backdrop()
    {
        var c = new PixelCanvas(Wood.W, Wood.H);
        c.Shade(0, 0, Wood.W - 1, Wood.H - 1, (px, py) =>
        {
            int x = px - Wood.OffX, y = py - Wood.OffY; double d = Depth(x + .5, y + .5), dither = PixelCanvas.Bayer(x, y);
            if (d < 0)
            {
                Rgba w = Wood.Plank(x, y, Wall, 40); double spill = 1 + d / 46; // neon light on the wall behind
                return y > 372 ? Wood.Plank(x, y, Wall, 18, true) : spill > dither ? Rgba.Lerp(w, Rgba.Hex("B0245E"), .28) : w;
            }
            if (d < 2) return Wood.Shadow;
            if (d < 5) return Wood.Bar((d - 2) / 3);
            if (d < 12) return Neon((d - 5) / 7, y, true);
            if (d < 14) return Wood.Bar((d - 12) / 2);
            if (d < 22 && y is >= 116 and < 124) return y is 116 or 123 ? Wood.Shadow : Wood.Bar((y - 117) / 6.0); // collar where the bubble tubes begin
            if (d < 22) return y > 122 ? Rgba.Lerp(Neon((d - 14) / 8, y, false), Rgba.Hex("7A2A10"), .42) : Neon((d - 14) / 8, y, false);
            if (d < 25) return Wood.Bar((d - 22) / 3);
            if (d < 27) return Wood.Shadow;
            if (y >= R.WindowBottom)
            {
                if (y < R.WindowBottom + 3) return Wood.Bar((y - R.WindowBottom) / 3.0);
                return (y - R.WindowBottom) % 6 < 2 ? Wood.Shadow : Wood.Plank(x, y, Cabinet, 60, true) is var k ? Rgba.Lerp(k, Wood.Shadow, .55) : k; // speaker slats behind the hints
            }
            // Quilted velvet, warmest behind the record.
            double glow = 1 - Math.Sqrt(Math.Pow((x - 220) / 330.0, 2) + Math.Pow((y - 150) / 190.0, 2));
            int a = ((x + y) % 32 + 32) % 32, b = ((x - y) % 32 + 32) % 32; bool stud = (a is 0 or 1 or 31) && (b is 0 or 1 or 31), seam = a == 0 || b == 0;
            Rgba cloth = glow + (dither - .5) * .5 > .35 ? Rgba.Hex("43121D") : glow + (dither - .5) * .5 > .05 ? Rgba.Hex("370E18") : Rgba.Hex("2B0A13");
            if (d < 31) return Rgba.Lerp(cloth, Wood.Shadow, .5);
            return stud ? Rgba.Hex("7A4326") : seam ? Rgba.Lerp(cloth, Wood.Shadow, .45) : a == 1 || b == 1 ? Rgba.Lerp(cloth, Rgba.Hex("7A2A34"), .28) : cloth;
        });
        Wood.Sign(c, R.Sign);
        return c;
    }

    public static void AddSprites()
    {
        Sprites.Add("vinyl", Vinyl(R.Record.W));
        var pin = new PixelCanvas(6, 6); pin.Ellipse(new(3, 3), 2, 2, (u, v) => u + v < 0 ? Cream : Steel); pin.Outline(Ink); Sprites.Add("spindle", pin);
        Sprites.Add("arm_up", Arm(new(49, 104), new(46, 60))); Sprites.Add("arm_down", Arm(new(15, 88), new(38, 58)));
        Sprites.Add("sleeve_art", Sleeve(R.Sleeve.W));
        foreach (bool gold in new[] { false, true })
        {
            var f = new PixelCanvas(16, 16); f.Rect(0, 0, 16, 16, Ink); f.Rect(1, 1, 14, 14, gold ? Gold : Rgba.Hex("D9C6A2")); f.Rect(1, 1, 14, 1, gold ? Rgba.Hex("FFE3A0") : Cream); if (gold) f.Rect(2, 2, 12, 12, Gold); int e = gold ? 4 : 3; f.Rect(e - 1, e - 1, 18 - 2 * e, 18 - 2 * e, Ink); for (int y = e; y < 16 - e; y++) for (int x = e; x < 16 - e; x++) f.Erase(x, y);
            Sprites.Add(gold ? "sleeve_gold" : "sleeve_frame", f, 6, 6, 6, 6);
        }
        var shelf = new PixelCanvas(24, 10); for (int y = 0; y < 10; y++) for (int x = 0; x < 24; x++) shelf.Set(x, y, y == 9 ? Ink : y < 3 ? Wood.Bar(y / 3.0) : Wood.Plank(x, y + 1, Cabinet, 9, true)); foreach (int x in new[] { 0, 23 }) shelf.Rect(x, 0, 1, 10, Ink); foreach (int x in new[] { 4, 19 }) shelf.Rect(x, 5, 2, 2, Gold); Sprites.Add("shelf", shelf, 8, 0, 8, 0);

        var bubble = new PixelCanvas(6, 6); bubble.Ellipse(new(3, 3), 3, 3, (u, v) => u < 0 && v < 0 ? White : Rgba.Hex("FFE0A0")); Sprites.Add("bubble", bubble);
    }

    /// <summary>Tinted in the boss color, so every dark tone is grey and every light one white.</summary>
    static PixelCanvas Vinyl(int size)
    {
        var c = new PixelCanvas(size, size); double r = size / 2.0; Rgba G(int v) => new((byte)v, (byte)v, (byte)v);
        c.Ellipse(new(r, r), r - 1, r - 1, (u, v) =>
        {
            double d = Math.Sqrt(u * u + v * v) * r, a = Math.Atan2(v, u); double light = Math.Max(Math.Cos(2 * (a + .75)), 0); // two opposite wedges of light
            if (d > r - 3) return G(235); if (d > r - 5) return G(70);
            if (d < 30) return d > 28 ? G(30) : G(255);
            if (d < 35) return G(46);
            bool gap = Math.Abs(d - 45) < 1 || Math.Abs(d - 57) < 1; int groove = (int)d % 3; int tone = gap ? 96 : groove == 0 ? 34 : 54;
            if (light > .93) tone += 110; else if (light > .78) tone += 55; else if (light > .6) tone += 18;
            return G(tone);
        });
        c.Outline(Ink); return c;
    }

    /// <summary>The tone arm hangs from a brass pivot in the upper right. tip is where the needle rests.</summary>
    static PixelCanvas Arm(Pt tip, Pt elbow)
    {
        var c = new PixelCanvas(R.Arm.W, R.Arm.H); Pt pivot = new(46, 16);
        c.Ellipse(pivot, 11, 11, (u, v) => u * u + v * v > .62 ? Rgba.Hex("B87A28") : u + v < -.2 ? Rgba.Hex("FFE3A0") : Gold); c.Outline(Ink);
        var arm = new PixelCanvas(c.Width, c.Height); Rgba light = Rgba.Hex("DDE2EA"), dark = Rgba.Hex("8E96A8");
        arm.Limb(pivot, elbow, 2, 1.7, (_, s) => s > 0 ? light : dark); arm.Limb(elbow, tip, 1.7, 1.7, (_, s) => s > 0 ? light : dark);
        Pt d = (tip - elbow) * (1 / (tip - elbow).Length); arm.Limb(tip - d * 5, tip + d * 4, 4, 3.4, (_, s) => s > 0 ? Rgba.Hex("D8344A") : Rgba.Hex("8E1B2B")); arm.Ellipse(pivot, 4, 4, Rgba.Hex("6B3F17")); arm.Outline(Ink); c.Blit(arm, 0, 0); return c;
    }

    static PixelCanvas Sleeve(int size)
    {
        var c = new PixelCanvas(size, size); Pt o = new(size / 2.0, size * .56);
        c.Shade(0, 0, size - 1, size - 1, (x, y) =>
        {
            double dx = x + .5 - o.X, dy = y + .5 - o.Y, a = Math.Atan2(dy, dx), d = Math.Sqrt(dx * dx + dy * dy); bool ray = ((int)Math.Floor(a / Math.PI * 9 + 100) & 1) == 0;
            int v = d < 46 ? 96 : ray ? 214 : 150; if (d is >= 46 and < 49) v = 255; if (x + y > 2 * size - 40 && PixelCanvas.Bayer(x, y) < .35) v = v * 3 / 4; return new((byte)v, (byte)v, (byte)v);
        });
        return c;
    }

}

/// <summary>The closet: an open wardrobe, a standing mirror and the clothes on the rail.</summary>
static class Closet
{
    static readonly Rgba[] Wall = [Rgba.Hex("0B1418"), Rgba.Hex("142A2B"), Rgba.Hex("183132"), Rgba.Hex("1E3B3A")], Oak = [Rgba.Hex("2A130C"), Rgba.Hex("6B3A1F"), Rgba.Hex("804A28"), Rgba.Hex("A0643A")], Inside = [Rgba.Hex("120708"), Rgba.Hex("2A1411"), Rgba.Hex("321915"), Rgba.Hex("3C2019")];

    public static PixelCanvas Backdrop()
    {
        var c = new PixelCanvas(Wood.W, Wood.H); const int ox = Wood.OffX, oy = Wood.OffY; var g = C.Glass; var w = C.Cabinet; var d = C.Drawer;
        c.Shade(0, 0, Wood.W - 1, Wood.H - 1, (px, py) =>
        {
            int x = px - ox, y = py - oy; if (y >= 318) return y < 321 ? Oak[y == 318 ? 3 : 0] : Wood.Plank(x, y, [Rgba.Hex("160A09"), Rgba.Hex("331A14"), Rgba.Hex("3E2019"), Rgba.Hex("4B2A1F")], 14, true);
            if (y >= 306) return y == 306 ? Oak[3] : Oak[1];
            int a = x + 960, dx = a % 40 - 20, dy = (y + (a / 40 % 2) * 20 + 400) % 40 - 20; int dot = Math.Abs(dx) + Math.Abs(dy); // quiet diamond wallpaper
            return dot is 9 or 10 ? Wall[3] : dot < 3 ? Rgba.Hex("6E4A22") : a % 40 == 0 ? Wall[1] : Wall[2];
        });
        // Rug under the mirror.
        c.Ellipse(new(ox + 146, oy + 326), 126, 14, (u, v) => { double r = u * u + v * v; return r > .86 ? Gold : r > .7 ? Rgba.Hex("7A1830") : r > .6 ? Cream : Rgba.Hex("A81F42"); });

        // Mirror: arched oak frame with a brass lining and cool glass.
        double Arch(double x, double y, int grow) { double r = g.W / 2.0 + grow, cx = g.X + g.W / 2.0, cy = g.Y + g.W / 2.0; return y < cy ? r - Math.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) : Math.Min(r - Math.Abs(x - cx), g.Bottom + grow - y); }
        c.Shade(ox + g.X - 14, oy + g.Y - 14, ox + g.Right + 14, oy + g.Bottom + 14, (px, py) =>
        {
            int x = px - ox, y = py - oy; double e = Arch(x + .5, y + .5, 11); if (e < 0) return Rgba.Clear;
            if (e < 1) return Ink; if (e < 3) return Oak[3]; if (e < 7) return Wood.Plank(x, y, Oak, 90); if (e < 8) return Oak[0]; if (e < 11) return Wood.Bar((e - 8) / 3);
            if (e < 13) return Ink;
            int floor = g.Bottom - 26; if (y > floor) return y == floor + 1 ? Rgba.Hex("4C6B6C") : (x + y / 3) % 26 == 0 ? Rgba.Hex("20393C") : Rgba.Hex("2A474A"); // the room seen in the glass
            double glow = 1 - Math.Sqrt(Math.Pow((x - 146) / 92.0, 2) + Math.Pow((y - 200) / 130.0, 2)); bool shine = (x + y / 2) is > 178 and < 194 or > 200 and < 205;
            Rgba glass = glow + (PixelCanvas.Bayer(x, y) - .5) * .35 > .45 ? Rgba.Hex("3D6064") : glow + (PixelCanvas.Bayer(x, y) - .5) * .35 > .1 ? Rgba.Hex("315054") : Rgba.Hex("264145"); return shine ? Rgba.Lerp(glass, Rgba.Hex("A8D0CC"), .22) : glass;
        });

        // Wardrobe: carcass, dark inside, rail, and a drawer front that carries the text.
        int X = ox + w.X, Y = oy + w.Y; c.Rect(X - 3, Y - 6, w.W + 6, w.H + 8, Ink); c.Shade(X - 2, Y - 5, X + w.W + 1, Y + w.H, (x, y) => Wood.Plank(x, y, Oak, 52));
        c.Rect(X - 8, Y - 10, w.W + 16, 8, Ink); c.Shade(X - 7, Y - 9, X + w.W + 6, Y - 4, (x, y) => Oak[y < Y - 7 ? 3 : 2]); // crown
        int ix = X + 10, iy = Y + 6, iw = w.W - 20, ih = d.Y - w.Y - 12; c.Rect(ix - 1, iy - 1, iw + 2, ih + 2, Ink); c.Shade(ix, iy, ix + iw - 1, iy + ih - 1, (x, y) => y < iy + 7 ? Inside[0] : x < ix + 6 || x > ix + iw - 7 ? Inside[1] : Wood.Plank(x, y, Inside, 34));
        for (int y = 0; y < 4; y++) c.Rect(ix, oy + C.RailY + y, iw, 1, Wood.Bar(y / 4.0));
        int bx = ox + d.X, by = oy + d.Y; c.Rect(bx - 2, by - 2, d.W + 4, d.H + 4, Ink); c.Shade(bx, by, bx + d.W - 1, by + d.H - 1, (x, y) => Rgba.Lerp(Wood.Plank(x, y, Inside, 24, true), Rgba.Hex("3A1A14"), .35)); Wood.BrassFrame(c, bx, by, d.W, d.H);
        c.Rect(X + 14, Y + w.H, 18, 6, Ink); c.Rect(X + w.W - 32, Y + w.H, 18, 6, Ink);
        Wood.Sign(c, C.Sign); return c;
    }

    public static void AddSprites()
    {
        var r = C.Hanger(0, 1); Sprites.Add("robe_plain", Robe(r.W, r.H, Rgba.Hex("7C7F86"), Rgba.Hex("565A63"), Rgba.Hex("A5A8AE"), Rgba.Hex("3A3D45"), Rgba.Hex("C9CBD0"), Rgba.Hex("2B2A33"), false));
        Sprites.Add("robe_classic", Robe(r.W, r.H, DeepTeal, Rgba.Hex("153F40"), Rgba.Hex("2C7F78"), Orange, Gold, Rgba.Hex("5E1F2C"), false));
        Sprites.Add("robe_saturday_night", Robe(r.W, r.H, Rgba.Hex("F1E6CF"), Rgba.Hex("C9B795"), Rgba.Hex("FFFAEE"), Rgba.Hex("B01E33"), Gold, Rgba.Hex("17161C"), true));
        Sprites.Add("robe_tour_shirt", Robe(r.W, r.H, Rgba.Hex("2E2A33"), Rgba.Hex("19171F"), Rgba.Hex("4B4552"), Rgba.Hex("FF7A1A"), Rgba.Hex("8E8A94"), Rgba.Hex("B01E33"), false));
        Sprites.Add("robe_flannel_drifter", Robe(r.W, r.H, Rgba.Hex("9A3B2E"), Rgba.Hex("5E2420"), Rgba.Hex("C98A4B"), Rgba.Hex("E4DCC4"), Rgba.Hex("5E6B3A"), Rgba.Hex("3B4A63"), false));
        Sprites.Add("robe_main_stage", Robe(r.W, r.H, Rgba.Hex("3A2468"), Rgba.Hex("211341"), Rgba.Hex("6B35C9"), Rgba.Hex("4FE8E0"), Rgba.Hex("F2B63C"), Rgba.Hex("0E7C86"), true));
        Sprites.Add("robe_neon_rider", Robe(r.W, r.H, Rgba.Hex("1E2147"), Rgba.Hex("12142E"), Rgba.Hex("3B3F7C"), Rgba.Hex("FF4FA3"), Rgba.Hex("3FE6F2"), Rgba.Hex("E8F4FF"), true));
        Sprites.Add("robe_golden_era", Robe(r.W, r.H, Rgba.Hex("24212B"), Rgba.Hex("14110F"), Rgba.Hex("453F50"), Rgba.Hex("F2B63C"), Rgba.Hex("FFF3D6"), Rgba.Hex("7FB03A"), true));
        Sprites.Add("robe_riot_gear", RiotGear(r.W, r.H));
        Sprites.Add("robe_nocturne", Nocturne(r.W, r.H));
        Sprites.Add("robe_headliner", Headliner(r.W, r.H));
        Sprites.Add("robe_hitmaker", Hitmaker(r.W, r.H));
        var glow = new PixelCanvas(68, 90); glow.Ellipse(new(34, 45), 33, 44, (u, v) => u * u + v * v < 1 - PixelCanvas.Bayer((int)((u + 1) * 33), (int)((v + 1) * 44)) * .75 ? Gold.WithAlpha(70) : Rgba.Clear); Sprites.Add("hanger_glow", glow);
    }

    /// <summary>A robe on a wooden hanger. Wide lapels open over a darker shirt; the sash crosses the waist.</summary>
    static PixelCanvas Robe(int w, int h, Rgba cloth, Rgba shade, Rgba light, Rgba sash, Rgba trim, Rgba shirt, bool wide)
    {
        var c = new PixelCanvas(w, h); double m = w / 2.0;
        c.Poly([new(m - 6, 15), new(m + 6, 15), new(m + 16, 19), new(m + 28, 52), new(m + 18, 57), new(m + 13, 42), new(m + 15, h - 3), new(m - 15, h - 3), new(m - 13, 42), new(m - 18, 57), new(m - 28, 52), new(m - 16, 19)], (x, y) =>
        {
            bool sleeve = Math.Abs(x + .5 - m) > 13.5 && y < 58; if (y >= h - 5 || sleeve && y > 50) return trim;
            if (Math.Abs(Math.Abs(x + .5 - m) - 13) < 1 && y > 26 && y < 58) return shade;
            int fold = (int)Math.Abs(x + .5 - m); return y > 60 && fold % 6 == 4 ? shade : x < m - 9 && !sleeve ? light : x > m + 8 ? shade : cloth;
        });
        c.Poly([new(m - 7, 15), new(m + 7, 15), new(m, 45)], shirt);
        double lap = wide ? 13 : 8; foreach (int s in new[] { -1, 1 }) { c.Poly([new(m + s * 5, 14), new(m + s * lap, 20), new(m + s * (lap - 1), 27), new(m, 47), new(m + s * 1, 40)], s < 0 ? light : cloth); c.Line(new(m + s * lap - (s > 0 ? 1 : 0), 21), new(m, 47), trim); }
        if (!wide) for (int i = 0; i < 5; i++) c.Rect((int)m - 5 + i * 2 + (i > 2 ? 0 : 0), 17 + (2 - Math.Abs(i - 2)) * 2, 2, 2, Rgba.Hex("8A4A22")); // prayer beads
        c.Rect((int)m - 13, 47, 26, 8, sash); c.Rect((int)m - 13, 54, 26, 1, Rgba.Lerp(sash, Ink, .4)); c.Rect((int)m - 13, 47, 26, 1, Rgba.Lerp(sash, White, .3)); c.Rect((int)m + 3, 53, 5, 17, sash); c.Rect((int)m + 3, 68, 5, 2, trim);
        c.Outline(Ink);
        var hook = new PixelCanvas(w, h); hook.Line(new(m, 5), new(m, 13), Gold); hook.Line(new(m - 4, 2), new(m, 5), Gold); hook.Rect((int)m - 4, 1, 1, 3, Gold); hook.Line(new(m, 12), new(m - 15, 18), Rgba.Hex("A0643A")); hook.Line(new(m, 12), new(m + 15, 18), Rgba.Hex("A0643A")); hook.Outline(Ink); hook.Blit(c, 0, 0); return hook;
    }
    /// <summary>Nocturne: a long black coat to the floor. Plum lining, striped arm warmers, a plum scarf instead of the beads, and a hem that ends in feathers.</summary>
    static PixelCanvas Nocturne(int w, int h)
    {
        var c = new PixelCanvas(w, h); double m = w / 2.0; Rgba black = Rgba.Hex("1E1A2B"), dark = Rgba.Hex("0F0D17"), shine = Rgba.Hex("423359"), plum = Rgba.Hex("6B4C7F"), scarf = Rgba.Hex("8A4A86"), deep = Rgba.Hex("54284F"), violet = Rgba.Hex("A78BFF"), silver = Rgba.Hex("D8D4E6"), iron = Rgba.Hex("3A3F4F");
        c.Poly([new(m - 8, 48), new(m + 8, 48), new(m + 8, h - 9), new(m + 1, h - 9), new(m, 60), new(m - 1, h - 9), new(m - 8, h - 9)], (x, _) => x % 4 == 0 ? dark : iron); // slim hakama with two buckles
        foreach (int s in new[] { -1, 1 })
        {
            c.Poly([new(m + s * 12, 18), new(m + s * 17, 20), new(m + s * 25, 52), new(m + s * 16, 56), new(m + s * 11, 34)], (x, y) => y > 41 ? (y / 3) % 2 == 0 ? plum : dark : s < 0 && x < m - 17 ? shine : black); // sleeve, then the stripes
            c.Poly([new(m + s * 1, 40), new(m + s * 5, 16), new(m + s * 15, 18), new(m + s * 13, 44), new(m + s * 18, h - 9), new(m + s * 7, h - 9), new(m + s * 5, 54)], (x, y) => { double u = (x + .5 - m) * s, inner = y < 54 ? 1 + (54 - y) * .1 : 5 + (y - 54) * .07; return y > 46 && u < inner + 2.6 ? plum : s < 0 && u > 12 ? shine : (int)u % 5 == 4 && y > 50 ? dark : black; });
            for (int k = 0; k < 4; k++) { double x = m + s * (8 + k * 3.4), low = h - 3 + (k % 2 == 0 ? 0 : -2); c.Poly([new(x - 2.2, h - 13), new(x + 2.2, h - 13), new(x + 1.4 + s, low - 2), new(x + s, low), new(x - 1.4, low - 3)], k % 2 == 0 ? black : shine); c.Line(new(x, h - 12), new(x + s, low - 1), k % 2 == 0 ? violet : dark); } // the hem
            c.Rect((int)(m + s * 4) - 3, 62, 6, 2, dark); c.Rect((int)(m + s * 4) - 1, 61, 3, 4, silver);
            for (int k = 0; k < 3; k++) c.Rect((int)(m + s * 8.5) - 1, 28 + k * 6, 2, 2, silver);
        }
        c.Poly([new(m - 5, 22), new(m + 5, 22), new(m, 42)], iron);
        c.Poly([new(m - 9, 15), new(m, 18), new(m + 9, 15), new(m + 9, 21), new(m, 26), new(m - 9, 21)], (x, y) => (x + y * 2) % 7 == 0 ? deep : scarf); c.Poly([new(m + 1, 23), new(m + 6, 22), new(m + 8, 41), new(m + 3, 42)], (x, y) => y > 37 ? x % 2 == 0 ? scarf : deep : x > m + 4 ? deep : scarf);
        c.Outline(Ink); c.Outline(plum.WithAlpha(255)); c.Outline(Ink);
        var hook = new PixelCanvas(w, h); hook.Line(new(m, 5), new(m, 13), Gold); hook.Line(new(m - 4, 2), new(m, 5), Gold); hook.Rect((int)m - 4, 1, 1, 3, Gold); hook.Line(new(m, 12), new(m - 15, 18), Rgba.Hex("A0643A")); hook.Line(new(m, 12), new(m + 15, 18), Rgba.Hex("A0643A")); hook.Outline(Ink); hook.Blit(c, 0, 0); return hook;
    }

    /// <summary>Headliner: a short white tailcoat with feathers on the shoulders and stars for buttons, a hot pink sash, black hakama full of sequins, and the hat and the glasses hung over it.</summary>
    static PixelCanvas Headliner(int w, int h)
    {
        var c = new PixelCanvas(w, h); double m = w / 2.0; Rgba white = Rgba.Hex("FFF6FA"), fold = Rgba.Hex("E6CDDD"), dim = Rgba.Hex("C9A3BC"), pink = Rgba.Hex("FF3DA5"), deep = Rgba.Hex("B01E70"), soft = Rgba.Hex("FF9AC8"), night = Rgba.Hex("1C1626"), sheen = Rgba.Hex("3A2E4C");
        c.Poly([new(m - 11, 50), new(m + 11, 50), new(m + 18, h - 4), new(m + 2, h - 4), new(m, 66), new(m - 2, h - 4), new(m - 18, h - 4)], (x, y) => { int n = (x * 7 + y * 13) % 29; return n == 0 ? white : n == 9 ? soft : n == 18 ? Rgba.Hex("35E6FF") : (x + y) % 6 == 0 ? sheen : night; });
        foreach (int s in new[] { -1, 1 })
        {
            c.Poly([new(m + s * 7, 44), new(m + s * 14, 40), new(m + s * 22, 74), new(m + s * 17, 71)], (x, y) => s < 0 ? fold : dim); // tails
            c.Poly([new(m + s * 11, 18), new(m + s * 17, 20), new(m + s * 27, 48), new(m + s * 18, 53), new(m + s * 11, 34)], (x, y) => { double end = y + Math.Abs(x + .5 - m) * -.35; return y > 47 - (Math.Abs(x - m) - 18) * .4 ? pink : s < 0 ? white : fold; });
        }
        c.Poly([new(m - 6, 15), new(m + 6, 15), new(m + 15, 19), new(m + 12, 48), new(m + 4, 50), new(m, 46), new(m - 4, 50), new(m - 12, 48), new(m - 15, 19)], (x, y) => x > m + 7 ? fold : white);
        c.Poly([new(m - 6, 15), new(m + 6, 15), new(m, 38)], night); foreach (int s in new[] { -1, 1 }) c.Poly([new(m + s * 5, 14), new(m + s * 11, 20), new(m + s * 9, 25), new(m, 41), new(m + s, 33)], s < 0 ? soft : pink); // lapels
        c.Rect((int)m - 12, 46, 24, 7, pink); c.Rect((int)m - 12, 46, 24, 1, soft); c.Rect((int)m - 12, 52, 24, 1, deep); c.Rect((int)m + 4, 52, 5, 15, pink); c.Rect((int)m + 8, 52, 1, 15, deep); c.Rect((int)m + 4, 65, 5, 2, Gold); // sash
        foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) { int x = (int)(m + s * (8 - k * 1.5)) - 1, y = 32 + k * 7; c.Rect(x, y, 3, 1, Gold); c.Rect(x + 1, y - 1, 1, 3, Rgba.Hex("FFE3A0")); } // star buttons
        c.Outline(Ink);
        foreach (int s in new[] { -1, 1 }) { var f = new PixelCanvas(w, h); for (int k = 0; k < 5; k++) { double a = -.5 + k * .42; f.Limb(new(m + s * 13, 20), new(m + s * (13 + Math.Cos(a) * 9), 20 + Math.Sin(a) * 8 - 1), 2.6, 1.1, k % 2 == 0 ? soft : white); } f.Outline(Ink); c.Blit(f, 0, 0); } // feathers
        var hook = new PixelCanvas(w, h); hook.Line(new(m, 5), new(m, 13), Gold); hook.Line(new(m - 4, 2), new(m, 5), Gold); hook.Rect((int)m - 4, 1, 1, 3, Gold); hook.Line(new(m, 12), new(m - 15, 18), Rgba.Hex("A0643A")); hook.Line(new(m, 12), new(m + 15, 18), Rgba.Hex("A0643A")); hook.Outline(Ink); hook.Blit(c, 0, 0); return hook;
    }

    /// <summary>Hitmaker: his white jacket, two sizes too long and lined in teal, a pink sash, wide gold trousers, and one gold record on the shoulder.</summary>
    static PixelCanvas Hitmaker(int w, int h)
    {
        var c = new PixelCanvas(w, h); double m = w / 2.0; Rgba white = Rgba.Hex("FFF8E8"), fold = Rgba.Hex("DDD3BE"), dim = Rgba.Hex("B9AD97"), teal = Rgba.Hex("1F5F5B"), gold = Rgba.Hex("E9A52B"), deep = Rgba.Hex("A8661C"), glow = Rgba.Hex("FFD978"), pink = Rgba.Hex("F2257F"), wine = Rgba.Hex("9C1457"), night = Rgba.Hex("231C2C");
        c.Poly([new(m - 10, 50), new(m + 10, 50), new(m + 16, h - 14), new(m + 12, h - 4), new(m + 3, h - 4), new(m, 66), new(m - 3, h - 4), new(m - 12, h - 4), new(m - 16, h - 14)], (x, y) => y > h - 7 ? deep : (x + y / 3) % 7 == 0 ? deep : (x + y / 3) % 7 == 3 ? glow : gold); // trousers
        foreach (int s in new[] { -1, 1 })
        {
            c.Poly([new(m + s * 9, 40), new(m + s * 14, 42), new(m + s * 20, h - 9), new(m + s * 10, h - 9)], (x, y) => (x + .5 - m) * s < 10.5 + (y - 40) * .05 ? teal : s < 0 ? white : fold); // the long skirts
            c.Poly([new(m + s * 11, 18), new(m + s * 17, 20), new(m + s * 27, 55), new(m + s * 17, 60), new(m + s * 11, 36)], (x, y) => y > 53 ? gold : s < 0 ? white : (x + y) % 9 == 0 ? dim : fold);
        }
        c.Poly([new(m - 6, 15), new(m + 6, 15), new(m + 16, 19), new(m + 14, 50), new(m - 14, 50), new(m - 16, 19)], (x, _) => x > m + 8 ? fold : white);
        c.Poly([new(m - 6, 15), new(m + 6, 15), new(m, 44)], night); foreach (int s in new[] { -1, 1 }) { c.Poly([new(m + s * 5, 14), new(m + s * 9, 20), new(m + s * 8, 26), new(m, 47), new(m + s, 38)], s < 0 ? white : fold); c.Line(new(m + s * 9 - (s > 0 ? 1 : 0), 21), new(m, 47), gold); }
        c.Rect((int)m - 14, 47, 28, 8, pink); c.Rect((int)m - 14, 47, 28, 1, Rgba.Hex("FF7DB4")); c.Rect((int)m - 14, 54, 28, 1, wine); c.Rect((int)m - 3, 49, 6, 4, gold); // sash and buckle
        c.Outline(Ink);
        var disc = new PixelCanvas(w, h); disc.Ellipse(new(m - 14, 22), 8, 8, (u, v) => { double q = Math.Sqrt(u * u + v * v); return q > 1 ? Rgba.Clear : q < .3 ? pink : q > .85 ? deep : u + v < -.6 ? glow : (int)(q * 8) % 2 == 0 ? gold : Rgba.Hex("F7C455"); }); disc.Outline(Ink); c.Blit(disc, 0, 0);
        var hook = new PixelCanvas(w, h); hook.Line(new(m, 5), new(m, 13), Gold); hook.Line(new(m - 4, 2), new(m, 5), Gold); hook.Rect((int)m - 4, 1, 1, 3, Gold); hook.Line(new(m, 12), new(m - 15, 18), Rgba.Hex("A0643A")); hook.Line(new(m, 12), new(m + 15, 18), Rgba.Hex("A0643A")); hook.Outline(Ink); hook.Blit(c, 0, 0); return hook;
    }

    /// <summary>Riot Gear has a cut of its own: a sleeveless studded leather haori with its purple lining torn out at the arms, a chain with a padlock for the beads, and tartan hakama held together with straps and a zip.</summary>
    static PixelCanvas RiotGear(int w, int h)
    {
        var c = new PixelCanvas(w, h); double m = w / 2.0; Rgba leather = Rgba.Hex("2B2B34"), dark = Rgba.Hex("17171C"), shine = Rgba.Hex("5C5C6A"), stud = Rgba.Hex("C7C7D1"), lining = Rgba.Hex("A020F0"), red = Rgba.Hex("A81E3C"), wine = Rgba.Hex("5E1226"), thread = Rgba.Hex("E8B4A0");
        foreach (int s in new[] { -1, 1 }) c.Poly([new(m + s * 10, 17), new(m + s * 21, 21), new(m + s * 17, 26), new(m + s * 22, 30), new(m + s * 16, 33), new(m + s * 19, 39), new(m + s * 12, 40)], (x, y) => (x + y) % 5 == 0 ? Rgba.Hex("6A14A2") : lining); // torn lining
        c.Poly([new(m - 13, 50), new(m + 13, 50), new(m + 18, h - 3), new(m + 2, h - 3), new(m, 66), new(m - 2, h - 3), new(m - 18, h - 3)], (x, y) => { int u = ((x - (int)m) % 9 + 9) % 9, v = y % 9; return u == 1 || v == 1 ? thread : u > 4 && v > 4 ? dark : u > 4 || v > 4 ? wine : red; });
        c.Rect((int)m - 14, 63, 11, 2, dark); c.Rect((int)m - 9, 62, 3, 4, stud); c.Rect((int)m + 4, 71, 12, 2, dark); c.Rect((int)m + 8, 70, 3, 4, stud); for (int y = 58; y < h - 8; y += 2) c.Rect((int)m + 4 + (y - 58) / 9, y, 2, 1, stud); // straps, zip
        c.Poly([new(m - 6, 15), new(m + 6, 15), new(m + 16, 19), new(m + 13, 30), new(m + 14, 56), new(m + 9, 53), new(m + 5, 57), new(m, 53), new(m - 5, 57), new(m - 9, 53), new(m - 14, 56), new(m - 13, 30), new(m - 16, 19)], (x, y) => x < m - 9 ? shine : x > m + 8 ? dark : leather);
        c.Poly([new(m - 7, 15), new(m + 7, 15), new(m, 47)], Rgba.Hex("6A14A2")); foreach (int s in new[] { -1, 1 }) { c.Poly([new(m + s * 5, 14), new(m + s * 13, 20), new(m + s * 10, 28), new(m, 49), new(m + s, 40)], s < 0 ? shine : leather); c.Line(new(m + s * 13 - (s > 0 ? 1 : 0), 21), new(m, 49), stud); for (int k = 0; k < 4; k++) c.Rect((int)(m + s * (12.5 - k * 1.8)) - 1, 32 + k * 5, 2, 2, stud); c.Poly([new(m + s * 13, 19), new(m + s * 19, 13), new(m + s * 16.5, 22)], stud); }
        for (int k = 0; k < 7; k++) { double q = (k - 3) / 3.0; c.Rect((int)(m + q * 6) - 1, (int)(25 - q * q * 8), 2, 2, k % 2 == 0 ? stud : shine); } c.Rect((int)m - 3, 28, 6, 6, Gold); c.Rect((int)m - 1, 30, 2, 2, Ink); // chain and padlock
        c.Rect((int)m - 14, 47, 28, 6, dark); for (int x = -12; x < 13; x += 4) c.Rect((int)m + x, 49, 2, 2, stud); c.Outline(Ink);
        var hook = new PixelCanvas(w, h); hook.Line(new(m, 5), new(m, 13), Gold); hook.Line(new(m - 4, 2), new(m, 5), Gold); hook.Rect((int)m - 4, 1, 1, 3, Gold); hook.Line(new(m, 12), new(m - 15, 18), Rgba.Hex("A0643A")); hook.Line(new(m, 12), new(m + 15, 18), Rgba.Hex("A0643A")); hook.Outline(Ink); hook.Blit(c, 0, 0); return hook;
    }
    static readonly Rgba White = Wood.White;
}

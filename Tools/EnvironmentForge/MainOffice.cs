using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>
/// The top floor at sunset. Everything between the windows is one flat stage set in two halves, hung at x 0 and x 28 and split at x 14:
/// layers set_left and set_right carry the wall with its windows, set_back_left and set_back_right (loose, not in the layout) are their plywood backs, stage.png is what waits behind.
/// The desk is a prop of its own. The city behind the windows stays when the wall opens, unless the game covers it with stage.png.
/// </summary>
public static class MainOffice
{
    const double W = 28, Mid = 14; public const double Split = 14;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Dusk = Ramp("2A2C52 3E3C6A 5E5288 86689C B47EA4 DC9C9C F4BE94 FFDC9E FFF2CC");
    static readonly Rgba[] FarCity = Ramp("3A3A66 4A4676 5C5486 746496 9078A2"), MidCity = Ramp("1E2444 283052 343C62 444A74 5C5C88"), NearCity = Ramp("121830 1A223E 242E4E 303C60 44507A");
    static readonly Rgba[] Lit = Ramp("8C7A78 C8A070 FFD98A FFF0C0"); static readonly Rgba Calm = C("303C5C");

    public static Location Build(string root)
    {
        var L = new Location(root, "main_office", "The Corner Office", W); PixelCanvas sky = Sky(L), far = City(L, .8, 0), mid = City(L, .62, 1), low = City(L, .42, 2), set = Set(L), near = Near(L);
        L.Layer("sky", .94, -100, sky); L.Layer("city_far", .8, -95, far); L.Layer("city_mid", .62, -90, mid); L.Layer("city_near", .42, -85, low);
        // the set: one picture, two leaves
        int cut = X(Split); foreach (var (id, a, b) in new[] { ("set_left", 0, cut), ("set_right", cut, set.Width) }) { var o = Cut(set, a, b); L.Save(id + ".png", o); L.Doc.layers.Add(new(id, id + ".png", 0, a / 32.0 - 1, Location.Bottom, o.Width / 32.0, 13, -60)); var back = SetBack(o); L.Save(id.Replace("set_", "set_back_") + ".png", back); }
        L.Save("stage.png", Stage(L)); L.Layer("near", 0, -40, near); L.Save("desk.png", Desk()); L.Prop("desk", "desk.png", Mid, 0, -50);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, .94), (far, .8), (mid, .62), (low, .42), (set, 0), (near, 0)), Wood, Below, Champagne, Gilt[3], .46, .82)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("blinks.png", Blinks()); foreach (var (x, i) in new[] { (5.0, 0), (14, 1), (23, 2) }) L.Prop("blinks_" + i, "blinks.png", At(x, .62), 3.0, -89, 16, 1.6 + i * .2, "center", parallax: .62, flip: i == 1);
        L.Save("player.png", Player()); L.Prop("record_player", "player.png", 16.9, 1.56, -49, 12, 8);
        L.Save("glints.png", Glints(256, 180, 7, 24, 9, 4)); L.Prop("glints_a", "glints.png", 9, 6.2, -39, 24, 5, "center"); L.Prop("glints_b", "glints.png", 19, 6.2, -39, 24, 6, "center", flip: true);
        Walls(L, W, (a, x, y) => { int k = Wrap(y + 50, 160); if (a == 0) return Gilt[6]; if (a < 4) return Gilt[a == 3 ? 2 : 4]; if (k < 6) return Metal(k / 3.0 - 1, x, y, Old); return Pick(Slate, .36 - a * .003 + Grain(x, y, 4) + (a is 20 or 21 ? -.12 : 0), x, y, .4); });
        Deck(L, "shelf", 20, Ivory, Gilt[5], (e, x, y) => e < Math.Max(0, (y - 12)) ? Rgba.Clear : y < 6 ? Metal((y - 2) / 2.0 - 1, x, y) : y == 6 ? Ink : y < 16 ? (Wrap(x + y, 40) is < 7 or 10 or 11 ? Slate[6] : Pick(Slate, .44 - (y - 7) * .012, x, y, .3)) : y == 16 ? Gilt[4] : Slate[1]);
        L.Platform("floor", 0, 0, W, null); L.Platform("shelf_left", 2.5, 2.6, 5, "shelf"); L.Platform("shelf_right", 20.5, 2.6, 5, "shelf"); L.Platform("shelf_top", 11.5, 5.2, 5, "shelf");
        L.Doc.spawns = EmoRun.Spawns(5, W - 6, Mid); L.Light(14, 5, "#FFDC9E", 9, .45); L.Light(5, 5.6, "#F4BE94", 6, .35); L.Light(23, 5.6, "#F4BE94", 6, .35); L.Light(16.9, 2, "#FFE9B0", 2.5, .35); L.WriteJson(); return L;
    }
    static PixelCanvas Cut(PixelCanvas s, int a, int b) { var o = new PixelCanvas(b - a, s.Height); for (int y = 0; y < s.Height; y++) for (int x = a; x < b; x++) o.Set(x - a, y, s.Get(x, y)); return o; }
    static double Grain(int x, int y, int seed) => (Fbm(x / 5.0, y / 90.0, seed, 3) - .5) * .14;

    /// <summary>The sun goes down like a record with the light on it: rings of it lie in the whole sky.</summary>
    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.94); double cx = Px(14, .94) + 60, cy = Y(4.5); c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double dx = x + .5 - cx, dy = y + .5 - cy, r = Math.Sqrt(dx * dx + dy * dy * 1.1); if (r < 58) { double a = Math.Atan2(dy, dx), s = Math.Pow(Math.Abs(Math.Cos(a + .85)), 6); return r < 14 ? C("FFE9B0") : (int)r % 5 == 0 ? C("FFE08A") : s > .5 ? White : C("FFF4CE"); }
            double v = (y - Y(10.2)) / (double)(Y(3.4) - Y(10.2)), t = .22 + Math.Clamp(v, 0, 1.1) * .56 + Math.Max(0, 1 - r / 330) * .24 + ((int)(r / 13) % 2 == 0 ? .018 : -.018) + (Fbm(x / 110.0, y / 9.0, 4, 3) - .5) * .2; return Pick(Dusk, t, x, y, .7);
        });
        for (int k = 0; k < 6; k++) { double y0 = Y(8.9 - k * .82), a = Hash(k, 1, 7) * 6; for (int x = 0; x < c.Width; x++) { double h = 5 * Math.Max(0, Math.Sin(x / 160.0 + a * 3) + .3), y = y0 + Math.Sin(x / 90.0 + a) * 5; for (int j = 0; j < h; j++) Mix(c, x, (int)y + j, j < 1 ? Dusk[8] : Dusk[Math.Clamp(4 + k / 2 - j / 2, 2, 7)], .7); } } return c;
    }
    /// <summary>City below: three rows of towers, colder and darker the nearer they are, so the lane stays quiet.</summary>
    static PixelCanvas City(Location L, double p, int row)
    {
        var c = L.NewLayer(p); var m = row == 0 ? FarCity : row == 1 ? MidCity : NearCity; int x = -10, k = 0; while (x < c.Width) { int w = 26 + (int)(Hash(k, 1, row + 3) * (row == 0 ? 26 : 44)); double hy = (row == 0 ? 3.9 : row == 1 ? 3.0 : 1.7) + Math.Pow(Hash(k, 2, row + 3), 2) * (row == 0 ? 2.4 : row == 1 ? 1.9 : 1.1); Neon.Tower(c, x, w, Y(hy), 415, m, k + row * 50, row == 0 ? .10 : row == 1 ? .16 : .07, 4, 6, 2, 3, (int)(Hash(k, 3, row) * 4), Lit); if (Hash(k, 4, row) > .7) c.Rect(x + w / 2, Y(hy) - 16, 1, 16, m[1]); x += w + (int)(Hash(k, 5, row) * 6) - 2; k++; }
        Neon.Calm(c, 3.6, .6, row == 0 ? .5 : .62, Calm); return c;
    }
    static PixelCanvas Blinks() => PixelCanvas.Strip(Frames(16, 256, 120, (c, i, t) => { for (int k = 0; k < 20; k++) { double a = Math.Sin(Frac(t + Hash(k, 1, 6)) * Math.PI); if (a > .45) c.Rect((int)(Hash(k, 2, 6) * 250), 30 + (int)(Hash(k, 3, 6) * 84), 2, 2, C("FFE9B0").WithAlpha((byte)(170 * a))); } }));

    static readonly (double a, double b)[] Windows = { (1.7, 7.7), (10.0, 13.86), (14.14, 18.0), (20.3, 26.3) };
    /// <summary>The wall as the audience sees it: three windows from the knee to the ceiling, dark wood between them, records in rows.</summary>
    static PixelCanvas Set(Location L)
    {
        var c = L.NewLayer(0); c.Shade(0, 0, c.Width - 1, Y(0), (x, y) =>
        {
            double wx = x / 32.0 - 1, wy = Location.Top - y / 32.0; foreach (var (a, b) in Windows)
            {
                double e = Math.Min(Math.Min(wx - a, b - wx), Math.Min(9.35 - wy, wy - .95)) * 32; if (e < -6) continue; if (e < 0) return Metal((e + 6) / 3 - 1, x, y, e < -3 ? Old : Gilt, .95); if (e < 1) return Slate[0];
                double mx = Math.Abs((wx - a) / (b - a) * (b - a > 5 ? 3 : 2) - Math.Round((wx - a) / (b - a) * (b - a > 5 ? 3 : 2))) * (b - a) / (b - a > 5 ? 3 : 2) * 32, my = Math.Abs(wy - 6.9) * 32; if (mx < 1.6 || my < 1.6) return mx < .7 || my < .7 ? Old[5] : Slate[1]; int st = Wrap(x + y, 210); return st is < 22 or (> 30 and < 36) ? White.WithAlpha(26) : Rgba.Clear;
            }
            if (wy > 9.6) return wy > 9.7 ? Pick(Slate, .22 + (Wrap(x, 64) < 3 ? .12 : 0), x, y, .3) : Gilt[4]; if (wy < .9) { if (wy > .8) return Old[5]; if (wy < .16) return Slate[1]; double q = Math.Min(Wrap(x, 64), 63 - Wrap(x, 64)); return q < 1 ? Slate[1] : q is > 6 and < 8 || Math.Abs(wy - .68) < .02 || Math.Abs(wy - .26) < .02 ? Slate[4] : Pick(Slate, .32 + Grain(x, y, 8), x, y, .3); }
            double s = Wrap(x, 32); return s < 1 ? Slate[1] : Pick(Slate, .36 + Grain(x, y, 3) + (s < 3 ? .08 : 0) - Math.Abs(wx - 14) * .004, x, y, .4);
        });
        int k = 0; foreach (double x in new[] { 8.85, 19.15 }) for (int j = 0; j < 4; j++) Framed(c, X(x) - 21, Y(9.1 - j * 1.72), 42, 47, Shade, j < 2 ? Gilt : j == 2 ? Toward(Gilt, Calm, .25) : Toward(Gilt, Calm, .5), .5, k++, j * .2);
        foreach (double x in new[] { .62, 27.38 }) for (int j = 0; j < 4; j++) Framed(c, X(x) - 15, Y(9.0 - j * 1.72), 30, 36, Shade, j < 2 ? Gilt : j == 2 ? Toward(Gilt, Calm, .25) : Toward(Gilt, Calm, .5), .5, k++, j * .2);
        // the seam in the middle and the hinges: only who looks closely sees them
        c.Rect(X(Split) - 1, 0, 1, Y(0), Slate[0]); c.Rect(X(Split), 0, 1, Y(0), Slate[0]); foreach (double x in new[] { .05, 27.95 }) foreach (double y in new[] { 8.2, 4.8, 1.4 }) c.Shade(X(x) - 3, Y(y) - 8, X(x) + 3, Y(y) + 8, (a, b) => Wrap(b - Y(y) + 8, 6) == 5 ? Ink : Metal((a - X(x)) / 3.5, a, b, Old));
        return c;
    }
    /// <summary>The same leaf from behind: raw boards, braces, a number. Mirrored, because it is seen from the other side.</summary>
    static PixelCanvas SetBack(PixelCanvas s)
    {
        var m = Ramp("2C2A34 4A444A 6E6258 94826C B8A488 D8C8AC"); int w = s.Width; var c = new PixelCanvas(w, s.Height); bool Solid(int x, int y) => s.Get(w - 1 - x, y).A > 200; c.Shade(0, 0, w - 1, s.Height - 1, (x, y) => !Solid(x, y) ? Rgba.Clear : !Solid(x - 2, y) || !Solid(x + 2, y) || !Solid(x, y - 2) || !Solid(x, y + 2) ? m[4] : Wrap(y, 96) < 5 || Wrap(x, 120) < 5 ? m[Wrap(y, 96) == 0 || Wrap(x, 120) == 0 ? 5 : 3] : Pick(m, .34 + Grain(y, x, 5) * 1.6, x, y, .4)); return c;
    }
    /// <summary>What the opening wall shows for a moment: white light, a fan of beams, the first rows of the show. Same size as a layer without parallax.</summary>
    static PixelCanvas Stage(Location L)
    {
        var c = L.NewLayer(0); double cx = X(Mid), cy = Y(3.2); c.Shade(0, 0, c.Width - 1, 415, (x, y) => { double dx = x - cx, dy = y - cy, r = Math.Sqrt(dx * dx + dy * dy * 1.4), a = Frac(Math.Atan2(dy, dx) / Tau * 28); return Pick(Ramp("0D1D1A 142C27 1D3E36 2A5448 5C7C5C B89C58 F0CC80 FFF0C0 FFFFFF"), .90 - Math.Pow(r / 520, .6) * .84 + (a < .5 ? .05 : -.05) * Math.Min(1, r / 90), x, y, .8); }); return c;
    }

    /// <summary>Review only: the leaves turned by k = cos of the angle (1 closed, below 0 their backs), seen with the camera in the middle.</summary>
    internal static void Open(Location l, PixelCanvas o, double k)
    {
        int x0 = X(4), y0 = 28; void Put(PixelCanvas a, Func<int, int> at, int from, int to) { for (int x = from; x < to; x++) { int s = at(x + x0); if (s >= 0 && s < a.Width) for (int y = 0; y < 360; y++) o.Set(x, y, a.Get(s, y + y0)); } } Put(l.Art("stage.png"), x => x, 0, 640); double q = Math.Abs(k); int hl = X(0), hr = X(28); var a = l.Art(k > 0 ? "set_left.png" : "set_back_left.png"); var b = l.Art(k > 0 ? "set_right.png" : "set_back_right.png");
        Put(a, x => { double d = (x - hl) / q; return d < 0 || d > X(Split) - hl ? -1 : k > 0 ? hl + (int)d : a.Width - 1 - hl - (int)d; }, 0, 640); Put(b, x => { double d = (hr - x) / q; return d < 0 || d > hr - X(Split) ? -1 : k > 0 ? hr - X(Split) - (int)d : (int)d + b.Width - 1 - (hr - X(Split)); }, 0, 640); var g = l.Art("ground.png"); for (int y = 0; y < 80; y++) for (int x = 0; x < 640; x++) o.Set(x, y + Y(0) - y0, g.Get(x + x0, y));
    }
    static PixelCanvas Near(Location L)
    {   // the wires of the shelves, a coffered edge of the ceiling, and two plants nobody waters because they are not real
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); foreach (var (a, b, y) in new[] { (2.5, 7.5, 2.6), (20.5, 25.5, 2.6), (11.5, 16.5, 5.2) }) foreach (double x in new[] { a + .25, b - .25 }) { c.Rect(X(x), 0, 1, Y(y), Old[5]); c.Rect(X(x) + 1, 0, 1, Y(y), Slate[1]); }
        c.Shade(0, 0, w - 1, Y(9.85), (x, y) => { int j = Y(9.85) - y; return j < 1 ? Gilt[5] : j < 3 ? Gilt[2] : Pick(Slate, .2, x, y, .3); }); foreach (double x in new[] { 4.7, 14, 23.3 }) { c.Rect(X(x) - 34, Y(9.85), 68, 3, C("FFF2CC")); c.Rect(X(x) - 34, Y(9.85) + 3, 68, 1, Gilt[4]); }
        foreach (var (x, s) in new[] { (1.15, 1), (26.85, 2) }) { int px = X(x); for (int k = 0; k < 9; k++) { double a = -78 + k * 19.5; Pt o = new(px, fy - 28), e = o + new Pt(0, -40 - 14 * Hash(k, s, 3)).Rotate(a * .8); Pt q = (o + e) * .5 + new Pt(0, -8); c.Limb(o, q, 1.4, 2.8, Bottle[k % 2 == 0 ? 4 : 3]); c.Limb(q, e, 2.8, .5, Bottle[k % 2 == 0 ? 5 : 4]); } c.Shade(px - 14, fy - 30, px + 14, fy - 1, (a, b) => { double hw = 9 + (fy - b) * .16; double v = (a - px) / hw; return Math.Abs(v) > 1 ? Rgba.Clear : Metal(v, a, b, Old, .8); }); }
        return c;
    }
    /// <summary>A desk as long as a car. Nothing on it but a phone, a pen, a contract. 304 x 118.</summary>
    static PixelCanvas Desk()
    {
        const int w = 320, h = 120, top = h - 50; var c = new PixelCanvas(w, h); int m = w / 2;
        // the chair behind it
        c.Shade(m - 26, 8, m + 26, top + 6, (x, y) => { double u = Math.Abs(x + .5 - m) / (22 + (y - 8) * .05), v = (y - 8) / 14.0; if (u > 1 || v < 1 && u * u + (1 - v) * (1 - v) > 1) return Rgba.Clear; if (u > .9 || y < 11) return Gilt[u > .95 ? 3 : 5]; bool knob = Wrap(x - m, 14) is 0 or 1 && Wrap(y, 12) is 0 or 1; return knob ? Gilt[5] : Pick(Cold, .40 - u * .14 - (Math.Abs(Wrap(x - m, 14) - 7) < 2 ? 0 : .06), x, y, .3); });
        c.Shade(8, top, w - 9, h - 1, (x, y) => { int j = y - top, e = Math.Min(x - 8, w - 9 - x); if (j < 4) return Metal(j / 2.0 - 1, x, y); if (j == 4) return Ink; if (e < 16 + (j - 4) * .3 && j > 8) return Rgba.Clear; if (y > h - 4) return Old[4]; int k = Wrap(x - m, 76); if (k is 0 or 75) return Slate[0]; if (k is 6 or 69 && j is > 10 and < 42 || j is 10 or 42 && k is > 6 and < 69) return Old[4]; return Pick(Slate, .24 + Grain(y + 40, x, 6) + (Wrap(x + y, 120) < 10 ? .06 : 0), x, y, .4); });
        Record(c, m, top + 26, 12, Old, Skin, .5); c.Rect(70, top - 9, 20, 5, Shade[3]); c.Limb(new(70, top - 12), new(90, top - 12), 2.4, 2.4, Shade[4]); c.Rect(76, top - 11, 8, 3, Shade[2]); c.Poly(new Pt[] { new(112, top - 1), new(120, top - 5), new(144, top - 5), new(138, top - 1) }, Cold[7]); c.Line(new(120, top - 3), new(136, top - 3), Cold[3]); c.Limb(new(143, top - 2), new(151, top - 7), .8, .6, Gilt[5]);
        for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A == 255) c.Px[i] = Rgba.Lerp(Calm, c.Px[i], .74); return c;
    }
    /// <summary>His record player: always the same song. 40 x 30, 12 frames.</summary>
    static PixelCanvas Player() => PixelCanvas.Strip(Frames(12, 44, 26, (c, i, t) => { c.Rect(2, 18, 40, 7, Slate[2]); c.Rect(2, 18, 40, 1, Old[6]); c.Rect(2, 24, 40, 1, Old[2]); c.Ellipse(new(19, 16), 15, 3.6, (u, v) => { double a = Math.Atan2(v, u) - t * Tau; return u * u + v * v < .1 ? Skin[2] : Pick(Old, .4 + .4 * Math.Pow(Math.Abs(Math.Cos(a)), 5), (int)(u * 15), (int)(v * 4), .2); }); c.Limb(new(38, 17), new(38, 10), 1, 1, Old[6]); c.Limb(new(38, 10), new(28, 14 + .4 * Math.Sin(t * Tau)), 1, .6, Old[6]); }));

    static Rgba Wood(int x, int d)
    {   // dark herringbone under a hard polish
        double k = 1 + d * .02; int row = d / 6; int bx = (int)Math.Floor((x - X(Mid)) / k / 26 + row * .5); double e = Frac((x - X(Mid)) / k / 26 + row * .5) * 26; if (d % 6 == 5 || e < 1) return Slate[1]; return Pick(Slate, .30 + (Hash(bx, row, 4) - .5) * .14 + (d % 6 == 0 ? .06 : 0), x, d, .4);
    }
    static Rgba Below(int x, int y) { if (y < 38) return Metal((y - 32) / 3.0 - 1, x, y, Old); if (y == 38) return Ink; int k = Wrap(x, 128); double e = Math.Min(k, 127 - k); if (e < 1) return Slate[0]; if (e is > 8 and < 10 || y is 46 or 47) return e > 7 ? Old[3] : Slate[1]; return Pick(Slate, .18 + Grain(x, y, 12), x, y, .4); }
    static PixelCanvas Fore(Location L)
    {   // backs of the visitors' chairs: low ones
        var c = L.NewLayer(-.25); var q = C("0C1120"); for (int k = 0; k * 148 < c.Width; k++) { int x = k * 148 + 40, y = Y(-1.34); c.Shade(x - 28, y, x + 28, 415, (a, b) => { double u = Math.Abs(a - x) / 27.0, v = (b - y) / 12.0; if (u > 1 || v < 1 && Math.Pow(u, 3) + Math.Pow(1 - v, 2) > 1) return Rgba.Clear; return b - y > 6 && u < .8 && Wrap(a - x, 9) == 0 ? C("182036") : q; }); } c.Rim(0, -1, Old[4]); return c;
    }
}

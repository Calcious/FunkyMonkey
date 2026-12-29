using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rap;
namespace EnvironmentForge;

/// <summary>Graffiti Dojo: an abandoned subway station turned training hall, twice. rap_dojo under paper lamps and daylight from a cave-in; rap_cypher with the lights out and one warm spot on the station sign.</summary>
public static class RapDojo
{
    const double W = 28, Mid = 14, P = .2, SignY = 5;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x) => (int)((At(x, P) + 1) * 32);

    public static Location Dojo(string root) => Build(root, "rap_dojo", "Graffiti Dojo", false);
    public static Location Cypher(string root) => Build(root, "rap_cypher", "The Cypher", true);

    static Location Build(string root, string id, string name, bool dark)
    {
        var L = new Location(root, id, name, W); var paint = Paint(L); PixelCanvas wall = Wall(L), near = Near(L, dark); PaintOn(wall, paint, .82, .74); Neon.Calm(wall, 4.3, 1.4, .5, C("0B0D11"));
        PixelCanvas D(PixelCanvas c, double keep = .3) => dark ? Out(c, keep) : c;
        if (dark) { var lit = wall; wall = Out(wall, .27, .3); Spill(wall, lit); near = Out(near, .3); }
        else { Glow(wall, Px(21.4), Y(8.2), 190, 190, C("BFE0A8"), .34); foreach (double x in new[] { 5.0, 11.3, 16.7 }) Glow(wall, Px(x), Y(7.6), 120, 130, C("F0B060"), .3); }
        L.Layer("wall", P, -60, wall); L.Layer("near", 0, -40, near);
        var g = Ground(Rust.Behind(Mid, (wall, P), (near, 0)), 1, 12, -.02, Marks, Front); if (dark) { g = Out(g, .36); Glow(g, X(Mid), 8, 230, 34, C("FFC878"), .4); } Plates(g, dark); L.Layer("ground", 0, -5, g); L.Layer("foreground", -.25, 50, Fore(L, dark));
        if (!dark) { var glow = Lit(paint, 9, 2.1); Fade(glow); L.Save("wall_glow.png", glow); L.Prop("wall_glow", "wall_glow.png", -1, -2.5, -59, pivot: "bottom-left", autoplay: false, loop: false, parallax: P); }
        L.Save("pass_train.png", PassTrain(dark)); L.Prop("pass_train", "pass_train.png", W + 4, -.05, -50, pivot: "bottom-left", autoplay: false, loop: false);
        L.Save("car.png", D(Car(false), .34)); L.Prop("car_l", "car.png", 5, 0, -12); L.Save("car_b.png", D(Car(true), .34)); L.Prop("car_r", "car_b.png", 23, 0, -12, flip: false);
        L.Save("sign_board.png", Sign(dark)); L.Prop("sign_board", "sign_board.png", Mid, 9.4, -12, pivot: "top-center");
        L.Save("boombox_lime.png", BoxLoop(66, 34, Lime, dark ? .8 : .86, 3, dark)); L.Save("boombox_sky.png", BoxLoop(56, 29, Sky, dark ? .75 : .82, 5, dark)); L.Save("boombox_tang.png", BoxLoop(46, 25, Tang, dark ? .75 : .82, 7, dark)); L.Save("crates.png", D(Crates(), .34));
        L.Prop("crates_l", "crates.png", 8.75, 0, -19); L.Prop("crates_r", "crates.png", 19.25, 0, -19, flip: true); foreach (var (f, x, y, i) in new[] { ("lime", 8.75, .75, 0), ("sky", 19.25, .75, 1), ("tang", 8.75, 1.83, 2), ("tang", 19.35, 1.68, 3), ("sky", 1.05, 3.3, 4), ("lime", 26.95, 3.3, 5) }) L.Prop("boombox_" + i, $"boombox_{f}.png", x, y - (dark ? 0 : 0), i > 3 ? -21 : -18, 16, 5.33);
        L.Save("shelf.png", D(Shelf(), .34)); L.Prop("shelf_l", "shelf.png", 1.05, 2.85, -22); L.Prop("shelf_r", "shelf.png", 26.95, 2.85, -22);
        L.Save("bamboo.png", D(Grove(), .3)); L.Prop("bamboo", "bamboo.png", At(21.6, P), -.3, -52, 16, 4, parallax: P); L.Prop("bamboo_b", "bamboo.png", At(10.4, P), -1.5, -53, 16, 3.4, parallax: P, flip: true);
        if (dark)
        {
            L.Save("spotlight.png", Spot(360, 236, 0, .58, C("FFD08A"), 150, 1.2, 16, true)); L.Prop("spotlight", "spotlight.png", Mid, 10, -14, 16, 3, "top-center"); L.Save("motes.png", Rust.Dust(224, 160, 26, 3, C("FFD890"))); L.Prop("motes", "motes.png", Mid, 3.9, -13, 24, 4);
        }
        else
        {
            L.Save("lantern_a.png", LanternLoop(72, 104, 30, 17, C("8A2A1A"), 0, .9, 1)); L.Save("lantern_b.png", LanternLoop(56, 92, 34, 11.5, C("24603A"), 1, .86, 2)); foreach (var (x, f, i) in new[] { (3.4, "b", 0), (5.1, "a", 1), (6.9, "b", 2), (21.3, "b", 3), (23.0, "a", 4), (24.8, "b", 5) }) L.Prop("lantern_" + i, $"lantern_{f}.png", x, 9.9, -24, 16, 5 + i % 3 * .5, "top-center");
            L.Save("tube.png", Tube()); L.Prop("tube_l", "tube.png", 10.3, 9.6, -25, 32, 8, "top-center"); L.Prop("tube_r", "tube.png", 17.7, 9.6, -25, 32, 7, "top-center", flip: true);
            L.Save("daylight.png", Rust.ShaftSprite(260, 330, 120, 214, -.34, 0, C("C8E8B0"), 62, 4)); L.Prop("daylight", "daylight.png", 20.4, -.05, -16); L.Save("motes.png", Rust.Dust(224, 160, 20, 3, C("D8E8B0"))); L.Prop("motes_l", "motes.png", 9.5, 3.6, -15, 24, 4); L.Prop("motes_r", "motes.png", 20, 3.2, -15, 24, 5, flip: true);
        }
        L.Save("steam.png", Steam(90, 130, 16, dark ? C("5A5048") : C("A8B4B0"), dark ? 50 : 58, 4)); L.Prop("steam_l", "steam.png", At(12.3, P), .2, -51, 16, 6, parallax: P); L.Prop("steam_r", "steam.png", At(17.2, P), .1, -51, 16, 7, parallax: P, flip: true);
        L.Save("drip.png", Rust.Drip(230)); L.Prop("drip_a", "drip.png", 12.05, 0, -14, 20, 9); L.Prop("drip_b", "drip.png", 25.9, 1.6, -30, 20, 7);
        L.Save("edge_wall.png", D(EdgePost(), .4)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(3, dark ? .5 : 1, Ramp("0B0E10 151B1E 22302E 34483F 4C6455 6E8A72 94AE8E")); L.Slices("carroof", a, b, d); (a, b, d) = Deck(4, 1); L.Slices("signbox", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("car_left", 2.5, 2.6, 5, "carroof"); L.Platform("car_right", 20.5, 2.6, 5, "carroof"); L.Platform("sign", 10.5, SignY, 7, "signbox");
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(20, 0), ["bossStage"] = new(14, SignY), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        if (dark) { L.Light(14, 6.4, "#FFD08A", 6, .8); L.Light(8.75, 1.4, "#B6E34A", 3, .4); L.Light(19.25, 1.4, "#4FB8F0", 3, .4); }
        else { L.Light(14, 6.4, "#F0C078", 8, .4); L.Light(5, 6.6, "#F0A850", 5, .45); L.Light(23, 6.6, "#F0A850", 5, .4); L.Light(20.6, 3.5, "#BFE8A0", 6, .35); }
        L.MaxRise = 2.6; L.WriteJson(); return L;
    }
    /// <summary>Light on the paint gets weaker inside the lane, so the fighters stay in front.</summary>
    internal static void Fade(PixelCanvas c, double top = 4.6, double low = 1.2, double keep = .4) { for (int y = 0; y < c.Height; y++) { double wy = Location.Top - y / 32.0, k = 1 - (1 - keep) * Math.Clamp((top - wy) / (top - low), 0, 1); for (int x = 0; x < c.Width; x++) { var p = c.Px[y * c.Width + x]; if (p.A > 0) c.Px[y * c.Width + x] = p.WithAlpha((byte)(p.A * k)); } } }
    static void Spill(PixelCanvas c, PixelCanvas lit)
    {   // the spot also catches the crest behind the sign
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { double u = (x - Px(Mid)) / 165.0, v = (y - Y(5.7)) / 112.0, d = Math.Sqrt(u * u + v * v); if (d >= 1.25) continue; double k = Rust.Step(d < .8 ? .95 - d * .3 : (1.25 - d) / .45 * .7, x, y, 7); var q = lit.Get(x, y); q = new((byte)Math.Min(255, q.R * 1.12), (byte)(q.G * .92), (byte)(q.B * .66)); Rust.Put(c, x, y, Rgba.Lerp(c.Get(x, y), q, k)); }
    }

    static PixelCanvas Wall(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width; var tile = Ramp("0B0E12 151B20 222C32 33424A 48605F 688680 90AAA0 C4D4C4"); int spring = Y(7.35);
        // barrel vault with ribs, tiles running round it
        c.Shade(0, 0, w, spring, (x, y) => { int bay = Wrap(x - Px(Mid) + 80, 160); double v = (spring - y) / 100.0, t = .34 - v * .16; if (bay < 14) return Pick(Conc, t + .14 + (bay < 2 ? .16 : bay > 11 ? -.14 : 0) - v * .1, x, y, .4); int j = (int)(Math.Pow(1 - Math.Min(1, v) * .7, 1.6) * 60); return Pick(tile, t + (j % 4 == 0 ? -.1 : 0) + (Wrap(bay + j / 4 % 2 * 6, 12) == 0 ? -.08 : 0) + (Fbm(x / 50.0, y / 30.0, 4, 3) - .5) * .4, x, y, .4); });
        // the cave-in: broken edge, night-pale daylight, roots
        var night = Ramp("20363C 3C6060 6A9088 A2C2A4 D6E6BC F2F2D2"); double Hole(int x, int y) { int j = y / 7, i = (x + j % 2 * 6) / 12; double cx = Px(22.2), bx = i * 12 - j % 2 * 6 + 6, by = j * 7; return 84 - Math.Abs(bx - cx) - Math.Max(0, by - 26) * 1.15 - Hash(i, j, 8) * 26 - Hash(i / 2, 3, 5) * 12; }
        c.Shade(Px(19), 0, Px(25.4), spring - 8, (x, y) => { double h = Hole(x, y); if (h <= 0) return h > -13 && Hash(x / 5, y / 4, 6) > .62 ? Conc[2] : Rgba.Clear; if (Hole(x, y - 3) <= 0 || Hole(x - 3, y) <= 0) return Conc[1]; if (Hole(x, y + 2) <= 0 || Hole(x + 2, y) <= 0) return Conc[7]; double v = y / 70.0; return Pick(night, .5 + v * .4 - Math.Abs(x - Px(22.2)) / 260.0 + (Fbm(x / 40.0, y / 12.0, 6, 3) - .5) * .4, x, y, .8); });
        foreach (var (hx, hy, hl) in new[] { (20.9, 20.0, 26.0), (22.0, 12, 20), (23.1, 22, 30) }) c.Line(new(Px(hx), hy), new(Px(hx) + 7, hy + hl), Steel[2]); for (int k = 0; k < 9; k++) { double x = Px(20.7) + k * 10 + Hash(k, 1, 4) * 8, y = 30 + Hash(k, 2, 4) * 26; for (int j = 0; j < 14 + Hash(k, 3, 4) * 44; j++) c.Set((int)(x + Math.Sin(j * .16 + k) * 2.4), (int)y + j, Bam[j % 9 < 2 ? 3 : 1]); }
        // tiled wall with cornice, mosaic frieze and shallow arches
        c.Shade(0, spring, w, 415, (x, y) => Tiles(x, y, .47, 6, tile)); c.Rect(0, spring - 5, w, 5, Conc[3]); c.Rect(0, spring - 5, w, 1, Conc[5]); c.Rect(0, spring, w, 2, Conc[0]); c.Shade(0, spring + 4, w, spring + 15, (x, y) => { int i = Wrap(x, 24), j = y - spring - 4; if (j is 0 or 11) return Bam[3]; int k = Math.Abs(i - 12); return k + j < 14 && k + 11 - j < 14 ? (k < 3 ? Gold[4] : Gold[2]) : Bam[(x / 2 + y / 2) % 2 == 0 ? 1 : 2]; });
        for (double u = -4; u <= 4; u++) { int cx = Px(Mid + u * 5) + 80; c.Rect(cx - 7, spring + 18, 14, 416, Conc[2]); c.Shade(cx - 7, spring + 18, cx + 6, 415, (x, y) => Pick(tile, .34 + (x == cx - 7 ? .24 : x == cx + 6 ? -.2 : 0) + ((y - spring) % 14 == 0 ? -.14 : 0), x, y, .3)); c.Rect(cx - 9, spring + 16, 18, 5, Conc[4]); c.Rect(cx - 9, spring + 16, 18, 1, Conc[6]); }
        // foot: ledge, far rail, black pit
        c.Shade(0, Y(1.0), w, 415, (x, y) => y < Y(1.0) + 2 ? Conc[5] : y < Y(1.0) + 6 ? Conc[2] : Pick(Conc, .13 + Rust.Damp(x, y, 8) * .3, x, y, .5)); foreach (double y in new[] { .55, .3 }) { c.Rect(0, Y(y), w, 2, Steel[4]); c.Rect(0, Y(y) + 2, w, 2, Ink); } return c;
    }

    /// <summary>All paint of the far wall on its own sheet; the same sheet becomes the glowing version.</summary>
    static PixelCanvas Paint(Location L)
    {
        var c = L.NewLayer(P); int w = c.Width; double cx = Px(Mid), cy = Y(5.55); 
        foreach (var (x, y, r, q, i) in new[] { (3.2, 5.6, 34.0, Jade, 1), (7.0, 4.4, 26.0, C("2C78C8"), 2), (21.4, 4.6, 30.0, C("A04A24"), 3), (25.4, 5.9, 30.0, C("2C6AA0"), 4), (10.0, 3.0, 17.0, C("8A5A20"), 5), (18.2, 2.9, 18.0, Jade, 6) }) Splat(c, Px(x), Y(y), r, q, i);
        Tag(c, "YEAH", Px(8.2), Y(3.1), 15, Tang, 3, 1.3); Tag(c, "UH", Px(16.8), Y(3.2), 17, Sky, 6, 1.4); Tag(c, "DOKKO", Px(18.6), Y(2.0), 11, C("9BB88A"), 7, 1); Tag(c, "KUMADO", Px(7.6), Y(1.9), 10, C("C8B47A"), 11, 1);
        // crest of the school: a brushed ring with bamboo growing through it
        c.Shade((int)cx - 110, (int)cy - 110, (int)cx + 110, (int)cy + 110, (x, y) => { double dx = x + .5 - cx, dy = y + .5 - cy, d = Math.Sqrt(dx * dx + dy * dy), a = Frac(Math.Atan2(dy, dx) / Tau + .3), wd = 15 * (1 - a * .62), mid = 82 + Math.Sin(a * 9) * 2.4; if (a > .955) return Rgba.Clear; double e = Math.Abs(d - mid); if (e > wd + 2.4) return Rgba.Clear; double bristle = Noise(d / 1.7, a * 26, 5); if (a > .5 && bristle < (a - .5) * 1.25) return Rgba.Clear; if (e > wd) return C("14110F"); return d < mid - wd * .3 ? Gold[6] : d < mid + wd * .4 ? GoldC : Tang; });
        foreach (var (x, h, r, l) in new[] { (-34.0, 138.0, 6.5, .8), (6, 160, 8.0, 1.0), (40, 126, 5.5, .72) }) { c.Limb(new(cx + x, cy + 70), new(cx + x + 5, cy + 70 - h), r + 2, r + 1.4, C("14110F")); Cane(c, new(cx + x, cy + 70), new(cx + x + 5, cy + 70 - h), r, Bam, l, (int)h, 27); }
        foreach (var (x, y, i) in new[] { (-30.0, -40.0, 1), (14, -66, 2), (45, -34, 3), (-24, 14, 4), (50, 10, 5), (6, -20, 6) }) { var o = new PixelCanvas(w, 416); Leaves(o, cx + x, cy + y, 6, 30, Bam, 1.1, i); Outline(o, C("14110F")); c.Blit(o, 0, 0); }
        Piece(c, "DOKKO", Px(1.1), Y(6.6), 47, Skyey, 11); Piece(c, "SUMI", Px(20.2), Y(6.6), 50, Tangy, 24, wild: .8); Piece(c, "OK", Px(26.9), Y(5.0), 36, Limey, 4, arrow: false); Crown(c, Px(4.2), Y(6.75), 11, GoldC, Ink); 
        for (int k = 0; k < 5; k++) c.Ellipse(new(Px(9.4) + k * 9, Y(6.9) - k % 2 * 6), 3.4 - k * .4, 3.4 - k * .4, k % 2 == 0 ? Tang : Lime); return c;
    }

    static PixelCanvas Near(Location L, bool dark)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0);
        c.Shade(0, 0, w, Y(9.35), (x, y) => Pick(Conc, .26 + Rust.Damp(x, y, 3) * .5, x, y, .5)); c.Rect(0, Y(9.35), w, 3, Conc[1]); c.Rect(0, Y(9.35) - 1, w, 1, Conc[4]); foreach (var (y, r, m) in new[] { (9.6, 4, Steel), (9.86, 3, Brick) }) for (int x = 0; x < w; x++) for (int k = 0; k < r * 2; k++) c.Set(x, Y(y) + k - r, Wrap(x + r * 30, 150) < 6 ? m[5] : m[k == 0 ? 4 : k < r ? 3 : 1]);
        foreach (double wx in new[] { 1.05, 9.35, 18.65, 26.95 })
        {   // steel columns, their feet bound with rope and split bamboo
            int x0 = X(wx) - 12; c.Shade(x0, Y(9.35), x0 + 23, fy, (x, y) => { int i = x - x0; double t = i < 2 ? .7 : i < 5 ? .5 : i > 20 ? .1 : i > 17 ? .22 : i is 7 or 16 ? .16 : .36; if (i is 3 or 20 && (y % 12) < 2) t += .2; double r = Fbm(x / 7.0, y / 15.0, 5, 3); return r > .6 ? Pick(Brick, t, x, y, .4) : Pick(Steel, t, x, y, .3); }); for (int k = 0; k < 4; k++) { int y = Y(9.35) + k * 5; c.Rect(x0 - 14 + k * 3, y, 52 - k * 6, 5, Steel[3 - k / 2]); if (k == 0) c.Rect(x0 - 14, y, 52, 1, Steel[5]); }
            c.Shade(x0 - 3, Y(2.4), x0 + 26, Y(.1), (x, y) => { int s = Wrap(x - x0 + 3, 6); if (y < Y(2.4) + 2 || y > Y(.1) - 2) return Wood[4]; int k = (y - Y(2.4)) % 34; if (k is > 13 and < 20) return (x + y) % 4 < 2 ? Gold[4] : Gold[2]; return Pick(Bam, (s == 0 ? .1 : s < 3 ? .5 : .34) + ((y + (x - x0 + 3) / 6 * 9) % 26 == 0 ? .16 : 0) - (x - x0) / 130.0, x, y, .3); }); c.Rect(x0 - 6, Y(.1), 36, 4, Conc[3]);
            c.Rect(x0 + 2, Y(5.9), 20, 26, C("1B3823")); c.Rect(x0 + 2, Y(5.9), 20, 1, Bam[4]); RapAlley.Plain(c, "9", x0 + 8.5, Y(5.9) + 6, 14, Cream, 0, .11);
        }
        c.Rect(0, Y(.18), w, fy - Y(.18), Conc[1]); c.Rect(0, Y(.18), w, 1, Conc[4]); Neon.Calm(c, 4, 1.2, .62, C("0B0D11")); return c;
    }

    // ---------- trains ----------
    /// <summary>Body of a subway car from the side at any length. Shared by the wreck, the passing train and the ring.</summary>
    internal static void Coach(PixelCanvas c, int x0, int y0, int w, int h, Rgba[] m, double tone, double lit, int seed, bool people, double broken = 0)
    {
        c.Shade(x0, y0, x0 + w - 1, y0 + h - 1, (x, y) =>
        {
            int a = x - x0, b = y - y0; double v = b / (double)h; if (b < 6 && (a < 6 - b || a >= w - 6 + b)) return Rgba.Clear; double t = b < 2 ? .74 : v < .13 ? .5 : v < .16 ? .2 : v < .62 ? .46 : (b % 5 == 0 ? .3 : b % 5 == 1 ? .56 : .44) - (v - .62) * .4; if (a < 2) t += .15; if (a > w - 3) t -= .2; t += (Fbm(x / 30.0, y / 22.0, seed, 3) - .5) * .22; if (v > .64 && v < .69) return Pick(Bam, .5 * tone + .1, x, y, .3); return Pick(m, t * tone, x, y, .4);
        });
        int wy = y0 + (int)(h * .22), wh = (int)(h * .34), n = Math.Max(2, w / 46), gap = (w - 12) / n; for (int k = 0; k < n; k++)
        {
            int x = x0 + 8 + k * gap, ww = gap - 12; bool door = k % 3 == 1; int yy = door ? y0 + (int)(h * .14) : wy, hh = door ? (int)(h * .8) : wh; c.Rect(x - 2, yy - 2, ww + 4, hh + 4, Rgba.Lerp(Ink, m[2], tone)); c.Rect(x - 2, yy - 2, ww + 4, 1, Rgba.Lerp(Ink, m[5], tone)); int gh = door ? (int)(h * .42) : wh;
            if (door) { c.Rect(x, yy, ww, hh, Rgba.Lerp(Ink, m[3], tone)); c.Rect(x + ww / 2, yy, 1, hh, Ink); }
            bool on = Hash(k, 3, seed) > broken; c.Shade(x + (door ? 2 : 0), yy + (door ? 3 : 0), x + ww - 1 - (door ? 2 : 0), yy + gh - 1, (a, b) => { if (door && Math.Abs(a - x - ww / 2) < 3) return Rgba.Lerp(Ink, m[3], tone); if (lit <= 0 || !on) { return (a - x + b - yy) % 17 < 3 ? Steel[3] : Steel[1]; } double u = (b - yy) / (double)gh; return Pick(Paper, lit * (.98 - u * .36), a, b, .5); });
            if (people && on && lit > 0) for (int j = 0; j < 1 + (int)(Hash(k, 5, seed) * 3); j++) { double hx = x + 5 + Hash(k, j + 6, seed) * (ww - 10), r = h * .055; if (door && Math.Abs(hx - x - ww / 2) < 5) continue; for (int b = yy + (int)(gh * .42); b < yy + gh; b++) for (int a = (int)(hx - r * 2); a <= hx + r * 2; a++) { double du = (a + .5 - hx) / r, dv = (b - yy - gh * .55) / r; if ((du * du + dv * dv < 1 || dv > .9 && Math.Abs(du) < 1.7) && a > x + 1 && a < x + ww - 2) Rust.Put(c, a, b, C("3A1E12")); } }
        }
    }

    static PixelCanvas PassTrain(bool dark)
    {
        const int w = 832, h = 122; var c = new PixelCanvas(w, h); for (int k = 0; k < 4; k++) { int x = k * 208; Coach(c, x + 3, 6, 202, 98, Steel, .92, .92, 20 + k, true); c.Rect(x, 30, 3, 66, Ink); c.Rect(x + 205, 30, 3, 66, Ink); foreach (int o in new[] { 24, 142 }) { c.Rect(x + o, 104, 44, 7, Steel[1]); foreach (int q in new[] { 9, 33 }) c.Ellipse(new(x + o + q, 112), 7.5, 7.5, (u, v) => u * u + v * v > .7 ? Steel[4] : u * u + v * v < .12 ? Steel[5] : Steel[1]); } c.Rect(x + 72, 104, 62, 10, Steel[1]); }
        var p = new PixelCanvas(w, h); Piece(p, "BONZU", 14, 62, 32, Tangy, 5); Splat(p, 176, 74, 15, C("2C78C8"), 4); Piece(p, "YEAH", 226, 60, 34, Limey, 9); Piece(p, "KUMADO", 420, 62, 31, Skyey, 12, arrow: false); Piece(p, "UH", 640, 58, 38, Creamy, 3); Piece(p, "OK", 748, 58, 37, Goldy, 8, arrow: false); Tag(p, "DOKKO", 370, 70, 11, Tang, 3, 1.1); Crown(p, 712, 70, 10, GoldC, Ink); for (int i = 0; i < w * h; i++) if (p.Px[i].A > 0 && (c.Px[i].A == 0 || i / w > 103)) p.Px[i] = Rgba.Clear; PaintOn(c, p, .95, dark ? .62 : .9);
        if (dark) for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { var q = c.Get(x, y); if (q.A == 0) continue; bool win = q.R > 180 && q.B < 190 && y < 64; if (!win) Rust.Put(c, x, y, Rgba.Lerp(C("08080B"), q, .62)); }
        return c;
    }

    /// <summary>Wreck beside the platform, now a dormitory: paper in the window frames, a dim lamp inside, every inch tagged.</summary>
    static PixelCanvas Car(bool other)
    {
        var m = Ramp("0B0E10 151B1E 22302E 34483F 4C6455 6E8A72 94AE8E"); var c = new PixelCanvas(160, 83); Coach(c, 0, 8, 160, 69, m, .72, .42, other ? 9 : 4, false, .3); foreach (int o in new[] { 14, 112 }) { c.Rect(o, 74, 36, 5, Steel[1]); foreach (int q in new[] { 8, 28 }) c.Ellipse(new(o + q, 78), 5.5, 5, Steel[2]); } c.Rect(0, 80, 160, 3, Ink);
        var p = new PixelCanvas(160, 83); if (!other) { Splat(p, 122, 58, 14, C("8A3E26"), 3); Piece(p, "BONZU", 14, 46, 25, Limey, 6, arrow: false); Tag(p, "YO", 124, 50, 11, Sky, 2, 1); } else { Splat(p, 30, 56, 15, C("24608A"), 7); Piece(p, "YEAH", 32, 45, 26, Tangy, 12, arrow: false); Tag(p, "UH", 10, 52, 10, Lime, 5, 1); } for (int i = 0; i < p.Px.Length; i++) if (i / 160 > 73) p.Px[i] = Rgba.Clear; PaintOn(c, p, .85, .7); return c;
    }

    static PixelCanvas Sign(bool lit)
    {
        var c = new PixelCanvas(232, 176); int top = (int)((9.4 - SignY) * 32); foreach (int x in new[] { 14, 214 }) { Chain(c, x + 1, 0, top, Steel); } int y0 = top + 8; Kit.Box(c, 6, y0, 220, 26, Steel, 1); c.Rect(9, y0 + 3, 214, 20, C("152A1C")); c.Rect(9, y0 + 3, 214, 1, Bam[4]); c.Rect(9, y0 + 22, 214, 1, Bam[4]);
        double w = TextWidth("KUMADO", 12, .42); RapAlley.Plain(c, "KUMADO", 116 - w / 2, y0 + 7, 12, Cream, .42, .11); foreach (int x in new[] { 24, 208 }) { c.Ellipse(new(x, y0 + 13), 8, 8, x < 100 ? Leaf : Tang); RapAlley.Plain(c, x < 100 ? "9" : "5", x - 2.6, y0 + 9, 8, Ink, 0, .13); } var p = new PixelCanvas(232, 176); Tag(p, "YO", 178, y0 + 6, 9, Sky, 2, .9, false); Splat(p, 48, y0 + 5, 6, Tang, 5); PaintOn(c, p, .85); if (!lit) for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(Ink, c.Px[i], .8); return c;
    }

    static PixelCanvas Crates() { var c = new PixelCanvas(92, 32); Crate(c, 4, 9, 40, 22, 5, .62); Crate(c, 47, 9, 41, 22, 6, .62); return c; }
    static PixelCanvas Shelf() { var c = new PixelCanvas(72, 15); c.Rect(2, 0, 68, 4, Wood[4]); c.Rect(2, 0, 68, 1, Wood[5]); c.Rect(2, 4, 68, 1, Wood[1]); foreach (int x in new[] { 10, 56 }) for (int k = 0; k < 9; k++) c.Rect(x, 5 + k, 9 - k, 1, Steel[2]); return c; }
    static PixelCanvas Grove() => PixelCanvas.Strip(Frames(16, 120, 226, (c, i, t) => { double s = Math.Sin(t * Tau); foreach (var (x, h, r, l, k) in new[] { (30.0, 180.0, 2.6, .44, 1), (52, 214, 3.4, .56, 2), (74, 160, 2.4, .4, 3), (90, 196, 2.8, .5, 4) }) { Cane(c, new(x, 226), new(x + (k % 2 == 0 ? 6 : -5) + s * 1.2, 226 - h), r, Bam, l, k * 5, 24); for (int j = 0; j < 4; j++) Leaves(c, x + (k % 2 == 0 ? 6 : -5) * (1 - j * .22) + s, 226 - h + 6 + j * 20, 4, 21, Bam, l + .14, k * 10 + j, s); } }));
    /// <summary>Work tube on two chains, humming; it dims twice in a long loop.</summary>
    static PixelCanvas Tube() => PixelCanvas.Strip(Frames(32, 150, 116, (c, i, t) =>
    {
        double g = i is 12 or 14 ? .75 : i == 13 ? .6 : i == 26 ? .8 : 1; foreach (int x in new[] { 40, 108 }) Chain(c, x, 0, 30, Steel); for (int y = 36; y < 116; y++) for (int x = 0; x < 150; x++) { double u = Math.Abs(x + .5 - 75) / (42 + (y - 36) * .4), v = (y - 36) / 80.0; if (u > 1) continue; double s = Rust.Step((1 - v) * (1 - v) * (1 - u * u * u), x, y, 7); if (s > 0) c.Set(x, y, C("F0E0A8").WithAlpha((byte)(82 * g * s))); } c.Rect(32, 29, 86, 4, Steel[4]); c.Rect(32, 29, 86, 1, Steel[6]); c.Rect(34, 33, 82, 3, Rgba.Lerp(Paper[4], C("FFF8DC"), g));
    }));

    static void Marks(PixelCanvas c)
    {
        c.Shade(0, 4, c.Width, 9, (x, y) => Wrap(x, 4) < 2 && y % 3 != 0 ? C("8A6A2A").WithAlpha(170) : C("5A4620").WithAlpha(120)); Mat(c, 9.9, 3.3, 11, 27, 2, .6); Mat(c, 15.2, 3.0, 12, 26, 5, .56); FloorText(c, "KUMADO", 1.0, 10, 26, Lime, .26, 6); FloorText(c, "YEAH", 20.6, 10, 28, Sky, .26, 8); Splat(c, X(7.6), 18, 15, Tang.WithAlpha(100), 3, .34, false); Splat(c, X(19.4), 20, 12, Lime.WithAlpha(90), 5, .34, false); FloorText(c, "UH", 11.0, 12, 24, C("2A1C14"), .6, 3); FloorText(c, "OK", 16.3, 13, 22, C("2A1C14"), .6, 4);
    }
    static void Plates(PixelCanvas c, bool dark) { for (int x = 128; x < c.Width; x += 256) { double w = TextWidth("KUMADO", 7, .42); var o = new PixelCanvas(120, 12); RapAlley.Plain(o, "KUMADO", 60 - w / 2, 2, 7, Rgba.Lerp(Ink, Cream, dark ? .16 : .42), .42, .1); c.Blit(o, x - 60, 41); } }
    static Rgba Front(int x, int y)
    {   // platform face: mosaic band, name plates, cable tray, dark bed
        if (y < 36) return Conc[1]; if (y < 58) { int b = Wrap(x, 256); if (b is > 84 and < 172 && y is > 39 and < 54) return b is 85 or 171 || y is 40 or 53 ? Gold[3] : Bam[1]; if (y is 37 or 56) return Bam[2]; return Tiles(x, y, .3, 9, Conc, 10, 6, .06); } if (y is 60 or 66) return Steel[3]; if (y is > 60 and < 66) return (x / 3) % 20 == 0 ? Steel[4] : Steel[1]; return Pick(Conc, .12 - (y - 66) / 300.0, x, y, .6);
    }
    static PixelCanvas Fore(Location L, bool dark)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var f = new PixelCanvas(w, 416); var d = C("050606"); var m = Enumerable.Repeat(d, 8).ToArray(); foreach (var (x, s) in new[] { (30.0, 1), (w - 40.0, 2) }) for (int k = 0; k < 4; k++) { double a = x + (k - 1.5) * 24; f.Limb(new(a, 416), new(a + (k - 1.5) * 8, 330 - Hash(k, s, 3) * 40), 2.6, 2, d); Leaves(f, a + (k - 1.5) * 7, 340 - Hash(k, s, 3) * 30, 6, 26, m, 1, k + s * 7); }
        for (int k = 0; k < 7; k++) { int x = 170 + k * 120 + (int)(Hash(k, 1, 6) * 50); if (x > w - 120) break; for (int j = 0; j < 2 + k % 3; j++) { f.Rect(x + j * 9, Y(-1.72) + j % 2 * 2, 7, 24, d); f.Rect(x + j * 9 + 2, Y(-1.72) - 3 + j % 2 * 2, 3, 3, d); } } f.Rim(0, -1, dark ? C("241C14") : C("2C4438")); c.Blit(f, 0, 0); return c;
    }
}

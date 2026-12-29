using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Punk;
namespace EnvironmentForge;

/// <summary>Riot Ruins: the alley behind his stage. punk_ruins is lit from behind, by the show: the stage lights throw the shadow of the circled A on the back of the cloth. punk_bins is the same picture after he shot out the lights: moon, embers, and five bins.</summary>
public static class PunkRuins
{
    const double W = 28, Mid = 14, GapL = 9.7, GapR = 18.3;
    public static readonly double[] Bins = { 4, 9, 14, 19, 24 };
    static int Px(double x, double p) => (int)((x - (Mid - 10) * p + 1) * 32);
    static double At(double x, double p) => x - (Mid - 10) * p;

    public static Location Ruins(string root) => Build(root, "punk_ruins", "Riot Ruins", false);
    public static Location Dark(string root) => Build(root, "punk_bins", "Dumpster Dive", true);

    static Location Build(string root, string id, string name, bool dark)
    {
        var L = new Location(root, id, name, W); var paint = Tags(L); var near = Near(L, dark); Paint(near, paint, .9, .8); Neon.Calm(near, 4.4, 1.6, .6, Murk);
        var sky = PunkBack.Sky(L, .92, dark ? PunkBack.Dead : PunkBack.Night, 4, 31, dark ? .5 : .8, (Px(16.4, .92), Y(7.75), 24)); if (!dark) foreach (var (x, ang, s) in new[] { (11.0, -30.0, .3), (12.6, -9, .42), (15.2, 12, .42), (17.0, 33, .3) }) Beam(sky, new(Px(x, .92), Y(4.4)), ang, 260, .1, 5, C("E8ECC0"), s);
        var far = L.NewLayer(.62); PunkBack.Skyline(far, dark ? Ramp("0A141A 0E1B22 12232B 1C343C") : Ramp("101E22 16292C 1D3536 34564C"), dark ? Ramp("060C10 09131A 0D1A21 152A32") : Ramp("0A1417 0E1C20 142829 26443E"), 5.4, 4.2, 5, dark ? C("5A8080") : C("D8C878"), dark ? .03 : .2); var mid = Stage(L, dark); Neon.Calm(mid, 4.9, 2.4, dark ? .7 : .46, Murk);
        if (dark) { near = Moonlit(near, .52); Moonfall(near); }
        L.Layer("sky", .92, -100, sky); L.Layer("far", .62, -80, far); L.Layer("mid", .3, -60, mid); L.Layer("near", 0, -40, near);
        var g = Ground(Rust.Behind(Mid, (sky, .92), (far, .62), (mid, .3), (near, 0)), 0, 14, .06, c => { CircleFloor(c); }, Kerb); if (dark) { g = Moonlit(g, .6); foreach (double x in Bins) Glow(g, X(x), 6, 60, 26, C("B8DCD0"), .42); } L.Layer("ground", 0, -5, g); L.Layer("foreground", -.25, 50, PunkBack.Alley(L, dark ? C("24403E") : C("5A6440"), 4));
        if (!dark) { L.Save("wall_glow.png", Burning(paint)); L.Prop("wall_glow", "wall_glow.png", -1, -2.5, -39, pivot: "bottom-left", autoplay: false, loop: false); }
        // the five bins: same drawing as the hazards, foot on the floor
        L.Save("bin.png", Bin(dark)); for (int i = 0; i < 5; i++) L.Prop("bin_" + i, "bin.png", Bins[i], 0, -9);
        L.Save("scaffold.png", dark ? Moonlit(Scaffold(160, 84, 6, .8, 3), .6) : Scaffold(160, 84, 6, .8, 3)); L.Prop("scaffold_l", "scaffold.png", 5, 0, -13); L.Prop("scaffold_r", "scaffold.png", 23, 0, -13, flip: true);
        L.Save("lamp.png", SwingLamp(170, 210, 104, dark ? 1.2 : 2.6, C("F0DC90"), 92, dark)); L.Prop("lamp_l", "lamp.png", 10.6, 10.5, -14, 32, 8, "top-center"); L.Prop("lamp_r", "lamp.png", 17.4, 10.5, -14, 32, 7, "top-center", flip: true);
        if (!dark) { L.Save("crowd.png", Crowd(0, false, dark ? C("3C5E66") : C("F0E68C"), dark ? .4 : .5)); foreach (var (x, i) in new[] { (10.0, 0), (18.6, 1) }) L.Prop("crowd_" + i, "crowd.png", At(x, .3), 1.75, -57, 12, dark ? 2 : 17.6, parallax: .3, flip: i == 1); }
        L.Save("steam.png", Steam(80, 130, 16, dark ? C("6E9498") : C("A8B090"), dark ? 44 : 60, 4)); L.Prop("steam_a", "steam.png", 21.7, 0, -30, 16, 6); L.Prop("steam_b", "steam.png", 1.6, 0, -30, 16, 5, flip: true);
        L.Save("tail.png", dark ? Moonlit(TailHole(.8), .7) : TailHole(.8)); L.Prop("tail_hole", "tail.png", 6.6, 0, -20, 32, 12); L.Save("drip.png", Rust.Drip(150)); L.Prop("drip", "drip.png", 20.9, 0, -14, 20, 9);
        L.Save("window_fire.png", Fire(26, 30, 12, 7, dark ? .82 : .9, dark ? .8 : .9)); L.Prop("window_fire", "window_fire.png", 8.35, 7.02, -38, 12, 11); if (dark) { L.Save("small_fire.png", Fire(30, 26, 12, 9, .8, .74)); L.Prop("small_fire_a", "small_fire.png", At(12.7, .3), 1.8, -56, 12, 10, parallax: .3); L.Prop("small_fire_b", "small_fire.png", At(16.0, .3), 1.9, -56, 12, 9, parallax: .3, flip: true); L.Save("moonbeam.png", Rust.ShaftSprite(420, 320, 210, 330, -.34, 0, C("BFE0D8"), 44, 6)); L.Prop("moonbeam", "moonbeam.png", 13.2, 0, -12); }
        else { L.Save("drum.png", Drum(3, .72)); L.Prop("drum", "drum.png", 11.5, 0, -15, 12, 11); L.Save("sparks.png", Sparks(70, 170, 12, 24, 5)); L.Prop("sparks", "sparks.png", 11.5, 1.6, -14, 24, 9); }
        L.Save("motes.png", Rust.Dust(224, 160, 18, 3, dark ? C("A8D0C8") : C("E8E0A0"))); L.Prop("motes_l", "motes.png", 9.5, 3.9, -11, 24, 4); L.Prop("motes_r", "motes.png", 20, 3.7, -11, 24, 5, flip: true);
        L.Save("edge_wall.png", EdgePost(2, dark ? .42 : .8)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(0, dark ? .74 : 1); L.Slices("planks", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("scaffold_left", 2.5, 2.6, 5, "planks"); L.Platform("scaffold_right", 20.5, 2.6, 5, "planks");
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(20, 0), ["bossStage"] = new(14, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        if (dark) { L.Light(14, 6.5, "#A8D8D0", 9, .5); foreach (double x in Bins) L.Light(x, 1.6, "#C8E8DC", 2.4, .35); L.Light(8.35, 7.4, "#EE9440", 3, .4); }
        else { L.Light(14, 6.2, "#F0E68C", 8, .5); L.Light(11.5, 1.8, "#EE9440", 4, .5); L.Light(5, 6.6, "#C8E0A0", 5, .3); L.Light(23, 6.6, "#C8E0A0", 5, .3); }
        L.WriteJson(); return L;
    }

    static PixelCanvas Bin(bool dark) { var c = new PixelCanvas(64, 80); PunkBin.Closed(c, 0, 0, dark ? .96 : .7); if (dark) c.Rim(0, -1, C("E4F2E4"), (x, y) => c.Get(x, y) != default && y < 60); return c; }

    /// <summary>All paint of the two house walls; the same sheet becomes the burning version.</summary>
    static PixelCanvas Tags(Location L)
    {
        var c = L.NewLayer(0); CircleA(c, X(4.7), Y(7.15), 58, Purple, 3); Words(c, "NO MASTERS", X(19.15), Y(9.35), 24, Purple, 11, .12); Words(c, "NO MERCY", X(19.6), Y(7.75), 34, Purple, 22, .12);
        Scrawl(c, X(.8), Y(5.3), 60, 15, Toxic, 3, 1.4); Scrawl(c, X(24.6), Y(5.5), 76, 14, Toxic, 7, 1.4); Scrawl(c, X(7.3), Y(5.2), 50, 12, Toxic, 9, 1.2); return c;
    }

    static PixelCanvas Near(Location L, bool dark)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0), gl = X(GapL), gr = X(GapR);
        // torn house ends on both sides; bricks are missing towards the gap
        double Torn(int y, int s) => Math.Floor(Noise(y / 13.0, s, 4) * 3) * 6 + Math.Max(0, (Y(7.4) - y) * .13); c.Shade(0, 0, gl, fy, (x, y) => { double e = gl - Torn(y, 1); if (x > e) return Rgba.Clear; double t = .47 + (x > e - 3 ? .3 : x > e - 14 ? .08 : 0) - y / 2400.0; return Bricks(x, y, t, 31, .42); }); c.Shade(gr, 0, w, fy, (x, y) => { double e = gr + Torn(y, 2); if (x < e) return Rgba.Clear; double t = .47 + (x < e + 3 ? .3 : x < e + 14 ? .08 : 0) - y / 2400.0; return Bricks(x, y, t, 57, .42); });
        foreach (var (a, b) in new[] { (0, gl - 12), (gr + 12, w) }) { int y = Y(5.75); c.Rect(a, y, b - a, 5, Plaster[3]); c.Rect(a, y, b - a, 1, Plaster[6]); c.Rect(a, y + 5, b - a, 2, Ink); for (int x = a + 3; x < b; x += 13) if (Hash(x, 1, 5) > .2) c.Rect(x, y + 5, 5, 4, Plaster[2]); }
        // windows: one burns, one is barred, some boarded
        void Win(double wx, double wy, int kind, int s) { int x = X(wx) - 19, y = Y(wy), ww = 38, h = 52; c.Rect(x - 4, y - 5, ww + 8, h + 9, Plaster[2]); c.Rect(x - 4, y - 5, ww + 8, 1, Plaster[5]); c.Rect(x - 6, y + h, ww + 12, 4, Plaster[4]); c.Rect(x - 6, y + h, ww + 12, 1, Plaster[6]); c.Shade(x, y, x + ww - 1, y + h - 1, (a, b) => { if (kind == 2) return Rgba.Lerp(Scrap[2], Flame[4], Math.Clamp((b - y) / (double)h - .1 + (Noise(a / 6.0, b / 6.0, 3) - .5) * .5, 0, .8)); if (a == x + ww / 2 || (b - y) % 17 == 0) return Tin[1]; return Pick(Teal, .2 + ((a - x + b - y) % 19 < 3 ? .2 : 0) + (Hash((a - x) / 19, (b - y) / 17, s) - .5) * .16, a, b); }); if (kind == 0) for (int k = 0; k < 4; k++) { double r = (Hash(k, 1, s) - .5) * 12; c.Poly(new[] { new Pt(x - 3, y + 4 + k * 13 + r), new Pt(x + ww + 3, y + 4 + k * 13 - r), new Pt(x + ww + 3, y + 13 + k * 13 - r), new Pt(x - 3, y + 13 + k * 13 + r) }, (a, b) => Pick(Wood, .5 + (Noise(a / 12.0, b / 2.0, s + k) - .5) * .4, a, b, .3)); } if (kind == 1) for (int k = 2; k < ww; k += 7) { c.Rect(x + k, y, 2, h, Tin[4]); c.Rect(x + k, y, 1, h, Tin[6]); } if (kind == 2) { c.Rect(x + ww / 2, y, 2, h, Ink); c.Rect(x, y + 18, ww, 2, Ink); for (int j = 0; j < 40; j++) for (int i = -8; i < ww + 8; i++) if (Noise((x + i) / 5.0, j / 9.0, 4) > .4 + j / 80.0) { var q = c.Get(x + i, y - 5 - j); if (q.A > 0) Put(c, x + i, y - 5 - j, Rgba.Lerp(q, Ink, .55)); } } }
        Win(1.05, 8.9, 0, 3); Win(8.35, 8.6, 2, 5); Win(26.9, 9.0, 1, 7); Glow(c, X(8.35), Y(7.8), 70, 80, Flame[4], .4);
        // ground floor: shutters, doors, bills
        void Shutter(double x0, double x1, double top, int s) { int a0 = X(x0), a1 = X(x1), t = Y(top); c.Rect(a0 - 5, t - 9, a1 - a0 + 10, 9, Tin[3]); c.Rect(a0 - 5, t - 9, a1 - a0 + 10, 1, Tin[6]); c.Shade(a0, t, a1, fy - 1, (x, y) => { double dent = Math.Exp(-(Math.Pow((x - a0 - 40) / 16.0, 2) + Math.Pow((y - t - 44) / 16.0, 2))); int k = Wrap(y + (int)(dent * 5), 7); return Fbm(x / 13.0, y / 17.0, s, 3) > .58 ? Pick(Scrap, .42 + (k == 0 ? .2 : k == 6 ? -.2 : 0), x, y, .4) : Pick(Tin, .42 + (k == 0 ? .2 : k == 6 ? -.2 : 0) - dent * .2, x, y, .3); }); c.Rect(a0 - 5, t, 5, fy - t, Tin[4]); c.Rect(a1 + 1, t, 5, fy - t, Tin[2]); }
        Shutter(4.95, 8.0, 2.95, 5); Shutter(20.4, 22.9, 2.95, 9); foreach (var (x, y, ww, h, s) in new[] { (.75, 3.8, 34, 44, 1), (1.95, 3.5, 30, 40, 2), (.9, 2.3, 32, 42, 3), (2.1, 2.15, 34, 44, 4), (3.3, 4.6, 30, 38, 5), (24.0, 3.7, 32, 42, 6), (25.2, 4.0, 36, 46, 7), (26.4, 3.5, 32, 42, 8), (24.5, 2.3, 34, 42, 9), (25.8, 2.4, 30, 40, 10), (18.75, 3.9, 30, 40, 11) }) Poster(c, X(x), Y(y), ww, h, s * 7, .74);
        // the gap: broken wall, mesh with a hole, sheet metal and razor wire
        int lw = Y(1.25), ft = Y(4.55); bool Hole(int x, int y) { double u = (x - X(13.2)) / 34.0, v = (y - Y(2.6)) / 40.0; return u * u + v * v + (Noise(x / 7.0, y / 7.0, 8) - .5) * .6 < 1; }
        c.Shade(gl - 6, ft, gr + 6, lw, (x, y) => Hole(x, y) ? Rgba.Clear : Mesh(x, y, Tin[5], Tin[3])); for (int k = 0; k < 4; k++) { double x = X(GapL + .2) + k * 90; Pipe(c, new(x, ft - 6), new(x, fy), 2.2, .46, k); } Pipe(c, new(gl, ft), new(gr, ft), 1.6, .5, 8); c.Shade(gl, lw, gr, fy, (x, y) => y < lw + Noise(x / 9.0, 2, 6) * 9 ? Rgba.Clear : Bricks(x, y, .38, 77, .25));
        c.Shade(X(9.9), Y(3.7), X(11.5), fy, (x, y) => y < Y(3.7) + (x - X(9.9)) * .16 ? Rgba.Clear : x == X(9.9) || x == X(11.5) ? Tin[1] : Sheet(x, y, .46, 14, 8, .62)); c.Shade(X(16.9), Y(3.2), X(18.2), fy, (x, y) => y < Y(3.2) + (X(18.2) - x) * .2 ? Rgba.Clear : Sheet(x, y, .42, 21, 8, .5)); for (int k = 0; k * 3 < gr - gl; k++) { double q = k * .62; Pt o = new(gl + k * 3 + Math.Cos(q) * 6, ft - 9 + Math.Sin(q) * 7); c.Limb(o, new(gl + (k + 1) * 3 + Math.Cos(q + .62) * 6, ft - 9 + Math.Sin(q + .62) * 7), .7, .7, Math.Sin(q) < 0 ? Tin[7] : Tin[4]); }
        // burnt-out van and an overturned barrier
        Van(c, X(16.5) - 58, fy - 68, 116, 68); int bx = X(12.35); c.Shade(bx - 34, fy - 26, bx + 26, fy - 15, (x, y) => { int k = (x + y) / 8 % 2; return Pick(k == 0 ? Bill : Scrap, y == fy - 26 ? .8 : .56 + (Noise(x / 5.0, y / 4.0, 3) - .5) * .4, x, y, .3); }); foreach (int s in new[] { -28, 20 }) { Pipe(c, new(bx + s, fy - 34), new(bx + s + 10, fy - 2), 1.6, .44, 4); Pipe(c, new(bx + s + 12, fy - 32), new(bx + s, fy - 2), 1.6, .36, 5); }
        // drainpipes, cables
        foreach (double x in new[] { 3.35, 23.5 }) Pipe(c, new(X(x), -4), new(X(x), fy), 3, .44, 5, 64); void Cable(double x0, double y0, double x1, double y1, double sag) { for (int x = X(x0); x <= X(x1); x++) { double u = (x - X(x0)) / (double)(X(x1) - X(x0)); int y = (int)(Y(y0) + (Y(y1) - Y(y0)) * u + 4 * u * (1 - u) * sag); Put(c, x, y, Tin[1]); Put(c, x, y + 1, Ink); } } Cable(9.3, 9.6, 18.7, 9.2, 26); Cable(9.3, 8.9, 18.7, 9.7, 34); Cable(9.2, 7.4, 18.9, 8.2, 18);
        Glow(c, X(11.5), Y(1.3), 88, 80, Flame[4], .42); if (!dark) { Glow(c, X(GapL), Y(6), 110, 190, Straw, .34); Glow(c, X(GapR), Y(6), 110, 190, Straw, .34); } return c;
    }
    static void Van(PixelCanvas c, int x0, int top, int w, int h)
    {
        c.Shade(x0, top, x0 + w - 1, top + h - 1, (x, y) => { double u = (x + .5 - x0) / w, b = y - top, p = u > .74 ? (u - .74) * h * 1.5 : u < .02 ? 3 : 0; if (u > .93) p = h * .5; if (b < p || b > h * .93) return Rgba.Clear; foreach (double wx in new[] { .19, .8 }) { double dx = (u - wx) * w, dy = b - h * .86; if (dx * dx + dy * dy < 130) return dx * dx + dy * dy > 104 ? Tin[3] : dx * dx + dy * dy < 24 ? Scrap[3] : Ink; } bool win = b > h * .14 && b < h * .44 && (u is > .7 and < .86 && b > p + 4 || u is > .08 and < .3 || u is > .36 and < .62); if (win) return (b < h * .2 + Noise(x / 3.0, 1, 5) * 5) ? Tin[4] : Ink; double t = .4 - b / h * .16 + (b - p < 1.5 ? .28 : 0) + (Fbm(x / 12.0, y / 9.0, 8, 3) - .5) * .5; if (Math.Abs(u - .335) < .006 || Math.Abs(u - .66) < .006 || Math.Abs(b - h * .56) < .7) t -= .2; return Fbm(x / 16.0, y / 13.0, 12, 3) > .47 ? Pick(Scrap, t - .06, x, y, .5) : Pick(Tin, t - .06, x, y, .4); });
    }

    /// <summary>Back of the stage seen through the fence: tubes, cans, and a cloth with the show behind it.</summary>
    static PixelCanvas Stage(Location L, bool dark)
    {
        const double p = .3; var c = L.NewLayer(p); int l = Px(9.4, p), r = Px(18.6, p), top = Y(8.15), low = Y(2.1); double cx = Px(14, p), cy = Y(5.4);
        var cloth = dark ? Ramp("070D12 0A141B 0F1E26 162B34") : Ramp("1A2A22 35482E 63703E 9CA052 D2CC74 F6EEAC FFFDE4"); c.Shade(l, top, r, low, (x, y) => { if (dark && y < top + Math.Pow(Math.Max(0, (x - l - 30) / (double)(r - l)), 1.4) * 150 + 5 * Math.Sin(x * .16)) return Rgba.Clear; if (y > low - 8 - Noise(x / 8.0, 1, 3) * 18) return Rgba.Clear; double tear = Math.Abs(x - (l + 206 + Math.Sin(y * .09) * 5)) - Math.Max(0, (y - Y(4.6)) * .1); if (tear < 0) return Rgba.Clear; double u = (x - cx) / 150, v = (y - cy) / 118, d = Math.Sqrt(u * u + v * v), fold = Math.Sin(x * .16 + Math.Sin(y * .02) * 3) * .05; return Pick(cloth, dark ? .5 + fold - d * .3 : 1.0 - d * .72 + fold, x, y, .7); });
        var a = new PixelCanvas(c.Width, 416); CircleA(a, cx, cy, 66, dark ? C("060A0E") : C("20301F"), 9, .13, false); for (int i = 0; i < c.Px.Length; i++) if (a.Px[i].A > 0 && c.Px[i].A > 0) c.Px[i] = Rgba.Lerp(c.Px[i], a.Px[i], dark ? .6 : .82);
        var m = dark ? Ramp("04070A 0A1218 101D24 1C323A") : Ramp("060A0B 0F1716 1B2824 5C6A40"); Truss(c, 0, top - 16, c.Width, 16, m); foreach (int x in new[] { l - 22, r + 4 }) Truss(c, x, 0, 18, 416, m, true); Truss(c, (int)cx - 5, 0, 10, top - 16, m, true);
        for (int k = 0; k < 7; k++) { double x = l + 22 + k * (r - l - 44) / 6.0; Pt o = new(x, top + 6), d = new Pt(0, 1).Rotate((k - 3) * 9); c.Rect((int)x - 1, top - 2, 2, 6, m[1]); c.Limb(o - d * 5, o + d * 6, 4.4, 5.6, m[1]); c.Limb(o - d * 5, o + d * 6, 3.0, 3.6, m[0]); if (!dark) { c.Rect((int)(o.X + d.X * 8) - 4, (int)(o.Y + d.Y * 8), 8, 2, Straw); Glow(c, o.X, o.Y + 8, 26, 26, C("FFFBE0"), .7); } }
        c.Rect(0, low - 2, c.Width, 5, m[2]); c.Rect(0, low - 2, c.Width, 1, m[3]); c.Shade(0, low + 3, c.Width, 415, (x, y) => x % 38 < 3 || (x + y) % 38 < 2 ? m[2] : Rgba.Lerp(m[0], Straw, dark ? 0 : .03 + .05 * Math.Max(0, 1 - Math.Abs(x - cx) / 160)));
        foreach (var (x, h, s) in new[] { (Px(10.7, p), 74, 1), (Px(17.4, p), 88, 2) }) for (int j = 0; j < 2; j++) { Kit.Box(c, x - 19, low - 2 - h + j * h / 2, 38, h / 2, m, 1); c.Rect(x - 12, low + 8 - h + j * h / 2, 9, 2, m[3]); c.Rect(x + 6, low + 8 - h + j * h / 2, 5, 9, m[0]); } return c;
    }
    static void Moonfall(PixelCanvas c) => c.Shade(0, 0, c.Width, Y(0), (x, y) => { var p = c.Get(x, y); if (p.A < 250) return Rgba.Clear; double u = x + (y - 60) * .34; foreach (var (a, b, k) in new[] { (X(3.0), X(8.0), .34), (X(20.2), X(26.0), .34), (X(13.4), X(17.6), .24) }) if (u > a && u < b) return Rgba.Lerp(p, C("9CC8C0"), Rust.Step(k * Math.Min(1, Math.Min(u - a, b - u) / 20) * (1 - y / 460.0) * (.3 + 2.4 * Rap.Lum(p)), x, y, 14)); return Rgba.Clear; });

    static void CircleFloor(PixelCanvas c) { foreach (var (x, s) in new[] { (6.5, 3), (12.2, 5), (17.0, 8), (22.0, 9), (26.4, 4) }) { double px = X(x); c.Poly(new Pt[] { new(px, 10 + s), new(px + 13, 8 + s), new(px + 17, 13 + s), new(px + 5, 16 + s) }, (a, b) => Rgba.Lerp(Bill[3], Ink, .45)); } c.Shade(X(8.0), 13, X(9.6), 24, (x, y) => { double u = (x - X(8.8)) / 24.0, v = (y - 18) / 5.4, d = u * u + v * v; return d > 1 ? Rgba.Clear : d > .76 ? Tin[4] : x % 5 < 2 ? Tin[3] : Ink; }); }
    static Rgba Kerb(int x, int y)
    {   // brick foundation, an old pipe and a culvert that glows a little
        if (y < 38) return y == 33 ? Plaster[4] : Pick(Plaster, .24 + (x % 60 == 0 ? -.2 : 0), x, y); int b = Wrap(x + 40, 224); double d = Math.Sqrt(Math.Pow(b - 112, 2) + Math.Pow((y - 66) * 1.2, 2)); if (d < 27) return b % 9 < 2 ? Tin[2] : Pick(Sludge, .3 - d / 130 + (y - 44) / 160.0, x, y, .8); if (d < 32) return Plaster[2]; if (y is > 43 and < 50 && d > 40) return Pick(Tin, .6 - (y - 44) * .09, x, y, .3); return Rgba.Lerp(Bricks(x, y, .26 - (y - 38) / 220.0, 77, .1), Ink, .3);
    }
}

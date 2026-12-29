using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rap;
namespace EnvironmentForge;

/// <summary>The Ring and Final Verse: the ruined terminal where the express came to rest. rap_ring is umber stone, dust and theatre light around a painted ring; rap_final is the same hall with every wall alive in paint. Collision and spawns are shared on purpose.</summary>
public static class RapRing
{
    const double W = 30, Mid = 15, P = .2, FaceY = 6.95, S = 70;
    static readonly Rgba[] Stone = Ramp("0B0A0C 151418 232227 353338 4C484A 6A6462 91877C C2B49C");
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p = P) => (int)((At(x, p) + 1) * 32);

    public static Location Ring(string root) => Build(root, "rap_ring", "The Ring", false);
    public static Location Final(string root) => Build(root, "rap_final", "Final Verse", true);

    static Location Build(string root, string id, string name, bool hot)
    {
        var L = new Location(root, id, name, W) { MaxRise = 2.85 }; var paint = Paint(L, hot); PixelCanvas wall = Hall(L, hot), near = Near(L, hot), glow = Lit(paint, 10, 2.1); if (hot) { PaintOn(wall, paint, .95, .98); var half = new PixelCanvas(wall.Width, 416); for (int i = 0; i < half.Px.Length; i++) half.Px[i] = glow.Px[i].WithAlpha((byte)(glow.Px[i].A * .5)); RapDojo.Fade(half); wall.Blit(half, 0, 0); } else PaintOn(wall, paint, .86, .72); Neon.Calm(wall, 4.8, 1.8, .42, hot ? C("120C16") : C("0F0B0A")); RapDojo.Fade(glow);
        L.Layer("wall", P, -60, wall); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (wall, P), (near, 0)), 2, 21, -.04, c => Marks(c, hot), (x, y) => Front(x, y, hot))); L.Layer("foreground", -.25, 50, Fore(L, hot));
        L.Save("wall_glow.png", glow); L.Prop("wall_glow", "wall_glow.png", -1, -2.5, hot ? -59 : -58, pivot: "bottom-left", autoplay: false, loop: false, parallax: P);
        // his portrait: nods sleepily over the ring, wide awake at the end
        const int mw = 336, mh = 292; int mf = hot ? 12 : 8; L.Save("mural.png", PixelCanvas.Strip(Frames(mf, mw, mh, (c, i, t) =>
        {
            double b = Beat(t), cy = mh - (FaceY - 2.0) * 32; if (hot) { RapMural.Panda(c, mw / 2.0, cy, S, .95, .25 + .75 * b, t / 12 * 2, 1, .03 * b); } else RapMural.Panda(c, mw / 2.0, cy, S, i is 5 or 6 ? .12 : .4, 0, 0, 0, .012 * Math.Sin(t * Tau)); RapMural.Mic(c, new(mw / 2.0 + 98, cy + 34 - (hot ? b * 4 : 0)), new(mw / 2.0 + 78, mh + 30), 18);
            for (int y = 0; y < mh; y++) for (int x = 0; x < mw; x++)
            {   // it is paint: joints of the wall and the light of the hall stay in it
                var q = c.Get(x, y); if (q.A == 0) continue; int wx = Px(Mid) - mw / 2 + x, wy = Y(2.0) - mh + y; int j = (int)Math.Floor(wy / 18.0), a = Wrap(wx + Wrap(j, 2) * 20, 40), e = Wrap(wy, 18); double k = (a == 0 || e == 0 ? .76 : a == 1 || e == 1 ? 1.05 : 1) * (hot ? .94 : .66) * (1 - .55 * Math.Clamp((4.9 - (Location.Top - wy / 32.0)) / 2.6, 0, 1)); if (Fbm(wx / 11.0, wy / 9.0, 3, 3) > .69) k *= .72; byte F(byte v, double z) => (byte)Math.Min(255, v * k * z); Rust.Put(c, x, y, hot ? new(F(q.R, 1), F(q.G, 1), F(q.B, 1)) : new(F(q.R, 1.02), F(q.G, .96), F(q.B, .84)));
            }
        }))); L.Prop("mural", "mural.png", At(Mid, P), 2.0, hot ? -57 : -59, mf, hot ? 6 : 2.4, parallax: P);
        if (hot) Flow(L, paint);
        L.Save("engine.png", Engine(hot)); L.Prop("engine", "engine.png", At(25.6, .12), 1.55, -56, parallax: .12); L.Save("smoke.png", Steam(110, 170, 16, hot ? C("8A6AA0") : C("8A7462"), 74, 6)); L.Prop("smoke_engine", "smoke.png", At(23.2, .12), 5.0, -55, 16, 6, parallax: .12); L.Prop("smoke_left", "smoke.png", 6.8, 2.5, -14, 16, 5, flip: true);
        for (int r = 0; r < 3; r++) { double p = new[] { .18, .12, .05 }[r], y = new[] { 1.95, .95, -.25 }[r], end = 21 + 10 * (1 - p); int order = new[] { -54, -52, -50 }[r], n = 0; string f = $"crowd_{r + 1}.png"; L.Save(f, RapMural.Crowd(r, hot, hot ? new[] { Sky, Lime, Tang }[r] : C("E8B468"), hot ? 1 : .94)); for (double x = -1.5; x < end; x += 9.1) L.Prop($"crowd_{r + 1}_{n++}", f, x + 5, y, order, 8, (hot ? 9 : 5) + r % 2 * .4, parallax: p, flip: n % 2 == 0); }
        L.Save("wreck_left.png", Wreck(3, hot)); L.Save("wreck_right.png", Wreck(8, hot)); L.Prop("wreck_l", "wreck_left.png", 6, 0, -12); L.Prop("wreck_r", "wreck_right.png", 24, 0, -12);
        L.Save("chains.png", Chains()); L.Prop("chains", "chains.png", Mid, 5.3, -12);
        L.Save("boombox.png", BoxLoop(78, 40, hot ? Lime : GoldC, .8, 3)); L.Save("boombox_b.png", BoxLoop(60, 32, hot ? Tang : Leaf, .76, 6)); foreach (var (x, y, f, i) in new[] { (1.55, 0.0, "", 0), (28.45, 0, "", 1), (1.45, 1.27, "_b", 2), (28.55, 1.27, "_b", 3) }) L.Prop("boombox_" + i, $"boombox{f}.png", x, y, -18, 16, hot ? 6.5 : 5.33);
        var cols = hot ? new[] { Lime, Tang, Sky, GoldC } : new[] { C("FFE2A8"), C("FFD08A"), C("FFD08A"), C("FFE2A8") }; int al = hot ? 100 : 138;
        L.Save("spot_a.png", Spot(300, 300, 21, .3, cols[0], al, 5, 16)); L.Save("spot_b.png", Spot(240, 300, 9, .27, cols[1], al, 4, 16)); L.Save("spot_c.png", Spot(240, 300, -9, .27, cols[2], al, 4, 16)); L.Save("spot_d.png", Spot(300, 300, -21, .3, cols[3], al, 5, 16)); foreach (var (x, f, i) in new[] { (7.4, "a", 0), (11.6, "b", 1), (18.4, "c", 2), (22.6, "d", 3) }) L.Prop("spot_" + i, $"spot_{f}.png", x, 9.75, i is 0 or 3 ? -13 : -48, 16, (hot ? 5 : 2.6) + i % 2 * .4, "top-center");
        if (hot) { L.Save("flecks.png", Flecks(26, 5)); for (int i = 0; i < 4; i++) L.Prop("lava_flecks_" + i, "flecks.png", 3 + i * 8, -2.5, -14, 24, 8); L.Save("spray.png", SprayCloud(Lime, 11)); L.Save("spray_tang.png", SprayCloud(Tang, 23)); foreach (var (x, y, i) in new[] { (9.6, 4.2, 0), (20.5, 4.4, 1), (29.0, 3.5, 2) }) L.Prop("spray_" + i, i == 1 ? "spray_tang.png" : "spray.png", At(x, P), y, -53, 24, 6 + i, parallax: P, flip: i == 1); }
        else { L.Save("motes.png", Rust.Dust(224, 160, 26, 3, C("F0CC90"))); L.Prop("motes_l", "motes.png", 9.5, 3.8, -15, 24, 4); L.Prop("motes_r", "motes.png", 20.5, 3.6, -15, 24, 5, flip: true); }
        L.Save("wire_sparks.png", WireSparks()); L.Prop("wire_a", "wire_sparks.png", 9.35, 9.6, -30, 32, 11, "top-center"); L.Prop("wire_b", "wire_sparks.png", 26.6, 9.6, -30, 32, 9, "top-center", flip: true);
        L.Save("edge_wall.png", EdgePost()); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(3, 1, Ramp("100C0C 1E1614 33241E 4E372B 6E4F3C 947052 BC9A74")); L.Slices("wreckroof", a, b, d); (a, b, d) = Deck(5); L.Slices("catwalk", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("car_left", 3, 2.6, 6, "wreckroof"); L.Platform("car_right", 21, 2.6, 6, "wreckroof"); L.Platform("catwalk", 11, 5.4, 8, "catwalk");
        L.Doc.spawns = new() { ["player"] = new(6, 0), ["boss"] = new(22, 0), ["bossStage"] = new(15, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(15, 6.6, hot ? "#B6E34A" : "#FFD9A0", 9, .45); L.Light(6, 6, hot ? "#4FB8F0" : "#D89048", 6, .4); L.Light(24, 6, hot ? "#FF8A3D" : "#D89048", 6, .4); L.Light(15, 1.8, hot ? "#F2B63C" : "#FFD9A0", 9, .3); L.WriteJson(); return L;
    }

    /// <summary>Stone hall with tall blind arches, a gallery, and the hole the train made.</summary>
    static PixelCanvas Hall(Location L, bool hot)
    {
        var c = L.NewLayer(P); int w = c.Width; c.Shade(0, 0, w, 415, (x, y) => { int j = y / 18, a = Wrap(x + j % 2 * 20, 40), e = y % 18, i = (x + j % 2 * 20) / 40; double t = .4 + (Fbm(x / 70.0, y / 50.0, 4, 4) - .5) * .5 + (Hash(i, j, 3) - .5) * .1 - y / 1800.0; if (a == 0 || e == 0) t -= .2; else if (a == 1 || e == 1) t += .08; double cr = Math.Abs(Fbm(x / 40.0, y / 40.0, 19, 3) - .5); if (cr < .005) t -= .25; return Pick(Stone, t, x, y, .5); });
        // side arches with high dusty windows, pilasters, cornice
        foreach (double ax in new[] { .6, 5.6, 24.4, 29.4 }) { double cx = Px(ax); int hw = 58, sp = Y(7.6); c.Shade((int)cx - hw - 8, sp - hw - 8, (int)cx + hw + 8, Y(1), (x, y) => { double dx = Math.Abs(x + .5 - cx), d = y < sp ? Math.Sqrt(dx * dx + Math.Pow((y - sp), 2)) : dx; if (d > hw + 7) return Rgba.Clear; if (d > hw) return Pick(Stone, .58 + (y < sp ? ((int)(Math.Atan2(y - sp, x - cx) * 9 + 99) % 2) * .08 : y % 18 == 0 ? -.2 : 0) - (d > hw + 5 ? .2 : 0), x, y, .3); if (y < Y(6.9)) { int gx = Wrap((int)(x - cx) + 7, 14), gy = Wrap(y, 16); if (gx < 2 || gy < 2) return Stone[1]; double h = Hash((int)(x - cx + 700) / 14, y / 16, 7); return h < .18 ? Stone[0] : Pick(hot ? Ramp("1A1430 3A2058 6A3478 B05A70 E89A60") : Ramp("241A16 4A3424 7A5632 B08448 E0B870"), .35 + (h - .5) * .3 + (Y(6.9) - y) / 260.0, x, y, .6); } if (y < Y(6.9) + 5) return Stone[y < Y(6.9) + 1 ? 6 : 3]; return Pick(Stone, .3 + (Fbm(x / 30.0, y / 30.0, 9, 3) - .5) * .3, x, y, .5); }); }
        foreach (double ax in new[] { 3.1, 8.6, 21.4, 26.9 }) { int x0 = Px(ax) - 11; c.Shade(x0, 0, x0 + 22, 415, (x, y) => Pick(Stone, .46 + ((x - x0) % 6 == 0 ? .16 : (x - x0) % 6 == 5 ? -.16 : 0) + (x - x0 > 18 ? -.12 : 0) + (Noise(x / 5.0, y / 40.0, 4) - .5) * .12, x, y, .3)); foreach (double y in new[] { 8.7, 4.3 }) { c.Rect(x0 - 5, Y(y), 33, 9, Stone[4]); c.Rect(x0 - 5, Y(y), 33, 1, Stone[6]); c.Rect(x0 - 3, Y(y) + 9, 29, 4, Stone[2]); } }
        // the hole
        c.Shade(Px(20.6), Y(7.6), Px(31), Y(.5), (x, y) => { double cx = Px(26.0), cy = Y(4.4), a = Math.Atan2(y - cy, x - cx), r = 118 + Noise((a + 4) * 5, 1, 8) * 44 - 16, d = Math.Sqrt(Math.Pow(x - cx, 2) + Math.Pow((y - cy) * 1.35, 2)); int j = y / 9; d += Hash((x + j % 2 * 8) / 16, j, 5) * 14; return d > r ? Rgba.Clear : d > r - 5 ? Stone[6] : d > r - 11 ? Stone[1] : Pick(hot ? Ramp("0A0812 1A1030 2E1A48") : Ramp("0A0808 171010 2A1C16"), .2 + (r - d) / 220.0, x, y, .7); });
        // departure board that stopped long ago
        int bx = Px(9.0), by = Y(9.6); Glow(c, Px(Mid), Y(FaceY), 330, 210, hot ? C("B6E34A") : C("FFCB80"), hot ? .3 : .4); foreach (double gx in new[] { 5.6, 24.4 }) Glow(c, Px(gx), Y(7.8), 120, 120, hot ? C("FF8A3D") : C("E0A050"), .34); return c;
    }

    static PixelCanvas Paint(Location L, bool hot)
    {
        var c = L.NewLayer(P); int w = c.Width; double cx = Px(Mid), cy = Y(FaceY);
        if (hot)
        {   // rays of paint burst out from behind him across all of the hall
            c.Shade(0, 0, w, Y(2.2), (x, y) => { double dx = x + .5 - cx, dy = y + .5 - cy, d = Math.Sqrt(dx * dx + dy * dy), a = Frac(Math.Atan2(dy, dx) / Tau + 1); double rag = Noise(x / 7.0, y / 7.0, 4) * 26 + Noise(x / 2.5, y / 2.5, 5) * 8; if (d > 330 + Noise(a * 40, 1, 6) * 190 || y > Y(3.0) + rag) return Rgba.Clear; double k = Frac(a * 11 + Math.Sin(d / 60.0) * .16); int i = (int)Math.Floor(a * 11 + Math.Sin(d / 60.0) * .16); if (k < .035 || k > .965) return C("14110F"); if (k is < .5) return new[] { C("5A3A8A"), C("1E4E8A"), C("2A6A4A") }[Wrap(i, 3)]; return new[] { C("3A2468"), C("16365E"), C("1C4A3A") }[Wrap(i, 3)]; });
            foreach (var (x, y, r, q, i) in new[] { (9.7, 8.9, 24.0, Tang, 1), (20.4, 8.7, 26.0, Sky, 2), (1.4, 4.6, 30.0, Lime, 3), (12.0, 3.6, 19.0, Tang, 4), (19.4, 3.7, 19.0, GoldC, 5), (28.8, 8.6, 28.0, C("C85AB0"), 6) }) Splat(c, Px(x), Y(y), r, q, i);
        }
        else foreach (var (x, y, r, q, i) in new[] { (9.7, 8.9, 20.0, C("8A3E26"), 1), (20.4, 8.7, 22.0, C("2C5A78"), 2), (1.4, 4.6, 26.0, Jade, 3), (12.0, 3.6, 15.0, C("8A5A20"), 4) }) Splat(c, Px(x), Y(y), r, q, i);
        Piece(c, "BOOM", Px(1.0), Y(8.3), 57, hot ? Tangy : Goldy, 7, wild: .8, arrow: false); Piece(c, "BAP", Px(21.6), Y(9.1), 58, hot ? Skyey : Limey, 15, wild: .8); Crown(c, Px(4.6), Y(8.55), 13, GoldC, Ink); Tag(c, "KUMADO", Px(2.2), Y(5.1), 16, Lime, 4, 1.5); Tag(c, "YEAH", Px(8.3), Y(5.0), 14, Sky, 8, 1.4); Tag(c, "UH", Px(20.3), Y(5.2), 15, Tang, 5, 1.4);
        // the portrait also belongs to the paint, so it glows and leaves no hole if the living copy is switched off
        RapMural.Panda(c, cx, cy, S, hot ? .95 : .4, 0, 0, hot ? 1 : 0); RapMural.Mic(c, new(cx + 98, cy + 34), new(cx + 78, Y(1.2)), 18); return c;
    }

    /// <summary>Last act: ribbons of wet paint stream from behind him over the wall. They pass behind the letters.</summary>
    static void Flow(Location L, PixelCanvas paint)
    {
        const int half = 464, h = 224, n = 12; int y0 = Y(9.9); double cx = Px(Mid) , cy = Y(FaceY) - y0; var solid = new bool[half * 2 * h]; var letters = new PixelCanvas(paint.Width, 416); Piece(letters, "BOOM", Px(1.0), Y(8.3), 57, Tangy, 7, wild: .8, arrow: false); Piece(letters, "BAP", Px(21.6), Y(9.1), 58, Skyey, 15, wild: .8); Crown(letters, Px(4.6), Y(8.55), 13, GoldC, Ink); Outline(letters, Ink, 2); for (int y = 0; y < h; y++) for (int x = 0; x < half * 2; x++) solid[y * half * 2 + x] = letters.Get(x, y + y0).A > 0;
        var all = Frames(n, half * 2, h, (c, _, t) =>
        {
            var q = new[] { Lime, Tang, Sky, GoldC }; for (int k = 0; k < 4; k++) foreach (int s in new[] { -1, 1 })
            {
                double by = cy - 62 + k * 40; for (int x = 0; x < half * 2; x++) { double d = (x - cx) * s; if (d < 90) continue; double u = d / 400.0, mid = by + (k - 1.5) * d * .16 + Math.Sin(d / 38.0 + k * 1.7 - t * Tau) * (5 + u * 11), wd = (4 + 4.5 * Math.Sin(d / 70.0 + k - t * Tau) * .5 + 3) * (1.05 - u * .5); if (wd < 1.4) continue; for (int y = (int)(mid - wd - 2); y <= mid + wd + 2; y++) { if (!c.Inside(x, y) || solid[y * half * 2 + x]) continue; double e = Math.Abs(y + .5 - mid); if (e > wd + 1.6) continue; double fade = Rust.Step(Math.Clamp((h - 34 - y) / 30.0, 0, 1), x, y, 6); if (fade <= 0) continue; var z = e > wd ? C("14110F") : y < mid - wd * .45 ? Rgba.Lerp(q[k], Cream, .4) : y > mid + wd * .45 ? Rgba.Lerp(q[k], Ink, .38) : Rgba.Lerp(q[k], Ink, .1); c.Set(x, y, z.WithAlpha((byte)(225 * fade))); } }
                for (int j = 0; j < 3; j++) { double d = 130 + j * 118 + k * 23, a = Frac(t + Hash(j, k, 4)), mid = by + (k - 1.5) * d * .16 + Math.Sin(d / 38.0 + k * 1.7 - t * Tau) * (5 + d / 400 * 11); int x = (int)(cx + d * s); for (int y = (int)mid + 4; y < mid + 8 + a * 34; y++) if (c.Inside(x, y) && y < h - 40 && !solid[y * half * 2 + x]) { c.Set(x, y, Rgba.Lerp(q[k], Ink, .15).WithAlpha((byte)(220 * (1 - a * .7)))); c.Set(x + 1, y, Rgba.Lerp(q[k], Ink, .35).WithAlpha((byte)(200 * (1 - a * .7)))); } }
            }
        });
        foreach (int s in new[] { 0, 1 }) { string f = $"paint_flow_{"ab"[s]}.png"; L.Save(f, PixelCanvas.Strip(all.Select(a => { var o = new PixelCanvas(half, h); for (int j = 0; j < h; j++) Array.Copy(a.Px, j * half * 2 + s * half, o.Px, j * half, half); return o; }).ToArray())); L.Prop($"lava_paint_flow_{"ab"[s]}", f, -1 + s * half / 32.0, Location.Top - (y0 + h) / 32.0, -58, n, 7, "bottom-left", parallax: P); }
    }

    static PixelCanvas Near(Location L, bool hot)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); var rope = hot ? Gold : Ramp("120C08 241810 443018 6A4A22 8E6A34 B08C50 D0B078 E8D4A8");
        // torn roof girders and hanging cable
        for (int x = 0; x < w; x++) { double sag = 5 * Math.Sin(x / 170.0) + (Hash(x / 90, 1, 3) - .5) * 5; int y = Y(9.75) + (int)sag; if (Hash(x / 64, 2, 9) < .12) continue; c.Rect(x, 0, 1, y + 4, Steel[0]); c.Rect(x, y, 1, 4, Steel[2]); c.Set(x, y + 4, Steel[4]); int k = x % 28; c.Rect(x, y - 14 + (k < 14 ? k : 27 - k), 1, 3, Steel[3]); } foreach (var (x0, x1, sg) in new[] { (1.0, 9.3, 34), (9.3, 13.0, 20), (17.2, 26.6, 40), (26.6, 30.0, 18) }) for (int x = X(x0); x < X(x1); x++) { double u = (x - X(x0)) / (double)(X(x1) - X(x0)); c.Rect(x, Y(9.6) + (int)(4 * u * (1 - u) * sg), 1, 2, Steel[1]); }
        // steps the crowd stands on, and the sacred rope that closes the ring
        c.Shade(0, Y(.62), w, fy, (x, y) => y == Y(.62) ? Stone[4] : y < Y(.62) + 3 ? Stone[2] : Pick(Stone, .16 + (x % 64 == 0 ? -.1 : 0) - (y - Y(.62)) / 160.0, x, y, .5)); for (int k = 0; k * 128 < w + 128; k++)
        {
            int x = k * 128 + 32; Cane(c, new(x, Y(1.45)), new(x, fy), 3.4, Bam, .42, k, 17); c.Rect(x - 4, Y(1.28), 9, 7, Wood[3]); for (int i = 0; i < 128; i++) { double u = i / 128.0; int y = Y(1.22) + (int)(4 * u * (1 - u) * 11); for (int j = 0; j < 6; j++) c.Set(x + i, y + j, rope[((i + j * 2) % 8 < 3 ? 4 : 3) - (j > 3 ? 1 : 0) - (hot ? 0 : 0)]); }
            foreach (double u in new[] { .28, .72 }) { int px = x + (int)(u * 128), py = Y(1.22) + (int)(4 * u * (1 - u) * 11) + 6; for (int j = 0; j < 3; j++) c.Poly(new Pt[] { new(px - 3 + j * 3, py + j * 5), new(px + 3 + j * 3, py + j * 5), new(px + 1 + j * 3, py + 6 + j * 5), new(px - 5 + j * 3, py + 6 + j * 5) }, Rgba.Lerp(Ink, Cream, .42 - j * .06)); }
        }
        Neon.Calm(c, 3, 1, .74, C("0F0B0A")); return c;
    }

    // ---------- the wreck ----------
    /// <summary>Front car of the express, thrown up through the wall, nose down to the left. One lamp still burns.</summary>
    static PixelCanvas Engine(bool hot)
    {
        const int w = 330, h = 170; var flat = new PixelCanvas(w, 112); RapDojo.Coach(flat, 8, 4, w - 8, 96, Steel, .7, .5, 13, false, .5); flat.Poly(new Pt[] { new(0, 34), new(12, 6), new(38, 4), new(38, 100), new(6, 100) }, (x, y) => Pick(Steel, .44 - (y - 4) / 260.0 + (x < 10 ? .2 : 0), x, y, .3)); flat.Poly(new Pt[] { new(6, 32), new(15, 12), new(33, 12), new(33, 40), new(6, 42) }, (x, y) => (x - y + 90) % 19 < 2 ? Steel[6] : Steel[1]); flat.Ellipse(new(13, 66), 8, 9, (u, v) => u * u + v * v > .66 ? Steel[5] : C("FFE8B0")); flat.Rect(8, 82, 28, 5, Gold[4]); for (int x = 8; x < 36; x += 8) flat.Rect(x, 82, 4, 5, Ink);
        var p = new PixelCanvas(w, 112); Splat(p, 292, 66, 17, C("2C78C8"), 4); Piece(p, "KUMADO", 62, 58, 32, hot ? Limey : Creamy, 6, arrow: false); Tag(p, "YO", 268, 62, 13, Tang, 2, 1.2); for (int i = 0; i < p.Px.Length; i++) if (flat.Px[i].A == 0) p.Px[i] = Rgba.Clear; PaintOn(flat, p, .9, hot ? .86 : .68);
        var c = new PixelCanvas(w, h); for (int x = 0; x < w; x++) { double crush = x < 60 ? (60 - x) * .12 : 0; for (int yy = 0; yy < h; yy++) { double y0 = yy - 52 + (int)(x * .16); var q = flat.Get(x, (int)(y0 - crush * Math.Sin(y0 * .09))); if (q.A == 0) continue; double fall = Math.Clamp((x - 200) / 130.0, 0, .6) + Math.Clamp((yy - 100) / 90.0, 0, .5); c.Set(x, yy, Rgba.Lerp(q, Ink, Rust.Step(Math.Min(.85, fall), x, yy, 9))); } }
        for (int k = 0; k < 46; k++) { double x = Hash(k, 1, 6) * 300, y = h - 4 - Hash(k, 2, 6) * 30 * (1 - Math.Abs(x - 120) / 260), r = 4 + Hash(k, 3, 6) * 9; c.Poly(new Pt[] { new(x - r, y + r * .5), new(x - r * .6, y - r * .6), new(x + r * .4, y - r * .8), new(x + r, y + r * .3), new(x + r * .4, y + r) }, (a, b) => b < y - r * .3 ? Stone[3] : Stone[1]); }
        Halo(c, 14, 116, 52, C("FFE0A0"), 90, 5); return c;
    }

    /// <summary>Torn car lying beside the ring; its roof is the platform. Dark enough to fight in front of.</summary>
    static PixelCanvas Wreck(int seed, bool hot)
    {
        var m = Ramp("100C0C 1E1614 33241E 4E372B 6E4F3C 947052 BC9A74"); var f = new PixelCanvas(192, 83); RapDojo.Coach(f, 0, 6, 192, 74, m, .66, .34, seed, false, .62); var p = new PixelCanvas(192, 83); if (seed == 3) { Piece(p, "YEAH", 30, 44, 27, hot ? Skyey : Jadey, 5, arrow: false); Tag(p, "OK", 146, 52, 11, Tang, 3, 1.1); } else { Piece(p, "SUMI", 52, 44, 27, hot ? Limey : Tangy, 9, arrow: false); Tag(p, "UH", 16, 52, 11, Sky, 6, 1.1); } for (int i = 0; i < p.Px.Length; i++) if (i / 192 > 76) p.Px[i] = Rgba.Clear; PaintOn(f, p, .86, hot ? .74 : .6);
        var c = new PixelCanvas(192, 83); for (int y = 0; y < 83; y++) for (int x = 0; x < 192; x++) { double k = Math.Clamp((y - 12) / 40.0, 0, 1), dx = Math.Sin(y * .13 + seed) * 3 * k + (Noise(x / 24.0, y / 16.0, seed) - .5) * 9 * k, dy = (Noise(x / 30.0, y / 22.0, seed + 4) - .5) * 9 * k; var q = f.Get(Math.Clamp((int)(x + dx), 0, 191), Math.Clamp((int)(y + dy), 0, 82)); if (q.A == 0 && y > 9) q = Ink; double tear = Math.Abs(x - (seed == 3 ? 134 : 40) - Math.Sin(y * .3) * 5) - 3 - Noise(y / 5.0, 1, seed) * 5; if (y > 13 && tear < 0) q = tear > -1.6 ? m[5] : Ink; c.Set(x, y, q); }
        for (int k = 0; k < 16; k++) { double x = 8 + Hash(k, 1, seed) * 176, r = 3 + Hash(k, 3, seed) * 6; c.Poly(new Pt[] { new(x - r, 83), new(x - r * .5, 83 - r), new(x + r * .5, 83 - r * 1.2), new(x + r, 83) }, k % 3 == 0 ? Stone[3] : Stone[2]); } return c;
    }

    static PixelCanvas Chains() { var c = new PixelCanvas(250, 150); foreach (int x in new[] { 9, 241 }) { Chain(c, x, 0, 146, Steel); Kit.Box(c, x - 6, 141, 13, 9, Steel, 3); } return c; }

    static void Marks(PixelCanvas c, bool hot)
    {   // the ring: a pool of light with a sprayed border
        double cx = X(Mid); c.Shade(0, 2, c.Width, 29, (x, y) => { double u = (x + .5 - cx) / 262, v = (y - 14.5) / 14.5, d = Math.Sqrt(u * u + v * v * .8); if (d > 1.1) return Rgba.Clear; double s = Rust.Step(Math.Max(0, 1 - d * .85) * .8, x, y, 6); return (hot ? C("F2C85A") : C("FFDCA0")).WithAlpha((byte)((hot ? 88 : 150) * s)); });
        for (int x = (int)cx - 264; x < cx + 264; x++) { double u = (x + .5 - cx) / 262; if (Math.Abs(u) > 1) continue; double e = 11.5 * Math.Sqrt(1 - u * u); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { int y = (int)(15 + s * e) + k - 1; if (y is < 3 or > 28 || Noise(x / 5.0, s + 3, 7) < .22) continue; var q = hot ? new[] { Lime, Tang, Sky, GoldC }[Wrap((int)(u * 9 + 20 + s), 4)] : Cream; c.Set(x, y, q.WithAlpha((byte)(hot ? 150 : 150))); } }
        Crown(c, cx, 23, 6, (hot ? GoldC : Brass), C("2A2018")); if (hot) for (int k = 0; k < 13; k++) Splat(c, Hash(k, 1, 9) * c.Width, 8 + Hash(k, 2, 9) * 16, 9 + Hash(k, 3, 9) * 9, new[] { Lime, Tang, Sky, GoldC }[k % 4].WithAlpha(130), k, .34, false); else { FloorText(c, "BONZU", 1.4, 8, 26, Sky, .2, 5); FloorText(c, "KUMADO", 24, 8, 26, Lime, .2, 9); }
    }
    static Rgba Front(int x, int y, bool hot)
    {   // broken edge, rails and sleepers below
        double jag = 36 + Noise(x / 13.0, 1, 5) * 9 + Hash(x / 5, 2, 5) * 3; if (y < jag) return Pick(Stone, .34 - (y - 33) / 60.0 + (Hash(x / 4, y / 3, 6) - .5) * .12, x, y, .5); if (y < jag + 2) return Ink; if (y is > 58 and < 62) return y == 59 ? Steel[5] : Steel[2]; if (y is >= 62 and < 68 && x % 40 < 24) return y == 62 ? Wood[3] : Wood[1]; double t = .22 + (Rock(x, y, 9, 4) - .4) * .3 - (y - 40) / 260.0; if (hot && Noise(x / 26.0, y / 12.0, 12) > .66) return Rgba.Lerp(Pick(Stone, t, x, y), new[] { Lime, Tang, Sky }[x / 120 % 3], .3); return Pick(Stone, t, x, y, .6);
    }

    // ---------- last act only ----------
    /// <summary>Drops of paint flying upwards and turning; faint once they are among the fighters. Repeats after half its height.</summary>
    static PixelCanvas Flecks(int n, int seed) => PixelCanvas.Strip(Frames(24, 256, 416, (c, _, t) => { for (int k = 0; k < n; k++) { double p = Hash(k, 1, seed), x = 12 + Hash(k, 2, seed) * 232 + Math.Sin((t + p) * Tau) * 6, y0 = Frac(Hash(k, 3, seed) - t) * 208, r = 1 + Hash(k, 4, seed) * 1.7; var q = new[] { Lime, Tang, Sky, GoldC }[k % 4]; foreach (int o in new[] { 0, 208, 416 }) { double y = y0 + o - 4, al = y < Y(5) ? .9 : y < Y(3.6) ? .5 : .2; c.Limb(new(x, y), new(x + Math.Sin((t + p) * Tau) * 1.5, y + r * 2.4), r, r * .4, q.WithAlpha((byte)(255 * al))); } } }));
    /// <summary>A burst from a can: cone of mist, splat that stays, runs, and fades.</summary>
    static PixelCanvas SprayCloud(Rgba q, int seed) => PixelCanvas.Strip(Frames(24, 110, 110, (c, i, t) => { double grow = Math.Min(1, i / 5.0), fade = i > 15 ? 1 - (i - 15) / 8.0 : 1; if (fade <= 0) return; Splat(c, 55, 46, 4 + 20 * (1 - Math.Pow(1 - grow, 2)), Rgba.Lerp(q, Ink, .06).WithAlpha((byte)(235 * fade)), seed, 1, i > 6); if (i < 11) for (int y = 0; y < 110; y++) for (int x = 0; x < 110; x++) { double d = Math.Sqrt(Math.Pow(x - 55, 2) + Math.Pow(y - 46, 2)) / (16 + i * 3.4); if (d < 1 && Hash(x, y, i) < (1 - d) * .5 * (1 - i / 11.0)) c.Set(x, y, q.WithAlpha(150)); } }));
    static PixelCanvas WireSparks() => PixelCanvas.Strip(Frames(32, 60, 110, (c, i, t) => { double s = Math.Sin(t * Tau) * 3; Pt p = new(30, 0); for (int k = 1; k <= 12; k++) { double u = k / 12.0; Pt q = new(30 + Math.Sin(u * 3) * 6 + s * u, u * 40); c.Limb(p, q, 1, 1, Steel[1]); p = q; } int f = i % 16; if (f < 9) for (int k = 0; k < 9; k++) { double a = f / 9.0, vx = (Hash(k, i / 16, 3) - .5) * 40; int x = (int)(p.X + vx * a), y = (int)(p.Y + (Hash(k, i / 16, 5) * 34 - 14) * a + a * a * 48); c.Set(x, y, (a < .4 ? Cream : a < .7 ? GoldC : Tang).WithAlpha((byte)(240 * (1 - a)))); if (a < .5) c.Set(x, y + 1, GoldC.WithAlpha(140)); } }));

    static PixelCanvas Fore(Location L, bool hot)
    {   // backs of the front row
        var c = L.NewLayer(-.25); int w = c.Width; var f = new PixelCanvas(w, 416); var d = C("060405"); f.Rect(0, 410, w, 6, d); for (int i = 0; i * 62 < w + 40; i++)
        {
            double x = i * 62 + Hash(i, 1, 55) * 24, y = Y(-1.72) + Hash(i, 2, 55) * 9; f.Ellipse(new(x, y), 10, 11, d); f.Ellipse(new(x, y + 25), 24, 16, d); double h = Hash(i, 3, 55); if (h < .22) { f.Ellipse(new(x, y - 3), 11, 9, d); f.Limb(new(x + 4, y - 2), new(x + 18, y), 2.4, 1.6, d); } else if (h < .4) f.Poly(new Pt[] { new(x - 21, y - 1), new(x, y - 17), new(x + 21, y - 1) }, d); else if (h < .55) { f.Ellipse(new(x, y - 11), 5, 5, d); } else if (h < .7) { f.Limb(new(x - 11, y - 2), new(x - 11, y + 5), 3.4, 3.4, d); f.Limb(new(x + 11, y - 2), new(x + 11, y + 5), 3.4, 3.4, d); f.Ellipse(new(x, y - 4), 12.5, 11, (u, v) => u * u + v * v > .74 && v < 0 ? d : Rgba.Clear); } else if (h < .84) { double hx = x + 22, hy = y - 13; f.Limb(new(x + 17, y + 22), new(hx, hy), 5, 3.4, d); for (int k = -1; k <= 1; k++) f.Limb(new(hx, hy), new(hx + k * 4, hy - 9), 1.6, 1.3, d); f.Ellipse(new(hx, hy), 4.4, 4.6, d); }
        }
        f.Rim(0, -1, hot ? C("4A6A2A") : C("5A4028")); c.Blit(f, 0, 0); return c;
    }
}

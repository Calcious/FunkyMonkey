using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Punk;
namespace EnvironmentForge;

/// <summary>The Pit and the Riot: his concert inside a bombed-out block. punk_pit is cold smoke, white blinders and a crowd in the air; punk_riot is the same place on fire, with the billboard hanging by one bolt. Collision and spawns are shared on purpose.</summary>
public static class PunkPit
{
    const double W = 30, Mid = 15, P = .2;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p = P) => (int)((At(x, p) + 1) * 32);
    static readonly (double x, double y, double hw, double hh)[] Holes = { (2.2, 4.75, 24, 34), (6.6, 5.0, 22, 36), (11.0, 7.4, 26, 40), (19.2, 7.7, 26, 40), (23.2, 4.9, 22, 34), (27.8, 5.0, 24, 36) };

    public static Location Pit(string root) => Build(root, "punk_pit", "The Pit", false);
    public static Location Riot(string root) => Build(root, "punk_riot", "Riot", true);

    static Location Build(string root, string id, string name, bool hot)
    {
        var L = new Location(root, id, name, W) { MaxRise = 2.6 }; var paint = Tags(L); PixelCanvas sky = PunkBack.Sky(L, .92, hot ? PunkBack.Smoke : PunkBack.Night, 3.2, 44, hot ? 1.05 : .74), far = L.NewLayer(.62), wall = Shell(L, hot), near = Near(L, hot);
        PunkBack.Skyline(far, hot ? Ramp("2A120C 3A1A10 4E2614 B0602A") : Ramp("142226 1A2C30 22383A 44645A"), hot ? Ramp("140A08 1E0F0B 2C160E 8A421E") : Ramp("0C161A 101E22 172A2E 34524C"), 5.6, 4.4, 21, hot ? C("F6C864") : C("C8D098"), hot ? .4 : .14, hot); Glow(far, Px(15, .62), Y(3.6), 420, 130, hot ? Flame[4] : C("B8D8A8"), hot ? .5 : .3);
        Paint(wall, paint, .95, hot ? 1.05 : .82); if (hot) { Heat(wall); var half = Burning(paint, 26); for (int i = 0; i < half.Px.Length; i++) half.Px[i] = half.Px[i].WithAlpha((byte)(half.Px[i].A * .62)); wall.Blit(half, 0, 0); } Neon.Calm(wall, 4.6, 1.8, .44, hot ? C("120A08") : Murk);
        L.Layer("sky", .92, -100, sky); L.Layer("far", .62, -80, far); L.Layer("wall", P, -60, wall); L.Layer("near", 0, -40, near);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, .92), (far, .62), (wall, P), (near, 0)), 2, 33, hot ? .0 : .07, c => Marks(c, hot), (x, y) => Rubble(x, y, hot))); L.Layer("foreground", -.25, 50, PunkBack.FrontRow(L, hot ? C("8A4A1E") : C("5A7060"), 55));
        L.Save("wall_glow.png", Burning(paint, 24)); L.Prop("wall_glow", "wall_glow.png", -1, -2.5, -59, pivot: "bottom-left", autoplay: false, loop: false, parallax: P);
        // his stage: cloth, amplifiers and drums behind the crowd
        L.Save("banner.png", Banner(hot)); L.Prop("banner", "banner.png", At(Mid, .16), 1.75, -57, 12, hot ? 9 : 6, parallax: .16);
        L.Save("amps.png", Amps(hot)); L.Prop("amps_l", "amps.png", At(10.4, .15), 1.6, -56, 12, 17.6, parallax: .15); L.Prop("amps_r", "amps.png", At(19.6, .15), 1.6, -56, 12, 17.6, parallax: .15, flip: true);
        L.Save("drums.png", Drums(hot)); L.Prop("drums", "drums.png", At(Mid, .15), 1.15, -55, 12, 17.6, parallax: .15);
        for (int r = 0; r < 3; r++) { double p = new[] { .14, .1, .05 }[r], y = new[] { 1.3, .55, -.45 }[r], end = 21 + 10 * (1 - p); int order = new[] { -54, -52, -50 }[r], n = 0; string f = $"crowd_{r + 1}.png"; L.Save(f, Crowd(r, hot, hot ? C("EE9440") : C("D8E8C0"), hot ? .6 : .62)); for (double x = -1.5; x < end; x += 9.0) L.Prop($"crowd_{r + 1}_{n++}", f, x + 5, y, order, 12, 17.6, parallax: p, flip: n % 2 == 0); }
        L.Save("scaffold.png", Scaffold(192, 84, 5, hot ? .7 : .8, 3)); L.Prop("scaffold_l", "scaffold.png", 6, 0, -13); L.Prop("scaffold_r", "scaffold.png", 24, 0, -13, flip: true);
        L.Save("posts.png", Posts()); L.Prop("posts", "posts.png", Mid, 0, -15); L.Save("billboard_sign.png", hot ? Hanging() : Sign()); L.Prop("billboard_sign", "billboard_sign.png", Mid, hot ? 4.05 : 5.05, -14, hot ? 16 : 1, hot ? 7 : 0);
        var cols = hot ? new[] { "FFB060", "F6C864", "F6C864", "FFB060" } : new[] { "E8F4DC", "D8F0C0", "D8F0C0", "E8F4DC" }; int al = hot ? 70 : 120; L.Save("spot_a.png", Rap.Spot(300, 300, 20, .28, C(cols[0]), al, 6, 16)); L.Save("spot_b.png", Rap.Spot(240, 300, 9, .24, C(cols[1]), al, 5, 16)); foreach (var (x, f, i) in new[] { (5.4, "a", 0), (9.7, "b", 1), (20.3, "b", 2), (24.6, "a", 3) }) if (!hot || i is 0 or 2) L.Prop("spot_" + i, $"spot_{f}.png", x, 10.0, -48, 16, 3 + i * .3, "top-center", flip: i > 1);
        L.Save("drum.png", Drum(3, .7)); L.Prop("drum_l", "drum.png", 1.6, 0, -15, 12, 11); L.Prop("drum_r", "drum.png", 28.4, 0, -15, 12, 10, flip: true);
        if (hot) Burn(L); else { L.Save("smoke.png", Smoke(110, 170, C("A8BCAC"), 66, 6)); L.Prop("smoke_l", "smoke.png", At(8.4, .12), 1.2, -53, 16, 6, parallax: .12); L.Prop("smoke_r", "smoke.png", At(21.6, .12), 1.2, -53, 16, 5, parallax: .12, flip: true); L.Save("blinders.png", Blinders()); L.Prop("blinders", "blinders.png", At(Mid, .15), 1.9, -56, 12, 8.8, parallax: .15); L.Save("motes.png", Rust.Dust(224, 160, 20, 3, C("D8E8C0"))); L.Prop("motes_l", "motes.png", 9.5, 3.9, -11, 24, 4); L.Prop("motes_r", "motes.png", 21, 3.7, -11, 24, 5, flip: true); }
        L.Save("edge_wall.png", EdgePost(4, .74, hot ? Flame[4] : null)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(hot ? 5 : 0); L.Slices("planks", a, b, d); (a, b, d) = Deck(4, hot ? .86 : 1); L.Slices("catwalk", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("scaffold_left", 3, 2.6, 6, "planks"); L.Platform("scaffold_right", 21, 2.6, 6, "planks"); L.Platform("billboard", 11, 5.2, 8, "catwalk");
        L.Doc.spawns = new() { ["player"] = new(6, 0), ["boss"] = new(22, 0), ["bossStage"] = new(15, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(15, 7.2, hot ? "#EE9440" : "#E8F4DC", 7, .5); L.Light(5, 6.6, hot ? "#F0702A" : "#D8F0C0", 6, hot ? .55 : .35); L.Light(25, 6.6, hot ? "#F0702A" : "#D8F0C0", 6, hot ? .55 : .35); L.Light(1.6, 1.8, "#EE9440", 4, .5); L.Light(28.4, 1.8, "#EE9440", 4, .5); L.Light(15, 1.6, hot ? "#C8602A" : "#8CC8A0", 9, .3); L.WriteJson(); return L;
    }

    /// <summary>Everything that only burns in the last act. Nothing of it lies on a walkable top.</summary>
    static void Burn(Location L)
    {
        L.Save("fire_tall.png", Fire(56, 104, 12, 5)); L.Save("fire_wall.png", Fire(50, 84, 12, 8, .9, .62)); L.Save("fire_low.png", Fire(120, 44, 12, 11, .95, 1, true)); L.Save("fire_dim.png", Fire(44, 60, 12, 17, .9, .62)); int n = 0;
        foreach (var (x, y, hw, hh) in Holes) L.Prop("fire_hole_" + n, y > 7 ? "fire_tall.png" : "fire_wall.png", At(x, P), y - hh / 32 - .05, -58, 12, 10 + n++ % 3, parallax: P, flip: n % 2 == 0);
        foreach (var (x, y, i) in new[] { (3.6, 9.05, 0), (26.6, 9.0, 1), (15.0, 8.7, 2) }) L.Prop("fire_top_" + i, "fire_low.png", At(x, P), y, -58, 12, 11 + i, parallax: P, flip: i == 1);
        foreach (var (x, i) in new[] { (10.4, 0), (19.6, 1) }) L.Prop("fire_amps_" + i, "fire_low.png", At(x, .15), 4.45, -55, 12, 11 + i, parallax: .15, flip: i == 1);
        // scaffolds: the far tubes and the braces burn, behind whoever stands there
        foreach (var (x, y, i) in new[] { (3.25, .75, 0), (8.75, 1.05, 1), (21.25, 1.05, 2), (26.75, .75, 3) }) L.Prop("fire_scaffold_" + i, "fire_dim.png", x, y, -16, 12, 10 + i % 2, flip: i % 2 == 1);
        L.Save("smoke.png", Smoke(130, 220, C("3A2820"), 150, 6)); foreach (var (x, y, i) in new[] { (2.6, 5.6, 0), (11.2, 6.4, 1), (19.4, 6.6, 2), (27.4, 5.6, 3) }) L.Prop("smoke_" + i, "smoke.png", At(x, .3), y, -61, 16, 5 + i % 2, parallax: .3, flip: i % 2 == 1);
        L.Save("sparks.png", Sparks(256, 416, 34, 24, 5)); for (int i = 0; i < 4; i++) L.Prop("sparks_" + i, "sparks.png", 3 + i * 8, -2.5, i % 2 == 0 ? -12 : -47, 24, 8, flip: i % 2 == 1);
        L.Save("bolt_drip.png", Embers(60, 150, 12, 12, 9, Flame[3..])); L.Prop("bolt_embers", "bolt_drip.png", 18.4, 5.4, -12, 12, 9);
    }

    /// <summary>All paint of the ruined wall; the same sheet becomes the burning version.</summary>
    static PixelCanvas Tags(Location L)
    {
        var c = L.NewLayer(P); Words(c, "BURN THE", Px(.55), Y(8.85), 33, Purple, 5, .085, .8); Words(c, "SYSTEM", Px(1.3), Y(7.45), 40, Purple, 16, .09, .8); CircleA(c, Px(25.2), Y(7.3), 57, Purple, 8, .1);
        Scrawl(c, Px(3.8), Y(4.9), 62, 16, Toxic, 3, 1.5); Scrawl(c, Px(20.4), Y(5.8), 58, 15, Toxic, 7, 1.4); Scrawl(c, Px(28.4), Y(6.4), 66, 17, Toxic, 9, 1.5); Scrawl(c, Px(9.2), Y(5.5), 48, 13, Toxic, 12, 1.3); return c;
    }

    /// <summary>Shell of a tenement: torn top, empty windows with the sky behind, floors that end in the air.</summary>
    static PixelCanvas Shell(Location L, bool hot)
    {
        var c = L.NewLayer(P); int w = c.Width; double Top(int x) { double u = Math.Abs(x - Px(Mid)) / 32.0; return Y(9.75) + (u < 4.6 ? 34 * (1 - u / 4.6) : 0) + Math.Floor(Noise(x / 17.0, 3, 6) * 4) * 9 - 12; } bool Open(int x, int y, out double e) { e = 9; foreach (var (hx, hy, hw, hh) in Holes) { double u = Math.Abs(x + .5 - Px(hx)) - hw + Noise(y / 5.0, hx, 3) * 7, v = Math.Abs(y + .5 - Y(hy)) - hh + Noise(x / 5.0, hx, 4) * 9, d = Math.Max(u, v); if (d < e) e = d; } return e < 0; }
        c.Shade(0, 0, w, 415, (x, y) => { double t0 = Top(x); if (y < t0 || Open(x, y, out double e)) return Rgba.Clear; double t = .5 - y / 1500.0 + (y < t0 + 3 ? .24 : 0); if (e < 2) return Pick(Brick, .7, x, y, .3); if (e < 6) t -= .16; return Bricks(x, y, t, 91, .46); });
        foreach (double y in new[] { 6.05, 3.4 }) for (int x = 0; x < w; x++) { if (Noise(x / 26.0, y, 5) > .72) continue; int b = Y(y); if (c.Get(x, b).A == 0) continue; c.Rect(x, b, 1, 6, Plaster[3]); c.Set(x, b, Plaster[6]); c.Rect(x, b + 6, 1, 2, Ink); if (x % 33 < 3) c.Rect(x, b + 6, 1, 7, Scrap[3]); }
        for (int k = 0; k < 9; k++) { double x = Hash(k, 1, 12) * w, y = Top((int)x); Pt a = new(x, y + 6), b = a + new Pt((Hash(k, 2, 12) - .5) * 20, -18 - Hash(k, 3, 12) * 14); c.Limb(a, b, .9, .7, Scrap[4]); }
        if (!hot) { Glow(c, Px(Mid), Y(4.2), 350, 190, C("7CC0A4"), .5); foreach (double x in new[] { 3.5, 26.5 }) Glow(c, Px(x), Y(7.6), 170, 100, C("6CB09C"), .34); } return c;
    }
    /// <summary>Firelight on masonry: warm, strongest around the holes.</summary>
    static void Heat(PixelCanvas c)
    {
        for (int i = 0; i < c.Px.Length; i++) { var p = c.Px[i]; if (p.A == 0) continue; int mx = Math.Max(p.R, Math.Max(p.G, p.B)), mn = Math.Min(p.R, Math.Min(p.G, p.B)); if (mx - mn > 90) continue; c.Px[i] = new((byte)Math.Min(255, p.R * 1.16 + 8), (byte)(p.G * .74), (byte)(p.B * .52), p.A); } foreach (var (x, y, _, _) in Holes) Glow(c, Px(x), Y(y), 116, 120, Flame[4], .62, where: Stone); Glow(c, Px(Mid), Y(3.6), 340, 130, Flame[3], .45, where: Stone); bool Stone(int x, int y) { var q = c.Get(x, y); return q.B < q.G + 40; }
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { if (c.Px[y * c.Width + x].A == 0) continue; double soot = 0; foreach (var (hx, hy, hw, hh) in Holes) { double dx = Math.Abs(x - Px(hx)) / (hw + 6), dy = (Y(hy) - hh - y) / 70.0; if (dy is > 0 and < 1 && dx < 1) soot = Math.Max(soot, (1 - dy) * (1 - dx) * (.5 + Noise(x / 6.0, y / 12.0, 5))); } if (soot > .05) Put(c, x, y, Rgba.Lerp(c.Get(x, y), Ink, Rust.Step(Math.Min(.85, soot * 1.2), x, y, 8))); }
    }

    static PixelCanvas Near(Location L, bool hot)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); var m = hot ? Ramp("070505 130C09 221510 7A4220") : Ramp("06080A 10161A 1B2428 566A62"); 
        // lighting truss across the top, cables, crash barrier in front of the crowd
        Truss(c, 0, Y(10.45), w, 15, m); foreach (var (x0, x1, sg) in new[] { (-1.0, 6.0, 30.0), (6.0, 11.4, 22), (18.6, 25, 26), (25, 31, 34) }) for (int x = X(x0); x < X(x1); x++) { double u = (x - X(x0)) / (double)(X(x1) - X(x0)); c.Rect(x, Y(10) + (int)(4 * u * (1 - u) * sg), 1, 2, m[1]); }
        for (int k = 0; k * 96 < w; k++) { int x = k * 96, lean = (int)((Hash(k, 1, 5) - .5) * 7); for (int i = 0; i < 90; i++) { int y = Y(1.08) + lean * i / 90; c.Rect(x + i, y, 1, 3, Tin[4]); c.Set(x + i, y, hot ? Flame[3] : Tin[6]); c.Rect(x + i, fy - 7, 1, 2, Tin[3]); if (i % 9 == 4) { c.Rect(x + i, y + 3, 1, fy - 10 - y, Tin[3]); } } foreach (int i in new[] { 0, 88 }) { c.Rect(x + i, Y(1.08) + (i > 0 ? lean : 0), 3, 34, Tin[4]); } if (Hash(k, 2, 5) < .4) Rust.Put(c, x, 0, c.Get(x, 0)); }
        c.Shade(0, fy - 5, w, fy, (x, y) => Pick(Plaster, .22, x, y)); Neon.Calm(c, 3, 1, .74, hot ? C("120A08") : Murk); return c;
    }

    // ---------- stage ----------
    static PixelCanvas Banner(bool hot) => PixelCanvas.Strip(Frames(12, 196, 122, (c, i, t) =>
    {
        var flat = Cloth(hot); for (int x = 0; x < 196; x++) { double u = x / 196.0, dy = 5 * Math.Sin(u * Math.PI) + Math.Sin(u * 9 - t * Tau) * 1.4, sh = Math.Cos(u * 9 - t * Tau) * .11; for (int y = 0; y < 122; y++) { var q = flat.Get(x, (int)(y - dy)); if (q.A > 0) c.Set(x, y, Rgba.Lerp(q, sh > 0 ? Ash : Ink, Math.Abs(sh) * (.5 + y / 244.0))); } }
        if (hot) for (int x = 0; x < 196; x++) { double edge = 122 - 40 * Noise(x / 13.0, 2, 8) - 26 * Math.Pow(Math.Abs(x - 98) / 98.0, 2); for (int y = 0; y < 122; y++) { if (y > edge) { double f = Noise(x / 4.0, (y + t * 120) / 9.0, 3, 0, 0) - (y - edge) / 26; if (f > .35 && y - edge < 18) c.Px[y * c.Width + x] = Flame[Math.Clamp((int)(f * 9), 2, 6)]; else c.Px[y * c.Width + x] = default; } else if (y > edge - 5 && c.Get(x, y).A > 0) c.Px[y * c.Width + x] = Flame[y > edge - 2 ? 5 : 2]; } }
    }));
    static readonly PixelCanvas[] cloths = new PixelCanvas[2]; static readonly object gate = new();
    static PixelCanvas Cloth(bool hot)
    {
        lock (gate)
        {
            int k = hot ? 1 : 0; if (cloths[k] != null) return cloths[k]; var c = new PixelCanvas(196, 122); c.Shade(3, 6, 192, 113, (x, y) => y > 112 - Noise(x / 5.0, 1, 4) * 14 || Math.Abs(x - 150 - y * .1) < Math.Max(0, (y - 70) * .06) ? Rgba.Clear : Pick(hot ? Ramp("0C0706 1C0F0B 33190F") : Ramp("0A0D10 141A1E 222B2E"), .55 + .3 * Math.Sin(x * .17) + (y < 9 ? .4 : 0), x, y, .5)); var p = new PixelCanvas(196, 122); CircleA(p, 98, 48, 34, hot ? C("D8A058") : C("B8BC94"), 5, .11, false); Paint(c, p, .92, .9); return cloths[k] = c;
        }
    }
    static double Pulse(double t, double at) { double d = Frac(t - at); return Math.Exp(-d * 9); }
    /// <summary>Wall of battered amplifiers; the cones push on every beat.</summary>
    static PixelCanvas Amps(bool hot) => PixelCanvas.Strip(Frames(12, 136, 96, (c, i, t) =>
    {
        var m = (hot ? Ramp("0B0706 1A100C 2A1A13 3E281B 70452A") : Ramp("07090B 11161A 1C2327 2B3538 4C5C5A")); double b = Math.Max(Pulse(t, 0), Pulse(t, .5)); foreach (var (x, y, w, h, r) in new[] { (2, 48, 44, 47, 0), (47, 48, 44, 47, 1), (92, 48, 42, 47, 2), (6, 6, 42, 42, 1), (50, 1, 44, 47, 0), (96, 18, 34, 30, 3) }) Cabinet(c, x, y, w, h, m, r == 1 ? Straw : m[4], m[4], r == 3 ? new[] { 10.0 } : r == 2 ? new[] { 17.0 } : new[] { 9.0, 9 }, b);
        for (int k = 0; k < 4; k++) c.Rect(52 + k * 7, 3, 4, 1, k == i / 3 ? Straw : Scrap[4]);
    }));
    /// <summary>Opossum behind a scrap-metal kit on a riser of pallets. He hits on two and four.</summary>
    static PixelCanvas Drums(bool hot) => PixelCanvas.Strip(Frames(12, 160, 104, (c, i, t) =>
    {
        double k0 = Pulse(t, 0), k1 = Pulse(t, .5), dip = Math.Max(k0, k1) * 2.4; Rgba D(Rgba q, double keep = .5) => Rgba.Lerp(hot ? C("140A07") : C("080D10"), q, keep); var rim = hot ? Flame[4] : C("E8F4DC");
        c.Shade(8, 84, 151, 103, (x, y) => D(Pick(Wood, .5 + (y % 7 == 0 ? -.3 : 0) + (x % 36 < 2 ? -.2 : 0) + (y == 84 ? .4 : 0), x, y, .3))); 
        c.Poly(new Pt[] { new(62, 46 + dip), new(98, 46 + dip), new(102, 84), new(58, 84) }, D(Tin[3])); c.Ellipse(new(80, 34 + dip), 12, 11, D(Bill[5], .55)); foreach (int g in new[] { -1, 1 }) { c.Ellipse(new(80 + g * 11, 26 + dip), 4.5, 4.5, D(Tin[2])); c.Rect(80 + g * 5 - 1, (int)(32 + dip), 3, 2, Ink); } c.Limb(new(80, 37 + dip), new(80, 44 + dip), 5, 2.2, D(Bill[5], .6)); c.Ellipse(new(80, 46 + dip), 2, 1.6, Ink); for (int g = -2; g <= 2; g++) c.Poly(new Pt[] { new(78 + g * 4, 25 + dip), new(80 + g * 6, 12 + Math.Abs(g) * 2 + dip * 2), new(83 + g * 4, 25 + dip) }, D(Straw, .6));
        foreach (int g in new[] { -1, 1 }) { double hit = g < 0 ? k0 : k1; Pt el = new(80 + g * 26, 50 + dip), hand = new(80 + g * 32, 28 + hit * 24), tip = hand + new Pt(g * 9, -14 + hit * 20); c.Limb(new(80 + g * 15, 52 + dip), el, 4.4, 3.4, D(Bill[4])); c.Limb(el, hand, 3.2, 2.4, D(Bill[4])); c.Limb(hand, tip, 1, .8, D(Wood[6], .8)); }
        c.Ellipse(new(80, 74), 21, 20, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .88 ? D(Tin[6], .7) : D(d > .76 - k0 * .05 ? Bill[4] : Bill[5], .42); }); CircleA(c, 80, 74, 9, D(Ink, .1), 3, .16, false); foreach (int g in new[] { -1, 1 }) { double cx = 80 + g * 35; c.Shade((int)cx - 13, 62, (int)cx + 13, 82, (x, y) => D(x % 7 < 1 ? Scrap[6] : Pick(Scrap, .7 - Math.Abs(x - cx + 4) / 30.0, x, y, .3), .55)); c.Rect((int)cx - 13, 60, 27, 2, rim); double tilt = (g < 0 ? k0 : k1) * 9 * g, x0 = 80 + g * 56; c.Rect((int)x0, 40, 2, 44, D(Tin[5])); c.Ellipse(new(x0 + 1, 39), 17, 3.4, (u, v) => v < 0 ? rim : D(Scrap[6], .7), tilt); }
        c.Rim(0, -1, Rgba.Lerp(D(rim, .7), rim, .2), (x, y) => y < 60);
    }));
    /// <summary>Blinders behind the drummer: a slow breath of white that turns the crowd into cut paper. Never a strobe.</summary>
    static PixelCanvas Blinders() => PixelCanvas.Strip(Frames(12, 420, 170, (c, i, t) =>
    {
        double b = .84 + .16 * Math.Cos(t * Tau); foreach (int g in new[] { -1, 1 })
        {
            double cx = 210 + g * 88, cy = 92; for (int y = 0; y < 170; y++) for (int x = 0; x < 420; x++) { double dx = x + .5 - cx, dy = y + .5 - cy, d = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx); double ray = .4 + .6 * Math.Pow(Math.Abs(Math.Cos(a * 5 + .4 * g)), 5), s = Rust.Step(Math.Pow(Math.Max(0, 1 - d / 122), 1.3) * ray * b, x, y, 9); int i0 = y * 420 + x; byte al = (byte)(200 * s); if (al > c.Px[i0].A) c.Px[i0] = C("F0F0C8").WithAlpha(al); }
            c.Rect((int)cx - 17, (int)cy - 17, 34, 34, Tin[2]); foreach (int u in new[] { -8, 8 }) foreach (int v in new[] { -8, 8 }) { c.Ellipse(new(cx + u, cy + v), 7, 7, Straw); c.Ellipse(new(cx + u, cy + v), 5.4, 5.4, Rgba.Lerp(Straw, C("FFFFF4"), b)); } c.Rect((int)cx - 1, (int)cy + 17, 2, 61, Tin[2]);
        }
    }));

    // ---------- billboard ----------
    const int BW = 268, BH = 136;
    static PixelCanvas Posts() { var c = new PixelCanvas(268, 330); foreach (int x in new[] { 22, 246 }) { Pipe(c, new(x, 6), new(x, 328), 3.4, .42, x, 60); Pipe(c, new(x - 14, 328), new(x, 260), 1.8, .34, 4); Pipe(c, new(x + 14, 328), new(x, 260), 1.8, .3, 5); c.Rect(x - 8, 324, 17, 6, Tin[4]); } return c; }
    /// <summary>Smashed advertisement: a fat smiling boss in a suit, eyes crossed out, half the paper gone, the frame showing.</summary>
    static PixelCanvas Board(bool hot)
    {
        var c = new PixelCanvas(BW, BH); Truss(c, 4, 4, 260, 12, new[] { Ink, Tin[2], Tin[3], Tin[6] }); Truss(c, 4, 116, 260, 12, new[] { Ink, Tin[2], Tin[3], Tin[5] }); foreach (int x in new[] { 6, 72, 138, 204, 254 }) Truss(c, x, 8, 9, 118, new[] { Ink, Tin[2], Tin[3], Tin[5] }, true); for (int k = 0; k < 4; k++) c.Line(new(10 + k * 66, 14), new(74 + k * 62, 118), Tin[3]);
        var p = new PixelCanvas(BW, BH); p.Shade(10, 10, 257, 121, (x, y) => { double a = Frac(Math.Atan2(y - 92, x - 92) / Tau * 18 + 1); return Pick(Teal, (a < .5 ? .74 : .6) - y / 700.0, x, y, .3); }); p.Shade(10, 98, 257, 121, (x, y) => Pick(Scrap, .72 - (y - 98) / 90.0, x, y, .2)); Scrawl(p, 142, 103, 98, 11, Bill[5], 5, 1.6);
        p.Poly(PixelCanvas.Smooth(new Pt[] { new(22, 124), new(34, 88), new(66, 76), new(122, 76), new(152, 90), new(162, 124) }, 5), (x, y) => (x + y) % 9 == 0 ? Tin[4] : Tin[3]); p.Poly(new Pt[] { new(78, 78), new(110, 78), new(96, 122) }, Bill[5]); p.Poly(new Pt[] { new(90, 80), new(100, 80), new(103, 116), new(95, 122), new(87, 116) }, Scrap[5]);
        p.Ellipse(new(94, 54), 43, 34, Ink); foreach (int g in new[] { -1, 1 }) { p.Poly(new Pt[] { new(94 + g * 18, 28), new(94 + g * 42, 12), new(94 + g * 40, 42) }, Ink); p.Poly(new Pt[] { new(94 + g * 21, 28), new(94 + g * 39, 17), new(94 + g * 37, 39) }, C("B88A72")); } p.Ellipse(new(94, 54), 41, 32, (u, v) => u * .6 + v > .6 ? C("A8745E") : C("D8A88A")); p.Ellipse(new(94, 56), 15, 10, C("B8806A")); foreach (int g in new[] { -1, 1 }) p.Ellipse(new(94 + g * 5.5, 56), 2.6, 4, Ink); p.Poly(PixelCanvas.Smooth(new Pt[] { new(64, 66), new(94, 72), new(124, 64), new(112, 80), new(94, 84), new(74, 80) }, 5), (x, y) => x % 9 == 0 || y == 76 ? Ink : Bill[5]);
        var g2 = new PixelCanvas(BW, BH); foreach (int g in new[] { -1, 1 }) for (int s = -1; s <= 1; s += 2) g2.Limb(new(94 + g * 19 - 8, 42 - s * 8), new(94 + g * 19 + 8, 42 + s * 8), 2.2, 1.8, Sludge[5]); CircleA(g2, 206, 58, 34, hot ? Straw : Sludge[5], 12, .13); Paint(p, g2, .95, 1);
        for (int y = 0; y < BH; y++) for (int x = 0; x < BW; x++) { var q = p.Get(x, y); if (q.A == 0) continue; double n = Fbm(x / 26.0, y / 22.0, 14, 4), hole = Math.Min(Math.Sqrt(Math.Pow(x - 150, 2) + Math.Pow((y - 26) * 1.2, 2)) / 23, Math.Sqrt(Math.Pow(x - 246, 2) + Math.Pow((y - 104) * 1.1, 2)) / 34) + (Noise(x / 6.0, y / 6.0, 4) - .5) * .7; if (hole < 1 || n > .745) { if (hole > .92 && hole < 1) c.Set(x, y, Bill[4]); continue; } double k = n > .72 ? 1.25 : .92 - (Wrap(x, 62) < 1 ? .3 : 0) - (Noise(x / 2.0, y / 40.0, 9) > .74 ? .2 : 0); c.Set(x, y, k > 1 ? Rgba.Lerp(q, Bill[5], .6) : Rgba.Lerp(Ink, q, k * .86)); }
        for (int k = 0; k < 7; k++) { int x = 24 + k * 34; c.Poly(new Pt[] { new(x, 14), new(x + 9, 13), new(x + 3, 24 + k % 3 * 4) }, Bill[3]); } return c;
    }
    static PixelCanvas Sign() { var c = new PixelCanvas(BW + 8, BH + 8); c.Blit(Board(false), 4, 4); Glow(c, 138, 130, 170, 90, C("F0E68C"), .34); return c; }
    /// <summary>Held by the bolt at its upper left corner, swinging a little, its lower edge on fire. The catwalk below stays where it is.</summary>
    static PixelCanvas Hanging()
    {
        const int w = 340, h = 206; var b = Board(true); for (int i = 0; i < b.Px.Length; i++) { var p = b.Px[i]; if (p.A > 0) b.Px[i] = Rgba.Lerp(new((byte)Math.Min(255, p.R * 1.1), (byte)(p.G * .76), (byte)(p.B * .52), 255), Ink, Math.Clamp((i / BW - 70) / 90.0, 0, .55)); } var fire = Fire(58, 62, 16, 21); int fw = 58; return PixelCanvas.Strip(Frames(16, w, h, (c, i, t) =>
        {
            double deg = 8 + 1.3 * Math.Sin(t * Tau); Pt bolt = new(44, 30), pin = new(14, 10); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { Pt q = (new Pt(x + .5, y + .5) - bolt).Rotate(-deg) + pin; var z = b.Get((int)Math.Floor(q.X), (int)Math.Floor(q.Y)); if (z.A > 0) c.Set(x, y, z); }
            Pt T(double u, double v) => bolt + (new Pt(u, v) - pin).Rotate(deg); int s = 0; foreach (var (u, v) in new[] { (60.0, 14.0), (150, 60), (236, 12), (252, 116) }) { Pt o = T(u, v); int f = (i + s++ * 5) % 16; for (int y = 0; y < 62; y++) for (int x = 0; x < fw; x++) { double e = Math.Abs(x - fw / 2.0) / (fw / 2.0); if (y > 60 - 16 * e * e - Hash(x / 3, s, 7) * 7) continue; c.Set((int)o.X - fw / 2 + x, (int)o.Y - 54 + y, fire.Get(f * fw + x, y)); } } c.Ellipse(bolt, 5, 5, Tin[6]); c.Ellipse(bolt, 2.4, 2.4, Ink); Pipe(c, new(44, 0), new(44, 26), 2, .5, 3); Chain(c, 296, 0, 26, new[] { Ink, Tin[3], Tin[4], Tin[6] });
        }));
    }

    static void Marks(PixelCanvas c, bool hot)
    {   // the manhole they came up through, and a pit scuffed bare by a thousand feet
        double cx = X(Mid); c.Shade(0, 2, c.Width, 29, (x, y) => { double u = (x + .5 - cx) / 250, v = (y - 14.5) / 14.5, d = Math.Sqrt(u * u + v * v * .8); if (d > 1.05) return Rgba.Clear; double s = Rust.Step(Math.Max(0, 1 - d * .85) * .8, x, y, 6); return (hot ? C("C8602A") : C("C8DCC0")).WithAlpha((byte)((hot ? 80 : 90) * s)); }); c.Ellipse(new(cx, 15), 33, 8.6, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .9 ? Tin[5] : d > .8 ? Tin[2] : Rgba.Lerp(Ink, Sludge[3], Math.Max(0, v * .9)); }); c.Ellipse(new(cx + 58, 20), 30, 7, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .88 ? Tin[5] : ((int)((u + 2) * 9) + (int)((v + 2) * 4)) % 2 == 0 ? Tin[4] : Tin[2]; });
        for (int k = 0; k < 26; k++) { double x = Hash(k, 1, 9) * c.Width, y = 7 + Hash(k, 2, 9) * 18; if (Math.Abs(x - cx) < 100) continue; if (k % 3 == 0) { c.Rect((int)x, (int)y, 7, 2, Teal[4]); c.Rect((int)x + 7, (int)y, 3, 1, Teal[5]); } else if (k % 3 == 1) c.Poly(new Pt[] { new(x, y), new(x + 10, y - 2), new(x + 13, y + 2), new(x + 3, y + 4) }, Rgba.Lerp(Bill[4], Ink, hot ? .6 : .45)); else { c.Rect((int)x, (int)y, 2, 1, hot ? Flame[4] : Tin[6]); } }
    }
    static Rgba Rubble(int x, int y, bool hot)
    {
        double jag = 36 + Noise(x / 13.0, 1, 5) * 9 + Hash(x / 5, 2, 5) * 3; if (y < jag) return Pick(Plaster, .34 - (y - 33) / 60.0 + (Hash(x / 4, y / 3, 6) - .5) * .12, x, y, .5); if (y < jag + 2) return Ink; double r = Rock(x, y, 12, 4, .7); int b = Wrap(x, 260); if (b is > 150 and < 236 && Math.Abs(y - 56 - (b - 190) * .06) < 3) return Pick(Scrap, .56 - (y - 54) * .06, x, y, .3); var q = r < 0 ? Ink : Pick(Fbm(x / 30.0, y / 12.0, 3, 2) > .55 ? Brick : Plaster, r * .6, x, y); if (hot && r < 0 && Noise(x / 14.0, y / 8.0, 9) > .5) return Flame[3]; return Rgba.Lerp(q, Ink, .2 + (y - 36) / 120.0);
    }
}

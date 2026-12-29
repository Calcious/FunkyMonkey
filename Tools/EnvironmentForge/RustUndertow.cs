using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rust;
namespace EnvironmentForge;

/// <summary>Undertow: the flooded hall under the pier. Day comes down through the hole both of them fell through; old bones lie in the back.</summary>
public static class RustUndertow
{
    const double W = 24, Mid = 12, Hole = 12.2, Line = 1.55;   // Line: height where the water meets the distance
    static double At(double x, double p) => x - (Mid - 10) * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;
    static readonly Rgba[] Deep = Ramp("0A1213 101C1D 182A2B 24393A 37504E 557069 82998A B9C2A4 E2DFBC");
    static readonly Rgba[] Post = Ramp("0A0C0B 141714 20251F 303629 464B38 666A4E 8F8F6C");

    public static Location Build(string root)
    {
        var L = new Location(root, "crow_undertow", "Undertow", W); PixelCanvas sky = Back(L), far = Far(L), mid = MidPosts(L), near = Near(L);
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Drowned(near.Width)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("light_well.png", Well()); L.Prop("light_well", "light_well.png", Hole, 0, -32, 12, 6);
        L.Save("glints_far.png", Glints(736, 34, 8, 3, .62)); L.Prop("glints_far", "glints_far.png", At(Mid, .55), .62, -56, 8, 6, parallax: .55);
        L.Save("glints_near.png", Glints(800, 22, 8, 9, .66)); L.Prop("glints_near", "glints_near.png", 12, .02, -34, 8, 7);
        L.Save("hole_rain.png", Neon.Rain(118, 330, 44, 8, 22, .0, 13, C("D4D8C4"), 130)); L.Prop("hole_rain", "hole_rain.png", Hole, .1, -31, 8, 14);
        L.Save("net_a.png", Net(150, 128, 3)); L.Save("net_b.png", Net(118, 96, 8)); L.Prop("net_l", "net_a.png", 4.9, 9.2, -30, 16, 5, "top-center"); L.Prop("net_r", "net_b.png", 19.2, 9.2, -30, 16, 4, "top-center"); L.Prop("net_back", "net_b.png", At(8.3, .4), 8.6, -58, 16, 4, "top-center", parallax: .4, flip: true);
        L.Save("buoys.png", Buoys()); L.Prop("buoys_l", "buoys.png", 1.55, 4.9, -29, 16, 6, "top-center"); L.Prop("buoys_r", "buoys.png", 15.35, 8.9, -36, 16, 5, "top-center", flip: true);
        L.Save("boat.png", Boat()); L.Prop("boat", "boat.png", At(19.6, .2), .35, -53, 16, 7, parallax: .2);
        // The game moves a platform with its tiles. So each beam has its own three pictures: a 4 unit trunk as the left piece, weed as the middles, its right end.
        L.Platform("floor", 0, 0, W, null); foreach (var (id, x, s) in new[] { ("beam_left", 2.5, 1), ("beam_middle", 9.5, 2), ("beam_right", 16.5, 3) }) { var (a, b, c) = Trunk(s); L.Slices(id, a, b, c); L.Platform(id, x, 2.7, 5, id); }
        L.Save("drip.png", Drip(200)); foreach (var (x, i) in new[] { (1.9, 0), (8.6, 1), (16.0, 2), (22.3, 3) }) L.Prop("drip_" + i, "drip.png", x, .06, -12, 20, 10 + i);
        L.Save("rings.png", Rings(250, 24, 12, 25, 110)); for (int i = 0; i < 3; i++) L.Prop("rings_" + i, "rings.png", 4 + i * 8, -.86, -4, 12, 9 + i);
        L.Save("dust.png", Dust(200, 240, 30, 3, C("E2DFBC"))); L.Prop("dust", "dust.png", Hole, 1.2, -15, 24, 4); L.Save("feather.png", Feather(64, 230, 1)); L.Prop("feather", "feather.png", 13.1, 1.0, -14, 32, 5);
        L.Save("water_film.png", Film(832)); L.Prop("water_film", "water_film.png", 12, -.1, 12, 8, 8);
        L.Save("edge_wall.png", Edge(51, 1)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);

        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(18, 0), ["bossStage"] = new(12, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(Hole, 6.5, "#D8D6B4", 7, .6); L.Light(Hole, 1.4, "#A9BCA4", 7, .4); L.Light(4, 3, "#6F8C84", 6, .3); L.Light(20, 3, "#6F8C84", 6, .3); L.MaxRise = 2.7; L.WriteJson(); return L;
    }

    /// <summary>Open water beyond the last posts: a low band of daylight under the planks.</summary>
    static PixelCanvas Back(Location L)
    {
        var c = L.NewLayer(.92); int hz = Y(Line + .75); double cx = Px(Mid, .92); c.Shade(0, 0, c.Width, 415, (x, y) => { double e = Math.Abs(x - cx) / 330.0; return y < hz ? Pick(Deep, .24 + .56 * Math.Exp(-Math.Pow((hz - y) / 95.0, 2)) - e * e * .3 + (Fbm(x / 50.0, y / 12.0, 3, 3) - .5) * .3, x, y, .8) : Pick(Deep, .56 - (y - hz) / 130.0 - e * .2 + (Noise(x / 9.0, y / 1.5, 4) - .5) * .22, x, y, .7); }); return c;
    }

    static void Water(PixelCanvas c, int y0, double tone, double fall, int seed) => c.Shade(0, y0, c.Width, 415, (x, y) => Pick(Deep, tone - (y - y0) / fall + (Noise(x / (7 + (y - y0) * .3), y / 1.6, seed) - .5) * .2, x, y, .6));

    /// <summary>One wooden pile with weed, barnacles and a tide mark. foot is the water line.</summary>
    static void Pile(PixelCanvas c, double cx, double r, int foot, Rgba[] m, int seed, double lit, double side)
    {
        int tide = foot - (int)(r * 5.2); c.Shade((int)(cx - r - 3), 0, (int)(cx + r + 3), foot - 1, (x, y) =>
        {
            double sway = Math.Sin(y / 70.0 + seed) * r * .12, u = (x + .5 - cx - sway) / r, weed = y > tide ? (Noise(x / 2.0, y / 5.0, seed) - .3) * .35 : 0; if (Math.Abs(u) > 1 + weed) return Rgba.Clear;
            double t = lit * (.62 - Math.Abs(u - side * .55) * .5) + (Noise(x / 1.6, y / 30.0, seed + 1) - .5) * .24; bool ring = (y + seed * 37) % 118 < Math.Max(2, r * .35); if (ring) return Pick(Red, t * .8, x, y, .3); if (y > tide) { double v = (y - tide) / (double)(foot - tide); if (Noise(x / 2.2, y / 2.2, seed + 3) > .74 - v * .1) return Pick(m, t + .22, x, y); return Pick(Moss, t * .9 - v * .12, x, y, .5); } return Pick(m, t, x, y, .5);
        });
        // broken reflection
        for (int y = foot; y < Math.Min(415, foot + r * 4.5); y++) { double k = 1 - (y - foot) / (r * 4.5); int o = (int)(Math.Sin(y * 1.1 + seed) * 2.2); if ((y - foot) % 4 == 3) continue; for (int x = (int)(cx - r); x < cx + r; x++) if (c.Get(x + o, y).A > 0 && PixelCanvas.Bayer(x, y) < k) c.Px[y * c.Width + Math.Clamp(x + o, 0, c.Width - 1)] = Rgba.Lerp(c.Get(x + o, y), m[1], .65); }
    }

    static PixelCanvas Far(Location L)
    {
        var c = L.NewLayer(.7); var m = Post.Select(q => Rgba.Lerp(q, Deep[3], .62)).ToArray(); int foot = Y(Line + .35); Water(c, foot - 4, .5, 260, 14); c.Rect(0, 0, c.Width, Y(8.2), m[0]);
        for (int k = 0; k < 40; k++) c.Rect(0, Y(8.2) - k * 5, c.Width, 1, m[1]); for (int i = -1; i < 26; i++) { double x = i * 31 + (Hash(i, 1, 6) - .5) * 12; if (Math.Abs(x - Px(Mid, .7)) < 26) continue; Pile(c, x, 4.2 + Hash(i, 2, 6) * 1.6, foot + (int)(Hash(i, 3, 6) * 4), m, i + 40, .9, Math.Sign(Px(Hole, .7) - x)); if (i % 2 == 0) c.Limb(new(x, Y(7.6)), new(x + 31, Y(5.9)), 1.6, 1.6, m[1]); }
        for (int x = 0; x < c.Width; x++) { int y = Y(8.2); c.Set(x, y, m[3]); c.Rect(x, y + 1, 1, 5, m[1]); } return c;
    }

    /// <summary>The skeleton of a whale that swam in under the pier a very long time ago, seen from the side, ribs like a broken vault.</summary>
    static void Whale(PixelCanvas c)
    {
        var b = Ramp("1D2B2A 2C403D 445B54 65796B 929C84 BDBE9E"); double x0 = Px(5.6, .4), wl = Y(Line - .1); Pt Spine(double t) => new(x0 + t * 470, Y(5.0) - Math.Sin(t * Math.PI * .92 + .16) * 44 + t * 74);
        for (int far = 1; far >= 0; far--) for (int k = 0; k < 13; k++)
        {   // paired ribs: the far side is darker and stands a little to the right
            double t = .27 + k * .046; if (k is 5 && far == 0 || k is 9 && far == 0) continue; Pt p = Spine(t); double len = 104 * Math.Sin((k + 2.4) / 15.5 * Math.PI) + 8, dx = far == 1 ? 15 : 0; Pt prev = p + new Pt(dx * .3, 0); for (int j = 1; j <= 12; j++) { double s = j / 12.0; Pt q = new(p.X + dx + Math.Sin(s * 2.7) * -21 + s * 18, p.Y + s * len); if (q.Y > wl + 3 || k == 7 && far == 0 && s > .55) break; double r = 3.5 - s * 1.9 - far * .6; var col = far == 1 ? b[1] : s < .25 ? b[4] : s < .7 ? b[3] : b[2]; c.Limb(prev, q, r, r, (_, sd) => far == 1 ? b[1] : sd > .25 ? b[2] : col); prev = q; }
        }
        for (int k = 0; k < 34; k++) { double t = .2 + k * .0242; Pt p = Spine(t), n = Spine(t + .01) - p; double a = Math.Atan2(n.Y, n.X) * 180 / Math.PI, s = 7.4 - Math.Abs(k - 9) * .17; if (p.Y > wl) break; Pt U(double x, double y) => p + new Pt(x, y).Rotate(a); c.Poly(new[] { U(-2, -s * .5), U(-3.4, -s * 1.9), U(.5, -s * 1.8), U(3, -s * .5) }, b[3]); c.Ellipse(p, s * .82, s * .74, (u, v) => v < -.35 ? b[5] : v < .25 ? b[4] : b[2], a); c.Line(U(s * .8, -s * .5), U(s * .8, s * .5), b[0]); }
        // Skull resting on the bottom, the long jaw towards the left
        Pt S(double x, double y) => Spine(.2) + new Pt(x, y).Rotate(-14); c.Poly(PixelCanvas.Smooth(new[] { S(4, -12), S(-22, -21), S(-46, -13), S(-84, 6), S(-124, 30), S(-128, 37), S(-88, 24), S(-52, 18), S(-28, 26), S(0, 14) }), (x, y) => { double u = (y - S(0, 0).Y + (x - S(0, 0).X) * -.25) / 26; return Pick(b, .78 - u * .4 + (Noise(x / 7.0, y / 4.0, 3) - .5) * .2, x, y, .4); }); c.Poly(PixelCanvas.Smooth(new[] { S(-24, 24), S(-54, 27), S(-96, 42), S(-132, 60), S(-134, 65), S(-92, 54), S(-50, 40), S(-22, 34) }), (x, y) => Pick(b, .5 + (Noise(x / 7.0, y / 4.0, 4) - .5) * .2, x, y, .4)); c.Ellipse(S(-19, 3), 8, 6.4, b[0]); c.Ellipse(S(-17, 1), 4, 3, Deep[0]); c.Line(S(-48, -4), S(-96, 16), b[2]);
        // Weed hanging from the backbone
        for (int k = 0; k < 15; k++) { Pt p = Spine(.24 + Hash(k, 1, 8) * .5); int l = 8 + (int)(Hash(k, 2, 8) * 24); for (int j = 0; j < l; j++) c.Rect((int)(p.X + Math.Sin(j * .3 + k) * 1.6), (int)p.Y + j, k % 3 == 0 ? 2 : 1, 1, j % 5 == 4 ? Moss[4] : Moss[3]); }
    }

    static PixelCanvas MidPosts(Location L)
    {
        var c = L.NewLayer(.4); var m = Post.Select(q => Rgba.Lerp(q, Deep[2], .42)).ToArray(); int foot = Y(Line - .35); Water(c, foot - 6, .4, 240, 24); Whale(c);
        for (int x = 0; x < c.Width; x++) for (int y = foot - 6; y < 415; y++) if (y - foot + 6 > Noise(x / 5.0, 1, 7) * 5) c.Set(x, y, Pick(Deep, .38 - (y - foot) / 240.0 + (Noise(x / 9.0, y / 1.6, 25) - .5) * .2, x, y, .6));
        foreach (var (x, r) in new[] { (-.4, 9.5), (3.2, 8.0), (20.9, 8.5), (24.2, 9.5) }) Pile(c, Px(x, .4), r, foot + 4, m, (int)(x * 7) + 9, .92, Math.Sign(Hole - x)); int top = Y(8.75); c.Rect(0, 0, c.Width, top, m[0]); for (int k = 1; k < 20; k++) c.Rect(0, top - k * 9, c.Width, 2, m[1]);
        c.Shade(0, top, c.Width, top + 13, (x, y) => y == top ? m[4] : y > top + 11 ? m[0] : Pick(m, .4 + (Noise(x / 20.0, y / 2.0, 5) - .5) * .4, x, y)); foreach (var (a, b) in new[] { (-.4, 3.2), (24.2, 20.9) }) c.Limb(new(Px(a, .4), Y(4.6)), new(Px(b, .4), Y(8.5)), 4.5, 4.5, (_, s) => s * Math.Sign(b - a) < -.4 ? m[3] : m[1]); return c;
    }

    static bool InHole(int x, int y) { double cx = X(Hole), u = (x + .5 - cx) / 32.0, r = 1.95 + (Noise(y / 9.0, u < 0 ? 1 : 2, 63) - .5) * .5 + (Hash((y + (u < 0 ? 0 : 5)) / 12, u < 0 ? 3 : 4, 63) - .5) * .7; return Math.Abs(u) < r && y < Y(8.0); }

    static PixelCanvas Near(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width, deck = Y(8.05); double cx = X(Hole);
        // Planks of the pier from below, joists end on, and the hole
        c.Shade(0, 0, w, deck, (x, y) => { if (InHole(x, y)) return Rgba.Clear; int d = deck - y, k = (d + 200) / 15, a = (d + 200) % 15; double light = Math.Exp(-Math.Pow((x - cx) / 105.0, 2)); if (a == 0) return Hash(x / 40, k, 5) > .72 ? Rgba.Lerp(Deep[6], Deep[8], light) : Post[0]; return Pick(Post, .16 + light * .42 + (Hash(k, x / 170, 7) - .5) * .12 + (Noise(x / 24.0, y / 1.7, 8) - .5) * .26, x, y, .5); });
        for (int y = 0; y < deck; y++) for (int x = X(Hole - 3); x < X(Hole + 3); x++) if (!InHole(x, y)) { if (InHole(x + 1, y) || InHole(x - 1, y)) Put(c, x, y, C("CFC8A0")); else if (InHole(x + 3, y) || InHole(x - 3, y)) Put(c, x, y, Wood[5]); }
        // Sky over the hole: washed-out day behind splintered ends
        c.Shade(X(Hole - 2.7), 0, X(Hole + 2.7), deck, (x, y) => c.Get(x, y).A == 0 && InHole(x, y) ? Pick(Ramp("7F8C80 A6AE98 C9CCAE E6E3C4 F4F0D6"), .62 + (Fbm(x / 26.0, y / 9.0, 9, 3) - .5) * .8 - Math.Abs(x - cx) / 170.0, x, y, .8) : Rgba.Clear);
        foreach (var (o, y, a, l) in new[] { (-1.75, 8.5, 62.0, 40), (-1.2, 9.1, 80, 34), (1.8, 8.6, 118, 44), (1.1, 9.3, 100, 28), (-1.95, 8.1, 40, 26) }) { Pt p = new(X(Hole + o), Y(y)), q = p + new Pt(l, 0).Rotate(a); c.Limb(p, q, 3.4, 1.2, (t, s) => s < -.3 ? Wood[5] : s < .4 ? Wood[3] : Wood[1]); }
        foreach (var (o, l) in new[] { (-1.5, 64), (1.45, 86), (1.6, 40) }) for (int j = 0; j < l; j++) { int x = X(Hole + o) + (int)(Math.Sin(j / (double)l * 2.4) * 7 * Math.Sign(o)); Put(c, x, Y(8.6) + j, Red[4]); Put(c, x + 1, Y(8.6) + j, Red[1]); }   // bent reinforcing bars
        for (int i = 0; i < 14; i++) { double x = .4 + i * 1.85; if (Math.Abs(x - Hole) < 2.3) continue; int px = X(x) - 8; double light = Math.Exp(-Math.Pow((px - cx) / 150.0, 2)); int s = Math.Sign(cx - px); c.Shade(px, deck - 5, px + 16, deck + 12, (a, b) => { int u = s > 0 ? a - px : 16 - (a - px); return u == 16 || b == deck - 5 ? Pick(Post, .45 + light * .5, a, b) : b == deck + 12 || u == 0 ? Post[0] : Pick(Post, .2 + light * .25 + (Hash(a / 2, b / 2, i) - .5) * .12, a, b); }); }
        // Bearing piles of the front row, clear of the beams' ends, with iron shoes the beams rest on
        foreach (var (x, r) in new[] { (1.75, 13.0), (8.5, 12.0), (15.55, 12.0), (22.3, 13.0) }) { Pile(c, X(x), r, Y(.12), Post, (int)(x * 9) + 3, .74 + .3 * Math.Exp(-Math.Pow((x - Hole) / 6, 2)), Math.Sign(Hole - x)); foreach (int s in new[] { -1, 1 }) { if (x < 3 && s < 0 || x > 21 && s > 0) continue; int bx = X(x) + (int)(s * r); for (int k = 0; k < 15; k++) { c.Rect(s > 0 ? bx : bx - k, Y(1.98) + k, 1, 1, Red[2]); } c.Poly(new Pt[] { new(bx - s * 2, Y(1.98)), new(bx + s * 29, Y(1.98)), new(bx - s * 2, Y(1.2)) }, (a, b) => b < Y(1.98) + 2 ? Red[4] : (a - bx) * s < 2 ? Red[1] : Red[2]); } }
        // Fallen slab and planks lie in the pool of light, behind the lane
        c.Poly(new Pt[] { new(cx - 74, Y(.1)), new(cx - 58, Y(.62)), new(cx - 12, Y(.95)), new(cx + 14, Y(.55)), new(cx + 26, Y(.1)) }, (x, y) => { double t = .46 - (y - Y(.95)) * .008 + Damp(x, y, 5) * .7; return Pick(Wall, t, x, y, .4); }); c.Line(new(cx - 58, Y(.62)), new(cx - 12, Y(.95)), Wall[6]); c.Line(new(cx - 12, Y(.95)), new(cx + 14, Y(.55)), Wall[5]); foreach (var (a, b, d, e) in new[] { (20.0, .1, 74.0, .85), (44, .1, 60, .5), (-96, .1, -66, .55) }) c.Limb(new(cx + a, Y(b)), new(cx + d, Y(e)), 3, 2.6, (_, s) => s < -.2 ? Wood[4] : Wood[2]);
        // Water behind the lane, up to the feet
        c.Shade(0, Y(.42), w, Y(0), (x, y) => { double d = Math.Exp(-Math.Pow((x - cx) / 120.0, 2)); if (y - Y(.42) < 2 + Noise(x / 8.0, 1, 12) * 3) return Rgba.Clear; return Pick(Deep, .2 + d * .26 + (Noise(x / 12.0, y / 1.7, 13) - .5) * (.16 + d * .3), x, y, .6); });
        Neon.Calm(c, 3.0, 1.0, .74, C("0B1314")); return c;
    }

    /// <summary>Planks under a film of water, seen from slightly above; the light well breaks on them.</summary>
    static PixelCanvas Drowned(int w)
    {
        var c = new PixelCanvas(w, 80); double cx = X(Hole); c.Shade(0, 0, w - 1, 79, (x, y) =>
        {
            if (y == 0) return C("B4C0AC"); if (y == 1) return C("5F766E"); double v = y / 34.0, edge = 33 + Noise(x / 13.0, 3, 5) * 6; double sk = x + (x - w / 2.0) * v * .12; int k = (int)Math.Floor(sk / 27), a = Neon.Wrap((int)sk, 27); double pool = Math.Exp(-Math.Pow((x - cx) / (92 + y * 1.4), 2));
            if (y > edge) { double run = Noise(x / 2.5, y / 40.0, 9); return y < edge + 1.4 ? Deep[5] : (x % 134) < 22 ? Pick(Post, .3 + (run - .5) * .3, x, y) : Pick(Deep, .13 + pool * .1 + (run - .5) * .1 - (y - 40) / 420.0, x, y); }
            double wood = .3 + (Hash(k, 1, 4) - .5) * .2 + (Noise(sk / 2.2, y / 26.0, 5) - .5) * .24 - v * .1; if (a == 0) wood -= .22; if (Hash(k, 2, 4) > .9) wood = .04; var p = Rgba.Lerp(Pick(Post, wood + .1, x, y, .5), Deep[3], .42);
            double web = Math.Abs(Noise(x / 11.0, y / 3.4, 21) - Noise(x / 8.0 + 40, y / 4.2, 22)); if (web < .05 + pool * .05) p = Rgba.Lerp(p, pool > .35 ? Deep[7] : Deep[6], .14 + pool * .42); if (Noise(x / 26.0, y / 1.5, 30) > .7) p = Rgba.Lerp(p, Deep[5 + (int)(pool * 2.9)], .4); return p;
        }); return c;
    }

    static PixelCanvas Fore(Location L)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var d = C("050808"); var f = new PixelCanvas(w, Location.H); f.Rect(0, 0, w, 26, d); for (int x = 0; x < w; x++) { int h = (int)(Math.Pow(Noise(x / 5.0, 1, 5), 3) * 40 + Noise(x / 50.0, 2, 5) * 12); f.Rect(x, 26, 1, h, d); }
        foreach (double x in new[] { 10.0, w - 22 }) { f.Limb(new(x, 0), new(x + 6, 416), 17, 20, d); } for (int x = 0; x < w; x++) { int h = 6 + (int)(Noise(x / 30.0, 1, 9) * 12); f.Rect(x, 416 - h, 1, h, d); } foreach (double x in new[] { 250.0, 268, 281, 560, 590, 730 }) for (int j = 0; j < 30; j++) f.Rect((int)(x + Math.Sin(j * .16 + x) * 4), 416 - j, 3 - j / 14, 1, d); f.Rim(0, -1, C("22302E")); c.Blit(f, 0, 0); return c;
    }

    // ---------- moving pieces ----------
    /// <summary>Light falling through the hole; its edges breathe as clouds pass.</summary>
    static PixelCanvas Well() => PixelCanvas.Strip(Frames(12, 300, 270, (c, i, t) =>
    {
        double br = .88 + .12 * Math.Sin(t * Tau); for (int y = 0; y < 270; y++) for (int x = 0; x < 300; x++) { double v = y / 270.0, hw = 50 + v * 62, u = (x + .5 - 150 - v * 8) / hw; if (Math.Abs(u) > 1) continue; double ray = .5 + .7 * Noise(u * 7 + 20, 1 + Math.Sin(t * Tau) * .25, 5) - .15; double s = Step((1 - v * .58) * Math.Min(1, (1 - Math.Abs(u)) * 3.2) * ray * br, x, y, 8); if (s > 0) c.Set(x, y, C("DDDCB8").WithAlpha((byte)(112 * s))); }
    }));

    /// <summary>Broken highlights on standing water, brightest where the day falls in. One strip spans the whole place, so there is no seam.</summary>
    static PixelCanvas Glints(int w, int h, int frames, int seed, double gain) => PixelCanvas.Strip(Frames(frames, w, h, (c, i, t) =>
    {
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { double u = (x - w / 2.0) / 130.0, pool = Math.Exp(-u * u), px = x / (5.0 + y * .35), n = Noise(px, y / 1.3 + 100, seed) * (.5 + .5 * Math.Cos(t * Tau)) + Noise(px + 30, y / 1.3 + 50, seed) * (.5 - .5 * Math.Cos(t * Tau)) + (Noise(px * .5, y, seed + 2) - .5) * Math.Sin(t * Tau) * .4; double lim = .86 - pool * .26; if (n > lim) c.Set(x, y, Deep[pool > .5 ? 8 : pool > .15 ? 7 : 5].WithAlpha((byte)(gain * (90 + pool * 120)))); }
    }));

    /// <summary>Ankle-deep film in front of the feet. Low, thin and calm: it must never read as a surge.</summary>
    static PixelCanvas Film(int w) => PixelCanvas.Strip(Frames(8, w, 10, (c, i, t) =>
    {
        for (int x = 0; x < w; x++) { double a = x * Tau / w, top = 3.4 + 1.1 * Math.Sin(a * 11 + t * Tau) + .7 * Math.Sin(a * 23 - t * Tau); double pool = Math.Exp(-Math.Pow((x - w / 2.0) / 120.0, 2)); for (int y = (int)top; y < 10; y++) c.Set(x, y, y == (int)top ? Rgba.Lerp(C("7F958A"), C("E2DFBC"), pool).WithAlpha((byte)(Noise(x / 7.0 + Math.Cos(t * Tau) * .6, Math.Sin(t * Tau) * .6 + 2, 3) > .4 ? 150 : 70)) : C("3A5450").WithAlpha(92)); }
    }));

    static PixelCanvas Net(int w, int h, int seed) => PixelCanvas.Strip(Frames(16, w, h, (c, i, t) =>
    {
        double s = Math.Sin(t * Tau) * 3; Pt P(double u, double v) => new(w * (.08 + .84 * u) + s * v * v + Math.Sin(v * 4 + seed) * 3 * v + (u - .5) * -v * w * .22, 2 + v * (h - 14) * (.62 + .38 * Math.Pow(Math.Abs(Math.Sin(u * Math.PI * (1.5 + seed % 2 * .5) + seed)), .8))); var q = C("5F6A54"); int nu = w / 9, nv = h / 9;
        for (int a = 0; a <= nu; a++) for (int b = 0; b < nv; b++) { if (Hash(a, b, seed) > .93) continue; double u = a / (double)nu, v = b / (double)nv, o = b % 2 == 0 ? 0 : .5 / nu, o2 = b % 2 == 0 ? .5 / nu : 0; foreach (int k in new[] { -1, 1 }) { double u2 = u + o + (o2 - o) * 1 + (k < 0 ? -.5 / nu : .5 / nu) - (o2 - o); if (u2 is < 0 or > 1 || u + o > 1) continue; c.Line(P(u + o, v), P(u2, v + 1.0 / nv), v < .3 ? C("454E3F") : q); } }
        for (int a = 0; a <= nu; a += 3) { Pt p = P(a / (double)nu, 1); c.Ellipse(p, 3, 3, (x, y) => y < -.2 ? C("A87A4C") : C("6B4529")); } for (int x = 0; x < w; x++) { c.Set(x, 1, Wood[4]); c.Set(x, 2, Wood[1]); }
    }));

    static PixelCanvas Buoys() => PixelCanvas.Strip(Frames(16, 40, 96, (c, i, t) =>
    {
        double s = Math.Sin(t * Tau) * 2.5; foreach (var (o, l, m) in new[] { (-6.0, 58.0, Flannel), (5.0, 80.0, Wood), (0.0, 36.0, Denim) }) { Pt a = new(20 + o * .3, 0), b = new(20 + o + s * l / 80, l); c.Line(a, b, Wood[3]); c.Ellipse(b + new Pt(0, 6), 5.4, 7, (u, v) => Math.Abs(v) < .16 ? C("A9A78E") : u + v * .5 < -.5 ? m[5] : u < .3 ? m[3] : m[2]); }
    }));

    /// <summary>A rowing boat that has nearly given up, rocking on its line.</summary>
    static PixelCanvas Boat() => PixelCanvas.Strip(Frames(16, 150, 62, (c, i, t) =>
    {
        double a = -9 + Math.Sin(t * Tau) * 1.3, dy = Math.Sin(t * Tau + 1) * .8; var m = Ramp("0F1716 1C2826 2C3B37 42524A 62705F"); Pt P(double x, double y) => new Pt(75, 34 + dy) + new Pt(x, y).Rotate(a); c.Poly(PixelCanvas.Smooth(new[] { P(-62, -12), P(-30, -7), P(20, -7), P(60, -16), P(50, 10), P(20, 22), P(-30, 21), P(-54, 8) }, 5), (x, y) => { double v = y - (34 + dy) + (x - 75) * .15; return (int)(v + 60) % 7 == 0 ? m[0] : Pick(m, .62 - v * .012 + (Noise(x / 12.0, y / 3.0, 5) - .5) * .25, x, y, .4); }); c.Limb(P(-62, -12), P(-20, -7), 1.6, 1.6, m[4]); c.Limb(P(-20, -7), P(24, -7), 1.6, 1.6, m[4]); c.Limb(P(24, -7), P(60, -16), 1.6, 1.6, m[4]); c.Limb(P(8, -8), P(44, -30), 1.2, 1.2, m[3]); c.Ellipse(P(47, -32), 5, 2.2, m[3], a - 32);
        for (int x = 0; x < 150; x++) { int y0 = 44 + (int)(1.6 * Math.Sin(x * .16 + t * Tau)); for (int y = y0; y < 62; y++) if (c.Get(x, y).A > 0) { if (y == y0) c.Px[y * 150 + x] = Deep[5]; else if (y > y0 + 9 || (y - y0) % 3 == 2) c.Erase(x, y); else c.Px[y * 150 + x] = Rgba.Lerp(c.Get(x, y), Deep[2], .6); } }
    }));

    /// <summary>Cuts a beam into the three platform tiles. Tiles overlap in the scene, so the middle one only holds what hangs below the wood.</summary>
    static (PixelCanvas, PixelCanvas, PixelCanvas) Trunk(int seed)
    {
        var whole = Beam(seed); PixelCanvas Part(int x0, int w) { var o = new PixelCanvas(w, whole.Height); for (int y = 0; y < whole.Height; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = whole.Get(x0 + x, y); return o; }
        var mid = new PixelCanvas(32, 44); for (int k = 0; k < 4; k++) { int x = 4 + k * 7 + (int)(Hash(k, 3, seed) * 4), l = 4 + (int)(Hash(k, 4, seed) * 14); for (int j = 0; j < l; j++) { int a = x + (int)(Math.Sin(j * .4 + k) * 1.2); mid.Set(a, 24 + j, j == l - 1 ? Moss[4] : Moss[k % 2 + 2]); if (j < l / 2) mid.Set(a + 1, 24 + j, Moss[1]); } }
        return (Part(0, 128), mid, Part(128, 32));
    }

    /// <summary>One loose cross beam, whole picture. top row is the walkable edge.</summary>
    static PixelCanvas Beam(int seed)
    {
        var c = new PixelCanvas(160, 44); for (int x = 0; x < 160; x++)
        {
            int l = (int)(Hash(1, x / 2, 0) * 0) + (int)(5 * Noise(x < 80 ? 1 : 2, 1, seed)); double end = Math.Min(x, 159 - x); for (int y = 0; y < 23; y++) { double jag = 1 + 5 * Noise(y / 2.0, x < 80 ? 1 : 2, seed + 4); if (y > 1 && end < jag) continue; double t = y switch { < 4 => .74, < 7 => .58, > 20 => .1, _ => .42 - (y - 7) * .011 }; t += (Noise(x / 22.0, y / 1.6, seed) - .5) * .3 - (Math.Abs(Noise(x / 30.0, y / 6.0, seed + 2) - .5) < .02 ? .25 : 0) + (end < jag + 2 ? .12 : 0); c.Set(x, y, y == 0 ? Lip : y == 1 ? LipLow : Pick(Wood, t + .04, x, y, .35)); }
        }
        foreach (int x in new[] { 24 + seed * 3, 122 - seed * 4 }) { c.Rect(x, 2, 12, 22, Red[2]); c.Rect(x, 2, 12, 2, Red[4]); c.Rect(x, 2, 1, 22, Red[4]); c.Rect(x + 11, 2, 1, 22, Red[0]); foreach (int y in new[] { 7, 17 }) { c.Rect(x + 4, y, 4, 4, Red[1]); c.Rect(x + 4, y, 3, 1, Red[5]); } } // iron straps
        for (int k = 0; k < 17; k++) { int x = 8 + (int)(Hash(k, 1, seed) * 144), l = x is > 28 and < 132 ? 0 : 5 + (int)(Hash(k, 2, seed) * 15); for (int j = 0; j < l; j++) c.Set(x + (int)(Math.Sin(j * .4 + k) * 1.2), 22 + j, j == l - 1 ? Moss[4] : Moss[k % 2 + 2]); } for (int x = 6; x < 154; x++) if (Noise(x / 7.0, 1, seed + 8) > .56) c.Rect(x, 3, 1, 2 + (int)(Noise(x / 2.0, 1, 9) * 4), Moss[4]);
        c.Outline(Soot); for (int x = 0; x < 160; x++) { c.Px[x] = Lip; } return c;
    }
}

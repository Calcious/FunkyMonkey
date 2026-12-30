using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Hit;
namespace EnvironmentForge;

/// <summary>The top of the tower after everything broke. No lamp, no curtain, no picture of him: his own name lies in pieces, half a gold record sticks in the roof, and above it the clouds turn in grooves around the first light.</summary>
public static class MainFinale
{
    const double W = 32, Mid = 16;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static int Px(double x, double p) => (int)((At(x, p) + 1) * 32);
    static readonly Rgba[] Dawn = Ramp("100F28 1C1C40 2E2E5C 474676 6A6490 9A8AA4 CCB4AC F0DAB4 FFF4D8");
    static readonly Rgba[] CloudFar = Ramp("34386A 4C4E80 6E6C98 9A92AE C8B8B8 F0DCBC"), CloudMid = Ramp("222A54 303A68 434E7E 5F6892 8488A6 B4AEB4"), CloudNear = Ramp("1C2648 263256 334168 43527C 586890 7886A6");
    static readonly Rgba Calm = C("36446C");

    public static Location Build(string root)
    {
        var L = new Location(root, "main_finale", "Off the Record", W); var sky = Sky(L); L.Layer("sky", .94, -100, sky); PixelCanvas far = Emo.CloudTile(1280, 200, 76, CloudFar, 6), mid = Emo.CloudTile(1280, 170, 62, CloudMid, 10), close = Emo.CloudTile(1280, 140, 78, CloudNear, 15);
        PopLounge.Drift(L, "clouds_far", -90, far, .35, -1.0); PopLounge.Drift(L, "clouds_mid", -80, mid, .8, -1.4); PopLounge.Drift(L, "clouds_near", -70, close, 1.5, -1.5);
        PixelCanvas wreck = Wreck(L), near = Near(L); L.Layer("wreck", .12, -60, wreck); L.Layer("near", 0, -40, near);
        var still = L.NewLayer(0); still.Blit(far, 0, Y(-1.0) - 200); still.Blit(mid, 0, Y(-1.4) - 170); still.Blit(close, 0, Y(-1.5) - 140);
        L.Layer("ground", 0, -5, Ground(Rust.Behind(Mid, (sky, .94), (still, 0), (wreck, .12), (near, 0)), Slabs, Below, Ivory, Old[5], .26, .9)); L.Layer("foreground", -.25, 50, Fore(L));
        L.Save("wind.png", Wind()); L.Prop("wind_a", "wind.png", 7, 5.2, -45, 24, 11, "center"); L.Prop("wind_b", "wind.png", 19, 6.6, -45, 24, 10, "center"); L.Prop("wind_c", "wind.png", 28, 4.6, -45, 24, 12, "center");
        L.Save("contracts.png", Contracts()); foreach (var (x, y, i) in new[] { (6.0, 3.4, 0), (16, 4.6, 1), (26, 3.0, 2) }) L.Prop("contracts_" + i, "contracts.png", x, y, -44, 32, 9 + i, "bottom-center");
        L.Save("shards.png", Shards()); L.Prop("shards_l", "shards.png", 9.2, 5.6, -42, 24, 5, "center"); L.Prop("shards_r", "shards.png", 22.8, 5.9, -42, 24, 4.4, "center");
        Walls(L, W, (a, x, y) => { double cut = Hash(y / 26, 3, 5) * 5 * Math.Abs(Wrap(y, 26) - 13) / 13; if (a < cut) return Rgba.Clear; int k = Wrap(y + 20, 150); if (a < cut + 1.5) return Cold[6]; if (k < 8) return Metal(k / 4.0 - 1, x, y, Old); return Pick(Cold, .46 - a * .006 + Vein(x + 90, y, 8) * 1.3, x, y, .4); });
        Deck(L, "slab", 28, Ivory, Gilt[4], (e, x, y) => { double b = 15 + 9 * Fbm(x / 9.0, 2, 6, 2, 0); if (e < 99 && (e < Hash(y / 5, 1, 3) * 5 + Math.Max(0, y - 12) * 1.1) || y > b + 3) return Rgba.Clear; if (y < 5) return Metal((y - 2) / 1.5 - 1, x, y, Gilt, .9); if (y == 5) return Ink; if (y > b) return Pick(Cold, .24, x, y, .3); double crack = Math.Abs(Fbm(x / 13.0, y / 6.0, 9, 2) - .5); return Pick(Cold, crack < .02 ? .15 : .56 - (y - 6) * .02 + Vein(x, y, 5), x, y, .3); });
        L.Platform("floor", 0, 0, W, null); L.Platform("slab_left", 3.5, 2.6, 5, "slab"); L.Platform("slab_right", 23.5, 2.6, 5, "slab"); L.Platform("slab_top", 13, 5.2, 6, "slab");
        L.Doc.spawns = EmoRun.Spawns(5.5, W - 6.5, Mid); L.Light(Mid, 7.4, "#FFE9B0", 9, .55); L.Light(6, 3, "#8488A6", 6, .35); L.Light(26, 3, "#8488A6", 6, .35); L.WriteJson(); return L;
    }

    /// <summary>The sky is a record: grooves of cloud around a hole of light.</summary>
    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.94); double cx = Px(Mid, .94), cy = Y(7.2); c.Shade(0, 0, c.Width - 1, 415, (x, y) =>
        {
            double dx = x + .5 - cx, dy = (y + .5 - cy) * 1.55, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx); if (r < 20) return White; double rr = r + (Fbm(a / Tau * 12 + 12, r / 60, 5, 3, 12) - .5) * 26; double groove = Frac(rr / 27), g = groove < .16 ? -.12 : groove < .34 ? .10 : 0; double fine = (int)(rr / 4.5) % 2 == 0 ? .018 : -.018;
            double streak = (Fbm(a / Tau * 22 + 22, rr / 27, 7, 3, 22) - .5) * .30, sheen = Math.Pow(Math.Abs(Math.Cos(a + .5)), 8) * .16; double t = 1.02 - Math.Pow(r / 460, .42) * .92 + (g + streak) * Math.Min(1, r / 70) + fine + sheen * Math.Min(1, r / 110); return Pick(Dawn, t, x, y, .7);
        }); return c;
    }

    /// <summary>Letters as tall as a man, made of sheet gold, thrown about.</summary>
    static void Letter(PixelCanvas c, char ch, double cx, double foot, double h, double deg, Rgba[] m, double dim)
    {
        double w = Rap.TextWidth(ch.ToString(), 1, 0); int R = (int)(h * 1.2); var o = new PixelCanvas(R * 2, R * 2); Pt T(Pt p, double ox) => new Pt(R, R) + (new Pt((p.X - w / 2) * h, (p.Y - .5) * h)).Rotate(deg) + new Pt(ox, 0); double th = h * .115;
        for (int s = 9; s >= 0; s--) Rap.Glyphs(ch, (a, b) => o.Limb(T(a, s), T(b, s), th, th, s > 0 ? Old[s > 7 ? 1 : 2] : Old[4])); Rap.Glyphs(ch, (a, b) => o.Limb(T(a, 0), T(b, 0), th - 1.5, th - 1.5, (t, v) => Pick(m, .62 - v * .16, (int)(t * 30), (int)(v * 8), .3))); o.Outline(Ink);
        int low = 0; for (int i = 0; i < o.Px.Length; i++) if (o.Px[i].A > 0) { low = i / o.Width; o.Px[i] = Rgba.Lerp(Calm, o.Px[i], dim); } c.Blit(o, (int)(cx - R), (int)(foot - low + 5));
    }
    static PixelCanvas Wreck(Location L)
    {
        var c = L.NewLayer(.12); int fy = Y(0); double cx = Px(Mid, .12), cy = Y(2.5);
        // half a record, bigger than the house it was made for
        var o = new PixelCanvas(360, 360); Record(o, 180, 180, 172, Old, Bottle, .52, .3); double tilt = -17 * Math.PI / 180; for (int y = 0; y < 360; y++) for (int x = 0; x < 360; x++) { double u = (x - 180) * Math.Cos(tilt) + (y - 180) * Math.Sin(tilt), v = -(x - 180) * Math.Sin(tilt) + (y - 180) * Math.Cos(tilt); double edge = 62 + (Hash((int)Math.Floor(u / 23), 1, 6) - .5) * 34 + Math.Abs(Frac(u / 23) - .5) * 22; double top = -150 + Math.Abs(u - 54) * 1.9; bool chip = v < top + Hash((int)(u / 9), 2, 5) * 9 && Math.Abs(u - 54) < 40; if (v > edge || chip) o.Erase(x, y); else if (o.Get(x, y).A > 0) { double k = Math.Abs(u - 54 + Math.Sin(v / 13) * 6 + (Hash((int)(v / 11), 3, 4) - .5) * 9); if (v < 30 && k < 1.6) o.Px[y * 360 + x] = Ink; else if (v > edge - 2.5) o.Px[y * 360 + x] = Old[7]; } }
        o.Rim(0, -1, Old[7]); for (int y = 0; y < 360; y++) for (int x = 0; x < 360; x++) if (cy - 180 + y < fy) c.Set((int)cx - 180 + x, (int)cy - 180 + y, o.Get(x, y));
        // what is left of his name
        foreach (var (ch, x, y, h, a) in new[] { ('M', 2.6, 0.0, 74.0, -7.0), ('A', 5.5, .0, 74, 5), ('I', 7.6, 0, 74, 13), ('N', 9.7, 0, 66, -24), ('S', 21.6, 0, 62, 76), ('T', 24.2, 0, 74, -11), ('R', 26.9, 0, 74, 6), ('M', 30.0, 0, 70, 21) }) Letter(c, ch, Px(x, .12), Y(y), h, a, Old, .74);
        // bent steel where the boards stood
        foreach (var (x, h, b) in new[] { (12.2, 5.4, 22.0), (20.0, 6.6, -30), (31.2, 7.0, -22), (.8, 6.4, 20) }) { double px = Px(x, .12); Pt a = new(px, fy), m = new(px + b * .2, fy - h * 20), e = new(px + b * 1.6, fy - h * 32); foreach (int g in new[] { 0, 9 }) { c.Limb(a + new Pt(g, 0), m + new Pt(g, 0), 1.8, 1.8, Slate[g == 0 ? 5 : 3]); c.Limb(m + new Pt(g, 0), e + new Pt(g * .6, g * .5), 1.8, 1.3, Slate[g == 0 ? 5 : 3]); } for (int k = 0; k < 8; k++) c.Line(a + (m - a) * (k / 8.0), a + (m - a) * ((k + 1) / 8.0) + new Pt(9, 0), Slate[4]); }
        Neon.Calm(c, 4.0, 1.4, .46, Calm); return c;
    }
    static PixelCanvas Near(Location L)
    {   // broken parapet, small gold in the dust
        var c = L.NewLayer(0); int fy = Y(0), w = c.Width; for (int x = 0; x < w; x++) { double h = 13 + 12 * (Fbm(x / 40.0, 1, 4, 3) - .5) * 2 + (Hash(x / 19, 1, 7) > .6 ? -9 : 3); for (int y = fy - (int)Math.Max(0, h); y < fy; y++) { bool top = y == fy - (int)h; c.Set(x, y, top ? Cold[5] : Pick(Slate, .40 + Vein(x, y, 6) - (fy - y < 4 ? .1 : 0), x, y, .4)); } }
        for (int k = 0; k < 26; k++) { double x = 12 + Hash(k, 1, 9) * (w - 24), r = 5 + Hash(k, 2, 9) * 9, a = Hash(k, 3, 9) * 180; var o = new PixelCanvas(40, 40); Record(o, 20, 20, r, Old, Bottle, .55, a, .9); double cut = (Hash(k, 4, 9) - .3) * r; Pt n = new Pt(0, 1).Rotate(a - 90); for (int y = 0; y < 40; y++) for (int i = 0; i < 40; i++) if ((i - 20) * n.X + (y - 20) * n.Y > cut) o.Erase(i, y); for (int y = 0; y < 40; y++) for (int i = 0; i < 40; i++) if (fy - 26 + y < fy) c.Set((int)x - 20 + i, fy - 26 + y, o.Get(i, y)); }
        Neon.Calm(c, 3.0, .8, .74, Calm); return c;
    }

    /// <summary>Thin pale lines that run with the wind. 24 frames.</summary>
    static PixelCanvas Wind() => PixelCanvas.Strip(Frames(24, 320, 200, (c, _, t) => { for (int k = 0; k < 7; k++) { double a = Frac(t + Hash(k, 1, 4)), y0 = 10 + Hash(k, 2, 4) * 180, len = 40 + Hash(k, 3, 4) * 50, x0 = 330 - a * 440, al = Math.Sin(a * Math.PI); for (int i = 0; i < len; i++) { double x = x0 + i; if (x < 0 || x > 319) continue; double u = i / len; c.Set((int)x, (int)(y0 + Math.Sin(x / 40 + k) * 5), Dawn[7].WithAlpha((byte)(96 * al * Math.Sin(u * Math.PI)))); } } }));
    /// <summary>Contracts that nobody holds any more. 32 frames.</summary>
    static PixelCanvas Contracts() => PixelCanvas.Strip(Frames(32, 256, 150, (c, _, t) => { for (int k = 0; k < 4; k++) { double a = Frac(t + k * .25 + Hash(k, 1, 2) * .1), x = 262 - a * 270, y = 30 + Hash(k, 2, 2) * 80 + Math.Sin(a * Tau * 1.5 + k) * 16, turn = Math.Sin(a * Tau * 3 + k); double al = Math.Min(1, Math.Sin(a * Math.PI) * 5); Pt u = new Pt(4.5, 0).Rotate(a * 300 + k * 40), v = new Pt(0, 6 * (.25 + .75 * Math.Abs(turn))).Rotate(a * 300 + k * 40), m = new(x, y); var q = (turn > 0 ? Cold[6] : Cold[5]).WithAlpha((byte)(225 * al)); c.Poly(new[] { m - u - v, m + u - v, m + u + v, m - u + v }, q); if (Math.Abs(turn) > .4) for (int j = -1; j < 2; j++) c.Line(m - u * .6 + v * (j * .5), m + u * .5 + v * (j * .5), Cold[3].WithAlpha((byte)(200 * al))); } }));
    /// <summary>Splinters of gold that hang in the air and turn. 24 frames.</summary>
    static PixelCanvas Shards() => PixelCanvas.Strip(Frames(24, 200, 170, (c, _, t) => { for (int k = 0; k < 8; k++) { double x = 16 + Hash(k, 1, 8) * 168, y = 20 + Hash(k, 2, 8) * 130 + Math.Sin((t + Hash(k, 3, 8)) * Tau) * 5, s = 3 + Hash(k, 4, 8) * 6, sq = Math.Cos((t + Hash(k, 5, 8)) * Tau); Pt m = new(x, y); double a0 = Hash(k, 6, 8) * 360; Pt P(double r, double a) { var p = new Pt(0, -r).Rotate(a); return m + new Pt(p.X * (.25 + .75 * Math.Abs(sq)), p.Y).Rotate(a0); } c.Poly(new[] { P(s, 0), P(s * .7, 130), P(s * .9, 215) }, Gilt[sq > .6 ? 7 : sq > 0 ? 5 : 3]); if (sq > .97) Pop.Glint(c, (int)x, (int)y, 5, White, Champagne); } }));

    static Rgba Slabs(int x, int d) { double k = 1 + d * .013, u = (x - X(Mid)) / k / 104; int id = (int)Math.Floor(u); double cr = Math.Abs(Fbm(x / 34.0, d / 9.0, 14, 3) - .5); if (cr < .008) return Slate[1]; if (Frac(u) * 104 < 1.2 || d == 16) return Slate[3]; return Pick(Cold, .36 + (Hash(id, d / 17, 4) - .5) * .10 - d * .003 + Vein(x, d * 3, 11), x, d, .4); }
    static Rgba Below(int x, int y) { double b = 39 + (Fbm(x / 22.0, 4, 6, 3) - .5) * 8; if (y < b) return Metal((y - 32) / 4.0 - 1, x, y, Old); if (y < b + 1) return Ink; double cr = Math.Abs(Fbm(x / 26.0, y / 30.0, 15, 3) - .5); int kx = Wrap(x + (y > 58 ? 40 : 0), 80); return cr < .012 || kx < 1 || y is 58 ? Slate[1] : Pick(Slate, .42 - (y - 39) * .005 + Vein(x, y, 17), x, y, .4); }
    static PixelCanvas Fore(Location L)
    {   // splinters of the parapet, close to the eye
        var c = L.NewLayer(-.25); int w = c.Width; var q = C("0F1430"); for (int x = 0; x < w; x++) { double h = 10 + (Fbm(x / 60.0, 1, 12, 3) - .5) * 44 + Math.Abs(Frac(x / 53.0) - .5) * 14; int y = Y(-2.0) - (int)Math.Clamp(h, -20, 20); c.Rect(x, y, 1, 416 - y, q); } c.Rim(0, -1, CloudMid[4]); return c;
    }
}

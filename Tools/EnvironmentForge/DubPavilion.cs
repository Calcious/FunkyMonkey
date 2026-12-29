using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Dub;
namespace EnvironmentForge;

/// <summary>Bassdrop Pavilion at blue hour, rows still empty, and dub_blackout: the same drawing with every lamp out, where only the light dots live. Behind the stage rolls a sea of sound.</summary>
public static class DubPavilion
{
    const double W = 28, Mid = 14, Horizon = 4.35, ArchW = 13.7, ArchH = 9.75;
    static double At(double x, double p) => x - (Mid - 10) * p;
    static double Px(double x, double p) => (At(x, p) + 1) * 32;

    public static Location Pavilion(string root) => Build(root, "dub_pavilion", "Bassdrop Pavilion", false);
    public static Location Blackout(string root) => Build(root, "dub_blackout", "Wub Display", true);

    static Location Build(string root, string id, string name, bool k)
    {
        var L = new Location(root, id, name, W); PixelCanvas G(PixelCanvas c, double keep = .4) { if (k) Out(c, keep); return c; }
        PixelCanvas sky = Heaven(L, k), far = Grounds(L, k), mid = Rows(L, k), near = Arch(L, k); var seen = Rust.Behind(Mid, (sky, .92), (far, .7), (WaveStill(k), .55), (mid, .4), (near, 0));
        L.Layer("sky", .92, -100, sky); L.Layer("far", .7, -80, far); L.Layer("mid", .4, -60, mid); L.Layer("near", 0, -40, near); L.Layer("ground", 0, -5, Floor(seen, k ? 1.3 : 1.0, .6, 5, k)); L.Layer("foreground", -.25, 50, Fore(L, k));
        Wide(L, "waves", At(Mid, .55), 1.55, -70, .55, 16, k ? 9 : 7, WaveW, WaveH, (c, t) => Waves(c, t, k));
        if (!k)
        {
            L.Save("balloons_far.png", Balloons(120, 150, 4, .8, (24, 60, 12, .1), (54, 34, 16, .55), (88, 62, 13, .8))); L.Prop("balloons_l", "balloons_far.png", At(7.6, .6), 4.6, -72, 16, 4, parallax: .6); L.Prop("balloons_r", "balloons_far.png", At(21.0, .6), 5.0, -72, 16, 5, parallax: .6, flip: true);
            L.Save("motes.png", Rust.Dust(224, 160, 20, 3, C("BFF5EA"))); L.Prop("motes_l", "motes.png", 8, 4.2, -15, 24, 4); L.Prop("motes_r", "motes.png", 20, 4.2, -15, 24, 5, flip: true);
        }
        // Lamps on the arch: they sweep at blue hour and hang dead in the dark
        foreach (var (x, y, n, col, lean) in new[] { (8.6, 9.35, "a", "8FE0DC", 7.0), (11.4, 9.75, "b", "B48CFF", 3.0) }) { var s = Lamp(190, 230, 18, 24, 13, lean, .19, k ? 0 : 92, C(col)); if (k) s = Rust_Cut(s, 24); L.Save($"lamp_{n}.png", G(s)); foreach (int f in new[] { 0, 1 }) L.Prop($"lamp_{n}{f}", $"lamp_{n}.png", f == 0 ? x : W - x, y, -13, k ? 1 : 24, k ? 0 : n == "a" ? 4 : 3, "top-center", flip: f == 1); }
        L.Save("array.png", Array(k)); L.Prop("array_l", "array.png", 5.6, 9.2, -30, 12, k ? 10 : 6, "top-center"); L.Prop("array_r", "array.png", W - 5.6, 9.2, -30, 12, k ? 10 : 6, "top-center", flip: true);
        L.Save("riser_front.png", G(RiserFront(), .42)); L.Prop("riser_front_l", "riser_front.png", 5, 0, -12); L.Prop("riser_front_r", "riser_front.png", 23, 0, -12, flip: true);
        L.Save("bowl.png", Bowl(k)); L.Prop("bowl", "bowl.png", 14, 0, -12, 12, k ? 8 : 5);
        L.Save("decks.png", Desk(k)); L.Prop("decks", "decks.png", 14, 4.9, -11, 16, 10);
        L.Save("edge_wall.png", EdgePost(k)); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        var (a, b, d) = Deck(1, k); L.Slices("riser", a, b, d); (a, b, d) = Deck(0, k); if (k) foreach (var s in new[] { a, b, d }) DimDeck(s); L.Slices("booth", a, b, d);
        L.Platform("floor", 0, 0, W, null); L.Platform("riser_left", 3, 2.5, 4, "riser"); L.Platform("riser_right", 21, 2.5, 4, "riser"); L.Platform("booth", 10, 4.9, 8, "booth");
        L.Doc.spawns = new() { ["player"] = new(5, 0), ["boss"] = new(20, 0), ["bossStage"] = new(14, 4.9), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(14, 6.6, k ? "#6B4BE0" : "#6FC4D0", 8, k ? .28 : .45); L.Light(5.6, 6.2, k ? "#2A8FA8" : "#5FBEC4", 5, .3); L.Light(22.4, 6.2, k ? "#2A8FA8" : "#5FBEC4", 5, .3); L.Light(14, 2.4, k ? "#3A2C90" : "#4F7FC0", 9, .22); L.MaxRise = 2.6; L.WriteJson(); return L;
    }

    static PixelCanvas Rust_Cut(PixelCanvas s, int n) => RustHaven.Cut(s, n, 0);
    /// <summary>Keeps the walkable lip and the light dots, sinks the rest.</summary>
    static void DimDeck(PixelCanvas c) { for (int y = 2; y < c.Height; y++) for (int x = 0; x < 32; x++) { var p = c.Get(x, y); if (p.A == 0 || p.G > 170 && p.B > 170) continue; Put(c, x, y, Rgba.Lerp(p, Abyss, .5)); } }

    static PixelCanvas Heaven(Location L, bool k)
    {
        var c = L.NewLayer(.92); int hz = Y(Horizon); double mx = Px(Mid, .92), my = Y(7.35); Dub.Sky(c, k ? Ramp("05040E 080718 0C0B24 100F30 151540 1C1C50") : Ramp("0B0A24 14143F 1B2560 1A4680 1D7096 36A09C 86D4B4 D4EEC4"), hz, 21, k ? 1.3 : .8, .26);
        if (!k) { Glow(c, mx, hz, 280, 70, C("C4F0D0"), .5, 1); Glow(c, mx, my, 150, 130, C("A8D8F0"), .5, 1); }
        else Glow(c, mx, my, 130, 120, C("5A3AC8"), .5, 1);
        // The moon: pearl at blue hour, blown out to a thin ring in the dark
        const double R = 60; c.Ellipse(new(mx, my), R, R, (u, v) =>
        {
            int x = (int)(mx + u * R), y = (int)(my + v * R); double d = Math.Sqrt(u * u + v * v); if (k) return d > .965 ? C("A88CF0") : d > .93 ? C("5A44B0") : Pick(Ramp("05040E 080718 0C0B24"), .3 + (d > .8 ? .3 : 0), x, y, .8);
            double sea = Fbm(x / 26.0, y / 22.0, 31, 3), crater = 0; for (int i = 0; i < 9; i++) { double a = Hash(i, 1, 5) * Tau, r = Math.Sqrt(Hash(i, 2, 5)) * .8, q = .06 + Hash(i, 3, 5) * .12, e = Math.Sqrt(Math.Pow(u - Math.Cos(a) * r, 2) + Math.Pow(v - Math.Sin(a) * r, 2)) / q; if (e < 1) crater = e > .8 ? .12 : -.07; }
            return Pick(Ramp("6F96C0 86AECC A3CBD6 BFE0DC DCF2E4"), .74 - (u * .22 + v * .18) - (sea > .53 ? .2 : 0) + crater, x, y, .7);
        });
        if (!k) for (int j = 0; j < 5; j++) { double y0 = my + 6 + j * 16; for (int x = 0; x < c.Width; x++) for (int y = (int)y0 - 6; y < y0 + 6; y++) { double n = Fbm(x / 46.0 + y * .02, j * 3.3 + y / 9.0, 41, 4), e = (n - .46) * 40 - Math.Abs(y - y0) * 1.1; if (e > 0 && e / 7 > PixelCanvas.Bayer(x, y)) c.Px[y * c.Width + x] = Rgba.Lerp(c.Get(x, y), Rgba.Lerp(C("243A78"), C("3E8CA0"), j / 4.0), .62); } }
        return c;
    }

    /// <summary>The other islands of the festival, small on the horizon.</summary>
    static PixelCanvas Grounds(Location L, bool k)
    {
        var c = L.NewLayer(.7); int w = c.Width, hz = Y(Horizon); var hill = k ? Ramp("06060F 090A1A 0D0E26 141638") : Ramp("111A44 183062 1F4C7C 3A8094"); c.Shade(0, hz, w, 415, (x, y) => Pick(hill, .3, x, y)); for (int x = 0; x < w; x++) { double h = 5 + 9 * Math.Max(0, Math.Sin(x / 62.0 + 2.1)) + 5 * Math.Max(0, Math.Sin(x / 27.0)); for (int y = hz - (int)h; y < hz + 1; y++) c.Set(x, y, y == hz - (int)h ? hill[3] : Pick(hill, .55, x, y)); }
        foreach (var (wx, r, m, hue) in new[] { (6.4, 30.0, Teal, .3), (8.4, 19.0, Violet, .05), (19.4, 22.0, Teal, .55), (21.6, 34.0, Violet, .1) }) { double cx = Px(wx, .7), by = hz + 1; var q = m.Select(z => k ? Rgba.Lerp(z, C("07071A"), .82) : Rgba.Lerp(z, C("1F4C7C"), .35)).ToArray(); for (int j = -3; j <= 3; j++) Petal(c, new(cx + j * r * .1, by), j * 24, r * (1.12 - Math.Abs(j) * .1), r * .36, q, .36 + (j + 3) * .025, j + 9, k ? C("16183A") : Irid(hue + j * .04, .58)); if (!k) c.Ellipse(new(cx, by - r * .14), r * .16, r * .22, C("FFE4A8")); for (int j = 0; j <= 14; j++) { double a = (j / 14.0 - .5) * Math.PI; Led(c, cx + Math.Sin(a) * r * 1.22, by - Math.Cos(a) * r * 1.22, Irid(hue + j * .03, .55), k ? .55 : .8, k); } }
        return c;
    }

    // ---------- the sea of sound ----------
    const int WaveW = 848, WaveH = 130, Ranks = 9;
    /// <summary>Nine ranks of wave forms, far to near. Every sine moves a whole number of its own lengths per loop, so it rolls without a jump.</summary>
    static void Waves(PixelCanvas c, double t, bool k)
    {
        for (int r = 0; r < Ranks; r++)
        {
            double z = r / (Ranks - 1.0), by = 22 + 92 * Math.Pow(z, 1.25), amp = 7 + 24 * z, lam = 34 + 74 * z; int prev = -1; for (int x = 0; x < WaveW; x++)
            {
                double env = .22 + .78 * Math.Pow(Noise(x / (60 + 50 * z), r * 3.7, 61), 1.4) * 1.5, a = x / lam * Tau; double s = .5 + .5 * (.62 * Math.Sin(a + (t + r * .23) * Tau) + .38 * Math.Sin(a * .53 - (t + r * .37) * Tau) * Math.Cos(a * 1.9 + t * Tau)); double h = amp * env * Math.Pow(Math.Clamp(s, 0, 1), 1.35), top = by - h; int ty = (int)top; double hue = x / 1500.0 + z * .32 - .05, crest = Math.Min(1, h / amp * 1.1);
                for (int y = ty; y < WaveH; y++)
                {
                    double d = y - top; if (k) { bool dot = d < 2 && x % 5 < 2; bool dot2 = d is >= 7 and < 8 && x % 5 == 0 && z > .35; c.Set(x, y, dot ? Irid(hue, (.3 + .3 * crest) * (1 - z * .45)) : dot2 ? Irid(hue, .13) : Pick(Ramp("05040E 080818 0B0C24"), .5 - d / 40, x, y)); continue; }
                    double body = .3 + .12 * (1 - z) + .22 * crest * Math.Max(0, 1 - d / (10 + 12 * z)) - d / (110 + 60 * z); c.Set(x, y, d < 1 ? Rgba.Lerp(Irid(hue, .5 + .22 * crest), Night, .12 + z * .3) : d < 2.2 ? Rgba.Lerp(Irid(hue, .38 + .12 * crest), Night, .15 + z * .3) : (int)d % 7 == 0 && d < 30 ? Rgba.Lerp(Shine(hue, body, x, y), Night, .28 + z * .24) : Rgba.Lerp(Shine(hue + .02, body, x, y), Night, .4 + z * .25));
                }
                prev = ty;
            }
        }
    }
    static PixelCanvas WaveStill(bool k) { var o = new PixelCanvas((int)((22 + 8 * .45) * 32), Location.H); var c = new PixelCanvas(WaveW, WaveH); Waves(c, 0, k); o.Blit(c, (o.Width - WaveW) / 2, Y(1.55) - WaveH); return o; }

    /// <summary>Empty rows: round chair backs, nobody there yet. A few light sticks lie ready.</summary>
    static PixelCanvas Rows(Location L, bool k)
    {
        var c = L.NewLayer(.4); int w = c.Width; foreach (var (y, s, seed) in new[] { (2.02, 10.0, 1), (1.5, 14.0, 2), (.82, 19.0, 3) })
        {
            int by = Y(y); double dim = k ? .85 : .42 + seed * .07; var m = Violet.Select(q => Rgba.Lerp(q, Night, dim)).ToArray(); var tl = Teal.Select(q => Rgba.Lerp(q, Night, dim)).ToArray(); c.Shade(0, by, w, 415, (x, yy) => yy - by < 1 ? tl[4] : yy - by < 2 ? tl[2] : Pick(m, .16 - (yy - by) / 300.0, x, yy, .6)); double gap = s * 2.15; for (int i = 0; i * gap < w + 20; i++)
            {
                double x = i * gap + seed * 7; if (i % 9 == 8) continue; c.Rect((int)x - 1, by - 3, 2, 4, m[2]); c.Ellipse(new(x, by - s * .8), s * .86, s * .9, (u, v) => { double d = Math.Sqrt(u * u + v * v); int px = (int)(x + u * s), py = (int)(by + v * s); return d > .86 ? (v < .1 ? tl[5] : tl[3]) : d > .74 ? m[1] : d is > .36 and < .42 ? m[1] : Pick(m, .4 - v * .1 - u * .06, px, py, .5); });
            }
        }
        for (int i = 0; i < c.Px.Length; i++) { var p = c.Px[i]; if (p.A > 0 && i / w > Y(1.0)) c.Px[i] = Rgba.Lerp(p, Night, .15); } return c;
    }

    // ---------- the shell ----------
    /// <summary>0 on the inner line of the arch, positive outside, in units.</summary>
    static double Out01(double wx, double wy) { double u = (wx - Mid) / ArchW, v = Math.Max(0, wy) / ArchH, r = Math.Sqrt(u * u + v * v); return (r - 1) * (ArchH * v * v + ArchW * u * u) / Math.Max(.001, r * r); }
    static PixelCanvas Arch(Location L, bool k)
    {
        var c = L.NewLayer(0); int w = c.Width, fy = Y(0); double D(int x, int y) => Out01((x + .5) / 32.0 - 1, Location.Top - (y + .5) / 32.0);
        // hanging petals along the inner edge, then the ribbed band, then scales out to the corners
        for (int i = -17; i <= 17; i++) { double a = i * 5.1, x = Mid + Math.Sin(a * Math.PI / 180) * (ArchW + .1), y = Math.Cos(a * Math.PI / 180) * (ArchH + .1); if (y < 2.9) continue; double inward = Math.Atan2(-(Mid - x) / 1.4, -(5 - y) * 1.0) ; Petal(c, new(X(x), Y(y)), 180 + a * .72, 34 + 5 * (i % 2 == 0 ? 1 : 0), 17, i % 2 == 0 ? Teal : Violet, .26 + .03 * (i & 1), i + 40, i % 2 == 0 ? Teal[5] : Violet[5]); }
        c.Shade(0, 0, w, fy, (x, y) => { double d = D(x, y); if (d < 0) return Rgba.Clear; if (d < .06) return Gold[6]; if (d < .14) return Gold[4]; if (d < .17) return Gold[1]; if (d < .62) return Pick(Shell, .4 - Math.Abs(d - .32) * .5 + (x < X(Mid) ? .03 : -.02), x, y, .5); if (d < .68) return Gold[3]; if (d < .74) return Abyss; return Scales(x, y, 30, Teal, .3 - Math.Min(.14, d * .03), 13, .2); });
        // Kerb of the stage: low, dark and round-cornered
        int ky = Y(.7); c.Shade(0, ky, w, fy, (x, y) => D(x, y) > .17 && y < fy - 1 ? Rgba.Clear : y == ky ? Gold[4] : y == ky + 1 ? Gold[2] : Math.Sqrt(Math.Pow((Neon.Wrap(x, 48) - 23.5) / 24, 2) + Math.Pow((y - fy) / 20.0, 2)) is > .82 and < .9 ? Teal[3] : Pick(Shell, .2 - (y - ky) / 200.0, x, y, .5));
        Neon.Calm(c, 3.4, 1.2, .72, Night); if (k) Out(c, .36);
        // light dots of the arch: only above the fighters
        for (double a = -66; a <= 66; a += 1.35) { double r = a * Math.PI / 180, x = Mid + Math.Sin(r) * (ArchW + .4), y = Math.Cos(r) * (ArchH + .4); if (y < 4.2) continue; Led(c, X(x) - 1, Y(y) - 1, Irid(a / 90 + .3, .56), k ? .95 : .8, k); }
        return c;
    }

    /// <summary>Speakers hanging in a curve, each one turned a little further down.</summary>
    static PixelCanvas Array(bool k) => PixelCanvas.Strip(Frames(12, 100, 150, (c, i, t) =>
    {
        double push = (k ? 1.6 : .7) * Math.Max(0, Math.Sin(t * Tau)); c.Rect(38, 0, 2, 16, Shell[3]); c.Rect(60, 0, 2, 16, Shell[3]); Pt p = new(50, 14); for (int n = 0; n < 5; n++)
        {
            double a = -(n * n) * 2.1; var box = new PixelCanvas(64, 36); Cab(box, 4, 5, 56, 25, 2, push, k ? .42 : .88, n % 2 == 0 ? Aqua : Ultra, k ? .2 : .55); Pt mid = p + new Pt(0, 13).Rotate(a); for (int y = (int)mid.Y - 36; y < mid.Y + 36; y++) for (int x = (int)mid.X - 40; x < mid.X + 40; x++) { Pt q = (new Pt(x + .5, y + .5) - mid).Rotate(-a) + new Pt(32, 17.5); var z = box.Get((int)Math.Floor(q.X), (int)Math.Floor(q.Y)); if (z.A > 0) c.Set(x, y, z); }
            if (k) foreach (int s in new[] { -14, 14 }) { Pt q = mid + new Pt(s, 0).Rotate(a); double g = .4 + .6 * Math.Pow(.5 + .5 * Math.Cos((t - n * .14) * Tau), 2); for (int j = 0; j < 10; j++) { double b = j * Tau / 10; Led(c, q.X + Math.Cos(b) * 9.5 - 1, q.Y + Math.Sin(b) * 9.5 - 1, Irid(n * .09 + (s > 0 ? .06 : 0), .55), g, false); } }
            p += new Pt(0, 25.4).Rotate(a);
        }
    }));

    /// <summary>What the risers stand on: a drum of bass speakers.</summary>
    static PixelCanvas RiserFront() { var c = new PixelCanvas(128, 80); Cab(c, 2, 12, 62, 68, 1, 0, .74, Teal[5], .3); Cab(c, 64, 12, 62, 68, 1, 0, .74, Violet[4], .3); return c; }

    /// <summary>The booth is a flower: petals of lacquer on a stem that rises out of the stage.</summary>
    static PixelCanvas Bowl(bool k) => PixelCanvas.Strip(Frames(12, 256, 150, (c, _, t) =>
    {
        var m = Teal.Select(q => Rgba.Lerp(q, Night, .3)).ToArray(); var v = Violet.Select(q => Rgba.Lerp(q, Night, .3)).ToArray(); var s = new PixelCanvas(256, 150);
        s.Shade(0, 0, 255, 149, (x, y) => { double u = Math.Abs(x + .5 - 128), hw = 10 + 34 * Math.Pow(Math.Max(0, (y - 112) / 38.0), 2.2) + 26 * Math.Pow(Math.Max(0, (54 - y) / 54.0), 2); if (u > hw) return Rgba.Clear; double e = (x + .5 - 128) / hw; return Math.Abs(u - hw) < 1.3 ? Shell[4] : Pick(Shell, .2 - e * .08 + (Math.Abs(e + .4) < .12 ? .12 : 0) - (Neon.Wrap(y, 24) == 0 ? .08 : 0), x, y, .5); });
        foreach (int j in new[] { -4, 4, -3, 3, -2, 2, -1, 1, 0 }) Petal(s, new(128 + j * 9, 66), j * 17.5, 72 + Math.Abs(j) * 5.5, 21, j % 2 == 0 ? m : v, .3 - Math.Abs(j) * .02, j + 60, j % 2 == 0 ? m[5] : v[5]);
        c.Blit(s, 0, 12); for (int y = 0; y < 12; y++) for (int x = 0; x < 256; x++) c.Erase(x, y); if (k) Out(c, .34);
        foreach (int j in new[] { -3, -2, -1, 0, 1, 2, 3 }) { Pt p = new Pt(128 + j * 9, 78) + new Pt(0, -36 - Math.Abs(j) * 5).Rotate(j * 17.5); double g = .45 + .55 * Math.Pow(.5 + .5 * Math.Cos((t - Math.Abs(j) * .13) * Tau), 2); Eye(c, p.X, p.Y, 7.5, j * 17.5, k ? g * .9 : .3 + g * .4); }
    }));

    static PixelCanvas Desk(bool k) { var c = DubLounge.Decks(); if (!k) return c; int fw = c.Width / 16; var bright = (Rgba[])c.Px.Clone(); Out(c, .4); for (int i = 0; i < c.Px.Length; i++) { int x = i % c.Width % fw, y = i / c.Width; var p = bright[i]; if (p.A > 0 && x is > 62 and < 94 && y is > 5 and < 11 && p.R + p.G + p.B > 300) c.Px[i] = p; double d = Math.Sqrt(Math.Pow(x + .5 - 78, 2) + Math.Pow(y + .5 - 34, 2)); if (d is > 11.6 and < 14) c.Px[i] = p; } return c; }

    static PixelCanvas Fore(Location L, bool k)
    {
        var c = L.NewLayer(-.25); int w = c.Width; var f = new PixelCanvas(w, Location.H); var d = C("04040B"); for (int x = 0; x < w; x++) { double a = (x - w / 2.0) / (w / 2.0); f.Rect(x, 0, 1, (int)(8 + 34 * a * a + 7 * Math.Abs(Math.Sin(x * Math.PI / 62))), d); f.Rect(x, 409, 1, 7, d); }
        foreach (var (x, r) in new[] { (70, 26), (110, 18), (560, 20), (980, 24), (1018, 30) }) { f.Ellipse(new(x, 410), r, r, d); }
        f.Rim(0, -1, k ? C("141A34") : C("1A3440")); c.Blit(f, 0, 0); return c;
    }
}

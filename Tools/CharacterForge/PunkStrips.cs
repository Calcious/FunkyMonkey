using ForgeCore;
using static CharacterForge.PunkLook;
namespace CharacterForge;

/// <summary>What Punk Rat throws, hides in and blows up. Torn edges, scrap, sludge. Danger always has an ash or straw edge; a warning is thin, flat and quiet.</summary>
public static class PunkStrips
{
    static readonly Rgba Flame = Rgba.Hex("FFA83C"), FlameLo = Rgba.Hex("D8662C"), Smoke = Rgba.Hex("4A4A56"), SmokeHi = Rgba.Hex("6E6E7C");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }
    static double Smooth(double x, int seed) { int i = (int)Math.Floor(x); double u = x - i; u = u * u * (3 - 2 * u); return (Noise(i, seed) * (1 - u) + Noise(i + 1, seed) * u) / 255; }

    static double Cloud(double x, double y, int seed) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); double At(int a, int b) => Noise(a + b * 57 + 4000, seed) / 255.0; return (At(i, j) * (1 - u) + At(i + 1, j) * u) * (1 - v) + (At(i, j + 1) * (1 - u) + At(i + 1, j + 1) * u) * v; }

    public static void Save(string art, string prev)
    {
        string dir = Path.Combine(art, "Characters", "punk", "fx"); Directory.CreateDirectory(dir);
        var all = new (string id, int w, int h, int n, int fps, Func<int, PixelCanvas> draw)[]
        {
            ("punk_lid", 48, 48, 4, 18, Saw), ("punk_cracker", 32, 32, 8, 14, Fizz), ("punk_blast", 96, 96, 8, 14, Blast), ("punk_scrap", 32, 32, 4, 14, Junk), ("punk_bin_rat", 64, 80, 8, 14, BinRat), ("punk_bin_bomb", 64, 192, 8, 14, BinBomb),
            ("punk_geyser", 64, 192, 8, 14, Geyser), ("punk_bottle", 24, 32, 4, 14, Bottle), ("punk_grenade", 64, 64, 4, 16, Grenade), ("punk_crash", 448, 192, 8, 14, Crash), ("punk_billboard", 480, 224, 8, 14, Billboard)
        };
        Parallel.ForEach(all, a =>
        {
            var f = Enumerable.Range(0, a.n).AsParallel().AsOrdered().Select(a.draw).ToList(); PixelCanvas.Strip(f).SavePng(Path.Combine(dir, a.id + ".png")); File.WriteAllText(Path.Combine(dir, a.id + ".anims.json"), Props.Json(a.id, a.w, a.h, a.h / 2, a.fps, a.n));
            int up = a.w > 400 ? 2 : a.w > 60 ? 3 : 6, cols = a.w > 400 ? 2 : a.h > 150 ? 8 : 4, rows = (a.n + cols - 1) / cols; var o = new PixelCanvas((a.w + 4) * cols, (a.h + 4) * rows);
            for (int i = 0; i < rows * cols; i++) { var t = new PixelCanvas(a.w + 4, a.h + 4); t.Fill(Rgba.Hex((i + i / cols) % 2 == 0 ? "17161E" : "2A2634")); if (i < f.Count) t.Blit(f[i], 2, 2); o.Blit(t, i % cols * (a.w + 4), i / cols * (a.h + 4)); } o.Upscale(up).SavePng(Path.Combine(prev, $"{a.id}_look.png"));
        });
    }

    // ---- small tools ---------------------------------------------------------------------------------------------------
    static void Put(PixelCanvas c, Stamp s, Pt at, double deg) { var (q, pv) = s.Turned(deg); c.Blit(q, (int)Math.Round(at.X - pv.X), (int)Math.Round(at.Y - pv.Y)); }
    static void Sparks(PixelCanvas c, Pt m, int n, double r, int seed, double dir = 270, double fan = 360) { for (int i = 0; i < n; i++) { double a = dir - fan / 2 + fan * (i + Noise(i, seed) / 255.0) / n, l = r * (.3 + Noise(i, seed + 3) / 364.0); Pt p = m + Geo.Dir(a, l); c.Line(p, p + Geo.Dir(a, 1 + i % 3), i % 3 == 0 ? White : i % 3 == 1 ? Straw : Flame); } }
    static void Puff(PixelCanvas c, Pt p, double r, byte alpha = 255) { if (r < .8) return; c.Ellipse(p, r, r, Smoke.WithAlpha(alpha)); c.Ellipse(p - new Pt(r * .25, r * .3), r * .6, r * .55, SmokeHi.WithAlpha(alpha)); }
    /// <summary>A piece of scrap: plate, bolt, plank or can.</summary>
    static void Bit(PixelCanvas c, Pt p, double s, double deg, int kind)
    {
        Pt Q(double x, double y) => p + (new Pt(x, y) * s).Rotate(deg); Rgba a = (kind % 4) switch { 0 => Ash, 1 => Rust, 2 => FurC, _ => Rgba.Hex("8A5A34") }, b = (kind % 4) switch { 0 => FurC, 1 => RustLo, 2 => Iron, _ => Rgba.Hex("4E3020") };
        var v = (kind % 4) switch { 0 => new[] { Q(-1, -.7), Q(.4, -.9), Q(1, .1), Q(.2, .8), Q(-.8, .5) }, 1 => new[] { Q(-1.2, -.35), Q(1.2, -.5), Q(1.1, .4), Q(-1, .5) }, 2 => new[] { Q(-.8, -.8), Q(.8, -.8), Q(.8, .8), Q(-.8, .8) }, _ => new[] { Q(-1.8, -.35), Q(1.5, -.4), Q(1.9, .1), Q(-1.6, .4) } };
        c.Poly(v.Select(q => p + (q - p) * (1 + 1.4 / Math.Max(1, s))).ToArray(), Ink); c.Poly(v, b); c.Poly(v.Select(q => q - new Pt(.6, .8)).ToArray(), (x, y) => c.Get(x, y) == b ? a : Rgba.Clear); c.Set((int)Q(-.5, -.4).X, (int)Q(-.5, -.4).Y, White);
    }
    /// <summary>Half a ragged ball standing on the floor: straw edge, a white heart that burns out from below.</summary>
    static void Boom(PixelCanvas c, double cx, double floor, double rx, double ry, int k, int seed, Rgba inner, Rgba mid, Rgba outer, bool full = false)
    {
        double grow = new[] { .84, 1, 1, .98 }[k], hole = new[] { 0, 0, .44, .74 }[k]; int teeth = Math.Max(11, (int)(Math.Sqrt(rx * ry) / 7) | 1);
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++)
        {
            double dx = (x + .5 - cx) / rx, dy = (y + .5 - floor) / ry; if (!full && y + .5 > floor) continue; double r = Math.Sqrt(dx * dx + dy * dy); if (r > 1) continue; double a = Math.Atan2(dy, dx) / Math.PI * (full ? .5 : 1) + (full ? .5 : 1), f = a * teeth, fr = f - Math.Floor(f); int s = (int)Math.Floor(f) % teeth;
            double spike = Math.Pow(1 - Math.Abs(fr * 2 - 1), 1.5), edge = grow * (.66 + spike * (.12 + Noise(s, seed) / 255.0 * .22)) * (.96 + .04 * Smooth(a * 60, seed + 2)); double q = r / edge; if (q > 1) continue; double torn = Smooth(a * teeth * 1.7 + 9, seed + 5) * .3; if (q < hole + torn * (k > 1 ? 1 : 0)) continue; if (k == 3 && Cloud(x / 7.0, y / 7.0, seed) < .42) continue;
            double e = (1 - q) * Math.Min(rx, ry), line = Math.Min(3, 1.4 + Math.Min(rx, ry) / 60); Rgba col = e < line ? (k < 3 ? Straw : Ash) : q > .82 ? outer : q > .62 ? (s % 3 == 0 ? inner : mid) : k < 2 && q < .36 ? White : k < 2 && q < .5 ? Straw : s % 2 == 0 ? mid : inner; if (k >= 2 && q < hole + torn + .08) col = Straw; if (k == 3) col = Rgba.Lerp(col, Smoke, .35); c.Set(x, y, col);
        }
    }
    static void Ring(PixelCanvas c, double cx, double cy, double rx, double ry, int k, Rgba a, Rgba b, byte alpha, double dash)
    { int n = (int)(Math.PI * (rx + ry) * 1.2); double run = 0; Pt old = new(cx + rx, cy); for (int i = 0; i <= n; i++) { double t = i * Math.PI * 2 / n; Pt p = new(cx + Math.Cos(t) * rx, cy + Math.Sin(t) * ry); run += (p - old).Length; old = p; if ((run / dash + k * .25) % 1 < .55) { int x = (int)p.X, y = (int)p.Y; if (y >= 0 && y < c.Height && x >= 0 && x < c.Width) { c.Px[y * c.Width + x] = a.WithAlpha(alpha); if (y + 1 < c.Height && c.Get(x, y + 1).A == 0) c.Px[(y + 1) * c.Width + x] = b.WithAlpha((byte)(alpha * .7)); } } } }

    // ---- the lid on the loose --------------------------------------------------------------------------------------------
    static PixelCanvas Saw(int k)
    {
        var c = new PixelCanvas(48, 48); var l = Lid(14.5, 1, 0, k * 90 + (k % 2) * 22.5, true, true); c.Blit(l, 24 - l.Width / 2, 24 - l.Height / 2);
        for (int j = 0; j < 3; j++) for (double a = 0; a < 46; a += 2) { Pt p = new Pt(24, 24) + Geo.Dir(k * 90 + j * 120 + a, 21.4); if (c.Get((int)p.X, (int)p.Y).A == 0) c.Set((int)p.X, (int)p.Y, a < 16 ? RiotLo : a < 32 ? Riot : White); }
        for (int i = 0; i < 6; i++) { int x = 3 + Noise(i, k) % 20, y = 45 - Noise(i, k + 7) % 7; if (c.Get(x, y).A == 0) c.Rect(x, y, 2, 1, i % 2 == 0 ? Straw : Flame); } return c;
    }
    static PixelCanvas Grenade(int k)
    {
        var c = new PixelCanvas(64, 64); var l = Lid(21, .42, 90, k * 90 + k % 2 * 22.5, true, true); c.Blit(l, 32 - l.Width / 2, 40 - l.Height / 2 + (k % 2)); int bob = k % 2;
        for (int j = -2; j <= 2; j++) Put(c, Cracker, new(32 + j * 5, 34 + bob + (j % 2 == 0 ? 0 : 2)), j * 9); c.Rect(21, 34 + bob, 23, 1, Ash); c.Rect(21, 35 + bob, 23, 1, Slate); foreach (int x in new[] { 26, 32, 38 }) c.Set(x, 34 + bob, White);
        Pt f = new(32 + (k is 1 ? 2 : k is 3 ? -2 : 0), 17 + bob); c.Line(new(32, 25 + bob), f, Ink); c.Line(new(33, 25 + bob), f + new Pt(1, 0), Straw); c.Ellipse(f, 3, 3, Straw); c.Ellipse(f, 1.8, 1.8, White); Sparks(c, f, 11, 13, k * 5 + 1); Puff(c, f + new Pt(-7 - k, -6), 2.4, 170);
        for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 8; j++) { int x = 32 + s * (19 + j), y = 52 - j / 2 + bob; if (c.Get(x, y).A == 0) c.Set(x, y, j < 4 ? Riot : RiotHi); } return c;
    }

    // ---- crackers ----------------------------------------------------------------------------------------------------------
    static PixelCanvas Fizz(int f)
    {
        int k = f % 4; var c = new PixelCanvas(32, 32); double t = new[] { -4, 2, 5, -1 }[k]; Pt m = new(14.5, 23 - (k == 1 ? 1 : 0)); Pt Q(double x, double y) => m + new Pt(x, y).Rotate(-18 + t); Rgba g = Rgba.Hex("18C870"), lo = Rgba.Hex("0A7A48"), hi = Rgba.Hex("9CFFCC");
        c.Poly(new[] { Q(-11, -5.6), Q(11, -5.6), Q(11, 5.6), Q(-11, 5.6) }, Ink); c.Poly(new[] { Q(-10, -4.6), Q(10, -4.6), Q(10, 4.6), Q(-10, 4.6) }, lo); c.Poly(new[] { Q(-10, -4.6), Q(10, -4.6), Q(10, 2), Q(-10, 2) }, g); c.Poly(new[] { Q(-10, -3.4), Q(10, -3.4), Q(10, -1.8), Q(-10, -1.8) }, hi);
        foreach (double x in new[] { -9.0, 0, 9 }) c.Poly(new[] { Q(x - 1.3, -4.8), Q(x + 1.3, -4.8), Q(x + 1.3, 4.8), Q(x - 1.3, 4.8) }, Straw); Pt e = Q(16, -5 + Sin(k / 4.0) * 1.5); c.Line(Q(10, 0), Q(13, -2), Straw); c.Line(Q(13, -2), e, Straw); c.Ellipse(e, 2.6, 2.6, Straw); c.Ellipse(e, 1.5, 1.5, White); Sparks(c, e, 9, 9, k * 7 + 2); Puff(c, e + new Pt(-3 + k, -10 + k % 2), 2, 150); return Border(c);
    }
    static PixelCanvas Border(PixelCanvas c) { for (int x = 0; x < c.Width; x++) { c.Erase(x, 0); } for (int y = 0; y < c.Height; y++) { c.Erase(0, y); c.Erase(c.Width - 1, y); } return c; }
    static PixelCanvas Blast(int f)
    {
        var c = new PixelCanvas(96, 96); int k = f % 4;
        if (f < 4) { double r = new[] { 44, 36, 28, 20 }[k]; Ring(c, 48, 86, r, r * .17, k, Straw, FurC, 150, 9); return c; }
        Boom(c, 48, 54, 46, 46, k, 11 + k / 2, Riot, Toxic, k < 2 ? RiotLo : Riot, true); for (int i = 0; i < 10; i++) { double a = i * 36 + 14, d = 20 + k * 7 + Noise(i, 4) / 25.0; Pt p = new Pt(48, 54) + Geo.Dir(a, d); if (p.X is > 4 and < 92 && p.Y is > 4 and < 92) Bit(c, p, 2.4 - k * .3, i * 50 + k * 70, i); } if (k > 1) for (int i = 0; i < 6; i++) Puff(c, new Pt(48, 50) + Geo.Dir(i * 60 + 20, 16 + k * 3), 6 - k, 200); return c;
    }
    static PixelCanvas Junk(int k)
    {
        var c = new PixelCanvas(32, 32); double d = k * 90 + 12; Pt m = new(16, 16); Pt Q(double x, double y) => m + new Pt(x, y).Rotate(d);
        c.Poly(new[] { Q(-12, -8), Q(3, -12), Q(12, -5), Q(7, 1), Q(12, 8), Q(-1, 12), Q(-5, 5), Q(-13, 5) }, Rust); c.Poly(new[] { Q(-10, -6), Q(2, -10), Q(9, -5), Q(4, 1), Q(8, 7), Q(0, 9), Q(-3, 3), Q(-10, 3) }, (x, y) => (x + y) % 7 == 0 ? RustLo : y < 16 ? FurC : Slate); // bent tin
        c.Poly(Enumerable.Range(0, 6).Select(i => Q(0, 0) + Geo.Dir(d + i * 60, 6)).ToArray(), Ink); c.Poly(Enumerable.Range(0, 6).Select(i => Q(0, 0) + Geo.Dir(d + i * 60, 5)).ToArray(), Ash); c.Ellipse(Q(0, 0), 2.2, 2.2, Ink); // a nut on it
        c.Rim(-1, 0, White); c.Rim(0, -1, Ash); c.Rim(1, 0, Straw); c.Outline(Ink); return c;
    }
    static PixelCanvas Bottle(int k)
    {
        // drawn upright, then turned by quarters around its middle
        var u = new PixelCanvas(24, 32); Rgba g = Rgba.Hex("1FA868"), lo = Rgba.Hex("0E5A3C"), hi = Rgba.Hex("7CF0B4"); u.Poly(new Pt[] { new(9, 2), new(15, 2), new(15, 9), new(18, 14), new(18, 29), new(6, 29), new(6, 14), new(9, 9) }, g); u.Poly(new Pt[] { new(14, 3), new(15, 3), new(15, 9), new(18, 14), new(18, 29), new(15, 29), new(15, 14) }, lo); u.Rect(8, 1, 8, 2, Ash); u.Rect(7, 17, 10, 7, Straw); u.Line(new(8, 22), new(11, 18), Riot); u.Line(new(11, 18), new(14, 22), Riot); u.Rect(8, 12, 1, 4, White); u.Rect(9, 25, 1, 3, hi); u.Rect(10, 5, 1, 5, hi); u.Rim(-1, 0, Ash); u.Rim(1, 0, hi); u.Rim(0, 1, Ash);
        var o = new PixelCanvas(24, 32); double deg = k * 90 + 20; double fit = k % 2 == 1 ? .72 : .86; for (int y = 0; y < 32; y++) for (int x = 0; x < 24; x++) { Pt q = (new Pt(x + .5 - 12, y + .5 - 16)).Rotate(-deg) * (1 / fit); o.Set(x, y, u.Get((int)Math.Floor(q.X + 12), (int)Math.Floor(q.Y + 16))); } o.Outline(Ink); return o;
    }

    // ---- bins ------------------------------------------------------------------------------------------------------------------
    static PixelCanvas BinRat(int f)
    {
        var c = new PixelCanvas(64, 80); int k = f % 4;
        if (f < 4)
        {
            int dx = new[] { 0, 1, 0, -1 }[k]; double lift = new[] { 6, 8, 6, 7 }[k], tilt = new[] { -5, -8, -4, 3 }[k]; PunkBin.Body(c, dx, 0);
            // eyes in the dark under the lid
            c.Rect(10 + dx, 18, 44, 6, Ink); foreach (int x in new[] { 22, 33 }) { c.Rect(x + dx, 19, 7, 4, Bone); c.Rect(x + dx + (k < 2 ? 3 : 1), 19, 3, 4, Pink); c.Rect(x + dx + (k < 2 ? 4 : 2), 20, 1, 2, Ink); c.Line(new(x + dx - 1, 18), new(x + dx + 7, x < 30 ? 19 : 17), Ink); }
            PunkBin.Lid(c, 32 + dx, PunkBin.LidY - lift + 1, tilt);
            // and the tail nobody can hold still
            var t = new List<Pt> { new(46 + dx, 23) }; for (int i = 1; i <= 15; i++) { double a = (i < 3 ? 20 : 88) + Sin(k / 4.0 - i * .07) * (6 + i * 3.4) - (i > 9 ? (i - 9) * 15 : 0); t.Add(t[^1] + Geo.Dir(a, 3)); }
            var g = new Fig(64, 80); g.Add(Mat.Skin, Skin.Line, p => { p.Ribbon(t.Select(q => new Pt(Math.Min(61, q.X), q.Y)).ToList(), 3.6, 3.3, 2.7, 2, 1.1).Form(Skin, 1, 1, 1); for (int i = 1; i < t.Count - 1; i++) { Pt u = t[i + 1] - t[i - 1]; u *= 1 / Math.Max(.1, u.Length); Pt n = new(-u.Y, u.X); p.Stroke(Skin.Dark, t[i] - n * 4, t[i] + n * 4); } }); g.Finish(Ink); c.Blit(g.C, 0, 0); return c;
        }
        var (lx, ly, ld) = new[] { (38.0, 9.0, -24.0), (51, 34, 64), (52, 42, 80), (52, 42, 76) }[k]; if (k > 0) PunkBin.Lid(c, lx, ly, ld); PunkBin.Body(c, k == 0 ? 1 : 0, 0); if (k == 0) for (int i = 0; i < 9; i++) c.Line(new(14 + i * 4.5, 20), new Pt(14 + i * 4.5, 20) + Geo.Dir(215 + i * 14, 17), i % 3 == 0 ? White : i % 3 == 1 ? RiotHi : Riot);
        if (k == 0) PunkBin.Lid(c, lx, ly, ld); PunkBin.Front(c, k == 0 ? 1 : 0, 0); if (k < 3) for (int i = 0; i < 5; i++) Bit(c, new(10 + i * 9, 13 - k * 2 - Noise(i, k) % 6 + k * k * 2), 2, i * 60 + k * 50, i); return c;
    }
    static PixelCanvas BinBomb(int f)
    {
        var c = new PixelCanvas(64, 192); int k = f % 4;
        if (f < 4)
        {
            int dx = new[] { 1, -1, 1, 0 }[k]; PunkBin.Body(c, dx, 112); PunkBin.Lid(c, 32 + dx, 112 + PunkBin.LidY - 1 - k % 2 * 2, k % 2 == 0 ? 5 : -5);
            Pt a = new(47 + dx, 133), b = new(54, 122), e = new(51 + k % 2, 113 + k * 2); for (int i = 0; i < 2; i++) { c.Line(a + new Pt(i, 0), b + new Pt(i, 0), i == 0 ? Ink : Straw); c.Line(b + new Pt(i, 0), e + new Pt(i, 0), i == 0 ? Ink : Straw); } c.Ellipse(e, 4, 4, Flame); c.Ellipse(e, 3, 3, Straw); c.Ellipse(e, 1.7, 1.7, White); Sparks(c, e, 13, 12, k * 5 + 3);
            for (int i = 0; i < 6; i++) { double u = (i + k / 4.0) / 6; Puff(c, new(49 + Sin(u * 1.2 + .2) * 7 - u * 9, 106 - u * 62), 2.4 + u * 4.2, (byte)(230 - u * 150)); } return Border(c);
        }
        PunkBin.Body(c, 0, 112);
        // a pillar of burning rubbish
        double top = new[] { 34, 6, 10, 46 }[k], wide = new[] { 19, 25, 23, 14 }[k];
        for (int y = (int)top; y < 140; y++) for (int x = 1; x < 63; x++)
        {
            double u = (140 - y) / (140 - top), w = wide * (.72 + .5 * Math.Sin(Math.Min(1, u * 1.25) * Math.PI * .62)) * Math.Pow(Math.Max(0, 1 - Math.Pow(u, 5)), .6) + (Smooth(y * .16 + k * 2.3, 3) - .5) * 9, m = 32 + Sin(u * .8 + k * .25) * 2.6, d = Math.Abs(x + .5 - m) / Math.Max(1, w); if (d > 1) continue; if (k == 3 && Cloud(x / 6.0, y / 13.0, 31) < .5) continue; if (k == 2 && Cloud(x / 6.0, y / 14.0, 31) < .33) continue;
            double e = (1 - d) * w; c.Set(x, y, e < 1.8 ? Straw : e < 4.5 ? FlameLo : d > .55 ? (Noise(x / 3, y / 8 + k) > 190 ? Toxic : Flame) : k < 2 && d < .34 ? White : k < 3 ? Straw : FlameLo);
        }
        PunkBin.Front(c, 0, 112); for (int i = 0; i < 13; i++) { double u = (Noise(i, 8) / 255.0 * .9 + k * .1) % 1; Pt p = new(8 + Noise(i, 9) * 48 / 255.0, 126 - u * (112 - (k == 3 ? 20 : 0))); Bit(c, p, 2.4 + i % 3, i * 47 + k * 80, i); } PunkBin.Lid(c, 34 - k * 3, new[] { 60, 22, 18, 30 }[k], 30 + k * 95); if (k > 1) for (int i = 0; i < 7; i++) Puff(c, new(12 + i * 7, 30 + Noise(i, k) / 3), 5 + k, 190); return Border(c);
    }

    // ---- sludge ---------------------------------------------------------------------------------------------------------------------
    static PixelCanvas Geyser(int f)
    {
        var c = new PixelCanvas(64, 192); int k = f % 4; Rgba deep = Rgba.Hex("0A5A3A"), body = Rgba.Hex("0FBF66");
        void Grate(bool hot) { for (int y = 183; y < 191; y++) for (int x = 3; x < 61; x++) { bool rim = y is 183 or 190 || x is 3 or 60, bar = (x - 3) % 7 < 3; c.Set(x, y, rim ? (y == 183 ? Ash : Slate) : bar ? (y < 186 ? FurC : Iron) : hot ? (y < 187 ? Toxic : ToxicLo) : deep); } }
        if (f < 4)
        {
            Grate(true); for (int x = 5; x < 59; x++) { int h = (int)(5 + k * 1.5 + 5 * Smooth(x * .3 + k * 1.7, 5)); for (int j = 0; j < h; j++) if ((x + j) % 2 == 0) c.Set(x, 182 - j, Toxic.WithAlpha((byte)Math.Max(20, 130 - j * 11))); }
            for (int i = 0; i < 7; i++) { int t = (i * 3 + k) % 4; double r = 1.4 + t * .9, x = 9 + i * 7.6, y = 181 - t * 3.4 - i % 3 * 2; c.Ellipse(new(x, y), r + .8, r + .8, ToxicLo); c.Ellipse(new(x, y), r, r, t == 3 ? Straw : Toxic); if (t > 1) c.Set((int)x - 1, (int)y - 1, White); } return c;
        }
        double top = new[] { 52, 8, 5, 40 }[k], wide = new[] { 17, 23, 24, 15 }[k];
        for (int y = (int)top; y < 186; y++) for (int x = 1; x < 63; x++)
        {
            double u = (186 - y) / (186 - top), w = wide * (.66 + .34 * u) + 5 * u * u + (Smooth(y * .13 + k * 3.1, 7) - .5) * 7 + (u < .12 ? (1 - u * 8) * 9 : 0), m = 32 + Sin(u * .7 - k * .25) * 2.2, d = Math.Abs(x + .5 - m) / Math.Max(1, w); if (d > 1) continue; double tongue = (x + 1.5 - m) / 9.5 + k * .37, tf = tongue - Math.Floor(tongue), rag = top + 6 + Math.Abs(tf * 2 - 1) * 30 + Noise((int)Math.Floor(tongue), k + 40) / 11.0; double e = Math.Min((1 - d) * w, (y - rag) * .55); if (e < 0) continue;
            if (k == 3 && Cloud(x / 6.0, y / 15.0, 17) < .47) continue; bool vein = Smooth(x * .5 + Sin(y / 60.0) * 2, 12) > .62 && (y + k * 13 + x * 3) % 34 < 24; c.Set(x, y, e < 1.6 ? White : e < 3.2 ? Straw : e < 6 ? Toxic : vein ? Rgba.Hex("9CFFCC") : d < .3 && k < 3 ? Toxic : (x * 2 + y + k * 13) % 23 < 5 ? deep : body);
        }
        for (int i = 0; i < 15; i++) { int s = i % 2 == 0 ? 1 : -1; double t = ((i * .27 + k * .22) % 1), x = 32 + s * (17 + t * 13), y = top + 12 + Noise(i, 2) * .5 + t * 34; if (x is < 3 or > 61 || y > 182) continue; double r = 1.3 + i % 3 * .8; c.Ellipse(new(x, y), r + 1, r + 1, deep); c.Ellipse(new(x, y), r, r, i % 3 == 0 ? Straw : Toxic); } Grate(true); for (int x = 6; x < 58; x++) for (int j = 0; j < 3 + Noise(x / 2, k) / 40; j++) c.Set(x, 184 - j, j > 5 ? White : Toxic); return Border(c);
    }

    // ---- the big two -------------------------------------------------------------------------------------------------------------------------
    static PixelCanvas Crash(int f)
    {
        var c = new PixelCanvas(448, 192); int k = f % 4;
        if (f < 4) { Ring(c, 224, 183, 221, 7, k, Straw, FurC, 175, 26); Ring(c, 224, 183, 221 * (1 - (k + 1) * .2), 7 * (1 - (k + 1) * .2), k, RiotHi, RiotLo, 110, 18); foreach (int s in new[] { -1, 1 }) for (int j = 0; j < 9 + k * 2; j++) c.Set(224 + s * 219, 182 - j, Straw.WithAlpha((byte)(170 - j * 9))); return c; }
        Boom(c, 224, 192, 222, 188, k, 21, Riot, Toxic, k < 2 ? RiotLo : Rgba.Hex("0A6A44")); Boom(c, 224, 192, 222, 60, Math.Min(k, 2), 33, Toxic, Riot, RiotLo);
        for (int i = 0; i < 46; i++) { double a = -176 + i * 3.8 + Noise(i, 2) / 60.0, d = .34 + Noise(i, 3) / 400.0 + k * .1; Pt p = new(224 + Math.Cos(a / 57.3) * 214 * d, 188 + Math.Sin(a / 57.3) * 182 * d + k * k * 2.5); if (p.X is < 8 or > 440 || p.Y is < 8 or > 186) continue; Bit(c, p, 3 + i % 4, i * 53 + k * 60, i); }
        var lid = Lid(14, .7, 20 + k * 40, k * 80); c.Blit(lid, 236 + k * 12 - lid.Width / 2, new[] { 92, 48, 34, 44 }[k] - lid.Height / 2); if (k > 1) for (int i = 0; i < 26; i++) Puff(c, new(24 + i * 16, 178 - Noise(i, 6) * (k == 2 ? .34 : .5)), 9 - k + i % 4, 200);
        for (int x = 4; x < 444; x++) { int h = (k < 2 ? 5 : 3) + Noise(x / 4, k) / (k < 2 ? 30 : 70); for (int j = 0; j < h; j++) c.Set(x, 191 - j, j > h - 2 ? Straw : White); } return Border(c);
    }

    static readonly Dictionary<char, string[]> Font = new() { ['N'] = ["#...#", "##..#", "#.#.#", "#..##", "#...#"], ['O'] = [".###.", "#...#", "#...#", "#...#", ".###."], ['M'] = ["#...#", "##.##", "#.#.#", "#...#", "#...#"], ['A'] = ["..#..", ".#.#.", "#...#", "#####", "#...#"], ['S'] = [".####", "#....", ".###.", "....#", "####."], ['T'] = ["#####", "..#..", "..#..", "..#..", "..#.."], ['E'] = ["#####", "#....", "###..", "#....", "#####"], ['R'] = ["####.", "#...#", "####.", "#..#.", "#...#"], [' '] = [".....", ".....", ".....", ".....", "....."] };
    static PixelCanvas wreck; static readonly object gate = new();
    /// <summary>Scaffold with the torn billboard still hanging on it, 456 by 130, before it is bent by the fall.</summary>
    static PixelCanvas Frame()
    {
        lock (gate)
        {
            if (wreck != null) return wreck; const int W = 456, H = 130; var g = new Fig(W, H); Ramp steel = Tin, rust = Ramp.Of("140A08", "5A2C1A", "A04C28", "D8763C", "FFC08A");
            void Pole(double x0, double y0, double x1, double y1, double r, Ramp m) => g.Add(Mat.Metal, Ink, t => t.Ribbon(new[] { new Pt(x0, y0), new Pt((x0 + x1) / 2, (y0 + y1) / 2 + 1), new Pt(x1, y1) }, r, r).Form(m, 1, 1));
            for (int i = 0; i < 8; i++) { double x = 8 + i * 56; Pole(x, 122, x + 52, 24, 1.8, TinFar); Pole(x + 52, 122, x, 24, 1.8, TinFar); }
            Pole(4, 72, 452, 70, 2.4, rust); for (int i = 0; i < 9; i++) { double x = 6 + i * 55.5; Pole(x, 4, x + (i % 2 == 0 ? 2 : -2), 127, 3, i % 3 == 1 ? rust : steel); }
            // paper on boards, ripped along the top and in the middle
            var top = new List<Pt>(); for (int i = 0; i <= 38; i++) top.Add(new(26 + i * 10.7, 16 + Noise(i, 4) / 16.0 + (i is 23 or 24 ? 26 : 0))); var low = new List<Pt>(); for (int i = 38; i >= 0; i--) low.Add(new(26 + i * 10.7, 102 - Noise(i, 6) / 14.0 - (i is 23 or 24 ? 12 : 0))); top.AddRange(low);
            g.Add(Mat.Cloth, Ink, t =>
            {
                t.Shape(top).Form(Ramp.Of("1A0830", "3A1460", "56208C", "7A3AC0", "B070F0"), 2, 4, 1); string s = "NO MASTERS"; for (int i = 0; i < s.Length; i++) for (int y = 0; y < 5; y++) for (int x = 0; x < 5; x++) if (Font[s[i]][y][x] == '#') for (int v = 0; v < 9; v++) for (int u = 0; u < 7; u++) { int px = 40 + i * 40 + x * 6 + u, py = 32 + y * 9 + v + (i % 2) * 5; if (t.In(px, py) && Noise(px / 2, py / 2) > 9) t.C.Set(px, py, v == 0 ? White : u > 5 ? FurC : Ash); }
                for (int i = 0; i < 11; i++) { int x = 60 + i * 34, l = 8 + Noise(i, 9) / 12; for (int j = 0; j < l; j++) if (t.In(x, 82 + j)) t.C.Set(x, 82 + j, Ash); } for (int i = 0; i < 70; i++) { int x = 30 + Noise(i, 1) * 400 / 255, y = 20 + Noise(i, 2) * 76 / 255; if (t.In(x, y)) t.Stroke(Rgba.Hex("2A1048"), new(x, y), new(x + 6, y + 4 - i % 9)); }
            });
            Pole(4, 14, 452, 15, 3, steel); Pole(4, 124, 452, 124, 3.4, steel); for (int i = 0; i < 9; i++) { double x = 6 + i * 55.5; foreach (int y in new[] { 14, 123 }) g.Add(Mat.Metal, Ink, t => t.Disc(new(x, y), 4, 4).Form(rust, 1, 1, 1)); }
            var c = g.C; c.Rim(0, -1, Straw); c.Outline(Ink); return wreck = c;
        }
    }
    static PixelCanvas Billboard(int f)
    {
        const int W = 480, H = 224; var c = new PixelCanvas(W, H); int k = f % 4;
        if (f < 4)
        {
            for (int y = 210; y < 223; y++) for (int x = 2; x < W - 2; x++) { double dx = Math.Abs(x - 240) / 237.0, dy = (y - 216.5) / 6.5, d = Math.Pow(dx, 8) + dy * dy; if (d > 1) continue; bool rim = Math.Pow(Math.Abs(x + (x < 240 ? -2 : 2) - 240) / 237.0, 8) + Math.Pow((y + (dy < 0 ? -1 : 1) - 216.5) / 6.5, 2) > 1; if (rim) { if ((x + k * 6) % 24 < 14) c.Set(x, y, Straw.WithAlpha(170)); } else c.Set(x, y, Rgba.Hex("050508").WithAlpha((byte)(90 + k * 25))); }
            for (int i = 0; i < 60; i++) { int x = 8 + (Noise(i, 1) + i * 71) % 462, y = (Noise(i, 2) + k * 56 + i * 13) % 206, l = 2 + i % 5; for (int j = 0; j < l; j++) c.Set(x, y + j, (i % 5 == 0 ? Straw : FurC).WithAlpha((byte)(80 + j * 25))); if (i % 9 == 0) Bit(c, new(x, Math.Max(6, y)), 2.4, i * 40 + k * 60, i); } return c;
        }
        // it lands on 4, jumps on 5, lies there from 6 on, each time more bent
        var w = Frame(); double drop = new[] { 0, -9, 0, 1 }[k], squash = new[] { 1.42, 1.18, .84, .7 }[k], bend = new[] { 5, 9, 16, 20 }[k];
        for (int x = 0; x < W; x++) { double u = (x - 12) / 456.0; if (u is < 0 or >= 1) continue; double b = Math.Abs(Sin(u * 1.5 + .1)) * bend + (Smooth(u * 9, 6) - .5) * bend; for (int y = 0; y < H; y++) { double v = (221 + drop - y) / squash; int sy = (int)Math.Floor(129 - v + b * Math.Clamp(v / 70, -.2, 1) * -1); if (sy is < 0 or > 129) continue; var q = w.Get((int)(u * 456), sy); if (q.A > 0) c.Set(x, y, q); } }
        for (int i = 0; i < 34; i++) { double x = 10 + i * 14, r = new[] { 7, 12, 11, 7 }[k] * (.5 + Noise(i, 4) / 300.0); Puff(c, new(Math.Clamp(x + (Noise(i, 5) - 128) / 14.0, 14, 466), 216 - r * .5 - k * Noise(i, 6) / 30.0), r, 235); }
        if (k < 2) { for (int x = 3; x < W - 3; x++) { int h = 4 + Noise(x / 4, k) / (k == 0 ? 20 : 50); for (int j = 0; j < h; j++) c.Set(x, 222 - j, j > h - 2 ? Straw : White); } }
        for (int i = 0; i < 40; i++) { double a = -168 + i * 4.1, d = (.35 + Noise(i, 3) / 380.0) * (.55 + k * .2); Pt p = new(240 + Math.Cos(a / 57.3) * 226 * Math.Min(1, d * 1.4), 200 + Math.Sin(a / 57.3) * 176 * d + k * k * 6); if (p.X is > 8 and < 472 && p.Y is > 8 and < 216) Bit(c, p, 3 + i % 4, i * 61 + k * 75, i); } if (k < 2) for (int i = 0; i < 9; i++) Sparks(c, new(30 + i * 52, 200), 9, 26 + k * 12, i + k, 270, 150); return Border(c);
    }
}

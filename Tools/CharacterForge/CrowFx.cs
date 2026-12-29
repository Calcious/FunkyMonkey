using ForgeCore;
using static CharacterForge.CrowLook;
namespace CharacterForge;

/// <summary>What Kurt leaves behind and what he calls up. Torn edges, scratches, waveforms. Whatever hurts has a bone edge with rust under it; warnings are thin and broken.</summary>
public static class CrowFx
{
    static readonly Rgba Scum = Rgba.Hex("2F4038"), Water = Rgba.Hex("3C5650"), WaterHi = Rgba.Hex("6C8C80"), Deep = Rgba.Hex("1C2A29");
    static double Sin(double t) => Math.Sin(t * Math.PI * 2);
    static int Noise(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 255); } }

    public static void Save(string art, string prev, List<Clip> clips)
    {
        string dir = Path.Combine(art, "Characters", "crow", "fx");
        var cut = CrowClips.RustCut().ToList(); var drop = CrowClips.Drop().ToList();
        var all = new (string id, int w, int h, int n, int fps, Func<int, PixelCanvas> draw)[]
        {
            ("crow_echo_cut", 192, 128, 12, 12, k => EchoCut(k, cut)), ("crow_echo_slam", 192, 160, 12, 12, k => EchoSlam(k, drop)), ("crow_wave_low", 48, 40, 4, 14, Low), ("crow_wave_high", 48, 40, 4, 14, High),
            ("crow_bird", 32, 24, 8, 12, Bird), ("crow_surge", 160, 88, 4, 12, Surge), ("crow_girder", 128, 24, 2, 12, Girder), ("crow_ring", 192, 192, 8, 14, Ring)
        };
        var strips = new Dictionary<string, List<PixelCanvas>>();
        foreach (var a in all)
        {
            var f = Enumerable.Range(0, a.n).AsParallel().AsOrdered().Select(a.draw).ToList(); strips[a.id] = f;
            PixelCanvas.Strip(f).SavePng(Path.Combine(dir, a.id + ".png")); File.WriteAllText(Path.Combine(dir, a.id + ".anims.json"), Props.Json(a.id, a.w, a.h, a.h / 2, a.fps, a.n));
        }
        Look(strips["crow_echo_cut"], 4, 3).SavePng(Path.Combine(prev, "crow_fx_echo_cut_3x.png")); Look(strips["crow_echo_slam"], 4, 3).SavePng(Path.Combine(prev, "crow_fx_echo_slam_3x.png")); Look(strips["crow_ring"], 4, 3).SavePng(Path.Combine(prev, "crow_fx_ring_3x.png"));
        Look(strips["crow_surge"].Concat(strips["crow_girder"]).ToList(), 2, 4).SavePng(Path.Combine(prev, "crow_fx_surge_4x.png")); Look(strips["crow_wave_low"].Concat(strips["crow_wave_high"]).Concat(strips["crow_bird"]).ToList(), 4, 8).SavePng(Path.Combine(prev, "crow_fx_small_8x.png"));
        var bust = Portraits.Crowbain(); bust.SavePng(Path.Combine(art, "Portraits", "kurt_crowbain.png")); Look([bust], 1, 8).SavePng(Path.Combine(prev, "crow_portrait_8x.png"));
        File.WriteAllLines(Path.Combine(prev, "crow_points.txt"), CrowClips.Points()); Pages(prev, clips);
    }

    // ---- echoes: his real poses, washed out --------------------------------------------
    /// <summary>Grey, see-through, scratched. Fade runs from 0 (held) to 1 (gone).</summary>
    static PixelCanvas Washed(CrowPose pose, int seed, double fade, int h, int up)
    {
        var src = CrowRig.Draw(pose.With(_ => { })); var body = new Fig(CrowRig.W, CrowRig.H);
        for (int y = 0; y < CrowRig.H; y++)
        {
            int slip = Noise(y / 5, seed) > 226 ? (Noise(y / 5, seed + 1) % 5 - 2) : 0; if (Noise(y, seed + 60) < 14 + fade * 60) continue;
            for (int x = 3; x < CrowRig.W - 3; x++)
            {
                Rgba c = src.C.Get(x - slip, y); if (c.A == 0) continue; bool edge = src.C.Get(x - slip - 1, y).A == 0 || src.C.Get(x - slip + 1, y).A == 0 || src.C.Get(x - slip, y - 1).A == 0;
                if (Noise((x + y * 2) / 3 + 900, seed + (x - y) / 9) < 10 + fade * 40 || Noise(x * 3 + y, y + seed) < fade * 230 - 30) continue; int l = (c.R * 3 + c.G * 6 + c.B) / 10;
                Rgba k = edge ? Rgba.Hex("B4BCB0") : l < 40 ? Rgba.Hex("2A2F2F") : l < 90 ? Concrete : l < 140 ? Rgba.Hex("6C7672") : l < 190 ? Fog : Rgba.Hex("C2C8BA");
                body.C.Set(x, y, k.WithAlpha((byte)((edge ? 220 : 158) * (1 - fade * .55))));
            }
        }
        pose.After?.Invoke(body, CrowRig.Measure(pose));
        var o = new PixelCanvas(CrowRig.W, h); o.Blit(body.C, 0, -up); return o;
    }
    // The floor line (feet) is the bottom edge of the cell: exactly 2 units under the pivot.
    static PixelCanvas EchoCut(int k, List<CrowPose> cut)
    {
        if (k < 4) return Washed(CrowBase.Drawn.With(p => { p.HipX -= 3; p.HNX -= 2; p.HeadRot -= 6; }), k * 7 + 1, 0, 128, 24);
        return k switch { 4 => Washed(cut[0], 31, 0, 128, 24), 5 => Washed(cut[1], 32, 0, 128, 24), 6 => Washed(cut[2], 33, 0, 128, 24), 7 => Washed(cut[3], 34, .1, 128, 24), _ => Washed(cut[3].With(p => { p.Sw = -38 - (k - 8) * 2; p.Drag = 11 - k; }), 30 + k, .3 + (k - 8) * .2, 128, 24) };
    }
    // Same floor line: 2.5 units under the pivot. He hangs 0.8 units higher than in the clip.
    static PixelCanvas EchoSlam(int k, List<CrowPose> d)
    {
        CrowPose Up(CrowPose p, double y) { var q = p.With(z => z.OffY += y); q.After = p.After; return q; }
        if (k < 4) { double[] at = { 3, 5, 7, 9 }; return Washed(Up(d[(int)at[k]], -27), k * 7 + 1, 0, 160, -8); }
        return k switch { 4 => Washed(Up(d[10], -22), 41, 0, 160, -8), 5 => Washed(Up(d[11], -17), 42, 0, 160, -8), 6 => Washed(d[13], 43, 0, 160, -8), 7 => Washed(d[14], 44, 0, 160, -8), 8 => Washed(d[15], 45, .2, 160, -8), _ => Washed(d[16].With(_ => { }), 37 + k, .35 + (k - 9) * .22, 160, -8) };
    }

    // ---- broken chord ----------------------------------------------------------------------
    // A slab of distortion: the outline is the waveform. It leans into its direction and is torn at the back.
    static PixelCanvas Slab(int k, Func<int, (double top, double bottom)> shape, bool floor)
    {
        const int W = 48, H = 40; var c = new PixelCanvas(W, H); var t = new double[W]; var b = new double[W];
        for (int x = 0; x < W; x++) { (t[x], b[x]) = shape(x); }
        for (int x = 1; x < W - 1; x++) for (int y = 1; y < H - (floor ? 0 : 1); y++)
        {
            if (y < t[x] || y > b[x]) continue; double near = Math.Min(y - t[x], floor ? 99 : b[x] - y); for (int q = 1; q < 6; q++) { if (x + q >= W || y < t[x + q] || y > b[x + q]) near = Math.Min(near, q - 1); if (x < 14) continue; if (y < t[x - q] || y > b[x - q]) near = Math.Min(near, q); }
            if (x < 15 && Noise(y / 2, k + 3) > x * 17 + 20) continue;
            int zig = Math.Abs((x + k * 3) % 12 - 6), wave = (y + zig) % 9;
            c.Set(x, y, near < 2 ? Bone : near < 3.4 ? Straw : near < 5.4 ? Rust : wave == 0 ? Fog : near < 7 ? Iron.Dark : wave == 1 ? Moss : Soot);
        }
        c.Outline(Ink); return c;
    }
    static PixelCanvas Low(int k) => Slab(k, x => { double u = x / 47.0, env = u < .78 ? 9 + 25 * Math.Pow(u / .78, 1.5) : 34 - 26 * Math.Pow((u - .78) / .22, 1.4), saw = ((x + 48 - k * 3) % 6 < 3 ? 1 : -1) * (1.5 + 2.6 * u); return (39 - Math.Clamp(env + saw, 4, 37), 40); }, true);
    static PixelCanvas High(int k)
    {
        var c = Slab(k, x => { double u = x / 47.0, env = 3 + 10 * Math.Sin(Math.PI * Math.Pow(u, 1.5)), saw = ((x + 48 - k * 3) % 6 < 3 ? 1 : -1) * (1 + 2.4 * u); return (16 - Math.Max(2.4, env + saw), 16 + Math.Max(2.4, env - saw)); }, false);
        // bits falling out of it say how high up it is
        for (int i = 0; i < 7; i++) { int x = 8 + i * 5, y = 31 + (i * 5 + k * 2) % 8; c.Set(x, y, i % 2 == 0 ? Fog : Straw); c.Set(x, y - 1, Concrete); } return c;
    }

    // ---- murder ---------------------------------------------------------------------------------
    static readonly double[][] Hover = { new[] { 3.0, -2, 1.5, -7, -1, -11, -2.4, -7.5, -5, -10, -5.2, -6.4, -8, -7.5, -6.5, -3, -4, 0 }, new[] { 3.0, -2, -2, -6, -11, -8.5, -8, -5.6, -13, -5, -8.4, -3.2, -10.5, -1, -4, .6 }, new[] { 3.0, -1, 2.4, 5, 0, 9.6, -1.6, 6.4, -4.4, 9, -4.4, 5.2, -7.6, 6, -5, .6 }, new[] { 3.0, -2, -3, -3.4, -12, -2.4, -8.4, -.6, -13, 1.6, -8, 1.8, -9.6, 4, -4, 2 } };
    static PixelCanvas Bird(int k)
    {
        var c = new PixelCanvas(32, 24); bool swoop = k > 3; int j = k % 4; double tilt = swoop ? 30 : -8, bob = swoop ? 0 : new[] { 1.0, 0, -1.4, 0 }[j]; Pt m = swoop ? new(17, 14.5) : new(16, 12.5 + bob); Pt P(double x, double y) => m + new Pt(x, y).Rotate(tilt); Rgba k0 = Rgba.Hex("14130F"), k1 = Rgba.Hex("343A37");
        void Shape(double[] v, double dx, double s, Rgba col, Rgba line) { var p = new Pt[v.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = P(v[i * 2] * s + dx, v[i * 2 + 1] * s); c.Poly(p, col); c.Line(p[0], p[1], line); c.Line(p[1], p[2], line); }
        double q = new[] { 0, .8, 1.6, .8 }[j]; double[] near = swoop ? new[] { 4.0, -2, -2, -4.4 - q, -13, -4.4 - q, -8.4, -3.8, -12.5, -2.6, -7, -1.4, -4, .6 } : Hover[j], far = swoop ? new[] { 4.0, -2, 0, -6 - q, -8, -7.6 - q, -5, -5, -8, -5.4, -4, -3, -2, -1 } : Hover[j];
        Shape(far, swoop ? 1 : 4, swoop ? 1 : .9, Concrete, Fog);
        c.Poly(new[] { P(-4, -.6), P(-12.5, -.4), P(-10, 1), P(-12, 3), P(-4, 3) }, k0); c.Ellipse(P(-.5, .8), 6, 3, k0, tilt); c.Ellipse(P(5.8, -1.4), 3.1, 2.8, k0, tilt); c.Poly(new[] { P(7.8, -3), P(12.4, -.4), P(7.8, .6) }, Straw);
        Shape(near, 0, 1, k1, Rgba.Hex("6E7A6A")); Pt e = P(6.4, -1.8); c.Set((int)e.X, (int)e.Y, Bone);
        // rust below, bone above: the edge that says it hurts
        var o = new PixelCanvas(32, 24); for (int y = 0; y < 24; y++) for (int x = 0; x < 32; x++) { if (c.Get(x, y).A > 0) { o.Set(x, y, c.Get(x, y)); continue; } bool up = c.Get(x, y + 1).A > 0, down = c.Get(x, y - 1).A > 0, side = c.Get(x - 1, y).A > 0 || c.Get(x + 1, y).A > 0; if (up || side && !down) o.Set(x, y, Bone); else if (down) o.Set(x, y, Rust); } return o;
    }

    // ---- undertow -----------------------------------------------------------------------------------
    static PixelCanvas Surge(int k)
    {
        const int W = 160, H = 88; var c = new PixelCanvas(W, H);
        // height of the water behind the lip; the lip itself curls over to the right
        double Top(double x) => H - (x < 112 ? 12 + 60 * Math.Pow(Math.Clamp((x + 4) / 116, 0, 1), 1.5) + 2.6 * Sin(x / 40 - k * .25) + 1.4 * Sin(x / 16 - k * .5) : 72 + 9 * Math.Sin(Math.PI * Math.Min(1, (x - 112) / 34)));
        double Face(double y) { double u = (y - 8) / 80.0; return 147 - 25 * Math.Sin(Math.PI * Math.Clamp(u * 1.12, 0, 1)) + 10 * Math.Max(0, u - .75) * 4 + 1.4 * Sin(y / 11.0 - k * .25); }
        for (int x = 1; x < W - 1; x++) for (int y = 1; y < H; y++)
        {
            if (y < Top(x) || x > Face(y)) continue;
            double front = Face(y) - x, top = y - Top(x); double band = Math.Sin((x * .10 + y * .055 * (1 + x / 90.0) - k * Math.PI / 2)); int n = Noise(x / 5 - k, y / 2);
            c.Set(x, y, top < 2.4 ? Bone : top < 4.4 ? Straw : top < 6 ? Rust : front < 3 ? Bone : front < 5 ? Straw : front < 7 ? Rust : front < 22 && band > .3 ? WaterHi : band > .82 ? Fog : band > .45 ? WaterHi : band > -.2 ? Water : n < 24 ? Moss : band > -.75 ? Scum : Deep);
        }
        // the crest falls over: a hook of foam with dark water under it
        var hook = PixelCanvas.Smooth(new Pt[] { new(118, 13), new(130, 6 + Sin(k * .25)), new(143, 6), new(152, 13), new(154, 23 + Sin(k * .25) * 1.5), new(148, 31 + Sin(k * .25) * 2), new(146, 22), new(139, 17), new(128, 18) }); var lipC = new PixelCanvas(W, H); lipC.Poly(hook, (x, y) => (x + y + k * 3) % 12 < 4 ? WaterHi : Water);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (lipC.Get(x, y).A > 0) { int d = 9; for (int q = 1; q < 6 && d == 9; q++) if (lipC.Get(x + q, y).A == 0 || lipC.Get(x, y - q).A == 0 || lipC.Get(x + q, y - q).A == 0) d = q; c.Set(x, y, d < 3 ? Bone : d < 4 ? Straw : d < 5 ? Rust : lipC.Get(x, y)); }
        for (int i = 0; i < 5; i++) { Pt p = new Pt[] { new(134, 7), new(143, 7), new(150, 13), new(152, 22), new(149, 30) }[i]; double r = 3 + (i * 2 + k) % 4 * .5; c.Ellipse(p, r + .6, r, (u, v) => v > .4 ? Straw : u + v < -.1 ? Bone : Rgba.Hex("BFC4B0")); }
        // foam boiling at the foot and flying off the crest
        for (int i = 0; i < 26; i++) { double r = 2.4 + Noise(i, 4) / 80.0 + Sin(k * .25 + i * .37); Pt p = i < 15 ? new(96 + i * 4.1, H - 3 - Noise(i, k) / 34.0) : new(60 + (i - 15) * 8.4, Top(60 + (i - 15) * 8.4) - Noise(i, k + 9) / 60.0); p = new(Math.Min(p.X, 153), Math.Max(p.Y, 5.5)); c.Ellipse(p, r + .8, r, (u, v) => v > .35 ? Straw : u + v < -.2 ? Bone : Rgba.Hex("BFC4B0")); }
        for (int i = 0; i < 22; i++) { int x = 104 + Noise(i, k + 20) / 5, y = 2 + Noise(i, k + 21) / 4; if (c.Get(x, y).A == 0) { c.Set(x, y, i % 3 == 0 ? Bone : Fog); if (i % 2 == 0) c.Set(x - 1, y, Fog); } }
        for (int i = 0; i < 3; i++) { int x = 24 + (i * 41 + 0) % 90, y = (int)Top(x) + 12 + i * 5; c.Rect(x, y, 13, 2, Iron.Dark); c.Rect(x + 1, y, 11, 1, Iron.Mid); } // planks and rubbish carried along
        c.Outline(Ink); return c;
    }

    // ---- falling beam ----------------------------------------------------------------------------------
    static PixelCanvas Girder(int k)
    {
        var c = new PixelCanvas(128, 24); int j = k;
        // torn ends
        double L(int y) => 4 + new[] { 3, 1, 0, 2, 5, 7, 6, 3, 1, 2 }[y / 2 % 10]; double R(int y) => 123 - new[] { 0, 2, 5, 6, 3, 1, 0, 3, 5, 2 }[y / 2 % 10];
        for (int y = 2; y < 22; y++) for (int x = 1; x < 127; x++)
        {
            if (x < L(y) || x > R(y)) continue; bool flange = y < 7 || y > 16; int n = Noise(x / 4, y / 2 + 3); double end = Math.Min(x - L(y), R(y) - x); bool rib = (x - 16) % 24 is >= 0 and < 3;
            Rgba s = flange ? (y is 2 or 17 ? Bone : y is 3 or 18 ? Straw : y == 21 ? Rust : y == 6 ? Iron.Dark : n < 90 ? Iron.Mid : Steel.Dark) : rib ? (x - 16) % 24 == 0 ? Steel.Mid : Iron.Dark : n < 70 ? Iron.Dark : y < 9 ? Soot : Rgba.Hex("2C3232"); if (end < 1.2) s = Bone; else if (end < 2.6) s = Rust; c.Set(x, y, s);
        }
        for (int x = 11; x < 120; x += 12) foreach (int y in new[] { 4, 19 }) { c.Set(x, y, Bone); c.Set(x + 1, y, Ink); }
        c.Outline(Ink); for (int i = 0; i < 12; i++) { int x = 6 + (i * 37 + j * 19) % 116; c.Set(x, 0, i % 2 == 0 ? Fog : Concrete); if (i % 3 == j) c.Set(x, 1, Fog); } return c;
    }

    // ---- feedback ------------------------------------------------------------------------------------------
    static PixelCanvas Ring(int f)
    {
        var c = new PixelCanvas(192, 192); Pt m = new(96, 96); int k = f % 4;
        void Loop(double r, double jag, int seed, double w, Rgba a, Rgba b, int gaps, int n)
        {
            Pt At(int i, double off) { i = (i % n + n) % n; double q = Math.Min(92, r + (Noise(i, seed) / 127.5 - 1) * jag) + off; return m + Geo.Dir(i * 360.0 / n, q); }
            for (int i = 0; i < n; i++) { if (Noise(i / 2 + 70, seed) < gaps) continue; for (double o = 0; o < w; o += .5) c.Line(At(i, -o), At(i + 1, -o), o < Math.Max(.5, w * .4) ? a : b); }
        }
        if (f < 4) { Loop(88, 2.5, 5 + k, .5, Bone, Bone, 60, 96); Loop(85, 3.5, 25 + k, .5, Fog, Fog, 150, 80); for (int i = 0; i < 24; i++) if ((i + k) % 3 == 0) { Pt a = m + Geo.Dir(i * 15, 78), b = m + Geo.Dir(i * 15, 82); c.Line(a, b, Rust); } return c; }
        // blast: everything between the middle and the edge is torn sound, thinning out as it goes
        double inner = new[] { 6, 26, 48, 68 }[k];
        for (int y = 0; y < 192; y++) for (int x = 0; x < 192; x++) { Pt d = new(x + .5 - 96, y + .5 - 96); double r = d.Length, a = Math.Atan2(d.Y, d.X) * 57.3 + 180; if (r > 88 || r < inner) continue; int spoke = (int)(a / 3); double len = Noise(spoke, k + 2) / 255.0 * 34; if (r < inner + len || Noise(spoke, (int)(r / 7) + k * 31) < 70 + k * 34) continue; int z = (int)(r + (spoke % 2 == 0 ? 3 : 0) - k * 4 + 40) % 11; c.Set(x, y, z < 2 ? Bone : z < 4 ? Straw : z < 6 ? Rust : z < 7 ? Iron.Dark : Rgba.Clear); }
        Loop(88, 4, 50 + k, 5.5 - k * .9, Bone, Rust, k * 26, 90); Loop(58 + k * 8, 7, 60 + k, 4 - k * .7, Bone, Rust, 20 + k * 40, 64); if (k < 3) Loop(28 + k * 14, 8, 70 + k, 3.4 - k * .6, Straw, Iron.Dark, 30 + k * 40, 40);
        var o = new PixelCanvas(192, 192); o.Blit(c, 0, 0); o.Outline(Ink); return o;
    }

    // ---- previews -------------------------------------------------------------------------------------------------
    static readonly Rgba A = Rgba.Hex("23282A"), B = Rgba.Hex("2A3032"), Floor = Rgba.Hex("4A5150");
    static PixelCanvas Look(List<PixelCanvas> f, int cols, int k) { int w = f.Max(x => x.Width), h = f.Max(x => x.Height); var o = new PixelCanvas(cols * w, (f.Count + cols - 1) / cols * h); for (int i = 0; i < f.Count; i++) { var t = new PixelCanvas(w, h); t.Fill((i % cols + i / cols) % 2 == 0 ? A : B); t.Blit(f[i], 0, 0); o.Blit(t, i % cols * w, i / cols * h); } return o.Upscale(k); }
    static void Pages(string prev, List<Clip> all)
    {
        int page = 0;
        for (int s = 0; s < all.Count; page++)
        {
            var rows = new List<List<PixelCanvas>>(); while (s < all.Count && rows.Count < 5) { var f = all[s].Frames; if (rows.Count > 0 && rows.Count + (f.Count + 7) / 8 > 5) break; for (int i = 0; i < f.Count; i += 8) rows.Add(f.Skip(i).Take(8).Select(x => x.C).ToList()); s++; }
            var o = new PixelCanvas(192 * 8, 160 * rows.Count); for (int y = 0; y < rows.Count; y++) for (int x = 0; x < 8; x++) { var t = new PixelCanvas(192, 160); t.Fill((x + y) % 2 == 0 ? A : B); t.Rect(0, 152, 192, 1, Floor); if (x < rows[y].Count) t.Blit(rows[y][x], 0, 0); o.Blit(t, x * 192, y * 160); }
            o.Upscale(2).SavePng(Path.Combine(prev, $"crow_page_{page}.png"));
        }
        PixelCanvas F(string n, int i) => all.First(c => c.Name == n).Frames[i].C;
        var tele = all.Where(c => c.Name.StartsWith("telegraph_")).Select(c => c.Frames[^1].C).ToList(); var sil = new PixelCanvas(192 * 5, 320); sil.Fill(Rgba.Hex("7F9A98")); for (int i = 0; i < tele.Count; i++) sil.Blit(tele[i].Silhouette(new(0, 0, 0)), i % 5 * 192, i / 5 * 160); sil.Upscale(2).SavePng(Path.Combine(prev, "crow_telegraphs_black.png"));
        // three bosses on one floor, and a close look at the loud and the quiet
        var hawk = HawkClips.All().First(c => c.Name == "idle").Frames[2].C; var goat = GoatClips.All().First(c => c.Name == "idle").Frames[0].C; var side = new PixelCanvas(192 * 5, 160); side.Fill(A); side.Rect(0, 152, side.Width, 1, Floor);
        side.Blit(F("idle", 0), 0, 0); side.Blit(hawk, 160, 0); side.Blit(goat, 340, 0); side.Blit(F("phase", 9), 500, 0); side.Blit(F("sit", 0), 690, 0); side.Upscale(3).SavePng(Path.Combine(prev, "crow_vs_all_3x.png"));
        var near = new PixelCanvas(192 * 3, 160); near.Fill(A); near.Blit(F("idle", 0), 0, 0); near.Blit(F("phase", 7), 192, 0); near.Blit(F("attack_rust_cut", 3), 384, 0); near.Upscale(4).SavePng(Path.Combine(prev, "crow_close_4x.png"));
    }
}

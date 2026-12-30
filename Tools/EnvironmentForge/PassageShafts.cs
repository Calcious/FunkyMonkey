using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Vertical passages (Fall, Launch). A shaft is one picture of 960x720 that repeats downwards. Materials may break at row 0,
/// because a floor slab always covers that row; everything else is drawn wrapped. top.png and bottom.png are cut out of the same picture,
/// so they continue it exactly; only their torn rims are painted on top.
/// </summary>
public static partial class PassageShafts
{
    public const int W = 960, H = 720, TopH = 192, BottomH = 160, FaceL = 180, FaceR = 780, VW = 384, VH = 160, Deck = 48, Mid = 480;

    /// <summary>One passage: the upper and lower place, and its painters.</summary>
    sealed record Plan(string Id, string Above, string Below, Func<PixelCanvas> Shaft, Rim Top, Rim Bottom, Action<PixelCanvas, int>[] Debris, Action<PixelCanvas, int, double> Vehicle, Action<PixelCanvas> Companion = null, Func<PixelCanvas, PixelCanvas> OwnTop = null);
    /// <summary>Torn edge: crust material (x, depth, 0..1), its bright lip, the light that falls in from that place, extra pieces on top.</summary>
    sealed record Rim(Func<int, int, double, Rgba> Crust, Rgba Lip, Rgba Light, double Strength, double Bite, int Seed, Action<PixelCanvas> Extra = null, bool Glass = false);

    [System.Runtime.CompilerServices.ModuleInitializer] internal static void Register()
    {
        foreach (var make in new Func<Plan>[] { PunkBlast, PunkFall, HawkDrop, HawkRise, CrowSink, DubDrop, DubRise, OwlUpdraft, OwlToll }) Passages.Add(Name(make.Method.Name), (root, prev) => Make(make(), root, prev));
        static string Name(string s) => string.Concat(s.Select((ch, i) => char.IsUpper(ch) ? (i > 0 ? "_" : "") + char.ToLower(ch) : ch.ToString()));
    }

    // ---------- wrapped drawing ----------
    static double Frac(double v) => v - Math.Floor(v);
    static int Wy(int y) => ((y % H) + H) % H;
    static bool Inner(int x) => x >= FaceL && x < FaceR;
    /// <summary>Distance from the inner face of the nearer wall; negative inside the wall.</summary>
    static int Face(int x) => Math.Min(x - FaceL, FaceR - 1 - x);
    static PixelCanvas Fill(Func<int, int, Rgba> f) { var c = new PixelCanvas(W, H); c.Shade(0, 0, W - 1, H - 1, f); return c; }
    static void Stamp(PixelCanvas t, PixelCanvas s, int x, int y, bool flip = false) { foreach (int k in new[] { -H, 0, H }) if (y + k < H && y + k + s.Height > 0) t.Blit(s, x, y + k, flip); }
    static void Shine(PixelCanvas t, double x, double y, double rx, double ry, Rgba q, double k) { foreach (int o in new[] { -H, 0, H }) if (y + o + ry > 0 && y + o - ry < H) Glow(t, x, y + o, rx, ry, q, k, .5); }
    static PixelCanvas Art(int w, int h, Action<PixelCanvas> draw) { var c = new PixelCanvas(w, h); draw(c); return c; }
    /// <summary>Full-width floor. face(x, row) paints it, row counts from its top; below it falls a hard shadow.</summary>
    static void Floor(PixelCanvas t, int y, int h, Func<int, int, Rgba> face, Rgba ink, int shadow = 26)
    {
        for (int x = 0; x < W; x++) { for (int j = 0; j < h; j++) { var q = face(x, j); if (q.A > 0) t.Set(x, Wy(y + j), q); } for (int j = 0; j < shadow; j++) { int i = Wy(y + h + j) * W + x; t.Px[i] = Rgba.Lerp(t.Px[i], ink, Rust.Step(.75 * (1 - j / (double)shadow), x, y + h + j & 3, 4)); } }
    }
    /// <summary>The walls turn the corner: a dark return next to each inner face, and a lit edge on it.</summary>
    static void Corner(PixelCanvas t, Rgba ink, Rgba lit, int deep = 64)
    {
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int f = Face(x), i = y * W + x; if (f >= 0 && f < deep) t.Px[i] = Rgba.Lerp(t.Px[i], ink, Rust.Step(.8 * (1 - f / (double)deep), x, y, 5)); else if (f is -1 or -2) t.Px[i] = Rgba.Lerp(t.Px[i], lit, f == -1 ? .75 : .4); else if (f < -110) t.Px[i] = Rgba.Lerp(t.Px[i], ink, Rust.Step((-f - 110) / 90.0, x, y, 5)); }
    }
    /// <summary>Pull the middle towards a dark tone, so that fighters stay in front.</summary>
    static void Hush(PixelCanvas t, Rgba ink, double k) { for (int i = 0; i < t.Px.Length; i++) if (Inner(i % W)) { double u = Math.Abs(i % W - Mid) / 300.0; t.Px[i] = Rgba.Lerp(t.Px[i], ink, k * (1 - .45 * u * u)); } }

    // ---------- ends ----------
    static double Jag(int x, int seed, double size) => (Noise(x / 23.0, 3, seed) * .6 + Noise(x / 7.0, 5, seed) * .25 + Hash(x / 4, 7, seed) * .15) * size;
    static double Smooth(double a, double b, double v) { v = Math.Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }
    static PixelCanvas Top(PixelCanvas t, Rim r)
    {
        var c = new PixelCanvas(W, TopH); for (int y = 0; y < TopH; y++) for (int x = 0; x < W; x++) c.Px[y * W + x] = t.Px[(H - TopH + y) * W + x]; Glow(c, Mid, 0, 330, 185, r.Light, r.Strength, .5);
        for (int x = 0; x < W; x++)
        {
            double u = Math.Abs(x - Mid + 20 * (Noise(x / 40.0, 1, r.Seed) - .5)), open = Smooth(300, 440, u), e = open * 40 + Jag(x, r.Seed, 4 + open * 16), th = Smooth(205, 330, u) * (30 + r.Bite * Noise(x / 17.0, 2, r.Seed + 3));
            double far = 1 - Smooth(190, 250, u); if (far > 0) th = Math.Max(th, far * (9 + 15 * Noise(x / 13.0, 6, r.Seed)));   // in the middle only the far edge of the hole shows, in shadow
            for (int y = 0; y < TopH; y++) { double d = y - e; if (d < 0) { c.Px[y * W + x] = default; continue; } if (th < 3 || d > th + 2) { double sh = 14 + far * 46; if (th >= 3 && d < th + sh) c.Px[y * W + x] = Rgba.Lerp(c.Px[y * W + x], C("050508"), Rust.Step(.8 * (1 - (d - th) / sh), x, y, 5)); continue; } c.Px[y * W + x] = d > th ? C("050508") : Rgba.Lerp(d < 2 ? r.Lip : r.Crust(x, (int)d, d / th), C("050508"), .5 * far); }
        }
        r.Extra?.Invoke(c); for (int y = 64; y < TopH; y++) for (int x = 0; x < W; x++) if (c.Px[y * W + x].A < 255) c.Px[y * W + x] = t.Px[(H - TopH + y) * W + x]; for (int y = TopH - 4; y < TopH; y++) for (int x = 0; x < W; x++) c.Px[y * W + x] = t.Px[(H - TopH + y) * W + x]; return c;
    }
    static PixelCanvas Bottom(PixelCanvas t, Rim r)
    {
        var c = new PixelCanvas(W, BottomH); Array.Copy(t.Px, c.Px, c.Px.Length); Glow(c, Mid, BottomH - 30, 340, 126, r.Light, r.Strength, .5, (_, y) => y > 3);
        for (int x = 0; x < W; x++)
        {
            double u = Math.Abs(x - Mid + 24 * (Noise(x / 40.0, 1, r.Seed) - .5)), b = u < 300 ? 78 + 62 * Math.Pow(u / 300, 2.4) : 140 - 26 * Smooth(330, 470, u); b -= Jag(x, r.Seed + 1, 20); double th = 20 + r.Bite * Noise(x / 17.0, 4, r.Seed + 5);
            for (int y = 0; y < BottomH; y++) { double d = b - y; if (d < 0) { c.Px[y * W + x] = default; continue; } if (d > th + 2) { if (d < th + 14 && y > 3) c.Px[y * W + x] = Rgba.Lerp(c.Px[y * W + x], C("050508"), Rust.Step(.7 * (1 - (d - th) / 14), x, y, 4)); continue; } c.Px[y * W + x] = d > th ? C("050508") : d < 2 ? r.Lip : r.Crust(x, (int)(th - d), 1 - d / th); }
        }
        r.Extra?.Invoke(c); for (int i = 0; i < 4 * W; i++) c.Px[i] = t.Px[i]; return c;
    }
    /// <summary>Lower edge of the ceiling crust at x, a little inside it: where things may hang from.</summary>
    static double Eave(double x) { double u = Math.Abs(x - Mid); return (u < 300 ? 78 + 62 * Math.Pow(u / 300, 2.4) : 140 - 26 * Smooth(330, 470, u)) - 22; }
    /// <summary>Loose piece that leans out of a torn rim.</summary>
    static void Shard(PixelCanvas c, double x, double y, double w, double h, double deg, Func<int, int, Rgba> face, Rgba lip)
    {
        Pt P(double a, double b) => new Pt(x, y) + new Pt(a, b).Rotate(deg); var p = new[] { P(-w / 2, -h / 2), P(w * .42, -h / 2), P(w / 2, h * .1), P(w * .3, h / 2), P(-w * .1, h * .36), P(-w / 2, h / 2) }; c.Poly(p, face); c.Line(p[0], p[1], lip); c.Line(p[0] + new Pt(0, 1), p[1] + new Pt(0, 1), lip); for (int i = 1; i < 6; i++) c.Line(p[i], p[(i + 1) % 6], C("050508"));
    }
    static void Rod(PixelCanvas c, double x, double y, double dx, double len, Rgba q, double r = 1.2) { Pt a = new(x, y), b = new(x + dx * .3, y + len * .55), e = new(x + dx, y + len); c.Limb(a, b, r + 1, r + 1, C("050508")); c.Limb(b, e, r + 1, r, C("050508")); c.Limb(a, b, r, r, q); c.Limb(b, e, r, r * .7, q); }

    // ---------- torn pieces of floor that fall with the fighters ----------
    const int RaftL = 16, RaftR = VW - 17;
    /// <summary>Flat above over 352 px, torn below. crust(x, row, 0..1) paints it from the walking line down.</summary>
    static void Raft(PixelCanvas c, double thick, double bite, int seed, Rgba lip, Func<int, int, double, Rgba> crust)
    {
        for (int x = RaftL; x <= RaftR; x++) { int e = Math.Min(x - RaftL, RaftR - x); double h = Math.Max(5, thick * Smooth(-14, 22, e) + (Jag(x, seed, 1) - .4) * bite * 2); for (int j = 0; j < h; j++) c.Set(x, Deck + j, j < 2 ? lip : j > h - 2 || e == 0 ? C("050508") : crust(x, j, j / h)); }
    }
    static void Under(PixelCanvas c, int seed, Action<double, double> hang) { for (int k = 0; k < 9; k++) hang(40 + k * 38 + Hash(k, 5, seed) * 12, Deck + 34); }
    /// <summary>Loose bits that trail away below and beside the piece, one step per frame, seamless over four.</summary>
    static void Crumbs(PixelCanvas c, double t, int seed, Func<int, double, Rgba> col)
    {
        for (int k = 0; k < 14; k++) { double a = Frac(t + Hash(k, 1, seed)), x = 24 + k * 25.5 + 6 * Math.Sin(a * 4 + k), y = Deck + 52 + a * 54; int s = 5 - (int)(a * 3) + k % 2; c.Poly(new Pt[] { new(x - s, y), new(x, y - s), new(x + s, y + 1), new(x + 1, y + s) }, col(k, a)); }
    }

    // ---------- making, checking, looking ----------
    static void Make(Plan p, string root, string prev)
    {
        var t = p.Shaft(); var top = p.OwnTop?.Invoke(t) ?? Top(t, p.Top); var bottom = Bottom(t, p.Bottom); var debris = PixelCanvas.Strip(Enumerable.Range(0, 6).Select(i => Art(48, 48, c => { p.Debris[i % p.Debris.Length](c, i); c.Outline(C("050508")); })).ToArray()); PixelCanvas veh = p.Vehicle == null ? null : PixelCanvas.Strip(Enumerable.Range(0, 4).Select(i => Art(VW, VH, c => p.Vehicle(c, i, i / 4.0))).ToArray());
        Check(p, t, top, bottom, debris, veh); Passages.Save(root, p.Id, "shaft.png", t); Passages.Save(root, p.Id, "top.png", top); Passages.Save(root, p.Id, "bottom.png", bottom); Passages.Save(root, p.Id, "debris.png", debris); if (veh != null) Passages.Save(root, p.Id, "vehicle.png", veh); if (p.Companion != null) { var big = Art(192, 192, p.Companion); if (Enumerable.Range(0, 192).Any(k => big.Get(k, 0).A + big.Get(k, 191).A + big.Get(0, k).A + big.Get(191, k).A > 0)) throw new Exception($"{p.Id}: the companion is cut off"); Passages.Save(root, p.Id, "companion.png", big); big.Upscale(2).SavePng(Path.Combine(prev, $"passage_{p.Id}_companion.png")); } Look(p, prev, t, top, bottom, debris, veh);
    }

    static void Check(Plan p, PixelCanvas t, PixelCanvas top, PixelCanvas bottom, PixelCanvas debris, PixelCanvas veh)
    {
        void Fail(string s) => throw new Exception($"{p.Id}: {s}"); void Size(PixelCanvas c, int w, int h, string n) { if (c.Width != w || c.Height != h) Fail($"{n} is {c.Width}x{c.Height}, expected {w}x{h}"); }
        Size(t, W, H, "shaft"); Size(top, W, TopH, "top"); Size(bottom, W, BottomH, "bottom"); Size(debris, 288, 48, "debris"); if (veh != null) Size(veh, VW * 4, VH, "vehicle");
        if (t.Px.Any(q => q.A != 255)) Fail("the shaft has holes"); for (int i = 64 * W; i < top.Px.Length; i++) if (top.Px[i].A != 255) Fail("top is open below row 64");
        for (int x = 0; x < W; x++) { if (top.Get(x, TopH - 1) != t.Get(x, H - 1)) Fail("top does not run into the shaft"); if (bottom.Get(x, 0) != t.Get(x, 0)) Fail("the shaft does not run into bottom"); if (bottom.Get(x, BottomH - 1).A != 0) Fail("bottom has no free lower edge"); }
        // the step over the seam may not be larger than steps between other rows
        double Step(int a, int b) { double s = 0; for (int x = 0; x < W; x++) { var q = t.Get(x, a); var r = t.Get(x, b); s += Math.Abs(q.R - r.R) + Math.Abs(q.G - r.G) + Math.Abs(q.B - r.B); } return s / W; } var steps = Enumerable.Range(0, H - 1).Select(y => Step(y, y + 1)).OrderBy(v => v).ToArray(); double seam = Step(H - 1, 0); if (seam > steps[(int)(H * .9)] + .01) Fail($"visible seam: {seam:0.0}, 90 % of all rows stay under {steps[(int)(H * .9)]:0.0}");
        double Lum(Func<int, bool> where) { double s = 0; int n = 0; for (int i = 0; i < t.Px.Length; i++) if (where(i % W)) { var q = t.Px[i]; s += q.R * .3 + q.G * .59 + q.B * .11; n++; } return s / n; } double mid = Lum(x => x is > 260 and < 700); if (mid > 52) Fail($"the middle is too bright for fighters: {mid:0}");
        foreach (var c in new[] { t, top, bottom, debris, veh }) if (c != null && c.Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36)) Fail("uses the telegraph red");
        for (int i = 0; i < 6; i++) { int n = 0; for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) if (debris.Get(i * 48 + x, y).A > 0) n++; if (n < 150) Fail($"debris {i} is nearly empty"); }
        if (veh != null) for (int x = 0; x < veh.Width; x++) if (veh.Get(x, VH - 1).A > 100) Fail("the vehicle is cut off at its lower edge");
        if (veh != null) for (int f = 0; f < 4; f++) for (int x = RaftL; x <= RaftR; x++) for (int y = 0; y <= Deck; y++) if (veh.Get(f * VW + x, y).A > 200 != (y == Deck)) Fail($"vehicle frame {f}: the top is not flat at row {Deck} (x {x}, y {y})");
        Console.WriteLine($"  {p.Id}: seam {seam:0.0} (median {steps[H / 2]:0.0}), middle brightness {mid:0}");
    }

    static void Look(Plan p, string prev, PixelCanvas t, PixelCanvas top, PixelCanvas bottom, PixelCanvas debris, PixelCanvas veh)
    {
        void Save(PixelCanvas m, string n) => m.SavePng(Path.Combine(prev, $"passage_{p.Id}{n}.png")); PixelCanvas Place(string id) { string f = Path.Combine(prev, id + ".png"); return File.Exists(f) ? Sheet.PngRead(f) : new PixelCanvas(640, 360); }
        // the whole way at true scale: floor line of the upper place at row 296, view of the lower place from y 9.25 down
        var a = Place(p.Above); var b = Place(p.Below); int y0 = 296, y1 = y0 + TopH + H, yb = y1 + 24; var m = new PixelCanvas(W, yb + 360); m.Fill(C("000000")); m.Blit(a, 160, 0); m.Blit(b, 160, yb); m.Blit(t, 0, y0 + TopH); m.Blit(top, 0, y0); m.Blit(bottom, 0, y1); Save(m, "");
        void Fighters(PixelCanvas s, int y, bool car) { if (p.Companion != null) s.Blit(Art(192, 192, p.Companion), 410, y - 180); if (car && veh != null) { s.Blit(Cut(veh, VW, VW), 128, y - Deck); } if (p.Id.StartsWith("owl")) EmoRun.Owl(s, 390, y); else if (p.Id.StartsWith("pop")) PopRun.Her(Path.Combine(prev, "..", "..", ".."), s, 390, y); else StandIn.Goat(s, 390, y); StandIn.Funky(s, 250, y); for (int i = 0; i < 6; i++) s.Blit(Cut(debris, i * 48, 48), 20 + i * 104, (int)(30 + Hash(i, 3, 5) * 250)); }
        PixelCanvas Cut(PixelCanvas s, int x, int w) { var o = new PixelCanvas(w, s.Height); for (int j = 0; j < s.Height; j++) for (int i = 0; i < w; i++) o.Set(i, j, s.Get(x + i, j)); return o; }
        var shots = new List<PixelCanvas>(); foreach (int y in new[] { 0, 240, 480 }) { var s = new PixelCanvas(640, 360); for (int k = -1; k < 2; k++) s.Blit(t, -160, k * H - y); Fighters(s, 230, true); shots.Add(s); }
        var s1 = new PixelCanvas(640, 360); s1.Blit(a, 0, -120); for (int k = 0; k < 2; k++) s1.Blit(t, -160, y0 - 120 + TopH + k * H); s1.Blit(top, -160, y0 - 120); shots.Add(s1); var s2 = new PixelCanvas(640, 360); s2.Blit(b, 0, 130); s2.Blit(t, -160, 106 - H); s2.Blit(bottom, -160, 106); shots.Add(s2); var s3 = new PixelCanvas(640, 360); s3.Fill(C("3C4450")); for (int i = 0; i < 6; i++) s3.Blit(Cut(debris, i * 48, 48), 20 + i * 100, 8); if (veh != null) { s3.Blit(Cut(veh, 0, VW), -30, 60); s3.Blit(Cut(veh, 2 * VW, VW), 250, 190); } shots.Add(s3);
        var grid = new PixelCanvas(1280, 1080); for (int i = 0; i < 6; i++) grid.Blit(shots[i], i % 2 * 640, i / 2 * 360); Save(grid, "_views");
    }
}

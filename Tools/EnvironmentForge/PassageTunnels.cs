using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Frame of the five horizontal passages (Docs/Production/16-travel-and-intros.md): canvas, seamless tile, torn ends, contract checks, review pictures.
/// Everything is painted in the 416 px frame of the places, so floor and heights are the same numbers there and here, and then cropped to 384.
/// A tile is painted 160 px too wide. Whatever has a shape repeats after 1440 px (Three); only the grain differs, and it is mixed in blotches over the extra strip.
/// </summary>
public static class PassageTunnels
{
    public const int W = 1440, H = 384, Floor = 320, Over = 160, Crop = 16, EndW = 160, CarW = 768, CarH = 192, Deck = 48;
    internal static int Y(double w) => Location.Y(w);
    internal static PixelCanvas Wide() => new(W + Over, 416);
    /// <summary>Draws a shape at its place and one tile to both sides.</summary>
    internal static void Three(Action<int> f) { f(-W); f(0); f(W); }

    // ---------- tile and ends ----------
    internal static PixelCanvas Tile(PixelCanvas wide, int seed, int roll = 0)
    {
        var o = new PixelCanvas(W, H); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {   // column 0 is the column that follows 1439 in the wide picture; after 160 px the picture itself takes over
            bool late = x > 0 && x / (double)Over > .04 + .92 * Noise(x / 13.0, y / 13.0, seed); o.Px[y * W + x] = wide.Get(late || x >= Over ? x : x + W, y + Crop);
        }
        for (int y = 0; y < H; y++) if (o.Get(0, y) != wide.Get(W, y + Crop) || o.Get(W - 1, y) != wide.Get(W - 1, y + Crop)) throw new Exception("tunnel seam");
        if (roll == 0) return o; var r = new PixelCanvas(W, H); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) r.Px[y * W + x] = o.Px[y * W + (x + roll) % W]; return r;   // the picture is a ring now; cut it where nothing stands
    }

    /// <summary>One end: the tunnel goes on for a while, then it is torn off. reach: how far it goes per row (0 to 160). rim: color by row and by distance to the edge, clear where the wall itself shows. light: painted over the wall, 0 at the tunnel.</summary>
    internal static PixelCanvas End(PixelCanvas tile, bool right, Func<int, double> reach, double rimW, Func<int, int, double, Rgba> rim, Rgba light, double strength, double floorReach = 152)
    {
        var c = new PixelCanvas(EndW, H); for (int y = 0; y < H; y++)
        {
            double e = y >= Floor ? floorReach - (y - Floor) * .35 - Hash(y / 9, 5, 71) * 11 * Math.Min(1, (y - Floor) / 6.0) : Math.Min(reach(y), 156); for (int a = 0; a < EndW; a++)
            {
                double d = e - a; if (d <= 0) break; int x = right ? a : EndW - 1 - a; var q = tile.Get(right ? a : W - 1 - a, y); if (d < rimW && y < Floor) { var z = rim(x, y, d); if (z.A > 0) q = z; } if (d < 1.2 && y != Floor && y != Floor + 1) q = C("0A090B");
                if (strength > 0 && a > 3) { double u = a / 150.0, s = Rust.Step(strength * Math.Pow(Math.Min(1, u), 1.5) * (y >= Floor + 14 ? .45 : 1) * (.8 + .2 * Math.Cos((y - 170) / 90.0)), x, y, 10), l = Math.Max(q.R, Math.Max(q.G, q.B)) / 255.0; q = Rgba.Lerp(q, light, s * (.66 + .34 * Math.Min(1, l * 2.4))); }
                c.Px[y * EndW + x] = q;
            }
        }
        return c;
    }
    /// <summary>Jagged reach: open in the middle, longer at floor and ceiling, broken in teeth of `tooth` px.</summary>
    internal static Func<int, double> Torn(int seed, double mid, double bow, int tooth, double jag) => y =>
    {
        double v = (y - 165) / 165.0, b = mid + bow * v * v; int i = y / tooth; double f = (y % tooth) / (double)tooth; double A(int k) => Hash(k, 1, seed); double t = A(i) + (A(i + 1) - A(i)) * (Hash(i, 2, seed) > .5 ? f : f < .75 ? 0 : 1); return Math.Clamp(b + (t - .5) * jag, 26, 154);
    };
    /// <summary>Bars or splinters that stick out of the torn edge.</summary>
    internal static void Bars(PixelCanvas c, bool right, Func<int, double> reach, int seed, int n, double y0, double y1, double len, double th, Rgba lit, Rgba dark)
    {
        for (int k = 0; k < n; k++) { int y = (int)(y0 + (k + Hash(k, 1, seed) * .7) * (y1 - y0) / n); double a = Math.Min(150, reach(y)) - 5, l = len * (.5 + .7 * Hash(k, 2, seed)), bend = (Hash(k, 3, seed) - .45) * 26; Pt p = new(a, y); for (int i = 1; i <= 6; i++) { double t = i / 6.0; Pt q = new(a + l * t, y + bend * t * t); Pt P(Pt z) => right ? z : new(EndW - 1 - z.X, z.Y); if (q.X < EndW - 6) { c.Limb(P(p), P(q), th, th * .8, dark); c.Limb(P(p) + new Pt(0, -th * .5), P(q) + new Pt(0, -th * .5), th * .4, th * .4, lit); } p = q; } }
    }

    // ---------- bold pieces ----------
    /// <summary>Broken lump with a lit upper face, a middle and a dark side.</summary>
    internal static void Chunk(PixelCanvas c, double x, double y, double r, Rgba[] m, int seed, double flat = .85, bool line = true)
    {
        int n = 6 + seed % 2; var p = Enumerable.Range(0, n).Select(i => { double a = i * Tau / n + Hash(1, 1, seed) * 2, q = r * (.78 + .34 * Hash(i, 2, seed)); return new Pt(x + Math.Cos(a) * q, y + Math.Sin(a) * q * flat); }).ToArray(); if (line) c.Poly(p.Select(z => new Pt(x + (z.X - x) * (1 + 1.6 / r), y + (z.Y - y) * (1 + 1.6 / r))).ToArray(), C("0A090B"));
        double tilt = (Hash(2, 2, seed) - .5) * .7; c.Poly(p, (a, b) => { double u = (a + .5 - x) / r, v = (b + .5 - y) / r / flat, k = v + u * tilt; return k < -.28 ? m[^1] : u * .8 + v * .5 > .42 ? m[0] : m[m.Length / 2]; });
    }
    internal static void Cable(PixelCanvas c, double x0, double y0, double x1, double y1, double sag, int th, Rgba q, Rgba lit)
    {
        int n = (int)Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) + 2; for (int s = 0; s <= n; s++) { double t = s / (double)n; int x = (int)(x0 + (x1 - x0) * t), y = (int)(y0 + (y1 - y0) * t + 4 * t * (1 - t) * sag); c.Rect(x, y, th, th, q); c.Set(x, y, lit); }
    }
    internal static PixelCanvas Crisp(PixelCanvas s, double keep, Rgba to) { var o = new PixelCanvas(s.Width, s.Height); for (int i = 0; i < s.Px.Length; i++) if (s.Px[i].A > 0) o.Px[i] = Rgba.Lerp(to, s.Px[i].WithAlpha(255), keep).WithAlpha(s.Px[i].A); return o; }
    internal static PixelCanvas Cut(PixelCanvas s, int x0, int y0, int w, int h) { var o = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = s.Get(x0 + x, y0 + y); return o; }
    /// <summary>A finished picture of a place. frame counts from the left in a strip.</summary>
    internal static PixelCanvas Art(string root, string place, string file, int frames = 1, int frame = 0) { var s = Sheet.PngRead(Path.Combine(root, "Assets", "Art", "Environments", place, file)); int w = s.Width / frames; return Cut(s, frame * w, 0, w, s.Height); }
    internal static void Blot(PixelCanvas c, PixelCanvas s, double cx, int foot, bool flip = false) => Three(o => c.Blit(s, (int)(o + cx - s.Width / 2.0), foot - s.Height, flip));
    /// <summary>Drags colors sideways so that shapes read as speed. Wraps over the tile.</summary>
    internal static PixelCanvas Drag(PixelCanvas p, int reach, int y0, int y1)
    {
        var s = new PixelCanvas(p.Width, p.Height); for (int y = y0; y < y1; y++) for (int x = 0; x < p.Width; x++)
        {
            double r = 0, g = 0, b = 0; int n = 0, all = 0; for (int k = -reach; k <= reach; k += 2) { all++; int a = x + k; if (a < 0) a += W; if (a >= p.Width) a -= W; var q = p.Get(a, y); if (q.A == 0) continue; r += q.R; g += q.G; b += q.B; n++; }
            if (n > 0) s.Px[y * p.Width + x] = new((byte)(r / n), (byte)(g / n), (byte)(b / n), (byte)(255 * Math.Ceiling(n / (double)all * 5) / 5));
        }
        return s;
    }
    internal static PixelCanvas DebrisStrip(params Action<PixelCanvas>[] draw) => PixelCanvas.Strip(draw.Select(d => { var c = new PixelCanvas(48, 48); d(c); c.Outline(C("0A090B")); return c; }).ToArray());

    // ---------- contract ----------
    internal sealed record Set(string Id, PixelCanvas Tunnel, PixelCanvas Left, PixelCanvas Right, PixelCanvas Debris, PixelCanvas Vehicle = null);
    static double Lum(Rgba q) => q.R * .299 + q.G * .587 + q.B * .114;

    internal static void Finish(string root, string prev, Set s, string place, string next, string boss, int bossW, bool left)
    {
        Check(s); foreach (var (f, c) in new[] { ("tunnel.png", s.Tunnel), ("left.png", s.Left), ("right.png", s.Right), ("debris.png", s.Debris), ("vehicle.png", s.Vehicle) }) if (c != null) Passages.Save(root, s.Id, f, c);
        PassageTunnelsReview.Shots(root, prev, s, place, next, boss, bossW, left);
    }
    static void Check(Set s)
    {
        void Must(bool ok, string what) { if (!ok) throw new Exception($"{s.Id}: {what}"); } var t = s.Tunnel;
        Must(t.Width == W && t.Height == H, "tunnel size"); Must(t.Px.All(p => p.A == 255), "tunnel is not opaque"); foreach (var e in new[] { s.Left, s.Right }) Must(e.Width == EndW && e.Height == H, "end size"); Must(s.Debris.Width == 288 && s.Debris.Height == 48, "debris size");
        // no visible jump where the tile meets itself: the step there is not larger than steps elsewhere
        double Step(int a, int b) => Enumerable.Range(0, H).Average(y => Math.Abs(Lum(t.Get(a, y)) - Lum(t.Get(b, y)))); double seam = Step(W - 1, 0); var steps = Enumerable.Range(1, W - 1).Select(x => Step(x - 1, x)).OrderBy(v => v).ToArray(); Must(seam <= steps[(int)(steps.Length * .97)], $"seam step {seam:0.0}");
        for (int y = 0; y < H; y++)
        {   // the ends continue the tunnel: their inner columns are the tunnel's own next columns
            for (int k = 0; k < 4; k++) { Must(s.Right.Get(k, y) == t.Get(k, y), "right end does not continue the tunnel"); Must(s.Left.Get(EndW - 1 - k, y) == t.Get(W - 1 - k, y), "left end does not continue the tunnel"); }
            for (int k = 0; k < 24; k++) Must(s.Right.Get(k, y).A == 255 && s.Left.Get(EndW - 1 - k, y).A == 255, "end is not opaque on the tunnel side"); Must(s.Right.Get(EndW - 1, y).A == 0 && s.Left.Get(0, y).A == 0, "end is not torn");
        }
        double line = Enumerable.Range(0, W).Min(x => Lum(t.Get(x, Floor)) - Lum(t.Get(x, Floor - 1))); Must(line > 24, $"floor line too weak ({line:0})");
        for (int k = 0; k < 6; k++) { int n = 0, edge = 0; for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) if (s.Debris.Get(k * 48 + x, y).A > 0) { n++; if (x is 0 or 47 || y is 0 or 47) edge++; } Must(n > 120 && edge == 0, $"debris {k}: {n} px, {edge} at the frame"); }
        string car = ""; if (s.Vehicle is { } v)
        {
            Must(v.Width == CarW * 4 && v.Height == CarH, "vehicle size"); int min = 9999; for (int f = 0; f < 4; f++) { int flat = 0; for (int x = 0; x < CarW; x++) { bool top = v.Get(f * CarW + x, Deck).A == 255; bool free = Enumerable.Range(0, Deck).All(y => v.Get(f * CarW + x, y).A < 128); if (x is >= 72 and < CarW - 72) Must(top && free, $"vehicle frame {f}, column {x}: top is not flat at {Deck}"); if (top && free) flat++; } min = Math.Min(min, flat); Must(Enumerable.Range(0, CarW * CarH).Any(i => v.Get(f * CarW + i % CarW, i / CarW) != v.Get((f + 1) % 4 * CarW + i % CarW, i / CarW)), "vehicle does not move"); } car = $", flat top {min} px in every frame";
        }
        foreach (var c in new[] { t, s.Left, s.Right, s.Debris, s.Vehicle }) if (c != null) Must(!c.Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36), "telegraph red");
        var lane = new List<double>(); for (int y = 190; y < Floor; y++) for (int x = 0; x < W; x += 3) lane.Add(Lum(t.Get(x, y))); double mean = lane.Average(), dev = Math.Sqrt(lane.Average(q => (q - mean) * (q - mean)));
        Console.WriteLine($"{s.Id}: seam {seam:0.0} (typical {steps[steps.Length / 2]:0.0}, most {steps[^1]:0.0}), floor line +{line:0}, lane brightness {mean:0} spread {dev:0} of 255{car}");
    }
}

/// <summary>Review pictures: old place, passage and new place in one strip at true scale, and views of the size of the screen.</summary>
static class PassageTunnelsReview
{
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Lazy<Location>> Made = new();
    static Location Place(string id) => Made.GetOrAdd(id, i => new Lazy<Location>(() =>
    {   // built into a scratch folder; the finished places are never touched
        string tmp = Path.Combine(Path.GetTempPath(), "passage_places"); return i switch { "metal_arena" => Arena.Build(tmp), "metal_chase" => Chase.Build(tmp), "metal_concert" => Stadium.Concert(tmp), "crow_undertow" => RustUndertow.Build(tmp), "crow_dock" => RustDock.Dock(tmp), "owl_nave" => EmoNave.Build(tmp), "owl_spire" => EmoSpire.Spire(tmp), "pop_floor" => PopFloor.Build(tmp), "pop_prism" => PopPrism.Build(tmp), "rap_cypher" => RapDojo.Cypher(tmp), "rap_train" => RapTrain.Build(tmp), "rap_ring" => RapRing.Ring(tmp), _ => throw new Exception(i) };
    })).Value;

    static PixelCanvas Actor(string root, string file, int w, int frame) { var s = Sheet.PngRead(Path.Combine(root, "Assets", "Art", "Characters", file)); return PassageTunnels.Cut(s, w * frame, 0, w, s.Height); }

    public static void Shots(string root, string prev, PassageTunnels.Set s, string place, string next, string boss, int bw, bool left)
    {
        const int M = 640, Cy = 24;   // the camera sees 360 of the 384 rows; the lower ones
        var run = Actor(root, "funky/funky_run.png", 192, 2); var stand = Actor(root, "funky/funky_idle.png", 192, 0); var foe = Actor(root, boss, bw, 2);
        PixelCanvas View(string id, bool leftEnd) { var l = Place(id); PixelCanvas m; lock (l) { var keep = l.Doc.props.ToList(); l.Doc.props.RemoveAll(p => p.id == (leftEnd ? "wall_left" : "wall_right") || p.id is "wall_glow" or "pass_train"); m = l.Mock(leftEnd ? 10 : l.Doc.widthUnits - 10, 3.625, 20, (_, _, _) => { }); l.Doc.props.Clear(); l.Doc.props.AddRange(keep); } return m; }
        // left to right in the world
        string a = left ? next : place, b = left ? place : next; int x1 = M - 150, x2 = x1 + 160, x3 = x2 + PassageTunnels.W, wide = x3 + 10 + M; var c = new PixelCanvas(wide, 360);
        c.Blit(View(a, false), 0, 0); c.Blit(View(b, true), x3 + 10, 0); c.Blit(s.Left, x1, -Cy); c.Blit(s.Tunnel, x2, -Cy); c.Blit(s.Right, x3, -Cy);
        void Car(PixelCanvas o, int x, int frame) { if (s.Vehicle != null) o.Blit(PassageTunnels.Cut(s.Vehicle, frame * PassageTunnels.CarW, 0, PassageTunnels.CarW, PassageTunnels.CarH), x - PassageTunnels.CarW / 2, PassageTunnels.Floor - PassageTunnels.Deck - Cy); }
        void Who(PixelCanvas o, PixelCanvas p, int x, bool flip) => o.Blit(p, x - p.Width / 2, PassageTunnels.Floor - Cy - p.Height + 8, flip);
        var bare = PassageTunnels.Cut(c, 0, 0, wide, 360); int mid = x2 + 700; Car(c, mid, 0); Who(c, s.Vehicle == null ? run : stand, mid - 110, left && s.Vehicle == null); Who(c, foe, mid + 120, true); Who(c, run, x1 - 120, left); Who(c, run, x3 + 260, left); Who(c, foe, x3 + 430, true);
        int half = wide / 2; PassageTunnels.Cut(c, 0, 0, half, 360).SavePng(Path.Combine(prev, $"passage_{s.Id}_strip_a.png")); PassageTunnels.Cut(c, half, 0, wide - half, 360).SavePng(Path.Combine(prev, $"passage_{s.Id}_strip_b.png"));
        void Screen(string tag, int x, int frame) { var o = PassageTunnels.Cut(bare, Math.Clamp(x, 0, wide - 640), 0, 640, 360); if (tag != "_in" && tag != "_out" || s.Vehicle != null) Car(o, 320, frame); Who(o, s.Vehicle == null ? run : stand, 220, left && s.Vehicle == null); Who(o, foe, 460, true); for (int k = 0; k < 6; k++) o.Blit(PassageTunnels.Cut(s.Debris, k * 48, 0, 48, 48), 40 + k * 98, 60 + k * 37 % 110); o.Upscale(2).SavePng(Path.Combine(prev, $"passage_{s.Id}{tag}.png")); }
        Screen("_in", left ? x3 - 240 : x1 - 240, 1); Screen("", x2 + 380, 2); Screen("_out", left ? x1 - 240 : x3 - 240, 3);
        if (s.Vehicle != null) { var v = new PixelCanvas(768, 4 * 150); v.Fill(Rgba.Hex("2A3038")); for (int f = 0; f < 4; f++) v.Blit(PassageTunnels.Cut(s.Vehicle, f * 768, 0, 768, 148), 0, f * 150); v.SavePng(Path.Combine(prev, $"passage_{s.Id}_vehicle.png")); }
        var d = new PixelCanvas(288, 48); d.Fill(Rgba.Hex("2A2A36")); d.Blit(s.Debris, 0, 0); d.Upscale(4).SavePng(Path.Combine(prev, $"passage_{s.Id}_debris.png"));
    }
}

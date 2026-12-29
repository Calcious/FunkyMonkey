using ForgeCore;
namespace EnvironmentForge;

/// <summary>Renders the five Synth Hawk places, their review shots and their contract checks.</summary>
public static class NeonRun
{
    static readonly (string id, Func<string, Location> make)[] Places = { ("hawk_lounge", NeonLounge.Build), ("hawk_roof", NeonRoof.Build), ("hawk_lift", NeonLift.Build), ("hawk_spire", NeonSpire.Spire), ("hawk_overload", NeonSpire.Overload) };

    /// <summary>only: place ids to render, empty for all five.</summary>
    public static void All(string root, string prev, params string[] only)
    {
        var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>();
        Parallel.ForEach(Places.Where(p => only.Length == 0 || only.Contains(p.id)), p => { var l = p.make(root); made[p.id] = l; l.Check(); Shots(root, prev, l); });
        foreach (var (id, l) in made) foreach (string f in l.Files) foreach (var q in l.Art(f).Px)
            if (q.A > 0 && q.R > 235 && Math.Abs(q.G - 0x3B) < 28 && Math.Abs(q.B - 0x30) < 28) throw new Exception($"{id}/{f} uses the telegraph red");
        if (made.TryGetValue("hawk_spire", out var a) && made.TryGetValue("hawk_overload", out var b))
        {
            string Stage(Location l) => System.Text.Json.JsonSerializer.Serialize(new { l.Doc.widthUnits, l.Doc.platforms, l.Doc.spawns, l.Doc.cameraBounds }); if (Stage(a) != Stage(b)) throw new Exception("hawk_spire and hawk_overload must share platforms and spawns");
        }
        foreach (var l in made.Values) foreach (var y in l.Doc.layers.Where(y => y.tileHeight > 0)) Seam(prev, l, y);
    }

    /// <summary>The wrap row must differ from its neighbours no more than ordinary rows do. Also saves the wrap area for the eye.</summary>
    static void Seam(string prev, Location l, LayerDef y)
    {
        var c = l.Art(y.file); if (c.Height < 720 || y.tileHeight * 32 != c.Height) throw new Exception($"{y.file}: tile must be at least 22.5 units and match tileHeight");
        double Diff(int a, int b) { double s = 0; for (int x = 0; x < c.Width; x++) { var p = c.Get(x, a); var q = c.Get(x, b); s += Math.Abs(p.R * p.A - q.R * q.A) / 255.0 + Math.Abs(p.G * p.A - q.G * q.A) / 255.0 + Math.Abs(p.B * p.A - q.B * q.A) / 255.0 + Math.Abs(p.A - q.A); } return s / c.Width; }
        // Every facade pattern is built from 6, 12 and 16 row steps, so the fair comparison is the other 12 row steps in the tile.
        var same = Enumerable.Range(1, c.Height / 12 - 1).Select(k => Diff(k * 12 - 1, k * 12)).OrderBy(d => d).ToArray(); double seam = Diff(c.Height - 1, 0), mid = same[same.Length / 2], most = same[^1];
        Console.WriteLine($"seam {y.file}: wrap {seam:0.0}, same step elsewhere: median {mid:0.0}, highest {most:0.0}"); if (seam > most) throw new Exception($"{y.file}: visible vertical seam");
        var o = new PixelCanvas(c.Width, 360); o.Fill(Rgba.Hex("2A2A36")); o.Blit(c, 0, 180 - c.Height); o.Blit(c, 0, 180); o.SavePng(Path.Combine(prev, $"seam_{y.id}.png"));
    }

    static void Shots(string root, string prev, Location l)
    {
        var goat = Actor(root, "goat/goat_idle.png", 160, 2); var hawk = Actor(root, "hawk/hawk_idle.png", 192, 2); var funky = Actor(root, "funky/funky_idle.png", 192, 0); var run = Actor(root, "funky/funky_run.png", 192, 2);
        void Shot(string tag, double cx, double cy, int tick, double fx, double fy, double gx, double gy = 0, int gate = -1, bool lines = false)
        {
            var m = l.Mock(cx, cy, tick, (s, X, Y) =>
            {
                var boss = lines && hawk != null ? hawk : goat; void Put(PixelCanvas a, double x, double y, bool flip) => s.Blit(a, X(x) - a.Width / 2, Y(y) - a.Height + 8, flip); if (gx > -50) Put(boss, gx, gy, gx > fx); Put(fy > 0 ? funky : run, fx, fy, gx < fx && gx > -50);
                if (lines) { s.Rect(X(fx + 3), 0, 1, 360, Neon.Cyan); s.Rect(0, Y(1.4), 640, 1, Neon.Cyan); StandIn.Telegraph(s, X(fx - 4), Y(0), 90); }
            }, p => gate >= 0 && !p.autoplay && p.frames > 1 ? gate : null);
            string n = Path.Combine(prev, l.Doc.id + tag); m.SavePng(n + ".png"); m.Upscale(2).SavePng(n + "@2x.png");
        }
        string env = Path.Combine(root, "Assets", "Art", "Environments", l.Doc.id);
        void Rows(string tag, params (string, int, int)[] r) => Sheet.Save(env, Path.Combine(prev, $"sheet_{l.Doc.id}{tag}.png"), r);
        switch (l.Doc.id)
        {
            case "hawk_lounge": Shot("", 12, 3.625, 20, 9, 0, 13); Shot("_left", 10, 3.625, 40, 5.6, 0, -99); Shot("_right", 14, 3.625, 50, 15, 0, -99, gate: 11); Rows("", ("arena_gate.png", 12, 12), ("arena_gate_idle.png", 8, 8), ("synth_stack.png", 8, 8), ("holo_table.png", 8, 8), ("neon_wing.png", 6, 12)); break;
            case "hawk_roof": Shot("", 14, 3.625, 20, 11, 0, 17); Shot("_left", 10, 3.625, 40, 5, 2.6, 9); Shot("_right", 18, 3.625, 70, 15, 0, 21.5, 2.6); Shot("_high", 14, 4.375, 90, 13, 5, 18, lines: true); Rows("", ("board_a.png", 4, 12), ("board_b.png", 4, 12)); break;
            case "hawk_lift": Shot("", 10, 3.625, 20, 7, 0, 13); Shot("_b", 10, 3.625, 47, 9.5, 2.8, 15); Shot("_c", 10, 4.375, 83, 5, 0, 15, lines: true); break;
            default: Shot("", 15, 3.625, 20, 11, 0, 19); Shot("_left", 10, 3.625, 40, 5, 2.5, 13); Shot("_right", 20, 3.625, 70, 17, 0, 23); Shot("_high", 15, 4.375, 100, 14, 5, 18, lines: true); Rows("", ("hologram.png", 4, 8), ("drones_1.png", 4, 8), ("drones_3.png", 4, 8), ("screen_a.png", 4, 8)); break;
        }
    }

    static PixelCanvas Actor(string root, string file, int w, int frame)
    {
        string p = Path.Combine(root, "Assets", "Art", "Characters", file); if (!File.Exists(p)) return null; var s = Sheet.PngRead(p); var o = new PixelCanvas(w, s.Height);
        for (int y = 0; y < s.Height; y++) for (int x = 0; x < w; x++) o.Set(x, y, s.Get(frame * w + x, y)); return o;
    }
}

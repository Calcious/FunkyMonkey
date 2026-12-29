using ForgeCore;
namespace EnvironmentForge;

/// <summary>Renders the six Kurt Crowbain places, their review shots and their contract checks.</summary>
public static class RustRun
{
    static readonly (string id, Func<string, Location> make)[] Places = { ("crow_lounge", RustLounge.Build), ("crow_haven", RustHaven.Haven), ("crow_drained", RustHaven.Drained), ("crow_undertow", RustUndertow.Build), ("crow_dock", RustDock.Dock), ("crow_encore", RustDock.Encore) };

    /// <summary>only: place ids to render, empty for all six.</summary>
    public static void All(string root, string prev, params string[] only)
    {
        var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>();
        Parallel.ForEach(Places.Where(p => only.Length == 0 || only.Contains(p.id)), p => { var l = p.make(root); made[p.id] = l; l.Check(); Shots(root, prev, l); });
        foreach (var (id, l) in made) foreach (string f in l.Files) foreach (var q in l.Art(f).Px) if (q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36) throw new Exception($"{id}/{f} uses the telegraph red");
        Same("crow_haven", "crow_drained"); Same("crow_dock", "crow_encore");
        void Same(string p, string q)
        {
            if (!made.TryGetValue(p, out var a) || !made.TryGetValue(q, out var b)) return; string Stage(Location l) => System.Text.Json.JsonSerializer.Serialize(new { l.Doc.widthUnits, l.Doc.platforms, l.Doc.spawns, l.Doc.cameraBounds }); if (Stage(a) != Stage(b)) throw new Exception($"{p} and {q} must share platforms and spawns");
        }
        if (made.TryGetValue("crow_drained", out var grey)) foreach (string f in grey.Files) if (grey.Art(f).Px.Any(q => q.A > 0 && Math.Max(q.R, Math.Max(q.G, q.B)) - Math.Min(q.R, Math.Min(q.G, q.B)) > 3)) throw new Exception($"crow_drained/{f} still has color");
    }

    static void Shots(string root, string prev, Location l)
    {
        var goat = Actor(root, "goat/goat_idle.png", 160, 2); var hawk = Actor(root, "crow/crow_idle.png", 192, 2) ?? Actor(root, "hawk/hawk_idle.png", 192, 2); var funky = Actor(root, "funky/funky_idle.png", 192, 0); var run = Actor(root, "funky/funky_run.png", 192, 2);
        void Shot(string tag, double cx, double cy, int tick, double fx, double fy, double gx, double gy = 0, int gate = -1, bool bird = false, string hide = null)
        {
            var hidden = l.Doc.platforms.Where(p => p.id == hide).ToList(); foreach (var h in hidden) l.Doc.platforms.Remove(h);
            var m = l.Mock(cx, cy, tick, (s, X, Y) => { void Put(PixelCanvas a, double x, double y, bool flip) { if (a != null) s.Blit(a, X(x) - a.Width / 2, Y(y) - a.Height + 8, flip); } if (gx > -50) Put(bird ? hawk : goat, gx, gy, gx > fx); Put(fy > 0 ? funky : run, fx, fy, gx < fx && gx > -50); }, p => gate >= 0 && !p.autoplay && p.frames > 1 ? gate : null);
            l.Doc.platforms.AddRange(hidden); string n = Path.Combine(prev, l.Doc.id + tag); m.SavePng(n + ".png"); m.Upscale(2).SavePng(n + "@2x.png");
        }
        string env = Path.Combine(root, "Assets", "Art", "Environments", l.Doc.id); void Rows(string tag, params (string, int, int)[] r) => Sheet.Save(env, Path.Combine(prev, $"sheet_{l.Doc.id}{tag}.png"), r);
        switch (l.Doc.id)
        {
            case "crow_lounge": Shot("", 12, 3.625, 20, 9, 0, 14.5); Shot("_left", 10, 3.625, 40, 5.6, 0, -99); Shot("_right", 14, 3.625, 50, 15, 0, -99, gate: 11); Rows("", ("arena_gate.png", 12, 12), ("arena_gate_idle.png", 8, 8), ("television.png", 6, 12), ("amp.png", 6, 8)); break;
            case "crow_haven": case "crow_drained": Shot("", 14, 3.625, 20, 11, 0, 17); Shot("_left", 10, 3.625, 40, 5, 2.4, 9, bird: true); Shot("_right", 18, 3.625, 70, 15, 0, 22.5, 2.4); Shot("_high", 14, 4.375, 95, 9, 0, 14, 4.9, bird: true); break;
            case "crow_undertow": Shot("", 12, 3.625, 20, 8.6, 0, 15); Shot("_left", 10, 3.625, 40, 5, 2.7, 10, bird: true); Shot("_right", 14, 4.375, 70, 12, 2.7, 19); Shot("_fallen", 12, 3.625, 90, 7, 0, 16, bird: true, hide: "beam_middle"); break;
            default: Shot("", 15, 3.625, 20, 11, 0, 19); Shot("_left", 10, 3.625, 40, 5, 2.5, 13, bird: true); Shot("_right", 20, 3.625, 70, 17, 0, 23); Shot("_high", 15, 4.375, 100, 14, 5, 18, bird: true); break;
        }
    }

    static PixelCanvas Actor(string root, string file, int w, int frame)
    {
        string p = Path.Combine(root, "Assets", "Art", "Characters", file); if (!File.Exists(p)) return null; var s = Sheet.PngRead(p); var o = new PixelCanvas(w, s.Height); for (int y = 0; y < s.Height; y++) for (int x = 0; x < w; x++) o.Set(x, y, s.Get(frame * w + x, y)); return o;
    }
}

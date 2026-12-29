using ForgeCore;
namespace EnvironmentForge;

/// <summary>Renders the six Bass Peacock places, their review shots and their contract checks.</summary>
public static class DubRun
{
    static readonly (string id, Func<string, Location> make)[] Places = { ("dub_lounge", DubLounge.Build), ("dub_pavilion", DubPavilion.Pavilion), ("dub_blackout", DubPavilion.Blackout), ("dub_mirrors", DubMirrors.Build), ("dub_festival", DubFestival.Festival), ("dub_headline", DubFestival.Headline) };

    /// <summary>only: place ids to render, empty for all six.</summary>
    public static void All(string root, string prev, params string[] only)
    {
        var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>();
        Parallel.ForEach(Places.Where(p => only.Length == 0 || only.Contains(p.id)), p => { var l = p.make(root); made[p.id] = l; l.Check(); Shots(root, prev, l); });
        foreach (var (id, l) in made)
        {
            foreach (string f in l.Files) foreach (var q in l.Art(f).Px) if (q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36) throw new Exception($"{id}/{f} uses the telegraph red");
            foreach (var p in l.Doc.props.Where(p => p.id.StartsWith("pad_"))) if (p.frames != 4 || p.width != 3 || p.height != .75 || p.y != 0 || p.loop || p.autoplay || p.pivot != "bottom-center") throw new Exception($"{id}/{p.id} breaks the bass pad contract");
        }
        Same("dub_pavilion", "dub_blackout"); Same("dub_festival", "dub_headline");
        void Same(string p, string q)
        {
            if (!made.TryGetValue(p, out var a) || !made.TryGetValue(q, out var b)) return; string Stage(Location l) => System.Text.Json.JsonSerializer.Serialize(new { l.Doc.widthUnits, l.Doc.platforms, l.Doc.spawns, l.Doc.cameraBounds, pads = l.Doc.props.Where(z => z.id.StartsWith("pad_")) }); if (Stage(a) != Stage(b)) throw new Exception($"{p} and {q} must share platforms, spawns and pads");
        }
    }

    static void Shots(string root, string prev, Location l)
    {
        var goat = Actor(root, "goat/goat_idle.png", 160, 2); var hawk = Actor(root, "hawk/hawk_idle.png", 192, 2); var crow = Actor(root, "crow/crow_idle.png", 192, 2); var dub = Actor(root, "dub/dub_idle.png", 256, 0); var funky = Actor(root, "funky/funky_idle.png", 192, 0); var run = Actor(root, "funky/funky_run.png", 192, 2);
        void Shot(string tag, double cx, double cy, int tick, double fx, double fy, PixelCanvas boss, double gx = -99, double gy = 0, int gate = -1, bool bare = false)
        {
            var m = l.Mock(cx, cy, tick, (s, X, Y) => { void Put(PixelCanvas a, double x, double y, bool flip) { if (a != null) s.Blit(a, X(x) - a.Width / 2, Y(y) - a.Height + 8, flip); } if (bare) return; if (gx > -50) Put(boss, gx, gy, gx > fx); Put(fy > 0 ? funky : run, fx, fy, gx < fx && gx > -50); }, p => gate >= 0 && !p.autoplay && p.frames > 1 ? Math.Min(gate, p.frames - 1) : null);
            string n = Path.Combine(prev, l.Doc.id + tag); m.SavePng(n + ".png"); m.Upscale(2).SavePng(n + "@2x.png");
        }
        string env = Path.Combine(root, "Assets", "Art", "Environments", l.Doc.id); void Rows(string tag, params (string, int, int)[] r) => Sheet.Save(env, Path.Combine(prev, $"sheet_{l.Doc.id}{tag}.png"), r);
        switch (l.Doc.id)
        {
            case "dub_lounge": Shot("", 12, 3.625, 20, 9, 0, goat, 15); Shot("_left", 10, 3.625, 100, 5.8, 0, null); Shot("_right", 14, 3.625, 50, 15.4, 0, null, gate: 11); Rows("", ("arena_gate.png", 12, 12), ("arena_gate_idle.png", 8, 8), ("pad.png", 4, 4), ("decks.png", 6, 16)); break;
            case "dub_pavilion": case "dub_blackout": Shot("", 14, 3.625, 20, 11, 0, goat, 17); Shot("_left", 10, 3.625, 40, 5, 2.5, crow, 9); Shot("_right", 18, 3.625, 70, 15, 0, hawk, 22.5, 2.5); Shot("_high", 14, 4.375, 95, 9, 0, dub ?? hawk, 14, 4.9); break;
            case "dub_mirrors": Shot("", 12, 3.625, 20, 8.6, 0, goat, 16); Shot("_left", 10, 3.625, 40, 5, 2.7, crow, 10); Shot("_right", 14, 4.375, 70, 12, 0, dub ?? hawk, 17, 0); break;
            default: Shot("", 15, 3.625, 20, 11.8, 0, goat, 18.2); Shot("_left", 10, 3.625, 40, 5, 2.6, crow, 13); Shot("_right", 20, 3.625, 70, 17, 0, dub ?? hawk, 23); Shot("_high", 15, 4.375, 100, 14, 5.6, hawk, 18); Rows("", ("crowd_3.png", 4, 8), ("pad.png", 4, 4)); break;
        }
    }

    static PixelCanvas Actor(string root, string file, int w, int frame)
    {
        string p = Path.Combine(root, "Assets", "Art", "Characters", file); if (!File.Exists(p)) return null; try { var s = Sheet.PngRead(p); if (s.Width < w * (frame + 1)) return null; var o = new PixelCanvas(w, s.Height); for (int y = 0; y < s.Height; y++) for (int x = 0; x < w; x++) o.Set(x, y, s.Get(frame * w + x, y)); return o; } catch (IOException) { return null; }
    }
}

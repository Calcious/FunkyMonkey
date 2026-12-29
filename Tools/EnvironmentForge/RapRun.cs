using ForgeCore;
namespace EnvironmentForge;

/// <summary>Renders the six MC Bamboo places, their review shots and their contract checks.</summary>
public static class RapRun
{
    static readonly (string id, Func<string, Location> make)[] Places = { ("rap_alley", RapAlley.Build), ("rap_dojo", RapDojo.Dojo), ("rap_cypher", RapDojo.Cypher), ("rap_train", RapTrain.Build), ("rap_ring", RapRing.Ring), ("rap_final", RapRing.Final) };

    /// <summary>only: place ids to render, empty for all six.</summary>
    public static void All(string root, string prev, params string[] only)
    {
        var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>();
        Parallel.ForEach(Places.Where(p => only.Length == 0 || only.Contains(p.id)), p => { var l = p.make(root); made[p.id] = l; l.Check(); Shots(root, prev, l); });
        foreach (var (id, l) in made)
        {
            foreach (string f in l.Files) foreach (var q in l.Art(f).Px) if (q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36) throw new Exception($"{id}/{f} uses the telegraph red");
            foreach (var p in l.Doc.props.Where(p => p.id == "wall_glow")) if (p.frames != 1 || p.loop) throw new Exception($"{id}: wall_glow must be one still picture");
            foreach (var p in l.Doc.props.Where(p => p.id == "pass_train")) if (p.frames != 1 || p.pivot != "bottom-left" || p.width < 25 || p.parallax != 0) throw new Exception($"{id}: pass_train breaks its contract");
        }
        Same("rap_dojo", "rap_cypher"); Same("rap_ring", "rap_final");
        void Same(string p, string q)
        {
            if (!made.TryGetValue(p, out var a) || !made.TryGetValue(q, out var b)) return; string Stage(Location l) => System.Text.Json.JsonSerializer.Serialize(new { l.Doc.widthUnits, l.Doc.platforms, l.Doc.spawns, l.Doc.cameraBounds }); if (Stage(a) != Stage(b)) throw new Exception($"{p} and {q} must share platforms and spawns");
        }
    }

    static void Shots(string root, string prev, Location l)
    {
        var goat = Actor(root, "goat/goat_idle.png", 160, 2); var crow = Actor(root, "crow/crow_idle.png", 192, 2); var boss = Actor(root, "rap/rap_idle.png", 256, 0) ?? goat; var funky = Actor(root, "funky/funky_idle.png", 192, 0); var run = Actor(root, "funky/funky_run.png", 192, 2);
        void Shot(string tag, double cx, double cy, int tick, double fx, double fy, PixelCanvas who = null, double gx = -99, double gy = 0, Func<PropDef, int?> frame = null, params string[] hide)
        {
            var kept = l.Doc.props.ToList(); for (int i = 0; i < l.Doc.props.Count; i++) if (l.Doc.props[i].id == "pass_train") l.Doc.props[i] = l.Doc.props[i] with { x = cx - 13 }; l.Doc.props.RemoveAll(p => hide != null && hide.Contains(p.id));
            var m = l.Mock(cx, cy, tick, (s, X, Y) => { void Put(PixelCanvas a, double x, double y, bool flip) { if (a != null) s.Blit(a, X(x) - a.Width / 2, Y(y) - a.Height + 8, flip); } if (gx > -50) Put(who, gx, gy, gx > fx); if (fx > -50) Put(fy > 0 ? funky : run, fx, fy, gx < fx && gx > -50); }, frame);
            l.Doc.props.Clear(); l.Doc.props.AddRange(kept); string n = Path.Combine(prev, l.Doc.id + tag); m.SavePng(n + ".png"); m.Upscale(2).SavePng(n + "@2x.png");
        }
        string env = Path.Combine(root, "Assets", "Art", "Environments", l.Doc.id); void Rows(string tag, params (string, int, int)[] r) => Sheet.Save(env, Path.Combine(prev, $"sheet_{l.Doc.id}{tag}.png"), r);
        double mid = l.Doc.widthUnits / 2, end = l.Doc.widthUnits - 10; string[] off = { "wall_glow", "pass_train" };
        switch (l.Doc.id)
        {
            case "rap_dojo": case "rap_cypher":
                Shot("", mid, 3.625, 20, 10.4, 0, boss, 17.4, 0, null, off); Shot("_left", 10, 3.625, 45, 5, 2.6, boss, 11.4, 0, null, off); Shot("_right", end, 3.625, 70, 15, 0, boss, 22, 0, null, off); Shot("_high", mid, 4.375, 95, 9, 0, boss, 14, 5, null, "wall_glow"); Shot("_glow", 11, 3.625, 33, 9, 0, boss, 14.8, 0, null, "pass_train"); break;
            case "rap_train": Shot("", mid, 3.625, 20, 9, 0, boss, 16); Shot("_left", 10, 3.625, 77, 6, 0, boss, 12); Shot("_right", end, 3.625, 160, 12, 0, boss, 18.6); Shot("_high", mid, 4.375, 235, 8, 0, boss, 15); Shot("_seam_city", mid, 3.625, 1020, 8, 0, boss, 15); Shot("_seam_track", mid, 3.625, 128, 8, 0, boss, 15); Rows("", ("banner_gold.png", 8, 8), ("smoke.png", 6, 12), ("sparks.png", 6, 12)); break;
            case "rap_ring": case "rap_final": Shot("", mid, 3.625, 20, 11.6, 0, boss, 18.4, 0, null, l.Doc.id == "rap_ring" ? off : null); Shot("_left", 10, 3.625, 45, 5, 2.6, boss, 12.4, 0, null, l.Doc.id == "rap_ring" ? off : null); Shot("_right", end, 3.625, 70, 16, 0, boss, 22, 0, null, l.Doc.id == "rap_ring" ? off : null); Shot("_high", mid, 4.375, 95, 13, 5.4, boss, 18); Rows("", ("crowd_3.png", 4, 8), ("mural.png", 4, l.Doc.id == "rap_ring" ? 8 : 12)); if (l.Doc.id == "rap_final") Rows("_fx", ("spray.png", 12, 24), ("wire_sparks.png", 16, 32), ("paint_flow_a.png", 2, 12)); break;
            case "rap_alley": Shot("", 12, 3.625, 20, 9, 1.5, boss, 15.4); Shot("_left", 10, 3.625, 100, 5.8, 0); Shot("_right", 14, 3.625, 50, 16.6, 0, frame: p => p.id == "arena" ? 11 : null); Rows("", ("arena_gate.png", 12, 12), ("arena_gate_idle.png", 8, 8), ("boombox.png", 8, 16)); break;
        }
    }

    static PixelCanvas Actor(string root, string file, int w, int frame)
    {
        string p = Path.Combine(root, "Assets", "Art", "Characters", file); if (!File.Exists(p)) return null; try { var s = Sheet.PngRead(p); if (s.Width < w * (frame + 1)) return null; var o = new PixelCanvas(w, s.Height); for (int y = 0; y < s.Height; y++) for (int x = 0; x < w; x++) o.Set(x, y, s.Get(frame * w + x, y)); return o; } catch (IOException) { return null; }
    }
}

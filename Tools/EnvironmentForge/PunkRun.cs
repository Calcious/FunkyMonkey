using ForgeCore;
namespace EnvironmentForge;

/// <summary>Renders the six Punk Rat places, their review shots and their contract checks.</summary>
public static class PunkRun
{
    static readonly (string id, Func<string, Location> make)[] Places = { ("punk_yard", PunkYard.Build), ("punk_ruins", PunkRuins.Ruins), ("punk_bins", PunkRuins.Dark), ("punk_sewer", PunkSewer.Build), ("punk_pit", PunkPit.Pit), ("punk_riot", PunkPit.Riot) };

    /// <summary>only: place ids to render, empty for all six.</summary>
    public static void All(string root, string prev, params string[] only)
    {
        var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>();
        Parallel.ForEach(Places.Where(p => only.Length == 0 || only.Contains(p.id)), p => { var l = p.make(root); made[p.id] = l; l.Check(); Shots(root, prev, l); });
        foreach (var (id, l) in made)
        {
            foreach (string f in l.Files) foreach (var q in l.Art(f).Px)
            {
                if (q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36) throw new Exception($"{id}/{f} uses the telegraph red");
                if (q.A > 0 && q.R > 190 && q.G < 90 && q.B is > 80 and < 190) throw new Exception($"{id}/{f} uses the pink of the rat and of Funky");
            }
            foreach (var p in l.Doc.props.Where(p => p.id == "wall_glow")) if (p.frames != 1 || p.loop) throw new Exception($"{id}: wall_glow must be one still picture");
            if (id != "punk_yard" && !new[] { "player", "boss", "bossStage", "gate", "exit" }.All(l.Doc.spawns.ContainsKey)) throw new Exception($"{id}: spawns are missing");
        }
        foreach (string id in new[] { "punk_ruins", "punk_pit", "punk_riot" }) if (made.TryGetValue(id, out var l) && l.Doc.props.All(p => p.id != "wall_glow")) throw new Exception($"{id}: wall_glow is missing");
        foreach (string id in new[] { "punk_ruins", "punk_bins" }) if (made.TryGetValue(id, out var l) && !l.Doc.props.Where(p => p.id.StartsWith("bin_")).Select(p => (p.x, p.y)).SequenceEqual(new[] { (4.0, 0.0), (9, 0), (14, 0), (19, 0), (24, 0) })) throw new Exception($"{id}: the bins have moved");
        if (made.TryGetValue("punk_sewer", out var sw))
        {
            var g = sw.Doc.props.Where(p => p.id.StartsWith("grate_")).Select(p => (double)p.x); var m = sw.Doc.props.Where(p => p.id.StartsWith("mouth_pipe_")).Select(p => Math.Round((double)p.y, 2)).OrderBy(y => y);
            if (sw.Doc.widthUnits != 26 || !g.SequenceEqual(new[] { 5, 10.5, 15.5, 21 }) || !m.SequenceEqual(new[] { .9, .9, 3.5, 3.5 })) throw new Exception("punk_sewer: grates or pipe mouths have moved");
        }
        Same("punk_ruins", "punk_bins"); Same("punk_pit", "punk_riot");
        void Same(string p, string q)
        {
            if (!made.TryGetValue(p, out var a) || !made.TryGetValue(q, out var b)) return; string Stage(Location l) => System.Text.Json.JsonSerializer.Serialize(new { l.Doc.widthUnits, l.Doc.platforms, l.Doc.spawns, l.Doc.cameraBounds }); if (Stage(a) != Stage(b)) throw new Exception($"{p} and {q} must share platforms and spawns");
        }
    }

    static void Shots(string root, string prev, Location l)
    {
        var funky = Actor(root, "funky/funky_idle.png", 192, 0); var run = Actor(root, "funky/funky_run.png", 192, 2); string id = l.Doc.id; double mid = l.Doc.widthUnits / 2, end = l.Doc.widthUnits - 10;
        void Shot(string tag, double cx, double cy, int tick, (double x, double y)[] rats, (double x, double y)[] monkeys, Func<PropDef, int?> frame = null, bool glow = false)
        {
            var kept = l.Doc.props.ToList(); if (!glow) l.Doc.props.RemoveAll(p => p.id == "wall_glow"); var m = l.Mock(cx, cy, tick, (s, X, Y) => { foreach (var (x, y) in rats) Rat(s, X(x), Y(y)); foreach (var (x, y) in monkeys) { var a = y > 0 ? funky : run; if (a != null) s.Blit(a, X(x) - a.Width / 2, Y(y) - a.Height + 8); } }, frame);
            l.Doc.props.Clear(); l.Doc.props.AddRange(kept); string n = Path.Combine(prev, id + tag); m.SavePng(n + ".png"); m.Upscale(2).SavePng(n + "@2x.png");
        }
        // one monkey and one rat on every platform, both on the floor
        var up = l.Doc.platforms.Where(p => p.collision == "oneway").ToArray(); var ur = up.Select(p => (p.x + p.width * .72, p.y)).ToArray(); var um = up.Select(p => (p.x + p.width * .3, p.y)).ToArray();
        Shot("", mid, 3.625, 20, new[] { (mid + 3.3, 0.0) }, new[] { (mid - 3.6, 0.0) }); Shot("_left", 10, 3.625, 45, ur.Append((11.4, 0)).ToArray(), um.Append((1.6, 0)).ToArray()); Shot("_right", end, 3.625, 70, ur.Append((end + 8, 0)).ToArray(), um.Append((end - 3, 0)).ToArray());
        Shot("_high", mid, 4.375, 95, new[] { (mid - 1.0, 0.0) }, new[] { (mid - 5, 0.0) }); if (l.Doc.props.Any(p => p.id == "wall_glow")) { Shot("_glow", mid, 3.625, 33, new[] { (mid + 5, 0.0) }, new[] { (mid - 2, 0.0) }, glow: true); Shot("_glow_left", 10, 3.625, 33, new[] { (9.0, 0.0) }, new[] { (6.0, 0.0) }, glow: true); }
        if (id == "punk_yard") Shot("_open", end, 3.625, 50, new (double, double)[0], new[] { (16.8, 0.0) }, p => p.id == "arena" ? 11 : null);
        Sheet.Save(Path.Combine(root, "Assets", "Art", "Environments", id), Path.Combine(prev, $"sheet_{id}.png"), l.Doc.props.Where(p => p.frames > 1).GroupBy(p => p.file).Select(g => (g.Key, Math.Min(8, g.First().frames), g.First().frames)).ToArray());
    }

    /// <summary>Stand-in of the boss: grey, 62 px to the top of the head, pink mohawk, purple vest. Never exported to Assets.</summary>
    static void Rat(PixelCanvas s, int x, int y)
    {
        Rgba C(string h) => Rgba.Hex(h); var c = new PixelCanvas(96, 96); Pt P(double a, double b) => new(a, b + 14); Pt last = P(36, 58); for (int k = 1; k < 9; k++) { Pt q = P(36 - k * 3.6, 58 + Math.Sin(k * .8) * 6 - k); c.Limb(last, q, 1.9, 1.6, C("B08A88")); last = q; }
        c.Limb(P(42, 54), P(36, 68), 4, 3, C("3D3D46")); c.Limb(P(36, 68), P(38, 79), 3, 3.4, C("5C5C6A")); c.Limb(P(52, 54), P(60, 66), 4, 3, C("3D3D46")); c.Limb(P(60, 66), P(57, 79), 3, 3.4, C("5C5C6A")); c.Limb(P(46, 54), P(52, 36), 8, 8, C("1A1A20")); c.Limb(P(48, 52), P(54, 38), 3, 3, C("A020F0")); c.Limb(P(48, 38), P(64, 48), 3, 2.4, C("7E7E8F")); c.Limb(P(64, 48), P(82, 40), 1.4, .8, C("C7C7D1"));
        c.Ellipse(P(56, 26), 9, 8, C("7E7E8F")); c.Limb(P(60, 28), P(72, 32), 5, 2, C("8E8E9E")); c.Ellipse(P(47, 20), 5, 5, C("7E7E8F")); c.Rect(60, 37, 3, 2, C("F0E68C")); for (int k = 0; k < 5; k++) c.Poly(new[] { P(46 + k * 3.4, 20 - k * .4), P(41 + k * 4.4, 2 + Math.Abs(k - 2) * 2), P(51 + k * 3.4, 19) }, C("FF2E7A")); c.Outline(C("0C0C10")); s.Blit(c, x - 50, y - 95, true);
    }
    static PixelCanvas Actor(string root, string file, int w, int frame)
    {
        string p = Path.Combine(root, "Assets", "Art", "Characters", file); if (!File.Exists(p)) return null; try { var s = Sheet.PngRead(p); if (s.Width < w * (frame + 1)) return null; var o = new PixelCanvas(w, s.Height); for (int y = 0; y < s.Height; y++) for (int x = 0; x < w; x++) o.Set(x, y, s.Get(frame * w + x, y)); return o; } catch (IOException) { return null; }
    }
}

using ForgeCore;
namespace EnvironmentForge;

/// <summary>Renders the six Emo Owl places, their review shots and their contract checks.</summary>
public static class EmoRun
{
    static readonly (string id, Func<string, Location> make)[] Places = { ("owl_attic", EmoAttic.Build), ("owl_roof", EmoRoof.Build), ("owl_belfry", EmoBelfry.Build), ("owl_nave", EmoNave.Build), ("owl_spire", EmoSpire.Spire), ("owl_eclipse", EmoSpire.Eclipse) };

    public static Dictionary<string, PointDef> Spawns(double player, double boss, double mid) => new() { ["player"] = new(player, 0), ["boss"] = new(boss, 0), ["bossStage"] = new(mid, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };

    /// <summary>only: place ids to render, empty for all six.</summary>
    public static void All(string root, string prev, params string[] only)
    {
        var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>();
        Parallel.ForEach(Places.Where(p => only.Length == 0 || only.Contains(p.id)), p => { var l = p.make(root); made[p.id] = l; l.Check(); Shots(root, prev, l); });
        // the bells are objects of the game; their picture belongs to the boss
        if (made.ContainsKey("owl_belfry")) { var bell = EmoBelfry.BellStrip(); if (bell.Width != 1024 || bell.Height != 128) throw new Exception("bell size"); bell.SavePng(Path.Combine(root, "Assets", "Art", "Characters", "owl", "fx", "owl_bell.png")); var show = new PixelCanvas(1024, 128); show.Fill(Rgba.Hex("4C5072")); show.Blit(bell, 0, 0); show.SavePng(Path.Combine(prev, "owl_bell.png")); }
        foreach (var (id, l) in made)
        {
            foreach (string f in l.Files) if (l.Art(f).Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 28 && Math.Abs(q.B - 0x30) < 28)) throw new Exception($"{id}/{f} uses the telegraph red");
            foreach (string s in id == "owl_attic" ? new[] { "player", "gate", "gateTrigger", "exit" } : new[] { "player", "boss", "bossStage", "gate", "exit" }) if (!l.Doc.spawns.ContainsKey(s)) throw new Exception($"{id}: spawn {s} is missing"); Lane(id, l);
        }
        void Must(string id, double w, params (string, double, double, double)[] want) { if (made.TryGetValue(id, out var l) && (l.Doc.widthUnits != w || want.Any(p => !l.Doc.platforms.Any(q => (q.id, q.x, q.width, q.y) == p)))) throw new Exception($"{id}: width or platforms differ from the design document"); }
        Must("owl_roof", 28, ("gargoyle_left", 2.5, 5, 2.6), ("gargoyle_right", 20.5, 5, 2.6), ("arch", 11.5, 5, 5.2)); Must("owl_belfry", 26, ("beam_left", 1.5, 5, 2.6), ("beam_right", 19.5, 5, 2.6), ("beam_top", 9.5, 7, 4.6)); Must("owl_nave", 30, ("ledge_left", 2, 5, 2.6), ("chandelier", 12, 6, 4.4), ("ledge_right", 23, 5, 2.6));
        foreach (string id in new[] { "owl_spire", "owl_eclipse" }) Must(id, 30, ("ruin_left", 3, 5, 2.6), ("ruin_right", 22, 5, 2.6), ("ruin_top", 12, 6, 5.2));
        if (made.TryGetValue("owl_spire", out var a) && made.TryGetValue("owl_eclipse", out var b)) { string Stage(Location l) => System.Text.Json.JsonSerializer.Serialize(new { l.Doc.widthUnits, l.Doc.platforms, l.Doc.spawns, l.Doc.cameraBounds }); if (Stage(a) != Stage(b)) throw new Exception("owl_spire and owl_eclipse must share platforms and spawns"); }
    }

    /// <summary>Brightness behind the fighters, y 0 to 3. A black owl (about 30) needs clearly more than that behind him, a bright monkey clearly less than 120.</summary>
    static void Lane(string id, Location l)
    {
        var v = new List<double>(); for (double cx = 10; cx <= l.Doc.widthUnits - 10; cx += 4) { var m = l.Mock(cx, 3.625, 20, (_, _, _) => { }); for (int y = 200; y < 296; y++) for (int x = 0; x < 640; x += 2) { var q = m.Get(x, y); v.Add(q.R * .3 + q.G * .59 + q.B * .11); } } double mean = v.Average(), dev = Math.Sqrt(v.Average(q => (q - mean) * (q - mean)));
        Console.WriteLine($"  {id}: lane brightness {mean:0}, spread {dev:0}"); if (mean is < 44 or > 100) throw new Exception($"{id}: the lane is too {(mean < 44 ? "dark for a black owl" : "bright")} ({mean:0})");
    }

    static void Shots(string root, string prev, Location l)
    {
        var funky = Actor(root, "funky/funky_idle.png", 192, 0); var run = Actor(root, "funky/funky_run.png", 192, 2); var hang = Actor(root, "funky/funky_wall_hang.png", 192, 0); var bells = l.Doc.id == "owl_belfry" ? EmoBelfry.BellStrip() : null; var owl = Actor(root, "owl/owl_idle.png", 256, 0); string id = l.Doc.id; double mid = l.Doc.widthUnits / 2, end = l.Doc.widthUnits - 10;
        void Shot(string tag, double cx, double cy, int tick, (double x, double y)[] owls, (double x, double y)[] monkeys, Func<PropDef, int?> frame = null)
        {
            var m = l.Mock(cx, cy, tick, (s, X, Y) => { if (bells != null) for (int k = 0; k < 3; k++) { var (bx, by) = EmoBelfry.Bells[k]; int f = k == 0 ? 1 : k == 1 ? 6 : 0; for (int j = 0; j < 128; j++) for (int i = 0; i < 128; i++) s.Set(X(bx) - 64 + i, Y(by) - 64 + j, bells.Get(f * 128 + i, j)); } if (hang != null && cx <= 10) s.Blit(hang, X(.32) - 96, Y(6.4) - hang.Height + 8); foreach (var (x, y) in owls) if (owl != null) s.Blit(owl, X(x) - 128, Y(y) - owl.Height + 8, true); else Owl(s, X(x), Y(y)); foreach (var (x, y) in monkeys) { var a = y > 0 ? funky : run; if (a != null) s.Blit(a, X(x) - a.Width / 2, Y(y) - a.Height + 8); } }, frame); string n = Path.Combine(prev, id + tag); m.SavePng(n + ".png"); m.Upscale(2).SavePng(n + "@2x.png");
        }
        var up = l.Doc.platforms.Where(p => p.collision == "oneway").ToArray(); var ou = up.Select(p => (p.x + p.width * .74, p.y)).ToArray(); var fu = up.Select(p => (p.x + p.width * .28, p.y)).ToArray();
        Shot("", mid, 3.625, 20, new[] { (mid + 3.3, 0.0) }, new[] { (mid - 3.6, 0.0) }); Shot("_left", 10, 3.625, 45, ou.Append((11.4, 0)).ToArray(), fu.Append((1.6, 0)).ToArray()); Shot("_right", end, 3.625, 70, ou.Append((end + 8, 0)).ToArray(), fu.Append((end - 3, 0)).ToArray()); Shot("_high", mid, 4.375, 95, new[] { (mid - 1.0, 0.0) }, new[] { (mid - 5, 0.0) });
        if (id == "owl_attic") Shot("_open", end, 3.625, 50, new (double, double)[0], new[] { (16.8, 0.0) }, p => p.id == "arena" ? 11 : null);
        // the whole place in one strip
        int n = (int)Math.Ceiling(l.Doc.widthUnits / 20); var all = new PixelCanvas((int)l.Doc.widthUnits * 32, 360); for (int k = 0; k < n; k++) { double cx = Math.Min(10 + k * 20, end); all.Blit(l.Mock(cx, 3.625, 20, (_, _, _) => { }), (int)((cx - 10) * 32), 0); } all.SavePng(Path.Combine(prev, id + "_whole.png"));
        Sheet.Save(Path.Combine(root, "Assets", "Art", "Environments", id), Path.Combine(prev, $"sheet_{id}.png"), l.Doc.props.Where(p => p.frames > 1).GroupBy(p => p.file).Select(g => (g.Key, Math.Min(6, g.First().frames), g.First().frames)).ToArray());
    }

    /// <summary>Stand-in of the boss until his pictures exist: black coat, white heart face, about 78 px. Never exported to Assets.</summary>
    internal static void Owl(PixelCanvas s, int x, int y)
    {
        Rgba C(string h) => Rgba.Hex(h); var c = new PixelCanvas(130, 100); Pt P(double a, double b) => new(a, b + 4); c.Poly(new[] { P(54, 34), P(36, 62), P(26, 88), P(40, 82), P(48, 92), P(58, 82), P(68, 91), P(74, 80), P(70, 34) }, (a, b) => (a + b / 2) % 9 < 2 ? C("2B2240") : C("1A1626")); c.Limb(P(56, 74), P(55, 92), 4, 4, C("0B0B12")); c.Limb(P(67, 74), P(68, 92), 4, 4, C("0B0B12")); c.Limb(P(62, 40), P(62, 66), 11, 9, C("201A30")); c.Ellipse(P(62, 34), 13, 6, C("6B4C7F")); c.Limb(P(52, 36), P(32, 44), 3, 1, C("6B4C7F")); c.Limb(P(72, 44), P(84, 56), 4, 3, C("2B2240"));
        c.Limb(P(84, 56), P(112, 68), 2.4, .8, C("A78BFF")); c.Limb(P(52, 44), P(42, 60), 4, 3, C("2B2240")); c.Limb(P(42, 60), P(18, 76), 2.4, .8, C("A78BFF")); c.Ellipse(P(63, 20), 12, 12, C("2B2240")); c.Poly(new[] { P(52, 16), P(46, 1), P(60, 10) }, C("2B2240")); c.Poly(new[] { P(66, 10), P(80, 1), P(75, 16) }, C("2B2240")); c.Ellipse(P(61, 20), 5, 7, C("D8D4E6")); c.Ellipse(P(69, 20), 5, 7, C("D8D4E6")); c.Rect(60, 22, 3, 3, C("A78BFF")); c.Rect(68, 22, 3, 3, C("A78BFF")); c.Outline(C("0B0B12")); s.Blit(c, x - 65, y - 98, true);
    }
    internal static PixelCanvas Actor(string root, string file, int w, int frame)
    {
        string p = Path.Combine(root, "Assets", "Art", "Characters", file); if (!File.Exists(p)) return null; try { var s = Sheet.PngRead(p); if (s.Width < w * (frame + 1)) return null; var o = new PixelCanvas(w, s.Height); for (int y = 0; y < s.Height; y++) for (int x = 0; x < w; x++) o.Set(x, y, s.Get(frame * w + x, y)); return o; } catch (IOException) { return null; }
    }
}

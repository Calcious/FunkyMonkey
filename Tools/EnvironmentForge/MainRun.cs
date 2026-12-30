using ForgeCore;
namespace EnvironmentForge;

/// <summary>Renders the places of Mainstream Mantis, their review shots and their contract checks.</summary>
public static class MainRun
{
    static readonly (string id, Func<string, Location> make)[] Places = { ("main_lounge", MainLounge.Build), ("main_office", MainOffice.Build), ("main_awards", MainAwards.Build), ("main_roof", MainRoof.Build), ("main_studio", MainStudio.Build), ("main_finale", MainFinale.Build), ("main_chart", MainChart.Build), ("main_stage", MainStage.Build) };

    /// <summary>only: place ids to render, empty for all.</summary>
    public static void All(string root, string prev, params string[] only)
    {
        if (only.Length == 0 || only.Contains(MainPlant.Id)) MainPlant.Make(root, prev);
        var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>(); Parallel.ForEach(Places.Where(p => only.Length == 0 || only.Contains(p.id)), p => { var l = p.make(root); made[p.id] = l; l.Check(); Shots(root, prev, l); });
        foreach (var (id, l) in made)
        {
            foreach (string f in l.Files) if (l.Art(f).Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 28 && Math.Abs(q.B - 0x30) < 28)) throw new Exception($"{id}/{f} uses the telegraph red");
            foreach (string s in id == "main_lounge" ? new[] { "player", "gate", "gateTrigger", "exit" } : new[] { "player", "boss", "bossStage", "gate", "exit" }) if (!l.Doc.spawns.ContainsKey(s)) throw new Exception($"{id}: spawn {s} is missing"); Lane(id, l);
        }
    }

    /// <summary>Behind the fighters, y 0 to 3: even, cool, and far enough from ivory (about 247) and from his ink line and the maroon fur (about 45).</summary>
    static void Lane(string id, Location l)
    {
        var v = new List<double>(); int red = 0; for (double cx = 10; cx <= l.Doc.widthUnits - 10; cx += 4) { var m = l.Mock(cx, 3.625, 20, (_, _, _) => { }); for (int y = 200; y < 292; y++) for (int x = 0; x < 640; x += 2) { var q = m.Get(x, y); v.Add(q.R * .3 + q.G * .59 + q.B * .11); if (q.R > 120 && q.R > q.G * 1.7 && q.R > q.B * 1.3) red++; } } double mean = v.Average(), dev = Math.Sqrt(v.Average(q => (q - mean) * (q - mean))); Console.WriteLine($"  {id}: lane brightness {mean:0}, spread {dev:0}, reddish {100.0 * red / v.Count:0.00} %");
    }

    /// <summary>The boss: his own sprite when it exists, otherwise a white and gold figure of about his size.</summary>
    internal static void Him(string root, PixelCanvas s, int x, int y, Hit.Pose pose = Hit.Pose.Fold) { var a = EmoRun.Actor(root, "mantis/mantis_idle.png", 256, 0); if (a != null) s.Blit(a, x - 128, y - a.Height + 8, true); else Hit.Mantis(s, pose, x, y, 100, Hit.Real, true); }

    static void Shots(string root, string prev, Location l)
    {
        var funky = EmoRun.Actor(root, "funky/funky_idle.png", 192, 0); var run = EmoRun.Actor(root, "funky/funky_run.png", 192, 2); var hang = EmoRun.Actor(root, "funky/funky_wall_hang.png", 192, 0); string id = l.Doc.id; double mid = l.Doc.widthUnits / 2, end = l.Doc.widthUnits - 10;
        void Shot(string tag, double cx, double cy, int tick, (double x, double y)[] his, (double x, double y)[] ours, Func<PropDef, int?> frame = null)
        {
            var m = l.Mock(cx, cy, tick, (s, X, Y) => { if (hang != null && cx <= 10) s.Blit(hang, X(.32) - 96, Y(6.4) - hang.Height + 8); int k = 0; foreach (var (x, y) in his) Him(root, s, X(x), Y(y), (Hit.Pose)(k++ % 3)); foreach (var (x, y) in ours) { var a = y > 0 ? funky : run; if (a != null) s.Blit(a, X(x) - 96, Y(y) - a.Height + 8); } }, frame); string n = Path.Combine(prev, id + tag); m.SavePng(n + ".png"); m.Upscale(2).SavePng(n + "@2x.png");
        }
        var up = l.Doc.platforms.Where(p => p.collision == "oneway").ToArray(); var ou = up.Select(p => (p.x + p.width * .74, p.y)).ToArray(); var fu = up.Select(p => (p.x + p.width * .28, p.y)).ToArray(); if (id == "main_lounge") ou = new (double, double)[0];
        Shot("", mid, 3.625, 20, new[] { (mid + 3.3, 0.0) }, new[] { (mid - 3.6, 0.0) }); Shot("_left", 10, 3.625, 45, ou.Append((11.4, 0)).ToArray(), fu.Append((1.6, 0)).ToArray()); Shot("_right", end, 3.625, 70, ou.Append((end + 8, 0)).ToArray(), fu.Append((end - 3, 0)).ToArray()); Shot("_high", mid, 4.375, 95, new[] { (mid - 1.0, 0.0) }, new[] { (mid - 5, 0.0) }); Shot("_bare", mid, 3.625, 130, new (double, double)[0], new (double, double)[0]);
        if (id == "main_lounge") foreach (int f in new[] { 5, 11 }) Shot("_open" + f, end, 3.625, 50, new (double, double)[0], new[] { (22.0, 0.0) }, p => p.id == "arena" ? f : null);
        int n = (int)Math.Ceiling(l.Doc.widthUnits / 20); var all = new PixelCanvas((int)l.Doc.widthUnits * 32, 360); for (int k = 0; k < n; k++) { double cx = Math.Min(10 + k * 20, end); all.Blit(l.Mock(cx, 3.625, 20, (_, _, _) => { }), (int)((cx - 10) * 32), 0); } all.SavePng(Path.Combine(prev, id + "_whole.png"));
        if (id == "main_chart") foreach (var (tag, tops, lit) in new[] { ("_a", new[] { 1.2, 2.2, 3.4, 4.6, 6.0, 4.4, 3.0, 1.6 }, 2), ("_b", new[] { 4.8, 3.6, 2.4, .9, 1.8, 3.0, 4.2, 5.6 }, 5) }) { double cam = tag == "_a" ? 10 : 16; var o = l.Mock(cam, 4.375, 30, (s, X, Y) => { MainChart.Stand(l, s, X, Y, tops, lit); int top = Array.IndexOf(tops, tops.Max()); if (funky != null) s.Blit(funky, X(2.5 + (tag == "_a" ? 1 : 3) * 3) - 96, Y(tops[tag == "_a" ? 1 : 3]) - funky.Height + 8); Him(root, s, X(2.5 + top * 3), Y(tops[top]), Hit.Pose.Watch); }); o.SavePng(Path.Combine(prev, id + tag + ".png")); o.Upscale(2).SavePng(Path.Combine(prev, id + tag + "@2x.png")); }
        if (id == "main_stage") { var o = l.Mock(12, 3.625, 40, (s, X, Y) => MainStage.Band(root, s, X, Y(0))); o.SavePng(Path.Combine(prev, id + "_band.png")); o.Upscale(2).SavePng(Path.Combine(prev, id + "_band@2x.png")); }
        if (id == "main_office") foreach (double k in new[] { .7, -.3 }) { var o = new PixelCanvas(640, 360); MainOffice.Open(l, o, k); var a = run; if (a != null) o.Blit(a, 200 - 96, 296 - a.Height + 8); Him(root, o, 430, 296); o.SavePng(Path.Combine(prev, id + (k > 0 ? "_swing_a" : "_swing_b") + ".png")); }
        if (l.Doc.props.Any(p => p.frames > 1)) Sheet.Save(Path.Combine(root, "Assets", "Art", "Environments", id), Path.Combine(prev, $"sheet_{id}.png"), l.Doc.props.Where(p => p.frames > 1).GroupBy(p => p.file).Select(g => (g.Key, Math.Min(6, g.First().frames), g.First().frames)).ToArray());
    }
}

using ForgeCore;
namespace EnvironmentForge;

/// <summary>Renders the six Electro Pop Flamingo places, the hologram platform, their review shots and their contract checks.</summary>
public static class PopRun
{
    static readonly (string id, Func<string, Location> make)[] Places = { ("pop_lounge", PopLounge.Build), ("pop_studio", PopStudio.Build), ("pop_floor", PopFloor.Build), ("pop_prism", PopPrism.Build), ("pop_sky", PopSky.Build), ("pop_encore", PopSky.Encore) };

    /// <summary>only: place ids to render, empty for all six. "pop_shared" is the hologram platform.</summary>
    public static void All(string root, string prev, params string[] only)
    {
        var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>();
        Parallel.ForEach(Places.Where(p => only.Length == 0 || only.Contains(p.id)), p => { var l = p.make(root); made[p.id] = l; l.Check(); Shots(root, prev, l); });
        foreach (var (id, l) in made)
        {
            foreach (string f in l.Files) if (l.Art(f).Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 28 && Math.Abs(q.B - 0x30) < 28)) throw new Exception($"{id}/{f} uses the telegraph red");
            foreach (string s in id == "pop_lounge" ? new[] { "player", "gate", "gateTrigger", "exit" } : new[] { "player", "boss", "bossStage", "gate", "exit" }) if (!l.Doc.spawns.ContainsKey(s)) throw new Exception($"{id}: spawn {s} is missing");
        }
        if (made.TryGetValue("pop_sky", out var s1) && made.TryGetValue("pop_encore", out var s2) && (!s1.Doc.platforms.SequenceEqual(s2.Doc.platforms) || !s1.Doc.spawns.OrderBy(p => p.Key).SequenceEqual(s2.Doc.spawns.OrderBy(p => p.Key)) || s1.Doc.widthUnits != s2.Doc.widthUnits)) throw new Exception("pop_sky and pop_encore must be the same stage");
        foreach (string id in new[] { "pop_studio", "pop_floor", "pop_prism", "pop_sky", "pop_encore" }) if (made.TryGetValue(id, out var l)) Must(id, l);
        if (only.Length == 0 || only.Contains("pop_shared")) Shared(root, prev);
        var loud = made.Where(m => !Lane(m.Key, m.Value)).Select(m => m.Key).ToArray(); if (loud.Length > 0) throw new Exception($"the lane is not calm and blue enough: {string.Join(", ", loud)}");
    }

    /// <summary>The places to stand on, exactly as the fight expects them.</summary>
    static void Must(string id, Location l)
    {
        var want = id switch { "pop_studio" => new[] { (2.5, 2.6, 5.0), (20.5, 2.6, 5.0), (11.5, 5.2, 5.0) }, "pop_floor" => new (double, double, double)[0], _ => new[] { (12.0, 5.2, 6.0) } }; double w = id switch { "pop_studio" => 28, "pop_floor" => 26, _ => 30 };
        if (l.Doc.widthUnits != w || !l.Doc.platforms.Where(p => p.collision == "oneway").Select(p => (p.x, p.y, p.width)).SequenceEqual(want)) throw new Exception(id + ": the platforms are not what the fight expects");
    }

    /// <summary>A platform made of light. 160 x 32, 8 frames: 0 to 3 solid, 4 and 5 blinking, 6 and 7 only the outline.</summary>
    static void Shared(string root, string prev)
    {
        const int w = 160; var strip = PixelCanvas.Strip(Kit.Frames(8, w, 32, (c, f, _) =>
        {
            bool bare = f > 5; double on = f < 4 ? 1 : f == 4 ? .5 : .8; c.Shade(0, 0, w - 1, 21, (x, y) =>
            {
                double cut = Math.Max(0, (y - 5) * .9), e = Math.Min(x, w - 1 - x) - cut; if (e < 0) return Rgba.Clear; bool rim = y is 0 or 21 || e < 1.2; if (bare) return (rim || y == 1 && f == 7) && (x + y + (f == 7 ? 4 : 0)) % 8 < 5 ? Pop.Aqua.WithAlpha((byte)(y == 0 ? 170 : 110)) : Rgba.Clear;
                if (y < 2) return Rgba.Lerp(Pop.Aqua, Rgba.Hex("FFFFFF"), y == 0 ? .8 * on : .2).WithAlpha((byte)(255 * (.45 + .55 * on))); if (rim) return Pop.Aqua.WithAlpha((byte)(230 * on)); if ((y + f) % 4 == 0) return Pop.Navy[4].WithAlpha((byte)(90 * on)); int k = Pop.Wrap(x + y - f * 8, 32); double tri = Math.Abs(Pop.Wrap(x, 40) - 20) * 20 / 20.0; bool up = tri < y; return (k < 5 ? Pop.Ice : up ? Pop.Violet[5] : Pop.Sea[3]).WithAlpha((byte)((k < 5 ? 190 : 150) * on));
            });
            if (!bare) { Pop.Gem(c, 80, 11, 9, 0, Pop.Gilt, .4 + .3 * on); for (int x = 24; x < w - 24; x++) for (int y = 22; y < 31; y++) if ((x + y) % 2 == 0) c.Set(x, y, Pop.Aqua.WithAlpha((byte)(70 * on * (1 - (y - 22) / 9.0)))); }
        })); string dir = Path.Combine(root, "Assets", "Art", "Environments", "pop_shared"); Directory.CreateDirectory(dir); strip.SavePng(Path.Combine(dir, "holo_platform.png")); if (strip.Width != 1280 || strip.Height != 32) throw new Exception("holo_platform size"); var m = new PixelCanvas(340, 170); m.Fill(Pop.Lane); for (int f = 0; f < 8; f++) for (int y = 0; y < 32; y++) for (int x = 0; x < w; x++) m.Set(x + 5 + f % 2 * 168, y + 5 + f / 2 * 40, strip.Get(f * w + x, y)); m.Upscale(3).SavePng(Path.Combine(prev, "pop_holo_platform.png"));
    }

    /// <summary>Behind the fighters, y 0 to 3: dark, even, and more blue than red, so that pink, teal and orange all stand out.</summary>
    static bool Lane(string id, Location l)
    {
        var v = new List<double>(); int warm = 0; for (double cx = 10; cx <= l.Doc.widthUnits - 10; cx += 4) { var m = l.Mock(cx, 3.625, 20, (_, _, _) => { }); for (int y = 200; y < 292; y++) for (int x = 0; x < 640; x += 2) { var q = m.Get(x, y); v.Add(q.R * .3 + q.G * .59 + q.B * .11); if (q.R > q.B + 12) warm++; } } double mean = v.Average(), dev = Math.Sqrt(v.Average(q => (q - mean) * (q - mean))), share = 100.0 * warm / v.Count;
        Console.WriteLine($"  {id}: lane brightness {mean:0}, spread {dev:0}, warm {share:0.0} %"); return mean is > 22 and < 74 && dev < (id == "pop_lounge" ? 48 : 36) && share < (id == "pop_lounge" ? 9 : 5);
    }

    /// <summary>The boss: her own sprite when it exists, otherwise a figure of the same size and color.</summary>
    internal static void Her(string root, PixelCanvas s, int x, int y) { var a = root == null ? null : EmoRun.Actor(root, "pop/pop_idle.png", 256, 0); if (a != null) { s.Blit(a, x - 128, y - a.Height + 8, true); return; } var c = new PixelCanvas(110, 100); Diva.Put(c, Diva.Pose.Bow, 55, 97, 92, Diva.Real, true); c.Outline(Rgba.Hex("0B0B12")); s.Blit(c, x - 55, y - 97); }

    static void Shots(string root, string prev, Location l)
    {
        var funky = EmoRun.Actor(root, "funky/funky_idle.png", 192, 0); var run = EmoRun.Actor(root, "funky/funky_run.png", 192, 2); var hang = EmoRun.Actor(root, "funky/funky_wall_hang.png", 192, 0); string id = l.Doc.id; double mid = l.Doc.widthUnits / 2, end = l.Doc.widthUnits - 10; bool holo = id is "pop_prism" or "pop_sky" or "pop_encore";
        void Shot(string tag, double cx, double cy, int tick, (double x, double y)[] hers, (double x, double y)[] his, Func<PropDef, int?> frame = null)
        {
            var m = l.Mock(cx, cy, tick, (s, X, Y) => { if (hang != null && cx <= 10) s.Blit(hang, X(.32) - 96, Y(6.4) - hang.Height + 8); foreach (var (x, y) in hers) Her(root, s, X(x), Y(y)); foreach (var (x, y) in his) { var a = y > 0 ? funky : run; if (a != null) s.Blit(a, X(x) - 96, Y(y) - a.Height + 8); } }, frame); string n = Path.Combine(prev, id + tag); m.SavePng(n + ".png"); m.Upscale(2).SavePng(n + "@2x.png");
        }
        var up = l.Doc.platforms.Where(p => p.collision == "oneway").ToArray(); var ou = up.Select(p => (p.x + p.width * .74, p.y)).ToArray(); var fu = up.Select(p => (p.x + p.width * .28, p.y)).ToArray();
        Shot("", mid, 3.625, 20, new[] { (mid + 3.3, 0.0) }, new[] { (mid - 3.6, 0.0) }); Shot("_left", 10, 3.625, 45, ou.Append((11.4, 0)).ToArray(), fu.Append((1.6, 0)).ToArray()); Shot("_right", end, 3.625, 70, ou.Append((end + 8, 0)).ToArray(), fu.Append((end - 3, 0)).ToArray()); Shot("_high", mid, 4.375, 95, new[] { (mid - 1.0, 0.0) }, new[] { (mid - 5, 0.0) }); Shot("_bare", mid, 3.625, 130, new (double, double)[0], new (double, double)[0]);
        if (id == "pop_lounge") foreach (int f in new[] { 5, 11 }) Shot("_open" + f, end, 3.625, 50, new (double, double)[0], new[] { (18.4, 0.0) }, p => p.id == "arena" ? f : null);
        int n = (int)Math.Ceiling(l.Doc.widthUnits / 20); var all = new PixelCanvas((int)l.Doc.widthUnits * 32, 360); for (int k = 0; k < n; k++) { double cx = Math.Min(10 + k * 20, end); all.Blit(l.Mock(cx, 3.625, 20, (_, _, _) => { }), (int)((cx - 10) * 32), 0); } all.SavePng(Path.Combine(prev, id + "_whole.png"));
        Sheet.Save(Path.Combine(root, "Assets", "Art", "Environments", id), Path.Combine(prev, $"sheet_{id}.png"), l.Doc.props.Where(p => p.frames > 1).GroupBy(p => p.file).Select(g => (g.Key, Math.Min(6, g.First().frames), g.First().frames)).ToArray());
    }
}

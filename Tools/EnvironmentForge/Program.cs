using System.Diagnostics;
using EnvironmentForge;
using ForgeCore;

// Run: dotnet run --project Tools/EnvironmentForge -c Release
var clock = Stopwatch.StartNew();
var dir = new DirectoryInfo(AppContext.BaseDirectory);
while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "Assets"))) dir = dir.Parent;
if (dir == null) throw new Exception("Project root (folder with Assets) not found.");
string root = dir.FullName, prev = Path.Combine(root, "Tools", "EnvironmentForge", "preview");

void Mock(string name, Location l, double cx, double cy, int tick, double funky, double goat, bool telegraph = false, int gate = -1, double goatY = 0)
{
    var m = l.Mock(cx, cy, tick, (s, X, Y) => { if (goat > -50) StandIn.Goat(s, X(goat), Y(goatY)); StandIn.Funky(s, X(funky), Y(0)); if (telegraph) StandIn.Telegraph(s, X(goat - 4.5), Y(0), 110); },
        p => gate >= 0 && !p.autoplay && p.frames > 1 ? gate : null);
    m.SavePng(Path.Combine(prev, name + ".png")); m.Upscale(2).SavePng(Path.Combine(prev, name + "@2x.png"));
}

var builds = new (string id, Func<string, Location> make, Action<Location> mocks)[]
{
    ("shrine", Shrine.Build, l => { Mock("shrine", l, 15, 3.625, 20, 13.2, 17); Mock("shrine_left", l, 10, 3.625, 40, 8.6, -99); Mock("shrine_right", l, 20, 3.625, 40, 24, -99, gate: 11); }),
    ("metal_lounge", Lounge.Build, l => { Mock("metal_lounge", l, 12, 3.625, 20, 9, 13); Mock("metal_lounge_left", l, 10, 3.625, 40, 6, -99); Mock("metal_lounge_right", l, 14, 3.625, 50, 15, -99, gate: 11); }),
    ("metal_arena", Arena.Build, l => { Mock("metal_arena", l, 12, 3.625, 20, 7, 15.5, true); Mock("metal_arena_left", l, 10, 3.625, 40, 4, 9, true); Mock("metal_arena_stage", l, 12, 3.625, 90, 8.6, 12, gate: 4, goatY: 1.25); Mock("metal_arena_right", l, 14, 4.375, 55, 15, 19); }),
};
Parallel.ForEach(builds, b => { var l = b.make(root); l.Check(); b.mocks(l); });
string Env(string id) => Path.Combine(root, "Assets", "Art", "Environments", id);
Sheet.Save(Env("metal_lounge"), Path.Combine(prev, "sheet_lounge.png"), ("arena_gate.png", 12, 12), ("steam.png", 12, 12), ("vanity.png", 4, 4), ("amp_stack.png", 4, 4));
Sheet.Save(Env("shrine"), Path.Combine(prev, "sheet_shrine.png"), ("venture_gate.png", 8, 12), ("loadout_altar.png", 6, 6), ("mirror_ball.png", 8, 8), ("lantern.png", 6, 6), ("banner.png", 6, 6));
Sheet.Save(Env("metal_arena"), Path.Combine(prev, "sheet_arena.png"), ("crowd.png", 4, 8), ("flame_jet.png", 10, 10), ("brazier.png", 8, 8), ("spotlight.png", 4, 24));
Console.WriteLine($"EnvironmentForge: {builds.Length} locations in {clock.Elapsed.TotalSeconds:0.0}s");

/// <summary>Scale and value references only; never exported to Assets.</summary>
static class StandIn
{
    static Rgba C(string h) => Rgba.Hex(h);
    public static void Funky(PixelCanvas s, int x, int y)
    {
        var c = new PixelCanvas(64, 64); 
        c.Limb(new(24, 60), new(26, 44), 5, 6, C("F3E3C3")); c.Limb(new(40, 60), new(37, 44), 5, 6, C("D9C39C")); c.Limb(new(32, 44), new(33, 26), 9, 10, C("1F5A57")); c.Limb(new(26, 28), new(20, 40), 4, 3, C("35B5A2")); c.Rect(26, 40, 14, 3, C("F2B134"));
        c.Ellipse(new(34, 19), 8, 8, C("4A4452")); c.Rect(35, 17, 8, 4, C("F0227A")); c.Rect(30, 9, 8, 4, C("2A2630")); c.Limb(new(22, 46), new(8, 34), 2, 1.5, C("4A4452")); c.Line(new(40, 40), new(60, 30), C("F3E3C3")); c.Outline(C("0B1418")); s.Blit(c, x - 32, y - 63);
    }
    public static void Goat(PixelCanvas s, int x, int y)
    {
        var c = new PixelCanvas(120, 100);
        c.Limb(new(46, 94), new(50, 66), 8, 11, C("3A3844")); c.Limb(new(74, 94), new(70, 66), 8, 11, C("2B2A33")); c.Limb(new(60, 66), new(60, 40), 19, 24, C("4B4A58")); c.Limb(new(38, 38), new(30, 62), 11, 8, C("6D7285")); c.Limb(new(82, 38), new(90, 62), 11, 8, C("565A6C"));
        c.Ellipse(new(54, 24), 11, 13, C("B9AFA6")); c.Limb(new(48, 14), new(22, 10), 6, 4, C("8E6E52")); c.Limb(new(22, 10), new(14, 24), 4, 1, C("8E6E52")); c.Limb(new(62, 14), new(88, 10), 6, 4, C("8E6E52")); c.Limb(new(88, 10), new(96, 24), 4, 1, C("8E6E52")); c.Rect(47, 22, 4, 2, C("FF7A1A")); c.Rect(42, 62, 36, 3, C("FF7A1A"));
        c.Outline(C("0B1418")); s.Blit(c, x - 60, y - 99);
    }
    public static void Telegraph(PixelCanvas s, int x, int y, int w) { for (int i = 0; i < w; i++) { s.Rect(x + i, y - 3, 1, 3, C("FF3B30")); if (i % 8 < 4) s.Rect(x + i, y - 26, 1, 2, C("FF3B30")); } }
}

static class Sheet
{
    /// <summary>Contact sheet of strips over a flat mid-dark, for checking animation frames.</summary>
    public static void Save(string env, string path, params (string file, int show, int frames)[] rows)
    {
        var imgs = rows.Select(r => (r, c: PngRead(Path.Combine(env, r.file)))).ToArray(); int w = imgs.Max(i => i.c.Width / i.r.frames * i.r.show), h = imgs.Sum(i => i.c.Height + 4);
        var o = new PixelCanvas(w, h); o.Fill(Rgba.Hex("2A2A36")); int y = 0;
        foreach (var (r, c) in imgs) { int fw = c.Width / r.frames; for (int k = 0; k < r.show; k++) { int f = k * r.frames / r.show; for (int j = 0; j < c.Height; j++) for (int i = 0; i < fw; i++) o.Set(k * fw + i, y + j, c.Get(f * fw + i, j)); } y += c.Height + 4; }
        o.SavePng(path);
    }
    static PixelCanvas PngRead(string p)
    {   // Reads only what ForgeCore writes: RGBA8, filter 0.
        var b = File.ReadAllBytes(p); int Be(int o) => b[o] << 24 | b[o + 1] << 16 | b[o + 2] << 8 | b[o + 3]; int w = Be(16), h = Be(20), len = Be(33); var c = new PixelCanvas(w, h);
        using var z = new System.IO.Compression.ZLibStream(new MemoryStream(b, 41, len), System.IO.Compression.CompressionMode.Decompress); var row = new byte[w * 4 + 1];
        for (int y = 0; y < h; y++) { z.ReadExactly(row); for (int x = 0; x < w; x++) c.Px[y * w + x] = new(row[1 + x * 4], row[2 + x * 4], row[3 + x * 4], row[4 + x * 4]); }
        return c;
    }
}

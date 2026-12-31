using System.Diagnostics;
using EnvironmentForge;
using ForgeCore;

// Run: dotnet run --project Tools/EnvironmentForge -c Release
// Only the Synth Hawk places: add "-- hawk" (optionally followed by place ids, for example "-- hawk hawk_roof")
var clock = Stopwatch.StartNew();
var dir = new DirectoryInfo(AppContext.BaseDirectory);
while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "Assets"))) dir = dir.Parent;
if (dir == null) for (dir = new DirectoryInfo(Environment.CurrentDirectory); dir != null && !Directory.Exists(Path.Combine(dir.FullName, "Assets")); ) dir = dir.Parent;   // built outside the project
if (dir == null) throw new Exception("Project root (folder with Assets) not found.");
string root = dir.FullName, prev = Path.Combine(root, "Tools", "EnvironmentForge", "preview");
if (args.Contains("hawk")) { NeonRun.All(root, prev, args.Where(a => a.StartsWith("hawk_")).ToArray()); Console.WriteLine($"EnvironmentForge: hawk places in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
// Only the Kurt Crowbain places: add "-- crow" (optionally followed by place ids)
if (args.Contains("crow")) { RustRun.All(root, prev, args.Where(a => a.StartsWith("crow_")).ToArray()); Console.WriteLine($"EnvironmentForge: crow places in {clock.Elapsed.TotalSeconds:0.0}s"); return; }

// Only the Bass Peacock places: add "-- dub" (optionally followed by place ids)
if (args.Contains("dub")) { DubRun.All(root, prev, args.Where(a => a.StartsWith("dub_")).ToArray()); Console.WriteLine($"EnvironmentForge: dub places in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
// Only the MC Bamboo places: add "-- rap" (optionally followed by place ids)
if (args.Contains("rap")) { RapRun.All(root, prev, args.Where(a => a.StartsWith("rap_")).ToArray()); Console.WriteLine($"EnvironmentForge: rap places in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
// Only the Punk Rat places: add "-- punk" (optionally followed by place ids)
if (args.Contains("punk")) { PunkRun.All(root, prev, args.Where(a => a.StartsWith("punk_")).ToArray()); Console.WriteLine($"EnvironmentForge: punk places in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
// Only the Emo Owl places: add "-- emo" (optionally followed by place ids)
if (args.Contains("emo")) { EmoRun.All(root, prev, args.Where(a => a.StartsWith("owl_")).ToArray()); Console.WriteLine($"EnvironmentForge: owl places in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
// Only the Electro Pop Flamingo places: add "-- pop" (optionally followed by place ids)
if (args.Contains("pop")) { PopRun.All(root, prev, args.Where(a => a.StartsWith("pop_")).ToArray()); Console.WriteLine($"EnvironmentForge: pop places in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
// Only the Mainstream Mantis places: add "-- main" (optionally followed by place ids)
if (args.Contains("main")) { MainRun.All(root, prev, args.Where(a => a.StartsWith("main_")).ToArray()); Console.WriteLine($"EnvironmentForge: main places in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
// Only the passages between places: "-- passage" (optionally followed by passage ids). They are not part of the full run.
if (args.Contains("passage")) { int n = Passages.All(root, prev, args.SkipWhile(a => a != "passage").Skip(1).ToArray()); Console.WriteLine($"EnvironmentForge: {n} passages in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
void Mock(string name, Location l, double cx, double cy, int tick, double funky, double goat, bool telegraph = false, int gate = -1, double goatY = 0)
{
    var m = l.Mock(cx, cy, tick, (s, X, Y) => { if (goat > -50) StandIn.Goat(s, X(goat), Y(goatY)); StandIn.Funky(s, X(funky), Y(0)); if (telegraph) StandIn.Telegraph(s, X(goat - 4.5), Y(0), 110); },
        p => gate >= 0 && !p.autoplay && p.frames > 1 ? gate : null);
    m.SavePng(Path.Combine(prev, name + ".png")); m.Upscale(2).SavePng(Path.Combine(prev, name + "@2x.png"));
}

// The katana wheel as the game hangs it: six blades there, four still missing. Funky stands where he uses it.
void RackMock(Location l) { KatanaWheel.Look(l, root, Path.Combine(prev, "katana_plate.png")); Save2(l.Mock(49, 3.625, 20, (s, X, Y) => { KatanaWheel.Draw(s, l, X(49), Y(0), k => k is not (3 or 4 or 8 or 9)); StandIn.Funky(s, X(47.4), Y(0)); }), "shrine_rack"); }
void StadiumMocks(Location l) { string n = l.Doc.id; Mock(n, l, 15, 3.625, 20, 11, 19, true); Mock(n + "_left", l, 10, 3.625, 40, 6, 14); Mock(n + "_right", l, 20, 3.625, 70, 17, 24, true); Mock(n + "_high", l, 15, 4.375, 90, 13, 16, gate: 4); }
void Save2(PixelCanvas m, string name) { m.SavePng(Path.Combine(prev, name + ".png")); m.Upscale(2).SavePng(Path.Combine(prev, name + "@2x.png")); }
// Chase as code will dress it: pillars every 8 units, smashed to the right of the goat, obstacles ahead of Funky.
void ChaseMock(string name, Location l, double cx) => Save2(l.Mock(cx, 3.625, (int)(cx * 7), (s, X, Y) =>
{
    void Put(string f, double x, double y, int frames = 1, bool center = false) { var a = l.Art(f); int fw = a.Width / frames; for (int j = 0; j < a.Height; j++) for (int i = 0; i < fw; i++) s.Set(X(x) - fw / 2 + i, Y(y) - (center ? a.Height / 2 : a.Height) + j, a.Get(fw * (frames / 2) + i, j)); }
    for (int i = 0; i < 4; i++) s.Blit(l.Art(i == 0 ? "catwalk_left.png" : i == 3 ? "catwalk_right.png" : "catwalk_mid.png"), X(cx - 7.4 + i), Y(2.3));
    Put("ob_firegate.png", cx - 9.2, 0, 6); Put("ob_stack.png", cx - 2.4, 0); Put("ob_amp.png", cx - 5.2, 0); Put("ob_spikes.png", cx + 1.6, 0); Put("ob_light.png", cx - .6, 5.6, 1, true); Put("rubble.png", cx + 9, 0); for (int i = 0; i < 6; i++) s.Blit(Frame(l.Art("debris.png"), i, 16), X(cx + 7.5 + i % 3), Y(3 + i * .7));
    StandIn.Goat(s, X(cx + 6), Y(0)); StandIn.Funky(s, X(cx - .4), Y(.0));
}, null, (s, X, Y) => { for (int k = 0; k <= 25; k++) { double x = k * 8 + 1; if (Math.Abs(x - cx) > 12) continue; s.Blit(l.Art(x > cx + 5 ? "pillar_broken.png" : "pillar.png"), X(x) - 32, Y(0) - 320); } }), name);
void ChaseBare(string name, Location l, double cx) => l.Mock(cx, 3.625, 20, (_, _, _) => { }).SavePng(Path.Combine(prev, name + ".png"));
PixelCanvas Frame(PixelCanvas a, int i, int w) { var o = new PixelCanvas(w, a.Height); for (int y = 0; y < a.Height; y++) for (int x = 0; x < w; x++) o.Set(x, y, a.Get(i * w + x, y)); return o; }

var builds = new (string id, Func<string, Location> make, Action<Location> mocks)[]
{
    ("shrine", Shrine.Build, l => { Mock("shrine", l, 27, 3.625, 20, 25.2, -99); Mock("shrine_left", l, 10, 3.625, 40, 8.6, -99); Mock("shrine_dojo", l, 15, 3.625, 40, 12.8, -99); Mock("shrine_right", l, 40, 3.625, 40, 41.2, -99, gate: 11); Mock("shrine_devices", l, 35, 3.625, 20, 33.8, -99);  Mock("shrine_terrace", l, 72, 3.625, 20, 71, -99); RackMock(l); }),
    ("metal_lounge", Lounge.Build, l => { Mock("metal_lounge", l, 12, 3.625, 20, 9, 13); Mock("metal_lounge_left", l, 10, 3.625, 40, 6, -99); Mock("metal_lounge_right", l, 14, 3.625, 50, 15, -99, gate: 11); }),
    ("metal_chase", Chase.Build, l => { foreach (var (n, x) in new[] { ("start", 183.0), ("a", 164), ("b", 140), ("mid", 100), ("c", 77), ("d", 45), ("end", 14) }) ChaseMock("metal_chase_" + n, l, x); foreach (double x in new[] { 10.0, 42, 74, 106, 138 }) ChaseBare("chase_bare_" + x, l, x); }),
    ("metal_concert", Stadium.Concert, StadiumMocks), ("metal_inferno", Stadium.Inferno, StadiumMocks),
    ("metal_arena", Arena.Build, l => { Mock("metal_arena", l, 12, 3.625, 20, 7, 15.5, true); Mock("metal_arena_left", l, 10, 3.625, 40, 4, 9, true); Mock("metal_arena_stage", l, 12, 3.625, 90, 8.6, 12, gate: 4, goatY: 1.25); Mock("metal_arena_right", l, 14, 4.375, 55, 15, 19); }),
};
// Only the Shrine: add "-- shrine"
if (args.Contains("shrine")) { var l = Shrine.Build(root); l.Check(); builds[0].mocks(l); Console.WriteLine($"EnvironmentForge: Shrine in {clock.Elapsed.TotalSeconds:0.0}s"); return; }
// The Tutorial room, in the full run and alone: add "-- rehearsal"
if (args.Length == 0 || args.Contains("rehearsal")) { Rehearsal.Run(root, prev); if (args.Length > 0) { Console.WriteLine($"EnvironmentForge: rehearsal room in {clock.Elapsed.TotalSeconds:0.0}s"); return; } }
var made = new System.Collections.Concurrent.ConcurrentDictionary<string, Location>();
Parallel.ForEach(builds, b => { var l = b.make(root); l.Check(); made[b.id] = l; b.mocks(l); });

// Contract checks: loose sprite sizes, one shared stage for the concert, and no telegraph red painted into the new places.
foreach (var (file, w, h) in new[] { ("ob_amp", 48, 40), ("ob_stack", 64, 72), ("ob_spikes", 64, 20), ("ob_firegate", 240, 320), ("ob_firegate_off", 40, 320), ("ob_light", 48, 40), ("pillar", 64, 320), ("pillar_broken", 64, 320), ("rubble", 64, 32), ("debris", 96, 16), ("catwalk_left", 32, 26), ("catwalk_mid", 32, 26), ("catwalk_right", 32, 26) })
{ var a = made["metal_chase"].Art(file + ".png"); if (a.Width != w || a.Height != h) throw new Exception($"metal_chase/{file}: {a.Width}x{a.Height}, expected {w}x{h}"); }
string Stage(string id) => System.Text.Json.JsonSerializer.Serialize(new { made[id].Doc.widthUnits, made[id].Doc.platforms, made[id].Doc.spawns, made[id].Doc.cameraBounds });
if (Stage("metal_concert") != Stage("metal_inferno")) throw new Exception("metal_concert and metal_inferno must share platforms and spawns");
foreach (string id in new[] { "metal_chase", "metal_concert", "metal_inferno" }) foreach (string file in made[id].Files) if (made[id].Art(file).Px.Any(q => q.A > 0 && q.R > 235 && Math.Abs(q.G - 0x3B) < 28 && Math.Abs(q.B - 0x30) < 28)) throw new Exception($"{id}/{file} uses the telegraph red");
string Env(string id) => Path.Combine(root, "Assets", "Art", "Environments", id);
Sheet.Save(Env("metal_lounge"), Path.Combine(prev, "sheet_lounge.png"), ("arena_gate.png", 12, 12), ("steam.png", 12, 12), ("vanity.png", 4, 4), ("amp_stack.png", 4, 4));
Sheet.Save(Env("shrine"), Path.Combine(prev, "sheet_shrine.png"), ("venture_gate.png", 8, 12), ("loadout_altar.png", 6, 6), ("mirror_ball.png", 8, 8), ("lantern.png", 6, 6), ("banner.png", 6, 6), ("rival_jukebox.png", 6, 6), ("relic_shelf.png", 8, 4), ("arcade.png", 12, 6), ("closet.png", 6, 6));
Sheet.Save(Env("metal_arena"), Path.Combine(prev, "sheet_arena.png"), ("crowd.png", 4, 8), ("flame_jet.png", 10, 10), ("brazier.png", 8, 8), ("spotlight.png", 4, 24));
Sheet.Save(Env("metal_chase"), Path.Combine(prev, "sheet_chase_loose.png"), ("ob_firegate.png", 6, 6), ("pillar.png", 1, 1), ("ob_firegate_off.png", 1, 1), ("pillar_broken.png", 1, 1), ("ob_stack.png", 1, 1), ("ob_amp.png", 1, 1), ("ob_light.png", 1, 1), ("ob_spikes.png", 1, 1), ("rubble.png", 1, 1), ("debris.png", 6, 6));
Sheet.Save(Env("metal_chase"), Path.Combine(prev, "sheet_chase_props.png"), ("stage_door.png", 6, 6), ("fan.png", 6, 6), ("beacon.png", 8, 8));
foreach (string id in new[] { "metal_concert", "metal_inferno" }) Sheet.Save(Env(id), Path.Combine(prev, "sheet_" + id[6..] + ".png"), ("crowd_4.png", 3, 8), ("crowd_3.png", 3, 8), ("crowd_2.png", 3, 8), ("screen.png", 4, 8), ("flag.png", 8, 8), ("banner.png", 6, 6), ("surfer.png", 8, 8));
NeonRun.All(root, prev); RustRun.All(root, prev); DubRun.All(root, prev); RapRun.All(root, prev); PunkRun.All(root, prev); EmoRun.All(root, prev); PopRun.All(root, prev); MainRun.All(root, prev);
Console.WriteLine($"EnvironmentForge: {builds.Length + 41} locations in {clock.Elapsed.TotalSeconds:0.0}s");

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
    internal static PixelCanvas PngRead(string p)
    {   // Reads only what ForgeCore writes: RGBA8, filter 0.
        var b = File.ReadAllBytes(p); int Be(int o) => b[o] << 24 | b[o + 1] << 16 | b[o + 2] << 8 | b[o + 3]; int w = Be(16), h = Be(20), len = Be(33); var c = new PixelCanvas(w, h);
        using var z = new System.IO.Compression.ZLibStream(new MemoryStream(b, 41, len), System.IO.Compression.CompressionMode.Decompress); var row = new byte[w * 4 + 1];
        for (int y = 0; y < h; y++) { z.ReadExactly(row); for (int x = 0; x < w; x++) c.Px[y * w + x] = new(row[1 + x * 4], row[2 + x * 4], row[3 + x * 4], row[4 + x * 4]); }
        return c;
    }
}

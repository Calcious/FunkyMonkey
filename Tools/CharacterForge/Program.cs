using ForgeCore;
using CharacterForge;

string root = AppContext.BaseDirectory; while (!Directory.Exists(Path.Combine(root, "ForgeCore"))) root = Path.GetDirectoryName(root);
string prev = Path.Combine(root, "CharacterForge", "preview"), art = Path.Combine(root, "..", "Assets", "Art");
string only = args.Length > 0 ? args[0] : "all"; int bad = 0;

if (only is "all" or "funky") { Deliver("funky", "funky", 192, 144, FunkyClips.All(FunkyLook.Classic).ToList(), 4); Faces(); MetalSheet(); SynthSheet(); GrungeSheet(); }
if (only is "all" or "funky" or "outfits") { Deliver("funky_saturday", "funky_saturday", 192, 144, FunkyClips.All(FunkyLook.Saturday).ToList(), 4); Outfits(); }
foreach (var (id, look) in new[] { ("funky_tour", FunkyLook.TourShirt), ("funky_neon", FunkyLook.NeonRider), ("funky_flannel", FunkyLook.FlannelDrifter), ("funky_stage", FunkyLook.MainStage), ("funky_golden", FunkyLook.GoldenEra), ("funky_riot", FunkyLook.RiotGear), ("funky_nocturne", FunkyLook.Nocturne), ("funky_headliner", FunkyLook.Headliner), ("funky_hitmaker", FunkyLook.Hitmaker) }) if (only is "all" or "funky" or "outfits" || only == id) Deliver(id, id, 192, 144, FunkyClips.All(look).ToList(), 4);
if (only is "all" or "funky" or "outfits") BossOutfits();
if (only is "all" or "funky" or "outfits" or "funky_flannel") FlannelSheet();
if (only is "all" or "funky" or "outfits" or "funky_stage" or "stage") StageSheet();
if (only is "all" or "funky" or "outfits" or "funky_golden" or "golden") { GoldenSheet(); GoldenClose(); }
if (only == "grunge") GrungeSheet();
if (only is "all" or "funky" or "outfits" or "funky_riot" or "riot") RiotSheet();
if (only is "all" or "funky" or "outfits" or "funky_nocturne" or "nocturne") NightSheet();
if (only is "all" or "funky" or "outfits" or "funky_headliner" or "headliner") GalaSheet();
// The outfit for beating Mainstream Mantis: "hitmaker" only looks, "funky_hitmaker" writes it.
if (only is "hitmaker" or "funky_hitmaker") Portraits.HitmakerSheet(prev);
if (only is "all" or "funky" or "tricks") TrickSheet();
if (only == "tricks") foreach (var c in FunkyClips.Riot(FunkyLook.Classic)) for (int i = 0; i < c.Frames.Count; i++) Check("funky", c.Name, i, c.Frames[i].C, 192, 144);
if (only is "all" or "funky" or "bass") BassSheet();
if (only is "all" or "funky" or "cypher") CypherSheet();
if (only == "cypher") { foreach (var c in FunkyClips.Rap(FunkyLook.Classic)) for (int i = 0; i < c.Frames.Count; i++) Check("funky", c.Name, i, c.Frames[i].C, 192, 144); }
if (only == "tips") foreach (string s in FunkyClips.Tips()) Console.WriteLine(s);
if (only is "all" or "dummy") Deliver("dummy", "dummy", Dummy.W, Dummy.H, Dummy.All().ToList(), 4);
if (only is "all" or "dummy_tutor") { Deliver("dummy_tutor", "dummy_tutor", 192, 144, DummyTutor.Tutor().ToList(), 4); Deliver("dummy_samurai", "dummy_samurai", 192, 144, DummyTutor.Samurai().ToList(), 4); DummyTutor.Save(art, prev); }
if (only is "all" or "goat") Deliver("goat", "goat", 160, 160, GoatClips.All().ToList(), 4);
if (only is "all" or "hawk") { Deliver("hawk", "hawk", 192, 160, HawkClips.All().ToList(), 4); HawkFx.Save(art, prev); }
if (only is "all" or "crow") { var crow = CrowClips.All().ToList(); Deliver("crow", "crow", 192, 160, crow, 4); CrowFx.Save(art, prev, crow); }
if (only is "all" or "dub") { var dub = DubClips.All().ToList(); Deliver("dub", "dub", 256, 192, dub, 4); DubFx.Save(art, prev, dub); }
if (only is "all" or "rap") { var rap = RapClips.All().ToList(); Deliver("rap", "rap", 256, 192, rap, 4); RapFx.Save(art, prev, rap); }
if (only is "all" or "punk") { var punk = PunkClips.All().ToList(); Deliver("punk", "punk", 192, 144, punk, 4); PunkFx.Save(art, prev, punk); }
if (only is "all" or "owl") { var owl = OwlClips.All().ToList(); Deliver("owl", "owl", 256, 176, owl, 4); OwlFx.Save(art, prev, owl); }
if (only is "all" or "pop") { var pop = FlamingoClips.All().ToList(); Deliver("pop", "pop", 256, 176, pop, 4); PopFx.Save(art, prev, pop); }
// "pop_look <clips> <folder> <columns> <scale>" only looks, "pop_fx" writes her effects and copies.
if (only == "pop_look") foreach (var c in FlamingoClips.All().Where(c => args[1] == "all" || args[1].Split(',').Contains(c.Name))) { for (int i = 0; i < c.Frames.Count; i++) Check("pop", c.Name, i, c.Frames[i].C, 256, 176); PopFx.Sheet(c.Frames.Select(f => f.C).ToList(), int.Parse(args[3]), int.Parse(args[4]), 28, 200).SavePng(Path.Combine(args[2], c.Name + ".png")); }
if (only == "pop_fx") PopFx.Save(art, prev, FlamingoClips.All().ToList());
// "concert <folder>" only looks at play_loop next to the idle, "concert_save" writes that one clip of the four.
if (only is "concert" or "concert_save") foreach (var (id, w, h, cx, all) in new[] { ("owl", 256, 176, 128, OwlClips.All()), ("punk", 192, 144, 96, PunkClips.All()), ("pop", 256, 176, 128, FlamingoClips.All()), ("dub", 256, 192, 128, DubClips.All()) })
{
    var set = all.ToList(); if (only == "concert_save") { Deliver(id, id, w, h, set, 4, new[] { "play_loop" }); continue; }
    foreach (string name in new[] { "idle", "play_loop" }) { var c = set.First(q => q.Name == name); int a = w, b = 0, top = h; foreach (var f in c.Frames) for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (f.C.Get(x, y).A > 0) { a = Math.Min(a, x); b = Math.Max(b, x); top = Math.Min(top, y); } Console.WriteLine($"{id} {name}: {c.Frames.Count} at {c.Fps}, x {a - cx} to {b - cx}, top {top}"); if (name == "idle") continue; for (int i = 0; i < c.Frames.Count; i++) Check(id, name, i, c.Frames[i].C, w, h); PopFx.Sheet(c.Frames.Select(f => { var o = new PixelCanvas(w, 176); o.Blit(f.C, 0, 176 - h); return o; }).ToList(), 4, 3, 28, w - 56).SavePng(Path.Combine(args[1], id + "_play.png")); }
}
// "mantis" writes everything of Mainstream Mantis, "mantis_fx" only his effects and portraits.
if (only is "all" or "mantis") { Directory.CreateDirectory(Path.Combine(art, "Characters", "mantis")); var man = MantisClips.Everything().ToList(); Deliver("mantis", "mantis", 400, 176, man, 4); MantisTiming.Save(Path.Combine(art, "Characters", "mantis"), man); }
if (only is "all" or "mantis" or "mantis_fx") { MantisStrips.Save(art, prev); Portraits.SaveMantis(art, prev); }
// "mantis_covers" writes only the white and gold effects of his covers and sheets that compare them with the originals.
// The ten katanas. "katana_look <folder>" shows the masters large.
if (only == "katana_look") { FunkyKatanas.LookMasters(root, args[1] + "/masters.png"); FunkyKatanas.LookRack(root, args[1] + "/rack.png"); }
if (only == "katana_rack") FunkyKatanas.SaveRack(root, art);
if (only == "katana_survey") FunkyKatanas.Survey();
if (only == "katana_sheet") FunkyKatanas.Contact(args[1], args[2].Split(','), args[3] == "all" ? FunkyKatanas.Keys : args[3].Split(','), args[4].Split(','), int.Parse(args[5]), args.Length > 6 ? int.Parse(args[6]) : 104, args.Length > 7 ? int.Parse(args[7]) : 100);
if (only == "katana_proof") FunkyKatanas.Proof(args[1], Path.Combine(art, "Characters"));
if (only == "katana_save") foreach (var (id, look) in FunkyLooks()) { var all = FunkyClips.All(look).ToList(); Deliver(id, id, 192, 144, all, 4, all.Where(c => c.Name == "look_up" || c.Frames.Any(f => f.Swords.Count > 0)).Select(c => c.Name).ToArray()); }
if (only == "katana_export") { FunkyKatanas.Export(art, FunkyLooks()); FunkyKatanas.Icons(art, args[1]); }
if (only == "katana_strays") { FunkyKatanas.LookSmall(args[1]); FunkyKatanas.Strays(); }
if (only == "mantis_covers") MantisCovers.Save(art, prev);
// "mantis_only <clips>" writes just these clips of his (comma between them), the list of clips and the timing table.
if (only == "mantis_only") { var man = MantisClips.Everything().ToList(); Deliver("mantis", "mantis", 400, 176, man, 4, args[1].Split(",")); MantisTiming.Save(Path.Combine(art, "Characters", "mantis"), man); }
// "mantis_look <folder> [clips] [columns] [scale]" only looks.
if (only == "mantis_look") { if (args.Length < 3) { MantisFx.Look(args[1]); return 0; } foreach (var (pre, set) in new[] { ("", MantisClips.Everything()) }) { var l = set.Where(c => args[2] == "all" || args[2].Split(",").Contains(c.Name)).ToList(); foreach (var c in l) for (int i = 0; i < c.Frames.Count; i++) Check(pre + "mantis", c.Name, i, c.Frames[i].C, 400, 176); MantisFx.Clips(args[1], l, args[2], int.Parse(args[3]), int.Parse(args[4]), pre); } return bad; }
if (only is "all" or "funky" or "sorrows") OwlSheet();
if (only == "sorrows") foreach (var c in FunkyClips.Emo(FunkyLook.Classic)) for (int i = 0; i < c.Frames.Count; i++) Check("funky", c.Name, i, c.Frames[i].C, 192, 144);
// "owl_save" writes the six clips learned from Emo Owl for every outfit and leaves all other pictures alone.
if (only == "owl_save") foreach (var (id, look) in FunkyLooks()) Deliver(id, id, 192, 144, FunkyClips.All(look).ToList(), 4, FunkyClips.OwlNames);
// The six clips learned from Electro Pop Flamingo: "dance" only looks, "dance_save" writes them for every outfit and leaves all other pictures alone.
if (only is "all" or "funky" or "dance") DanceSheet();
if (only == "dance") foreach (var (id, look) in FunkyLooks()) foreach (var c in FunkyClips.Pop(look)) for (int i = 0; i < c.Frames.Count; i++) Check(id, c.Name, i, c.Frames[i].C, 192, 144);
if (only == "dance_save") foreach (var (id, look) in FunkyLooks()) Deliver(id, id, 192, 144, FunkyClips.All(look).ToList(), 4, FunkyClips.PopNames);
// The clips with the drawn sword: "drawn" checks them, "drawn_look <file> <outfit:katana,...> <clips> <columns> <scale> [ground]" only looks, "drawn_save" writes them for every outfit and leaves all other pictures alone.
if (only == "drawn") FunkyDrawnLook.Check();
if (only == "drawn_look") FunkyDrawnLook.Sheet(args[1], args[2].Split(",").Select(s => (s.Split(":")[1], FunkyLooks().First(l => l.Item1 == "funky" + s.Split(":")[0]).Item2)).ToList(), args[3].Split(","), int.Parse(args[4]), int.Parse(args[5]), args.Length > 6 ? args[6] : "3A3F55");
if (only == "drawn_save") foreach (var (id, look) in FunkyLooks()) { if (args.Length > 1 && !args[1].Split(",").Contains(id)) continue; var all = FunkyClips.All(look).ToList(); Deliver(id, id, 192, 144, all, 4, all.Select(c => c.Name).Where(FunkyClips.IsDrawnClip).ToArray()); }
// The seven clips learned from Mainstream Mantis: "signed" only looks, "signed_save" writes them for every outfit and leaves all other pictures alone.
if (only == "signed") { FunkyClips.MarkSigned(); foreach (var c in FunkyClips.Mantis(FunkyLook.Classic)) RemixSheet($"funky_mantis_{c.Name}", new() { c }, 144, 7); foreach (string s in FunkyClips.SignedSpots()) Console.WriteLine(s); }
if (only == "signed_save") foreach (var (id, look) in FunkyLooks()) Deliver(id, id, 192, 144, FunkyClips.All(look).ToList(), 4, FunkyClips.MantisNames);
// The wall and throw clips: "wall" only looks, "wall_save" writes them for every outfit and leaves all other pictures alone.
if (only == "wall") WallSheet();
if (only == "wall_save") foreach (var (id, look) in FunkyLooks()) Deliver(id, id, 192, 144, FunkyClips.All(look).ToList(), 4, FunkyClips.WallNames);
if (only is "all" or "props") Props.Save(art, prev);
if (only is "all" or "portraits") Portraits.Save(art, prev);
if (only is "all" or "portraits" or "funky_nocturne" or "nocturne") Portraits.SaveNocturne(art, prev);
if (only is "all" or "portraits" or "funky_headliner" or "headliner") Portraits.SaveHeadliner(art, prev);
return bad == 0 ? 0 : 1;

void Deliver(string id, string dir, int w, int h, List<Clip> clips, int cols, string[] images = null)
{
    var o = new List<string>(); var saves = new List<Action>();
    foreach (var c in clips)
    {
        for (int i = 0; i < c.Frames.Count; i++) Check(id, c.Name, i, c.Frames[i].C, w, h);
        bool write = images == null || images.Contains(c.Name);
        // a flourish holds many poses: the same picture is in the strip once, "order" says when it is shown
        var strip = c.Frames; string order = ""; if (c.Name.StartsWith("flourish_")) { strip = new(); var at = new List<int>(); foreach (var f in c.Frames) { int k = strip.FindIndex(s => Same(s, f)); if (k < 0) { k = strip.Count; strip.Add(f); } at.Add(k); } if (strip.Count < c.Frames.Count) order = $",\"order\":[{string.Join(",", at)}]"; else strip = c.Frames; }
        if (write) saves.Add(() => PixelCanvas.Strip(strip.Select(f => f.C).ToList()).SavePng(Path.Combine(art, "Characters", dir, $"{id}_{c.Name}.png")));
        o.Add($"    {{\"name\":\"{c.Name}\",\"file\":\"{id}_{c.Name}.png\",\"frames\":{c.Frames.Count},\"fps\":{c.Fps},\"loop\":{(c.Loop ? "true" : "false")}{order}}}");
        if (write) saves.Add(() => Sheet(c.Frames.Select(f => f.C).ToList(), w, h, cols, 4, false).SavePng(Path.Combine(prev, $"{id}_{c.Name}_4x.png")));
    }
    if (images == null) saves.Add(() => Sheet(clips.SelectMany(c => c.Frames.Select(f => f.C)).ToList(), w, h, 12, 1, true).SavePng(Path.Combine(prev, $"{id}_silhouettes.png")));
    Parallel.Invoke(saves.ToArray());
    File.WriteAllText(Path.Combine(art, "Characters", dir, $"{id}.anims.json"), $"{{\n  \"id\":\"{id}\",\"frameWidth\":{w},\"frameHeight\":{h},\"footY\":8,\n  \"clips\":[\n{string.Join(",\n", o)}\n  ]\n}}\n");
}

bool Same(Fig a, Fig b) => a.C.Px.AsSpan().SequenceEqual(b.C.Px) && a.Swords.Count == b.Swords.Count && (a.Swords.Count == 0 || a.Swords[^1] with { Order = 0 } == b.Swords[^1] with { Order = 0 });

// A clipped frame touches the cell border; anything below the foot line would sink into the floor.
void Check(string id, string clip, int i, PixelCanvas c, int w, int h)
{
    int edge = 0, under = 0;
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (c.Get(x, y).A > 0) { if (x == 0 || y == 0 || x == w - 1 || y == h - 1) edge++; if (y >= h - 7) under++; }
    if (edge + under > 0) { bad++; Console.WriteLine($"{id}.{clip}[{i}] edge {edge} under {under}"); }
}

(string, FunkyLook)[] FunkyLooks() => new[] { ("funky", FunkyLook.Classic), ("funky_saturday", FunkyLook.Saturday), ("funky_tour", FunkyLook.TourShirt), ("funky_neon", FunkyLook.NeonRider), ("funky_flannel", FunkyLook.FlannelDrifter), ("funky_stage", FunkyLook.MainStage), ("funky_golden", FunkyLook.GoldenEra), ("funky_riot", FunkyLook.RiotGear), ("funky_nocturne", FunkyLook.Nocturne), ("funky_headliner", FunkyLook.Headliner), ("funky_hitmaker", FunkyLook.Hitmaker) };

// Idle and air frames first, for size and foot line, then the new clips with the wall drawn in. Below: a few frames in every outfit.
void WallSheet()
{
    const int w = 124, h = 116, cols = 8; var f = FunkyClips.All(FunkyLook.Classic).ToDictionary(c => c.Name, c => c.Frames); var cells = new List<(PixelCanvas, bool)> { (f["idle"][0].C, false), (f["fall"][0].C, false) };
    foreach (string n in new[] { "wall_hang", "wall_slide" }) for (int i = 0; i < f[n].Count; i++) { int deep = 0; for (int y = 0; y < 144; y++) for (int x = 0; x < FunkyClips.WallX; x++) if (f[n][i].C.Get(x, y).A > 0) deep = Math.Max(deep, FunkyClips.WallX - x); if (deep > 2) Console.WriteLine($"{n}[{i}] {deep} px inside the wall"); }
    foreach (string n in FunkyClips.WallNames) { while (n is "wall_slide" or "wall_jump" or "throw" && cells.Count % cols != 0) cells.Add((null, false)); foreach (var g in f[n]) cells.Add((g.C, n.StartsWith("wall"))); }
    while (cells.Count % cols != 0) cells.Add((null, false));
    foreach (var (n, i) in new[] { ("wall_hang", 0), ("wall_slide", 1), ("wall_jump", 2), ("throw", 1) }) foreach (var (_, l) in FunkyLooks()) cells.Add((FunkyClips.Preview(l, n, i), n.StartsWith("wall")));
    var o = new PixelCanvas(cols * w, (cells.Count + cols - 1) / cols * h);
    for (int i = 0; i < cells.Count; i++)
    {
        var (c, wall) = cells[i]; if (c == null) continue; var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex((i + i / cols) % 2 == 0 ? "14131A" : "1A1C26")); t.Rect(0, h - 4, w, 1, Rgba.Hex("2C5E5B"));
        t.Blit(c, -44, h - 4 - 136); if (wall) for (int y = 0; y < h; y++) for (int x = 0; x < FunkyClips.WallX - 44; x++) t.Set(x, y, Rgba.Lerp(t.Get(x, y), Rgba.Hex("5A6472"), t.Get(x, y) == Rgba.Hex("14131A") || t.Get(x, y) == Rgba.Hex("1A1C26") ? .7 : 0));
        o.Blit(t, i % cols * w, i / cols * h);
    }
    o.SavePng(Path.Combine(prev, "funky_wall_1x.png")); o.Upscale(2).SavePng(Path.Combine(prev, "funky_wall_2x.png"));
    foreach (var (n, from, count) in new[] { ("a", 0, 16), ("b", 16, 24) }) { var part = new PixelCanvas(cols * w / 2, count / 4 * h); for (int i = 0; i < count; i++) if (cells[from + i].Item1 != null) for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) part.Set(i % 4 * w + x, i / 4 * h + y, o.Get((from + i) % cols * w + x, (from + i) / cols * h + y)); part.Upscale(4).SavePng(Path.Combine(prev, $"funky_wall_{n}_4x.png")); }
}

// Every expression, close up, on the colors he has to stand out from: metal stages (top) and Shrine (bottom).
void Faces()
{
    var f = FunkyClips.All(FunkyLook.Classic).ToDictionary(c => c.Name, c => c.Frames); var o = new PixelCanvas(80 * 4, 160);
    var pick = new[] { f["idle"][0].C, f["victory"][^1].C, f["quick_draw"][4].C, f["hurt"][0].C };
    for (int i = 0; i < 8; i++) { var t = new PixelCanvas(80, 80); t.Fill(Rgba.Hex(i < 4 ? i % 2 == 0 ? "2A1014" : "4A1A18" : i % 2 == 0 ? "12302F" : "1F5A57")); t.Blit(pick[i % 4], -58, -60); o.Blit(t, i % 4 * 80, i / 4 * 80); }
    o.Upscale(6).SavePng(Path.Combine(prev, "funky_faces_6x.png"));
}

// The goat remixes in one picture, a row or two per clip, cropped to the busy part of the cell. The gold tick marks frames that start a hit.
void MetalSheet() => RemixSheet("funky_metal", FunkyClips.Metal(FunkyLook.Classic).ToList());
void SynthSheet() => RemixSheet("funky_synth", FunkyClips.Synth(FunkyLook.Classic).ToList());
void GrungeSheet() => RemixSheet("funky_grunge", FunkyClips.Grunge(FunkyLook.Classic).ToList());
void BassSheet() => RemixSheet("funky_bass", FunkyClips.Bass(FunkyLook.Classic).ToList(), 140);
// The MC Bamboo remixes, one picture per clip, big enough to judge every frame.
void CypherSheet() { foreach (var c in FunkyClips.Rap(FunkyLook.Classic)) RemixSheet($"funky_rap_{c.Name}", new() { c }, 136, 6); }
// The Punk Rat remixes, one picture per clip.
void TrickSheet() { FunkyClips.MarkTricks(); foreach (var c in FunkyClips.Riot(FunkyLook.Classic)) RemixSheet($"funky_punk_{c.Name}", new() { c }, 140, 6); foreach (string s in FunkyClips.TrickSpots()) Console.WriteLine(s); }
// Riot Gear between the two it could be mistaken for: the band shirt above, the flannel below. Then close up in the six new clips.
void RiotSheet()
{
    var pick = new[] { ("idle", 0), ("idle", 6), ("run", 1), ("run", 4), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 4), ("cyclone", 6), ("victory", 17), ("iron_guard", 11), ("remix_meltdown", 10), ("remix_wub_wub_waltz", 29), ("remix_freestyle_2", 17), ("remix_anarchy", 14), ("parry_hit", 6) };
    const int w = 130, h = 116, cols = 8; var sets = new[] { FunkyLook.TourShirt, FunkyLook.RiotGear, FunkyLook.FlannelDrifter }.Select(l => FunkyClips.All(l).ToDictionary(c => c.Name, c => c.Frames)).ToArray(); string[] back = { "14131A", "1F5A57" };
    var o = new PixelCanvas(cols * w, pick.Length / cols * 3 * h);
    for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 3; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(back[i / cols])); t.Blit(sets[k][pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 3 + k) * h); }
    o.Upscale(3).SavePng(Path.Combine(prev, "funky_riot_vs_3x.png")); o.SavePng(Path.Combine(prev, "funky_riot_vs_1x.png"));
    var near = new PixelCanvas(4 * 104, 2 * 116); int n = 0; foreach (var (c, i) in new[] { ("idle", 0), ("run", 1), ("fall", 0), ("rake", 4), ("quick_draw", 4), ("hurt", 0), ("remix_cheap_shot", 9), ("remix_anarchy", 31) }) { var t = new PixelCanvas(104, 116); t.Fill(Rgba.Hex(n % 2 == 0 ? "14131A" : "2A1A36")); t.Blit(sets[1][c][i].C, -44, 112 - 136); near.Blit(t, n % 4 * 104, n / 4 * 116); n++; }
    near.Upscale(6).SavePng(Path.Combine(prev, "funky_riot_close_6x.png"));
}
// The Emo Owl remixes, one picture per clip.
void OwlSheet() { FunkyClips.MarkSorrows(); foreach (var c in FunkyClips.Emo(FunkyLook.Classic)) RemixSheet($"funky_owl_{c.Name}", new() { c }, 140, 6); foreach (string s in FunkyClips.SorrowSpots()) Console.WriteLine(s); }
// The Electro Pop Flamingo remixes, one picture per clip.
void DanceSheet() { FunkyClips.MarkBeats(); foreach (var c in FunkyClips.Pop(FunkyLook.Classic)) RemixSheet($"funky_pop_{c.Name}", new() { c }, 144, 6); foreach (string s in FunkyClips.BeatSpots()) Console.WriteLine(s); }
// Nocturne with everything else that is dark around it, then close up, then in the clips it came with.
void NightSheet()
{
    var pick = new[] { ("idle", 0), ("idle", 6), ("run", 1), ("run", 4), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 4), ("cyclone", 6), ("victory", 17), ("iron_guard", 11), ("remix_silent_wing", 9), ("remix_falling_feather", 9), ("remix_moonlit_lament", 20), ("remix_midnight_waltz", 6), ("remix_final_goodbye", 22) };
    const int w = 130, h = 116, cols = 8; var sets = new[] { FunkyLook.RiotGear, FunkyLook.Nocturne, FunkyLook.MainStage, FunkyLook.TourShirt }.Select(l => FunkyClips.All(l).ToDictionary(c => c.Name, c => c.Frames)).ToArray(); string[] back = { "14131A", "2A1420" };
    var o = new PixelCanvas(cols * w, pick.Length / cols * 4 * h);
    for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 4; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(back[i / cols])); t.Blit(sets[k][pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 4 + k) * h); }
    o.Upscale(3).SavePng(Path.Combine(prev, "funky_nocturne_vs_3x.png")); o.SavePng(Path.Combine(prev, "funky_nocturne_vs_1x.png"));
    var near = new PixelCanvas(6 * 120, 3 * 120); int n = 0; foreach (var (c, i) in new[] { ("idle", 0), ("run", 1), ("fall", 0), ("rake", 4), ("quick_draw", 4), ("hurt", 0), ("jump", 3), ("heal", 3), ("wall_hang", 0), ("death", 9), ("cyclone", 6), ("dodge", 2), ("remix_silent_wing", 9), ("remix_falling_feather", 9), ("remix_moonlit_lament", 20), ("remix_midnight_waltz", 6), ("remix_final_goodbye", 22), ("shadow_glide", 8) }) { var t = new PixelCanvas(120, 120); t.Fill(Rgba.Hex(n % 2 == 0 ? "14131A" : "24304A")); t.Blit(sets[1][c][i].C, -36, 116 - 136); near.Blit(t, n % 6 * 120, n / 6 * 120); n++; }
    var face = new PixelCanvas(5 * 52, 52); n = 0; foreach (var (c, i) in new[] { ("idle", 0), ("victory", 17), ("quick_draw", 4), ("run", 1), ("hurt", 0) }) { var t = new PixelCanvas(52, 52); t.Fill(Rgba.Hex("24304A")); t.Blit(sets[1][c][i].C, -74, -50); face.Blit(t, n++ * 52, 0); } face.Upscale(9).SavePng(Path.Combine(prev, "funky_nocturne_faces_9x.png"));
    near.Upscale(4).SavePng(Path.Combine(prev, "funky_nocturne_close_4x.png"));
}
// Headliner between the two it could be mistaken for: the white disco suit above, the festival kimono below. Then close up, then his face.
void GalaSheet()
{
    var pick = new[] { ("idle", 0), ("idle", 6), ("run", 1), ("run", 4), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 4), ("cyclone", 6), ("victory", 17), ("iron_guard", 11), ("remix_spotlight_step", 9), ("remix_flash_dance", 12), ("remix_glitter_burst", 23), ("remix_star_spin", 14), ("remix_supernova_finale", 32) };
    const int w = 130, h = 122, cols = 8; var sets = new[] { FunkyLook.Saturday, FunkyLook.Headliner, FunkyLook.MainStage }.Select(l => FunkyClips.All(l).ToDictionary(c => c.Name, c => c.Frames)).ToArray(); string[] back = { "14131A", "3A1446" };
    var o = new PixelCanvas(cols * w, pick.Length / cols * 3 * h);
    for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 3; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(back[i / cols])); t.Blit(sets[k][pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 3 + k) * h); }
    o.Upscale(3).SavePng(Path.Combine(prev, "funky_headliner_vs_3x.png")); o.SavePng(Path.Combine(prev, "funky_headliner_vs_1x.png"));
    var near = new PixelCanvas(6 * 124, 3 * 124); int n = 0; foreach (var (c, i) in new[] { ("idle", 0), ("run", 1), ("fall", 0), ("rake", 4), ("quick_draw", 4), ("hurt", 0), ("jump", 3), ("heal", 3), ("wall_hang", 0), ("death", 9), ("cyclone", 6), ("dodge", 2), ("remix_spotlight_step", 9), ("remix_flash_dance", 18), ("remix_glitter_burst", 13), ("remix_star_spin", 4), ("remix_supernova_finale", 15), ("remix_midnight_waltz", 6) }) { var t = new PixelCanvas(124, 124); t.Fill(Rgba.Hex(n % 2 == 0 ? "14131A" : "3A1446")); t.Blit(sets[1][c][i].C, -34, 120 - 136); near.Blit(t, n % 6 * 124, n / 6 * 124); n++; }
    var face = new PixelCanvas(5 * 60, 60); n = 0; foreach (var (c, i) in new[] { ("idle", 0), ("victory", 17), ("quick_draw", 4), ("remix_supernova_finale", 33), ("hurt", 0) }) { var t = new PixelCanvas(60, 60); t.Fill(Rgba.Hex("24304A")); t.Blit(sets[1][c][i].C, -70, -44); face.Blit(t, n++ * 60, 0); } face.Upscale(8).SavePng(Path.Combine(prev, "funky_headliner_faces_8x.png"));
    near.Upscale(4).SavePng(Path.Combine(prev, "funky_headliner_close_4x.png"));
}
void RemixSheet(string file, List<Clip> clips, int h = 112, int cols = 10)
{
    const int w = 168; int rows = clips.Sum(c => (c.Frames.Count + cols - 1) / cols), r = 0;
    var o = new PixelCanvas(cols * w, rows * h); o.Fill(Rgba.Hex("0B1418"));
    foreach (var c in clips)
    {
        for (int i = 0; i < c.Frames.Count; i++)
        {
            int x = i % cols * w, y = (r + i / cols) * h; var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex((i + i / cols) % 2 == 0 ? "12302F" : "173A3A")); t.Rect(0, h - 4, w, 1, Rgba.Hex("2C5E5B"));
            t.Blit(c.Frames[i].C, -12, h - 4 - 136); if (FunkyClips.Contacts[c.Name].Contains(i)) t.Rect(2, 2, 10, 4, CorePalette.Lava); o.Blit(t, x, y);
        }
        r += (c.Frames.Count + cols - 1) / cols;
    }
    o.Upscale(3).SavePng(Path.Combine(prev, $"{file}_3x.png")); o.SavePng(Path.Combine(prev, $"{file}_1x.png"));
}

// Same frame, both outfits: classic above, Saturday Night below. Rows alternate the dark arena and the teal Shrine.
void Outfits()
{
    var pick = new[] { ("idle", 0), ("idle", 3), ("run", 1), ("run", 4), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 3), ("cyclone", 6), ("remix_horn_rush", 5), ("remix_forge_hammer", 5), ("remix_steel_tempest", 7), ("remix_apocalypse", 15), ("iron_guard", 11), ("hurt", 0), ("victory", 17) };
    const int w = 130, h = 112, cols = 4; var a = FunkyClips.All(FunkyLook.Classic).ToDictionary(c => c.Name, c => c.Frames); var b = FunkyClips.All(FunkyLook.Saturday).ToDictionary(c => c.Name, c => c.Frames);
    var o = new PixelCanvas(cols * w, pick.Length / cols * 2 * h);
    for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 2; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(i / cols % 2 == 0 ? "1A1014" : "1F5A57")); t.Blit((k == 0 ? a : b)[pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 2 + k) * h); }
    o.Upscale(4).SavePng(Path.Combine(prev, "funky_outfits_4x.png")); o.SavePng(Path.Combine(prev, "funky_outfits_1x.png"));
}

// The two boss outfits: Tour Shirt above, Neon Rider below, on the darkest stages they are worn on.
void BossOutfits()
{
    var pick = new[] { ("idle", 0), ("idle", 6), ("run", 1), ("run", 4), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 4), ("cyclone", 6), ("remix_forge_hammer", 5), ("remix_steel_tempest", 7), ("iron_guard", 11), ("remix_afterimage_array", 5), ("remix_prism_spiral", 17), ("remix_final_transmission", 13), ("victory", 17) };
    const int w = 130, h = 112, cols = 4; var a = FunkyClips.All(FunkyLook.TourShirt).ToDictionary(c => c.Name, c => c.Frames); var b = FunkyClips.All(FunkyLook.NeonRider).ToDictionary(c => c.Name, c => c.Frames);
    var o = new PixelCanvas(cols * w, pick.Length / cols * 2 * h); string[] back = { "120C12", "0A0B24", "1F5A57", "1C1650" };
    for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 2; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(back[i / cols])); t.Blit((k == 0 ? a : b)[pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 2 + k) * h); }
    o.Upscale(4).SavePng(Path.Combine(prev, "funky_boss_outfits_4x.png")); o.SavePng(Path.Combine(prev, "funky_boss_outfits_1x.png"));
}

// Tour Shirt above, Flannel Drifter below: the two must never be mistaken for each other.
void FlannelSheet()
{
    var pick = new[] { ("idle", 0), ("idle", 6), ("run", 1), ("run", 4), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 4), ("cyclone", 6), ("remix_rust_cut", 4), ("remix_steel_tempest", 7), ("iron_guard", 11), ("remix_meltdown", 10), ("remix_broken_chord", 19), ("remix_last_encore", 26), ("victory", 17) };
    const int w = 130, h = 112, cols = 4; var a = FunkyClips.All(FunkyLook.TourShirt).ToDictionary(c => c.Name, c => c.Frames); var b = FunkyClips.All(FunkyLook.FlannelDrifter).ToDictionary(c => c.Name, c => c.Frames);
    var o = new PixelCanvas(cols * w, pick.Length / cols * 2 * h); string[] back = { "23282A", "4A5150", "1F5A57", "14130F" };
    for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 2; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(back[i / cols])); t.Blit((k == 0 ? a : b)[pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 2 + k) * h); }
    o.Upscale(4).SavePng(Path.Combine(prev, "funky_flannel_vs_tour_4x.png")); o.SavePng(Path.Combine(prev, "funky_flannel_vs_tour_1x.png"));
}

// Golden Era close up in the poses that bend the cloth most.
void GoldenClose() { var f = FunkyClips.Rap(FunkyLook.GoldenEra).Concat(FunkyClips.All(FunkyLook.GoldenEra).Where(c => c.Name is "idle" or "run" or "iron_guard")).ToList(); var o = new PixelCanvas(6 * 140, 4 * 116); int n = 0; foreach (var (c, i) in new[] { ("idle", 0), ("run", 1), ("run", 4), ("iron_guard", 5), ("remix_mic_check", 4), ("remix_mic_check", 9), ("remix_flow_state", 6), ("remix_flow_state", 18), ("remix_flow_state", 21), ("remix_bar_breaker", 5), ("remix_bar_breaker", 9), ("remix_bar_breaker", 18), ("remix_bar_breaker", 25), ("remix_freestyle", 5), ("remix_freestyle", 8), ("remix_freestyle_2", 6), ("remix_freestyle_2", 17), ("remix_freestyle_2", 28), ("remix_freestyle_3", 12), ("remix_freestyle_3", 36), ("remix_final_verse", 5), ("remix_final_verse", 16), ("parry", 4), ("parry_hit", 0) }) { var t = new PixelCanvas(140, 116); t.Fill(Rgba.Hex(n % 2 == 0 ? "1C1E24" : "1F5A57")); t.Blit(f.First(x => x.Name == c).Frames[i].C, -26, 112 - 136); o.Blit(t, n % 6 * 140, n / 6 * 116); n++; } o.Upscale(3).SavePng(Path.Combine(prev, "funky_golden_close_3x.png")); }

// Golden Era in the middle, the two it could be mistaken for around it: the band shirt above, the classic below.
void GoldenSheet()
{
    var pick = new[] { ("idle", 0), ("run", 1), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 4), ("cyclone", 6), ("victory", 17), ("remix_mic_check", 5), ("remix_flow_state", 7), ("remix_bar_breaker", 8), ("remix_freestyle", 4), ("remix_freestyle_2", 17), ("remix_freestyle_3", 35), ("remix_final_verse", 15), ("parry_hit", 6) };
    const int w = 130, h = 116, cols = 8; var sets = new[] { FunkyLook.TourShirt, FunkyLook.GoldenEra, FunkyLook.Classic }.Select(l => FunkyClips.All(l).ToDictionary(c => c.Name, c => c.Frames)).ToArray(); string[] back = { "1C1E24", "1F5A57" };
    var o = new PixelCanvas(cols * w, pick.Length / cols * 3 * h);
    for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 3; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(back[i / cols])); t.Blit(sets[k][pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 3 + k) * h); }
    o.Upscale(3).SavePng(Path.Combine(prev, "funky_golden_vs_3x.png")); o.SavePng(Path.Combine(prev, "funky_golden_vs_1x.png"));
}

// Main Stage in the middle, the two it could be mistaken for around it: Neon Rider above, Saturday Night below.
void StageSheet()
{
    var pick = new[] { ("idle", 0), ("idle", 6), ("run", 1), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 4), ("cyclone", 6), ("remix_bass_drop", 23), ("remix_bass_drop", 31), ("remix_wub_wub_waltz", 4), ("remix_wub_wub_waltz", 29), ("remix_subwoofer_swing", 23), ("remix_earthshaker", 2), ("iron_guard", 11), ("victory", 17) };
    const int w = 130, h = 112, cols = 8; var sets = new[] { FunkyLook.NeonRider, FunkyLook.MainStage, FunkyLook.Saturday }.Select(l => FunkyClips.All(l).ToDictionary(c => c.Name, c => c.Frames)).ToArray(); string[] back = { "0D0B1E", "1F5A57" };
    var o = new PixelCanvas(cols * w, pick.Length / cols * 3 * h);
    for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 3; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(back[i / cols])); t.Blit(sets[k][pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 3 + k) * h); }
    o.Upscale(3).SavePng(Path.Combine(prev, "funky_stage_vs_3x.png")); o.SavePng(Path.Combine(prev, "funky_stage_vs_1x.png"));
}

static PixelCanvas Sheet(List<PixelCanvas> f, int w, int h, int cols, int k, bool black)
{
    int rows = (f.Count + cols - 1) / cols; var o = new PixelCanvas(Math.Min(cols, f.Count) * w, rows * h);
    for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) o.Px[y * o.Width + x] = black ? Rgba.Hex("7F9A98") : (x / w + y / h) % 2 == 0 ? CorePalette.Midnight : Rgba.Hex("173A3A");
    if (!black) for (int r = 0; r < rows; r++) o.Rect(0, r * h + h - 8, o.Width, 1, Rgba.Hex("2C5E5B"));
    for (int i = 0; i < f.Count; i++) o.Blit(black ? f[i].Silhouette(new(0, 0, 0)) : f[i], i % cols * w, i / cols * h);
    return k == 1 ? o : o.Upscale(k);
}

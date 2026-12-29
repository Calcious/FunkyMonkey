using ForgeCore;
using CharacterForge;

string root = AppContext.BaseDirectory; while (!Directory.Exists(Path.Combine(root, "ForgeCore"))) root = Path.GetDirectoryName(root);
string prev = Path.Combine(root, "CharacterForge", "preview"), art = Path.Combine(root, "..", "Assets", "Art");
string only = args.Length > 0 ? args[0] : "all"; int bad = 0;

if (only is "all" or "funky") { Deliver("funky", "funky", 192, 144, FunkyClips.All(FunkyLook.Classic).ToList(), 4); Faces(); MetalSheet(); SynthSheet(); GrungeSheet(); }
if (only is "all" or "funky" or "outfits") { Deliver("funky_saturday", "funky_saturday", 192, 144, FunkyClips.All(FunkyLook.Saturday).ToList(), 4); Outfits(); }
foreach (var (id, look) in new[] { ("funky_tour", FunkyLook.TourShirt), ("funky_neon", FunkyLook.NeonRider), ("funky_flannel", FunkyLook.FlannelDrifter) }) if (only is "all" or "funky" or "outfits" || only == id) Deliver(id, id, 192, 144, FunkyClips.All(look).ToList(), 4);
if (only is "all" or "funky" or "outfits") BossOutfits();
if (only is "all" or "funky" or "outfits" or "funky_flannel") FlannelSheet();
if (only == "grunge") GrungeSheet();
if (only == "tips") foreach (string s in FunkyClips.Tips()) Console.WriteLine(s);
if (only is "all" or "goat") Deliver("goat", "goat", 160, 160, GoatClips.All().ToList(), 4);
if (only is "all" or "hawk") { Deliver("hawk", "hawk", 192, 160, HawkClips.All().ToList(), 4); HawkFx.Save(art, prev); }
if (only is "all" or "crow") { var crow = CrowClips.All().ToList(); Deliver("crow", "crow", 192, 160, crow, 4); CrowFx.Save(art, prev, crow); }
if (only is "all" or "props") Props.Save(art, prev);
if (only is "all" or "portraits") Portraits.Save(art, prev);
return bad == 0 ? 0 : 1;

void Deliver(string id, string dir, int w, int h, List<Clip> clips, int cols)
{
    var o = new List<string>(); var saves = new List<Action>();
    foreach (var c in clips)
    {
        for (int i = 0; i < c.Frames.Count; i++) Check(id, c.Name, i, c.Frames[i].C, w, h);
        saves.Add(() => PixelCanvas.Strip(c.Frames.Select(f => f.C).ToList()).SavePng(Path.Combine(art, "Characters", dir, $"{id}_{c.Name}.png")));
        o.Add($"    {{\"name\":\"{c.Name}\",\"file\":\"{id}_{c.Name}.png\",\"frames\":{c.Frames.Count},\"fps\":{c.Fps},\"loop\":{(c.Loop ? "true" : "false")}}}");
        saves.Add(() => Sheet(c.Frames.Select(f => f.C).ToList(), w, h, cols, 4, false).SavePng(Path.Combine(prev, $"{id}_{c.Name}_4x.png")));
    }
    saves.Add(() => Sheet(clips.SelectMany(c => c.Frames.Select(f => f.C)).ToList(), w, h, 12, 1, true).SavePng(Path.Combine(prev, $"{id}_silhouettes.png")));
    Parallel.Invoke(saves.ToArray());
    File.WriteAllText(Path.Combine(art, "Characters", dir, $"{id}.anims.json"), $"{{\n  \"id\":\"{id}\",\"frameWidth\":{w},\"frameHeight\":{h},\"footY\":8,\n  \"clips\":[\n{string.Join(",\n", o)}\n  ]\n}}\n");
}

// A clipped frame touches the cell border; anything below the foot line would sink into the floor.
void Check(string id, string clip, int i, PixelCanvas c, int w, int h)
{
    int edge = 0, under = 0;
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (c.Get(x, y).A > 0) { if (x == 0 || y == 0 || x == w - 1 || y == h - 1) edge++; if (y >= h - 7) under++; }
    if (edge + under > 0) { bad++; Console.WriteLine($"{id}.{clip}[{i}] edge {edge} under {under}"); }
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
void RemixSheet(string file, List<Clip> clips)
{
    const int w = 168, h = 112, cols = 10; int rows = clips.Sum(c => (c.Frames.Count + cols - 1) / cols), r = 0;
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

static PixelCanvas Sheet(List<PixelCanvas> f, int w, int h, int cols, int k, bool black)
{
    int rows = (f.Count + cols - 1) / cols; var o = new PixelCanvas(Math.Min(cols, f.Count) * w, rows * h);
    for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) o.Px[y * o.Width + x] = black ? Rgba.Hex("7F9A98") : (x / w + y / h) % 2 == 0 ? CorePalette.Midnight : Rgba.Hex("173A3A");
    if (!black) for (int r = 0; r < rows; r++) o.Rect(0, r * h + h - 8, o.Width, 1, Rgba.Hex("2C5E5B"));
    for (int i = 0; i < f.Count; i++) o.Blit(black ? f[i].Silhouette(new(0, 0, 0)) : f[i], i % cols * w, i / cols * h);
    return k == 1 ? o : o.Upscale(k);
}

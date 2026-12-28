using ForgeCore;
using CharacterForge;

string root = AppContext.BaseDirectory; while (!Directory.Exists(Path.Combine(root, "ForgeCore"))) root = Path.GetDirectoryName(root);
string prev = Path.Combine(root, "CharacterForge", "preview"), art = Path.Combine(root, "..", "Assets", "Art");
string only = args.Length > 0 ? args[0] : "all"; int bad = 0;

if (only is "all" or "funky") Deliver("funky", "funky", 96, FunkyClips.All().ToList(), 4);
if (only is "all" or "goat") Deliver("goat", "goat", 160, GoatClips.All().ToList(), 4);
if (only is "all" or "props") Props.Save(art, prev);
if (only is "all" or "portraits") Portraits.Save(art, prev);
if (only is "test") { var f = GoatRig.Draw(new GoatPose()); var t = new PixelCanvas(320, 160); t.Fill(CorePalette.Midnight); t.Blit(f.C, 0, 0); t.Blit(f.C.Silhouette(new(0, 0, 0)), 160, 0); t.Upscale(5).SavePng(Path.Combine(prev, "test.png")); }
return bad == 0 ? 0 : 1;

void Deliver(string id, string dir, int size, List<Clip> clips, int cols)
{
    var o = new List<string>(); var saves = new List<Action>();
    foreach (var c in clips)
    {
        for (int i = 0; i < c.Frames.Count; i++) Check(id, c.Name, i, c.Frames[i].C, size);
        saves.Add(() => PixelCanvas.Strip(c.Frames.Select(f => f.C).ToList()).SavePng(Path.Combine(art, "Characters", dir, $"{id}_{c.Name}.png")));
        o.Add($"    {{\"name\":\"{c.Name}\",\"file\":\"{id}_{c.Name}.png\",\"frames\":{c.Frames.Count},\"fps\":{c.Fps},\"loop\":{(c.Loop ? "true" : "false")}}}");
        saves.Add(() => Sheet(c.Frames.Select(f => f.C).ToList(), size, cols, 4, false).SavePng(Path.Combine(prev, $"{id}_{c.Name}_4x.png")));
    }
    saves.Add(() => Sheet(clips.SelectMany(c => c.Frames.Select(f => f.C)).ToList(), size, 16, 1, true).SavePng(Path.Combine(prev, $"{id}_silhouettes.png")));
    Parallel.Invoke(saves.ToArray());
    File.WriteAllText(Path.Combine(art, "Characters", dir, $"{id}.anims.json"), $"{{\n  \"id\":\"{id}\",\"frameWidth\":{size},\"frameHeight\":{size},\"footY\":8,\n  \"clips\":[\n{string.Join(",\n", o)}\n  ]\n}}\n");
}

// A clipped frame touches the cell border; anything below the foot line would sink into the floor.
void Check(string id, string clip, int i, PixelCanvas c, int size)
{
    int edge = 0, under = 0;
    for (int k = 0; k < size; k++) { foreach (var (x, y) in new[] { (k, 0), (k, size - 1), (0, k), (size - 1, k) }) if (c.Get(x, y).A > 0) edge++; for (int y = size - 7; y < size; y++) if (c.Get(k, y).A > 0) under++; }
    if (edge + under > 0) { bad++; Console.WriteLine($"{id}.{clip}[{i}] edge {edge} under {under}"); }
}

static PixelCanvas Sheet(List<PixelCanvas> f, int size, int cols, int k, bool black)
{
    int rows = (f.Count + cols - 1) / cols; var o = new PixelCanvas(Math.Min(cols, f.Count) * size, rows * size);
    for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) o.Px[y * o.Width + x] = black ? Rgba.Hex("7F9A98") : (x / size + y / size) % 2 == 0 ? CorePalette.Midnight : Rgba.Hex("173A3A");
    if (!black) for (int r = 0; r < rows; r++) o.Rect(0, r * size + size - 8, o.Width, 1, Rgba.Hex("2C5E5B"));
    for (int i = 0; i < f.Count; i++) o.Blit(black ? f[i].Silhouette(new(0, 0, 0)) : f[i], i % cols * size, i / cols * size);
    return k == 1 ? o : o.Upscale(k);
}

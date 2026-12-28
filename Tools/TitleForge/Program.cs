using ForgeCore;
using FunkyMonkey.UI;
using TitleForge;

// Run: dotnet run --project Tools/TitleForge -c Release
var dir = new DirectoryInfo(AppContext.BaseDirectory);
while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "Assets"))) dir = dir.Parent;
string root = dir.FullName, prev = Path.Combine(root, "Tools", "TitleForge", "preview"), art = Path.Combine(root, "Assets", "Art", "Title", "Resources", "Title");
if (args.Length > 0 && args[0] == "crop") { Tool.Crop(UiForge.PngReader.Load(args[1]), args[2..6].Select(int.Parse).ToArray(), int.Parse(args[6]), args[7], args.Length < 9); return; }

var src = UiForge.PngReader.Load(Path.Combine(root, "Assets/Sprites/UI/MainMenuBackground.png"));
var cut = new Slicer(src); cut.Cut();
string[] names = { "sky", "back", "middle", "front", "foreground" };
var layers = names.Select((n, i) => { var c = cut.Layer(i); c.SavePng(Path.Combine(art, $"title_{n}.png")); return c; }).ToArray();

// Checks: the stack at rest is the original, and the worst offsets show no holes.
var rest = Tool.Stack(layers, (0, 0, 0)); int diff = 0; for (int i = 0; i < src.Px.Length; i++) if (src.Px[i] != rest.Px[i]) diff++;
Console.WriteLine($"rest differs in {diff} pixels");
var map = new PixelCanvas(1024, 1024); Rgba[] tint = { new(40, 60, 70), new(230, 170, 40), new(40, 200, 120), new(240, 40, 130), new(80, 120, 255) };
for (int i = 0; i < map.Px.Length; i++) map.Px[i] = Rgba.Lerp(src.Px[i], tint[cut.Id[i]], .45); map.SavePng(Path.Combine(prev, "map.png"));
foreach (var (n, x, y) in new[] { ("left", -1.0, 1.0), ("right", 1.0, -1.0) }) Tool.Stack(layers, (x, y, 1)).SavePng(Path.Combine(prev, $"shift_{n}.png"));

var effects = Effects.All(src, layers[0]);
foreach (var (n, c) in effects) c.SavePng(Path.Combine(art, $"title_{n}.png"));

// Previews: menu pixels are lifted from UiForge's title mock (rendered over the plain picture), where they differ from it.
var mockPath = Path.Combine(root, "Tools", "UiForge", "preview", "title.png"); var menu = new PixelCanvas(640, 360);
if (File.Exists(mockPath))
{
    var mock = UiForge.PngReader.Load(mockPath); int k = mock.Width / 640; var plain = UiForge.PngReader.Sample(src, 0, 0, 1024, 576, 640, 360);
    for (int y = 0; y < 360; y++) for (int x = 0; x < 640; x++) { var a = mock.Get(x * k, y * k); var b = plain.Get(x, y); if (y > 185 && Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B) > 24) menu.Px[y * 640 + x] = a with { A = 255 }; }
}
var scene = new Scene(layers, effects, menu);
void Shot(string n, float t, double lx, double ly, bool calm = false, double pan = 0, (double, double)? force = null, bool m = true, bool fx = true) => scene.Render(t, lx, ly, calm, pan, force, m, fx).SavePng(Path.Combine(prev, $"title_{n}.png"));
Shot("flick", 1.27f, 0, 0); Shot("bass", 5.3f, 0, 0, m: false); Shot("rest", 2.45f, 0, 0); Shot("left", 7.9f, -1, 0); Shot("reduced", 7.9f, 0, 0, true); Shot("pan", .3f, 0, 0, false, 80);
Shot("max_a", 5.5f, 0, 0, force: (1, 1), m: false); Shot("max_b", 23.7f, 0, 0, force: (-1, -1), m: false); Shot("max_layers", 23.7f, 0, 0, force: (-1, -1), m: false, fx: false);

int dips = 0, most = 0; var recent = new Queue<float>(); bool dark = false;
for (float t = 0; t < 600; t += .005f)
{
    float d = Enumerable.Range(0, TitleMotion.LetterCount).Max(i => TitleMotion.Dim(i, t, false)); if (d > .1f && !dark) { recent.Enqueue(t); dips++; } dark = d > .1f;
    while (recent.Count > 0 && recent.Peek() < t - 1) recent.Dequeue(); most = Math.Max(most, recent.Count);
}
Console.WriteLine($"neon: {dips} dips in 10 minutes, at most {most} in any second");

static class Tool
{
    /// <summary>Layers offset in whole key-art pixels at the runtime depths; k = 1 is the largest shift.</summary>
    public static PixelCanvas Stack(PixelCanvas[] l, (double x, double y, double k) s)
    {
        double[] depth = { -3, 0, 3.5, 7.5, 11 }; var o = new PixelCanvas(1024, 1024); // canvas units, 1.6 key-art px each
        for (int i = 0; i < l.Length; i++) { int dx = (int)Math.Round(depth[i] * 1.6 * s.x * s.k), dy = (int)Math.Round(depth[i] * 1.6 * .4 * s.y * s.k); for (int y = 0; y < 1024; y++) for (int x = 0; x < 1024; x++) { var p = l[i].Get(x - dx, y - dy); if (p.A == 255) o.Px[y * 1024 + x] = p; } }
        return o;
    }
    /// <summary>Enlarged crop with a 50 px grid, for placing mask points by hand.</summary>
    public static void Crop(PixelCanvas s, int[] r, int k, string path, bool grid = true)
    {
        var o = new PixelCanvas(r[2] * k, r[3] * k);
        for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++)
        {
            int sx = r[0] + x / k, sy = r[1] + y / k; var p = s.Get(sx, sy);
            if (p.A < 255) { var bg = ((sx / 8 + sy / 8) & 1) == 0 ? new Rgba(150, 150, 150) : new Rgba(190, 190, 190); p = Rgba.Lerp(bg, p with { A = 255 }, p.A / 255.0); }
            byte L(byte v) => (byte)Math.Min(255, Math.Pow(v / 255.0, .6) * 255); p = new(L(p.R), L(p.G), L(p.B)); // lift the shadows so dark edges can be judged
            if (grid && (sx % 50 == 0 && x % k == 0 || sy % 50 == 0 && y % k == 0)) p = Rgba.Lerp(p, sx % 100 == 0 && x % k == 0 || sy % 100 == 0 && y % k == 0 ? new(255, 255, 0) : new(0, 255, 255), .55);
            o.Px[y * o.Width + x] = p;
        }
        o.SavePng(path);
    }
}

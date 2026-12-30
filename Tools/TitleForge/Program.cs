using ForgeCore;
using TitleForge;
using T = FunkyMonkey.UI.TitleMotion;

// Builds the title picture: Funky's face, the bosses in their entrance poses, the Shrine behind them, the logo in front, everybody on a loop.
//   dotnet run --project Tools/TitleForge -c Release            writes Assets/Art/Title and previews
//   dotnet run --project Tools/TitleForge -c Release -- look    previews only
// Run it again when RemixForge has changed how a boss looks in his entrance. If a figure needs another place, it prints the new lines for TitleMotion.Strips.
var dir = new DirectoryInfo(AppContext.BaseDirectory); while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "ProjectSettings"))) dir = dir.Parent;
dir ??= new DirectoryInfo(Environment.CurrentDirectory);
bool look = args.Contains("look"); string assets = Path.Combine(dir.FullName, "Assets", "Art"), art = Path.Combine(assets, "Title", "Resources", "Title"), prev = args.FirstOrDefault(a => a != "look") ?? Path.Combine(dir.FullName, "Tools", "TitleForge", "preview");

Scenery.Load(assets); Preview.Load(Path.Combine(assets, "UI", "Resources", "UI"));
var packed = new List<(T.Strip strip, PixelCanvas sheet)> { Cast.Sheet("moon", T.Sky, [.. Enumerable.Range(0, Scenery.MoonFrames).Select(Scenery.MoonFrame)], 320 - Scenery.MoonR - 1, 176 - Scenery.MoonR - 1, 6) };
packed.AddRange(Cast.Roles.Select(Cast.Pack));
packed.Add(Cast.Sheet("funky", T.Hero, [.. Enumerable.Range(0, Hero.Frames).AsParallel().AsOrdered().Select(Hero.Frame)], 152, 76, 6));

string Line(T.Strip s) => $"new Strip(\"{s.Name}\", {new[] { "Sky", "Far", "Back", "Hero", "Front", "Logo" }[s.Layer]}, {s.X}, {s.Y}, {s.W}, {s.H}, {s.Columns}, {s.Frames}, {s.Fps}f)";
if (!packed.Select(p => Line(p.strip)).SequenceEqual(T.Strips.Select(Line)))
{
    Console.WriteLine("TitleMotion.Strips does not fit the art. Put this in and run again:"); foreach (var p in packed) Console.WriteLine("            " + Line(p.strip) + ","); Environment.Exit(1);
}
PixelCanvas[] layers = [Scenery.SkyArt(), Scenery.Far(), Scenery.BackArt(), Scenery.HeroMist(), Scenery.FrontMist(), LogoPixels.Art()]; var strips = packed.Select(p => p.sheet).ToArray(); PixelCanvas mask = LogoPixels.Mask(), fx = Fx.Sheet();
for (int i = 0; i < layers.Length; i++) if (layers[i] != null && (layers[i].Width != (int)T.Cut[i].W || layers[i].Height != (int)T.Cut[i].H)) throw new Exception($"Layer {T.Layers[i]} has the wrong size.");
var cards = Story.Cards(layers[T.Sky], layers[T.Far], assets);
if (!look)
{
    void Save(string n, PixelCanvas c) => c.SavePng(Path.Combine(art, $"title_{n}.png"));
    for (int i = 0; i < layers.Length; i++) if (layers[i] != null) Save(T.Layers[i], layers[i]); for (int i = 0; i < strips.Length; i++) Save(packed[i].strip.Name, strips[i]);
    Save("letters", mask); Save("fx", fx); for (int i = 0; i < cards.Length; i++) Save("story_" + (i + 1), cards[i]);
}
var scene = new Scene(layers, strips, mask, fx);
void Shot(string n, PixelCanvas c, int zoom = 2) => c.Upscale(zoom).SavePng(Path.Combine(prev, n + ".png"));
for (int i = 0; i < cards.Length; i++) Shot("story_" + (i + 1), cards[i]);
Shot("picture", scene.Render(640, 360, 0)); Shot("menu", Preview.Menu(scene.Render(640, 360, 4.35f))); Shot("sheen", Preview.Menu(scene.Render(640, 360, 2.3f))); Shot("calm", Preview.Menu(scene.Render(640, 360, 9.3f, calm: true)));
Shot("arrive", Preview.Menu(scene.Render(640, 360, .3f, arrive: .5f))); Shot("tall_800x450", Preview.Menu(scene.Render(800, 450, 21, sway: (1, 1)))); Shot("wide_860x360", Preview.Menu(scene.Render(860, 360, 33, sway: (-1, -1)))); Shot("square_640x512", Preview.Menu(scene.Render(640, 512, 5)));
// Every sparkle at its brightest, for judging the places.
Shot("sparkles", Sparkles());
PixelCanvas Sparkles() { var o = scene.Render(640, 360, 0, sway: (0, 0)); for (int i = 0; i < T.Stars; i++) { var b = T.Star(i); var u = T.StarBox(3); for (int y = 0; y < T.StarSize; y++) for (int x = 0; x < T.StarSize; x++) { var p = fx.Get((int)u.X + x, (int)u.Y + y); if (p.A > 0) o.Set((int)b.X + x, (int)b.Y + y, p); } } return o; }
// One breath of everybody: the frames must join.
var breath = new PixelCanvas(640 * 2, 260 * 2); for (int i = 0; i < 4; i++) breath.Blit(scene.Render(640, 360, .31f * i, sway: (0, 0)), i % 2 * 640, i / 2 * 260 - 90); Shot("breath", breath, 1);

using ForgeCore;
using FunkyMonkey.UI;
using TitleForge;

// Paints the title poster and cuts it into the layers the menu moves. About a minute.
//   dotnet run --project Tools/TitleForge -c Release
// While drawing one figure, or to see the moving picture (from the files of the last full run):
//   ... -- look <figure+figure> <file> [x y w h zoom]
//   ... -- quick <folder>          all layers at half the care, previews only
const string Folder = "Assets/Art/Title/Resources/Title";
if (args.Length > 2 && args[0] == "look") { Poster.Look(args[1], args[2], args.Skip(3).Select(int.Parse).ToArray()); return; }
bool quick = args.Length > 1 && args[0] == "quick"; double s = quick ? 1 : 2; // painted at twice the size, then halved
var dir = new DirectoryInfo(AppContext.BaseDirectory); while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "Assets"))) dir = dir.Parent;
string art = quick ? null : args.Length > 1 && args[0] == "out" ? args[1] : Path.Combine((dir ?? throw new DirectoryNotFoundException("Run it from inside the project.")).FullName, Folder), prev = args.Length > 1 ? args[1] : Path.Combine(dir.FullName, "Tools", "TitleForge", "preview");

var layers = Poster.Layers(s).Select((l, i) => Textures.Bleed(Textures.Cut(Poster.Small(l.art, s), TitleMotion.Cut[i], l.name))).ToArray();
double[] power = [.85, 1, .9]; var masks = Poster.Masks(s).Select((m, i) => Textures.White(Textures.Cut(m, TitleMotion.GlintBox[i], TitleMotion.Glints[i]), power[i])).ToArray();
PixelCanvas rays = Textures.Rays(), shine = Textures.Shine(), haze = Textures.Haze(), fx = Textures.Sheet(); var scene = new Scene(layers, masks, rays, shine, haze, fx);
var poster = scene.Render(1280, 720, 1.7f, still: true);
if (!quick)
{
    void Save(string n, PixelCanvas c) => c.SavePng(Path.Combine(art, $"title_{n}.png"));
    for (int i = 0; i < layers.Length; i++) Save(TitleMotion.Layers[i], layers[i]); for (int i = 0; i < masks.Length; i++) Save(TitleMotion.Glints[i], masks[i]);
    Save("rays", rays); Save("shine", shine); Save("haze", haze); Save("fx", fx); Save("poster", poster);
}
void Shot(string n, PixelCanvas c) => c.SavePng(Path.Combine(prev, $"{n}.png"));
Shot("poster", poster); Shot("poster_640", Poster.Half(poster)); Shot("menu", Scene.WithMenu(poster, 440, 606, 400, 44)); Shot("t_glint", scene.Render(1280, 720, 3.9f)); Shot("t_letters", scene.Render(1280, 720, 15.2f)); Shot("calm", scene.Render(1280, 720, 9.3f, calm: true));
Shot("arrive", scene.Render(1280, 720, .3f, arrive: .6)); Shot("tall", scene.Render(1280, 800, 21f, sway: (1, 1))); Shot("wide", scene.Render(1680, 720, 33f, sway: (-1, -1))); Shot("square", scene.Render(1024, 768, 5f, sway: (1, -1)));

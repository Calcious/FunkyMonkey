using System.Runtime.CompilerServices;
using ForgeCore;
using RemixForge;

// Draws the pictures for the Remix Attacks into Assets/Art/Remix/<short>/ and a contact sheet into Tools/RemixForge/preview.
//   dotnet run -- goat            one scene (goat, hawk, crow, dub, rap, punk, owl, pop, main, funky)
//   dotnet run -- all             every scene
//   dotnet run -- preview goat    contact sheet and close-ups only, from freshly drawn pictures, nothing written to Assets
//   dotnet run -- intro goat      the boss showcases instead, into Assets/Art/Intros/<short>/ (names, all, or preview <names>)
string here = Path.GetDirectoryName(Here()), root = Path.GetFullPath(Path.Combine(here, "..", ".."));
static string Here([CallerFilePath] string p = "") => p;
var scenes = new Dictionary<string, Func<Scene>> { ["goat"] = () => new Goat(), ["hawk"] = () => new Hawk(), ["crow"] = () => new Crow(), ["dub"] = () => new Dub(), ["rap"] = () => new Rap(), ["punk"] = () => new Punk(), ["owl"] = () => new Owl(), ["pop"] = () => new Pop(), ["main"] = () => new Hits(), ["funky"] = () => new Funk() };
if (args.Length > 0 && args[0] == "intro") { Intro.Run(args[1..], root, here); return; }
bool only = args.Length > 0 && args[0] == "preview"; string[] names = args.Skip(only ? 1 : 0).ToArray();
if (names.Length == 0) { Console.WriteLine("Usage: [preview] goat|hawk|crow|dub|rap|punk|owl|pop|main|funky|all"); return; }
if (names[0] == "all") names = [.. scenes.Keys];
foreach (string n in names)
{
    Scene s = scenes[n](); PixelCanvas back = s.Back(), front = s.Front(); var funky = Enumerable.Range(0, 6).AsParallel().AsOrdered().Select(i => s.Frame(i)).ToList(); var burst = Enumerable.Range(0, 6).AsParallel().AsOrdered().Select(s.Burst).ToList();
    if (back.Px.Any(p => p.A != 255)) throw new Exception(n + ": back.png has holes");
    if (!only)
    {
        string dir = Path.Combine(root, "Assets", "Art", "Remix", n);
        back.SavePng(Path.Combine(dir, "back.png")); front.SavePng(Path.Combine(dir, "front.png")); PixelCanvas.Strip(funky).SavePng(Path.Combine(dir, "funky.png")); PixelCanvas.Strip(burst).SavePng(Path.Combine(dir, "burst.png"));
    }
    string pre = Path.Combine(here, "preview");
    PixelCanvas Shot(int i, int b = -1, bool f = true) { var c = new PixelCanvas(640, 272); c.Blit(back, 0, 0); c.Blit(funky[i], 200, 32); if (f) c.Blit(front, 0, 0); if (b >= 0) c.Blit(burst[b], 0, 0); return c; }
    var sheet = new PixelCanvas(1284, 272 * 3 + 8); for (int i = 0; i < 6; i++) sheet.Blit(Shot(i), i % 2 * 644, i / 2 * 276); sheet.SavePng(Path.Combine(pre, n + "_scene.png"));
    var bs = new PixelCanvas(1284, 272 * 3 + 8); for (int i = 0; i < 6; i++) bs.Blit(Shot(5, i), i % 2 * 644, i / 2 * 276); bs.SavePng(Path.Combine(pre, n + "_burst.png"));
    var st = new PixelCanvas(724, 484); st.Fill(Rgba.Hex("56707A")); for (int i = 0; i < 6; i++) st.Blit(funky[i], i % 3 * 242, i / 3 * 242); st.Upscale(2).SavePng(Path.Combine(pre, n + "_funky.png"));
    Console.WriteLine($"{n}: done");
}

namespace RemixForge
{
    /// <summary>One Remix Attack: the place, six drawings of Funky, what slides past in front, and the impact.</summary>
    public abstract class Scene
    {
        public abstract PixelCanvas Back(); public abstract PixelCanvas Front(); public abstract PixelCanvas Frame(int i); public abstract PixelCanvas Burst(int i);
    }
}

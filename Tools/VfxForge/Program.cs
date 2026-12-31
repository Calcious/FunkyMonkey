using System.Runtime.CompilerServices;
using System.Text.Json;
using ForgeCore;
using VfxForge;

// Writes Assets/Art/VFX/<effect>.png (horizontal strips) and vfx.json, which VfxContentBuilder slices in Unity.
string root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here()), "..", ".."));
string outDir = Path.Combine(root, "Assets", "Art", "VFX");
static string Here([CallerFilePath] string p = "") => p;

// The dub preview only looks: it draws its own set and writes nothing into the project.
if (args.Length > 0 && args[0] == "dub") { Mock.Dub(root, args[1], [.. Dub.All(), .. Grunge.Echo()]); return; }

// The same for the rap set.
if (args.Length > 0 && args[0] == "rap") { Mock.Rap(root, args[1], [.. Rap.All()]); return; }

// And for the punk set: punk <folder> [scenes, or part of an effect name].
if (args.Length > 0 && args[0] == "punk") { Mock.Punk(root, args[1], [.. Punk.All()], args.Length > 2 ? args[2] : ""); return; }

// And for the flamingo: pop <folder> [scenes, or part of an effect name].
if (args.Length > 0 && args[0] == "pop") { Mock.Pop(root, args[1], [.. Pop.All()], args.Length > 2 ? args[2] : ""); return; }

// And for the owl: emo <folder> [scenes, or part of an effect name].
if (args.Length > 0 && args[0] == "emo") { Mock.Emo(root, args[1], [.. Emo.All()], args.Length > 2 ? args[2] : ""); return; }

// The rewards of Mainstream Mantis: "mantis <file.png>" only looks, "mantis_save" writes these pictures and the list.
if (args.Length > 1 && args[0] == "mantis") { MantisGifts.Look(args[1]); return; }
// His moves and Funky's true style: "signed <folder>" only looks, "signed_save" writes them.
if (args.Length > 1 && args[0] == "signed") { MantisGifts.Look(Path.Combine(args[1], "mantis_moves_3x.png"), MantisMoves.All()); MantisGifts.Look(Path.Combine(args[1], "true_style_3x.png"), TrueStyle.All()); var old = Slashes.All().ToList(); MantisGifts.Look(Path.Combine(args[1], "true_style_against_normal_3x.png"), TrueStyle.All().SelectMany(e => old.Where(o => o.Name == e.Name.Replace("true_", "slash_")).Append(e)).Where(e => e.Name.StartsWith("slash_") || old.Any(o => o.Name == e.Name.Replace("true_", "slash_")))); return; }
bool signedOnly = args.Length > 0 && args[0] == "signed_save";
bool giftsOnly = args.Length > 0 && args[0] == "mantis_save";

// The stage of the Remix Attacks: "shows <file.png>" only looks, "shows_save" writes them.
if (args.Length > 1 && args[0] == "shows") { MantisGifts.Look(args[1], Shows.All()); return; }
bool showsOnly = args.Length > 0 && args[0] == "shows_save";

// Off-hand and walls: "hands <folder>" only looks, "hands_save" writes these pictures and the list, and leaves all others alone.
if (args.Length > 1 && args[0] == "hands") { OffHand.Look(args[1]); return; }
bool handsOnly = args.Length > 0 && args[0] == "hands_save";
// "pop_save" does the same for the flamingo.
bool popOnly = args.Length > 0 && args[0] == "pop_save";

List<Effect> all = [.. Slashes.All(), .. Impacts.All(), .. Dust.All(), .. Telegraphs.All(), .. Axe.All(), .. Shield.All(), .. Hurt.All(), .. Metal.All(), .. Funk.All(), .. Neon.All(), .. Metal.Charged(), .. Relics.All(), .. Grunge.All(), .. Grunge.Wrecks(), .. Dub.All(), .. Grunge.Echo(), .. Rap.All(), .. Punk.All(), .. OffHand.All(), .. Emo.All(), .. Pop.All(), .. MantisGifts.All(), .. MantisMoves.All(), .. TrueStyle.All(), .. Shows.All()];
foreach (Effect e in showsOnly ? Shows.All() : signedOnly ? MantisMoves.All().Concat(TrueStyle.All()) : giftsOnly ? MantisGifts.All() : handsOnly ? OffHand.All() : popOnly ? Pop.All() : all) PixelCanvas.Strip(e.Frames).SavePng(Path.Combine(outDir, e.Name + ".png"));

File.WriteAllText(Path.Combine(outDir, "vfx.json"), JsonSerializer.Serialize(new
{
    effects = all.Select(e => new
    {
        name = e.Name, file = e.Name + ".png", frames = e.Frames.Count,
        frameWidth = e.Frames[0].Width, frameHeight = e.Frames[0].Height,
        pivotX = e.PivotX, pivotY = e.PivotY, // pixels from the bottom-left of a frame
        fps = e.Fps, loop = e.Loop, unscaled = e.Unscaled, reducedStart = e.ReducedStart, border = e.Border
    })
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"{all.Count} effects written to {outDir}");
if (handsOnly || popOnly || giftsOnly || signedOnly || showsOnly) return;

if (args.Length > 0 && args[0] == "mock") { Mock.Run(root, args[1], all); return; }
if (args.Length > 0 && args[0] == "neon") { Mock.Neon(root, args[1], all); return; }
if (args.Length > 0 && args[0] == "grunge") { Mock.Grunge(root, args[1], all); return; }

if (args.Length > 0)
{
    // Contact sheet: every strip on the game's background color, 2x, wrapped to a readable width.
    var only = args.Skip(1).ToArray();
    var shown = all.Where(e => only.Length == 0 || only.Any(o => e.Name.Contains(o))).ToList();
    int width = Math.Max(800, shown.Max(e => e.Frames[0].Width) + 8); int x = 4, y = 4, row = 0; var spots = new List<(PixelCanvas c, int x, int y)>();
    foreach (Effect e in shown)
    {
        foreach (PixelCanvas f in e.Frames)
        {
            if (x + f.Width > width) { x = 4; y += row + 4; row = 0; }
            spots.Add((f, x, y)); x += f.Width + 2; row = Math.Max(row, f.Height);
        }
        x += 10;
    }
    var sheet = new PixelCanvas(width, y + row + 4); sheet.Fill(CorePalette.Midnight);
    foreach (var s in spots)
    {
        sheet.Rect(s.x, s.y, s.c.Width, s.c.Height, Rgba.Hex("173A38"));
        sheet.Blit(s.c, s.x, s.y);
    }
    sheet.Upscale(2).SavePng(args[0]);
}

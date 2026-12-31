using ForgeCore;
using UiForge;

string root = AppContext.BaseDirectory;
while (!Directory.Exists(Path.Combine(root, "ProjectSettings"))) root = Path.GetDirectoryName(root) ?? throw new DirectoryNotFoundException("Run inside the project.");
// "mantis <file.png>" only looks at the rewards of Mainstream Mantis and writes nothing into the project.
if (args.Length > 1 && args[0] == "mantis") { Icons.LookMantis(args[1]); return; }
string art = Path.Combine(root, "Assets/Art/UI/Resources/UI"), preview = Path.Combine(root, "Tools/UiForge/preview");
// "finish" draws only the finishing screens: their atlas and a sheet of every grade over time.
if (args.Length > 0 && args[0] == "finish") { Finish.Build(art); Sprites.Build(Directory.CreateTempSubdirectory("uiforge").FullName); Mocks.BuildFinish(root, art, preview); return; }
// "sprites" packs the atlas again and leaves the fonts and the mocks alone.
if (args.Length > 0 && args[0] == "sprites") { Sprites.Build(art); return; }
Fonts.Build(art);
Sprites.Build(art);
Finish.Build(art);
Mocks.Build(root, art, preview);
Mocks.BuildFinish(root, art, preview);
Console.WriteLine($"UI art: {art}\nMocks:  {preview}");

using ForgeCore;
using UiForge;

string root = AppContext.BaseDirectory;
while (!Directory.Exists(Path.Combine(root, "ProjectSettings"))) root = Path.GetDirectoryName(root) ?? throw new DirectoryNotFoundException("Run inside the project.");
string art = Path.Combine(root, "Assets/Art/UI/Resources/UI"), preview = Path.Combine(root, "Tools/UiForge/preview");
Fonts.Build(art);
Sprites.Build(art);
Mocks.Build(root, art, preview);
Console.WriteLine($"UI art: {art}\nMocks:  {preview}");

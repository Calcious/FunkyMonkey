using ForgeCore;
namespace EnvironmentForge;

/// <summary>
/// Registry of the passages between places (Docs/Production/16-travel-and-intros.md), written to Assets/Art/Passages/&lt;id&gt;/.
/// Every file adds its own, so neither has to know the other:
///   [System.Runtime.CompilerServices.ModuleInitializer] internal static void Register() => Passages.Add("goat_break", Break);
/// make(root, prev) paints, checks (throw on a broken contract), saves with Passages.Save, and puts review pictures into prev as passage_&lt;id&gt;*.png.
/// Run: dotnet run --project Tools/EnvironmentForge -c Release -- passage [ids]
/// </summary>
public static class Passages
{
    public static readonly List<(string id, Action<string, string> make)> List = new();
    public static void Add(string id, Action<string, string> make) => List.Add((id, make));
    public static string Folder(string root, string id) => Path.Combine(root, "Assets", "Art", "Passages", id);
    public static void Save(string root, string id, string file, PixelCanvas c) { Directory.CreateDirectory(Folder(root, id)); c.SavePng(Path.Combine(Folder(root, id), file)); }

    /// <summary>only: passage ids to paint, empty for all.</summary>
    public static int All(string root, string prev, params string[] only)
    {
        foreach (string id in only) if (List.All(p => p.id != id)) throw new Exception($"no passage called {id}; known: {string.Join(", ", List.Select(p => p.id))}");
        Directory.CreateDirectory(prev); var todo = List.Where(p => only.Length == 0 || only.Contains(p.id)).ToArray(); Parallel.ForEach(todo, p => p.make(root, prev)); return todo.Length;
    }
}

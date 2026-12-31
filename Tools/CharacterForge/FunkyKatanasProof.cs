using ForgeCore;
namespace CharacterForge;

public static partial class FunkyKatanas
{
    /// <summary>Compares the saved sheets with older ones: every visible pixel has to be the same, only the last steps of the opacity may differ.</summary>
    public static void Proof(string old, string now)
    {
        int files = 0, same = 0; long marked = 0, wrong = 0; foreach (var dir in Directory.GetDirectories(old)) foreach (var file in Directory.GetFiles(dir, "*.png"))
        {
            files++; var a = Load(file); var b = Load(Path.Combine(now, Path.GetFileName(dir), Path.GetFileName(file))); if (a.Width != b.Width || a.Height != b.Height) { Console.WriteLine("size " + file); wrong++; continue; }
            long bad = 0, m = 0; for (int i = 0; i < a.Px.Length; i++) { var p = a.Px[i]; var q = b.Px[i]; if (p == q) continue; if (p.A == 255 && q.A >= Old && p.R == q.R && p.G == q.G && p.B == q.B) m++; else if (p.A > 0 || q.A > 0) bad++; }
            marked += m; wrong += bad; if (m == 0 && bad == 0) same++; if (bad > 0) Console.WriteLine($"{Path.GetFileName(file)}: {bad} pixels differ");
        }
        Console.WriteLine($"{files} sheets, {same} untouched, {marked} pixels marked, {wrong} wrong");
        foreach (var dir in Directory.GetDirectories(old)) foreach (var f in Directory.GetFiles(Path.Combine(now, Path.GetFileName(dir)), "*.png")) if (!File.Exists(Path.Combine(dir, Path.GetFileName(f)))) Console.WriteLine("new " + Path.GetFileName(f));
    }
}

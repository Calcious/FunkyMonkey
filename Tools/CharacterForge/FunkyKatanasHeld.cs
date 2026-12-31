using ForgeCore;
namespace CharacterForge;

public static partial class FunkyKatanas
{
    /// <summary>Counts what the pictures need: how many swords, which lengths, and whether every outfit holds it alike.</summary>
    public static void Survey()
    {
        var first = FunkyClips.All(FunkyLook.Classic).ToList(); int n = 0; var lengths = new Dictionary<string, int>(); var counts = new Dictionary<int, int>();
        foreach (var c in first) for (int i = 0; i < c.Frames.Count; i++)
        {
            var s = c.Frames[i].Swords; n++; counts[s.Count] = counts.GetValueOrDefault(s.Count) + 1; if (s.Count > 1) Console.WriteLine($"  {c.Name} {i}: {s.Count} swords {string.Join(" ", s.Select(q => $"({q.At.X:0},{q.At.Y:0},{q.Angle:0},{q.Blade:0.00},{q.Order})"))}");
            foreach (var q in s) { string l = q.Blade.ToString("0.00"); lengths[l] = lengths.GetValueOrDefault(l) + 1; }
        }
        Console.WriteLine($"{first.Count} clips, {n} frames; swords per frame: {string.Join(", ", counts.OrderBy(k => k.Key).Select(k => $"{k.Key}: {k.Value}"))}"); Console.WriteLine("lengths " + string.Join(", ", lengths.OrderBy(k => k.Key).Select(k => k.Key + ": " + k.Value)));
        foreach (var (id, look) in new[] { ("saturday", FunkyLook.Saturday), ("tour", FunkyLook.TourShirt), ("neon", FunkyLook.NeonRider), ("flannel", FunkyLook.FlannelDrifter), ("stage", FunkyLook.MainStage), ("golden", FunkyLook.GoldenEra), ("riot", FunkyLook.RiotGear), ("nocturne", FunkyLook.Nocturne), ("headliner", FunkyLook.Headliner), ("hitmaker", FunkyLook.Hitmaker) })
        {
            int off = 0, frames = 0; var where = new HashSet<string>(); var all = FunkyClips.All(look).ToList();
            for (int k = 0; k < first.Count; k++) for (int i = 0; i < first[k].Frames.Count; i++) { frames++; if (!all[k].Frames[i].Swords.Select(s => s with { Order = 0 }).SequenceEqual(first[k].Frames[i].Swords.Select(s => s with { Order = 0 }))) { off++; where.Add(first[k].Name); } }
            Console.WriteLine($"{id}: {frames} frames, {off} held differently {string.Join(" ", where)}");
        }
    }
}

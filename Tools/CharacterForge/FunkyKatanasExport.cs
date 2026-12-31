using ForgeCore;
namespace CharacterForge;

public static partial class FunkyKatanas
{
    /// <summary>Everything the game needs to paint a katana into Funky's hand: ten turned-ready pictures, ten strips of motes and one table for all outfits.</summary>
    public static void Export(string art, IEnumerable<(string id, FunkyLook look)> looks)
    {
        string to = Path.Combine(art, "Katanas", "Resources", "Katanas"); Directory.CreateDirectory(to);
        foreach (string key in Keys) { Big(key).SavePng(Path.Combine(to, $"sword_{key}.png")); MoteStrip(key).SavePng(Path.Combine(to, $"motes_{key}.png")); }
        byte[] first = Table(FunkyLook.Classic); foreach (var (id, look) in looks) if (!Table(look).AsSpan().SequenceEqual(first)) throw new InvalidOperationException($"{id} holds the sword in another way, one table is not enough");
        File.WriteAllBytes(Path.Combine(to, "frames.bytes"), first); Console.WriteLine($"table {first.Length} bytes, the same for all outfits");
    }
    /// <summary>For menus, in the three sizes of the relic icons: the sword from corner to corner, point up.</summary>
    public static PixelCanvas Icon(string key, int size)
    {
        var o = new PixelCanvas(size, size);
        if (size < 40)
        {
            // too small for a turned picture: grip, guard and blade by hand
            void Put(int x, int y, Rgba c) => o.Set(x, y, c); for (int i = 0; i < 4; i++) Put(1 + i, 13 - i, i == 0 ? H(Butts[key]) : Wrap(key, i * 3, 1, 3));
            for (int i = 5; i < 13; i++) { Put(1 + i, 13 - i, Steel(key, i * 4, i / 12.0, 2)); if (i < 12) Put(i, 13 - i, i % 3 == 1 ? H(Wires[key]) : Steel(key, i * 4, i / 12.0, 1)); }
            var g = Guards[key]; var map = g.colors.Split((char)32).ToDictionary(q => q[0], q => H(q[2..])); var tone = map.Values.First(); int wide = g.rows.Length > 10 ? 3 : 2; for (int d = -wide; d <= wide; d++) Put(5 + d, 9 + d, d == wide || d == -wide ? tone : map.Values.Last()); o.Outline(H(Glows[key].line)); return o;
        }
        var big = Big(key); double k = size == 48 ? 1.12 : .58, a = -Math.PI / 4, mid = 5; // pixels of the sword for one pixel of the icon
        for (int y = 1; y < size - 1; y++) for (int x = 1; x < size - 1; x++)
        {
            double dx = (x + .5 - size / 2.0) * k, dy = (y + .5 - size / 2.0) * k, u = dx * Math.Cos(a) + dy * Math.Sin(a), v = -dx * Math.Sin(a) + dy * Math.Cos(a); var c = big.Get((int)Math.Floor((u + mid + 10.5 + HandX) * Fine), (int)Math.Floor((v + HandY + .25) * Fine)); if (c.A > 0) o.Set(x, y, c.A == Wire ? Rgba.Lerp(c.WithAlpha(255), H(Wires[key]), .7) : c);
        }
        o.Outline(H(Glows[key].line)); return o;
    }
    public static void Icons(string art, string look)
    {
        var sheet = new PixelCanvas(10 * 100, 170); sheet.Fill(H("2A3350")); for (int i = 0; i < 10; i++) { int y = 2; foreach (int size in new[] { 15, 48, 96 }) { var c = Icon(Keys[i], size); c.SavePng(Path.Combine(art, "Katanas", $"icon_{Keys[i]}_{size}.png")); sheet.Blit(c, i * 100 + 2, y); y += size + 2; } } sheet.Upscale(2).SavePng(look);
    }
    static byte[] Table(FunkyLook look)
    {
        using var m = new MemoryStream(); using var w = new BinaryWriter(m); void Color(string c) { var q = H(c); w.Write(q.R); w.Write(q.G); w.Write(q.B); }
        w.Write(1); w.Write(Keys.Length); foreach (string key in Keys) { w.Write(key); Color(Glows[key].near); Color(Glows[key].far); Color(Glows[key].line); Color(Wires[key]); w.Write((float)Lights[key].wild); w.Write((float)Lights[key].speed); w.Write(key == "punk" ? 4 : -1); }
        var clips = FunkyClips.All(look).ToList(); w.Write(clips.Count); foreach (var c in clips)
        {
            w.Write(c.Name); w.Write(c.Frames.Count); foreach (var f in c.Frames)
            {
                w.Write((byte)(f.Swords.Count > 0 ? 1 : 0)); if (f.Swords.Count == 0) continue; var s = f.Swords[^1];
                w.Write((short)Math.Round(s.At.X * 4)); w.Write((short)Math.Round(s.At.Y * 4)); w.Write((ushort)Math.Round(((s.Angle % 360 + 360) % 360) * 100)); w.Write((ushort)Math.Round((Math.Max(0, s.Blade) + (s.Blade > 0 ? s.Grown * .5 : 0)) * 1000)); w.Write(s.Mirrored);
            }
        }
        w.Flush(); return m.ToArray();
    }
}

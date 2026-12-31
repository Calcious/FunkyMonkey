using ForgeCore;
namespace CharacterForge;

/// <summary>How each blade and grip is painted. The same rules serve the rack (six or seven rows) and the sword in his hand (three rows).</summary>
public static partial class FunkyKatanas
{
    static Rgba H(string s) => Rgba.Hex(s);
    static readonly Rgba Ink = FunkyLook.Ink;
    static Rgba Along(double u, params string[] c) { double t = Math.Clamp(u, 0, .9999) * (c.Length - 1); int k = (int)t; return Rgba.Lerp(H(c[k]), H(c[k + 1]), Math.Floor((t - k) * 4) / 3.0 > 1 ? 1 : Math.Floor((t - k) * 4) / 3.0); }

    /// <param name="u">0 at the guard, 1 at the point.</param>
    /// <param name="x">Pixels from the guard.</param>
    /// <param name="r">Row from the back of the blade.</param>
    /// <param name="n">Rows here; the last one is the edge.</param>
    static Rgba Blade(string key, double u, int x, int r, int n)
    {
        bool edge = r == n - 1, spine = r == 0, small = n < 5; int up = n - 1 - r;
        switch (key)
        {
            case "funky": { int wave = new[] { 2, 2, 3, 3, 2, 1 }[x / 2 % 6]; return edge ? H("FFFFFF") : spine ? H("6F8DB0") : !small && up <= wave - 1 ? H("F2FAFF") : r == 1 && !small ? H("8FB2D6") : small ? (x % 9 < 5 ? H("C4DEF6") : H("A6C6E8")) : (x + r * 2) % 14 < 6 ? H("C4DEF6") : H("ABCAEA"); }
            case "goat": { bool tooth = x % 13 is 5 or 6 or 7, peak = x % 13 == 6; if (edge) return x % 13 is 0 or 1 ? H("FFC24A") : H("FF9A1C"); if (up == 1) return small ? (tooth ? H("FF7A14") : H("34313C")) : peak ? H("FF9A1C") : tooth ? H("FF7A14") : H("C9480F"); if (!small && up == 2 && peak) return H("E8600F"); return x % 13 == 12 ? H("17151C") : spine ? H("625E6E") : r == 1 && !small ? H("3E3A47") : H("2A2730"); }
            case "hawk": return edge ? H("C8FBFF") : spine ? H("7FE8FF") : small ? Along(u, "FF4FC0", "FF8AD8", "FFFFFF") : r == n / 2 || r == n / 2 - 1 ? Along(u, "FF4FC0", "FF6ED0", "FFB8EC", "FFFFFF") : H("3CC2F4");
            case "crow": if (edge) return x % 11 == 7 ? H("8C8478") : u > .5 ? H("F0EBDD") : H("B9B2A4"); if (spine) return H("4C2C22"); if (small) return x % 9 is 3 or 4 ? H("6A4031") : x % 9 == 7 ? H("C07A48") : H("98603F"); return up == 1 ? (x % 7 < 3 ? H("A89C8A") : H("8A5D42")) : (x * 3 + r * 5) % 17 < 4 ? H("C07A48") : (x + r * 3) % 9 < 3 ? H("70442F") : H("8A5238");
            case "dub":
                {
                    Rgba body = Along(u, "0B6E70", "12A09C", "2ED8E4", "2A78F0", "5A35E0", "7B3DF0"); if (edge) return u > .72 ? H("C9A8FF") : H("CFFBFF"); if (spine) return Along(u, "084C54", "0B6E78", "1698B4", "1846B8", "3A1FA0", "4A22B0");
                    int e = (x + 5) % (small ? 8 : 10); if (small) return e == 0 && u < .8 ? H("D8F27A") : body; int m = n / 2; if (u < .82) { if (e == 5 && r == m) return H("152A60"); if (Math.Abs(e - 5) + Math.Abs(r - m) == 1) return H("C6EE6C"); } return body;
                }
            case "rap": if (edge) return x % 9 < 3 ? H("FFF6B8") : H("FFD75A"); if (up == 1 && !small) return H("C08A2C"); if (spine) return H("5DB06A"); if (small) return x % 8 == 7 ? H("7CC87E") : H("2A7A48"); return x % 9 == (r + 3) % 9 && r < n - 2 ? H("4C9C5A") : H("1F6239");
            case "punk": { const string Splash = "ggLLLLLgVVVgggLLgVVVVVgLLLLLLLLggVgLLLLg"; char z = Splash[(x + r * 2) % Splash.Length]; bool lime = z == 'L', viol = z == 'V'; if (small) return edge ? (viol ? H("B848F0") : H("9BFF2E")) : spine ? H("8B8E9A") : lime ? H("6BD91C") : viol ? H("9A35D0") : H("6A6C78"); return edge ? (viol ? H("C468F4") : H("9BFF2E")) : spine ? H("9A9DA9") : lime ? H("6FE31A") : viol ? H("9A35D0") : H("5E606C"); }
            case "owl":
                if (small) return edge ? (x % 3 == 0 ? H("4A3C86") : H("8E6CF0")) : spine ? (x % 3 == 1 ? H("5E4AA8") : H("352B5C")) : u < .8 ? H("C9C6E4") : H("6E5CB8");
                { int m = n / 2; if (r == m) return u < .75 ? H("C9C6E4") : H("7C6AC0"); bool barb = (x + Math.Abs(r - m) * 2) % 5 == 0; return edge || spine ? (barb ? H("241C44") : edge ? H("8E6CF0") : H("5E4AA8")) : barb ? H("4B3D80") : H("2B2250"); }
            case "pop": { int d = (x + r) % 19; if (edge) return H("FFFFFF"); if (d is 11 or 12 && !spine) return H("FFE66A"); if (d == 13 && !spine) return H("9AF2FF"); if (d == 14 && !spine) return H("B27BFF"); return spine ? Along(u, "A8145C", "D83A8C", "F07CB8") : Along(u, "E0207A", "FF4FA4", "FF8CC8", "FFC4E4"); }
            default: return edge ? (x % 11 < 4 ? H("FFF2B4") : H("F2C64C")) : up == 1 && !small ? H("D9A233") : spine ? (x < n * 3 && x % 3 == 0 ? H("D9A233") : H("D3DAD6")) : small ? (x is > 1 and < 24 ? H("63C46B") : H("FFFFFF")) : r == 2 && u is > .02 and < .7 ? H("63C46B") : r == 1 ? H("F1F5F2") : H("FFFFFF");
        }
    }
    /// <summary>Holes in the blade: chips, thorns, the gaps between feathers. Back is negative, edge positive, in pixels taken away.</summary>
    static (int back, int edge) Nick(string key, int x, bool small) => key switch
    {
        "crow" => (0, x % 17 == 9 ? 1 : 0), "punk" => (0, x % 7 is 5 or 6 ? 1 : 0), "owl" => small ? (0, 0) : (x % 5 == 4 ? 1 : 0, x % 5 == 1 ? 1 : 0), _ => (0, 0)
    };
    /// <summary>The wrap: base, light, stud.</summary>
    static readonly Dictionary<string, (string dark, string mid, string light, string stud)> Wraps = new()
    {
        ["funky"] = ("8A1060", "D41C86", "F04AA8", "FFD25A"), ["goat"] = ("4A0E18", "7A1A26", "A03038", "565260"), ["hawk"] = ("141E58", "24378C", "4A78D8", "FF5AC8"), ["crow"] = ("6A1E1E", "9C3230", "C4504A", "3A2420"), ["dub"] = ("0A1C5A", "1838A8", "2E66E8", "F0C060"),
        ["rap"] = ("123F26", "1F6A3C", "3E9A56", "F0C050"), ["punk"] = ("1E1E24", "3A3B44", "5E606C", "C8CAD4"), ["owl"] = ("14102A", "2A2348", "4A3F7C", "8E6CF0"), ["pop"] = ("E88CBC", "F8D8E8", "FFFFFF", "F03C94"), ["mantis"] = ("C9A050", "EDE6D2", "FFFFFF", "F2C64C")
    };
    static Rgba Wrap(string key, int x, int r, int n) { var w = Wraps[key]; int c = x % 4, m = n / 2; bool cross = (c + r) % 4 == 0 || (c - r + 40) % 4 == 0; if (n > 4 && r == m && c == 2) return H(w.stud); return r == 0 ? H(w.light) : r == n - 1 ? H(w.dark) : cross ? H(w.dark) : H(w.mid); }

    /// <summary>Grip from, grip to, its first row and rows; guard from; blade from and to, first row at the guard, rows, how far the point rises.</summary>
    static readonly Dictionary<string, (int g0, int g1, int gy, int gn, int blade, int tip, int y, int n, double rise)> Racks = new()
    {
        ["funky"] = (6, 24, 13, 6, 30, 94, 14, 6, 3), ["goat"] = (5, 24, 13, 6, 34, 94, 13, 7, 0), ["hawk"] = (5, 27, 14, 5, 39, 94, 14, 5, 0), ["crow"] = (8, 25, 12, 6, 33, 93, 14, 6, 3), ["dub"] = (5, 22, 13, 5, 31, 94, 14, 6, 5),
        ["rap"] = (5, 24, 13, 6, 31, 92, 14, 7, 3), ["punk"] = (5, 26, 13, 6, 33, 91, 13, 6, 0), ["owl"] = (6, 25, 14, 4, 30, 92, 13, 7, 2), ["pop"] = (6, 26, 14, 5, 34, 92, 13, 6, 2), ["mantis"] = (5, 23, 13, 5, 29, 91, 14, 6, 6)
    };
    static PixelCanvas Rack(string root, string key)
    {
        var o = Halve(Load(Path.Combine(Masters(root), key + ".png")), 0, 0); var k = Racks[key];
        // guard, butt and charms stay as they were chosen from the master, blade and wrap are painted again
        for (int y = 0; y < 32; y++) for (int x = k.blade; x < 96; x++) if (x > k.blade + 4 || (y >= k.y && y < k.y + k.n)) o.Erase(x, y);
        for (int y = 0; y < 32; y++) for (int x = k.g0; x < k.g1; x++) o.Erase(x, y);
        for (int x = k.g0; x < k.g1; x++) for (int r = 0; r < k.gn; r++) o.Px[(k.gy + r) * 96 + x] = Wrap(key, x - k.g0, r, k.gn);
        int len = k.tip - k.blade; for (int i = 0; i < len; i++)
        {
            double u = i / (len - 1.0), left = len - 1 - i; int spine = (int)Math.Round(k.y - k.rise * Math.Pow(u, 2.2)), cut = left < k.n * 1.6 ? (int)Math.Floor((k.n * 1.6 - left) / 1.6) : 0, n = Math.Max(1, k.n - cut); var nick = left < k.n * 2 ? (0, 0) : Nick(key, i, false);
            for (int r = nick.Item1; r < n - nick.Item2; r++) o.Px[(spine + r) * 96 + k.blade + i] = Blade(key, u, i, r == n - 1 - nick.Item2 ? n - 1 : r, n);
        }
        o.Outline(Ink); return o;
    }
}

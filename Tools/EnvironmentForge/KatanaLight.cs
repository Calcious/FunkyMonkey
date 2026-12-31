using ForgeCore;

namespace EnvironmentForge;

/// <summary>
/// The light of the blades at rest, on the wheel and large on its plate. Shapes and colours are those of the sword in Funky's hand
/// (CharacterForge, FunkyKatanasSmall: Shape, Wires, Glows): change them there and here together.
/// </summary>
static partial class KatanaWheel
{
    const int Segments = 9;
    /// <summary>First column of the steel in the large picture.</summary>
    static readonly Dictionary<string, int> Steel = new() { ["funky"] = 60, ["goat"] = 73, ["hawk"] = 81, ["crow"] = 67, ["dub"] = 62, ["rap"] = 65, ["punk"] = 69, ["owl"] = 64, ["pop"] = 71, ["mantis"] = 62 };
    static readonly Dictionary<string, (string wire, string near, string far)> Lights = new()
    {
        ["funky"] = ("FFC83C", "FFC83C", "D8781E"), ["goat"] = ("FFF0B0", "FF7A14", "C43C08"), ["hawk"] = ("FF62D0", "38D8FF", "3468F0"), ["crow"] = ("FFB458", "E8A85C", "8A5028"), ["dub"] = ("D8FF6A", "28D8F0", "5A3CF0"),
        ["rap"] = ("FFF2A8", "FFD048", "58A834"), ["punk"] = ("C858FF", "8CFF28", "9A3CE0"), ["owl"] = ("C4A4FF", "9A6CFF", "5A34C8"), ["pop"] = ("9AF2FF", "FF6CC0", "B050F0"), ["mantis"] = ("3CC45E", "FFF0C0", "F0C050")
    };
    /// <summary>The eyes painted on the peacock's blade, in the large picture: his lights are they.</summary>
    static readonly int[] Eyes = [66, 75, 84, 93, 102, 111, 121, 132, 143];

    /// <summary>Nine lights, built by ten masters. at: 0 to 3 along one light; row: 0 back, 1 body.</summary>
    static bool Shape(string key, int n, int at, int row) => key switch
    {
        "funky" => row == ((n * 4 + at) % 8 is 0 or 1 or 2 or 7 ? 1 : 0) && at != 3, "goat" => row == 1 && at is 1 or 2, "crow" => row == 1 && at != 0 && n != 5,
        "rap" => row == 1 && at is 2 or 3 || row == 0 && at == 3, "punk" => row == 1 && at < new[] { 4, 1, 2, 3, 2, 1, 3, 1, 2, 2 }[n], "owl" => row == 1 && (n % 2 == 0 ? at is 1 or 2 : at == 2),
        "pop" => row == (at is 1 or 2 ? 1 : 0) && at != 0, "mantis" => row == 1, _ => row == 1 && at != 0
    };

    static (int top, int rows) Column(PixelCanvas s, int x)
    {
        // The longest solid run: feathers and drops beside the blade do not count.
        int best = 0, top = 0; for (int y = 0, run = 0; y <= s.Height; y++) if (y < s.Height && s.Get(x, y).A > 127) run++; else { if (run > best) { best = run; top = y - run; } run = 0; }
        return (top, best);
    }
    static int Tip(PixelCanvas s) { int x = s.Width - 1; while (Column(s, x).rows == 0) x--; return x; }

    /// <summary>One picture for each of the nine lights, all as large as the blade.</summary>
    static PixelCanvas NineLights(PixelCanvas blade, string key)
    {
        double scale = blade.Width / 192.0, from = Steel[key] * scale + 1, tip = Tip(blade), step = (tip - 9 * scale - from) / Segments; int thick = scale > .9 ? 2 : 1; var wire = C(Lights[key].wire);
        return PixelCanvas.Strip(Enumerable.Range(0, Segments).Select(n =>
        {
            var o = new PixelCanvas(blade.Width, blade.Height);
            if (key == "dub")
            {
                int ex = (int)(Eyes[n] * scale); var (t, r) = Column(blade, ex); int ey = t + r / 2; if (thick == 1) { o.Set(ex, ey, wire); o.Set(ex + 1, ey, wire); return o; }
                foreach (var (dx, dy) in new[] { (-1, -2), (0, -2), (1, -2), (-2, -1), (2, -1), (-2, 0), (2, 0), (-1, 1), (0, 1), (1, 1) }) o.Set(ex + dx, ey + dy, wire); return o;
            }
            for (int x = (int)Math.Ceiling(from + n * step); x < from + (n + 1) * step; x++)
            {
                var (top, rows) = Column(blade, x); int at = Math.Clamp((int)((x - from - n * step) / step * 4), 0, 3);
                for (int row = 0; row < 2; row++) if (rows > 3 && Shape(key, n, at, row)) for (int k = 0; k < thick; k++) o.Set(x, top + Math.Max(1, (int)Math.Round((rows - thick) * (row == 0 ? .3 : .52))) + k, wire);
            }
            return o;
        }).ToList());
    }

    /// <summary>Light beside the steel, in clear steps: three pixels at the edge, two at the back, narrower towards the point and nothing beyond it.</summary>
    /// <param name="shape">The blade as it is drawn, perhaps turned.</param><param name="flat">The same blade lying flat.</param>
    static PixelCanvas Glow(PixelCanvas shape, PixelCanvas flat, string key, double degrees)
    {
        var o = new PixelCanvas(shape.Width, shape.Height); double a = degrees * Math.PI / 180, cos = Math.Cos(a), sin = Math.Sin(a), scale = flat.Width / 192.0, from = Steel[key] * scale, tip = Tip(flat); Rgba near = C(Lights[key].near), far = C(Lights[key].far);
        (double u, double v) Flat(int x, int y) { double p = x + .5 - shape.Width / 2.0, q = y + .5 - shape.Height / 2.0; return (p * cos - q * sin + flat.Width / 2.0, p * sin + q * cos + flat.Height / 2.0); }
        for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++)
        {
            if (shape.Get(x, y).A > 0) continue; var (u, v) = Flat(x, y); if (u < from || u > tip) continue;
            double d = 9; for (int j = -3; j <= 3; j++) for (int i = -3; i <= 3; i++) if (shape.Get(x + i, y + j).A > 127 && Flat(x + i, y + j).u >= from) d = Math.Min(d, Math.Sqrt(i * i + j * j));
            var (top, rows) = Column(flat, Math.Clamp((int)u, 0, flat.Width - 1)); bool edge = v > top + rows / 2.0; double left = (tip - u) / scale; int most = left < 8 ? 1 : left < 20 ? 2 : 3;
            int ring = d < 1.5 ? 1 : d < 2.5 ? 2 : d < 3.2 ? 3 : 9; if (ring > most || !edge && ring > 2) continue;
            byte alpha = edge ? ring == 1 ? (byte)230 : ring == 2 ? (byte)128 : (byte)56 : ring == 1 ? (byte)110 : (byte)46;
            o.Px[y * o.Width + x] = (ring == 1 ? near : ring == 2 ? Rgba.Lerp(near, far, .5) : far).WithAlpha(alpha);
        }
        return o;
    }

    static PixelCanvas Frame(PixelCanvas strip, int n, int w) { var o = new PixelCanvas(w, strip.Height); for (int y = 0; y < o.Height; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = strip.Get(n * w + x, y); return o; }

    static void SaveLight(Location l, string root, string key)
    {
        var flat = Blade(root, key, false); var big = UiForge.PngReader.Load(Path.Combine(root, "Assets", "Art", "Katanas", $"big_{key}.png")); var turned = AtRest(flat, Turned, 90);
        l.Save($"wheel_{key}_lights.png", NineLights(flat, key)); l.Save($"wheel_{key}_glow_flat.png", Glow(flat, flat, key, 0));
        l.Save($"wheel_{key}_glow.png", PixelCanvas.Strip(Enumerable.Range(0, Rests).Select(n => Glow(Frame(turned, n, Turned), flat, key, 90 + 36 * n)).ToList()));
        l.Save($"plate_{key}_lights.png", NineLights(big, key)); l.Save($"plate_{key}_glow.png", Glow(big, big, key, 0));
    }

    /// <summary>All ten large, as the plate shows them, to look at.</summary>
    public static void Look(Location l, string root, string file)
    {
        var o = new PixelCanvas(400, 5 * 60); o.Fill(C("10191F"));
        for (int i = 0; i < 10; i++)
        {
            string key = Keys[i]; int x = i / 5 * 200 + 4, y = i % 5 * 60 - 2; o.Blit(l.Art($"plate_{key}_glow.png"), x, y); o.Blit(UiForge.PngReader.Load(Path.Combine(root, "Assets", "Art", "Katanas", $"big_{key}.png")), x, y);
            for (int n = 0; n < Segments; n++) { var s = Frame(l.Art($"plate_{key}_lights.png"), n, 192); double lit = n == 5 ? 1 : n == 4 ? .7 : n == 3 ? .45 : .25; for (int q = 0; q < s.Px.Length; q++) if (s.Px[q].A > 0) o.Set(x + q % 192, y + q / 192, s.Px[q].WithAlpha((byte)(lit * 255))); }
        }
        o.Upscale(4).SavePng(file);
    }
}

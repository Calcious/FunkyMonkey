using ForgeCore;

namespace EnvironmentForge;

/// <summary>
/// The katana rack of the Shrine: a giant record in a fixed frame, from sources/katana_wheel_frame.png and katana_wheel_record.png.
/// Its colours stay as they are. The light on the grooves never moves, as on a real record, so everything but the label is one picture.
/// The label and the blades turn: they rest at ten angles and are drawn here once for each of them, so the game turns a picture only while the wheel moves.
/// </summary>
static partial class KatanaWheel
{
    /// <summary>In pixels. Hub: from the foot up. BladeAt: from the hub to the middle of a blade, whose tip points to the hub.</summary>
    public const int Hub = 140, BladeAt = 82, Turned = 104, Rests = 10, Label = 62;
    public static readonly string[] Keys = ["funky", "goat", "hawk", "crow", "dub", "rap", "punk", "owl", "pop", "mantis"];
    // Of the sources. The rows are the upper of the two steps at the foot: without it the wheel fits under the camera, whole and unscaled.
    static Rgba C(string h) => Rgba.Hex(h);
    const int HubX = 160, HubY = 154, RecordMiddle = 104, StepFrom = 287, StepRows = 10;

    static PixelCanvas Source(string root, string file) => Tidy(UiForge.PngReader.Load(Path.Combine(root, "Tools", "EnvironmentForge", "sources", file)));

    /// <summary>Crumbs beside the picture go, holes in the dark outline close, a single white pixel takes the colour beside it.</summary>
    static PixelCanvas Tidy(PixelCanvas s)
    {
        var o = new PixelCanvas(s.Width, s.Height); var seen = new bool[s.Px.Length]; Rgba line = Rgba.Hex("030101");
        for (int i = 0; i < s.Px.Length; i++)
        {
            if (seen[i] || s.Px[i].A < 128) continue; var part = new List<int> { i }; seen[i] = true;
            for (int k = 0; k < part.Count; k++) { int x = part[k] % s.Width, y = part[k] / s.Width; foreach (var (a, b) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) }) if (s.Get(a, b).A > 127 && !seen[b * s.Width + a]) { seen[b * s.Width + a] = true; part.Add(b * s.Width + a); } }
            if (part.Count >= 40) foreach (int k in part) o.Px[k] = s.Px[k];
        }
        var tidy = new PixelCanvas(s.Width, s.Height);
        for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++)
        {
            var p = o.Get(x, y); if (p.A < 128) continue;
            bool edge = y < s.Height - 1 && (o.Get(x - 1, y).A < 128 || o.Get(x + 1, y).A < 128 || o.Get(x, y - 1).A < 128 || o.Get(x, y + 1).A < 128);
            if (edge && p.R + p.G + p.B > 90) p = line;
            else if (p == Rgba.Hex("F1EADB") || p == Rgba.Hex("797980") || p == Rgba.Hex("5D5656")) p = o.Get(x, y + 1) == p ? o.Get(x, y + 2) : o.Get(x, y + 1);
            else if (p == Rgba.Hex("FFFFFF")) p = line;   // the hole of the record
            tidy.Set(x, y, p);
        }
        return tidy;
    }

    /// <summary>Frame, record and its light, without blades. The label under the turning one stays, so nothing shows through at its rim.</summary>
    static PixelCanvas Still(string root, PixelCanvas record)
    {
        var s = Source(root, "katana_wheel_frame.png"); s.Blit(record, HubX - RecordMiddle, HubY - RecordMiddle);
        var c = new PixelCanvas(s.Width, s.Height - StepRows);
        for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) c.Set(x, y, s.Get(x, y < StepFrom ? y : y + StepRows));
        return c;
    }

    static PixelCanvas LabelOf(PixelCanvas record)
    {
        var c = new PixelCanvas(Label, Label);
        for (int y = 0; y < Label; y++) for (int x = 0; x < Label; x++) { double u = x + .5 - Label / 2, v = y + .5 - Label / 2; if (u * u + v * v < 29.8 * 29.8) c.Set(x, y, record.Get(RecordMiddle - Label / 2 + x, RecordMiddle - Label / 2 + y)); }
        return c;
    }

    /// <summary>Twice as large, with corners rounded the way a pixel artist would (Scale2x).</summary>
    static PixelCanvas Twice(PixelCanvas s)
    {
        var o = new PixelCanvas(s.Width * 2, s.Height * 2);
        for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++)
        {
            Rgba p = s.Get(x, y), up = s.Get(x, y - 1), down = s.Get(x, y + 1), left = s.Get(x - 1, y), right = s.Get(x + 1, y); bool soft = up != down && left != right;
            void At(int i, int j, Rgba q) => o.Px[(y * 2 + j) * o.Width + x * 2 + i] = q;
            At(0, 0, soft && left == up ? left : p); At(1, 0, soft && up == right ? right : p); At(0, 1, soft && left == down ? left : p); At(1, 1, soft && down == right ? right : p);
        }
        return o;
    }

    /// <summary>Turned without inventing a colour or blurring a pixel: enlarged eight times first, then every pixel picks one of its own.</summary>
    /// <param name="degrees">Counterclockwise.</param>
    static PixelCanvas Turn(PixelCanvas eight, int width, int height, int size, double degrees)
    {
        var o = new PixelCanvas(size, size); double a = degrees * Math.PI / 180, cos = Math.Cos(a), sin = Math.Sin(a);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            double u = x + .5 - size / 2.0, v = y + .5 - size / 2.0;
            o.Px[y * size + x] = eight.Get((int)Math.Floor((u * cos - v * sin + width / 2.0) * 8 + 1e-6), (int)Math.Floor((u * sin + v * cos + height / 2.0) * 8 + 1e-6));
        }
        return o;
    }

    /// <summary>All ten rests of a picture. Rest n is turned by 36 n degrees more than the first.</summary>
    static PixelCanvas AtRest(PixelCanvas s, int size, double first) { var eight = Twice(Twice(Twice(s))); return PixelCanvas.Strip(Enumerable.Range(0, Rests).Select(n => Turn(eight, s.Width, s.Height, size, first + 36 * n)).ToList()); }

    static PixelCanvas Blade(string root, string key, bool empty) => UiForge.PngReader.Load(Path.Combine(root, "Assets", "Art", "Katanas", $"rack_{key}{(empty ? "_empty" : "")}.png"));

    /// <summary>A katana he has not won: the dark shape with a thin dead rim, so that it can be read on the black record.</summary>
    static PixelCanvas Rimmed(PixelCanvas s)
    {
        var o = new PixelCanvas(s.Width, s.Height); s.Px.CopyTo(o.Px, 0);
        for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++) if (s.Get(x, y).A > 0 && (s.Get(x - 1, y).A == 0 || s.Get(x + 1, y).A == 0 || s.Get(x, y - 1).A == 0 || s.Get(x, y + 1).A == 0)) o.Px[y * s.Width + x] = C("615C78");
        return o;
    }

    /// <summary>A small gold light for the katana he wears.</summary>
    static PixelCanvas Mark() { var c = new PixelCanvas(9, 9); c.Ellipse(new(4.5, 4.5), 4.5, 4.5, C("F2B134").WithAlpha(70)); c.Ellipse(new(4.5, 4.5), 2.5, 2.5, C("F2B134")); c.Rect(3, 3, 2, 2, C("FFF3CF")); return c; }

    public static void Save(Location l, string root)
    {
        var record = Source(root, "katana_wheel_record.png");
        l.Save("katana_wheel.png", Still(root, record)); l.Save("katana_label.png", AtRest(LabelOf(record), Label, 0));
        l.Save("katana_worn.png", Mark());
        foreach (string key in Keys)
        {
            l.Save($"wheel_{key}.png", AtRest(Blade(root, key, false), Turned, 90)); l.Save($"wheel_{key}_flat.png", Rimmed(Blade(root, key, true)));
            SaveLight(l, root, key);
            l.Save($"wheel_{key}_empty.png", Rimmed(AtRest(Blade(root, key, true), Turned, 90)));
        }
    }

    /// <summary>For the review pictures: the wheel at rest with blade 0 at the bottom. x, y is the middle of its foot.</summary>
    public static void Draw(PixelCanvas s, Location l, int x, int y, Func<int, bool> owned)
    {
        for (int k = 0; k < Rests; k++)
        {
            double a = (-90 + 36 * k) * Math.PI / 180; var strip = l.Art($"wheel_{Keys[k]}{(owned(k) ? "" : "_empty")}.png"); int cx = x + (int)Math.Round(Math.Cos(a) * BladeAt), cy = y - Hub - (int)Math.Round(Math.Sin(a) * BladeAt);
            for (int j = 0; j < Turned; j++) for (int i = 0; i < Turned; i++) { var p = strip.Get(k * Turned + i, j); if (p.A > 0) s.Set(cx - Turned / 2 + i, cy - Turned / 2 + j, p); }
        }
    }
}

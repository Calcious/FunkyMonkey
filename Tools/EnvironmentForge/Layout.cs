using System.Text.Json;
using ForgeCore;
namespace EnvironmentForge;

// Serialized 1:1 to layout.json. Units are world units (32 px), y up, floor top y = 0, left edge x = 0.
public record LayerDef(string id, string file, double parallax, double x, double y, double width, double height, int order,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] double scrollY = 0,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] double tileHeight = 0,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] double scrollX = 0,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] double tileWidth = 0);
public record SliceDef(string left, string middle, string right, double tileWidth, double height);
public record PlatformDef(string id, double x, double y, double width, string collision, string sprite, int order);
public record PropDef(string id, string file, double x, double y, string pivot, int order, int frames, double fps, bool loop, bool autoplay, double parallax, bool flipX, double width, double height, string interact, string idleFile, int idleFrames, double idleFps);
public record LightDef(double x, double y, string color, double radius, double intensity);
public record PointDef(double x, double y);
public record BoundsDef(double minX, double minY, double maxX, double maxY);

public sealed class LayoutDoc
{
    public string id { get; set; }
    public string displayName { get; set; }
    public int pixelsPerUnit { get; set; } = 32;
    public double widthUnits { get; set; }
    public string parallaxRule { get; set; } = "x = layout.x + (camera.x - parallaxOriginX) * parallax. 0 = fixed in the world, 1 = locked to the camera, negative = foreground. Horizontal only.";
    public double parallaxOriginX { get; set; } = 10;
    public string positionRule { get; set; } = "Layers: x,y is the bottom-left corner. Props: x,y is the pivot. Platforms: x is the left end, y is the walkable top (sprite top edge). Draw characters at order 0 to 9. After a non-looping prop finishes, loop idleFile if it is set.";
    public BoundsDef cameraBounds { get; set; }
    public Dictionary<string, PointDef> spawns { get; set; } = new();
    public List<LayerDef> layers { get; set; } = new();
    public Dictionary<string, SliceDef> platformSprites { get; set; } = new();
    public List<PlatformDef> platforms { get; set; } = new();
    public List<PropDef> props { get; set; } = new();
    public List<LightDef> lights { get; set; } = new();
}

/// <summary>Collects one location: saves images, records the layout, and renders mocks from that same layout.</summary>
public sealed class Location
{
    public const double Top = 10.5, Bottom = -2.5;
    public const int H = 416, MaxTexture = 8192;
    /// <summary>Highest step between platforms that Check accepts.</summary>
    public double MaxRise = 2.6;
    public readonly LayoutDoc Doc = new();
    readonly Dictionary<string, PixelCanvas> art = new();
    readonly string dir;

    public Location(string root, string id, string name, double width)
    {
        dir = Path.Combine(root, "Assets", "Art", "Environments", id);
        Doc.id = id; Doc.displayName = name; Doc.widthUnits = width; Doc.cameraBounds = new(0, -2, width, 10);
    }

    /// <summary>Full-height layer canvas with one unit of margin at each end of the camera travel.</summary>
    public PixelCanvas NewLayer(double parallax) => new((int)Math.Ceiling(22 + (Doc.widthUnits - 20) * (1 - parallax)) * 32, H);
    public static int Y(double wy) => (int)Math.Round((Top - wy) * 32);
    public static int X(double wx) => (int)Math.Round((wx + 1) * 32);

    public void Save(string file, PixelCanvas c) { if (c.Width > MaxTexture || c.Height > MaxTexture) throw new Exception($"{Doc.id}/{file}: {c.Width}x{c.Height} is over the {MaxTexture} px texture limit"); art[file] = c; c.SavePng(Path.Combine(dir, file)); }
    public void Layer(string id, double parallax, int order, PixelCanvas c, double y = Bottom)
    {
        Save(id + ".png", c);
        Doc.layers.Add(new(id, id + ".png", parallax, -1, y, c.Width / 32.0, c.Height / 32.0, order));
    }
    /// <summary>Vertically seamless tile that the game repeats and moves down at speed units per second.</summary>
    public void ScrollLayer(string id, int order, PixelCanvas tile, double speed)
    {
        Save(id + ".png", tile); Doc.layers.Add(new(id, id + ".png", 0, -1, Bottom, tile.Width / 32.0, tile.Height / 32.0, order, speed, tile.Height / 32.0));
    }
    /// <summary>Tile without a seam from left to right that the game moves to the left at speed units per second. The game stacks two copies, so the tile must be wider than everything the camera can show.</summary>
    public void SideScrollLayer(string id, int order, PixelCanvas tile, double speed)
    {
        double w = tile.Width / 32.0; if (w < Doc.widthUnits + 2) throw new Exception($"{Doc.id}/{id}: tile of {w} units is too short for the camera travel");
        Save(id + ".png", tile); Doc.layers.Add(new(id, id + ".png", 0, -1, Bottom, w, tile.Height / 32.0, order, scrollX: speed, tileWidth: w));
    }
    /// <summary>Repeats one seamless tile across the whole camera travel: one file, layers id_0, id_1, ... The tile must wrap at its edges.</summary>
    public void TiledLayer(string id, double parallax, int order, PixelCanvas tile, double y = Bottom, double startX = -1)
    {
        Save(id + ".png", tile); double w = tile.Width / 32.0, end = 21 + (Doc.widthUnits - 20) * (1 - parallax); int k = 0;
        for (double x = startX; x < end; x += w) Doc.layers.Add(new($"{id}_{k++}", id + ".png", parallax, x, y, w, tile.Height / 32.0, order));
    }
    public void Slices(string id, PixelCanvas l, PixelCanvas m, PixelCanvas r)
    {
        Save($"{id}_left.png", l); Save($"{id}_mid.png", m); Save($"{id}_right.png", r);
        Doc.platformSprites[id] = new($"{id}_left.png", $"{id}_mid.png", $"{id}_right.png", 1, l.Height / 32.0);
    }
    public void Platform(string id, double x, double y, double w, string sprite, int order = -10) => Doc.platforms.Add(new(id, x, y, w, sprite == null ? "ground" : "oneway", sprite, order));
    public void Prop(string id, string file, double x, double y, int order, int frames = 1, double fps = 0, string pivot = "bottom-center", bool loop = true, bool autoplay = true, double parallax = 0, bool flip = false, string interact = null, string idle = null)
    {
        var c = art[file];
        if (c.Width % frames != 0) throw new Exception($"{file}: width {c.Width} does not divide into {frames} frames");
        Doc.props.Add(new(id, file, x, y, pivot, order, frames, fps, frames > 1 && loop, frames > 1 && autoplay, parallax, flip, c.Width / 32.0 / frames, c.Height / 32.0, interact, idle, idle == null ? 0 : art[idle].Width / (c.Width / frames), idle == null ? 0 : 10));
    }
    public void Light(double x, double y, string color, double radius, double intensity) => Doc.lights.Add(new(x, y, color, radius, intensity));
    public void WriteJson() => File.WriteAllText(Path.Combine(dir, "layout.json"), JsonSerializer.Serialize(Doc, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));

    /// <summary>Fails the build if any camera position shows a hole or a platform is out of single-jump reach.</summary>
    public void Check()
    {
        if (Doc.layers.GroupBy(l => l.id).Any(g => g.Count() > 1) || Doc.props.GroupBy(q => q.id).Any(g => g.Count() > 1)) throw new Exception($"{Doc.id}: duplicate layer or prop id");
        var cams = new List<double> { 10, Doc.widthUnits / 2, Doc.widthUnits - 10 }; for (double x = 17; x < Doc.widthUnits - 10; x += 7) cams.Add(x);
        foreach (double x in cams) foreach (double y in new[] { 3.625, 4.375 })
            if (Mock(x, y, 0, (_, _, _) => { }).Px.Any(p => p.R == 255 && p.G == 0 && p.B == 255)) throw new Exception($"{Doc.id}: uncovered pixels with the camera at {x}, {y}");
        foreach (var p in Doc.platforms.Where(p => p.collision == "oneway"))
            if (!Doc.platforms.Any(q => q != p && q.y < p.y && p.y - q.y <= MaxRise)) throw new Exception($"{Doc.id}: {p.id} is unreachable");
    }

    public PixelCanvas Art(string file) => art[file];
    public IEnumerable<string> Files => art.Keys;

    public PixelCanvas Mock(double camX, double camY, int tick, Action<PixelCanvas, Func<double, int>, Func<double, int>> actors, Func<PropDef, int?> frameOf = null, Action<PixelCanvas, Func<double, int>, Func<double, int>> behind = null)
    {
        var s = new PixelCanvas(640, 360); s.Fill(Rgba.Hex("FF00FF"));
        double left = camX - 10, top = camY + 5.625;
        int Sx(double wx, double p) => (int)Math.Round((wx + (camX - Doc.parallaxOriginX) * p - left) * 32);
        int Sy(double wy) => (int)Math.Round((top - wy) * 32);
        var draws = new List<(int order, int seq, Action run)>(); int n = 0;
        foreach (var l in Doc.layers.Where(l => l.tileHeight > 0)) for (int k = l.scrollY < 0 ? -1 : 0; k < 3; k++) { double ly = l.y - l.scrollY * tick / 60.0 % l.tileHeight + k * l.tileHeight; draws.Add((l.order, n++, () => s.Blit(art[l.file], Sx(l.x, l.parallax), Sy(ly + l.height)))); }
        foreach (var l in Doc.layers.Where(l => l.tileWidth > 0)) for (int k = 0; k < 2; k++) { double lx = l.x - l.scrollX * tick / 60.0 % l.tileWidth + k * l.tileWidth; draws.Add((l.order, n++, () => s.Blit(art[l.file], Sx(lx, l.parallax), Sy(l.y + l.height)))); }
        foreach (var l in Doc.layers.Where(l => l.tileHeight == 0 && l.tileWidth == 0)) { int lx = Sx(l.x, l.parallax); if (lx < 640 && lx + art[l.file].Width > 0) draws.Add((l.order, n++, () => s.Blit(art[l.file], lx, Sy(l.y + l.height)))); }
        foreach (var p in Doc.platforms.Where(p => p.sprite != null)) draws.Add((p.order, n++, () =>
        {
            var d = Doc.platformSprites[p.sprite]; int k = (int)p.width;
            for (int i = 0; i < k; i++) s.Blit(art[i == 0 ? d.left : i == k - 1 ? d.right : d.middle], Sx(p.x + i, 0), Sy(p.y));
        }));
        foreach (var p in Doc.props) draws.Add((p.order, n++, () =>
        {
            var a = art[p.file]; int fw = a.Width / p.frames, f = frameOf?.Invoke(p) ?? (p.autoplay ? (int)(tick / 60.0 * p.fps) % p.frames : 0);
            int x0 = Sx(p.x, p.parallax) - (p.pivot.EndsWith("left") ? 0 : fw / 2), y0 = p.pivot switch { "top-center" => Sy(p.y), "center" => Sy(p.y) - a.Height / 2, _ => Sy(p.y) - a.Height };
            if (x0 >= 640 || x0 + fw <= 0) return;
            for (int y = 0; y < a.Height; y++) for (int x = 0; x < fw; x++) s.Set(x0 + x, y0 + y, a.Get(f * fw + (p.flipX ? fw - 1 - x : x), y));
        }));
        if (behind != null) draws.Add((-20, n++, () => behind(s, x => Sx(x, 0), Sy)));
        draws.Add((1, n++, () => actors(s, x => Sx(x, 0), Sy)));
        foreach (var d in draws.OrderBy(d => d.order).ThenBy(d => d.seq)) d.run();
        return s;
    }
}

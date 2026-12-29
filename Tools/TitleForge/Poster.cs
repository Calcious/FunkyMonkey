using System.Numerics;
using ForgeCore;
using static TitleForge.Geo;
namespace TitleForge;

/// <summary>Who stands where. Places are pixels of the 1280x720 picture; the canvas has spare room on every side.</summary>
public static partial class Poster
{
    public const int BleedX = 240, BleedY = 60, W = 1280 + BleedX * 2, H = 720 + BleedY * 2;
    public static Fig New(double s) { var f = new Fig((int)(W * s), (int)(H * s)) { S = s }; f.X = Xf.At(BleedX * s, BleedY * s, 0, s); return f; }

    sealed record Role(Action<Fig> Draw, double X, double Y, double Deg, double K, bool Flip, Rim[] Rims);
    static readonly Dictionary<string, Role> cast = new()
    {
        ["funky"] = new(f => Funky.Draw(f, 0, 0, 1), 652, 350, 0, 2.85, false, [new(-150, "FFC65A", .5, .95, 3.4), new(-25, "FFB24A", .45, .9, 3), new(70, "D8206E", .3, .35, 3)]),
        ["tail"] = new(f => Funky.Tail(f, 0, 0, 1), 652, 350, 0, 2.85, false, [new(-150, "FFC65A", .4, .85, 3), new(70, "D8206E", .3, .35, 3)]),
        ["goat"] = new(Goat.Draw, 392, 270, 0, 1.0, false, [new(-20, "FFB24A", .5, .9, 3), new(170, "E8481C", .5, .9, 3)]),
        ["owl"] = new(Owl.Draw, 902, 266, 0, 1.0, false, [new(-160, "FFC27A", .4, .8, 2.6), new(-10, "8A5CFF", .6, .95, 3)]),
        ["crow"] = new(Crow.Draw, 196, 410, 0, .92, true, [new(-20, "FFC27A", .4, .85, 3), new(170, "9CC85A", .4, .7, 2.6)]),
        ["hawk"] = new(Hawk.Draw, 124, 272, 0, .96, false, [new(-10, "FF8AB0", .45, .8, 2.6), new(-160, "35E6FF", .5, .95, 3)]),
        ["peacock"] = new(Peacock.Draw, 1112, 306, 0, .84, true, [new(-165, "FFC27A", .4, .7, 2.6), new(-20, "A45CFF", .5, .9, 3)]),
        ["rat"] = new(Rat.Draw, 920, 566, 0, .97, false, [new(-160, "FFC65A", .4, .85, 2.8), new(10, "B040FF", .5, .95, 3)]),
        ["flamingo"] = new(Flamingo.Draw, 1126, 588, 0, .9, false, [new(-160, "FFC65A", .4, .8, 2.6), new(0, "6CF4FF", .5, .9, 2.8)]),
        ["panda"] = new(Panda.Draw, 360, 506, 0, .97, false, [new(-20, "FFC65A", .45, .9, 3), new(170, "7CE05A", .45, .85, 3)]),
    };
    public static Fig Paint(string who, double s) { var f = New(s); var r = cast[who]; f.Rims.AddRange(r.Rims); f.In(r.X, r.Y, r.Deg, r.K, r.Flip, () => r.Draw(f)); f.Edge(); return f; }
    static readonly string[] back = ["goat", "owl", "peacock"], middle = ["hawk", "crow", "flamingo", "tail", "panda", "rat"];
    static Vector3 Haze(Vector3 c, string hex, double t, double mul) => Vector3.Lerp(c * (float)mul, Tone.Hex(hex), (float)t);
    static Fig Group(string[] who, double s) { var g = New(s); foreach (string n in who) g.Over(Paint(n, s)); return g; }
    public static (string name, Fig art)[] Layers(double s)
    {
        var sky = New(s); Backdrop.Sky(sky);
        var b = Group(back, s); b.Grade((x, y, c) => Haze(c, x < 640 ? "3A1838" : "2E1A4C", .05 + .6 * Step(330, 540, y), .97));
        b.Over(Backdrop.Smoke(s, x => 470 - 60 * Math.Exp(-Math.Pow((x - 640) / 300, 2)), 150, "2A1236", "FF8A4A", 11, .85));
        var m = Group(middle, s); m.Grade((x, y, c) => Haze(c, "2A1236", .5 * Step(600, 700, y), 1));
        var hero = Paint("funky", s); hero.Grade((x, y, c) => Haze(c, "3A1438", .4 * Step(650, 730, y), 1.05));
        var near = Backdrop.Smoke(s, x => 676 - 26 * Math.Pow(Math.Abs(x - 640) / 640, 2), 80, "140A1C", "E0563A", 23, 1);
        var logo = New(s); Logo.Draw(logo, 640, 20, 96);
        // nothing may end in a hard line on a screen taller than 16:9
        foreach (var f in new[] { b, m, hero, near }) for (int j = 0; j < f.H; j++) for (int i = 0; i < f.W; i++) f.A[j * f.W + i] *= (float)Step(778, 738, j / s - BleedY);
        return [("sky", sky), ("back", b), ("middle", m), ("hero", hero), ("near", near), ("logo", logo)];
    }
    /// <summary>What the glints may touch: his lenses, his blade, the letters.</summary>
    public static PixelCanvas[] Masks(double s)
    {
        var lens = New(s); var blade = New(s); var letters = New(s); var r = cast["funky"]; lens.In(r.X, r.Y, r.Deg, r.K, false, () => Funky.LensMask(lens)); blade.In(r.X, r.Y, r.Deg, r.K, false, () => Funky.BladeMask(blade)); Logo.Mask(letters, 640, 20, 96);
        return [Shrink(lens.Out(), (int)s), Shrink(blade.Out(), (int)s), Shrink(letters.Out(), (int)s)];
    }
    public static PixelCanvas Small(Fig f, double s) => Shrink(f.Out(), (int)s);
    public static PixelCanvas Half(PixelCanvas c) => Shrink(c, 2);
    static PixelCanvas Shrink(PixelCanvas c, int k)
    {
        if (k == 1) return c; var o = new PixelCanvas(c.Width / k, c.Height / k);
        for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) { double r = 0, g = 0, b = 0, a = 0; for (int v = 0; v < k; v++) for (int u = 0; u < k; u++) { var p = c.Px[(y * k + v) * c.Width + x * k + u]; r += p.R * p.A; g += p.G * p.A; b += p.B * p.A; a += p.A; } if (a > 0) o.Px[y * o.Width + x] = new((byte)(r / a + .5), (byte)(g / a + .5), (byte)(b / a + .5), (byte)(a / (k * k) + .5)); }
        return o;
    }
    public static void Look(string who, string file, int[] r)
    {
        var f = New(1); foreach (string n in who.Split('+')) f.Over(Paint(n, 1)); if (r.Length < 5) r = [0, 0, 1280, 720, 1]; int z = r[4]; var o = f.Out(r[0] + BleedX, r[1] + BleedY, r[2], r[3]); for (int i = 0; i < o.Px.Length; i++) o.Px[i] = Rgba.Lerp(new Rgba(88, 60, 74), o.Px[i] with { A = 255 }, o.Px[i].A / 255.0); o.Upscale(z).SavePng(file);
    }
}

using ForgeCore;

namespace EnvironmentForge;

/// <summary>
/// The wheel as it stands in the Shrine: half as large as the one of the close-up, so that its swords are as long as the one in Funky's hand. They are
/// that sword, pixel for pixel (CharacterForge, FunkyKatanasSmall). Rings, record, label, crest and lanterns are drawn for this size;
/// beams and foot come from the large picture. Also here, for both sizes: the light in the place of the katana he wears.
/// </summary>
static partial class KatanaWheel
{
    /// <summary>Of the small wheel, in pixels. Half of Hub, BladeAt and Label, so both wheels lie exactly on each other when the camera is twice as near.</summary>
    public const int SmallHub = 70, SmallBladeAt = 41, SmallTurned = 64, SmallLabel = 32, SmallW = 56, SmallH = 22;
    static readonly Rgba Line = Rgba.Hex("0B0304");

    /// <summary>Every 2 by 2 pixels become the colour most of them have. Gold counts more, so thin lines live.</summary>
    static PixelCanvas Half(PixelCanvas s)
    {
        var o = new PixelCanvas(s.Width / 2, s.Height / 2);
        for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++)
        {
            var votes = new Dictionary<Rgba, double>(); int solid = 0;
            for (int k = 0; k < 4; k++) { var p = s.Get(x * 2 + k % 2, y * 2 + k / 2); if (p.A < 128) continue; solid++; votes[p] = votes.GetValueOrDefault(p) + (p.R > 180 && p.G > 120 ? 1.6 : p.R + p.G + p.B < 60 ? .8 : 1); }
            if (solid > 1) o.Px[y * o.Width + x] = votes.MaxBy(v => v.Value).Key;
        }
        return o;
    }

    static readonly string[] Crest =
    [
        "KK...KLK...KK",
        "KLK.KLLLK.KLK",
        "KMLKLLLLLKLMK",
        "KMLLLMLMLLLMK",
        "KMKKLLMLLKKMK",
        "KMLKKLMLKKLMK",
        "KDMLLMKMLLMDK",
        ".KDMKLLLKMDK.",
        ".KDMLKKKLMDK.",
        "..KDDMMMDDK.."
    ];
    static readonly string[] Lantern =
    [
        "......KK......",
        ".....KRRK.....",
        "....KR..RK....",
        "...KRRRRRRK...",
        "...KKKKKKKK...",
        "..KEGGGGGGEK..",
        ".KEGYYYYYYGEK.",
        "KEGGYYYYYYGGEK",
        "KEOGOOOOOOGOEK",
        "KEGYWWWWWWYGEK",
        "KEGYWWWWWWYGEK",
        "KEOGOOOOOOGOEK",
        "KEGYWWWWWWYGEK",
        "KEGYWWWWWWYGEK",
        "KEOGOOOOOOGOEK",
        "KEGYWWWWWWYGEK",
        "KEGGYYYYYYGGEK",
        "KEOGOOOOOOGOEK",
        ".KEGYYYYYYGEK.",
        "..KEGGGGGGEK..",
        "...KKKKKKKK...",
        "...KRRRRRRK...",
        "....KKKKKK...."
    ];
    static readonly Dictionary<char, Rgba> Ink = new() { ['K'] = Line, ['R'] = C("7D2D2C"), ['D'] = C("93623E"), ['M'] = C("C28D58"), ['L'] = C("E8BB78"), ['E'] = C("D9A873"), ['O'] = C("DDAE78"), ['G'] = C("F0CF9C"), ['Y'] = C("F8E2B0"), ['W'] = C("FFF3C0") };
    static void Stamp(PixelCanvas c, string[] rows, int x, int y) { for (int j = 0; j < rows.Length; j++) for (int i = 0; i < rows[j].Length; i++) if (rows[j][i] != '.') c.Px[(y + j) * c.Width + x + i] = Ink[rows[j][i]]; }

    static PixelCanvas SmallStill(PixelCanvas large)
    {
        var near = Half(large); int w = near.Width, h = near.Height, hub = h - SmallHub; double cx = w / 2.0;
        // The lanterns are drawn anew: the reduced ones go, with their hooks.
        for (int y = 39; y < 72; y++) for (int x = 0; x < w; x++) if (x < 22 || x >= w - 22) near.Px[y * w + x] = Rgba.Clear;
        var c = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            double u = x + .5 - cx, v = hub - y - .5, r = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u), lit = Math.Cos(a - 2.2);   // light from the upper left
            Rgba p; bool Thin(double at) => r > at - 1 && r <= at;
            if (r > 58.5) { p = near.Get(x, y); if (p.A > 0 && y < h - 1 && (near.Get(x - 1, y).A == 0 || near.Get(x + 1, y).A == 0 || near.Get(x, y - 1).A == 0 || near.Get(x, y + 1).A == 0) && p.R + p.G + p.B < 420) p = Line; c.Px[y * w + x] = p; continue; }
            if (r > 57.5) p = Line;
            else if (Thin(56)) p = lit > .1 ? C("E8BB78") : lit > -.6 ? C("AF7949") : C("6E3F2B");
            else if (r > 56) p = lit > .55 ? C("7D2D2C") : C("591820");
            else if (Thin(48)) p = lit < .2 ? C("E8BB78") : C("AF7949");
            else if (r > 48) p = r > 53 ? C("46131A") : lit > .75 && r > 51 ? C("7D2D2C") : C("651B23");
            else if (r > 43.5) p = lit > .4 ? C("290C0E") : C("452121");
            else if (r > 42.5) p = lit < 0 ? C("CC9A4C") : C("87663B");
            else
            {   // The record: two still fans of light in clear steps, and a groove every few pixels that cuts through them.
                double fan = Math.Abs(Math.IEEERemainder(a - 2.42, Math.PI)); int groove = (int)Math.Floor(r); bool cut = groove % 6 == 3;
                p = r > 41 || r < 18 ? C("020102") : fan < .1 ? C(cut ? "AB7F40" : "EAB65D") : fan < .17 ? C(cut ? "624C33" : "CC9A4C") : fan < .24 ? C(cut ? "212020" : "87663B") : fan < .33 ? C(cut ? "0F0D0B" : "4A3D31") : fan < .42 && groove % 6 is 1 or 2 ? C("212020") : cut ? C("212020") : C("020102");
            }
            c.Px[y * w + x] = p;
        }
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { double u = x + .5 - cx, v = hub - y - .5; if (u * u + v * v <= 58.5 * 58.5 && y < 25 && Math.Abs(Math.Abs(u) - 27.5) < 4.5 && near.Get(x, y).A > 0) c.Px[y * w + x] = near.Get(x, y); }
        Stamp(c, Crest, 74, 8); Stamp(c, Lantern, 7, 38); Stamp(c, Lantern, w - 21, 38);
        return c;
    }

    /// <summary>The sun of the label, turned.</summary>
    static PixelCanvas SmallSun(double degrees)
    {
        var c = new PixelCanvas(SmallLabel, SmallLabel);
        for (int y = 0; y < SmallLabel; y++) for (int x = 0; x < SmallLabel; x++)
        {
            double u = x + .5 - SmallLabel / 2, v = SmallLabel / 2 - y - .5, r = Math.Sqrt(u * u + v * v); if (r > 15.5) continue; double a = Math.Atan2(v, u) * 180 / Math.PI - degrees, ray = Math.Abs(Math.IEEERemainder(a, 30)) / 15;
            c.Px[y * SmallLabel + x] = r > 14.5 ? C("880949") : r > 13.7 ? C("EAB65D") : r < 1.7 ? C("030101") : r < 4.5 ? C("BD0F67") : r < 7 ? C("EAB65D") : r < 12.5 && ray < .75 * (12.5 - r) / 5.5 ? C("EAB65D") : C("BD0F67");
        }
        return c;
    }

    /// <summary>The sword from his hand, lying flat, hilt left, in the middle of 56 x 22, still without its outline.</summary>
    static PixelCanvas InHand(string root, string key)
    {
        var fine = UiForge.PngReader.Load(Path.Combine(root, "Assets", "Art", "Katanas", "Resources", "Katanas", $"sword_{key}.png")); if (fine.Width != 54 * 8 || fine.Height != 19 * 8) throw new Exception($"sword_{key}.png is not 8 times 54x19");
        var o = new PixelCanvas(SmallW, SmallH); for (int y = 0; y < 19; y++) for (int x = 0; x < 54; x++) o.Px[(y + 1) * SmallW + x + 1] = fine.Get(x * 8 + 4, y * 8 + 4); return o;
    }
    static bool Solid(PixelCanvas s, int x, int y) => s.Get(x, y).A > 127;
    static bool Edge(PixelCanvas s, int x, int y) => Solid(s, x - 1, y) || Solid(s, x + 1, y) || Solid(s, x, y - 1) || Solid(s, x, y + 1);
    static PixelCanvas Lined(PixelCanvas s) { var o = new PixelCanvas(s.Width, s.Height); for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++) o.Px[y * s.Width + x] = Solid(s, x, y) ? s.Get(x, y) : Edge(s, x, y) ? C("0B0809") : Rgba.Clear; return o; }
    static double Off(PixelCanvas s, int x, int y) { double d = 9; for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) if (Solid(s, x + i, y + j)) d = Math.Min(d, Math.Sqrt(i * i + j * j)); return d; }
    static byte Al(double a) => (byte)Math.Clamp(a * 255, 0, 255);

    /// <summary>A picture for every frame of a strip.</summary>
    static PixelCanvas Each(PixelCanvas strip, int size, Func<PixelCanvas, PixelCanvas> make) => PixelCanvas.Strip(Enumerable.Range(0, Rests).Select(n => make(Frame(strip, n, size))).ToList());

    /// <summary>
    /// The place of the katana he wears: a sword of light. A bright rim, thin lines inside, a halo outside, in its own two colours. Hollow, so it cannot
    /// be taken for a sword, and bright, so it cannot be taken for an empty place. The game lets it breathe.
    /// </summary>
    static PixelCanvas Hologram(PixelCanvas sword, string key)
    {
        var o = new PixelCanvas(sword.Width, sword.Height); Rgba near = C(Lights[key].near), far = C(Lights[key].far), wire = Rgba.Lerp(near, C("FFFFFF"), .35);
        for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++)
        {
            double d = Solid(sword, x, y) ? 0 : Off(sword, x, y);
            o.Px[y * o.Width + x] = d == 0 ? !Solid(sword, x - 1, y) || !Solid(sword, x + 1, y) || !Solid(sword, x, y - 1) || !Solid(sword, x, y + 1) ? wire : y / 2 % 2 == 0 ? near.WithAlpha(Al(.36)) : C("050309").WithAlpha(150)
                : d < 1.2 ? near.WithAlpha(Al(.5)) : d < 2.3 ? far.WithAlpha(Al(.25)) : Rgba.Clear;
        }
        return o;
    }

    static PixelCanvas SmallLocked(PixelCanvas lined) { var o = new PixelCanvas(lined.Width, lined.Height); for (int i = 0; i < o.Px.Length; i++) if (lined.Px[i].A > 0) o.Px[i] = C("15121E"); return Rimmed(o); }
    static PixelCanvas SmallGlow(PixelCanvas lined, string key) { var o = new PixelCanvas(lined.Width, lined.Height); for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) { if (Solid(lined, x, y)) continue; double d = Off(lined, x, y); if (d < 1.2) o.Px[y * o.Width + x] = C(Lights[key].near).WithAlpha(Al(.8)); else if (d < 2.3) o.Px[y * o.Width + x] = C(Lights[key].far).WithAlpha(Al(.4)); } return o; }

    /// <summary>White, the shape of the whole wheel: the short glint in which the small pictures and the large ones change places.</summary>
    static PixelCanvas Glint(PixelCanvas wheel) { var o = new PixelCanvas(wheel.Width, wheel.Height); for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) if (Solid(wheel, x, y)) { int band = (x + y) / 3 % 16; o.Px[y * o.Width + x] = C("FFFFFF").WithAlpha(band < 9 ? (byte)255 : band < 12 ? (byte)225 : (byte)195); } return o; }

    static void SaveSmall(Location l, string root, PixelCanvas large)
    {
        var still = SmallStill(large); l.Save("katana_wheel.png", still); l.Save("katana_glint.png", Glint(still));
        l.Save("katana_label_small.png", PixelCanvas.Strip(Enumerable.Range(0, Rests).Select(n => SmallSun(36 * n)).ToList()));
        foreach (string key in Keys)
        {
            var bare = InHand(root, key); var flat = Lined(bare); var turned = Each(AtRest(bare, SmallTurned, 90), SmallTurned, Lined);
            l.Save($"small_{key}.png", turned); l.Save($"small_{key}_flat.png", flat);
            l.Save($"small_{key}_glow.png", Each(turned, SmallTurned, s => SmallGlow(s, key))); l.Save($"small_{key}_glow_flat.png", SmallGlow(flat, key));
            l.Save($"small_{key}_empty.png", Each(turned, SmallTurned, SmallLocked)); l.Save($"small_{key}_empty_flat.png", SmallLocked(flat));
            l.Save($"small_{key}_worn.png", Each(turned, SmallTurned, s => Hologram(s, key))); l.Save($"small_{key}_worn_flat.png", Hologram(flat, key));
            l.Save($"wheel_{key}_worn.png", Each(l.Art($"wheel_{key}.png"), Turned, s => Hologram(s, key))); l.Save($"wheel_{key}_worn_flat.png", Hologram(Blade(root, key, false), key));
        }
    }
}

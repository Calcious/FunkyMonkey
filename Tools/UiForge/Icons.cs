using ForgeCore;

namespace UiForge;

/// <summary>Emblem-style icons. Each is drawn natively at every size it is used, so the game never scales them.</summary>
static partial class Icons
{
    static readonly Rgba Ink = CorePalette.Ink, Cream = CorePalette.Cream, Gold = CorePalette.Gold;

    public static readonly Dictionary<string, (Rgba color, Action<Pen> draw)> All = new()
    {
        ["icon_shrine"] = (CorePalette.Magenta, Shrine), ["icon_funky"] = (CorePalette.BrightTeal, Funky), ["icon_metal"] = (Rgba.Hex("FF7A1A"), Goat),
        ["icon_pop"] = (Rgba.Hex("FF9AC8"), Flamingo), ["icon_dub"] = (Rgba.Hex("3FA9F5"), Peacock), ["icon_rap"] = (Rgba.Hex("8CCB3F"), Panda),
        ["icon_grunge"] = (Rgba.Hex("C98A4B"), Crow), ["icon_synth"] = (Rgba.Hex("9B6CFF"), Hawk), ["icon_emo"] = (Rgba.Hex("B83A5E"), Owl), ["icon_punk"] = (Rgba.Hex("2EF58A"), Rat),
    };

    /// <param name="ring">Replaces the icon's own record color.</param>
    public static PixelCanvas Draw(string name, int size, Rgba? ring = null) => Draw(ring ?? All[name].color, All[name].draw, size);

    public static PixelCanvas DrawSaturday(int size) => Draw(Gold, p => Funky(p, true), size);

    static PixelCanvas Draw(Rgba color, Action<Pen> draw, int size)
    {
        var record = new PixelCanvas(size, size); double c = size / 2.0;
        Rgba dark = Rgba.Lerp(color, CorePalette.Midnight, .72), mid = Rgba.Lerp(color, CorePalette.Midnight, .5);
        record.Ellipse(new(c, c), c - 1, c - 1, (u, v) =>
        {
            double r = Math.Sqrt(u * u + v * v);
            if (r > .9) return color;
            bool shine = Math.Abs(u + v) < .22 * r; // light catching the grooves
            return ((int)(r * size / 4)) % 2 == 0 ? shine ? mid : dark : shine ? dark : Rgba.Lerp(dark, Ink, .45);
        });
        var art = new PixelCanvas(size, size); draw(new Pen(art, size, color));
        art.Rim(0, -1, Rgba.Lerp(color, Cream, .55)); art.Outline(Ink, true);
        record.Blit(art, 0, 0); record.Outline(Ink); return record;
    }

    public sealed class Pen(PixelCanvas c, double s, Rgba color)
    {
        public readonly Rgba Main = color, Light = Rgba.Lerp(color, CorePalette.Cream, .5), Shade = Rgba.Lerp(color, CorePalette.Plum, .5), Deep = Rgba.Lerp(color, CorePalette.Ink, .7);
        Pt P(double x, double y) => new(x * s, y * s);
        public void Dot(double x, double y, double rx, double ry, Rgba k, double deg = 0) => c.Ellipse(P(x, y), rx * s, ry * s, k, deg);
        public void Bar(double x, double y, double x2, double y2, double a, double b, Rgba k) => c.Limb(P(x, y), P(x2, y2), a * s, b * s, k);
        /// <summary>A round thing painted point by point, from -1 to 1 both ways.</summary>
        public void Disc(double x, double y, double r, Func<double, double, Rgba> shader) => c.Ellipse(P(x, y), r * s, r * s, shader);
        /// <summary>A line that never gets thinner than a pixel, so small sizes keep it.</summary>
        public void Line(double x, double y, double x2, double y2, double r, Rgba k) { r = Math.Max(r, .62 / s); Bar(x, y, x2, y2, r, r, k); }
        public void Shape(Rgba k, params double[] v) => c.Poly(Points(v), k);
        public void Curve(Rgba k, params double[] v) => c.Poly(PixelCanvas.Smooth(Points(v)), k);
        List<Pt> Points(double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); return o; }
    }

    static void Shrine(Pen p)
    {
        p.Dot(.5, .5, .2, .2, Gold);
        p.Curve(p.Main, .14, .22, .5, .29, .86, .22, .84, .35, .5, .38, .16, .35);
        p.Shape(p.Shade, .24, .45, .76, .45, .76, .52, .24, .52);
        p.Shape(p.Main, .28, .34, .37, .34, .34, .82, .23, .82); p.Shape(p.Main, .63, .34, .72, .34, .77, .82, .66, .82);
    }

    /// <summary>Matches the character studies: low straw hat, shaggy mane, dark glasses over both eyes, a closed smirk, prayer beads.</summary>
    static void Funky(Pen p) => Funky(p, false);

    /// <param name="saturday">The Saturday Night outfit: cream-white hat, crimson band, amber glasses.</param>
    static void Funky(Pen p, bool saturday)
    {
        Rgba mane = Rgba.Hex("5E1F2C"), face = Rgba.Hex("B0706A"), faceLight = Rgba.Hex("DDA491"), lens = Rgba.Hex(saturday ? "8A4A12" : "10141C"), straw = Rgba.Hex(saturday ? "E9DCC2" : "CB9A4A"), strawLight = Rgba.Hex(saturday ? "FFF8E8" : "EFCB82"), strawDark = Rgba.Hex(saturday ? "A8957A" : "93632F"), bead = Rgba.Hex("8A4A22");
        p.Shape(mane, .26, .36, .17, .48, .23, .5, .14, .62, .22, .63, .16, .76, .27, .75, .28, .88, .72, .88, .76, .76, .84, .76, .78, .64, .85, .6, .77, .5, .8, .44, .72, .36);
        p.Dot(.53, .55, .22, .2, face); p.Dot(.57, .68, .2, .125, faceLight);
        p.Dot(.41, .55, .115, .1, Gold); p.Dot(.65, .55, .115, .1, Gold); p.Dot(.41, .55, .09, .077, lens); p.Dot(.65, .55, .09, .077, lens); p.Bar(.38, .53, .42, .51, .016, .016, Cream); p.Bar(.62, .53, .66, .51, .016, .016, Cream);
        p.Dot(.53, .655, .012, .01, Ink); p.Dot(.6, .655, .012, .01, Ink); p.Line(.44, .735, .6, .745, .009, Ink); p.Line(.6, .745, .68, .715, .009, Ink); p.Line(.68, .715, .725, .66, .009, Ink); // the smirk climbs one cheek only
        for (int i = 0; i < 7; i++) { double t = (i - 3) / 3.0; double x = .5 + t * .25, y = .91 - t * t * .1, r = i == 3 ? .055 : .046; p.Dot(x, y, r, r, Rgba.Hex("3A1C10")); p.Dot(x, y, r - .013, r - .013, i == 3 ? Rgba.Hex("F28A2E") : bead); p.Dot(x - .012, y - .014, .012, .012, i == 3 ? Cream : Rgba.Hex("C97F3E")); }
        p.Shape(strawDark, .03, .37, .5, .43, .98, .44, .94, .47, .5, .47, .05, .41); p.Shape(straw, .5, .06, .55, .06, .97, .44, .5, .44, .03, .38); p.Shape(strawLight, .48, .06, .53, .06, .3, .3, .06, .38, .03, .38);
        p.Shape(saturday ? Rgba.Hex("B01E33") : CorePalette.Magenta, .31, .22, .69, .23, .76, .3, .5, .32, .24, .28); p.Dot(.5, .27, .045, .045, Gold);
        p.Bar(.42, .35, .4, .41, .008, .008, strawDark); p.Bar(.6, .35, .64, .42, .008, .008, strawDark); p.Bar(.76, .35, .82, .42, .008, .008, strawDark);
    }

    static void Goat(Pen p)
    {
        Rgba bone = Rgba.Hex("D9CDB8"), horn = CorePalette.Steel;
        foreach (int m in new[] { -1, 1 })
        {
            double X(double d) => .5 + m * d;
            p.Bar(X(.1), .3, X(.27), .2, .075, .07, horn); p.Bar(X(.27), .2, X(.4), .33, .07, .055, horn); p.Bar(X(.4), .33, X(.36), .52, .055, .025, horn);
            p.Bar(X(.2), .18, X(.22), .3, .012, .012, CorePalette.Iron); p.Bar(X(.31), .2, X(.27), .31, .012, .012, CorePalette.Iron);
        }
        p.Shape(bone, .34, .3, .66, .3, .7, .44, .59, .68, .57, .78, .43, .78, .41, .68, .3, .44);
        p.Shape(p.Main, .35, .43, .46, .49, .43, .54, .36, .5); p.Shape(p.Main, .65, .43, .54, .49, .57, .54, .64, .5);
        p.Shape(Ink, .46, .66, .54, .66, .5, .73); p.Shape(p.Shade, .43, .77, .57, .77, .5, .93);
    }

    static void Flamingo(Pen p)
    {
        p.Curve(p.Shade, .22, .66, .48, .56, .74, .66, .84, .84, .5, .9, .2, .84);
        p.Bar(.42, .7, .62, .55, .07, .06, p.Main); p.Bar(.62, .55, .58, .4, .06, .055, p.Main); p.Bar(.58, .4, .42, .32, .055, .05, p.Main); p.Bar(.42, .32, .44, .2, .05, .05, p.Main);
        p.Dot(.5, .2, .115, .095, p.Main); p.Shape(Cream, .58, .14, .73, .2, .72, .27, .59, .25); p.Shape(Ink, .7, .19, .76, .25, .7, .35, .65, .26);
        p.Dot(.52, .18, .025, .025, Ink); p.Shape(Gold, .24, .3, .28, .4, .38, .41, .3, .47, .33, .57, .24, .51, .15, .57, .18, .47, .1, .41, .2, .4);
    }

    static void Peacock(Pen p)
    {
        for (int i = -2; i <= 2; i++)
        {
            double a = i * 32 * Math.PI / 180, x = .5 + Math.Sin(a) * .31, y = .6 - Math.Cos(a) * .36;
            p.Bar(.5, .72, x, y, .02, .05, CorePalette.BrightTeal); p.Dot(x, y, .1, .13, CorePalette.BrightTeal, i * 32); p.Dot(x, y, .065, .085, Gold, i * 32); p.Dot(x, y, .035, .05, Rgba.Hex("2A2F8F"), i * 32);
        }
        p.Bar(.5, .56, .5, .82, .055, .11, p.Main); p.Dot(.5, .53, .085, .085, p.Main); p.Shape(Gold, .46, .55, .54, .55, .5, .64); p.Dot(.465, .51, .02, .02, Ink); p.Dot(.535, .51, .02, .02, Ink);
    }

    static void Panda(Pen p)
    {
        // Small round ears, heavy lids in black patches, a smile in one corner, the golden microphone under his chin. The same face is the sticker mark_mc_bamboo (Tools/VfxForge/Rap.cs).
        Rgba fur = Rgba.Hex("2B2A33"), lid = Rgba.Hex("4A4A58");
        foreach (int q in new[] { -1, 1 }) { p.Dot(.5 + q * .27, .23, .12, .12, fur); p.Dot(.5 + q * .27, .24, .06, .06, p.Main); }
        p.Dot(.5, .5, .36, .31, Rgba.Hex("D9C9A4")); p.Dot(.49, .475, .345, .285, Cream);
        foreach (int q in new[] { -1, 1 }) { double x = .5 + q * .165; p.Dot(x, .48, .1, .13, fur, q * -28); p.Dot(x - q * .008, .495, .05, .043, Cream); p.Dot(x - q * .012, .505, .026, .03, Ink); p.Shape(lid, .5 + q * .07, .455, .5 + q * .245, .435, .5 + q * .245, .485, .5 + q * .07, .497); }
        p.Dot(.5, .6, .055, .038, Ink); p.Line(.5, .62, .5, .665, .009, Ink); p.Line(.5, .665, .44, .678, .009, Ink); p.Line(.5, .665, .58, .688, .009, Ink); p.Line(.58, .688, .645, .645, .01, Ink);
        p.Bar(.22, .92, .44, .835, .045, .045, Ink); p.Bar(.22, .92, .44, .835, .03, .03, Gold); p.Dot(.51, .81, .1, .092, Ink); p.Dot(.51, .81, .08, .072, Gold); p.Dot(.49, .797, .038, .03, Cream);
    }

    static void Crow(Pen p)
    {
        Rgba feather = Rgba.Hex("4A4454");
        p.Curve(p.Main, .2, .72, .36, .62, .64, .62, .8, .74, .78, .9, .22, .9); p.Bar(.3, .7, .3, .88, .015, .015, p.Shade); p.Bar(.5, .68, .5, .88, .015, .015, p.Shade); p.Bar(.68, .7, .68, .88, .015, .015, p.Shade);
        p.Curve(feather, .26, .32, .4, .16, .56, .2, .62, .38, .56, .62, .36, .66, .22, .52); p.Shape(feather, .3, .24, .16, .12, .32, .16, .3, .06, .46, .17);
        p.Shape(feather, .26, .4, .1, .52, .27, .56); p.Curve(Gold, .57, .28, .78, .34, .86, .52, .76, .46, .58, .44); p.Bar(.42, .33, .56, .36, .02, .02, Ink); p.Dot(.49, .38, .035, .03, CorePalette.Danger with { G = 120 });
    }

    static void Hawk(Pen p)
    {
        p.Dot(.5, .42, .24, .24, CorePalette.Magenta); for (int i = 0; i < 3; i++) p.Shape(p.Deep, .22, .44 + i * .075, .78, .44 + i * .075, .78, .47 + i * .075, .22, .47 + i * .075);
        p.Shape(p.Main, .5, .5, .9, .26, .8, .5, .62, .68, .5, .88, .38, .68, .2, .5, .1, .26); p.Shape(p.Light, .5, .5, .9, .26, .66, .5, .5, .66, .34, .5, .1, .26);
        p.Shape(p.Shade, .5, .56, .57, .68, .5, .88, .43, .68); p.Shape(Gold, .46, .56, .54, .56, .5, .67);
    }

    static void Owl(Pen p)
    {
        p.Dot(.62, .3, .25, .25, Cream); p.Dot(.7, .25, .22, .22, p.Deep);
        p.Curve(Rgba.Hex("4B4660"), .24, .34, .5, .36, .76, .34, .8, .64, .64, .88, .36, .88, .2, .64); p.Shape(Rgba.Hex("4B4660"), .24, .44, .18, .2, .42, .37); p.Shape(Rgba.Hex("4B4660"), .76, .44, .82, .2, .58, .37);
        p.Dot(.37, .53, .125, .125, Cream); p.Dot(.63, .53, .125, .125, Cream); p.Dot(.39, .54, .065, .075, p.Main); p.Dot(.61, .54, .065, .075, p.Main);
        p.Shape(Gold, .45, .6, .55, .6, .5, .72); p.Shape(Rgba.Hex("2B2A33"), .24, .4, .52, .44, .24, .56); p.Bar(.35, .67, .35, .78, .015, .02, p.Main);
    }

    static void Rat(Pen p)
    {
        // In profile, as on the design sheet: ragged mohawk, torn ear with a safety pin, a scar over a narrowed eye, long snout, buck teeth, spiked collar. The same face is in the stamp mark_punk_rat (Tools/VfxForge/Punk.cs).
        Rgba fur = Rgba.Hex("7E7E8F"), dark = Rgba.Hex("5C5C6A"), coal = Rgba.Hex("1A1A20"), light = Rgba.Hex("A6A6B6"), hair = Rgba.Hex("FF2E7A"), hairDark = Rgba.Hex("A8124E"), pink = Rgba.Hex("D98AA0"), ash = Rgba.Hex("C7C7D1");
        double[] tx = [.13, .23, .36, .5, .62], ty = [.22, .08, .03, .07, .18], fx = [.26, .31, .4, .5, .58];
        for (int k = 0; k < 5; k++) { p.Shape(hairDark, fx[k] - .09, .42, tx[k], ty[k], fx[k] + .1, .4); p.Shape(hair, fx[k] - .05, .42, tx[k] + .012, ty[k] + .02, fx[k] + .095, .4); }
        p.Bar(.29, .84, .56, .87, .075, .06, coal); for (int k = 0; k < 4; k++) p.Shape(ash, .23 + k * .1, .84, .27 + k * .1, .97, .33 + k * .1, .85);
        p.Dot(.42, .56, .24, .22, dark); p.Dot(.45, .53, .23, .19, fur); p.Bar(.58, .57, .86, .64, .14, .055, fur); p.Bar(.54, .74, .75, .77, .065, .035, dark); p.Shape(coal, .56, .695, .89, .69, .78, .75, .58, .745); p.Bar(.6, .49, .84, .59, .025, .018, light);
        p.Shape(Cream, .75, .69, .87, .685, .855, .785, .765, .785); p.Line(.812, .7, .812, .775, .006, dark); p.Dot(.9, .61, .045, .04, pink);
        p.Dot(.24, .43, .145, .155, dark, -20); p.Dot(.24, .44, .095, .11, pink, -20); p.Shape(coal, .08, .31, .17, .38, .1, .43); p.Line(.13, .52, .2, .62, .014, Gold); p.Line(.2, .62, .13, .63, .014, Gold);
        p.Shape(coal, .47, .44, .72, .54, .66, .6, .5, .56); p.Shape(Cream, .53, .49, .69, .55, .645, .585, .54, .56); p.Dot(.625, .548, .026, .03, hair); p.Bar(.46, .41, .73, .52, .024, .017, coal); p.Line(.6, .38, .54, .64, .009, pink);
    }
}

using ForgeCore;
using static ForgeCore.CorePalette;

namespace UiForge;

/// <summary>One picture per Remix Attack, taken from the key moment of its scene, on the same record as the emblems.</summary>
static partial class Icons
{
    static Rgba K(string hex) => Rgba.Hex(hex);

    public static readonly Dictionary<string, (Rgba color, Action<Pen> draw)> RemixArt = new()
    {
        ["remix_goat"] = (K("FF7A1A"), BurningNote), ["remix_hawk"] = (K("9B6CFF"), Convertible), ["remix_crow"] = (K("C98A4B"), BulbAndStool),
        ["remix_dub"] = (K("3FA9F5"), OneButton), ["remix_rap"] = (K("8CCB3F"), DroppedMic), ["remix_punk"] = (K("2EF58A"), BurningDumpster), ["remix_owl"] = (K("B83A5E"), DearDiary), ["remix_pop"] = (K("FF9AC8"), CostumeChange), ["remix_funky"] = (K("F2B134"), FunkyBlast),
    };

    public static PixelCanvas DrawRemix(string name, int size) => Draw(RemixArt[name].color, name == "remix_funky" && size == 16 ? FunkyBlastSmall : RemixArt[name].draw, size);

    /// <summary>One jacket on a hanger that is already another one, under the light.</summary>
    static void CostumeChange(Pen p)
    {
        Rgba pink = K("FF3DA5"), deep = K("B01E70"), white = K("FFF3F8"), shade = K("D9B8CC"), aqua = K("35E6FF");
        p.Shape(K("6A2A58"), .3, .0, .7, .0, .98, .96, .02, .96); p.Dot(.5, .93, .4, .06, K("FF9AC8")); // the light
        p.Line(.5, .08, .5, .2, .025, Gold); p.Line(.44, .06, .5, .08, .022, Gold); p.Line(.5, .19, .24, .32, .025, Gold); p.Line(.5, .19, .76, .32, .025, Gold);
        p.Shape(pink, .5, .26, .4, .24, .24, .31, .1, .62, .23, .68, .31, .52, .28, .86, .5, .86); p.Shape(deep, .5, .26, .4, .24, .37, .32, .5, .56); p.Shape(deep, .1, .6, .23, .66, .22, .7, .09, .64);
        p.Shape(white, .5, .26, .6, .24, .76, .31, .9, .62, .77, .68, .69, .52, .72, .86, .5, .86); p.Shape(shade, .5, .26, .6, .24, .63, .32, .5, .56); p.Shape(Gold, .9, .6, .77, .66, .78, .7, .91, .64); p.Line(.5, .5, .5, .86, .016, Ink);
        foreach (double y in new[] { .64, .75 }) { p.Dot(.41, y, .024, .024, aqua); p.Dot(.59, y, .024, .024, Gold); }
        foreach (var (x, y, r) in new[] { (.16, .2, .11), (.87, .16, .08) }) p.Shape(Cream, x, y - r, x + r * .25, y - r * .25, x + r, y, x + r * .25, y + r * .25, x, y + r, x - r * .25, y + r * .25, x - r, y, x - r * .25, y - r * .25);
    }

    /// <summary>One note on fire in front of a wall of amps.</summary>
    static void BurningNote(Pen p)
    {
        Rgba box = K("3A2B33"), cone = K("8A7480");
        foreach (double x in new[] { .1, .52 }) { p.Shape(box, x, .52, x + .38, .52, x + .38, .92, x, .92); p.Dot(x + .19, .73, .135, .135, cone); p.Dot(x + .19, .73, .06, .06, Ink); }
        p.Curve(K("E8371E"), .5, .04, .66, .2, .74, .16, .84, .4, .74, .64, .5, .74, .28, .66, .18, .44, .3, .3, .36, .34); p.Curve(Gold, .52, .22, .68, .4, .7, .52, .5, .66, .34, .56, .34, .42);
        p.Line(.6, .22, .6, .54, .04, Ink); p.Bar(.6, .24, .74, .34, .05, .04, Ink); p.Dot(.51, .56, .115, .085, Ink, -20);
    }

    /// <summary>An open car against a striped sun, the blade held out behind it.</summary>
    static void Convertible(Pen p)
    {
        Rgba pink = K("FF3DA5"), cyan = K("35E6FF");
        p.Dot(.5, .42, .32, .32, Gold); foreach (double y in new[] { .42, .5, .57 }) p.Shape(K("8A2F7A"), .16, y, .84, y, .84, y + .035, .16, y + .035);
        p.Line(.04, .47, .42, .47, .025, cyan); p.Dot(.47, .43, .075, .075, K("B0706A")); p.Shape(K("EFCB82"), .34, .41, .47, .27, .61, .41);
        p.Shape(pink, .06, .58, .34, .55, .56, .55, .64, .55, .9, .61, .95, .75, .06, .75); p.Line(.62, .56, .55, .41, .025, cyan); p.Shape(K("FFA3D2"), .08, .59, .9, .62, .9, .655, .08, .63);
        foreach (double x in new[] { .26, .74 }) { p.Dot(x, .76, .105, .105, Ink); p.Dot(x, .76, .05, .05, Cream); }
    }

    /// <summary>A bare bulb over an empty stool.</summary>
    static void BulbAndStool(Pen p)
    {
        p.Dot(.5, .87, .38, .07, K("7A6032")); p.Dot(.5, .27, .26, .25, K("4A3D22")); p.Dot(.5, .27, .19, .185, K("8A6E30"));
        p.Line(.5, .02, .5, .14, .025, Steel); p.Dot(.5, .27, .125, .13, K("FFD75A")); p.Dot(.47, .25, .065, .07, Cream);
        p.Dot(.5, .6, .23, .06, K("C98A4B")); p.Dot(.5, .585, .19, .035, K("E8B070")); p.Line(.36, .64, .3, .88, .035, K("C98A4B")); p.Line(.64, .64, .7, .88, .035, K("C98A4B")); p.Line(.34, .77, .66, .77, .025, K("8E5A30"));
    }

    /// <summary>One finger, one button.</summary>
    static void OneButton(Pen p)
    {
        Rgba skin = K("B0706A"), light = K("DDA491"), sleeve = DeepTeal;
        p.Shape(K("22304A"), .12, .74, .88, .74, .96, .93, .04, .93); p.Dot(.5, .73, .3, .115, K("7A1048")); p.Dot(.5, .67, .3, .115, Magenta); p.Dot(.43, .64, .14, .04, K("FF8FBE"));
        p.Shape(sleeve, .38, .02, .74, .02, .71, .16, .41, .16); p.Line(.41, .16, .71, .16, .025, Gold);
        p.Dot(.56, .3, .17, .13, skin); p.Bar(.46, .34, .46, .59, .055, .05, skin); p.Line(.445, .3, .445, .56, .018, light); foreach (double x in new[] { .56, .65 }) p.Line(x, .33, x, .42, .012, K("6E3F42"));
        foreach (var (x, y, x2, y2) in new[] { (.14, .52, .24, .58), (.27, .36, .33, .47), (.86, .54, .76, .59) }) p.Line(x, y, x2, y2, .022, Gold);
    }

    /// <summary>A golden microphone on its long way down.</summary>
    static void DroppedMic(Pen p)
    {
        p.Shape(K("4C6F2A"), .3, .06, .7, .06, .88, .92, .12, .92); p.Dot(.5, .88, .34, .06, K("8CCB3F"));
        foreach (var (x, y, y2) in new[] { (.27, .12, .34), (.42, .06, .2), (.72, .14, .36) }) p.Line(x, y, x, y2, .018, Cream);
        p.Bar(.61, .24, .47, .54, .055, .085, K("2B2A33")); p.Bar(.585, .25, .46, .5, .016, .02, Steel); p.Bar(.4, .51, .56, .58, .035, .035, Gold); p.Dot(.43, .66, .145, .135, Gold); p.Dot(.39, .62, .06, .05, Cream); p.Line(.33, .69, .52, .73, .015, K("9A6A1E")); p.Line(.38, .77, .5, .59, .015, K("9A6A1E"));
    }

    /// <summary>A dumpster on fire, rolling downhill.</summary>
    static void BurningDumpster(Pen p)
    {
        p.Curve(K("E8371E"), .2, .52, .14, .3, .28, .36, .36, .1, .5, .28, .64, .06, .7, .32, .86, .24, .84, .54); p.Curve(Gold, .28, .54, .28, .42, .38, .44, .42, .28, .52, .42, .62, .26, .68, .44, .76, .42, .74, .56);
        p.Shape(K("1D7A4C"), .1, .46, .92, .56, .82, .84, .18, .76); p.Shape(K("2EF58A"), .08, .43, .94, .53, .93, .6, .08, .5); foreach (double x in new[] { .32, .52, .7 }) p.Line(x, .56 + x * .1, x + .01, .7 + x * .1, .02, K("0F4A2E"));
        p.Dot(.27, .83, .065, .065, Ink); p.Dot(.74, .89, .065, .065, Ink); p.Dot(.27, .83, .025, .025, Cream); p.Dot(.74, .89, .025, .025, Cream);
    }

    /// <summary>The little book, one line in it, and the feather that wrote it.</summary>
    static void DearDiary(Pen p)
    {
        Rgba cover = K("2B2240"), page = K("F3EEF8"), old = K("C9C2DA"), vane = K("423359"), light = K("A78BFF");
        p.Shape(cover, .02, .42, .5, .5, .98, .42, .98, .9, .5, .98, .02, .9); p.Shape(page, .07, .38, .3, .38, .49, .47, .49, .9, .3, .82, .07, .82); p.Shape(old, .93, .38, .7, .38, .51, .47, .51, .9, .7, .82, .93, .82); p.Line(.5, .46, .5, .92, .02, cover);
        p.Line(.14, .53, .25, .52, .022, K("6B4C7F")); p.Line(.28, .54, .42, .58, .022, K("6B4C7F")); // one line, no more
        p.Curve(K("0B0B12"), .5, .64, .48, .4, .62, .16, .97, .0, .98, .24, .84, .46, .62, .56); p.Curve(vane, .54, .52, .55, .36, .68, .16, .94, .04, .74, .3); p.Curve(light, .58, .5, .76, .3, .94, .07, .94, .22, .82, .42, .66, .52); p.Line(.47, .7, .93, .06, .02, Cream); p.Line(.46, .71, .5, .64, .03, Gold);
        foreach (var (x, y, d) in new[] { (.2, .2, 30.0), (.36, .08, -40.0) }) { p.Dot(x, y, .09, .035, K("0B0B12"), d); p.Dot(x, y, .065, .018, light, d); }
    }

    // ---------- the three relics that came with the Remix Attacks ----------

    /// <summary>A record with a lightning bolt through it.</summary>
    static void ChargedRecord(Pen p)
    {
        p.Dot(.46, .54, .34, .34, K("1D1A26")); p.Dot(.46, .54, .27, .27, K("3A3348")); p.Dot(.46, .54, .23, .23, K("1D1A26")); p.Dot(.46, .54, .14, .14, Magenta); p.Dot(.46, .54, .04, .04, Cream);
        p.Shape(Gold, .74, .05, .46, .48, .62, .5, .42, .93, .88, .4, .7, .39, .88, .08); p.Shape(Cream, .74, .08, .52, .43, .58, .44, .8, .09);
    }

    /// <summary>A full flask balanced on the point of a skull's grin: everything back, or nothing.</summary>
    static void SkullFlask(Pen p)
    {
        Rgba bone = K("E9DCC2"), shade = K("A8957A"), glass = K("FF8A2E");
        p.Dot(.5, .62, .29, .25, bone); p.Shape(bone, .34, .74, .66, .74, .63, .93, .37, .93); p.Dot(.6, .7, .16, .14, shade); p.Dot(.47, .62, .25, .22, bone);
        p.Dot(.38, .63, .08, .085, Ink); p.Dot(.62, .63, .08, .085, Ink); p.Dot(.38, .64, .035, .035, K("E8435C")); p.Dot(.62, .64, .035, .035, K("E8435C")); p.Shape(Ink, .5, .7, .54, .77, .46, .77);
        foreach (double x in new[] { .43, .5, .57 }) p.Line(x, .83, x, .92, .014, Ink);
        p.Bar(.5, .06, .5, .15, .055, .055, K("7A3F1C")); p.Dot(.5, .28, .155, .13, glass); p.Dot(.5, .32, .13, .075, Gold); p.Dot(.44, .25, .035, .04, Cream);
    }

    /// <summary>A broad foot in a sandal that has taken root.</summary>
    static void RootedFoot(Pen p)
    {
        Rgba skin = K("B0706A"), light = K("DDA491"), wood = K("8A5A2E"), root = K("6E3F1E"), leaf = K("7CC24A");
        p.Bar(.38, .1, .38, .46, .12, .1, DeepTeal); p.Line(.27, .38, .49, .38, .03, Gold); p.Bar(.38, .44, .4, .56, .085, .1, skin); p.Bar(.4, .58, .74, .61, .095, .075, skin); p.Bar(.42, .53, .66, .57, .025, .025, light);
        p.Line(.56, .5, .5, .67, .028, Magenta); p.Shape(wood, .24, .67, .87, .67, .87, .75, .24, .75); p.Shape(K("C98A4B"), .24, .67, .87, .67, .87, .695, .24, .695);
        foreach (var (x, x2, y2) in new[] { (.32, .16, .9), (.42, .4, .94), (.62, .66, .94), (.76, .9, .88) }) p.Bar(x, .75, x2, y2, .045, .015, root);
        p.Dot(.9, .56, .07, .035, leaf, -35); p.Line(.84, .68, .88, .58, .014, leaf);
    }
}

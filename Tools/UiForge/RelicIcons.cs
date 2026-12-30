using ForgeCore;

namespace UiForge;

/// <summary>Relic icons on the same record as the emblems, so they belong to the same family.</summary>
static partial class Icons
{
    static readonly Rgba Venom = Rgba.Hex("8FD13A"), Heart = Rgba.Hex("E8435C"), Wind = CorePalette.BrightTeal, Nectar = Rgba.Hex("F2A93B"), Plate = Rgba.Hex("9FB3C4"), Sky = Rgba.Hex("7FB8FF"), Dizzy = Rgba.Hex("FFD24A");

    public static readonly Dictionary<string, (Rgba color, Action<Pen> draw)> RelicArt = new()
    {
        ["relic_poison"] = (Venom, PoisonDrop), ["relic_regen"] = (Heart, GrowingHeart), ["relic_speed"] = (Wind, WingedSandal),
        ["relic_refill"] = (Nectar, TwoGourds), ["relic_armor"] = (Plate, ArmoredFist), ["relic_air"] = (Sky, FeatheredBlade),
        ["relic_stagger"] = (Dizzy, RungBell),
        ["relic_remix"] = (CorePalette.Magenta, ChargedRecord), ["relic_risk"] = (Rgba.Hex("E8435C"), SkullFlask), ["relic_steady"] = (Rgba.Hex("7CC24A"), RootedFoot),
        ["relic_siphon"] = (Rgba.Hex("E8435C"), Siphon)
    };

    public static PixelCanvas DrawRelic(string name, int size) => Draw(RelicArt[name].color, RelicArt[name].draw, size);

    /// <summary>What drips from the blade runs through a curled tube into a heart.</summary>
    static void Siphon(Pen p)
    {
        Rgba deep = Rgba.Hex("9C1F3C"), steel = Rgba.Hex("DDE6EE"), dark = Rgba.Hex("6E8496"), glass = Rgba.Hex("9FE8E0");
        p.Shape(steel, .04, .04, .17, .06, .62, .4, .56, .48, .1, .16); p.Line(.09, .08, .58, .45, .018, dark); p.Line(.5, .52, .68, .34, .035, CorePalette.Gold); p.Line(.62, .45, .78, .57, .045, CorePalette.Magenta);
        foreach (var (x, y, x2, y2) in new[] { (.2, .24, .15, .44), (.15, .44, .12, .6), (.12, .6, .16, .78), (.16, .78, .3, .82), (.3, .82, .42, .76) }) p.Bar(x, y, x2, y2, .062, .062, glass);
        foreach (var (x, y, x2, y2) in new[] { (.2, .26, .15, .44), (.15, .44, .12, .6), (.12, .6, .16, .78), (.16, .78, .3, .82), (.3, .82, .44, .76) }) p.Bar(x, y, x2, y2, .034, .034, Heart);
        p.Dot(.53, .7, .15, .13, Heart); p.Dot(.76, .7, .15, .13, Heart); p.Shape(Heart, .39, .75, .9, .75, .645, .98); p.Shape(deep, .9, .74, .645, .98, .645, .89, .8, .77); p.Dot(.5, .67, .045, .04, Rgba.Hex("FFA3A3"));
    }

    /// <summary>A fat drop with a skull's face.</summary>
    static void PoisonDrop(Pen p)
    {
        Rgba deep = Rgba.Hex("4C8A24"), light = Rgba.Hex("D4F58A");
        p.Shape(Venom, .5, .1, .64, .34, .76, .54, .24, .54, .36, .34); p.Dot(.5, .6, .28, .27, Venom);
        p.Dot(.62, .7, .16, .14, deep); p.Dot(.48, .6, .24, .23, Venom); p.Line(.36, .4, .3, .54, .028, light); p.Dot(.3, .62, .025, .035, light);
        p.Dot(.39, .59, .075, .085, Ink); p.Dot(.61, .59, .075, .085, Ink); p.Shape(Ink, .5, .66, .54, .73, .46, .73);
        foreach (double x in new[] { .42, .5, .58 }) p.Bar(x, .78, x, .84, .018, .018, Ink);
    }

    /// <summary>A heart with a banana leaf sprouting from it.</summary>
    static void GrowingHeart(Pen p)
    {
        Rgba deep = Rgba.Hex("9C1F3C"), light = Rgba.Hex("FFA3A3"), leaf = Rgba.Hex("7CC24A"), vein = Rgba.Hex("3F7A2E");
        p.Curve(leaf, .5, .34, .52, .16, .7, .07, .86, .12, .78, .28, .62, .34); p.Line(.53, .32, .78, .15, .014, vein);
        p.Dot(.35, .45, .19, .17, Heart); p.Dot(.65, .45, .19, .17, Heart); p.Shape(Heart, .17, .52, .83, .52, .5, .9);
        p.Shape(deep, .83, .5, .5, .9, .5, .78, .72, .54); p.Dot(.31, .41, .06, .05, light);
        p.Bar(.5, .47, .5, .69, .05, .05, Cream); p.Bar(.39, .58, .61, .58, .05, .05, Cream);
    }

    /// <summary>A wooden sandal with a wing, leaving speed lines.</summary>
    static void WingedSandal(Pen p)
    {
        Rgba wood = Rgba.Hex("B8763A"), shade = Rgba.Hex("6E3F1E"), light = Rgba.Hex("E6AE68");
        p.Shape(Cream, .46, .56, .1, .3, .28, .3, .12, .14, .36, .2, .3, .06, .58, .28, .62, .56); p.Line(.24, .32, .5, .5, .013, Wind); p.Line(.28, .19, .54, .42, .013, Wind);
        p.Shape(wood, .28, .58, .84, .54, .92, .62, .84, .68, .28, .7); p.Shape(light, .28, .58, .84, .54, .88, .58, .28, .62);
        p.Shape(shade, .36, .7, .48, .69, .46, .84, .38, .84); p.Shape(shade, .66, .68, .78, .68, .76, .82, .68, .82);
        p.Line(.6, .58, .76, .42, .022, CorePalette.Magenta); p.Line(.76, .42, .82, .56, .022, CorePalette.Magenta);
        p.Line(.06, .62, .2, .62, .014, Wind); p.Line(.1, .76, .28, .76, .014, Wind);
    }

    /// <summary>Two gourds, the second one filling up.</summary>
    static void TwoGourds(Pen p)
    {
        Rgba skin = Rgba.Hex("C9742E"), dark = Rgba.Hex("7A3F1C"), light = Rgba.Hex("FFD98A");
        void Gourd(double x, double y, double s, Rgba body, Rgba shine)
        {
            p.Bar(x, y - .34 * s, x, y - .24 * s, .09 * s, .09 * s, dark); p.Dot(x, y - .12 * s, .13 * s, .13 * s, body); p.Dot(x, y + .16 * s, .22 * s, .2 * s, body);
            p.Line(x - .1 * s, y, x + .1 * s, y, .035 * s, CorePalette.Magenta); p.Dot(x - .1 * s, y + .1 * s, .04 * s, .06 * s, shine);
        }
        Gourd(.67, .42, .92, dark, skin); Gourd(.37, .52, 1.15, Nectar, light);
        p.Dot(.67, .6, .15, .09, skin); p.Line(.84, .84, .84, .62, .035, Cream); p.Shape(Cream, .84, .5, .93, .65, .75, .65);
    }

    /// <summary>An armored fist closed around a hilt, blade up.</summary>
    static void ArmoredFist(Pen p)
    {
        Rgba deep = Rgba.Hex("4E6070"), light = Rgba.Hex("E6F0F7"), gold = CorePalette.Gold;
        p.Shape(light, .5, .06, .57, .16, .57, .4, .43, .4, .43, .16); p.Line(.5, .12, .5, .4, .016, deep); p.Bar(.32, .42, .68, .42, .045, .045, gold);
        p.Shape(Plate, .28, .48, .72, .48, .78, .58, .72, .72, .3, .72, .24, .6); p.Shape(deep, .32, .72, .7, .72, .76, .92, .26, .92);
        foreach (double x in new[] { .37, .48, .59 }) p.Line(x, .5, x, .64, .018, deep);
        p.Shape(light, .28, .48, .72, .48, .7, .52, .28, .53); p.Dot(.7, .62, .07, .06, Plate); p.Bar(.3, .79, .72, .79, .03, .03, gold);
    }

    /// <summary>A temple bell with a crack in it, struck so hard that stars fly.</summary>
    static void RungBell(Pen p)
    {
        Rgba deep = Rgba.Hex("9A5A1E"), light = Rgba.Hex("FFF0B0"), body = Rgba.Hex("E0982E");
        p.Bar(.5, .12, .5, .22, .09, .09, deep);
        p.Shape(body, .4, .2, .6, .2, .7, .34, .74, .62, .82, .72, .18, .72, .26, .62, .3, .34);
        p.Shape(deep, .6, .2, .7, .34, .74, .62, .82, .72, .66, .72, .62, .5); p.Bar(.2, .74, .8, .74, .05, .05, light); p.Dot(.5, .84, .07, .07, deep);
        p.Line(.38, .3, .35, .56, .03, light); p.Line(.52, .28, .46, .42, .028, Ink); p.Line(.46, .42, .56, .52, .028, Ink); p.Line(.56, .52, .5, .66, .028, Ink);
        foreach (var (x, y, s) in new[] { (.14, .3, .1), (.88, .24, .12), (.9, .52, .07) })
            p.Shape(CorePalette.Magenta, x, y - s, x + s * .28, y - s * .28, x + s, y, x + s * .28, y + s * .28, x, y + s, x - s * .28, y + s * .28, x - s, y, x - s * .28, y - s * .28);
    }

    /// <summary>A blade with a wing, high above a cloud line.</summary>
    static void FeatheredBlade(Pen p)
    {
        Rgba deep = Rgba.Hex("3E68B0"), steel = Rgba.Hex("E6F0F7");
        p.Shape(Cream, .5, .5, .1, .16, .3, .2, .14, .32, .32, .34, .18, .46, .36, .46, .28, .56, .46, .6); p.Line(.24, .24, .48, .5, .014, Sky); p.Line(.26, .4, .46, .54, .014, Sky);
        p.Shape(steel, .9, .1, .84, .24, .52, .62, .44, .54, .76, .18); p.Line(.86, .15, .5, .56, .014, deep);
        p.Line(.38, .5, .56, .68, .04, CorePalette.Gold); p.Line(.45, .61, .32, .74, .05, CorePalette.Magenta);
        p.Dot(.5, .88, .2, .05, Sky); p.Dot(.32, .85, .1, .05, Sky); p.Dot(.7, .85, .1, .045, Sky);
    }
}

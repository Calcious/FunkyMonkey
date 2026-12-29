using ForgeCore;

namespace UiForge;

/// <summary>Relic icons on the same record as the emblems, so they belong to the same family.</summary>
static partial class Icons
{
    static readonly Rgba Venom = Rgba.Hex("8FD13A"), Heart = Rgba.Hex("E8435C"), Wind = CorePalette.BrightTeal;

    public static readonly Dictionary<string, (Rgba color, Action<Pen> draw)> RelicArt = new()
    {
        ["relic_poison"] = (Venom, PoisonDrop), ["relic_regen"] = (Heart, GrowingHeart), ["relic_speed"] = (Wind, WingedSandal)
    };

    public static PixelCanvas DrawRelic(string name, int size) => Draw(RelicArt[name].color, RelicArt[name].draw, size);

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
}

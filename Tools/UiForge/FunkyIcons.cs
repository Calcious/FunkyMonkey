using ForgeCore;
using static ForgeCore.CorePalette;

namespace UiForge;

/// <summary>Funky's own Remix Attack, known from the start. Its small size is a drawing of its own.</summary>
static partial class Icons
{
    /// <summary>Funky Explosion: his hair, his glasses, and everything going off behind them.</summary>
    public static void FunkyBlast(Pen p)
    {
        for (int i = 0; i < 12; i++) { double a = (i * 30 + 15) * Math.PI / 180, b = .19, r = i % 2 == 0 ? .52 : .47; p.Shape(i % 2 == 0 ? Magenta : K("FFF0C0"), .5 + Math.Cos(a - b) * .2, .47 + Math.Sin(a - b) * .2, .5 + Math.Cos(a) * r, .47 + Math.Sin(a) * r, .5 + Math.Cos(a + b) * .2, .47 + Math.Sin(a + b) * .2); }
        Rgba hair = K("5E1F2C"), lit = K("9A3E4C"), skin = K("DDA491");
        for (int i = 0; i < 10; i++) { double a = i * 36 * Math.PI / 180; p.Dot(.5 + Math.Cos(a) * .24, .4 + Math.Sin(a) * .21, .11, .11, i is > 4 and < 8 ? lit : hair); } p.Dot(.5, .41, .27, .24, hair); p.Dot(.42, .29, .1, .07, lit);
        p.Shape(skin, .33, .5, .67, .5, .7, .66, .6, .84, .4, .84, .3, .66); p.Dot(.38, .56, .11, .095, Gold); p.Dot(.62, .56, .11, .095, Gold); p.Dot(.38, .56, .07, .06, Ink); p.Dot(.62, .56, .07, .06, Ink); p.Bar(.42, .73, .58, .73, .04, .04, Ink); p.Line(.43, .715, .57, .715, .02, Cream); p.Line(.35, .58, .39, .53, .02, K("FFFFFF"));
    }
    /// <summary>At 16 px: hair, glasses, four rays.</summary>
    public static void FunkyBlastSmall(Pen p)
    {
        foreach (var (x, y) in new[] { (.02, .2), (.98, .2), (.0, .72), (1.0, .72) }) p.Line(.5, .45, x, y, .07, Gold);
        p.Dot(.5, .37, .4, .35, K("7A2A38")); p.Dot(.38, .2, .14, .09, K("C0606C")); p.Shape(K("DDA491"), .28, .5, .72, .5, .7, .86, .3, .86); p.Dot(.34, .56, .15, .13, Ink); p.Dot(.66, .56, .15, .13, Ink); p.Line(.16, .43, .84, .43, .05, Gold); p.Dot(.3, .53, .05, .05, Cream); p.Dot(.62, .53, .05, .05, Cream); p.Bar(.42, .79, .58, .79, .035, .035, Ink);
    }
}

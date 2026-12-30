using ForgeCore;
using static ForgeCore.CorePalette;

namespace UiForge;

/// <summary>Everything that comes from beating Mainstream Mantis: his emblem, Greatest Hits, the Gold Record, Royalties, Stand Still, and Funky's own style in gold.</summary>
static partial class Icons
{
    static readonly Rgba Disc0 = K("8A5212"), Disc1 = K("D9981F"), Disc2 = K("FFD45E"), Disc3 = K("FFF6CC");

    /// <summary>Front view: a wide wedge of a head, one gold bar over both glasses, antennae slicked back, white collar.</summary>
    static void Mantis(Pen p)
    {
        Rgba green = K("6CC24A"), light = K("B4F07A"), dark = K("2F7A3A"), glass = K("15151E");
        p.Line(.42, .26, .3, .1, .02, green); p.Line(.3, .1, .12, .07, .018, green); p.Line(.56, .26, .5, .06, .02, light); p.Line(.5, .06, .34, .02, .018, light);
        p.Shape(K("F4EBDA"), .5, .74, .66, .7, .92, .84, .8, .95, .2, .95, .08, .84, .34, .7); p.Shape(K("BFB4A0"), .66, .7, .92, .84, .8, .95, .6, .95); p.Shape(Gold, .44, .76, .56, .76, .59, .93, .5, 1, .41, .93);
        p.Shape(green, .06, .3, .2, .22, .5, .25, .8, .22, .94, .3, .9, .46, .62, .76, .5, .82, .38, .76, .1, .46); p.Shape(dark, .94, .3, .9, .46, .62, .76, .5, .82, .53, .72, .72, .52); p.Shape(light, .06, .3, .2, .22, .5, .25, .8, .22, .86, .25, .5, .29, .2, .27);
        p.Shape(glass, .1, .36, .46, .36, .42, .53, .28, .58, .14, .5); p.Shape(glass, .54, .36, .9, .36, .86, .5, .72, .58, .58, .53);
        p.Shape(Gold, .06, .3, .94, .3, .92, .38, .5, .4, .08, .38); p.Line(.12, .325, .86, .325, .013, Disc3);
        p.Line(.2, .5, .29, .42, .02, Cream); p.Line(.64, .5, .73, .42, .02, Cream); p.Line(.45, .7, .52, .72, .012, Ink); p.Line(.52, .72, .6, .67, .012, Ink);
    }
    /// <summary>Funky himself with the light behind him: the gold versions of his five moves.</summary>
    static void TrueFunky(Pen p)
    {
        for (int i = 0; i < 12; i++) { double a = (i * 30 - 90) * Math.PI / 180, b = .13; double X(double g, double r) => .5 + Math.Cos(g) * r; double Y(double g, double r) => .5 + Math.Sin(g) * r; p.Shape(i % 2 == 0 ? Gold : Magenta, .5, .5, X(a - b, .45), Y(a - b, .45), X(a + b, .45), Y(a + b, .45)); }
        Funky(p);
    }
    /// <summary>At 15 px only the wedge, the glasses, the gold bar and the two antennae are left.</summary>
    static void MantisSmall(Pen p)
    {
        Rgba green = K("6CC24A"), dark = K("2F7A3A"); p.Line(.42, .28, .24, .1, .03, K("B4F07A")); p.Line(.62, .28, .5, .06, .03, K("B4F07A"));
        p.Shape(green, .04, .3, .96, .3, .9, .56, .58, .94, .42, .94, .1, .56); p.Shape(dark, .96, .3, .9, .56, .58, .94, .54, .94, .74, .5); p.Shape(Ink, .1, .44, .44, .44, .4, .64, .2, .64); p.Shape(Ink, .56, .44, .9, .44, .8, .64, .6, .64); p.Shape(Gold, .04, .3, .96, .3, .96, .43, .04, .43); p.Dot(.22, .5, .04, .04, Cream); p.Dot(.67, .5, .04, .04, Cream);
    }
    /// <summary>At 15 px: one note over three coins.</summary>
    static void RoyaltiesSmall(Pen p)
    {
        for (int i = 0; i < 2; i++) { double y = .9 - i * .2; p.Shape(Disc1, .14, y - .1, .86, y - .1, .86, y + .07, .14, y + .07); p.Shape(Disc3, .2, y - .1, .6, y - .1, .6, y - .03, .2, y - .03); }
        p.Shape(Magenta, .54, .06, .66, .06, .84, .22, .84, .32, .66, .26, .66, .54, .54, .54); p.Dot(.48, .5, .17, .12, Magenta); p.Dot(.43, .46, .05, .04, K("FFB0D0"));
    }
    static void GoldDisc(Pen p, double x, double y, double r, Action label = null)
    {
        p.Disc(x, y, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); bool shine = Math.Abs(u + v) < .36 * d; return shine ? Disc3 : d > .9 ? Disc2 : (int)(d * 8.5) % 2 == 0 ? Disc1 : (u + v < 0 ? Disc2 : Disc0); });
        if (label != null) label(); else { p.Dot(x, y, r * .38, r * .38, Magenta); p.Dot(x - r * .1, y - r * .12, r * .14, r * .1, K("FF9CC6")); p.Dot(x, y, r * .1, r * .1, Ink); }
    }
    /// <summary>One gold record, one slice for each of the eight.</summary>
    static void GreatestHits(Pen p)
    {
        Rgba[] who = [K("FF7A1A"), K("9B6CFF"), K("C98A4B"), K("3FA9F5"), K("8CCB3F"), K("2EF58A"), K("B83A5E"), K("FF9AC8")];
        p.Disc(.5, .5, .43, (u, v) => { double d = Math.Sqrt(u * u + v * v), t = (Math.Atan2(v, u) / Math.PI * 4 + 8.5) % 8; return d > .86 ? Gold : d < .42 ? Disc3 : t - (int)t < .09 ? Ink : d > .7 ? Rgba.Lerp(who[(int)t], Cream, .3) : who[(int)t]; });
        var star = new double[20]; for (int i = 0; i < 10; i++) { double a = (-90 + i * 36) * Math.PI / 180, r = i % 2 == 0 ? .27 : .115; star[i * 2] = .5 + Math.Cos(a) * r; star[i * 2 + 1] = .5 + Math.Sin(a) * r; }
        for (int i = 0; i < 20; i += 2) p.Line(star[i], star[i + 1], star[(i + 2) % 20], star[(i + 3) % 20], .035, Ink); p.Shape(Magenta, star); p.Line(.5, .32, .43, .43, .02, K("FF9CC6"));
    }
    static void GoldRecord(Pen p)
    {
        foreach (var (y, x) in new[] { (.3, .2), (.5, .12), (.7, .2) }) p.Line(x - .12, y, x + .1, y, .024, Cream);
        GoldDisc(p, .56, .5, .38);
    }
    /// <summary>Coins stacked higher from left to right, and the note that earns them.</summary>
    static void Royalties(Pen p)
    {
        void Pile(double x, int n) { for (int i = 0; i < n; i++) { double y = .84 - i * .105; p.Bar(x - .1, y, x + .1, y, .058, .058, Disc0); p.Bar(x - .1, y - .02, x + .1, y - .02, .045, .045, i % 2 == 0 ? Disc1 : Gold); p.Line(x - .1, y - .035, x + .02, y - .035, .016, Disc3); } }
        Pile(.21, 1); Pile(.5, 2); Pile(.79, 4);
        p.Line(.4, .12, .4, .5, .035, Magenta); p.Line(.62, .08, .62, .44, .035, Magenta); p.Shape(Magenta, .37, .1, .65, .04, .65, .16, .37, .22); p.Dot(.33, .51, .095, .07, Magenta, -20); p.Dot(.55, .45, .095, .07, Magenta, -20); p.Line(.4, .115, .62, .068, .014, K("FFB0D0"));
        foreach (var (x, y, r) in new[] { (.16, .3, .1), (.86, .24, .08) }) p.Shape(Disc3, x, y - r, x + r * .25, y - r * .25, x + r, y, x + r * .25, y + r * .25, x, y + r, x - r * .25, y + r * .25, x - r, y, x - r * .25, y - r * .25);
    }

    /// <summary>Adds them to the atlas under the names and sizes the other families use.</summary>
    public static void AddMantis()
    {
        foreach (int s in new[] { 15, 32, 48, 96 }) { Sprites.Add("icon_main_" + s, Draw(K("F2C230"), Mantis, s)); Sprites.Add("icon_funky_true_" + s, Draw(K("FFD873"), s > 15 ? TrueFunky : Funky, s)); }
        Sprites.All.Remove("icon_main_15"); Sprites.Add("icon_main_15", Draw(K("F2C230"), MantisSmall, 15));
        foreach (var (n, k, d) in new (string, Rgba, Action<Pen>)[] { ("remix_mantis", K("F2C230"), GreatestHits), ("hand_gold_record", K("F2C230"), GoldRecord) }) { Sprites.Add(n, Draw(k, d, 32)); Sprites.Add(n + "_16", Draw(k, d, 16)); }
        foreach (int s in new[] { 15, 48, 96 }) Sprites.Add("relic_royalties_" + s, Draw(K("F0B429"), s > 15 ? Royalties : RoyaltiesSmall, s));
        // Stand Still: the pause sign, and a leaf where he was.
        var still = new PixelCanvas(16, 16); still.Rect(2, 2, 4, 12, Cream); still.Rect(8, 2, 4, 12, Cream); still.Rect(5, 2, 1, 12, K("C9B892")); still.Rect(11, 2, 1, 12, K("C9B892")); still.Outline(Ink);
        var leaf = new PixelCanvas(16, 16); leaf.Poly([new(5, 14), new(6, 9), new(10, 6), new(15, 5), new(14, 10), new(11, 13.6)], (x, y) => x + y < 19 ? K("B4F07A") : K("6CC24A")); leaf.Line(new(6, 13), new(13, 7), K("2F7A3A")); leaf.Outline(Ink); still.Blit(leaf, 0, 0); Sprites.Add("tech_still", still);
    }
    /// <summary>All of them on one picture, enlarged, small ones again at their real size.</summary>
    public static void LookMantis(string file)
    {
        AddMantis(); var all = Sprites.All.Where(s => s.Key != "white").ToList(); var o = new PixelCanvas(480, 250); o.Fill(Midnight); int x = 4, y = 4, row = 0;
        foreach (var (_, s) in all.OrderByDescending(s => s.Value.Px.Height)) { if (x + s.Px.Width > 476) { x = 4; y += row + 4; row = 0; } o.Blit(s.Px, x, y); x += s.Px.Width + 4; row = Math.Max(row, s.Px.Height); }
        o.Upscale(4).SavePng(file);
    }
}

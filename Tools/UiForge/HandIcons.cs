using ForgeCore;
using static ForgeCore.CorePalette;

namespace UiForge;

/// <summary>What Funky throws with the other hand, on the same record as the Remix icons. The names follow OffHands.All[].Icon.</summary>
static partial class Icons
{
    public static readonly Dictionary<string, (Rgba color, Action<Pen> draw)> HandArt = new()
    {
        ["hand_kunai"] = (Magenta, Kunai), ["hand_cowbell"] = (K("FF7A1A"), Cowbell), ["hand_laser_disc"] = (K("9B6CFF"), LaserDisc), ["hand_guitar_pick"] = (K("C98A4B"), GuitarPick),
        ["hand_mirror_ball"] = (K("3FA9F5"), MirrorBall), ["hand_dubplate"] = (K("8CCB3F"), Dubplate), ["hand_cherry_bomb"] = (K("2EF58A"), CherryBomb), ["hand_raven_quill"] = (K("B83A5E"), RavenQuill),
        ["hand_glow_sticks"] = (K("FF9AC8"), GlowSticks),
    };

    public static PixelCanvas DrawHand(string name, int size) => Draw(HandArt[name].color, HandArt[name].draw, size);

    /// <summary>Three sticks of light in one hand's spread.</summary>
    static void GlowSticks(Pen p)
    {
        foreach (var (x, y, glow, core) in new[] { (.2, .2, K("35E6FF"), K("D8FBFF")), (.84, .24, K("FFD24A"), K("FFF7D0")), (.53, .07, K("FF3DA5"), K("FFD6EA")) })
        {
            p.Bar(.5, .8, x, y, .085, .085, Ink); p.Bar(.5, .8, x, y, .06, .06, glow); double dx = x - .5, dy = y - .8; p.Line(.5 + dx * .35, .8 + dy * .35, .5 + dx * .94, .8 + dy * .94, .026, core);
        }
        p.Bar(.4, .76, .6, .76, .06, .06, K("7A1F58")); p.Bar(.5, .8, .5, .93, .075, .06, K("4A2348")); p.Line(.41, .755, .59, .755, .02, Gold);
    }

    /// <summary>A leaf-shaped blade, a wrapped grip and a ring.</summary>
    static void Kunai(Pen p)
    {
        p.Dot(.19, .81, .125, .125, Gold); p.Dot(.19, .81, .05, .05, K("2A1420"));
        p.Bar(.27, .73, .46, .54, .06, .06, Magenta); foreach (double t in new[] { .33, .42 }) p.Line(t - .05, .93 - t, t + .03, 1.03 - t, .014, Cream);
        p.Shape(K("8E9AAE"), .94, .06, .74, .5, .56, .57, .43, .44, .5, .26); p.Shape(Cream, .94, .06, .5, .26, .43, .44, .5, .5);
    }

    /// <summary>The bell of a very insistent percussionist, still ringing.</summary>
    static void Cowbell(Pen p)
    {
        Rgba body = K("E09A28"), light = K("FFD977"), dark = K("8A4F16");
        p.Line(.4, .2, .4, .08, .035, Steel); p.Line(.4, .08, .6, .08, .035, Steel); p.Line(.6, .08, .6, .2, .035, Steel);
        p.Shape(body, .34, .2, .66, .2, .82, .74, .18, .74); p.Shape(light, .34, .2, .46, .2, .4, .74, .18, .74); p.Shape(dark, .6, .2, .66, .2, .82, .74, .7, .74);
        p.Dot(.5, .75, .32, .09, light); p.Dot(.5, .76, .26, .06, K("3A1E10")); p.Dot(.5, .83, .075, .075, Steel);
        foreach (var (x, y, x2, y2) in new[] { (.13, .3, .05, .22), (.1, .48, .0, .46), (.87, .3, .95, .22), (.9, .48, 1, .46) }) p.Line(x, y, x2, y2, .022, Cream);
    }

    /// <summary>A silver disc with a rainbow across it.</summary>
    static void LaserDisc(Pen p)
    {
        Rgba silver = K("C9D2E6"), cyan = K("35E6FF"), pink = K("FF3DA5"), violet = K("9B6CFF");
        p.Disc(.5, .5, .43, (u, v) =>
        {
            double r = Math.Sqrt(u * u + v * v), turn = Math.Atan2(v, u) / Math.PI; if (turn < 0) turn += 1; // the same light on both sides
            if (r < .13) return K("1D1A26"); if (r < .34) return r < .26 ? Cream : K("8E9AAE");
            return turn < .1 ? cyan : turn < .2 ? White(violet) : turn < .3 ? pink : turn < .38 ? Gold : turn > .68 && turn < .8 ? Cream : r > .9 ? K("8E9AAE") : silver;
        });
    }
    static Rgba White(Rgba k) => Rgba.Lerp(k, Cream, .35);

    /// <summary>A worn grey pick, still humming.</summary>
    static void GuitarPick(Pen p)
    {
        Rgba grey = K("9A9AA6"), light = K("DCDCE4"), dark = K("5C5C6A");
        p.Curve(dark, .14, .2, .5, .1, .86, .2, .84, .44, .68, .72, .5, .93, .32, .72, .16, .44); p.Curve(grey, .16, .2, .5, .11, .78, .2, .76, .42, .62, .68, .48, .86, .32, .68, .18, .42); p.Curve(light, .2, .23, .42, .17, .46, .2, .3, .28, .27, .46, .2, .38);
        p.Shape(K("E8371E"), .56, .22, .4, .5, .5, .5, .42, .74, .64, .42, .53, .42, .64, .24); p.Shape(Gold, .56, .27, .46, .46, .54, .46, .47, .64, .58, .45, .5, .45);
    }

    /// <summary>The ball over every dance floor.</summary>
    static void MirrorBall(Pen p)
    {
        Rgba[] tiles = [K("DCEBFF"), K("7FB8FF"), K("3D6FB8"), K("4FE8E0"), K("F0227A")];
        p.Line(.5, .0, .5, .16, .025, Steel); p.Dot(.5, .16, .08, .05, Gold);
        p.Disc(.5, .55, .37, (u, v) =>
        {
            // Tiles get narrower towards the edge, which makes it round.
            double row = Math.Asin(Math.Clamp(v, -1, 1)) / Math.PI * 7 + 10.5, wide = Math.Sqrt(Math.Max(.0001, 1 - v * v)), col = Math.Asin(Math.Clamp(u / wide, -1, 1)) / Math.PI * 7 + 10.5; int i = (int)row, j = (int)col;
            if (row - i < .17 || col - j < .17) return K("22304A");
            int pick = (i * 7 + j * 5) % 11; double light = -u * .6 - v * .8; return pick == 0 ? tiles[4] : pick == 3 ? tiles[3] : light > .35 ? tiles[0] : light > -.25 ? tiles[1] : tiles[2];
        });
        foreach (var (x, y, r) in new[] { (.2, .24, .12), (.85, .72, .1) }) { p.Line(x - r, y, x + r, y, .018, Cream); p.Line(x, y - r, x, y + r, .018, Cream); }
    }

    /// <summary>A record cut for one night, on its way back.</summary>
    static void Dubplate(Pen p)
    {
        Rgba wax = K("16141C"), groove = K("4A4658");
        p.Disc(.44, .55, .37, (u, v) => { double r = Math.Sqrt(u * u + v * v); return r < .11 ? Ink : r < .38 ? v < 0 ? Gold : K("E8842A") : Math.Abs(u + v) < .3 * r ? r > .9 ? Cream : K("8A8698") : r > .9 ? groove : (int)(r * 9) % 2 == 0 ? wax : groove; });
        p.Curve(K("B6E34A"), .5, .02, .82, .1, .97, .38, .95, .62, .84, .62, .84, .4, .72, .2, .5, .13); p.Shape(K("B6E34A"), .74, .58, 1.02, .58, .88, .82);
    }

    /// <summary>Round, red and already lit.</summary>
    static void CherryBomb(Pen p)
    {
        Rgba red = K("E0243A"), dark = K("8E1230"), light = K("FF8A8A");
        p.Dot(.44, .61, .34, .33, dark); p.Dot(.41, .57, .29, .28, red); p.Dot(.3, .46, .085, .07, light); p.Dot(.28, .44, .04, .035, Cream);
        p.Bar(.52, .32, .57, .24, .085, .075, K("6E3F1E")); p.Line(.58, .24, .66, .13, .03, K("7CC24A")); p.Line(.66, .13, .76, .16, .03, K("7CC24A"));
        p.Shape(Gold, .82, -.02, .87, .12, 1.02, .16, .9, .24, .92, .4, .8, .3, .66, .36, .73, .21, .63, .08, .78, .11); p.Dot(.82, .2, .07, .07, K("FFFFFF"));
    }

    /// <summary>A long black feather, cut to a golden nib that still drips.</summary>
    static void RavenQuill(Pen p)
    {
        Rgba edge = K("D8D4E6"), dark = K("2B2240"), vane = K("5A4580"), light = K("A78BFF");
        p.Curve(edge, .3, .8, .24, .52, .42, .22, .7, .05, .98, .0, .99, .28, .84, .54, .58, .72, .38, .78); p.Curve(dark, .32, .74, .29, .52, .46, .26, .72, .09, .94, .04, .62, .42); p.Curve(light, .36, .74, .64, .42, .94, .05, .94, .27, .8, .5, .56, .68);
        p.Curve(vane, .36, .64, .36, .5, .5, .3, .68, .17, .56, .4); foreach (var (x, y, x2, y2) in new[] { (.44, .3, .56, .42), (.31, .5, .45, .58), (.92, .34, .75, .32), (.76, .57, .62, .5) }) p.Line(x, y, x2, y2, .018, dark);
        p.Line(.24, .84, .92, .07, .026, Cream); p.Shape(Gold, .3, .7, .36, .77, .2, .93, .11, .97, .14, .87); p.Line(.13, .95, .26, .8, .014, K("7A4A12")); p.Dot(.1, .9, .035, .05, dark);
    }
}

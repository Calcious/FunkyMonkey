using ForgeCore;
namespace CharacterForge;

/// <summary>One outfit: colors, hand-placed pieces and the few cuts that differ. Fur, skin and gold belong to Funky and are the same in all of them.</summary>
public sealed class FunkyLook
{
    public static readonly Rgba Ink = CorePalette.Ink;
    public static readonly Ramp Fur = Ramp.Of("1A0A10", "3A111B", "5E1F2C", "8E3644", "B8605E");
    public static readonly Ramp Skin = Ramp.Of("2A0E16", "7A3238", "B0706A", "DDA491", "F6D6C0");
    public static readonly Ramp SkinFar = Ramp.Of("1E0A10", "4A1420", "7A3238", "B0706A", "DDA491");
    public Ramp Haori = Ramp.Of("0C2226", "174244", "1F5A57", "2C8A80", "35B5A2");
    public Ramp HaoriFar = Ramp.Of("0B1A1E", "123233", "174244", "1F5A57", "2C8A80");
    public Ramp Hakama = Ramp.Of("5A2A2E", "C79C86", "E6CFB2", "F3E3C3", "FFF8E6");
    public Ramp HakamaFar = Ramp.Of("4A1420", "84544C", "B08C7C", "CFB49E", "E6D2B8");
    public static readonly Ramp Gold = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0");
    public Ramp Obi = Ramp.Of("4A1A20", "A53E26", "E2622B", "F68A3C", "FFB25A");
    public Ramp Saya = Ramp.Of("0B1418", "4A1420", "8E2C3C", "C04A54", "F08A78");
    public Ramp Straw = Ramp.Of("3A2018", "9A6430", "CF9A4C", "EBC67C", "FFEDB8");
    public Ramp Bead = Ramp.Of("2A100A", "7A3A16", "B4642A", "DE9444", "FFD08A"), Master = Ramp.Of("3A140A", "B0561F", "F08A30", "FFC060", "FFF0C0");
    public Rgba Accent = CorePalette.Magenta, AccentDark = Rgba.Hex("8E1E3A"), AccentHi = Rgba.Hex("FF7DB0"), Rim = CorePalette.Magenta;
    /// <summary>The stripe outside the gold one on every hem.</summary>
    public Rgba Trim = Rgba.Hex("E2622B"), TrimFar = Rgba.Hex("A53E26");
    public Rgba Lens = Rgba.Hex("10141C"), LensSheen = Rgba.Hex("1C2E38"), LensGlint = Rgba.Hex("5C9A9E"), LensLow = Rgba.Hex("2A5C62"), LensLowest = Rgba.Hex("3F8288"), LensEdge = Rgba.Hex("8FC8C4"), Buckle = Rgba.Hex("2C8A80"), BuckleFar = Rgba.Hex("174244");
    /// <summary>Seventies cut: wide pointed lapels over a shirt, flared trousers, a chain for the beads, a broad hat band, larger glasses.</summary>
    public bool Disco; public Ramp Shirt = Ramp.Of("05090C", "0E141A", "1B232C", "34404C", "5A6A78");

    public static readonly FunkyLook Classic = new FunkyLook().Cut();
    public static readonly FunkyLook Saturday = new FunkyLook
    {
        Disco = true, Haori = Ramp.Of("5A3A30", "BE9F84", "EBDCBE", "FFF3D8", "FFFFFF"), HaoriFar = Ramp.Of("3E2622", "8A6C5C", "B89F88", "D8C4A4", "EBDCBE"),
        Hakama = Ramp.Of("5A3A30", "B4947A", "DDCAA8", "F6E8CA", "FFFBEE"), HakamaFar = Ramp.Of("3E2622", "7C6052", "A58D78", "C6B092", "DDCAA8"),
        Obi = Ramp.Of("3A0A12", "7E1220", "BE1E38", "E24A5A", "FF9088"), Straw = Ramp.Of("4A342A", "BFA27E", "EADBBC", "FFF5DE", "FFFFFF"),
        Bead = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0"), Master = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0"),
        Accent = Rgba.Hex("BE1E38"), AccentDark = Rgba.Hex("7E1220"), AccentHi = Rgba.Hex("E24A5A"), Rim = Rgba.Hex("FFB25A"), Trim = Rgba.Hex("B0621F"), TrimFar = Rgba.Hex("7A4218"),
        Lens = Rgba.Hex("BC5A0A"), LensSheen = Rgba.Hex("803406"), LensGlint = Rgba.Hex("FFE09A"), LensLow = Rgba.Hex("DC7A18"), LensLowest = Rgba.Hex("F6A03A"), LensEdge = Rgba.Hex("FFD27A"), Buckle = Rgba.Hex("BE1E38"), BuckleFar = Rgba.Hex("7E1220"),
    }.Cut();

    public Stamp Sly, Smirk, Fierce, Hurt, HeadBack, Foot, FootFar, Horns;
    Dictionary<char, Rgba> K;
    /// <summary>Places the pieces once the colors are known.</summary>
    FunkyLook Cut()
    {
    K = new()
    {
        ['k'] = Ink, ['D'] = Fur.Dark, ['f'] = Fur.Mid, ['F'] = Fur.Light, ['H'] = Fur.Hi,
        ['z'] = Skin.Dark, ['s'] = Skin.Mid, ['S'] = Skin.Light, ['W'] = Skin.Hi,
        ['g'] = Gold.Mid, ['G'] = Gold.Light, ['o'] = Gold.Dark,
        ['L'] = Lens, ['c'] = LensGlint, ['l'] = LensSheen, ['w'] = Rgba.Hex("FFF8E6"),
        ['r'] = Obi.Mid, ['R'] = Obi.Dark, ['t'] = Buckle, ['T'] = BuckleFar,
    };
        Sly = Face(
        "FffffDDkkDDDSkk...",
        "SSffkLLLLLgLLLLL..",
        "SzgggccLLLgccLL...",
        "SzsffcLLLLScLLL...",
        ".zsffLLLLlSLLLl...",
        ".gffDzLllzSzLlz...",
        ".fffDzSSSSSSSSs...",
        ".FfffDsSSSSSSSSs..",
        "FffffDsSSSSzSzSkk.",
        ".FfffDzSSSSSSSkS..",
        "FffffDDzskkkkkSs..");
    // The same smirk, pushed: near brow hiked, grin line longer.
        Smirk = Face(
        "FffffkkkDDDDkkk...",
        "SSffkLLLLLgLLLLL..",
        "SzgggccLLLgccLL...",
        "SzsffcLLLLScLLL...",
        ".zsffLLLLlSLLLl...",
        ".gffDzLllzSzLlz...",
        ".fffDzSSSSSSSSs...",
        ".FfffDsSSSSSSSSkk.",
        "FffffDsSSSSzSzkWS.",
        ".FfffDzSSSSSkkSs..",
        "FffffDDzskkkSSs...");
        Fierce = Face(
        "FffffkkkDDDDkkk...",
        "SSffkLLkkgkkLLL...",
        "SzgggccLLLgccLL...",
        "SzsffcLLLLScLLL...",
        ".zsffLLLLlSLLLl...",
        ".gffDzLllzSzLlz...",
        ".fffDzSSzSSzSSs...",
        ".FfffDsSSSSSSSSs..",
        "FffffDsSSSSzSzSSs.",
        ".FfffDzSkkkkkkSk..",
        "FffffDDzkwwwwwks..");
    // Knocked crooked, but they stay on.
        Hurt = Face(
        "FffffDDDDDDkkkD...",
        "SSfffDkkkDDLLLL...",
        "SzsffLLLLLgccLL...",
        "SzgggccLLLgccLL...",
        ".zsffcLLLLSLLLl...",
        ".gffDLLLllSzLlz...",
        ".fffDzLllzSSSSs...",
        ".FfffDzSSSSSSSSs..",
        "FffffDsSSSSzSzSSs.",
        ".FfffDzSSSkkkSSS..",
        "FffffDDzskzzzkSs..");
        HeadBack = new(new(8, 15), K,
        ".....FFff.......",
        "...FFffffff.....",
        "..FfffffffffD...",
        "..FfffffffffD...",
        ".FffffffffffDD..",
        ".FfffffffffffD..",
        "SFffffFffffffDs.",
        "SzfffFffffDffDz.",
        ".sFffffffDfffDs.",
        ".gfffFffffffDD..",
        ".FffFfffffDffD..",
        "FfffffffDffffDD.",
        ".FfFffffffDfDD..",
        "FfffffFfDfffDDD.",
        ".Ffff.fffDffDD..",
        "..F.ffDfD.DD....",
        "....f..D...D....");

        Pt Ankle = new(3.5, 1.5);
        Foot = new(Ankle, K,
        ".ffr........",
        "zsrSrS......",
        "zssrsSSsSs..",
        "kzssszsszSSk",
        "grrggttggrgg");
        FootFar = new(Ankle, K,
        ".DDR........",
        "DzRzRz......",
        "DzzRzzsszzz.",
        "kDzzzDzzDzzk",
        "oRRooTTooRoo");

    // Index and little finger up, thumb across the folded two.
        Horns = new(new(4, 8), K,
        ".W....W.",
        ".SS..SS.",
        ".Ss..Ss.",
        ".Ss..Ss.",
        ".Ss..Ss.",
        ".SSzSSs.",
        "WSszSzss",
        "SSWWWSss",
        ".ssSSssz",
        "..szzzz.");

        return this;
    }

    // Dark sunglasses cover both eyes in every face: black frames, a gold bridge and temple arm, a pale diagonal glint. Brows and mouth do the acting.
    static string[] Top => new[] { "..F.FfFfFf.F......", ".fFFffffffffff....", ".FfffffffffffDf...", ".FffffDDDDDDDDD..." };
    static string[] Chin => new[] { "FfffffDDzzsszz....", ".FffDfDDDDzzz.....", "..Ff.DfDDD........", "...F..D..........." };
    /// <summary>Disco glasses reach one row further down the cheek.</summary>
    Stamp Face(params string[] mid) => new(new Pt(7.5, 15), K, Top.Concat(mid.Select(m => !Disco ? m : m.Replace(".gffDzLllzSzLlz", ".gffDLLLLlSLLLl").Replace(".fffDzSSSSSSSSs", ".fffDzlllzSzllz").Replace(".fffDzSSzSSzSSs", ".fffDzlllzSzllz").Replace(".fffDzLllzSSSSs", ".fffDLLLLlSzlls"))).Concat(Chin).ToArray());

    /// <summary>The woven hat. Origin is the crown of the head; positive degrees dip the front brim.</summary>
    public void Hat(Fig g, Pt at, double deg, double k = 1)
    {
        Pt H(double x, double y) => at + new Pt(x * k, y * k).Rotate(deg);
        g.Add(Mat.Hair, Ink, t =>
        {
            t.Shape(new[] { H(-18.5, 2.2), H(-12, -2.2), H(-6, -6.2), H(-1.6, -10.6), H(1.2, -10.6), H(6, -6.2), H(12, -2.2), H(18.5, 2.2), H(13, 4.4), H(5, 5.4), H(-5, 5.4), H(-13, 4.4) }).Form(Straw, 2, 2, 1);
            foreach (double x in new[] { -11.5, -4.5, 3, 10.5 }) t.Stroke(Straw.Dark, H(x * .22, -8), H(x, 3.6));
            t.Stroke(Straw.Dark, H(-14, 1), H(-6, 2.4), H(5, 2.4), H(14, 1));
            if (Disco)
            {
                t.Paint(new[] { H(-6.6, -6), H(-2, -5), H(2, -5), H(6.6, -6), H(11, -2.8), H(4, -1.4), H(-4, -1.4), H(-11, -2.8) }, Accent); t.Stroke(AccentDark, H(-10.5, -2.6), H(-4, -1.6), H(4, -1.6), H(10.5, -2.6));
                t.Stroke(Gold.Mid, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6)); return;
            }
            t.Stroke(Accent, H(-7, -3.8), H(-3, -2.8), H(3, -2.8), H(7.5, -3.8)); t.Stroke(AccentDark, H(-8, -2.8), H(-3, -1.8), H(3, -1.8), H(8.5, -2.8));
            t.Stroke(Accent, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
        });
    }
}

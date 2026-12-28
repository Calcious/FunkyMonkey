using ForgeCore;
namespace CharacterForge;

/// <summary>Funky's colors and hand-placed pieces.</summary>
public static class FunkyLook
{
    public static readonly Rgba Ink = CorePalette.Ink, Lens = Rgba.Hex("10141C"), LensSheen = Rgba.Hex("1C2E38");
    public static readonly Ramp Fur = Ramp.Of("1A0A10", "3A111B", "5E1F2C", "8E3644", "B8605E");
    public static readonly Ramp Skin = Ramp.Of("2A0E16", "7A3238", "B0706A", "DDA491", "F6D6C0");
    public static readonly Ramp SkinFar = Ramp.Of("1E0A10", "4A1420", "7A3238", "B0706A", "DDA491");
    public static readonly Ramp Haori = Ramp.Of("0C2226", "174244", "1F5A57", "2C8A80", "35B5A2");
    public static readonly Ramp HaoriFar = Ramp.Of("0B1A1E", "123233", "174244", "1F5A57", "2C8A80");
    public static readonly Ramp Hakama = Ramp.Of("5A2A2E", "C79C86", "E6CFB2", "F3E3C3", "FFF8E6");
    public static readonly Ramp HakamaFar = Ramp.Of("4A1420", "84544C", "B08C7C", "CFB49E", "E6D2B8");
    public static readonly Ramp Gold = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0");
    public static readonly Ramp Obi = Ramp.Of("4A1A20", "A53E26", "E2622B", "F68A3C", "FFB25A");
    public static readonly Ramp Saya = Ramp.Of("0B1418", "4A1420", "8E2C3C", "C04A54", "F08A78");
    public static readonly Ramp Straw = Ramp.Of("3A2018", "9A6430", "CF9A4C", "EBC67C", "FFEDB8");
    public static readonly Ramp Bead = Ramp.Of("2A100A", "7A3A16", "B4642A", "DE9444", "FFD08A");

    static readonly Dictionary<char, Rgba> K = new()
    {
        ['k'] = Ink, ['D'] = Fur.Dark, ['f'] = Fur.Mid, ['F'] = Fur.Light, ['H'] = Fur.Hi,
        ['z'] = Skin.Dark, ['s'] = Skin.Mid, ['S'] = Skin.Light, ['W'] = Skin.Hi,
        ['g'] = Gold.Mid, ['G'] = Gold.Light, ['o'] = Gold.Dark,
        ['L'] = Lens, ['c'] = Rgba.Hex("5C9A9E"), ['l'] = LensSheen, ['w'] = Rgba.Hex("FFF8E6"),
        ['r'] = Obi.Mid, ['R'] = Obi.Dark, ['t'] = Haori.Light, ['T'] = Haori.Dark,
    };
    static readonly Pt Neck = new(7.5, 15);

    // Dark sunglasses cover both eyes in every face: black frames, a gold bridge and temple arm, a pale diagonal glint. Brows and mouth do the acting.
    static readonly string[] Top = { "..F.FfFfFf.F......", ".fFFffffffffff....", ".FfffffffffffDf...", ".FffffDDDDDDDDD..." };
    static readonly string[] Chin = { "FfffffDDzzsszz....", ".FffDfDDDDzzz.....", "..Ff.DfDDD........", "...F..D..........." };
    static Stamp Face(params string[] mid) => new(Neck, K, Top.Concat(mid).Concat(Chin).ToArray());
    public static readonly Stamp Head = Face(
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
    public static readonly Stamp HeadSmirk = Face(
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
    public static readonly Stamp HeadFierce = Face(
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
    public static readonly Stamp HeadHurt = Face(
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
    public static readonly Stamp HeadBack = new(new(8, 15), K,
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

    static readonly Pt Ankle = new(3.5, 1.5);
    public static readonly Stamp Foot = new(Ankle, K,
        ".ffr........",
        "zsrSrS......",
        "zssrsSSsSs..",
        "kzssszsszSSk",
        "grrggttggrgg");
    public static readonly Stamp FootFar = new(Ankle, K,
        ".DDR........",
        "DzRzRz......",
        "DzzRzzsszzz.",
        "kDzzzDzzDzzk",
        "oRRooTTooRoo");

    /// <summary>The woven hat. Origin is the crown of the head; positive degrees dip the front brim.</summary>
    public static void Hat(Fig g, Pt at, double deg, double k = 1)
    {
        Pt H(double x, double y) => at + new Pt(x * k, y * k).Rotate(deg);
        g.Add(Mat.Hair, Ink, t =>
        {
            t.Shape(new[] { H(-18.5, 2.2), H(-12, -2.2), H(-6, -6.2), H(-1.6, -10.6), H(1.2, -10.6), H(6, -6.2), H(12, -2.2), H(18.5, 2.2), H(13, 4.4), H(5, 5.4), H(-5, 5.4), H(-13, 4.4) }).Form(Straw, 2, 2, 1);
            foreach (double x in new[] { -11.5, -4.5, 3, 10.5 }) t.Stroke(Straw.Dark, H(x * .22, -8), H(x, 3.6));
            t.Stroke(Straw.Dark, H(-14, 1), H(-6, 2.4), H(5, 2.4), H(14, 1));
            t.Stroke(CorePalette.Magenta, H(-7, -3.8), H(-3, -2.8), H(3, -2.8), H(7.5, -3.8)); t.Stroke(Rgba.Hex("8E1E3A"), H(-8, -2.8), H(-3, -1.8), H(3, -1.8), H(8.5, -2.8));
            t.Stroke(CorePalette.Magenta, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
        });
    }
}

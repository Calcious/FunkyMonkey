using ForgeCore;
namespace CharacterForge;

/// <summary>Funky's colors and hand-placed pieces.</summary>
public static class FunkyLook
{
    public static readonly Rgba Ink = CorePalette.Ink;
    public static readonly Ramp Fur = Ramp.Of("0F1019", "2A2036", "3F3A50", "615C74", "8B86A0");
    public static readonly Ramp Skin = Ramp.Of("2A2036", "7A4A70", "A9718F", "D49FB0", "F3CFCB");
    public static readonly Ramp SkinFar = Ramp.Of("1A1426", "4A2348", "7A4A70", "A9718F", "D49FB0");
    public static readonly Ramp Haori = Ramp.Of("0C2226", "174244", "1F5A57", "2C8A80", "35B5A2");
    public static readonly Ramp HaoriFar = Ramp.Of("0B1A1E", "123233", "174244", "1F5A57", "2C8A80");
    public static readonly Ramp Hakama = Ramp.Of("5A3B50", "C39C98", "E6CFB2", "F3E3C3", "FFF8E6");
    public static readonly Ramp HakamaFar = Ramp.Of("4A2348", "7F5C78", "AE8A8C", "CDB2A6", "E6D2B8");
    public static readonly Ramp Gold = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0");
    public static readonly Ramp Obi = Ramp.Of("4A1A20", "A53E26", "E2622B", "F68A3C", "FFB25A");
    public static readonly Ramp Saya = Ramp.Of("0B1418", "2A1830", "4A2348", "7A2F66", "F0227A");
    public static readonly Ramp Straw = Ramp.Of("3A2018", "9A6430", "CF9A4C", "EBC67C", "FFEDB8");
    public static readonly Ramp Bead = Ramp.Of("2A100A", "7A3A16", "B4642A", "DE9444", "FFD08A");

    static readonly Dictionary<char, Rgba> K = new()
    {
        ['k'] = Ink, ['D'] = Fur.Dark, ['f'] = Fur.Mid, ['F'] = Fur.Light, ['H'] = Fur.Hi,
        ['z'] = Skin.Dark, ['s'] = Skin.Mid, ['S'] = Skin.Light, ['W'] = Skin.Hi,
        ['g'] = Gold.Mid, ['G'] = Gold.Light, ['o'] = Gold.Dark,
        ['n'] = Rgba.Hex("9A1258"), ['m'] = CorePalette.Magenta, ['M'] = Rgba.Hex("FF7DB0"), ['w'] = Rgba.Hex("FFF8E6"),
        ['r'] = Obi.Mid, ['R'] = Obi.Dark, ['t'] = Haori.Light, ['T'] = Haori.Dark,
    };
    static readonly Pt Neck = new(7.5, 15);

    // Eyes sit above the lowered shades: heavy lids, pupils slid toward the opponent, one corner of the mouth up.
    static readonly string[] Top = { "..F.FfFfFf.F......", ".fFFffffffffff....", ".FfffffffffffDf...", ".FffffDDDDDDDDD..." };
    static readonly string[] Chin = { "FfffffDDzzsszz....", ".FffDfDDDDzzz.....", "..Ff.DfDDD........", "...F..D..........." };
    static Stamp Face(params string[] mid) => new(Neck, K, Top.Concat(mid).Concat(Chin).ToArray());
    public static readonly Stamp Head = Face(
        "FffffDDkkDDDSkk...",
        "SSfffDzzzzSkzzz...",
        "SzsffDkkkkSSkkk...",
        "SzsffDswwkSSwkS...",
        ".zskkgggggggggg...",
        ".gffDgMmmgSgMmg...",
        ".fffDgmmngSgmng...",
        ".FfffDgggSSSggSs..",
        "FffffDsSSSSzSzSkk.",
        ".FfffDzSSSSSSSkS..",
        "FffffDDzskkkkkSs..");
    // The same smirk, pushed: one eye winks shut.
    public static readonly Stamp HeadSmirk = Face(
        "FffffDDDkkDDDDD...",
        "SSfffDzkzzkSkkk...",
        "SzsffDzzzzSkzzz...",
        "SzsffDSkkkSSwkS...",
        ".zskkgggggggggg...",
        ".gffDgMmmgSgMmg...",
        ".fffDgmmngSgmng...",
        ".FfffDgggSSSggSkk.",
        "FffffDsSSSSzSzkWS.",
        ".FfffDzSSSSSkkSs..",
        "FffffDDzskkkSSs...");
    public static readonly Stamp HeadFierce = Face(
        "FffffDDDDDDDDDD...",
        "SSfffDkkzzSzzkk...",
        "SzsffDzkkkSkkkS...",
        "SzsffDSswkSSwkS...",
        ".zskkgggggggggg...",
        ".gffDgMmmgSgMmg...",
        ".fffDgmmngSgmng...",
        ".FfffDgggSSSggSs..",
        "FffffDsSSSSzSzSSs.",
        ".FfffDzSSSSSSSSk..",
        "FffffDDzkkkkkkks..");
    public static readonly Stamp HeadHurt = Face(
        "FffffDDDDDzkkkD...",
        "SSfffDkzzzSkzzS...",
        "SzsffDSkkSSSkkS...",
        "SzsffDkSSkSkSSk...",
        ".zskfDSSSSSSggg...",
        ".gffDgggggggMmg...",
        ".fffDgMmmgSgmng...",
        ".FfffDgmngSSggSs..",
        "FffffDsgggSzSzSSs.",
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
            t.Stroke(CorePalette.Magenta, H(-7, -3.8), H(-3, -2.8), H(3, -2.8), H(7.5, -3.8)); t.Stroke(Rgba.Hex("9A1258"), H(-8, -2.8), H(-3, -1.8), H(3, -1.8), H(8.5, -2.8));
            t.Stroke(CorePalette.Magenta, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
        });
    }
}

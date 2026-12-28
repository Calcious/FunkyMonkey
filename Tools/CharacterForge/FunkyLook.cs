using ForgeCore;
namespace CharacterForge;

/// <summary>Funky's colors and hand-placed pieces.</summary>
public static class FunkyLook
{
    public static readonly Rgba Ink = CorePalette.Ink;
    public static readonly Ramp Fur = Ramp.Of("0F1019", "2A2036", "3F3A50", "615C74", "8B86A0");
    public static readonly Ramp Skin = Ramp.Of("2A2036", "7A4A70", "A9718F", "D49FB0", "F3CFCB");
    public static readonly Ramp Haori = Ramp.Of("0C2226", "174244", "1F5A57", "2C8A80", "35B5A2");
    public static readonly Ramp HaoriFar = Ramp.Of("0B1A1E", "123233", "174244", "1F5A57", "2C8A80");
    public static readonly Ramp Hakama = Ramp.Of("5A3B50", "C39C98", "E6CFB2", "F3E3C3", "FFF8E6");
    public static readonly Ramp HakamaFar = Ramp.Of("4A2348", "7F5C78", "AE8A8C", "CDB2A6", "E6D2B8");
    public static readonly Ramp Hair = Ramp.Of("2A0F2E", "7A1553", "C41A68", "F0227A", "FF7DB0");
    public static readonly Ramp Gold = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0");
    public static readonly Ramp Obi = Ramp.Of("4A1A20", "A53E26", "E2622B", "F68A3C", "FFB25A");
    public static readonly Ramp Saya = Ramp.Of("0B1418", "2A1830", "4A2348", "7A2F66", "F0227A");

    static readonly Dictionary<char, Rgba> K = new()
    {
        ['k'] = Ink, ['D'] = Fur.Dark, ['f'] = Fur.Mid, ['F'] = Fur.Light, ['H'] = Fur.Hi,
        ['z'] = Skin.Dark, ['s'] = Skin.Mid, ['S'] = Skin.Light, ['W'] = Skin.Hi,
        ['g'] = Gold.Mid, ['G'] = Gold.Light, ['o'] = Gold.Dark,
        ['n'] = Rgba.Hex("9A1258"), ['m'] = CorePalette.Magenta, ['M'] = Rgba.Hex("FF7DB0"), ['w'] = Rgba.Hex("FFF8E6"),
        ['c'] = CorePalette.Cream, ['r'] = Obi.Mid, ['R'] = Obi.Dark, ['t'] = Haori.Light, ['T'] = Haori.Dark, ['p'] = CorePalette.Plum,
    };
    static readonly Pt Neck = new(8.5, 17);

    public static readonly Stamp Head = new(Neck, K,
        "......FFFFff..........",
        "....FFfffffff.........",
        "...Ffffffffffff.......",
        "..FfffffffffffDD......",
        "..FffffffDDDffDDD.....",
        "..FfffffggggfDggg.....",
        ".SSffffgMMmmgDgMmg....",
        "SssSkkkgMwmmggMwmg....",
        "SzzsffDgMmmngDgmmg....",
        "SzzsffDgmmnngDgmng....",
        ".szsfffDggggSSggg.....",
        "..ssffDssSSSSSSSSss...",
        "...fffDsSSSSSSzSzSss..",
        "...fffDsSSSSSSSSSSSs..",
        "....ffDzssSSSSSSSSsk..",
        "....DffzszzsssssksSs..",
        ".....DDDzsskkkkkssz...",
        "......DDDzzssssszz....",
        ".........DDzzzzz......");
    public static readonly Stamp HeadGrin = new(Neck, K,
        "......FFFFff..........",
        "....FFfffffff.........",
        "...Ffffffffffff.......",
        "..FfffffffffffDD......",
        "..FffffffDDDffDDD.....",
        "..FfffffggggfDggg.....",
        ".SSffffgMMmmgDgMmg....",
        "SssSkkkgMwmmggMwmg....",
        "SzzsffDgMmmngDgmmg....",
        "SzzsffDgmmnngDgmng....",
        ".szsfffDggggSSggg.....",
        "..ssffDssSSSSSSSSss...",
        "...fffDsSSSSSSzSzSss..",
        "...fffDskSSSSSSSSSks..",
        "....ffDzkcccccccckss..",
        "....DffzskccccccckS...",
        ".....DDDzskkkkkksz....",
        "......DDDzzsssszz.....",
        ".........DDzzzz.......");
    public static readonly Stamp HeadShout = new(Neck, K,
        "......FFFFff..........",
        "....FFfffffff.........",
        "...Ffffffffffff.......",
        "..FfffffffffffDD......",
        "..FfffffffDDffDDD.....",
        "..FfffffggggDDggg.....",
        ".SSffffgMMmmgDgMmg....",
        "SssSkkkgMwmmggMwmg....",
        "SzzsffDgMmmngDgmmg....",
        "SzzsffDgmmnngDgmng....",
        ".szsfffDggggSSggg.....",
        "..ssffDssSSSSSSSSss...",
        "...fffDsSSSSSSzSzSss..",
        "...fffDssccccccccss...",
        "....ffDzkcRrrrRckk....",
        "....DffzsknrrrrnkS....",
        ".....DDDzkccccck......",
        "......DDzzkkkkkz......",
        "........DDzzzzz.......");
    public static readonly Stamp HeadHurt = new(Neck, K,
        "......FFFFff..........",
        "....FFfffffff.........",
        "...Ffffffffffff.......",
        "..FfffffffffffDD......",
        "..Ffffffffffffggg.....",
        "..FffffDDggggfmmmg....",
        ".SSfffDgMMmmggMwng....",
        "SssSkkkgMwmmnfmmng....",
        "SzzsffDgMmmmngfgg.....",
        "SzzsffDgmmmnnSfkks....",
        ".szsfffDggggSSssss....",
        "..ssffDssSSSSSSSSss...",
        "...fffDsSSSSSSzSzSss..",
        "...fffDsSSkkkkkSSSs...",
        "....ffDzskccccckks....",
        "....DffzskckckckS.....",
        ".....DDDzskkkkksz.....",
        "......DDDzzsssszz.....",
        ".........DDzzzz.......");
    public static readonly Stamp HeadBack = new(new(9, 17), K,
        "......FFFFff......",
        "....FFffffffff....",
        "...FffffffffffD...",
        "..FffffffffffffD..",
        "..FffffffffffffD..",
        "..FffffffffffffD..",
        ".SFfffffffffffDDs.",
        "SsFkkkkkkkkkkkkDss",
        "SzFfffffffffffDDzs",
        "SzFfffffffffffDDzs",
        ".sFffffffffffDDDs.",
        "...FfffffffffDD...",
        "...FffffffffDDD...",
        "....FfffffffDD....",
        "....DfffffffDD....",
        ".....DffffDDD.....",
        ".....DDffDDDD.....",
        "......DDDDDD......");

    static readonly Pt Ankle = new(3.5, 1.5);
    public static readonly Stamp Foot = new(Ankle, K,
        ".ffr.......",
        "zsrSrS.....",
        "zssrsSSsS..",
        "kzsszszszSk",
        "grrggttggrg");
    public static readonly Stamp FootFar = new(Ankle, K,
        ".DDR.......",
        "DzRzRz.....",
        "DzzRzzsszz.",
        "kDzzDzDzDzk",
        "oRRooTTooRo");
}

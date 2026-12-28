using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public static class GoatLook
{
    public static readonly Rgba Ink = CorePalette.Ink;
    public static readonly Ramp Fur = Ramp.Of("2A2430", "7A6F80", "B3A8AE", "DDD2CC", "FFF3E2");
    public static readonly Ramp FurFar = Ramp.Of("1E1B26", "4C4454", "7A6F80", "9C9198", "BDB2B6");
    public static readonly Ramp Leather = Ramp.Of("0B1418", "1B1922", "2B2A33", "3F3D4A", "5A5868");
    public static readonly Ramp LeatherFar = Ramp.Of("0B1418", "14151C", "1F1E27", "2B2A33", "3F3D4A");
    public static readonly Ramp Steel = Ramp.Of("14161E", "3A3D4C", "565A6C", "8389A0", "C9D0DC");
    public static readonly Ramp SteelFar = Ramp.Of("0F1218", "262833", "3A3D4C", "565A6C", "6D7285");
    public static readonly Ramp Horn = Ramp.Of("1C131A", "4A3438", "7E5F55", "B08F74", "E8D0A4");
    public static readonly Ramp Blood = Ramp.Of("2A0C12", "5A1218", "8E1B1B", "BF2F22", "FF7A1A");
    public static readonly Ramp Hoof = Ramp.Of("0B1418", "17161E", "2B2A33", "4A4755", "6D7285");
    public static Rgba Heat(double g) => g < .2 ? CorePalette.Blood : g < .5 ? Rgba.Hex("D9481C") : g < .85 ? CorePalette.Ember : CorePalette.Lava;

    static Dictionary<char, Rgba> K(bool hot) => new()
    {
        ['k'] = Rgba.Hex("14121A"), ['D'] = Rgba.Hex("4C4454"), ['d'] = Fur.Dark, ['b'] = Fur.Mid, ['B'] = Fur.Light, ['h'] = Fur.Hi,
        ['e'] = hot ? CorePalette.Lava : CorePalette.Ember, ['y'] = hot ? Fur.Hi : CorePalette.Lava, ['r'] = CorePalette.Blood, ['o'] = CorePalette.Ember, ['g'] = CorePalette.Gold, ['w'] = Rgba.Hex("FFF3E2"),
    };
    static readonly Pt Neck = new(8, 15);
    static readonly string[] Shut = {
        "......bBBBBBBb..........",
        "....bBBBBBBBBBBb........",
        "...bBBBBBBBBBBBBb.......",
        "..dbBBBBBBBBBBBBBb......",
        "DddbkkkBBBBBBBBkkkb.....",
        "DDddbkkkkBBBBkkkkkb.....",
        "kDDdbbkkkkkBkkkkkkb.....",
        ".kDddbbkyyekBBkyek......",
        "..DdddbbkkkkbBBkkkb.....",
        "...dddbbbkkbbBBBkkBb....",
        "...Dddbbbkkbbhhhhkhhb...",
        "....dddbbbkbbhhhhhhhhb..",
        "....DddbbbkbbBhhhhhhhhb.",
        ".....dddbbbbbbBhkkhhkkb.",
        ".....DdddbbbbbBBBkhhkBd.",
        "......dddbbbbbbBBBBBBbd.",
        "......Dddkkbbbbbbbbbbk..",
        ".......DddkkkkkkkkkkkD..",
        "........DdddbbbbbbbdD...",
        ".........DDDddddddDD....",
        "...........DDDDDD......." };
    static readonly string[] Open = {
        "......bBBBBBBb..........",
        "....bBBBBBBBBBBb........",
        "...bBBBBBBBBBBBBb.......",
        "..dbBBBBBBBBBBBBBb......",
        "DddbkkkBBBBBBBBkkkb.....",
        "DDddbkkkkBBBBkkkkkb.....",
        "kDDdbbkkkkkBkkkkkkb.....",
        ".kDddbbkyyekBBkyek......",
        "..DdddbbkkkkbBBkkkb.....",
        "...dddbbbkkbbBBBkkBb....",
        "...Dddbbbkkbbhhhhkhhb...",
        "....dddbbbkbbhkkhhkkhb..",
        "....DddbbbbbbBBkhhkBhb..",
        ".....dddbbbbbBBBBBBBBd..",
        ".....Dddkkwwbbbbbbwwk...",
        "......dddkkwkkkkkkwk....",
        "......DddbkkrrroorrkD...",
        ".......DddbkrooooorkD...",
        "........DddbkkooorkdD...",
        ".........DdddkkwkwkD....",
        "..........DDddbbbdD.....",
        "............DDDDDD......" };
    static readonly string[] Dazed = Shut.Select((r, i) => i == 7 ? ".kDddbbkkkkkBBkkkk......" : i == 6 ? "kDDdbbkddddkBkdddkb....." : r).ToArray();
    static readonly string[] Rear = {
        "......bBBBBBBb......",
        "....bBBBBBBBBBBb....",
        "...bBBBBBBBBBBBBb...",
        "..bBBBBbBBBBBBBBbb..",
        "DDbBBBbbBBBBbbBBbdDD",
        "DDdBBBbbBBBBbbbBbdDD",
        ".DDbBBBbbBBbbbBbbdD.",
        "...bBBBBbbBbbbBbdd..",
        "...bbBBBbbbbbbbbdd..",
        "....bbBBbbbbbbbdd...",
        "....dbbbbbbbbbddd...",
        "....ddbbbbbbbbddd...",
        ".....ddbbbbbdddd....",
        ".....dddbbbddddD....",
        "......dddddddDD.....",
        ".......DDDDDDD......" };
    public static readonly Stamp Head = new(Neck, K(false), Shut), HeadHot = new(Neck, K(true), Shut), Roar = new(Neck, K(false), Open), RoarHot = new(Neck, K(true), Open), Down = new(Neck, K(false), Dazed), Back = new(new(10, 13), K(false), Rear);

    public static readonly Pt AxeGrip = new(27, 24);
    /// <summary>The guitar axe, lying along +X: headstock at the left, blades at the right. Origin at AxeGrip.</summary>
    public static readonly Stamp Axe = MakeAxe(false), AxeHot = MakeAxe(true);
    static Stamp MakeAxe(bool hot)
    {
        const double M = 24; Pt P(double x, double y) => new(x, M + y);
        var f = new Fig(92, 48);
        foreach (int s in new[] { -1, 1 })
        {
            var blade = new[] { P(57, 4 * s), P(55, 11 * s), P(46, 18 * s), P(55, 21.5 * s), P(66, 22.5 * s), P(78, 20 * s), P(88, 13 * s), P(78, 11 * s), P(74, 4 * s) };
            f.Add(Mat.Metal, Steel.Line, t =>
            {
                t.Shape(blade).Form(Steel, 2, 2); t.Paint(new[] { blade[2], blade[3], blade[4], blade[5], blade[6], P(78, 15.5 * s), P(66, 18.5 * s), P(55, 18 * s) }, Steel.Hi);
                t.Stroke(Steel.Dark, P(56, 15 * s), P(66, 16 * s), P(77, 13 * s)); t.Stroke(hot ? CorePalette.Lava : CorePalette.Ember, P(62, 5 * s), P(61, 9 * s), P(66, 12 * s)); t.Stroke(hot ? CorePalette.Lava : CorePalette.Ember, P(70, 5 * s), P(70, 9 * s), P(74, 11 * s));
            });
        }
        f.Add(Mat.Leather, Ink, t => { t.Shape(new[] { P(10, -2), P(54, -2.5), P(54, 2.5), P(10, 2) }).Form(Ramp.Of("0B1418", "2A1418", "4A2024", "6E3230", "8E4A3A"), 1, 1); for (int x = 15; x < 54; x += 5) t.Stroke(CorePalette.Gold, P(x, -3), P(x, 3)); });
        f.Add(Mat.Metal, Ink, t => t.Shape(new[] { P(12, -2.5), P(9, -7), P(6, -4), P(1, -6), P(3, 0), P(1, 6), P(6, 4), P(9, 7), P(12, 2.5) }).Form(Steel, 1, 2));
        f.Add(Mat.Cloth, Ink, t =>
        {
            t.Shape(new[] { P(51, -4), P(58, -6), P(66, -4.5), P(76, -7), P(84, 0), P(76, 7), P(66, 4.5), P(58, 6), P(51, 4) }).Form(Blood, 1, 2);
            for (int k = 0; k < 2; k++) t.C.Rect(60 + k * 7, (int)M - 3, 3, 6, Steel.Dark); t.C.Rect(60, (int)M - 2, 1, 4, CorePalette.Gold); t.C.Rect(67, (int)M - 2, 1, 4, CorePalette.Gold); t.C.Rect(76, (int)M - 2, 2, 4, Steel.Hi);
        });
        f.Add(Mat.Metal, Rgba.Clear, t => { t.Free(hot ? CorePalette.Lava : Steel.Light, P(9, -1), P(76, -1)); t.Free(hot ? CorePalette.Ember : Steel.Mid, P(9, 1), P(76, 1)); });
        return new Stamp(AxeGrip, f.C);
    }
}

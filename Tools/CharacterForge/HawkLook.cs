using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>Colors and hand-placed parts of Synth Hawk. Cyan leads, pink is the accent, the gold beak is the only warm thing on him.</summary>
public static class HawkLook
{
    public static readonly Rgba Ink = Rgba.Hex("080A1A"), Night = Rgba.Hex("0A0B24"), Indigo = Rgba.Hex("1C1650"), Violet = Rgba.Hex("5B2BC4"), Pink = Rgba.Hex("FF3DA5"), Cyan = Rgba.Hex("35E6FF"), Ice = Rgba.Hex("D6FBFF"), White = Rgba.Hex("FFFFFF"), DeepCyan = Rgba.Hex("1A8FC8"), Danger = CorePalette.Danger;
    public static readonly Ramp Blue = Ramp.Of("0C1030", "1C2260", "2E3C96", "4C6AD0", "8FD8FF");
    public static readonly Ramp Dark = Ramp.Of("080A1A", "10143A", "1C2456", "2E3C96", "4C6AD0");
    public static readonly Ramp Vio = Ramp.Of("120C34", "2A1A74", "4A2BA8", "7A52E0", "C4A8FF");
    public static readonly Ramp Rose = Ramp.Of("3A0A3C", "8A1A78", "E0369C", "FF7AC8", "FFD0EC");
    public static readonly Ramp Pale = Ramp.Of("2A2A5A", "8A98CC", "C4D4F0", "EAF4FF", "FFFFFF");
    public static readonly Ramp Chrome = Ramp.Of("10142C", "46547E", "8FA3C8", "CFE0F4", "FFFFFF");
    public static readonly Ramp ChromeFar = Ramp.Of("0C1024", "26304E", "46547E", "7486B0", "A4B8DC");
    public static readonly Ramp Glove = Ramp.Of("080A1A", "161A38", "2A3058", "4A5488", "8FA3C8");
    public static Rgba Laser(double g) => g < .3 ? DeepCyan : g < .8 ? Cyan : Ice;

    static Dictionary<char, Rgba> K(int v) => new()
    {
        ['k'] = Ink, ['d'] = Blue.Dark, ['b'] = Blue.Mid, ['B'] = Blue.Light, ['h'] = Blue.Hi, ['u'] = Pale.Dark, ['q'] = Pale.Mid, ['w'] = Pale.Light, ['W'] = v == 2 ? Rgba.Hex("46547E") : White,
        ['c'] = v == 2 ? Rgba.Hex("26304E") : v == 1 ? White : Cyan, ['v'] = v == 2 ? Dark.Dark : v == 1 ? Ice : Rgba.Hex("8A6CF0"), ['p'] = v == 2 ? Dark.Dark : v == 1 ? Cyan : Rgba.Hex("E0369C"),
        ['m'] = v == 2 ? Night : v == 1 ? Cyan : Rgba.Hex("8A1A68"), ['s'] = v == 2 ? Dark.Dark : v == 1 ? DeepCyan : Rgba.Hex("FF8A5C"),
        ['o'] = Rgba.Hex("B0621F"), ['y'] = Rgba.Hex("F2B134"), ['Y'] = Rgba.Hex("FFD873"), ['H'] = Rgba.Hex("FFF3C0"), ['r'] = Rose.Dark, ['R'] = Rose.Mid,
    };
    static readonly Pt Neck = new(9, 18);
    static readonly string[] Shut = {
        ".......hBBBBBB................",
        ".....hBBBBBBBBBB..............",
        "....hBBBBBBBBBBBBb............",
        "...bBBBBbbbbbbbBBBb...........",
        "...bBbbbbbbbbbbbbbbb..........",
        "..kkkkkkkkkkkkkkkkkkkkk.......",
        "..cccccccWccccccWcccccck......",
        "..vvvvvvWvvvvvvWWvvvvvvkYY....",
        "..mpppppppppppWWpppppppkyYYH..",
        "...mmmmmmmmmmWWmmmmmmmkYyyYYY.",
        "...ppsspsspsspsspsspskyYkyyyYy",
        "...dkkkkkkkkkkkkkkkkkyyyyyyyyy",
        "...dbbbqwwwwwwwwwqokkkkyyyyyyy",
        "...ddbbqwwwwwwwwwwqyyyykkkoyyy",
        "....dbbqqwwwwwwwwwqooyyyyk.kyy",
        "....ddbbuqwwwwwwwqu.oooo....oy",
        ".....dbbbuqqwwwqqu..........o.",
        ".....ddbbbuuqqquu.............",
        "......ddbbbbuuu...............",
        ".......dddbbbd................",
        "........ddddd................." };
    static readonly string[] Open = {
        ".......hBBBBBB................",
        ".....hBBBBBBBBBB..............",
        "....hBBBBBBBBBBBBb............",
        "...bBBBBbbbbbbbBBBb...........",
        "...bBbbbbbbbbbbbbbbb.....YYY..",
        "..kkkkkkkkkkkkkkkkkkkkkYYYYYH.",
        "..cccccccWccccccWcccccckyyyYYY",
        "..vvvvvvWvvvvvvWWvvvvvvkkyyyYy",
        "..mpppppppppppWWpppppppkyyyyyy",
        "...mmmmmmmmmmWWmmmmmmmkyyykoyy",
        "...ppsspsspsspsspsspskykkk..oy",
        "...dkkkkkkkkkkkkkkkkkrrrk....o",
        "...dbbbqwwwwwwwwwqkrRRrk......",
        "...ddbbqwwwwwwwwwqkrRRrk......",
        "....dbbqqwwwwwwwwwkkrRrkk.....",
        "....ddbbuqwwwwwwwquykrrkyy....",
        ".....dbbbuqqwwwqqu.yykkyyo....",
        ".....ddbbbuuqqquu...ooyyo.....",
        "......ddbbbbuuu.......oo......",
        ".......dddbbbd................",
        "........ddddd................." };
    public static readonly Stamp Head = new(Neck, K(0), Shut), HeadHot = new(Neck, K(1), Shut), HeadOff = new(Neck, K(2), Shut), Cry = new(Neck, K(0), Open), CryHot = new(Neck, K(1), Open), CryOff = new(Neck, K(2), Open);

    /// <summary>The keytar sword along +X: headstock left, keys in the middle, blade right. Its origin is the grip on the neck.</summary>
    public static readonly Pt Grip = new(17, 14);
    public const double Tip = 66, Keys = 24, Stock = -15;
    public static readonly Stamp Sword = Make(0), SwordHot = Make(1), SwordDead = Make(2);
    static Stamp Make(int v)
    {
        const double M = 14; Pt P(double x, double y) => new(x, M + y); Rgba core = v == 2 ? ChromeFar.Mid : v == 1 ? White : Ice, edge = v == 2 ? ChromeFar.Dark : Cyan;
        var f = new Fig(86, 28);
        // blade: chrome back, laser edge below
        f.Add(Mat.Metal, Ink, t => { t.Shape(new[] { P(48, -5), P(70, -4), P(83, 3.4), P(70, 4.6), P(48, 5) }).Form(Chrome, 1, 1); t.Paint(new[] { P(50, -1.5), P(69, -1), P(74, 2), P(50, 2) }, Dark.Mid); t.Stroke(v == 2 ? Dark.Light : Pink, P(52, 0), P(68, .5)); });
        f.Add(Mat.Fx, Rgba.Clear, t => { t.Free(edge, P(49, 5), P(71, 4), P(83, 3)); t.Free(core, P(49, 4), P(71, 3), P(82, 3)); if (v == 1) { t.Free(edge, P(49, 6), P(71, 5), P(80, 4)); } });
        // neck with a ribbon controller
        f.Add(Mat.Leather, Ink, t => { t.Shape(new[] { P(7, -2.6), P(31, -3), P(31, 2.6), P(7, 2) }).Form(Glove, 1, 1); t.Stroke(edge, P(10, 0), P(28, 0)); });
        f.Add(Mat.Metal, Ink, t => { t.Shape(new[] { P(9, -3), P(2, -7), P(4, -1), P(1, 4), P(9, 3) }).Form(Chrome, 1, 1); });
        // body: a slanted wedge, wide horn on one side, row of keys
        f.Add(Mat.Cloth, Ink, t =>
        {
            t.Shape(new[] { P(28, -4), P(34, -9), P(56, -7.5), P(51, 0), P(56, 7), P(47, 9.5), P(38, 6), P(28, 4) }).Form(Vio, 1, 2);
            for (int x = 33; x < 51; x++) for (int y = -6; y < 1; y++) t.C.Set(x, (int)M + y, (x - 33) % 3 == 2 ? Pale.Line : y < -2 && (x - 33) % 6 is 1 or 4 && y < -2 ? Ink : y == 0 ? Pale.Mid : White);
            t.C.Rect(37, (int)M + 3, 3, 2, Pink); t.C.Rect(42, (int)M + 3, 2, 2, edge); t.C.Rect(46, (int)M + 3, 2, 2, core); t.Stroke(edge, P(34, -8), P(54, -7));
        });
        return new Stamp(Grip, f.C);
    }
}

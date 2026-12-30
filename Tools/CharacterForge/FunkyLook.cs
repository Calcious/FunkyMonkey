using ForgeCore;
namespace CharacterForge;

/// <summary>One outfit: colors, hand-placed pieces and the few cuts that differ. Fur, skin and gold belong to Funky and are the same in all of them.</summary>
public sealed partial class FunkyLook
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

    /// <summary>Band shirt without sleeves, studs, torn denim, horns on the hat.</summary>
    public bool Tour;
    /// <summary>Open check shirt with rolled sleeves over a tee, patched denim, frayed hat with a feather.</summary>
    public bool Flannel;
    public Ramp Tee = Ramp.Of("343C36", "7C8676", "A9B29E", "CBD2BC", "E8ECD8");
    public Rgba CheckLit = Rgba.Hex("6E2A20"), CheckMid = Rgba.Hex("4E1D19"), CheckDark = Rgba.Hex("171215"), Patch = Rgba.Hex("8A9A4C"), PatchDark = Rgba.Hex("5E6B3A");
    /// <summary>Zipped racing jacket with lit piping, a grid on the trousers, one-piece visor.</summary>
    public bool Neon;
    /// <summary>Short festival kimono with a peacock eye, feather collar, one hem of lights, lights round the hat.</summary>
    public bool Stage; public Rgba Lamp = Rgba.Hex("7CF6EC"), LampFar = Rgba.Hex("2A9AA0"); public Ramp Feather = Ramp.Of("0A2A34", "0E6270", "12909A", "2CC8B4", "9AF6DC");
    /// <summary>The inner stripe of every hem.</summary>
    public Rgba Hem = Gold.Mid; public Rgba Glow = Rgba.Hex("35E6FF"), Grid = Rgba.Hex("2E5AA0");
    public static readonly Ramp Bone = Ramp.Of("2A2024", "9A8676", "DCCBAC", "F6EAD0", "FFFFFF"), Stud = Ramp.Of("14161E", "565A6C", "8F97AC", "D3DAE6", "FFFFFF");

    public static readonly FunkyLook Classic = new FunkyLook().Cut();
    public static readonly FunkyLook TourShirt = new FunkyLook
    {
        Tour = true, Haori = Ramp.Of("0A0C12", "1B1E28", "2C303E", "59627A", "9AA6BE"), HaoriFar = Ramp.Of("080A0F", "14161E", "20232E", "3C4356", "6A748C"),
        Hakama = Ramp.Of("16233C", "35537C", "4E78AA", "7CA6D4", "BCDCF4"), HakamaFar = Ramp.Of("101A2E", "243A5A", "365680", "4E78AA", "7CA6D4"),
        Obi = Ramp.Of("0E0A0C", "2C1A1C", "4A2A28", "6E4238", "9A6450"), Accent = Rgba.Hex("FF7A1A"), AccentDark = Rgba.Hex("8E3410"), AccentHi = Rgba.Hex("FFC24A"), Rim = Rgba.Hex("FF9A4A"),
        Trim = Rgba.Hex("7C86A0"), TrimFar = Rgba.Hex("4A5268"), Hem = Rgba.Hex("2C303E"), Buckle = Rgba.Hex("8F97AC"), BuckleFar = Rgba.Hex("565A6C"),
    }.Cut();
    public static readonly FunkyLook FlannelDrifter = new FunkyLook
    {
        Flannel = true, Haori = Ramp.Of("1E0E0C", "6E2A1E", "A6422C", "C8603E", "EC9C70"), HaoriFar = Ramp.Of("160A0A", "4E1E18", "7A2E1E", "8E3826", "A6422C"),
        Hakama = Ramp.Of("141A26", "34465A", "526A80", "7A94A6", "BACCD2"), HakamaFar = Ramp.Of("0E141E", "243242", "3A4E62", "526A80", "7A94A6"),
        Obi = Ramp.Of("1A2012", "3E4A28", "5E6B3A", "8A9A4C", "C9D69A"), Straw = Ramp.Of("2E1E18", "7A5432", "B4854A", "D6AE6C", "F2DCA4"),
        Accent = Rgba.Hex("8A9A4C"), AccentDark = Rgba.Hex("3E4A28"), AccentHi = Rgba.Hex("C9D69A"), Rim = Rgba.Hex("E8A070"), Trim = Rgba.Hex("7A2E1E"), TrimFar = Rgba.Hex("4E1E18"), Hem = Rgba.Hex("171215"), Buckle = Rgba.Hex("8A9A4C"), BuckleFar = Rgba.Hex("5E6B3A"),
    }.Cut();
    public static readonly FunkyLook NeonRider = new FunkyLook
    {
        Neon = true, Haori = Ramp.Of("0C1434", "23468C", "3C74C4", "82B8F2", "E2F6FF"), HaoriFar = Ramp.Of("0A1030", "18326A", "28549A", "3C74C4", "82B8F2"),
        Hakama = Ramp.Of("0A0C26", "191C48", "272C68", "454EA0", "7C8CE0"), HakamaFar = Ramp.Of("080A1E", "12143A", "1C2052", "2F377C", "4A56B0"),
        Obi = Ramp.Of("30082C", "8E1460", "E42C8C", "FF72B8", "FFC4E2"), Accent = Rgba.Hex("35E6FF"), AccentDark = Rgba.Hex("1478B4"), AccentHi = Rgba.Hex("D6FBFF"), Rim = Rgba.Hex("35E6FF"),
        Trim = Rgba.Hex("35E6FF"), TrimFar = Rgba.Hex("1E8CC0"), Hem = Rgba.Hex("1E4E96"), Lens = Rgba.Hex("0E1230"), LensSheen = Rgba.Hex("1C2A66"), LensGlint = Rgba.Hex("35E6FF"), LensLow = Rgba.Hex("1E2A6A"), LensLowest = Rgba.Hex("2A5CB0"), LensEdge = Rgba.Hex("35E6FF"), Buckle = Rgba.Hex("35E6FF"), BuckleFar = Rgba.Hex("1478B4"),
    }.Cut();
    public static readonly FunkyLook MainStage = new FunkyLook
    {
        Stage = true, Haori = Ramp.Of("120A2C", "2E1A62", "4A2C94", "6E48C6", "A98AF0"), HaoriFar = Ramp.Of("0E0824", "221450", "36206E", "4A2C94", "6E48C6"),
        Hakama = Ramp.Of("4A2412", "A8681E", "DCA038", "F4CC68", "FFEDB0"), HakamaFar = Ramp.Of("36190E", "6E4016", "A06A24", "C48C34", "DCA038"),
        Obi = Ramp.Of("08302E", "0F7A66", "1FC98B", "6CEBB0", "C8FFE0"), Accent = Rgba.Hex("A45CFF"), AccentDark = Rgba.Hex("4A2C94"), AccentHi = Rgba.Hex("D8B4FF"), Rim = Rgba.Hex("A45CFF"),
        Trim = Rgba.Hex("2E1A62"), TrimFar = Rgba.Hex("221450"), Hem = Rgba.Hex("7CF6EC"), LensGlint = Rgba.Hex("8A6CE0"), LensLow = Rgba.Hex("35246E"), LensLowest = Rgba.Hex("5A3EA8"), LensEdge = Rgba.Hex("B49AF4"), Buckle = Rgba.Hex("1FC98B"), BuckleFar = Rgba.Hex("0F7A66"),
    }.Cut();
    public static readonly FunkyLook Saturday = new FunkyLook
    {
        Disco = true, Haori = Ramp.Of("5A3A30", "BE9F84", "EBDCBE", "FFF3D8", "FFFFFF"), HaoriFar = Ramp.Of("3E2622", "8A6C5C", "B89F88", "D8C4A4", "EBDCBE"),
        Hakama = Ramp.Of("5A3A30", "B4947A", "DDCAA8", "F6E8CA", "FFFBEE"), HakamaFar = Ramp.Of("3E2622", "7C6052", "A58D78", "C6B092", "DDCAA8"),
        Obi = Ramp.Of("3A0A12", "7E1220", "BE1E38", "E24A5A", "FF9088"), Straw = Ramp.Of("4A342A", "BFA27E", "EADBBC", "FFF5DE", "FFFFFF"),
        Bead = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0"), Master = Ramp.Of("5E2A1E", "B0621F", "F2B134", "FFD873", "FFF3C0"),
        Accent = Rgba.Hex("BE1E38"), AccentDark = Rgba.Hex("7E1220"), AccentHi = Rgba.Hex("E24A5A"), Rim = Rgba.Hex("FFB25A"), Trim = Rgba.Hex("B0621F"), TrimFar = Rgba.Hex("7A4218"),
        Lens = Rgba.Hex("BC5A0A"), LensSheen = Rgba.Hex("803406"), LensGlint = Rgba.Hex("FFE09A"), LensLow = Rgba.Hex("DC7A18"), LensLowest = Rgba.Hex("F6A03A"), LensEdge = Rgba.Hex("FFD27A"), Buckle = Rgba.Hex("BE1E38"), BuckleFar = Rgba.Hex("7E1220"),
    }.Cut();

    public static readonly FunkyLook GoldenEra = MakeGolden(); // here and not in its own file: static fields start in the order they are written

    public static readonly FunkyLook RiotGear = MakeRiot();

    public static readonly FunkyLook Nocturne = MakeNight();

    public static readonly FunkyLook Headliner = MakeGala();

    public static readonly FunkyLook Hitmaker = MakeHit();

    public Stamp Sly, Smirk, Fierce, Hurt, Cackle, Tongue, HeadBack, Foot, FootFar, Horns, Palm, Skull;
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
        CutPunk();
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

        Palm = new(new(3.5, 6), K,
        ".W.W.W..",
        ".S.S.S..",
        ".SsSsS.W",
        ".SSSSSsS",
        "zSSSWSS.",
        "zsSSSSz.",
        ".szSsz..",
        "..zzz...");

        Skull = new(new(4.5, 3), new() { ['k'] = Haori.Line, ['W'] = Bone.Light, ['w'] = Bone.Mid, ['z'] = Bone.Dark },
        "W.......W",
        "Ww.....wW",
        ".wWWWWWw.",
        "..WkWkW..",
        "..wWWWz..",
        "...WkW...");
        return this;
    }

    // Dark sunglasses cover both eyes in every face: black frames, a gold bridge and temple arm, a pale diagonal glint. Brows and mouth do the acting.
    static string[] Top => new[] { "..F.FfFfFf.F......", ".fFFffffffffff....", ".FfffffffffffDf...", ".FffffDDDDDDDDD..." };
    static string[] Chin => new[] { "FfffffDDzzsszz....", ".FffDfDDDDzzz.....", "..Ff.DfDDD........", "...F..D..........." };
    /// <summary>Disco glasses reach one row further down the cheek.</summary>
    Stamp Face(params string[] mid) => new(new Pt(7.5, 15), K, Top.Concat(Neon ? mid.Select(Visor) : mid.Select(m => !Disco ? m : m.Replace(".gffDzLllzSzLlz", ".gffDLLLLlSLLLl").Replace(".fffDzSSSSSSSSs", ".fffDzlllzSzllz").Replace(".fffDzSSzSSzSSs", ".fffDzlllzSzllz").Replace(".fffDzLllzSSSSs", ".fffDLLLLlSzlls"))).Concat(Chin).ToArray());

    /// <summary>Fills the gap over the nose and runs one bright line along the lower edge.</summary>
    static string Visor(string m) => m.Replace("LLLLLgLLLLL", "LLLLLLLLLLL").Replace("LLkkgkkLLL", "LLkkLkkLLL").Replace("SzgggccLLLgccLL.", "SzccccLLLcLLLLL.").Replace("SzsffcLLLLScLLL.", "SzsffLLLcLLLLLL.").Replace(".zsffLLLLlSLLLl.", ".zsffccccccccccc")
        .Replace(".gffDzLllzSzLlz", ".gffDzssSSSzSsz").Replace("LLLLLgccLL.", "LLLLLLLLLL.").Replace("cLLLgccLL.", "LLLLLLLLL.").Replace(".zsffcLLLLSLLLl.", ".zsffccccccccccc").Replace(".gffDLLLllSzLlz", ".gffDzssSSSzSsz").Replace(".fffDzLllzSSSSs", ".fffDzSSSSSSSSs");

    static readonly Ramp Plume = Ramp.Of("0B0E14", "10131A", "1C212C", "3C4658", "7C8CA0");
    /// <summary>The same cone after years of rain: bites out of the brim, straws sticking out, a cloth band and one black feather swept back.</summary>
    void Frayed(Fig g, Func<double, double, Pt> H, double k)
    {
        g.Add(Mat.Hair, Ink, t =>
        {
            t.Shape(new[] { H(-18.5, 2.2), H(-12, -2.2), H(-6, -6.2), H(-1.6, -10.6), H(1.2, -10.6), H(6, -6.2), H(12, -2.2), H(18.5, 2.2), H(15.5, 3.4), H(13.6, 2), H(12, 4.6), H(5, 5.4), H(-1, 5.4), H(-2.6, 3.4), H(-5, 5.4), H(-11, 4.6), H(-13.6, 2.4), H(-15.4, 3.8) }).Form(Straw, 2, 2, 1);
            foreach (double x in new[] { -11.5, -4.5, 3, 10.5 }) t.Stroke(Straw.Dark, H(x * .22, -8), H(x, 3.6));
            t.Stroke(Straw.Dark, H(-14, 1), H(-6, 2.4), H(5, 2.4), H(14, 1));
            t.Stroke(Accent, H(-7.6, -3.8), H(-3, -2.8), H(3, -2.8), H(8, -3.8)); t.Stroke(AccentDark, H(-8, -2.8), H(-3, -1.8), H(3, -1.8), H(8.5, -2.8));
            foreach (var (x, y, u, v) in new[] { (-17.0, 3.0, -17.6, 4.8), (-9.0, 4.8, -9.8, 6.4), (8.4, 5.0, 9.0, 6.8), (16.4, 3.0, 17.4, 4.6) }) t.Free(Straw.Light, H(x, y), H(u, v));
        });
        g.Add(Mat.Metal, Ink, t => { var q = new[] { H(-3.4, -3.4), H(-8.4, -8.4), H(-14, -11.6), H(-20, -12.4) }; t.Ribbon(q, .8 * k, 2.3 * k, 2.4 * k, .5).Form(Plume, 1, 1); t.Stroke(Plume.Hi, q[0], q[1], q[2]); });
    }

    /// <summary>The woven hat. Origin is the crown of the head; positive degrees dip the front brim.</summary>
    public void Hat(Fig g, Pt at, double deg, double k = 1)
    {
        Pt H(double x, double y) => at + new Pt(x * k, y * k).Rotate(deg);
        if (Flannel) { Frayed(g, H, k); return; }
        if (Riot) RiotPins(g, H); if (Night) NightFeather(g, H, k); if (Gala && g.W > 48) GalaPlume(g, H, k); if (Hit) HitWires(g, H, k);
        if (Tour) foreach (int s in new[] { -1, 1 }) g.Add(Mat.Gold, Ink, t => t.Ribbon(new[] { H(s * 6, -4), H(s * 10, -6.6), H(s * 11.4, -9.6), H(s * 10.2, -12.6) }, 2.2 * k, 2 * k, 1.5 * k, .5).Form(Bone, 1, 1));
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
            if (Neon)
            {
                t.Paint(new[] { H(-7, -5.6), H(-2, -4.6), H(2, -4.6), H(7, -5.6), H(10.5, -3), H(4, -1.6), H(-4, -1.6), H(-10.5, -3) }, Accent); t.Stroke(AccentHi, H(-8, -4.2), H(-3, -3.2), H(3, -3.2), H(8, -4.2));
                t.Stroke(Accent, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6)); return;
            }
            if (Stage) { StageHat(t, H, k); return; } if (Golden) { GoldenHat(t, H); return; } if (Riot) { RiotHat(t, H); return; } if (Night) { NightHat(t, H); return; } if (Gala) { GalaHat(t, H); return; } if (Hit) { HitHat(t, H); return; }
            t.Stroke(Accent, H(-7, -3.8), H(-3, -2.8), H(3, -2.8), H(7.5, -3.8)); t.Stroke(AccentDark, H(-8, -2.8), H(-3, -1.8), H(3, -1.8), H(8.5, -2.8));
            t.Stroke(Accent, H(18, 2.6), H(13, 3.8), H(5, 4.8), H(-5, 4.8), H(-13, 3.8), H(-17.5, 2.6));
        });
    }
}

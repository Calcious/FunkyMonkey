using ForgeCore;
namespace CharacterForge;

/// <summary>What drips, drifts and sparkles off the blades. Every strip: two kinds, four pictures each (small, full, turned, going), cells of 11.</summary>
public static partial class FunkyKatanas
{
    public const int MoteCell = 11;
    static readonly Dictionary<string, string[]> Motes = new()
    {
        // colours ; first kind, four pictures ; second kind, four pictures. A picture is rows split by /
        ["funky"] = new[] { "W=FFFFFF G=FFD25A M=F02C96", ".G./GWG/.G.", "..G../..G../GGWGG/..G../..G..", "G...G/.G.G./..W../.G.G./G...G", "G", "M", ".M./MWM/.M.", "M.M/.W./M.M", "M" },
        ["goat"] = new[] { "Y=FFD66A O=FF9A1C D=C4540F", "OY/OO", "OY/YO/.O", "O/O", "D", "Y", "O", "O", "D" },
        ["hawk"] = new[] { "C=8CF2FF P=FF6ED0 B=2A78E0", "CCC", "CCCCCCC", "BCCCCB", "B..B", "PP", "PPPP", ".PPP", "P" },
        ["crow"] = new[] { "R=C07A48 r=8A5238 K=2A2028 k=5E4E58", "Rr", "Rr/.r", "r/R", "r", "R", ".R/rr", "Rr", "r" },
        ["dub"] = new[] { "C=6CF0FF B=2E8CF8 V=8A5CF4 L=C6EE6C", ".B./B.B/.B.", ".CCC./C...C/C...C/C...C/.CCC.", "..BBB../.B...B./B.....B/B.....B/B.....B/.B...B./..BBB..", "V..V/..../..../V..V", "L", ".L./LVL/.L.", ".L./L.L/.L.", "L" },
        ["rap"] = new[] { "G=6CB84A g=3E7E30 Y=FFE27A W=FFFFFF", "Gg", "...GG/.GGg./gg...", "GG.../.gGG./...gg", "g", "Y", "..Y../..Y../YYWYY/..Y../..Y..", ".Y./YWY/.Y.", "Y" },
        ["punk"] = new[] { "G=9BFF2E g=58B818 P=B848F0 p=7A28B0", "G", ".G./GGg/.g.", "G/G/g", "g", "PP/.P", "P.P/.PP/P..", "P..P/..p./p..P", "p" },
        ["owl"] = new[] { "K=15101F k=4A3C7C V=9A6CFF v=6A48C0", "kK", "....k/..kKV/.kKV./kKV../V....", "k..../VKk../.VKk./..VKk/....V", "v", "V", ".V./VVv/.v.", "V/v", "v" },
        ["pop"] = new[] { "P=FF6CC0 W=FFFFFF Y=FFE66A C=9AF2FF V=B27BFF", "P", "..P../.PPP./PPWPP/.PPP./.P.P.", ".P./PWP/.P.", "P", "C", "..C../..C../YYWVV/..P../..P..", "Y.C/.W./V.P", "V" },
        ["mantis"] = new[] { "W=FFFFFF L=FFF0C0 G=5CC86A g=3A8A48", "L", ".L./LWL/.L.", "L.L/.W./L.L", "L", "G", "G/G/G/G/G", "g/G/G/g", "g" }
    };
    public static PixelCanvas MoteStrip(string key)
    {
        var m = Motes[key]; var map = m[0].Split((char)32).ToDictionary(q => q[0], q => H(q[2..])); var o = new PixelCanvas(MoteCell * 8, MoteCell);
        for (int i = 0; i < 8; i++) { var r = m[i + 1].Split((char)47); int w = r.Max(q => q.Length); for (int y = 0; y < r.Length; y++) for (int x = 0; x < r[y].Length; x++) if (r[y][x] != '.') o.Set(i * MoteCell + (MoteCell - w) / 2 + x, (MoteCell - r.Length) / 2 + y, map[r[y][x]]); }
        return o;
    }
}

using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum OwlEye { Sad, Shut, WinkNear, WinkFar, Wide, Dizzy, Glow, Down }
public enum OwlView { Side, Front, Back }

/// <summary>Emo Owl's colors and the drawings that must be exact: his face, the two blades, his little book.</summary>
public static class OwlLook
{
    public static readonly Rgba Abyss = Rgba.Hex("0B0B12"), Night = Rgba.Hex("1A1626"), Raven = Rgba.Hex("2B2240"), Dusk = Rgba.Hex("423359"), Plum = Rgba.Hex("6B4C7F"), Violet = Rgba.Hex("A78BFF"), Moon = Rgba.Hex("D8D4E6"), Mist = Rgba.Hex("8A92A6"), Slate = Rgba.Hex("68708A"), Iron = Rgba.Hex("3A3F4F"),
        Blood = Rgba.Hex("C2183A"), BloodHi = Rgba.Hex("E8506A"), White = Rgba.Hex("FBF8FF"), Deep = Rgba.Hex("6A3FD0"), Haze = Rgba.Hex("5A46A0"), Ink = Rgba.Hex("08070D");
    public static readonly Ramp Coat = Ramp.Of("0B0B12", "1E1930", "31284A", "54447A", "8A74C0");
    public static readonly Ramp CoatFar = Ramp.Of("08070D", "161222", "231C36", "3C3058", "5E4C88");
    public static readonly Ramp Sleeve = Ramp.Of("08070D", "2A2242", "41355F", "6A5896", "9C88D8");
    public static readonly Ramp Feather = Ramp.Of("0B0912", "2A2142", "44366A", "6E5AA4", "A78BFF");
    public static readonly Ramp FeatherFar = Ramp.Of("08070D", "1C162C", "2E2448", "4A3C70", "6E5AA4");
    public static readonly Ramp Scarf = Ramp.Of("1C0F2A", "4C2F66", "7A4E9C", "A878CC", "D8B4F0");
    public static readonly Ramp ScarfFar = Ramp.Of("140A20", "38224C", "583A74", "7A5698", "A078C0");
    public static readonly Ramp Face = Ramp.Of("1A1626", "9A94B8", "D8D4E6", "F6F2FF", "FFFFFF");
    public static readonly Ramp Hair = Ramp.Of("07060C", "17122A", "2A2044", "58448C", "A78BFF");
    public static readonly Ramp Beak = Ramp.Of("08070D", "3A3F4F", "68708A", "A8AEC0", "FFFFFF");
    public static readonly Ramp Boot = Ramp.Of("08070D", "14121E", "262235", "4A4462", "8A92A6");
    public static readonly Ramp BootFar = Ramp.Of("08070D", "0F0E17", "1B1828", "322E46", "5A5676");
    public static readonly Ramp Claw = Ramp.Of("08070D", "5A6078", "8A92A6", "C4C6D6", "FFFFFF");
    public static readonly Ramp Silver = Ramp.Of("08070D", "4A5064", "8A92A6", "D8D4E6", "FFFFFF");

    /// <summary>The neck in the head drawing.</summary>
    public static readonly Pt NeckAt = new(20, 37);
    static readonly Dictionary<(OwlView, OwlEye, bool), Stamp> heads = Enum.GetValues<OwlView>().SelectMany(v => Enum.GetValues<OwlEye>().SelectMany(e => new[] { false, true }.Select(b => (v, e, b)))).ToDictionary(k => k, k => new Stamp(NeckAt, MakeHead(k.v, k.e, k.b)));
    public static Stamp Head(OwlView v, OwlEye e, bool open) => heads[(v, e, open)];

    // A round skull, a white heart for a face, eye paint that ran in the rain.
    static PixelCanvas MakeHead(OwlView v, OwlEye e, bool open)
    {
        var g = new Fig(44, 42); var c = g.C; double s = v == OwlView.Front ? -3.4 : 0;
        g.Add(Mat.Hair, Feather.Line, t =>
        {
            t.Shape(new Pt[] { new(6, 22), new(8, 14), new(14, 8.6), new(22, 7), new(31, 9.4), new(36.4, 16), new(37, 25), new(32.4, 32), new(24, 36), new(14, 34.5), new(8, 29) }.Select(p => p + new Pt(s, 0)).ToArray(), true).Form(Coat, 2, 3, 1);
            foreach (var (x, y) in new[] { (10, 18), (13, 13), (9, 24), (18, 10), (11, 29), (24, 9) }) { t.Stroke(Coat.Hi, new Pt(x + s, y), new Pt(x + 1 + s, y + 1)); t.Dot(new Pt(x + 1 + s, y + 2), Coat.Line); }
            if (v == OwlView.Back) for (int i = 0; i < 11; i++) { int x = 9 + i * 5 % 24, y = 14 + i * 7 % 18; t.Stroke(Coat.Hi, new Pt(x, y), new Pt(x + 1, y + 2)); t.Stroke(Coat.Dark, new Pt(x + 2, y + 1), new Pt(x + 1, y + 3)); }
        });
        if (v == OwlView.Back) return c;
        g.Add(Mat.Skin, Rgba.Hex("120E1C"), t =>
        {
            t.Shape(new Pt[] { new(25, 16), new(20, 12.4), new(13.4, 14), new(10.4, 20), new(12.4, 27), new(18.4, 32), new(25, 35), new(31, 31.6), new(35, 26), new(36, 19.4), new(33.6, 13.8), new(29.4, 12.6) }.Select(p => p + new Pt(s, 0)).ToArray(), true).Form(Face, 1, 2, 1);
            foreach (var (x, y, a, b) in new[] { (12, 24, 14, 26), (14, 28, 16, 30), (19, 31, 21, 33), (34, 24, 32, 27), (31, 29, 29, 31) }) t.Stroke(Face.Dark, new Pt(x + s, y), new Pt(a + s, b));
        });
        // dark wedge of the brow, pulled down between the eyes
        c.Poly(new Pt[] { new(19, 9), new(31, 10), new(26.6, 19), new(25, 21.4), new(23.4, 19) }.Select(p => p + new Pt(s, 0)).ToArray(), (x, y) => c.Get(x, y).A == 0 ? Rgba.Clear : x + y < 38 + s ? Coat.Mid : Coat.Dark);
        double nx = 17.6 + s, fx = v == OwlView.Front ? 32.4 + s : 31.2; double fw = v == OwlView.Front ? 1 : .82;
        Eye(c, nx, 21.8, 1, e is OwlEye.WinkNear ? OwlEye.Shut : e is OwlEye.WinkFar ? OwlEye.Sad : e, -1); Eye(c, fx, 21.8, fw, e is OwlEye.WinkFar ? OwlEye.Shut : e is OwlEye.WinkNear ? OwlEye.Sad : e == OwlEye.Dizzy ? OwlEye.Down : e, 1);
        // hooked beak
        double bx = v == OwlView.Front ? -.8 : 1.2;
        if (open) c.Poly(new Pt[] { new(23.4 + bx + s, 28), new(28.4 + bx + s, 28), new(27.4 + bx + s, 35), new(24.6 + bx + s, 34) }, Rgba.Hex("5A1838"));
        g.Add(Mat.Metal, Ink, t => { double d = open ? -1 : 0; if (v == OwlView.Front) t.Shape(new Pt[] { new(22, 24.4 + d), new(27.6, 24.4 + d), new(28, 28 + d), new(25, 33.6 + d), new(22, 28 + d) }.Select(p => p + new Pt(s, 0)).ToArray()); else t.Shape(new Pt[] { new(24.4, 24.4 + d), new(28.4, 23.4 + d), new(31, 26.4 + d), new(30.4, 31 + d), new(28.4, 33.6 + d), new(27.4, 30 + d), new(24.6, 28.4 + d) }); t.Form(Beak, 1, 1, 1); });
        return c;
    }

    // Side is -1 for the eye on the left: the lids hang down to the outside, that is the whole sadness.
    static void Eye(PixelCanvas c, double x, double y, double w, OwlEye e, int side)
    {
        Rgba paint = Rgba.Hex("171224"), run = Rgba.Hex("3A2E54"); void Dot(double a, double b, Rgba k) => c.Set((int)Math.Floor(a), (int)Math.Floor(b), k);
        c.Ellipse(new(x, y), 5.6 * w, 5.2, paint); foreach (var (dx, l) in new[] { (-2.0, 5), (1.0, 7) }) for (int i = 0; i < l; i++) Dot(x + dx * w, y + 4.4 + i, i < l - 2 ? paint : run);
        c.Line(new(x + side * 4 * w, y - 1), new(x + side * 6.6 * w, y + 1.6), paint);
        if (e == OwlEye.Shut) { for (double u = -3.4; u <= 3.4; u += .5) { Dot(x + u * w, y + 1.8 - u * u * .16, Violet); Dot(x + u * w, y + .8 - u * u * .16, Plum); } return; }
        if (e == OwlEye.Glow) { c.Ellipse(new(x, y), 4.4 * w, 4, Violet); c.Ellipse(new(x, y), 3 * w, 2.7, Moon); c.Ellipse(new(x, y), 1.8 * w, 1.6, White); return; }
        c.Ellipse(new(x, y + .2), 4.1 * w, 4.1, Deep); c.Ellipse(new(x, y + 1.4), 3.2 * w, 2.4, Violet);
        if (e == OwlEye.Dizzy) { foreach (var (a, b) in new[] { (0, 0), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -2), (1, -2), (2, -1), (2, 1) }) Dot(x + a, y + b, Ink); Dot(x - 2, y - 2, White); return; }
        double look = e == OwlEye.Down ? 1.6 : 0; c.Ellipse(new(x + .7 * w, y + .2 + look), e == OwlEye.Wide ? 1.2 : 1.9 * w, e == OwlEye.Wide ? 1.3 : 2.3, Ink); 
        if (e != OwlEye.Wide)
        {
            double low = e == OwlEye.Down ? 1.6 : .4; for (int i = -6; i <= 6; i++) for (int j = -6; j <= 6; j++) { double px = Math.Floor(x) + i, py = Math.Floor(y) + j, edge = y - 1.7 + low + side * (px + .5 - x) * .42; var k = c.Get((int)px, (int)py); if (py + .5 < edge && (k == Deep || k == Violet || k == Ink)) c.Set((int)px, (int)py, py + 1.5 >= edge ? Plum : paint); }
        }
        Dot(x - 1.4 * w, y - .6 + look * .6, White); if (w > .9) Dot(x - 2.4 * w, y - .6 + look * .6, White);
    }

    // ---- the blades, pointing right, held in the grip, edge below -------------------------------------------------
    /// <summary>From the fist to the point.</summary>
    public const double Reach = 47;
    public static readonly Stamp Quiet = MakeBlade(0), Lit = MakeBlade(1), Red = MakeBlade(2);
    // A slim black katana whose edge grows into a long feather of light.
    static Stamp MakeBlade(int mode)
    {
        var c = new PixelCanvas(68, 26); Pt pv = new(9.5, 17.5); Rgba edge = mode == 1 ? White : Moon, body = mode == 2 ? BloodHi : Violet, back = mode == 2 ? Blood : Deep, spine = Rgba.Hex("241A3C");
        for (int x = 15; x < 58; x++)
        {
            double u = (x - 15) / 42.0, mid = 17.5 - 7 * u * u, up = 2.2 * Math.Sqrt(Math.Max(0, 1 - u * .9)), low = (1.4 + 2.5 * Math.Sin(Math.PI * Math.Min(1, u * 1.15 + .08))) * (1 - Math.Pow(u, 6));
            for (int y = 0; y < 26; y++)
            {
                double d = y + .5 - mid; if (d < -up || d > low) continue; double k = d < 0 ? -d / Math.Max(.1, up) : d / Math.Max(.1, low);
                bool barb = d > 1.2 && (x + (int)(d * 1.4)) % 9 == 0 && u > .12; if (barb && k > .45) continue; // the slits between the barbs
                c.Set(x, y, d < -.8 ? spine : d < .4 ? (u > .1 ? back : spine) : k > .62 || u > .9 ? edge : mode == 1 && k > .3 ? edge : body);
            }
        }
        for (int x = 1; x < 14; x++) { double y = 17 + (x < 4 ? (4 - x) * .3 : 0); c.Set(x, (int)y - 1, x % 3 == 0 ? Mist : Raven); c.Set(x, (int)y, (x + 1) % 3 == 0 ? Moon : Night); c.Set(x, (int)y + 1, (x + 2) % 3 == 0 ? Slate : Raven); } // grip wound with guitar strings
        c.Rect(13, 14, 2, 7, Slate); c.Rect(13, 14, 1, 7, Moon); c.Set(0, 16, Slate); c.Set(0, 17, Slate);
        c.Outline(Ink); return new Stamp(pv, c);
    }
    static readonly Dictionary<char, Rgba> K = new() { ['k'] = Ink, ['w'] = White, ['m'] = Moon, ['i'] = Mist, ['s'] = Slate, ['p'] = Plum, ['P'] = Rgba.Hex("8E66A8"), ['v'] = Violet, ['r'] = Raven, ['d'] = Dusk, ['h'] = Rgba.Hex("C048B0"), ['H'] = Rgba.Hex("FF9CF0") };
    /// <summary>The little book, open towards him; the pivot is where the hand holds it.</summary>
    public static readonly Stamp Book = new(new Pt(7, 6), K,
        ".kkkkk.kkkkk..",
        "kmwwwwkmwwwwk.",
        "kmwsswkmwsswk.",
        "kmwwwwkmwwwwk.",
        "kmwssikmwsswk.",
        "kmwwwwkmwwwwk.",
        "kpppppkpppppk.",
        ".kkkkkkkkkkk..");
    public static readonly Stamp Pen = new(new Pt(1, 8), K, ".......kk", "......kvk", ".....kvwk", "....kvwk.", "...kvvk..", "..kpvk...", ".kpkk....", "kkk......", "k........");
    public static readonly Stamp Page = new(new Pt(6, 5), K, ".kkkkkkkkk..", "kwwwwwwwwmk.", "kwsssiswwmk.", ".kwwwwwwwwmk", ".kwissswiwmk", ".kwwwwwwwwmk", "..kwssiwwmk.", "..kwwwwwmk..", "...kkkkkk...");
    /// <summary>Heart in a silver ring.</summary>
    public static readonly Stamp Brooch = new(new Pt(3.5, 3), K, ".mm.mm.", "mhHmhHm", "mhhhhhm", ".mhhhm.", "..mhm..", "...m...");
}

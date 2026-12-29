using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

public enum PunkEye { Mad, Shut, Wide, Dizzy, Laugh, Tired, Pull, Side }
public enum PunkMouth { Chew, Smirk, Grin, Shout, Bite, Pant, Tongue, Oh, Teeth }

/// <summary>Punk Rat's colors and the drawings that must be exact: his head, the lid, the blades and the small things in his pockets.</summary>
public static class PunkLook
{
    public static readonly Rgba Ink = Rgba.Hex("0B0B10"), Coal = Rgba.Hex("1A1A20"), Asphalt = Rgba.Hex("2B2B34"), Iron = Rgba.Hex("3D3D46"), Slate = Rgba.Hex("5C5C6A"), FurC = Rgba.Hex("7E7E8F"), Ash = Rgba.Hex("C7C7D1"),
        Pink = Rgba.Hex("FF2E7A"), Riot = Rgba.Hex("A020F0"), RiotHi = Rgba.Hex("CE8CFF"), RiotLo = Rgba.Hex("5A1890"), Toxic = Rgba.Hex("00FF7A"), ToxicLo = Rgba.Hex("0A8A4C"), Straw = Rgba.Hex("F0E68C"), Rust = Rgba.Hex("B5532A"), RustLo = Rgba.Hex("6E3020"), White = Rgba.Hex("FFFFFF"), Bone = Rgba.Hex("FFF8E0"), Gum = Rgba.Hex("FF8CC0");
    public static readonly Ramp Fur = Ramp.Of("1C1C26", "565664", "8A8A9B", "B9B9C6", "E6E6EE");
    public static readonly Ramp FurFar = Ramp.Of("14141C", "3A3A46", "5C5C6A", "7E7E8F", "A0A0AE");
    public static readonly Ramp Pale = Ramp.Of("2B2B34", "8E8E9C", "B8B8C4", "DCDCE4", "FFFFFF");
    public static readonly Ramp Leather = Ramp.Of("07070B", "14141A", "26262F", "454552", "8A8A9B");
    public static readonly Ramp LeatherFar = Ramp.Of("07070B", "0E0E13", "1A1A20", "2B2B34", "5C5C6A");
    public static readonly Ramp Lining = Ramp.Of("1E0834", "4A1478", "8A22D8", "B44CFF", "DCA8FF");
    public static readonly Ramp Jeans = Ramp.Of("08080E", "22242F", "3B3E50", "5E6278", "8E92A8");
    public static readonly Ramp JeansFar = Ramp.Of("08080E", "17181F", "282A36", "3D4052", "5C5C6A");
    public static readonly Ramp Skin = Ramp.Of("3A1C28", "8E5662", "C98890", "EEB4B0", "FFDCD4");
    public static readonly Ramp SkinFar = Ramp.Of("2A141E", "6A3E4A", "95606A", "C08088", "E0A8A4");
    public static readonly Ramp Hair = Ramp.Of("4A0A28", "AE145C", "FF2E7A", "FF74A8", "FFC2D8");
    public static readonly Ramp Tin = Ramp.Of("0C0C12", "3D3D46", "74748A", "B4B4C2", "FFFFFF");
    public static readonly Ramp TinFar = Ramp.Of("0C0C12", "2B2B34", "565664", "8A8A9B", "C7C7D1");
    public static readonly Ramp Paper = Ramp.Of("2A0C10", "8A1E24", "D0342C", "F2684A", "FFC9A0");

    /// <summary>The neck in the head drawing.</summary>
    public static readonly Pt NeckAt = new(14, 30);
    static readonly Dictionary<(PunkEye, PunkMouth), Stamp> heads = Enum.GetValues<PunkEye>().SelectMany(e => Enum.GetValues<PunkMouth>().Select(m => (e, m))).ToDictionary(k => k, k => new Stamp(NeckAt, MakeHead(k.e, k.m)));
    public static Stamp Head(PunkEye e, PunkMouth m) => heads[(e, m)];

    // Long wedge of a skull, a big torn ear at the back, two teeth that never fit in.
    static PixelCanvas MakeHead(PunkEye e, PunkMouth m)
    {
        var g = new Fig(52, 46); var c = g.C; void Dots(Rgba q, params int[] v) { for (int i = 0; i < v.Length; i += 2) c.Set(v[i], v[i + 1], q); }
        g.Add(Mat.Skin, FurFar.Line, t => { t.Disc(new(24.5, 8.5), 4.6, 5.8, 14).Form(FurFar, 1, 1); t.C.Ellipse(new(25, 9), 2.6, 3.8, SkinFar.Dark, 14); });
        double open = m switch { PunkMouth.Shout => 6, PunkMouth.Bite => 7, PunkMouth.Tongue => 4, PunkMouth.Pant => 3.4, PunkMouth.Oh => 1.5, PunkMouth.Grin => 1.6, _ => 0 };
        if (open > 0)
        {
            // jaw hangs behind the upper teeth
            g.Add(Mat.Fur, Fur.Line, t => t.Shape(new Pt[] { new(19, 25), new(24, 31 + open * .6), new(31, 32 + open), new(37, 30 + open), new(38, 27.5 + open), new(30, 25) }, true).Form(Fur, 0, 2));
            c.Poly(new Pt[] { new(23, 25), new(26, 28.5 + open * .55), new(32, 30 + open * .9), new(36.5, 28.4 + open * .95), new(38.5, 25) }, Rgba.Hex("4A0E20")); 
            if (m is PunkMouth.Shout or PunkMouth.Bite) { c.Poly(new Pt[] { new(26, 29 + open * .4), new(31, 27 + open * .75), new(35, 28 + open * .8), new(32, 30 + open * .9) }, Rgba.Hex("D8486A")); Dots(Bone, 34, (int)(27.4 + open), 36, (int)(26.8 + open), 34, (int)(26.4 + open), 31, (int)(28 + open)); }
            if (m == PunkMouth.Grin) for (int x = 25; x < 37; x++) { c.Set(x, 26, Bone); c.Set(x, 27, x % 3 == 0 ? Slate : Bone); }
        }
        g.Add(Mat.Fur, Fur.Line, t =>
        {
            t.Shape(new Pt[] { new(5, 23), new(8, 14.5), new(15, 9.5), new(22, 9.3), new(28, 12.2), new(34.5, 16.5), new(42, 19), new(44, 21.6), new(41.5, 25), new(34, 26.2), new(27, 27.6), new(20, 31), new(11, 30) }, true);
            t.Shape(new Pt[] { new(6, 21), new(1.5, 26.5), new(5.8, 26.6), new(3, 31.5), new(9, 30), new(9.5, 34), new(15, 30) }).Form(Fur, 2, 3, 1);
            t.Paint(new Pt[] { new(30, 21), new(37, 20), new(43, 22), new(41, 25), new(33, 26.4), new(27, 26.4) }, Fur.Light); t.Paint(new Pt[] { new(29, 24.5), new(41, 23.4), new(41, 26), new(27, 27.6) }, Fur.Mid);
            t.Stroke(Fur.Dark, new(12, 24), new(11, 27)); t.Stroke(Fur.Dark, new(16, 25), new(15, 28)); t.Stroke(Fur.Dark, new(33, 17.5), new(35, 19)); t.Stroke(Fur.Dark, new(36, 18.6), new(37, 20));
        });
        // near ear: torn, held together by a pin
        g.Add(Mat.Fur, Fur.Line, t => t.Disc(new(9.6, 11.4), 7.2, 8, -18).Cut(new Pt[] { new(0, 3), new(6, 8), new(1, 10) }).Cut(new Pt[] { new(9, 1), new(10.6, 7), new(13, 2) }).Form(Fur, 1, 2, 1));
        g.Add(Mat.Skin, Rgba.Clear, t => { t.Disc(new(10.4, 12.2), 4.7, 5.6, -18).Cut(new Pt[] { new(9, 1), new(10.6, 8), new(13, 2) }).Cut(new Pt[] { new(0, 3), new(7, 8.4), new(1, 11) }).Form(Skin, 0, 2); t.C.Ellipse(new(11.6, 14), 2.4, 3, Skin.Dark, -18); });
        Dots(Straw, 3, 14, 4, 15, 5, 16, 6, 17, 7, 17, 3, 16, 4, 17, 5, 18, 8, 18); Dots(Ink, 2, 15);
        // scar right through the brow
        Dots(Skin.Light, 25, 11, 25, 12, 24, 13, 23, 20, 23, 21, 22, 22, 22, 23); Dots(Skin.Dark, 24, 11, 24, 12, 22, 21);
        void Brow() { c.Line(new(20, 13), new(30, 17), Ink); c.Line(new(20, 12), new(31, 16), Ink); c.Line(new(21, 14), new(29, 17), Ink); }
        switch (e)
        {
            case PunkEye.Mad or PunkEye.Side: c.Poly(new Pt[] { new(21, 14.5), new(31, 17.5), new(30, 21), new(25, 21.5), new(21.5, 19) }, Ink); c.Poly(new Pt[] { new(22, 15.5), new(30, 18), new(29, 20.2), new(25, 20.4), new(22.4, 18.4) }, Bone); { int x = e == PunkEye.Side ? 23 : 26; c.Rect(x, 17, 3, 3, Pink); c.Rect(x + 1, 17, 1, 3, Ink); } Brow(); break;
            case PunkEye.Shut: c.Line(new(21, 17), new(24, 19), Ink); c.Line(new(24, 19), new(30, 19), Ink); c.Line(new(22, 16), new(29, 17), Fur.Dark); break;
            case PunkEye.Wide: c.Ellipse(new(26, 16.6), 5, 5, Ink); c.Ellipse(new(26, 16.6), 4, 4, Bone); c.Rect(26, 16, 2, 2, Pink); c.Rect(27, 16, 1, 1, Ink); break;
            case PunkEye.Dizzy: c.Ellipse(new(26, 16.6), 4.8, 4.8, Ink); c.Ellipse(new(26, 16.6), 3.9, 3.9, Bone); Dots(Ink, 24, 15, 25, 14, 26, 14, 27, 15, 28, 16, 28, 17, 27, 18, 26, 18, 25, 17, 26, 16); break;
            case PunkEye.Laugh: Dots(Ink, 21, 18, 22, 17, 23, 16, 24, 15, 25, 15, 26, 15, 27, 16, 28, 17, 29, 18, 22, 18, 23, 17, 24, 16, 25, 16, 26, 16, 27, 17, 28, 18); break;
            case PunkEye.Tired: c.Ellipse(new(26, 17.4), 4.8, 3.6, Ink); c.Rect(23, 18, 7, 2, Bone); c.Rect(26, 18, 2, 2, Pink); c.Rect(22, 15, 8, 2, Fur.Dark); c.Line(new(21, 17), new(31, 17), Ink); c.Line(new(20, 14), new(25, 12), Ink); Dots(Fur.Dark, 24, 22, 25, 22, 26, 22, 27, 22, 28, 22); break;
            case PunkEye.Pull: c.Ellipse(new(26, 18), 4.6, 6, Ink); c.Ellipse(new(26, 17), 3.6, 4, Bone); c.Ellipse(new(26, 21.4), 3.4, 2, Rgba.Hex("E8506E")); c.Rect(27, 16, 2, 2, Pink); c.Rect(27, 16, 1, 1, Ink); break;
        }
        g.Add(Mat.Skin, Ink, t => t.Disc(new(43.4, 20.4), 2.6, 2.3).Form(Skin, 1, 1)); Dots(Ink, 44, 21); Dots(White, 42, 19);
        // mouth
        if (m is PunkMouth.Chew or PunkMouth.Smirk or PunkMouth.Teeth) { c.Line(new(39, 25), new(30, 26), Ink); c.Line(new(30, 26), new(25, 26), Ink); if (m != PunkMouth.Chew) Dots(Ink, 24, 25, 23, 24, 23, 23); if (m == PunkMouth.Teeth) { for (int x = 26; x < 38; x++) { c.Set(x, 25, Bone); c.Set(x, 26, x % 2 == 0 ? Slate : Bone); c.Set(x, 27, Ink); c.Set(x, 24, Ink); } } }
        if (m == PunkMouth.Chew) { c.Ellipse(new(28, 27.6), 3, 2, Fur.Light); c.Line(new(25, 29), new(31, 29), Fur.Dark); }
        if (m is PunkMouth.Tongue or PunkMouth.Pant) g.Add(Mat.Skin, Ink, t => { double l = m == PunkMouth.Tongue ? 11 : 8; t.Ribbon(new Pt[] { new(31, 27 + open * .5), new(36, 29 + open * .5), new(37.5, 31 + l * .6), new(36.5, 32 + l) }, 2.4, 2.8, 2.8, 2.2).Form(Ramp.Of("5A1028", "C03A64", "F0688E", "FF9CB4", "FFD0DC"), 1, 1); t.Stroke(Rgba.Hex("C03A64"), new(36, 31), new(36.5, 29 + l)); });
        if (m == PunkMouth.Oh) { c.Ellipse(new(37, 27), 2.6, 2.6, Ink); c.Ellipse(new(37, 27.2), 1.3, 1.4, Rgba.Hex("8A2040")); }
        g.Add(Mat.Metal, Ink, t => { t.Shape(new Pt[] { new(36, 24), new(41, 24), new(40.6, 29.6), new(36.4, 29.6) }); t.C.Poly(new Pt[] { new(36, 24), new(41, 24), new(40.6, 29.6), new(36.4, 29.6) }, Bone); }); c.Line(new(38, 25), new(38, 29), Slate); c.Line(new(36, 24), new(41, 23), Fur.Dark);
        return c;
    }

    // ---- the lid --------------------------------------------------------------------------------------------
    /// <summary>Dented trash-can lid seen from outside. squash 1 is full face, turn rolls the painted A, tilt leans the ellipse. spikes stand all around the rim.</summary>
    public static PixelCanvas Lid(double r, double squash, double tilt, double turn, bool spikes = true, bool bright = false)
    {
        int s = (int)Math.Ceiling(r + 8) * 2; var c = new PixelCanvas(s, s); Pt m = new(s / 2.0, s / 2.0); squash = Math.Max(.16, squash); Pt E(double deg, double q) { Pt p = Dir(deg, q); return m + new Pt(p.X * squash, p.Y).Rotate(tilt); }
        if (spikes) for (int i = 0; i < 8; i++) { double a = turn + i * 45 + 22; var t = new[] { E(a - 11, r - 1), E(a, r + r * .42), E(a + 11, r - 1) }; c.Poly(t.Select(p => m + (p - m) * 1.0).ToArray(), Ash); c.Line(E(a + 4, r), E(a, r + r * .4), FurC); c.Line(E(a - 4, r), E(a, r + r * .4), White); }
        for (int y = 0; y < s; y++) for (int x = 0; x < s; x++)
        {
            Pt q = (new Pt(x + .5, y + .5) - m).Rotate(-tilt); double u = q.X / squash / r, v = q.Y / r, d = Math.Sqrt(u * u + v * v); if (d > 1) continue;
            double light = -(u + v) * .5; Rgba k = d > .86 ? (light > -.15 ? White : light > -.45 ? Ash : FurC) : d > .76 ? Iron : light > .34 ? Rgba.Hex("6E6E80") : light > -.2 ? Rgba.Hex("484856") : Rgba.Hex("34343E");
            Pt w = new Pt(u, v).Rotate(-turn); double dent = Math.Sqrt(Math.Pow(w.X - .42, 2) + Math.Pow(w.Y + .4, 2)); if (d < .76 && dent is < .2 and > .1) k = FurC; if (d < .76 && w.X < -.38 && w.Y > .25) k = Rgba.Lerp(k, Rust, .6);
            // the circled A, painted by hand: it does not quite close and it drips
            double q0 = .5 / r, fat = Math.Max(.06, q0 * 1.25), ring = Math.Abs(d - .58), a = Math.Atan2(w.Y, w.X) * 57.3; bool A = Seg(w, -.4, .7, .02, -.74) < fat || Seg(w, .02, -.74, .42, .72) < fat || Seg(w, -.44, .2, .46, .12) < fat * .9; if (d < .8 && A) k = Rgba.Hex("E2B0FF"); else if (ring < fat && !(a > -74 && a < -60)) k = bright ? RiotHi : Riot;
            c.Set(x, y, k);
        }
        c.Outline(Ink); return c;
    }
    static double Seg(Pt p, double x0, double y0, double x1, double y1) { Pt a = new(x0, y0), d = new Pt(x1, y1) - a, v = p - a; double t = Math.Clamp((v.X * d.X + v.Y * d.Y) / (d.X * d.X + d.Y * d.Y), 0, 1); return (v - d * t).Length; }

    // ---- blades and small things, all pointing right, pivot in the grip ----------------------------------------------
    static readonly Dictionary<char, Rgba> K = new() { ['k'] = Ink, ['w'] = White, ['a'] = Ash, ['f'] = FurC, ['s'] = Slate, ['i'] = Iron, ['r'] = Rust, ['R'] = Rgba.Hex("D8763C"), ['l'] = RustLo, ['p'] = Riot, ['P'] = RiotHi, ['m'] = Pink, ['y'] = Straw, ['g'] = Rgba.Hex("F2B134"), ['G'] = Rgba.Hex("FFD873"), ['o'] = Rgba.Hex("E2622B"), ['t'] = Rgba.Hex("35B5A2"), ['c'] = Coal, ['d'] = Rgba.Hex("18C870"), ['D'] = Rgba.Hex("0A7A48") };
    /// <summary>Short katana: notched edge, rust eating up from the guard, tape on the grip.</summary>
    public static readonly Stamp Katana = new(new Pt(6.5, 5.5), K,
        "...........kk..............................",
        "..........kgyk.............................",
        ".kkkkkkkkkkgkkkkkkkkkkkkkkkkkkkkkkkkkkk....",
        "kppiPpiiPpkykrrlrRrrlssrsssfsssssfssssskk..",
        "kpiipPiipPkgkRrrRrraffraaffaaaaaffaaaaaawkk",
        "kippiipppikykrRaRaaaaraaaawwwaaawwwwaawwwwk",
        ".kkkkkkkkkkgkaaakaaaakkaaaaakaaaaaakkawwkk.",
        "..........kgyk.kk.kkk..kkkkk.kkkkkk..kkk...",
        "...........kk..............................");
    public static readonly Stamp Switch = new(new Pt(4.5, 3.5), K,
        "...........kk..........",
        ".kkkkkkkkkkkgkkkkkkk...",
        "kpipipippikgwwwwwwwwkk.",
        "kiypiipyiikgwwwaaaaaawk",
        "kpipipippikgaafffffkkk.",
        ".kkkkkkkkkkkgkkkkkk....",
        "...........kk..........");
    public static readonly Stamp Flask = new(new Pt(4, 5), K, "..kkkk...", "..kmmk...", "...kgk...", "..kGgok..", "..kggok..", "...kmk...", "..kGgok..", ".kGwggok.", ".kGgtgok.", ".kggggok.", "..kooomk.", "...kkkk..");
    /// <summary>One cracker with a stub of fuse, standing up.</summary>
    public static readonly Stamp Cracker = new(new Pt(3.5, 8), K, "...y...", "..y....", "..ky...", ".kkkkk.", "kydddDk", "kdwddDk", "kdwddDk", "kyyyyyk", "kdwddDk", "kdwddDk", "kydddDk", ".kkkkk.");
}

using ForgeCore;
namespace CharacterForge;

/// <summary>
/// The sword in Funky's hand. The picture is 54x19 with the gripping hand at (HandX, HandY); the game turns an eight times larger copy of it with
/// nearest sampling, exactly like Stamp.Turned, and puts the outline around the turned shape. What is written here must stay the same as in KatanaBlade.shader.
/// </summary>
public static partial class FunkyKatanas
{
    public const int SmallW = 54, SmallH = 19, HandX = 11, HandY = 9, Guard = 5, Reach = 41, Fine = 8;
    /// <summary>Where the painted sword of the sheets ends.</summary>
    const double OldReach = 33, Longer = Reach + 1 - OldReach;

    /// <summary>First column (pixels from the hand), colours, rows. Drawn by hand at this size: the shape has to say whose sword it is.</summary>
    static readonly Dictionary<string, (int from, string colors, string[] rows)> Guards = new()
    {
        ["funky"] = (3, "L=FFE98A M=F0B030 D=A8641A", new[] { ".L.", "LMD", "LMD", "LMD", "LMD", "LMD", "LMD", "LMD", ".D." }),
        ["goat"] = (2, "H=B4B0C2 M=726E82 D=3C3848", new[] { "..HHH.", ".HMMMH", "HM...H", "HM..HH", ".MD...", ".MD...", ".MD...", ".MD...", ".MD...", "HM..HH", "HM...H", ".HMMMH", "..HHH." }),
        ["hawk"] = (1, "W=E4FCFF B=4A9CF0 b=2456B8 P=FF5AC8", new[] { "......WW", "....WWB.", "...WWB..", "..WWBb..", "..WBb...", "..WPPb..", "..WPPBb.", "..WPPb..", "...bBW..", "..bBWW..", "..BWW...", ".BWW....", "WW......" }),
        ["crow"] = (3, "R=B87850 r=70442F s=ECE6D8", new[] { ".Rr", "RRr", "Rsr", "Rr.", "RRr", "Rrr", "Rsr", "RRr", "r.." }),
        ["dub"] = (2, "T=2CDCB4 t=0E7C70 Y=FFE066 V=6A40F0", new[] { "..TT.", ".YVTt", "TTTTt", "YVTt.", "TTTt.", "YVTt.", "TTTt.", "YVTt.", "TTTt.", "YVTt.", "TTTTt", ".YVTt", "..TT." }),
        ["rap"] = (3, "L=FFE98A M=F0B030 D=9A6414", new[] { ".LM.", "LMMD", "LMDD", "LM.D", "LMMD", "LM.D", "LMDD", "LMMD", ".MD." }),
        ["punk"] = (2, "S=F4F6FC G=A6AAB8 g=5E606C", new[] { "S...S", ".G.G.", ".SGg.", "..Gg.", "..GgS", "..Gg.", "..GgS", "..Gg.", ".SGg.", ".G.G.", "S...S" }),
        ["owl"] = (2, "L=F4F2FF M=A8A4D4", new[] { "....LL", "...LM.", "..LM..", ".LLM..", ".LM...", "LLM...", "LLM...", "LLM...", ".LM...", ".LLM..", "..LM..", "...LM.", "....LL" }),
        ["pop"] = (1, "P=FF7ABC p=D83A8C W=FFE0F0", new[] { "..WPW..", ".WPPPW.", "WPPWPPp", ".pPPWPp", "..pPPp.", "...Wp..", "...Wp..", "...Wp..", "..pPPp.", ".pPPWPp", "WPPWPPp", ".pPPPp.", "..pPp.." }),
        ["mantis"] = (3, "L=FFF6D0 G=4CB85A D=D09A2C", new[] { ".L.", "LLD", "LGD", "LGD", "LGD", "LGD", "LGD", "LDD", ".D." })
    };
    /// <summary>Hangs from the butt: a tassel, a feather, a chain, a heart.</summary>
    static readonly Dictionary<string, (string color, (int x, int y)[] at)> Charms = new()
    {
        ["funky"] = ("1FC8B8", new[] { (0, 2), (0, 3), (-1, 4), (0, 4), (-1, 5), (0, 5) }), ["crow"] = ("8A5D42", new[] { (0, -2), (0, -3), (1, -3), (1, -4), (2, -5) }), ["punk"] = ("C8CAD4", new[] { (0, 2), (0, 4), (0, 6) }), ["owl"] = ("B49CFF", new[] { (0, 2), (-1, 3), (1, 3), (-1, 4), (0, 4), (1, 4), (0, 5) })
    };
    static readonly Dictionary<string, string> Butts = new() { ["funky"] = "FFD25A", ["goat"] = "8C8798", ["hawk"] = "D8FAFF", ["crow"] = "A06A48", ["dub"] = "FFD25A", ["rap"] = "FFD25A", ["punk"] = "9A9DA9", ["owl"] = "E8E6F8", ["pop"] = "FF6EB4", ["mantis"] = "F2C64C" };

    /// <summary>Three rows: a dark back, the body that names the owner, one bright line that cuts. Row 2 is the edge.</summary>
    static Rgba Steel(string key, int x, double u, int row)
    {
        switch (key)
        {
            case "funky": return row == 2 ? H("FFFFFF") : row == 0 ? H("546C90") : x % 9 < 5 ? H("B4D0EC") : H("8FB0D4");
            case "goat": return row == 2 ? H(x % 11 is 4 or 5 ? "FFE08A" : "FF9A1C") : row == 0 ? H("646072") : x % 11 == 5 ? H("E8600F") : H("211E27");
            case "hawk": return row == 2 ? H("E4FDFF") : row == 0 ? H("2C86E4") : Along(u, "FF4FC0", "FF6ED0", "FFA8E6", "FFFFFF");
            case "crow": return row == 2 ? H(x % 13 == 6 ? "8C8478" : "F2EEE2") : row == 0 ? H("3E241C") : x % 10 is 3 or 4 ? H("B4703E") : x % 10 == 8 ? H("9C968A") : H("7C4C34");
            case "dub": return row == 2 ? u > .7 ? H("D8C4FF") : H("D4FCFF") : row == 0 ? Along(u, "07424A", "0B5A74", "14348C", "32178C") : x % 7 == 3 ? H("FFE87A") : Along(u, "12908C", "20C0D0", "2A78F0", "6A3CF0");
            case "rap": return row == 2 ? H(x % 8 < 2 ? "FFFBD8" : "FFD75A") : row == 0 ? H("164C2C") : x % 8 == 5 ? H("8AE08C") : H("2F8C4E");
            case "punk": return row == 2 ? H("A8FF3C") : row == 0 ? H("4A4C58") : x % 12 is 4 or 5 or 6 ? H("A83CE0") : x % 12 is 9 or 10 ? H("6BD91C") : H("9A9DA9");
            case "owl": return row == 2 ? H(x % 6 == 5 ? "6A48C8" : "A884FF") : row == 0 ? H(x % 4 == 1 ? "4A3F70" : "231C38") : u < .75 && x % 6 < 4 ? H("3A3258") : H("120E1C");
            case "pop": return row == 2 ? H("FFFFFF") : row == 0 ? H("B0145E") : (x % 13) switch { 6 => H("FFE66A"), 7 => H("9AF2FF"), 8 => H("B27BFF"), _ => H("FF5AAC") };
            default: return row == 2 ? H("FFFFFF") : row == 0 ? H("E0A832") : H(x % 9 is 3 or 4 ? "E6DCF4" : "F6F2EE");
        }
    }
    /// <summary>Unknown arcade technology, folded into the steel: a line of segments in the blade that lights up in steps towards the tip.</summary>
    public const int Segment = 4, Segments = 9; public const byte Wire = 254;
    /// <summary>The same nine lights, built by ten masters from ten regions: where on the blade a light sits.</summary>
    /// <param name="u">Pixels from the guard.</param><param name="row">0 back, 1 body, 2 edge.</param>
    static bool Shape(string key, int u, int row)
    {
        int at = u % Segment, n = u / Segment; switch (key)
        {
            case "funky": return row == (u % 8 is 0 or 1 or 2 or 7 ? 1 : 0) && at != 3;                       // a wave
            case "goat": return row == 1 && at is 1 or 2;                                         // rivets
            case "crow": return row == 1 && at != 0 && n != 5;                                                // one has burnt out for good
            case "dub": return row == 1 && at is 1 or 2 || row == 0 && at == 2;                   // eyes
            case "rap": return row == 1 && at == 3 || row == 0 && at == 3 || row == 1 && at == 2;             // joints of a stalk
            case "punk": return row == 1 && at < new[] { 4, 1, 2, 3, 2, 1, 3, 1, 2, 2 }[n];                   // patched together
            case "owl": return row == 1 && (n % 2 == 0 ? at is 1 or 2 : at == 2);                             // dots of ink
            case "pop": return row == (at is 1 or 2 ? 1 : 0) && at != 0;                                      // facets
            case "mantis": return row == 1;                                                                   // one flawless line
            default: return row == 1 && at != 0;                                                              // exact bars
        }
    }
    static double Lit(int segment, double heat, double time, double power)
    {
        if (segment >= power * Segments) return 0; int run = (int)Math.Floor(time * (7 + heat * 17)) % (heat > .3 ? 12 : 20) - segment; // the light that runs to the tip, with two steps of tail
        return Math.Max(run == 0 ? 1 : run == 1 ? .7 : run == 2 ? .45 : .25, heat > .3 ? .55 : 0);
    }
    /// <summary>Distance from the hand in the picture, before the blade was shortened by the view.</summary>
    static double Along(double x, double tip) => x > Guard + 3 ? Guard + 3 + (x - Guard - 3) * (Reach - Guard - 2) / Math.Max(1, tip - Guard - 3) : x;
    static int SegmentAt(double s) => Math.Clamp(((int)Math.Floor(s) - Guard) / Segment, 0, Segments - 1);
    /// <summary>The curve: first row and rows at this distance from the hand. Straight at the guard, a slight belly, and a long point that lifts.</summary>
    static (int top, int rows) Curve(int s) => s < 13 ? (-1, 3) : s < 29 ? (0, 3) : s < 34 ? (0, 2) : s < 37 ? (-1, 2) : s < 39 ? (-1, 1) : (-2, 1);
    public static PixelCanvas Small(string key)
    {
        var c = new PixelCanvas(SmallW, SmallH); void Put(int s, int r, Rgba q) => c.Set(HandX + s, HandY + r, q);
        if (Charms.TryGetValue(key, out var charm)) foreach (var (x, y) in charm.at) Put(x - 9, y, H(charm.color));
        for (int s = -8; s < 3; s++) for (int r = -1; r <= 1; r++) Put(s, r, Wrap(key, s + 8, r + 1, 3)); for (int r = -1; r <= 1; r++) Put(-9, r, H(Butts[key]));
        for (int s = Guard; s <= Reach; s++) { var (top, n) = Curve(s); for (int r = 0; r < n; r++) { int row = r + 3 - n; bool wire = s > Guard + 1 && Shape(key, s - Guard, row); var q = Steel(key, s - Guard, (s - Guard) / (double)(Reach - Guard), row); Put(s, top + r, wire ? Rgba.Lerp(q, H(Wires[key]), .1).WithAlpha(Wire) : row == 1 && s > Guard + 1 && key is not ("rap" or "mantis" or "funky") ? Rgba.Lerp(q, H(Glows[key].line), .6) : q); } }
        var (from, colors, rows) = Guards[key]; var map = colors.Split(' ').ToDictionary(q => q[0], q => H(q[2..])); for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (rows[y][x] != '.') Put(from + x, y - rows.Length / 2, map[rows[y][x]]);
        return c;
    }
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, PixelCanvas> fine = new();
    /// <summary>Eight times larger with Scale2x, so that it stays clean when it is turned.</summary>
    public static PixelCanvas Big(string key) => fine.GetOrAdd(key, k => Stamp.S2(Stamp.S2(Stamp.S2(Small(k)))));

    // ---- marks: what the game must know about every pixel, kept in the last steps of its opacity (255, 254, 253 look the same)
    public const byte Free = 255, Before = 254, Old = 253;
    /// <summary>Before: lies in front of the sword. Old: belongs to the painted sword, the game covers it. Everything else may lie under a sword.</summary>
    public static void Mark(Fig f, Fig bare)
    {
        if (f.Swords.Count == 0) return; var held = f.Swords[^1]; int sword = held.Order, w = f.W; var ink = new bool[f.Order.Length];
        for (int i = 0; i < f.Order.Length; i++)
        {
            var p = f.C.Px[i]; if (p.A != 255) continue; int o = f.Order[i]; ink[i] = o == 0;
            // the tail winds around the grip only: further away the blade hangs in front of it
            bool tail = o > sword && o <= held.Tail && (new Pt(i % w + .5, i / w + .5) - held.At - Geo.Dir(held.Angle, -2)).Length > 6;
            // at rest the guard sits outside the sash, only hands and arms lie over it
            Pt near = (new Pt(i % w + .5, i / w + .5) - held.At).Rotate(-held.Angle); bool sash = held.Blade <= 0 && o > sword && near.X is > 0 and < 11 && Math.Abs(near.Y) < 8.5 && f.M[i] is not (Mat.Fur or Mat.Skin);
            f.C.Px[i] = p.WithAlpha(o > sword && !tail && !sash ? Before : o == sword || bare.C.Px[i].A == 0 && !tail && !sash ? Old : Free);
        }
        // the outline around the figure belongs to whoever it surrounds
        for (int i = 0; i < ink.Length; i++) if (ink[i] && f.C.Px[i].A == Free) foreach (int d in new[] { -1, 1, -w, w }) if (i + d >= 0 && i + d < ink.Length && !ink[i + d] && f.C.Px[i + d].A == Before) f.C.Px[i] = f.C.Px[i].WithAlpha(Before);
    }
    /// <summary>The hand to a quarter of a pixel, like the table for the game.</summary>
    static Pt Hand(Held s) => new(Math.Round(s.At.X * 4) / 4, Math.Round(s.At.Y * 4) / 4);
    /// <summary>A pixel of the frame, seen from the hand: X along the blade, Y towards the edge.</summary>
    static Pt Seen(Held s, int x, int y) { Pt q = (new Pt(x + .5, y + .5) - Hand(s)).Rotate(-s.Angle); return s.Mirrored ? q with { Y = -q.Y } : q; }
    static double TipOf(Held s) => OldReach * s.Blade + Longer * Math.Min(1, s.Blade * 1.2);
    /// <summary>Colour of the sword at a pixel of the frame, clear where it is not.</summary>
    static Rgba At(string key, Held s, int x, int y)
    {
        Pt q = Seen(s, x, y); if (s.Blade <= 0) { q = q with { X = q.X + 1 }; if (q.X > Guard + 3 || q.X > Guard && Math.Abs(q.Y) < 2) return Rgba.Clear; }
        else if (q.X > Guard + 3) q = q with { X = Along(q.X, TipOf(s)) };
        return Big(key).Get((int)Math.Floor((q.X + HandX) * Fine), (int)Math.Floor((q.Y + HandY + .5 - .25) * Fine));
    }
    /// <summary>Colour of the segments.</summary>
    public static readonly Dictionary<string, string> Wires = new() { ["funky"] = "FFC83C", ["goat"] = "FFF0B0", ["hawk"] = "FF62D0", ["crow"] = "FFB458", ["dub"] = "D8FF6A", ["rap"] = "FFF2A8", ["punk"] = "C858FF", ["owl"] = "C4A4FF", ["pop"] = "9AF2FF", ["mantis"] = "3CC45E" };
    public static readonly Dictionary<string, (string near, string far, string line)> Glows = new()
    {
        ["funky"] = ("FFC83C", "D8781E", "1C1420"), ["goat"] = ("FF7A14", "C43C08", "140E12"), ["hawk"] = ("38D8FF", "3468F0", "0C1838"), ["crow"] = ("E8A85C", "8A5028", "1A100E"), ["dub"] = ("28D8F0", "5A3CF0", "0A1230"), ["rap"] = ("FFD048", "58A834", "0C1C14"), ["punk"] = ("8CFF28", "9A3CE0", "14121C"), ["owl"] = ("9A6CFF", "5A34C8", "1C1434"), ["pop"] = ("FF6CC0", "B050F0", "34102C"), ["mantis"] = ("FFF0C0", "F0C050", "3A2810")
    };
    /// <summary>How restless the light is and how fast it runs along the blade.</summary>
    static readonly Dictionary<string, (double wild, double speed)> Lights = new()
    {
        ["funky"] = (.3, 7), ["goat"] = (.7, 11), ["hawk"] = (0, 0), ["crow"] = (.7, 5), ["dub"] = (.5, 9), ["rap"] = (.2, 4), ["punk"] = (.8, 13), ["owl"] = (.5, 3), ["pop"] = (.4, 8), ["mantis"] = (0, 0)
    };
    /// <summary>Added light at a place beside the blade, 0 to 1: strongest at the edge, gone after two or three pixels, nothing beyond the point. During a slash it trails behind the back.</summary>
    static double Halo(string key, Pt q, double tip, double heat, double time)
    {
        if (q.X < Guard + 2 || q.X > tip - 1) return 0; var l = Lights[key]; var (top, rows) = Curve((int)Math.Floor(Along(q.X, tip)));
        double mid = top + rows / 2.0 - .5, d = Math.Max(0, Math.Abs(q.Y - mid) - rows / 2.0 - .6); bool edge = q.Y > mid;
        double thin = Math.Min(1, (tip - q.X) / 14) * Math.Min(1, (q.X - Guard) / 4), run = .5 + .5 * Math.Sin(q.X * .9 - time * l.speed) * Math.Cos(q.X * .37 + time * l.speed * .6);
        double reach = (edge ? 2.6 + heat * .4 : 1.4 + heat * 2.2) * thin * (1 - l.wild * .45 * run); if (d >= reach) return 0;
        double a = Math.Pow(1 - d / reach, 1.3) * (edge ? .5 + heat * .35 : .22 + heat * .3); return Math.Round(a * (.4 + .6 * Lit(SegmentAt(Along(q.X, tip)), heat, time, 1)) * 5) / 5;
    }
    /// <summary>Half added, half laid over: it shines on dark ground and keeps its colour on bright ground.</summary>
    static Rgba Plus(Rgba b, Rgba g, double a) { double k = 1 - a * .55; return new((byte)Math.Min(255, b.R * k + g.R * a), (byte)Math.Min(255, b.G * k + g.G * a), (byte)Math.Min(255, b.B * k + g.B * a)); }
    /// <summary>One frame as the game shows it.</summary>
    /// <param name="heat">0 at rest, 1 while a slash is active.</param>
    public static PixelCanvas Show(Fig f, string key, Rgba ground, double heat, double time)
    {
        var o = new PixelCanvas(f.W, f.H); for (int i = 0; i < o.Px.Length; i++) o.Px[i] = f.C.Px[i].A >= Old ? f.C.Px[i].WithAlpha(255) : f.C.Px[i].A > 0 ? Rgba.Lerp(ground, f.C.Px[i].WithAlpha(255), f.C.Px[i].A / 255.0) : ground;
        if (f.Swords.Count == 0) return o; if (Environment.GetEnvironmentVariable("RAW") != null) { for (int i = 0; i < o.Px.Length; i++) if (f.C.Px[i].A == Old) o.Px[i] = Rgba.Lerp(o.Px[i], H("00FF00"), .5); return o; } var s = f.Swords[^1]; double tip = TipOf(s); Rgba near = H(Glows[key].near), far = H(Glows[key].far), line = H(Glows[key].line); LastStray = 0;
        for (int y = 0; y < f.H; y++) for (int x = 0; x < f.W; x++)
        {
            int i = y * f.W + x; byte mark = f.C.Px[i].A; if (mark == Before) continue; var c = At(key, s, x, y);
            if (c.A > 0)
            {
                double at = Along(Seen(s, x, y).X, tip); if (c.A == Wire) c = Rgba.Lerp(c, H(Wires[key]), Lit(SegmentAt(at), heat, time, 1));
                if (s.Blade > 0 && at > Guard && (int)Math.Floor(at) == Guard + (int)Math.Floor(time * (24 + heat * 60)) % 90) c = Rgba.Lerp(c, Rgba.Hex("FFFFFF"), .45); // the scan line
                o.Px[i] = c.WithAlpha(255); continue;
            }
            bool rim = At(key, s, x - 1, y).A > 0 || At(key, s, x + 1, y).A > 0 || At(key, s, x, y - 1).A > 0 || At(key, s, x, y + 1).A > 0; if (rim || mark == Old) { if (!rim) LastStray++; o.Px[i] = line; continue; }
            Pt q = Seen(s, x, y); double a;
            if (s.Blade <= 0)
            {
                // the blade shines through the sheath, and a light runs down it
                a = mark == Free && q.X > 6 && q.X < 40 && Math.Abs(q.Y - 1.2 * Math.Sin(Math.PI * (q.X - 3) / 36)) < 1.3 ? Math.Abs((q.X - time * 30) % 60) < 4 ? .85 : .4 : 0;
                // and the edge of the guard hums
                if (a == 0 && Math.Abs(q.Y) > 3 && q.X > -1 && q.X < 8 && (At(key, s, x - 2, y).A > 0 || At(key, s, x + 2, y).A > 0 || At(key, s, x, y - 2).A > 0 || At(key, s, x, y + 2).A > 0)) a = .4; if (a > 0) o.Px[i] = Plus(o.Px[i], near, a); continue;
            }
            a = Halo(key, q, tip, heat, time); if (a > 0) o.Px[i] = Plus(o.Px[i], a > .34 ? near : far, a);
        }
        return o;
    }
    /// <summary>Pixels of the painted sword that the last picture could not cover.</summary>
    public static int LastStray;
    public static void Strays()
    {
        foreach (var (n, i) in new[] { ("remix_dumpster_dive", 6), ("remix_dumpster_dive", 3), ("cyclone", 6) }) { var f = FunkyClips.All(FunkyLook.Classic).First(c => c.Name == n).Frames[i]; var s = f.Swords[^1]; Console.WriteLine($"{n} {i}: {s} count {f.Swords.Count}"); foreach (double d in new[] { 6.0, 15, 25 }) { int x = (int)(s.At + Geo.Dir(s.Angle, d)).X; Console.WriteLine("  x " + x + ": " + string.Join(" ", Enumerable.Range((int)s.At.Y - 8, 18).Select(y => $"{y}:{f.Order[y * f.W + x]}/{f.C.Px[y * f.W + x].A}"))); } }
        int all = 0, frames = 0; var worst = new List<(int, string)>(); foreach (var c in FunkyClips.All(FunkyLook.Classic)) for (int i = 0; i < c.Frames.Count; i++) { if (c.Frames[i].Swords.Count == 0) continue; Show(c.Frames[i], "funky", Ink, 0, 0); all += LastStray; frames++; worst.Add((LastStray, $"{c.Name} {i} blade {c.Frames[i].Swords[^1].Blade:0.00} angle {c.Frames[i].Swords[^1].Angle:0}")); }
        Console.WriteLine($"{all} stray pixels in {frames} frames"); foreach (var w in worst.OrderByDescending(w => w.Item1).Take(12)) Console.WriteLine($"  {w.Item1} {w.Item2}");
    }

    /// <summary>The sheet for the lead: every katana in the same few poses, two blocks of five. A pose is clip:frame:heat:left:top.</summary>
    public static void Contact(string file, string[] which, string[] keys, string[] grounds, int k, int cw = 104, int ch = 100)
    {
        var clips = FunkyClips.All(FunkyLook.Classic).ToList(); int blocks = keys.Length > 5 ? 2 : 1, rows = (keys.Length + blocks - 1) / blocks, wide = which.Length * grounds.Length * cw; var o = new PixelCanvas(blocks * wide + (blocks - 1) * 12, rows * ch); o.Fill(H(grounds[0]));
        for (int n = 0; n < keys.Length; n++) for (int g = 0; g < grounds.Length; g++) for (int i = 0; i < which.Length; i++)
        {
            var ground = H(grounds[g]); var t = which[i].Split(':'); var f = clips.First(c => c.Name == t[0]).Frames[int.Parse(t[1])]; int seed = Array.IndexOf(Keys, keys[n]); var c = Show(f, keys[n], ground, double.Parse(t[2]), seed * .7 + i); int ox = int.Parse(t[3]), oy = int.Parse(t[4]);
            if (f.Swords.Count > 0) { var s = f.Swords[^1]; var strip = MoteStrip(keys[n]); var rnd = new Random(seed * 7 + i); int many = s.Blade <= 0 ? 1 : t[2] == "0" ? 2 : 4; for (int q = 0; q < many; q++) { Pt at = s.At + Geo.Dir(s.Angle, s.Blade <= 0 ? 2 : 10 + rnd.Next(28)) + new Pt(rnd.Next(-3, 4), rnd.Next(2) * 14 - 7 + rnd.Next(-2, 3)); int frame = rnd.Next(2) * 4 + rnd.Next(3); for (int y = 0; y < MoteCell; y++) for (int x = 0; x < MoteCell; x++) { var p = strip.Get(frame * MoteCell + x, y); if (p.A > 0) c.Set((int)at.X - 5 + x, (int)at.Y - 5 + y, p); } } }
            for (int y = 0; y < ch; y++) for (int x = 0; x < cw; x++) { var p = c.Get(x + ox, y + oy); o.Px[(n % rows * ch + y) * o.Width + n / rows * (wide + 12) + (g * which.Length + i) * cw + x] = p.A > 0 ? p.WithAlpha(255) : ground; }
        }
        o.Upscale(k).SavePng(file);
    }
    public static void LookSmall(string file)
    {
        var small = new PixelCanvas(56 * 5, 21 * 2); small.Fill(H("3A3F55")); for (int i = 0; i < 10; i++) { var c = new PixelCanvas(56, 21); c.Blit(Small(Keys[i]), 1, 1); c.Outline(H(Glows[Keys[i]].line)); small.Blit(c, i % 5 * 56, i / 5 * 21); } small.Upscale(8).SavePng(file);
    }
}

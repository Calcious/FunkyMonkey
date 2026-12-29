using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rap;
using static EnvironmentForge.PassageTunnels;
namespace EnvironmentForge;

/// <summary>Two rides to the right on the roof of the Night Express, the way its scenery scrolls: out of the dojo into the tunnel, and off the rails into the old terminal.</summary>
public static class PassageTunnelsRap
{
    [System.Runtime.CompilerServices.ModuleInitializer] internal static void Register() { Passages.Add("rap_board", Board); Passages.Add("rap_crash", Crash); }
    static readonly Rgba[] Glaze = Ramp("0B0E12 151B20 222C32 33424A 48605F 688680 90AAA0 C4D4C4");
    static readonly Rgba[] Stone = Ramp("0B0A0C 151418 232227 353338 4C484A 6A6462 91877C C2B49C");
    static int Y(double w) => Location.Y(w);
    const int Bay = 240, Top = PassageTunnels.Deck;
    static void Put(PixelCanvas c, int x, int y, Rgba q) => Rust.Put(c, x, y, q);

    /// <summary>Ledge along the track, rail and ballast below it. Runs without a break.</summary>
    static void Track(PixelCanvas c, Rgba lip, Rgba low, Rgba[] m, double tone)
    {
        int f = Y(0); c.Rect(0, f - 3, c.Width, 3, Ink); c.Shade(0, f, c.Width - 1, 415, (px, y) =>
        {
            int x = px % W, d = y - f; if (d == 0) return lip; if (d == 1) return low; if (d < 24) return x % 120 == 0 ? m[0] : x % 120 == 1 ? m[4] : d < 5 ? m[3] : d is 14 or 15 ? m[1] : Pick(m, tone - d * .006, x, y, .4); if (d < 27) return Ink; if (d is > 40 and < 46) return d == 41 ? Steel[6] : d == 42 ? Steel[4] : Steel[2]; if (d is 46 or 47) return Ink;
            if (d is > 47 and < 55 && x % 48 < 28) return d == 48 ? Wood[3] : Wood[1]; return Pick(m, .13 + (Noise(x / 24.0, d / 6.0, 5, W / 24) - .5) * .14, x, y, .5);
        });
    }
    static void Lamp(PixelCanvas c, int x, int y, Rgba light, double rx, double k)
    {
        Glow(c, x, y + 16, rx, rx * .9, light, k); c.Rect(x - 10, y, 20, 5, Steel[2]); c.Rect(x - 10, y, 20, 1, Steel[5]); c.Rect(x - 7, y + 5, 14, 17, Rgba.Lerp(light, Cream, .55)); c.Rect(x - 7, y + 5, 2, 17, light); foreach (int a in new[] { -8, -1, 7 }) c.Rect(x + a, y + 5, 1, 18, Steel[1]); c.Rect(x - 8, y + 13, 16, 1, Steel[1]); c.Rect(x - 6, y + 22, 12, 3, Steel[3]);
    }

    // ---------- through the wall of the dojo, into the tunnel ----------
    static void Board(string root, string prev)
    {
        var c = Wide(); int w = c.Width, fy = Y(0), spring = Y(7.6);
        // tiled vault with concrete ribs, tiled wall, brick where the tiles are gone
        c.Shade(0, 0, w - 1, spring, (x, y) => { double v = (spring - y) / 100.0; int j = (int)(Math.Pow(1 - Math.Min(1, v) * .7, 1.6) * 40); return Pick(Glaze, .3 - v * .2 + (j % 5 == 0 ? -.09 : 0) + ((x + j / 5 % 2 * 12) % 24 == 0 ? -.07 : 0), x, y, .3); });
        c.Shade(0, spring, w - 1, fy, (x, y) =>
        {
            int b = x % W / Bay; double bare = Fbm(x / 70.0, y / 60.0, 17, 2) + (b is 2 or 5 ? .1 : -.12); if (bare > .56) return Bricks(x, y, .4, 5, 24, 10); if (bare > .54) return Conc[1]; int j = y / 12, a = (x + j % 2 * 12) % 24; double t = .4 + (Hash((x + j % 2 * 12) % W / 24, j, 6) - .5) * .06 - (y - spring) / 1500.0; if (a == 0 || y % 12 == 0) t -= .13; else if (y % 12 == 1) t += .07; return Pick(Glaze, t, x, y, .25);
        });
        c.Rect(0, spring - 6, w, 7, Conc[3]); c.Rect(0, spring - 6, w, 1, Conc[6]); c.Rect(0, spring + 1, w, 2, Conc[0]); c.Shade(0, spring + 5, w - 1, spring + 18, (x, y) => { int i = x % 30, j = y - spring - 5; if (j is 0 or 13) return Bam[3]; int k = Math.Abs(i - 15); return k + Math.Abs(j - 6.5) < 9 ? (k < 4 ? Gold[4] : Gold[2]) : Bam[1]; });
        // paint, dragged by the speed
        var p = new PixelCanvas(w, 416); foreach (var (s, x, y, h, can, seed) in new[] { ("DOKKO", 34, 150, 52.0, Skyey, 11), ("SUMI", 768, 146, 56.0, Tangy, 24), ("OK", 1250, 170, 46.0, Limey, 4) }) Three(o => Piece(p, s, o + x, y, h, can, seed, wild: .8, arrow: false)); Three(o => { Splat(p, o + 420, 214, 36, Jade, 3); Splat(p, o + 1120, 226, 30, C("A04A24"), 5); }); PaintOn(c, Drag(p, 3, 100, 330), .82, .6);
        // what the bays hold: refuge arch, station board, lit room, signal
        Three(o =>
        {
            int x = o + Bay + 130; c.Shade(x - 48, 0, x + 48, fy - 1, (a, y) => { double u = Math.Abs(a + .5 - x) / 48, top = 142 + 46 * (1 - Math.Sqrt(Math.Max(0, 1 - u * u))); return y < top ? Rgba.Clear : y < top + 7 || u > .87 ? Pick(Conc, .5 - (y - 142) / 700.0, a + W, y, .3) : Pick(Conc, .1, a + W, y); }); foreach (var (d, h, r) in new[] { (-20, 118, 4.0), (0, 150, 5.0), (21, 100, 3.6) }) Cane(c, new(x + d, fy), new(x + d + 4, fy - h), r, Bam, .5, h, 30); Leaves(c, x - 4, fy - 128, 9, 34, Bam, .72, 5); Leaves(c, x + 20, fy - 96, 6, 28, Bam, .66, 8);
            int sx = o + 2 * Bay + 48; c.Rect(sx - 4, 142, 164, 40, Ink); c.Rect(sx, 146, 156, 32, C("1B3823")); c.Rect(sx, 146, 156, 2, Bam[4]); c.Rect(sx, 175, 156, 3, Gold[3]); double tw = TextWidth("KUMADO", 15, .42); RapAlley.Plain(c, "KUMADO", sx + 78 - tw / 2, 154, 15, C("CFC6A4"), .42, .12); foreach (int d in new[] { 16, 136 }) c.Rect(sx + d, spring + 18, 4, 142 - spring - 18, Steel[2]);
            int rx = o + 4 * Bay + 46; c.Rect(rx - 6, 140, 166, 82, Conc[1]); c.Rect(rx - 6, 140, 166, 2, Conc[5]); for (int k = 0; k < 3; k++) { c.Shade(rx + k * 53, 148, rx + k * 53 + 46, 212, (a, y) => Pick(Paper, .5 - (y - 148) / 190.0, a + W, y, .5)); c.Rect(rx + k * 53 + 22, 148, 3, 65, Conc[1]); c.Rect(rx + k * 53, 176, 47, 3, Conc[1]); } c.Ellipse(new(rx + 86, 194), 9, 10, C("2A170E")); c.Rect(rx + 72, 202, 28, 11, C("2A170E")); c.Poly(new Pt[] { new(rx + 68, 190), new(rx + 86, 176), new(rx + 104, 190) }, C("2A170E"));
            int gx = o + 5 * Bay + 196; c.Rect(gx - 3, 120, 6, fy - 120, Steel[3]); c.Rect(gx - 3, 120, 2, fy - 120, Steel[5]); Box(c, gx - 13, 112, 26, 52, Steel, 1); c.Ellipse(new(gx, 126), 8, 8, Lime); c.Ellipse(new(gx - 1, 125), 4, 4, C("F0FFC0")); c.Ellipse(new(gx, 149), 8, 8, Gold[2]); Glow(c, gx, 126, 74, 70, Lime, .4);
        });
        // ribs with steel columns in front, every 240 px; a lamp in every second bay
        for (int b = 0; b < 6; b++) Three(o =>
        {
            int x0 = o + b * Bay - 14; c.Shade(x0 - 8, 0, x0 + 37, spring - 6, (x, y) => Pick(Conc, .46 + (x < x0 - 5 ? .16 : x > x0 + 32 ? -.2 : 0) - (spring - y) / 700.0, x + W, y, .3)); c.Shade(x0, spring - 6, x0 + 29, fy - 1, (x, y) => { int i = x - x0; double t = i < 2 ? .72 : i < 6 ? .52 : i > 26 ? .1 : i > 21 ? .22 : i is 9 or 20 ? .14 : .38; if (i is 4 or 24 && y % 16 < 3) t += .2; return y > 230 + Hash((i + 3) / 6, b, 4) * 30 ? Pick(Brick, t, x + W, y, .3) : Pick(Steel, t, x + W, y, .3); });
            c.Shade(x0 - 3, Y(2.6), x0 + 32, Y(.3), (x, y) => { int s = Wrap(x - x0 + 3, 9), k = (y - Y(2.6)) % 37; return k < 6 ? (x + y + W) % 4 < 2 ? Gold[4] : Gold[2] : Bam[s == 0 ? 0 : s < 4 ? 4 : 2]; }); c.Rect(x0 - 10, spring - 8, 50, 5, Steel[4]); c.Rect(x0 - 10, spring - 8, 50, 1, Steel[6]);
        });
        foreach (int b in new[] { 0, 2, 4 }) Three(o => Lamp(c, o + b * Bay + 124, Y(8.6), C("FFC878"), 150, .5));
        // cables on brackets run along at the height of the roof
        foreach (var (y, m) in new[] { (Y(1.62), Brick), (Y(1.38), Steel), (Y(1.14), Bam) }) { c.Rect(0, y, w, 5, m[2]); c.Rect(0, y, w, 1, m[4]); c.Rect(0, y + 5, w, 2, Ink); } for (int k = 0; k < 24; k++) Three(o => { c.Rect(o + k * 60 + 30, Y(1.72), 5, 28, Steel[3]); c.Rect(o + k * 60 + 30, Y(1.72), 1, 28, Steel[5]); });
        Neon.Calm(c, 4.4, 1.0, .6, C("0A0C12")); Track(c, Lip, LipLow, Conc, .3); var tile = Tile(c, 51);
        var rl = Torn(35, 80, 58, 20, 54); var rr = Torn(39, 74, 62, 20, 60); Rgba Rim(int x, int y, double d) => d > 14 ? Ink : Bricks(x, y, .86 - d * .035, 5, 12, 6);
        var le = End(tile, false, rl, 16, Rim, C("E8B468"), .16); Bars(le, false, rl, 6, 7, 26, 300, 26, 1.8, Steel[6], Steel[1]); var re = End(tile, true, rr, 16, Rim, C("9CCBE4"), .58); Bars(re, true, rr, 9, 7, 26, 300, 30, 1.8, Steel[5], Steel[1]);
        Finish(root, prev, new("rap_board", tile, le, re, DebrisStrip(Lump(Brick, 3), Can, d => Rock1(d, Conc), d => { Cane(d, new(7, 36), new(41, 12), 4.4, Bam, .9, 2, 15); d.Ellipse(new(8, 35), 3, 4, Bam[1]); }, d => { d.Poly(new Pt[] { new(6, 14), new(40, 8), new(42, 28), new(30, 33), new(27, 40), new(8, 36) }, (x, y) => y % 9 == 0 || (x + y / 9 % 2 * 7) % 14 == 0 ? Glaze[2] : y % 9 == 1 ? Glaze[6] : Glaze[4]); }, d => { d.Ellipse(new(24, 24), 18, 18, (u, v) => u * u + v * v < .12 ? Tang : u * u + v * v < .15 ? Ink : ((int)(Math.Sqrt(u * u + v * v) * 18) % 4 == 0) ? Steel[4] : u + v < -.8 ? Steel[4] : Steel[1]); for (int y = 0; y < 48; y++) for (int x = 26; x < 48; x++) if (y < 24 - (x - 26) * .3 && y < 22) d.Erase(x, y); }), Train(root, false)), "rap_cypher", "rap_train", "rap/rap_idle.png", 256, false);
    }
    static Action<PixelCanvas> Lump(Rgba[] m, int seed) => d => { foreach (var (x, y, w) in new[] { (8, 10, 17), (26, 10, 14), (6, 20, 12), (19, 20, 17), (10, 30, 17), (28, 30, 11) }) { d.Rect(x, y, w, 9, m[4]); d.Rect(x, y, w, 2, m[6]); d.Rect(x + w - 2, y, 2, 9, m[2]); d.Rect(x, y + 9, w, 1, m[1]); d.Rect(x + w, y, 1, 9, m[1]); } };
    static void Rock1(PixelCanvas d, Rgba[] m) { Chunk(d, 23, 27, 15, new[] { m[2], m[4], m[6] }, 6, .85, false); d.Limb(new(25, 20), new(39, 7), 1.7, 1.5, Steel[5]); }
    static void Can(PixelCanvas d) { var o = new PixelCanvas(48, 48); for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) { Pt q = (new Pt(x + .5, y + .5) - new Pt(24, 25)).Rotate(-32); double u = q.X, v = q.Y; if (Math.Abs(u) < 8 && v is > -10 and < 17) o.Set(x, y, v is > -2 and < 6 ? Cream : u < -4 ? C("BDEBFF") : u < 4 ? Rap.Sky : C("2C78C8")); else if (Math.Abs(u) < 5 && v is > -16 and <= -10) o.Set(x, y, v < -13 ? Cream : Steel[5]); } d.Blit(o, 0, 0); }

    // ---------- off the rails ----------
    static void Crash(string root, string prev)
    {
        var c = Wide(); int w = c.Width, fy = Y(0); const int bay = 288;
        // ashlar of the old terminal in big courses
        c.Shade(0, 0, w - 1, fy - 1, (x, y) => { int j = y / 30, a = (x + j % 2 * 36) % 72, e = y % 30; double t = .37 + (Hash((x + j % 2 * 36) % W / 72, j, 3) - .5) * .13 - y / 1700.0 + (Fbm(x / 90.0, y / 70.0, 4, 2) - .5) * .24; if (a == 0 || e == 0) t -= .17; else if (a == 1 || e == 1) t += .1; return Pick(Stone, t, x, y, .4); });
        for (int b = 0; b < 5; b++) Three(o =>
        {
            int cx = o + b * bay + 144; bool open = b is 1 or 3; c.Shade(cx - 86, 0, cx + 86, fy - 1, (x, y) =>
            {   // blind arches; behind two of them stands the lamplight of the hall
                double dx = Math.Abs(x + .5 - cx), d = y < 150 ? Math.Sqrt(dx * dx + (y - 150) * (y - 150)) : dx; if (d > 84) return Rgba.Clear; if (d > 68) { int k = y < 150 ? (int)(Math.Atan2(y - 150, x - cx) * 6 + 60) : y / 26; return Pick(Stone, (k % 2 == 0 ? .58 : .5) - (d > 81 ? .25 : d < 70 ? -.12 : 0) - Math.Max(0, y - 150) / 900.0, x + W, y, .3); }
                if (!open) return Pick(Stone, .17 + (1 - d / 68) * .05, x + W, y, .5); int gx = (int)(x - cx + 680) % 34, gy = y % 38; if (gx < 4 || gy < 4) return Stone[1]; double h = Hash((int)(x - cx + 680) / 34, y / 38, 7 + b); return h < .22 ? Stone[0] : Pick(Ramp("241A16 4A3424 7A5632 B08448 D8A860"), .62 + (h - .5) * .24 - (y - 80) / 420.0, x + W, y, .5);
            });
        });
        // his own marks on the wall, dragged
        var p = new PixelCanvas(w, 416); Three(o => { Piece(p, "BOOM", o + 40, 196, 46, Goldy, 7, wild: .8, arrow: false); Piece(p, "UH OK", o + 1020, 200, 42, Jadey, 9, wild: .8, arrow: false); }); PaintOn(c, Drag(p, 4, 100, 330), .84, .66);
        // pillars, two of them cut off by the train
        for (int b = 0; b < 5; b++) Three(o =>
        {
            int x0 = o + b * bay - 25; bool cut = b is 2 or 4; double Up(int x) => 128 + Hash((x - x0) / 7, b, 5) * 26 - (49 - x + x0) * .5; double Low(int x) => 252 - Hash((x - x0) / 7, b, 6) * 26 + (49 - x + x0) * .4; for (int y = 0; y < fy; y++) for (int i = 0; i < 50; i++)
            {
                int x = x0 + i; if (cut && y > Up(x) && y < Low(x)) { if (y > Low(x) - 4 || y < Up(x) + 3) Put(c, x, y, y > 200 ? Stone[7] : Stone[1]); else Put(c, x, y, Rgba.Lerp(c.Get(x, y), Ink, .55)); continue; }
                bool cap = y is > 66 and < 82 || y > fy - 26; double t = .52 + (i < 3 ? .2 : i > 44 ? -.24 : i % 10 == 0 ? -.13 : i % 10 == 1 ? .08 : 0) + (cap ? .1 : 0) - (y is 66 or 81 ? .2 : 0); Put(c, x, y, Pick(Stone, t, x + W, y, .3));
            }
            c.Rect(x0 - 7, 66, 64, 15, Stone[4]); c.Rect(x0 - 7, 66, 64, 2, Stone[6]); c.Rect(x0 - 7, 79, 64, 2, Stone[1]); c.Rect(x0 - 7, fy - 24, 64, 24, Stone[3]); c.Rect(x0 - 7, fy - 24, 64, 2, Stone[5]); if (cut) for (int k = 0; k < 4; k++) c.Limb(new(x0 + 8 + k * 11, Low(x0 + 8 + k * 11)), new(x0 + 14 + k * 11, Low(x0 + 8 + k * 11) - 26 - k % 2 * 12), 1.7, 1.4, Steel[4]);
        });
        // a mast of the elevated line has come along and leans across
        foreach (int x in new[] { 330, 1190 }) Three(o => { Pt a = new(o + x + 116, 26), b = new(o + x, fy - 8), d = b - a, u = d * (1 / d.Length), n = new(-u.Y, u.X); c.Limb(a, b, 6, 6, (_, s) => s < -.4 ? Steel[2] : Steel[4]); Pt a2 = a + n * -24, b2 = b + n * -24; c.Limb(a2, b2, 5, 5, (_, s) => s < -.4 ? Steel[2] : Steel[4]); for (int k = 0; k < 9; k++) { Pt q = a + d * (k / 9.0), r = a2 + d * ((k + 1) / 9.0); c.Limb(k % 2 == 0 ? q : q + n * -24, k % 2 == 0 ? r : r + n * 24, 2.4, 2.4, Steel[2]); } });
        // cornice, torn wires with their sparks
        c.Rect(0, 0, w, Y(9.4), Stone[0]); c.Rect(0, Y(9.4), w, 14, Stone[3]); c.Rect(0, Y(9.4), w, 2, Stone[5]); c.Rect(0, Y(9.4) + 12, w, 3, Stone[0]); foreach (var (x, l, s) in new[] { (96, 92, 1), (520, 66, 0), (742, 108, 1), (1006, 72, 0), (1352, 84, 1) }) Three(o => { Cable(c, o + x - 60, Y(9.0), o + x, Y(9.0) + l, 16, 3, Ink, Steel[4]); if (s == 0) return; int a = o + x + 1, b = Y(9.0) + l + 2; Glow(c, a, b, 70, 62, C("FFE0A0"), .5); for (int k = 0; k < 9; k++) { double g = .5 + k * .33; c.Limb(new(a + Math.Cos(g) * 5, b + Math.Sin(g) * 5), new(a + Math.Cos(g) * (12 + 12 * Hash(k, x, 3)), b + Math.Sin(g) * (12 + 14 * Hash(k, x, 3))), 1, .6, k % 2 == 0 ? C("FFE9B0") : GoldC); } c.Ellipse(new(a, b), 4, 4, Cream); });
        foreach (int b in new[] { 0, 2, 4 }) Three(o => Lamp(c, o + b * bay + 144, Y(8.7), C("FFC468"), 140, .46));
        Neon.Calm(c, 4.4, 1.0, .6, C("100D0C"));
        // the shoulder of the car ploughs through every pillar and bends the bars in the arches; both still glow
        for (int b = 0; b < 5; b++) Three(o =>
        {
            int m = o + b * bay; for (int x = m - 78; x < m + 78; x++) { int k = (x - m + 78) / 12; double e = Math.Min(1, Math.Min(x - m + 78, m + 78 - x) / 16.0), up = 268 - (10 + 13 * Hash(k, b, 21) - (x - m) % 12 * .3) * e, low = 274 + (8 + 11 * Hash(k, b, 22)) * e; for (int y = (int)up; y <= low; y++) Put(c, x, y, y < up + 2 ? Stone[1] : y > low - 1 ? Stone[7] : y > low - 4 ? Stone[5] : y > low - 7 && Noise(x / 21.0 + 50, b, 6) > .4 ? Paper[y > low - 5 ? 4 : 3] : Stone[0]); }
            int a = m + 76, z = m + bay - 76; foreach (var (y, sag, hot) in new[] { (250, 14.0, false), (274, 9.0, true) }) for (int x = a; x < z; x++) { double u = (z - x) / (double)(z - a); int yy = (int)(y + sag * Math.Sin(u * Math.PI * 1.7) * (1 - u * .4)); double h = hot ? Math.Max(0, 1 - Math.Abs(u - .4) * 3) : 0; for (int j = 0; j < 6; j++) Put(c, x, yy + j, j == 5 ? Ink : h > .5 && j < 3 ? Paper[4] : h > .15 && j < 4 ? Paper[2] : Steel[j == 0 ? 5 : j < 3 ? 3 : 1]); } for (int k = 1; k < 4; k++) { int x = a + k * 34; for (int y = 262; y < fy; y++) for (int i = 0; i < 5; i++) Put(c, x + i + (int)((y - fy) * .16 * (k - 2)), y, Steel[i == 0 ? 4 : i < 3 ? 2 : 1]); }
        });
        for (int k = 0; k < 15; k++) Three(o => { double x = o + k * 96 + Hash(k, 1, 6) * 50, r = 9 + Hash(k, 2, 6) * 12; Chunk(c, x, fy - r * .5, r, new[] { Stone[1], Stone[2], Stone[4] }, k + 3); });
        Track(c, Lip, LipLow, Stone, .32); var tile = Tile(c, 53);
        var rl = Torn(45, 82, 56, 24, 52); var rr = Torn(49, 76, 60, 22, 56); Rgba Rim(int x, int y, double d) => d > 16 ? Stone[0] : Pick(Stone, .98 - d * .035 + (Hash(x / 9, y / 8, 4) - .5) * .32, x, y, .2);
        var le = End(tile, false, rl, 18, Rim, C("8FB8D8"), .3); Bars(le, false, rl, 6, 6, 26, 300, 26, 2, Steel[6], Steel[1]); var re = End(tile, true, rr, 18, Rim, C("FFDCA0"), .66); Bars(re, true, rr, 9, 7, 26, 300, 30, 2, Steel[5], Steel[1]);
        Finish(root, prev, new("rap_crash", tile, le, re, DebrisStrip(d => Chunk(d, 24, 25, 18, new[] { Stone[3], Stone[5], Stone[7] }, 4, .85, false), d => { d.Ellipse(new(24, 24), 18, 18, (u, v) => { double r = Math.Sqrt(u * u + v * v); return r > .84 ? Steel[u + v < 0 ? 6 : 3] : r > .7 ? Steel[2] : r > .26 ? Steel[u + v < 0 ? 4 : 3] : Ink; }); }, d => { d.Poly(new Pt[] { new(5, 30), new(30, 7), new(43, 12), new(36, 24), new(18, 41) }, (x, y) => x + y < 34 ? Steel[6] : (x - y + 60) % 11 < 2 ? Steel[2] : Steel[4]); d.Limb(new(18, 40), new(36, 24), 1.2, 1.2, GoldC); }, d => { d.Limb(new(7, 33), new(41, 15), 5, 5, (_, s) => s > .5 ? Steel[6] : Math.Abs(s) < .4 ? Steel[1] : Steel[4]); }, d => { d.Poly(new Pt[] { new(8, 12), new(38, 6), new(41, 18), new(28, 24), new(33, 38), new(12, 41) }, (x, y) => (x - y + 90) % 17 < 4 ? C("DDF0EC") : C("5E8A92")); }, d => Rock1(d, Stone)), Train(root, true)), "rap_train", "rap_ring", "rap/rap_idle.png", 256, false);
    }

    // ---------- the train ----------
    /// <summary>The same roof as in the fight on the Night Express, cut to one car. crash: torn, windows dying, sparks torn back to the left. The front with its headlight is at the right end.</summary>
    static PixelCanvas Train(string root, bool crash)
    {
        var roof = Art(root, "rap_train", "ground.png"); return PixelCanvas.Strip(Frames(4, CarW, CarH, (c, f, t) =>
        {
            c.Blit(Cut(roof, 32, 0, CarW, 80), 0, Top); int jolt = f % 2;
            // below the windows: skirt and bogies. The camera sees only the first rows of it.
            c.Shade(0, Top + 80, CarW - 1, CarH - 1, (x, y) => { int d = y - Top - 80; return d < 22 ? d is 4 or 5 ? Bam[3] : Pick(Steel, .34 - d * .008 + (x % 96 == 0 ? -.2 : 0), x, y, .3) : d < 25 ? Ink : x is (> 60 and < 250) or (> 520 and < 710) ? Pick(Steel, .14, x, y, .3) : Rgba.Clear; });
            foreach (int x in new[] { 104, 204, 564, 664 }) { c.Ellipse(new(x, 170), 19, 19, (u, v) => { double r = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u) + t * Tau / 4; return r > .86 ? Steel[6] : r > .72 ? Steel[3] : Math.Abs(Math.Sin(a * 2)) > .8 ? Steel[4] : Steel[1]; }); }
            // windows: lamps of the tunnel slide over the glass to the left; in the crash they die in turn
            for (int k = 0; k < 12; k++) { int x0 = k * 64 + 12 + 32 - 32; bool dead = crash && Hash(k, f, 8) < .42; for (int y = Top + 47; y < Top + 80; y++) for (int x = x0; x < Math.Min(CarW, x0 + 44); x++) { var q = c.Get(x, y); if (q.A == 0) continue; if (dead) q = Rgba.Lerp(q, Ink, .72); int s = Wrap(x - (y - Top) / 2 + f * 48, 192); if (s < 20) q = Rgba.Lerp(q, Cream, .34); c.Px[y * CarW + x] = q; } if (crash && Hash(k, 3, 9) < .5) { int bx = x0 + 10 + (int)(Hash(k, 4, 9) * 20); foreach (var (dx, dy) in new[] { (-12, -4), (-7, 14), (9, -8), (13, 9), (2, 19) }) c.Line(new(bx, Top + 60), new(bx + dx, Top + 60 + dy), C("DDF0EC")); } }
            if (crash)
            {   // gashes in the bend of the roof, never in the edge they stand on
                foreach (var (x, l) in new[] { (96, 92), (300, 60), (452, 110), (640, 66) }) for (int i = 0; i < l; i++) { double u = i / (double)l, h = 9 * Math.Sin(u * Math.PI) * (.7 + .5 * Hash(i / 5, x, 4)); int y0 = Top + 20 + (int)(u * 6); for (int j = (int)-h; j <= h; j++) Put(c, x + i, y0 + j, j < -h + 2 ? Steel[6] : j > h - 2 ? Steel[3] : Ink); }
                foreach (var (x, n, seed) in new[] { (698, 24, 1), (438, 18, 2), (208, 24, 3) }) for (int k = 0; k < n; k++) { double p = Frac(Hash(k, 1, seed) + t), vx = 40 + Hash(k, 2, seed) * 130, a = x - p * vx, y = 122 - Math.Sin(p * 2.6) * (18 + Hash(k, 3, seed) * 44); y = Math.Max(y, Top + 8); var q = p < .3 ? Cream : p < .6 ? Paper[4] : Tang; double len = 9 * (1 - p) + 3; c.Limb(new(a + len, y + len * .35), new(a, y), .7, 1.3, q); }
                for (int k = 0; k < 16; k++) { double p = Frac(Hash(k, 1, 9) + t), a = 762 - p * (18 + 34 * Hash(k, 2, 9)), y = 46 - Math.Sin(p * Math.PI) * (8 + 32 * Hash(k, 3, 9)); c.Limb(new(a + 4 * (1 - p), y + 3), new(a, y), .6, 1.2, p < .4 ? Cream : Paper[4]); }
            }
            else for (int y = 0; y < 5; y++) for (int x = 0; x < CarW; x++) if (Wrap(x * 3 - y * 40 + f * 192, 768) < 90) { var q = c.Get(x, Top + 38 + y); if (q.A > 0) c.Px[(Top + 38 + y) * CarW + x] = Rgba.Lerp(q, Cream, .22); }
            // grab rails at both ends of the car
            foreach (int s in new[] { 0, 1 }) { int P(int x) => s == 0 ? x : CarW - 1 - x; foreach (int x in new[] { 8, 38, 66 }) for (int y = 18 + (crash && x == 66 ? 9 : 0); y < Top; y++) for (int i = 0; i < 3; i++) Put(c, P(x + i), y, i == 0 ? Steel[6] : i == 1 ? Steel[4] : Ink); for (int x = 8; x < 69; x++) for (int j = 0; j < 4; j++) { int sag = crash ? (int)(Math.Max(0, x - 38) * .3) : 0; Put(c, P(x), 16 + j + sag, j == 0 ? Gold[6] : j < 3 ? Gold[4] : Ink); if (j < 3) Put(c, P(x), 32 + j + sag / 2, j == 0 ? Steel[5] : Steel[3]); } }
            // front at the right: headlight with its shine on the paint, striped buffer; a small amber lamp at the tail
            Glow(c, 760, Top + 26, 74, 40, C("FFE4A8"), crash && f == 2 ? .25 : .7, .8, (_, y) => y > Top + 1); c.Rect(748, Top + 17, 20, 19, Steel[1]); c.Rect(748, Top + 17, 20, 2, Steel[6]); c.Rect(752, Top + 20, 16, 13, crash && f == 2 ? Paper[3] : C("FFE8B0")); c.Rect(757, Top + 22, 11, 8, crash && f == 2 ? Paper[4] : Cream); for (int x = 720; x < CarW; x++) for (int y = 0; y < 5; y++) Put(c, x, Top + 38 + y, (x + y) % 14 < 7 ? Gold[5] : Ink); c.Rect(2, Top + 20, 6, 9, Steel[1]); c.Rect(3, Top + 21, 4, 7, Paper[3]);
            // driver's cab: solid steel, raked windscreen, rounded nose that draws in again below
            for (int y = Top + 45; y < Top + 80; y++) for (int x = 730; x < CarW; x++) { int v = y - Top - 45, edge = 738 + v / 3; bool frame = v is 3 or 28 || x == edge || x == edge + 1; var q = Pick(Steel, x < 732 ? .1 : .3 + (x - 730) * .006, x, y, .3); if (v is >= 3 and <= 28 && x >= edge) q = frame ? Steel[6] : (x + v) % 26 < 6 ? Steel[5] : crash && f == 2 ? Ink : Rgba.Lerp(C("E8B468"), Ink, .35 + v * .012); Put(c, x, y, q); }
            c.Ellipse(new(757, Top + 68), 5, 6, (_, _) => Ink); c.Rect(749, Top + 73, 16, 1, Ink);
            for (int y = Top; y < CarH; y++) { int d = y - Top, k = d < 10 ? (10 - d) * (10 - d) * 7 / 100 : d > 80 ? Math.Min(26, (d - 80) / 2) : 0; for (int x = CarW - 1 - k; x < CarW; x++) c.Px[y * CarW + x] = Rgba.Clear; if (c.Get(CarW - 2 - k, y).A > 0) { Put(c, CarW - 2 - k, y, Ink); if (d is > 3 and < 80) Put(c, CarW - 3 - k, y, Steel[6]); } }
            // end of the car
            for (int y = Top; y < CarH; y++) foreach (int x in new[] { 0, 1 }) if (c.Get(x, y).A > 0) Put(c, x, y, y < Top + 2 ? c.Get(x, y) : Ink); if (jolt == 1) { var low = Cut(c, 0, Top + 34, CarW, CarH - Top - 35); for (int y = 0; y < low.Height; y++) for (int x = 0; x < CarW; x++) Put(c, x, Top + 35 + y, low.Get(x, y)); }
        }));
    }
}

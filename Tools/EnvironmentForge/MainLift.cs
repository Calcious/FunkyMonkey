using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>
/// Freight lift of Mainstream Mantis, from the loading dock of the pressing plant to the roof of the tower (Assets/Art/Passages/main_lift). Same files, sizes and pivots as hawk_rise, plus climb.png:
/// a way of 960 x 1440 that does not repeat. Six floors, one every 240 rows: boiler room, conveyor, store, offices, gallery, marble. shaft.png is its lower half, for whoever shows one tile twice.
/// </summary>
public static partial class PassageShafts
{
    const string MainLiftId = "main_lift"; const int Storey = 240, RailL = 296, RailR = 664;
    [System.Runtime.CompilerServices.ModuleInitializer] internal static void RegisterMain() => Passages.Add(MainLiftId, MainLift);
    static readonly Rgba[] LiftSoot = Ramp("0B0B10 15161E 20222C 2D303C 3E4250 565B6A 7C8292 AEB4C0"), LiftRust = Ramp("120C0E 23171A 382322 50322A 6C4634 8C6244 B08A62 D8BC90"), LiftOak = Ramp("120A0C 22130F 341E16 4A2C1E 64402A 86593A AC7E54 D8B080");
    static Rgba LiftPane(int kind, int x, int y)
    {
        int u = Math.Abs(x - Mid), v = Hit.Wrap(y, Storey); bool wall = u >= 300;
        switch (kind)
        {
            case 0: case 1: { int r = y / 14; bool j = Hit.Wrap(y, 14) < 1 || Hit.Wrap(x + Hit.Wrap(r, 2) * 15, 30) < 1; return j ? LiftSoot[0] : Pick(LiftRust, .20 + (Hash((x + Hit.Wrap(r, 2) * 15) / 30, r, 3) - .5) * .12 + (wall ? .10 : 0) + (Fbm(x / 40.0, y / 60.0, 4, 3) - .5) * .2, x, y, .4); }
            case 2: { bool j = Hit.Wrap(x, 100) < 2 || v is 118 or 119; return j ? LiftSoot[1] : Pick(LiftSoot, .32 + (wall ? .10 : 0) + (Fbm(x / 50.0, y / 30.0, 5, 3) - .5) * .14, x, y, .4); }
            case 3: case 4: { bool j = Hit.Wrap(x, 60) < 2; if (v > 178 && v < 182) return LiftOak[5]; double tone = v >= 182 ? .30 : .24; return j ? LiftOak[0] : Hit.Wrap(x, 60) == 2 ? LiftOak[4] : Pick(LiftOak, tone + (wall ? .12 : 0) + (Fbm(x / 5.0, y / 80.0, 6, 3) - .5) * .18, x, y, .4); }
            default: { bool j = Hit.Wrap(x, 120) < 2 || v is 118 or 119; double vein = Hit.Vein(x, y, 7); return j ? Hit.Slate[2] : Pick(Hit.Slate, (kind == 5 ? .34 : .42) + (wall ? .14 : 0) + vein * .20 + (Hit.Wrap(x + y, 240) < 26 ? .05 : 0), x, y, .4); }
        }
    }
    static double LiftGilt(int y, int tall) => Math.Clamp(1.12 - y / (double)tall * 1.25, 0, 1);
    static Rgba[] LiftBlend(Rgba[] a, Rgba[] b, double k) => Enumerable.Range(0, 8).Select(i => Rgba.Lerp(a[i], b[i], k)).ToArray();

    /// <summary>What passes behind the lift. y0: first row of the floor, 240 high, its slab is at the lower end.</summary>
    static void LiftRoom(PixelCanvas t, int kind, int y0)
    {
        int foot = y0 + 222; switch (kind)
        {
            case 0: case 1:   // boiler: pipes, a mouth of embers, a gauge
                foreach (var (x, r) in new[] { (232, 9), (258, 5), (716, 11) }) t.Shade(x - r, y0, x + r, y0 + Storey - 1, (a, b) => Hit.Wrap(b, 70) < 6 ? LiftRust[5] : Hit.Metal((a - x) / (r + 1.0), a, b, LiftRust, .8));
                t.Shade(388, y0 + 62, 572, foot, (x, y) => { double u = (x - Mid) / 92.0, top = y0 + 62 + (1 - Math.Sqrt(Math.Max(0, 1 - u * u))) * 60; return y < top ? Rgba.Clear : y < top + 3 || Math.Abs(u) > .97 ? LiftSoot[5] : Hit.Wrap(y - y0, 46) < 3 ? LiftSoot[4] : Pick(LiftSoot, .36 - u * .14, x, y, .4); });
                t.Shade(436, y0 + 128, 524, y0 + 180, (x, y) => x is 436 or 524 || y == y0 + 128 || y == y0 + 180 ? LiftSoot[5] : Hit.Wrap(x - 436, 15) < 4 ? LiftSoot[0] : Pick(Ramp("241418 4A2820 784020 9A5A28"), .9 - (y0 + 180 - y) / 60.0, x, y, .5)); Glow(t, Mid, y0 + 158, 170, 84, C("A05C26"), .34, .7); break;
            case 2:   // blanks on two belts
                foreach (int r in new[] { 74, 158 }) { t.Rect(200, y0 + r + 40, 560, 8, LiftSoot[1]); t.Rect(200, y0 + r + 40, 560, 2, LiftSoot[5]); for (int k = 0; k < 12; k++) { double cx = 224 + k * 46, cy = y0 + r + 18; t.Ellipse(new(cx, cy), 20, 20, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .94 ? LiftSoot[5] : d < .1 ? LiftSoot[0] : d < .36 ? C("8C909C") : Math.Abs(u + v) < .2 ? LiftSoot[3] : LiftSoot[1]; }); } } break;
            case 3:   // the store: shelves full of the same sleeve
                foreach (int r in new[] { 60, 124, 188 }) { t.Rect(204, y0 + r + 26, 552, 5, LiftOak[4]); t.Rect(204, y0 + r + 26, 552, 1, LiftOak[6]); for (int k = 0; k < 24; k++) { int x = 210 + k * 23; if (Hash(k, r, 5) < .1) continue; t.Rect(x, y0 + r - 14, 20, 40, LiftOak[1]); t.Rect(x + 1, y0 + r - 13, 18, 39, k % 2 == 0 ? Hit.Bottle[4] : Hit.Bottle[3]); t.Ellipse(new(x + 10, y0 + r + 4), 6, 6, Hit.Old[4]); t.Ellipse(new(x + 10, y0 + r + 4), 2, 2, LiftOak[1]); } } break;
            case 4:   // offices: framed sales, a lamp each
                foreach (int cx in new[] { 372, 480, 588 }) { Hit.Framed(t, cx - 36, y0 + 62, 72, 84, Hit.Bottle, Hit.Old, .5, cx); t.Rect(cx - 12, y0 + 46, 25, 4, Hit.Old[5]); Glow(t, cx, y0 + 70, 62, 70, C("D8A860"), .20, .7); } break;
            case 5:   // gallery: himself, twice
                foreach (int cx in new[] { 406, 554 }) { Hit.Portrait(t, cx - 52, y0 + 40, 104, 138, cx < Mid ? 1 : 2, Hit.Old, .5, Hit.Slate[2]); Glow(t, cx, y0 + 60, 90, 100, C("D8B672"), .16, .7); } break;
            default:   // marble and one enormous record
                foreach (int x in new[] { 236, 336, 588, 688 }) t.Shade(x, y0, x + 36, foot, (a, b) => Pick(Hit.Cold, .58 - Math.Abs(a - x - 12) * .014 + Hit.Vein(a, b, 9) * .16, a, b, .3)); Hit.Record(t, Mid, y0 + 118, 84, Hit.Toward(Hit.Gilt, Hit.Slate[2], .46), Hit.Toward(Hit.Bottle, Hit.Slate[2], .3), .5); break;
        }
    }
    static void LiftSlab(PixelCanvas t, int row, int kind)
    {
        for (int j = -18; j < 18 + 26; j++) for (int x = 0; x < W; x++)
        {
            int y = row + j; if (y < 0 || y >= t.Height) continue; int i = y * W + x, d = j + 18; bool wall = !Inner(x); if (j >= 18) { t.Px[i] = Rgba.Lerp(t.Px[i], LiftSoot[0], Rust.Step(.75 * (1 - (j - 18) / 26.0), x, y, 5)); continue; }
            var gild = kind < 3 ? LiftSoot : kind < 5 ? Hit.Old : Hit.Gilt; if (d is 34 or 35) { t.Px[i] = LiftSoot[0]; continue; }
            if (d < 3) { t.Px[i] = d < 2 ? gild[wall ? 7 : 6] : LiftSoot[0]; continue; }
            if (kind < 3) t.Px[i] = d is > 11 and < 24 ? (Hit.Wrap(x + d, 32) < 16 ? Rgba.Lerp(C("A8701C"), LiftSoot[1], wall ? .2 : .45) : LiftSoot[1]) : Hit.Wrap(x, 40) is 6 or 7 && d is 7 or 28 ? LiftSoot[6] : Pick(LiftSoot, wall ? .5 : .38, x, y, .3);
            else if (kind < 5) t.Px[i] = d is > 14 and < 20 ? Hit.Metal((d - 17) / 3.0, x, y, Hit.Old, wall ? .9 : .75) : Pick(LiftOak, (wall ? .5 : .4) + (Fbm(x / 40.0, d / 2.0, 8, 2) - .5) * .2, x, y, .3);
            else t.Px[i] = d is > 11 and < 23 ? Hit.Metal((d - 17) / 6.0, x, y, Hit.Gilt, wall ? .85 : .66) : Pick(Hit.Cold, (wall ? .62 : .44) + Hit.Vein(x, y, 5) * .2, x, y, .3);
        }
    }

    static void MainLift(string root, string prev)
    {
        // floors from the top: 7 under the roof, 6 to 1 on the way, 0 above the dock
        var kinds = new[] { 6, 6, 5, 4, 3, 2, 1, 0 }; var t = new PixelCanvas(W, Storey * 8); t.Shade(0, 0, W - 1, t.Height - 1, (x, y) => LiftPane(kinds[y / Storey], x, y)); for (int s = 0; s < 8; s++) LiftRoom(t, kinds[s], s * Storey);
        for (int i = 0; i < t.Px.Length; i++) { int x = i % W, y = i / W; if (Inner(x)) { double u = Math.Abs(x - Mid) / 300.0; t.Px[i] = Rgba.Lerp(t.Px[i], C("0A0C16"), .42 * (1 - .45 * u * u)); } int f = Face(x); if (f is >= 0 and < 48) t.Px[i] = Rgba.Lerp(t.Px[i], LiftSoot[0], Rust.Step(.75 * (1 - f / 48.0), x, y, 5)); else if (f is -1 or -2) t.Px[i] = Rgba.Lerp(t.Px[i], LiftBlend(LiftSoot, Hit.Gilt, LiftGilt(y, t.Height))[6], f == -1 ? .85 : .45); }
        for (int s = 0; s < 9; s++) LiftSlab(t, s * Storey, s == 8 ? 0 : kinds[Math.Max(0, s - 1)]);
        // the two rails the lift runs on: rust below, gold above
        for (int y = 0; y < t.Height; y++) { var m = LiftBlend(LiftRust, Hit.Old, LiftGilt(y, t.Height)); foreach (int x0 in new[] { RailL, RailR }) { for (int a = -6; a < 6; a++) t.Px[y * W + x0 + a] = a is -6 or 5 ? LiftSoot[0] : Hit.Metal(a / 6.0, x0 + a, y, m, .85); if (y % 60 is < 6) for (int a = -10; a < 10; a++) t.Px[y * W + x0 + a] = y % 60 is 0 or 5 ? LiftSoot[0] : m[5]; } }
        // lamps in the walls, amber below, warm white above
        for (int s = 0; s < 8; s++) foreach (int x in new[] { 158, 790 }) { int y = s * Storey + 92; t.Rect(x, y, 12, 58, LiftSoot[0]); t.Rect(x + 2, y + 2, 8, 54, s < 4 ? C("F0DCA8") : C("C88A3C")); Glow(t, x + 6, y + 29, 46, 66, C("D09848"), .36, .6); }

        PixelCanvas Rows(int from, int count) { var c = new PixelCanvas(W, count); Array.Copy(t.Px, from * W, c.Px, 0, c.Px.Length); return c; }
        var first = new PixelCanvas(W, H); Array.Copy(t.Px, 0, first.Px, (H - Storey) * W, Storey * W); var last = new PixelCanvas(W, H); Array.Copy(t.Px, 7 * Storey * W, last.Px, 0, Storey * W); for (int i = 0; i < W * H; i++) { if (first.Px[i].A == 0) first.Px[i] = LiftSoot[0]; if (last.Px[i].A == 0) last.Px[i] = LiftSoot[0]; }
        var climb = Rows(Storey, 2 * H); var low = Rows(Storey + H, H);
        var top = Top(first, new((x, d, v) => d < 9 ? Pick(Hit.Cold, .66, x, d, .3) : d < 14 ? Hit.Metal((d - 11.5) / 3, x, d, Hit.Gilt, .8) : Pick(LiftSoot, .46, x, d, .3), Hit.Gilt[6], C("8C9CC8"), .36, 12, 71, c => { Cables(c, 9, true, LiftSoot[5], Hit.Old[5]); foreach (int g in new[] { -1, 1 }) Shard(c, Mid + g * 250, 40, 84, 22, g * -28, (x, y) => Pick(Hit.Cold, .6 + Hit.Vein(x, y, 3) * .2, x, y, .3), Hit.Gilt[6]); }));
        var bottom = Bottom(last, new((x, d, v) => Pick(LiftSoot, .52 - v * .2 + (Hit.Wrap(x, 64) < 2 ? -.3 : 0), x, d, .3), LiftSoot[7], C("A05C26"), .26, 10, 72, c => Cables(c, 8, false, LiftSoot[5], LiftRust[5])));
        var debris = PixelCanvas.Strip(Enumerable.Range(0, 6).Select(i => Art(48, 48, c => { LiftBits(c, i); c.Outline(C("050508")); })).ToArray()); var veh = PixelCanvas.Strip(Enumerable.Range(0, 4).Select(i => Art(VW, VH, c => LiftDeck(c, i / 4.0))).ToArray());

        void Fail(string s) => throw new Exception($"{MainLiftId}: {s}"); if (climb.Px.Any(q => q.A != 255)) Fail("the shaft has holes"); for (int i = 64 * W; i < top.Px.Length; i++) if (top.Px[i].A != 255) Fail("top is open below row 64");
        for (int x = 0; x < W; x++) { if (top.Get(x, TopH - 1) != t.Get(x, Storey - 1) || bottom.Get(x, 0) != t.Get(x, 7 * Storey)) Fail("the ends do not continue the shaft"); if (bottom.Get(x, BottomH - 1).A != 0) Fail("bottom has no free lower edge"); if (climb.Get(x, H) != low.Get(x, 0)) Fail("halves"); }
        for (int f = 0; f < 4; f++) for (int x = RaftL; x <= RaftR; x++) for (int y = 0; y <= Deck; y++) if (veh.Get(f * VW + x, y).A > 200 != (y == Deck)) Fail($"vehicle frame {f}: the top is not flat (x {x}, y {y})"); for (int x = 0; x < veh.Width; x++) if (veh.Get(x, VH - 1).A > 100) Fail("the vehicle is cut off");
        foreach (var c in new[] { climb, top, bottom, debris, veh }) if (c.Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 36 && Math.Abs(q.B - 0x30) < 36)) Fail("telegraph red");
        for (int s = 1; s < 7; s++) { double sum = 0; int n = 0; for (int y = s * Storey; y < (s + 1) * Storey; y++) for (int x = 260; x < 700; x++) { var q = t.Get(x, y); sum += q.R * .3 + q.G * .59 + q.B * .11; n++; } if (sum / n > 74) Fail($"floor {s} is too bright for fighters: {sum / n:0}"); Console.WriteLine($"  {MainLiftId}: floor {7 - s}, middle brightness {sum / n:0}"); }
        foreach (var (n, c) in new[] { ("shaft", low), ("climb", climb), ("top", top), ("bottom", bottom), ("debris", debris), ("vehicle", veh) }) Passages.Save(root, MainLiftId, n + ".png", c);

        var way = new PixelCanvas(W, TopH + 2 * H + BottomH); way.Fill(LiftSoot[0]); way.Blit(top, 0, 0); way.Blit(climb, 0, TopH); way.Blit(bottom, 0, TopH + 2 * H); way.SavePng(Path.Combine(prev, "passage_main_lift.png")); PixelCanvas Actor(string f, int w) => EmoRun.Actor(root, f, w, 0); var funky = Actor("funky/funky_idle.png", 192); var him = Actor("mantis/mantis_idle.png", 256);
        var grid = new PixelCanvas(1280, 1080); int at = 0; foreach (int y in new[] { 1290, 1050, 800, 560, 320, 60 }) { var s = new PixelCanvas(640, 360); s.Blit(way, -160, -y); s.Blit(PassageTunnels.Cut(veh, at % 4 * VW, 0, VW, VH), 128, 296 - Deck); if (him != null) s.Blit(him, 400 - 128, 296 - him.Height + 8, true); if (funky != null) s.Blit(funky, 250 - 96, 296 - funky.Height + 8); for (int i = 0; i < 6; i++) s.Blit(PassageTunnels.Cut(debris, i * 48, 0, 48, 48), 20 + i * 104, 30 + i * 67 % 230); grid.Blit(s, at % 2 * 640, at / 2 * 360); at++; } grid.SavePng(Path.Combine(prev, "passage_main_lift_views.png"));
    }

    static void LiftBits(PixelCanvas c, int i)
    {
        switch (i)
        {
            case 0: Hit.Record(c, 24, 24, 17, Hit.Old, Hit.Bottle, .5); for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) if ((x - 24) * .8 + (y - 24) * .6 > 3 + 3 * Math.Sin(x * .9)) c.Erase(x, y); break;
            case 1: c.Poly(new Pt[] { new(7, 12), new(36, 7), new(42, 28), new(20, 40) }, (x, y) => Pick(Hit.Cold, .52 + Hit.Vein(x, y, 3) * .3 - (y > 30 ? .15 : 0), x, y, .3)); break;
            case 2: c.Limb(new(9, 37), new(37, 12), 4.5, 4.5, LiftSoot[4]); c.Limb(new(10, 35), new(36, 11), 1.4, 1.4, LiftSoot[6]); c.Ellipse(new(38, 11), 6.5, 6.5, LiftSoot[5]); c.Ellipse(new(38, 11), 2.5, 2.5, LiftSoot[1]); break;
            case 3: c.Poly(new Pt[] { new(10, 8), new(38, 12), new(35, 41), new(8, 37) }, C("B9B4A8")); for (int k = 0; k < 5; k++) c.Line(new(14, 15 + k * 5), new(33 - k % 2 * 6, 17 + k * 5), LiftSoot[5]); break;
            case 4: for (int k = 0; k < 8; k++) { double a = k / 8.0 * Tau; c.Limb(new(24, 24), new(24 + Math.Cos(a) * 17, 24 + Math.Sin(a) * 17), 4, 3, LiftRust[5]); } c.Ellipse(new(24, 24), 12, 12, LiftRust[4]); c.Ellipse(new(24, 24), 5, 5, LiftSoot[1]); break;
            default: c.Poly(new Pt[] { new(6, 18), new(40, 9), new(42, 19), new(9, 30) }, (x, y) => Hit.Metal((y - 20 + x * .25 - 6) / 9.0, x, y, Hit.Old, .85)); break;
        }
    }
    /// <summary>The deck: 11 units of tread plate on a truss, gilded at the lip already, with guide shoes that grip the rails. Sparks fall from the shoes.</summary>
    static void LiftDeck(PixelCanvas c, double t)
    {
        const double cx = VW / 2.0; for (int k = 0; k < 9; k++) { int a = 52 + k * 35; c.Limb(new(a, Deck + 24), new(a + (k % 2 == 0 ? 26 : -26) * .5 + 17, Deck + 46), 2.6, 2.6, LiftSoot[0]); c.Limb(new(a, Deck + 24), new(a + (k % 2 == 0 ? 26 : -26) * .5 + 17, Deck + 46), 1.5, 1.5, LiftSoot[5]); } c.Shade(44, Deck + 45, 339, Deck + 52, (x, y) => y == Deck + 45 ? LiftSoot[6] : y == Deck + 52 ? LiftSoot[0] : LiftSoot[4]);
        c.Shade(RaftL, Deck, RaftR, Deck + 26, (x, y) => { int j = y - Deck, e = Math.Min(x - RaftL, RaftR - x); if (j == 0) return Hit.Ivory; if (j == 1) return Hit.Gilt[4]; if (j is 2 or 26 || e == 0) return LiftSoot[0]; if (j is > 8 and < 19) return j is 9 or 18 ? LiftSoot[0] : Hit.Wrap(x + j, 24) < 12 ? C("B87C24") : LiftSoot[1]; return j < 9 ? (Hit.Wrap(x + j * 2, 12) < 3 ? LiftSoot[6] : LiftSoot[4]) : Pick(LiftSoot, .5, x, y, .3); });
        c.Shade(150, Deck + 7, 233, Deck + 20, (x, y) => x is 150 or 233 || y == Deck + 7 || y == Deck + 20 ? Hit.Gilt[4] : LiftSoot[1]); double w = Rap.TextWidth("THIS SIDE UP", 7, .4); RapAlley.Plain(c, "THIS SIDE UP", cx - w / 2, Deck + 10, 7, Hit.Champagne, .4, .1);
        foreach (int g in new[] { -1, 1 }) { double x = cx + g * 184; c.Shade((int)x - 7, 22, (int)x + 6, Deck + 34, (a, b) => { int u = a - (int)x + 7; return u is 0 or 13 || b is 22 || b == Deck + 34 ? LiftSoot[0] : a >= RaftL && a <= RaftR && b < Deck ? Rgba.Clear : Hit.Metal((u - 6.5) / 7, a, b, Hit.Old, .9); }); foreach (int y in new[] { 32, Deck + 24 }) { c.Ellipse(new(x, y), 6, 6, LiftSoot[0]); c.Ellipse(new(x, y), 4.6, 4.6, Hit.Old[4]); c.Limb(new(x, y), new Pt(x, y) + new Pt(3.6, 0).Rotate(t * 90 * g), 1, 1, LiftSoot[1]); } for (int k = 0; k < 5; k++) { double a = Frac(t + k / 5.0); c.Rect((int)(x - g * (4 + a * 9 + k % 2 * 4)), (int)(Deck + 36 + a * 58), 2, 5 - (int)(a * 4), Rgba.Lerp(Hit.Gilt[6], LiftRust[4], a)); } }
        for (int y = 0; y < Deck; y++) for (int x = RaftL; x <= RaftR; x++) c.Erase(x, y);
    }
}

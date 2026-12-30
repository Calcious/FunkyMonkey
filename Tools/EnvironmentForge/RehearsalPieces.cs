using ForgeCore;
using static EnvironmentForge.Kit;
namespace EnvironmentForge;

/// <summary>Rehearsal room: moving props, the loose pieces that the tutorial builds its tracks from, the cassette card, review shots and contract checks.</summary>
public static partial class Rehearsal
{
    static readonly (string file, int w, int h, int frames)[] Loose =
    {
        ("riser_platform", 128, 22, 1), ("riser_chain", 8, 64, 1), ("tall_wall", 48, 224, 1), ("rail", 960, 12, 1), ("cassette", 32, 28, 8), ("marker", 24, 24, 6), ("mat", 160, 8, 1),
        ("model_base", 352, 20, 1), ("model_devices", 64, 80, 10), ("cone", 96, 352, 1)
    };

    static void Pieces(Location L)
    {
        L.Save("riser_platform.png", Riser()); L.Save("riser_chain.png", RiserChain()); L.Save("tall_wall.png", TallWall()); L.Save("rail.png", Rail()); L.Save("cassette.png", Cassette()); L.Save("marker.png", Marker()); L.Save("mat.png", FloorMat());
        L.Save("model_base.png", ModelBase()); L.Save("model_devices.png", ModelDevices()); L.Save("cone.png", LightCone());
    }

    // ---------- props of the layout ----------

    /// <summary>The star of the room: a reel-to-reel machine with a cassette slot, on a flight case.</summary>
    static PixelCanvas TapeDeck() => PixelCanvas.Strip(Frames(8, 128, 112, (c, i, t) =>
    {
        // Flight case on castors
        foreach (int x in new[] { 18, 102 }) { c.Rect(x - 3, 101, 14, 4, Steel[2]); c.Ellipse(new(x + 4, 107), 4, 4, C("1B262C")); c.Ellipse(new(x + 4, 107), 1.6, 1.6, Steel[3]); }
        c.Shade(5, 72, 122, 101, (x, y) => (x + y) % 6 == 0 && (x - y) % 4 == 0 ? C("2B1A30") : C("3E1A3A")); c.Rect(5, 72, 118, 3, Steel[3]); c.Rect(5, 72, 118, 1, Steel[4]); c.Rect(5, 99, 118, 3, Steel[2]); c.Rect(5, 85, 118, 3, Steel[2]); c.Rect(5, 85, 118, 1, Steel[3]);
        foreach (int x in new[] { 5, 120 }) { c.Rect(x, 72, 3, 30, Steel[3]); c.Rect(x, 72, 1, 30, Steel[4]); } foreach (var (x, y) in new[] { (4, 71), (118, 71), (4, 97), (118, 97) }) { c.Rect(x, y, 6, 6, Gold); c.Rect(x, y + 5, 6, 1, OldGold); c.Rect(x + 2, y + 2, 2, 2, OldGold); }
        foreach (int x in new[] { 28, 90 }) { c.Rect(x, 81, 10, 11, Steel[1]); c.Rect(x + 1, 82, 8, 9, Steel[3]); c.Rect(x + 3, 84, 4, 5, Gold); } c.Rect(52, 91, 24, 3, Ink); c.Rect(52, 91, 24, 1, Steel[2]);
        c.Poly(Enumerable.Range(0, 10).Select(k => { double a = k * Math.PI / 5, d = k % 2 == 0 ? 6.4 : 2.8; return new Pt(64 + Math.Sin(a) * d, 81.5 - Math.Cos(a) * d); }).ToList(), Mag);
        // Machine: wooden cheeks, dark face, gold line
        c.Rect(7, 3, 114, 68, Wood[3]); c.Rect(7, 3, 114, 1, Wood[4]); c.Rect(7, 3, 2, 68, C("9A6A4A")); c.Rect(119, 3, 2, 68, Wood[1]); for (int y = 8; y < 70; y += 9) { c.Rect(9, y, 3, 1, Wood[2]); c.Rect(116, y + 3, 3, 1, Wood[2]); }
        c.Rect(13, 5, 102, 64, Gold); c.Shade(14, 6, 113, 67, (x, y) => y == 6 ? C("4F7A80") : y > 45 ? C("1A2A32") : C("263B44")); c.Rect(14, 46, 100, 1, Gold);
        // Reels: full on the left, half wound on the right
        void Reel(double cx, double cy, double wound, double phase)
        {
            c.Ellipse(new(cx, cy), 20.5, 20.5, Ink); c.Ellipse(new(cx, cy), 19.5, 19.5, (u, v) =>
            {
                double d = Math.Sqrt(u * u + v * v) * 19.5, a = Math.Atan2(v, u) - phase, k = ((a / Tau * 3) % 1 + 1) % 1; bool window = d is > 6.5 and < 16.8 && k is > .2 and < .8;
                if (window) return d < wound ? ((int)d % 3 == 0 ? C("7A4A34") : C("96603E")) : C("141F26"); double lit = -v * .5 - u * .35; return d > 18.4 ? Steel[4] : d < 6.5 ? Gold : lit > .32 ? C("D8E4D8") : lit > -.1 ? Steel[4] : C("7C9A9A");
            });
            c.Ellipse(new(cx, cy), 5, 5, OldGold); c.Ellipse(new(cx, cy), 4, 4, Mag); for (int k = 0; k < 3; k++) { double a = phase + k * Tau / 3; c.Rect((int)(cx + Math.Cos(a) * 3), (int)(cy + Math.Sin(a) * 3), 1, 1, Cream); } c.Rect((int)cx - 1, (int)cy - 1, 2, 2, Ink);
        }
        double turn = -t * Tau / 3; Reel(37, 26, 15.6, turn); Reel(91, 26, 11.5, turn + .7);
        // Tape path across the heads
        var tape = C("B0764A"); c.Line(new(22, 38), new(47, 43), tape); c.Rect(47, 43, 34, 1, tape); c.Line(new(80, 43), new(106, 38), tape);
        c.Rect(56, 33, 16, 10, Steel[3]); c.Rect(56, 33, 16, 1, Steel[4]); c.Rect(58, 36, 3, 6, Ink); c.Rect(63, 36, 3, 6, Ink); c.Rect(68, 36, 2, 6, Gold); foreach (int x in new[] { 49, 77 }) { c.Ellipse(new(x + .5, 42.5), 2.5, 2.5, Steel[4]); c.Set(x, 42, Ink); }
        c.Rect(60, 10, 8, 14, C("16242B")); for (int k = 0; k < 4; k++) c.Rect(62, 12 + k * 3, 4, 2, k == 3 - i / 2 ? Cream : C("3F6A70")); // tape counter
        // Meters: warm windows, needles that dance, never in step
        void Meter(int x, double level, bool peak)
        {
            c.Rect(x, 49, 27, 17, Ink); c.Shade(x + 1, 50, x + 25, 64, (a, b) => { double d = Math.Sqrt((a - x - 13) * (a - x - 13) + (b - 66) * (b - 66)); return d < 5 ? C("DE8A35") : d < 13 ? C("FCD98A") : C("F7BC52"); });
            for (int k = 0; k < 7; k++) { double a = Math.PI * (1.17 + k * .11); c.Rect((int)(x + 13.5 + Math.Cos(a) * 12), (int)(66 + Math.Sin(a) * 13), 1, 2, k > 4 ? Mag : C("5A3230")); }
            double n = Math.PI * (1.17 + level * .66); c.Line(new(x + 13.5, 64.5), new(x + 13.5 + Math.Cos(n) * 11, 65 + Math.Sin(n) * 12), Ink); c.Rect(x + 12, 63, 3, 2, Ink); c.Rect(x + 22, 62, 2, 2, peak ? Mag : C("8E4A34"));
        }
        double[] left = { .35, .8, .62, .45, .9, .7, .5, .25 }, right = { .7, .5, .3, .75, .55, .88, .65, .42 }; Meter(35, left[i], left[i] > .78); Meter(66, right[i], right[i] > .78);
        // Keys, dials, cassette slot
        for (int k = 0; k < 4; k++) { c.Rect(16 + k * 4, 60, 3, 6, k == 1 ? Mag : Cream); c.Rect(16 + k * 4, 65, 3, 1, k == 1 ? C("8E1B52") : C("9A8A78")); } c.Rect(16, 50, 15, 7, Ink); c.Rect(18, 52, 11, 3, C("8E2858")); c.Rect(20 + i % 2, 53, 1, 1, Cream); c.Rect(26 + i % 2, 53, 1, 1, Cream);
        foreach (var (x, y) in new[] { (100, 53), (109, 53), (100, 62), (109, 62) }) { c.Ellipse(new(x, y), 3.5, 3.5, Steel[3]); c.Ellipse(new(x, y), 2.4, 2.4, Steel[1]); c.Line(new(x, y), new(x + (x > 104 ? 1.5 : -1.5), y - 2), Cream); }
        c.Outline(Ink);
    }));

    static PixelCanvas LavaLamp() => PixelCanvas.Strip(Frames(8, 36, 72, (c, i, t) =>
    {
        // Crate of records as a table
        c.Rect(2, 46, 32, 25, Wood[2]); for (int k = 0; k < 3; k++) { c.Rect(2, 46 + k * 9, 32, 5, Wood[3]); c.Rect(2, 46 + k * 9, 32, 1, Wood[4]); } foreach (int x in new[] { 2, 31 }) { c.Rect(x, 46, 3, 25, Wood[3]); c.Set(x + 1, 48, Gold); c.Set(x + 1, 66, Gold); }
        double Hw(int y) => y < 11 ? 2.5 : 2.5 + 5.5 * Math.Sin((y - 9) / 27.0 * Math.PI * .72);
        for (int y = 8; y < 36; y++) { double hw = Hw(y); for (int x = (int)(18 - hw); x < 18 + hw; x++) { double v = 0; for (int k = 0; k < 3; k++) { double by = 22 + 11 * Math.Sin(t * Tau + k * 2.1), bx = 18 + 2 * Math.Sin(k * 3 + t * Tau); v += 10 / (Math.Pow(x + .5 - bx, 2) + Math.Pow(y + .5 - by, 2) + 1); } c.Set(x, y, v > 1.4 ? C("FFB45A") : v > .8 ? Mag : x < 18 - hw + 1.5 ? C("9A3A78") : C("5A1F55")); } }
        c.Rect(15, 4, 7, 4, Gold); c.Rect(15, 7, 7, 1, OldGold); c.Rect(12, 35, 13, 4, Gold); c.Poly(new Pt[] { new(14, 39), new(23, 39), new(26, 46), new(11, 46) }, Gold); c.Rect(11, 44, 15, 2, OldGold);
        c.Outline(Ink); Halo(c, 18, 23, 17, Mag, 60, 3);
    }));

    static PixelCanvas Fan() => PixelCanvas.Strip(Frames(8, 112, 48, (c, i, t) =>
    {
        c.Rect(55, 0, 2, 17, Wood[4]); c.Rect(51, 0, 10, 3, OldGold); var blades = Enumerable.Range(0, 4).Select(k => (t + k) * Tau / 4).OrderBy(a => Math.Sin(a)).ToArray();
        void Blade(double a) { double s = Math.Sin(a); c.Limb(new(56 + Math.Cos(a) * 9, 22 + s * 1.2), new(56 + Math.Cos(a) * 52, 22 + s * 5), 1.2, 2.4, (u, v) => u < .12 ? Gold : s > .2 ? v < 0 ? C("8A5A44") : C("5E3A36") : C("452C32")); }
        foreach (double a in blades.Where(a => Math.Sin(a) <= 0)) Blade(a);
        c.Rect(49, 16, 14, 9, Wood[2]); c.Rect(49, 16, 14, 1, Wood[4]); c.Rect(47, 23, 18, 3, OldGold); c.Rect(47, 23, 18, 1, Gold); foreach (double a in blades.Where(a => Math.Sin(a) > 0)) Blade(a);
        c.Ellipse(new(56, 29), 8, 7, (u, v) => v < -.45 ? OldGold : u * u + (v - .1) * (v - .1) < .3 ? C("FFF0C0") : Warm[4]); c.Rect(55, 36, 2, 5 + 0, OldGold); c.Rect(55, 41, 2, 2, Mag); Halo(c, 56, 30, 17, C("F2A03C"), 62, 3);
    }));

    /// <summary>A squiggle of magenta tube with a gold note at its end. One weak tube stutters.</summary>
    static PixelCanvas Neon() => PixelCanvas.Strip(Frames(8, 160, 44, (c, i, t) =>
    {
        bool weak = i == 5; Pt P(double u) => new(12 + u * 104, 22 + Math.Sin(u * Tau * 3) * (11 - u * 4)); foreach (double u in new[] { .08, .42, .75, 1 }) { var p = P(u); c.Rect((int)p.X, (int)p.Y - 4, 1, 8, Ink); }
        void Tube(Func<double, Pt> f, double a, double b, Rgba edge, Rgba core) { for (int pass = 0; pass < 2; pass++) for (int k = 0; k <= 320; k++) { var p = f(a + (b - a) * k / 320.0); if (pass == 0) c.Rect((int)p.X - 1, (int)p.Y - 1, 3, 3, edge); else c.Set((int)p.X, (int)p.Y, core); } }
        Tube(P, 0, 1, C("C41E68"), C("FF9CC8")); var g = weak ? C("7A5628") : C("C98A30"); var gc = weak ? C("A87838") : C("FCE3A0"); Tube(u => new(130 + Math.Cos(u * Tau) * 5, 31 + Math.Sin(u * Tau) * 4), 0, 1, g, gc); Tube(u => new(135, 31 - u * 23), 0, 1, g, gc); Tube(u => new(135 + u * 12, 8 + u * u * 9), 0, 1, g, gc);
        var solid = c.Px.Select(p => p.A > 0).ToArray(); for (int y = 0; y < 44; y++) for (int x = 0; x < 160; x++) { if (solid[y * 160 + x]) continue; int best = 99; for (int j = -6; j <= 6; j++) for (int k = -6; k <= 6; k++) if (x + k >= 0 && x + k < 160 && y + j >= 0 && y + j < 44 && solid[(y + j) * 160 + x + k]) best = Math.Min(best, j * j + k * k); if (best > 36 || x > 122 && weak) continue; c.Px[y * 160 + x] = (x > 122 ? Gold : Mag).WithAlpha((byte)(best < 7 ? 72 : best < 18 ? 44 : 22)); }
    }));

    /// <summary>Roll-up shutter with a painted record. Behind it: boards, drapes and the light of a stage.</summary>
    static PixelCanvas Shutter(bool idle) => PixelCanvas.Strip(Frames(idle ? 4 : 12, 128, 176, (c, i, t) =>
    {
        const int L0 = 17, R0 = 110, T0 = 37, B0 = 175; int step = idle ? 11 : i; double go = step < 2 ? 0 : Math.Min(1, 1 - Math.Pow(1 - (step - 1) / 9.0, 1.8)); if (step >= 10) go = 1; int lift = (int)Math.Round(go * (B0 - T0 - 5)) + (step == 1 ? 2 : 0), phase = idle ? i : 0; double shine = idle ? new[] { 0, .06, .1, .04 }[i] : 0;
        // The stage
        c.Shade(L0, T0, R0, B0, (x, y) =>
        {
            double dx = x + .5 - 64, dy = y - 44; if (y > 150) { bool seam = Math.Abs((dx / (y - 118) * 32) % 8) < .7; return seam ? C("8A4A2C") : Pick(Ramp("A9582F DE8A35 F7BC52"), 1 - Math.Abs(dx) / 60 + shine, x, y, 0); }
            if (Math.Abs(dx) > 33) { int f = ((int)Math.Abs(dx) + (int)(Math.Sin(y / 40.0) * 2)) % 7; return f < 2 ? C("5E1C40") : f < 5 ? C("8E2458") : C("B8386E"); } // drapes
            foreach (var (ox, lean) in new[] { (-22.0, .30), (0, 0.0), (22, -.30) }) { double off = Math.Abs(dx - ox - dy * lean), wide = 4 + dy * .1; if (off < wide) return Rgba.Lerp(C(off < wide * .5 ? "FCE3A0" : "F7BC52"), C("DE8A35"), Math.Clamp(dy / 130.0 - shine * 2, 0, .8)); }
            double d = Math.Sqrt(dx * dx + (y - 108) * (y - 108)); return Pick(Ramp("8A4028 A9582F DE8A35 F7BC52"), .95 - d / 90 + shine, x, y, 0);
        });
        if (go > .3) for (int k = 0; k < 7; k++) { int x = 36 + (int)(Hash(k, 1, 4) * 56), y = 60 + (int)((Hash(k, 2, 4) * 84 + phase * 3) % 84); c.Rect(x, y, 1 + k % 2, 1, C("FFF6DC")); } foreach (int x in new[] { 42, 64, 86 }) { c.Rect(x - 4, T0, 8, 7, Ink); c.Rect(x - 3, T0 + 5, 6, 2, C("FFF6DC")); }
        // Curtain of slats, picture and all, goes up into its drum
        int low = B0 - lift; c.Shade(L0, T0, R0, low, (x, y) =>
        {
            int sy = y + lift, s = (sy - T0) % 8; if (y > low - 5) return y == low - 4 ? C("FCE3A0") : y == low ? OldGold : (x + y) / 5 % 2 == 0 ? Gold : C("2B1A24"); double dx = x + .5 - 63.5, dy = sy + .5 - 100, d = Math.Sqrt(dx * dx + dy * dy); Rgba q = C("27414A");
            if (d < 37) q = d < 4 ? C("27414A") : d < 13 ? C("C98A3C") : d > 35 ? C("A8285E") : (int)d % 6 == 0 ? C("6A1A44") : Math.Abs(Math.Cos(Math.Atan2(dy, dx) - .8)) > .94 ? C("D0447E") : C("8E2458"); else if (Math.Abs(dy) < 26 && ((int)Math.Abs(dy) / 5) % 2 == 0) q = C("2F5A5C");
            return s == 0 ? Rgba.Lerp(q, Cream, .22) : s == 7 ? Rgba.Lerp(q, Ink, .65) : s > 4 ? Rgba.Lerp(q, Ink, .3) : q;
        });
        if (low < B0) for (int y = low + 1; y < Math.Min(B0, low + 4); y++) for (int x = L0; x <= R0; x++) c.Set(x, y, C("6B3530"));
        if (go == 0) { c.Rect(58, B0 - 12, 12, 5, Ink); c.Rect(59, B0 - 11, 10, 2, Steel[3]); }
        // Jambs, sill, drum housing
        foreach (int x in new[] { 1, 111 }) { c.Rect(x, 30, 16, 146, Wood[2]); c.Rect(x, 30, 2, 146, Wood[4]); c.Rect(x + 14, 30, 2, 146, Wood[0]); c.Rect(x + 5, 36, 6, 136, Red[1]); c.Rect(x + 5, 36, 1, 136, Red[3]); for (int k = 0; k < 6; k++) { int y = 46 + k * 22; bool on = go > 0 && (idle ? (k + i) % 2 == 0 : (k + step) % 3 != 0); c.Rect(x + 6, y, 4, 4, on ? C("FCE3A0") : C("8E6430")); c.Rect(x + 7, y + 1, 2, 2, on ? C("FFF6DC") : Gold); } }
        foreach (int x in new[] { L0 - 1, R0 + 1 }) c.Rect(x, T0, 1, B0 - T0 + 1, Gold);
        c.Rect(1, 12, 126, 25, Wood[1]); c.Shade(5, 15, 122, 33, (x, y) => Pick(Ramp("131E25 22323A 37505A 5F8086"), .95 - Math.Abs(y - 20) / 15.0, x, y, 0)); for (int x = 14; x < 120; x += 20) c.Rect(x, 15, 1, 19, Steel[1]); c.Rect(1, 12, 126, 2, Wood[4]); c.Rect(1, 34, 126, 2, Gold); c.Rect(1, 36, 126, 1, OldGold);
        // Lamp over it wakes up when the shutter moves
        c.Rect(54, 5, 20, 8, Ink); c.Rect(55, 6, 18, 6, step > 0 ? C("FCE3A0") : C("8E6430")); c.Rect(55, 6, 18, 1, step > 0 ? C("FFF6DC") : OldGold); c.Rect(51, 11, 26, 2, Gold); foreach (int x in new[] { 60, 67 }) c.Rect(x, 5, 1, 7, Ink);
        c.Outline(Ink); if (step > 0) Halo(c, 64, 8, 22, C("F2B134"), 80, 3);
    }));

    // ---------- loose pieces ----------

    /// <summary>Walkable top is row 0. The chains belong at x 8 to 15 and 112 to 119, where the clamps sit.</summary>
    static PixelCanvas Riser()
    {
        var c = new PixelCanvas(128, 22); c.Rect(0, 0, 128, 1, C("FFD777")); c.Rect(0, 1, 128, 1, Gold); c.Rect(0, 2, 128, 1, Ink); c.Rect(1, 3, 126, 8, Wood[3]); c.Rect(1, 3, 126, 1, Wood[4]); for (int x = 24; x < 120; x += 20) c.Rect(x, 4, 1, 7, Wood[1]); c.Rect(1, 10, 126, 1, Wood[1]);
        c.Rect(4, 11, 120, 1, Ink); c.Rect(5, 12, 118, 2, Steel[3]); c.Rect(5, 12, 118, 1, Steel[4]); c.Rect(5, 18, 118, 2, Steel[2]); for (int x = 18; x < 110; x++) { int k = (x - 18) % 12, y = k < 6 ? 13 + k : 24 - k; if (y is > 13 and < 18) c.Rect(x, y, 2, 1, Steel[3]); }
        foreach (int x in new[] { 0, 122 }) { c.Rect(x, 2, 6, 10, OldGold); c.Rect(x, 2, 6, 1, Gold); }
        foreach (int x in new[] { 7, 111 }) { c.Rect(x, 2, 10, 18, Ink); c.Rect(x + 1, 3, 8, 16, Steel[2]); c.Rect(x + 1, 3, 2, 16, Steel[4]); c.Rect(x + 3, 5, 4, 4, Gold); c.Rect(x + 4, 6, 2, 2, Ink); c.Rect(x + 3, 13, 4, 4, Gold); c.Rect(x + 4, 14, 2, 2, Ink); }
        for (int x = 6; x < 122; x++) if (c.Get(x, 20).A == 0) c.Set(x, 20, Ink); return c;
    }

    static PixelCanvas RiserChain()
    {
        var c = new PixelCanvas(8, 64); for (int o = -16; o < 64; o += 16)
        {   // One open link from the front, one seen from the side: 16 rows, four times.
            c.Rect(2, o, 4, 1, Steel[4]); c.Rect(1, o + 1, 2, 7, Steel[4]); c.Rect(5, o + 1, 2, 7, Steel[2]); c.Rect(2, o + 8, 4, 1, Steel[3]); c.Rect(3, o + 7, 2, 11, Steel[3]); c.Rect(3, o + 7, 1, 11, Steel[4]);
        }
        var solid = c.Px.Select(p => p.A > 0).ToArray(); bool S(int x, int y) => x is >= 0 and < 8 && solid[(y + 64) % 64 * 8 + x]; for (int y = 0; y < 64; y++) for (int x = 0; x < 8; x++) if (!S(x, y) && (S(x - 1, y) || S(x + 1, y) || S(x, y - 1) || S(x, y + 1))) c.Set(x, y, Ink); return c;
    }

    static PixelCanvas TallWall()
    {
        var c = new PixelCanvas(48, 224); c.Fill(Ink); var bodies = new[] { Ramp("14292D 1D4243 286060 3C8A80"), Ramp("251030 42204A 5E3062 8A4E88"), Ramp("33141F 5A1F38 7E2A4C B04470"), Ramp("14292D 1D4243 286060 3C8A80") }; int y0 = 0, n = 0;
        foreach (int h in new[] { 50, 60, 46, 68 })
        {
            var m = bodies[n]; c.Rect(4, y0 + 1, 40, h - 2, m[1]); c.Shade(7, y0 + 5, 40, y0 + h - 6, (x, y) => (x + y) % 6 == 0 && (x - y) % 4 == 0 ? m[1] : m[2]); c.Rect(4, y0 + 1, 40, 3, Steel[2]); c.Rect(4, y0 + 1, 40, 1, Steel[4]); c.Rect(4, y0 + h - 4, 40, 3, Steel[2]); c.Rect(4, y0 + h - 4, 40, 1, Steel[3]);
            foreach (var (x, y) in new[] { (4, y0 + 1), (38, y0 + 1), (4, y0 + h - 7), (38, y0 + h - 7) }) { c.Rect(x, y, 6, 6, Steel[3]); c.Rect(x, y, 6, 1, Steel[4]); c.Rect(x + 2, y + 2, 2, 2, Ink); }
            int my = y0 + h / 2; if (n % 2 == 0) { c.Rect(15, my - 5, 18, 10, Ink); c.Rect(16, my - 4, 16, 8, Steel[1]); c.Rect(18, my - 2, 12, 3, Steel[4]); c.Rect(18, my, 12, 1, Steel[2]); } else { c.Rect(4, my - 1, 40, 2, Ink); foreach (int x in new[] { 11, 29 }) { c.Rect(x, my - 5, 8, 10, Ink); c.Rect(x + 1, my - 4, 6, 8, Steel[3]); c.Rect(x + 2, my - 2, 4, 4, Gold); } }
            if (n == 1) { c.Rect(17, y0 + 11, 14, 9, C("D9C39C")); c.Rect(19, y0 + 14, 10, 1, C("8A5A6A")); c.Rect(19, y0 + 16, 7, 1, C("8A5A6A")); } if (n == 3) { c.Ellipse(new(24, y0 + 17), 7, 7, Gold); c.Ellipse(new(24, y0 + 17), 5, 5, m[0]); c.Ellipse(new(24, y0 + 17), 2, 2, Mag); }
            y0 += h; n++;
        }
        // Gold grip strips: the sides a hand can hold.
        foreach (int s in new[] { 0, 1 }) for (int y = 0; y < 224; y++) { int k = y % 16; void P(int e, Rgba q) => c.Set(s == 0 ? e : 47 - e, y, q); bool notch = k is 14 or 15; P(0, notch ? OldGold : C("FFD777")); P(1, notch ? Ink : Gold); P(2, notch ? Ink : OldGold); P(3, Ink); }
        c.Rect(0, 0, 48, 1, C("FFD777")); c.Rect(0, 1, 48, 1, Gold); c.Rect(3, 2, 42, 1, Ink); return c;
    }

    static PixelCanvas Rail()
    {
        var c = new PixelCanvas(960, 12); c.Shade(0, 0, 959, 11, (x, y) => y switch { 0 => C("7C9A9A"), 1 => Steel[2], 2 or 3 => Steel[1], 4 => Ink, 5 or 6 => C("070C10"), 7 => C("37505A"), 8 or 9 => Steel[1], 10 => Steel[0], _ => Ink });
        for (int x = 0; x < 960; x += 64) { c.Rect(x + 30, 1, 4, 3, C("8E6430")); c.Rect(x + 31, 2, 2, 1, Ink); c.Rect(x + 30, 8, 4, 2, C("8E6430")); if (x > 0) c.Rect(x, 0, 1, 11, Steel[0]); }
        foreach (int x in new[] { 0, 950 }) { c.Rect(x, 0, 10, 12, Ink); c.Rect(x + 1, 0, 8, 11, OldGold); c.Rect(x + 1, 0, 8, 1, Gold); c.Rect(x + 4, 3, 2, 5, Ink); } return c;
    }

    static PixelCanvas Cassette()
    {
        const int W = 26, H = 18; var face = new PixelCanvas(W, H); face.Rect(0, 0, W, H, Mag); face.Rect(0, 0, W, 1, C("FF8FC0")); face.Rect(0, H - 1, W, 1, C("8E1B52")); face.Rect(0, 1, 1, H - 2, C("FF6FA8")); face.Rect(W - 1, 1, 1, H - 1, C("8E1B52")); foreach (var (x, y) in new[] { (0, 0), (W - 1, 0), (0, H - 1), (W - 1, H - 1) }) face.Erase(x, y);
        face.Rect(3, 2, 20, 10, Gold); face.Rect(3, 2, 20, 1, C("FCE3A0")); face.Rect(5, 4, 16, 1, C("A06A2C")); face.Rect(6, 6, 14, 5, Ink); foreach (int x in new[] { 7, 15 }) { face.Rect(x, 6, 4, 5, Cream); face.Rect(x + 1, 7, 2, 3, Ink); } face.Rect(12, 8, 2, 2, C("96603E")); face.Poly(new Pt[] { new(7, 14), new(19, 14), new(21, 18), new(5, 18) }, C("A01A58")); face.Rect(9, 16, 2, 1, Ink); face.Rect(15, 16, 2, 1, Ink);
        return PixelCanvas.Strip(Frames(8, 32, 28, (c, i, t) =>
        {
            double cos = Math.Cos(t * Tau), sin = Math.Sin(t * Tau); int half = Math.Max(1, (int)Math.Round(Math.Abs(cos) * W)), edge = (int)Math.Round(Math.Abs(sin) * 5), total = half < 4 ? edge + 1 : half + edge, y0 = 5 + new[] { 0, 0, 1, 1, 2, 1, 1, 0 }[i], x0 = 16 - total / 2;
            bool right = sin * cos > 0; int fx = right ? x0 + edge : x0; if (half >= 4) for (int x = 0; x < half; x++) for (int y = 0; y < H; y++) { int u = Math.Min(W - 1, (int)((x + .5) * W / half)); c.Set(fx + x, y0 + y, face.Get(u, y)); }
            if (edge > 0) { int ex = half < 4 ? x0 : right ? x0 : x0 + half; int ew = half < 4 ? edge + 1 : edge; c.Rect(ex, y0 + 1, ew, H - 2, C("9A1A56")); c.Rect(ex, y0 + 1, 1, H - 2, C("E05A94")); c.Rect(ex + ew / 2, y0 + 3, 1, H - 6, C("5E1038")); c.Rect(ex, y0 + 2, ew, 9, C("B9853A")); c.Rect(ex, y0 + 2, 1, 9, C("FCE3A0")); }
            if (i is 0 or 1 or 7) { int gx = i == 7 ? 4 : i == 0 ? 12 : 20; for (int y = 0; y < H; y++) for (int k = 0; k < 3; k++) { int x = 3 + gx + k - y / 2; if (c.Get(x, y0 + y).A > 0 && x > x0) c.Set(x, y0 + y, Rgba.Lerp(c.Get(x, y0 + y), C("FFF6DC"), .6)); } }
            c.Outline(Ink); if (i is 1 or 2 or 5) { int sx = i == 1 ? 27 : i == 2 ? 22 : 6, sy = i == 5 ? 8 : 5, r = i == 2 ? 1 : 3; c.Rect(sx - r, sy, r * 2 + 1, 1, C("FFF6DC")); c.Rect(sx, sy - r, 1, r * 2 + 1, C("FFF6DC")); }
        }));
    }

    static PixelCanvas Marker() => PixelCanvas.Strip(Frames(6, 24, 24, (c, i, t) =>
    {
        int y = 1 + new[] { 0, 1, 3, 5, 3, 1 }[i], squash = i == 3 ? 1 : 0; c.Rect(8 - squash, y, 8 + squash * 2, 8 - squash, Gold); c.Rect(8 - squash, y, 8 + squash * 2, 1, C("FCE3A0")); c.Rect(8 - squash, y, 2, 8 - squash, C("FFD777")); c.Rect(14 + squash, y, 2, 8, OldGold);
        for (int k = 0; k < 9; k++) { int hw = 9 - k; c.Rect(12 - hw, y + 8 - squash + k, hw * 2, 1, Gold); c.Rect(12 - hw, y + 8 - squash + k, 2, 1, C("FFD777")); c.Rect(12 + hw - 2, y + 8 - squash + k, 2, 1, OldGold); } c.Rect(3, y + 8 - squash, 5 - squash, 1, C("FCE3A0")); c.Outline(Ink);
    }));

    /// <summary>Mat seen from the front edge, with a cross of tape in its middle.</summary>
    static PixelCanvas FloorMat()
    {
        var c = new PixelCanvas(160, 8); c.Shade(0, 0, 159, 7, (x, y) =>
        {
            int inset = 7 - y, e = Math.Min(x, 159 - x) - inset; if (e < 0) return Rgba.Clear; if (y == 7) return OldGold; if (y == 0) return C("FFF0C0"); if (e < 3) return C("FFD777"); double dx = x + .5 - 80, off = Math.Min(Math.Abs(dx - (y - 3.5) * 5.5), Math.Abs(dx + (y - 3.5) * 5.5));
            if (y == 1 || y == 6 && Math.Abs(dx) > 26) return Gold; return off < 3.6 ? C("FFF6DC") : Math.Abs(dx) < 26 ? C("8A5A24") : ((x + y * 2) / 8 & 1) == 0 ? C("D8982C") : C("B87A28");
        }); return c;
    }

    /// <summary>A table with the floor of the Shrine in small: planks, dance tiles, blocks.</summary>
    static PixelCanvas ModelBase()
    {
        var c = new PixelCanvas(352, 20); c.Shade(0, 0, 351, 19, (x, y) =>
        {
            int e = Math.Min(x, 351 - x); if (y < 14 && e < 2) return Ink; if (y == 0) return C("F4CF86"); if (y == 1) return C("C98C45"); if (y < 5) return x % 20 == 0 ? Wood[0] : y == 4 ? Wood[1] : x / 20 % 3 == 0 ? Wood[3] : Wood[2]; if (y == 5) return Ink;
            if (y < 11) { int k = x % 14; return k is 0 or 1 ? Stone[0] : y == 6 ? Rgba.Lerp(C(new[] { "7E2450", "8C6230", "245E5A", "4E2A50" }[x / 14 % 4]), Cream, .3) : C(new[] { "7E2450", "8C6230", "245E5A", "4E2A50" }[x / 14 % 4]); } if (y == 11) return Ink;
            if (y == 12) return C("A87848"); if (y < 16) return y == 15 ? Wood[1] : Wood[3]; int leg = Math.Min(Math.Abs(e - 14), Math.Abs(e - 122)); return leg < 7 ? (y == 19 || leg == 6 ? Ink : Wood[2]) : y == 16 ? Ink : Rgba.Clear;
        }); return c;
    }

    static PixelCanvas ModelDevices()
    {
        var makers = new Action<PixelCanvas>[] { ToyRelics, ToyArcade, ToyJukebox, ToyCloset, ToyBook }; var glow = new[] { C("7FE0C8"), C("6FB8FF"), Mag, C("F7BC52"), C("FCE3A0") }; var all = new List<PixelCanvas>();
        for (int k = 0; k < 5; k++)
        {
            var lit = new PixelCanvas(64, 80); makers[k](lit); lit.Rect(14, 74, 36, 6, Wood[2]); lit.Rect(14, 74, 36, 1, Gold); lit.Rect(14, 78, 36, 1, Wood[0]); lit.Outline(Ink); for (int x = 14; x < 50; x++) lit.Set(x, 79, Ink);
            // Asleep: the same shape in teal shadow, still clear enough to know it by.
            var dim = new PixelCanvas(64, 80); for (int i = 0; i < dim.Px.Length; i++) { var p = lit.Px[i]; if (p.A == 0) continue; double v = (p.R * .3 + p.G * .59 + p.B * .11) / 255; var night = Pick(Ramp("0B1418 16272E 22393F 34545A 4C7274"), v * 1.05, 0, 0, 0); dim.Px[i] = Rgba.Lerp(night, p, .16); }
            Halo(lit, 32, 42, 34, glow[k], 66, 3); all.Add(dim); all.Add(lit);
        }
        return PixelCanvas.Strip(all);
    }

    static void ToyRelics(PixelCanvas c)
    {
        c.Rect(11, 22, 42, 52, Wood[3]); c.Rect(11, 22, 1, 52, Wood[4]); c.Rect(52, 22, 1, 52, Wood[1]); c.Rect(14, 24, 36, 47, C("173138")); foreach (int y in new[] { 38, 54, 70 }) { c.Rect(13, y, 38, 2, Wood[4]); c.Rect(13, y, 38, 1, Gold); foreach (int x in new[] { 22, 32, 42 }) c.Ellipse(new(x, y - 6), 5.5, 6, C("275058")); }
        c.Ellipse(new(22, 34), 3.4, 3.6, C("35B5A2")); c.Rect(21, 28, 2, 3, C("BFF5E6")); c.Rect(20, 28, 4, 1, Gold);
        c.Rect(28, 33, 9, 4, Gold); foreach (int x in new[] { 28, 32, 36 }) c.Rect(x, 30, 1, 3, Gold); c.Set(32, 29, Mag); c.Set(33, 35, Mag);
        c.Ellipse(new(40.6, 32), 2.4, 2.4, C("E0508C")); c.Ellipse(new(44, 32), 2.4, 2.4, C("E0508C")); c.Poly(new Pt[] { new(38, 33), new(46.6, 33), new(42.3, 38) }, C("E0508C")); c.Set(40, 31, Cream);
        c.Ellipse(new(22, 49.5), 4, 4, Gold); c.Ellipse(new(22, 49.5), 2.4, 2.4, OldGold); c.Limb(new(29, 53), new(35, 44), 1.2, .9, C("8FC4FF")); c.Ellipse(new(42, 50.5), 3.4, 3.4, Gold); c.Ellipse(new(42, 50.5), 1.8, 1.8, C("173138")); c.Rect(41, 44, 3, 3, C("7FE0C8"));
        c.Rect(18, 63, 11, 7, C("C93A72")); c.Rect(18, 63, 11, 1, C("FF8FC0")); c.Rect(20, 66, 2, 2, Cream); c.Rect(25, 66, 2, 2, Cream); c.Ellipse(new(40.5, 66), 3.5, 4, C("CFE4FF")); c.Rect(36, 68, 9, 2, C("7FA8D8"));
        Roof(c, 32, 12, 29, 10, Ramp("0C171D 13262C 1C393E 2D5A5C"), Gold, .3, 5); c.Ellipse(new(32, 19), 3, 3, Gold); c.Ellipse(new(32, 19), 1.5, 1.5, C("7FE0C8"));
    }

    static void ToyArcade(PixelCanvas c)
    {
        c.Poly(new Pt[] { new(13, 3), new(51, 3), new(53, 20), new(49, 44), new(53, 50), new(53, 74), new(11, 74), new(11, 50), new(15, 44), new(11, 20) }, (x, _) => x < 15 ? C("3C9488") : x > 48 ? C("134A48") : C("1F5A58")); c.Rect(14, 4, 36, 13, Gold); c.Rect(15, 5, 34, 11, C("C22A68")); c.Rect(15, 5, 34, 1, C("FF8FC0"));
        foreach (int s in new[] { -1, 1 }) c.Limb(new(32 - s * 9, 14), new(32 + s * 9, 7), 1.1, .8, Cream); c.Rect(15, 21, 34, 23, Ink); c.Shade(17, 23, 46, 41, (x, y) => y > 38 ? C("5E3462") : y == 38 ? C("FF8FC0") : Pick(Ramp("1D3A6E 2C5E9A 4A90C8"), (y - 23) / 16.0, x, y, 0)); c.Ellipse(new(32, 27), 3, 3, C("F7E3A0"));
        foreach (int s in new[] { -1, 1 }) { int x = 32 + s * 8; var q = s < 0 ? C("7FE0C8") : C("2A1430"); c.Rect(x - 2, 32, 5, 4, q); c.Rect(x - 2, 36, 2, 2, q); c.Rect(x + 1, 36, 2, 2, q); c.Rect(x - 1, 28, 4, 4, s < 0 ? Gold : Mag); c.Line(new(x - s * 3, 34), new(x - s * 6, 30), Cream); }
        c.Poly(new Pt[] { new(15, 46), new(49, 46), new(54, 54), new(10, 54) }, Wood[3]); c.Rect(10, 54, 44, 2, Gold); c.Rect(20, 47, 1, 5, C("B9B4A8")); c.Ellipse(new(20.5, 46), 2.4, 2.4, Mag); foreach (var (x, q) in new[] { (30, Gold), (37, C("35B5A2")), (44, Cream) }) c.Rect(x, 49, 4, 2, q);
        c.Rect(22, 59, 20, 13, Ink); c.Rect(23, 60, 18, 11, C("22303A")); foreach (int x in new[] { 26, 34 }) { c.Rect(x, 62, 4, 6, C("8E1B52")); c.Rect(x + 1, 63, 1, 4, Gold); } c.Rect(16, 58, 2, 15, C("C93A72")); c.Rect(46, 58, 2, 15, C("C93A72"));
    }

    static void ToyJukebox(PixelCanvas c)
    {
        c.Shade(8, 5, 55, 73, (x, y) => { double u = Math.Abs(x + .5 - 32), d = 22 - u; if (y < 28) d = Math.Min(d, (1 - Math.Sqrt(Math.Pow((x + .5 - 32) / 22, 2) + Math.Pow((28 - y) / 23.0, 2))) * 22); if (d < 0) return Rgba.Clear; if (d < 1.6) return Wood[4]; if (d < 5.4 && y < 66) return d is > 2.6 and < 4 ? C("FFF0C0") : (y / 12 + (x < 32 ? 0 : 1)) % 2 == 0 ? Mag : Gold; return d < 6.6 ? Wood[0] : Red[1]; });
        c.Ellipse(new(32, 27), 14, 15, C("2A1430")); c.Ellipse(new(32, 27), 12.5, 12.5, (u, v) => (int)(Math.Sqrt(u * u + v * v) * 12) % 3 == 0 ? C("2A3A44") : C("111A20")); c.Ellipse(new(32, 27), 7.5, 7.5, Gold); foreach (int s in new[] { -1, 1 }) { c.Limb(new(32 + s * 2, 25), new(32 + s * 5, 23), 1.3, .8, Ink); } c.Poly(new Pt[] { new(29, 24), new(35, 24), new(34, 30), new(32, 33), new(30, 30) }, Ink); c.Limb(new(23, 35), new(41, 19), 1, 1, Mag);
        c.Rect(16, 43, 32, 9, C("22303A")); c.Rect(16, 43, 32, 1, C("6D8F92")); for (int k = 0; k < 8; k++) c.Rect(18 + k % 4 * 7, 45 + k / 4 * 3, 5, 2, k % 3 == 0 ? Gold : k % 3 == 1 ? C("35B5A2") : C("C93A72")); c.Rect(18, 54, 28, 16, Ink); for (int x = 19; x < 45; x += 4) c.Rect(x, 55, 2, 14, Red[2]); c.Ellipse(new(32, 62), 5.5, 5.5, Gold); c.Ellipse(new(32, 62), 3, 3, Mag); c.Rect(29, 2, 6, 4, Gold); c.Rect(9, 70, 46, 4, Wood[2]); c.Rect(9, 70, 46, 1, Gold);
    }

    static void ToyCloset(PixelCanvas c)
    {
        c.Rect(15, 24, 34, 50, Wood[3]); c.Shade(18, 27, 45, 63, (x, y) => Pick(Warm, .95 - Math.Abs(x - 32) / 34.0 - Math.Abs(y - 40) / 60.0, x, y, 0)); c.Rect(18, 36, 28, 1, Wood[4]); c.Rect(18, 37, 28, 1, Warm[1]); c.Poly(new Pt[] { new(27, 28), new(37, 28), new(38, 35), new(26, 35) }, Red[1]); c.Rect(26, 32, 12, 2, Mag); c.Rect(22, 34, 20, 2, Red[4]); c.Line(new(37, 32), new(42, 28), C("35B5A2")); c.Rect(18, 40, 28, 1, C("FCE3A0"));
        foreach (var (x, h, a, b) in new[] { (19, 21, "35B5A2", "1F7A70"), (26, 19, "C93A72", "922456"), (33, 18, "C9803A", "9A5A35"), (40, 20, "F3E3C3", "D9C39C") }) { c.Rect(x, 42, 6, h, C(b)); c.Rect(x, 42, 2, h, C(a)); c.Rect(x, 42 + h - 2, 6, 2, Gold); c.Rect(x + 2, 40, 1, 2, Ink); c.Rect(x + 5, 44, 1, h - 2, Ink); }
        c.Rect(15, 64, 34, 10, Wood[2]); c.Rect(15, 64, 34, 1, Wood[4]); c.Rect(18, 66, 28, 6, Red[1]); c.Rect(30, 68, 4, 2, Gold); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 9; k++) { int x = s < 0 ? 14 - k : 49 + k, y0 = 25 - k / 4, y1 = 71 + k / 4; for (int y = y0; y <= y1; y++) c.Set(x, y, k == 0 ? Warm[3] : k == 8 || y == y0 || y == y1 ? Wood[4] : k == 1 || k == 7 ? Wood[3] : s < 0 ? Red[2] : Red[1]); }
        c.Ellipse(new(53.5, 42), 3, 9, Gold); c.Ellipse(new(53.5, 42), 2, 7.6, (u, v) => u + v < 0 ? C("BFE0D8") : C("3F8088")); for (int k = 0; k < 3; k++) c.Ellipse(new(10.5, 34 + k * 9), 2.4, 3, Gold);
        for (int x = 8; x < 56; x++) { double u = Math.Abs(x + .5 - 32) / 24; int y = (int)Math.Round(21 - 7 * Math.Pow(Math.Cos(Math.Min(1, u * 1.35) * Math.PI / 2), 2) - 2 * Math.Pow(u, 6)); c.Rect(x, y, 1, 25 - y, Red[2]); c.Rect(x, y, 1, 1, Red[4]); c.Rect(x, y + 3, 1, 1, Gold); } c.Ellipse(new(32, 20), 2.5, 2.5, Gold);
        c.Rect(21, 1, 22, 12, Gold); c.Rect(22, 2, 20, 10, C("2A1430")); c.Rect(31, 3, 3, 1, Cream); c.Rect(33, 4, 1, 2, Cream); c.Set(32, 5, Cream); c.Line(new(32, 6), new(25, 9), Cream); c.Line(new(32, 6), new(39, 9), Cream); c.Rect(25, 10, 15, 1, Cream);
    }

    /// <summary>Glossary: a big open book on a lectern. Lines and a few signs, no letters.</summary>
    static void ToyBook(PixelCanvas c)
    {
        c.Poly(new Pt[] { new(27, 50), new(37, 50), new(40, 74), new(24, 74) }, (x, _) => x < 28 ? Red[3] : x > 36 ? Red[0] : Red[1]); c.Ellipse(new(32, 61), 3, 3, Gold); c.Rect(10, 47, 44, 5, Wood[3]); c.Rect(10, 47, 44, 1, Gold); c.Rect(10, 51, 44, 1, Wood[1]);
        double Top(int x) { double u = Math.Abs(x + .5 - 32) / 28; return 15 - 5 * Math.Sin(Math.Min(1, u) * Math.PI * .85) + 3 * u; }
        for (int x = 4; x < 60; x++) { int y = (int)Math.Round(Top(x)); double u = Math.Abs(x + .5 - 32); c.Rect(x, y + 3, 1, 34, u > 26 ? C("8E1B52") : Mag); if (u > 26) continue; c.Rect(x, y + 1, 1, 33, u < 2 ? C("B9A084") : u < 5 ? C("D9C39C") : Cream); c.Set(x, y + 33, C("B9A084")); c.Set(x, y + 31, C("D9C39C")); }
        for (int k = 0; k < 7; k++) for (int x = 38; x < (k % 3 == 2 ? 48 : 55); x++) c.Set(x, (int)Math.Round(Top(x)) + 6 + k * 3 + (k > 2 ? 1 : 0), k == 0 ? Mag : C("8A6A6A")); for (int k = 4; k < 7; k++) for (int x = 10; x < (k == 6 ? 19 : 26); x++) c.Set(x, (int)Math.Round(Top(x)) + 11 + k * 3, C("8A6A6A"));
        c.Rect(20, 15, 1, 10, C("1F7A70")); c.Rect(21, 15, 4, 2, C("1F7A70")); c.Ellipse(new(18.5, 25), 2.8, 2.2, C("1F7A70")); c.Poly(Enumerable.Range(0, 10).Select(k => { double a = k * Math.PI / 5, d = k % 2 == 0 ? 4.4 : 1.8; return new Pt(12.5 + Math.Sin(a) * d, 18.5 - Math.Cos(a) * d); }).ToList(), Gold);
        c.Rect(31, 16, 2, 30, C("9A7A68")); c.Rect(33, 44, 3, 12, Gold); c.Rect(33, 54, 1, 2, OldGold); c.Rect(35, 54, 1, 3, Gold);
    }

    /// <summary>Three widths, five lengths, no blending.</summary>
    static PixelCanvas LightCone()
    {
        var c = new PixelCanvas(96, 352); c.Shade(0, 0, 95, 351, (x, y) =>
        {
            double hw = 9 + 39 * Math.Pow(y / 351.0, 1), u = Math.Abs(x + .5 - 48) / hw; if (u > 1) return Rgba.Clear; int inner = u < .42 ? 3 : u < .74 ? 2 : 1, down = 5 - Math.Min(4, y * 5 / 352); return C(inner == 3 ? "FCE3A0" : inner == 2 ? "F7BC52" : "F2A03C").WithAlpha((byte)(inner * (7 + down * 3)));
        }); return c;
    }

    // ---------- card art for the interface ----------

    /// <summary>Free label field: 220 x 28 px at (14, 8). Reels of 16 px go to (80, 38) and (152, 38), centered on (88, 46) and (160, 46).</summary>
    static PixelCanvas Card()
    {
        var c = new PixelCanvas(248, 60); c.Shade(0, 0, 247, 59, (x, y) => { int e = Math.Min(Math.Min(x, 247 - x), Math.Min(y, 59 - y)), k = Math.Min(x, 247 - x) + Math.Min(y, 59 - y); if (k < 4) return Rgba.Clear; return e < 2 || k < 6 ? Gold : e == 2 || k < 7 ? C("2A3F48") : C("0F1B21"); });
        // Stripe runs under the label and behind the window
        c.Rect(3, 40, 242, 11, Mag); c.Rect(3, 40, 242, 1, C("FF8FC0")); c.Rect(3, 50, 242, 1, C("8E1B52")); c.Rect(3, 53, 242, 1, C("8E1B52"));
        c.Rect(12, 6, 224, 32, C("2A3F48")); c.Rect(13, 7, 222, 30, C("8E6430")); c.Rect(14, 8, 220, 28, C("121F26"));
        c.Rect(72, 37, 104, 19, Ink); c.Rect(73, 38, 102, 17, Gold); c.Rect(74, 39, 100, 15, C("070D11"));
        // Wound tape: more on the left
        c.Shade(74, 39, 173, 53, (x, y) => { double a = Math.Sqrt(Math.Pow(x + .5 - 88, 2) + Math.Pow(y + .5 - 46, 2)), b = Math.Sqrt(Math.Pow(x + .5 - 160, 2) + Math.Pow(y + .5 - 46, 2)); return a < 21 ? (int)a % 4 == 0 ? C("3A2430") : C("55322E") : b < 13 ? (int)b % 4 == 0 ? C("3A2430") : C("55322E") : Rgba.Clear; }); c.Rect(118, 42, 14, 1, C("3F5C60")); c.Rect(121, 45, 8, 1, C("3F5C60")); c.Rect(118, 48, 14, 1, C("3F5C60")); // scale marks
        foreach (int x in new[] { 6, 238 }) foreach (int y in new[] { 7, 52 }) { c.Rect(x, y, 4, 3, C("8E6430")); c.Rect(x + 1, y + 1, 2, 1, Ink); }
        foreach (int x in new[] { 50, 60, 184, 194 }) { c.Rect(x, 43, 5, 5, Ink); c.Rect(x + 1, 44, 3, 3, C("2A3F48")); } return c;
    }

    static PixelCanvas CardReel() => PixelCanvas.Strip(Frames(4, 16, 16, (c, i, t) => c.Ellipse(new(8, 8), 7.5, 7.5, (u, v) => { double d = Math.Sqrt(u * u + v * v) * 7.5, k = (((Math.Atan2(v, u) - t * Tau / 3) / Tau * 3) % 1 + 1) % 1; return d > 6.4 ? C("B9A98C") : d < 1.6 ? Mag : d < 3 ? Cream : k < .34 ? Cream : C("0B1418"); })));

    // ---------- run, checks and review shots ----------

    public static void Run(string root, string prev)
    {
        var L = Build(root); L.Check(); string ui = Path.Combine(root, "Assets", "Art", "UI", "Resources", "UI"); var card = Card(); var reel = CardReel(); card.SavePng(Path.Combine(ui, "tutorial_card.png")); reel.SavePng(Path.Combine(ui, "tutorial_reel.png"));
        void Size(string n, PixelCanvas a, int w, int h) { if (a.Width != w || a.Height != h) throw new Exception($"{n}: {a.Width}x{a.Height}, expected {w}x{h}"); }
        foreach (var (f, w, h, n) in Loose) Size(f, L.Art(f + ".png"), w * n, h); Size("tape_deck", L.Art("tape_deck.png"), 128 * 8, 112); Size("gate", L.Art("gate.png"), 128 * 12, 176); Size("gate_idle", L.Art("gate_idle.png"), 128 * 4, 176); Size("tutorial_card", card, 248, 60); Size("tutorial_reel", reel, 64, 16);
        foreach (var (n, a) in L.Files.Select(f => (f, L.Art(f))).Append(("tutorial_card", card)).Append(("tutorial_reel", reel))) if (a.Px.Any(q => q.A > 0 && q.R > 225 && Math.Abs(q.G - 0x3B) < 28 && Math.Abs(q.B - 0x30) < 28)) throw new Exception($"tutorial_room/{n} uses the telegraph red");
        for (int y = 8; y < 36; y++) for (int x = 14; x < 234; x++) if (card.Get(x, y) != card.Get(14, 8)) throw new Exception("tutorial_card: the label field is not empty");
        Shots(root, prev, L, card, reel);
    }

    static PixelCanvas Cell(PixelCanvas a, int i, int w) { var o = new PixelCanvas(w, a.Height); for (int y = 0; y < a.Height; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = a.Get(i * w + x, y); return o; }

    static void Shots(string root, string prev, Location L, PixelCanvas card, PixelCanvas reel)
    {
        var funky = EmoRun.Actor(root, "funky/funky_idle.png", 192, 0); var hang = EmoRun.Actor(root, "funky/funky_wall_hang.png", 192, 0); var doll = EmoRun.Actor(root, "dummy/dummy_idle.png", 128, 0);
        void Save(PixelCanvas m, string n) { m.SavePng(Path.Combine(prev, n + ".png")); m.Upscale(2).SavePng(Path.Combine(prev, n + "@2x.png")); }
        void Shot(string tag, double cx, int tick, double fx, double bx, int gate = 0, bool course = false, bool model = false, bool bare = false) => Save(L.Mock(cx, 3.625, tick, (s, X, Y) =>
        {
            void Put(string f, double x, double y, int w, int i = 0, bool top = false) { var a = Cell(L.Art(f), i, w); s.Blit(a, X(x) - w / 2, Y(y) - (top ? 0 : a.Height)); }
            void Funky(PixelCanvas a, double x, double y) { if (a != null) s.Blit(a, X(x) - 96, Y(y) - a.Height + 8); else StandIn.Funky(s, X(x), Y(y)); }
            if (bare) return; if (model) { Put("cone.png", fx + 3.5, 0, 96); Put("model_base.png", 15, 0, 352); for (int k = 0; k < 5; k++) Put("model_devices.png", 10.8 + k * 2.1, .625, 64, k * 2 + (k is 0 or 2 or 4 ? 1 : 0)); Funky(funky, 18.9, 0); return; }
            if (course)
            {
                foreach (var (x, y) in new[] { (cx - 4.5, 2.2), (cx - .2, 3.6) }) { foreach (double o in new[] { -1.625, 1.625 }) for (double h = y; h < 9.5; h += 2) Put("riser_chain.png", x + o, h, 8); Put("riser_platform.png", x, y, 128, 0, true); }
                Put("tall_wall.png", cx + 5, 0, 48); Put("mat.png", cx - 8, -.1, 160); Put("cassette.png", cx - 5.2, 2.9, 32, 0); Put("cassette.png", cx + .6, 4.3, 32, 1); Put("cassette.png", cx + 8, 1, 32, 7); Put("marker.png", cx + .6, 5.4, 24, 2); Funky(funky, cx - 4.1, 2.2); Funky(hang, cx + 3.95, 3.0); return;
            }
            Put("rail.png", 15, 0, 960, 0, true); if (doll != null) s.Blit(doll, X(bx) - 64, Y(0) - doll.Height + 8); else StandIn.Goat(s, X(bx), Y(0)); Funky(funky, fx, 0);
        }, p => p.id == "gate" ? gate : null), "tutorial_room" + tag);
        Shot("_left", 10, 20, 5.6, 12.6); Shot("", 15, 45, 9.6, 18); Shot("_right", 20, 70, 20, 24.6, 11); Shot("_course", 15, 30, 0, 0, 0, true); Shot("_model", 15, 60, 14, 0, 0, false, true); Shot("_bare", 15, 60, 0, 0, 5, bare: true);
        // Loose pieces on a flat ground
        var o = new PixelCanvas(640, 560); o.Fill(C("2A2A36")); int y0 = 4; void Row(PixelCanvas a) { o.Blit(a, 4, y0); y0 += a.Height + 5; } Row(L.Art("model_devices.png")); Row(L.Art("cassette.png")); Row(L.Art("marker.png")); Row(L.Art("model_base.png")); Row(L.Art("riser_platform.png")); Row(L.Art("mat.png")); Row(L.Art("rail.png"));
        for (int k = 0; k < 8; k++) o.Blit(Cell(L.Art("lava_lamp.png"), k, 36), 4 + k * 38, y0); y0 += 77; for (int k = 0; k < 3; k++) o.Blit(Cell(L.Art("ceiling_fan.png"), k * 3, 112), 4 + k * 114, y0); y0 += 50; o.Blit(Cell(L.Art("neon.png"), 0, 160), 4, y0);
        o.Blit(L.Art("tall_wall.png"), 570, 330); o.Blit(L.Art("riser_chain.png"), 550, 330); o.Blit(L.Art("riser_chain.png"), 550, 394); o.Blit(L.Art("cone.png"), 440, 200); o.Blit(card, 380, 90); foreach (int x in new[] { 80, 152 }) o.Blit(Cell(reel, 1, 16), 380 + x, 90 + 38); for (int k = 0; k < 4; k++) o.Blit(Cell(reel, k, 16), 380 + k * 20, 156); Save(o, "sheet_tutorial_loose");
        string env = Path.Combine(root, "Assets", "Art", "Environments", "tutorial_room"); Sheet.Save(env, Path.Combine(prev, "sheet_tutorial_props.png"), ("tape_deck.png", 6, 8), ("gate.png", 6, 12), ("gate_idle.png", 4, 4)); Cell(L.Art("tape_deck.png"), 1, 128).Upscale(6).SavePng(Path.Combine(prev, "tutorial_deck_zoom.png")); L.Art("model_devices.png").Upscale(3).SavePng(Path.Combine(prev, "tutorial_devices_zoom.png"));
    }
}

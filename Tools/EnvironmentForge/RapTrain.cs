using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Rap;
namespace EnvironmentForge;

/// <summary>The Night Express: the roof of a speeding train on the elevated line. City, iron and track walls race by at 3, 9 and 22 units per second; roof, sky and banners belong to the train.</summary>
public static class RapTrain
{
    const double W = 24; const int TF = 2048, TM = 1792, TN = 1920;   // tile lengths in pixels; all far longer than the camera travel

    public static Location Build(string root)
    {
        var L = new Location(root, "rap_train", "The Night Express", W); L.Layer("sky", 0, -100, Heaven(L)); L.SideScrollLayer("city", -80, City(), 3); L.SideScrollLayer("ironwork", -60, Iron(), 9); L.SideScrollLayer("trackside", -45, Trackside(), 22); L.Layer("ground", 0, -5, Roof(L)); L.Layer("foreground", 0, 50, Fore(L));
        L.Save("wind.png", Wind()); for (int i = 0; i < 3; i++) L.Prop("wind_" + i, "wind.png", 4 + i * 8, 3.4, -44, 8, 14 + i);
        L.Save("sparks.png", Sparks()); L.Prop("sparks_a", "sparks.png", 6.3, -2.4, -4, 12, 16); L.Prop("sparks_b", "sparks.png", 17.6, -2.4, -4, 12, 14);
        L.Save("banner_lime.png", Banner(Bam, "OK", Cream, 1)); L.Save("banner_gold.png", Banner(Gold, "YO", Ink, 2)); L.Prop("banner_l", "banner_lime.png", 1.95, 0, -14, 8, 13, "bottom-center"); L.Prop("banner_r", "banner_gold.png", W - .75, 0, -14, 8, 12, "bottom-center"); 
        L.Save("vent.png", Vent()); foreach (var (x, i) in new[] { (4.6, 0), (12.0, 1), (19.4, 2) }) L.Prop("vent_" + i, "vent.png", x, 0, -16);
        L.Save("fan.png", FanBox()); L.Prop("fan_a", "fan.png", 8.3, 0, -16, 6, 16); L.Prop("fan_b", "fan.png", 15.7, 0, -16, 6, 14); L.Save("smoke.png", Smoke()); L.Prop("smoke_a", "smoke.png", 3.2, .3, -17, 12, 14); L.Prop("smoke_b", "smoke.png", 10.6, .3, -17, 12, 12);
        L.Save("boombox.png", BoxLoop(58, 30, Tang, .84, 4)); L.Prop("boombox", "boombox.png", 21.9, 0, -15, 16, 5.33);
        L.Save("edge_wall.png", End()); L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        L.Platform("floor", 0, 0, W, null); L.Doc.spawns = new() { ["player"] = new(6, 0), ["boss"] = new(17, 0), ["bossStage"] = new(12, 0), ["gate"] = new(.8, 0), ["exit"] = new(.8, 0) };
        L.Light(5, 6, "#5FA8D8", 9, .35); L.Light(19, 6, "#5FA8D8", 9, .35); L.Light(12, -1.6, "#FFC070", 8, .5); L.Light(12, 4, "#8FB8D8", 8, .2); L.WriteJson(); return L;
    }

    /// <summary>Cold clear night: petrol blue, one low crescent, torn clouds.</summary>
    static PixelCanvas Heaven(Location L)
    {
        var c = L.NewLayer(0); var m = Ramp("050A14 081424 0C2036 123050 1C4668 2F6480 5A8C96 98B4A4"); int hz = Y(2.6); c.Shade(0, 0, c.Width, 415, (x, y) => { double v = Math.Clamp(y / (double)hz, 0, 1), n = Fbm(x / 130.0, y / 15.0, 31, 4), k = Fbm(x / 60.0 + 4, y / 10.0, 9, 4); return Pick(m, .08 + Math.Pow(v, 1.6) * .72 + (k > .56 ? (k - .56) * 1.3 : 0) + (n - .5) * .24, x, y, .9); });
        for (int i = 0; i < 90; i++) { int x = (int)(Hash(i, 1, 3) * c.Width), y = (int)(Hash(i, 2, 3) * 170); c.Set(x, y, Rgba.Lerp(c.Get(x, y), Cream, .25 + .5 * Hash(i, 3, 3))); } 
        double mx = X(17.8), my = Y(7.6); Glow(c, mx, my, 120, 120, C("C8E0C8"), .3); c.Shade((int)mx - 32, (int)my - 32, (int)mx + 32, (int)my + 32, (x, y) => { double d = Math.Sqrt(Math.Pow(x + .5 - mx, 2) + Math.Pow(y + .5 - my, 2)), e = Math.Sqrt(Math.Pow(x + .5 - mx + 13, 2) + Math.Pow(y + .5 - my + 7, 2)); return d < 29 && e > 27 ? (e < 29 ? C("B8C8A0") : Cream) : Rgba.Clear; }); return c;
    }

    static void Three(int x, int t, Action<int> f) { f(x - t); f(x); f(x + t); }

    /// <summary>Blocks of flats and temple roofs on the far bank. Same lit windows as in the alley, but small and cold around them.</summary>
    static PixelCanvas City()
    {
        var c = new PixelCanvas(TF, 416); foreach (var (row, m, baseY, seed, step) in new[] { (0, Ramp("12283C 183450 24486A"), 5.1, 5, 64), (1, Ramp("0A1826 0F2236 1A3450"), 3.7, 11, 128) })
            for (int i = 0; i < TF / step; i++)
            {
                int bw = step + 4 - (int)(Hash(i, 1, seed) * step * .4), x0 = i * step + (int)(Hash(i, 2, seed) * 14), top = Y(baseY + Math.Pow(Hash(i, 3, seed), 1.5) * (row == 0 ? 3.0 : 2.2)), kind = (int)(Hash(i, 4, seed) * 5); Three(x0, TF, x =>
                {
                    c.Shade(x, top, x + bw - 1, 415, (a, b) => a - x < 2 ? m[2] : b < top + 2 ? m[2] : a > x + bw - bw / 6 ? m[0] : m[1]); int px = row == 0 ? 7 : 12, py = row == 0 ? 9 : 16, ww = row == 0 ? 3 : 6, wh = row == 0 ? 4 : 8;
                    for (int gy = 0; gy < 26; gy++) for (int gx = 0; gx * px + px + 3 < bw - bw / 6; gx++) { double z = Hash(gx + i * 31, gy, seed + 5); if (z < .62) continue; var q = Hash(gx + i, gy, seed + 6) < .72 ? C("F0B868") : Hash(gx + i, gy, seed + 6) < .86 ? C("8FD0D8") : C("A8D070"); int wy = top + 9 + gy * py; if (wy > 410) break; c.Rect(x + 5 + gx * px, wy, ww, wh, Rgba.Lerp(m[1], q, (row == 0 ? .42 : .5) + .4 * (z - .62))); }
                    int cx = x + bw / 2; if (kind == 0) { foreach (int s in new[] { -9, 8 }) c.Rect(cx + s, top - 12, 2, 12, m[0]); c.Rect(cx - 12, top - 36, 24, 25, m[1]); c.Rect(cx - 12, top - 36, 3, 25, m[2]); for (int r = 0; r < 11; r++) c.Rect(cx - 18 + (int)(r * 1.7), top - 36 - r, 36 - (int)(r * 3.4), 1, r == 0 ? m[2] : m[0]); }
                    else if (kind <= 2) Kit.Roof(c, cx, top - 14, bw / 2 + 5, 12, new[] { m[0], m[0], m[1], m[2] }, m[2], .3, 6); else if (kind == 3) { c.Rect(cx, top - 34, 2, 34, m[0]); c.Rect(cx - 8, top - 28, 18, 1, m[0]); c.Rect(cx - 5, top - 20, 12, 1, m[0]); c.Rect(cx, top - 36, 2, 2, Tang); }
                    else { int bh = 30, bx = x + 4; foreach (int s in new[] { 6, bw - 18 }) c.Rect(bx + s, top - 8, 3, 8, m[0]); c.Rect(bx - 1, top - 9 - bh, bw - 6, bh + 2, C("2E4A60")); c.Rect(bx, top - 8 - bh, bw - 8, bh, C("0A121C")); var p = new PixelCanvas(bw, bh); string s0 = new[] { "YO", "OK", "UH" }[i % 3]; double tw = TextWidth(s0, 16, .3); Piece(p, s0, (bw - 8 - tw) / 2, 6, 15, new[] { Tangy, Limey, Skyey }[i % 3], i, arrow: false, drips: false); for (int b = 0; b < bh - 2; b++) for (int a = 0; a < bw - 10; a++) { var q = p.Get(a, b); if (q.A > 0) c.Set(bx + 1 + a, top - 7 - bh + b, Rgba.Lerp(q, m[1], .42)); } }
                });
            }
        foreach (var (px, h) in new[] { (430, 6), (1480, 5) }) Three(px, TF, x => { var q = Ramp("0C1A2A 14283E 1E3C58 3A6078"); double top = Y(4.0), hw = 62; for (int k = 0; k < h; k++) { c.Shade((int)(x - hw * .62), (int)top - 30, (int)(x + hw * .62), (int)top + 6, (a, b) => { int o = Wrap(a - x + 400, 13); return a < x - hw * .62 + 2 ? q[2] : o is > 3 and < 10 && b < top - 4 && b > top - 20 ? Pick(Paper, .52 - Math.Abs(a - x) / 240.0, a, b, .5) : q[1]; }); Kit.Roof(c, x, (int)top - 42, (int)hw, 13, new[] { q[0], q[0], q[1], q[2] }, q[3], .34, 7); top -= 36; hw *= .87; } c.Rect(x - 1, (int)top - 32, 3, 28, q[1]); for (int k = 0; k < 4; k++) c.Rect(x - 4 + k / 2, (int)top - 14 - k * 5, 9 - k, 2, q[2]); c.Rect(x, (int)top - 34, 1, 2, GoldC); });
        for (int i = 0; i < 22; i++) { int x = i * 93 + (int)(Hash(i, 1, 41) * 40), y = Y(4.9 + Hash(i, 2, 41) * 1.1), h = 26 + (int)(Hash(i, 3, 41) * 20); if (c.Get(x, y).A == 0 || c.Get((x + 8) % TF, y + h).A == 0) continue; var q = new[] { Tang, Leaf, C("3F9AC8"), GoldC }[i % 4]; for (int b = -1; b <= h; b++) for (int a = -1; a < 9; a++) { bool e = a is -1 or 8 || b == -1 || b == h; c.Set((x + a) % TF, y + b, e ? C("0A1826") : (b % 8 is > 1 and < 6 && a is > 1 and < 6) ? Rgba.Lerp(q, Cream, .5) : Rgba.Lerp(q, C("0F2236"), .45)); } }
        for (int y = Y(4.2); y < 416; y++) for (int x = 0; x < TF; x++) if (c.Get(x, y).A > 0) c.Set(x, y, C("0C2036").WithAlpha((byte)Math.Clamp((int)((y - Y(4.2)) * 1.6 / 12) * 12, 0, 150))); for (int y = Y(2.9); y < 416; y++) for (int x = 0; x < TF; x++) { double s = Rust.Step(Math.Min(1, (y - Y(2.9)) / 44.0) * (.35 + .5 * Noise(x / 64.0, 1, 6, TF / 64)), x, y, 6); if (s > 0) { if (c.Get(x, y).A > 0) c.Set(x, y, C("B87838").WithAlpha((byte)(105 * s))); else c.Px[y * TF + x] = C("5A5A50").WithAlpha((byte)(120 * s)); } } return c;
    }

    /// <summary>The line itself: riveted portals with lamps on brackets, signal cables, a station flying past.</summary>
    static PixelCanvas Iron()
    {
        var c = new PixelCanvas(TM, 416); var m = Ramp("070B12 0D141E 15202E 22324A 3A5270 6A8AA0"); int bay = TM / 7;
        // long girder overhead and guard rail below
        void Lattice(int y, int h) { for (int x = 0; x < TM; x++) { int k = x % 32, d = k < 16 ? k : 31 - k; int yy = y + 4 + d * (h - 8) / 16; c.Rect(x, yy, 1, 3, m[1]); c.Rect(x, y, 1, 4, m[2]); c.Set(x, y, m[4]); c.Rect(x, y + h - 4, 1, 4, m[2]); c.Set(x, y + h - 4, m[3]); c.Set(x, y + h - 1, m[0]); } } Lattice(Y(9.7), 28); Lattice(Y(1.35), 30); c.Rect(0, Y(.4), TM, 416, m[0]);
        for (int i = 0; i < 7; i++)
        {
            int x0 = i * bay + 40; Three(x0, TM, x => { c.Shade(x, Y(9.7), x + 15, 415, (a, b) => { int k = a - x; double t = k == 0 ? .85 : k < 3 ? .5 : k is 5 or 10 ? .1 : k > 13 ? .06 : .3; if (k is 2 or 13 && b % 9 < 2) t += .2; return Pick(m, t, a, b, .2); }); for (int k = 0; k < 26; k++) { c.Rect(x + 15 + k, Y(8.85) + 0, 1, Math.Max(1, 26 - k), m[1]); c.Rect(x - 1 - k, Y(8.85), 1, Math.Max(1, 26 - k), m[1]); } c.Rect(x - 4, Y(4.6), 24, 5, m[3]); c.Rect(x - 4, Y(4.6), 24, 1, m[4]); });
            // lamp on a swan neck, well above everybody
            Three(x0 + bay / 2, TM, x => { c.Rect(x - 1, Y(8.85), 2, 10, m[3]); for (int r = 0; r < 8; r++) { int q = 3 + (int)(r * 1.6); c.Rect(x - q, Y(8.6) + 1 + r, q * 2, 1, m[r == 7 ? 5 : r < 2 ? 4 : 2]); c.Set(x - q, Y(8.6) + 1 + r, m[4]); } c.Ellipse(new(x, Y(8.6) + 13), 6, 5, C("FFE4A0")); for (int b = -46; b < 60; b++) for (int a = -46; a <= 46; a++) { double d = Math.Sqrt(a * a + (b - 4) * (b - 4) * .75) / 46; int px = x + a, py = Y(8.6) + 13 + b; if (d >= 1 || !c.Inside(px, py)) continue; double s = Rust.Step((1 - d) * (1 - d) * .8, px, py, 6); if (s <= 0) continue; var q = c.Get(px, py); if (q.A == 0) c.Px[py * TM + px] = C("FFC878").WithAlpha((byte)(120 * s)); else if (d > .14) c.Px[py * TM + px] = Rgba.Lerp(q, C("FFC878"), s * .3); } });
        }
        for (int k = 0; k < 3; k++) for (int x = 0; x < TM; x++) { double u = x % bay / (double)bay; int y = Y(7.7) + k * 7 + (int)(4 * u * (1 - u) * (14 + k * 5)); c.Set((x + 48) % TM, y, m[1]); }
        // stop that nobody uses any more: name board, benches, a waiting figure or two
        int sx = 3 * bay + 70, sw = 2 * bay - 100; c.Shade(sx, Y(5.6), sx + sw, Y(5.6) + 9, (x, y) => Pick(Bam, y == Y(5.6) ? .7 : .26, x, y, .2)); foreach (int k in new[] { 20, sw / 2, sw - 24 }) c.Rect(sx + k, Y(5.6) + 9, 5, Y(1.3) - Y(5.6), m[2]); c.Rect(sx + 60, Y(4.8), 150, 20, C("14301E")); c.Rect(sx + 60, Y(4.8), 150, 1, Bam[4]); RapAlley.Plain(c, "DOKKO", sx + 95, Y(4.8) + 5, 10, C("C8C4A4"), .42); for (int k = 0; k < 8; k++) { int x = sx + 40 + k * 38; c.Rect(x, Y(5.6) + 9, 14, 2, C("D8B070")); }
        return c;
    }

    /// <summary>Wall right beside the track: long low streaks of paint, nothing with a hard edge, so it reads as speed and stays calm. Dark on purpose.</summary>
    static PixelCanvas Trackside()
    {
        var c = new PixelCanvas(TN, 416); int top = Y(1.55); var m = Ramp("080A0E 0E1218 161B23 212933 323D4A 4E5C68"); c.Shade(0, top, TN - 1, 415, (x, y) => { int b = y - top; double run = Noise(x / 60.0, y / 5.0, 4, TN / 60), t = .34 - b / 160.0 + (run - .5) * .22; if (b < 2) return m[4]; if (b < 6) return m[2]; if (x % 160 < 4) return m[0]; if (x % 160 == 4) return m[3]; return Pick(m, t, x, y, .6); });
        var p = new PixelCanvas(TN, 416); Can[] cans = { Skyey, Limey, Tangy, Jadey }; string[] says = { "DOKKO", "YEAH", "BONZU", "SUMI", "KUMADO", "UH OK" }; for (int i = 0; i < 6; i++) Piece(p, says[i], 30 + i * 320, top + 12, 25, cans[i % 4], i + 3, arrow: i % 2 == 0, drips: false);
        // motion: every row of paint is dragged along the wall
        var s = new PixelCanvas(TN, 416); for (int y = top; y < top + 48; y++) for (int x = 0; x < TN; x++) { double r = 0, g = 0, b = 0, a = 0; for (int k = -12; k <= 12; k += 2) { var q = p.Get(Wrap(x + k, TN), y); if (q.A == 0) continue; r += q.R; g += q.G; b += q.B; a++; } if (a == 0) continue; s.Px[y * TN + x] = new((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(255 * Math.Round(a / 13 * 6) / 6)); } PaintOn(c, s, .72, .7);
        // speed lines in the coping and posts without lamps
        for (int k = 0; k < 60; k++) { int x0 = (int)(Hash(k, 1, 4) * TN), y = top + 6 + (int)(Hash(k, 2, 4) * 42), len = 40 + (int)(Hash(k, 3, 4) * 120); for (int j = 0; j < len; j++) c.Set((x0 + j) % TN, y, m[3].WithAlpha(120)); } foreach (int x in new[] { 320, 960, 1600 }) { c.Shade(x, Y(9.9), x + 11, top + 2, (a, b) => (a - x) < 2 ? m[3] : m[1]); } return c;
    }

    // ---------- the train ----------
    static PixelCanvas Roof(Location L)
    {
        var c = L.NewLayer(0); int w = c.Width; var o = new PixelCanvas(w, 80); var m = Ramp("0B0D12 141821 1F2530 2E3744 435062 65758A 94A4B2 C4CEC8"); int pitch = 128;
        o.Shade(0, 2, w - 1, 33, (x, y) =>
        {   // ribbed roof bending away to the side of the car
            double v = (y - 2) / 31.0; int k = Wrap(x - 32, pitch); double t = .56 - v * .34 + (y % 4 == 0 ? -.07 : y % 4 == 1 ? .04 : 0) + (Fbm(x / 60.0, y / 7.0, 5, 3) - .5) * .22; if (k == 0) t = .1; else if (k == 1) t += .14; if ((k is 4 or 124) && y % 7 < 2) t += .2; double r = Fbm(x / 22.0, y / 6.0, 14, 3); return r > .67 ? Pick(Brick, t + .04, x, y, .4) : Pick(m, t, x, y, .5);
        });
        // panels, hatches, ladders and tags lie flat in the roof
        foreach (double x in new[] { 6.4, 13.9, 21.0 }) { int a = X(x); o.Shade(a, 9, a + 46, 23, (px, py) => { int i = px - a, j = py - 9; if (i is 0 or 46 || j is 0 or 14) return j == 0 ? m[5] : m[1]; return Pick(m, .3 - j * .008, px, py, .4); }); o.Rect(a + 18, 14, 11, 3, m[1]); o.Rect(a + 18, 14, 11, 1, m[5]); }
        foreach (double x in new[] { 2.2, 10.2, 17.7 }) { int a = X(x); for (int i = 0; i < 60; i += 6) o.Rect(a + i, 24, 2, 7, m[4]); o.Rect(a - 2, 23, 62, 1, m[5]); o.Rect(a - 2, 31, 62, 1, m[3]); }
        FloorText(o, "KUMADO", 2.4, 5, 26, Lime, .42, 6); FloorText(o, "BONZU", 9.8, 6, 24, Sky, .38, 8); FloorText(o, "YEAH", 18.4, 5, 27, Tang, .4, 4); Splat(o, X(8.7), 17, 13, Tang.WithAlpha(110), 3, .34, false); Splat(o, X(16.4), 18, 15, Lime.WithAlpha(90), 7, .34, false);
        for (int x = 0; x < w; x++) { o.Px[x] = Lip; o.Px[w + x] = LipLow; o.Rect(x, 34, 1, 2, m[5]); o.Rect(x, 36, 1, 1, Ink); }
        // side of the car: lit windows below the roof line
        o.Shade(0, 37, w - 1, 79, (x, y) => Pick(m, .3 + (y < 40 ? .12 : 0) - (y - 37) / 300.0, x, y, .4)); for (int k = 0; k * 64 < w; k++) { int x = k * 64 + 12, ww = 44; bool on = Hash(k, 1, 6) > .12; o.Rect(x - 2, 45, ww + 4, 40, m[1]); o.Rect(x - 2, 45, ww + 4, 1, m[5]); o.Shade(x, 47, x + ww - 1, 79, (a, b) => !on ? Steel[1] : Pick(Paper, .8 - (b - 47) / 90.0, a, b, .5)); if (on) for (int j = 0; j < 2; j++) { if (Hash(k, j + 4, 6) < .35) continue; double hx = x + 9 + Hash(k, j + 2, 6) * 26; o.Ellipse(new(hx, 63), 5, 5.6, C("4A2614")); if (j == 0) o.Poly(new Pt[] { new(hx - 9, 61), new(hx, 54), new(hx + 9, 61) }, C("4A2614")); o.Rect((int)hx - 8, 69, 17, 12, C("4A2614")); } }
        return o;
    }

    static PixelCanvas Vent() { var c = new PixelCanvas(76, 13); c.Shade(2, 2, 73, 12, (x, y) => { if (y < 5 && (x < 7 - y || x > 68 + y)) return Rgba.Clear; int k = (x - 6) % 7; return y == 2 ? Steel[4] : y > 4 && y < 10 && k < 3 && x is > 6 and < 69 ? Steel[0] : Pick(Steel, .3 - y * .01, x, y, .3); }); return c; }
    static PixelCanvas FanBox() => PixelCanvas.Strip(Frames(6, 64, 15, (c, i, t) => { c.Rect(2, 3, 60, 12, Steel[2]); c.Rect(2, 3, 60, 1, Steel[4]); foreach (int x in new[] { 18, 46 }) { c.Rect(x - 11, 6, 22, 7, Steel[0]); for (int k = 0; k < 3; k++) { double a = (t / 3 + k / 3.0) * Tau; int u = (int)(Math.Cos(a) * 9); c.Rect(x + Math.Min(0, u), 8 + k, Math.Max(1, Math.Abs(u)), 1, Steel[4]); } c.Rect(x - 1, 8, 2, 3, Steel[5]); } }));
    /// <summary>Exhaust torn flat to the left.</summary>
    static PixelCanvas Smoke() => PixelCanvas.Strip(Frames(12, 150, 34, (c, i, t) => { for (int y = 0; y < 34; y++) for (int x = 0; x < 150; x++) { double u = (149 - x) / 149.0, mid = 25 - u * 11, hw = 3 + u * 11, d = Math.Abs(y - mid) / hw; if (d > 1) continue; double n = Fbm((x + t * 150) / 14.0 % (150 / 14.0), y / 7.0, 5, 2), s = Rust.Step(Math.Max(0, (n - .3) * 1.8) * (1 - d * d) * (1 - u) * Math.Min(1, u * 12), x, y, 4); if (s > 0) c.Set(x, y, C("8FA8B8").WithAlpha((byte)(78 * s))); } }));
    static PixelCanvas Wind() => PixelCanvas.Strip(Frames(8, 256, 190, (c, i, t) => { for (int k = 0; k < 9; k++) { double ph = Frac(Hash(k, 1, 7) - t * (1 + k % 2)); int len = 24 + (int)(Hash(k, 2, 7) * 50), y = (int)(Hash(k, 3, 7) * 180), x0 = (int)(ph * (256 + len)) - len; for (int j = 0; j < len; j++) { double e = Math.Sin(j / (double)len * Math.PI); c.Set(x0 + j, y, C("BFD8E0").WithAlpha((byte)(58 * e))); } } }));
    static PixelCanvas Sparks() => PixelCanvas.Strip(Frames(12, 150, 44, (c, i, t) => { for (int k = 0; k < 13; k++) { double a = Frac(Hash(k, 1, 3) + t); if (a > .7) continue; double x = 140 - a * (90 + Hash(k, 2, 3) * 110), y = 40 - Math.Sin(a * 3.4) * (8 + Hash(k, 3, 3) * 22); var q = a < .25 ? Cream : a < .5 ? GoldC : Tang; for (int j = 0; j < 4; j++) c.Set((int)x + j, (int)(y + j * .4), q.WithAlpha((byte)((235 - j * 50) * (1 - a)))); } }));

    /// <summary>War banner of the crew on a bamboo mast at each end of the roof, cracking in the wind.</summary>
    static PixelCanvas Banner(Rgba[] m, string mark, Rgba ink, int seed) => PixelCanvas.Strip(Frames(8, 128, 216, (c, i, t) =>
    {
        const int mx = 78; var flat = new PixelCanvas(48, 104); flat.Shade(0, 0, 47, 103, (x, y) => y is < 7 or > 96 ? m[2] : m[4]); foreach (var (ch, k) in mark.Select((q, k) => (q, k))) Glyphs(ch, (a, b) => flat.Limb(new(13 + a.X * 24, 27 + k * 36 + a.Y * 25), new(13 + b.X * 24, 27 + k * 36 + b.Y * 25), 3.2, 3.2, ink)); Splat(flat, 24, 14, 5, ink, seed, 1, false);
        for (int y = 0; y < 104; y++) for (int x = 0; x < 48; x++) { double u = x / 48.0, ph = (u * 1.3 + y / 150.0 - t) * Tau, wave = Math.Sin(ph) * u * 6, lift = Math.Sin(ph + 1) * u * 3 - u * 5; double shade = Math.Cos(ph) * u * .9; var q = flat.Get(47 - x, y); q = shade < -.3 ? Rgba.Lerp(q, Ink, .42) : shade > .45 ? Rgba.Lerp(q, Cream, .14) : Rgba.Lerp(q, Ink, .16); int px = mx - 2 - (int)(x * 1.25 + wave * .5), py = 14 + y + (int)lift; c.Set(px, py, q); c.Set(px - 1, py, q); c.Set(px, py + 1, q); }
        Cane(c, new(mx, 216), new(mx, 4), 2.6, Bam, .74, seed * 5, 30); c.Ellipse(new(mx, 5), 4, 4, (u, v) => u + v < 0 ? Gold[6] : Gold[4]); c.Limb(new(mx, 13), new(mx - 56, 12 + Math.Sin(t * Tau) * 1.6), 1, .8, Wood[4]); c.Rect(mx - 6, 206, 12, 10, Steel[3]); c.Rect(mx - 6, 206, 12, 1, Steel[5]);
    }));
    /// <summary>End of the car: grab frame and folding gangway.</summary>
    static PixelCanvas End()
    {
        var c = new PixelCanvas(64, 416); c.Rect(0, 0, 44, 416, Ink); c.Shade(44, 0, 53, 415, (x, y) => Pick(Steel, x < 46 ? .2 : x > 51 ? .5 : .34, x, y, .3)); c.Rect(54, 0, 1, 416, Steel[5]); for (int y = 6; y < 416; y += 26) { c.Rect(46, y, 6, 2, Steel[5]); c.Rect(46, y + 2, 6, 1, Steel[0]); } c.Shade(20, Y(0), 60, 415, (x, y) => (y / 3 + x / 9) % 2 == 0 ? Steel[1] : Steel[0]); return c;
    }
    static PixelCanvas Fore(Location L)
    {   // the top edge of the tunnel light only; the front stays open because everything else moves
        var c = L.NewLayer(0); for (int x = 0; x < c.Width; x++) for (int y = 0; y < 26; y++) { double s = Rust.Step((1 - y / 26.0) * .8, x, y, 5); if (s > 0) c.Set(x, y, C("04070C").WithAlpha((byte)(170 * s))); } return c;
    }
}

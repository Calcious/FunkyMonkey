using ForgeCore;
using static EnvironmentForge.Kit;
using static EnvironmentForge.Metal;
namespace EnvironmentForge;

/// <summary>The Stampede: 200 units of iron service corridor behind the volcano stage. Every layer is one long seamless tile, repeated.</summary>
public static class Chase
{
    const int T = 2048;                       // near tile: eight 8-unit bays, all different
    static readonly Rgba[] Wall = Ramp("0B0910 15121A 1E1A24 2A2430 3B323F 544650");
    static readonly Rgba[] Haz = Ramp("5A3216 9A5A1E E09A2C FFD27A");

    public static Location Build(string root)
    {
        const double W = 200; var L = new Location(root, "metal_chase", "The Stampede", W);
        L.Layer("sky", .92, -100, Sky(L)); L.TiledLayer("far", .7, -80, Far()); L.TiledLayer("mid", .4, -60, Mid()); L.TiledLayer("near", 0, -40, Near(), startX: 1 - 64); L.TiledLayer("ground", 0, -5, Ground()); L.TiledLayer("foreground", -.25, 50, Fore());

        L.Save("stage_door.png", Door()); L.Save("fan.png", Fan()); L.Save("beacon.png", Beacon()); L.Save("cage_lamp.png", Lounge.Lamp()); L.Save("steam.png", Steam(48, 96, 12, C("8A7A86"), 46, 5)); L.Save("embers.png", Embers(160, 160, 10, 20, 19, Ramp("FFE9A0 FFC24A FF8A24 C24A1E 6B1A18")));
        L.Save("lava_surface.png", Wide(LavaSurface(128, 48, .84), 8, 4)); L.Save("edge_wall.png", Edge(133)); L.Save("flight_case.png", Dim(Lounge.Case())); L.Save("case_stack.png", Dim(CaseStack())); L.Save("amp.png", Dim(Lounge.Amp())); L.Save("guitar_rack.png", Dim(Lounge.Rack())); L.Save("cable_drum.png", Dim(Drum()));
        for (int i = 0; i < 13; i++) L.Prop("lava_" + i, "lava_surface.png", 7 + i * 16, -2.5, -7, 8, 7);
        // Per bay: one hanging light, one or two things against the wall. Bay kinds repeat every 64 units, the dressing does not.
        string[] junk = { "flight_case.png", "case_stack.png", "amp.png", "guitar_rack.png", "cable_drum.png" }; int last = -1;
        for (int b = 0; b < 25; b++)
        {
            double x = b * 8 + 1, side = Hash(b, 1, 4) < .5 ? 2.2 : 5.8; int kind = b % 8; bool door = b is 1 or 23;   // code hangs a stage light mid-bay, so ours sit to one side
            if (kind == 2) L.Prop("fan_" + b, "fan.png", x + 4, 5.4, -39, 6, 14, "center", flip: b % 2 == 0);
            if (kind is 1 or 3 or 7) L.Prop("beacon_" + b, "beacon.png", x + side, 8.35, -27, 8, 10, "top-center"); else if (kind is 4 or 6) L.Prop("lamp_" + b, "cage_lamp.png", x + side, 8.75, -27, 4, 4, "top-center");
            if (!door && b < 24 && Hash(b, 3, 4) < .74) { int j = (int)(Hash(b, 4, 4) * 5); if (j == last) j = (j + 2) % 5; last = j; L.Prop("junk_" + b, junk[j], x + 2.5 + Hash(b, 5, 4) * 3, 0, -30, j == 2 ? 4 : 1, j == 2 ? 6 : 0, flip: Hash(b, 6, 4) > .5 && j != 2); }
            if (b % 3 == 1) L.Prop("steam_" + b, "steam.png", x + 1.6 + Hash(b, 7, 4) * 5, 0, -29, 12, 7); if (b % 2 == 0) L.Prop("embers_" + b, "embers.png", x + 4, .2 + Hash(b, 8, 4) * 3, -28, 20, 9, flip: b % 4 == 0);
        }
        L.Prop("door_left", "stage_door.png", 13, 0, -22, 6, 8); L.Prop("door_right", "stage_door.png", W - 11, 0, -22, 6, 8, flip: true);
        L.Prop("wall_left", "edge_wall.png", -.5, -2.5, 20); L.Prop("wall_right", "edge_wall.png", W + .5, -2.5, 20, flip: true);
        L.Platform("floor", 0, 0, W, null);
        // Funky runs left, 168 units, from one lit door to the other. Mirrored in code, start and end swap; the hallway is dressed the same at both ends.
        L.Doc.spawns = new() { ["player"] = new(185, 0), ["boss"] = new(191.5, 0), ["gate"] = new(189, 0), ["exit"] = new(13, 0) };
        for (int b = 0; b < 25; b++) if (b % 2 == 0) L.Light(b * 8 + 5, 5.4, b % 4 == 0 ? "#FF7A1A" : "#FFC24A", 6, .4); L.Light(13, 3, "#FFD9A0", 5, .7); L.Light(W - 11, 3, "#FFD9A0", 5, .7);

        // Loose sprites: gameplay code places these, so they are not in the layout.
        L.Save("ob_amp.png", ObAmp()); L.Save("ob_stack.png", ObStack()); L.Save("ob_spikes.png", ObSpikes()); L.Save("ob_firegate.png", FireGate()); L.Save("ob_firegate_off.png", Vent()); L.Save("ob_light.png", ObLight());
        L.Save("pillar.png", Pillar(false)); L.Save("pillar_broken.png", Pillar(true)); L.Save("rubble.png", Rubble()); L.Save("debris.png", Debris());
        var (l, m, r) = Catwalk(); L.Save("catwalk_left.png", l); L.Save("catwalk_mid.png", m); L.Save("catwalk_right.png", r);
        L.WriteJson(); return L;
    }

    // ---------- helpers ----------
    /// <summary>Draw at three offsets so shapes crossing a tile edge come back in on the other side.</summary>
    static void Wrap(int w, Action<int> draw) { foreach (int o in new[] { -w, 0, w }) draw(o); }
    /// <summary>Repeat each frame of a seamless strip n times side by side.</summary>
    static PixelCanvas Wide(PixelCanvas s, int frames, int n) { int fw = s.Width / frames; return PixelCanvas.Strip(Frames(frames, fw * n, s.Height, (c, i, _) => { for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) c.Set(x, y, s.Get(i * fw + x % fw, y)); })); }
    /// <summary>Push set dressing back so it never reads as an obstacle.</summary>
    static PixelCanvas Dim(PixelCanvas c) { for (int i = 0; i < c.Px.Length; i++) if (c.Px[i].A > 0) { byte a = c.Px[i].A; c.Px[i] = Rgba.Lerp(c.Px[i], C("120E16"), .52).WithAlpha(a); } return c; }
    static void Hazard(PixelCanvas c, int x, int y, int w, int h) => c.Shade(x, y, x + w - 1, y + h - 1, (a, b) => ((a - x) + (b - y)) % 10 < 5 ? Haz[2] : Ink);

    // ---------- layers ----------
    static PixelCanvas Sky(Location L)
    {
        var c = L.NewLayer(.92); c.Shade(0, 0, c.Width, 415, (x, y) => Pick(Ramp("170D16 24101A 38151D 52201F 7A3020 A8481E"), y / 330.0 + (Fbm(x / 70.0, y / 40.0, 3) - .5) * .35, x, y)); return c;
    }

    static PixelCanvas Far()
    {
        const int w = 1280; var c = new PixelCanvas(w, 416); var m = Ramp("1C0F18 2A141C 3E1B21 5A2824");
        for (int x = 0; x < w; x++)
        {
            double top = 80 + Fbm(x / 40.0, 1, 5, 4, w / 40) * 90, bot = 318 - Fbm(x / 64.0, 9, 6, 4, w / 64) * 120;
            for (int y = 0; y < 416; y++) if (y < top || y > bot) { double e = Math.Min(Math.Abs(y - top), Math.Abs(y - bot)), n = Fbm(x / 20.0, y / 14.0, 14, 3, w / 20); c.Set(x, y, y > bot && e < 2 ? C("B4522A") : Pick(m, n * .8 + (y > bot ? .14 : -.05) - e / 260, x, y, .5)); }
        }
        foreach (var (fx, fw) in new[] { (150, 30), (420, 18), (700, 44), (1010, 24), (1180, 14) }) for (int y = 60; y < 416; y++) for (int o = -fw; o <= fw; o++) { double e = 1 - Math.Abs(o) / (double)fw, n = Fbm(o / 5.0, y / 30.0, fx, 2); if (e > .12 + n * .2) c.Set(fx + o, y, Pick(LavaRamp, .12 + e * .42 + (n - .5) * .5, fx + o, y, .3)); }
        return c;
    }

    static PixelCanvas Mid()
    {
        const int w = 1408; var c = new PixelCanvas(w, 416); var m = Ramp("0E090E 1A1016 28171C 45221F 7E3A22");
        Wrap(w, o =>
        {
            foreach (var (x, r, h) in new[] { (110, 46, 190), (560, 34, 240), (930, 54, 170), (1270, 38, 220) }) { c.Shade(o + x - r, 336 - h, o + x + r, 415, (a, b) => { double u = (a - o - x) / (double)r; return b == 336 - h ? m[4] : (b - 336 + h) % 40 < 3 ? m[3] : u < -.86 ? m[4] : Pick(m, .45 - u * .3, a, b, .5); }); c.Ellipse(new(o + x, 336 - h), r, 7, m[3]); }
            foreach (var (x, r) in new[] { (330, 44), (770, 58), (1110, 36) }) { for (int k = 0; k < 12; k++) { double a = k * Tau / 12; c.Limb(new(o + x, 200), new(o + x + Math.Cos(a) * (r + 9), 200 + Math.Sin(a) * (r + 9)), 7, 5, m[1]); } c.Ellipse(new(o + x, 200), r, r, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .93 ? v < 0 ? m[3] : m[1] : d is > .3 and < .62 && Math.Abs(Math.Sin(Math.Atan2(v, u) * 2.5)) > .35 ? Rgba.Clear : m[2]; }); }
            foreach (int x in new[] { 220, 470, 660, 1020, 1190, 1360 }) Chain(c, o + x, 0, 150 + x % 90, Ramp("0E090E 1A1016 28171C 5A2A20"));
        });
        c.Rect(0, 118, w, 12, m[1]); c.Rect(0, 118, w, 1, m[4]); c.Rect(0, 270, w, 8, m[1]); c.Rect(0, 270, w, 1, m[3]); return c;
    }

    static PixelCanvas Near()
    {
        var c = new PixelCanvas(T, 416); int Y(double w) => Location.Y(w); int floor = Y(0);
        // Riveted plates, rust streaks
        c.Shade(0, 0, T - 1, floor - 1, (x, y) =>
        {
            int px = x % 64, py = y % 58, ix = x / 64, iy = y / 58; if (px == 0 || py == 0) return Wall[0]; if (py == 1 || px == 1) return Wall[4]; if (px is 5 or 58 && py is 5 or 52) return Wall[5];
            double rust = Fbm(x / 8.0, y / 90.0, 71, 3, T / 8), tone = .34 + (Hash(ix, iy, 9) - .5) * .22 + (Noise(x / 32.0, y / 24.0, 8, T / 32) - .5) * .18; return rust > .66 && py > 6 ? Pick(Ramp("221418 341A1A 4A241C"), (rust - .62) * 5, x, y) : Pick(Wall, tone, x, y, .5);
        });
        for (int b = 0; b < 8; b++) Bay(c, b, b * 256);
        // Calm continuous wainscot behind the running lane
        c.Shade(0, Y(2.35), T - 1, floor - 1, (x, y) => { int k = x % 16; double shade = (y - Y(2.35)) / 76.0; return k == 0 ? Wall[0] : k == 1 ? Wall[shade < .5 ? 3 : 2] : k < 9 ? Wall[2] : Wall[1]; });
        c.Rect(0, Y(2.5), T, 6, Iron[2]); c.Rect(0, Y(2.5), T, 1, C("8A4A30")); c.Rect(0, Y(2.5) + 6, T, 2, Wall[0]); for (int x = 12; x < T; x += 32) Rivets(c, x, x, Y(2.5) + 2, 9); c.Rect(0, Y(.2), T, 6, Iron[1]); c.Rect(0, Y(.2), T, 1, Iron[3]);
        // Bay seams, where code stands its pillars. Faint, so a smashed pillar leaves a real gap.
        for (int b = 0; b < 8; b++) Wrap(T, o => { int x = o + b * 256; c.Rect(x - 5, Y(8.6), 10, floor - Y(8.6), Wall[1]); c.Rect(x - 5, Y(8.6), 1, floor - Y(8.6), Wall[3]); c.Rect(x + 4, Y(8.6), 1, floor - Y(8.6), Wall[0]); });
        // Ceiling: beam, pipes, slack cables
        c.Rect(0, 0, T, Y(9.4), Wall[0]); foreach (var (y, h, r) in new[] { (Y(9.5), 11, Iron), (Y(9.1), 7, Ramp("1A1014 2E1A1C 4A2620 7A3E28 A85C34")), (Y(8.82), 9, Iron) }) { c.Rect(0, y, T, h, r[1]); c.Rect(0, y + 1, T, 2, r[3]); c.Rect(0, y + 3, T, h - 6 > 0 ? h - 6 : 1, r[2]); for (int x = 40 + y; x < T; x += 128) { c.Rect(x, y - 1, 9, h + 2, r[2]); c.Rect(x, y - 1, 1, h + 2, r[4]); } }
        for (int k = 0; k < 16; k++) { int a = k * 128 + (k % 3) * 9; for (int s = 0; s < 150; s++) { double t = s / 149.0; int px = (int)(a + 150 * t) % T, py = (int)(Y(8.5) + 4 * t * (1 - t) * (10 + k % 4 * 7)); c.Rect(px, py, 2, 2, k % 3 == 0 ? C("3C1822") : Wall[0]); } }
        // Light: windows and lamps
        foreach (var (x, y, rx, ry, k) in new[] { (128, 5.5, 190, 130, .5), (1408, 5.6, 170, 110, .46), (640, 5.4, 110, 100, .4), (896, 3.4, 90, 130, .34), (1152, 6.8, 110, 90, .3), (1664, 6.6, 110, 100, .3), (384, 7.4, 100, 70, .26), (1920, 7.4, 110, 80, .28) }) Wrap(T, o => Glow(c, o + x, Y(y), rx, ry, C("FF8A3A"), k));
        return c;
    }

    static void Bay(PixelCanvas c, int kind, int x0)
    {
        int Y(double w) => Location.Y(w); int cx = x0 + 128; var lit = C("A8522A");
        void Hole(Func<int, int, double> d) { for (int y = Y(8.5); y < Y(2.5); y++) for (int x = x0 + 8; x < x0 + 248; x++) { double q = d(x, y); if (q < 0) c.Erase(x, y); else if (q < 11) c.Px[y * T + x] = q < 2 ? lit : q < 4 ? Iron[1] : q < 5 ? Iron[4] : q < 10 ? Iron[2] : Iron[0]; } }
        switch (kind)
        {
            case 0:   // arched furnace window
                Hole((x, y) => { double u = Math.Abs(x + .5 - cx) / 94, top = Y(7.7) + 40 * Math.Pow(Math.Min(1.2, u), 2.4); return Math.Max(Math.Max(Math.Abs(x + .5 - cx) - 94, top - y), y - Y(3.2)); });
                for (int k = -2; k <= 2; k++) { int x = cx + k * 34; int t = Y(7.7) + (int)(40 * Math.Pow(Math.Abs(k * 34) / 94.0, 2.4)); c.Rect(x - 2, t, 5, Y(3.2) - t, Iron[1]); c.Rect(x - 2, t, 1, Y(3.2) - t, lit); } c.Rect(cx - 94, Y(5.4), 188, 4, Iron[1]); c.Rect(cx - 94, Y(5.4), 188, 1, lit); break;
            case 1:   // poster wall
                foreach (var (o, y, i) in new[] { (-92, 6.9, 0), (-30, 7.3, 1), (34, 6.7, 2), (76, 7.4, 0) }) { var p = Dim(Lounge.Poster(i)); c.Blit(p, cx + o, Y(y)); }
                for (int i = 0; i < 26; i++) c.Rect(cx - 100 + (int)(Hash(i, 1, 6) * 200), Y(4.6) + (int)(Hash(i, 2, 6) * 40), 4 + i % 5, 3, i % 3 == 0 ? C("4A3A38") : C("3A2028")); break;
            case 2: Hole((x, y) => Math.Sqrt((x + .5 - cx) * (x + .5 - cx) + (y + .5 - Y(5.4)) * (y + .5 - Y(5.4))) - 56); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) c.Rect(cx + s * 94 - 16, Y(6.6) + k * 20, 32, 8, Wall[0]); break;
            case 3:   // stage door with a lit sign
                Box(c, cx - 50, Y(5.9), 100, Y(2.3) - Y(5.9), Iron, 2); c.Rect(cx - 42, Y(5.65), 84, 130, Iron[0]); foreach (int s in new[] { -41, 1 }) { Box(c, cx + s, Y(5.6), 40, 130, Ramp("120E15 2A1820 3A2028 55302E 7A4436"), 1); c.Rect(cx + s + 9, Y(5.1), 22, 30, C("0E0A10")); c.Rect(cx + s + 9, Y(5.1), 22, 1, lit); for (int k = 0; k < 30; k++) c.Set(cx + s + 9 + k * 22 / 30, Y(5.1) + k, lit); }
                Box(c, cx - 48, Y(7.3), 96, 34, Iron, 1); Text(c, "STAGE", cx - 38, Y(7.3) + 7, 4, C("FFC24A"), C("7A4A1E")); break;
            case 4:   // storage alcove
                c.Rect(x0 + 34, Y(7.4), 188, Y(2.5) - Y(7.4), Wall[0]); c.Rect(x0 + 34, Y(7.4), 188, 2, Iron[3]); foreach (int y in new[] { Y(5.6), Y(4.0) }) { c.Rect(x0 + 34, y, 188, 5, Iron[2]); c.Rect(x0 + 34, y, 188, 1, lit); }
                for (int i = 0; i < 4; i++) { Cabinet(c, x0 + 42 + i * 45, Y(5.6) - 40 + i % 2 * 6, 38, 40 - i % 2 * 6, Ramp("0C0A10 17131B 221C26 352C38"), C("4A2624"), C("5A2A20"), new[] { 11.0 }); if (i != 2) { var b = Dim(Lounge.Case()); c.Blit(b, x0 + 36 + i * 46, Y(4.0) - 44); } } break;
            case 5:   // slatted lava vents
                for (int k = 0; k < 3; k++) { int a = x0 + 24 + k * 72; Hole((x, y) => x < a - 11 || x > a + 74 ? 99 : Math.Max(Math.Max(a - x, x - a - 63), Math.Max(Y(7.4) - y, y - Y(3.7)))); for (int y = Y(7.4) + 8; y < Y(3.7); y += 15) { c.Rect(a, y, 64, 7, Iron[1]); c.Rect(a, y + 6, 64, 1, lit); c.Rect(a, y, 64, 1, Iron[2]); } } break;
            case 6:   // pipes and valves
                foreach (var (o, w, i) in new[] { (30, 20, 0), (62, 12, 1), (92, 28, 0), (150, 14, 1), (178, 22, 0), (214, 12, 1) }) { var r = i == 0 ? Iron : Ramp("1A1014 2E1A1C 4A2620 7A3E28 A85C34"); c.Rect(x0 + o - 2, 0, w + 4, Y(2.5), Wall[0]); c.Shade(x0 + o, 0, x0 + o + w - 1, Y(2.5) - 1, (x, y) => { double u = (x - x0 - o) / (double)w; return u < .12 ? r[2] : u < .3 ? r[3] : u < .7 ? r[2] : r[1]; }); foreach (int y in new[] { Y(7.6), Y(5.2) + o % 30, Y(3.4) }) { c.Rect(x0 + o - 2, y, w + 4, 6, r[2]); c.Rect(x0 + o - 2, y, w + 4, 1, r[4]); } }
                foreach (var (o, y) in new[] { (106, 6.2), (189, 5.0) }) { c.Ellipse(new(x0 + o, Y(y)), 15, 15, Haz[0]); c.Ellipse(new(x0 + o, Y(y)), 11, 11, Wall[0]); for (int k = 0; k < 3; k++) { double a = k * Tau / 6; c.Limb(new(x0 + o - Math.Cos(a) * 12, Y(y) - Math.Sin(a) * 12), new(x0 + o + Math.Cos(a) * 12, Y(y) + Math.Sin(a) * 12), 1.6, 1.6, Haz[0]); } } break;
            case 7:   // spray-painted band mark
                var art = new PixelCanvas(256, 200); Skull(art, 128, 84, 30, Ramp("4A2026 4A2026 5A262A 5A262A 6A2E2E"), Wall[0]); for (int y = 0; y < 200; y++) for (int x = 0; x < 256; x++) if (art.Get(x, y).A > 0 && Fbm(x / 6.0, y / 10.0, 88, 3) > .36) c.Set(x0 + x, Y(8.4) + y, art.Get(x, y)); for (int i = 0; i < 9; i++) c.Rect(cx - 60 + i * 15, Y(4.1), 2, 6 + (int)(Hash(i, 1, 3) * 26), C("4A2026")); break;
        }
    }

    static readonly Dictionary<char, string> Font = new() { ['S'] = "111100111001111", ['T'] = "111010010010010", ['A'] = "111101111101101", ['G'] = "111100101101111", ['E'] = "111100110100111" };
    static void Text(PixelCanvas c, string s, int x, int y, int k, Rgba col, Rgba shade) { foreach (char q in s) { for (int i = 0; i < 15; i++) if (Font[q][i] == '1') { c.Rect(x + i % 3 * k, y + i / 3 * k, k, k, col); c.Rect(x + i % 3 * k, y + i / 3 * k + k - 1, k, 1, shade); } x += 4 * k; } }

    static PixelCanvas Ground()
    {
        const int w = 1536; var c = new PixelCanvas(w, 80);
        c.Shade(0, 0, w - 1, 79, (x, y) =>
        {
            int sec = x / 128, k = x % 64; bool grate = sec % 4 == 2 || sec == 7;
            if (y == 0) return C("FFD27A"); if (y == 1) return C("D0783A"); if (y < 14) { if (grate && y > 3 && y < 12) return (x + y) % 8 < 2 || x % 8 == 0 ? Iron[2] : C(y > 8 ? "8A4E20" : "4A2A1C"); return k == 0 || y == 13 ? Iron[0] : k == 1 || y == 2 ? Iron[4] : (x + y / 3 % 2 * 4) % 8 < 3 && y % 3 == 1 && y < 12 ? Iron[3] : Iron[2]; } if (y < 17) return Ink;
            int g = x % 192; double u = (g - 96) / 74.0; bool open = Math.Abs(u) < 1 && y > 25 + 8 * u * u && y < 74; if (open) return g % 24 < 3 ? Iron[0] : Rgba.Clear; bool rim = Math.Abs(u) < 1.03 && y > 23 + 8 * u * u && y < 76;
            return rim ? C("8A4632") : y == 17 ? Iron[3] : g < 3 ? Iron[0] : (g is 8 or 182) && y % 12 == 4 ? Iron[4] : Iron[1];
        });
        for (int x = 5; x < w; x += 64) Rivets(c, x, x + 52, 11, 52); return c;
    }

    static PixelCanvas Fore()
    {
        const int w = 1600; var c = new PixelCanvas(w, 416); var d = Ramp("08060A 120D14 201720 33242E");
        Columns(c, x => 400 - Noise(x / 20.0, 2, 8, w / 20) * 14, (x, y, q) => q < 1 ? d[2] : d[0]);
        for (int x = 0; x < w; x++) { double h = 30 + Noise(x / 40.0, 5, 6, w / 40) * 8; for (int y = 0; y < h; y++) c.Set(x, y, h - y < 1.5 ? d[2] : d[0]); }
        for (int k = 0; k < 7; k++) { int a = k * 229 + 20, n = 150 + k % 3 * 40; for (int s = 0; s < n; s++) { double t = s / (n - 1.0); c.Rect((int)(a + n * t) % w, (int)(34 + 4 * t * (1 - t) * (20 + k % 2 * 14)), 3, 3, d[0]); } }
        return c;
    }

    // ---------- props ----------
    static PixelCanvas Fan() => PixelCanvas.Strip(Frames(6, 112, 112, (c, i, t) =>
    {
        for (int b = 0; b < 5; b++) { double a = (b + t) * Tau / 5; c.Shade(0, 0, 111, 111, (x, y) => { double dx = x + .5 - 56, dy = y + .5 - 56, r = Math.Sqrt(dx * dx + dy * dy), q = Math.Atan2(dy, dx) - a - r * .008; q = Math.Atan2(Math.Sin(q), Math.Cos(q)); return r < 53 && Math.Abs(q) < .36 ? q < -.3 ? C("8A4A30") : q < 0 ? Iron[2] : Iron[1] : Rgba.Clear; }); }
        c.Ellipse(new(56, 56), 11, 11, Iron[2]); c.Ellipse(new(55, 55), 6, 6, Iron[3]); foreach (int r in new[] { 22, 38, 52 }) for (int a = 0; a < 360; a++) c.Set((int)(56 + Math.Cos(a * Tau / 360) * r), (int)(56 + Math.Sin(a * Tau / 360) * r), Iron[0]); c.Rect(0, 55, 112, 2, Iron[0]); c.Rect(55, 0, 2, 112, Iron[0]);
        for (int y = 0; y < 112; y++) for (int x = 0; x < 112; x++) if ((x - 55.5) * (x - 55.5) + (y - 55.5) * (y - 55.5) > 56 * 56) c.Erase(x, y);
    }));

    static PixelCanvas Beacon() => PixelCanvas.Strip(Frames(8, 96, 72, (c, i, t) =>
    {
        c.Rect(46, 0, 4, 8, Iron[2]); c.Rect(38, 7, 20, 5, Iron[3]); c.Rect(38, 7, 20, 1, Iron[4]); double a = Math.Cos(t * Tau), b = Math.Sin(t * Tau); c.Rect(40, 12, 16, 13, C("9A5A1E")); c.Rect((int)(45 + a * 5), 12, 6, 13, b > 0 ? C("FFE9A0") : C("E09A2C")); c.Rect(38, 25, 20, 2, Iron[2]); c.Outline(Ink);
        foreach (int s in new[] { -1, 1 }) { double k = Math.Max(0, a * s); if (k < .15) continue; c.Shade(0, 0, 95, 71, (x, y) => { double dx = (x + .5 - 48) * s, dy = y + .5 - 18; if (dx < 11 || Math.Abs(dy - dx * .28) > 3 + dx * .3 || c.Get(x, y).A > 0) return Rgba.Clear; double v = k * (1 - dx / 48); return v * 3 > PixelCanvas.Bayer(x, y) + .2 ? C("FFC24A").WithAlpha((byte)(v > .5 ? 70 : 40)) : Rgba.Clear; }); }
    }));

    static PixelCanvas CaseStack() { var c = new PixelCanvas(72, 88); var a = Lounge.Case(); c.Blit(a, 2, 44); c.Blit(a, 4, 5, true); return c; }
    static PixelCanvas Drum() { var c = new PixelCanvas(56, 56); c.Ellipse(new(28, 28), 26, 26, C("6A4430")); c.Ellipse(new(28, 28), 23, 23, C("4A2E26")); for (int r = 8; r < 20; r += 3) c.Ellipse(new(28, 28), 28 - r, 28 - r, r % 2 == 0 ? Iron[1] : Iron[3]); c.Ellipse(new(28, 28), 7, 7, C("6A4430")); c.Ellipse(new(28, 28), 3, 3, Ink); c.Outline(Ink); return c; }

    /// <summary>End door: blazing stage light with the crowd waiting in it.</summary>
    static PixelCanvas Door() => PixelCanvas.Strip(Frames(6, 160, 224, (c, i, t) =>
    {
        bool In(int x, int y) => x >= 28 && x < 132 && y >= 52 + Math.Max(0, Math.Abs(x + .5 - 80) - 34) && y < 224;
        c.Shade(28, 40, 131, 223, (x, y) => { if (!In(x, y)) return Rgba.Clear; double a = Math.Atan2(y - 210, x - 80), d = Math.Sqrt((x - 80) * (x - 80) * .8 + (y - 160) * (y - 160)) / 130; return Pick(Ramp("5A2A3A 9A4A34 E08A3A FFC86A FFE9B0 FFF6DC"), 1.02 - d + (Math.Sin(a * 18 + t * Tau) > .4 ? .1 : 0), x, y, .8); });
        for (int k = 0; k < 7; k++) { double x = 36 + k * 15, y = 196 + Hash(k, 1, 5) * 8 + Math.Sin(t * Tau + k * 2) * 3; var b = C("3A1A24"); c.Ellipse(new(x, y), 6, 7, b); c.Rect((int)x - 8, (int)y + 6, 16, 40, b); if (k % 2 == 0) { c.Limb(new(x + 6, y + 10), new(x + 9, y - 10), 2.5, 2, b); c.Rect((int)x + 6, (int)y - 15, 7, 6, b); c.Rect((int)x + 6, (int)y - 19, 2, 5, b); c.Rect((int)x + 11, (int)y - 19, 2, 5, b); } }
        c.Shade(8, 26, 151, 223, (x, y) => { if (In(x, y)) return Rgba.Clear; double cut = Math.Max(0, Math.Abs(x + .5 - 80) - 46); if (y < 28 + cut) return Rgba.Clear; bool lip = In(x + 2, y) || In(x - 2, y) || In(x, y + 2); return lip ? C("FFD27A") : x is 9 or 10 || y - 28 - cut < 2 ? Iron[4] : y % 28 == 0 ? Iron[0] : Iron[2]; });
        for (int y = 74; y < 216; y += 28) { Rivets(c, 14, 14, y, 9); Rivets(c, 143, 143, y, 9); } Hazard(c, 20, 200, 7, 24); Hazard(c, 133, 200, 7, 24); Skull(c, 80, 24, 11, Ramp("2A2028 5A4A50 85756E B09E8C D8C6A8"), C("FFC24A")); c.Outline(Ink);
    }));

    // ---------- loose gameplay sprites: ink outline, bright lip, hazard paint ----------
    static PixelCanvas ObAmp()
    {
        var c = new PixelCanvas(48, 40); Cabinet(c, 1, 11, 46, 28, Ramp("16131C 2A2734 474657 8088A0"), C("FFC24A"), C("E2622B"), new[] { 9.0 }); Box(c, 4, 1, 40, 11, Iron, 3); c.Rect(4, 1, 40, 2, C("FFD27A")); c.Rect(7, 5, 34, 4, C("B07A3A")); for (int k = 0; k < 6; k++) c.Rect(9 + k * 5, 6, 2, 2, Ink); c.Rect(37, 5, 3, 4, C("FFE9A0")); c.Outline(Ink); return c;
    }

    static PixelCanvas ObStack()
    {
        var c = new PixelCanvas(64, 72); var m = Ramp("16131C 2A2734 474657 8088A0"); Cabinet(c, 1, 37, 62, 34, m, C("FFC24A"), C("E2622B"), new[] { 12.0 }); Cabinet(c, 3, 3, 58, 34, m, C("FFC24A"), C("E2622B"), new[] { 12.0 }); c.Rect(3, 1, 58, 2, C("FFD27A")); c.Rect(3, 3, 58, 1, C("D0783A")); c.Rect(18, 34, 28, 5, Iron[1]); Hazard(c, 19, 35, 26, 3); c.Outline(Ink); return c;
    }

    static PixelCanvas ObSpikes()
    {
        var c = new PixelCanvas(64, 20); Hazard(c, 1, 14, 62, 5); c.Rect(1, 13, 62, 1, Iron[4]); for (int k = 0; k < 7; k++) { double x = 5 + k * 9, top = k % 2 == 0 ? 1 : 4; c.Poly(new Pt[] { new(x - 4, 14), new(x, top), new(x + 4, 14) }, (a, b) => a < x ? C("C8CEDC") : Iron[3]); c.Set((int)x, (int)top + 1, C("FFFFFF")); } c.Outline(Ink); return c;
    }

    static void VentBase(PixelCanvas c, bool on) { Box(c, 1, 310, 38, 9, Iron, 3); Hazard(c, 3, 315, 34, 3); for (int k = 0; k < 4; k++) c.Rect(5 + k * 8, 311, 6, 3, on ? C("FFE9A0") : Ink); Box(c, 1, 1, 38, 8, Iron, 3); for (int k = 0; k < 4; k++) c.Rect(5 + k * 8, 5, 6, 3, on ? C("FFC24A") : Ink); }
    static PixelCanvas Vent() { var c = new PixelCanvas(40, 320); VentBase(c, false); c.Outline(Ink); return c; }
    static PixelCanvas FireGate() => PixelCanvas.Strip(Frames(6, 40, 320, (c, i, t) =>
    {
        c.Shade(0, 8, 39, 311, (x, y) => { double n = Fbm(x / 6.0, (y + t * 304) / 19.0, 47, 2, 0, 16), wob = Math.Sin(y * Tau / 76 + t * Tau) * 2.2, e = Math.Abs(x + .5 - 20 - wob) / 18, q = 1.12 - e * e * .95 + (n - .5) * .75; return q > .34 ? Pick(Fire, (q - .2) * .95, x, y, .3) : Rgba.Clear; });
        VentBase(c, true); c.Outline(Ink);
    }));

    static PixelCanvas ObLight()
    {
        var c = new PixelCanvas(48, 40); c.Rect(21, 1, 6, 6, Iron[3]); c.Limb(new(9, 8), new(9, 20), 1.6, 1.6, Iron[4]); c.Limb(new(39, 8), new(39, 20), 1.6, 1.6, Iron[4]); c.Rect(8, 6, 32, 3, Iron[4]);
        c.Poly(new Pt[] { new(14, 11), new(34, 11), new(41, 28), new(7, 28) }, (x, y) => x < 17 ? C("8088A0") : x < 32 ? Iron[3] : Iron[2]); Hazard(c, 12, 18, 24, 4); c.Rect(5, 28, 38, 4, Iron[4]); c.Rect(7, 32, 34, 4, C("FFD27A")); c.Rect(12, 33, 22, 3, C("FFF6DC")); c.Line(new(30, 32), new(26, 35), Ink); c.Line(new(24, 1), new(29, 0), Haz[2]); c.Outline(Ink); return c;
    }

    static PixelCanvas Pillar(bool broken)
    {
        var c = new PixelCanvas(64, 320); var m = Ramp("16131C 25222E 383543 565365 7A7F92");
        double Low(int x) => 226 + (Hash(x / 5, 1, 3) - .5) * 26 + Math.Abs(x - 26) * .7; double High(int x) => 74 + (Hash(x / 5, 2, 3) - .5) * 24 - Math.Abs(x - 38) * .6;
        c.Shade(0, 0, 63, 319, (x, y) =>
        {
            bool cap = y < 18 || y > 299; int w = cap ? 2 : 9; if (x < w || x > 63 - w) return Rgba.Clear; double cut = broken ? Math.Min(Low(x) - y, y - High(x)) : -99; if (cut > 0) return Rgba.Clear;
            if (cut > -3) return C(cut > -1.5 ? "FFC24A" : "DB5E1E"); if (cut > -7 && Hash(x / 2, y / 2, 5) > .4) return C("6B1A18");
            if (cap) return y is 0 or 300 ? m[4] : y is 17 or 319 ? m[0] : x < 5 ? m[4] : m[2]; if (y % 60 is >= 18 and < 26) return y % 60 == 18 ? m[4] : y % 60 == 25 ? m[0] : m[3];
            if (x < 12) return m[4]; if (x < 20) return m[3]; if (x is 20 or 43) return m[0]; if (x < 44) { int q = (y + (x < 32 ? x : 63 - x)) % 30; return q < 3 ? m[3] : m[1]; } return x > 52 ? m[1] : m[2];
        });
        for (int y = 21; y < 300; y += 60) foreach (int x in new[] { 13, 30, 48 }) if (c.Get(x, y).A > 0) { c.Set(x, y, m[4]); c.Set(x, y + 1, m[0]); }
        if (broken) foreach (var (x, a, b) in new[] { (17, 226, 204), (28, 226, 196), (45, 232, 214), (24, 70, 92), (40, 72, 104) }) { c.Limb(new(x, a), new(x + (a > 100 ? 4 : -3), b), 1.4, 1, m[3]); }
        c.Outline(Ink); return c;
    }

    static PixelCanvas Rubble()
    {
        var c = new PixelCanvas(64, 32); foreach (var (x, y, r, k) in new[] { (14, 22, 11, 1), (48, 23, 10, 2), (32, 17, 14, 3), (22, 27, 8, 4), (41, 28, 7, 5), (56, 28, 6, 6), (7, 28, 5, 7) }) c.Poly(Enumerable.Range(0, 6).Select(i => { double a = i * Tau / 6 + k, q = r * (.75 + .3 * Hash(i, k, 2)); return new Pt(x + Math.Cos(a) * q, Math.Min(31, y + Math.Sin(a) * q * .85)); }).ToArray(), (a, b) => b < y - r * .3 ? C("7A7F92") : a < x ? Iron[3] : Iron[2]);
        c.Limb(new(38, 14), new(54, 3), 1.6, 1.4, Iron[4]); foreach (var (x, y) in new[] { (20, 24), (35, 26), (46, 25), (28, 29) }) { c.Rect(x, y, 4, 2, C("DB5E1E")); c.Rect(x + 1, y, 2, 1, C("FFC24A")); } c.Outline(Ink); return c;
    }

    static PixelCanvas Debris() => PixelCanvas.Strip(Frames(6, 16, 16, (c, i, _) =>
    {
        switch (i)
        {
            case 0: c.Poly(new Pt[] { new(3, 4), new(10, 2), new(14, 8), new(9, 14), new(2, 11) }, (x, y) => y < 6 ? Iron[4] : x < 8 ? Iron[3] : Iron[2]); break;
            case 1: c.Limb(new(3, 12), new(12, 3), 2, 2, Iron[4]); c.Limb(new(5, 13), new(13, 5), .8, .8, Iron[2]); break;
            case 2: c.Ellipse(new(8, 8), 6, 6, Iron[3]); c.Ellipse(new(8, 8), 4.5, 4.5, Ink); c.Ellipse(new(8, 8), 2, 2, C("E2622B")); for (int x = 9; x < 15; x++) for (int y = 9; y < 15; y++) c.Erase(x, y); break;
            case 3: c.Poly(new Pt[] { new(2, 3), new(13, 5), new(11, 12), new(4, 13) }, (x, y) => (x + y) % 8 < 4 ? Haz[2] : Ink); break;
            case 4: c.Poly(new Pt[] { new(3, 9), new(7, 2), new(13, 7), new(10, 13) }, (x, y) => y > 8 ? C("FFC24A") : x < 8 ? Iron[4] : Iron[2]); c.Rect(5, 9, 6, 1, C("DB5E1E")); break;
            case 5: c.Rect(4, 5, 8, 7, Iron[3]); c.Rect(4, 5, 8, 2, Iron[4]); c.Rect(6, 2, 4, 3, Iron[3]); c.Rect(7, 8, 2, 2, Ink); break;
        }
        c.Outline(Ink);
    }));

    static (PixelCanvas, PixelCanvas, PixelCanvas) Catwalk()
    {
        PixelCanvas S(int e)
        {
            var c = new PixelCanvas(32, 26); c.Rect(0, 0, 32, 1, C("FFD27A")); c.Rect(0, 1, 32, 1, C("D0783A")); c.Rect(0, 2, 32, 5, Iron[3]); for (int x = 1; x < 32; x += 4) c.Rect(x, 3, 2, 2, Iron[1]); Hazard(c, 0, 7, 32, 4); c.Rect(0, 11, 32, 1, Iron[0]); Truss(c, 0, 12, 32, 12, Iron); c.Rect(0, 24, 32, 1, Iron[0]);
            if (e != 0) { int x = e < 0 ? 0 : 27; Box(c, x, 2, 5, 23, Iron, 3); Rivets(c, x + 1, x + 1, 5, 9); Rivets(c, x + 1, x + 1, 18, 9); } return c;
        }
        return (S(-1), S(0), S(1));
    }
}

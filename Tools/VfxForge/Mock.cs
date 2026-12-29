using System.IO.Compression;
using ForgeCore;

namespace VfxForge;

/// <summary>Effects over a real arena shot (Logs/shots, taken by SceneShots in Unity) at 1x, to judge scale and clutter.</summary>
public static partial class Mock
{
    public static void Run(string root, string outDir, List<Effect> all)
    {
        PixelCanvas big = Load(Path.Combine(root, "Logs", "shots", "arena_mid.png")), arena = new(big.Width / 2, big.Height / 2);
        for (int y = 0; y < arena.Height; y++) for (int x = 0; x < arena.Width; x++) arena.Px[y * arena.Width + x] = big.Get(x * 2, y * 2);
        const int floor = 296, goat = 478; // where the shot has them
        var fx = all.ToDictionary(e => e.Name);
        PixelCanvas Fighter(string id, string clip, int frame)
        {
            PixelCanvas strip = Load(Path.Combine(root, "Assets", "Art", "Characters", id, $"{id}_{clip}.png")); int h = strip.Height, w = id == "funky" ? h * 4 / 3 : h; PixelCanvas o = new(w, h);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = strip.Get(Math.Min(frame, strip.Width / w - 1) * w + x, y);
            return o;
        }
        void Put(PixelCanvas c, string name, int frame, double x, double y, bool flip = false, Rgba? tint = null, double alpha = 1)
        {
            Effect e = fx[name]; PixelCanvas f = e.Frames[Math.Min(frame, e.Frames.Count - 1)]; Rgba t = tint ?? new Rgba(255, 255, 255);
            int left = (int)x - (flip ? f.Width - e.PivotX : e.PivotX), top = (int)y - (f.Height - e.PivotY);
            for (int j = 0; j < f.Height; j++) for (int i = 0; i < f.Width; i++)
            {
                Rgba p = f.Get(flip ? f.Width - 1 - i : i, j); if (p.A == 0) continue;
                c.Set(left + i, top + j, new Rgba((byte)(p.R * t.R / 255), (byte)(p.G * t.G / 255), (byte)(p.B * t.B / 255), (byte)(p.A * alpha)));
            }
        }
        void Funky(PixelCanvas c, string clip, int frame, int x, bool flip = false, int up = 0) { PixelCanvas f = Fighter("funky", clip, frame); c.Blit(f, x - f.Width / 2, floor - f.Height + 8 - up, flip); }
        void Remix(PixelCanvas c, string move, string standIn, int frame, int x, int markBack = 0) // stand-in pose until the remix clip is drawn
        {
            Put(c, "mark_metal_goat", 2, x - 34 - markBack, floor - 78);
            bool drawn = File.Exists(Path.Combine(root, "Assets", "Art", "Characters", "funky", $"funky_remix_{move}.png")); Funky(c, drawn ? "remix_" + move : standIn, frame, x);
        }
        PixelCanvas Shot(Action<PixelCanvas> draw) { var c = new PixelCanvas(arena.Width, arena.Height); Array.Copy(arena.Px, c.Px, c.Px.Length); draw(c); return c; }
        Rgba ember = CorePalette.Ember, lava = Rgba.Hex("FF9C2E"), crimson = Rgba.Hex("D4123F");

        var scenes = new List<PixelCanvas>
        {
            Shot(c => { Funky(c, "quick_draw", 3, 70); Put(c, "dust_kick", 2, 64, floor); Put(c, "slash_quick_draw", 1, 70, floor - 27); Funky(c, "rake", 3, 210); Put(c, "slash_rake_a", 1, 210, floor - 32); Funky(c, "banana_boogie", 4, 340); Put(c, "slash_banana_boogie", 1, 340, floor - 26); }),
            Shot(c => { Funky(c, "cyclone", 3, 110); Put(c, "slash_cyclone", 3, 110, floor - 27); Funky(c, "execution", 4, 415); Put(c, "cut_line", 2, goat, floor - 44); c.Blit(Fighter("goat", "idle", 0), goat - 80, floor - 152, true); Put(c, "slash_execution", 3, 415, floor - 27); Put(c, "hit_heavy", 1, 462, floor - 34); Put(c, "hit_ring", 2, 462, floor - 34); Put(c, "hit_sparks", 2, 462, floor - 34); Put(c, "chips_metal", 4, 462, floor - 34); }),
            Shot(c => { Put(c, "axe_cleave", 1, goat, floor, true); Funky(c, "hurt", 0, 385); Put(c, "hurt_burst", 2, 392, floor - 28); Put(c, "hurt_bits", 3, 392, floor - 28, true); Put(c, "axe_hammer", 1, 150, floor); Edge(c, crimson, .7); }),
            Shot(c =>
            {
                PixelCanvas clean = new(c.Width, c.Height); Array.Copy(c.Px, clean.Px, c.Px.Length);
                Put(c, "shield_back", 0, goat, floor, false, CorePalette.Ink, .6); Put(c, "shield_flame", 2, goat, floor, false, lava);
                c.Blit(Fighter("goat", "solo", 2), goat - 80, floor - 152, true); Put(c, "shield_plates", 1, goat, floor, false, Rgba.Hex("C9D2E6"));
                Funky(c, "quick_draw", 3, 385); Put(c, "shield_ripple", 1, goat, floor, false, lava); Put(c, "deflect", 2, 418, floor - 34, true);
                for (int x = 60; x < 330; x += 51) { for (int k = 0; k < 2; k++) Put(c, "tel_base", 0, x + k * 16, floor); Put(c, "tel_post", 0, x, floor); }
            }),
            Shot(c => { Put(c, "shield_break", 4, goat, floor, false, Rgba.Hex("C9D2E6")); Put(c, "go_now", 2, goat, floor - 44); Funky(c, "dodge", 2, 160); Put(c, "evade", 2, 160, floor - 30); Funky(c, "heal", 3, 320); Put(c, "heal", 5, 320, floor); }),
            // Goat remixes over the same arena, laid out like the first two scenes so the two sets can be compared.
            Shot(c => { Remix(c, "horn_rush", "quick_draw", 5, 80, 0); Put(c, "remix_horn_rush", 1, 80, floor - 26); Remix(c, "iron_cleave", "rake", 7, 220); Put(c, "remix_iron_cleave", 1, 220, floor - 24); Remix(c, "forge_hammer", "banana_boogie", 9, 400); Put(c, "remix_forge_hammer", 1, 400, floor - 29); Put(c, "remix_iron_cleave_echo", 1, 530, floor - 24); }),
            Shot(c => { Remix(c, "steel_tempest", "cyclone", 10, 100); Put(c, "remix_steel_tempest", 4, 100, floor - 30); Put(c, "remix_forge_shock", 2, 270, floor); Remix(c, "forge_hammer", "land", 11, 270); Remix(c, "apocalypse", "execution", 13, 415); c.Blit(Fighter("goat", "idle", 0), goat - 80, floor - 152, true); Put(c, "remix_eruption", 5, 415, floor); Put(c, "hit_metal", 1, 590, floor - 40); }),
            Shot(c => { Remix(c, "apocalypse", "execution", 9, 80); Put(c, "remix_strum", 1, 80, floor - 19); Put(c, "mark_metal_goat", 2, 225, floor - 72); Funky(c, "idle", 0, 225); Funky(c, "iron_guard", 4, 330); Put(c, "iron_guard_up", 3, 330, floor); Funky(c, "iron_guard", 8, 430); Put(c, "iron_guard_hit", 2, 430, floor - 34); Funky(c, "idle", 0, 540); Put(c, "iron_guard_ready", 5, 540, floor); })
        };
        void Edge(PixelCanvas c, Rgba tint, double alpha)
        {
            PixelCanvas f = fx["edge_frame"].Frames[0]; int Fold(int v, int size) => v < 32 ? v : v >= size - 32 ? 96 - (size - v) : 32 + v % 32;
            for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) if (f.Get(Fold(x, c.Width), Fold(y, c.Height)).A > 0) c.Set(x, y, tint.WithAlpha((byte)(alpha * 255)));
        }
        var sheet = new PixelCanvas(arena.Width * 2, arena.Height * ((scenes.Count + 1) / 2));
        for (int i = 0; i < scenes.Count; i++) { sheet.Blit(scenes[i], i % 2 * arena.Width, i / 2 * arena.Height); scenes[i].Upscale(2).SavePng(Path.Combine(outDir, $"mock{i}.png")); }
        sheet.SavePng(Path.Combine(outDir, "mock.png"));
    }

    /// <summary>Reads 8-bit RGB or RGBA PNG files.</summary>
    public static PixelCanvas Load(string path)
    {
        byte[] b = File.ReadAllBytes(path); int at = 8, w = 0, h = 0, bpp = 4; using var data = new MemoryStream();
        while (at < b.Length)
        {
            int len = (b[at] << 24) | (b[at + 1] << 16) | (b[at + 2] << 8) | b[at + 3]; string type = System.Text.Encoding.ASCII.GetString(b, at + 4, 4); int d = at + 8;
            if (type == "IHDR") { w = (b[d + 2] << 8) | b[d + 3]; h = (b[d + 6] << 8) | b[d + 7]; bpp = b[d + 9] == 6 ? 4 : 3; }
            else if (type == "IDAT") data.Write(b, d, len);
            at += len + 12;
        }
        data.Position = 0; using var z = new ZLibStream(data, CompressionMode.Decompress); using var raw = new MemoryStream(); z.CopyTo(raw);
        byte[] r = raw.ToArray(), prev = new byte[w * bpp], cur = new byte[w * bpp]; var c = new PixelCanvas(w, h);
        for (int y = 0, i = 0; y < h; y++)
        {
            int filter = r[i++];
            for (int x = 0; x < cur.Length; x++)
            {
                int a = x >= bpp ? cur[x - bpp] : 0, up = prev[x], ul = x >= bpp ? prev[x - bpp] : 0, p = a + up - ul, pa = Math.Abs(p - a), pb = Math.Abs(p - up), pc = Math.Abs(p - ul);
                cur[x] = (byte)(r[i++] + filter switch { 0 => 0, 1 => a, 2 => up, 3 => (a + up) / 2, _ => pa <= pb && pa <= pc ? a : pb <= pc ? up : ul });
            }
            for (int x = 0; x < w; x++) c.Px[y * w + x] = new Rgba(cur[x * bpp], cur[x * bpp + 1], cur[x * bpp + 2], bpp == 4 ? cur[x * bpp + 3] : (byte)255);
            (prev, cur) = (cur, prev);
        }
        return c;
    }
}

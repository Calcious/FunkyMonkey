using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>The portraits of Hitmaker, and the sheets that compare it with the outfits it could be mistaken for.</summary>
public static partial class Portraits
{
    public static void SaveHitmaker(string art, string prev)
    {
        string at = Path.Combine(art, "Portraits"); foreach (var (c, n) in new[] { (HitBust(FunkyLook.Hitmaker), ""), (HitHead(false), "_48"), (HitHead(true), "_32") }) c.SavePng(Path.Combine(at, $"funky_hitmaker{n}.png"));
    }
    /// <summary>Saturday Night above, Hitmaker, Headliner below; then close up; then the portraits in three sizes.</summary>
    public static void HitmakerSheet(string prev)
    {
        var pick = new[] { ("idle", 0), ("idle", 6), ("run", 1), ("run", 4), ("jump", 0), ("fall", 0), ("quick_draw", 4), ("rake", 4), ("cyclone", 6), ("victory", 17), ("iron_guard", 11), ("remix_spotlight_step", 9), ("remix_flash_dance", 12), ("remix_glitter_burst", 23), ("remix_star_spin", 14), ("remix_supernova_finale", 32) };
        const int w = 130, h = 122, cols = 8; var sets = new[] { FunkyLook.Saturday, FunkyLook.Hitmaker, FunkyLook.Headliner }.Select(l => FunkyClips.All(l).ToDictionary(c => c.Name, c => c.Frames)).ToArray(); string[] back = { "14131A", "1F5A57" };
        var o = new PixelCanvas(cols * w, pick.Length / cols * 3 * h);
        for (int i = 0; i < pick.Length; i++) for (int k = 0; k < 3; k++) { var t = new PixelCanvas(w, h); t.Fill(Rgba.Hex(back[i / cols])); t.Blit(sets[k][pick[i].Item1][pick[i].Item2].C, -31, h - 4 - 136); o.Blit(t, i % cols * w, (i / cols * 3 + k) * h); }
        o.Upscale(2).SavePng(Path.Combine(prev, "funky_hitmaker_vs_2x.png"));
        var near = new PixelCanvas(6 * 124, 3 * 124); int n = 0;
        foreach (var (c, i) in new[] { ("idle", 0), ("run", 1), ("fall", 0), ("rake", 4), ("quick_draw", 4), ("hurt", 0), ("jump", 3), ("heal", 3), ("wall_hang", 0), ("death", 9), ("cyclone", 6), ("dodge", 2), ("execution", 8), ("remix_flash_dance", 18), ("remix_glitter_burst", 13), ("remix_star_spin", 4), ("remix_supernova_finale", 15), ("remix_midnight_waltz", 6) })
        { var t = new PixelCanvas(124, 124); t.Fill(Rgba.Hex((n + n / 6) % 2 == 0 ? "24304A" : "1C2438")); t.Blit(sets[1][c][Math.Min(i, sets[1][c].Count - 1)].C, -34, 120 - 136); near.Blit(t, n % 6 * 124, n / 6 * 124); n++; }
        near.Upscale(4).SavePng(Path.Combine(prev, "funky_hitmaker_close_4x.png"));
        var p = new PixelCanvas(176, 192); p.Rect(0, 0, 176, 96, CorePalette.Midnight); p.Rect(0, 96, 176, 96, Rgba.Hex("14131A")); foreach (int y in new[] { 0, 96 }) { p.Blit(HitBust(FunkyLook.Hitmaker), 0, y); p.Blit(HitHead(false), 96, y + 24); p.Blit(HitHead(true), 144, y + 32); } p.Upscale(6).SavePng(Path.Combine(prev, "funky_hitmaker_portraits_6x.png"));
    }
    static PixelCanvas HitBust(FunkyLook L)
    {
        var b = new Bust(); foreach (var c in new[] { new Pt[] { new(40, 14), new(30, 6), new(18, 5), new(6, 10) }, new Pt[] { new(36, 18), new(24, 13), new(13, 14), new(4, 22) } }) b.F.Add(Mat.Metal, Ink, t => { var q = Curve(c, 8); t.Free(Gold.Mid, q.ToArray()); t.Free(Gold.Light, q.Select(v => v + new Pt(0, -1)).ToArray()); });
        Unline(Funky(L), b.F.C);
        // the hat is a gold record: grooves instead of straw, a light down the front, the label on top
        void Hat(Rgba k, params double[] v) { var t = new PixelCanvas(96, 96); var q = new Pt[v.Length / 2]; for (int i = 0; i < q.Length; i++) q[i] = new(v[i * 2], v[i * 2 + 1]); t.Poly(q, k); for (int i = 0; i < t.Px.Length; i++) if (t.Px[i].A > 0 && InHat.Contains(b.F.C.Px[i])) b.F.C.Px[i] = k; }
        InHat = new() { L.Straw.Dark, L.Straw.Mid, L.Straw.Light, L.Straw.Hi, L.Accent, L.AccentDark, L.AccentHi, Gold.Mid, Gold.Hi, Gold.Light, Gold.Dark, White };
        Hat(L.Straw.Mid, 0, 30, 44, 0, 54, 0, 95, 40, 60, 39, 26, 33); Hat(L.Straw.Light, 46, 0, 0, 27, 6, 31, 20, 32); Hat(L.Straw.Dark, 54, 2, 95, 40, 76, 40, 56, 6);
        foreach (var (y, w) in new[] { (17.0, 23.0), (22, 31), (27, 39), (32, 46) }) for (int s = 0; s < 2; s++) { var arc = Enumerable.Range(0, 25).SelectMany(i => { double a = (i - 12) / 12.0; return new[] { 48.5 + a * w, y + a * (y - 12) * .32 + 2.6 * (1 - a * a) + s * 0 }; }).ToArray(); for (int i = 0; i + 3 < arc.Length; i += 2) Hat(i > 34 ? Rgba.Hex("7A4412") : L.Straw.Dark, arc[i], arc[i + 1], arc[i + 2] + .6, arc[i + 3], arc[i + 2] + .6, arc[i + 3] + 1.1, arc[i], arc[i + 1] + 1.1); }
        Hat(L.Straw.Hi, 43, 6, 46, 6, 30, 33, 22, 32); Hat(L.Accent, 36, 0, 60, 0, 62, 11, 56, 13.4, 48, 14, 40, 12.6, 33, 9); Hat(L.AccentHi, 46, 0, 48, 0, 39, 11, 35, 10); Hat(L.AccentDark, 53, 1, 60, 0, 62, 11, 58, 13); b.Bend(Gold.Hi, 3, 29, 12, 31, 26, 33, 46, 36, 66, 39, 84, 41, 93, 40);
        // jacket only hung over: black silk between the edges, record on the near shoulder
        b.Hard(L.Shirt, 2, 2, 1, 36, 74, 43, 71, 55, 97, 40, 97).Hard(L.Shirt, 0, 2, 0, 66, 73, 72, 76, 69, 97, 60, 97).Line(L.Shirt.Hi, 43, 72, 54, 97);
        b.Hard(L.Haori, 3, 3, 1, 8, 97, 11, 85, 22, 76, 35, 71, 39, 76, 42, 97).Line(Gold.Mid, 36, 72, 39, 77, 42, 97).Hard(L.HaoriFar, 1, 3, 0, 70, 75, 78, 78, 87, 85, 90, 97, 71, 97).Line(Gold.Dark, 71, 76, 72, 97);
        Pt c0 = new(21, 85); b.F.Add(Mat.Gold, Ink, t => t.C.Ellipse(c0, 13, 13, (u, v) => { double d = Math.Sqrt(u * u + v * v); if (d < .1) return Ink; if (d < .38) return u + v < -.12 ? L.AccentHi : L.Accent; bool shine = Math.Abs(u + v) < .55 * d; return shine ? d > .9 ? Gold.Light : (int)(d * 13) % 3 == 0 ? Gold.Light : Gold.Hi : d > .92 ? Gold.Dark : (int)(d * 13) % 2 == 0 ? Gold.Mid : Gold.Dark; }));
        // beads again over the shirt
        foreach (var (x, y, r) in new[] { (41.0, 79.0, 3.6), (45, 86, 3.8), (51, 91, 4), (66, 80, 3.4), (64, 87, 3.6) }) Ball(b, x, y, r, L.Bead); Ball(b, 58, 92, 4.8, L.Master);
        // the gold bar over the lenses
        b.Flat(Gold.Mid, 38, 40, 60, 41, 63, 40, 79, 39, 79, 43, 63, 44, 60, 45, 38, 44).Line(Gold.Hi, 39, 41, 59, 42).Line(Gold.Light, 63, 41, 78, 40).Line(Gold.Dark, 39, 44, 60, 45).Line(Gold.Dark, 63, 44, 78, 43);
        return b.Done(L.Rim);
    }
    static HashSet<Rgba> InHat;
    static PixelCanvas HitHead(bool small) => HeadStudy(FunkyLook.Hitmaker, small);
}

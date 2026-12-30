using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Electro Pop Flamingo and what Funky learns from her: five-pointed stars cut like glass (Gem), satin ribbons of light that turn over and show their other side (Ribbon),
/// petals, splinters and confetti. A star is never plain: it has facets or it is only an outline of light. What ends breaks into triangles (Crack).
/// Hers is hot pink with aqua on the back. Funky's adds his magenta and gold. Nothing here is plain red: that is the color of warnings.
/// </summary>
public static class Pop
{
    static readonly Rgba Hot = Rgba.Hex("FF1493"), Pink = Rgba.Hex("FF69BA"), Blush = Rgba.Hex("FFB6E8"), Purple = Rgba.Hex("A020F0"), Blue = Rgba.Hex("00BFFF"), Aqua = Rgba.Hex("00FFFF"), Gild = Rgba.Hex("FFD700"),
        White = Rgba.Hex("FFFFFF"), Black = Rgba.Hex("1A1A1A"), Coal = Rgba.Hex("2B2B2B"), Deep = Rgba.Hex("5A14A0"), Ice = Rgba.Hex("C8FBFF"), Butter = Rgba.Hex("FFF1A0"), Amber = Rgba.Hex("D98A00"), Rose = Rgba.Hex("B0106C");

    /// <summary>Front of the ribbon (edge, body, shade) and its back, once per age: fresh, cooling, nearly gone.</summary>
    static readonly Rgba[][] Hers = [[White, Blush, Hot, Ice, Aqua, Blue], [White, Pink, Hot, Ice, Aqua, Blue], [Blush, Hot, Purple, Aqua, Blue, Purple], [Pink, Purple, Deep, Blue, Purple, Deep]],
        Mine = [[White, Butter, Gild, White, Blush, Magenta], [White, Gild, Magenta, White, Pink, Magenta], [Butter, Magenta, Purple, Pink, Magenta, Purple], [Gild, Magenta, Deep, Magenta, Purple, Deep]];
    /// <summary>A cut star: light facet, dark facet, middle.</summary>
    static readonly Rgba[] PinkGem = [Blush, Hot, White], AquaGem = [Ice, Blue, White], GoldGem = [Butter, Gild, White], VioletGem = [Pink, Purple, White], MineGem = [Butter, Magenta, White], Flash = [White, White, White];
    static readonly Rgba[] Scraps = [Hot, Aqua, Gild, White, Purple, Blush], MyScraps = [Magenta, Gild, White, Aqua, Butter, Magenta];

    public static IEnumerable<Effect> All()
    {
        // ---------- Hers ----------

        // The crest of the sheet: a flamingo on one leg in a star of neon. Size, beat and place as the other marks.
        yield return Effect.Make("mark_flamingo", 88, 88, 6, 12, (c, i, _) =>
        {
            double k = new[] { 1.06, 1.02, 1, 1, 1, 1 }[i]; Pt m = new(44, 46); var a = new PixelCanvas(88, 88);
            Gem(a, m, 38.6 * k, .56, -90, [Rgba.Hex("3A0E5C"), Rgba.Hex("2A0A46"), Rgba.Hex("3A0E5C")]); Hollow(a, m, 39.6 * k, .56, -90, 5, Hot); Hollow(a, m, 38 * k, .56, -90, 2.2, i == 0 ? White : Blush);
            var b = new PixelCanvas(88, 88); Bird(b, m + new Pt(0, 1), k); if (i == 0) b = b.Silhouette(White); b.Outline(Black, true); a.Blit(b, 0, 0); a.Outline(Black);
            if (i is 1 or 2) Glint(a, m + new Pt(0, -36), 7 - i * 2, White); if (i == 5) Crack(a, .45, 3); c.Blit(a, 0, 0);
        }).With(reducedStart: 1);

        // Contact: a star of glass jumps out, turns into an outline and throws its five points away. 46 px to each side.
        yield return Effect.Make("hit_pop", 120, 120, 7, 24, (c, i, t) =>
        {
            Pt m = new(60, 60); if (i < 3) { var a = new PixelCanvas(120, 120); Gem(a, m, new[] { 40, 38, 27 }[i], .42, -90 + i * 9, i == 0 ? Flash : PinkGem); a.Outline(i == 0 ? Hot : White); a.Outline(Black); c.Blit(a, 0, 0); }
            if (i > 0) { var a = new PixelCanvas(120, 120); Hollow(a, m, 32 + Out(t) * 14, .5, -90 + i * 9, Math.Max(1.6, 6 - i), i < 3 ? White : i < 5 ? Hot : Purple); Crack(a, Math.Max(0, i - 3) * .24, 5); a.Outline(Black); c.Blit(a, 0, 0); }
            for (int k = 0; k < 5; k++) if (i > 0 && i < 6) Gems(c, m + new Pt(26 + Out(t) * 26, 0).Rotate(-54 + k * 72), 7 - i, i * 24 + k * 13, k % 2 == 0 ? AquaGem : PinkGem);
            Confetti(c, m, t, 12, 16, 52, 7, 12, Scraps);
        }).With(unscaled: true, reducedStart: 2);

        // The light she is about to step into: a pool on the floor with a flat star turning in it. 64 px wide. Loops. Pivot on the floor.
        yield return Effect.Make("pop_step_mark", 76, 44, 8, 14, (c, i, _) =>
        {
            Pt m = new(38, 34); c.Ellipse(m, 31, 7, Hot.WithAlpha(90)); FlatStar(c, m, 28, .23, i * 9, Blush); Ring(c, m.X, m.Y, 32, 7.6, 1.8, White); Ring(c, m.X, m.Y, 30, 6.4, 1.2, Hot, .4, 10, i / 8.0);
            for (int k = 0; k < 8; k++) { double v = Mod(k * .125 * 3 + i / 8.0, 1); Pt p = m + new Pt(Math.Cos(k * 2.4) * 28, Math.Sin(k * 2.4) * 5 - v * 27); if (p.Y > 1) c.Rect((int)p.X, (int)p.Y, 1, v < .5 ? 4 : 2, v < .3 ? White : v < .7 ? Pink : Purple); }
        }, pivotY: 10).With(loop: true);

        // Her low kick: a ribbon that rolls over itself, close to the floor. 160 px.
        yield return Effect.Make("pop_ribbon_low", 184, 80, 8, 26, (c, i, _) =>
            Swish(c, q => new(12 + q * 158, 48 - Math.Sin(q * Math.PI * 1.5) * 15), i, 12, 2.7, Hers, 21, PinkGem)).With(reducedStart: 1);

        // Her high one: up from the hip over his head. 160 px.
        yield return Effect.Make("pop_ribbon_high", 184, 152, 8, 26, (c, i, _) =>
            Swish(c, q => new(18 + q * 144, 126 - Math.Pow(q, 1.5) * 100 + Math.Sin(q * Math.PI * 1.7) * 13), i, 13, 3.1, Hers, 25, PinkGem)).With(reducedStart: 1);

        // The pirouette: two hoops of light tilted against each other. 64 px to each side.
        yield return Effect.Make("pop_ring", 144, 88, 8, 24, (c, i, t) => Hoops(c, new(72, 44), 63, 20, i, 8, 8, Hers, 31)).With(reducedStart: 1);

        // The fan snaps open: five blades of glass, each its own color. 48 px to the front.
        yield return Effect.Make("pop_ray_flash", 112, 112, 7, 22, (c, i, t) =>
        {
            Pt m = new(56, 56); double r = new[] { 40, 50, 48, 46, 45, 44, 43 }[i], half = new[] { 24, 32, 34, 35, 36, 37, 38 }[i]; Rgba[] col = [Hot, Purple, Blue, Aqua, Gild]; var a = new PixelCanvas(112, 112);
            for (int k = 0; k < 5; k++) { double g = (k - 2) * half * .8; Pt u = new Pt(r, 0).Rotate(g - half * .36), v = new Pt(r * 1.06, 0).Rotate(g), w = new Pt(r, 0).Rotate(g + half * .36); a.Poly([m, m + u, m + v], i == 0 ? White : Rgba.Lerp(col[k], White, .6)); a.Poly([m, m + v, m + w], i == 0 ? White : col[k]); a.Line(m, m + v, White); }
            Crack(a, Math.Max(0, i - 2) * .24, 8); a.Outline(Black); c.Blit(a, 0, 0); if (i < 4) Sparkle(c, m, 22 - i * 5, 7 - i, 0, Blush, White);
            Confetti(c, m + new Pt(24, 0), t, 8, 10, 30, 41, 4, Scraps);
        }).With(reducedStart: 1);

        // She spins across the stage: a flat star of light under her, two hoops round her. 64 px to each side. Loops: one point of the star further.
        yield return Effect.Make("pop_spin", 144, 96, 8, 22, (c, i, _) =>
        {
            Pt m = new(72, 48); double g = i * 9; var a = new PixelCanvas(144, 96);
            FlatStar(a, m + new Pt(0, 10), 62, .32, g, Hot.WithAlpha(120)); FlatStar(a, m + new Pt(0, 10), 40, .32, g + 36, Aqua.WithAlpha(120)); c.Blit(a, 0, 0);
            for (int k = 0; k < 2; k++) { double y = k == 0 ? 10 : -14, rx = k == 0 ? 63 : 46, ry = k == 0 ? 19 : 12; for (int s = 0; s < 5; s++) { double from = s * 72 + g * (k == 0 ? 1 : -1) * 1.0; Arc(c, m + new Pt(0, y), rx, ry, from, 52, k == 0 ? 5 : 3.6, k == 0 ? [White, Pink, Hot] : [White, Aqua, Blue], k == 0 ? 1 : -1); } }
            for (int k = 0; k < 5; k++) { double w = (k * 72 + g) * Math.PI / 180; Gems(c, m + new Pt(Math.Cos(w) * 62, 10 + Math.Sin(w) * 19), 4.5, g * 2, k % 2 == 0 ? PinkGem : PinkGem); }
        }).With(loop: true);

        // A copy is only light: it falls apart into triangles that go out one by one. 48 px to each side.
        yield return Effect.Make("pop_holo_break", 120, 136, 10, 22, (c, i, t) =>
        {
            Pt m = new(60, 68); if (i < 2) { var h = new PixelCanvas(120, 136); Hollow(h, m, 46 + i * 6, .46, -90, 4 - i, i == 0 ? White : Aqua); h.Outline(Black); c.Blit(h, 0, 0); }
            for (int k = 0; k < 22; k++)
            {
                double end = .5 + Hash(k, 51) * .5; if (t > end) continue; double go = Out(t); Pt at = m + new Pt((Hash(k, 52) - .5) * 40, (Hash(k, 53) - .5) * 84), d = at - m; at += d * (go * .55) + new Pt(0, t * t * 22 - go * 6);
                double r = (7 + Hash(k, 54) * 8) * (1 - t * .45), g = Hash(k, 55) * 360 + t * (k % 2 == 0 ? 220 : -220); Rgba col = k % 3 == 0 ? Hot : k % 3 == 1 ? Aqua : Blush; var a = new PixelCanvas(120, 136);
                a.Poly([at + new Pt(r, 0).Rotate(g), at + new Pt(r * .8, 0).Rotate(g + 130), at + new Pt(r * .55, 0).Rotate(g + 236)], i == 0 ? White : col); for (int y = 0; y < 136; y++) if (y % 3 == 0) for (int x = 0; x < 120; x++) if (i > 0 && a.Get(x, y).A > 0) a.Px[y * 120 + x] = Rgba.Lerp(a.Px[y * 120 + x], Deep, .45);
                a.Outline(i < 3 ? White : Black); c.Blit(a, 0, 0);
            }
        }).With(reducedStart: 1);

        // And how it steps out of her: one outline that comes apart into a pink and an aqua one. 48 px to each side.
        yield return Effect.Make("pop_copy_out", 128, 120, 9, 22, (c, i, t) =>
        {
            Pt m = new(64, 60); double off = Out(t) * 18, r = 30 + Out(t) * 14; foreach (int s in new[] { -1, 1 }) { var a = new PixelCanvas(128, 120); Hollow(a, m + new Pt(s * off, 0), r, .5, -90, Math.Max(1.5, 6 - i * .7), i == 0 ? White : s < 0 ? Aqua : Hot); for (int y = 0; y < 120; y++) if ((y + i) % 4 == 0 && i > 1) for (int x = 0; x < 128; x++) a.Erase(x, y); Crack(a, Math.Max(0, t - .5) * 1.4, 61 + s); c.Blit(a, 0, 0); }
            if (i < 4) Sparkle(c, m, 40 - i * 9, 9 - i * 2, 0, i == 0 ? White : Blush, White); for (int k = 0; k < 9; k++) if (t < .5 + Hash(k, 62) * .5 && i > 0) { double y = 14 + k * 11, w = 10 + Hash(k, 63) * 22; c.Rect((int)(64 + (k % 2 == 0 ? 1 : -1) * (off + 8 + Hash(k, 64) * 16) - w / 2), (int)y, (int)(w * (1 - t)), 1, k % 2 == 0 ? Blush : Ice); }
        }).With(reducedStart: 1);

        // Funky stood in the light when it flashed: the crowd goes wild, gold out of the floor. 64 px to each side. Pivot on the panel.
        yield return Effect.Make("pop_cheer", 152, 152, 14, 18, (c, i, t) =>
        {
            Pt m = new(76, 146); if (i < 6) { var a = new PixelCanvas(152, 152); for (int k = -3; k <= 3; k++) Spike(a, m, -90 + k * 17, 0, (112 - Math.Abs(k) * 12) * new[] { .8, 1, .96, .8, .6, .4 }[i], 13 - Math.Abs(k) - i, i == 0 ? White : k % 2 == 0 ? Gild : Butter); Crack(a, Math.Max(0, i - 2) * .24, 71); c.Blit(a, 0, 0); }
            for (int k = 0; k < 11; k++) { double q = (k - 5) / 5.0, up = (86 + Hash(k, 72) * 44) * Math.Sin(Math.Min(1, t * 1.25 + .16) * Math.PI * .72), end = .72 + Hash(k, 73) * .28; if (t > end) continue; Gems(c, m + new Pt(q * (22 + Out(t) * 40), -up), 9 - t * 5, k * 40 + t * 260 * (k % 2 == 0 ? 1 : -1), k % 4 == 3 ? PinkGem : GoldGem); }
            Fountain(c, m, t, 34, 60, 118, 75, [Gild, Butter, White, Hot, Aqua, Gild]); Floor(c, m.Y + 2);
        }, pivotY: 6).With(reducedStart: 2);

        // He did not: the panel goes dark with a crackle and the star on it breaks. 109 px wide. Pivot on the panel.
        yield return Effect.Make("pop_miss", 120, 64, 9, 20, (c, i, t) =>
        {
            Pt m = new(60, 56); double w = 54 * (1 - Math.Max(0, t - .5) * .6); if (i < 6) { c.Rect((int)(60 - w), 53, (int)(w * 2), 4, i < 2 ? White : i < 4 ? Pink : Purple); for (int x = 0; x < 120; x++) if (Hash(x / 5, 81 + i) < i * .15) for (int y = 50; y < 60; y++) c.Erase(x, y); }
            foreach (int s in new[] { -1, 1 }) { if (i > 7) break; var a = new PixelCanvas(120, 64); Gem(a, m + new Pt(0, -26 + t * t * 14), 20, .45, -90, [Rgba.Hex("B48CD8"), Rgba.Hex("6A3C9C"), Blush]); for (int y = 0; y < 64; y++) for (int x = 0; x < 120; x++) if ((x - 60 - ((y / 5) % 2 * 4 - 2)) * s < 0) a.Erase(x, y); Crack(a, Math.Max(0, i - 4) * .3, 83); a.Outline(Black); c.Blit(a, (int)(s * (1 + t * 13)), (int)(t * 4)); }
            for (int k = 0; k < 10; k++) if (t < .4 + Hash(k, 84) * .6) { Pt p = m + new Pt((k - 4.5) * 11, -Math.Sin(Math.Min(1, t * 1.6) * Math.PI) * (10 + Hash(k, 85) * 16)); c.Rect((int)p.X, (int)p.Y, 2, 1, k % 2 == 0 ? Pink : White); } Floor(c, 59);
        }, pivotY: 6).With(reducedStart: 1);

        // The fan snaps shut and the wave starts to both sides: bows of petals in every color she owns. 80 px to each side.
        yield return Effect.Make("pop_cascade", 196, 164, 10, 24, (c, i, t) =>
        {
            Pt m = new(98, 86); Rgba[] bow = [Hot, Pink, Gild, Aqua, Blue, Purple];
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 6; k++)
            {
                double r = (34 + Out(t) * 50) - k * 5.2; if (r < 8 || i > 8) continue; int n = 9; for (int j = 0; j < n; j++) { if (Hash(j + k * 11, 91) < Math.Max(0, t - .4) * 1.5) continue; double g = -64 + j * 16 + k * 5; Pt p = m + new Pt(s * Math.Cos(g * Math.PI / 180) * r, Math.Sin(g * Math.PI / 180) * r * .8); Petal(c, p, s > 0 ? g + 62 : 118 - g, 12 - k * .7 - t * 4, i == 0 ? White : Rgba.Lerp(bow[k], White, .45), i == 0 ? White : bow[k]); }
            }
            if (i < 5) Sparkle(c, m, 46 - i * 9, 12 - i * 2, 0, i == 0 ? White : Hot, White); if (i < 4) Sparkle(c, m, 28 - i * 6, 8 - i * 2, 45, Aqua, White);
        }).With(reducedStart: 2);

        // The end of everything: splinters of light stand up out of the floor, a star over them. 144 px to each side, all of it on the first frame. Pivot on the floor.
        yield return Effect.Make("pop_nova", 312, 224, 15, 22, (c, i, t) => Nova(c, new(156, 208), i, 15, t, 144, 176, 19, [Hot, Purple, Blush, Hot, Blue], PinkGem, 101), pivotY: 16).With(reducedStart: 2);

        // A camera goes off: one hard star and the ghosts of its lens. 64 px to each side.
        yield return Effect.Make("pop_camera_flash", 144, 144, 8, 24, (c, i, t) =>
        {
            Pt m = new(72, 72); if (i < 3) c.Ellipse(m, 30 - i * 8, 30 - i * 8, i == 0 ? White : Ice.WithAlpha(150)); if (i < 6) { Sparkle(c, m, new[] { 66, 62, 50, 36, 22, 11 }[i], new[] { 16, 13, 9, 6, 4, 2.4 }[i], 0, i < 2 ? White : Ice, White); if (i < 4) Sparkle(c, m, 40 - i * 9, 10 - i * 2, 45, Blush, White); }
            if (i > 0) foreach (var (d, r, col) in new[] { (20.0, 7.0, Aqua), (34, 4, Pink), (48, 9, Purple) }) { if (i > 6) continue; Pt p = m + new Pt(d, d * .7); var a = new PixelCanvas(144, 144); a.Poly([.. Enumerable.Range(0, 6).Select(k => p + new Pt(r, 0).Rotate(k * 60 + 15))], col); a.Poly([.. Enumerable.Range(0, 6).Select(k => p + new Pt(r - 2, 0).Rotate(k * 60 + 15))], Black); for (int y = 0; y < 144; y++) for (int x = 0; x < 144; x++) if (a.Get(x, y) == Black) a.Erase(x, y); Crack(a, Math.Max(0, i - 3) * .28, 111); c.Blit(a, 0, 0); }
        }).With(unscaled: true, reducedStart: 3);

        // Hold still: the frame of a camera and a ring close round Funky. They meet on the last frame, exactly 0.6 s. 48 px to each side at first.
        yield return Effect.Make("pop_pose_ring", 112, 112, 12, 20, (c, i, t) =>
        {
            Pt m = new(56, 56); double r = 50 - t * 24, b = 47 - t * 21; var a = new PixelCanvas(112, 112); Ring(a, m.X, m.Y, r + 1, r + 1, 4, Hot); Ring(a, m.X, m.Y, r, r, 2, White);
            foreach (int sx in new[] { -1, 1 }) foreach (int sy in new[] { -1, 1 }) { int x = (int)(m.X + sx * b), y = (int)(m.Y + sy * b), l = 13; a.Rect(sx < 0 ? x : x - l + 3, sy < 0 ? y : y, l, 3, Gild); a.Rect(x, sy < 0 ? y : y - l + 3, 3, l, Gild); }
            a.Outline(Black); if (i == 11) Hollow(a, m, 30, .5, -90, 3, White); c.Blit(a, 0, 0);
        });

        // Got it. A gold star, and it is a good one. 32 px to each side.
        yield return Effect.Make("pop_pose_ok", 84, 84, 9, 20, (c, i, t) =>
        {
            Pt m = new(42, 42); double r = new[] { 20, 30, 27, 26, 26, 25, 22, 14, 6 }[i]; var a = new PixelCanvas(84, 84); Gem(a, m, r, .48, -90, i == 0 ? Flash : GoldGem); a.Outline(i < 2 ? White : Amber); a.Outline(Black); c.Blit(a, 0, 0);
            if (i is > 1 and < 7) Glint(c, m + new Pt(9 + i, -12), 8 - Math.Abs(i - 4) * 2, White); for (int k = 0; k < 6; k++) if (i > 0 && t < .8) Gems(c, m + new Pt(22 + Out(t) * 14, 0).Rotate(k * 60 - 60), 5 - t * 4, t * 200, k % 2 == 0 ? GoldGem : PinkGem);
        }).With(reducedStart: 1);

        // Whoever is caught in slow motion: petals drift round him and take their time. 77 px. Loops.
        yield return Effect.Make("pop_dazzle", 92, 92, 8, 8, (c, i, _) =>
        {
            Pt m = new(46, 46); for (int k = 0; k < 6; k++) { double g = (k * 60 + i * 15) * Math.PI / 180, near = Math.Sin(g); Pt p = m + new Pt(Math.Cos(g) * 36, near * 14 + (k % 2 == 0 ? -12 : 12)); Petal(c, p, (k * 60 + i * 15) * 2 + 40, 12 + near * 2, k % 2 == 0 ? Blush : Ice, k % 2 == 0 ? Hot : Blue); Petal(c, m + new Pt(Math.Cos(g - .34) * 36, Math.Sin(g - .34) * 14 + (k % 2 == 0 ? -12 : 12)), (k * 60 + i * 15) * 2, 6, k % 2 == 0 ? Purple : Blue, Deep); }
            for (int k = 0; k < 8; k++) if ((i + k * 3) % 8 < 4) Glint(c, m + new Pt(18 + Hash(k, 121) * 22, 0).Rotate(k * 45 + 12), (i + k * 3) % 8 is 1 or 2 ? 3 : 1, k % 2 == 0 ? White : Blush);
        }).With(loop: true);

        // The light stays on her, and everything she does hurts more. 77 px wide, 192 high. Loops. Pivot on the floor.
        yield return Effect.Make("pop_spotlight", 88, 204, 8, 9, (c, i, _) => Cone(c, new(44, 194), 190, 11, 37, i, Hot, Blush, [Blush, White, Pink], 131, 1), pivotY: 10).With(loop: true);

        // ---------- Funky's ----------

        // Spotlight Step: leg and sword in one line, and a star at the end of it. 128 px. Pivot left center.
        yield return Effect.Make("spot_kick", 160, 88, 8, 28, (c, i, t) =>
        {
            Pt a = new(8, 48), b = new(122, 40); double from = new[] { 0, 0, .2, .45, .66, .82, .92, 1 }[i]; var o = new PixelCanvas(160, 88); Pt d = b - a, n = new Pt(-d.Y, d.X) * (1 / d.Length);
            if (i < 7) { double w = 11 - i * 1.3; Pt s = a + d * from; o.Poly([s, a + d * (from + (1 - from) * .72) + n * w, b, a + d * (from + (1 - from) * .72) - n * w], i == 0 ? White : i < 3 ? Magenta : Purple); o.Poly([s + n * .5, a + d * (from + (1 - from) * .75) + n * (w * .5), b, a + d * (from + (1 - from) * .75) - n * (w * .5)], i < 4 ? White : Pink); foreach (int k in new[] { -1, 1 }) o.Line(s + n * (k * (w + 4)) + d * .1, b + n * (k * 5) - d * .06, i < 3 ? Gild : Magenta); Crack(o, Math.Max(0, i - 3) * .24, 141); o.Outline(Black); c.Blit(o, 0, 0); }
            if (i < 6) Sparkle(c, b, new[] { 34, 36, 29, 21, 13, 7 }[i], new[] { 11, 11, 8, 6, 4, 2.4 }[i], 0, i == 0 ? White : Gild, White); if (i < 5) { var g = new PixelCanvas(160, 88); Gem(g, b, new[] { 19, 20, 17, 13, 8 }[i], .46, -90 + i * 14, i == 0 ? Flash : MineGem); g.Outline(Black); c.Blit(g, 0, 0); }
            Confetti(c, b, t, 9, 10, 34, 142, 8, MyScraps);
        }, pivotX: 8, pivotY: 44).With(reducedStart: 2);

        // Flash Dance: four ribbons, none like the one before. 102 px each.
        yield return Effect.Make("ribbon_a", 128, 80, 8, 28, (c, i, _) => Swish(c, q => new(12 + q * 92, 48 - Math.Sin(q * Math.PI * 1.4) * 15), i, 9.5, 2.3, Mine, 151, MineGem)).With(reducedStart: 1);
        yield return Effect.Make("ribbon_b", 128, 96, 8, 28, (c, i, _) => Swish(c, q => new(12 + q * 92, 42 + Math.Sin(q * Math.PI * 1.5) * 25), i, 9.5, 2.7, Mine, 153, MineGem)).With(reducedStart: 1);
        yield return Effect.Make("ribbon_c", 128, 112, 8, 28, (c, i, _) => Swish(c, q => new(12 + q * 94, 94 - q * 70 + Math.Sin(q * Math.PI * 2) * 12), i, 9.5, 2.9, Mine, 155, MineGem)).With(reducedStart: 1);
        // The last one is his tail: a loop with a curl at its end.
        yield return Effect.Make("ribbon_tail", 128, 112, 9, 28, (c, i, _) => Swish(c, q => { double g = (150 + q * 470) * Math.PI / 180, r = 47 - q * 27; return new(62 + q * 10 + Math.Cos(g) * r, 57 + Math.Sin(g) * r * .84); }, i, 9, 4.2, Mine, 157, GoldGem)).With(reducedStart: 1);

        // Glitter Burst, first the hoop, 96 px wide,
        yield return Effect.Make("glitter_ring", 116, 72, 7, 26, (c, i, t) => Hoops(c, new(58, 36), 47, 15, i, 7, 6, Mine, 161)).With(reducedStart: 1);

        // then the whole room. 90 px to each side.
        yield return Effect.Make("glitter_go", 200, 200, 13, 22, (c, i, t) =>
        {
            Pt m = new(100, 100); double go = Out(t); if (i < 3) { var a = new PixelCanvas(200, 200); Gem(a, m, new[] { 62, 54, 34 }[i], .4, -90 + i * 12, i == 0 ? Flash : MineGem); a.Outline(i == 0 ? Magenta : White); a.Outline(Black); c.Blit(a, 0, 0); }
            if (i is > 0 and < 8) { var a = new PixelCanvas(200, 200); Hollow(a, m, 58 + go * 36, .62, -90 + i * 5, Math.Max(1.6, 6 - i * .7), i < 3 ? White : i < 5 ? Gild : Magenta); Crack(a, Math.Max(0, i - 3) * .2, 171); a.Outline(Black); c.Blit(a, 0, 0); }
            for (int k = 0; k < 54; k++)
            {
                double end = .45 + Hash(k, 172) * .55; if (t > end) continue; Pt p = m + new Pt((.22 + .78 * Math.Sqrt(Hash(k, 173))) * 88 * (.5 + go * .5), 0).Rotate(k * 137.5) + new Pt(0, t * t * 14); bool on = (i + k) % 3 != 0; Rgba col = MyScraps[k % 6];
                if (k % 6 == 0) Gems(c, p, 7 - t * 4, k * 30 + i * 20, k % 12 == 0 ? GoldGem : MineGem); else if (on) Glint(c, p, k % 3 == 0 ? 4 - (int)(t * 3) : 2 - (int)(t * 1.6), k % 2 == 0 ? White : col); else c.Rect((int)p.X, (int)p.Y, 2, 2, col);
            }
        }).With(reducedStart: 2);

        // Star Spin: he turns so fast that he is a star. 54 px to each side. Loops: two points further.
        yield return Effect.Make("star_spin_loop", 128, 128, 8, 24, (c, i, _) =>
        {
            Pt m = new(64, 64); double g = i * 18; var a = new PixelCanvas(128, 128); Gem(a, m, 53, .5, g, [Gild.WithAlpha(86), Magenta.WithAlpha(110), Gild.WithAlpha(86)]); a.Ellipse(m, 22, 22, Rgba.Clear); for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++) if ((new Pt(x + .5, y + .5) - m).Length < 24) a.Erase(x, y); c.Blit(a, 0, 0);
            Hollow(c, m, 55, .5, g, 2.6, White); for (int k = 0; k < 5; k++) { Arc(c, m, 55, 55, k * 72 + g - 58, 56, 5, [White, Gild, Magenta], 1, false); Gems(c, m + new Pt(54, 0).Rotate(k * 72 + g), 5, g * 3, GoldGem); }
        }).With(loop: true);

        // Each time it touches somebody. 41 px to each side.
        yield return Effect.Make("star_spin_hit", 96, 96, 6, 26, (c, i, t) =>
        {
            Pt m = new(48, 48); if (i < 4) { var a = new PixelCanvas(96, 96); Gem(a, m, new[] { 34, 28, 20, 11 }[i], .36, i * 22, i == 0 ? Flash : MineGem); a.Outline(Black); c.Blit(a, 0, 0); }
            for (int k = 0; k < 5; k++) if (i > 0) Gems(c, m + new Pt(18 + Out(t) * 22, 0).Rotate(k * 72 + i * 10), 6 - t * 5, i * 30, k % 2 == 0 ? GoldGem : MineGem); Confetti(c, m, t, 7, 12, 40, 181, 4, MyScraps);
        }).With(reducedStart: 1);

        // Supernova Finale: one knee on the floor, and the floor answers. 102 px to each side. Pivot on the floor.
        yield return Effect.Make("nova_land", 224, 176, 13, 22, (c, i, t) => Nova(c, new(112, 162), i, 13, t, 102, 134, 15, [Magenta, Gild, Butter, Magenta, Purple], MineGem, 191), pivotY: 14).With(reducedStart: 2);

        // Then five stars roll out over the floor like the skirt of a spotlight. 112 px to each side. Pivot on the floor.
        yield return Effect.Make("nova_stars", 256, 120, 12, 22, (c, i, t) =>
        {
            Pt m = new(128, 104); double go = Out(t); if (i < 9) { var a = new PixelCanvas(256, 120); double rx = 34 + go * 78, ry = 6 + go * 9; Ring(a, m.X, m.Y - 2, rx, ry, Math.Max(1.6, 6 - i * .6), i < 3 ? White : i < 6 ? Gild : Magenta); Crack(a, Math.Max(0, i - 4) * .2, 201); a.Outline(Black); c.Blit(a, 0, 0); }
            for (int k = 0; k < 5; k++) { double q = (k - 2) / 2.0, hop = Math.Sin(Math.Min(1, t * 1.08) * Math.PI) * (62 - Math.Abs(q) * 26), r = 19 * (i == 0 ? .8 : 1 - Math.Max(0, t - .6) * 1.5); if (r < 3) continue; Gems(c, m + new Pt(q * (26 + go * 72), -10 - hop), r, -90 + q * go * 200, i == 0 ? Flash : k % 2 == 0 ? GoldGem : MineGem); }
            Fountain(c, m, t, 20, 100, 54, 203, MyScraps); Floor(c, m.Y + 13);
        }, pivotY: 16).With(reducedStart: 1);

        // The Move Tech. Lights out: the iris closes on where he was. 38 px to each side.
        yield return Effect.Make("spot_out", 92, 92, 8, 24, (c, i, t) =>
        {
            Pt m = new(46, 46); double r = 38 * (1 - Out(t) * .92); if (i < 6) { c.Ellipse(m, r, r, Butter.WithAlpha((byte)(i == 0 ? 170 : 120))); Ring(c, m.X, m.Y, r + 1, r + 1, 3, i < 2 ? White : Gild); Ring(c, m.X, m.Y, r + 3, r + 3, 1.6, Magenta); } if (i is > 3 and < 7) Sparkle(c, m, 24 - (i - 4) * 7, 5, 0, Magenta, White);
            for (int k = 0; k < 6; k++) if (i > 0 && t < .8) Gems(c, m + new Pt(34 - t * 26, 0).Rotate(k * 60 + i * 14), 4, i * 20, k % 2 == 0 ? GoldGem : MineGem);
        }).With(reducedStart: 1);

        // Lights on: and there he stands, behind you. 38 px to each side.
        yield return Effect.Make("spot_in", 92, 92, 9, 24, (c, i, t) =>
        {
            Pt m = new(46, 46); double r = 12 + Out(t) * 28; if (i < 4) c.Ellipse(m, r, r, i == 0 ? White : Butter.WithAlpha((byte)(150 - i * 34))); if (i < 8) { var a = new PixelCanvas(92, 92); Ring(a, m.X, m.Y, r + 1, r + 1, Math.Max(1.6, 5 - i * .6), i < 2 ? White : i < 5 ? Gild : Magenta); Crack(a, Math.Max(0, i - 4) * .26, 211); c.Blit(a, 0, 0); }
            if (i < 5) { var g = new PixelCanvas(92, 92); Hollow(g, m, 34 - i * 2, .5, -90 + i * 8, 4 - i * .5, i < 2 ? White : Magenta); c.Blit(g, 0, 0); } for (int k = 0; k < 5; k++) if (i > 1) Gems(c, m + new Pt(20 + Out(t) * 20, 0).Rotate(-90 + k * 72), 6 - t * 5, i * 26, GoldGem);
        }).With(reducedStart: 1);

        // He stands in his own spotlight. Soft: it stays for four seconds. 77 px wide, 160 high. Loops. Pivot on the floor.
        yield return Effect.Make("spotlight_aura", 88, 172, 8, 9, (c, i, _) => Cone(c, new(44, 162), 158, 10, 36, i, Gild, Butter, [Butter, White, Magenta], 221, .7), pivotY: 10).With(loop: true);

        // ---------- The Glow Sticks ----------

        // One stick, end over end, with the light it leaves behind. Three of them fly at once.
        yield return Effect.Make("hand_glow_sticks", 38, 38, 6, 24, (c, i, _) =>
        {
            Pt m = new(19, 19); double g = i * 30; foreach (var (back, len, col) in new[] { (26.0, 12.0, Rose.WithAlpha(150)), (13.0, 13.0, Hot.WithAlpha(190)) }) { Pt q = new Pt(len, 0).Rotate(g - back); c.Limb(m - q, m + q, 1.4, 1.4, col); }
            var a = new PixelCanvas(38, 38); Pt u = new Pt(13, 0).Rotate(g), n = new Pt(0, 1.2).Rotate(g); a.Limb(m - u, m + u, 3, 3, (t, _) => t < .5 ? Hot : Aqua); a.Limb(m - u * .86 - n, m + u * .86 - n, 1.3, 1.3, (t, _) => t < .5 ? Blush : Ice); a.Limb(m - u * .6 - n, m + u * .6 - n, .6, .6, White); foreach (int s in new[] { -1, 1 }) a.Ellipse(m + u * s, 1.6, 1.6, White); a.Outline(Black); a.Outline(i % 2 == 0 ? Blush : Ice); c.Blit(a, 0, 0);
        }).With(loop: true);

        // Three at once leave his hand: a small fan of light. 34 px to the front. Pivot in his hand.
        yield return Effect.Make("glow_fan", 52, 60, 5, 26, (c, i, t) =>
        {
            Pt m = new(10, 30); for (int k = -1; k <= 1; k++) { double from = 2 + i * 6, len = 26 - i * 5; Spike(c, m, k * 20, from, len, 6 - i, k < 0 ? Aqua : k > 0 ? Hot : Gild); Spike(c, m, k * 20, from + 2, len * .7, 3 - i * .5, White); } if (i < 2) Glint(c, m, 5 - i * 2, White);
        }, pivotX: 10, pivotY: 30).With(reducedStart: 1);

        // One of them breaks on somebody: a splash in three colors. 21 px to each side.
        yield return Effect.Make("glow_pop", 56, 56, 6, 26, (c, i, t) =>
        {
            Pt m = new(28, 28); if (i < 3) { var a = new PixelCanvas(56, 56); Gem(a, m, 15 - i * 4, .45, -90 + i * 20, i == 0 ? Flash : AquaGem); a.Outline(i == 0 ? Hot : Black); c.Blit(a, 0, 0); }
            for (int k = 0; k < 10; k++) if (i > 0 && t < .55 + Hash(k, 231) * .45) { Pt p = m + new Pt(8 + Out(t) * 13, 0).Rotate(k * 36 + 8) + new Pt(0, t * t * 6); double r = 2.4 - t * 1.6; c.Ellipse(p, r, r, k % 3 == 0 ? Aqua : k % 3 == 1 ? Hot : Gild); }
        }).With(reducedStart: 1);
    }

    // ---- bigger pictures ----

    /// <summary>The flamingo of the crest: one leg down, the other folded, a neck like an S. About 46 px high.</summary>
    static void Bird(PixelCanvas c, Pt m, double k)
    {
        Pt P(double x, double y) => m + new Pt(x * k, y * k); void Curve(Rgba col, double r0, double r1, params double[] v) { var p = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) p.Add(P(v[i], v[i + 1])); var s = Spline(p, 12); for (int i = 0; i + 1 < s.Count; i++) { double q = i / (double)s.Count; c.Limb(s[i], s[i + 1], (r0 + (r1 - r0) * q) * k, (r0 + (r1 - r0) * q) * k, col); } }
        Curve(Pink, .9, .9, 1, 8, 1, 16, 0, 24); c.Line(P(0, 24), P(5, 24), Pink); Curve(Pink, .9, .9, 4, 8, 8, 14, 1, 16); // legs
        c.Poly(PixelCanvas.Smooth([P(-15, 4), P(-9, -3), P(0, -5), P(8, -2), P(9, 4), P(3, 9), P(-6, 8)]), Hot); c.Poly(PixelCanvas.Smooth([P(-17, 7), P(-8, 0), P(2, -1), P(4, 4), P(-5, 7)]), Pink); c.Line(P(-12, 5), P(0, 2), Blush); // body and wing
        Curve(Hot, 2.8, 2.2, 7, 1, 12, -5, 6, -11, 1, -16, 4, -22, 9, -22); c.Ellipse(P(8, -21), 3.4 * k, 3 * k, Pink); // neck and head
        c.Poly([P(10, -23), P(15, -20), P(15, -15), P(12.4, -17), P(9.6, -19)], Blush); c.Poly([P(14, -19.6), P(15.4, -18), P(15, -14), P(13, -16.4)], Black); c.Rect((int)P(8, -22).X, (int)P(8, -22).Y, 1, 1, Black);
        foreach (var (x, y) in new[] { (1.0, -27.0), (4, -29), (8, -29) }) c.Limb(P(6, -23), P(x, y), .9 * k, .4, Hot); // crest
    }

    /// <summary>Splinters of light standing up out of the floor like the last picture of the sheet, a light along the floor, a cut star over it all.</summary>
    static void Nova(PixelCanvas c, Pt m, int i, int n, double t, double half, double tall, int count, Rgba[] cols, Rgba[] gem, int seed)
    {
        double rise = new[] { .92, 1, 1, .97, .9, .8, .68, .54, .4, .28, .17, .08, 0 }[Math.Min(12, i * 13 / n)], late = Math.Max(0, i * 13.0 / n - 4) * .11;
        if (i < n - 2) { var f = new PixelCanvas(c.Width, c.Height); double wide = half * (i == 0 ? .9 : .94 + Out(t) * .06), z = Math.Max(1, 6 - i * 6.0 / n); f.Ellipse(m + new Pt(0, 1), wide, z + 1.6, i < 2 ? cols[0] : cols[1]); f.Ellipse(m + new Pt(0, 1), wide * .84, z, i < 4 ? White : Blush); Crack(f, late, seed + 1); f.Outline(Black); c.Blit(f, 0, 0); }
        foreach (int k in Enumerable.Range(0, count).OrderByDescending(k => Hash(k, seed)))
        {
            double q = k * 2.0 / (count - 1) - 1, g = -90 + q * 74, l = tall * rise * (1 - q * q * .22) * (.52 + Hash(k, seed) * .48), w = (11 + Hash(k, seed + 2) * 9) * half / 140; if (l < 10) continue;
            Pt u = new Pt(1, 0).Rotate(g), v = new Pt(-u.Y, u.X), root = m + new Pt(q * half * .34, 2), tip = root + u * l, mid = root + u * (l * .34); if (Math.Abs(tip.X - m.X) > half) tip = root + u * ((half - Math.Abs(root.X - m.X)) / Math.Max(.01, Math.Abs(u.X)));
            Rgba col = cols[k % cols.Length]; var a = new PixelCanvas(c.Width, c.Height); a.Poly([root, mid - v * (w / 2), tip], i == 0 ? White : Rgba.Lerp(col, White, i < 4 ? .62 : .35)); a.Poly([root, mid + v * (w / 2), tip], i == 0 ? White : col); Crack(a, late, seed + k); a.Outline(i == 0 ? cols[0] : Black); c.Blit(a, 0, 0);
        }
        if (i < 5) c.Ellipse(m, half * .3 * (1 - i * .16), half * .24 * (1 - i * .16), White); if (i < 4) c.Ellipse(m, half * .4 * (1 - i * .16), half * .32 * (1 - i * .16), White.WithAlpha(90));
        double up = tall * .52 + Out(t) * tall * .14, r = half * .3 * (i == 0 ? .8 : i < 3 ? 1.1 : 1 - Math.Max(0, t - .55) * 1.6); if (r > 4) Gems(c, m - new Pt(0, up), r, -90 + t * 40, i == 0 ? Flash : gem); if (i < 6) Sparkle(c, m - new Pt(0, up), r * 1.9, r * .24, 0, Blush, White);
        Fountain(c, m, t, count * 2, half * .92, tall, seed + 5, gem == PinkGem ? Scraps : MyScraps); Floor(c, m.Y + 4);
    }

    /// <summary>Two hoops tilted against each other. They open fast, then thin out and break.</summary>
    static void Hoops(PixelCanvas c, Pt m, double rx, double ry, int i, int n, double w, Rgba[][] cols, int seed)
    {
        double t = i / (n - 1.0), open = i == 0 ? .74 : i == 1 ? .96 : 1; int age = Math.Min(3, i * 5 / n);
        foreach (int s in new[] { 1, -1 }) for (int half = 0; half < 2; half++)
        {
            var a = new PixelCanvas(c.Width, c.Height); Rgba[] k = s > 0 ? [cols[age][0], cols[age][1], cols[age][2]] : [cols[age][3], cols[age][4], cols[age][5]]; const int steps = 900;
            for (int j = 0; j <= steps; j++) { double g = j * 2 * Math.PI / steps; if (Math.Sin(g) > 0 != (half == 1)) continue; double near = Math.Sin(g) * .5 + .5, z = Math.Max(1, w * (.26 + near * .74) * (1 - t * .6)); Pt p = m + new Pt(Math.Cos(g) * rx * open * .97, Math.Sin(g) * ry * open).Rotate(s * 11); for (double q = -z / 2; q <= z / 2; q += .5) a.Set((int)Math.Floor(p.X), (int)Math.Floor(p.Y + q), Math.Abs(q) < z * .2 ? k[0] : q < 0 ? k[1] : k[2]); }
            Crack(a, Math.Max(0, t - .4) * 1.2, seed + s); if (age < 2) a.Outline(s > 0 ? k[2] : k[2]); a.Outline(Black); c.Blit(a, 0, 0);
        }
        for (int k = 0; k < 8; k++) { if (i == 0 || t > .5 + Hash(k, seed + 3) * .5) continue; double g = (k * 45 + t * 90) * Math.PI / 180; Pt p = m + new Pt(Math.Cos(g) * rx * (.9 + t * .1), Math.Sin(g) * ry * 1.2 - 2 - t * 8); if (k % 2 == 0) Gems(c, p, 6 - t * 4, i * 25, cols == Mine ? GoldGem : k % 4 == 0 ? PinkGem : AquaGem); else Glint(c, p, 3 - (int)(t * 2), White); }
    }

    /// <summary>Light from a lamp far above. It never covers whoever stands in it: a thin veil in two steps, dust that sinks through it, a pool on the floor.</summary>
    static void Cone(PixelCanvas c, Pt m, double tall, double top, double wide, int i, Rgba rim, Rgba body, Rgba[] dust, int seed, double strength)
    {
        for (int y = 0; y < m.Y; y++) { double v = (m.Y - y) / tall; if (v > 1) continue; double half = wide + (top - wide) * v; for (int x = 0; x < c.Width; x++) { double u = Math.Abs(x + .5 - m.X) / half; if (u > 1) continue; double a = (.42 - v * .1) * strength; int step = u > .93 ? 58 : u > .62 ? 34 : 50; if (v > .84 && PixelCanvas.Bayer(x, y) < (v - .84) * 6.2) continue; c.Px[y * c.Width + x] = (u > .93 ? rim : body).WithAlpha((byte)(step * a * 2.6)); } }
        c.Ellipse(m, wide, 7, body.WithAlpha((byte)(90 * strength))); Ring(c, m.X, m.Y, wide + 1, 7.8, 1.7, rim.WithAlpha((byte)(230 * Math.Sqrt(strength)))); Ring(c, m.X, m.Y, wide - 5, 5.4, 1, White.WithAlpha((byte)(200 * strength)), .5, 10, i / 8.0);
        for (int k = 0; k < 13; k++) { double v = Mod(Hash(k, seed) + i / 8.0, 1), q = 1 - v, half = (wide + (top - wide) * q) * .84; Pt p = new(m.X + (Hash(k, seed + 1) * 2 - 1) * half, m.Y - q * tall * .94); if ((i + k) % 4 == 0) Glint(c, p, 2, dust[1]); else c.Rect((int)p.X, (int)p.Y, 1, 1 + k % 2, dust[k % 3]); }
    }

    // ---- The vocabulary ----

    static List<Pt> Star(Pt m, double r, double inner, double deg) { var p = new List<Pt>(); for (int k = 0; k < 10; k++) p.Add(m + new Pt(k % 2 == 0 ? r : r * inner, 0).Rotate(deg + k * 36)); return p; }

    /// <summary>A five-pointed star with ten facets, light and dark in turn. cols: light, dark, middle.</summary>
    static void Gem(PixelCanvas c, Pt m, double r, double inner, double deg, Rgba[] cols)
    {
        var p = Star(m, r, inner, deg); for (int k = 0; k < 10; k++) c.Poly([m, p[k], p[(k + 1) % 10]], cols[k % 2]); if (cols[2].A == 255) { if (r > 9) c.Poly(Star(m, r * .42, inner, deg), cols[2]); else c.Rect((int)m.X, (int)m.Y, 1, 1, cols[2]); }
    }
    /// <summary>A small loose one with its own dark line.</summary>
    static void Gems(PixelCanvas c, Pt p, double r, double deg, Rgba[] cols) { if (r < 1) return; if (r < 2.6) { c.Rect((int)p.X, (int)p.Y, 2, 2, cols[1]); return; } int z = (int)r + 3, ox = (int)p.X - z, oy = (int)p.Y - z; var b = new PixelCanvas(z * 2, z * 2); Gem(b, new(p.X - ox, p.Y - oy), r, .48, deg, cols); b.Outline(Black); c.Blit(b, ox, oy); }

    /// <summary>Only the outline of a star, like a tube of light.</summary>
    static void Hollow(PixelCanvas c, Pt m, double r, double inner, double deg, double thick, Rgba col) { var p = Star(m, r - thick / 2, inner, deg); for (int k = 0; k < 10; k++) c.Limb(p[k], p[(k + 1) % 10], thick / 2, thick / 2, col); }

    static void FlatStar(PixelCanvas c, Pt m, double r, double squash, double deg, Rgba col) => c.Poly([.. Star(new(0, 0), r, .44, deg).Select(p => m + new Pt(p.X, p.Y * squash))], col);

    /// <summary>A stretch of a hoop that runs to a point at its tail. cols: core, body, shade. way: which end is the head.</summary>
    static void Arc(PixelCanvas c, Pt m, double rx, double ry, double from, double span, double w, Rgba[] cols, int way, bool depth = true)
    {
        for (int j = 0; j <= 260; j++) { double q = j / 260.0, g = (from + span * q) * Math.PI / 180, near = depth ? .4 + (Math.Sin(g) * .5 + .5) * .6 : 1, z = Math.Max(.9, w * near * Math.Pow(way > 0 ? q : 1 - q, .8)); Pt o = new(Math.Cos(g), Math.Sin(g)); for (double d = -z / 2; d <= z / 2; d += .5) c.Set((int)Math.Floor(m.X + o.X * rx - (depth ? 0 : o.X * (d + z / 2))), (int)Math.Floor(m.Y + o.Y * ry + (depth ? d : -o.Y * (d + z / 2))), Math.Abs(d) < z * .22 ? cols[0] : d < 0 ? cols[1] : cols[2]); }
    }

    /// <summary>A kick: the ribbon flies out in one beat, is pulled after its star, and breaks.</summary>
    static void Swish(PixelCanvas c, Func<double, Pt> at, int i, double w, double turns, Rgba[][] cols, int seed, Rgba[] gem)
    {
        double[] from = [0, 0, .08, .26, .46, .64, .8, .9, .96]; double to = i == 0 ? .84 : 1; Ribbon(c, at, from[i], to, v => w * (1 - i * .07) * Math.Min(1, .1 + v * 5) * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .08 + v * .86)), .6), turns, i * .18, cols[Math.Min(3, i / 2)], Math.Max(0, i - 3) * .15, seed, i < 3);
        for (int k = 0; k < 9; k++) { double t = i / 7.0; if (i == 0 || t > .5 + Hash(k, seed) * .5) continue; Pt p = at((k + .5) / 9) + new Pt(-t * 8, (Hash(k, seed + 1) - .5) * 34 * (.4 + t) + t * t * 8); if (k % 3 == 0) Gems(c, p, 5 - t * 3, k * 50 + i * 30, k % 2 == 0 ? gem : cols == Mine ? GoldGem : AquaGem); else Glint(c, p, 3 - (int)(t * 2.4), k % 2 == 0 ? White : cols[1][1]); }
        if (i < 6) Gems(c, at(to), new[] { 11, 13, 11, 9, 7, 5 }[i], i * 30 - 90, i == 0 ? Flash : gem); if (i < 4) Sparkle(c, at(to), 22 - i * 5, 5 - i, 0, cols[0][1], White);
    }

    /// <summary>A satin ribbon that turns over along its way: wide where it faces us, a line where it stands on edge, then its other side. cols: core, body, shade, and the same for the back.</summary>
    static void Ribbon(PixelCanvas c, Func<double, Pt> at, double from, double to, Func<double, double> w, double turns, double phase, Rgba[] cols, double crack, int seed, bool glow)
    {
        if (to - from < .03) return; const int n = 760; var a = new PixelCanvas(c.Width, c.Height);
        for (int k = 0; k <= n; k++)
        {
            double v = k / (double)n, q = from + (to - from) * v; Pt p = at(q), d = at(Math.Min(1, q + .003)) - at(Math.Max(0, q - .003)); double l = Math.Max(1e-9, d.Length); Pt nrm = new(d.Y / l, -d.X / l); double turn = Math.Cos((q * turns + phase) * Math.PI * 2 * .5), z = Math.Max(1.3, w(v) * (.2 + .8 * Math.Abs(turn))); int side = turn >= 0 ? 0 : 3;
            for (double s = -z; s <= z; s += .45) { double f = s / z * (turn >= 0 ? 1 : -1); Pt o = p + nrm * s; a.Set((int)Math.Floor(o.X), (int)Math.Floor(o.Y), Math.Abs(f - .28) < .24 ? cols[side] : f > -.35 ? cols[side + 1] : cols[side + 2]); }
        }
        Crack(a, crack, seed); if (glow) a.Outline(cols[2]); a.Outline(Black); c.Blit(a, 0, 0);
    }

    static void Petal(PixelCanvas c, Pt p, double deg, double len, Rgba light, Rgba dark)
    {
        if (len < 3) return; int z = (int)len + 3, ox = (int)p.X - z, oy = (int)p.Y - z; var b = new PixelCanvas(z * 2, z * 2); Pt o = new(p.X - ox, p.Y - oy); Pt P(double x, double y) => o + new Pt(x * len, y * len).Rotate(deg);
        b.Poly(PixelCanvas.Smooth([P(-.6, 0), P(-.1, -.36), P(.42, -.3), P(.34, 0), P(.42, .3), P(-.1, .36)], 4), dark); b.Poly(PixelCanvas.Smooth([P(-.5, -.03), P(-.08, -.3), P(.34, -.24), P(.26, -.03)], 4), light); b.Outline(Black); c.Blit(b, ox, oy);
    }

    /// <summary>Four long thin rays, the sideways ones longer.</summary>
    static void Sparkle(PixelCanvas c, Pt m, double r, double w, double deg, Rgba glow, Rgba core)
    {
        if (r < 2) return; for (int pass = 0; pass < 2; pass++) for (int k = 0; k < 4; k++) { double l = r * (k % 2 == 0 ? 1 : .76) * (pass == 0 ? 1 : .78), z = Math.Max(1.2, w * (pass == 0 ? 1 : .45)); Pt u = new Pt(1, 0).Rotate(deg + k * 90), n = new(-u.Y, u.X); c.Poly([m + n * (z / 2), m + u * l, m - n * (z / 2), m - u * (z / 2)], pass == 0 ? glow : core); if (z < 3) c.Line(m, m + u * (l * .8), pass == 0 ? glow : core); }
    }
    static void Glint(PixelCanvas c, Pt p, int r, Rgba col) { int x = (int)p.X, y = (int)p.Y; for (int k = -r; k <= r; k++) { c.Set(x + k, y, col); c.Set(x, y + k, col); } }

    /// <summary>Scraps thrown out of a point. They flutter: every other frame we see them edge on.</summary>
    static void Confetti(PixelCanvas c, Pt m, double t, int n, double near, double far, int seed, double fall, Rgba[] cols)
    {
        if (t == 0) return; for (int k = 0; k < n; k++) { if (t > .5 + Hash(k, seed) * .5) continue; Pt p = m + new Pt(near + Out(t) * (far - near) * (.5 + Hash(k, seed + 1) * .5), 0).Rotate(k * 360.0 / n + Hash(k, seed + 2) * 30) + new Pt(0, t * t * fall); bool flat = ((int)(t * 12) + k) % 2 == 0; c.Rect((int)p.X, (int)p.Y, flat ? 3 : 1, flat ? 1 : 3, cols[k % cols.Length]); }
    }
    static void Fountain(PixelCanvas c, Pt m, double t, int n, double wide, double tall, int seed, Rgba[] cols)
    {
        if (t == 0) return; for (int k = 0; k < n; k++) { if (t > .55 + Hash(k, seed) * .45) continue; double q = Hash(k, seed + 1) * 2 - 1, h = tall * (.4 + Hash(k, seed + 2) * .6), u = Math.Min(1, t * 1.1 + .1); Pt p = m + new Pt(q * wide * Out(u), -h * Math.Sin(u * Math.PI * .8) - 2 + Math.Sin(t * 9 + k) * 1.5); bool flat = ((int)(t * 14) + k) % 2 == 0; c.Rect((int)p.X, (int)p.Y, flat ? 3 : 2, flat ? 1 : 2, cols[k % cols.Length]); }
    }

    static List<Pt> Spline(List<Pt> p, int steps) { var o = new List<Pt>(); int n = p.Count; for (int i = 0; i + 1 < n; i++) { Pt a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(n - 1, i + 2)]; for (int s = 0; s < steps; s++) { double t = (double)s / steps, t2 = t * t, t3 = t2 * t; o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * t2 + (b * 3 - a - c * 3 + d) * t3) * .5); } } o.Add(p[n - 1]); return o; }

    /// <summary>How everything here ends: it breaks along a grid of triangles, one after another. amount 0..1.</summary>
    static void Crack(PixelCanvas c, double amount, int seed)
    {
        if (amount <= 0) return; const double s = 9; for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { double v = y / (s * .866), u = x / s - v * .5; int i = (int)Math.Floor(u), j = (int)Math.Floor(v); bool up = u - i + v - j > 1; if (Hash(i * 2 + (up ? 1 : 0), j * 31 + seed) < amount) c.Erase(x, y); }
    }
    static void Floor(PixelCanvas c, double y0) { for (int y = Math.Max(0, (int)y0); y < c.Height; y++) for (int x = 0; x < c.Width; x++) c.Erase(x, y); }
}

public static partial class Mock
{
    /// <summary>The pop set: every frame of each effect (sheet_*.png), how far each one reaches, and the set over her places with fighters for size (pop*.png).</summary>
    public static void Pop(string root, string outDir, List<Effect> all, string only)
    {
        var fx = all.ToDictionary(e => e.Name); Directory.CreateDirectory(outDir); const int floor = 190;
        foreach (Effect e in all)
        {
            if (only is not ("" or "scenes") && !e.Name.Contains(only)) continue; int w = e.Frames[0].Width + 4, h = e.Frames[0].Height + 4, per = Math.Clamp(960 / w, 1, e.Frames.Count), rows = (e.Frames.Count + per - 1) / per; var o = new PixelCanvas(per * w, rows * h); o.Fill(CorePalette.Ink);
            for (int i = 0; i < e.Frames.Count; i++) { int x = i % per * w, y = i / per * h; o.Rect(x, y, w - 4, h - 4, Rgba.Hex("221B4A")); o.Blit(e.Frames[i], x, y); } o.Upscale(2).SavePng(Path.Combine(outDir, $"sheet_{e.Name}.png"));
            int x0 = 999, x1 = -1, y0 = 999, y1 = -1; foreach (PixelCanvas p in e.Frames) for (int y = 0; y < p.Height; y++) for (int x = 0; x < p.Width; x++) if (p.Get(x, y).A > 0) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
            PixelCanvas f = e.Frames[0]; bool cut = x0 == 0 || y0 == 0 || x1 == f.Width - 1 || y1 == f.Height - 1; Console.WriteLine($"{e.Name}: {f.Width}x{f.Height} x{e.Frames.Count} @{e.Fps}{(e.Loop ? " loop" : "")}, pivot {e.PivotX},{e.PivotY}, x {x0 - e.PivotX}..{x1 - e.PivotX + 1}, y {f.Height - e.PivotY - y1 - 1}..{f.Height - e.PivotY - y0}{(cut ? "  TOUCHES THE EDGE" : "")}");
        }
        if (only is not ("" or "scenes")) return;

        // Her own places when they are drawn, and two others.
        var backs = new List<PixelCanvas>();
        foreach (string place in new[] { "pop_studio", "pop_encore", "hawk_roof", "crow_dock" })
        {
            string dir = Path.Combine(root, "Assets", "Art", "Environments", place); if (!Directory.Exists(dir)) continue; var c = new PixelCanvas(640, 220); c.Fill(Rgba.Hex("2B2240"));
            foreach (string l in new[] { "sky", "far", "mid", "near", "ground" }) { string file = Path.Combine(dir, l + ".png"); if (!File.Exists(file)) continue; PixelCanvas p = Load(file); if (l == "ground") { for (int y = 0; y < 30; y++) for (int x = 0; x < 640; x++) c.Set(x, floor + y, p.Get(x % p.Width, Math.Min(p.Height - 1, y))); } else for (int y = 0; y < floor; y++) for (int x = 0; x < 640; x++) c.Set(x, y, p.Get((x + p.Width / 4) % p.Width, p.Height - floor + y - (l == "sky" ? p.Height / 3 : 0))); }
            backs.Add(c); if (backs.Count == 2) break;
        }
        void Put(PixelCanvas c, string name, int frame, double x, double y, bool flip = false) { Effect e = fx[name]; PixelCanvas f = e.Frames[Math.Min(frame, e.Frames.Count - 1)]; c.Blit(f, (int)x - (flip ? f.Width - e.PivotX : e.PivotX), (int)y - (f.Height - e.PivotY), flip); }
        void Actor(PixelCanvas c, string id, string clip, int frame, int x, int up, bool flip, string standIn)
        {
            string file = Path.Combine(root, "Assets", "Art", "Characters", id, $"{id}_{clip}.png"); if (!File.Exists(file)) file = Path.Combine(root, "Assets", "Art", "Characters", standIn.Split('_')[0], standIn + ".png"); if (!File.Exists(file)) return; PixelCanvas s = Load(file); int h = s.Height, w = h > 150 ? 256 : h * 4 / 3; if (s.Width % w != 0) w = h; var o = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++) for (int q = 0; q < w; q++) o.Px[y * w + q] = s.Get(Math.Min(frame, s.Width / w - 1) * w + q, y); c.Blit(o, x - w / 2, floor - h + 8 - up, flip);
        }
        void F(PixelCanvas c, string clip, int frame, int x, int up = 0, bool flip = false) => Actor(c, "funky", clip, frame, x, up, flip, "funky_idle");
        void O(PixelCanvas c, string clip, int frame, int x, int up = 0, bool flip = false) => Actor(c, "pop", clip, frame, x, up, flip, "crow_idle");
        Action<PixelCanvas>[] scenes =
        [
            c => { Put(c, "pop_step_mark", 2, 70, floor); F(c, "idle", 0, 120); O(c, "attack_spotlight_step", 7, 210); Put(c, "hit_pop", 1, 270, floor - 46); O(c, "attack_flash_dance", 2, 380); Put(c, "pop_ribbon_low", 1, 450, floor - 26); O(c, "attack_flash_dance", 5, 540); Put(c, "pop_ribbon_high", 2, 570, floor - 70); },
            c => { O(c, "attack_glitter_burst", 3, 90); Put(c, "pop_ring", 1, 90, floor - 42); O(c, "attack_prism_fan", 4, 260); Put(c, "pop_ray_flash", 1, 290, floor - 52); O(c, "attack_star_spin", 3, 430); Put(c, "pop_spin", 2, 430, floor - 40); Put(c, "pop_holo_break", 2, 560, floor - 52); },
            c => { O(c, "attack_copycat", 2, 90); Put(c, "pop_copy_out", 2, 90, floor - 46); F(c, "idle", 0, 230); Put(c, "pop_cheer", 4, 230, floor); F(c, "hurt", 0, 350); Put(c, "pop_miss", 3, 350, floor); O(c, "attack_starlight_cascade", 5, 520); Put(c, "pop_cascade", 2, 520, floor - 46); },
            c => { Put(c, "pop_nova", 1, 170, floor); O(c, "attack_supernova_finale", 26, 170); Put(c, "pop_nova", 6, 480, floor); },
            c => { Put(c, "pop_camera_flash", 1, 60, 80); Put(c, "pop_camera_flash", 4, 150, 80); F(c, "idle", 0, 230); Put(c, "pop_pose_ring", 3, 230, floor - 30); F(c, "idle", 0, 330); Put(c, "pop_pose_ring", 10, 330, floor - 30); Put(c, "pop_pose_ok", 2, 400, floor - 60); F(c, "idle", 0, 460); Put(c, "pop_dazzle", 2, 460, floor - 32); Put(c, "pop_spotlight", 2, 570, floor); O(c, "idle", 0, 570); },
            c => { Put(c, "mark_flamingo", 2, 40, floor - 46); F(c, "remix_spotlight_step", 5, 90); Put(c, "spot_kick", 1, 100, floor - 30); F(c, "remix_flash_dance", 3, 290); Put(c, "ribbon_a", 1, 320, floor - 24); F(c, "remix_flash_dance", 6, 420); Put(c, "ribbon_b", 1, 450, floor - 36); F(c, "remix_flash_dance", 9, 560); Put(c, "ribbon_c", 1, 580, floor - 48); },
            c => { F(c, "remix_flash_dance", 14, 70); Put(c, "ribbon_tail", 2, 90, floor - 34); F(c, "remix_glitter_burst", 4, 210); Put(c, "glitter_ring", 1, 210, floor - 30); F(c, "remix_glitter_burst", 11, 340); Put(c, "glitter_go", 3, 340, floor - 34); Put(c, "star_spin_loop", 2, 500, floor - 50); F(c, "remix_star_spin", 8, 500, 20); Put(c, "star_spin_hit", 1, 590, floor - 50); },
            c => { Put(c, "nova_land", 1, 120, floor); F(c, "remix_supernova_finale", 18, 120); F(c, "remix_supernova_finale", 21, 330); Put(c, "nova_stars", 4, 330, floor); Put(c, "spot_out", 2, 460, floor - 30); Put(c, "spotlight_aura", 2, 580, floor); F(c, "idle", 0, 580); Put(c, "spot_in", 2, 520, floor - 30); },
            c => { F(c, "throw", 3, 60); Put(c, "glow_fan", 1, 80, floor - 32); for (int k = 0; k < 3; k++) Put(c, "hand_glow_sticks", k, 150, floor - 32 + (k - 1) * 22); Put(c, "glow_pop", 0, 210, floor - 40); Put(c, "glow_pop", 2, 250, floor - 40); Put(c, "hit_pop", 3, 340, floor - 50); Put(c, "pop_nova", 10, 500, floor); }
        ];
        for (int i = 0; i < scenes.Length; i++) { var sheet = new PixelCanvas(640, 220 * backs.Count); for (int b = 0; b < backs.Count; b++) { var c = new PixelCanvas(640, 220); Array.Copy(backs[b].Px, c.Px, c.Px.Length); scenes[i](c); sheet.Blit(c, 0, b * 220); } sheet.Upscale(2).SavePng(Path.Combine(outDir, $"pop{i}.png")); }
    }
}

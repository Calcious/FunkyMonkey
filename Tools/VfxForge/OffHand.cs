using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// What Funky throws with his other hand, its small effects, the dust of his wall moves, and the fire of a boss who has been practicing.
/// His things carry a light rim against the dark arenas, and teal, gold and cream in their effects: orange and red belong to boss warnings.
/// </summary>
public static class OffHand
{
    static readonly Rgba Ink = CorePalette.Ink, Mint = Rgba.Hex("8FF0DC"), Light = Rgba.Hex("D5DEEE"), Mid = Rgba.Hex("8D97AF"), Dark = Rgba.Hex("4A5168"), Ash = Rgba.Hex("C7C7D1"), Smoke = Rgba.Hex("7C7F8C"), Coal = Rgba.Hex("454854"),
        Cyan = Rgba.Hex("35E6FF"), Pink = Rgba.Hex("FF3DA5"), Pearl = Rgba.Hex("F3ECFF"), Brass = Rgba.Hex("B0761F"), Straw = Rgba.Hex("FFD873"), Cherry = Rgba.Hex("D8194F"), CherryDark = Rgba.Hex("85103A"), CherryLight = Rgba.Hex("FF7396"), White = Rgba.Hex("FFFFFF");
    static readonly Rgba DustL = Rgba.Hex("D8CDB0"), DustM = Rgba.Hex("8FA595"), DustD = Rgba.Hex("47706A");

    public static IEnumerable<Effect> All()
    {
        // ---------- Thrown things: they fly to the right, the pivot is the middle of the thing itself ----------

        // 25 px of knife, and two speed lines that never touch it.
        yield return Effect.Make("hand_kunai", 48, 15, 3, 18, (c, i, _) =>
        {
            var a = new PixelCanvas(48, 15);
            a.Poly([new(22, 7.5), new(26, 3), new(37, 7.5)], Light); a.Poly([new(22, 7.5), new(26, 12), new(37, 7.5)], Mid); a.Rect(23, 7, 13, 1, White);
            a.Rect(17, 6, 6, 3, CorePalette.Magenta); a.Rect(18, 6, 1, 3, Cream); a.Rect(21, 6, 1, 3, Cream);
            Ring(a, 14.5, 7.5, 3.2, 3.2, 1.3, Gold); a.Outline(Ink); a.Outline(Teal); c.Blit(a, 0, 0);
            int n = new[] { 9, 6, 8 }[i]; c.Rect(9 - n, 5, n - 1, 1, Mint); c.Rect(9 - n / 2 - i, 9, n / 2, 1, Teal);
        }, pivotX: 25, pivotY: 7).With(loop: true);

        // A fat brass bell, end over end.
        yield return Effect.Make("hand_cowbell", 32, 32, 8, 16, (c, i, _) =>
        {
            Pt m = new(16, 16); double deg = i * 45 + 20; Pt Q(double x, double y) => m + new Pt(x, y).Rotate(deg);
            c.Limb(Q(-3, -8), Q(-3, -11), 1.1, 1.1, Light); c.Limb(Q(3, -8), Q(3, -11), 1.1, 1.1, Light); c.Limb(Q(-3, -11), Q(3, -11), 1.1, 1.1, Light);
            c.Poly([Q(-5, -8), Q(5, -8), Q(9, 6), Q(-9, 6)], Gold); c.Poly([Q(-5, -8), Q(-1, -8), Q(-3, 6), Q(-9, 6)], Straw); c.Poly([Q(3, -8), Q(5, -8), Q(9, 6), Q(5, 6)], Brass);
            c.Ellipse(Q(0, 6), 9.4, 3.6, Brass, deg); c.Ellipse(Q(0, 6.4), 7.6, 2.4, Ink, deg); c.Ellipse(Q(Math.Sin(i * 1.57) * 3, 7), 2, 2, Light);
            c.Outline(Ink); c.Outline(Cream);
        }).With(loop: true);

        // Flat like a saucer. Two colors chase each other round the hole.
        yield return Effect.Make("hand_laser_disc", 32, 20, 4, 24, (c, i, _) =>
        {
            c.Ellipse(new Pt(16, 11), 12.5, 6, Dark);
            for (int y = 0; y < 20; y++) for (int x = 0; x < 32; x++)
            {
                double u = (x + .5 - 16) / 12.5, v = (y + .5 - 9.5) / 6, r = Math.Sqrt(u * u + v * v); if (r > 1) continue;
                double a = Mod(Math.Atan2(v, u) / Math.PI + i * .25, 1); // two of each round the disc
                c.Set(x, y, r < .2 ? Ink : r < .36 ? Pearl : r > .9 ? White : a < .2 ? Pearl : a < .5 ? Cyan : a < .62 ? Mid : a < .92 ? Pink : Dark);
            }
            c.Outline(Ink); c.Outline(i % 2 == 0 ? Cyan : Pink);
        }).With(loop: true);

        // Grey and worn. It hangs in the boss for a while, so it does not turn: it only glints, as if it remembered something.
        yield return Effect.Make("hand_guitar_pick", 22, 20, 6, 9, (c, i, _) =>
        {
            c.Poly(PixelCanvas.Smooth([new(4, 7), new(5, 3.6), new(10, 4), new(18, 10), new(10, 16), new(5, 16.4), new(4, 13)]), Mid);
            for (int y = 0; y < 20; y++) for (int x = 0; x < 22; x++) if (c.Get(x, y).A > 0) { int d = x + y; if (y > 11) c.Set(x, y, Smoke); if (i is > 0 and < 5 && d >= 5 + i * 5 && d <= 7 + i * 5) c.Set(x, y, White); }
            c.Rect(7, 8, 2, 4, Coal); c.Rect(10, 8, 1, 4, Coal); c.Rect(12, 9, 1, 2, Coal); // what is left of the print
            c.Outline(Ink); c.Outline(i is 2 or 3 ? White : Ash);
        }, pivotX: 11, pivotY: 10).With(loop: true);

        // Tiles walk round the ball; the spots of light move on every frame.
        yield return Effect.Make("hand_mirror_ball", 30, 30, 6, 10, (c, i, _) =>
        {
            Pt m = new(15, 16); c.Rect(13, 3, 4, 3, Gold);
            // One tile passes in six frames, and every second one is alike, so the loop closes without a jump.
            (int s, int t) Tile(int x, int y)
            {
                double u = (x + .5 - m.X) / 10.5, v = Math.Clamp((y + .5 - m.Y) / 10.5, -1, 1), lat = Math.Asin(v), lon = Math.Asin(Math.Clamp(u / Math.Max(.05, Math.Cos(lat)), -1, 1));
                return ((int)Mod(Math.Floor((lon + Math.PI / 2) / Math.PI * 7 - i / 6.0 * 2), 2), (int)Math.Floor((lat + Math.PI / 2) / Math.PI * 7));
            }
            for (int y = 0; y < 30; y++) for (int x = 0; x < 30; x++)
            {
                double u = (x + .5 - m.X) / 10.5, v = (y + .5 - m.Y) / 10.5; if (u * u + v * v > 1) continue;
                (int s, int t) = Tile(x, y); bool seam = Tile(x - 1, y).s != s || Tile(x, y - 1).t != t;
                double lit = -u * .5 - v * .7 + (Hash(s * 7 + 50, t * 5 + 2) - .5) * 1.3;
                c.Set(x, y, seam ? Dark : lit > .5 ? White : lit > .15 ? Light : lit > -.15 ? Mint : lit > -.55 ? Mid : Rgba.Hex("6A5BA8"));
            }
            c.Outline(Ink); c.Outline(Gold);
            Pt g = m + new Pt(6.5, 0).Rotate(-130 + i * 25); c.Rect((int)g.X - 2, (int)g.Y, 5, 1, White); c.Rect((int)g.X, (int)g.Y - 2, 1, 5, White);
        }, pivotX: 15, pivotY: 14).With(loop: true);

        // Face on, unlike the laser disc: black, round, gold label with a hole off its middle so that it is seen to turn.
        yield return Effect.Make("hand_dubplate", 30, 30, 6, 18, (c, i, _) =>
        {
            Pt m = new(15, 15); double turn = i * 60;
            for (int y = 0; y < 30; y++) for (int x = 0; x < 30; x++)
            {
                Pt d = new Pt(x + .5, y + .5) - m; double r = d.Length; if (r > 12) continue;
                double a = Mod(Math.Atan2(d.Y, d.X) * 180 / Math.PI - turn, 180); bool shine = a < 32;
                c.Set(x, y, r < 4.8 ? (a is > 60 and < 110 && r > 2 ? CorePalette.Magenta : r > 3.8 ? Brass : Gold) : shine ? ((int)r % 2 == 0 ? Light : Mid) : (int)r % 3 == 0 ? Dark : Rgba.Hex("1D2130"));
            }
            Pt h = m + new Pt(1.2, 0).Rotate(turn); c.Rect((int)h.X, (int)h.Y, 2, 2, Ink); c.Outline(Cream); c.Outline(Ink);
            foreach (int k in new[] { 0, 180 }) { Pt s = m + new Pt(13.5, 0).Rotate(turn + k), e = m + new Pt(13.5, 0).Rotate(turn + k - 34); c.Line(s, e, Gold); }
        }).With(loop: true);

        // Two cherries on one stem, and the stem burns. The pivot lies 5 px above the bottom, where it rests on the floor.
        yield return Effect.Make("hand_cherry_bomb", 30, 30, 4, 14, (c, i, _) =>
        {
            Pt top = new(16, 9); var a = new PixelCanvas(30, 30);
            a.Limb(new Pt(9, 18), top, .8, .8, Teal); a.Limb(new Pt(20, 19), top, .8, .8, DeepTeal); a.Poly([new(15, 9), new(11, 6), new(6, 7), new(9, 11)], Teal); a.Line(new Pt(8, 8), new Pt(14, 9), Mint);
            foreach (var (x, y) in new[] { (20.0, 21.5), (9.0, 21.0) }) { a.Ellipse(new Pt(x, y), 5.6, 5.4, CherryDark); a.Ellipse(new Pt(x - .6, y - .7), 4.6, 4.4, Cherry); a.Ellipse(new Pt(x - 2, y - 2.2), 1.7, 1.3, CherryLight); a.Rect((int)x - 3, (int)y - 3, 1, 1, White); }
            a.Outline(Ink); a.Outline(Cream); c.Blit(a, 0, 0);
            Pt s = new(19, 6); double r = new[] { 5, 3.4, 5.6, 3.8 }[i]; for (int k = 0; k < 4; k++) Spike(c, s, k * 90 + i * 45, 0, r, 3, Gold); c.Ellipse(s, 1.8, 1.8, White);
            for (int k = 0; k < 3; k++) { Pt q = s + new Pt(4 + Hash(k, i + 501) * 5, 0).Rotate(-150 + Hash(k + 3, i + 501) * 200); c.Rect((int)q.X, (int)q.Y, 1, 1, k == 0 ? White : Straw); }
        }, pivotX: 15, pivotY: 8).With(loop: true);

        // ---------- Small effects ----------

        yield return Effect.Make("hand_flash", 28, 24, 4, 24, (c, i, _) =>
        {
            Pt m = new(10, 12); foreach (int k in new[] { -1, 0, 1 }) { Spike(c, m, k * 34, i * 2.5, (k == 0 ? 13 : 9) - i * 1.6, 5 - i, Teal); if (i < 3) Spike(c, m, k * 34, i * 2.5, (k == 0 ? 10 : 6) - i * 1.4, 3 - i * .6, Cream); }
            if (i == 0) c.Ellipse(m, 3, 3, Cream);
        }, pivotX: 10, pivotY: 12).With(reducedStart: 1);

        yield return Effect.Make("hand_hit", 44, 44, 6, 26, (c, i, t) =>
        {
            Pt m = new(22, 22); double hole = Math.Max(0, i - 1) * 4;
            for (int pass = 0; pass < 3; pass++) for (int k = 0; k < 6; k++) Spike(c, m, k * 60 + 12, hole, (k % 3 == 0 ? 19 : 12) * (i == 0 ? .7 : 1) - pass * 4 - hole * .5, (8 - pass * 2.4) * (1 - t * .8), pass == 0 ? DeepTeal : pass == 1 ? Teal : Cream);
            if (i < 2) c.Ellipse(m, 4 - i, 4 - i, White);
            for (int k = 0; k < 5; k++) if (i > 0 && t < .6 + Hash(k, 511) * .4) { Pt p = m + new Pt(8 + Out(t) * 12, 0).Rotate(k * 72 + 40); c.Rect((int)p.X, (int)p.Y, 2, 2, k % 2 == 0 ? Gold : Cream); }
        }).With(unscaled: true, reducedStart: 1);

        // The pick strikes again: its own shape, larger and larger, in grey, round a hard little star.
        yield return Effect.Make("pick_burst", 88, 88, 8, 22, (c, i, t) =>
        {
            Pt m = new(44, 44);
            for (int k = 2; k >= 0; k--)
            {
                double s = Out(Math.Clamp(t * 1.3 - k * .14, 0, 1)) * 40; if (s < 6 || t > .62 + k * .16) continue;
                WaveRing(c, m.X, m.Y, s, 3.5, 13, Math.Max(1.2, 5 - i * .6), k == 0 ? Ash : k == 1 ? Smoke : Coal, i > 4 ? .5 : 0, k * .4);
            }
            if (i < 5) for (int pass = 0; pass < 2; pass++) for (int k = 0; k < 7; k++) Spike(c, m, k * 51.4 - 90, i * 3, (k % 2 == 0 ? 27 : 18) - pass * 7 - i * 3, 9 - pass * 3 - i, pass == 0 ? Smoke : White);
            if (i is > 1 and < 7) for (int k = 0; k < 8; k++) { Pt p = m + new Pt(16 + Out(t) * 22, 0).Rotate(k * 45 + 20); Diamond(c, p.X, p.Y, i < 5 ? 1 : 0, k % 2 == 0 ? Ash : Teal); }
        }).With(unscaled: true, reducedStart: 2);

        // 4.4 units: a thin ring and, inside it, the slow spots of a dance floor. It comes four times, so it stays light.
        yield return Effect.Make("mirror_pulse", 148, 148, 9, 20, (c, i, t) =>
        {
            Pt m = new(74, 74); double r = 16 + Out(t) * 55, fade = Math.Max(0, t - .45) * 1.5;
            Ring(c, m.X, m.Y, r + 1.5, r + 1.5, i < 5 ? 5 : 3, Rgba.Hex("6A5BA8"), fade, 20, .1); Ring(c, m.X, m.Y, r, r, i < 5 ? 2.6 : 1.4, i < 3 ? White : Mint, fade, 20, .1);
            for (int k = 0; k < 26; k++)
            {
                double far = 12 + Math.Sqrt((k + .5) / 26) * 55; if (far > r - 5 || t > .55 + Hash(k, 522) * .45) continue;
                Pt p = m + new Pt(far, 0).Rotate(k * 137.5 + i * 5), u = p - m; double deg = Math.Atan2(u.Y, u.X) * 180 / Math.PI, big = (2 + far * .035) * (1 - fade * .5);
                c.Ellipse(p, big, big * .62, k % 4 == 0 ? Gold : k % 4 == 1 ? Mint : k % 4 == 2 ? Pearl : Teal, deg + 90);
            }
            if (i < 3) for (int k = 0; k < 4; k++) Spike(c, m, k * 90 + 45, 8, 20 - i * 4, 5 - i, White);
        }).With(reducedStart: 2);

        // 3.4 units wide on the floor. Cherry, pink and cream with gold sparks and round puffs: a party popper, not a boss's fire.
        yield return Effect.Make("cherry_blast", 136, 116, 10, 20, (c, i, t) =>
        {
            Pt m = new(68, 66); var a = new PixelCanvas(136, 116); double go = Out(Math.Min(1, t * 1.5 + .12));
            // A wreath of round puffs, three deep; it opens from the middle and thins out.
            Cloud(a, Enumerable.Range(0, 24).Select(k =>
            {
                double far = (k % 3 == 0 ? 20 : 39) * go + (i > 3 && k % 3 == 0 ? (i - 3) * 5 : 0), r = (k % 3 == 0 ? 15 : 11.5 + Hash(k * 3, 531) * 4) * (i == 0 ? .8 : 1) * Math.Max(0, 1 - Math.Max(0, t - .3) * (.95 + Hash(k * 5, 532) * 1.7));
                Pt p = m + new Pt(far, 0).Rotate(k * 15 + i * 2); return (p.X, p.Y - t * 5, r);
            }), CherryLight, Cherry, CherryDark);
            if (i < 7) a.Outline(i < 2 ? White : Cream); c.Blit(a, 0, 0);
            if (i < 3) for (int k = 0; k < 8; k++) Spike(c, m, k * 45 + 22, 10, 40 - i * 7, 13 - i * 3, i == 0 ? White : Cream);
            if (i < 5) { double q = new[] { 25, 27, 21, 13, 6 }[i]; c.Ellipse(m, q + 3, q + 3, Straw); c.Ellipse(m, q, q, i < 2 ? White : Cream); }
            for (int k = 0; k < 16; k++) if (i > 1 && t < .65 + Hash(k, 534) * .35) { Pt p = m + new Pt(26 + Out(t) * (22 + Hash(k, 535) * 12), 0).Rotate(k * 22.5) + new Pt(0, t * t * 14); if (p.X is > 3 and < 133) Diamond(c, p.X, p.Y, i < 6 ? 2 : 1, k % 3 == 0 ? Gold : k % 3 == 1 ? Teal : Cream); }
            for (int x = 0; x < 136; x++) for (int y = 104; y < 116; y++) c.Erase(x, y); // the floor
        }, pivotX: 68, pivotY: 17).With(unscaled: true, reducedStart: 3);

        // ---------- Walls: the wall is on the left, its surface at the pivot ----------

        // Scraped loose under his heel and running down the wall behind him.
        yield return Effect.Make("wall_dust", 28, 40, 6, 18, (c, i, t) =>
        {
            Cloud(c, Enumerable.Range(0, 4).Select(k => { double r = (2 + Hash(k, 541) * 2.4) * Math.Sin(Math.PI * (.35 + t * .65)); return (3 + r * .5 + Out(t) * (2 + Hash(k, 542) * 9), 8 + k * 3 + t * (6 + Hash(k, 543) * 14), r); }), DustL, DustM, DustD);
            for (int k = 0; k < 4; k++) if (t < .5 + Hash(k, 544) * .5) c.Rect(3 + (int)(Hash(k, 545) * 5 + t * 6), (int)(8 + k * 3 + t * (12 + k * 5)), 1 + k % 2, 2, k % 2 == 0 ? DustL : DustM);
        }, pivotX: 2, pivotY: 28);

        // A flat ring off the stone, and a fan of dust to the right.
        yield return Effect.Make("wall_kick", 60, 72, 7, 20, (c, i, t) =>
        {
            Cloud(c, Enumerable.Range(0, 12).Select(k =>
            {
                double v = (k - 5.5) / 5.5, near = 1 - Math.Abs(v), r = (3.4 + near * 3.6 + Hash(k * 5, 551) * 2) * Math.Sin(Math.PI * (.35 + t * .65));
                return (3 + r * .6 + Out(t) * (3 + near * 13 + Hash(k * 7, 552) * 15), 36 + v * (10 + Out(t) * 20) + t * 4, r);
            }), DustL, DustM, DustD);
            if (i < 4) { if (i < 3) Ring(c, 4 + i * 5, 36, 2.5 + i * 2, 12 + i * 8, 1.6, i < 1 ? Cream : Teal, i * .15, 8); foreach (int k in new[] { -1, 0, 1 }) c.Line(new Pt(12 + i * 7, 36 + k * (6 + i * 3)), new Pt(26 + i * 7 - Math.Abs(k) * 5, 36 + k * (9 + i * 4)), k == 0 ? Cream : DustL); }
        }, pivotX: 2, pivotY: 36).With(reducedStart: 1);

        // ---------- He has been practicing: a fire that stands up at his feet for a moment, higher for each level ----------

        for (int level = 1; level <= 3; level++) yield return Fire(level);
        foreach (Effect e in Practiced()) yield return e;
    }

    /// <summary>What the bosses add when they have practiced.</summary>
    static IEnumerable<Effect> Practiced()
    {
        // The goat takes it on a hide like plate: a bent slab of riveted steel stands up under the blow and rings. The blow comes from the left.
        yield return Effect.Make("iron_hide", 72, 72, 7, 22, (c, i, t) =>
        {
            Pt m = new(70, 36); var a = new PixelCanvas(72, 72); double push = new[] { 3, 0, 1, 0, 0, 0, 0 }[i];
            for (int y = 0; y < 72; y++) for (int x = 0; x < 72; x++)
            {
                Pt d = new Pt(x + .5 - push, y + .5) - m; double r = d.Length, deg = Mod(Math.Atan2(d.Y, d.X) * 180 / Math.PI, 360) - 180; if (r is < 33 or > 46 || Math.Abs(deg) > 37) continue;
                bool seam = Math.Abs(Math.Abs(deg) - 13) < 1.3; a.Set(x, y, i == 0 ? White : seam ? CorePalette.Iron : r > 44 ? Light : r > 42 ? Mid : r > 36 ? CorePalette.Steel : Dark);
            }
            if (i > 0) foreach (int g in new[] { -30, -19, -7, 7, 19, 30 }) { Pt p = m + new Pt(-39.5, 0).Rotate(g) + new Pt(push, 0); a.Rect((int)p.X - 1, (int)p.Y - 1, 3, 3, CorePalette.Iron); a.Rect((int)p.X - 1, (int)p.Y - 1, 2, 2, Light); }
            if (i > 3) for (int y = 0; y < 72; y++) for (int x = 0; x < 72; x++) if (PixelCanvas.Bayer(x, y) < (i - 3) * .3) a.Erase(x, y);
            if (i < 5) a.Outline(Ink); c.Blit(a, 0, 0); Pt hit = new(23, 36);
            if (i < 4) for (int k = -2; k <= 2; k++) Spike(c, hit, 180 + k * 33, i * 3, 19 - Math.Abs(k) * 3 - i * 3, 5 - i, k % 2 == 0 ? White : Light);
            for (int k = 0; k < 6; k++) if (i > 0 && t < .6 + Hash(k, 571) * .4) { Pt p = hit + new Pt(6 + Out(t) * 15, 0).Rotate(130 + k * 20) + new Pt(0, t * t * 16); c.Rect((int)p.X, (int)p.Y, 2, 2, k % 2 == 0 ? Light : Mid); }
        }, pivotX: 23, pivotY: 36).With(unscaled: true, reducedStart: 1);

        // The rat throws it at his own feet. Big enough to hide him, gone before the trails are far.
        yield return Effect.Make("smoke_out", 136, 104, 11, 18, (c, i, t) =>
        {
            Rgba light = Rgba.Hex("9A93AE"), mid = Rgba.Hex("5F5878"), dark = Rgba.Hex("353048"); double go = Out(Math.Min(1, t * 1.7 + .1));
            Cloud(c, Enumerable.Range(0, 26).Select(k =>
            {
                double u = (k + .5) / 26 * 2 - 1, up = Hash(k * 7, 581), r = (9 + Hash(k * 5, 582) * 9) * (i == 0 ? .7 : 1) * Math.Max(0, 1 - Math.Max(0, t - .35) * (1.2 + Hash(k * 3, 583) * .8));
                return (68 + u * 48 * go, 98 - r * .5 - up * (1 - u * u * .7) * 58 * go - t * 9, r);
            }), light, mid, dark);
            if (i < 2) { Pt m = new(68, 82); for (int k = 0; k < 7; k++) Spike(c, m, 180 + k * 30, 4, 34 - i * 12, 7 - i * 2, Rgba.Hex("C9A2FF")); }
            for (int x = 0; x < 136; x++) for (int y = 101; y < 104; y++) c.Erase(x, y);
        }, pivotY: 3).With(reducedStart: 1);
    }

    static Effect Fire(int level)
    {
        int w = 72 + level * 24, h = 30 + level * 26; double half = w / 2.0 - 8;
        return Effect.Make("grown_fire_" + level, w, h, 14, 15, (c, i, t) =>
        {
            double rise = Math.Min(1, (i + 1) / 4.0), gone = Math.Max(0, t - .5) * 2; Rgba deep = Rgba.Hex("9C2F12");
            int tongues = 5 + level * 2;
            for (int pass = 0; pass < 4; pass++) for (int k = 0; k < tongues; k++)
            {
                double u = (k + .5) / tongues * 2 - 1, wave = Math.Sin(i * 1.5 + k * 2.3), tall = (h - 12) * (1 - u * u * .6) * (.62 + Hash(k, 561) * .38 + wave * .1) * rise * (1 - gone * .95) * (1 - pass * .22);
                double x = w / 2.0 + u * half * .86, wide = (half / tongues * 1.9 + 2) * (1 - pass * .24) * (1 - gone * .5); if (tall < 2) continue;
                Pt tip = new(x + wave * 4 + u * 5, h - 2 - tall);
                c.Poly(PixelCanvas.Smooth([new(x - wide, h - 2), new(x - wide * .75, h - 2 - tall * .35), new(x - wide * .1 + wave * 2, h - 2 - tall * .7), tip, new(x + wide * .45 + wave * 2, h - 2 - tall * .6), new(x + wide * .85, h - 2 - tall * .3), new(x + wide, h - 2)]), pass == 0 ? deep : pass == 1 ? Ember : pass == 2 ? Lava : Cream);
            }
            for (int k = 0; k < 4 + level * 3; k++)
            {
                double q = Mod(t * 1.6 + Hash(k, 562), 1), life = 1 - gone; if (Hash(k, 563) > life) continue;
                c.Rect((int)(w / 2.0 + (Hash(k, 564) * 2 - 1) * half + Math.Sin(q * 6 + k) * 3), (int)(h - 6 - q * (h - 10)), q < .5 ? 2 : 1, q < .5 ? 2 : 1, q < .5 ? Lava : Ember);
            }
        }, pivotY: 2);
    }

    static bool Boss(string name) => name.StartsWith("grown") || name is "iron_hide" or "smoke_out";

    /// <summary>Everything on the darkest arena colors, small and enlarged. Writes nothing into the project.</summary>
    public static void Look(string dir)
    {
        string[] back = ["14131A", "0D0B1E", "23282A", "2A1014"]; var all = All().ToList();
        foreach (var (name, set, k) in new[] { ("things", all.Take(7).ToList(), 6), ("effects", all.Skip(7).Where(e => !Boss(e.Name)).ToList(), 2), ("fire", all.Where(e => Boss(e.Name)).ToList(), 2) })
        {
            int w = set.Max(e => e.Frames.Sum(f => f.Width + 2)), h = set.Sum(e => e.Frames[0].Height + 2), y = 0; if (name != "things") w = Math.Min(w, 780); var rows = new List<(PixelCanvas f, int x, int y)>(); 
            foreach (var e in set) { int x = 0, tall = e.Frames[0].Height + 2; foreach (var f in e.Frames) { if (x + f.Width > w) { x = 0; y += tall; } rows.Add((f, x, y)); x += f.Width + 2; } y += tall; }
            var o = new PixelCanvas(w, y); int n = 0; foreach (var (f, x, at) in rows) { o.Rect(x, at, f.Width, f.Height, Rgba.Hex(back[n++ % back.Length])); o.Blit(f, x, at); }
            o.SavePng(Path.Combine(dir, $"hands_{name}_1x.png")); o.Upscale(k).SavePng(Path.Combine(dir, $"hands_{name}_{k}x.png"));
        }
    }
}
